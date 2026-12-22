using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// These are priorities, never instructions to walk through a wall or modify a plant.
// Public life depends on public information. Each household applies its own private needs.
public sealed record VillagePlan(int Day,string Focus)  // ↳ Definiert den Datensatz VillagePlan
{  // ↳ Beginn von VillagePlan
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]  // ↳ Bestehende Pläne ohne Vormerkung bleiben abgeschlossen.
    public int? ReviewRevision {get;init;}  // ↳ Nur der automatische Morgenplan darf eine einmalige Rückfrage vormerken.
    internal bool Valid(int today)=>Day==today&&ReviewRevision is not <0&&Focus is "shelter" or "fair" or "garden" or "social";  // ↳ Alte Spielstände benötigen keine neue Angabe.
    public string Caption=>Focus switch{"shelter"=>"Kurze Wege","fair"=>"Markttag","garden"=>"Blütenrunde",_=>"Treffen am Gasthof"};  // ↳ Caption liefert den passenden Fall für Focus
}  // ↳ Ende von VillagePlan
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public VillagePlan? DayPlan=>S.Intelligence?.Village is {} plan&&Policy("dynamics").CanOrder?plan:null;  // ↳ DayPlan liefert je nach S.Intelligence?.Village… entweder plan oder null
    internal bool VillagePending=>DayPlan is {ReviewRevision:int revision} plan&&plan.Day==F.Day&&revision==S.Intelligence!.SettingsRevision;  // ↳ Eine geänderte Freigabe reaktiviert keine alte Frage.
    internal void OfferVillageReview(){  // ↳ Nur nach einer automatischen Kernentscheidung mit Alternativen vormerken.
        if(S.Intelligence is {Village:{} plan} book)book.Village=plan with{ReviewRevision=book.SettingsRevision};  // ↳ Der am Morgen bestätigte Rahmen gilt über das Laden hinweg.
    }  // ↳ Manuell bestätigte Tagespläne erhalten keine Vormerkung.
    internal bool TakeVillageReview(){  // ↳ Erst vor dem Einreihen verbrauchen, nicht bei bloßer Vorschau oder zu wenig Speicher.
        if(!VillagePending||S.Intelligence is not {Village:{} plan} book)return false;  // ↳ Ein zweiter Versand braucht einen neuen Tag.
        book.Village=plan with{ReviewRevision=null};  // ↳ Auch ein Abbruch oder eine Sicherung während der Antwort darf nicht zum Neuversand führen.
        return true;  // ↳ Der Treffpunkt selbst bleibt bis zur geprüften Antwort unverändert.
    }  // ↳ Ende der einmaligen Rückfrage.
    internal string PublicWeather=>$"{Content.Weather[F.Weather]} · morgen {Content.Weather[F.Forecast]}"+  // ↳ PublicWeather liefert $"{Content.Weather[F.Weather]} · morgen…
        (DryStage>0?$" · {DryStageName(DryStage)}, Tag {DryDays} ohne Niederschlag":"")+  // ↳ Ergänzt die Deklaration von PublicWeather
        (WetStage>0?$" · {WetStageName(WetStage)}, Tag {WetDays} der Nässe":"")+  // ↳ Ergänzt die Deklaration von PublicWeather
        (FrostCounts&&FrostStage>0?$" · {FrostStageName(FrostStage)}, {S.Frost!.Cold} °C in der Nacht nach Tag {S.Frost.Last}":"");  // ↳ Ergänzt die Deklaration von PublicWeather
    internal string LocalFocus=>F.Weather=="rain"?"shelter":(Mix(S.Seed,F.Day+739)%4) switch{  // ↳ LocalFocus liefert je nach F.Weather=="rain" entweder "shelter" oder (Mix(S.Seed,F.Day…
        0=>"fair",1=>"social",_=>"garden"};  // ↳ Für 0 gilt "fair"
    internal Result PlanVillage(string focus){  // ↳ Definiert PlanVillage mit Rückgabetyp Result
        var plan=new VillagePlan(F.Day,focus);  // ↳ Initialisiert plan mit ein neues Objekt vom Typ VillagePlan
        if(!plan.Valid(F.Day)||!Policy("dynamics").CanOrder)return Result.No("Tagesplan nicht freigegeben.");  // ↳ Liefert Result.No("Tagesplan nicht freigegeben."), falls !plan.Valid(F.Day)||!Policy("dynamics")…
        (S.Intelligence??=new()).Village=plan;  // ↳ Setzt (S.Intelligence??=new())… auf plan
        scenic.Clear();Revision++;  // ↳ Leert scenic
        return Result.Yes("Dorf heute · "+plan.Caption+". Laufende Wege bleiben bestehen.");  // ↳ Liefert Result.Yes("Dorf heute · "+plan.Caption+".…
    }  // ↳ Ende von PlanVillage
    readonly Dictionary<int,(WayMap roads,int cover,Stop stop)> scenic=[];  // ↳ Initialisiert scenic mit []
    Stop FlowerWalk(Agent a,Stop fallback){  // ↳ Definiert FlowerWalk mit Rückgabetyp Stop
        if(scenic.TryGetValue(a.Id,out var cache)&&cache.roads==Map&&cache.cover==CoverRevision)return cache.stop;  // ↳ Liefert cache.stop, falls scenic.TryGetValue(a.Id,out var cache…
        var home=Residence(a.Id).Door;  // ↳ Initialisiert home mit Residence(a.Id).Door
        int Score(Cell p){  // ↳ Definiert die lokale Funktion Score
            int flowers=0;  // ↳ Initialisiert flowers mit 0
            foreach(var next in new[]{p.Offset(0,1),p.Offset(0,-1),p.Offset(1,0),p.Offset(-1,0)})  // ↳ Verarbeitet jedes next aus new[]{p.Offset(0,1),p.Offset(0,-1),p…
                if(next.Inside&&At(next)==null)flowers+=FloraAt(next).Flowers;  // ↳ Ergänzt flowers um FloraAt(next).Flowers, falls next.Inside&&At(next)==null
            return 4*flowers+(int)(Mix(S.Seed,p.Index+a.Id*373+F.Day*59)%109);  // ↳ Liefert 4*flowers+(int)(Mix(S.Seed,p.Index+a…
        }  // ↳ Ende von Score
        Stop chosen=fallback;  // ↳ Initialisiert chosen mit fallback
        var sites=S.Sites.Where(s=>s.Owner==1&&s.Kind=="path"&&Map.Free(s.At)).OrderByDescending(s=>Score(s.At)).Take(8);  // ↳ Initialisiert sites mit S.Sites.Where(s=>s.Owner==1&&s.Kind=…
        foreach(var s in sites){  // ↳ Verarbeitet jedes s aus sites
            if(Map.Find(home,s.At) is not {Count:>0})continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Map.Find(home,s.At) is not {Count:>0}
            chosen=new(s.At,"Am blühenden Wegrand");break;  // ↳ Setzt chosen auf eine neue Instanz mit (s.At,"Am blühenden Wegrand")
        }  // ↳ Ende von Schleife über sites
        scenic[a.Id]=(Map,CoverRevision,chosen);  // ↳ Setzt scenic[a.Id] auf (Map,CoverRevision,chosen)
        return chosen;  // ↳ Liefert chosen
    }  // ↳ Ende von FlowerWalk
    Stop? DailyOuting(Agent a,int time,Stop home,Stop market,Stop inn){  // ↳ Definiert DailyOuting mit Rückgabetyp Stop?
        if(FestiveOuting(a,time,inn) is {} festive)return festive;  // ↳ Während eines Termins im Dorfkalender gehen die Haushalte zum Fest (BP-088).
        if(DayPlan is not {} plan)return null;  // ↳ Liefert null, falls DayPlan is not {} plan
        int i=a.Id-2;  // ↳ Initialisiert i mit a.Id-2
        int phase=(int)(Mix(S.Seed,F.Day*137+a.Id)%21);  // ↳ Initialisiert phase mit (int)(Mix(S.Seed,F.Day*137+a.Id)%21)
        if(time<480||time>=1170)return null;  // ↳ Liefert null, falls time<480||time>=1170
        if(time>=490+i*22&&time<544+i*22&&Pantry(a.Id)==0&&a.Wallet>0)return market;  // ↳ Liefert market, falls time>=490+i*22&&time<544+i*22&&Pantry(a…
        if(plan.Focus=="shelter"||F.Weather=="rain"){  // ↳ Führt den Zweig aus, wenn plan.Focus=="shelter"||F.Weather=="rain"
            if(time>=705+phase&&time<746+phase)return i==0?home:inn;  // ↳ Liefert je nach i==0 entweder home oder inn, falls time>=705+phase&&time<746+phase
            return home;  // ↳ Liefert home
        }  // ↳ Ende von Bedingung plan.Focus=="shelter"||F.Weather…
        if(plan.Focus=="fair"&&time>=535+i*16&&time<651+i*16)return market;  // ↳ Liefert market, falls plan.Focus=="fair"&&time>=535…
        if(plan.Focus=="social"&&time>=930+phase&&time<1020+phase)return inn;  // ↳ Liefert inn, falls plan.Focus=="social"&&time>=930…
        if(plan.Focus=="garden"&&time>=788+phase&&time<894+phase)return FlowerWalk(a,market);  // ↳ Liefert FlowerWalk(a,market), falls plan.Focus=="garden"&&time>=788…
        if(time>=820+i*22&&time<855+i*22&&Pantry(a.Id)>0)return inn;  // ↳ Liefert inn, falls time>=820+i*22&&time<855+i*22&&Pantry(a…
        return null;  // ↳ Liefert null
    }  // ↳ Ende von DailyOuting
}  // ↳ Ende von Valley
internal sealed class VillageDay:IBloomAdapter  // ↳ Definiert die Klasse VillageDay mit IBloomAdapter
{  // ↳ Beginn von VillageDay
    internal const string Key="dynamics.outing";  // ↳ Die Tagesrückfrage und die Vorschau verwenden dieselbe Kennung.
    public ActionSpec Spec {get;}=new(Key,"dynamics",Pulse.NewDay,Authority.Dispatch,  // ↳ Die Dorfplanung führt keine Hofbuchungen aus.
        "Freigabe der Dorfplanung","Keine Hofkosten","Ausflüge an Wetter und öffentliche Wege anpassen",  // ↳ Übergibt "Freigabe der Dorfplanung"
        "Treffpunkte ändern sich bis Mitternacht","Öffentlicher Weg, Tagesgrenze, keine Käufe",["climate","households","ecology","space"]){Daily=true};  // ↳ Übergibt "Treffpunkte ändern sich bis Mitternacht"
    public Snapshot Read(Valley v,Intention i){  // ↳ Definiert Read mit Rückgabetyp Snapshot
        if(i.Actor!=0)return Snapshot.Refuse("Kein Zugriff.","Hofleitung erforderlich.");  // ↳ Liefert Snapshot.Refuse("Kein Zugriff."…, falls i.Actor!=0
        string facts=v.PublicWeather+" · Tagesplan "+(v.DayPlan?.Caption??"ortsüblicher Ablauf");  // ↳ Initialisiert facts mit v.PublicWeather+" · Tagesplan "+(v…
        var choices=new List<OptionNote>{new("shelter","Kurze Wege bei Regen")};  // ↳ Initialisiert choices mit ein neues Objekt vom Typ List<OptionNote>
        if(v.F.Weather!="rain")choices.AddRange([new("garden","Blütenrunde am öffentlichen Wegrand"),  // ↳ Ruft choices.AddRange auf, falls v.F.Weather!="rain"
            new("social","Nachmittagstreffen am Gasthof"),new("fair","Längerer Marktbesuch")]);  // ↳ Ergänzt die Argumente von choices.AddRange
        return new(facts,"",facts,choices,v.LocalFocus,"Jeder Haushalt berücksichtigt seinen Vorrat und seine Termine.","Gilt bis Mitternacht."){Settled=v.DayPlan!=null};  // ↳ Liefert eine neue Instanz mit (facts,"",facts,choices,v.LocalFocus…
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote o)=>new VillagePlan(v.F.Day,o.Id).Valid(v.F.Day)&&i.Actor==0?  // ↳ Check liefert je nach new VillagePlan(v.F.Day,o… entweder Result.Yes… oder Result.No…
        Result.Yes("Tagesplan geprüft."):Result.No("Unbekannter Plan.");  // ↳ Meldet den Erfolg „Tagesplan geprüft.“
    public Result Execute(Valley v,Intention i,OptionNote o)=>v.PlanVillage(o.Id);  // ↳ Execute liefert v.PlanVillage(o.Id)
}  // ↳ Ende von VillageDay
