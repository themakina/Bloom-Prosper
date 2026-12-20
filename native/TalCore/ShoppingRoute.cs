using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum ShoppingBarrier { None, Budget, Cart, Stock, Queue, Kitchen, Rack, Owned, Season }  // ↳ Definiert die Aufzählung ShoppingBarrier
public sealed record ShoppingGap(string Key,int Wanted,int Held,int Selected,ShoppingBarrier Reason,string Message){  // ↳ Definiert den Datensatz ShoppingGap
    public int Open=>Wanted-Held-Selected;  // ↳ Open liefert Wanted-Held-Selected
}  // ↳ Ende von ShoppingGap

public sealed record ShoppingRoute(int Yard,bool NextOnly,bool Split,BasketLine[] Picks,Cell[] Path,SupplyOffer Receipt,  // ↳ Definiert den Datensatz ShoppingRoute
    int Left,string Shortage,double Metres,double Minutes,string Block){  // ↳ Übernimmt Left vom Typ int
    public ShoppingGap[] Gaps {get;init;}=[];  // ↳ Definiert die Eigenschaft Gaps vom Typ ShoppingGap[]
}  // ↳ Ende von ShoppingRoute

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Projects are recalculated from staged, delivered, ordered and home stock. Personal
    // shopping lists remain independent. Both describe targets including packs in the cart.
    decimal LineDifference(string key,int after,decimal booked)=>(after==0?0:ShelfPrice(key,after))-booked;  // ↳ Jede Mengenstufe gilt für die ganze Position, auch beim Zurückstellen der letzten Packung.
    public (decimal Total,decimal? Add,decimal? Back) RackChanges(string key,int units){  // ↳ Vergleicht die beiden Mengenänderungen mit dem aktuellen Warenkorb ohne eine Buchung.
        var quote=TillQuote();  // ↳ Alle anderen Positionen einschließlich ihrer eigenen Tagesangebote bleiben im Endbetrag enthalten.
        var row=quote.Lines.FirstOrDefault(l=>l.Key==key);int held=row?.Units??0;decimal booked=row?.Price??0;  // ↳ Bereits eingepackte Ware wird nicht zum Einzelpreis angesetzt.
        decimal? Change(bool back)=>ShelfBlock(key,units,back)==""?LineDifference(key,held+(back?-units:units),booked):null;  // ↳ Nur eine am Regal erlaubte Handlung hat eine bezifferte Änderung.
        return (quote.Cost,Change(false),Change(true));  // ↳ Die Kasse prüft Limit, Vorrat und Geld erst beim Bezahlen verbindlich.
    }  // ↳ Ende des Vergleichs mit der heutigen Wagenposition.
    public IReadOnlyList<BasketLine> ShoppingTarget(int yard,bool nextOnly=false){  // ↳ Definiert ShoppingTarget mit Rückgabetyp IReadOnlyList<BasketLine>
        if(yard==0)return S.Retail?.List.AsReadOnly()??(IReadOnlyList<BasketLine>)[];  // ↳ Liefert S.Retail?.List… oder ersatzweise (IReadOnlyList<Baske…, falls yard==0
        if(By(yard) is not {Kind:"yard"} b)return [];  // ↳ Liefert [], falls By(yard) is not {Kind:"yard"} b
        return ConstructionPlan(b).Parts.Select(p=>new BasketLine(p.Key,NeededPacks(p,nextOnly))).Where(l=>l.Units>0).ToArray();  // ↳ Liefert ein Array aus ConstructionPlan(b).Parts.Select(p=>new…
    }  // ↳ Ende von ShoppingTarget
    public CartSize? SuggestedCart(int yard,bool nextOnly=false){  // ↳ Definiert SuggestedCart mit Rückgabetyp CartSize?
        var lines=Cart?.Lines.ToDictionary(l=>l.Key,l=>l.Units)??[];  // ↳ Initialisiert lines mit Cart?.Lines… oder ersatzweise []
        foreach(var l in ShoppingTarget(yard,nextOnly))lines[l.Key]=Math.Max(lines.GetValueOrDefault(l.Key),l.Units);  // ↳ Verarbeitet jedes l aus ShoppingTarget(yard,nextOnly)
        var all=lines.Select(p=>new BasketLine(p.Key,p.Value)).ToList();  // ↳ Initialisiert all mit eine Liste aus lines.Select(p=>new BasketLine(p.Key,p…
        foreach(var size in Enum.GetValues<CartSize>())if(LoadOf(size,all).Fits)return size;  // ↳ Verarbeitet jedes size aus Enum.GetValues<CartSize>()
        return null;  // ↳ Liefert null
    }  // ↳ Ende von SuggestedCart
    TaskOrder PackAt(BasketLine l)=>new("take_pack",Hall.Bay(l.Key).Access,Market.Id,l.Key,Units:l.Units);  // ↳ PackAt liefert eine neue Instanz mit ("take_pack",Hall.Bay(l.Key).Access,Market…
    public ShoppingRoute PlanShopping(int yard=0,bool split=false,bool nextOnly=false){  // ↳ Definiert PlanShopping mit Rückgabetyp ShoppingRoute
        nextOnly&=yard!=0;  // ↳ Aktualisiert nextOnly über &= mit yard!=0
        List<BasketLine> picks=[],after=[..Cart?.Lines??[]];  // ↳ Legt picks, after vom Typ List<BasketLine> an
        List<Cell> path=[];  // ↳ Initialisiert path mit []
        int left=0;  // ↳ Initialisiert left mit 0
        List<ShoppingGap> gaps=[];  // ↳ Initialisiert gaps mit []
        string shortage="";  // ↳ Initialisiert shortage mit ""
        double metres=0,seconds=0;  // ↳ Legt metres, seconds vom Typ double an
        var counter=AtCounter(after,yard);  // ↳ Initialisiert counter mit AtCounter(after,yard)
        ShoppingRoute FinishRoute(string block)=>new(yard,nextOnly,split,[..picks],[..path],counter,left,shortage,metres,seconds*ClockRate,block){Gaps=[..gaps]};  // ↳ Definiert die lokale Funktion FinishRoute
        if(PendingPurchase!=null)return FinishRoute(OpenOrderBlock);  // ↳ Liefert FinishRoute(OpenOrderBlock), falls PendingPurchase!=null
        var target=ShoppingTarget(yard,nextOnly);  // ↳ Initialisiert target mit ShoppingTarget(yard,nextOnly)
        if(target.Count==0)return FinishRoute(yard>0?"Kein offener Baubedarf. Prüfe das Hauslager.":"Lege im Katalog Artikel auf die Einkaufsliste.");  // ↳ Liefert FinishRoute(yard>0?"Kein offener Baubedarf…, falls target.Count==0
        if(!FreeToShop)return FinishRoute("Erst den aktuellen Weg abschließen.");  // ↳ Liefert FinishRoute("Erst den aktuellen Weg…, falls !FreeToShop
        if(Cart==null||!Hall.Indoors(Player.At))return FinishRoute("Gehe zur Wagenstation und leihe einen passenden Wagen.");  // ↳ Liefert FinishRoute("Gehe zur Wagenstation und…, falls Cart==null||!Hall.Indoors(Player.At)
        var load=LoadOf(Cart.Size,after);  // ↳ Initialisiert load mit LoadOf(Cart.Size,after)
        int grams=load.MaxKg*1000-load.Grams,ml=load.MaxLitres*1000-load.Millilitres;  // ↳ Legt grams, ml vom Typ int an
        decimal remaining=Math.Min(Cart.Limit??F.Money,F.Money)-counter.Cost;  // ↳ Initialisiert remaining mit Math.Min(Cart.Limit??F.Money,F.Money…
        int jars=after.Where(l=>RangeGoods[l.Key].Kind==SupplyKind.Küche).Sum(l=>l.Units);  // ↳ Initialisiert jars mit die Summe für after.Where(l=>RangeGoods[l.Key].Kind=…
        foreach(var item in target){  // ↳ Verarbeitet jedes item aus target
            string key=item.Key;  // ↳ Initialisiert key mit item.Key
            int missing=item.Units-InCart(key);  // ↳ Initialisiert missing mit item.Units-InCart(key)
            if(missing<=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls missing<=0
            var p=RangeGoods[key];  // ↳ Initialisiert p mit RangeGoods[key]
            string off=SeasonBlock(key);  // ↳ Initialisiert off mit SeasonBlock(key)
            int stock=off==""?OnShelf(key):0;  // ↳ Initialisiert stock mit je nach off=="" entweder OnShelf(key) oder 0
            int fit=Math.Min(grams/p.Grams,ml/p.Millilitres);  // ↳ Initialisiert fit mit den kleineren Wert aus (grams/p.Grams,ml/p.Millilitres)
            var room=ReceivingSpace(p,jars);  // ↳ Initialisiert room mit ReceivingSpace(p,jars)
            int count=picks.Count>=WorkLimit-1?0:Math.Min(Math.Min(missing,room.Units),Math.Min(fit,stock));  // ↳ Initialisiert count mit je nach picks.Count>=WorkLimit-1 entweder 0 oder Math.Min(Math.Min…
            int available=count;  // ↳ Initialisiert available mit count
            int held=InCart(key);  // ↳ Initialisiert held mit InCart(key)
            decimal booked=held==0?0:ShelfPrice(key,held);  // ↳ Initialisiert booked mit je nach held==0 entweder 0 oder ShelfPrice(key…
            // Price the entire line again at each tier, including the packs already held.
            decimal increment=0;  // ↳ Behält nur den Aufpreis der aktuellen Auswahl, keine Preise über diese Vorschau hinaus.
            while(count>0){  // ↳ Prüft die vollständige Menge einschließlich bereits eingepackter Ware.
                increment=LineDifference(key,held+count,booked);  // ↳ Die Einkaufsroute verwendet dieselbe Centdifferenz wie die manuelle Entnahme.
                if(increment<=remaining)break;  // ↳ Genau dieser Betrag wird anschließend vom verfügbaren Budget abgezogen.
                count--;  // ↳ Prüft die nächstkleinere Menge.
            }  // ↳ Ende der Budgetprüfung.
            if(count<missing){  // ↳ Führt den Zweig aus, wenn count<missing
                var (reason,message)=picks.Count>=WorkLimit-1?(ShoppingBarrier.Queue,"Weitere Regale in der nächsten Runde."):  // ↳ Setzt var (reason,message) auf je nach picks.Count>=WorkLimit-1 entweder (ShoppingBarrier… oder count<available?…
                    count<available?(ShoppingBarrier.Budget,$"Budget reicht hier für {count} weitere."):  // ↳ Verknüpft die Teilausdrücke mit <
                    off!=""?(ShoppingBarrier.Season,off):  // ↳ Verknüpft die Teilausdrücke mit !=
                    count==room.Units?(room.Reason,room.Message):  // ↳ Verknüpft die Teilausdrücke mit ==
                    count==stock?(ShoppingBarrier.Stock,$"Nur {stock} am Regal. {RestockNote(key)}".TrimEnd()):  // ↳ Verknüpft die Teilausdrücke mit ==
                    (ShoppingBarrier.Cart,$"Es passen noch {count} in den Wagen.");  // ↳ Vervollständigt die Zuweisung an var (reason,message)
                var gap=new ShoppingGap(key,item.Units,held,count,reason,message);  // ↳ Initialisiert gap mit ein neues Objekt vom Typ ShoppingGap
                gaps.Add(gap);left+=gap.Open;  // ↳ Ergänzt gap in gaps
                if(shortage=="")shortage=p.Name+" · "+message;  // ↳ Setzt shortage auf p.Name+" · "+message, falls shortage==""
            }  // ↳ Ende von Bedingung count<missing
            if(count<=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls count<=0
            remaining-=increment;  // ↳ Verwendet den gerade geprüften Aufpreis ohne erneute Preisabfrage.
            grams-=count*p.Grams;ml-=count*p.Millilitres;  // ↳ Zieht count*p.Grams von grams ab
            if(p.Kind==SupplyKind.Küche)jars+=count;  // ↳ Ergänzt jars um count, falls p.Kind==SupplyKind.Küche
            picks.Add(new(key,count));  // ↳ Ergänzt new(key,count) in picks
        }  // ↳ Ende von Schleife über target
        // Group nearby stops without claiming a shortest tour. Distances and costs use
        // the same obstacle-aware paths, work durations and pace as the live orders.
        Cell at=Player.At;  // ↳ Initialisiert at mit Player.At
        bool Leg(TaskOrder task){  // ↳ Definiert die lokale Funktion Leg
            var segment=Map.Find(at,task.Goal);  // ↳ Initialisiert segment mit Map.Find(at,task.Goal)
            if(segment==null)return false;  // ↳ Liefert false, falls segment==null
            foreach(var next in segment){  // ↳ Verarbeitet jedes next aus segment
                metres+=Map.Distance(at,next);seconds+=Map.Cost(at,next);path.Add(next);at=next;  // ↳ Ergänzt metres um Map.Distance(at,next)
            }  // ↳ Ende von Schleife über segment
            seconds+=Length(task)/Rate(Player,task);  // ↳ Ergänzt seconds um Length(task)/Rate(Player,task)
            return true;  // ↳ Liefert true
        }  // ↳ Ende von Leg
        var byStop=picks.ToDictionary(p=>Hall.Bay(p.Key).Access);  // ↳ Initialisiert byStop mit picks.ToDictionary(p=>Hall.Bay(p.Key)…
        var goals=byStop.Keys.ToHashSet();  // ↳ Initialisiert goals mit byStop.Keys.ToHashSet()
        picks.Clear();  // ↳ Leert picks
        while(goals.Count>0){  // ↳ Wiederholt den Block, solange goals.Count>0
            if(Map.Nearest(at,goals) is not {} next)return FinishRoute("Regal nicht erreichbar.");  // ↳ Liefert FinishRoute("Regal nicht erreichbar."), falls Map.Nearest(at,goals) is not {} next
            goals.Remove(next);  // ↳ Entfernt next aus goals
            var line=byStop[next];  // ↳ Initialisiert line mit byStop[next]
            picks.Add(line);  // ↳ Ergänzt line in picks
            if(!Leg(PackAt(line)))return FinishRoute("Regal nicht erreichbar.");  // ↳ Liefert FinishRoute("Regal nicht erreichbar."), falls !Leg(PackAt(line))
            int pos=after.FindIndex(l=>l.Key==line.Key);  // ↳ Initialisiert pos mit after.FindIndex(l=>l.Key==line.Key)
            if(pos<0)after.Add(line);else after[pos]=new(line.Key,after[pos].Units+line.Units);  // ↳ Ergänzt line in after, falls pos<0
        }  // ↳ Ende von while-Schleife
        counter=AtCounter(after,yard);  // ↳ Setzt counter auf AtCounter(after,yard)
        if(left>0&&(!split||after.Count==0))return FinishRoute(shortage);  // ↳ Liefert FinishRoute(shortage), falls left>0&&(!split||after.Count==0)
        if(counter.Block!="")return FinishRoute(counter.Block);  // ↳ Liefert FinishRoute(counter.Block), falls counter.Block!=""
        if(picks.Count==0&&at==Hall.Checkout)return FinishRoute("Schon an der Kasse. Prüfe dort den Betrag.");  // ↳ Liefert FinishRoute("Schon an der Kasse. Prüfe…, falls picks.Count==0&&at==Hall.Checkout
        if(!Leg(new("walk",Hall.Checkout)))return FinishRoute("Kein Weg zur Kasse.");  // ↳ Liefert FinishRoute("Kein Weg zur Kasse."), falls !Leg(new("walk",Hall.Checkout))
        return FinishRoute("");  // ↳ Liefert FinishRoute("")
    }  // ↳ Ende von PlanShopping
    public Result StartShopping(ShoppingRoute preview){  // ↳ Definiert StartShopping mit Rückgabetyp Result
        if(preview is not {Block:"",Receipt:not null,Picks:not null})return No("Rundgang erneut prüfen.");  // ↳ Meldet die Ablehnung „Rundgang erneut prüfen.“, falls preview is not {Block:"",Receipt:not…
        var route=PlanShopping(preview.Yard,preview.Split,preview.NextOnly);  // ↳ Initialisiert route mit PlanShopping(preview.Yard,preview.Split…
        if(route.Block!="")return No(route.Block);  // ↳ Ruft No mit route.Block auf, falls route.Block!=""
        if(!route.Picks.SequenceEqual(preview.Picks)||!SameManifest(preview.Receipt,route.Receipt)||route.Left!=preview.Left||  // ↳ Meldet die Ablehnung „Einkauf geändert. Prüfe die Vorschau erneut.“, falls !route.Picks.SequenceEqual(preview.Picks…
           preview.Gaps==null||!route.Gaps.SequenceEqual(preview.Gaps))  // ↳ Verknüpft die Teilausdrücke mit ==
            return No("Einkauf geändert. Prüfe die Vorschau erneut.");  // ↳ Meldet die Ablehnung „Einkauf geändert. Prüfe die Vorschau erneut.“
        Retail().Cart=Cart! with{Yard=route.Yard,NextOnly=route.NextOnly};  // ↳ Setzt Retail().Cart auf eine Kopie von Cart! mit angepassten Werten
        Player.Jobs.AddRange(route.Picks.Select(PackAt));  // ↳ Ruft Player.Jobs.AddRange auf
        Player.Jobs.Add(new("walk",Hall.Checkout));  // ↳ Ergänzt new("walk",Hall.Checkout) in Player.Jobs
        Revision++;  // ↳ Erhöht Revision um eins
        RecordStep("round_started");  // ↳ Ruft RecordStep mit "round_started" auf
        return Yes($"{route.Picks.Length} Regalstopps · bitte an der Kasse selbst bezahlen.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von StartShopping
    internal bool ValidShelfQueue(List<TaskOrder> jobs){  // ↳ Definiert ValidShelfQueue mit Rückgabetyp bool
        if(Cart==null||jobs.Count==0||jobs.Count>WorkLimit)return false;  // ↳ Liefert false, falls Cart==null||jobs.Count==0||jobs…
        int n=jobs.Count;  // ↳ Initialisiert n mit jobs.Count
        if(n>1){  // ↳ Führt den Zweig aus, wenn n>1
            if(jobs[^1]!=new TaskOrder("walk",Hall.Checkout))return false;  // ↳ Liefert false, falls jobs[^1]!=new TaskOrder("walk",Hall…
            n--;  // ↳ Verringert n um eins
        }  // ↳ Ende von Bedingung n>1
        if(jobs[0].Tool=="give_back")return jobs.Count==1&&ValidShelfJob(jobs[0]);  // ↳ Liefert jobs.Count==1&&ValidShelfJob(jobs[0]), falls jobs[0].Tool=="give_back"
        HashSet<string> seen=[];  // ↳ Initialisiert seen mit []
        List<BasketLine> total=[..Cart.Lines];  // ↳ Initialisiert total mit [..Cart.Lines]
        for(int i=0;i<n;++i){  // ↳ Wiederholt den Schritt, solange i<n
            var j=jobs[i];  // ↳ Initialisiert j mit jobs[i]
            if(j.Tool!="take_pack"||!ValidShelfJob(j)||!seen.Add(j.K)||OnShelf(j.K)<j.Units)return false;  // ↳ Liefert false, falls j.Tool!="take_pack"||!ValidShelfJob(j…
            total.Add(new(j.K,j.Units));  // ↳ Ergänzt new(j.K,j.Units) in total
        }  // ↳ Ende von Zählschleife
        return LoadOf(Cart.Size,total).Fits;  // ↳ Liefert LoadOf(Cart.Size,total).Fits
    }  // ↳ Ende von ValidShelfQueue
}  // ↳ Ende von Valley
