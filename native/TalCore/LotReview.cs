using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The standard is a management choice, not a way to change the grade or
// turn incomplete records into a certificate.
public sealed record LotStandard(int Grade=1,int Days=1,bool Trace=false)  // ↳ Definiert den Datensatz LotStandard
{  // ↳ Beginn von LotStandard
    public bool Valid=>Grade is >=0 and <=2&&Days is >=0 and <=30;  // ↳ Valid liefert Grade is >=0 and <=2&&Days is >=0 and <=30
}  // ↳ Ende von LotStandard
public sealed record InspectionNote(int Day,int Lot,int Origin,string Item,int Grade,int Units,bool Held,LotStandard Standard);  // ↳ Definiert den Datensatz InspectionNote
public sealed record InspectionBook(LotStandard Standard,InspectionNote[] Recent)  // ↳ Definiert den Datensatz InspectionBook
{  // ↳ Beginn von InspectionBook
    public const int Limit=32;  // ↳ Initialisiert Limit mit 32
    public static bool Valid(State state){  // ↳ Definiert Valid mit Rückgabetyp bool
        if(state.Inspections is not {} book)return true;  // ↳ Liefert true, falls state.Inspections is not {} book
        if(book.Standard is not {Valid:true}||book.Recent is not {Length:<=Limit})return false;  // ↳ Liefert false, falls book.Standard is not {Valid:true}||book…
        int day=state.Farm.Day;  // ↳ Initialisiert day mit state.Farm.Day
        foreach(var n in book.Recent){  // ↳ Verarbeitet jedes n aus book.Recent
            if(n==null||n.Day<1||n.Day>day||n.Lot>=state.Farm.Next||n.Origin<1||n.Lot<n.Origin||  // ↳ Liefert false, falls n==null||n.Day<1||n.Day>day||n.Lot>…
               !Valley.Produce(n.Item)||n.Grade is <0 or >2||n.Units is <1 or >1000||n.Standard is not {Valid:true})return false;  // ↳ Ergänzt die Bedingung n==null||n.Day<1||n.Day>day||n.Lot>=state…
            day=n.Day;  // ↳ Setzt day auf n.Day
        }  // ↳ Ende von Schleife über book.Recent
        var last=book.Recent.GroupBy(n=>n.Lot).ToDictionary(g=>g.Key,g=>g.First());  // ↳ Initialisiert last mit book.Recent.GroupBy(n=>n.Lot).ToDictionary…
        foreach(var lot in state.Lots){  // ↳ Verarbeitet jedes lot aus state.Lots
            if(!last.TryGetValue(lot.Id,out var note))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !last.TryGetValue(lot.Id,out var note)
            if(lot.Origin!=note.Origin||lot.Q!=note.Grade||lot.K!=note.Item||lot.N>note.Units||  // ↳ Liefert false, falls lot.Origin!=note.Origin||lot.Q!=note…
               lot.HeldSince!=(note.Held?note.Day:0))return false;  // ↳ Verknüpft die Teilausdrücke mit !=
        }  // ↳ Ende von Schleife über state.Lots
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Valid
}  // ↳ Ende von InspectionBook

public sealed record Inspection(Lot Lot,int DaysLeft,bool Traced,int Fresh,string Findings,  // ↳ Definiert den Datensatz Inspection
    decimal Reference,string Blocked)  // ↳ Übernimmt Reference vom Typ decimal
{  // ↳ Beginn von Inspection
    public bool Hold=>Lot.HeldSince>0;  // ↳ Hold liefert Lot.HeldSince>0
    public bool Meets=>Findings=="";  // ↳ Meets liefert Findings==""
    public bool CanChange=>Blocked=="";  // ↳ CanChange liefert Blocked==""
}  // ↳ Ende von Inspection
public sealed record ReviewPlan(int Day,int Revision,LotStandard Standard,int Units,Inspection Line)  // ↳ Definiert den Datensatz ReviewPlan
{  // ↳ Beginn von ReviewPlan
    public bool CanApply=>Line.CanChange&&Units>0&&Units<=Line.Lot.N;  // ↳ CanApply liefert Line.CanChange&&Units>0&&Units<=Line.Lot.N
}  // ↳ Ende von ReviewPlan

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    static readonly LotStandard StartingStandard=new();  // ↳ Initialisiert StartingStandard mit eine neue Instanz mit ()
    public LotStandard Standard=>S.Inspections?.Standard??StartingStandard;  // ↳ Standard liefert S.Inspections?… oder ersatzweise StartingStandard
    public Result SaveStandard(LotStandard plan){  // ↳ Definiert SaveStandard mit Rückgabetyp Result
        if(plan is not {Valid:true})return No("Bitte eine gültige Güte und 0 bis 30 Resttage wählen.");  // ↳ Meldet die Ablehnung „Bitte eine gültige Güte und 0 bis 30 Resttage wählen.“, falls plan is not {Valid:true}
        if(plan==Standard)return No("Der Prüfplan ist schon aktiv.");  // ↳ Meldet die Ablehnung „Der Prüfplan ist schon aktiv.“, falls plan==Standard
        S.Inspections=new(plan,S.Inspections?.Recent??[]);  // ↳ Setzt S.Inspections auf eine neue Instanz mit (plan,S.Inspections?.Recent??[])
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes("Prüfplan gespeichert. Keine Ware gesperrt oder freigegeben.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von SaveStandard

    public int FreshPercent(Lot lot)=>Math.Clamp((lot.Until-F.Day+1)*100/(FreshDays(lot)+DayGain(lot)),1,100);  // ↳ FreshPercent liefert den begrenzten Wert aus ((lot.Until-F.Day+1)*100/(FreshDays(lot)…
    public Inspection InspectLot(Lot lot,LotStandard plan){  // ↳ Definiert InspectLot mit Rückgabetyp Inspection
        if(plan is not {Valid:true})throw new ArgumentOutOfRangeException(nameof(plan));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls plan is not {Valid:true}
        bool trace=lot.Source>0&&(!Content.Recipe(lot.K)||lot.Inputs is {Count:>0}&&lot.Inputs.All(x=>x.Source>0));  // ↳ Initialisiert trace mit lot.Source>0&&(!Content.Recipe(lot.K)||lot…
        int left=lot.Until-F.Day;  // ↳ Initialisiert left mit lot.Until-F.Day
        string findings="";  // ↳ Initialisiert findings mit ""
        if(lot.Q<plan.Grade)findings+="Güte unter "+Content.Quality[plan.Grade]+". ";  // ↳ Ergänzt findings um "Güte unter "+Content.Quality…, falls lot.Q<plan.Grade
        if(left<plan.Days)findings+=$"Nur noch {left} Resttage. ";  // ↳ Ergänzt findings um $"Nur noch {left} Resttage. ", falls left<plan.Days
        if(plan.Trace&&!trace)findings+="Herkunft nicht vollständig. ";  // ↳ Ergänzt findings um "Herkunft nicht vollständig. ", falls plan.Trace&&!trace
        string blocked=Carried(lot.Id)?"Erst die Ernte einlagern.":  // ↳ Initialisiert blocked mit je nach Carried(lot.Id) entweder "Erst die Ernte… oder IngredientHeld…
            IngredientHeld(lot.K,lot.Q)?"Diese Güte ist für die Küche oder einen Imbiss eingeplant.":  // ↳ Ruft IngredientHeld auf
            BoundStems(lot.Id)>0?FlowerHold:
            lot.HeldSince==0&&Uncommitted(lot)<lot.N?"Bereits auf einem Verkauf oder Transport. Auftrag abschließen oder abbrechen.":"";  // ↳ Verknüpft die Teilausdrücke mit &&
        return new(lot,left,trace,FreshPercent(lot),findings.Trim(),Game.Value(lot.K,lot.Q,lot.N),blocked);  // ↳ Liefert eine neue Instanz mit (lot,left,trace,FreshPercent(lot),findings…
    }  // ↳ Ende von InspectLot
    public ReviewPlan? PlanReview(int id,int units){  // ↳ Definiert PlanReview mit Rückgabetyp ReviewPlan?
        if(FindLot(id) is not {} lot||units<1||units>lot.N||units<lot.N&&F.Next>=999_999_999)return null;  // ↳ Liefert null, falls FindLot(id) is not {}…
        return new(F.Day,Revision,Standard,units,InspectLot(lot,Standard));  // ↳ Liefert eine neue Instanz mit (F.Day,Revision,Standard,units,InspectLot…
    }  // ↳ Ende von PlanReview
    public Result CommitReview(ReviewPlan? plan){  // ↳ Definiert CommitReview mit Rückgabetyp Result
        if(plan?.Line?.Lot is not {} lot||!plan.CanApply)return No("Freie Menge und Reservierungen prüfen.");  // ↳ Meldet die Ablehnung „Freie Menge und Reservierungen prüfen.“, falls plan?.Line?.Lot is not {} lot||!plan…
        var actual=PlanReview(lot.Id,plan.Units);  // ↳ Initialisiert actual mit PlanReview(lot.Id,plan.Units)
        if(actual!=plan)return No("Die Charge oder der Prüfplan hat sich geändert. Bitte neu prüfen.");  // ↳ Ruft No auf, falls actual!=plan
        return ApplyReview(lot,plan.Units);  // ↳ Liefert ApplyReview(lot,plan.Units)
    }  // ↳ Ende von CommitReview

    // Bulk hold is explicit. Orders and in-transit lots are never silently cancelled.
    public ReviewPlan[] ReviewExceptions()=>S.Lots.Where(l=>l.HeldSince==0)  // ↳ ReviewExceptions liefert ein Array aus S.Lots.Where(l=>l.HeldSince==0) .Select(l…
        .Select(l=>new ReviewPlan(F.Day,Revision,Standard,l.N,InspectLot(l,Standard)))  // ↳ Ergänzt die Argumente von S.Lots.Where(l=>l.HeldSince=…
        .Where(p=>p.CanApply&&!p.Line.Meets).OrderBy(p=>p.Line.Lot.Id).ToArray();  // ↳ Ergänzt die Argumente von S.Lots.Where(l=>l.HeldSince=…
    public Result HoldExceptions(IReadOnlyList<ReviewPlan> plans){  // ↳ Definiert HoldExceptions mit Rückgabetyp Result
        if(plans==null||plans.Count==0)return No("Es gibt keine freien Abweichungen.");  // ↳ Meldet die Ablehnung „Es gibt keine freien Abweichungen.“, falls plans==null||plans.Count==0
        var current=ReviewExceptions();  // ↳ Initialisiert current mit ReviewExceptions()
        if(!current.SequenceEqual(plans))return No("Die Auswahl ist überholt. Bitte neu prüfen.");  // ↳ Meldet die Ablehnung „Die Auswahl ist überholt. Bitte neu prüfen.“, falls !current.SequenceEqual(plans)
        var indices=S.Lots.Select((l,i)=>(l.Id,i)).ToDictionary(x=>x.Id,x=>x.i);  // ↳ Initialisiert indices mit S.Lots.Select((l,i)=>(l.Id,i))…
        foreach(var item in current)ApplyReview(item.Line.Lot,item.Units,indices[item.Line.Lot.Id]);  // ↳ Verarbeitet jedes item aus current
        return Yes($"{current.Length} Chargen gesperrt · {current.Sum(p=>p.Units)} Stück. Haltbarkeit läuft weiter.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von HoldExceptions
    Result ApplyReview(Lot lot,int units,int index=-1){  // ↳ Definiert ApplyReview mit Rückgabetyp Result
        bool hold=lot.HeldSince==0;  // ↳ Initialisiert hold mit lot.HeldSince==0
        var changed=lot with{N=units,HeldSince=hold?F.Day:0};  // ↳ Initialisiert changed mit eine Kopie von lot mit angepassten Werten
        int pos=index>=0?index:S.Lots.IndexOf(lot);  // ↳ Initialisiert pos mit je nach index>=0 entweder index oder S.Lots.IndexOf…
        if(units==lot.N)S.Lots[pos]=changed;  // ↳ Setzt S.Lots[pos] auf changed, falls units==lot.N
        else{  // ↳ Führt den Alternativzweig aus
            S.Lots[pos]=lot with{N=lot.N-units};  // ↳ Setzt S.Lots[pos] auf eine Kopie von lot mit angepassten Werten
            changed=changed with{Id=F.Next++,Parent=lot.Origin};  // ↳ Setzt changed auf eine Kopie von changed mit angepassten Werten
            S.Lots.Add(changed);  // ↳ Ergänzt changed in S.Lots
        }  // ↳ Ende von Alternativzweig
        var note=new InspectionNote(F.Day,changed.Id,lot.Origin,lot.K,lot.Q,units,hold,Standard);  // ↳ Initialisiert note mit ein neues Objekt vom Typ InspectionNote
        S.Inspections=new(Standard,(S.Inspections?.Recent??[]).Prepend(note).Take(InspectionBook.Limit).ToArray());  // ↳ Setzt S.Inspections auf eine neue Instanz mit (Standard,(S.Inspections?.Recent??[])…
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"{units} × {Content.Goods[lot.K].Name} · Charge #{changed.Id} "+(hold?"gesperrt.":"freigegeben."));  // ↳ Ruft Yes auf
    }  // ↳ Ende von ApplyReview
}  // ↳ Ende von Valley
