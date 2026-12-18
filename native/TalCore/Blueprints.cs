using System.Text.Json.Serialization;
using Bloom;
namespace Tal;

// Only the player's instructions are durable. No cached price, ownership or permission
// is carried over when an outline is recalled later.
public sealed record Blueprint(string Kind,Cell[] Points,int Style=0,int Direction=0,int Width=1,bool Paved=false,
    int Modules=1,bool Align=true,int RowGap=0,int BedGap=0,bool Across=false)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Skew {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Raised {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int ExtraRows {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Cultivar {get;init;}
    public const int Limit=24;
    public bool Beds=>Kind=="bed";
    public bool Lane=>Kind is "path" or "fence";
    public bool Valid=>(Cultivar==null||Kind=="apple"&&Valley.Library.Varieties.ContainsKey(Cultivar))&&Points is {Length:>0 and <=1024}&&Points.All(c=>c.Inside)
        &&Site.FitsStyle(Kind,Skew,ExtraRows)&&(Beds||Spec.Buildable.Contains(Kind))&&(Lane||Beds||Points.Length==1)
        &&(Style is >=0 and <=3||Beds&&(Style==(int)PlotStyle.Marks||BedOutline.Individual((PlotStyle)Style)&&new BedOutline((PlotStyle)Style,Points,Direction).Problem==""))
        &&(Style!=3||(Beds||Lane)&&PlotContour.Problem(Points,Beds)=="")
        &&Direction is >=0 and <4&&Width is >=1 and <=5
        &&(Kind=="path"||Width==1&&!Paved)&&Modules is >=1 and <=3&&(Kind is "shed" or "pond"||Modules==1)
        &&RowGap is >=0 and <=4&&BedGap is >=0 and <=4&&(!Raised||Beds);
    public Blueprint? MoveTo(Cell anchor,int turns){
        if(!Valid||!anchor.Inside)return null;
        int n=(turns%4+4)%4;
        Cell Convert(Cell c){
            int x=c.X-Points[0].X,z=c.Z-Points[0].Z;
            for(int i=0;i<n;i++)(x,z)=(-z,x);
            return anchor.Offset(x,z);
        }
        var copy=this with{Points=Points.Select(Convert).ToArray(),Direction=(Direction+n)%4,Across=Across^(Beds&&n%2!=0)};
        return copy.Valid?copy:null;
    }
}
public sealed partial class Valley
{
    public int PhaseCount=>S.Plans?.Count??0;
    public Blueprint? Phase(int index)=>index>=0&&index<PhaseCount?S.Plans![index] with{Points=S.Plans[index].Points.ToArray()}:null;
    public Result SavePhase(Blueprint plan){
        if(!plan.Valid)return Result.No("Entwurf außerhalb der Karte oder zu viele Zeichenpunkte.");
        if(PhaseCount>=Blueprint.Limit)return Result.No("Zuerst eine ältere Bauphase löschen.");
        (S.Plans??=[]).Add(plan with{Points=plan.Points.ToArray()});
        return Result.Yes($"Phase {PhaseCount} vorgemerkt. Bau und Bezahlung erst nach Bestätigung.");
    }
    public Result RemovePhase(int index){
        if(index<0||index>=PhaseCount)return Result.No("Bauphase fehlt.");
        S.Plans!.RemoveAt(index);
        if(PhaseCount==0)S.Plans=null;
        return Result.Yes("Vormerkung entfernt. Der Hof bleibt unverändert.");
    }
}
