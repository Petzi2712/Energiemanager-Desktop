using Energy;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;

var dir=Directory.CreateTempSubdirectory();
try{
    var file=Path.Combine(dir.FullName,"test.db");
    using var db=new Store(file);
    if(args.Contains("--bridge")){
        while(Console.ReadLine() is string line){
            try{
                var q=JsonNode.Parse(line).AsObject();
                var d=q["data"].AsObject();
                var id=long.Parse(q.Field("customer"));
                switch(q.Field("action")){
                    case "init": db.Logout(); Console.WriteLine(JsonSerializer.Serialize(new{configured=db.Configured}));continue;
                    case "setup":case "login": db.Login(d.Field("user"),d.Field("pass"),q.Field("action")=="setup");break;
                    case "save":id=db.Save(id,q.Field("kind"),d);break;
                    case "view":break;
                    default:throw new InvalidDataException("Ungetestete Plattformaktion");
                }
                Console.WriteLine(JsonSerializer.Serialize(db.View(id)));
            }catch(Exception e){Console.WriteLine(JsonSerializer.Serialize(new{error=e.Message}));}
        }
        return;
    }
    int checks=0;
    void Check(bool success,string label){
        if(!success)throw new Exception(label);
        Console.WriteLine("OK "+label);
        checks++;
    }
    void Reject(Action action,string label){
        try{action();}catch(Exception e) when (e is InvalidDataException or CryptographicException or IOException){
            Check(true,label);return;
        }
        throw new Exception(label);
    }
    var installed=new Version("0.3.0.0");
    string manifest=JsonSerializer.Serialize(new{release=new{version="0.4.0",size=3,commit=new string('a',40),sha256=Convert.ToHexString(SHA256.HashData("abc"u8))}});
    var update=Release.Parse(manifest,installed);
    Check(update.Url.EndsWith("/SysDatIQ-Setup-0.4.0.msi"),"Update für neuere Version");
    Check(Release.Parse(manifest,new Version("0.4.0.0"))==null && Release.Parse(manifest,new Version("1.0"))==null,"Keine Neuinstallation oder Rückstufung");
    Check(Release.Parse("""{"release":null}""",installed)==null,"Leerer Freigabekanal");
    Reject(()=>Release.Parse(manifest.Replace(new string('a',40),"../main"),installed),"Fremde Paketadresse");
    Reject(()=>Release.Parse(manifest.Replace("0.4.0","0.4.0.1"),installed),"Ungültige MSI-Version");
    void Download(string bytes)=>update.CopyVerifiedAsync(new MemoryStream(System.Text.Encoding.ASCII.GetBytes(bytes)),Path.Combine(dir.FullName,bytes),default).GetAwaiter().GetResult();
    Download("abc");
    Reject(()=>update.VerifyAsync(new MemoryStream("def"u8.ToArray()),default).GetAwaiter().GetResult(),"Manipulation vor Installation");
    Check(File.ReadAllText(Path.Combine(dir.FullName,"abc"))=="abc","SHA-256 und Dateigröße");
    Reject(()=>Download("ab"),"Abgebrochener Download");
    Reject(()=>Download("abcd"),"Zu großer Download");
    Reject(()=>Download("abd"),"Geändertes Paket");
    if(args.Contains("--github"))Console.WriteLine("GitHub erreichbar, neueres Update = "+(Release.CheckAsync(installed).GetAwaiter().GetResult()!=null));
    const string pw="synthetisch-12345";
    using(var demo=new Store(Path.Combine(dir.FullName,"demo.db"))){
        demo.Login("Test",pw,true);
        var now=DateTimeOffset.Parse("2026-03-30T12:00:00+02:00");
        long demoId=SysDatIQ.Sample.Create(demo,now);
        var entries=JsonSerializer.SerializeToNode(demo.View(demoId))["rows"].AsArray().Select(x=>x.AsObject()).ToArray();
        long meterId=long.Parse(entries.Single(x=>x.Field("art")=="Messstelle").Field("id"));
        var result=Analysis.Calculate(entries,meterId,now,30);
        Check(result.Readings.Length==29 && result.Usage==17996 && result.Cost==4427.02m,"Lokaltest mit 29 Ablesungen");
        Check(!db.Configured,"Eigene Datenbank für den Testkunden");
    }
    byte[] salt=RandomNumberGenerator.GetBytes(16);
    foreach(var value in new[]{pw,"Grüße aus dem Test!"}){
        var expected=Rfc2898DeriveBytes.Pbkdf2(value,salt,600000,HashAlgorithmName.SHA256,32);
        Check(CryptographicOperations.FixedTimeEquals(expected,Store.CompatibleKey(value,salt)),"PBKDF2-Kompatibilität");
    }
    Reject(()=>db.View(1),"Zugriff ohne Anmeldung");
    Reject(()=>db.Login("A","abc",true),"Schwaches Kennwort");
    db.Login("A",pw,true);
    Reject(()=>db.Login("A",pw,true),"Ersteinrichtung einmalig");
    Reject(()=>db.Login("A","falsches-kennwort",false),"Falsches Kennwort");
    db.Login("A",pw,false);
    long a=db.Save(0,"Kunde",new(){["name"]="Test A",["nummer"]="A"});
    long b=db.Save(0,"Kunde",new(){["name"]="Test B",["nummer"]="B"});
    Reject(()=>db.Save(0,"Kunde",new(){["name"]="C",["nummer"]="A"}),"Kundennummer eindeutig");
    JsonObject[] Rows()=>JsonSerializer.SerializeToNode(db.View(a))["rows"].AsArray().Select(x=>x.AsObject()).ToArray();
    JsonObject Last(string type)=>Rows().Last(x=>x.Field("art")==type);
    Check(Rows().Length==1,"Getrennte Akten");
    db.Save(a,"Standort",new(){["name"]="Test"});
    var site=Last("Standort").Field("id");
    Reject(()=>db.Save(b,"Gebäude",new(){["name"]="X",["standort"]=site}),"Fremder Standort");
    db.Save(a,"Gebäude",new(){["name"]="Halle",["standort"]=site});
    JsonObject asset=new(){["name"]="Motor",["standort"]=site,["gebäude"]=Last("Gebäude").Field("id"),["anzahl"]=2,["stunden"]=1000,["kW"]="1,5",["last"]=50};
    db.Save(a,"Anlage",asset);
    Check(Last("Anlage").Number("energie")==1500,"Jahresenergie");
    asset["direkt"]=0;
    Check(Domain.Annual(asset)==0 && Domain.Annual(new())==null,"Direktwert und unbekannt");
    db.Save(a,"Maßnahme",new(){["name"]="Optimierung",["anlage"]=Last("Anlage").Field("id"),["prozent"]=20,["preis"]="0,3",["investition"]=180,["förderung"]=20,["mehrkosten"]=10,["jahre"]=2,["zins"]=0});
    var plan=Last("Maßnahme");
    Check(plan.Number("ersparnis")==300 && plan.Number("amortisation")==2 && plan.Number("kapitalwert")==0,"Wirtschaftlichkeit");
    db.Save(a,"Messstelle",new(){["name"]="M",["standort"]=site,["medium"]="Strom",["einheit"]="kWh",["gerät"]="G",["faktor"]=3});
    var m=Last("Messstelle").Field("id");
    db.Save(a,"Ablesung",new(){["messstelle"]=m,["stand"]=10,["datum"]="2026-10-25T02:30+02:00"});
    Check(Last("Messstelle")["verbrauch"]==null,"Einzelwert ohne Verbrauch");
    string csv=$"Messstelle;Zeitpunkt;Stand\n{m};2026-10-25T02:30+01:00;100010";
    db.Import(a,m,csv,false);
    Check(Last("Messstelle")["verbrauch"]==null,"Vorschau ohne Änderung");
    Reject(()=>db.Import(a,m,csv+"\nfehler",true),"Ungültige CSV atomar");
    db.Import(a,m,csv,true);
    Check(Last("Messstelle").Number("verbrauch")==300000,"Zeitumstellung, Faktor und Ausreißer");
    Reject(()=>db.Import(a,m,csv,true),"Doppelimport");
    Reject(()=>db.Import(b,m,csv,true),"Fremde Messstelle");
    var end=Domain.Time("2026-10-25T02:30+01:00");
    Analysis Results(int days=30)=>Analysis.Calculate(Rows(),long.Parse(m),end,days);
    Check(Results().Cost==null && Results().PerDay==7200000,"Fehlender Preis und tatsächliche Dauer bei Zeitumstellung");
    JsonObject Tariff(string from,string price)=>new(){["messstelle"]=m,["ab"]=from,["tarif"]=price};
    Reject(()=>db.Save(b,"Arbeitspreis",Tariff("2026-10-01T00:00+02:00","0,25")),"Kundenfremder Tarif");
    db.Save(a,"Arbeitspreis",Tariff("2026-10-25T02:30+02:00","0,25"));
    db.Save(a,"Arbeitspreis",Tariff("2026-10-25T02:30+01:00","0,30"));
    Check(Results().Cost==75000 && Results().Usage==300000,"Preiswechsel am Intervallende");
    Reject(()=>db.Save(a,"Arbeitspreis",Tariff("2026-10-25T01:30+00:00","0,50")),"Doppelter Preiszeitpunkt");
    db.Save(a,"Arbeitspreis",Tariff("2026-10-25T02:00+01:00","0,20"));
    Check(Results().Cost==null && Results().Intervals.Length==1,"Kein erfundener Verbrauch bei Tarifwechsel");
    db.Save(a,"Ablesung",new(){["messstelle"]=m,["stand"]=50010,["datum"]="2026-10-25T02:00+01:00"});
    Check(Results().Cost==67500,"Zwischenablesung ermöglicht exakte Kosten");
    end=end.AddDays(10);
    Check(Results(7).Usage==null && Results(0).Usage==300000,"Zeitraumfilter und leerer Zeitraum");
    db.Save(a,"Angebot",new(){["name"]="Analyse",["firma"]="Test",["menge"]=2,["satz"]=50,["steuer"]=19,["frist"]="2026-01-01"});
    db.Save(a,"Rechnung",new(){["angebot"]=Last("Angebot").Field("id"),["frist"]="2026-02-01"});
    void Pay(int value)=>db.Save(a,"Zahlung",new(){["rechnung"]=Last("Rechnung").Field("id"),["betrag"]=value,["datum"]="2026-02-01"});
    Pay(20);
    Check(Last("Rechnung").Number("offen")==99,"Teilzahlung");
    Reject(()=>Pay(100),"Überzahlung");
    Pay(99);
    Check(Last("Rechnung").Number("offen")==0,"Ausgleich");
    var bytes="%PDF-1.4 Test"u8.ToArray();
    db.Save(a,"Dokument",new(){["name"]="Test.pdf"},bytes);
    long doc=long.Parse(Last("Dokument").Field("id"));
    Reject(()=>db.Document(b,doc),"Fremder Beleg");
    Reject(()=>db.Save(a,"Dokument",new(){["name"]="Test.png"},bytes),"Falsche Signatur");
    var backup=file+".backup";
    Check(db.DailyBackup(dir.FullName,pw) && !db.DailyBackup(dir.FullName,pw),"Sicherung einmal pro Anmeldetag");
    db.Backup(backup,pw);
    Reject(()=>Store.Restore(backup,file+"2","falsch"),"Backup-Kennwort");
    Store.Restore(backup,file+"2",pw);
    Reject(()=>Store.Restore(backup,file+"2",pw),"Keine Überschreibung");
    using var restored=new Store(file+"2");
    restored.Login("A",pw,false);
    Check(restored.Document(a,doc).SequenceEqual(bytes) && JsonSerializer.Serialize(restored.View(a))==JsonSerializer.Serialize(db.View(a)),"Wiederherstellung mit Dokument und Historie");
    Console.WriteLine($"{checks} Prüfungen bestanden.");
}finally{dir.Delete(true);}
