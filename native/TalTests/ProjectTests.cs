using Bloom;  // ↳ Nutzt Ergebnisse und den Katalog des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-088.05 · Dorfprojekte mit Beitrag des Hofs. Die Probe prüft den Katalog ohne Hof, einen Probenhof ohne Dorfleben
// (Valley.Create) und einen neuen Hof mit Dorfplatz (Valley.NewFarm) über alle sieben Vorhaben bis ins zweite Jahr:
// Aufruf am frühesten Tag mit Hofpost, Talbote und Gesprächszeile, Gaben in Teilen (Geld als Ausgabe auf dem Konto
// „Dorfprojekte“, Ware wie ein Geschenk aus dem Hoflager), Sperren mit Grund, zwei Bautage, Einweihung mit Dank,
// Gästetag und Hofchronik, die sieben dauerhaften Wirkungen, Speichern und Laden bytegenau sowie abgewiesene
// Manipulationen im Spielstand.
public static class ProjectTests  // ↳ Bündelt die Proben zu den Dorfprojekten.
{  // ↳ Beginn von ProjectTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Dorfprojekte · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Der Befehl muss angenommen sein.
    static void No(Result r,string reason,string what)=>Check(!r.Ok&&r.Message.Contains(reason,StringComparison.Ordinal),$"{what} · {r.Ok} · {r.Message}");  // ↳ Abgelehnt mit dem erwarteten Grund.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    // Geladene Kopie, die ab sofort beobachtet, damit die Hofpost des nächsten Morgens wie im Spiel entsteht.
    static Valley Loaded(Valley v){var copy=Reload(v);copy.BeginObserving();return copy;}  // ↳ Bytegenau und mit Hofpost.
    static int rejected;  // ↳ Zählt die abgewiesenen Gegenproben für die Ergebniszeile.
    // Ein veränderter Spielstand muss beim Speichern mit dem Grund „Dorfprojekte“ scheitern.
    static void Rejected(Valley v,string what,Action<Valley> damage){  // ↳ Prüft eine Gegenprobe an einer geladenen Kopie.
        var w=ValleyStore.Decode(ValleyStore.Encode(v));damage(w);  // ↳ Der geprüfte Hof bleibt unverändert.
        try{ValleyStore.Encode(w);}  // ↳ Speichern prüft den ganzen Spielstand.
        catch(InvalidDataException e){Check(e.Message.Contains("Dorfprojekte"),what+" · aus anderem Grund abgewiesen · "+e.Message);rejected++;return;}  // ↳ Erwarteter Grund.
        throw new InvalidOperationException("Dorfprojekte · Manipulation angenommen · "+what);  // ↳ Eine angenommene Manipulation ist ein Fehler.
    }  // ↳ Ende von Rejected
    static Bulletin[] Notes(Valley v,string start)=>v.Notices.Where(n=>n.Text.StartsWith(start,StringComparison.Ordinal)).ToArray();  // ↳ Meldungen mit diesem Anfang.
    static void Night(Valley v){Yes(v.Finish());v.Observe();}  // ↳ Gewöhnlicher Tageswechsel mit Hofpost am Morgen.
    static void Until(Valley v,int day){while(v.F.Day<day)Night(v);}  // ↳ Spielt bis zum Morgen des Tages.
    // Eine Hofware der Schauklasse, die der Hof selbst erzeugt, in fester Wahl.
    internal static string Ware(string cls)=>ShowBook.Class(cls)!.Items.First(k=>Valley.Produce(k)&&Valley.Content.Goods.ContainsKey(k)&&Valley.ShelfLife(k)>=3);  // ↳ Erste passende Ware der Klasse.
    // Legt für das sammelnde Vorhaben genau die fehlende Ware ins Hoflager und genug Geld in die Kasse, eingelegt ohne Buchung.
    internal static void Supply(Valley v){  // ↳ Nur für Proben, wie FarmFixtures.Stock.
        var now=v.ProjectNow!;  // ↳ Das sammelnde Vorhaben.
        foreach(var (cls,_) in now.Spec.Baskets)FarmFixtures.Stock(v,Ware(cls),now.Left(cls));  // ↳ Je Korb die fehlenden Stück.
        if(v.F.Money<now.MoneyLeft+500)v.F.Money=now.MoneyLeft+500;  // ↳ Etwas Spielraum über dem fehlenden Geld.
    }  // ↳ Ende von Supply
    // Gibt dem sammelnden Vorhaben alles, was fehlt, über die öffentlichen Befehle.
    internal static void GiveAll(Valley v){  // ↳ Geld zuerst, dann die Körbe in der Folge des Katalogs.
        Supply(v);var now=v.ProjectNow!;  // ↳ Ware und Geld bereit.
        decimal cash=v.F.Money,spent=v.F.Log.Expense.GetValueOrDefault(Valley.ProjectAccount);int units=v.S.Lots.Sum(l=>l.N);  // ↳ Kasse, Konto und Ware vorher.
        if(now.MoneyLeft>0)Yes(v.GiveProjectMoney(now.MoneyLeft));  // ↳ Der ganze Rest auf einmal.
        foreach(var (cls,_) in now.Spec.Baskets)if(v.ProjectNow!.Left(cls) is >0 and var left)Yes(v.GiveProjectGoods(cls,left));  // ↳ Jeder Korb bis zum Rand.
        Check(v.F.Money==cash-now.MoneyLeft&&v.F.Log.Expense.GetValueOrDefault(Valley.ProjectAccount)==spent+now.MoneyLeft&&v.S.Lots.Sum(l=>l.N)==units-now.PiecesLeft,  // ↳ Geld und Ware genau einmal.
            $"Gaben für {now.Spec.Name} genau einmal gebucht");  // ↳ Nennt das Vorhaben.
    }  // ↳ Ende von GiveAll
    // Neuer Hof mit Dorfplatz am Tag des ersten Aufrufs, ohne Dorfrat, damit kein Termin die Probe stört.
    internal static Valley Collecting(uint seed=7){  // ↳ Auch für den Preisschutz.
        var v=Valley.NewFarm(seed,"Probe",false);v.BeginObserving();Yes(v.LeadEvents(true));  // ↳ Ohne Termin plant nur die Probe.
        Until(v,Valley.ProjectCatalog[0].Opens);return v;  // ↳ Morgen des Aufrufs.
    }  // ↳ Ende von Collecting

    // Messung für die Balance (GAME_BALANCE.md), nicht im Kernlauf: Zwei gleiche Höfe mit Dorfplatz und Dorfrat spielen
    // bis zum Ende des dritten Jahres. Der eine gibt jedem Vorhaben am Tag des Aufrufs alles, was fehlt, der andere gibt
    // nichts. Verglichen wird der mögliche Lohn der Haushalte von auswärts nach der letzten Einweihung, die Kaufkraft, aus der die
    // Haushalte Hofware bezahlen. Fische, Wanderhändler, Gespräche und der Markttag im Regen zählen hier nicht mit.
    public static void Value(int worlds=3)  // ↳ Aufruf über --dorfprojekte-wert.
    {  // ↳ Beginn von Value
        // Der Probenhof verkauft nichts, die Etats der Haushalte bleiben voll und der gezahlte Lohn von auswärts ist 0. Gemessen wird darum, was Gäste und
        // Gästetage des Vorabends bei leerem Etat einbringen würden: die Kaufkraft, die ein verkaufender Hof abschöpfen kann.
        static decimal External(Valley v)=>v.Buyers.Sum(a=>a.LastPay is {} p&&p.Day==v.F.Day-1?Valley.Income(a.Id,p.Day,0,0,p.Guests,p.Boost??Valley.GuestDayBase).External:0);  // ↳ Möglicher Lohn von auswärts der vier Haushalte am Vorabend.
        var gain=new List<decimal>();int days=0;  // ↳ Unterschied je Welt und Messtage nach der letzten Einweihung.
        for(uint s=0;s<worlds;s++){  // ↳ Jede Welt einzeln.
            uint seed=7+s*101;  // ↳ Feste Weltzahlen.
            Valley a=Valley.NewFarm(seed,"Probe",false),b=Valley.NewFarm(seed,"Probe",false);a.BeginObserving();b.BeginObserving();  // ↳ Zwei gleiche Höfe.
            decimal gift=0,with=0,without=0;int pieces=0,last=0;  // ↳ Gaben und Lohn.
            while(a.F.Day<336){  // ↳ Drei Jahre zu je 112 Tagen.
                if(a.ProjectNow is {Phase:"sammelt"} now){gift+=now.MoneyLeft;pieces+=now.PiecesLeft;GiveAll(a);}  // ↳ Alles am Tag des Aufrufs.
                Night(a);Night(b);  // ↳ Gleicher Tageswechsel auf beiden Höfen.
                if(last==0&&a.ProjectsDone.Count==Valley.ProjectCatalog.Count)last=a.F.Day;  // ↳ Tag der letzten Einweihung.
                else if(last>0){with+=External(a);without+=External(b);}  // ↳ Lohn ab dem Abend danach.
            }  // ↳ Ende der Tage
            Check(last>0&&a.F.Day==b.F.Day,$"Messung {seed} · letzte Einweihung an Tag {last}");  // ↳ Alle Vorhaben fertig.
            gain.Add(with-without);days=a.F.Day-last;  // ↳ Mehr möglicher Lohn von auswärts in den Tagen nach der letzten Einweihung.
            Console.WriteLine($"WERT DORFPROJEKTE {seed} · Gaben {Euro.Show(gift)} und {pieces} Stück bis Tag {last} · möglicher Lohn von auswärts von Tag {last+1} bis {a.F.Day}: mit {Euro.Show(with)}, ohne {Euro.Show(without)}, Unterschied {Euro.Show(with-without)} ({(without>0?(with-without)/without*100:0):0.0} %)");  // ↳ Ergebnis je Welt.
        }  // ↳ Ende der Welten
        Console.WriteLine($"OK DORFPROJEKTE WERT · {worlds} Welten · Median mehr möglicher Lohn von auswärts {Euro.Show(gain.OrderBy(x=>x).ElementAt(gain.Count/2))} in {days} Tagen nach der letzten Einweihung");  // ↳ Zusammenfassung.
    }  // ↳ Ende von Value
    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        rejected=0;  // ↳ Beginnt die Zählung neu.
        Catalog();  // ↳ Feste Regeln ohne Hof.
        Plain();  // ↳ Probenhof ohne Dorfleben.
        var (v,first)=First();  // ↳ Erstes Vorhaben mit Teilgaben, Sperren, Bau und Einweihung.
        int sheltered=Sheltered(v);  // ↳ Markttag bleibt bei Regen auf dem Platz.
        var (leon,tables,feasts)=Huts(v);  // ↳ Leon verkauft danach aus einer Markthütte, die Festtafel hält Abstand.
        int day=All(v);  // ↳ Die übrigen sechs Vorhaben mit ihren Wirkungen.
        Damage(v);  // ↳ Gegenproben am fertigen Dorf.
        Console.WriteLine($"OK DORFPROJEKTE · {Valley.ProjectCatalog.Count} Vorhaben des Dorfrats von Tag {Valley.ProjectCatalog[0].Opens} bis Tag {day} mit zusammen " +  // ↳ Ergebniszeile für den Prüfstand.
            $"{Euro.Show(Valley.ProjectCatalog.Sum(p=>p.Money))} und {Valley.ProjectCatalog.Sum(p=>p.Pieces)} Stück Hofware · {first} · " +  // ↳ Umfang des Katalogs und erstes Vorhaben.
            $"Markttag bei Regen mit {sheltered} Haushalten unter den Markthütten, drei Markthütten mit Abstand und Leon an Arbeitstagen in einer davon in {leon} Dörfern, Festtafel neben den Hütten in {tables} von {feasts} großen Festen · Blumenschmuck 125 % am Markttag, Angelsteg 4 Fische, Händlerplatz 50 % Neigung, " +  // ↳ Wirkungen der ersten vier Vorhaben.
            $"Lichterketten an Festen bis 150 %, Terrasse am Café +4 je Gespräch, Gästezimmer +10 % jeden Abend · Hofchronik mit vier Stufen · " +  // ↳ Wirkungen der letzten drei Vorhaben und Wertung.
            $"Probenhof ohne Dorfleben, Laden bytegenau und {rejected} Gegenproben");  // ↳ Nennt die Zahl der abgewiesenen Manipulationen.
    }  // ↳ Ende von Run

    // Katalog: sieben Vorhaben in steigender Folge, jede Wirkung einmal, Körbe aus Schauklassen, Grenzen der Gäste.
    static void Catalog()  // ↳ Prüft den Katalog ohne Hof.
    {  // ↳ Beginn von Catalog
        var c=Valley.ProjectCatalog;  // ↳ Alle Vorhaben.
        Check(c.Select(p=>p.Key).SequenceEqual(["marktdach","blumen","steg","haendlerplatz","lichterkette","terrasse","gaestezimmer"])&&  // ↳ Folge im Spiel.
            c.Select(p=>p.Effect).Distinct().Count()==7&&c.Select((p,i)=>p.Row==i).All(x=>x)&&c.Zip(c.Skip(1)).All(p=>p.First.Opens<p.Second.Opens),"Folge und Wirkungen");  // ↳ Jede Wirkung einmal, früheste Tage steigend.
        Check(c.All(p=>p.Person is >=2 and <=5&&p.Money>0&&p.Baskets.Count is >=1 and <=4&&p.Baskets.All(b=>ShowBook.Class(b.Class)!=null&&b.Count>0)&&  // ↳ Haushalt, Geld und Körbe.
            p.Call.Contains("{wer}")||p.Thanks.Contains("{wer}")),"Haushalt, Geld und Körbe");  // ↳ Jedes Vorhaben nennt den bittenden Haushalt.
        Check(c.Sum(p=>p.Money)==4100m&&c.Sum(p=>p.Pieces)==132&&Valley.ProjectMost("gaeste")==10&&Valley.MostGuests==100&&  // ↳ Umfang und Gästezimmer in der festen Grenze.
            Valley.GuestRate(100)&&!Valley.GuestRate(101)&&Valley.OutsideCap(Valley.MostGuests,Valley.GuestDayMost)==118.50m,"Umfang und Grenzen");  // ↳ 39,50 € · 2,0 · 1,5 = 118,50 €.
        Check(Valley.ProjectNeeds(c[0])=="300,00 € und 6 × Wurzeln und Knollen und 6 × Blattgemüse","Bedarf in Worten · "+Valley.ProjectNeeds(c[0]));  // ↳ Text für Hofpost und Fenster.
    }  // ↳ Ende von Catalog

    // Probenhof aus Valley.Create: keine Dorfprojekte, keine Wirkung, und ein Speicherteil wird abgewiesen.
    static void Plain()  // ↳ Probenhof ohne Dorfleben.
    {  // ↳ Beginn von Plain
        var v=Valley.Create(263);v.BeginObserving();  // ↳ Probenhof der Balance-Messung.
        Check(!v.VillageLife&&v.ProjectNow==null&&v.ProjectsDone.Count==0&&v.ProjectNotice()==null&&v.ProjectHeadline()==("","")&&v.ProjectTalk(5)==null,"Probenhof ohne Dorfprojekte");  // ↳ Nichts sichtbar.
        No(v.GiveProjectMoney(10),"Höfen mit dem neuen Dorfplatz","Geld ohne Dorfleben");No(v.GiveProjectGoods("wurzel",1),"Höfen mit dem neuen Dorfplatz","Ware ohne Dorfleben");  // ↳ Beide Gaben gesperrt.
        Check(v.FishLimit==Outskirts.DailyFish&&v.ChatGain(2)==Valley.FriendTalk&&Chronicle.Measure(v.S,"dorf")==0&&v.S.Projects==null,"keine Wirkung ohne Dorfleben");  // ↳ Alles wie bisher.
        Rejected(v,"Dorfprojekt ohne Dorfleben",w=>w.S.Projects=new(){Items=[new(){Key="marktdach",Paid=10m}]});  // ↳ Nur Höfe mit Dorfplatz.
    }  // ↳ Ende von Plain

    // Erstes Vorhaben: Ankündigung, Teilgaben, Sperren, Vollständigkeit, zwei Bautage und Einweihung.
    static (Valley V,string Line) First()  // ↳ Liefert den Hof nach der Einweihung und einen Satz für die Ergebniszeile.
    {  // ↳ Beginn von First
        var v=Valley.NewFarm(7,"Probe",false);v.BeginObserving();Yes(v.LeadEvents(true));  // ↳ Neuer Hof mit Dorfplatz, ohne Termine des Dorfrats.
        var spec=Valley.ProjectCatalog[0];string who=v.S.People[spec.Person].Name;  // ↳ Markthütten und der bittende Haushalt.
        Check(v.ProjectNow is {Phase:"wartet",Opens:15}&&v.ProjectBlock()=="Der Dorfrat ruft Markthütten an Tag 15 aus."&&v.S.Projects==null,"vor dem Aufruf · "+v.ProjectBlock());  // ↳ Noch nichts zu geben.
        No(v.GiveProjectMoney(50),"ruft Markthütten an Tag 15 aus","Geld vor dem Aufruf");  // ↳ Gesperrt mit Tag.
        Until(v,14);Check(v.ProjectNotice()==null&&Notes(v,"Dorfprojekt").Length==0,"keine Meldung vor dem Aufruf");  // ↳ Am Vortag still.
        Night(v);  // ↳ Tag 15, Aufruf.
        var call=Notes(v,"Dorfprojekt · Markthütten auf dem Dorfplatz: ");  // ↳ Hofpost des Morgens.
        Check(call.Length==1&&call[0].Text==$"Dorfprojekt · Markthütten auf dem Dorfplatz: {who} möchte drei feste Markthütten mit Schindeldach auf dem Dorfplatz bauen. Dann muss der Markttag bei Regen nicht mehr ausweichen. Gebraucht werden 300,00 € und 6 × Wurzeln und Knollen und 6 × Blattgemüse. Teilgaben zählen."&&  // ↳ Aufruf mit Bedarf.
            call[0].Path=="projekt"&&call[0].Kind==BulletinKind.Market&&v.StillCurrent(call[0]),"Aufruf in der Hofpost · "+string.Join(" | ",Notes(v,"Dorfprojekt").Select(n=>n.Text)));  // ↳ Führt ins Fenster, die Karte gilt heute.
        Check(v.ProjectHeadline()==("Dorfprojekt · Aufruf Markthütten","Gesucht: 300,00 € und 12 Stück Hofware")&&  // ↳ Talbote am Tag des Aufrufs.
            v.VillageHeadline()==("Dorfprojekt · Aufruf Markthütten","Gesucht: 300,00 € und 12 Stück Hofware","projekt")&&v.Edition().Contains(v.VillageLine()),"Talbote · "+v.VillageLine());  // ↳ Ohne Termin steht das Projekt in der Zeile zum Dorfleben.
        Check(v.ProjectTalk(spec.Person)=="Fürs Dorfprojekt „Markthütten“ fehlen noch 300,00 € und 12 Stück Hofware. Jede Gabe hilft."&&v.ChatLines(spec.Person).Any(l=>l.Id=="project")&&  // ↳ Gesprächszeile des bittenden Haushalts.
            v.ProjectTalk(2)==null&&v.ChatLines(2).All(l=>l.Id!="project"),"Gesprächszeile · "+v.ProjectTalk(spec.Person));  // ↳ Andere Haushalte schweigen dazu.
        Reload(v);Check(v.S.Projects==null,"Ansehen ändert nichts");  // ↳ Bis zur ersten Gabe kein Speicherteil.
        // Sperren mit Grund vor jeder Buchung.
        v.F.Money=1000m;decimal cash=v.F.Money;  // ↳ Geld für die Probe, eingelegt ohne Buchung.
        No(v.GiveProjectMoney(301),"fehlen noch 300,00 €","mehr als der Bedarf");No(v.GiveProjectMoney(0.001m),"fehlen noch","Bruchteil eines Cents");  // ↳ Betrag in den Grenzen.
        No(v.GiveProjectGoods("obst",1),"braucht keine Ware dieser Art","Klasse ohne Korb");No(v.GiveProjectGoods("wurzel",7),"fehlen noch 6 × Wurzeln und Knollen","mehr als der Korb");  // ↳ Nur gefragte Klassen bis zur Stückzahl.
        No(v.GiveProjectGoods("blatt",1),"Im Hoflager liegt keine freie Ware","ohne Ware");  // ↳ Leeres Lager.
        Check(v.F.Money==cash&&v.S.Projects==null,"Ablehnungen buchen nichts");  // ↳ Kasse und Spielstand unverändert.
        // Teilgaben: 120 € und zwei Stück Wurzeln.
        string root=Ware("wurzel"),leaf=Ware("blatt");FarmFixtures.Stock(v,root,6);FarmFixtures.Stock(v,leaf,3);  // ↳ Ware im Hoflager.
        int roots=v.F.Bag[root].Sum()+v.F.House[root].Sum(),lots=v.S.Lots.Where(l=>l.K==root).Sum(l=>l.N);decimal income=v.F.Log.Income.Values.Sum();  // ↳ Bestand und Einnahmen vorher.
        var money=v.GiveProjectMoney(120);Yes(money);  // ↳ Erste Geldgabe.
        Check(money.Message=="Markthütten   ·   −120,00 €   ·   noch 180,00 €"&&v.F.Money==cash-120&&v.F.Log.Expense.GetValueOrDefault(Valley.ProjectAccount)==120&&  // ↳ Ausgabe mit Beleg auf dem eigenen Konto.
            v.S.Projects!.Items is [{Key:"marktdach",Paid:120m,Given.Count:0,Complete:0}],"Geldgabe · "+money.Message);  // ↳ Speicherteil mit der ersten Gabe.
        var goods=v.GiveProjectGoods("wurzel",2);Yes(goods);  // ↳ Erste Warengabe.
        Check(goods.Message==$"Markthütten   ·   2 × {Valley.Content.Goods[root].Name}   ·   noch 4 × Wurzeln und Knollen"&&  // ↳ Ware und Rest.
            v.F.Bag[root].Sum()+v.F.House[root].Sum()==roots-2&&v.S.Lots.Where(l=>l.K==root).Sum(l=>l.N)==lots-2&&v.F.Log.Income.Values.Sum()==income&&  // ↳ Zwei Stück verlassen Bestand und Chargen, kein Erlös.
            v.S.Projects!.Items[0].Given["wurzel"]==2&&v.ProjectNow is {Phase:"sammelt",PiecesLeft:10}&&v.F.Log.Events.Count(e=>e.StartsWith("Dorfprojekt · ",StringComparison.Ordinal))==2,"Warengabe · "+goods.Message);  // ↳ Gaben im Tagesbuch.
        No(v.GiveProjectGoods("blatt",6),"Im Hoflager liegen nur 3 freie Stück","mehr als im Lager");  // ↳ Nur vorhandene Ware.
        v=Loaded(v);  // ↳ Teilgaben überstehen Speichern und Laden.
        Check(v.ProjectTalk(spec.Person)=="Fürs Dorfprojekt „Markthütten“ fehlen noch 180,00 € und 10 Stück Hofware. Jede Gabe hilft.","Gesprächszeile nach Teilgaben");  // ↳ Rest nach dem Laden.
        // Vollständig: Rest des Geldes und beide Körbe.
        FarmFixtures.Stock(v,leaf,3);Yes(v.GiveProjectMoney(180));Yes(v.GiveProjectGoods("wurzel",4));  // ↳ Geld und Wurzeln beisammen.
        var last=v.GiveProjectGoods("blatt",6);Yes(last);  // ↳ Die letzte Gabe schließt das Vorhaben.
        Check(last.Message.EndsWith("   ·   Alles beisammen: Helfer aus dem Dorf zimmern die Markthütten. Einweihung übermorgen.",StringComparison.Ordinal)&&  // ↳ Bau und Termin.
            v.S.Projects!.Items[0].Complete==15&&v.ProjectNow is {Phase:"baut",Ready:17}&&v.F.Log.Expense[Valley.ProjectAccount]==300,"vollständig · "+last.Message);  // ↳ Bau bis Tag 17.
        No(v.GiveProjectMoney(10),"Alles ist beisammen. Einweihung an Tag 17.","Gabe während des Baus");  // ↳ Nichts mehr zu geben.
        Check(v.ProjectTalk(spec.Person)=="Bald ist Einweihung. Helfer aus dem Dorf zimmern die Markthütten.","Gesprächszeile während des Baus");  // ↳ Der Haushalt erzählt vom Bau.
        Night(v);  // ↳ Tag 16, letzter Bautag.
        Check(Notes(v,"Dorfprojekt · Markthütten: ") is [{Text:"Dorfprojekt · Markthütten: Helfer aus dem Dorf zimmern die Markthütten. Einweihung morgen."}]&&  // ↳ Hofpost am Vortag.
            v.ProjectHeadline()==("Dorfprojekt · Markthütten im Bau","Einweihung morgen")&&!v.ProjectOpened("marktdach")&&!v.StillCurrent(call[0]),"Bautag");  // ↳ Talbote während des Baus, die Karte des Aufrufs ist vorbei.
        v=Loaded(v);int points=v.FriendPoints(spec.Person);  // ↳ Laden während des Baus, Freundschaft vorher.
        Night(v);  // ↳ Tag 17, Einweihung.
        var opening=Notes(v,"Dorfprojekt · Einweihung: ");  // ↳ Hofpost der Einweihung.
        Check(opening.Length==1&&opening[0].Text==$"Dorfprojekt · Einweihung: Die Markthütten auf dem Dorfplatz stehen. Der Markttag findet auch bei Regen auf dem Dorfplatz statt. {who} dankt dir: „Deine Wurzeln und Blätter haben die Helfer satt gemacht.“ +30 Freundschaft mit {who}.",  // ↳ Was, Wirkung und Dank.
            "Einweihung in der Hofpost · "+string.Join(" | ",Notes(v,"Dorfprojekt").Select(n=>n.Text)));  // ↳ Nennt die Meldungen.
        Check(v.ProjectOpened("marktdach")&&v.FriendPoints(spec.Person)==points+Valley.ProjectThanks&&v.GuestDayTonight>=Valley.ProjectGuestDay&&  // ↳ Dank und Gäste zur Einweihung.
            v.S.GuestDay is {Cause:Valley.ProjectCause}&&v.Annals.Honours.Any(h=>h.Id=="dorf_1")&&Notes(v,"Auszeichnung").Any(n=>n.Text.Contains("Helfende Hand",StringComparison.Ordinal))&&  // ↳ Hofchronik mit erster Stufe.
            v.ProjectHeadline()==("Dorfprojekt · Einweihung Markthütten","Markttag auch bei Regen auf dem Dorfplatz")&&v.ProjectNow is {Spec.Key:"blumen",Phase:"wartet",Opens:43},  // ↳ Talbote und nächstes Vorhaben.
            $"Einweihung · {v.FriendPoints(spec.Person)} · {v.GuestDayTonight} · {string.Join(" ",v.Annals.Honours.Select(h=>h.Id))}");  // ↳ Nennt Freundschaft, Gästetag und Auszeichnungen.
        Check(v.ProjectTalk(spec.Person)=="Hast du es schon gesehen? Die Markthütten auf dem Dorfplatz stehen."&&v.ProjectsDone.Count==1,"Gesprächszeile nach der Einweihung");  // ↳ Eine Woche lang.
        v=Loaded(v);  // ↳ Nach der Einweihung bytegenau.
        return (v,$"Markthütten mit 2 Teilgaben, 8 Sperren mit Grund, Einweihung an Tag 17 mit +{Valley.ProjectThanks} Freundschaft und Gästetag {Valley.ProjectGuestDay} %");  // ↳ Satz für die Ergebniszeile.
    }  // ↳ Ende von First

    // Markthütten: Sagt der Wetterbericht Regen an, bleibt der Markttag, und die Haushalte stehen auf dem Platz statt im Gasthof.
    static int Sheltered(Valley v)  // ↳ Liefert die Zahl der Haushalte unter den Hütten.
    {  // ↳ Beginn von Sheltered
        var market=Valley.EventSpec("markttag")!;  // ↳ Der Markttag.
        Check(v.Sheltered(market)&&!v.Sheltered(Valley.EventSpec("haendler")!),"Hütten nur für den Markttag");  // ↳ Händler und Feste bleiben wie bisher.
        int day=v.F.Day+2;Yes(v.ScheduleEvent("markttag",day));Night(v);  // ↳ Vorabend des Markttags.
        v.F.Forecast="rain";v.ShelterEvents();  // ↳ Probe: Regen angesagt.
        Check(v.EventOn(day) is {Key:"markttag",From:0}&&!(v.EventNotice()??"").Contains("verlegt",StringComparison.Ordinal),"Markttag bleibt trotz Regen");  // ↳ Keine Verlegung.
        Night(v);v.F.Weather="rain";  // ↳ Markttag im Regen.
        v.Advance((630-v.F.Minutes)/Valley.ClockRate);  // ↳ Vormittag auf dem Platz.
        int square=v.Buyers.Count(a=>v.Whereabouts(a)=="Markttag auf dem Dorfplatz"),inn=v.Buyers.Count(a=>v.Whereabouts(a)=="Markttag im Gasthof");  // ↳ Draußen oder drinnen.
        Check(square>=3&&inn==0,$"Haushalte unter den Hütten · {square} draußen · {inn} im Gasthof");  // ↳ Der Platz ist überdacht.
        Check(v.GuestDayTonight==115&&v.EventGuests(market)==115,"Markttag ohne Blumenschmuck · "+v.GuestDayTonight);  // ↳ Noch ohne Blumenschmuck.
        return square;  // ↳ Zahl für die Ergebniszeile.
    }  // ↳ Ende von Sheltered

    // Markthütten im Alltag und an Festen. Drei Hütten stehen mit mindestens einer freien Zelle dazwischen, ihre Dächer sind
    // breiter als eine Zelle. Leons Stand (BP-058.18): Mit den Hütten verkauft er an Arbeitstagen aus der ersten Hütte, die er
    // erreicht, das Bild stellt dann keinen eigenen Stand auf, die Hütte zeigt Ware. Festtafel (BP-088.07): Jedes
    // Jahreszeitenfest als großes Fest deckt seine Tafel höchstens so nah, dass keine Hütte und keine Zelle daneben unter Tafel
    // und Bänken liegt. Geprüft im Probendorf und in fünf Dörfern mit gedrehtem Dorfplatz. In Dorf 70 stünde Leon ohne die
    // Hütten neben ihnen, in Dorf 1 und 70 fiele die Tafel ohne den Abstand in eine Hütte, in Dorf 74 direkt daneben.
    static (int Villages,int Tables,int Feasts) Huts(Valley v)  // ↳ Liefert Dörfer, gedeckte Tafeln und geprüfte Feste.
    {  // ↳ Beginn von Huts
        int villages=0,tables=0,feasts=0;  // ↳ Dörfer mit Leon in einer Hütte, Tafeln und Feste.
        foreach(var (w,name) in new[]{(v,"Probendorf")}.Concat(new uint[]{1,3,7,70,74}.Select(seed=>(HutVillage(seed),$"Dorf {seed}")))){  // ↳ Jedes Dorf mit Markthütten.
            for(int d=0;d<14&&(w.StallHours()==null||w.EventToday!=null);d++)Night(w);  // ↳ Nächster Arbeitstag mit Stand und ohne Termin.
            var hours=w.StallHours();Check(hours!=null,"Arbeitstag mit Stand nach den Markthütten · "+name);  // ↳ Sonst fehlt der Ausgangspunkt.
            w.Advance(Math.Max(0,hours!.Value.From+30-w.F.Minutes)/Valley.ClockRate);  // ↳ Eine halbe Stunde nach dem Öffnen.
            var stall=w.DailyStall;var huts=w.ProjectProps().Where(p=>p.Kind=="huette").ToArray();  // ↳ Leons Platz und die Hütten.
            Check(huts.Length==3&&huts.All(a=>huts.All(b=>a.Equals(b)||Math.Max(Math.Abs(a.X-b.X),Math.Abs(a.Z-b.Z))>=2)),  // ↳ Mitten zwei Meter auseinander, das Dach misst 1,4 mal 1,2 Meter.
                $"Drei Markthütten mit Abstand · {name} · {string.Join(" | ",huts)}");  // ↳ Nennt Dorf und Hütten.
            Check(stall is {Kind:"huette"} at&&huts.Any(p=>Math.Floor(p.X)==Math.Floor(at.X)&&Math.Floor(p.Z)==Math.Floor(at.Z)),  // ↳ Derselbe Platz wie eine Hütte.
                $"Leon verkauft aus einer Markthütte · {name} · {stall?.Kind} · {huts.Length} Hütten");  // ↳ Nennt Dorf, Art und Zahl.
            foreach(var spec in Valley.EventCatalog.Where(s=>s.Fixed&&s.Place=="square")){  // ↳ Jedes Jahreszeitenfest auf dem Dorfplatz.
                var stage=w.EventStage(new ValleyEventDate(Valley.FeastShape(spec,"gross"),w.F.Day,"dorf",[])).ToList();feasts++;  // ↳ Aufbau als großes Fest.
                int laid=stage.FindIndex(p=>p.Kind=="tafel");if(laid<0)continue;var table=stage[laid];  // ↳ Ohne freien Platz entfällt die Tafel.
                bool along=table.Degrees%180==0;  // ↳ Tafel längs zu X oder zu Z, wie in der Festprobe.
                bool Under(Cell c)=>Math.Abs(c.X+.5-table.X)<(along?1.5:1)&&Math.Abs(c.Z+.5-table.Z)<(along?1:1.5);  // ↳ Zelle unter Tafel und Bänken.
                Check(huts.All(h=>!Enumerable.Range(-1,3).Any(dx=>Enumerable.Range(-1,3).Any(dz=>Under(new Cell((int)Math.Floor(h.X)+dx,(int)Math.Floor(h.Z)+dz))))),  // ↳ Hütte und Nachbarzellen frei.
                    $"Festtafel neben den Markthütten · {name} · {spec.Key} · {table} · {string.Join(" | ",huts)}");  // ↳ Nennt Fest, Tafel und Hütten.
                tables++;  // ↳ Eine Tafel mehr.
            }  // ↳ Ende der Feste
            villages++;  // ↳ Ein Dorf mehr.
        }  // ↳ Ende der Dörfer
        Check(tables>0,$"Festtafel bei Markthütten · {feasts} Feste ohne Tafel");  // ↳ Mindestens eine Tafel findet Platz.
        return (villages,tables,feasts);  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Huts
    // Dorf mit eingeweihten Markthütten: alle Gaben am Tag des ersten Aufrufs, dann zwei Bautage.
    static Valley HutVillage(uint seed){var w=Collecting(seed);GiveAll(w);Until(w,w.F.Day+Valley.ProjectBuildDays);Check(w.ProjectOpened("marktdach"),$"Markthütten im Dorf {seed}");return w;}  // ↳ Ohne Dorfrat, damit kein Termin stört.

    // Die übrigen sechs Vorhaben, jedes am Tag des Aufrufs vollständig gegeben, mit ihren Wirkungen und der Hofchronik.
    static int All(Valley v)  // ↳ Liefert den Tag der letzten Einweihung.
    {  // ↳ Beginn von All
        int ready=0;  // ↳ Tag der letzten Einweihung.
        while(v.ProjectNow is {} next){  // ↳ Bis alle eingeweiht sind.
            Until(v,next.Opens);Check(v.ProjectNow is {Phase:"sammelt"} now&&now.Spec==next.Spec,"Aufruf "+next.Spec.Name);  // ↳ Morgen des Aufrufs.
            Check(Notes(v,$"Dorfprojekt · {next.Spec.Name} {next.Spec.Where}: ").Length==1,"Aufruf in der Hofpost · "+next.Spec.Name);  // ↳ Je Vorhaben eine Meldung.
            GiveAll(v);ready=v.F.Day+Valley.ProjectBuildDays;  // ↳ Alles am ersten Tag, Einweihung übermorgen.
            Until(v,ready);Check(v.ProjectOpened(next.Spec.Key)&&Notes(v,"Dorfprojekt · Einweihung: ").Any(n=>n.Text.StartsWith($"Dorfprojekt · Einweihung: {next.Spec.Opening}",StringComparison.Ordinal)),"Einweihung "+next.Spec.Name);  // ↳ Hofpost der Einweihung.
            switch(next.Spec.Key){  // ↳ Wirkung je Vorhaben.
                case "blumen":Check(v.EventGuests(Valley.EventSpec("markttag")!)==125,"Blumenschmuck am Markttag");break;  // ↳ 115 + 10 %.
                case "steg":Check(v.FishLimit==Outskirts.DailyFish+1,"Steg am Talbach");break;  // ↳ Ein Fisch mehr.
                case "haendlerplatz":Check(v.EventChance(Valley.EventSpec("haendler")!)==50&&v.EventChance(Valley.EventSpec("markttag")!)==35,"Händlerplatz");break;  // ↳ 25 + 25 %, der Markttag bleibt.
                case "lichterkette":Check(Valley.EventCatalog.Where(s=>s.Fixed).Select(v.EventGuests).SequenceEqual([140,145,150,135]),"Lichterketten an den Festen");break;  // ↳ 15 Punkte mehr, höchstens 150.
                case "terrasse":Check(v.ChatGain(2)==Valley.FriendTalk+4,"Café-Terrasse");break;  // ↳ Vier Punkte mehr je Gespräch.
                case "gaestezimmer":Check(v.GuestsTonight==Valley.GuestShare(v.Standing().Rank)+10,"Gästezimmer");break;  // ↳ Zehn Punkte mehr jeden Abend.
            }  // ↳ Ende der Wirkungen
        }  // ↳ Ende der Vorhaben
        Check(v.ProjectsDone.Count==7&&v.ProjectBlock()=="Alle Vorhaben des Dorfrats sind eingeweiht."&&Chronicle.Measure(v.S,"dorf")==7&&  // ↳ Alles fertig.
            new[]{"dorf_1","dorf_2","dorf_3","dorf_4"}.All(id=>v.Annals.Honours.Any(h=>h.Id==id)),"alle sieben eingeweiht");  // ↳ Vier Stufen der Hofchronik.
        Check(v.S.Projects!.Items.Sum(e=>e.Paid)==Valley.ProjectCatalog.Sum(p=>p.Money)&&v.S.Projects.Items.Sum(e=>e.Given.Values.Sum())==132,"Summen der Gaben");  // ↳ Alles gegeben, nichts doppelt.
        Check(v.ProjectTalk(2)=="Hast du es schon gesehen? Die Gästezimmer im Gasthof sind bezogen."&&v.ProjectNotice()!=null,"Gesprächszeile und Hofpost der letzten Einweihung");  // ↳ Der Gasthof erzählt davon.
        int guests=v.GuestsTonight;Night(v);  // ↳ Anteil des Abends vor der Nacht.
        Check(guests==Valley.GuestShare(v.Standing().Rank)+10&&v.S.People[2].LastPay is {} slip&&slip.Guests==guests,"Lohnzettel mit Gästezimmern");  // ↳ Der Abend rechnet mit den Gästezimmern.
        Reload(v);  // ↳ Bytegenau nach allen Vorhaben.
        return ready;  // ↳ Tag der letzten Einweihung.
    }  // ↳ Ende von All

    // Gegenproben: Jede Manipulation an den Dorfprojekten muss beim Speichern abgewiesen werden.
    static void Damage(Valley v)  // ↳ Arbeitet an Kopien des Hofs.
    {  // ↳ Beginn von Damage
        VillageProject E(Valley w,int i)=>w.S.Projects!.Items[i];  // ↳ Eintrag der Kopie.
        Rejected(v,"falscher Schlüssel",w=>E(w,0).Key="blumen");  // ↳ Folge des Katalogs.
        Rejected(v,"zu viel Geld",w=>E(w,0).Paid=301m);  // ↳ Höchstens der Bedarf.
        Rejected(v,"Bruchteil eines Cents",w=>E(w,0).Paid=299.999m);  // ↳ Nur gültige Euro.
        Rejected(v,"Klasse ohne Korb",w=>E(w,0).Given["obst"]=1);  // ↳ Nur gefragte Klassen.
        Rejected(v,"zu viele Stück",w=>E(w,0).Given["wurzel"]=7);  // ↳ Höchstens der Korb.
        Rejected(v,"unvollständig mit Bautag",w=>E(w,0).Given["wurzel"]=5);  // ↳ Vollständig heißt mit Bautag.
        Rejected(v,"vollständig ohne Bautag",w=>E(w,0).Complete=0);  // ↳ Und umgekehrt.
        Rejected(v,"Bautag in der Zukunft",w=>E(w,6).Complete=w.F.Day+1);  // ↳ Nicht nach heute.
        Rejected(v,"Bautag vor dem Aufruf",w=>E(w,1).Complete=E(w,0).Complete+1);  // ↳ Erst nach der vorigen Einweihung ausgerufen.
        Rejected(v,"Eintrag ohne Gabe",w=>{E(w,6).Paid=0;E(w,6).Given.Clear();E(w,6).Complete=0;});  // ↳ Ein Eintrag entsteht nur mit einer Gabe.
        Rejected(v,"zu viele Einträge",w=>w.S.Projects!.Items.Add(new(){Key="zusatz",Paid=1m}));  // ↳ Höchstens der Katalog.
        Rejected(v,"leere Liste",w=>w.S.Projects!.Items.Clear());  // ↳ Mindestens ein Eintrag.
        Rejected(v,"fehlende Liste",w=>w.S.Projects!.Items=null!);  // ↳ Liste vorhanden.
        var early=Collecting();Yes(early.GiveProjectMoney(10));  // ↳ Hof mit einem sammelnden Vorhaben.
        Rejected(early,"zweites Vorhaben vor dem Abschluss",w=>w.S.Projects!.Items.Add(new(){Key="blumen",Paid=1m}));  // ↳ Nur das letzte sammelt, das nächste ist noch nicht ausgerufen.
    }  // ↳ Ende von Damage
}  // ↳ Ende von ProjectTests
