using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
using Path=System.IO.Path;  // ↳ Verwendet Path als Kürzel für System.IO.Path

public partial class Garden  // ↳ Definiert die Klasse Garden
{  // ↳ Beginn von Garden
    int frame,step;  // ↳ Legt frame, step vom Typ int an
    bool snapping;  // ↳ Legt snapping vom Typ bool an
    async void Shot(string name)  // ↳ Definiert die Aktion Shot
    {  // ↳ Beginn von Shot
        if(DisplayServer.GetName()=="headless")return;  // ↳ Beendet den Aufruf, falls DisplayServer.GetName()=="headless"
        snapping=true;  // ↳ Setzt snapping auf true
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);  // ↳ Setzt Shot fort
        var image=GetViewport().GetTexture().GetImage();  // ↳ Initialisiert image mit GetViewport().GetTexture().GetImage()
        if(image.SavePng(Path.Combine(qa,name+".png"))!=Error.Ok){GD.PrintErr("Bild fehlt");GetTree().Quit(1);}  // ↳ Führt den Zweig aus, wenn image.SavePng(Path.Combine(qa,name+"…
        snapping=false;  // ↳ Setzt snapping auf false
    }  // ↳ Ende von Shot
    void RunTest(){  // ↳ Definiert die Aktion RunTest
        if(snapping)return;  // ↳ Beendet den Aufruf, falls snapping
        if(++frame>2100){GD.PrintErr("Test-Zeitgrenze");GetTree().Quit(1);return;}  // ↳ Führt den Zweig aus, wenn ++frame>2100
        if(frame%4!=0||tasks.Jobs.Count!=0)return;  // ↳ Beendet den Aufruf, falls frame%4!=0||tasks.Jobs.Count!=0
        void Require(bool b,string text){if(!b)throw new Exception(text);}  // ↳ Definiert die lokale Funktion Require
        void Click(float x,float y){  // ↳ Definiert die lokale Funktion Click
            foreach(var down in new[]{true,false})_UnhandledInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Position=new(x,y),Pressed=down});  // ↳ Verarbeitet jedes down aus new[]{true,false}
        }  // ↳ Ende von Click
        void TapBy(string name){  // ↳ Definiert die lokale Funktion TapBy
            var h=buttons.LastOrDefault(b=>b.name==name);  // ↳ Initialisiert h mit buttons.LastOrDefault(b=>b.name==name)
            Require(h.fire!=null,"Keine Taste "+name+" auf "+page);  // ↳ Prüft h.fire!=null
            var p=h.rect.GetCenter();Click(p.X,p.Y);  // ↳ Initialisiert p mit h.rect.GetCenter()
        }  // ↳ Ende von TapBy
        void KeyPress(Key key)=>_UnhandledInput(new InputEventKey{Keycode=key,Pressed=true});  // ↳ Definiert die lokale Funktion KeyPress
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            if(OS.GetCmdlineUserArgs().Contains("--resume")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
                Require(S.Day==2&&S.Money==217&&S.Amount("sauce")==0&&S.Reports.Count==1&&Hit(new(270,642))?.Water==true,"Wiederanlauf");  // ↳ Prüft „Wiederanlauf“
                GD.Print("OK RESTART · 217");GetTree().Quit();return;  // ↳ Gibt „OK RESTART · 217“ aus
            }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
            switch(step++){  // ↳ Wählt den Fall für step++
                case 0:Require(S.Day==1&&S.Money==250,"Leeres Testprofil benötigt");Shot("01-Hof");break;  // ↳ Behandelt den Wert 0
                case 1:TapBy("Ernten");break;  // ↳ Behandelt den Wert 1
                case 2:Click(270,468);Click(348,468);break;  // ↳ Behandelt den Wert 2
                case 3:Require(S.Amount("tomato")==4,"Ernte");KeyPress(Key.K);break;  // ↳ Behandelt den Wert 3
                case 4:TapBy("Küche kaufen");break;  // ↳ Behandelt den Wert 4
                case 5:TapBy("Kochen sauce");break;  // ↳ Behandelt den Wert 5
                case 6:Require(S.Money==156&&S.Kitchen.Count==1,"Ansatz");toast=0;Shot("02-Kueche");break;  // ↳ Behandelt den Wert 6
                case 7:TapBy("Schließen");break;  // ↳ Behandelt den Wert 7
                case 8:KeyPress(Key.N);break;  // ↳ Behandelt den Wert 8
                case 9:Click(504,584);break;  // ↳ Behandelt den Wert 9
                case 10:TapBy("Möhre");break;  // ↳ Behandelt den Wert 10
                case 11:Require(S.Find(14)!.Plan=="carrot","Vormerken");Shot("03-Boden");break;  // ↳ Behandelt den Wert 11
                case 12:TapBy("Schließen");break;  // ↳ Behandelt den Wert 12
                case 13:KeyPress(Key.E);break;  // ↳ Behandelt den Wert 13
                case 14:TapBy("Tag abschließen");break;  // ↳ Behandelt den Wert 14
                case 15:Require(S.Day==2&&S.Kitchen[0].Left==0,"Produktion");Shot("04-Bilanz");break;  // ↳ Behandelt den Wert 15
                case 16:TapBy("Zurück zum Hof");break;  // ↳ Behandelt den Wert 16
                case 17:KeyPress(Key.K);break;  // ↳ Behandelt den Wert 17
                case 18:TapBy("Glas sauce");break;  // ↳ Behandelt den Wert 18
                case 19:TapBy("Zum Verkauf");break;  // ↳ Behandelt den Wert 19
                case 20:TapBy("Alle sauce");break;  // ↳ Behandelt den Wert 20
                case 21:Require(S.Money==217&&S.Amount("sauce")==0,"Verkauf");TapBy("Schließen");break;  // ↳ Behandelt den Wert 21
                case 22:KeyPress(Key.J);break;  // ↳ Behandelt den Wert 22
                case 23:toast=0;Shot("05-Talbote");break;  // ↳ Behandelt den Wert 23
                case 24:TapBy("Schließen");break;  // ↳ Behandelt den Wert 24
                case 25:KeyPress(Key.F2);break;  // ↳ Behandelt den Wert 25
                case 26:Shot("06-Hoefe");break;  // ↳ Behandelt den Wert 26
                case 27:TapBy("Schließen");break;  // ↳ Behandelt den Wert 27
                case 28:KeyPress(Key.Key2);break;  // ↳ Behandelt den Wert 28
                case 29:  // ↳ Behandelt den Wert 29
                    KeyPress(Key.F);  // ↳ Ruft KeyPress mit Key.F auf
                    _UnhandledInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Position=new(270,642),Pressed=true});  // ↳ Ruft _UnhandledInput auf
                    _UnhandledInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Position=new(348,700),Pressed=false});  // ↳ Ruft _UnhandledInput auf
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case 30:Require(S.Tiles.Count(t=>t.Bed)==27,"Vier Felder angelegt");KeyPress(Key.V);break;  // ↳ Behandelt den Wert 30
                case 31:  // ↳ Behandelt den Wert 31
                    _UnhandledInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Position=new(245,620),Pressed=true});  // ↳ Ruft _UnhandledInput auf
                    _UnhandledInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Position=new(364,723),Pressed=false});  // ↳ Ruft _UnhandledInput auf
                    Require(selected.Length==4,"Gruppe");KeyPress(Key.Right);KeyPress(Key.Right);break;  // ↳ Prüft „Gruppe“
                case 32:KeyPress(Key.Enter);Require(selected.Length==0&&S.Undo.Last().Moved?.Count==4,"Versetzen");break;  // ↳ Behandelt den Wert 32
                case 33:_UnhandledInput(new InputEventKey{Keycode=Key.Z,Pressed=true,CtrlPressed=true});Require(S.Undo.Last().Moved==null,"Rücknahme");break;  // ↳ Behandelt den Wert 33
                case 34:KeyPress(Key.Key3);break;  // ↳ Behandelt den Wert 34
                case 35:TapBy("carrot");break;  // ↳ Behandelt den Wert 35
                case 36:Click(270,642);break;  // ↳ Behandelt den Wert 36
                case 37:Require(Hit(new(270,642))?.Crop=="carrot","Aussaat");KeyPress(Key.Key4);break;  // ↳ Behandelt den Wert 37
                case 38:Click(270,642);break;  // ↳ Behandelt den Wert 38
                case 39:Require(Hit(new(270,642))?.Water==true,"Gießen");KeyPress(Key.B);break;  // ↳ Behandelt den Wert 39
                case 40:TapBy("Pflanzen");break;  // ↳ Behandelt den Wert 40
                case 41:toast=0;Shot("07-Pflanzen");break;  // ↳ Behandelt den Wert 41
                case 42:TapBy("Schließen");break;  // ↳ Behandelt den Wert 42
                case 43:TapBy("Optionen");break;  // ↳ Behandelt den Wert 43
                case 44:TapBy("Bild & Ton");break;  // ↳ Behandelt den Wert 44
                case 45:TapBy("Hofmusik  ·  Aus");break;  // ↳ Behandelt den Wert 45
                case 46:Require(music.Playing&&music.Stream!=null,"Hofmusik");TapBy("Hofmusik  ·  An");break;  // ↳ Behandelt den Wert 46
                case 47:TapBy("Schließen");StopAudio();if(DisplayServer.GetName()=="headless")OS.DelayMsec(150);break;  // ↳ Behandelt den Wert 47
                case 48:Require(Save()&&profiles.Load(slot).Farm?.Money==217,"Speichern");GD.Print("OK SPIELTEST · Ernte · Küche · Boden · Bilanz · Verkauf · Profile");GetTree().Quit();break;  // ↳ Behandelt den Wert 48
            }  // ↳ Ende von Fallunterscheidung für step++
        }catch(Exception e){GD.PrintErr("FEHLER SPIELTEST Schritt "+step+" "+e);GetTree().Quit(1);}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von RunTest
}  // ↳ Ende von Garden
