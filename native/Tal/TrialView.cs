using Godot;
namespace Tal;

public static partial class Architecture
{
    // One shared mesh per treatment. The letters stay legible in greyscale.
    internal static MeshInstance3D PlotMarker(char arm,Site site){
        bool first=arm=='A';
        var id=("plot",first?0:1);
        if(!cache.TryGetValue(id,out var mesh)){
            var pieces=new Builder();
            pieces.PlotSign(first);
            cache.Add(id,mesh=pieces.Finish());
        }
        var sign=new MeshInstance3D{
            Name="Versuch"+arm,Mesh=mesh,VisibilityRangeEnd=38,
            Position=site.Kind=="glass"?new(-.62f,GlassLift+.06f,1.025f):new(-.79f,BedLift(site),.91f)
        };
        Sign(sign,arm.ToString(),new(-.029f,.572f,.027f),.134f,new Color("fff7de"));
        return sign;
    }
    sealed partial class Builder
    {
        public void PlotSign(bool first){
            Color backing=new("d7d9c8"),ink=new("203837"),accent=new(first?"58b4cb":"ebae4a");
            Box(0,.274f,0,.033f,.637f,.031f,backing,Coat.Iron);
            Box(0,.565f,0,.33f,.203f,.04f,ink,Coat.Iron);
            Box(0,.668f,0,.33f,.012f,.053f,backing,Coat.Iron);
            Box(.101f,.565f,.023f,.019f,.144f,.006f,accent,Coat.Iron);
            if(!first)Box(.135f,.565f,.023f,.019f,.144f,.006f,accent,Coat.Iron);
            for(int i=-1;i<=1;i+=2)
                Box(-.136f,.565f+i*.067f,.024f,.012f,.012f,.006f,backing,Coat.Iron);
        }
    }
}

public partial class WorldView
{
    readonly Dictionary<int,char> markedPlots=[];
    void IndexPlots(TrialBook? journal){
        markedPlots.Clear();
        if(journal==null)return;
        foreach(var run in journal.Runs){
            if(!run.Running)continue;
            if(run.A.Harvest==null)markedPlots.Add(run.A.Id,'A');
            if(run.B.Harvest==null)markedPlots.Add(run.B.Id,'B');
        }
    }
    internal bool HasMarker(int bed,char arm)=>view.TryGetValue(bed,out var entry)&&
        entry.model.GetNodeOrNull<MeshInstance3D>("Versuch"+arm) is {Mesh:ArrayMesh};
}
