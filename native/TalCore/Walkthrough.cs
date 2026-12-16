using Bloom;
namespace Tal;

public sealed record Explanation(string Tags,string Steps,string Risk,string First,string Second)
{
    public string Index {get;}=DiscoverySearch.Normalize(Tags+" "+Steps+" "+Risk);
    public static readonly IReadOnlyDictionary<string,Explanation> All=Read();
    static Dictionary<string,Explanation> Read(){
        using var stream=typeof(Explanation).Assembly.GetManifestResourceStream("Wegweiser.psv")!;
        using var file=new StreamReader(stream);
        Dictionary<string,Explanation> entries=[];
        while(file.ReadLine() is {} line){
            if(line.Trim().Length==0)continue;
            var a=line.Split('|');
            if(a.Length!=5||a.Any(string.IsNullOrWhiteSpace)||!Guidance.Key(a[0])||a[4].Split(',') is not [var first,var second]||
               first==second||!entries.TryAdd(a[0],new(a[1],a[2],a[3],first,second)))
                throw new InvalidDataException("Wegweiser · unvollständiges oder doppeltes Thema "+a[0]);
        }
        foreach(var (key,value) in entries)
            if(!entries.ContainsKey(value.First)||!entries.ContainsKey(value.Second))
                throw new InvalidDataException("Wegweiser · fehlender Querverweis bei "+key);
        return entries;
    }
}

public enum HelpLevel { Einsteiger,Standard,Experte,Individuell }
public sealed record LessonStep(string Topic,string Task,Func<Valley,bool> Met)
{
    internal string? Signal {get;init;}
}
public sealed record LessonRecord(decimal Initial=0,int Skipped=0,bool Recorded=false);
public sealed record Walkthrough(string Name,params LessonStep[] Steps);
public sealed record GuidanceOptions
{
    public HelpLevel Level {get;init;}=HelpLevel.Standard;
    public bool Tips {get;init;}=true;
    public bool Advice {get;init;}=true;
    public bool Prompt {get;init;}=true;
    public string Pinned {get;init;}="";
    public string Course {get;init;}="";
    public Dictionary<string,int> Steps {get;init;}=[];
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string,LessonRecord>? Records {get;init;}
    public LessonRecord Progress(string key)=>Records?.GetValueOrDefault(key)??new();
    public List<string> Read {get;init;}=[];
    public List<string> Stars {get;init;}=[];
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public ReadingList? Library {get;init;}
    [System.Text.Json.Serialization.JsonIgnore] public ReadingList Shelf=>Library??new();
    public bool Valid(){
        static bool Known(string key)=>key!=null&&Explanation.All.ContainsKey(key);
        static bool Topics(List<string> keys)=>keys is {Count:<=128}&&keys.All(Known)&&keys.Distinct().Count()==keys.Count;
        return (Library==null||Library.Valid())&&Enum.IsDefined(Level)&&Topics(Read)&&Topics(Stars)&&(Pinned==""||Known(Pinned))&&
            Steps!=null&&Steps.Count<=Valley.Courses.Count&&Steps.All(k=>Valley.Courses.TryGetValue(k.Key,out var c)&&k.Value>=0&&k.Value<=c.Steps.Length)&&
            (Course==""||Course!=null&&Steps.ContainsKey(Course))&&
            (Records==null||Records.Count<=Steps.Count&&Records.All(pair=>Steps.TryGetValue(pair.Key,out int stage)&&
                pair.Value is {Initial:>=0,Skipped:>=0} r&&r.Skipped<(1<<stage)&&
                (!r.Recorded||Valley.Courses[pair.Key].Steps.ElementAtOrDefault(stage)?.Signal!=null)));
    }
}

public sealed partial class Valley
{
    // Course progress is evidence, never authority to move, buy or consume.
    static LessonStep AfterAction(string topic,string task,string signal)=>
        new(topic,task,v=>v.HelpState.Progress(v.HelpState.Course).Recorded){Signal=signal};
    decimal InitialValue(string key)=>key switch{
        "pump_auto"=>S.Water.Pumped,
        "move"=>S.Flow?.Transfers??0,
        "first" or "morning"=>F.Stats.GetValueOrDefault("harvests"),
        "sale" or "start"=>F.Stats.GetValueOrDefault("revenue"),
        "tree"=>S.Retail?.Planted?.Values.Sum(i=>(decimal)i)??0,
        "build"=>S.Retail?.Built?.Values.Sum(i=>(decimal)i)??0,
        "research"=>Diary.Trials?.Serial??0,
        "flock"=>F.Stats.GetValueOrDefault("eggs"),
        "compost"=>Bin?.Made??0,
        "crew"=>S.Staff?.Tasks??0,
        _=>0
    };
    bool Increased(string key)=>InitialValue(key)>HelpState.Progress(key).Initial;
    internal void RecordStep(string signal){
        if(S.Guide?.Help is not {Course.Length:>0} h||Lesson?.Signal!=signal)return;
        var record=h.Progress(h.Course);
        if(!record.Recorded)ConfigureGuide(h with{Records=new(h.Records??[]){[h.Course]=record with{Recorded=true}}});
    }
    // A view lesson is satisfied only by the matching panel. It cannot certify simulation work.
    public bool VisitGuideView(string page){
        if(page is not ("rules" or "instalments" or "night" or "seed_demand" or "camera" or "turn" or "soil" or "cold" or "plans" or "history")||Lesson?.Signal!="view_"+page)return false;
        RecordStep("view_"+page);
        return CheckLesson();
    }
    public static readonly IReadOnlyDictionary<string,Walkthrough> Courses=new Dictionary<string,Walkthrough>{
        // Der Einstieg zählt vorhandene Beete und Vorräte mit. Nur der Erlös muss neu entstehen.
        ["start"]=new("Dein erster Verkauf",
            new("garden","Lege mit „Beete“ dein erstes Beet an.",v=>v.F.Tiles.Count>0||v.Harvested()),
            new("sow","Säe über „Saatgut“ auf dem freien Beet aus.",v=>v.F.Tiles.Any(t=>t.Crop!="")||v.Harvested()),
            new("water","Gieße die Saat mit „Gießen“.",v=>v.F.Tiles.Any(t=>t.Crop!=""&&(v.Game.Wet(t)||t.Ready||v.S.Water.Need(t)==0))||v.Harvested()),
            new("rest","Überbrücke die Nächte mit „Ausruhen“, bis das Beet reif ist.",v=>v.F.Tiles.Any(t=>t.Ready)||v.Harvested()),
            new("harvest","Ernte das reife Beet und warte, bis die Ware im Haus liegt.",v=>v.InHand==0&&v.S.Lots.Any(l=>v.Uncommitted(l)>0)||v.Selling||v.Increased("start")),
            new("sale","Öffne „Handel“ und bringe die Ware zum Markt.",v=>v.Selling||v.Increased("start")),
            new("sale","Warte auf die Übergabe, bis der Erlös in der Kasse steht.",v=>v.Increased("start"))),
        // Der zweite Abschnitt zählt vorhandene Beete, Einkäufe und Verkäufe mit. Auf einem laufenden Hof ist er sofort erfüllt.
        ["grow"]=new("Dein Hof wächst",
            new("garden","Lege mit „Beete“ weitere Beete an, bis es drei sind.",v=>v.F.Tiles.Count>=StarterBeds||v.Established),
            new("sow","Säe auf jedem freien Beet aus und gieße die Saat.",v=>v.Tended||v.Established),
            new("supplies","Kaufe über „Handel“ Saatgut nach und bezahle im Fachmarkt.",v=>v.PendingPurchase!=null||v.HasBought||v.Established),
            new("pickup","Hole den Einkauf ab, bis er am Haus abgeladen ist.",v=>v.HasBought||v.Established),
            new("sale","Ernte, verkaufe und säe neu, bis vier Stück verkauft sind.",v=>v.Established)),
        ["shop"]=new("Erster Einkauf",
            new("shopping_walk","Besuche den Markt und gehe zur Wagenstation.",v=>v.Hall.Indoors(v.Player.At)||v.Cart!=null||v.PendingPurchase is {InHall:true}),
            new("shopping_walk","Leihe an der Station einen Handkorb oder Wagen.",v=>v.Cart!=null||v.PendingPurchase is {InHall:true}),
            new("shopping_walk","Klicke ein Regal an und packe eine Ware ein.",v=>v.Cart?.Lines.Count>0||v.PendingPurchase is {InHall:true}),
            new("checkout","Gehe zur Kasse, prüfe die Summe und bezahle.",v=>v.PendingPurchase is {InHall:true}),
            new("pickup","Starte an der Ausgabe die Fahrt und warte aufs Verladen.",v=>v.PendingPurchase is {OnBoard:>0} or {Delivered:>0}||v.PendingPurchase==null&&v.S.Retail?.LastSlip!=null),
            new("pickup","Bringe den ganzen Einkauf ans Ziel. Restmenge abholen.",v=>v.PendingPurchase==null&&v.S.Retail?.LastSlip!=null)),
        ["first"]=new("Vom Beet zur Ernte",
            new("garden","Ziehe dein erstes Beet und bestätige den Arbeitsauftrag.",v=>v.F.Tiles.Count>0),
            new("sow","Wähle Saatgut und bestelle ein freies Beet.",v=>v.F.Tiles.Any(t=>t.Crop!="")),
            new("water","Versorge die Saat oder nutze den Regen.",v=>v.F.Tiles.Any(t=>t.Crop!=""&&(v.Game.Wet(t)||t.Ready||v.S.Water.Need(t)==0))),
            new("rest","Halte die Kultur über Nacht versorgt, bis sie reif ist.",v=>v.F.Tiles.Any(t=>t.Ready)),
            new("harvest","Ernte ein reifes Beet und prüfe den Bestand.",v=>v.Increased("first"))),
        ["sale"]=new("Verkauf im Dorf",
            new("stock","Lagere eine freie Charge ein.",v=>v.S.Lots.Any(l=>v.Uncommitted(l)>0)),
            new("sale","Wähle im Handel Ware und Käufer. Warte die Übergabe ab.",v=>v.Increased("sale"))),
        ["water"]=new("Wasser untersuchen",
            new("mixture","Öffne das Wasserbuch und aktiviere die Bilanz.",v=>v.S.Water.Quality!=null),
            AfterAction("mixture","Prüfe die Gebühr und nimm eine Wasserprobe.","water_sample")),
        ["build"]=new("Ein Gebäude selbst bauen",
            new("construction","Wähle Eigenbau und stecke den Grundriss ab.",v=>v.S.Sites.Any(b=>b.Kind=="yard")),
            new("construction","Liefere ein passendes Teil zum Bauplatz.",v=>v.S.Retail?.Works?.Values.Any(a=>a.Delivered.Values.Any(n=>n>0))==true),
            new("construction","Montiere die Teile bis zur Fertigstellung.",v=>v.Increased("build"))),
        ["staff"]=new("Unterstützung für den Markt",
            new("staff","Prüfe Miras Schichtpreis und buche nur bei Bedarf.",v=>v.Shift),
            new("staff","Lass Mira eine Marktfahrt übernehmen.",v=>v.S.Trips>0)),
        ["crew"]=new("Personal für Garten und Ernte",
            new("crew","Öffne „Mehr“ und „Personal“. Stelle unter „Bewerbungen“ jemanden ein.",v=>v.Crew.Any()),
            new("crew","Buche eine Schicht oder nutze den Dienstplan. Warte auf den Schichtbeginn.",v=>v.Crew.Any(w=>w.OnDuty)||v.Increased("crew")),
            new("crew","Lass eine Hofarbeit erledigen: selbstständig oder über „Aufgaben“.",v=>v.Increased("crew"))),
        ["kitchen"]=new("Für die Küche vorbereiten",
            new("kitchen","Richte eine Einkochküche mit Zugang ein.",v=>v.S.Sites.Any(b=>b.Owner==0&&b.Kind=="kitchen")),
            new("supplies","Besorge ein passendes leeres Glas.",v=>v.OwnsPack(true))),
        ["tree"]=new("Ein Apfelbaum für den Hof",
            new("supplies","Hole einen Apfeljungbaum am Markt ab.",v=>v.OwnsPack(false)),
            new("apple","Setze den Jungbaum aus dem Lager in den Garten.",v=>v.Increased("tree"))),
        ["round"]=new("Mehrere Regale in einem Gang",
            new("shopping_route","Speichere eine Liste mit mindestens zwei Artikeln.",v=>v.S.Retail?.List.Count>=2),
            new("shopping_walk","Leihe einen Wagen an der Station.",v=>v.Cart!=null),
            AfterAction("shopping_route","Öffne die Route und starte deinen Rundgang.","round_started"),
            new("checkout","Warte mit gefülltem Wagen an der Kasse.",v=>v.Cart?.Lines.Count>0&&v.Player.At==v.Hall.Checkout&&!v.Busy),
            new("checkout","Prüfe die Summe und bezahle am Schalter.",v=>v.PendingPurchase is {InHall:true}),
            new("pickup","Transportiere die Ware bis zur letzten Entladung.",v=>v.PendingPurchase==null&&v.S.Retail?.LastSlip!=null)),
        ["supply"]=new("Saatgut vom Markt ins Beet",
            AfterAction("seed_plan","Prüfe im Saatmenü Bedarf und Packungsgrößen.","view_seed_demand"),
            new("garden","Bereite ein leeres Beet vor.",v=>v.F.Tiles.Any(t=>t.Crop=="")),
            new("seed_plan","Nutze den Vorrat oder besorge eine freie Portion.",v=>v.F.Seeds.Any(p=>p.Value>0&&Content.Crop(p.Key)&&v.FreeSeed(p.Key)>0)),
            AfterAction("sow","Wähle die Kultur und säe auf dem Beet aus.","sow")),
        ["finance"]=new("Kosten prüfen, ohne Kredit",
            AfterAction("bank","Öffne die Hofkasse und sieh dir die Kreditregeln an.","view_rules"),
            AfterAction("bank","Vergleiche im Ratenplan die Rückzahlung.","view_instalments"),
            AfterAction("bank","Prüfe im Hofbuch unter „Heute Nacht“ die Kosten.","view_night")),
        ["research"]=new("Zwei Beete vergleichen",
            new("sow","Bestelle zwei Beete mit der gleichen Kultur.",v=>v.CanStudy()),
            new("trial","Wähle die Beete und beginne einen Vergleich.",v=>v.Increased("research")),
            new("harvest","Ernte beide Versuchsbeete und vergleiche sie.",v=>v.Diary.Trials?.Runs.Any(t=>t.Completed&&t.Number>v.HelpState.Progress("research").Initial)==true)),
        ["flock"]=new("Vom Hühnerstall zum Ei",
            new("coop","Richte einen eigenen Hühnerstall ein.",v=>v.S.Flocks.Count>0),
            new("coop","Nimm im Stall eine Henne auf.",v=>v.S.Flocks.Any(f=>f.Birds.Any(b=>!b.Male))),
            new("coop","Versorge die Henne mit Futter und Wasser.",v=>v.S.Flocks.Any(f=>f.Birds.Any(b=>!b.Male)&&f.Feed>=f.Need&&f.Water>=f.Need)),
            new("coop","Hole frisch gelegte Eier am Stall ab.",v=>v.Increased("flock"))),
        ["compost"]=new("Reste für den Garten nutzen",
            new("recycle","Stelle eine Sammelbox am Haus auf.",v=>v.Bin!=null),
            new("recycle","Sammle genug Reste und mische den Ansatz.",v=>v.Bin?.Running==true),
            new("recycle","Siebe den reifen Kompost am Haus.",v=>v.Increased("compost")),
            AfterAction("feed","Bringe den Kompost auf einem Beet aus.","feed")),
        ["preserve"]=new("Ein Glas aus eigener Ernte",
            new("kitchen","Richte eine Einkochküche ein.",v=>v.S.Workshops.Count>0),
            AfterAction("kitchen","Prüfe Zutaten und Gebinde. Koche ein Rezept ein.","cook"),
            new("kitchen","Lasse das Glas in der Küche fertig werden.",v=>v.S.Workshops.Any(w=>w.Ready.Count!=0)),
            AfterAction("kitchen","Hole das fertige Glas aus der Küche ab.","jar")),
        ["lake"]=new("Angeln am Dorfsee",
            new("lake","Rüste dich mit einer Angel am Dorfsee aus.",v=>v.S.Fishery?.Rod==true),
            AfterAction("lake","Prüfe Bestand und Erlaubnis. Fange einen Fisch.","fish_catch")),
        ["morning"]=new("Morgenrunde bis zum Verkauf",
            new("sow","Bestelle mindestens ein Beet mit Saatgut.",v=>v.F.Tiles.Any(t=>t.Crop!="")),
            AfterAction("morning","Prüfe die Morgenrunde und starte sie bei Pflegebedarf oder Reife.","morning"),
            new("rest","Warte auf die Reife. Gieße vor dem Ausruhen nach Bedarf.",v=>v.F.Tiles.Any(t=>t.Ready)||v.Increased("morning")),
            new("morning","Ernte und warte, bis die Ware ins Haus gelangt.",v=>v.Increased("morning")&&v.InHand==0),
            AfterAction("sale","Vergleiche die Absatzwege und übergib eine Ladung.","sell")),
        ["orientation"]=new("Blick über den Hof",
            AfterAction("camera","Ändere den Abstand mit Mausrad oder Zoomtasten.","view_camera"),
            AfterAction("camera","Drehe die Ansicht mit den Kameratasten.","view_turn")),
        ["pump_auto"]=new("Bewässerung automatisieren",
            new("pump","Errichte eine eigene Regenstation.",v=>v.Pump!=null),
            new("pump","Prüfe Radius und Limit. Aktiviere die Automatik.",v=>v.CurrentStation() is {Auto:true}),
            new("pump","Warte auf Wasserbedarf und die erste Abgabe.",v=>v.CurrentStation() is {Auto:true}&&v.Increased("pump_auto"))),
        ["move"]=new("Waren umlagern",
            new("shed","Baue einen eigenen Schuppen als Lagerort.",v=>v.S.Sites.Any(b=>b.Owner==0&&b.Kind=="shed")),
            new("cool","Baue im Schuppen eine Kühlzelle ein.",v=>v.S.Sites.Any(b=>b.Owner==0&&b.Kind=="shed"&&v.Cold(b.Id)!=null)),
            new("routes","Liefere freie Kühlware vom Haus in die Kühlzelle.",v=>v.Increased("move")),
            AfterAction("plans","Sieh dir die Vorlagen unter „Pläne“ an.","view_plans")),
        ["dusk"]=new("Frische und Kosten",
            AfterAction("cool","Öffne die Kühltechnik und prüfe die Lagerorte.","view_cold"),
            AfterAction("night","Vergleiche Verlust und Kosten für heute Nacht.","view_night"),
            AfterAction("history","Öffne den Zeitvergleich im Hofbuch.","view_history")),
        ["breed"]=new("Eine eigene Sorte züchten",
            new("seed","Lass reife Erbsen oder Bohnen zwei Nächte stehen und nimm die Saat.",v=>v.BreedingRecord().Lines>0),
            new("breeding","Wähle in der Saatgutbank eine eigene Linie für die Aussaat.",v=>v.SeedLines().Any(l=>l.Sown>0||v.ChosenSeed(l.Crop)==l.Id)),
            new("sow","Säe die gewählte Linie auf ein freies Beet.",v=>v.SeedLines().Any(l=>l.Sown>0)),
            new("breeding","Bestäube am Blühtag ein Mutterbeet mit dem Pollen einer zweiten Linie.",v=>v.BreedingRecord().Crosses>0),
            new("breeding","Lies aus, bis eine Linie 80 % Stabilität hat, und gib ihr einen Namen.",v=>v.BreedingRecord().Named>0))
    };
    bool Harvested()=>InHand>0||S.Lots.Count>0||Selling||Increased("start");
    bool OwnsPack(bool glass)=>(glass?Library.Packaging:Library.Varieties).Keys.Any(k=>InStore(k)>0);
    GuidanceOptions? readingDraft;
    public GuidanceOptions HelpState=>readingDraft??S.Guide?.Help??DefaultHelp;
    static readonly GuidanceOptions DefaultHelp=new();
    public void ConfigureGuide(GuidanceOptions settings){
        if(!settings.Valid())throw new ArgumentException("Unbekannte Lektion oder Einstellung.");
        readingDraft=null;
        (S.Guide??=new()).Help=settings with{Library=settings.Library?.Copy(),Read=[..settings.Read],Stars=[..settings.Stars],Steps=new(settings.Steps),Records=settings.Records==null?null:new(settings.Records)};
    }
    public void StudyTopic(string key,bool favourite=false){
        if(!Explanation.All.ContainsKey(key))return;
        var state=HelpState;
        List<string> keys=[..(favourite?state.Stars:state.Read)];
        if(!keys.Remove(key)||!favourite)keys.Insert(0,key);
        ConfigureGuide(favourite?state with{Stars=keys}:state with{Read=keys});
    }
    public void StudyCourse(string key,bool restart=false){
        if(key!=""&&!Courses.ContainsKey(key))return;
        var progress=new Dictionary<string,int>(HelpState.Steps);
        var records=HelpState.Records;
        if(key!=""&&(restart||!progress.ContainsKey(key))){
            progress[key]=0;
            records=new(records??[]){[key]=new(InitialValue(key))};
        }
        ConfigureGuide(HelpState with{Steps=progress,Course=key,Records=records});
    }
    public LessonStep? Lesson{
        get{
            var h=HelpState;
            if(h.Course=="")return null;
            return Courses[h.Course].Steps.ElementAtOrDefault(h.Steps[h.Course]);
        }
    }
    public bool CheckLesson()=>AdvanceLesson(false);
    public bool SkipLesson()=>AdvanceLesson(true);
    bool AdvanceLesson(bool skip){
        var h=HelpState;
        if(Lesson is not {} task||(!skip&&!task.Met(this)))return false;
        int n=h.Steps[h.Course];
        var r=h.Progress(h.Course);
        var record=r with{Recorded=false,Skipped=skip?r.Skipped|(1<<n):r.Skipped};
        ConfigureGuide(h with{Steps=new(h.Steps){[h.Course]=n+1},Records=new(h.Records??[]){[h.Course]=record}});
        return true;
    }
}
