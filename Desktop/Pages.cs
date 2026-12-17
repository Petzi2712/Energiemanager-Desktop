using Energy;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Controls;

namespace SysDatIQ;

sealed partial class MainWindow
{
    void RenderPage()
    {
        if (page == 16)
        {
            var box = Card(body);
            Text(box, "Verschlüsselte Datensicherung", 20);
            BackupForm(box, false);
            Text(box, "Die erste Anmeldung eines Tages sichert den Bestand lokal mit dem Anmeldekennwort. Separate Wiederherstellung am Anmeldebildschirm.");
            Text(box, Program.Root, 13);
            return;
        }
        if (page == 1 || customer == 0)
        {
            if (page == 1) Form("Kunde");
            else if (page != 0) Text(body, "Bitte zuerst eine Kundenakte öffnen.");
            var summary = Card(body);
            Text(summary, $"{customers.Length} Kunden   ·   {customers.Count(c => !c["fertig"]!.GetValue<bool>())} offene Erstaufnahmen", 19);
            if (page != 1) ActionButton(summary, "Kunde anlegen", () => Navigate(1), true);
            var search = Add(summary, new TextBox { Padding = new Thickness(9) });
            Text(summary, "Suche nach Firma oder Kundennummer", 13);
            var matches = Add(summary, new StackPanel());
            void Filter()
            {
                matches.Children.Clear();
                foreach (var c in customers)
                {
                    var label = c.Field("name") + "   ·   " + c.Field("nummer");
                    if (label.Contains(search.Text, StringComparison.CurrentCultureIgnoreCase))
                        ActionButton(matches, label, () => SelectCustomer(Id(c)));
                }
            }
            search.TextChanged += (_, _) => Filter(); Filter();
            return;
        }
        void Module(params string[] types)
        {
            foreach (var kind in types) { Form(kind); ListRows(Of(kind).Reverse()); }
        }
        switch (page)
        {
            case 0:
                var panel = Card(body);
                Text(panel, Of("Kunde").First().Field("name"), 22);
                Text(panel, $"{Of("Anlage").Count()} Anlagen   ·   {Of("Messstelle").Count()} Messstellen   ·   {Of("Aufgabe").Count() - Of("Erledigt").Count()} offene Aufgaben");
                var links = Add(panel, new WrapPanel());
                ActionButton(links, "Erstaufnahme fortsetzen", () => Navigate(2), true);
                ActionButton(links, "Ablesung erfassen", () => Navigate(6));
                ActionButton(links, "Bericht erstellen", () => Navigate(11));
                Balance();
                ListRows(rows.Where(r => r.Field("art") is "Kunde" or "Notiz" or "Abschluss"));
                break;
            case 2:
                var intro = Card(body);
                var elapsed = (DateTimeOffset.Now - DateTimeOffset.Parse(rows.First().Field("zeit"))).TotalMinutes;
                Text(intro, $"Schritt {step + 1} von {Interview.Length}   ·   {Math.Max(0, 240 - (int)elapsed)} Minuten Restbudget seit Kundenanlage", 18);
                if (elapsed >= 210) Text(intro, "Abschluss empfohlen. Eingaben bleiben möglich.");
                Add(intro, new ProgressBar { Maximum = Interview.Length, Value = step + 1, Height = 7, Foreground = teal });
                var tabs = Add(intro, new WrapPanel());
                foreach (var k in Interview) ActionButton(tabs, (Of(k).Any() ? "✓  " : "") + k, () => { step = Array.IndexOf(Interview, k); ShowPage(); }, k == Interview[step]);
                Form(Interview[step], true); ListRows(Of(Interview[step]));
                break;
            case 3: Module("Standort", "Gebäude", "Anlage"); break;
            case 4: Form("Messstelle"); Meters(""); break;
            case 5: Module("Fahrzeug"); break;
            case 6: Form("Ablesung"); Csv(); Readings(); break;
            case 7: Balance(); Text(body, "Messwerte von der ersten bis zur letzten Ablesung je Gerät. Unterzähler sind getrennt aufgeführt."); Meters(""); Readings(); break;
            case 8: Module("Vertrag"); break;
            case 9:
                var ai = Card(body);
                Text(ai, "Lokale Nachbearbeitung", 20);
                Text(ai, "Nur lokale Modelle bei deaktivierten Cloud-Funktionen verwenden. Notizen, Abschluss, Messstellen und Anlagen gehen an Ollama auf diesem PC. Modellnamen eintragen.");
                var model = Add(ai, new TextBox { Padding = new Thickness(7) });
                var run = ActionButton(ai, "Prüfliste anfordern", () => { }, true);
                run.Click += async (_, _) =>
                {
                    run.Content = "Prüfliste wird erstellt …"; IsEnabled = false;
                    try { await db.Draft(customer, model.Text.Trim()); Reload(); }
                    catch (Exception ex) { Error(ex); }
                    finally { IsEnabled = true; run.Content = "Prüfliste anfordern"; }
                };
                ListRows(Of("KI-Entwurf").Reverse());
                if (Of("KI-Entwurf").Any()) Module("Prüfung");
                break;
            case 10: Module("Maßnahme"); break;
            case 11: Module("Bericht"); break;
            case 12: Module("Angebot", "Rechnung", "Zahlung"); break;
            case 13: Module("Aufgabe"); break;
            case 14:
                var files = Card(body); Text(files, "PDF, JPEG oder PNG · maximal 20 MiB pro Beleg");
                ActionButton(files, "Datei hinzufügen", Attach, true); ListRows(Of("Dokument").Reverse()); break;
            case 15:
                var log = Card(body);
                Text(log, "Vorgänge durchsuchen");
                var filter = Add(log, new TextBox { Padding = new Thickness(8) });
                var history = Add(log, new StackPanel());
                void Update()
                {
                    history.Children.Clear();
                    foreach (var r in rows.Reverse())
                    {
                        var name = NameOf(r) + "  ·  " + r.Field("art");
                        var text = Description(r);
                        if ((name + text).Contains(filter.Text, StringComparison.CurrentCultureIgnoreCase))
                            Add(history, new Expander { Header = name, Margin = new Thickness(5), Content = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap } });
                    }
                }
                filter.TextChanged += (_, _) => Update(); Update(); break;
        }
    }

    void Meters(string parent, int depth = 0)
    {
        foreach (var meter in Of("Messstelle").Where(x => x.Field("eltern") == parent))
        {
            var box = Card(body);
            box.Margin = new Thickness(Math.Min(120, depth * 24), 0, 0, 15);
            Text(box, NameOf(meter), 18);
            if (!meter.ContainsKey("verbrauch")) Text(box, "Verbrauch unbekannt · zwei Ablesungen erforderlich");
            Text(box, Description(meter));
            Meters(meter.Field("id"), depth + 1);
        }
    }
    void Readings()
    {
        var list = Of("Ablesung").OrderByDescending(r => Domain.Time(r.Field("datum"))).ToArray();
        Text(body, "Ablesehistorie", 20);
        var buttons = Add(body, new WrapPanel());
        if (historyPage > 0) ActionButton(buttons, "Zurück", () => { historyPage--; ShowPage(); });
        if ((historyPage + 1) * 15 < list.Length) ActionButton(buttons, "Weitere Ablesungen", () => { historyPage++; ShowPage(); });
        ListRows(list.Skip(historyPage * 15).Take(15));
    }
    void Balance()
    {
        var box = Card(body);
        var assets = Of("Anlage").Where(r => r["energie"] != null).OrderByDescending(r => r["energie"]!.GetValue<decimal>()).ToArray();
        decimal sum = assets.Sum(r => r["energie"]!.GetValue<decimal>());
        Text(box, "Theoretischer Jahresbedarf", 19);
        Text(box, assets.Length == 0 ? "Unbekannt" : $"{sum:N2} kWh", 28, teal);
        Text(box, $"{Of("Anlage").Count() - assets.Length} Anlagen ohne Verbrauchsdaten");
        foreach (var r in assets)
        {
            var value = r["energie"]!.GetValue<decimal>();
            Text(box, $"{NameOf(r)}   ·   {value:N2} kWh");
            if (sum > 0) Add(box, new ProgressBar { Height = 9, Maximum = (double)sum, Value = (double)value, Foreground = teal });
        }
    }
}
