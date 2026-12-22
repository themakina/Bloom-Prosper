using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// A glTF origin is an authoring pivot. Contact in the game is defined by a
// shelf, the ground or the back of a wall mount. Keep multi-part pivots intact.
internal static partial class Haven  // ↳ Definiert die Klasse Haven
{  // ↳ Beginn von Haven
    internal enum Prop { Fern, Hose, Can, Pot, Crate, Barrel, Spade, Bucket, Basket }  // ↳ Definiert die Aufzählung Prop, zuletzt ergänzt um Holzeimer und Weidenkorb vor der Hütte
    internal static string ModelName(Prop prop)=>prop switch{  // ↳ ModelName liefert den passenden Fall für prop
        Prop.Fern=>Select("Modell","Blatt","Farn").Id,Prop.Hose=>Select("Modell","Gerät","Schlauch").Id,  // ↳ Für Prop.Fern gilt Select("Modell","Blatt","Farn").Id
        Prop.Can=>Select("Modell","Gerät","Kanne").Id,Prop.Pot=>Select("Modell","Behälter","Topf").Id,  // ↳ Für Prop.Can gilt Select("Modell","Gerät","Kanne").Id
        Prop.Crate=>Select("Modell","Behälter","Kiste").Id,Prop.Barrel=>Select("Modell","Behälter","Fass").Id,  // ↳ Für Prop.Crate gilt Select("Modell","Behälter","Kiste").Id
        Prop.Spade=>Select("Modell","Gerät","Spaten").Id,Prop.Bucket=>Select("Modell","Behälter","Eimer").Id,  // ↳ Spaten und Holzeimer kommen wie alle Modelle aus dem Katalog
        Prop.Basket=>Select("Modell","Behälter","Korb").Id,  // ↳ Der Weidenkorb kommt ebenfalls aus dem Katalog
        _=>throw new ArgumentOutOfRangeException(nameof(prop))  // ↳ Unbekannte Werte brechen ab, statt ein falsches Modell zu laden
    };  // ↳ Ende von ModelName
    internal sealed record Part(ArrayMesh Mesh,Transform3D Local);  // ↳ Definiert den Datensatz Part
    internal sealed record Assembly(Part[] Parts,Aabb Bounds);  // ↳ Definiert den Datensatz Assembly
    static readonly Dictionary<Prop,Assembly> propCache=[];  // ↳ Initialisiert propCache mit []
    static Shader? leaves,goods;  // ↳ Legt leaves, goods vom Typ Shader? an
    internal static Assembly Model(Prop prop){  // ↳ Definiert Model mit Rückgabetyp Assembly
        if(propCache.TryGetValue(prop,out var old))return old;  // ↳ Liefert old, falls propCache.TryGetValue(prop,out var old)
        var name=ModelName(prop);  // ↳ Initialisiert name mit ModelName(prop)
        string folder="res://Haven/"+name+"/";  // ↳ Initialisiert folder mit "res://Haven/"+name+"/"
        var scene=GD.Load<PackedScene>(folder+name+".gltf");  // ↳ Initialisiert scene mit GD.Load<PackedScene>(folder+name+".gltf")
        var root=scene.Instantiate();  // ↳ Initialisiert root mit scene.Instantiate()
        var shader=prop==Prop.Fern?(leaves??=new Shader{Code="#define FROND\n"+ObjectCode}):  // ↳ Initialisiert shader mit je nach prop==Prop.Fern entweder (leaves??=new… oder (goods??=new…
            (goods??=new Shader{Code=ObjectCode});  // ↳ Ergänzt den Wert für shader
        var coat=new ShaderMaterial{Shader=shader,ResourceName=name};  // ↳ Initialisiert coat mit ein neues Objekt vom Typ ShaderMaterial
        foreach(string role in new[]{"diff","nor_gl","arm"})  // ↳ Verarbeitet jedes role aus new[]{"diff","nor_gl","arm"}
            coat.SetShaderParameter(role,GD.Load<Texture2D>($"{folder}textures/{name}_{role}_1k.jpg"));  // ↳ Ruft coat.SetShaderParameter auf
        coat.SetShaderParameter("metal",prop is not (Prop.Fern or Prop.Pot));  // ↳ Ruft coat.SetShaderParameter auf
        if(prop==Prop.Fern){  // ↳ Führt den Zweig aus, wenn prop==Prop.Fern
            coat.SetShaderParameter("mask",GD.Load<Texture2D>(folder+"textures/fern_02_alpha_1k.jpg"));  // ↳ Ruft coat.SetShaderParameter auf
            WindField.Bind(coat);  // ↳ Ruft WindField.Bind mit coat auf
        }else SurfaceHistory.Bind(coat);  // ↳ Ende von Bedingung prop==Prop.Fern
        List<Part> parts=[];  // ↳ Initialisiert parts mit []
        Aabb bounds=default;  // ↳ Initialisiert bounds mit default
        void Visit(Node node,Transform3D pose){  // ↳ Definiert die lokale Funktion Visit
            if(node is Node3D body)pose*=body.Transform;  // ↳ Multipliziert pose mit body.Transform, falls node is Node3D body
            if(node is MeshInstance3D shape&&shape.Mesh is ArrayMesh mesh){  // ↳ Führt den Zweig aus, wenn node is MeshInstance3D shape&&shape.Mesh…
                var extent=pose*mesh.GetAabb();  // ↳ Initialisiert extent mit pose*mesh.GetAabb()
                bounds=parts.Count==0?extent:bounds.Merge(extent);  // ↳ Setzt bounds auf je nach parts.Count==0 entweder extent oder bounds.Merge…
                for(int s=0;s<mesh.GetSurfaceCount();s++)mesh.SurfaceSetMaterial(s,coat);  // ↳ Wiederholt den Schritt, solange s<mesh.GetSurfaceCount()
                parts.Add(new(mesh,pose));  // ↳ Ergänzt new(mesh,pose) in parts
            }  // ↳ Ende von Bedingung node is MeshInstance3D…
            foreach(var child in node.GetChildren())Visit(child,pose);  // ↳ Verarbeitet jedes child aus node.GetChildren()
        }  // ↳ Ende von Visit
        try{Visit(root,Transform3D.Identity);}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        finally{root.Free();}  // ↳ Führt die Abschlussarbeiten auch im Fehlerfall aus
        if(parts.Count==0)throw new System.IO.InvalidDataException("Leeres Modell "+name);  // ↳ Bricht mit new System.IO.InvalidDataException("Leeres… ab, falls parts.Count==0
        return propCache[prop]=new(parts.ToArray(),bounds);  // ↳ Liefert propCache[prop]=new(parts.ToArray(),bounds…
    }  // ↳ Ende von Model

    internal static void Place(Node3D owner,Prop prop,Vector3 socket,float turn=0){  // ↳ Definiert die Aktion Place
        var model=Model(prop);  // ↳ Initialisiert model mit Model(prop)
        var pivot=model.Bounds.GetCenter();  // ↳ Initialisiert pivot mit model.Bounds.GetCenter()
        if(prop==Prop.Hose)pivot.Z=model.Bounds.Position.Z;  // ↳ Setzt pivot.Z auf model.Bounds.Position.Z, falls prop==Prop.Hose
        else pivot.Y=model.Bounds.Position.Y;  // ↳ Führt den Alternativzweig aus
        var basis=new Basis(Vector3.Up,turn);  // ↳ Initialisiert basis mit ein neues Objekt vom Typ Basis
        var pose=new Transform3D(basis,socket-basis*pivot);  // ↳ Initialisiert pose mit ein neues Objekt vom Typ Transform3D
        foreach(var part in model.Parts)  // ↳ Verarbeitet jedes part aus model.Parts
            owner.AddChild(new MeshInstance3D{  // ↳ Hängt new MeshInstance3D{ Name… in den Szenenbaum ein
                Name=ModelName(prop),Mesh=part.Mesh,Transform=pose*part.Local,  // ↳ Setzt Name auf ModelName(prop)
                VisibilityRangeEnd=prop is Prop.Crate or Prop.Barrel?49:29,  // ↳ Setzt VisibilityRangeEnd auf je nach prop is Prop.Crate or… entweder 49 oder 29
                VisibilityRangeEndMargin=2  // ↳ Setzt VisibilityRangeEndMargin auf 2
            });  // ↳ Ende von Anfangswerte
    }  // ↳ Ende von Place

    // Gießkanne und Holzeimer stehen rechts neben der Tür der eigenen Hütte, der Weidenkorb links.
    // Stufe, Vordach, Blumenkästen, Blumentopf, Kletterpflanze und Zugang bleiben frei, alle Teile bleiben in der Grundfläche.
    internal static void Doorstep(Node3D house,float front){  // ↳ front ist die Lage der Vorderwand im Hausmodell
        Place(house,Prop.Can,new(1.12f,-.005f,front+.35f),-.4f);  // ↳ Die Kanne steht neben der Stufe, ihre Tülle zeigt schräg nach vorn zur Tür
        Place(house,Prop.Bucket,new(1.62f,-.005f,front+.31f),.7f);  // ↳ Der Eimer steht unter dem Blumenkasten, der Henkel endet tiefer als dessen Boden
        Place(house,Prop.Basket,new(-1.28f,-.005f,front+.3f),.35f);  // ↳ Der Korb steht links zwischen Stufe und Blumentopf, leicht zur Tür gedreht
    }  // ↳ Ende von Doorstep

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
        """;  // ↳ Ergänzt das Feld ObjectCode
}  // ↳ Ende von Haven

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        // Keep the glazed cultivars and tree tubs. The open terracotta planter
        // is part of the same mesh and footprint as its simulated plant.
        void Pottery(float radius,float rim){  // ↳ Definiert die Aktion Pottery
            var pot=Haven.Model(Haven.Prop.Pot);  // ↳ Initialisiert pot mit Haven.Model(Haven.Prop.Pot)
            var mesh=pot.Parts.Single().Mesh;  // ↳ Initialisiert mesh mit pot.Parts.Single().Mesh
            using var arrays=mesh.SurfaceGetArrays(0);  // ↳ Initialisiert arrays mit mesh.SurfaceGetArrays(0)
            var points=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Initialisiert points mit arrays[(int)Mesh.ArrayType.Vertex]…
            var normals=arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();  // ↳ Initialisiert normals mit arrays[(int)Mesh.ArrayType.Normal]…
            var uv=arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array();  // ↳ Initialisiert uv mit arrays[(int)Mesh.ArrayType.TexUV]…
            var box=pot.Bounds;  // ↳ Initialisiert box mit pot.Bounds
            var centre=box.GetCenter();centre.Y=box.Position.Y;  // ↳ Initialisiert centre mit box.GetCenter()
            float width=radius*2/Math.Max(box.Size.X,box.Size.Z);  // ↳ Initialisiert width mit radius*2/Math.Max(box.Size.X,box.Size.Z)
            var scale=new Vector3(width,rim/box.Size.Y,width);  // ↳ Initialisiert scale mit ein neues Objekt vom Typ Vector3
            var clay=new Batch();  // ↳ Initialisiert clay mit ein neues Objekt vom Typ Batch
            for(int i=0;i<points.Length;i++)  // ↳ Wiederholt den Schritt, solange i<points.Length
                clay.Add((points[i]-centre)*scale,(normals[i]/scale).Normalized(),uv[i],Colors.White);  // ↳ Ergänzt (points[i]-centre)*scale in clay
            clay.indices.AddRange(arrays[(int)Mesh.ArrayType.Index].AsInt32Array());  // ↳ Ruft clay.indices.AddRange auf
            surfaces.Add(Coat.Terracotta,clay);  // ↳ Ergänzt Coat.Terracotta in surfaces
            Turn(Y*(rim*.84f),Y*(rim*.925f),radius*.81f,radius*.851f,new("5f402a"),Coat.Mineral,18);  // ↳ Ruft Turn auf
        }  // ↳ Ende von Pottery
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
