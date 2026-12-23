using Bloom;  // ↳ Nutzt Ergebnisse und Begriffe des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-093.03 · Geschichte der Region. Geprüft werden der Katalog der elf Orte mit Startprüfung, Hinweisen und Wertung,
// eine feste Folge von Streifzügen über sechs Frühlingstage, Sommer, Herbst und Winter mit je höchstens einem Ort,
// Jahreszeiten und Schwellen, Hofpost, Hofchronik und vier Auszeichnungen, Speichern und Laden ohne doppelte Belohnung,
// ältere Spielstände und falsche Speicherteile. Alle Höfe entstehen aus Seed 263 wie in der Probe des Umlands.
// BP-093.04 · Die drei Orte am Talhang folgen im Herbst und Winter auf die acht Orte von Wald und Bach.
public static class RegionTests  // ↳ Teil des Kurzlaufs Tal.Tests --umland
{  // ↳ Beginn von RegionTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Geschichte der Region · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static void Drain(Valley v){  // ↳ Wartet, bis Gang und Heimweg erledigt sind.
        for(int i=0;v.Busy||v.Player.Next!=null;i++){Check(i<80000,"Gang endet nicht · "+v.Message);v.Advance(.05/Valley.ClockRate);}  // ↳ Jede Spielminute in zwanzig Schritten.
    }  // ↳ Ende von Drain
    static int Honours(Valley v)=>v.Annals.Honours.Count(h=>h.Id.StartsWith("region_",StringComparison.Ordinal));  // ↳ Eingetragene Stufen der Heimatkunde.
    // Ansehen ohne andere Wertungen: Gänge an den Bach bringen seit BP-047.14 je nach Jahreszeit neue Fischarten und damit
    // Stufen der Vielfalt. Die Probe vergleicht nur, was die Heimatkunde beiträgt.
    static int Points(Valley v)=>v.Standing().Points-v.Annals.Honours.Where(h=>!h.Id.StartsWith("region_",StringComparison.Ordinal)).Sum(h=>HonourBook.ById[h.Id].Points);  // ↳ Gesamtes Ansehen abzüglich fremder Stufen.
    static int Lines(Valley v)=>v.ChronicleLines(RegionHistory.Kind).Count(l=>l.Kind==RegionHistory.Kind);  // ↳ Zeilen der Orte, ohne die Auszeichnungen mit demselben Wort.
    // Spielt die Tage bis zur gewünschten Jahreszeit über echte Tageswechsel.
    static void Season(Valley v,int season){  // ↳ Höchstens ein Spieljahr.
        for(int i=0;i<200&&v.F.Season!=season;i++)Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Schlafen bis zum nächsten Morgen.
        Check(v.F.Season==season,$"Jahreszeit {season} erreicht");  // ↳ Die Probe braucht die Jahreszeit.
    }  // ↳ Ende von Season
    // Ein Streifzug wie im Spiel: Vorschau, Start, Rückkehr und Heimweg. Prüft die Vorhersage, höchstens einen neuen Ort,
    // Hofpost, Hofchronik und Laden danach. Liefert den geladenen Hof und den Schlüssel des neuen Orts oder "".
    static (Valley V,string Key) Trip(Valley v,string place){  // ↳ place ist Talwald, Talbach oder Talhang.
        var quote=v.PreviewForay(place);int trip=(v.S.Outskirts?.Trips??0)+1;Check(quote.Ok,$"Streifzug {trip} · {quote.Problem}");  // ↳ Der Gang ist möglich.
        string due=v.RegionDue(place,trip)?.Key??"";var known=v.RegionFound().Select(e=>e.Find.Key).ToHashSet();  // ↳ Vorhersage und entdeckte Orte davor.
        int notes=v.Notices.Count(n=>n.Path==RegionHistory.Path);  // ↳ Meldungen zur Geschichte davor.
        Check(v.Foray(quote).Ok,$"Start {trip}");Drain(v);  // ↳ Gang, Rückkehr und Heimweg.
        var fresh=v.RegionFound().Where(e=>!known.Contains(e.Find.Key)).ToArray();  // ↳ Neu entdeckte Orte.
        Check(fresh.Length==(due==""?0:1)&&(due==""||fresh[0].Find.Key==due&&fresh[0].Day==v.F.Day),$"Streifzug {trip} · erwartet „{due}“");  // ↳ Genau die Vorhersage, mit dem heutigen Tag.
        if(due!=""){  // ↳ Neuer Ort: Hofpost und Hofchronik.
            var r=fresh[0].Find;var note=v.Notices.FirstOrDefault(n=>n.Path==RegionHistory.Path);  // ↳ Jüngste Meldung zur Geschichte der Region.
            Check(note is {Kind:BulletinKind.Farm,Site:0}&&note.Day==v.F.Day&&note.Text==$"Geschichte der Region   ·   {r.Where} entdeckt: {r.Name}. {r.Owner}. Eingetragen in der Hofchronik.",  // ↳ Text mit Eigentum und Zustand.
                $"Hofpost {r.Name}");  // ↳ Meldung im Fehlerfall.
            var line=v.ChronicleLines(RegionHistory.Kind).FirstOrDefault(l=>l.Title==r.Name);  // ↳ Zeile der Hofchronik.
            Check(line is {Kind:RegionHistory.Kind,Points:0}&&line.Day==v.F.Day&&line.Text==$"{r.Where} · {r.Brief} · {r.Owner}.",$"Hofchronik {r.Name}");  // ↳ Ziel, Kurzfassung, Eigentum und Zustand.
        }  // ↳ Ende von Bedingung due!=""
        Check(v.Notices.Count(n=>n.Path==RegionHistory.Path)==notes+fresh.Length,$"Streifzug {trip} · eine Meldung je neuem Ort");  // ↳ Kein Ort, keine Meldung.
        v=Reload(v);  // ↳ Speichern und Laden nach jedem Gang.
        Check(v.RegionFound().Count==known.Count+fresh.Length&&Lines(v)==v.RegionFound().Count,$"Streifzug {trip} · nach dem Laden");  // ↳ Buch und Chronik bleiben gleich.
        return (v,due);  // ↳ Hof und neuer Ort.
    }  // ↳ Ende von Trip

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        // Katalog: elf Orte, je vier im Talwald und am Talbach, drei am Talhang, Schwellen steigen je Ort, Texte passen in Chronik und Fenster.
        var finds=RegionHistory.Finds;  // ↳ Feste Daten.
        Check(finds.Length==11&&finds.Count(r=>r.Place==Outskirts.Forest)==4&&finds.Count(r=>r.Place==Outskirts.Brook)==4&&finds.Count(r=>r.Place==Outskirts.Hill)==3&&  // ↳ Umfang je Ort.
            finds.Select(r=>r.Key).Distinct().Count()==11&&  // ↳ Eindeutige Schlüssel.
            finds.All(r=>RegionHistory.Find(r.Key)==r&&r.Seasons.All(s=>s is >=0 and <=3)&&r.Brief.Length<=48&&r.Story.Length<=150&&r.Story.EndsWith('.')&&  // ↳ Zugriff und Längen.
                $"{r.Where} · {r.Brief} · {r.Owner}.".Length<=100&&r.Owner.StartsWith("Eigentum de",StringComparison.Ordinal))&&RegionHistory.Find("mond")==null,"Katalog");  // ↳ Chronikzeile höchstens 100 Zeichen.
        foreach(var place in new[]{Outskirts.Forest,Outskirts.Brook,Outskirts.Hill}){  // ↳ Je Ort steigende Schwellen.
            var row=finds.Where(r=>r.Place==place).Select(r=>r.Trips).ToArray();  // ↳ Schwellen in Katalogfolge.
            Check(row.Zip(row.Skip(1)).All(p=>p.First<p.Second),"Schwellen "+place);  // ↳ Streng steigend.
        }  // ↳ Ende von Schleife über Orte
        Check(RegionHistory.Hint(RegionHistory.Find("grenzstein")!)=="Talwald   ·   nur im Winter und Frühling"&&RegionHistory.Hint(RegionHistory.Find("flurkreuz")!)=="Talwald   ·   bei den ersten Streifzügen"&&  // ↳ Hinweise ohne Namen.
            RegionHistory.Hint(RegionHistory.Find("fischerhuette")!)=="Talbach   ·   nach vielen Streifzügen"&&RegionHistory.Hint(RegionHistory.Find("aussichtsbank")!)=="Talhang   ·   bei den ersten Streifzügen"&&  // ↳ Jahreszeit oder Erfahrung.
            RegionHistory.Hint(RegionHistory.Find("huegelgrab")!)=="Talhang   ·   nur im Winter und Frühling","Hinweise");  // ↳ Das Hügelgrab nur ohne hohes Gras.
        var tiers=HonourBook.ByTrack["region"];  // ↳ Wertung Heimatkunde.
        Check(tiers.Select(t=>(int)t.Need).SequenceEqual([1,4,8,11])&&tiers[^1].Need==finds.Length&&tiers.Sum(t=>t.Points)==11&&tiers[0].Track.Name==RegionHistory.Kind,"Wertung Heimatkunde");  // ↳ Höchste Stufe sind alle elf Orte.

        // Neuer Hof im Frühling: noch kein Buch, keine Zeile, keine Stufe.
        var v=Valley.Create(263);v.F.Money=400;  // ↳ Geld für Angel und Tageskarten.
        Check(v.F.Season==0&&v.RegionFound().Count==0&&Lines(v)==0&&Honours(v)==0&&Chronicle.Measure(v.S,"region")==0,"Neuer Hof");  // ↳ Leerer Anfang.
        Check(v.BuyRod().Ok,"Angel");  // ↳ Für den Talbach.

        // Sechs Frühlingstage mit je einem Gang in den Wald und an den Bach. Die Folge steht fest: Grenzstein im Frühling,
        // Furt erst im Sommer, Hohlweg erst im Herbst. Die Fischerhütte folgt am Bach, obwohl die Furt im Katalog davor steht.
        string[] spring=["flurkreuz","hochwassermarke","","","koehlerplatz","muehlenstelle","grenzstein","","","","","fischerhuette"];  // ↳ Erwartung je Streifzug.
        var got=new List<string>();int second=0;  // ↳ Tatsächliche Folge und Streifzug der zweiten Stufe.
        for(int day=0;day<6;day++){  // ↳ Sechs Tage.
            if(day>0)Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Nächster Morgen.
            foreach(var place in new[]{Outskirts.Forest,Outskirts.Brook}){  // ↳ Erst der Wald, dann der Bach.
                (v,string key)=Trip(v,place);got.Add(key);  // ↳ Ein Streifzug.
                if(key!=""&&v.RegionFound().Count==1)Check(Honours(v)==1&&v.Annals.Honours.Single(h=>h.Id=="region_1").Proof==1,"Spurensuche mit dem ersten Ort");  // ↳ Erste Stufe sofort.
                if(second==0&&Honours(v)==2)second=got.Count;  // ↳ Zweite Stufe mit dem vierten Ort.
            }  // ↳ Ende von Schleife über Orte
        }  // ↳ Ende der Frühlingstage
        Check(got.SequenceEqual(spring),"Folge im Frühling · "+string.Join(",",got.Select(k=>k==""?"–":k)));  // ↳ Feste Folge.
        Check(second==6&&v.RegionFound().Count==6&&Honours(v)==2,"Heimatforschung mit dem vierten Ort");  // ↳ Mühlenstelle als vierter Ort.
        int points=Points(v);  // ↳ Ansehen der Heimatkunde nach zwei Stufen.

        // Keine doppelte Belohnung: Laden, ein weiterer Tag und erneute Gänge entdecken nichts zweimal.
        var again=FarmFixtures.Reload(v);Check(again.Finish().Ok,"Nächster Morgen");  // ↳ Kopie am siebten Tag.
        (again,string none)=Trip(again,Outskirts.Brook);  // ↳ Furt erst im Sommer, sonst ist am Bach alles entdeckt.
        Check(none==""&&again.RegionFound().Count==6&&Honours(again)==2&&Points(again)==points&&Lines(again)==6,"Keine doppelte Belohnung");  // ↳ Buch, Chronik und Ansehen bleiben.

        // Sommer: die Furt am Talbach. Herbst: der Hohlweg im Talwald. Damit sind die acht Orte von Wald und Bach entdeckt.
        Season(v,1);(v,string furt)=Trip(v,Outskirts.Brook);  // ↳ Niedriges Wasser im Sommer.
        Season(v,2);(v,string hohlweg)=Trip(v,Outskirts.Forest);  // ↳ Farn liegt im Herbst.
        Check(furt=="furt"&&hohlweg=="hohlweg"&&v.RegionFound().Count==8&&Honours(v)==3&&Points(v)==points+4&&Chronicle.Measure(v.S,"region")==8,"Acht Orte von Wald und Bach");  // ↳ Ortskundig.
        Check(v.ChronicleLines("Flurkreuz").Any(l=>l.Kind==RegionHistory.Kind)&&v.ChronicleLines("Kirchengemeinde").Count>=1&&v.Annals.Honours.Single(h=>h.Id=="region_3").Proof==8,"Suche in der Hofchronik");  // ↳ Name und Eigentümer sind auffindbar.
        (v,string brookDone)=Trip(v,Outskirts.Brook);Check(brookDone==""&&v.RegionFound().Count==8,"Am Bach nichts Neues");  // ↳ Weitere Gänge bleiben Streifzüge.

        // Talhang (BP-093.04): im Herbst die Aussichtsbank und am nächsten Tag die Weinbergmauern, im Winter das Hügelgrab.
        (v,string bench)=Trip(v,Outskirts.Hill);Check(v.Finish().Ok,"Tagesabschluss am Hang");(v,string walls)=Trip(v,Outskirts.Hill);  // ↳ Zwei Tage am Hang.
        Check(v.Finish().Ok,"Tagesabschluss vor dem Winter");(v,string autumn)=Trip(v,Outskirts.Hill);  // ↳ Das Hügelgrab ist im Herbst nicht zu sehen.
        Season(v,3);(v,string barrow)=Trip(v,Outskirts.Hill);  // ↳ Ohne hohes Gras im Winter.
        Check(bench=="aussichtsbank"&&walls=="weinbergmauern"&&autumn==""&&barrow=="huegelgrab"&&v.RegionFound().Count==11&&Honours(v)==4&&Points(v)==points+8&&  // ↳ Vierte Stufe mit dem elften Ort.
            Chronicle.Measure(v.S,"region")==11&&v.Annals.Honours.Single(h=>h.Id=="region_4").Proof==11,"Alle elf Orte");  // ↳ Chronik des Tals.
        (v,string last)=Trip(v,Outskirts.Forest);Check(last==""&&v.RegionFound().Count==11,"Nach elf Orten nichts Neues");  // ↳ Weitere Gänge bleiben Streifzüge, der Hang ist heute schon besucht.

        // Ältere Spielstände: ohne Buch des Umlands keine Geschichte, nach dem Laden weiterhin leer.
        var old=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Hof0214.bloomtal")));  // ↳ Echter Spielstand aus 0.2.0.14.
        Check(old.RegionFound().Count==0&&FarmFixtures.Reload(old).RegionFound().Count==0&&Chronicle.Measure(old.S,"region")==0,"Älterer Spielstand");  // ↳ Feld entfällt.

        // Gegenproben: falsche Einträge im Buch der Geschichte werden beim Laden abgelehnt.
        int spoiled=0;  // ↳ Zählt abgelehnte Fälle.
        foreach(var (name,spoil) in new (string,Action<Valley>)[]{  // ↳ Je ein falscher Wert.
            ("unbekannter Ort",x=>x.S.Outskirts!.Lore!["mond"]=x.F.Day),("Entdeckung in der Zukunft",x=>x.S.Outskirts!.Lore!["flurkreuz"]=x.F.Day+1),  // ↳ Schlüssel und Tag.
            ("Entdeckung vor dem ersten Streifzug",x=>x.S.Outskirts!.Lore!["flurkreuz"]=x.S.Outskirts.Since-1),("leeres Buch",x=>x.S.Outskirts!.Lore!.Clear()),  // ↳ Grenzen des Tags, leeres Feld.
            ("mehr Orte als Streifzüge",x=>x.S.Outskirts!.Trips=x.S.Outskirts.Lore!.Count-1),("Ort ohne Besuch",x=>x.S.Outskirts!.Visited.Remove(Outskirts.Brook)),  // ↳ Zähler und Besuch.
            ("Auszeichnung ohne Orte",x=>{x.S.Outskirts!.Lore=null;})}){  // ↳ Die Hofchronik belegt mehr Orte als das Buch.
            var copy=FarmFixtures.Reload(v);spoil(copy);bool refused=false;  // ↳ Unabhängige Kopie, dann der Fehler.
            try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException){refused=true;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(refused,"Gegenprobe "+name);spoiled++;  // ↳ Die Prüfung erkennt den Fehler.
        }  // ↳ Ende der Gegenproben
        var early=FarmFixtures.Reload(v);early.S.Outskirts!.Trips=early.S.Outskirts.Lore!.Count;  // ↳ Gerade so viele Streifzüge wie Orte, die Fischerhütte verlangt aber zwölf.
        bool high=false;try{ValleyStore.Decode(ValleyStore.Encode(early));}catch(InvalidDataException){high=true;}Check(high,"Gegenprobe Schwelle nicht erreicht");spoiled++;  // ↳ Schwelle je Ort.

        Console.WriteLine($"OK GESCHICHTE DER REGION · {finds.Length} Orte im Talwald, am Talbach und am Talhang, Schwellen je Ort steigend · {got.Count} Streifzüge im Frühling mit {got.Count(k=>k!="")} Orten, "+  // ↳ Meldet das Ergebnis.
            $"Grenzstein nur ohne Laub, Furt im Sommer, Hohlweg im Herbst, Aussichtsbank und Weinbergmauern am Hang, Hügelgrab im Winter · je Ort Hofpost und Zeile in der Hofchronik mit Eigentum und Zustand · "+  // ↳ Folge der Orte.
            $"Spurensuche, Heimatforschung, Ortskundig und Chronik des Tals mit {tiers.Sum(t=>t.Points)} Ansehen · "+  // ↳ Belohnung.
            $"Laden nach jedem Gang ohne doppelte Belohnung · älterer Spielstand ohne Geschichte · {spoiled} falsche Speicherteile abgelehnt");  // ↳ Speicherstand und Grenzen.
    }  // ↳ Ende von Run
}  // ↳ Ende von RegionTests
