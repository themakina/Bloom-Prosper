using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        // Petals are small cupped surfaces attached to a common receptacle.
        // A pale edge separates the inflorescence from the leaves in backlight.
        void Blossom(Vector3 centre,float size,Color tint,float turn)  // ↳ Definiert die Aktion Blossom
        {  // ↳ Beginn von Blossom
            var n=(Z+Y*(.39f+.31f*MathF.Cos(turn))+X*.43f*MathF.Sin(turn)).Normalized();  // ↳ Initialisiert n mit (Z+Y*(.39f+.31f*MathF.Cos(turn))+X*…
            Coneflower(centre,n,size,tint,6+(int)Math.Abs(turn*7)%4,turn);  // ↳ Ruft Coneflower auf
        }  // ↳ Ende von Blossom

        void Mouldings(float span,float roof,Color wood,bool shutters)  // ↳ Definiert die Aktion Mouldings
        {  // ↳ Beginn von Mouldings
            float h=roof-.44f;  // ↳ Initialisiert h mit roof-.44f
            Box(0,.368f,.054f,span+.052f,.075f,.119f,stone,Coat.Mineral);  // ↳ Ruft Box auf
            Box(0,roof-.087f,.063f,span+.22f,.112f,.161f,Tone(wood,.78f));  // ↳ Ruft Box auf
            Box(0,roof-.022f,.101f,span+.26f,.052f,.186f,Tone(wood,1.12f));  // ↳ Ruft Box auf
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                float at=(span*.5f-.067f)*side;  // ↳ Initialisiert at mit (span*.5f-.067f)*side
                Box(at,.4f+h*.5f,.026f,.105f,h-.109f,.093f,wood);  // ↳ Ruft Box auf
                Box(at,.453f,.052f,.128f,.109f,.101f,Tone(wood,.75f));  // ↳ Ruft Box auf
                if(shutters){  // ↳ Führt den Zweig aus, wenn shutters
                    float x=span*.303f*side;  // ↳ Initialisiert x mit span*.303f*side
                    Box(x,2.225f,.08f,1.288f,.087f,.18f,Tone(wood,1.18f));  // ↳ Ruft Box auf
                    Box(x,2.294f,.054f,1.33f,.063f,.159f,concrete,Coat.Lime);  // ↳ Ruft Box auf
                    foreach(int dir in new[]{-1,1}){  // ↳ Verarbeitet jedes dir aus new[]{-1,1}
                        float edge=x+dir*.786f;  // ↳ Initialisiert edge mit x+dir*.786f
                        foreach(float y in new[]{1.106f,2.019f}){  // ↳ Verarbeitet jedes y aus new[]{1.106f,2.019f}
                            ShutterBand(edge,dir,y,.124f);  // ↳ Der Kloben verbindet das Ladenband mit dem Pfosten am Fenster.
                        }  // ↳ Ende von Schleife über new[]{1.106f,2.019f}
                    }  // ↳ Ende von Schleife über new[]{-1,1}
                }  // ↳ Ende von Bedingung shutters
            }  // ↳ Ende von Schleife über new[]{-1,1}
            int brackets=(int)(span/.622f);  // ↳ Initialisiert brackets mit (int)(span/.622f)
            for(int j=0;j<brackets;j++){  // ↳ Wiederholt den Schritt, solange j<brackets
                float x=span*((j+.5f)/brackets-.5f);  // ↳ Initialisiert x mit span*((j+.5f)/brackets-.5f)
                Beam(new(x,roof-.153f,.03f),new(x,roof-.047f,.341f),.081f,.093f,wood);  // ↳ Ruft Beam auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Mouldings

        void ShutterBand(float edge,int dir,float y,float z){  // ↳ Band, gekröpfter Träger und Drehzapfen teilen die Achse am inneren Ladenrand.
            float pin=edge-dir*.155f;  // ↳ Der Drehpunkt liegt zwischen Pfosten und Holzblatt.
            Box(edge,y,z,.25f,.046f,.029f,iron,Coat.Iron);  // ↳ Das Flacheisen liegt außen auf den Lamellen.
            Box(pin,y,.128f,.095f,.038f,.067f,graphite,Coat.Iron);  // ↳ Der Träger greift auf Rahmen und Band.
            Turn(new(pin,y-.061f,.165f),new(pin,y+.061f,.165f),.016f,.016f,zinc,Coat.Iron,6);  // ↳ Der sichtbare Stift zeigt die Schwenkachse.
            Turn(new(edge-.093f*dir,y,z+.011f),new(edge-.093f*dir,y,z+.032f),.016f,.013f,brass,Coat.Iron,6);  // ↳ Der Niet sitzt auf dem Band und bleibt vom Rahmenlack unabhängig.
        }  // ↳ Ende des Ladenbeschlags.
        void HouseHinges(){  // ↳ Vom Vorplatz aus sitzt der Anschlag links und das Türschloss rechts.
            foreach(float y in new[]{.58f,1.87f}){  // ↳ Oberes und unteres Türband haben denselben Drehpunkt in der Draufsicht.
                Box(-.54f,y,.154f,.078f,.083f,.075f,graphite,Coat.Iron);  // ↳ Die Zargenhälfte überbrückt den Rücksprung zum Türblatt.
                Box(-.452f,y,.184f,.105f,.065f,.017f,iron,Coat.Iron);  // ↳ Das zweite Bandblatt ist auf dem linken Holzprofil befestigt.
                Turn(new(-.503f,y-.081f,.195f),new(-.503f,y+.081f,.195f),.02f,.02f,zinc,Coat.Iron,8);  // ↳ Der Bandstift liegt vor der Fuge.
                Turn(new(-.43f,y,.19f),new(-.43f,y,.204f),.013f,.011f,brass,Coat.Iron,6);  // ↳ Der Schraubenkopf bleibt auf dem schmalen Profil.
            }  // ↳ Ende beider Türbänder.
            Box(.532f,.83f,.143f,.058f,.152f,.053f,zinc,Coat.Iron);  // ↳ Das Schließblech sitzt an der rechten Zarge auf Höhe des Schlosses.
        }  // ↳ Ende der Beschläge des Landhauses.
        void DoorTrim(Color paint,bool cafe,bool small)  // ↳ Der Eingang des Landhauses besitzt eigene Türbänder.
        {  // ↳ Beginn von DoorTrim
            // Raised profiles with a bevel around the timber cassette.
            Color bright=Tone(paint,1.29f);  // ↳ Initialisiert bright mit Tone(paint,1.29f)
            foreach(int k in new[]{-1,1}){  // ↳ Verarbeitet jedes k aus new[]{-1,1}
                Box(k*.443f,1.207f,.166f,.092f,2.023f,.027f,bright);  // ↳ Ruft Box auf
                if(!small)foreach(float y in new[]{.58f,1.87f})Box(k*.496f,y,.174f,.031f,.123f,.036f,iron,Coat.Iron);  // ↳ Die übrigen Dorfeingänge behalten ihre Zierplatten.
            }  // ↳ Ende von Schleife über new[]{-1,1}
            if(small)HouseHinges();  // ↳ Nur das Landhaus erhält den einseitigen Anschlag.
            if(!cafe){  // ↳ Führt den Zweig aus, wenn !cafe
                Box(0,.535f,.168f,.779f,.477f,.032f,Tone(paint,.67f));  // ↳ Ruft Box auf
                Box(0,.535f,.194f,.688f,.371f,.028f,bright);  // ↳ Ruft Box auf
                for(int k=0;k<4;k++)Box((k-1.5f)*.158f,.535f,.214f,.148f,.314f,.017f,paint);  // ↳ Wiederholt den Schritt, solange k<4
                for(int i=0;i<3;i++)Box(.109f+i*.087f,1.553f,.169f,.075f,1.235f,.029f,Tone(paint,1+i*.1f));  // ↳ Wiederholt den Schritt, solange i<3
            }  // ↳ Ende von Bedingung !cafe
            Box(0,.235f,.17f,.926f,.073f,.024f,zinc,Coat.Iron);  // ↳ Ruft Box auf
            Box(0,.182f,.437f,.857f,.02f,.37f,new Color("634533"),Coat.Timber);  // ↳ Ruft Box auf
            for(int i=-3;i<=3;i++)Box(0,.194f,.44f+i*.042f,.818f,.009f,.014f,new Color("937754"));  // ↳ Wiederholt den Schritt, solange i<=3
            Box(.359f,.829f,.179f,.079f,.096f,.026f,iron,Coat.Iron);  // ↳ Ruft Box auf
            Turn(new(.359f,.83f,.183f),new(.359f,.83f,.207f),.019f,.019f,brass,Coat.Iron,8);  // ↳ Ruft Turn auf
            float lamp=small?PorchZ:.158f;  // ↳ Vor dem Landhaus hängt die Leuchte im freien Raum unter dem Vordach.
            if(small)Box(PorchX,2.315f,lamp,.036f,.135f,.036f,iron,Coat.Iron);  // ↳ Die Aufhängung reicht von der Haube bis ins Vordach.
            else Box(PorchX,2.142f,.064f,.112f,.216f,.122f,iron,Coat.Iron);  // ↳ An den übrigen Häusern bleibt die Wandhalterung.
            Turn(new(PorchX,2.043f,lamp),new(PorchX,2.221f,lamp),.071f,.062f,new Color("f0d5aa"),Coat.Linen,8);  // ↳ Das Milchglas folgt dem Licht im Haus.
            Turn(new(PorchX,2.219f,lamp),new(PorchX,2.26f,lamp),.094f,.053f,graphite,Coat.Iron,8);  // ↳ Deckel über dem Glas.
            Turn(new(PorchX,2.027f,lamp),new(PorchX,2.049f,lamp),.078f,.085f,graphite,Coat.Iron,8);  // ↳ Der untere Rand bleibt vor dem Ladenband.
        }  // ↳ Ende von DoorTrim

        // Interlocking clay pantiles. The roll, central channel and lower
        // return share UVs across the whole tile. The distance buffer joins
        // the same drip points with fewer edges, keeping the roof closed.
        void Pantile(Vector3 low,Vector3 high,Vector3 normal,float x,float size,Color clay,bool patina,int row,int piece,Coat shell)  // ↳ Definiert die Aktion Pantile
        {  // ↳ Beginn von Pantile
            if(!surfaces.TryGetValue(shell,out var s)){s=new Batch();surfaces.Add(shell,s);}  // ↳ Führt den Zweig aus, wenn !surfaces.TryGetValue(shell,out var s)
            bool slate=shell==Coat.Slate;  // ↳ Initialisiert slate mit shell==Coat.Slate
            var along=(high-low).Normalized();  // ↳ Initialisiert along mit (high-low).Normalized()
            float t=MathF.Sin(17.37f*piece+31.71f*row+.71f*x);  // ↳ Initialisiert t mit MathF.Sin(17.37f*piece+31.71f*row+.71f*x)
            var nose=low-along*(.009f+.004f*t)+normal*(.003f*t);  // ↳ Initialisiert nose mit low-along*(.009f+.004f*t)+normal*(.003f*t)
            var shoulder=high+along*.011f;  // ↳ Initialisiert shoulder mit high+along*.011f
            float rise=slate?.010f+.0037f*t:.031f+.0035f*t;  // ↳ Initialisiert rise mit je nach slate entweder .010f+.0037f*t oder .031f+.0035f*t
            var tone=Tone(clay,patina?.81f:.92f);  // ↳ Initialisiert tone mit Tone(clay,patina?.81f:.92f)
            var uv=new Vector2(piece*.167f+row*.069f,row*.187f+piece*.017f);  // ↳ Initialisiert uv mit ein neues Objekt vom Typ Vector2
            int start=s.position.Count;  // ↳ Initialisiert start mit s.position.Count
            const int count=6;  // ↳ Initialisiert count mit 6
            for(int j=0;j<count;j++){  // ↳ Wiederholt den Schritt, solange j<count
                (float u,float v,float slope)=j switch{  // ↳ Setzt (float u,float v,float slope) auf den passenden Fall für j
                    0=>(.008f,.51f,-.5f),1=>(.13f,1f,0f),2=>(.26f,.58f,.78f),  // ↳ Für 0 gilt (.008f,.51f,-.5f)
                    3=>(.41f,.07f,.25f),4=>(.72f,0f,-.06f),_=>(.992f,.41f,-.37f)};  // ↳ Für 3 gilt (.41f,.07f,.25f)
                if(slate){  // ↳ Führt den Zweig aus, wenn slate
                    float bevel=j==0||j==count-1?.34f:1;  // ↳ Initialisiert bevel mit je nach j==0||j==count-1 entweder .34f oder 1
                    v=bevel+.059f*MathF.Sin(14.4f*u+t*4);  // ↳ Setzt v auf bevel+.059f*MathF.Sin(14.4f*u+t*4)
                    slope=j==0?-.44f:j==count-1?.44f:.037f*t;  // ↳ Setzt slope auf je nach j==0 entweder -.44f oder j==count-1?.44f:…
                }  // ↳ Ende von Bedingung slate
                var wave=X*(x+u*size)+normal*(v*rise);  // ↳ Initialisiert wave mit X*(x+u*size)+normal*(v*rise)
                float chip=slate?.005f+.0053f*MathF.Sin(12.81f*j+piece*7.37f+row*4.19f):0;  // ↳ Initialisiert chip mit je nach slate entweder .005f+.0053f*Math… oder 0
                var edge=origin+basis*(nose+wave+along*(chip+(slate&&(j==0||j==count-1)?.012f:0)));  // ↳ Initialisiert edge mit origin+basis*(nose+wave+along*(chip+…
                var ridge=origin+basis*(shoulder+wave);  // ↳ Initialisiert ridge mit origin+basis*(shoulder+wave)
                var n=basis*(normal+X*slope).Normalized();  // ↳ Initialisiert n mit basis*(normal+X*slope).Normalized()
                var finish=Tone(tone,slate?1f+.1f*v:.92f+.12f*v);  // ↳ Die Unterkante des Schiefers bleibt hell, aber ohne cremefarbenen Saum.
                // Sample stone within a single shingle. The mesh itself owns
                // the overlapping lower lip and the staggered end joints.
                var a=uv+Vector2.Right*(u*(slate?.024f:.045f));  // ↳ Initialisiert a mit uv+Vector2.Right*(u*(slate?.024f:.045f))
                s.Add(edge,n,a,finish);  // ↳ Ergänzt edge in s
                s.Add(ridge,n,a+Vector2.Down*(slate?.034f:.098f),slate?Tone(clay,.65f):clay);  // ↳ Die Oberkante jeder Schieferplatte liegt dunkler im Schatten der nächsten Reihe, wie im Zielbild.
                s.Add(edge,basis*-along,a,finish);  // ↳ Ergänzt edge in s
                s.Add(edge-basis*normal*(.019f+.009f*v),basis*-along,a-Vector2.Down*.007f,Tone(tone,.48f));  // ↳ Ergänzt edge-basis*normal*(.019f+.009f*v… in s
            }  // ↳ Ende von Zählschleife
            bool forward=X.Cross(along).Dot(normal)<0;  // ↳ Initialisiert forward mit X.Cross(along).Dot(normal)<0
            void Strip(List<int> list,int from,int to){  // ↳ Definiert die lokale Funktion Strip
                int a=start+4*from,b=start+4*to;  // ↳ Legt a, b vom Typ int an
                if(!forward)(a,b)=(b,a);  // ↳ Setzt (a,b) auf (b,a), falls !forward
                list.AddRange([a,b,b+1,a,b+1,a+1]);  // ↳ Ruft list.AddRange mit [a,b,b+1,a,b+1,a+1] auf
                list.AddRange([a+2,a+3,b+3,a+2,b+3,b+2]);  // ↳ Ruft list.AddRange auf
            }  // ↳ Ende von Strip
            for(int j=0;j<count-1;j++)Strip(s.indices,j,j+1);  // ↳ Wiederholt den Schritt, solange j<count-1
            Strip(s.far,0,1);Strip(s.far,1,4);Strip(s.far,4,5);  // ↳ Ruft Strip auf
            // At street distance keep the clay variation, overlap and entire
            // drip edge. The subpixel folds are represented by the normal map.
            Strip(s.silhouette,0,5);  // ↳ Ruft Strip auf
        }  // ↳ Ende von Pantile

        void Drainage(float a,float eave,float z,float side,Vector3 knee)  // ↳ Definiert die Aktion Drainage
        {  // ↳ Beginn von Drainage
            var start=new Vector3(knee.X,.157f,knee.Z);  // ↳ Initialisiert start mit ein neues Objekt vom Typ Vector3
            var spout=start+Z*side*.173f-Y*.09f;  // ↳ Initialisiert spout mit start+Z*side*.173f-Y*.09f
            Turn(start,spout,.052f,.053f,zinc,Coat.Iron,9,false);  // ↳ Ruft Turn auf
            Turn(spout,spout+Z*(side*.005f),.039f,.039f,shadow,Coat.Iron,9);  // ↳ Ruft Turn auf
            Turn(knee+Y*.039f,knee-Y*.051f,.061f,.052f,graphite,Coat.Iron,8);  // ↳ Ruft Turn auf
            for(float x=.27f-a;x<a-.09f;x+=.847f){  // ↳ Wiederholt den Schritt, solange x<a-.09f
                Box(x,eave-.1f,z-.083f*side,.03f,.128f,.063f,zinc,Coat.Iron);  // ↳ Ruft Box auf
                Beam(new(x,eave-.158f,z),new(x,eave-.125f,z-.129f*side),.029f,.021f,iron,Coat.Iron);  // ↳ Ruft Beam auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Drainage

        void Bench(float x,float end,Color paint)  // ↳ Definiert die Aktion Bench
        {  // ↳ Beginn von Bench
            // Open slatted top and a row of empty seed trays, kept clear of
            // the live growing area in the centre of the greenhouse.
            for(int i=0;i<7;i++)  // ↳ Wiederholt den Schritt, solange i<7
                Box(x+(i-3)*.133f,.806f,0,.12f,.056f,2.88f,Vary(oak));  // ↳ Ruft Box auf
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                Box(x+side*.373f,.747f,0,.061f,.087f,2.882f,paint,Coat.Iron);  // ↳ Ruft Box auf
                foreach(float z in new[]{-1.211f,1.211f})  // ↳ Verarbeitet jedes z aus new[]{-1.211f,1.211f}
                    Box(x+side*.373f,.504f,z,.068f,.472f,.068f,paint,Coat.Iron);  // ↳ Ruft Box auf
                Beam(new(x+side*.373f,.351f,-1.211f),new(x+side*.373f,.748f,1.211f),.027f,.027f,paint,Coat.Iron);  // ↳ Ruft Beam auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
            for(int j=-1;j<=1;j++){  // ↳ Wiederholt den Schritt, solange j<=1
                var p=new Vector3(x,.841f,j*.57f);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Vector3
                Box(x,p.Y,p.Z,.612f,.012f,.443f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                for(int k=-2;k<=2;k++)Box(x+k*.15f,.872f,p.Z,.011f,.069f,.444f,paint,Coat.Iron);  // ↳ Wiederholt den Schritt, solange k<=2
                for(int k=-1;k<=1;k++)Box(x,.872f,p.Z+k*.219f,.612f,.069f,.012f,paint,Coat.Iron);  // ↳ Wiederholt den Schritt, solange k<=1
            }  // ↳ Ende von Zählschleife
            for(int j=0;j<3;j++){  // ↳ Wiederholt den Schritt, solange j<3
                var p=new Vector3(x-.167f+j*.172f,.838f,-1.122f);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Vector3
                var edge=p+Y*(.13f+.049f*j);  // ↳ Initialisiert edge mit p+Y*(.13f+.049f*j)
                Turn(p,edge,.054f,.079f,tile,Coat.Lime,9,false);  // ↳ Ruft Turn auf
                Turn(edge-Y*.018f,edge,.085f,.087f,oak,Coat.Lime,9,false);  // ↳ Ruft Turn auf
                Turn(edge-Y*.037f,edge-Y*.035f,.072f,.069f,old,Coat.Lime,9);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Zählschleife
            // Ties, gable ventilation and gutter shoe.
            Turn(new(x,1.96f,-end),new(x,1.96f,end),.016f,.016f,zinc,Coat.Iron,6);  // ↳ Ruft Turn auf
            for(int k=0;k<3;k++)  // ↳ Wiederholt den Schritt, solange k<3
                Box(MathF.Sign(x)*2.371f,2.198f+.076f*k,0,.433f,.033f,.046f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
        }  // ↳ Ende von Bench
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
