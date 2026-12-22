using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Räucherkammer (BP-047.13) und die Räucherfische am Marktstand.
// Meter, +Z ist die Seite mit der Tür, der Ursprung liegt am Boden unter der Mitte der Fläche von 2 × 2 m.
public static partial class Architecture  // ↳ Ergänzt die gemeinsamen Modelle um die Räucherkammer.
{  // ↳ Beginn von Architecture
    sealed partial class Builder  // ↳ Dieselben Bausteine und Oberflächen wie Küche und Bienenstand.
    {  // ↳ Beginn von Builder
        // Gemauertes Räucherhaus: Bruchsteinsockel, Ziegelwände, Satteldach mit gemauertem Abzug, Bohlentür, eiserne
        // Feuerklappe am Glutkasten und ein Stapel Buchenscheite am linken Giebel. Der First liegt wie in Microclimate.cs
        // bei 2,42 m. Alles bleibt innerhalb der zwei mal zwei Meter des Bauplatzes.
        public void Smokehouse()  // ↳ Baut das Modell für Spec.All["smoke"].
        {  // ↳ Beginn von Smokehouse
            const float width=1.46f,depth=1.3f,plinth=.24f,eave=1.84f,rise=.58f;  // ↳ Wandmaße, Sockel, Traufe und Dachanstieg in Metern.
            var brick=new Color("9a5a40");  // ↳ Rot gebrannte Ziegel.
            var soot=new Color("2b2621");  // ↳ Ruß an Abzug und Feuerklappe.
            var plank=new Color("6b5140");  // ↳ Geölte Eichenbohlen der Tür.
            Foundation(width,depth,plinth);  // ↳ Bruchsteinsockel gegen Bodenfeuchte.
            Face();  // ↳ Zurück zur Mitte nach den vier Sockelseiten.
            Box(0,(plinth+eave)*.5f,0,width,eave-plinth,depth,brick,Coat.Brick);  // ↳ Ziegelwände vom Sockel bis zur Traufe.
            foreach(int side in new[]{-1,1}){  // ↳ Linker und rechter Giebel.
                Face(side*width*.5f,0,side);  // ↳ Blick von außen auf die Giebelseite.
                Panel(Coat.Brick,brick,Z,new(-depth*.5f,eave,0),new(depth*.5f,eave,0),new(0,eave+rise,0));  // ↳ Gemauertes Giebeldreieck bis zum First.
            }  // ↳ Ende der Giebel.
            Face();  // ↳ Dach und Abzug liegen mittig.
            Roof(width+.24f,depth+.3f,eave,rise,new Color("8c4a32"));  // ↳ Ziegeldach mit 12 cm Ortgang und 15 cm Traufe.
            Box(0,eave+rise+.1f,0,.34f,.42f,.3f,brick,Coat.Brick);  // ↳ Gemauerter Abzug auf dem First.
            Box(0,eave+rise+.34f,0,.46f,.05f,.42f,soot,Coat.Iron);  // ↳ Blechhaube gegen Regen, vom Rauch geschwärzt.
            foreach(int sx in new[]{-1,1})Box(sx*.2f,eave+rise+.3f,0,.035f,.07f,.035f,iron,Coat.Iron);  // ↳ Zwei Stützen tragen die Haube.
            Face(0,depth*.5f);  // ↳ Vorderseite mit der Tür.
            Box(0,plinth+.72f,.02f,.76f,1.44f,.04f,old);  // ↳ Türzarge aus altem Eichenholz.
            for(int i=0;i<4;i++)Box(-.225f+i*.15f,plinth+.7f,.05f,.145f,1.36f,.035f,Vary(plank));  // ↳ Vier senkrechte Bohlen.
            foreach(float y in new[]{plinth+.22f,plinth+1.16f}){  // ↳ Unterer und oberer Riegel.
                Box(0,y,.074f,.6f,.09f,.022f,Tone(plank,.82f));  // ↳ Querriegel auf den Bohlen.
                Box(-.17f,y,.088f,.26f,.034f,.01f,iron,Coat.Iron);  // ↳ Geschmiedetes Langband.
            }  // ↳ Ende der Riegel.
            Box(.21f,plinth+.72f,.084f,.05f,.14f,.016f,iron,Coat.Iron);  // ↳ Riegelschloss.
            Box(0,plinth+1.49f,.03f,.9f,.1f,.06f,old);  // ↳ Sturzbalken über der Tür.
            Box(0,.12f,.12f,.86f,.24f,.2f,Tone(stone,.9f),Coat.Lime);  // ↳ Trittstein vor der Tür.
            Face(width*.5f,0,1);  // ↳ Rechter Giebel mit dem Glutkasten.
            Box(0,plinth+.3f,.02f,.5f,.4f,.04f,soot,Coat.Iron);  // ↳ Rußiger Rahmen des Glutkastens.
            Box(0,plinth+.3f,.045f,.38f,.3f,.02f,iron,Coat.Iron);  // ↳ Eiserne Feuerklappe.
            Turn(new(.13f,plinth+.3f,.055f),new(.13f,plinth+.3f,.11f),.018f,.014f,brass);  // ↳ Griff der Klappe.
            Box(0,plinth+.56f,.06f,.44f,.06f,.12f,Tone(stone,.8f),Coat.Lime);  // ↳ Steinsturz über der Klappe.
            Face();  // ↳ Holzstapel in Hofrichtung.
            for(int row=0;row<3;row++)  // ↳ Drei Lagen Buchenscheite.
                for(int i=0;i<4-row;i++){  // ↳ Jede Lage einen Scheit weniger.
                    float z=-.33f+(i+row*.5f)*.12f,y=.06f+row*.1f;  // ↳ Versatz wie bei einem echten Stapel.
                    Turn(new(-.97f,y,z),new(-.75f,y,z),.055f,.055f,Vary(new Color("a98763")),Coat.Timber,7);  // ↳ Buchenscheit quer zur Giebelwand.
                }  // ↳ Ende der Lage.
        }  // ↳ Ende von Smokehouse
        // Räucherfisch am Marktstand: derselbe Körper wie der frische Fisch, goldbraun geräuchert und mit dem Faden, an
        // dem er in der Kammer hing.
        void SmokedGoods(string crop)  // ↳ Ware der Räucherkammer für die Auslage.
        {  // ↳ Beginn von SmokedGoods
            FishBody(Smokery.Find(crop)!.Fish,true);  // ↳ Körper und Flossen in den Farben des Räucherfischs.
            Turn(new(-.15f,.041f,0),new(-.15f,.095f,0),.004f,.004f,new Color("efe3c4"),Coat.Linen,5);  // ↳ Hängefaden an der Schwanzwurzel.
        }  // ↳ Ende von SmokedGoods
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
