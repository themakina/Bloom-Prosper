using Godot;  // ↳ Nutzt Eingaben und Flächen von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Nachbardörfer.
{  // ↳ Beginn von Main
    // Nachbardörfer und Kleinstadt auf der Landkarte (BP-012.03). Geprüft werden die Breite aller neuen Texte für jeden Ort
    // aus dreißig Gegenden samt Geschichten, Läden, Leuten und Bedarf, die Stadt als Gerücht im Nebel, ein Dorf, das sich aus
    // der Ferne nur als Dächer zeigt, ein echter Gang dorthin mit der Meldung des entdeckten Orts, die Auswahl rechts mit
    // „Ins Dorf“, die Dorfansicht mit Läden und Leuten am Zeiger, Plus, Minus und Mengenzahl samt Sperrgründen aus dem Kern,
    // Blättern bei mehr als sechs Waren, ein echter Handelsgang über „Losgehen“ mit Speichern unterwegs, genau dem gezeigten
    // Erlös, Sperre bis zum nächsten Tag, die Hofsuche als Einstieg und die Regeln für Bedienelemente in jeder Ansicht. Hof 263.
    IEnumerable<int> TownMapChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Nachbardörfer";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ein frischer Hof am Morgen des ersten Tags.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        var wide=new List<string>();  // ↳ Zu breite Texte, gesammelt für eine Meldung.
        void Fits(string text,int size,float width,string where,bool serif=false){  // ↳ Misst einen Text in der Schrift des Fensters.
            if(Ui.SkyWidth(text,size,serif)>width)wide.Add($"{where} · {text} · {Ui.SkyWidth(text,size,serif):0} von {width:0} px");  // ↳ Nennt Ort, Text und Breite.
        }  // ↳ Ende von Fits
        void Lines(string text,int size,float width,int most,string where){if(Ui.Rows(text,width,size).Count>most)wide.Add($"{where} · mehr als {most} Zeilen · {text}");}  // ↳ Absätze mit fester Zeilenzahl.

        // 1 · Texte jedes Orts aus dreißig Gegenden: Geschichte, Kopf, Nachfrage, Markttag, Bedarf und Kärtchen in zwei Reihen.
        int towns=0,chips=0;string longest="";  // ↳ Zählung und breitester Name.
        for(uint seed=1;seed<=30;seed++)foreach(var t in Townships.All(seed).Values){  // ↳ Jeder Ort bis zur Reichweite.
            towns++;  // ↳ Ein Ort mehr.
            Lines(t.Story,15,602,2,"Geschichte beim Gebiet "+t.Name);Lines(t.Story,14,602,2,"Geschichte in der Dorfansicht "+t.Name);  // ↳ Zwei Zeilen an beiden Stellen.
            Fits(Hud.TownSub(t),15,602,"Unterzeile");Lines(Hud.TownAsks(t),14,602,2,"Nachfrage und Läden "+t.Name);  // ↳ Zweite Zeile und Nachfrage.
            Fits(t.Name,24,412,"Name in der Dorfansicht",true);Fits($"Heute ist Markttag in {t.Name}",17,578,"Markttag",true);  // ↳ Kopf und Markttag.
            Lines(Hud.TownDemand(t,g=>t.Appetite(g,true)),14,602,2,"Bedarf am Markttag "+t.Name);  // ↳ Größter Bedarf in höchstens zwei Zeilen.
            foreach(var c in Ui.TownChips(t)){chips++;if(c.Row>1)wide.Add($"Kärtchen {c.Text} in {t.Name} passt nicht in zwei Reihen");Lines(c.Tip,15,490,4,"Erklärung "+c.Label);}  // ↳ Läden und Leute.
            if(Ui.SkyWidth(t.Name,16,true)>Ui.SkyWidth(longest,16,true))longest=t.Name;  // ↳ Breitester Name für die Sätze unten.
        }  // ↳ Ende der Orte
        int far=0;foreach(var t in Townships.All(263).Values)if(V.Gate(t.At) is {} g)far=Math.Max(far,Townships.Walk(t.At,g));  // ↳ Weitester Weg dieses Hofs.
        Fits($"Im Nordwesten   ·   {far} Min. hin über die Landstraße, {Townships.TownStay} Min. dort, {far} Min. zurück",14,602,"Weg beim Gebiet");  // ↳ Zeile über „Ins Dorf“.
        Fits($"{far} Min. hin, {Townships.TownStay} Min. dort, {far} Min. zurück   ·   das Geld kommt mit dir zurück",14,602,"Weg in der Dorfansicht");  // ↳ Zeile über „Losgehen“.
        Fits($"24 Stück   ·   {Euro.Show(9999.99m)} in {longest} statt {Euro.Show(9999.99m)} am Talmarkt",16,602,"Summe",true);  // ↳ Größte Summe.
        Fits($"99 Gänge dorthin, zuletzt am Tag 999, zusammen {Euro.Show(99999.99m)}",14,602,"Besuche");Fits("12 Waren aus deinem Haus passen, bis zu 3 je Gang",15,602,"Waren");  // ↳ Zeilen beim Gebiet.
        Fits($"Nach Gemüse fragt {longest} heute nur noch 99 Stück.",14,602,"Bedarf");Fits($"Heute warst du schon in {longest}. Morgen wieder.",15,602,"Ein Gang je Tag");  // ↳ Sperrgründe.
        Lines($"Im Dorf erzählen sie von {longest}: ein großer Markt, der fast alles kauft und gut zahlt. Der Weg ist weit. Erkunde die Gebiete dorthin.",15,602,2,"Gerücht von der Stadt");  // ↳ Stadt im Nebel.
        Lines("Aus der Ferne siehst du Dächer und einen Kirchturm. Wer dort wohnt und was die Leute kaufen, zeigt der erste Gang.",15,602,2,"Dächer in der Ferne");  // ↳ Dorf aus der Ferne.
        foreach(var k in Valley.Content.Goods.Keys.Where(k=>Townships.Group(k)!=null)){  // ↳ Jede Ware, die ein Ort kauft.
            Fits(Valley.Content.Goods[k].Name,15,220,"Ware");Fits($"{Valley.Content.Goods[k].Name} in Güte Premium",14,602,"Ware im Sperrgrund");  // ↳ Name in der Zeile.
        }  // ↳ Ende der Waren
        Fits("Güte Premium   ·   24 frei",13,220,"Güte");Fits($"{Euro.Show(999.99m)} je Stück",15,170,"Preis");Fits($"Talmarkt {Euro.Show(999.99m)}",13,170,"Talmarkt");Fits("ohne Talmarktpreis",13,170,"Ohne Talmarkt");  // ↳ Spalten der Zeile.
        Fits($"Losgehen   ·   {2*far+Townships.TownStay} Min.",17,560,"Schaltfläche");  // ↳ Längste Schaltfläche.
        Must(wide.Count==0,"Text passt nicht\n"+string.Join("\n",wide));  // ↳ Alle Befunde auf einmal.

        // 2 · Die Kleinstadt im Nebel: Gerücht mit Name, Richtung und Abstand, ohne „Ins Dorf“.
        var cityAt=Townships.CityAt(263)!.Value;var city=V.TownIn(cityAt)!;  // ↳ Gebiet und Stadt.
        Ui.OpenLandMap(cityAt);yield return 0;yield return 0;  // ↳ Das Gebiet der Stadt rückt in die Mitte.
        string rumour=Ui.TownHover(V.TractInfo(cityAt))??"";  // ↳ Zeile am Zeiger über dem Gebiet.
        Must(V.LevelOf(cityAt)==TractLevel.Fog&&V.CityHint() is {} hint&&hint.Name==city.Name&&rumour.Contains("Kleinstadt "+city.Name,StringComparison.Ordinal),$"Stadt {city.Name} als Gerücht bei {cityAt.Id} · {rumour}");  // ↳ Name, Abstand und Gerücht.
        Must(!Ui.HasAction("Ins Dorf")&&Ui.Locked("Gebiet erkunden")&&Ui.TipFor("Gebiet erkunden")=="Erkunde zuerst ein Gebiet daneben.",$"Stadt noch nicht erreichbar · {Ui.TipFor("Gebiet erkunden")}");  // ↳ Erst der Weg dorthin.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster mit dem Gerücht.

        // 3 · Das nächste Dorf, das Eier und Gemüse kauft. Der Weg davor gilt als heute erkundet, das Dorf selbst noch nicht.
        var town=Townships.All(263).Values.Where(t=>!t.Town&&t.Groups.Contains("eier")&&t.Groups.Contains("gemuese")).OrderBy(t=>t.At.Ring).ThenBy(t=>t.At.X).ThenBy(t=>t.At.Z).First();  // ↳ Wie in der Kernprobe.
        var spot=town.At;  // ↳ Gebiet des Dorfs.
        if(!V.Reachable(spot)){  // ↳ Weg durch den Nebel wie in der Probe der Fundstellen.
            var book=V.S.Survey??=new(){Since=V.F.Day,Term=V.F.Calendar/Math.Max(1,V.F.Options.Length)};  // ↳ Buch wie nach dem ersten Gang.
            var from=new Dictionary<Tract,Tract>();var queue=new Queue<Tract>();  // ↳ Breitensuche vom Bekannten.
            for(int x=-3;x<=3;x++)for(int z=-3;z<=3;z++){var t=new Tract(x,z);if(V.Explored(t)){queue.Enqueue(t);from[t]=t;}}  // ↳ Hof, Dorf, Orte und Erkundetes.
            while(queue.Count>0&&!from.ContainsKey(spot)){var c=queue.Dequeue();for(int dx=-1;dx<=1;dx++)for(int dz=-1;dz<=1;dz++){var n=new Tract(c.X+dx,c.Z+dz);  // ↳ Nachbarn.
                if(!from.ContainsKey(n)&&V.LevelOf(n) is not(TractLevel.Farm or TractLevel.Village or TractLevel.Outskirts)){from[n]=c;queue.Enqueue(n);}}}  // ↳ Nur Gebiete der Landkarte.
            for(var t=from[spot];!V.Explored(t);t=from[t]){book.Explored[t.Id]=V.F.Day;book.Visited[t.Id]=V.F.Day;book.Trips++;}  // ↳ Heute erkundet.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Gültiger Spielstand.
        }  // ↳ Ende des Wegs
        Ui.OpenLandMap(spot);yield return 0;yield return 0;  // ↳ Das Gebiet vor dem Gang.
        Must(V.LevelOf(spot)==TractLevel.Seen&&Ui.TownHover(V.TractInfo(spot)) is {} roofs&&roofs.Contains("mit Dächern",StringComparison.Ordinal)&&  // ↳ Nur Dächer in der Ferne.
            !Ui.HasAction("Ins Dorf")&&Ui.HasAction("Gebiet erkunden")&&!Ui.Locked("Gebiet erkunden"),$"{town.Name} vor dem Gang nur aus der Ferne");  // ↳ Erst erkunden.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster vor dem Gang.
        Hit("Gebiet erkunden");yield return 0;yield return 0;  // ↳ Startet den Gang.
        Must(Panel==""&&V.Player.Jobs.Count==1&&V.Player.Jobs[0].K==spot.Key,"Erkunden über das Fenster");Drain();yield return 0;yield return 0;  // ↳ Gang, Heimweg und Einlagern.
        string Said(string head)=>V.S.Journal.FirstOrDefault(e=>e.StartsWith($"Tag {V.F.Day}  ·  {head}",StringComparison.Ordinal)) is {} e?e[(e.IndexOf("  ·  ",StringComparison.Ordinal)+5)..]:"";  // ↳ Rückmeldung im Tagebuch, ohne den Tag.
        string found=Said("Neues Gebiet");  // ↳ Meldung des Gangs.
        Must(V.TownKnown(town)&&found.Contains($"{town.Kind.Name} {town.Name} entdeckt",StringComparison.Ordinal),"Dorf entdeckt · "+found);  // ↳ Art und Name in der Meldung.

        // 4 · Vorrat für den Handel: Eier und Möhren, dazu Gemüse in mehreren Güten für eine zweite Seite. Kein Korb und keine
        // Karre, die Hofperson trägt sechs Stück.
        void Stock(string k,int q,int n){V.F.House[k][q]+=n;for(int i=0;i<n;i++)V.S.Lots.Add(new(V.F.Next++,k,q,1,V.F.Day,V.F.Day+Valley.ShelfLife(k)-1));}  // ↳ Je Stück eine Charge.
        Stock("egg",1,10);Stock("carrot",1,6);Stock("carrot",2,2);foreach(var k in new[]{"radish","lettuce","tomato","pumpkin"})Stock(k,1,2);  // ↳ Sieben Zeilen im Dorf, dazu was der Gang gefunden hat.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Gültiger Spielstand.
        Ui.OpenLandMap(spot);yield return 0;yield return 0;  // ↳ Das erkundete Dorf.
        Must(Ui.HasAction("Ins Dorf")&&!Ui.Locked("Ins Dorf")&&Ui.RoleOf("Ins Dorf")==FaceRole.Primary&&!Ui.HasAction("Gebiet erkunden"),"Ins Dorf statt Erkunden");  // ↳ Hauptschaltfläche.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Auswahl mit dem Dorf.

        // 5 · Dorfansicht: Läden und Leute am Zeiger, Waren aus dem Haus, „Losgehen“ ohne Auswahl gesperrt, zweite Seite.
        Hit("Ins Dorf");yield return 0;yield return 0;  // ↳ Rechte Seite wechselt.
        var wares=V.TownWares(town).ToList();var first=wares.Take(Hud.TownRows).ToArray();var rest=wares.Skip(Hud.TownRows).ToArray();  // ↳ Waren aus dem Haus, die das Dorf kauft, nach Seiten.
        bool Row(TownWare w)=>Ui.Shows($"Dorf mehr {w.K} {w.Q}");  // ↳ Zeile mit Plus auf der gezeigten Seite.
        Must(Ui.landTown&&Ui.townAt==spot&&rest.Length>0&&first.All(Row)&&!rest.Any(Row)&&!Ui.HasAction("Landkarte näher")&&  // ↳ Waren statt Steuerung, erste Seite.
            Ui.Locked("Ins Dorf losgehen")&&Ui.TipFor("Ins Dorf losgehen")=="Wähle mindestens eine Ware.",$"Dorfansicht · {wares.Count} Waren · {Ui.TipFor("Ins Dorf losgehen")}");  // ↳ Ohne Auswahl gesperrt.
        for(int i=0;i<town.Shops.Length;i++)Must(Ui.TipFor("Laden "+town.Shops[i].Name)==Hud.TownShopTip(town.Shops[i],town.People[i]),"Laden am Zeiger · "+town.Shops[i].Name);  // ↳ Wer ihn führt und was er sucht.
        foreach(var p in town.People.Skip(town.Shops.Length))Must(Ui.TipFor("Person "+p.Name).Contains(p.Line,StringComparison.Ordinal),"Person am Zeiger · "+p.Name);  // ↳ Was die Leute sagen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Ansicht ohne Auswahl.
        Must(Ui.HasAction("Dorf Waren weiter")&&Ui.Locked("Dorf Waren zurück"),"Blättern bei mehr als sechs Waren");Hit("Dorf Waren weiter");yield return 0;yield return 0;  // ↳ Zweite Seite.
        Must(Ui.townPage==1&&rest.All(Row)&&!first.Any(Row),"Zweite Seite mit den übrigen Waren");regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Nur die übrigen.
        IEnumerable<int> PageOf(string k,int q){int want=wares.FindIndex(w=>w.K==k&&w.Q==q)/Hud.TownRows;  // ↳ Blättert über die Schaltflächen zur Seite einer Ware.
            while(Ui.townPage<want){Hit("Dorf Waren weiter");yield return 0;yield return 0;}while(Ui.townPage>want){Hit("Dorf Waren zurück");yield return 0;yield return 0;}}  // ↳ Vor oder zurück.

        // 6 · Auswahl: vier Eier und zwei Möhren füllen die Hände, das Plus nennt den Grund aus dem Kern, Minus und Mengenzahl.
        foreach(int frame in PageOf("egg",1))yield return frame;for(int i=0;i<4;i++){Hit("Dorf mehr egg 1");yield return 0;}  // ↳ Vier Eier.
        foreach(int frame in PageOf("carrot",1))yield return frame;Hit("Dorf mehr carrot 1");yield return 0;Hit("Dorf mehr carrot 1");yield return 0;yield return 0;  // ↳ Zwei Möhren, sechs Stück.
        Must(Ui.Picked("egg",1)==4&&Ui.Picked("carrot",1)==2&&Ui.Locked("Dorf mehr carrot 1")&&Ui.TipFor("Dorf mehr carrot 1").StartsWith("Mehr als 6 Stück passen nicht",StringComparison.Ordinal),"Hände voll · "+Ui.TipFor("Dorf mehr carrot 1"));  // ↳ Traglast aus dem Kern.
        Hit("Dorf weniger carrot 1");yield return 0;Must(Ui.Picked("carrot",1)==1,"Minus");Hit("Dorf alle carrot 1");yield return 0;Must(Ui.Picked("carrot",1)==0,"Mengenzahl nimmt die Ware heraus");  // ↳ Minus und Mengenzahl.
        Hit("Dorf alle carrot 1");yield return 0;yield return 0;Must(Ui.Picked("carrot",1)==2&&!Ui.Locked("Ins Dorf losgehen"),"Mengenzahl füllt bis zur Traglast");  // ↳ So viel wie möglich.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Ansicht mit Auswahl.
        var quote=V.PreviewTown(spot,[..Ui.townPick]);decimal money=V.F.Money;int units=V.S.Lots.Sum(l=>l.N);  // ↳ Angebot, Kasse und Ware vorher.
        Must(quote.Ok&&quote.Units==6&&quote.Total>quote.Home&&quote.Lines.Length==2,$"Angebot · {quote.Problem}");  // ↳ Mehr als am Talmarkt.

        // 7 · Handelsgang über „Losgehen“: Fenster zu, Ware gebunden, unterwegs speichern, genau der gezeigte Erlös.
        Hit("Ins Dorf losgehen");yield return 0;yield return 0;  // ↳ Startet den Gang.
        Must(Panel==""&&V.TownRun!=null&&V.Player.Jobs.Count==1&&V.Player.Jobs[0].K==town.Key&&Ui.townPick.Count==0&&V.FreeForSale("egg",1)==6,"Aufbruch über das Fenster");  // ↳ Vier Eier gebunden.
        for(int i=0;i<40000&&!V.Roaming;i++)V.Advance(.05/Valley.ClockRate);  // ↳ Weg zum Hofrand.
        Must(V.Roaming&&V.ForayName(V.Player.Jobs[0].K)==town.Name,"Unterwegs auf der Landstraße");  // ↳ Figur ausgeblendet.
        Open("umland");yield return 0;yield return 0;regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Umland nennt den Handelsgang.
        Ui.OpenLandMap(spot);yield return 0;yield return 0;regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Karte mit goldenem Rahmen und Zustand.
        Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Speichern und Laden unterwegs.
        Must(V.Roaming&&V.TownRun!=null&&V.FreeForSale("egg",1)==6,"Nach dem Laden weiter unterwegs");  // ↳ Gang und Bindung bleiben.
        Drain();yield return 0;yield return 0;  // ↳ Rückkehr und Heimweg.
        string sold=Said(town.Name+"   ·   ");  // ↳ Meldung der Rückkehr.
        Must(V.F.Money==money+quote.Total&&V.S.Lots.Sum(l=>l.N)==units-6&&sold.Contains(Valley.Content.Goods["egg"].Name,StringComparison.Ordinal),$"Erlös wie gezeigt · {money}+{quote.Total} gegen {V.F.Money} · {sold}");  // ↳ Genau das Angebot.

        // 8 · Danach: dieselbe Ansicht sperrt bis morgen, die Hofsuche führt hin.
        Ui.OpenTown(spot);yield return 0;yield return 0;  // ↳ Dorfansicht nach dem Gang.
        Must(Ui.landTown&&Ui.Locked("Ins Dorf losgehen")&&Ui.TipFor("Ins Dorf losgehen").StartsWith("Heute warst du schon in "+town.Name,StringComparison.Ordinal),"Ein Gang je Ort und Tag · "+Ui.TipFor("Ins Dorf losgehen"));  // ↳ Morgen wieder.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die gesperrte Ansicht.
        Hit("Landkarte Fundstücke");yield return 0;yield return 0;Must(!Ui.landTown&&!Ui.landFinds&&Ui.landPick==spot&&Ui.HasAction("Ins Dorf"),"Zurück zum gewählten Gebiet");  // ↳ Verweis im Kopf.
        Open("find");yield return 0;  // ↳ Öffnet die Hofsuche.
        var global=Ui.Widget<LineEdit>("global");global.GrabFocus();global.Text="nachbardorf";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Sucht nach den Nachbardörfern.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Hit("Treffer Nachbardörfer");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="karte"&&Ui.landTown&&Ui.townAt==spot,"Hofsuche führt ins nächste Dorf");Open("");yield return 0;  // ↳ Dorfansicht des erkundeten Dorfs.

        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK NACHBARDÖRFER IM SPIEL · Texte von {towns} Orten aus 30 Gegenden mit {chips} Kärtchen passen · Kleinstadt {city.Name} als Gerücht im Nebel · {town.Name} erst Dächer in der Ferne, "+  // ↳ Meldet das Ergebnis.
            $"nach dem Gang entdeckt · Dorfansicht mit Läden und Leuten am Zeiger, {wares.Count} Waren auf zwei Seiten, Plus mit Traglast aus dem Kern, Minus und Mengenzahl · "+  // ↳ Auswahl.
            $"Gang über „Losgehen“ mit Speichern unterwegs für genau {Euro.Show(quote.Total)} statt {Euro.Show(quote.Home)} am Talmarkt, danach bis morgen gesperrt · Hofsuche führt hin · {regions} Bedienflächen ohne Überlagerung");  // ↳ Handel und Flächen.
    }  // ↳ Ende von TownMapChecks
}  // ↳ Ende von Main
