using System.Diagnostics;
using System.Windows.Controls;

namespace SysDatIQ;

// Only linked into the Microsoft Store build. Keep its data independent of the MSI.
sealed partial class MainWindow
{
    internal const string DataDirectory="SysDatIQ-Store";
    TextBlock? versionNote;
    static void OnLoginUpdates() { } // Windows manages Store updates.

    void UpdateStatus()
    {
        if(versionNote!=null)versionNote.Text="Microsoft Store · Testbetrieb";
    }

    void UpdatePanel()
    {
        var box=Card(body);
        Text(box,"Softwareupdates",20);
        Text(box,"Der Microsoft Store verwaltet diese Installation. In der Bibliothek kannst du nach Updates suchen.");
        ActionButton(box,"Store-Bibliothek öffnen",()=>
            Process.Start(new ProcessStartInfo("ms-windows-store://downloadsandupdates"){UseShellExecute=true}));
        Text(box,"Vor einer Deinstallation die Testdaten außerhalb des App-Ordners sichern. Windows kann beim Entfernen der App auch ihre Daten löschen.",13,muted);
    }
}
