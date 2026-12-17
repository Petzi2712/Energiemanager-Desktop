using System.Text.Json.Nodes;
using static Energy.Domain;

namespace Energy;

public record Reading(DateTimeOffset At, decimal Value, string Source);
public record Interval(Reading Start, Reading End, decimal Usage, decimal? Rate)
{
    public decimal? Cost => Rate * Usage;
}

// Measurement intervals remain whole. No interpolation at period or tariff boundaries.
public sealed record Analysis(Reading[] Readings, Interval[] Intervals)
{
    public decimal? Usage => Intervals.Length == 0 ? null : Intervals.Sum(x => x.Usage);
    public decimal? Cost => Intervals.Length == 0 || Intervals.Any(x => !x.Cost.HasValue)
        ? null : Money(Intervals.Sum(x => x.Cost!.Value));
    public decimal? PerDay => Usage.HasValue
        ? Usage * 1440 / ((Readings[^1].At - Readings[0].At).Ticks / (decimal)TimeSpan.TicksPerMinute) : null;

    public static Analysis Calculate(IEnumerable<JsonObject> rows, long meterId, DateTimeOffset end, int days)
    {
        Require(days is 0 or 7 or 30 or 90 or 365, "Zeitraum prüfen.");
        var meter = rows.SingleOrDefault(x => x.Field("art")=="Messstelle" && x.Field("id")==meterId.ToString());
        if (meter==null) throw new InvalidDataException("Messstelle nicht in dieser Akte.");
        var factor = meter.Number("faktor",1000000,true);
        var related = rows.Where(x => x.Field("messstelle")==meter.Field("id")).ToArray();
        var values = related.Where(x => x.Field("art")=="Ablesung")
            .Select(x => new Reading(Time(x.Field("datum")), x.Number("stand"), x.Field("quelle")))
            .Where(x => x.At<=end && (days==0 || x.At>=end.AddDays(-days)))
            .OrderBy(x => x.At).ToArray();
        var rates = related.Where(x => x.Field("art")=="Arbeitspreis")
            .Select(x => (From:Time(x.Field("ab")), Rate:x.Number("tarif",10000)))
            .OrderBy(x => x.From).ToArray();
        var periods = new List<Interval>();
        int rate = -1;
        foreach (var (a,b) in values.Zip(values.Skip(1)))
        {
            while (rate+1<rates.Length && rates[rate+1].From<=a.At) rate++;
            bool covered=rate>=0 && (rate+1==rates.Length || rates[rate+1].From>=b.At);
            periods.Add(new(a,b,(b.Value-a.Value)*factor,covered ? rates[rate].Rate : null));
        }
        return new(values,periods.ToArray());
    }
}
