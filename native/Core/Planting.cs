namespace Bloom;

/// <summary>One seed portion covers the normal pattern. Counts are gameplay units on a 2 m bed.</summary>
public readonly record struct Planting(int Across,int Rows,int Water,int N,int P,int K,int Portions,int Yield,int GradePenalty)
{
    int Count {get;init;}
    public int Plants=>Count>0?Count:Across*Rows;
    // Water is a moisture threshold. The soil volume, not that percentage,
    // scales with area. A packet is the smallest unit in the seed bank.
    public Planting On(double squareMetres){
        if(squareMetres==4)return this;
        if(!double.IsFinite(squareMetres)||squareMetres<=0||squareMetres>72*72)throw new ArgumentOutOfRangeException(nameof(squareMetres));
        int Units(int n)=>Math.Max(1,(int)Math.Round(n*squareMetres/4,MidpointRounding.AwayFromZero));
        return this with{Count=Units(Plants),Yield=Units(Yield),Portions=Math.Max(1,(int)Math.Ceiling(Portions*squareMetres/4-1e-8))};
    }
    public int PitchCm=>(int)Math.Round(177d/Across);
    public int RowCm=>(int)Math.Round(176d/Rows);
    public static bool Valid(int density)=>density is >= -2 and <= 1;
    public static Planting For(Good crop,int density=0)
    {
        if(!Valid(density)||crop.Days<1||crop.Across<2||crop.Rows<2)
            throw new ArgumentOutOfRangeException(nameof(density));
        // Wider spacing frees root space. More stems share a limited canopy on close rows.
        int Demand(int value)=> (value*(100+25*density)+50)/100;
        if(density==-2)return new(1,1,Demand(crop.Water),Demand(crop.N),Demand(crop.P),Demand(crop.K),1,1,0);
        return new(crop.Across+density,crop.Rows,Demand(crop.Water),Demand(crop.N),Demand(crop.P),Demand(crop.K),
            density>0?2:1,Math.Max(1,crop.Yield+density),density>0?1:0);
    }
    public static Planting For(Tile tile){
        var g=tile.Definition;
        var p=For(g,tile.Density).On(tile.SquareMetres);
        if(g.Peak==0)return p;
        int target=tile.Round==0&&tile.Age==0?g.Emergence:tile.Age>=g.Days-1?g.Peak:g.Water;
        return p with{Water=(target*(100+25*tile.Density)+50)/100};
    }
}
