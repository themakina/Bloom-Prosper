using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    const float PorchX=-.775f,PorchZ=.432f;  // ↳ Unter dem Vordach teilen sich Glas und Lichtquelle eine Achse.
    // Only the two emissive surfaces vary with the household. Tiles and walls are shared.
    internal sealed class Interior  // ↳ Definiert die Klasse Interior
    {  // ↳ Beginn von Interior
        readonly List<StandardMaterial3D> linen=[];  // ↳ Initialisiert linen mit []
        readonly List<ShaderMaterial> glass=[];  // ↳ Initialisiert glass mit []
        int last=-1;  // ↳ Initialisiert last mit -1
        public float Level=>Math.Max(0,last)/64f;  // ↳ Level liefert Math.Max(0,last)/64f
        readonly Light3D spill;  // ↳ Legt spill vom Typ Light3D an
        readonly float power;  // ↳ Legt power vom Typ float an
        public Interior(MeshInstance3D house,float front,bool small=false){  // ↳ Am Landhaus kommt der Lichtschein direkt unter der hängenden Laterne hervor.
            bool diffuse=RenderingServer.GetCurrentRenderingMethod()=="gl_compatibility";  // ↳ OpenGL nutzt wie die Straßenbeleuchtung eine Punktquelle und spart eine weitere Shader-Variante.
            var lamp=new Vector3(PorchX,2.01f,front+PorchZ);  // ↳ Die Quelle bleibt knapp unter dem Metallrand statt auf halber Höhe der Tür.
            spill=diffuse  // ↳ Beide Lichttypen behalten die jeweilige Reichweite und die übrigen Fassaden ihre alte Position.
                ?new OmniLight3D{OmniRange=2.28f,OmniAttenuation=1.28f,  // ↳ Das Streulicht reicht vom Vordach bis zur Stufe.
                    Position=small?lamp:new(-.53f,1.34f,front+.385f)}  // ↳ Die Quelle liegt vor der Fassade.
                :new SpotLight3D{SpotRange=2.89f,SpotAngle=46,SpotAttenuation=1.45f,  // ↳ Der gerichtete Lichtkegel bleibt auf den Weg begrenzt.
                    Position=small?lamp:new(-.53f,2.036f,front+.365f),RotationDegrees=new(-64,180,0)};  // ↳ Der Lichtkegel weist vom Haus weg zum Boden.
            power=diffuse?.88f:1.63f;  // ↳ Setzt power auf je nach diffuse entweder .88f oder 1.63f
            spill.Name="Fensterschein";  // ↳ Setzt spill.Name auf "Fensterschein"
            spill.LightColor=new("ffbe7d");  // ↳ Setzt spill.LightColor auf eine neue Instanz mit ("ffbe7d")
            spill.ShadowEnabled=false;  // ↳ Setzt spill.ShadowEnabled auf false
            spill.DistanceFadeEnabled=true;  // ↳ Setzt spill.DistanceFadeEnabled auf true
            spill.DistanceFadeBegin=19;  // ↳ Setzt spill.DistanceFadeBegin auf 19
            spill.DistanceFadeLength=9;  // ↳ Setzt spill.DistanceFadeLength auf 9
            spill.Visible=false;  // ↳ Setzt spill.Visible auf false
            house.AddChild(spill);  // ↳ Hängt spill in den Szenenbaum ein
            for(int i=0;i<house.Mesh.GetSurfaceCount();i++){  // ↳ Wiederholt den Schritt, solange i<house.Mesh.GetSurfaceCount()
                if(house.Mesh.SurfaceGetMaterial(i) is ShaderMaterial window&&window.ResourceName=="Fenster"){  // ↳ Führt den Zweig aus, wenn house.Mesh.SurfaceGetMaterial(i) is…
                    var pane=(ShaderMaterial)window.Duplicate();  // ↳ Initialisiert pane mit (ShaderMaterial)window.Duplicate()
                    WorldView.MirrorSky(pane);  // ↳ Ruft WorldView.MirrorSky mit pane auf
                    pane.SetShaderParameter("lamp",0f);  // ↳ Ruft pane.SetShaderParameter auf
                    house.SetSurfaceOverrideMaterial(i,pane);glass.Add(pane);  // ↳ Ruft house.SetSurfaceOverrideMaterial auf
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung house.Mesh.SurfaceGetMaterial(i)…
                if(house.Mesh.SurfaceGetMaterial(i) is not StandardMaterial3D src||!src.EmissionEnabled)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls house.Mesh.SurfaceGetMaterial(i) is not…
                var local=(StandardMaterial3D)src.Duplicate();  // ↳ Initialisiert local mit (StandardMaterial3D)src.Duplicate()
                local.EmissionEnergyMultiplier=0;  // ↳ Setzt local.EmissionEnergyMultiplier auf 0
                house.SetSurfaceOverrideMaterial(i,local);  // ↳ Ruft house.SetSurfaceOverrideMaterial auf
                linen.Add(local);  // ↳ Ergänzt local in linen
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Interior
        public bool Spill=>spill.Visible;  // ↳ Spill liefert spill.Visible
        public void Set(bool home,float daylight,int quality){  // ↳ Definiert die Aktion Set
            bool visible=quality>0&&home&&daylight<.5f;  // ↳ Initialisiert visible mit quality>0&&home&&daylight<.5f
            if(visible!=spill.Visible)spill.Visible=visible;  // ↳ Setzt spill.Visible auf visible, falls visible!=spill.Visible
            int next=home?Mathf.RoundToInt((1-Mathf.SmoothStep(.025f,.51f,daylight))*64):0;  // ↳ Initialisiert next mit je nach home entweder Mathf.RoundToInt(… oder 0
            if(last==next)return;  // ↳ Beendet den Aufruf, falls last==next
            last=next;  // ↳ Setzt last auf next
            spill.LightEnergy=Level*power;  // ↳ Setzt spill.LightEnergy auf Level*power
            foreach(var p in linen)p.EmissionEnergyMultiplier=Level*.54f;  // ↳ Verarbeitet jedes p aus linen
            foreach(var p in glass)p.SetShaderParameter("lamp",Level*.96f);  // ↳ Verarbeitet jedes p aus glass
        }  // ↳ Ende von Set
    }  // ↳ Ende von Interior

    internal static void Sign(Node3D model,string text,Vector3 position,float size,Color colour){  // ↳ Definiert die Aktion Sign
        model.AddChild(new Label3D{  // ↳ Hängt new Label3D{ Text=text, Position… in den Szenenbaum ein
            Text=text, Position=position, FontSize=60, PixelSize=size/60,  // ↳ Setzt Text auf text
            Modulate=colour, OutlineSize=0, Shaded=true, DoubleSided=false,  // ↳ Setzt Modulate auf colour
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off, VisibilityRangeEnd=38  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
        });  // ↳ Ende von Anfangswerte
    }  // ↳ Ende von Sign

    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        // Houses keep their old footprint, foundation centre and door. +Z is the street.
        public void VillageHouse(HouseForm form,int k,HouseFinish? finish=null){  // ↳ Ohne eigenen Anstrich bleibt das bisherige Dorfmodell erhalten.
            bool inn=form==HouseForm.Inn,small=form==HouseForm.Smallholding;  // ↳ Legt inn, small vom Typ bool an
            bool brick=form==HouseForm.BrickGable,solar=form==HouseForm.Retrofit;  // ↳ Legt brick, solar vom Typ bool an
            float w=inn?7.04f:small?5.03f:brick?4.92f:5.12f;  // ↳ Initialisiert w mit je nach inn entweder 7.04f oder small?5.03f:brick…
            float d=small?3.51f:inn?4.19f:4.49f;  // ↳ Initialisiert d mit je nach small entweder 3.51f oder inn?4.19f:4.49f
            float eave=inn?InnEave:brick?3.86f:solar?3.43f:HutEave;  // ↳ Initialisiert eave mit je nach inn entweder InnEave oder brick?3.86f:solar…
            float rise=inn?InnRise:brick?2.61f:solar?1.84f:HutRise;  // ↳ Initialisiert rise mit je nach inn entweder InnRise oder brick?2.61f:solar…
            Color wall=new(new[]{"e9dfc9","ede3d6","d9d3ba","f0e2b9","dde1db"}[k]);  // ↳ Initialisiert wall mit eine neue Instanz mit (new[]{"e9dfc9","ede3d6","d9d3ba","f0e2b9"…
            Color accent=new(new[]{"31544d","554b40","3e5261","7a3d37","516049"}[k]);  // ↳ Initialisiert accent mit eine neue Instanz mit (new[]{"31544d","554b40","3e5261","7a3d37"…
            Color clay=new((solar?new[]{"474a4a","673b30","414041","815242","545557"}:  // ↳ Initialisiert clay mit eine neue Instanz mit ((solar?new[]{"474a4a","673b30","414041"…
                new[]{"ac5738","964535","824336","a95838","934538"})[k]);  // ↳ Ergänzt den Wert für clay
            Color flowers=new(new[]{"cf3f51","e4b243","ce4752","d5789c","d93e44"}[k]);  // ↳ Initialisiert flowers mit eine neue Instanz mit (new[]{"cf3f51","e4b243","ce4752","d5789c"…
            float ex=w/2,ez=d/2;  // ↳ Legt ex, ez vom Typ float an
            Box(0,.15f,0,w+.082f,.37f,d+.09f,brick?new("625d57"):new("918c80"),Coat.Mineral);  // ↳ Ruft Box auf
            Box(0,.343f,0,w+.108f,.041f,d+.1f,new("c0baac"),Coat.Mineral);  // ↳ Ruft Box auf
            var coat=brick?Coat.Brick:small?Coat.Siding:Coat.Lime;  // ↳ Initialisiert coat mit je nach brick entweder Coat.Brick oder small?Coat…
            if(small){  // ↳ Führt den Zweig aus, wenn small
                wall=BoardTone(HouseFinish.Pigment(k,WoodTone.Original));  // ↳ Das bestehende Rot erscheint auch im Farbfeld des Hauses.
                clay=new("5b6169");  // ↳ Kühles Schiefergrau wie am Hühnerstall, vorher bräunlich.
                accent=new("e8dfc9");  // ↳ Setzt accent auf eine neue Instanz mit ("e8dfc9")
            }  // ↳ Ende von Bedingung small
            if(brick)wall=new(new[]{"fff0e4","eaebb8","e1d5cc","ffdbb3","e2e0db"}[k]);  // ↳ Setzt wall auf eine neue Instanz mit (new[]{"fff0e4","eaebb8","e1d5cc","ffdbb3"…, falls brick
            for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
                bool wide=i%2==0,gable=wide==brick,front=i==0;  // ↳ Legt wide, gable, front vom Typ bool an
                bool plaster=small&&finish?.Wall((HouseSide)i)==FacadePart.Putz;  // ↳ Den Putz nur auf der gewählten Wand bis in den Giebel führen.
                Color? frame=small&&finish!=null?BoardTone(finish.Frame((HouseSide)i)):null;  // ↳ Tür, Läden und Blumenkästen behalten ihren Anstrich.
                var boards=small&&finish!=null?BoardTone(finish.Sample((HouseSide)i,k)):wall;  // ↳ Färbt nur die Schalung der gewählten Wand einschließlich des Giebels.
                float a=wide?ex:ez;  // ↳ Initialisiert a mit je nach wide entweder ex oder ez
                Face(wide?0:i==1?ex:-ex,wide?front?ez:-ez:0,i);  // ↳ Ruft Face auf
                float y=eave+(gable?rise*(1-a/(small?2.2275f:2.734f))-.023f:.35f);  // ↳ Initialisiert y mit eave+(gable?rise*(1-a/(small?2.2275f:2…
                if(plaster)Panel(Coat.Lime,boards,Z,new(-a,.31f,0),new(a,.31f,0),new(a,y,0),new(-a,y,0),.82f);  // ↳ Verputzte Flächen ersetzen die Schalung und ihre Brettkanten vollständig.
                else if(small){  // ↳ An den übrigen Seiten bleibt die bestehende Maserung sichtbar.
                    int rows=(int)Math.Ceiling((y-.31f)/.167f);  // ↳ Initialisiert rows mit (int)Math.Ceiling((y-.31f)/.167f)
                    float h=(y-.31f)/rows;  // ↳ Initialisiert h mit (y-.31f)/rows
                    for(int row=0;row<rows;row++){  // ↳ Wiederholt den Schritt, solange row<rows
                        float baseY=.31f+row*h;  // ↳ Initialisiert baseY mit .31f+row*h
                        var timber=Tone(boards,.892f+.085f*MathF.Sin(row*2.813f+i));  // ↳ Bewahrt die Helligkeitsunterschiede zwischen den Brettern.
                        Panel(coat,timber,Z,new(-a,baseY,.027f),new(a,baseY,.027f),  // ↳ Ruft Panel auf
                            new(a,baseY+h,0),new(-a,baseY+h,0),.97f);  // ↳ Übergibt new(a,baseY+h,0)
                        Panel(coat,Tone(timber,.46f),-Y,new(-a,baseY,0),new(a,baseY,0),  // ↳ Ruft Panel auf
                            new(a,baseY,.027f),new(-a,baseY,.027f));  // ↳ Übergibt new(a,baseY,.027f)
                    }  // ↳ Ende von Zählschleife
                }else Panel(coat,wall,Z,new(-a,.31f,0),new(a,.31f,0),new(a,y,0),new(-a,y,0),.82f);  // ↳ Ende von Bedingung small
                if(gable){  // ↳ Führt den Zweig aus, wenn gable
                    Panel(plaster?Coat.Lime:coat,boards,Z,new(-a,y,0),new(a,y,0),new(0,eave+rise-.02f,0));  // ↳ Der Giebel trägt denselben Ton wie die darunterliegende Schalung.
                    if(brick){  // ↳ Führt den Zweig aus, wenn brick
                        foreach(int j in new[]{-1,1})Glazing(j*.635f,eave-.27f,.765f,1.226f,2);  // ↳ Verarbeitet jedes j aus new[]{-1,1}
                        Box(0,2.88f,.032f,2*a+.047f,.128f,.131f,new("ded6c9"),Coat.Mineral);  // ↳ Ruft Box auf
                        for(int j=0;j<7;j++)Box((j-3)*.209f,5.08f,.021f,.139f,.175f,.09f,Tone(clay,1.34f),Coat.Lime);  // ↳ Wiederholt den Schritt, solange j<7
                    }else{  // ↳ Ende von Bedingung brick
                        Glazing(0,eave+.09f,inn?1.06f:.817f,inn?1.18f:.881f,2,trim:frame);  // ↳ Ruft Glazing auf
                    }  // ↳ Ende von Alternativzweig
                }  // ↳ Ende von Bedingung gable
                if(inn){  // ↳ Führt den Zweig aus, wenn inn
                    Box(0,2.977f,.06f,2*a+.08f,.116f,.205f,Tone(wall,.89f),Coat.Lime);  // ↳ Ruft Box auf
                    foreach(float m in new[]{-1f,1f}){  // ↳ Verarbeitet jedes m aus new[]{-1f,1f}
                        float x=a*.555f*m;  // ↳ Initialisiert x mit a*.555f*m
                        Glazing(x,3.54f,1.025f,1.337f,2);  // ↳ Ruft Glazing auf
                        Reveal(x,3.54f,1.025f,1.337f,accent,front);  // ↳ Ruft Reveal auf
                        Glazing(x,.622f,wide?1.94f:1.384f,1.697f,3);  // ↳ Ruft Glazing auf
                        if(front){  // ↳ Führt den Zweig aus, wenn front
                            Reveal(x,.622f,1.94f,1.697f,accent,false);  // ↳ Ruft Reveal auf
                            Balcony(x,flowers);  // ↳ Ruft Balcony auf
                            Awning(x,accent);  // ↳ Ruft Awning auf
                            Box(x,.563f,.219f,1.922f,.215f,.376f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                            Garland(x,.732f,.388f,1.91f,.414f,flowers);  // ↳ Ruft Garland auf
                        }  // ↳ Ende von Bedingung front
                    }  // ↳ Ende von Schleife über new[]{-1f,1f}
                    if(front){  // ↳ Führt den Zweig aus, wenn front
                        InnSign(0);  // ↳ Ruft InnSign mit 0 auf
                        Box(0,2.734f,.074f,4.827f,.404f,.096f,accent,Coat.Iron);  // ↳ Ruft Box auf
                    }  // ↳ Ende von Bedingung front
                }else{  // ↳ Ende von Bedingung inn
                    float at=a*.606f;  // ↳ Initialisiert at mit a*.606f
                    if(front){  // ↳ Führt den Zweig aus, wenn front
                        foreach(float m in new[]{-1f,1f}){  // ↳ Verarbeitet jedes m aus new[]{-1f,1f}
                            float x=at*m;  // ↳ Initialisiert x mit at*m
                            if(small){  // ↳ Führt den Zweig aus, wenn small
                                Glazing(x,.924f,1.085f,1.262f,2,trim:frame);  // ↳ Ruft Glazing auf
                                Box(x,1.845f,.14f,1.089f,.036f,.056f,chalk,Coat.Joinery);  // ↳ Ruft Box auf
                                Box(x,1.559f,.14f,.041f,1.292f,.051f,chalk,Coat.Joinery);  // ↳ Ruft Box auf
                                foreach(int side in new[]{-1,1})  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                                    Box(x+.579f*side,1.553f,.082f,.094f,1.337f,.139f,chalk,Coat.Joinery);  // ↳ Ruft Box auf
                                foreach(int j in new[]{-1,1}){  // ↳ Verarbeitet jedes j aus new[]{-1,1}
                                    Box(x+.791f*j,1.562f,.048f,.31f,1.335f,.079f,accent);  // ↳ Ruft Box auf
                                    for(int slat=0;slat<13;slat++)Box(x+.791f*j,1.022f+slat*.09f,.087f,.264f,.06f,.045f,Vary(accent));  // ↳ Wiederholt den Schritt, solange slat<13
                                }  // ↳ Ende von Schleife über new[]{-1,1}
                            }else if(brick){  // ↳ Ende von Bedingung small
                                Glazing(x,.946f,.984f,1.241f,2);  // ↳ Ruft Glazing auf
                                Box(x,1.813f,.137f,.974f,.036f,.054f,concrete,Coat.Iron);  // ↳ Ruft Box auf
                            }else Glazing(x,.692f,1.327f,1.493f,3);  // ↳ Ende von Bedingung brick
                            if(brick)Reveal(x,.946f,.984f,1.241f,accent,true);  // ↳ Ruft Reveal auf, falls brick
                            else if(!small)Reveal(x,.692f,1.327f,1.493f,accent,false);  // ↳ Sonst gilt die Bedingung !small
                            if(small||brick){  // ↳ Führt den Zweig aus, wenn small||brick
                                Box(x,.821f,.215f,1.149f,.161f,.28f,accent,Coat.Iron);  // ↳ Ruft Box auf
                                Garland(x,.931f,.333f,1.095f,.314f,flowers);  // ↳ Ruft Garland auf
                            }  // ↳ Ende von Bedingung small||brick
                        }  // ↳ Ende von Schleife über new[]{-1f,1f}
                    }else if(!wide&&small){  // ↳ Ende von Bedingung front
                        Glazing(0,.911f,1.062f,1.285f,2,trim:frame);  // ↳ Ruft Glazing auf
                        foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                            Box(side*.847f,1.55f,.054f,.49f,1.363f,.08f,accent);  // ↳ Ruft Box auf
                            for(int l=0;l<14;l++)Box(side*.847f,.971f+l*.088f,.101f,.408f,.062f,.034f,Vary(accent));  // ↳ Wiederholt den Schritt, solange l<14
                            foreach(float yBand in new[]{1.106f,2.019f})ShutterBand(side*.751f,side,yBand,.132f);  // ↳ Auch die breiten Giebelläden erhalten einen Anschlag am schmaleren Rahmen.
                        }  // ↳ Ende von Schleife über new[]{-1,1}
                    }else if(i==2){  // ↳ Ende von Bedingung !wide&&small
                        Glazing(-.302f*a,.812f,1.741f,1.406f,2,trim:frame);  // ↳ Ruft Glazing auf
                        Glazing(.59f*a,1.371f,.679f,.821f,1,trim:frame);  // ↳ Ruft Glazing auf
                        if(!small)CottageBench(0,1);  // ↳ Ruft CottageBench auf, falls !small
                    }else{  // ↳ Ende von Bedingung i==2
                        Glazing(-a*.404f,brick?1.107f:.866f,1.221f,brick?1.192f:1.427f,2);  // ↳ Ruft Glazing auf
                        Glazing(a*.437f,.866f,.782f,1.427f,1);  // ↳ Ruft Glazing auf
                        if(solar||brick)Box(0,2.618f,.034f,2*a,.105f,.122f,brick?new("e6d7bd"):concrete,Coat.Mineral);  // ↳ Ruft Box auf, falls solar||brick
                    }  // ↳ Ende von Alternativzweig
                }  // ↳ Ende von Alternativzweig
                if(brick&&i==1)Bicycle();  // ↳ Ruft Bicycle auf, falls brick&&i==1
                if(inn&&i==3)Trellis(0,4.611f,.134f);  // ↳ Ruft Trellis auf, falls inn&&i==3
                if(front){  // ↳ Führt den Zweig aus, wenn front
                    if(small||inn)Mouldings(2*a,eave,accent,small);  // ↳ Ruft Mouldings auf, falls small||inn
                    Entry(small?new("634737"):accent,inn,small);  // ↳ Ruft Entry auf
                    if(small||inn||brick){  // ↳ Führt den Zweig aus, wenn small||inn||brick
                        Climber(a-.234f,inn?4.94f:eave-.13f,-1,small?new("fff2e4"):flowers);  // ↳ Ruft Climber auf
                        if(inn)Climber(-a+.24f,4.01f,1,new("d77b89"));  // ↳ Ruft Climber auf, falls inn
                    }  // ↳ Ende von Bedingung small||inn||brick
                    if(!inn)GardenPot(-a+.434f,.41f,flowers);  // ↳ Ruft GardenPot auf, falls !inn
                }  // ↳ Ende von Bedingung front
            }  // ↳ Ende von Zählschleife
            Face(0,0,brick?1:0);  // ↳ Ruft Face auf
            float roofW=brick?5.61f:inn?InnSpan:HutSpan,roofD=small?4.455f:5.468f;  // ↳ Legt roofW, roofD vom Typ float an
            Roof(roofW,roofD,eave,rise,clay,patina:small||brick,slate:small);  // ↳ Ruft Roof auf
            if(solar)Collector(eave,rise,roofD/2);  // ↳ Ruft Collector auf, falls solar
            if(inn){  // ↳ Führt den Zweig aus, wenn inn
                foreach(int side in new[]{-1,1})Dormer(1.957f*side,eave,1.944f,wall,accent);  // ↳ Verarbeitet jedes side aus new[]{-1,1}
            }  // ↳ Ende von Bedingung inn
            if(small){  // ↳ Führt den Zweig aus, wenn small
                Face(0,0,2);  // ↳ Ruft Face auf
                RoofLight(-.739f,eave,rise,roofD/2);  // ↳ Ruft RoofLight auf
                Face();  // ↳ Ruft Face auf
            }  // ↳ Ende von Bedingung small
            if(!solar)Chimney(inn?-2.617f:1.408f,-.777f,eave+rise-1.026f);  // ↳ Ruft Chimney auf, falls !solar
            Face();  // ↳ Ruft Face auf
        }  // ↳ Ende von VillageHouse

        void Entry(Color colour,bool cafe,bool small){  // ↳ Definiert die Aktion Entry
            Box(0,.077f,.317f,1.429f,.154f,.629f,new("a2a19a"),Coat.Mineral);  // ↳ Ruft Box auf
            Box(0,.159f,.293f,1.41f,.033f,.601f,concrete,Coat.Mineral);  // ↳ Ruft Box auf
            Box(0,1.248f,.054f,1.172f,2.203f,.133f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            Box(0,1.208f,.133f,1.005f,2.081f,.05f,colour,Coat.Timber);  // ↳ Ruft Box auf
            DoorTrim(colour,cafe,small);  // ↳ Der Griff rechts bestimmt beim Landhaus die gegenüberliegende Bandseite.
            Glazing(-.161f,cafe?.482f:.937f,cafe?.553f:.389f,cafe?1.604f:1.177f,1,.136f);  // ↳ Ruft Glazing auf
            Turn(new(.36f,.966f,.203f),new(.36f,1.407f,.203f),.021f,.021f,aluminium);  // ↳ Ruft Turn auf
            foreach(float y in new[]{.975f,1.398f})  // ↳ Verarbeitet jedes y aus new[]{.975f,1.398f}
                Turn(new(.36f,y,.156f),new(.36f,y,.221f),.025f,.025f,aluminium);  // ↳ Ruft Turn auf
            float offset=small?.338f:0;  // ↳ Der Briefkasten steht vor dem geöffneten Laden, ohne mit seinem Beschlag zu verschmelzen.
            if(small)Box(.779f,.54f,offset,.061f,1.08f,.061f,graphite,Coat.Iron);  // ↳ Ein eigener Pfosten trägt ihn rechts neben der Stufe.
            Box(.779f,1.157f,offset+.073f,.297f,.356f,.135f,graphite,Coat.Iron);  // ↳ Das Gehäuse bleibt in Griffhöhe.
            Box(.779f,1.245f,offset+.151f,.243f,.043f,.027f,aluminium,Coat.Iron);  // ↳ Die Einwurfklappe folgt der Vorderseite.
            Box(.779f,1.166f,offset+.145f,.119f,.037f,.021f,concrete,Coat.Iron);  // ↳ Das Namensfeld bleibt unter der Klappe.
            if(!cafe){  // ↳ Führt den Zweig aus, wenn !cafe
                // Laminated canopy with steel ties. No extension into the navigable path.
                Box(0,2.403f,.335f,1.689f,.066f,.684f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                Box(0,2.439f,.335f,1.593f,.027f,.616f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
                foreach(int k in new[]{-1,1}){  // ↳ Verarbeitet jedes k aus new[]{-1,1}
                    Beam(new(.696f*k,2.426f,.624f),new(.696f*k,small?2.732f:2.864f,0),.023f,.023f,zinc,Coat.Iron);  // ↳ Ruft Beam auf
                }  // ↳ Ende von Schleife über new[]{-1,1}
            }  // ↳ Ende von Bedingung !cafe
            if(small)Box(0,2.431f,.699f,.384f,.218f,.052f,new("244865"),Coat.Iron);  // ↳ Das Nummernschild sitzt mittig vor der Vordachkante und außerhalb der Lamellen.
            else Box(-.779f,1.78f,.036f,.27f,.239f,.064f,new("244865"),Coat.Iron);  // ↳ Die anderen Gebäude behalten das Schild links an der Wand.
        }  // ↳ Ende von Entry
        // Flush roof panels are an architectural detail of a neighbour's home.
        void Collector(float h,float rise,float edge){  // ↳ Definiert die Aktion Collector
            var slope=new Vector3(0,rise,-edge).Normalized();  // ↳ Initialisiert slope mit new Vector3(0,rise,-edge).Normalized()
            var n=new Vector3(0,edge,rise).Normalized();  // ↳ Initialisiert n mit new Vector3(0,edge,rise).Normalized()
            for(int col=0;col<4;col++){  // ↳ Wiederholt den Schritt, solange col<4
                var p=new Vector3((col-1.5f)*1.074f,h,edge)+slope*1.569f+n*.164f;  // ↳ Initialisiert p mit new Vector3((col-1.5f)*1.074f,h,edge)…
                Prism(p,X*.526f,slope*.965f,n*.043f,aluminium,Coat.Iron);  // ↳ Ruft Prism auf
                Prism(p+n*.046f,X*.508f,slope*.944f,n*.009f,new("1e3249"),Coat.Iron);  // ↳ Ruft Prism auf
                for(int row=0;row<10;row++)  // ↳ Wiederholt den Schritt, solange row<10
                    for(int j=0;j<5;j++){  // ↳ Wiederholt den Schritt, solange j<5
                        var m=p+n*.056f+X*((j-2)*.198f)+slope*((row-4.5f)*.184f);  // ↳ Initialisiert m mit p+n*.056f+X*((j-2)*.198f)+slope*((row-4.5f…
                        Panel(Coat.Iron,Vary(new Color("2a4259")),n,m-X*.096f-slope*.089f,m+X*.096f-slope*.089f,  // ↳ Ruft Panel auf
                            m+X*.096f+slope*.089f,m-X*.096f+slope*.089f);  // ↳ Übergibt m+X*.096f+slope*.089f
                    }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Collector
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        void RoofLight(float x,float h,float rise,float edge){  // ↳ Definiert die Aktion RoofLight
            var slope=new Vector3(0,rise,-edge).Normalized();  // ↳ Initialisiert slope mit new Vector3(0,rise,-edge).Normalized()
            var n=new Vector3(0,edge,rise).Normalized();  // ↳ Initialisiert n mit new Vector3(0,edge,rise).Normalized()
            var p=new Vector3(x,h,edge)+slope*1.41f+n*.121f;  // ↳ Initialisiert p mit new Vector3(x,h,edge)+slope*1.41f+n*.121f
            Prism(p,X*.541f,slope*.648f,n*.083f,graphite,Coat.Iron);  // ↳ Ruft Prism auf
            Prism(p+n*.086f,X*.466f,slope*.562f,n*.021f,new("446273"),Coat.Pane);  // ↳ Ruft Prism auf
        }  // ↳ Ende von RoofLight
        // A parked town bike against the brick gable, entirely within the property.
        // Never advertised as transport or added to the player's inventory.
        void Bicycle(){  // ↳ Definiert die Aktion Bicycle
            var tyre=new Color("242526");  // ↳ Initialisiert tyre mit ein neues Objekt vom Typ Color
            var teal=new Color("418890");  // ↳ Initialisiert teal mit ein neues Objekt vom Typ Color
            Vector3 p=new(-.46f,.344f,.224f),q=p+X*1.142f;  // ↳ Legt p, q vom Typ Vector3 an
            foreach(var centre in new[]{p,q}){  // ↳ Verarbeitet jedes centre aus new[]{p,q}
                for(int i=0;i<24;i++){  // ↳ Wiederholt den Schritt, solange i<24
                    Vector3 On(int index,float r)=>centre+(X*Mathf.Cos(index*Mathf.Tau/24)+Y*Mathf.Sin(index*Mathf.Tau/24))*r;  // ↳ Definiert die lokale Funktion On
                    Beam(On(i,.325f),On(i+1,.325f),.046f,.044f,tyre,Coat.Iron);  // ↳ Ruft Beam auf
                    Beam(On(i,.295f),On(i+1,.295f),.017f,.018f,aluminium,Coat.Iron);  // ↳ Ruft Beam auf
                    if(i%2==0)Beam(centre,On(i,.292f),.006f,.006f,aluminium,Coat.Iron);  // ↳ Ruft Beam auf, falls i%2==0
                    if(i<=12)Beam(On(i,.37f),On(i+1,.37f),.021f,.076f,graphite,Coat.Iron);  // ↳ Ruft Beam auf, falls i<=12
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Schleife über new[]{p,q}
            var crank=p+new Vector3(.441f,-.062f,.033f);  // ↳ Initialisiert crank mit p+new Vector3(.441f,-.062f,.033f)
            var saddle=p+new Vector3(.291f,.621f,.024f);  // ↳ Initialisiert saddle mit p+new Vector3(.291f,.621f,.024f)
            var head=q+new Vector3(-.119f,.551f,.031f);  // ↳ Initialisiert head mit q+new Vector3(-.119f,.551f,.031f)
            void Tube(Vector3 a,Vector3 b)=>Beam(a,b,.043f,.044f,teal,Coat.Iron);  // ↳ Definiert die lokale Funktion Tube
            Tube(p,crank);Tube(crank,saddle);Tube(p,saddle-Y*.166f);  // ↳ Ruft Tube auf
            Tube(saddle-Y*.182f,head-Y*.094f);Tube(crank,head-Y*.172f);Tube(q,head);  // ↳ Ruft Tube auf
            Turn(crank,crank+Z*.057f,.095f,.095f,graphite);  // ↳ Ruft Turn auf
            Beam(crank+Z*.057f,p+Z*.081f,.031f,.013f,iron,Coat.Iron);  // ↳ Ruft Beam auf
            Box(saddle.X,saddle.Y,.222f,.246f,.071f,.143f,tyre,Coat.Iron);  // ↳ Ruft Box auf
            var bar=head+X*.063f+Y*.165f;  // ↳ Initialisiert bar mit head+X*.063f+Y*.165f
            Beam(head,bar,.032f,.037f,aluminium,Coat.Iron);  // ↳ Ruft Beam auf
            Beam(bar-Z*.212f,bar+Z*.212f,.026f,.027f,aluminium,Coat.Iron);  // ↳ Ruft Beam auf
            foreach(int i in new[]{-1,1}){  // ↳ Verarbeitet jedes i aus new[]{-1,1}
                var tip=bar+Z*(.211f*i);Beam(tip,tip-X*.139f,.037f,.034f,tyre,Coat.Iron);  // ↳ Initialisiert tip mit bar+Z*(.211f*i)
            }  // ↳ Ende von Schleife über new[]{-1,1}
            Box(-.474f,.776f,.211f,.473f,.035f,.156f,iron,Coat.Iron);  // ↳ Ruft Box auf
            Box(-.644f,.575f,.329f,.272f,.349f,.169f,new("af6e39"),Coat.Timber);  // ↳ Ruft Box auf
            Box(-.644f,.646f,.408f,.278f,.107f,.045f,new("794a2c"),Coat.Timber);  // ↳ Ruft Box auf
        }  // ↳ Ende von Bicycle
        // Three planting patterns, four seasons, twelve shared meshes in the entire scene.
        public void Border(int variation){  // ↳ Definiert die Aktion Border
            int season=variation/3,group=variation%3;  // ↳ Legt season, group vom Typ int an
            var limestone=group==1?new Color("878175"):new Color("aaa292");  // ↳ Initialisiert limestone mit je nach group==1 entweder new Color… oder new Color…
            Box(0,.098f,0,.957f,.222f,.951f,Tone(limestone,.73f),Coat.Mineral);  // ↳ Ruft Box auf
            Box(0,.204f,0,.981f,.089f,.982f,limestone,Coat.Mineral);  // ↳ Ruft Box auf
            Box(0,.249f,0,.844f,.019f,.847f,new("503721"),Coat.Mineral);  // ↳ Ruft Box auf
            var leaf=new Color(new[]{"61903e","587a31","867431","656543"}[season]);  // ↳ Initialisiert leaf mit ein neues Objekt vom Typ Color
            var flowers=new Color(new[]{"bd75a8","fff1cd","c55957"}[(group+season)%3]);  // ↳ Initialisiert flowers mit ein neues Objekt vom Typ Color
            for(int i=0;i<18;i++){  // ↳ Wiederholt den Schritt, solange i<18
                float angle=i*2.39996f;  // ↳ Initialisiert angle mit i*2.39996f
                var dir=X*Mathf.Cos(angle)+Z*Mathf.Sin(angle);  // ↳ Initialisiert dir mit X*Mathf.Cos(angle)+Z*Mathf.Sin(angle)
                var p=Y*.249f+dir*(.354f*Mathf.Sqrt(i/18f));  // ↳ Initialisiert p mit Y*.249f+dir*(.354f*Mathf.Sqrt(i/18f))
                float h=Rand(.23f,.546f)*(season==3?.56f:1);  // ↳ Initialisiert h mit Rand(.23f,.546f)*(season==3?.56f:1)
                for(int j=0;j<7;j++){  // ↳ Wiederholt den Schritt, solange j<7
                    var to=X*Mathf.Cos(j+angle)+Z*Mathf.Sin(j+angle);  // ↳ Initialisiert to mit X*Mathf.Cos(j+angle)+Z*Mathf.Sin(j+angle)
                    var end=p+to*Rand(.066f,.144f)+Y*h*Rand(.47f,1.013f);  // ↳ Initialisiert end mit p+to*Rand(.066f,.144f)+Y*h*Rand(.47f,1…
                    Leaf(p,end,.047f,Vary(leaf,.245f));  // ↳ Ruft Leaf auf
                }  // ↳ Ende von Zählschleife
                if(season!=3&&i%2==0){  // ↳ Führt den Zweig aus, wenn season!=3&&i%2==0
                    var top=p+Y*(h+.034f);  // ↳ Initialisiert top mit p+Y*(h+.034f)
                    Beam(p,top,.009f,.009f,leaf);  // ↳ Ruft Beam auf
                    Round(top,group==0?.045f:.069f,group==0?.122f:.054f,Vary(flowers,.138f));  // ↳ Ruft Round auf
                }  // ↳ Ende von Bedingung season!=3&&i%2==0
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Border
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
