using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// A template is a set of preferences. No stock, price, path, worker shift
// or customer wallet is held between runs. Only a confirmed trip commits.
public sealed record RouteSheet(int Id,Shipment Rules,int Interval,int Created)  // ↳ Definiert den Datensatz RouteSheet
{  // ↳ Beginn von RouteSheet
    public int Completed,Last,Units;  // ↳ Legt Completed, Last, Units vom Typ int an
    public decimal Revenue;  // ↳ Legt Revenue vom Typ decimal an
    public int Next=>Interval==0?0:(Last==0?Created:Last)+Interval;  // ↳ Next liefert je nach Interval==0 entweder 0 oder (Last==0?Created:…
}  // ↳ Ende von RouteSheet
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public IReadOnlyList<RouteSheet> RouteBook=>S.Flow?.Book??(IReadOnlyList<RouteSheet>)Array.Empty<RouteSheet>();  // ↳ RouteBook liefert S.Flow?.Book oder ersatzweise (IReadOnlyList<Route…
    public int DueRoutes=>RouteBook.Count(x=>x.Interval>0&&x.Next<=F.Day&&x.Id!=Trip?.Sheet);  // ↳ DueRoutes liefert RouteBook.Count(x=>x.Interval>0&&x.Next<=F…
    static Shipment Normalize(Shipment s)=>s with{Lot=0,Mask=s.Target==Village?s.Mask:15,Fastest=s.Target!=Village||s.Fastest};  // ↳ Normalize liefert eine Kopie von s mit angepassten Werten
    // Only visible controls distinguish templates. Toggling the destination
    // may leave a household filter on the draft which is irrelevant to storage.
    public RouteSheet? FindRoute(Shipment rules){  // ↳ Definiert FindRoute mit Rückgabetyp RouteSheet?
        if(rules.Lot!=0)return null;  // ↳ Liefert null, falls rules.Lot!=0
        var normalized=Normalize(rules);  // ↳ Initialisiert normalized mit Normalize(rules)
        return RouteBook.SingleOrDefault(x=>x.Rules==normalized);  // ↳ Liefert RouteBook.SingleOrDefault(x=>x.Rules=…
    }  // ↳ Ende von FindRoute
    static bool TemplateOK(Shipment m)=>m.Limit>=1&&m.Limit<=(m.Staff?BasketLimit:BarrowLimit)&&m.Mask is >0 and <=15&&  // ↳ TemplateOK liefert m.Limit>=1&&m.Limit<=(m…
        m.Source>=0&&m.Target>=Village&&m.Target!=m.Source&&m==Normalize(m);  // ↳ Verknüpft die Teilausdrücke mit >=
    public string PlanObstacle(Shipment m){  // ↳ Definiert PlanObstacle mit Rückgabetyp string
        if(!TemplateOK(Normalize(m)))return "Menge, Lager und Empfänger prüfen.";  // ↳ Liefert "Menge, Lager und Empfänger prüfen.", falls !TemplateOK(Normalize(m))
        if(m.Lot!=0)return "Für wiederkehrende Touren automatisch mischen.";  // ↳ Liefert "Für wiederkehrende Touren automatisch…, falls m.Lot!=0
        if(m.Source>0&&(Depot(m.Source)==null||Cold(m.Source)==null)||  // ↳ Liefert "Kühlort fehlt. Bitte das Lager neu wählen…, falls m.Source>0&&(Depot(m.Source)==null||Cold…
           m.Target>0&&(Depot(m.Target)==null||Cold(m.Target)==null))return "Kühlort fehlt. Bitte das Lager neu wählen.";  // ↳ Verknüpft die Teilausdrücke mit &&
        if(m.Limit>TransportLimit(m.Staff))return "Traglast reicht nicht.";  // ↳ Liefert "Traglast reicht nicht.", falls m.Limit>TransportLimit(m.Staff)
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von PlanObstacle
    public Result SaveRoute(Shipment rules,int interval){  // ↳ Definiert SaveRoute mit Rückgabetyp Result
        if(interval is <0 or >56)return No("Wähle 1 bis 56 Spieltage oder manuell.");  // ↳ Meldet die Ablehnung „Wähle 1 bis 56 Spieltage oder manuell.“, falls interval is <0 or >56
        string reason=PlanObstacle(rules);  // ↳ Initialisiert reason mit PlanObstacle(rules)
        if(reason!="")return No(reason);  // ↳ Ruft No mit reason auf, falls reason!=""
        rules=Normalize(rules);  // ↳ Setzt rules auf Normalize(rules)
        var old=FindRoute(rules);  // ↳ Initialisiert old mit FindRoute(rules)
        if(old!=null){  // ↳ Führt den Zweig aus, wenn old!=null
            if(Trip?.Sheet==old.Id)return No("Diese Vorlage ist gerade im Einsatz.");  // ↳ Meldet die Ablehnung „Diese Vorlage ist gerade im Einsatz.“, falls Trip?.Sheet==old.Id
            if(old.Interval==interval)return No("Dieser Lieferplan ist bereits gespeichert.");  // ↳ Meldet die Ablehnung „Dieser Lieferplan ist bereits gespeichert.“, falls old.Interval==interval
            Ledger.Book![Ledger.Book.IndexOf(old)]=old with{Interval=interval};Revision++;  // ↳ Setzt Ledger.Book![Ledger.Book… auf eine Kopie von old mit angepassten Werten
            return Yes("Erinnerung angepasst. Alle bisherigen Touren bleiben erfasst.");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung old!=null
        var entry=new RouteSheet(F.Next++,rules,interval,F.Day);  // ↳ Initialisiert entry mit ein neues Objekt vom Typ RouteSheet
        (Ledger.Book??=[]).Add(entry);Revision++;  // ↳ Ergänzt entry in (Ledger.Book??=[])
        return Yes($"Plan #{entry.Id} gespeichert. Keine Reservierung oder Buchung.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von SaveRoute
    public Result ForgetRoute(int id){  // ↳ Definiert ForgetRoute mit Rückgabetyp Result
        if(Trip?.Sheet==id)return No("Erst die Fahrt abschließen.");  // ↳ Meldet die Ablehnung „Erst die Fahrt abschließen.“, falls Trip?.Sheet==id
        if(S.Flow?.Book?.RemoveAll(x=>x.Id==id)!=1)return No("Plan nicht gefunden.");  // ↳ Meldet die Ablehnung „Plan nicht gefunden.“, falls S.Flow?.Book?.RemoveAll(x=>x.Id==id)!=1
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes("Vorlage gelöscht. Lieferbelege bleiben erhalten.");  // ↳ Meldet den Erfolg „Vorlage gelöscht. Lieferbelege bleiben erhalten.“
    }  // ↳ Ende von ForgetRoute
    public Result SendPlan(int id,Manifest offer){  // ↳ Definiert SendPlan mit Rückgabetyp Result
        var entry=RouteBook.SingleOrDefault(x=>x.Id==id);  // ↳ Initialisiert entry mit RouteBook.SingleOrDefault(x=>x.Id==id)
        if(entry==null||entry!=FindRoute(offer.Options))return No("Vorlage oder Ladung hat sich geändert.");  // ↳ Meldet die Ablehnung „Vorlage oder Ladung hat sich geändert.“, falls entry==null||entry!=FindRoute(offer…
        var result=Send(offer);  // ↳ Initialisiert result mit Send(offer)
        if(result.Ok){Trip!.Sheet=id;RememberFreight();}  // ↳ Die gerade geprüfte Vorlage wird erst nach erfolgreichem Versand Teil der Zusage.
        return result;  // ↳ Liefert result
    }  // ↳ Ende von SendPlan
    void PostRoute(Freight f,int units,decimal due,bool completed){  // ↳ Definiert die Aktion PostRoute
        if(f.Sheet==0)return;  // ↳ Beendet den Aufruf, falls f.Sheet==0
        var entry=RouteBook.Single(x=>x.Id==f.Sheet);  // ↳ Initialisiert entry mit den eindeutigen Treffer aus RouteBook
        entry.Units+=units;entry.Revenue+=due;  // ↳ Ergänzt entry.Units um units
        if(completed){entry.Completed++;entry.Last=F.Day;}  // ↳ Führt den Zweig aus, wenn completed
    }  // ↳ Ende von PostRoute
    internal static bool ValidRoutes(State s,HashSet<int> ids){  // ↳ Definiert ValidRoutes mit Rückgabetyp bool
        var flow=s.Flow;  // ↳ Initialisiert flow mit s.Flow
        if(flow==null)return true;  // ↳ Liefert true, falls flow==null
        var options=new HashSet<Shipment>();  // ↳ Initialisiert options mit ein neues Objekt vom Typ HashSet<Shipment>
        long moved=0,sold=0;decimal total=0;  // ↳ Legt moved, sold vom Typ long an
        if(flow.Book!=null)foreach(var entry in flow.Book){  // ↳ Führt den Zweig aus, wenn flow.Book!=null
            var m=entry.Rules;  // ↳ Initialisiert m mit entry.Rules
            if(entry.Id<=0||entry.Id>=s.Farm.Next||!ids.Add(entry.Id)||entry.Created<1||entry.Created>s.Farm.Day||  // ↳ Liefert false, falls entry.Id<=0||entry.Id>=s.Farm.Next||!ids…
                m==null||!TemplateOK(m)||m.Source>=entry.Id||m.Target>=entry.Id||!options.Add(m)||entry.Interval is <0 or >56||  // ↳ Verknüpft die Teilausdrücke mit ==
                entry.Completed<0||entry.Units<entry.Completed||entry.Last>s.Farm.Day||  // ↳ Verknüpft die Teilausdrücke mit <
                (entry.Completed==0?entry.Last!=0:entry.Last<entry.Created)||!Euro.Valid(entry.Revenue))return false;  // ↳ Ergänzt die Bedingung entry.Id<=0||entry.Id>=s.Farm.Next||!ids…
            if(m.Target==Village){  // ↳ Führt den Zweig aus, wenn m.Target==Village
                if((entry.Revenue>0)!=(entry.Units>0))return false;  // ↳ Liefert false, falls (entry.Revenue>0)!=(entry.Units>0)
                sold+=entry.Units;total+=entry.Revenue;  // ↳ Ergänzt sold um entry.Units
            }else{  // ↳ Ende von Bedingung m.Target==Village
                if(entry.Revenue!=0)return false;  // ↳ Liefert false, falls entry.Revenue!=0
                moved+=entry.Units;  // ↳ Ergänzt moved um entry.Units
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Schleife über flow.Book
        if(sold>flow.Sales||total>flow.Turnover||moved>flow.Transfers)return false;  // ↳ Liefert false, falls sold>flow.Sales||total>flow…
        if(flow.Trip is not {Sheet:not 0} trip)return true;  // ↳ Liefert true, falls flow.Trip is not {Sheet:not 0} trip
        var active=flow.Book?.SingleOrDefault(x=>x.Id==trip.Sheet)?.Rules;  // ↳ Initialisiert active mit flow.Book?.SingleOrDefault(x=>x.Id==trip…
        return active!=null&&active.Source==trip.Source&&active.Target==trip.Target&&active.Staff==(trip.Actor==1)&&  // ↳ Liefert active!=null&&active.Source==trip…
            trip.Units<=active.Limit&&(trip.Target!=Village||trip.Lines.All(p=>p.Person is >=2 and <=5&&(active.Mask&(1<<(p.Person-2)))!=0));  // ↳ Verknüpft die Teilausdrücke mit <=
    }  // ↳ Ende von ValidRoutes
}  // ↳ Ende von Valley
