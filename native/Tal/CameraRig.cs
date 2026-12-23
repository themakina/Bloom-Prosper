using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    const float NearOrbit=1.15f, FarOrbit=110;  // ↳ Legt NearOrbit, FarOrbit vom Typ float an
    Vector3 focusVelocity;  // ↳ Legt focusVelocity vom Typ Vector3 an
    float lensRange;  // ↳ Die tatsächliche Entfernung zum Ziel kann über einem Dach größer als der Zoomradius sein.
    float zoomVelocity,followHeight,clearance;  // ↳ Legt zoomVelocity, followHeight, clearance vom Typ float an
    bool flight;  // ↳ Legt flight vom Typ bool an
    float facadeHeight;  // ↳ Legt facadeHeight vom Typ float an
    public bool RapidEase;  // ↳ Legt RapidEase vom Typ bool an

    public void Focus(Vector3 point,float distance=22)  // ↳ Definiert die Aktion Focus
    {  // ↳ Beginn von Focus
        if(Ego)LeaveEgo();  // ↳ Ein Sprung zu einem Ort beendet die Ego-Ansicht (BP-100.03).
        Follow=false;closeBed=0;  // ↳ Setzt Follow auf false
        facadeHeight=0;  // ↳ Setzt facadeHeight auf 0
        Target=new(point.X,0,point.Z);  // ↳ Setzt Target auf eine neue Instanz mit (point.X,0,point.Z)
        Distance=Math.Clamp(distance,NearOrbit,FarOrbit);  // ↳ Setzt Distance auf den begrenzten Wert aus (distance,NearOrbit,FarOrbit)
        flight=true;  // ↳ Setzt flight auf true
        focusVelocity=Vector3.Zero;  // ↳ Setzt focusVelocity auf Vector3.Zero
        zoomVelocity=0;  // ↳ Setzt zoomVelocity auf 0
    }  // ↳ Ende von Focus

    int closeBed;  // ↳ Legt closeBed vom Typ int an
    internal void FrameBed(Site site){  // ↳ Definiert die Aktion FrameBed
        // Keep a strip of soil in front of the stems. A slight diagonal
        // separates the rows when viewed from the entrance of the house.
        bool glass=site.Kind=="glass";  // ↳ Initialisiert glass mit site.Kind=="glass"
        float crown=specimens.TryGetValue(site.Id,out var crop)?crop.Mesh.GetAabb().End.Y:0;  // ↳ Initialisiert crown mit je nach specimens.TryGetValue… entweder crop.Mesh.GetAabb… oder 0
        float tall=Mathf.SmoothStep(.32f,1.42f,crown);  // ↳ Initialisiert tall mit Mathf.SmoothStep(.32f,1.42f,crown)
        Focus(Locate(site),3.12f+.94f*tall+(glass?.45f:0)+(site.Form==null?0:Math.Max(0,Math.Max(site.W,site.D)-2)*1.32f));  // ↳ Ruft Focus auf
        closeBed=site.Id;  // ↳ Setzt closeBed auf site.Id
        Yaw=-Mathf.DegToRad(site.Degrees)+.35f;  // ↳ Setzt Yaw auf -Mathf.DegToRad(site.Degrees)+.35f
        Pitch=.66f-.21f*tall;  // ↳ Setzt Pitch auf .66f-.21f*tall
        UpdateBedFocus(site);  // ↳ Ruft UpdateBedFocus mit site auf
    }  // ↳ Ende von FrameBed

    internal void UpdateBedFocus(Site site){  // ↳ Definiert die Aktion UpdateBedFocus
        if(closeBed!=site.Id)return;  // ↳ Beendet den Aufruf, falls closeBed!=site.Id
        float crown=specimens.TryGetValue(site.Id,out var crop)?crop.Mesh.GetAabb().End.Y:0;  // ↳ Initialisiert crown mit je nach specimens.TryGetValue… entweder crop.Mesh.GetAabb… oder 0
        facadeHeight=Architecture.BedLift(site)+Math.Clamp(crown*.45f,.13f,.82f);  // ↳ Setzt facadeHeight auf Architecture.BedLift(site)+Math.Clamp…
    }  // ↳ Ende von UpdateBedFocus

    // Search from the street side. Check three sight lines against actual neighbouring
    // meshes once per click, not continuously while the user is orbiting.
    internal void FrameSite(Site b){  // ↳ Definiert die Aktion FrameSite
        bool square=b.Kind=="market",inn=b.Kind=="inn";  // ↳ Legt square, inn vom Typ bool an
        float turn=-Mathf.DegToRad(b.Degrees);  // ↳ Initialisiert turn mit -Mathf.DegToRad(b.Degrees)
        float best=float.PositiveInfinity;  // ↳ Initialisiert best mit float.PositiveInfinity
        float length=square?24:inn?16:13.6f;  // ↳ Initialisiert length mit je nach square entweder 24 oder inn?16:13.6f
        Focus(Locate(b)+new Vector3(0,0,square?1.64f:.33f).Rotated(Vector3.Up,turn),length);  // ↳ Ruft Focus auf
        facadeHeight=square?1.72f:inn?3.43f:b.Kind is "wood" or "apple"?3.27f:2.16f;  // ↳ Setzt facadeHeight auf je nach square entweder 1.72f oder inn?3.43f:b.Kind…
        var aim=OnGround(Target)+Vector3.Up*facadeHeight;  // ↳ Initialisiert aim mit OnGround(Target)+Vector3.Up*facadeHeight
        var blockers=new List<Aabb>();  // ↳ Initialisiert blockers mit ein neues Objekt vom Typ List<Aabb>
        foreach(var (id,entry) in view){  // ↳ Setzt FrameSite fort
            if(id==b.Id)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls id==b.Id
            void Register(MeshInstance3D shape,Transform3D transform){  // ↳ Definiert die lokale Funktion Register
                var bounds=transform*shape.GetAabb();  // ↳ Initialisiert bounds mit transform*shape.GetAabb()
                if(bounds.Size.Y>=1.1f)blockers.Add(bounds.Grow(.18f));  // ↳ Ergänzt bounds.Grow(.18f) in blockers, falls bounds.Size.Y>=1.1f
            }  // ↳ Ende von Register
            if(entry.model is MeshInstance3D mesh)Register(mesh,mesh.Transform);  // ↳ Ruft Register auf, falls entry.model is MeshInstance3D mesh
            else foreach(var child in entry.model.GetChildren()){  // ↳ Führt den Alternativzweig aus
                if(child is MeshInstance3D part)Register(part,entry.model.Transform*part.Transform);  // ↳ Ruft Register auf, falls child is MeshInstance3D part
            }  // ↳ Ende von Schleife über entry.model.GetChildren()
        }  // ↳ Ende von FrameSite
        foreach(float side in new[]{.38f,-.38f,.04f,.715f,-.715f,1.04f,-1.04f})  // ↳ Verarbeitet jedes side aus new[]{.38f,-.38f,.04f,.715f,-.715f,1.04f…
            foreach(float extra in new[]{0,.185f,.39f}){  // ↳ Verarbeitet jedes extra aus new[]{0,.185f,.39f}
                float pitch=(square?.58f:.312f)+extra;  // ↳ Initialisiert pitch mit (square?.58f:.312f)+extra
                float yaw=turn+side;  // ↳ Initialisiert yaw mit turn+side
                var position=aim+new Vector3(0,MathF.Sin(pitch),MathF.Cos(pitch)).Rotated(Vector3.Up,yaw)*length;  // ↳ Initialisiert position mit aim+new Vector3(0,MathF.Sin(pitch),MathF…
                float penalty=extra*7+Math.Abs(Math.Abs(side)-.38f);  // ↳ Initialisiert penalty mit extra*7+Math.Abs(Math.Abs(side)-.38f)
                if(penalty>=best)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls penalty>=best
                foreach(var bounds in blockers){  // ↳ Verarbeitet jedes bounds aus blockers
                    for(int i=-1;i<=1;i++){  // ↳ Wiederholt den Schritt, solange i<=1
                        var end=aim+new Vector3(i*2,0,0).Rotated(Vector3.Up,turn);  // ↳ Initialisiert end mit aim+new Vector3(i*2,0,0).Rotated(Vector3…
                        if(bounds.IntersectsSegment(position,end))penalty+=i==0?10:4;  // ↳ Ergänzt penalty um i==0?10:4, falls bounds.IntersectsSegment(position,end)
                    }  // ↳ Ende von Zählschleife
                    if(penalty>=best)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls penalty>=best
                }  // ↳ Ende von Schleife über blockers
                if(penalty>=best)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls penalty>=best
                best=penalty;Yaw=yaw;Pitch=pitch;  // ↳ Setzt best auf penalty
            }  // ↳ Ende von Schleife über new[]{0,.185f,.39f}
    }  // ↳ Ende von FrameSite

    public void Move(Vector2 axis,float dt)  // ↳ Definiert die Aktion Move
    {  // ↳ Beginn von Move
        if(Ego){EgoWalk(axis,dt);return;}  // ↳ In der Ego-Ansicht gehen die Tasten mit der Hofperson statt mit der Kamera.
        if(axis.LengthSquared()<.0001f||dt<=0)return;  // ↳ Beendet den Aufruf, falls axis.LengthSquared()<.0001f||dt<=0
        Follow=flight=false;facadeHeight=0;closeBed=0;  // ↳ Setzt Follow auf flight=false
        var step=axis.Rotated(-angle)*(dt*radius*.71f);  // ↳ Initialisiert step mit axis.Rotated(-angle)*(dt*radius*.71f)
        Target+=new Vector3(step.X,0,step.Y);  // ↳ Ergänzt Target um new Vector3(step.X,0,step.Y)
    }  // ↳ Ende von Move

    public void Pan(Vector2 last,Vector2 current)  // ↳ Definiert die Aktion Pan
    {  // ↳ Beginn von Pan
        var pixels=last-current;  // ↳ Initialisiert pixels mit last-current
        if(pixels.LengthSquared()<.0001f)return;  // ↳ Beendet den Aufruf, falls pixels.LengthSquared()<.0001f
        if(PanRefused(pixels.Length()))return;  // ↳ Verschieben gibt es nur in der Hofansicht. In der Ego-Ansicht nennt ein echter Zug einmal je Besuch den Weg dorthin (BP-100.03).
        Follow=flight=false;facadeHeight=0;closeBed=0;  // ↳ Setzt Follow auf flight=false
        // Project both samples through the same actual camera, not its eventual pose.
        // Bound very long ground rays at grazing angles, and allow drags on the sky.
        if(Ground(last) is {} a&&Ground(current) is {} b){  // ↳ Führt den Zweig aus, wenn Ground(last) is {} a&&Ground(current) is…
            float limit=radius*pixels.Length()*3/Eye.GetViewport().GetVisibleRect().Size.Y;  // ↳ Initialisiert limit mit radius*pixels.Length()*3/Eye.GetViewport()…
            Target+=(a-b).LimitLength(limit);  // ↳ Ergänzt Target um (a-b).LimitLength(limit)
        }else Move(pixels,1/760f);  // ↳ Ende von Bedingung Ground(last) is {} a&&Ground…
    }  // ↳ Ende von Pan

    public void Zoom(Vector2 cursor,float factor)  // ↳ Definiert die Aktion Zoom
    {  // ↳ Beginn von Zoom
        if(ZoomRefused())return;  // ↳ Die Ego-Ansicht bleibt auf Augenhöhe, Zoom gilt nur in der Hofansicht. Beim ersten Versuch nennt sie den Weg dorthin (BP-100.03).
        if(!float.IsFinite(factor)||factor<=0)return;  // ↳ Beendet den Aufruf, falls !float.IsFinite(factor)||factor<=0
        if(closeBed==0)facadeHeight=0;  // ↳ Setzt facadeHeight auf 0, falls closeBed==0
        float next=Math.Clamp(Distance*factor,NearOrbit,FarOrbit);  // ↳ Initialisiert next mit den begrenzten Wert aus (Distance*factor,NearOrbit,FarOrbit)
        flight=false;  // ↳ Setzt flight auf false
        // A wheel burst changes the requested distance several times before a frame.
        // Compute each increment against the *rendered* orbit. Using Distance as divisor
        // here instead makes the anchor creep away from the mouse on every notch.
        if(!Follow&&Ground(cursor) is {} point&&Math.Abs(point.X)<66&&Math.Abs(point.Z)<66)  // ↳ Ergänzt Target um (point-Look)*((Distance-next…, falls !Follow&&Ground(cursor) is {}…
            Target+=(point-Look)*((Distance-next)/Math.Max(radius,NearOrbit));  // ↳ Ergänzt Target um (point-Look)*((Distance-next…
        Distance=next;  // ↳ Setzt Distance auf next
        if(next>8){closeBed=0;facadeHeight=0;}  // ↳ Führt den Zweig aus, wenn next>8
    }  // ↳ Ende von Zoom

    // Exact critically damped step. Translation and radius share a time constant so
    // both track the ground anchor even while accelerating and braking.
    void Ease(float dt,bool instant)  // ↳ Definiert die Aktion Ease
    {  // ↳ Beginn von Ease
        if(instant){  // ↳ Führt den Zweig aus, wenn instant
            Look=Target;radius=Distance;angle=Yaw;elevation=Pitch;  // ↳ Setzt Look auf Target
            focusVelocity=Vector3.Zero;zoomVelocity=0;flight=false;  // ↳ Setzt focusVelocity auf Vector3.Zero
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung instant
        if(Follow||Look.DistanceSquaredTo(Target)<.0004f&&Math.Abs(radius-Distance)<.02f)flight=false;  // ↳ Setzt flight auf false, falls Follow||Look.DistanceSquaredTo(Target)<…
        float rate=flight?11f:Follow?22f:19f;  // ↳ Initialisiert rate mit je nach flight entweder 11f oder Follow?22f:19f
        if(RapidEase)dt*=2.6f;  // ↳ Multipliziert dt mit 2.6f, falls RapidEase
        float decay=MathF.Exp(-rate*dt);  // ↳ Initialisiert decay mit MathF.Exp(-rate*dt)
        var offset=Look-Target;  // ↳ Initialisiert offset mit Look-Target
        var shift=(focusVelocity+rate*offset)*dt;  // ↳ Initialisiert shift mit (focusVelocity+rate*offset)*dt
        Look=Target+(offset+shift)*decay;  // ↳ Setzt Look auf Target+(offset+shift)*decay
        focusVelocity=(focusVelocity-rate*shift)*decay;  // ↳ Setzt focusVelocity auf (focusVelocity-rate*shift)*decay
        float gap=radius-Distance,step=(zoomVelocity+rate*gap)*dt;  // ↳ Legt gap, step vom Typ float an
        radius=Math.Clamp(Distance+(gap+step)*decay,NearOrbit,FarOrbit);  // ↳ Setzt radius auf den begrenzten Wert aus (Distance+(gap+step)*decay,NearOrbit…
        zoomVelocity=(zoomVelocity-rate*step)*decay;  // ↳ Setzt zoomVelocity auf (zoomVelocity-rate*step)*decay
        float weight=1-MathF.Exp(-(flight?7f:15f)*dt);  // ↳ Initialisiert weight mit 1-MathF.Exp(-(flight?7f:15f)*dt)
        angle=Mathf.LerpAngle(angle,Yaw,weight);  // ↳ Setzt angle auf Mathf.LerpAngle(angle,Yaw,weight)
        elevation=Mathf.Lerp(elevation,Pitch,weight);  // ↳ Setzt elevation auf Mathf.Lerp(elevation,Pitch,weight)
    }  // ↳ Ende von Ease

    public void Camera(Valley v,float dt,bool instant=false)  // ↳ Definiert die Aktion Camera
    {  // ↳ Beginn von Camera
        if(Ego){EgoCamera(v,dt,instant);return;}  // ↳ Die Ego-Ansicht setzt das Auge selbst in den Kopf der Hofperson.
        if(tracked==1&&!v.HelperPresent)Follow=false;  // ↳ Setzt Follow auf false, falls tracked==1&&!v.HelperPresent
        // An employee leaves the farm at the end of the shift. The camera then stays where it is.
        float storeyLift=0;  // ↳ Höhe der gefolgten Figur über dem Gelände, oben im Eigenheim ein Geschoss (BP-021.31).
        if(tracked is int actor){  // ↳ Führt den Zweig aus, wenn tracked is int actor
            if(Someone(v,actor) is {} followed){Target=Person.Drawn(v,followed);storeyLift=Target.Y;}  // ↳ Ziel an der gezeichneten Figur samt ihrer Höhe im Haus.
            else Follow=false;  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Bedingung tracked is int actor
        int turn=v.Hall.Turn,limit=v.Hall.LimitZ+v.Hall.Shift,end=54+v.Hall.Shift;  // ↳ Legt turn, limit vom Typ int an
        Target.X=Math.Clamp(Target.X,turn switch{2=>-73,3=>limit,1=>-end,_=>-35},turn switch{0=>73,1=>-limit,3=>end,_=>35});  // ↳ Hallenlänge und neue Wohnstraßen mit dem Weltstart drehen.
        Target.Z=Math.Clamp(Target.Z,turn switch{3=>-73,0=>limit,2=>-end,_=>-35},turn switch{1=>73,2=>-limit,0=>end,_=>35});Target.Y=Rise(Target.X,Target.Z)+storeyLift;  // ↳ Auch die äußersten Wohnplätze bleiben mit der Kamera erreichbar, oben im Haus blickt sie auf das Geschoss.
        Pitch=Math.Clamp(Pitch,.19f,1.53f);Distance=Math.Clamp(Distance,NearOrbit,FarOrbit);  // ↳ Setzt Pitch auf den begrenzten Wert aus (Pitch,.19f,1.53f)
        Ease(dt,instant);  // ↳ Ruft Ease auf
        float height=facadeHeight;  // ↳ Initialisiert height mit facadeHeight
        if(Follow){  // ↳ Führt den Zweig aus, wenn Follow
            float aimHeight=tracked is int id&&Someone(v,id) is {} who&&FigureOf(v,who) is {} figure?figure.HeadHeight:1.55f;  // ↳ Initialisiert aimHeight mit je nach tracked is int… entweder figure.HeadHeight oder 1.55f
            height=Mathf.Lerp(aimHeight,.855f,Mathf.SmoothStep(1.15f,3.54f,radius));  // ↳ Setzt height auf Mathf.Lerp(aimHeight,.855f,Mathf…
        }  // ↳ Ende von Bedingung Follow
        followHeight=Mathf.Lerp(followHeight,height,instant?1:1-MathF.Exp(-12*dt));  // ↳ Setzt followHeight auf Mathf.Lerp(followHeight,height…
        var aim=Look+Vector3.Up*followHeight;  // ↳ Initialisiert aim mit Look+Vector3.Up*followHeight
        float reach=radius*MathF.Cos(elevation);  // ↳ Initialisiert reach mit radius*MathF.Cos(elevation)
        var eye=aim+new Vector3(MathF.Sin(angle)*reach,MathF.Sin(elevation)*radius,MathF.Cos(angle)*reach);  // ↳ Initialisiert eye mit aim+new Vector3(MathF.Sin(angle)*reach…
        float minimum=Follow?1.5f:Mathf.Lerp(.29f,1.5f,Mathf.SmoothStep(1.35f,4f,radius));  // ↳ Initialisiert minimum mit je nach Follow entweder 1.5f oder Mathf.Lerp(.29f,1…
        float floor=Math.Max(0,Landscape.Height(eye.X,eye.Z,v.S.Seed))+Rise(eye.X,eye.Z)+minimum;  // ↳ Initialisiert floor mit Math.Max(0,Landscape.Height(eye.X,eye.Z,v…
        // Roof clearance is a constraint on the eye only. It never writes back into
        // the desired orbit or pans the farm sideways when passing a chimney.
        if(!UnderParasol(eye))foreach(var site in v.S.Sites){  // ↳ Beim Gestalten unter dem Schirm würde die Dachhöhe den Stuhl vollständig verdecken.
            if(site.Kind=="parasol"&&chairPreview!=null&&!Follow&&radius<=1.8f&&  // ↳ Die Nahansicht von Mast und Stuhl darf unter einen freien Schirm blicken.
               Math.Max(aim.Y,eye.Y)<Rise((float)site.X,(float)site.Z)+Site.CanopyHem(.5f)-.06f)continue;  // ↳ Nur eine vollständig unter dem niedrigsten Saum verlaufende Sichtlinie bleibt unten.
            if(!site.Solid||site.Kind is "wood" or "apple")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !site.Solid||site.Kind is "wood" or…
            // A greenhouse faded for inspection no longer forces the camera
            // above its ridge. The other roofs still constrain the orbit.
            if(site.Id==closeBed&&site.Kind=="glass"&&radius<8.5f&&  // ↳ Wechselt zum nächsten Durchlauf, falls site.Id==closeBed&&site.Kind=…
                Look.DistanceSquaredTo(Locate(site) with {Y=Look.Y})<=3.61f)continue;  // ↳ Verknüpft die Teilausdrücke mit <=
            float x=Math.Max(0,Math.Abs(eye.X-(float)site.X)-site.W*.5f-.55f);  // ↳ Initialisiert x mit den größeren Wert aus (0,Math.Abs(eye.X-(float)site.X)-site.W*…
            float z=Math.Max(0,Math.Abs(eye.Z-(float)site.Z)-site.D*.5f-.55f);  // ↳ Initialisiert z mit den größeren Wert aus (0,Math.Abs(eye.Z-(float)site.Z)-site.D*…
            if(site.Angled){  // ↳ Führt den Zweig aus, wenn site.Angled
                var q=site.Shape.Local(eye.X,eye.Z);  // ↳ Initialisiert q mit site.Shape.Local(eye.X,eye.Z)
                x=Math.Max(0,Math.Abs((float)q.Across)-site.Width*.5f-.55f);  // ↳ Setzt x auf den größeren Wert aus (0,Math.Abs((float)q.Across)-site.Width*…
                z=Math.Max(0,Math.Abs((float)q.Forward)-site.Depth*.5f-.55f);  // ↳ Setzt z auf den größeren Wert aus (0,Math.Abs((float)q.Forward)-site.Depth*…
            }  // ↳ Ende von Bedingung site.Angled
            float d=x*x+z*z;  // ↳ Initialisiert d mit x*x+z*z
            if(d>=36f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls d>=36f
            // Read the finished roof (including chimney) only inside the local
            // approach zone. Freshly placed sites can precede their mesh by one tick.
            float top=site.Kind switch{  // ↳ Initialisiert top mit den passenden Fall für site.Kind
                "pond" or "lake" or "border"=>1.35f,  // ↳ Für "pond" or "lake" or… gilt 1.35f
                "inn"=>9,"house"=>8.5f,"hut"=>6,"lamp"=>4,"shed" or "glass"=>5,  // ↳ Für "inn" gilt 9
                "kitchen"=>5.4f,"coop"=>3.4f,"fence"=>1.5f,"wood"=>5.7f,_=>3.7f};  // ↳ Für "kitchen" gilt 5.4f
            if(view.TryGetValue(site.Id,out var visible)&&visible.model is MeshInstance3D shape)  // ↳ Setzt top auf shape.GetAabb().End.Y+.34f, falls view.TryGetValue(site.Id,out var visible…
                top=shape.GetAabb().End.Y+.34f;  // ↳ Setzt top auf shape.GetAabb().End.Y+.34f
            top+=Rise((float)site.X,(float)site.Z);  // ↳ Ergänzt top um Rise((float)site.X,(float)site…
            if(top<=floor||top<=eye.Y)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls top<=floor||top<=eye.Y
            float buffer=Follow?Mathf.Lerp(.48f,1.8f,Mathf.SmoothStep(1.15f,3.6f,radius)):1.8f;  // ↳ Initialisiert buffer mit je nach Follow entweder Mathf.Lerp(.48f,1… oder 1.8f
            float width=Math.Clamp((top-eye.Y)*.88f,buffer,6f);  // ↳ Initialisiert width mit den begrenzten Wert aus ((top-eye.Y)*.88f,buffer,6f)
            if(d>=width*width)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls d>=width*width
            float t=1-MathF.Sqrt(d)/width;  // ↳ Initialisiert t mit 1-MathF.Sqrt(d)/width
            float baseY=Math.Max(minimum,eye.Y);  // ↳ Initialisiert baseY mit den größeren Wert aus (minimum,eye.Y)
            floor=Math.Max(floor,Mathf.Lerp(baseY,top,t*t*(3-2*t)));  // ↳ Setzt floor auf den größeren Wert aus (floor,Mathf.Lerp(baseY,top,t*t*(3-2*t)))
        }  // ↳ Ende von Schleife über v.S.Sites
        float lift=Math.Max(0,floor-eye.Y);  // ↳ Initialisiert lift mit den größeren Wert aus (0,floor-eye.Y)
        clearance=instant?lift:Math.Max(lift,clearance*MathF.Exp(-8*dt));  // ↳ Setzt clearance auf je nach instant entweder lift oder Math.Max(lift…
        eye.Y+=clearance;  // ↳ Ergänzt eye.Y um clearance
        Eye.Position=eye;  // ↳ Setzt Eye.Position auf eye
        land.CullMeadow(eye);  // ↳ Ruft land.CullMeadow mit eye auf
        Eye.LookAt(aim);  // ↳ Ruft Eye.LookAt mit aim auf
        lensRange=eye.DistanceTo(aim);  // ↳ Erst nach Bodenfreiheit und Dachausweichbewegung messen.
        RenderingServer.GlobalShaderParameterSet("bp_focus",new Vector4(aim.X,aim.Y,aim.Z,lensRange));  // ↳ Ruft RenderingServer.GlobalShaderParameterSet auf
        RevealPlayer(v,eye,dt,instant);  // ↳ Ruft RevealPlayer auf
    }  // ↳ Ende von Camera

    // GeometryInstance3D.Transparency is ignored by GL Compatibility. Fade the
    // foreground building's private surface overrides, never the shared meshes.
    sealed class Cover  // ↳ Definiert die Klasse Cover
    {  // ↳ Beginn von Cover
        public readonly MeshInstance3D Model;  // ↳ Legt Model vom Typ MeshInstance3D an
        readonly Mesh? shape;  // ↳ Netz beim Ausblenden. Das Eigenheim tauscht es beim Betreten gegen die Hülle ohne Dach (HomeCutaway).
        public bool Current=>IsInstanceValid(Model)&&Model.Mesh==shape;  // ↳ Ob die Kopien noch zu den Flächen des gezeigten Netzes gehören.
        public float Opacity=1;  // ↳ Initialisiert Opacity mit 1
        public bool Blocking;  // ↳ Legt Blocking vom Typ bool an
        readonly List<Label3D> signs=[];  // ↳ Initialisiert signs mit []
        readonly List<(MeshInstance3D Part,int Index,Material? Previous,StandardMaterial3D? Source,StandardMaterial3D Copy,Color Tint)> surfaces=[];  // ↳ Initialisiert surfaces mit []
        public Cover(MeshInstance3D model)  // ↳ Initialisiert eine Instanz von Cover
        {  // ↳ Beginn von Cover
            Model=model;shape=model.Mesh;  // ↳ Modell und sein Netz zu Beginn des Ausblendens.
            Register(model);  // ↳ Ruft Register mit model auf
            foreach(var child in model.GetChildren()){  // ↳ Verarbeitet jedes child aus model.GetChildren()
                if(child is Label3D sign)signs.Add(sign);  // ↳ Ergänzt sign in signs, falls child is Label3D sign
                // Only structural parts. Plants and their soil keep their own shaders.
                if(child is MeshInstance3D part&&part.Name.ToString() is "Schiebetür" or "Dachflügel" or "Unterarm" or "Oberarm" or "Schattiergewebe" or "Gewebekassette" or "Einrichtung")  // ↳ Auch Gewebe und Kassette weichen aus der Blicklinie, im Eigenheim die Möbel mit ihrem Boden.
                    Register(part);  // ↳ Ruft Register mit part auf
            }  // ↳ Ende von Schleife über model.GetChildren()
        }  // ↳ Ende von Cover
        void Register(MeshInstance3D model)  // ↳ Definiert die Aktion Register
        {  // ↳ Beginn von Register
            if(model.Mesh==null)return;  // ↳ Ohne Netz nichts auszublenden, etwa ohne Möbel im gezeigten Geschoss (BP-021.31).
            for(int i=0;i<model.Mesh.GetSurfaceCount();i++){  // ↳ Wiederholt den Schritt, solange i<model.Mesh.GetSurfaceCount()
                var original=model.GetActiveMaterial(i);  // ↳ Initialisiert original mit model.GetActiveMaterial(i)
                var source=original as StandardMaterial3D;  // ↳ Initialisiert source mit original as StandardMaterial3D
                // Use a light transparent proxy during occlusion. Keep opaque
                // shaders out of the alpha pass and retain private lamp state.
                var copy=source!=null?(StandardMaterial3D)source.Duplicate():  // ↳ Initialisiert copy mit je nach source!=null entweder (StandardMaterial… oder new StandardMater…
                    new StandardMaterial3D{VertexColorUseAsAlbedo=true,VertexColorIsSrgb=true};  // ↳ Ergänzt den Wert für copy
                if(original.ResourceName=="Klarglas")copy.AlbedoColor=new(1,1,1,.21f);  // ↳ Setzt copy.AlbedoColor auf eine neue Instanz mit (1,1,1,.21f), falls original.ResourceName=="Klarglas"
                copy.Transparency=BaseMaterial3D.TransparencyEnum.Alpha;  // ↳ Setzt copy.Transparency auf BaseMaterial3D.TransparencyEnum.Alpha
                surfaces.Add((model,i,model.GetSurfaceOverrideMaterial(i),source,copy,copy.AlbedoColor));  // ↳ Ergänzt (model,i,model.GetSurfaceOverrid… in surfaces
                model.SetSurfaceOverrideMaterial(i,copy);  // ↳ Ruft model.SetSurfaceOverrideMaterial auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Register
        public void Update(float dt,bool instant)  // ↳ Definiert die Aktion Update
        {  // ↳ Beginn von Update
            float goal=Blocking?.035f:1;  // ↳ Initialisiert goal mit je nach Blocking entweder .035f oder 1
            Opacity=instant?goal:Mathf.MoveToward(Opacity,goal,(Blocking?10:5)*dt);  // ↳ Setzt Opacity auf je nach instant entweder goal oder Mathf.MoveToward…
            foreach(var sign in signs)if(IsInstanceValid(sign))sign.Visible=Opacity>.75f;  // ↳ Verarbeitet jedes sign aus signs
            foreach(var s in surfaces){  // ↳ Verarbeitet jedes s aus surfaces
                var tint=s.Tint;  // ↳ Initialisiert tint mit s.Tint
                s.Copy.AlbedoColor=new Color(tint,tint.A*Opacity);  // ↳ Setzt s.Copy.AlbedoColor auf ein neues Objekt vom Typ Color
                if(s.Source?.EmissionEnabled==true)s.Copy.EmissionEnergyMultiplier=s.Source.EmissionEnergyMultiplier;  // ↳ Setzt s.Copy.EmissionEnergyMultiplie… auf s.Source.EmissionEnergyMultiplier, falls s.Source?.EmissionEnabled==true
            }  // ↳ Ende von Schleife über surfaces
        }  // ↳ Ende von Update
        public void Restore()  // ↳ Definiert die Aktion Restore
        {  // ↳ Beginn von Restore
            bool live=IsInstanceValid(Model);  // ↳ Initialisiert live mit IsInstanceValid(Model)
            foreach(var s in surfaces){  // ↳ Verarbeitet jedes s aus surfaces
                if(live&&IsInstanceValid(s.Part)&&s.Part.Mesh!=null&&s.Index<s.Part.GetSurfaceOverrideMaterialCount())s.Part.SetSurfaceOverrideMaterial(s.Index,s.Previous);  // ↳ Nach einem Netztausch mit weniger Flächen nur die vorhandenen zurücksetzen, ohne Netz keine.
                s.Copy.Dispose();  // ↳ Gibt s.Copy frei
            }  // ↳ Ende von Schleife über surfaces
        }  // ↳ Ende von Restore
    }  // ↳ Ende von Cover

    readonly Dictionary<int,Cover> covers=[];  // ↳ Initialisiert covers mit []
    // Vor einem Netztausch am Eigenheim die Kopien noch auf den alten Flächen zurücksetzen. Ein leeres Möbelnetz im
    // gezeigten Geschoss behielte sonst die Kopien und gäbe sie an die nächsten Möbel weiter (BP-021.31).
    void Uncover(int site){if(covers.Remove(site,out var cover))cover.Restore();}  // ↳ Die nächste Sichtprüfung blendet das neue Netz bei Bedarf wieder aus.
    internal bool HomeFaded(Valley v)=>v.OwnHouse is {} home&&covers.ContainsKey(home.Id);  // ↳ Für Proben: Das Eigenheim ist gerade ganz oder teilweise ausgeblendet.
    readonly List<int> restored=[];  // ↳ Initialisiert restored mit []
    public override void _ExitTree()  // ↳ Definiert die Aktion _ExitTree
    {  // ↳ Beginn von _ExitTree
        foldedPick?.Dispose();foldedPick=null;  // ↳ Entfernt bei Hofwechsel auch die Trefferform des geschlossenen Schirms.
        canopyPick?.Dispose();canopyPick=null;  // ↳ Gibt den einmal aufgebauten Dreiecksbaum zusammen mit der Hofansicht frei.
        foreach(var cover in covers.Values)cover.Restore();  // ↳ Verarbeitet jedes cover aus covers.Values
        covers.Clear();  // ↳ Leert covers
    }  // ↳ Ende von _ExitTree
    // Punkt der gefolgten Figur für die Sichtlinie: Brusthöhe über ihrem Boden, auf der Treppe und oben im Eigenheim samt Geschoss.
    Vector3 Chest(Valley v,Agent a){var p=Person.Drawn(v,a);return OnGround(p with{Y=0})+Vector3.Up*(p.Y+.55f);}  // ↳ Gezeichneter Ort der Figur, die Höhe über dem Gelände kommt aus Treppe und Geschoss (BP-021.31).
    // Ob die Sichtlinie das offene Eigenheim nach oben verlässt: Sie kreuzt die Oberkante der Hülle innerhalb ihres Grundrisses.
    // Dann steht keine Wand zwischen Figur und Kamera. Sonst blendet das Haus wie jedes Gebäude aus (BP-021.31).
    static bool OpenAbove(MeshInstance3D model,Vector3 from,Vector3 to){  // ↳ Prüft die Sichtlinie im Modell.
        var box=model.GetAabb();var a=model.ToLocal(from);var b=model.ToLocal(to);float top=box.End.Y;  // ↳ Hülle und Sichtlinie im Modell.
        if(b.Y<=top)return false;  // ↳ Das Auge liegt nicht über der Hülle.
        if(a.Y>=top)return true;  // ↳ Die Figur ist schon über der Hülle.
        var p=a.Lerp(b,(top-a.Y)/(b.Y-a.Y));  // ↳ Durchstoßpunkt in Höhe der Oberkante.
        return p.X>=box.Position.X&&p.X<=box.End.X&&p.Z>=box.Position.Z&&p.Z<=box.End.Z;  // ↳ Innerhalb des Grundrisses verlässt die Linie das Haus nach oben.
    }  // ↳ Ende von OpenAbove
    void RevealPlayer(Valley v,Vector3 eye,float dt,bool instant)  // ↳ Definiert die Aktion RevealPlayer
    {  // ↳ Beginn von RevealPlayer
        Site? bed=null;  // ↳ Initialisiert bed mit null
        if(!Follow&&closeBed!=0){  // ↳ Führt den Zweig aus, wenn !Follow&&closeBed!=0
            bed=v.By(closeBed);  // ↳ Setzt bed auf v.By(closeBed)
            if(bed==null||Target.DistanceSquaredTo(Locate(bed) with {Y=Target.Y})>3.61f){  // ↳ Führt den Zweig aus, wenn bed==null||Target.DistanceSquaredTo…
                closeBed=0;bed=null;facadeHeight=0;  // ↳ Setzt closeBed auf 0
            }else if(radius>8.5f||Look.DistanceSquaredTo(Target)>3.61f)bed=null;  // ↳ Ende von Bedingung bed==null||Target…
        }  // ↳ Ende von Bedingung !Follow&&closeBed!=0
        if(!Follow&&bed==null&&covers.Count==0)return;  // ↳ Beendet den Aufruf, falls !Follow&&bed==null&&covers.Count==0
        foreach(var cover in covers.Values)cover.Blocking=false;  // ↳ Verarbeitet jedes cover aus covers.Values
        if(Follow||bed!=null){  // ↳ Führt den Zweig aus, wenn Follow||bed!=null
            var player=bed==null?Chest(v,Someone(v,tracked??0)??v.Player):  // ↳ Brusthöhe der gefolgten Figur, auf der Treppe und oben im Eigenheim samt Geschoss (BP-021.31).
                OnGround(Locate(bed))+Vector3.Up*facadeHeight;  // ↳ Verknüpft die Teilausdrücke mit +
            foreach(var site in v.S.Sites){  // ↳ Verarbeitet jedes site aus v.S.Sites
                if(site.Id==bed?.Id&&site.Kind!="glass")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls site.Id==bed?.Id&&site.Kind!="glass"
                if(!site.Solid||!view.TryGetValue(site.Id,out var entry)||entry.model is not MeshInstance3D model)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !site.Solid||!view.TryGetValue(site.Id…
                var box=new Aabb(new(site.At.X-.16f,entry.model.Position.Y,site.At.Z-.16f),new(site.W+.32f,9,site.D+.32f));  // ↳ Initialisiert box mit ein neues Objekt vom Typ Aabb
                if(!site.Angled&&!box.IntersectsSegment(player,eye))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !site.Angled&&!box.IntersectsSegment…
                // The actual rotated visible mesh can be shorter than its planning volume.
                if(!model.GetAabb().Grow(.13f).IntersectsSegment(model.ToLocal(player),model.ToLocal(eye)))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !model.GetAabb().Grow(.13f)…
                if(site.Id==v.OwnHouse?.Id&&HomeRoofLifted&&OpenAbove(model,player,eye))continue;  // ↳ Ohne Decke und Dach sieht die Kamera von oben in das Geschoss der Figur, das Haus bleibt sichtbar (BP-021.31).
                if(!covers.TryGetValue(site.Id,out var cover)||cover.Model!=model||!cover.Current){  // ↳ Neues Modell oder getauschtes Netz: neu ausblenden.
                    cover?.Restore();  // ↳ Setzt RevealPlayer fort
                    covers[site.Id]=cover=new Cover(model);  // ↳ Setzt covers[site.Id] auf cover=new Cover(model)
                }  // ↳ Ende von Bedingung !covers.TryGetValue(site.Id,out…
                cover.Blocking=true;  // ↳ Setzt cover.Blocking auf true
            }  // ↳ Ende von Schleife über v.S.Sites
        }  // ↳ Ende von Bedingung Follow||bed!=null
        restored.Clear();  // ↳ Leert restored
        foreach(var (id,cover) in covers){  // ↳ Setzt RevealPlayer fort
            if(cover.Current){  // ↳ Nur solange die Kopien zum gezeigten Netz gehören, sonst sofort zurücksetzen.
                cover.Update(dt,instant);  // ↳ Ruft cover.Update auf
                if(cover.Opacity<1)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls cover.Opacity<1
            }  // ↳ Ende von Bedingung IsInstanceValid(cover.Model)
            cover.Restore();  // ↳ Ruft cover.Restore auf
            restored.Add(id);  // ↳ Ergänzt id in restored
        }  // ↳ Ende von RevealPlayer
        foreach(int id in restored)covers.Remove(id);  // ↳ Verarbeitet jedes id aus restored
    }  // ↳ Ende von RevealPlayer
}  // ↳ Ende von WorldView

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    // Heading points along the view direction. North is -Z in the minimap.
    public static int Bearing(float yaw)=>Mathf.PosMod(Mathf.RoundToInt(-Mathf.RadToDeg(yaw)),360);  // ↳ Bearing liefert Mathf.PosMod(Mathf.RoundToInt(-Mathf…
    public int Heading=>Bearing(angle);  // ↳ Heading liefert Bearing(angle)
    public int Tilt=>Ego?Mathf.RoundToInt(-Mathf.RadToDeg(EgoPitch)):Mathf.RoundToInt(Mathf.RadToDeg(Mathf.Atan2(Eye.Position.Y-Look.Y-followHeight,  // ↳ In der Ego-Ansicht die eigene Blickneigung nach unten (BP-100.04), sonst der Winkel der Kamera über dem Ziel.
        new Vector2(Eye.Position.X-Look.X,Eye.Position.Z-Look.Z).Length())));  // ↳ Übergibt new Vector2(Eye.Position.X-Look.X,Eye…
    public void Turn(float heading,float tilt){  // ↳ Definiert die Aktion Turn
        if(!float.IsFinite(heading)||!float.IsFinite(tilt))return;  // ↳ Beendet den Aufruf, falls !float.IsFinite(heading)||!float…
        if(Ego){EgoTurn(heading,tilt);return;}  // ↳ Drehen und Neigen lenken in der Ego-Ansicht den eigenen Blick.
        Yaw=Mathf.Wrap(Yaw-Mathf.DegToRad(heading),-Mathf.Pi,Mathf.Pi);  // ↳ Setzt Yaw auf Mathf.Wrap(Yaw-Mathf.DegToRad(heading)…
        Pitch=Math.Clamp(Pitch+Mathf.DegToRad(tilt),.19f,1.53f);  // ↳ Setzt Pitch auf den begrenzten Wert aus (Pitch+Mathf.DegToRad(tilt),.19f,1.53f)
    }  // ↳ Ende von Turn
    public void Viewpoint(int degrees,float range){  // ↳ Definiert die Aktion Viewpoint
        if(Ego)LeaveEgo();  // ↳ Eine feste Hofansicht beendet die Ego-Ansicht.
        Pitch=Mathf.DegToRad(degrees);  // ↳ Setzt Pitch auf Mathf.DegToRad(degrees)
        Distance=Math.Clamp(range,NearOrbit,FarOrbit);  // ↳ Setzt Distance auf den begrenzten Wert aus (range,NearOrbit,FarOrbit)
        flight=true;  // ↳ Setzt flight auf true
    }  // ↳ Ende von Viewpoint
}  // ↳ Ende von WorldView

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal int CameraSpeed=100;  // ↳ Initialisiert CameraSpeed mit 100
    bool padDrag;  // ↳ Legt padDrag vom Typ bool an
    float InputScale=>CameraSpeed*.01f;  // ↳ InputScale liefert CameraSpeed*.01f
    float ZoomScale=>Desk.ZoomRate*.01f*(Desk.FlipZoom?-1:1);  // ↳ ZoomScale liefert Desk.ZoomRate*.01f*(Desk.FlipZoom?-1:1)
    void RotateInput(float x,float y)=>World.Turn(x*InputScale*(Desk.FlipX?-1:1),y*InputScale*(Desk.FlipY?-1:1));  // ↳ RotateInput liefert World.Turn(x*InputScale*(Desk.FlipX?-1:1)…
    bool BlockView(Vector2 at)=>!Photo&&(pressWorld||Ui.WindowDragging||Ui.Covered(at)||Ui.Editing||Field.Visible||MustChoose||  // ↳ BlockView liefert !Photo&&(pressWorld||Ui.WindowDragging||Ui…
        Panel is "day" or "profiles" or "options" or "help" or "village" or "ledger" or "shop" or "flock" or "fishery" or "preserves" or "flora" or "seedbank" or "catalog" or "freight" or "farm" or "staff" or "desk");  // ↳ Ergänzt die Deklaration von BlockView

    // Precision touchpads may send gestures, fractional wheels or both axes as wheel buttons.
    void ScrollView(Vector2 cursor,Vector2 steps,bool tilt,bool swivel){  // ↳ Definiert die Aktion ScrollView
        if(!steps.IsFinite())return;  // ↳ Beendet den Aufruf, falls !steps.IsFinite()
        var s=steps.Clamp(new Vector2(-5,-5),new Vector2(5,5));  // ↳ Initialisiert s mit den begrenzten Wert aus (new Vector2(-5,-5),new Vector2(5,5))
        if(tilt)RotateInput(s.X*8,s.Y*5);  // ↳ Ruft RotateInput auf, falls tilt
        else if(swivel)RotateInput((s.X+s.Y)*9,0);  // ↳ Sonst gilt die Bedingung swivel
        else {  // ↳ Führt den Alternativzweig aus
            if(s.X!=0)RotateInput(s.X*8,0);  // ↳ Ruft RotateInput auf, falls s.X!=0
            if(s.Y!=0)World.Zoom(cursor,MathF.Pow(.84f,s.Y*ZoomScale));  // ↳ Ruft World.Zoom auf, falls s.Y!=0
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von ScrollView
    bool CameraInput(InputEvent e){  // ↳ Definiert CameraInput mit Rückgabetyp bool
        if(e is InputEventMagnifyGesture pinch){  // ↳ Führt den Zweig aus, wenn e is InputEventMagnifyGesture pinch
            if(!BlockView(pinch.Position)&&pinch.Factor>0&&float.IsFinite(pinch.Factor))  // ↳ Ruft World.Zoom auf, falls !BlockView(pinch.Position)&&pinch…
                World.Zoom(pinch.Position,MathF.Pow(Math.Clamp(pinch.Factor,.4f,2.5f),-ZoomScale));  // ↳ Ruft World.Zoom auf
            return true;  // ↳ Liefert true
        }  // ↳ Ende von Bedingung e is InputEventMagnifyGesture…
        if(e is InputEventPanGesture two){  // ↳ Führt den Zweig aus, wenn e is InputEventPanGesture two
            if(!BlockView(two.Position))  // ↳ Ruft ScrollView auf, falls !BlockView(two.Position)
                ScrollView(two.Position,new Vector2(two.Delta.X,-two.Delta.Y),two.AltPressed,two.ShiftPressed);  // ↳ Ruft ScrollView auf
            return true;  // ↳ Liefert true
        }  // ↳ Ende von Bedingung e is InputEventPanGesture two
        if(e is InputEventMouseMotion move){  // ↳ Führt den Zweig aus, wenn e is InputEventMouseMotion move
            if(orbit||padDrag){  // ↳ Führt den Zweig aus, wenn orbit||padDrag
                RotateInput(move.Relative.X*.34f,move.Relative.Y*.285f);  // ↳ Ruft RotateInput auf
                return true;  // ↳ Liefert true
            }  // ↳ Ende von Bedingung orbit||padDrag
            if(pan){World.Pan(last,move.Position);last=move.Position;return true;}  // ↳ Führt den Zweig aus, wenn pan
        }  // ↳ Ende von Bedingung e is InputEventMouseMotion move
        if(e is not InputEventMouseButton m)return false;  // ↳ Liefert false, falls e is not InputEventMouseButton m
        if(m.ButtonIndex==MouseButton.Left&&!m.Pressed&&padDrag){padDrag=false;return true;}  // ↳ Führt den Zweig aus, wenn m.ButtonIndex==MouseButton.Left&&!m…
        if(m.ButtonIndex==MouseButton.Middle){  // ↳ Führt den Zweig aus, wenn m.ButtonIndex==MouseButton.Middle
            orbit=m.Pressed&&!pressWorld&&!BlockView(m.Position);  // ↳ Setzt orbit auf m.Pressed&&!pressWorld&&!BlockView(m…
            return true;  // ↳ Liefert true
        }  // ↳ Ende von Bedingung m.ButtonIndex==MouseButton…
        if(m.ButtonIndex==MouseButton.Left&&m.Pressed&&m.AltPressed&&!BlockView(m.Position)){  // ↳ Führt den Zweig aus, wenn m.ButtonIndex==MouseButton.Left&&m…
            padDrag=true;pressWorld=false;Drag=null;return true;  // ↳ Setzt padDrag auf true
        }  // ↳ Ende von Bedingung m.ButtonIndex==MouseButton…
        if(m.ButtonIndex is not (MouseButton.WheelUp or MouseButton.WheelDown or MouseButton.WheelLeft or MouseButton.WheelRight))return false;  // ↳ Liefert false, falls m.ButtonIndex is not (MouseButton…
        if(m.Pressed&&!BlockView(m.Position)){  // ↳ Führt den Zweig aus, wenn m.Pressed&&!BlockView(m.Position)
            float amount=m.Factor==0?1:MathF.Abs(m.Factor);  // ↳ Initialisiert amount mit je nach m.Factor==0 entweder 1 oder MathF.Abs(m…
            var steps=m.ButtonIndex switch{  // ↳ Initialisiert steps mit den passenden Fall für m.ButtonIndex
                MouseButton.WheelUp=>new Vector2(0,amount),MouseButton.WheelDown=>new Vector2(0,-amount),  // ↳ Für MouseButton.WheelUp gilt ein neues Objekt vom Typ Vector2
                MouseButton.WheelLeft=>new Vector2(-amount,0),_=>new Vector2(amount,0)};  // ↳ Für MouseButton.WheelLeft gilt ein neues Objekt vom Typ Vector2
            ScrollView(m.Position,steps,m.AltPressed,m.ShiftPressed);  // ↳ Ruft ScrollView auf
        }  // ↳ Ende von Bedingung m.Pressed&&!BlockView(m.Position…
        return true;  // ↳ Liefert true
    }  // ↳ Ende von CameraInput
}  // ↳ Ende von Main

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    internal bool WindowDragging=>grab||resize;  // ↳ WindowDragging liefert grab||resize
    bool settingsCamera;  // ↳ Legt settingsCamera vom Typ bool an
    void CameraPanel(){  // ↳ Definiert die Aktion CameraPanel
        Side("Ansicht    /    "+Bound("camera"),"Kamera",570);  // ↳ Fensterkopf mit der belegten Taste der Kamera (BP-105.07).
        if(settingsCamera){  // ↳ Führt den Zweig aus, wenn settingsCamera
            var p=StylePrefs;  // ↳ Initialisiert p mit StylePrefs
            RangeField("view-travel","Bewegen",Left,225,Span,p.Travel,30,180,n=>p.Travel=n,"%",5);  // ↳ Ruft RangeField auf
            RangeField("view-zoom","Zoomtempo",Left,270,Span,p.ZoomRate,25,200,n=>p.ZoomRate=n,"%",5);  // ↳ Ruft RangeField auf
            Toggle("flip-x",Left,320,Span,"Drehen umkehren",p.FlipX,x=>p.FlipX=x,"Gilt für Tasten, Rad, Touchpad und Mausblick.");  // ↳ Ruft Toggle auf
            Toggle("flip-y",Left,361,Span,"Neigen umkehren",p.FlipY,x=>p.FlipY=x,"Gilt für Tasten, Rad, Touchpad und Mausblick.");  // ↳ Ruft Toggle auf
            Toggle("flip-zoom",Left,402,Span,"Zoom umkehren",p.FlipZoom,x=>p.FlipZoom=x,"Ändert auch die Richtung der Spreizgeste.");  // ↳ Ruft Toggle auf
            Toggle("quick-ease",Left,443,Span,"Kürzer nachgleiten",p.FastEase,x=>p.FastEase=x,"Für sofortiges Umschalten im Spielmenü Kamera direkt wählen.");  // ↳ Ruft Toggle auf
            // Drei Hinweiszeilen zu 16 Punkten. Zoom und Fokus standen früher in einer Zeile und schrumpften mit Tasten wie Pageup und
            // Pagedown auf 13 Punkte (BP-105.06).
            T($"Zoom   {Bound("in")} / {Bound("out")}",Left,497,Span,16,Ink);  // ↳ Tasten für den Zoom wie in der Tastenübersicht, etwa Bild↑ statt Pageup (BP-105.07).
            T("Fokus per Doppelklick",Left,518,Span,16,Ink);  // ↳ Eigene Zeile für den Fokus der Kamera.
            T("Alt + linke Taste ziehen dreht und neigt.",Left,539,Span,16,Ink);  // ↳ Zeichnet den Text „Alt + linke Taste ziehen dreht und neigt.“
            Button(Left,562,Span,41,"Tastenbelegung öffnen",()=>{settingsCamera=false;App.Mapping=Main.Actions.Length;App.Open("desk");},size:16);  // ↳ Bietet „Tastenbelegung öffnen“ als Aktion an
            Button(Left,621,142,42,"Vorgaben",()=>{p.FlipX=p.FlipY=p.FlipZoom=p.FastEase=false;p.EgoMouse=true;p.Travel=p.ZoomRate=p.PadRate=App.CameraSpeed=100;},size:16);  // ↳ Setzt auch das Stick-Tempo des Gamepads zurück (BP-100.08).
            Button(1363,621,190,42,"Zur Ansicht",()=>settingsCamera=false,true,size:16);return;  // ↳ Bietet „Zur Ansicht“ als Aktion an
        }  // ↳ Ende von Bedingung settingsCamera
        if(View.Ego){EgoCameraPanel();return;}  // ↳ In der Ego-Ansicht gelten Blickneigung und Mausblick statt Abstand (BP-100.04).
        Button(Left,226,104,42,"Bodennah",()=>View.Viewpoint(18,9),size:16);  // ↳ Bietet „Bodennah“ als Aktion an
        Button(1319,226,107,42,"Schräg",()=>View.Viewpoint(40,28),size:16);  // ↳ Bietet „Schräg“ als Aktion an
        Button(1436,226,117,42,"Draufsicht",()=>View.Viewpoint(86,49),size:16);  // ↳ Bietet „Draufsicht“ als Aktion an
        RangeField("view-tilt","Neigung",Left,286,Span,Mathf.RoundToInt(Mathf.RadToDeg(View.Pitch)),11,87,n=>View.Pitch=Mathf.DegToRad(n),"°");  // ↳ Ruft RangeField auf
        RangeField("view-bearing","Richtung",Left,338,Span,WorldView.Bearing(View.Yaw),0,359,n=>View.Yaw=-Mathf.DegToRad(n),"°");  // ↳ Ruft RangeField auf
        RangeField("view-range","Abstand",Left,390,Span,Mathf.RoundToInt(View.Distance),4,110,n=>View.Distance=n,"m");  // ↳ Ruft RangeField auf
        RangeField("view-speed","Drehgefühl",Left,442,Span,App.CameraSpeed,30,180,n=>App.CameraSpeed=n,"%",5);  // ↳ Ruft RangeField auf
        T($"Blick   {View.Heading:000}°    ·    Neigung   {View.Tilt}°",Left,506,Span,17,Green);  // ↳ Ruft T auf
        T("Scrollen oder Finger spreizen zum Zoomen.",Left,533,Span,16,Ink);  // ↳ Zeichnet den Text „Scrollen oder Finger spreizen zum Zoomen.“
        T("Umschalt + Scrollen dreht, Alt neigt.",Left,555,Span,16,Ink);  // ↳ Zeichnet den Text „Umschalt + Scrollen dreht, Alt neigt.“
        ChoiceButton(Left,575,150,38,"Ego-Ansicht",App.ToggleEgo,View.Ego,size:16,control:"Ego-Ansicht",advice:"Aus den Augen der Hofperson gehen und arbeiten. Taste "+Bound("ego")+".");  // ↳ Schaltet die Sicht aus den Augen der Hofperson um (BP-100.03), der Rat nennt die belegte Taste (BP-105.07).
        Button(Left+158,575,Span-158,38,"Steuerung & Touchpad",()=>settingsCamera=true,size:16);  // ↳ Bietet „Steuerung & Touchpad“ als Aktion an
        Button(Left,624,161,42,"Nach Norden",()=>View.Yaw=0,size:16);  // ↳ Bietet „Nach Norden“ als Aktion an
        Button(1380,624,173,42,"Zum Hof",App.GoHome,true);  // ↳ Bietet „Zum Hof“ als Aktion an
    }  // ↳ Ende von CameraPanel
}  // ↳ Ende von Hud
