"""Standard Windows Installer database. Per-user, no custom actions."""
from xml.etree.ElementTree import Element, SubElement, ElementTree
from uuid import UUID, uuid5
from hashlib import sha256
import subprocess

FAMILY = UUID("5e944033-6213-4ba9-8dbb-c3275431ea47")


def create_msi(out, dest, version):
    root = Element("Wix", xmlns="http://schemas.microsoft.com/wix/2006/wi")
    product = SubElement(root, "Product", Id="*", Manufacturer="SysDatIQ",
                         Name="SysDatIQ Energiemanager", Version=version, Language="1031",
                         UpgradeCode=str(FAMILY).upper())
    SubElement(product, "Package", InstallerVersion="500", Compressed="yes", InstallScope="perUser")
    SubElement(product, "Media", Id="1", Cabinet="SysDatIQ.cab", EmbedCab="yes")
    SubElement(product, "MajorUpgrade", DowngradeErrorMessage="Eine neuere Version ist bereits installiert.")
    base = SubElement(product, "Directory", Id="TARGETDIR", Name="SourceDir")
    local = SubElement(base, "Directory", Id="LocalAppDataFolder")
    programs = SubElement(local, "Directory", Id="Programs", Name="Programs")
    app = SubElement(programs, "Directory", Id="INSTALLDIR", Name="SysDatIQ-WPF")
    desktop = SubElement(base, "Directory", Id="DesktopFolder")
    menu = SubElement(base, "Directory", Id="ProgramMenuFolder")
    feature = SubElement(product, "Feature", Id="Energy", Title="SysDatIQ", Level="1")

    def component(parent, key):
        ident = "C" + sha256(key.encode()).hexdigest()[:32]
        node = SubElement(parent, "Component", Id=ident, Guid=str(uuid5(FAMILY, key)).upper(), Win64="yes")
        SubElement(feature, "ComponentRef", Id=ident)
        return node

    def files(parent, directory):
        for path in sorted(directory.iterdir()):
            if path.suffix.lower() in (".pdb", ".xml"):
                continue
            key = path.relative_to(out).as_posix()
            ident = sha256(key.encode()).hexdigest()[:32]
            if path.is_dir():
                files(SubElement(parent, "Directory", Id="D"+ident, Name=path.name), path)
            else:
                node = component(parent, key)
                SubElement(node, "File", Id="F"+ident, Name=path.name,
                           Source="publish/"+key, KeyPath="yes")
    files(app, out)
    for folder in (desktop, menu):
        key = folder.attrib["Id"]
        node = component(folder, key)
        SubElement(node, "Shortcut", Id="Link"+key, Name=f"SysDatIQ Energiemanager {version}",
                   Target="[INSTALLDIR]SysDatIQ.exe", WorkingDirectory="INSTALLDIR")
        SubElement(node, "RegistryValue", Root="HKCU", Key=r"Software\SysDatIQ\Desktop",
                   Name=key, Value="1", Type="integer", KeyPath="yes")
    spec = dest.with_suffix(".wxs")
    ElementTree(root).write(spec, encoding="utf-8", xml_declaration=True)
    subprocess.run(["wixl", "-a", "x64", "-o", dest.name, spec.name], cwd=out.parent, check=True)
