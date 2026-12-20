using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> WorkChecks(){  // ↳ Definiert WorkChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        phase="Arbeitsplan";  // ↳ Setzt phase auf "Arbeitsplan"
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        var beds=new Cell[]{new(7,4),new(-8,0),new(6,0),new(-8,4)};  // ↳ Initialisiert beds mit new Cell[]{new(7,4),new(-8,0),new(6,0),new…
        foreach(var c in beds)Must(V.Order("hoe",c).Ok,"Beetplanung");  // ↳ Verarbeitet jedes c aus beds
        var before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Schnell jobs");yield return 0;  // ↳ Löst „Schnell jobs“ im Test aus
        Hit("Gartenroute");yield return 0;  // ↳ Löst „Gartenroute“ im Test aus
        Must(Panel=="route"&&Frozen,"Planung hält an");Simulate(.5f);  // ↳ Prüft „Planung hält an“
        for(int n=1;n<=4;n++){Hit("Station "+n);yield return 0;}  // ↳ Wiederholt den Schritt, solange n<=4
        Hit("Station 2");yield return 0;  // ↳ Löst „Station 2“ im Test aus
        Hit("Früher");yield return 0;  // ↳ Löst „Früher“ im Test aus
        Hit("Auslassen");yield return 0;  // ↳ Löst „Auslassen“ im Test aus
        Hit("Zurücksetzen");yield return 0;  // ↳ Löst „Zurücksetzen“ im Test aus
        Hit("Kürzere Route suchen");yield return 0;yield return 0;Shot("gartenroute");  // ↳ Löst „Kürzere Route suchen“ im Test aus
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Vorschau verändert Welt");  // ↳ Prüft „Vorschau verändert Welt“
        Hit("Verwerfen");yield return 0;Must(!Frozen&&V.Player.Jobs[0].Goal==beds[0],"verwerfen");  // ↳ Löst „Verwerfen“ im Test aus
        Hit("Gartenroute");yield return 0;Hit("Kürzere Route suchen");yield return 0;  // ↳ Löst „Gartenroute“ im Test aus
        Hit("Übernehmen");yield return 0;  // ↳ Löst „Übernehmen“ im Test aus
        Must(V.Player.Jobs.Count==4&&V.Player.Jobs[0].Goal==beds[1]&&!Frozen,"übernehmen");  // ↳ Prüft „übernehmen“
        var point=World.Target;float oldYaw=World.Yaw,radius=World.Distance;  // ↳ Initialisiert point mit World.Target
        GD.Print("OK GARTENROUTE · Pause, Kartenziel, Umstellen, Auslassen, Zurücksetzen, Verwerfen, Übernehmen");  // ↳ Gibt "OK GARTENROUTE · Pause,… aus
        void Seek(string action,double fraction){  // ↳ Definiert die lokale Funktion Seek
            for(int i=0;i<2000;i++){  // ↳ Wiederholt den Schritt, solange i<2000
                var a=V.Player;  // ↳ Initialisiert a mit V.Player
                if(a.Action==action&&a.Work>=Valley.Length(a.Jobs[0])*fraction)return;  // ↳ Beendet den Aufruf, falls a.Action==action&&a.Work>=Valley.Length…
                V.Advance(.0125);  // ↳ Rückt die Simulation um .0125 vor
                World.Display(V,.0125f,false);  // ↳ Ruft World.Display auf
            }  // ↳ Ende von Zählschleife
            throw new InvalidOperationException("Arbeit nicht erreicht "+action);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
        }  // ↳ Ende von Seek
        Seek("hoe",.257);  // ↳ Ruft Seek auf
        Hit("Nahansicht 0");yield return 0;yield return 0;  // ↳ Löst „Nahansicht 0“ im Test aus
        var worker=World.Actor(V.Player);  // ↳ Initialisiert worker mit World.Actor(V.Player)
        Must(World.InCloseUp&&World.Distance<5&&worker.Specks>0,"Nahansicht der Hacke");  // ↳ Prüft „Nahansicht der Hacke“
        Shot("lockern");  // ↳ Ruft Shot mit "lockern" auf
        KeyPress(Shortcut("track"));yield return 0;  // ↳ Ruft KeyPress mit Shortcut("track") auf
        Must(!World.Follow&&World.Target.DistanceTo(point)<.002f&&World.Distance==radius&&World.Yaw==oldYaw,"Ansicht wiederherstellen");  // ↳ Prüft „Ansicht wiederherstellen“
        Drain();  // ↳ Ruft Drain auf
        Must(V.Order("sow",beds[2],"radish",1).Ok,"Dichte Saat");  // ↳ Prüft „Dichte Saat“
        yield return 0;Seek("sow",.884);  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Folgen 0");yield return 0;yield return 0;  // ↳ Löst „Folgen 0“ im Test aus
        Must(worker.Phase>.88f&&worker.Phase<.91f&&worker.Specks>0,"Aussaat folgt der Dichte");  // ↳ Prüft „Aussaat folgt der Dichte“
        Shot("aussaat");  // ↳ Ruft Shot mit "aussaat" auf
        Drain();yield return 0;  // ↳ Ruft Drain auf
        var water=beds[2];  // ↳ Initialisiert water mit beds[2]
        Hit("Gießen");yield return 0;  // ↳ Löst „Gießen“ im Test aus
        Hit("Nach Bedarf");yield return 0;  // ↳ Löst „Nach Bedarf“ im Test aus
        Must(IrrigationGoal==0&&!V.Busy,"Vorgabe ist keine Buchung");  // ↳ Prüft „Vorgabe ist keine Buchung“
        Hit("Voll gießen");yield return 0;  // ↳ Löst „Voll gießen“ im Test aus
        Must(IrrigationGoal==100,"Vorrat wiederherstellen");Open("");  // ↳ Prüft „Vorrat wiederherstellen“
        Must(V.Order("water",water).Ok,"Beet gießen");  // ↳ Prüft „Beet gießen“
        KeyPress(Shortcut("track"));yield return 0;  // ↳ Ruft KeyPress mit Shortcut("track") auf
        Hit("Schnell jobs");yield return 0;Hit("Gartenroute");yield return 0;yield return 0;Shot("wasserweg");  // ↳ Löst „Schnell jobs“ im Test aus
        var planned=V.Player.Jobs.Single();  // ↳ Initialisiert planned mit den eindeutigen Treffer aus V.Player.Jobs
        Hit("Gießmenge");yield return 0;Hit("Nach Bedarf");yield return 0;  // ↳ Löst „Gießmenge“ im Test aus
        Must(planned==V.Player.Jobs.Single()&&V.S.Water.Total==0,"Unverbindliche Dosis");  // ↳ Prüft „Unverbindliche Dosis“
        Hit("Zur Route");yield return 0;Hit("Zurücksetzen");yield return 0;  // ↳ Löst „Zur Route“ im Test aus
        Hit("Gießmenge");yield return 0;Hit("Nach Bedarf");yield return 0;Shot("giessplan");  // ↳ Löst „Gießmenge“ im Test aus
        Hit("Übernehmen");yield return 0;  // ↳ Löst „Übernehmen“ im Test aus
        Must(V.Player.Jobs.Single().WaterTarget==0&&V.WaterRequired(planned)>V.WaterRequired(V.Player.Jobs.Single()),"Sparsame Dosis");  // ↳ Prüft „Sparsame Dosis“
        KeyPress(Key.Escape);yield return 0;Must(!Frozen&&Panel=="","Escape");  // ↳ Ruft KeyPress mit Key.Escape auf
        Seek("water",.45);  // ↳ Ruft Seek auf
        Hit("Folgen 0");yield return 0;yield return 0;  // ↳ Löst „Folgen 0“ im Test aus
        Must(worker.Dose>0&&worker.Specks>=56&&worker.FirstDrop.IsFinite()&&worker.FirstDrop.Y>.15f,"Gießstrahl");  // ↳ Prüft „Gießstrahl“
        decimal spent=worker.Dose;  // ↳ Initialisiert spent mit worker.Dose
        var drop=worker.FirstDrop;var pose=worker.Transform;  // ↳ Initialisiert drop mit worker.FirstDrop
        World.Display(V,.21f,true);  // ↳ Ruft World.Display auf
        Must(drop.IsEqualApprox(worker.FirstDrop)&&pose.IsEqualApprox(worker.Transform),"Stillstand");  // ↳ Prüft „Stillstand“
        Shot("giessen");V.Advance(.123);yield return 0;  // ↳ Ruft Shot mit "giessen" auf
        Must(drop.DistanceTo(worker.FirstDrop)>.01f,"bewegter Gießstrahl");  // ↳ Prüft „bewegter Gießstrahl“
        var halfway=ValleyStore.Encode(V);  // ↳ Initialisiert halfway mit ValleyStore.Encode(V)
        LoadWorld(ValleyStore.Decode(halfway));yield return 0;  // ↳ Ruft LoadWorld auf
        Hit("Folgen 0");yield return 0;  // ↳ Löst „Folgen 0“ im Test aus
        Must(World.Actor(V.Player).Specks>0,"nach Laden");  // ↳ Prüft „nach Laden“
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(World.Actor(V.Player).Specks==0&&V.S.Water.Total==spent,"nur eine Entnahme");  // ↳ Prüft „nur eine Entnahme“
        Must(V.Build("path",new(2,2)).Ok,"Weg anlegen");  // ↳ Prüft „Weg anlegen“
        float max=0;  // ↳ Initialisiert max mit 0
        for(int i=0;i<100;i++){  // ↳ Wiederholt den Schritt, solange i<100
            float x=1.5f+i*.01f;  // ↳ Initialisiert x mit 1.5f+i*.01f
            max=Math.Max(max,Math.Abs(World.Contact(x+.01f,2.5f)-World.Contact(x,2.5f)));  // ↳ Setzt max auf den größeren Wert aus (max,Math.Abs(World.Contact(x+.01f,2.5f…
        }  // ↳ Ende von Zählschleife
        Must(max<.004f&&World.Contact(2.5f,2.5f)>.07f&&World.Contact(1.5f,2.5f)==0,"Wegübergang");  // ↳ Prüft „Wegübergang“
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        foreach(var frame in GradeChecks())yield return frame;  // ↳ Echte Böschung und Lasten zusätzlich zur flachen Wegprobe.
        GloveChecks();  // ↳ Die echte Nahansicht und die vollständige Gelenkmessung gehören zur selben Probe.
        GD.Print("OK HANDARBEIT · Nahansicht, Rückkehr, Hacke, dichte Saat, Gießstrahl, Pause, Laden und 100 Wegproben");  // ↳ Gibt "OK HANDARBEIT · Nahansicht,… aus
    }  // ↳ Ende von WorkChecks
    IEnumerable<int> GradeChecks(){  // ↳ Steile Kanten mit den Bewegungsformen aus dem Spiel vergleichen.
        LoadWorld(Valley.Create(263));V.F.Money=100;  // ↳ Derselbe Hof wie beim Versetzen der Leuchte auf dem Plateau.
        Must(V.OrderEarth(new("raise",new(0,0),new(1,1),4)).Ok,"Böschung aufschütten");Drain();  // ↳ Das Gelände selbst wendet die Steigungsgrenze an.
        Must(V.Order("fill",V.Well.At).Ok,"Volle Gießkanne für den Rückweg");Drain();  // ↳ Nur der eigene Brunnen füllt die Kanne.
        var saved=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(saved));  // ↳ Die Probe beginnt nach dem echten Laden.
        World.Focus(new(0,0,1),6);World.Camera(V,0,true);yield return 0;  // ↳ Mit der nahen Darstellung und dem tatsächlichen Boden messen.
        Must(V.S.Water.Can==V.S.Water.LitresPerCan&&Math.Abs(V.Elevation(1,1)-.4)<.001,"Höhe und Füllstand");  // ↳ Testgelände und Last vor Beginn sichern.
        float sink=0,hover=0,stretch=0,loadError=0;int poses=0,stands=0;  // ↳ Alle Extremwerte über Richtungen und Lasten sammeln.
        foreach(var mode in new[]{"walk","carry_can","hand","basket","barrow"}){  // ↳ Freier Gang, Kanne, beide Korbgrößen und volle Karre.
            var actor=new Person();World.AddChild(actor);actor.Build(true,3);actor.QueueFree();  // ↳ Eine Figur je Gangart im selben Bild und mit derselben Kleidung.
            var contacts=actor.SoleMesh();Must(contacts.Length>=30,"Sohlen- und Absatzprofil");  // ↳ Echte untere Eckpunkte des Schuhnetzes.
            for(int turn=0;turn<8;turn++){  // ↳ Aufwärts, abwärts, quer und diagonal über die Böschung.
                float yaw=Mathf.Tau*turn/8;var heading=new Vector3(Mathf.Sin(yaw),0,Mathf.Cos(yaw));  // ↳ Gleichmäßig verteilte Blickrichtungen.
                for(int step=0;step<=40;step++){  // ↳ Ein vollständiger Doppelschritt plus Übergänge.
                    float distance=step*.04f;var at=new Vector3(-.35f,0,.45f)+heading*(distance-.8f);  // ↳ Rund um die obere und untere Geländekante.
                    actor.Place(World,at);actor.Prepare(V,V.Player,heading,0,false);  // ↳ Die Last wird im Spiel erst nach der Richtung aufgebaut.
                    actor.Barrow(mode=="barrow",V.Map);  // ↳ Bei einer vollen Karre den Radstand am Boden nachführen.
                    int units=mode switch{"hand"=>Valley.HandLimit,"basket"=>Valley.BasketLimit,"barrow"=>Valley.BarrowLimit,_=>0};  // ↳ Volles zugelassenes Volumen des jeweiligen Trägers.
                    if(units>0)actor.Cargo("carrot",units,mode!="hand");  // ↳ Einschließlich beider Körbe auf der Karre.
                    actor.WaterMotion(V,null,mode=="carry_can");  // ↳ Die Kanne trägt ihren gespeicherten Wasserstand.
                    actor.Pose(1+distance, distance,units>0?"carry":mode,0);poses++;  // ↳ Der Schritt hängt an der Strecke, unabhängig von der Bewegungsrichtung.
                    float expected=mode=="walk"?0:mode=="carry_can"?.84f:1;  // ↳ Das erste Bild nach Laden muss bereits die passende Last darstellen.
                    loadError=Math.Max(loadError,Math.Abs(actor.VisibleEffort-expected));  // ↳ Auch ein einzelner Schritt mit übernommener Vorlast fällt auf.
                    actor.TestSoles(contacts,ref sink,ref hover,ref stretch,ref stands);  // ↳ Gleiche Grenzwerte über alle Richtungen.
                }  // ↳ Ende des Doppelschritts.
            }  // ↳ Ende der Richtungen.
        }  // ↳ Ende der Lasten.
        Must(stands>700&&sink<.002f&&hover<.002f&&stretch<.002f&&loadError<.001f,$"Bodenkontakt {stands}, Einsinken {sink}, Luft {hover}, Knöchel {stretch}, Last {loadError}");  // ↳ Zwei Millimeter Spiel an den gemessenen Sohlenkanten.
        GD.Print($"OK HANGSCHRITT · {poses} Lagen, {stands} Standkontakte, Tiefe {sink*1000:F2} mm, Luft {hover*1000:F2} mm, Gelenkfehler {stretch*1000:F2} mm, acht Richtungen und fünf Lastfälle");  // ↳ Reproduzierbare Geometrie getrennt von der Sichtprobe ausweisen.
    }  // ↳ Ende von GradeChecks.

    void GloveChecks(){  // ↳ Abstände am tatsächlichen Netz prüfen, unabhängig vom Blickwinkel.
        float largest=0,bendMin=180,bendMax=0,clearance=1;int count=0;  // ↳ Werte in Metern und Grad sammeln.
        var checkedFists=new HashSet<Mesh>();  // ↳ Einmal pro starrer Geometrie alle Dreieckskanten prüfen.
        foreach(bool male in new[]{false,true}){  // ↳ Beide Schulterbreiten über denselben Ablauf führen.
            var worker=new Person();World.AddChild(worker);worker.Build(male,2);worker.QueueFree();  // ↳ Eigenes Modell pro Körperform ohne Veränderung des laufenden Auftrags.
            foreach(var name in new[]{"hoe","water","fill","store","hen_water","carry_can","hold_can","mow","prune","nurse"}){  // ↳ Alle Werkzeuge mit zwei festen Griffen.
                for(int i=0;i<=48;i++){  // ↳ Einschließlich Übernahme und Ablegen.
                    worker.Pose(1+count++*.04f,i*.04f,name,i/48f);  // ↳ Gleiche Phasenauflösung wie bei der bisherigen Griffprobe.
                    worker.CheckPalm(name,checkedFists,ref largest,ref bendMin,ref bendMax,ref clearance);  // ↳ Beide Kontaktpunkte am gezeichneten Modell kontrollieren.
                    Must(worker.GripError(name)<.001f&&worker.PoseFinite,$"Gelenke bei {name} in Schritt {i}");  // ↳ Auch das bisherige Unterarmziel muss erreichbar bleiben.
                }  // ↳ Ende der Phasen.
            }  // ↳ Ende der Geräte.
            worker.Pose(1+count*.04f,0,"idle",0);Must(worker.FreeHands,"Alle Finger beim Ablegen freigeben");  // ↳ Keine doppelt sichtbare Hand beim Wechsel.
        }  // ↳ Ende der Körperformen.
        Must(checkedFists.Count==8&&largest<.001f&&clearance>=-.0001f&&clearance<.003f&&bendMin>5&&bendMax<164,$"Finger {checkedFists.Count} · Achse {largest} · Luft {clearance} · Ellbogen {bendMin} bis {bendMax}");  // ↳ Ein ausgestreckter oder vollständig eingeklappter Arm gilt als Fehler.
        GD.Print($"OK FINGERGRIFF · {count} Haltungen, {checkedFists.Count} Handschuhe, Achsfehler {largest*1000:F3} mm, Freiraum {clearance*1000:F2} mm, Ellbogen {bendMin:F1} bis {bendMax:F1} Grad");  // ↳ Echte Messwerte anstelle einer persönlichen Sichtabnahme.
    }  // ↳ Ende von GloveChecks.
}  // ↳ Ende der Bedienprobe.

public partial class Person  // ↳ Geometrie der realen Finger und Arme für den isolierten Lauf prüfen.
{  // ↳ Beginn der Netzprüfung.
    internal float VisibleEffort=>effort;  // ↳ Der in der tatsächlichen Körperhaltung verwendete Lastanteil.
    internal Vector3[] SoleMesh()=>((MeshInstance3D)sides[0].Boot).Mesh.GetFaces().Where(p=>p.Y<-.09099f).Distinct().ToArray();  // ↳ Das Schuhnetz ist unabhängig von den Stützpunkten der Bodenprüfung.
    internal void TestSoles(Vector3[] contacts,ref float sink,ref float hover,ref float stretch,ref int stands){  // ↳ Ein Doppelschritt prüft die Sohlen beider Beine.
        foreach(var leg in sides){  // ↳ Auch den gerade schwingenden Fuß auf Durchdringung prüfen.
            var pose=leg.Boot.Transform;float gap=float.PositiveInfinity;  // ↳ Abstand der am weitesten unten liegenden Profilstelle.
            foreach(var contact in contacts){  // ↳ Absatz und vorderer Ballen teilen die tatsächliche Spieloberfläche.
                var point=pose*contact;gap=Math.Min(gap,point.Y-LocalFloor(point));  // ↳ Nach der vollständigen Fußdrehung nachmessen.
            }  // ↳ Ende der Sohlenprüfung.
            sink=Math.Max(sink,-gap);  // ↳ Auch die Außenkante darf nicht im Gelände verschwinden.
            if(leg.Stance){stands++;hover=Math.Max(hover,gap);}  // ↳ Nur das Standbein muss aufliegen.
            stretch=Math.Max(stretch,(leg.Shin.Transform*new Vector3(0,-.443f,0)).DistanceTo(pose.Origin));  // ↳ Keine Lücke am Knöchel durch eine zu große Schritthöhe.
        }  // ↳ Ende der beiden Seiten.
    }  // ↳ Ende von TestSoles.
    internal bool FreeHands=>palms.All(p=>p is {Visible:false})&&wrists.All(w=>w is {Visible:false});  // ↳ Gehende Figuren dürfen keine zusätzliche Faust zeigen.
    internal void CheckPalm(string action,HashSet<Mesh> seen,ref float error,ref float low,ref float high,ref float gap){  // ↳ Gelenke auf beiden Seiten auswerten.
        for(int i=0;i<2;i++){  // ↳ Linker und rechter Griff haben verschiedene Richtungen.
            var arm=sides[i];var hand=palms[i]!;var rod=GripRod(action,i*2-1);  // ↳ Die Zugrichtung folgt dem echten Werkzeug.
            var transform=arm.Arm.Transform*hand.Transform;  // ↳ Hand und Griff in denselben Raum transformieren.
            if(!hand.Visible||!wrists[i]!.Visible||!transform.IsFinite()||!wrists[i]!.Transform.IsFinite())throw new InvalidOperationException("Ungültige Handlage "+action);  // ↳ Unsichtbare oder entartete Hand nicht als Erfolg zählen.
            foreach(int sign in new[]{-1,1})error=Math.Max(error,(transform*new Vector3(0,0,sign*.035f)).DistanceTo(rod.Centre+rod.Along*(sign*.035f)));  // ↳ Beide Kanten messen auch einen verdrehten Handschuh.
            float angle=Mathf.RadToDeg(arm.Sleeve.Basis.Y.AngleTo(arm.Arm.Basis.Y));  // ↳ Winkel zwischen den tatsächlich gezeichneten Armsegmenten.
            low=Math.Min(low,angle);high=Math.Max(high,angle);  // ↳ Grenzlagen auch während der Scherenbewegung erfassen.
            if(!seen.Add(hand.Mesh))continue;  // ↳ Die Achse wurde für jede Lage geprüft, das unveränderte Netz genügt einmal.
            var points=hand.Mesh.GetFaces();if(points.Length==0)throw new InvalidOperationException("Leerer Handschuh");  // ↳ Tatsächliche Dreiecke aus dem Godot-Netz beziehen.
            for(int j=0;j<points.Length;j+=3){  // ↳ Jedes Dreieck auf die Ebene quer zum Griff projizieren.
                Vector2 At(int n)=>new(points[j+n].X,points[j+n].Y);  // ↳ Die Z-Achse verläuft längs durch den Griff.
                var ab=At(0).Cross(At(1));var bc=At(1).Cross(At(2));var ca=At(2).Cross(At(0));  // ↳ Liegt die Achse vollständig im Innern, reichen Kantenabstände allein nicht.
                if(ab>0&&bc>0&&ca>0||ab<0&&bc<0&&ca<0)throw new InvalidOperationException("Handfläche im Griff "+action);  // ↳ Eine den Schaft überdeckende Fläche zurückweisen.
                for(int k=0;k<3;k++){  // ↳ Auch der kürzeste Abstand innerhalb der jeweiligen Kante zählt.
                    var a=At(k);var b=At((k+1)%3);var d=b-a;  // ↳ Senkrechte Kanten können auf einen Punkt fallen.
                    var foot=a+d*Math.Clamp(-a.Dot(d)/Math.Max(d.LengthSquared(),1e-15f),0,1);  // ↳ Auf das echte Kantenstück begrenzen.
                    gap=Math.Min(gap,foot.Length()-rod.Radius*.001f);  // ↳ Ein negativer Wert bezeichnet eine Durchdringung.
                }  // ↳ Ende der Kanten.
            }  // ↳ Ende der Dreiecke.
        }  // ↳ Ende der beiden Hände.
    }  // ↳ Ende von CheckPalm.
}  // ↳ Ende von Main
