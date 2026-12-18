"""Exercise the release signing plan on files extracted from the unsigned test MSI."""
from pathlib import Path
import struct
import subprocess
import sys
import tempfile
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
import package


def has_certificate_table(path):
    # Inventory only. Actual Authenticode validation runs in SignTool on Windows.
    data = path.read_bytes()
    offset = struct.unpack_from("<I", data, 60)[0]
    assert data[offset:offset+4] == b"PE\0\0"
    header = offset + 24
    directory = {0x10b: 96, 0x20b: 112}[struct.unpack_from("<H", data, header)[0]]
    start, size = struct.unpack_from("<II", data, header + directory + 4*8)
    return start > 0 and size >= 8 and start + size <= len(data)


with tempfile.TemporaryDirectory() as folder:
    subprocess.run(["msiextract", "-C", folder, sys.argv[1]], check=True, stdout=subprocess.DEVNULL)
    root = next(Path(folder).rglob("SysDatIQ.exe")).parent
    binaries = {f for f in root.rglob("*") if f.suffix.lower() in (".exe", ".dll")}
    unsigned = {f for f in binaries if not has_certificate_table(f)}
    assert unsigned == {root/name for name in (*package.APP_FILES, *package.SQLITE_FILES)}
    with patch("package.subprocess.run") as tool:
        package.sign_payload(root, "TEST")
        calls = [c.args[0] for c in tool.call_args_list]
        assert all(c.kwargs["check"] for c in tool.call_args_list)
        assert {Path(cmd[-1]) for cmd in calls if cmd[1] == "sign"} == unsigned
        assert {Path(cmd[-1]) for cmd in calls if cmd[1] == "verify"} == binaries

    # A failed vendor verification must stop the build before any signing.
    with patch("package.subprocess.run", side_effect=subprocess.CalledProcessError(1, "signtool")) as tool:
        try:
            package.sign_payload(root, "TEST")
        except subprocess.CalledProcessError:
            assert tool.call_count == 1 and tool.call_args.args[0][1] == "verify"
        else:
            raise AssertionError("Invalid vendor signature accepted")

    (root/"e_sqlite3.dll").write_bytes(b"modified")
    with patch("package.subprocess.run") as tool:
        try:
            package.sign_payload(root, "TEST")
        except RuntimeError as err:
            assert "e_sqlite3.dll" in str(err)
            tool.assert_not_called()
        else:
            raise AssertionError("Modified SQLite accepted")
    print(f"SignTool simulation passed for {len(binaries)} binaries, {len(unsigned)} to sign.")
