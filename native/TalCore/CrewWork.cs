using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// An open piece of farm work and who holds it. Holder is empty while it is free.
public sealed record DutyView(StaffTask? Next,int Rank,string Why,StaffTask? Skipped,string Block);  // ↳ Die persönliche Vorschau erklärt das nächste freie Ziel und die erste Sperre.
public sealed record StaffTask(string Tool,int Site,string Title,int Units,string Holder){  // ↳ Definiert den Datensatz StaffTask
    // Why employees leave this work to the player, in a few words for the task list. Empty while they take it on their own.
    public string Kept {get;init;}="";  // ↳ Definiert die Eigenschaft Kept vom Typ string
    public bool Wanted=>Kept=="";  // ↳ Wanted liefert Kept==""
    // Level 1 (Sofort) to 6 (Freie Kapazität) and why it differs from Normal: pinned, waiting or the level of its area.
    public int? Due {get;init;}  // ↳ Die Aufgabenansicht und die automatische Vergabe teilen sich dieselbe Uhrzeit.
    internal int ZoneLevel {get;init;}  // ↳ Auch eine bereits angehobene Zonenaufgabe behält ihre Ausgangsstufe für die Wartezeit.
    public int Rank {get;init;}=Valley.NormalRank;  // ↳ Definiert die Eigenschaft Rank vom Typ int
    public string Why {get;init;}="";  // ↳ Definiert die Eigenschaft Why vom Typ string
}  // ↳ Ende von StaffTask
// The answer to "who can do this, when, and at what cost". Minutes are minutes of the day.
public sealed record StaffQuote(string Who,bool Ok,string Reason,double Start,double End,decimal Cost,string Kit){  // ↳ Definiert den Datensatz StaffQuote
    // Why not, in one word for a table: task, skill, duty, taken, can, compost, load, store, path or time.
    public string Code {get;init;}="";  // ↳ Definiert die Eigenschaft Code vom Typ string
}  // ↳ Ende von StaffQuote

// Employees finish ordinary farm jobs through the same Complete as the player.
// Reservations are read from their job lists, so a stopped job can never keep a tool.
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Animals first: without water and feed the hens lay nothing tomorrow. The stable round is done in one visit.
    // Eggs come last of it, so that a harvest may fill the same crate before it goes home.
    static readonly string[] StaffOrder=["hen_water","hen_feed","hen_care","hen_collect","harvest","pick","water","roots","weed","feed"];  // ↳ Initialisiert StaffOrder mit ["hen_water","hen_feed","hen_care"…
    static bool CanJob(string tool)=>tool is "water" or "roots" or "fill" or "hen_water";  // ↳ CanJob liefert tool is "water" or "roots" or "fill" or…
    static bool CropJob(string tool)=>tool is "harvest" or "pick";  // ↳ CropJob liefert tool is "harvest" or "pick"
    // Work that fills the crate. Whatever is in it goes home before any other work.
    static bool LoadJob(string tool)=>CropJob(tool)||tool=="hen_collect";  // ↳ LoadJob liefert CropJob(tool)||tool=="hen_collect"
    Flock? Coop(int site)=>S.Flocks.Find(f=>f.Id==site);  // ↳ Coop liefert S.Flocks.Find(f=>f.Id==site)
    decimal StaffWater(TaskOrder j)=>j.Tool=="hen_water"?Coop(j.Id) is {} f?f.Need-f.Water:0:WaterRequired(j);  // ↳ StaffWater liefert je nach j.Tool=="hen_water" entweder Coop(j.Id) is {}… oder WaterRequired(j)
    // What this job adds to a crate that already holds some units. A bed or a tree is harvested whole, eggs as far as they fit.
    int StaffLoad(TaskOrder j,int carried,int limit)=>j.Tool=="hen_collect"?  // ↳ StaffLoad liefert je nach j.Tool=="hen_collect" entweder Coop(j.Id) is {}… oder ReadyLoad(j)…
        Coop(j.Id) is {} f?Math.Clamp(limit-carried,0,Math.Max(0,StaffEggs(f))):0:ReadyLoad(j).units;  // ↳ Ruft Coop mit j.Id auf
    // Portions of feed already promised to other stables, by the owner's own order or by an employee's.
    int FodderPromised(int site)=>Player.Jobs.Concat(S.Staff?.Crew.SelectMany(w=>w.Body.Jobs)??[])  // ↳ FodderPromised liefert die Summe für Player.Jobs.Concat(S.Staff?.Crew…
        .Where(j=>j.Tool=="hen_feed"&&j.Id!=site).Sum(j=>Coop(j.Id) is {} f?Math.Max(0,f.Need-f.Feed):0);  // ↳ Ergänzt die Argumente von Player.Jobs.Concat(S.Staff?…
    TaskOrder HomeRun()=>new("deliver",Home.Door,Home.Id);  // ↳ HomeRun liefert eine neue Instanz mit ("deliver",Home.Door,Home.Id)
    // Sowing follows the owner's plan: crop, spacing and seed lot are fixed when the order is placed.
    // Employees take it on only when the owner hands it over. Its seed stays reserved while they hold it.
    IEnumerable<TaskOrder> StaffSowing=>S.Staff?.Crew.SelectMany(w=>w.Body.Jobs).Where(j=>j.Tool=="sow")??[];  // ↳ StaffSowing liefert S.Staff?.Crew… oder ersatzweise []
    TaskOrder? PlannedSowing(int site)=>Player.Jobs.Find(j=>j.Tool=="sow"&&j.Id==site)??StaffSowing.FirstOrDefault(j=>j.Id==site);  // ↳ PlannedSowing liefert Player.Jobs.Find(j… oder ersatzweise StaffSowing…
    bool SowOpen(TaskOrder j)=>j.SeedPoints==null&&j.SpotCount==0&&By(j.Id) is {Owner:0,Grows:true} site&&  // ↳ Punktsaat bleibt ein persönlicher Auftrag.
        site.Door==j.Goal&&F.Find(j.Id) is {Crop:""}&&SeedAtHand(j);  // ↳ Für Reihen bleiben Ziel, Beet und Saatposten verbindlich.
    static string Beds(IReadOnlyList<int> ids)=>ids.Count==1?$"Beet {ids[0]}":$"den Beeten {string.Join(", ",ids)}";  // ↳ Beds liefert je nach ids.Count==1 entweder $"Beet {ids[0]}" oder $"den Beeten…
    public Worker? CanHolder=>S.Staff?.Crew.Find(w=>w.Body.Jobs.Any(j=>CanJob(j.Tool)));  // ↳ CanHolder liefert S.Staff?.Crew.Find(w=>w.Body.Jobs.Any(j…
    string? StaffCanBlock=>StaffClaim("fill",null,Player.Jobs);  // ↳ Bei eigenen Wasseraufträgen ohne Beet dieselbe Sperre und Rückmeldung wie am Brunnen verwenden.
    public Worker? WheelHolder=>S.Staff?.Crew.Find(w=>w.Wheel);  // ↳ WheelHolder liefert S.Staff?.Crew.Find(w=>w.Wheel)
    internal bool PlayerUsesCan=>Player.Jobs.Any(j=>CanJob(j.Tool)||j.Tool is "store" or "cook" or "blend" or "pas_water"||WaterWork(j.Tool));  // ↳ Kanne auch zwischen Füllen und Verbrauch am Herd, am Komposter und an der Weidetränke belegt halten.
    // Who has the one watering can and the one barrow right now, in words for the owner.
    public string CanUse=>CanHolder is {} w?"bei "+w.Name.Split(' ')[0]:PlayerUsesCan?"bei dir":"frei";  // ↳ CanUse liefert je nach CanHolder is {} w entweder "bei "+w.Name… oder PlayerUsesCan?"be…
    public string WheelUse=>!HasBarrow?"nicht vorhanden":WheelHolder is {} w?"bei "+w.Name.Split(' ')[0]:WheelFree?"frei":"bei dir";  // ↳ WheelUse liefert je nach !HasBarrow entweder "nicht vorhanden" oder WheelHolder is {}…
    public static int PracticeGoal(int level)=>level switch{1=>12,2=>30,_=>0};  // ↳ PracticeGoal liefert den passenden Fall für level
    // Erfahrung zählt auch über „erfahren“ hinaus mit, bleibt aber an der Grenze der Ladeprüfung stehen (BP-025.03).
    public const int PracticeCeiling=1000;  // ↳ Höchste Erfahrung je Fach, die Arbeit und Speicherprüfung gemeinsam verwenden.
    // Every limit the player's own loads were planned with still holds while the barrow is away.
    bool WheelFree=>HasBarrow&&WheelHolder==null&&Player.Jobs.Count==0&&Player.Next==null&&S.Payload==null&&  // ↳ WheelFree liefert HasBarrow&&WheelHolder==null&&Player.Jobs…
        Player.Dispatch==null&&Trip?.Actor!=0;  // ↳ Verknüpft die Teilausdrücke mit ==
    internal bool CrewCarries(int lot)=>S.Staff?.Crew.Any(w=>w.Load?.Contains(lot)==true)==true;  // ↳ CrewCarries liefert S.Staff?.Crew.Any(w=>w.Load?.Contains(lot)…
    public static int StaffHand(Worker w)=>w.Card.Trait=="kraeftig"?8:HandLimit;  // ↳ StaffHand liefert je nach w.Card.Trait=="kraeftig" entweder 8 oder HandLimit
    // The barrow is the farm's vehicle. It takes a first level in trade and transport.
    public static bool MayWheel(Worker w)=>Level(w,"trade")>=1;  // ↳ MayWheel liefert Level(w,"trade")>=1
    public int StaffLimit(Worker w)=>w.Wheel?BarrowLimit:StaffHand(w);  // ↳ StaffLimit liefert je nach w.Wheel entweder BarrowLimit oder StaffHand(w)
    public int LoadUnits(Worker w)=>w.Load==null?0:S.Lots.Where(l=>w.Load.Contains(l.Id)).Sum(l=>l.N);  // ↳ LoadUnits liefert je nach w.Load==null entweder 0 oder S.Lots.Where(l=>w…
    IEnumerable<Cell> CrewCells()=>S.Staff==null?[]:S.Staff.Crew.Where(w=>w.OnDuty)  // ↳ CrewCells liefert je nach S.Staff==null entweder [] oder S.Staff.Crew…
        .SelectMany(w=>w.Body.Jobs.Select(j=>j.Goal).Append(w.Body.At));  // ↳ Ergänzt die Argumente von S.Staff.Crew.Where(w=>w…
    bool CrewStands(Site proposed)=>S.Staff?.Crew.Any(w=>w.OnDuty&&(proposed.Closes(w.Body.At)||  // ↳ Prüft die Position der Beschäftigten mit derselben Breite wie die des Spielers.
        w.Body.Next is Cell next&&proposed.Closes(next)))==true;  // ↳ Der schon begonnene Schritt muss frei bleiben.

    public string StaffJobTitle(TaskOrder j)=>j.Tool switch{  // ↳ StaffJobTitle liefert den passenden Fall für j.Tool
        "deliver"=>"Ernte einlagern","fill"=>"Wasser holen",  // ↳ Für "deliver" gilt "Ernte einlagern"
        "pick" or "roots"=>$"{Label(j.Tool)} · {FruitName(By(j.Id)?.Cultivar)}",  // ↳ Für "pick" or "roots" gilt $"{Label(j.Tool)} · {FruitName(By(j.Id)?…
        "sow"=>$"{Label(j.Tool)} · {(Content.Goods.TryGetValue(j.K,out var seed)?seed.Name:j.K)} · Beet {j.Id}",  // ↳ Für "sow" gilt $"{Label(j.Tool)} · {(Content.Goods…
        _ when CoopJob(j.Tool)=>$"{Label(j.Tool)} · Hühnerstall{(S.Flocks.Count>1?" "+j.Id:"")}",  // ↳ Für _ gilt $"{Label(j.Tool)} · Hühnerstall{(S.Flocks…
        _=>$"{Label(j.Tool)} · {(F.Find(j.Id) is {Crop.Length:>0} bed?Content.Goods[bed.Crop].Name+" · ":"")}Beet {j.Id}"};  // ↳ Für _ gilt $"{Label(j.Tool)} · {(F.Find(j.Id) is…
    public IEnumerable<string> StaffKit(Worker w){  // ↳ Definiert StaffKit mit Rückgabetyp IEnumerable<string>
        if(w.Body.Jobs.Any(j=>CanJob(j.Tool)))yield return "Gießkanne";  // ↳ Gibt "Gießkanne" als nächsten Wert aus, falls w.Body.Jobs.Any(j=>CanJob(j.Tool))
        if(w.Wheel)yield return "Schubkarre";  // ↳ Gibt "Schubkarre" als nächsten Wert aus, falls w.Wheel
        if(w.Body.Jobs.FirstOrDefault() is {} head&&StaffImplement(w,head) is {} card)yield return card.Name;  // ↳ Gibt card.Name als nächsten Wert aus, falls w.Body.Jobs.FirstOrDefault() is {}…
    }  // ↳ Ende von StaffKit

    // The player always keeps an owned implement. The first employee who needs a free one uses it.
    ContentCard? StaffImplement(Worker w,TaskOrder job,int prior=0){  // ↳ Definiert StaffImplement mit Rückgabetyp ContentCard?
        if(!StaffTools.Contains(job.Tool)||WorkTool(job,prior) is not {} card||Player.Jobs.Any(j=>j.Tool==job.Tool&&j!=job))return null;  // ↳ Liefert null, falls !StaffTools.Contains(job.Tool)||WorkTool…
        foreach(var other in S.Staff!.Crew){  // ↳ Verarbeitet jedes other aus S.Staff!.Crew
            if(other==w)return card;  // ↳ Liefert card, falls other==w
            if(other.OnDuty&&other.Body.Jobs.FirstOrDefault()?.Tool==job.Tool)return null;  // ↳ Liefert null, falls other.OnDuty&&other.Body.Jobs…
        }  // ↳ Ende von Schleife über S.Staff!.Crew
        return card;  // ↳ Liefert card
    }  // ↳ Ende von StaffImplement
    internal double StaffRate(Worker w,TaskOrder j,int prior=0){  // ↳ Definiert StaffRate mit Rückgabetyp double
        if(j.Tool=="deliver")return 1+.1*Level(w,"trade")+(w.Focus=="trade"?.2:0);  // ↳ Liefert 1+.1*Level(w,"trade")+(w.Focus=="trade"?…, falls j.Tool=="deliver"
        if(!StaffTools.Contains(j.Tool))return 1;  // ↳ Liefert 1, falls !StaffTools.Contains(j.Tool)
        string field=Demand(j.Tool).Field;  // ↳ Initialisiert field mit Demand(j.Tool).Field
        double skill=Level(w,field) switch{<=1=>.8,2=>.95,3=>1.1,4=>1.25,_=>1.4};  // ↳ Initialisiert skill mit den passenden Fall für Level(w,field)
        return (skill+(w.Focus==field?.2:0))*(.9+.002*w.Mood)*(1+(StaffImplement(w,j,prior)?.Implement?.Percent??0)*.01);  // ↳ Liefert (skill+(w.Focus==field?.2:0))*(.9+.002*w…
    }  // ↳ Ende von StaffRate

    bool InTrial(int bed)=>Diary.Trials?.Runs.Any(t=>t.Running&&(t.A.Id==bed&&t.A.Harvest==null||t.B.Id==bed&&t.B.Harvest==null))==true;  // ↳ InTrial liefert Diary.Trials?.Runs.Any(t=>t.Running&&(t.A…
    // The same conditions the player's own orders are held to. A running bed comparison stays with the player.
    bool TaskOpen(string tool,Site site){  // ↳ Definiert TaskOpen mit Rückgabetyp bool
        if(site.Owner!=0)return false;  // ↳ Liefert false, falls site.Owner!=0
        if(site.Kind=="coop"||CoopJob(tool))return site.Kind=="coop"&&CoopJob(tool)&&Coop(site.Id) is {} flock&&CoopOpen(tool,site,flock);  // ↳ Liefert site.Kind=="coop"&&CoopJob(tool)&&Coop…, falls site.Kind=="coop"||CoopJob(tool)
        if(site.Kind=="apple"&&Fruit(site.Id) is {} tree)  // ↳ Liefert je nach tool=="pick" entweder tree.Fruit>0 oder tool=="roots"&&tr…, falls site.Kind=="apple"&&Fruit(site.Id) is {}…
            return tool=="pick"?tree.Fruit>0:tool=="roots"&&tree.Moisture<4&&F.Weather!="rain"&&S.Water.Can+S.Water.Well>=1;  // ↳ GiveWater verbraucht ganze Liter. Kleinere Reste dürfen die Kanne nicht im Dauereinsatz halten.
        if(!site.Grows||F.Find(site.Id) is not {Crop.Length:>0} bed||InTrial(bed.Id))return false;  // ↳ Liefert false, falls !site.Grows||F.Find(site.Id) is not…
        return tool switch{  // ↳ Liefert den passenden Fall für tool
            "harvest"=>bed.Ready,  // ↳ Für "harvest" gilt bed.Ready
            "water"=>!bed.Ready&&!Game.Wet(bed)&&S.Water.Need(bed)>0&&S.Water.Can+S.Water.Well>0,  // ↳ Für "water" gilt !bed.Ready&&!Game.Wet(bed)&&S.Water.Need…
            "weed"=>bed.Weed&&!bed.Ready,  // ↳ Für "weed" gilt bed.Weed&&!bed.Ready
            "feed"=>!bed.Feed&&!bed.Ready&&F.Items["compost"]>0,  // ↳ Für "feed" gilt !bed.Feed&&!bed.Ready&&F.Items["compost"…
            _=>false};  // ↳ Für _ gilt false
    }  // ↳ Ende von TaskOpen
    // Trough, feed and grooming follow the owner's own rules. Eggs are open while one may be taken.
    // A full store is no reason to hide them: the task list names it.
    bool CoopOpen(string tool,Site site,Flock f)=>tool=="hen_collect"?StaffEggs(f)>0:  // ↳ CoopOpen liefert je nach tool=="hen_collect" entweder StaffEggs(f)>0 oder CheckPoultry(new…
        CheckPoultry(new(tool,site.Door,site.Id),f,true,false).Ok;  // ↳ Ruft CheckPoultry auf
    // What employees leave alone until the player assigns it. Watering, compost and seed pods follow the care
    // settings of the morning round. A pollinated bed keeps its pods, because a fresh harvest discards the cross.
    public const string CrossKept="Kreuzung reift";  // ↳ Initialisiert CrossKept mit "Kreuzung reift"
    string Kept(string tool,Site site){  // ↳ Definiert Kept mit Rückgabetyp string
        var care=MorningSettings;  // ↳ Initialisiert care mit MorningSettings
        if(site.Kind=="coop")return "";  // ↳ Liefert "", falls site.Kind=="coop"
        if(site.Kind=="apple")return tool=="pick"||Fruit(site.Id)!.Moisture<=1?"":"Baum feucht genug";  // ↳ Liefert je nach tool=="pick"||Fruit(site… entweder "" oder "Baum feucht…, falls site.Kind=="apple"
        var bed=F.Find(site.Id)!;  // ↳ Initialisiert bed mit F.Find(site.Id)!
        return tool switch{  // ↳ Liefert den passenden Fall für tool
            "harvest"=>CrossProtected(bed)?CrossKept:care.Harvest==CareHarvest.HülsenSchonen&&SeedCrop(bed.Crop)?"Saat reift":"",  // ↳ Nur eine ausdrückliche Zuteilung darf die Kreuzung aufgeben.
            "water"=>care.Water==CareWater.Aus?"Pflegeplan ohne Gießen":  // ↳ Ohne Gießen im Pflegeplan bleibt das Beet liegen, sonst entscheidet das verbleibende Wasser.
                WaterHeld(S.Water.Required(bed,null,care.Water==CareWater.Bedarf?0:null),care.Keep,"Wasserrücklage")??"",  // ↳ Nach der Gabe bleiben Rücklage und das Wasser für besetzte Tränken (BP-052.02).
            "feed"=>care.Compost==CareCompost.Alle||care.Compost==CareCompost.Mangel&&ShortOfNutrients(bed)?"":  // ↳ Für "feed" gilt je nach care.Compost==CareCompost… entweder "" oder care.Compost=…
                care.Compost==CareCompost.Aus?"Pflegeplan ohne Kompost":"kein Nährstoffmangel",  // ↳ Verknüpft die Teilausdrücke mit ==
            _=>""};  // ↳ Für _ gilt ""
    }  // ↳ Ende von Kept
    bool Wanted(string tool,Site site)=>Kept(tool,site)=="";  // ↳ Wanted liefert Kept(tool,site)==""

    // Six levels decide which open work the staff take first. A work area carries a level, a single task may be taken
    // first. Normal everywhere keeps the order of before: animals, crops, water, care, each time the nearest place first.
    public const int NormalRank=4,RankRise=180,PinLimit=24;  // ↳ Legt NormalRank, RankRise, PinLimit vom Typ int an
    public static readonly string[] RankNames=["","Sofort","Sehr hoch","Hoch","Normal","Niedrig","Freie Kapazität"];  // ↳ Initialisiert RankNames mit ["","Sofort","Sehr hoch","Hoch","Normal"…
    public static readonly string[] WorkAreas=["animals","harvest","water","care"];  // ↳ Initialisiert WorkAreas mit ["animals","harvest","water","care"]
    public static string AreaOf(string tool)=>CoopJob(tool)?"animals":tool switch{"harvest" or "pick"=>"harvest","water" or "roots"=>"water",_=>"care"};  // ↳ AreaOf liefert je nach CoopJob(tool) entweder "animals" oder tool switch{"harv…
    public static string AreaName(string area)=>area switch{"animals"=>"Tiere","harvest"=>"Ernte","water"=>"Gießen","care"=>"Jäten und Kompost",_=>area};  // ↳ AreaName liefert den passenden Fall für area
    static string TaskKey(string tool,int site)=>tool+" "+site;  // ↳ TaskKey liefert tool+" "+site
    const int MaxWaitMinutes=100_000;  // ↳ Die bisherige Speichergrenze genügt auch für die höchste erreichbare Vorrangstufe.
    bool ValidWait(string key,int minutes)=>minutes is >0 and <=MaxWaitMinutes&&key.Split(' ') is [var tool,var number]&&  // ↳ Nur tatsächlich vergebene Kennungen und Wartezeiten zulassen.
        StaffOrder.Contains(tool)&&int.TryParse(number,out int id)&&id>0&&id<F.Next&&key==TaskKey(tool,id);  // ↳ Ein abgebautes Ziel kann bis zum nächsten Fünfminutenschritt noch eingetragen sein.
    static bool ValidTaskKey(string key)=>key.Split(' ') is [var tool,var id]&&StaffTools.Contains(tool)&&int.TryParse(id,out _);  // ↳ ValidTaskKey liefert key.Split(' ') is [var tool,var id…
    public int AreaRank(string area)=>S.Staff?.Ranks is {} ranks&&ranks.TryGetValue(area,out int rank)?rank:NormalRank;  // ↳ AreaRank liefert je nach S.Staff?.Ranks is {}… entweder rank oder NormalRank
    public int PinOf(string tool,int site)=>S.Staff?.Pins is {} pins&&pins.TryGetValue(TaskKey(tool,site),out int pin)?pin:0;  // ↳ PinOf liefert je nach S.Staff?.Pins is {}… entweder pin oder 0
    // A person's own level of an area, else the level of the farm.
    public static int OwnRank(Worker w,string area)=>w.Ranks is {} own&&own.TryGetValue(area,out int rank)?rank:0;  // ↳ OwnRank liefert je nach w.Ranks is {} own&&own… entweder rank oder 0
    public int AreaRank(Worker w,string area)=>OwnRank(w,area) is >0 and var own?own:AreaRank(area);  // ↳ AreaRank liefert je nach OwnRank(w,area) is >0 and… entweder own oder AreaRank(area)
    int Waited(string tool,int site)=>S.Staff?.Waits is {} waits&&waits.TryGetValue(TaskKey(tool,site),out int w)?w:0;  // ↳ Waited liefert je nach S.Staff?.Waits is {}… entweder w oder 0
    // Work below Normal rises one level for every three hours it waits while staff are on duty, never above Normal,
    // so that nothing is left lying for good.
    static int Lifted(int rank,int waited)=>rank>NormalRank&&waited>=RankRise?Math.Max(NormalRank,rank-waited/RankRise):rank;  // ↳ Lifted liefert je nach rank>NormalRank&&waited>… entweder Math.Max… oder rank
    // The level of a task now and why.
    int? TaskDue(string tool,int site)=>S.Staff?.Deadlines?.TryGetValue(TaskKey(tool,site),out int due)==true?due:null;  // ↳ Ohne persönliche Tagesfrist entfällt der Vergleich.
    int DueRank(int? due)=>due switch{int d when d<=F.Minutes+15=>1,int d when d<=F.Minutes+60=>2,_=>6};  // ↳ In der letzten Stunde steigt die Aufgabe mindestens auf Sehr hoch, zuletzt auf Sofort.
    public Result SetTaskDeadline(string tool,int site,int after){  // ↳ Für eine freie Teamarbeit eine Wunschzeit ab jetzt setzen oder entfernen.
        if(S.Staff is not {} book||!Crew.Any())return No("Stelle zuerst eine Person ein.");  // ↳ Für die eigene Arbeit bleibt der Arbeitsplan zuständig.
        var task=OpenStaffTasks().FirstOrDefault(t=>t.Tool==tool&&t.Site==site);  // ↳ Bei der Wahl den tatsächlichen Stand des Hofs prüfen.
        if(task==null||!StaffOrder.Contains(tool))return No("Diese Aufgabe ist nicht mehr offen.");  // ↳ Keine Frist für manuell reserviertes Saatgut anlegen.
        string key=TaskKey(tool,site);  // ↳ An die Tätigkeit und das konkrete Ziel binden.
        if(after==0){  // ↳ Auch bei inzwischen begonnener Arbeit darf der Wunsch entfallen.
            if(book.Deadlines?.Remove(key)!=true)return No("Für diese Arbeit gilt keine Frist.");  // ↳ Einen zweiten Klick abfangen.
            if(book.Deadlines.Count==0)book.Deadlines=null;Revision++;  // ↳ Ohne Wunschzeit bleibt das frühere Speicherformat erhalten.
            return Yes("Frist entfernt. Bereits vergebene Arbeit bleibt erhalten.");  // ↳ Keine fremden Aufträge abbrechen.
        }  // ↳ Ende der Rücknahme.
        if(task.Holder!=""||!task.Wanted)return No("Nur freie Aufgaben für die automatische Vergabe erhalten eine Frist.");  // ↳ Die Wahl darf keine geschützte Ernte oder laufende Arbeit übernehmen.
        if(after is not (30 or 60 or 120 or 240))return No("Wähle 30 Minuten oder eine, zwei oder vier Stunden.");  // ↳ Nur die angebotenen Fristen übernehmen.
        int due=(int)F.Minutes+after;if(due>=1440)return No("Diese Frist reicht über den heutigen Tag hinaus.");  // ↳ Keinen Übertrag über Mitternacht versprechen.
        if(task.Due==due)return No("Diese Frist ist schon gesetzt.");  // ↳ Eine erneute Bestätigung bewirkt keine Änderung.
        if(task.Due==null&&book.Deadlines?.Count>=PinLimit)return No($"Bis zu {PinLimit} Arbeiten können eine Frist haben.");  // ↳ Die Zahl der offenen Wünsche begrenzen.
        (book.Deadlines??=[])[key]=due;Revision++;  // ↳ Die Vergabe wertet den Wunsch beim nächsten freien Platz aus.
        return Yes($"{task.Title} · möglichst bis {Clock(due)} Uhr. Begonnene Arbeit läuft weiter.");  // ↳ Eine Wunschzeit ist keine garantierte Fertigstellung.
    }  // ↳ Ende der Fristwahl.
    void TaskFinished(TaskOrder job){  // ↳ Sobald eine Tätigkeit gelungen ist, gilt eine spätere Wiederholung als neue Arbeit.
        if(S.Staff?.Deadlines is {} dates&&dates.Remove(TaskKey(job.Tool,job.Id))&&dates.Count==0)S.Staff.Deadlines=null;  // ↳ Erledigte Arbeit darf keine zweite Frist hinterlassen.
    }  // ↳ Ende der Fristfreigabe.
    public bool EveningPriority=>S.Staff?.EveningPriority==true;  // ↳ Für bestehende Höfe bleibt die normale Reihenfolge erhalten.
    public Result SetEveningPriority(bool active){  // ↳ Die Vergabe ändert sich erst für den nächsten freien Auftrag.
        if(active==EveningPriority)return No("Diese Einstellung gilt bereits.");  // ↳ Wiederholtes Auslösen hat keine Nebenwirkung.
        var book=S.Staff??=new(){Rules=StaffRules};book.EveningPriority=active;Revision++;  // ↳ Eine Vorgabe darf wie die Hofstufe vor der ersten Anstellung erfolgen.
        return Yes(active?"Abendvorrang aktiv. Vergebene Arbeiten laufen weiter.":"Wieder nach den gewählten Stufen und Fristen.");  // ↳ Keine Aufgabe unterbrechen oder kostenpflichtig anstoßen.
    }  // ↳ Ende der Wahl des Abendvorrangs.
    public sealed record PickupWork(int Stock,int Carried,int Ordered,int Open,int Minimum,int Expected){  // ↳ Lager, Heimweg, vergebene und freie Ernte getrennt ausweisen.
        public bool Benefits=>Open>0&&Expected>Stock+Carried+Ordered;  // ↳ Nur zusätzlich abholbare Stücke begründen einen Vorrang.
    }  // ↳ Die unverbindliche Planung hat keinen eigenen Speicherzustand.
    public PickupWork? TodayPickupWork()=>PickupWorkFor(null);  // ↳ Arbeitsplan und Personal zeigen dieselben Mengen wie die automatische Vergabe.
    PickupWork? PickupWorkFor(HashSet<int>? harvest){  // ↳ Die optionale Liste sammelt geeignete Ziele nur bei der Vergabe.
        if(Deal is not {} d||d.Next!=F.Day||!DealIntact)return null;  // ↳ Je Abend ist genau ein Abnehmer vereinbart.
        int stock=DealStock(d.K,d.Grade),ordered=0,open=0;  // ↳ Nur bereits verfügbare Hausware ist sicher.
        int carried=S.Lots.Where(l=>l.K==d.K&&l.Q>=d.Grade&&(Carried(l.Id)||CrewCarries(l.Id))).Sum(l=>l.N);  // ↳ Die Rückwege beider Seiten sind noch keine Einlagerung.
        if(stock+carried<d.Units)foreach(var t in DealBeds(d.K).Where(t=>t.Ready&&Game.Grade(t)>=d.Grade)){  // ↳ Bei vollständiger Deckung sind keine zusätzlichen Ernteaufträge nötig.
            int units=Game.HarvestUnits(t);  // ↳ Dieselbe Stückzahl wie bei der wirklichen Ernte ansetzen.
            if(Planned(t,"harvest")||AssignedWorker(t.Id)?.Body.Jobs.Any(j=>j.Tool=="harvest"&&j.Id==t.Id)==true)ordered+=units;  // ↳ Angefangene Aufträge nicht nochmals für freie Kräfte einplanen.
            else if(By(t.Id) is {} site&&TaskOpen("harvest",site)&&Wanted("harvest",site)&&Claimant("harvest",t.Id)==""){harvest?.Add(t.Id);open+=units;}  // ↳ Freie Ernten erst gemeinsam gegen die Schwelle prüfen.
        }  // ↳ Das zweite Beet kann die kleine erste Partie ergänzen.
        var evening=new DealEvening(stock,carried+ordered+open,d.Units,d.AllowPartial){PartialFrom=d.Schedule.PartialFrom};  // ↳ Den Voll- und Teilabholungsregeln des Vertragsplans folgen.
        return new(stock,carried,ordered,open,d.Schedule.Threshold(d.Units,d.AllowPartial),evening.ExpectedPickup);  // ↳ Keine Zusage, dass Zeit, Transport und Lager für alle Wege reichen.
    }  // ↳ Ende der gemeinsamen Ernteprüfung.
    (HashSet<int> Served,HashSet<int> Harvest)? EveningWork(){  // ↳ Nur die freiwillig aktivierte Regel beeinflusst die Reihenfolge.
        if(!EveningPriority)return null;  // ↳ Ohne Abendvorrang gelten die normalen Prioritäten.
        HashSet<int> harvest=[];  // ↳ Auch bei fehlender Abholung bleibt der Gießvorrang unabhängig.
        if(PickupWorkFor(harvest) is not {Benefits:true})harvest.Clear();  // ↳ Eine unerreichbare Teilschwelle rechtfertigt keinen Erntevorrang.
        return (Sprinkled(),harvest);  // ↳ Die Stationsgaben bleiben unverändert.
    }  // ↳ Ende der Abendregel.
    public (int Rank,string Why) TaskRank(string tool,int site)=>TaskRank(tool,site,ZoneRanks()?.GetValueOrDefault(site)??default,EveningWork());  // ↳ Die Einzelvorschau verwendet dieselben Abendaussichten wie die Liste.
    (int Rank,string Why) TaskRank(string tool,int site,(int Rank,int Index) zone,(HashSet<int> Served,HashSet<int> Harvest)? evening){  // ↳ Vorgezogene Aufträge und feste Fristen behalten Vorrang.
        if(PinOf(tool,site) is >0 and var pin)return (pin,"vorgezogen");  // ↳ Liefert (pin,"vorgezogen"), falls PinOf(tool,site) is >0 and var pin
        string area=AreaOf(tool);  // ↳ Initialisiert area mit AreaOf(tool)
        int rank=zone.Rank>0?zone.Rank:AreaRank(area),waited=Waited(tool,site),lifted=Lifted(rank,waited);  // ↳ Die Wartezeit hebt auch eine niedrige Zonenstufe an.
        if(TaskDue(tool,site) is int due&&DueRank(due)<=lifted&&DueRank(due)<=2)return (DueRank(due),$"bis {Clock(due)}");  // ↳ Eine Frist kann die bestehende Stufe nur erhöhen.
        if(lifted<rank)return (lifted,$"wartet seit {waited/60} h");  // ↳ Liefert (lifted,$"wartet seit {waited/60} h"), falls lifted<rank
        if(zone.Rank>0)return (rank,$"Zone {zone.Index}");  // ↳ Den ausschlaggebenden Bereich in der Aufgabenliste benennen.
        if(rank==NormalRank&&evening is {} risk){  // ↳ Nur die unveränderte Hofstufe automatisch anheben.
            if(tool=="harvest"&&risk.Harvest.Contains(site))return (2,"Abholung");  // ↳ Passende Ernte für die offene Zusage heute Abend.
            if(tool=="water"&&!risk.Served.Contains(site)&&By(site) is {} plot&&TaskOpen(tool,plot)&&Wanted(tool,plot)&&Claimant(tool,site)==""&&F.Find(site) is {} bed)  // ↳ Keine Rücklage, laufende Pflege oder erwartete Stationsgabe übergehen.
                return DryStress(bed)?(2,"Trockenzeit"):(3,"zu trocken");  // ↳ Das zusätzliche Trockenrisiko folgt derselben Regel wie die Nachtbilanz.
        }  // ↳ Eigene persönliche Vorgaben greifen danach in RankFor.
        return (rank,rank==NormalRank?"":AreaName(area));  // ↳ Liefert (rank,rank==NormalRank?"":AreaName(area))
    }  // ↳ Ende von TaskRank
    // The level of a task for one person: pinned work first for everyone, else the person's own level, lifted by waiting too.
    public int RankFor(Worker w,StaffTask t)=>t.Why!="vorgezogen"&&OwnRank(w,AreaOf(t.Tool)) is >0 and var own?  // ↳ Nur eine ausdrückliche persönliche Wahl überstimmt die Zone.
        Math.Min(DueRank(t.Due),Lifted(own,Waited(t.Tool,t.Site))):t.Rank;  // ↳ Eine dringende Frist gilt auch bei einer abweichenden persönlichen Wahl.
    // Low work waits and rises when the farm or anyone of the staff keeps its area below Normal.
    bool LowArea(StaffTask task){  // ↳ Warten nur bei einer tatsächlich hinteren Stufe aufbauen.
        string area=AreaOf(task.Tool);  // ↳ Eine andere persönliche Wahl darf die Wartezeit nicht abschalten.
        return (task.ZoneLevel>0?task.ZoneLevel:AreaRank(area))>NormalRank||Crew.Any(w=>OwnRank(w,area)>NormalRank);  // ↳ Die ursprüngliche Zonenstufe zählt auch nach dem ersten Aufstieg.
    }  // ↳ Ende der Warteprüfung.
    public Result SetAreaRank(string area,int rank){  // ↳ Definiert SetAreaRank mit Rückgabetyp Result
        if(!WorkAreas.Contains(area)||rank is <1 or >6)return No("Bitte einen Arbeitsbereich und eine Stufe von 1 bis 6 wählen.");  // ↳ Ruft No auf, falls !WorkAreas.Contains(area)||rank is <1 or…
        if(AreaRank(area)==rank)return No($"Der Bereich {AreaName(area)} hat bereits die Stufe {RankNames[rank]}.");  // ↳ Lehnt die gleiche Stufe ab. „Der Bereich“ trägt das Verb, so passt der Satz auch zu „Tiere“ und „Jäten und Kompost“.
        var book=S.Staff??=new(){Rules=StaffRules};  // ↳ Initialisiert book mit S.Staff??=new(){Rules=StaffRules}
        var ranks=book.Ranks??=[];  // ↳ Initialisiert ranks mit book.Ranks??=[]
        if(rank==NormalRank)ranks.Remove(area);else ranks[area]=rank;  // ↳ Entfernt area aus ranks, falls rank==NormalRank
        if(ranks.Count==0)book.Ranks=null;  // ↳ Setzt book.Ranks auf null, falls ranks.Count==0
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"{AreaName(area)}   ·   Stufe {RankNames[rank]}. Das Personal nimmt die Arbeit mit der höchsten Stufe zuerst, begonnene Arbeit läuft zu Ende.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von SetAreaRank
    // A person's own level of an area. Level 0 follows the farm again.
    public Result SetPersonRank(string key,string area,int rank){  // ↳ Definiert SetPersonRank mit Rückgabetyp Result
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf dem Hof.");  // ↳ Meldet die Ablehnung „Diese Person arbeitet nicht auf dem Hof.“, falls Employee(key) is not {} w
        if(!WorkAreas.Contains(area)||rank is <0 or >6)return No("Bitte einen Arbeitsbereich und eine Stufe von 1 bis 6 wählen.");  // ↳ Ruft No auf, falls !WorkAreas.Contains(area)||rank is <0 or…
        if(OwnRank(w,area)==rank)return No(rank==0?$"{w.Name} folgt im Bereich {AreaName(area)} bereits dem Hof.":$"{w.Name} hat im Bereich {AreaName(area)} bereits die Stufe {RankNames[rank]}.");  // ↳ Ruft No auf, falls OwnRank(w,area)==rank
        if(rank==0){  // ↳ Führt den Zweig aus, wenn rank==0
            w.Ranks!.Remove(area);  // ↳ Entfernt area aus w.Ranks!
            if(w.Ranks.Count==0)w.Ranks=null;  // ↳ Setzt w.Ranks auf null, falls w.Ranks.Count==0
        }else (w.Ranks??=[])[area]=rank;  // ↳ Ende von Bedingung rank==0
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes(rank==0?$"{w.Name}   ·   {AreaName(area)} wieder nach Zone und Hof.":  // ↳ Ruft Yes auf
            $"{w.Name}   ·   {AreaName(area)} auf Stufe {RankNames[rank]}. Alle anderen behalten ihre Stufen.");  // ↳ Ergänzt die Argumente von Yes
    }  // ↳ Ende von SetPersonRank
    // One open task taken first, or back to the level of its area.
    public Result PinTask(string tool,int site,bool on){  // ↳ Definiert PinTask mit Rückgabetyp Result
        var task=OpenStaffTasks().FirstOrDefault(t=>t.Tool==tool&&t.Site==site);  // ↳ Initialisiert task mit den ersten Treffer oder den Standardwert aus OpenStaffTasks()
        if(task==null||tool=="sow")return No("Diese Aufgabe ist erledigt oder nicht mehr offen.");  // ↳ Meldet die Ablehnung „Diese Aufgabe ist erledigt oder nicht mehr offen.“, falls task==null||tool=="sow"
        var book=S.Staff;  // ↳ Initialisiert book mit S.Staff
        if(on){  // ↳ Führt den Zweig aus, wenn on
            if(book==null||!Crew.Any())return No("Ohne Personal gibt es nichts vorzuziehen.");  // ↳ Meldet die Ablehnung „Ohne Personal gibt es nichts vorzuziehen.“, falls book==null||!Crew.Any()
            if(PinOf(tool,site)==1)return No("Diese Aufgabe ist bereits vorgezogen.");  // ↳ Meldet die Ablehnung „Diese Aufgabe ist bereits vorgezogen.“, falls PinOf(tool,site)==1
            if(task.Holder!="")return No(task.Holder=="Du"?"Diese Aufgabe hast du selbst eingeplant.":$"{task.Holder} hat diese Aufgabe bereits übernommen.");  // ↳ Ruft No auf, falls task.Holder!=""
            if(!task.Wanted)return No($"{task.Kept}. Teile die Aufgabe direkt zu, wenn sie trotzdem erledigt werden soll.");  // ↳ Ruft No auf, falls !task.Wanted
            if((book.Pins?.Count??0)>=PinLimit)return No($"Höchstens {PinLimit} Aufgaben lassen sich vorziehen.");  // ↳ Ruft No auf, falls (book.Pins?.Count??0)>=PinLimit
            (book.Pins??=[])[TaskKey(tool,site)]=1;  // ↳ Setzt (book.Pins??=[])[TaskKey(tool… auf 1
        }else{  // ↳ Ende von Bedingung on
            if(book?.Pins is not {} pins||!pins.Remove(TaskKey(tool,site)))return No("Diese Aufgabe ist nicht vorgezogen.");  // ↳ Meldet die Ablehnung „Diese Aufgabe ist nicht vorgezogen.“, falls book?.Pins is not {} pins||!pins.Remove…
            if(pins.Count==0)book.Pins=null;  // ↳ Setzt book.Pins auf null, falls pins.Count==0
        }  // ↳ Ende von Alternativzweig
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes(on?$"{task.Title}   ·   Sofort. Wer im Dienst ist und die Arbeit kann, nimmt sie als Nächstes.":  // ↳ Ruft Yes auf
            $"{task.Title}   ·   wieder Stufe {RankNames[TaskRank(tool,site).Rank]} für das Team.");  // ↳ Beim Zurücknehmen kann wieder eine eigene Zonenstufe gelten.
    }  // ↳ Ende von PinTask
    // Every five minutes: waiting work below Normal ages while staff are on duty. A pin ends when its task is no longer open.
    void AgeTasks(){  // ↳ Definiert die Aktion AgeTasks
        if(S.Staff is not {} book||book.Ranks==null&&book.Pins==null&&book.Deadlines==null&&book.Waits==null&&!book.Crew.Any(w=>w.Ranks!=null)&&!S.Zones.Any(z=>z.Rank>NormalRank))return;  // ↳ Auch eine allein niedrige Zonenstufe kann aufsteigen.
        bool duty=Crew.Any(w=>w.OnDuty&&F.Minutes<w.Until);  // ↳ Initialisiert duty mit ob es einen Treffer in Crew gibt
        var open=OpenStaffTasks();  // ↳ Initialisiert open mit OpenStaffTasks()
        if(book.Deadlines is {} dates){  // ↳ Nicht mehr anfallende Arbeiten verlieren die heutige Frist.
            foreach(string key in dates.Keys.Where(k=>!open.Any(t=>t.Due!=null&&TaskKey(t.Tool,t.Site)==k)).ToList())dates.Remove(key);  // ↳ Nur Ziele mit gesetzter Frist vergleichen.
            if(dates.Count==0)book.Deadlines=null;  // ↳ Keine leere Liste in den Spielstand schreiben.
        }  // ↳ Ende der Fristbereinigung.
        if(book.Pins is {} pins){  // ↳ Führt den Zweig aus, wenn book.Pins is {} pins
            foreach(var key in pins.Keys.Where(k=>!open.Any(t=>TaskKey(t.Tool,t.Site)==k)).ToList())pins.Remove(key);  // ↳ Verarbeitet jedes key aus pins.Keys.Where(k=>!open.Any(t=>TaskKey(t…
            if(pins.Count==0)book.Pins=null;  // ↳ Setzt book.Pins auf null, falls pins.Count==0
        }  // ↳ Ende von Bedingung book.Pins is {} pins
        Dictionary<string,int> waits=[];  // ↳ Initialisiert waits mit []
        foreach(var t in open){  // ↳ Verarbeitet jedes t aus open
            if(t.Holder!=""||!t.Wanted||t.Tool=="sow"||PinOf(t.Tool,t.Site)>0||!LowArea(t))continue;  // ↳ Nur freie, automatisch ausführbare Arbeiten sammeln Wartezeit.
            string key=TaskKey(t.Tool,t.Site);  // ↳ Initialisiert key mit TaskKey(t.Tool,t.Site)
            int value=(book.Waits is {} old&&old.TryGetValue(key,out int w)?w:0)+(duty?5:0);  // ↳ Initialisiert value mit (book.Waits is {} old&&old.TryGetValue(key…
            if(value>0)waits[key]=Math.Min(value,MaxWaitMinutes);  // ↳ Auch bei monatelanger Wartezeit bleiben Aufgabe und erreichter Vorrang erhalten.
        }  // ↳ Ende von Schleife über open
        book.Waits=waits.Count>0?waits:null;  // ↳ Setzt book.Waits auf je nach waits.Count>0 entweder waits oder null
    }  // ↳ Ende von AgeTasks
    TaskOrder StaffJob(string tool,Site site)=>new(tool,site.Door,site.Id){  // ↳ StaffJob liefert eine neue Instanz mit (tool,site.Door,site.Id)
        DoseLitres=tool=="water"&&MorningSettings.Water!=CareWater.Auffüllen?0:null};  // ↳ Setzt DoseLitres auf je nach tool=="water"&&MorningSet… entweder 0 oder null
    bool StaffJobOpen(TaskOrder j)=>j.Tool=="sow"?SowOpen(j):By(j.Id) is {} site&&site.Door==j.Goal&&TaskOpen(j.Tool,site);  // ↳ StaffJobOpen liefert je nach j.Tool=="sow" entweder SowOpen(j) oder By(j.Id) is {}…
    Worker? AssignedWorker(int site)=>S.Staff?.Crew.Find(w=>w.Body.Jobs.Any(j=>j.Id==site&&StaffTools.Contains(j.Tool)));  // ↳ AssignedWorker liefert S.Staff?.Crew.Find(w=>w.Body.Jobs.Any(j=>j…
    // The same piece of work: any job at a bed or tree, the same task at a stable.
    static bool SameWork(TaskOrder j,string tool,int site)=>j.Id==site&&(CoopJob(tool)||CoopJob(j.Tool)?j.Tool==tool:j.Tool!="walk");  // ↳ SameWork liefert j.Id==site&&(CoopJob(tool)||CoopJob(j.Tool…
    string Claimant(string tool,int site){  // ↳ Definiert Claimant mit Rückgabetyp string
        if(Player.Jobs.Any(j=>SameWork(j,tool,site)))return "Du";  // ↳ Liefert "Du", falls Player.Jobs.Any(j=>SameWork(j,tool,site)…
        return StaffHolder(tool,site)?.Name??"";  // ↳ Liefert StaffHolder(tool… oder ersatzweise ""
    }  // ↳ Ende von Claimant
    public IReadOnlyList<StaffTask> OpenStaffTasks(){  // ↳ Definiert OpenStaffTasks mit Rückgabetyp IReadOnlyList<StaffTask>
        var zones=ZoneRanks();var evening=EveningWork();  // ↳ Die Vorausschau nicht je Beet neu durchlaufen.
        List<StaffTask> list=[];  // ↳ Initialisiert list mit []
        foreach(string tool in StaffOrder)  // ↳ Verarbeitet jedes tool aus StaffOrder
            foreach(var site in S.Sites.Where(s=>s.Owner==0&&(s.Grows||s.Kind is "apple" or "coop")).OrderBy(s=>s.Id)){  // ↳ Verarbeitet jedes site aus S.Sites.Where(s=>s.Owner==0&&(s.Grows||s…
                if(!TaskOpen(tool,site))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !TaskOpen(tool,site)
                var job=StaffJob(tool,site);  // ↳ Initialisiert job mit StaffJob(tool,site)
                int units=tool=="hen_collect"?StaffEggs(Coop(site.Id)!):CropJob(tool)?ReadyLoad(job).units:0;  // ↳ Initialisiert units mit je nach tool=="hen_collect" entweder StaffEggs(Coop… oder CropJob(tool…
                var zone=zones?.GetValueOrDefault(site.Id)??default;  // ↳ Ohne überschreibende Zone bleibt der Hof zuständig.
                var (rank,why)=TaskRank(tool,site.Id,zone,evening);  // ↳ Jede offene Tätigkeit gegen denselben Stand prüfen.
                list.Add(new(tool,site.Id,StaffJobTitle(job),units,Claimant(tool,site.Id)){Kept=Kept(tool,site),Rank=rank,Why=why,ZoneLevel=zone.Rank,Due=TaskDue(tool,site.Id)});  // ↳ Die Ausgangsstufe für die Wartezeit mitführen.
            }  // ↳ Ende von Schleife über S.Sites.Where(s=>s.Owner=…
        // Planned sowings, the owner's own and those already handed over. Only the owner places them.
        foreach(var j in Player.Jobs.Concat(StaffSowing).Where(j=>j.Tool=="sow"&&j.SeedPoints==null&&By(j.Id) is {Owner:0}).OrderBy(j=>j.Id))  // ↳ In der Personalliste stehen nur übertragbare Aussaaten.
            list.Add(new("sow",j.Id,StaffJobTitle(j),0,Claimant("sow",j.Id)));  // ↳ Ergänzt new("sow",j.Id,StaffJobTitle(j)… in list
        // The most urgent first. The sort is stable, so the order of before holds within a level.
        return evening==null&&zones==null&&S.Staff is (null or {Ranks:null,Pins:null,Deadlines:null,Waits:null})?list:list.OrderBy(t=>t.Rank).ThenByDescending(t=>t.Why=="vorgezogen").ThenBy(t=>t.Due??int.MaxValue).ToList();  // ↳ Vorgezogene Einzelziele stehen selbst bei einer gleich dringenden Zone zuerst.
    }  // ↳ Ende von OpenStaffTasks

    // Why the owner cannot take this work at this place right now because of the staff. Null while nothing stands in the way.
    public string? StaffBlock(string tool,int site)=>StaffClaim(tool,By(site),Player.Jobs);  // ↳ StaffBlock liefert StaffClaim(tool,By(site),Player.Jobs)
    public Worker? StaffHolder(string tool,int site)=>StaffReservation(tool,site)?.Who;  // ↳ In der Aufgabenliste zählt nur die tatsächliche Belegung des Ziels.
    (Worker Who,TaskOrder Job,bool Can)? StaffReservation(string tool,int? site,bool checkCan=false,bool employedOnly=false){  // ↳ Dieselbe Suche für Aufgabenliste, eigene Aufträge und Personalangebote verwenden.
        if(S.Staff is not {} book)return null;  // ↳ Ohne Personal gibt es keine fremde Belegung.
        foreach(var w in book.Crew){  // ↳ Die Reihenfolge der Kräfte bestimmt den ersten Sperrgrund für die Hofperson.
            if(employedOnly&&w.Left)continue;  // ↳ Angebote wie bisher nur gegen noch beschäftigte Kräfte prüfen.
            TaskOrder? watering=null;  // ↳ Pro Person erst alle Zielbelegungen prüfen, dabei die erste Kannenreservierung merken.
            foreach(var job in w.Body.Jobs){  // ↳ Die Auftragsliste dieser Kraft nur einmal durchlaufen.
                if(site is {} id&&SameWork(job,tool,id)&&StaffTools.Contains(job.Tool))return(w,job,false);  // ↳ Beet oder Baum gemeinsam sperren, im Stall nur dieselbe Tätigkeit.
                if(checkCan&&watering==null&&CanJob(job.Tool))watering=job;  // ↳ Auch ein Füllweg kann die Kanne belegen.
            }  // ↳ Ein später eingereihter Zielauftrag derselben Person hat weiterhin Vorrang.
            if(watering!=null)return(w,watering,true);  // ↳ Die Kanne dieser Kraft geht den Aufträgen der nächsten Kraft vor.
        }  // ↳ Ende der Personalbelegung.
        return null;  // ↳ Weder das Ziel noch ein angefragtes Gerät ist belegt.
    }  // ↳ Ende der gemeinsamen Belegungssuche.
    string? StaffClaim(string tool,Site? obj,List<TaskOrder> jobs){  // ↳ Bei eigenen Aufträgen nach der Belegung weiterhin das Material prüfen.
        if(S.Staff is not {} book||tool=="walk")return null;  // ↳ Ein Gehweg belegt keine fremde Arbeit.
        if(StaffReservation(tool,obj?.Id,checkCan:CanJob(tool)||tool=="store") is {} hold){  // ↳ Neben den Gießaufträgen benötigt auch das Umfüllen die Kanne.
            if(hold.Can)return $"Die Gießkanne ist für {hold.Who.Name} reserviert ({StaffJobTitle(hold.Job)}). Stoppe den Auftrag im Fenster Personal oder warte, bis er erledigt ist.";  // ↳ Die Arbeit nennen, die die Kanne bindet.
            return CoopJob(tool)?$"{hold.Who.Name} ist für diese Stallarbeit bereits eingeteilt ({Label(hold.Job.Tool)}). Stoppe den Auftrag im Fenster Personal, wenn du sie selbst erledigen willst.":  // ↳ Im Stall bleiben andere Tätigkeiten frei.
                $"{hold.Who.Name} ist hier bereits eingeteilt ({Label(hold.Job.Tool)}). Stoppe den Auftrag im Fenster Personal oder wähle ein anderes Ziel.";  // ↳ Für Beet oder Baum ein alternatives Ziel anbieten.
        }  // ↳ Ende der Sperrgründe durch Personal oder Kanne.
        if(tool=="feed"){  // ↳ Führt den Zweig aus, wenn tool=="feed"
            int held=book.Crew.Sum(w=>w.Body.Jobs.Count(j=>j.Tool=="feed")),mine=jobs.Count(j=>j.Tool=="feed");  // ↳ Legt held, mine vom Typ int an
            if(held>0&&F.Items["compost"]>mine&&F.Items["compost"]-held<=mine)  // ↳ Liefert "Der letzte Kompost ist für das Personal…, falls held>0&&F.Items["compost"]>mine&&F.Items…
                return "Der letzte Kompost ist für das Personal vorgemerkt. Kaufe nach oder stoppe den Auftrag im Fenster Personal.";  // ↳ Liefert "Der letzte Kompost ist für das Personal…
        }  // ↳ Ende von Bedingung tool=="feed"
        if(tool=="hen_feed"&&obj!=null&&Coop(obj.Id) is {} flock){  // ↳ Führt den Zweig aus, wenn tool=="hen_feed"&&obj!=null&&Coop(obj.Id…
            int held=book.Crew.SelectMany(w=>w.Body.Jobs).Where(j=>j.Tool=="hen_feed"&&j.Id!=obj.Id)  // ↳ Legt held, need vom Typ int an
                .Sum(j=>Coop(j.Id) is {} f?Math.Max(0,f.Need-f.Feed):0),need=flock.Need-flock.Feed;  // ↳ Ergänzt die Argumente von book.Crew.SelectMany(w=>w…
            if(held>0&&F.Items["wheat"]>=need&&F.Items["wheat"]-held<need)  // ↳ Liefert "Das letzte Hühnerfutter ist für das…, falls held>0&&F.Items["wheat"]>=need&&F.Items…
                return "Das letzte Hühnerfutter ist für das Personal vorgemerkt. Kaufe nach oder stoppe den Auftrag im Fenster Personal.";  // ↳ Liefert "Das letzte Hühnerfutter ist für das…
        }  // ↳ Ende von Bedingung tool=="hen_feed"&&obj!…
        return null;  // ↳ Liefert null
    }  // ↳ Ende von StaffClaim

    double StoreSeconds(Worker w)=>Duration("deliver")/StaffRate(w,HomeRun());  // ↳ StoreSeconds liefert Duration("deliver")/StaffRate(w,HomeRun())
    double PathSeconds(Cell from,List<Cell> path){  // ↳ Definiert PathSeconds mit Rückgabetyp double
        double t=0;  // ↳ Initialisiert t mit 0
        foreach(var p in path){t+=Map.Cost(from,p);from=p;}  // ↳ Verarbeitet jedes p aus path
        return t;  // ↳ Liefert t
    }  // ↳ Ende von PathSeconds
    // Where and when the present list of jobs ends. Goods always go home before other work.
    bool NeedsStaffFill(decimal can,decimal well,decimal need)=>well>0&&can<Math.Min(S.Water.LitresPerCan,need);  // ↳ Planung und Arbeitsbeginn verwenden dieselbe Schwelle für den Brunnenweg.
    internal void FollowingWork(Worker w,HashSet<Cell> later){  // ↳ Nur fest eingereihte Arbeiten der aktiven Schicht betrachten.
        if(w.Body.Jobs.Count>1||w.Body.Jobs.Count==1&&w.Body.Next==null&&w.Way.Count==0)Projection(w,later);  // ↳ Eine einzelne bereits begonnene Strecke steht im laufenden Weg.
    }  // ↳ Weitere spontane Vergaben bleiben offen.
    (Cell At,double Minute,int Carried,decimal Can,decimal Well) Projection(Worker w,HashSet<Cell>? later=null){  // ↳ Für die Wegeauswahl dieselben Zwischenhalte wie für die Vergabe verwenden.
        decimal can=S.Water.Can,well=S.Water.Well;  // ↳ Rechnet nur mit lokalen Mengen und verändert keine Reservierung.
        var a=w.Body;var at=a.Next??a.At;  // ↳ Initialisiert a mit w.Body
        double t=F.Minutes+(a.Next is Cell step?(1-a.Alpha)*Map.Cost(a.At,step)*ClockRate:0);  // ↳ Initialisiert t mit F.Minutes+(a.Next is Cell step?(1-a.Alpha…
        int carried=LoadUnits(w),limit=StaffLimit(w);  // ↳ Legt carried, limit vom Typ int an
        Dictionary<string,int>? uses=UpkeepRule&&a.Jobs.Count>1?[]:null;  // ↳ Nur in längeren Auftragsfolgen den bevorstehenden Verschleiß fortschreiben.
        bool planned=later!=null&&a.Next==null&&w.Way.Count==0;  // ↳ Den schon laufenden Abschnitt nur aus dem tatsächlichen Restweg beziehen.
        void Walk(Cell goal){  // ↳ Definiert die lokale Funktion Walk
            if(Map.Find(at,goal) is {} path){  // ↳ Der Abschnitt muss heute begehbar sein.
                if(planned)later!.UnionWith(path);  // ↳ Je Feld nur einmal zählen, auch nach erneutem Füllen der Kanne.
                t+=PathSeconds(at,path)*ClockRate;at=goal;  // ↳ Unveränderte Zeit und Position für das folgende Ziel übernehmen.
            }  // ↳ Ende der Wegeprüfung.
            planned=later!=null;  // ↳ Ab dem nächsten Weg steht kein Schritt mehr fest.
        }  // ↳ Ende von Walk
        for(int i=0;i<a.Jobs.Count;i++){  // ↳ Wiederholt den Schritt, solange i<a.Jobs.Count
            var j=a.Jobs[i];  // ↳ Initialisiert j mit a.Jobs[i]
            if(carried>0&&!LoadJob(j.Tool)&&j.Tool!="deliver"){Walk(Home.Door);t+=StoreSeconds(w)*ClockRate;carried=0;}  // ↳ Führt den Zweig aus, wenn carried>0&&!LoadJob(j.Tool)&&j.Tool!…
            if(CanJob(j.Tool)){  // ↳ Berücksichtigt den Wasservorrat für alle weiteren Aufträge.
                decimal need=StaffWater(j);  // ↳ Nutzt die bereits vereinbarte Gabe für Beet, Baum oder Stall.
                if(j.Tool=="fill"||NeedsStaffFill(can,well,need)){  // ↳ Auch ein bereits begonnener Füllauftrag verändert den späteren Vorrat.
                    if(j.Tool!="fill"){  // ↳ Nur der noch nicht eingereihte Umweg fehlt in der Liste.
                        Walk(Well.Door);  // ↳ Startet am tatsächlichen Ende des vorherigen Wegs.
                        t+=Duration("fill")*ClockRate;  // ↳ Füllen hat keinen persönlichen Zeitaufschlag.
                    }  // ↳ Ein expliziter Füllauftrag folgt unten mit seiner verbleibenden Arbeitszeit.
                    decimal draw=Math.Min(well,S.Water.LitresPerCan-can);  // ↳ Füllt höchstens bis zur Kapazität der Kanne.
                    well-=draw;can+=draw;  // ↳ Überträgt dieselbe Menge aus dem Brunnen in die Kanne.
                }  // ↳ Ende des geplanten Füllens.
                decimal give=Math.Min(can,need);  // ↳ Personal gibt höchstens eine Kanne pro Arbeitsgang.
                can-=j.Tool=="roots"?decimal.Floor(give):give;  // ↳ Baumwurzeln nehmen nur volle Liter an.
            }  // ↳ Ende der Wasserplanung.
            Walk(j.Goal);  // ↳ Ruft Walk mit j.Goal auf
            int prior=uses?.GetValueOrDefault(j.Tool)??0;if(uses!=null)uses[j.Tool]=prior+1;  // ↳ Jede eingereihte Arbeit genau einmal im Zeitvergleich zählen.
            t+=Math.Max(0,Length(j)-(i==0?a.Work:0))/StaffRate(w,j,prior)*ClockRate;  // ↳ Ohne Bonus weiterrechnen, sobald das Werkzeug ausfallen wird.
            if(LoadJob(j.Tool))carried+=StaffLoad(j,carried,limit);  // ↳ Ergänzt carried um StaffLoad(j,carried,limit), falls LoadJob(j.Tool)
            if(j.Tool=="deliver")carried=0;  // ↳ Setzt carried auf 0, falls j.Tool=="deliver"
        }  // ↳ Ende von Zählschleife
        return (at,t,carried,can,well);  // ↳ Übergibt den Stand, an den eine zusätzliche Aufgabe anschließt.
    }  // ↳ Ende von Projection

    // Qualification, availability, double assignment, equipment, vehicle, path and time, in this order.
    public StaffQuote QuoteStaff(string key,string tool,int siteId)=>Employee(key) is not {} w?  // ↳ QuoteStaff liefert je nach Employee(key) is not {} w entweder new("",false… oder !StaffTools…
        new("",false,"Diese Person arbeitet nicht auf deinem Hof.",0,0,0,""){Code="duty"}:  // ↳ Ergänzt die Deklaration von QuoteStaff
        !StaffTools.Contains(tool)||By(siteId) is not {} site||(tool=="sow"?PlannedSowing(siteId):StaffJob(tool,site)) is not {} job?  // ↳ Verknüpft die Teilausdrücke mit ||
            new(w.Name,false,"Diese Aufgabe ist erledigt oder nicht mehr offen.",0,0,0,""){Code="task"}:  // ↳ Ergänzt die Deklaration von QuoteStaff
        QuoteStaff(w,job);  // ↳ Ruft QuoteStaff auf
    StaffQuote QuoteStaff(Worker w,TaskOrder job,double? atMinute=null){  // ↳ Bei automatischer Folgearbeit fällt die Zusage auf das genaue Ende der vorigen Arbeit.
        string first=w.Name.Split(' ')[0],tool=job.Tool;  // ↳ Legt first, tool vom Typ string an
        int siteId=job.Id;  // ↳ Initialisiert siteId mit job.Id
        StaffQuote Refuse(string why,string code)=>new(w.Name,false,why,0,0,0,""){Code=code};  // ↳ Definiert die lokale Funktion Refuse
        if(job.SeedPoints!=null||job.SpotCount!=0)return Refuse("Deine Punktsaat bleibt bei dir.","taken");  // ↳ Einzeln gewählte Pflanzstellen gehen auch bei direkter Zuteilung nicht ans Personal.
        if(!StaffJobOpen(job))return Refuse("Diese Aufgabe ist erledigt oder nicht mehr offen.","task");  // ↳ Liefert Refuse("Diese Aufgabe ist erledigt oder…, falls !StaffJobOpen(job)
        var need=Demand(tool);  // ↳ Initialisiert need mit Demand(tool)
        int level=Level(w,need.Field);  // ↳ Initialisiert level mit Level(w,need.Field)
        if(level<need.Level)  // ↳ Liefert Refuse($"{Label(tool)} verlangt {FieldName…, falls level<need.Level
            return Refuse($"{Label(tool)} verlangt {FieldName(need.Field)} Stufe {need.Level} ({LevelNames[need.Level]}). {first} hat Stufe {level} ({LevelNames[level]}). Eine Fortbildung hilft.","skill");  // ↳ Liefert Refuse($"{Label(tool)} verlangt {FieldName…
        if(!w.OnDuty)return Refuse($"{first} ist nicht im Dienst · {StaffStatus(w)}.","duty");  // ↳ Liefert Refuse($"{first} ist nicht im Dienst ·…, falls !w.OnDuty
        if((atMinute??F.Minutes)>=w.Until)return Refuse($"Die Schicht von {first} endet gerade.","time");  // ↳ Nach Ende der Schicht gibt es keine neue Arbeit.
        // A planned sowing changes hands exactly as it was placed, as long as the owner has not begun it.
        if(tool=="sow"&&Player.Jobs.Contains(job)){  // ↳ Führt den Zweig aus, wenn tool=="sow"&&Player.Jobs.Contains(job)
            if(Player.Jobs[0]==job&&Player.Work>0)return Refuse("Mit dieser Aussaat hast du schon begonnen.","taken");  // ↳ Liefert Refuse("Mit dieser Aussaat hast du schon…, falls Player.Jobs[0]==job&&Player.Work>0
            if(Player.Jobs.Count(j=>SameWork(j,tool,siteId))>1)return Refuse("An diesem Beet stehen weitere Aufträge von dir. Ein Beet bleibt in einer Hand.","taken");  // ↳ Liefert Refuse("An diesem Beet stehen weitere…, falls Player.Jobs.Count(j=>SameWork(j,tool…
        }else if(Player.Jobs.Any(j=>SameWork(j,tool,siteId)))return Refuse(CoopJob(tool)?"Diese Stallarbeit hast du selbst eingeplant.":"Dieses Ziel hast du selbst eingeplant.","taken");  // ↳ Ende von Bedingung tool=="sow"&&Player.Jobs…
        if(StaffReservation(tool,siteId,employedOnly:true) is {} hold)  // ↳ Die Kanne wird im Angebot separat mit Rückgabezeit und Eigengebrauch geprüft.
            return Refuse(hold.Who==w?"Bereits vorgemerkt.":$"{hold.Who.Name} ist hier bereits eingeteilt.","taken");  // ↳ Eigene Vormerkung und fremde Belegung unterscheiden.
        if(w.Body.Jobs.Count>=WorkLimit)return Refuse($"Die Auftragsliste von {first} ist voll. Warte, bis wieder ein Platz frei ist.","queue");  // ↳ Einzelzuteilung und Übergabe teilen dieselbe Grenze vor der Wegeplanung.
        var (at,start,carried,can,well)=Projection(w);  // ↳ Nutzt für die zusätzliche Aufgabe den verbleibenden Vorrat.
        if(atMinute is {} earliest)start=Math.Max(start,earliest);  // ↳ Eine gerade beendete Tätigkeit gibt die Person erst jetzt frei.
        string kit="von Hand";  // ↳ Initialisiert kit mit "von Hand"
        if(CanJob(tool)){  // ↳ Führt den Zweig aus, wenn CanJob(tool)
            if(PlayerUsesCan)return Refuse("Die Gießkanne ist bei dir im Einsatz. Schließe deine Wasseraufträge ab oder brich sie ab.","can");  // ↳ Liefert Refuse("Die Gießkanne ist bei dir im…, falls PlayerUsesCan
            if(CanHolder is {} holder&&holder!=w)  // ↳ Liefert Refuse($"Die Gießkanne ist für {holder…, falls CanHolder is {} holder&&holder!=w
                return Refuse($"Die Gießkanne ist für {holder.Name} reserviert, voraussichtlich bis {Clock((int)Math.Ceiling(Projection(holder).Minute))} Uhr.","can");  // ↳ Liefert Refuse($"Die Gießkanne ist für {holder…
            kit="Gießkanne";  // ↳ Setzt kit auf "Gießkanne"
        }  // ↳ Ende von Bedingung CanJob(tool)
        if(tool=="feed"){  // ↳ Führt den Zweig aus, wenn tool=="feed"
            int free=F.Items["compost"]-Player.Jobs.Count(j=>j.Tool=="feed")-Crew.Sum(c=>c.Body.Jobs.Count(j=>j.Tool=="feed"));  // ↳ Initialisiert free mit F.Items["compost"]-Player.Jobs.Count(j=>j…
            if(free<1)return Refuse("Kein freier Kompost. Deine eigenen Aufträge haben Vorrang.","compost");  // ↳ Liefert Refuse("Kein freier Kompost. Deine eigenen…, falls free<1
            kit="Kompost";  // ↳ Setzt kit auf "Kompost"
        }  // ↳ Ende von Bedingung tool=="feed"
        if(tool=="hen_feed"){  // ↳ Führt den Zweig aus, wenn tool=="hen_feed"
            var trough=Coop(siteId)!;  // ↳ Initialisiert trough mit Coop(siteId)!
            if(F.Items["wheat"]-FodderPromised(siteId)<trough.Need-trough.Feed)  // ↳ Liefert Refuse("Das Hühnerfutter ist schon für…, falls F.Items["wheat"]-FodderPromised(siteId…
                return Refuse("Das Hühnerfutter ist schon für einen anderen Stall vorgemerkt. Deine eigenen Aufträge haben Vorrang.","fodder");  // ↳ Liefert Refuse("Das Hühnerfutter ist schon für…
            kit="Hühnerfutter";  // ↳ Setzt kit auf "Hühnerfutter"
        }  // ↳ Ende von Bedingung tool=="hen_feed"
        if(tool=="sow")kit=$"{StrainName(job.Line)} · {Portions(job.SeedCost)}";  // ↳ Setzt kit auf $"{StrainName(job.Line)} · {Portions(job…, falls tool=="sow"
        if(tool=="hen_collect"){  // ↳ Führt den Zweig aus, wenn tool=="hen_collect"
            // Eggs are taken as far as the crate has room. The store must hold the whole nest, as for the owner.
            bool wheel=w.Wheel||WheelFree&&MayWheel(w);  // ↳ Initialisiert wheel mit w.Wheel||WheelFree&&MayWheel(w)
            var nest=Coop(siteId)!;  // ↳ Initialisiert nest mit Coop(siteId)!
            int limit=wheel?BarrowLimit:StaffHand(w),eggs=StaffEggs(nest);  // ↳ Legt limit, eggs vom Typ int an
            if(nest.Eggs.Count-(Capacity-Stock) is >0 and var lacking)return Refuse(lacking==1?"Im Lager fehlt 1 Platz.":$"Im Lager fehlen {lacking} Plätze.","store");  // ↳ Liefert Refuse(lacking==1?"Im Lager fehlt 1 Platz…, falls nest.Eggs.Count-(Capacity-Stock) is >0…
            if(carried>=limit)return Refuse($"Die Erntekiste von {first} ist dann voll. Erst wird eingelagert.","load");  // ↳ Liefert Refuse($"Die Erntekiste von {first} ist…, falls carried>=limit
            kit=(wheel?"Schubkarre":"Erntekiste")+(limit-carried<eggs?$" · {limit-carried} von {eggs} Eiern":"");  // ↳ Setzt kit auf (wheel?"Schubkarre":"Erntekiste")+…
        }else if(CropJob(tool)){  // ↳ Ende von Bedingung tool=="hen_collect"
            int units=ReadyLoad(job).units;  // ↳ Initialisiert units mit ReadyLoad(job).units
            bool wheel=w.Wheel||WheelFree&&MayWheel(w);  // ↳ Initialisiert wheel mit w.Wheel||WheelFree&&MayWheel(w)
            int limit=wheel?BarrowLimit:StaffHand(w);  // ↳ Initialisiert limit mit je nach wheel entweder BarrowLimit oder StaffHand(w)
            if(units>limit)  // ↳ Liefert Refuse($"{units} Stück passen nicht in die…, falls units>limit
                return Refuse($"{units} Stück passen nicht in die Erntekiste ({limit} Stück). "+  // ↳ Liefert Refuse($"{units} Stück passen nicht in die…
                    (!HasBarrow?$"Eine Schubkarre fasst {BarrowLimit}.":!MayWheel(w)?$"Die Schubkarre verlangt {FieldName("trade")} Stufe 1. Eine Fortbildung hilft.":  // ↳ Ergänzt die Argumente von Refuse
                        WheelHolder is {} user?$"Die Schubkarre ist bei {user.Name}.":"Die Schubkarre ist bei dir im Einsatz."),"load");  // ↳ Ergänzt die Argumente von Refuse
            if(units-(Capacity-Stock) is >0 and var missing)return Refuse(missing==1?"Im Lager fehlt 1 Platz.":$"Im Lager fehlen {missing} Plätze.","store");  // ↳ Liefert Refuse(missing==1?"Im Lager fehlt 1 Platz…, falls units-(Capacity-Stock) is >0 and var…
            if(carried+units>limit)return Refuse($"Die Erntekiste von {first} ist dann voll. Erst wird eingelagert.","load");  // ↳ Liefert Refuse($"Die Erntekiste von {first} ist…, falls carried+units>limit
            kit=wheel?"Schubkarre":"Erntekiste";  // ↳ Setzt kit auf je nach wheel entweder "Schubkarre" oder "Erntekiste"
        }else if(carried>0){  // ↳ Ende von Bedingung CropJob(tool)
            if(Map.Find(at,Home.Door) is not {} drop)return Refuse("Kein Zugang zum Haus.","path");  // ↳ Liefert Refuse("Kein Zugang zum Haus.","path"), falls Map.Find(at,Home.Door) is not {} drop
            start+=(PathSeconds(at,drop)+StoreSeconds(w))*ClockRate;at=Home.Door;  // ↳ Ergänzt start um (PathSeconds(at,drop)…
        }  // ↳ Ende von Bedingung carried>0
        if(Map.Find(at,job.Goal) is not {} path)return Refuse("Kein Zugang zu diesem Ziel.","path");  // ↳ Liefert Refuse("Kein Zugang zu diesem Ziel."…, falls Map.Find(at,job.Goal) is not {} path
        double seconds=PathSeconds(at,path);  // ↳ Initialisiert seconds mit PathSeconds(at,path)
        if(CanJob(tool)&&NeedsStaffFill(can,well,StaffWater(job))){  // ↳ Plant den nächsten Brunnenweg erst nach Verbrauch der vorherigen Gaben.
            if(Map.Find(at,Well.Door) is not {} there||Map.Find(Well.Door,job.Goal) is not {} back)return Refuse("Kein Zugang zum Brunnen.","path");  // ↳ Liefert Refuse("Kein Zugang zum Brunnen.","path"), falls Map.Find(at,Well.Door) is not {}…
            seconds=PathSeconds(at,there)+Duration("fill")+PathSeconds(Well.Door,back);  // ↳ Verwendet dieselbe Fülldauer wie die laufende Arbeit.
        }  // ↳ Ende von Bedingung CanJob(tool)&&S.Water…
        int prior=UpkeepRule?w.Body.Jobs.Count(j=>j.Tool==job.Tool):0;  // ↳ Für eine zusätzliche Zusage den bisherigen Arbeitsplan einbeziehen.
        double end=start+(seconds+Length(job)/StaffRate(w,job,prior))*ClockRate,home=0;  // ↳ Eine bevorstehende Reparatur nicht als bereits erfolgt behandeln.
        if(LoadJob(tool)){  // ↳ Führt den Zweig aus, wenn LoadJob(tool)
            if(Map.Find(job.Goal,Home.Door) is not {} way)return Refuse("Kein Zugang vom Ziel zum Haus.","path");  // ↳ Liefert Refuse("Kein Zugang vom Ziel zum Haus."…, falls Map.Find(job.Goal,Home.Door) is not {}…
            home=(PathSeconds(job.Goal,way)+StoreSeconds(w))*ClockRate;  // ↳ Setzt home auf (PathSeconds(job.Goal,way)+StoreSeconds(w)…
        }  // ↳ Ende von Bedingung LoadJob(tool)
        if(end+home>w.Until)  // ↳ Liefert Refuse($"Das dauert bis etwa {Clock((int…, falls end+home>w.Until
            return Refuse($"Das dauert bis etwa {Clock((int)Math.Ceiling(end+home))} Uhr. Die Schicht von {first} endet um {Clock(w.Until)} Uhr.","time");  // ↳ Liefert Refuse($"Das dauert bis etwa {Clock((int…
        if(StaffImplement(w,job,prior) is {} card)kit+=$" · {card.Name} +{card.Implement!.Percent} %";  // ↳ Ergänzt kit um $" · {card.Name} +{card…, falls StaffImplement(w,job) is {} card
        return new(w.Name,true,"",start,end,Euro.Round(w.Rate*Decimals.From((end-start)/60)),kit);  // ↳ Liefert eine neue Instanz mit (w.Name,true,"",start,end,Euro.Round(w…
    }  // ↳ Ende von QuoteStaff
    public Result AssignStaff(string key,string tool,int siteId){  // ↳ Definiert AssignStaff mit Rückgabetyp Result
        var q=QuoteStaff(key,tool,siteId);  // ↳ Initialisiert q mit QuoteStaff(key,tool,siteId)
        if(!q.Ok)return No(q.Reason);  // ↳ Ruft No mit q.Reason auf, falls !q.Ok
        var w=Employee(key)!;  // ↳ Initialisiert w mit Employee(key)!
        var job=tool=="sow"?PlannedSowing(siteId)!:StaffJob(tool,By(siteId)!);  // ↳ Initialisiert job mit je nach tool=="sow" entweder PlannedSowing… oder StaffJob(tool,By…
        if(tool=="sow"){  // ↳ Führt den Zweig aus, wenn tool=="sow"
            // The owner's own order leaves the owner's list unchanged. Its seed stays reserved with the employee.
            var head=Player.Jobs.FirstOrDefault();  // ↳ Initialisiert head mit den ersten Treffer oder den Standardwert aus Player.Jobs
            Player.Jobs.Remove(job);  // ↳ Entfernt job aus Player.Jobs
            if(head!=Player.Jobs.FirstOrDefault()){Player.Road.Clear();Player.Work=0;}  // ↳ Führt den Zweig aus, wenn head!=Player.Jobs.FirstOrDefault()
            SecureLoad();  // ↳ Ruft SecureLoad auf
        }  // ↳ Ende von Bedingung tool=="sow"
        Enlist(w,job);  // ↳ Ruft Enlist auf
        return Yes($"{w.Name}   ·   {StaffJobTitle(job)}   ·   etwa {Clock((int)q.Start)} bis {Clock((int)Math.Ceiling(q.End))} Uhr   ·   Lohnanteil {Euro.Show(q.Cost)}   ·   {q.Kit}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von AssignStaff
    // The player's own list is the farm's order book. Suitable open orders change hands exactly as they were placed.
    public Result HandOver(string key){  // ↳ Definiert HandOver mit Rückgabetyp Result
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");  // ↳ Meldet die Ablehnung „Diese Person arbeitet nicht auf deinem Hof.“, falls Employee(key) is not {} w
        if(!w.OnDuty||F.Minutes>=w.Until)return No($"{w.Name} ist nicht im Dienst · {StaffStatus(w)}.");  // ↳ Ruft No auf, falls !w.OnDuty||F.Minutes>=w.Until
        var mine=Player.Jobs;  // ↳ Initialisiert mine mit Player.Jobs
        var original=mine.ToList();  // ↳ Initialisiert original mit eine Liste aus mine
        var head=original.FirstOrDefault();  // ↳ Initialisiert head mit den ersten Treffer oder den Standardwert aus original
        bool begun=Player.Work>0;  // ↳ Initialisiert begun mit Player.Work>0
        var offered=original.Skip(begun?1:0).Where(j=>StaffTools.Contains(j.Tool)&&j.SeedPoints==null).ToList();  // ↳ Hält Punktsaat und ihre Reservierung auch während einer Sammelübergabe beim Spieler.
        if(offered.Count==0)return No("In deiner Auftragsliste steht keine Arbeit, die Personal übernehmen kann.");  // ↳ Ruft No auf, falls offered.Count==0
        bool Spare(TaskOrder j)=>j.Tool=="fill"&&!(begun&&j==head);  // ↳ Definiert die lokale Funktion Spare
        // Take them out first, so that the watering can and the claim on each bed can change hands.
        mine.RemoveAll(offered.Contains);  // ↳ Ruft mine.RemoveAll mit offered.Contains auf
        if(!mine.Any(j=>j.Tool is "water" or "roots" or "hen_water"))mine.RemoveAll(Spare);  // ↳ Ruft mine.RemoveAll mit Spare auf, falls !mine.Any(j=>j.Tool is "water" or…
        List<TaskOrder> taken=[];  // ↳ Initialisiert taken mit []
        string why="";  // ↳ Initialisiert why mit ""
        void Refuse(string reason){if(why=="")why=reason;}  // ↳ Definiert die lokale Funktion Refuse
        // A bed or tree with several orders stays in one hand.
        var single=offered.GroupBy(j=>j.Id).Where(g=>g.Count()==1).Select(g=>g.First()).ToList();  // ↳ Initialisiert single mit eine Liste aus offered.GroupBy(j=>j.Id).Where(g=>g.Count(…
        if(single.Count<offered.Count)Refuse("Mehrere Aufträge am selben Ziel bleiben bei dir.");  // ↳ Ruft Refuse auf, falls single.Count<offered.Count
        // The watering can changes hands for all watering or not at all.
        var watering=single.Where(j=>CanJob(j.Tool)).ToList();  // ↳ Initialisiert watering mit eine Liste aus single.Where(j=>CanJob(j.Tool))
        if(watering.Count<offered.Count(j=>CanJob(j.Tool)))watering.Clear();  // ↳ Leert watering, falls watering.Count<offered.Count(j=>CanJob(j…
        int kept=w.Body.Jobs.Count;  // ↳ Bereits vergebene Arbeit bleibt vor der versuchsweise geplanten Gießfolge stehen.
        foreach(var job in watering){  // ↳ Jede weitere Zusage hängt auch vom Weg der vorherigen ab.
            if(job.Tool=="water"&&(job.PourLeft>0||job.DoseLitres>S.Water.LitresPerCan||job.NeedCap>S.Water.LitresPerCan||WaterRequired(job)>S.Water.LitresPerCan)){  // ↳ Auch bei vorübergehend geringerem Bedarf keine Mehrkannenfreigabe übertragen.
                Refuse("Begonnene Gießarbeiten und Mengen über einer Kanne bleiben bei dir.");break;  // ↳ Keine einzelne Kanne aus einer zusammengehörigen Gießfolge herauslösen.
            }  // ↳ Vollständige Gaben bis zur Kannengröße wie bisher einzeln prüfen.
            var q=QuoteStaff(w,job);  // ↳ Noch keinen Arbeitsbeginn oder Wechsel der Kanne buchen.
            if(!q.Ok){Refuse(q.Reason);break;}  // ↳ Ein einziger Konflikt lässt die ganze Gießfolge beim Spieler.
            w.Body.Jobs.Add(job);  // ↳ Nur die Zeit- und Wegeplanung der nächsten Anfrage braucht den vorigen Schritt.
        }  // ↳ Ende der Probeplanung.
        int planned=w.Body.Jobs.Count-kept;  // ↳ Die schon vorher gebuchten Arbeiten nicht mitzählen.
        w.Body.Jobs.RemoveRange(kept,planned);  // ↳ Den ursprünglichen Personalplan auch bei Ablehnung vollständig bewahren.
        if(planned==watering.Count)foreach(var job in watering){Enlist(w,job);taken.Add(job);}  // ↳ Erst die vollständige Folge setzt den Arbeitsbeginn und belegt die Kanne.
        foreach(var job in single.Where(j=>!CanJob(j.Tool))){  // ↳ Verarbeitet jedes job aus single.Where(j=>!CanJob(j.Tool))
            var q=QuoteStaff(w,job);  // ↳ Initialisiert q mit QuoteStaff(w,job)
            if(q.Ok){Enlist(w,job);taken.Add(job);}else Refuse(q.Reason);  // ↳ Führt den Zweig aus, wenn q.Ok
        }  // ↳ Ende von Schleife über single.Where(j=>!CanJob(j…
        if(taken.Count==0){  // ↳ Eine abgelehnte Übergabe darf weder Weg noch Ladung oder Änderungsstand anfassen.
            mine.Clear();mine.AddRange(original);  // ↳ Auch vorgemerkte Füllwege und Materialaufträge an derselben Stelle wiederherstellen.
            return No(why);  // ↳ Ohne tatsächlichen Wechsel bleibt der alte Plan gültig.
        }  // ↳ Ende der vollständigen Ablehnung.
        var rest=original.Where(j=>!taken.Contains(j)).ToList();  // ↳ Initialisiert rest mit eine Liste aus original.Where(j=>!taken.Contains(j))
        if(taken.Any(j=>CanJob(j.Tool)))rest.RemoveAll(Spare);  // ↳ Ruft rest.RemoveAll mit Spare auf, falls taken.Any(j=>CanJob(j.Tool))
        mine.Clear();mine.AddRange(rest);  // ↳ Leert mine
        if(head!=mine.FirstOrDefault()){Player.Road.Clear();Player.Work=0;}  // ↳ Führt den Zweig aus, wenn head!=mine.FirstOrDefault()
        SecureLoad();Settle(w);Revision++;  // ↳ Ruft SecureLoad auf
        int left=offered.Count-taken.Count;  // ↳ Initialisiert left mit offered.Count-taken.Count
        return Yes($"{taken.Count} {(taken.Count==1?"Auftrag":"Aufträge")} an {w.Name} übergeben"+  // ↳ Ruft Yes auf
            (left>0?$"   ·   {left} {(left==1?"bleibt":"bleiben")} bei dir: {why}":""));  // ↳ Ergänzt die Argumente von Yes
    }  // ↳ Ende von HandOver
    void Enlist(Worker w,TaskOrder job){  // ↳ Definiert die Aktion Enlist
        if(w.Body.Jobs.Count==0)w.Began=F.Minutes;  // ↳ Setzt w.Began auf F.Minutes, falls w.Body.Jobs.Count==0
        if(LoadJob(job.Tool)&&!w.Wheel&&WheelFree&&MayWheel(w))w.Wheel=true;  // ↳ Setzt w.Wheel auf true, falls LoadJob(job.Tool)&&!w…
        w.Body.Jobs.Add(job);Revision++;  // ↳ Ergänzt job in w.Body.Jobs
    }  // ↳ Ende von Enlist
    static bool Duty(Worker w,string tool)=>(w.Duties>>Array.IndexOf(StaffTools,tool)&1)!=0&&Level(w,Demand(tool).Field)>=Demand(tool).Level;  // ↳ Duty liefert (w.Duties>>Array.IndexOf(StaffTools,tool…
    // Said once a day for each stable: an employee stands ready, but feed or water has run out.
    void StableShort(Worker w){  // ↳ Definiert die Aktion StableShort
        foreach(var f in S.Flocks){  // ↳ Verarbeitet jedes f aus S.Flocks
            if(f.Birds.Count==0||By(f.Id) is not {Owner:0})continue;  // ↳ Wechselt zum nächsten Durchlauf, falls f.Birds.Count==0||By(f.Id) is not…
            string text=Duty(w,"hen_feed")&&f.Feed<f.Need&&F.Items["wheat"]<f.Need-f.Feed?  // ↳ Initialisiert text mit je nach Duty(w,"hen_feed")&&f… entweder "Für den… oder Duty(w,"hen_water…
                "Für den Hühnerstall fehlt Hühnerfutter. Das Personal kann erst füttern, wenn du nachgekauft hast.":  // ↳ Ergänzt den Wert für text
                Duty(w,"hen_water")&&f.Water<f.Need&&S.Water.Can+S.Water.Well<f.Need-f.Water?  // ↳ Verknüpft die Teilausdrücke mit &&
                "Für die Tränke im Hühnerstall fehlt Wasser. Kanne und Brunnen reichen nicht.":"";  // ↳ Ergänzt den Wert für text
            if(text!=""&&!Notices.Any(n=>n.Day==F.Day&&n.Site==f.Id&&n.Text==text))AddNotice(text,BulletinKind.Warning,f.Id,"crew");  // ↳ Ruft AddNotice auf, falls text!=""&&!Notices.Any(n=>n.Day==F…
        }  // ↳ Ende von Schleife über S.Flocks
    }  // ↳ Ende von StableShort
    public DutyView PreviewDuty(string key){  // ↳ Die Hofleitung kann den augenblicklichen Stand prüfen, ohne einen Auftrag oder Lohn zu erzeugen.
        if(Employee(key) is not {} w)return new(null,0,"",null,"Diese Person gehört nicht mehr zum Team.");  // ↳ Keine Auskunft für veraltete Auswahl.
        if(!w.OnDuty||F.Minutes>=w.Until)return new(null,0,"",null,StaffStatus(w));  // ↳ Krankheit, Urlaub und Schichtende bleiben wirksam.
        if(w.Body.Jobs.FirstOrDefault() is {} running)return new(null,0,"",null,"Zuerst abschließen · "+StaffJobTitle(running));  // ↳ Laufende Arbeit nicht durch eine geänderte Stufe ersetzen.
        if(w.Body.Next!=null)return new(null,0,"",null,"Der laufende Wegabschnitt endet zuerst.");  // ↳ Die reguläre Suche beginnt erst mit freiem Standort.
        var choice=ChooseDuty(w,null);  // ↳ Auch bei manueller Zuteilung ist ein Vergleich ohne Freigabe möglich.
        if(choice.Next is not {} task)return new(null,0,"",choice.Skipped,choice.Reason==""?"Keine freie Aufgabe im gewählten Arbeitsbereich.":choice.Reason);  // ↳ Ohne passende Arbeit keine Zusage vortäuschen.
        int rank=RankFor(w,task),own=OwnRank(w,AreaOf(task.Tool));  // ↳ Die persönliche Stufe hat Vorrang vor Hof- und Gruppenwert.
        string why=task.Why=="vorgezogen"?task.Why:own==0?(task.Why==""||task.Why==AreaName(AreaOf(task.Tool))?"Hofstufe":task.Why):  // ↳ Ohne eigene Wahl gelten die tatsächlichen Gründe der Hofberechnung.
            task.Due is int due&&DueRank(due)<=2&&rank==DueRank(due)?$"bis {Clock(due)}":  // ↳ Eine nahende Frist kann auch die persönliche Wahl anheben.
            rank<own?$"wartet seit {Waited(task.Tool,task.Site)/60} h":"eigene Stufe";  // ↳ Niedrige Stufen steigen erst mit tatsächlich abgewarteten Dienststunden.
        return new(task,rank,why,choice.Skipped,choice.Reason);  // ↳ Nur der reguläre Vergabezeitpunkt kann die Arbeit auch reservieren.
    }  // ↳ Ein Abbruch oder eine neue Zuständigkeit wirkt sich beim nächsten Aufruf aus.
    (StaffTask? Next,TaskOrder? Order,StaffTask? Skipped,string Reason) ChooseDuty(Worker w,double? atMinute){  // ↳ Vorschau und echte Vergabe verwenden dieselbe Auswahl und Prüfung.
        StaffTask? skipped=null;string reason="";  // ↳ Nur die erste höher gereihte Sperre für die Erklärung merken.
        var a=w.Body;  // ↳ Den tatsächlichen Startpunkt der Schicht verwenden.
        var at=a.Next??a.At;  // ↳ Initialisiert at mit a.Next oder ersatzweise a.At
        // The highest level first, by the person's own level where one is set. Within a level animals come before crops,
        // water and care, then the nearest place.
        foreach(var task in OpenStaffTasks().Where(t=>t.Holder==""&&t.Wanted&&Array.IndexOf(StaffOrder,t.Tool)>=0&&  // ↳ Verarbeitet jedes task aus OpenStaffTasks().Where(t=>t.Holder==""&&t…
                (w.Load==null||LoadJob(t.Tool))&&Duty(w,t.Tool))  // ↳ Ergänzt die Argumente von OpenStaffTasks().Where
            .OrderBy(t=>RankFor(w,t)).ThenByDescending(t=>t.Why=="vorgezogen").ThenBy(t=>t.Due??int.MaxValue).ThenBy(t=>Array.IndexOf(StaffOrder,t.Tool))  // ↳ Einzeln vorgezogene Aufgaben bleiben auch vor einer ganzen Sofort-Zone.
            .ThenBy(t=>By(t.Site)!.Door is var d?Math.Max(Math.Abs(d.X-at.X),Math.Abs(d.Z-at.Z)):0).ThenBy(t=>t.Site)){  // ↳ Ergänzt die Argumente von OpenStaffTasks().Where(t=>t…
            var job=StaffJob(task.Tool,By(task.Site)!);  // ↳ Initialisiert job mit StaffJob(task.Tool,By(task.Site)!)
            var quote=QuoteStaff(w,job,atMinute);  // ↳ Eignung, Wagen, Kanne, Zugang, Restzeit und Material wie bei der Zuteilung prüfen.
            if(quote.Ok)return (task,job,skipped,reason);  // ↳ Die erste tatsächlich ausführbare Arbeit gewinnt.
            if(skipped==null){skipped=task;reason=quote.Reason;}  // ↳ Eine spätere Blockade überschreibt den vorrangigen Grund nicht.
        }  // ↳ Es gibt keine übernehmbare Aufgabe.
        return (null,null,skipped,reason);  // ↳ Ein gesperrter Auftrag bleibt unverändert im Hofplan.
    }  // ↳ Die Suche selbst erteilt keine Aufträge.
    void Dispatch(Worker w,double? atMinute=null){  // ↳ Nur die automatische Vergabe im laufenden Teilschritt benötigt eine abweichende Startminute.
        var a=w.Body;  // ↳ Initialisiert a mit w.Body
        if(!w.Auto||!w.OnDuty||(atMinute??F.Minutes)>=w.Until||a.Jobs.Count>0)return;  // ↳ Der nächste Auftrag beginnt spätestens innerhalb der laufenden Schicht.
        StableShort(w);  // ↳ Ruft StableShort mit w auf
        if(ChooseDuty(w,atMinute).Order is not {} job)return;  // ↳ Erst die Freigabe durch die Automatik bindet die Aufgabe.
        Enlist(w,job);  // ↳ Das ausgewählte Ziel genau einmal übernehmen.
        w.Began=atMinute??F.Minutes;  // ↳ Bei Anschlussarbeit zählt das Ende des vorherigen Auftrags.
    }  // ↳ Die Vorschau allein hat weder Zeit noch Geld verbraucht.

    void StandDown(Worker w){  // ↳ Definiert die Aktion StandDown
        var a=w.Body;  // ↳ Initialisiert a mit w.Body
        a.Jobs.Clear();a.Work=0;w.Way.Clear();  // ↳ Leert a.Jobs
        w.Began=F.Minutes;  // ↳ Setzt w.Began auf F.Minutes
        Settle(w);Revision++;  // ↳ Ruft Settle mit w auf
    }  // ↳ Ende von StandDown
    void Settle(Worker w){  // ↳ Sichert die Rückfahrt auch nach Wegfall des letzten Folgeauftrags.
        if(w.Load!=null&&w.Body.Jobs.Count==0)w.Body.Jobs.Add(HomeRun());  // ↳ Bereits geerntete Ware bleibt unterwegs gebunden, bis sie am Haus ankommt.
        if(w.Wheel&&w.Load==null&&!w.Body.Jobs.Any(j=>LoadJob(j.Tool)||j.Tool=="deliver"))w.Wheel=false;  // ↳ Setzt w.Wheel auf false, falls w.Wheel&&w.Load==null&&!w.Body.Jobs.Any…
    }  // ↳ Ende von Settle
    // A sowing an employee leaves behind is done by nobody else. Its seed is free again, and the owner hears it once.
    void Unsown(Worker w,IEnumerable<TaskOrder> left){  // ↳ Definiert die Aktion Unsown
        var beds=left.Where(j=>j.Tool=="sow").Select(j=>j.Id).ToList();  // ↳ Initialisiert beds mit eine Liste aus left.Where(j=>j.Tool=="sow").Select(j=>j…
        if(beds.Count>0)AddNotice($"{w.Name} schafft die Aussaat an {Beds(beds)} nicht mehr. Die Saat ist wieder frei. Plane die Aussaat neu, wenn sie noch kommen soll.",  // ↳ Ruft AddNotice auf, falls beds.Count>0
            BulletinKind.Warning,beds[0],"crew");  // ↳ Übergibt BulletinKind.Warning
    }  // ↳ Ende von Unsown
    public Result StopStaff(string key){  // ↳ Definiert StopStaff mit Rückgabetyp Result
        if(Employee(key) is not {} w||!w.Body.Jobs.Any(j=>StaffTools.Contains(j.Tool)))return No("Keine offenen Aufträge.");  // ↳ Meldet die Ablehnung „Keine offenen Aufträge.“, falls Employee(key) is not {} w||!w.Body.Jobs…
        int n=w.Body.Jobs.Count(j=>StaffTools.Contains(j.Tool));  // ↳ Initialisiert n mit w.Body.Jobs.Count(j=>StaffTools.Contains(j…
        bool sowing=w.Body.Jobs.Any(j=>j.Tool=="sow");  // ↳ Initialisiert sowing mit ob es einen Treffer in w.Body.Jobs gibt
        StandDown(w);w.Auto=false;  // ↳ Ruft StandDown mit w auf
        w.Mood=Math.Max(0,w.Mood-(w.Card.Trait=="gelassen"?1:3));  // ↳ Setzt w.Mood auf den größeren Wert aus (0,w.Mood-(w.Card.Trait=="gelassen"?1:3))
        string transport=w.Wheel?" Die Schubkarre bleibt bis zur Einlagerung belegt.":"";  // ↳ Auch nach Abbruch bleibt die beladene Karre an die Heimfahrt gebunden.
        return Yes($"{n} {(n==1?"Auftrag":"Aufträge")} von {w.Name} gestoppt."+transport+  // ↳ Keine pauschale Freigabe fremder oder noch benötigter Geräte versprechen.
            (w.Load!=null?" Die Ernte wird noch eingelagert.":"")+(sowing?" Die geplante Aussaat ist verworfen, die Saat ist wieder frei.":"")+  // ↳ Ergänzt die Argumente von Yes
            " Schalte die selbstständige Arbeit wieder ein, wenn es weitergehen soll.");  // ↳ Ergänzt die Argumente von Yes
    }  // ↳ Ende von StopStaff

    // A newly reached qualification is switched on at once. The owner may switch it off again.
    static void Qualify(Worker w,string field,int before){  // ↳ Definiert die Aktion Qualify
        for(int i=0;i<StaffTools.Length;i++){  // ↳ Wiederholt den Schritt, solange i<StaffTools.Length
            var need=Demand(StaffTools[i]);  // ↳ Initialisiert need mit Demand(StaffTools[i])
            if(need.Field==field&&before<need.Level&&Level(w,field)>=need.Level)w.Duties|=1<<i;  // ↳ Aktualisiert w.Duties über |= mit 1<<i, falls need.Field==field&&before<need…
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Qualify
    void Train(Worker w,string field){  // ↳ Definiert die Aktion Train
        int level=Level(w,field);  // ↳ Initialisiert level mit Level(w,field)
        int points=w.Practice[field]=Math.Min(PracticeCeiling,w.Practice.GetValueOrDefault(field)+(w.Card.Trait=="lernfreudig"?2:1));  // ↳ Zählt eine erledigte Arbeit als Erfahrung, lernfreudige Kräfte doppelt, höchstens bis PracticeCeiling. Ohne Grenze ließ sich ein Hof mit einer lange beschäftigten erfahrenen Kraft nicht mehr speichern.
        // Practice leads to "erfahren". Beyond that a course is needed.
        if(PracticeGoal(level)==0||points<PracticeGoal(level))return;  // ↳ Beendet den Aufruf, falls PracticeGoal(level)=…
        w.Skill[field]=level+1;w.Practice[field]=0;Qualify(w,field,level);  // ↳ Setzt w.Skill[field] auf level+1
        AddNotice($"{w.Name} ist jetzt {LevelNames[level+1]} in {FieldName(field)}.",BulletinKind.Farm,0,"crew");  // ↳ Ruft AddNotice auf
    }  // ↳ Ende von Train

    void StepCrew(double dt){  // ↳ Definiert die Aktion StepCrew
        StepMira();  // ↳ Ruft StepMira auf
        if(S.Staff is not {} book||book.Crew.Count==0)return;  // ↳ Beendet den Aufruf, falls S.Staff is not {} book||book.Crew.Count=…
        AdoptStaff();  // ↳ Ruft AdoptStaff auf
        double endMinute=F.Minutes+dt*ClockRate;  // ↳ Das Zeitfenster gehört allen Angestellten in derselben Länge.
        bool look=(int)((F.Minutes+1e-8)/5)!=(int)((endMinute+1e-8)/5);  // ↳ Die nächste Suche nach Aufgaben fällt auf die volle fünfte Minute.
        if(look)AgeTasks();  // ↳ Ruft AgeTasks auf, falls look
        List<Worker>? started=null;  // ↳ Initialisiert started mit null
        foreach(var w in book.Crew){  // ↳ Verarbeitet jedes w aus book.Crew
            if(w.Left)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls w.Left
            if(!w.OnDuty&&w.Seen<F.Day&&PlannedShift(w,F.Day) is {} plan&&F.Minutes+1e-8>=plan.Start){  // ↳ Beginnt die heutige Schicht genau einmal ab ihrer Startminute.
                BeginShift(w,plan);  // ↳ Ruft BeginShift auf
                if(w.OnDuty){(started??=[]).Add(w);ReviewChanges();}  // ↳ Den ersten Schichtbeginn belegen, bevor eine weitere Person antritt.
            }  // ↳ Ende des Schichtantritts.
            if(!w.OnDuty)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !w.OnDuty
            bool closing=F.Minutes+1e-8>=w.Until;  // ↳ Ein Rundungsrest verlängert die vereinbarte Schicht nicht.
            if(closing)CloseShift(w);  // ↳ Ruft CloseShift mit w auf, falls closing
            if(!w.OnDuty)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !w.OnDuty
            bool idle=!closing&&look&&w.Body.Jobs.Count==0&&w.Body.Next==null;  // ↳ Eine bisher freie Person beginnt erst an der nächsten Prüfminute.
            if(!closing&&look)UrgeOvertime(w);  // ↳ Prüft vor Schichtende, ob ein einmaliger Hinweis zu dringender Arbeit sinnvoll ist.
            StepWorker(w,dt,endMinute);  // ↳ Rechnet Arbeitsende und Restzeit auf derselben Uhr wie den Hinweg.
            if(idle)Dispatch(w,endMinute);  // ↳ Bei der regelmäßigen Suche darf keine Arbeit rückwirkend beginnen.
            Settle(w);  // ↳ Ruft Settle mit w auf
        }  // ↳ Ende von Schleife über book.Crew
        if(started!=null)Delegate(started);  // ↳ Ruft Delegate mit started auf, falls started!=null
    }  // ↳ Ende von StepCrew
    // A foreman on duty hands the owner's planned work to the staff whose shift began, at the foreman's own start to
    // everyone on duty. The colleagues' shifts are filled first, the foreman takes the rest. Each shift begins once,
    // so a reload never hands the same plan out twice.
    void Delegate(List<Worker> started){  // ↳ Definiert die Aktion Delegate
        if(Foreman is not {OnDuty:true} lead||F.Minutes>=lead.Until)return;  // ↳ Beendet den Aufruf, falls Foreman is not {OnDuty:true} lead||F…
        bool Open(TaskOrder j)=>StaffTools.Contains(j.Tool)&&j.SeedPoints==null;  // ↳ Die Vorarbeit bezieht persönliche Punktsaat nicht in die automatische Verteilung ein.
        if(!Player.Jobs.Any(Open))return;  // ↳ Beendet den Aufruf, falls !Player.Jobs.Any(Open)
        var crew=(started.Contains(lead)?Crew.ToList():started).Where(w=>w.OnDuty&&F.Minutes<w.Until)  // ↳ Initialisiert crew mit eine Liste aus (started.Contains(lead)?Crew.ToList(…
            .OrderBy(w=>w==lead).ThenByDescending(w=>w.Until).ThenBy(w=>w.Key).ToList();  // ↳ Ergänzt die Argumente von (started.Contains(lead)?Crew…
        List<string> parts=[];  // ↳ Initialisiert parts mit []
        int total=0;  // ↳ Initialisiert total mit 0
        foreach(var w in crew){  // ↳ Verarbeitet jedes w aus crew
            int had=w.Body.Jobs.Count;  // ↳ Initialisiert had mit w.Body.Jobs.Count
            HandOver(w.Key);  // ↳ Ruft HandOver mit w.Key auf
            int got=w.Body.Jobs.Count-had;  // ↳ Initialisiert got mit w.Body.Jobs.Count-had
            if(got>0){parts.Add($"{w.Name.Split(' ')[0]} {got}");total+=got;}  // ↳ Führt den Zweig aus, wenn got>0
            if(!Player.Jobs.Any(Open))break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls !Player.Jobs.Any(Open)
        }  // ↳ Ende von Schleife über crew
        if(total==0)return;  // ↳ Beendet den Aufruf, falls total==0
        int left=Player.Jobs.Count(Open);  // ↳ Initialisiert left mit Player.Jobs.Count(Open)
        AddNotice($"{lead.Name} verteilt {total} {(total==1?"Auftrag":"Aufträge")} aus deinem Arbeitsplan · {string.Join(", ",parts)}"+  // ↳ Ruft AddNotice auf
            (left>0?$" · {left} {(left==1?"bleibt":"bleiben")} bei dir":"")+".",BulletinKind.Farm,0,"crew");  // ↳ Ergänzt die Argumente von AddNotice
    }  // ↳ Ende von Delegate
    void Drop(Worker w){  // ↳ Definiert die Aktion Drop
        w.Body.Jobs.RemoveAt(0);w.Body.Work=0;w.Way.Clear();w.Began=F.Minutes;Revision++;  // ↳ Ruft w.Body.Jobs.RemoveAt mit 0 auf
    }  // ↳ Ende von Drop
    void StepWorker(Worker w,double dt,double endMinute){  // ↳ Die Endminute bleibt bei jedem Wegstück und jeder Teilaufgabe unverändert.
        var a=w.Body;  // ↳ Initialisiert a mit w.Body
        if(a.Next is Cell next){  // ↳ Führt den Zweig aus, wenn a.Next is Cell next
            double t=Map.Cost(a.At,next),used=Math.Min(dt,(1-a.Alpha)*t);  // ↳ Legt t, used vom Typ double an
            a.Alpha+=used/t;a.Metres+=used/t*Map.Distance(a.At,next);  // ↳ Ergänzt a.Alpha um used/t
            if(a.Alpha<1-1e-8)return;  // ↳ Beendet den Aufruf, falls a.Alpha<1-1e-8
            a.At=next;a.Next=null;a.Alpha=0;  // ↳ Setzt a.At auf next
            Traffic(a,next);  // ↳ Ruft Traffic auf
            dt-=used;  // ↳ Zieht used von dt ab
        }  // ↳ Ende von Bedingung a.Next is Cell next
        if(a.Jobs.Count==0)return;  // ↳ Beendet den Aufruf, falls a.Jobs.Count==0
        var j=a.Jobs[0];  // ↳ Initialisiert j mit a.Jobs[0]
        if(w.Load!=null&&!LoadJob(j.Tool)&&j.Tool!="deliver"){  // ↳ Führt den Zweig aus, wenn w.Load!=null&&!LoadJob(j.Tool)&&j.Tool!…
            a.Jobs.Insert(0,HomeRun());w.Way.Clear();a.Work=0;  // ↳ Eine mitgeführte Ernte geht vor der nächsten Arbeit zum Haus.
            if(dt>1e-8)StepWorker(w,dt,endMinute);  // ↳ Das Einreihen des Heimwegs verbraucht selbst keine Zeit.
            return;  // ↳ Die anschließende Tätigkeit bleibt hinten in der Liste.
        }  // ↳ Ende von Bedingung w.Load!=null&&!LoadJob(j.Tool…
        if(StaffTools.Contains(j.Tool)&&a.Work==0){  // ↳ Führt den Zweig aus, wenn StaffTools.Contains(j.Tool)&&a.Work==0
            // Checked on the way and once more before the first move of the hand.
            bool open=StaffJobOpen(j)&&(j.Tool!="feed"||F.Items["compost"]>Player.Jobs.Count(p=>p.Tool=="feed"));  // ↳ Initialisiert open mit StaffJobOpen(j)&&(j.Tool!="feed"||F.Items…
            if(open&&CropJob(j.Tool)&&ReadyLoad(j).units is var units&&(units>Capacity-Stock||LoadUnits(w)+units>StaffLimit(w)))open=false;  // ↳ Setzt open auf false, falls open&&CropJob(j.Tool)&&ReadyLoad(j)…
            if(open&&j.Tool=="hen_collect"&&(Coop(j.Id)!.Eggs.Count>Capacity-Stock||LoadUnits(w)>=StaffLimit(w)))open=false;  // ↳ Setzt open auf false, falls open&&j.Tool=="hen_collect"&&(Coop(j.Id…
            if(!open&&j.Tool=="sow")AddNotice($"{w.Name} lässt die Aussaat an Beet {j.Id} aus. "+(F.Find(j.Id) is {Crop:""}?  // ↳ Ruft AddNotice auf, falls !open&&j.Tool=="sow"
                "Die Saat aus diesem Posten ist nicht mehr vorrätig.":"Das Beet ist nicht mehr frei."),BulletinKind.Warning,j.Id,"crew");  // ↳ Ergänzt die Argumente von AddNotice
            if(!open){Drop(w);return;}  // ↳ Führt den Zweig aus, wenn !open
        }  // ↳ Ende von Bedingung StaffTools.Contains(j.Tool)&&a…
        if(j.Tool is "water" or "roots" or "hen_water"&&NeedsStaffFill(S.Water.Can,S.Water.Well,StaffWater(j))){  // ↳ Entscheidet am Ausführungstag mit dem wirklichen Vorrat.
            a.Jobs.Insert(0,new("fill",Well.Door,Well.Id));w.Way.Clear();a.Work=0;  // ↳ Der Weg zum Brunnen gehört zur anstehenden Bewässerung.
            if(dt>1e-8)StepWorker(w,dt,endMinute);  // ↳ Beginnt den Weg ohne Leerlauf bis zum folgenden Bild.
            return;  // ↳ Die Bewässerung bleibt hinter dem Füllen eingereiht.
        }  // ↳ Ende von Bedingung j.Tool is "water" or "roots" or…
        if(a.At!=j.Goal){  // ↳ Führt den Zweig aus, wenn a.At!=j.Goal
            if(w.Way.Count==0){  // ↳ Führt den Zweig aus, wenn w.Way.Count==0
                if(Map.Find(a.At,j.Goal) is not {} route){  // ↳ Führt den Zweig aus, wenn Map.Find(a.At,j.Goal) is not {} route
                    Unsown(w,a.Jobs);  // ↳ Ruft Unsown auf
                    StandDown(w);  // ↳ Ruft StandDown mit w auf
                    AddNotice($"{w.Name} findet keinen Zugang. Die Aufträge sind wieder offen.",BulletinKind.Warning,j.Id,"crew");  // ↳ Ruft AddNotice auf
                    return;  // ↳ Beendet den Aufruf
                }  // ↳ Ende von Bedingung Map.Find(a.At,j.Goal) is not {}…
                w.Way=route;  // ↳ Setzt w.Way auf route
            }  // ↳ Ende von Bedingung w.Way.Count==0
            a.Next=w.Way[0];w.Way.RemoveAt(0);  // ↳ Setzt a.Next auf w.Way[0]
            if(dt>1e-8)StepWorker(w,dt,endMinute);  // ↳ Behält beim Wechsel des Wegstücks nur die unverbrauchte Zeit.
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung a.At!=j.Goal
        double rate=StaffRate(w,j),needed=Math.Max(0,Length(j)-a.Work)/rate;  // ↳ Die noch offene Arbeit bestimmt den tatsächlichen Zeitbedarf.
        double usedHere=Math.Min(dt,needed);  // ↳ Ein kurzer Rest des Auftrags darf den übrigen Bildschritt nicht belegen.
        a.Work+=usedHere*rate;dt-=usedHere;  // ↳ Nur der Rest steht für die Folgearbeit zur Verfügung.
        if(a.Work+1e-8<Length(j))return;  // ↳ Erst die vollständige Tätigkeit wird abgerechnet.
        double finished=endMinute-dt*ClockRate;  // ↳ Bezieht sämtliche bereits gegangenen Wege ein.
        int previous=S.Lots.Count,health=F.Health;  // ↳ Legt previous, health vom Typ int an
        var sources=j.Tool=="deliver"&&w.Load!=null?w.Load.Select(id=>FindLot(id)?.Source??0).ToArray():[];  // ↳ Initialisiert sources mit je nach j.Tool=="deliver"&&w… entweder w.Load.Select(id… oder []
        bool crossed=j.Tool=="harvest"&&F.Find(j.Id) is {} pods&&CrossProtected(pods);  // ↳ Prüft die tatsächlich bearbeitete Pflanze beim Abschluss.
        Result result;  // ↳ Legt result vom Typ Result an
        if(j.Tool=="deliver"){  // ↳ Führt den Zweig aus, wenn j.Tool=="deliver"
            int n=LoadUnits(w);w.Load=null;  // ↳ Initialisiert n mit LoadUnits(w)
            result=Yes($"{w.Name} hat {n} Stück am Haus eingelagert.");  // ↳ Setzt result auf Yes($"{w.Name} hat {n} Stück am Haus…
        }else result=CostedStep(a,j);  // ↳ Ende von Bedingung j.Tool=="deliver"
        if(result.Ok&&crossed)AddNotice($"{w.Name} hat das bestäubte Beet {j.Id} frisch geerntet. Die Kreuzung ist verworfen.",BulletinKind.Farm,j.Id,"crew");  // ↳ Ruft AddNotice auf, falls result.Ok&&crossed
        // The farm keeps the experience. The owner's own strength is not spent by employees.
        F.Health=health;  // ↳ Setzt F.Health auf health
        a.Jobs.RemoveAt(0);a.Work=0;w.Way.Clear();Revision++;  // ↳ Ruft a.Jobs.RemoveAt mit 0 auf
        if(result.Ok&&StaffTools.Contains(j.Tool)){  // ↳ Führt den Zweig aus, wenn result.Ok&&StaffTools.Contains(j.Tool)
            a.Stain(j,F.Find(j.Id)?.Soil.Moisture??S.Water.OpenGround);  // ↳ Ruft a.Stain auf
            if(LoadJob(j.Tool)&&S.Lots.Count>previous){  // ↳ Führt den Zweig aus, wenn LoadJob(j.Tool)&&S.Lots.Count>previous
                w.Load??=[];  // ↳ Setzt w.Load nur dann auf [], wenn der Wert fehlt
                for(int i=previous;i<S.Lots.Count;i++)w.Load.Add(S.Lots[i].Id);  // ↳ Wiederholt den Schritt, solange i<S.Lots.Count
            }  // ↳ Ende von Bedingung LoadJob(j.Tool)&&S.Lots…
            TaskFinished(j);  // ↳ Eine bereits erfüllte Vorgabe sofort aufheben.
            if(UpkeepRule)WearTool(StaffImplement(w,j));  // ↳ Nur wer am Ende mit dem Werkzeug gearbeitet hat, beansprucht es.
            S.Staff!.Tasks++;  // ↳ Erhöht S.Staff!.Tasks um eins
            ReviewChanges();  // ↳ Ehrungen am abgeschlossenen Auftrag belegen, auch wenn derselbe Zeitschritt noch eine Ernte enthält.
            Train(w,Demand(j.Tool).Field);  // ↳ Ruft Train auf
        }else if(j.Tool=="deliver"&&MayWheel(w))Train(w,"trade");  // ↳ Ende von Bedingung result.Ok&&StaffTools.Contains(j…
        if(j.Tool!="fill"){  // ↳ Führt den Zweig aus, wenn j.Tool!="fill"
            // Fetching water belongs to the watering that follows.
            double minutes=Math.Max(0,finished-w.Began);  // ↳ Der Lohnanteil umfasst die abgeschlossene Tätigkeit bis zu ihrer letzten Teilminute.
            w.Busy+=minutes;w.Began=finished;  // ↳ Die nächste Arbeit beginnt frühestens am tatsächlichen Ende dieser Tätigkeit.
            decimal amount=Euro.Round(w.Rate*Decimals.From(minutes)/60m);  // ↳ Initialisiert amount mit den gerundeten Wert aus (w.Rate*Decimals.From(minutes)/60m)
            if(amount>0&&j.Tool!="deliver")LabourDone(j.Id,amount);  // ↳ Ruft LabourDone auf, falls amount>0&&j.Tool!="deliver"
            else if(amount>0&&sources.Length>0){  // ↳ Den einmal gerundeten Heimweg nach Zahl der getragenen Chargen verteilen.
                int seen=0;decimal given=0;  // ↳ Über die Summe runden, damit auch ein ungerader Restcent genau einmal anfällt.
                foreach(var part in sources.GroupBy(x=>x).OrderBy(group=>group.Key)){  // ↳ Die Herkunft entscheidet über die Reihenfolge, unabhängig vom Laden.
                    seen+=part.Count();decimal target=Euro.Round(amount*seen/sources.Length);  // ↳ Beim letzten Anteil muss die Summe den Fahrlohn erreichen.
                    LabourDone(part.Key,target-given);given=target;  // ↳ Nur den noch offenen Anteil dieser Herkunft zurechnen.
                }  // ↳ Ende der Aufteilung nach Herkunft.
            }  // ↳ Ende der Sammelfahrt.
        }  // ↳ Ende von Bedingung j.Tool!="fill"
        if(!result.Ok&&CanJob(j.Tool))a.Jobs.RemoveAll(x=>CanJob(x.Tool));  // ↳ Ruft a.Jobs.RemoveAll mit x=>CanJob(x.Tool) auf, falls !result.Ok&&CanJob(j.Tool)
        if(a.Jobs.Count==0&&finished<w.Until)Dispatch(w,finished);  // ↳ Die nächste Arbeit muss noch vollständig in die Schicht passen.
        if(a.Jobs.Count==0&&w.Load!=null)a.Jobs.Add(HomeRun());  // ↳ Auch nach Schichtende muss eine mitgeführte Ernte ins Haus.
        if(dt>1e-8&&a.Jobs.Count>0)StepWorker(w,dt,endMinute);  // ↳ Setzt einen eingereihten Auftrag im selben Teilschritt ohne doppelte Arbeitszeit fort.
    }  // ↳ Ende von StepWorker
    // After the end of the shift a step that has begun may end and goods still go home.
    void CloseShift(Worker w){  // ↳ Definiert die Aktion CloseShift
        var a=w.Body;  // ↳ Initialisiert a mit w.Body
        int keep=a.Jobs.Count>0&&(a.Work>0||a.Jobs[0].Tool=="deliver")?1:0;  // ↳ Initialisiert keep mit je nach a.Jobs.Count>0&&(a… entweder 1 oder 0
        if(a.Jobs.Count>keep){  // ↳ Führt den Zweig aus, wenn a.Jobs.Count>keep
            Unsown(w,a.Jobs.Skip(keep));  // ↳ Ruft Unsown auf
            a.Jobs.RemoveRange(keep,a.Jobs.Count-keep);  // ↳ Ruft a.Jobs.RemoveRange auf
            if(keep==0){a.Work=0;w.Way.Clear();}  // ↳ Führt den Zweig aus, wenn keep==0
            Revision++;  // ↳ Erhöht Revision um eins
        }  // ↳ Ende von Bedingung a.Jobs.Count>keep
        if(a.Jobs.Count==0){  // ↳ Führt den Zweig aus, wenn a.Jobs.Count==0
            if(w.Load!=null)a.Jobs.Add(HomeRun());  // ↳ Ergänzt HomeRun() in a.Jobs, falls w.Load!=null
            else if(a.Next==null){  // ↳ Sonst gilt die Bedingung a.Next==null
                w.Until=w.From=0;w.Began=0;a.At=Home.Door;Settle(w);Revision++;  // ↳ Setzt w.Until auf w.From=0
                AddNotice(ShiftText("schichtende",w),BulletinKind.Farm,0,"crew");  // ↳ Wechselnder Satz zum Schichtende mit dem Namen der Person (BP-137.03)
            }  // ↳ Ende von Bedingung a.Next==null
        }  // ↳ Ende von Bedingung a.Jobs.Count==0
    }  // ↳ Ende von CloseShift
    // Night, dismissal and resignation end everything at once. Goods in the crate already count in the store.
    void Recall(Worker w){  // ↳ Definiert die Aktion Recall
        var a=w.Body;  // ↳ Initialisiert a mit w.Body
        if(!w.OnDuty&&a.Jobs.Count==0&&w.Load==null&&!w.Wheel)return;  // ↳ Beendet den Aufruf, falls !w.OnDuty&&a.Jobs.Count==0&&w.Load=…
        Unsown(w,a.Jobs);  // ↳ Ruft Unsown auf
        a.Jobs.Clear();a.Work=0;a.At=Home.Door;a.Next=null;a.Alpha=0;w.Way.Clear();w.Load=null;w.Wheel=false;  // ↳ Leert a.Jobs
        w.Until=w.From=0;w.Began=0;Revision++;  // ↳ Setzt w.Until auf w.From=0
    }  // ↳ Ende von Recall

    // A changed map never leaves an employee inside a wall or with a job at a site that is gone.
    void StaffRerouted(){  // ↳ Definiert die Aktion StaffRerouted
        if(S.Staff is not {} book)return;  // ↳ Beendet den Aufruf, falls S.Staff is not {} book
        foreach(var w in book.Crew){  // ↳ Verarbeitet jedes w aus book.Crew
            var a=w.Body;var head=a.Jobs.FirstOrDefault();  // ↳ Initialisiert a mit w.Body
            w.Way.Clear();  // ↳ Leert w.Way
            a.Jobs.RemoveAll(j=>StaffTools.Contains(j.Tool)&&(By(j.Id) is not {} site||site.Door!=j.Goal));  // ↳ Ruft a.Jobs.RemoveAll auf
            if(head!=a.Jobs.FirstOrDefault())a.Work=0;  // ↳ Setzt a.Work auf 0, falls head!=a.Jobs.FirstOrDefault()
            if(a.Next is Cell step&&!Map.Edge(a.At,step)){a.Next=null;a.Alpha=0;}  // ↳ Führt den Zweig aus, wenn a.Next is Cell step&&!Map.Edge(a.At,step…
            if(!Map.Free(a.At)){a.At=Home.Door;a.Next=null;a.Alpha=0;a.Work=0;}  // ↳ Führt den Zweig aus, wenn !Map.Free(a.At)
            Settle(w);  // ↳ Ruft Settle mit w auf
        }  // ↳ Ende von Schleife über book.Crew
    }  // ↳ Ende von StaffRerouted

    static bool ValidShiftSize(Worker w){  // ↳ Nur automatisch vorangestellte Wege dürfen über die volle Arbeitsliste hinausgehen.
        var jobs=w.Body.Jobs;  // ↳ Beim Prüfen des Spielstands ist die Liste bereits auf Vorhandensein geprüft.
        if(jobs.Count<=WorkLimit)return true;  // ↳ Bisher zulässige Arbeitslisten bleiben unverändert.
        if(jobs.Count!=WorkLimit+1||jobs.Skip(1).Any(j=>j==null||!StaffTools.Contains(j.Tool)))return false;  // ↳ Hinter dem ersten Weg sind ausschließlich reguläre Aufträge erlaubt.
        return jobs[0]?.Tool switch{  // ↳ Abfolge wie bei der Ausführung prüfen, ohne veränderliche Tageswerte vorauszusetzen.
            "fill"=>w.Load==null&&jobs[1].Tool is "water" or "roots" or "hen_water",  // ↳ Der Gang zum Brunnen gehört zum unmittelbar folgenden Wasserauftrag.
            "deliver"=>w.Load!=null&&!LoadJob(jobs[1].Tool),  // ↳ Vor einem Wechsel der Arbeit zuerst echte Ladung am Haus abgeben.
            _=>false  // ↳ Eine weitere selbständige Arbeit darf keinen Hilfsweg ersetzen.
        };  // ↳ Ziel und Inhalt des einzelnen Weges prüft anschließend die gewöhnliche Auftragsprüfung.
    }  // ↳ Ende der Größenprüfung.
    // Structure only. A condition that the day may change is checked when the work begins, never here.
    internal bool ValidStaff(){  // ↳ Definiert ValidStaff mit Rückgabetyp bool
        if(S.Staff is not {} book)return true;  // ↳ Liefert true, falls S.Staff is not {} book
        if(book.Crew==null||book.Payroll==null||book.Crew.Count>Applicant.All.Count||book.Payroll.Count>PayrollLimit||  // ↳ Liefert false, falls book.Crew==null||book.Payroll=…
           book.Hires<book.Crew.Count||book.Shifts<0||book.Tasks<0||book.Courses<0||Crew.Count()>CrewLimit||  // ↳ Verknüpft die Teilausdrücke mit <
           book.Rules is <0 or >StaffRules||book.Mira is <0 or >127||book.MiraDay<0||book.MiraDay>F.Day)return false;  // ↳ Ergänzt die Bedingung book.Crew==null||book.Payroll==null||book…
        int last=0;  // ↳ Initialisiert last mit 0
        foreach(var p in book.Payroll){  // ↳ Verarbeitet jedes p aus book.Payroll
            if(p==null||p.Day<Math.Max(1,last)||p.Day>F.Day||Applicant.Find(p.Who)==null||p.Minutes is <0 or >480||  // ↳ Liefert false, falls p==null||p.Day<Math.Max(1,last)||p.Day>F…
               !Euro.Valid(p.Amount)||p.Amount<=0||p.Amount>1000||  // ↳ Ergänzt die Bedingung p==null||p.Day<Math.Max(1,last)||p.Day>F…
               p.Kind is not ("Schicht" or "Krank" or "Urlaub" or "Abfindung" or "Prämie" or "Fortbildung" or "Überstunden"))return false;  // ↳ Ergänzt die Bedingung p==null||p.Day<Math.Max(1,last)||p.Day>F…
            last=p.Day;  // ↳ Setzt last auf p.Day
        }  // ↳ Ende von Schleife über book.Payroll
        if(book.Crew.Count(w=>w?.Lead==true)>1)return false;  // ↳ Liefert false, falls book.Crew.Count(w=>w?.Lead==true)>1
        if(book.Ranks is {} ranks&&ranks.Any(r=>!WorkAreas.Contains(r.Key)||r.Value is <1 or >6))return false;  // ↳ Liefert false, falls book.Ranks is {} ranks&&ranks.Any(r…
        if(book.Crew.Any(w=>w?.Ranks is {} own&&own.Any(r=>!WorkAreas.Contains(r.Key)||r.Value is <1 or >6)))return false;  // ↳ Liefert false, falls book.Crew.Any(w=>w?.Ranks is {} own&&own…
        if(book.Crew.Any(w=>w!=null&&(w.Urged<0||w.Urged>F.Day)))return false;  // ↳ Verwirft ungültige Hinweistage beim Laden und Speichern.
        if(book.Deadlines is {} dates&&(dates.Count is 0 or >PinLimit||dates.Any(p=>p.Value>=1440||!ValidWait(p.Key,p.Value))))return false;  // ↳ Nur bekannte Arbeitsarten, vergebene Kennungen und Zeiten vor Mitternacht zulassen.
        if(book.Pins is {} pinned&&(pinned.Count>PinLimit||pinned.Any(p=>!ValidTaskKey(p.Key)||p.Value is <1 or >6)))return false;  // ↳ Liefert false, falls book.Pins is {} pinned&&(pinned…
        if(book.Waits is {} waiting&&(waiting.Count>Cell.Count*StaffOrder.Length||waiting.Any(p=>!ValidWait(p.Key,p.Value))))return false;  // ↳ Je Bauobjekt und Aufgabenart höchstens ein Eintrag, wie in OpenStaffTasks.
        HashSet<string> keys=[];HashSet<int> sites=[],carried=[];HashSet<(int,string)> stalls=[];  // ↳ Initialisiert keys mit []
        int wheels=0,cans=0;  // ↳ Legt wheels, cans vom Typ int an
        foreach(var w in book.Crew){  // ↳ Verarbeitet jedes w aus book.Crew
            if(w==null||w.Key==null||Applicant.Find(w.Key) is not {} card||!keys.Add(w.Key)||w.Body is not {} a||w.Way==null||  // ↳ Liefert false, falls w==null||w.Key==null||Applicant.Find(w…
               w.Skill==null||w.Practice==null||a.Jobs==null)return false;  // ↳ Verknüpft die Teilausdrücke mit ==
            if(a.Id!=10+card.Number||a.Name!=card.Name||a.Wallet!=0||a.Visits!=0||a.Shopping!=null||a.LastPay!=null||  // ↳ Liefert false, falls a.Id!=10+card.Number||a.Name!=card…
               a.Dispatch!=null||a.Rest!=0||a.Clothes!=null||a.StoredMarks!=0||a.SoilMarks is <0 or >100||!double.IsFinite(a.Metres)||a.Metres<0||  // ↳ Verknüpft die Teilausdrücke mit !=
               !double.IsFinite(a.Work)||a.Work<0||!double.IsFinite(a.Alpha)||!a.At.Inside||!Map.Free(a.At))return false;  // ↳ Ergänzt die Bedingung a.Id!=10+card.Number||a.Name!=card.Name||a…
            if(!Enum.IsDefined(w.Kind)||!Euro.Valid(w.Rate)||w.Rate<1||w.Rate>RateCeiling||w.Since<1||w.Since>F.Day||  // ↳ Liefert false, falls !Enum.IsDefined(w.Kind)||!Euro.Valid(w…
               w.Raises is <0 or >40||w.Duties<0||w.Duties>=1<<StaffTools.Length||w.Mood is <0 or >100||  // ↳ Ergänzt die Bedingung !Enum.IsDefined(w.Kind)||!Euro.Valid(w…
               w.Content is <0 or >100||w.Sour is <0 or >3||w.Paid<0||w.Paid>F.Day||w.Seen<0||w.Seen>F.Day||  // ↳ Ergänzt die Bedingung !Enum.IsDefined(w.Kind)||!Euro.Valid(w…
               w.Holidays is <0 or >6||w.Sick<0||w.Sick>F.Day+3||!double.IsFinite(w.Busy)||w.Busy is <0 or >1440||  // ↳ Ergänzt die Bedingung !Enum.IsDefined(w.Kind)||!Euro.Valid(w…
               !double.IsFinite(w.Began)||w.Began is <0 or >1440)return false;  // ↳ Ergänzt die Bedingung !Enum.IsDefined(w.Kind)||!Euro.Valid(w…
            if(w.Skill.Count!=StaffFields.Length||!StaffFields.All(f=>w.Skill.TryGetValue(f,out int n)&&n is >=0 and <=5)||  // ↳ Liefert false, falls w.Skill.Count!=StaffFields…
               !w.Practice.All(e=>StaffFields.Contains(e.Key)&&e.Value is >=0 and <=PracticeCeiling)||  // ↳ Erfahrung je Fach liegt zwischen 0 und derselben Grenze, an der die Arbeit aufhört zu zählen.
               w.Focus!=null&&(!StaffFields.Contains(w.Focus)||Level(w,w.Focus)<3))return false;  // ↳ Verknüpft die Teilausdrücke mit &&
            if(w.Lead&&(w.Left||LeadBlock(w)!=""))return false;  // ↳ Liefert false, falls w.Lead&&(w.Left||LeadBlock(w)!="")
            if(w.Left){  // ↳ Führt den Zweig aus, wenn w.Left
                if(w.Gone<1||w.Gone>F.Day||w.Days!=0||w.Start!=0||w.Booked!=null||w.Off!=null||w.Wish!=0||w.Study!=null||  // ↳ Liefert false, falls w.Gone<1||w.Gone>F.Day||w.Days!=0||w…
                   w.OnDuty||a.Jobs.Count!=0||w.Load!=null||w.Wheel)return false;  // ↳ Ergänzt die Bedingung w.Gone<1||w.Gone>F.Day||w.Days!=0||w…
            }else if(w.Gone!=0||!ValidPlan(w.Kind,w.Days,w.Start))return false;  // ↳ Ende von Bedingung w.Left
            if(w.Booked is {} b&&(w.Kind!=Contract.Aushilfe||b.Day<F.Day||b.Day>F.Day+1||b.Start is <300 or >1200||b.Start%5!=0&&b.Day!=F.Day||  // ↳ Liefert false, falls w.Booked is {} b&&(w.Kind!=Contract…
               b.Minutes is <120 or >360||b.Minutes%30!=0||b.Start+b.Minutes>1320))return false;  // ↳ Ergänzt die Bedingung w.Booked is {} b&&(w.Kind!=Contract…
            if(w.Study is {} c&&(!StaffFields.Contains(c.Field)||c.Until<F.Day||c.Until>F.Day+3||Level(w,c.Field)>=5))return false;  // ↳ Liefert false, falls w.Study is {} c&&(!StaffFields.Contains…
            if(w.Wish!=0&&(w.Wish<=F.Day||w.Wish>F.Day+10||w.Kind==Contract.Aushilfe))return false;  // ↳ Liefert false, falls w.Wish!=0&&(w.Wish<=F.Day||w.Wish>F.Day…
            if(w.Off is {} off&&(off.Count is <1 or >6||off.Distinct().Count()!=off.Count||off.Any(d=>d<F.Day||d>F.Day+14)||w.Kind==Contract.Aushilfe))return false;  // ↳ Liefert false, falls w.Off is {} off&&(off.Count is <1 or…
            if(w.Until is <0 or >1320||w.From<0||w.From>w.Until)return false;  // ↳ Liefert false, falls w.Until is <0 or >1320||w.From<0||w…
            if(!w.OnDuty){  // ↳ Führt den Zweig aus, wenn !w.OnDuty
                if(w.From!=0||a.Jobs.Count!=0||w.Load!=null||w.Wheel||w.Way.Count!=0||a.Next!=null||a.Alpha!=0||a.Work!=0)return false;  // ↳ Liefert false, falls w.From!=0||a.Jobs.Count!=0||w.Load!…
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung !w.OnDuty
            if(w.Paid!=F.Day||w.Seen!=F.Day||!ValidShiftSize(w))return false;  // ↳ Die bezahlte Schicht darf höchstens einen zwingenden Hilfsweg vor der vollen Liste haben.
            if(a.Next is Cell p?!Map.Edge(a.At,p)||a.Alpha is <0 or >=1:a.Alpha!=0)return false;  // ↳ Liefert false, falls a.Next is Cell p?!Map.Edge(a.At,p)||a…
            if(a.Work!=0&&(a.Next!=null||a.Jobs.Count==0||a.Jobs[0].Goal!=a.At||a.Work>=Length(a.Jobs[0])))return false;  // ↳ Liefert false, falls a.Work!=0&&(a.Next!=null||a.Jobs.Count=…
            for(int index=0;index<a.Jobs.Count;index++){  // ↳ Nur die erste Position kann einen echten laufenden Heimweg enthalten.
                var j=a.Jobs[index];  // ↳ Auch zwei inhaltlich gleiche Rückwege anhand ihrer Position unterscheiden.
                if(j==null)return false;  // ↳ Fehlende Aufträge vor der Werkzeugprüfung zurückweisen.
                if(j.Tool=="fill"){if(j!=new TaskOrder("fill",Well.Door,Well.Id))return false;continue;}  // ↳ Führt den Zweig aus, wenn j.Tool=="fill"
                if(j.Tool=="deliver"){  // ↳ Die Ladung selbst wird weiter unten anhand ihrer einzelnen Chargen geprüft.
                    if(index!=0||w.Load is not {Count:>0}||j!=HomeRun())return false;  // ↳ Leere und vorweggenommene Rückfahrten dürfen keine Handelspraxis bringen.
                    continue;  // ↳ Ein nachfolgender Arbeitsauftrag bleibt auch während der Rückfahrt möglich.
                }  // ↳ Die Wiederaufnahme einer Altladung ohne bereits eingereihten Heimweg bleibt unverändert.
                if(!StaffTools.Contains(j.Tool)||By(j.Id) is not {Owner:0} site||  // ↳ Liefert false, falls !StaffTools.Contains(j.Tool)||By(j.Id)…
                   (j.CutBack?j.Tool!="harvest"||!Bloom.Game.PerennialHerb(j.K)||F.Find(j.Id)?.Crop!=j.K||  // ↳ Die übergebene Schnittkultur bleibt an dieses Beet gebunden.
                       j!=new TaskOrder("harvest",site.Door,site.Id,j.K){CutBack=true}:  // ↳ Kein anderer Zusatz ist beim Rückschnitt erlaubt.
                    j.Tool=="sow"?!Content.Crop(j.K)||!Planting.Valid(j.Density)||j.Line<0||  // ↳ Ergänzt die Bedingung !StaffTools.Contains(j.Tool)||By(j.Id) is…
                       j!=new TaskOrder("sow",site.Door,site.Id,j.K){Density=j.Density,Line=j.Line,SeedUnits=j.SeedUnits}:  // ↳ Verknüpft die Teilausdrücke mit !=
                       j with{WaterTarget=null,DoseLitres=null,WaterCap=null,NeedCap=null}!=new TaskOrder(j.Tool,site.Door,site.Id))||  // ↳ Eine übergebene Pflege kann ihre bestätigte Bedarfsgrenze behalten.
                   j.NeedCap!=null&&(!j.ValidNeedCap(F.Find(j.Id))||j.NeedCap>S.Water.LitresPerCan)||  // ↳ Höchstens eine Kanne je übernommener Einzelgabe.
                   j.WaterCap is int cap&&(j.Tool!="water"||!RuleBook.ValidCap(cap))||  // ↳ Kein anderes Werkzeug erhält ein Feld für Wasserverbrauch.
                   j.Tool!="water"&&(j.WaterTarget!=null||j.DoseLitres!=null)||j.WaterTarget is <0 or >=100||  // ↳ Verknüpft die Teilausdrücke mit &&
                   j.DoseLitres!=null&&(j.WaterTarget!=null||j.DoseLitres>S.Water.LitresPerCan||  // ↳ Pro Personalauftrag höchstens eine Kanne zulassen.
                       !Irrigation.ValidPour(j.DoseLitres,F.Find(j.Id))))return false;  // ↳ Die größere Einzeldosis setzt wie im Pflanzenrat ein großes Beet voraus.
                if(Player.Jobs.Any(own=>SameWork(own,j.Tool,j.Id)))return false;  // ↳ Prüft wie bei der Vergabe auch eigene Belegungen am Beet und Baum sowie dieselbe Arbeit am Stall.
                // One actor per bed or tree. At a stable each task has one actor.
                if(site.Kind=="coop"||CoopJob(j.Tool)){  // ↳ Führt den Zweig aus, wenn site.Kind=="coop"||CoopJob(j.Tool)
                    if(site.Kind!="coop"||!CoopJob(j.Tool)||Coop(j.Id)==null||!stalls.Add((j.Id,j.Tool)))return false;  // ↳ Liefert false, falls site.Kind!="coop"||!CoopJob(j.Tool…
                }else if(!sites.Add(j.Id)||(site.Kind=="apple"?j.Tool is not ("pick" or "roots")||Fruit(j.Id)==null:  // ↳ Ende von Bedingung site.Kind=="coop"||CoopJob(j…
                    !site.Grows||j.Tool is "pick" or "roots"||F.Find(j.Id)==null))return false;  // ↳ Verknüpft die Teilausdrücke mit ||
            }  // ↳ Ende von Schleife über a.Jobs
            if(a.Jobs.Any(j=>CanJob(j.Tool))&&++cans>1)return false;  // ↳ Liefert false, falls a.Jobs.Any(j=>CanJob(j.Tool))&&++cans>1
            if(w.Way.Count>0){  // ↳ Führt den Zweig aus, wenn w.Way.Count>0
                if(a.Jobs.Count==0||w.Way.Count>Cell.Count)return false;  // ↳ Liefert false, falls a.Jobs.Count==0||w.Way.Count>Cell.Count
                Cell at=a.Next??a.At;HashSet<Cell> seen=[at];  // ↳ Initialisiert at mit a.Next oder ersatzweise a.At
                foreach(var step in w.Way){  // ↳ Verarbeitet jedes step aus w.Way
                    if(!seen.Add(step)||!Map.Edge(at,step))return false;  // ↳ Liefert false, falls !seen.Add(step)||!Map.Edge(at,step)
                    at=step;  // ↳ Setzt at auf step
                }  // ↳ Ende von Schleife über w.Way
                if(at!=a.Jobs[0].Goal)return false;  // ↳ Liefert false, falls at!=a.Jobs[0].Goal
            }  // ↳ Ende von Bedingung w.Way.Count>0
            if(w.Load is {} load){  // ↳ Führt den Zweig aus, wenn w.Load is {} load
                if(load.Count is <1 or >BarrowLimit||LoadUnits(w)>StaffLimit(w))return false;  // ↳ Für jede Kiste gilt die Tragkraft der Person mit dem tatsächlich gebundenen Gerät.
                foreach(int id in load)  // ↳ Verarbeitet jedes id aus load
                    if(!carried.Add(id)||FindLot(id) is not {Store:0,HeldSince:0}||Carried(id))return false;  // ↳ Liefert false, falls !carried.Add(id)||FindLot(id) is not…
            }  // ↳ Ende von Bedingung w.Load is {} load
            if(w.Wheel&&(!HasBarrow||!MayWheel(w)||++wheels>1||w.Load==null&&!a.Jobs.Any(j=>LoadJob(j.Tool)||j.Tool=="deliver")))return false;  // ↳ Liefert false, falls w.Wheel&&(!HasBarrow||!MayWheel(w)||+…
        }  // ↳ Ende von Schleife über book.Crew
        return true;  // ↳ Liefert true
    }  // ↳ Ende von ValidStaff
}  // ↳ Ende von Valley
