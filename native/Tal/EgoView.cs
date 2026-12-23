using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Ego-Ansicht (BP-100.03): Die Kamera sitzt im Kopf der Hofperson. Gehen läuft über den Gehbefehl des Kerns,
// Handgriffe, Fenster und Klicks auf Objekte bleiben dieselben wie in der Hofansicht.
public partial class WorldView  // ↳ Ergänzt die Hofansicht um die Ego-Ansicht
{  // ↳ Beginn von WorldView
    internal bool Ego {get;private set;}  // ↳ Zeigt, ob die Kamera gerade aus den Augen der Hofperson blickt.
    internal float EgoPitch;  // ↳ Blickneigung in der Ego-Ansicht im Bogenmaß, positiv nach oben.
    internal string EgoNote="";  // ↳ Letzte Ablehnung des Gehbefehls, etwa bei laufender Arbeit.
    internal Cell? EgoGoal {get;private set;}  // ↳ Zuletzt gesetztes Schrittziel in Blickrichtung.
    float? distanceBeforeEgo,pitchBeforeEgo,fovBeforeEgo;  // ↳ Abstand, Neigung und Bildwinkel der Hofansicht vor dem Wechsel.
    float egoWait;  // ↳ Restzeit bis zum nächsten Schrittbefehl, damit gehaltene Tasten nicht jedes Bild neu planen.
    string egoRefused="";  // ↳ Zuletzt gemeldete Ablehnung, damit eine gehaltene Taste den Grund nur einmal nennt.
    Cell? egoSet;  // ↳ Letztes selbst gesetztes Schrittziel, auch das Halteziel beim Loslassen.
    float egoHold;  // ↳ Sekunden, in denen der Blick nach eigenem Drehen nicht nachgeführt wird.
    const float EgoReach=1.8f,EgoFov=68f,EgoLimit=1.25f;  // ↳ Schrittweite vor der Person, Bildwinkel und größte Blickneigung.
    const float EgoSlide=.34f;  // ↳ Ab etwa 20 Grad schräg zur Kante gleitet die Person an ihr entlang (BP-100.06).

    internal void ToggleEgo(){if(Ego)LeaveEgo();else EnterEgo();}  // ↳ Schaltet zwischen Hofansicht und Ego-Ansicht um.

    internal void EnterEgo(){  // ↳ Wechselt in die Ego-Ansicht.
        if(Ego)return;  // ↳ Ein zweiter Aufruf ändert nichts.
        if(InCloseUp)StopCloseUp();  // ↳ Beendet zuerst die Nahansicht einer arbeitenden Figur.
        distanceBeforeEgo=Distance;pitchBeforeEgo=Pitch;fovBeforeEgo=Eye.Fov;  // ↳ Merkt sich Abstand, Neigung und Bildwinkel für die Rückkehr.
        Follow=false;closeBed=0;facadeHeight=0;flight=false;  // ↳ Verfolgung, Beetnähe und Kamerafahrt enden.
        Ego=true;EgoGoal=null;egoWait=0;EgoNote="";EgoPitch=-.12f;  // ↳ Der Blick beginnt leicht gesenkt in der bisherigen Himmelsrichtung.
        ResetEgoGaze();  // ↳ Kein gemerkter Blick und keine Kopfhaltung aus einer früheren Ego-Ansicht (BP-100.05).
        egoMarkLeft=0;  // ↳ Auch kein Ring an einem früher gezeigten Ziel (BP-100.09).
        Eye.Fov=EgoFov;  // ↳ Ein weiter Bildwinkel wie beim eigenen Blick.
    }  // ↳ Ende von EnterEgo

    internal void LeaveEgo(){  // ↳ Kehrt zur Hofansicht über der Hofperson zurück.
        if(!Ego)return;  // ↳ Außerhalb der Ego-Ansicht ändert nichts.
        Ego=false;EgoGoal=null;EgoNote="";egoZoomTold=egoPanTold=false;egoPanTravel=0;  // ↳ Zuerst abschalten, damit Focus nicht erneut zurückschaltet. Der nächste Besuch nennt die Hinweise zu Zoom und Verschieben wieder.
        if(valley!=null&&FigureOf(valley,valley.Player) is {} self&&IsInstanceValid(self))self.EgoBody(false);  // ↳ Kopf, Rumpf und Beine werden wieder gezeichnet (BP-100.05).
        if(fovBeforeEgo is float fov)Eye.Fov=fov;  // ↳ Stellt den Bildwinkel der Hofansicht wieder her.
        var here=valley!=null?Locate(valley.Player):Target;  // ↳ Die Hofansicht kreist um den Ort, an dem die Person jetzt steht.
        float yaw=Yaw;  // ↳ Die Himmelsrichtung des Blicks bleibt erhalten.
        Focus(here,distanceBeforeEgo??22);Pitch=pitchBeforeEgo??.85f;Yaw=yaw;  // ↳ Abstand und Neigung wie vor dem Wechsel.
        distanceBeforeEgo=pitchBeforeEgo=fovBeforeEgo=null;  // ↳ Die gemerkte Hofansicht gilt nur einmal.
    }  // ↳ Ende von LeaveEgo

    // Mausrad, Zoomtasten, Spreizgeste und Trigger ändern in der Ego-Ansicht nichts. Bisher blieb der Versuch stumm, auch im Lernweg
    // „Blick über den Hof“, der dort auf einen Zoom wartet. Jetzt nennt die Meldungszeile einmal je Besuch den Weg zur Hofansicht (BP-100.03).
    internal static string ZoomNote=>Explanation.Keyed("Ego-Ansicht · Zoomen geht nur in der Hofansicht, {ego} führt zurück.");  // ↳ Hinweis mit der unter F4 belegten Taste.
    bool egoZoomTold;  // ↳ In dieser Ego-Ansicht kam der Hinweis zum Zoom schon.
    internal bool ZoomRefused(){  // ↳ Liefert true, wenn die Ego-Ansicht einen Zoom ablehnt.
        if(!Ego)return false;  // ↳ In der Hofansicht zoomt die Kamera wie bisher.
        if(!egoZoomTold)EgoNote=ZoomNote;  // ↳ Beim ersten Versuch geht der Hinweis an die Meldungszeile.
        egoZoomTold=true;return true;  // ↳ Gehaltene Zoomtasten und weiteres Scrollen wiederholen ihn nicht.
    }  // ↳ Ende von ZoomRefused

    // Rechts ziehen verschiebt nur die Hofansicht. Bisher blieb der Zug mit freiem Zeiger in der Ego-Ansicht stumm. Jetzt nennt die
    // Meldungszeile einmal je Besuch den Weg zur Hofansicht, erst nach einem echten Zug. Ein Rechtsklick auf freien Boden bleibt still (BP-100.03).
    internal static string PanNote=>Explanation.Keyed("Ego-Ansicht · Verschieben geht nur in der Hofansicht, {ego} führt zurück.");  // ↳ Hinweis mit der unter F4 belegten Taste.
    const float EgoPanSlack=16;  // ↳ Ab so vielen Bildpunkten Zug in einem Besuch gilt der Rechtsklick als Verschieben.
    float egoPanTravel;  // ↳ In dieser Ego-Ansicht bisher gezogene Bildpunkte.
    bool egoPanTold;  // ↳ In dieser Ego-Ansicht kam der Hinweis zum Verschieben schon.
    internal bool PanRefused(float pixels){  // ↳ Liefert true, wenn die Ego-Ansicht ein Verschieben ablehnt.
        if(!Ego)return false;  // ↳ In der Hofansicht verschiebt die Kamera wie bisher.
        egoPanTravel+=pixels;  // ↳ Kurzes Zucken beim Rechtsklick zählt mit, bleibt aber unter der Schwelle.
        if(!egoPanTold&&egoPanTravel>=EgoPanSlack){EgoNote=PanNote;egoPanTold=true;}  // ↳ Beim ersten echten Zug geht der Hinweis an die Meldungszeile.
        return true;  // ↳ Die Kamera bleibt im Kopf, weiteres Ziehen wiederholt den Hinweis nicht.
    }  // ↳ Ende von PanRefused

    // Blick mit Maus, Touchpad oder Tasten: Drehen ändert die Himmelsrichtung, Neigen hebt oder senkt den Blick.
    void EgoTurn(float heading,float tilt){  // ↳ Wendet Dreh- und Neigeeingaben auf den eigenen Blick an.
        Yaw=Mathf.Wrap(Yaw-Mathf.DegToRad(heading),-Mathf.Pi,Mathf.Pi);  // ↳ Dieselbe Drehrichtung wie in der Hofansicht.
        if(heading!=0||tilt!=0)egoHold=1.6f;  // ↳ Eigenes Drehen hat Vorrang vor dem Nachführen des Blicks.
        egoTouch+=Math.Abs(heading)+Math.Abs(tilt);  // ↳ Eigene Blickbewegung zählt für den Blick zur Arbeit (BP-100.05).
        EgoPitch=Math.Clamp(EgoPitch-Mathf.DegToRad(tilt),-EgoLimit,EgoLimit);  // ↳ Steiler neigen senkt den Blick wie in der Hofansicht.
    }  // ↳ Ende von EgoTurn

    // Tasten vor, zurück, links und rechts setzen ein Schrittziel vor der Person in Blickrichtung.
    void EgoWalk(Vector2 axis,float dt){  // ↳ Lenkt die Hofperson über den Gehbefehl des Kerns.
        if(valley==null)return;  // ↳ Ohne Hof gibt es nichts zu bewegen.
        egoWait-=dt;  // ↳ Zählt die Wartezeit bis zum nächsten Schrittbefehl herunter.
        var self=valley.Player;  // ↳ Die Hofperson des Spielers.
        if(axis.LengthSquared()<.0001f){  // ↳ Keine Taste gehalten.
            // Beim Loslassen bleibt die Person nach dem begonnenen Fußschritt stehen, statt den Rest des Ziels zu laufen.
            if(EgoGoal is Cell last&&self.Jobs.Count==1&&self.Jobs[0] is {Tool:"walk"} walk&&walk.Goal==last){  // ↳ Nur ein selbst gesetzter Schritt wird verkürzt.
                var stop=self.Next??self.At;  // ↳ Das Feld des laufenden Fußschritts.
                if(stop!=last&&valley.EgoStep(stop).Ok)egoSet=stop;  // ↳ Endet dort über denselben Gehbefehl.
            }  // ↳ Ende von Bedingung zum Anhalten
            EgoGoal=null;egoWait=0;egoRefused="";return;  // ↳ Die nächste Taste plant sofort und darf den Grund erneut nennen.
        }  // ↳ Ende von Bedingung ohne Taste
        if(egoWait>0)return;  // ↳ Höchstens etwa sieben Schrittbefehle je Sekunde.
        egoWait=.15f;  // ↳ Wartezeit bis zum nächsten Schrittbefehl.
        var step=axis.Normalized().Rotated(-Yaw);  // ↳ Dieselbe Umrechnung wie bei der Kamerabewegung: vor heißt in Blickrichtung.
        var at=Locate(self);  // ↳ Aktueller Ort der Person zwischen zwei Feldern.
        string refusal="";  // ↳ Grund der ersten Ablehnung, er gilt nur, wenn auch kein Gleiten möglich ist.
        foreach(var way in EgoWays(step,at)){  // ↳ Zuerst in Gangrichtung, an einer Kante an ihr entlang (BP-100.06).
            foreach(float reach in new[]{EgoReach,1.05f}){  // ↳ Versucht zuerst den vollen Schritt, an Hindernissen einen kürzeren.
                var point=at+new Vector3(way.X,0,way.Y)*reach;  // ↳ Punkt vor der Person.
                var goal=new Cell(Mathf.FloorToInt(point.X),Mathf.FloorToInt(point.Z));  // ↳ Feld unter diesem Punkt.
                if(goal==self.At&&self.Next==null)continue;  // ↳ Das eigene Feld ist kein Schritt.
                if(goal==EgoGoal&&self.Jobs.Count>0)return;  // ↳ Unverändertes Ziel braucht keinen neuen Befehl.
                var target=valley.At(goal) is {Solid:true,Entrance:true,House:null} house?house.Door:goal;  // ↳ Wie im Gehbefehl führt ein Gebäude mit Eingang zu seiner Tür, im Eigenheim geht es durch die Räume.
                if(valley.Map.Free(target)&&!EgoDirect(self,target)){if(refusal=="")refusal="Dieser Platz ist blockiert.";continue;}  // ↳ Ein Feld hinter Hecke oder Zaun und eine Tür um das Haus herum gelten ohne Umweg als versperrt.
                var result=valley.EgoStep(goal);  // ↳ Kernbefehl mit Prüfung auf Region, freien Platz und laufende Arbeit.
                if(result.Ok){EgoGoal=egoSet=goal;EgoNote=egoRefused="";return;}  // ↳ Angenommen: Die Person geht los.
                if(refusal=="")refusal=result.Message;  // ↳ Merkt sich den Grund in Gangrichtung.
                if(self.Jobs.Count>0&&self.Jobs.Exists(j=>j.Tool!="walk"))break;  // ↳ Bei laufender Arbeit nützt weder ein kürzerer Schritt noch Gleiten.
            }  // ↳ Ende von Schleife über die Schrittweiten
            if(self.Jobs.Count>0&&self.Jobs.Exists(j=>j.Tool!="walk"))break;  // ↳ Auch keine weitere Richtung.
        }  // ↳ Ende von Schleife über die Richtungen
        if(refusal!=egoRefused)EgoNote=egoRefused=refusal;  // ↳ Ein neuer Grund wird einmal zur Anzeige weitergegeben.
    }  // ↳ Ende von EgoWalk

    // Ein Schritt geht nur ohne Umweg: höchstens ein Feld mehr, als die Strecke auf dem Raster braucht (BP-100.06).
    // Um einen einzelnen Pfahl oder Baum führt das, um eine lange Hecke oder ein Haus herum zu seiner Tür nicht.
    bool EgoDirect(Agent self,Cell goal){  // ↳ Prüft den Weg des Kerns zum Schrittziel.
        var from=self.Next??self.At;  // ↳ Der begonnene Fußschritt endet zuerst.
        var route=valley?.Map.Find(from,goal);  // ↳ Derselbe Weg, den der Gehbefehl nehmen würde.
        return route!=null&&route.Count<=Math.Max(Math.Abs(goal.X-from.X),Math.Abs(goal.Z-from.Z))+1;  // ↳ Gerade, schräg oder mit einem Ausweichfeld.
    }  // ↳ Ende von EgoDirect

    // Gleiten an Kanten (BP-100.06): Ist der Schritt in Gangrichtung blockiert, geht die Person auf dem Wegeraster an der Kante
    // entlang, zuerst auf der Achse, die mehr in Gangrichtung zeigt. Fast gerade gegen die Kante und durch sie hindurch gleitet sie nicht.
    IEnumerable<Vector2> EgoWays(Vector2 step,Vector3 at){  // ↳ Richtungen für den Schrittbefehl in der Reihenfolge der Versuche.
        yield return step;  // ↳ Zuerst gerade in Gangrichtung.
        if(valley==null)yield break;  // ↳ Ohne Hof gibt es keine Kanten.
        var here=new Cell(Mathf.FloorToInt(at.X),Mathf.FloorToInt(at.Z));  // ↳ Feld unter der Person.
        var axes=new[]{(Way:new Vector2(MathF.Sign(step.X),0),Share:MathF.Abs(step.X)),(Way:new Vector2(0,MathF.Sign(step.Y)),Share:MathF.Abs(step.Y))};  // ↳ Die beiden Achsen des Rasters mit ihrem Anteil am Schritt.
        foreach(var (way,share) in axes.OrderByDescending(a=>a.Share))  // ↳ Die Achse mit dem größeren Anteil zuerst.
            if(share>=EgoSlide&&valley.Map.Free(new Cell(here.X+(int)way.X,here.Z+(int)way.Y)))yield return way;  // ↳ Nur auf ein freies Nachbarfeld, also an der Kante entlang.
    }  // ↳ Ende von EgoWays

    // Pro Bild: Auge im Kopf der Hofperson, Blick nach Himmelsrichtung und Neigung.
    void EgoCamera(Valley v,float dt,bool instant){  // ↳ Setzt die Kamera in der Ego-Ansicht.
        var self=v.Player;  // ↳ Die Hofperson des Spielers.
        var figure=FigureOf(v,self);  // ↳ Ihre gezeichnete Figur.
        bool drawn=figure!=null&&IsInstanceValid(figure);  // ↳ Die Figur kann direkt nach einem Hofwechsel noch fehlen.
        var feet=drawn?figure!.GlobalPosition:OnGround(Person.Drawn(v,self));  // ↳ Standpunkt genau wie die gezeichnete Figur, auch auf Hochbeet und Hang.
        float head=drawn?figure!.HeadHeight:1.55f;  // ↳ Augenhöhe der jeweiligen Figur.
        FollowPath(v,self,feet,dt,instant);  // ↳ Bei Wegen aus dem Menü und bei der Arbeit dreht der Blick mit.
        EgoMarkTick(dt);  // ↳ Der Ring am gezeigten Ziel vergeht mit der Zeit (BP-100.09).
        var forward=new Vector3(-MathF.Sin(Yaw),0,-MathF.Cos(Yaw));  // ↳ Blickrichtung auf dem Boden.
        var eye=feet+EgoLean(drawn?figure:null,head-.05f,dt,instant)+forward*.04f;  // ↳ Auge vor dem Kopfansatz, beim Bücken wandert es mit dem Kopf nach vorn, die Hände liegen davor.
        EgoGaze(self,drawn?figure:null,eye,dt,instant);  // ↳ Bei der Arbeit senkt sich der Blick zu den Händen (BP-100.05).
        var gaze=(forward*MathF.Cos(EgoPitch)+Vector3.Up*MathF.Sin(EgoPitch)).Normalized();  // ↳ Blickrichtung mit Neigung.
        if(drawn)figure!.EgoBody(true);  // ↳ Kopf, Rumpf und Beine nur als Schatten, Arme und Geräte bleiben im Bild.
        Target=Look=new(feet.X,Rise(feet.X,feet.Z),feet.Z);  // ↳ Klang, Karte und Rückkehr beziehen sich auf den Standort der Person.
        angle=Yaw;elevation=Pitch;focusVelocity=Vector3.Zero;zoomVelocity=0;  // ↳ Die Hofansicht beginnt nach der Rückkehr ohne Nachgleiten.
        Eye.Position=eye;  // ↳ Setzt die Kamera auf Augenhöhe.
        land.CullMeadow(eye);  // ↳ Die Wiese wird um das Auge herum aufgebaut.
        Eye.LookAt(eye+gaze);  // ↳ Richtet die Kamera aus.
        RenderingServer.GlobalShaderParameterSet("bp_focus",new Vector4(eye.X+gaze.X*6,eye.Y+gaze.Y*6,eye.Z+gaze.Z*6,6));  // ↳ Schärfe sechs Meter voraus.
        RevealPlayer(v,eye,dt,instant);  // ↳ Zuvor ausgeblendete Gebäude werden wieder sichtbar.
    }  // ↳ Ende von EgoCamera

    // Läuft die Person einen Weg aus dem Menü oder arbeitet sie an einem Objekt, dreht der Blick sanft mit.
    // Eigene Schritte mit W, A, S und D und eigenes Drehen bleiben unverändert.
    void FollowPath(Valley v,Agent self,Vector3 feet,float dt,bool instant){  // ↳ Führt den Blick bei Handgriffen nach.
        egoHold=Math.Max(0,egoHold-dt);  // ↳ Zählt die Vorrangzeit nach eigenem Drehen herunter.
        if(egoHold>0||EgoGoal!=null||self.Jobs.Count==0)return;  // ↳ Ohne Auftrag oder bei eigenen Schritten bleibt der Blick stehen.
        if(self.Jobs.Count==1&&self.Jobs[0] is {Tool:"walk"} walk&&walk.Goal==egoSet)return;  // ↳ Auch der Rest eines eigenen Schritts dreht nicht.
        Vector3 toward;  // ↳ Richtung, in die der Blick zeigen soll.
        if(self.Next is Cell next)toward=new Vector3(next.X-self.At.X,0,next.Z-self.At.Z);  // ↳ Unterwegs in Laufrichtung.
        else if(self.Jobs[0].Tool!="walk"&&self.Work>0&&FigureOf(v,self) is {} body&&IsInstanceValid(body))toward=new Vector3(MathF.Sin(body.Rotation.Y),0,MathF.Cos(body.Rotation.Y));  // ↳ Bei der Arbeit in die Richtung der Figur, dort sind Hände und Gerät (BP-100.05).
        else if(v.By(self.Jobs[0].Id) is {} site&&self.Jobs[0].Tool!="walk")toward=Locate(site)-new Vector3(feet.X,0,feet.Z);  // ↳ Vor Arbeitsbeginn zum Objekt.
        else return;  // ↳ Sonst bleibt der Blick, wie er ist.
        if(toward.LengthSquared()<.04f)return;  // ↳ Kein Drehen bei Zielen direkt unter den Füßen.
        float goal=Mathf.Atan2(-toward.X,-toward.Z);  // ↳ Dieselbe Himmelsrichtung wie die Blickrichtung (−sin, −cos).
        Yaw=Mathf.Wrap(Mathf.LerpAngle(Yaw,goal,instant?1:1-MathF.Exp(-3*dt)),-Mathf.Pi,Mathf.Pi);  // ↳ Sanftes Nachdrehen ohne Sprung.
    }  // ↳ Ende von FollowPath
}  // ↳ Ende von WorldView
