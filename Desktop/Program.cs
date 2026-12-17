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
    internal static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SysDatIQ");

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
    readonly Brush ink = ColorBrush("#102D40"), teal = ColorBrush("#006C59"), navy = ColorBrush("#0C2839");
    static Brush ColorBrush(string color) => (Brush)new BrushConverter().ConvertFromString(color)!;
    static readonly string[] Pages = ["Übersicht", "Kundenverwaltung", "Erstaufnahme", "Anlagenkataster",
        "Zähleranlagenbaum", "Fuhrpark", "Dateneingang", "Verbrauch und Analyse", "Energiekosten",
        "KI-Assistent", "Maßnahmenmanagement", "Berichte", "Kaufmännisch", "Aufgaben und Termine",
        "Dokumentenverwaltung", "Änderungsprotokoll", "Administration"];
    static readonly string[] Interview = ["Notiz", "Standort", "Gebäude", "Messstelle", "Anlage", "Abschluss"];

    public MainWindow(Store store)
    {
        db = store;
        Title = "SysDatIQ Energiemanager · 0.2";
        Language = XmlLanguage.GetLanguage("de-DE");
        Width = Math.Min(1300, SystemParameters.WorkArea.Width);
        Height = Math.Min(870, SystemParameters.WorkArea.Height);
        MinWidth = 740; MinHeight = 520;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Background = ColorBrush("#F1F5F7");
        Foreground = ink;
        FontFamily = new[] { "Segoe UI", "DejaVu Sans", "Tahoma" }.Select(name =>
            Fonts.SystemFontFamilies.FirstOrDefault(f => f.Source == name)).FirstOrDefault(f => f != null) ?? SystemFonts.MessageFontFamily;
        foreach (var type in new[] { typeof(PasswordBox), typeof(TextBox), typeof(Button), typeof(DatePicker), typeof(ComboBox), typeof(Expander) })
        {
            var style = new Style(type);
            style.Setters.Add(new Setter(Control.FontFamilyProperty, FontFamily));
            Resources.Add(type, style);
        }
        FontSize = 15;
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
            Padding = new Thickness(18),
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
            Content = title,
            MinHeight = 40,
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
        var center = new StackPanel { Width = 460, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(24) };
        Background = navy;
        Text(center, "SysDatIQ   /   Energiemanager", 25, Brushes.White);
        Text(center, "Energie verstehen. Effizienz gestalten.", 17, ColorBrush("#86E2C7"));
        var box = Card(center);
        Text(box, setup ? "Administrator einrichten" : "Willkommen zurück", 23);
        Text(box, "Benutzername");
        var name = Add(box, new TextBox { Padding = new Thickness(8) });
        Text(box, "Kennwort · mindestens 12 Zeichen");
        var pass = Add(box, new PasswordBox { Padding = new Thickness(8), Margin = new Thickness(0, 0, 0, 12) });
        ActionButton(box, setup ? "Konto einrichten" : "Anmelden", () =>
        {
            db.Login(name.Text.Trim(), pass.Password, setup);
            if (!setup) try { db.DailyBackup(Path.Combine(Program.Root, "Sicherungen"), pass.Password); }
                catch { MessageBox.Show(this, "Tagessicherung fehlgeschlagen. Bitte manuell sichern."); }
            pass.Clear();
            Reload();
        }, true).IsDefault = true;
        var recovery = new StackPanel();
        Add(box, new Expander { Header = "Sicherung separat wiederherstellen", Content = recovery, Margin = new Thickness(4, 15, 4, 4) });
        BackupForm(recovery, true);
        Text(center, "Entwicklungsstand 0.2   ·   Nur Testdaten verwenden", 13, Brushes.White);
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
        customer = id; page = historyPage = 0;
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
    void ShowPage()
    {
        Background = ColorBrush("#F1F5F7");
        var shell = new DockPanel();
        var menu = new StackPanel { Margin = new Thickness(10, 12, 10, 20) };
        var sidebar = new Border { Width = 256, Background = navy, Child = Scroll(menu) };
        DockPanel.SetDock(sidebar, Dock.Left); Add(shell, sidebar);
        Text(menu, "SysDatIQ", 25, Brushes.White);
        Text(menu, "ENERGIEMANAGER    /    0.2", 12, ColorBrush("#86E2C7"));
        for (int i = 0; i < Pages.Length; i++)
        {
            int index = i;
            string shortName = i switch
            {
                4 => "Zählerbaum",
                7 => "Analyse",
                10 => "Maßnahmen",
                13 => "Aufgaben",
                14 => "Dokumente",
                15 => "Protokoll",
                _ => Pages[i]
            };
            var button = ActionButton(menu, $"{i + 1:00}   {shortName}", () => Navigate(index));
            button.ToolTip = Pages[i];
            button.HorizontalAlignment = HorizontalAlignment.Stretch;
            button.HorizontalContentAlignment = HorizontalAlignment.Left;
            button.FontSize = 14; button.MinHeight = 36;
            button.Padding = new Thickness(9, 4, 3, 4);
            button.Background = i == page ? teal : navy;
            button.Foreground = Brushes.White; button.BorderThickness = new Thickness(0);
            button.Margin = new Thickness(0, 1, 0, 1);
        }
        var top = new WrapPanel { Margin = new Thickness(20, 12, 20, 12) };
        DockPanel.SetDock(top, Dock.Top); Add(shell, top);
        ActionButton(top, "☰", () => sidebar.Visibility = sidebar.IsVisible ? Visibility.Collapsed : Visibility.Visible);
        var selector = Add(top, new ComboBox { Width = 280, MinHeight = 40, Padding = new Thickness(8), Margin = new Thickness(3) });
        selector.Items.Add("Alle Kunden");
        foreach (var c in customers) selector.Items.Add(c.Field("name") + " · " + c.Field("nummer"));
        selector.SelectedIndex = Array.FindIndex(customers, c => Id(c) == customer) + 1;
        selector.SelectionChanged += (_, _) => Guard(() => SelectCustomer(selector.SelectedIndex > 0 ? Id(customers[selector.SelectedIndex - 1]) : 0));
        ActionButton(top, "+ Kunde", () => Navigate(1), true);
        ActionButton(top, "Abmelden", LoginScreen);
        Text(top, user + "  ·  Testbetrieb", 13);
        body = new StackPanel { Margin = new Thickness(26, 0, 26, 24) };
        Add(shell, Scroll(body));
        Text(body, Pages[page], 29);
        Content = shell;
        RenderPage();
    }
}
