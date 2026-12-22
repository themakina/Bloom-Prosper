using System.Globalization;  // ↳ Schreibt Zahlen in die Probedaten ohne Sprachabhängigkeit.
using System.Text.Json.Nodes;  // ↳ Baut Antworten im Format JSON-stat für die Lesung.
using Bloom;  // ↳ Nutzt Ergebnisse und Hofpost des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-066.12 · Weltmarkt-Modul. Die Probe liest Antworten im Format JSON-stat wie von Eurostat, prüft die Wahl des
// jüngsten vollständigen Monats und jede Ablehnung ohne Absturz, schaltet das Modul auf einem neuen Hof ein und aus,
// übernimmt eine Lesung mit Hofpost und spielt zwei gleiche Höfe mit und ohne Weltmarkt über 112 Tage. Gemessen werden
// der mittlere Kurs je Gruppe gegen den Zwilling, das Band, gleiches Wetter, Speichern und Laden sowie beschädigte
// Spielstände. Die Probedaten sind die Werte des Abrufs vom 20.12.2026 (Eurostat, prc_hicp_minr, Stand 17.12.2026),
// gekürzt auf die Gruppen des Tals. Die Probe braucht kein Internet.
public static class WorldMarketTests  // ↳ Bündelt die Proben des Weltmarkt-Moduls.
{  // ↳ Beginn von WorldMarketTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Weltmarkt · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Speichert, lädt und vergleicht die Bytes.
    static int rejected;  // ↳ Abgelehnte beschädigte Spielstände.
    static void Reject(Valley v,string what){  // ↳ Ein beschädigter Spielstand darf nicht gespeichert werden.
        try{ValleyStore.Encode(v);}catch(InvalidDataException){rejected++;return;}  // ↳ Die Ladeprüfung lehnt ab.
        throw new InvalidOperationException("Weltmarkt · beschädigter Spielstand angenommen · "+what);  // ↳ Sonst scheitert die Probe.
    }  // ↳ Ende von Reject
    static readonly CultureInfo German=CultureInfo.GetCultureInfo("de-DE");  // ↳ Deutsches Komma in der Ergebniszeile.

    // Werte des Abrufs: Deutschland, jährliche Veränderungsrate in Prozent, September bis November 2026.
    static readonly (string Code,string Label,double?[] Rates)[] Rows=[  // ↳ Je Kennung drei Monate, null für fehlende Werte.
        ("TOTAL","Total",[3.3,2.9,2.7]),  // ↳ Alle Waren und Dienstleistungen.
        ("CP01","Food and non-alcoholic beverages",[null,null,null]),  // ↳ Ohne Werte, prüft die Lücken.
        ("CP011","Food",[null,null,null]),  // ↳ Ohne Werte.
        ("CP0113","Fish and other seafood (ND)",[4.2,4.2,5.2]),  // ↳ Fisch.
        ("CP0114","Milk, other dairy products and eggs (ND)",[-2.9,-2.2,-1.8]),  // ↳ Milch und Eier.
        ("CP0116","Fruits and nuts (ND)",[-2.4,-2.0,-0.8]),  // ↳ Obst.
        ("CP0117","Vegetables, tubers, plantains, cooking bananas and pulses (ND)",[9.0,8.8,9.2])];  // ↳ Gemüse.
    static readonly string[] Months=["2026-09","2026-10","2026-11"];  // ↳ Monate der Probedaten.

    // Baut eine Antwort wie die Statistik-API von Eurostat. Varianten: dichte Werteliste, Kennungen als Liste, eine
    // Schnellschätzung für Dezember nur für alle Waren, Monate als „2026M11“, alle fünf Einheiten, anderes Land.
    internal static string Sample(bool dense=false,bool list=false,bool flash=false,bool sdmxMonths=false,bool units=false,string geo="DE",Func<string,double?,double?>? edit=null){  // ↳ Liefert den Text der Antwort.
        var months=flash?Months.Append("2026-12").ToArray():Months;  // ↳ Mit oder ohne Dezember.
        string[] unitCodes=units?["I25","I15","RCH_M","RCH_A","RCH_MV12MAVR"]:["RCH_A"];  // ↳ Eine oder alle Einheiten.
        int nu=unitCodes.Length,nc=Rows.Length,nt=months.Length;  // ↳ Größen.
        var cells=new double?[nu*nc*nt];  // ↳ Flache Liste: Einheit, Kennung, Monat.
        for(int u=0;u<nu;u++)for(int c=0;c<nc;c++)for(int t=0;t<nt;t++){  // ↳ Jede Zelle.
            double? rate=t<3?Rows[c].Rates[t]:Rows[c].Code=="TOTAL"?2.5:null;  // ↳ Dezember nur für alle Waren.
            if(edit!=null)rate=edit(Rows[c].Code,rate);  // ↳ Gezielte Änderung für Ablehnungen.
            cells[(u*nc+c)*nt+t]=unitCodes[u]=="RCH_A"?rate:rate is {} r?100+r*3:null;  // ↳ Andere Einheiten tragen andere Zahlen.
        }  // ↳ Ende der Zellen
        JsonNode Category(string[] codes,Func<string,string> label){  // ↳ Kennungen mit Position und Namen.
            JsonNode index=list?new JsonArray(codes.Select(x=>(JsonNode)JsonValue.Create(x)).ToArray()):new JsonObject(codes.Select((x,i)=>KeyValuePair.Create(x,(JsonNode?)JsonValue.Create(i))));  // ↳ Liste oder Zuordnung.
            return new JsonObject{["index"]=index,["label"]=new JsonObject(codes.Select(x=>KeyValuePair.Create(x,(JsonNode?)JsonValue.Create(label(x)))))};  // ↳ Mit Namen.
        }  // ↳ Ende von Category
        string Time(string m)=>sdmxMonths?m[..4]+"M"+m[5..]:m;  // ↳ Schreibweise der Monate.
        var root=new JsonObject{["version"]="2.0",["class"]="dataset",["label"]="Harmonised index of consumer prices (HICP) - ECOICOP ver.2 - indices and rates of change, monthly data",  // ↳ Kopf wie bei Eurostat.
            ["source"]="ESTAT",["updated"]="2026-12-17T11:00:00+0100",  // ↳ Stand der Daten.
            ["id"]=new JsonArray("freq","unit","coicop18","geo","time"),["size"]=new JsonArray(1,nu,nc,1,nt),  // ↳ Reihenfolge der Dimensionen.
            ["dimension"]=new JsonObject{  // ↳ Kennungen je Dimension.
                ["freq"]=new JsonObject{["label"]="Time frequency",["category"]=Category(["M"],_=>"Monthly")},  // ↳ Monatlich.
                ["unit"]=new JsonObject{["label"]="Unit of measure",["category"]=Category(unitCodes,x=>x)},  // ↳ Einheiten.
                ["coicop18"]=new JsonObject{["label"]="COICOP 2018",["category"]=Category(Rows.Select(r=>r.Code).ToArray(),x=>Rows.First(r=>r.Code==x).Label)},  // ↳ Warengruppen.
                ["geo"]=new JsonObject{["label"]="Geopolitical entity (reporting)",["category"]=Category([geo],x=>x)},  // ↳ Land.
                ["time"]=new JsonObject{["label"]="Time",["category"]=Category(months.Select(Time).ToArray(),x=>x)}},  // ↳ Monate.
            ["extension"]=new JsonObject{["agencyId"]="ESTAT",["id"]="PRC_HICP_MINR"}};  // ↳ Zusatzfelder, die die Lesung übergeht.
        if(dense)root["value"]=new JsonArray(cells.Select(x=>x is {} v?(JsonNode)JsonValue.Create(v):null).ToArray());  // ↳ Dichte Liste mit null.
        else root["value"]=new JsonObject(cells.Select((x,i)=>(x,i)).Where(p=>p.x!=null).Select(p=>KeyValuePair.Create(p.i.ToString(CultureInfo.InvariantCulture),(JsonNode?)JsonValue.Create(p.x!.Value))));  // ↳ Dünne Liste mit Schlüsseln.
        if(flash)root["status"]=new JsonObject{[(nt-1).ToString(CultureInfo.InvariantCulture)]="e"};  // ↳ Schätzung im jüngsten Monat.
        return root.ToJsonString();  // ↳ Text der Antwort.
    }  // ↳ Ende von Sample
    // Die erwartete Lesung für November 2026.
    internal static WorldReading November=>new(WorldReading.Eurostat,"2026-11",27,new(){["gemuese"]=92,["obst"]=-8,["milch"]=-18,["fisch"]=52});  // ↳ In Promille.
    // Zählt die Meldungen des Weltmarkts in der Hofpost.
    static int Posts(Valley v)=>v.Notices.Count(n=>n.Kind==BulletinKind.Market&&n.Text.StartsWith("Weltmarkt · ",StringComparison.Ordinal));  // ↳ Neueste stehen vorn.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        rejected=0;  // ↳ Zählt nur diesen Lauf.
        int forms=Reading();  // ↳ Lesen der Antworten.
        Switch();  // ↳ Schalter, Übernahme und Hofpost.
        var (gaps,band)=Nights();  // ↳ Zwei Zwillingshöfe über 112 Tage.
        Off();  // ↳ Ausschalten und Rückkehr zur Mitte.
        Broken();  // ↳ Beschädigte Spielstände.
        Console.WriteLine($"OK WELTMARKT · {forms} Formen gelesen, jüngster vollständiger Monat November 2026, Ablehnungen ohne Absturz · Grundstimmung halber Abstand zur Teuerung, höchstens ±5 % · "+  // ↳ Lesung.
            $"Zwillinge über 112 Tage: {gaps} · Nachfrage im Band {band} · Wetter gleich · Schalter je Hof, Hofpost je Monat · {rejected} beschädigte Spielstände abgelehnt");  // ↳ Wirkung und Prüfung.
    }  // ↳ Ende von Run

    // Antworten lesen: alle Formen ergeben dieselbe Lesung, jede Abweichung eine Ablehnung mit Grund.
    static int Reading(){  // ↳ Liefert die Zahl der gelesenen Formen.
        var want=November;int forms=0;  // ↳ Erwartete Lesung.
        foreach(var (text,what) in new[]{(Sample(),"dünne Werteliste"),(Sample(dense:true),"dichte Werteliste"),(Sample(list:true),"Kennungen als Liste"),  // ↳ Gleichwertige Formen.
            (Sample(flash:true),"Schnellschätzung nur für alle Waren"),(Sample(sdmxMonths:true),"Monate als 2026M11"),(Sample(units:true),"alle fünf Einheiten"),(Sample(dense:true,list:true,units:true,flash:true),"alles zusammen")}){  // ↳ Weitere Formen.
            var r=WorldReading.FromJsonStat(text,out string error);  // ↳ Lesung.
            Check(r!=null&&error==""&&r.Same(want)&&r.Valid(),$"{what}: {error} {r}");  // ↳ Dieselbe Lesung.
            forms++;  // ↳ Zählt die Form.
        }  // ↳ Ende der Formen
        Check(want.Mood("gemuese")==32&&want.Mood("obst")==-17&&want.Mood("milch")==-22&&want.Mood("fisch")==12&&want.Mood("blumen")==0,"Grundstimmung November");  // ↳ Halber Abstand zur Teuerung 2,7 %.
        Check(WorldReading.Month("2026-11")=="November 2026"&&WorldReading.Month("2026-13")==null&&WorldReading.Month("2026/11")==null&&WorldReading.Month(null)==null,"Monat in Worten");  // ↳ Nur gültige Monate.
        var strong=new WorldReading(WorldReading.Eurostat,"2022-10",116,new(){["gemuese"]=500,["obst"]=-500});  // ↳ Grenzwerte.
        Check(strong.Mood("gemuese")==WorldReading.Reach&&strong.Mood("obst")==-WorldReading.Reach,"Grundstimmung begrenzt");  // ↳ Höchstens ±50 Promille.
        // Ablehnungen: jede liefert null und einen Grund, keine wirft eine Ausnahme.
        var wrong=new (string Text,string What)[]{("","leer"),("nicht json","kein JSON"),("[1,2]","Liste statt Datensatz"),("{\"id\":[],\"size\":[]}","ohne Dimensionen"),  // ↳ Formfehler.
            (Sample().Replace("\"time\"","\"zeit\""),"ohne Monat"),(Sample(geo:"FR"),"falsches Land"),(Sample().Replace("RCH_A","I25"),"falsche Einheit"),  // ↳ Inhaltliche Fehler.
            (Sample().Replace("CP011","XX011"),"ohne Gruppen des Tals"),(Sample(edit:(c,v)=>c=="CP0117"&&v!=null?150:v),"Teuerung über 50 %"),  // ↳ Grenzen.
            (Sample(edit:(c,v)=>c=="TOTAL"?null:v),"ohne Teuerung aller Waren"),(Sample()[..200],"abgeschnitten"),(Sample().Replace("\"size\":[1,1,7,1,3]","\"size\":[1,1,7,1,9]"),"Größe passt nicht")};  // ↳ Lücken und Bruch.
        foreach(var (text,what) in wrong){  // ↳ Jede Ablehnung.
            WorldReading? r=null;string error="";  // ↳ Ergebnis.
            try{r=WorldReading.FromJsonStat(text,out error);}catch(Exception e){throw new InvalidOperationException($"Weltmarkt · {what} wirft {e.GetType().Name}");}  // ↳ Keine Ausnahme.
            Check(r==null&&error.Length>0,$"{what} abgelehnt");  // ↳ Mit Grund.
        }  // ↳ Ende der Ablehnungen
        return forms;  // ↳ Zahl der Formen.
    }  // ↳ Ende von Reading

    // Schalter und Übernahme auf einem neuen Hof, Ablehnung auf alten Höfen und bei ungültigen Lesungen.
    static void Switch(){  // ↳ Ohne Nacht.
        var old=Valley.Create(263);  // ↳ Probenhof ohne Börse.
        Check(!old.SetWorldMarket(true).Ok&&!old.WorldOn&&!old.LinkWorld(November).Ok,"Ohne Börse kein Weltmarkt");  // ↳ Nur neue Höfe.
        var v=Valley.NewFarm(263);int notes=Posts(v);  // ↳ Neuer Hof mit Börse, ohne Meldung vom Weltmarkt.
        Check(!v.WorldOn&&v.WorldPrices==null&&!v.LinkWorld(November).Ok&&v.Tape!.World==null,"Ohne Schalter keine Übernahme");  // ↳ Aus ist der Normalfall.
        Check(v.SetWorldMarket(true).Ok&&v.WorldOn&&v.WorldPrices==null&&!v.SetWorldMarket(true).Ok,"Schalter an, noch ohne Daten");  // ↳ Doppelte Umstellung abgelehnt.
        Check(v.WorldMood("tomato")==0,"Ohne Daten keine Grundstimmung");  // ↳ Mitte wie bisher.
        var bad=new WorldReading(WorldReading.Eurostat,"2026-11",27,new(){["kaffee"]=50});  // ↳ Fremde Gruppe.
        Check(!v.LinkWorld(bad).Ok&&!v.LinkWorld(November with{Source="x\n"}).Ok&&!v.LinkWorld(November with{Period="2026-13"}).Ok&&v.WorldPrices==null,"Ungültige Lesungen abgelehnt");  // ↳ Prüfung vor der Übernahme.
        var reading=November;  // ↳ Lesung des Clients.
        Check(v.LinkWorld(reading).Ok&&v.WorldPrices!.Same(reading)&&!ReferenceEquals(v.WorldPrices.Rates,reading.Rates)&&v.Tape!.WorldSince==v.F.Day,"Lesung übernommen als eigene Kopie");  // ↳ Getrennt vom Zwischenspeicher.
        reading.Rates["gemuese"]=400;  // ↳ Der Client ändert seinen Zwischenspeicher.
        Check(v.WorldPrices!.Rates["gemuese"]==92,"Spielstand bleibt unberührt");  // ↳ Keine geteilte Liste.
        Check(notes==0&&Posts(v)==1&&v.Notices[0].Text==Valley.WorldNotice(November)&&v.Notices[0].Kind==BulletinKind.Market&&v.Notices[0].Path=="","Hofpost zum neuen Monat · "+v.Notices[0].Text);  // ↳ Eine Nachricht ganz oben, nur im Posteingang.
        Check(!v.LinkWorld(November).Ok&&Posts(v)==1,"Gleiche Lesung nicht doppelt");  // ↳ Nichts zu tun.
        Check(v.LinkWorld(November with{Total=26}).Ok&&Posts(v)==1,"Korrektur im selben Monat ohne neue Hofpost");  // ↳ Eurostat überarbeitet Werte.
        Check(v.LinkWorld(November with{Period="2026-12"}).Ok&&Posts(v)==2,"Neuer Monat mit Hofpost");  // ↳ Nächster Monat.
        Check(v.WorldMood("tomato")==(92-27)/2&&v.WorldMood("apple")==(-8-27)/2&&v.WorldMood("egg")==(-18-27)/2&&v.WorldMood("carp")==(52-27)/2,"Grundstimmung je Ware");  // ↳ Gemüse, Obst, Ei, Fisch.
        Check(v.WorldMood("lavender")==0&&v.WorldMood("sunflower")==0&&v.WorldMood("berry")==v.WorldMood("apple"),"Schnittblumen ohne, Erdbeere als Obst");  // ↳ Zuordnung.
        Check(v.WorldMood("kaese")==v.WorldMood("egg")&&v.WorldMood("joghurt")==v.WorldMood("egg")&&v.WorldMood("honig")==0&&v.WorldMood("wolle")==0,"Ziegenkäse und Joghurt wie Milch und Eier, Honig und Wolle ohne");  // ↳ Waren der Weidetiere und der Imkerei.
        Check(Valley.Content.Goods.Where(g=>Valley.Content.Recipe(g.Key)).All(g=>v.WorldMood(g.Key)==v.WorldMood(g.Value.Input)),"Eingekochtes folgt seiner Zutat");  // ↳ Wie an der Börse.
        Check(Valley.Content.Goods.Keys.Where(MarketTape.Traded).All(k=>Valley.WorldGroup(k)!=null^Valley.WorldFree(k)),"Jede Ware mit Kurs hat genau eine Gruppe oder steht bewusst ohne Weltmarkt");  // ↳ Neue Waren fallen auf, ebenso eine Ware mit Gruppe in der Ausnahmeliste.
        Check(v.MarketFacts().Contains(" · Weltmarkt Gemüse +3,2 %"),"Fakten für das Modell der Börse · "+v.MarketFacts());  // ↳ Das Modell sieht die Grundstimmung.
        Check(v.SetMarketCourses(false).Ok&&v.WorldMood("tomato")==0&&v.SetMarketCourses(true).Ok&&v.WorldMood("tomato")==32,"Angehaltene Börse ohne Grundstimmung");  // ↳ Nur die laufende Börse.
        Reload(v);  // ↳ Speichern und Laden mit Lesung.
    }  // ↳ Ende von Switch

    // Gleiche Höfe paarweise, einer mit Weltmarkt: mittlere Kurse je Gruppe über mehrere Paare, Band, Wetter, Speichern und Laden.
    // Weil Meldungen tief und hoch ab der Grundstimmung messen, wählen beide Zwillinge dieselben Meldungen. Der Abstand ihrer
    // Kurse ist dann fast genau die Grundstimmung. Zählte die Auswahl ab der Mitte, zögen zusätzliche Meldungen das Ei zurück.
    internal static readonly uint[] Seeds=[9331,4127,77003,1559,26881,600917];  // ↳ Sechs Höfe, jeder mit eigenem Wetter und eigenen Meldungen.
    static (string Gaps,string Band) Nights(){  // ↳ Liefert die Messzeilen.
        var sum=new Dictionary<string,(long A,long B,int N)>();double low=2,high=0;  // ↳ Kurssummen je Gruppe und Nachfragegrenzen.
        foreach(uint seed in Seeds){  // ↳ Ein Paar je Hof.
            var a=Valley.NewFarm(seed);var b=Valley.NewFarm(seed);  // ↳ Zwillinge.
            Check(a.SetWorldMarket(true).Ok&&a.LinkWorld(November).Ok,"Zwilling mit Weltmarkt");  // ↳ Nur einer mit Daten.
            for(int day=1;day<=112;day++){  // ↳ 112 Nächte.
                Check(a.Finish().Ok&&b.Finish().Ok,"Tagesabschluss "+day);  // ↳ Ohne Spielerhandlung.
                Check(a.F.Weather==b.F.Weather&&a.F.Season==b.F.Season,$"Hof {seed} · Wetter gleich an Tag {a.F.Day}");  // ↳ Der Weltmarkt zieht keine Zufallszahl.
                foreach(var (k,q) in a.F.Market){low=Math.Min(low,q.Interest);high=Math.Max(high,q.Interest);}  // ↳ Nachfrage im Band.
                if(day>=30)foreach(var k in Valley.Content.Goods.Keys.Where(k=>MarketTape.Traded(k)&&a.F.Market.ContainsKey(k))){  // ↳ Nach dem Einschwingen.
                    string g=Valley.WorldGroup(k)??"ohne";  // ↳ Gruppe der Ware.
                    var s=sum.GetValueOrDefault(g);sum[g]=(s.A+a.CourseLevel(k),s.B+b.CourseLevel(k),s.N+1);  // ↳ Kurs mit und ohne Weltmarkt über alle Paare.
                }  // ↳ Ende der Waren
                if(day%28==0){a=Reload(a);b=Reload(b);}  // ↳ Alle vier Wochen speichern und laden.
            }  // ↳ Ende der Nächte
        }  // ↳ Ende der Paare
        Check(low>=.82&&high<=1.18,$"Nachfrage im Band {low} bis {high}");  // ↳ Harte Grenze.
        int Gap(string g)=>sum.TryGetValue(g,out var s)&&s.N>0?(int)Math.Round((s.A-s.B)/(double)s.N):0;  // ↳ Mittlerer Abstand in Promille.
        foreach(var (key,_,name) in WorldReading.Groups){  // ↳ Jede Gruppe.
            int want=November.Mood(key),got=Gap(key);  // ↳ Erwartet etwa die Grundstimmung.
            Check(Math.Abs(got-want)<=4,$"{name}: mittlerer Kurs {got} statt etwa {want} Promille");  // ↳ Nur Rundung und der Rand des Bands lassen Spiel.
        }  // ↳ Ende der Gruppen
        Check(Math.Abs(Gap("ohne"))<=4,"Schnittblumen ohne Grundstimmung · "+Gap("ohne"));  // ↳ Dieselben Meldungen, also derselbe Kurs.
        string gaps=string.Join(", ",WorldReading.Groups.Select(g=>$"{g.Name} {Valley.Percent(Gap(g.Key))}"))+$", Schnittblumen {Valley.Percent(Gap("ohne"))}";  // ↳ Messzeile.
        return (gaps,$"{low.ToString("0.00",German)} bis {high.ToString("0.00",German)}");  // ↳ Messwerte.
    }  // ↳ Ende von Nights

    // Ausschalten verwirft die Lesung, die Kurse kehren wieder zur Mitte zurück.
    static void Off(){  // ↳ Zwei Wochen nach dem Ausschalten.
        var v=Valley.NewFarm(182971);  // ↳ Eigener Hof.
        Check(v.SetWorldMarket(true).Ok&&v.LinkWorld(new WorldReading(WorldReading.Eurostat,"2026-11",0,new(){["gemuese"]=100,["obst"]=100,["milch"]=100,["fisch"]=100})).Ok,"Starke Lesung");  // ↳ Alle Gruppen +5 %.
        for(int day=0;day<40;day++)Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Kurse schwingen ein.
        double before=Mean(v);  // ↳ Mittlerer Kurs mit Weltmarkt.
        Check(v.SetWorldMarket(false).Ok&&!v.WorldOn&&v.Tape!.World==null&&v.Tape.WorldSince==0&&v.WorldMood("tomato")==0,"Ausschalten verwirft die Lesung");  // ↳ Keine Daten mehr.
        v=Reload(v);  // ↳ Der Spielstand ohne Lesung.
        for(int day=0;day<40;day++)Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Rückkehr zur Mitte.
        double after=Mean(v);  // ↳ Mittlerer Kurs danach.
        Check(before>=30&&Math.Abs(after)<before/2,$"Kurse kehren zur Mitte zurück: {before:0} → {after:0} Promille");  // ↳ Wirkung endet.
    }  // ↳ Ende von Off
    static double Mean(Valley v)=>Valley.Content.Goods.Keys.Where(k=>MarketTape.Traded(k)&&v.F.Market.ContainsKey(k)&&Valley.WorldGroup(k)!=null).Average(k=>(double)v.CourseLevel(k));  // ↳ Mittel der Waren mit Gruppe.

    // Beschädigte Spielstände: Lesung ohne Schalter, falscher Monat, Grenzen, fremde Gruppe, falscher Tag.
    static void Broken(){  // ↳ Jede Abweichung wird beim Speichern abgelehnt.
        var v=Valley.NewFarm(263);  // ↳ Neuer Hof.
        Check(v.SetWorldMarket(true).Ok&&v.LinkWorld(November).Ok&&v.Finish().Ok,"Hof mit Lesung");  // ↳ Gültiger Ausgangsstand.
        var cases=new (Action<MarketTape> Damage,string What)[]{  // ↳ Je ein Fehler.
            (t=>t.WorldOn=false,"Lesung ohne Schalter"),(t=>t.World=t.World! with{Period="2026-00"},"falscher Monat"),  // ↳ Schalter und Monat.
            (t=>t.World=t.World! with{Total=501},"Teuerung über 50 %"),(t=>t.World!.Rates["gemuese"]=-501,"Gruppe unter −50 %"),  // ↳ Grenzen.
            (t=>t.World!.Rates["kaffee"]=10,"fremde Gruppe"),(t=>t.World=t.World! with{Rates=[]},"ohne Gruppe"),  // ↳ Gruppen.
            (t=>t.World=t.World! with{Source=""},"ohne Quelle"),(t=>t.World=t.World! with{Source=new string('x',81)},"Quelle zu lang"),(t=>t.World=t.World! with{Source="Eurostat\u0007"},"Steuerzeichen"),  // ↳ Quelle.
            (t=>t.WorldSince=0,"ohne Tag der Übernahme"),(t=>t.WorldSince=v.F.Day+1,"Übernahme in der Zukunft"),(t=>{t.World=null;},"Tag ohne Lesung")};  // ↳ Tag der Übernahme.
        foreach(var (damage,what) in cases){  // ↳ Jeder Fall auf einer frischen Kopie.
            var copy=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Gültige Kopie.
            damage(copy.S.Tape!);Reject(copy,what);  // ↳ Beschädigen und prüfen.
        }  // ↳ Ende der Fälle
    }  // ↳ Ende von Broken
}  // ↳ Ende von WorldMarketTests
