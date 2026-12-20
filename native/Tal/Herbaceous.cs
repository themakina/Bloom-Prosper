using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    // UV.x spans a petal or a leaf, UV.y measures distance from its base.
    // Leaves use y=0..1, petals y=2..3. Both sides share a single sheet.
    const string BorderCode="""
        shader_type spatial;
        render_mode cull_disabled, diffuse_burley;
        """+WindField.Code+SurfaceSet.Detail+LeafPrint.Code+"""
        global uniform vec4 bp_air;
        varying vec3 point;
        void vertex(){
            point=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
            float moving=smoothstep(.05,1.,mod(UV.y,2.));
            vec2 air=breeze(point,.12,surroundings(point.xz).r);
            vec3 offset=vec3(air.x,0.,air.y)*.009;
            offset.y-=bp_air.y*.003;
            VERTEX+=transpose(mat3(MODEL_MATRIX))*offset*moving;
        }
        void fragment(){
            if(!FRONT_FACING) NORMAL=-NORMAL;
            float t=mod(UV.y,2.);
            float rim=abs(UV.x);
            float petal=step(1.5,UV.y);
            float spine=1.-smoothstep(.01,.05+fwidth(rim),rim);
            float vein=sin((t-rim*.19-rim*rim*.07)*46.);
            float warp=sin(UV.x*23./(.38+t));
            float closeup=1.-smoothstep(3.,12.,length(VERTEX));
            float frost=max(bp_weather.z,bp_air.z*.51)*smoothstep(.25,.93,dot(NORMAL,VIEW_MATRIX[1].xyz));
            vec3 c=COLOR.rgb*(.79+.23*t+.045*rim);
            c*=1.+closeup*mix(.14*spine+.062*vein,.052*warp,petal);
            float wax=0.;
        float thickness=0.;
        if(petal<.5&&bp_detail>.5){
            leaf_tissue(vec2(UV.x,t),1.,VERTEX,FRONT_FACING?1.:-1.,detail_weight(length(VERTEX)),NORMAL,c,wax,thickness);
        }
        c=mix(c,vec3(.79,.84,.85),frost*.84);
            ALBEDO=OUTPUT_IS_SRGB?c:pow(c,vec3(2.2));
            ROUGHNESS=.67+.46*wax-.27*max(bp_air.y,bp_air.x);
            BACKLIGHT=ALBEDO*(.27+.23*petal+.119*thickness);
        }
        """;  // ↳ Ergänzt das Feld BorderCode
    const string WovenCode="""
        shader_type spatial;
        render_mode cull_disabled, diffuse_burley;
        global uniform vec4 bp_weather;
        global uniform vec4 bp_air;
        uniform sampler2D weave_colour : filter_linear_mipmap_anisotropic, repeat_enable;
        uniform sampler2D weave_normal : filter_linear_mipmap,repeat_enable;
        uniform sampler2D weave_rough : filter_linear_mipmap,repeat_enable;
        """+SurfaceSet.Detail+"""
        varying vec3 p;
        void vertex(){p=VERTEX;}
        void fragment(){
            if(!FRONT_FACING) NORMAL=-NORMAL;
            vec2 thread=vec2(p.x+p.y,p.z+p.y)*730.;
            float visible=1.-smoothstep(.45,2.4,length(fwidth(thread)));
            float jacquard=sin(thread.x)*cos(thread.y)*visible;
            float fade=sin(dot(p,vec3(21.,37.,23.)))*.011;
            float wet=bp_air.y;
            vec3 body=COLOR.rgb*(1.+.094*jacquard+fade-.16*wet);
            vec2 cloth=vec2(p.x+p.y*.85,p.z+p.y*.76)*3.78;
            float close=detail_weight(length(VERTEX));
            body*=mix(vec3(1.),texture(weave_colour,cloth).rgb/vec3(.761,.669,.615),close);
            NORMAL=surface_normal(VERTEX,NORMAL,cloth,texture(weave_normal,cloth).rg*2.-1.,.51*close);
            body=mix(body,vec3(.85,.87,.89),bp_weather.z*.78*smoothstep(.2,.9,dot(NORMAL,VIEW_MATRIX[1].xyz)));
            ALBEDO=OUTPUT_IS_SRGB?body:pow(body,vec3(2.2));
            BACKLIGHT=.21*ALBEDO;
            ROUGHNESS=.87-.15*wet+.16*close*(texture(weave_rough,cloth).r-.74);
        }
        """;  // ↳ Ergänzt das Feld WovenCode

    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        bool terraceFoliage;  // ↳ Nur die Terrassengruppe erhält eine mittlere Stufe zwischen einzelner Blattfalte und Fernumriss.
        void Lamina(Vector3 basePoint,Vector3 end,Vector3 top,float width,Color c,bool petal)  // ↳ Definiert die Aktion Lamina
        {  // ↳ Beginn von Lamina
            if(!surfaces.TryGetValue(Coat.Herb,out var s))surfaces[Coat.Herb]=s=new();  // ↳ Setzt surfaces[Coat.Herb] auf s=new(), falls !surfaces.TryGetValue(Coat.Herb,out var…
            var along=end-basePoint;  // ↳ Initialisiert along mit end-basePoint
            var across=along.Cross(top).Normalized();  // ↳ Initialisiert across mit along.Cross(top).Normalized()
            if(across.IsZeroApprox())return;  // ↳ Beendet den Aufruf, falls across.IsZeroApprox()
            top=across.Cross(along.Normalized());  // ↳ Setzt top auf across.Cross(along.Normalized())

            int first=s.position.Count;  // ↳ Initialisiert first mit s.position.Count
            int parts=petal?4:3;  // ↳ Initialisiert parts mit je nach petal entweder 4 oder 3
            int middle=first+3*(parts/2),tip=first+3*parts;  // ↳ Legt middle, tip vom Typ int an
            var outline=terraceFoliage?s.silhouette:s.far;  // ↳ Die einfachste Darstellung bleibt für große Entfernung und andere Pflanzengruppen gleich.
            outline.AddRange([first+1,middle,middle+2,middle,tip+1,middle+2]);  // ↳ Ansatz und Spitze bleiben auch aus der Vogelperspektive verbunden.
            if(terraceFoliage){  // ↳ Im mittleren Abstand behalten Stauden und ihre Nachbarpflanzen die Blattbreite am Rand.
                if(petal)s.far.AddRange([first+1,middle,middle+2,middle,tip,tip+1,middle,tip+1,middle+2,middle+2,tip+1,tip+2]);  // ↳ Drei Punkte am Blütenende erhalten die gerundete Spitze und beide breiten Schultern.
                else s.far.AddRange([first+1,middle,middle+2,middle,middle+3,middle+2,middle+2,middle+3,middle+5,middle+3,tip+1,middle+5]);  // ↳ Das Laub behält beide breiten Querschnitte, erst das letzte Drittel läuft spitz zu.
            }  // ↳ Alle Stufen stammen aus denselben Punkten und folgen deshalb derselben Windbewegung.
            for(int k=0;k<=parts;k++){  // ↳ Wiederholt den Schritt, solange k<=parts
                float t=(float)k/parts;  // ↳ Initialisiert t mit (float)k/parts
                float a=petal?.17f+.83f*Mathf.Sin(2.47f*t):.035f+.965f*Mathf.Sin(3.125f*t);  // ↳ Initialisiert a mit je nach petal entweder .17f+.83f*Mathf… oder .035f+.965f*Mathf…
                float lift=petal?-.41f:.58f;  // ↳ Initialisiert lift mit je nach petal entweder -.41f oder .58f
                var mid=basePoint+along*t+top*(lift*width*Mathf.Sin(Mathf.Pi*t));  // ↳ Initialisiert mid mit basePoint+along*t+top*(lift*width*Mathf…
                var tangent=along+top*(lift*width*Mathf.Pi*Mathf.Cos(Mathf.Pi*t));  // ↳ Initialisiert tangent mit along+top*(lift*width*Mathf.Pi*Mathf.Cos…
                var normal=across.Cross(tangent).Normalized();  // ↳ Initialisiert normal mit across.Cross(tangent).Normalized()
                for(int side=-1;side<=1;side++){  // ↳ Wiederholt den Schritt, solange side<=1
                    float folded=side==0?0:petal?.31f:.22f;  // ↳ Initialisiert folded mit je nach side==0 entweder 0 oder petal?.31f:.22f
                    var edge=mid+across*(side*a*width)+top*(a*width*folded);  // ↳ Initialisiert edge mit mid+across*(side*a*width)+top*…
                    if(petal&&k==parts&&side!=0)edge-=along*.087f;  // ↳ Zieht along*.087f von edge ab, falls petal&&k==parts&&side!=0
                    var n=basis*(normal-across*(side*folded)).Normalized();  // ↳ Initialisiert n mit basis*(normal-across*(side*folded))…
                    s.Add(origin+basis*edge,n,new(side,t+(petal?2:0)),c);  // ↳ Ergänzt origin+basis*edge in s
                    if(k==0||side<0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls k==0||side<0
                    int f=first+(k-1)*3+side;  // ↳ Initialisiert f mit first+(k-1)*3+side
                    s.indices.Add(f);s.indices.Add(f+3);s.indices.Add(f+1);  // ↳ Ergänzt f in s.indices
                    s.indices.Add(f+1);s.indices.Add(f+3);s.indices.Add(f+4);  // ↳ Ergänzt f+1 in s.indices
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Lamina

        void Coneflower(Vector3 p,Vector3 n,float size,Color petal,int count,float phase)  // ↳ Definiert die Aktion Coneflower
        {  // ↳ Beginn von Coneflower
            var a=n.Cross(Mathf.Abs(n.Z)<.91f?Z:Y).Normalized();  // ↳ Initialisiert a mit n.Cross(Mathf.Abs(n.Z)<.91f?Z:Y)…
            var b=n.Cross(a);  // ↳ Initialisiert b mit n.Cross(a)
            for(int i=0;i<count;i++){  // ↳ Wiederholt den Schritt, solange i<count
                float angle=phase+i*Mathf.Tau/count;  // ↳ Initialisiert angle mit phase+i*Mathf.Tau/count
                var dir=a*Mathf.Cos(angle)+b*Mathf.Sin(angle);  // ↳ Initialisiert dir mit a*Mathf.Cos(angle)+b*Mathf.Sin(angle)
                var end=p+(dir*(.97f+.085f*Mathf.Sin(i*7.2f))+n*(.065f+.17f*Mathf.Cos(i*4.6f)))*size;  // ↳ Initialisiert end mit p+(dir*(.97f+.085f*Mathf.Sin(i*7.2f))+n*(…
                Lamina(p+dir*(size*.088f),end,n,size*2.41f/count,Tone(petal,.97f+.09f*Mathf.Sin(angle+phase)),true);  // ↳ Ruft Lamina auf
            }  // ↳ Ende von Zählschleife
            Turn(p-n*(.07f*size),p+n*(.153f*size),size*.205f,size*.245f,new("ad581b"),Coat.Stoneware,10,false);  // ↳ Ruft Turn auf
            Turn(p+n*(.153f*size),p+n*(.24f*size),size*.248f,size*.105f,new("e9a434"),Coat.Stoneware,10);  // ↳ Ruft Turn auf
        }  // ↳ Ende von Coneflower

        void Crock(Vector3 at,float r,float height,Color clay,int steps=24)  // ↳ Definiert die Aktion Crock
        {  // ↳ Beginn von Crock
            var light=clay.Lerp(chalk,.2f);  // ↳ Initialisiert light mit clay.Lerp(chalk,.2f)
            float lip=height*.847f;  // ↳ Initialisiert lip mit height*.847f
            Wheel(at,clay,Coat.Stoneware,steps,(0,0),(.63f*r,0),(.672f*r,.014f),(.667f*r,.031f),  // ↳ Ruft Wheel auf
                (.713f*r,.052f),(.897f*r,lip-.021f),(.894f*r,lip),(.98f*r,lip+.005f),  // ↳ Übergibt (.713f*r,.052f)
                (r,lip+.013f),(r,height-.009f),(.973f*r,height),(.89f*r,height),(.871f*r,height-.008f),  // ↳ Übergibt (r,lip+.013f)
                (.81f*r,height*.78f),(.61f*r,height*.17f));  // ↳ Übergibt (.81f*r,height*.78f)
            Wheel(at,light,Coat.Stoneware,steps,(.901f*r,lip-.041f),(.917f*r,lip-.032f),(.897f*r,lip-.025f));  // ↳ Ruft Wheel auf
            Turn(at+Y*(height*.89f),at+Y*(height*.916f),r*.85f,r*.865f,new("39291e"),Coat.Lime,steps);  // ↳ Ruft Turn auf
        }  // ↳ Ende von Crock

        void FlowerSpike(Vector3 stem,Vector3 axis,float size,Color petals,Color green,float phase){  // ↳ Schlanke Blütenähren setzen zwischen den breiten Blütenkörben höhere Akzente.
            float height=.126f+size*1.37f;  // ↳ Die Größe der Pflanze folgt weiterhin dem vorbestehenden Standortwert.
            Beam(stem,stem+axis*height,.0048f,.0024f,green,Coat.Lime);  // ↳ Der Stängel führt bis zur jüngsten Knospe.
            for(int j=0;j<10;j++){  // ↳ Zehn kleine Blüten ersetzen die zehn Kronblätter eines einzelnen Korbs.
                float t=j/9f,a=phase+j*2.39996f;  // ↳ Versetzte Ansätze verhindern starre Reihen entlang des Stiels.
                var radial=X*Mathf.Cos(a)+Z*Mathf.Sin(a);  // ↳ Die Ähre bleibt von allen Seiten lesbar.
                var root=stem+axis*(t*height);  // ↳ Jede Blüte sitzt ohne Spalt am Stängel.
                float reach=size*(1.04f-.59f*t);  // ↳ Nach oben werden die offenen Blüten zu kürzeren Knospen.
                var end=root+(radial*(.88f-.37f*t)+axis*(.44f+.55f*t))*reach;  // ↳ Untere Blüten stehen weiter ab als die am Kopf der Ähre.
                Lamina(root,end,axis,reach*.39f,petals.Lerp(new Color("fff3d7"),.58f*t),true);  // ↳ Die hellere Spitze nutzt dieselbe Krümmung, Aderung und Frostauflage wie die Korbblüten.
            }  // ↳ Die Zahl der zu zeichnenden Kronblätter steigt nicht.
        }  // ↳ Ende der Blütenähre.
        void TerraceFlowers(int season)  // ↳ Definiert die Aktion TerraceFlowers
        {  // ↳ Beginn von TerraceFlowers
            terraceFoliage=true;  // ↳ Das Beet und die danach im Gruppenmodell entstehenden Kübel teilen dieselbe gestaffelte Blattfläche.
            var oakColour=new Color("976139");  // ↳ Initialisiert oakColour mit ein neues Objekt vom Typ Color
            // Edge framing also contains the mix of ornamental grasses and coneflowers.
            for(int layer=0;layer<3;layer++){  // ↳ Wiederholt den Schritt, solange layer<3
                var y=Y*(.141f+.114f*layer);  // ↳ Initialisiert y mit Y*(.141f+.114f*layer)
                foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                    Lath(y+new Vector3(-1.644f,0,side*1.12f),X*.581f,Y*.11f,.042f,Vary(oakColour));  // ↳ Ruft Lath auf
                    Lath(y+new Vector3(-1.644f+side*.27f,0,0),Z*2.194f,Y*.11f,.042f,Vary(oakColour));  // ↳ Ruft Lath auf
                }  // ↳ Ende von Schleife über new[]{-1,1}
            }  // ↳ Ende von Zählschleife
            Box(-1.644f,.241f,0,.511f,.276f,2.2f,new("483527"),Coat.Lime);  // ↳ Ruft Box auf
            for(int j=0;j<10;j++){  // ↳ Wiederholt den Schritt, solange j<10
                var root=new Vector3(-1.65f+Rand(-.108f,.111f),.378f,-.958f+.209f*j);  // ↳ Initialisiert root mit ein neues Objekt vom Typ Vector3
                Color green=season switch{0=>new("729846"),1=>new("51724a"),2=>new("878548"),_=>new("a28c61")};  // ↳ Initialisiert green mit den passenden Fall für season
                float phase=j*2.39996f;  // ↳ Initialisiert phase mit j*2.39996f
                for(int i=0;i<15;i++){  // ↳ Wiederholt den Schritt, solange i<15
                    float a=phase+i*2.39996f;  // ↳ Initialisiert a mit phase+i*2.39996f
                    var dir=X*Mathf.Cos(a)+Z*Mathf.Sin(a);  // ↳ Initialisiert dir mit X*Mathf.Cos(a)+Z*Mathf.Sin(a)
                    var end=root+dir*Rand(.055f,.189f)+Y*Rand(.067f,j%3==1?.42f:.24f);  // ↳ Initialisiert end mit root+dir*Rand(.055f,.189f)+Y*Rand(.067f…
                    Lamina(root,end,Y,j%3==1?.009f:.033f,Vary(green,.23f),false);  // ↳ Ruft Lamina auf
                }  // ↳ Ende von Zählschleife
                if(j%3==1)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls j%3==1
                for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
                    var d=new Vector3(Mathf.Cos(phase+i),0,Mathf.Sin(phase+i));  // ↳ Initialisiert d mit ein neues Objekt vom Typ Vector3
                    var top=root+Y*Rand(.26f,.52f)+d*.116f;  // ↳ Initialisiert top mit root+Y*Rand(.26f,.52f)+d*.116f
                    var bend=root.Lerp(top,.65f)+d*.038f;  // ↳ Initialisiert bend mit root.Lerp(top,.65f)+d*.038f
                    Beam(root,bend,.006f,.006f,green,Coat.Lime);  // ↳ Ruft Beam auf
                    Beam(bend,top,.006f,.005f,green,Coat.Lime);  // ↳ Ruft Beam auf
                    if(season==3||season==2&&i%2==0){  // ↳ Führt den Zweig aus, wenn season==3||season==2&&i%2==0
                        Turn(top,top+Y*.043f,.023f,.011f,old,Coat.Lime,7);  // ↳ Ruft Turn auf
                        continue;  // ↳ Wechselt zum nächsten Durchlauf
                    }  // ↳ Ende von Bedingung season==3||season==2&&i%2==0
                    var tint=j%3==2?new Color("f0dbb5"):season==0?new("8666a9"):new("c95358");  // ↳ Initialisiert tint mit je nach j%3==2 entweder new Color… oder season==0?new…
                    float size=Rand(.046f,.072f);var petals=Vary(tint);  // ↳ Für beide Wuchsformen genau dieselben Zufallswerte wie zuvor abrufen.
                    if(j%3==2&&i%2==1)FlowerSpike(top,(Y+d*.14f).Normalized(),size,petals,green,phase+i);  // ↳ In jeder hellen Gruppe wachsen zwei schmale Ähren zwischen den niedrigen Blüten.
                    else Coneflower(top,(Y+d*.62f).Normalized(),size,petals,10,phase+i);  // ↳ Die farbigen Körbe und die vorhandene jahreszeitliche Abfolge bleiben erhalten.
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Der fest eingebaute Pflanzkasten ist unabhängig vom beweglichen Gräserkübel.
        void GrassPot(Vector3 centre,Color accent){  // ↳ Die gleiche Pflanze auf der Terrasse und im Garten.  // ↳ Initialisiert centre mit ein neues Objekt vom Typ Vector3
            Crock(centre,.256f,.407f,accent,32);  // ↳ Ruft Crock auf
            for(int i=0;i<49;i++){  // ↳ Wiederholt den Schritt, solange i<49
                float a=i*2.39996f;  // ↳ Initialisiert a mit i*2.39996f
                var end=X*Mathf.Cos(a)+Z*Mathf.Sin(a);  // ↳ Initialisiert end mit X*Mathf.Cos(a)+Z*Mathf.Sin(a)
                var p=centre+Y*.376f+end*Rand(0,.131f);  // ↳ Initialisiert p mit centre+Y*.376f+end*Rand(0,.131f)
                Lamina(p,p+end*Rand(.047f,.203f)+Y*Rand(.056f,.44f),Y,.015f,Vary(new("668151"),.28f),false);  // ↳ Ruft Lamina auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von TerraceFlowers
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
