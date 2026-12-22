using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Back kennzeichnet den Rückweg unbenutzter Ware vom Hauslager zum Fachmarkt (Returns.cs).
public enum CargoLeg { Shopping, Direct, FromHome, ToHome, Back }  // ↳ Definiert die Aufzählung CargoLeg

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public static int BarrowGrams=>Dimensions(BarrowLimit).Kg*1000;  // ↳ Die gleiche Gewichtsgrenze wie für die Packfolge am Fachmarkt verwenden
    internal int PartInventory(string key){  // ↳ Definiert PartInventory mit Rückgabetyp int
        if(S.Retail is not {} shop)return 0;  // ↳ Liefert 0, falls S.Retail is not {} shop
        int n=shop.Shelves.GetValueOrDefault(key)?.Received??0;  // ↳ Initialisiert n mit shop.Shelves… oder ersatzweise 0
        if(shop.Built!=null)  // ↳ Führt den Zweig aus, wenn shop.Built!=null
            foreach(var (kind,count) in shop.Built)n-=Buildings[kind].Counts.GetValueOrDefault(key)*count;  // ↳ Setzt PartInventory fort
        if(shop.Works!=null)  // ↳ Führt den Zweig aus, wenn shop.Works!=null
            foreach(var site in shop.Works.Values)n-=site.Delivered.GetValueOrDefault(key);  // ↳ Verarbeitet jedes site aus shop.Works.Values
        if(shop.Order is {OnBoard:>0,FromShop:false} move)n-=InShipment(move,key,move.Delivered,move.OnBoard);  // ↳ Zieht InShipment(move,key,move… von n ab, falls shop.Order is {OnBoard:>0…
        n-=FittedParts(key);  // ↳ Eingebaute Teile und die für einen vorgemerkten Einbau zurückgelegten fehlen im Hauslager.
        return n;  // ↳ Liefert n
    }  // ↳ Ende von PartInventory

    Site Pickup(CollectOrder o)=>o.Leg switch{  // ↳ Pickup liefert den passenden Fall für o.Leg
        CargoLeg.FromHome or CargoLeg.Back=>Home,CargoLeg.ToHome=>By(o.Yard)!,_=>Market  // ↳ Für CargoLeg.FromHome or… gilt Home
    };  // ↳ Ende von Pickup
    Site DestinationOf(CollectOrder o)=>o.Leg is CargoLeg.Direct or CargoLeg.FromHome?By(o.Yard)!:o.Leg==CargoLeg.Back?Market:Home;  // ↳ DestinationOf liefert je nach o.Leg is CargoLeg.Direct… entweder By(o.Yard)! oder o.Leg==CargoLeg…
    public string JourneyName(CargoLeg leg,int yard){  // ↳ Definiert JourneyName mit Rückgabetyp string
        if(leg==CargoLeg.Back)return "Hauslager → Fachmarkt";  // ↳ Liefert "Hauslager → Fachmarkt", falls leg==CargoLeg.Back
        string name=By(yard)?.BuildAs is {} kind?Spec.All[kind].Name+" № "+yard:"Baustelle";  // ↳ Initialisiert name mit je nach By(yard)?.BuildAs is {}… entweder Spec.All[kind]… oder "Baustelle"
        return leg switch{  // ↳ Liefert den passenden Fall für leg
            CargoLeg.Direct=>"Fachmarkt → "+name,  // ↳ Für CargoLeg.Direct gilt "Fachmarkt → "+name
            CargoLeg.FromHome=>"Hauslager → "+name,  // ↳ Für CargoLeg.FromHome gilt "Hauslager → "+name
            CargoLeg.ToHome=>name+" → Hauslager",  // ↳ Für CargoLeg.ToHome gilt name+" → Hauslager"
            _=>"Fachmarkt → Hauslager"  // ↳ Für _ gilt "Fachmarkt → Hauslager"
        };  // ↳ Ende von JourneyName
    }  // ↳ Ende von JourneyName

    string FitsProject(CollectOrder o){  // ↳ Definiert FitsProject mit Rückgabetyp string
        if(!Enum.IsDefined(o.Leg))return "Transportart prüfen.";  // ↳ Liefert "Transportart prüfen.", falls !Enum.IsDefined(o.Leg)
        if(o.Leg==CargoLeg.Shopping)return o.Yard==0?"":"Ziel der Bestellung prüfen.";  // ↳ Liefert je nach o.Yard==0 entweder "" oder "Ziel der…, falls o.Leg==CargoLeg.Shopping
        if(o.Leg==CargoLeg.Back)return FitsReturn(o);  // ↳ Liefert FitsReturn(o), falls o.Leg==CargoLeg.Back
        if(By(o.Yard) is not {Kind:"yard"} yard||WorkAt(o.Yard) is not {} state)return "Baustelle nicht verfügbar.";  // ↳ Liefert "Baustelle nicht verfügbar.", falls By(o.Yard) is not {Kind:"yard"}…
        if(Player.Jobs.Any(j=>j.Id==yard.Id&&AssemblyJob(j.Tool)))return "Die Montage läuft noch.";  // ↳ Liefert "Die Montage läuft noch.", falls Player.Jobs.Any(j=>j.Id==yard…
        var recipe=Buildings[yard.BuildAs!];  // ↳ Initialisiert recipe mit Buildings[yard.BuildAs!]
        foreach(var (line,_,n) in o.Slice(o.Delivered,o.Total())){  // ↳ Setzt FitsProject fort
            string k=line.Key;  // ↳ Initialisiert k mit line.Key
            if(!recipe.Counts.TryGetValue(k,out int needed))return "Nur passende Baustoffe direkt zur Baustelle liefern.";  // ↳ Liefert "Nur passende Baustoffe direkt zur…, falls !recipe.Counts.TryGetValue(k,out int…
            int at=state.Delivered.GetValueOrDefault(k);  // ↳ Initialisiert at mit state.Delivered.GetValueOrDefault(k)
            int moving=InShipment(o,k,o.Delivered,o.OnBoard);  // ↳ Initialisiert moving mit InShipment(o,k,o.Delivered,o.OnBoard)
            if(o.Leg==CargoLeg.ToHome){  // ↳ Führt den Zweig aus, wenn o.Leg==CargoLeg.ToHome
                if(n-moving>at-Fitted(yard,k,state.Steps))return "Nur loses Material kann zurück ins Lager.";  // ↳ Liefert "Nur loses Material kann zurück ins Lager…, falls n-moving>at-Fitted(yard,k,state.Steps)
            }else{  // ↳ Ende von Bedingung o.Leg==CargoLeg.ToHome
                if(n>needed*yard.Modules-at)return "Die Menge überschreitet den restlichen Baubedarf.";  // ↳ Liefert "Die Menge überschreitet den restlichen…, falls n>needed*yard.Modules-at
                if(o.Leg==CargoLeg.FromHome&&n-moving>PartInventory(k))return "Baumaterial fehlt im Hauslager.";  // ↳ Liefert "Baumaterial fehlt im Hauslager.", falls o.Leg==CargoLeg.FromHome&&n-moving>PartI…
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von FitsProject
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von FitsProject

    static int NeededPacks(PartCount p,bool nextOnly)=>  // ↳ NeededPacks liefert den größeren Wert aus (0,nextOnly?p.Next-p.Staged-p.Held-p…
        Math.Max(0,nextOnly?p.Next-p.Staged-p.Held-p.OnRoute-p.Home-p.Purchased:p.Buy);  // ↳ Ruft Math.Max auf
    // Only the missing packs go on a purchase list. A saved shopping list is never overwritten.
    public BasketLine[] ShoppingFor(int id,bool nextOnly=false){  // ↳ Definiert ShoppingFor mit Rückgabetyp BasketLine[]
        if(By(id) is not {Kind:"yard"} b)return [];  // ↳ Liefert [], falls By(id) is not {Kind:"yard"} b
        var parts=ConstructionPlan(b).Parts;  // ↳ Initialisiert parts mit ConstructionPlan(b).Parts
        return parts.Select(p=>{  // ↳ Liefert ein Array aus parts.Select(p=>{ int units=NeededPacks(p…
            int units=NeededPacks(p,nextOnly);  // ↳ Initialisiert units mit NeededPacks(p,nextOnly)
            return new BasketLine(p.Key,Math.Min(units,OnShelf(p.Key)));  // ↳ Liefert ein neues Objekt vom Typ BasketLine
        }).Where(x=>x.Units>0).ToArray();  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von ShoppingFor
    public SupplyOffer QuoteForSite(int id,IEnumerable<BasketLine> lines)=>QuoteForSite(id,lines,0);  // ↳ QuoteForSite liefert QuoteForSite(id,lines,0)
    public SupplyOffer QuoteForSite(int id,IEnumerable<BasketLine> lines,decimal reserve){  // ↳ Definiert QuoteForSite mit Rückgabetyp SupplyOffer
        var offer=QuoteBasket(lines) with{Yard=id,Leg=CargoLeg.Direct,Reserve=reserve};  // ↳ Initialisiert offer mit eine Kopie von QuoteBasket(lines) mit angepassten Werten
        if(offer.Block!="")return offer;  // ↳ Liefert offer, falls offer.Block!=""
        if(!Euro.Valid(reserve))return offer with{Block="Rücklage prüfen."};  // ↳ Liefert eine Kopie von offer mit angepassten Werten, falls !Euro.Valid(reserve)
        if(reserve+offer.Cost>F.Money)  // ↳ Liefert eine Kopie von offer mit angepassten Werten, falls reserve+offer.Cost>F.Money
            return offer with{Block=$"Für die Rücklage fehlen {Euro.Show(offer.Cost+reserve-F.Money)}. Menge verringern."};  // ↳ Liefert eine Kopie von offer mit angepassten Werten
        return offer with{Block=FitsProject(Manifest(offer))};  // ↳ Liefert eine Kopie von offer mit angepassten Werten
    }  // ↳ Ende von QuoteForSite
    static CollectOrder Manifest(SupplyOffer draft)=>new(){Lines=[..draft.Lines],Leg=draft.Leg,Yard=draft.Yard,InHall=draft.InHall};  // ↳ Manifest liefert eine neue Instanz mit ()
    public SupplyOffer QuoteTransfer(int id,bool back=false,bool nextOnly=false){  // ↳ Definiert QuoteTransfer mit Rückgabetyp SupplyOffer
        var leg=back?CargoLeg.ToHome:CargoLeg.FromHome;  // ↳ Initialisiert leg mit je nach back entweder CargoLeg.ToHome oder CargoLeg.FromHome
        SupplyOffer Block(string why)=>new SupplyOffer([],0,0,0,why){Yard=id,Leg=leg};  // ↳ Definiert die lokale Funktion Block
        if(PendingPurchase!=null)return Block("Erst die offene Lieferung abschließen.");  // ↳ Liefert Block("Erst die offene Lieferung…, falls PendingPurchase!=null
        if(By(id) is not {Kind:"yard"} b)return Block("Baustelle fehlt.");  // ↳ Liefert Block("Baustelle fehlt."), falls By(id) is not {Kind:"yard"} b
        var parts=ConstructionPlan(b).Parts;  // ↳ Initialisiert parts mit ConstructionPlan(b).Parts
        var rows=parts.Select(p=>new ReceiptLine(p.Key,back?p.Staged:  // ↳ Initialisiert rows mit ein Array aus parts.Select(p=>new ReceiptLine(p.Key…
                Math.Min(p.Home,nextOnly?p.Next-p.Staged:p.Missing),0)).Where(x=>x.Units>0).ToArray();  // ↳ Ruft Math.Min auf
        if(rows.Length==0)return Block(back?"Kein loses Material vor Ort.":"Kein benötigtes Material im Hauslager.");  // ↳ Liefert Block(back?"Kein loses Material vor Ort…, falls rows.Length==0
        var proposal=new SupplyOffer(rows,0,rows.Sum(l=>RangeGoods[l.Key].Grams*l.Units),  // ↳ Initialisiert proposal mit ein neues Objekt vom Typ SupplyOffer
            rows.Sum(l=>RangeGoods[l.Key].Millilitres*l.Units),""){Yard=id,Leg=leg};  // ↳ Übergibt rows.Sum(l=>RangeGoods[l.Key]…
        return proposal with{Block=FitsProject(Manifest(proposal))};  // ↳ Liefert eine Kopie von proposal mit angepassten Werten
    }  // ↳ Ende von QuoteTransfer

    static bool SameDocuments<T>(IReadOnlyList<T>? a,IReadOnlyList<T>? b) where T:class=>  // ↳ Eine erneut aufgegebene Bestellung kann denselben Preis und dieselbe Menge haben.
        ReferenceEquals(a,b)||a!=null&&b!=null&&a.SequenceEqual(b,ReferenceEqualityComparer.Instance);  // ↳ Vergleicht die tatsächlichen Belege. Nach dem Laden entsteht eine neue Vorschau.
    static bool SameManifest(SupplyOffer a,SupplyOffer b)=>a.Block==""&&b.Block==""&&a.Yard==b.Yard&&  // ↳ SameManifest liefert a.Block==""&&b.Block==""&&a.Yard==b.Yard&&…
        a.Leg==b.Leg&&a.InHall==b.InHall&&a.Reserve==b.Reserve&&a.Cost==b.Cost&&a.Grams==b.Grams&&a.Millilitres==b.Millilitres&&  // ↳ Verknüpft die Teilausdrücke mit ==
        SameDocuments(a.Reservations,b.Reservations)&&SameDocuments(a.Receipts,b.Receipts)&&  // ↳ Sperrt auch den Wechsel zwischen gleich teurem Hallenkauf und Abholung.
        a.Lines!=null&&a.Lines.SequenceEqual(b.Lines);  // ↳ Verknüpft die Teilausdrücke mit !=
    public Result MoveParts(SupplyOffer proposal,bool staff=false,bool repeat=true,bool nextOnly=false){  // ↳ Definiert MoveParts mit Rückgabetyp Result
        if(proposal==null||proposal.Leg is not (CargoLeg.FromHome or CargoLeg.ToHome))return No("Lieferschein prüfen.");  // ↳ Meldet die Ablehnung „Lieferschein prüfen.“, falls proposal==null||proposal.Leg is not…
        var preview=QuoteTransfer(proposal.Yard,proposal.Leg==CargoLeg.ToHome,nextOnly);  // ↳ Initialisiert preview mit QuoteTransfer(proposal.Yard,proposal.Leg=…
        if(preview.Block!="")return No(preview.Block);  // ↳ Ruft No mit preview.Block auf, falls preview.Block!=""
        if(!SameManifest(proposal,preview))return No("Bestand oder Ziel hat sich geändert. Transport neu prüfen.");  // ↳ Meldet die Ablehnung „Bestand oder Ziel hat sich geändert. Transport neu prüfen.“, falls !SameManifest(proposal,preview)
        var journey=EstimateHaul(preview,staff);  // ↳ Initialisiert journey mit EstimateHaul(preview,staff)
        if(journey.Block!="")return No(journey.Block);  // ↳ Ruft No mit journey.Block auf, falls journey.Block!=""
        var order=Manifest(preview);  // ↳ Initialisiert order mit Manifest(preview)
        order.Day=F.Day;order.Repeat=repeat;  // ↳ Setzt order.Day auf F.Day
        S.Retail!.Order=order;  // ↳ Setzt S.Retail!.Order auf order
        StartLoad(staff?Helper:Player,order);  // ↳ Ruft StartLoad auf
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes(JourneyName(order.Leg,order.Yard)+" · Transport begonnen.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von MoveParts

    public Result EndTransfer(){  // ↳ Definiert EndTransfer mit Rückgabetyp Result
        if(PendingPurchase is not {Carrier:-1,FromShop:false})return No("Nur pausierte Hoftransporte können beendet werden.");  // ↳ Meldet die Ablehnung „Nur pausierte Hoftransporte können beendet werden.“, falls PendingPurchase is not {Carrier:-1…
        bool back=Returning;  // ↳ Initialisiert back mit Returning
        S.Retail!.Order=null;Revision++;  // ↳ Setzt S.Retail!.Order auf null
        return Yes(back?"Rückgabe beendet. Was noch im Hauslager liegt, bleibt dort.":"Restliche Wege entfallen. Bereits entladene Ware bleibt vor Ort.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von EndTransfer

    // All uninstalled material belongs to exactly one of three places: depot, site or carrier.
    void PickUpParts(CollectOrder o){  // ↳ Definiert die Aktion PickUpParts
        if(o.Leg!=CargoLeg.ToHome)return;  // ↳ Beendet den Aufruf, falls o.Leg!=CargoLeg.ToHome
        var stock=WorkAt(o.Yard)!.Delivered;  // ↳ Initialisiert stock mit WorkAt(o.Yard)!.Delivered
        foreach(var (l,_,count) in o.Slice(o.Delivered,o.OnBoard)){  // ↳ Setzt PickUpParts fort
            stock[l.Key]-=count;  // ↳ Zieht count von stock[l.Key] ab
            if(stock[l.Key]==0)stock.Remove(l.Key);  // ↳ Entfernt l.Key aus stock, falls stock[l.Key]==0
        }  // ↳ Ende von PickUpParts
    }  // ↳ Ende von PickUpParts
    void PutDownParts(CollectOrder o,string key,int count){  // ↳ Definiert die Aktion PutDownParts
        if(o.Leg is not (CargoLeg.Direct or CargoLeg.FromHome))return;  // ↳ Beendet den Aufruf, falls o.Leg is not (CargoLeg.Direct or…
        var stock=WorkAt(o.Yard)!.Delivered;  // ↳ Initialisiert stock mit WorkAt(o.Yard)!.Delivered
        stock[key]=stock.GetValueOrDefault(key)+count;  // ↳ Setzt stock[key] auf stock.GetValueOrDefault(key)+count
    }  // ↳ Ende von PutDownParts

    bool ValidWorks(){  // ↳ Definiert ValidWorks mit Rückgabetyp bool
        var shop=S.Retail;  // ↳ Initialisiert shop mit S.Retail
        if((shop?.Works?.Count??0)!=S.Sites.Count(b=>b.Kind=="yard"))return false;  // ↳ Liefert false, falls (shop?.Works?.Count??0)!=S.Sites.Count(b…
        if(shop?.Built!=null)foreach(var (kind,n) in shop.Built)  // ↳ Führt den Zweig aus, wenn shop?.Built!=null
            if(!Buildings.ContainsKey(kind)||n is <=0 or >100_000_000)return false;  // ↳ Liefert false, falls !Buildings.ContainsKey(kind)||n is <=0…
        if(shop?.Works!=null)foreach(var (id,state) in shop.Works){  // ↳ Führt den Zweig aus, wenn shop?.Works!=null
            if(state==null||By(id) is not {Kind:"yard",Owner:0,BuildAs:{} kind} b||  // ↳ Liefert false, falls state==null||By(id) is not {Kind:"yard"…
                state.Steps<0||state.Steps>=3*b.Modules||state.Delivered==null)return false;  // ↳ Verknüpft die Teilausdrücke mit <
            var parts=Buildings[kind].Counts;  // ↳ Initialisiert parts mit Buildings[kind].Counts
            if(state.Delivered.Keys.Any(k=>!parts.ContainsKey(k)))return false;  // ↳ Liefert false, falls state.Delivered.Keys.Any(k=>!parts…
            foreach(var (k,n) in parts){  // ↳ Setzt ValidWorks fort
                int stock=state.Delivered.GetValueOrDefault(k);  // ↳ Initialisiert stock mit state.Delivered.GetValueOrDefault(k)
                if(stock<Fitted(b,k,state.Steps)||stock>n*b.Modules||stock==0&&state.Delivered.ContainsKey(k))return false;  // ↳ Liefert false, falls stock<Fitted(b,k,state.Steps)||stock>n*b…
            }  // ↳ Ende von Bedingung shop?.Works!=null
        }  // ↳ Ende von Bedingung shop?.Works!=null
        return true;  // ↳ Liefert true
    }  // ↳ Ende von ValidWorks
}  // ↳ Ende von Valley
