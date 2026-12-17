"""Inspect the actual MSI payload on Linux with msitools."""
from pathlib import Path
import hashlib
import subprocess
import sys
import tempfile

package = Path(sys.argv[1]).resolve()
checksum = package.with_suffix('.msi.sha256').read_text().split()[0]
assert hashlib.sha256(package.read_bytes()).hexdigest() == checksum

def table(*args):
    return subprocess.check_output(['msiinfo',args[0],str(package),*args[1:]],text=True)

assert 'Template: x64;' in table('suminfo')
assert 'ProductVersion\t0.3.0' in table('export','Property')
assert "5E944033-6213-4BA9-8DBB-C3275431EA47" in table("export","Upgrade") and "WIX_UPGRADE_DETECTED" in table("export","Upgrade")
assert 'LocalAppDataFolder' in table('export','Directory')
links = table('export','Shortcut')
assert links.count('[INSTALLDIR]SysDatIQ.exe') == 2
assert 'DesktopFolder' in links and 'ProgramMenuFolder' in links
with tempfile.TemporaryDirectory() as output:
    subprocess.run(['msiextract','-C',output,str(package)],check=True,stdout=subprocess.DEVNULL)
    entries = [p for p in Path(output).rglob('*') if p.is_file()]
    files = {p.name for p in entries}
    assert {'SysDatIQ.exe','SysDatIQ.dll','PresentationCore.dll','PresentationFramework.dll',
            'WindowsBase.dll','e_sqlite3.dll','hostfxr.dll','coreclr.dll','Core.dll'} <= files
    assert not any('webview' in name.lower() or name.lower().endswith(('.db','.backup','.html','.js')) for name in files)
    assembly = next(p for p in entries if p.name=='SysDatIQ.dll').read_bytes()
    assert b'SysDatIQ.index.html' not in assembly and b'Microsoft.Web.WebView2' not in assembly
    assert b'PresentationFramework' in assembly
    print('MSI x64 ·',len(entries),'Dateien · WPF und SQLite vorhanden · keine WebView oder Kundendatenbank')
