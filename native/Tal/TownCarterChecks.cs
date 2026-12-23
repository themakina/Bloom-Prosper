using Godot;  // ↳ Nutzt Ausgaben von Godot.
using Bloom;  // ↳ Nutzt Euro, Ergebnisse und das Speicherformat des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um den Fuhrmann.
{  // ↳ Beginn von Main
    // Fuhrmann (BP-012.07). Geprüft wird zuerst die Breite aller neuen Texte für jeden Ort aus dreißig Gegenden, für Fuhrmann
    // und Fuhrfrau mit dem breitesten Vornamen und mit den größten Beträgen: Sperrgründe und Anleitung unter der Summe, Summe mit
    // Fuhrlohn, die Zeile der Auswahl auf der Karte, Zeiger, Schaltflächen, Einblendungen und die Karte der Hofpost mit jedem Satz
    // aus Fuhrmann.psv. Dann wählt auf einem neuen Hof mit Dorfleben die Dorfansicht der Kleinstadt über „Fuhrmann“ und „alle“
    // einen vollen Wagen, „Zu Fuß“ zeigt dieselbe Auswahl mit dem Sperrgrund des Gangs, „Fuhre schicken“ bezahlt genau den
    // gezeigten Fuhrlohn, die Ansicht bleibt offen und sperrt den Gang dorthin, der Zeiger über der Stadt nennt die Rückkehr.
    // Die Zeit läuft wie im Spiel bis zur Rückkehr: Erlös wie gezeigt, die Karte der Hofpost mit Satz erscheint von selbst und
    // führt wie der Verweis in der Hofpost zur Stadt. Die Regeln für Bedienelemente gelten in jeder Ansicht. Hof 263.
    IEnumerable<int> TownCarterChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Fuhrmann";  // ↳ Benennt Fehlermeldungen dieser Probe.
        var wide=new List<string>();var seen=new HashSet<(string,int,float,bool)>();int texts=0;  // ↳ Zu breite Texte und schon gemessene Texte, gleiche Sätze vieler Orte nur einmal.
        void Fits(string text,int size,float width,string where,bool serif=false){if(!seen.Add((text,size,width,serif)))return;texts++;if(Ui.SkyWidth(text,size,serif)>width)wide.Add($"{where} · {text} · {Ui.SkyWidth(text,size,serif):0} von {width:0} px");}  // ↳ Misst einen Text.
        void Lines(string text,int size,float width,int most,string where){if(!seen.Add((text,-size,width,true)))return;texts++;if(Ui.Rows(text,width,size).Count>most)wide.Add($"{where} · mehr als {most} Zeilen · {text}");}  // ↳ Absätze mit fester Zeilenzahl.
        static string Name(string k)=>Valley.Content.Goods[k].Name;  // ↳ Name der Ware wie im Kern.
        static string Quoted(string s)=>s.Replace('„','‚').Replace('“','‘');  // ↳ Innere Anführungszeichen wie in der Hofpost.

        // 1 · Texte jedes Orts aus dreißig Gegenden, mit Fuhrmann und Fuhrfrau.
        var all=Enumerable.Range(1,30).SelectMany(s=>Townships.All((uint)s).Values).ToArray();  // ↳ Jeder Ort bis zur Reichweite.
        string widest=all.SelectMany(t=>t.People).Select(p=>p.Name.Split(' ')[0]).Distinct().MaxBy(n=>Ui.SkyWidth(n,21,true))!;  // ↳ Breitester Vorname, auch für den Fuhrmann.
        string late=Valley.Clock(Outskirts.Dusk),fee=Euro.Show(Valley.CarterFee(Outskirts.Dusk,Valley.CarterLimit)),total=Euro.Show(9999.99m),signed=Euro.Show(9999.99m,true);  // ↳ Späteste Rückkehr, größter Fuhrlohn und große Summen.
        int far=0;foreach(var t in Townships.All(263).Values)if(V.Gate(t.At) is {} g)far=Math.Max(far,Townships.Minutes(t,g));  // ↳ Längste Fahrt dieses Hofs.
        float go=Hud.LandW-Hud.TownSwitch-8-42,flip=Hud.TownSwitch-42;  // ↳ Platz für die Beschriftung der Schaltflächen unten, ohne Innenrand.
        Fits($"Losgehen   ·   {far} Min.",17,go,"Gang");Fits($"Fuhre schicken   ·   {fee}",17,go,"Fuhre");Fits("Zu Fuß",16,flip,"Wechsel zum Gang");  // ↳ Schaltflächen unten.
        Lines("Die Ware selbst mit Korb oder Schubkarre hinbringen, ohne Fuhrlohn.",15,490,4,"Rat zum Gang");Lines("Wechselt zwischen nichts und so viel, wie frei ist, der Ort heute nimmt und auf den Wagen passt.",15,490,4,"Rat zur Menge");  // ↳ Erklärungen am Zeiger.
        Lines($"Ware dem Wagen mitgeben statt selbst zu gehen: bis zu {Valley.CarterLimit} Stück, Fuhrlohn vorab, zurück vor 21 Uhr, sonntags nicht.",15,490,4,"Rat zur Fuhre");  // ↳ Was die Fuhre anders macht.
        foreach(var text in new[]{$"Für den Fuhrlohn fehlen {fee}.",$"Mehr als {Valley.CarterLimit} Stück passen nicht auf den Wagen.",$"Höchstens {Townships.Wares} Waren je Fuhre.",  // ↳ Sperrgründe ohne Ort.
            $"Wähle bis zu {Townships.Wares} Waren mit zusammen {Valley.CarterLimit} Stück. Der Fuhrlohn wird bei der Abfahrt bezahlt.",$"Abfahrt jetzt, zurück gegen {late} Uhr   ·   das Geld kommt mit dem Wagen"})  // ↳ Anleitung und Rückkehr.
            Fits(text,14,Hud.LandW,"Unter der Summe");  // ↳ Zeile über den Schaltflächen.
        int towns=0;  // ↳ Geprüfte Orte.
        foreach(var job in new[]{"Fuhrmann","Fuhrfrau"}){  // ↳ Beide Fassungen.
            string the=job=="Fuhrfrau"?"die Fuhrfrau":"der Fuhrmann",subject=char.ToUpperInvariant(the[0])+the[1..],who=$"{job} {widest}";  // ↳ Wie CarterThe und CarterSubject.
            Fits(job,16,flip,"Wechsel zur Fuhre");Fits($"{who} fährt für dich",16,Hud.LandW,"Summe ohne Auswahl",true);Fits($"{who} ist zurück",21,325,"Titel der Karte",true);  // ↳ Beschriftung, Kopf und Karte.
            foreach(var text in new[]{$"Sonntags fährt {the} nicht.",$"{subject} ist heute schon gefahren. Morgen wieder.",$"{subject} wäre erst um 23:59 Uhr zurück, nach der Dämmerung um 21 Uhr.",  // ↳ Sperrgründe der Fuhre.
                $"{subject} wäre erst nach Mitternacht zurück, nach der Dämmerung um 21 Uhr."})Fits(text,14,Hud.LandW,"Unter der Summe");  // ↳ Rückkehr nach Mitternacht ohne Uhrzeit.
            foreach(var t in all){  // ↳ Jeder Ort.
                if(job=="Fuhrmann")towns++;  // ↳ Jeder Ort einmal gezählt.
                var goods=Valley.Content.Goods.Keys.Where(k=>Townships.Group(k) is {} g&&t.Groups.Contains(g)).OrderByDescending(k=>Ui.SkyWidth(Name(k),15)).ToArray();  // ↳ Waren, die der Ort kauft, die breitesten zuerst.
                string person=t.People.Select(p=>p.Name.Split(' ')[0]).MaxBy(n=>Ui.SkyWidth(n,15))!,ware=Name(goods[0]);  // ↳ Breitester Vorname und Warenname des Orts.
                foreach(var text in new[]{$"{subject} ist schon mit Ware nach {t.Name} unterwegs.",$"Du bist schon mit Ware auf dem Weg nach {t.Name}.",  // ↳ Sperrgründe mit Ort.
                    $"{subject} bringt heute schon Ware nach {t.Name}. Morgen wieder.",$"{subject} war heute schon in {t.Name}. Morgen wieder."})Fits(text,14,Hud.LandW,"Unter der Summe");  // ↳ Auch für den gesperrten Gang.
                Fits($"{subject} bringt heute Ware nach {t.Name}, zurück gegen {late} Uhr.",15,Hud.LandW,"Auswahl auf der Karte");Fits($"{subject} war heute schon in {t.Name}. Morgen wieder.",15,Hud.LandW,"Auswahl auf der Karte");  // ↳ Zeile über dem Weg.
                Fits($"{Valley.CarterLimit} Stück   ·   {total} in {t.Name}   ·   Fuhrlohn {fee}",16,Hud.LandW,"Summe mit Fuhrlohn",true);  // ↳ Größte Summe.
                Lines($"{t.Name}   ·   {t.Title}   ·   Markttag {t.MarketName}   ·   {job} bis {late} Uhr",15,490,4,"Zeiger über dem Ort");  // ↳ Rückkehr am Zeiger.
                Lines($"{who} bringt {Valley.CarterLimit} Stück nach {t.Name} und verkauft sie dort. Der Fuhrlohn geht jetzt ab, das Geld kommt mit dem Wagen zurück.",15,490,4,"Rat zum Abschicken");  // ↳ Erklärung von „Fuhre schicken“.
                string load=string.Join(", ",goods.Take(Townships.Wares).Select(k=>$"16 × {Name(k)}"));  // ↳ Drei breite Waren auf dem Wagen.
                Lines($"{who} fährt nach {t.Name}   ·   {Valley.CarterLimit} Stück für {total}   ·   zurück gegen {late} Uhr",15,827,2,"Einblendung beim Abschicken");  // ↳ Meldung in zwei Zeilen.
                Lines($"Verkauft · {who} ist aus {t.Name} zurück   ·   {load}   ·   {signed}   ·   Wunsch von {person} erfüllt",15,827,2,"Einblendung bei der Rückkehr");  // ↳ Mit Dank für den Wunsch.
                foreach(var why in new[]{"Die Ware ist unterwegs verdorben, nichts verkauft.","Der Erlös lässt sich heute nicht mehr buchen. Die Ware liegt wieder frei im Haus."})Lines($"{t.Name}: {why}",15,368,4,"Karte ohne Verkauf");  // ↳ Warnung der Hofpost.
                if(job=="Fuhrfrau")continue;  // ↳ Die Sätze hängen nicht davon ab, wer fährt.
                foreach(var (occasion,list) in CarterCatalog.Sayings)foreach(var saying in list){  // ↳ Jeder Satz mit Ort, breitester Ware und breitestem Vornamen.
                    string said=saying.Replace("{ort}",t.Name,StringComparison.Ordinal).Replace("{ware}",ware,StringComparison.Ordinal).Replace("{person}",person,StringComparison.Ordinal);  // ↳ Wie CarterSaying.
                    Lines($"{Valley.CarterLimit} Stück in {t.Name} verkauft für {signed}. „{Quoted(said)}“",15,368,4,"Karte der Rückkehr · "+occasion);  // ↳ Text der Karte in vier Zeilen.
                }  // ↳ Ende der Sätze
            }  // ↳ Ende der Orte
        }  // ↳ Ende der Fassungen
        Must(wide.Count==0,"Text passt nicht\n"+string.Join("\n",wide.Take(20)));  // ↳ Höchstens zwanzig Befunde auf einmal.
        yield return 0;  // ↳ Ein Bild nach den Messungen.

        // 2 · Ein neuer Hof mit Dorfleben am vierten Tag, die Kleinstadt erkundet, Ware für einen vollen Wagen im Haus.
        var city=Townships.All(263)[Townships.CityAt(263)!.Value];var spot=city.At;  // ↳ Die Kleinstadt wie in der Kernprobe.
        var farm=Valley.NewFarm(263);for(int i=0;i<3;i++)Must(farm.Finish().Ok,"Nacht vor der Fuhre · "+farm.Message);  // ↳ Vierter Tag, ein Werktag.
        LoadWorld(farm);Open("");yield return 0;int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        void Stock(string k,int n){V.F.House[k][1]+=n;for(int i=0;i<n;i++)V.S.Lots.Add(new(V.F.Next++,k,1,1,V.F.Day,V.F.Day+Valley.ShelfLife(k)-1));}  // ↳ Je Stück eine Charge in guter Güte.
        ChartPath(spot,true);Stock("egg",16);Stock("carrot",16);Stock("apple",17);V.F.Money+=200;  // ↳ Weg und Stadt erkundet, Ware und Geld für den Fuhrlohn wie in der Kernprobe.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Gültiger Spielstand.
        string first=V.Carter.Name.Split(' ')[0],driver=$"{V.Carter.Job} {first}";  // ↳ Wer fährt.
        Must(V.TownKnown(city)&&!V.CarterToday&&Valley.Weekday(V.F.Day)!=Valley.CarterSunday&&V.CarterNews==null,"Stadt erkundet an einem Werktag ohne Fahrt");  // ↳ Ausgangslage.

        // 3 · Dorfansicht der Stadt: der Gang wie bisher, rechts daneben der Wechsel zur Fuhre.
        Ui.OpenTown(spot);yield return 0;yield return 0;  // ↳ Dorfansicht mit leerer Auswahl.
        Must(Ui.landTown&&!Ui.townCart&&Ui.HasAction("Dorf Fuhrmann")&&Ui.Locked("Ins Dorf losgehen")&&Ui.TipFor("Dorf Fuhrmann").StartsWith("Ware dem Wagen mitgeben",StringComparison.Ordinal),"Dorfansicht mit Wechsel zur Fuhre");  // ↳ Schaltfläche mit Erklärung.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Ansicht zu Fuß.
        Hit("Dorf Fuhrmann");yield return 0;yield return 0;  // ↳ Wechselt zur Fuhre.
        Must(Ui.townCart&&Ui.Locked("Fuhrmann schicken")&&Ui.TipFor("Fuhrmann schicken")=="Wähle mindestens eine Ware."&&Ui.HasAction("Dorf zu Fuß"),"Fuhre ohne Auswahl · "+Ui.TipFor("Fuhrmann schicken"));  // ↳ Gesperrt mit Grund aus dem Kern.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die leere Fuhre.

        // 4 · „alle“ je Ware: 16 Eier, 16 Möhren und von 17 Äpfeln nur 16, denn mehr als 48 Stück passen nicht auf den Wagen.
        IEnumerable<int> Take(string k){  // ↳ Blättert zur Ware und wählt so viele wie möglich.
            int at=V.TownWares(city).ToList().FindIndex(w=>w.K==k&&w.Q==1);Must(at>=0,$"{Name(k)} in der Dorfansicht");  // ↳ Stelle in der Liste.
            while(Ui.townPage<at/Hud.TownRows){Hit("Dorf Waren weiter");yield return 0;yield return 0;}  // ↳ Vor.
            while(Ui.townPage>at/Hud.TownRows){Hit("Dorf Waren zurück");yield return 0;yield return 0;}  // ↳ Zurück.
            Hit($"Dorf alle {k} 1");yield return 0;yield return 0;  // ↳ So viele wie möglich.
        }  // ↳ Ende von Take
        foreach(var k in new[]{"egg","carrot","apple"})foreach(int frame in Take(k))yield return frame;  // ↳ Drei Waren.
        var quote=V.PreviewCarter(spot,[..Ui.townPick]);decimal money=V.F.Money;  // ↳ Angebot und Kasse vor der Abfahrt.
        Must(quote.Ok&&quote.Units==Valley.CarterLimit&&Ui.Picked("egg",1)==16&&Ui.Picked("carrot",1)==16&&Ui.Picked("apple",1)==16,$"Voller Wagen über „alle“ · {quote.Units} Stück · {quote.Problem}");  // ↳ Genau ein voller Wagen.
        Must(Ui.Locked("Dorf mehr apple 1")&&Ui.TipFor("Dorf mehr apple 1")==$"Mehr als {Valley.CarterLimit} Stück passen nicht auf den Wagen."&&  // ↳ Grenze des Wagens am Plus.
            Ui.TipFor("Fuhrmann schicken")==$"{driver} bringt {Valley.CarterLimit} Stück nach {city.Name} und verkauft sie dort. Der Fuhrlohn geht jetzt ab, das Geld kommt mit dem Wagen zurück.",  // ↳ Rat mit Menge und Ort.
            $"Grenze und Rat · {Ui.TipFor("Dorf mehr apple 1")} · {Ui.TipFor("Fuhrmann schicken")}");  // ↳ Text im Fehlerfall.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die volle Fuhre.
        Hit("Dorf zu Fuß");yield return 0;yield return 0;  // ↳ Dieselbe Auswahl zu Fuß.
        string walking=V.PreviewTown(spot,[..Ui.townPick]).Problem;  // ↳ Sperrgrund des Gangs aus dem Kern.
        Must(!Ui.townCart&&Ui.townPick.Sum(p=>p.N)==Valley.CarterLimit&&walking!=""&&Ui.Locked("Ins Dorf losgehen")&&Ui.TipFor("Ins Dorf losgehen")==walking,"Zu Fuß mit derselben Auswahl · "+walking);  // ↳ Zu viel zum Tragen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Hit("Dorf Fuhrmann");yield return 0;yield return 0;  // ↳ Prüft und wechselt zurück.

        // 5 · „Fuhre schicken“: Fuhrlohn wie gezeigt, Ware gebunden, die Ansicht bleibt offen und sperrt den Gang in die Stadt.
        Hit("Fuhrmann schicken");yield return 0;yield return 0;  // ↳ Der Wagen fährt los.
        Must(V.CarterRun is {} run&&run.Back==quote.Back&&run.At==spot.Id&&V.F.Money==money-quote.Fee&&V.FreeForSale("egg",1)==0&&V.FreeForSale("apple",1)==1&&  // ↳ Fuhrlohn genau einmal, Ware gebunden.
            Ui.townPick.Count==0&&!Ui.townCart&&Panel=="karte"&&Ui.landTown&&Note==$"{driver} fährt nach {city.Name}   ·   {Valley.CarterLimit} Stück für {Euro.Show(quote.Total)}   ·   zurück gegen {Valley.Clock(quote.Back)} Uhr",  // ↳ Ansicht offen, Meldung wie im Kern.
            $"Fuhre unterwegs · {Note} · {V.F.Money} statt {money-quote.Fee}");  // ↳ Text im Fehlerfall.
        Must(Ui.Locked("Ins Dorf losgehen")&&Ui.TipFor("Ins Dorf losgehen")==$"{V.CarterSubject} bringt heute schon Ware nach {city.Name}. Morgen wieder."&&  // ↳ Eine Lieferung je Ort und Tag.
            Ui.TownHover(V.TractInfo(spot)) is {} hover&&hover.EndsWith($"{V.Carter.Job} bis {Valley.Clock(quote.Back)} Uhr",StringComparison.Ordinal),$"Gang gesperrt, Rückkehr am Zeiger · {Ui.TipFor("Ins Dorf losgehen")}");  // ↳ Zeiger über der Stadt.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Ansicht mit dem Wagen unterwegs.
        Hit("Dorf Fuhrmann");yield return 0;yield return 0;  // ↳ Noch einmal zur Fuhre.
        Must(Ui.townCart&&Ui.Locked("Fuhrmann schicken")&&Ui.TipFor("Fuhrmann schicken")==$"{V.CarterSubject} ist schon mit Ware nach {city.Name} unterwegs.","Kein zweiter Wagen · "+Ui.TipFor("Fuhrmann schicken"));  // ↳ Ein Wagen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Hit("Dorf zu Fuß");yield return 0;yield return 0;  // ↳ Prüft und wechselt zurück.
        Ui.OpenLandMap(spot);yield return 0;yield return 0;Must(Ui.HasAction("Ins Dorf")&&!Ui.landTown,"Auswahl der Stadt mit dem Wagen unterwegs");  // ↳ Zeile über dem Weg nennt die Rückkehr.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Open("");yield return 0;  // ↳ Prüft die Auswahl auf der Karte.

        // 6 · Die Zeit läuft wie im Spiel: Erlös wie gezeigt, die Karte der Hofpost kommt von selbst und führt zur Stadt.
        while(V.CarterRun!=null&&V.F.Minutes+3<quote.Back)V.Advance(1/Valley.ClockRate);  // ↳ Bis kurz vor die Rückkehr in ganzen Spielminuten.
        Ui.ForgetAnnouncements();Simulate(.01f);  // ↳ Nur Karten ab jetzt, die Oberfläche kennt den Stand.
        for(int i=0;i<4000&&V.CarterRun!=null;i++)Simulate(.05f);  // ↳ Die letzten Minuten wie im Spiel.
        Must(V.CarterRun==null&&V.F.Money==money-quote.Fee+quote.Total&&V.CarterTrips==1&&Note.Contains($"{driver} ist aus {city.Name} zurück",StringComparison.Ordinal),$"Rückkehr mit dem Erlös der Vorschau · {Note}");  // ↳ Genau wie gezeigt.
        int earlier=0;  // ↳ Karten, die vor der Fuhre an der Reihe waren, etwa eine Auszeichnung für den Erlös.
        for(int i=0;i<12&&Ui.Shown?.Path!=Valley.CarterPath;i++){if(Ui.Shown!=null&&Ui.HasAction("Meldung später")){Hit("Meldung später");earlier++;}yield return 0;}  // ↳ Wie im Spiel der Reihe nach, frühere Karten auf später.
        Must(Ui.Shown is {} card&&card.Path==Valley.CarterPath&&card==V.CarterNews&&card.Minutes==quote.Back&&  // ↳ Karte der Rückkehr zur angekündigten Minute.
            card.Text.StartsWith($"{driver} ist zurück · {Valley.CarterLimit} Stück in {city.Name} verkauft für {Euro.Show(quote.Total,true)}. „",StringComparison.Ordinal)&&Ui.HasAction("Meldung ansehen"),  // ↳ Titel, Menge, Ort, Erlös und Satz.
            "Karte der Hofpost · "+(Ui.Shown?.Text??"keine"));  // ↳ Text im Fehlerfall.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Karte.
        Hit("Meldung ansehen");yield return 0;yield return 0;  // ↳ Folgt der Karte.
        Must(Panel=="karte"&&Ui.landTown&&Ui.townAt==spot&&V.CarterNews==null&&Ui.Locked("Ins Dorf losgehen")&&Ui.TipFor("Ins Dorf losgehen")==$"{V.CarterSubject} war heute schon in {city.Name}. Morgen wieder.",  // ↳ Dorfansicht der Stadt, gelesen.
            "Karte führt zur Stadt · "+Ui.TipFor("Ins Dorf losgehen"));  // ↳ Text im Fehlerfall.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Open("inbox");yield return 0;Choose("notice",5);yield return 0;yield return 0;  // ↳ Prüft die Ansicht und öffnet die Hofpost unter „Handel“, vor den Auszeichnungen für den Erlös.
        var trade=News.Where(n=>n.Kind==BulletinKind.Market).ToList();  // ↳ Meldungen unter „Handel“ wie in der Hofpost.
        Must(trade.FindIndex(n=>n.Path==Valley.CarterPath) is >=0 and <3&&Ui.HasAction("Zur Landkarte"),"Hofpost mit Verweis zur Landkarte · "+string.Join(" | ",trade.Take(4).Select(n=>n.Text)));  // ↳ Erste Seite der Meldungen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Hit("Zur Landkarte");yield return 0;yield return 0;  // ↳ Prüft die Hofpost und folgt dem Verweis.
        Must(Panel=="karte"&&Ui.landTown&&Ui.townAt==spot,"Verweis der Hofpost führt zur Stadt");Open("");yield return 0;  // ↳ Dieselbe Dorfansicht.

        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK FUHRMANN IM SPIEL · {texts} verschiedene Texte von {towns} Orten aus 30 Gegenden mit Fuhrmann und Fuhrfrau, jedem Satz und den größten Beträgen passen · "+  // ↳ Meldet das Ergebnis.
            $"{city.Name}: über „Fuhrmann“ und „alle“ ein voller Wagen mit {Valley.CarterLimit} Stück, zu Fuß gesperrt, Fuhrlohn {Euro.Show(quote.Fee)} wie gezeigt, Gang dorthin gesperrt, Rückkehr am Zeiger, "+  // ↳ Auswahl und Abfahrt.
            $"zurück um {Valley.Clock(quote.Back)} Uhr mit {Euro.Show(quote.Total)}, Karte der Hofpost mit Satz nach {earlier} früheren Karten, sie und der Verweis der Hofpost führen zur Stadt · {regions} Bedienflächen ohne Überlagerung");  // ↳ Rückkehr und Flächen.
    }  // ↳ Ende von TownCarterChecks
}  // ↳ Ende von Main
