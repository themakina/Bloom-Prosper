using System.Text.Json.Serialization;
using Bloom;
using static System.Math;

namespace Tal;

// Eight bounded raster layers, independently serialised as compact byte arrays.
// There are no scene nodes or references to renderer time in the save file.
public sealed class GroundCover
{
    public byte[] Grass=Enumerable.Repeat((byte)168,Cell.Count).ToArray();
    public byte[] Flowers=Enumerable.Repeat((byte)128,Cell.Count).ToArray();
    public byte[] Wood=new byte[Cell.Count],Litter=new byte[Cell.Count],
        Humus=new byte[Cell.Count],Compaction=new byte[Cell.Count],Tracks=new byte[Cell.Count],Moss=new byte[Cell.Count];
    [JsonIgnore] internal bool Valid=>new[]{Grass,Flowers,Wood,Litter,Humus,Compaction,Tracks,Moss}.All(a=>a is {Length:Cell.Count});
}

public readonly record struct Vegetation(int Height,int Flowers,int Shrubs,int Litter,int Humus,int Compaction,int Tracks,int Moss=0)
{
    public static float BrushHeight(int age)=>age<10?0:MathF.Min(3.24f,.148f+.015f*age);
    public bool Cuttable=>Height>=40||Flowers>46||Shrubs>3;
    public float Cover=>Math.Clamp(Height/168f*(1-Tracks*.0026f),.085f,1.4f);
    public float Bloom=>Math.Clamp(Flowers/128f*(1-Tracks*.003f),0,1.4f);
    public static Vegetation Initial=>new(168,128,0,0,0,0,0);
}

public sealed partial class Valley
{
    public int GroundRevision {get;private set;}
    public int CoverRevision {get;private set;}
    GroundCover LandMemory()=>EnvironmentBook().Land??=new();

    public Vegetation FloraAt(Cell p)
    {
        if(!p.Inside||Diary.Nature?.Land is not {} m)return Vegetation.Initial;
        int i=p.Index;
        return new(m.Grass[i],m.Flowers[i],m.Wood[i],m.Litter[i],m.Humus[i],m.Compaction[i],m.Tracks[i],m.Moss[i]);
    }
    static byte ByteRange(int n)=>(byte)Clamp(n,0,255);

    // Called on arrival at a whole cell, never on an interpolated animation frame.
    internal void Traffic(Agent a,Cell p)
    {
        if(!p.Inside||Nature.Traffic==0||Land(p)?.Owner!=0)return;
        var at=At(p);
        if(at?.Pavers==true||at?.Solid==true)return;
        bool wheel=a==Player&&HasBarrow&&WheelHolder==null&&(S.Payload!=null||
            a.Jobs.FirstOrDefault()?.Tool is "harvest" or "collect_goods" or "sell" or "handout" or "unload")||WheelHolder?.Body==a;
        var m=LandMemory();int i=p.Index;
        int weight=wheel?33:a.Id>1?7:13;
        m.Tracks[i]=ByteRange(m.Tracks[i]+weight);
        if(Nature.Traffic>1&&(wheel||m.Tracks[i]>84)){
            m.Compaction[i]=ByteRange(m.Compaction[i]+(Nature.Traffic-1)*(wheel?8:2));
            if(wheel&&Nature.Damage>0&&at?.Grows==true&&F.Find(at.Id) is {Crop.Length:>0,Ready:false} t){
                var r=PlantState(t);
                r.Wheel=Min(100,r.Wheel+12*Nature.Traffic);
            }
        }
        GroundRevision++;
    }

    public bool MeadowAllowed(Cell c)
        =>c.Inside&&Land(c)?.Owner==0&&At(c)==null&&!S.Sites.Any(s=>s.Entrance&&s.Door==c);

    public IEnumerable<Cell> CuttingArea(Cell c)
    {
        for(int x=-1;x<=1;x++)for(int z=-1;z<=1;z++){
            var p=c.Offset(x,z);
            if(MeadowAllowed(p)&&FloraAt(p).Cuttable)yield return p;
        }
    }

    internal Result CutGrass(Cell c)=>CutSelection(c,511);
    Result CutSelection(Cell c,int mask)
    {
        if(!MeadowAllowed(c))return Result.No("Nur die freie eigene Wiese mähen. Ein- und Ausgänge bleiben frei.");
        int count=0;
        foreach(var p in CuttingArea(c)){
            if((mask&CutBit(c,p))==0)continue;
            var m=LandMemory();
            int i=p.Index;
            m.Litter[i]=ByteRange(m.Litter[i]+m.Grass[i]/8+m.Wood[i]/3);
            m.Grass[i]=23;m.Flowers[i]=9;m.Wood[i]=0;count++;
        }
        if(count==0)return Result.No("Hier ist die Wiese bereits kurz.");
        GroundRevision++;CoverRevision++;climate=null;Revision++;
        return Result.Yes($"{count} m² gemäht · Schnittgut bleibt als Mulch liegen.");
    }

    internal void LandscapeNight()
    {
        var rules=Nature;
        if(rules.Fallow==0&&rules.Spread==0&&Diary.Nature?.Land==null)return;
        var m=LandMemory();
        // Restrict succession to the private parcel. Existing accesses, all
        // buildings, occupied cells and protected land have priority.
        const byte occupied=1,verge=2,gate=4,seedTree=8,water=16,animal=32;
        var mask=new byte[Cell.Count];
        foreach(var s in S.Sites){
            foreach(var p in s.Cells())if(p.Inside){
                mask[p.Index]|=s.Kind=="path"&&!s.Pavers?verge:occupied;
                if(s.Kind is "wood" or "apple" or "border" or "pot")mask[p.Index]|=seedTree;
                if(s.Kind is "pond" or "lake")mask[p.Index]|=water;
                if(s.Kind=="coop")mask[p.Index]|=animal;
            }
            if(s.Entrance&&s.Door.Inside)mask[s.Door.Index]|=gate;
        }
        var prevFlowers=(byte[])m.Flowers.Clone();
        var prevWood=(byte[])m.Wood.Clone();
        var flow=Wind.At(S.Seed,F.Day,F.Weather,14);
        int dx=(int)Round(flow.X),dz=(int)Round(flow.Z);
        bool cold=F.Season==3||F.Weather=="snow",rain=F.Weather=="rain";
        // Each field is as wet as its own ground: shade, the shore and damp
        // corners keep moss, grass and rotting leaves going after the open
        // meadow has dried, a sunny gravel track stops first.
        // The grid is read before the night changes the brush.
        if(!cold&&!rain)_=Climate;
        bool Wet(Cell p)=>rain||(GroundMoisture(p)??S.Water.OpenGround)>25;
        // Seeds and leaves travel with the air of each place: around a
        // house, through a gap, back towards the wall in its lee.
        var air=rules.Spread>0?Climate:null;
        (int X,int Z) Heading(Cell p)=>air==null||!p.Inside?(dx,dz):air.Step(p.Index,flow);
        if(air!=null&&F.Weather!="snow"&&SnowCover<=0)LeafDrift(flow,rules.Spread,F.Weather=="rain");
        int dryRate=F.Season==1&&F.Weather=="sun"?2:F.Season==0?6:4;
        foreach(var plot in S.Land){
            if(plot.Owner!=0)continue;
            int left=plot.Key.X*24-12,north=plot.Key.Z*24-12;
            for(int z=north;z<north+24;z++)for(int x=left;x<left+24;x++){
                var c=new Cell(x,z);
                int i=c.Index;
                int load=m.Tracks[i];
                bool wet=!cold&&Wet(c);
                int rate=cold?0:wet?10:dryRate;
                m.Tracks[i]=ByteRange(load-(cold?2:wet?12:7));
                if(m.Compaction[i]>0&&load<30&&F.Day%3==0)m.Compaction[i]--;
                if((mask[i]&(occupied|gate))!=0){
                    m.Wood[i]=m.Moss[i]=0;
                    if((mask[i]&gate)!=0)m.Grass[i]=Min(m.Grass[i],(byte)126);
                    continue;
                }
                bool path=(mask[i]&verge)!=0;
                int cover=m.Grass[i],litter=m.Litter[i];
                float roll=Wind.Noise(S.Seed,x,z,F.Day);
                bool trees=false,pond=false,animals=false;
                int petals=0;
                var (hx,hz)=Heading(c);
                var first=c.Offset(-hx,-hz);
                var (kx,kz)=Heading(first);
                for(int j=0;j<6;j++){
                    var at=j switch{0=>first,1=>first.Offset(-kx,-kz),
                        2=>c.Offset(1,0),3=>c.Offset(-1,0),4=>c.Offset(0,1),_=>c.Offset(0,-1)};
                    if(!at.Inside||Plot(at)!=plot.Key)continue;
                    int b=at.Index;
                    trees|=(mask[b]&seedTree)!=0||prevWood[b]>115;
                    pond|=(mask[b]&water)!=0;animals|=(mask[b]&animal)!=0;
                    if(j<2||pond||animals)petals=Max(petals,prevFlowers[b]);
                }
                if(!cold){
                    int colonise=(trees||pond?3:wet?1:0)*rules.Spread;
                    int loss=load/16+(F.Weather=="sun"&&!pond&&!trees?3:0);
                    m.Moss[i]=ByteRange(m.Moss[i]+(wet||pond||trees?colonise:0)-loss);
                }
                if(F.Season==2&&trees)litter+=7;
                if(cold&&trees&&roll<.03f)litter+=18;
                if(litter>0&&!cold){
                    int n=Min(wet?6:2,litter);
                    litter-=n;m.Humus[i]=ByteRange(m.Humus[i]+(n+1)/2);
                }
                m.Litter[i]=ByteRange(litter);
                if(load>103)cover=Max(21,cover-load/22);
                int max=path?114:Min(255,168+rules.Fallow*29);
                if(load<70&&cover<max&&!cold){
                    int growth=rate+(pond?2:0)+m.Humus[i]/70;
                    growth=Max(1,growth*(255-m.Compaction[i])/255);
                    if(cover>=168||path)growth=rules.Fallow*growth/3;
                    cover=Min(max,cover+growth);
                }
                if(path)cover=Min(cover,110);
                m.Grass[i]=ByteRange(cover);
                if(!cold&&cover>72&&load<61){
                    int spread=rules.Spread*(1+(petals>145?1:0)+(animals||pond?1:0));
                    int natural=prevFlowers[i]<128?2:0;
                    if(roll<.48f||natural>0)m.Flowers[i]=ByteRange(prevFlowers[i]+spread+natural);
                }
                if(load>=61||path)m.Flowers[i]=ByteRange(m.Flowers[i]-7);
                bool start=trees||Wind.Noise(S.Seed,x,z,127)<.078f;
                if(!path&&rules.Fallow>0&&rules.Spread>0&&cover>184&&start&&load<12&&!cold&&roll<.36f)
                    m.Wood[i]=ByteRange(m.Wood[i]+rules.Fallow);
                if(load>=60||path)m.Wood[i]=ByteRange(m.Wood[i]-12);
            }
        }
        if(F.Date==F.Options.Length)EnvironmentBook().Seasons++;
        GroundRevision++;CoverRevision++;climate=null;
    }
}
