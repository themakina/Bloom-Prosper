using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

internal partial class CentreView  // ↳ Definiert die Klasse CentreView
{  // ↳ Beginn von CentreView
    readonly MeshInstance3D[] wheels=new MeshInstance3D[4];  // ↳ Initialisiert wheels mit new MeshInstance3D[4]
    Vector3 axle;  // ↳ Legt axle vom Typ Vector3 an
    float angle;  // ↳ Legt angle vom Typ float an
    CartSize? cartType;  // ↳ Legt cartType vom Typ CartSize? an
    readonly List<Label3D> prices=[];  // ↳ Initialisiert prices mit []
    readonly List<(Vector3 Pos,SupplyItem Item)> racks=[];  // ↳ Initialisiert racks mit []
    int priceDay=-1,priceRevision=-1;  // ↳ Legt priceDay, priceRevision vom Typ int an
    Vector3 lastAim=new(31,5,24);  // ↳ Initialisiert lastAim mit eine neue Instanz mit (31,5,24)
    bool showTags;  // ↳ Legt showTags vom Typ bool an
    readonly List<Label3D> aisles=[];  // ↳ Initialisiert aisles mit []

    static void PutWheels(Node3D owner,MeshInstance3D[] parts)  // ↳ Definiert die Aktion PutWheels
    {  // ↳ Beginn von PutWheels
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            var wheel=new MeshInstance3D{Name="Rolle"+i,Mesh=Architecture.Wheel()};  // ↳ Initialisiert wheel mit ein neues Objekt vom Typ MeshInstance3D
            parts[i]=wheel;owner.AddChild(wheel);  // ↳ Setzt parts[i] auf wheel
        }  // ↳ Ende von Zählschleife
        PositionAxles(parts,CartSize.Einkaufswagen);  // ↳ Ruft PositionAxles auf
    }  // ↳ Ende von PutWheels
    static void PositionAxles(MeshInstance3D[] parts,CartSize type)  // ↳ Definiert die Aktion PositionAxles
    {  // ↳ Beginn von PositionAxles
        float depth=type==CartSize.Einkaufswagen?.64f:.825f;  // ↳ Initialisiert depth mit je nach type==CartSize… entweder .64f oder .825f
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            parts[i].Visible=type!=CartSize.Handkorb;  // ↳ Setzt parts[i].Visible auf type!=CartSize.Handkorb
            parts[i].Position=new(i%2==0?-.234f:.234f,.079f,i<2?-depth*.36f:depth*.36f);  // ↳ Setzt parts[i].Position auf eine neue Instanz mit (i%2==0?-.234f:.234f,.079f,i<2?-depth*…
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von PositionAxles
    void Roll(CartSize type)  // ↳ Definiert die Aktion Roll
    {  // ↳ Beginn von Roll
        var point=frame.GlobalPosition;  // ↳ Initialisiert point mit frame.GlobalPosition
        var travel=point-axle;  // ↳ Initialisiert travel mit point-axle
        if(type==cartType&&type!=CartSize.Handkorb&&travel.LengthSquared()<.57f){  // ↳ Führt den Zweig aus, wenn type==cartType&&type!=CartSize…
            angle=Mathf.PosMod(angle+travel.Dot(frame.GlobalBasis.Z)/.078f,Mathf.Tau);  // ↳ Setzt angle auf Mathf.PosMod(angle+travel.Dot(frame…
            foreach(var wheel in wheels)wheel.Rotation=new(angle,0,0);  // ↳ Verarbeitet jedes wheel aus wheels
        }  // ↳ Ende von Bedingung type==cartType&&type!=CartSize…
        axle=point;  // ↳ Setzt axle auf point
    }  // ↳ Ende von Roll

    // Keep only nearby labels live, and recompute prices using the active day's
    // shop quote. The same set of nodes survives reordering and empty shelves.
    void Signs(Valley v,Vector3 camera,Vector3 aim)  // ↳ Definiert die Aktion Signs
    {  // ↳ Beginn von Signs
        bool active=fixtures.Visible&&aim.X>39&&aim.X<66&&camera.Y<14.5f;  // ↳ Initialisiert active mit fixtures.Visible&&aim.X>39&&aim…
        if(showTags!=active)foreach(var sign in aisles)sign.Visible=!active;  // ↳ Führt den Zweig aus, wenn showTags!=active
        if(!active){  // ↳ Führt den Zweig aus, wenn !active
            if(showTags)foreach(var label in prices)label.Visible=false;  // ↳ Führt den Zweig aus, wenn showTags
            showTags=false;  // ↳ Setzt showTags auf false
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung !active
        if(showTags&&lastAim.DistanceSquaredTo(aim)<.143f&&priceDay==v.F.Day&&priceRevision==v.Revision)return;  // ↳ Beendet den Aufruf, falls showTags&&lastAim.DistanceSquaredTo(aim…
        showTags=true;  // ↳ Setzt showTags auf true
        lastAim=aim;  // ↳ Setzt lastAim auf aim
        priceDay=v.F.Day;priceRevision=v.Revision;  // ↳ Setzt priceDay auf v.F.Day
        int n=0;  // ↳ Initialisiert n mit 0
        foreach(var (p,item) in racks.Where(x=>x.Pos.DistanceSquaredTo(aim)<35f)  // ↳ Setzt Signs fort
            .OrderBy(x=>x.Pos.DistanceSquaredTo(aim)).Take(prices.Count)){  // ↳ Ergänzt die Argumente von racks.Where(x=>x.Pos…
            var label=prices[n++];  // ↳ Initialisiert label mit prices[n++]
            label.Position=p;  // ↳ Setzt label.Position auf p
            // A reduced article carries the reduction next to its name, so the price line keeps its width.
            string name=v.Off(item.Key)>0&&v.InSeason(item.Key)?item.Name+"  "+v.OfferTag(item.Key):item.Name;  // ↳ Initialisiert name mit je nach v.Off(item.Key)>0&&v… entweder item.Name+" "+v… oder item.Name
            float h=Math.Min(.089f,1.63f/Math.Max(1,name.Length));  // ↳ Initialisiert h mit den kleineren Wert aus (.089f,1.63f/Math.Max(1,name.Length))
            label.Billboard=BaseMaterial3D.BillboardModeEnum.Disabled;  // ↳ Setzt label.Billboard auf BaseMaterial3D.BillboardModeEnum.Disabled
            label.Rotation=new Vector3(-.092f,0,0);  // ↳ Setzt label.Rotation auf ein neues Objekt vom Typ Vector3
            label.PixelSize=h/60;  // ↳ Setzt label.PixelSize auf h/60
            int stock=v.OnDisplay(item.Key);  // ↳ Initialisiert stock mit v.OnDisplay(item.Key)
            string cost=Euro.Show(v.ShelfPrice(item.Key,1));  // ↳ Initialisiert cost mit Euro.Show(v.ShelfPrice(item.Key,1))
            label.Text=name+"\n"+(stock>0?cost+$"  ·  {stock} Stk.":v.InSeason(item.Key)?cost+"  ·  leer":"Außerhalb der Saison");  // ↳ Setzt label.Text auf name+"\n"+(stock>0?cost+$" · {stock} Stk…
            label.Modulate=stock>0?new Color("fffbec"):new Color("ffcc74");  // ↳ Setzt label.Modulate auf je nach stock>0 entweder new Color… oder new Color…
            label.Visible=true;  // ↳ Setzt label.Visible auf true
        }  // ↳ Ende von Signs
        for(;n<prices.Count;n++)prices[n].Visible=false;  // ↳ Wiederholt den Schritt, solange n<prices.Count
    }  // ↳ Ende von Signs
}  // ↳ Ende von CentreView
