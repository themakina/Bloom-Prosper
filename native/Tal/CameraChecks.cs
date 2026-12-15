using Godot;

namespace Tal;

public partial class Main
{
    // Last client probe. Only the in-memory test world is replaced. No slot is saved.
    internal void CameraChecks()
    {
        if(!Testing)throw new InvalidOperationException("Kameraprobe nur im isolierten Test.");
        phase="Kamera";
        LoadWorld(Valley.Create(263));
        var w=World;
        var home=w.GetChildren().OfType<MeshInstance3D>().Single(m=>m.Position.IsEqualApprox(WorldView.Locate(V.Home)));
        var sky=w.GetChildren().OfType<WeatherView>().Single();
        sky.Fly(0,"sun",0,1);var bird=sky.Scout;
        sky.Fly(0,"sun",0,1);Must(sky.Flying&&bird==sky.Scout,"Pause über dem Hof");
        sky.Fly(.1f,"sun",0,1);Must(bird!=sky.Scout&&sky.Scout.Origin.Y>9&&(!pictures||sky.Applied),"Flugbahn");
        sky.Fly(.1f,"rain",0,1);Must(!sky.Flying,"Regenflug");
        sky.Fly(.1f,"sun",3,1);Must(!sky.Flying,"Winter");
        sky.Fly(.1f,"sun",1,0);Must(!sky.Flying,"Nacht");
        foreach(var site in V.S.Sites.Where(s=>s.Kind is "hut" or "house" or "well" or "market" or "inn")){
            var part=w.GetChildren().OfType<MeshInstance3D>().Single(m=>m.Position.IsEqualApprox(WorldView.Locate(site)));
            var bounds=part.Transform*part.GetAabb();
            Must(bounds.Size.X<=site.W+.005f&&bounds.Size.Z<=site.D+.005f&&bounds.End.Y>1,"Grundriss "+site.Kind);
        }
        GD.Print("OK Landhaus · Grundrisse, Flugbewegung, Pause, Regen, Nacht und Winter");
        var start=new Vector3(3,0,3);
        const float h=1f/60;
        void Pose(Vector3 centre,float distance,float pitch,float yaw=0){
            w.Focus(centre,distance);w.Pitch=pitch;w.Yaw=yaw;w.Camera(V,h,true);
        }
        Vector3 GroundAt(Vector2 p)=>w.Ground(p)??throw new InvalidOperationException("Bodenanker fehlt.");

        Pose(start,24,.85f);
        var cursor=GetViewport().GetVisibleRect().Size*new Vector2(.6125f,.51333f);
        var anchor=GroundAt(cursor);
        for(int i=0;i<5;i++)w.Zoom(cursor,.84f);
        for(int i=0;i<120;i++){
            w.Camera(V,h);
            Must(GroundAt(cursor).DistanceTo(anchor)<.003f,"Zoomanker driftet");
        }
        var end=cursor+new Vector2(40,39);
        w.Pan(cursor,end);
        for(int i=0;i<120;i++)w.Camera(V,h);
        Must(GroundAt(end).DistanceTo(anchor)<.003f,"Ziehen verliert den Bodenpunkt");

        void Send(InputEvent input){
            QaInput=true;
            try{_Input(input);}finally{QaInput=false;input.Dispose();}
        }
        Pose(start,24,.85f);
        var old=ValleyStore.Encode(V);
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.WheelUp,Factor=.5f,Pressed=true});
        Must(w.Distance<24&&w.Distance>24*.84f,"Teilimpuls");
        float zoom=w.Distance;
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.WheelDown,AltPressed=true,Pressed=true});
        Must(w.Pitch<.84f&&w.Distance==zoom,"Alt und Rad");
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.WheelUp,ShiftPressed=true,Pressed=true});
        Must(w.Yaw<0&&w.Distance==zoom,"Umschalt und Rad");
        Send(new InputEventMagnifyGesture{Position=cursor,Factor=1.2f});
        Must(w.Distance<zoom,"Zweifingerzoom");
        zoom=w.Distance;
        float heading=w.Yaw;
        Send(new InputEventPanGesture{Position=cursor,Delta=new(1,-.4f)});
        Must(w.Yaw<heading&&w.Distance<zoom,"Zweifingerbewegung");
        zoom=w.Distance;
        Send(new InputEventPanGesture{Position=new(300,60),Delta=new(0,1)});
        Must(w.Distance==zoom,"Kein Zoom auf der Leiste");
        float pitchBefore=w.Pitch;
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.Left,AltPressed=true,Pressed=true});
        Send(new InputEventMouseMotion{Position=cursor,Relative=new(24,18)});
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.Left,Pressed=false});
        Must(!padDrag&&w.Pitch>pitchBefore&&old.SequenceEqual(ValleyStore.Encode(V)),"Orbit ohne Weltauftrag");
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.Middle,Pressed=true});
        Send(new InputEventMouseMotion{Position=cursor,Relative=new(0,2000)});
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.Middle,Pressed=false});
        Must(!orbit&&w.Pitch==1.53f,"Neigungsgrenze");
        Desk.FlipX=Desk.FlipY=Desk.FlipZoom=true;
        Desk.ZoomRate=50;
        Pose(start,24,.85f);
        Send(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.WheelUp,Factor=1,Pressed=true});
        Must(Math.Abs(w.Distance-24/MathF.Sqrt(.84f))<.001,"Zoomrichtung und Tempo");
        Send(new InputEventPanGesture{Position=cursor,Delta=new(1,-1),AltPressed=true});
        Must(w.Yaw>0&&w.Pitch<.85f,"Invertierte Touchpad-Achsen");
        Desk.FlipX=Desk.FlipY=Desk.FlipZoom=false;Desk.ZoomRate=100;
        Mapping=Array.FindIndex(Bindings,b=>b.Id=="cw");Listening=true;
        using(var remap=new InputEventKey{Keycode=Key.O,Pressed=true})Must(ShortcutEvent(remap)&&Shortcut("cw")==Key.O,"Drehtaste");
        Desk.Keys.Remove("cw");Mapping=0;PersistDesk();
        zoom=w.Distance;
        GD.Print("OK Touchpad · invertierte Achsen, Zoomtempo, Tastenwechsel und Profil");
        Open("shop");
        Send(new InputEventMagnifyGesture{Position=cursor,Factor=.55f});
        Must(w.Distance==zoom,"Kein Zoom im Handel");
        Open("");
        SwitchPhoto();
        Send(new InputEventPanGesture{Position=cursor,Delta=new(0,1)});
        Must(w.Distance>zoom,"Touchpad im Fotomodus");SwitchPhoto();
        GD.Print("OK Orbit · Teilimpuls, Alt, Umschalt, Radziehen, Gesten, Eingabeschutz und Fotomodus");

        // Synthetic time steps compare travel distance, not rendering performance.
        foreach(int hz in new[]{30,60,144}){
            Pose(start,20,.9f);
            float dt=1f/hz;
            for(int i=0;i<hz;i++){w.Move(Vector2.Right,dt);w.Camera(V,dt);}
            for(int i=0;i<hz;i++)w.Camera(V,dt);
            Must(w.Look.DistanceTo(start+Vector3.Right*14.2f)<.003f,"Schwenk bei "+hz+" Hz");
        }

        Pose(new(-17,0,(float)V.Home.Z-4),4,.19f);
        bool crossed=false;
        for(int i=0;i<420;i++){
            float prev=w.Eye.Position.Y;
            w.Move(Vector2.Right,h);w.Camera(V,h);
            var p=w.Eye.Position;
            Must(p.Y>=1.49f&&Math.Abs(prev-p.Y)<.12f,"Sprung bei der Dachüberfahrt");
            if(p.X>=V.Home.At.X&&p.X<V.Home.At.X+V.Home.W){
                crossed=true;
                Must(p.Y>=home.GetAabb().End.Y+.1f,"Kamera im Dach");
            }
        }
        Must(crossed,"Dach verfehlt");
        foreach(float pitch in new[]{.19f,1.53f})for(int i=0;i<72;i++){
            Pose(new(35,0,-35),110,pitch,i*Mathf.Pi/36);
            var p=w.Eye.Position;
            Must(p.IsFinite()&&p.Y>=Landscape.Height(p.X,p.Z,V.S.Seed)+1.49f,"Geländefreiheit");
        }

        // From behind the home, the entrance lies behind its visible rear wall.
        int n=home.Mesh.GetSurfaceCount();
        var original=Enumerable.Range(0,n).Select(home.GetSurfaceOverrideMaterial).ToArray();
        var shared=Enumerable.Range(0,n).Select(home.Mesh.SurfaceGetMaterial).ToArray();
        Pose(start,12,.19f,Mathf.Pi);
        w.Follow=true;w.Camera(V,h,true);
        Must(n>0&&shared.Any(s=>s is ShaderMaterial),"Keine Materialprobe");
        for(int i=0;i<n;i++){
            Must(home.GetSurfaceOverrideMaterial(i) is StandardMaterial3D faded&&faded.AlbedoColor.A<.05f,
                "Figur verdeckt");
            Must(home.Mesh.SurfaceGetMaterial(i)==shared[i]&&shared[i]!=home.GetSurfaceOverrideMaterial(i)
                &&(shared[i] is not StandardMaterial3D paint||paint.AlbedoColor.A>.1f),"Gemeinsames Material verändert");
        }
        w.Follow=false;
        for(int i=0;i<30;i++)w.Camera(V,h);
        for(int i=0;i<n;i++)Must(home.GetSurfaceOverrideMaterial(i)==original[i],"Dach bleibt durchsichtig");
        GD.Print("OK KAMERA · Zoomanker · Ziehen · 30/60/144 Hz · Dach · 144 Geländeproben · Durchsicht");
    }
}
