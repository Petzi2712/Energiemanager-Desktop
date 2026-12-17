using System.Net.Http;
using System.IO;
using System.Windows;
using Microsoft.Web.WebView2.Wpf;
using Microsoft.Web.WebView2.Core;
using Microsoft.Win32;
using System.Text.Json;
using System.Text.Json.Nodes;
using Energy;

static class Program
{
    static readonly string Root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"SysDatIQ");
    [STAThread]
    static void Main(){
        using var mutex=new Mutex(true,"Local\\SysDatIQ-Energy",out bool first);
        if(!first){ MessageBox.Show("SysDatIQ läuft bereits.");return;}
        Directory.CreateDirectory(Root);
        var app=new Application();
        var web=new WebView2();
        var window=new Window{Content=web,Title="SysDatIQ Energiemanager · Entwicklung 0.1",Width=1240,Height=820,MinWidth=720,MinHeight=540};
        using var store=new Store(Path.Combine(Root,"energie.db"));
        window.Loaded+=async (_,_)=>{
            try{
                await web.EnsureCoreWebView2Async(await CoreWebView2Environment.CreateAsync(null,Path.Combine(Root,"Web")));
                var core=web.CoreWebView2;
                core.Settings.AreDevToolsEnabled=false;
                core.Settings.AreDefaultContextMenusEnabled=false;
                core.NewWindowRequested+=(_,e)=>e.Handled=true;
                bool started=false,busy=false;
                core.NavigationStarting+=(_,e)=>{e.Cancel=started;started=true;};
                core.WebMessageReceived+=async (_,e)=>{
                    if(busy)return;
                    busy=true;
                    try{
                        var q=JsonNode.Parse(e.WebMessageAsJson)!.AsObject();
                        var result=await Handle(store,q,core);
                        core.PostWebMessageAsJson(JsonSerializer.Serialize(result));
                    }catch(Exception ex){
                        var error=ex switch{
                            InvalidDataException=>ex.Message,
                            System.Security.Cryptography.CryptographicException=>"Kennwort falsch oder Sicherung beschädigt.",
                            HttpRequestException or TaskCanceledException=>"Lokales Ollama nicht erreichbar. Dienst und Modell prüfen.",
                            _=>"Vorgang fehlgeschlagen. Angaben, Speicherplatz, Dateinamen und Zugriffsrechte prüfen."
                        };
                        core.PostWebMessageAsJson(JsonSerializer.Serialize(new{error}));
                    }finally{busy=false;}
                };
                using var reader=new StreamReader(typeof(Program).Assembly.GetManifestResourceStream("SysDatIQ.index.html")!);
                core.NavigateToString(reader.ReadToEnd());
            }catch{MessageBox.Show("Start fehlgeschlagen. Bitte WebView2 Runtime und Installation prüfen.");window.Close();}
        };
        app.Run(window);
    }

    static async Task<object> Handle(Store db,JsonObject q,CoreWebView2 core){
        long.TryParse(q.Field("customer"),out var id);
        var data=q["data"]?.AsObject()??new();
        var password=data["pass"]?.ToString()??"";
        switch(q.Field("action")){
            case "init":db.Logout();return new{configured=db.Configured};
            case "setup":case "login":db.Login(data.Field("user"),password,q.Field("action")=="setup");
                if(q.Field("action")=="login"){
                    try{db.DailyBackup(Path.Combine(Root,"Sicherungen"),password);}
                    catch{MessageBox.Show("Tägliche Sicherung fehlgeschlagen. Bitte Speicherplatz prüfen und manuell sichern.");}
                }
                break;
            case "view":break;
            case "save":id=db.Save(id,q.Field("kind"),data);break;
            case "csv":
                var csv=new OpenFileDialog{Filter="CSV|*.csv"};
                if(csv.ShowDialog()==true){
                    var text=File.ReadAllText(csv.FileName);
                    int n=db.Import(id,data.Field("messstelle"),text,false);
                    if(MessageBox.Show($"{n} geprüfte Werte importieren?\n"+string.Join("\n",text.Split('\n').Take(6)),"Importvorschau",MessageBoxButton.YesNo)==MessageBoxResult.Yes)
                        db.Import(id,data.Field("messstelle"),text,true);
                }
                break;
            case "draft":await db.Draft(id,data.Field("modell"));break;
            case "attach":
                var file=new OpenFileDialog{Filter="Belege|*.pdf;*.jpg;*.jpeg;*.png"};
                if(file.ShowDialog()==true){
                    Domain.Require(new FileInfo(file.FileName).Length<=20971520,"Maximal 20 MiB.");
                    db.Save(id,"Dokument",new(){["name"]=file.SafeFileName},File.ReadAllBytes(file.FileName));
                }
                break;
            case "extract":
                var bytes=db.Document(id,long.Parse(data.Field("id")));
                var save=new SaveFileDialog{FileName=Path.GetFileName(data.Field("name"))};
                if(save.ShowDialog()==true){using var output=new FileStream(save.FileName,FileMode.CreateNew);output.Write(bytes);}
                break;
            case "print":core.ShowPrintUI();break;
            case "backup":
                var backup=new SaveFileDialog{Filter="SysDatIQ|*.backup",FileName=$"Energie-{DateTime.Now:yyyyMMdd-HHmmss}.backup"};
                if(backup.ShowDialog()==true){db.Backup(backup.FileName,password);MessageBox.Show("Sicherung gespeichert.");}
                break;
            case "restore":
                var source=new OpenFileDialog{Filter="SysDatIQ|*.backup"};
                var dest=new SaveFileDialog{Filter="SQLite|*.db",FileName="Wiederherstellung.db"};
                if(source.ShowDialog()==true && dest.ShowDialog()==true){
                    Store.Restore(source.FileName,dest.FileName,password);
                    MessageBox.Show("Integrität geprüft. Separate Datenbank erstellt. Der aktive Bestand bleibt unverändert.");
                }
                return new{configured=db.Configured};
            default:throw new InvalidDataException("Unbekannte Aktion.");
        }
        return db.View(id);
    }
}
