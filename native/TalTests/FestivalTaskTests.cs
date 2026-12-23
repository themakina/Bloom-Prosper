using Bloom;  // ↳ Nutzt Ergebnisse und den Katalog des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-088.06 · Mitmachen beim Jahreszeitenfest. Die Probe prüft die Tabelle ohne Hof, einen Probenhof ohne Dorfleben
// (Valley.Create) und neue Höfe mit Dorfplatz (Valley.NewFarm) am Frühlingsfest und am Erntedankfest: Hofpost am Vorabend,
// Sperren vor, nach und am Rand der Festzeit, fehlende Ware, der Gang zum Festplatz, Ware wie ein Geschenk aus dem Hoflager,
// Freundschaft ohne Geld, Festbuch und Hofchronik, das Kürbiswiegen mit Gewicht und Platz, ein Fest ohne Teilnahme,
// Speichern und Laden mitten im Gang und danach bytegenau sowie abgewiesene Manipulationen im Spielstand.
public static class FestivalTaskTests  // ↳ Bündelt die Proben zum Mitmachen beim Fest.
{  // ↳ Beginn von FestivalTaskTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Mitmachen beim Fest · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Der Befehl muss angenommen sein.
    static void No(Result r,string reason,string what)=>Check(!r.Ok&&r.Message.Contains(reason,StringComparison.Ordinal),$"{what} · {r.Ok} · {r.Message}");  // ↳ Abgelehnt mit dem erwarteten Grund.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static int rejected;  // ↳ Zählt die abgewiesenen Gegenproben für die Ergebniszeile.
    // Ein veränderter Spielstand muss beim Speichern mit dem Grund der Hofchronik scheitern.
    static void Rejected(Valley v,string what,Action<Valley> damage){  // ↳ Prüft eine Gegenprobe an einer geladenen Kopie.
        var w=ValleyStore.Decode(ValleyStore.Encode(v));damage(w);  // ↳ Der geprüfte Hof bleibt unverändert.
        try{ValleyStore.Encode(w);}  // ↳ Speichern prüft den ganzen Spielstand.
        catch(InvalidDataException e){Check(e.Message.Contains("Hofchronik"),what+" · aus anderem Grund abgewiesen · "+e.Message);rejected++;return;}  // ↳ Erwarteter Grund.
        throw new InvalidOperationException("Mitmachen beim Fest · Manipulation angenommen · "+what);  // ↳ Eine angenommene Manipulation ist ein Fehler.
    }  // ↳ Ende von Rejected
    static void Night(Valley v){Yes(v.Finish());v.Observe();}  // ↳ Gewöhnlicher Tageswechsel mit Hofpost am Morgen.
    static void Until(Valley v,int day){while(v.F.Day<day)Night(v);}  // ↳ Spielt bis zum Morgen des Tages.
    // Stellt die Uhr auf die Spielminute vor, ohne die Stunden dazwischen zu simulieren, wie die Probe der Imkerei. Die
    // Haushalte bleiben dabei stehen, das Mitmachen hängt nur an Uhrzeit, Hoflager und dem Weg der Hofperson.
    static void Clock(Valley v,int minute){if(v.F.Minutes<minute)v.F.Minutes=minute;}  // ↳ Zeitsprünge in Spielminuten, nur vorwärts.
    // Lässt die Hofperson arbeiten, bis ihr Auftrag fertig ist, höchstens drei Spielstunden.
    static void Work(Valley v){for(int i=0;i<180&&v.Player.Jobs.Count>0;i++)v.Advance(1/Valley.ClockRate);Check(v.Player.Jobs.Count==0,"Gang zum Fest endet nicht");}  // ↳ Minutenweise wie im Spiel.
    // Neuer Hof mit Dorfplatz, ohne Dorfrat, damit kein Termin die Probe stört.
    static Valley Fresh(uint seed){var v=Valley.NewFarm(seed,"Probe",false);v.BeginObserving();Yes(v.LeadEvents(true));return v;}  // ↳ Hofpost wie im Spiel.
    static int Length(Valley v)=>Math.Max(1,v.F.Options.Length);  // ↳ Tage je Jahreszeit.
    static int Pieces(Valley v,string k)=>v.S.Lots.Where(l=>l.K==k).Sum(l=>l.N);  // ↳ Stück einer Ware in allen Chargen.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        rejected=0;  // ↳ Beginnt die Zählung neu.
        // Tabelle: je Jahreszeitenfest genau eine Aufgabe, Waren und Texte passen.
        Check(FestTasks.All.Count==4&&Valley.EventCatalog.Where(s=>s.Fixed).All(s=>FestTasks.Of(s.Key) is {} t&&t.Feast==s.Key),"je Fest eine Aufgabe");  // ↳ Vier Aufgaben für vier Feste.
        Check(FestTasks.ForSeason(0).Need=="3 Stück Kräuter und Blüten"&&FestTasks.ForSeason(2).Need=="1 × Kürbis"&&FestTasks.ForSeason(2).Weighs&&  // ↳ Bedarf in Worten.
            FestTasks.ForSeason(3).Need.StartsWith("3 Stück Rote Bete, ",StringComparison.Ordinal)&&FestTasks.ForSeason(3).Need.Contains(" oder ",StringComparison.Ordinal),"Bedarf · "+FestTasks.ForSeason(3).Need);  // ↳ Mehrere Waren mit „oder“.

        // Probenhof ohne Dorfleben: kein Fest, kein Mitmachen.
        var old=Valley.Create(263);  // ↳ Ältere Ortsanlage.
        Check(old.PreviewFest().Problem=="Jahreszeitenfeste gibt es auf Höfen mit dem neuen Dorfplatz.","ohne Dorfplatz · "+old.PreviewFest().Problem);  // ↳ Satz des Kerns.
        No(old.JoinFest(),"neuen Dorfplatz","Mitmachen ohne Dorfplatz");  // ↳ Abgelehnt.

        // Frühlingsfest am ersten Schautag: Vorabend, Sperren und Mitmachen mit Kräutern zweier Güten.
        var v=Fresh(11);int length=Length(v);  // ↳ Neuer Hof mit Dorfplatz.
        Until(v,length-1);  // ↳ Vorabend des ersten Schautags.
        var eve=v.Notices.FirstOrDefault(n=>n.Day==v.F.Day&&n.Text.StartsWith("Dorfschau · Morgen",StringComparison.Ordinal));  // ↳ Ankündigung der Dorfschau.
        Check(eve!=null&&eve.Text.EndsWith(" Zum Mitmachen: Kranz für den Maibaum.",StringComparison.Ordinal),"Hofpost am Vorabend · "+eve?.Text);  // ↳ Die Festaufgabe steht hinter dem Satz zum Fest.
        Check(v.FestToday==null&&v.FestNext is var (next,soon)&&next.Start==length&&soon.Key=="kranz","nächstes Fest");  // ↳ Ausblick auf morgen.
        Check(v.PreviewFest().Problem=="Heute ist kein Fest. Das nächste ist Frühlingsfest morgen.","Vorabend · "+v.PreviewFest().Problem);  // ↳ Nennt das nächste Fest.
        Night(v);  // ↳ Morgen des Frühlingsfests.
        Check(v.FestToday is var (fest,task)&&fest.Key=="fruehlingsfest"&&task.Key=="kranz"&&v.F.Minutes<fest.Spec.Open,"Fest heute");  // ↳ Aufgabe des Fests.
        Check(v.PreviewFest().Problem=="Das Fest beginnt um 14 Uhr.","vor Beginn · "+v.PreviewFest().Problem);  // ↳ Erst in der Festzeit.
        Clock(v,840);  // ↳ Beginn des Fests.
        Check(v.PreviewFest().Problem=="Im Hoflager fehlt Ware für Kranz für den Maibaum: 3 Stück Kräuter und Blüten.","ohne Ware · "+v.PreviewFest().Problem);  // ↳ Nennt Aufgabe und Bedarf.
        FarmFixtures.Stock(v,"chive",2,2);FarmFixtures.Stock(v,"parsley",1,1);FarmFixtures.Stock(v,"parsley",1,0);  // ↳ Zwei Premium, eins in A, eins in B.
        var quote=v.PreviewFest();  // ↳ Vorschau mit Ware.
        Check(quote.Ok&&quote.Grade==1&&quote.Gain==25&&Valley.FestWares(quote.Pick)=="2 × Schnittlauch in Güte Premium und 1 × Petersilie in Güte A","Wahl · "+Valley.FestWares(quote.Pick)+" · "+quote.Problem);  // ↳ Beste Güte zuerst, schwächste zählt.
        decimal cash=v.F.Money;int chive=Pieces(v,"chive"),parsley=Pieces(v,"parsley");  // ↳ Kasse und Ware vorher.
        int[] before=[..Enumerable.Range(2,4).Select(v.FriendPoints)];  // ↳ Freundschaft der vier Haushalte vorher.
        Yes(v.JoinFest());  // ↳ Die Hofperson geht los.
        Check(v.Player.Jobs.Count==1&&v.Player.Jobs[0].Tool==FestTasks.Tool&&v.PreviewFest().Problem=="Die Hofperson ist schon auf dem Weg zum Fest.","Gang vorgemerkt");  // ↳ Genau ein Auftrag.
        Check(Pieces(v,"chive")==chive&&v.FestJoined.Count==0,"Ware bleibt bis zur Ankunft");  // ↳ Noch nichts gebucht.
        v=Reload(v);v.BeginObserving();  // ↳ Speichern und Laden mitten im Gang.
        Check(v.Player.Jobs.Count==1,"Gang nach dem Laden");  // ↳ Der Auftrag bleibt gültig.
        Work(v);  // ↳ Weg und Arbeit am Festplatz.
        var join=v.FestJoinOn(v.F.Day);  // ↳ Eintrag im Festbuch.
        Check(join is {Task:"kranz",Grade:1,Grams:0}&&join.Wares.Count==2&&join.Wares["chive"]==2&&join.Wares["parsley"]==1,"Festbuch");  // ↳ Genau die gezeigte Ware.
        Check(Pieces(v,"chive")==chive-2&&Pieces(v,"parsley")==parsley-1&&v.F.Money==cash,"Ware wie ein Geschenk, kein Geld");  // ↳ Drei Stück weniger, Kasse gleich.
        int[] after=[..Enumerable.Range(2,4).Select(v.FriendPoints)];  // ↳ Freundschaft nachher.
        Check(after[2]-before[2]==25&&after[0]-before[0]==10&&after[1]-before[1]==10&&after[3]-before[3]==10,$"Freundschaft · {string.Join(" ",before)} → {string.Join(" ",after)}");  // ↳ Café ruft aus, die anderen die Hälfte.
        var line=v.ChronicleLines("Maibaum").FirstOrDefault(l=>l.Kind=="Fest");  // ↳ Zeile der Hofchronik.
        Check(line is {Title:"Kranz für den Maibaum am Frühlingsfest",Points:0}&&line.Text=="2 × Schnittlauch und 1 × Petersilie · schwächste Güte A · Dein Kranz hängt jetzt am Maibaum.","Hofchronik · "+line?.Text);  // ↳ Ware, Güte und Dank.
        No(v.JoinFest(),"Beim Frühlingsfest hast du heute schon mitgemacht.","zweites Mitmachen");  // ↳ Je Fest einmal.
        v=Reload(v);v.BeginObserving();  // ↳ Nach dem Laden.
        No(v.JoinFest(),"schon mitgemacht","zweites Mitmachen nach dem Laden");  // ↳ Zählt nicht doppelt.
        Check(v.FestJoined.Count==1&&v.ChronicleLines().Count(l=>l.Kind=="Fest")==1,"ein Eintrag nach dem Laden");  // ↳ Genau eine Teilnahme.

        // Manipulationen im Festbuch weist das Speichern ab.
        Rejected(v,"Tag ohne Fest",w=>w.S.Chronicle!.Joined![0]=w.S.Chronicle.Joined[0] with{Day=w.F.Day-1});  // ↳ Kein Schautag.
        Rejected(v,"doppelter Tag",w=>w.S.Chronicle!.Joined!.Add(w.S.Chronicle.Joined[0]));  // ↳ Dasselbe Fest zweimal.
        Rejected(v,"falsche Aufgabe",w=>w.S.Chronicle!.Joined![0]=w.S.Chronicle.Joined[0] with{Task="kuerbis"});  // ↳ Aufgabe einer anderen Jahreszeit.
        Rejected(v,"fremde Ware",w=>w.S.Chronicle!.Joined![0]=w.S.Chronicle.Joined[0] with{Wares=new(){["carrot"]=3}});  // ↳ Keine Kräuter.
        Rejected(v,"zu wenig Ware",w=>w.S.Chronicle!.Joined![0]=w.S.Chronicle.Joined[0] with{Wares=new(){["chive"]=2}});  // ↳ Nur zwei Stück.
        Rejected(v,"Gewicht ohne Waage",w=>w.S.Chronicle!.Joined![0]=w.S.Chronicle.Joined[0] with{Grams=5000});  // ↳ Gewicht gibt es nur beim Kürbiswiegen.
        Rejected(v,"leeres Festbuch",w=>w.S.Chronicle!.Joined!.Clear());  // ↳ Ohne Teilnahme fehlt das Feld.

        // Festzeit: am Rand, mit dem Weg und nach dem Ende.
        var late=Fresh(12);Until(late,Length(late));FarmFixtures.Stock(late,"chive",3,1);  // ↳ Zweiter Hof am Frühlingsfest.
        var order=late.PreviewFest().Order;  // ↳ Auftrag am Festplatz.
        double work=Valley.Length(order)*Valley.ClockRate/.8+.2,walk=late.FishingWalk(order);  // ↳ Arbeit mit Reserve und Weg in Spielminuten.
        Check(walk>1,"Weg zum Festplatz · "+walk);  // ↳ Der Festplatz liegt nicht am Hof.
        Clock(late,(int)Math.Ceiling(1200-work-walk/2));  // ↳ Die Arbeit passt, mit dem Weg nicht mehr.
        Check(late.PreviewFest().Ok,"am Rand ohne Weg · "+late.PreviewFest().Problem);  // ↳ Die Vorschau rechnet ohne Weg.
        No(late.JoinFest(),"Mit dem Weg zum Festplatz reicht die Zeit bis 20 Uhr nicht mehr.","Weg über das Ende");  // ↳ Der Befehl rechnet den Weg.
        Clock(late,(int)Math.Floor(1200-work)+1);  // ↳ Auch ohne Weg zu spät.
        Check(late.PreviewFest().Problem=="Bis zum Ende des Fests um 20 Uhr reicht die Zeit nicht mehr.","Arbeit über das Ende · "+late.PreviewFest().Problem);  // ↳ Die Aufgabe passt in die Festzeit.
        Clock(late,1200);  // ↳ Ende des Fests.
        Check(late.PreviewFest().Problem=="Das Fest ist für heute vorbei.","nach dem Ende · "+late.PreviewFest().Problem);  // ↳ Danach nicht mehr.
        Night(late);  // ↳ Ohne Teilnahme in den nächsten Tag.
        Check(late.S.Chronicle?.Joined==null&&late.FestJoined.Count==0&&!late.ChronicleLines().Any(l=>l.Kind=="Fest"),"Fest ohne Teilnahme bleibt folgenlos");  // ↳ Nichts im Spielstand.

        // Erntedankfest: Kürbiswiegen mit dem besten Kürbis, Gewicht und Platz.
        Until(v,3*length);Check(v.FestToday is var (harvest,scale)&&harvest.Key=="erntedankfest"&&scale.Weighs,"Erntedankfest");  // ↳ Schautag im Herbst.
        Clock(v,840);FarmFixtures.Stock(v,"pumpkin",1,0);FarmFixtures.Stock(v,"pumpkin",1,2);  // ↳ Einer in B, einer in Premium.
        Check(v.PreviewFest() is {Ok:true,Grade:2,Gain:30}&&Valley.FestWares(v.PreviewFest().Pick)=="1 × Kürbis in Güte Premium","Waage wählt den besten Kürbis");  // ↳ Beste Güte zuerst.
        Yes(v.JoinFest());Work(v);  // ↳ Gang und Wiegen.
        var weighed=v.FestJoinOn(v.F.Day);  // ↳ Eintrag mit Gewicht.
        Check(weighed is {Task:"kuerbis",Grade:2,Grams:>=10000 and <=12000}&&weighed.Wares["pumpkin"]==1,"Gewicht · "+weighed?.Grams);  // ↳ Premium wiegt 10 bis 12 kg.
        var rivals=v.FestRivals(v.F.Day);int place=v.FestPlace(weighed!);  // ↳ Die drei Kürbisse des Dorfs.
        Check(rivals.Count==3&&rivals.All(g=>g is >=6000 and <=11500)&&place==1+rivals.Count(g=>g>weighed!.Grams),"Platz · "+place);  // ↳ Platz aus den Gewichten.
        var pumpkin=v.ChronicleLines("Kürbiswiegen").FirstOrDefault(l=>l.Kind=="Fest");  // ↳ Zeile der Hofchronik.
        Check(pumpkin!=null&&pumpkin.Text.Contains($"{Valley.Kilograms(weighed!.Grams)} · Platz {place} von 4",StringComparison.Ordinal),"Kürbis in der Hofchronik · "+pumpkin?.Text);  // ↳ Gewicht und Platz.
        v=Reload(v);  // ↳ Zwei Einträge bytegenau.
        Check(v.FestJoined.Count==2&&v.ChronicleLines().Count(l=>l.Kind=="Fest")==2,"zwei Feste im Festbuch");  // ↳ Frühling und Herbst.
        Rejected(v,"zu schwerer Kürbis",w=>w.S.Chronicle!.Joined![1]=w.S.Chronicle.Joined[1] with{Grams=FestTasks.Heaviest+1});  // ↳ Über den Grenzen der Waage.

        Console.WriteLine($"OK MITMACHEN BEIM FEST · 4 Aufgaben · Hofpost am Vorabend · Sperren vor, am Rand und nach der Festzeit · Kranz mit {quote.Gain} und {FestTasks.ForSeason(0).Share} Punkten ohne Geld · Kürbis {Valley.Kilograms(weighed!.Grams)} auf Platz {place} von 4 · {rejected} Manipulationen abgewiesen");  // ↳ Ergebniszeile für das Protokoll.
    }  // ↳ Ende von Run
}  // ↳ Ende von FestivalTaskTests
