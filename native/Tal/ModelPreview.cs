using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// A single on-demand product turntable. No camera, duplicate farm or redraw loop
// survives closing the card. Only immutable meshes are shared with the world.
internal sealed class ModelPreview  // ↳ Definiert die Klasse ModelPreview
{  // ↳ Beginn von ModelPreview
    readonly SubViewport stage;  // ↳ Legt stage vom Typ SubViewport an
    readonly Camera3D lens;  // ↳ Legt lens vom Typ Camera3D an
    readonly Vector3 focus;  // ↳ Legt focus vom Typ Vector3 an
    readonly float radius;  // ↳ Legt radius vom Typ float an
    float angle=.51f,scale=1;  // ↳ Legt angle, scale vom Typ float an
    public Texture2D Picture=>stage.GetTexture();  // ↳ Picture liefert stage.GetTexture()
    public void Close(){stage.RenderTargetUpdateMode=SubViewport.UpdateMode.Disabled;stage.QueueFree();}  // ↳ Definiert die Aktion Close
    public ModelPreview(Node owner,Node3D item){  // ↳ Initialisiert eine Instanz von ModelPreview
        stage=new(){  // ↳ Setzt stage auf eine neue Instanz mit ()
            Size=new(1024,728),TransparentBg=true,OwnWorld3D=true,  // ↳ Setzt Size auf eine neue Instanz mit (1024,728)
            RenderTargetUpdateMode=SubViewport.UpdateMode.Disabled,  // ↳ Setzt RenderTargetUpdateMode auf SubViewport.UpdateMode.Disabled
            Msaa3D=Viewport.Msaa.Msaa2X,GuiDisableInput=true  // ↳ Setzt Msaa3D auf Viewport.Msaa.Msaa2X
        };  // ↳ Ende von Anfangswerte
        owner.AddChild(stage);  // ↳ Hängt stage in den Szenenbaum ein
        stage.AddChild(item);  // ↳ Hängt item in den Szenenbaum ein
        Aabb? footprint=null;  // ↳ Initialisiert footprint mit null
        void Include(Node3D node,Transform3D parent){  // ↳ Definiert die lokale Funktion Include
            var pose=parent*node.Transform;  // ↳ Initialisiert pose mit parent*node.Transform
            if(node is MeshInstance3D {Mesh:not null,Visible:true} mesh){  // ↳ Führt den Zweig aus, wenn node is MeshInstance3D {Mesh:not null…
                var local=pose*mesh.GetAabb();  // ↳ Initialisiert local mit pose*mesh.GetAabb()
                footprint=footprint?.Merge(local)??local;  // ↳ Setzt footprint auf footprint?.Merge… oder ersatzweise local
            }  // ↳ Ende von Bedingung node is MeshInstance3D {Mesh:not…
            foreach(var child in node.GetChildren())if(child is Node3D part)Include(part,pose);  // ↳ Verarbeitet jedes child aus node.GetChildren()
        }  // ↳ Ende von Include
        Include(item,Transform3D.Identity);  // ↳ Ruft Include auf
        var bounds=footprint??new Aabb(-Vector3.One,Vector3.One*2);  // ↳ Initialisiert bounds mit footprint oder ersatzweise new Aabb(-Vector3…
        focus=bounds.GetCenter();  // ↳ Setzt focus auf bounds.GetCenter()
        radius=Math.Max(.045f,bounds.Size.Length()*.5f);  // ↳ Setzt radius auf den größeren Wert aus (.045f,bounds.Size.Length()*.5f)
        var env=new Godot.Environment{  // ↳ Initialisiert env mit ein neues Objekt vom Typ Godot.Environment
            BackgroundMode=Godot.Environment.BGMode.Color,BackgroundColor=Colors.Transparent,  // ↳ Setzt BackgroundMode auf Godot.Environment.BGMode.Color
            AmbientLightSource=Godot.Environment.AmbientSource.Color,  // ↳ Setzt AmbientLightSource auf Godot.Environment.AmbientSource.Color
            AmbientLightColor=new("f7f3e7"),AmbientLightEnergy=.53f  // ↳ Setzt AmbientLightColor auf eine neue Instanz mit ("f7f3e7")
        };  // ↳ Ende von Anfangswerte
        lens=new(){Fov=33,Environment=env,Near=.005f,Far=Math.Max(20,radius*12)};  // ↳ Setzt lens auf eine neue Instanz mit ()
        stage.AddChild(lens);  // ↳ Hängt lens in den Szenenbaum ein
        stage.AddChild(new DirectionalLight3D{Rotation=new(-.92f,-.79f,0),  // ↳ Hängt new DirectionalLight3D{Rotation… in den Szenenbaum ein
            LightColor=new("fff0d4"),LightEnergy=1.38f,ShadowEnabled=true,  // ↳ Setzt LightColor auf eine neue Instanz mit ("fff0d4")
            DirectionalShadowMaxDistance=Math.Max(radius*7,4)});  // ↳ Setzt DirectionalShadowMaxDistance auf den größeren Wert aus (radius*7,4)
        stage.AddChild(new DirectionalLight3D{Rotation=new(-.57f,2.4f,0),  // ↳ Hängt new DirectionalLight3D{Rotation… in den Szenenbaum ein
            LightColor=new("b6d2fb"),LightEnergy=.84f});  // ↳ Setzt LightColor auf eine neue Instanz mit ("b6d2fb")
        Turn(0);  // ↳ Ruft Turn mit 0 auf
    }  // ↳ Ende von ModelPreview
    public void Turn(float by,float factor=1){  // ↳ Definiert die Aktion Turn
        angle+=by;scale=Math.Clamp(scale*factor,.48f,1.31f);  // ↳ Ergänzt angle um by
        var v=new Vector3(Mathf.Sin(angle),.47f,Mathf.Cos(angle)).Normalized();  // ↳ Initialisiert v mit new Vector3(Mathf.Sin(angle),.47f,Mathf…
        lens.Position=focus+v*(radius*3.47f*scale);  // ↳ Setzt lens.Position auf focus+v*(radius*3.47f*scale)
        lens.LookAt(focus);  // ↳ Ruft lens.LookAt mit focus auf
        stage.RenderTargetUpdateMode=SubViewport.UpdateMode.Once;  // ↳ Setzt stage.RenderTargetUpdateMode auf SubViewport.UpdateMode.Once
    }  // ↳ Ende von Turn
}  // ↳ Ende von ModelPreview
