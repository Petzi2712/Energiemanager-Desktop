using Energy;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace SysDatIQ;

sealed partial class MainWindow
{
    static readonly Version Installed=typeof(MainWindow).Assembly.GetName().Version!;
    static readonly string Offline=Path.Combine(Program.Root,"keine-updates");
    Release? available;
    bool checking,started;
    string status="Noch keine Suche in dieser Sitzung.";
    TextBlock? updateNote,versionNote;
    Button? install,check;

    internal const string DataDirectory="SysDatIQ";

    void OnLoginUpdates()
    {
        if(!started && !File.Exists(Offline)){started=true;_ = CheckUpdates();}
    }

    void UpdatePanel()
    {
        var box=Card(body);
        Text(box,"Softwareupdates",20);
        Text(box,$"Installiert  ·  {Installed.ToString(3)} für Windows x64",14,muted);
        updateNote=Text(box,status);
        var buttons=Add(box,new WrapPanel());
        check=ActionButton(buttons,"Jetzt suchen",()=>_ = CheckUpdates());
        install=ActionButton(buttons,"Update installieren",()=>_ = InstallUpdate(),true);
        var auto=Add(box,new CheckBox{Content="Nach der Anmeldung auf GitHub nach Updates suchen",
            Margin=new Thickness(5,16,5,4),IsChecked=!File.Exists(Offline)});
        auto.Click+=(_,_)=>Guard(()=>{
            try{
                if(auto.IsChecked==true)File.Delete(Offline);
                else File.WriteAllText(Offline,"");
            }finally{auto.IsChecked=!File.Exists(Offline);}
        });
        Text(box,"GitHub erhält die Webanfrage ohne Kunden- oder Anmeldedaten. Installation nur nach Bestätigung.",13,muted);
        UpdateStatus();
    }

    void UpdateStatus()
    {
        if(versionNote!=null)versionNote.Text=available==null?"Version "+Installed.ToString(2)+"   ·   Testbetrieb":"Update "+available.Version+" verfügbar";
        if(updateNote!=null)updateNote.Text=status;
        if(check!=null)check.IsEnabled=!checking;
        if(install!=null)install.Visibility=available!=null&&!checking?Visibility.Visible:Visibility.Collapsed;
    }

    async Task CheckUpdates()
    {
        if(checking)return;
        checking=true;
        status="Suche auf GitHub …";UpdateStatus();
        try
        {
            available=await Release.CheckAsync(Installed);
            status=available==null?"Keine neuere signierte Version verfügbar.":
                $"Version {available.Version} verfügbar  ·  {available.Size/1048576d:N1} MiB";
        }
        catch(Exception ex)
        {
            available=null;
            status=ex is System.Net.Http.HttpRequestException or OperationCanceledException
                ?"GitHub nicht erreichbar. Bitte später erneut versuchen.":"Updateinformationen konnten nicht geprüft werden.";
        }
        finally{checking=false;UpdateStatus();}
    }

    async Task InstallUpdate()
    {
        if(checking || available is not {} release)return;
        if(MessageBox.Show(this,$"Version {release.Version} herunterladen und nach der Prüfung SysDatIQ schließen? Windows Installer aktualisiert die Anwendung. Die Datenbank bleibt erhalten. Sichere deine Daten vor dem Update.",
            "Softwareupdate",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
        DirectoryInfo? staging=null;
        using var cancel=new CancellationTokenSource(TimeSpan.FromMinutes(5));
        void Stop(object? sender,EventArgs e)=>cancel.Cancel();
        Closed+=Stop;
        try
        {
            IsEnabled=false;checking=true;status="Update wird heruntergeladen und geprüft …";UpdateStatus();
            staging=Directory.CreateTempSubdirectory("SysDatIQ-");
            string path=Path.Combine(staging.FullName,release.Name);
            await release.DownloadAsync(path,cancel.Token);
            File.WriteAllText(path+":Zone.Identifier","[ZoneTransfer]\r\nZoneId=3\r\nHostUrl="+release.Url+"\r\n");
            using var guard=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read);
            await release.VerifyAsync(guard,cancel.Token);
            await Task.Run(()=>Installer.Verify(path,release),cancel.Token);
            cancel.Token.ThrowIfCancellationRequested();
            Process.Start(new ProcessStartInfo(path){UseShellExecute=true,Verb="open"});
            staging=null;
            Close();
        }
        catch(Exception ex)
        {
            status=ex is InvalidDataException ? ex.Message : "Update abgebrochen. Download, Windows-Signatur und Installationsrechte prüfen.";
        }
        finally
        {
            Closed-=Stop;
            IsEnabled=true;checking=false;UpdateStatus();
            try{staging?.Delete(true);}catch(IOException){}catch(UnauthorizedAccessException){}
        }
    }
}
