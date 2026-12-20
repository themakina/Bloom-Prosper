using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Projections are derived from authoritative reports and current stock.
// No projections are saved, no new accounting entries are created.
public sealed record ClosingItem(int Lot,int Site,string Kind,int Units,int Saved)  // ↳ Definiert den Datensatz ClosingItem
{  // ↳ Beginn von ClosingItem
    public int Pickup{get;init;}  // ↳ Am letzten haltbaren Abend aus dieser Charge abgeholte Vertragsware.
    public int Loss=>Units-Saved-Pickup;  // ↳ Kühlung und Hausabholung schützen getrennte Stücke.
}  // ↳ Ende von ClosingItem
public sealed record NightReview(ClosingItem[] Items,int Recovered,decimal Cost,decimal Demand,decimal Sun,int Denied)  // ↳ Definiert den Datensatz NightReview
{  // ↳ Beginn von NightReview
    public int Saved=>Items.Sum(x=>x.Saved);  // ↳ Nur die tatsächliche Verlängerung im Kühlraum zählt als Kühlung.
    public int Pickup=>Items.Sum(x=>x.Pickup);  // ↳ Nur der fällige Bestand erscheint in dieser Aufstellung.
    public int Loss=>Items.Sum(x=>x.Loss);  // ↳ Loss liefert die Summe für Items
}  // ↳ Ende von NightReview
public sealed record CashDay(int Day,decimal Gain,decimal Cost,decimal Closing)  // ↳ Definiert den Datensatz CashDay
{  // ↳ Beginn von CashDay
    public decimal Funding{get;init;}  // ↳ Definiert die Eigenschaft Funding vom Typ decimal
    public decimal Change=>Gain-Cost+Funding;  // ↳ Change liefert Gain-Cost+Funding
}  // ↳ Ende von CashDay
public sealed record CashLine(string Name,decimal Gain,decimal Cost,decimal FormerGain,decimal FormerCost)  // ↳ Definiert den Datensatz CashLine
{  // ↳ Beginn von CashLine
    public decimal Change=>Gain-Cost;  // ↳ Change liefert Gain-Cost
    public decimal Delta=>Change-FormerGain+FormerCost;  // ↳ Delta liefert Change-FormerGain+FormerCost
}  // ↳ Ende von CashLine
public sealed record CashReview(CashDay[] Days,CashLine[] Lines,bool Comparable)  // ↳ Definiert den Datensatz CashReview
{  // ↳ Beginn von CashReview
    public decimal Gain=>Days.Sum(x=>x.Gain);  // ↳ Gain liefert die Summe für Days
    public decimal Cost=>Days.Sum(x=>x.Cost);  // ↳ Cost liefert die Summe für Days
    public decimal Funding=>Days.Sum(d=>d.Funding);  // ↳ Funding liefert die Summe für Days
    public decimal Change=>Gain-Cost+Funding;  // ↳ Change liefert Gain-Cost+Funding
    public decimal Opening=>Days.Length==0?0:Days[0].Closing-Days[0].Change;  // ↳ Opening liefert je nach Days.Length==0 entweder 0 oder Days[0].Closing-D…
    public decimal Closing=>Days.Length==0?0:Days[^1].Closing;  // ↳ Closing liefert je nach Days.Length==0 entweder 0 oder Days[^1].Closing
    public decimal? Delta=>Comparable?Lines.Sum(x=>x.Delta):null;  // ↳ Delta liefert je nach Comparable entweder Lines.Sum(x=>x… oder null
}  // ↳ Ende von CashReview
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // One night, as if nothing else moves before midnight. The running
    // compressor prioritises rooms by id, exactly as in CoolAtDusk.
    public NightReview ForecastNight(){  // ↳ Definiert ForecastNight mit Rückgabetyp NightReview
        var plan=CoolingPlan();  // ↳ Initialisiert plan mit CoolingPlan()
        var enabled=plan.Where(x=>x.Enabled).ToDictionary(x=>x.Site);  // ↳ Initialisiert enabled mit plan.Where(x=>x.Enabled).ToDictionary(x=>x…
        decimal cooling=enabled.Values.Sum(p=>p.Cost);  // ↳ Die Hausabholung folgt am Abend auf den Kühlstrom.
        Dictionary<int,int>? pickups=null;  // ↳ Kein zusätzlicher Chargenspeicher an Tagen ohne fällige Lieferung.
        if(Deal is {} d&&d.Next==F.Day&&DealIntact){  // ↳ Die Terminprüfung lässt höchstens eine Abholung je Abend zu.
            var sale=PickupAtDusk(d,F.Money-cooling);  // ↳ Preisgrenze, Teilmenge und Verkaufsreservierungen wie im Abschluss.
            if(sale.Fits)pickups=sale.Ids.GroupBy(id=>id).ToDictionary(g=>g.Key,g=>g.Count());  // ↳ Nur buchbare Stücke entfallen beim Verderb.
        }  // ↳ Die Bestände und der Vertrag bleiben unverändert.
        List<ClosingItem> items=[];  // ↳ Fristen aller Lagerorte gemeinsam ausweisen.
        foreach(var l in S.Lots.Where(x=>x.Until<=F.Day)){  // ↳ Verarbeitet jedes l aus S.Lots.Where(x=>x.Until<=F.Day)
            int saved=enabled.ContainsKey(l.Store)&&Chillable(l)&&AdvanceCredit(l,Cold(l.Store)!.Mode)/3>DayGain(l)?InRoom(l):0;  // ↳ Initialisiert saved mit je nach enabled.ContainsKey(l… entweder InRoom(l) oder 0
            items.Add(new(l.Id,l.Store,l.K,l.N,saved){Pickup=pickups?.GetValueOrDefault(l.Id)??0});  // ↳ Auch der Rest einer teilweise gelieferten Charge bleibt sichtbar.
        }  // ↳ Ende von Schleife über S.Lots.Where(x=>x.Until<=F…
        foreach(var flock in S.Flocks){  // ↳ Verarbeitet jedes flock aus S.Flocks
            int n=flock.Eggs.Count(e=>e.Day+ShelfLife("egg")<=F.Day+1);  // ↳ Initialisiert n mit flock.Eggs.Count(e=>e.Day+ShelfLife("egg"…
            if(n>0)items.Add(new(0,flock.Id,"egg",n,0));  // ↳ Ergänzt new(0,flock.Id,"egg",n,0) in items, falls n>0
        }  // ↳ Ende von Schleife über S.Flocks
        foreach(var w in S.Workshops){  // ↳ Verarbeitet jedes w aus S.Workshops
            foreach(var group in w.Ready.Select(pair=>(key:Pot(pair.Key)!.K,day:pair.Value))  // ↳ Verarbeitet jedes group aus w.Ready.Select(pair=>(key:Pot(pair.Key)!.K…
                .Where(p=>p.day+ShelfLife(p.key)<=F.Day+1).GroupBy(p=>p.key))  // ↳ Ergänzt die Argumente von w.Ready.Select(pair=>…
                items.Add(new(0,w.Id,group.Key,group.Count(),0));  // ↳ Ergänzt new(0,w.Id,group.Key,group.Count… in items
        }  // ↳ Ende von Schleife über S.Workshops
        return new(items.OrderByDescending(i=>i.Loss).ThenBy(i=>i.Site).ThenBy(i=>i.Lot).ToArray(),  // ↳ Liefert eine neue Instanz mit (items.OrderByDescending(i=>i.Loss).ThenBy…
            GatherWaste(pickups)?.Sum(x=>x.N)??0,cooling,enabled.Values.Sum(p=>p.Load),  // ↳ Nach der Vertragslieferung nur verbleibende Reststoffe einplanen.
            enabled.Values.Sum(p=>p.Sun+p.Discharge),plan.Count(p=>!p.Enabled&&p.Eligible>0&&Cold(p.Site)!.Mode>0));  // ↳ Der Abendbericht umfasst den Direktverbrauch und die tatsächlich nutzbare Reserve.
    }  // ↳ Ende von ForecastNight

    // The partial current day is never compared with a full day.
    public CashReview Review(int length,int offset=0){  // ↳ Definiert Review mit Rückgabetyp CashReview
        if(length<1||length>56||offset<0||offset>112)throw new ArgumentOutOfRangeException();  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls length<1||length>56||offset<0||offset>11…
        var logs=F.Reports;  // ↳ Initialisiert logs mit F.Reports
        int end=Math.Max(0,logs.Count-offset),first=Math.Max(0,end-length);  // ↳ Legt end, first vom Typ int an
        bool compare=end>=2*length;  // ↳ Initialisiert compare mit end>=2*length
        var data=new Dictionary<string,decimal[]>(StringComparer.Ordinal);  // ↳ Initialisiert data mit ein neues Objekt vom Typ Dictionary<string,decimal[]>
        var days=new CashDay[end-first];  // ↳ Initialisiert days mit new CashDay[end-first]
        for(int i=compare?first-length:first;i<end;i++){  // ↳ Wiederholt den Schritt, solange i<end
            var report=logs[i];  // ↳ Initialisiert report mit logs[i]
            bool previous=i<first;  // ↳ Initialisiert previous mit i<first
            var log=report.Log;  // ↳ Initialisiert log mit report.Log
            if(!previous)days[i-first]=new(report.Day,log.Gain,log.Cost,report.Money){Funding=log.Funding};  // ↳ Setzt days[i-first] auf eine neue Instanz mit (report.Day,log.Gain,log.Cost,report.Money…, falls !previous
            void Add(Dictionary<string,decimal> entries,int field){  // ↳ Definiert die lokale Funktion Add
                foreach(var (name,value) in entries){  // ↳ Setzt Add fort
                    if(value==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls value==0
                    if(!data.TryGetValue(name,out var row))data[name]=row=new decimal[4];  // ↳ Setzt data[name] auf row=new decimal[4], falls !data.TryGetValue(name,out var row)
                    row[field]+=value;  // ↳ Ergänzt row[field] um value
                }  // ↳ Ende von Add
            }  // ↳ Ende von Add
            Add(log.Income,previous?2:0);Add(log.Expense,previous?3:1);  // ↳ Ruft Add auf
        }  // ↳ Ende von Zählschleife
        var lines=data.Select(p=>new CashLine(p.Key,p.Value[0],p.Value[1],p.Value[2],p.Value[3]))  // ↳ Initialisiert lines mit ein Array aus data.Select(p=>new CashLine(p.Key,p.Value…
            .OrderByDescending(r=>r.Gain+r.Cost).ThenBy(r=>r.Name,StringComparer.Ordinal).ToArray();  // ↳ Ergänzt die Argumente von data.Select(p=>new CashLine…
        return new(days,lines,compare);  // ↳ Liefert eine neue Instanz mit (days,lines,compare)
    }  // ↳ Ende von Review
}  // ↳ Ende von Valley
