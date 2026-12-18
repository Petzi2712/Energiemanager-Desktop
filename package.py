"""Build an explicitly unsigned test package or a verified Authenticode package."""
import argparse
import hashlib
import os
from pathlib import Path
import re
import shutil
import subprocess
import tempfile
from xml.etree import ElementTree

ROOT = Path(__file__).resolve().parent
VERSION = ElementTree.parse(ROOT / "Desktop/Desktop.csproj").findtext(".//Version")
if not re.fullmatch(r"[0-9]+[.][0-9]+[.][0-9]+", VERSION or ""):
    raise ValueError("Für Windows Installer ist eine dreiteilige Versionsnummer erforderlich.")
APP_FILES = ("SysDatIQ.exe", "SysDatIQ.dll", "Core.dll")
# Unsigned binaries shipped by the NuGet.org-signed SQLitePCLRaw 2.1.14 packages.
# Check against the original NuGet assets again before changing these hashes.
SQLITE_FILES = {
    "SQLitePCLRaw.batteries_v2.dll": "29c9cf3060789066682ba5fbf81dea584563e6ab60b5d9861c73ba8b29ed1142",
    "SQLitePCLRaw.core.dll": "e60e22452ba79c306a59ecc01a97c29bafe69d9fa612f40253852ed450ad27e8",
    "SQLitePCLRaw.provider.e_sqlite3.dll": "04d57c32e7f780a9040776b8b0dc6ba59d42dfcc9363521ac4fd6b800b6de500",
    "e_sqlite3.dll": "b082e8a72ad4ce908234eac970b09b7d328d16157cec34a3ebccfd9dfe2221c6",
}
TIMESTAMP = "http://timestamp.digicert.com"


def sign(path, thumbprint):
    subprocess.run(["signtool", "sign", "/sha1", thumbprint, "/fd", "SHA256",
                    "/tr", TIMESTAMP, "/td", "SHA256", str(path)], check=True)
    subprocess.run(["signtool", "verify", "/pa", "/all", "/tw", str(path)], check=True)


def sign_payload(out, thumbprint):
    for name in APP_FILES:
        if not (out / name).is_file():
            raise FileNotFoundError(name)
    for name, digest in SQLITE_FILES.items():
        if hashlib.sha256((out / name).read_bytes()).hexdigest() != digest:
            raise RuntimeError(f"Unbekannte SQLite-Datei {name}. Signierung abgebrochen.")

    targets = [out / name for name in (*APP_FILES, *SQLITE_FILES)]
    # Never re-sign unknown dependencies. Require valid vendor signatures instead.
    for path in sorted(out.rglob("*")):
        if path.is_file() and path.suffix.lower() in (".dll", ".exe") and path not in targets:
            subprocess.run(["signtool", "verify", "/pa", "/all", str(path)], check=True)
    for path in targets:
        sign(path, thumbprint)


def build(stage, thumbprint, msi=False, local_test=False):
    out = stage / "publish"
    options = ["-p:LocalTest=true", "-p:DebugType=None"] if local_test else []
    subprocess.run(["dotnet", "publish", str(ROOT / "Desktop"), "-c", "Release",
                    "-r", "win-x64", "--self-contained", "true", *options, "-o", str(out)], check=True)
    if any(out.rglob("*WebView*")) or b"SysDatIQ.index.html" in (out/"SysDatIQ.dll").read_bytes():
        raise RuntimeError("Das Windows-Paket darf keine WebView enthalten.")
    for name in ("SysDatIQ.exe", "SysDatIQ.dll", "Core.dll", "PresentationFramework.dll", "e_sqlite3.dll", "hostfxr.dll"):
        if not (out/name).is_file():
            raise RuntimeError("Fehlende Programmdatei: " + name)
    shutil.copyfile(ROOT / "Setup.nsi", stage / "Setup.nsi")
    with (stage / "uninstall.generated.nsh").open("w", encoding="utf-8") as script:
        for path in sorted(out.rglob("*"), reverse=True):
            if path.suffix == ".pdb":
                continue
            name = str(path.relative_to(out)).replace("/", "\\")
            action = "RMDir" if path.is_dir() else "Delete"
            print(f'{action} "$INSTDIR\\{name}"', file=script)
    flags = ["-DUNSIGNED_TEST"]
    suffix = "-TEST-UNSIGNIERT"
    if thumbprint:
        sign_payload(out, thumbprint)
        flags = ["-DSIGN_CERT=" + thumbprint, "-DTIMESTAMP_URL=" + TIMESTAMP]
        suffix = ""
    if local_test:
        flags.append("-DLOCAL_TEST")
        if "SysDatIQ-Lokaltest".encode("utf-16le") not in (out/"SysDatIQ.dll").read_bytes():
            raise RuntimeError("Lokaler Testmodus fehlt.")
    ext = "msi" if msi else "exe"
    installer = stage / f"SysDatIQ-Setup-{VERSION}.{ext}"
    if msi:
        from installer_msi import create_msi
        create_msi(out, installer, VERSION)
    else:
        subprocess.run(["makensis", "-V2", "-DAPP_VERSION=" + VERSION, *flags, "Setup.nsi"], cwd=stage, check=True)
    if thumbprint:
        sign(installer, thumbprint)
    dest = ROOT / f"SysDatIQ-Setup-{VERSION}{suffix}.{ext}"
    if local_test:
        dest = ROOT / f"SysDatIQ-Lokaltest-{VERSION}-x64-Setup{suffix}.exe"
    digest = hashlib.sha256(installer.read_bytes()).hexdigest()
    installer.replace(dest)
    dest.with_suffix("."+ext+".sha256").write_text(f"{digest}  {dest.name}\n", encoding="ascii")
    print(dest.name, digest)


def main():
    parser = argparse.ArgumentParser()
    install = parser.add_mutually_exclusive_group()
    install.add_argument("--local-test", action="store_true", help="Separater NSIS-Lokaltest mit optionaler Beispielakte")
    install.add_argument("--msi", action="store_true", help="Windows Installer mit wixl erstellen")
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--unsigned-test", action="store_true", help="Nur für interne Tests")
    mode.add_argument("--sign-cert", help="Fingerabdruck des Windows-Code-Signing-Zertifikats")
    args = parser.parse_args()
    if args.sign_cert is not None:
        if not re.fullmatch("[0-9A-Fa-f]{40}", args.sign_cert):
            parser.error("Ungültiger Zertifikatfingerabdruck.")
        if os.name != "nt" or not shutil.which("signtool"):
            parser.error("Windows mit SignTool aus dem Windows SDK erforderlich.")
    with tempfile.TemporaryDirectory(dir=ROOT, prefix=".package-") as folder:
        build(Path(folder), args.sign_cert, args.msi, args.local_test)


if __name__ == "__main__":
    main()
