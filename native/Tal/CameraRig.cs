using Godot;

namespace Tal;

public partial class WorldView
{
    const float NearOrbit=1.15f, FarOrbit=110;
    Vector3 focusVelocity;
    float zoomVelocity,followHeight,clearance;
    bool flight;
    float facadeHeight;
    public bool RapidEase;

    public void Focus(Vector3 point,float distance=22)
    {
        Follow=false;closeBed=0;
        facadeHeight=0;
        Target=new(point.X,0,point.Z);
        Distance=Math.Clamp(distance,NearOrbit,FarOrbit);
        flight=true;
        focusVelocity=Vector3.Zero;
        zoomVelocity=0;
    }

    int closeBed;
    internal void FrameBed(Site site){
        // Keep a strip of soil in front of the stems. A slight diagonal
        // separates the rows when viewed from the entrance of the house.
        bool glass=site.Kind=="glass";
        float crown=specimens.TryGetValue(site.Id,out var crop)?crop.Mesh.GetAabb().End.Y:0;
        float tall=Mathf.SmoothStep(.32f,1.42f,crown);
        Focus(Locate(site),3.12f+.94f*tall+(glass?.45f:0));
        closeBed=site.Id;
        Yaw=-Mathf.DegToRad(site.Degrees)+.35f;
        Pitch=.66f-.21f*tall;
        facadeHeight=(glass?.28f:0)+Math.Clamp(crown*.45f,.13f,.82f);
    }

    // Search from the street side. Check three sight lines against actual neighbouring
    // meshes once per click, not continuously while the user is orbiting.
    internal void FrameSite(Site b){
        bool square=b.Kind=="market",inn=b.Kind=="inn";
        float turn=-Mathf.DegToRad(b.Degrees);
        float best=float.PositiveInfinity;
        float length=square?24:inn?16:13.6f;
        Focus(Locate(b)+new Vector3(0,0,square?1.64f:.33f).Rotated(Vector3.Up,turn),length);
        facadeHeight=square?1.72f:inn?3.43f:b.Kind is "wood" or "apple"?3.27f:2.16f;
        var aim=OnGround(Target)+Vector3.Up*facadeHeight;
        var blockers=new List<Aabb>();
        foreach(var (id,entry) in view){
            if(id==b.Id)continue;
            void Register(MeshInstance3D shape,Transform3D transform){
                var bounds=transform*shape.GetAabb();
                if(bounds.Size.Y>=1.1f)blockers.Add(bounds.Grow(.18f));
            }
            if(entry.model is MeshInstance3D mesh)Register(mesh,mesh.Transform);
            else foreach(var child in entry.model.GetChildren()){
                if(child is MeshInstance3D part)Register(part,entry.model.Transform*part.Transform);
            }
        }
        foreach(float side in new[]{.38f,-.38f,.04f,.715f,-.715f,1.04f,-1.04f})
            foreach(float extra in new[]{0,.185f,.39f}){
                float pitch=(square?.58f:.312f)+extra;
                float yaw=turn+side;
                var position=aim+new Vector3(0,MathF.Sin(pitch),MathF.Cos(pitch)).Rotated(Vector3.Up,yaw)*length;
                float penalty=extra*7+Math.Abs(Math.Abs(side)-.38f);
                if(penalty>=best)continue;
                foreach(var bounds in blockers){
                    for(int i=-1;i<=1;i++){
                        var end=aim+new Vector3(i*2,0,0).Rotated(Vector3.Up,turn);
                        if(bounds.IntersectsSegment(position,end))penalty+=i==0?10:4;
                    }
                    if(penalty>=best)break;
                }
                if(penalty>=best)continue;
                best=penalty;Yaw=yaw;Pitch=pitch;
            }
    }

    public void Move(Vector2 axis,float dt)
    {
        if(axis.LengthSquared()<.0001f||dt<=0)return;
        Follow=flight=false;facadeHeight=0;closeBed=0;
        var step=axis.Rotated(-angle)*(dt*radius*.71f);
        Target+=new Vector3(step.X,0,step.Y);
    }

    public void Pan(Vector2 last,Vector2 current)
    {
        var pixels=last-current;
        if(pixels.LengthSquared()<.0001f)return;
        Follow=flight=false;facadeHeight=0;closeBed=0;
        // Project both samples through the same actual camera, not its eventual pose.
        // Bound very long ground rays at grazing angles, and allow drags on the sky.
        if(Ground(last) is {} a&&Ground(current) is {} b){
            float limit=radius*pixels.Length()*3/Eye.GetViewport().GetVisibleRect().Size.Y;
            Target+=(a-b).LimitLength(limit);
        }else Move(pixels,1/760f);
    }

    public void Zoom(Vector2 cursor,float factor)
    {
        if(!float.IsFinite(factor)||factor<=0)return;
        if(closeBed==0)facadeHeight=0;
        float next=Math.Clamp(Distance*factor,NearOrbit,FarOrbit);
        flight=false;
        // A wheel burst changes the requested distance several times before a frame.
        // Compute each increment against the *rendered* orbit. Using Distance as divisor
        // here instead makes the anchor creep away from the mouse on every notch.
        if(!Follow&&Ground(cursor) is {} point&&Math.Abs(point.X)<66&&Math.Abs(point.Z)<66)
            Target+=(point-Look)*((Distance-next)/Math.Max(radius,NearOrbit));
        Distance=next;
        if(next>8){closeBed=0;facadeHeight=0;}
    }

    // Exact critically damped step. Translation and radius share a time constant so
    // both track the ground anchor even while accelerating and braking.
    void Ease(float dt,bool instant)
    {
        if(instant){
            Look=Target;radius=Distance;angle=Yaw;elevation=Pitch;
            focusVelocity=Vector3.Zero;zoomVelocity=0;flight=false;
            return;
        }
        if(Follow||Look.DistanceSquaredTo(Target)<.0004f&&Math.Abs(radius-Distance)<.02f)flight=false;
        float rate=flight?11f:Follow?22f:19f;
        if(RapidEase)dt*=2.6f;
        float decay=MathF.Exp(-rate*dt);
        var offset=Look-Target;
        var shift=(focusVelocity+rate*offset)*dt;
        Look=Target+(offset+shift)*decay;
        focusVelocity=(focusVelocity-rate*shift)*decay;
        float gap=radius-Distance,step=(zoomVelocity+rate*gap)*dt;
        radius=Math.Clamp(Distance+(gap+step)*decay,NearOrbit,FarOrbit);
        zoomVelocity=(zoomVelocity-rate*step)*decay;
        float weight=1-MathF.Exp(-(flight?7f:15f)*dt);
        angle=Mathf.LerpAngle(angle,Yaw,weight);
        elevation=Mathf.Lerp(elevation,Pitch,weight);
    }

    public void Camera(Valley v,float dt,bool instant=false)
    {
        if(tracked==1&&!v.HelperPresent)Follow=false;
        if(tracked is int actor)Target=Locate(v.S.People[actor]);
        int turn=v.Hall.Turn,limit=v.Hall.LimitZ;
        Target.X=Math.Clamp(Target.X,turn==2?-63:turn==3?limit:-35,turn==0?63:turn==1?-limit:35);
        Target.Z=Math.Clamp(Target.Z,turn==3?-63:turn==0?limit:-35,turn==1?63:turn==2?-limit:35);Target.Y=Rise(Target.X,Target.Z);
        Pitch=Math.Clamp(Pitch,.19f,1.53f);Distance=Math.Clamp(Distance,NearOrbit,FarOrbit);
        Ease(dt,instant);
        float height=facadeHeight;
        if(Follow){
            float aimHeight=tracked is int id&&id<people.Count?people[id].HeadHeight:1.55f;
            height=Mathf.Lerp(aimHeight,.855f,Mathf.SmoothStep(1.15f,3.54f,radius));
        }
        followHeight=Mathf.Lerp(followHeight,height,instant?1:1-MathF.Exp(-12*dt));
        var aim=Look+Vector3.Up*followHeight;
        float reach=radius*MathF.Cos(elevation);
        var eye=aim+new Vector3(MathF.Sin(angle)*reach,MathF.Sin(elevation)*radius,MathF.Cos(angle)*reach);
        float minimum=Follow?1.5f:Mathf.Lerp(.29f,1.5f,Mathf.SmoothStep(1.35f,4f,radius));
        float floor=Math.Max(0,Landscape.Height(eye.X,eye.Z,v.S.Seed))+Rise(eye.X,eye.Z)+minimum;
        // Roof clearance is a constraint on the eye only. It never writes back into
        // the desired orbit or pans the farm sideways when passing a chimney.
        foreach(var site in v.S.Sites){
            if(!site.Solid||site.Kind is "wood" or "apple")continue;
            // A greenhouse faded for inspection no longer forces the camera
            // above its ridge. The other roofs still constrain the orbit.
            if(site.Id==closeBed&&site.Kind=="glass"&&radius<8.5f&&
                Look.DistanceSquaredTo(Locate(site) with {Y=Look.Y})<=3.61f)continue;
            float x=Math.Max(0,Math.Abs(eye.X-(float)site.X)-site.W*.5f-.55f);
            float z=Math.Max(0,Math.Abs(eye.Z-(float)site.Z)-site.D*.5f-.55f);
            if(site.Angled){
                var q=site.Shape.Local(eye.X,eye.Z);
                x=Math.Max(0,Math.Abs((float)q.Across)-site.Width*.5f-.55f);
                z=Math.Max(0,Math.Abs((float)q.Forward)-site.Depth*.5f-.55f);
            }
            float d=x*x+z*z;
            if(d>=36f)continue;
            // Read the finished roof (including chimney) only inside the local
            // approach zone. Freshly placed sites can precede their mesh by one tick.
            float top=site.Kind switch{
                "pond" or "lake" or "border"=>1.35f,
                "inn"=>9,"house"=>8.5f,"hut"=>6,"lamp"=>4,"shed" or "glass"=>5,
                "kitchen"=>5.4f,"coop"=>3.4f,"fence"=>1.5f,"wood"=>5.7f,_=>3.7f};
            if(view.TryGetValue(site.Id,out var visible)&&visible.model is MeshInstance3D shape)
                top=shape.GetAabb().End.Y+.34f;
            top+=Rise((float)site.X,(float)site.Z);
            if(top<=floor||top<=eye.Y)continue;
            float buffer=Follow?Mathf.Lerp(.48f,1.8f,Mathf.SmoothStep(1.15f,3.6f,radius)):1.8f;
            float width=Math.Clamp((top-eye.Y)*.88f,buffer,6f);
            if(d>=width*width)continue;
            float t=1-MathF.Sqrt(d)/width;
            float baseY=Math.Max(minimum,eye.Y);
            floor=Math.Max(floor,Mathf.Lerp(baseY,top,t*t*(3-2*t)));
        }
        float lift=Math.Max(0,floor-eye.Y);
        clearance=instant?lift:Math.Max(lift,clearance*MathF.Exp(-8*dt));
        eye.Y+=clearance;
        Eye.Position=eye;
        land.CullMeadow(eye);
        Eye.LookAt(aim);
        RenderingServer.GlobalShaderParameterSet("bp_focus",new Vector4(aim.X,aim.Y,aim.Z,eye.DistanceTo(aim)));
        RevealPlayer(v,eye,dt,instant);
    }

    // GeometryInstance3D.Transparency is ignored by GL Compatibility. Fade the
    // foreground building's private surface overrides, never the shared meshes.
    sealed class Cover
    {
        public readonly MeshInstance3D Model;
        public float Opacity=1;
        public bool Blocking;
        readonly List<Label3D> signs=[];
        readonly List<(MeshInstance3D Part,int Index,Material? Previous,StandardMaterial3D? Source,StandardMaterial3D Copy,Color Tint)> surfaces=[];
        public Cover(MeshInstance3D model)
        {
            Model=model;
            Register(model);
            foreach(var child in model.GetChildren()){
                if(child is Label3D sign)signs.Add(sign);
                // Only structural parts. Plants and their soil keep their own shaders.
                if(child is MeshInstance3D part&&part.Name.ToString() is "Schiebetür" or "Dachflügel" or "Unterarm" or "Oberarm")
                    Register(part);
            }
        }
        void Register(MeshInstance3D model)
        {
            for(int i=0;i<model.Mesh.GetSurfaceCount();i++){
                var original=model.GetActiveMaterial(i);
                var source=original as StandardMaterial3D;
                // Use a light transparent proxy during occlusion. Keep opaque
                // shaders out of the alpha pass and retain private lamp state.
                var copy=source!=null?(StandardMaterial3D)source.Duplicate():
                    new StandardMaterial3D{VertexColorUseAsAlbedo=true,VertexColorIsSrgb=true};
                if(original.ResourceName=="Klarglas")copy.AlbedoColor=new(1,1,1,.21f);
                copy.Transparency=BaseMaterial3D.TransparencyEnum.Alpha;
                surfaces.Add((model,i,model.GetSurfaceOverrideMaterial(i),source,copy,copy.AlbedoColor));
                model.SetSurfaceOverrideMaterial(i,copy);
            }
        }
        public void Update(float dt,bool instant)
        {
            float goal=Blocking?.035f:1;
            Opacity=instant?goal:Mathf.MoveToward(Opacity,goal,(Blocking?10:5)*dt);
            foreach(var sign in signs)if(IsInstanceValid(sign))sign.Visible=Opacity>.75f;
            foreach(var s in surfaces){
                var tint=s.Tint;
                s.Copy.AlbedoColor=new Color(tint,tint.A*Opacity);
                if(s.Source?.EmissionEnabled==true)s.Copy.EmissionEnergyMultiplier=s.Source.EmissionEnergyMultiplier;
            }
        }
        public void Restore()
        {
            bool live=IsInstanceValid(Model);
            foreach(var s in surfaces){
                if(live&&IsInstanceValid(s.Part))s.Part.SetSurfaceOverrideMaterial(s.Index,s.Previous);
                s.Copy.Dispose();
            }
        }
    }

    readonly Dictionary<int,Cover> covers=[];
    readonly List<int> restored=[];
    public override void _ExitTree()
    {
        foreach(var cover in covers.Values)cover.Restore();
        covers.Clear();
    }
    void RevealPlayer(Valley v,Vector3 eye,float dt,bool instant)
    {
        Site? bed=null;
        if(!Follow&&closeBed!=0){
            bed=v.By(closeBed);
            if(bed==null||Target.DistanceSquaredTo(Locate(bed) with {Y=Target.Y})>3.61f){
                closeBed=0;bed=null;facadeHeight=0;
            }else if(radius>8.5f||Look.DistanceSquaredTo(Target)>3.61f)bed=null;
        }
        if(!Follow&&bed==null&&covers.Count==0)return;
        foreach(var cover in covers.Values)cover.Blocking=false;
        if(Follow||bed!=null){
            var player=bed==null?OnGround(Locate(v.S.People[tracked??0]))+Vector3.Up*.55f:
                OnGround(Locate(bed))+Vector3.Up*facadeHeight;
            foreach(var site in v.S.Sites){
                if(site.Id==bed?.Id&&site.Kind!="glass")continue;
                if(!site.Solid||!view.TryGetValue(site.Id,out var entry)||entry.model is not MeshInstance3D model)continue;
                var box=new Aabb(new(site.At.X-.16f,entry.model.Position.Y,site.At.Z-.16f),new(site.W+.32f,9,site.D+.32f));
                if(!site.Angled&&!box.IntersectsSegment(player,eye))continue;
                // The actual rotated visible mesh can be shorter than its planning volume.
                if(!model.GetAabb().Grow(.13f).IntersectsSegment(model.ToLocal(player),model.ToLocal(eye)))continue;
                if(!covers.TryGetValue(site.Id,out var cover)||cover.Model!=model){
                    cover?.Restore();
                    covers[site.Id]=cover=new Cover(model);
                }
                cover.Blocking=true;
            }
        }
        restored.Clear();
        foreach(var (id,cover) in covers){
            if(IsInstanceValid(cover.Model)){
                cover.Update(dt,instant);
                if(cover.Opacity<1)continue;
            }
            cover.Restore();
            restored.Add(id);
        }
        foreach(int id in restored)covers.Remove(id);
    }
}

public partial class WorldView
{
    // Heading points along the view direction. North is -Z in the minimap.
    public static int Bearing(float yaw)=>Mathf.PosMod(Mathf.RoundToInt(-Mathf.RadToDeg(yaw)),360);
    public int Heading=>Bearing(angle);
    public int Tilt=>Mathf.RoundToInt(Mathf.RadToDeg(Mathf.Atan2(Eye.Position.Y-Look.Y-followHeight,
        new Vector2(Eye.Position.X-Look.X,Eye.Position.Z-Look.Z).Length())));
    public void Turn(float heading,float tilt){
        if(!float.IsFinite(heading)||!float.IsFinite(tilt))return;
        Yaw=Mathf.Wrap(Yaw-Mathf.DegToRad(heading),-Mathf.Pi,Mathf.Pi);
        Pitch=Math.Clamp(Pitch+Mathf.DegToRad(tilt),.19f,1.53f);
    }
    public void Viewpoint(int degrees,float range){
        Pitch=Mathf.DegToRad(degrees);
        Distance=Math.Clamp(range,NearOrbit,FarOrbit);
        flight=true;
    }
}

public partial class Main
{
    internal int CameraSpeed=100;
    bool padDrag;
    float InputScale=>CameraSpeed*.01f;
    float ZoomScale=>Desk.ZoomRate*.01f*(Desk.FlipZoom?-1:1);
    void RotateInput(float x,float y)=>World.Turn(x*InputScale*(Desk.FlipX?-1:1),y*InputScale*(Desk.FlipY?-1:1));
    bool BlockView(Vector2 at)=>!Photo&&(pressWorld||Ui.WindowDragging||Ui.Covered(at)||Ui.Editing||Field.Visible||MustChoose||
        Panel is "day" or "profiles" or "options" or "help" or "village" or "ledger" or "shop" or "flock" or "fishery" or "preserves" or "flora" or "catalog" or "freight" or "farm" or "desk");

    // Precision touchpads may send gestures, fractional wheels or both axes as wheel buttons.
    void ScrollView(Vector2 cursor,Vector2 steps,bool tilt,bool swivel){
        if(!steps.IsFinite())return;
        var s=steps.Clamp(new Vector2(-5,-5),new Vector2(5,5));
        if(tilt)RotateInput(s.X*8,s.Y*5);
        else if(swivel)RotateInput((s.X+s.Y)*9,0);
        else {
            if(s.X!=0)RotateInput(s.X*8,0);
            if(s.Y!=0)World.Zoom(cursor,MathF.Pow(.84f,s.Y*ZoomScale));
        }
    }
    bool CameraInput(InputEvent e){
        if(e is InputEventMagnifyGesture pinch){
            if(!BlockView(pinch.Position)&&pinch.Factor>0&&float.IsFinite(pinch.Factor))
                World.Zoom(pinch.Position,MathF.Pow(Math.Clamp(pinch.Factor,.4f,2.5f),-ZoomScale));
            return true;
        }
        if(e is InputEventPanGesture two){
            if(!BlockView(two.Position))
                ScrollView(two.Position,new Vector2(two.Delta.X,-two.Delta.Y),two.AltPressed,two.ShiftPressed);
            return true;
        }
        if(e is InputEventMouseMotion move){
            if(orbit||padDrag){
                RotateInput(move.Relative.X*.34f,move.Relative.Y*.285f);
                return true;
            }
            if(pan){World.Pan(last,move.Position);last=move.Position;return true;}
        }
        if(e is not InputEventMouseButton m)return false;
        if(m.ButtonIndex==MouseButton.Left&&!m.Pressed&&padDrag){padDrag=false;return true;}
        if(m.ButtonIndex==MouseButton.Middle){
            orbit=m.Pressed&&!pressWorld&&!BlockView(m.Position);
            return true;
        }
        if(m.ButtonIndex==MouseButton.Left&&m.Pressed&&m.AltPressed&&!BlockView(m.Position)){
            padDrag=true;pressWorld=false;Drag=null;return true;
        }
        if(m.ButtonIndex is not (MouseButton.WheelUp or MouseButton.WheelDown or MouseButton.WheelLeft or MouseButton.WheelRight))return false;
        if(m.Pressed&&!BlockView(m.Position)){
            float amount=m.Factor==0?1:MathF.Abs(m.Factor);
            var steps=m.ButtonIndex switch{
                MouseButton.WheelUp=>new Vector2(0,amount),MouseButton.WheelDown=>new Vector2(0,-amount),
                MouseButton.WheelLeft=>new Vector2(-amount,0),_=>new Vector2(amount,0)};
            ScrollView(m.Position,steps,m.AltPressed,m.ShiftPressed);
        }
        return true;
    }
}

public partial class Hud
{
    internal bool WindowDragging=>grab||resize;
    bool settingsCamera;
    void Compass(){
        if(App.Panel!=""||InPanel)return;
        var rect=new Rect2(1403,635,173,59);
        Card(1403,635,173,59,Hot(rect)?Slate:Pine,13);
        var origin=new Vector2(1433,664);
        DrawArc(origin,19,0,Mathf.Tau,38,Sub,1.35f,true);
        var tip=Vector2.Up.Rotated(-Mathf.DegToRad(View.Heading));
        var wing=tip.Orthogonal()*5.8f;
        DrawColoredPolygon([origin+tip*16,origin+wing,origin-wing],Ochre);
        DrawColoredPolygon([origin-tip*14,origin+wing,origin-wing],Milk);
        T("Kamera   "+App.Shortcut("camera"),1462,653,110,15,Sub);
        T($"{View.Heading:000}°   /   {View.Tilt}°",1462,675,106,17,Milk);
        hits.Add((rect,()=>App.StartMenu("camera"),"Kamera"));
    }
    void CameraPanel(){
        Side("Ansicht    /    "+App.Shortcut("camera"),"Kamera",570);
        if(settingsCamera){
            var p=StylePrefs;
            RangeField("view-travel","Bewegen",Left,225,Span,p.Travel,30,180,n=>p.Travel=n,"%",5);
            RangeField("view-zoom","Zoomtempo",Left,270,Span,p.ZoomRate,25,200,n=>p.ZoomRate=n,"%",5);
            Toggle("flip-x",Left,320,Span,"Drehen umkehren",p.FlipX,x=>p.FlipX=x,"Gilt für Tasten, Rad und Touchpad.");
            Toggle("flip-y",Left,361,Span,"Neigen umkehren",p.FlipY,x=>p.FlipY=x,"Gilt für Tasten, Rad und Touchpad.");
            Toggle("flip-zoom",Left,402,Span,"Zoom umkehren",p.FlipZoom,x=>p.FlipZoom=x,"Ändert auch die Richtung der Spreizgeste.");
            Toggle("quick-ease",Left,443,Span,"Kürzer nachgleiten",p.FastEase,x=>p.FastEase=x,"Für sofortiges Umschalten im Spielmenü Kamera direkt wählen.");
            T($"Zoom   {App.Shortcut("in")} / {App.Shortcut("out")}    ·    Fokus per Doppelklick",Left,513,Span,16,Ink);
            T("Alt + linke Taste ziehen dreht und neigt.",Left,539,Span,16,Ink);
            Button(Left,562,Span,41,"Tastenbelegung öffnen",()=>{settingsCamera=false;App.Mapping=Main.Actions.Length;App.Open("desk");},size:16);
            Button(Left,621,142,42,"Vorgaben",()=>{p.FlipX=p.FlipY=p.FlipZoom=p.FastEase=false;p.Travel=p.ZoomRate=App.CameraSpeed=100;},size:16);
            Button(1363,621,190,42,"Zur Ansicht",()=>settingsCamera=false,true,size:16);return;
        }
        Button(Left,226,104,42,"Bodennah",()=>View.Viewpoint(18,9),size:16);
        Button(1319,226,107,42,"Schräg",()=>View.Viewpoint(40,28),size:16);
        Button(1436,226,117,42,"Draufsicht",()=>View.Viewpoint(86,49),size:16);
        RangeField("view-tilt","Neigung",Left,286,Span,Mathf.RoundToInt(Mathf.RadToDeg(View.Pitch)),11,87,n=>View.Pitch=Mathf.DegToRad(n),"°");
        RangeField("view-bearing","Richtung",Left,338,Span,WorldView.Bearing(View.Yaw),0,359,n=>View.Yaw=-Mathf.DegToRad(n),"°");
        RangeField("view-range","Abstand",Left,390,Span,Mathf.RoundToInt(View.Distance),4,110,n=>View.Distance=n,"m");
        RangeField("view-speed","Drehgefühl",Left,442,Span,App.CameraSpeed,30,180,n=>App.CameraSpeed=n,"%",5);
        T($"Blick   {View.Heading:000}°    ·    Neigung   {View.Tilt}°",Left,506,Span,17,Green);
        T("Scrollen oder Finger spreizen zum Zoomen.",Left,533,Span,16,Ink);
        T("Umschalt + Scrollen dreht, Alt neigt.",Left,555,Span,16,Ink);
        Button(Left,575,Span,38,"Steuerung & Touchpad",()=>settingsCamera=true,size:16);
        Button(Left,624,161,42,"Nach Norden",()=>View.Yaw=0,size:16);
        Button(1380,624,173,42,"Zum Hof",App.GoHome,true);
    }
}
