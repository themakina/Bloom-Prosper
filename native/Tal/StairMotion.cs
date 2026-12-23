using Godot;  // ↳ Godot-Typen für Lage und Richtung der Figur.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Weg der Hofperson über die Treppe im Eigenheim (BP-021.31). Der Auftrag führt im Wegnetz nur bis zum Antritt im Erdgeschoss
// und trägt die Laufmeter hinauf (TaskOrder.Climb). Die Figur geht sie zu Beginn der Tätigkeit über die Stufen hinauf und am
// Ende wieder hinab, auf dem Weg des Kerns (HousePlan.ClimbRoute). Eine Treppe zählt so viele Meter wie im Kern, darum geht
// die Figur dort langsamer. Dazwischen steht oder sitzt sie am Stück oben. Lage und Höhe folgen allein dem Auftrag, ein
// geladener Spielstand zeigt sie also an derselben Stelle.

public partial class Person  // ↳ Ergänzt die Figur um den Weg über die Treppe.
{  // ↳ Beginn der Treppenbewegung.
    /// <summary>Lage auf dem Weg im Haus: Punkt in Hofmetern, Höhe des Bodens über dem Hausboden, Blickrichtung, ob die Figur geht, ihr Geschoss und die gegangenen Meter.</summary>
    internal readonly record struct StairPose(Vector3 Point,float Floor,Vector3 Heading,bool Moving,int Level,float Metres);  // ↳ Ergebnis von Stairway.
    float upstairs=float.NaN;  // ↳ Höhe des Bodens unter der Figur in der Welt, solange sie über dem Erdgeschoss ist, sonst keine.
    internal bool OnStairs {get;private set;}  // ↳ Die Figur geht im Haus gerade hinauf oder hinab.
    internal float StairMetres {get;private set;}  // ↳ Meter auf dem Weg im Haus für den Schrittwechsel.
    internal Vector3 StairHeading {get;private set;}  // ↳ Gehrichtung auf der Treppe.

    internal static StairPose? Stairway(Valley v,Agent a){  // ↳ Lage auf dem Weg im Haus nur aus Auftrag und Grundriss, null ohne Weg hinauf.
        if(a.Next!=null||a.Jobs.FirstOrDefault() is not {Climb:>0,Piece:>0} job||a.At!=job.Goal||a.Action!=job.Tool||  // ↳ Erst am Antritt und bei laufender Tätigkeit.
            v.OwnHouse is not {House:{} plan} home||job.Id!=home.Id||plan.Item(job.Piece) is not {} piece||plan.ClimbRoute(piece) is not {Count:>1} route)return null;  // ↳ Nur ein Stück oben im gebauten Haus.
        static Vector3 Centre(Cell c,float y)=>new(c.X+.5f,y,c.Z+.5f);  // ↳ Mitte einer Zelle in einer Höhe über dem Hausboden.
        var points=new List<(Vector3 At,float Cost)>{(Centre(route[0].Cell,route[0].Level*HouseCatalog.Storey),0)};float cost=0;  // ↳ Vom Antritt im Erdgeschoss aus.
        for(int i=1;i<route.Count;i++){  // ↳ Jeder Schritt des Wegs.
            var (l0,c0)=route[i-1];var (l1,c1)=route[i];  // ↳ Von hier nach dort.
            if(l1==l0){cost+=1;points.Add((Centre(c1,l1*HouseCatalog.Storey),cost));continue;}  // ↳ Ein Meter im selben Geschoss.
            if(plan.StairsOn(l0).FirstOrDefault(s=>s.Foot==c0&&s.Exit==c1) is not {} st)return null;  // ↳ Die Treppe dieses Sprungs, im gebauten Haus immer vorhanden.
            var treads=st.Treads().ToArray();int n=treads.Length+1;float floor=l0*HouseCatalog.Storey;  // ↳ Stufenzellen und Boden unten.
            for(int k=0;k<treads.Length;k++)points.Add((Centre(treads[k],floor+HouseCatalog.Storey*(k+1)/n),cost+st.Kind.Run*(k+1f)/n));  // ↳ Über die Mitten der Stufenzellen gleichmäßig hinauf.
            cost+=st.Kind.Run;points.Add((Centre(c1,l1*HouseCatalog.Storey),cost));  // ↳ Austritt oben, die Treppe kostet ihre Laufmeter.
        }  // ↳ Ende des Wegs.
        double up=Valley.ClimbSeconds(job),length=Valley.Length(job),work=a.Work;  // ↳ Zeit hinauf, ganze Dauer und Fortschritt.
        bool down=work>length-up,moving=work<up||down;  // ↳ Zu Beginn hinauf, am Ende hinab.
        float walked=moving?(float)Math.Clamp(down?(length-work)/up:work/up,0,1)*cost:cost;  // ↳ Weg vom Antritt nach den Laufmetern des Kerns.
        int seg=1;while(seg<points.Count-1&&points[seg].Cost<walked)seg++;  // ↳ Abschnitt, in dem die Figur gerade ist.
        var (p0,k0)=points[seg-1];var (p1,k1)=points[seg];float f=k1>k0?Math.Clamp((walked-k0)/(k1-k0),0,1):1;var at=p0.Lerp(p1,f);  // ↳ Punkt samt Höhe zwischen zwei Wegpunkten.
        float along=0,total=0;for(int i=1;i<points.Count;i++){float step=points[i-1].At.DistanceTo(points[i].At);total+=step;if(i<seg)along+=step;}along+=p0.DistanceTo(at);  // ↳ Gegangene und ganze Meter im Haus.
        var heading=down?p0-p1:p1-p0;heading.Y=0;  // ↳ Blick in Gehrichtung.
        return new(at with{Y=0},at.Y,heading,moving,Mathf.FloorToInt((at.Y+.5f)/HouseCatalog.Storey),down?2*total-along:along);  // ↳ Kurz vor dem oberen Boden gilt das obere Geschoss, die Meter wachsen auch hinab weiter.
    }  // ↳ Ende von Stairway

    bool StairStep(Valley v,Agent a,ref Vector3 at){  // ↳ Lage auf der Treppe und oben im Haus, setzt den Boden unter der Figur.
        upstairs=float.NaN;OnStairs=false;StairMetres=0;StairHeading=Vector3.Zero;  // ↳ Ohne Weg hinauf steht die Figur auf dem Gelände.
        if(Stairway(v,a) is not {} way)return false;  // ↳ Kein Auftrag oben.
        at=way.Point;OnStairs=way.Moving;StairMetres=way.Metres;StairHeading=way.Heading;  // ↳ Punkt, Gang, Meter und Richtung.
        if(!way.Moving)SeatStep(v,a,ref at);else seat=seatIn=seatApproach=seatHold=deck=deckHeight=seatLift=0;  // ↳ Oben setzt sich die Figur wie im Erdgeschoss, auf der Treppe nicht.
        if(way.Floor>.01f){var home=v.OwnHouse!;upstairs=(float)v.Elevation(home.X,home.Z)+way.Floor+.02f;deck=1;deckHeight=0;}  // ↳ Über dem Erdgeschoss trägt der Boden des Hauses, die Füße stehen eben darauf.
        return true;  // ↳ Lage gesetzt.
    }  // ↳ Ende von StairStep
}  // ↳ Ende der Treppenbewegung.
