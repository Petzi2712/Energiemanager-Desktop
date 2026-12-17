"""Generate stable.json on the publisher machine after uploading the signed MSI."""
import hashlib
import json
from pathlib import Path
import re
import subprocess
import sys
import urllib.request
from xml.etree import ElementTree

root = Path(__file__).resolve().parents[1]
version = ElementTree.parse(root / "Desktop/Desktop.csproj").findtext(".//Version")
package = root / f"SysDatIQ-Setup-{version}.msi"
if len(sys.argv) != 2 or not re.fullmatch("[a-f0-9]{40}", sys.argv[1]):
    sys.exit("Bitte den vollständigen Git-Commit des MSI angeben.")
commit = sys.argv[1]
subprocess.run(["signtool", "verify", "/pa", "/all", "/tw", str(package)], check=True)
size = package.stat().st_size
if not 0 < size <= 100 * 1024**2:
    sys.exit("Unzulässige Paketgröße.")
digest = hashlib.sha256(package.read_bytes()).hexdigest()
url = f"https://raw.githubusercontent.com/Petzi2712/Energiemanager-Desktop/{commit}/{package.name}"
with urllib.request.urlopen(url, timeout=120) as response:
    if response.url != url or hashlib.sha256(response.read(size+1)).hexdigest() != digest:
        sys.exit("GitHub-Download weicht vom geprüften MSI ab.")
release = dict(version=version, commit=commit, size=size, sha256=digest)
Path(__file__).with_name("stable.json").write_text(json.dumps({"release": release}, indent=2)+"\n", encoding="utf-8")
