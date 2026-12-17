"""Build an explicitly unsigned test package or a verified Authenticode package."""
import argparse
import hashlib
import os
from pathlib import Path
import re
import shutil
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parent
TIMESTAMP = "http://timestamp.digicert.com"


def sign(path, thumbprint):
    subprocess.run(["signtool", "sign", "/sha1", thumbprint, "/fd", "SHA256",
                    "/tr", TIMESTAMP, "/td", "SHA256", str(path)], check=True)
    subprocess.run(["signtool", "verify", "/pa", "/all", "/tw", str(path)], check=True)


def build(stage, thumbprint, msi=False):
    out = stage / "publish"
    subprocess.run(["dotnet", "publish", str(ROOT / "Desktop"), "-c", "Release",
                    "-r", "win-x64", "--self-contained", "true", "-o", str(out)], check=True)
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
        for name in ("SysDatIQ.exe", "SysDatIQ.dll", "Core.dll"):
            sign(out / name, thumbprint)
        flags = ["-DSIGN_CERT=" + thumbprint, "-DTIMESTAMP_URL=" + TIMESTAMP]
        suffix = ""
    if msi:
        from installer_msi import create_msi
        create_msi(out, stage / "SysDatIQ-Setup-0.3.msi")
    else:
        subprocess.run(["makensis", "-V2", *flags, "Setup.nsi"], cwd=stage, check=True)
    ext = "msi" if msi else "exe"
    installer = stage / f"SysDatIQ-Setup-0.3.{ext}"
    if thumbprint:
        sign(installer, thumbprint)
    dest = ROOT / f"SysDatIQ-Setup-0.3{suffix}.{ext}"
    if msi and thumbprint:
        dest = ROOT / "SysDatIQ-Setup-0.3.0.msi"
    digest = hashlib.sha256(installer.read_bytes()).hexdigest()
    installer.replace(dest)
    dest.with_suffix("."+ext+".sha256").write_text(f"{digest}  {dest.name}\n", encoding="ascii")
    print(dest.name, digest)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--msi", action="store_true", help="Windows Installer mit wixl erstellen")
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
        build(Path(folder), args.sign_cert, args.msi)


if __name__ == "__main__":
    main()
