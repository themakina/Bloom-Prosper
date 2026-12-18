using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Verschleiß und Instandhaltung als freiwillige Regel (BP-071.07). Der erste Ausschnitt gilt den Kühlzellen.
// Ohne die Regel nutzt sich nichts ab. Mit ihr altert jede Zelle jede Nacht um einen Punkt. Kühlt sie, kommt
// ein Punkt für die Nutzung hinzu, im Intensivbetrieb und in der Sommerhitze je ein weiterer. Ab 70 % ist
// Wartung fällig, bei 100 % fällt die Zelle aus, bis sie repariert ist. Vorbeugende Wartung kostet 5 % des
// Einbaupreises, die Reparatur 20 %. Beides bucht über die eine Buchungsstelle als Instandhaltung.
public sealed class Upkeep  // ↳ Definiert die Klasse Upkeep
{  // ↳ Beginn von Upkeep
    public bool Rule;  // ↳ Legt Rule vom Typ bool an
    public Dictionary<int,int> Wear=[];  // ↳ Initialisiert Wear mit []
    public int Services,Repairs;  // ↳ Legt Services, Repairs vom Typ int an
    public decimal Spent;  // ↳ Legt Spent vom Typ decimal an
}  // ↳ Ende von Upkeep

public sealed record UpkeepQuote(int Site,int Wear,bool Broken,decimal Cost,string Reason)  // ↳ Definiert den Datensatz UpkeepQuote
{  // ↳ Beginn von UpkeepQuote
    public bool Ok=>Reason=="";  // ↳ Ok liefert Reason==""
    public string Action=>Broken?"Reparieren":"Warten";  // ↳ Action liefert je nach Broken entweder "Reparieren" oder "Warten"
}  // ↳ Ende von UpkeepQuote

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int WearDue=70,WearFail=100;  // ↳ Legt WearDue, WearFail vom Typ int an
    public const decimal ServiceShare=.05m,RepairShare=.2m;  // ↳ Legt ServiceShare, RepairShare vom Typ decimal an
    public bool UpkeepRule=>S.Upkeep?.Rule==true;  // ↳ UpkeepRule liefert S.Upkeep?.Rule==true
    public int WearOf(int site)=>S.Upkeep?.Wear.GetValueOrDefault(site)??0;  // ↳ WearOf liefert S.Upkeep?.Wear… oder ersatzweise 0
    public bool Broken(int site)=>UpkeepRule&&WearOf(site)>=WearFail;  // ↳ Broken liefert UpkeepRule&&WearOf(site)>=WearFail

    public Result SetUpkeepRule(bool on){  // ↳ Definiert SetUpkeepRule mit Rückgabetyp Result
        if(on==UpkeepRule)return No(on?"Verschleiß und Wartung sind bereits aktiv.":"Verschleiß und Wartung sind bereits aus.");  // ↳ Ruft No auf, falls on==UpkeepRule
        (S.Upkeep??=new()).Rule=on;Revision++;  // ↳ Setzt (S.Upkeep??=new()).Rule auf on
        return Yes(on?"Verschleiß und Wartung aktiv · Kühlzellen brauchen ab 70 % Verschleiß eine Wartung.":"Verschleiß und Wartung aus · Nichts nutzt sich ab.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von SetUpkeepRule

    public UpkeepQuote ServiceQuote(int site){  // ↳ Definiert ServiceQuote mit Rückgabetyp UpkeepQuote
        int wear=WearOf(site);  // ↳ Initialisiert wear mit WearOf(site)
        bool broken=wear>=WearFail;  // ↳ Initialisiert broken mit wear>=WearFail
        var room=Cold(site);  // ↳ Initialisiert room mit Cold(site)
        decimal cost=room==null?0:Euro.Round(Cooler.Price*room.Racks*(broken?RepairShare:ServiceShare));  // ↳ Initialisiert cost mit je nach room==null entweder 0 oder Euro.Round(Cooler…
        string reason=!UpkeepRule?"Verschleiß und Wartung sind aus.":room==null?"Hier steht keine Kühlzelle.":  // ↳ Initialisiert reason mit je nach !UpkeepRule entweder "Verschleiß und… oder room==null?"Hier…
            wear==0?"Die Zelle ist frisch gewartet.":Busy?"Schließe zuerst laufende Arbeiten ab.":  // ↳ Verknüpft die Teilausdrücke mit ==
            F.Money<cost?$"Es fehlen {Euro.Show(cost-F.Money)}.":!Euro.Valid(F.Log.Cost+cost)?"Buchungsgrenze erreicht.":"";  // ↳ Verknüpft die Teilausdrücke mit <
        return new(site,wear,broken,cost,reason);  // ↳ Liefert eine neue Instanz mit (site,wear,broken,cost,reason)
    }  // ↳ Ende von ServiceQuote

    public Result Service(int site){  // ↳ Definiert Service mit Rückgabetyp Result
        var q=ServiceQuote(site);  // ↳ Initialisiert q mit ServiceQuote(site)
        if(!q.Ok)return No(q.Reason);  // ↳ Ruft No mit q.Reason auf, falls !q.Ok
        Pay("Instandhaltung",q.Cost,q.Broken?"repair":"service",site:site);  // ↳ Ruft Pay auf
        var u=S.Upkeep!;  // ↳ Initialisiert u mit S.Upkeep!
        u.Wear.Remove(site);u.Spent+=q.Cost;  // ↳ Entfernt site aus u.Wear
        if(q.Broken)u.Repairs++;else u.Services++;  // ↳ Erhöht u.Repairs um eins, falls q.Broken
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"{DepotName(site)} {(q.Broken?"repariert":"gewartet")}   ·   −{Euro.Show(q.Cost)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Service

    // After the night's cooling has been settled: age, use, load and summer heat.
    internal void WearAtDusk(HashSet<int> ran){  // ↳ Definiert die Aktion WearAtDusk
        if(S.Upkeep is not {Rule:true} u)return;  // ↳ Beendet den Aufruf, falls S.Upkeep is not {Rule:true} u
        foreach(var (id,room) in Ledger.Rooms){  // ↳ Setzt WearAtDusk fort
            int before=u.Wear.GetValueOrDefault(id);  // ↳ Initialisiert before mit u.Wear.GetValueOrDefault(id)
            if(before>=WearFail)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls before>=WearFail
            bool used=ran.Contains(id);  // ↳ Initialisiert used mit ran.Contains(id)
            int after=Math.Min(WearFail,before+1+(used?1:0)+(used&&room.Mode==2?1:0)+(used&&F.Season==1?1:0));  // ↳ Initialisiert after mit den kleineren Wert aus (WearFail,before+1+(used?1:0)+(used&&room…
            u.Wear[id]=after;  // ↳ Setzt u.Wear[id] auf after
            if(after>=WearFail)F.Log.Events.Add($"{DepotName(id)} · Kühlzelle ausgefallen. Reparatur nötig.");  // ↳ Ergänzt $"{DepotName(id)} · Kühlzelle… in F.Log.Events, falls after>=WearFail
            else if(before<WearDue&&after>=WearDue)F.Log.Events.Add($"{DepotName(id)} · Wartung fällig, Verschleiß {after} %.");  // ↳ Sonst gilt die Bedingung before<WearDue&&after>=WearDue
        }  // ↳ Ende von WearAtDusk
    }  // ↳ Ende von WearAtDusk

    internal static bool ValidUpkeep(State s){  // ↳ Definiert ValidUpkeep mit Rückgabetyp bool
        if(s.Upkeep is not {} u)return true;  // ↳ Liefert true, falls s.Upkeep is not {} u
        if(u.Services<0||u.Repairs<0||u.Spent<0||!Euro.Valid(u.Spent))return false;  // ↳ Liefert false, falls u.Services<0||u.Repairs<0||u…
        foreach(var (id,wear) in u.Wear)  // ↳ Setzt ValidUpkeep fort
            if(wear is <1 or >WearFail||s.Flow?.Rooms.ContainsKey(id)!=true)return false;  // ↳ Liefert false, falls wear is <1 or >WearFail||s.Flow?.Rooms…
        return true;  // ↳ Liefert true
    }  // ↳ Ende von ValidUpkeep
}  // ↳ Ende von Valley
