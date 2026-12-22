using System.Collections.Frozen;  // ↳ Importiert System.Collections.Frozen
using System.Security.Cryptography;  // ↳ Importiert System.Security.Cryptography
using System.Text;  // ↳ Importiert System.Text
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum Assistance { Off, Classic, Analysis, Decision, Autonomous, Recommendation }  // ↳ Die fünf bisherigen gespeicherten Werte bleiben unverändert.
public enum ModelTier { Small, Balanced, Detailed }  // ↳ Definiert die Aufzählung ModelTier
public enum Authority { Read, Propose, Dispatch }  // ↳ Definiert die Aufzählung Authority
public enum Pulse { Open, Condition, Stock, Offer, Accepted, Delivered, Cancelled, Declined, NewDay }  // ↳ Definiert die Aufzählung Pulse
public sealed record ModulePolicy(Assistance Mode=Assistance.Classic,int Strength=2,int Interval=15,  // ↳ Definiert den Datensatz ModulePolicy
    ModelTier Tier=ModelTier.Balanced,Authority Permission=Authority.Dispatch)  // ↳ Übernimmt Tier vom Typ ModelTier
{  // ↳ Beginn von ModulePolicy
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public MarketLimits? Limits {get;init;}  // ↳ Ohne ausdrücklich gespeicherte Grenzen bleibt die bisherige Politik gültig.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public TourLimits? Tour {get;init;}  // ↳ Alte Höfe ohne Einschränkung beibehalten.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public CareRouteLimits? Care {get;init;}  // ↳ Eigene Wasser- und Zeitgrenze nur für die Wege der Tagesplanung.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool PricePlans {get;init;}  // ↳ Nur neue Anbaupläne der Nachbarn dürfen mit eigenem Preisziel starten.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool SalesSignals {get;init;}  // ↳ Nur auf Wunsch die bisherigen Abnahmen des jeweiligen Betriebs auswerten.
    internal bool ValidFor(string module)=>Valid()&&(module=="market"||Limits==null&&Mode!=Assistance.Recommendation)&&(module=="logistics"||Tour==null)&&  // ↳ Grenzen sind an den jeweiligen Bereich gebunden.
        (module=="world"||!PricePlans&&!SalesSignals)&&(module=="botany"||Care==null);  // ↳ Preiswahl und Pflegegrenzen sind an ihre jeweiligen Bereiche gebunden.
    public bool Valid()=>Enum.IsDefined(Mode)&&Strength is >=1 and <=3&&Interval is 5 or 15 or 60 or 180&&  // ↳ Valid liefert Enum.IsDefined(Mode)&&Strength is >=1 and…
        Enum.IsDefined(Tier)&&Enum.IsDefined(Permission)&&(Limits==null||Limits.Valid())&&(Tour==null||Tour.Valid())&&(Care==null||Care.Valid());  // ↳ Auch die Grenzen geladener Wege auf Gültigkeit prüfen.
    public bool CanRead=>Mode!=Assistance.Off;  // ↳ CanRead liefert Mode!=Assistance.Off
    public bool CanOrder=>Mode is Assistance.Classic or Assistance.Decision or Assistance.Autonomous&&Permission==Authority.Dispatch;  // ↳ Auch mit früherem Auftragsrecht bleibt eine Empfehlung unverbindlich.
}  // ↳ Ende von ModulePolicy
public sealed record BloomModule(string Id,int System,string Name,string Purpose,string Inputs,string Decision,string Boundary);  // ↳ Definiert den Datensatz BloomModule
public static class BloomDirectory  // ↳ Definiert die Klasse BloomDirectory
{  // ↳ Beginn von BloomDirectory
    public const int Protocol=1;  // ↳ Initialisiert Protocol mit 1
    public static readonly FrozenDictionary<string,BloomModule> Modules=Load();  // ↳ Initialisiert Modules mit Load()
    public static readonly BloomModule[] List=Modules.Values.OrderBy(x=>x.Name,StringComparer.Ordinal).ToArray();  // ↳ Initialisiert List mit ein Array aus Modules.Values.OrderBy(x=>x.Name…
    public static bool Key(string? id)=>id is {Length:>0 and <=64}&&id.All(c=>char.IsAsciiLetterLower(c)||char.IsAsciiDigit(c)||c is '.' or '_');  // ↳ Key liefert id is {Length:>0 and <=64}&&id.All(c=>char…
    static FrozenDictionary<string,BloomModule> Load(){  // ↳ Definiert Load mit Rückgabetyp FrozenDictionary<string,BloomModule>
        using var stream=typeof(BloomDirectory).Assembly.GetManifestResourceStream("BloomModules.psv");  // ↳ Initialisiert stream mit typeof(BloomDirectory).Assembly…
        using var file=new StreamReader(stream!);  // ↳ Initialisiert file mit ein neues Objekt vom Typ StreamReader
        Dictionary<string,BloomModule> map=[];  // ↳ Initialisiert map mit []
        while(file.ReadLine() is {} line){  // ↳ Wiederholt den Block, solange file.ReadLine() is {} line
            if(line.StartsWith('#')||line.Length==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls line.StartsWith('#')||line.Length==0
            string[] s=line.Split('|');  // ↳ Initialisiert s mit line.Split('|')
            if(s.Length!=7||!Key(s[0])||s.Any(string.IsNullOrWhiteSpace)||!int.TryParse(s[1],out int n)||n is <1 or >45||  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls s.Length!=7||!Key(s[0])||s.Any(string…
                !map.TryAdd(s[0],new(s[0],n,s[2],s[3],s[4],s[5],s[6])))  // ↳ Ergänzt die Bedingung s.Length!=7||!Key(s[0])||s.Any(string…
                throw new InvalidDataException("Fehler in BloomModules.psv bei "+s[0]);  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        }  // ↳ Ende von while-Schleife
        if(map.Values.Select(m=>m.System).Distinct().Count()!=45)throw new InvalidDataException("Lücke im Systemauftrag");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls map.Values.Select(m=>m.System).Distinct(…
        return map.ToFrozenDictionary();  // ↳ Liefert map.ToFrozenDictionary()
    }  // ↳ Ende von Load
}  // ↳ Ende von BloomDirectory

// An adapter is trusted game code. The text model receives only the selected facts and choice IDs.
public sealed record ActionSpec(string Id,string Module,Pulse Trigger,Authority Right,string Requirement,string Cost,  // ↳ Definiert den Datensatz ActionSpec
    string Benefit,string Risk,string Validation,IReadOnlyList<string> Depends,int Version=BloomDirectory.Protocol,int Priority=1)  // ↳ Übernimmt Benefit vom Typ string
{  // ↳ Beginn von ActionSpec
    // The task for a local model. Without one the general instruction applies.
    public string Brief {get;init;}="";  // ↳ Definiert die Eigenschaft Brief vom Typ string
    // A decision of the world for one day. It outlives the clock and binds to its own facts only.
    public bool Daily {get;init;}  // ↳ Definiert die Eigenschaft Daily vom Typ bool
    // The alternatives belong to the player, who may select any verified one. Offers of another party stay fixed.
    public bool Own {get;init;}  // ↳ Definiert die Eigenschaft Own vom Typ bool
}  // ↳ Ende von ActionSpec
public sealed record WorldEvent(Pulse Kind,int Actor,int Site,int Day,long Cause);  // ↳ Definiert den Datensatz WorldEvent
public sealed record Intention(string Action,int Actor,int Site=0,string Item="",int Grade=0,int Count=0,  // ↳ Definiert den Datensatz Intention
    decimal Ask=0,bool Helper=false,int Round=0,decimal Previous=0);  // ↳ Übernimmt Ask vom Typ decimal
public sealed record OptionNote(string Id,string Label,decimal Unit=0,decimal Total=0,double Minutes=0,double Metres=0)  // ↳ Definiert den Datensatz OptionNote
{  // ↳ Beginn von OptionNote
    // Stable category of an alternative for the decision memory. Empty means the id itself.
    public string Kind {get;init;}="";  // ↳ Kennzeichnet gleichartige Entscheidungen für das Gedächtnis
    public string? Reason {get;init;}  // ↳ Ordnet einer manuell gewählten Möglichkeit ihre eigene Begründung zu
    public string? Block {get;init;}  // ↳ Zeigt den bei der Prüfung ermittelten Sperrgrund vor der Bestätigung
}  // ↳ Ende von OptionNote
public sealed record Snapshot(string Condition,string Block,string Fingerprint,IReadOnlyList<OptionNote> Options,  // ↳ Definiert den Datensatz Snapshot
    string Native,string Reason,string Next)  // ↳ Übernimmt Native vom Typ string
{  // ↳ Beginn von Snapshot
    // Compact verified facts for a local model, without identifiers of people or lots.
    internal string? GardenFacts {get;init;}  // ↳ Definiert die Eigenschaft GardenFacts vom Typ string?
    // A daily decision that already stands. Native then names the current choice.
    internal bool Settled {get;init;}  // ↳ Definiert die Eigenschaft Settled vom Typ bool
    public static Snapshot Refuse(string reason,string next)=>new("",reason,"",[],"","",next);  // ↳ Refuse liefert eine neue Instanz mit ("",reason,"",[],"","",next)
}  // ↳ Ende von Snapshot
public interface IBloomAdapter  // ↳ Definiert die Schnittstelle IBloomAdapter
{  // ↳ Beginn von IBloomAdapter
    ActionSpec Spec {get;}  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
    Snapshot Read(Valley world,Intention intent);  // ↳ Definiert Read mit Rückgabetyp Snapshot
    Result Check(Valley world,Intention intent,OptionNote choice);  // ↳ Definiert Check mit Rückgabetyp Result
    Result Execute(Valley world,Intention intent,OptionNote choice);  // ↳ Definiert Execute mit Rückgabetyp Result
}  // ↳ Ende von IBloomAdapter

// Registration is a startup operation. Runtime lookup is proportional to the relevant module,
// not to every actor, object and capability in the world.
public sealed class ActionDirectory  // ↳ Definiert die Klasse ActionDirectory
{  // ↳ Beginn von ActionDirectory
    readonly Dictionary<string,IBloomAdapter> actions=[];  // ↳ Initialisiert actions mit []
    readonly Dictionary<(string,Pulse),List<ActionSpec>> events=[];  // ↳ Initialisiert events mit []
    readonly Dictionary<string,List<ActionSpec>> byModule=[];  // ↳ Initialisiert byModule mit []
    bool sealedRegistry;  // ↳ Legt sealedRegistry vom Typ bool an
    public int Count=>actions.Count;  // ↳ Count liefert actions.Count
    public void Register(IBloomAdapter adapter){  // ↳ Definiert die Aktion Register
        ArgumentNullException.ThrowIfNull(adapter);  // ↳ Ruft ThrowIfNull mit adapter auf
        if(sealedRegistry)throw new InvalidOperationException("Katalog bereits gebunden");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls sealedRegistry
        var s=adapter.Spec;  // ↳ Initialisiert s mit adapter.Spec
        if(!BloomDirectory.Key(s.Id)||!BloomDirectory.Modules.ContainsKey(s.Module)||!Enum.IsDefined(s.Trigger)||  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !BloomDirectory.Key(s.Id…
           s.Version!=BloomDirectory.Protocol||!Enum.IsDefined(s.Right)||s.Priority is <0 or >9||  // ↳ Verknüpft die Teilausdrücke mit !=
           new[]{s.Requirement,s.Cost,s.Benefit,s.Risk,s.Validation}.Any(string.IsNullOrWhiteSpace)||  // ↳ Ruft Any auf
           s.Depends is not {Count:<=32}||s.Depends.Any(d=>d==s.Module||!BloomDirectory.Modules.ContainsKey(d))||  // ↳ Ergänzt die Bedingung !BloomDirectory.Key(s.Id)||!BloomDirectory…
           s.Depends.Distinct().Count()!=s.Depends.Count||s.Brief is not {Length:<=320}||s.Brief.Any(char.IsControl)||  // ↳ Verknüpft die Teilausdrücke mit !=
           s.Daily&&(s.Right!=Authority.Dispatch||s.Trigger!=Pulse.NewDay||s.Own)||!actions.TryAdd(s.Id,adapter))  // ↳ Verknüpft die Teilausdrücke mit &&
            throw new InvalidDataException("Ungültige KI-Funktion "+s.Id);  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        if(!events.TryGetValue((s.Module,s.Trigger),out var entries))events[(s.Module,s.Trigger)]=entries=[];  // ↳ Setzt events[(s.Module,s.Trigger)] auf entries=[], falls !events.TryGetValue((s.Module,s.Trigger)…
        entries.Add(s);  // ↳ Ergänzt s in entries
        if(!byModule.TryGetValue(s.Module,out var group))byModule[s.Module]=group=[];  // ↳ Setzt byModule[s.Module] auf group=[], falls !byModule.TryGetValue(s.Module,out var…
        group.Add(s);  // ↳ Ergänzt s in group
    }  // ↳ Ende von Register
    public ActionDirectory Seal(){  // ↳ Definiert Seal mit Rückgabetyp ActionDirectory
        foreach(var list in events.Values)list.Sort((a,b)=>a.Priority!=b.Priority?b.Priority.CompareTo(a.Priority):string.CompareOrdinal(a.Id,b.Id));  // ↳ Verarbeitet jedes list aus events.Values
        Daily=actions.Values.Select(a=>a.Spec).Where(s=>s.Daily).OrderByDescending(s=>s.Priority)  // ↳ Setzt Daily auf ein Array aus actions.Values.Select(a=>a.Spec).Where(s…
            .ThenBy(s=>s.Id,StringComparer.Ordinal).ToArray();  // ↳ Ergänzt die Argumente von actions.Values.Select(a=>a…
        sealedRegistry=true;return this;  // ↳ Setzt sealedRegistry auf true
    }  // ↳ Ende von Seal
    // Decisions the world takes once per day, most important first.
    public IReadOnlyList<ActionSpec> Daily {get;private set;}=[];  // ↳ Definiert die Eigenschaft Daily vom Typ IReadOnlyList<ActionSpec>
    public IEnumerable<ActionSpec> Select(string module,Pulse cause,int max=8)=>events.TryGetValue((module,cause),out var e)?  // ↳ Select liefert je nach events.TryGetValue(… entweder e.Take(Math.Clamp… oder []
        e.Take(Math.Clamp(max,0,32)):[];  // ↳ Ruft e.Take mit Math.Clamp(max,0,32) auf
    public IReadOnlyList<ActionSpec> In(string module)=>byModule.TryGetValue(module,out var list)?list.AsReadOnly():(IReadOnlyList<ActionSpec>)[];  // ↳ In liefert je nach byModule.TryGetValue… entweder list.AsReadOnly() oder (IReadOnlyList<Ac…
    internal IBloomAdapter? Find(string id)=>actions.GetValueOrDefault(id);  // ↳ Find liefert actions.GetValueOrDefault(id)
    public static ActionDirectory Standard {get;}=Build();  // ↳ Definiert die Eigenschaft Standard vom Typ ActionDirectory
    static ActionDirectory Build(){  // ↳ Definiert Build mit Rückgabetyp ActionDirectory
        var catalog=new ActionDirectory();  // ↳ Initialisiert catalog mit ein neues Objekt vom Typ ActionDirectory
        catalog.Register(new NeighbourBid());  // ↳ Ruft catalog.Register mit new NeighbourBid() auf
        catalog.Register(new VillageDay());  // ↳ Ruft catalog.Register mit new VillageDay() auf
        catalog.Register(new CarePlanner());  // ↳ Ruft catalog.Register mit new CarePlanner() auf
        FieldAdvisor.Register(catalog);  // ↳ Ruft FieldAdvisor.Register mit catalog auf
        foreach(var adapter in new IBloomAdapter[]{new DemandPulse(),new NeighbourSeason(),new DispatchPlanner(),  // ↳ Verarbeitet jedes adapter aus new IBloomAdapter[]{new DemandPulse(),new…
            new SiteOutlook(),new Reconciliation(),new PlantTriage(),new SituationAdvice(),new MarketPulse(),new DirectorPulse(),new FriendChat()})catalog.Register(adapter);  // ↳ Die Börse im Tal (BP-066.11) ist die zweite Tagesentscheidung von Bloom Economy, die Spielleitung (BP-088.03) die von Bloom Dynamics, dazu die Gesprächszeile beim Plaudern (BP-058.15).
        return catalog.Seal();  // ↳ Liefert catalog.Seal()
    }  // ↳ Ende von Build
}  // ↳ Ende von ActionDirectory

public sealed class BloomTicket  // ↳ Definiert die Klasse BloomTicket
{  // ↳ Beginn von BloomTicket
    internal readonly BloomHub Owner;  // ↳ Legt Owner vom Typ BloomHub an
    internal readonly string Seal;  // ↳ Legt Seal vom Typ string an
    internal ComparedBids? Comparison;  // ↳ Nur das laufende Gespräch darf genau einen Preisvergleich öffnen.
    internal bool HandPicked;  // ↳ Die eigene Auswahl beendet die Übernahme später eintreffender Antworten.
    internal bool MarketAnswered;  // ↳ Eine bereits angezeigte Verhandlungswahl darf keine zweite Antwort ersetzen.
    internal bool DailyReview;  // ↳ Nur die tatsächlich ausgegebene Tagesrückfrage darf einen Kernentscheid abschließen
    public decimal? PriorUnit {get;internal set;}  // ↳ Nur ein geprüfter Rundenwechsel kennt das unmittelbar vorige Stückgebot.
    internal bool Consumed;  // ↳ Legt Consumed vom Typ bool an
    internal ReplyKind Source=ReplyKind.Native;  // ↳ Initialisiert Source mit ReplyKind.Native
    internal string Proposal;  // ↳ Legt Proposal vom Typ string an
    public Intention Ask {get;}  // ↳ Definiert die Eigenschaft Ask vom Typ Intention
    public Snapshot State {get;}  // ↳ Definiert die Eigenschaft State vom Typ Snapshot
    public long Code {get;}  // ↳ Definiert die Eigenschaft Code vom Typ long
    public string Selected {get;internal set;}  // ↳ Definiert die Eigenschaft Selected vom Typ string
    public OptionNote? Pick=>State.Options.FirstOrDefault(x=>x.Id==Selected);  // ↳ Pick liefert den ersten Treffer oder den Standardwert aus State.Options
    public ActionSpec Spec {get;}  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
    internal BloomTicket(BloomHub owner,string seal,Intention ask,Snapshot snapshot,long code,ActionSpec spec){  // ↳ Initialisiert eine Instanz von BloomTicket
        Owner=owner;Seal=seal;Ask=ask;State=snapshot;Code=code;Spec=spec;Selected=Proposal=snapshot.Native;  // ↳ Setzt Owner auf owner
    }  // ↳ Ende von BloomTicket
    public bool Available=>!Consumed&&State.Block.Length==0;  // ↳ Available liefert !Consumed&&State.Block.Length==0
}  // ↳ Ende von BloomTicket

// All financial and inventory effects remain in the existing world commands.
// The internal ticket never leaves this world or survives a reload.
public sealed partial class BloomHub  // ↳ Definiert die Klasse BloomHub
{  // ↳ Beginn von BloomHub
    readonly Valley world;  // ↳ Legt world vom Typ Valley an
    readonly ActionDirectory catalog;  // ↳ Legt catalog vom Typ ActionDirectory an
    long serial;  // ↳ Legt serial vom Typ long an
    readonly Dictionary<string,long> settledThrough=[];  // ↳ Je Aktionsart nur die letzte Grenze der bereits offenen Vorgänge halten.
    readonly HashSet<long> valid=[];  // ↳ Initialisiert valid mit []
    readonly Queue<long> recent=[];  // ↳ Initialisiert recent mit []
    readonly Queue<WorldEvent> news=[];  // ↳ Initialisiert news mit []
    readonly HashSet<(Pulse,int,int,long)> handled=[];  // ↳ Initialisiert handled mit []
    readonly Queue<(Pulse,int,int,long)> history=[];  // ↳ Initialisiert history mit []
    bool dispatching;  // ↳ Legt dispatching vom Typ bool an
    public long Change {get;private set;}  // ↳ Definiert die Eigenschaft Change vom Typ long
    internal Guid Session {get;}=Guid.NewGuid();  // ↳ Definiert die Eigenschaft Session vom Typ Guid
    public IReadOnlyList<WorldEvent> Events=>news.ToArray();  // ↳ Events liefert ein Array aus news
    public BloomHub(Valley world,ActionDirectory? registry=null){  // ↳ Initialisiert eine Instanz von BloomHub
        this.world=world;catalog=registry??ActionDirectory.Standard;  // ↳ Setzt this.world auf world
    }  // ↳ Ende von BloomHub
    internal void Publish(WorldEvent message){  // ↳ Definiert die Aktion Publish
        // One wave, no recursion. Follow-up suggestions are read-only until a fresh explicit request.
        if(dispatching)return;  // ↳ Beendet den Aufruf, falls dispatching
        var key=(message.Kind,message.Actor,message.Site,message.Cause);  // ↳ Initialisiert key mit (message.Kind,message.Actor,message.Site…
        if(!handled.Add(key))return;  // ↳ Beendet den Aufruf, falls !handled.Add(key)
        history.Enqueue(key);if(history.Count>128)handled.Remove(history.Dequeue());  // ↳ Ruft history.Enqueue mit key auf
        dispatching=true;  // ↳ Setzt dispatching auf true
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            Change++;  // ↳ Erhöht Change um eins
            news.Enqueue(message);if(news.Count>32)news.Dequeue();  // ↳ Ruft news.Enqueue mit message auf
            FieldAdvisor.React(world,message);  // ↳ Ruft FieldAdvisor.React auf
        }finally{dispatching=false;}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von Publish
    string Stamp(ActionSpec spec,Snapshot snapshot){  // ↳ Definiert Stamp mit Rückgabetyp string
        var s=world.S;  // ↳ Initialisiert s mit world.S
        // A daily decision is asked while the day goes on. Its adapter lists every fact that binds it.
        string raw=spec.Daily?  // ↳ Initialisiert raw mit je nach spec.Daily entweder FormattableString… oder FormattableString…
            FormattableString.Invariant($"{world.F.Day}/{s.Intelligence?.SettingsRevision??0}/{spec.Id}/{snapshot.Fingerprint}"):  // ↳ Ruft FormattableString.Invariant auf
            FormattableString.Invariant($"{world.F.Day}/{world.F.Minutes:R}/{world.Revision}/{Change}/{s.Intelligence?.Serial??0}/{s.Intelligence?.SettingsRevision??0}/{spec.Id}/{snapshot.Fingerprint}");  // ↳ Ruft FormattableString.Invariant auf
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));  // ↳ Liefert Convert.ToHexString(SHA256.HashData…
    }  // ↳ Ende von Stamp
    public BloomTicket? Prepare(Intention ask){  // ↳ Definiert Prepare mit Rückgabetyp BloomTicket?
        if(!BloomDirectory.Key(ask.Action)||catalog.Find(ask.Action) is not {} adapter)return null;  // ↳ Liefert null, falls !BloomDirectory.Key(ask.Action)||catalog…
        var spec=adapter.Spec;  // ↳ Initialisiert spec mit adapter.Spec
        var policy=world.Policy(spec.Module);  // ↳ Initialisiert policy mit world.Policy(spec.Module)
        var view=policy.CanRead?adapter.Read(world,ask):Snapshot.Refuse("Dieser Bereich ist ausgeschaltet.","Unter Bloom Intelligence den Bereich wieder einschalten.");  // ↳ Initialisiert view mit je nach policy.CanRead entweder adapter.Read… oder Snapshot.Refuse…
        if(view.Options.Count>16||view.Options.Any(x=>!BloomDirectory.Key(x.Id)||x.Kind!=""&&!BloomDirectory.Key(x.Kind))||  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls view.Options.Count>16||view.Options.Any…
            view.Options.Select(x=>x.Id).Distinct().Count()!=view.Options.Count||  // ↳ Verknüpft die Teilausdrücke mit !=
            view.Block==""&&view.Options.All(x=>x.Id!=view.Native))throw new InvalidDataException("Ungültige Aktionsauswahl "+spec.Id);  // ↳ Verknüpft die Teilausdrücke mit &&
        view=view with{Options=Array.AsReadOnly(view.Options.ToArray())};  // ↳ Setzt view auf eine Kopie von view mit angepassten Werten
        long code=++serial;  // ↳ Initialisiert code mit ++serial
        valid.Add(code);recent.Enqueue(code);if(recent.Count>128)valid.Remove(recent.Dequeue());  // ↳ Ergänzt code in valid
        return new(this,Stamp(spec,view),ask,view,code,spec);  // ↳ Liefert eine neue Instanz mit (this,Stamp(spec,view),ask,view,code,spec)
    }  // ↳ Ende von Prepare
    public Result Validate(BloomTicket ticket,string decision,bool confirm){  // ↳ Definiert Validate mit Rückgabetyp Result
        if(confirm&&ticket.Comparison!=null)return Result.No("Erst einen Haushalt wählen oder den Vergleich schließen.");  // ↳ Keine alte Zusage beim Mitbieten.
        if(ticket.Code<=settledThrough.GetValueOrDefault(ticket.Spec.Id))return Result.No("Die Auswahl wurde schon bestätigt. Bitte neu anfragen.");  // ↳ Auch bei unverändertem Vorschlag konkurrierende Bestätigungen sperren.
        if(ticket.Owner!=this||ticket.Consumed||!valid.Contains(ticket.Code))  // ↳ Liefert Result.No("Vorgang beendet oder fremder…, falls ticket.Owner!=this||ticket…
            return Result.No("Vorgang beendet oder fremder Hof. Bitte neu anfragen.");  // ↳ Liefert Result.No("Vorgang beendet oder fremder…
        if(ticket.State.Block!=""||!BloomDirectory.Key(decision)||ticket.State.Options.FirstOrDefault(x=>x.Id==decision) is not {} choice)  // ↳ Liefert Result.No("Das gehört nicht zum geprüften…, falls ticket.State.Block!=""||!BloomDirectory…
            return Result.No("Das gehört nicht zum geprüften Angebot.");  // ↳ Liefert Result.No("Das gehört nicht zum geprüften…
        var action=catalog.Find(ticket.Spec.Id)!;  // ↳ Initialisiert action mit catalog.Find(ticket.Spec.Id)!
        var policy=world.Policy(ticket.Spec.Module);  // ↳ Initialisiert policy mit world.Policy(ticket.Spec.Module)
        if(!policy.CanRead||confirm&&(action.Spec.Right==Authority.Read||!policy.CanOrder||policy.Permission<action.Spec.Right))  // ↳ Liefert Result.No("Nur Auskunft. Berechtigung und…, falls !policy.CanRead||confirm&&(action.Spec…
            return Result.No("Nur Auskunft. Berechtigung und Modus prüfen.");  // ↳ Liefert Result.No("Nur Auskunft. Berechtigung und…
        var now=action.Read(world,ticket.Ask);  // ↳ Initialisiert now mit action.Read(world,ticket.Ask)
        if(now.Block!=""||Stamp(ticket.Spec,now)!=ticket.Seal||!now.Options.Contains(choice))  // ↳ Liefert Result.No("Die Lage hat sich geändert.…, falls now.Block!=""||Stamp(ticket.Spec,now)!…
            return Result.No("Die Lage hat sich geändert. Bitte neu anfragen.");  // ↳ Liefert Result.No("Die Lage hat sich geändert.…
        if(confirm&&ticket.Spec.Id==NeighbourBid.Key&&MarketBlock(ticket,choice) is {} why)return Result.No(why);  // ↳ Den aktuellen Spielraum erst unmittelbar vor einer echten Zusage verbindlich prüfen.
        return action.Check(world,ticket.Ask,choice);  // ↳ Liefert action.Check(world,ticket.Ask,choice)
    }  // ↳ Ende von Validate
    public Result Commit(BloomTicket ticket,string decision){  // ↳ Definiert Commit mit Rückgabetyp Result
        if(dispatching||decision!=ticket.Selected)return Result.No("Nur der aktuelle Vorschlag ist freigegeben.");  // ↳ Liefert Result.No("Nur der aktuelle Vorschlag ist…, falls dispatching||decision!=ticket.Selected
        var status=Validate(ticket,decision,true);  // ↳ Initialisiert status mit Validate(ticket,decision,true)
        if(!status.Ok)return status;  // ↳ Liefert status, falls !status.Ok
        var choice=ticket.State.Options.First(a=>a.Id==decision);  // ↳ Initialisiert choice mit ticket.State.Options.First(a=>a.Id=…
        var result=catalog.Find(ticket.Spec.Id)!.Execute(world,ticket.Ask,choice);  // ↳ Initialisiert result mit catalog.Find(ticket.Spec.Id)!.Execute…
        if(result.Ok){  // ↳ Führt den Zweig aus, wenn result.Ok
            if(ticket.Spec.Id==NeighbourBid.Key&&ticket.PriorUnit is decimal prior&&world.S.Intelligence?.Pending is {} sale)  // ↳ Nur das bestätigte Gespräch besitzt jetzt einen laufenden Auftrag.
                world.S.Intelligence.Pending=sale with{PriorUnit=prior};  // ↳ Die Basis des Vergleichs mit der Lieferung speichern und niemals als Zahlung werten.
            ticket.Consumed=true;valid.Remove(ticket.Code);  // ↳ Setzt ticket.Consumed auf true
            settledThrough[ticket.Spec.Id]=serial;  // ↳ Nur bereits eröffnete Parallelvorgänge derselben Aktionsart abschließen.
            Record(ticket,choice);  // ↳ Ruft Record auf
        }  // ↳ Ende von Bedingung result.Ok
        return result;  // ↳ Liefert result
    }  // ↳ Ende von Commit
    // An own decision offers alternatives. The selection is checked like the proposal itself.
    public Result Choose(BloomTicket ticket,string decision){  // ↳ Definiert Choose mit Rückgabetyp Result
        if(!ticket.Spec.Own)return Result.No("Diese Auswahl trifft die Gegenseite.");  // ↳ Liefert Result.No("Diese Auswahl trifft die…, falls !ticket.Spec.Own
        var status=Validate(ticket,decision,false);  // ↳ Initialisiert status mit Validate(ticket,decision,false)
        if(!status.Ok)return status;  // ↳ Liefert status, falls !status.Ok
        ticket.Selected=decision;  // ↳ Setzt ticket.Selected auf decision
        ticket.HandPicked=true;  // ↳ Weitere Handwahl bleibt möglich, Modell und Rückfall dürfen sie nicht überschreiben.
        return status;  // ↳ Liefert status
    }  // ↳ Ende von Choose
}  // ↳ Ende von BloomHub
