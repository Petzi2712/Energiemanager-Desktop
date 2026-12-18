"""Build the offline Windows Sandbox test ZIP apart from MSI and Store builds."""
from hashlib import sha256
from pathlib import Path
import subprocess
import tempfile
from xml.etree import ElementTree
from zipfile import ZipFile, ZIP_DEFLATED

here = Path(__file__).resolve().parent
root = here.parent
profile = here/"SysDatIQ-Test.wsb"
config = ElementTree.parse(profile)
folders = config.findall("./MappedFolders/MappedFolder")
assert len(folders) == 1
assert folders[0].findtext("HostFolder") == r"C:\SysDatIQ-Test\Programm"
assert folders[0].findtext("SandboxFolder") == r"C:\SysDatIQ"
assert folders[0].findtext("ReadOnly") == "true"
assert config.findtext("LogonCommand/Command") == r"explorer.exe C:\SysDatIQ"
for setting in ("Networking","ClipboardRedirection","AudioInput","VideoInput","PrinterRedirection","VGpu"):
    assert config.findtext(setting) == "Disable"

with tempfile.TemporaryDirectory(dir=root, prefix=".package-") as work:
    app = Path(work)/"Programm"
    subprocess.run(["dotnet","publish",str(root/"Desktop"),"-c","Release","-r","win-x64",
                    "--self-contained","true","-p:LocalTest=true","-p:DebugType=None","-o",str(app)],check=True)
    desktop = (app/"SysDatIQ.dll").read_bytes()
    assert b"InstallUpdate" not in desktop and "SysDatIQ-Lokaltest".encode("utf-16le") in desktop
    assert "raw.githubusercontent.com".encode("utf-16le") not in (app/"Core.dll").read_bytes()
    for name in ("SysDatIQ.exe","PresentationFramework.dll","e_sqlite3.dll","hostfxr.dll"):
        assert (app/name).is_file()
    archive = Path(work)/"SysDatIQ-Test.zip"
    with ZipFile(archive,"w",ZIP_DEFLATED) as z:
        z.write(profile, profile.name)
        z.writestr("Anleitung.txt",(here/"Anleitung.txt").read_text(encoding="utf-8").replace("\n","\r\n").encode("utf-8-sig"))
        for file in sorted(app.rglob("*")):
            if file.is_file():
                if file.suffix.lower() in {".db",".backup",".msi",".pfx",".p12",".pdb"}:
                    raise ValueError(file.name)
                z.write(file,file.relative_to(work).as_posix())
    with ZipFile(archive) as z:
        assert z.testzip() is None
        print(len(z.namelist()),"Dateien geprüft.")
    dest = archive.replace(root/archive.name)
    digest = sha256(dest.read_bytes()).hexdigest()
    dest.with_suffix(".zip.sha256").write_text(f"{digest}  {dest.name}\n",encoding="ascii")
    print(dest.name,digest)
