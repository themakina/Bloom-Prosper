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
        GD.Print("OK HANDARBEIT · Nahansicht, Rückkehr, Hacke, dichte Saat, Gießstrahl, Pause, Laden und 100 Wegproben");  // ↳ Gibt "OK HANDARBEIT · Nahansicht,… aus
    }  // ↳ Ende von WorkChecks
}  // ↳ Ende von Main
