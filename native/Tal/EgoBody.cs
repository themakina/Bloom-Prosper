using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Hände und Werkzeug im Bild (BP-100.05): In der Ego-Ansicht bleibt die eigene Figur gezeichnet. Kopf, Rumpf und Beine
// werfen nur noch ihren Schatten, Arme, Hände, Geräte und Ware bleiben sichtbar und bewegen sich mit derselben Haltung
// wie in der Hofansicht. Bei der Arbeit senkt sich der Blick zu den Händen und hebt sich danach wieder.
public partial class Person  // ↳ Ergänzt die Figur um die Darstellung aus den eigenen Augen
{  // ↳ Beginn von Person
    internal bool EgoBodyShown {get;private set;}  // ↳ Zeigt, ob Kopf, Rumpf und Beine gerade nur als Schatten gezeichnet werden.
    internal Vector3 HandAt(int side)=>GlobalTransform*sides[side].Grip;  // ↳ Ort einer Hand in der Welt, aus derselben Haltung wie die Arme.
    internal Vector3 HeadAt=>GlobalTransform*head.Position;  // ↳ Ansatz des Kopfes in der Welt, er wandert beim Bücken nach vorn.

    // Teile, die vor dem eigenen Auge liegen oder von oben als Rumpf ohne Kopf erscheinen würden. Die Oberarme
    // säßen beim Blick zur Seite als großer Ärmel direkt unter dem Auge.
    IEnumerable<Node3D> EgoHidden(){  // ↳ Liefert Kopf, Hemd, Gürtel, Beine und Oberarme.
        yield return head;yield return shirt;yield return hips;  // ↳ Kopf mit Haar und Kopfbedeckung, Hemd und Gürtel.
        foreach(var side in sides){yield return side.Thigh;yield return side.Shin;yield return side.Boot;yield return side.Sleeve;}  // ↳ Beine, Stiefel und Oberarme, die Unterarme mit den Händen bleiben.
    }  // ↳ Ende von EgoHidden

    // Schaltet zwischen eigener Sicht und gewöhnlicher Figur um. Ein Kleiderwechsel baut die Teile neu, deshalb prüft der Kopf jedes Mal.
    internal void EgoBody(bool ego){  // ↳ In der Ego-Ansicht nur Schatten, sonst die ganze Figur.
        var cast=ego?GeometryInstance3D.ShadowCastingSetting.ShadowsOnly:GeometryInstance3D.ShadowCastingSetting.On;  // ↳ Gewünschte Darstellung der verdeckenden Teile.
        if(EgoBodyShown==ego&&head is GeometryInstance3D first&&first.CastShadow==cast)return;  // ↳ Schon eingestellt, nichts zu tun.
        foreach(var part in EgoHidden())Cast(part,cast);  // ↳ Alle verdeckenden Teile samt angehängten Teilen.
        EgoBodyShown=ego;  // ↳ Merkt sich den Zustand.
        static void Cast(Node node,GeometryInstance3D.ShadowCastingSetting cast){  // ↳ Setzt einen Teil und alles, was an ihm hängt.
            if(node is GeometryInstance3D shape)shape.CastShadow=cast;  // ↳ Der Schatten bleibt, das Bild verschwindet.
            foreach(var child in node.GetChildren())Cast(child,cast);  // ↳ Etwa die Augenlider am Kopf.
        }  // ↳ Ende von Cast
    }  // ↳ Ende von EgoBody
}  // ↳ Ende von Person

public partial class WorldView  // ↳ Ergänzt die Ego-Ansicht um Kopfhaltung und Blick zur Arbeit
{  // ↳ Beginn von WorldView
    Vector3 egoLean;  // ↳ Geglätteter Versatz des Auges gegenüber den Füßen, waagerecht mit dem Kopf und in Augenhöhe.
    bool egoLeanSet;  // ↳ Der Versatz gilt schon, sonst übernimmt das erste Bild ihn ohne Glätten.
    (int Id,string Tool)? egoWork;  // ↳ Arbeit, für die der Blick zuletzt gesenkt wurde.
    float? egoPitchBefore;  // ↳ Blickneigung vor dem Senken, sie kehrt nach der Arbeit zurück.
    bool egoOwnGaze;  // ↳ Die spielende Person hat während dieser Arbeit selbst geblickt.
    float egoTouch,egoIdle;  // ↳ Eigene Blickbewegung in Grad seit Beginn der Arbeitsfolge und Sekunden ohne Arbeit.
    Vector3? egoHands;  // ↳ Geglättete Mitte beider Hände.
    const float EgoTouchLimit=2f,EgoRest=.6f,EgoWorkLimit=1f;  // ↳ Ab zwei Grad eigener Bewegung gilt der eigene Blick, kurze Pausen heben den Blick nicht, bei der Arbeit höchstens 57 Grad nach unten.

    internal Vector3 EgoFacing=>new(-MathF.Sin(Yaw),0,-MathF.Cos(Yaw));  // ↳ Waagerechte Blickrichtung, nach ihr richtet sich die stehende Figur.

    void ResetEgoGaze(){egoWork=null;egoPitchBefore=null;egoOwnGaze=false;egoTouch=egoIdle=0;egoHands=null;egoLeanSet=false;}  // ↳ Frischer Zustand beim Wechsel in die Ego-Ansicht.

    // Das Auge folgt dem Kopf, wenn die Figur sich bückt oder setzt. Das Wippen beim Gehen wird geglättet, mit
    // „Weniger Bewegung“ oder „Kamera direkt“ (dann ruft das Spiel die Kamera jedes Bild ohne Nachgleiten) stärker.
    Vector3 EgoLean(Person? figure,float eyeHeight,float dt,bool instant){  // ↳ Versatz des Auges über den Füßen.
        var lean=(figure!=null?(figure.HeadAt-figure.GlobalPosition) with{Y=0}:Vector3.Zero)+Vector3.Up*eyeHeight;  // ↳ Wo der Kopf gerade steht, in Augenhöhe.
        egoLean=egoLeanSet?egoLean.Lerp(lean,1-MathF.Exp(-(instant?3:8)*dt)):lean;  // ↳ Normal nach einer Achtelsekunde zu zwei Dritteln angepasst, ruhig nach einer Drittelsekunde.
        egoLeanSet=true;  // ↳ Ab dem zweiten Bild wird geglättet.
        return egoLean;  // ↳ Liefert den geglätteten Versatz.
    }  // ↳ Ende von EgoLean

    // Bei der Arbeit senkt sich der Blick zu den Händen, danach kehrt die vorige Neigung zurück. Eigenes Blicken hat Vorrang.
    void EgoGaze(Agent self,Person? figure,Vector3 eye,float dt,bool instant){  // ↳ Führt die Blickneigung während der Arbeit.
        bool working=figure!=null&&EgoGoal==null&&self.Next==null&&self.Work>0&&self.Jobs.Count>0&&self.Jobs[0].Tool!="walk";  // ↳ Die Figur steht und arbeitet.
        if(working){  // ↳ Während der Arbeit.
            var job=self.Jobs[0];  // ↳ Laufende Arbeit.
            if(egoWork!=(job.Id,job.Tool)){egoWork=(job.Id,job.Tool);egoHands=null;if(egoPitchBefore==null){egoPitchBefore=EgoPitch;egoOwnGaze=false;egoTouch=0;}}  // ↳ Neue Arbeit, die Neigung davor wird nur einmal je Arbeitsfolge gemerkt.
            if(egoTouch>EgoTouchLimit)egoOwnGaze=true;  // ↳ Zwei Grad eigene Maus- oder Tastenbewegung seit Arbeitsbeginn übernehmen den Blick.
            egoIdle=0;  // ↳ Die Pause beginnt erst nach der Arbeit.
            if(egoOwnGaze)return;  // ↳ Der eigene Blick bleibt, wo er ist.
            var hands=(figure!.HandAt(0)+figure.HandAt(1))*.5f;  // ↳ Mitte zwischen beiden Händen.
            if(instant){  // ↳ Mit „Weniger Bewegung“ oder „Kamera direkt“ ein Schnitt zu Arbeitsbeginn, danach kein Mitgehen.
                if(egoHands==null){egoHands=hands;EgoPitch=HandPitch(hands,eye);}  // ↳ Einmal je Arbeit zu den Händen.
                return;  // ↳ Der Blick bleibt während der Arbeit stehen.
            }  // ↳ Ende von Bedingung ruhige Kamera
            egoHands=egoHands==null?hands:egoHands.Value.Lerp(hands,1-MathF.Exp(-2.5f*dt));  // ↳ Schnelle Schläge mit der Hacke wackeln nicht im Bild.
            EgoPitch=Mathf.Lerp(EgoPitch,HandPitch(egoHands.Value,eye),1-MathF.Exp(-4*dt));  // ↳ Sanftes Senken ohne Sprung.
            return;  // ↳ Fertig für dieses Bild.
        }  // ↳ Ende von Bedingung während der Arbeit
        if(egoPitchBefore is not float before){egoTouch=0;return;}  // ↳ Ohne gesenkten Blick gibt es nichts zurückzuführen.
        if(egoTouch>EgoTouchLimit)egoOwnGaze=true;  // ↳ Wer in der Pause oder beim Heben selbst blickt, behält den eigenen Blick.
        egoIdle+=dt;  // ↳ Zählt die Zeit ohne Arbeit.
        if(egoIdle<EgoRest)return;  // ↳ Zwischen zwei kurzen Arbeiten bleibt der Blick unten.
        egoWork=null;egoHands=null;  // ↳ Die Arbeit ist vorbei.
        if(egoOwnGaze){egoPitchBefore=null;egoOwnGaze=false;return;}  // ↳ Wer selbst geblickt hat, behält diesen Blick.
        EgoPitch=instant?before:Mathf.Lerp(EgoPitch,before,1-MathF.Exp(-4*dt));  // ↳ Hebt den Blick sanft zurück.
        if(MathF.Abs(EgoPitch-before)<.005f){EgoPitch=before;egoPitchBefore=null;}  // ↳ Angekommen, der gemerkte Wert gilt nicht mehr.
    }  // ↳ Ende von EgoGaze

    // Neigung vom Auge zu den Händen, höchstens 57 Grad nach unten, damit die Umgebung im Bild bleibt.
    static float HandPitch(Vector3 hands,Vector3 eye){var to=hands-eye;return Math.Clamp(MathF.Atan2(to.Y,new Vector2(to.X,to.Z).Length()),-EgoWorkLimit,.6f);}  // ↳ Über Kopfhöhe höchstens 34 Grad nach oben.
}  // ↳ Ende von WorldView
