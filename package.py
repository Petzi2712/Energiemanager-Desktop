"""Build the development installer using .NET 10 SDK and NSIS 3."""
import os,subprocess
from pathlib import Path
out=Path('publish')
subprocess.run(['dotnet','publish','Desktop','-c','Release','-r','win-x64','--self-contained','true','-o',str(out)],check=True)
assert b"SysDatIQ.index.html" in (out/"SysDatIQ.dll").read_bytes(), "Embedded UI missing"
root=Path(os.environ.get('NUGET_PACKAGES',Path.home()/'.nuget/packages'))
for filename in ('LICENSE.txt','NOTICE.txt'):
 (out/('WebView2-'+filename)).write_bytes((root/'microsoft.web.webview2/1.0.4402.50'/filename).read_bytes())
with open('uninstall.generated.nsh','w',encoding='utf-8') as f:
 for p in sorted(out.rglob('*'),reverse=True):
  if p.suffix=='.pdb':continue
  name=str(p.relative_to(out)).replace('/','\\')
  print(('RMDir' if p.is_dir() else 'Delete')+' "$INSTDIR\\'+name+'"',file=f)
subprocess.run(['makensis','-V2','Setup.nsi'],check=True)
