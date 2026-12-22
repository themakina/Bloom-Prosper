using Godot;  // ↳ Importiert Godot
using System;  // ↳ Importiert System
using System.Linq;  // ↳ Filtert nur die sichtbaren Geometrien unter der Baumwurzel.
using System.Collections.Generic;  // ↳ Importiert System.Collections.Generic
using V = Godot.Vector3;  // ↳ Verwendet V als Kürzel für Godot.Vector3
using static System.MathF;  // ↳ Importiert System.MathF

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>Visualisation only. The farm supplies the living tree and the count of saleable fruit.</summary>
public static partial class OrchardTree  // ↳ Definiert die Klasse OrchardTree
{  // ↳ Beginn von OrchardTree
    static readonly V Up=V.Up;  // ↳ Initialisiert Up mit V.Up
    const float Golden=2.39996323f;  // ↳ Initialisiert Golden mit 2.39996323f
    static V Radial(float a)=>new(Cos(a),0,Sin(a));  // ↳ Radial liefert eine neue Instanz mit (Cos(a),0,Sin(a))
    static Color Light(Color c,float k,float wind=0)=>new(c.R*k,c.G*k,c.B*k,wind);  // ↳ Light liefert eine neue Instanz mit (c.R*k,c.G*k,c.B*k,wind)
    static readonly Dictionary<(int kind,bool wild),Tree> Models=[];  // ↳ Initialisiert Models mit []
    static readonly Dictionary<(int season,int rings,int fruit),ShaderMaterial> Materials=[];  // ↳ Initialisiert Materials mit []
    static readonly Dictionary<string,ArrayMesh> skins=[];  // ↳ Initialisiert skins mit []
    sealed record Tree(ArrayMesh Wood, ArrayMesh Leaves, ArrayMesh Bloom, ArrayMesh Cut, V[] Stems);  // ↳ Definiert den Datensatz Tree

    public static Node3D Model(int variant,int age,int apples,int season,bool wild)=>Model(variant,age,apples,season,wild,null);  // ↳ Model liefert Model(variant,age,apples,season,wild,null)
    public static Node3D Model(int variant,int age,int apples,int season,bool wild,OrchardSpec? orchard,int rings=0,int cut=-1,int ground=0,int rotten=0)  // ↳ Mit Fallobst am Boden (BP-034.13).
    {  // ↳ Beginn von Model
        int kind=(variant%5+5)%5;  // ↳ Initialisiert kind mit (variant%5+5)%5
        int stage=Math.Clamp(age,0,3);  // ↳ Initialisiert stage mit den begrenzten Wert aus (age,0,3)
        int count=Math.Clamp(apples,0,FruitTree.Spurs);  // ↳ Die Krone hat einen Ansatz pro tragendem Zweig.
        season=Math.Clamp(season,0,3);  // ↳ Setzt season auf den begrenzten Wert aus (season,0,3)
        if(!Models.TryGetValue((kind,wild),out var tree))  // ↳ Setzt Models[(kind,wild)] auf tree=new Nursery(kind,wild).Grow(), falls !Models.TryGetValue((kind,wild),out var…
            Models[(kind,wild)]=tree=new Nursery(kind,wild).Grow();  // ↳ Setzt Models[(kind,wild)] auf tree=new Nursery(kind,wild).Grow()
        var result=new Node3D { Name=wild?"Laubbaum":"Apfelbaum" };  // ↳ Initialisiert result mit ein neues Objekt vom Typ Node3D
        // Young trees are narrow while growing towards the light.
        float spread=stage switch{0=>.154f,1=>.365f,2=>.68f,_=>1};  // ↳ Initialisiert spread mit den passenden Fall für stage
        float height=stage switch{0=>.258f,1=>.49f,2=>.74f,_=>1};  // ↳ Initialisiert height mit den passenden Fall für stage
        spread*=(float)(orchard?.Crown??1);  // ↳ Multipliziert spread mit (float)(orchard?.Crown??1)
        bool healing=cut is >=0 and <6;  // ↳ Initialisiert healing mit cut is >=0 and <6
        float renewal=healing?cut/6f:1;  // ↳ Initialisiert renewal mit je nach healing entweder cut/6f oder 1
        spread*=.71f+.29f*renewal;  // ↳ Multipliziert spread mit .71f+.29f*renewal
        height*=.78f+.22f*renewal;  // ↳ Multipliziert height mit .78f+.22f*renewal
        var shape=new V(spread,height,spread);  // ↳ Initialisiert shape mit ein neues Objekt vom Typ V
        void Surface(string name,ArrayMesh mesh,int tint) => result.AddChild(new MeshInstance3D {  // ↳ Definiert die lokale Funktion Surface
            Name=name, Mesh=mesh, MaterialOverride=Material(tint,tint==-1?rings:0,count), Scale=shape, ExtraCullMargin=.13f  // ↳ Setzt Name auf name
        });  // ↳ Ende von Anfangswerte
        Surface("Äste",tree.Wood,-1);  // ↳ Ruft Surface auf
        if(healing)Surface("Schnittstellen",tree.Cut,-4);  // ↳ Ruft Surface auf, falls healing
        if(season!=3) Surface("Laub",tree.Leaves,season);  // ↳ Ruft Surface auf, falls season!=3
        if(season==0 && !wild && stage>=2 && count==0) Surface("Blüte",tree.Bloom,-2);  // ↳ Ruft Surface auf, falls season==0 && !wild && stage>=2 && count=…
        if(count>0) {  // ↳ Führt den Zweig aus, wenn count>0
            string hue=orchard?.Color??"c01c19";  // ↳ Initialisiert hue mit orchard?.Color oder ersatzweise "c01c19"
            var apple=HangingFruit(orchard?.Fruit??"apple",hue);  // ↳ Die Sorte bestimmt die Fruchtform auch bei gleicher Schalenfarbe.
            // The compatibility renderer packs instance colour and custom
            // data together. Without a colour of its own the fruit turns black.
            var bunch=new MultiMesh {  // ↳ Initialisiert bunch mit ein neues Objekt vom Typ MultiMesh
                TransformFormat=MultiMesh.TransformFormatEnum.Transform3D, Mesh=apple, UseColors=true, UseCustomData=true, InstanceCount=count  // ↳ Setzt TransformFormat auf MultiMesh.TransformFormatEnum.Transform3D
            };  // ↳ Ende von Anfangswerte
            for(int i=0;i<count;i++){  // ↳ Wiederholt den Schritt, solange i<count
                var stem=Socket(kind,i,shape,wild);  // ↳ Initialisiert stem mit Socket(kind,i,shape,wild)
                bunch.SetInstanceTransform(i,stem);  // ↳ Ruft bunch.SetInstanceTransform auf
                bunch.SetInstanceColor(i,Colors.White);  // ↳ Ruft bunch.SetInstanceColor auf
                // Height and distance from the trunk of the bough that carries the fruit.
                bunch.SetInstanceCustomData(i,new(stem.Origin.Y/8,Wind.Noise(91,i,kind),  // ↳ Ruft bunch.SetInstanceCustomData auf
                    Sqrt(stem.Origin.X*stem.Origin.X+stem.Origin.Z*stem.Origin.Z)/8,(i+1)/8f));  // ↳ Übergibt Sqrt(stem.Origin.X*stem.Origin.X+stem…
            }  // ↳ Ende von Zählschleife
            result.AddChild(new MultiMeshInstance3D {  // ↳ Hängt new MultiMeshInstance3D { Name… in den Szenenbaum ein
                Name="Äpfel", Multimesh=bunch, MaterialOverride=Material(-3,0,count), ExtraCullMargin=.13f  // ↳ Setzt Name auf "Äpfel"
            });  // ↳ Ende von Anfangswerte
        }  // ↳ Ende von Bedingung count>0
        if(ground>0&&!wild)Windfall(result,kind,spread,ground,rotten,orchard?.Color??"c01c19");  // ↳ Liegendes Obst unter der Krone.
        return result;  // ↳ Liefert result
    }  // ↳ Ende von Model

    // Fallobst unter der Krone (BP-034.13): höchstens zwölf liegende Früchte, gesunde in der Farbe der Sorte, faule
    // braun. Die Lage folgt fest aus Baumform und Nummer. Liegendes Obst schwingt nicht im Wind und bekommt deshalb
    // ein einfaches Material mit den Farben des Fruchtnetzes statt des Kronenshaders.
    static StandardMaterial3D? groundSkin;  // ↳ Gemeinsam für alle Bäume.
    internal const int GroundShown=12;  // ↳ Mehr Früchte zeigt das Bild nicht, die Zahl steht im Standortfenster.
    static void Windfall(Node3D result,int kind,float spread,int ground,int rotten,string hue)  // ↳ Hängt bis zu zwei Gruppen an den Baum.
    {  // ↳ Beginn von Windfall
        groundSkin??=new StandardMaterial3D{VertexColorUseAsAlbedo=true,Roughness=.52f};  // ↳ Farbe aus dem Fruchtnetz, matt glänzend.
        int lying=Math.Min(ground,GroundShown),bad=Math.Min(rotten,lying);  // ↳ Faule Früchte zählen zu den liegenden.
        foreach(var (name,count,first,skin,glow) in new[]{("Fallobst",lying-bad,0,hue,(string?)null),("Faules Fallobst",bad,lying-bad,"4a2f1c","6e4a26")}){  // ↳ Gesunde zuerst, dann faule.
            if(count==0)continue;  // ↳ Keine leere Gruppe.
            if(!skins.TryGetValue(skin,out var mesh))skins.Add(skin,mesh=Fruit(skin,glow));  // ↳ Fruchtnetz je Farbe einmal.
            var pile=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,Mesh=mesh,UseColors=true,InstanceCount=count};  // ↳ Eine Zeichnung je Gruppe.
            for(int i=0;i<count;i++){  // ↳ Jede liegende Frucht.
                int n=first+i;float angle=n*Golden+1.3f*Wind.Noise(613,kind,n),reach=(.45f+1.35f*Wind.Noise(617,kind,n))*Math.Max(spread,.3f);  // ↳ Unter der Krone verteilt.
                var turn=new Basis(Up,angle*2.3f)*new Basis(V.Right,.35f+.5f*Wind.Noise(619,kind,n));  // ↳ Gedreht und leicht gekippt.
                pile.SetInstanceTransform(i,new(turn,new V(Cos(angle)*reach,.19f,Sin(angle)*reach)));  // ↳ Der Fruchtboden liegt auf der Erde.
                pile.SetInstanceColor(i,Colors.White);  // ↳ Die Farbe kommt aus dem Netz.
            }  // ↳ Ende von Zählschleife
            result.AddChild(new MultiMeshInstance3D{Name=name,Multimesh=pile,MaterialOverride=groundSkin});  // ↳ Hängt die Gruppe an den Baum.
        }  // ↳ Ende von Schleife über beide Gruppen
    }  // ↳ Ende von Windfall

    internal static Transform3D Socket(int kind,int i,V shape,bool wild=false)  // ↳ Definiert Socket mit Rückgabetyp Transform3D
    {  // ↳ Beginn von Socket
        float size=.88f+.19f*Wind.Noise(557,kind,i);  // ↳ Initialisiert size mit .88f+.19f*Wind.Noise(557,kind,i)
        return new(new Basis(Up,i*Golden).Scaled(V.One*size),Models[(kind,wild)].Stems[i]*shape);  // ↳ Liefert eine neue Instanz mit (new Basis(Up,i*Golden).Scaled(V.One*size)…
    }  // ↳ Ende von Socket

    static Vector4 air=new(.48f,0,0,0);  // ↳ Initialisiert air mit eine neue Instanz mit (.48f,0,0,0)
    static Shader? canopyShader;  // ↳ Legt canopyShader vom Typ Shader? an
    internal static void Breeze(Vector4 next)  // ↳ Definiert die Aktion Breeze
    {  // ↳ Beginn von Breeze
        air=next;  // ↳ Setzt air auf next
        foreach(var style in Materials.Values)style.SetShaderParameter("air",air);  // ↳ Verarbeitet jedes style aus Materials.Values
    }  // ↳ Ende von Breeze

    internal static void BendBranches(Node3D model,FruitTree tree){  // ↳ Gemeinsame Kronennetze und Lacke bleiben bei verschiedenen Lastverläufen unverändert.
        V Group(int i)=>new V(tree.ResidualBendMm(i),tree.ResidualBendMm(i+1),tree.ResidualBendMm(i+2))*.001f;  // ↳ Drei Millimeterangaben in Weltmeter umrechnen.
        V lower=Group(0),upper=Group(3);  // ↳ Dieselbe Reihenfolge für Zweige und zugehörige Früchte.
        foreach(var part in model.GetChildren().OfType<GeometryInstance3D>()){  // ↳ Kein Austausch von Netzen oder Material je Ast.
            part.SetInstanceShaderParameter("lower_bend",lower);  // ↳ Gilt nur für diesen Baum.
            part.SetInstanceShaderParameter("upper_bend",upper);  // ↳ Stiel, Blätter und Zweige erhalten dieselbe Vorgeschichte.
        }  // ↳ Ende der Kronenteile.
    }  // ↳ Ende der örtlichen Verformung.

    static ShaderMaterial Material(int season,int rings,int fruit)  // ↳ Definiert Material mit Rückgabetyp ShaderMaterial
    {  // ↳ Beginn von Material
        if(Materials.TryGetValue((season,rings,fruit),out var material))return material;  // ↳ Liefert material, falls Materials.TryGetValue((season,rings…
        material=new ShaderMaterial { Shader=canopyShader??=new Shader {  // ↳ Setzt material auf ein neues Objekt vom Typ ShaderMaterial
            Code=Canopy.Replace("render_mode cull_disabled, diffuse_burley;","render_mode cull_disabled, diffuse_burley;\n"+Elasticity()) } };  // ↳ Setzt Code auf Canopy.Replace("render_mode cull_disabled,…
        WindField.Bind(material);  // ↳ Ruft WindField.Bind mit material auf
        TreeFinish.Bind(material);  // ↳ Ruft TreeFinish.Bind mit material auf
        LeafPrint.Bind(material);  // ↳ Ruft LeafPrint.Bind mit material auf
        material.SetShaderParameter("vascular",Venation.Atlas());  // ↳ Ruft material.SetShaderParameter auf
        material.SetShaderParameter("girth",Math.Clamp(rings,0,14)*.029f);  // ↳ Ruft material.SetShaderParameter auf
        material.SetShaderParameter("fruit_count",fruit);  // ↳ Die Reihenfolge der Fruchtansätze ist fest.
        material.SetShaderParameter("load_bend",FruitTree.FreshBendMm*.001f);  // ↳ Ruft material.SetShaderParameter auf
        material.SetShaderParameter("season",season);  // ↳ Ruft material.SetShaderParameter auf
        material.SetShaderParameter("air",air);  // ↳ Ruft material.SetShaderParameter auf
        Materials[(season,rings,fruit)]=material;  // ↳ Setzt Materials[(season,rings,fruit)… auf material
        return material;  // ↳ Liefert material
    }  // ↳ Ende von Material

    // One wood, three bodies: the trunk barely gives and swings slowly, a
    // bough gives more towards its end and swings faster, a leaf follows at
    // once. All from the same table that describes the crops in the beds.
    internal static (float Trunk,float Bough,float Leaf,float TrunkPeriod,float TrunkSettle,float BoughPeriod,float Ring,float Spring) Limbs()  // ↳ Definiert Limbs mit Rückgabetyp (float Trunk,float Bough,float Leaf,float…
    {  // ↳ Beginn von Limbs
        var wood=PlantMechanics.Of("apple");  // ↳ Initialisiert wood mit PlantMechanics.Of("apple")
        return (.18f*(1-wood.Stem),1.2f*(1-wood.Stem),.0717f*(.4f+wood.Leaf),wood.Period,wood.Settle,  // ↳ Liefert (.18f*(1-wood.Stem),1.2f*(1-wood.Stem),…
            .45f*wood.Period,.6f+2.6f*wood.Spring,wood.Spring);  // ↳ Übergibt .45f*wood.Period
    }  // ↳ Ende von Limbs
    static string Elasticity()  // ↳ Definiert Elasticity mit Rückgabetyp string
    {  // ↳ Beginn von Elasticity
        var limbs=Limbs();  // ↳ Initialisiert limbs mit Limbs()
        static string N(float v)=>v.ToString("0.0#####",System.Globalization.CultureInfo.InvariantCulture);  // ↳ Definiert die lokale Funktion N
        return $"const float trunk_give={N(limbs.Trunk)};\nconst float bough_give={N(limbs.Bough)};\n"+  // ↳ Liefert $"const float trunk_give={N(limbs.Trunk…
            $"const float leaf_give={N(limbs.Leaf)};\nconst float trunk_period={N(limbs.TrunkPeriod)};\n"+  // ↳ Vervollständigt den Rückgabewert von Elasticity
            $"const float trunk_settle={N(limbs.TrunkSettle)};\nconst float bough_period={N(limbs.BoughPeriod)};\n"+  // ↳ Vervollständigt den Rückgabewert von Elasticity
            $"const float bough_ring={N(limbs.Ring)};\nconst float wood_spring={N(limbs.Spring)};\n";  // ↳ Vervollständigt den Rückgabewert von Elasticity
    }  // ↳ Ende von Elasticity

    const string Canopy="""
        shader_type spatial;
        render_mode cull_disabled, diffuse_burley;
        """+WindField.Code+"\n"+TreeFinish.Code+"\n"+FruitFinish.Water+"\n"+LeafPrint.Code+"""
        uniform sampler2D vascular : filter_linear_mipmap_anisotropic, repeat_disable;
        varying vec3 local_axis;
        uniform float girth;
        uniform float load_bend;
        uniform int fruit_count;
        instance uniform vec3 lower_bend = vec3(0.);
        instance uniform vec3 upper_bend = vec3(0.);
        uniform int season;
        uniform vec4 air;
        // Zweige des Bildrahmens hängen an der Kamera: kein Ausdünnen vor dem Auge, feste Blühzeit.
        uniform bool frame;
        varying float coverage;
        varying float leaf_u;
        varying vec3 local;
        void vertex(){
            local_axis=NORMAL;
            if(season==-1)VERTEX+=NORMAL*girth*UV.x;
            local=VERTEX;
            vec3 tree=MODEL_MATRIX[3].xyz;
            vec3 world=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
            bool pendant=season==-3;
            vec3 joint=pendant?tree:world;
            float level=pendant?INSTANCE_CUSTOM.r*8.:max(0.,world.y-tree.y);
            vec4 zone=surroundings(joint.xz);
            // Der Rahmen wandert mit der Kamera. Ein fester Wurzelpunkt verhindert Flackern von Austrieb und Herbstfarbe.
            vec3 phase=phenology(frame?vec2(.41,.67):tree.xz);
            leaf_u=COLOR.a;
            float anchor=clamp(level*.024,0.,.23);
            float free_end=season==-1||pendant?anchor:mix(anchor,.89,leaf_u*leaf_u);
            float turn=sin(3.35*bp_wind.w+joint.z*1.7+joint.y*4.2);
            // Trunk, boughs and leaves answer the same gust in their own
            // time. The trunk swings back slowly once the crest has passed.
            vec2 heading;
            vec3 gust;
            vec2 sway=breeze_front(joint,.54,zone.r,heading,gust);
            vec2 stem=(sway-heading*rebound(gust,trunk_period,trunk_settle)*wood_spring*gust.x*.34)*level*trunk_give;
            // A bough gives more the further it reaches from the trunk. It
            // answers a little earlier and springs back up and down faster.
            float limb=smoothstep(.35,2.4,pendant?INSTANCE_CUSTOM.b*8.:length(world.xz-tree.xz));
            limb*=limb*bough_give;
            float own=bough_period*(1.+.1*sin(dot(joint.xz,vec2(.9,.7))+joint.y*.6));
            float spring_back=rebound(vec3(gust.x,mod(gust.y+.23,gust.z),gust.z),own,own*bough_ring)*wood_spring*gust.x;
            vec2 branch=breeze(joint,.43-.33*free_end,zone.r);
            vec2 move=stem+(sway*.6-heading*spring_back*.5)*limb+branch*free_end*leaf_give;
            // Free leaf ends also tremble across the air.
            move+=vec2(-heading.y,heading.x)*turn*free_end*free_end*.011*length(branch);
            move+=vec2(.121,.081)*zone.g*free_end*(1.-smoothstep(.97,2.38,level));
            float fall=free_end*free_end*(turn*.013*length(branch)-.039*air.y-.168*air.w);
            fall+=limb*.6*spring_back;
            // UV2 verknüpft jeden Punkt mit dem Zweig und seinem Hebel.
            // Die vierte Komponente von INSTANCE_CUSTOM verbindet die Frucht mit diesem Zweig.
            int spur=int(round(pendant?INSTANCE_CUSTOM.a*8.:UV2.x))-1;
            if(spur>=0&&spur<6){
                float memory=spur<3?lower_bend[spur]:upper_bend[spur-3];
                float weight=spur<fruit_count?load_bend:0.;
                fall-=(weight+memory)*(pendant?1.:UV2.y);
            }
            if(pendant){
                vec2 swing=branch*.134+vec2(.042,-.033)*sin(4.61*bp_wind.w+19.*INSTANCE_CUSTOM.g);
                float lever=max(0.,-local.y);
                move+=swing*lever;
                fall+=lever*dot(swing,swing)*.5;
                COLOR.rgb*=vec3(1.,.91+.18*INSTANCE_CUSTOM.g,.99);
            }
            // Fruit and branch use different bases. Apply the same motion in
            // world metres at their join, including on a young or pruned tree.
            vec3 scale2=vec3(dot(MODEL_MATRIX[0].xyz,MODEL_MATRIX[0].xyz),
                dot(MODEL_MATRIX[1].xyz,MODEL_MATRIX[1].xyz),dot(MODEL_MATRIX[2].xyz,MODEL_MATRIX[2].xyz));
            VERTEX+=transpose(mat3(MODEL_MATRIX))*vec3(move.x,fall,move.y)/max(scale2,vec3(.001));
            // Fade only obstacles between the eye and the ground target. A tree
            // under inspection remains visible. No per-tree per-frame scripts.
            vec3 eye=MAIN_CAM_INV_VIEW_MATRIX[3].xyz;
            vec3 forward=-MAIN_CAM_INV_VIEW_MATRIX[2].xyz;
            float focus=bp_focus.w;
            float selected=distance(bp_focus.xz,tree.xz);
            vec3 offset=world-eye;
            float depth=max(dot(forward,offset),0.);
            float target_gap=focus-depth;
            float sight=length(offset-depth*forward);
            float gate=smoothstep(1.7,2.4,selected)*smoothstep(1.,2.,target_gap);
            float hide=gate*(1.-smoothstep(.41+.022*depth,.56+.026*depth,sight));
            // A close branch should frame a distant work site. Measure
            // its apparent extent in the camera, so zooming or using a
            // wider screen does not push a twig across the active bed.
            // Keep its real silhouette in orthographic shadow passes.
            if(PROJECTION_MATRIX[3].w<.5&&gate>.001&&depth>.001){
                vec2 local_eye=abs(vec2(dot(offset,MAIN_CAM_INV_VIEW_MATRIX[0].xyz),
                                         dot(offset,MAIN_CAM_INV_VIEW_MATRIX[1].xyz)));
                vec2 screen=local_eye*abs(vec2(PROJECTION_MATRIX[0][0],PROJECTION_MATRIX[1][1]))/depth;
                float edge=length(screen*vec2(.987,.871));
                float near_eye=1.-smoothstep(.2,.48,depth/max(focus,.1));
                float clear=1.-smoothstep(.905,1.07,edge);
                hide=max(hide,gate*near_eye*clear);
            }
            // Der Rahmen liegt bewusst am Bildrand und bleibt dort vollständig, ohne Rasterlücken.
            coverage=frame?1.:min(1.-hide,smoothstep(.57,1.43,length(offset)));
            if(season>=0){
                float leaf_age=fract(UV.x*13.17);
                float light=smoothstep(.31,2.77,length(local.xz)+.26*local.y);
                // Ein Rahmenzweig hängt am sonnigen Rand einer Krone: volles Außenlicht und die Helligkeit oberer Blätter.
                if(frame){light=1.;COLOR.rgb*=1.12;}
                COLOR.rgb*=mix(vec3(.48,.53,.49),vec3(1.04,1.08,.97),light);
                COLOR.rgb*=vec3(.78+.18*leaf_age,.89+.12*leaf_age,.91+.19*leaf_age);
                NORMAL.xz+=.057*(move+branch*.38)*leaf_u;
                NORMAL=normalize(NORMAL);
                // Shed whole leaves and clear foliage by twig, not by
                // alternating pixels in the middle of the sight line.
                coverage=smoothstep(.86*leaf_age,.14+.86*leaf_age,coverage);
                coverage*=smoothstep(leaf_age*.91,.09+leaf_age*.91,phase.x);
            }
            if(season==-2)coverage*=phase.z;
            if(season==0) COLOR.rgb*=vec3(1.17,1.13,1.08);
            if(season==2){
                vec3 rust=mix(vec3(.71,.22,.075),vec3(.92,.66,.145),clamp(.19+UV.x*.84,0.,1.));
                COLOR.rgb=mix(COLOR.rgb,rust*clamp(COLOR.g*1.65,.43,1.),phase.y);
            }
            COLOR.rgb*=season<0 && UV.y>1.5 ? .96 : .81;
            if(!OUTPUT_IS_SRGB) COLOR.rgb=pow(COLOR.rgb,vec3(2.2));
        }
        void fragment(){
            if(coverage<.999 && coverage<=fract(52.982*fract(dot(floor(FRAGCOORD.xy),vec2(.06711,.00584))))) discard;
            if(!FRONT_FACING) NORMAL=-NORMAL;
            vec3 ink=COLOR.rgb;
            bool fruit=season<0 && UV.y>1.5;
            float rough=fruit?.39:season<0?.84:.77;
            if(season==-1){
                vec3 grain=bark(local,normalize(local_axis),VERTEX,NORMAL,rough);
                ink*=OUTPUT_IS_SRGB?grain:grain*grain;
            }
            if(season>=0) {
                float closeup=detail_weight(length(VERTEX));
                float rim=abs(UV.y);
                vec2 leaf=vec2(.5+UV.y*.486,.013+.974*leaf_u);
                float key=floor(fract(UV.x*17.159)*4.);
                vec2 sheet=vec2(mod(key,2.),floor(.5*key));
                vec4 v=texture(vascular,(sheet+leaf)*.5);
                float teeth=.042+.035*sin(leaf_u*113.+UV.y*5.+key);
                if(rim>1.-teeth*closeup*(1.-smoothstep(.04,.19,fwidth(rim))))discard;
                float vein=max(.44*pow(max(1.-rim,0.),9.),v.r)*closeup;
                NORMAL=surface_normal(VERTEX,NORMAL,leaf,v.gb*2.-1.,(FRONT_FACING?.58:-.58)*closeup);
                float wax=0.,thickness=0.;
                if(closeup>.003)
                    leaf_tissue(vec2(UV.y,leaf_u),key,VERTEX,FRONT_FACING?1.:-1.,closeup,NORMAL,ink,wax,thickness);
                float sky=clamp(dot(NORMAL,VIEW_MATRIX[1].xyz),0.,1.);
                float sun=max(0.,dot(-NORMAL,mat3(VIEW_MATRIX)*bp_light.xyz))*bp_light.w;
                ink*=.81+.16*sky+.17*sun+.29*vein+closeup*(v.a-.5)*.24;
                // With back lighting, the edges and the thin mesophyll
                // transmit more light than the midrib. Flash is strongest
                // at the wet, rolled edge and varies with the actual eye.
                float thin=(1.-.6*vein)*(1.-.41*thickness);
                float cuticle=smoothstep(.31,.97,rim)*closeup;
                float outdoor=bp_light.w*(1.-.93*bp_weather.w);
                vec3 sheen=mat3(INV_VIEW_MATRIX)*reflect(-VIEW,NORMAL);
                float glint=pow(max(0.,dot(sheen,bp_light.xyz)),46.);
                float trace=pow(1.-clamp(abs(dot(NORMAL,VIEW)),0.,1.),3.);
                vec3 sap=ink*vec3(1.48,1.27,.68)*thin*(.24*sun+.17*trace);
                vec3 flash=vec3(1.,.876,.52)*((.123+.32*air.y)*glint+.096*cuticle*sun);
                EMISSION=(sap+(OUTPUT_IS_SRGB?flash:flash*flash))*outdoor;
                BACKLIGHT=ink*vec3(1.18,1.07,.69)*(.31+.51*sun)*thin;
                ink+=ink*.228*pow(1.-clamp(abs(dot(VIEW,NORMAL)),0.,1.),3.);
                rough=.614+.117*v.r+.57*wax;
            }
            if(fruit&&length(VERTEX)<10.){
                float spots=sin(local.x*821.+local.z*603.)*cos(local.y*953.-local.z*517.);
                float stripe=sin(93.*local.x+87.*local.z+sin(local.y*65.));
                float stem_end=smoothstep(-.129,-.045,local.y);
                ink=mix(ink,vec3(.74,.52,.179),.14*stem_end+.21*smoothstep(.89,.993,spots));
                ink*=1.+.039*stripe;
            }
            float moisture=dew_amount();
            if((fruit||season>=0)&&moisture>.015&&length(VERTEX)<8.)
                ink+=dew(local,moisture,NORMAL,VIEW,VIEW_MATRIX[1].xyz,rough)*(1.-smoothstep(4.,8.,length(VERTEX)));
            float frost=air.w*smoothstep(.72,.97,dot(NORMAL,VIEW_MATRIX[1].xyz));
            ALBEDO=mix(ink*(1.-air.y*.078),vec3(.82,.87,.94),frost*.84);
            ROUGHNESS=max(.13,rough-.16*moisture);
            SPECULAR=fruit?.39:(season<0?.12:.17);
        }
        """;  // ↳ Ergänzt das Feld Canopy

    // LOD changes only the index buffer. Leaves share their midribs and do not
    // require additional transparent cards, textures or separate scene nodes.
    sealed class Geometry  // ↳ Definiert die Klasse Geometry
    {  // ↳ Beginn von Geometry
        public readonly List<V> Vertices=[], Normals=[];  // ↳ Legt Vertices, Normals vom Typ List<V> an
        readonly List<Color> colors=[];  // ↳ Initialisiert colors mit []
        readonly List<(int First,int Last,int Spur,V Root,V Axis)> branches=[];  // ↳ Nur die sechs tragenden Abschnitte benötigen einen Hebel.
        public void Bearing(int first,int spur,V root,V stem){  // ↳ Ordnet alle gerade hinzugekommenen Teilflächen einem Fruchtansatz zu.
            if(first==Vertices.Count)return;  // ↳ Kein leeres Teilstück registrieren.
            var axis=(stem-root) with{Y=0};  // ↳ Waagerechter Hebel vom Ansatz bis zum Stiel.
            branches.Add((first,Vertices.Count,spur,root,axis/axis.LengthSquared()));  // ↳ Die Radialrichtung des Stiels hat immer positive Länge.
        }  // ↳ Ende der Zuordnung.
        readonly List<Vector2> uv=[];  // ↳ Initialisiert uv mit []
        readonly List<int> indices=[], far=[];  // ↳ Legt indices, far vom Typ List<int> an
        public int Add(V p,V n,Color c,float tint=0,float edge=0)  // ↳ Definiert Add mit Rückgabetyp int
        {  // ↳ Beginn von Add
            Vertices.Add(p); Normals.Add(n); colors.Add(c); uv.Add(new(tint,edge));  // ↳ Ergänzt p in Vertices
            return Vertices.Count-1;  // ↳ Liefert Vertices.Count-1
        }  // ↳ Ende von Add
        public void Face(int a,int b,int c,bool detail=false)  // ↳ Definiert die Aktion Face
        {  // ↳ Beginn von Face
            indices.Add(a); indices.Add(b); indices.Add(c);  // ↳ Ergänzt a in indices
            if(!detail) {far.Add(a);far.Add(b);far.Add(c);}  // ↳ Führt den Zweig aus, wenn !detail
        }  // ↳ Ende von Face
        public void Coarse(int a,int b,int c){far.Add(a);far.Add(b);far.Add(c);}  // ↳ Definiert die Aktion Coarse
        public void Quad(int a,int b,int c,int d){Face(a,b,c);Face(a,c,d);}  // ↳ Definiert die Aktion Quad
        public ArrayMesh Bake(V scale)  // ↳ Definiert Bake mit Rückgabetyp ArrayMesh
        {  // ↳ Beginn von Bake
            Vector2[]? bend=branches.Count==0?null:new Vector2[Vertices.Count];  // ↳ Waldbäume und Früchte benötigen keine weiteren Daten.
            foreach(var arm in branches){  // ↳ Stamm und übrige Zweige bleiben auf null.
                for(int i=arm.First;i<arm.Last;i++){  // ↳ Gleiche Gewichtung für jede Detailstufe.
                    float u=Math.Clamp((Vertices[i]-arm.Root).Dot(arm.Axis),0f,1f);  // ↳ Die Verjüngung beginnt am Abzweig.
                    bend![i]=new(arm.Spur+1,u*u*(3-2*u));  // ↳ Am Stamm ohne Knick, am Stiel volle Senkung.
                }  // ↳ Ende der Punkte am Zweig.
            }  // ↳ Ende der Fruchtzweige.
            for(int i=0;i<Vertices.Count;i++) {  // ↳ Wiederholt den Schritt, solange i<Vertices.Count
                Vertices[i]*=scale;  // ↳ Multipliziert Vertices[i] mit scale
                Normals[i]=(Normals[i]/scale).Normalized();  // ↳ Setzt Normals[i] auf (Normals[i]/scale).Normalized()
            }  // ↳ Ende von Zählschleife
            using var arrays=new Godot.Collections.Array();  // ↳ Initialisiert arrays mit ein neues Objekt vom Typ Godot.Collections.Array
            arrays.Resize((int)Mesh.ArrayType.Max);  // ↳ Ruft arrays.Resize auf
            arrays[(int)Mesh.ArrayType.Vertex]=Vertices.ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus Vertices
            arrays[(int)Mesh.ArrayType.Normal]=Normals.ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus Normals
            arrays[(int)Mesh.ArrayType.Color]=colors.ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus colors
            if(bend!=null)arrays[(int)Mesh.ArrayType.TexUV2]=bend;  // ↳ Kennung und Hebel bleiben in allen Indexstufen erhalten.
            arrays[(int)Mesh.ArrayType.TexUV]=uv.ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus uv
            arrays[(int)Mesh.ArrayType.Index]=indices.ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus indices
            var mesh=new ArrayMesh();  // ↳ Initialisiert mesh mit ein neues Objekt vom Typ ArrayMesh
            using var lods=new Godot.Collections.Dictionary();  // ↳ Initialisiert lods mit ein neues Objekt vom Typ Godot.Collections.Dictionary
            if(indices.Count>far.Count && far.Count>0)lods[.011f]=far.ToArray();  // ↳ Setzt lods[.011f] auf ein Array aus far, falls indices.Count>far.Count && far.Count>0
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays,null,lods);  // ↳ Ruft mesh.AddSurfaceFromArrays auf
            return mesh;  // ↳ Liefert mesh
        }  // ↳ Ende von Bake
    }  // ↳ Ende von Geometry

    static ArrayMesh Fruit(string hue,string? glow=null)  // ↳ Fruchtnetz mit Grundfarbe und Glanzfarbe, faules Obst mit eigener.
    {  // ↳ Beginn von Fruit
        var m=new Geometry();  // ↳ Initialisiert m mit ein neues Objekt vom Typ Geometry
        const int sides=17;  // ↳ Initialisiert sides mit 17
        for(int j=0;j<=11;j++){  // ↳ Wiederholt den Schritt, solange j<=11
            float a=j*PI/11;  // ↳ Initialisiert a mit j*PI/11
            for(int i=0;i<sides;i++){  // ↳ Wiederholt den Schritt, solange i<sides
                float b=i*Tau/sides;  // ↳ Initialisiert b mit i*Tau/sides
                var dir=Radial(b);  // ↳ Initialisiert dir mit Radial(b)
                float r=.109f*Sin(a)*(1+.09f*Cos(a)+.045f*Sin(5*b));  // ↳ Initialisiert r mit .109f*Sin(a)*(1+.09f*Cos(a)+.045f*Sin(5*b)…
                float h=.104f*Cos(a)-.143f-.021f*Pow(Cos(a),9);  // ↳ Initialisiert h mit .104f*Cos(a)-.143f-.021f*Pow(Cos(a),9)
                var color=new Color(hue).Lerp(new Color(glow??(hue=="c01c19"?"fe6b25":"ffcb5e")),.28f*(1+Cos(b+a)));  // ↳ Wange zur Sonne in der Glanzfarbe.
                var n=(dir*Sin(a)+Up*Cos(a)).Normalized();  // ↳ Initialisiert n mit (dir*Sin(a)+Up*Cos(a)).Normalized()
                int v=m.Add(dir*r+Up*h,n,Light(color,1,.084f),0,2);  // ↳ Initialisiert v mit m.Add(dir*r+Up*h,n,Light(color,1,.084f),0…
                if(j>0){  // ↳ Führt den Zweig aus, wenn j>0
                    int w=i==sides-1?v-sides+1:v+1;  // ↳ Initialisiert w mit je nach i==sides-1 entweder v-sides+1 oder v+1
                    m.Quad(v-sides,w-sides,w,v);  // ↳ Ruft m.Quad auf
                }  // ↳ Ende von Bedingung j>0
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        Pedicel(m);  // ↳ Ruft Pedicel mit m auf
        return m.Bake(V.One);  // ↳ Liefert m.Bake(V.One)
    }  // ↳ Ende von Fruit
    sealed partial class Nursery  // ↳ Definiert die Klasse Nursery, deren Rahmenzweig in FoliageFrame.cs wächst
    {  // ↳ Beginn von Nursery
        readonly int kind;  // ↳ Legt kind vom Typ int an
        readonly bool wild,birch;  // ↳ Legt wild, birch vom Typ bool an
        readonly Random rng;  // ↳ Legt rng vom Typ Random an
        readonly Geometry wood=new(),leaves=new(),bloom=new(),cuts=new();  // ↳ Legt wood, leaves, bloom, cuts vom Typ Geometry an
        readonly V[] stems=new V[FruitTree.Spurs];  // ↳ Jeder Ansatz besitzt genau einen Platz am Baum.
        readonly Color bark,green;  // ↳ Legt bark, green vom Typ Color an
        readonly float fine=1;  // ↳ Blattmaß je Trieb: Bäume behalten 1, der Laubrahmen nimmt kleinere und dafür mehr Blätter.
        float Range(float low,float high) => low+(high-low)*rng.NextSingle();  // ↳ Range liefert low+(high-low)*rng.NextSingle()

        public Nursery(int kind,bool wild)  // ↳ Initialisiert eine Instanz von Nursery
        {  // ↳ Beginn von Nursery
            this.kind=kind;  // ↳ Setzt this.kind auf kind
            this.wild=wild;  // ↳ Setzt this.wild auf wild
            birch=wild&&(kind==1 || kind==4);  // ↳ Setzt birch auf wild&&(kind==1 || kind==4)
            rng=new Random(7319+kind*113+(wild?67:0));  // ↳ Setzt rng auf ein neues Objekt vom Typ Random
            bark=birch?new("d8d0b9"):wild?new("66513f"):new("79503c");  // ↳ Setzt bark auf je nach birch entweder new("d8d0b9") oder wild?new("66513f"…
            green=new Color(kind switch{  // ↳ Setzt green auf ein neues Objekt vom Typ Color
                0=>"638337", 1=>"678735", 2=>"4f7332", 3=>"738b39", _=>"65843d"  // ↳ Für 0 gilt "638337"
            });  // ↳ Ende von Nursery
        }  // ↳ Ende von Nursery

        // Connected taper sections follow a bent leader instead of a straight pole.
        void Branch(V from,V to,float r,float end,int sides=5,bool detail=false)  // ↳ Definiert die Aktion Branch
        {  // ↳ Beginn von Branch
            var axis=(to-from).Normalized();  // ↳ Initialisiert axis mit (to-from).Normalized()
            var tangent=axis.Cross(Abs(axis.Z)>.91f?V.Right:V.Back).Normalized();  // ↳ Initialisiert tangent mit axis.Cross(Abs(axis.Z)>.91f?V.Right:V.Back…
            var bitangent=axis.Cross(tangent);  // ↳ Initialisiert bitangent mit axis.Cross(tangent)
            int start=wood.Vertices.Count;  // ↳ Initialisiert start mit wood.Vertices.Count
            float shading=birch && rng.NextSingle()<.21f?.64f:1;  // ↳ Initialisiert shading mit je nach birch && rng.NextSingle(… entweder .64f oder 1
            for(int i=0;i<sides;i++){  // ↳ Wiederholt den Schritt, solange i<sides
                float a=i*Tau/sides;  // ↳ Initialisiert a mit i*Tau/sides
                var dir=tangent*Cos(a)+bitangent*Sin(a);  // ↳ Initialisiert dir mit tangent*Cos(a)+bitangent*Sin(a)
                float hue=shading*Range(.78f,1.08f);  // ↳ Initialisiert hue mit shading*Range(.78f,1.08f)
                float ridge=1+.088f*Sin(a*5+from.Y*1.13f)+.037f*Sin(a*9+to.X);  // ↳ Initialisiert ridge mit 1+.088f*Sin(a*5+from.Y*1.13f)+.037f*Sin…
                int v=wood.Add(from+dir*(r*ridge),dir,Light(bark,hue,from.Y*.025f),r);  // ↳ Initialisiert v mit wood.Add(from+dir*(r*ridge),dir,Light(bark…
                wood.Add(to+dir*(end*ridge),dir,Light(bark,hue*.95f,to.Y*.025f),end);  // ↳ Ergänzt to+dir*(end*ridge) in wood
                int next=i==sides-1?start:v+2;  // ↳ Initialisiert next mit je nach i==sides-1 entweder start oder v+2
                wood.Face(v,v+1,next+1,detail);wood.Face(v,next+1,next,detail);  // ↳ Ruft wood.Face auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Branch

        void Petals(V at,V near)  // ↳ Definiert die Aktion Petals
        {  // ↳ Beginn von Petals
            var normal=(near+Up*.75f).Normalized();  // ↳ Initialisiert normal mit (near+Up*.75f).Normalized()
            var side=normal.Cross(Abs(normal.Z)>.91f?V.Right:V.Back).Normalized();  // ↳ Initialisiert side mit normal.Cross(Abs(normal.Z)>.91f?V.Right:V…
            var tilt=normal.Cross(side);  // ↳ Initialisiert tilt mit normal.Cross(side)
            var centre=Light(new("f4b863"),1,0);  // ↳ Initialisiert centre mit Light(new("f4b863"),1,0)
            float blush=.5f+.5f*Sin(29*at.X+12*at.Z);  // ↳ Initialisiert blush mit .5f+.5f*Sin(29*at.X+12*at.Z)
            var edge=Light(new Color("fff7ec").Lerp(new("f9b9be"),blush*.68f),1,.86f);  // ↳ Initialisiert edge mit Light(new Color("fff7ec").Lerp(new…
            int mid=bloom.Add(at,normal,centre);  // ↳ Initialisiert mid mit bloom.Add(at,normal,centre)
            for(int j=0;j<5;j++) {  // ↳ Wiederholt den Schritt, solange j<5
                float a=j*Tau/5+blush;  // ↳ Initialisiert a mit j*Tau/5+blush
                var rad=side*Cos(a)+tilt*Sin(a);  // ↳ Initialisiert rad mit side*Cos(a)+tilt*Sin(a)
                float r=.052f+.009f*Sin(a*3+at.Y);  // ↳ Initialisiert r mit .052f+.009f*Sin(a*3+at.Y)
                var w=normal.Cross(rad)*(.48f*r);  // ↳ Initialisiert w mit normal.Cross(rad)*(.48f*r)
                var p=at+rad*r+normal*(.017f+.009f*Cos(a));  // ↳ Initialisiert p mit at+rad*r+normal*(.017f+.009f*Cos(a))
                var shoulder=at.Lerp(p,.73f);  // ↳ Initialisiert shoulder mit at.Lerp(p,.73f)
                int v=bloom.Add(shoulder-w,(normal+rad*.31f).Normalized(),edge);  // ↳ Initialisiert v mit bloom.Add(shoulder-w,(normal+rad*.31f)…
                bloom.Add(shoulder+w,(normal-rad*.33f).Normalized(),edge);  // ↳ Ergänzt shoulder+w in bloom
                bloom.Add(p+normal*.003f,normal,edge);  // ↳ Ergänzt p+normal*.003f in bloom
                bloom.Add(at+rad*.018f+normal*.011f,normal,Light(new("ffe0d3"),.97f,.38f));  // ↳ Ergänzt at+rad*.018f+normal*.011f in bloom
                bloom.Face(mid,v,v+3,true);bloom.Face(mid,v+3,v+1,true);  // ↳ Ruft bloom.Face auf
                bloom.Face(v,v+2,v+3,true);bloom.Face(v+3,v+2,v+1,true);  // ↳ Ruft bloom.Face auf
                bloom.Coarse(mid,v,v+1);  // ↳ Ruft bloom.Coarse auf
                int u=bloom.Add(at+rad*.009f+normal*.023f,normal,Light(new("ffce56"),1,.39f));  // ↳ Initialisiert u mit bloom.Add(at+rad*.009f+normal*.023f,normal…
                bloom.Add(at+rad*.009f+normal*.024f+w*.12f,normal,centre);  // ↳ Ergänzt at+rad*.009f+normal*.024f+w*.12f in bloom
                bloom.Face(mid,u,u+1,true);  // ↳ Ruft bloom.Face auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Petals

        void Leaf(V start,V ray,V outward,Color tint,float warmth)  // ↳ Definiert die Aktion Leaf
        {  // ↳ Beginn von Leaf
            var lateral=ray.Cross(Up).Normalized();  // ↳ Initialisiert lateral mit ray.Cross(Up).Normalized()
            var normal=(Up*.79f+outward*.52f+lateral*Range(-.49f,.49f)).Normalized();  // ↳ Initialisiert normal mit (Up*.79f+outward*.52f+lateral*Range(-.49f,…
            float size=ray.Length();  // ↳ Initialisiert size mit ray.Length()
            var width=lateral*size*(birch?.344f:.253f);  // ↳ Initialisiert width mit lateral*size*(birch?.344f:.253f)
            var fold=Up*Range(.012f,.056f);  // ↳ Initialisiert fold mit Up*Range(.012f,.056f)
            float tilt=Sin(73.31f*start.Y+18.19f*start.Z);  // ↳ Initialisiert tilt mit Sin(73.31f*start.Y+18.19f*start.Z)
            float shade=.67f+.24f*Math.Clamp(start.Y*.23f,0,1)+.09f*normal.Y;  // ↳ Initialisiert shade mit .67f+.24f*Math.Clamp(start.Y*.23f,0,1)+…
            // Keep the petiole pivot and the broadest part of the blade in
            // both index buffers. Recess the midrib between rolled shoulders.
            int leaf=leaves.Add(start,normal,Light(tint,.54f*shade,0),warmth);  // ↳ Initialisiert leaf mit leaves.Add(start,normal,Light(tint,…
            for(int i=1;i<=3;i++){  // ↳ Wiederholt den Schritt, solange i<=3
                float t=.244f*i;  // ↳ Initialisiert t mit .244f*i
                float spread=birch?(i==1?1.17f:i==2?.82f:.49f):i==1?.76f:i==2?1:.73f;  // ↳ Initialisiert spread mit je nach birch entweder (i==1?1.17f:i==2?… oder i==1?.76f:i==2?1:…
                var centre=start+ray*t+fold*(.79f*Sin(PI*t))+lateral*(.084f*size*tilt*Sin(PI*t));  // ↳ Initialisiert centre mit start+ray*t+fold*(.79f*Sin(PI*t))+lateral*…
                var side=width*spread+Up*(size*.074f*tilt*(2*t-.44f));  // ↳ Initialisiert side mit width*spread+Up*(size*.074f*tilt*(2*t-.44f…
                var roll=fold*(i==2?.28f:.19f)+Up*(tilt*.027f*size*Cos(13*t));  // ↳ Initialisiert roll mit fold*(i==2?.28f:.19f)+Up*(tilt*…
                var vein=Light(tint,(.87f+.37f*t)*shade,t);  // ↳ Initialisiert vein mit Light(tint,(.87f+.37f*t)*shade,t)
                int v=leaves.Add(centre+side+roll,(normal-lateral*.34f).Normalized(),Light(tint,(.69f+.47f*t)*shade,t),warmth,1);  // ↳ Initialisiert v mit leaves.Add(centre+side+roll,…
                leaves.Add(centre,normal,vein,warmth);  // ↳ Ergänzt centre in leaves
                leaves.Add(centre-side+roll,(normal+lateral*.28f).Normalized(),Light(tint,(.78f+.37f*t)*shade,t),warmth,-1);  // ↳ Ergänzt centre-side+roll in leaves
                if(i==1){  // ↳ Führt den Zweig aus, wenn i==1
                    leaves.Face(leaf,v,v+1,true);  // ↳ Ruft leaves.Face auf
                    leaves.Face(leaf,v+1,v+2,true);  // ↳ Ruft leaves.Face auf
                }else for(int k=0;k<2;k++){  // ↳ Ende von Bedingung i==1
                    leaves.Face(v+k-3,v+k,v+k+1,true);  // ↳ Ruft leaves.Face auf
                    leaves.Face(v+k+1,v+k-2,v+k-3,true);  // ↳ Ruft leaves.Face auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            int tip=leaves.Add(start+ray,normal,Light(tint,1.21f*shade,1),warmth);  // ↳ Initialisiert tip mit leaves.Add(start+ray,normal,Light(tint,1…
            leaves.Face(tip-3,tip,tip-2,true);leaves.Face(tip-2,tip,tip-1,true);  // ↳ Ruft leaves.Face auf
            leaves.Coarse(leaf,leaf+4,leaf+6);  // ↳ Ruft leaves.Coarse auf
            leaves.Coarse(leaf+4,tip,leaf+6);  // ↳ Ruft leaves.Coarse auf
        }  // ↳ Ende von Leaf

        void Spray(V basePoint,V tip,float warmth)  // ↳ Definiert die Aktion Spray
        {  // ↳ Beginn von Spray
            var outward=(tip-basePoint).Normalized();  // ↳ Initialisiert outward mit (tip-basePoint).Normalized()
            Branch(basePoint,tip,.013f,.004f,3);  // ↳ Ruft Branch auf
            float shade=Range(.78f,1.15f)*(.95f+.12f*outward.Y);  // ↳ Initialisiert shade mit Range(.78f,1.15f)*(.95f+.12f*outward.Y)
            int blades=(int)((12+(int)(5.95f*Abs(Sin(13*tip.Y+11*tip.X))))/(fine*fine));  // ↳ Blätter je Trieb; feineres Laub deckt mit mehr Blättern dieselbe Fläche.
            for(int i=0;i<blades;i++){  // ↳ Wiederholt den Schritt, solange i<blades
                float t=.1f+.9f*i/(blades-1);  // ↳ Initialisiert t mit .1f+.9f*i/(blades-1)
                float a=i*Golden+warmth*Tau;  // ↳ Initialisiert a mit i*Golden+warmth*Tau
                var side=Radial(a);  // ↳ Initialisiert side mit Radial(a)
                var start=basePoint.Lerp(tip,t);  // ↳ Initialisiert start mit basePoint.Lerp(tip,t)
                var ray=side*Range(.098f,.209f)+outward*.063f+Up*Range(birch?-.192f:-.098f,.116f);  // ↳ Initialisiert ray mit side*Range(.098f,.209f)+outward*.063f…
                ray*=(1.05f+.185f*Sin(3.43f*i+warmth*Tau))*fine;  // ↳ Blattlänge mit leichtem Wechsel, im Laubrahmen kleiner.
                Leaf(start,ray,(outward+side*.4f).Normalized(),Light(green,shade*Range(.81f,1.11f)),warmth);  // ↳ Ruft Leaf auf
            }  // ↳ Ende von Zählschleife
            if(rng.NextSingle()<.61f){  // ↳ Führt den Zweig aus, wenn rng.NextSingle()<.61f
                var a=tip+outward*.147f;  // ↳ Initialisiert a mit tip+outward*.147f
                var b=a+outward*.038f+Up*.089f;  // ↳ Initialisiert b mit a+outward*.038f+Up*.089f
                Branch(tip,a,.006f,.003f,3);  // ↳ Ruft Branch auf
                Branch(a,b,.003f,.002f,3);  // ↳ Ruft Branch auf
                Petals(a,outward);  // ↳ Ruft Petals auf
                Petals(b,outward);  // ↳ Ruft Petals auf
            }  // ↳ Ende von Bedingung rng.NextSingle()<.61f
        }  // ↳ Ende von Spray

        void Tuft(V centre,V along,float hue)  // ↳ Definiert die Aktion Tuft
        {  // ↳ Beginn von Tuft
            for(int k=0;k<6;k++){  // ↳ Wiederholt den Schritt, solange k<6
                var direction=Radial(k*Golden+hue*Tau);  // ↳ Initialisiert direction mit Radial(k*Golden+hue*Tau)
                var tip=centre+direction*Range(.33f,.57f)+along*.14f+  // ↳ Initialisiert tip mit centre+direction*Range(.33f,.57f)+along*…
                    Up*(Range(-.15f,.18f)+(k%2==0?.33f:birch?-.63f:-.34f));  // ↳ Verknüpft die Teilausdrücke mit *
                Spray(centre,tip,Math.Clamp(hue+Range(-.18f,.18f),0,1));  // ↳ Ruft Spray auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Tuft

        void Cut(V p,V axis,float radius)  // ↳ Definiert die Aktion Cut
        {  // ↳ Beginn von Cut
            axis=axis.Normalized();  // ↳ Setzt axis auf axis.Normalized()
            var x=axis.Cross(Up).Normalized();  // ↳ Initialisiert x mit axis.Cross(Up).Normalized()
            var y=x.Cross(axis);  // ↳ Initialisiert y mit x.Cross(axis)
            var q=p+axis*.211f;  // ↳ Initialisiert q mit p+axis*.211f
            int cap=cuts.Add(q,axis,new("f4c478"));  // ↳ Initialisiert cap mit cuts.Add(q,axis,new("f4c478"))
            for(int k=0;k<9;k++){  // ↳ Wiederholt den Schritt, solange k<9
                var dir=x*Cos(k*Tau/8)+y*Sin(k*Tau/8);  // ↳ Initialisiert dir mit x*Cos(k*Tau/8)+y*Sin(k*Tau/8)
                int a=cuts.Add(p+dir*radius,dir,bark);  // ↳ Initialisiert a mit cuts.Add(p+dir*radius,dir,bark)
                cuts.Add(q+dir*radius*.81f,dir,bark);  // ↳ Ergänzt q+dir*radius*.81f in cuts
                cuts.Add(q+dir*radius*.81f,axis,new("c6854a"));  // ↳ Ergänzt q+dir*radius*.81f in cuts
                if(k>0){  // ↳ Führt den Zweig aus, wenn k>0
                    cuts.Quad(a-3,a-2,a+1,a);  // ↳ Ruft cuts.Quad auf
                    cuts.Face(cap,a-1,a+2);  // ↳ Ruft cuts.Face auf
                }  // ↳ Ende von Bedingung k>0
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Cut

        public Tree Grow()  // ↳ Definiert Grow mit Rückgabetyp Tree
        {  // ↳ Beginn von Grow
            var lean=Radial(Range(0,Tau));  // ↳ Initialisiert lean mit Radial(Range(0,Tau))
            float width=birch?.133f:wild?.25f:.185f;  // ↳ Initialisiert width mit je nach birch entweder .133f oder wild?.25f:.185f
            var elbow=Up*.72f+lean*.119f;  // ↳ Initialisiert elbow mit Up*.72f+lean*.119f
            var fork=Up*1.35f-lean*.048f;  // ↳ Initialisiert fork mit Up*1.35f-lean*.048f
            Branch(-Up*.12f,elbow,width*1.38f,width,11);  // ↳ Ruft Branch auf
            Branch(elbow-Up*.066f,fork,width*1.09f,width*.91f,9);  // ↳ Ruft Branch auf
            for(int i=0;i<5;i++)  // ↳ Wiederholt den Schritt, solange i<5
                Branch(Up*.27f+lean*.05f,Radial(i*Tau/5)*width*2.83f-Up*.081f,  // ↳ Ruft Branch auf
                       width*.76f,.04f,6);  // ↳ Übergibt width*.76f
            V previous=fork;  // ↳ Initialisiert previous mit fork
            float phase=Range(.79f,1.79f);  // ↳ Initialisiert phase mit Range(.79f,1.79f)
            for(int i=0;i<10;i++) {  // ↳ Wiederholt den Schritt, solange i<10
                float t=i/10f;  // ↳ Initialisiert t mit i/10f
                V centre=fork+Up*(t*2.97f+.25f)+Radial(i*.75f)*.185f;  // ↳ Initialisiert centre mit fork+Up*(t*2.97f+.25f)+Radial(i*.75f)*…
                Branch(previous-Up*.081f,centre,width*(.92f-.76f*t),width*(.85f-.76f*t),7);  // ↳ Ruft Branch auf
                previous=centre;  // ↳ Setzt previous auf centre
                float angle=phase+i*Golden;  // ↳ Initialisiert angle mit phase+i*Golden
                var outward=Radial(angle);  // ↳ Initialisiert outward mit Radial(angle)
                var tangent=outward.Cross(Up);  // ↳ Initialisiert tangent mit outward.Cross(Up)
                float radius=(1.68f-(wild?.32f:.66f)*Pow(t,2))*Range(.92f,1.08f);  // ↳ Initialisiert radius mit (1.68f-(wild?.32f:.66f)*Pow(t,2))*Range(…
                var joint=centre+outward*(radius*.52f)+tangent*Range(-.29f,.29f)+Up*Range(.23f,.58f);  // ↳ Initialisiert joint mit centre+outward*(radius*.52f)+tangent*Range…
                var end=joint+outward*(radius*.42f)+Up*Range(.28f,.62f);  // ↳ Initialisiert end mit joint+outward*(radius*.42f)+Up*Range(.28f,…
                float branch=width*(.64f-.4f*t);  // ↳ Initialisiert branch mit width*(.64f-.4f*t)
                int w=wood.Vertices.Count,l=leaves.Vertices.Count,b=bloom.Vertices.Count,c=cuts.Vertices.Count;  // ↳ Punktbereiche dieses Zweigs beginnen hinter dem Stamm.
                Branch(centre, joint,branch,branch*.63f,7);  // ↳ Ruft Branch auf
                if(i%2==0)Cut(joint,tangent+outward*.39f+Up*.77f,branch*.52f);  // ↳ Ruft Cut auf, falls i%2==0
                Branch(joint-outward*.041f,end,branch*.68f,branch*.38f);  // ↳ Ruft Branch auf
                for(int k=-1;k<=1;k++){  // ↳ Wiederholt den Schritt, solange k<=1
                    var begin=k==0?end:joint.Lerp(end,.29f);  // ↳ Initialisiert begin mit je nach k==0 entweder end oder joint.Lerp(end,…
                    var sprig=begin+outward*(k==0?.21f:.23f)+tangent*(k*.73f)+Up*Range(.13f,.66f);  // ↳ Initialisiert sprig mit begin+outward*(k==0?.21f:.23f)+tangent*(k*…
                    Branch(begin,sprig,branch*.47f,.019f);  // ↳ Ruft Branch auf
                    Tuft(sprig,outward,Range(.07f,.93f));  // ↳ Ruft Tuft auf
                }  // ↳ Ende von Zählschleife
                if(i<stems.Length){  // ↳ Die weiteren Zweige tragen Blätter ohne Fruchtansatz.
                    var stem=end+outward*.56f-Up*(i%2==0?.39f:.16f);  // ↳ Initialisiert stem mit end+outward*.56f-Up*(i%2==0?.39f:.16f)
                    Branch(end,stem,.032f,.012f,5);  // ↳ Ruft Branch auf
                    stems[i]=stem;  // ↳ Setzt stems[i] auf stem
                    for(int j=0;j<12;j++){  // ↳ Wiederholt den Schritt, solange j<12
                        var start=end.Lerp(stem,(j+.3f)/12);  // ↳ Initialisiert start mit end.Lerp(stem,(j+.3f)/12)
                        var ray=Radial(j*Golden)*.216f+Up*.093f;  // ↳ Initialisiert ray mit Radial(j*Golden)*.216f+Up*.093f
                        Leaf(start,ray,outward,green,.51f);  // ↳ Ruft Leaf auf
                    }  // ↳ Ende von Zählschleife
                    if(!wild){  // ↳ Waldbäume besitzen keine tragenden Obstzweige.
                        wood.Bearing(w,i,centre,stem);leaves.Bearing(l,i,centre,stem);  // ↳ Holz und Laub bewegen sich gemeinsam.
                        bloom.Bearing(b,i,centre,stem);cuts.Bearing(c,i,centre,stem);  // ↳ Auch Blüten und Schnittflächen bleiben am Zweig.
                    }  // ↳ Ende der Obstbaumzuordnung.
                }  // ↳ Ende des Fruchtansatzes.
            }  // ↳ Ende von Zählschleife
            Tuft(previous,Up,.68f);  // ↳ Ruft Tuft auf
            var tip=previous+Up*.63f;  // ↳ Initialisiert tip mit previous+Up*.63f
            Branch(previous,tip,.032f,.009f,4);  // ↳ Ruft Branch auf
            Tuft(tip,Up,.94f);  // ↳ Ruft Tuft auf

            // Tight radial bounds keep neighbouring trees and roofs predictable.
            float radiusTarget=wild?(birch?2.79f:3.4f+kind*.103f):2.53f+kind*.075f;  // ↳ Initialisiert radiusTarget mit je nach wild entweder (birch?2.79f:3.4f… oder 2.53f+kind*.075f
            float top=wild?(birch?8.34f:7.46f+kind*.235f):5.19f+kind*.13f;  // ↳ Initialisiert top mit je nach wild entweder (birch?8.34f:7… oder 5.19f+kind*.13f
            float maximum=0,height=0;  // ↳ Legt maximum, height vom Typ float an
            foreach(var p in leaves.Vertices){  // ↳ Verarbeitet jedes p aus leaves.Vertices
                maximum=Max(maximum,p.X*p.X+p.Z*p.Z);  // ↳ Setzt maximum auf Max(maximum,p.X*p.X+p.Z*p.Z)
                height=Max(height,p.Y);  // ↳ Setzt height auf Max(height,p.Y)
            }  // ↳ Ende von Schleife über leaves.Vertices
            var scale=new V(radiusTarget/Sqrt(maximum),top/height,radiusTarget/Sqrt(maximum));  // ↳ Initialisiert scale mit ein neues Objekt vom Typ V
            for(int i=0;i<stems.Length;i++)stems[i]*=scale;  // ↳ Wiederholt den Schritt, solange i<stems.Length
            return new(wood.Bake(scale),leaves.Bake(scale),bloom.Bake(scale),cuts.Bake(scale),stems);  // ↳ Liefert eine neue Instanz mit (wood.Bake(scale),leaves.Bake(scale),bloom…
        }  // ↳ Ende von Grow
    }  // ↳ Ende von Nursery
}  // ↳ Ende von OrchardTree
