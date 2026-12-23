using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Zeigen aus der Ego-Ansicht (BP-100.09): „Zeigen“, „Zentrieren“, die Minikarte und die Taste für den Hof drehen den Blick
// zu einem Ziel in Sichtweite, statt die Ego-Ansicht für einen Kamerasprung zu verlassen. Fernere Ziele und Übersichten
// zeigt weiter die Hofansicht, ebenso Nahansichten wie Beetrahmen, Fassaden und Möbel, die über Focus springen.
// Ein Ring über dem Bild markiert das gezeigte Ziel vier Sekunden lang, auch hinter Wänden und Hecken (Hud.EgoTargetMark).
public partial class WorldView  // ↳ Ergänzt die Ego-Ansicht um das Zeigen
{  // ↳ Beginn von WorldView
    internal const float EgoSight=40f;  // ↳ Bis zu dieser Entfernung in Metern dreht sich der Blick, darüber springt die Hofansicht zum Ziel.
    const float EgoShowHold=3f;  // ↳ Sekunden, in denen ein Weg aus dem Menü den gezeigten Blick nicht nachführt.
    const float EgoMarkTime=4f;  // ↳ Sekunden, in denen der Ring am gezeigten Ziel steht, in der letzten blendet er aus.
    Vector3 egoMark;float egoMarkLeft;  // ↳ Gezeigter Punkt und die verbleibende Zeit seines Rings.
    // Ring am gezeigten Ziel (BP-100.09): Die Oberfläche zeichnet ihn über das Bild, darum steht er auch hinter Wänden und Hecken.
    internal Vector3? EgoMark=>Ego&&egoMarkLeft>0?egoMark:null;  // ↳ Nur in der Ego-Ansicht und nur kurz nach dem Zeigen.
    internal float EgoMarkFade=>Math.Clamp(egoMarkLeft,0,1);  // ↳ Deckkraft des Rings, in der letzten Sekunde abnehmend.
    void EgoMarkTick(float dt)=>egoMarkLeft=Math.Max(0,egoMarkLeft-dt);  // ↳ Zählt die Zeit des Rings mit jedem Bild herunter.

    // Dreht den Blick in der Ego-Ansicht zum Punkt in der Höhe lift über dem Boden.
    // Liefert false außerhalb der Ego-Ansicht und für Ziele außer Sichtweite, dann springt der Aufrufer wie bisher.
    internal bool EgoFace(Vector3 point,float lift=.4f){  // ↳ Blick zum Ziel statt Sprung (BP-100.09).
        if(!Ego||valley==null)return false;  // ↳ Die Hofansicht springt wie bisher.
        var feet=Locate(valley.Player);  // ↳ Standort der Hofperson.
        var flat=new Vector2(point.X-feet.X,point.Z-feet.Z);  // ↳ Waagerechter Weg zum Ziel.
        float far=flat.Length();  // ↳ Entfernung auf dem Boden.
        if(far>EgoSight)return false;  // ↳ Ein fernes Ziel zeigt die Hofansicht von oben.
        float yaw=far>.3f?Mathf.Atan2(-flat.X,-flat.Y):Yaw;  // ↳ Dieselbe Himmelsrichtung wie die Blickrichtung (−sin, −cos), direkt unter den Füßen bleibt sie.
        float eye=Rise(feet.X,feet.Z)+1.55f;  // ↳ Augenhöhe über dem Boden am Standort.
        float pitch=Math.Clamp(Mathf.Atan2(Rise(point.X,point.Z)+lift-eye,Math.Max(far,.3f)),-EgoLimit,EgoLimit);  // ↳ Neigung zum Ziel in seiner Höhe, höchstens so steil wie mit der Maus.
        egoTouch+=Mathf.RadToDeg(Math.Abs(Mathf.AngleDifference(Yaw,yaw))+Math.Abs(pitch-EgoPitch));  // ↳ Zählt wie eigenes Drehen, der Blick zur Arbeit holt ihn nicht zurück (BP-100.05).
        Yaw=yaw;EgoPitch=pitch;egoHold=EgoShowHold;  // ↳ Blick zum Ziel, ein laufender Weg aus dem Menü führt ihn erst danach wieder nach.
        egoMark=new(point.X,Rise(point.X,point.Z)+lift,point.Z);egoMarkLeft=EgoMarkTime;  // ↳ Ring am Ziel in der Höhe, auf die der Blick zeigt.
        return true;  // ↳ Die Ego-Ansicht bleibt.
    }  // ↳ Ende von EgoFace

    // Blick zu einem Objekt: Beete, Wasser und Wege am Boden, Gebäude und Geräte in Brusthöhe.
    internal bool EgoFace(Site site)=>EgoFace(Locate(site),site.Grows||site.Kind is "pond" or "lake" or "path"?.3f:1.2f);  // ↳ Höhe des Blickziels je nach Objektart.

    // Zeigt einen Ort: in der Ego-Ansicht mit dem Blick, sonst und für ferne Ziele mit dem Kamerasprung wie Focus.
    internal void Show(Vector3 point,float distance=22,float lift=.4f){if(!EgoFace(point,lift))Focus(point,distance);}  // ↳ Für Wege, die nur zeigen und nicht rahmen.

    // Fachmarkt auf der Minikarte: In Sichtweite dreht sich der Blick zum Eingang, weiter weg zeigt die Hofansicht die Regale.
    internal void ShowShelf(Cell entrance){  // ↳ Ersetzt den bloßen Regalblick für Wege, die den Fachmarkt nur zeigen.
        if(Ego&&!EgoFace(Grid(entrance),1.2f))LeaveEgo();  // ↳ Ohne Sichtweite verlässt der Sprung die Ego-Ansicht wie jeder Kamerasprung.
        ShelfView(entrance);  // ↳ Außerhalb der Ego-Ansicht der bekannte Blick auf den Eingang, in ihr bleibt der gedrehte Blick.
    }  // ↳ Ende von ShowShelf
}  // ↳ Ende von WorldView
