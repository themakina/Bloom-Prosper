using Bloom;  // ↳ Ergebnisse und Euro des Spielkerns.
using static Bloom.Result;  // ↳ Kurzform für Yes und No.
namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// BP-012.08 · Mitbringsel aus den Orten. Manche Läden der Nachbarorte verkaufen dem Hof, was er wirklich braucht:
// Futterweizen aus der Mühle, Kompost vom Sägewerk, Gläser und Saat vom Krämer, Kräutersaat aus Kloster und Apotheke,
// Gemüsesaat vom Wochenmarkt, Blumensaat aus dem Blumenladen und Flaschen aus Weinstube und Brauerei. Es sind dieselben
// Artikel wie im Fachmarkt, nur solche mit einfachem Bestand am Hof: Saat einer Beetkultur, Gläser und Flaschen der
// Einkochküche, Kompost und Futterweizen. Was ein Laden führt, steht in Mitbringsel.psv. In einem Ort zeigt jeder Laden
// höchstens drei seiner Artikel, fest aus Startwert und Lage, so führt jeder Krämer etwas anderes. Der Preis ist ein
// fester Anteil des Fachmarktpreises ohne Angebot für dieselbe Menge, mit der Haltung des Orts (BP-012.06) bis zu sechs
// Prozent günstiger oder teurer, nie teurer als im Fachmarkt. Wer selbst geht, trägt die Mitbringsel im Korb oder in der
// Schubkarre zurück, nach Gewicht und Rauminhalt wie am Fachmarkt. Der Fuhrmann (BP-012.07) bringt bis zu zwei
// Schubkarren als Rückfracht und nimmt dafür seinen Stücklohn. Bezahlt wird bei der Rückkehr zu den Preisen des
// Aufbruchtags, über dieselbe Zuordnung wie ein Einkauf im Fachmarkt: Kasse, Bestandswert und Lager. Ein Gang je Ort und
// Tag, auch wenn er nur zum Einkaufen geht. Der Ort merkt sich den Einkauf.

// Ein Artikel eines Ladens: Laden, Artikel des Fachmarkts, Stück je Tag, Preis in Prozent des Fachmarktpreises ohne
// Angebot und was die Person im Laden dazu sagt.
public sealed record TownGood(string Shop,string Key,int Stock,int Percent,string Line);  // ↳ Katalogeintrag ohne Spielstand.
// Auswahl im Fenster: Laden, Artikel und Menge.
public readonly record struct TownBuy(string Shop,string K,int N);  // ↳ Eingabe der Vorschau.
// Ein Posten zum Mitbringen: Laden, Artikel, Menge, Preis im Ort und was dieselbe Menge im Fachmarkt ohne Angebot kostet.
public sealed record TownBuyLine(string Shop,string K,int N,decimal Price,decimal Market);  // ↳ Für Vorschau und Vergleich.
// Ein vereinbarter Posten eines Gangs oder einer Fuhre im Spielstand: Laden, Artikel, Menge und Preis des Aufbruchtags.
public sealed record TownPurchase(string Shop,string K,int N,decimal Price);  // ↳ Bezahlt wird erst bei der Rückkehr.
// Zeile der Liste „Mitbringen“: Artikel, Name des Ladens und der Ware, Vorrat heute und Preis eines Stücks dort und im Fachmarkt.
public sealed record TownGoodRow(TownGood Good,string ShopName,string Name,int Stock,decimal Price,decimal Market);  // ↳ Für das Dorffenster.
// Was ein Ort dem Hof verkauft hat: erster und letzter Tag mit Einkauf, Gänge und Fuhren mit Einkauf, Stück und Ausgaben.
public sealed class TownHaul  // ↳ Je Ort ein Eintrag, fehlt bis zum ersten Einkauf dort.
{  // ↳ Beginn von TownHaul
    public int First,Last,Trips,Units;  // ↳ Tage, Zahl der Einkäufe und gekaufte Stück.
    public decimal Spent;  // ↳ Ausgaben in diesem Ort.
}  // ↳ Ende von TownHaul
// Ergebnis eines Einkaufs bei der Rückkehr: Ausgabe, Stück und Text der Posten.
public sealed record TownGot(decimal Total,int Units,string What,TownPurchase[] Kept,string Stayed="");  // ↳ Für die Meldungen von Hofperson und Fuhrmann, Stayed nennt einen liegen gebliebenen Posten.

// Artikel der Läden aus Mitbringsel.psv und ihre Wahl je Ort, ohne Spielstand.
public static class TownGoods  // ↳ Liest und prüft die Tabelle einmal beim ersten Zugriff.
{  // ↳ Beginn von TownGoods
    public const int Most=3,MinPercent=75,MaxStock=48,MaxLength=100,Salt=9700;  // ↳ Artikel je Laden und Ort, Preisgrenze, Vorrat, Satzlänge und Salz der Wahl.
    public static readonly TownGood[] All=Read();  // ↳ Alle Zeilen in der Reihenfolge der Tabelle.
    static TownGood[] Read(){  // ↳ Liest die eingebettete Tabelle.
        using var stream=typeof(TownGoods).Assembly.GetManifestResourceStream("Mitbringsel.psv")!;  // ↳ Die Tabelle ist als Ressource im Kern eingebettet.
        using var file=new StreamReader(stream);  // ↳ Liest zeilenweise.
        var rows=new List<TownGood>();  // ↳ Gelesene Zeilen.
        while(file.ReadLine() is {} raw){  // ↳ Geht jede Zeile durch.
            string line=raw.Trim();  // ↳ Entfernt Leerraum am Rand.
            if(line.Length==0||line[0]=='#')continue;  // ↳ Überspringt Leerzeilen und Erläuterungen.
            var a=line.Split('|');  // ↳ Zerlegt die Zeile in ihre Felder.
            if(a.Length!=5||a.Any(string.IsNullOrWhiteSpace))throw Bad("unvollständige Zeile",line);  // ↳ Genau fünf gefüllte Felder.
            if(Array.Find(Townships.Shops,s=>s.Key==a[0])==null)throw Bad("unbekannter Laden",line);  // ↳ Nur Läden des Katalogs.
            if(!Fits(a[1]))throw Bad("Ware ohne einfachen Bestand",line);  // ↳ Saat, Glas, Kompost oder Futter.
            if(!int.TryParse(a[2],out int stock)||stock is <1 or >MaxStock||Valley.RangeGoods[a[1]].Kind==SupplyKind.Küche&&stock>Valley.Rack)throw Bad("Vorrat",line);  // ↳ Gläser höchstens so viele, wie ins Regal passen.
            if(!int.TryParse(a[3],out int percent)||percent is <MinPercent or >100)throw Bad("Preis",line);  // ↳ Anteil des Fachmarktpreises.
            string said=a[4];  // ↳ Satz der Person im Laden.
            if(said.Length is <12 or >MaxLength||said.Contains('·')||said.IndexOfAny(['{','}','„','“','"'])>=0||said.Any(char.IsControl))throw Bad("Satz",line);  // ↳ Länge, kein Trenner, keine Platzhalter und keine Anführungszeichen, der Satz steht selbst in „…“.
            if(rows.Any(r=>r.Shop==a[0]&&r.Key==a[1]))throw Bad("doppelte Ware",line);  // ↳ Je Laden jede Ware einmal.
            rows.Add(new(a[0],a[1],stock,percent,said));  // ↳ Hinten an.
        }  // ↳ Ende der Zeilen
        return [..rows];  // ↳ Feste Reihenfolge.
    }  // ↳ Ende von Read
    // Taugt ein Artikel des Fachmarkts als Mitbringsel? Nur mit einfachem Bestand am Hof: Saat einer Beetkultur ohne
    // eigene Linie in der Saatgutbank, Gläser und Flaschen, Kompost und Futterweizen.
    public static bool Fits(string key)=>Valley.RangeGoods.TryGetValue(key,out var item)&&  // ↳ Artikel des Sortiments.
        (item.Kind is SupplyKind.Garten or SupplyKind.Tierbedarf or SupplyKind.Küche||item.Kind==SupplyKind.Saatgut&&!Valley.IsTradeVariety(key));  // ↳ Ohne Werkzeuge, Bauteile, Pflanzen und Handelssorten.
    // Was ein Laden in einem Ort führt: bis zu drei Zeilen fest einmal ohne Zurücklegen gezogen, in der Reihenfolge der Tabelle.
    public static TownGood[] At(uint seed,Township town,TownShop shop){  // ↳ Gleich für Fenster, Vorschau und Ladeprüfung.
        var rows=All.Where(g=>g.Shop==shop.Key).ToList();  // ↳ Alle Zeilen dieses Ladens.
        if(rows.Count<=Most)return [..rows];  // ↳ Kleine Läden zeigen alles.
        int salt=Salt+Array.FindIndex(Townships.Shops,s=>s.Key==shop.Key)*Most;  // ↳ Eigene Würfe je Laden.
        var pool=new List<TownGood>(rows);var picked=new HashSet<TownGood>();  // ↳ Noch wählbare und gewählte Zeilen.
        for(int i=0;i<Most;i++){int at=Math.Min(pool.Count-1,(int)(Townships.Roll(seed,town.At,salt+i)*pool.Count));picked.Add(pool[at]);pool.RemoveAt(at);}  // ↳ Ohne Zurücklegen.
        return [..rows.Where(picked.Contains)];  // ↳ In der Reihenfolge der Tabelle.
    }  // ↳ Ende von At
    static InvalidDataException Bad(string what,string line)=>new($"Mitbringsel · {what}: {line}");  // ↳ Eine fehlerhafte Tabelle bricht den Start ab.
}  // ↳ Ende von TownGoods

public sealed partial class Valley  // ↳ Erweitert das Tal um den Einkauf in den Orten.
{  // ↳ Beginn von Valley
    public const string TownShopAccount="Dorfläden";  // ↳ Eigenes Konto der Kasse, der Bestand trägt den Preis wie nach einem Fachmarkteinkauf.

    // Name eines Mitbringsels im Fenster, bei Saat etwa „Saatgut Radieschen“.
    public static string TownGoodName(string key)=>RangeGoods.TryGetValue(key,out var item)?item.Kind==SupplyKind.Saatgut?$"Saatgut {item.Name}":item.Name:key;  // ↳ Saat und Gemüse heißen sonst gleich.
    // Prozentpunkte, um die ein Ort beim Einkauf nachlässt: die Haltung wie beim Verkauf, ohne Erinnerungen an einzelne
    // Waren, höchstens sechs in jede Richtung. Gern gesehen heißt günstiger.
    public int TownShopPoints(Township town)=>MemoryOn?Math.Clamp(TownAttitude(town)/MemoryGeneral,-MemoryLimit,MemoryLimit):0;  // ↳ Ohne Dorfleben kein Anteil.
    // Preis von n Stück eines Artikels in einem Ort: Anteil des Fachmarktpreises ohne Angebot mit der Haltung des Orts,
    // einmal auf den Cent gerundet, nie über dem Fachmarktpreis. 0, wenn sich die Menge nicht kaufen lässt.
    public decimal TownBuyPrice(Township town,TownGood g,int n){  // ↳ Gleich für Fenster, Vorschau und Prüfung.
        decimal list=n<1?0:ListPrice(g.Key,n);if(list<=0)return 0;  // ↳ Fachmarktpreis derselben Menge mit Staffel.
        return Math.Min(list,Euro.Round(list*g.Percent/100m*(100-TownShopPoints(town))/100m));  // ↳ Anteil und Haltung, nie teurer als im Fachmarkt.
    }  // ↳ Ende von TownBuyPrice
    // Artikel eines Orts für das Fenster, je Laden in der Reihenfolge des Orts, mit Vorrat und Preis eines Stücks.
    public IReadOnlyList<TownGoodRow> TownGoodsOf(Township town){  // ↳ Leer, wenn kein Laden dort etwas für den Hof führt.
        var rows=new List<TownGoodRow>();  // ↳ Zeilen in fester Reihenfolge.
        foreach(var shop in town.Shops)foreach(var g in TownGoods.At(S.Seed,town,shop))  // ↳ Jeder Laden mit seinen Artikeln.
            rows.Add(new(g,shop.Name,TownGoodName(g.Key),g.Stock,TownBuyPrice(town,g,1),ListPrice(g.Key,1)));  // ↳ Preis eines Stücks dort und im Fachmarkt.
        return rows;  // ↳ Für die Liste „Mitbringen“.
    }  // ↳ Ende von TownGoodsOf
    // Führt ein Laden des Orts diesen Artikel? Liefert Laden und Zeile oder null.
    (TownShop Shop,TownGood Good)? TownGoodAt(Township town,string? shop,string? key){  // ↳ Für Auswahl und Ladeprüfung.
        if(shop==null||key==null||Array.Find(town.Shops,s=>s.Key==shop) is not {} s)return null;  // ↳ Laden nicht im Ort.
        return Array.Find(TownGoods.At(S.Seed,town,s),g=>g.Key==key) is {} g?(s,g):null;  // ↳ Artikel nicht in diesem Laden.
    }  // ↳ Ende von TownGoodAt

    // Posten einer Auswahl zum Mitbringen mit Preis im Ort und im Fachmarkt. Eine fehlerhafte Zeile fällt heraus und
    // liefert den ersten Fehler, wie beim Verkauf.
    List<TownBuyLine> BuyLines(Township town,IReadOnlyList<TownBuy> buys,out string issue){  // ↳ Gemeinsam für Gang und Fuhre.
        var lines=new List<TownBuyLine>();issue="";  // ↳ Gültige Zeilen und erster Fehler.
        foreach(var b in buys){  // ↳ Jede gewählte Ware.
            var at=TownGoodAt(town,b.Shop,b.K);string name=b.K==null?"":TownGoodName(b.K);  // ↳ Laden, Zeile und Name.
            string bad=at==null?(name==""?"Wähle Ware und Menge.":$"{name} gibt es in {town.Name} nicht."):b.N<1?"Wähle Ware und Menge.":  // ↳ Nicht im Ort oder ohne Menge.
                lines.Any(l=>l.Shop==b.Shop&&l.K==b.K)?$"{name} ist schon gewählt.":  // ↳ Jede Ware je Laden einmal.
                b.N>at.Value.Good.Stock?$"{at.Value.Shop.Name} gibt heute höchstens {at.Value.Good.Stock} Stück {name} ab.":"";  // ↳ Vorrat des Tages.
            decimal price=bad==""?TownBuyPrice(town,at!.Value.Good,b.N):0;if(bad==""&&price<=0)bad=$"{name} lässt sich so nicht kaufen.";  // ↳ Preis mit Staffel und Haltung.
            if(bad!=""){if(issue=="")issue=bad;continue;}  // ↳ Erster Fehler zählt.
            lines.Add(new(b.Shop,b.K!,b.N,price,ListPrice(b.K!,b.N)));  // ↳ Gültige Zeile mit Vergleich.
        }  // ↳ Ende der Auswahl
        return lines;  // ↳ In der gewählten Reihenfolge.
    }  // ↳ Ende von BuyLines
    // Sperrgrund, der an der Auswahl zum Mitbringen liegt: zu viele Waren, eine fehlerhafte Zeile, kein Platz am Hof oder
    // zu schwer und zu groß für Hände, Korb, Schubkarre oder den Wagen des Fuhrmanns. Gewicht und Rauminhalt wie am Fachmarkt.
    string BuyIssue(IReadOnlyList<TownBuy> buys,IReadOnlyList<TownBuyLine> lines,string issue,bool cart){  // ↳ Leer, wenn alles passt.
        if(buys.Count>Townships.Wares)return $"Höchstens {Townships.Wares} Waren zum Mitbringen je {(cart?"Fuhre":"Gang")}.";  // ↳ Wie beim Verkauf.
        if(issue!="")return issue;  // ↳ Fehler einer Zeile.
        int grams=0,ml=0,jars=0;  // ↳ Summen und Gläser vor dieser Zeile.
        foreach(var l in lines){  // ↳ Jeder Posten in der gewählten Reihenfolge.
            var item=RangeGoods[l.K];grams+=item.Grams*l.N;ml+=item.Millilitres*l.N;  // ↳ Gewicht und Rauminhalt.
            var (room,why)=HomeRoom(item,jars);if(l.N>room)return why;  // ↳ Gläser brauchen Einkochküche und Plätze im Gebinderegal.
            if(item.Kind==SupplyKind.Küche)jars+=l.N;  // ↳ Alle Glasgrößen teilen sich das Regal.
        }  // ↳ Ende der Posten
        var (kg,litres)=CarryRoom(cart);string where=cart?"auf den Wagen":LoadWhere;  // ↳ Grenze der Lieferart.
        return grams>kg*1000?$"Mehr als {kg} kg passen nicht {where}.":ml>litres*1000?$"Mehr als {litres} Liter passen nicht {where}.":"";  // ↳ Erst Gewicht, dann Raum.
    }  // ↳ Ende von BuyIssue
    // Platz am Hof für Stück eines Artikels nach jars schon gezählten Gläsern. Gläser einer bezahlten Abholung des
    // Fachmarkts haben ihren Platz im Gebinderegal schon sicher und zählen mit, wie in der Ladeprüfung des Fachmarkts.
    (int Units,string Message) HomeRoom(SupplyItem item,int jars){var (room,_,why)=ReceivingSpace(item,jars+JarsWaiting);return (room,why);}  // ↳ Dieselbe Regel wie am Fachmarkt.
    int JarsWaiting=>PendingPurchase is {FromShop:true} o?o.Slice(o.Delivered,o.Total()).Where(x=>Library.Packaging.ContainsKey(x.Line.Key)).Sum(x=>x.Count):0;  // ↳ Noch nicht eingelagerte Gläser.
    // Was zurück getragen werden kann: zu Fuß der eigene Korb oder die Schubkarre, mit dem Fuhrmann zwei Schubkarren.
    (int Kg,int Litres) CarryRoom(bool cart)=>cart?(2*Dimensions(BarrowLimit).Kg,2*Dimensions(BarrowLimit).Litres):Dimensions(LoadLimit);  // ↳ Dieselben Maße wie am Fachmarkt.
    // Grund, warum eine Auswahl zum Mitbringen für einen Ort nicht geht, ohne Tageszeit und Kasse. Das Fenster sperrt damit
    // das Plus einer Ware, bevor die Auswahl ungültig würde.
    public string TownBuyIssue(Tract t,IReadOnlyList<TownBuy> buys,bool cart=false){  // ↳ Leer, wenn die Auswahl passt.
        if(TownIn(t) is not {} town)return "Hier liegt kein Dorf.";  // ↳ Kein Ort in diesem Gebiet.
        var lines=BuyLines(town,buys,out string issue);return BuyIssue(buys,lines,issue,cart);  // ↳ Gleiche Rechnung wie die Vorschau.
    }  // ↳ Ende von TownBuyIssue
    // Gruß aus dem Laden des größten Postens für die Hofpost nach einer Fuhre, etwa „Greta lässt ausrichten: „…““.
    string TownGreeting(Township town,TownPurchase[] kept){  // ↳ Leer, wenn der Laden nicht mehr im Ort steht.
        var main=kept.OrderByDescending(b=>b.N).First();int i=Array.FindIndex(town.Shops,s=>s.Key==main.Shop);  // ↳ Größter Posten, bei Gleichstand der erste.
        if(i<0||i>=town.People.Length||TownGoodAt(town,main.Shop,main.K) is not {} at)return "";  // ↳ Kommt bei gültigem Stand nicht vor.
        return $"{town.People[i].Name.Split(' ')[0]} lässt ausrichten: „{at.Good.Line}“";  // ↳ Vorname der Person im Laden und ihr Satz.
    }  // ↳ Ende von TownGreeting
    // Vereinbarte Posten für den Spielstand.
    static List<TownPurchase>? Agreed(TownBuyLine[] buys)=>buys.Length==0?null:[..buys.Select(b=>new TownPurchase(b.Shop,b.K,b.N,b.Price))];  // ↳ Ohne Einkauf fehlt das Feld.
    // Posten in Worten, etwa „24 × Futterweizen, 4 × Saatgut Radieschen“.
    static string Fetched(IEnumerable<(int N,string K)> lines)=>string.Join(", ",lines.Select(l=>$"{l.N} × {TownGoodName(l.K)}"));  // ↳ Für Meldungen und Tagebuch.
    // Einkauf in der Zeile der Rückkehr, die in zwei Zeilen der Einblendung passen muss: ohne Ware zum Verkauf mit allen Posten
    // und dem Betrag, nach Ware zum Verkauf kurz mit Stück und Betrag. Einen Grund, warum etwas im Laden blieb, nennt zu Fuß
    // die Zeile, allein ganz und nach einem Verkauf mit dem Namen des Postens. Nach der Fuhre steht der Grund auf der Karte der
    // Hofpost, die Zeile nennt dann höchstens den Posten. Die Posten stehen auch im Hofbuch unter „Dorfläden“.
    static string FetchedLine(Result bought,TownGot? got,bool alone,bool walk){  // ↳ Für Gang und Fuhre.
        if(got==null)return walk||alone?bought.Message:"Mitbringsel blieben im Laden";  // ↳ Nichts eingekauft: der Grund oder nach dem Verkauf der Fuhre kurz.
        string stayed=got.Stayed!=""?$"   ·   {got.Stayed} blieb im Laden":"";  // ↳ Ein liegen gebliebener Posten in Kurzform.
        if(alone)return $"mitgebracht: {got.What}   ·   −{Euro.Show(got.Total)}"+(walk?bought.Message!=""?"   ·   "+bought.Message:"":stayed);  // ↳ Nur eingekauft.
        return $"{got.Units} Stück mitgebracht für {Euro.Show(got.Total)}"+(walk?stayed:"");  // ↳ Nach Ware zum Verkauf in Kurzform.
    }  // ↳ Ende von FetchedLine

    // Einkauf bei der Rückkehr, für Hofperson und Fuhrmann gleich: Posten, die noch ins Lager passen, zu den Preisen des
    // Aufbruchtags bezahlen, über die Zuordnung des Fachmarkts als Bestand führen und einlagern, das Buch fortschreiben und
    // den Ort sich erinnern lassen. Reicht die Kasse nicht, bleibt alles im Laden. Ohne Einkauf bleibt got leer.
    Result SettleBuys(TownBook book,Township town,List<TownPurchase>? buys,int day,out TownGot? got){  // ↳ Ein Buchungsweg für beide Lieferarten.
        got=null;if(buys is not {Count:>0})return Yes("");  // ↳ Nichts vereinbart.
        var kept=new List<TownPurchase>();string left="",stayed="";int jars=0;  // ↳ Posten, die ins Lager passen, der erste Grund für einen fehlenden und sein Name.
        foreach(var b in buys){  // ↳ Jeder vereinbarte Posten.
            var item=RangeGoods[b.K];var (room,why)=HomeRoom(item,jars);  // ↳ Platz im Gebinderegal wie am Fachmarkt.
            if(b.N>room){if(left==""){stayed=TownGoodName(b.K);left=$"{stayed} blieb im Laden: {why}";}continue;}  // ↳ Inzwischen ist das Regal voll.
            if(item.Kind==SupplyKind.Küche)jars+=b.N;kept.Add(b);  // ↳ Passt.
        }  // ↳ Ende der Posten
        if(kept.Count==0)return No(left);  // ↳ Nichts passt mehr ins Lager.
        decimal total=kept.Sum(b=>b.Price),jarSpend=kept.Where(b=>RangeGoods[b.K].Kind==SupplyKind.Küche).Sum(b=>b.Price);int units=kept.Sum(b=>b.N);  // ↳ Ausgabe, Anteil der Gläser und Stück.
        if(F.Money<total)return No($"Für die Mitbringsel fehlten {Euro.Show(total-F.Money)}, sie blieben im Laden.");  // ↳ Ohne Geld kein Einkauf.
        if(!Euro.Valid(F.Log.Cost+total)||!Euro.Valid(Packs.Paid+jarSpend))return No("Heutiger Buchungsrahmen ausgeschöpft, die Mitbringsel blieben im Laden.");  // ↳ Wie bei jeder Buchung und am Fachmarkt.
        Pay(TownShopAccount,total);  // ↳ Kasse und Hofbuch unter „Dorfläden“.
        var lines=kept.Select(b=>new ReceiptLine(b.K,b.N,b.Price)).ToArray();KeepPurchase(lines,TownShopAccount);  // ↳ Bestandswert wie nach einem Fachmarkteinkauf.
        foreach(var l in lines)StoreSupply(l.Key,l.Units,l.Price);  // ↳ Derselbe Eingang ins Lager wie vom Fachmarkt.
        var hauls=book.Hauls??=[];if(!hauls.TryGetValue(town.Id,out var haul))hauls[town.Id]=haul=new(){First=day};  // ↳ Erster Einkauf in diesem Ort.
        haul.Last=day;haul.Trips++;haul.Units+=units;haul.Spent+=total;Revision++;  // ↳ Buch fortschreiben.
        if(MemoryOn)Memorize(TownCircle,town.Id,"einkauf");  // ↳ Der Ort merkt sich den Einkauf, wirksam ab morgen.
        got=new(total,units,Fetched(kept.Select(b=>(b.N,b.K))),[..kept],stayed);return Yes(left);  // ↳ Ergebnis und ein liegen gebliebener Posten.
    }  // ↳ Ende von SettleBuys

    // Ladeprüfung der Einkäufe: nur erkundete Orte, Tage, Einkäufe, Stück und Ausgaben in ihren Grenzen, einer je Tag.
    bool ValidHauls(TownBook b){  // ↳ Aufruf aus ValidTowns.
        if(b.Hauls is not {} hauls)return true;  // ↳ Noch nie eingekauft.
        foreach(var (id,h) in hauls){  // ↳ Jeder Ort mit Einkauf.
            if(Tract.Parse(id) is not {} t||t.Id!=id||TownIn(t) is not {} town||!TownKnown(town)||h==null)return false;  // ↳ Nur erkundete Orte.
            if(h.First<b.Since||h.Last<h.First||h.Last>F.Day||h.Trips<1||h.Trips>h.Last-h.First+1||h.Units<h.Trips||h.Spent<=0||!Euro.Valid(h.Spent))return false;  // ↳ Ein Einkauf je Tag.
        }  // ↳ Ende der Orte
        return true;  // ↳ Stimmig.
    }  // ↳ Ende von ValidHauls
    // Ladeprüfung vereinbarter Posten eines Gangs oder einer Fuhre: Artikel des Orts, Menge im Vorrat, jeder Posten einmal,
    // Preis zwischen dem günstigsten möglichen Anteil und dem Fachmarktpreis, Gewicht und Raum höchstens wie die Lieferart.
    bool ValidBuys(Township town,List<TownPurchase>? buys,bool cart){  // ↳ Wahr ohne Einkauf.
        if(buys==null)return true;  // ↳ Nichts vereinbart.
        if(buys.Count is <1 or >Townships.Wares||buys.Any(x=>x==null)||buys.DistinctBy(x=>(x.Shop,x.K)).Count()!=buys.Count)return false;  // ↳ Eine bis drei Waren, jede einmal.
        int grams=0,ml=0;  // ↳ Summen.
        foreach(var x in buys){  // ↳ Jeder Posten.
            if(TownGoodAt(town,x.Shop,x.K) is not {} at||x.N<1||x.N>at.Good.Stock||!Euro.Valid(x.Price))return false;  // ↳ Artikel des Orts im Vorrat.
            decimal list=ListPrice(x.K,x.N);  // ↳ Fachmarktpreis derselben Menge.
            if(x.Price<=0||x.Price>list||x.Price<Euro.Round(list*at.Good.Percent/100m*(100-MemoryLimit)/100m))return false;  // ↳ Nie teurer als der Fachmarkt, nie günstiger als die beste Haltung.
            var item=RangeGoods[x.K];grams+=item.Grams*x.N;ml+=item.Millilitres*x.N;  // ↳ Gewicht und Rauminhalt.
        }  // ↳ Ende der Posten
        var (kg,litres)=cart?CarryRoom(true):Dimensions(BarrowLimit);return grams<=kg*1000&&ml<=litres*1000;  // ↳ Zu Fuß höchstens eine Schubkarre.
    }  // ↳ Ende von ValidBuys
    // Wie oft und für wie viel der Hof in den Orten eingekauft hat, für Ansicht und Probe.
    public (int Trips,int Units,decimal Spent) TownHauls=>S.Towns?.Hauls is {} h?(h.Values.Sum(x=>x.Trips),h.Values.Sum(x=>x.Units),h.Values.Sum(x=>x.Spent)):(0,0,0);  // ↳ 0 ohne Einkauf.
}  // ↳ Ende von Valley
