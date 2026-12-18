using Godot;
namespace Tal;

// A glTF origin is an authoring pivot. Contact in the game is defined by a
// shelf, the ground or the back of a wall mount. Keep multi-part pivots intact.
internal static partial class Haven
{
    internal enum Prop { Fern, Hose, Can, Pot, Crate, Barrel, Spade }
    internal static string ModelName(Prop prop)=>prop switch{
        Prop.Fern=>Select("Modell","Blatt","Farn").Id,Prop.Hose=>Select("Modell","Gerät","Schlauch").Id,
        Prop.Can=>Select("Modell","Gerät","Kanne").Id,Prop.Pot=>Select("Modell","Behälter","Topf").Id,
        Prop.Crate=>Select("Modell","Behälter","Kiste").Id,Prop.Barrel=>Select("Modell","Behälter","Fass").Id,
        Prop.Spade=>Select("Modell","Gerät","Spaten").Id,_=>throw new ArgumentOutOfRangeException(nameof(prop))
    };
    internal sealed record Part(ArrayMesh Mesh,Transform3D Local);
    internal sealed record Assembly(Part[] Parts,Aabb Bounds);
    static readonly Dictionary<Prop,Assembly> propCache=[];
    static Shader? leaves,goods;
    internal static Assembly Model(Prop prop){
        if(propCache.TryGetValue(prop,out var old))return old;
        var name=ModelName(prop);
        string folder="res://Haven/"+name+"/";
        var scene=GD.Load<PackedScene>(folder+name+".gltf");
        var root=scene.Instantiate();
        var shader=prop==Prop.Fern?(leaves??=new Shader{Code="#define FROND\n"+ObjectCode}):
            (goods??=new Shader{Code=ObjectCode});
        var coat=new ShaderMaterial{Shader=shader,ResourceName=name};
        foreach(string role in new[]{"diff","nor_gl","arm"})
            coat.SetShaderParameter(role,GD.Load<Texture2D>($"{folder}textures/{name}_{role}_1k.jpg"));
        coat.SetShaderParameter("metal",prop is not (Prop.Fern or Prop.Pot));
        if(prop==Prop.Fern){
            coat.SetShaderParameter("mask",GD.Load<Texture2D>(folder+"textures/fern_02_alpha_1k.jpg"));
            WindField.Bind(coat);
        }else SurfaceHistory.Bind(coat);
        List<Part> parts=[];
        Aabb bounds=default;
        void Visit(Node node,Transform3D pose){
            if(node is Node3D body)pose*=body.Transform;
            if(node is MeshInstance3D shape&&shape.Mesh is ArrayMesh mesh){
                var extent=pose*mesh.GetAabb();
                bounds=parts.Count==0?extent:bounds.Merge(extent);
                for(int s=0;s<mesh.GetSurfaceCount();s++)mesh.SurfaceSetMaterial(s,coat);
                parts.Add(new(mesh,pose));
            }
            foreach(var child in node.GetChildren())Visit(child,pose);
        }
        try{Visit(root,Transform3D.Identity);}
        finally{root.Free();}
        if(parts.Count==0)throw new System.IO.InvalidDataException("Leeres Modell "+name);
        return propCache[prop]=new(parts.ToArray(),bounds);
    }

    internal static void Place(Node3D owner,Prop prop,Vector3 socket,float turn=0){
        var model=Model(prop);
        var pivot=model.Bounds.GetCenter();
        if(prop==Prop.Hose)pivot.Z=model.Bounds.Position.Z;
        else pivot.Y=model.Bounds.Position.Y;
        var basis=new Basis(Vector3.Up,turn);
        var pose=new Transform3D(basis,socket-basis*pivot);
        foreach(var part in model.Parts)
            owner.AddChild(new MeshInstance3D{
                Name=ModelName(prop),Mesh=part.Mesh,Transform=pose*part.Local,
                VisibilityRangeEnd=prop is Prop.Crate or Prop.Barrel?49:29,
                VisibilityRangeEndMargin=2
            });
    }

    const string ObjectCode="""
        shader_type spatial;
        render_mode cull_disabled, diffuse_burley;
        uniform bool metal;
        uniform sampler2D diff : filter_linear_mipmap_anisotropic, repeat_disable;
        uniform sampler2D nor_gl : filter_linear_mipmap,repeat_disable;
        uniform sampler2D arm : filter_linear_mipmap,repeat_disable;
        varying vec3 prop_position;
        """+"\n"+WeatherView.TradeRoof+"\n"+"""
        #ifdef FROND
        uniform sampler2D mask : filter_linear_mipmap_anisotropic, repeat_disable;
        """+"\n"+WindField.Code+"\n"+"""
        #else
        global uniform vec4 bp_weather;
        """+"\n"+SurfaceHistory.Coat+"\n"+"""
        #endif
        void vertex(){
            prop_position=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
            #ifdef FROND
            vec4 field=surroundings(prop_position.xz);
            float weight=smoothstep(.01,.29,VERTEX.y);
            vec2 swing=breeze(prop_position,.2,field.r)*.043;
            vec3 drift=vec3(swing.x,-.094*bp_weather.z-.028*bp_weather.x-.088*field.g,swing.y);
            VERTEX+=transpose(mat3(MODEL_MATRIX))*drift*weight;
            #else
            history=finish_at(MODEL_MATRIX[3].xz);
            #endif
        }
        void fragment(){
            #ifdef FROND
            // The importer copies the frond mask into alpha and keeps its coverage
            // at .47 in every mip level, so distant ferns do not thin out.
            if(texture(mask,UV).a<.47)discard;
            #endif
            if(!FRONT_FACING)NORMAL=-NORMAL;
            float top=smoothstep(.14,.86,dot(NORMAL,VIEW_MATRIX[1].xyz));
            float air=open_air(prop_position);
            #ifdef FROND
            float wet=air*bp_weather.x*(.47+.53*top);
            #else
            float wet=air*retained_water(climate_at(prop_position.xz),bp_air.y)*(.24+.76*top);
            #endif
            vec3 pigment=texture(diff,UV).rgb;
            vec3 surface=texture(arm,UV).rgb;
            #ifdef FROND
            float variety=fract(sin(dot(MODEL_MATRIX[3].xz,vec2(71.9,13.7)))*137.52);
            pigment*=vec3(.852,.941,.754)*(.871+.206*variety);
            pigment=mix(pigment,pigment*vec3(1.47,.84,.59),bp_season.y*.77);
            pigment*=.62+.38*smoothstep(-.01,.22,prop_position.y-MODEL_MATRIX[3].y);
            #else
            float age=history.r*smoothstep(.18,.85,surface.g);
            pigment*=1.-.145*age;
            pigment=mix(pigment,vec3(.389,.186,.081),.57*surface.b*age);
            #endif
            pigment*=1.-wet*.208;
            float snow=bp_weather.z*top*air;
            pigment=mix(pigment,vec3(.78,.835,.87),.86*snow);
            ALBEDO=OUTPUT_IS_SRGB?pigment:pow(max(pigment,vec3(0.)),vec3(2.2));
            AO=surface.r;
            METALLIC=metal?surface.b*(1.-snow):0.;
            ROUGHNESS=mix(max(.095,surface.g-.26*wet),.88,snow);
            NORMAL_MAP=vec3(texture(nor_gl,UV).rg,1.);
            #ifdef FROND
            BACKLIGHT=.43*ALBEDO;
            #endif
        }
        """;
}

public static partial class Architecture
{
    sealed partial class Builder
    {
        // Keep the glazed cultivars and tree tubs. The open terracotta planter
        // is part of the same mesh and footprint as its simulated plant.
        void Pottery(float radius,float rim){
            var pot=Haven.Model(Haven.Prop.Pot);
            var mesh=pot.Parts.Single().Mesh;
            using var arrays=mesh.SurfaceGetArrays(0);
            var points=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            var normals=arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();
            var uv=arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array();
            var box=pot.Bounds;
            var centre=box.GetCenter();centre.Y=box.Position.Y;
            float width=radius*2/Math.Max(box.Size.X,box.Size.Z);
            var scale=new Vector3(width,rim/box.Size.Y,width);
            var clay=new Batch();
            for(int i=0;i<points.Length;i++)
                clay.Add((points[i]-centre)*scale,(normals[i]/scale).Normalized(),uv[i],Colors.White);
            clay.indices.AddRange(arrays[(int)Mesh.ArrayType.Index].AsInt32Array());
            surfaces.Add(Coat.Terracotta,clay);
            Turn(Y*(rim*.84f),Y*(rim*.925f),radius*.81f,radius*.851f,new("5f402a"),Coat.Mineral,18);
        }
    }
}
