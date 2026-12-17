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
            UpdatePanel();
            var box = Card(body);
            Text(box, "Verschlüsselte Datensicherung", 20);
            BackupForm(box, false);
            Text(box, "Die erste Anmeldung eines Tages sichert den Bestand lokal mit dem Anmeldekennwort. Separate Wiederherstellung am Anmeldebildschirm.");
            Text(box, Program.Root, 13);
            return;
        }
        if (page == 1 || customer == 0)
        {
            if (customer==0 && page!=16)Text(body,page==1?"Kundenverwaltung":"Kundenübersicht",27);
            if (page == 1) Form("Kunde");
            else if (page != 0) Text(body, "Bitte zuerst eine Kundenakte öffnen.");
            var summary = Card(body);
            Text(summary, $"{customers.Length} Kunden   ·   {customers.Count(c => !c["fertig"]!.GetValue<bool>())} offene Erstaufnahmen", 19);
            var tools=Add(summary,new DockPanel{Margin=new Thickness(4,14,4,18)});
            if(page!=1)Tool(Right(tools,new StackPanel()),18,"Kunde anlegen",()=>Navigate(1),true);
            var input=Add(tools,new StackPanel{Margin=new Thickness(0,0,20,0)});
            Text(input,"Firma oder Kundennummer suchen",13,muted).Margin=new Thickness(0,0,0,6);
            var search = Add(input, new TextBox { Padding = new Thickness(9) });

            var matches = Add(summary, new StackPanel());
            void Filter()
            {
                matches.Children.Clear();
                foreach (var c in customers)
                {
                    var label = c.Field("name") + "   ·   " + c.Field("nummer");
                    if (label.Contains(search.Text, StringComparison.CurrentCultureIgnoreCase))
                    {
                        Add(matches,new Border{Background=line,Height=1});
                        var row=Add(matches,new DockPanel{Margin=new Thickness(2,9,2,9)});
                        Tool(Right(row,new StackPanel()),0,"Analyse öffnen",()=>SelectCustomer(Id(c)));
                        var state=Text(Right(row,new StackPanel()),c["fertig"]!.GetValue<bool>()?"Erstaufnahme abgeschlossen":"Erstaufnahme offen",13,muted);
                        state.Margin=new Thickness(10,15,28,0);
                        var company=Add(row,new StackPanel());
                        Text(company,c.Field("name"),16).Margin=new Thickness(4,3,4,1);
                        Text(company,"Nr. "+c.Field("nummer"),12,muted);
                    }
                }
                if(matches.Children.Count==0)Text(matches,customers.Length==0?"Lege die erste Kundenakte an.":"Keine Treffer.",14,muted);
            }
            search.TextChanged += (_, _) => Filter(); Filter();
            if(customer!=0)ListRows(rows.Where(r=>r.Field("art") is "Kunde" or "Notiz" or "Abschluss"));
            return;
        }
        void Module(params string[] types)
        {
            foreach (var kind in types) { Form(kind); ListRows(Of(kind).Reverse()); }
        }
        switch (page)
        {
            case 0:
                Dashboard();
                break;
            case 2:
                var intro = Card(body);
                var elapsed = (DateTimeOffset.Now - DateTimeOffset.Parse(rows.First().Field("zeit"))).TotalMinutes;
                Text(intro, $"Schritt {step + 1} von {Interview.Length}   ·   {Math.Max(0, 240 - (int)elapsed)} Minuten Restbudget seit Kundenanlage", 18);
                if (elapsed >= 210) Text(intro, "Abschluss empfohlen. Eingaben bleiben möglich.");
                var progress=Add(intro,new System.Windows.Controls.Primitives.UniformGrid{Rows=1,Margin=new Thickness(0,8,0,14)});
                foreach(var k in Interview)Add(progress,new Border{Height=5,CornerRadius=new CornerRadius(3),Margin=new Thickness(3,0,3,0),Background=Of(k).Any()?teal:k==Interview[step]?ColorBrush("#69C9AC"):line});
                var tabs = Add(intro, new WrapPanel());
                foreach (var k in Interview) ActionButton(tabs, (Of(k).Any() ? "✓  " : "") + k, () => { step = Array.IndexOf(Interview, k); ShowPage(); }, k == Interview[step]);
                Form(Interview[step], true); ListRows(Of(Interview[step]));
                break;
            case 3: Module("Standort", "Gebäude", "Anlage"); break;
            case 4: Form("Messstelle"); Meters(""); break;
            case 5: Module("Fahrzeug"); break;
            case 6: Form("Ablesung"); Csv(); Readings(); break;
            case 7: Balance(); Text(body, "Messwerte von der ersten bis zur letzten Ablesung je Gerät. Unterzähler sind getrennt aufgeführt."); Meters(""); Readings(); break;
            case 8: Module("Arbeitspreis","Vertrag"); break;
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
