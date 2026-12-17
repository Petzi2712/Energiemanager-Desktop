using System.Globalization;
using System.Text.Json.Nodes;

namespace Energy;

public static class Domain
{
    public static void Require(bool ok, string error)
    {
        if (!ok) throw new InvalidDataException(error);
    }

    public static string Field(this JsonObject o, string key) => o[key]?.ToString().Trim() ?? "";

    public static decimal Number(this JsonObject o, string key, decimal max = 1000000000000m, bool positive = false)
    {
        Require(decimal.TryParse(o.Field(key).Replace(',', '.'), NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out var n) && n >= 0 && n <= max && (!positive || n > 0),
            $"Bitte eine gültige Zahl zwischen {(positive ? "größer 0" : "0")} und {max} eingeben ({key}).");
        return n;
    }

    public static decimal? Annual(JsonObject asset)
    {
        if (asset.Field("direkt") != "") return asset.Number("direkt");
        if (asset.Field("anzahl") == "") return null;
        var count = asset.Number("anzahl", 1000000, true);
        Require(count == decimal.Floor(count), "Bitte eine ganze Stückzahl eingeben.");
        return count * asset.Number("kW", 1000000) * asset.Number("stunden", 8784) * asset.Number("last", 100) / 100;
    }

    public static void Evaluate(JsonObject plan, decimal? baseline)
    {
        Require(baseline.HasValue, "Bitte zuerst die Verbrauchsdaten der Anlage ergänzen.");
        decimal saving = baseline!.Value * plan.Number("prozent", 100) / 100;
        plan["basis"] = baseline;
        plan["ziel"] = baseline - saving;
        plan["ersparnis"] = saving;
        decimal net = saving * plan.Number("preis", 10000) - plan.Number("mehrkosten");
        decimal investment = plan.Number("investition") - plan.Number("förderung");
        Require(investment >= 0, "Förderung übersteigt Investition.");
        plan["netto"] = net;
        plan["kapitaleinsatz"] = investment;
        if (net > 0) plan["amortisation"] = Math.Round(investment / net, 2);
        var years = plan.Number("jahre", 100, true);
        Require(years == decimal.Truncate(years), "Bitte volle Jahre angeben.");
        decimal rate = 1 + plan.Number("zins", 100) / 100;
        decimal pv = 0;
        for (int i = 0; i < years; i++) pv = (pv + net) / rate;
        plan["kapitalwert"] = Math.Round(pv - investment, 2);
    }

    public static decimal Money(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    public static DateTimeOffset Time(string value)
    {
        Require(DateTimeOffset.TryParseExact(value, "yyyy-MM-dd'T'HH:mmzzz", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var date), "Zeitpunkt mit UTC-Versatz angeben, z. B. 2026-01-01T10:00+01:00.");
        return date;
    }
}
