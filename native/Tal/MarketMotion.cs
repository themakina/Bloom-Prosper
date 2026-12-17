using Godot;
using Bloom;
namespace Tal;

internal partial class CentreView
{
    readonly MeshInstance3D[] wheels=new MeshInstance3D[4];
    Vector3 axle;
    float angle;
    CartSize? cartType;
    readonly List<Label3D> prices=[];
    readonly List<(Vector3 Pos,SupplyItem Item)> racks=[];
    int priceDay=-1,priceRevision=-1;
    Vector3 lastAim=new(31,5,24);
    bool showTags;
    readonly List<Label3D> aisles=[];

    static void PutWheels(Node3D owner,MeshInstance3D[] parts)
    {
        for(int i=0;i<4;i++){
            var wheel=new MeshInstance3D{Name="Rolle"+i,Mesh=Architecture.Wheel()};
            parts[i]=wheel;owner.AddChild(wheel);
        }
        PositionAxles(parts,CartSize.Einkaufswagen);
    }
    static void PositionAxles(MeshInstance3D[] parts,CartSize type)
    {
        float depth=type==CartSize.Einkaufswagen?.64f:.825f;
        for(int i=0;i<4;i++){
            parts[i].Visible=type!=CartSize.Handkorb;
            parts[i].Position=new(i%2==0?-.234f:.234f,.079f,i<2?-depth*.36f:depth*.36f);
        }
    }
    void Roll(CartSize type)
    {
        var point=frame.GlobalPosition;
        var travel=point-axle;
        if(type==cartType&&type!=CartSize.Handkorb&&travel.LengthSquared()<.57f){
            angle=Mathf.PosMod(angle+travel.Dot(frame.GlobalBasis.Z)/.078f,Mathf.Tau);
            foreach(var wheel in wheels)wheel.Rotation=new(angle,0,0);
        }
        axle=point;
    }

    // Keep only nearby labels live, and recompute prices using the active day's
    // shop quote. The same set of nodes survives reordering and empty shelves.
    void Signs(Valley v,Vector3 camera,Vector3 aim)
    {
        bool active=fixtures.Visible&&aim.X>39&&aim.X<66&&camera.Y<14.5f;
        if(showTags!=active)foreach(var sign in aisles)sign.Visible=!active;
        if(!active){
            if(showTags)foreach(var label in prices)label.Visible=false;
            showTags=false;
            return;
        }
        if(showTags&&lastAim.DistanceSquaredTo(aim)<.143f&&priceDay==v.F.Day&&priceRevision==v.Revision)return;
        showTags=true;
        lastAim=aim;
        priceDay=v.F.Day;priceRevision=v.Revision;
        int n=0;
        foreach(var (p,item) in racks.Where(x=>x.Pos.DistanceSquaredTo(aim)<35f)
            .OrderBy(x=>x.Pos.DistanceSquaredTo(aim)).Take(prices.Count)){
            var label=prices[n++];
            label.Position=p;
            // A reduced article carries the reduction next to its name, so the price line keeps its width.
            string name=v.Off(item.Key)>0&&v.InSeason(item.Key)?item.Name+"  "+v.OfferTag(item.Key):item.Name;
            float h=Math.Min(.089f,1.63f/Math.Max(1,name.Length));
            label.Billboard=BaseMaterial3D.BillboardModeEnum.Disabled;
            label.Rotation=new Vector3(-.092f,0,0);
            label.PixelSize=h/60;
            int stock=v.OnDisplay(item.Key);
            string cost=Euro.Show(v.ShelfPrice(item.Key,1));
            label.Text=name+"\n"+(stock>0?cost+$"  ·  {stock} Stk.":v.InSeason(item.Key)?cost+"  ·  leer":"Außerhalb der Saison");
            label.Modulate=stock>0?new Color("fffbec"):new Color("ffcc74");
            label.Visible=true;
        }
        for(;n<prices.Count;n++)prices[n].Visible=false;
    }
}
