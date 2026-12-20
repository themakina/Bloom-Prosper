using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static System.Math;  // ↳ Importiert System.Math

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Die zusätzlichen Holzlager entstehen erst beim ersten Astfall ihrer Art.  // ↳ Alte Wiesen behalten ihre vorhandene Streu ohne rückwirkende Aufteilung.
// There are no scene nodes or references to renderer time in the save file.
public sealed class GroundCover  // ↳ Definiert die Klasse GroundCover
{  // ↳ Beginn von GroundCover
    public byte[] Grass=Enumerable.Repeat((byte)168,Cell.Count).ToArray();  // ↳ Initialisiert Grass mit ein Array aus Enumerable.Repeat((byte)168,Cell.Count)
    public byte[] Flowers=Enumerable.Repeat((byte)128,Cell.Count).ToArray();  // ↳ Initialisiert Flowers mit ein Array aus Enumerable.Repeat((byte)128,Cell.Count)
    public byte[] Wood=new byte[Cell.Count],Litter=new byte[Cell.Count],  // ↳ Legt Wood, Litter, Humus, Compaction, Tracks, Moss vom Typ byte[] an
        Humus=new byte[Cell.Count],Compaction=new byte[Cell.Count],Tracks=new byte[Cell.Count],Moss=new byte[Cell.Count];  // ↳ Ergänzt das Feld Wood
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public byte[]? OrchardWood,LeafWood;  // ↳ Abgefallene Zweige getrennt von lebendem Aufwuchs und verwehbarem Laub führen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public byte[]? Dandelions;  // ↳ 0 Grundwiese, 1 angeflogene Blüte, 2 Pusteblume.
    [JsonIgnore] internal bool Valid=>new[]{Grass,Flowers,Wood,Litter,Humus,Compaction,Tracks,Moss}.All(a=>a is {Length:Cell.Count})&&  // ↳ Die acht ursprünglichen Raster bleiben verpflichtend.
        (Dandelions==null||Dandelions.Length==Cell.Count&&Dandelions.All(stage=>stage<=2))&&  // ↳ Keine erfundenen Reifestufen oder Teilkarten.
        OrchardWood is null or {Length:Cell.Count}&&LeafWood is null or {Length:Cell.Count};  // ↳ Auch optionale Lager müssen die ganze Karte abdecken.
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
    public static float BrushHeight(int age)=>age<10?0:MathF.Min(3.24f,.148f+.015f*age);  // ↳ BrushHeight liefert je nach age<10 entweder 0 oder MathF.Min(3.24f,…
    public bool Cuttable=>Height>=40||Flowers>46||Shrubs>3;  // ↳ Cuttable liefert Height>=40||Flowers>46||Shrubs>3
    public float Cover=>Math.Clamp(Height/168f*(1-Tracks*.0026f),.085f,1.4f);  // ↳ Cover liefert den begrenzten Wert aus (Height/168f*(1-Tracks*.0026f),.085f,1.4f)
    public float Bloom=>Math.Clamp(Flowers/128f*(1-Tracks*.003f),0,1.4f);  // ↳ Bloom liefert den begrenzten Wert aus (Flowers/128f*(1-Tracks*.003f),0,1.4f)
    public static Vegetation Initial=>new(168,128,0,0,0,0,0);  // ↳ Initial liefert eine neue Instanz mit (168,128,0,0,0,0,0)
}  // ↳ Ende von Vegetation

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public int GroundRevision {get;private set;}  // ↳ Definiert die Eigenschaft GroundRevision vom Typ int
    public int CoverRevision {get;private set;}  // ↳ Definiert die Eigenschaft CoverRevision vom Typ int
    GroundCover LandMemory()=>EnvironmentBook().Land??=new();  // ↳ LandMemory liefert EnvironmentBook().Land??=new()

    public Vegetation FloraAt(Cell p)  // ↳ Definiert FloraAt mit Rückgabetyp Vegetation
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
        if(at?.Pavers==true||at?.Solid==true)return;  // ↳ Beendet den Aufruf, falls at?.Pavers==true||at?.Solid==true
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
    Result CutSelection(Cell c,int mask)  // ↳ Definiert CutSelection mit Rückgabetyp Result
    {  // ↳ Beginn von CutSelection
        if(!MeadowAllowed(c))return Result.No("Nur die freie eigene Wiese mähen. Ein- und Ausgänge bleiben frei.");  // ↳ Liefert Result.No("Nur die freie eigene Wiese…, falls !MeadowAllowed(c)
        int count=0;  // ↳ Initialisiert count mit 0
        foreach(var p in CuttingArea(c)){  // ↳ Verarbeitet jedes p aus CuttingArea(c)
            if((mask&CutBit(c,p))==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls (mask&CutBit(c,p))==0
            var m=LandMemory();  // ↳ Initialisiert m mit LandMemory()
            int i=p.Index;  // ↳ Initialisiert i mit p.Index
            m.Litter[i]=ByteRange(m.Litter[i]+m.Grass[i]/8+m.Wood[i]/3);  // ↳ Setzt m.Litter[i] auf ByteRange(m.Litter[i]+m.Grass[i]/8+m.Wood…
            if(m.Dandelions!=null)m.Dandelions[i]=0;  // ↳ Die Mahd entfernt auch angeflogene Rosetten und reife Samen.
            m.Grass[i]=23;m.Flowers[i]=9;m.Wood[i]=0;count++;  // ↳ Setzt m.Grass[i] auf 23
        }  // ↳ Ende von Schleife über CuttingArea(c)
        if(count==0)return Result.No("Hier ist die Wiese bereits kurz.");  // ↳ Liefert Result.No("Hier ist die Wiese bereits kurz…, falls count==0
        GroundRevision++;CoverRevision++;climate=null;Revision++;  // ↳ Erhöht GroundRevision um eins
        return Result.Yes($"{count} m² gemäht · Schnittgut bleibt als Mulch liegen.");  // ↳ Liefert Result.Yes($"{count} m² gemäht ·…
    }  // ↳ Ende von CutSelection

    internal HashSet<int>? LandscapeNight()  // ↳ Liefert einmalig die vom Samenflug erreichten Freilandbeete.
    {  // ↳ Beginn von LandscapeNight
        var rules=Nature;  // ↳ Initialisiert rules mit Nature
        if(rules.Fallow==0&&rules.Spread==0&&Diary.Nature?.Land==null)return null;  // ↳ Beendet den Aufruf, falls rules.Fallow==0&&rules.Spread==0&&Diary…
        var m=LandMemory();  // ↳ Initialisiert m mit LandMemory()
        // Restrict succession to the private parcel. Existing accesses, all
        // buildings, occupied cells and protected land have priority.
        const byte occupied=1,verge=2,gate=4,seedTree=8,water=16,animal=32,orchard=64,leaf=128;  // ↳ Legt occupied, verge, gate, seedTree, water, animal vom Typ byte an
        var mask=new byte[Cell.Count];  // ↳ Initialisiert mask mit new byte[Cell.Count]
        foreach(var s in S.Sites){  // ↳ Verarbeitet jedes s aus S.Sites
            foreach(var p in s.Cells())if(p.Inside){  // ↳ Verarbeitet jedes p aus s.Cells()
                mask[p.Index]|=s.Kind=="path"&&!s.Pavers?verge:occupied;  // ↳ Aktualisiert mask[p.Index] über |= mit s.Kind=="path"&&!s…
                if(s.Kind is "wood" or "apple" or "border" or "pot")mask[p.Index]|=seedTree;  // ↳ Aktualisiert mask[p.Index] über |= mit seedTree, falls s.Kind is "wood" or "apple" or "border"…
                if(s.Kind=="apple")mask[p.Index]|=orchard;  // ↳ Alle Obstbaumarten tragen zum Obstholz bei.
                if(s.Kind=="wood")mask[p.Index]|=leaf;  // ↳ Töpfe, Hecken und junger Aufwuchs bleiben bei gewöhnlicher Streu.
                if(s.Kind is "pond" or "lake")mask[p.Index]|=water;  // ↳ Aktualisiert mask[p.Index] über |= mit water, falls s.Kind is "pond" or "lake"
                if(s.Kind=="coop")mask[p.Index]|=animal;  // ↳ Aktualisiert mask[p.Index] über |= mit animal, falls s.Kind=="coop"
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
        var air=rules.Spread>0?Climate:null;  // ↳ Initialisiert air mit je nach rules.Spread>0 entweder Climate oder null
        (int X,int Z) Heading(Cell p)=>air==null||!p.Inside?(dx,dz):air.Step(p.Index,flow);  // ↳ Definiert die lokale Funktion Heading
        if(air!=null&&F.Weather!="snow"&&SnowCover<=0)LeafDrift(flow,rules.Spread,F.Weather=="rain");  // ↳ Ruft LeafDrift auf, falls air!=null&&F.Weather!="snow"&&SnowCover<…
        bool spreadHeads=rules.Spread>=2&&!cold&&SnowCover<=0;  // ↳ Die einfache Wiese behält ihre feste Verteilung.
        byte[]? tomorrow=spreadHeads?new byte[Cell.Count]:null;  // ↳ Neue Blüten dürfen im selben Schritt keine Samen aussenden.
        HashSet<int>? invaded=null;  // ↳ Pro Beet höchstens ein Eintrag in die gewöhnliche Unkrautprüfung.
        void Scatter(Cell c,int i){  // ↳ Ein Samenstand wartet auf trockenes Wetter und folgt dann der lokalen Strömung.
            if(m.Dandelions?[i]!=2||rain){tomorrow![i]=2;return;}  // ↳ Eine Nacht bis zur Pusteblume, bei Regen bleibt sie stehen.
            var (x,z)=Heading(c);var target=c.Offset(x,z);  // ↳ Erste Zelle in Windrichtung wie bei der übrigen Wiese.
            if(target==c||!target.Inside||Land(target)?.Owner!=0)return;  // ↳ Kein Eintrag jenseits der Hofgrenze.
            int j=target.Index;  // ↳ Grundstück und Zelle wurden vor dem Zugriff geprüft.
            if((mask[j]&occupied)!=0){  // ↳ Nur ein bodennahes bepflanztes Freilandbeet ist ein Konkurrent.
                if(F.Options.Weeds&&At(target) is {Kind:"bed",Owner:0,Raised:false} bed&&F.Find(bed.Id) is {Crop.Length:>0,Ready:false})  // ↳ Die normale Wachstumsprüfung entscheidet später über das Auflaufen.
                    (invaded??=[]).Add(bed.Id);  // ↳ Mehrere Quellen erhöhen weder Zahl noch Schaden eines einzelnen Beets.
                return;  // ↳ Gebäude werden nicht übersprungen.
            }  // ↳ Ende der Beetgrenze.
            if((mask[j]&(gate|verge))!=0||prevFlowers[j]<=46||prevWood[j]>=10||m.Grass[j]<=72)return;  // ↳ Keine Rosette im Weg, im frisch gemähten Rasen oder unter Gebüsch.
            if(Wind.Noise(S.Seed,target.X,target.Z,120)<1f/32||m.Dandelions?[j]>0)return;  // ↳ Eine schon vorhandene Pflanze behält ihren eigenen Zyklus.
            tomorrow![j]=1;  // ↳ Die angeflogene Generation blüht frühestens am nächsten Tag.
        }  // ↳ Ende des Samenflugs.
        if(spreadHeads){  // ↳ Vor jeder Vegetationsänderung alle Quellen und Ziele am selben Abend prüfen.
            foreach(var plot in S.Land.Where(p=>p.Owner==0)){  // ↳ Nur eigenes Land kann Samen liefern.
                int west=plot.Key.X*24-12,top=plot.Key.Z*24-12;  // ↳ Entspricht dem Grundstück des Wachstumsdurchgangs.
                for(int z=top;z<top+24;z++)for(int x=west;x<west+24;x++){  // ↳ Die Reihenfolge spielt für den Zielzustand keine Rolle.
                    Cell cell=new(x,z);  // ↳ Weltkoordinaten wie in der Standortkarte.
                    if(DandelionAt(cell))Scatter(cell,cell.Index);  // ↳ Ernte, Mahd und Überbauung werden vor dem Flug berücksichtigt.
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
                    m.Wood[i]=m.Moss[i]=0;  // ↳ Setzt m.Wood[i] auf m.Moss[i]=0
                    if((mask[i]&gate)!=0)m.Grass[i]=Min(m.Grass[i],(byte)126);  // ↳ Setzt m.Grass[i] auf Min(m.Grass[i],(byte)126), falls (mask[i]&gate)!=0
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung (mask[i]&(occupied|gate))!=0
                bool path=(mask[i]&verge)!=0;  // ↳ Initialisiert path mit (mask[i]&verge)!=0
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
                if(F.Season==2&&trees)litter+=7;  // ↳ Ergänzt litter um 7, falls F.Season==2&&trees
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
                if(load>103)cover=Max(21,cover-load/22);  // ↳ Setzt cover auf Max(21,cover-load/22), falls load>103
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
                bool start=trees||Wind.Noise(S.Seed,x,z,127)<.078f;  // ↳ Initialisiert start mit trees||Wind.Noise(S.Seed,x,z,127)<.078f
                if(!path&&rules.Fallow>0&&rules.Spread>0&&cover>184&&start&&load<12&&!cold&&roll<.36f)  // ↳ Setzt m.Wood[i] auf ByteRange(m.Wood[i]+rules.Fallow), falls !path&&rules.Fallow>0&&rules…
                    m.Wood[i]=ByteRange(m.Wood[i]+rules.Fallow);  // ↳ Setzt m.Wood[i] auf ByteRange(m.Wood[i]+rules.Fallow)
                if(load>=60||path)m.Wood[i]=ByteRange(m.Wood[i]-12);  // ↳ Setzt m.Wood[i] auf ByteRange(m.Wood[i]-12), falls load>=60||path
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über S.Land
        if(spreadHeads)m.Dandelions=tomorrow;  // ↳ Gemeinsam für alle Grundstücke wechseln, auch beim Flug über eine Parzellengrenze.
        if(F.Date==F.Options.Length)EnvironmentBook().Seasons++;  // ↳ Erhöht EnvironmentBook().Seasons um eins, falls F.Date==F.Options.Length
        GroundRevision++;CoverRevision++;climate=null;  // ↳ Erhöht GroundRevision um eins
        return invaded;  // ↳ Keine dauerhafte Vormerkung nach der Wachstumsnacht.
    }  // ↳ Ende von LandscapeNight
}  // ↳ Ende von Valley
