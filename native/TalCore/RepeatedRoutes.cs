using Bloom;
using static Bloom.Result;
namespace Tal;

// A template is a set of preferences. No stock, price, path, worker shift
// or customer wallet is held between runs. Only a confirmed trip commits.
public sealed record RouteSheet(int Id,Shipment Rules,int Interval,int Created)
{
    public int Completed,Last,Units;
    public decimal Revenue;
    public int Next=>Interval==0?0:(Last==0?Created:Last)+Interval;
}
public sealed partial class Valley
{
    public IReadOnlyList<RouteSheet> RouteBook=>S.Flow?.Book??(IReadOnlyList<RouteSheet>)Array.Empty<RouteSheet>();
    public int DueRoutes=>RouteBook.Count(x=>x.Interval>0&&x.Next<=F.Day&&x.Id!=Trip?.Sheet);
    static Shipment Normalize(Shipment s)=>s with{Lot=0,Mask=s.Target==Village?s.Mask:15,Fastest=s.Target!=Village||s.Fastest};
    // Only visible controls distinguish templates. Toggling the destination
    // may leave a household filter on the draft which is irrelevant to storage.
    public RouteSheet? FindRoute(Shipment rules){
        if(rules.Lot!=0)return null;
        var normalized=Normalize(rules);
        return RouteBook.SingleOrDefault(x=>x.Rules==normalized);
    }
    static bool TemplateOK(Shipment m)=>m.Limit>=1&&m.Limit<=(m.Staff?BasketLimit:BarrowLimit)&&m.Mask is >0 and <=15&&
        m.Source>=0&&m.Target>=Village&&m.Target!=m.Source&&m==Normalize(m);
    public string PlanObstacle(Shipment m){
        if(!TemplateOK(Normalize(m)))return "Menge, Lager und Empfänger prüfen.";
        if(m.Lot!=0)return "Für wiederkehrende Touren automatisch mischen.";
        if(m.Source>0&&(Depot(m.Source)==null||Cold(m.Source)==null)||
           m.Target>0&&(Depot(m.Target)==null||Cold(m.Target)==null))return "Kühlort fehlt. Bitte das Lager neu wählen.";
        if(m.Limit>TransportLimit(m.Staff))return "Traglast reicht nicht.";
        return "";
    }
    public Result SaveRoute(Shipment rules,int interval){
        if(interval is <0 or >56)return No("Wähle 1 bis 56 Spieltage oder manuell.");
        string reason=PlanObstacle(rules);
        if(reason!="")return No(reason);
        rules=Normalize(rules);
        var old=FindRoute(rules);
        if(old!=null){
            if(Trip?.Sheet==old.Id)return No("Diese Vorlage ist gerade im Einsatz.");
            if(old.Interval==interval)return No("Dieser Lieferplan ist bereits gespeichert.");
            Ledger.Book![Ledger.Book.IndexOf(old)]=old with{Interval=interval};Revision++;
            return Yes("Erinnerung angepasst. Alle bisherigen Touren bleiben erfasst.");
        }
        var entry=new RouteSheet(F.Next++,rules,interval,F.Day);
        (Ledger.Book??=[]).Add(entry);Revision++;
        return Yes($"Plan #{entry.Id} gespeichert. Keine Reservierung oder Buchung.");
    }
    public Result ForgetRoute(int id){
        if(Trip?.Sheet==id)return No("Erst die Fahrt abschließen.");
        if(S.Flow?.Book?.RemoveAll(x=>x.Id==id)!=1)return No("Plan nicht gefunden.");
        Revision++;
        return Yes("Vorlage gelöscht. Lieferbelege bleiben erhalten.");
    }
    public Result SendPlan(int id,Manifest offer){
        var entry=RouteBook.SingleOrDefault(x=>x.Id==id);
        if(entry==null||entry!=FindRoute(offer.Options))return No("Vorlage oder Ladung hat sich geändert.");
        var result=Send(offer);
        if(result.Ok)Trip!.Sheet=id;
        return result;
    }
    void PostRoute(Freight f,int units,decimal due,bool completed){
        if(f.Sheet==0)return;
        var entry=RouteBook.Single(x=>x.Id==f.Sheet);
        entry.Units+=units;entry.Revenue+=due;
        if(completed){entry.Completed++;entry.Last=F.Day;}
    }
    internal static bool ValidRoutes(State s,HashSet<int> ids){
        var flow=s.Flow;
        if(flow==null)return true;
        var options=new HashSet<Shipment>();
        long moved=0,sold=0;decimal total=0;
        if(flow.Book!=null)foreach(var entry in flow.Book){
            var m=entry.Rules;
            if(entry.Id<=0||entry.Id>=s.Farm.Next||!ids.Add(entry.Id)||entry.Created<1||entry.Created>s.Farm.Day||
                m==null||!TemplateOK(m)||m.Source>=entry.Id||m.Target>=entry.Id||!options.Add(m)||entry.Interval is <0 or >56||
                entry.Completed<0||entry.Units<entry.Completed||entry.Last>s.Farm.Day||
                (entry.Completed==0?entry.Last!=0:entry.Last<entry.Created)||!Euro.Valid(entry.Revenue))return false;
            if(m.Target==Village){
                if((entry.Revenue>0)!=(entry.Units>0))return false;
                sold+=entry.Units;total+=entry.Revenue;
            }else{
                if(entry.Revenue!=0)return false;
                moved+=entry.Units;
            }
        }
        if(sold>flow.Sales||total>flow.Turnover||moved>flow.Transfers)return false;
        if(flow.Trip is not {Sheet:not 0} trip)return true;
        var active=flow.Book?.SingleOrDefault(x=>x.Id==trip.Sheet)?.Rules;
        return active!=null&&active.Source==trip.Source&&active.Target==trip.Target&&active.Staff==(trip.Actor==1)&&
            trip.Units<=active.Limit&&(trip.Target!=Village||trip.Lines.All(p=>p.Person is >=2 and <=5&&(active.Mask&(1<<(p.Person-2)))!=0));
    }
}
