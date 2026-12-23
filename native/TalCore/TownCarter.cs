using System.Text.Json.Serialization;  // ↳ Rückfracht nur im Spielstand, wenn es eine gibt (BP-012.08).
using Bloom;  // ↳ Ergebnisse und Euro des Spielkerns.
using static Bloom.Result;  // ↳ Kurzform für Yes und No.
namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// BP-012.07 · Der Fuhrmann bringt Ware in die Orte. Statt selbst zu gehen, gibt der Hof bis zu drei Waren mit höchstens
// 48 Stück dem Fuhrmann des Tals mit, also zwei Schubkarren voll. Er fährt sofort vom Haus über die Landstraße in einen
// erkundeten Ort, braucht dafür genau so lange wie ein Gang zu Fuß und muss vor der Dämmerung um 21 Uhr zurück sein.
// Er fährt einmal am Tag und sonntags gar nicht. Den Fuhrlohn zahlt der Hof bei der Abfahrt: 4,50 € je Stunde unterwegs,
// gerechnet wie ein Schichtlohn, und 0,20 € je Stück für Auf- und Abladen. Die Ware bleibt bis zur Rückkehr im Haus
// gebunden. Kommt er zurück, rechnet SettleTown mit den Preisen des Abfahrtstags ab, genau wie nach einem Gang zu Fuß,
// mit Wunsch der Woche und Gedächtnis des Orts. Die Fuhre zählt als Lieferung des Tages in diesen Ort, die Hofperson
// kann am selben Tag selbst in einen anderen Ort gehen. Nach der Rückkehr erzählt der Fuhrmann in der Hofpost einen Satz
// aus Fuhrmann.psv, der zur Fahrt passt. Seit BP-012.08 (TownGoods.cs) bringt er als Rückfracht Mitbringsel aus den Läden
// mit, bis zu zwei Schubkarren voll. Dafür nimmt er denselben Stücklohn, bezahlt wird der Einkauf bei der Rückkehr. Er
// fährt dann auch ohne Ware nur zum Einkaufen.

// Die Fuhre des Tages: Ziel, Abfahrt und Rückkehr, Fuhrlohn und die mitgegebenen Stücke. Fehlt, solange niemand fährt.
public sealed class TownCart  // ↳ Hält die Ware bis zur Rückkehr fest.
{  // ↳ Beginn von TownCart
    public string At="";  // ↳ Gebiet des Orts, „x,z“.
    public int Day,Leave,Back;  // ↳ Tag der Fahrt, Abfahrt und Rückkehr in Spielminuten.
    public decimal Fee;  // ↳ Bei der Abfahrt bezahlter Fuhrlohn.
    public List<TownLine> Lines=[];  // ↳ Mitgegebene Stücke je Ware und Güte, leer bei einer Fahrt nur zum Einkaufen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<TownPurchase>? Buys;  // ↳ Rückfracht mit dem Preis des Abfahrtstags (BP-012.08), fehlt ohne Einkauf.
}  // ↳ Ende von TownCart
// Angebot einer Fuhre: Ort, Posten, Erlös dort und am Talmarkt, Fuhrlohn, Dauer, Rückkehr und erster Sperrgrund.
public sealed record TownCartQuote(string At,string Town,TownOffer[] Lines,decimal Total,decimal Home,decimal Fee,int Minutes,int Back,string Problem)  // ↳ Wie das Angebot eines Gangs.
{  // ↳ Beginn von TownCartQuote
    public bool Ok=>Problem=="";  // ↳ Ohne Sperrgrund kann der Wagen fahren.
    public int Units=>Lines.Sum(l=>l.N);  // ↳ Stück auf dem Wagen.
    public int Wished=>Lines.Sum(l=>l.Wish);  // ↳ Stück, die den Wunsch der Woche erfüllen, sonst 0.
    public decimal Net=>Total-Fee;  // ↳ Was nach dem Fuhrlohn bleibt.
    public TownBuyLine[] Buys{get;init;}=[];  // ↳ Rückfracht mit Preis im Ort und im Fachmarkt (BP-012.08), leer ohne Einkauf.
    public decimal Spend=>Buys.Sum(b=>b.Price);  // ↳ Was die Rückfracht bei der Rückkehr kostet.
    public int Fetch=>Buys.Sum(b=>b.N);  // ↳ Stück der Rückfracht.
    // Gleiches Angebot, auch in den Posten und der Rückfracht. Die Rückkehr folgt der Uhr und zählt nicht, die Dämmerung prüft die Abfahrt.
    public bool Same(TownCartQuote o)=>At==o.At&&Town==o.Town&&Total==o.Total&&Home==o.Home&&Fee==o.Fee&&Minutes==o.Minutes&&Problem==o.Problem&&Lines.SequenceEqual(o.Lines)&&Buys.SequenceEqual(o.Buys);  // ↳ Vergleicht auch die Posten.
}  // ↳ Ende von TownCartQuote

// Sätze des Fuhrmanns je Anlass aus Fuhrmann.psv.
public static class CarterCatalog  // ↳ Liest und prüft die Tabelle einmal beim ersten Zugriff.
{  // ↳ Beginn von CarterCatalog
    // Anlässe in der Reihenfolge des Vorrangs. Der erste zutreffende spricht.
    public static readonly string[] Occasions=["wunsch","markttag","premium","beliebt","kuehl","stadt","voll","regen","schnee","nebel","gut"];  // ↳ Genau die Anlässe der Tabelle.
    public const int Variants=4,MaxLength=100;  // ↳ Mindestens vier Sätze je Anlass, jeder höchstens 100 Zeichen vor dem Einsetzen.
    public static readonly IReadOnlyDictionary<string,string[]> Sayings=Read();  // ↳ Sätze je Anlass in der Reihenfolge der Tabelle.
    static IReadOnlyDictionary<string,string[]> Read(){  // ↳ Liest die eingebettete Tabelle.
        using var stream=typeof(CarterCatalog).Assembly.GetManifestResourceStream("Fuhrmann.psv")!;  // ↳ Die Tabelle ist als Ressource im Kern eingebettet.
        using var file=new StreamReader(stream);  // ↳ Liest zeilenweise.
        var lists=Occasions.ToDictionary(o=>o,_=>new List<string>(),StringComparer.Ordinal);  // ↳ Je Anlass eine leere Liste.
        while(file.ReadLine() is {} raw){  // ↳ Geht jede Zeile durch.
            string line=raw.Trim();  // ↳ Entfernt Leerraum am Rand.
            if(line.Length==0||line[0]=='#')continue;  // ↳ Überspringt Leerzeilen und Erläuterungen.
            var a=line.Split('|');  // ↳ Zerlegt die Zeile in ihre Felder.
            if(a.Length!=2||a.Any(string.IsNullOrWhiteSpace))throw Bad("unvollständige Zeile",line);  // ↳ Genau zwei gefüllte Felder.
            if(!lists.TryGetValue(a[0],out var list))throw Bad("unbekannter Anlass",line);  // ↳ Nur die Anlässe oben.
            if(!Fits(a[0],a[1]))throw Bad("Satz",line);  // ↳ Länge, Zeichen und Platzhalter.
            if(list.Contains(a[1]))throw Bad("doppelter Satz",line);  // ↳ Jeder Satz einmal.
            list.Add(a[1]);  // ↳ Hinten an seinen Anlass.
        }  // ↳ Ende der Zeilen
        foreach(var (occasion,list) in lists)if(list.Count<Variants)throw Bad("zu wenige Sätze",occasion);  // ↳ Genug Abwechslung je Anlass.
        return lists.ToDictionary(p=>p.Key,p=>p.Value.ToArray(),StringComparer.Ordinal);  // ↳ Feste Reihenfolge.
    }  // ↳ Ende von Read
    // Ein Satz passt, wenn er nur die erlaubten Platzhalter seines Anlasses nutzt und „{ware}“ in Anführungszeichen steht.
    static bool Fits(string occasion,string s){  // ↳ Gleiche Regeln für jeden Satz.
        string rest=s.Replace("{ort}","",StringComparison.Ordinal).Replace("„{ware}“","",StringComparison.Ordinal).Replace("{person}","",StringComparison.Ordinal);  // ↳ Ohne die erlaubten Platzhalter.
        bool ware=s.Contains("{ware}",StringComparison.Ordinal),person=s.Contains("{person}",StringComparison.Ordinal);  // ↳ Welche Platzhalter vorkommen.
        return s.Length is >=12 and <=MaxLength&&!rest.Contains('{')&&!rest.Contains('}')&&!s.Contains('·')&&!s.Any(char.IsControl)&&  // ↳ Länge, keine fremden Platzhalter, kein Trenner.
            (!ware||occasion is "markttag" or "premium" or "gut")&&(!person||occasion=="wunsch");  // ↳ Ware und Person nur bei ihren Anlässen.
    }  // ↳ Ende von Fits
    static InvalidDataException Bad(string what,string line)=>new($"Fuhrmann · {what}: {line}");  // ↳ Eine fehlerhafte Tabelle bricht den Start ab.
}  // ↳ Ende von CarterCatalog

public sealed partial class Valley  // ↳ Erweitert das Tal um den Fuhrmann.
{  // ↳ Beginn von Valley
    public const int CarterLimit=48,CarterFull=40,CarterSunday=6;  // ↳ Stück je Fuhre, ab wann der Wagen als voll gilt, Sonntag als Wochentag.
    public const decimal CarterRate=4.50m,CarterPiece=.20m;  // ↳ Fuhrlohn je Stunde unterwegs und je Stück.
    public const string CarterAccount="Fuhrlohn";  // ↳ Eigene Zeile der laufenden Kosten in der Betriebsrechnung.
    // Weg der Meldungen nach einer Fuhre. Die Hofpost zeigt sie mit Titel vor „ · “ und führt zur Landkarte, nicht ins Erkunden.
    public const string CarterPath="fuhre";  // ↳ Kein Eintrag im Wegweiser, die Karte der Hofpost hat dafür eine eigene Form.
    // Fuhrmann oder Fuhrfrau des Tals, fest je Startwert.
    public Townsfolk Carter=>Townships.Carter(S.Seed);  // ↳ Für Ansicht, Meldung und Probe.
    // „der Fuhrmann“ oder „die Fuhrfrau“ für Sperrgründe, passend zur Person des Startwerts, am Satzanfang großgeschrieben.
    public string CarterThe=>Carter.Job=="Fuhrfrau"?"die Fuhrfrau":"der Fuhrmann";  // ↳ Mitten im Satz.
    public string CarterSubject=>char.ToUpperInvariant(CarterThe[0])+CarterThe[1..];  // ↳ Am Satzanfang.
    // Fuhrlohn einer Fahrt: Stunden wie ein Schichtlohn auf den Cent gerundet, dazu jedes Stück.
    public static decimal CarterFee(int minutes,int units)=>ShiftWage(CarterRate,minutes)+CarterPiece*units;  // ↳ Gleiche Rechnung für Vorschau, Abfahrt und Prüfung.
    // Laufende Fuhre oder null.
    public TownCart? CarterRun=>S.Towns?.Cart;  // ↳ Nur bis zur Rückkehr.
    // Ist der Fuhrmann heute schon gefahren, auch wenn er schon zurück ist?
    public bool CarterToday=>S.Towns?.CartDay==F.Day;  // ↳ Einmal am Tag.
    // Ungelesene Meldung der heutigen Rückkehr für die Karte der Hofpost, sonst null. Nur nach einer Fahrt heute wird gesucht.
    public Bulletin? CarterNews=>CarterToday&&CarterRun==null?Notices.FirstOrDefault(n=>n.Path==CarterPath&&n.Day==F.Day&&!n.Read):null;  // ↳ Der Client zeigt sie einmal als Karte.
    // Fährt oder fuhr der Fuhrmann heute in diesen Ort? Dann ist dort heute keine Lieferung mehr möglich.
    public bool CarterWent(Township town)=>CarterToday&&S.Towns!.CartTo==town.Id;  // ↳ Unterwegs und nach der Rückkehr.

    // Vorschau einer Fuhre in den Ort eines Gebiets mit der gewählten Ware und der Rückfracht. Sie ändert nichts am Hof.
    public TownCartQuote PreviewCarter(Tract t,IReadOnlyList<TownPick> pick,IReadOnlyList<TownBuy>? buys=null){  // ↳ Gemeinsame Rechnung für Fenster, Abfahrt und Proben.
        buys??=[];var town=TownIn(t);var gate=Gate(t);  // ↳ Ohne Rückfracht wie bisher, Ort und Ausgang am Hofrand in seiner Richtung.
        int minutes=town!=null&&gate is {} at?Townships.Minutes(town,at):0;  // ↳ Hin, dort und zurück wie zu Fuß.
        int leave=(int)Math.Floor(F.Minutes+1e-8),back=leave+minutes;  // ↳ Abfahrt in der laufenden Minute, Rückkehr danach.
        if(town==null)return new(t.Id,"",[],0,0,0,0,0,"Hier liegt kein Dorf.");  // ↳ Kein Ort in diesem Gebiet.
        var lines=TownLines(town,pick,out string issue);int units=lines.Sum(l=>l.N);  // ↳ Dieselben Posten wie beim Gang.
        var got=BuyLines(town,buys,out string missing);int fetch=got.Sum(b=>b.N);decimal spend=got.Sum(b=>b.Price);  // ↳ Rückfracht wie beim Gang.
        decimal fee=CarterFee(minutes,units+fetch);  // ↳ Fuhrlohn für genau diese Ladung, die Rückfracht zählt je Stück mit.
        string problem=  // ↳ Erster zutreffender Sperrgrund.
            FarmClosed?"Der Hof ist aufgegeben.":  // ↳ Ohne Hof kein Handel.
            !TownKnown(town)?"Erkunde zuerst das Gebiet, in dem der Ort liegt.":  // ↳ Er fährt nur, wohin der Hof den Weg kennt.
            Weekday(F.Day)==CarterSunday?$"Sonntags fährt {CarterThe} nicht.":  // ↳ Ruhetag.
            CarterRun is {} run?$"{CarterSubject} ist schon mit Ware nach {TownName(run.At)} unterwegs.":  // ↳ Ein Wagen.
            CarterToday?$"{CarterSubject} ist heute schon gefahren. Morgen wieder.":  // ↳ Einmal am Tag.
            TownRun?.At==town.Id?$"Du bist schon mit Ware auf dem Weg nach {town.Name}.":  // ↳ Nicht zweimal in denselben Ort.
            TownToday(town)?$"Heute warst du schon in {town.Name}. Morgen wieder.":  // ↳ Eine Lieferung je Ort und Tag.
            pick.Count==0&&buys.Count==0?"Wähle mindestens eine Ware.":  // ↳ Leerer Wagen, weder hin noch zurück.
            PickIssue(pick,issue,units,cart:true) is {Length:>0} bad?bad:  // ↳ Zu viele Waren, Fehler einer Zeile oder voller Wagen.
            BuyIssue(buys,got,missing,true) is {Length:>0} heavy?heavy:  // ↳ Rückfracht: Zeile, Gebinderegal, Gewicht oder Rauminhalt (BP-012.08).
            gate==null?"Kein freier Weg zum Hofrand in dieser Richtung.":  // ↳ Der Rand ist in Richtung des Orts verbaut.
            back>Outskirts.Dusk?$"{CarterSubject} wäre erst {(back<24*60?$"um {Clock(back)} Uhr":"nach Mitternacht")} zurück, nach der Dämmerung um 21 Uhr.":  // ↳ Zurück vor der Dämmerung, kurz genug für eine Zeile der Dorfansicht, ohne Uhrzeit über 24 Uhr.
            F.Money<fee+spend?(spend>0?$"Für Fuhrlohn und Mitbringsel fehlen {Euro.Show(fee+spend-F.Money)}.":$"Für den Fuhrlohn fehlen {Euro.Show(fee-F.Money)}."):"";  // ↳ Der Lohn wird bei der Abfahrt bezahlt, die Rückfracht bei der Rückkehr.
        return new(t.Id,town.Name,[..lines],lines.Sum(l=>l.Value),lines.Sum(l=>l.Home),fee,minutes,back,problem){Buys=[..got]};  // ↳ Angebot mit Summen und Rückfracht.
    }  // ↳ Ende von PreviewCarter
    // Name des Orts zu einem Gebiet im Spielstand, sonst das Gebiet selbst.
    string TownName(string at)=>Tract.Parse(at) is {} t&&TownIn(t) is {} town?town.Name:at;  // ↳ Für Meldungen.
    // Schickt den Fuhrmann genau zum gezeigten Angebot los: Fuhrlohn bezahlen, Stücke binden, Rückkehr merken.
    public Result SendCarter(TownCartQuote plan){  // ↳ Wie GoToTown, nur ohne Weg der Hofperson.
        if(Tract.Parse(plan.At) is not {} t||t.Id!=plan.At)return No("Wähle ein Dorf.");  // ↳ Kein Handelsziel.
        var live=PreviewCarter(t,[..plan.Lines.Select(l=>new TownPick(l.K,l.Q,l.N))],[..plan.Buys.Select(b=>new TownBuy(b.Shop,b.K,b.N))]);  // ↳ Angebot zum jetzigen Stand, mit derselben Rückfracht.
        if(!live.Ok)return No(live.Problem);  // ↳ Inzwischen gesperrt.
        if(!live.Same(plan))return No("Das Angebot hat sich geändert. Prüfe Waren und Preise erneut.");  // ↳ Nur das gezeigte Angebot gilt.
        var lines=new List<TownLine>();  // ↳ Gebundene Stücke je Ware.
        foreach(var l in live.Lines){  // ↳ Je Posten die ältesten freien Stücke zuerst.
            var ids=Allocate(l.K,l.Q,l.N);  // ↳ Dieselbe Auswahl wie beim Gang und am Markt.
            if(ids.Count!=l.N)return No($"Von {Content.Goods[l.K].Name} ist nicht mehr genug frei.");  // ↳ Kommt nach der Vorschau nicht vor.
            lines.Add(new(l.K,l.Q,ids));  // ↳ Merkt die Stücke.
        }  // ↳ Ende der Posten
        Pay(CarterAccount,live.Fee);  // ↳ Fuhrlohn vorab, die Vorschau hat die Kasse geprüft.
        var book=S.Towns??=new(){Since=F.Day};  // ↳ Die erste Lieferung legt das Buch an.
        book.Cart=new(){At=t.Id,Day=F.Day,Leave=live.Back-live.Minutes,Back=live.Back,Fee=live.Fee,Lines=lines,Buys=Agreed(live.Buys)};book.CartDay=F.Day;book.CartTo=t.Id;Revision++;  // ↳ Die Fuhre bindet ab jetzt, der Ort bleibt für heute belegt, die Rückfracht hat den Preis von heute.
        string load=live.Units>0?$"   ·   {live.Units} Stück für {Euro.Show(live.Total)}":"";string fetch=live.Fetch>0?$"   ·   bringt {live.Fetch} Stück für {Euro.Show(live.Spend)} mit":"";  // ↳ Hinfahrt und Rückfracht in Worten.
        return Yes($"{Carter.Job} {First(Carter)} fährt nach {live.Town}{load}{fetch}   ·   zurück gegen {Clock(live.Back)} Uhr");  // ↳ Bestätigt Ziel, Menge, Erlös, Rückfracht und Rückkehr.
    }  // ↳ Ende von SendCarter
    static string First(Townsfolk p)=>p.Name.Split(' ')[0];  // ↳ Vorname für Meldungen.

    // Rückkehr zur angekündigten Zeit. Aufruf aus Advance nach jedem Teilschritt der Uhr.
    void CarterReturn(){  // ↳ Prüft nur, ob die Uhr die Rückkehr erreicht hat.
        if(CarterRun is not {} cart||F.Minutes+1e-8<cart.Back)return;  // ↳ Noch unterwegs oder keine Fuhre.
        if(SettleCarter().Ok)ReviewHonours();  // ↳ Wie nach jeder erfolgreichen Arbeit zählt der Erlös gleich für Auszeichnungen.
    }  // ↳ Ende von CarterReturn
    // Spätestens zum Abschluss des Tages ist der Fuhrmann zurück, etwa wenn der Tag früher endet. Aufruf aus CloseDate.
    void CarterAtDusk(){if(CarterRun!=null)SettleCarter();}  // ↳ Vor der Wertung des Tages, damit der Erlös in dessen Bücher kommt.
    // Abrechnung der Fuhre über denselben Weg wie die Rückkehr vom Gang, dann Meldung und Satz des Fuhrmanns.
    Result SettleCarter(){  // ↳ Die Fuhre endet hier in jedem Fall, die Ware ist danach frei oder verkauft.
        var book=S.Towns!;var cart=book.Cart!;book.Cart=null;Revision++;  // ↳ Kein zweites Abrechnen derselben Fuhre.
        if(Tract.Parse(cart.At) is not {} t||TownIn(t) is not {} town)return No("Hier liegt kein Dorf.");  // ↳ Kommt bei gültigem Stand nicht vor.
        if(cart.Buys!=null)return SettleFreight(book,town,cart);  // ↳ Mit Rückfracht eigene Meldung (BP-012.08), ohne alles wie bisher.
        var done=SettleTown(book,town,cart.Lines,cart.Day,true,out var sale);  // ↳ Gemeinsame Abrechnung mit dem Gang zu Fuß.
        string who=$"{Carter.Job} {First(Carter)}";  // ↳ Etwa „Fuhrmann Otto“.
        if(!done.Ok||sale==null){  // ↳ Nichts verkauft, die Ware liegt wieder frei im Haus.
            string why=done.Ok?"Die Ware ist unterwegs verdorben, nichts verkauft.":$"{done.Message} Die Ware liegt wieder frei im Haus.";  // ↳ Grund in Worten.
            Say($"{who} ist aus {town.Name} zurück   ·   {why}",true);AddNotice($"{who} ist zurück · {town.Name}: {why}",BulletinKind.Warning,0,CarterPath);  // ↳ Meldung mit Titel und Weg zur Landkarte.
            return done.Ok?No(why):done;  // ↳ Kein Erlös.
        }  // ↳ Ende ohne Verkauf
        string thanks=sale.Wish!=null?$"   ·   Wunsch von {First(sale.Wish.Person)} erfüllt":"";  // ↳ Dank mit Vornamen wie beim Gang.
        Say($"{who} ist aus {town.Name} zurück   ·   {sale.What}   ·   {Euro.Show(sale.Total,true)}{thanks}",true);  // ↳ Zeile wie nach dem Gang, mit Eintrag im Tagebuch.
        string saying=CarterSaying(town,sale,cart.Day,cart.Lines).Replace('„','‚').Replace('“','‘');  // ↳ Innere Anführungszeichen einfach.
        AddNotice($"{who} ist zurück · {sale.Units} Stück in {town.Name} verkauft für {Euro.Show(sale.Total,true)}. „{saying}“",BulletinKind.Market,0,CarterPath);  // ↳ Hofpost mit Titel, Menge, Erlös und Satz, die Waren einzeln stehen im Tagebuch.
        return Yes("");  // ↳ Verkauft.
    }  // ↳ Ende von SettleCarter
    // Rückkehr einer Fuhre mit Rückfracht (BP-012.08): erst der Verkauf, falls Ware mitfuhr, sein Erlös kann die
    // Mitbringsel bezahlen. Dann der Einkauf über denselben Weg wie beim Gang. Tagebuch und Hofpost nennen beides.
    Result SettleFreight(TownBook book,Township town,TownCart cart){  // ↳ Aufruf aus SettleCarter.
        string who=$"{Carter.Job} {First(Carter)}";TownSale? sale=null;var parts=new List<string>();  // ↳ Name, Verkauf und Teilsätze.
        if(cart.Lines.Count>0){  // ↳ Hinfahrt mit Ware.
            var sold=SettleTown(book,town,cart.Lines,cart.Day,true,out sale);  // ↳ Gemeinsame Abrechnung mit dem Gang zu Fuß.
            parts.Add(sale!=null?$"{sale.What}   ·   {Euro.Show(sale.Total,true)}{Thanks(sale)}":sold.Ok?"Die Ware ist unterwegs verdorben, nichts verkauft.":$"{sold.Message} Die Ware liegt wieder frei im Haus.");  // ↳ Verkauf oder Grund.
        }  // ↳ Ende des Verkaufs
        var bought=SettleBuys(book,town,cart.Buys,cart.Day,out var got);  // ↳ Gemeinsamer Einkauf mit dem Gang (TownGoods.cs).
        parts.Add(FetchedLine(bought,got,cart.Lines.Count==0,false));  // ↳ Rückfracht, liegen gebliebener Posten oder Grund, nach Ware zum Verkauf in Kurzform ohne den Posten, den nennt die Karte.
        Say($"{who} ist aus {town.Name} zurück   ·   {string.Join("   ·   ",parts)}",true);  // ↳ Zeile wie nach dem Gang, mit Eintrag im Tagebuch.
        string left=bought.Message!=""?" "+bought.Message:"";  // ↳ Was im Laden blieb und warum.
        if(sale!=null){  // ↳ Verkauft, mit oder ohne Rückfracht.
            string saying=CarterSaying(town,sale,cart.Day,cart.Lines).Replace('„','‚').Replace('“','‘');  // ↳ Innere Anführungszeichen einfach.
            string with=got!=null?$", {got.Units} Stück mitgebracht für {Euro.Show(got.Total)}":"";  // ↳ Rückfracht in Kürze, die Waren stehen im Tagebuch.
            AddNotice($"{who} ist zurück · {sale.Units} Stück in {town.Name} verkauft für {Euro.Show(sale.Total,true)}{with}.{left} „{saying}“",BulletinKind.Market,0,CarterPath);  // ↳ Hofpost wie nach einer Fuhre ohne Rückfracht, dazu ein liegen gebliebener Posten oder der Grund für den ausgefallenen Einkauf.
            return Yes("");  // ↳ Verkauft.
        }  // ↳ Ende mit Verkauf
        string why=cart.Lines.Count>0?" "+parts[0]:"";  // ↳ Grund, warum die Ware nicht verkauft wurde.
        if(got!=null){  // ↳ Nur die Rückfracht kam an.
            bool plain=why==""&&left=="";string greeting=plain?TownGreeting(town,got.Kept):"";  // ↳ Gruß aus dem Laden des größten Postens nur ohne Grund daneben.
            string body=plain?$"Aus {town.Name} mitgebracht für {Euro.Show(got.Total)}: {got.What}.":$"{got.Units} Stück aus {town.Name} mitgebracht für {Euro.Show(got.Total)}.{(why!=""?why:left)}";  // ↳ Mit allen Posten oder kurz mit dem wichtigeren Grund, die Posten stehen im Tagebuch.
            AddNotice($"{who} ist zurück · {body}{(greeting!=""?" "+greeting:"")}",why!=""?BulletinKind.Warning:BulletinKind.Market,0,CarterPath);  // ↳ Hofpost mit Rückfracht und Gruß, die Karte lässt den Gruß weg, wenn er nicht mehr passt.
            return Yes("");  // ↳ Eingekauft.
        }  // ↳ Ende nur mit Rückfracht
        AddNotice($"{who} ist zurück · {town.Name}:{why}{left}",BulletinKind.Warning,0,CarterPath);  // ↳ Weder verkauft noch eingekauft.
        return No(string.Join(" ",parts));  // ↳ Kein Erlös und keine Rückfracht.
    }  // ↳ Ende von SettleFreight
    // Anlass der Rückkehr nach dem Vorrang in CarterCatalog.Occasions.
    public string CarterOccasion(Township town,TownSale sale,int day){  // ↳ Für Satz und Probe.
        int attitude=MemoryOn?TownAttitude(town):0;  // ↳ Haltung des Orts, ohne Dorfleben neutral.
        return sale.Wish!=null?"wunsch":TownMarket(town,day)?"markttag":2*sale.Premium>=sale.Units?"premium":  // ↳ Wunsch, Markttag, viel Premiumware.
            attitude>=12?"beliebt":attitude<=-4?"kuehl":town.Town?"stadt":sale.Units>=CarterFull?"voll":  // ↳ Haltung, Stadt, voller Wagen.
            F.Weather switch{"rain"=>"regen","snow"=>"schnee","mist"=>"nebel",_=>"gut"};  // ↳ Wetter des Tages auf der Landstraße.
    }  // ↳ Ende von CarterOccasion
    // Satz des Fuhrmanns nach einer Fuhre: Anlass, dann eine Fassung fest aus Startwert, Tag und Ort, mit eingesetzten Namen.
    public string CarterSaying(Township town,TownSale sale,int day,IReadOnlyList<TownLine> load){  // ↳ Für Hofpost und Probe.
        string occasion=CarterOccasion(town,sale,day);var list=CarterCatalog.Sayings[occasion];  // ↳ Sätze des Anlasses.
        int pick=Math.Min(list.Length-1,(int)(Townships.Roll(S.Seed+(uint)day,town.At,9533)*list.Length));  // ↳ Eigenes Salz 9533, je Tag und Ort eine andere Fassung.
        var main=load.Where(l=>occasion!="premium"||l.Q==2).OrderByDescending(l=>l.Lots.Count).ThenBy(l=>l.K,StringComparer.Ordinal).FirstOrDefault();  // ↳ Die größte Ware, bei Premium die größte Premiumware.
        string ware=main!=null&&Content.Goods.TryGetValue(main.K,out var good)?good.Name:"Ware";  // ↳ Warenname.
        string person=sale.Wish!=null?First(sale.Wish.Person):"";  // ↳ Vorname beim Wunsch.
        return list[pick].Replace("{ort}",town.Name,StringComparison.Ordinal).Replace("{ware}",ware,StringComparison.Ordinal).Replace("{person}",person,StringComparison.Ordinal);  // ↳ Fertiger Satz.
    }  // ↳ Ende von CarterSaying

    // Prüft die Fuhre im Spielstand. Aufruf aus ValidTowns vor dem Gang, der früh zurückkehrt.
    bool ValidCarter(TownBook b){  // ↳ Wahr, wenn Fuhre, Zähler und Tag zusammenpassen.
        var f=F;  // ↳ Hof des Spielstands.
        if(b.Carts<0||b.Carts>b.Trips||b.CartDay<0||b.CartDay>f.Day)return false;  // ↳ Zähler und Tag in ihren Grenzen.
        if(b.CartDay==0)return b.Carts==0&&b.Cart==null&&b.CartTo==null;  // ↳ Ohne Fahrt weder Fuhre noch Zähler noch Ort.
        if(b.CartDay<b.Since||Tract.Parse(b.CartTo??"") is not {} to||to.Id!=b.CartTo||TownIn(to) is not {} went||!TownKnown(went))return false;  // ↳ Ort der letzten Fahrt erkundet und in genau dieser Schreibweise.
        if(b.Cart is not {} c)return true;  // ↳ Niemand unterwegs.
        if(c.At!=b.CartTo)return false;  // ↳ Die laufende Fuhre geht in den Ort der letzten Fahrt.
        if(c.Day!=f.Day||b.CartDay!=f.Day||Weekday(f.Day)==CarterSunday)return false;  // ↳ Nur die Fuhre von heute an einem Werktag.
        if(Tract.Parse(c.At) is not {} at||at.Id!=c.At||TownIn(at) is not {} town||!TownKnown(town))return false;  // ↳ Erkundeter Ort in genau dieser Schreibweise.
        if(b.Visits.GetValueOrDefault(c.At)?.Last==f.Day||b.Hauls?.GetValueOrDefault(c.At)?.Last==f.Day||TownRun?.At==c.At)return false;  // ↳ Keine zweite Lieferung in diesen Ort, auch kein Einkauf dort (BP-012.08).
        if(c.Leave<0||c.Leave>f.Minutes+1e-6||c.Back<=c.Leave||c.Back>Outskirts.Dusk)return false;  // ↳ Abgefahren, mit Dauer, zurück vor der Dämmerung.
        if(c.Lines.Count>Townships.Wares||c.Lines.Count==0&&c.Buys==null||c.Lines.DistinctBy(l=>(l.K,l.Q)).Count()!=c.Lines.Count||!ValidBuys(town,c.Buys,true))return false;  // ↳ Bis zu drei Waren, jede einmal, ohne Ware nur mit Rückfracht (BP-012.08).
        int units=0;  // ↳ Stück auf dem Wagen.
        foreach(var line in c.Lines){  // ↳ Jede mitgegebene Ware.
            if(line.Lots is not {Count:>=1}||line.Q is <0 or >2||Townships.Group(line.K) is not {} g||town.Factor(g,false)==0)return false;  // ↳ Ware, Güte und Abnehmer.
            foreach(var part in line.Lots.GroupBy(x=>x))  // ↳ Jede Charge.
                if(FindLot(part.Key) is not {} l||l.K!=line.K||l.Q!=line.Q||l.Store!=0||part.Count()>l.N||Uncommitted(l)<0)return false;  // ↳ Charge im Haus und nicht doppelt gebunden.
            units+=line.Lots.Count;  // ↳ Zählt mit.
        }  // ↳ Ende der Posten
        return units<=CarterLimit&&c.Fee==CarterFee(c.Back-c.Leave,units+(c.Buys?.Sum(x=>x.N)??0));  // ↳ Höchstens ein voller Wagen, Fuhrlohn genau nach der Rechnung, die Rückfracht zählt je Stück mit.
    }  // ↳ Ende von ValidCarter
    // Wie oft der Fuhrmann schon mit Verkauf zurückkam, für Ansicht und Probe.
    public int CarterTrips=>S.Towns?.Carts??0;  // ↳ 0 ohne Buch.
}  // ↳ Ende von Valley
