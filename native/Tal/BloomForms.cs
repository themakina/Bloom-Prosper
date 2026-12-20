using Godot;  // ↳ Importiert Godot
using V=Godot.Vector3;  // ↳ Verwendet V als Kürzel für Godot.Vector3
using static System.MathF;  // ↳ Importiert System.MathF
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Eigene Blütenformen der Schnittrosen und Lilien (BP-035.04). Beide wachsen im Beet in eigener Gestalt statt
// in einer geliehenen Wuchsform. Dieselben Blüten stehen in der Terrassenvase, liegen im Korb am Hofstand
// und erscheinen als Zeichen in Listen und in der Floristik. Lavendel und Sonnenblume behalten ihre Formen.
// Die Wiesenblumen aus der eigenen Wiese (Wildflowers.cs) zeigen in Vase, Korb und Liste Margerite, Wiesensalbei
// und Klatschmohn im Wechsel, in den Farben der Blütengruppen der Landschaft (MeadowForms.cs).
public static partial class Crops  // ↳ Definiert die Klasse Crops
{  // ↳ Beginn von Crops
    sealed partial class Geometry  // ↳ Definiert die Klasse Geometry
    {  // ↳ Beginn von Geometry
        // Liefert true, wenn die Kultur hier ihre eigene Gestalt erhält.
        bool CutFlowerForm(string key,V p,float s,float angle,int stage){  // ↳ Wählt Rosenstrauch oder Lilienstängel
            if(key=="rose"){RoseBush(p,s,angle,stage);return true;}  // ↳ Rosen als Strauch mit gefiederten Blättern
            if(key=="lily"){LilyStem(p,s,angle,stage);return true;}  // ↳ Lilien als hoher Stängel mit Trichterblüten
            return false;  // ↳ Alle anderen Kulturen behalten ihre Wuchsform
        }  // ↳ Ende von CutFlowerForm

        // Fünf Triebe mit gefiederten Blättern. Ab dem dritten Stand färben sich die Knospen, erntereif öffnen sie sich.
        // Knospen und Blüten entstehen erst nach allem Laub. So verschieben ihre Zufallswerte beim Aufblühen weder Triebe noch Blätter.
        void RoseBush(V p,float s,float angle,int stage){  // ↳ Definiert die Aktion RoseBush
            var wood=new Color("5c7234");  // ↳ Grüne, verholzende Triebe
            var leaf=new Color("3b6a32");  // ↳ Dunkles, festes Rosenlaub
            var tips=new (V Top,V Axis,float Hue)[5];  // ↳ Spitze, Richtung und Farbton jedes Triebs für die Blüten
            for(int j=0;j<5;j++){  // ↳ Fünf Triebe rund um die Veredlungsstelle
                float turn=angle+j*Tau/5+Rand(-.22f,.22f);  // ↳ Richtung des Triebs
                var d=Dir(turn);  // ↳ Waagrechte Richtung des Triebs
                float rise=Rand(.66f,.86f);  // ↳ Höhe der Triebspitze in Metern bei voller Größe
                var mid=p+(d*.07f+Up*(rise*.5f))*s;  // ↳ Knick in halber Höhe
                var top=p+(d*Rand(.11f,.17f)+Up*rise)*s;  // ↳ Triebspitze
                Stalk(p,mid,.011f*s,.008f*s,wood);Stalk(mid,top,.008f*s,.005f*s,wood);  // ↳ Zweiteiliger Trieb
                for(int i=0;i<4;i++){  // ↳ Vier gefiederte Blätter je Trieb, wechselständig
                    var node=p.Lerp(top,.28f+.17f*i);  // ↳ Blattansatz am Trieb
                    float side=turn+(i%2==0?1.35f:-1.35f)+Rand(-.25f,.25f);  // ↳ Wechselständige Blattrichtung
                    var spine=node+(Dir(side)*.08f+Up*.018f)*s;  // ↳ Ende der Blattspindel
                    Stalk(node,spine,.0026f*s,.0018f*s,wood,true);  // ↳ Blattspindel
                    for(int k=0;k<5;k++){  // ↳ Zwei Fiederpaare und ein Endblättchen
                        var at=k==4?spine:node.Lerp(spine,.38f+.3f*(k/2));  // ↳ Ansatz des Blättchens an der Spindel
                        var ray=k==4?Dir(side):Dir(side+(k%2==0?1.05f:-1.05f));  // ↳ Paarige Blättchen stehen seitlich
                        Leaf(at,ray,.036f*s,.021f*s,.004f*s,.009f*s,-.18f,Tint(leaf,Rand(.86f,1.14f)),.05f,4);  // ↳ Eiförmiges Blättchen
                    }  // ↳ Ende des Blattes
                }  // ↳ Ende der Blätter
                tips[j]=(top,(top-mid).Normalized(),Rand(.88f,1.1f));  // ↳ Die Blüte setzt die Triebrichtung fort, der Farbton schwankt je Trieb
            }  // ↳ Ende der Triebe
            if(stage<3)return;  // ↳ Junge Triebe tragen noch keine Knospe
            foreach(var (top,axis,hue) in tips){  // ↳ Eine Knospe oder Blüte je Trieb
                if(stage==3)Bulb(top+axis*(.012f*s),axis,.012f*s,.024f*s,new("8e2236"),6,3,-.35f);  // ↳ Gefärbte, spitze Knospe
                else RoseBloom(top+axis*(.016f*s),axis,.05f*s,Tint(new("b8203c"),hue));  // ↳ Offene Blüte
            }  // ↳ Ende der Blüten
        }  // ↳ Ende von RoseBush

        // Fünf äußere Blütenblätter und eine gefüllte, eingerollte Mitte.
        void RoseBloom(V center,V axis,float size,Color petal){  // ↳ Definiert die Aktion RoseBloom
            Bulb(center-axis*(size*.18f),axis,size*.2f,size*.2f,new("4f6a2c"),6,3);  // ↳ Grüner Kelch unter der Blüte
            Flower(center,axis,size,5,Tint(petal,.92f),Tint(petal,.7f));  // ↳ Äußere Blütenblätter
            Bulb(center+axis*(size*.08f),axis,size*.42f,size*.34f,petal,9,4,.22f,.05f);  // ↳ Gefüllte Mitte mit gewellten Rändern
            Bulb(center+axis*(size*.26f),axis,size*.22f,size*.2f,Tint(petal,.8f),7,3,.3f);  // ↳ Eingerolltes Herz
        }  // ↳ Ende von RoseBloom

        // Ein hoher Stängel mit schmalen Blättern rundum. Oben stehen bis zu drei Knospen oder Trichterblüten.
        void LilyStem(V p,float s,float angle,int stage){  // ↳ Definiert die Aktion LilyStem
            var green=new Color("4e7f36");  // ↳ Frisches Stängelgrün
            var top=p+(Up*Rand(.86f,1.02f)+Dir(angle)*.035f)*s;  // ↳ Spitze des Stängels
            Stalk(p,top,.009f*s,.006f*s,green);  // ↳ Aufrechter Stängel
            for(int i=0;i<16;i++){  // ↳ Schmale Blätter in einer Schraube um den Stängel
                var node=p.Lerp(top,.08f+.05f*i);  // ↳ Blattansatz
                Leaf(node,Dir(angle+i*Step),(.12f-.004f*i)*s,.016f*s,.018f*s,.01f*s,-.22f,Tint(green,Rand(.86f,1.16f)),.03f,4);  // ↳ Lanzettliches Blatt
            }  // ↳ Ende der Blätter
            if(stage<3)return;  // ↳ Junge Stängel tragen noch keine Knospe
            int heads=stage==3?2:3;  // ↳ Kurz vor der Ernte zwei Knospen, erntereif drei Blüten
            for(int k=0;k<heads;k++){  // ↳ Blüten an kurzen Stielen
                var ray=Dir(angle+k*Tau/3+.5f);  // ↳ Blickrichtung der Blüte
                var start=top-Up*(.05f*k*s);  // ↳ Untere Blüten sitzen etwas tiefer
                var end=start+(ray*.06f+Up*.03f)*s;  // ↳ Ende des Blütenstiels
                Stalk(start,end,.004f*s,.003f*s,green);  // ↳ Blütenstiel
                var axis=(ray*.85f+Up*.5f).Normalized();  // ↳ Die Trichter zeigen schräg nach außen
                if(stage==3)Bulb(end+axis*(.03f*s),axis,.013f*s,.034f*s,new("dfe5c4"),6,3,-.3f);  // ↳ Lange, grünlich weiße Knospe
                else LilyTrumpet(end,axis,.07f*s,angle+k);  // ↳ Offene Trichterblüte
            }  // ↳ Ende der Blüten
        }  // ↳ Ende von LilyStem

        // Röhre, sechs zurückgebogene Blütenblätter und Staubgefäße mit goldenen Beuteln.
        void LilyTrumpet(V at,V axis,float size,float phase){  // ↳ Definiert die Aktion LilyTrumpet
            var white=new Color("f7f3e6");  // ↳ Reinweiße Madonnenlilie
            Bulb(at+axis*(size*.26f),axis,size*.14f,size*.26f,Tint(white,.9f),8,4,.7f);  // ↳ Trichterröhre
            var mouth=at+axis*(size*.5f);  // ↳ Öffnung des Trichters
            Flower(mouth,axis,size*.62f,6,white,new("e9d68a"));  // ↳ Sechs Blütenblätter mit gelbem Schlund
            var (u,v)=Basis(axis);  // ↳ Querachsen der Blüte
            for(int i=0;i<6;i++){  // ↳ Sechs Staubgefäße
                float a=phase+i*Tau/6;  // ↳ Winkel des Staubfadens
                var tip=mouth+(u*Cos(a)+v*Sin(a))*(size*.16f)+axis*(size*.22f);  // ↳ Ende des Staubfadens vor der Öffnung
                Stalk(mouth-axis*(size*.1f),tip,.0012f*size*10,.001f*size*10,new("c7d39a"),true);  // ↳ Feiner Staubfaden
                Bulb(tip,axis,.009f*size,.012f*size,new("d39a2a"),4,2,detail:true);  // ↳ Goldgelber Staubbeutel
            }  // ↳ Ende der Staubgefäße
        }  // ↳ Ende von LilyTrumpet
    }  // ↳ Ende von Geometry
}  // ↳ Ende von Crops

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        // Rosenblüte in Vase und Korb: Kelch, zwei Kränze gewölbter Blütenblätter und ein geschlossenes Herz.
        void RoseHead(Vector3 top,Vector3 axis,float phase,float size=1){  // ↳ Definiert die Aktion RoseHead
            var red=Vary(new Color("b3213c"));  // ↳ Tiefrote Edelrose
            var across=axis.Cross(Mathf.Abs(axis.Y)<.95f?Vector3.Up:Vector3.Forward).Normalized();  // ↳ Querachse zur Blütenachse
            Turn(top-axis*(.008f*size),top+axis*(.004f*size),.004f*size,.009f*size,new Color("4f6a2c"),Coat.Linen,8);  // ↳ Grüner Kelch
            for(int ring=0;ring<2;ring++){  // ↳ Äußerer und innerer Kranz
                for(int i=0;i<5;i++){  // ↳ Fünf Blütenblätter je Kranz
                    var ray=across.Rotated(axis,phase+i*Mathf.Tau/5+ring*.63f);  // ↳ Versetzt den inneren Kranz
                    var start=top+ray*(.003f*size)+axis*(.002f*size);  // ↳ Ansatz nahe der Mitte
                    var end=top+ray*((ring==0?.027f:.018f)*size)+axis*((ring==0?.013f:.02f)*size);  // ↳ Der innere Kranz steht steiler
                    Lamina(start,end,axis,(ring==0?.014f:.011f)*size,ring==0?red:red.Lightened(.08f),true);  // ↳ Gewölbtes Blütenblatt
                }  // ↳ Ende des Kranzes
            }  // ↳ Ende der Kränze
            Turn(top+axis*(.004f*size),top+axis*(.024f*size),.011f*size,.004f*size,red.Darkened(.18f),Coat.Linen,10);  // ↳ Geschlossenes Herz
        }  // ↳ Ende von RoseHead

        // Lilienblüte in Vase und Korb: Röhre, sechs Blütenblätter und goldene Staubbeutel.
        void LilyHead(Vector3 tip,Vector3 axis,float phase,float size=1){  // ↳ Definiert die Aktion LilyHead
            var white=Vary(new Color("f5f0e2"),.04f);  // ↳ Reinweiße Madonnenlilie
            var across=axis.Cross(Mathf.Abs(axis.Y)<.95f?Vector3.Up:Vector3.Forward).Normalized();  // ↳ Querachse zur Blütenachse
            Turn(tip,tip+axis*(.028f*size),.004f*size,.011f*size,white.Darkened(.06f),Coat.Linen,9,false);  // ↳ Trichterröhre
            for(int i=0;i<6;i++){  // ↳ Sechs Blütenblätter
                var ray=across.Rotated(axis,phase+i*Mathf.Tau/6);  // ↳ Richtung des Blütenblatts
                var start=tip+axis*(.024f*size)+ray*(.007f*size);  // ↳ Ansatz am Trichterrand
                var end=tip+axis*(.04f*size)+ray*(.04f*size);  // ↳ Die Spitzen biegen weit nach außen
                Lamina(start,end,axis,.011f*size,i%2==0?white:white.Lightened(.04f),true);  // ↳ Blütenblatt
                var anther=tip+axis*(.045f*size)+ray*(.011f*size);  // ↳ Staubbeutel vor der Öffnung
                Turn(tip+axis*(.02f*size),anther,.0007f*size,.0007f*size,new Color("c6d29a"),Coat.Linen,4,false);  // ↳ Staubfaden
                Round(anther,.0024f*size,.0045f*size,new Color("d39a2a"));  // ↳ Goldgelber Staubbeutel
            }  // ↳ Ende der Blütenblätter
        }  // ↳ Ende von LilyHead

        // Wiesenblumen in Vase und Korb: Margerite, Wiesensalbei und Klatschmohn im Wechsel nach der Nummer des Stiels.
        void MeadowHead(Vector3 top,Vector3 axis,float phase,int kind,float size=1){  // ↳ Definiert die Aktion MeadowHead
            var across=axis.Cross(Mathf.Abs(axis.Y)<.95f?Vector3.Up:Vector3.Forward).Normalized();  // ↳ Querachse zur Blütenachse
            if(kind%3==0){  // ↳ Margerite: weiße Zungenblüten um eine gelbe Scheibe
                var white=Vary(new Color("f4f1e6"),.04f);  // ↳ Weiß mit leichtem Elfenbeinton
                for(int i=0;i<13;i++){  // ↳ Dreizehn schmale Zungenblüten
                    var ray=across.Rotated(axis,phase+i*Mathf.Tau/13);  // ↳ Richtung der Zungenblüte
                    Lamina(top+ray*(.006f*size),top+ray*(.03f*size)-axis*(.003f*size),axis,.0055f*size,i%2==0?white:white.Darkened(.04f),true);  // ↳ Flach ausgebreitet, Spitzen leicht abwärts
                }  // ↳ Ende der Zungenblüten
                Turn(top-axis*(.002f*size),top+axis*(.005f*size),.008f*size,.006f*size,new Color("e2b324"),Coat.Linen,10);  // ↳ Gewölbte gelbe Scheibe
            }else if(kind%3==1){  // ↳ Wiesensalbei: Quirle violetter Lippenblüten an der Ähre
                for(int j=0;j<5;j++){  // ↳ Fünf Quirle von unten nach oben
                    var at=top-axis*((.036f-.008f*j)*size);  // ↳ Die Ähre nimmt die obersten vier Zentimeter des Stiels ein
                    float reach=(.011f-.0012f*j)*size;  // ↳ Die Lippen werden zur Spitze kürzer
                    for(int k=0;k<3;k++){  // ↳ Drei Lippenblüten je Quirl
                        var ray=across.Rotated(axis,phase+k*Mathf.Tau/3+j*1.03f);  // ↳ Versetzt die Quirle gegeneinander
                        var violet=Vary(new Color(k==1?"8852b2":"67469c"),.08f);  // ↳ Dieselben Töne wie der Wiesensalbei der Landschaft
                        Lamina(at+ray*(.002f*size),at+ray*reach+axis*(.006f*size),axis,.0045f*size,violet,true);  // ↳ Aufgerichtete Oberlippe
                    }  // ↳ Ende des Quirls
                }  // ↳ Ende der Quirle
                Turn(top-axis*(.004f*size),top+axis*(.004f*size),.0025f*size,.0012f*size,new Color("c0a3ed"),Coat.Linen,6);  // ↳ Helle Knospenspitze
            }else{  // ↳ Klatschmohn: vier breite rote Kronblätter als offene Schale
                var red=Vary(new Color("d8261c"),.05f);  // ↳ Leuchtendes Mohnrot
                for(int i=0;i<4;i++){  // ↳ Vier Kronblätter
                    var ray=across.Rotated(axis,phase+i*Mathf.Tau/4);  // ↳ Richtung des Kronblatts
                    Lamina(top+ray*(.003f*size),top+ray*(.026f*size)+axis*(.014f*size),axis,.019f*size,i%2==0?red:red.Darkened(.08f),true);  // ↳ Breit und schalenförmig nach oben gewölbt
                }  // ↳ Ende der Kronblätter
                Turn(top,top+axis*(.006f*size),.0055f*size,.0035f*size,new Color("1f1a17"),Coat.Linen,8);  // ↳ Schwarzer Fleck mit Staubgefäßen
                Turn(top+axis*(.006f*size),top+axis*(.009f*size),.0045f*size,.001f*size,new Color("6b7a3c"),Coat.Linen,8);  // ↳ Grüne Samenkapsel mit Narbe
            }  // ↳ Ende der drei Arten
        }  // ↳ Ende von MeadowHead

        // Gebundene Stiele im Verkaufskorb am Hofstand.
        void CutStems(string crop){  // ↳ Definiert die Aktion CutStems
            bool meadow=crop==Valley.Wildflower;  // ↳ Wiesenblumen liegen als bunt gemischter Bund
            var green=new Color(crop=="rose"?"4b6b34":meadow?"5d8a43":"5f8c46");  // ↳ Stielgrün der Art
            int count=meadow?6:5;  // ↳ Je zwei Margeriten, Salbeiähren und Mohnblüten, sonst fünf Stiele
            for(int i=0;i<count;i++){  // ↳ Stiele nebeneinander
                var blossom=new Vector3(meadow?(i-2.5f)*.029f:(i-2)*.034f,Rand(.07f,.12f),Rand(.02f,.07f));  // ↳ Blüten fächern über den Korbrand
                Turn(new(0,-.077f,-.114f),blossom,meadow?.0025f:.004f,meadow?.003f:.005f,green,Coat.Lime,5,false);  // ↳ Stiel aus dem Bund, Wiesenblumen zarter
                var axis=(blossom-new Vector3(0,-.077f,-.114f)).Normalized();  // ↳ Die Blüte setzt den Stiel fort
                if(crop=="rose")RoseHead(blossom,axis,i*.7f,1.15f);  // ↳ Rose
                else if(meadow)MeadowHead(blossom,axis,i*.8f,i,1.25f);  // ↳ Margerite, Wiesensalbei oder Mohn
                else LilyHead(blossom,axis,i*.9f,1.1f);  // ↳ Lilie
            }  // ↳ Ende der Stiele
        }  // ↳ Ende von CutStems
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // Zeichen der Rose, der Lilie und der Wiesenblumen in Listen, im Handel und in der Floristik.
    void BloomIcon(string key,float x,float y,float size){  // ↳ Definiert die Aktion BloomIcon
        float s=size*.5f;  // ↳ Halbe Zeichengröße
        Vector2 P(float a,float b)=>new(x+s*a,y+s*b);  // ↳ Punkt relativ zur Mitte
        if(key==Valley.Wildflower){  // ↳ Drei Stiele: Margerite, Wiesensalbei und Klatschmohn
            var daisy=P(-.44f,-.28f);var sage=P(0,-.62f);var poppy=P(.44f,-.24f);  // ↳ Blütenköpfe, die Salbeiähre ragt am höchsten
            foreach(var head in new[]{daisy,sage,poppy})DrawLine(new(x+(head.X-x)*.3f,y+s*.95f),head,new("4b7a34"),Mathf.Max(1,s*.07f),true);  // ↳ Stiele aus einem Bund
            for(int i=0;i<10;i++){float a=i*Mathf.Tau/10;DrawLine(daisy,daisy+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*s*.3f,new("f6f3ea"),Mathf.Max(1,s*.09f),true);}  // ↳ Weiße Zungenblüten
            DrawCircle(daisy,s*.1f,new("e2b324"));  // ↳ Gelbe Scheibe
            for(int i=0;i<5;i++){  // ↳ Fünf violette Quirle der Salbeiähre, unten breiter
                var at=sage+new Vector2(0,s*.11f*i);float r=s*(.045f+.009f*i);  // ↳ Höhe und Breite des Quirls
                DrawCircle(at+new Vector2(-r*.8f,0),r,new("67469c"));DrawCircle(at+new Vector2(r*.8f,0),r,new("8852b2"));  // ↳ Zwei Lippen je Quirl
            }  // ↳ Ende der Quirle
            DrawCircle(sage-new Vector2(0,s*.07f),s*.035f,new("c0a3ed"));  // ↳ Helle Knospenspitze
            DrawCircle(poppy,s*.28f,new("b8201a"));DrawCircle(poppy+new Vector2(s*.04f,-s*.04f),s*.22f,new("e0372a"));  // ↳ Mohnschale mit hellerem Innenrand
            DrawCircle(poppy,s*.07f,new("1f1a17"));  // ↳ Schwarzer Fleck
            return;  // ↳ Wiesenblumen fertig
        }  // ↳ Ende der Wiesenblumen
        DrawLine(P(.04f,.95f),P(0,-.05f),new("4b7a34"),Mathf.Max(1,s*.09f),true);  // ↳ Stiel
        foreach(float side in new[]{-1f,1f}){  // ↳ Ein Blatt links und rechts
            var root=P(.02f,.5f+.12f*side);  // ↳ Blattansatz am Stiel
            var tip=P(.5f*side,.32f+.1f*side);  // ↳ Blattspitze
            var mid=(root+tip)*.5f;var across=(tip-root).Orthogonal().Normalized()*s*(key=="rose"?.13f:.06f);  // ↳ Rosenblatt breit, Lilienblatt schmal
            DrawColoredPolygon([root,mid+across,tip,mid-across],new("3f7231"));  // ↳ Blattfläche
        }  // ↳ Ende der Blätter
        if(key=="rose"){  // ↳ Rosenblüte von der Seite
            DrawCircle(P(0,-.36f),s*.5f,new("8d1a30"));DrawCircle(P(.05f,-.4f),s*.42f,new("b8233e"));  // ↳ Blütenkopf mit Schattenrand
            DrawArc(P(.03f,-.38f),s*.27f,-2.6f,1.9f,16,new("dc5a6c"),Mathf.Max(1,s*.07f),true);  // ↳ Äußere Blattkante
            DrawArc(P(.06f,-.42f),s*.13f,-.4f,3.8f,12,new("e7808e"),Mathf.Max(1,s*.06f),true);  // ↳ Eingerolltes Herz
            DrawColoredPolygon([P(-.16f,-.02f),P(0,-.12f),P(.18f,-.02f),P(0,.06f)],new("4f6a2c"));  // ↳ Kelchblätter
            return;  // ↳ Rose fertig
        }  // ↳ Ende der Rose
        var heart=P(0,-.38f);  // ↳ Mitte der Lilienblüte
        for(int i=0;i<6;i++){  // ↳ Sechs Blütenblätter als Stern
            float a=i*Mathf.Tau/6-Mathf.Pi*.5f;var ray=new Vector2(Mathf.Cos(a),Mathf.Sin(a));  // ↳ Richtung des Blütenblatts
            var side=ray.Orthogonal()*s*.14f;var tip=heart+ray*s*.62f;  // ↳ Breite und Spitze
            DrawColoredPolygon([heart+side*.4f,heart+ray*s*.3f+side,tip,heart+ray*s*.3f-side,heart-side*.4f],i%2==0?new("f6f2e6"):new("e9e3d2"));  // ↳ Blütenblatt
        }  // ↳ Ende der Blütenblätter
        DrawCircle(heart,s*.12f,new("e2c95a"));  // ↳ Gelber Schlund
        for(int i=0;i<3;i++)DrawCircle(heart+new Vector2(Mathf.Cos(i*2.1f+.4f),Mathf.Sin(i*2.1f+.4f))*s*.2f,s*.05f,new("c4791f"));  // ↳ Staubbeutel
    }  // ↳ Ende von BloomIcon
}  // ↳ Ende von Hud
