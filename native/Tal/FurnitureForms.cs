using Godot;  // ↳ Baupläne für Sitzmöbel, Tische, Betten, Schränke und Regale.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Formen der Gruppen Sitzen, Tische, Betten sowie Schränke und Regale aus TalCore/Einrichtung.psv. Achsen und Grenzen wie in FurnitureModel.cs:
// x quer, y ab Fußboden, z von hinten (−) nach vorn zur Bedienseite (+). hx ist die halbe nutzbare Breite, zb und zf sind Rück- und Vorderkante.
// Möbel mit Ablage halten ihre Platte über der Mitte jeder Zelle, weil Lampen und Vasen dort stehen.

public static partial class Architecture  // ↳ Ergänzt den Möbelbau.
{  // ↳ Beginn der Formen.
    sealed partial class Builder  // ↳ Möbelformen im Baukasten.
    {  // ↳ Beginn der Formen im Baukasten.
        void Chair(int style){  // ↳ 0 Küchenstuhl mit Latten, 1 Sprossenstuhl, 2 Polsterstuhl mit Holzgestell.
            var (frame,wood)=style==2?(walnut,Coat.Furnish):(pieceColour,pieceCoat);  // ↳ Gestell in der Variante oder in dunklem Holz.
            foreach(var (x,z) in new[]{(-.19f,-.19f),(.19f,-.19f),(-.19f,.19f),(.19f,.19f)})Pillar(x,z,0,.44f,.019f,frame,wood,.016f);  // ↳ Vier Beine.
            Slab(-.19f,.19f,.14f,.16f,-.2f,-.18f,frame,wood);Slab(-.19f,.19f,.14f,.16f,.18f,.2f,frame,wood);  // ↳ Zwei Querstreben.
            if(style==2)Slab(-.22f,.22f,.43f,.51f,-.22f,.22f,pieceColour,pieceCoat);else Slab(-.22f,.22f,.43f,.47f,-.22f,.22f,frame,wood);  // ↳ Gepolsterte oder hölzerne Sitzfläche.
            Pillar(-.19f,-.19f,.47f,.92f,.017f,frame,wood);Pillar(.19f,-.19f,.47f,.92f,.017f,frame,wood);  // ↳ Hintere Pfosten der Lehne.
            if(style==0)foreach(float y in new[]{.6f,.72f,.84f})Slab(-.18f,.18f,y,y+.06f,-.205f,-.18f,frame,wood);  // ↳ Drei Lehnenlatten.
            if(style==1){Slab(-.2f,.2f,.84f,.92f,-.215f,-.175f,frame,wood);for(int i=0;i<5;i++)Pillar(-.12f+.06f*i,-.195f,.47f,.84f,.009f,frame,wood,-1,5);}  // ↳ Kopfbrett und fünf Sprossen.
            if(style==2)Slab(-.18f,.18f,.55f,.9f,-.215f,-.16f,pieceColour,pieceCoat);  // ↳ Gepolsterte Lehne.
        }  // ↳ Ende von Chair
        void Stool(){  // ↳ Runder Hocker mit vier gespreizten Beinen.
            Pillar(0,0,.43f,.47f,.18f,pieceColour,pieceCoat,-1,14);  // ↳ Sitzscheibe.
            foreach(var (x,z) in new[]{(-1f,-1f),(1f,-1f),(-1f,1f),(1f,1f)})Strut(new(x*.1f,.43f,z*.1f),new(x*.15f,.02f,z*.15f),.017f,pieceColour,pieceCoat);  // ↳ Gespreizte Beine.
            Strut(new(-.13f,.16f,-.13f),new(.13f,.16f,.13f),.01f,pieceColour,pieceCoat);Strut(new(.13f,.16f,-.13f),new(-.13f,.16f,.13f),.01f,pieceColour,pieceCoat);  // ↳ Gekreuzte Streben.
        }  // ↳ Ende von Stool
        void BarStool(){  // ↳ Barhocker mit Standteller, Säule, Fußring und Sitz.
            Pillar(0,0,0,.035f,.2f,pieceColour,pieceCoat,-1,16);Pillar(0,0,.035f,.72f,.025f,pieceColour,pieceCoat);  // ↳ Standteller und Säule.
            Hoop(new(0,.3f,0),Y,.16f,.011f,pieceColour,pieceCoat,10);Strut(new(-.16f,.3f,0),new(.16f,.3f,0),.009f,pieceColour,pieceCoat);Strut(new(0,.3f,-.16f),new(0,.3f,.16f),.009f,pieceColour,pieceCoat);  // ↳ Fußring mit zwei Speichen.
            Pillar(0,0,.72f,.78f,.19f,pieceColour,pieceCoat,.18f,16);  // ↳ Sitz.
        }  // ↳ Ende von BarStool
        void Beanbag(){  // ↳ Sitzsack mit hochgeschobener Rückseite.
            Lump(new(0,.19f,.04f),.36f,.19f,.34f,pieceColour,pieceCoat,6,12);Lump(new(0,.34f,-.16f),.28f,.16f,.2f,Tone(pieceColour,.96f),pieceCoat,5,10);  // ↳ Sitzpolster und Rückenwulst.
        }  // ↳ Ende von Beanbag
        void Pouf(){  // ↳ Runder Pouf mit gewölbter Oberseite und dunklerer Kante.
            Pillar(0,0,0,.36f,.25f,pieceColour,pieceCoat,.26f,16);Lump(new(0,.36f,0),.26f,.06f,.26f,pieceColour,pieceCoat,4,16);  // ↳ Körper und Kuppe.
            Hoop(new(0,.36f,0),Y,.262f,.012f,Tone(pieceColour,.85f),pieceCoat,16);  // ↳ Biese.
        }  // ↳ Ende von Pouf
        void Armchair(int style){  // ↳ 0 Sessel, 1 Ohrensessel mit hoher Lehne und Wangen, 2 Clubsessel mit runden Armlehnen.
            float back=style==1?1.12f:style==2?.8f:.92f,arm=style==1?.62f:style==2?.6f:.66f,low=style==2?.06f:.13f;  // ↳ Höhe von Lehne, Armlehnen und Unterkante.
            Body(-.38f,.38f,low,.4f,-.36f,.34f);Body(-.27f,.27f,.4f,.51f,-.24f,.37f,1.04f);  // ↳ Unterbau und Sitzkissen.
            Body(-.38f,.38f,.4f,back,-.41f,-.24f,.97f);  // ↳ Rückenlehne.
            foreach(int s in new[]{-1,1}){  // ↳ Linke und rechte Seite.
                Body(s*.27f,s*.38f,.4f,arm,-.36f,.36f,.98f);  // ↳ Armlehne.
                if(style==2)Strut(new(s*.325f,arm,-.36f),new(s*.325f,arm,.36f),.055f,pieceColour,pieceCoat,10);  // ↳ Runde Wulst.
                if(style==1)Body(s*.3f,s*.38f,arm,back-.06f,-.41f,-.12f,.97f);  // ↳ Ohrenwangen.
            }  // ↳ Ende der Seiten.
            if(style!=2)foreach(var (x,z) in new[]{(-.33f,-.33f),(.33f,-.33f),(-.33f,.3f),(.33f,.3f)})Pillar(x,z,0,low,.022f,walnut,Coat.Furnish,.016f);  // ↳ Holzfüße.
            else foreach(var (x,z) in new[]{(-.32f,-.3f),(.32f,-.3f),(-.32f,.3f),(.32f,.3f)})Lump(new(x,.035f,z),.035f,.03f,.035f,walnut,Coat.Furnish,3,6);  // ↳ Kugelfüße.
        }  // ↳ Ende von Armchair
        void Rocker(){  // ↳ Schaukelstuhl mit Kufen, Sprossenlehne und Armlehnen.
            foreach(int s in new[]{-1,1}){  // ↳ Beide Seiten.
                float x=s*.22f;Vector3 K(float z)=>new(x,.04f+.09f*(z/.4f)*(z/.4f),z);  // ↳ Kufe als flacher Bogen.
                for(int i=0;i<4;i++)Strut(K(-.38f+.19f*i),K(-.19f+.19f*i),.018f,pieceColour,pieceCoat);  // ↳ Vier Bogenstücke.
                Pillar(x,-.18f,.05f,.44f,.017f,pieceColour,pieceCoat);Pillar(x,.2f,.05f,.44f,.017f,pieceColour,pieceCoat);  // ↳ Beine auf der Kufe.
                Strut(new(x,.44f,-.22f),new(x,1.04f,-.36f),.018f,pieceColour,pieceCoat);  // ↳ Schräger Lehnenpfosten.
                Strut(new(x,.64f,-.25f),new(x,.64f,.2f),.018f,pieceColour,pieceCoat);Pillar(x,.2f,.44f,.64f,.014f,pieceColour,pieceCoat);  // ↳ Armlehne mit Stütze.
            }  // ↳ Ende der Seiten.
            Body(-.22f,.22f,.42f,.46f,-.24f,.22f);  // ↳ Sitzfläche.
            Strut(new(-.22f,1.02f,-.355f),new(.22f,1.02f,-.355f),.024f,pieceColour,pieceCoat);  // ↳ Kopfholm.
            for(int i=0;i<5;i++){float x=-.12f+.06f*i;Strut(new(x,.46f,-.23f),new(x,1f,-.35f),.009f,pieceColour,pieceCoat,5);}  // ↳ Fünf Sprossen.
        }  // ↳ Ende von Rocker
        void SettleBench(float hx){  // ↳ Sitzbank mit Wangen und Lehne aus zwei Brettern.
            Body(-hx,hx,.42f,.46f,-.16f,.26f);  // ↳ Sitzbrett.
            foreach(float x in new[]{-hx+.08f,hx-.08f}){Body(x-.03f,x+.03f,0,.42f,-.14f,-.1f);Body(x-.03f,x+.03f,0,.42f,.18f,.22f);Body(x-.03f,x+.03f,.08f,.12f,-.14f,.22f);Body(x-.03f,x+.03f,.46f,.9f,-.17f,-.13f);}  // ↳ Beine, Fußholz und Lehnenpfosten.
            Body(-hx+.04f,hx-.04f,.58f,.66f,-.18f,-.15f,.97f);Body(-hx+.04f,hx-.04f,.76f,.86f,-.18f,-.15f,.97f);  // ↳ Zwei Lehnenbretter.
        }  // ↳ Ende von SettleBench
        void ChestBench(float hx){  // ↳ Truhenbank mit Kasten, Deckel, Rückwand und Armlehnen.
            Body(-hx+.02f,hx-.02f,0,.05f,-.28f,.23f,.8f);Body(-hx,hx,.05f,.44f,-.3f,.25f);Body(-hx,hx,.44f,.48f,-.31f,.27f,1.05f);  // ↳ Sockel, Kasten und Deckel.
            Body(-hx,hx,.48f,.92f,-.38f,-.31f,.98f);foreach(int s in new[]{-1,1})Body(s*(hx-.06f),s*hx,.48f,.7f,-.31f,.2f,.98f);  // ↳ Rückwand und Armlehnen.
            Body(-hx+.1f,-.05f,.1f,.39f,.25f,.265f,1.08f);Body(.05f,hx-.1f,.1f,.39f,.25f,.265f,1.08f);  // ↳ Zwei Füllungen vorn.
        }  // ↳ Ende von ChestBench
        void Sofa(float hx,int w,bool leather){  // ↳ Polstersofa mit Kissen je Platz, Ledersofa mit gerollten Armlehnen und Knopfheftung.
            float arm=.17f,inner=hx-arm;  // ↳ Breite der Armlehnen und halbe Sitzbreite.
            Body(-hx,hx,.1f,.38f,-.36f,.35f);Body(-hx,hx,.38f,.8f,-.41f,-.25f,.97f);  // ↳ Unterbau und Rückenteil.
            for(int i=0;i<w;i++){  // ↳ Ein Sitz- und Rückenkissen je Platz.
                float x0=-inner+2*inner*i/w,x1=-inner+2*inner*(i+1)/w;  // ↳ Breite des Platzes.
                Body(x0+.008f,x1-.008f,.38f,.51f,-.24f,.38f,1.03f);  // ↳ Sitzkissen.
                if(!leather)Body(x0+.01f,x1-.01f,.45f,.86f,-.26f,-.12f,1.01f);  // ↳ Rückenkissen.
            }  // ↳ Ende der Plätze.
            foreach(int s in new[]{-1,1}){  // ↳ Beide Armlehnen.
                Body(s*inner,s*hx,.38f,leather?.62f:.64f,-.4f,.38f,.98f);  // ↳ Armlehne.
                if(leather)Strut(new(s*(hx-.085f),.64f,-.4f),new(s*(hx-.085f),.64f,.38f),.085f,pieceColour,pieceCoat,10);  // ↳ Gerollte Wulst.
            }  // ↳ Ende der Armlehnen.
            if(leather)for(int r=0;r<2;r++)for(int i=0;i<w*3;i++)Lump(new(-inner+.12f+(2*inner-.24f)*i/(w*3-1),.58f+.12f*r,-.245f),.012f,.012f,.008f,Tone(pieceColour,.7f),pieceCoat,3,5);  // ↳ Knopfheftung der Lehne.
            foreach(float x in new[]{-hx+.06f,hx-.06f})foreach(float z in new[]{-.34f,.32f})Pillar(x,z,0,.1f,.022f,walnut,Coat.Furnish,.016f);  // ↳ Holzfüße.
        }  // ↳ Ende von Sofa
        void Chaise(float hx){  // ↳ Chaiselongue mit gerolltem Kopfende links und halber Lehne.
            Body(-hx,hx,.12f,.38f,-.32f,.34f);Body(-hx+.18f,hx,.38f,.48f,-.3f,.36f,1.03f);  // ↳ Unterbau und Liegepolster.
            Body(-hx,-hx+.18f,.38f,.74f,-.32f,.36f,.98f);Strut(new(-hx+.09f,.76f,-.32f),new(-hx+.09f,.76f,.36f),.09f,pieceColour,pieceCoat,10);  // ↳ Kopfende mit Rolle.
            Body(-hx,0,.38f,.78f,-.41f,-.29f,.97f);Lump(new(-hx+.3f,.56f,-.12f),.12f,.08f,.12f,Tone(pieceColour,.9f),pieceCoat);  // ↳ Halbe Lehne und Kissen.
            foreach(float x in new[]{-hx+.06f,hx-.06f})foreach(float z in new[]{-.28f,.3f})Pillar(x,z,0,.12f,.022f,walnut,Coat.Furnish,.014f);  // ↳ Gedrechselte Füße.
        }  // ↳ Ende von Chaise

        void Table(float hx){  // ↳ Esstisch mit Platte, Zarge und vier Beinen, Tafeln mit Mittelbeinen.
            Body(-hx+.02f,hx-.02f,.72f,.76f,-.38f,.38f,1.03f);Body(-hx+.1f,hx-.1f,.63f,.72f,-.32f,.32f,.95f);  // ↳ Platte und Zarge.
            foreach(float x in new[]{-hx+.08f,hx-.08f})foreach(float z in new[]{-.31f,.31f})Body(x-.027f,x+.027f,0,.72f,z-.027f,z+.027f);  // ↳ Vier Beine.
            if(hx>1.2f)foreach(float z in new[]{-.31f,.31f})Body(-.027f,.027f,0,.72f,z-.027f,z+.027f);  // ↳ Mittelbeine der langen Tafel.
        }  // ↳ Ende von Table
        void FarmTable(float hx){  // ↳ Bauerntisch mit dicker Platte auf zwei Böcken und Längsholz.
            Body(-hx,hx,.72f,.78f,-.4f,.4f,1.03f);  // ↳ Dicke Platte.
            foreach(float x in new[]{-hx+.22f,hx-.22f}){Body(x-.05f,x+.05f,0,.08f,-.34f,.34f,.92f);Body(x-.04f,x+.04f,.08f,.68f,-.08f,.08f);Body(x-.05f,x+.05f,.68f,.72f,-.34f,.34f,.92f);}  // ↳ Fuß, Ständer und Auflager je Bock.
            Body(-hx+.22f,hx-.22f,.3f,.38f,-.03f,.03f,.95f);  // ↳ Längsholz.
        }  // ↳ Ende von FarmTable
        void RoundTable(){  // ↳ Runder Tisch auf einer Säule mit vier Füßen.
            Pillar(0,0,.72f,.76f,.86f,Tone(pieceColour,1.03f),pieceCoat,-1,28);Pillar(0,0,.66f,.72f,.6f,Tone(pieceColour,.95f),pieceCoat,-1,20);  // ↳ Platte und Zarge.
            Pillar(0,0,.14f,.66f,.075f,pieceColour,pieceCoat,.06f,10);Lump(new(0,.3f,0),.11f,.07f,.11f,pieceColour,pieceCoat,4,10);  // ↳ Säule mit Wulst.
            foreach(var (x,z) in new[]{(1f,0f),(-1f,0f),(0f,1f),(0f,-1f)})Strut(new(0,.16f,0),new(x*.5f,.04f,z*.5f),.035f,pieceColour,pieceCoat);  // ↳ Vier ausgestellte Füße.
        }  // ↳ Ende von RoundTable
        void LowTable(){  // ↳ Couchtisch mit Ablageboden.
            Body(-.62f,.62f,.41f,.45f,-.3f,.3f,1.03f);Body(-.56f,.56f,.1f,.12f,-.25f,.25f,.95f);  // ↳ Platte und Ablage.
            foreach(float x in new[]{-.56f,.56f})foreach(float z in new[]{-.25f,.25f})Body(x-.025f,x+.025f,0,.41f,z-.025f,z+.025f);  // ↳ Vier Beine.
        }  // ↳ Ende von LowTable
        void SideTable(float top,bool tea){  // ↳ Runder Beistelltisch auf drei Beinen, Teetisch mit Galerie auf einer Säule.
            float r=tea?.3f:.25f;  // ↳ Halbmesser der Platte.
            Pillar(0,0,top-.035f,top,r,Tone(pieceColour,1.03f),pieceCoat,-1,18);  // ↳ Platte.
            if(tea){Hoop(new(0,top+.012f,0),Y,r-.012f,.01f,pieceColour,pieceCoat,18);Pillar(0,0,.12f,top-.035f,.035f,pieceColour,pieceCoat,.028f);Lump(new(0,top*.55f,0),.06f,.05f,.06f,pieceColour,pieceCoat,4,8);}  // ↳ Galerie, Säule und Knauf.
            else Pillar(0,0,.2f,.22f,.185f,Tone(pieceColour,.95f),pieceCoat,-1,14);  // ↳ Zwischenboden.
            for(int i=0;i<3;i++){  // ↳ Drei Füße.
                float a=Mathf.Tau*i/3;var o=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));  // ↳ Richtung des Fußes.
                if(tea)Strut(Y*.14f,o*.28f+Y*.04f,.022f,pieceColour,pieceCoat);else Strut(o*.17f+Y*(top-.035f),o*.21f+Y*.02f,.017f,pieceColour,pieceCoat);  // ↳ Ausgestellt oder gerade.
            }  // ↳ Ende der Füße.
        }  // ↳ Ende von SideTable
        void Desk(float hx){  // ↳ Schreibtisch mit Schubladenblock rechts, Mittelschublade und Blende.
            Body(-hx,hx,.72f,.76f,-.38f,.36f,1.03f);  // ↳ Platte.
            Body(hx-.46f,hx-.02f,.04f,.72f,-.36f,.33f);Body(hx-.44f,hx-.04f,0,.04f,-.34f,.3f,.8f);  // ↳ Schubladenblock und Sockel.
            foreach(var (a,b) in new[]{(.06f,.26f),(.28f,.48f),(.5f,.7f)})DrawerFront(hx-.44f,hx-.04f,a,b,.33f);  // ↳ Drei Schubladen.
            foreach(float z in new[]{-.32f,.3f})Body(-hx+.03f,-hx+.08f,0,.72f,z-.025f,z+.025f);  // ↳ Zwei Beine links.
            Body(-hx+.06f,hx-.46f,.36f,.72f,-.36f,-.34f,.95f);DrawerFront(-hx+.12f,hx-.52f,.65f,.71f,.32f);  // ↳ Blende und Mittelschublade.
        }  // ↳ Ende von Desk
        void Bureau(){  // ↳ Sekretär mit Schubladen, schräger Schreibklappe und Aufsatz mit zwei Türen.
            Body(-.42f,.42f,.06f,.75f,-.32f,.18f);foreach(var (x,z) in new[]{(-.38f,-.28f),(.38f,-.28f),(-.38f,.14f),(.38f,.14f)})Pillar(x,z,0,.06f,.03f,pieceColour,pieceCoat,.024f);  // ↳ Unterteil auf vier Füßen.
            foreach(var (a,b) in new[]{(.1f,.3f),(.32f,.52f),(.54f,.72f)})DrawerFront(-.39f,.39f,a,b,.18f);  // ↳ Drei Schubladen.
            Tilted(new(0,.9f,.04f),X*.42f,new(0,.15f,-.14f),.012f,Tone(pieceColour,1.04f),pieceCoat);Pull(0,.84f,.13f);  // ↳ Schreibklappe mit Knopf.
            foreach(int s in new[]{-1,1})Body(s*.4f,s*.42f,.75f,1.05f,-.32f,-.1f);  // ↳ Seitenwangen neben der Klappe.
            Body(-.41f,.41f,1.05f,1.9f,-.32f,-.08f);DoorFront(-.39f,-.005f,1.08f,1.87f,-.08f,1);DoorFront(.005f,.39f,1.08f,1.87f,-.08f,-1);  // ↳ Aufsatz mit zwei Türen.
            Body(-.42f,.42f,1.9f,1.96f,-.34f,-.05f,.92f);  // ↳ Gesims.
        }  // ↳ Ende von Bureau
        void WallTable(){  // ↳ Schmale Wandkonsole mit Schublade und Ablageboden.
            Body(-.7f,.7f,.78f,.82f,-.38f,.12f,1.03f);Body(-.66f,.66f,.69f,.78f,-.36f,.08f,.95f);DrawerFront(-.3f,.3f,.7f,.77f,.08f);  // ↳ Platte, Zarge und Schublade.
            foreach(float x in new[]{-.64f,.64f})foreach(float z in new[]{-.34f,.06f})Body(x-.02f,x+.02f,0,.78f,z-.02f,z+.02f);  // ↳ Vier schlanke Beine.
            Body(-.64f,.64f,.12f,.14f,-.34f,.06f,.95f);  // ↳ Ablageboden.
        }  // ↳ Ende von WallTable
        void DropLeaf(){  // ↳ Klapptisch mit hängenden Seitenklappen.
            Body(-.21f,.21f,.7f,.74f,-.38f,.38f,1.03f);foreach(int s in new[]{-1,1})Body(s*.21f,s*.235f,.34f,.74f,-.36f,.36f);  // ↳ Mittelplatte und herabgeklappte Flügel.
            foreach(float x in new[]{-.15f,.15f})foreach(float z in new[]{-.32f,.32f})Body(x-.018f,x+.018f,0,.7f,z-.018f,z+.018f);  // ↳ Vier Beine.
            Body(-.15f,.15f,.08f,.11f,-.33f,.33f,.95f);Body(-.17f,.17f,.6f,.7f,-.34f,.34f,.95f);  // ↳ Fußholz und Zarge.
        }  // ↳ Ende von DropLeaf
        void Bistro(){  // ↳ Bistrotisch mit heller Steinplatte auf Metallfuß.
            Pillar(0,0,.71f,.74f,.32f,counterTop,Coat.Lacquer,-1,20);Hoop(new(0,.725f,0),Y,.322f,.012f,pieceColour,pieceCoat,20);  // ↳ Steinplatte mit Metallreif.
            Pillar(0,0,.03f,.71f,.026f,pieceColour,pieceCoat);Lump(new(0,.45f,0),.045f,.06f,.045f,pieceColour,pieceCoat,4,8);  // ↳ Säule mit Bund.
            foreach(var (x,z) in new[]{(1f,0f),(-1f,0f),(0f,1f),(0f,-1f)})Strut(new(0,.08f,0),new(x*.26f,.025f,z*.26f),.02f,pieceColour,pieceCoat);  // ↳ Vier Füße.
        }  // ↳ Ende von Bistro

        void Bed(float hx,float zb,float zf,int w,int style){  // ↳ 0 Holzbett, 1 Himmelbett, 2 Bauernbett mit Füllungen, 3 Kinderbett mit Schutzgitter.
            bool kid=style==3;float rail=kid?.28f:.36f,head=style==2?1.25f:kid?.8f:.95f,foot=style==2?.9f:kid?.7f:.6f;  // ↳ Höhe von Rahmen, Kopf- und Fußteil.
            Body(-hx,hx,.16f,rail,zb+.06f,zf-.05f);  // ↳ Bettrahmen.
            foreach(float x in new[]{-hx+.04f,hx-.04f})foreach(float z in new[]{zb+.04f,zf-.04f})Body(x-.04f,x+.04f,0,.18f,z-.04f,z+.04f,.95f);  // ↳ Vier Füße.
            Slab(-hx+.04f,hx-.04f,rail,rail+.16f,zb+.08f,zf-.07f,bedLinen,Coat.Cushion);  // ↳ Matratze mit Laken.
            Body(-hx,hx,.16f,head,zb,zb+.06f);Body(-hx,hx,.16f,foot,zf-.05f,zf);  // ↳ Kopf- und Fußteil.
            if(style==2){Body(-hx+.1f,hx-.1f,.5f,head-.1f,zb+.06f,zb+.07f,1.12f);Body(-hx+.1f,hx-.1f,.3f,foot-.1f,zf-.06f,zf-.05f,1.12f);Body(-.25f,.25f,head,head+.08f,zb,zb+.06f);}  // ↳ Helle Füllungen und Aufsatz.
            for(int i=0;i<w;i++){float x=-hx+2*hx*(i+.5f)/w;Lump(new(x,rail+.21f,zb+.28f),Math.Min(.3f,hx/w-.06f),.06f,.14f,porcelain,Coat.Cushion,4,10);}  // ↳ Ein Kissen je Liegeplatz.
            Slab(-hx+.03f,hx-.03f,rail+.14f,rail+.22f,zb+.55f,zf-.08f,kid?new Color("a9c2d6"):duvet,Coat.Cushion);Slab(-hx+.03f,hx-.03f,rail+.22f,rail+.235f,zb+.55f,zb+.75f,bedLinen,Coat.Cushion);  // ↳ Bettdecke mit umgeschlagenem Laken.
            if(style==1){  // ↳ Himmel auf vier Pfosten.
                foreach(float x in new[]{-hx+.035f,hx-.035f})foreach(float z in new[]{zb+.035f,zf-.035f}){Pillar(x,z,.16f,2.2f,.035f,pieceColour,pieceCoat);float cx=x-.07f*Math.Sign(x),cz=z-.03f*Math.Sign(z);Slab(cx-.06f,cx+.06f,.4f,2.12f,cz-.02f,cz+.02f,shadeCream,Coat.Cushion);}  // ↳ Pfosten mit gerafftem Vorhang.
                Body(-hx,hx,2.15f,2.2f,zb,zb+.06f);Body(-hx,hx,2.15f,2.2f,zf-.06f,zf);Body(-hx,-hx+.06f,2.15f,2.2f,zb,zf);Body(hx-.06f,hx,2.15f,2.2f,zb,zf);  // ↳ Rahmen oben.
                Slab(-hx+.03f,hx-.03f,2.2f,2.24f,zb+.03f,zf-.03f,shadeCream,Coat.Cushion);  // ↳ Stoffhimmel.
            }  // ↳ Ende des Himmels.
            if(kid){  // ↳ Schutzgitter an der rechten Seite und Stofftier.
                Strut(new(hx-.02f,rail+.32f,zb+.3f),new(hx-.02f,rail+.32f,zf-.3f),.015f,pieceColour,pieceCoat);for(float z=zb+.3f;z<=zf-.29f;z+=.15f)Pillar(hx-.02f,z,rail+.16f,rail+.32f,.01f,pieceColour,pieceCoat,-1,5);  // ↳ Holm und Stäbe.
                Lump(new(-hx+.25f,rail+.3f,zf-.25f),.08f,.09f,.07f,new Color("b98a5a"),Coat.Cushion);  // ↳ Stofftier am Fußende.
            }  // ↳ Ende des Kinderbetts.
        }  // ↳ Ende von Bed
        void MetalBed(float hx,float zb,float zf){  // ↳ Metallbett aus Rohren mit Messingkugeln.
            float p=hx-.035f;  // ↳ Lage der Pfosten.
            foreach(var (z,top) in new[]{(zb+.03f,1.05f),(zf-.03f,.78f)}){  // ↳ Kopf- und Fußgestell.
                foreach(float x in new[]{-p,p}){Pillar(x,z,0,top,.022f,pieceColour,pieceCoat);Lump(new(x,top+.025f,z),.03f,.03f,.03f,brassFit,Coat.Chrome,3,6);}  // ↳ Pfosten mit Kugel.
                Strut(new(-p,top-.05f,z),new(p,top-.05f,z),.016f,pieceColour,pieceCoat);Strut(new(-p,.42f,z),new(p,.42f,z),.014f,pieceColour,pieceCoat);  // ↳ Obere und untere Querstange.
                for(int i=1;i<6;i++){float x=-p+2*p*i/6;Pillar(x,z,.42f,top-.05f,.008f,pieceColour,pieceCoat,-1,5);}  // ↳ Fünf Stäbe.
            }  // ↳ Ende der Gestelle.
            foreach(float x in new[]{-p,p})Strut(new(x,.3f,zb+.03f),new(x,.3f,zf-.03f),.016f,pieceColour,pieceCoat);  // ↳ Seitenholme.
            Slab(-hx+.05f,hx-.05f,.3f,.48f,zb+.06f,zf-.06f,bedLinen,Coat.Cushion);Lump(new(0,.53f,zb+.28f),.3f,.06f,.14f,porcelain,Coat.Cushion,4,10);  // ↳ Matratze und Kissen.
            Slab(-hx+.04f,hx-.04f,.46f,.54f,zb+.55f,zf-.08f,duvet,Coat.Cushion);  // ↳ Bettdecke.
        }  // ↳ Ende von MetalBed
        void Bunk(float hx,float zb,float zf){  // ↳ Etagenbett mit zwei Liegeflächen, Absturzsicherung und Leiter am Fußende.
            foreach(float x in new[]{-hx+.03f,hx-.03f})foreach(float z in new[]{zb+.03f,zf-.03f})Body(x-.03f,x+.03f,0,1.75f,z-.03f,z+.03f);  // ↳ Vier Pfosten.
            foreach(float y in new[]{.2f,1.12f}){  // ↳ Untere und obere Liegefläche.
                Body(-hx,hx,y,y+.14f,zb+.06f,zf-.06f,.97f);Slab(-hx+.05f,hx-.05f,y+.14f,y+.28f,zb+.07f,zf-.07f,bedLinen,Coat.Cushion);  // ↳ Rahmen und Matratze.
                Lump(new(0,y+.33f,zb+.28f),.3f,.055f,.13f,porcelain,Coat.Cushion,4,10);Slab(-hx+.06f,hx-.06f,y+.26f,y+.33f,zb+.55f,zf-.1f,duvet,Coat.Cushion);  // ↳ Kissen und Decke.
                Body(-hx+.06f,hx-.06f,y+.14f,y+.5f,zb,zb+.04f,.97f);  // ↳ Kopfbrett.
            }  // ↳ Ende der Liegeflächen.
            Body(.02f,hx-.06f,1.4f,1.62f,zf-.04f,zf,.97f);Body(hx-.04f,hx,1.4f,1.62f,zb+.06f,zf-.06f,.97f);  // ↳ Absturzsicherung am Fußende rechts und an der Seite.
            foreach(float x in new[]{-.3f,0f})Body(x-.02f,x+.02f,0,1.6f,zf-.02f,zf,1.05f);for(float y=.3f;y<1.6f;y+=.3f)Body(-.3f,0,y,y+.03f,zf-.02f,zf,1.05f);  // ↳ Leiter mit Sprossen.
        }  // ↳ Ende von Bunk
        void Daybed(float hx,float zb,float zf){  // ↳ Tagesbett mit Polsterwand an der Längsseite und Kissen.
            Slab(-hx,hx,.1f,.3f,zb,zf,walnut,Coat.Furnish);foreach(float x in new[]{-hx+.04f,hx-.04f})foreach(float z in new[]{zb+.04f,zf-.04f})Pillar(x,z,0,.1f,.025f,walnut,Coat.Furnish,.018f);  // ↳ Holzrahmen auf Füßen.
            Body(-hx+.12f,hx-.02f,.3f,.45f,zb+.02f,zf-.02f,1.03f);Body(-hx,-hx+.12f,.3f,.78f,zb,zf);  // ↳ Liegepolster und Rückwand.
            Body(-hx,hx,.3f,.62f,zb,zb+.1f,.98f);Body(-hx,hx,.3f,.62f,zf-.1f,zf,.98f);  // ↳ Gepolsterte Enden.
            for(int i=0;i<3;i++)Lump(new(-hx+.2f,.56f,zb+.4f+i*.5f),.07f,.11f,.2f,Tone(pieceColour,.85f+.1f*i),pieceCoat);  // ↳ Drei Kissen an der Rückwand.
        }  // ↳ Ende von Daybed
        void Cradle(){  // ↳ Wiege auf Kufen mit Haube am Kopfende.
            foreach(float z in new[]{-.18f,.18f}){  // ↳ Zwei Kufen.
                Vector3 K(float x)=>new(x,.04f+.08f*(x/.38f)*(x/.38f),z);for(int i=0;i<4;i++)Strut(K(-.38f+.19f*i),K(-.19f+.19f*i),.018f,pieceColour,pieceCoat);  // ↳ Kufe als flacher Bogen.
                foreach(float x in new[]{-.25f,.25f})Pillar(x,z,.05f,.3f,.016f,pieceColour,pieceCoat);  // ↳ Stützen.
            }  // ↳ Ende der Kufen.
            Body(-.36f,.36f,.3f,.33f,-.22f,.22f);foreach(int s in new[]{-1,1}){Body(-.36f,.36f,.33f,.56f,s*.2f,s*.22f);Body(s*.34f,s*.36f,.33f,s<0?.82f:.6f,-.2f,.2f);}  // ↳ Boden, Seiten und Enden.
            Body(-.36f,-.14f,.8f,.82f,-.22f,.22f);foreach(int s in new[]{-1,1})Body(-.36f,-.14f,.56f,.82f,s*.2f,s*.22f);  // ↳ Haube am Kopfende.
            Slab(-.33f,.33f,.33f,.48f,-.19f,.19f,bedLinen,Coat.Cushion);Lump(new(-.2f,.5f,0),.09f,.04f,.13f,porcelain,Coat.Cushion,4,8);  // ↳ Matratze und Kissen.
        }  // ↳ Ende von Cradle
        void Nightstand(){  // ↳ Nachttisch mit Schublade und Tür, Platte über der Zellmitte.
            Body(-.24f,.24f,.1f,.54f,-.38f,.08f);Body(-.26f,.26f,.54f,.58f,-.4f,.11f,1.03f);  // ↳ Korpus und Platte.
            DrawerFront(-.22f,.22f,.43f,.52f,.08f);DoorFront(-.22f,.22f,.12f,.41f,.08f,1);  // ↳ Schublade und Tür.
            foreach(float x in new[]{-.21f,.21f})foreach(float z in new[]{-.35f,.05f})Pillar(x,z,0,.1f,.018f,pieceColour,pieceCoat,.013f);  // ↳ Vier Füße.
        }  // ↳ Ende von Nightstand
        void BedBench(float hx){  // ↳ Bettbank mit Polsterauflage auf Holzgestell.
            Slab(-hx,hx,.32f,.38f,-.2f,.2f,walnut,Coat.Furnish);Body(-hx+.02f,hx-.02f,.38f,.48f,-.19f,.19f,1.02f);  // ↳ Rahmen und Polster.
            foreach(float x in new[]{-hx+.05f,hx-.05f})foreach(float z in new[]{-.16f,.16f})Pillar(x,z,0,.32f,.022f,walnut,Coat.Furnish,.016f);  // ↳ Vier Beine.
            Slab(-hx+.05f,hx-.05f,.1f,.12f,-.15f,.15f,walnut,Coat.Furnish);  // ↳ Ablagebrett unten.
        }  // ↳ Ende von BedBench
        void Futon(float hx,float zb,float zf){  // ↳ Niedriges Bodenbett mit dicker Matratze und gefalteter Decke.
            Slab(-hx,hx,.04f,.16f,zb,zf,walnut,Coat.Furnish);Slab(-hx+.05f,hx-.05f,0,.04f,zb+.05f,zf-.05f,Tone(walnut,.8f),Coat.Furnish);  // ↳ Rost auf zurückgesetztem Sockel.
            Body(-hx+.04f,hx-.04f,.16f,.32f,zb+.04f,zf-.04f);  // ↳ Futonmatratze.
            foreach(float x in new[]{-.42f,.42f})Lump(new(x,.37f,zb+.26f),.3f,.055f,.13f,porcelain,Coat.Cushion,4,10);  // ↳ Zwei Kissen.
            Body(-hx+.1f,hx-.1f,.32f,.38f,zf-.42f,zf-.1f,.82f);  // ↳ Gefaltete Decke am Fußende.
        }  // ↳ Ende von Futon

        void Wardrobe(float hx,bool farm){  // ↳ Kleiderschrank mit zwei Türen, Bauernschrank mit Kugelfüßen, Füllungen und Krone.
            Body(-hx,hx,.1f,2f,-.42f,.14f);Body(-hx,hx,2f,2.08f,-.42f,.18f,.92f);  // ↳ Korpus und Gesims.
            if(farm){foreach(float x in new[]{-hx+.06f,hx-.06f})foreach(float z in new[]{-.36f,.08f})Lump(new(x,.05f,z),.05f,.05f,.05f,pieceColour,pieceCoat,3,8);Body(-.4f,.4f,2.08f,2.22f,-.42f,.1f,.92f);}  // ↳ Kugelfüße und Krone.
            else Body(-hx+.03f,hx-.03f,0,.1f,-.4f,.1f,.75f);  // ↳ Zurückgesetzter Sockel.
            DoorFront(-hx+.03f,-.005f,.14f,1.96f,.14f,1);DoorFront(.005f,hx-.03f,.14f,1.96f,.14f,-1);  // ↳ Zwei Türen mit Knöpfen zur Mitte.
            if(farm)foreach(float x0 in new[]{-hx+.1f,.08f})foreach(var (a,b) in new[]{(.3f,.95f),(1.1f,1.8f)})Body(x0,x0+hx-.18f,a,b,.165f,.172f,1.16f);  // ↳ Helle Füllungen je Tür.
        }  // ↳ Ende von Wardrobe
        void Locker(){  // ↳ Spind mit Lüftungsschlitzen und Griff.
            Body(-.28f,.28f,.05f,1.85f,-.42f,.1f);Body(-.26f,.26f,.09f,1.81f,.1f,.115f,1.05f);  // ↳ Korpus und Tür.
            for(int i=0;i<4;i++)Slab(-.15f,.15f,1.56f+i*.05f,1.572f+i*.05f,.115f,.12f,inkBlack,Coat.Lacquer);  // ↳ Vier Schlitze.
            Slab(.18f,.21f,.9f,1.06f,.115f,.14f,steelFit,Coat.Chrome);foreach(float x in new[]{-.24f,.24f})foreach(float z in new[]{-.38f,.06f})Pillar(x,z,0,.05f,.02f,inkBlack,Coat.Lacquer);  // ↳ Griff und Füße.
        }  // ↳ Ende von Locker
        void Dresser(float hx){  // ↳ Kommode mit vier Schubladen, Platte auf 86 cm.
            Body(-hx,hx,.1f,.82f,-.4f,.12f);Body(-hx,hx,.82f,.86f,-.42f,.15f,1.03f);  // ↳ Korpus und Platte.
            foreach(var (a,b) in new[]{(.13f,.29f),(.31f,.47f),(.49f,.64f),(.66f,.8f)})DrawerFront(-hx+.03f,hx-.03f,a,b,.12f);  // ↳ Vier Schubladen.
            foreach(float x in new[]{-hx+.05f,hx-.05f})foreach(float z in new[]{-.36f,.08f})Pillar(x,z,0,.1f,.022f,pieceColour,pieceCoat,.016f);  // ↳ Vier Füße.
        }  // ↳ Ende von Dresser
        void Bookcase(float hx,int w){  // ↳ Bücherregal mit Rückwand und Büchern, breite Wand mit Trennwänden je Meter.
            Body(-hx,hx,0,1.9f,-.42f,-.405f,.9f);foreach(int s in new[]{-1,1})Body(s*hx,s*(hx-.025f),0,1.9f,-.42f,-.08f);  // ↳ Rückwand und Seiten.
            for(int i=1;i<w;i++){float x=-hx+2*hx*i/w;Body(x-.012f,x+.012f,0,1.88f,-.42f,-.08f);}  // ↳ Trennwände.
            foreach(float y in new[]{0f,.44f,.84f,1.24f,1.62f,1.875f})Body(-hx,hx,y,y+.025f,-.42f,-.08f,1.02f);  // ↳ Böden und Deckel.
            for(int i=0;i<w;i++){float a=-hx+2*hx*i/w+.03f,b=-hx+2*hx*(i+1)/w-.03f;foreach(float y in new[]{.025f,.465f,.865f,1.265f})Books(a,b,y,-.4f,-.1f,.85f);}  // ↳ Bücher in jedem Fach.
        }  // ↳ Ende von Bookcase
        void Cabinet(){  // ↳ Vitrine mit geschlossenem Unterteil und offenem Aufsatz voller Teller.
            Body(-.4f,.4f,.06f,.75f,-.42f,.04f);DrawerFront(-.37f,.37f,.6f,.72f,.04f);DoorFront(-.37f,-.005f,.1f,.58f,.04f,1);DoorFront(.005f,.37f,.1f,.58f,.04f,-1);  // ↳ Unterteil mit Schublade und Türen.
            Body(-.4f,.4f,.75f,.78f,-.42f,.06f,1.03f);Body(-.38f,.38f,.78f,1.92f,-.42f,-.4f,.9f);  // ↳ Zwischenplatte und Rückwand.
            foreach(float x in new[]{-.385f,.385f})foreach(float z in new[]{-.4f,.02f})Body(x-.015f,x+.015f,.78f,1.92f,z-.015f,z+.015f);  // ↳ Eckpfosten.
            foreach(float y in new[]{1.15f,1.52f})Body(-.37f,.37f,y,y+.02f,-.4f,0,1.02f);Body(-.4f,.4f,1.92f,1.98f,-.42f,.06f,.92f);  // ↳ Böden und Gesims.
            foreach(float y in new[]{.78f,1.17f,1.54f})for(int i=0;i<3;i++)Strut(new(-.22f+.22f*i,y+.12f,-.37f),new(-.22f+.22f*i,y+.12f,-.35f),.11f,porcelain,Coat.Lacquer,14);  // ↳ Aufgestellte Teller.
            Body(-.385f,.385f,1.34f,1.36f,0,.03f,1.04f);Body(-.005f,.005f,.78f,1.92f,.02f,.03f,1.04f);  // ↳ Sprossen der Glastüren.
        }  // ↳ Ende von Cabinet
        void Sideboard(float hx){  // ↳ Anrichte mit drei Schubladen und drei Türen.
            Body(-hx,hx,.12f,.76f,-.38f,.14f);Body(-hx,hx,.76f,.8f,-.4f,.17f,1.03f);  // ↳ Korpus und Platte.
            for(int i=0;i<3;i++){float a=-hx+.03f+(2*hx-.06f)*i/3,b=-hx+.03f+(2*hx-.06f)*(i+1)/3;DrawerFront(a+.005f,b-.005f,.62f,.74f,.14f);DoorFront(a+.005f,b-.005f,.15f,.6f,.14f,i==2?-1:1);}  // ↳ Je Fach Schublade und Tür.
            foreach(float x in new[]{-hx+.06f,hx-.06f})foreach(float z in new[]{-.34f,.1f})Pillar(x,z,0,.12f,.024f,pieceColour,pieceCoat,.015f);  // ↳ Vier Beine.
        }  // ↳ Ende von Sideboard
        void Chest(){  // ↳ Truhe mit gewölbtem Deckel, Eisenbändern und Schloss.
            Body(-.38f,.38f,.04f,.42f,-.26f,.24f);Body(-.39f,.39f,.42f,.48f,-.27f,.25f,1.04f);Body(-.37f,.37f,.48f,.52f,-.22f,.2f,1.04f);  // ↳ Kasten, Deckel und Wölbung.
            foreach(float x in new[]{-.25f,.25f})Slab(x-.022f,x+.022f,.04f,.525f,-.275f,.255f,ironFit,Coat.Chrome);  // ↳ Zwei Eisenbänder.
            Slab(-.04f,.04f,.33f,.44f,.25f,.262f,brassFit,Coat.Chrome);Body(-.37f,.37f,0,.04f,-.25f,.23f,.8f);  // ↳ Schloss und Sockel.
        }  // ↳ Ende von Chest
        void LadderShelf(){  // ↳ Angelehntes Leiterregal mit nach oben schmaleren Böden.
            float Z(float y)=>.1f-.46f*y/1.8f;  // ↳ Hinterkante der Holme in der Höhe y.
            foreach(float x in new[]{-.38f,.38f})Strut(new(x,0,Z(0)+.02f),new(x,1.8f,Z(1.8f)+.02f),.02f,pieceColour,pieceCoat);  // ↳ Zwei schräge Holme.
            float[] depth=[.3f,.26f,.22f,.18f];  // ↳ Tiefe der Böden von unten nach oben.
            for(int i=0;i<4;i++){float y=.3f+.4f*i,z=Z(y);Body(-.37f,.37f,y,y+.025f,z,z+depth[i],1.03f);}  // ↳ Vier Böden.
            Books(-.3f,.05f,.725f,Z(.7f),Z(.7f)+.24f,.9f);Pot(.05f,.065f,.1f,new Color("c0704e"),.2f,1.125f,Z(1.1f)+.11f);Lump(new(.2f,1.28f,Z(1.1f)+.11f),.08f,.07f,.08f,leafLight,Coat.Lacquer);  // ↳ Bücher und ein Topf mit Grün.
        }  // ↳ Ende von LadderShelf
        void WallShelf(){  // ↳ Wandregal mit zwei Brettern auf Konsolen, Büchern und Dosen.
            foreach(float y in new[]{1.3f,1.65f}){Body(-.4f,.4f,y,y+.03f,-.42f,-.2f,1.02f);foreach(float x in new[]{-.3f,.3f})Body(x-.012f,x+.012f,y-.14f,y,-.42f,-.26f,.95f);}  // ↳ Zwei Bretter mit Konsolen.
            Books(-.36f,0,1.33f,-.41f,-.22f,.9f);for(int i=0;i<3;i++)Pillar(.1f+.1f*i,-.31f,1.68f,1.8f,.035f,porcelain,Coat.Lacquer,-1,10);  // ↳ Bücher unten, drei Dosen oben.
        }  // ↳ Ende von WallShelf
        void CoatRack(){  // ↳ Hakenleiste mit Hutablage und hängendem Mantel.
            Body(-.4f,.4f,1.55f,1.7f,-.42f,-.4f);Body(-.4f,.4f,1.78f,1.8f,-.42f,-.18f,1.03f);foreach(float x in new[]{-.34f,.34f})Body(x-.012f,x+.012f,1.68f,1.78f,-.42f,-.26f,.95f);  // ↳ Leiste, Hutablage und Konsolen.
            for(int i=0;i<4;i++){float x=-.27f+.18f*i;Strut(new(x,1.62f,-.4f),new(x,1.67f,-.3f),.01f,brassFit,Coat.Chrome);}  // ↳ Vier Haken.
            Slab(-.24f,.06f,.85f,1.62f,-.36f,-.26f,new Color("5b5e6a"),Coat.Cushion);Lump(new(.2f,1.86f,-.3f),.12f,.06f,.1f,new Color("6d6b42"),Coat.Cushion,4,8);  // ↳ Mantel und Hut.
        }  // ↳ Ende von CoatRack
        void ShoeCabinet(){  // ↳ Schmaler Schuhschrank mit drei Kippfächern.
            Body(-.38f,.38f,.04f,.92f,-.42f,.1f);Body(-.4f,.4f,.92f,.96f,-.42f,.13f,1.03f);  // ↳ Korpus und Platte.
            foreach(var (a,b) in new[]{(.08f,.34f),(.36f,.62f),(.64f,.9f)})DrawerFront(-.36f,.36f,a,b,.1f);  // ↳ Drei Kippfächer.
        }  // ↳ Ende von ShoeCabinet
        void CoatStand(){  // ↳ Garderobenständer mit Dreifuß, Haken und Schal.
            Pillar(0,0,.04f,1.8f,.018f,pieceColour,pieceCoat);Lump(new(0,1.82f,0),.03f,.03f,.03f,pieceColour,pieceCoat,3,6);  // ↳ Stange mit Knauf.
            for(int i=0;i<3;i++){float a=Mathf.Tau*i/3;Strut(new(0,.12f,0),new(Mathf.Cos(a)*.26f,.025f,Mathf.Sin(a)*.26f),.016f,pieceColour,pieceCoat);}  // ↳ Dreifuß.
            for(int i=0;i<6;i++){float a=Mathf.Tau*i/6;Strut(new(0,1.68f,0),new(Mathf.Cos(a)*.15f,1.76f,Mathf.Sin(a)*.15f),.01f,pieceColour,pieceCoat);}  // ↳ Sechs Haken.
            Slab(.11f,.15f,1.2f,1.74f,-.06f,.06f,new Color("a8563b"),Coat.Cushion);  // ↳ Hängender Schal.
        }  // ↳ Ende von CoatStand
    }  // ↳ Ende der Formen im Baukasten.
}  // ↳ Ende der Formen.
