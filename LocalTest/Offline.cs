using System.Windows.Controls;

namespace SysDatIQ;

sealed partial class MainWindow
{
    internal const string DataDirectory="SysDatIQ-Lokaltest";
    TextBlock? versionNote;
    static void OnLoginUpdates() { }

    void UpdateStatus()
    {
        if(versionNote!=null)versionNote.Text="Lokaltest · "+Program.Version;
    }

    void UpdatePanel()
    {
        var box=Card(body);
        Text(box,"Lokaler Test",20);
        Text(box,"Updates sind in dieser Testfassung deaktiviert. Verwende nur erfundene Daten. Die Testdaten liegen im separaten Ordner SysDatIQ-Lokaltest. In der Sandbox sind sie temporär.",14,muted);
    }
}
