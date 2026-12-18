using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// One set per photographed surface, shared by the constructed meshes and the
// landscape shaders. Texture import provides filtered mip chains and BC5 normals.
internal sealed record SurfaceSet(Texture2D Colour, Texture2D Normal, Texture2D Roughness,  // ↳ Definiert den Datensatz SurfaceSet
    Texture2D? Occlusion=null,Texture2D? Height=null)  // ↳ Übernimmt Occlusion vom Typ Texture2D?
{  // ↳ Beginn von SurfaceSet
    static readonly Dictionary<string,SurfaceSet> cache=[];  // ↳ Initialisiert cache mit []
    public static SurfaceSet Load(string id)  // ↳ Definiert Load mit Rückgabetyp SurfaceSet
    {  // ↳ Beginn von Load
        if(cache.TryGetValue(id,out var result))return result;  // ↳ Liefert result, falls cache.TryGetValue(id,out var result)
        var set=Haven.ById(id);  // ↳ Initialisiert set mit Haven.ById(id)
        Texture2D Read(string map)=>GD.Load<Texture2D>(set.Channel(map))  // ↳ Definiert die lokale Funktion Read
            ??throw new InvalidOperationException("Fehlende Textur "+id+" / "+map);  // ↳ Ergänzt die Deklaration von Read
        Texture2D? Optional(string map)=>set.Maps.Any(k=>k.StartsWith(map+"_"))?Read(map):null;  // ↳ Definiert die lokale Funktion Optional
        return cache[id]=new(Read(set.Maps.Any(k=>k.StartsWith("col_"))?"col":"diff"),  // ↳ Liefert cache[id]=new(Read(set.Maps.Any(k=>k…
            Read("nor_gl"),Read("rough"),Optional("ao"),Optional("disp"));  // ↳ Übergibt Read("nor_gl")
    }  // ↳ Ende von Load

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
        """;  // ↳ Ergänzt das Feld Detail

    public void Bind(ShaderMaterial finish,string prefix)  // ↳ Definiert die Aktion Bind
    {  // ↳ Beginn von Bind
        finish.SetShaderParameter(prefix+"_colour",Colour);  // ↳ Ruft finish.SetShaderParameter auf
        finish.SetShaderParameter(prefix+"_normal",Normal);  // ↳ Ruft finish.SetShaderParameter auf
        finish.SetShaderParameter(prefix+"_rough",Roughness);  // ↳ Ruft finish.SetShaderParameter auf
        if(Occlusion!=null)finish.SetShaderParameter(prefix+"_occlusion",Occlusion);  // ↳ Ruft finish.SetShaderParameter auf, falls Occlusion!=null
        if(Height!=null)finish.SetShaderParameter(prefix+"_relief",Height);  // ↳ Ruft finish.SetShaderParameter auf, falls Height!=null
    }  // ↳ Ende von Bind

    public void Bind(StandardMaterial3D finish,float relief)  // ↳ Definiert die Aktion Bind
    {  // ↳ Beginn von Bind
        finish.TextureFilter=BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic;  // ↳ Setzt finish.TextureFilter auf BaseMaterial3D.TextureFilterEnum…
        finish.AlbedoTexture=Colour;  // ↳ Setzt finish.AlbedoTexture auf Colour
        finish.NormalEnabled=true;  // ↳ Setzt finish.NormalEnabled auf true
        finish.NormalTexture=Normal;  // ↳ Setzt finish.NormalTexture auf Normal
        finish.NormalScale=relief;  // ↳ Setzt finish.NormalScale auf relief
        finish.RoughnessTexture=Roughness;  // ↳ Setzt finish.RoughnessTexture auf Roughness
        finish.RoughnessTextureChannel=BaseMaterial3D.TextureChannel.Red;  // ↳ Setzt finish.RoughnessTextureChannel auf BaseMaterial3D.TextureChannel.Red
    }  // ↳ Ende von Bind

    // Shared vertices on a field may lean with the furrows. Orthogonalise against
    // the actual surface normal and keep the bitangent pointing towards +Z.
    public static float[] Planar(List<Vector3> normals)  // ↳ Definiert Planar mit Rückgabetyp float[]
    {  // ↳ Beginn von Planar
        var data=new float[normals.Count*4];  // ↳ Initialisiert data mit new float[normals.Count*4]
        for(int i=0;i<normals.Count;i++){  // ↳ Wiederholt den Schritt, solange i<normals.Count
            var n=normals[i];  // ↳ Initialisiert n mit normals[i]
            var tangent=(MathF.Abs(n.X)>.96f?Vector3.Back:Vector3.Right).Slide(n).Normalized();  // ↳ Initialisiert tangent mit (MathF.Abs(n.X)>.96f?Vector3.Back:Vector3…
            Store(data,i,tangent,n.Cross(tangent).Z>0?1:-1);  // ↳ Ruft Store auf
        }  // ↳ Ende von Zählschleife
        return data;  // ↳ Liefert data
    }  // ↳ Ende von Planar

    static void Store(float[] data,int i,Vector3 t,int sign)  // ↳ Definiert die Aktion Store
    {  // ↳ Beginn von Store
        int p=i*4;  // ↳ Initialisiert p mit i*4
        data[p]=t.X;data[p+1]=t.Y;data[p+2]=t.Z;data[p+3]=sign;  // ↳ Setzt data[p] auf t.X
    }  // ↳ Ende von Store

    // Each face in a building has distinct vertices. In particular, upright
    // boards swap the two texture axes. A fixed tangent would invert their grain.
    public static float[] Frames(List<Vector3> points,List<Vector3> normals,List<Vector2> uv,List<int> triangles)  // ↳ Definiert Frames mit Rückgabetyp float[]
    {  // ↳ Beginn von Frames
        var data=new float[points.Count*4];  // ↳ Initialisiert data mit new float[points.Count*4]
        for(int f=0;f<triangles.Count;f+=3){  // ↳ Wiederholt den Schritt, solange f<triangles.Count
            int i=triangles[f],j=triangles[f+1],k=triangles[f+2];  // ↳ Legt i, j, k vom Typ int an
            var a=points[j]-points[i];var b=points[k]-points[i];  // ↳ Initialisiert a mit points[j]-points[i]
            var u=uv[j]-uv[i];var v=uv[k]-uv[i];  // ↳ Initialisiert u mit uv[j]-uv[i]
            var n=normals[i];  // ↳ Initialisiert n mit normals[i]
            float det=u.Cross(v);  // ↳ Initialisiert det mit u.Cross(v)
            var x=MathF.Abs(det)<1e-10f?a:(a*v.Y-b*u.Y)/det;  // ↳ Initialisiert x mit je nach MathF.Abs(det)<1e-10f entweder a oder (a*v.Y-b*u.Y)/det
            var y=MathF.Abs(det)<1e-10f?b:(b*u.X-a*v.X)/det;  // ↳ Initialisiert y mit je nach MathF.Abs(det)<1e-10f entweder b oder (b*u.X-a*v.X)/det
            var t=x.Slide(n).Normalized();  // ↳ Initialisiert t mit x.Slide(n).Normalized()
            if(t.LengthSquared()<.5f)t=(MathF.Abs(n.X)>.96f?Vector3.Back:Vector3.Right).Slide(n).Normalized();  // ↳ Setzt t auf (MathF.Abs(n.X)>.96f?Vector3.Back:Vector3…, falls t.LengthSquared()<.5f
            int sign=n.Cross(t).Dot(y)>0?1:-1;  // ↳ Initialisiert sign mit je nach n.Cross(t).Dot(y)>0 entweder 1 oder -1
            Store(data,i,t,sign);Store(data,j,t,sign);Store(data,k,t,sign);  // ↳ Ruft Store auf
        }  // ↳ Ende von Zählschleife
        return data;  // ↳ Liefert data
    }  // ↳ Ende von Frames
}  // ↳ Ende von SurfaceSet
