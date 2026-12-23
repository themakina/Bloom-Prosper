using Godot;  // ↳ Baupläne für Küche, Bad, Leuchten, Pflanzen, Schmuck und Hobby.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Formen der Gruppen Küche, Bad, Leuchten, Pflanzen, Schmuck und Hobby aus TalCore/Einrichtung.psv. Achsen wie in FurnitureModel.cs.
// Küchenzeilen (KitchenRun) reichen über die ganze Zellbreite, damit nebeneinander gestellte Unterschränke eine durchgehende Platte bilden.
// Wandstücke hängen vor der Wandfläche bei z = −0,42, Fensterstücke sitzen auf dem Fensterbrett, Deckenstücke hängen von der Decke.

public static partial class Architecture  // ↳ Ergänzt den Möbelbau.
{  // ↳ Beginn der Formen.
    internal static readonly HashSet<string> KitchenRun=["spuele","herd","unterschrank","schubladen","geschirrspueler","haengeschrank"];  // ↳ Formen über die volle Zellbreite, die Spielprobe erlaubt ihnen den Rand.

    sealed partial class Builder  // ↳ Möbelformen im Baukasten.
    {  // ↳ Beginn der Formen im Baukasten.
        void Counter(float x0,float x1){  // ↳ Unterschrank mit dunklem Sockel und heller Arbeitsplatte auf 86 bis 90 cm.
            Body(x0,x1,.1f,.86f,-.42f,.16f);Body(x0+.02f,x1-.02f,0,.1f,-.4f,.1f,.6f);Slab(x0,x1,.86f,.9f,-.42f,.2f,counterTop,Coat.Lacquer);  // ↳ Korpus, Sockel und Platte.
        }  // ↳ Ende von Counter
        void Sink(float hx,int w){  // ↳ Spüle mit eingelassenem Stahlbecken je Meter, Schwanenhals und zwei Türen.
            float half=w*.5f;  // ↳ Volle Breite der Zeile.
            Body(-half,half,.1f,.7f,-.42f,.16f);Body(-half+.02f,half-.02f,0,.1f,-.4f,.1f,.6f);Body(-half,half,.7f,.86f,.14f,.16f);  // ↳ Korpus, Sockel und Blende unter der Platte.
            float edge=-half;  // ↳ Linke Kante des nächsten Plattenstücks.
            for(int i=0;i<w;i++){  // ↳ Ein Becken je Meter.
                float c=-half+i+.5f,a=c-.24f,b=c+.24f;  // ↳ Mitte und Breite des Beckens.
                Slab(edge,a,.86f,.9f,-.42f,.2f,counterTop,Coat.Lacquer);Slab(a,b,.86f,.9f,-.42f,-.22f,counterTop,Coat.Lacquer);Slab(a,b,.86f,.9f,.08f,.2f,counterTop,Coat.Lacquer);edge=b;  // ↳ Platte links, hinter und vor dem Becken.
                Slab(a,b,.7f,.72f,-.22f,.08f,steelFit,Coat.Chrome);Slab(a,a+.01f,.72f,.86f,-.22f,.08f,steelFit,Coat.Chrome);Slab(b-.01f,b,.72f,.86f,-.22f,.08f,steelFit,Coat.Chrome);  // ↳ Beckenboden und Seitenwände.
                Slab(a,b,.72f,.86f,-.22f,-.21f,steelFit,Coat.Chrome);Slab(a,b,.72f,.86f,.07f,.08f,steelFit,Coat.Chrome);Pillar(c,-.07f,.72f,.725f,.025f,ironFit,Coat.Chrome,-1,10);  // ↳ Rück- und Vorderwand, Abfluss.
                Strut(new(c,.9f,-.32f),new(c,1.12f,-.32f),.014f,steelFit,Coat.Chrome);Strut(new(c,1.12f,-.32f),new(c,1.12f,-.16f),.012f,steelFit,Coat.Chrome);Strut(new(c,1.12f,-.16f),new(c,1.06f,-.16f),.012f,steelFit,Coat.Chrome);  // ↳ Schwanenhals.
                Lump(new(c+.08f,.93f,-.32f),.022f,.022f,.022f,steelFit,Coat.Chrome,3,6);DoorFront(c-.48f,c-.005f,.14f,.68f,.16f,1);DoorFront(c+.005f,c+.48f,.14f,.68f,.16f,-1);  // ↳ Hebel der Batterie und zwei Türen.
            }  // ↳ Ende der Becken.
            Slab(edge,half,.86f,.9f,-.42f,.2f,counterTop,Coat.Lacquer);  // ↳ Rest der Platte rechts.
        }  // ↳ Ende von Sink
        void Cooker(){  // ↳ Emaillierter Elektroherd mit vier Platten, Backofentür und Knöpfen.
            Body(-.5f,.5f,.04f,.86f,-.42f,.18f);Slab(-.5f,.5f,.86f,.9f,-.42f,.2f,inkBlack,Coat.Lacquer);  // ↳ Korpus und Kochfeld.
            foreach(float x in new[]{-.15f,.15f})foreach(float z in new[]{-.26f,0f})Pillar(x,z,.9f,.906f,.09f,ironFit,Coat.Chrome,-1,14);  // ↳ Vier Kochplatten.
            Body(-.4f,.4f,.2f,.64f,.18f,.2f,.96f);Slab(-.3f,.3f,.3f,.54f,.2f,.205f,inkBlack,Coat.Lacquer);Strut(new(-.32f,.68f,.225f),new(.32f,.68f,.225f),.012f,steelFit,Coat.Chrome);  // ↳ Backofentür mit Fenster und Griff.
            Body(-.5f,.5f,.72f,.86f,.18f,.19f,.92f);for(int i=0;i<4;i++)Strut(new(-.24f+.16f*i,.79f,.19f),new(-.24f+.16f*i,.79f,.215f),.02f,steelFit,Coat.Chrome,8);  // ↳ Schaltleiste mit vier Knöpfen.
        }  // ↳ Ende von Cooker
        void Stove(){  // ↳ Holzherd mit Eisenplatte, Feuertür, Backrohr, Messingstange und Rauchrohr bis zur Decke.
            Body(-.38f,.38f,.08f,.78f,-.4f,.16f);Slab(-.4f,.4f,.78f,.82f,-.42f,.18f,ironFit,Coat.Chrome);  // ↳ Emaillekorpus und Herdplatte.
            foreach(float x in new[]{-.15f,.15f})Pillar(x,-.1f,.82f,.826f,.1f,inkBlack,Coat.Lacquer,-1,14);  // ↳ Zwei Ringe.
            Slab(-.32f,-.08f,.5f,.7f,.16f,.18f,ironFit,Coat.Chrome);Slab(-.32f,-.08f,.12f,.3f,.16f,.18f,ironFit,Coat.Chrome);Pull(-.12f,.6f,.18f);  // ↳ Feuertür und Aschekasten.
            Body(0,.32f,.3f,.7f,.16f,.18f,.92f);Pull(.28f,.5f,.18f);  // ↳ Backrohr.
            Strut(new(-.36f,.72f,.24f),new(.36f,.72f,.24f),.011f,brassFit,Coat.Chrome);foreach(float x in new[]{-.36f,.36f})Strut(new(x,.72f,.16f),new(x,.72f,.24f),.01f,brassFit,Coat.Chrome);  // ↳ Messingstange mit Haltern.
            foreach(float x in new[]{-.34f,.34f})foreach(float z in new[]{-.36f,.12f})Pillar(x,z,0,.08f,.025f,ironFit,Coat.Chrome);  // ↳ Eisenfüße.
            Pillar(.24f,-.3f,.82f,FurnishCeiling,.07f,ironFit,Coat.Chrome,-1,10);  // ↳ Rauchrohr bis zur Decke.
        }  // ↳ Ende von Stove
        void Fridge(){  // ↳ Kühlschrank im runden Stil mit Gefrierfach und Chromgriffen.
            Body(-.3f,.3f,.06f,1.45f,-.42f,.12f);Body(-.28f,.28f,1.45f,1.5f,-.4f,.1f,.97f);Strut(new(-.28f,1.45f,.1f),new(.28f,1.45f,.1f),.02f,pieceColour,pieceCoat,8);  // ↳ Korpus mit gerundeter Oberkante.
            Slab(-.3f,.3f,1.08f,1.092f,.12f,.125f,inkBlack,Coat.Lacquer);Slab(.2f,.24f,.82f,1.02f,.12f,.16f,steelFit,Coat.Chrome);Slab(.2f,.24f,1.16f,1.3f,.12f,.16f,steelFit,Coat.Chrome);  // ↳ Fuge und zwei Griffe.
            foreach(float x in new[]{-.26f,.26f})foreach(float z in new[]{-.38f,.08f})Pillar(x,z,0,.06f,.02f,inkBlack,Coat.Lacquer);  // ↳ Stellfüße.
        }  // ↳ Ende von Fridge
        void BaseCabinet(bool drawers){  // ↳ Unterschrank mit Schublade und Tür oder mit drei Schubladen.
            Counter(-.5f,.5f);  // ↳ Korpus mit Platte über die ganze Zelle.
            if(drawers)foreach(var (a,b) in new[]{(.14f,.4f),(.42f,.64f),(.66f,.84f)})DrawerFront(-.48f,.48f,a,b,.16f);  // ↳ Drei Schubladen.
            else{DrawerFront(-.48f,.48f,.7f,.84f,.16f);DoorFront(-.48f,-.005f,.14f,.68f,.16f,1);DoorFront(.005f,.48f,.14f,.68f,.16f,-1);}  // ↳ Schublade und zwei Türen.
        }  // ↳ Ende von BaseCabinet
        void Island(float hx){  // ↳ Kochinsel mit Türen auf beiden Seiten und Eichenplatte.
            Body(-hx+.05f,hx-.05f,.1f,.86f,-.33f,.33f);Body(-hx+.07f,hx-.07f,0,.1f,-.31f,.31f,.6f);Slab(-hx,hx,.86f,.9f,-.4f,.4f,new Color("b58b5c"),Coat.Furnish);  // ↳ Korpus, Sockel und Holzplatte.
            for(int i=0;i<2;i++){float a=-hx+.07f+(2*hx-.14f)*i/2,b=-hx+.07f+(2*hx-.14f)*(i+1)/2;DoorFront(a+.005f,b-.005f,.14f,.82f,.33f,i==0?1:-1);Body(a+.005f,b-.005f,.14f,.82f,-.348f,-.33f,1.03f);Lump(new(i==0?b-.045f:a+.045f,.6f,-.36f),.014f,.014f,.014f,brassFit,Coat.Chrome,3,6);}  // ↳ Je Seite zwei Türen.
        }  // ↳ Ende von Island
        void WallCabinet(){  // ↳ Hängeschrank mit zwei Türen über der Arbeitsplatte.
            Body(-.5f,.5f,1.45f,2.15f,-.42f,-.08f);DoorFront(-.49f,-.005f,1.47f,2.13f,-.08f,1);DoorFront(.005f,.49f,1.47f,2.13f,-.08f,-1);  // ↳ Korpus und Türen.
        }  // ↳ Ende von WallCabinet
        void KitchenDresser(float hx){  // ↳ Küchenbuffet mit Unterschrank und offenem Aufsatz mit Tellern und Tassen.
            Body(-hx,hx,.1f,.84f,-.42f,.12f);Body(-hx+.02f,hx-.02f,0,.1f,-.4f,.08f,.75f);Slab(-hx,hx,.84f,.88f,-.42f,.16f,new Color("b58b5c"),Coat.Furnish);  // ↳ Unterschrank, Sockel und Holzplatte.
            DrawerFront(-hx+.03f,-.005f,.68f,.8f,.12f);DrawerFront(.005f,hx-.03f,.68f,.8f,.12f);DoorFront(-hx+.03f,-.005f,.14f,.66f,.12f,1);DoorFront(.005f,hx-.03f,.14f,.66f,.12f,-1);  // ↳ Zwei Schubladen, zwei Türen.
            Body(-hx+.05f,hx-.05f,.88f,2f,-.42f,-.39f,.9f);foreach(int s in new[]{-1,1})Body(s*(hx-.05f),s*(hx-.08f),.88f,2f,-.42f,-.14f);  // ↳ Rückwand und Seiten des Aufsatzes.
            foreach(float y in new[]{1.25f,1.62f})Body(-hx+.08f,hx-.08f,y,y+.025f,-.42f,-.14f,1.02f);Body(-hx,hx,2f,2.06f,-.42f,-.1f,.92f);  // ↳ Zwei Böden und Gesims.
            foreach(float y in new[]{.88f,1.275f})for(int i=0;i<5;i++){float x=-hx+.25f+(2*hx-.5f)*i/4;Strut(new(x,y+.12f,-.38f),new(x,y+.12f,-.36f),.11f,i%2==0?porcelain:new Color("9fb7c9"),Coat.Lacquer,14);}  // ↳ Aufgestellte Teller.
            for(int i=0;i<6;i++)Pillar(-hx+.2f+(2*hx-.4f)*i/5,-.25f,1.645f,1.72f,.035f,porcelain,Coat.Lacquer,.04f,10);  // ↳ Tassen auf dem oberen Boden.
        }  // ↳ Ende von KitchenDresser
        void Dishwasher(){  // ↳ Geschirrspüler unter der Arbeitsplatte mit Bedienleiste.
            Body(-.5f,.5f,.06f,.86f,-.42f,.16f);Body(-.49f,.49f,.08f,.75f,.16f,.18f,1.03f);Body(-.49f,.49f,.76f,.85f,.16f,.185f,.85f);  // ↳ Korpus, Tür und Bedienleiste.
            Strut(new(-.3f,.72f,.2f),new(.3f,.72f,.2f),.011f,steelFit,Coat.Chrome);for(int i=0;i<3;i++)Strut(new(.2f+.08f*i,.8f,.185f),new(.2f+.08f*i,.8f,.192f),.012f,steelFit,Coat.Chrome,8);  // ↳ Griff und drei Tasten.
            Slab(-.5f,.5f,.86f,.9f,-.42f,.2f,counterTop,Coat.Lacquer);  // ↳ Arbeitsplatte.
        }  // ↳ Ende von Dishwasher
        void Pantry(){  // ↳ Hoher Vorratsschrank mit zwei Türen.
            Body(-.32f,.32f,.08f,2.1f,-.42f,.14f);Body(-.3f,.3f,0,.08f,-.4f,.1f,.6f);DoorFront(-.3f,.3f,.12f,1.2f,.14f,1);DoorFront(-.3f,.3f,1.22f,2.06f,.14f,1);  // ↳ Korpus, Sockel und Türen.
        }  // ↳ Ende von Pantry
        void SpiceRack(){  // ↳ Gewürzregal mit drei Reihen Gläsern.
            Body(-.3f,.3f,1.3f,1.76f,-.42f,-.4f,.95f);  // ↳ Rückbrett.
            foreach(float y in new[]{1.3f,1.45f,1.6f}){  // ↳ Drei Böden.
                Body(-.3f,.3f,y,y+.02f,-.42f,-.32f);Strut(new(-.3f,y+.06f,-.325f),new(.3f,y+.06f,-.325f),.006f,pieceColour,pieceCoat);  // ↳ Boden und Haltestange.
                for(int i=0;i<6;i++){float x=-.25f+.1f*i;Pillar(x,-.37f,y+.02f,y+.11f,.025f,paperWhite,Coat.Lacquer,-1,8);Pillar(x,-.37f,y+.11f,y+.13f,.027f,Spine(),Coat.Lacquer,-1,8);}  // ↳ Sechs Gläser mit bunten Deckeln.
            }  // ↳ Ende der Böden.
        }  // ↳ Ende von SpiceRack
        void BreadOven(){  // ↳ Gekachelter Brotbackofen mit Kuppel, Eisentür und Rauchrohr.
            Body(-.4f,.4f,0,.1f,-.42f,.2f,.9f);Body(-.38f,.38f,.1f,.9f,-.42f,.18f);Lump(new(0,.9f,-.12f),.36f,.26f,.28f,pieceColour,pieceCoat,5,12);  // ↳ Sockel, gekachelter Körper und Kuppel.
            for(float y=.25f;y<.9f;y+=.16f)Slab(-.38f,.38f,y,y+.008f,.18f,.183f,Tone(pieceColour,.8f),pieceCoat);  // ↳ Kachelfugen.
            Slab(-.16f,.16f,.35f,.62f,.18f,.2f,ironFit,Coat.Chrome);Strut(new(-.1f,.56f,.22f),new(.1f,.56f,.22f),.01f,brassFit,Coat.Chrome);  // ↳ Eisentür mit Griff.
            Pillar(0,-.25f,1.1f,FurnishCeiling,.08f,ironFit,Coat.Chrome,-1,10);  // ↳ Rauchrohr bis zur Decke.
        }  // ↳ Ende von BreadOven
        void CoffeeMaker(){  // ↳ Kaffeemaschine mit Glaskanne.
            Body(-.1f,.1f,0,.03f,-.1f,.12f);Body(-.1f,.1f,.03f,.34f,-.12f,-.03f);Body(-.1f,.1f,.28f,.34f,-.12f,.1f,1.04f);  // ↳ Fuß, Turm und Kopf.
            Pillar(0,.04f,.03f,.17f,.06f,new Color("3a2c25"),Coat.Lacquer,.055f,12);Strut(new(.065f,.06f,.04f),new(.065f,.15f,.04f),.008f,inkBlack,Coat.Lacquer);  // ↳ Kanne mit Kaffee und Griff.
        }  // ↳ Ende von CoffeeMaker
        void BreadBin(){  // ↳ Brotkasten mit Rundhaube und Knauf.
            Body(-.17f,.17f,0,.13f,-.1f,.1f);Strut(new(-.17f,.13f,0),new(.17f,.13f,0),.1f,Tone(pieceColour,1.04f),pieceCoat,12);Lump(new(0,.2f,.09f),.012f,.012f,.012f,brassFit,Coat.Chrome,3,6);  // ↳ Kasten, Haube und Knauf.
        }  // ↳ Ende von BreadBin

        void Basin(){  // ↳ Waschbecken auf Säule mit Hahn und zwei Griffen.
            Pillar(0,-.18f,0,.7f,.1f,pieceColour,pieceCoat,.07f,12);Pillar(0,-.15f,.7f,.86f,.18f,pieceColour,pieceCoat,.25f,16);  // ↳ Säule und Becken.
            Pillar(0,-.15f,.86f,.862f,.2f,Tone(pieceColour,.86f),pieceCoat,-1,16);Hoop(new(0,.862f,-.15f),Y,.235f,.015f,pieceColour,pieceCoat,16);  // ↳ Mulde und Rand.
            Strut(new(0,.86f,-.37f),new(0,.98f,-.37f),.012f,steelFit,Coat.Chrome);Strut(new(0,.98f,-.37f),new(0,.98f,-.29f),.01f,steelFit,Coat.Chrome);foreach(float x in new[]{-.08f,.08f})Lump(new(x,.9f,-.37f),.02f,.02f,.02f,steelFit,Coat.Chrome,3,6);  // ↳ Hahn und zwei Griffe.
        }  // ↳ Ende von Basin
        void Vanity(float hx,int w){  // ↳ Waschtisch mit Unterschrank, Platte und aufgesetzten Becken.
            Body(-hx,hx,.1f,.82f,-.42f,.08f);Slab(-hx,hx,.82f,.86f,-.42f,.12f,counterTop,Coat.Lacquer);Body(-hx+.02f,hx-.02f,0,.1f,-.4f,.04f,.6f);  // ↳ Korpus, Platte und Sockel.
            for(int i=0;i<w;i++){  // ↳ Ein Becken je Meter.
                float c=-hx+2*hx*(i+.5f)/w,cell=hx/w;  // ↳ Mitte und halbe Breite des Platzes.
                Pillar(c,-.2f,.86f,.98f,.12f,porcelain,Coat.Lacquer,.17f,16);Pillar(c,-.2f,.98f,.982f,.15f,Tone(porcelain,.86f),Coat.Lacquer,-1,16);  // ↳ Aufsatzbecken mit Mulde.
                Strut(new(c,.86f,-.39f),new(c,1.04f,-.39f),.012f,steelFit,Coat.Chrome);Strut(new(c,1.04f,-.39f),new(c,1.04f,-.3f),.01f,steelFit,Coat.Chrome);  // ↳ Hoher Hahn.
                DoorFront(c-cell+.03f,c-.005f,.14f,.78f,.08f,1);DoorFront(c+.005f,c+cell-.03f,.14f,.78f,.08f,-1);  // ↳ Zwei Türen.
            }  // ↳ Ende der Becken.
        }  // ↳ Ende von Vanity
        void Toilet(){  // ↳ Stand-WC mit Spülkasten, Sitz und aufgestelltem Deckel.
            Pillar(0,-.06f,0,.36f,.13f,pieceColour,pieceCoat,.17f,14);Lump(new(0,.37f,.02f),.19f,.05f,.24f,pieceColour,pieceCoat,4,14);  // ↳ Fuß und Schüssel.
            Lump(new(0,.42f,.02f),.2f,.018f,.25f,Tone(pieceColour,.97f),pieceCoat,3,14);Slab(-.19f,.19f,.43f,.82f,-.24f,-.21f,Tone(pieceColour,.97f),pieceCoat);  // ↳ Sitz und Deckel.
            Body(-.22f,.22f,.42f,.82f,-.42f,-.24f);Pillar(0,-.33f,.82f,.835f,.03f,steelFit,Coat.Chrome);  // ↳ Spülkasten mit Drücker.
        }  // ↳ Ende von Toilet
        void Bathtub(float hx,bool claw){  // ↳ Badewanne mit Wänden und Hahn, Klauenwanne frei stehend auf Füßen mit Wulstrand.
            float b=claw?.12f:0,top=claw?.64f:.56f,t=.07f,z0=claw?-.34f:-.4f,z1=claw?.34f:.38f;  // ↳ Boden, Rand, Wandstärke und Tiefe.
            Body(-hx,hx,b,b+.12f,z0,z1);Body(-hx,hx,b+.12f,top,z0,z0+t);Body(-hx,hx,b+.12f,top,z1-t,z1);Body(-hx,-hx+t,b+.12f,top,z0+t,z1-t);Body(hx-t,hx,b+.12f,top,z0+t,z1-t);  // ↳ Boden und vier Wände.
            Slab(-hx+t,hx-t,b+.12f,b+.125f,z0+t,z1-t,porcelain,Coat.Lacquer);  // ↳ Helle Innenseite.
            if(claw){  // ↳ Frei stehende Wanne.
                foreach(float x in new[]{-hx+.03f,hx-.03f})Strut(new(x,top,z0+.03f),new(x,top,z1-.03f),.03f,porcelain,Coat.Lacquer,8);foreach(float z in new[]{z0+.03f,z1-.03f})Strut(new(-hx+.03f,top,z),new(hx-.03f,top,z),.03f,porcelain,Coat.Lacquer,8);  // ↳ Wulstrand.
                foreach(float x in new[]{-hx+.15f,hx-.15f})foreach(float z in new[]{z0+.08f,z1-.08f})Lump(new(x,.06f,z),.05f,.06f,.05f,brassFit,Coat.Chrome,3,8);  // ↳ Vier Klauenfüße.
            }  // ↳ Ende der Klauenwanne.
            float tx=-hx+.18f;Strut(new(tx,top,z0+.03f),new(tx,top+.14f,z0+.03f),.013f,steelFit,Coat.Chrome);Strut(new(tx,top+.14f,z0+.03f),new(tx,top+.14f,z0+.13f),.012f,steelFit,Coat.Chrome);  // ↳ Wannenhahn.
        }  // ↳ Ende von Bathtub
        void Shower(){  // ↳ Dusche mit flacher Wanne, Vorhang an der Seite und Brause.
            Body(-.42f,.42f,0,.08f,-.42f,.42f);Pillar(0,0,.08f,.084f,.04f,steelFit,Coat.Chrome,-1,10);  // ↳ Duschwanne mit Abfluss.
            Strut(new(-.4f,2f,.4f),new(.4f,2f,.4f),.012f,steelFit,Coat.Chrome);Strut(new(.4f,2f,-.42f),new(.4f,2f,.4f),.012f,steelFit,Coat.Chrome);  // ↳ Vorhangstange vorn und rechts.
            for(int i=0;i<4;i++){float z=-.38f+.2f*i;Slab(.37f+(i%2)*.02f,.39f+(i%2)*.02f,.3f,1.98f,z,z+.2f,new Color("e8e4da"),Coat.Cushion);}  // ↳ Gefalteter Vorhang an der Seite.
            Strut(new(0,1f,-.41f),new(0,1.95f,-.41f),.012f,steelFit,Coat.Chrome);Strut(new(0,1.95f,-.41f),new(0,1.95f,-.3f),.012f,steelFit,Coat.Chrome);Pillar(0,-.3f,1.91f,1.94f,.09f,steelFit,Coat.Chrome,.04f,14);  // ↳ Steigrohr, Arm und Brause.
            Lump(new(0,1.1f,-.4f),.04f,.04f,.02f,steelFit,Coat.Chrome,3,8);  // ↳ Mischer.
        }  // ↳ Ende von Shower
        void Washer(){  // ↳ Waschmaschine mit Bullauge und Bedienleiste.
            Body(-.3f,.3f,.02f,.86f,-.42f,.16f);Body(-.3f,.3f,.72f,.84f,.16f,.17f,.85f);Slab(-.28f,-.1f,.75f,.82f,.17f,.18f,porcelain,Coat.Lacquer);  // ↳ Korpus, Bedienleiste und Waschmittelfach.
            Hoop(new(0,.42f,.175f),Z,.18f,.022f,steelFit,Coat.Chrome,16);Strut(new(0,.42f,.16f),new(0,.42f,.172f),.165f,new Color("39444a"),Coat.Chrome,16);Strut(new(.18f,.78f,.17f),new(.18f,.78f,.2f),.03f,steelFit,Coat.Chrome,10);  // ↳ Bullauge mit Ring und Drehknopf.
        }  // ↳ Ende von Washer
        void MirrorCabinet(){  // ↳ Spiegelschrank mit zwei Spiegeltüren und Leuchte.
            Body(-.32f,.32f,1.35f,2.05f,-.42f,-.26f);Slab(-.3f,-.005f,1.38f,2.02f,-.26f,-.25f,mirrorGlass,Coat.Chrome);Slab(.005f,.3f,1.38f,2.02f,-.26f,-.25f,mirrorGlass,Coat.Chrome);  // ↳ Korpus und Spiegeltüren.
            Slab(-.3f,.3f,2.05f,2.08f,-.4f,-.3f,shadeCream,Coat.Linen);  // ↳ Leuchte oben.
        }  // ↳ Ende von MirrorCabinet
        void TowelRail(){  // ↳ Handtuchstange mit Handtuch.
            foreach(float x in new[]{-.3f,.3f})Strut(new(x,1.1f,-.42f),new(x,1.1f,-.32f),.01f,pieceColour,pieceCoat);Strut(new(-.33f,1.1f,-.32f),new(.33f,1.1f,-.32f),.012f,pieceColour,pieceCoat);  // ↳ Halter und Stange.
            var towel=new Color("dfe7e9");Slab(-.22f,.22f,.72f,1.11f,-.342f,-.334f,towel,Coat.Cushion);Slab(-.22f,.22f,.82f,1.11f,-.306f,-.298f,towel,Coat.Cushion);  // ↳ Handtuch vor und hinter der Stange.
        }  // ↳ Ende von TowelRail
        void BathShelf(){  // ↳ Schmales Badregal mit gefalteten Handtüchern, Korb und Flaschen.
            foreach(int s in new[]{-1,1})Body(s*.25f,s*.27f,0,1.6f,-.42f,-.1f);foreach(float y in new[]{.05f,.45f,.85f,1.25f,1.58f})Body(-.25f,.25f,y,y+.02f,-.42f,-.1f,1.02f);  // ↳ Seiten und Böden.
            for(int i=0;i<3;i++)Slab(-.2f,.2f,.47f+.05f*i,.515f+.05f*i,-.38f,-.14f,i==1?new Color("a9c2d6"):porcelain,Coat.Cushion);Lump(new(0,.95f,-.26f),.18f,.09f,.12f,new Color("b49a6a"),Coat.Cushion);  // ↳ Handtücher und Korb.
            for(int i=0;i<3;i++)Pillar(-.15f+.15f*i,-.26f,1.27f,1.44f-.03f*i,.03f,blossoms[i],Coat.Lacquer,-1,10);  // ↳ Drei Flaschen.
        }  // ↳ Ende von BathShelf
        void Hamper(){  // ↳ Wäschekorb aus Geflecht mit Deckel.
            Pillar(0,0,0,.55f,.2f,pieceColour,pieceCoat,.23f,14);Pillar(0,0,.55f,.58f,.235f,Tone(pieceColour,.9f),pieceCoat,-1,14);  // ↳ Korb und Deckel.
            foreach(float y in new[]{.15f,.4f})Hoop(new(0,y,0),Y,.2f+.03f*y/.55f,.012f,Tone(pieceColour,.8f),pieceCoat,14);  // ↳ Zwei Flechtringe.
        }  // ↳ Ende von Hamper
        void Mirror(bool round){  // ↳ Rechteckiger Badspiegel oder runder Wandspiegel im Rahmen.
            if(round){Strut(new(0,1.6f,-.42f),new(0,1.6f,-.39f),.33f,pieceColour,pieceCoat,24);Strut(new(0,1.6f,-.39f),new(0,1.6f,-.385f),.29f,mirrorGlass,Coat.Chrome,24);return;}  // ↳ Runder Rahmen mit Spiegel.
            Body(-.32f,.32f,1.3f,2.1f,-.42f,-.39f);Slab(-.29f,.29f,1.33f,2.07f,-.39f,-.385f,mirrorGlass,Coat.Chrome);  // ↳ Rahmen und Spiegelfläche.
        }  // ↳ Ende von Mirror

        void FloorLamp(){  // ↳ Stehlampe mit Teller, Stange und Stoffschirm.
            Pillar(0,0,0,.03f,.15f,pieceColour,pieceCoat,-1,16);Pillar(0,0,.03f,1.42f,.012f,pieceColour,pieceCoat);  // ↳ Fuß und Stange.
            Pillar(0,0,1.3f,1.58f,.22f,shadeCream,Coat.Linen,.15f,16);Lump(new(0,1.6f,0),.02f,.02f,.02f,pieceColour,pieceCoat,3,6);  // ↳ Schirm und Knauf.
        }  // ↳ Ende von FloorLamp
        void ArcLamp(){  // ↳ Bogenlampe mit Marmorsockel und hängender Kuppel.
            Slab(-.15f,.15f,0,.12f,-.42f,-.2f,new Color("e6e1d8"),Coat.Lacquer);Pillar(0,-.31f,.12f,1.65f,.016f,pieceColour,pieceCoat);  // ↳ Sockel und Stange.
            for(int i=0;i<6;i++){float a=Mathf.Pi*(1-i/6f),b=Mathf.Pi*(1-(i+1)/6f);Strut(new(0,1.65f+.28f*Mathf.Sin(a),-.03f+.28f*Mathf.Cos(a)),new(0,1.65f+.28f*Mathf.Sin(b),-.03f+.28f*Mathf.Cos(b)),.016f,pieceColour,pieceCoat);}  // ↳ Halbkreis nach vorn.
            Pillar(0,.25f,1.42f,1.65f,.16f,pieceColour,pieceCoat,.05f,16);Pillar(0,.25f,1.416f,1.42f,.15f,flameGlow,Coat.Linen,-1,16);  // ↳ Kuppel mit Leuchtfläche.
        }  // ↳ Ende von ArcLamp
        void ReadingLamp(){  // ↳ Leselampe mit Gelenkarm und kleinem Schirm.
            Pillar(0,0,0,.03f,.14f,pieceColour,pieceCoat,-1,14);Pillar(0,0,.03f,1.25f,.011f,pieceColour,pieceCoat);  // ↳ Fuß und Stange.
            Strut(new(0,1.25f,0),new(0,1.38f,.1f),.01f,pieceColour,pieceCoat);Strut(new(0,1.38f,.1f),new(0,1.3f,.24f),.01f,pieceColour,pieceCoat);  // ↳ Gelenkarm.
            Pillar(0,.24f,1.2f,1.3f,.1f,pieceColour,pieceCoat,.04f,12);Pillar(0,.24f,1.196f,1.2f,.095f,flameGlow,Coat.Linen,-1,12);  // ↳ Schirm und Lichtfläche.
        }  // ↳ Ende von ReadingLamp
        void Uplight(){  // ↳ Deckenfluter mit Schale nach oben.
            Pillar(0,0,0,.03f,.15f,pieceColour,pieceCoat,-1,16);Pillar(0,0,.03f,1.75f,.012f,pieceColour,pieceCoat);  // ↳ Fuß und Stange.
            Pillar(0,0,1.75f,1.88f,.05f,pieceColour,pieceCoat,.22f,16);Pillar(0,0,1.88f,1.885f,.2f,flameGlow,Coat.Linen,-1,16);  // ↳ Schale mit Lichtfläche.
        }  // ↳ Ende von Uplight
        void TableLamp(){  // ↳ Tischlampe mit Porzellanfuß und Glasschirm in der Farbe der Variante.
            Pillar(0,0,0,.2f,.07f,porcelain,Coat.Lacquer,.05f,12);Pillar(0,0,.2f,.27f,.012f,brassFit,Coat.Chrome);  // ↳ Fuß und Hals.
            Pillar(0,0,.26f,.44f,.15f,pieceColour,pieceCoat,.1f,14);  // ↳ Schirm.
        }  // ↳ Ende von TableLamp
        void DeskLamp(){  // ↳ Arbeitsleuchte mit zwei Armen und Kegelkopf.
            Pillar(0,-.05f,0,.03f,.08f,pieceColour,pieceCoat,-1,12);Strut(new(0,.03f,-.05f),new(0,.3f,-.1f),.01f,pieceColour,pieceCoat);Strut(new(0,.3f,-.1f),new(0,.37f,.08f),.01f,pieceColour,pieceCoat);  // ↳ Fuß und Arme.
            Pillar(0,.1f,.27f,.37f,.08f,pieceColour,pieceCoat,.03f,12);Pillar(0,.1f,.266f,.27f,.075f,flameGlow,Coat.Linen,-1,12);  // ↳ Kopf mit Lichtfläche.
        }  // ↳ Ende von DeskLamp
        void Candelabra(){  // ↳ Dreiarmiger Kerzenleuchter mit brennenden Kerzen.
            Pillar(0,0,0,.03f,.07f,pieceColour,pieceCoat,.06f,12);Pillar(0,0,.03f,.22f,.012f,pieceColour,pieceCoat);Lump(new(0,.12f,0),.025f,.02f,.025f,pieceColour,pieceCoat,3,8);  // ↳ Fuß, Schaft und Knauf.
            foreach(float x in new[]{-.1f,0f,.1f}){if(x!=0)Strut(new(0,.2f,0),new(x,.24f,0),.008f,pieceColour,pieceCoat);Pillar(x,0,.24f,.26f,.02f,pieceColour,pieceCoat,-1,8);Pillar(x,0,.26f,.38f,.01f,porcelain,Coat.Lacquer,-1,6);Lump(new(x,.4f,0),.008f,.018f,.008f,flameGlow,Coat.Linen,3,5);}  // ↳ Arme, Tüllen, Kerzen und Flammen.
        }  // ↳ Ende von Candelabra
        void OilLamp(){  // ↳ Petroleumlampe mit Messingfuß und Glaszylinder in der Farbe der Variante.
            Pillar(0,0,0,.05f,.07f,brassFit,Coat.Chrome,.05f,12);Lump(new(0,.1f,0),.07f,.06f,.07f,pieceColour,pieceCoat,4,12);Pillar(0,0,.15f,.17f,.04f,brassFit,Coat.Chrome,-1,10);  // ↳ Fuß, Tank und Brenner.
            Pillar(0,0,.17f,.33f,.035f,pieceColour,pieceCoat,.03f,12);  // ↳ Glaszylinder.
        }  // ↳ Ende von OilLamp
        void Pendant(bool globe){  // ↳ Hängelampe mit Kegelschirm oder kleiner Glaskugel an Kabel und Rosette.
            float low=globe?1.95f:2f;Pillar(0,0,FurnishCeiling-.03f,FurnishCeiling,.05f,brassFit,Coat.Chrome,-1,10);Pillar(0,0,low,FurnishCeiling-.03f,.006f,inkBlack,Coat.Lacquer,-1,5);  // ↳ Rosette und Kabel.
            if(globe){Pillar(0,0,1.93f,1.96f,.025f,brassFit,Coat.Chrome,-1,8);Lump(new(0,1.82f,0),.13f,.13f,.13f,pieceColour,pieceCoat,6,10);}  // ↳ Fassung und Kugel.
            else Pillar(0,0,1.82f,2f,.22f,pieceColour,pieceCoat,.05f,16);  // ↳ Kegelschirm.
        }  // ↳ Ende von Pendant
        void Chandelier(){  // ↳ Kronleuchter mit Kette, Mittelsäule und sechs Kerzenarmen.
            Pillar(0,0,FurnishCeiling-.03f,FurnishCeiling,.06f,pieceColour,pieceCoat,-1,10);Pillar(0,0,2.1f,FurnishCeiling-.03f,.01f,pieceColour,pieceCoat,-1,6);  // ↳ Rosette und Kette.
            Pillar(0,0,1.85f,2.1f,.04f,pieceColour,pieceCoat,.02f,10);Lump(new(0,1.9f,0),.07f,.06f,.07f,pieceColour,pieceCoat,4,10);  // ↳ Mittelsäule mit Kugel.
            for(int i=0;i<6;i++){float a=Mathf.Tau*i/6,x=Mathf.Cos(a)*.32f,z=Mathf.Sin(a)*.32f;Strut(new(0,1.9f,0),new(x,1.95f,z),.01f,pieceColour,pieceCoat);Pillar(x,z,1.95f,1.97f,.025f,pieceColour,pieceCoat,-1,8);Pillar(x,z,1.97f,2.04f,.01f,porcelain,Coat.Lacquer,-1,6);Lump(new(x,2.06f,z),.008f,.018f,.008f,flameGlow,Coat.Linen,3,5);}  // ↳ Arme mit Tüllen, Kerzen und Flammen.
        }  // ↳ Ende von Chandelier
        void Sconce(){  // ↳ Wandleuchte mit Halter und Schirm nach oben.
            Strut(new(0,1.7f,-.42f),new(0,1.7f,-.4f),.06f,pieceColour,pieceCoat,12);Strut(new(0,1.7f,-.4f),new(0,1.78f,-.28f),.012f,pieceColour,pieceCoat);  // ↳ Wandplatte und Arm.
            Pillar(0,-.28f,1.76f,1.9f,.05f,shadeCream,Coat.Linen,.09f,12);  // ↳ Schirm.
        }  // ↳ Ende von Sconce
        void Lantern(){  // ↳ Bodenlaterne mit Eckstäben, Licht und Dach mit Ring.
            Body(-.14f,.14f,0,.04f,-.14f,.14f);foreach(float x in new[]{-.12f,.12f})foreach(float z in new[]{-.12f,.12f})Pillar(x,z,.04f,.5f,.01f,pieceColour,pieceCoat,-1,5);  // ↳ Boden und Eckstäbe.
            Slab(-.11f,.11f,.06f,.46f,-.11f,.11f,flameGlow,Coat.Linen);Body(-.15f,.15f,.5f,.53f,-.15f,.15f);Body(-.1f,.1f,.53f,.57f,-.1f,.1f);Hoop(new(0,.63f,0),X,.05f,.008f,pieceColour,pieceCoat,10);  // ↳ Licht, Dach und Ring.
        }  // ↳ Ende von Lantern

        void Palm(){  // ↳ Kübelpalme mit Stamm und überhängenden Wedeln.
            Pot(.17f,.22f,.42f,pieceColour);Pillar(0,0,.42f,1.2f,.06f,new Color("6b5a44"),Coat.Furnish,.04f,8);  // ↳ Topf und Stamm.
            for(int i=0;i<9;i++){float a=Mathf.Tau*i/9+.3f;var o=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));Blade(new(0,1.2f,0),o*.4f+Y*(1.12f+.09f*(i%3)),o.Cross(Y)*.07f,i%2==0?leafDark:leafLight);}  // ↳ Neun Wedel.
        }  // ↳ Ende von Palm
        void Fig(){  // ↳ Birkenfeige mit schlankem Stamm und Krone.
            Pot(.15f,.19f,.38f,pieceColour);Strut(new(0,.38f,0),new(.03f,1.15f,0),.022f,new Color("8a7a62"),Coat.Furnish);  // ↳ Topf und Stamm.
            foreach(var (x,y,z) in new[]{(0f,1.38f,0f),(.15f,1.25f,.05f),(-.14f,1.27f,-.04f),(.04f,1.22f,-.15f),(-.05f,1.2f,.15f)})Lump(new(x,y,z),.2f,.17f,.2f,y>1.3f?leafLight:leafDark,Coat.Lacquer,4,9);  // ↳ Fünf Laubballen.
        }  // ↳ Ende von Fig
        void Monstera(){  // ↳ Fensterblatt mit großen Blättern an langen Stielen.
            Pot(.17f,.21f,.36f,pieceColour);  // ↳ Topf.
            for(int i=0;i<7;i++){float a=Mathf.Tau*i/7,h=.75f+.04f*(i%4);var o=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));var end=o*.2f+Y*h;Strut(new(0,.36f,0),end,.008f,leafDark,Coat.Lacquer,5);Blade(end,o*.38f+Y*(h-.05f),o.Cross(Y)*.13f,i%2==0?leafDark:leafLight);}  // ↳ Sieben Stiele mit Blatt.
        }  // ↳ Ende von Monstera
        void Citrus(bool olive){  // ↳ Zitronenbaum mit Früchten oder Olivenbaum mit silbrigem Laub.
            float b=olive?.4f:.36f;Pot(.15f,.19f,b,pieceColour);var bark=new Color("7a6a55");  // ↳ Topf und Rinde.
            Strut(new(0,b,0),new(.05f,.8f,0),.03f,bark,Coat.Furnish);Strut(new(.05f,.8f,0),new(-.03f,1.05f,.02f),.025f,bark,Coat.Furnish);  // ↳ Gewundener Stamm.
            var leaf=olive?new Color("8b9a6c"):leafDark;foreach(var (x,y,z) in new[]{(0f,1.2f,0f),(.14f,1.12f,.06f),(-.13f,1.14f,-.05f),(.02f,1.1f,-.14f)})Lump(new(x,y,z),.2f,.16f,.2f,olive&&y>1.15f?new Color("9aa77b"):leaf,Coat.Lacquer,4,9);  // ↳ Krone aus vier Ballen.
            if(!olive)for(int i=0;i<7;i++){float a=Mathf.Tau*i/7;Lump(new(Mathf.Cos(a)*.27f,1.05f+.08f*(i%3),Mathf.Sin(a)*.27f),.035f,.035f,.035f,new Color("e8c43a"),Coat.Lacquer,3,6);}  // ↳ Sieben Zitronen.
        }  // ↳ Ende von Citrus
        void Fern(){  // ↳ Farn im Flechtkorb mit überhängenden Wedeln.
            Pillar(0,0,0,.32f,.18f,pieceColour,pieceCoat,.22f,14);Hoop(new(0,.32f,0),Y,.22f,.015f,Tone(pieceColour,.85f),pieceCoat,14);Pillar(0,0,.32f,.326f,.2f,potEarth,Coat.Cushion,-1,14);  // ↳ Korb, Rand und Erde.
            for(int i=0;i<12;i++){float a=Mathf.Tau*i/12;var o=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));var mid=o*.2f+Y*.58f;Blade(new(0,.34f,0),mid,o.Cross(Y)*.04f,leafLight);Blade(mid,o*.38f+Y*.42f,o.Cross(Y)*.035f,leafDark);}  // ↳ Zwölf gebogene Wedel.
        }  // ↳ Ende von Fern
        void PlantStand(){  // ↳ Blumenständer mit drei Stufen, Töpfen und Blüten.
            for(int i=0;i<3;i++){float a=Mathf.Tau*i/3+.5f;Pillar(Mathf.Cos(a)*.24f,Mathf.Sin(a)*.24f,0,.92f,.01f,pieceColour,pieceCoat,-1,5);}  // ↳ Drei Stäbe.
            foreach(var (y,x,z,k) in new[]{(.3f,-.14f,.1f,0),(.6f,.12f,.08f,1),(.9f,0f,-.12f,4)}){Pillar(x,z,y-.02f,y,.12f,pieceColour,pieceCoat,-1,12);Pot(.07f,.09f,.12f,new Color("c0704e"),x,y,z);Lump(new(x,y+.2f,z),.1f,.09f,.1f,leafLight,Coat.Lacquer,4,8);Lump(new(x+.04f,y+.27f,z),.025f,.025f,.025f,blossoms[k],Coat.Lacquer,3,6);}  // ↳ Tablett, Topf, Grün und Blüte je Stufe.
        }  // ↳ Ende von PlantStand
        void Cactus(){  // ↳ Säulenkaktus mit einem Arm.
            Pot(.06f,.075f,.1f,pieceColour);Pillar(0,0,.1f,.3f,.04f,leafDark,Coat.Lacquer,.032f,10);Lump(new(0,.3f,0),.032f,.03f,.032f,leafDark,Coat.Lacquer,3,8);  // ↳ Topf und Säule.
            Strut(new(0,.18f,0),new(.06f,.2f,0),.02f,leafDark,Coat.Lacquer);Pillar(.06f,0,.2f,.26f,.02f,leafDark,Coat.Lacquer,.016f,8);  // ↳ Arm.
        }  // ↳ Ende von Cactus
        void Herbs(){  // ↳ Kräutertopf mit dichtem Grün.
            Pot(.07f,.085f,.11f,pieceColour);foreach(var (x,z) in new[]{(0f,0f),(.04f,.03f),(-.04f,.02f),(0f,-.04f)})Lump(new(x,.17f,z),.06f,.06f,.06f,x>0?leafLight:leafDark,Coat.Lacquer,3,8);  // ↳ Topf und Blattbüschel.
        }  // ↳ Ende von Herbs
        void Vase(){  // ↳ Bauchige Vase mit Blumenstrauß.
            Pillar(0,0,0,.12f,.05f,pieceColour,pieceCoat,.08f,14);Pillar(0,0,.12f,.24f,.08f,pieceColour,pieceCoat,.035f,14);Pillar(0,0,.24f,.27f,.035f,pieceColour,pieceCoat,.045f,14);  // ↳ Fuß, Bauch und Hals.
            for(int i=0;i<5;i++){float a=Mathf.Tau*i/5;var top=new Vector3(Mathf.Cos(a)*.08f,.4f+.04f*(i%2),Mathf.Sin(a)*.08f);Strut(new(0,.25f,0),top,.004f,leafDark,Coat.Lacquer,4);Lump(top,.028f,.022f,.028f,blossoms[i],Coat.Lacquer,3,6);}  // ↳ Fünf Stiele mit Blüten.
        }  // ↳ Ende von Vase
        void Orchid(){  // ↳ Orchidee mit Blättern am Grund und gebogener Blütenrispe.
            Pot(.06f,.07f,.12f,pieceColour);for(int i=0;i<4;i++){float a=Mathf.Tau*i/4+.4f;var o=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));Blade(new(0,.13f,0),o*.13f+Y*.16f,o.Cross(Y)*.03f,leafDark);}  // ↳ Topf und vier Blätter.
            Strut(new(0,.13f,0),new(.01f,.34f,0),.004f,leafDark,Coat.Lacquer,4);Strut(new(.01f,.34f,0),new(.09f,.38f,0),.004f,leafDark,Coat.Lacquer,4);  // ↳ Gebogener Blütenstiel.
            for(int i=0;i<5;i++)Lump(new(.01f+.02f*i,.3f+.018f*i-(i>3?.02f:0),.015f*(i%2)),.025f,.02f,.012f,i%2==0?new Color("f3e6ef"):new Color("e9b7d0"),Coat.Lacquer,3,6);  // ↳ Fünf Blüten.
        }  // ↳ Ende von Orchid
        void HangingPlant(){  // ↳ Blumenampel an drei Schnüren mit hängenden Ranken.
            Pillar(0,0,FurnishCeiling-.03f,FurnishCeiling,.018f,brassFit,Coat.Chrome,-1,8);for(int i=0;i<3;i++){float a=Mathf.Tau*i/3;Strut(new(0,FurnishCeiling-.03f,0),new(Mathf.Cos(a)*.14f,1.95f,Mathf.Sin(a)*.14f),.004f,new Color("b49a6a"),Coat.Cushion,4);}  // ↳ Haken an der Decke und drei Schnüre.
            Pillar(0,0,1.8f,1.95f,.12f,pieceColour,pieceCoat,.16f,14);Lump(new(0,1.97f,0),.15f,.06f,.15f,leafLight,Coat.Lacquer,4,10);  // ↳ Topf und Grün obendrauf.
            for(int i=0;i<8;i++){float a=Mathf.Tau*i/8;var o=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));for(int k=0;k<3;k++)Lump(o*(.17f+.03f*k)+Y*(1.82f-.14f*k-.04f*(i%3)),.045f,.04f,.045f,k%2==0?leafDark:leafLight,Coat.Lacquer,3,6);}  // ↳ Acht Ranken mit je drei Blattbüscheln.
        }  // ↳ Ende von HangingPlant
        void Bonsai(){  // ↳ Bonsai in flacher Schale mit gewundenem Stamm.
            Body(-.14f,.14f,0,.05f,-.1f,.1f);Slab(-.12f,.12f,.05f,.054f,-.08f,.08f,potEarth,Coat.Cushion);  // ↳ Schale und Erde.
            var bark=new Color("6b5a44");Strut(new(0,.05f,0),new(.04f,.12f,0),.014f,bark,Coat.Furnish);Strut(new(.04f,.12f,0),new(-.03f,.2f,.01f),.011f,bark,Coat.Furnish);  // ↳ Stamm.
            foreach(var (x,y,z) in new[]{(-.06f,.22f,.01f),(.07f,.15f,.02f),(0f,.26f,-.02f)})Lump(new(x,y,z),.07f,.025f,.05f,leafDark,Coat.Lacquer,3,8);  // ↳ Drei flache Laubpolster.
        }  // ↳ Ende von Bonsai
        void WindowBox(){  // ↳ Blumenkasten auf dem Fensterbrett mit Blüten.
            Body(-.38f,.38f,FurnishSill,FurnishSill+.16f,-.42f,-.26f);Slab(-.36f,.36f,FurnishSill+.16f,FurnishSill+.164f,-.41f,-.27f,potEarth,Coat.Cushion);  // ↳ Kasten und Erde.
            for(int i=0;i<6;i++){float x=-.3f+.12f*i;Lump(new(x,FurnishSill+.21f,-.34f),.06f,.05f,.06f,leafDark,Coat.Lacquer,3,8);Lump(new(x+.02f,FurnishSill+.26f,-.33f),.03f,.025f,.03f,blossoms[i],Coat.Lacquer,3,6);}  // ↳ Sechs Pflanzen mit Blüte.
        }  // ↳ Ende von WindowBox

        void Picture(float hw,float hh,float y,int motif){  // ↳ Bild im Rahmen: Landschaft, Stillleben oder Blume.
            Body(-hw,hw,y-hh,y+hh,-.42f,-.39f);float w=hw-.045f,h=hh-.045f;  // ↳ Rahmen und Bildfläche.
            switch(motif){  // ↳ Motiv nach Bildart.
                case 0:Slab(-w,w,y-.05f,y+h,-.39f,-.386f,new Color("9cb7c9"),Coat.Lacquer);Slab(-w,w,y-h,y-.05f,-.39f,-.386f,new Color("7a8f56"),Coat.Lacquer);Slab(-w,w*.2f,y-h,y-.12f,-.386f,-.384f,new Color("5f7845"),Coat.Lacquer);Lump(new(w*.55f,y+h*.55f,-.385f),.04f,.04f,.004f,new Color("f2d58a"),Coat.Lacquer,3,8);break;  // ↳ Himmel, Wiese, Hügel und Sonne.
                case 1:Slab(-w,w,y-h,y+h,-.39f,-.386f,new Color("3b302a"),Coat.Lacquer);Lump(new(0,y-h*.45f,-.385f),w*.7f,.035f,.004f,brassFit,Coat.Lacquer,3,8);foreach(var (x,c) in new[]{(-.07f,"b3403a"),(0f,"e3b34a"),(.07f,"7d9a43")})Lump(new(x,y-h*.3f,-.384f),.045f,.045f,.004f,new Color(c),Coat.Lacquer,3,8);break;  // ↳ Dunkler Grund, Schale und Früchte.
                default:Slab(-w,w,y-h,y+h,-.39f,-.386f,new Color("efe6d2"),Coat.Lacquer);Slab(-.004f,.004f,y-h*.8f,y+h*.2f,-.386f,-.384f,leafDark,Coat.Lacquer);foreach(var (dx,dy) in new[]{(0f,.3f),(-.05f,.22f),(.05f,.22f)})Lump(new(dx,y+h*dy*2,-.384f),.03f,.03f,.004f,blossoms[0],Coat.Lacquer,3,8);break;  // ↳ Heller Grund mit Blume.
            }  // ↳ Ende des Motivs.
        }  // ↳ Ende von Picture
        void WallClock(){  // ↳ Pendeluhr mit Zifferblatt, Zeigern und Pendel.
            Body(-.14f,.14f,1.2f,2f,-.42f,-.32f);Body(-.16f,.16f,2f,2.06f,-.42f,-.3f,.92f);  // ↳ Gehäuse und Krone.
            Strut(new(0,1.82f,-.32f),new(0,1.82f,-.31f),.11f,porcelain,Coat.Lacquer,18);Slab(-.004f,.004f,1.82f,1.9f,-.31f,-.305f,inkBlack,Coat.Lacquer);Slab(0,.06f,1.816f,1.824f,-.31f,-.305f,inkBlack,Coat.Lacquer);  // ↳ Zifferblatt mit zwei Zeigern.
            Slab(-.08f,.08f,1.3f,1.66f,-.32f,-.315f,inkBlack,Coat.Lacquer);Strut(new(0,1.64f,-.313f),new(0,1.4f,-.313f),.004f,brassFit,Coat.Chrome,4);Strut(new(0,1.38f,-.316f),new(0,1.38f,-.308f),.035f,brassFit,Coat.Chrome,12);  // ↳ Pendelfenster, Stange und Scheibe.
        }  // ↳ Ende von WallClock
        void Tapestry(){  // ↳ Wandteppich an einer Holzstange mit Bändern, Raute und Fransen.
            Strut(new(-.4f,2.1f,-.39f),new(.4f,2.1f,-.39f),.012f,walnut,Coat.Furnish);Body(-.36f,.36f,1f,2.08f,-.41f,-.396f);  // ↳ Stange und Tuch.
            foreach(float y in new[]{1.2f,1.86f})Body(-.36f,.36f,y,y+.06f,-.396f,-.393f,.72f);Prism(new(0,1.53f,-.394f),new(.13f,.13f,0),new(-.13f,.13f,0),new(0,0,.002f),Tone(pieceColour,1.15f),pieceCoat);  // ↳ Zwei Bänder und Raute.
            for(int i=0;i<9;i++)Slab(-.32f+.08f*i,-.31f+.08f*i,.92f,1f,-.405f,-.4f,Tone(pieceColour,.8f),pieceCoat);  // ↳ Fransen.
        }  // ↳ Ende von Tapestry
        void WallWreath(){  // ↳ Wandkranz aus Zweigen mit Laub und Schleife.
            Hoop(new(0,1.6f,-.38f),Z,.18f,.03f,pieceColour,pieceCoat,14);  // ↳ Zweigring.
            for(int i=0;i<10;i++){float a=Mathf.Tau*i/10;Lump(new(Mathf.Cos(a)*.18f,1.6f+Mathf.Sin(a)*.18f,-.36f),.06f,.06f,.035f,i%2==0?leafDark:leafLight,Coat.Lacquer,3,6);}  // ↳ Zehn Laubbüschel.
            Slab(-.05f,.05f,1.38f,1.44f,-.335f,-.32f,new Color("a8463a"),Coat.Cushion);  // ↳ Rote Schleife.
        }  // ↳ Ende von WallWreath
        void Curtain(){  // ↳ Vorhang an einer Stange über dem Fenster mit zwei gefalteten Bahnen an den Seiten.
            Strut(new(-.4f,2.3f,-.36f),new(.4f,2.3f,-.36f),.015f,brassFit,Coat.Chrome);Body(-.42f,.42f,2.18f,2.33f,-.35f,-.33f,.95f);  // ↳ Stange und Querbehang.
            foreach(int s in new[]{-1,1})for(int i=0;i<3;i++){float x=s*(.42f-.055f*i);Body(x,x-s*.055f,.25f,2.28f,-.39f+.025f*(i%2),-.36f+.025f*(i%2),1-.05f*(i%2));}  // ↳ Je Seite drei Falten.
        }  // ↳ Ende von Curtain
        void Rug(float hx,float zb,float zf,int w,int d){  // ↳ Teppich mit dunklem Rand, Mittelfeld, Medaillon ab 2 × 2 m und Fransen.
            Body(-hx,hx,0,.012f,zb+.04f,zf-.04f,.72f);Body(-hx+.1f,hx-.1f,.012f,.016f,zb+.14f,zf-.14f);  // ↳ Rand und Mittelfeld.
            float m=Math.Min(hx,zf)*.5f;if(w>=2&&d>=2)Prism(new(0,.0175f,0),new(m*.7071f,0,m*.7071f),new(0,.0015f,0),new(-m*.7071f,0,m*.7071f),Tone(pieceColour,1.15f),pieceCoat);  // ↳ Rautenmedaillon.
            foreach(float z in new[]{zb,zf-.04f})Slab(-hx+.05f,hx-.05f,0,.006f,z,z+.04f,paperWhite,Coat.Cushion);  // ↳ Fransen an den Enden.
        }  // ↳ Ende von Rug
        void RoundRug(){  // ↳ Runder Teppich mit Rand und Mittelkreis.
            Pillar(0,0,0,.012f,.84f,Tone(pieceColour,.72f),pieceCoat,-1,28);Pillar(0,0,.012f,.016f,.72f,pieceColour,pieceCoat,-1,28);Pillar(0,0,.016f,.019f,.3f,Tone(pieceColour,1.15f),pieceCoat,-1,24);  // ↳ Rand, Feld und Mittelkreis.
        }  // ↳ Ende von RoundRug
        void RagRug(float hx,float zb,float zf){  // ↳ Flickenteppich aus quer gewebten Streifen.
            var tones=new[]{pieceColour,Tone(pieceColour,.7f),paperWhite,Tone(pieceColour,1.15f),new Color("8195a8")};int k=0;  // ↳ Fünf Streifenfarben.
            for(float x=-hx;x<hx-.01f;x+=.08f)Slab(x,Math.Min(x+.08f,hx),0,.012f,zb+.04f,zf-.04f,tones[k++%tones.Length],Coat.Cushion);  // ↳ Streifen über die ganze Breite.
        }  // ↳ Ende von RagRug
        void Sheepskin(){  // ↳ Schaffell als flacher, unregelmäßiger Umriss.
            Lump(new(0,.012f,0),.3f,.012f,.36f,pieceColour,pieceCoat,3,14);foreach(var (x,z) in new[]{(-.26f,-.24f),(.26f,-.24f),(-.24f,.26f),(.24f,.26f)})Lump(new(x,.01f,z),.1f,.01f,.08f,pieceColour,pieceCoat,3,8);  // ↳ Körper und vier Zipfel.
        }  // ↳ Ende von Sheepskin

        void Workbench(float hx){  // ↳ Werkbank mit dicker Platte, Ablage, Rückwand mit Werkzeug und Schraubstock.
            Body(-hx,hx,.8f,.88f,-.38f,.3f,1.03f);foreach(float x in new[]{-hx+.07f,hx-.07f})foreach(float z in new[]{-.32f,.24f})Body(x-.035f,x+.035f,0,.8f,z-.035f,z+.035f);  // ↳ Platte und vier Beine.
            Body(-hx+.05f,hx-.05f,.18f,.21f,-.34f,.26f,.95f);Body(-hx,hx,.88f,1.25f,-.42f,-.38f,.9f);  // ↳ Ablage und Rückwand.
            Strut(new(-.5f,1.1f,-.37f),new(-.5f,.95f,-.37f),.012f,walnut,Coat.Furnish);Slab(-.54f,-.46f,1.1f,1.13f,-.375f,-.355f,ironFit,Coat.Chrome);  // ↳ Hammer.
            Slab(-.2f,.2f,1f,1.1f,-.375f,-.372f,steelFit,Coat.Chrome);Slab(.2f,.28f,1.02f,1.1f,-.375f,-.36f,walnut,Coat.Furnish);  // ↳ Säge.
            Slab(hx-.3f,hx-.12f,.74f,.88f,.3f,.37f,ironFit,Coat.Chrome);Strut(new(hx-.21f,.8f,.37f),new(hx-.21f,.8f,.4f),.012f,steelFit,Coat.Chrome);Strut(new(hx-.3f,.8f,.4f),new(hx-.12f,.8f,.4f),.008f,steelFit,Coat.Chrome);  // ↳ Schraubstock mit Spindel und Knebel.
        }  // ↳ Ende von Workbench
        void JoinersBench(float hx){  // ↳ Hobelbank mit Vorder- und Hinterzange, Bankhaken und Werkzeugmulde.
            Body(-hx,hx,.78f,.86f,-.36f,.3f,1.03f);Body(-hx+.1f,hx-.1f,.76f,.78f,-.36f,-.2f,.8f);  // ↳ Platte und Mulde.
            Body(-hx,-hx+.3f,.6f,.86f,.3f,.36f,.95f);Strut(new(-hx+.15f,.72f,.36f),new(-hx+.15f,.72f,.4f),.015f,walnut,Coat.Furnish);Strut(new(-hx+.05f,.72f,.4f),new(-hx+.25f,.72f,.4f),.008f,walnut,Coat.Furnish);  // ↳ Vorderzange mit Spindel und Knebel.
            Body(hx-.2f,hx,.72f,.86f,-.36f,.3f,.95f);for(int i=0;i<5;i++)Slab(-.5f+.22f*i,-.48f+.22f*i,.86f,.88f,.2f,.22f,steelFit,Coat.Chrome);  // ↳ Hinterzange und Bankhaken.
            foreach(float x in new[]{-hx+.2f,hx-.25f}){Body(x-.05f,x+.05f,0,.08f,-.32f,.26f,.92f);Body(x-.04f,x+.04f,.08f,.78f,-.25f,-.17f);Body(x-.04f,x+.04f,.08f,.78f,.15f,.23f);}  // ↳ Zwei Füße mit Stollen.
            Body(-hx+.2f,hx-.25f,.25f,.33f,-.03f,.03f,.95f);  // ↳ Längsriegel.
        }  // ↳ Ende von JoinersBench
        void SewingTable(){  // ↳ Nähtisch mit Schublade und schwarzer Nähmaschine.
            Body(-.4f,.4f,.7f,.74f,-.3f,.25f,1.03f);DrawerFront(-.2f,.2f,.62f,.69f,.2f);Body(-.36f,.36f,.6f,.7f,-.27f,.2f,.95f);  // ↳ Platte, Schublade und Zarge.
            foreach(float x in new[]{-.36f,.36f})foreach(float z in new[]{-.26f,.21f})Pillar(x,z,0,.6f,.022f,pieceColour,pieceCoat,.017f);  // ↳ Vier Beine.
            Slab(-.2f,.2f,.74f,.78f,-.15f,.08f,inkBlack,Coat.Lacquer);Slab(.1f,.18f,.78f,.98f,-.1f,.03f,inkBlack,Coat.Lacquer);Slab(-.2f,.18f,.92f,1f,-.1f,.03f,inkBlack,Coat.Lacquer);Slab(-.2f,-.12f,.82f,.92f,-.1f,.03f,inkBlack,Coat.Lacquer);  // ↳ Maschine: Bett, Ständer, Arm und Kopf.
            Strut(new(.18f,.92f,-.035f),new(.2f,.92f,-.035f),.06f,steelFit,Coat.Chrome,14);Strut(new(-.16f,.82f,-.035f),new(-.16f,.76f,-.035f),.004f,steelFit,Coat.Chrome,4);  // ↳ Handrad und Nadel.
        }  // ↳ Ende von SewingTable
        void Easel(){  // ↳ Staffelei mit Leinwand und begonnenem Bild.
            foreach(int s in new[]{-1,1})Strut(new(s*.25f,.02f,.15f),new(s*.03f,1.7f,-.05f),.018f,pieceColour,pieceCoat);Strut(new(0,.02f,-.38f),new(0,1.6f,-.08f),.016f,pieceColour,pieceCoat);  // ↳ Drei Beine.
            Body(-.3f,.3f,.75f,.79f,.04f,.12f);Slab(-.27f,.27f,.79f,1.42f,.07f,.09f,paperWhite,Coat.Lacquer);  // ↳ Ablage und Leinwand.
            Slab(-.24f,.24f,1.12f,1.39f,.09f,.092f,new Color("9cb7c9"),Coat.Lacquer);Slab(-.24f,.1f,.82f,1.12f,.09f,.092f,new Color("7a8f56"),Coat.Lacquer);  // ↳ Begonnenes Bild.
        }  // ↳ Ende von Easel
        void Piano(){  // ↳ Klavier mit Tastatur, Notenpult, Pedalen und Deckel auf 124 cm.
            Body(-.72f,.72f,.12f,.68f,-.42f,.02f);Body(-.72f,.72f,.78f,1.22f,-.42f,.06f);Body(-.72f,.72f,1.22f,1.24f,-.42f,.08f,1.04f);  // ↳ Unterteil, Oberteil und Deckel.
            Body(-.72f,.72f,.68f,.76f,-.42f,.28f,.97f);Slab(-.66f,.66f,.76f,.78f,.04f,.27f,porcelain,Coat.Lacquer);  // ↳ Spieltisch und weiße Tasten.
            for(int i=0;i<51;i++){if(i%7 is 2 or 6)continue;float x=-.66f+1.32f*(i+1)/52;Slab(x-.007f,x+.007f,.78f,.8f,.04f,.16f,inkBlack,Coat.Lacquer);}  // ↳ Schwarze Tasten nach Oktavmuster.
            Body(-.3f,.3f,.86f,1f,.06f,.08f,.92f);foreach(float x in new[]{-.6f,.6f})Pillar(x,.22f,0,.68f,.03f,pieceColour,pieceCoat,.024f,8);  // ↳ Notenpult und Säulen.
            Body(-.72f,.72f,0,.12f,-.42f,-.02f,.8f);for(int i=-1;i<=1;i++)Slab(i*.06f-.015f,i*.06f+.015f,.04f,.05f,-.02f,.08f,brassFit,Coat.Chrome);  // ↳ Sockel und drei Pedale.
        }  // ↳ Ende von Piano
        void Lectern(){  // ↳ Lesepult mit Säule, schräger Platte und aufgeschlagenem Buch.
            Body(-.25f,.25f,0,.05f,-.05f,.05f);Body(-.05f,.05f,0,.05f,-.25f,.25f);Pillar(0,0,.05f,1f,.04f,pieceColour,pieceCoat,.035f,8);  // ↳ Kreuzfuß und Säule.
            Tilted(new(0,1.07f,0),X*.26f,new(0,.07f,-.17f),.015f,Tone(pieceColour,1.04f),pieceCoat);Strut(new(-.26f,1f,.18f),new(.26f,1f,.18f),.01f,pieceColour,pieceCoat);  // ↳ Schräge Platte und Leiste.
            var n=new Vector3(0,.17f,.07f).Normalized();Tilted(new Vector3(0,1.07f,0)+n*.025f,X*.2f,new(0,.05f,-.12f),.008f,paperWhite,Coat.Lacquer);Tilted(new Vector3(0,1.07f,0)+n*.017f,X*.21f,new(0,.055f,-.13f),.004f,new Color("6b3b2b"),Coat.Hide);  // ↳ Aufgeschlagenes Buch auf seinem Einband.
        }  // ↳ Ende von Lectern
        void Loom(float hx){  // ↳ Webstuhl mit Rahmen, Kett- und Brustbaum, Fäden, Webstück, Schaft und Tritten.
            foreach(float x in new[]{-hx+.03f,hx-.03f})foreach(float z in new[]{-.36f,.3f})Body(x-.03f,x+.03f,0,1.5f,z-.03f,z+.03f);  // ↳ Vier Pfosten.
            foreach(float z in new[]{-.36f,.3f})Body(-hx,hx,1.45f,1.5f,z-.03f,z+.03f,.95f);foreach(float x in new[]{-hx+.03f,hx-.03f})foreach(float y in new[]{.15f,1.47f})Body(x-.03f,x+.03f,y-.03f,y+.03f,-.36f,.3f,.95f);  // ↳ Riegel oben und an den Seiten.
            Strut(new(-hx+.06f,.9f,.3f),new(hx-.06f,.9f,.3f),.04f,pieceColour,pieceCoat,8);Strut(new(-hx+.06f,.9f,-.36f),new(hx-.06f,.9f,-.36f),.05f,pieceColour,pieceCoat,8);  // ↳ Brust- und Kettbaum.
            Slab(-hx+.15f,hx-.15f,.9f,.905f,-.32f,0,paperWhite,Coat.Cushion);Slab(-hx+.15f,hx-.15f,.9f,.91f,0,.27f,new Color("a8563b"),Coat.Cushion);  // ↳ Kettfäden und Webstück.
            Body(-hx+.12f,hx-.12f,1.36f,1.4f,-.06f,-.02f);Body(-hx+.12f,hx-.12f,.98f,1.02f,-.06f,-.02f);foreach(float x in new[]{-hx+.12f,hx-.12f})Body(x-.02f,x+.02f,.98f,1.4f,-.06f,-.02f);  // ↳ Schaftrahmen.
            for(int i=0;i<3;i++)Body(-.3f+.25f*i,-.22f+.25f*i,.08f,.11f,-.3f,.25f,.9f);  // ↳ Drei Tritte.
        }  // ↳ Ende von Loom
        void SpinningWheel(){  // ↳ Spinnrad mit Bank, Speichenrad, Spule mit Wolle und Tritt.
            Body(-.12f,.12f,.3f,.36f,-.4f,.3f);Strut(new(0,.3f,-.35f),new(0,.02f,-.38f),.02f,pieceColour,pieceCoat);foreach(int s in new[]{-1,1})Strut(new(s*.1f,.3f,.25f),new(s*.14f,.02f,.32f),.02f,pieceColour,pieceCoat);  // ↳ Bank und drei Beine.
            foreach(int s in new[]{-1,1})Body(s*.06f-.015f,s*.06f+.015f,.36f,.72f,.03f,.07f);var hub=new Vector3(0,.7f,.05f);  // ↳ Zwei Radstützen und Nabe.
            Hoop(hub,X,.27f,.02f,pieceColour,pieceCoat,16);for(int i=0;i<8;i++){float a=Mathf.Tau*i/8;Strut(hub,hub+new Vector3(0,Mathf.Sin(a),Mathf.Cos(a))*.26f,.007f,pieceColour,pieceCoat,4);}Strut(hub-X*.05f,hub+X*.05f,.03f,pieceColour,pieceCoat,8);  // ↳ Radkranz, acht Speichen und Nabe.
            Body(-.04f,.04f,.36f,.6f,-.32f,-.26f);Strut(new(-.07f,.55f,-.29f),new(.07f,.55f,-.29f),.03f,pieceColour,pieceCoat,8);Lump(new(0,.55f,-.29f),.05f,.045f,.045f,paperWhite,Coat.Cushion,4,8);  // ↳ Flügelstütze, Spule und Wolle.
            Body(-.1f,.1f,.04f,.06f,-.05f,.3f,.92f);Strut(new(.08f,.06f,.2f),new(.08f,.6f,.05f),.006f,pieceColour,pieceCoat,4);  // ↳ Tritt und Pleuel.
        }  // ↳ Ende von SpinningWheel
        void PottersWheel(){  // ↳ Töpferscheibe mit Gehäuse, Spritzschutz, Drehteller, Ton und Pedal.
            Body(-.3f,.3f,0,.42f,-.3f,.25f);Pillar(0,0,.42f,.5f,.25f,new Color("5a5552"),Coat.Lacquer,.28f,18);Pillar(0,0,.5f,.53f,.18f,steelFit,Coat.Chrome,-1,18);  // ↳ Gehäuse, Spritzschutz und Teller.
            Pillar(0,0,.53f,.66f,.08f,new Color("b4734b"),Coat.Lacquer,.06f,14);Lump(new(0,.66f,0),.06f,.025f,.06f,new Color("b4734b"),Coat.Lacquer,3,10);  // ↳ Tonklumpen.
            Body(.2f,.32f,0,.05f,.25f,.38f,.8f);  // ↳ Pedal.
        }  // ↳ Ende von PottersWheel
        void GameTable(){  // ↳ Spieltisch mit Schachbrett und einigen Figuren.
            Body(-.4f,.4f,.7f,.74f,-.4f,.4f,1.03f);Body(-.36f,.36f,.62f,.7f,-.36f,.36f,.95f);foreach(float x in new[]{-.34f,.34f})foreach(float z in new[]{-.34f,.34f})Pillar(x,z,0,.62f,.025f,pieceColour,pieceCoat,.02f,8);  // ↳ Platte, Zarge und Beine.
            for(int i=0;i<8;i++)for(int j=0;j<8;j++)Slab(-.2f+.05f*i,-.15f+.05f*i,.74f,.742f,-.2f+.05f*j,-.15f+.05f*j,(i+j)%2==0?Tone(pieceColour,1.3f):Tone(pieceColour,.5f),pieceCoat);  // ↳ 64 Felder.
            foreach(var (x,z,light) in new[]{(-.175f,-.175f,true),(-.075f,-.125f,true),(.025f,-.175f,true),(.125f,.175f,false),(-.025f,.125f,false),(.175f,.075f,false)})Pillar(x,z,.742f,.79f,.012f,light?porcelain:inkBlack,Coat.Lacquer,.008f,8);  // ↳ Sechs Figuren.
        }  // ↳ Ende von GameTable
        void Globe(){  // ↳ Standglobus mit Dreifuß, Horizontring und Meridian.
            for(int i=0;i<3;i++){float a=Mathf.Tau*i/3;var o=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));Strut(o*.26f+Y*.02f,o*.27f+Y*.62f,.018f,pieceColour,pieceCoat);}  // ↳ Drei Beine bis zum Ring.
            Hoop(new(0,.62f,0),Y,.28f,.016f,pieceColour,pieceCoat,16);Hoop(new(0,.62f,0),new Vector3(.4f,0,1),.25f,.008f,brassFit,Coat.Chrome,16);  // ↳ Horizontring und Meridian.
            Lump(new(0,.62f,0),.23f,.23f,.23f,new Color("5f8fb5"),Coat.Lacquer,7,12);foreach(var (x,y,z) in new[]{(.1f,.72f,.19f),(-.15f,.6f,.16f),(.2f,.55f,-.08f),(-.05f,.78f,-.17f)})Lump(new(x,y,z),.08f,.06f,.07f,new Color("8a9a5b"),Coat.Lacquer,3,6);  // ↳ Kugel mit Erdteilen.
        }  // ↳ Ende von Globe
        void ToolBoard(){  // ↳ Werkzeugwand mit Hammer, Säge, Schlüssel, Zange und Schraubendrehern.
            Body(-.42f,.42f,1.15f,1.85f,-.42f,-.4f);  // ↳ Lochplatte.
            Strut(new(-.3f,1.75f,-.39f),new(-.3f,1.45f,-.39f),.013f,walnut,Coat.Furnish);Slab(-.35f,-.25f,1.75f,1.79f,-.395f,-.375f,ironFit,Coat.Chrome);  // ↳ Hammer.
            Slab(-.18f,.08f,1.5f,1.62f,-.398f,-.395f,steelFit,Coat.Chrome);Slab(.08f,.16f,1.5f,1.64f,-.4f,-.38f,walnut,Coat.Furnish);  // ↳ Säge.
            Slab(.22f,.25f,1.3f,1.6f,-.398f,-.392f,steelFit,Coat.Chrome);Strut(new(.33f,1.6f,-.39f),new(.3f,1.36f,-.39f),.012f,new Color("b3403a"),Coat.Lacquer);Strut(new(.37f,1.6f,-.39f),new(.4f,1.36f,-.39f),.012f,new Color("b3403a"),Coat.Lacquer);  // ↳ Schlüssel und Zange.
            for(int i=0;i<4;i++){float x=-.35f+.09f*i;Pillar(x,-.39f,1.2f,1.3f,.004f,steelFit,Coat.Chrome,-1,4);Pillar(x,-.39f,1.3f,1.38f,.014f,blossoms[i],Coat.Lacquer,-1,6);}  // ↳ Vier Schraubendreher.
        }  // ↳ Ende von ToolBoard
        void PinBoard(){  // ↳ Pinnwand mit Korkfläche, Zetteln und Nadeln.
            Body(-.36f,.36f,1.3f,1.82f,-.42f,-.4f);Slab(-.33f,.33f,1.33f,1.79f,-.4f,-.398f,corkBoard,Coat.Cushion);  // ↳ Rahmen und Kork.
            foreach(var (x,y,c) in new[]{(-.2f,1.65f,"f0e9d6"),(.05f,1.7f,"f2d58a"),(.2f,1.5f,"e9b7d0"),(-.12f,1.45f,"f0e9d6"),(.1f,1.42f,"bfd8c0")}){Slab(x-.07f,x+.07f,y-.06f,y+.06f,-.398f,-.396f,new Color(c),Coat.Lacquer);Lump(new(x,y+.045f,-.394f),.008f,.008f,.006f,blossoms[0],Coat.Lacquer,3,5);}  // ↳ Fünf Zettel mit Nadeln.
        }  // ↳ Ende von PinBoard
        void Telescope(){  // ↳ Fernrohr auf Dreibein, schräg nach oben gerichtet.
            for(int i=0;i<3;i++){float a=Mathf.Tau*i/3+.5f;Strut(new(0,1.08f,0),new(Mathf.Cos(a)*.3f,.02f,Mathf.Sin(a)*.3f),.014f,walnut,Coat.Furnish);}Lump(new(0,1.1f,0),.04f,.04f,.04f,pieceColour,pieceCoat,3,8);  // ↳ Dreibein und Kopf.
            Turn(new(0,1.08f,-.25f),new(0,1.34f,.26f),.045f,.06f,pieceColour,pieceCoat,12);Strut(new(0,1.06f,-.27f),new(0,1.05f,-.31f),.015f,inkBlack,Coat.Lacquer,8);  // ↳ Rohr und Okular.
        }  // ↳ Ende von Telescope
        void Guitar(){  // ↳ Gitarre im Ständer, leicht nach hinten gelehnt.
            foreach(int s in new[]{-1,1})Strut(new(s*.15f,.02f,.12f),new(0,.62f,-.14f),.012f,inkBlack,Coat.Lacquer);Strut(new(-.15f,.15f,.12f),new(.15f,.15f,.12f),.012f,inkBlack,Coat.Lacquer);  // ↳ Ständer.
            Lump(new(0,.32f,.04f),.19f,.2f,.06f,pieceColour,pieceCoat,5,12);Lump(new(0,.56f,0),.15f,.14f,.055f,pieceColour,pieceCoat,5,12);  // ↳ Unterer und oberer Korpus.
            Strut(new(0,.44f,.09f),new(0,.44f,.105f),.045f,inkBlack,Coat.Lacquer,12);Strut(new(0,.66f,-.02f),new(0,1.06f,-.12f),.024f,walnut,Coat.Furnish);Slab(-.04f,.04f,1.06f,1.18f,-.15f,-.11f,walnut,Coat.Furnish);  // ↳ Schallloch, Hals und Kopf.
        }  // ↳ Ende von Guitar
    }  // ↳ Ende der Formen im Baukasten.
}  // ↳ Ende der Formen.
