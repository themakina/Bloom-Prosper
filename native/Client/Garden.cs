using Bloom;
using Godot;
using P=Bloom.Point;
using File=System.IO.File;
using Path=System.IO.Path;

public partial class Garden:Node2D
{
    static Catalog Book=>Data.Book;
    Game game=null!;
    Farm S=>game.S;
    Work tasks=null!;
    Profiles profiles=null!;
    int slot=1;
    bool readOnly,pause,photo,diagonal,free,area,finishAfter,showStats;
    string page="",tool="hand",seed="carrot",decor="flowers",notice="",map="Wasser";
    int tab,pick,which,offset,quality=1;
    float zoom=1,clock,toast,sinceSave;
    readonly AudioStreamPlayer music=new();
    int playingSeason=-1;
    bool focusLost;
    P? keyTarget;
    Vector2 pan,mouse;
    P? drag;
    bool panning;
    int[] selected=[];
    List<Job> previews=[];
    List<(int n,Farm? farm,int rev)> slots=[];
    FileDialog? fileDialog;
    LineEdit? nameEdit;
    readonly string[] keys=["hand","hoe","seed","water","basket","compost","build","remove"];
    readonly string[] tools=["Hand","Hacke","Saatgut","Gießen","Ernten","Düngen","Bauen","Spaten"];
    readonly List<(Rect2 rect,string name,Action fire)> buttons=[];
    Dictionary<string,Texture2D> art=[];
    Font title=null!,body=null!;
    readonly AudioStreamPlayer sounds=new();
    readonly Dictionary<bool,AudioStreamWav> notes=[];
    string qa="";
    bool inTest=>qa!="";
    public override void _Ready()
    {
        bool test=OS.GetCmdlineUserArgs().Contains("--test-garden");
        if(test){
            qa=System.Environment.GetEnvironmentVariable("BLOOM_QA")??"";
            if(qa==""||!Path.IsPathFullyQualified(qa)){GetTree().Quit(2);return;}
        }
        profiles=new(test?Path.Combine(qa,"Testhof"):null);
        slot=profiles.Active;
        var load=profiles.Load(slot);
        readOnly=load.Revision<0;
        Attach(load.Farm);
        if(readOnly)Toast("Gesicherter Hof beschädigt. Bitte einen anderen Platz wählen.",9);
        if(load.Revision>0)Toast($"Aus Sicherung {load.Revision} wiederhergestellt.",8);
        title=GD.Load<Font>("res://Art/Fraunces.ttf");body=GD.Load<Font>("res://Art/Nunito.ttf");
        foreach(var file in DirAccess.GetFilesAt("res://Art")){
            var f=file.EndsWith(".import")?file[..^7]:file;
            if(f.EndsWith(".webp")||f.EndsWith(".png")){
                string k=Path.GetFileNameWithoutExtension(f);
                if(!art.ContainsKey(k))art[k]=GD.Load<Texture2D>("res://Art/"+f);
            }
        }
        if(art.Count<77)throw new InvalidOperationException($"Grafiken fehlen ({art.Count}/77).");
        AddChild(sounds);AddChild(music);
        notes[true]=Tone(554,830);notes[false]=Tone(329,261);
        Engine.MaxFps=60;
        GetWindow().MinSize=new Vector2I(800,500);
        GetTree().AutoAcceptQuit=false;
        if(!readOnly&&load.Farm==null)Save();
        GD.Print($"Sonnenhof 0.2.0 · {art.Count} Grafiken · Tag {S.Day} · Platz {slot}");
    }
    static AudioStreamWav Tone(double f,double g){
        var b=new byte[11025];
        for(int i=0;i<b.Length;i++){
            double t=i/22050d;
            double Note(double hz,double x)=>x<0?0:Math.Sin(2*Math.PI*hz*x)*Math.Min(1,90*x)*Math.Exp(-12*x);
            b[i]=unchecked((byte)(sbyte)(22*(Note(f,t)+Note(g,t-.075))));
        }
        return new(){MixRate=22050,Format=AudioStreamWav.FormatEnum.Format8Bits,Data=b};
    }
    void Sound(bool good){
        if(!S.Options.Sfx)return;
        sounds.Stream=notes[good];sounds.Play();
    }
    void Attach(Farm? farm){
        game=new(farm);tasks=new(game);tasks.Complete=Feedback;
        pick=S.Tiles.FirstOrDefault(t=>t.Bed)?.Id??0;
        zoom=1;pan=Vector2.Zero;pause=finishAfter=photo=free=diagonal=area=false;
        tool="hand";page="";drag=null;selected=[];previews.Clear();sinceSave=0;
    }
    bool Save(bool manual=false){
        if(readOnly){Toast("Bitte unter F2 einen gültigen Platz wählen.",6);return false;}
        try{profiles.Write(slot,S);if(manual)Toast($"Hof auf Platz {slot} gesichert.");sinceSave=0;return true;}
        catch(Exception e){Toast("Speichern fehlgeschlagen. "+e.Message,9);return false;}
    }
    void StopAudio(){
        sounds.Stop();music.Stop();sounds.Stream=null;music.Stream=null;
        playingSeason=-1;
    }
    public override void _ExitTree(){StopAudio();}
    public override void _Notification(int what){
        if(what==NotificationWMCloseRequest){
            if(readOnly||Save())GetTree().Quit();
            else Open("save");
        }
        if(what==NotificationWMWindowFocusOut){drag=null;previews.Clear();panning=false;if(!inTest)focusLost=true;}
        if(what==NotificationWMWindowFocusIn)focusLost=false;
    }
    void Toast(string message,float duration=3){notice=message;toast=duration;}
    void Feedback(Result r){
        if(r.Message!=""){Toast(r.Message);Sound(r.Ok);}
        if(r.Ok)sinceSave=Math.Max(sinceSave,11.3f);
    }
    void Open(string name,int into=0){
        drag=null;previews.Clear();panning=false;page=name;tab=into;offset=0;
        if(name=="day")which=Math.Max(0,S.Reports.Count-1);
        if(name=="save"){
            if(!readOnly)Save();
            slots.Clear();
            for(int i=1;i<=3;i++){var (f,rev)=profiles.Load(i);slots.Add((i,f,rev));}
        }
        if(name!="name"&&nameEdit!=null){nameEdit.QueueFree();nameEdit=null;}
    }
    void Rename(){
        Open("name");
        nameEdit=new LineEdit{Text=S.Name,MaxLength=28,Position=new(436,430),Size=new(728,66)};
        nameEdit.AddThemeFontSizeOverride("font_size",28);
        nameEdit.TextSubmitted+=_=>ConfirmName();AddChild(nameEdit);nameEdit.GrabFocus();nameEdit.SelectAll();
    }
    void ConfirmName(){
        if(string.IsNullOrWhiteSpace(nameEdit?.Text))return;
        S.Name=nameEdit.Text.Trim();Open("");Save(true);
    }
    void Import(int place){
        if(!readOnly&&!Save())return;
        var dialog=new FileDialog{Access=FileDialog.AccessEnum.Filesystem,FileMode=FileDialog.FileModeEnum.OpenFile,
            Title="Sicherung vom Computer übernehmen",UseNativeDialog=true,Filters=["*.json,*.bloom ; Hofsicherung"]};
        AddChild(dialog);fileDialog=dialog;
        dialog.FileSelected+=path=>{
            try{
                var f=Profiles.Read(path);
                if(profiles.Load(place)!=(null,0))throw new IOException("Der Platz ist nicht frei.");
                profiles.Write(place,f);slot=place;readOnly=false;Attach(f);Toast("Gesicherter Hof übernommen.");
            }catch(Exception e){Toast("Import fehlgeschlagen. "+e.Message,8);}
            dialog.QueueFree();fileDialog=null;
        };
        dialog.Canceled+=()=>{dialog.QueueFree();fileDialog=null;};
        dialog.PopupCenteredRatio(.7f);
    }
    void Select(int place,Farm? f){
        try{
            if(!readOnly&&!Save())return;
            f??=new Game(seed:(uint)Random.Shared.Next()).S;
            profiles.Write(place,f);slot=place;readOnly=false;Attach(f);Toast($"Platz {slot} · {S.Name}");
        }catch(Exception e){Toast(e.Message);}
    }
    void Export(){
        try{profiles.Export(S);Toast("Kopie gesichert. Mit „Ordner“ findest du die Datei.",6);}
        catch(Exception e){Toast(e.Message);}
    }
    void Finish(){
        Open("");
        if(tasks.Jobs.Count>0){finishAfter=true;pause=false;Toast("Die Bäuerin schließt noch ihre Arbeiten ab.");return;}
        finishAfter=false;game.Finish();pause=false;Save();Open("day");Sound(true);
    }
    public override void _PhysicsProcess(double delta){
        if(pause||page!=""||photo||fileDialog!=null||focusLost)return;
        int KeyAxis(Key a,Key b)=>Input.IsKeyPressed(a)||Input.IsKeyPressed(b)?1:0;
        var v=new P(KeyAxis(Key.Right,Key.D)-KeyAxis(Key.Left,Key.A),KeyAxis(Key.Down,Key.S)-KeyAxis(Key.Up,Key.W));
        if(selected.Length>0)v=default;
        if(v.Size>0)finishAfter=false;
        tasks.Step(delta*S.Options.Pace,v);
        if(finishAfter&&tasks.Jobs.Count==0){Finish();return;}
        if(S.Minutes<1439)S.Minutes=Math.Min(1439,S.Minutes+delta*S.Options.Pace*1.35);
        if(S.Options.Auto&&S.Minutes>=1439&&!finishAfter)Finish();
        if(zoom>1&&tasks.Walking){
            var v2=Screen(S.Player.Pos);
            pan+=new Vector2(Math.Clamp(v2.X,160,1440),Math.Clamp(v2.Y,150,820))-v2;
            ClampPan();
        }
    }
    public override void _Process(double delta){
        toast-=(float)delta;sinceSave+=(float)delta;
        if(!pause&&S.Options.Motion)clock+=(float)delta;
        if(!pause&&page==""&&!photo&&!focusLost)S.Played+=delta;
        PlayMusic();
        if(sinceSave>12&&!readOnly){sinceSave=0;Save();}
        if(inTest)RunTest();
        QueueRedraw();
    }
    static Vector2 V(P p)=>new((float)p.X,(float)p.Y);
    static P At(Vector2 v)=>new(v.X,v.Y);
    Vector2 Screen(P p)=>V(p)*zoom+pan;
    P World(Vector2 m)=>At((m-pan)/zoom);
    void ClampPan(){pan=pan.Clamp(new Vector2(1600,1000)*(1-zoom),Vector2.Zero);}
    void Zoom(float step,Vector2 fixedAt){
        var p=World(fixedAt);
        zoom=Math.Clamp(zoom*step,1f,2.5f);pan=fixedAt-V(p)*zoom;ClampPan();
    }
    void Choose(string k){
        Open("");selected=[];tool=k;
        if(k=="seed")Open("seeds");
        if(k=="build")Open("decor");
    }
    void Reset(){
        if(page!=""){Open("");return;}
        if(photo){photo=false;return;}
        tasks.Clear();finishAfter=false;Choose("hand");
    }
    void MapInfo(Tile t){pick=t.Id;Open("inspect");}
    void Undo(){
        if(tasks.Jobs.Count!=0){Toast("Schließe zuerst die Arbeiten ab oder brich sie ab.");return;}
        selected=[];Feedback(game.Undo());
    }
    void TogglePause(){pause=!pause;}
    void Speed(){S.Options.Pace=S.Options.Pace==4?1:S.Options.Pace*2;}
    void Hotkey(InputEventKey k){
        var key=k.Keycode;
        if(key==Key.Escape){Reset();return;}
        if(page!="")return;
        if(key==Key.P){photo=!photo;return;}
        if(photo)return;
        if(tool=="move"&&selected.Length>0){
            if(key is Key.Left or Key.Up or Key.Down or Key.Right){
                var d=new P(key==Key.Left?-1:key==Key.Right?1:0,key==Key.Up?-1:key==Key.Down?1:0);
                var a=S.Find(selected[0])!;
                keyTarget=(keyTarget??a.Pos)+(free?d*5:GardenMap.Offset(d,a.Diag));
                return;
            }
            if(key==Key.Enter&&keyTarget!=null){Begin(keyTarget.Value);return;}
        }
        if(k.CtrlPressed){
            if(key==Key.S)Save(true);if(key==Key.Z)Undo();return;
        }
        int i=(int)key-(int)Key.Key1;
        if(i>=0&&i<8){Choose(keys[i]);return;}
        switch(key){
            case Key.Space:TogglePause();break;
            case Key.T:Speed();break;
            case Key.F2:Open("save");break;
            case Key.F3:showStats=!showStats;break;
            case Key.F11:WindowMode();break;
            case Key.F:area=!area;break;
            case Key.G:free=!free;break;
            case Key.R:diagonal=!diagonal;break;
            case Key.M:Open("market");break;
            case Key.L:Open("stock",1);break;
            case Key.I:Open("stock");break;
            case Key.O:Open("quests");break;
            case Key.K:Open("kitchen");break;
            case Key.N:Choose("soil");break;
            case Key.V:Choose("move");break;
            case Key.B:Open("book");break;
            case Key.J:Open("news");break;
            case Key.Q:Open("queue");break;
            case Key.H:Open("help");break;
            case Key.E:Open("end");break;
            case Key.C:zoom=1;pan=Vector2.Zero;break;
            case Key.Plus:case Key.Equal:Zoom(1.13f,new(800,500));break;
            case Key.Minus:Zoom(.88f,new(800,500));break;
        }
    }
    void WindowMode(){
        GetWindow().Mode=GetWindow().Mode==Window.ModeEnum.Fullscreen?Window.ModeEnum.Windowed:Window.ModeEnum.Fullscreen;
    }
    Tile? Hit(P point)=>S.Tiles.FirstOrDefault(t=>GardenMap.Covers(t,point));
    P Delta(P p){
        var a=S.Find(selected[0])!;
        return (free?p:GardenMap.Snap(p,a.Diag,a.Pos))-a.Pos;
    }
    void Preview(P p){
        if(drag==null||page!=""||photo)return;
        if(tool is "hoe" or "build"){
            previews=GardenMap.Row(drag.Value,p,diagonal,area||Input.IsKeyPressed(Key.Shift))
                .Select(pos=>new Job(tool,pos,0,decor,diagonal)).ToList();
        }else if(tool!="move"){
            var t=Hit(p);
            if(t!=null&&!previews.Any(j=>j.Id==t.Id))previews.Add(new(tool,t.Pos,t.Id,seed));
        }
    }
    Tile AsTile(Job j)=>new(){Kind=j.Tool=="hoe"?"bed":j.Choice,Pos=j.Point,Diag=j.Diag};
    IEnumerable<(Job job,bool valid,decimal cost)> BuildPlan(){
        var waiting=tasks.Jobs.Where(j=>j.Tool is "hoe" or "build").Select(AsTile).ToList();
        decimal remaining=S.Money-waiting.Sum(t=>t.Bed?0:Book.Decor[t.Kind].Cost);int room=80-tasks.Jobs.Count;
        foreach(var j in previews){
            var t=AsTile(j);decimal cost=t.Bed?0:Book.Decor[t.Kind].Cost;
            bool ok=remaining>=cost&&room>0&&game.CanPlace(t)&&!waiting.Any(o=>GardenMap.Overlap(o,t));
            if(ok){remaining-=cost;room--;}
            yield return(j,ok,cost);
        }
    }
    void Begin(P p){
        var t=Hit(p);
        if(tool=="soil"){if(t?.Bed==true)MapInfo(t);else Toast("Klicke auf ein Beet.");return;}
        if(tool=="move"){
            if(tasks.Jobs.Count>0){Toast("Schließe erst die Arbeitsfolge ab.");return;}
            if(selected.Length>0){
                var r=game.Move(selected,Delta(p));Feedback(r);if(r.Ok)selected=[];return;
            }
        }
        if(tool=="hand"){
            if(t?.Crop!=""&&t?.Bed==true&&Input.IsKeyPressed(Key.Shift)){MapInfo(t);return;}
            if(t==null){
                foreach(var (id,b) in Book.Buildings)if(p.X>=b.Rect[0]&&p.X<=b.Rect[2]&&p.Y>=b.Rect[1]&&p.Y<=b.Rect[3]){
                    Open(id=="coop"?"hens":id=="home"?"book":id=="shop"?"market":"stock",id=="house"?1:0);return;
                }
                if((p-new P(1030,660)).Size<93){Open("hens");return;}
            }
            if(t?.Bed==true&&t.Crop==""){pick=t.Id;Open("seeds",1);return;}
        }
        drag=tool is "hoe" or "build"&&!free?GardenMap.Snap(p,diagonal):p;previews.Clear();Preview(p);
    }
    void End(P p){
        if(drag is not {} a)return;
        Preview(p);drag=null;
        if(tool=="move"){
            var group=(p-a).Size<12?S.Tiles.Where(t=>GardenMap.Covers(t,p)).Take(1):
                S.Tiles.Where(t=>t.X>=Math.Min(a.X,p.X)&&t.Y>=Math.Min(a.Y,p.Y)&&t.X<=Math.Max(a.X,p.X)&&t.Y<=Math.Max(a.Y,p.Y));
            keyTarget=null;selected=group.OrderBy(t=>(t.Pos-a).Size).Select(t=>t.Id).ToArray();
            Toast(selected.Length==0?"Keine Auswahl.":"Ziel für die Gruppe wählen.");return;
        }
        if(tool is "hoe" or "build"){
            var jobs=BuildPlan().Where(x=>x.valid).Select(x=>x.job).ToList();
            if(jobs.Count==0)Toast("Kein Bauplatz oder zu wenige Münzen.");
            foreach(var j in jobs)tasks.Enqueue(j);
        }else if(tool=="hand"&&previews.Count==0)tasks.Enqueue(new("walk",p));
        else foreach(var j in previews)tasks.Enqueue(j);
        if(pause&&tasks.Jobs.Count>0)Toast("Pausiert · Leertaste zum Fortsetzen");
        previews.Clear();
    }
    public override void _UnhandledInput(InputEvent e){
        if(fileDialog!=null)return;
        if(e is InputEventKey k&&k.Pressed&&!k.Echo){Hotkey(k);return;}
        if(e is InputEventMouseMotion m){
            mouse=m.Position;keyTarget=null;
            if(panning&&page==""){pan+=m.Relative;ClampPan();}
            Preview(World(mouse));return;
        }
        if(e is not InputEventMouseButton b)return;
        mouse=b.Position;
        if(b.ButtonIndex is MouseButton.WheelDown or MouseButton.WheelUp){
            if(page==""&&b.Pressed)Zoom(b.ButtonIndex==MouseButton.WheelUp?1.12f:.89f,mouse);return;
        }
        if(b.ButtonIndex==MouseButton.Right){
            if(b.Pressed){
                if(page!=""||photo){Reset();return;}
                if(zoom<=1||tasks.Jobs.Count>0||drag!=null||selected.Length>0)Reset();
            }
            panning=b.Pressed;return;
        }
        if(b.ButtonIndex!=MouseButton.Left)return;
        if(!b.Pressed){End(World(mouse));return;}
        foreach(var h in buttons.AsEnumerable().Reverse())if(h.rect.HasPoint(mouse)){h.fire();return;}
        if(page==""&&!photo)Begin(World(mouse));
    }
}
