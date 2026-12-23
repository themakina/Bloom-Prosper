using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Offenstall der Weidetiere (BP-052.02) und die Waren Milch, Käse, Wolle, Garn und Kuhmilch am Marktstand.
// Meter, +Z ist die Seite mit dem Tor, der Ursprung liegt am Boden unter der Mitte der 5 × 4 m großen Fläche.
// Die Modellvariante zählt die Tiere: Schafe × 5 + Ziegen + Rinder × 25, mit Weidetränke 75 mehr (BP-051.03).
// So zeigt der Stall nach Kauf, Abgabe oder Bau der Weidetränke die richtigen Tiere und den richtigen Trog.
public static partial class Architecture  // ↳ Ergänzt die gemeinsamen Modelle um den Offenstall.
{  // ↳ Beginn von Architecture
    internal const int FoldCow=25,FoldValve=75;  // ↳ Schritt je Rind und Aufschlag der Weidetränke in der Modellvariante.
    // Modellvariante eines Offenstalls aus seiner Tiergruppe. Höchstens vier Plätze: Schafe und Ziegen ergeben 0 bis 24, bis zu zwei
    // Rinder 25 oder 50 dazu, die Weidetränke 75. Ohne Rind und Weidetränke bleiben die bisherigen Werte 0 bis 24 gleich.
    internal static int FoldStock(Herd? h)=>h==null?0:Math.Min(4,h.Animals.Count(a=>a.Kind=="schaf"))*5+Math.Min(4,h.Animals.Count(a=>a.Kind=="ziege"))+  // ↳ Schafe in Fünferschritten, Ziegen einzeln.
        Math.Min(2,h.Animals.Count(a=>a.Kind=="rind"))*FoldCow+(h.Valve?FoldValve:0);  // ↳ Rinder in Fünfundzwanzigerschritten, die Weidetränke darüber.

    sealed partial class Builder  // ↳ Dieselben Bausteine und Oberflächen wie Stall und Küche.
    {  // ↳ Beginn von Builder
        // Feste Plätze der Tiere: zwei unter dem Dach, zwei im Auslauf. Blickrichtung in Vierteldrehungen.
        static readonly (float X,float Z,int Turns)[] Stands=[(-1.25f,-1.05f,1),(.45f,-1.1f,3),(-.6f,.85f,0),(.95f,.45f,1)];  // ↳ Tor und Tränke bleiben frei.

        // Offenstall mit Pultdach, Raufe, Heuballen, Einstreu, Auslauf mit Zaun, Tränke und Misthaufen.
        // Ein Rind belegt zwei Plätze: das erste steht unter dem Dach, das zweite im Auslauf (BP-051.03).
        public void Fold(int sheep,int goats,int cows=0,bool valve=false)  // ↳ Baut das Modell für Spec.All["weidestall"].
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
            if(!valve){  // ↳ Die kleine Tränke vorn rechts im Auslauf.
                Box(1.55f,.2f,1.2f,1f,.3f,.42f,zinc,Coat.Iron);  // ↳ Trogkörper.
                Box(1.55f,.34f,1.2f,.9f,.02f,.32f,new Color("5f8f9a"),Coat.Lime);  // ↳ Wasseroberfläche.
            }else{  // ↳ Die Weidetränke mit 120 l längs am rechten Zaun, damit das Rind im Auslauf Platz hat.
                Box(1.98f,.25f,1f,.5f,.4f,1.3f,zinc,Coat.Iron);  // ↳ Langer Trogkörper.
                Box(1.98f,.44f,1f,.42f,.02f,1.2f,new Color("5f8f9a"),Coat.Lime);  // ↳ Wasseroberfläche.
                Box(1.98f,.5f,.27f,.3f,.16f,.18f,Tone(zinc,.82f),Coat.Iron);  // ↳ Gehäuse des Schwimmerventils am hinteren Ende.
                Box(2.2f,.26f,.27f,.05f,.52f,.05f,new Color("3b3f3e"),Coat.Iron);  // ↳ Zuleitung vom Brunnen, die im Boden verschwindet.
            }  // ↳ Ende der Tränke.
            // Misthaufen in der vorderen linken Ecke.
            Round(new(-1.78f,.13f,1.32f),.48f,.13f,new Color("5a4330"));  // ↳ Flacher brauner Haufen, der unten auf dem Boden aufliegt.
            Round(new(-1.62f,.24f,1.25f),.22f,.07f,straw);  // ↳ Frisches Stroh obenauf.
            // Tiere auf ihren Plätzen. Rinder zuerst, jedes nimmt zwei Plätze, danach Schafe und Ziegen auf den übrigen.
            cows=Math.Clamp(cows,0,2);  // ↳ Höchstens zwei Rinder auf vier Plätzen.
            for(int c=0;c<cows;c++){  // ↳ Ein Rind je zwei Plätze.
                var (x,z,turns)=Herds[c];  // ↳ Unter dem Dach oder im Auslauf.
                Face(x,z,turns);  // ↳ Lokales Maß des Rinds, der Kopf zeigt nach +X.
                Cow(c==0);  // ↳ Das erste rotbunt, das zweite rot wie das Höhenvieh.
            }  // ↳ Ende der Rinder.
            for(int i=cows*2;i<Math.Min(4,cows*2+sheep+goats);i++){  // ↳ Erst die Schafe, dann die Ziegen.
                var (x,z,turns)=Stands[i];  // ↳ Platz und Blickrichtung.
                Face(x,z,turns);  // ↳ Lokales Maß des Tiers, der Kopf zeigt nach +X.
                if(i-cows*2<sheep)Sheep();else Goat(i%2==0);  // ↳ Ziegen wechseln die Farbe.
            }  // ↳ Ende der Tiere.
            Face();  // ↳ Zurück auf das Maß des Stalls.
        }  // ↳ Ende von Fold

        // Plätze der Rinder: eines unter dem Dach längs der Rückwand, eines im Auslauf mit dem Kopf zum Misthaufen.
        // Das erste nimmt die beiden Plätze unter dem Dach, das zweite die beiden im Auslauf.
        static readonly (float X,float Z,int Turns)[] Herds=[(-.5f,-1.02f,0),(-.05f,.95f,2)];  // ↳ Die Tränke rechts und das Tor bleiben frei.

        // Ein Rind mit kurzen Hörnern und Euter, etwa 2 m lang und 1,35 m hoch am Widerrist. Kopf nach +X.
        void Cow(bool pied)  // ↳ Rotbunt mit weißem Kopf oder einfarbig rot.
        {  // ↳ Beginn von Cow
            var coat=pied?new Color("a5532e"):new Color("8f3f22");var white=new Color("efe9dc");var dark=new Color("4a3527");  // ↳ Rotbraunes Fell, Weiß der Flecken, dunkle Klauen.
            foreach(int sx in new[]{-1,1})foreach(int sz in new[]{-1,1})Box(sx*.6f,.35f,sz*.16f,.11f,.7f,.11f,sx<0||!pied?coat:white);  // ↳ Vier Beine, die vorderen der Rotbunten weiß.
            foreach(int sx in new[]{-1,1})foreach(int sz in new[]{-1,1})Box(sx*.6f,.03f,sz*.16f,.13f,.06f,.13f,dark);  // ↳ Dunkle Klauen.
            Box(-.05f,.98f,0,1.5f,.62f,.56f,Vary(coat,.03f));  // ↳ Rumpf.
            foreach(float bx in new[]{-.4f,.2f})Round(new(bx,.8f,0),.27f,.2f,coat);  // ↳ Runder Bauch aus zwei Rundungen, schmaler als der Rumpf.
            if(pied){Box(-.3f,1.08f,.29f,.42f,.32f,.02f,white);Box(.25f,.95f,-.29f,.36f,.3f,.02f,white);}  // ↳ Zwei weiße Flecken an den Flanken.
            Round(new(-.38f,.62f,0),.14f,.1f,new Color("e8b4a8"));  // ↳ Euter zwischen den Hinterbeinen.
            Beam(new(.6f,1.05f,0),new(.86f,1.12f,0),.34f,.26f,coat);  // ↳ Kurzer, kräftiger Hals zwischen Rumpf und Kopf.
            Box(.98f,1.1f,0,.32f,.3f,.26f,pied?white:coat);  // ↳ Kopf, bei der Rotbunten weiß.
            Box(1.15f,1.02f,0,.12f,.16f,.2f,new Color("d9a99a"));  // ↳ Flotzmaul.
            foreach(int sz in new[]{-1,1}){  // ↳ Beide Seiten des Kopfs.
                Beam(new(.92f,1.26f,sz*.1f),new(.88f,1.34f,sz*.2f),.03f,.02f,new Color("efe6cf"));  // ↳ Kurzes helles Horn.
                Box(.88f,1.2f,sz*.17f,.06f,.06f,.1f,coat);  // ↳ Ohr.
            }  // ↳ Ende der Seiten.
            Beam(new(-.8f,1.18f,0),new(-.84f,.56f,0),.03f,.03f,coat);  // ↳ Schwanz.
            Round(new(-.84f,.52f,0),.05f,.06f,dark);  // ↳ Quaste.
        }  // ↳ Ende von Cow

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

        // Milchflasche, Frischkäse, Joghurtglas, Wollknäuel, Garnstrang und Milchkanne für die Auslage. Der Tisch liegt bei -0,106 m.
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
                case Pasture.CowMilk:  // ↳ Kleine Milchkanne aus Blech für die Kuhmilch (BP-051.03), sonst stünde hier ein Garnstrang.
                    Turn(Y*floor,Y*(floor+.12f),.048f,.048f,new Color("b7c0c4"),Coat.Iron,14);  // ↳ Kannenkörper.
                    Turn(Y*(floor+.12f),Y*(floor+.15f),.048f,.026f,new Color("b7c0c4"),Coat.Iron,14,false);  // ↳ Schulter.
                    Turn(Y*(floor+.15f),Y*(floor+.175f),.026f,.026f,new Color("a3adb2"),Coat.Iron,12);  // ↳ Hals.
                    Turn(Y*(floor+.175f),Y*(floor+.187f),.031f,.031f,new Color("8d979c"),Coat.Iron,12);  // ↳ Deckel.
                    break;  // ↳ Fertig.
                default:  // ↳ Garn als gedrehter Strang.
                    Turn(new(-.09f,floor+.035f,0),new(.09f,floor+.035f,0),.035f,.035f,new Color("8fa7b8"),Coat.Linen,12);  // ↳ Strang in Taubenblau.
                    Turn(new(-.02f,floor+.035f,0),new(.02f,floor+.035f,0),.039f,.039f,new Color("f2ede0"),Coat.Linen,12);  // ↳ Banderole.
                    break;  // ↳ Fertig.
            }  // ↳ Ende der Fallunterscheidung.
        }  // ↳ Ende von FoldGoods
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
