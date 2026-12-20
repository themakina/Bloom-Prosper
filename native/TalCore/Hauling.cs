using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const decimal BarrowPrice=135;  // ↳ Initialisiert BarrowPrice mit 135
    public bool HasBarrow=>S.Barrow;  // ↳ HasBarrow liefert S.Barrow
    public const int HandLimit=6, BasketLimit=14, BarrowLimit=24;  // ↳ Legt HandLimit, BasketLimit, BarrowLimit vom Typ int an
    public const int BarrowKg=65;  // ↳ Zuladung der Schubkarre in Kilogramm, gilt für Fachmarktwege und den Kompost in der Karre.
    public int TransportLimit(bool staff)=>!staff&&HasBarrow&&WheelHolder==null?BarrowLimit:F.Up["bag"]==0?HandLimit:BasketLimit;  // ↳ TransportLimit liefert je nach !staff&&HasBarrow&&WheelH… entweder BarrowLimit oder F.Up["bag"]=…
    public int LoadLimit=>TransportLimit(false);  // ↳ LoadLimit liefert TransportLimit(false)
    public bool Carried(int lotId)=>S.Payload?.Contains(lotId)==true;  // ↳ Carried liefert S.Payload?.Contains(lotId)==true
    // Each entry identifies one unit of a lot. At most 24 entries are needed per load.
    int Free(Lot lot)=>lot.Store==0&&lot.Until>=F.Day?Uncommitted(lot):0;  // ↳ Markt und Stand holen nur haltbare, ungebundene Ware am Haus ab.
    public int AvailableStock(string key,int grade)=>S.Lots.Where(l=>l.K==key&&l.Q==grade).Sum(Free);  // ↳ AvailableStock liefert die Summe für S.Lots.Where(l=>l.K==key&&l.Q==grade)
    // ↳ Für den Verkauf sperrt eine vorgemerkte Küchenarbeit oder ein Imbiss die gesamte Güte.
    public int FreeForSale(Lot lot)=>IngredientHeld(lot.K,lot.Q)?0:Free(lot);  // ↳ Berücksichtigt zusätzlich Hauslager, Sperren und bereits unterwegs befindliche Teilmengen.
    public int FreeForSale(string key,int grade)=>IngredientHeld(key,grade)?0:AvailableStock(key,grade);  // ↳ Der Handel bietet nur freie Stücke einer Ware und Güte aus dem Haus an.
    public int FreeCooled(Lot lot)=>lot.Store>0&&lot.Until>=F.Day&&!IngredientHeld(lot.K,lot.Q)?Uncommitted(lot):0;  // ↳ Nur freie Ware aus dem Kühlraum kann direkt ins Dorf gehen.
    public StartStep? ColdSaleHint(string? key=null,int grade=-1){  // ↳ Wählt für Einstieg und Handel die zuerst fällige freie Kühlcharge.
        var lot=S.Lots.Where(l=>(key==null||l.K==key&&l.Q==grade)&&FreeCooled(l)>0)  // ↳ Im Handel gelten die gewählte Ware und ihre Güte.
            .MinBy(l=>(l.Until,l.Id));  // ↳ Gleich lange haltbare Chargen werden in stabiler Reihenfolge angeboten.
        if(lot==null)return null;  // ↳ Ohne freie Charge gibt es kein Lieferziel.
        int free=Uncommitted(lot);  // ↳ Nennt nur die freie Menge dieser einen Charge.
        string date=lot.Until==F.Day?"nur noch heute":$"bis Tag {lot.Until}";  // ↳ Das Ablaufdatum gilt auch für eine Rückfahrt ins Haus.
        return new(StartStage.Stock,"freight",$"{free} Stück in der Kühlzelle",  // ↳ Die Marktmenge bleibt dabei null.
            $"{Content.Goods[lot.K].Name} · Charge #{lot.Id} hält {date}. Prüfe die Lieferung ins Dorf. Für den Markt erst ins Haus umlagern.",  // ↳ Beide Wege erfordern eine Bestätigung.
            Site:lot.Store,Units:free){SaleLot=lot.Id};  // ↳ Behält Lagerort und Charge auch bei mehreren Kühlzellen zusammen.
    }  // ↳ Die Auskunft legt weder Ware noch Personal fest.
    public Shipment? ColdShipment(StartStep step,bool staff=false){  // ↳ Prüft die angezeigte Charge für die gewählte Transportperson erneut.
        if(step.Tool!="freight"||step.Site<=0||FindLot(step.SaleLot) is not {} lot||lot.Store!=step.Site||  // ↳ Wechselt bei Umlagerung nicht still auf andere Ware.
            FreeCooled(lot)<=0)return null;  // ↳ Zwischenzeitlich verbrauchte oder gesperrte Zutaten bleiben geschützt.
        int count=Math.Min(step.Units,Math.Min(TransportLimit(staff),Uncommitted(lot)));  // ↳ Die Vorschau überschreitet weder Hinweis noch aktuelle Traglast.
        return count>0?new Shipment(lot.Store,Village,count,staff,lot.Id):null;  // ↳ Nur der spätere Auftrag startet eine Fahrt.
    }  // ↳ Der Vergleich nutzt die vorhandene Tourplanung.
    public (string K,int Q)? SaleFromBed(int bed){  // ↳ Wählt nur Ware und Güte vor, keine Herkunftsbeschränkung.
        if(By(bed) is not {Grows:true,Owner:0}||F.Find(bed) is not {} tile)return null;  // ↳ Nur eigene Anbauflächen liefern eine Vorauswahl.
        var key=tile.Crop.Length>0?tile.Crop:tile.Last;  // ↳ Aktuelle Kultur oder Vorfrucht als Suchbegriff, niemals als Nachweis der Beetherkunft.
        if(key.Length==0)return null;  // ↳ Ein ungenutztes Beet liefert keine Vorauswahl.
        var first=S.Lots.Where(l=>l.K==key).OrderBy(l=>FreeForSale(l)==0).ThenBy(l=>l.Until).ThenBy(l=>l.Id).FirstOrDefault();  // ↳ Die früheste freie Güte bevorzugen, wie beim Zusammenstellen der Ladung.
        return (key,first?.Q??-1);  // ↳ Ohne passenden Vorrat keine fremde Ware automatisch anbieten.
    }  // ↳ Ende der Vorauswahl für den Handel.
    internal List<int> Allocate(string key,int grade,int units)  // ↳ Definiert Allocate mit Rückgabetyp List<int>
    {  // ↳ Beginn von Allocate
        List<int> chosen=[];  // ↳ Initialisiert chosen mit []
        foreach(var lot in S.Lots.Where(l=>l.K==key&&l.Q==grade).OrderBy(l=>l.Until).ThenBy(l=>l.Id)){  // ↳ Verarbeitet jedes lot aus S.Lots.Where(l=>l.K==key&&l.Q==grade)…
            int take=Math.Min(units-chosen.Count,Free(lot));  // ↳ Initialisiert take mit den kleineren Wert aus (units-chosen.Count,Free(lot))
            for(int i=0;i<take;i++)chosen.Add(lot.Id);  // ↳ Wiederholt den Schritt, solange i<take
            if(chosen.Count==units)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls chosen.Count==units
        }  // ↳ Ende von Schleife über S.Lots.Where(l=>l.K==key&&l…
        return chosen;  // ↳ Liefert chosen
    }  // ↳ Ende von Allocate
    void Consume(List<int> ids)  // ↳ Definiert die Aktion Consume
    {  // ↳ Beginn von Consume
        foreach(var group in ids.GroupBy(id=>id)){  // ↳ Verarbeitet jedes group aus ids.GroupBy(id=>id)
            int index=S.Lots.FindIndex(l=>l.Id==group.Key);  // ↳ Initialisiert index mit S.Lots.FindIndex(l=>l.Id==group.Key)
            var lot=S.Lots[index];  // ↳ Initialisiert lot mit S.Lots[index]
            int rest=lot.N-group.Count();  // ↳ Initialisiert rest mit lot.N-group.Count()
            if(rest<0)throw new InvalidOperationException("Fehlende Warencharge.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls rest<0
            if(rest==0)S.Lots.RemoveAt(index);  // ↳ Ruft S.Lots.RemoveAt mit index auf, falls rest==0
            else S.Lots[index]=lot with{N=rest};  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Schleife über ids.GroupBy(id=>id)
    }  // ↳ Ende von Consume
    internal bool ValidDispatch()  // ↳ Definiert ValidDispatch mit Rückgabetyp bool
    {  // ↳ Beginn von ValidDispatch
        Dictionary<int,int> taken=[];  // ↳ Initialisiert taken mit []
        foreach(var a in S.People){  // ↳ Verarbeitet jedes a aus S.People
            var deliveries=a.Jobs.Where(j=>j.Tool is "sell" or "return").ToList();  // ↳ Initialisiert deliveries mit eine Liste aus a.Jobs.Where(j=>j.Tool is "sell" or…
            if(deliveries.Count==0){  // ↳ Führt den Zweig aus, wenn deliveries.Count==0
                if(a.Dispatch!=null)return false;  // ↳ Liefert false, falls a.Dispatch!=null
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung deliveries.Count==0
            if(a.Id>=2||deliveries.Count!=1||a.Dispatch==null)return false;  // ↳ Liefert false, falls a.Id>=2||deliveries.Count!=1||a.Dispatch…
            var order=deliveries[0];  // ↳ Initialisiert order mit deliveries[0]
            if(order.Units<1||order.Units>TransportLimit(a==Helper)||a.Dispatch.Count!=order.Units)return false;  // ↳ Liefert false, falls order.Units<1||order…
            foreach(var id in a.Dispatch){  // ↳ Verarbeitet jedes id aus a.Dispatch
                var lot=S.Lots.Find(l=>l.Id==id);  // ↳ Initialisiert lot mit S.Lots.Find(l=>l.Id==id)
                if(lot==null||lot.K!=order.K||lot.Q!=order.Q||lot.Store!=0||lot.HeldSince>0||Carried(id))return false;  // ↳ Liefert false, falls lot==null||lot.K!=order.K||lot.Q!=order…
                if(order.RegionalPrice&&order.Agreed>0&&lot.Day>=F.Day)return false;  // ↳ Beim Festschreiben um Mitternacht muss bereits jedes Stück der Regionalzusage vorhanden sein.
                taken[id]=taken.GetValueOrDefault(id)+1;  // ↳ Setzt taken[id] auf taken.GetValueOrDefault(id)+1
                if(taken[id]>lot.N)return false;  // ↳ Liefert false, falls taken[id]>lot.N
            }  // ↳ Ende von Schleife über a.Dispatch
        }  // ↳ Ende von Schleife über S.People
        return true;  // ↳ Liefert true
    }  // ↳ Ende von ValidDispatch
    public int InHand=>S.Payload==null?0:S.Lots.Where(l=>Carried(l.Id)).Sum(l=>l.N);  // ↳ InHand liefert je nach S.Payload==null entweder 0 oder S.Lots.Where(l…
    public Lot? InBasket=>S.Payload==null?null:S.Lots.Find(l=>Carried(l.Id));  // ↳ InBasket liefert je nach S.Payload==null entweder null oder S.Lots.Find(l…
    public Result BuyBarrow()  // ↳ Definiert BuyBarrow mit Rückgabetyp Result
    {  // ↳ Beginn von BuyBarrow
        if(HasBarrow)return No("Du hast bereits eine Schubkarre.");  // ↳ Meldet die Ablehnung „Du hast bereits eine Schubkarre.“, falls HasBarrow
        if(Busy||Player.Next!=null)return No("Beende zuerst den laufenden Auftrag.");  // ↳ Meldet die Ablehnung „Beende zuerst den laufenden Auftrag.“, falls Busy||Player.Next!=null
        if(F.Money<BarrowPrice)return No($"Es fehlen {Euro.Show(BarrowPrice-F.Money)} für die Schubkarre.");  // ↳ Ruft No auf, falls F.Money<BarrowPrice
        Pay("Ausrüstung",BarrowPrice,"barrow");  // ↳ Ruft Pay auf
        S.Barrow=true;Revision++;  // ↳ Setzt S.Barrow auf true
        return Yes($"Schubkarre   ·   bis zu 24 Stück je Weg   ·   −{Euro.Show(BarrowPrice)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von BuyBarrow

    // Incoming lots occupy their storage space immediately, but may be sold only after delivery.
    // A row of harvest jobs fills a single basket until the next complete harvest no longer fits.
    internal TaskOrder ReturnToStore()=>new("deliver",Home.Door,Home.Id,InBasket!.K,Units:InHand);  // ↳ ReturnToStore liefert eine neue Instanz mit ("deliver",Home.Door,Home.Id,InBasket!.K…
    void AfterHarvest(TaskOrder finished,int previous,bool success)  // ↳ Definiert die Aktion AfterHarvest
    {  // ↳ Beginn von AfterHarvest
        if(success&&S.Lots.Count>previous){  // ↳ Führt den Zweig aus, wenn success&&S.Lots.Count>previous
            S.Payload??=[];  // ↳ Setzt S.Payload nur dann auf [], wenn der Wert fehlt
            for(int i=previous;i<S.Lots.Count;i++)S.Payload.Add(S.Lots[i].Id);  // ↳ Wiederholt den Schritt, solange i<S.Lots.Count
        }  // ↳ Ende von Bedingung success&&S.Lots.Count>previous
        if(S.Payload==null)return;  // ↳ Beendet den Aufruf, falls S.Payload==null
        if(finished.Tool=="hen_collect"&&S.Flocks.Single(f=>f.Id==finished.Id).Eggs.Count>0)  // ↳ Ruft Player.Jobs.Insert auf, falls finished.Tool=="hen_collect"&&S.Flocks…
            Player.Jobs.Insert(0,finished);  // ↳ Ruft Player.Jobs.Insert auf
        if(success&&finished.Tool=="harvest"&&F.Find(finished.Id) is {RemainingCrop:>0}&&Capacity>Stock)  // ↳ Ruft Player.Jobs.Insert auf, falls success&&finished.Tool=="harvest"&&F…
            Player.Jobs.Insert(0,finished);  // ↳ Ruft Player.Jobs.Insert auf
        if(ContinueRow())return;  // ↳ Beendet den Aufruf, falls ContinueRow()
        Player.Jobs.Insert(0,ReturnToStore());  // ↳ Ruft Player.Jobs.Insert auf
    }  // ↳ Ende von AfterHarvest
    // Each picking keeps the existing lot and carrier limits. A large bed
    // stays ripe until the final picking, even across a cancelled delivery.
    internal int Picking(Tile t){  // ↳ Definiert Picking mit Rückgabetyp int
        int n=Game.HarvestUnits(t);  // ↳ Initialisiert n mit Game.HarvestUnits(t)
        if(t.SquareMetres<=4||n==0)return n;  // ↳ Liefert n, falls t.SquareMetres<=4||n==0
        return Math.Min(n,Math.Min(HandLimit,Planting.For(Content.Goods[t.Crop],1).Yield+YieldRoom(t.Crop)));  // ↳ Liefert den kleineren Wert aus (n,Math.Min(HandLimit,Planting.For(Content…
    }  // ↳ Ende von Picking
    internal (string goods,int units) ReadyLoad(TaskOrder j){  // ↳ Definiert ReadyLoad mit Rückgabetyp (string goods,int units)
        if(j.Tool=="harvest"&&F.Find(j.Id) is {Ready:true} bed)  // ↳ Liefert (bed.Crop,Picking(bed)), falls j.Tool=="harvest"&&F.Find(j.Id) is…
            return (bed.Crop,Picking(bed));  // ↳ Liefert (bed.Crop,Picking(bed))
        if(j.Tool=="pick"&&Fruit(j.Id) is {Fruit:>0} tree)return (FruitOf(By(j.Id)?.Cultivar).Key,tree.Fruit);  // ↳ Liefert (FruitOf(By(j.Id)?.Cultivar).Key,tree…, falls j.Tool=="pick"&&Fruit(j.Id) is…
        return ("",0);  // ↳ Liefert ("",0)
    }  // ↳ Ende von ReadyLoad
    internal bool FitsNext(TaskOrder? next,int carried,int limit,int free){  // ↳ Definiert FitsNext mit Rückgabetyp bool
        if(next is not {Tool:"harvest"})return false;  // ↳ Liefert false, falls next is not {Tool:"harvest"}
        int n=ReadyLoad(next).units;  // ↳ Initialisiert n mit ReadyLoad(next).units
        return n>0&&n<=free&&n+carried<=limit;  // ↳ Liefert n>0&&n<=free&&n+carried<=limit
    }  // ↳ Ende von FitsNext
    internal bool ContinueRow()=>FitsNext(Player.Jobs.FirstOrDefault(),InHand,LoadLimit,Capacity-Stock);  // ↳ ContinueRow liefert FitsNext(Player.Jobs.FirstOrDefault()…
    // Used after a change of plan or a rollover. Never drop a real load along
    // with an omitted task, nor interrupt a footstep or a delivery already issued.
    internal void SecureLoad(){  // ↳ Definiert die Aktion SecureLoad
        if(S.Payload==null||Player.Jobs.FirstOrDefault()?.Tool=="deliver"||ContinueRow())return;  // ↳ Beendet den Aufruf, falls S.Payload==null||Player.Jobs…
        Player.Jobs.Insert(0,ReturnToStore());  // ↳ Ruft Player.Jobs.Insert auf
        Player.Work=0;Player.Road.Clear();  // ↳ Setzt Player.Work auf 0
    }  // ↳ Ende von SecureLoad
    internal bool ValidPayload()  // ↳ Definiert ValidPayload mit Rückgabetyp bool
    {  // ↳ Beginn von ValidPayload
        var queued=Player.Jobs.Where(j=>j.Tool=="deliver").ToArray();  // ↳ Initialisiert queued mit ein Array aus Player.Jobs.Where(j=>j.Tool=="deliver")
        if(S.Payload==null)return queued.Length==0;  // ↳ Liefert queued.Length==0, falls S.Payload==null
        var ids=S.Payload;  // ↳ Initialisiert ids mit S.Payload
        if(ids.Count==0||ids.Count>LoadLimit||ids.Distinct().Count()!=ids.Count)return false;  // ↳ Liefert false, falls ids.Count==0||ids.Count>LoadLimit||ids…
        if(!S.Lots.Where(l=>Carried(l.Id)).Select(l=>l.Id).SequenceEqual(ids)||InHand>LoadLimit||S.Lots.Any(l=>l.HeldSince>0&&Carried(l.Id)))return false;  // ↳ Liefert false, falls !S.Lots.Where(l=>Carried(l.Id)).Select(l…
        return queued.Length==1&&Player.Jobs[0]==queued[0]&&queued[0]==ReturnToStore()||  // ↳ Liefert queued.Length==1&&Player.Jobs[0]==queued[0…
               queued.Length==0&&ContinueRow();  // ↳ Verknüpft die Teilausdrücke mit &&
    }  // ↳ Ende von ValidPayload
}  // ↳ Ende von Valley
