using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Employees are figures of their own. They stand on the farm only while their shift runs.
// Everything shown is read from the core: place, step, load, watering can and barrow.
public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    readonly Dictionary<string,Person> crew=[];  // ↳ Initialisiert crew mit []
    // Read by the client probe.
    internal bool CrewShown(string key)=>crew.TryGetValue(key,out var figure)&&figure.Visible;  // ↳ CrewShown liefert crew.TryGetValue(key,out var figure…
    internal Person? CrewFigure(string key)=>crew.GetValueOrDefault(key);  // ↳ CrewFigure liefert crew.GetValueOrDefault(key)
    static IEnumerable<Agent> CrewBodies(Valley v)=>v.Crew.Where(w=>w.OnDuty).Select(w=>w.Body);  // ↳ CrewBodies liefert v.Crew.Where(w=>w.OnDuty).Select(w=>w.Body…
    // There is one watering can, so at most one figure pours at a time.
    static Worker? Pouring(Valley v)=>v.CanHolder is {OnDuty:true} w&&w.Body.Action=="water"&&w.Body.Jobs[0].Tool=="water"?w:null;  // ↳ Pouring liefert je nach v.CanHolder is… entweder w oder null

    void ShowCrew(Valley v,float dt,bool paused,Worker? pouring){  // ↳ Definiert die Aktion ShowCrew
        foreach(var figure in crew.Values)figure.Visible=false;  // ↳ Verarbeitet jedes figure aus crew.Values
        foreach(var w in v.Crew){  // ↳ Verarbeitet jedes w aus v.Crew
            if(!w.OnDuty)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !w.OnDuty
            if(!crew.TryGetValue(w.Key,out var person)){  // ↳ Führt den Zweig aus, wenn !crew.TryGetValue(w.Key,out var person)
                person=new Person{Name="Personal "+w.Key};AddChild(person);person.Build(w.Card.Male,w.Body.Id);  // ↳ Setzt person auf ein neues Objekt vom Typ Person
                crew[w.Key]=person;  // ↳ Setzt crew[w.Key] auf person
            }  // ↳ Ende von Bedingung !crew.TryGetValue(w.Key,out var…
            var a=w.Body;  // ↳ Initialisiert a mit w.Body
            person.Visible=true;  // ↳ Setzt person.Visible auf true
            person.Place(this,person.BesideSmallBed(v,a,person.WorkPosition(v,a),Eye.GlobalPosition,paused?0:dt,false));  // ↳ Ort aus dem Kern, ohne Auftrag auf einem kleinen Beet am Rand (BP-136.07).
            var job=a.Jobs.FirstOrDefault();  // ↳ Initialisiert job mit den ersten Treffer oder den Standardwert aus a.Jobs
            Vector3 direction=Vector3.Zero;  // ↳ Initialisiert direction mit Vector3.Zero
            if(a.Next is Cell next)direction=Grid(next)-person.Position;  // ↳ Setzt direction auf Grid(next)-person.Position, falls a.Next is Cell next
            else if(person.Fixture is {} tap)direction=tap-person.Position;  // ↳ Sonst gilt die Bedingung person.Fixture is {} tap
            else if(job!=null&&v.By(job.Id) is {} site)direction=Locate(site)-person.Position;  // ↳ Sonst gilt die Bedingung job!=null&&v.By(job.Id) is {} site
            else if(person.BedHeading.LengthSquared()>1e-8f)direction=person.BedHeading;  // ↳ Beim Schritt vom kleinen Beet blickt die Figur in Schrittrichtung (BP-136.07).
            else if(person.BedLook.LengthSquared()>.04f)direction=person.BedLook;  // ↳ Am Rand des kleinen Beets schaut die Figur auf seine Mitte (BP-136.07).
            person.Prepare(v,a,direction,dt,paused);  // ↳ Ruft person.Prepare auf
            string pose=a.Action=="roots"?"water":a.Action;  // ↳ Initialisiert pose mit je nach a.Action=="roots" entweder "water" oder a.Action
            if(pose=="idle"&&person.BedHeading.LengthSquared()>1e-8f)pose="walk";  // ↳ Den Schritt an den Rand des kleinen Beets geht die Figur (BP-136.07).
            int units=v.LoadUnits(w);  // ↳ Initialisiert units mit v.LoadUnits(w)
            bool gathering=job?.Tool=="harvest";  // ↳ Initialisiert gathering mit job?.Tool=="harvest"
            if(units>0||gathering){  // ↳ Führt den Zweig aus, wenn units>0||gathering
                if(pose=="walk")pose="carry";  // ↳ Setzt pose auf "carry", falls pose=="walk"
                if(pose=="idle")pose="holding";  // ↳ Setzt pose auf "holding", falls pose=="idle"
            }  // ↳ Ende von Bedingung units>0||gathering
            if(pose=="idle"&&job?.Tool=="deliver")pose="holding";  // ↳ Setzt pose auf "holding", falls pose=="idle"&&job?.Tool=="deliver"
            bool loaded=pose is "carry" or "deliver" or "holding";  // ↳ Initialisiert loaded mit pose is "carry" or "deliver" or "holding"
            bool pushing=w.Wheel&&(loaded||gathering);  // ↳ Initialisiert pushing mit w.Wheel&&(loaded||gathering)
            person.gatherAtBed=gathering&&pose=="harvest";  // ↳ Setzt person.gatherAtBed auf gathering&&pose=="harvest"
            person.Barrow(pushing,v.Map);  // ↳ Ruft person.Barrow auf
            if(units>0||gathering)person.MixedCargo(v,w.Load,pushing||Valley.StaffHand(w)>Valley.HandLimit);  // ↳ Ruft person.MixedCargo auf, falls units>0||gathering
            double length=job==null?0:Valley.Length(job);  // ↳ Initialisiert length mit je nach job==null entweder 0 oder Valley.Length(job…
            // The trough takes what the hens still need, exactly as for the owner.
            person.Dose=job==null?0:job.Tool=="hen_water"&&v.S.Flocks.Find(f=>f.Id==job.Id) is {} pen?Math.Min(v.S.Water.Can,pen.Need-pen.Water):  // ↳ Setzt person.Dose auf je nach job==null entweder 0 oder job.Tool=…
                Math.Min(v.S.Water.Can,v.WaterRequired(job));  // ↳ Ruft Math.Min auf
            bool carryCan=pose is "walk" or "idle"&&job?.Tool is "fill" or "water" or "roots" or "hen_water";  // ↳ Initialisiert carryCan mit pose is "walk" or "idle"&&job?.Tool is…
            if(carryCan)pose=pose=="walk"?"carry_can":"hold_can";  // ↳ Setzt pose auf je nach pose=="walk" entweder "carry_can" oder "hold_can", falls carryCan
            person.WaterMotion(v,job,carryCan);  // ↳ Ruft person.WaterMotion auf
            person.Pose(clock,(float)a.Metres,pose,length>0?(float)(a.Work/length):0,gathering?v.F.Find(job!.Id)?.Crop??"":job?.K??"");  // ↳ Ruft person.Pose auf
            person.PressGrass(windMap);  // ↳ Erst nach Ausweichdrehung, Beladung und Absenken den Reifenkontakt setzen
            if(w==pouring)ShowPour(person,job!.Id);  // ↳ Ruft ShowPour auf, falls w==pouring
        }  // ↳ Ende von Schleife über v.Crew
        // The wet patch of an employee soaks away even while the owner is indoors.
        if(pouring==null&&crew.Count>0&&!people[0].Visible)ShowPour(people[0],0);  // ↳ Ruft ShowPour auf, falls pouring==null&&crew.Count>0&&!people[0]…
    }  // ↳ Ende von ShowCrew
}  // ↳ Ende von WorldView
