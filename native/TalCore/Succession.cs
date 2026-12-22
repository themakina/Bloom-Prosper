using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static System.Math;  // ↳ Importiert System.Math

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum SeedWay { Wind, Regen, Ameise }  // ↳ Der Vektor bestimmt die Art im einfachen Wiesenmodell.
public readonly record struct SeedRoute(Cell Source,Cell Target,SeedWay Via,int Bed){  // ↳ Ein einzelner angenommener Samen aus der letzten Nacht, keine Arbeitsvormerkung.
    [JsonIgnore] public string Species=>Via switch{SeedWay.Wind=>"Löwenzahn",SeedWay.Regen=>"Breitwegerich",_=>"Veilchen"};  // ↳ Bezeichnungen wie im Pflanzenatlas.
    internal bool Valid=>Source.Inside&&Target.Inside&&Bed>=0&&Enum.IsDefined(Via)&&Source!=Target&&  // ↳ Keine fremden Transportarten oder Schritte außerhalb des Tals.
        Max(Abs(Source.X-Target.X),Abs(Source.Z-Target.Z))==1&&(Via==SeedWay.Wind||Source.X==Target.X||Source.Z==Target.Z);  // ↳ Wasser und Ameisen folgen einer gemeinsamen Kante.
}  // ↳ Ende der Beobachtung.

// Die zusätzlichen Holzlager entstehen erst beim ersten Astfall ihrer Art.  // ↳ Alte Wiesen behalten ihre vorhandene Streu ohne rückwirkende Aufteilung.
// There are no scene nodes or references to renderer time in the save file.
public sealed class GroundCover  // ↳ Definiert die Klasse GroundCover
{  // ↳ Beginn von GroundCover
    public byte[] Grass=Enumerable.Repeat((byte)168,Cell.Count).ToArray();  // ↳ Initialisiert Grass mit ein Array aus Enumerable.Repeat((byte)168,Cell.Count)
    public byte[] Flowers=Enumerable.Repeat((byte)128,Cell.Count).ToArray();  // ↳ Initialisiert Flowers mit ein Array aus Enumerable.Repeat((byte)128,Cell.Count)
    public byte[] Wood=new byte[Cell.Count],Litter=new byte[Cell.Count],  // ↳ Legt Wood, Litter, Humus, Compaction, Tracks, Moss vom Typ byte[] an
        Humus=new byte[Cell.Count],Compaction=new byte[Cell.Count],Tracks=new byte[Cell.Count],Moss=new byte[Cell.Count];  // ↳ Ergänzt das Feld Wood
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public byte[]? Sward;  // ↳ 0 Wiese, 1 abgetragen, ab 2 gesäte Mischung (Sward.cs). Erst beim ersten Abtragen oder Säen angelegt, ältere Spielstände bleiben gleich.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<SwardPart>? SwardParts;  // ↳ Angeschnittene Meter mit Narbe und Keimhöhe je Zehntelmeter (Sward.cs), nach Meterindex sortiert, erst beim ersten Teilstrich angelegt.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public byte[]? OrchardWood,LeafWood;  // ↳ Abgefallene Zweige getrennt von lebendem Aufwuchs und verwehbarem Laub führen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public byte[]? Dandelions;  // ↳ 0 Grundwiese, 1 angeflogene Blüte, 2 Pusteblume.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<SeedRoute>? Routes;  // ↳ Nur erfolgreiche Transporte der letzten Nacht, keine Langzeithistorie.
    [JsonIgnore] internal bool Valid=>new[]{Grass,Flowers,Wood,Litter,Humus,Compaction,Tracks,Moss}.All(a=>a is {Length:Cell.Count})&&  // ↳ Die acht ursprünglichen Raster bleiben verpflichtend.
        (Routes==null||Routes.Count is >0 and <=Cell.Count&&Routes.All(r=>r.Valid)&&  // ↳ Höchstens eine Abgabe pro Quadratmeter.
            Routes.Select(r=>r.Source).Distinct().Count()==Routes.Count&&Routes.Select(r=>r.Target).Distinct().Count()==Routes.Count&&  // ↳ Kein Samen gelangt gleichzeitig an zwei Ziele.
            Routes.Where(r=>r.Bed>0).GroupBy(r=>r.Bed).All(b=>b.Count()==1))&&  // ↳ Auch mehrere Meter eines Beets erhalten nur einen Eintrag.
        (Dandelions==null||Dandelions.Length==Cell.Count&&Dandelions.All(stage=>stage<=2))&&  // ↳ Keine erfundenen Reifestufen oder Teilkarten.
        OrchardWood is null or {Length:Cell.Count}&&LeafWood is null or {Length:Cell.Count}&&(Sward==null||Sward.Length==Cell.Count&&Valley.ValidSward(Sward))&&  // ↳ Auch optionale Lager müssen die ganze Karte abdecken.
        (SwardParts==null||Valley.ValidSwardParts(SwardParts,Sward));  // ↳ Teilmeter nur sortiert, mit bekannten Werten und über einem Wiesenmeter der Narbenkarte.
    internal void DropBranch(int i,bool orchard){  // ↳ Der bisherige Wintereintrag stammt je Feld aus genau einer Quelle.
        var stock=orchard?(OrchardWood??=new byte[Cell.Count]):(LeafWood??=new byte[Cell.Count]);  // ↳ Die erste Beobachtung eröffnet nur den betroffenen Speicher.
        stock[i]=(byte)Min(255,stock[i]+18);  // ↳ Die bestehende winterliche Menge bleibt im begrenzten Raster.
    }  // ↳ Zweige liegen am Boden und fliegen nicht mit dem Laub.
    internal int Crumble(int i,int litter,bool wet,int day){  // ↳ Nur tatsächlich frei werdende Streu verlässt das Holzlager.
        int room=255-litter;  // ↳ Bei vollem Feld bleibt der Rest am Ast.
        if(room<=0)return litter;  // ↳ Herbstlaub kann den freien Platz bereits aufgebraucht haben.
        int orchard=Min(OrchardWood?[i]??0,wet?2:day%2==0?1:0);  // ↳ Im Modell zerfällt Obstholz bei Nässe rascher, trocken jeden zweiten Tag.
        int leaf=Min(LeafWood?[i]??0,wet?4:1);  // ↳ Sonstiges Laubholz liefert schneller neue Streu.
        if(orchard+leaf>room){  // ↳ Bei wenig Platz die beiden Lager nach Anteil bedienen.
            orchard=(room*orchard+(orchard+leaf)/2)/(orchard+leaf);leaf=room-orchard;  // ↳ Der gerundete Anteil des ersten Lagers bestimmt den Rest.
        }  // ↳ Die beiden Abbuchungen passen zusammen in die Streuschicht.
        if(orchard>0)OrchardWood![i]-=(byte)orchard;  // ↳ Abgänge getrennt nach Herkunft festhalten.
        if(leaf>0)LeafWood![i]-=(byte)leaf;  // ↳ Keine unmittelbare zweite Gutschrift auf den Humus.
        return litter+orchard+leaf;  // ↳ Ab der nächsten Nacht gilt für das Gemisch dieselbe Streuregel.
    }  // ↳ Ende der Holzzersetzung.
}  // ↳ Ende von GroundCover

public readonly record struct Vegetation(int Height,int Flowers,int Shrubs,int Litter,int Humus,int Compaction,int Tracks,int Moss=0)  // ↳ Definiert den Datensatz Vegetation
{  // ↳ Beginn von Vegetation
    public const int Stem=88,Crown=145;  // ↳ Ab verholztem Stamm reicht kein Mähwerkzeug mehr.
    public static float BrushHeight(int age)=>age<10?0:age<Stem?.148f+.015f*age:MathF.Min(4.7f,1.468f+.024f*(age-Stem));  // ↳ Durchgängige Wuchshöhe für Klimaraster und Kronenmodell.
    public bool Woody=>Shrubs>=Stem;  // ↳ Auch nach Ausdünnung bleibt der einzelne Stamm kräftig.
    public bool Mature=>Shrubs>=Crown;  // ↳ Ausgewachsene Wildbäume tragen eine hohe Krone.
    public bool Cuttable=>!Woody&&(Height>=40||Flowers>46||Shrubs>3);  // ↳ Der Mähpinsel überspringt Hecken und Bäume einschließlich ihres Unterwuchses.
    public float Cover=>Math.Clamp(Height/168f*(1-Tracks*.0026f),.085f,1.4f);  // ↳ Cover liefert den begrenzten Wert aus (Height/168f*(1-Tracks*.0026f),.085f,1.4f)
    public float Bloom=>Math.Clamp(Flowers/128f*(1-Tracks*.003f),0,1.4f);  // ↳ Bloom liefert den begrenzten Wert aus (Flowers/128f*(1-Tracks*.003f),0,1.4f)
    public static Vegetation Initial=>new(168,128,0,0,0,0,0);  // ↳ Initial liefert eine neue Instanz mit (168,128,0,0,0,0,0)
}  // ↳ Ende von Vegetation

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public int GroundRevision {get;private set;}  // ↳ Definiert die Eigenschaft GroundRevision vom Typ int
    public int CoverRevision {get;private set;}  // ↳ Definiert die Eigenschaft CoverRevision vom Typ int
    GroundCover LandMemory()=>EnvironmentBook().Land??=new();  // ↳ LandMemory liefert EnvironmentBook().Land??=new()

    public bool WildHedge(Cell c)=>c.Inside&&Diary.Nature?.Land is {} land&&Hedge(land.Wood,c);  // ↳ Dieselbe Auskunft für Standortkarte und Darstellung.
    static bool Hedge(byte[] ages,Cell c){  // ↳ Zwei verbundene niedrige Stämme bilden eine gemeinsame Krone.
        if(ages[c.Index] is <Vegetation.Stem or >=Vegetation.Crown)return false;  // ↳ Ein hoher Baum bleibt ein Baum.
        bool Joined(Cell p)=>p.Inside&&Plot(p)==Plot(c)&&ages[p.Index] is >=Vegetation.Stem and <Vegetation.Crown;  // ↳ Nur gemeinsame Kanten derselben Parzelle zählen.
        return Joined(c.Offset(1,0))||Joined(c.Offset(-1,0))||Joined(c.Offset(0,1))||Joined(c.Offset(0,-1));  // ↳ Kein Zusammenschluss über Eck.
    }  // ↳ Die Form folgt ohne neues Speicherfeld aus der letzten Bodenkarte.
    public Vegetation FloraAt(Cell p)  // ↳ Pflanzen und Bodenzustand am ausgewählten Meter.
    {  // ↳ Beginn von FloraAt
        if(!p.Inside||Diary.Nature?.Land is not {} m)return Vegetation.Initial;  // ↳ Liefert Vegetation.Initial, falls !p.Inside||Diary.Nature?.Land is not {}…
        int i=p.Index;  // ↳ Initialisiert i mit p.Index
        return new(m.Grass[i],m.Flowers[i],m.Wood[i],m.Litter[i],m.Humus[i],m.Compaction[i],m.Tracks[i],m.Moss[i]);  // ↳ Liefert eine neue Instanz mit (m.Grass[i],m.Flowers[i],m.Wood[i],m…
    }  // ↳ Ende von FloraAt
    public (int Orchard,int Leaf) Deadwood(Cell c){  // ↳ Rohwerte beider Bodenlager für Karte und Gegenprobe ablesen.
        if(!c.Inside||Diary.Nature?.Land is not {} m)return default;  // ↳ Eine reine Auskunft legt keine Daten an.
        return (m.OrchardWood?[c.Index]??0,m.LeafWood?[c.Index]??0);  // ↳ Ohne bisherigen Astfall ist das betreffende Lager leer.
    }  // ↳ Ende der Totholzauskunft.
    static byte ByteRange(int n)=>(byte)Clamp(n,0,255);  // ↳ ByteRange liefert (byte)Clamp(n,0,255)

    // Called on arrival at a whole cell, never on an interpolated animation frame.
    internal void Traffic(Agent a,Cell p)  // ↳ Definiert die Aktion Traffic
    {  // ↳ Beginn von Traffic
        if(!p.Inside||Nature.Traffic==0||Land(p)?.Owner!=0)return;  // ↳ Beendet den Aufruf, falls !p.Inside||Nature.Traffic==0||Land(p)?…
        var at=At(p);  // ↳ Initialisiert at mit At(p)
        if(at?.Pavers==true){  // ↳ Der Tritt reibt den Belag ab, ohne die versiegelte Erde zu verdichten.
            if(at.Owner==0&&Diary.Nature?.Land is {} yard&&yard.Moss[p.Index]>0){  // ↳ Dorfplatz und unbewachsene Platten ändern keinen Zustand.
                yard.Moss[p.Index]=ByteRange(yard.Moss[p.Index]-3*Nature.Traffic);  // ↳ Häufig begangene Fugen bleiben niedriger.
                GroundRevision++;  // ↳ Das vorhandene Bodenbild übernimmt die neue Deckung.
            }  // ↳ Ende des Abriebs.
            return;  // ↳ Keine zweite Tritt- oder Radlast auf demselben Meter.
        }  // ↳ Ende der Pflasterprüfung.
        if(at?.Solid==true)return;  // ↳ Feste Bauwerke belasten den Untergrund nicht durch Schritte.
        bool wheel=a==Player&&HasBarrow&&WheelHolder==null&&(S.Payload!=null||  // ↳ Initialisiert wheel mit a==Player&&HasBarrow&&WheelHolder==null&&…
            a.Jobs.FirstOrDefault()?.Tool is "harvest" or "collect_goods" or "sell" or "handout" or "unload")||WheelHolder?.Body==a;  // ↳ Ruft a.Jobs.FirstOrDefault auf
        var m=LandMemory();int i=p.Index;  // ↳ Initialisiert m mit LandMemory()
        int weight=wheel?33:a.Id>1?7:13;  // ↳ Initialisiert weight mit je nach wheel entweder 33 oder a.Id>1?7:13
        m.Tracks[i]=ByteRange(m.Tracks[i]+weight);  // ↳ Setzt m.Tracks[i] auf ByteRange(m.Tracks[i]+weight)
        if(Nature.Traffic>1&&(wheel||m.Tracks[i]>84)){  // ↳ Führt den Zweig aus, wenn Nature.Traffic>1&&(wheel||m.Tracks[i]>84…
            m.Compaction[i]=ByteRange(m.Compaction[i]+(Nature.Traffic-1)*(wheel?8:2));  // ↳ Setzt m.Compaction[i] auf ByteRange(m.Compaction[i]+(Nature…
            if(wheel&&Nature.Damage>0&&at?.Grows==true&&F.Find(at.Id) is {Crop.Length:>0,Ready:false} t){  // ↳ Führt den Zweig aus, wenn wheel&&Nature.Damage>0&&at?.Grows=…
                var r=PlantState(t);  // ↳ Initialisiert r mit PlantState(t)
                r.Wheel=Min(100,r.Wheel+12*Nature.Traffic);  // ↳ Setzt r.Wheel auf Min(100,r.Wheel+12*Nature.Traffic)
            }  // ↳ Ende von Bedingung wheel&&Nature.Damage>0&&at?…
        }  // ↳ Ende von Bedingung Nature.Traffic>1&&(wheel||m…
        GroundRevision++;  // ↳ Erhöht GroundRevision um eins
    }  // ↳ Ende von Traffic

    public bool MeadowAllowed(Cell c)  // ↳ MeadowAllowed liefert c.Inside&&Land(c)?.Owner==0&&At(c)=…
        =>c.Inside&&Land(c)?.Owner==0&&At(c)==null&&!S.Sites.Any(s=>s.Entrance&&s.Door==c);  // ↳ Bestimmt das Ergebnis aus c.Inside&&Land(c)?.Owner==0&&At(c)=…

    public IEnumerable<Cell> CuttingArea(Cell c)  // ↳ Definiert CuttingArea mit Rückgabetyp IEnumerable<Cell>
    {  // ↳ Beginn von CuttingArea
        for(int x=-1;x<=1;x++)for(int z=-1;z<=1;z++){  // ↳ Wiederholt den Schritt, solange x<=1
            var p=c.Offset(x,z);  // ↳ Initialisiert p mit c.Offset(x,z)
            if(MeadowAllowed(p)&&FloraAt(p).Cuttable)yield return p;  // ↳ Gibt p als nächsten Wert aus, falls MeadowAllowed(p)&&FloraAt(p).Cuttable
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von CuttingArea

    internal Result CutGrass(Cell c)=>CutSelection(c,511);  // ↳ CutGrass liefert CutSelection(c,511)
    // Heu aus der eigenen Mahd (BP-052.05): An einem Tag ohne Regen und Schnee trocknet das gemähte Gras auf der Wiese
    // und kommt als Heu auf den Heuboden der Offenställe, soweit dort Platz ist. Morgennebel löst sich bis zum Wenden auf.
    // Ohne Offenstall, bei nassem Wetter und auf vollem Heuboden bleibt das Schnittgut wie bisher als Mulch liegen.
    public bool HayWeather=>F.Weather is not ("rain" or "snow");  // ↳ Sonnig, bewölkt oder Morgennebel trocknen das Schnittgut zu Heu.
    public int HayRoom=>S.Pasture is {} p?Max(0,p.Loft-p.Stored):0;  // ↳ Freier Platz aller Heuböden in Gramm, ohne Offenstall 0.
    static int CutHeight(int grass,int part)=>part<100?Toward(grass,23,part):23;  // ↳ Grashöhe nach dem Schnitt, ein Teilmeter nähert sich nach seinem Anteil.
    Cell[] MowingCells(Cell c,int mask)=>CuttingArea(c).Where(p=>(mask&CutBit(c,p))!=0).ToArray();  // ↳ Die markierten Felder eines Halts, einmal vor dem Schnitt bestimmt.
    // Gramm Heu aus dem Gras über der Schnitthöhe eines Halts, vor der Grenze des Heubodens. Ein Graspunkt sind wie beim
    // Weiden 4 g Trockenmasse (Pasture.GrassGrams), eine volle Wiese gibt damit gut 0,5 kg Heu je m².
    public int MowingHay(Cell c,int mask,long share=0){  // ↳ Für Vorschau am Standort, Pinsel, Spielprobe und Schnitt dieselbe Rechnung.
        var order=new TaskOrder("mow",c){Cut=mask,Share=share};int grams=0;  // ↳ Auftragsform und Summe. Nur lesen, eine Vorschau legt keine Wiese an.
        foreach(var p in MowingCells(c,mask)){  // ↳ Jedes markierte Feld mit hohem Gras.
            int g=FloraAt(p).Height;grams+=Max(0,g-CutHeight(g,MowingPart(order,CutSlot(c,p))))*Pasture.GrassGrams;  // ↳ Nur der abgeschnittene Teil zählt.
        }  // ↳ Ende der Felder.
        return grams;  // ↳ Gramm Heu, bevor der Heuboden begrenzt.
    }  // ↳ Ende von MowingHay
    // Heu, das ein Schnitt heute auf den Heuboden bringen würde: trockenes Wetter und freier Platz vorausgesetzt.
    public int HayFromCut(int grams)=>HayWeather?Min(grams,HayRoom):0;  // ↳ Vorschau ohne Änderung, StoreHay rechnet beim Schnitt genauso.
    // Mulch aus dem Gras eines Feldes: das Gras im Heu fehlt dem Boden, der Rest bleibt liegen. Ohne Heu genau wie bisher g/8.
    static int GrassMulch(int grass,int cut,int hay)=>cut<=0||hay<=0?grass/8:(int)((long)(grass/8)*(cut-hay)/cut);  // ↳ Anteil des Schnittguts, der nicht auf den Heuboden kam.
    Result CutSelection(Cell c,int mask,long share=0)  // ↳ Mäht die markierten Felder, bei einer runden Pinselspur nur zu ihrem Anteil.
    {  // ↳ Beginn von CutSelection
        if(!MeadowAllowed(c))return Result.No("Nur die freie eigene Wiese mähen. Ein- und Ausgänge bleiben frei.");  // ↳ Liefert Result.No("Nur die freie eigene Wiese…, falls !MeadowAllowed(c)
        var cells=MowingCells(c,mask);  // ↳ Dieselben Felder für Heu und Schnitt.
        int cut=MowingHay(c,mask,share);  // ↳ Schnittgut aller Felder in Gramm Heu.
        int hay=cells.Length>0&&HayFromCut(cut)>0?StoreHay(cut,"Mahd"):0;  // ↳ Was auf die Heuböden passt, wird eine Partie mit Herkunft Mahd (BP-052.05).
        int count=0,pixels=0;  // ↳ Zählt gemähte Felder und ihre Fläche in Zehntelmetern.
        foreach(var p in cells){  // ↳ Verarbeitet jedes markierte Feld mit hohem Gras.
            var m=LandMemory();  // ↳ Initialisiert m mit LandMemory()
            int i=p.Index;  // ↳ Initialisiert i mit p.Index
            int part=MowingPart(new TaskOrder("mow",c){Cut=mask,Share=share},CutSlot(c,p));  // ↳ Anteil dieses Feldes in Hundertsteln, 100 ohne Eintrag.
            pixels+=part;count++;  // ↳ Auch ein Teilschnitt zählt als bearbeitetes Feld.
            if(part<100){  // ↳ Die Spur hat den Meter nur angeschnitten (BP-046.03).
                // Der Meter ist ein Mittelwert: Der gemähte Teil wird kurz, der Rest bleibt stehen.
                int g=m.Grass[i],f=m.Flowers[i],w=m.Wood[i];  // ↳ Werte vor dem Schnitt.
                m.Litter[i]=ByteRange(m.Litter[i]+Toward(0,GrassMulch(g,cut,hay)+w/3,part));  // ↳ Nur abgeschnittenes Gras und Holz bleibt als Mulch liegen, Gras im Heu nicht.
                if(m.Dandelions!=null&&part>=50)m.Dandelions[i]=0;  // ↳ Der überwiegend gemähte Meter verliert seine Rosette.
                m.Grass[i]=(byte)Toward(g,23,part);m.Flowers[i]=(byte)Toward(f,9,part);m.Wood[i]=(byte)Toward(w,0,part);  // ↳ Höhe, Blüten und Gehölz nähern sich dem gemähten Zustand nach Flächenanteil.
                MowSeedlings(m,p,part);  // ↳ Junge Saat im angeschnittenen Meter folgt demselben Anteil.
                continue;  // ↳ Ein ganzer Meter folgt der bisherigen Regel.
            }  // ↳ Ende des Teilschnitts.
            m.Litter[i]=ByteRange(m.Litter[i]+GrassMulch(m.Grass[i],cut,hay)+m.Wood[i]/3);  // ↳ Mulch aus Gras, soweit es nicht Heu wurde, und aus Holz.
            if(m.Dandelions!=null)m.Dandelions[i]=0;  // ↳ Die Mahd entfernt auch angeflogene Rosetten und reife Samen.
            m.Grass[i]=23;m.Flowers[i]=9;m.Wood[i]=0;  // ↳ Setzt m.Grass[i] auf 23
            MowSeedlings(m,p,100);  // ↳ Auch junge Saat im Teilmeter wird auf Schnitthöhe gekürzt.
        }  // ↳ Ende der Felder.
        if(count==0)return Result.No("Hier ist die Wiese bereits kurz.");  // ↳ Liefert Result.No("Hier ist die Wiese bereits kurz…, falls count==0
        GroundRevision++;CoverRevision++;climate=null;Revision++;  // ↳ Erhöht GroundRevision um eins
        return Result.Yes((share==0?$"{count} m²":MownArea(pixels))+" gemäht · "+MowingNote(cut,hay)+".");  // ↳ Ein Teilschnitt nennt die tatsächliche Fläche, dazu der Verbleib des Schnittguts.
    }  // ↳ Ende von CutSelection
    // Verbleib des Schnittguts in einem Satz. Ohne Offenstall bleibt der bisherige Wortlaut.
    internal string MowingNote(int cut,int hay)=>  // ↳ cut ist das Schnittgut in Gramm Heu, hay der Teil auf dem Heuboden.
        hay>0?$"{Pasture.Weight(hay)} Heu auf dem Heuboden"+(hay<cut?", der Rest bleibt als Mulch liegen":""):  // ↳ Heu mit Menge, Überschuss als Mulch.
        S.Pasture==null||cut<=0?"Schnittgut bleibt als Mulch liegen":  // ↳ Ohne Offenstall wie bisher.
        !HayWeather?"bei nassem Wetter bleibt das Schnittgut als Mulch liegen":"der Heuboden ist voll, das Schnittgut bleibt als Mulch liegen";  // ↳ Grund, warum kein Heu entstand.
    static int Toward(int from,int to,int part)=>from+(int)Math.Round((to-from)*part/100.0,MidpointRounding.AwayFromZero);  // ↳ Verschiebt einen Wert um part Hundertstel zum Ziel, stets gleich gerundet.

    public IReadOnlyList<SeedRoute> LastSeedRoutes=>Diary.Nature?.Land?.Routes??[];  // ↳ Standortkarte und Nachtabschluss lesen dieselbe kurze Liste.
    static readonly (int X,int Z)[] FieldEdges=[(1,0),(0,1),(-1,0),(0,-1)];  // ↳ Keine diagonale Abkürzung zwischen Hindernissen.
    Cell RainTarget(Cell c){  // ↳ Niederschlag löst einen Samen, ohne den Wasservorrat nochmals anzutasten.
        double low=Elevation(c.X+.5,c.Z+.5)-.001;Cell target=c;  // ↳ Auf der Ebene kein waagerechtes Wegschwemmen.
        foreach(var (x,z) in FieldEdges){  // ↳ Der steilste direkte Abfluss bestimmt das Ziel.
            var p=c.Offset(x,z);if(!p.Inside)continue;  // ↳ Keine Bodenprobe außerhalb der Karte.
            double ground=Elevation(p.X+.5,p.Z+.5);  // ↳ Dieselben Geländehöhen wie bei der Bodenfeuchte.
            if(ground<low){low=ground;target=p;}  // ↳ Einen einzelnen Samen niemals auf mehrere Senken verteilen.
        }  // ↳ Ende des Gefällevergleichs.
        return target;  // ↳ Liegt eine Wand im Abfluss, wird der Samen später zurückgewiesen.
    }  // ↳ Ende des Regentransports.
    internal HashSet<int>? LandscapeNight()  // ↳ Liefert einmalig die vom Samenflug erreichten Freilandbeete.
    {  // ↳ Beginn von LandscapeNight
        var rules=Nature;  // ↳ Initialisiert rules mit Nature
        if(rules.Fallow==0&&rules.Spread==0&&Diary.Nature?.Land==null)return null;  // ↳ Beendet den Aufruf, falls rules.Fallow==0&&rules.Spread==0&&Diary…
        var m=LandMemory();  // ↳ Initialisiert m mit LandMemory()
        // Restrict succession to the private parcel. Existing accesses, all
        // buildings, occupied cells and protected land have priority.
        const byte occupied=1,verge=2,gate=4,seedTree=8,water=16,animal=32,orchard=64,leaf=128;  // ↳ Legt occupied, verge, gate, seedTree, water, animal vom Typ byte an
        var mask=new byte[Cell.Count];  // ↳ Initialisiert mask mit new byte[Cell.Count]
        bool[]? joints=null;  // ↳ Ohne eigene Platten braucht der Hof keinen zusätzlichen Nachtpuffer.
        foreach(var s in S.Sites){  // ↳ Verarbeitet jedes s aus S.Sites
            foreach(var p in s.Cells())if(p.Inside){  // ↳ Verarbeitet jedes p aus s.Cells()
                mask[p.Index]|=s.Kind=="path"&&!s.Pavers?verge:occupied;  // ↳ Aktualisiert mask[p.Index] über |= mit s.Kind=="path"&&!s…
                if(s.Pavers&&s.Owner==0)(joints??=new bool[Cell.Count])[p.Index]=true;  // ↳ Nur eigenes Pflaster trägt eine veränderliche Fuge.
                if(s.Kind is "wood" or "apple" or "border" or "pot")mask[p.Index]|=seedTree;  // ↳ Aktualisiert mask[p.Index] über |= mit seedTree, falls s.Kind is "wood" or "apple" or "border"…
                if(s.Kind=="apple")mask[p.Index]|=orchard;  // ↳ Alle Obstbaumarten tragen zum Obstholz bei.
                if(s.Kind=="wood")mask[p.Index]|=leaf;  // ↳ Töpfe, Hecken und junger Aufwuchs bleiben bei gewöhnlicher Streu.
                if(s.Kind is "pond" or "lake")mask[p.Index]|=water;  // ↳ Aktualisiert mask[p.Index] über |= mit water, falls s.Kind is "pond" or "lake"
                if(s.Kind is "coop" or Pasture.Kind)mask[p.Index]|=animal;  // ↳ Aktualisiert mask[p.Index] über |= mit animal, falls s.Kind=="coop"
            }  // ↳ Ende von Bedingung p.Inside
            if(s.Entrance&&s.Door.Inside)mask[s.Door.Index]|=gate;  // ↳ Aktualisiert mask[s.Door.Index] über |= mit gate, falls s.Entrance&&s.Door.Inside
        }  // ↳ Ende von Schleife über S.Sites
        var prevFlowers=(byte[])m.Flowers.Clone();  // ↳ Initialisiert prevFlowers mit (byte[])m.Flowers.Clone()
        var prevWood=(byte[])m.Wood.Clone();  // ↳ Initialisiert prevWood mit (byte[])m.Wood.Clone()
        var flow=Wind.At(S.Seed,F.Day,F.Weather,14);  // ↳ Initialisiert flow mit Wind.At(S.Seed,F.Day,F.Weather,14)
        int dx=(int)Round(flow.X),dz=(int)Round(flow.Z);  // ↳ Legt dx, dz vom Typ int an
        bool cold=F.Season==3||F.Weather=="snow",rain=F.Weather=="rain";  // ↳ Legt cold, rain vom Typ bool an
        // Each field is as wet as its own ground: shade, the shore and damp
        // corners keep moss, grass and rotting leaves going after the open
        // meadow has dried, a sunny gravel track stops first.
        // The grid is read before the night changes the brush.
        if(!cold&&!rain)_=Climate;  // ↳ Setzt _ auf Climate, falls !cold&&!rain
        bool Wet(Cell p)=>rain||(GroundMoisture(p)??S.Water.OpenGround)>25;  // ↳ Definiert die lokale Funktion Wet
        // Seeds and leaves travel with the air of each place: around a
        // house, through a gap, back towards the wall in its lee.
        byte[]? mossStart=joints!=null&&!cold&&rules.Spread>0?(byte[])m.Moss.Clone():null;  // ↳ Neue Kolonien verbreiten sich frühestens am folgenden Abend weiter.
        var noon=joints==null?default:SunPosition.At(F.Season,F.Date,F.Options.Length,12.05f);  // ↳ Fester örtlicher Mittag wie in der Besonnungsprüfung.
        void GrowJoint(Cell c,int i){  // ↳ Moos bleibt der vorhandene Bodenwert am Standort, kein zweiter Pflanzenbestand.
            if(cold||SnowCover>0)return;  // ↳ Unter Schnee und im Winter ruht die Ausbreitung.
            bool Source(Cell q)=>q.Inside&&Plot(q)==Plot(c)&&mossStart![q.Index]>=16&&  // ↳ Nur ein angewachsener Nachbar derselben Parzelle kann besiedeln.
                (joints![q.Index]||(mask[q.Index]&(occupied|gate))==0);  // ↳ Ein Haus, Beet oder verdeckter Boden ist keine Quelle.
            if(m.Moss[i]==0&&(mossStart==null||!(Source(c.Offset(-1,0))||Source(c.Offset(1,0))||Source(c.Offset(0,-1))||Source(c.Offset(0,1)))))return;  // ↳ Kein Überspringen von Lücken oder Vermehren über Eck.
            bool shade=Climate.Shaded(c,noon);  // ↳ Niedrige Einstrahlung erhält die Feuchte zwischen den Steinen.
            bool damp=rain||F.Weather=="mist"||shade&&S.Water.OpenGround>25;  // ↳ Der Umgebungswert dient als Hinweis auf Restfeuchte, versiegelter Boden erhält keine Gießgabe.
            int change=damp?rules.Spread*(shade?3:2):shade?-1:-3;  // ↳ Die Fuge wächst bei Feuchte und trocknet bei Sonne schneller aus.
            m.Moss[i]=ByteRange(m.Moss[i]+change);  // ↳ Auch bei mehreren Quellen genau eine Tagesänderung.
        }  // ↳ Ende der Pflasterausbreitung.
        var air=rules.Spread>0?Climate:null;  // ↳ Initialisiert air mit je nach rules.Spread>0 entweder Climate oder null
        (int X,int Z) Heading(Cell p)=>air==null||!p.Inside?(dx,dz):air.Step(p.Index,flow);  // ↳ Definiert die lokale Funktion Heading
        if(air!=null&&F.Weather!="snow"&&SnowCover<=0)LeafDrift(flow,rules.Spread,F.Weather=="rain");  // ↳ Ruft LeafDrift auf, falls air!=null&&F.Weather!="snow"&&SnowCover<…
        bool spreadHeads=rules.Spread>=2&&!cold&&SnowCover<=0;  // ↳ Die einfache Wiese behält ihre feste Verteilung.
        byte[]? tomorrow=spreadHeads?new byte[Cell.Count]:null;  // ↳ Neue Blüten dürfen im selben Schritt keine Samen aussenden.
        HashSet<int>? invaded=null;  // ↳ Pro Beet höchstens ein Eintrag in die gewöhnliche Unkrautprüfung.
        m.Routes=null;  // ↳ Keine Beobachtungen von vorgestern fortschreiben.
        HashSet<Cell>? arrived=null;  // ↳ Wird erst beim ersten wirksamen Transport benötigt.
        void Scatter(Cell c,int i){  // ↳ Der Abendbestand liefert je Standort maximal einen Samen.
            Cell target;SeedWay via;  // ↳ Transport und Abgabe werden getrennt geprüft.
            if(DandelionAt(c)){  // ↳ Die vertraute Rosette hat auf ihrem Feld Vorrang.
                if(m.Dandelions?[i]!=2||rain){tomorrow![i]=2;return;}  // ↳ Bei Regen bleibt die Pusteblume stehen.
                var (x,z)=Heading(c);target=c.Offset(x,z);via=SeedWay.Wind;  // ↳ Flug in Richtung der lokalen Luft.
            }else{  // ↳ Niedriger Bewuchs und gemähte Flächen bilden keine reifen Samen.
                if(prevFlowers[i]<96||m.Grass[i]<100||prevWood[i]>=10||m.Tracks[i]>=61||(mask[i]&(occupied|gate|verge))!=0)return;  // ↳ Samen nur von freier Wiese.
                if(rain){  // ↳ Breitwegerich auf einem Teil der Wiese bei echtem Gefälle.
                    if(S.Terrain==null||Wind.Noise(S.Seed,c.X,c.Z,20)>=rules.Spread/48f)return;  // ↳ Stabile Ausgangsorte der Art FL-020.
                    target=RainTarget(c);via=SeedWay.Regen;  // ↳ Kein zusätzlicher Wasserverbrauch oder Teichzugriff.
                }else{  // ↳ Auf einer warmzeitlichen Wiese tragen Ameisen einzelne Veilchensamen.
                    if(m.Compaction[i]>=90||Wind.Noise(S.Seed,c.X,c.Z,197)>=rules.Spread/48f)return;  // ↳ Bei starker Verdichtung fehlt der Sammelplatz für FL-197.
                    int edge=(int)(Wind.Noise(S.Seed,c.X,c.Z,F.Day+197)*4)%4;  // ↳ Die Sammelrichtung hängt vom Tag ab, unabhängig vom Wind.
                    var (x,z)=FieldEdges[edge];target=c.Offset(x,z);via=SeedWay.Ameise;  // ↳ Eine Ameise trägt einen Samen bis zur Nachbarzelle.
                }  // ↳ Ende des Bodentransports.
            }  // ↳ Ende der Quellenauswahl.
            if(target==c||!target.Inside||Land(target)?.Owner!=0||arrived?.Contains(target)==true)return;  // ↳ Ein belegtes oder fremdes Ziel bleibt unverändert.
            int j=target.Index,bedId=0;  // ↳ Ein Ziel im Beet wird über seine heutige Kennung belegt.
            if((mask[j]&occupied)!=0){  // ↳ Nur bodennahes Freiland mit echter Kultur lässt Samen auflaufen.
                if(!F.Options.Weeds||At(target) is not {Kind:"bed",Owner:0,Raised:false} bed||F.Find(bed.Id) is not {Crop.Length:>0,Ready:false})return;  // ↳ Keine Übertragung in leere Beete oder unter Glas.
                if(!(invaded??=[]).Add(bed.Id))return;  // ↳ Nur ein Eintrag, auch wenn mehrere Teile desselben Beets erreicht werden.
                bedId=bed.Id;  // ↳ Das Wachstum prüft später die tatsächliche Keimung.
            }else{  // ↳ Die Rosette besetzt auf der Wiese nur freie, nicht frisch geschnittene Stellen.
                if((mask[j]&(gate|verge))!=0||prevFlowers[j]<=46||prevWood[j]>=10||m.Grass[j]<=72)return;  // ↳ Keine Keimung auf Wegen oder unter Gebüsch.
                if(Wind.Noise(S.Seed,target.X,target.Z,120)<1f/32||m.Dandelions?[j]>0)return;  // ↳ Vorhandene Rosetten beherrschen ihre Stelle.
                if(via==SeedWay.Wind)tomorrow![j]=1;  // ↳ Aus dem Löwenzahnsamen entsteht eine blühende Rosette.
                if(via==SeedWay.Ameise&&m.Compaction[j]>=90)return;  // ↳ Veilchen bevorzugen lockereren Boden.
            }  // ↳ Ende der Zielprüfung.
            (arrived??=[]).Add(target);  // ↳ Nur einen Eintrag für die erreichte Fläche erlauben.
            (m.Routes??=[]).Add(new(c,target,via,bedId));  // ↳ Die Anzeige beschreibt den tatsächlichen Eintrag, keine Ernteprognose.
        }  // ↳ Ende des Samenflugs.
        if(spreadHeads){  // ↳ Vor jeder Vegetationsänderung alle Quellen und Ziele am selben Abend prüfen.
            foreach(var plot in S.Land.Where(p=>p.Owner==0)){  // ↳ Nur eigenes Land kann Samen liefern.
                int west=plot.Key.X*24-12,top=plot.Key.Z*24-12;  // ↳ Entspricht dem Grundstück des Wachstumsdurchgangs.
                for(int z=top;z<top+24;z++)for(int x=west;x<west+24;x++){  // ↳ Die Reihenfolge spielt für den Zielzustand keine Rolle.
                    Cell cell=new(x,z);  // ↳ Weltkoordinaten wie in der Standortkarte.
                    Scatter(cell,cell.Index);  // ↳ Ernte, Mahd und Überbauung werden vor dem Flug berücksichtigt.
                }  // ↳ Ende der Flächensuche.
            }  // ↳ Ende der eigenen Grundstücke.
        }  // ↳ Ende der Verbreitung.
        int dryRate=F.Season==1&&F.Weather=="sun"?2:F.Season==0?6:4;  // ↳ Initialisiert dryRate mit je nach F.Season==1&&F.Weather=… entweder 2 oder F.Season==0?6:4
        foreach(var plot in S.Land){  // ↳ Verarbeitet jedes plot aus S.Land
            if(plot.Owner!=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls plot.Owner!=0
            int left=plot.Key.X*24-12,north=plot.Key.Z*24-12;  // ↳ Legt left, north vom Typ int an
            for(int z=north;z<north+24;z++)for(int x=left;x<left+24;x++){  // ↳ Wiederholt den Schritt, solange z<north+24
                var c=new Cell(x,z);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
                int i=c.Index;  // ↳ Initialisiert i mit c.Index
                int load=m.Tracks[i];  // ↳ Initialisiert load mit m.Tracks[i]
                bool wet=!cold&&Wet(c);  // ↳ Initialisiert wet mit !cold&&Wet(c)
                int rate=cold?0:wet?10:dryRate;  // ↳ Initialisiert rate mit je nach cold entweder 0 oder wet?10:dryRate
                m.Tracks[i]=ByteRange(load-(cold?2:wet?12:7));  // ↳ Setzt m.Tracks[i] auf ByteRange(load-(cold?2:wet?12:7))
                if(m.Compaction[i]>0&&load<30&&F.Day%3==0)m.Compaction[i]--;  // ↳ Verringert m.Compaction[i] um eins, falls m.Compaction[i]>0&&load<30&&F.Day%3==0
                if((mask[i]&(occupied|gate))!=0){  // ↳ Führt den Zweig aus, wenn (mask[i]&(occupied|gate))!=0
                    m.Wood[i]=0;  // ↳ Durch Platten oder in Durchgängen wachsen keine Bäume.
                    if(joints?[i]==true)GrowJoint(c,i);else m.Moss[i]=0;  // ↳ Nur die Fugen erlauben einen niedrigen Bestand auf versiegelten Flächen.
                    if((mask[i]&gate)!=0)m.Grass[i]=Min(m.Grass[i],(byte)126);  // ↳ Setzt m.Grass[i] auf Min(m.Grass[i],(byte)126), falls (mask[i]&gate)!=0
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung (mask[i]&(occupied|gate))!=0
                bool path=(mask[i]&verge)!=0;  // ↳ Initialisiert path mit (mask[i]&verge)!=0
                if(!path&&SwardNight(m,c,load,cold,wet))continue;  // ↳ Kahle Erde und junge Ansaat folgen ihrer eigenen Nacht.
                int cover=m.Grass[i],litter=m.Litter[i];  // ↳ Legt cover, litter vom Typ int an
                float roll=Wind.Noise(S.Seed,x,z,F.Day);  // ↳ Initialisiert roll mit Wind.Noise(S.Seed,x,z,F.Day)
                bool trees=false,pond=false,animals=false;  // ↳ Legt trees, pond, animals vom Typ bool an
                int source=0;  // ↳ Die erste echte Baumquelle in der vorhandenen Nachbarschaft wählen.
                int petals=0;  // ↳ Initialisiert petals mit 0
                var (hx,hz)=Heading(c);  // ↳ Setzt var (hx,hz) auf Heading(c)
                var first=c.Offset(-hx,-hz);  // ↳ Initialisiert first mit c.Offset(-hx,-hz)
                var (kx,kz)=Heading(first);  // ↳ Setzt var (kx,kz) auf Heading(first)
                for(int j=0;j<6;j++){  // ↳ Wiederholt den Schritt, solange j<6
                    var at=j switch{0=>first,1=>first.Offset(-kx,-kz),  // ↳ Initialisiert at mit den passenden Fall für j
                        2=>c.Offset(1,0),3=>c.Offset(-1,0),4=>c.Offset(0,1),_=>c.Offset(0,-1)};  // ↳ Für 2 gilt c.Offset(1,0)
                    if(!at.Inside||Plot(at)!=plot.Key)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !at.Inside||Plot(at)!=plot.Key
                    int b=at.Index;  // ↳ Initialisiert b mit at.Index
                    if(source==0&&cold)source=mask[b]&(orchard|leaf);  // ↳ Selbst bei mehreren Nachbarn fällt nur einmal Holz an.
                    trees|=(mask[b]&seedTree)!=0||prevWood[b]>115;  // ↳ Aktualisiert trees über |= mit (mask[b]&seedTree)!…
                    pond|=(mask[b]&water)!=0;animals|=(mask[b]&animal)!=0;  // ↳ Aktualisiert pond über |= mit (mask[b]&water)!=0
                    if(j<2||pond||animals)petals=Max(petals,prevFlowers[b]);  // ↳ Setzt petals auf Max(petals,prevFlowers[b]), falls j<2||pond||animals
                }  // ↳ Ende von Zählschleife
                if(!cold){  // ↳ Führt den Zweig aus, wenn !cold
                    int colonise=(trees||pond?3:wet?1:0)*rules.Spread;  // ↳ Initialisiert colonise mit (trees||pond?3:wet?1:0)*rules.Spread
                    int loss=load/16+(F.Weather=="sun"&&!pond&&!trees?3:0);  // ↳ Initialisiert loss mit load/16+(F.Weather=="sun"&&!pond&&!trees?3…
                    m.Moss[i]=ByteRange(m.Moss[i]+(wet||pond||trees?colonise:0)-loss);  // ↳ Setzt m.Moss[i] auf ByteRange(m.Moss[i]+(wet||pond||trees?colo…
                }  // ↳ Ende von Bedingung !cold
                if(F.Season==2&&(trees||prevWood[i]>=Vegetation.Stem))litter+=7;  // ↳ Unter der eigenen Krone oder im Laubfall des Nachbarn nur eine Tagesgabe.
                if(cold&&trees&&roll<.03f){  // ↳ Der gewohnte Wintereintrag wird nach Quelle aufgeteilt.
                    if(source!=0)m.DropBranch(i,source==orchard);  // ↳ Beim Astfall eines Baums entsteht zunächst nur Totholz.
                    else litter+=18;  // ↳ Kleine Gehölze ohne Baumquelle liefern wie bisher direkte Streu.
                }  // ↳ Während der Kälte ruht die Zersetzung.
                if(litter>0&&!cold){  // ↳ Führt den Zweig aus, wenn litter>0&&!cold
                    int n=Min(wet?6:2,litter);  // ↳ Initialisiert n mit Min(wet?6:2,litter)
                    litter-=n;m.Humus[i]=ByteRange(m.Humus[i]+(n+1)/2);  // ↳ Zieht n von litter ab
                }  // ↳ Ende von Bedingung litter>0&&!cold
                if(!cold&&(m.OrchardWood?[i]>0||m.LeafWood?[i]>0))litter=m.Crumble(i,litter,wet,F.Day);  // ↳ Erst nach dem Humusumsatz frische Holzstreu eintragen.
                m.Litter[i]=ByteRange(litter);  // ↳ Setzt m.Litter[i] auf ByteRange(litter)
                if(load>SwardWear(m,i))cover=Max(21,cover-load/22);  // ↳ Tritt über der Grenze der Narbe dünnt sie aus, Spielrasen hält mehr aus.
                int max=path?114:Min(255,168+rules.Fallow*29);  // ↳ Initialisiert max mit je nach path entweder 114 oder Min(255,168+rules…
                if(load<70&&cover<max&&!cold){  // ↳ Führt den Zweig aus, wenn load<70&&cover<max&&!cold
                    int growth=rate+(pond?2:0)+m.Humus[i]/70;  // ↳ Initialisiert growth mit rate+(pond?2:0)+m.Humus[i]/70
                    growth=Max(1,growth*(255-m.Compaction[i])/255);  // ↳ Setzt growth auf Max(1,growth*(255-m.Compaction[i])/255)
                    if(cover>=168||path)growth=rules.Fallow*growth/3;  // ↳ Setzt growth auf rules.Fallow*growth/3, falls cover>=168||path
                    if(spreadHeads&&(tomorrow![i]==2||m.Dandelions?[i]==2))growth=Max(0,growth-rules.Spread);  // ↳ Die Rosette nimmt nur dem neuen Gras Platz, sie kürzt keinen Altbestand.
                    cover=Min(max,cover+growth);  // ↳ Setzt cover auf Min(max,cover+growth)
                }  // ↳ Ende von Bedingung load<70&&cover<max&&!cold
                if(path)cover=Min(cover,110);  // ↳ Setzt cover auf Min(cover,110), falls path
                m.Grass[i]=ByteRange(cover);  // ↳ Setzt m.Grass[i] auf ByteRange(cover)
                if(!cold&&cover>72&&load<61){  // ↳ Führt den Zweig aus, wenn !cold&&cover>72&&load<61
                    int spread=rules.Spread*(1+(petals>145?1:0)+(animals||pond?1:0));  // ↳ Initialisiert spread mit rules.Spread*(1+(petals>145?1:0)+…
                    int natural=prevFlowers[i]<128?2:0;  // ↳ Initialisiert natural mit je nach prevFlowers[i]<128 entweder 2 oder 0
                    if(roll<.48f||natural>0)m.Flowers[i]=ByteRange(prevFlowers[i]+spread+natural);  // ↳ Setzt m.Flowers[i] auf ByteRange(prevFlowers[i]+spread+natural), falls roll<.48f||natural>0
                }  // ↳ Ende von Bedingung !cold&&cover>72&&load<61
                if(load>=61||path)m.Flowers[i]=ByteRange(m.Flowers[i]-7);  // ↳ Setzt m.Flowers[i] auf ByteRange(m.Flowers[i]-7), falls load>=61||path
                bool start=prevWood[i]>=10||trees||Wind.Noise(S.Seed,x,z,127)<.078f;  // ↳ Angewachsener Jungwuchs überlebt den Verlust der Saatquelle.
                if(!path&&rules.Fallow>0&&rules.Spread>0&&cover>184&&start&&load<12&&!cold&&roll<.36f)  // ↳ Setzt m.Wood[i] auf ByteRange(m.Wood[i]+rules.Fallow), falls !path&&rules.Fallow>0&&rules…
                    m.Wood[i]=Hedge(prevWood,c)?prevWood[i]:ByteRange(prevWood[i]+rules.Fallow);  // ↳ Seitlicher Kronenschluss hält das Höhenwachstum an, vereinzelte Stämme wachsen weiter.
                if(path||load>=60&&prevWood[i]<Vegetation.Stem)m.Wood[i]=ByteRange(m.Wood[i]-12);  // ↳ Tritt allein fällt keinen verholzten Stamm. Wege verdrängen wie bisher den Bewuchs.
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über S.Land
        if(m.Routes!=null)foreach(var seed in m.Routes){  // ↳ Alle Einträge erst nach der Auswertung der alten Wiese anwenden.
            if(seed.Bed!=0||seed.Via==SeedWay.Wind)continue;  // ↳ Beet und Löwenzahn haben eigene Wirkungen.
            int i=seed.Target.Index;  // ↳ Nur das tatsächliche Ziel verändert sich.
            if(seed.Via==SeedWay.Ameise)m.Flowers[i]=ByteRange(m.Flowers[i]+6);  // ↳ Ein etabliertes Veilchen vergrößert das örtliche Blühangebot.
            else m.Grass[i]=ByteRange(m.Grass[i]+3);  // ↳ Die bodennahe Blattrosette des Breitwegerichs verstärkt die grüne Deckung.
        }  // ↳ Ende der Keimung am Boden.
        if(spreadHeads)m.Dandelions=tomorrow;  // ↳ Gemeinsam für alle Grundstücke wechseln, auch beim Flug über eine Parzellengrenze.
        if(F.Date==F.Options.Length)EnvironmentBook().Seasons++;  // ↳ Erhöht EnvironmentBook().Seasons um eins, falls F.Date==F.Options.Length
        GroundRevision++;CoverRevision++;climate=null;  // ↳ Erhöht GroundRevision um eins
        return invaded;  // ↳ Keine dauerhafte Vormerkung nach der Wachstumsnacht.
    }  // ↳ Ende von LandscapeNight
}  // ↳ Ende von Valley
