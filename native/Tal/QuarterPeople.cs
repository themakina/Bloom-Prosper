using Godot;  // ↳ Räumliche Positionen und Blickwinkel
namespace Tal;  // ↳ Gemeinsame Darstellung von Hof und Viertel

public partial class WorldView  // ↳ Bewohner sind sichtbare Figuren ohne eigene Bedienziele
{  // ↳ Beginn der Darstellung
    sealed class WalkerView(Person model){  // ↳ Jeder Haushalt behält seine eigene Figur
        internal readonly Person Model=model;  // ↳ Die vorhandenen Gelenke und Kleidungsmodelle weiterverwenden
        internal float Metres;  // ↳ Zurückgelegte Strecke für die Schrittphase
        internal bool Seen;  // ↳ Im aktuellen Bild bereits positioniert
    }  // ↳ Ende des figurbezogenen Zustands
    readonly Dictionary<int,WalkerView> walkersByHome=[];  // ↳ Nur einmal tatsächlich sichtbare Haushalte belegen Figuren
    internal int QuarterCount {get;private set;}  // ↳ Anzahl der aktuell gezeigten Spaziergänger
    internal Person? QuarterPerson(int home)=>walkersByHome.TryGetValue(home,out var view)&&view.Seen?view.Model:null;  // ↳ Sichtbare Figur für die räumliche Abnahme

    bool QuarterCrowded(Valley v,Vector3 position){  // ↳ Echte Wege und Arbeitsplätze haben Vorrang bei einer Begegnung
        for(int i=0;i<v.S.People.Count;i++){  // ↳ Auch den ankommenden Käufer vor der Kasse berücksichtigen
            var a=v.S.People[i];  // ↳ Aktuelle Weltkoordinaten statt des letzten Bilds verwenden
            if(i==1&&!v.HelperPresent||i==0&&v.Sleeping||v.Indoors(a))continue;  // ↳ Abwesende belegen keine Fläche
            if(Locate(a).DistanceSquaredTo(position)<.56f*.56f)return true;  // ↳ Kein Körper überdeckt die Spielfigur
        }  // ↳ Ende des Abgleichs mit den handelnden Personen
        foreach(var other in walkersByHome.Values)  // ↳ Bei Begegnungen hat der erste Weg Vorrang
            if(other.Seen&&other.Model.Position.DistanceSquaredTo(position)<.56f*.56f)return true;  // ↳ Durchdringung zweier Figuren vermeiden
        return false;  // ↳ Die Stelle ist sichtbar frei
    }  // ↳ Ende der Abstandsprüfung

    bool ShowQuarterPeople(Valley v,float dt,bool paused){  // ↳ Tageswege aus der Simulation lesen und den Türsensor melden
        QuarterCount=0;  // ↳ Sichtbare Bewohner pro Bild neu zählen
        foreach(var view in walkersByHome.Values)view.Seen=false;  // ↳ Auch bei einem Zeitsprung alte Wege ausblenden
        var camera=centre.ToLocal(Eye.Position);  // ↳ Viertel und Fachmarkt drehen sich gemeinsam
        const float reach=34;  // ↳ Reichweite der detaillierten Ladeneinrichtung übernehmen
        bool sliding=false;  // ↳ Türsensor funktioniert auch jenseits des Bildrands
        if(camera.X>=36-reach&&camera.X<=74+reach&&camera.Z>=v.Hall.LimitZ-reach&&camera.Z<=55+reach&&camera.Y<reach){  // ↳ Auf einem entfernten Hof gar keine Wege auswerten
            var routes=v.QuarterWalks();  // ↳ Genau eine Abfrage der derzeit sichtbaren Tageswege
            for(int i=0;i<routes.Count;i++){  // ↳ Ohne zusätzlichen Aufzählungsspeicher durchlaufen
                var route=routes[i];  // ↳ Weltposition enthält bereits den Versatz zur Zellmitte
                var position=new Vector3(route.At.X,.014f,route.At.Y);  // ↳ Belag von Halle und Viertel ohne Zugriff auf fremde Geländezellen
                sliding|=centre.AtEntrance(position);  // ↳ Den Sensor vor dem Aussortieren verdeckter Figuren auswerten
                if(Eye.Position.DistanceSquaredTo(position)>reach*reach||!Eye.IsPositionInFrustum(position+Vector3.Up*.95f))continue;  // ↳ Nur für Personen im Kamerabild Gelenke berechnen
                if(QuarterCrowded(v,position))continue;  // ↳ Ausschließlich die Darstellung zurücknehmen, nie den Weg eines Kunden verändern
                if(!walkersByHome.TryGetValue(route.Home,out var view)){  // ↳ Die Figur erst beim ersten Sichtkontakt erzeugen
                    var model=new Person{Name="Spaziergang"+route.Home,Visible=false};  // ↳ Keine zusätzliche handelnde Person in der Simulation
                    AddChild(model);model.Build((route.Home&1)!=0,route.Home+6);  // ↳ Eigene stabile Ausstattung nach den sechs Hoffiguren
                    walkersByHome.Add(route.Home,view=new(model));  // ↳ Figur für spätere Besuche behalten
                }  // ↳ Ende des einmaligen Aufbaus
                var body=view.Model;  // ↳ Die Animation bleibt bei derselben Person
                bool moving=body.Visible&&dt>0&&!paused;  // ↳ Nach einem Szenensprung direkt neu ausrichten
                if(moving&&route.Walking)view.Metres+=body.Position.DistanceTo(position);  // ↳ Gang an tatsächliche Weglänge statt Bildrate koppeln
                float yaw=Mathf.Atan2(route.Facing.X,route.Facing.Y);  // ↳ Vorwärtsachse der Figur ist die positive Z-Achse
                if(moving)yaw=Mathf.RotateToward(body.Rotation.Y,yaw,dt*7.45f);  // ↳ Wie die Hoffiguren in die nächste Gasse drehen
                else if(paused&&dt>0&&body.Visible)yaw=body.Rotation.Y;  // ↳ Keine Drehung während der Pause
                body.Position=position;body.Rotation=new(0,yaw,0);  // ↳ Position und Blick in Weltkoordinaten übernehmen
                var local=centre.ToLocal(position);  // ↳ Regenkleidung nur unter freiem Himmel
                bool roof=local.X is >=43 and <=61&&local.Z is >=-12 and <7;  // ↳ Die Außenregale liegen außerhalb der Verkaufshalle
                body.WalkQuarter(clock,view.Metres,route.Walking,!roof&&v.F.Weather is "rain" or "snow");  // ↳ Gang und Witterung ohne Arbeitsauftrag
                view.Seen=true;QuarterCount++;  // ↳ Den Platz für weitere sichtbare Figuren vormerken
            }  // ↳ Ende der aktuellen Tageswege
        }  // ↳ Ende der Nahansicht
        foreach(var view in walkersByHome.Values)if(view.Model.Visible!=view.Seen)view.Model.Visible=view.Seen;  // ↳ Nur beim Wechsel der Sichtbarkeit den Modellbaum umschalten
        return sliding;  // ↳ Das Öffnen übernimmt die vorhandene Schiebetür
    }  // ↳ Ende der Vierteldarstellung
}  // ↳ Ende der Weltansicht

public partial class Person  // ↳ Vorhandenes Figurenmodell für die ebenen Viertelwege
{  // ↳ Beginn der Animation
    internal void WalkQuarter(float time,float metres,bool walking,bool rain){  // ↳ Kein Werkzeug, Einkauf oder Feldauftrag
        Rainwear(rain);  // ↳ Dieselbe Regenjacke wie bei den Dorfbewohnern
        Pose(time,metres,walking?"walk":"idle",0);  // ↳ Der pausierbare Weltzeiger steuert Blick, Schritte und Standbewegung
    }  // ↳ Ende der Gehbewegung
}  // ↳ Ende der Figur
