using Godot;
namespace Tal;

// One set per photographed surface, shared by the constructed meshes and the
// landscape shaders. Texture import provides filtered mip chains and BC5 normals.
internal sealed record SurfaceSet(Texture2D Colour, Texture2D Normal, Texture2D Roughness,
    Texture2D? Occlusion=null,Texture2D? Height=null)
{
    static readonly Dictionary<string,SurfaceSet> cache=[];
    public static SurfaceSet Load(string id)
    {
        if(cache.TryGetValue(id,out var result))return result;
        Texture2D Read(string map,int size=1)=>GD.Load<Texture2D>($"res://Surfaces/{id}_{map}_{size}k.jpg")
            ??throw new InvalidOperationException("Fehlende Textur "+id+" / "+map);
        return cache[id]=id switch {
            "weed_plant_02" or "nettle_plant"=>new(Read("diff",2),Read("nor_gl",2),Read("rough")),
            "fine_grained_wood"=>new(Read("col",2),Read("nor_gl",2),Read("rough",2)),
            "red_bricks_04" or "cobblestone_floor_05"=>new(Read("diff",2),Read("nor_gl",2),Read("rough"),Read("ao"),Read("disp")),
            "mixed_stone_tiles"=>new(Read("diff",2),Read("nor_gl"),Read("rough"),Read("ao"),Read("disp")),
            "farm_soil"=>new(Read("diff"),Read("nor_gl"),Read("rough"),Read("ao"),Read("disp")),
            _=>new(Read("diff"),Read("nor_gl"),Read("rough"))
        };
    }

    // UVs on clothing, metalwork and river stones are computed from the model,
    // not stored on a tangent mesh. Use the actual pixel derivatives for relief.
    public const string Detail="""
        global uniform float bp_detail;
        float detail_weight(float d){
            return smoothstep(.1,1.,bp_detail)*(1.-smoothstep(3.+2.5*bp_detail,10.+7.*bp_detail,d));
        }
        vec3 surface_normal(vec3 v,vec3 n,vec2 coord,vec2 xy,float scale){
            vec3 x=dFdx(v),y=dFdy(v);
            vec3 a=cross(y,n),b=cross(n,x);
            vec2 du=dFdx(coord),dv=dFdy(coord);
            vec3 tangent=a*du.x+b*dv.x;
            vec3 bitangent=a*du.y+b*dv.y;
            float gain=inversesqrt(max(1.e-14,max(dot(tangent,tangent),dot(bitangent,bitangent))));
            return normalize(n+(tangent*xy.x+bitangent*xy.y)*gain*scale);
        }
        """;

    public void Bind(ShaderMaterial finish,string prefix)
    {
        finish.SetShaderParameter(prefix+"_colour",Colour);
        finish.SetShaderParameter(prefix+"_normal",Normal);
        finish.SetShaderParameter(prefix+"_rough",Roughness);
        if(Occlusion!=null)finish.SetShaderParameter(prefix+"_occlusion",Occlusion);
        if(Height!=null)finish.SetShaderParameter(prefix+"_relief",Height);
    }

    public void Bind(StandardMaterial3D finish,float relief)
    {
        finish.TextureFilter=BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic;
        finish.AlbedoTexture=Colour;
        finish.NormalEnabled=true;
        finish.NormalTexture=Normal;
        finish.NormalScale=relief;
        finish.RoughnessTexture=Roughness;
        finish.RoughnessTextureChannel=BaseMaterial3D.TextureChannel.Red;
    }

    // Shared vertices on a field may lean with the furrows. Orthogonalise against
    // the actual surface normal and keep the bitangent pointing towards +Z.
    public static float[] Planar(List<Vector3> normals)
    {
        var data=new float[normals.Count*4];
        for(int i=0;i<normals.Count;i++){
            var n=normals[i];
            var tangent=(MathF.Abs(n.X)>.96f?Vector3.Back:Vector3.Right).Slide(n).Normalized();
            Store(data,i,tangent,n.Cross(tangent).Z>0?1:-1);
        }
        return data;
    }

    static void Store(float[] data,int i,Vector3 t,int sign)
    {
        int p=i*4;
        data[p]=t.X;data[p+1]=t.Y;data[p+2]=t.Z;data[p+3]=sign;
    }

    // Each face in a building has distinct vertices. In particular, upright
    // boards swap the two texture axes. A fixed tangent would invert their grain.
    public static float[] Frames(List<Vector3> points,List<Vector3> normals,List<Vector2> uv,List<int> triangles)
    {
        var data=new float[points.Count*4];
        for(int f=0;f<triangles.Count;f+=3){
            int i=triangles[f],j=triangles[f+1],k=triangles[f+2];
            var a=points[j]-points[i];var b=points[k]-points[i];
            var u=uv[j]-uv[i];var v=uv[k]-uv[i];
            var n=normals[i];
            float det=u.Cross(v);
            var x=MathF.Abs(det)<1e-10f?a:(a*v.Y-b*u.Y)/det;
            var y=MathF.Abs(det)<1e-10f?b:(b*u.X-a*v.X)/det;
            var t=x.Slide(n).Normalized();
            if(t.LengthSquared()<.5f)t=(MathF.Abs(n.X)>.96f?Vector3.Back:Vector3.Right).Slide(n).Normalized();
            int sign=n.Cross(t).Dot(y)>0?1:-1;
            Store(data,i,t,sign);Store(data,j,t,sign);Store(data,k,t,sign);
        }
        return data;
    }
}
