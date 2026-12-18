using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        // Retain the masonry, balconies and rails in the distance. Small iron
        // curls and individual mouldings have their own near-camera indices.
        void NearDetail(Coat coat,Action draw){  // ↳ Definiert die Aktion NearDetail
            int start=surfaces.TryGetValue(coat,out var sheet)?sheet.indices.Count:0;  // ↳ Initialisiert start mit je nach surfaces.TryGetValue(coat… entweder sheet.indices… oder 0
            draw();  // ↳ Ruft draw auf
            var s=surfaces[coat];  // ↳ Initialisiert s mit surfaces[coat]
            s.closeOnly.Add((start,s.indices.Count));  // ↳ Ergänzt (start,s.indices.Count) in s.closeOnly
        }  // ↳ Ende von NearDetail

        // Rebated stone jambs stand proud of the pane. Chamfers catch sunlight
        // while the actual opening, sill height and door clearance stay fixed.
        void Reveal(float x,float low,float w,float h,Color paint,bool arch){  // ↳ Definiert die Aktion Reveal
            float top=low+h,mid=low+h*.5f;  // ↳ Legt top, mid vom Typ float an
            var limestone=chalk.Lerp(concrete,.39f);  // ↳ Initialisiert limestone mit chalk.Lerp(concrete,.39f)
            float a=w*.5f;  // ↳ Initialisiert a mit w*.5f
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                float j=x+side*(a+.088f);  // ↳ Initialisiert j mit x+side*(a+.088f)
                Box(j,mid,.078f,.105f,h+.161f,.155f,limestone,Coat.Mineral);  // ↳ Ruft Box auf
                float bevel=j-side*.0525f;  // ↳ Initialisiert bevel mit j-side*.0525f
                Panel(Coat.Mineral,limestone,Z-X*side,new(bevel,low,.1555f),new(bevel+side*.031f,low,.193f),  // ↳ Ruft Panel auf
                    new(bevel+side*.031f,top,.193f),new(bevel,top,.1555f));  // ↳ Übergibt new(bevel+side*.031f,top,.193f)
                Box(j+side*.011f,mid,.171f,.065f,h+.063f,.043f,limestone,Coat.Mineral);  // ↳ Ruft Box auf
                Box(x+side*(a+.012f),mid,.125f,.046f,h+.071f,.04f,paint,Coat.Joinery);  // ↳ Ruft Box auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
            Box(x,low-.081f,.127f,w+.358f,.075f,.274f,limestone,Coat.Mineral);  // ↳ Ruft Box auf
            Box(x,low-.132f,.081f,w+.243f,.043f,.17f,Tone(limestone,.73f),Coat.Mineral);  // ↳ Ruft Box auf
            Box(x,top+.033f,.081f,w+.28f,.092f,.17f,limestone,Coat.Mineral);  // ↳ Ruft Box auf
            Box(x,top-.22f*h,.14f,w,.042f,.041f,paint,Coat.Joinery);  // ↳ Ruft Box auf
            NearDetail(Coat.Mineral,()=>{  // ↳ Ruft NearDetail auf
                Box(x,low-.044f,.15f,w+.394f,.019f,.289f,chalk,Coat.Mineral);  // ↳ Ruft Box auf
                Box(x,top+.09f,.105f,w+.343f,.038f,.241f,chalk,Coat.Mineral);  // ↳ Ruft Box auf
                if(!arch)return;  // ↳ Beendet den Aufruf, falls !arch
                // Nine individually bevelled voussoirs and a projecting key.
                for(int i=0;i<9;i++){  // ↳ Wiederholt den Schritt, solange i<9
                    float a0=(i+.034f)/9f,a1=(i+.966f)/9f;  // ↳ Legt a0, a1 vom Typ float an
                    Vector3 Stone(float t,bool outer){  // ↳ Definiert die lokale Funktion Stone
                        float along=t*2-1;  // ↳ Initialisiert along mit t*2-1
                        float peak=(1-along*along)*.123f;  // ↳ Initialisiert peak mit (1-along*along)*.123f
                        return new(x+along*(a+(outer?.239f:.114f)),top+peak+(outer?i==4?.238f:.194f:.071f),  // ↳ Liefert eine neue Instanz mit (x+along*(a+(outer?.239f:.114f)),top+peak+…
                            outer?i==4?.243f:.196f:.177f);  // ↳ Übergibt outer?i==4?.243f:.196f:.177f
                    }  // ↳ Ende von Stone
                    var p=Stone(a0,false);var q=Stone(a1,false);var r=Stone(a1,true);var s=Stone(a0,true);  // ↳ Initialisiert p mit Stone(a0,false)
                    var tone=i==4?chalk:Vary(limestone,.043f);  // ↳ Initialisiert tone mit je nach i==4 entweder chalk oder Vary(limestone,…
                    Panel(Coat.Mineral,tone,Z,p,q,r,s,.82f);  // ↳ Ruft Panel auf
                    var back=new Vector3(1,1,0);  // ↳ Initialisiert back mit ein neues Objekt vom Typ Vector3
                    Panel(Coat.Mineral,tone,Y,s,r,r*back,s*back);  // ↳ Ruft Panel auf
                    Panel(Coat.Mineral,tone,-Y,p,q,q*back,p*back);  // ↳ Ruft Panel auf
                    Panel(Coat.Mineral,tone,-X,s,p,p*back,s*back);  // ↳ Ruft Panel auf
                    Panel(Coat.Mineral,tone,X,r,q,q*back,r*back);  // ↳ Ruft Panel auf
                }  // ↳ Ende von Zählschleife
            });  // ↳ Ende von anonyme Funktion
        }  // ↳ Ende von Reveal

        void Balcony(float x,Color flower){  // ↳ Definiert die Aktion Balcony
            const int bays=12;  // ↳ Initialisiert bays mit 12
            const float floor=3.393f;  // ↳ Initialisiert floor mit 3.393f
            var rail=new Color("242924");  // ↳ Initialisiert rail mit ein neues Objekt vom Typ Color
            var edge=new Color("c2ac91");  // ↳ Initialisiert edge mit ein neues Objekt vom Typ Color
            Vector3 Front(float t,float h){  // ↳ Definiert die lokale Funktion Front
                float pos=2*t-1;  // ↳ Initialisiert pos mit 2*t-1
                return new(x+pos*.838f,h,.513f+.193f*(1-pos*pos));  // ↳ Liefert eine neue Instanz mit (x+pos*.838f,h,.513f+.193f*(1-pos*pos))
            }  // ↳ Ende von Front
            for(int i=0;i<bays;i++){  // ↳ Wiederholt den Schritt, solange i<bays
                var a=Front(i/(float)bays,floor);var b=Front((i+1f)/bays,floor);  // ↳ Initialisiert a mit Front(i/(float)bays,floor)
                var rear=new Vector3(1,1,0);  // ↳ Initialisiert rear mit ein neues Objekt vom Typ Vector3
                Panel(Coat.Mineral,edge,Y,a,b,b*rear,a*rear);  // ↳ Ruft Panel auf
                Panel(Coat.Mineral,Tone(edge,.64f),-Y,a-Y*.103f,b-Y*.103f,b*rear-Y*.103f,a*rear-Y*.103f);  // ↳ Ruft Panel auf
                Panel(Coat.Mineral,edge,Z,a,b,b-Y*.103f,a-Y*.103f);  // ↳ Ruft Panel auf
                Beam(a-Y*.082f,b-Y*.082f,.043f,.043f,chalk,Coat.Mineral);  // ↳ Ruft Beam auf
                foreach(float h in new[]{.078f,.698f,.811f})  // ↳ Verarbeitet jedes h aus new[]{.078f,.698f,.811f}
                    Beam(a+Y*h,b+Y*h,h>.79f?.055f:.024f,.039f,rail,Coat.Iron);  // ↳ Ruft Beam auf
            }  // ↳ Ende von Zählschleife
            for(int i=0;i<=bays;i++){  // ↳ Wiederholt den Schritt, solange i<=bays
                var root=Front((float)i/bays,floor);  // ↳ Initialisiert root mit Front((float)i/bays,floor)
                Turn(root,root+Y*.817f,.016f,.013f,rail,Coat.Iron,5,false);  // ↳ Ruft Turn auf
                if(i==0||i==bays){  // ↳ Führt den Zweig aus, wenn i==0||i==bays
                    var back=root-Z*root.Z;  // ↳ Initialisiert back mit root-Z*root.Z
                    int side=i==0?-1:1;  // ↳ Initialisiert side mit je nach i==0 entweder -1 oder 1
                    Panel(Coat.Mineral,edge,X*side,root,back,back-Y*.103f,root-Y*.103f);  // ↳ Ruft Panel auf
                    foreach(float h in new[]{.078f,.698f,.811f})  // ↳ Verarbeitet jedes h aus new[]{.078f,.698f,.811f}
                        Beam(root+Y*h,back+Y*h,.041f,.04f,rail,Coat.Iron);  // ↳ Ruft Beam auf
                    for(int j=1;j<4;j++)Beam(root-Z*(j*.127f),root-Z*(j*.127f)+Y*.807f,.025f,.024f,rail,Coat.Iron);  // ↳ Wiederholt den Schritt, solange j<4
                    Beam(back-Y*.38f-X*side*.17f,root-Y*.1f-X*side*.17f,.101f,.116f,edge,Coat.Mineral);  // ↳ Ruft Beam auf
                }  // ↳ Ende von Bedingung i==0||i==bays
            }  // ↳ Ende von Zählschleife
            NearDetail(Coat.Iron,()=>{  // ↳ Ruft NearDetail auf
                for(int i=0;i<bays;i++){  // ↳ Wiederholt den Schritt, solange i<bays
                    float mid=(i+.5f)/bays;  // ↳ Initialisiert mid mit (i+.5f)/bays
                    foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                        var stem=Front(mid,floor+.378f);  // ↳ Initialisiert stem mit Front(mid,floor+.378f)
                        var previous=stem;  // ↳ Initialisiert previous mit stem
                        for(int k=0;k<=9;k++){  // ↳ Wiederholt den Schritt, solange k<=9
                            float angle=k*.578f;  // ↳ Initialisiert angle mit k*.578f
                            float radius=.07f-k*.0034f;  // ↳ Initialisiert radius mit .07f-k*.0034f
                            var p=Front(mid+side*Mathf.Sin(angle)*radius/1.676f,  // ↳ Initialisiert p mit Front(mid+side*Mathf.Sin(angle)*radius/1…
                                stem.Y+side*(.161f-1.42f*radius*Mathf.Cos(angle)));  // ↳ Übergibt stem.Y+side*(.161f-1.42f*radius*Mathf.Cos…
                            Beam(previous,p,.011f,.013f,rail,Coat.Iron);  // ↳ Ruft Beam auf
                            previous=p;  // ↳ Setzt previous auf p
                        }  // ↳ Ende von Zählschleife
                    }  // ↳ Ende von Schleife über new[]{-1,1}
                    var foot=Front((float)i/bays,floor+.35f);  // ↳ Initialisiert foot mit Front((float)i/bays,floor+.35f)
                    Turn(foot,foot+Y*.064f,.028f,.021f,brass,Coat.Iron,6,false);  // ↳ Ruft Turn auf
                }  // ↳ Ende von Zählschleife
            });  // ↳ Ende von anonyme Funktion
            float dx=x+MathF.Sign(x)*.443f;  // ↳ Initialisiert dx mit x+MathF.Sign(x)*.443f
            Box(dx,4.114f,.681f,.509f,.146f,.211f,new("724934"),Coat.Stoneware);  // ↳ Ruft Box auf
            Garland(dx,4.205f,.761f,.51f,.331f,flower);  // ↳ Ruft Garland auf
        }  // ↳ Ende von Balcony

        void Awning(float x,Color colour){  // ↳ Definiert die Aktion Awning
            const int bands=15;  // ↳ Initialisiert bands mit 15
            var cloth=new Color("ae4233").Lerp(colour,.168f);  // ↳ Initialisiert cloth mit new Color("ae4233").Lerp(colour,.168f)
            float left=x-1.155f;  // ↳ Initialisiert left mit x-1.155f
            Vector3 P(float s,float t)=>new(left+s*.154f,2.573f-.269f*t-.047f*Mathf.Sin(t*Mathf.Pi),.079f+t*.721f);  // ↳ Definiert die lokale Funktion P
            for(int j=0;j<bands;j++){  // ↳ Wiederholt den Schritt, solange j<bands
                var stripe=j%4==0?new Color("e6c799"):Tone(cloth,j%2==0?.97f:1.034f);  // ↳ Initialisiert stripe mit je nach j%4==0 entweder new Color… oder Tone(cloth,j%2=…
                for(int step=0;step<5;step++){  // ↳ Wiederholt den Schritt, solange step<5
                    float t=step*.2f;  // ↳ Initialisiert t mit step*.2f
                    Panel(Coat.Canvas,stripe,Y,P(j,t),P(j+1,t),P(j+1,t+.2f),P(j,t+.2f));  // ↳ Ruft Panel auf
                }  // ↳ Ende von Zählschleife
                Vector3 Hem(float f){  // ↳ Definiert die lokale Funktion Hem
                    float sag=.088f+.056f*Mathf.Sin(Mathf.Pi*f);  // ↳ Initialisiert sag mit .088f+.056f*Mathf.Sin(Mathf.Pi*f)
                    return P(j+f,1)-Y*sag+Z*.012f;  // ↳ Liefert P(j+f,1)-Y*sag+Z*.012f
                }  // ↳ Ende von Hem
                for(int k=0;k<6;k++){  // ↳ Wiederholt den Schritt, solange k<6
                    float u=k/6f,v=(k+1)/6f;  // ↳ Legt u, v vom Typ float an
                    Panel(Coat.Canvas,stripe,Z,P(j+u,1),P(j+v,1),Hem(v),Hem(u));  // ↳ Ruft Panel auf
                    Beam(Hem(u),Hem(v),.008f,.009f,chalk,Coat.Canvas);  // ↳ Ruft Beam auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            foreach(int j in new[]{0,bands}){  // ↳ Verarbeitet jedes j aus new[]{0,bands}
                Beam(P(j,0),P(j,1),.027f,.032f,graphite,Coat.Iron);  // ↳ Ruft Beam auf
                Beam(P(j,1),new(P(j,0).X,2.026f,.034f),.024f,.021f,graphite,Coat.Iron);  // ↳ Ruft Beam auf
            }  // ↳ Ende von Schleife über new[]{0,bands}
            Turn(P(0,1),P(bands,1),.021f,.021f,brass,Coat.Iron,8);  // ↳ Ruft Turn auf
            Turn(P(0,0),P(bands,0),.04f,.04f,iron,Coat.Iron,8);  // ↳ Ruft Turn auf
        }  // ↳ Ende von Awning

        // Climbing red and pale roses. Every petiole and blossom starts on
        // one of the woody leaders, which in turn stay fixed to the wall.
        void Climber(float x,float height,int sign,Color flower){  // ↳ Definiert die Aktion Climber
            var root=new Vector3(x,.023f,.126f);  // ↳ Initialisiert root mit ein neues Objekt vom Typ Vector3
            for(int vine=0;vine<3;vine++){  // ↳ Wiederholt den Schritt, solange vine<3
                int steps=12+vine*4;  // ↳ Initialisiert steps mit 12+vine*4
                var prev=root;  // ↳ Initialisiert prev mit root
                for(int i=1;i<=steps;i++){  // ↳ Wiederholt den Schritt, solange i<=steps
                    float t=(float)i/steps;  // ↳ Initialisiert t mit (float)i/steps
                    float rise=t*height*(.73f+.12f*vine);  // ↳ Initialisiert rise mit t*height*(.73f+.12f*vine)
                    float bend=Mathf.Sin(7*t+vine*1.98f)*(.072f+.054f*t);  // ↳ Initialisiert bend mit Mathf.Sin(7*t+vine*1.98f)*(.072f+.054f*t)
                    var stem=new Vector3(x+sign*(bend+.08f*t*(vine-1)),rise,.149f+.045f*Mathf.Sin(19*t+vine));  // ↳ Initialisiert stem mit ein neues Objekt vom Typ Vector3
                    Beam(prev,stem,.014f,.014f,new("55442c"));  // ↳ Ruft Beam auf
                    for(int j=-1;j<=1;j+=2){  // ↳ Wiederholt den Schritt, solange j<=1
                        var tip=stem+new Vector3(j*Rand(.053f,.106f),Rand(.006f,.095f),Rand(.041f,.107f));  // ↳ Initialisiert tip mit stem+new Vector3(j*Rand(.053f,.106f),Rand(…
                        var tint=Vary(new Color(i>steps-4?"708732":"405725"),.2f);  // ↳ Initialisiert tint mit Vary(new Color(i>steps-4?"708732":"405725"…
                        Lamina(stem,tip,Z+Y*.48f,.045f,tint,false);  // ↳ Ruft Lamina auf
                        Lamina(stem,tip+Y*Rand(-.116f,-.044f)+Z*.023f,Y+Z*.41f,.033f,tint,false);  // ↳ Ruft Lamina auf
                    }  // ↳ Ende von Zählschleife
                    if(i>4&&(i*7+vine*3)%8<2){  // ↳ Führt den Zweig aus, wenn i>4&&(i*7+vine*3)%8<2
                        var bud=stem+new Vector3(bend*.51f,.046f,.151f);  // ↳ Initialisiert bud mit stem+new Vector3(bend*.51f,.046f,.151f)
                        Beam(stem,bud,.006f,.006f,new("43572b"));  // ↳ Ruft Beam auf
                        var face=(Z+Y*.52f+X*(vine-1)*.86f).Normalized();  // ↳ Initialisiert face mit (Z+Y*.52f+X*(vine-1)*.86f).Normalized()
                        Coneflower(bud,face,Rand(.062f,.092f),flower,8,i);  // ↳ Ruft Coneflower auf
                        Coneflower(bud+face*.014f,face,.046f,flower.Lerp(chalk,.23f),6,i+.81f);  // ↳ Ruft Coneflower auf
                    }  // ↳ Ende von Bedingung i>4&&(i*7+vine*3)%8<2
                    prev=stem;  // ↳ Setzt prev auf stem
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Climber
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
