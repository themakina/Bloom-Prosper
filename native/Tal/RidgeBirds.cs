using Godot;  // ↳ Importiert Godot
using V=Godot.Vector3;  // ↳ Verwendet V als Kürzel für Godot.Vector3
using static System.MathF;  // ↳ Importiert System.MathF
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    // Use the very same tapered ridge caps for the mesh and the perches.
    const float HutEave=2.79f,HutRise=1.75f,HutSpan=5.747f;  // ↳ Legt HutEave, HutRise, HutSpan vom Typ float an
    const float InnEave=5.39f,InnRise=2.36f,InnSpan=7.738f;  // ↳ Legt InnEave, InnRise, InnSpan vom Typ float an
    const float CapLift=.035f,CapStart=.109f,CapEnd=.091f,CapLength=.43f;  // ↳ Legt CapLift, CapStart, CapEnd, CapLength vom Typ float an
    internal static V Perch(bool inn,float x){  // ↳ Definiert Perch mit Rückgabetyp V
        float width=inn?InnSpan:HutSpan;  // ↳ Initialisiert width mit je nach inn entweder InnSpan oder HutSpan
        float cap=(.5f+x/width)*Ceiling(width/CapLength);  // ↳ Initialisiert cap mit (.5f+x/width)*Ceiling(width/CapLength)
        float y=(inn?InnEave+InnRise:HutEave+HutRise)+CapLift;  // ↳ Initialisiert y mit (inn?InnEave+InnRise:HutEave+HutRise)…
        return new(x,y+Mathf.Lerp(CapStart,CapEnd,cap-Floor(cap)),0);  // ↳ Liefert eine neue Instanz mit (x,y+Mathf.Lerp(CapStart,CapEnd,cap-Floor…
    }  // ↳ Ende von Perch
}  // ↳ Ende von Architecture

// One shared rig and one draw for all the house sparrows. Each pair stays on
// its own ridge, away from the chimney. These are wild visitors, not livestock.
internal sealed class RidgeBirds  // ↳ Definiert die Klasse RidgeBirds
{  // ↳ Beginn von RidgeBirds
    static ArrayMesh? sparrow;  // ↳ Legt sparrow vom Typ ArrayMesh? an
    internal static ArrayMesh Sparrow=>sparrow??=Model();  // ↳ Dasselbe Modell für die Schar und für die Haltungsprobe.
    readonly record struct Roost(Transform3D Roof,bool Inn,float Seed,int Side,bool Coop);  // ↳ Definiert den Datensatz Roost
    readonly List<Roost> places=[];  // ↳ Initialisiert places mit []
    MultiMeshInstance3D flock=null!;  // ↳ Initialisiert flock mit null!
    internal int Count=>flock.Visible?flock.Multimesh.VisibleInstanceCount:0;  // ↳ Count liefert je nach flock.Visible entweder flock.Multimesh… oder 0
    internal void Build(Node3D world){  // ↳ Definiert die Aktion Build
        flock=new MultiMeshInstance3D{  // ↳ Setzt flock auf ein neues Objekt vom Typ MultiMeshInstance3D
            Name="Haussperlinge",ExtraCullMargin=.21f,Visible=false,  // ↳ Setzt Name auf "Haussperlinge"
            Multimesh=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,  // ↳ Setzt Multimesh auf ein neues Objekt vom Typ MultiMesh
                UseColors=true,UseCustomData=true,Mesh=Sparrow,InstanceCount=8,VisibleInstanceCount=0}  // ↳ Alle Sperlinge teilen ein Modell.
        };  // ↳ Ende von Anfangswerte
        // Custom data without an instance colour draws black in the compatibility renderer.
        for(int i=0;i<flock.Multimesh.InstanceCount;i++)flock.Multimesh.SetInstanceColor(i,Colors.White);  // ↳ Wiederholt den Schritt, solange i<flock.Multimesh.InstanceCount
        world.AddChild(flock);  // ↳ Hängt flock in den Szenenbaum ein
    }  // ↳ Ende von Build
    internal void Place<TState>(Valley v,Dictionary<int,(Node3D model,TState state)> view){  // ↳ Verwendet die Dachpositionen unabhängig vom Zustandstyp.
        places.Clear();  // ↳ Leert places
        foreach(var site in v.S.Sites){  // ↳ Verarbeitet jedes site aus v.S.Sites
            if(site.Kind is not ("hut" or "inn" or "coop")||!view.TryGetValue(site.Id,out var house))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls site.Kind is not ("hut" or "inn" or…
            if(places.Count+2>flock.Multimesh.InstanceCount)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls places.Count+2>flock.Multimesh…
            float seed=Wind.Noise(v.S.Seed,site.Id,217);  // ↳ Initialisiert seed mit Wind.Noise(v.S.Seed,site.Id,217)
            places.Add(new(house.model.Transform,site.Kind=="inn",seed,-1,site.Kind=="coop"));  // ↳ Ergänzt new(house.model.Transform,site… in places
            places.Add(new(house.model.Transform,site.Kind=="inn",1-seed,1,site.Kind=="coop"));  // ↳ Ergänzt new(house.model.Transform,site… in places
        }  // ↳ Ende von Schleife über v.S.Sites
    }  // ↳ Ende von Place
    internal static Transform3D Pose(bool inn,int side,float seed,float time,out float wings){  // ↳ Definiert Pose mit Rückgabetyp Transform3D
        float period=23+seed*19;  // ↳ Initialisiert period mit 23+seed*19
        float t=time+seed*17;  // ↳ Initialisiert t mit time+seed*17
        int leg=(int)(t/period);  // ↳ Initialisiert leg mit (int)(t/period)
        float flight=Math.Clamp((t-leg*period-period+1.06f)/1.06f,0,1);  // ↳ Initialisiert flight mit den begrenzten Wert aus ((t-leg*period-period+1.06f)/1.06f,0,1)
        float turn=leg%2==0?1:-1;  // ↳ Initialisiert turn mit je nach leg%2==0 entweder 1 oder -1
        float f=flight*flight*(3-2*flight);  // ↳ Initialisiert f mit flight*flight*(3-2*flight)
        float travel=turn*(1-2*f);  // ↳ Initialisiert travel mit turn*(1-2*f)
        float arc=Sin(PI*flight);  // ↳ Initialisiert arc mit Sin(PI*flight)
        float x=side*(.56f+.26f*seed-.34f*travel);  // ↳ Initialisiert x mit side*(.56f+.26f*seed-.34f*travel)
        var at=Architecture.Perch(inn,x);  // ↳ Initialisiert at mit Architecture.Perch(inn,x)
        wings=Mathf.SmoothStep(0,.27f,arc);  // ↳ Setzt wings auf Mathf.SmoothStep(0,.27f,arc)
        // Take off above the cap and land parallel to the ridge. Leg and wing
        // motion use the same phase as the centre of mass.
        at.Y+=arc*(.49f+.15f*seed);  // ↳ Ergänzt at.Y um arc*(.49f+.15f*seed)
        at.Z+=side*arc*arc*.34f;  // ↳ Ergänzt at.Z um side*arc*arc*.34f
        float yaw=-side*travel*1.41f+side*.23f*seed;  // ↳ Initialisiert yaw mit -side*travel*1.41f+side*.23f*seed
        var basis=new Basis(V.Up,yaw)*new Basis(V.Right,.36f*wings*Cos(PI*flight));  // ↳ Initialisiert basis mit new Basis(V.Up,yaw)*new Basis(V.Right,…
        return new(basis,at);  // ↳ Liefert eine neue Instanz mit (basis,at)
    }  // ↳ Ende von Pose

    internal static Transform3D OverRun(Transform3D pose){  // ↳ Definiert OverRun mit Rückgabetyp Transform3D
        // Share the bird's takeoff, pitch, feet and wing phase. A coop
        // has a lower ridge and it is offset from the middle of the site.
        var foot=pose.Origin;  // ↳ Initialisiert foot mit pose.Origin
        float x=-1.071f+.58f*foot.X;  // ↳ Initialisiert x mit -1.071f+.58f*foot.X
        pose.Origin=Architecture.CoopPerch(x)+(foot-Architecture.Perch(false,foot.X));  // ↳ Setzt pose.Origin auf Architecture.CoopPerch(x)+…
        return pose;  // ↳ Liefert pose
    }  // ↳ Ende von OverRun

    internal void Show(int quality,int season,string weather,float daylight,float time){  // ↳ Definiert die Aktion Show
        bool awake=quality>0&&daylight>.59f&&weather is "sun" or "cloud" or "mist";  // ↳ Initialisiert awake mit quality>0&&daylight>.59f&&weather is "sun"…
        int count=0;  // ↳ Initialisiert count mit 0
        if(awake)foreach(var site in places){  // ↳ Führt den Zweig aus, wenn awake
            if(site.Side>0&&(quality==1||season==3||weather=="mist"))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls site.Side>0&&(quality==1||season=…
            var pose=Pose(site.Inn,site.Side,site.Seed,time,out float wings);  // ↳ Initialisiert pose mit Pose(site.Inn,site.Side,site.Seed,time,out…
            if(site.Coop)pose=OverRun(pose);  // ↳ Setzt pose auf OverRun(pose), falls site.Coop
            flock.Multimesh.SetInstanceTransform(count,site.Roof*pose);  // ↳ Ruft flock.Multimesh.SetInstanceTransform auf
            flock.Multimesh.SetInstanceCustomData(count++,new(site.Seed,wings,site.Side>0?1:0,1));  // ↳ Ruft flock.Multimesh.SetInstanceCustomData auf
        }  // ↳ Ende von Schleife über places
        if(flock.Multimesh.VisibleInstanceCount!=count)flock.Multimesh.VisibleInstanceCount=count;  // ↳ Setzt flock.Multimesh… auf count, falls flock.Multimesh.VisibleInstanceCount!…
        if(flock.Visible!=(count>0))flock.Visible=count>0;  // ↳ Setzt flock.Visible auf count>0, falls flock.Visible!=(count>0)
    }  // ↳ Ende von Show

    static ArrayMesh Model(){  // ↳ Definiert Model mit Rückgabetyp ArrayMesh
        using var shape=new SurfaceTool();  // ↳ Initialisiert shape mit ein neues Objekt vom Typ SurfaceTool
        shape.Begin(Mesh.PrimitiveType.Triangles);  // ↳ Ruft shape.Begin auf
        // A spindle between two anatomical landmarks, with separate normals
        // for feathers, chest, bill and claws. Forward is local -Z.
        void Feather(V a,V b,float w,float h,string tint,int bone=0,int steps=4,int sides=7){  // ↳ Definiert die lokale Funktion Feather
            var v=(b-a).Normalized();  // ↳ Initialisiert v mit (b-a).Normalized()
            var x=v.Cross(Abs(v.Y)>.95f?V.Forward:V.Up).Normalized();  // ↳ Initialisiert x mit v.Cross(Abs(v.Y)>.95f?V.Forward:V.Up)…
            var y=v.Cross(x);  // ↳ Initialisiert y mit v.Cross(x)
            var col=new Color(tint);  // ↳ Initialisiert col mit ein neues Objekt vom Typ Color
            void Point(int i,int j){  // ↳ Definiert die lokale Funktion Point
                float angle=j*Mathf.Tau/sides;  // ↳ Initialisiert angle mit j*Mathf.Tau/sides
                float theta=(i/(float)steps-.5f)*PI;  // ↳ Initialisiert theta mit (i/(float)steps-.5f)*PI
                var radial=x*Cos(angle)*w+y*Sin(angle)*h;  // ↳ Initialisiert radial mit x*Cos(angle)*w+y*Sin(angle)*h
                var normal=x*Cos(angle)/w+y*Sin(angle)/h;  // ↳ Initialisiert normal mit x*Cos(angle)/w+y*Sin(angle)/h
                shape.SetNormal((normal*Cos(theta)+v*(Sin(theta)*2/a.DistanceTo(b))).Normalized());  // ↳ Ruft shape.SetNormal auf
                shape.SetColor(col);shape.SetUV(new(bone,i/(float)steps));  // ↳ Ruft shape.SetColor mit col auf
                shape.AddVertex(a.Lerp(b,.5f+.5f*Sin(theta))+radial*Cos(theta));  // ↳ Ruft shape.AddVertex auf
            }  // ↳ Ende von Point
            for(int i=0;i<steps;i++)for(int j=0;j<sides;j++){  // ↳ Wiederholt den Schritt, solange i<steps
                if(i!=0){Point(i,j);Point(i+1,j);Point(i,j+1);}  // ↳ Führt den Zweig aus, wenn i!=0
                if(i+1!=steps){Point(i+1,j);Point(i+1,j+1);Point(i,j+1);}  // ↳ Führt den Zweig aus, wenn i+1!=steps
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Feather
        Feather(new(0,.034f,.048f),new(0,.064f,-.044f),.027f,.032f,"c6bdac",0,8,13);  // ↳ Rumpf mit hellgrauer Brust und Bauch wie beim Haussperling.
        Feather(new(0,.049f,.052f),new(0,.074f,-.022f),.023f,.019f,"69422b",0,6,9);  // ↳ Ruft Feather auf
        Feather(new(0,.064f,-.035f),new(0,.11f,-.037f),.022f,.023f,"78452f",1,7,12);  // ↳ Ruft Feather auf
        Feather(new(0,.093f,-.055f),new(0,.104f,-.023f),.013f,.009f,"9c9284",1);  // ↳ Ruft Feather auf
        Feather(new(0,.078f,-.059f),new(0,.052f,-.039f),.016f,.009f,"302921",1);  // ↳ Ruft Feather auf
        Feather(new(0,.087f,-.052f),new(0,.083f,-.073f),.0062f,.0052f,"332823",1);  // ↳ Ruft Feather auf
        foreach(int sign in new[]{-1,1}){  // ↳ Verarbeitet jedes sign aus new[]{-1,1}
            float s=sign;  // ↳ Initialisiert s mit sign
            Feather(new(s*.017f,.077f,-.052f),new(s*.016f,.077f,-.015f),.007f,.012f,"e9d8b8",1);  // ↳ Ruft Feather auf
            Feather(new(s*.017f,.086f,-.054f),new(s*.018f,.09f,-.015f),.005f,.006f,"352c25",1);  // ↳ Ruft Feather auf
            Feather(new(s*.02f,.089f,-.048f),new(s*.02f,.089f,-.039f),.004f,.004f,"17140f",1);  // ↳ Ruft Feather auf
            Feather(new(s*.023f,.091f,-.047f),new(s*.023f,.091f,-.045f),.001f,.001f,"dedac5",1,3,5);  // ↳ Ruft Feather auf
            Feather(new(s*.01f,.029f,.002f),new(s*.01f,.001f,-.005f),.002f,.002f,"9c7452",2);  // ↳ Ruft Feather auf
            Feather(new(s*.01f,.002f,.006f),new(s*.013f,.001f,-.017f),.0015f,.0015f,"886242",2);  // ↳ Ruft Feather auf
            for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
                float u=(k+.5f)*.25f;  // ↳ Initialisiert u mit (k+.5f)*.25f
                Feather(new(s*.006f,.049f,.027f),new(s*u*.018f,.042f,.102f-.007f*u),.004f,.0023f,k%2==0?"604b3d":"463831",3);  // ↳ Ruft Feather auf
            }  // ↳ Ende von Zählschleife
            Feather(new(s*.022f,.065f,-.028f),new(s*.018f,.052f,.05f),.011f,.023f,"805336",4,6,9);  // ↳ Ruft Feather auf
            for(int k=0;k<9;k++){  // ↳ Wiederholt den Schritt, solange k<9
                float u=k*.125f;  // ↳ Initialisiert u mit k*.125f
                float z=.081f-.033f*u;  // ↳ Initialisiert z mit .081f-.033f*u
                Feather(new(s*.027f,.065f,-.019f),new(s*(.012f+.011f*u),.066f-.035f*u,z),  // ↳ Ruft Feather auf
                    .007f,.0052f,k%2==0?"40352c":"755339",4);  // ↳ Übergibt .007f
                Feather(new(s*.031f,.076f-.017f*u,-.011f),new(s*.032f,.071f-.031f*u,.023f),  // ↳ Ruft Feather auf
                    .0031f,.0042f,k%3==0?"e0bf8a":"aa7148",4);  // ↳ Übergibt .0031f
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über new[]{-1,1}
        shape.Index();  // ↳ Ruft shape.Index auf
        shape.SetMaterial(new ShaderMaterial{Shader=new Shader{Code=Plumage}});  // ↳ Ruft shape.SetMaterial auf
        return shape.Commit();  // ↳ Liefert shape.Commit()
    }  // ↳ Ende von Model

    // Die Haltungsprobe liest die Neigung im Sitzen direkt aus diesem Shader.
    internal const string Plumage="""
        shader_type spatial;
        render_mode diffuse_burley;
        global uniform vec4 bp_wind;
        global uniform vec4 bp_air;
        global uniform vec4 bp_light;
        mat2 spin(float v){return mat2(vec2(cos(v),sin(v)),vec2(-sin(v),cos(v)));}
        void vertex(){
            float seconds=bp_wind.w;
            float seed=INSTANCE_CUSTOM.x;
            float fly=INSTANCE_CUSTOM.y;
            float beat=sin(seconds*53.+seed*21.);
            float phase=seconds*(1.81+seed*.63)+seed*31.;
            if(UV.x>.5&&UV.x<1.5){
                vec3 neck=vec3(0.,.068,-.03);
                mat2 turn=spin(.87*tanh(2.7*sin(phase+.4*cos(phase*1.65)))*(1.-fly));
                VERTEX.xz=turn*(VERTEX.xz-neck.xz)+neck.xz;
                NORMAL.xz=turn*NORMAL.xz;
                VERTEX.y-=.006*pow(abs(sin(phase*.8)),14.);
            }else if(UV.x>1.5&&UV.x<2.5){
                VERTEX.y+=fly*.022;
            }else if(UV.x>2.5&&UV.x<3.5){
                VERTEX.y+=.007*UV.y*sin(phase*1.93);
            }else if(UV.x>3.5){
                float side=sign(VERTEX.x);
                vec3 joint=vec3(side*.022,.064,-.018);
                mat2 swing=spin(-side*fly*1.34);
                mat2 flap=spin(side*fly*(.19+beat*.94));
                VERTEX-=joint;
                VERTEX.xz=swing*VERTEX.xz;
                VERTEX.xy=flap*VERTEX.xy;
                VERTEX+=joint;
                NORMAL.xz=swing*NORMAL.xz;
                NORMAL.xy=flap*NORMAL.xy;
            }
            // Im Sitzen richtet sich der Sperling auf wie im Zielbild. Rumpf, Kopf, Schwanz und Flügel kippen um
            // die Körpermitte über den Füßen, die Beine bleiben auf dem First. Beim Auffliegen legt er sich waagerecht.
            if(UV.x<1.5||UV.x>2.5){  // ↳ Alle Teile außer den Beinen.
                mat2 upright=spin(.436*(1.-fly));  // ↳ 25 Grad im Sitzen, keine Neigung im Flug.
                VERTEX.yz=vec2(.05,.01)+upright*(VERTEX.yz-vec2(.05,.01));  // ↳ Kopf hebt sich, der Schwanz senkt sich bis knapp über den First.
                NORMAL.yz=upright*NORMAL.yz;  // ↳ Licht und Randschein folgen der Haltung.
            }  // ↳ Ende der Haltung im Sitzen.
            COLOR.rgb=mix(COLOR.rgb,COLOR.rgb*vec3(.923,.991,1.083),INSTANCE_CUSTOM.z);
        }
        void fragment(){
            vec3 c=COLOR.rgb*(1.-.076*bp_air.y);
            ALBEDO=OUTPUT_IS_SRGB?c:pow(c,vec3(2.2));
            float edge=pow(1.-abs(dot(NORMAL,VIEW)),2.);
            float rim=max(.0,dot(NORMAL,mat3(VIEW_MATRIX)*bp_light.xyz));
            vec3 vane=(vec3(.926,.681,.391)*edge*(.23+.46*rim)+c*.14)*bp_light.w;
            EMISSION=OUTPUT_IS_SRGB?vane:vane*vane;
            ROUGHNESS=.836-.136*bp_air.y;
            SPECULAR=.127;
        }
        """;  // ↳ Ergänzt das Feld Plumage
}  // ↳ Ende von RidgeBirds
