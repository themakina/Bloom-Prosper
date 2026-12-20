using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> EarthChecks()  // ↳ Definiert EarthChecks mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von EarthChecks
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        World.Focus(new(.5f,0,.5f),18);World.Pitch=.93f;World.Yaw=.26f;  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Bauen");yield return 0;Hit("Gelände");yield return 0;Ui.Widget<SpinBox>("step.number").Value=40;yield return 0;  // ↳ Löst „Bauen“ im Test aus
        Plot(0,0,1,1);yield return 0;  // ↳ Ruft Plot auf
        Must(EarthQuote is {Ok:true,Price:20,Fill:48}&&V.F.Money==32&&V.S.Terrain==null,"erst Vorschau");  // ↳ Prüft „erst Vorschau“
        Shot("earthquote");  // ↳ Ruft Shot mit "earthquote" auf
        Hit("Erdarbeiten beginnen");yield return 0;  // ↳ Löst „Erdarbeiten beginnen“ im Test aus
        for(int i=0;i<500&&V.Player.Work<1;i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<500&&V.Player.Work<1
        Must(V.S.Earth!=null&&V.Player.Work>=1,"Erdarbeit unterwegs");  // ↳ Prüft „Erdarbeit unterwegs“
        double progress=V.Player.Work,minutes=V.F.Minutes;  // ↳ Legt progress, minutes vom Typ double an
        Hit("II");Simulate(.125f);yield return 0;  // ↳ Löst „II“ im Test aus
        Must(Frozen&&V.Player.Work==progress&&V.F.Minutes==minutes,"Pause während Erdarbeiten");  // ↳ Prüft „Pause während Erdarbeiten“
        foreach(int n in new[]{1,2,4}){  // ↳ Verarbeitet jedes n aus new[]{1,2,4}
            Hit(n+"×");Simulate(.125f);yield return 0;  // ↳ Ruft Hit mit n+"×" auf
            progress+=n*.125;minutes+=n*.125*Valley.ClockRate;  // ↳ Ergänzt progress um n*.125
            Must(!Frozen&&Math.Abs(progress-V.Player.Work)<1e-6&&Math.Abs(minutes-V.F.Minutes)<1e-6,"Zeitstufe "+n);  // ↳ Prüft !Frozen&&Math.Abs(progress-V…
        }  // ↳ Ende von Schleife über new[]{1,2,4}
        Open("shop");Simulate(.125f);Must(Math.Abs(progress-V.Player.Work)<1e-6,"Pause im Handel");Open("");  // ↳ Ruft Open mit "shop" auf
        Must(!V.Finish().Ok&&V.F.Day==1,"Kein Tageswechsel während der Erdarbeit");  // ↳ Prüft „Kein Tageswechsel während der Erdarbeit“
        GD.Print("OK Zeitsteuerung · Pause, 1×, 2× und 4×, Handelsmenü, Tagesabschluss bei laufender Arbeit");  // ↳ Gibt "OK Zeitsteuerung · Pause, 1×,… aus
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));  // ↳ Ruft LoadWorld auf
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(V.S.Terrain?.Stock()==2&&V.F.Money==12,"Auftrag nach Laden genau einmal bezahlt");  // ↳ Prüft „Auftrag nach Laden genau einmal bezahlt“
        World.Focus(new(0,0,0),17);World.Pitch=1.04f;World.Yaw=0;  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        foreach(float pitch in new[]{.62f,1.08f,1.5f}){  // ↳ Verarbeitet jedes pitch aus new[]{.62f,1.08f,1.5f}
            World.Pitch=pitch;World.Camera(V,0,true);  // ↳ Setzt World.Pitch auf pitch
            for(int z=-2;z<=3;z++)for(int x=-2;x<=3;x++){  // ↳ Wiederholt den Schritt, solange z<=3
                var spot=World.OnGround(new(x+.37f,0,z+.62f));  // ↳ Initialisiert spot mit World.OnGround(new(x+.37f,0,z+.62f))
                var pixel=World.Eye.UnprojectPosition(spot);  // ↳ Initialisiert pixel mit World.Eye.UnprojectPosition(spot)
                Must(World.Ground(pixel) is {} p&&p.DistanceTo(spot)<.008,"Höhentreffer "+spot);  // ↳ Prüft World.Ground(pixel) is {} p&&p…
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über new[]{.62f,1.08f,1.5f}
        World.Pitch=1.1f;yield return 0;  // ↳ Setzt World.Pitch auf 1.1f
        Hit("Bauen");yield return 0;Hit("Kiesweg");yield return 0;Hit("Gerade");yield return 0;Hit("Raster");yield return 0;  // ↳ Der Vergleich am Hang benötigt die bisherige Strecke aus vier ganzen Feldern.
        Plot(-4,1,3,0);yield return 0;Hit("Strecke bauen");yield return 0;  // ↳ Ruft Plot auf
        Must(V.At(new(-1,1))?.Kind=="path"&&V.F.Money==8,"Hangweg");  // ↳ Prüft „Hangweg“
        Hit("Beete");yield return 0;  // ↳ Löst „Beete“ im Test aus
        Hit("Meterpinsel");yield return 0;  // ↳ Belegt wie bisher genau einen Meter der eingeebneten Terrasse.
        Plot(0,0);yield return 0;Hit("Beete anlegen");Drain();yield return 0;Must(V.F.Tiles.Count==1,"Terrassenbeet");  // ↳ Ruft Plot auf
        Hit("Saatgut");yield return 0;Hit("Radieschen");yield return 0;  // ↳ Löst „Saatgut“ im Test aus
        Plot(0,0);Drain();yield return 0;  // ↳ Ruft Plot auf
        Hit("Gießen");yield return 0;  // ↳ Löst „Gießen“ im Test aus
        Plot(0,0);Drain();yield return 0;  // ↳ Ruft Plot auf
        Must(V.F.Tiles.Single().Crop=="radish"&&V.Game.Wet(V.F.Tiles.Single()),"Garten auf Terrasse");  // ↳ Prüft „Garten auf Terrasse“
        Open("");World.Focus(new(.3f,0,1),8);World.Pitch=.39f;World.Yaw=-.48f;NoteTime=0;  // ↳ Ruft Open mit "" auf
        yield return 0;yield return 0;Shot("terrace");  // ↳ Gibt 0 als nächsten Wert aus
        GD.Print("OK Erdarbeiten · Vorschau, 108 Höhentreffer, Neustart im Auftrag, Kiesweg am Hang, Terrassenbeet, Aussaat und Gießen");  // ↳ Gibt "OK Erdarbeiten · Vorschau, 108… aus
    }  // ↳ Ende von EarthChecks
}  // ↳ Ende von Main
