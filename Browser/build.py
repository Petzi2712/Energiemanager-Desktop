"""Generate a standalone offline browser edition using the desktop view."""
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED

root = Path(__file__).resolve().parents[1]
html = (root/'Desktop/index.html').read_text(encoding='utf8')
adapter = (root/'Browser/local.js').read_text(encoding='utf8')
html = html.replace('window.chrome.webview', 'localApp')
html = html.replace('<script>', '<script>\n'+adapter+'\n',1)
html = html.replace("Lokaler Arbeitsplatz · Entwicklung 0.1","Offline im Browser · Testversion 0.1")
html = html.replace("Entwicklung 0.1 · Nur Testdaten","Browsertest · Nur Testdaten")
html = html.replace("Wähle ein persönliches Kennwort mit mindestens 12 Zeichen.", "Nur erfundene Daten verwenden. Wähle ein eigenes Testkennwort ab 12 Zeichen. Die Daten bleiben in diesem Browserprofil. Sichere sie vor dem Verschieben der HTML-Datei.")
html = html.replace('Erstellt eine separate Kopie. Wähle einen neuen Dateinamen.', 'Nur für Browser-Sicherungen. Öffnet eine separate Sitzung im Arbeitsspeicher. Vor dem Schließen erneut sichern.')
html = html.replace('Zusätzlich verschlüsselt die erste Anmeldung des Tages eine lokale Kopie mit dem Anmeldekennwort.', 'Beim Löschen von Browserdaten können Testdaten verloren gehen. Sicherungen sind nur in dieser Browserfassung lesbar.')
html = html.replace("Version 0.1 · Lokale Entwicklungsfassung.", "Browserfassung 0.1 · Keine Verbindung zur Windows-Datenbank.")
html = html.replace("if(!state.user){app.innerHTML=login();return}", "if(!state.user){app.innerHTML=(state.temporary?'<strong>Browserspeicher gesperrt. Nur Sitzungstest möglich. Vor dem Schließen sichern.</strong>':'')+login();return}")
html = html.replace("'<main><div", "'<main>'+(state.temporary?'<strong>Nur im Arbeitsspeicher. Änderungen vor dem Abmelden sichern.</strong>':'')+'<div")
html = html.replace("btn('Dokument hinzufügen',\"send('attach')\")+",'')
html = '\n'.join({
    'case 9':" case 9:return panel('Offline-Test','Die lokale KI-Anbindung ist nur in der Desktopfassung verfügbar. Nutze die Gesprächsnotizen und Aufgaben für die manuelle Nachbearbeitung.')",
    'case 14':" case 14:return panel('Kundenakte','Dateianhänge sind in der Browserfassung nicht verfügbar. Die bestätigten Eingaben findest du in der Übersicht.<div class=\"row\">'+go(0)+go(10)+go(11)+'</div>')"
}.get(line.split(':')[0].strip(),line) for line in html.splitlines())
assert 'window.chrome.webview' not in html and 'localApp.postMessage' in html
out = root/'Browser'/'dist'
out.mkdir(exist_ok=True)
page = out/'SysDatIQ-Test.html'
page.write_text(html, encoding='utf8')
with ZipFile(out/'SysDatIQ-Browsertest.zip','w',ZIP_DEFLATED) as z:
    z.write(page,page.name)
    z.write(root/'Browser'/'Hinweise.txt','Hinweise.txt')
