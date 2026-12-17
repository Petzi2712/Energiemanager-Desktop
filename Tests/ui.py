"""Run from repository root after dotnet build."""
import json,subprocess
from pathlib import Path
from playwright.sync_api import sync_playwright

with sync_playwright() as pw, subprocess.Popen(['dotnet','Tests/bin/Debug/net10.0/Tests.dll','--bridge'],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True) as backend:
    browser=pw.chromium.launch(executable_path='/usr/bin/chromium')
    p=browser.new_page()
    errors=[]
    p.on('pageerror',lambda e: errors.append(str(e)))
    def request(q):
        backend.stdin.write(json.dumps(q)+'\n')
        backend.stdin.flush()
        return json.loads(backend.stdout.readline())
    p.expose_function('request',request)
    p.evaluate("""window.chrome ??= {}; window.chrome.webview={
      addEventListener:(type,f)=>window.result=f,
      postMessage:async q=>window.result({data:await window.request(q)})}""")
    p.set_default_timeout(4000)
    p.set_content(Path('Desktop/index.html').read_text())
    def wait():
        p.wait_for_function('!document.querySelector("#app").inert')
        assert not errors,errors
        assert not p.locator('#msg').text_content(),p.locator('#msg').text_content()
    def submit(kind,**values):
        f=p.locator('form[data-kind="'+kind+'"]').first
        for key,v in values.items():
            field=f.locator('[name="'+key+'"]')
            if v is None:field.select_option(index=1)
            else:field.fill(v)
        f.locator('button.primary').click()
        wait()
        assert p.evaluate("document.querySelector('#app').innerText.length>10")
    def page(i):
        p.locator('aside button').nth(i).click()
        wait()
    wait()
    submit('',user='Test',**{"pass":"synthetisch-12345"})
    page(1)
    submit('Kunde',nummer='01',name='Test <em>GmbH</em>')
    assert not p.locator('em').count()
    submit('Notiz',notiz='Synthetische Aufnahme')
    submit('Standort',name='Nord')
    submit('Gebäude',standort=None,name='Halle')
    submit('Messstelle',standort=None,name='Test',gerät='1',medium='Strom',einheit='kWh',faktor='1')
    submit('Anlage',standort=None,gebäude=None,name='Pumpe',kategorie='Pumpe',direkt='500')
    submit('Abschluss',notiz='Prüfen')
    for width,height in [(1366,768),(1920,1080),(2560,1440)]:
        p.set_viewport_size(dict(width=width,height=height))
        for i in range(17):
            page(i)
            assert p.evaluate("document.documentElement.scrollWidth <= innerWidth"),(width,i)
    page(10)
    submit('Maßnahme',anlage=None,name='Umbau',prozent='10',preis='0,3',investition='30',förderung='0',mehrkosten='0',jahre='4',zins='3')
    page(11)
    submit('Bericht',notiz='Beispiel')
    assert 'Umbau' in p.locator('main').inner_text()
    page(12)
    submit('Angebot',firma='Test',name='Beratung',menge='1',satz='100',steuer='19',frist='2026-02-01')
    page(12)
    submit('Rechnung',angebot=None,frist='2026-03-01')
    page(12)
    submit('Zahlung',rechnung=None,betrag='119',datum='2026-03-01')
    assert p.evaluate("all('Rechnung')[0].offen===0")
    p.locator('header button').last.click()
    wait()
    assert 'Willkommen zurück' in p.locator('body').inner_text()
    browser.close()
    print('UI-Ablauf mit SQLite erfolgreich')
