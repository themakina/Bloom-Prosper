using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
using P=Bloom.Point;  // ↳ Verwendet P als Kürzel für Bloom.Point
using File=System.IO.File;  // ↳ Verwendet File als Kürzel für System.IO.File
using Path=System.IO.Path;  // ↳ Verwendet Path als Kürzel für System.IO.Path

public partial class Garden:Node2D  // ↳ Definiert die Klasse Garden mit Node2D
{  // ↳ Beginn von Garden
    static Catalog Book=>Data.Book;  // ↳ Book liefert Data.Book
    Game game=null!;  // ↳ Initialisiert game mit null!
    Farm S=>game.S;  // ↳ S liefert game.S
    Work tasks=null!;  // ↳ Initialisiert tasks mit null!
    Profiles profiles=null!;  // ↳ Initialisiert profiles mit null!
    int slot=1;  // ↳ Initialisiert slot mit 1
    bool readOnly,pause,photo,diagonal,free,area,finishAfter,showStats;  // ↳ Legt readOnly, pause, photo, diagonal, free, area, finishAfter, showStats vom Typ bool an
    string page="",tool="hand",seed="carrot",decor="flowers",notice="",map="Wasser";  // ↳ Legt page, tool, seed, decor, notice, map vom Typ string an
    int tab,pick,which,offset,quality=1;  // ↳ Legt tab, pick, which, offset, quality vom Typ int an
    float zoom=1,clock,toast,sinceSave;  // ↳ Legt zoom, clock, toast, sinceSave vom Typ float an
    readonly AudioStreamPlayer music=new();  // ↳ Initialisiert music mit eine neue Instanz mit ()
    int playingSeason=-1;  // ↳ Initialisiert playingSeason mit -1
    bool focusLost;  // ↳ Legt focusLost vom Typ bool an
    P? keyTarget;  // ↳ Legt keyTarget vom Typ P? an
    Vector2 pan,mouse;  // ↳ Legt pan, mouse vom Typ Vector2 an
    P? drag;  // ↳ Legt drag vom Typ P? an
    bool panning;  // ↳ Legt panning vom Typ bool an
    int[] selected=[];  // ↳ Initialisiert selected mit []
    List<Job> previews=[];  // ↳ Initialisiert previews mit []
    List<(int n,Farm? farm,int rev)> slots=[];  // ↳ Initialisiert slots mit []
    FileDialog? fileDialog;  // ↳ Legt fileDialog vom Typ FileDialog? an
    LineEdit? nameEdit;  // ↳ Legt nameEdit vom Typ LineEdit? an
    readonly string[] keys=["hand","hoe","seed","water","basket","compost","build","remove"];  // ↳ Initialisiert keys mit ["hand","hoe","seed","water","basket"…
    readonly string[] tools=["Hand","Hacke","Saatgut","Gießen","Ernten","Düngen","Bauen","Spaten"];  // ↳ Initialisiert tools mit ["Hand","Hacke","Saatgut","Gießen"…
    readonly List<(Rect2 rect,string name,Action fire)> buttons=[];  // ↳ Initialisiert buttons mit []
    Dictionary<string,Texture2D> art=[];  // ↳ Initialisiert art mit []
    Font title=null!,body=null!;  // ↳ Legt title, body vom Typ Font an
    readonly AudioStreamPlayer sounds=new();  // ↳ Initialisiert sounds mit eine neue Instanz mit ()
    readonly Dictionary<bool,AudioStreamWav> notes=[];  // ↳ Initialisiert notes mit []
    string qa="";  // ↳ Initialisiert qa mit ""
    bool inTest=>qa!="";  // ↳ inTest liefert qa!=""
    public override void _Ready()  // ↳ Definiert die Aktion _Ready
    {  // ↳ Beginn von _Ready
        bool test=OS.GetCmdlineUserArgs().Contains("--test-garden");  // ↳ Initialisiert test mit OS.GetCmdlineUserArgs().Contains…
        if(test){  // ↳ Führt den Zweig aus, wenn test
            qa=System.Environment.GetEnvironmentVariable("BLOOM_QA")??"";  // ↳ Setzt qa auf System.Environment… oder ersatzweise ""
            if(qa==""||!Path.IsPathFullyQualified(qa)){GetTree().Quit(2);return;}  // ↳ Führt den Zweig aus, wenn qa==""||!Path.IsPathFullyQualified(qa)
        }  // ↳ Ende von Bedingung test
        profiles=new(test?Path.Combine(qa,"Testhof"):null);  // ↳ Setzt profiles auf eine neue Instanz mit (test?Path.Combine(qa,"Testhof"):null)
        slot=profiles.Active;  // ↳ Setzt slot auf profiles.Active
        var load=profiles.Load(slot);  // ↳ Initialisiert load mit profiles.Load(slot)
        readOnly=load.Revision<0;  // ↳ Setzt readOnly auf load.Revision<0
        Attach(load.Farm);  // ↳ Ruft Attach mit load.Farm auf
        if(readOnly)Toast("Gesicherter Hof beschädigt. Bitte einen anderen Platz wählen.",9);  // ↳ Ruft Toast auf, falls readOnly
        if(load.Revision>0)Toast($"Aus Sicherung {load.Revision} wiederhergestellt.",8);  // ↳ Ruft Toast auf, falls load.Revision>0
        title=GD.Load<Font>("res://Art/Fraunces.ttf");body=GD.Load<Font>("res://Art/Nunito.ttf");  // ↳ Setzt title auf GD.Load<Font>("res://Art/Fraunces.ttf")
        foreach(var file in DirAccess.GetFilesAt("res://Art")){  // ↳ Verarbeitet jedes file aus DirAccess.GetFilesAt("res://Art")
            var f=file.EndsWith(".import")?file[..^7]:file;  // ↳ Initialisiert f mit je nach file.EndsWith(".import") entweder file[..^7] oder file
            if(f.EndsWith(".webp")||f.EndsWith(".png")){  // ↳ Führt den Zweig aus, wenn f.EndsWith(".webp")||f.EndsWith(".png")
                string k=Path.GetFileNameWithoutExtension(f);  // ↳ Initialisiert k mit Path.GetFileNameWithoutExtension(f)
                if(!art.ContainsKey(k))art[k]=GD.Load<Texture2D>("res://Art/"+f);  // ↳ Setzt art[k] auf GD.Load<Texture2D>("res://Art/"+f), falls !art.ContainsKey(k)
            }  // ↳ Ende von Bedingung f.EndsWith(".webp")||f.EndsWith…
        }  // ↳ Ende von Schleife über DirAccess.GetFilesAt…
        if(art.Count<77)throw new InvalidOperationException($"Grafiken fehlen ({art.Count}/77).");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls art.Count<77
        AddChild(sounds);AddChild(music);  // ↳ Hängt sounds in den Szenenbaum ein
        notes[true]=Tone(554,830);notes[false]=Tone(329,261);  // ↳ Setzt notes[true] auf Tone(554,830)
        Engine.MaxFps=60;  // ↳ Setzt Engine.MaxFps auf 60
        GetWindow().MinSize=new Vector2I(800,500);  // ↳ Setzt GetWindow().MinSize auf ein neues Objekt vom Typ Vector2I
        GetTree().AutoAcceptQuit=false;  // ↳ Setzt GetTree().AutoAcceptQuit auf false
        if(!readOnly&&load.Farm==null)Save();  // ↳ Speichert über Save, falls !readOnly&&load.Farm==null
        GD.Print($"Sonnenhof 0.2.0 · {art.Count} Grafiken · Tag {S.Day} · Platz {slot}");  // ↳ Gibt $"Sonnenhof 0.2.0 · {art.Count}… aus
    }  // ↳ Ende von _Ready
    static AudioStreamWav Tone(double f,double g){  // ↳ Definiert Tone mit Rückgabetyp AudioStreamWav
        var b=new byte[11025];  // ↳ Initialisiert b mit new byte[11025]
        for(int i=0;i<b.Length;i++){  // ↳ Wiederholt den Schritt, solange i<b.Length
            double t=i/22050d;  // ↳ Initialisiert t mit i/22050d
            double Note(double hz,double x)=>x<0?0:Math.Sin(2*Math.PI*hz*x)*Math.Min(1,90*x)*Math.Exp(-12*x);  // ↳ Definiert die lokale Funktion Note
            b[i]=unchecked((byte)(sbyte)(22*(Note(f,t)+Note(g,t-.075))));  // ↳ Setzt b[i] auf unchecked((byte)(sbyte)(22*(Note(f,t)+Note…
        }  // ↳ Ende von Zählschleife
        return new(){MixRate=22050,Format=AudioStreamWav.FormatEnum.Format8Bits,Data=b};  // ↳ Liefert eine neue Instanz mit ()
    }  // ↳ Ende von Tone
    void Sound(bool good){  // ↳ Definiert die Aktion Sound
        if(!S.Options.Sfx)return;  // ↳ Beendet den Aufruf, falls !S.Options.Sfx
        sounds.Stream=notes[good];sounds.Play();  // ↳ Setzt sounds.Stream auf notes[good]
    }  // ↳ Ende von Sound
    void Attach(Farm? farm){  // ↳ Definiert die Aktion Attach
        game=new(farm);tasks=new(game);tasks.Complete=Feedback;  // ↳ Setzt game auf eine neue Instanz mit (farm)
        pick=S.Tiles.FirstOrDefault(t=>t.Bed)?.Id??0;  // ↳ Setzt pick auf S.Tiles.FirstOrDefau… oder ersatzweise 0
        zoom=1;pan=Vector2.Zero;pause=finishAfter=photo=free=diagonal=area=false;  // ↳ Setzt zoom auf 1
        tool="hand";page="";drag=null;selected=[];previews.Clear();sinceSave=0;  // ↳ Setzt tool auf "hand"
    }  // ↳ Ende von Attach
    bool Save(bool manual=false){  // ↳ Definiert Save mit Rückgabetyp bool
        if(readOnly){Toast("Bitte unter F2 einen gültigen Platz wählen.",6);return false;}  // ↳ Führt den Zweig aus, wenn readOnly
        try{profiles.Write(slot,S);if(manual)Toast($"Hof auf Platz {slot} gesichert.");sinceSave=0;return true;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(Exception e){Toast("Speichern fehlgeschlagen. "+e.Message,9);return false;}  // ↳ Behandelt Exception
    }  // ↳ Ende von Save
    void StopAudio(){  // ↳ Definiert die Aktion StopAudio
        sounds.Stop();music.Stop();sounds.Stream=null;music.Stream=null;  // ↳ Ruft sounds.Stop auf
        playingSeason=-1;  // ↳ Setzt playingSeason auf -1
    }  // ↳ Ende von StopAudio
    public override void _ExitTree(){StopAudio();}  // ↳ Definiert die Aktion _ExitTree
    public override void _Notification(int what){  // ↳ Definiert die Aktion _Notification
        if(what==NotificationWMCloseRequest){  // ↳ Führt den Zweig aus, wenn what==NotificationWMCloseRequest
            if(readOnly||Save())GetTree().Quit();  // ↳ Ruft GetTree().Quit auf, falls readOnly||Save()
            else Open("save");  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Bedingung what==NotificationWMCloseRequest
        if(what==NotificationWMWindowFocusOut){drag=null;previews.Clear();panning=false;if(!inTest)focusLost=true;}  // ↳ Führt den Zweig aus, wenn what==NotificationWMWindowFocusOut
        if(what==NotificationWMWindowFocusIn)focusLost=false;  // ↳ Setzt focusLost auf false, falls what==NotificationWMWindowFocusIn
    }  // ↳ Ende von _Notification
    void Toast(string message,float duration=3){notice=message;toast=duration;}  // ↳ Definiert die Aktion Toast
    void Feedback(Result r){  // ↳ Definiert die Aktion Feedback
        if(r.Message!=""){Toast(r.Message);Sound(r.Ok);}  // ↳ Führt den Zweig aus, wenn r.Message!=""
        if(r.Ok)sinceSave=Math.Max(sinceSave,11.3f);  // ↳ Setzt sinceSave auf den größeren Wert aus (sinceSave,11.3f), falls r.Ok
    }  // ↳ Ende von Feedback
    void Open(string name,int into=0){  // ↳ Definiert die Aktion Open
        drag=null;previews.Clear();panning=false;page=name;tab=into;offset=0;  // ↳ Setzt drag auf null
        if(name=="day")which=Math.Max(0,S.Reports.Count-1);  // ↳ Setzt which auf den größeren Wert aus (0,S.Reports.Count-1), falls name=="day"
        if(name=="save"){  // ↳ Führt den Zweig aus, wenn name=="save"
            if(!readOnly)Save();  // ↳ Speichert über Save, falls !readOnly
            slots.Clear();  // ↳ Leert slots
            for(int i=1;i<=3;i++){var (f,rev)=profiles.Load(i);slots.Add((i,f,rev));}  // ↳ Wiederholt den Schritt, solange i<=3
        }  // ↳ Ende von Bedingung name=="save"
        if(name!="name"&&nameEdit!=null){nameEdit.QueueFree();nameEdit=null;}  // ↳ Führt den Zweig aus, wenn name!="name"&&nameEdit!=null
    }  // ↳ Ende von Open
    void Rename(){  // ↳ Definiert die Aktion Rename
        Open("name");  // ↳ Ruft Open mit "name" auf
        nameEdit=new LineEdit{Text=S.Name,MaxLength=28,Position=new(436,430),Size=new(728,66)};  // ↳ Setzt nameEdit auf ein neues Objekt vom Typ LineEdit
        nameEdit.AddThemeFontSizeOverride("font_size",28);  // ↳ Ruft nameEdit.AddThemeFontSizeOverride auf
        nameEdit.TextSubmitted+=_=>ConfirmName();AddChild(nameEdit);nameEdit.GrabFocus();nameEdit.SelectAll();  // ↳ Ergänzt nameEdit.TextSubmitted um _=>ConfirmName()
    }  // ↳ Ende von Rename
    void ConfirmName(){  // ↳ Definiert die Aktion ConfirmName
        if(string.IsNullOrWhiteSpace(nameEdit?.Text))return;  // ↳ Beendet den Aufruf, falls string.IsNullOrWhiteSpace(nameEdit?.Text…
        S.Name=nameEdit.Text.Trim();Open("");Save(true);  // ↳ Setzt S.Name auf nameEdit.Text.Trim()
    }  // ↳ Ende von ConfirmName
    void Import(int place){  // ↳ Definiert die Aktion Import
        if(!readOnly&&!Save())return;  // ↳ Beendet den Aufruf, falls !readOnly&&!Save()
        var dialog=new FileDialog{Access=FileDialog.AccessEnum.Filesystem,FileMode=FileDialog.FileModeEnum.OpenFile,  // ↳ Initialisiert dialog mit ein neues Objekt vom Typ FileDialog
            Title="Sicherung vom Computer übernehmen",UseNativeDialog=true,Filters=["*.json,*.bloom ; Hofsicherung"]};  // ↳ Setzt Title auf "Sicherung vom Computer übernehmen"
        AddChild(dialog);fileDialog=dialog;  // ↳ Hängt dialog in den Szenenbaum ein
        dialog.FileSelected+=path=>{  // ↳ Ergänzt dialog.FileSelected um path=>{ try{ var f=Profiles…
            try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                var f=Profiles.Read(path);  // ↳ Initialisiert f mit Profiles.Read(path)
                if(profiles.Load(place)!=(null,0))throw new IOException("Der Platz ist nicht frei.");  // ↳ Lehnt die Eingabe mit IOException ab, falls profiles.Load(place)!=(null,0)
                profiles.Write(place,f);slot=place;readOnly=false;Attach(f);Toast("Gesicherter Hof übernommen.");  // ↳ Gibt place aus
            }catch(Exception e){Toast("Import fehlgeschlagen. "+e.Message,8);}  // ↳ Ende von geschützter Abschnitt
            dialog.QueueFree();fileDialog=null;  // ↳ Merkt dialog zum Freigeben vor
        };  // ↳ Ende von anonyme Funktion
        dialog.Canceled+=()=>{dialog.QueueFree();fileDialog=null;};  // ↳ Ergänzt dialog.Canceled um ()=>{dialog.QueueFree(…
        dialog.PopupCenteredRatio(.7f);  // ↳ Ruft dialog.PopupCenteredRatio mit .7f auf
    }  // ↳ Ende von Import
    void Select(int place,Farm? f){  // ↳ Definiert die Aktion Select
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            if(!readOnly&&!Save())return;  // ↳ Beendet den Aufruf, falls !readOnly&&!Save()
            f??=new Game(seed:(uint)Random.Shared.Next()).S;  // ↳ Setzt f nur dann auf new Game(seed:(uint)Random…, wenn der Wert fehlt
            profiles.Write(place,f);slot=place;readOnly=false;Attach(f);Toast($"Platz {slot} · {S.Name}");  // ↳ Gibt place aus
        }catch(Exception e){Toast(e.Message);}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von Select
    void Export(){  // ↳ Definiert die Aktion Export
        try{profiles.Export(S);Toast("Kopie gesichert. Mit „Ordner“ findest du die Datei.",6);}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(Exception e){Toast(e.Message);}  // ↳ Behandelt Exception
    }  // ↳ Ende von Export
    void Finish(){  // ↳ Definiert die Aktion Finish
        Open("");  // ↳ Ruft Open mit "" auf
        if(tasks.Jobs.Count>0){finishAfter=true;pause=false;Toast("Die Bäuerin schließt noch ihre Arbeiten ab.");return;}  // ↳ Führt den Zweig aus, wenn tasks.Jobs.Count>0
        finishAfter=false;game.Finish();pause=false;Save();Open("day");Sound(true);  // ↳ Setzt finishAfter auf false
    }  // ↳ Ende von Finish
    public override void _PhysicsProcess(double delta){  // ↳ Definiert die Aktion _PhysicsProcess
        if(pause||page!=""||photo||fileDialog!=null||focusLost)return;  // ↳ Beendet den Aufruf, falls pause||page!=""||photo||fileDialog!…
        int KeyAxis(Key a,Key b)=>Input.IsKeyPressed(a)||Input.IsKeyPressed(b)?1:0;  // ↳ Definiert die lokale Funktion KeyAxis
        var v=new P(KeyAxis(Key.Right,Key.D)-KeyAxis(Key.Left,Key.A),KeyAxis(Key.Down,Key.S)-KeyAxis(Key.Up,Key.W));  // ↳ Initialisiert v mit ein neues Objekt vom Typ P
        if(selected.Length>0)v=default;  // ↳ Setzt v auf default, falls selected.Length>0
        if(v.Size>0)finishAfter=false;  // ↳ Setzt finishAfter auf false, falls v.Size>0
        tasks.Step(delta*S.Options.Pace,v);  // ↳ Ruft tasks.Step auf
        if(finishAfter&&tasks.Jobs.Count==0){Finish();return;}  // ↳ Führt den Zweig aus, wenn finishAfter&&tasks.Jobs.Count==0
        if(S.Minutes<1439)S.Minutes=Math.Min(1439,S.Minutes+delta*S.Options.Pace*1.35);  // ↳ Setzt S.Minutes auf den kleineren Wert aus (1439,S.Minutes+delta*S.Options.Pace*1.35), falls S.Minutes<1439
        if(S.Options.Auto&&S.Minutes>=1439&&!finishAfter)Finish();  // ↳ Ruft Finish auf, falls S.Options.Auto&&S.Minutes>…
        if(zoom>1&&tasks.Walking){  // ↳ Führt den Zweig aus, wenn zoom>1&&tasks.Walking
            var v2=Screen(S.Player.Pos);  // ↳ Initialisiert v2 mit Screen(S.Player.Pos)
            pan+=new Vector2(Math.Clamp(v2.X,160,1440),Math.Clamp(v2.Y,150,820))-v2;  // ↳ Ergänzt pan um new Vector2(Math.Clamp(v2.X…
            ClampPan();  // ↳ Ruft ClampPan auf
        }  // ↳ Ende von Bedingung zoom>1&&tasks.Walking
    }  // ↳ Ende von _PhysicsProcess
    public override void _Process(double delta){  // ↳ Definiert die Aktion _Process
        toast-=(float)delta;sinceSave+=(float)delta;  // ↳ Zieht (float)delta von toast ab
        if(!pause&&S.Options.Motion)clock+=(float)delta;  // ↳ Ergänzt clock um (float)delta, falls !pause&&S.Options.Motion
        if(!pause&&page==""&&!photo&&!focusLost)S.Played+=delta;  // ↳ Ergänzt S.Played um delta, falls !pause&&page==""&&!photo&&!focusLost
        PlayMusic();  // ↳ Ruft PlayMusic auf
        if(sinceSave>12&&!readOnly){sinceSave=0;Save();}  // ↳ Führt den Zweig aus, wenn sinceSave>12&&!readOnly
        if(inTest)RunTest();  // ↳ Ruft RunTest auf, falls inTest
        QueueRedraw();  // ↳ Ruft QueueRedraw auf
    }  // ↳ Ende von _Process
    static Vector2 V(P p)=>new((float)p.X,(float)p.Y);  // ↳ V liefert eine neue Instanz mit ((float)p.X,(float)p.Y)
    static P At(Vector2 v)=>new(v.X,v.Y);  // ↳ At liefert eine neue Instanz mit (v.X,v.Y)
    Vector2 Screen(P p)=>V(p)*zoom+pan;  // ↳ Screen liefert V(p)*zoom+pan
    P World(Vector2 m)=>At((m-pan)/zoom);  // ↳ World liefert At((m-pan)/zoom)
    void ClampPan(){pan=pan.Clamp(new Vector2(1600,1000)*(1-zoom),Vector2.Zero);}  // ↳ Definiert die Aktion ClampPan
    void Zoom(float step,Vector2 fixedAt){  // ↳ Definiert die Aktion Zoom
        var p=World(fixedAt);  // ↳ Initialisiert p mit World(fixedAt)
        zoom=Math.Clamp(zoom*step,1f,2.5f);pan=fixedAt-V(p)*zoom;ClampPan();  // ↳ Setzt zoom auf den begrenzten Wert aus (zoom*step,1f,2.5f)
    }  // ↳ Ende von Zoom
    void Choose(string k){  // ↳ Definiert die Aktion Choose
        Open("");selected=[];tool=k;  // ↳ Ruft Open mit "" auf
        if(k=="seed")Open("seeds");  // ↳ Ruft Open mit "seeds" auf, falls k=="seed"
        if(k=="build")Open("decor");  // ↳ Ruft Open mit "decor" auf, falls k=="build"
    }  // ↳ Ende von Choose
    void Reset(){  // ↳ Definiert die Aktion Reset
        if(page!=""){Open("");return;}  // ↳ Führt den Zweig aus, wenn page!=""
        if(photo){photo=false;return;}  // ↳ Führt den Zweig aus, wenn photo
        tasks.Clear();finishAfter=false;Choose("hand");  // ↳ Leert tasks
    }  // ↳ Ende von Reset
    void MapInfo(Tile t){pick=t.Id;Open("inspect");}  // ↳ Definiert die Aktion MapInfo
    void Undo(){  // ↳ Definiert die Aktion Undo
        if(tasks.Jobs.Count!=0){Toast("Schließe zuerst die Arbeiten ab oder brich sie ab.");return;}  // ↳ Führt den Zweig aus, wenn tasks.Jobs.Count!=0
        selected=[];Feedback(game.Undo());  // ↳ Setzt selected auf []
    }  // ↳ Ende von Undo
    void TogglePause(){pause=!pause;}  // ↳ Definiert die Aktion TogglePause
    void Speed(){S.Options.Pace=S.Options.Pace==4?1:S.Options.Pace*2;}  // ↳ Definiert die Aktion Speed
    void Hotkey(InputEventKey k){  // ↳ Definiert die Aktion Hotkey
        var key=k.Keycode;  // ↳ Initialisiert key mit k.Keycode
        if(key==Key.Escape){Reset();return;}  // ↳ Führt den Zweig aus, wenn key==Key.Escape
        if(page!="")return;  // ↳ Beendet den Aufruf, falls page!=""
        if(key==Key.P){photo=!photo;return;}  // ↳ Führt den Zweig aus, wenn key==Key.P
        if(photo)return;  // ↳ Beendet den Aufruf, falls photo
        if(tool=="move"&&selected.Length>0){  // ↳ Führt den Zweig aus, wenn tool=="move"&&selected.Length>0
            if(key is Key.Left or Key.Up or Key.Down or Key.Right){  // ↳ Führt den Zweig aus, wenn key is Key.Left or Key.Up or Key.Down or…
                var d=new P(key==Key.Left?-1:key==Key.Right?1:0,key==Key.Up?-1:key==Key.Down?1:0);  // ↳ Initialisiert d mit ein neues Objekt vom Typ P
                var a=S.Find(selected[0])!;  // ↳ Initialisiert a mit S.Find(selected[0])!
                keyTarget=(keyTarget??a.Pos)+(free?d*5:GardenMap.Offset(d,a.Diag));  // ↳ Setzt keyTarget auf (keyTarget??a.Pos)+(free?d*5:GardenMap…
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung key is Key.Left or Key.Up or Key…
            if(key==Key.Enter&&keyTarget!=null){Begin(keyTarget.Value);return;}  // ↳ Führt den Zweig aus, wenn key==Key.Enter&&keyTarget!=null
        }  // ↳ Ende von Bedingung tool=="move"&&selected.Length>0
        if(k.CtrlPressed){  // ↳ Führt den Zweig aus, wenn k.CtrlPressed
            if(key==Key.S)Save(true);if(key==Key.Z)Undo();return;  // ↳ Speichert über Save, falls key==Key.S
        }  // ↳ Ende von Bedingung k.CtrlPressed
        int i=(int)key-(int)Key.Key1;  // ↳ Initialisiert i mit (int)key-(int)Key.Key1
        if(i>=0&&i<8){Choose(keys[i]);return;}  // ↳ Führt den Zweig aus, wenn i>=0&&i<8
        switch(key){  // ↳ Wählt den Fall für key
            case Key.Space:TogglePause();break;  // ↳ Behandelt den Wert Key.Space
            case Key.T:Speed();break;  // ↳ Behandelt den Wert Key.T
            case Key.F2:Open("save");break;  // ↳ Behandelt den Wert Key.F2
            case Key.F3:showStats=!showStats;break;  // ↳ Behandelt den Wert Key.F3
            case Key.F11:WindowMode();break;  // ↳ Behandelt den Wert Key.F11
            case Key.F:area=!area;break;  // ↳ Behandelt den Wert Key.F
            case Key.G:free=!free;break;  // ↳ Behandelt den Wert Key.G
            case Key.R:diagonal=!diagonal;break;  // ↳ Behandelt den Wert Key.R
            case Key.M:Open("market");break;  // ↳ Behandelt den Wert Key.M
            case Key.L:Open("stock",1);break;  // ↳ Behandelt den Wert Key.L
            case Key.I:Open("stock");break;  // ↳ Behandelt den Wert Key.I
            case Key.O:Open("quests");break;  // ↳ Behandelt den Wert Key.O
            case Key.K:Open("kitchen");break;  // ↳ Behandelt den Wert Key.K
            case Key.N:Choose("soil");break;  // ↳ Behandelt den Wert Key.N
            case Key.V:Choose("move");break;  // ↳ Behandelt den Wert Key.V
            case Key.B:Open("book");break;  // ↳ Behandelt den Wert Key.B
            case Key.J:Open("news");break;  // ↳ Behandelt den Wert Key.J
            case Key.Q:Open("queue");break;  // ↳ Behandelt den Wert Key.Q
            case Key.H:Open("help");break;  // ↳ Behandelt den Wert Key.H
            case Key.E:Open("end");break;  // ↳ Behandelt den Wert Key.E
            case Key.C:zoom=1;pan=Vector2.Zero;break;  // ↳ Behandelt den Wert Key.C
            case Key.Plus:case Key.Equal:Zoom(1.13f,new(800,500));break;  // ↳ Behandelt den Wert Key.Plus
            case Key.Minus:Zoom(.88f,new(800,500));break;  // ↳ Behandelt den Wert Key.Minus
        }  // ↳ Ende von Fallunterscheidung für key
    }  // ↳ Ende von Hotkey
    void WindowMode(){  // ↳ Definiert die Aktion WindowMode
        GetWindow().Mode=GetWindow().Mode==Window.ModeEnum.Fullscreen?Window.ModeEnum.Windowed:Window.ModeEnum.Fullscreen;  // ↳ Setzt GetWindow().Mode auf je nach GetWindow().Mode==Window… entweder Window.ModeEnum… oder Window.ModeEnum…
    }  // ↳ Ende von WindowMode
    Tile? Hit(P point)=>S.Tiles.FirstOrDefault(t=>GardenMap.Covers(t,point));  // ↳ Hit liefert den ersten Treffer oder den Standardwert aus S.Tiles
    P Delta(P p){  // ↳ Definiert Delta mit Rückgabetyp P
        var a=S.Find(selected[0])!;  // ↳ Initialisiert a mit S.Find(selected[0])!
        return (free?p:GardenMap.Snap(p,a.Diag,a.Pos))-a.Pos;  // ↳ Liefert (free?p:GardenMap.Snap(p,a.Diag,a.Pos))-a…
    }  // ↳ Ende von Delta
    void Preview(P p){  // ↳ Definiert die Aktion Preview
        if(drag==null||page!=""||photo)return;  // ↳ Beendet den Aufruf, falls drag==null||page!=""||photo
        if(tool is "hoe" or "build"){  // ↳ Führt den Zweig aus, wenn tool is "hoe" or "build"
            previews=GardenMap.Row(drag.Value,p,diagonal,area||Input.IsKeyPressed(Key.Shift))  // ↳ Setzt previews auf eine Liste aus GardenMap.Row(drag.Value,p,diagonal…
                .Select(pos=>new Job(tool,pos,0,decor,diagonal)).ToList();  // ↳ Ergänzt die Argumente von GardenMap.Row(drag.Value,p…
        }else if(tool!="move"){  // ↳ Ende von Bedingung tool is "hoe" or "build"
            var t=Hit(p);  // ↳ Initialisiert t mit Hit(p)
            if(t!=null&&!previews.Any(j=>j.Id==t.Id))previews.Add(new(tool,t.Pos,t.Id,seed));  // ↳ Ergänzt new(tool,t.Pos,t.Id,seed) in previews, falls t!=null&&!previews.Any(j=>j.Id==t.Id)
        }  // ↳ Ende von Bedingung tool!="move"
    }  // ↳ Ende von Preview
    Tile AsTile(Job j)=>new(){Kind=j.Tool=="hoe"?"bed":j.Choice,Pos=j.Point,Diag=j.Diag};  // ↳ AsTile liefert eine neue Instanz mit ()
    IEnumerable<(Job job,bool valid,decimal cost)> BuildPlan(){  // ↳ Definiert BuildPlan mit Rückgabetyp IEnumerable<(Job job,bool valid,decimal…
        var waiting=tasks.Jobs.Where(j=>j.Tool is "hoe" or "build").Select(AsTile).ToList();  // ↳ Initialisiert waiting mit eine Liste aus tasks.Jobs.Where(j=>j.Tool is "hoe" or…
        decimal remaining=S.Money-waiting.Sum(t=>t.Bed?0:Book.Decor[t.Kind].Cost);int room=80-tasks.Jobs.Count;  // ↳ Initialisiert remaining mit S.Money-waiting.Sum(t=>t.Bed?0:Book.Decor…
        foreach(var j in previews){  // ↳ Verarbeitet jedes j aus previews
            var t=AsTile(j);decimal cost=t.Bed?0:Book.Decor[t.Kind].Cost;  // ↳ Initialisiert t mit AsTile(j)
            bool ok=remaining>=cost&&room>0&&game.CanPlace(t)&&!waiting.Any(o=>GardenMap.Overlap(o,t));  // ↳ Initialisiert ok mit remaining>=cost&&room>0&&game.CanPlace(t…
            if(ok){remaining-=cost;room--;}  // ↳ Führt den Zweig aus, wenn ok
            yield return(j,ok,cost);  // ↳ Gibt (j,ok,cost) als nächsten Wert aus
        }  // ↳ Ende von Schleife über previews
    }  // ↳ Ende von BuildPlan
    void Begin(P p){  // ↳ Definiert die Aktion Begin
        var t=Hit(p);  // ↳ Initialisiert t mit Hit(p)
        if(tool=="soil"){if(t?.Bed==true)MapInfo(t);else Toast("Klicke auf ein Beet.");return;}  // ↳ Führt den Zweig aus, wenn tool=="soil"
        if(tool=="move"){  // ↳ Führt den Zweig aus, wenn tool=="move"
            if(tasks.Jobs.Count>0){Toast("Schließe erst die Arbeitsfolge ab.");return;}  // ↳ Führt den Zweig aus, wenn tasks.Jobs.Count>0
            if(selected.Length>0){  // ↳ Führt den Zweig aus, wenn selected.Length>0
                var r=game.Move(selected,Delta(p));Feedback(r);if(r.Ok)selected=[];return;  // ↳ Initialisiert r mit game.Move(selected,Delta(p))
            }  // ↳ Ende von Bedingung selected.Length>0
        }  // ↳ Ende von Bedingung tool=="move"
        if(tool=="hand"){  // ↳ Führt den Zweig aus, wenn tool=="hand"
            if(t?.Crop!=""&&t?.Bed==true&&Input.IsKeyPressed(Key.Shift)){MapInfo(t);return;}  // ↳ Führt den Zweig aus, wenn t?.Crop!=""&&t?.Bed==true&&Input…
            if(t==null){  // ↳ Führt den Zweig aus, wenn t==null
                foreach(var (id,b) in Book.Buildings)if(p.X>=b.Rect[0]&&p.X<=b.Rect[2]&&p.Y>=b.Rect[1]&&p.Y<=b.Rect[3]){  // ↳ Setzt Begin fort
                    Open(id=="coop"?"hens":id=="home"?"book":id=="shop"?"market":"stock",id=="house"?1:0);return;  // ↳ Ruft Open auf
                }  // ↳ Ende von Bedingung p.X>=b.Rect[0]&&p.X<=b.Rect[2…
                if((p-new P(1030,660)).Size<93){Open("hens");return;}  // ↳ Führt den Zweig aus, wenn (p-new P(1030,660)).Size<93
            }  // ↳ Ende von Bedingung t==null
            if(t?.Bed==true&&t.Crop==""){pick=t.Id;Open("seeds",1);return;}  // ↳ Führt den Zweig aus, wenn t?.Bed==true&&t.Crop==""
        }  // ↳ Ende von Bedingung tool=="hand"
        drag=tool is "hoe" or "build"&&!free?GardenMap.Snap(p,diagonal):p;previews.Clear();Preview(p);  // ↳ Setzt drag auf je nach tool is "hoe" or… entweder GardenMap.Snap(p… oder p
    }  // ↳ Ende von Begin
    void End(P p){  // ↳ Definiert die Aktion End
        if(drag is not {} a)return;  // ↳ Beendet den Aufruf, falls drag is not {} a
        Preview(p);drag=null;  // ↳ Ruft Preview mit p auf
        if(tool=="move"){  // ↳ Führt den Zweig aus, wenn tool=="move"
            var group=(p-a).Size<12?S.Tiles.Where(t=>GardenMap.Covers(t,p)).Take(1):  // ↳ Initialisiert group mit je nach (p-a).Size<12 entweder S.Tiles.Where(t… oder S.Tiles.Where(t…
                S.Tiles.Where(t=>t.X>=Math.Min(a.X,p.X)&&t.Y>=Math.Min(a.Y,p.Y)&&t.X<=Math.Max(a.X,p.X)&&t.Y<=Math.Max(a.Y,p.Y));  // ↳ Ruft S.Tiles.Where auf
            keyTarget=null;selected=group.OrderBy(t=>(t.Pos-a).Size).Select(t=>t.Id).ToArray();  // ↳ Setzt keyTarget auf null
            Toast(selected.Length==0?"Keine Auswahl.":"Ziel für die Gruppe wählen.");return;  // ↳ Ruft Toast auf
        }  // ↳ Ende von Bedingung tool=="move"
        if(tool is "hoe" or "build"){  // ↳ Führt den Zweig aus, wenn tool is "hoe" or "build"
            var jobs=BuildPlan().Where(x=>x.valid).Select(x=>x.job).ToList();  // ↳ Initialisiert jobs mit eine Liste aus BuildPlan().Where(x=>x.valid).Select(x=>x…
            if(jobs.Count==0)Toast("Kein Bauplatz oder zu wenige Münzen.");  // ↳ Zeigt den Hinweis „Kein Bauplatz oder zu wenige Münzen.“, falls jobs.Count==0
            foreach(var j in jobs)tasks.Enqueue(j);  // ↳ Verarbeitet jedes j aus jobs
        }else if(tool=="hand"&&previews.Count==0)tasks.Enqueue(new("walk",p));  // ↳ Ende von Bedingung tool is "hoe" or "build"
        else foreach(var j in previews)tasks.Enqueue(j);  // ↳ Führt den Alternativzweig aus
        if(pause&&tasks.Jobs.Count>0)Toast("Pausiert · Leertaste zum Fortsetzen");  // ↳ Zeigt den Hinweis „Pausiert · Leertaste zum Fortsetzen“, falls pause&&tasks.Jobs.Count>0
        previews.Clear();  // ↳ Leert previews
    }  // ↳ Ende von End
    public override void _UnhandledInput(InputEvent e){  // ↳ Definiert die Aktion _UnhandledInput
        if(fileDialog!=null)return;  // ↳ Beendet den Aufruf, falls fileDialog!=null
        if(e is InputEventKey k&&k.Pressed&&!k.Echo){Hotkey(k);return;}  // ↳ Führt den Zweig aus, wenn e is InputEventKey k&&k.Pressed&&!k.Echo
        if(e is InputEventMouseMotion m){  // ↳ Führt den Zweig aus, wenn e is InputEventMouseMotion m
            mouse=m.Position;keyTarget=null;  // ↳ Setzt mouse auf m.Position
            if(panning&&page==""){pan+=m.Relative;ClampPan();}  // ↳ Führt den Zweig aus, wenn panning&&page==""
            Preview(World(mouse));return;  // ↳ Ruft Preview mit World(mouse) auf
        }  // ↳ Ende von Bedingung e is InputEventMouseMotion m
        if(e is not InputEventMouseButton b)return;  // ↳ Beendet den Aufruf, falls e is not InputEventMouseButton b
        mouse=b.Position;  // ↳ Setzt mouse auf b.Position
        if(b.ButtonIndex is MouseButton.WheelDown or MouseButton.WheelUp){  // ↳ Führt den Zweig aus, wenn b.ButtonIndex is MouseButton.WheelDown…
            if(page==""&&b.Pressed)Zoom(b.ButtonIndex==MouseButton.WheelUp?1.12f:.89f,mouse);return;  // ↳ Ruft Zoom auf, falls page==""&&b.Pressed
        }  // ↳ Ende von Bedingung b.ButtonIndex is MouseButton…
        if(b.ButtonIndex==MouseButton.Right){  // ↳ Führt den Zweig aus, wenn b.ButtonIndex==MouseButton.Right
            if(b.Pressed){  // ↳ Führt den Zweig aus, wenn b.Pressed
                if(page!=""||photo){Reset();return;}  // ↳ Führt den Zweig aus, wenn page!=""||photo
                if(zoom<=1||tasks.Jobs.Count>0||drag!=null||selected.Length>0)Reset();  // ↳ Ruft Reset auf, falls zoom<=1||tasks.Jobs.Count>0||drag!…
            }  // ↳ Ende von Bedingung b.Pressed
            panning=b.Pressed;return;  // ↳ Setzt panning auf b.Pressed
        }  // ↳ Ende von Bedingung b.ButtonIndex==MouseButton.Right
        if(b.ButtonIndex!=MouseButton.Left)return;  // ↳ Beendet den Aufruf, falls b.ButtonIndex!=MouseButton.Left
        if(!b.Pressed){End(World(mouse));return;}  // ↳ Führt den Zweig aus, wenn !b.Pressed
        foreach(var h in buttons.AsEnumerable().Reverse())if(h.rect.HasPoint(mouse)){h.fire();return;}  // ↳ Verarbeitet jedes h aus buttons.AsEnumerable().Reverse()
        if(page==""&&!photo)Begin(World(mouse));  // ↳ Ruft Begin mit World(mouse) auf, falls page==""&&!photo
    }  // ↳ Ende von _UnhandledInput
}  // ↳ Ende von Garden
