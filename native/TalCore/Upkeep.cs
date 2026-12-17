using Bloom;
using static Bloom.Result;
namespace Tal;

// Verschleiß und Instandhaltung als freiwillige Regel (BP-071.07). Der erste Ausschnitt gilt den Kühlzellen.
// Ohne die Regel nutzt sich nichts ab. Mit ihr altert jede Zelle jede Nacht um einen Punkt. Kühlt sie, kommt
// ein Punkt für die Nutzung hinzu, im Intensivbetrieb und in der Sommerhitze je ein weiterer. Ab 70 % ist
// Wartung fällig, bei 100 % fällt die Zelle aus, bis sie repariert ist. Vorbeugende Wartung kostet 5 % des
// Einbaupreises, die Reparatur 20 %. Beides bucht über die eine Buchungsstelle als Instandhaltung.
public sealed class Upkeep
{
    public bool Rule;
    public Dictionary<int,int> Wear=[];
    public int Services,Repairs;
    public decimal Spent;
}

public sealed record UpkeepQuote(int Site,int Wear,bool Broken,decimal Cost,string Reason)
{
    public bool Ok=>Reason=="";
    public string Action=>Broken?"Reparieren":"Warten";
}

public sealed partial class Valley
{
    public const int WearDue=70,WearFail=100;
    public const decimal ServiceShare=.05m,RepairShare=.2m;
    public bool UpkeepRule=>S.Upkeep?.Rule==true;
    public int WearOf(int site)=>S.Upkeep?.Wear.GetValueOrDefault(site)??0;
    public bool Broken(int site)=>UpkeepRule&&WearOf(site)>=WearFail;

    public Result SetUpkeepRule(bool on){
        if(on==UpkeepRule)return No(on?"Verschleiß und Wartung sind bereits aktiv.":"Verschleiß und Wartung sind bereits aus.");
        (S.Upkeep??=new()).Rule=on;Revision++;
        return Yes(on?"Verschleiß und Wartung aktiv · Kühlzellen brauchen ab 70 % Verschleiß eine Wartung.":"Verschleiß und Wartung aus · Nichts nutzt sich ab.");
    }

    public UpkeepQuote ServiceQuote(int site){
        int wear=WearOf(site);
        bool broken=wear>=WearFail;
        var room=Cold(site);
        decimal cost=room==null?0:Euro.Round(Cooler.Price*room.Racks*(broken?RepairShare:ServiceShare));
        string reason=!UpkeepRule?"Verschleiß und Wartung sind aus.":room==null?"Hier steht keine Kühlzelle.":
            wear==0?"Die Zelle ist frisch gewartet.":Busy?"Schließe zuerst laufende Arbeiten ab.":
            F.Money<cost?$"Es fehlen {Euro.Show(cost-F.Money)}.":!Euro.Valid(F.Log.Cost+cost)?"Buchungsgrenze erreicht.":"";
        return new(site,wear,broken,cost,reason);
    }

    public Result Service(int site){
        var q=ServiceQuote(site);
        if(!q.Ok)return No(q.Reason);
        Pay("Instandhaltung",q.Cost,q.Broken?"repair":"service",site:site);
        var u=S.Upkeep!;
        u.Wear.Remove(site);u.Spent+=q.Cost;
        if(q.Broken)u.Repairs++;else u.Services++;
        Revision++;
        return Yes($"{DepotName(site)} {(q.Broken?"repariert":"gewartet")}   ·   −{Euro.Show(q.Cost)}");
    }

    // After the night's cooling has been settled: age, use, load and summer heat.
    internal void WearAtDusk(HashSet<int> ran){
        if(S.Upkeep is not {Rule:true} u)return;
        foreach(var (id,room) in Ledger.Rooms){
            int before=u.Wear.GetValueOrDefault(id);
            if(before>=WearFail)continue;
            bool used=ran.Contains(id);
            int after=Math.Min(WearFail,before+1+(used?1:0)+(used&&room.Mode==2?1:0)+(used&&F.Season==1?1:0));
            u.Wear[id]=after;
            if(after>=WearFail)F.Log.Events.Add($"{DepotName(id)} · Kühlzelle ausgefallen. Reparatur nötig.");
            else if(before<WearDue&&after>=WearDue)F.Log.Events.Add($"{DepotName(id)} · Wartung fällig, Verschleiß {after} %.");
        }
    }

    internal static bool ValidUpkeep(State s){
        if(s.Upkeep is not {} u)return true;
        if(u.Services<0||u.Repairs<0||u.Spent<0||!Euro.Valid(u.Spent))return false;
        foreach(var (id,wear) in u.Wear)
            if(wear is <1 or >WearFail||s.Flow?.Rooms.ContainsKey(id)!=true)return false;
        return true;
    }
}
