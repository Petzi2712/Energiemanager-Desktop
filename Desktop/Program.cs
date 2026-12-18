using Energy;
using Microsoft.Win32;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Markup;

namespace SysDatIQ;

static class Program
{
    internal static readonly string Version = typeof(Program).Assembly.GetName().Version!.ToString(3);
    internal static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), MainWindow.DataDirectory);

    [STAThread]
    static int Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
        CultureInfo.CurrentUICulture = CultureInfo.CurrentCulture;
        using var mutex = new Mutex(true, @"Local\SysDatIQ-Energy", out bool first);
        if (!first) { MessageBox.Show("SysDatIQ läuft bereits."); return 1; }
        try
        {
            Directory.CreateDirectory(Root);
            using var store = new Store(Path.Combine(Root, "energie.db"));
            var app = new Application();
            return app.Run(new MainWindow(store));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Start fehlgeschlagen. Datenordner und Installation prüfen.\n" + ex.GetType().Name,
                "SysDatIQ", MessageBoxButton.OK, MessageBoxImage.Error);
            return 1;
        }
    }
}

sealed partial class MainWindow : Window
{
    readonly Store db;
    long customer;
    int page, step, historyPage;
    JsonObject[] customers = [], rows = [];
    string user = "";
    StackPanel body = new();
    readonly Brush ink = ColorBrush("#182C39"), teal = ColorBrush("#00785E"), navy = ColorBrush("#112C34");
    static Brush ColorBrush(string color) => (Brush)new BrushConverter().ConvertFromString(color)!;
    static readonly string[] Pages = ["Übersicht", "Kundenverwaltung", "Erstaufnahme", "Anlagenkataster",
        "Zähleranlagenbaum", "Fuhrpark", "Dateneingang", "Verbrauch und Analyse", "Energiekosten",
        "KI-Assistent", "Maßnahmenmanagement", "Berichte", "Kaufmännisch", "Aufgaben und Termine",
        "Dokumentenverwaltung", "Änderungsprotokoll", "Administration"];
    static readonly string[] Interview = ["Notiz", "Standort", "Gebäude", "Messstelle", "Anlage", "Abschluss"];

    public MainWindow(Store store)
    {
        db = store;
        Title = $"SysDatIQ Energiemanager · {Program.Version}";
        Language = XmlLanguage.GetLanguage("de-DE");
        Width = Math.Min(1300, SystemParameters.WorkArea.Width);
        Height = Math.Min(870, SystemParameters.WorkArea.Height);
        MinWidth = 740; MinHeight = 520;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Background = ColorBrush("#F1F5F7");
        Foreground = ink;
        FontFamily = new FontFamily(new Uri("pack://application:,,,/"), "./Fonts/#Inter, Segoe UI, DejaVu Sans");
        Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("/SysDatIQ;component/Theme.xaml", UriKind.Relative) });
        foreach(var type in new[]{typeof(PasswordBox),typeof(TextBox),typeof(Button),typeof(ComboBox),typeof(Expander),typeof(CheckBox)})
        {
            var style=new Style(type,TryFindResource(type) as Style);
            style.Setters.Add(new Setter(Control.FontFamilyProperty,FontFamily));
            Resources[type]=style;
        }
        FontSize = 14;
        UseLayoutRounding=true;
        TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
        TextOptions.SetTextRenderingMode(this,TextRenderingMode.ClearType);
        SizeChanged+=(_,_)=>Adapt();
        LoginScreen();
    }

    static T Add<T>(Panel parent, T item) where T : UIElement { parent.Children.Add(item); return item; }
    TextBlock Text(Panel parent, string value, double size = 15, Brush? color = null) =>
        Add(parent, new TextBlock
        {
            Text = value,
            FontSize = size,
            Foreground = color ?? ink,
            FontWeight = size >= 18 ? FontWeights.SemiBold : FontWeights.Normal,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(4, 5, 4, 7)
        });
    static StackPanel Card(Panel parent)
    {
        var box = new StackPanel();
        Add(parent, new Border
        {
            Background = Brushes.White,
            Padding = new Thickness(20), BorderBrush=ColorBrush("#E0E7EA"),BorderThickness=new Thickness(1),
            CornerRadius = new CornerRadius(12),
            Margin = new Thickness(0, 0, 0, 16),
            Child = box
        });
        return box;
    }
    Button ActionButton(Panel panel, string title, Action click, bool primary = false)
    {
        var b = Add(panel, new Button
        {
            Content = title, FontSize=13,
            MinHeight = 42,
            Margin = new Thickness(3),
            BorderThickness = new Thickness(1),
            BorderBrush = primary ? teal : ColorBrush("#C9D8DF"),
            Padding = new Thickness(14, 7, 14, 7),
            HorizontalAlignment = HorizontalAlignment.Left,
            Background = primary ? teal : Brushes.White,
            Foreground = primary ? Brushes.White : ink,
            FontWeight = FontWeights.SemiBold
        });
        b.Click += (_, _) => Guard(click);
        return b;
    }
    void Guard(Action action)
    {
        try { action(); }
        catch (Exception ex) { Error(ex); }
    }
    void Error(Exception ex)
    {
        var message = ex switch
        {
            InvalidDataException => ex.Message,
            System.Security.Cryptography.AuthenticationTagMismatchException => "Sicherungskennwort falsch oder Sicherung beschädigt.",
            System.Security.Cryptography.CryptographicException => "Kryptografievorgang fehlgeschlagen. Windows-Version und Systemprotokoll prüfen.",
            IOException => "Datei nicht verfügbar. Freien Speicher, Dateinamen und Zugriffsrechte prüfen.",
            System.Net.Http.HttpRequestException or TaskCanceledException => "Ollama nicht erreichbar. Lokales Modell und Dienst prüfen.",
            _ => "Vorgang fehlgeschlagen. Angaben und Berechtigungen prüfen. (" + ex.GetType().Name + ")"
        };
        MessageBox.Show(this, message, "SysDatIQ", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
    static ScrollViewer Scroll(UIElement item) => new()
    {
        Content = item,
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
    };

    void LoginScreen()
    {
        body = new StackPanel();
        db.Logout();
        customer = page = step = historyPage = 0;
        customers = []; rows = []; user = "";
        bool setup = !db.Configured;
        var center = new StackPanel {Width=438,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(30)};
        Background=canvas;
        Brand(center);
        var box=Card(center);
        Text(box,setup?"Arbeitsplatz einrichten":"Willkommen zurück",24);
        Text(box,setup?"Lege dein persönliches Administratorkonto an.":"Melde dich an, um deine Kundenakten zu öffnen.",14,muted);
        Text(box,"Benutzername",13);
        var name = Add(box, new TextBox { Padding = new Thickness(8) });
        Text(box, "Kennwort · mindestens 12 Zeichen");
        var pass = Add(box, new PasswordBox { Padding = new Thickness(8), Margin = new Thickness(0, 0, 0, 12) });
#if LOCAL_TEST
        var sample = setup ? Add(box, new CheckBox { Content="Testkunden mit 29 Ablesungen anlegen",
            IsChecked=true, Margin=new Thickness(4,4,4,12) }) : null;
        Text(box,"Nur Testdaten verwenden. Die Testdaten liegen im separaten Ordner SysDatIQ-Lokaltest. In der Sandbox sind sie temporär.",12,muted);
#endif
        ActionButton(box, setup ? "Konto einrichten" : "Anmelden", () =>
        {
            db.Login(name.Text.Trim(), pass.Password, setup);
            if (!setup) try { db.DailyBackup(Path.Combine(Program.Root, "Sicherungen"), pass.Password); }
                catch { MessageBox.Show(this, "Tagessicherung fehlgeschlagen. Bitte manuell sichern."); }
            pass.Clear();
#if LOCAL_TEST
            if (sample?.IsChecked == true)
            {
                try { SelectCustomer(Sample.Create(db,DateTimeOffset.UtcNow)); }
                catch { LoginScreen(); throw; }
                return;
            }
#endif
            OnLoginUpdates();
            Reload();
        }, true).IsDefault = true;
        var recovery = new StackPanel();
        Add(box, new Expander { Header = "Sicherung separat wiederherstellen", Content = recovery, Margin = new Thickness(4, 15, 4, 4) });
        BackupForm(recovery, true);
        Text(center,$"Lokale Datenbank    /    Version {Program.Version}    /    Testbetrieb",12,muted);
        Content = Scroll(center);
        name.Loaded += (_, _) => name.Focus();
    }

    IEnumerable<JsonObject> Of(string kind) => rows.Where(r => r.Field("art") == kind);
    static long Id(JsonObject r) => long.Parse(r.Field("id"));
    string NameOf(JsonObject r) => "#" + Id(r) + "  " + (r.Field("name") != "" ? r.Field("name") : r.Field("art"));
    void Reload()
    {
        var data = JsonSerializer.SerializeToNode(db.View(customer))!.AsObject();
        user = data.Field("user");
        customers = data["customers"]!.AsArray().Select(x => x!.AsObject()).ToArray();
        rows = data["rows"]!.AsArray().Select(x => x!.AsObject()).ToArray();
        ShowPage();
    }
    void SelectCustomer(long id)
    {
        customer = id; page = historyPage = 0; meterId=0; duration=30; chartMode=0;
        Reload();
    }
    void Navigate(int index)
    {
        page = index; historyPage = 0;
        if (page == 2)
        {
            step = Array.FindIndex(Interview, k => !Of(k).Any());
            if (step < 0) step = Interview.Length - 1;
        }
        ShowPage();
    }
}
