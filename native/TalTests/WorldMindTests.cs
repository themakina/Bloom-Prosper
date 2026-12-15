using Bloom;
using Tal;
using static IntelligenceTests;
using System.Diagnostics;
using System.Text;

internal static class WorldMindTests
{
    static Valley Garden(){
        var v=Valley.Create(263);
        foreach(int x in new[]{0,2,4})Require(v.Order("hoe",new(x,0)).Ok,"Fläche");
        Drain(v);
        foreach(var bed in v.F.Tiles)Require(v.Order("sow",v.By(bed.Id)!.At,"radish").Ok,"Aussaat");
        Drain(v);
        int n=3;
        foreach(var t in v.F.Tiles){t.Soil.Moisture=n;n+=10;}
        return v;
    }
    static void Drain(Valley v){
        for(int i=0;i<12000&&v.Busy;i++)v.Advance(.05);
        Require(!v.Busy,"Weg abgeschlossen");
    }
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    public static async Task Model(ModelEndpoint device){
        foreach(string action in new[]{"botany.route","dynamics.outing"}){
            var v=action=="botany.route"?Garden():Valley.Create(263);
            v.ConfigureMind(action.Split('.')[0],new(Assistance.Decision,Tier:ModelTier.Detailed));
            var t=v.Brain.Prepare(new(action,0))!;
            var timer=Stopwatch.StartNew();
            var answer=await v.Brain.AskLocal(t,device,new(.2,4096));
            Require(answer.FromModel&&v.Brain.ApplyAnswer(t,answer).Ok&&t.Selected==answer.Choice,"Modell "+action+" "+answer.Kind);
            var status=v.Brain.Commit(t,t.Selected);
            Require(status.Ok,status.Message);
            v=Reload(v);Drain(v);
            Require(action=="botany.route"?v.F.Tiles.Any(v.Game.Wet):v.DayPlan?.Focus==t.Selected,"Plan wirksam");
            Console.WriteLine($"OK LOKALE PLANUNG · {device.Name} · {action} · {t.Pick!.Label} · {timer.Elapsed.TotalSeconds:0.00} s");
        }
    }
    public static void Run(){
        var v=Garden();
        var farm=ValleyStore.Encode(v);
        var ticket=v.Brain.Prepare(new("botany.route",0))!;
        Require(ticket.Available&&ticket.State.Options.Count>=2&&farm.SequenceEqual(ValleyStore.Encode(v)),"Wegvarianten ohne Änderung");
        Require(!v.Brain.Prepare(new("botany.route",3))!.Available,"Hofwissen geschützt");
        var water=v.S.Water.Well+v.S.Water.Can;
        var target=v.PlanMorning(v.MorningSettings);
        Require(v.Brain.Commit(ticket,ticket.Selected).Ok&&!v.Brain.Commit(ticket,ticket.Selected).Ok,"Einmalige Pflege");
        v=Reload(v);Drain(v);
        Require(v.F.Tiles.All(v.Game.Wet)&&water-v.S.Water.Well-v.S.Water.Can==target.Water,"Wasser genau");
        Console.WriteLine($"OK PFLEGEPLAN · {ticket.State.Options.Count} Wege · {target.Metres:0.0} m · {target.Water:0.00} l · drei Beete, Aufträge, Laden und Verbrauch");
        v=Valley.Create(263);v.ConfigureMind("dynamics",new(Assistance.Autonomous));
        var rain=Reload(v);rain.F.Weather="rain";
        var bad=rain.Brain.Prepare(new("dynamics.outing",0))!;
        Require(bad.State.Options.Count==1&&bad.Selected=="shelter"&&!rain.Brain.Commit(bad,"garden").Ok,"Regen");
        Require(rain.Brain.Commit(bad,bad.Selected).Ok&&Reload(rain).DayPlan?.Focus=="shelter","Schutz");
        v.F.Minutes=825;
        var outing=v.Brain.Prepare(new("dynamics.outing",0))!;
        Require(outing.State.Options.Count==4,"Sonnige Alternativen");
        Require(v.PlanVillage("garden").Ok&&!v.Brain.Commit(outing,outing.Selected).Ok,"Veralteter Plan");
        v.Advance(15);v=Reload(v);v.Advance(12);
        int walks=v.S.People.Skip(2).Count(a=>v.Whereabouts(a)=="Am blühenden Wegrand");
        Require(walks>0,"Spaziergang zum Wegrand");
        Require(v.Finish().Ok&&v.DayPlan?.Day==2,"Neue Planung");
        v.ConfigureMind("dynamics",new(Assistance.Off));
        Require(v.DayPlan==null,"Abschaltung");
        Console.WriteLine($"OK DORFPLAN · {walks} Spaziergänger, öffentliche Wege, Regen, gespeicherte Tageswahl, erneute Planung und Abschaltung");
        Scale();
    }
    sealed class Fixture(ActionSpec spec):IBloomAdapter
    {
        public ActionSpec Spec=>spec;
        public Snapshot Read(Valley world,Intention i)=>new($"Betrieb {i.Site}","",""+i.Actor,[new("inspect","Prüfen")],"inspect","","");
        public Result Check(Valley world,Intention i,OptionNote o)=>Result.Yes("geprüft");
        public Result Execute(Valley world,Intention i,OptionNote o)=>Result.No("Nur Auskunft.");
    }
    static void Scale(){
        var model=new NeighbourBid().Spec with{Right=Authority.Read};
        foreach(var invalid in new[]{model with{Version=0},model with{Right=(Authority)42},model with{Validation=""},model with{Depends=["unknown"]}}){
            bool rejected=false;try{new ActionDirectory().Register(new Fixture(invalid));}catch(InvalidDataException){rejected=true;}
            Require(rejected,"Unvollständige Metadaten");
        }
        foreach(int n in new[]{10,1000,10000}){
            var v=Valley.Create(263);var d=new ActionDirectory();
            var timer=Stopwatch.StartNew();
            var objects=new Dictionary<int,(Agent who,Site site)>();
            for(int i=0;i<n;i++){
                string id="sample."+Letters(i);
                d.Register(new Fixture(model with{Id=id,Priority=i%10}));
                objects.Add(i,(new Agent{Id=i},new Site(i,"stand",new(i%20,0),0,0)));
            }
            var hub=new BloomHub(v,d.Seal());
            Require(d.Select("market",Pulse.Offer).Count()==8&&d.Count==n,"Begrenzter Ausschnitt");
            for(int j=0;j<n;j++){
                var (actor,site)=objects[j];
                var t=hub.Prepare(new("sample."+Letters(j),actor.Id,site.Id))!;
                Require(hub.Validate(t,t.Selected,false).Ok&&!hub.Commit(t,t.Selected).Ok,"Skalenprüfung");
            }
            Console.WriteLine($"OK KI-SKALA {n} · synthetische Adapter, Akteure und Betriebsobjekte · {timer.ElapsedMilliseconds} ms · 8 Einträge je Vorauswahl");
        }
        static string Letters(int n){
            var b=new StringBuilder();do{b.Append((char)('a'+n%26));n/=26;}while(n>0);return b.ToString();
        }
    }
}
