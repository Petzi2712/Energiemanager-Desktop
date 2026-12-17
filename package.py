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


def build(stage, thumbprint):
    out = stage / "publish"
    subprocess.run(["dotnet", "publish", str(ROOT / "Desktop"), "-c", "Release",
                    "-r", "win-x64", "--self-contained", "true", "-o", str(out)], check=True)
    if b"SysDatIQ.index.html" not in (out / "SysDatIQ.dll").read_bytes():
        raise RuntimeError("Eingebettete Oberfläche fehlt.")
    packages = Path(os.environ.get("NUGET_PACKAGES", Path.home() / ".nuget/packages"))
    for name in ("LICENSE.txt", "NOTICE.txt"):
        shutil.copyfile(packages / "microsoft.web.webview2/1.0.4402.50" / name,
                        out / ("WebView2-" + name))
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
    subprocess.run(["makensis", "-V2", *flags, "Setup.nsi"], cwd=stage, check=True)
    installer = stage / "SysDatIQ-Setup-0.1.exe"
    if thumbprint:
        sign(installer, thumbprint)
    dest = ROOT / f"SysDatIQ-Setup-0.1{suffix}.exe"
    digest = hashlib.sha256(installer.read_bytes()).hexdigest()
    installer.replace(dest)
    dest.with_suffix(".exe.sha256").write_text(f"{digest}  {dest.name}\n", encoding="ascii")
    print(dest.name, digest)


def main():
    parser = argparse.ArgumentParser()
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
        build(Path(folder), args.sign_cert)


if __name__ == "__main__":
    main()
