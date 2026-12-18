"""Build an MSIX for Partner Center, never a locally trusted installer."""
import argparse
import base64
import hashlib
from pathlib import Path
import re
import shutil
import subprocess
from string import Template
import tempfile
from xml.etree import ElementTree as ET
from xml.sax.saxutils import escape
from zipfile import ZipFile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent
# The Store requires a nonzero major number and reserves the final component.
VERSION = "1.3.0.0"


def manifest(name, publisher, publisher_display_name, display_name):
    if not re.fullmatch(r"[a-zA-Z0-9.-]{3,50}", name):
        raise ValueError("Package/Identity/Name im Partner Center prüfen.")
    if not publisher.startswith("CN=") or len(publisher) < 4:
        raise ValueError("Package/Identity/Publisher im Partner Center prüfen.")
    values = dict(Name=name, Publisher=publisher, PublisherDisplayName=publisher_display_name,
                  DisplayName=display_name, Version=VERSION)
    if any(not v.strip() or v != v.strip() or not v.isprintable() for v in values.values()):
        raise ValueError("Die Produktidentität muss vollständig angegeben werden.")
    return Template((HERE/"AppxManifest.xml").read_text(encoding="utf-8")).substitute(
        {k: escape(v, {'"': '&quot;'}) for k, v in values.items()})


def verify(package, directory):
    with ZipFile(package) as archive:
        files = {f.relative_to(directory).as_posix() for f in directory.rglob("*") if f.is_file()}
        if set(archive.namelist()) != files | {"AppxBlockMap.xml", "[Content_Types].xml"}:
            raise ValueError("Unerwarteter Paketinhalt.")
        blockmap = ET.fromstring(archive.read("AppxBlockMap.xml"))
        checked = set()
        for entry in blockmap.findall("{*}File"):
            name = entry.attrib["Name"].replace("\\", "/")
            data = archive.read(name)
            if data != (directory/name).read_bytes() or len(data) != int(entry.attrib["Size"]):
                raise ValueError(name)
            hashes = [base64.b64encode(hashlib.sha256(data[i:i+65536]).digest()).decode()
                      for i in range(0, len(data), 65536)]
            if hashes != [block.attrib["Hash"] for block in entry.findall("{*}Block")]:
                raise ValueError("BlockMap stimmt nicht für "+name)
            checked.add(name)
        if checked != files:
            raise ValueError("BlockMap ist unvollständig.")
        print(len(checked), "Dateien samt SHA-256-Blöcken geprüft.")


def build(xml, tool, check):
    with tempfile.TemporaryDirectory(dir=ROOT, prefix=".package-") as stage:
        payload = Path(stage)/"payload"
        package = Path(stage)/"SysDatIQ.msix"
        subprocess.run(["dotnet", "publish", str(ROOT/"Desktop"), "-c", "Release",
                        "-r", "win-x64", "--self-contained", "true", "-p:StoreBuild=true",
                        "-p:DebugType=None", "-o", str(payload)], check=True)
        for f in payload.rglob("*"):
            if f.suffix.lower() in {".db",".backup",".pfx",".p12",".pdb",".msi"} or "webview" in f.name.lower():
                raise ValueError(f.name)
        for f in ["SysDatIQ.exe","Core.dll","SysDatIQ.dll","e_sqlite3.dll","PresentationFramework.dll"]:
            if not (payload/f).is_file():
                raise FileNotFoundError(f)
        app = (payload/"SysDatIQ.dll").read_bytes()
        if b"OnLoginUpdates" not in app or b"InstallUpdate" in app or b"WinVerifyTrust" in app:
            raise ValueError("Falscher Updatekanal.")
        if "raw.githubusercontent.com".encode("utf-16le") in (payload/"Core.dll").read_bytes():
            raise ValueError("GitHub-Updateclient im Store-Paket.")
        shutil.copytree(HERE/"Assets", payload/"Assets")
        (payload/"AppxManifest.xml").write_text(xml, encoding="utf-8")
        flag = "-" if Path(tool).stem.lower()=="makemsix" else "/"
        subprocess.run([tool,"pack",flag+"d",str(payload),flag+"p",str(package)], check=True)
        verify(package,payload)
        if check:
            print("Testidentität geprüft. Keine Installationsdatei ausgegeben.")
        else:
            target = ROOT/f"SysDatIQ-{VERSION}-PartnerCenter.msix"
            package.replace(target)
            print("Nur zur Store-Einreichung, noch nicht signiert:",target)


if __name__=="__main__":
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check", action="store_true", help="Temporärer Test mit synthetischer Paketidentität")
    parser.add_argument("--tool", default=shutil.which("makeappx") or shutil.which("makemsix"))
    for key in ["name","publisher","publisher-display-name","display-name"]:
        parser.add_argument("--"+key)
    args=parser.parse_args()
    identity=(args.name,args.publisher,args.publisher_display_name,args.display_name)
    if args.check and not any(identity):
        identity=("Local.TestSysDatIQ","CN=TestOnly","Test Only","SysDatIQ Energiemanager")
    elif not all(identity) or args.check:
        parser.error("Alle vier Identitätsfelder aus dem Partner Center oder nur --check angeben.")
    if not args.tool:
        parser.error("MakeAppx.exe (Windows SDK) oder makemsix (MSIX SDK) erforderlich.")
    build(manifest(*identity), args.tool, args.check)
