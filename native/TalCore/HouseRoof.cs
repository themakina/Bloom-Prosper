namespace Tal;  // ↳ Ordnet die Dachformen dem Tal zu.

// BP-021.33 · Dachformen und Dachneigung des Eigenheims. Die Form gilt für das ganze Haus. Im Spielstand stehen Form,
// Neigungsstufe und Richtung nur, wenn sie von der Vorgabe abweichen: Walmdach, mittlere Neigung, First automatisch.
// Gerechnet wird ein Höhenfeld auf einem Viertelmeterraster. Jeder Punkt steigt mit seinem Abstand in der Maximumnorm zum
// Rand des Grundrisses, das ergibt Grate unter 45° in der Draufsicht und Kehlen an Innenecken. Für Giebel verlängert die
// Rechnung den Grundriss hinter jeder Giebelseite um einen Streifen: Dort fällt das Dach nicht ab, und die Außenwand wächst
// bis unter die Deckung. Krüppelwalm, Mansarde und Bogen formen dieselben Abstände anders, das Pultdach ist eine schiefe
// Ebene, das Flachdach liegt ohne Überstand hinter einer Attika. Voranschlag, Regenschatten und 3D-Modell lesen dasselbe Feld.
// Mit Obergeschossen (BP-021.31) liegt das gewählte Dach auf dem obersten Geschoss mit Räumen, um dessen Boden angehoben (Base).
// Frei liegende Decken der Geschosse darunter tragen Flachdächer mit Attika (Terrace), HousePlan.Roofs führt alle zusammen.

/// <summary>Welche Richtung sich bei einer Dachform wählen lässt.</summary>
public enum RoofTurn{None,Ridge,High}  // ↳ Keine Wahl, Firstrichtung oder hohe Seite eines Pultdachs.

/// <summary>Eine Dachform mit drei Neigungsstufen und Preisfaktoren je Stufe.</summary>
public sealed record RoofForm(string Id,string Name,RoofTurn Turn,string[] Steps,float[] Pitch,decimal[] Factor,string Advice)  // ↳ Kennung, Anzeigename, Richtungswahl, Stufen, Steigungen und Faktoren.
{  // ↳ Beginn von RoofForm
    public bool Flat=>Steps.Length==0;  // ↳ Das Flachdach hat keine Neigungsstufen.
    public bool Gables=>Turn!=RoofTurn.None;  // ↳ Formen mit Richtungswahl tragen Giebelwände.
    public decimal Rate(int step)=>Factor[Flat?0:Math.Clamp(step,0,Factor.Length-1)];  // ↳ Preisfaktor der Stufe, beim Flachdach der einzige.
}  // ↳ Ende von RoofForm

/// <summary>Katalog der Dachformen mit Vorgaben, Richtungen und Preisen.</summary>
public static class RoofCatalog  // ↳ Eine Quelle für Kern, Werkzeug, Proben und Modell.
{  // ↳ Beginn von RoofCatalog
    static readonly string[] Degrees=["25°","32°","45°"];  // ↳ Stufen der üblichen Steildächer.
    static readonly float[] Even=[.466f,.62f,1f];  // ↳ tan 25°, die bisherige Steigung 0,62 (31,8°) und tan 45°.
    static readonly float[] Mansards=[.268f,.364f,.466f];  // ↳ Oberteil der Mansarde: tan 15°, 20° und 25°.
    public static readonly RoofForm[] Forms=[  // ↳ Acht Dachformen in der Reihenfolge der Auswahlliste.
        new("walm","Walmdach",RoofTurn.None,Degrees,Even,[.95m,1m,1.2m],"Alle Seiten geneigt, ohne Giebel."),  // ↳ Die bisherige Form, mittlere Stufe zum bisherigen Preis.
        new("sattel","Satteldach",RoofTurn.Ridge,Degrees,Even,[.9m,.95m,1.15m],"Zwei Dachflächen, Giebelwände an den Schmalseiten."),  // ↳ Giebel statt Walm, etwas günstiger in der Deckung.
        new("krueppelwalm","Krüppelwalmdach",RoofTurn.Ridge,Degrees,Even,[1m,1.05m,1.25m],"Giebelwände mit einem kleinen Walm an der Spitze."),  // ↳ Giebel, oben abgewalmt.
        new("mansard","Mansarddach",RoofTurn.Ridge,["15°","20°","25°"],Mansards,[1.3m,1.35m,1.4m],"Steiler Unterteil, flacher Oberteil, mit Giebelwänden."),  // ↳ Neigung gilt dem Oberteil.
        new("mansardwalm","Mansardwalmdach",RoofTurn.None,["15°","20°","25°"],Mansards,[1.35m,1.4m,1.45m],"Mansarde an allen Seiten, ohne Giebel."),  // ↳ Mansarde ringsum.
        new("bogen","Bogendach",RoofTurn.Ridge,["flach","mittel","hoch"],[.25f,.35f,.5f],[1.15m,1.2m,1.3m],"Gewölbte Dachfläche mit Bogengiebeln."),  // ↳ Stufen nennen den Stich des Bogens.
        new("pult","Pultdach",RoofTurn.High,["6°","10°","15°"],[.105f,.176f,.268f],[.85m,.9m,.95m],"Eine Fläche, die zur hohen Seite ansteigt."),  // ↳ Flache Neigungen, weil die Fläche über die ganze Tiefe steigt.
        new("flach","Flachdach",RoofTurn.None,[],[],[1m],"Flach hinter einer Attika, mit Kies, Gründach oder Dachbahn.")];  // ↳ Ohne Neigung und ohne Überstand.
    public const string Default="walm",FlatId="flach";public const int Middle=1;  // ↳ Vorgaben: Walmdach in mittlerer Neigung, dazu die Kennung des Flachdachs für Terrassen (BP-021.31).
    public static readonly string[] Ridges=["auto","ow","ns"],RidgeNames=["First automatisch","First Ost–West","First Nord–Süd"];  // ↳ Giebel an den Schmalseiten, an West und Ost oder an Nord und Süd.
    public static readonly string[] Highs=["s","w","n","o"],HighNames=["Hohe Seite Süd","Hohe Seite West","Hohe Seite Nord","Hohe Seite Ost"];  // ↳ Seite, zu der das Pultdach ansteigt.
    public const decimal GablePrice=4.6m;  // ↳ Je m² Giebelmauer mit Grundputz, wie 12 € je Meter Wand bei 2,60 m Höhe.
    public const float Eave=.5f,Crown=.15f,Cap=5.5f,Wall=2.6f,Parapet=.4f;  // ↳ Überstand, Traufe über der Mauerkrone, Abstand bis zur flachen Dachmitte, Wandhöhe und Attika über dem Flachdach.
    public static RoofForm? Find(string? id)=>Array.Find(Forms,f=>f.Id==id);  // ↳ Unbekannte Kennungen ergeben null.
    public static RoofForm Of(string? id)=>Find(id??Default)??Forms[0];  // ↳ Form mit Vorgabe für alte Spielstände.
    public static string[] Turns(RoofForm form)=>form.Turn switch{RoofTurn.Ridge=>Ridges,RoofTurn.High=>Highs,_=>[]};  // ↳ Kennungen der Richtungen, die erste ist die Vorgabe.
    public static string[] TurnNames(RoofForm form)=>form.Turn switch{RoofTurn.Ridge=>RidgeNames,RoofTurn.High=>HighNames,_=>[]};  // ↳ Anzeigenamen in derselben Reihenfolge.
}  // ↳ Ende von RoofCatalog

/// <summary>Höhenfeld eines Eigenheimdachs. Unveränderlich wie der Grundriss, aus dem es entsteht.</summary>
public sealed class HouseRoof  // ↳ Dachfläche, Giebel und Regenschutz eines Grundrisses.
{  // ↳ Beginn von HouseRoof
    const float Step=.25f;const int Margin=8,Strip=7;  // ↳ Rasterweite, Rand um den Grundriss und Länge der Giebelstreifen in Metern.
    readonly int x0,z0,nx,nz,wide,deep;  // ↳ Nordwestliche Ecke des Rasters in Hofmetern, Zahl der Punkte und Zahl der Meterzellen.
    readonly float[] rise=[],signed=[];  // ↳ Höhe über der Traufe und Abstand zum Grundriss je Rasterpunkt, innen positiv.
    readonly Dictionary<WallSide,float[]> gables=[];  // ↳ Höhe über der Traufe an fünf Punkten je Außenseite mit Giebel.
    readonly int lowX,lowZ,highX,highZ;  // ↳ Umgebendes Rechteck der Wohnfläche für das Pultdach.
    readonly string high="s";  // ↳ Hohe Seite des Pultdachs: s, w, n oder o.
    public RoofForm Form {get;}  // ↳ Gewählte Dachform.
    public float Pitch {get;}  // ↳ Steigung der gewählten Stufe, beim Flachdach 0.
    public float Overhang {get;}  // ↳ Überstand über die Außenwand, beim Flachdach keiner.
    public float Top {get;}  // ↳ Höchster Punkt des Dachs über der Traufe, beim Flachdach die Oberkante der Attika.
    public bool Empty=>rise.Length==0;  // ↳ Ohne Raum gibt es kein Dach.
    public IReadOnlyDictionary<WallSide,float[]> Gables=>gables;  // ↳ Außenseiten, über denen die Wand bis unter das Dach reicht.
    public decimal GableArea {get;}  // ↳ Summe aller Giebelflächen in m².
    public decimal GableAt(WallSide side)=>gables.TryGetValue(side,out var p)?Area(p):0;  // ↳ Giebelfläche über einer Außenseite in m².
    public static float EaveHeight=>RoofCatalog.Wall+RoofCatalog.Crown;  // ↳ Höhe der Traufe über dem eigenen Geschossboden.
    public float Base {get;}  // ↳ Höhe des Geschossbodens unter diesem Dach über dem Hausboden, im Erdgeschoss 0, je Geschoss 2,90 m (BP-021.31).

    public HouseRoof(HousePlan plan):this(plan.CellsOn(plan.TopLevel),plan.FacadeSides(plan.TopLevel),plan.RoofKind,plan.RoofStep,plan.RoofRidge,plan.TopLevel*HouseCatalog.Storey){}  // ↳ Dach über dem obersten Geschoss mit Räumen, beim einstöckigen Haus wie bisher über dem Erdgeschoss (BP-021.31).
    public static HouseRoof Terrace(IReadOnlyList<Cell> cells,float lift)=>new(cells,[],RoofCatalog.Of(RoofCatalog.FlatId),RoofCatalog.Middle,"",lift);  // ↳ Flachdach mit Attika über der frei liegenden Decke eines unteren Geschosses.
    HouseRoof(IReadOnlyList<Cell> cells,IEnumerable<WallSide> facade,RoofForm form,int step,string ridge,float lift)  // ↳ Rechnet das Feld einmal je Grundriss und Dachfläche.
    {  // ↳ Beginn des Konstruktors
        Form=form;Pitch=Form.Flat?0:Form.Pitch[Math.Clamp(step,0,Form.Pitch.Length-1)];Overhang=Form.Flat?0:RoofCatalog.Eave;Base=lift;  // ↳ Form, Steigung, Überstand und Geschossboden, auch bei einem ungültigen Spielstand ohne Fehler.
        if(Form.Turn==RoofTurn.High)high=ridge;  // ↳ Richtung des Pultdachs aus dem Grundriss.
        if(cells.Count==0)return;  // ↳ Leerer Entwurf ohne Dach.
        int ax=cells.Min(c=>c.X),az=cells.Min(c=>c.Z),width=cells.Max(c=>c.X)-ax+1,depth=cells.Max(c=>c.Z)-az+1;  // ↳ Umgebendes Rechteck der überdachten Fläche, beim Erdgeschoss gleich Anchor, Width und Depth.
        x0=ax-Margin;z0=az-Margin;wide=width+2*Margin;deep=depth+2*Margin;  // ↳ Grundriss mit acht Metern Rand.
        nx=wide*4+1;nz=deep*4+1;  // ↳ Viertelmeterpunkte bis zum Rand.
        lowX=ax;lowZ=az;highX=ax+width;highZ=az+depth;  // ↳ Wandlinien des umgebenden Rechtecks.
        var inside=new bool[wide,deep];foreach(var c in cells)inside[c.X-x0,c.Z-z0]=true;  // ↳ Wohnmeter ohne Suche im Satz.
        signed=Field(inside);  // ↳ Abstand zum wirklichen Rand für Walm, Überstand und Mauerwerk.
        var extended=Form.Gables&&Form.Turn==RoofTurn.Ridge?Field(Extend(inside,ridge)):signed;  // ↳ Mit Giebelstreifen verlängerter Grundriss.
        rise=new float[nx*nz];float top=0;  // ↳ Höhen und bisher höchster Punkt.
        for(int j=0;j<nz;j++)for(int i=0;i<nx;i++){  // ↳ Jeder Rasterpunkt.
            int k=j*nx+i;rise[k]=Shape(signed[k],extended[k],x0+i*Step,z0+j*Step);  // ↳ Höhe nach Dachform.
            if(signed[k]>=-Overhang)top=Math.Max(top,rise[k]);  // ↳ Nur gedeckte Punkte zählen für den First.
        }  // ↳ Ende der Rasterpunkte.
        Top=Form.Flat?RoofCatalog.Parapet:top;  // ↳ Höchster Punkt für Regenschatten und Modell.
        decimal area=0;  // ↳ Summe der Giebel.
        foreach(var side in facade){  // ↳ Jede Außenseite unter diesem Dach.
            var w=side.Wall;var profile=new float[5];bool any=false;  // ↳ Fünf Punkte vom Anfang bis zum Ende des Stücks.
            for(int u=0;u<5;u++){float r=Rise(w.AlongX?w.X+u*Step:w.X,w.AlongX?w.Z:w.Z+u*Step);profile[u]=Math.Max(0,r);any|=r>.005f;}  // ↳ Höhe der Deckung über der Wandlinie.
            if(!any)continue;  // ↳ Traufseiten tragen keinen Giebel.
            gables[side]=profile;area+=Area(profile);  // ↳ Merkt Verlauf und Fläche.
        }  // ↳ Ende der Außenseiten.
        GableArea=area;  // ↳ Gesamtfläche für Voranschlag und Proben.
    }  // ↳ Ende des Konstruktors

    // Höhe über der Traufe aus dem Abstand zum Rand (sF), dem Abstand im verlängerten Grundriss (sR) und der Lage.
    float Shape(float sF,float sR,float x,float z){  // ↳ Formel je Dachform.
        float t=Pitch;  // ↳ Steigung der Stufe.
        return Form.Id switch{  // ↳ Nach Kennung, damit neue Formen nur hinten anfügen.
            "walm"=>t*Math.Min(sF,RoofCatalog.Cap),  // ↳ Steigt ringsum bis zur flachen Mitte.
            "sattel"=>t*Math.Min(sR,RoofCatalog.Cap),  // ↳ Hinter den Giebeln geht der Grundriss weiter, dort fällt nichts ab.
            "krueppelwalm"=>Math.Min(t*Math.Min(sR,RoofCatalog.Cap),t*1.5f+1.6f*t*sF),  // ↳ Giebel bis zur Höhe nach 1,5 m Dachtiefe, darüber ein steiler Walm.
            "mansard"=>Mansard(sR,t),"mansardwalm"=>Mansard(sF,t),  // ↳ Mit oder ohne Giebel.
            "bogen"=>Vault(sR,t),  // ↳ Gewölbe mit Bogengiebeln.
            "pult"=>t*Lift(x,z),  // ↳ Schiefe Ebene von der niedrigen zur hohen Seite.
            _=>0};  // ↳ Flachdach auf Traufhöhe.
    }  // ↳ Ende von Shape
    static float Mansard(float s,float t)=>s<0?.9f*s:2.2f*Math.Min(s,1f)+t*Math.Clamp(s-1f,0,RoofCatalog.Cap-1f);  // ↳ Unterteil steigt auf einem Meter um 2,20 m, darüber die gewählte Neigung.
    static float Vault(float s,float t){float q=Math.Min(s,4f)/4f;return t*4f*(1-(1-q)*(1-q));}  // ↳ Parabelbogen, der nach vier Metern waagrecht ausläuft.
    float Lift(float x,float z)=>high switch{"w"=>highX-x,"n"=>highZ-z,"o"=>x-lowX,_=>z-lowZ};  // ↳ Abstand von der niedrigen Traufseite.

    // Vorzeichenbehafteter Abstand jedes Rasterpunkts zum Rand der Fläche in der Maximumnorm: innen positiv, außen negativ,
    // auf dem Rand null. Die Breitensuche über acht Nachbarn mit einer Viertelmeterstufe trifft die Maximumnorm genau, weil
    // alle Zellränder auf dem Raster liegen.
    float[] Field(bool[,] inside){  // ↳ Zwei Breitensuchen je Fläche.
        var dIn=new float[nx*nz];var dOut=new float[nx*nz];  // ↳ Abstand zur Fläche und zum Freien.
        var qIn=new Queue<int>();var qOut=new Queue<int>();  // ↳ Startpunkte beider Suchen.
        for(int j=0;j<nz;j++)for(int i=0;i<nx;i++){  // ↳ Jeder Punkt berührt bis zu vier Zellen.
            bool touchIn=false,touchOut=false;  // ↳ Grenzt der Punkt an Wohnfläche oder an Freies?
            for(int cx=(i%4==0?i/4-1:i/4);cx<=i/4;cx++)for(int cz=(j%4==0?j/4-1:j/4);cz<=j/4;cz++){  // ↳ Zellen, deren Rand den Punkt enthält.
                bool cell=cx>=0&&cz>=0&&cx<wide&&cz<deep&&inside[cx,cz];  // ↳ Außerhalb des Rasters ist alles frei.
                if(cell)touchIn=true;else touchOut=true;  // ↳ Beides auf dem Rand.
            }  // ↳ Ende der Zellen.
            int k=j*nx+i;dIn[k]=touchIn?0:float.MaxValue;dOut[k]=touchOut?0:float.MaxValue;  // ↳ Startwert der Suchen.
            if(touchIn)qIn.Enqueue(k);if(touchOut)qOut.Enqueue(k);  // ↳ Berührende Punkte sind Quellen.
        }  // ↳ Ende der Startpunkte.
        Spread(dIn,qIn);Spread(dOut,qOut);  // ↳ Abstände in Viertelmeterstufen.
        var s=new float[nx*nz];for(int k=0;k<s.Length;k++)s[k]=dOut[k]-dIn[k];  // ↳ Innen positiv, außen negativ.
        return s;  // ↳ Feld für die Dachformen.
    }  // ↳ Ende von Field
    void Spread(float[] d,Queue<int> queue){  // ↳ Breitensuche mit acht Nachbarn.
        while(queue.TryDequeue(out int k)){  // ↳ Nächster Punkt.
            int i=k%nx,j=k/nx;float next=d[k]+Step;  // ↳ Lage und Abstand der Nachbarn.
            for(int dj=-1;dj<=1;dj++)for(int di=-1;di<=1;di++){  // ↳ Acht Nachbarn und der Punkt selbst.
                int a=i+di,b=j+dj;if(a<0||b<0||a>=nx||b>=nz)continue;  // ↳ Nur innerhalb des Rasters.
                int n=b*nx+a;if(d[n]<=next)continue;d[n]=next;queue.Enqueue(n);  // ↳ Kürzerer Abstand gefunden.
            }  // ↳ Ende der Nachbarn.
        }  // ↳ Ende der Suche.
    }  // ↳ Ende von Spread

    // Giebelseiten: gerade Randstücke, deren beide Enden äußere Ecken sind (Stirnseiten eines Flügels). „ow“ nimmt die
    // Stirnseiten in Nord-Süd-Richtung (Giebel nach West und Ost), „ns“ die in West-Ost-Richtung, „auto“ jede Stirnseite,
    // die kürzer ist als beide anschließenden Seiten, bei gleicher Länge die nach West und Ost. Hinter jeder Giebelseite
    // wird die Fläche um bis zu sieben Meter verlängert, aber nur über freie Zellen.
    bool[,] Extend(bool[,] inside,string ridge){  // ↳ Grundriss mit Giebelstreifen.
        var runs=Runs(inside);var grown=(bool[,])inside.Clone();  // ↳ Randstücke und Kopie der Fläche.
        foreach(var r in runs){  // ↳ Jedes gerade Randstück.
            if(!r.Cap)continue;  // ↳ Nur Stirnseiten können Giebel tragen.
            bool gable=ridge switch{"ow"=>!r.AlongX,"ns"=>r.AlongX,_=>Shorter(r,runs)};  // ↳ Wahl nach Firstrichtung.
            if(!gable)continue;  // ↳ Traufseite.
            for(int u=r.From;u<r.To;u++)for(int d=1;d<=Strip;d++){  // ↳ Zellen hinter dem Randstück, nach außen.
                int cx=r.AlongX?u:r.Line+(r.Out<0?-d:d-1),cz=r.AlongX?r.Line+(r.Out<0?-d:d-1):u;  // ↳ Außen liegt jenseits der Linie.
                if(cx<0||cz<0||cx>=wide||cz>=deep||inside[cx,cz])break;  // ↳ Endet am Rand des Rasters oder an Wohnfläche.
                grown[cx,cz]=true;  // ↳ Zelle gehört zum verlängerten Grundriss.
            }  // ↳ Ende des Streifens.
        }  // ↳ Ende der Randstücke.
        return grown;  // ↳ Verlängerte Fläche.
    }  // ↳ Ende von Extend
    static bool Shorter(Run r,List<Run> runs){  // ↳ Ist die Stirnseite kürzer als ihre Nachbarseiten?
        int len=r.To-r.From,next=int.MaxValue;  // ↳ Eigene Länge und kürzeste Nachbarseite.
        foreach(var o in runs)if(o.AlongX!=r.AlongX&&o.Touches(r))next=Math.Min(next,o.To-o.From);  // ↳ Quer liegende Randstücke an den Enden.
        return len<next||len==next&&!r.AlongX;  // ↳ Bei Gleichstand trägt die West- oder Ostseite den Giebel.
    }  // ↳ Ende von Shorter

    // Ein gerades Randstück auf der Linie Line zwischen From und To in Meterzellen. Out ist −1, wenn das Freie auf der
    // kleineren Seite der Linie liegt (Westen oder Norden), sonst +1. Cap heißt: beide Enden sind äußere Ecken.
    readonly record struct Run(bool AlongX,int Line,int From,int To,int Out,bool Cap)  // ↳ Randstück mit Lage, Ausdehnung und Art.
    {  // ↳ Beginn von Run
        (int,int)[] Ends=>AlongX?[(From,Line),(To,Line)]:[(Line,From),(Line,To)];  // ↳ Beide Endecken in Meterzellen, x vor z.
        public bool Touches(Run o)=>Ends.Any(o.Ends.Contains);  // ↳ Zwei Stücke grenzen aneinander, wenn sie eine Ecke teilen.
    }  // ↳ Ende von Run
    List<Run> Runs(bool[,] inside){  // ↳ Zerlegt den Rand in gerade Stücke.
        bool In(int x,int z)=>x>=0&&z>=0&&x<wide&&z<deep&&inside[x,z];  // ↳ Wohnzelle oder frei.
        var runs=new List<Run>();  // ↳ Gefundene Stücke.
        for(int line=0;line<=deep;line++)for(int x=0;x<wide;){  // ↳ Waagerechte Kanten zwischen den Zeilen line−1 und line.
            int side=In(x,line-1)==In(x,line)?0:In(x,line)?-1:1;if(side==0){x++;continue;}  // ↳ Rand mit dem Freien im Norden (−1) oder Süden (+1).
            int from=x;while(x<wide&&(In(x,line-1)==In(x,line)?0:In(x,line)?-1:1)==side)x++;  // ↳ So weit die Kante gleich bleibt.
            int inner=side<0?line:line-1,outer=side<0?line-1:line;  // ↳ Zeile der Wohnfläche und Zeile davor.
            bool cap=!In(from-1,inner)&&!In(from-1,outer)&&!In(x,inner)&&!In(x,outer);  // ↳ An beiden Enden endet die Wohnfläche ohne Anbau.
            runs.Add(new(true,line,from,x,side,cap));  // ↳ Stück entlang der x-Achse.
        }  // ↳ Ende der waagerechten Kanten.
        for(int line=0;line<=wide;line++)for(int z=0;z<deep;){  // ↳ Senkrechte Kanten zwischen den Spalten line−1 und line.
            int side=In(line-1,z)==In(line,z)?0:In(line,z)?-1:1;if(side==0){z++;continue;}  // ↳ Rand mit dem Freien im Westen (−1) oder Osten (+1).
            int from=z;while(z<deep&&(In(line-1,z)==In(line,z)?0:In(line,z)?-1:1)==side)z++;  // ↳ So weit die Kante gleich bleibt.
            int inner=side<0?line:line-1,outer=side<0?line-1:line;  // ↳ Spalte der Wohnfläche und Spalte davor.
            bool cap=!In(inner,from-1)&&!In(outer,from-1)&&!In(inner,z)&&!In(outer,z);  // ↳ An beiden Enden endet die Wohnfläche ohne Anbau.
            runs.Add(new(false,line,from,z,side,cap));  // ↳ Stück entlang der z-Achse.
        }  // ↳ Ende der senkrechten Kanten.
        return runs;  // ↳ Alle Randstücke.
    }  // ↳ Ende von Runs

    static decimal Area(float[] p){  // ↳ Fläche unter einem Verlauf aus fünf Punkten je Meter.
        double sum=0;for(int u=0;u<4;u++)sum+=(p[u]+p[u+1])*.5*Step;  // ↳ Trapeze von je einem Viertelmeter.
        return decimal.Round(Bloom.Decimals.From(sum),2);  // ↳ Auf ganze Quadratzentimeter über die gemeinsame Umrechnung, auf jeder .NET-Version gleich.
    }  // ↳ Ende von Area

    float Sample(float[] field,float x,float z){  // ↳ Bilinear zwischen den Rasterpunkten, auf den Punkten genau.
        float fx=Math.Clamp((x-x0)/Step,0,nx-1),fz=Math.Clamp((z-z0)/Step,0,nz-1);  // ↳ Lage im Raster, am Rand festgehalten.
        int i=Math.Min((int)fx,nx-2),j=Math.Min((int)fz,nz-2);float u=fx-i,v=fz-j;  // ↳ Linke obere Ecke der Masche und Anteile.
        float a=field[j*nx+i],b=field[j*nx+i+1],c=field[(j+1)*nx+i],d=field[(j+1)*nx+i+1];  // ↳ Vier Ecken der Masche.
        return (a*(1-u)+b*u)*(1-v)+(c*(1-u)+d*u)*v;  // ↳ Mischung nach Lage.
    }  // ↳ Ende von Sample
    public float Rise(float x,float z)=>Empty?0:Sample(rise,x,z);  // ↳ Höhe der Deckung über der Traufe an einem Hofpunkt.
    public float Signed(float x,float z)=>Empty?-1e9f:Sample(signed,x,z);  // ↳ Abstand zum Rand der Wohnfläche, innen positiv.
    public bool Covers(float x,float z)=>!Empty&&Signed(x,z)>=-Overhang-.001f;  // ↳ Liegt der Punkt unter dem Dach samt Überstand?
    public float Height(float x,float z)=>Base+EaveHeight+Rise(x,z);  // ↳ Höhe der Deckung über dem Hausboden, über einem Obergeschoss um dessen Boden höher.
    float Body(float x,float z)=>Height(x,z)+(Form.Flat?RoofCatalog.Parapet:0);  // ↳ Oberkante des Hauskörpers, beim Flachdach mit der Attika, deren Mulde keinen Regen durchlässt.

    // Hält das Dach oder das Haus einen Regentropfen auf dem Weg zum Hofpunkt (x,z) in y Metern über dem Hausboden ab?
    // Rückwärts in der Zeit läuft die Bahn in Richtung (ux,uz) und steigt je Meter waagrecht um rise Meter, unendlich bei
    // senkrechtem Regen. Abgefangen wird der Tropfen, wenn die Bahn die Dachhaut kreuzt oder unter dem Dach in den Hauskörper
    // gerät. Unter dem Überstand hindurch erreicht er den Punkt, wie bei RoofShape.Blocks.
    public bool Blocks(float x,float z,float y,float ux,float uz,float rise)  // ↳ Rechnet in Hofmetern.
    {  // ↳ Beginn von Blocks
        if(Empty)return false;  // ↳ Ohne Dach kein Schutz.
        float top=Base+EaveHeight+Top;if(y>=top)return false;  // ↳ Über dem höchsten Punkt hält nichts ab, über einem Obergeschoss samt dessen Boden.
        if(!float.IsFinite(rise))return Covers(x,z)&&y<Body(x,z);  // ↳ Senkrechter Regen: geschützt ist nur, was unter dem Dach liegt.
        float a=0,b=(top-y)/rise;bool wasCovered=false,wasUnder=false;  // ↳ Weiter als bis zur Firsthöhe zählt die Bahn nicht.
        if(!Clip(x,ux,lowX-Overhang,highX+Overhang,ref a,ref b)||!Clip(z,uz,lowZ-Overhang,highZ+Overhang,ref a,ref b))return false;  // ↳ Die Bahn führt nie über das Haus.
        for(float s=a;s<=b+.1f;s+=.1f){  // ↳ Schritte von zehn Zentimetern über dem Haus.
            float px=x+ux*s,pz=z+uz*s,py=y+rise*s;  // ↳ Punkt der Bahn.
            if(Signed(px,pz)>0&&py<Body(px,pz))return true;  // ↳ In Wand, Giebel oder Dachraum.
            bool covered=Covers(px,pz),under=covered&&py<Body(px,pz);  // ↳ Unter oder über der Dachhaut.
            if(covered&&wasCovered&&under!=wasUnder)return true;  // ↳ Die Bahn kreuzt die Dachhaut.
            wasCovered=covered;wasUnder=under;  // ↳ Merkt den Zustand für den nächsten Schritt.
        }  // ↳ Ende der Bahn.
        return false;  // ↳ Der Tropfen kommt an.
    }  // ↳ Ende von Blocks
    // Schränkt den Bahnabschnitt [a,b] auf lo ≤ c+u·s ≤ hi ein. Ohne Überlappung false.
    static bool Clip(float c,float u,float lo,float hi,ref float a,ref float b){  // ↳ Eine Achse des umgebenden Rechtecks.
        if(Math.Abs(u)<1e-6f)return c>=lo&&c<=hi&&a<=b;  // ↳ Parallel zur Achse: ganz drin oder ganz draußen.
        float s1=(lo-c)/u,s2=(hi-c)/u;a=Math.Max(a,Math.Min(s1,s2));b=Math.Min(b,Math.Max(s1,s2));  // ↳ Schnittmenge mit dem bisherigen Abschnitt.
        return a<=b;  // ↳ Der Abschnitt ist nicht leer.
    }  // ↳ Ende von Clip
}  // ↳ Ende von HouseRoof
