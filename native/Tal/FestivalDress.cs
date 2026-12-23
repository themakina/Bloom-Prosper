using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet den Festschmuck dem Tal zu.

// BP-088.01 · Festschmuck im Bild. Am Termintag hängen auf dem Dorfplatz Girlanden zwischen den Dorflaternen, Feste
// stellen ihr Mittelstück auf (Maibaum, Lampionmast, Erntekrone mit Kürbissen, Tanne mit Lichtern), der Markttag kleine
// Marktstände mit Markisen und der Wanderhändler seinen Planwagen vor den Gasthof. Stellplätze und Laternenpaare liefert
// der Kern (Valley.EventStage, Valley.EventGarlands). Der Schmuck ist reine Darstellung: keine Treffer, keine Wege. An
// Leons Arbeitstagen steht sein Marktstand allein am Dorfplatz (BP-058.18, Valley.DailyStall).
public static partial class Architecture  // ↳ Ergänzt die Modelle um den Festschmuck.
{  // ↳ Beginn von Architecture
    // Farben der Wimpel je Termin, Lampions des Sommerfests und das warme Licht der Lichterketten.
    static readonly Dictionary<string,Color[]> Pennants=new(){  // ↳ Wimpelfarben je Termin.
        ["fruehlingsfest"]=[new("f4d35e"),new("9bd17a"),new("f7f3e8"),new("f2a7b8"),new("8ec7e8")],  // ↳ Helle Frühlingsfarben.
        ["sommerfest"]=[new("d8433b"),new("f2c14e"),new("3d7cc9"),new("f7f3e8"),new("4caf6a")],  // ↳ Kräftige Sommerfarben.
        ["erntedankfest"]=[new("c8892c"),new("9e3b26"),new("e0b04a"),new("6b7d3a"),new("8b2f2f")],  // ↳ Herbstfarben.
        ["markttag"]=[new("2f6fb0"),new("f7f3e8")],  // ↳ Blau und Weiß des Markts.
    };  // ↳ Ende von Pennants
    static readonly Color[] Lampions=[new("e8743b"),new("d8433b"),new("f2c14e"),new("c94f8b")];  // ↳ Papierlampions.
    static readonly Color FestBulb=new("ffe2a8"),FestFir=new("2f5d3a"),FestStraw=new("d9b45a");  // ↳ Lichter, Tannengrün und Stroh.
    static ShaderMaterial? festGlow;  // ↳ Gemeinsamer Leuchtstoff der Lichter.
    // Lichter leuchten nachts kräftig und am Tag nur schwach. bp_light.w ist das Tageslicht aus Daylight.
    internal static ShaderMaterial FestGlow=>festGlow??=new ShaderMaterial{ResourceName="Festlichter",Shader=new Shader{Code="""
        shader_type spatial;
        render_mode diffuse_burley;
        global uniform vec4 bp_light;
        void fragment(){
            vec3 c=OUTPUT_IS_SRGB?COLOR.rgb:pow(max(COLOR.rgb,vec3(0.)),vec3(2.2));
            float night=1.-smoothstep(.04,.42,bp_light.w);
            ALBEDO=c*.82;
            ROUGHNESS=.42;
            EMISSION=c*(.2+1.35*night);
        }
        """}};  // ↳ Leuchtstoff mit Tag-und-Nacht-Wechsel.

    // Baut Stoff, Holz und Lichter eines Termins in Weltmetern. Garlands: Aufhängepunkte an den Laternenköpfen. Props:
    // Art, Fußpunkt auf dem Gelände und Blickrichtung. Liefert das Netz des Schmucks, das Netz der Lichter (oder null)
    // und die Zahl der Lichter für Proben. Ein großes Fest bringt dazu die Festtafel (BP-088.07).
    internal static (ArrayMesh Dress,ArrayMesh? Lights,int Glows) Festival(string key,IReadOnlyList<(Vector3 From,Vector3 To)> garlands,IReadOnlyList<(string Kind,Vector3 At,int Degrees)> props)  // ↳ Netze des Festschmucks.
    {  // ↳ Beginn von Festival
        var dress=new Builder(911);var lights=new Builder(912);  // ↳ Getrennte Netze für Stoff und Lichter.
        foreach(var (from,to) in garlands)dress.Garland(from,to,key,lights);  // ↳ Girlanden zwischen den Laternen.
        int stall=0;  // ↳ Zählt die Stände für wechselnde Farben.
        foreach(var (kind,at,degrees) in props){  // ↳ Jeder Stellplatz.
            dress.Place(at,degrees);lights.Place(at,degrees);  // ↳ Fußpunkt und Drehung für beide Netze.
            if(kind=="stand")dress.MarketStall(stall++);  // ↳ Marktstand.
            else if(kind=="wagen")dress.TraderWagon();  // ↳ Planwagen.
            else if(kind=="tafel")dress.FeastTable(key,lights);  // ↳ Festtafel eines großen Fests (BP-088.07).
            else if(kind=="mast"&&key=="erntedankfest")dress.HarvestCrown(Pennants[key]);  // ↳ Erntekrone mit Kürbissen.
            else if(kind=="mast"&&key=="lichtermarkt")dress.FirTree(lights);  // ↳ Tanne mit Lichtern.
            else if(kind=="mast"&&key=="sommerfest")dress.LampionMast(lights,Pennants[key]);  // ↳ Mast mit Lampions.
            else if(kind=="mast")dress.Maypole(Pennants.GetValueOrDefault(key)??Pennants["fruehlingsfest"]);  // ↳ Maibaum.
        }  // ↳ Ende von Schleife über props
        return (dress.Finish(),lights.Glows>0?lights.Finish():null,lights.Glows);  // ↳ Lichter nur, wenn es welche gibt.
    }  // ↳ Ende von Festival

    sealed partial class Builder  // ↳ Ergänzt den Baukasten um den Festschmuck.
    {  // ↳ Beginn von Builder
        internal int Glows;  // ↳ Zahl der Lichter und Lampions in diesem Netz.
        // Setzt Fußpunkt und Drehung wie bei Bauten: 0 Grad blickt nach +Z, die Drehung läuft im Uhrzeigersinn von oben.
        public void Place(Vector3 at,int degrees){origin=at;basis=new Basis(Y,-Mathf.DegToRad(degrees));}  // ↳ Wie WorldView für Bauten.
        void Light(Vector3 p,float r,float h,Color c){Round(p,r,h,c);Glows++;}  // ↳ Eine Lichtkugel im Leuchtnetz.

        // Girlande zwischen zwei Aufhängepunkten mit leichtem Durchhang. Wimpel hängen darunter, beim Sommerfest auch
        // Lampions, beim Lichtermarkt ist die Schnur Tannengrün mit warmen Lichtern.
        public void Garland(Vector3 a,Vector3 b,string key,Builder lights)  // ↳ Weltpunkte an den Laternenköpfen.
        {  // ↳ Beginn von Garland
            Place(Vector3.Zero,0);lights.Place(Vector3.Zero,0);  // ↳ Weltkoordinaten ohne Drehung.
            float length=a.DistanceTo(b),sag=Math.Max(.18f,length*.032f);  // ↳ Durchhang wächst mit der Spannweite.
            Vector3 At(float t)=>a.Lerp(b,t)-Y*(4*sag*t*(1-t));  // ↳ Punkt auf der durchhängenden Schnur.
            bool fir=key=="lichtermarkt";  // ↳ Tannengrün statt Wimpel.
            int steps=Math.Max(6,(int)Math.Ceiling(length/.45f));  // ↳ Glieder der Schnur.
            for(int i=0;i<steps;i++)Beam(At((float)i/steps),At((i+1f)/steps),fir?.08f:.014f,fir?.08f:.014f,fir?FestFir:graphite,fir?Coat.Canvas:Coat.Iron);  // ↳ Schnur oder Tannengirlande.
            var across=(b-a).Cross(Y).Normalized();  // ↳ Waagerechte Querrichtung für die Wimpelflächen.
            if(Pennants.TryGetValue(key,out var colours)){  // ↳ Wimpel, falls der Termin welche hat.
                int flags=Math.Max(2,(int)(length/.45f));  // ↳ Etwa alle 45 Zentimeter ein Wimpel.
                for(int i=1;i<flags;i++){  // ↳ Wimpel ohne die beiden Enden.
                    float t=(float)i/flags,half=.15f/length;  // ↳ Mitte und halbe Breite auf der Schnur.
                    Panel(Coat.Canvas,colours[i%colours.Length],across,At(t-half),At(t+half),At(t)-Y*.3f);  // ↳ Dreieckiger Wimpel, 30 Zentimeter lang.
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Bedingung Pennants
            if(key=="sommerfest"){  // ↳ Lampions zwischen den Wimpeln.
                int count=Math.Max(2,(int)(length/1.5f));  // ↳ Etwa alle anderthalb Meter.
                for(int i=1;i<count;i++){  // ↳ Lampions ohne die Enden.
                    var top=At((float)i/count);  // ↳ Aufhängepunkt.
                    Beam(top,top-Y*.17f,.008f,.008f,graphite,Coat.Iron);  // ↳ Kurzer Faden.
                    Turn(top-Y*.15f,top-Y*.19f,.055f,.055f,graphite,Coat.Iron,8);  // ↳ Deckel des Lampions.
                    lights.Light(top-Y*.34f,.15f,.17f,Lampions[i%Lampions.Length]);  // ↳ Leuchtender Papierlampion.
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Bedingung sommerfest
            if(fir){  // ↳ Lichterkette im Tannengrün.
                int count=Math.Max(2,(int)(length/.3f));  // ↳ Etwa alle 30 Zentimeter.
                for(int i=1;i<count;i++)lights.Light(At((float)i/count)-Y*.07f,.03f,.036f,FestBulb);  // ↳ Warmes Licht unter der Girlande.
            }  // ↳ Ende von Bedingung fir
        }  // ↳ Ende von Garland

        // Kranz aus Grün um den Mast, von vier Speichen gehalten.
        void Wreath(float y,float r,float thick,Color green)  // ↳ Höhe, Halbmesser und Stärke.
        {  // ↳ Beginn von Wreath
            const int n=18;  // ↳ Glieder des Kranzes.
            for(int k=0;k<n;k++){  // ↳ Rundum.
                float a0=Mathf.Tau*k/n,a1=Mathf.Tau*(k+1)/n;  // ↳ Winkel des Glieds.
                Turn(new(Mathf.Cos(a0)*r,y,Mathf.Sin(a0)*r),new(Mathf.Cos(a1)*r,y,Mathf.Sin(a1)*r),thick,thick,Vary(green,.12f),Coat.Canvas,6,false);  // ↳ Grünes Glied.
            }  // ↳ Ende von Zählschleife
            for(int k=0;k<4;k++){float a=Mathf.Tau*k/4;Beam(new(0,y,0),new(Mathf.Cos(a)*r,y,Mathf.Sin(a)*r),.02f,.02f,old,Coat.Timber);}  // ↳ Speichen zum Mast.
        }  // ↳ Ende von Wreath
        // Bänder hängen von einem Kranz schräg nach außen.
        void Ribbons(float y,float r,float drop,int count,Color[] colours)  // ↳ Höhe, Halbmesser, Länge und Zahl.
        {  // ↳ Beginn von Ribbons
            for(int k=0;k<count;k++){  // ↳ Jedes Band.
                float a=Mathf.Tau*(k+.5f)/count;  // ↳ Zwischen den Speichen.
                var dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));var side=new Vector3(-dir.Z,0,dir.X)*.03f;  // ↳ Richtung und halbe Breite.
                var p0=dir*r+Y*y;var p1=dir*(r+.14f)+Y*(y-drop*.5f);var p2=dir*(r+.22f)+Y*(y-drop);  // ↳ Oben, Mitte, Ende.
                var c=colours[k%colours.Length];  // ↳ Farbe des Bands.
                Panel(Coat.Canvas,c,dir,p0-side,p0+side,p1+side,p1-side);  // ↳ Oberer Teil.
                Panel(Coat.Canvas,c,dir,p1-side,p1+side,p2+side,p2-side);  // ↳ Unterer Teil.
            }  // ↳ Ende von Schleife über Bänder
        }  // ↳ Ende von Ribbons

        // Maibaum: weiß-grün gebänderter Stamm, Birkenkrone, zwei Kränze und Bänder in Frühlingsfarben.
        public void Maypole(Color[] colours)  // ↳ Etwa neuneinhalb Meter hoch.
        {  // ↳ Beginn von Maypole
            Box(0,.12f,0,.42f,.24f,.42f,old,Coat.Timber);  // ↳ Hölzerner Fuß im Beet.
            const int bands=14;const float top=8.2f;  // ↳ Bänder des Stamms und Höhe der Krone.
            for(int i=0;i<bands;i++){  // ↳ Abwechselnd weiß und grün.
                float lo=.24f+(top-.24f)*i/bands,hi=.24f+(top-.24f)*(i+1)/bands;  // ↳ Höhe des Abschnitts.
                Turn(new(0,lo,0),new(0,hi,0),Mathf.Lerp(.1f,.055f,(float)i/bands),Mathf.Lerp(.1f,.055f,(i+1f)/bands),i%2==0?chalk:new Color("3f7d4a"),Coat.Lime,10,i==bands-1);  // ↳ Gestrichener Abschnitt.
            }  // ↳ Ende von Zählschleife
            var leaf=new Color("6fa34a");  // ↳ Frisches Birkengrün.
            Turn(new(0,top-.2f,0),new(0,top+1.5f,0),.62f,.02f,leaf,Coat.Canvas,9);  // ↳ Birkenkrone.
            Turn(new(0,top+.4f,0),new(0,top+1.9f,0),.38f,.01f,Tone(leaf,1.12f),Coat.Canvas,7);  // ↳ Spitze der Krone.
            Wreath(6.1f,.78f,.075f,new("3e6b35"));Wreath(4.7f,.55f,.06f,new("4a7a3c"));  // ↳ Zwei Kränze.
            Ribbons(6.06f,.78f,2.4f,10,colours);  // ↳ Bänder vom oberen Kranz.
        }  // ↳ Ende von Maypole

        // Lampionmast des Sommerfests: weißer Mast mit Fahne und sechs Armen voller Lampions.
        public void LampionMast(Builder lights,Color[] colours)  // ↳ Etwa fünf Meter hoch.
        {  // ↳ Beginn von LampionMast
            Box(0,.12f,0,.36f,.24f,.36f,old,Coat.Timber);  // ↳ Hölzerner Fuß.
            Turn(new(0,.24f,0),new(0,5.2f,0),.075f,.05f,chalk,Coat.Lime,10);  // ↳ Weißer Mast.
            Turn(new(0,5.2f,0),new(0,5.34f,0),.07f,0,brass,Coat.Iron,10);  // ↳ Messingknauf.
            Panel(Coat.Canvas,colours[0],Z,new(.05f,5.12f,0),new(1f,4.98f,0),new(1f,4.56f,0),new(.05f,4.6f,0));  // ↳ Fahne.
            foreach(var (y,count,reach) in new[]{(3.9f,6,.9f),(3.1f,4,.62f)})  // ↳ Zwei Ringe mit Armen.
                for(int k=0;k<count;k++){  // ↳ Jeder Arm.
                    float a=Mathf.Tau*(k+(count==4?.5f:0))/count;var dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));  // ↳ Richtung des Arms.
                    var tip=Y*y+dir*reach+Y*.1f;  // ↳ Ende des Arms.
                    Beam(Y*y,tip,.03f,.03f,old,Coat.Timber);  // ↳ Holzarm.
                    Beam(tip,tip-Y*.18f,.008f,.008f,graphite,Coat.Iron);  // ↳ Faden.
                    lights.Light(tip-Y*.36f,.15f,.18f,Lampions[k%Lampions.Length]);  // ↳ Lampion.
                }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von LampionMast

        // Erntekrone auf einem Mast mit Bändern, davor Strohballen und Kürbisse.
        public void HarvestCrown(Color[] colours)  // ↳ Etwa fünfeinhalb Meter hoch.
        {  // ↳ Beginn von HarvestCrown
            Box(0,.12f,0,.36f,.24f,.36f,old,Coat.Timber);  // ↳ Hölzerner Fuß.
            Turn(new(0,.24f,0),new(0,4.45f,0),.07f,.05f,timber,Coat.Timber,10);  // ↳ Holzmast.
            const float y=4.4f,r=.46f,h=.78f;  // ↳ Fuß, Halbmesser und Höhe der Krone.
            Wreath(y,r,.05f,FestStraw);  // ↳ Strohring.
            for(int k=0;k<4;k++){  // ↳ Vier Bögen, über Kreuz.
                var dir=new Vector3(Mathf.Cos(Mathf.Pi*k/4),0,Mathf.Sin(Mathf.Pi*k/4));  // ↳ Ebene des Bogens.
                for(int i=0;i<10;i++){  // ↳ Glieder des Bogens.
                    float t0=Mathf.Pi*i/10,t1=Mathf.Pi*(i+1)/10;  // ↳ Winkel des Glieds.
                    Turn(dir*(r*Mathf.Cos(t0))+Y*(y+h*Mathf.Sin(t0)),dir*(r*Mathf.Cos(t1))+Y*(y+h*Mathf.Sin(t1)),.045f,.045f,Vary(FestStraw,.08f),Coat.Canvas,6,false);  // ↳ Geflochtenes Stroh.
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Schleife über Bögen
            Round(Y*(y+h+.04f),.1f,.1f,FestStraw);  // ↳ Knauf auf der Krone.
            Ribbons(y-.02f,r,.9f,8,colours);  // ↳ Bänder am Strohring.
            Box(0,.23f,.28f,.95f,.46f,.42f,new("d6b25e"),Coat.Canvas);  // ↳ Strohballen vorn.
            Round(new(-.24f,.6f,.28f),.2f,.16f,new("e07b24"));Round(new(.22f,.58f,.26f),.17f,.14f,new("d9661c"));  // ↳ Kürbisse auf dem Ballen.
            Round(new(.36f,.13f,-.3f),.2f,.15f,new("e88a2c"));Round(new(-.34f,.12f,-.28f),.16f,.12f,new("c9a227"));  // ↳ Kürbisse im Beet.
        }  // ↳ Ende von HarvestCrown

        // Tanne des Lichtermarkts aus gestaffelten Zweigkränzen, Lichter an jedem Kranz und ein Stern.
        public void FirTree(Builder lights)  // ↳ Etwa vier Meter hoch.
        {  // ↳ Beginn von FirTree
            Turn(Vector3.Zero,new(0,.7f,0),.1f,.08f,old,Coat.Timber,8);  // ↳ Stamm.
            const int tiers=7;const float bottom=.45f,height=3.4f,widest=.95f;  // ↳ Kränze, Fuß, Höhe und Breite.
            for(int i=0;i<tiers;i++){  // ↳ Von unten nach oben.
                float y=bottom+height*.86f*i/tiers,R=widest*(1-(float)i/(tiers+.6f));  // ↳ Höhe und Halbmesser des Kranzes.
                Turn(new(0,y,0),new(0,y+.75f,0),R,.04f,Tone(FestFir,.8f+.05f*i),Coat.Canvas,14);  // ↳ Zweigkranz.
                for(int k=0;k<7;k++){float a=Mathf.Tau*(k+.5f*(i%2))/7;lights.Light(new(Mathf.Cos(a)*R*.97f,y+.04f,Mathf.Sin(a)*R*.97f),.03f,.036f,FestBulb);}  // ↳ Lichter am Rand.
            }  // ↳ Ende von Zählschleife
            lights.Light(Y*(bottom+height+.15f),.11f,.11f,new("ffd36b"));  // ↳ Stern auf der Spitze.
        }  // ↳ Ende von FirTree

        // Kleiner Marktstand auf einem Meter: Tisch mit drei Kisten Ware, Pfosten und gestreifte Markise. Vorn ist +Z.
        public void MarketStall(int variant)  // ↳ Farbe wechselt von Stand zu Stand.
        {  // ↳ Beginn von MarketStall
            var cloth=(variant%3) switch{0=>new Color("c8433b"),1=>new Color("3a7a4f"),_=>new Color("2f6fb0")};  // ↳ Farbe der Markise.
            Box(0,.8f,.1f,1.16f,.05f,.58f,oak,Coat.Timber);  // ↳ Tischplatte.
            foreach(int sx in new[]{-1,1})foreach(int sz in new[]{-1,1})Box(sx*.52f,.39f,.1f+sz*.23f,.05f,.78f,.05f,old,Coat.Timber);  // ↳ Tischbeine.
            Color[] goods=[new("b8322c"),new("e07b24"),new("7fae4e"),new("c9a66b"),new("5b3a6b"),new("b08d57")];  // ↳ Äpfel, Möhren, Kohl, Zwiebeln, Pflaumen, Kartoffeln.
            for(int k=0;k<3;k++){  // ↳ Drei Kisten.
                float x=-.38f+.38f*k;var c=goods[(variant+k*2)%goods.Length];  // ↳ Lage und Ware der Kiste.
                Box(x,.89f,.12f,.33f,.13f,.3f,timber,Coat.Timber);  // ↳ Kiste.
                for(int j=0;j<6;j++)Round(new(x-.09f+.09f*(j%3),.99f,.05f+.13f*(j/3)),.055f,.05f,Vary(c,.1f));  // ↳ Ware in der Kiste.
            }  // ↳ Ende von Zählschleife
            foreach(int sx in new[]{-1,1}){Box(sx*.6f,1.17f,-.32f,.045f,2.34f,.045f,graphite,Coat.Iron);Box(sx*.6f,1.04f,.48f,.045f,2.08f,.045f,graphite,Coat.Iron);}  // ↳ Hintere hohe und vordere niedrige Pfosten.
            const int stripes=8;  // ↳ Streifen der Markise.
            for(int i=0;i<stripes;i++){  // ↳ Abwechselnd farbig und weiß.
                float x0=-.66f+1.32f*i/stripes,x1=-.66f+1.32f*(i+1)/stripes;var c=i%2==0?cloth:chalk;  // ↳ Breite und Farbe des Streifens.
                Panel(Coat.Canvas,c,Y,new(x0,2.36f,-.4f),new(x1,2.36f,-.4f),new(x1,2.08f,.6f),new(x0,2.08f,.6f));  // ↳ Schräges Dach.
                Panel(Coat.Canvas,c,Z,new(x0,2.08f,.6f),new(x1,2.08f,.6f),new(x1,1.92f,.61f),new(x0,1.92f,.61f));  // ↳ Volant vorn.
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von MarketStall

        // Planwagen des Wanderhändlers: Kasten auf vier Scheibenrädern, Plane über Spriegeln, vorn (+Z) aufgerollt mit
        // Verkaufsbrett, Ware im Wagen und auf dem Brett, Deichsel bei −X auf einem Bock.
        public void TraderWagon()  // ↳ Zwei Meter Wagen und ein Meter Deichsel.
        {  // ↳ Beginn von TraderWagon
            var hood=new Color("e9dfc6");  // ↳ Helles Leinen.
            foreach(float x in new[]{-.62f,.62f}){  // ↳ Vorder- und Hinterachse.
                float r=x<0?.33f:.37f;  // ↳ Vorn kleinere Räder.
                Beam(new(x,r,-.6f),new(x,r,.6f),.06f,.06f,old,Coat.Timber);  // ↳ Achse.
                foreach(int s in new[]{-1,1}){  // ↳ Beide Seiten.
                    Turn(new(x,r,s*.6f-.035f),new(x,r,s*.6f+.035f),r,r,old,Coat.Timber,16);  // ↳ Scheibenrad.
                    Turn(new(x,r,s*.6f-.05f),new(x,r,s*.6f+.05f),r*.25f,r*.25f,iron,Coat.Iron,8);  // ↳ Nabe.
                }  // ↳ Ende von Schleife über Seiten
            }  // ↳ Ende von Schleife über Achsen
            Box(0,.64f,0,1.9f,.06f,1f,oak,Coat.Timber);  // ↳ Boden.
            Box(0,.84f,-.48f,1.9f,.34f,.04f,oak,Coat.Timber);  // ↳ Rückwand.
            foreach(int s in new[]{-1,1})Box(s*.93f,.84f,0,.04f,.34f,1f,oak,Coat.Timber);  // ↳ Stirnwände.
            Box(0,.66f,.66f,1.5f,.04f,.32f,oak,Coat.Timber);  // ↳ Verkaufsbrett.
            foreach(int s in new[]{-1,1})Beam(new(s*.72f,1.5f,.46f),new(s*.72f,.68f,.8f),.012f,.012f,iron,Coat.Iron);  // ↳ Ketten des Bretts.
            const float cy=1.01f,cr=.5f;  // ↳ Mitte und Halbmesser der Spriegel.
            Vector3 Hoop(float x,float a,float grow=0)=>new(x,cy+(cr+grow)*Mathf.Sin(a),(cr+grow)*Mathf.Cos(a));  // ↳ Punkt auf dem Bogen.
            foreach(float x in new[]{-.9f,-.3f,.3f,.9f})for(int i=0;i<8;i++)  // ↳ Vier Spriegel.
                Turn(Hoop(x,Mathf.Pi*i/8),Hoop(x,Mathf.Pi*(i+1)/8),.018f,.018f,old,Coat.Timber,5,false);  // ↳ Glied des Spriegels.
            for(int i=0;i<12;i++){  // ↳ Plane in zwölf Bahnen.
                float a0=Mathf.Pi*i/12,a1=Mathf.Pi*(i+1)/12;var outward=new Vector3(0,Mathf.Sin((a0+a1)/2),Mathf.Cos((a0+a1)/2));  // ↳ Winkel und Außenseite.
                if(a1>Mathf.Pi/3+.001f)Panel(Coat.Canvas,hood,outward,Hoop(-.93f,a0,.01f),Hoop(.93f,a0,.01f),Hoop(.93f,a1,.01f),Hoop(-.93f,a1,.01f));  // ↳ Geschlossene Bahn.
                else foreach(int s in new[]{-1,1})Panel(Coat.Canvas,hood,outward,Hoop(s*.93f,a0,.01f),Hoop(s*.66f,a0,.01f),Hoop(s*.66f,a1,.01f),Hoop(s*.93f,a1,.01f));  // ↳ Vorn unten nur an den Enden.
                Panel(Coat.Canvas,Tone(hood,.95f),-X,new(-.93f,cy,0),Hoop(-.93f,a0),Hoop(-.93f,a1));  // ↳ Geschlossene Stirnseite über der Deichsel.
            }  // ↳ Ende von Schleife über Bahnen
            Turn(Hoop(-.66f,Mathf.Pi/3,.03f),Hoop(.66f,Mathf.Pi/3,.03f),.06f,.06f,Tone(hood,.92f),Coat.Canvas,8);  // ↳ Aufgerollte Plane.
            Round(new(-.55f,.88f,-.2f),.17f,.22f,new("c2a878"));Round(new(-.2f,.86f,-.25f),.16f,.2f,new("b89c6a"));  // ↳ Säcke.
            Box(.35f,.79f,-.15f,.4f,.24f,.32f,timber,Coat.Timber);Box(.66f,.77f,.12f,.3f,.2f,.28f,timber,Coat.Timber);  // ↳ Kisten.
            Color[] goods=[new("b8322c"),new("e07b24"),new("7fae4e")];  // ↳ Ware auf dem Brett.
            for(int k=0;k<3;k++)for(int j=0;j<4;j++)Round(new(-.45f+.4f*k+.08f*(j%2),.72f,.6f+.1f*(j/2)),.05f,.045f,Vary(goods[k],.1f));  // ↳ Je vier Stück.
            foreach(int s in new[]{-1,1})Beam(new(-.62f,.36f,s*.28f),new(-1.72f,.5f,s*.08f),.05f,.05f,old,Coat.Timber);  // ↳ Deichselarme.
            Beam(new(-1.6f,.49f,-.12f),new(-1.6f,.49f,.12f),.04f,.04f,old,Coat.Timber);  // ↳ Querholz.
            Box(-1.62f,.23f,0,.12f,.46f,.36f,old,Coat.Timber);  // ↳ Bock unter der Deichsel.
        }  // ↳ Ende von TraderWagon

        // BP-088.07 · Festtafel eines großen Fests, längs zur Front des Fachmarkts (lokales X): Platte auf zwei Böcken mit
        // hellem Tuch und einem Läufer in der ersten Farbe der Wimpel, Bänke auf beiden Seiten, je vier Gedecke, zwei
        // Krüge, Brot und eine Schale mit Ware der Jahreszeit. Beim Erntedankfest liegen Kürbisse an den Enden, beim
        // Lichtermarkt brennen dort zwei Kerzen im Leuchtnetz. Die Tafel ist 2,6 Meter lang, mit Bänken 1,7 Meter tief.
        public void FeastTable(string key,Builder lights)  // ↳ Mitte auf dem Gelände.
        {  // ↳ Beginn von FeastTable
            var linen=new Color("f3ede0");  // ↳ Helles Tischtuch.
            var runner=key=="lichtermarkt"?new Color("8b2f2f"):(Pennants.GetValueOrDefault(key)??Pennants["fruehlingsfest"])[0];  // ↳ Läufer in der ersten Festfarbe, beim Lichtermarkt dunkelrot.
            foreach(int sx in new[]{-1,1}){  // ↳ Zwei Böcke unter der Platte.
                foreach(int sz in new[]{-1,1})Beam(new(sx*1.05f,.74f,sz*.12f),new(sx*1.05f,0,sz*.34f),.05f,.05f,old,Coat.Timber);  // ↳ Gespreizte Beine des Bocks.
                Box(sx*1.05f,.72f,0,.06f,.05f,.62f,old,Coat.Timber);  // ↳ Querholz unter der Platte.
            }  // ↳ Ende von Schleife über Böcke
            Box(0,.765f,0,2.6f,.04f,.8f,oak,Coat.Timber);  // ↳ Tischplatte.
            Box(0,.791f,0,2.66f,.012f,.86f,linen,Coat.Canvas);  // ↳ Tuch auf der Platte.
            foreach(int sz in new[]{-1,1})Box(0,.71f,sz*.43f,2.66f,.16f,.012f,linen,Coat.Canvas);  // ↳ Herabhängendes Tuch an den Längsseiten.
            Box(0,.8f,0,2.3f,.006f,.24f,runner,Coat.Canvas);  // ↳ Läufer in der Mitte.
            foreach(int sz in new[]{-1,1}){  // ↳ Beide Längsseiten.
                Box(0,.44f,sz*.7f,2.4f,.05f,.28f,oak,Coat.Timber);  // ↳ Sitzbrett der Bank.
                foreach(int sx in new[]{-1,1})Box(sx*1f,.21f,sz*.7f,.06f,.42f,.24f,old,Coat.Timber);  // ↳ Wangen der Bank.
                for(int k=0;k<4;k++){  // ↳ Vier Gedecke je Seite.
                    float x=-.9f+.6f*k;  // ↳ Lage des Gedecks.
                    Turn(new(x,.797f,sz*.27f),new(x,.812f,sz*.27f),.11f,.12f,chalk,Coat.Stoneware,12);  // ↳ Teller.
                    Turn(new(x+.17f,.797f,sz*.2f),new(x+.17f,.9f,sz*.2f),.035f,.04f,new Color("dfe8e6"),Coat.Stoneware,8);  // ↳ Becher neben dem Teller.
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Schleife über Längsseiten
            foreach(float x in new[]{-.75f,.75f}){  // ↳ Zwei Krüge auf dem Läufer.
                Turn(new(x,.803f,0),new(x,.93f,0),.07f,.055f,stone,Coat.Stoneware,10);  // ↳ Bauch des Krugs.
                Turn(new(x,.93f,0),new(x,.99f,0),.045f,.05f,stone,Coat.Stoneware,10);  // ↳ Hals des Krugs.
            }  // ↳ Ende von Schleife über Krüge
            Round(new(-.3f,.85f,0),.14f,.06f,new Color("b98a4e"));Round(new(.05f,.85f,.02f),.12f,.055f,new Color("a8783f"));  // ↳ Zwei Brotlaibe.
            Turn(new(.38f,.803f,0),new(.38f,.86f,0),.12f,.16f,timber,Coat.Timber,12);  // ↳ Holzschale.
            Color[] fruit=key switch{  // ↳ Ware der Jahreszeit in der Schale.
                "sommerfest"=>[new("d8433b"),new("e8743b"),new("7fae4e")],  // ↳ Tomaten, Aprikosen, Gurken.
                "erntedankfest"=>[new("b8322c"),new("e0b04a"),new("5b3a6b")],  // ↳ Äpfel, Quitten, Pflaumen.
                "lichtermarkt"=>[new("c9a66b"),new("8b2f2f"),new("e0b04a")],  // ↳ Gebäck, Bete, Nüsse.
                _=>[new("d23f5a"),new("e8b4c2"),new("9bd17a")]};  // ↳ Erdbeeren, Radieschen, Salat.
            for(int j=0;j<7;j++){  // ↳ Sieben Stück, eins obenauf.
                float a=Mathf.Tau*j/6;var at=j==0?new Vector3(.38f,.9f,0):new Vector3(.38f+.07f*Mathf.Cos(a),.87f,.07f*Mathf.Sin(a));  // ↳ Ring um die Mitte der Schale.
                Round(at,.045f,.042f,Vary(fruit[j%3],.08f));  // ↳ Ein Stück Ware.
            }  // ↳ Ende von Zählschleife
            if(key=="erntedankfest"){Round(new(1.05f,.88f,.05f),.15f,.11f,new Color("e07b24"));Round(new(-1.05f,.87f,-.05f),.12f,.09f,new Color("d9661c"));}  // ↳ Kürbisse an den Enden.
            if(key=="lichtermarkt")foreach(float x in new[]{-1.05f,1.05f}){  // ↳ Zwei Kerzen an den Enden.
                Turn(new(x,.8f,0),new(x,.96f,0),.025f,.025f,chalk,Coat.Lime,8);  // ↳ Kerze.
                lights.Light(new(x,.985f,0),.012f,.022f,FestBulb);  // ↳ Flamme im Leuchtnetz.
            }  // ↳ Ende der Kerzen
        }  // ↳ Ende von FeastTable
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture

public partial class WorldView  // ↳ Zeigt den Festschmuck des heutigen Termins.
{  // ↳ Beginn von WorldView
    Node3D? festival;  // ↳ Knoten des gezeigten Schmucks.
    string festivalKey="";  // ↳ Termin und Stufe des gezeigten Schmucks.
    WayMap? festivalMap;  // ↳ Wegenetz, auf dem die Stellplätze beruhen.
    int festivalSlot=-1;  // ↳ Zuletzt geprüfte zehn Spielminuten.
    internal string FestivalShown=>festivalKey;  // ↳ Für Proben: Termin, erster Tag und Stufe oder leer.
    internal int FestivalPieces{get;private set;}  // ↳ Für Proben: Girlanden und Stellplätze im Bild.
    internal int FestivalGlows{get;private set;}  // ↳ Für Proben: Lichter und Lampions im Bild.
    internal Node3D? FestivalNode=>festival;  // ↳ Für Proben: der Knoten selbst.

    // Stufe des Schmucks: 0 nichts, 1 nur Girlanden (Markttag außerhalb der Marktzeit), 2 alles. Feste schmücken den ganzen
    // Tag. Marktstände stehen von einer Dreiviertelstunde vor bis eine Stunde nach dem Markt. Der Planwagen kommt eine
    // Dreiviertelstunde vor der Öffnung des ersten Tages, bleibt über Nacht und fährt eine Stunde nach Schluss des letzten Tages.
    internal static int FestivalStage(ValleyEventDate e,int day,double minutes)  // ↳ Uhrzeitfenster des Aufbaus.
    {  // ↳ Beginn von FestivalStage
        if(!e.Covers(day))return 0;  // ↳ Nur an den Termintagen.
        if(e.Spec.Fixed)return 2;  // ↳ Feste den ganzen Tag.
        bool first=day==e.Start,last=day==e.End;  // ↳ Erster und letzter Tag.
        bool open=(!first||minutes>=e.Spec.Open-45)&&(!last||minutes<e.Spec.Close+60);  // ↳ Aufbau steht.
        if(e.Spec.Place=="inn")return open?2:0;  // ↳ Der Wagen ist da oder nicht.
        return open?2:1;  // ↳ Girlanden bleiben den Markttag über.
    }  // ↳ Ende von FestivalStage

    // Prüft alle zehn Spielminuten und nach jedem Umbau des Wegenetzes, ob sich Termin, Stufe oder Stellplätze geändert
    // haben, und baut den Schmuck dann neu. Sonst kostet der Aufruf nur einen Vergleich.
    void ShowFestival(Valley v)  // ↳ Aufruf aus Display.
    {  // ↳ Beginn von ShowFestival
        int slot=v.F.Day*144+(int)(v.F.Minutes/10);  // ↳ Zehn-Minuten-Fenster des Spieltags.
        if(slot==festivalSlot&&festivalMap==v.Map)return;  // ↳ Nichts Neues.
        festivalSlot=slot;  // ↳ Merkt das Fenster.
        var e=v.EventToday;int stage=e==null?0:FestivalStage(e,v.F.Day,v.F.Minutes);  // ↳ Heutiger Termin und Stufe.
        string key=stage==0?"":$"{e!.Key}|{e.Start}|{stage}"+(e.Spec.Form is "gross" or "still"?"|"+e.Spec.Form:"");  // ↳ Kennung des Schmucks, mit der Form eines Fests, die das Bild ändert (BP-088.07).
        if(key==festivalKey&&festivalMap==v.Map)return;  // ↳ Gleicher Schmuck auf gleichem Wegenetz.
        festivalKey=key;festivalMap=v.Map;  // ↳ Merkt Kennung und Wegenetz.
        festival?.QueueFree();festival=null;FestivalPieces=0;FestivalGlows=0;  // ↳ Alter Schmuck verschwindet.
        if(e==null||stage==0)return;  // ↳ Heute kein Schmuck.
        var garlands=v.EventGarlands(e).Select(g=>(LanternTop(g.From),LanternTop(g.To))).ToArray();  // ↳ Aufhängepunkte.
        var props=(stage<2?[]:v.EventStage(e)).Select(p=>(p.Kind,OnGround(new((float)p.X,0,(float)p.Z)),p.Degrees)).ToArray();  // ↳ Stellplätze auf dem Gelände.
        if(garlands.Length+props.Length==0)return;  // ↳ Kein Platz gefunden.
        var (dress,lights,glows)=Architecture.Festival(e.Key,garlands,props);  // ↳ Netze bauen.
        festival=new Node3D{Name="Festschmuck"};AddChild(festival);  // ↳ Eigener Knoten für Proben und Geometriebilanz.
        festival.AddChild(new MeshInstance3D{Name="Schmuck",Mesh=dress});  // ↳ Stoff und Holz mit Schatten.
        if(lights!=null)festival.AddChild(new MeshInstance3D{Name="Festlichter",Mesh=lights,MaterialOverride=Architecture.FestGlow,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});  // ↳ Lichter ohne Schatten.
        FestivalPieces=garlands.Length+props.Length;FestivalGlows=glows;  // ↳ Zahlen für Proben.
    }  // ↳ Ende von ShowFestival
    // BP-058.18 · Leons Stand an seinen Arbeitstagen in einem eigenen Knoten neben dem Festschmuck. Feld und Blickrichtung
    // nennt der Kern (Valley.DailyStall), von einer halben Stunde vor dem Öffnen bis eine halbe Stunde nach dem Schließen.
    // Wie der Festschmuck reine Darstellung: keine Treffer, keine Wege, kein Spielstand.
    Node3D? dailyStall;  // ↳ Knoten des Stands oder null.
    string dailyKey="";  // ↳ Feld und Richtung des gezeigten Stands, leer ohne Stand.
    WayMap? dailyMap;  // ↳ Wegenetz, auf dem Feld und Höhe beruhen.
    int dailySlot=-1;  // ↳ Zuletzt geprüfte zehn Spielminuten.
    internal string DailyStallShown=>dailyKey;  // ↳ Für Proben: Art, Feld und Richtung oder leer.
    internal Node3D? DailyStallNode=>dailyStall;  // ↳ Für Proben: der Knoten selbst.
    // Prüft alle zehn Spielminuten und nach jedem Umbau des Wegenetzes, ob der Stand steht, und baut ihn dann neu.
    void ShowDailyStall(Valley v)  // ↳ Aufruf aus Display direkt nach dem Festschmuck.
    {  // ↳ Beginn von ShowDailyStall
        int slot=v.F.Day*144+(int)(v.F.Minutes/10);  // ↳ Zehn-Minuten-Fenster des Spieltags.
        if(slot==dailySlot&&dailyMap==v.Map)return;  // ↳ Nichts Neues.
        dailySlot=slot;  // ↳ Merkt das Fenster.
        var stall=v.DailyStall;  // ↳ Stand jetzt oder null.
        string key=stall is {} p?$"{p.Kind}|{p.X}|{p.Z}|{p.Degrees}":"";  // ↳ Kennung aus Art, Feld und Richtung. Die Art wechselt am Morgen der Einweihung der Markthütten (BP-088.05).
        if(key==dailyKey&&dailyMap==v.Map)return;  // ↳ Gleicher Stand auf gleichem Wegenetz.
        dailyKey=key;dailyMap=v.Map;  // ↳ Merkt Kennung und Wegenetz.
        dailyStall?.QueueFree();dailyStall=null;  // ↳ Alter Stand verschwindet.
        if(stall is not {} at||at.Kind=="huette")return;  // ↳ Heute oder jetzt kein Stand. Mit den Markthütten legt ShowProjects die Ware in Leons Hütte (BP-088.05).
        var (dress,_,_)=Architecture.Festival("",[],[("stand",OnGround(new((float)at.X,0,(float)at.Z)),at.Degrees)]);  // ↳ Derselbe Marktstand wie am Markttag.
        dailyStall=new Node3D{Name="Marktstand"};AddChild(dailyStall);  // ↳ Eigener Knoten für Proben und Geometriebilanz.
        dailyStall.AddChild(new MeshInstance3D{Name="Stand",Mesh=dress});  // ↳ Holz, Markise und Kisten mit Schatten.
    }  // ↳ Ende von ShowDailyStall
    // Aufhängepunkt einer Girlande: oben auf dem Kopf der Dorflaterne über ihrem Mast.
    Vector3 LanternTop(Site lamp)=>OnGround(Locate(lamp))+new Basis(Vector3.Up,-Mathf.DegToRad(lamp.Degrees))*new Vector3(Architecture.LampOffset,2.7f,0);  // ↳ Mastachse in Weltlage.
}  // ↳ Ende von WorldView
