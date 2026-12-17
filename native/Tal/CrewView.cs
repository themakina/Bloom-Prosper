using Bloom;
using Godot;
namespace Tal;

// Employees are figures of their own. They stand on the farm only while their shift runs.
// Everything shown is read from the core: place, step, load, watering can and barrow.
public partial class WorldView
{
    readonly Dictionary<string,Person> crew=[];
    // Read by the client probe.
    internal bool CrewShown(string key)=>crew.TryGetValue(key,out var figure)&&figure.Visible;
    internal Person? CrewFigure(string key)=>crew.GetValueOrDefault(key);
    static IEnumerable<Agent> CrewBodies(Valley v)=>v.Crew.Where(w=>w.OnDuty).Select(w=>w.Body);
    // There is one watering can, so at most one figure pours at a time.
    static Worker? Pouring(Valley v)=>v.CanHolder is {OnDuty:true} w&&w.Body.Action=="water"&&w.Body.Jobs[0].Tool=="water"?w:null;

    void ShowCrew(Valley v,float dt,bool paused,Worker? pouring){
        foreach(var figure in crew.Values)figure.Visible=false;
        foreach(var w in v.Crew){
            if(!w.OnDuty)continue;
            if(!crew.TryGetValue(w.Key,out var person)){
                person=new Person{Name="Personal "+w.Key};AddChild(person);person.Build(w.Card.Male,w.Body.Id);
                crew[w.Key]=person;
            }
            var a=w.Body;
            person.Visible=true;
            person.Place(this,person.WorkPosition(v,a));
            var job=a.Jobs.FirstOrDefault();
            Vector3 direction=Vector3.Zero;
            if(a.Next is Cell next)direction=Grid(next)-person.Position;
            else if(person.Fixture is {} tap)direction=tap-person.Position;
            else if(job!=null&&v.By(job.Id) is {} site)direction=Locate(site)-person.Position;
            person.Prepare(v,a,direction,dt,paused);
            string pose=a.Action=="roots"?"water":a.Action;
            int units=v.LoadUnits(w);
            bool gathering=job?.Tool=="harvest";
            if(units>0||gathering){
                if(pose=="walk")pose="carry";
                if(pose=="idle")pose="holding";
            }
            if(pose=="idle"&&job?.Tool=="deliver")pose="holding";
            bool loaded=pose is "carry" or "deliver" or "holding";
            bool pushing=w.Wheel&&(loaded||gathering);
            person.gatherAtBed=gathering&&pose=="harvest";
            windMap.Touch(person.Position,.83f);
            if(pushing)windMap.Touch(person.Position+person.Basis.Z*.86f,1);
            person.Barrow(pushing,v.Map);
            if(units>0||gathering)person.MixedCargo(v,w.Load,pushing||Valley.StaffHand(w)>Valley.HandLimit);
            double length=job==null?0:Valley.Length(job);
            // The trough takes what the hens still need, exactly as for the owner.
            person.Dose=job==null?0:job.Tool=="hen_water"&&v.S.Flocks.Find(f=>f.Id==job.Id) is {} pen?Math.Min(v.S.Water.Can,pen.Need-pen.Water):
                Math.Min(v.S.Water.Can,v.WaterRequired(job));
            bool carryCan=pose is "walk" or "idle"&&job?.Tool is "fill" or "water" or "roots" or "hen_water";
            if(carryCan)pose=pose=="walk"?"carry_can":"hold_can";
            person.WaterMotion(v,job,carryCan);
            person.Pose(clock,(float)a.Metres,pose,length>0?(float)(a.Work/length):0,gathering?v.F.Find(job!.Id)?.Crop??"":job?.K??"");
            if(w==pouring)ShowPour(person,job!.Id);
        }
        // The wet patch of an employee soaks away even while the owner is indoors.
        if(pouring==null&&crew.Count>0&&!people[0].Visible)ShowPour(people[0],0);
    }
}
