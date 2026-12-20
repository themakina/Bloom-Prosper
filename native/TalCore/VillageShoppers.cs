using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-065.10 · Households also shop at the garden centre. A visit starts at a fixed time of day and takes
// only free packs from the rack, never a pack in the player's cart or a paid order. The household pays at
// the till from its own wallet (TillQueue.cs) and keeps a reserve for food. The suppliers refill after their
// lead times (SupplyChain.cs). On offer days every second visit goes for an article on offer (Bargains.cs).
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public static readonly int[] VillageShoppingTimes=[630,960];  // ↳ Initialisiert VillageShoppingTimes mit [630,960]
    public const int VillageBasketLimit=2;  // ↳ Initialisiert VillageBasketLimit mit 2
    // Food comes first. A household spends at the garden centre only what its wallet holds above this reserve,
    // so that the garden centre never empties the budget for fresh produce from the farm.
    public const decimal VillageReserve=80;  // ↳ Initialisiert VillageReserve mit 80
    bool Affords(Agent a,decimal price)=>a.Wallet-price>=VillageReserve;  // ↳ Affords liefert a.Wallet-price>=VillageReserve
    static bool VillageGoods(SupplyKind kind)=>kind is SupplyKind.Saatgut or SupplyKind.Garten or SupplyKind.Tierbedarf or  // ↳ VillageGoods liefert kind is SupplyKind.Saatgut or SupplyKind…
        SupplyKind.Großpackungen or SupplyKind.Kräuter or SupplyKind.Blütenstauden;  // ↳ Ergänzt die Deklaration von VillageGoods
    // A visit is a pure function of world seed, calendar and slot. Stock only decides whether the pack is still there.
    public (int Household,string[] Wanted) VillageVisit(int slot){  // ↳ Definiert VillageVisit mit Rückgabetyp (int Household,string[] Wanted)
        var people=Buyers.ToArray();  // ↳ Initialisiert people mit ein Array aus Buyers
        if(people.Length==0||slot<0||slot>=VillageShoppingTimes.Length)return (-1,[]);  // ↳ Liefert (-1,[]), falls people.Length==0||slot<0||slot>…
        uint draw=Mix(S.Seed,F.Day*977+slot*131+71);  // ↳ Initialisiert draw mit Mix(S.Seed,F.Day*977+slot*131+71)
        var household=people[(int)(draw%(uint)people.Length)];  // ↳ Initialisiert household mit people[(int)(draw%(uint)people.Length)]
        var range=RangeGoods.Values.Where(p=>VillageGoods(p.Kind)&&!IsTradeVariety(p.Key)).OrderBy(p=>p.Key,StringComparer.Ordinal).ToArray();  // ↳ Handelssorten bleiben außen vor, damit die Würfe bestehender Höfe gleich bleiben.
        int n=1+(int)(draw>>8)%VillageBasketLimit;  // ↳ Initialisiert n mit 1+(int)(draw>>8)%VillageBasketLimit
        var wanted=Enumerable.Range(0,n).Select(i=>range[(int)(Mix(S.Seed,F.Day*389+slot*53+i)%(uint)range.Length)].Key).ToArray();  // ↳ Initialisiert wanted mit ein Array aus Enumerable.Range(0,n).Select(i=>range[(int…
        // Offer days draw the village in: every second visit asks for a reduced article first.
        var reduced=range.Where(p=>Off(p.Key)>0).ToArray();  // ↳ Initialisiert reduced mit ein Array aus range.Where(p=>Off(p.Key)>0)
        if(reduced.Length>0&&(draw>>16)%2==0)wanted[0]=reduced[(int)(Mix(S.Seed,F.Day*613+slot*37+5)%(uint)reduced.Length)].Key;  // ↳ Setzt wanted[0] auf reduced[(int)(Mix(S.Seed,F.Day*613+slot*37…, falls reduced.Length>0&&(draw>>16)%2==0
        return (household.Id,wanted.Distinct().ToArray());  // ↳ Liefert (household.Id,wanted.Distinct().ToArray())
    }  // ↳ Ende von VillageVisit
    public decimal VillageTakings=>S.Retail?.Shelves.Values.Sum(s=>s.VillageIncome)??0;  // ↳ VillageTakings liefert S.Retail?.Shelves… oder ersatzweise 0
    public int VillageBought(string key)=>S.Retail?.Shelves.GetValueOrDefault(key)?.Village??0;  // ↳ VillageBought liefert S.Retail?.Shelves… oder ersatzweise 0
    // Without a ledger the farm has not used the market yet and the range stays as delivered.
    internal void VillageShopping(int slot){  // ↳ Definiert die Aktion VillageShopping
        if(S.Retail is not {} shop)return;  // ↳ Beendet den Aufruf, falls S.Retail is not {} shop
        var (who,wanted)=VillageVisit(slot);  // ↳ Setzt var (who,wanted) auf VillageVisit(slot)
        if(who<0||GuestOf(who)!=null)return;  // ↳ Beendet den Aufruf, falls who<0||GuestOf(who)!=null
        var a=S.People[who];  // ↳ Initialisiert a mit S.People[who]
        // Nobody sets out for goods that are out of season or beyond the budget. A sale at the farm comes first.
        wanted=wanted.Where(InSeason).ToArray();  // ↳ Setzt wanted auf ein Array aus wanted.Where(InSeason)
        if(wanted.Length==0||!Affords(a,wanted.Min(key=>ShelfPrice(key,1)))||a.Shopping!=null||a.Jobs.Any(j=>j.Tool!="visit"))return;  // ↳ Beendet den Aufruf, falls wanted.Length==0||!Affords(a,wanted.Min…
        (shop.Guests??=[]).Add(new(){Who=who,Slot=slot,Wanted=wanted});  // ↳ Ergänzt new(){Who=who,Slot=slot,Wanted… in (shop.Guests??=[])
        a.Jobs.Clear();a.Road.Clear();a.Rest=0;Revision++;  // ↳ Ersetzt den bisherigen Besuch durch den Einkauf.
        if(a.Next==null)PlanVisit(a,F.Minutes);  // ↳ Zeigt den Aufbruch sofort an, auch wenn der Bildschritt genau hier endet.
    }  // ↳ Ende von VillageShopping
    // A queued pick reserves nothing: packs are reserved at the rack. When a household gets there first,
    // drop the pick at once. The check on arrival would refuse it, and a stored queue has to match the rack.
    bool ReleasePicks(string buyer){  // ↳ Definiert ReleasePicks mit Rückgabetyp bool
        var jobs=Player.Jobs;  // ↳ Initialisiert jobs mit Player.Jobs
        var gone=jobs.Where(j=>j.Tool=="take_pack"&&OnShelf(j.K)<j.Units).ToList();  // ↳ Initialisiert gone mit eine Liste aus jobs.Where(j=>j.Tool=="take_pack"&&OnShelf…
        if(gone.Count==0)return false;  // ↳ Liefert false, falls gone.Count==0
        bool current=gone.Contains(jobs[0]);  // ↳ Initialisiert current mit gone.Contains(jobs[0])
        jobs.RemoveAll(gone.Contains);  // ↳ Ruft jobs.RemoveAll mit gone.Contains auf
        // Nothing left to fetch and nothing in the cart ends the round. The walk to the till belonged to those picks.
        bool ended=!jobs.Any(j=>j.Tool=="take_pack")&&Cart is not {Lines.Count:>0};  // ↳ Initialisiert ended mit !jobs.Any(j=>j.Tool=="take_pack")&&Cart is…
        if(ended)jobs.Clear();  // ↳ Leert jobs, falls ended
        if(current||ended){Player.Road.Clear();Player.Work=0;}  // ↳ Führt den Zweig aus, wenn current||ended
        var item=RangeGoods[gone[0].K];  // ↳ Initialisiert item mit RangeGoods[gone[0].K]
        Say($"{buyer} war zuerst am Regal · {item.Name} · noch {OnShelf(item.Key)} im Regal. "+  // ↳ Ruft Say auf
            (ended?"Der Regalweg endet hier.":jobs.Count>0?"Der Rundgang geht ohne diesen Artikel weiter.":"Deine übrige Ware bleibt im Wagen."));  // ↳ Ergänzt die Argumente von Say
        return true;  // ↳ Liefert true
    }  // ↳ Ende von ReleasePicks
    double BeforeVillageShopping(double dt){  // ↳ BP-024.06 · Der Abmarsch liegt auf der geplanten Minute, auch bei ungleichmäßigen Bildern.
        foreach(int minute in VillageShoppingTimes){  // ↳ Nutzt die bestehenden Besuchszeiten des Dorfes.
            double until=minute-F.Minutes;  // ↳ Die Uhr bleibt unverändert, nur der nächste Rechenschritt kann kürzer sein.
            if(until>1e-8)return Math.Min(dt,until/ClockRate);  // ↳ Die noch offene Bildzeit läuft anschließend mit dem neuen Ziel weiter.
        }  // ↳ Ende der heutigen Abmarschzeiten.
        return dt;  // ↳ Nach dem letzten Einkauf ist keine Teilung nötig.
    }  // ↳ Ende der zeitlichen Aufteilung.
    void VillageShoppingBetween(double before,double after){  // ↳ Definiert die Aktion VillageShoppingBetween
        for(int slot=0;slot<VillageShoppingTimes.Length;slot++)  // ↳ Wiederholt den Schritt, solange slot<VillageShoppingTimes.Length
            if(before+1e-8<VillageShoppingTimes[slot]&&after+1e-8>=VillageShoppingTimes[slot])VillageShopping(slot);  // ↳ Rundungsreste an der vollen Minute dürfen den Aufbruch weder verschieben noch verdoppeln.
    }  // ↳ Ende von VillageShoppingBetween
}  // ↳ Ende von Valley
