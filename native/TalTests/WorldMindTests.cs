using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal
using static IntelligenceTests;  // ↳ Importiert IntelligenceTests
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Text;  // ↳ Importiert System.Text

internal static class WorldMindTests  // ↳ Definiert die Klasse WorldMindTests
{  // ↳ Beginn von WorldMindTests
    static Valley Garden(){  // ↳ Definiert Garden mit Rückgabetyp Valley
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        foreach(int x in new[]{0,2,4})Require(v.Order("hoe",new(x,0)).Ok,"Fläche");  // ↳ Verarbeitet jedes x aus new[]{0,2,4}
        Drain(v);  // ↳ Ruft Drain mit v auf
        foreach(var bed in v.F.Tiles)Require(v.Order("sow",v.By(bed.Id)!.At,"radish").Ok,"Aussaat");  // ↳ Verarbeitet jedes bed aus v.F.Tiles
        Drain(v);  // ↳ Ruft Drain mit v auf
        int n=3;  // ↳ Initialisiert n mit 3
        foreach(var t in v.F.Tiles){t.Soil.Moisture=n;n+=10;}  // ↳ Verarbeitet jedes t aus v.F.Tiles
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Garden
    static void Drain(Valley v){  // ↳ Definiert die Aktion Drain
        for(int i=0;i<12000&&v.Busy;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<12000&&v.Busy
        Require(!v.Busy,"Weg abgeschlossen");  // ↳ Prüft „Weg abgeschlossen“
    }  // ↳ Ende von Drain
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Reload liefert ValleyStore.Decode(ValleyStore.Encode(v))
    public static async Task Model(ModelEndpoint device){  // ↳ Definiert Model mit Rückgabetyp Task
        foreach(string action in new[]{"botany.route","dynamics.outing"}){  // ↳ Verarbeitet jedes action aus new[]{"botany.route","dynamics.outing"}
            var v=action=="botany.route"?Garden():Valley.Create(263);  // ↳ Initialisiert v mit je nach action=="botany.route" entweder Garden() oder Valley.Create(263…
            v.ConfigureMind(action.Split('.')[0],new(Assistance.Decision,Tier:ModelTier.Detailed));  // ↳ Ruft v.ConfigureMind auf
            var t=v.Brain.Prepare(new(action,0))!;  // ↳ Initialisiert t mit v.Brain.Prepare(new(action,0))!
            var timer=Stopwatch.StartNew();  // ↳ Initialisiert timer mit Stopwatch.StartNew()
            var answer=await v.Brain.AskLocal(t,device,new(.2,4096));  // ↳ Initialisiert answer mit await v.Brain.AskLocal(t,device,new(.2…
            Require(answer.FromModel&&v.Brain.ApplyAnswer(t,answer).Ok&&t.Selected==answer.Choice,"Modell "+action+" "+answer.Kind);  // ↳ Prüft answer.FromModel&&v.Brain…
            var status=v.Brain.Commit(t,t.Selected);  // ↳ Initialisiert status mit v.Brain.Commit(t,t.Selected)
            Require(status.Ok,status.Message);  // ↳ Prüft status.Ok
            v=Reload(v);Drain(v);  // ↳ Setzt v auf Reload(v)
            Require(action=="botany.route"?v.F.Tiles.Any(v.Game.Wet):v.DayPlan?.Focus==t.Selected,"Plan wirksam");  // ↳ Prüft „Plan wirksam“
            Console.WriteLine($"OK LOKALE PLANUNG · {device.Name} · {action} · {t.Pick!.Label} · {timer.Elapsed.TotalSeconds:0.00} s");  // ↳ Gibt $"OK LOKALE PLANUNG · {device… aus
        }  // ↳ Ende von Schleife über new[]{"botany.route"…
    }  // ↳ Ende von Model
    public static void Run(){  // ↳ Definiert die Aktion Run
        var v=Garden();  // ↳ Initialisiert v mit Garden()
        var farm=ValleyStore.Encode(v);  // ↳ Initialisiert farm mit ValleyStore.Encode(v)
        var ticket=v.Brain.Prepare(new("botany.route",0))!;  // ↳ Initialisiert ticket mit v.Brain.Prepare(new("botany.route",0))!
        Require(ticket.Available&&ticket.State.Options.Count>=2&&farm.SequenceEqual(ValleyStore.Encode(v)),"Wegvarianten ohne Änderung");  // ↳ Prüft „Wegvarianten ohne Änderung“
        Require(!v.Brain.Prepare(new("botany.route",3))!.Available,"Hofwissen geschützt");  // ↳ Prüft „Hofwissen geschützt“
        var water=v.S.Water.Well+v.S.Water.Can;  // ↳ Initialisiert water mit v.S.Water.Well+v.S.Water.Can
        var target=v.PlanMorning(v.MorningSettings);  // ↳ Initialisiert target mit v.PlanMorning(v.MorningSettings)
        Require(v.Brain.Commit(ticket,ticket.Selected).Ok&&!v.Brain.Commit(ticket,ticket.Selected).Ok,"Einmalige Pflege");  // ↳ Prüft „Einmalige Pflege“
        v=Reload(v);Drain(v);  // ↳ Setzt v auf Reload(v)
        Require(v.F.Tiles.All(v.Game.Wet)&&water-v.S.Water.Well-v.S.Water.Can==target.Water,"Wasser genau");  // ↳ Prüft „Wasser genau“
        Console.WriteLine($"OK PFLEGEPLAN · {ticket.State.Options.Count} Wege · {target.Metres:0.0} m · {target.Water:0.00} l · drei Beete, Aufträge, Laden und Verbrauch");  // ↳ Gibt $"OK PFLEGEPLAN · {ticket.State… aus
        v=Valley.Create(263);v.ConfigureMind("dynamics",new(Assistance.Autonomous));  // ↳ Setzt v auf Valley.Create(263)
        var rain=Reload(v);rain.F.Weather="rain";  // ↳ Initialisiert rain mit Reload(v)
        var bad=rain.Brain.Prepare(new("dynamics.outing",0))!;  // ↳ Initialisiert bad mit rain.Brain.Prepare(new("dynamics.outing",0…
        Require(bad.State.Options.Count==1&&bad.Selected=="shelter"&&!rain.Brain.Commit(bad,"garden").Ok,"Regen");  // ↳ Prüft „Regen“
        Require(rain.Brain.Commit(bad,bad.Selected).Ok&&Reload(rain).DayPlan?.Focus=="shelter","Schutz");  // ↳ Prüft „Schutz“
        v.F.Minutes=825;  // ↳ Setzt v.F.Minutes auf 825
        var outing=v.Brain.Prepare(new("dynamics.outing",0))!;  // ↳ Initialisiert outing mit v.Brain.Prepare(new("dynamics.outing",0))!
        Require(outing.State.Options.Count==4,"Sonnige Alternativen");  // ↳ Prüft „Sonnige Alternativen“
        Require(v.PlanVillage("garden").Ok&&!v.Brain.Commit(outing,outing.Selected).Ok,"Veralteter Plan");  // ↳ Prüft „Veralteter Plan“
        v.Advance(15);v=Reload(v);v.Advance(12);  // ↳ Rückt die Simulation um 15 vor
        int walks=v.S.People.Skip(2).Count(a=>v.Whereabouts(a)=="Am blühenden Wegrand");  // ↳ Initialisiert walks mit v.S.People.Skip(2).Count(a=>v.Whereabouts…
        Require(walks>0,"Spaziergang zum Wegrand");  // ↳ Prüft „Spaziergang zum Wegrand“
        Require(v.Finish().Ok&&v.DayPlan?.Day==2,"Neue Planung");  // ↳ Prüft „Neue Planung“
        v.ConfigureMind("dynamics",new(Assistance.Off));  // ↳ Ruft v.ConfigureMind auf
        Require(v.DayPlan==null,"Abschaltung");  // ↳ Prüft „Abschaltung“
        Console.WriteLine($"OK DORFPLAN · {walks} Spaziergänger, öffentliche Wege, Regen, gespeicherte Tageswahl, erneute Planung und Abschaltung");  // ↳ Gibt $"OK DORFPLAN · {walks}… aus
        Scale();  // ↳ Ruft Scale auf
    }  // ↳ Ende von Run
    sealed class Fixture(ActionSpec spec):IBloomAdapter  // ↳ Definiert die Klasse Fixture mit IBloomAdapter
    {  // ↳ Beginn von Fixture
        public ActionSpec Spec=>spec;  // ↳ Spec liefert spec
        public Snapshot Read(Valley world,Intention i)=>new($"Betrieb {i.Site}","",""+i.Actor,[new("inspect","Prüfen")],"inspect","","");  // ↳ Read liefert eine neue Instanz mit ($"Betrieb {i.Site}","",""+i.Actor,[new…
        public Result Check(Valley world,Intention i,OptionNote o)=>Result.Yes("geprüft");  // ↳ Check liefert Result.Yes("geprüft")
        public Result Execute(Valley world,Intention i,OptionNote o)=>Result.No("Nur Auskunft.");  // ↳ Execute liefert Result.No("Nur Auskunft.")
    }  // ↳ Ende von Fixture
    static void Scale(){  // ↳ Definiert die Aktion Scale
        var model=new NeighbourBid().Spec with{Right=Authority.Read};  // ↳ Initialisiert model mit eine Kopie von new NeighbourBid().Spec mit angepassten Werten
        foreach(var invalid in new[]{model with{Version=0},model with{Right=(Authority)42},model with{Validation=""},model with{Depends=["unknown"]}}){  // ↳ Verarbeitet jedes invalid aus new[]{model with{Version=0},model…
            bool rejected=false;try{new ActionDirectory().Register(new Fixture(invalid));}catch(InvalidDataException){rejected=true;}  // ↳ Initialisiert rejected mit false
            Require(rejected,"Unvollständige Metadaten");  // ↳ Prüft „Unvollständige Metadaten“
        }  // ↳ Ende von Schleife über new[]{model with{Version=0}…
        foreach(int n in new[]{10,1000,10000}){  // ↳ Verarbeitet jedes n aus new[]{10,1000,10000}
            var v=Valley.Create(263);var d=new ActionDirectory();  // ↳ Initialisiert v mit Valley.Create(263)
            var timer=Stopwatch.StartNew();  // ↳ Initialisiert timer mit Stopwatch.StartNew()
            var objects=new Dictionary<int,(Agent who,Site site)>();  // ↳ Initialisiert objects mit ein neues Objekt vom Typ Dictionary<int,(Agent who,Site site)>
            for(int i=0;i<n;i++){  // ↳ Wiederholt den Schritt, solange i<n
                string id="sample."+Letters(i);  // ↳ Initialisiert id mit "sample."+Letters(i)
                d.Register(new Fixture(model with{Id=id,Priority=i%10}));  // ↳ Ruft d.Register auf
                objects.Add(i,(new Agent{Id=i},new Site(i,"stand",new(i%20,0),0,0)));  // ↳ Ergänzt i in objects
            }  // ↳ Ende von Zählschleife
            var hub=new BloomHub(v,d.Seal());  // ↳ Initialisiert hub mit ein neues Objekt vom Typ BloomHub
            Require(d.Select("market",Pulse.Offer).Count()==8&&d.Count==n,"Begrenzter Ausschnitt");  // ↳ Prüft „Begrenzter Ausschnitt“
            for(int j=0;j<n;j++){  // ↳ Wiederholt den Schritt, solange j<n
                var (actor,site)=objects[j];  // ↳ Setzt var (actor,site) auf objects[j]
                var t=hub.Prepare(new("sample."+Letters(j),actor.Id,site.Id))!;  // ↳ Initialisiert t mit hub.Prepare(new("sample."+Letters(j),actor…
                Require(hub.Validate(t,t.Selected,false).Ok&&!hub.Commit(t,t.Selected).Ok,"Skalenprüfung");  // ↳ Prüft „Skalenprüfung“
            }  // ↳ Ende von Zählschleife
            Console.WriteLine($"OK KI-SKALA {n} · synthetische Adapter, Akteure und Betriebsobjekte · {timer.ElapsedMilliseconds} ms · 8 Einträge je Vorauswahl");  // ↳ Gibt $"OK KI-SKALA {n} · synthetische… aus
        }  // ↳ Ende von Schleife über new[]{10,1000,10000}
        static string Letters(int n){  // ↳ Definiert die lokale Funktion Letters
            var b=new StringBuilder();do{b.Append((char)('a'+n%26));n/=26;}while(n>0);return b.ToString();  // ↳ Initialisiert b mit ein neues Objekt vom Typ StringBuilder
        }  // ↳ Ende von Letters
    }  // ↳ Ende von Scale
}  // ↳ Ende von WorldMindTests
