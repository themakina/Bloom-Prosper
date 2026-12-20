using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-065.10 and BP-065.11 · A household walks to the rack, takes its packs and joins the line at the till.
// Packs in a basket are off the rack but stay unsold until the till. Leaving without paying returns them.
public sealed class HallGuest  // ↳ Definiert die Klasse HallGuest
{  // ↳ Beginn von HallGuest
    public int Who,Slot;  // ↳ Legt Who, Slot vom Typ int an
    public string[] Wanted=[];  // ↳ Initialisiert Wanted mit []
    // Index of the next rack. Wanted.Length is the till, one more the way home.
    public int Stop;  // ↳ Legt Stop vom Typ int an
    public List<string> Basket=[];  // ↳ Initialisiert Basket mit []
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public double Served,Waited;  // ↳ Legt Served, Waited vom Typ double an
    [JsonIgnore] public bool Paying=>Stop==Wanted.Length;  // ↳ Paying liefert Stop==Wanted.Length
    [JsonIgnore] public bool Leaving=>Stop>Wanted.Length;  // ↳ Leaving liefert Stop>Wanted.Length
}  // ↳ Ende von HallGuest

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Seconds of play. The till takes a moment for the customer and for every pack.
    public const double RackSeconds=.8,TillSeconds=3,TillSecondsPerPack=1.5,TillPatience=30;  // ↳ Legt RackSeconds, TillSeconds, TillSecondsPerPack, TillPatience vom Typ double an
    static readonly IReadOnlyList<int> NoLine=[];  // ↳ Initialisiert NoLine mit []
    static readonly IReadOnlyList<HallGuest> NoGuests=[];  // ↳ Initialisiert NoGuests mit []
    // The customer at the till comes first. The farm is 0, households keep their own number.
    public IReadOnlyList<int> TillLine=>S.Retail?.Line??NoLine;  // ↳ TillLine liefert S.Retail?.Line oder ersatzweise NoLine
    public IReadOnlyList<HallGuest> HallGuests=>S.Retail?.Guests??NoGuests;  // ↳ HallGuests liefert S.Retail?.Guests oder ersatzweise NoGuests
    public HallGuest? GuestOf(int id)=>S.Retail?.Guests?.Find(g=>g.Who==id);  // ↳ GuestOf liefert S.Retail?.Guests?.Find(g=>g.Who==id)
    public int TillPlace(int id)=>S.Retail?.Line?.IndexOf(id)??-1;  // ↳ TillPlace liefert S.Retail?.Line?… oder ersatzweise -1
    public double TillTime(HallGuest g)=>TillSeconds+TillSecondsPerPack*g.Basket.Count;  // ↳ TillTime liefert TillSeconds+TillSecondsPerPack*g.Basket…
    // The household that is on its way to this rack right now.
    public Agent? ShopperFor(string key)=>S.Retail?.Guests?.Find(g=>!g.Paying&&!g.Leaving&&g.Wanted[g.Stop]==key) is {} g?S.People[g.Who]:null;  // ↳ ShopperFor liefert je nach S.Retail?.Guests?.Find(g… entweder S.People[g.Who] oder null
    // Packs in household baskets on the way to the till.
    public int VillageHeld(string key)=>InBaskets(key);  // ↳ VillageHeld liefert InBaskets(key)
    int InBaskets(string key){  // ↳ Definiert InBaskets mit Rückgabetyp int
        if(S.Retail?.Guests is not {} guests)return 0;  // ↳ Liefert 0, falls S.Retail?.Guests is not {} guests
        int n=0;  // ↳ Initialisiert n mit 0
        foreach(var g in guests)if(!g.Leaving)foreach(var held in g.Basket)if(held==key)n++;  // ↳ Verarbeitet jedes g aus guests
        return n;  // ↳ Liefert n
    }  // ↳ Ende von InBaskets
    bool TillWalk(TaskOrder job)=>job.Tool=="walk"&&job.Goal==Hall.Checkout;  // ↳ TillWalk liefert job.Tool=="walk"&&job.Goal==Hall.Checkout
    bool AtTill(Agent a)=>a.Next==null&&a.Jobs.Count==0&&a.At==Hall.Checkout;  // ↳ AtTill liefert a.Next==null&&a.Jobs.Count==0&&a.At==Hall…
    // On the way to the till the farm lines up like everyone else. At the terminal it is a customer only with goods to pay for.
    bool PlayerQueues=>Player.Jobs.Count>0?TillWalk(Player.Jobs[0]):Cart is {Lines.Count:>0}&&AtTill(Player);  // ↳ PlayerQueues liefert je nach Player.Jobs.Count>0 entweder TillWalk(Player… oder Cart is {Lines…
    // Someone who lingers at the terminal without goods keeps the households one place back, at the belt.
    int TillShift=>TillPlace(0)<0&&AtTill(Player)?1:0;  // ↳ TillShift liefert je nach TillPlace(0)<0&&AtTill… entweder 1 oder 0
    Cell LineCell(int place)=>Hall.Queue(place+TillShift);  // ↳ LineCell liefert Hall.Queue(place+TillShift)
    // Where the customer at this place of the line stands.
    public Cell TillSpot(int place)=>LineCell(place);  // ↳ TillSpot liefert LineCell(place)
    internal bool TillCell(Cell cell)=>Enumerable.Range(0,MarketHall.TillPlaces+1).Any(place=>Hall.Queue(place)==cell);  // ↳ TillCell liefert ob es einen Treffer in Enumerable.Range(0,MarketHall… gibt
    internal bool TillWaiting(TaskOrder job,Cell end)=>TillWalk(job)&&TillCell(end);  // ↳ TillWaiting liefert TillWalk(job)&&TillCell(end)
    internal bool GuestGoal(int id,Cell goal)=>GuestOf(id) is {} g&&(TillCell(goal)||g.Wanted.Any(key=>Hall.Bay(key).Access==goal));  // ↳ GuestGoal liefert GuestOf(id) is {} g&&(TillCell(goal)||g…

    // The walk to the till ends at the first free place of the line and completes at the till itself.
    Cell TillGoal(TaskOrder walk){  // ↳ Definiert TillGoal mit Rückgabetyp Cell
        if(S.Retail?.Line is not {Count:>0} line||!PlayerQueues)return walk.Goal;  // ↳ Liefert walk.Goal, falls S.Retail?.Line is not {Count:>0}…
        int place=line.IndexOf(0);  // ↳ Initialisiert place mit line.IndexOf(0)
        return Hall.Queue(place<0?line.Count:place);  // ↳ Liefert Hall.Queue(place<0?line.Count:place)
    }  // ↳ Ende von TillGoal
    Stop GuestStop(Agent a,HallGuest g){  // ↳ Definiert GuestStop mit Rückgabetyp Stop
        if(g.Leaving)return new(Residence(a.Id).Door,g.Basket.Count>0?"Mit Einkauf heim":"Auf dem Heimweg");  // ↳ Liefert eine neue Instanz mit (Residence(a.Id).Door,g.Basket…, falls g.Leaving
        if(!g.Paying)return new(Hall.Bay(g.Wanted[g.Stop]).Access,"Am Regal im Fachmarkt");  // ↳ Liefert eine neue Instanz mit (Hall.Bay(g.Wanted[g.Stop]).Access,"Am…, falls !g.Paying
        int place=TillPlace(a.Id);  // ↳ Initialisiert place mit TillPlace(a.Id)
        return new(LineCell(place<0?TillLine.Count:place),place==0?"An der Kasse":"In der Kassenschlange");  // ↳ Liefert eine neue Instanz mit (LineCell(place<0?TillLine.Count:place)…
    }  // ↳ Ende von GuestStop
    void LeaveLine(int id){  // ↳ Definiert die Aktion LeaveLine
        if(S.Retail?.Line is not {} line||!line.Remove(id))return;  // ↳ Beendet den Aufruf, falls S.Retail?.Line is not {} line||!line…
        if(line.Count==0)S.Retail.Line=null;  // ↳ Setzt S.Retail.Line auf null, falls line.Count==0
        Revision++;  // ↳ Erhöht Revision um eins
    }  // ↳ Ende von LeaveLine
    void TakeFromRack(Agent a,HallGuest g,string key){  // ↳ Definiert die Aktion TakeFromRack
        if(!InSeason(key)||OnShelf(key)<1||!Affords(a,g.Basket.Sum(held=>ShelfPrice(held,1))+ShelfPrice(key,1)))return;  // ↳ Beendet den Aufruf, falls !InSeason(key)||OnShelf(key)<1||!Affords…
        g.Basket.Add(key);  // ↳ Ergänzt key in g.Basket
        if(ReleasePicks(a.Name))return;  // ↳ Beendet den Aufruf, falls ReleasePicks(a.Name)
        if(ShoppingTarget(0).Any(l=>l.Key==key&&OnShelf(key)<l.Units-InCart(key)))  // ↳ Ruft Say auf, falls ShoppingTarget(0).Any(l=>l.Key=…
            Say($"{a.Name} hat im Fachmarkt {RangeGoods[key].Name} genommen · noch {OnShelf(key)} im Regal.");  // ↳ Ruft Say auf
    }  // ↳ Ende von TakeFromRack
    // Unpaid packs go straight back to the rack.
    void ReturnBasket(HallGuest g){  // ↳ Definiert die Aktion ReturnBasket
        g.Basket.Clear();g.Stop=g.Wanted.Length+1;g.Served=g.Waited=0;  // ↳ Leert g.Basket
        S.People[g.Who].Rest=0;LeaveLine(g.Who);Revision++;  // ↳ Setzt S.People[g.Who].Rest auf 0
    }  // ↳ Ende von ReturnBasket
    void PayGuest(RetailLedger shop,Agent a,HallGuest g){  // ↳ Definiert die Aktion PayGuest
        decimal due=g.Basket.Sum(key=>ShelfPrice(key,1));  // ↳ Initialisiert due mit die Summe für g.Basket
        if(!Affords(a,due)||!Euro.Valid(shop.Capital+due)){ReturnBasket(g);return;}  // ↳ Prüft nach möglichen weiteren Ausgaben dieselbe Lebensmittelreserve wie beim Griff ins Regal.
        foreach(var key in g.Basket){  // ↳ Verarbeitet jedes key aus g.Basket
            if(!shop.Shelves.TryGetValue(key,out var stock))shop.Shelves[key]=stock=new();  // ↳ Setzt shop.Shelves[key] auf stock=new(), falls !shop.Shelves.TryGetValue(key,out var…
            stock.Village++;stock.VillageIncome+=ShelfPrice(key,1);  // ↳ Erhöht stock.Village um eins
        }  // ↳ Ende von Schleife über g.Basket
        shop.Capital+=due;Spend(a,due,shop:true);  // ↳ Ergänzt shop.Capital um due
        g.Stop++;g.Served=g.Waited=0;a.Rest=0;LeaveLine(a.Id);Revision++;  // ↳ Erhöht g.Stop um eins
    }  // ↳ Ende von PayGuest
    // Erst nach der letzten Angebotsprüfung aufrufen. Ein Spielstand darf
    // zwischen Zusage und nächstem Zeitschritt keinen zweiten Platz belegen.
    void ArrangeHandover(Agent a,TaskOrder meeting){  // ↳ Definiert die Aktion ArrangeHandover
        if(GuestOf(a.Id) is {} guest)EndGuestVisit(guest);  // ↳ Ruft EndGuestVisit mit guest auf, falls GuestOf(a.Id) is {} guest
        a.Rest=0;a.Jobs.Clear();a.Road.Clear();  // ↳ Setzt a.Rest auf 0
        a.Jobs.Add(meeting);  // ↳ Ergänzt meeting in a.Jobs
    }  // ↳ Ende von ArrangeHandover
    void EndGuestVisit(HallGuest guest){  // ↳ Definiert die Aktion EndGuestVisit
        var shop=S.Retail!;  // ↳ Initialisiert shop mit S.Retail!
        var guests=shop.Guests!;  // ↳ Initialisiert guests mit shop.Guests!
        guests.Remove(guest);  // ↳ Entfernt guest aus guests
        if(guests.Count==0)shop.Guests=null;  // ↳ Setzt shop.Guests auf null, falls guests.Count==0
        LeaveLine(guest.Who);  // ↳ Ruft LeaveLine mit guest.Who auf
        Revision++;  // ↳ Erhöht Revision um eins
    }  // ↳ Ende von EndGuestVisit
    void HallTick(Span<double> atStop){  // ↳ Verwendet die verbleibende Zeit je Gast statt eines gemeinsamen Bildschritts.
        if(S.Retail is not {} shop||shop.Guests==null&&shop.Line==null&&!PlayerQueues)return;  // ↳ Beendet den Aufruf, falls S.Retail is not {} shop||shop.Guests=…
        if(shop.Guests is {} guests){  // ↳ Führt den Zweig aus, wenn shop.Guests is {} guests
            for(int i=guests.Count-1;i>=0;i--){  // ↳ Wiederholt den Schritt, solange i>=0
                var g=guests[i];var a=S.People[g.Who];  // ↳ Initialisiert g mit guests[i]
                // A handover at the farm or at the door comes first. The basket stays in the hall.
                bool called=a.Jobs.Count>0&&a.Jobs[0].Tool!="visit";  // ↳ Initialisiert called mit a.Jobs.Count>0&&a.Jobs[0].Tool!="visit"
                if(called||g.Leaving&&a.Next==null&&a.Jobs.Count==0&&a.At==Residence(a.Id).Door){  // ↳ Führt den Zweig aus, wenn called||g.Leaving&&a.Next==null&&a.Jobs…
                    EndGuestVisit(g);continue;  // ↳ Ruft EndGuestVisit mit g auf
                }  // ↳ Ende von Bedingung called||g.Leaving&&a.Next=…
                if(g.Paying||g.Leaving||a.Next!=null||a.Jobs.Count>0||a.At!=Hall.Bay(g.Wanted[g.Stop]).Access)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls g.Paying||g.Leaving||a.Next!=null||a…
                TakeFromRack(a,g,g.Wanted[g.Stop]);  // ↳ Ruft TakeFromRack auf
                if(++g.Stop==g.Wanted.Length&&g.Basket.Count==0)g.Stop++;  // ↳ Erhöht g.Stop um eins, falls ++g.Stop==g.Wanted.Length&&g.Basket…
                a.Rest=RackSeconds-atStop[a.Id];Revision++;  // ↳ Die Bedienzeit am Regal beginnt direkt bei der Ankunft.
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung shop.Guests is {} guests
        // Whoever walks off, pays or is called away gives up the place. The next customer moves up.
        if(shop.Line is {} leaving)  // ↳ Führt den Zweig aus, wenn shop.Line is {} leaving
            foreach(int id in leaving.Where(id=>id==0?!PlayerQueues:GuestOf(id) is not {Paying:true}).ToArray())LeaveLine(id);  // ↳ Verarbeitet jedes id aus leaving.Where(id=>id=…
        // Whoever stands at the terminal with goods is served first. Everyone else joins at the end.
        if(PlayerQueues&&TillPlace(0)<0){  // ↳ Führt den Zweig aus, wenn PlayerQueues&&TillPlace(0)<0
            int ahead=TillLine.Count;  // ↳ Initialisiert ahead mit TillLine.Count
            if(AtTill(Player)){(shop.Line??=[]).Insert(0,0);Revision++;}  // ↳ Führt den Zweig aus, wenn AtTill(Player)
            else if(Player.Next==null&&Player.At==Hall.Queue(ahead)){  // ↳ Sonst gilt die Bedingung Player.Next==null&&Player.At==Hall.Queue…
                (shop.Line??=[]).Add(0);Revision++;  // ↳ Ergänzt 0 in (shop.Line??=[])
                if(ahead>0)Say($"Kasse besetzt · {(ahead==1?S.People[shop.Line[0]].Name+" ist":ahead+" Kunden sind")} vor dir. Du rückst automatisch auf.");  // ↳ Ruft Say auf, falls ahead>0
            }  // ↳ Ende von Bedingung Player.Next==null&&Player.At=…
        }  // ↳ Ende von Bedingung PlayerQueues&&TillPlace(0)<0
        if(shop.Guests!=null)  // ↳ Führt den Zweig aus, wenn shop.Guests!=null
            foreach(var g in shop.Guests){  // ↳ Verarbeitet jedes g aus shop.Guests
                var a=S.People[g.Who];  // ↳ Initialisiert a mit S.People[g.Who]
                if(!g.Paying||a.Next!=null||a.Jobs.Count>0||TillPlace(g.Who)>=0||a.At!=LineCell(TillLine.Count))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !g.Paying||a.Next!=null||a.Jobs…
                (shop.Line??=[]).Add(g.Who);Revision++;  // ↳ Ergänzt g.Who in (shop.Line??=[])
            }  // ↳ Ende von Schleife über shop.Guests
        if(shop.Line is not {Count:>0} line)return;  // ↳ Beendet den Aufruf, falls shop.Line is not {Count:>0} line
        if(line[0]!=0){  // ↳ Führt den Zweig aus, wenn line[0]!=0
            var a=S.People[line[0]];var g=GuestOf(a.Id)!;  // ↳ Initialisiert a mit S.People[line[0]]
            if(a.Next!=null||a.Jobs.Count>0||a.At!=LineCell(0))return;  // ↳ Beendet den Aufruf, falls a.Next!=null||a.Jobs.Count>0||a.At!…
            g.Served+=atStop[a.Id];  // ↳ Der Weg zur Kasse zählt nicht als Bedienung.
            double left=Math.Min(atStop[a.Id],g.Served-TillTime(g));  // ↳ Auch bei einem geladenen Kassenstand bleibt höchstens die Zeit dieses Schritts übrig.
            if(left>=-1e-8){  // ↳ Eine volle Bedienzeit löst genau eine Zahlung aus.
                PayGuest(shop,a,g);  // ↳ Rechnet den Korb vor dem Aufbruch ab.
                if(left>1e-8)Step(a,left,F.Minutes,atStop);  // ↳ Nutzt nur die nach dem Bezahlen verbleibende Zeit für den Heimweg.
            }  // ↳ Ende der Bedienung.
        }else if(AtTill(Player)&&line.Count>1&&GuestOf(line[1]) is {} next){  // ↳ Ende von Bedingung line[0]!=0
            // A household behind an undecided customer waits for a while and then leaves without the goods.
            next.Waited+=atStop[next.Who];  // ↳ Erst das tatsächliche Anstehen verbraucht Geduld.
            double left=Math.Min(atStop[next.Who],next.Waited-TillPatience);  // ↳ Bestimmt das Ende der Geduld innerhalb der tatsächlichen Wartezeit.
            if(left< -1e-8)return;  // ↳ Vor dem Ende der Geduld bleibt der Warenkorb reserviert.
            ReturnBasket(next);  // ↳ Gibt bei Abbruch den gesamten Warenkorb wieder frei.
            if(left>1e-8)Step(S.People[next.Who],left,F.Minutes,atStop);  // ↳ Der Heimweg beginnt auch nach einem Abbruch ohne zusätzliches Bild.
            Say($"{S.People[next.Who].Name} wartet nicht länger und geht ohne Einkauf.");  // ↳ Ruft Say auf
        }  // ↳ Ende von Bedingung AtTill(Player)&&line…
    }  // ↳ Ende von HallTick
    // The hall closes with the day. Baskets that were not paid return to the rack.
    void CloseHall(){  // ↳ Definiert die Aktion CloseHall
        if(S.Retail is not {} shop)return;  // ↳ Beendet den Aufruf, falls S.Retail is not {} shop
        if(shop.Guests is {} guests)  // ↳ Führt den Zweig aus, wenn shop.Guests is {} guests
            foreach(var g in guests){  // ↳ Verarbeitet jedes g aus guests
                var a=S.People[g.Who];  // ↳ Initialisiert a mit S.People[g.Who]
                if(a.Jobs.Count>0&&a.Jobs[0].Tool=="visit"){a.Jobs.Clear();a.Road.Clear();}  // ↳ Führt den Zweig aus, wenn a.Jobs.Count>0&&a.Jobs[0].Tool=="visit"
            }  // ↳ Ende von Schleife über guests
        shop.Guests=null;shop.Line=null;  // ↳ Setzt shop.Guests auf null
    }  // ↳ Ende von CloseHall
    bool ValidHall(RetailLedger shop){  // ↳ Definiert ValidHall mit Rückgabetyp bool
        var guests=shop.Guests;var line=shop.Line;  // ↳ Initialisiert guests mit shop.Guests
        // Empty lists are stored as null, so that a quiet hall leaves no trace in the save.
        if(guests is {Count:0}||line is {Count:0})return false;  // ↳ Liefert false, falls guests is {Count:0}||line is {Count:0}
        if(guests!=null){  // ↳ Führt den Zweig aus, wenn guests!=null
            if(guests.Count>4||guests.Any(g=>g==null)||guests.Select(g=>g.Who).Distinct().Count()!=guests.Count)return false;  // ↳ Liefert false, falls guests.Count>4||guests.Any(g=>g==null…
            foreach(var g in guests){  // ↳ Verarbeitet jedes g aus guests
                if(g.Who is <2 or >5||g.Slot<0||g.Slot>=VillageShoppingTimes.Length||  // ↳ Liefert false, falls g.Who is <2 or >5||g.Slot<0||g.Slot>…
                   g.Wanted is not {Length:>=1 and <=VillageBasketLimit}||g.Wanted.Distinct().Count()!=g.Wanted.Length||  // ↳ Ergänzt die Bedingung g.Who is <2 or >5||g.Slot<0||g.Slot>…
                   g.Wanted.Any(key=>key==null||!RangeGoods.TryGetValue(key,out var item)||!VillageGoods(item.Kind))||  // ↳ Ruft g.Wanted.Any auf
                   g.Stop<0||g.Stop>g.Wanted.Length+1||g.Basket==null||g.Basket.Distinct().Count()!=g.Basket.Count||  // ↳ Verknüpft die Teilausdrücke mit <
                   g.Basket.Any(key=>Array.IndexOf(g.Wanted,key) is var at&&(at<0||at>=g.Stop))||g.Paying&&g.Basket.Count==0||  // ↳ Ruft g.Basket.Any auf
                   !(g.Served>=0&&g.Served<=TillTime(g)+1)||!(g.Waited>=0&&g.Waited<=TillPatience+1)||  // ↳ Ergänzt die Bedingung g.Who is <2 or >5||g.Slot<0||g.Slot>…
                   !g.Paying&&(g.Served!=0||g.Waited!=0))return false;  // ↳ Verknüpft die Teilausdrücke mit &&
            }  // ↳ Ende von Schleife über guests
            if(guests.Where(g=>!g.Leaving).SelectMany(g=>g.Basket).Distinct().Any(key=>OnShelf(key)<0))return false;  // ↳ Liefert false, falls guests.Where(g=>!g.Leaving).SelectMany(g…
        }  // ↳ Ende von Bedingung guests!=null
        if(line==null)return true;  // ↳ Liefert true, falls line==null
        if(line.Count>MarketHall.TillPlaces||line.Distinct().Count()!=line.Count)return false;  // ↳ Liefert false, falls line.Count>MarketHall.TillPlaces||line…
        return line.All(id=>id==0||guests?.Find(g=>g.Who==id) is {Paying:true});  // ↳ Liefert line.All(id=>id==0||guests?.Find(g=>g.Who=…
    }  // ↳ Ende von ValidHall
}  // ↳ Ende von Valley
