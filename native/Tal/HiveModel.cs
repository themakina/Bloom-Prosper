using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Bienenstand der Imkerei (BP-052.01) und die Waren Honig, Wachs und Kerzen am Marktstand.
// Meter, +Z ist die Seite mit dem Flugloch, der Ursprung liegt am Boden unter der Mitte.
public static partial class Architecture  // ↳ Ergänzt die gemeinsamen Modelle um die Imkerei.
{  // ↳ Beginn von Architecture
    sealed partial class Builder  // ↳ Dieselben Bausteine und Oberflächen wie Stall und Küche.
    {  // ↳ Beginn von Builder
        // Magazinbeute auf einem Holzbock: Boden mit Anflugbrett, Brutraum, Honigraum und ein Blechdeckel mit Stein.
        public void Hive()  // ↳ Baut das Modell für Spec.All["hive"] auf einer Meterzelle.
        {  // ↳ Beginn von Hive
            var paint=new Color("d6a23c");  // ↳ Honiggelber Anstrich des Brutraums.
            var light=new Color("e7c36a");  // ↳ Der Honigraum ist heller gestrichen, damit die Zargen lesbar bleiben.
            var seam=new Color("2a2019");  // ↳ Fugen, Griffmulden und das Flugloch sind dunkel.
            // Der Bock hebt die Beute 40 cm über das Gras. Seine vier Beine geben den Bodenschatten.
            foreach(int sx in new[]{-1,1})foreach(int sz in new[]{-1,1})  // ↳ Vier Ecken des Bocks.
                Box(sx*.22f,.19f,sz*.16f,.055f,.38f,.055f,Vary(old));  // ↳ Ein Kantholz je Ecke.
            foreach(int sz in new[]{-1,1})Box(0,.395f,sz*.16f,.6f,.05f,.065f,Vary(timber));  // ↳ Zwei Holme tragen die Beute quer.
            Box(0,.13f,0,.06f,.045f,.36f,Vary(old));  // ↳ Eine Strebe hält die Beine zusammen.
            Box(0,.444f,.012f,.48f,.048f,.44f,Vary(old));  // ↳ Gitterboden unter dem Brutraum.
            Box(0,.43f,.262f,.36f,.02f,.09f,Vary(oak));  // ↳ Anflugbrett vor dem Flugloch.
            Box(0,.588f,0,.47f,.24f,.4f,paint,Coat.Joinery);  // ↳ Brutraum mit Futtervorrat und Brut.
            Box(0,.483f,.2015f,.3f,.022f,.006f,seam);  // ↳ Flugloch unten an der Vorderseite.
            Box(0,.71f,0,.476f,.006f,.406f,seam);  // ↳ Fuge zwischen Brutraum und Honigraum.
            Box(0,.797f,0,.47f,.168f,.4f,light,Coat.Joinery);  // ↳ Honigraum, aus dem geerntet wird.
            foreach(int sx in new[]{-1,1}){  // ↳ Beide Seiten der Beute.
                Box(sx*.2365f,.62f,0,.006f,.034f,.13f,seam);  // ↳ Griffmulde am Brutraum.
                Box(sx*.2365f,.812f,0,.006f,.03f,.12f,seam);  // ↳ Griffmulde am Honigraum.
            }  // ↳ Ende der Seiten.
            Box(0,.915f,0,.52f,.068f,.45f,zinc,Coat.Iron);  // ↳ Blechdeckel mit Überstand gegen Regen.
            Box(.07f,.973f,-.05f,.17f,.048f,.12f,Vary(stone),Coat.Mineral);  // ↳ Ein Stein hält den Deckel bei Wind.
        }  // ↳ Ende von Hive
        // Honig im Sturzglas wie die Gläser der Küche, Wachs als flache Platte, Kerzen in einem Holzständer.
        // Alle stehen auf dem Tisch bei -0,106 m.
        void HiveGoods(string crop)  // ↳ Ware der Imkerei für die Auslage.
        {  // ↳ Beginn von HiveGoods
            const float floor=-.106f;  // ↳ Dieselbe Tischhöhe wie bei Eingemachtem.
            if(crop=="kerze"){  // ↳ Drei gezogene Stabkerzen nebeneinander.
                Box(0,floor+.012f,0,.17f,.024f,.06f,Vary(oak));  // ↳ Holzleiste mit drei Bohrungen.
                foreach(float x in new[]{-.055f,0f,.055f}){  // ↳ Gleicher Abstand wie die Dochte im Ziehrahmen.
                    Turn(new Vector3(x,floor+.024f,0),new Vector3(x,floor+.21f,0),.017f,.012f,new Color("e8c45f"),Coat.Lime,12);  // ↳ Nach oben schlanker gezogenes Bienenwachs.
                    Box(x,floor+.217f,0,.003f,.014f,.003f,new Color("2e2418"));  // ↳ Baumwolldocht.
                }  // ↳ Ende der Kerzen.
                return;  // ↳ Keine weiteren Teile.
            }  // ↳ Ende der Kerzen.
            if(crop=="wachs"){  // ↳ Eine Wachsplatte mit leicht hellerer Oberseite.
                Box(0,floor+.016f,0,.15f,.032f,.1f,new Color("d9ad3f"),Coat.Lime);  // ↳ Gegossene Platte aus Bienenwachs.
                Box(0,floor+.033f,0,.13f,.004f,.082f,new Color("f0cf62"),Coat.Lime);  // ↳ Glatte Oberseite der Form.
                return;  // ↳ Keine weiteren Teile.
            }  // ↳ Ende der Wachsplatte.
            var honey=new Color("d9951c");  // ↳ Goldbrauner Blütenhonig.
            var edge=new Color("bfd2c8");  // ↳ Glaskante wie bei den Küchengläsern.
            void Ring(float lo,float hi,float r,float end,Color c,Coat coat=Coat.Iron)  // ↳ Gedrehte Ringe aus dem gemeinsamen Profil.
                =>Turn(Y*lo,Y*hi,r,end,c,coat,16,false);  // ↳ Sechzehn Seiten wie das Einmachglas.
            Ring(floor,-.09f,.066f,.074f,edge);  // ↳ Glasboden.
            Ring(-.09f,.062f,.071f,.071f,honey,Coat.Lime);  // ↳ Honigfüllung.
            Ring(-.09f,.063f,.075f,.075f,edge,Coat.Glass);  // ↳ Glaswand.
            Ring(-.03f,.03f,.076f,.076f,new Color("f4e7c6"),Coat.Lime);  // ↳ Etikett des Hofs.
            Turn(Y*.063f,Y*.09f,.07f,.07f,brass,Coat.Iron,16);  // ↳ Goldener Schraubdeckel.
        }  // ↳ Ende von HiveGoods
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
