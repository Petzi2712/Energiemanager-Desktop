"""Run from repository root after dotnet build."""
import json,subprocess,sys,tempfile,zipfile
from contextlib import nullcontext
from pathlib import Path
from playwright.sync_api import sync_playwright

offline="--browser" in sys.argv
with sync_playwright() as pw, tempfile.TemporaryDirectory() as tmp, (nullcontext() if offline else subprocess.Popen(['dotnet','Tests/bin/Debug/net10.0/Tests.dll','--bridge'],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True)) as backend:
    browser=pw.chromium.launch(executable_path='/usr/bin/chromium')
    p=browser.new_page()
    errors=[]
    p.on('pageerror',lambda e: errors.append(str(e)))
    def request(q):
        backend.stdin.write(json.dumps(q)+'\n')
        backend.stdin.flush()
        return json.loads(backend.stdout.readline())
    p.set_default_timeout(10000)
    if offline:
        with zipfile.ZipFile("Browser/dist/SysDatIQ-Browsertest.zip") as archive:
            html=archive.read("SysDatIQ-Test.html")
        if "--file" in sys.argv:
            target=Path(tmp)/"SysDatIQ-Test.html"
            target.write_bytes(html)
            url=target.as_uri()
        else:
            url="http://localhost/SysDatIQ-Test.html"
            p.route(url,lambda route:route.fulfill(body=html,content_type="text/html; charset=utf-8"))
        p.goto(url)
    else:
        p.expose_function('request',request)
        p.evaluate("""window.chrome ??= {}; window.chrome.webview={
          addEventListener:(type,f)=>window.result=f,
          postMessage:async q=>window.result({data:await window.request(q)})}""")
        p.set_default_timeout(4000)
        p.set_content(Path('Browser/index.html').read_text())
    def wait():
        p.locator("#app:not([inert])").wait_for(state="attached")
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
    if offline:
        page(6)
        for day,stand in [('01','10'),('02','23,5')]:
            submit('Ablesung',messstelle=None,datum='2026-01-'+day+'T12:00',versatz='+01:00',stand=stand)
        assert p.evaluate("all('Messstelle')[0].verbrauch===13.5")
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
    if offline:
        assert 'GmbH' not in p.evaluate("JSON.stringify(localStorage)")
        page(16)
        with p.expect_download() as save:
            submit('',**{"pass":"sicherung-123456"})
        backup=Path(tmp)/"Test.sysdat"
        save.value.save_as(backup)
        assert b'GmbH' not in backup.read_bytes()
        p.reload()
        wait()
        submit('',user='Test',**{"pass":"synthetisch-12345"})
        p.locator("header select").select_option(index=1)
        wait()
        assert p.evaluate("all('Rechnung')[0].offen===0")
    p.locator('header button').last.click()
    wait()
    assert 'Willkommen zurück' in p.locator('body').inner_text()
    if offline:
        p.locator('summary').click()
        f=p.locator('form[data-action="restore"]')
        f.locator('input').fill("sicherung-123456")
        with p.expect_file_chooser() as picker:
            f.locator("button").click()
        picker.value.set_files(backup)
        wait()
        assert p.evaluate("state.temporary && state.customers.length===1")
        assert not errors,errors
    browser.close()
    print('Browsertest erfolgreich' if offline else 'UI-Ablauf mit SQLite erfolgreich')
