using Godot;
namespace Tal;

// A single on-demand product turntable. No camera, duplicate farm or redraw loop
// survives closing the card. Only immutable meshes are shared with the world.
internal sealed class ModelPreview
{
    readonly SubViewport stage;
    readonly Camera3D lens;
    readonly Vector3 focus;
    readonly float radius;
    float angle=.51f,scale=1;
    public Texture2D Picture=>stage.GetTexture();
    public void Close(){stage.RenderTargetUpdateMode=SubViewport.UpdateMode.Disabled;stage.QueueFree();}
    public ModelPreview(Node owner,Node3D item){
        stage=new(){
            Size=new(1024,728),TransparentBg=true,OwnWorld3D=true,
            RenderTargetUpdateMode=SubViewport.UpdateMode.Disabled,
            Msaa3D=Viewport.Msaa.Msaa2X,GuiDisableInput=true
        };
        owner.AddChild(stage);
        stage.AddChild(item);
        Aabb? footprint=null;
        void Include(Node3D node,Transform3D parent){
            var pose=parent*node.Transform;
            if(node is MeshInstance3D {Mesh:not null,Visible:true} mesh){
                var local=pose*mesh.GetAabb();
                footprint=footprint?.Merge(local)??local;
            }
            foreach(var child in node.GetChildren())if(child is Node3D part)Include(part,pose);
        }
        Include(item,Transform3D.Identity);
        var bounds=footprint??new Aabb(-Vector3.One,Vector3.One*2);
        focus=bounds.GetCenter();
        radius=Math.Max(.045f,bounds.Size.Length()*.5f);
        var env=new Godot.Environment{
            BackgroundMode=Godot.Environment.BGMode.Color,BackgroundColor=Colors.Transparent,
            AmbientLightSource=Godot.Environment.AmbientSource.Color,
            AmbientLightColor=new("f7f3e7"),AmbientLightEnergy=.53f
        };
        lens=new(){Fov=33,Environment=env,Near=.005f,Far=Math.Max(20,radius*12)};
        stage.AddChild(lens);
        stage.AddChild(new DirectionalLight3D{Rotation=new(-.92f,-.79f,0),
            LightColor=new("fff0d4"),LightEnergy=1.38f,ShadowEnabled=true,
            DirectionalShadowMaxDistance=Math.Max(radius*7,4)});
        stage.AddChild(new DirectionalLight3D{Rotation=new(-.57f,2.4f,0),
            LightColor=new("b6d2fb"),LightEnergy=.84f});
        Turn(0);
    }
    public void Turn(float by,float factor=1){
        angle+=by;scale=Math.Clamp(scale*factor,.48f,1.31f);
        var v=new Vector3(Mathf.Sin(angle),.47f,Mathf.Cos(angle)).Normalized();
        lens.Position=focus+v*(radius*3.47f*scale);
        lens.LookAt(focus);
        stage.RenderTargetUpdateMode=SubViewport.UpdateMode.Once;
    }
}
