using Energy;
using Microsoft.Win32;
using System.IO;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace SysDatIQ;

sealed partial class MainWindow
{
    void BackupForm(Panel parent, bool restore)
    {
        Text(parent, "Sicherungskennwort · mindestens 12 Zeichen", 14);
        var password = Add(parent, new PasswordBox { Padding = new Thickness(9) });
        ActionButton(parent, restore ? "Sicherung auswählen" : "Sicherung erstellen", () =>
        {
            if (restore)
            {
                var source = new OpenFileDialog { Filter = "SysDatIQ|*.backup" };
                var dest = new SaveFileDialog { Filter = "SQLite|*.db", FileName = "Wiederherstellung.db", Title = "Neue Kopie anlegen" };
                if (source.ShowDialog(this) != true || dest.ShowDialog(this) != true) return;
                Store.Restore(source.FileName, dest.FileName, password.Password);
                MessageBox.Show(this, "Integrität geprüft. Die separate Kopie ersetzt keine aktive Datenbank.");
            }
            else
            {
                var dialog = new SaveFileDialog { Filter = "SysDatIQ|*.backup", FileName = $"Energie-{DateTime.Now:yyyyMMdd-HHmmss}.backup" };
                if (dialog.ShowDialog(this) != true) return;
                db.Backup(dialog.FileName, password.Password);
                MessageBox.Show(this, "Sicherung gespeichert. Kennwort getrennt aufbewahren.");
            }
            password.Clear();
        }, true);
    }
    void Attach()
    {
        var file = new OpenFileDialog { Filter = "Belege|*.pdf;*.jpg;*.jpeg;*.png" };
        if (file.ShowDialog(this) != true) return;
        Domain.Require(new FileInfo(file.FileName).Length <= 20971520, "Maximal 20 MiB.");
        db.Save(customer, "Dokument", new() { ["name"] = file.SafeFileName }, File.ReadAllBytes(file.FileName));
        Reload();
    }
    void Extract(JsonObject row)
    {
        var save = new SaveFileDialog { FileName = Path.GetFileName(row.Field("name")) };
        if (save.ShowDialog(this) != true) return;
        var bytes = db.Document(customer, Id(row));
        using var output = new FileStream(save.FileName, FileMode.CreateNew);
        output.Write(bytes);
    }
    void Csv()
    {
        var box = Card(body);
        Text(box, "CSV importieren", 20);
        Text(box, "UTF-8 · Messstelle;Zeitpunkt;Stand\nBeispiel für ID 7: 7;2026-01-01T10:00+01:00;102,5");
        var meter = Reference(box, "Messstelle");
        ActionButton(box, "Datei prüfen", () =>
        {
            string id = meter.SelectedValue?.ToString() ?? "";
            Domain.Require(id != "", "Messstelle auswählen.");
            var file = new OpenFileDialog { Filter = "CSV|*.csv" };
            if (file.ShowDialog(this) != true) return;
            Domain.Require(new FileInfo(file.FileName).Length <= 2097152, "CSV darf maximal 2 MiB groß sein.");
            var csv = File.ReadAllText(file.FileName);
            int n = db.Import(customer, id, csv, false);
            var prompt = $"{n} geprüfte Werte importieren?\n" + string.Join("\n", csv.Split('\n').Take(6));
            if (MessageBox.Show(this, prompt, "Importvorschau", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            db.Import(customer, id, csv, true);
            historyPage = 0; Reload();
        });
    }

    void Preview(JsonObject entry)
    {
        var doc = new FlowDocument
        {
            FontFamily = FontFamily,
            FontSize = 14,
            PagePadding = new Thickness(45),
            ColumnWidth = 10000,
            Background = Brushes.White,
            Foreground = ink
        };
        void Line(string text, double size = 14)
        {
            doc.Blocks.Add(new Paragraph(new Run(text)) { FontSize = size, FontWeight = size > 15 ? FontWeights.SemiBold : FontWeights.Normal });
        }
        var firm = Of("Kunde").First();
        bool report = entry.Field("art") == "Bericht";
        Line(report ? "SysDatIQ  /  Energiebericht" : "Testbeleg · nicht zur Abrechnung", 19);
        Line(firm.Field("name") + "\n" + firm.Field("adresse"), 22);
        Line(entry.Field("art") + " #" + Id(entry) + "   ·   " + DateTimeOffset.Parse(entry.Field("zeit")).ToLocalTime().ToString("d"));
        if (report)
        {
            Line(entry.Field("notiz"));
            var snapshot = rows.Where(r => Id(r) <= long.Parse(entry.Field("stand"))).ToArray();
            var known = snapshot.Where(r => r.Field("art") == "Anlage" && r["energie"] != null).ToArray();
            Line(known.Length == 0 ? "Jahresbedarf unbekannt" : $"Jahresbedarf bekannter Verbraucher: {known.Sum(r => r["energie"]!.GetValue<decimal>()):N2} kWh", 18);
            Line("Anzahl × Aufnahmeleistung × Jahresstunden × Lastanteil oder belegter Jahreswert. Maßnahmen sind einzelne Szenarien bei konstantem Energiepreis.");
            foreach (var r in snapshot.Where(r => r.Field("art") is "Standort" or "Gebäude" or "Anlage" or "Messstelle" or "Ablesung" or "Maßnahme"))
            {
                var copy = r.DeepClone().AsObject();
                if (copy.Field("art") == "Messstelle") foreach (var key in new[] { "stand", "von", "bis", "verbrauch" }) copy.Remove(key);
                Line(copy.Field("art") + "  ·  " + NameOf(copy), 17);
                Line(Description(copy));
            }
        }
        else
        {
            var offer = entry.Field("art") == "Angebot" ? entry : Of("Angebot").Single(r => r.Field("id") == entry.Field("angebot"));
            Line(offer.Field("firma")); Line(offer.Field("name"), 20);
            Line($"{offer.Field("menge")} × {offer.Field("satz")} €   ·   Netto {offer.Field("netto")} €");
            Line($"Umsatzsteuer {offer.Field("steuer")} %   ·   {offer.Number("brutto") - offer.Number("netto"):N2} €");
            Line($"Gesamt {offer.Number("brutto"):N2} €", 20);
            Line(Caption(entry.Field("art"), "frist") + "   " + entry.Field("frist"));
        }
        var layout = new DockPanel();
        var tools = new WrapPanel();
        DockPanel.SetDock(tools, Dock.Top); Add(layout, tools);
        var viewer = Add(layout, new FlowDocumentScrollViewer { Document = doc, IsToolBarVisible = true });
        ActionButton(tools, "Drucken / PDF", () =>
        {
            var printer = new PrintDialog();
            if (printer.ShowDialog() != true) return;
            doc.PageWidth = printer.PrintableAreaWidth; doc.PageHeight = printer.PrintableAreaHeight;
            printer.PrintDocument(((IDocumentPaginatorSource)doc).DocumentPaginator, NameOf(entry));
        }, true);
        new Window
        {
            Owner = this,
            Title = "Vorschau · " + NameOf(entry),
            Content = layout,
            Width = Math.Min(850, ActualWidth),
            Height = Math.Min(920, ActualHeight),
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        }.ShowDialog();
    }
}
