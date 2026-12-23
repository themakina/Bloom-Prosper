using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Ein kleines Beet, etwa das runde erste Beet im Lernweg mit einem Meter Durchmesser, verschwand zum Teil hinter der Figur.
// Sie blieb nach dem Umgraben auf ihrer Zelle am oder im Beet stehen, gerade wenn dort die Aussaat als Nächstes kam. Ohne
// Auftrag tritt eine Figur jetzt hinter das Beet, von der Kamera aus gesehen, und schaut darauf. Dreht sich die Kamera so,
// dass sie davor gerät, geht sie am Rand nach hinten. Mit dem nächsten Auftrag oder Weg tritt sie zurück. Der Kern behält
// ihre Zelle, nur das Bild versetzt sie. Spielstand, Wege und Zeiten bleiben gleich (BP-136.07).
public partial class Person  // ↳ Ergänzt die Figur um den Schritt vom kleinen Beet.
{  // ↳ Beginn von Person
    internal const float BedClear=.35f,StepSpeed=1.4f;  // ↳ Abstand vom Rand der Erde in Metern, gut außerhalb der Einfassung, und Schritttempo in Metern je Sekunde.
    internal const double SmallBed=1.5;  // ↳ Beete bis zu dieser Fläche in Quadratmetern verdeckt eine stehende Figur merklich.
    Vector3 aside;  // ↳ Versatz im Bild. Er wächst und schwindet mit dem Schritt.
    Vector3? asideSpot;  // ↳ Gemerkter Stehplatz hinter dem Beet, solange die Figur ohne Auftrag daran steht.
    Cell asideCell;  // ↳ Zelle der Figur, zu der der gemerkte Platz gehört.
    internal Vector3 BedLook {get;private set;}  // ↳ Blick vom Stehplatz auf die Beetmitte, sonst null.
    internal Vector3 BedHeading {get;private set;}  // ↳ Schritt dieses Bilds. Solange er nicht null ist, geht die Figur und blickt in Schrittrichtung.
    // Ort der Figur im Bild. Nur eine stehende Figur ohne Auftrag an einem kleinen Beet mit Umriss tritt zur Seite.
    // hold hält sie an ihrer Zelle, etwa die Hofperson in der Ego-Ansicht, deren Augen die Kamera sind.
    internal Vector3 BesideSmallBed(Valley v,Agent a,Vector3 at,Vector3 eye,float dt,bool hold){  // ↳ Liefert den Ort im Bild.
        at.Y=0;Vector3 centre=default;float reach=0;  // ↳ Waagerecht rechnen, die Höhe setzt Place.
        var bed=hold||a.Next!=null||a.Jobs.Count>0?null:v.At(a.At) is {Kind:"bed",Form:{} form} site&&site.Area<=SmallBed&&Soil(form,out centre,out reach)?site:null;  // ↳ Kleines Beet mit Umriss an der Zelle der stehenden Figur.
        bool idle=bed!=null&&(at-centre).Length()<reach+BedClear;  // ↳ Die Figur steht darauf oder an seinem Rand.
        if(!idle||asideCell!=a.At)asideSpot=null;  // ↳ Ein Auftrag, ein Weg oder eine andere Zelle heben den gemerkten Platz auf.
        var away=(centre-eye) with{Y=0};  // ↳ Waagerechte Richtung von der Kamera zum Beet.
        // Der Platz bleibt, wenn die Kamera sich dreht. Erst wenn er vor das Beet gerät, geht die Figur am Rand nach hinten.
        if(idle&&(asideSpot==null||(asideSpot.Value-centre).Normalized().Dot(away.Normalized())<-.25f)){asideSpot=RimSpot(v,bed!,centre,reach,eye)??at;asideCell=a.At;}  // ↳ Ohne freien Platz bleibt sie stehen.
        var before=aside;  // ↳ Versatz des vorigen Bilds.
        var target=asideSpot??at;  // ↳ Stehplatz hinter dem Beet oder zurück zur Zelle.
        var rel=at+aside-centre;var goal=target-centre;  // ↳ Lage vor und nach dem Schritt, von der Beetmitte aus.
        if(hold)aside=Vector3.Zero;  // ↳ In der Ego-Ansicht sofort an der Zelle, die Kamera springt dabei ohnehin.
        else if(bed!=null&&rel.Length()>reach&&goal.Length()>reach){  // ↳ Außerhalb der Erde geht sie um das Beet herum statt hindurch.
            float step=StepSpeed*dt,turn=rel.SignedAngleTo(goal,Vector3.Up),angle=step/Math.Max(rel.Length(),.1f);  // ↳ Weg, Restwinkel und Winkel dieses Schritts.
            var direction=Mathf.Abs(turn)<=angle?goal.Normalized():rel.Normalized().Rotated(Vector3.Up,Mathf.Sign(turn)*angle);  // ↳ Am Rand entlang im Schritttempo.
            aside=centre+direction*Mathf.MoveToward(rel.Length(),goal.Length(),step)-at;  // ↳ Zugleich auf den Abstand des Stehplatzes.
        }  // ↳ Ende des Wegs am Rand
        else aside=aside.MoveToward(target-at,StepSpeed*dt);  // ↳ Aus der Mitte des Beets gerade hinaus und ebenso zurück, auch nach einem Auftrag.
        BedHeading=aside-before;  // ↳ Schritt dieses Bilds für Blick und Gangart.
        BedLook=idle&&aside.LengthSquared()>.04f?(centre-at-aside) with{Y=0}:Vector3.Zero;  // ↳ Am Stehplatz schaut die Figur auf die Mitte der Erde, auch wenn ihre Zelle daneben liegt.
        return at+aside;  // ↳ Ort aus dem Kern samt Versatz.
    }  // ↳ Ende von BesideSmallBed
    // Mitte der Erde und größter Abstand ihres Rands von der Mitte, in Metern.
    internal static bool Soil(BedOutline form,out Vector3 centre,out float reach){  // ↳ Liefert false ohne Umriss. Auch die Lernwegprobe misst damit.
        var middle=new Vector3(form.Centre.X,0,form.Centre.Y);centre=middle;  // ↳ Mitte des gezeichneten Umrisses.
        reach=form.Rim.Count==0?0:form.Rim.Max(p=>new Vector3(p.X,0,p.Y).DistanceTo(middle));  // ↳ Weitester Randpunkt.
        return reach>0;  // ↳ Ohne Rand kein Schritt.
    }  // ↳ Ende von Soil
    // Freier Platz hinter dem Beet, von der Kamera aus gesehen. Ist dort kein freier Boden, versucht sie die beiden Seiten.
    static Vector3? RimSpot(Valley v,Site bed,Vector3 centre,float reach,Vector3 eye){  // ↳ Liefert den Stehplatz oder null.
        var away=(centre-eye) with{Y=0};  // ↳ Waagerechte Richtung von der Kamera zum Beet.
        away=away.LengthSquared()<1e-4f?Vector3.Back:away.Normalized();  // ↳ Senkrecht von oben gilt eine feste Richtung.
        foreach(var side in new[]{away,away.Rotated(Vector3.Up,Mathf.Pi/2),away.Rotated(Vector3.Up,-Mathf.Pi/2)}){  // ↳ Hinter dem Beet, sonst rechts oder links davon.
            var spot=centre+side*(reach+BedClear);  // ↳ Stehplatz außerhalb der Einfassung.
            var cell=new Cell(Mathf.FloorToInt(spot.X),Mathf.FloorToInt(spot.Z));  // ↳ Zelle unter dem Stehplatz.
            if(v.Map.Free(cell)&&(v.At(cell) is not {} there||ReferenceEquals(there,bed)))return spot;  // ↳ Begehbarer Boden, auch auf hinzugekauftem Land, oder der Rand desselben Beets. Kein anderes Beet, kein Gebäude, kein Wasser.
        }  // ↳ Ende der Seiten
        return null;  // ↳ Ohne freien Platz bleibt die Figur stehen.
    }  // ↳ Ende von RimSpot
}  // ↳ Ende von Person
