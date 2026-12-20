using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Offenstall der Weidetiere (BP-052.02) und die Waren Milch, Käse, Wolle und Garn am Marktstand.
// Meter, +Z ist die Seite mit dem Tor, der Ursprung liegt am Boden unter der Mitte der 5 × 4 m großen Fläche.
// Die Modellvariante zählt die Tiere: Schafe × 5 + Ziegen. So zeigt der Stall nach Kauf oder Abgabe die richtigen Tiere.
public static partial class Architecture  // ↳ Ergänzt die gemeinsamen Modelle um den Offenstall.
{  // ↳ Beginn von Architecture
    // Modellvariante eines Offenstalls aus seiner Tiergruppe. Höchstens vier Tiere, also 0 bis 24.
    internal static int FoldStock(Herd? h)=>h==null?0:Math.Min(4,h.Animals.Count(a=>a.Kind=="schaf"))*5+Math.Min(4,h.Animals.Count(a=>a.Kind=="ziege"));  // ↳ Schafe in Fünferschritten, Ziegen einzeln.

    sealed partial class Builder  // ↳ Dieselben Bausteine und Oberflächen wie Stall und Küche.
    {  // ↳ Beginn von Builder
        // Feste Plätze der Tiere: zwei unter dem Dach, zwei im Auslauf. Blickrichtung in Vierteldrehungen.
        static readonly (float X,float Z,int Turns)[] Stands=[(-1.25f,-1.05f,1),(.45f,-1.1f,3),(-.6f,.85f,0),(.95f,.45f,1)];  // ↳ Tor und Tränke bleiben frei.

        // Offenstall mit Pultdach, Raufe, Heuballen, Einstreu, Auslauf mit Zaun, Tränke und Misthaufen.
        public void Fold(int sheep,int goats)  // ↳ Baut das Modell für Spec.All["weidestall"].
        {  // ↳ Beginn von Fold
            var boards=new Color("7a5233");  // ↳ Dunkle Lärchenbretter der Rückwand.
            var straw=new Color("c9a85a");  // ↳ Einstreu aus Stroh.
            var hay=new Color("b9a55c");  // ↳ Wiesenheu ist grünlicher als Stroh.
            var roof=new Color("66706f");  // ↳ Wellblech in gedecktem Grau.
            Box(0,.012f,-1.1f,4.72f,.024f,1.68f,straw,Coat.Lime);  // ↳ Einstreu unter dem Dach.
            Box(0,.008f,.85f,4.72f,.016f,2.1f,new Color("6f6646"),Coat.Lime);  // ↳ Zertretener Boden im Auslauf.
            Box(0,.95f,-1.93f,4.84f,1.9f,.08f,boards,Coat.Timber);  // ↳ Geschlossene Rückwand gegen Wind.
            foreach(int side in new[]{-1,1}){  // ↳ Beide Seitenwände.
                Box(side*2.38f,.85f,-1.1f,.08f,1.7f,1.66f,Vary(boards),Coat.Timber);  // ↳ Seitenwand bis zur Dachkante.
                Box(side*2.38f,1.06f,-.25f,.13f,2.12f,.13f,Vary(old));  // ↳ Vorderer Eckpfosten.
                Box(side*.8f,1.06f,-.25f,.11f,2.12f,.11f,Vary(old));  // ↳ Innerer Pfosten unter der Traufe.
            }  // ↳ Ende der Seiten.
            // Das Pultdach fällt nach hinten ab und steht vorn 20 cm über.
            var back=new Vector3(0,1.78f,-2.08f);var front=new Vector3(0,2.18f,-.05f);  // ↳ Hinterkante und Vorderkante des Dachs.
            var slope=(front-back)*.5f;var normal=new Vector3(0,slope.Z,-slope.Y).Normalized();  // ↳ Halbe Dachtiefe und Flächennormale.
            Prism((front+back)*.5f+normal*.03f,X*2.62f,normal*.03f,slope,roof,Coat.Iron);  // ↳ Dachfläche aus Blech.
            Box(0,2.12f,-.25f,4.9f,.1f,.12f,Vary(timber));  // ↳ Traufbalken über den Pfosten.
            // Raufe an der Rückwand mit Heu dahinter.
            Box(-1.2f,1.04f,-1.72f,1.7f,.05f,.06f,Vary(old));  // ↳ Oberer Raufenbalken.
            Box(-1.2f,.52f,-1.72f,1.7f,.05f,.06f,Vary(old));  // ↳ Unterer Raufenbalken.
            for(int i=0;i<9;i++)Box(-1.96f+i*.19f,.78f,-1.72f,.03f,.5f,.03f,old);  // ↳ Stäbe der Raufe.
            Box(-1.2f,.82f,-1.83f,1.6f,.44f,.16f,hay,Coat.Lime);  // ↳ Heu in der Raufe.
            // Zwei Heuballen in der hinteren Ecke, darüber Schnüre.
            for(int i=0;i<2;i++){  // ↳ Zwei gestapelte Ballen.
                Box(1.62f,.21f+i*.4f,-1.5f,.92f,.4f,.5f,Vary(hay,.05f),Coat.Linen);  // ↳ Kleinballen.
                foreach(float x in new[]{1.38f,1.86f})Box(x,.21f+i*.4f,-1.5f,.02f,.41f,.51f,new Color("8b6a3c"),Coat.Linen);  // ↳ Bindegarn.
            }  // ↳ Ende der Ballen.
            // Auslauf: Zaun mit zwei Latten, Tor in der Mitte bleibt offen.
            var rail=new Color("8a6a48");  // ↳ Helles Zaunholz.
            foreach(var (x,z) in new[]{(-2.42f,.85f),(2.42f,.85f),(-2.42f,1.92f),(2.42f,1.92f),(-.58f,1.92f),(.58f,1.92f),(-1.5f,1.92f),(1.5f,1.92f)})  // ↳ Zaunpfosten.
                Box(x,.5f,z,.09f,1f,.09f,Vary(old));  // ↳ Ein Pfosten je Stelle.
            foreach(float y in new[]{.45f,.86f}){  // ↳ Untere und obere Latte.
                foreach(int side in new[]{-1,1}){  // ↳ Beide Seiten des Auslaufs.
                    Box(side*2.42f,y,.84f,.05f,.09f,2.18f,Vary(rail));  // ↳ Seitenlatte vom Dach bis vorn.
                    Box(side*1.5f,y,1.92f,1.84f,.09f,.05f,Vary(rail));  // ↳ Vorderlatte bis zum Tor.
                }  // ↳ Ende der Seiten.
            }  // ↳ Ende der Latten.
            // Tränke aus verzinktem Blech mit Wasser.
            Box(1.55f,.2f,1.2f,1f,.3f,.42f,zinc,Coat.Iron);  // ↳ Trogkörper.
            Box(1.55f,.34f,1.2f,.9f,.02f,.32f,new Color("5f8f9a"),Coat.Lime);  // ↳ Wasseroberfläche.
            // Misthaufen in der vorderen linken Ecke.
            Round(new(-1.78f,.13f,1.32f),.48f,.13f,new Color("5a4330"));  // ↳ Flacher brauner Haufen, der unten auf dem Boden aufliegt.
            Round(new(-1.62f,.24f,1.25f),.22f,.07f,straw);  // ↳ Frisches Stroh obenauf.
            // Tiere auf ihren Plätzen.
            for(int i=0;i<Math.Min(4,sheep+goats);i++){  // ↳ Erst die Schafe, dann die Ziegen.
                var (x,z,turns)=Stands[i];  // ↳ Platz und Blickrichtung.
                Face(x,z,turns);  // ↳ Lokales Maß des Tiers, der Kopf zeigt nach +X.
                if(i<sheep)Sheep();else Goat(i%2==0);  // ↳ Ziegen wechseln die Farbe.
            }  // ↳ Ende der Tiere.
            Face();  // ↳ Zurück auf das Maß des Stalls.
        }  // ↳ Ende von Fold

        // Ein Mutterschaf mit dunklem Kopf und dichtem Vlies. Kopf nach +X.
        void Sheep()  // ↳ Etwa 1 m lang und 80 cm hoch.
        {  // ↳ Beginn von Sheep
            var wool=new Color("e9e3d3");var face=new Color("2f2925");  // ↳ Helles Vlies, dunkles Gesicht und dunkle Beine.
            foreach(int sx in new[]{-1,1})foreach(int sz in new[]{-1,1})Box(sx*.21f,.17f,sz*.11f,.06f,.34f,.06f,face);  // ↳ Vier Beine.
            Round(new(-.14f,.5f,0),.25f,.22f,Vary(wool,.03f));  // ↳ Hinterteil.
            Round(new(.1f,.52f,0),.24f,.22f,Vary(wool,.03f));  // ↳ Brust.
            Round(new(-.02f,.58f,0),.22f,.19f,Tone(wool,1.03f));  // ↳ Rücken.
            Box(.38f,.66f,0,.2f,.17f,.15f,face);  // ↳ Kopf.
            foreach(int sz in new[]{-1,1})Box(.33f,.74f,sz*.1f,.05f,.03f,.09f,face);  // ↳ Ohren.
        }  // ↳ Ende von Sheep

        // Eine Milchziege mit Hörnern und Bart. Kopf nach +X.
        void Goat(bool white)  // ↳ Schlanker und höher als das Schaf.
        {  // ↳ Beginn von Goat
            var coat=white?new Color("e6e0d2"):new Color("b9875a");var dark=new Color("5b4330");  // ↳ Weißes oder rehbraunes Fell, dunkle Hufe und Hörner.
            foreach(int sx in new[]{-1,1})foreach(int sz in new[]{-1,1})Box(sx*.2f,.2f,sz*.09f,.05f,.4f,.05f,white?Tone(coat,.9f):dark);  // ↳ Vier Beine.
            Box(0,.56f,0,.62f,.28f,.28f,Vary(coat,.03f));  // ↳ Rumpf.
            Round(new(-.02f,.52f,0),.2f,.16f,coat);  // ↳ Bauch.
            Beam(new(.24f,.62f,0),new(.35f,.84f,0),.11f,.11f,coat);  // ↳ Hals.
            Box(.43f,.87f,0,.2f,.13f,.12f,coat);  // ↳ Kopf.
            Box(.54f,.84f,0,.08f,.08f,.09f,Tone(coat,.8f));  // ↳ Maul.
            foreach(int sz in new[]{-1,1})Beam(new(.4f,.93f,sz*.04f),new(.32f,1.05f,sz*.06f),.025f,.025f,dark);  // ↳ Zwei Hörner nach hinten.
            Box(.52f,.76f,0,.03f,.08f,.03f,dark);  // ↳ Bart.
            Box(-.33f,.68f,0,.06f,.1f,.04f,coat);  // ↳ Stummelschwanz.
        }  // ↳ Ende von Goat

        // Milchflasche, Frischkäse, Joghurtglas, Wollknäuel und Garnstrang für die Auslage. Der Tisch liegt bei -0,106 m.
        void FoldGoods(string crop)  // ↳ Ware der Weidetiere am Marktstand.
        {  // ↳ Beginn von FoldGoods
            const float floor=-.106f;  // ↳ Dieselbe Tischhöhe wie bei Eingemachtem.
            switch(crop){  // ↳ Je Ware eigene Form.
                case "milch":  // ↳ Glasflasche mit Bügelverschluss.
                    Turn(Y*floor,Y*(floor+.15f),.045f,.045f,new Color("f4f1e8"),Coat.Lime,14);  // ↳ Flaschenkörper mit Milch.
                    Turn(Y*(floor+.15f),Y*(floor+.2f),.045f,.02f,new Color("f4f1e8"),Coat.Lime,14,false);  // ↳ Schulter.
                    Turn(Y*(floor+.2f),Y*(floor+.22f),.021f,.021f,new Color("c0392b"),Coat.Iron,10);  // ↳ Roter Verschluss.
                    break;  // ↳ Fertig.
                case "kaese":  // ↳ Runder Frischkäse auf Papier.
                    Turn(Y*floor,Y*(floor+.008f),.08f,.08f,new Color("e8dcc0"),Coat.Linen,16);  // ↳ Papier.
                    Turn(Y*(floor+.008f),Y*(floor+.06f),.065f,.062f,new Color("f6f1e1"),Coat.Lime,16);  // ↳ Käselaib.
                    break;  // ↳ Fertig.
                case "joghurt":  // ↳ Weißes Joghurtglas mit taubenblauem Deckel.
                    Turn(Y*floor,Y*(floor+.09f),.04f,.04f,new Color("fbf8f0"),Coat.Lime,14);  // ↳ Glas mit Joghurt.
                    Turn(Y*(floor+.09f),Y*(floor+.104f),.043f,.043f,new Color("6f8796"),Coat.Iron,14);  // ↳ Deckel.
                    break;  // ↳ Fertig.
                case "wolle":  // ↳ Gewaschenes Vlies als lockerer Ballen.
                    Round(new(0,floor+.05f,0),.1f,.055f,new Color("ece6d6"));  // ↳ Unterer Teil.
                    Round(new(.03f,floor+.09f,-.01f),.07f,.04f,new Color("f2ede0"));  // ↳ Oberer Bausch.
                    break;  // ↳ Fertig.
                default:  // ↳ Garn als gedrehter Strang.
                    Turn(new(-.09f,floor+.035f,0),new(.09f,floor+.035f,0),.035f,.035f,new Color("8fa7b8"),Coat.Linen,12);  // ↳ Strang in Taubenblau.
                    Turn(new(-.02f,floor+.035f,0),new(.02f,floor+.035f,0),.039f,.039f,new Color("f2ede0"),Coat.Linen,12);  // ↳ Banderole.
                    break;  // ↳ Fertig.
            }  // ↳ Ende der Fallunterscheidung.
        }  // ↳ Ende von FoldGoods
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
