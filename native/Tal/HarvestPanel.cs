using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    int comparing;
    bool singleTour;
    internal int ViewedCapacity=>garden?.Options.ElementAtOrDefault(comparing)?.Limit??0;
    internal int ViewedStop=>stop;

    void PickEstimate(int index){
        comparing=index;singleTour=false;advice="";
    }
    void ShowLoad(GardenRun run){
        if(folded||run.Options.Count==0)return;
        if(comparing>=run.Options.Count)PickEstimate(0);
        var selected=run.Options[comparing];
        var actual=run.Options[0];
        var stops=selected.Stops;
        int trip=stops.ElementAtOrDefault(stop)?.Tour??0;
        var pref=StylePrefs;
        bool left=pref.Dock==-1||pref.Dock==0&&pref.X<460;
        int x=left?(int)ScreenSize.X-419:24;
        int height=134+run.Options.Count*52;
        int y=(int)ScreenSize.Y-(left?214:152)-height;
        hits.RemoveAll(h=>h.label.StartsWith("Station ",StringComparison.Ordinal)&&
            h.rect.Intersects(new Rect2(x,y,395,height)));
        Card(x,y,395,height,Pine,16);
        Icon("basket",x+33,y+29,42);
        T("Erntewege",x+63,y+27,157,22,Milk,false,true);
        T(comparing==0?"DEIN HOF":"NUR VERGLEICH",x+222,y+27,154,15,comparing==0?Mint:Ochre,false,false,true);
        for(int i=0;i<run.Options.Count;i++){
            int slot=i;
            var option=run.Options[i];
            int top=y+55+i*52;
            string name=option.Limit switch{Valley.HandLimit=>"Handkorb",Valley.BasketLimit=>"Großer Korb",_=>"Schubkarre"};
            bool on=comparing==i;
            var area=new Rect2(x+12,top,371,47);
            Box(x+12,top,371,47,on?Mint:Hot(area)?Green:Slate,9);
            Color fg=on?Ink:Milk,detail=on?Green:Sub;
            T($"{name}   ·   {option.Limit}",x+24,top+14,175,16,fg);
            T(i==0?"Vorhanden":"Kauf   "+Euro.Show(option.Price),x+24,top+34,164,14,detail);
            string count=option.Trips==1?"1 Tour":$"{option.Trips} Touren";
            T($"{count}   ·   {option.Quantity} Stück",x+200,top+14,170,16,fg,false,false,true);
            T($"{Meters(option.Metres)}   ·   ~ {Math.Round(option.Minutes)} min",x+174,top+34,196,14,detail,false,false,true);
            hits.Add((area,()=>PickEstimate(slot),"Transport "+option.Limit));
        }
        int foot=y+height-62;
        int free=selected.Storage-V.Stock-selected.Quantity+V.InHand;
        double saved=actual.Minutes-selected.Minutes;
        string benefit=selected.Quantity!=actual.Quantity?$"+{selected.Quantity-actual.Quantity} Stück":
            Math.Abs(saved)<.5?"Gleiche Dauer":$"{Math.Abs(Math.Round(saved))} min "+(saved>0?"schneller":"länger");
        string result=selected.Standing>0?$"{selected.Standing} Stück bleiben stehen":
            comparing>0?benefit:"Nach der Ernte";
        T(result,x+17,foot+3,218,16,selected.Standing>0?Coral:Milk);
        T($"Lager   ·   {free} frei",x+225,foot+3,150,16,Sub,false,false,true);
        void Jump(int delta){
            int target=trip==0?(delta>0?1:selected.Trips):1+(trip-1+delta+selected.Trips)%selected.Trips;
            stop=Enumerable.Range(0,stops.Count).First(i=>stops[i].Tour==target);
        }
        if(selected.Trips>1||selected.Trips==1&&stops.Any(x=>x.Tour==0)){
            Button(x+14,foot+19,50,33,"‹",()=>Jump(-1),
                blocked:(selected.Trips>1||trip==0)?null:"Es gibt keine weitere Fahrt in dieser Auswahl.",dark:true,size:20,control:"Tour zurück");
            SwitchButton(x+71,foot+19,253,33,singleTour?"Alle Touren zeigen":trip>0?$"Nur Tour {trip} zeigen":"Erste Tour zeigen",
                ()=>{if(trip==0)Jump(1);singleTour=!singleTour;},singleTour,true,true,15,"Tour filtern");
            Button(x+331,foot+19,50,33,"›",()=>Jump(1),
                blocked:(selected.Trips>1||trip==0)?null:"Es gibt keine weitere Fahrt in dieser Auswahl.",dark:true,size:20,control:"Tour weiter");
        }else T(selected.Trips==0?"Kein Platz für eine vollständige Ernte.":$"Eine Tour   ·   {selected.Quantity} von {selected.Limit} Plätzen belegt",x+14,foot+33,367,16,Milk,true);
    }

    void HomeLine(Vector2 a,Vector2 b,bool highlight){
        float len=a.DistanceTo(b);
        if(len<.1f)return;
        float width=highlight?4.5f:3;
        var d=(b-a)/len;
        DrawLine(a,b,new Color(Pine,.86f),width+3,true);
        // Keep the number of segments bounded even near the camera's near plane.
        float step=Math.Clamp(15,len/24,len);
        for(float t=0;t<len;t+=step)
            DrawLine(a+d*t,a+d*Math.Min(len,t+step*.65f),Ice,width,true);
        if(len<26)return;
        var tip=a+(b-a)*.64f;
        var wing=new Vector2(-d.Y,d.X)*5;
        DrawColoredPolygon([tip,tip-d*10+wing,tip-d*10-wing],Ice);
    }
}
