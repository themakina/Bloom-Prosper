using Bloom;  // ↳ Importiert Bloom
using static System.Math;  // ↳ Importiert System.Math
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Fixed four-byte record per planting position. Height and water stress may
// recover. Necrosis remains on the older tissue. Decay is irreversible.
public readonly record struct Shoot(int Height,int Stress,int Necrosis,int Decay)  // ↳ Definiert den Datensatz Shoot
{  // ↳ Beginn von Shoot
    public bool Dead=>Decay>0;  // ↳ Dead liefert Decay>0
    public static Shoot Normal=>new(100,0,0,0);  // ↳ Normal liefert eine neue Instanz mit (100,0,0,0)
    internal static Shoot Read(byte[] data,int i)=>new(data[4*i],data[4*i+1],data[4*i+2],data[4*i+3]);  // ↳ Read liefert eine neue Instanz mit (data[4*i],data[4*i+1],data[4*i+2],data…
    internal void Store(byte[] data,int i){  // ↳ Definiert die Aktion Store
        data[4*i]=(byte)Height;data[4*i+1]=(byte)Stress;  // ↳ Setzt data[4*i] auf (byte)Height
        data[4*i+2]=(byte)Necrosis;data[4*i+3]=(byte)Decay;  // ↳ Setzt data[4*i+2] auf (byte)Necrosis
    }  // ↳ Ende von Store
    internal bool Valid=>Height is >=42 and <=124&&Stress<=100&&Necrosis<=100&&Decay<=100&&(!Dead||Necrosis==100);  // ↳ Valid liefert Height is >=42 and <=124&&Stress<…
}  // ↳ Ende von Shoot

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public Shoot Specimen(Tile bed,int index)  // ↳ Definiert Specimen mit Rückgabetyp Shoot
    {  // ↳ Beginn von Specimen
        if(bed.Crop==""||(uint)index>=Planting.For(bed).Plants)throw new ArgumentOutOfRangeException(nameof(index));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls bed.Crop==""||(uint)index>=Planting.For…
        return History(bed)?.Shoots is {} list?Shoot.Read(list,index):Shoot.Normal;  // ↳ Liefert je nach History(bed)?.Shoots is… entweder Shoot.Read(list… oder Shoot.Normal
    }  // ↳ Ende von Specimen

    // The greenhouse contains the same two-metre crop tray, with its own air.
    public Cell RootLocation(Tile t,int number)  // ↳ Definiert RootLocation mit Rückgabetyp Cell
    {  // ↳ Beginn von RootLocation
        var b=By(t.Id)!;  // ↳ Initialisiert b mit By(t.Id)!
        if(History(t)?.Positions is {} positions&&positions.TryGetValue(number,out var at))  // ↳ Prüft die Bedingung (History(t)?.Positions is {}…
            return new((int)Floor(b.X+at.East/100d),(int)Floor(b.Z+at.South/100d));  // ↳ Bezieht Licht, Wind und Bodentemperatur aus dem tatsächlich gewählten Wurzelfeld.
        var spacing=Planting.For(t);  // ↳ Initialisiert spacing mit Planting.For(t)
        if(b.Form is {} shape){  // ↳ Führt den Zweig aus, wenn b.Form is {} shape
            var root=shape.Roots(spacing.Plants)[number];  // ↳ Initialisiert root mit shape.Roots(spacing.Plants)[number]
            return new((int)Floor(root.X),(int)Floor(root.Y));  // ↳ Liefert eine neue Instanz mit ((int)Floor(root.X),(int)Floor(root.Y))
        }  // ↳ Ende von Bedingung b.Form is {} shape
        float u=((number%spacing.Across+.5f)/spacing.Across-.5f)*1.77f;  // ↳ Initialisiert u mit ((number%spacing.Across+.5f)/spacing…
        float v=((number/spacing.Across+.5f)/spacing.Rows-.5f)*1.76f;  // ↳ Initialisiert v mit ((number/spacing.Across+.5f)/spacing.Rows-…
        double theta=PI/180*b.Degrees;  // ↳ Initialisiert theta mit PI/180*b.Degrees
        return new((int)Floor(b.X+u*Cos(theta)-v*Sin(theta)),(int)Floor(b.Z+v*Cos(theta)+u*Sin(theta)));  // ↳ Liefert eine neue Instanz mit ((int)Floor(b.X+u*Cos(theta)-v*Sin(theta))…
    }  // ↳ Ende von RootLocation

    internal static bool ValidShoots(Tile bed,byte[]? data)  // ↳ Definiert ValidShoots mit Rückgabetyp bool
    {  // ↳ Beginn von ValidShoots
        if(data==null)return true;  // ↳ Liefert true, falls data==null
        if(!Planting.Valid(bed.Density)||!Content.Crop(bed.Crop))return false;  // ↳ Liefert false, falls !Planting.Valid(bed.Density)||!Content…
        int capacity=Planting.For(Content.Goods[bed.Crop],bed.Density).On(bed.SquareMetres).Plants;  // ↳ Prüft die Kapazität vor der Verwendung gespeicherter Zahlen.
        if((uint)bed.SpotCount>capacity||bed.SpotCount!=0&&bed.Density!=0)return false;  // ↳ Schließt negative, überzählige und verdichtete Setzpunkte aus.
        int n=bed.SpotCount==0?capacity:bed.SpotCount;  // ↳ Jeder vorhandene Wurzelplatz erhält genau einen Zustand.
        if(data.Length!=n*4)return false;  // ↳ Liefert false, falls data.Length!=n*4
        int living=0;  // ↳ Initialisiert living mit 0
        for(int i=0;i<n;i++){  // ↳ Wiederholt den Schritt, solange i<n
            var shoot=Shoot.Read(data,i);  // ↳ Initialisiert shoot mit Shoot.Read(data,i)
            if(!shoot.Valid)return false;  // ↳ Liefert false, falls !shoot.Valid
            if(!shoot.Dead)living++;  // ↳ Erhöht living um eins, falls !shoot.Dead
        }  // ↳ Ende von Zählschleife
        return living>0;  // ↳ Liefert living>0
    }  // ↳ Ende von ValidShoots

    // Snapshot the common stand before changing any cell. Material returned
    // by a dead plant is recycled at the next soil update.
    int DevelopShoots(Tile t,PlantHistory history,BedSample input,int damage)  // ↳ Definiert DevelopShoots mit Rückgabetyp int
    {  // ↳ Beginn von DevelopShoots
        var layout=Planting.For(t);  // ↳ Initialisiert layout mit Planting.For(t)
        int count=layout.Plants,dead=0;  // ↳ Legt count, dead vom Typ int an
        var data=history.Shoots??=new byte[4*count];  // ↳ Initialisiert data mit history.Shoots??=new byte[4*count]
        var site=By(t.Id)!;  // ↳ Initialisiert site mit By(t.Id)!
        int hardy=Min(count-1,(int)(Wind.Noise(S.Seed,t.Id,history.Started)*count));  // ↳ Initialisiert hardy mit Min(count-1,(int)(Wind.Noise(S.Seed,t.Id…
        int added=0;  // ↳ Initialisiert added mit 0
        Dictionary<Cell,(LocalClimate air,LocalWind blow)> conditions=[];  // ↳ Initialisiert conditions mit []
        // Every plant meets the air of its own square metre at crown height.
        var gale=WindLoadOn(t);  // ↳ Initialisiert gale mit WindLoadOn(t)
        var roots=!t.Ready&&count>1&&(input.Causes&Injury.Nutrition)!=0?RootPressure(t,data):null;  // ↳ Berechnet Konkurrenz nur bei Nährstoffmangel vor der Reife.
        bool storm=(history.Causes&Injury.Storm)!=0;  // ↳ Initialisiert storm mit (history.Causes&Injury.Storm)!=0
        for(int i=0;i<count;i++){  // ↳ Wiederholt den Schritt, solange i<count
            var root=RootLocation(t,i);  // ↳ Initialisiert root mit RootLocation(t,i)
            if(!root.Inside)root=CentreOf(site);  // ↳ Setzt root auf CentreOf(site), falls !root.Inside
            if(!conditions.TryGetValue(root,out var weather)){  // ↳ Führt den Zweig aus, wenn !conditions.TryGetValue(root,out var…
                var wind=Climate.WindAt(root,DayWind,t.Id,site.Kind=="glass",gale.Crown);  // ↳ Initialisiert wind mit Climate.WindAt(root,DayWind,t.Id,site.Kind…
                conditions[root]=weather=(Climate.At(root,t.Id,site.Kind=="glass"),wind);  // ↳ Setzt conditions[root] auf weather=(Climate.At(root,t.Id,site.Kind=…
            }  // ↳ Ende von Bedingung !conditions.TryGetValue(root,out…
            var micro=weather.air;  // ↳ Initialisiert micro mit weather.air
            if(site.Kind=="glass")micro=GlassRow(site,layout,i,micro);  // ↳ Unter ausgezogenem Gewebe erhält die Reihe weniger Licht als das Hausmittel (BP-045.07).
            var old=data[i*4]==0?Shoot.Normal:Shoot.Read(data,i);  // ↳ Initialisiert old mit je nach data[i*4]==0 entweder Shoot.Normal oder Shoot.Read(data,i…
            if(old.Dead){  // ↳ Führt den Zweig aus, wenn old.Dead
                int next=Min(100,old.Decay+(micro.GroundTemperature<2?0:micro.Rain>1?12:5));  // ↳ Initialisiert next mit Min(100,old.Decay+(micro…
                if(next>old.Decay)Decompose(root,next-old.Decay);  // ↳ Ruft Decompose auf, falls next>old.Decay
                (old with{Decay=next}).Store(data,i);dead++;continue;  // ↳ Ruft Store auf
            }  // ↳ Ende von Bedingung old.Dead
            float gene=Wind.Noise(S.Seed,t.Id,i,history.Started);  // ↳ Initialisiert gene mit Wind.Noise(S.Seed,t.Id,i,history.Started)
            float tendency=Wind.Noise(S.Seed,i,371+t.Id,history.Started);  // ↳ Initialisiert tendency mit Wind.Noise(S.Seed,i,371+t.Id,history…
            var ground=FloraAt(root);  // ↳ Initialisiert ground mit FloraAt(root)
            bool edge=i%layout.Across==0||i%layout.Across==layout.Across-1||i<layout.Across||i>=count-layout.Across;  // ↳ Initialisiert edge mit i%layout.Across==0||i%layout.Across=…
            float pressure=Max(0,input.Range.Hours-micro.SunHours)*1.26f+ground.Compaction*.034f;  // ↳ Initialisiert pressure mit Max(0,input.Range.Hours-micro.SunHours)*1…
            pressure+=Max(0,weather.blow.Speed-.7f*gale.Plant.Strain)*.63f+(edge?0:Max(0,t.Density)*4);  // ↳ Ergänzt pressure um Max(0,weather.blow.Speed-…
            pressure+=roots?[i]??0;  // ↳ Belastet nur die betroffenen Einzelpflanzen, ohne den Vorrat erneut zu mindern.
            int stress=Clamp((int)Round(old.Stress*.51f+history.Stress*(.59f-.15f*gene)+pressure),0,100);  // ↳ Initialisiert stress mit Clamp((int)Round(old.Stress*.51f+history…
            // The further a gust goes beyond what the species bears, the more
            // tissue it tears. The outer rows take it, the stand behind is calmer.
            float exposed=storm?Clamp(weather.blow.Gust/gale.Plant.Lodge,.6f,1.6f)*(edge?1.12f:.94f):1;  // ↳ Initialisiert exposed mit je nach storm entweder Clamp(weather… oder 1
            int injured=Min(100,old.Necrosis+(int)Round(damage*(.68f+.62f*tendency)*exposed));  // ↳ Initialisiert injured mit Min(100,old.Necrosis+(int)Round(damage*(…
            float target=91+19*gene+Min(6,micro.SunHours*.43f)+ground.Humus*.02f+(edge?1.7f:0)  // ↳ Initialisiert target mit 91+19*gene+Min(6,micro.SunHours*.43f)…
                -stress*.21f-injured*.21f-.74f*pressure+(history.SeedGrade-1)*2;  // ↳ Ergänzt den Wert für target
            int growth=Clamp((int)Round(old.Height*.61f+target*.39f),42,124);  // ↳ Initialisiert growth mit Clamp((int)Round(old.Height*.61f+target*…
            // Keep at least one productive crown. No booked fruit or seed
            // disappears. Even the strongest rule preserves the basic harvest.
            bool severe=Nature.Damage==3&&!t.Ready&&i!=hardy&&injured>=90&&stress>=86&&  // ↳ Initialisiert severe mit Nature.Damage==3&&!t.Ready&&i!…
                (history.WaterDeficit>=5||history.StormDays>=3||history.Infection>=94);  // ↳ Ergänzt den Wert für severe
            if(severe){  // ↳ Führt den Zweig aus, wenn severe
                new Shoot(growth,100,100,1).Store(data,i);  // ↳ Ruft Store auf
                dead++;added++;  // ↳ Erhöht dead um eins
            }else new Shoot(growth,stress,injured,0).Store(data,i);  // ↳ Ende von Bedingung severe
        }  // ↳ Ende von Zählschleife
        if(added>0)F.Log.Events.Add($"Beet {t.Id} · {(added==1?"1 Pflanze":$"{added} Pflanzen")} abgestorben. Ursache und verbleibende Ernte unter Vegetation → Bestand.");  // ↳ Meldet abgestorbene Pflanzen je Beet mit passender Einzahl (BP-105.06).
        return dead;  // ↳ Liefert dead
    }  // ↳ Ende von DevelopShoots

    void Decompose(Cell root,int amount)  // ↳ Definiert die Aktion Decompose
    {  // ↳ Beginn von Decompose
        var land=LandMemory();  // ↳ Initialisiert land mit LandMemory()
        int i=root.Index;  // ↳ Initialisiert i mit root.Index
        land.Litter[i]=ByteRange(land.Litter[i]+amount/2);  // ↳ Setzt land.Litter[i] auf ByteRange(land.Litter[i]+amount/2)
        land.Humus[i]=ByteRange(land.Humus[i]+Max(1,amount/6));  // ↳ Setzt land.Humus[i] auf ByteRange(land.Humus[i]+Max(1,amount/6))
    }  // ↳ Ende von Decompose
}  // ↳ Ende von Valley
