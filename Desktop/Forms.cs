using Energy;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Controls;

namespace SysDatIQ;

sealed partial class MainWindow
{
    static readonly Dictionary<string, string> Labels = new()
    {
        ["tarif"]="Preis je Einheit (€)",["ab"]="Gültig ab (mit UTC-Versatz)",
        ["nummer"] = "Nummer",
        ["name"] = "Bezeichnung",
        ["adresse"] = "Anschrift",
        ["kontakt"] = "Ansprechperson",
        ["email"] = "E-Mail",
        ["gerät"] = "Gerätenummer",
        ["eltern"] = "Übergeordnete Messstelle",
        ["faktor"] = "Wandlerfaktor",
        ["kW"] = "Aufnahmeleistung pro Stück (kW)",
        ["stunden"] = "Betriebsstunden pro Jahr",
        ["last"] = "Lastfaktor (%)",
        ["direkt"] = "Belegter Jahresverbrauch (kWh)",
        ["energie"] = "Jahresbedarf (kWh)",
        ["stand"] = "Stand",
        ["prozent"] = "Einsparung (%)",
        ["preis"] = "Arbeitspreis (€/kWh)",
        ["mehrkosten"] = "Zusatzkosten (€/Jahr)",
        ["investition"] = "Investition (€)",
        ["förderung"] = "Förderung (€)",
        ["jahre"] = "Laufzeit (Jahre)",
        ["zins"] = "Kalkulationszins (%)",
        ["kapitalwert"] = "Kapitalwert (€)",
        ["kapitaleinsatz"] = "Nettoinvestition (€)",
        ["ersparnis"] = "Einsparung (kWh/Jahr)",
        ["amortisation"] = "Amortisation (Jahre)",
        ["ziel"] = "Ziel (kWh)",
        ["basis"] = "Ausgangswert (kWh)",
        ["netto"] = "Netto (€)",
        ["brutto"] = "Brutto (€)",
        ["offen"] = "Offen (€)",
        ["betrag"] = "Betrag (€)",
        ["satz"] = "Einzelpreis netto (€)",
        ["steuer"] = "Umsatzsteuer (%)",
        ["firma"] = "Eigene Firma und Anschrift",
        ["wer"] = "Zuständig",
        ["zeit"] = "Erfasst am",
        ["km"] = "Kilometerstand",
        ["sha256"] = "SHA-256",
        ["datum"] = "Datum",
        ["entwurf"] = "KI-Entwurf",
        ["notiz"] = "Notiz"
    };
    static readonly Dictionary<string, string> References = new()
    {
        ["standort"] = "Standort",
        ["gebäude"] = "Gebäude",
        ["eltern"] = "Messstelle",
        ["messstelle"] = "Messstelle",
        ["anlage"] = "Anlage",
        ["angebot"] = "Angebot",
        ["rechnung"] = "Rechnung",
        ["entwurf"] = "KI-Entwurf",
        ["aufgabe"] = "Aufgabe"
    };
    static string Label(string key) => Labels.GetValueOrDefault(key, char.ToUpper(key[0]) + key[1..]);
    static string Caption(string kind, string key) => (kind, key) switch
    {
        ("Kunde", "name") => "Firmenname",
        ("Kunde", "nummer") => "Kundennummer",
        ("Angebot", "name") => "Leistung",
        ("Fahrzeug", "name") => "Kennzeichen",
        ("Vertrag", "name") => "Versorger",
        ("Ablesung", "datum") => "Zeitpunkt mit UTC-Versatz",
        ("Angebot", "frist") => "Gültig bis",
        ("Rechnung", "frist") => "Fällig am",
        ("Abschluss", "notiz") => "Offene Fragen und nächster Termin",
        ("Maßnahme", "netto") => "Rückfluss (€/Jahr)",
        ("Maßnahme", "notiz") => "Empfehlung",
        _ => Label(key)
    };

    ComboBox Reference(Panel box, string kind)
    {
        var list = Add(box, new ComboBox { MinHeight = 38, Padding = new Thickness(7), DisplayMemberPath = "Text", SelectedValuePath = "Value" });
        list.Items.Add(new { Text = "Bitte wählen", Value = "" });
        foreach (var r in Of(kind))
            list.Items.Add(new { Text = NameOf(r) + (r.ContainsKey("brutto") ? " · " + r.Field("brutto") + " €" : ""), Value = r.Field("id") });
        var chosen=kind=="Messstelle"?Of(kind).ToList().FindIndex(x=>Id(x)==meterId):-1;
        list.SelectedIndex=chosen>=0?chosen+1:list.Items.Count==2 && kind=="Standort"?1:0;
        return list;
    }

    void Form(string kind, bool interview = false)
    {
        var box = Card(body);
        Text(box, kind + " erfassen", 20);
        string hint = kind switch
        {
            "Arbeitspreis" => "Preis pro Zählereinheit, z. B. 0,28 für 28 Cent. Gültig bis zum nächsten Preis. Gib am Preiswechsel eine Ablesung ein. Zeitpunkt z. B. 2026-01-01T00:00+01:00.",
            "Anlage" => "Nur elektrische Endverbraucher. Belegter Jahreswert hat Vorrang. Sonst Anzahl × kW × Jahresstunden × Lastanteil. Für unbekannten Bedarf alle Zahlen leer lassen.",
            "Messstelle" => "Faktor laut Messkonzept. Bei direkter Messung 1. Unterzähler benötigen dasselbe Medium und dieselbe Einheit.",
            "Ablesung" => "Stand in der Einheit der Messstelle. Beispiel 2026-01-31T12:00+01:00. In Deutschland im Sommer +02:00.",
            "Maßnahme" => "Einzelszenario mit jährlichen Mehrkosten. Falls keine Förderung vorliegt, 0 angeben.",
            "Angebot" or "Rechnung" => "Nur Testbeleg. Keine steuerliche Freigabe.",
            "Kunde" => "Nach dem Speichern startet die geführte Aufnahme.",
            _ => ""
        };
        if (hint != "") Text(box, hint, 14);
        var required = (kind switch
        {
            "Kunde" => "nummer name",
            "Messstelle" => "standort name gerät medium einheit faktor",
            "Anlage" or "Gebäude" => "standort name",
            "Aufgabe" => "name frist",
            "Abschluss" => "",
            "Standort" or "Fahrzeug" or "Vertrag" => "name",
            "Maßnahme" => "anlage name prozent preis investition förderung mehrkosten jahre zins",
            "Prüfung" => "entwurf entscheidung",
            _ => string.Join(" ", Store.Keys(kind))
        }).Split(' ');
        var grid = Add(box, new WrapPanel());
        var fields = new Dictionary<string, Func<string>>();
        foreach (var key in Store.Keys(kind))
        {
            var cell = Add(grid, new StackPanel { Width = 280, Margin = new Thickness(4) });
            Text(cell, Caption(kind, key) + (required.Contains(key) ? " *" : ""), 14);
            if (References.TryGetValue(key, out var target))
            {
                var pick = Reference(cell, target);
                if(key=="eltern")pick.SelectedIndex=0;
                fields[key] = () => pick.SelectedValue?.ToString() ?? "";
            }
            else if (key is "beginn" or "ende" or "frist" || (key == "datum" && kind != "Ablesung"))
            {
                var date = Add(cell, new DatePicker { MinHeight = 38 });
                fields[key] = () => date.SelectedDate?.ToString("yyyy-MM-dd") ?? "";
            }
            else if (key == "entscheidung")
            {
                var pick = Add(cell, new ComboBox { ItemsSource = new[] { "Später prüfen", "Geprüft", "Ablehnen" }, SelectedIndex = 0, MinHeight = 38 });
                fields[key] = () => pick.SelectedItem.ToString()!;
            }
            else
            {
                var input = Add(cell, new TextBox { Padding = new Thickness(7), MinHeight = 38 });
                if (key == "notiz") { input.AcceptsReturn = true; input.TextWrapping = TextWrapping.Wrap; input.MinHeight = 85; }
                if (key is "datum" or "ab") input.Text = DateTimeOffset.Now.ToString("yyyy-MM-dd'T'HH:mmzzz");
                fields[key] = () => input.Text.Trim();
            }
        }
        var buttons = Add(box, new WrapPanel { Margin = new Thickness(0, 12, 0, 0) });
        if (interview && step > 0) ActionButton(buttons, "Zurück", () => { step--; ShowPage(); });
        ActionButton(buttons, interview ? (kind == "Abschluss" ? "Abschließen" : "Speichern und weiter") : "Speichern", () =>
        {
            var data = new JsonObject();
            foreach (var (key, read) in fields)
            {
                string value = read();
                Domain.Require(value != "" || !required.Contains(key), "Bitte ausfüllen: " + Caption(kind, key));
                data[key] = value;
            }
            customer = db.Save(customer, kind, data);
            if(kind is "Ablesung" or "Arbeitspreis"){meterId=long.Parse(data.Field("messstelle"));page=0;}
            if (kind == "Kunde") { page = 2; step = 0; meterId=0; }
            else if (interview)
            {
                if (kind == "Abschluss") page = 14;
                else step++;
            }
            historyPage = 0;
            Reload();
        }, true);
        if (interview)
        {
            if (step < Interview.Length - 1) ActionButton(buttons, "Später ergänzen", () => { step++; ShowPage(); });
            ActionButton(buttons, "Dokument hinzufügen", Attach);
            ActionButton(buttons, "Pausieren", () => Navigate(0));
        }
        Text(box, "* Pflichtfelder", 12);
    }

    string Description(JsonObject r)
    {
        var lines = new List<string>();
        foreach (var (key, value) in r)
        {
            if (key is "id" or "art" or "name" || value?.ToString() == "") continue;
            string text = value?.ToString() ?? "Unbekannt";
            if (key == "zeit") text = DateTimeOffset.Parse(text).ToLocalTime().ToString("g");
            if (References.ContainsKey(key) && rows.FirstOrDefault(x => x.Field("id") == text) is { } target) text = NameOf(target);
            if (value?.GetValueKind() == System.Text.Json.JsonValueKind.Number) text = value.GetValue<decimal>().ToString("0.#####");
            lines.Add(Caption(r.Field("art"), key) + "   ·   " + text);
        }
        return string.Join(Environment.NewLine, lines);
    }
    void ListRows(IEnumerable<JsonObject> records)
    {
        foreach (var row in records)
        {
            var box = Card(body);
            Text(box, NameOf(row), 18);
            Text(box, Description(row));
            switch (row.Field("art"))
            {
                case "Dokument": ActionButton(box, "Kopie speichern", () => Extract(row)); break;
                case "Rechnung": case "Angebot": case "Bericht": ActionButton(box, "Anzeigen und drucken", () => Preview(row)); break;
                case "Aufgabe":
                    if (!Of("Erledigt").Any(x => x.Field("aufgabe") == row.Field("id")))
                        ActionButton(box, "Erledigt", () => { db.Save(customer, "Erledigt", new() { ["aufgabe"] = row.Field("id") }); Reload(); });
                    else Text(box, "Erledigt", 14, teal);
                    break;
            }
        }
    }
}
