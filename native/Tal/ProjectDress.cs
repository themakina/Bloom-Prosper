using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Bauten der Dorfprojekte dem Tal zu.

// BP-088.05 · Bauten der Dorfprojekte im Bild. Nach der Einweihung stehen sie dauerhaft im Dorf: Markthütten mit
// Schindeldach an drei Plätzen der Marktstände, am Markttag mit Ware im Ladentisch, Blumenkübel und Hängekörbe an den
// Dorflaternen, eine Tränke mit Anbindepfosten am Gasthof, Lichterketten zwischen den Dorflaternen, Tisch, Bänke und
// Sonnenschirm vor dem Café und ein Wirtshausschild mit Laterne und Blumenkasten am Gasthof. Plätze und Laternenpaare
// liefert der Kern (Valley.ProjectProps, Valley.ProjectLights). Reine Darstellung: keine Treffer, keine Wege.
public static partial class Architecture  // ↳ Ergänzt die Modelle um die Bauten der Dorfprojekte.
{  // ↳ Beginn von Architecture
    static readonly Color[] Blooms=[new("e0567a"),new("f2c14e"),new("f7f3e8"),new("9b6ad6"),new("e8743b")];  // ↳ Blüten in Kübeln und Kästen.
    static readonly Color Shingle=new("6e4c36"),Foliage=new("4f7f3a"),TroughWater=new("4f7f8c"),Canopy=new("c8433b");  // ↳ Schindeln, Laub, Wasser und Schirmstoff.

    // Baut Holz, Blumen und Lichter der eingeweihten Vorhaben in Weltmetern. Strings: Aufhängepunkte an den
    // Laternenköpfen. Props: Art, Fußpunkt auf dem Gelände und Blickrichtung. Market: Die Markthütten zeigen Ware.
    // Daily: Nummer der Hütte, aus der Leon heute verkauft (BP-058.18), -1 ohne. Auch sie zeigt Ware.
    // Liefert das Netz der Bauten, das Netz der Lichter (oder null) und die Zahl der Lichter für Proben.
    internal static (ArrayMesh Dress,ArrayMesh? Lights,int Glows) VillageWorks(IReadOnlyList<(Vector3 From,Vector3 To)> strings,  // ↳ Netze der Bauten.
        IReadOnlyList<(string Kind,Vector3 At,int Degrees)> props,bool market,int daily=-1)  // ↳ Plätze, Markttag und Leons Hütte.
    {  // ↳ Beginn von VillageWorks
        var dress=new Builder(913);var lights=new Builder(914);  // ↳ Getrennte Netze für Holz und Lichter.
        foreach(var (from,to) in strings)dress.LightString(from,to,lights);  // ↳ Lichterketten zwischen den Laternen.
        int hut=0,tub=0;  // ↳ Zähler für wechselnde Farben.
        foreach(var (kind,at,degrees) in props){  // ↳ Jeder Platz.
            dress.Place(at,degrees);lights.Place(at,degrees);  // ↳ Fußpunkt und Drehung für beide Netze.
            if(kind=="huette"){dress.MarketHut(hut,market||hut==daily);hut++;}  // ↳ Markthütte, mit Ware am Markttag und in Leons Hütte.
            else if(kind=="kuebel")dress.LanternFlowers(tub++);  // ↳ Kübel und Hängekorb an der Laterne.
            else if(kind=="traenke")dress.Trough();  // ↳ Tränke mit Pfosten.
            else if(kind=="terrasse")dress.CafeTerrace();  // ↳ Tisch, Bänke und Schirm.
            else if(kind=="schild")dress.InnSign(lights);  // ↳ Schild mit Laterne.
        }  // ↳ Ende von Schleife über props
        return (dress.Finish(),lights.Glows>0?lights.Finish():null,lights.Glows);  // ↳ Lichter nur, wenn es welche gibt.
    }  // ↳ Ende von VillageWorks

    sealed partial class Builder  // ↳ Ergänzt den Baukasten um die Bauten der Dorfprojekte.
    {  // ↳ Beginn von Builder
        // Lichterkette: dünnes Kabel etwas unter den Laternenköpfen mit stärkerem Durchhang als die Girlanden der Feste,
        // warme Birnen etwa alle 40 Zentimeter. Sie leuchten nachts kräftig wie die Festlichter.
        public void LightString(Vector3 a,Vector3 b,Builder lights)  // ↳ Weltpunkte an den Laternenköpfen.
        {  // ↳ Beginn von LightString
            Place(Vector3.Zero,0);lights.Place(Vector3.Zero,0);  // ↳ Weltkoordinaten ohne Drehung.
            a-=Y*.14f;b-=Y*.14f;  // ↳ Unter den Girlanden, damit beide an Festtagen getrennt hängen.
            float length=a.DistanceTo(b),sag=Math.Max(.3f,length*.05f);  // ↳ Durchhang wächst mit der Spannweite.
            Vector3 At(float t)=>a.Lerp(b,t)-Y*(4*sag*t*(1-t));  // ↳ Punkt auf dem durchhängenden Kabel.
            int steps=Math.Max(8,(int)Math.Ceiling(length/.4f));  // ↳ Glieder des Kabels.
            for(int i=0;i<steps;i++)Beam(At((float)i/steps),At((i+1f)/steps),.012f,.012f,graphite,Coat.Iron);  // ↳ Schwarzes Kabel.
            int count=Math.Max(3,(int)(length/.4f));  // ↳ Birnen ohne die Enden.
            for(int i=1;i<count;i++){  // ↳ Jede Birne.
                var p=At((float)i/count);  // ↳ Aufhängepunkt.
                Beam(p,p-Y*.05f,.008f,.008f,graphite,Coat.Iron);  // ↳ Fassung.
                lights.Light(p-Y*.09f,.035f,.05f,FestBulb);  // ↳ Warme Birne.
            }  // ↳ Ende von Schleife über Birnen
        }  // ↳ Ende von LightString

        // Markthütte auf einem Meter: vier Pfosten, Pultdach aus Schindeln nach hinten geneigt, Ladentisch vorn und
        // halbhohe Rückwand. Vorn ist +Z, zum Weg. Am Markttag liegen Kisten mit Ware auf dem Tisch.
        public void MarketHut(int variant,bool market)  // ↳ Etwa 2,3 Meter hoch.
        {  // ↳ Beginn von MarketHut
            foreach(int s in new[]{-1,1}){  // ↳ Linke und rechte Seite.
                Box(s*.55f,1.14f,.4f,.08f,2.28f,.08f,old,Coat.Timber);  // ↳ Vorderer Pfosten.
                Box(s*.55f,.99f,-.4f,.08f,1.98f,.08f,old,Coat.Timber);  // ↳ Hinterer Pfosten.
                Beam(new(s*.55f,2.26f,.44f),new(s*.55f,1.96f,-.44f),.07f,.07f,timber,Coat.Timber);  // ↳ Sparren auf beiden Seiten.
            }  // ↳ Ende von Schleife über Seiten
            var top=Vary(Shingle,.06f);  // ↳ Holzton der Schindeln je Hütte.
            Panel(Coat.Tile,top,Y+Z*.3f,new(-.7f,2.34f,.62f),new(.7f,2.34f,.62f),new(.7f,1.98f,-.6f),new(-.7f,1.98f,-.6f));  // ↳ Schindeldach mit Überstand.
            Panel(Coat.Timber,Tone(top,.7f),-Y,new(-.7f,2.3f,.62f),new(.7f,2.3f,.62f),new(.7f,1.94f,-.6f),new(-.7f,1.94f,-.6f));  // ↳ Untersicht des Dachs.
            Box(0,2.32f,.62f,1.42f,.08f,.03f,old,Coat.Timber);  // ↳ Stirnbrett vorn.
            Box(0,.92f,.3f,1.16f,.06f,.34f,oak,Coat.Timber);  // ↳ Ladentisch.
            Box(0,.46f,.46f,1.16f,.86f,.03f,timber,Coat.Timber);  // ↳ Verkleidung unter dem Tisch.
            Box(0,.75f,-.42f,1.12f,1.3f,.03f,timber,Coat.Timber);  // ↳ Halbhohe Rückwand.
            if(!market)return;  // ↳ Außerhalb des Markts bleibt der Tisch leer.
            Color[] goods=[new("b8322c"),new("e07b24"),new("7fae4e"),new("c9a66b"),new("5b3a6b"),new("b08d57")];  // ↳ Äpfel, Möhren, Kohl, Zwiebeln, Pflaumen, Kartoffeln.
            for(int k=0;k<3;k++){  // ↳ Drei Kisten je Hütte.
                float x=-.36f+.36f*k;var c=goods[(variant*3+k)%goods.Length];  // ↳ Lage und Ware der Kiste.
                Box(x,1f,.3f,.3f,.1f,.26f,Tone(oak,.9f),Coat.Timber);  // ↳ Kiste.
                for(int j=0;j<4;j++)Round(new(x-.07f+.14f*(j%2),1.08f,.24f+.12f*(j/2)),.06f,.05f,Vary(c,.1f));  // ↳ Vier Stück Ware.
            }  // ↳ Ende von Schleife über Kisten
        }  // ↳ Ende von MarketHut

        // Blumenschmuck an einer Dorflaterne: Holzkübel neben dem Mast und ein Hängekorb an einem kurzen Arm. Die
        // Laterne steht in derselben Zelle, ihr Mast liegt bei LampOffset auf der lokalen X-Achse.
        public void LanternFlowers(int variant)  // ↳ Kübel und Korb auf der anderen Seite des Masts.
        {  // ↳ Beginn von LanternFlowers
            const float x=.25f;  // ↳ Mitte des Kübels gegenüber dem Mast.
            Turn(new(x,0,0),new(x,.36f,0),.16f,.19f,Tone(oak,.85f),Coat.Timber,10);  // ↳ Holzkübel, oben weiter.
            foreach(float y in new[]{.08f,.28f})Turn(new(x,y,0),new(x,y+.035f,0),.17f+y*.08f,.17f+y*.09f,iron,Coat.Iron,10,false);  // ↳ Zwei Eisenreifen.
            Round(new(x,.38f,0),.17f,.1f,Foliage);  // ↳ Laub im Kübel.
            for(int k=0;k<6;k++){float a=Mathf.Tau*k/6+variant;Round(new(x+Mathf.Cos(a)*.1f,.45f+.02f*(k%2),Mathf.Sin(a)*.1f),.045f,.04f,Blooms[(k+variant)%Blooms.Length]);}  // ↳ Sechs Blüten.
            var arm=new Vector3(LampOffset,1.95f,0);  // ↳ Ansatz des Arms am Mast.
            Beam(arm,arm+X*.32f,.025f,.025f,iron,Coat.Iron);  // ↳ Eisenarm.
            var hook=arm+X*.3f;  // ↳ Haken am Ende des Arms.
            Beam(hook,hook-Y*.22f,.008f,.008f,graphite,Coat.Iron);  // ↳ Kette.
            Turn(hook-Y*.38f,hook-Y*.22f,.06f,.14f,Tone(oak,.75f),Coat.Timber,10);  // ↳ Hängekorb.
            Round(hook-Y*.21f,.15f,.07f,Foliage);  // ↳ Laub im Korb.
            for(int k=0;k<5;k++){float a=Mathf.Tau*k/5+variant*.7f;Round(hook-Y*(.17f+.1f*(k%2))+new Vector3(Mathf.Cos(a)*.13f,0,Mathf.Sin(a)*.13f),.04f,.035f,Blooms[(k+variant+2)%Blooms.Length]);}  // ↳ Blüten, auch überhängend.
        }  // ↳ Ende von LanternFlowers

        // Tränke des Händlerplatzes: Holztrog mit Wasser auf zwei Böcken, daneben ein Anbindepfosten mit Ring. Längs
        // der lokalen X-Achse, also parallel zur Front des Gasthofs.
        public void Trough()  // ↳ Ein Meter lang.
        {  // ↳ Beginn von Trough
            foreach(float x in new[]{-.36f,.16f})Box(x-.1f,.14f,0,.08f,.28f,.42f,old,Coat.Timber);  // ↳ Zwei Böcke.
            Box(-.1f,.29f,0,.84f,.05f,.4f,oak,Coat.Timber);  // ↳ Boden des Trogs.
            foreach(int s in new[]{-1,1})Box(-.1f,.42f,s*.19f,.84f,.24f,.04f,oak,Coat.Timber);  // ↳ Längswände.
            foreach(int s in new[]{-1,1})Box(-.1f+s*.4f,.42f,0,.04f,.24f,.42f,oak,Coat.Timber);  // ↳ Stirnwände.
            Panel(Coat.Glass,TroughWater,Y,new(-.48f,.5f,-.16f),new(.28f,.5f,-.16f),new(.28f,.5f,.16f),new(-.48f,.5f,.16f));  // ↳ Wasserspiegel.
            Box(.42f,.55f,0,.1f,1.1f,.1f,old,Coat.Timber);  // ↳ Anbindepfosten.
            Round(new(.42f,1.13f,0),.07f,.05f,Tone(old,1.1f));  // ↳ Runder Kopf.
            Turn(new(.42f,.92f,.05f),new(.42f,.92f,.065f),.06f,.06f,iron,Coat.Iron,10,false);  // ↳ Eisenring.
        }  // ↳ Ende von Trough

        // Terrasse vor dem Café auf zwei Metern: langer Tisch, zwei Bänke, Sonnenschirm in der Mitte und ein kleiner
        // Blumentopf auf dem Tisch. Die Bänke stehen parallel zur Front.
        public void CafeTerrace()  // ↳ Zwei Zellen breit.
        {  // ↳ Beginn von CafeTerrace
            Box(0,.74f,0,1.4f,.05f,.62f,oak,Coat.Timber);  // ↳ Tischplatte.
            foreach(int sx in new[]{-1,1})foreach(int sz in new[]{-1,1})Box(sx*.62f,.36f,sz*.24f,.05f,.72f,.05f,old,Coat.Timber);  // ↳ Tischbeine.
            foreach(int s in new[]{-1,1}){  // ↳ Bank vorn und hinten.
                Box(0,.44f,s*.56f,1.36f,.05f,.26f,oak,Coat.Timber);  // ↳ Sitzbrett.
                foreach(int sx in new[]{-1,1})Box(sx*.58f,.21f,s*.56f,.05f,.42f,.2f,old,Coat.Timber);  // ↳ Bankfüße.
            }  // ↳ Ende von Schleife über Bänke
            Turn(new(0,0,0),new(0,2.2f,0),.025f,.025f,chalk,Coat.Lime,8);  // ↳ Schirmstange durch den Tisch.
            Turn(new(0,2.3f,0),new(0,1.92f,0),.03f,1.15f,Canopy,Coat.Canvas,12);  // ↳ Schirmdach.
            Round(new(0,2.32f,0),.04f,.04f,chalk);  // ↳ Knauf.
            Turn(new(.4f,.77f,0),new(.4f,.88f,0),.05f,.06f,new("b8653a"),Coat.Terracotta,8);  // ↳ Blumentopf.
            for(int k=0;k<4;k++)Round(new(.4f+.03f*(k%2-.5f),.93f,.03f*(k/2-.5f)),.035f,.03f,Blooms[k]);  // ↳ Blüten im Topf.
        }  // ↳ Ende von CafeTerrace

        // Schild der Gästezimmer an der Front des Gasthofs: Eisenarm mit Strebe, grüne Tafel mit Messingrahmen, eine
        // Laterne am Ende des Arms und ein Blumenkasten darunter. +Z zeigt von der Wand weg.
        public void InnSign(Builder lights)  // ↳ Arm in 2,7 Meter Höhe.
        {  // ↳ Beginn von InnSign
            Beam(new(0,2.7f,0),new(0,2.7f,.78f),.04f,.04f,iron,Coat.Iron);  // ↳ Waagerechter Arm.
            Beam(new(0,2.3f,0),new(0,2.7f,.5f),.03f,.03f,iron,Coat.Iron);  // ↳ Strebe zur Wand.
            Box(0,2.7f,.02f,.18f,.18f,.04f,iron,Coat.Iron);  // ↳ Wandplatte.
            foreach(float z in new[]{.24f,.68f})Beam(new(0,2.68f,z),new(0,2.52f,z),.01f,.01f,graphite,Coat.Iron);  // ↳ Zwei Ketten.
            Box(0,2.27f,.46f,.05f,.5f,.62f,brass,Coat.Iron);  // ↳ Messingrahmen.
            Box(0,2.27f,.46f,.07f,.42f,.54f,new("2f5d3a"),Coat.Joinery);  // ↳ Grüne Tafel.
            Box(0,2.27f,.46f,.08f,.06f,.32f,chalk,Coat.Joinery);  // ↳ Helles Band als Schrift auf beiden Seiten.
            Beam(new(0,2.7f,.78f),new(0,2.6f,.78f),.012f,.012f,graphite,Coat.Iron);  // ↳ Aufhängung der Laterne.
            lights.Light(new(0,2.5f,.78f),.06f,.08f,FestBulb);  // ↳ Laterne am Arm.
            Box(0,.98f,.14f,.9f,.18f,.22f,timber,Coat.Timber);  // ↳ Blumenkasten an der Wand.
            for(int k=0;k<7;k++)Round(new(-.36f+.12f*k,1.1f,.14f+.04f*(k%2-.5f)),.06f,.05f,k%2==0?Foliage:Blooms[k%Blooms.Length]);  // ↳ Laub und Blüten im Kasten.
        }  // ↳ Ende von InnSign
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture

public partial class WorldView  // ↳ Zeigt die Bauten der eingeweihten Dorfprojekte.
{  // ↳ Beginn von WorldView
    Node3D? works;  // ↳ Knoten der gezeigten Bauten.
    string worksKey="";  // ↳ Eingeweihte Vorhaben und Markttag der gezeigten Bauten.
    WayMap? worksMap;  // ↳ Wegenetz, auf dem die Plätze beruhen.
    int worksSlot=-1;  // ↳ Zuletzt geprüfte zehn Spielminuten.
    internal string WorksShown=>worksKey;  // ↳ Für Proben: Kennung der gezeigten Bauten oder leer.
    internal int WorksPieces{get;private set;}  // ↳ Für Proben: Lichterketten und Plätze im Bild.
    internal int WorksGlows{get;private set;}  // ↳ Für Proben: Birnen und Laternen im Bild.
    internal Node3D? WorksNode=>works;  // ↳ Für Proben: der Knoten selbst.

    // Prüft alle zehn Spielminuten und nach jedem Umbau des Wegenetzes, ob ein Vorhaben eingeweiht wurde oder der
    // Markt öffnet oder schließt, und baut die Bauten dann neu. Sonst kostet der Aufruf nur einen Vergleich.
    void ShowProjects(Valley v)  // ↳ Aufruf aus Display.
    {  // ↳ Beginn von ShowProjects
        int slot=v.F.Day*144+(int)(v.F.Minutes/10);  // ↳ Zehn-Minuten-Fenster des Spieltags.
        if(slot==worksSlot&&worksMap==v.Map)return;  // ↳ Nichts Neues.
        worksSlot=slot;  // ↳ Merkt das Fenster.
        string opened=string.Concat(Valley.ProjectCatalog.Select(p=>v.ProjectOpened(p.Key)?'1':'0'));  // ↳ Eingeweihte Vorhaben als Zeichenfolge.
        bool market=v.EventToday is {Key:"markttag"} e&&FestivalStage(e,v.F.Day,v.F.Minutes)==2;  // ↳ Marktzeit wie bei den Ständen.
        var leon=v.DailyStall is {Kind:"huette"} d?((int)Math.Floor(d.X),(int)Math.Floor(d.Z)):((int,int)?)null;  // ↳ Feld der Hütte, aus der Leon gerade verkauft (BP-058.18).
        string key=opened.Contains('1')?$"{opened}|{(market?1:0)}"+(leon is {} l?$"|{l.Item1},{l.Item2}":""):"";  // ↳ Kennung der Bauten, mit Leons Hütte.
        if(key==worksKey&&worksMap==v.Map)return;  // ↳ Gleiche Bauten auf gleichem Wegenetz.
        worksKey=key;worksMap=v.Map;  // ↳ Merkt Kennung und Wegenetz.
        works?.QueueFree();works=null;WorksPieces=0;WorksGlows=0;  // ↳ Alte Bauten verschwinden.
        if(key=="")return;  // ↳ Noch nichts eingeweiht.
        var strings=v.ProjectLights().Select(g=>(LanternTop(g.From),LanternTop(g.To))).ToArray();  // ↳ Aufhängepunkte der Lichterketten.
        var places=v.ProjectProps();  // ↳ Plätze aus dem Kern, einmal je Wechsel.
        var props=places.Select(p=>(p.Kind,OnGround(new((float)p.X,0,(float)p.Z)),p.Degrees)).ToArray();  // ↳ Plätze auf dem Gelände.
        if(strings.Length+props.Length==0)return;  // ↳ Nur der Angelsteg im Umland, nichts auf dem Hof.
        var huts=places.Where(p=>p.Kind=="huette").ToList();  // ↳ Hütten in der Folge des Bilds.
        int daily=leon is {} at?huts.FindIndex(p=>(int)Math.Floor(p.X)==at.Item1&&(int)Math.Floor(p.Z)==at.Item2):-1;  // ↳ Nummer von Leons Hütte, -1 ohne.
        var (dress,lights,glows)=Architecture.VillageWorks(strings,props,market,daily);  // ↳ Netze bauen.
        works=new Node3D{Name="Dorfprojekte"};AddChild(works);  // ↳ Eigener Knoten für Proben und Geometriebilanz.
        works.AddChild(new MeshInstance3D{Name="Bauten",Mesh=dress});  // ↳ Holz, Stoff und Blumen mit Schatten.
        if(lights!=null)works.AddChild(new MeshInstance3D{Name="Lichterketten",Mesh=lights,MaterialOverride=Architecture.FestGlow,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});  // ↳ Lichter ohne Schatten.
        WorksPieces=strings.Length+props.Length;WorksGlows=glows;  // ↳ Zahlen für Proben.
    }  // ↳ Ende von ShowProjects
}  // ↳ Ende von WorldView
