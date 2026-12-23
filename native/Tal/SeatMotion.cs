using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Person  // ↳ Definiert die Klasse Person
{  // ↳ Beginn von Person
    // A break belongs to the work animation, like the step to the tap. The path ends
    // at the entrance. The figure crosses the paving, sits down sideways and returns.
    // Every phase follows the order progress, so a reloaded break resumes in the same pose.
    const float SeatWalk=.085f,SeatLower=.05f,HipAboveSeat=.085f;  // ↳ Legt SeatWalk, SeatLower, HipAboveSeat vom Typ float an
    float seat,seatIn,seatApproach,seatHeading,seatHold,deck,deckHeight,seatLift;  // ↳ Sitzanteil, Antritt, Weg, Blick, Haltung, Pflaster und seine Höhe, dazu die Sitzhöhe eines Möbels über dem Gartenstuhl.
    internal bool Seated=>seat>.98f;  // ↳ Seated liefert seat>.98f
    internal float SeatShare=>seat;  // ↳ SeatShare liefert seat
    internal float HipHeight=>hips.Position.Y;  // ↳ HipHeight liefert hips.Position.Y
    internal Vector3 BootSole(int side)=>Transform*(sides[side].Boot.Transform*new Vector3(0,-.091f,.061f));  // ↳ BootSole liefert Transform*(sides[side].Boot.Transform*new…
    // The way from the entrance to the chair depends only on the order, so the camera
    // and the name plate find the drawn figure without asking the model.
    internal readonly record struct SeatRoute(Site Place,Basis Frame,Vector3 Beside,Vector3 Chair,float Facing,float Progress,float Lift=0){  // ↳ Lift hebt die Sitzfläche eines Möbels im Eigenheim über die des Gartenstuhls.
        internal float In=>Smooth(Progress/SeatWalk)*Smooth((1-Progress)/SeatWalk);  // ↳ In liefert Smooth(Progress/SeatWalk)*Smooth(…
        internal float Down=>Smooth((Progress-SeatWalk)/SeatLower)*Smooth((1-Progress-SeatWalk)/SeatLower);  // ↳ Down liefert Smooth((Progress-SeatWalk)/SeatLower…
        internal Vector3 Point(Vector3 at)=>at.Lerp(Beside,In).Lerp(Chair,Down);  // ↳ Point liefert at.Lerp(Beside,In).Lerp(Chair,Down)
    }  // ↳ Ende von SeatRoute
    internal static SeatRoute? Break(Valley v,Agent a){  // ↳ Definiert Break mit Rückgabetyp SeatRoute?
        if(HomeSeat(v,a) is {} home)return home;  // ↳ Stuhl am Esstisch oder Sessel im Eigenheim (BP-021.41).
        if(a.Next!=null||a.Action!="sit"||a.Jobs.FirstOrDefault() is not {Tool:"sit"} job||  // ↳ Liefert null, falls a.Next!=null||a.Action!="sit"||a.Jobs…
            v.By(job.Id) is not {Kind:"terrace",Owner:0} table||a.At!=job.Goal)return null;  // ↳ Die Kennung bleibt am Tisch, der Antritt liegt am Ziel des Auftrags.
        int number=v.OccupiedChair(table);if(number is not (1 or 2))return null;  // ↳ Dieselbe Nummer gilt beim Ankommen und nach dem Laden.
        if(table.ChairColours.InStore(number))return null;  // ↳ Keine Sitzanimation auf einem eingelagerten Stuhl.
        var place=table.ChairColours.OnDeck(number)?table:v.FurnitureLocation(table,number);  // ↳ Für den üblichen Tischplatz entfällt die Suche nach einem Außenstandort.
        if(place.Door!=job.Goal||place.Id!=(table.ChairColours.Garden(number)??table.Id))return null;  // ↳ Niemals beim falschen Stuhl oder am alten Standort einblenden.
        var frame=new Basis(Up,Mathf.DegToRad(-place.Degrees));  // ↳ Initialisiert frame mit ein neues Objekt vom Typ Basis
        if(place.Kind=="chair"){  // ↳ Auf der Wiese bildet die Stuhlmitte selbst den Modellursprung.
            var pivot=WorldView.Locate(place);  // ↳ Die Höhe wird beim Bodenkontakt ergänzt.
            var front=pivot+frame.Z*.5f;  // ↳ Vom Zugang zur Mitte der Vorderkante der einen Meter tiefen Stellfläche gehen.
            var hip=pivot-frame.Z*(float)ChairPosition.HipBack;  // ↳ Das Becken bleibt wie beim Tischstuhl leicht hinter der Sitzmitte.
            return new(place,frame,front,hip,Mathf.Atan2(frame.Z.X,frame.Z.Z),(float)(a.Work/Valley.Length(job)));  // ↳ Beim Aufstehen rückwärts über dieselbe Vorderkante zur Zielzelle gehen.
        }  // ↳ Ende der freien Sitzlage.
        var position=place.ChairColours.Position(number);  // ↳ Verwendet die gleiche Geometrie wie die Prüfung des Einstiegswegs.
        var chairFrame=frame*Architecture.ChairFrame(place.ChairColours,number);  // ↳ Erst den Stuhl, dann die ganze Terrasse drehen.
        var centre=WorldView.Locate(place)+frame*(Architecture.TerraceTable with{Y=0});  // ↳ Die Höhe erhält die Figur getrennt über Pflaster und Sitzfläche.
        Vector3 ToWorld(double x,double z)=>centre+frame*new Vector3((float)x,0,(float)z);  // ↳ Beide Wegpunkte sind relativ zur Tischachse gespeichert.
        var chair=ToWorld(position.HipX,position.HipZ);  // ↳ Die Hüfte sitzt wie bisher etwas hinter der Stuhlmitte.
        var beside=ToWorld(position.BesideX(number),position.BesideZ(number));  // ↳ Hin- und Rückweg berühren denselben geprüften Punkt neben dem Sitz.
        return new(place,frame,beside,chair,Mathf.Atan2(chairFrame.Z.X,chairFrame.Z.Z),(float)(a.Work/Valley.Length(job)));  // ↳ Antritt und Rückweg folgen demselben gespeicherten Arbeitsfortschritt.
    }  // ↳ Ende von Break
    // Sitzplatz im Eigenheim (BP-021.41): Essen am Tisch und Lesen im Sessel oder auf dem Sofa. Die Figur tritt vom Platz an der
    // Bedienseite an die Vorderkante, setzt sich mit Blick in die Richtung des Stücks und steht zum Ende der Pause wieder auf.
    // Ein Stuhl ist selbst der Platz, beim Sessel liegt der Platz davor. Der Fortschritt folgt dem Auftrag wie bei der Gartenpause.
    // Oben im Haus (BP-021.31) beginnt die Pause erst nach dem Weg die Treppe hinauf und endet vor dem Weg hinab (StairMotion.cs).
    static SeatRoute? HomeSeat(Valley v,Agent a){  // ↳ Weg und Sitzlage nur aus Auftrag und Grundriss.
        if(a.Next!=null||a.Action is not ("dine" or "read")||a.Jobs.FirstOrDefault() is not {Piece:>0} job||a.At!=job.Goal||  // ↳ Erst am Platz und bei laufender Pause.
            v.OwnHouse is not {House:{} plan} home||job.Id!=home.Id||plan.Item(job.Piece) is not {} piece)return null;  // ↳ Nur ein Stück des gebauten Hauses.
        double from=Valley.ClimbSeconds(job),stay=Valley.Length(job)-2*from;  // ↳ Weg hinauf und Dauer am Platz, im Erdgeschoss die ganze Pause.
        if(stay<=0||a.Work<from||a.Work>from+stay||(job.Climb>0?plan.UseSpot(piece):job.Goal) is not Cell spot)return null;  // ↳ Auf der Treppe kein Sitzweg, oben gilt der Platz im Geschoss des Stücks.
        var front=piece.Facing switch{1=>Vector3.Right,2=>Vector3.Forward,3=>Vector3.Left,_=>Vector3.Back};  // ↳ Vorderseite: 0 Süd, 1 Ost, 2 Nord, 3 West.
        var cell=piece.Covers(spot)?spot:new Cell(spot.X-(int)front.X,spot.Z-(int)front.Z);  // ↳ Sitzzelle am Platz, beim Sofa der Platz vor dem Platz.
        var centre=new Vector3(cell.X+.5f,0,cell.Z+.5f);  // ↳ Mitte des Sitzes, die Höhe ergänzt der Bodenkontakt.
        float top=piece.Kind.Form switch{"barhocker"=>.78f,"pouf"=>.4f,"sitzsack"=>.36f,"stuhl" or "sprossenstuhl" or "hocker"=>.47f,"schaukelstuhl"=>.46f,"chaiselongue"=>.48f,_=>.51f};  // ↳ Sitzhöhe wie im Möbelmodell.
        float step=cell==spot?.2f:.42f;  // ↳ Auf dem Stuhl vor die Sitzfläche treten, vor dem Sessel bis an seine Vorderkante.
        return new(home,Basis.Identity,centre+front*step,centre-front*(float)ChairPosition.HipBack,Mathf.Atan2(front.X,front.Z),(float)((a.Work-from)/stay),top-Architecture.TerraceSeatTop);  // ↳ Antritt, Hüfte hinter der Sitzmitte, Blick nach vorn.
    }  // ↳ Ende von HomeSeat
    // Where the figure is drawn: on the way to the chair during a break, otherwise at its logical place.
    internal static Vector3 Drawn(Valley v,Agent a){  // ↳ Auf dem Weg zum Stuhl, auf der Treppe und oben im Eigenheim, sonst am logischen Ort.
        if(Stairway(v,a) is {} way){var at=way.Point;if(!way.Moving&&Break(v,a) is {} seat)at=seat.Point(at);return at+Vector3.Up*way.Floor;}  // ↳ Oben um die Höhe des Bodens über dem Hausboden versetzt (BP-021.31).
        return Break(v,a) is {} route?route.Point(WorldView.Locate(a)):WorldView.Locate(a);  // ↳ Sonst wie bisher, die Höhe ergänzt der Bodenkontakt.
    }  // ↳ Ende von Drawn
    bool SeatStep(Valley v,Agent a,ref Vector3 at){  // ↳ Definiert SeatStep mit Rückgabetyp bool
        seat=seatIn=seatApproach=seatHold=deck=deckHeight=seatLift=0;  // ↳ Ohne Pause steht die Figur auf dem Boden.
        if(Break(v,a) is not {} route)return false;  // ↳ Liefert false, falls Break(v,a) is not {} route
        var place=route.Place;  // ↳ Initialisiert place mit route.Place
        seatIn=route.In;seat=route.Down;  // ↳ Setzt seatIn auf route.In
        seatApproach=at.DistanceTo(route.Beside);  // ↳ Setzt seatApproach auf at.DistanceTo(route.Beside)
        var position=route.Point(at);  // ↳ Initialisiert position mit route.Point(at)
        if(place.Kind==Valley.HouseKind){  // ↳ Im Eigenheim steht das Möbel auf dem Boden des Hauses.
            deck=seat;seatLift=route.Lift;  // ↳ Kein Pflaster, nur die Sitzhöhe des Stücks.
        }else if(place.Kind=="chair"){  // ↳ Der Gartenstuhl hat weder Terrassenpflaster noch eine erhöhte Standplatte.
            deck=seat;  // ↳ Erst beim Hinsetzen zum Boden unter dem Stuhl überblenden.
            float groundHere=floor?.WalkingHeight(position.X,position.Z)??(float)v.Elevation(position.X,position.Z);  // ↳ Die Figur steht zunächst auf derselben Laufhöhe wie beim Antritt.
            deckHeight=(float)v.Elevation((float)place.X,(float)place.Z)-groundHere;  // ↳ Die Hüfte und beide Sohlen beziehen sich auf die tatsächliche Standhöhe am Modellmittelpunkt.
        }else{  // ↳ Am Tisch bleiben die bisherigen Pflasterkanten und die Deckhöhe maßgeblich.
            var local=route.Frame.Inverse()*(position-WorldView.Locate(place));  // ↳ Den Eintritt relativ zur gedrehten Terrasse messen.
            var half=Architecture.TerraceSpan*.5f;  // ↳ Halbe Abmessungen der Terrasse.
            deck=Smooth((half.Y+.1f-MathF.Abs(local.Z))/.24f)*Smooth((half.X+.105f-MathF.Abs(local.X))/.24f);  // ↳ Beim Betreten des Pflasters die Höhe weich überblenden.
            float ground=floor?.Contact(position.X,position.Z)??(float)v.Elevation(position.X,position.Z);  // ↳ Boden unter der Figur am Tisch.
            deckHeight=(float)v.Elevation(place.X,place.Z)+Architecture.TerraceTable.Y-ground;  // ↳ Nur die Terrasse hebt den Stuhl um die Höhe ihres Pflasters an.
        }  // ↳ Beide Varianten teilen sich den Ablauf für Hinsetzen und Aufstehen.
        var way=route.Progress<.5f?route.Beside-at:at-route.Beside;  // ↳ Initialisiert way mit je nach route.Progress<.5f entweder route.Beside-at oder at-route.Beside
        seatHeading=Mathf.LerpAngle(Mathf.Atan2(way.X,way.Z),route.Facing,seat);  // ↳ Setzt seatHeading auf Mathf.LerpAngle(Mathf.Atan2(way.X,way.Z)…
        seatHold=Smooth(seatIn*5);  // ↳ Setzt seatHold auf Smooth(seatIn*5)
        at=position;  // ↳ Setzt at auf position
        return true;  // ↳ Liefert true
    }  // ↳ Ende von SeatStep
    // The body turns with the path and then with the chair, independent of the general work heading.
    void SeatHeading(ref float walkMetres,ref float walking){  // ↳ Definiert die Aktion SeatHeading
        if(seatHold<=0)return;  // ↳ Beendet den Aufruf, falls seatHold<=0
        Rotation=new(0,Mathf.LerpAngle(Rotation.Y,seatHeading,seatHold),0);  // ↳ Setzt Rotation auf eine neue Instanz mit (0,Mathf.LerpAngle(Rotation.Y,seatHeading…
        walkMetres+=seatApproach*seatIn;  // ↳ Ergänzt walkMetres um seatApproach*seatIn
        walking=MathF.Sin(seatIn*MathF.PI)*(1-seat);  // ↳ Setzt walking auf MathF.Sin(seatIn*MathF.PI)*(1-seat)
    }  // ↳ Ende von SeatHeading
    void SeatHips(ref Vector3 origin,ref Basis waist,float breath){  // ↳ Definiert die Aktion SeatHips
        if(deck<=0)return;  // ↳ Beendet den Aufruf, falls deck<=0
        origin.Y+=deckHeight*deck;  // ↳ Ergänzt origin.Y um deckHeight*deck
        if(seat<=0)return;  // ↳ Beendet den Aufruf, falls seat<=0
        origin=origin.Lerp(new(0,deckHeight+Architecture.TerraceSeatTop+seatLift+HipAboveSeat+.003f*breath,0),seat);  // ↳ Becken auf der Sitzfläche, im Eigenheim um die Höhe des Möbels versetzt.
        waist=waist.Slerp(Pitch(-.11f),seat);  // ↳ Setzt waist auf waist.Slerp(Pitch(-.11f),seat)
    }  // ↳ Ende von SeatHips
    Vector3 SeatFoot(int side,Vector3 ankle)=>seat<=0?ankle:ankle.Lerp(new(side*.105f,.091f,.3f),seat);  // ↳ SeatFoot liefert je nach seat<=0 entweder ankle oder ankle.Lerp(new…
    Vector3 SeatHand(int side,Vector3 origin,Vector3 palm)=>seat<=0?palm:palm.Lerp(origin+new Vector3(side*.118f,.088f,.245f),seat);  // ↳ SeatHand liefert je nach seat<=0 entweder palm oder palm.Lerp(origin…
    float SeatFloor(float ground)=>deck<=0?ground:Mathf.Lerp(ground,deckHeight,deck);  // ↳ SeatFloor liefert je nach deck<=0 entweder ground oder Mathf.Lerp(ground…
}  // ↳ Ende von Person
