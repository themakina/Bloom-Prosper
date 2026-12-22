using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Bloom Economy. One product is in particular demand for a day. The candidates come from
// public facts of the village that stay fixed until midnight, never from the farm's stock.
// The effect is one bounded summand in the households' own bids at the farm stand.
public sealed record DemandFocus(int Day,string Item,string Cause,bool Final=false)  // ↳ Definiert den Datensatz DemandFocus
{  // ↳ Beginn von DemandFocus
    public const string None="none";  // ↳ Initialisiert None mit "none"
    internal bool Valid(int today)=>Day==today&&Item!=null&&(Item==None||Valley.Content.Crop(Item))&&  // ↳ Valid liefert Day==today&&Item!=null&&(Item=…
        Cause is {Length:<=96}&&!Cause.Any(char.IsControl);  // ↳ Ergänzt die Deklaration von Valid
}  // ↳ Ende von DemandFocus
public sealed record DemandOption(string Key,int Score,string Cause,decimal Previous);  // ↳ Definiert den Datensatz DemandOption

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int DemandPoints=8;  // ↳ Initialisiert DemandPoints mit 8
    public DemandFocus? DemandToday=>S.Intelligence?.Demand is {} d&&d.Day==F.Day&&d.Item!=DemandFocus.None&&  // ↳ DemandToday liefert je nach S.Intelligence?.Demand is… entweder d oder null
        Policy("economy") is {Mode:Assistance.Autonomous,CanOrder:true}?d:null;  // ↳ Die vorhandene Tageswahl bleibt gespeichert, beeinflusst in der klassischen Vorschau aber keine neuen Gebote.
    // Never lifts a bid above the stand's own ceiling, so an agreed price stays valid.
    internal int DemandPull(string key,bool liked,int factors)=>DemandToday?.Item==key?  // ↳ DemandPull liefert je nach DemandToday?.Item==key entweder Math.Clamp… oder 0
        Math.Clamp(StandPricing.NormalCap(liked)-factors,0,DemandPoints):0;  // ↳ Ruft Math.Clamp auf
    static int NameHash(string key){  // ↳ Definiert NameHash mit Rückgabetyp int
        int h=17;  // ↳ Initialisiert h mit 17
        unchecked{foreach(char c in key)h=h*31+c;}  // ↳ Setzt NameHash fort
        return h&0xffff;  // ↳ Liefert h&0xffff
    }  // ↳ Ende von NameHash
    public string SeasonName=>Content.Seasons[F.Season];  // ↳ SeasonName liefert Content.Seasons[F.Season]
    // Season, weather, yesterday's closing prices, household tastes and announced arrivals.
    public IReadOnlyList<DemandOption> DemandCandidates(){  // ↳ Definiert DemandCandidates mit Rückgabetyp IReadOnlyList<DemandOption>
        var arrivals=NeighbourArrivals(F.Day);  // ↳ Initialisiert arrivals mit NeighbourArrivals(F.Day)
        var list=new List<DemandOption>();  // ↳ Initialisiert list mit ein neues Objekt vom Typ List<DemandOption>
        foreach(var (key,good) in Content.Goods){  // ↳ Setzt DemandCandidates fort
            if(!Content.Crop(key)||!good.Season.Contains(F.Season)||!F.Market.TryGetValue(key,out var quote))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !Content.Crop(key)||!good.Season…
            int fans=Buyers.Count(a=>Favorite(a.Id,key));  // ↳ Initialisiert fans mit Buyers.Count(a=>Favorite(a.Id,key))
            bool rain=F.Weather=="rain"&&key is "lettuce" or "berry";  // ↳ Initialisiert rain mit F.Weather=="rain"&&key is "lettuce" or…
            var prices=quote.History;  // ↳ Initialisiert prices mit quote.History
            decimal last=prices.Count>0?prices[^1]:good.Base;  // ↳ Initialisiert last mit je nach prices.Count>0 entweder prices[^1] oder good.Base
            int trend=prices.Count>1?Math.Sign(prices[^1]-prices[^2]):0;  // ↳ Initialisiert trend mit je nach prices.Count>1 entweder Math.Sign(prices… oder 0
            bool arrives=arrivals.Contains(key);  // ↳ Initialisiert arrives mit arrivals.Contains(key)
            int score=fans*3+(rain?2:0)+(trend>0?2:trend<0?-1:0)-(arrives?6:0)+(int)(Mix(S.Seed,F.Day*31+NameHash(key))%4);  // ↳ Initialisiert score mit fans*3+(rain?2:0)+(trend>0?2:trend<0?-1:0…
            string cause=arrives?"Nachbarhof liefert heute":rain?"Bei Regen gefragt":trend>0?"Preis zieht an":  // ↳ Initialisiert cause mit je nach arrives entweder "Nachbarhof… oder rain?"Bei Regen…
                fans>=2?$"Lieblingsware von {fans} Haushalten":"In Saison";  // ↳ Verknüpft die Teilausdrücke mit >=
            list.Add(new(key,score,cause,last));  // ↳ Ergänzt new(key,score,cause,last) in list
        }  // ↳ Ende von DemandCandidates
        return list.OrderByDescending(x=>x.Score).ThenBy(x=>x.Key,StringComparer.Ordinal).Take(3).ToArray();  // ↳ Liefert ein Array aus list.OrderByDescending(x=>x.Score).ThenBy…
    }  // ↳ Ende von DemandCandidates
    internal Result SetDemand(string item,string cause){  // ↳ Definiert SetDemand mit Rückgabetyp Result
        var book=S.Intelligence??=new();  // ↳ Initialisiert book mit S.Intelligence??=new()
        bool again=book.Demand is {} old&&old.Day==F.Day;  // ↳ Initialisiert again mit book.Demand is {} old&&old.Day==F.Day
        if(again&&book.Demand!.Final)return No("Die Tagesnachfrage steht für heute fest.");  // ↳ Meldet die Ablehnung „Die Tagesnachfrage steht für heute fest.“, falls again&&book.Demand!.Final
        bool same=again&&book.Demand!.Item==item;  // ↳ Initialisiert same mit again&&book.Demand!.Item==item
        book.Demand=new(F.Day,item,cause,again);  // ↳ Setzt book.Demand auf eine neue Instanz mit (F.Day,item,cause,again)
        Revision++;  // ↳ Erhöht Revision um eins
        if(item==DemandFocus.None)return Yes("Heute ohne besondere Nachfrage.");  // ↳ Meldet den Erfolg „Heute ohne besondere Nachfrage.“, falls item==DemandFocus.None
        string name=Content.Goods[item].Name;  // ↳ Initialisiert name mit Content.Goods[item].Name
        if(!same)MarketNotice($"Heute gefragt · {name}. {cause}. Haushalte bieten am Hofstand heute mehr dafür.",item);  // ↳ Neue Ware des Tages in der Hofpost, neu nur zu eigener Ware (BP-137.01).
        return Yes($"Heute gefragt · {name}. {cause}.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von SetDemand
}  // ↳ Ende von Valley

public sealed class DemandPulse:IBloomAdapter  // ↳ Definiert die Klasse DemandPulse mit IBloomAdapter
{  // ↳ Beginn von DemandPulse
    public const string Key="economy.demand";  // ↳ Initialisiert Key mit "economy.demand"
    public ActionSpec Spec {get;}=new(Key,"economy",Pulse.NewDay,Authority.Dispatch,  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
        "Modus Autonom, Saisonware mit Marktpreis","Keine Hofkosten","Tagesnachfrage aus Saison, Wetter und Vortagespreisen wählen",  // ↳ Übergibt "Modus Autonom, Saisonware mit Marktpreis"
        "Gilt bis Mitternacht, höchstens eine Änderung","Kandidaten aus Dorfdaten, Aufschlag innerhalb der Standgrenze",  // ↳ Übergibt "Gilt bis Mitternacht, höchstens eine…
        ["market","households","climate","world"],Priority:5){Daily=true,  // ↳ Übergibt ["market","households","climate","world"]
        Brief="Du bestimmst, welche Ware das Dorf heute besonders nachfragt. Beachte Jahreszeit, Wetter, Preisverlauf und Lieferungen der Nachbarhöfe. Ohne klaren Grund wähle none."};  // ↳ Setzt Brief auf "Du bestimmst, welche Ware das Dorf heute…
    public Snapshot Read(Valley v,Intention i){  // ↳ Definiert Read mit Rückgabetyp Snapshot
        if(i.Actor!=0)return Snapshot.Refuse("Kein Zugriff.","Hofleitung erforderlich.");  // ↳ Liefert Snapshot.Refuse("Kein Zugriff."…, falls i.Actor!=0
        var now=v.S.Intelligence?.Demand is {} d&&d.Day==v.F.Day?d:null;  // ↳ Initialisiert now mit je nach v.S.Intelligence?.Demand… entweder d oder null
        if(now is {Final:true})return Snapshot.Refuse("Die Tagesnachfrage steht für heute fest.","Morgen entscheidet das Dorf neu.");  // ↳ Liefert Snapshot.Refuse("Die Tagesnachfrage steht…, falls now is {Final:true}
        var list=v.DemandCandidates();  // ↳ Initialisiert list mit v.DemandCandidates()
        var options=list.Select(c=>new OptionNote(c.Key,$"{Valley.Content.Goods[c.Key].Name} · {c.Cause} · Vortag {Euro.Show(c.Previous)}")).ToList();  // ↳ Initialisiert options mit eine Liste aus list.Select(c=>new OptionNote(c.Key…
        options.Add(new(DemandFocus.None,"Keine besondere Nachfrage"));  // ↳ Ergänzt new(DemandFocus.None,"Keine… in options
        string native=now!=null&&options.Any(o=>o.Id==now.Item)?now.Item:options[0].Id;  // ↳ Initialisiert native mit je nach now!=null&&options.Any(o… entweder now.Item oder options[0].Id
        string facts=$"{v.SeasonName} · Tag {v.F.Day} · {v.PublicWeather}";  // ↳ Initialisiert facts mit $"{v.SeasonName} · Tag {v.F.Day} · {v…
        string seal=facts+"/"+now?.Item+"/"+string.Join("|",options.Select(o=>o.Label));  // ↳ Initialisiert seal mit facts+"/"+now?.Item+"/"+string.Join("|"…
        return new(facts,"",seal,options,native,"Haushalte bieten am Hofstand für diese Ware etwas mehr.","Gilt bis Mitternacht."){  // ↳ Liefert eine neue Instanz mit (facts,"",seal,options,native,"Haushalte…
            GardenFacts=facts,Settled=now!=null};  // ↳ Setzt GardenFacts auf facts
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor!=0?No("Hofleitung erforderlich."):  // ↳ Check liefert je nach i.Actor!=0 entweder No("Hofleitung… oder v.Policy…
        v.Policy("economy").Mode!=Assistance.Autonomous?No("Die Tagesnachfrage entsteht nur im Modus Autonom."):  // ↳ Verknüpft die Teilausdrücke mit !=
        o.Id==DemandFocus.None||Valley.Content.Crop(o.Id)?Yes("Tagesnachfrage geprüft."):No("Unbekannte Ware.");  // ↳ Verknüpft die Teilausdrücke mit ||
    public Result Execute(Valley v,Intention i,OptionNote o)=>  // ↳ Execute liefert v.SetDemand(o.Id,v.DemandCandidates()…
        v.SetDemand(o.Id,v.DemandCandidates().FirstOrDefault(c=>c.Key==o.Id)?.Cause??"");  // ↳ Ruft v.SetDemand auf
}  // ↳ Ende von DemandPulse
