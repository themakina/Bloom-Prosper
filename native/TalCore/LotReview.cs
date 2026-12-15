using Bloom;
using static Bloom.Result;
namespace Tal;

// The standard is a management choice, not a way to change the grade or
// turn incomplete records into a certificate.
public sealed record LotStandard(int Grade=1,int Days=1,bool Trace=false)
{
    public bool Valid=>Grade is >=0 and <=2&&Days is >=0 and <=30;
}
public sealed record InspectionNote(int Day,int Lot,int Origin,string Item,int Grade,int Units,bool Held,LotStandard Standard);
public sealed record InspectionBook(LotStandard Standard,InspectionNote[] Recent)
{
    public const int Limit=32;
    public static bool Valid(State state){
        if(state.Inspections is not {} book)return true;
        if(book.Standard is not {Valid:true}||book.Recent is not {Length:<=Limit})return false;
        int day=state.Farm.Day;
        foreach(var n in book.Recent){
            if(n==null||n.Day<1||n.Day>day||n.Lot>=state.Farm.Next||n.Origin<1||n.Lot<n.Origin||
               !Valley.Produce(n.Item)||n.Grade is <0 or >2||n.Units is <1 or >1000||n.Standard is not {Valid:true})return false;
            day=n.Day;
        }
        var last=book.Recent.GroupBy(n=>n.Lot).ToDictionary(g=>g.Key,g=>g.First());
        foreach(var lot in state.Lots){
            if(!last.TryGetValue(lot.Id,out var note))continue;
            if(lot.Origin!=note.Origin||lot.Q!=note.Grade||lot.K!=note.Item||lot.N>note.Units||
               lot.HeldSince!=(note.Held?note.Day:0))return false;
        }
        return true;
    }
}

public sealed record Inspection(Lot Lot,int DaysLeft,bool Traced,int Fresh,string Findings,
    decimal Reference,string Blocked)
{
    public bool Hold=>Lot.HeldSince>0;
    public bool Meets=>Findings=="";
    public bool CanChange=>Blocked=="";
}
public sealed record ReviewPlan(int Day,int Revision,LotStandard Standard,int Units,Inspection Line)
{
    public bool CanApply=>Line.CanChange&&Units>0&&Units<=Line.Lot.N;
}

public sealed partial class Valley
{
    static readonly LotStandard StartingStandard=new();
    public LotStandard Standard=>S.Inspections?.Standard??StartingStandard;
    public Result SaveStandard(LotStandard plan){
        if(plan is not {Valid:true})return No("Bitte eine gültige Güte und 0 bis 30 Resttage wählen.");
        if(plan==Standard)return No("Der Prüfplan ist schon aktiv.");
        S.Inspections=new(plan,S.Inspections?.Recent??[]);
        Revision++;
        return Yes("Prüfplan gespeichert. Keine Ware gesperrt oder freigegeben.");
    }

    public int FreshPercent(Lot lot)=>Math.Clamp((lot.Until-F.Day+1)*100/(FreshDays(lot)+DayGain(lot)),1,100);
    public Inspection InspectLot(Lot lot,LotStandard plan){
        if(plan is not {Valid:true})throw new ArgumentOutOfRangeException(nameof(plan));
        bool trace=lot.Source>0&&(!Content.Recipe(lot.K)||lot.Inputs is {Count:>0}&&lot.Inputs.All(x=>x.Source>0));
        int left=lot.Until-F.Day;
        string findings="";
        if(lot.Q<plan.Grade)findings+="Güte unter "+Content.Quality[plan.Grade]+". ";
        if(left<plan.Days)findings+=$"Nur noch {left} Resttage. ";
        if(plan.Trace&&!trace)findings+="Herkunft nicht vollständig. ";
        string blocked=Carried(lot.Id)?"Erst die Ernte einlagern.":
            IngredientHeld(lot.K,lot.Q)?"Diese Güte ist für die Küche oder einen Imbiss eingeplant.":
            lot.HeldSince==0&&Uncommitted(lot)<lot.N?"Bereits auf einem Verkauf oder Transport. Auftrag abschließen oder abbrechen.":"";
        return new(lot,left,trace,FreshPercent(lot),findings.Trim(),Game.Value(lot.K,lot.Q,lot.N),blocked);
    }
    public ReviewPlan? PlanReview(int id,int units){
        if(FindLot(id) is not {} lot||units<1||units>lot.N||units<lot.N&&F.Next>=999_999_999)return null;
        return new(F.Day,Revision,Standard,units,InspectLot(lot,Standard));
    }
    public Result CommitReview(ReviewPlan? plan){
        if(plan?.Line?.Lot is not {} lot||!plan.CanApply)return No("Freie Menge und Reservierungen prüfen.");
        var actual=PlanReview(lot.Id,plan.Units);
        if(actual!=plan)return No("Die Charge oder der Prüfplan hat sich geändert. Bitte neu prüfen.");
        return ApplyReview(lot,plan.Units);
    }

    // Bulk hold is explicit. Orders and in-transit lots are never silently cancelled.
    public ReviewPlan[] ReviewExceptions()=>S.Lots.Where(l=>l.HeldSince==0)
        .Select(l=>new ReviewPlan(F.Day,Revision,Standard,l.N,InspectLot(l,Standard)))
        .Where(p=>p.CanApply&&!p.Line.Meets).OrderBy(p=>p.Line.Lot.Id).ToArray();
    public Result HoldExceptions(IReadOnlyList<ReviewPlan> plans){
        if(plans==null||plans.Count==0)return No("Es gibt keine freien Abweichungen.");
        var current=ReviewExceptions();
        if(!current.SequenceEqual(plans))return No("Die Auswahl ist überholt. Bitte neu prüfen.");
        var indices=S.Lots.Select((l,i)=>(l.Id,i)).ToDictionary(x=>x.Id,x=>x.i);
        foreach(var item in current)ApplyReview(item.Line.Lot,item.Units,indices[item.Line.Lot.Id]);
        return Yes($"{current.Length} Chargen gesperrt · {current.Sum(p=>p.Units)} Stück. Haltbarkeit läuft weiter.");
    }
    Result ApplyReview(Lot lot,int units,int index=-1){
        bool hold=lot.HeldSince==0;
        var changed=lot with{N=units,HeldSince=hold?F.Day:0};
        int pos=index>=0?index:S.Lots.IndexOf(lot);
        if(units==lot.N)S.Lots[pos]=changed;
        else{
            S.Lots[pos]=lot with{N=lot.N-units};
            changed=changed with{Id=F.Next++,Parent=lot.Origin};
            S.Lots.Add(changed);
        }
        var note=new InspectionNote(F.Day,changed.Id,lot.Origin,lot.K,lot.Q,units,hold,Standard);
        S.Inspections=new(Standard,(S.Inspections?.Recent??[]).Prepend(note).Take(InspectionBook.Limit).ToArray());
        Revision++;
        return Yes($"{units} × {Content.Goods[lot.K].Name} · Charge #{changed.Id} "+(hold?"gesperrt.":"freigegeben."));
    }
}
