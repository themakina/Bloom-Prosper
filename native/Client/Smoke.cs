using Godot;
using Bloom;
using Path=System.IO.Path;

public partial class Garden
{
    int frame,step;
    bool snapping;
    async void Shot(string name)
    {
        if(DisplayServer.GetName()=="headless")return;
        snapping=true;
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        var image=GetViewport().GetTexture().GetImage();
        if(image.SavePng(Path.Combine(qa,name+".png"))!=Error.Ok){GD.PrintErr("Bild fehlt");GetTree().Quit(1);}
        snapping=false;
    }
    void RunTest(){
        if(snapping)return;
        if(++frame>2100){GD.PrintErr("Test-Zeitgrenze");GetTree().Quit(1);return;}
        if(frame%4!=0||tasks.Jobs.Count!=0)return;
        void Require(bool b,string text){if(!b)throw new Exception(text);}
        void Click(float x,float y){
            foreach(var down in new[]{true,false})_UnhandledInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Position=new(x,y),Pressed=down});
        }
        void TapBy(string name){
            var h=buttons.LastOrDefault(b=>b.name==name);
            Require(h.fire!=null,"Keine Taste "+name+" auf "+page);
            var p=h.rect.GetCenter();Click(p.X,p.Y);
        }
        void KeyPress(Key key)=>_UnhandledInput(new InputEventKey{Keycode=key,Pressed=true});
        try{
            if(OS.GetCmdlineUserArgs().Contains("--resume")){
                Require(S.Day==2&&S.Money==217&&S.Amount("sauce")==0&&S.Reports.Count==1&&Hit(new(270,642))?.Water==true,"Wiederanlauf");
                GD.Print("OK RESTART · 217");GetTree().Quit();return;
            }
            switch(step++){
                case 0:Require(S.Day==1&&S.Money==250,"Leeres Testprofil benötigt");Shot("01-Hof");break;
                case 1:TapBy("Ernten");break;
                case 2:Click(270,468);Click(348,468);break;
                case 3:Require(S.Amount("tomato")==4,"Ernte");KeyPress(Key.K);break;
                case 4:TapBy("Küche kaufen");break;
                case 5:TapBy("Kochen sauce");break;
                case 6:Require(S.Money==156&&S.Kitchen.Count==1,"Ansatz");toast=0;Shot("02-Kueche");break;
                case 7:TapBy("Schließen");break;
                case 8:KeyPress(Key.N);break;
                case 9:Click(504,584);break;
                case 10:TapBy("Möhre");break;
                case 11:Require(S.Find(14)!.Plan=="carrot","Vormerken");Shot("03-Boden");break;
                case 12:TapBy("Schließen");break;
                case 13:KeyPress(Key.E);break;
                case 14:TapBy("Tag abschließen");break;
                case 15:Require(S.Day==2&&S.Kitchen[0].Left==0,"Produktion");Shot("04-Bilanz");break;
                case 16:TapBy("Zurück zum Hof");break;
                case 17:KeyPress(Key.K);break;
                case 18:TapBy("Glas sauce");break;
                case 19:TapBy("Zum Verkauf");break;
                case 20:TapBy("Alle sauce");break;
                case 21:Require(S.Money==217&&S.Amount("sauce")==0,"Verkauf");TapBy("Schließen");break;
                case 22:KeyPress(Key.J);break;
                case 23:toast=0;Shot("05-Talbote");break;
                case 24:TapBy("Schließen");break;
                case 25:KeyPress(Key.F2);break;
                case 26:Shot("06-Hoefe");break;
                case 27:TapBy("Schließen");break;
                case 28:KeyPress(Key.Key2);break;
                case 29:
                    KeyPress(Key.F);
                    _UnhandledInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Position=new(270,642),Pressed=true});
                    _UnhandledInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Position=new(348,700),Pressed=false});
                    break;
                case 30:Require(S.Tiles.Count(t=>t.Bed)==27,"Vier Felder angelegt");KeyPress(Key.V);break;
                case 31:
                    _UnhandledInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Position=new(245,620),Pressed=true});
                    _UnhandledInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Position=new(364,723),Pressed=false});
                    Require(selected.Length==4,"Gruppe");KeyPress(Key.Right);KeyPress(Key.Right);break;
                case 32:KeyPress(Key.Enter);Require(selected.Length==0&&S.Undo.Last().Moved?.Count==4,"Versetzen");break;
                case 33:_UnhandledInput(new InputEventKey{Keycode=Key.Z,Pressed=true,CtrlPressed=true});Require(S.Undo.Last().Moved==null,"Rücknahme");break;
                case 34:KeyPress(Key.Key3);break;
                case 35:TapBy("carrot");break;
                case 36:Click(270,642);break;
                case 37:Require(Hit(new(270,642))?.Crop=="carrot","Aussaat");KeyPress(Key.Key4);break;
                case 38:Click(270,642);break;
                case 39:Require(Hit(new(270,642))?.Water==true,"Gießen");KeyPress(Key.B);break;
                case 40:TapBy("Pflanzen");break;
                case 41:toast=0;Shot("07-Pflanzen");break;
                case 42:TapBy("Schließen");break;
                case 43:TapBy("Optionen");break;
                case 44:TapBy("Bild & Ton");break;
                case 45:TapBy("Hofmusik  ·  Aus");break;
                case 46:Require(music.Playing&&music.Stream!=null,"Hofmusik");TapBy("Hofmusik  ·  An");break;
                case 47:TapBy("Schließen");StopAudio();if(DisplayServer.GetName()=="headless")OS.DelayMsec(150);break;
                case 48:Require(Save()&&profiles.Load(slot).Farm?.Money==217,"Speichern");GD.Print("OK SPIELTEST · Ernte · Küche · Boden · Bilanz · Verkauf · Profile");GetTree().Quit();break;
            }
        }catch(Exception e){GD.PrintErr("FEHLER SPIELTEST Schritt "+step+" "+e);GetTree().Quit(1);}
    }
}
