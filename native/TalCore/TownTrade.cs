using System.Text.Json.Serialization;  // ↳ Felder, die erst mit dem ersten Handelsgang entstehen.
using Bloom;  // ↳ Ergebnisse und Euro des Spielkerns.
using static Bloom.Result;  // ↳ Kurzform für Yes und No.
namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// BP-012.03 · Ware ins Nachbardorf bringen. Die Hofperson packt bis zu drei Waren aus dem Haus in Karre, Korb oder Hände,
// geht über die Landstraße in ein erkundetes Dorf oder in die Kleinstadt und verkauft dort an die Läden. Was mitgeht, bleibt
// bis zur Rückkehr im Lager und ist für jeden anderen Verkauf gebunden. Gebucht wird über denselben Verkaufsweg wie am
// Talmarkt, nur füllt die Ware das Angebot im Tal nicht. Der Preis folgt der Nachfrage im Tal ohne dessen Angebot, mal dem
// Faktor des Orts, und fällt mit jedem Stück, das der Ort an einem Tag schon bekommen hat, um bis zu 35 Prozent. Ein Gang
// je Ort und Tag, zurück vor der Dämmerung wie bei jedem Gang ins Gelände. Den Wunsch der Woche (BP-012.04, TownWishes.cs)
// rechnet dieselbe Preisfolge mit: Bringt ein Gang die gewünschte Menge der Gruppe, zahlen die Leute für genau diese Stück
// ein Viertel mehr, und das Buch merkt sich die Woche als erfüllt. Seit BP-012.06 (TownMemory.cs) erinnert sich der Ort an
// die Gänge: Seine Haltung ändert den Preis jedes Stücks um höchstens sechs Prozent, in Vorschau und Abrechnung gleich.
// Seit BP-012.07 (TownCarter.cs) bringt auch der Fuhrmann Ware in die Orte. Seine Fuhre zählt als Lieferung des Tages und
// wird am Abend über dieselbe Abrechnung SettleTown gebucht wie die Rückkehr der Hofperson. Seit BP-012.08 (TownGoods.cs)
// bringen Gang und Fuhre auch Mitbringsel aus den Läden zurück, bezahlt bei der Rückkehr über SettleBuys. Ein Gang darf
// dann auch nur zum Einkaufen gehen, er zählt trotzdem als der eine Gang des Tages in diesen Ort.

// Spielstand der Handelsgänge. Fehlt bis zum ersten Aufbruch in einen Ort.
public sealed class TownBook  // ↳ Besuche, Erlöse und der laufende Gang.
{  // ↳ Beginn von TownBook
    public int Since,Trips;  // ↳ Tag des ersten Aufbruchs und Zahl der abgeschlossenen Gänge mit Verkauf, die Fuhren eingeschlossen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Carts;  // ↳ Davon vom Fuhrmann gebracht (BP-012.07), fehlt ohne Fuhre.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int CartDay;  // ↳ Tag der letzten Fahrt des Fuhrmanns, fehlt ohne Fahrt.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? CartTo;  // ↳ Gebiet des Orts dieser Fahrt, „x,z“, auch nach der Rückkehr, fehlt ohne Fahrt.
    public decimal Revenue;  // ↳ Erlös aus allen Nachbarorten zusammen.
    public Dictionary<string,TownVisit> Visits=[];  // ↳ Je Ort, Schlüssel „x,z“ wie beim Gebiet.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public TownTrip? Trip;  // ↳ Laufender Gang, fehlt sonst.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public TownCart? Cart;  // ↳ Fuhre des Tages bis zur Abrechnung am Abend, fehlt sonst.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,TownHaul>? Hauls;  // ↳ Einkäufe je Ort (BP-012.08), Schlüssel „x,z“, fehlt bis zum ersten Einkauf.
}  // ↳ Ende von TownBook
// Was ein Ort vom Hof bekommen hat.
public sealed class TownVisit  // ↳ Je Ort ein Eintrag.
{  // ↳ Beginn von TownVisit
    public int First,Last,Trips;  // ↳ Erster und letzter Tag mit Verkauf und Zahl der Gänge.
    public decimal Revenue;  // ↳ Erlös in diesem Ort.
    public Dictionary<string,int> Sold=[];  // ↳ Stück je Warengruppe, die am Tag Last noch nachwirken. Sie klingen je Tag um die Hälfte des Bedarfs ab.
    public List<int> Granted=[];  // ↳ Wochen, in denen der Hof den Wunsch dieses Orts erfüllt hat, ab 0 für Tag 1 bis 7. Fehlt in älteren Ständen und ist dann leer.
}  // ↳ Ende von TownVisit
// Ein laufender Gang: Ziel, Tag des Aufbruchs und die mitgenommenen Stücke.
public sealed class TownTrip  // ↳ Hält die Ware bis zur Rückkehr fest.
{  // ↳ Beginn von TownTrip
    public string At="";  // ↳ Gebiet des Orts, „x,z“.
    public int Day;  // ↳ Tag des Aufbruchs. Er bestimmt, ob dort Markttag ist.
    public List<TownLine> Lines=[];  // ↳ Bis zu drei Waren.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<TownPurchase>? Buys;  // ↳ Bis zu drei Mitbringsel mit dem Preis des Aufbruchtags (BP-012.08), fehlt ohne Einkauf.
}  // ↳ Ende von TownTrip
// Eine mitgenommene Ware: Schlüssel, Güte und je Stück die Charge, aus der es stammt.
public sealed record TownLine(string K,int Q,List<int> Lots);  // ↳ Wie die Ladung eines Verkaufs.

// Eine Ware aus dem Haus, die ein Ort kauft, für das Fenster: Ware, Güte, Name, Gruppe, freie Stück und was das nächste
// Stück dort und am Talmarkt bringt.
public sealed record TownWare(string K,int Q,string Name,string Group,int Free,decimal Price,decimal Home);  // ↳ Zeile im Dorffenster.
// Ein Posten eines Gangs: Ware, Güte, Menge, Erlös im Ort, was dieselbe Menge heute am Talmarkt brächte, und wie viele
// Stück davon den Wunsch der Woche erfüllen und deshalb ein Viertel mehr bringen.
public sealed record TownOffer(string K,int Q,int N,decimal Value,decimal Home,int Wish);  // ↳ Für Vorschau und Vergleich.
// Auswahl im Fenster: Ware, Güte und Menge.
public readonly record struct TownPick(string K,int Q,int N);  // ↳ Eingabe der Vorschau.
// Ergebnis einer Abrechnung: Erlös, Stück, Text der Posten, erfüllter Wunsch und Stück in Premiumgüte.
public sealed record TownSale(decimal Total,int Units,string What,TownWish? Wish,int Premium);  // ↳ Für die Meldungen von Hofperson und Fuhrmann.
// Angebot eines Gangs mit Auftrag, Ort, Posten, Summen, Dauer in Spielminuten und erstem Sperrgrund.
public sealed record TownQuote(TaskOrder Order,string Town,TownOffer[] Lines,decimal Total,decimal Home,int Minutes,string Problem)  // ↳ Wie das Angebot eines Streifzugs.
{  // ↳ Beginn von TownQuote
    public bool Ok=>Problem=="";  // ↳ Ohne Sperrgrund kann es losgehen.
    public int Units=>Lines.Sum(l=>l.N);  // ↳ Stück im Korb.
    public int Wished=>Lines.Sum(l=>l.Wish);  // ↳ Stück, die den Wunsch der Woche erfüllen, sonst 0.
    public TownBuyLine[] Buys{get;init;}=[];  // ↳ Mitbringsel mit Preis im Ort und im Fachmarkt (BP-012.08), leer ohne Einkauf.
    public decimal Spend=>Buys.Sum(b=>b.Price);  // ↳ Was die Mitbringsel bei der Rückkehr kosten.
    public int Fetch=>Buys.Sum(b=>b.N);  // ↳ Stück, die zurückkommen.
    // Gleiches Angebot, auch in den Posten und Mitbringseln. Nur das gezeigte Angebot darf starten.
    public bool Same(TownQuote o)=>Order==o.Order&&Town==o.Town&&Total==o.Total&&Home==o.Home&&Minutes==o.Minutes&&Problem==o.Problem&&Lines.SequenceEqual(o.Lines)&&Buys.SequenceEqual(o.Buys);  // ↳ Vergleicht auch die Posten.
}  // ↳ Ende von TownQuote

public sealed partial class Valley  // ↳ Erweitert das Tal um die Nachbarorte.
{  // ↳ Beginn von Valley
    // Nachbarort in einem Gebiet oder null.
    public Township? TownIn(Tract t)=>Townships.At(S.Seed,t);  // ↳ Fest je Startwert.
    // Schon dort gewesen? Erst ein erkundetes Gebiet zeigt Namen, Läden und Leute und erlaubt den Handel.
    public bool TownKnown(Township town)=>S.Survey?.Explored.ContainsKey(town.Id)==true;  // ↳ Wie Name und Ort eines Gebiets.
    // Ist an diesem Tag dort Markt?
    public static bool TownMarket(Township town,int day)=>Weekday(day)==town.MarketDay;  // ↳ Montag ist 0.
    // Laufender Handelsgang oder null. Er bindet nur, solange sein Auftrag läuft.
    public TownTrip? TownRun=>S.Towns?.Trip is {} run&&Player.Jobs.Count>0&&Player.Jobs[0].Tool==Outskirts.Tool&&Player.Jobs[0].K==Townships.TradePrefix+run.At?run:null;  // ↳ Ein abgebrochener Gang hält nichts fest.
    // Heute schon dort verkauft oder eingekauft, oder ist der Fuhrmann dorthin unterwegs?
    public bool TownToday(Township town)=>S.Towns?.Visits.GetValueOrDefault(town.Id)?.Last==F.Day||S.Towns?.Hauls?.GetValueOrDefault(town.Id)?.Last==F.Day||CarterWent(town);  // ↳ Ein Gang je Ort und Tag, ob zu Fuß oder mit dem Fuhrmann, auch nur zum Einkaufen (BP-012.08).
    // Stück einer Warengruppe, die vom letzten Besuch an einem Tag noch nachwirken. Je Tag fällt die Hälfte des Bedarfs weg.
    public int TownSold(Township town,string group,int day){  // ↳ Gleich für Vorschau, Abrechnung und Fenster.
        if(S.Towns?.Visits.GetValueOrDefault(town.Id) is not {} v||!v.Sold.TryGetValue(group,out int n))return 0;  // ↳ Noch nichts gebracht.
        int fade=(town.Appetite(group,false)+1)/2;  // ↳ Was der Ort je Tag verbraucht.
        return Math.Max(0,n-Math.Max(0,day-v.Last)*fade);  // ↳ Nach ein paar Tagen ist wieder alles gefragt.
    }  // ↳ Ende von TownSold
    // Wie viel Stück einer Gruppe der Ort an einem Tag noch nimmt.
    public int TownRoom(Township town,string group,int day)=>Math.Max(0,town.Appetite(group,TownMarket(town,day))-TownSold(town,group,day));  // ↳ Bedarf abzüglich Nachwirkung.
    // Preisgrundlage im Ort: Grundpreis mit Nachfrage und Jahreszeit wie im Tal, aber ohne das Angebot am Talmarkt.
    decimal FarBasis(string k){  // ↳ Was die Ware heute ohne Mengenabschlag wert ist.
        var g=Content.Goods[k];  // ↳ Katalogangaben.
        if(!F.Options.Market||!F.Market.TryGetValue(k,out var m))return g.Base;  // ↳ Ohne Markt gilt der Grundpreis.
        return g.Base*Decimals.From(m.Interest)*(g.Season.Contains(F.Season)?1.12m:1);  // ↳ Dieselben Faktoren wie am Talmarkt vor dem Angebot.
    }  // ↳ Ende von FarBasis
    // Preis eines Stücks, wenn an diesem Tag schon sold Stück der Gruppe dort sind: bei vollem Bedarf 35 % weniger. Ein
    // gewünschtes Stück bringt ein Viertel mehr, die Haltung des Orts bis zu sechs Prozent mehr oder weniger, beides
    // aufgeschlagen vor Güte und Centrundung.
    decimal TownUnit(Township town,string k,int q,int sold,int cap,bool market,bool wished=false){  // ↳ Ein Stück nach dem anderen.
        decimal fall=1-.35m*Math.Min(1m,(decimal)sold/Math.Max(1,cap));  // ↳ Je satter der Ort, desto weniger zahlt er.
        decimal bonus=wished?TownWishes.Bonus:1;  // ↳ Aufschlag nur für Stück des Wunschs.
        return Game.GradedPrice(FarBasis(k)*town.Factor(Townships.Group(k)!,market)*fall*bonus*TownFavour(town,k),q);  // ↳ Güte und Centrundung wie am Talmarkt, die Haltung des Orts gilt den ganzen Tag gleich (BP-012.06).
    }  // ↳ Ende von TownUnit
    // Erlös von n Stück, wenn vorher schon sold Stück derselben Gruppe dort sind. Die ersten wished Stück erfüllen den Wunsch.
    decimal TownValue(Township town,string k,int q,int n,int sold,int day,int wished=0){  // ↳ Summe der Stückpreise.
        bool market=TownMarket(town,day);int cap=town.Appetite(Townships.Group(k)!,market);  // ↳ Markttag und Bedarf des Tages.
        decimal sum=0;for(int i=0;i<n;i++)sum+=TownUnit(town,k,q,sold+i,cap,market,i<wished);  // ↳ Jedes Stück mit seinem Rang, die ersten mit Aufschlag.
        return sum;  // ↳ Erlös der Menge.
    }  // ↳ Ende von TownValue
    // Erlös je Posten eines Gangs an einem Tag, für Vorschau und Abrechnung gleich. Mehrere Waren einer Gruppe teilen sich
    // den Bedarf in der gewählten Reihenfolge. Bringt der Gang mindestens die gewünschte Menge der Wunschgruppe, tragen die
    // ersten Stück dieser Gruppe den Aufschlag. Wish ist dann die gewünschte Menge, sonst 0.
    (decimal[] Values,int[] Wished,TownWish? Wish) TownPrices(Township town,IReadOnlyList<(string K,int Q,int N)> lines,int day){  // ↳ Gemeinsame Preisfolge.
        var wish=OpenWish(town,day);  // ↳ Offener Wunsch der Woche oder null.
        if(wish!=null&&lines.Where(l=>Townships.Group(l.K)==wish.Group).Sum(l=>l.N)<wish.Units)wish=null;  // ↳ Nur die volle Menge in einem Gang erfüllt ihn.
        var used=new Dictionary<string,int>();var values=new decimal[lines.Count];var wished=new int[lines.Count];  // ↳ Stück je Gruppe, Erlös und Wunschstück je Posten.
        for(int i=0;i<lines.Count;i++){  // ↳ Posten in der gewählten Reihenfolge.
            var (k,q,n)=lines[i];string g=Townships.Group(k)!;int done=used.GetValueOrDefault(g);  // ↳ Gruppe und was davon in diesem Gang schon vorne liegt.
            wished[i]=wish!=null&&g==wish.Group?Math.Clamp(wish.Units-done,0,n):0;  // ↳ Die ersten Stück der Wunschgruppe bis zur gewünschten Menge.
            values[i]=TownValue(town,k,q,n,TownSold(town,g,day)+done,day,wished[i]);used[g]=done+n;  // ↳ Erlös und Gruppe fortschreiben.
        }  // ↳ Ende der Posten
        return (values,wished,wish);  // ↳ Für Vorschau und Abrechnung.
    }  // ↳ Ende von TownPrices
    // Waren aus dem Haus, die der Ort kauft, mit freien Stück und Preis des nächsten Stücks dort und am Talmarkt.
    public IReadOnlyList<TownWare> TownWares(Township town){  // ↳ Für das Dorffenster.
        var list=new List<TownWare>();  // ↳ Zeilen in fester Reihenfolge.
        foreach(var (k,q) in S.Lots.Where(l=>l.Store==0).Select(l=>(l.K,l.Q)).Distinct()  // ↳ Jede Ware und Güte im Haus einmal.
            .OrderBy(x=>Townships.GroupIndex(x.K)).ThenBy(x=>Content.Goods[x.K].Name,StringComparer.Ordinal).ThenByDescending(x=>x.Q)){  // ↳ Nach Gruppe, Name und Güte.
            if(Townships.Group(k) is not {} g||town.Factor(g,false)==0)continue;  // ↳ Diese Gruppe kauft hier niemand.
            int free=FreeForSale(k,q);if(free<1)continue;  // ↳ Nur ungebundene Stück.
            list.Add(new(k,q,Content.Goods[k].Name,g,free,TownValue(town,k,q,1,TownSold(town,g,F.Day),F.Day),F.Market.ContainsKey(k)?Game.Price(k,q):0));  // ↳ Preis des nächsten Stücks.
        }  // ↳ Ende der Waren
        return list;  // ↳ Leer, wenn nichts Passendes im Haus liegt.
    }  // ↳ Ende von TownWares
    // Wohin die Ware passt: „in die Schubkarre“, „in den Korb“ oder „in deine Hände“.
    string LoadWhere=>LoadLimit==BarrowLimit?"in die Schubkarre":LoadLimit==BasketLimit?"in den Korb":"in deine Hände";  // ↳ Für den Sperrgrund.

    // Posten einer Auswahl mit Erlös im Ort und am Talmarkt. Mehrere Waren einer Gruppe teilen sich den Bedarf des Tages,
    // eine fehlerhafte Zeile fällt heraus und liefert den ersten Fehler. Erst stehen alle gültigen Zeilen fest, dann rechnet
    // TownPrices die Erlöse, denn ob der Wunsch der Woche erfüllt ist, hängt von allen Zeilen der Gruppe ab.
    List<TownOffer> TownLines(Township town,IReadOnlyList<TownPick> pick,out string issue){  // ↳ Gemeinsam für Vorschau und Auswahl.
        var lines=new List<TownPick>();var used=new Dictionary<string,int>();issue="";  // ↳ Gültige Zeilen, Stück je Gruppe und erster Fehler einer Zeile.
        foreach(var p in pick){  // ↳ Jede gewählte Ware.
            string name=Content.Goods.TryGetValue(p.K,out var good)?good.Name:p.K;string? grp=Townships.Group(p.K);  // ↳ Name und Gruppe.
            string grade=p.Q is >=0 and <=2?Content.Quality[p.Q]:"";int free=good==null||grade==""?0:FreeForSale(p.K,p.Q);  // ↳ Güte und freie Stück.
            string bad=good==null||grade==""||p.N<1?"Wähle Ware, Güte und Menge.":  // ↳ Unvollständige Auswahl.
                grp==null||town.Factor(grp,false)==0?$"{name} kauft in {town.Name} niemand.":  // ↳ Passt nicht zum Ort.
                lines.Any(l=>l.K==p.K&&l.Q==p.Q)?$"{name} in Güte {grade} ist schon gewählt.":  // ↳ Jede Ware und Güte einmal.
                p.N>free?(free==0?$"Von {name} in Güte {grade} ist nichts frei.":$"Von {name} in Güte {grade} sind nur {free} Stück frei."):"";  // ↳ Nur ungebundene Ware.
            if(bad!=""){if(issue=="")issue=bad;continue;}  // ↳ Erster Fehler zählt.
            int before=TownSold(town,grp!,F.Day)+used.GetValueOrDefault(grp!);  // ↳ Was der Ort von dieser Gruppe heute schon hat.
            int room=Math.Max(0,town.Appetite(grp!,TownMarket(town,F.Day))-before);  // ↳ Was er noch nimmt.
            if(p.N>room){if(issue=="")issue=room==0?$"Nach {Townships.GroupName(grp!)} fragt in {town.Name} heute niemand mehr.":$"Nach {Townships.GroupName(grp!)} fragt {town.Name} heute nur noch {room} Stück.";continue;}  // ↳ Bedarf des Tages.
            used[grp!]=used.GetValueOrDefault(grp!)+p.N;  // ↳ Mehrere Waren einer Gruppe teilen sich den Bedarf.
            lines.Add(p);  // ↳ Gültige Zeile.
        }  // ↳ Ende der Auswahl
        var (values,wished,_)=TownPrices(town,[..lines.Select(p=>(p.K,p.Q,p.N))],F.Day);  // ↳ Erlöse mit Wunsch der Woche.
        return [..lines.Select((p,i)=>new TownOffer(p.K,p.Q,p.N,values[i],F.Market.ContainsKey(p.K)?Game.Value(p.K,p.Q,p.N):0,wished[i]))];  // ↳ Erlös dort und Vergleich mit dem Talmarkt.
    }  // ↳ Ende von TownLines
    // Sperrgrund, der an der Auswahl selbst liegt: zu viele Waren, eine fehlerhafte Zeile oder mehr Stück, als die Hofperson
    // trägt oder auf den Wagen des Fuhrmanns passen.
    string PickIssue(IReadOnlyList<TownPick> pick,string issue,int units,bool cart=false)=>  // ↳ Reihenfolge wie in der Vorschau.
        pick.Count>Townships.Wares?$"Höchstens {Townships.Wares} Waren je {(cart?"Fuhre":"Gang")}.":issue!=""?issue:  // ↳ Zu viele Waren oder eine fehlerhafte Zeile.
        cart?(units>CarterLimit?$"Mehr als {CarterLimit} Stück passen nicht auf den Wagen.":""):  // ↳ Der Wagen trägt zwei Schubkarren (BP-012.07).
        units>LoadLimit?$"Mehr als {LoadLimit} Stück passen nicht {LoadWhere}.":"";  // ↳ Leer, wenn die Auswahl passt.
    // Grund, warum eine Auswahl für einen Ort nicht geht, ohne Tageszeit, laufende Arbeit oder schon erledigten Gang. Das Fenster
    // sperrt damit das Plus einer Ware, bevor die Auswahl ungültig würde.
    public string TownPickIssue(Tract t,IReadOnlyList<TownPick> pick,bool cart=false){  // ↳ Leer, wenn die Auswahl passt, mit cart für den Fuhrmann.
        if(TownIn(t) is not {} town)return "Hier liegt kein Dorf.";  // ↳ Kein Ort in diesem Gebiet.
        var lines=TownLines(town,pick,out string issue);return PickIssue(pick,issue,lines.Sum(l=>l.N),cart);  // ↳ Gleiche Rechnung wie die Vorschau.
    }  // ↳ Ende von TownPickIssue

    // Vorschau eines Gangs in den Ort eines Gebiets mit der gewählten Ware und den Mitbringseln. Sie ändert nichts am Hof.
    public TownQuote PreviewTown(Tract t,IReadOnlyList<TownPick> pick,IReadOnlyList<TownBuy>? buys=null){  // ↳ Gemeinsame Rechnung für Fenster, Start und Proben.
        buys??=[];var town=TownIn(t);var gate=Gate(t);  // ↳ Ohne Mitbringsel wie bisher, Ort und Ausgang am Hofrand.
        int minutes=town!=null&&gate is {} at?Townships.Minutes(town,at):0;  // ↳ Hin, dort und zurück.
        var order=new TaskOrder(Outskirts.Tool,gate??default,0,Townships.TradePrefix+t.Id,Units:minutes);  // ↳ Auftrag am Ausgang wie ein Streifzug, mit seiner Dauer.
        if(town==null)return new(order,"",[],0,0,0,"Hier liegt kein Dorf.");  // ↳ Kein Ort in diesem Gebiet.
        var lines=TownLines(town,pick,out string issue);var got=BuyLines(town,buys,out string missing);  // ↳ Posten, Mitbringsel und erster Fehler einer Zeile.
        int units=lines.Sum(l=>l.N);decimal spend=got.Sum(b=>b.Price);  // ↳ Stück im Korb und Preis der Mitbringsel.
        string problem=  // ↳ Erster zutreffender Sperrgrund.
            FarmClosed?"Der Hof ist aufgegeben.":  // ↳ Ohne Hof kein Handel.
            !TownKnown(town)?"Erkunde zuerst das Gebiet, in dem der Ort liegt.":  // ↳ Erst hingehen und umsehen.
            CarterWent(town)?CarterRun?.At==town.Id?$"{CarterSubject} bringt heute schon Ware nach {town.Name}. Morgen wieder.":  // ↳ Die Fuhre zählt als Lieferung des Tages (BP-012.07), unterwegs
                $"{CarterSubject} war heute schon in {town.Name}. Morgen wieder.":  // ↳ und nach der Rückkehr.
            TownToday(town)?$"Heute warst du schon in {town.Name}. Morgen wieder.":  // ↳ Ein Gang je Ort und Tag.
            pick.Count==0&&buys.Count==0?"Wähle mindestens eine Ware.":  // ↳ Leerer Korb, weder zum Verkaufen noch zum Mitbringen.
            PickIssue(pick,issue,units) is {Length:>0} bad?bad:  // ↳ Zu viele Waren, Fehler einer Zeile oder Traglast.
            BuyIssue(buys,got,missing,false) is {Length:>0} heavy?heavy:  // ↳ Mitbringsel: Zeile, Gebinderegal, Gewicht oder Rauminhalt (BP-012.08).
            gate==null?"Kein freier Weg zum Hofrand in dieser Richtung.":  // ↳ Der Rand ist in Richtung des Orts verbaut.
            F.Money<spend?$"Für die Mitbringsel fehlen {Euro.Show(spend-F.Money)}.":"";  // ↳ Bezahlt wird bei der Rückkehr, das Geld muss beim Aufbruch da sein.
        if(problem==""&&(Player.Jobs.Count!=0||Player.Next!=null))problem="Beende zuerst die laufende Arbeit.";  // ↳ Der Handelsgang ist ein eigener Gang.
        if(problem==""&&TrailWalk(gate!.Value) is var walk&&(walk<0||F.Minutes+walk+minutes/.8+.2>=TractDusk))  // ↳ Mit dem Weg zum Ausgang vor der Dämmerung zurück, mit Sturmlaterne bis 22 Uhr.
            problem=walk<0?"Kein freier Weg zum Hofrand in dieser Richtung.":TractDusk==Outskirts.Dusk?"Vor der Dämmerung um 21 Uhr reicht die Zeit nicht mehr.":  // ↳ Nennt den Grund.
                "Auch mit der Sturmlaterne reicht die Zeit bis 22 Uhr nicht mehr.";  // ↳ Mit Laterne eine Stunde später.
        return new(order,town.Name,[..lines],lines.Sum(l=>l.Value),lines.Sum(l=>l.Home),minutes,problem){Buys=[..got]};  // ↳ Angebot mit Summen und Mitbringseln.
    }  // ↳ Ende von PreviewTown
    // Bricht genau zum gezeigten Angebot auf. Die Ware bleibt bis zur Rückkehr im Lager und ist gebunden.
    public Result GoToTown(TownQuote plan){  // ↳ Wie Foray für die Orte des Umlands.
        if(Townships.FromKey(plan.Order.K) is not {} t)return No("Wähle ein Dorf.");  // ↳ Kein Handelsziel.
        var live=PreviewTown(t,[..plan.Lines.Select(l=>new TownPick(l.K,l.Q,l.N))],[..plan.Buys.Select(b=>new TownBuy(b.Shop,b.K,b.N))]);  // ↳ Angebot zum jetzigen Stand, mit denselben Mitbringseln.
        if(!live.Ok)return No(live.Problem);  // ↳ Inzwischen gesperrt.
        if(!live.Same(plan))return No("Das Angebot hat sich geändert. Prüfe Waren und Preise erneut.");  // ↳ Nur das gezeigte Angebot gilt.
        var lines=new List<TownLine>();  // ↳ Gebundene Stücke je Ware.
        foreach(var l in live.Lines){  // ↳ Je Posten die ältesten freien Stücke zuerst.
            var ids=Allocate(l.K,l.Q,l.N);  // ↳ Dieselbe Auswahl wie beim Verkauf am Markt.
            if(ids.Count!=l.N)return No($"Von {Content.Goods[l.K].Name} ist nicht mehr genug frei.");  // ↳ Kommt nach der Vorschau nicht vor.
            lines.Add(new(l.K,l.Q,ids));  // ↳ Merkt die Stücke.
        }  // ↳ Ende der Posten
        var book=S.Towns??=new(){Since=F.Day};  // ↳ Der erste Aufbruch legt das Buch an.
        book.Trip=new(){At=t.Id,Day=F.Day,Lines=lines,Buys=Agreed(live.Buys)};  // ↳ Ein abgebrochener früherer Gang wird ersetzt, Mitbringsel mit dem Preis von heute.
        Player.Jobs.Add(live.Order);Revision++;  // ↳ Die Hofperson geht zum Ausgang.
        string fetch=live.Fetch>0?$"mitbringen {live.Fetch} Stück für {Euro.Show(live.Spend)}":"";  // ↳ Mitbringsel in Worten.
        return Yes(live.Units==0?$"Gang nach {live.Town}   ·   {fetch}":$"Gang nach {live.Town}   ·   {live.Units} Stück für {Euro.Show(live.Total)}{(fetch!=""?"   ·   "+fetch:"")}");  // ↳ Bestätigt Ziel, Menge, Erlös und Mitbringsel.
    }  // ↳ Ende von GoToTown
    // Stücke einer Charge, die der laufende Handelsgang und die Fuhre des Tages binden. Aufruf aus Uncommitted.
    int TownUnits(int lot){  // ↳ Wie die Ladung eines Verkaufs.
        int n=0;  // ↳ Gebundene Stücke.
        if(TownRun is {} run)foreach(var line in run.Lines)foreach(int id in line.Lots)if(id==lot)n++;  // ↳ Im Korb der Hofperson.
        if(S.Towns?.Cart is {} cart)foreach(var line in cart.Lines)foreach(int id in line.Lots)if(id==lot)n++;  // ↳ Auf dem Wagen des Fuhrmanns (BP-012.07).
        return n;  // ↳ Gebundene Menge.
    }  // ↳ Ende von TownUnits
    // Abbruch: Die Ware ist wieder frei, verkauft wird nichts. Aufruf aus Halt.
    void DropTownRun(){if(S.Towns is {Trip:not null} book){book.Trip=null;Revision++;}}  // ↳ Das Buch selbst bleibt.
    // Um Mitternacht verdorbene Stücke fallen aus dem Korb, ein Gang ohne Auftrag wird verworfen. Aufruf aus PrepareMidnight.
    void PruneTownRun(HashSet<int> expired){  // ↳ Hält den Spielstand stimmig.
        if(S.Towns?.Trip is not {} run)return;  // ↳ Nichts unterwegs.
        if(TownRun==null){S.Towns.Trip=null;return;}  // ↳ Rest eines abgebrochenen Gangs.
        foreach(var line in run.Lines)line.Lots.RemoveAll(expired.Contains);  // ↳ Verdorbenes bindet nicht mehr.
        run.Lines.RemoveAll(l=>l.Lots.Count==0);  // ↳ Leere Posten entfallen.
    }  // ↳ Ende von PruneTownRun

    // Rückkehr vom Handelsgang: Verkauf buchen, Ware abgeben, Buch fortschreiben. Aufruf aus FinishForay.
    Result FinishTown(TaskOrder j,Tract t){  // ↳ Die Abrechnung geschieht mit den Preisen des Aufbruchtags.
        var book=S.Towns;var run=book?.Trip;  // ↳ Buch und Gang.
        if(book!=null)book.Trip=null;  // ↳ Der Gang endet hier in jedem Fall, gebundene Ware ist danach frei.
        if(book==null||run==null||run.At!=t.Id)return No("Kein Handelsgang offen.");  // ↳ Ohne Gang nichts abzurechnen.
        if(Player.At!=j.Goal)return No("Hofrand nicht erreicht.");  // ↳ Nur die eigene Figur am Ausgang.
        if(TownIn(t) is not {} town)return No("Hier liegt kein Dorf.");  // ↳ Kommt bei gültigem Stand nicht vor.
        if(run.Buys==null){  // ↳ Ohne Mitbringsel Abrechnung und Meldung wie bisher.
            var done=SettleTown(book,town,run.Lines,run.Day,false,out var only);  // ↳ Gemeinsame Abrechnung mit der Fuhre (BP-012.07).
            if(!done.Ok||only==null)return done;  // ↳ Verdorben oder nicht buchbar, Meldung wie bisher.
            return Yes($"{town.Name}   ·   {only.What}   ·   {Euro.Show(only.Total,true)}{Thanks(only)}");  // ↳ Rückmeldung für Tagebuch und Meldung.
        }  // ↳ Ende ohne Mitbringsel
        var parts=new List<string>();var sold=No("");TownSale? sale=null;  // ↳ Teilsätze der Meldung, Ergebnis und Verkauf, ohne Ware gilt nichts als verkauft.
        if(run.Lines.Count>0){  // ↳ Erst der Verkauf, sein Erlös kann die Mitbringsel bezahlen.
            sold=SettleTown(book,town,run.Lines,run.Day,false,out sale);  // ↳ Gemeinsame Abrechnung mit der Fuhre.
            parts.Add(sale!=null?$"{sale.What}   ·   {Euro.Show(sale.Total,true)}{Thanks(sale)}":Unprefixed(sold.Message,town));  // ↳ Verkauf oder Grund.
        }  // ↳ Ende des Verkaufs
        var bought=SettleBuys(book,town,run.Buys,run.Day,out var got);  // ↳ Gemeinsamer Einkauf mit der Fuhre (BP-012.08).
        parts.Add(got!=null?$"mitgebracht: {got.What}   ·   −{Euro.Show(got.Total)}{(bought.Message!=""?"   ·   "+bought.Message:"")}":bought.Message);  // ↳ Einkauf, liegen gebliebener Posten oder Grund.
        string text=$"{town.Name}   ·   {string.Join("   ·   ",parts)}";  // ↳ Eine Zeile für Tagebuch und Meldung.
        return sale!=null||got!=null||sold.Ok?Yes(text):No(text);  // ↳ Abgelehnt nur, wenn weder Verkauf noch Einkauf gebucht ist, verdorbene Ware zählt wie bisher als Rückkehr.
    }  // ↳ Ende von FinishTown
    // Dank mit Vornamen, wenn der Gang den Wunsch der Woche erfüllt hat.
    static string Thanks(TownSale sale)=>sale.Wish!=null?$"   ·   Wunsch von {sale.Wish.Person.Name.Split(' ')[0]} erfüllt":"";  // ↳ Für Gang und Fuhre.
    // Meldung ohne vorangestellten Ortsnamen, damit er in einer zusammengesetzten Zeile nicht doppelt steht.
    static string Unprefixed(string text,Township town)=>text.StartsWith(town.Name+"   ·   ",StringComparison.Ordinal)?text[(town.Name.Length+7)..]:text;  // ↳ Etwa „Die Ware ist unterwegs verdorben, nichts verkauft.“
    // Abrechnung einer Lieferung in einen Ort, für die Rückkehr der Hofperson und die Fuhre am Abend gleich: Verkauf mit den
    // Preisen des Liefertags buchen, Beleg schreiben, Ware abgeben, Buch fortschreiben und den Ort sich erinnern lassen.
    // Posten, deren Stücke nicht mehr vollständig da sind, fallen heraus. Ohne verkaufbaren Posten bleibt sale leer.
    Result SettleTown(TownBook book,Township town,List<TownLine> load,int day,bool cart,out TownSale? sale){  // ↳ Ein Buchungsweg für beide Lieferarten.
        sale=null;  // ↳ Noch nichts verkauft.
        var lines=new List<(TownLine Line,int N)>();  // ↳ Posten, deren Stücke noch vollständig da sind.
        foreach(var line in load){  // ↳ Jede mitgenommene Ware.
            bool whole=line.Lots.Count>0&&line.Lots.GroupBy(x=>x).All(g=>FindLot(g.Key) is {} l&&l.K==line.K&&l.Q==line.Q&&l.Store==0&&l.N>=g.Count());  // ↳ Charge da, gleiche Ware, genug Stück.
            if(whole)lines.Add((line,line.Lots.Count));  // ↳ Kommt zum Verkauf.
        }  // ↳ Ende der Posten
        if(lines.Count==0)return Yes($"{town.Name}   ·   Die Ware ist unterwegs verdorben, nichts verkauft.");  // ↳ Nur nach einer Nacht unterwegs möglich.
        var (values,_,wish)=TownPrices(town,[..lines.Select(x=>(x.Line.K,x.Line.Q,x.N))],day);  // ↳ Dieselbe Rechnung wie in der Vorschau, mit den Preisen und dem Wunsch des Liefertags.
        decimal total=values.Sum();int units=lines.Sum(x=>x.N);var used=new Dictionary<string,int>();  // ↳ Summen und Stück je Gruppe.
        foreach(var (line,n) in lines){string g=Townships.Group(line.K)!;used[g]=used.GetValueOrDefault(g)+n;}  // ↳ Für die Nachwirkung.
        if(!Game.CanCreditSale(total,units))return No("Der Erlös lässt sich heute nicht mehr buchen.");  // ↳ Wie bei jedem Verkauf vor der ersten Buchung.
        for(int i=0;i<lines.Count;i++){var (line,n)=lines[i];var r=Game.BookSale(line.K,line.Q,n,values[i],regional:false);if(!r.Ok)return r;}  // ↳ Gemeinsamer Buchungsweg, ohne den Talmarkt zu füllen.
        var items=lines.SelectMany(x=>x.Line.Lots.GroupBy(id=>id).Select(g=>(FindLot(g.Key)!,g.Count()))).ToArray();  // ↳ Je Charge die Stückzahl.
        var kept=items.Select(x=>(x.Item1.K,x.Item1.Q,x.Item2,x.Item1.Until)).ToArray();  // ↳ Ware, Güte, Stück und Frist je Charge für das Gedächtnis des Orts, bevor die Chargen abgehen.
        Receipt(town.Town?"Kleinstadt":"Nachbardorf",0,0,0,total,items);  // ↳ Beleg, Warenkosten und Hofchronik vor dem Abgang der Chargen.
        Consume([..lines.SelectMany(x=>x.Line.Lots)]);  // ↳ Die Stücke verlassen das Lager.
        var sold=new Dictionary<string,int>();  // ↳ Nachwirkung je Gruppe ab dem Liefertag.
        foreach(string g in town.Groups){int n=TownSold(town,g,day)+used.GetValueOrDefault(g);if(n>0)sold[g]=n;}  // ↳ Alter Rest und neuer Verkauf.
        int before=book.Visits.TryGetValue(town.Id,out var known)?known.Last:0;  // ↳ Tag des vorigen Verkaufs dort, 0 beim ersten.
        if(!book.Visits.TryGetValue(town.Id,out var visit))book.Visits[town.Id]=visit=new(){First=day};  // ↳ Erster Verkauf in diesem Ort.
        visit.Sold=sold;visit.Last=day;visit.Trips++;visit.Revenue+=total;book.Trips++;book.Revenue+=total;Revision++;  // ↳ Buch fortschreiben.
        if(cart)book.Carts++;  // ↳ Fuhren zählen zusätzlich für sich.
        if(wish!=null)visit.Granted.Add(wish.Week);  // ↳ Wunsch der Woche erfüllt, in dieser Woche bringt er nichts mehr.
        MemorizeTown(town,day,before,wish!=null,kept);  // ↳ Der Ort merkt sich die Lieferung, wirksam ab morgen (BP-012.06).
        string what=string.Join(", ",lines.Select(x=>$"{x.N} × {Content.Goods[x.Line.K].Name}"));  // ↳ Was verkauft wurde.
        sale=new(total,units,what,wish,lines.Where(x=>x.Line.Q==2).Sum(x=>x.N));return Yes("");  // ↳ Ergebnis für die Meldung.
    }  // ↳ Ende von SettleTown
    // Ladeprüfung eines laufenden Handelsgangs: Form des Auftrags, Ort und passendes Buch.
    bool ValidTownOrder(TaskOrder j)=>Townships.FromKey(j.K) is {} t&&TownIn(t)!=null&&S.Towns?.Trip?.At==t.Id&&Rim(j.Goal);  // ↳ Form prüft ValidForay.
    // Dauer eines Handelsgangs ab seinem Ausgang in Spielminuten, 0 bei jedem anderen Auftrag.
    int TownMinutes(TaskOrder j)=>Townships.FromKey(j.K) is {} t&&TownIn(t) is {} town?Townships.Minutes(town,j.Goal):0;  // ↳ Für ValidForay.

    // Ladeprüfung des Buchs: bekannte Orte, Tage, Gänge und Erlöse in ihren Grenzen, Nachwirkung höchstens ein Tagesbedarf,
    // ein laufender Gang nur mit seinem Auftrag und mit Stücken, die es gibt und die sonst niemand bindet.
    internal bool ValidTowns(){  // ↳ Aufruf aus SnapshotRules.
        var job=Player.Jobs.FirstOrDefault();bool trading=job!=null&&job.Tool==Outskirts.Tool&&Townships.FromKey(job.K)!=null;  // ↳ Läuft ein Handelsgang?
        if(S.Towns is not {} b)return !trading;  // ↳ Kein Gang ohne Buch.
        var f=F;int trips=0;decimal revenue=0;  // ↳ Summen über die Orte.
        if(b.Since<1||b.Since>f.Day||b.Trips<0||b.Revenue<0||!Euro.Valid(b.Revenue))return false;  // ↳ Tag und Summen in ihren Grenzen.
        foreach(var (id,v) in b.Visits){  // ↳ Jeder besuchte Ort.
            if(Tract.Parse(id) is not {} t||t.Id!=id||TownIn(t) is not {} town||!TownKnown(town))return false;  // ↳ Nur erkundete Orte.
            if(v.First<b.Since||v.Last<v.First||v.Last>f.Day||v.Trips<1||v.Trips>v.Last-v.First+1||v.Revenue<=0||!Euro.Valid(v.Revenue))return false;  // ↳ Ein Gang je Tag.
            if(v.Sold.Any(s=>!town.Groups.Contains(s.Key)||s.Value<1||s.Value>town.Appetite(s.Key,true)))return false;  // ↳ Nachwirkung höchstens ein Tagesbedarf.
            if(v.Granted is null||v.Granted.Count>v.Trips||v.Granted.Distinct().Count()!=v.Granted.Count||  // ↳ Je Woche höchstens ein erfüllter Wunsch, nie mehr als Gänge.
                v.Granted.Any(w=>w<TownWishes.Week(v.First)||w>TownWishes.Week(v.Last)||TownWishes.For(S.Seed,town,w)==null))return false;  // ↳ Nur Wochen mit Besuch und einem Wunsch.
            trips+=v.Trips;revenue+=v.Revenue;  // ↳ Summen.
        }  // ↳ Ende der Orte
        if(trips!=b.Trips||revenue!=b.Revenue)return false;  // ↳ Summen stimmen.
        if(!ValidCarter(b)||!ValidHauls(b))return false;  // ↳ Fuhre des Tages und ihre Zähler (BP-012.07, TownCarter.cs), Einkäufe je Ort (BP-012.08).
        if(b.Trip is not {} run)return !trading;  // ↳ Kein Auftrag ohne Gang.
        if(Tract.Parse(run.At) is not {} at||at.Id!=run.At||TownIn(at) is not {} place||!TownKnown(place)||run.Day<b.Since||run.Day>f.Day||run.Lines.Count>Townships.Wares||!ValidBuys(place,run.Buys,false))return false;  // ↳ Ziel und Tag, Mitbringsel nur aus diesem Ort (BP-012.08).
        if(TownRun!=run)return !trading;  // ↳ Ohne seinen Auftrag bindet der Gang nichts mehr und wird beim nächsten Aufbruch ersetzt.
        if(run.Day<f.Day-1||run.Lines.DistinctBy(l=>(l.K,l.Q)).Count()!=run.Lines.Count)return false;  // ↳ Höchstens eine Nacht unterwegs, jede Ware einmal.
        int units=0;  // ↳ Stück im Korb.
        foreach(var line in run.Lines){  // ↳ Jede mitgenommene Ware.
            if(line.Lots is not {Count:>=1}||line.Q is <0 or >2||Townships.Group(line.K) is not {} g||place.Factor(g,false)==0)return false;  // ↳ Ware, Güte und Abnehmer.
            foreach(var part in line.Lots.GroupBy(x=>x))  // ↳ Jede Charge.
                if(FindLot(part.Key) is not {} l||l.K!=line.K||l.Q!=line.Q||l.Store!=0||part.Count()>l.N||Uncommitted(l)<0)return false;  // ↳ Charge da und nicht doppelt gebunden.
            units+=line.Lots.Count;  // ↳ Zählt mit.
        }  // ↳ Ende der Posten
        if(b.Hauls?.GetValueOrDefault(run.At)?.Last==run.Day)return false;  // ↳ Am Aufbruchtag schon dort eingekauft, kein zweiter Gang.
        return units<=BarrowLimit;  // ↳ Mehr trägt niemand.
    }  // ↳ Ende von ValidTowns

    // Was die Leute im eigenen Dorf über die Kleinstadt wissen: Name, Richtung und ungefähre Entfernung in Gebieten.
    public (string Name,string Way,int Ring)? CityHint(){  // ↳ Für die Karte, solange die Stadt noch im Nebel liegt.
        if(Townships.CityAt(S.Seed) is not {} c||TownIn(c) is not {} city)return null;  // ↳ Ohne Stadt kein Hinweis.
        return (city.Name,Townships.Direction(c),c.Ring);  // ↳ Etwa „Altenmarkt, nordöstlich, 8“.
    }  // ↳ Ende von CityHint
}  // ↳ Ende von Valley
