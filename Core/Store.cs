using Microsoft.Data.Sqlite;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using static Energy.Domain;

namespace Energy;

public sealed partial class Store : IDisposable
{
    readonly SqliteConnection db;
    string? user;
    public bool Configured => Query("SELECT count(*) FROM admin").ExecuteScalar() is 1L;
    public Store(string file)
    {
        db = new(new SqliteConnectionStringBuilder { DataSource=file, Pooling=false }.ToString());
        db.Open();
        Require((long)Query("PRAGMA user_version").ExecuteScalar()! <= 1, "Neuere Datenbankversion. Bitte aktualisieren.");
        Query("""
            BEGIN;
            CREATE TABLE IF NOT EXISTS admin(name TEXT PRIMARY KEY,salt BLOB,key BLOB);
            CREATE TABLE IF NOT EXISTS customers(id INTEGER PRIMARY KEY,number TEXT UNIQUE COLLATE NOCASE,name TEXT);
            CREATE TABLE IF NOT EXISTS events(id INTEGER PRIMARY KEY,customer INTEGER REFERENCES customers(id),
              kind TEXT,stamp TEXT,actor TEXT,data TEXT,attachment BLOB);
            CREATE INDEX IF NOT EXISTS by_customer ON events(customer,id);
            PRAGMA user_version=1;
            COMMIT;
            """).ExecuteNonQuery();
    }

    SqliteCommand Query(string sql, params object?[] values)
    {
        var cmd=db.CreateCommand();
        cmd.CommandText=sql;
        for(int i=0;i<values.Length;i++) cmd.Parameters.AddWithValue("@p"+i,values[i]??DBNull.Value);
        return cmd;
    }
    public void Logout() => user=null;
    public void Dispose()=>db.Dispose();
    const int Iterations = 600000;
    static byte[] Key(string password,byte[] salt)
    {
        try
        {
            return Rfc2898DeriveBytes.Pbkdf2(password,salt,Iterations,HashAlgorithmName.SHA256,32);
        }
        catch(CryptographicException) when(OperatingSystem.IsWindows())
        {
            return CompatibleKey(password,salt);
        }
    }

    // One fixed-length PBKDF2 result with explicit parameters for runtimes
    // missing the native Windows PBKDF2 pseudo-handle (Wine 10).
    internal static byte[] CompatibleKey(string password,byte[] salt)
    {
#pragma warning disable SYSLIB0060
        using var pbkdf = new Rfc2898DeriveBytes(password,salt,Iterations,HashAlgorithmName.SHA256);
#pragma warning restore SYSLIB0060
        return pbkdf.GetBytes(32);
    }
    void Authorize()=>Require(user!=null,"Bitte anmelden.");
    public void Login(string name,string password,bool setup)
    {
        user=null;
        if(setup)
        {
            Require(name.Trim().Length>0 && password.Trim().Length>=12,"Name und mindestens 12 Zeichen für das Kennwort erforderlich.");
            var salt=RandomNumberGenerator.GetBytes(16);
            Require(Query("INSERT INTO admin SELECT @p0,@p1,@p2 WHERE NOT EXISTS(SELECT 1 FROM admin)",
                name,salt,Key(password,salt)).ExecuteNonQuery()==1,"Administrator existiert bereits.");
        }
        using var r=Query("SELECT name,salt,key FROM admin").ExecuteReader();
        Require(r.Read() && CryptographicOperations.FixedTimeEquals(Key(password,(byte[])r[1]),(byte[])r[2])
            && name==r.GetString(0),"Name oder Kennwort falsch.");
        user=name;
    }

    List<JsonObject> History(long customer)
    {
        Authorize();
        List<JsonObject> rows=[];
        using var r=Query("SELECT id,kind,stamp,actor,data FROM events WHERE customer=@p0 ORDER BY id",customer).ExecuteReader();
        while(r.Read()){
            var row=JsonNode.Parse(r.GetString(4))!.AsObject();
            row["id"]=r.GetInt64(0); row["art"]=r.GetString(1);
            row["zeit"]=r.GetString(2); row["benutzer"]=r.GetString(3);
            rows.Add(row);
        }
        return rows;
    }
    public object View(long customer)
    {
        Authorize();
        List<object> customers=[];
        using(var r=Query("""
          SELECT id,number,name,(SELECT count(*) FROM events WHERE customer=customers.id AND kind='Abschluss')
          FROM customers ORDER BY name
          """).ExecuteReader())
            while(r.Read()) customers.Add(new{id=r.GetInt64(0),nummer=r.GetString(1),name=r.GetString(2),fertig=r.GetInt64(3)>0});
        var rows=History(customer);
        foreach(var meter in rows.Where(x=>x.Field("art")=="Messstelle")){
            var values=rows.Where(x=>x.Field("art")=="Ablesung" && x.Field("messstelle")==meter.Field("id")).OrderBy(x=>Time(x.Field("datum"))).ToArray();
            if(values.Length>0){
                meter["stand"]=values.Last().Field("stand");
                meter["bis"]=values.Last().Field("datum");
                meter["von"]=values.First().Field("datum");
                if(values.Length>1) meter["verbrauch"]=(values.Last().Number("stand")-values.First().Number("stand"))*meter.Number("faktor");
            }
        }
        foreach(var invoice in rows.Where(x=>x.Field("art")=="Rechnung"))
            invoice["offen"]=invoice.Number("brutto")-rows.Where(x=>x.Field("rechnung")==invoice.Field("id")).Sum(x=>x.Number("betrag"));
        return new{user,customers,customer,rows};
    }

    public static IEnumerable<string> Keys(string kind) => Fields[kind].Split(' ');
    static readonly Dictionary<string,string> Fields=new(){
        ["Kunde"]="nummer name branche adresse kontakt telefon email",
        ["Standort"]="name adresse", ["Gebäude"]="name standort",
        ["Anlage"]="name standort gebäude kategorie anzahl kW stunden last direkt",
        ["Messstelle"]="name standort medium einheit gerät faktor eltern",
        ["Arbeitspreis"]="messstelle ab tarif", ["Ablesung"]="messstelle datum stand", ["Abschluss"]="notiz", ["Notiz"]="notiz",
        ["Aufgabe"]="name frist wer", ["Erledigt"]="aufgabe",
        ["Fahrzeug"]="name modell antrieb km", ["Vertrag"]="name nummer beginn ende preis",
        ["Maßnahme"]="name anlage prozent preis investition förderung mehrkosten jahre zins notiz",
        ["Angebot"]="name menge satz steuer firma frist",["Rechnung"]="angebot frist",["Zahlung"]="rechnung betrag datum",
        ["Dokument"]="name", ["Bericht"]="notiz",["KI-Entwurf"]="modell notiz quelle",
        ["Prüfung"]="entwurf entscheidung notiz"
    };
    public long Save(long customer,string kind,JsonObject input,byte[]? file=null)
    {
        Authorize();
        using var tx=db.BeginTransaction();
        long result=Append(customer,kind,input,file);
        tx.Commit();
        return result;
    }

    long Append(long customer,string kind,JsonObject input,byte[]? file=null)
    {
        Require(Fields.ContainsKey(kind),"Unbekannter Vorgang.");
        JsonObject d=new();
        foreach(var key in Fields[kind].Split(' ')) d[key]=input.Field(key);
        string F(string key)=>d.Field(key);
        void Needed(string fields){
            foreach(var k in fields.Split(' ')) Require(F(k)!="",$"Bitte das Feld „{k}“ ausfüllen.");
        }
        if(d.ContainsKey("name")) Needed("name");
        if(kind=="Kunde"){
            Needed("nummer");
            Require(Query("SELECT 1 FROM customers WHERE number=@p0",F("nummer")).ExecuteScalar()==null,"Kundennummer bereits vergeben.");
            customer=(long)Query("INSERT INTO customers(number,name) VALUES(@p0,@p1) RETURNING id",F("nummer"),F("name")).ExecuteScalar()!;
        }
        var rows=History(customer);
        Require(kind=="Kunde" || rows.Count>0,"Kunde fehlt.");
        IEnumerable<JsonObject> Of(string type)=>rows.Where(x=>x.Field("art")==type);
        JsonObject Ref(string key,string type)=>Of(type).SingleOrDefault(x=>x.Field("id")==F(key))
            ?? throw new InvalidDataException($"Bitte {type} dieses Kunden auswählen.");
        if(d.ContainsKey("standort")) Ref("standort","Standort");
        if(d.ContainsKey("frist")) Require(DateOnly.TryParseExact(F("frist"),"yyyy-MM-dd",out _),"Bitte ein Datum wählen.");
        switch(kind){
            case "Anlage":
                if(F("gebäude")!="") Require(Ref("gebäude","Gebäude").Field("standort")==F("standort"),"Gebäude gehört zu anderem Standort.");
                if(F("direkt")=="" && new[]{"anzahl","kW","stunden","last"}.Any(k=>F(k)!="")) Needed("anzahl kW stunden last");
                d["energie"]=Annual(d);
                break;
            case "Messstelle":
                Needed("medium einheit gerät");
                d.Number("faktor",1000000,true);
                Require(!Of(kind).Any(x=>x.Field("gerät")==F("gerät")),"Gerätenummer bereits vergeben.");
                if(F("eltern")!=""){
                    var parent=Ref("eltern",kind);
                    Require(new[]{"standort","medium","einheit"}.All(k=>parent.Field(k)==F(k)),"Standort, Medium und Einheit müssen zum Hauptzähler passen.");
                }
                break;
            case "Arbeitspreis":
                var point=Ref("messstelle","Messstelle");
                var start=Time(F("ab"));
                d.Number("tarif",10000);
                Require(!Of(kind).Any(x=>x.Field("messstelle")==F("messstelle") && Time(x.Field("ab"))==start),
                    "Für diesen Zeitpunkt gibt es schon einen Arbeitspreis.");
                d["einheit"]="€/"+point.Field("einheit");
                break;
            case "Ablesung":
                var meter=Ref("messstelle","Messstelle");
                var date=Time(F("datum"));
                decimal value=d.Number("stand");
                foreach(var old in Of(kind).Where(x=>x.Field("messstelle")==F("messstelle"))){
                    int cmp=date.CompareTo(Time(old.Field("datum")));
                    Require(cmp!=0,"Ablesung für diesen Zeitpunkt bereits vorhanden.");
                    Require(cmp*(value-old.Number("stand"))>=0,"Rückläufiger Stand. Gerätewechsel oder Überlauf klären.");
                }
                d["gerät"]=meter.Field("gerät"); d["einheit"]=meter.Field("einheit");
                d["quelle"]=input.Field("quelle")=="CSV"?"CSV":"Manuell";
                break;
            case "Maßnahme":
                var asset=Ref("anlage","Anlage");
                Evaluate(d,Annual(asset)); break;
            case "Angebot":
                Needed("firma");
                var net=Money(d.Number("menge",100000,true)*d.Number("satz",1000000,true));
                d["netto"]=net; d["brutto"]=net+Money(net*d.Number("steuer",100)/100);
                Require(d.Number("brutto")>0,"Betrag zu klein.");break;
            case "Rechnung":
                var offer=Ref("angebot","Angebot");
                Require(!Of(kind).Any(x=>x.Field("angebot")==F("angebot")),"Angebot bereits berechnet.");
                d["brutto"]=offer.Number("brutto");break;
            case "Zahlung":
                var invoice=Ref("rechnung","Rechnung");
                var amount=d.Number("betrag",1000000000000,true);
                Require(DateOnly.TryParseExact(F("datum"),"yyyy-MM-dd",out _),"Zahlungsdatum prüfen.");
                Require(amount==Money(amount) && amount+Of(kind).Where(x=>x.Field("rechnung")==F("rechnung")).Sum(x=>x.Number("betrag"))<=invoice.Number("brutto"),"Centbetrag und offenen Posten prüfen.");
                break;
            case "Erledigt":
                Ref("aufgabe","Aufgabe");
                Require(!Of(kind).Any(x=>x.Field("aufgabe")==F("aufgabe")),"Bereits erledigt."); break;
            case "Prüfung":
                Ref("entwurf","KI-Entwurf"); Needed("entscheidung");break;
            case "KI-Entwurf": case "Notiz": Needed("notiz");break;
            case "Bericht": d["stand"]=rows.Last().Field("id");break;
            case "Dokument":
                Require(file is {Length:>0 and <=20971520} && Path.GetExtension(F("name")).ToLowerInvariant() switch{
                    ".pdf"=>file.AsSpan().StartsWith("%PDF-"u8),
                    ".png"=>file.AsSpan().StartsWith(new byte[]{137,80,78,71,13,10,26,10}),
                    ".jpg" or ".jpeg"=>file.AsSpan().StartsWith(new byte[]{255,216,255}),
                    _=>false},"Bitte PDF, PNG oder JPEG bis 20 MiB mit passender Dateisignatur wählen.");
                d["sha256"]=Convert.ToHexString(SHA256.HashData(file!));break;
        }
        Query("INSERT INTO events(customer,kind,stamp,actor,data,attachment) VALUES(@p0,@p1,@p2,@p3,@p4,@p5)",
            customer,kind,DateTimeOffset.UtcNow.ToString("O"),user,d.ToJsonString(),file).ExecuteNonQuery();
        return customer;
    }
    public byte[] Document(long customer,long id)
    {
        Authorize();
        return Query("SELECT attachment FROM events WHERE customer=@p0 AND id=@p1 AND kind='Dokument'",customer,id).ExecuteScalar() as byte[]
            ?? throw new InvalidDataException("Dokument nicht gefunden.");
    }
}
