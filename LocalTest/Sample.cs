using Energy;
using System.Globalization;
using System.Text.Json;

namespace SysDatIQ;

internal static class Sample
{
    // Only compiled into the local test build and its tests.
    public static long Create(Store db, DateTimeOffset now)
    {
        var customer = db.Save(0,"Kunde",new(){["name"]="Nordwerk · Testdaten",["nummer"]="TEST-1024"});
        string LastId() => JsonSerializer.SerializeToNode(db.View(customer))!["rows"]!.AsArray().Last()!["id"]!.ToString();
        db.Save(customer,"Standort",new(){["name"]="Werk Nord"});
        var site = LastId();
        foreach (var (group, annual) in new[]{("Kälte",65200),("Produktion",92300),("Beleuchtung",38500),("Lüftung",24600)})
            db.Save(customer,"Anlage",new(){["name"]=group,["kategorie"]=group,["standort"]=site,["direkt"]=annual,["anzahl"]=1});
        db.Save(customer,"Messstelle",new(){["name"]="Hauptzähler",["standort"]=site,["medium"]="Strom",
            ["einheit"]="kWh",["gerät"]="Z120",["faktor"]=1});
        var meter = LastId();
        string Time(int day) => now.ToUniversalTime().AddHours(-1).AddDays(day-28)
            .ToString("yyyy-MM-ddTHH:mmzzz",CultureInfo.InvariantCulture);
        db.Save(customer,"Arbeitspreis",new(){["messstelle"]=meter,["ab"]=Time(0),["tarif"]="0,246"});
        int stand=350400, day=0;
        foreach (int kwh in new[]{0,620,740,690,860,710,385,320,680,820,765,625,702,430,344,729,846,920,764,805,432,340,715,788,685,847,655,412,367})
        {
            stand+=kwh;
            db.Save(customer,"Ablesung",new(){["messstelle"]=meter,["datum"]=Time(day++),["stand"]=stand});
        }
        return customer;
    }
}
