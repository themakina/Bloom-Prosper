using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int comparing;  // ↳ Legt comparing vom Typ int an
    bool singleTour;  // ↳ Legt singleTour vom Typ bool an
    internal int ViewedCapacity=>garden?.Options.ElementAtOrDefault(comparing)?.Limit??0;  // ↳ ViewedCapacity liefert garden?.Options… oder ersatzweise 0
    internal int ViewedStop=>stop;  // ↳ ViewedStop liefert stop

    void PickEstimate(int index){  // ↳ Definiert die Aktion PickEstimate
        comparing=index;singleTour=false;advice="";  // ↳ Setzt comparing auf index
    }  // ↳ Ende von PickEstimate
    // Ernte, die auf dem Beet bleibt, „1 Stück bleibt stehen“ in der Einzahl (BP-105.06).
    internal static string StillStanding(int n)=>$"{n} Stück {Measures.Verb(n,"bleibt","bleiben")} stehen";  // ↳ „Stück“ bleibt gleich, das Verb folgt der Zahl.
    void ShowLoad(GardenRun run){  // ↳ Definiert die Aktion ShowLoad
        if(folded||run.Options.Count==0)return;  // ↳ Beendet den Aufruf, falls folded||run.Options.Count==0
        if(comparing>=run.Options.Count)PickEstimate(0);  // ↳ Ruft PickEstimate mit 0 auf, falls comparing>=run.Options.Count
        var selected=run.Options[comparing];  // ↳ Initialisiert selected mit run.Options[comparing]
        var actual=run.Options[0];  // ↳ Initialisiert actual mit run.Options[0]
        var stops=selected.Stops;  // ↳ Initialisiert stops mit selected.Stops
        int trip=stops.ElementAtOrDefault(stop)?.Tour??0;  // ↳ Initialisiert trip mit stops.ElementAtOrDef… oder ersatzweise 0
        var pref=StylePrefs;  // ↳ Initialisiert pref mit StylePrefs
        bool left=pref.Dock==-1||pref.Dock==0&&pref.X<460;  // ↳ Initialisiert left mit pref.Dock==-1||pref.Dock==0&&pref.X<460
        int x=left?(int)ScreenSize.X-419:24;  // ↳ Initialisiert x mit je nach left entweder (int)ScreenSize… oder 24
        int height=134+run.Options.Count*52;  // ↳ Initialisiert height mit 134+run.Options.Count*52
        int y=(int)ScreenSize.Y-(left?214:152)-height;  // ↳ Initialisiert y mit (int)ScreenSize.Y-(left?214:152)-height
        hits.RemoveAll(h=>h.label.StartsWith("Station ",StringComparison.Ordinal)&&  // ↳ Ruft hits.RemoveAll auf
            h.rect.Intersects(new Rect2(x,y,395,height)));  // ↳ Ruft h.rect.Intersects auf
        Card(x,y,395,height,Pine,16);  // ↳ Ruft Card auf
        Icon("basket",x+33,y+29,42);  // ↳ Ruft Icon auf
        T("Erntewege",x+63,y+27,157,22,Milk,false,true);  // ↳ Zeichnet den Text „Erntewege“
        T(comparing==0?"DEIN HOF":"NUR VERGLEICH",x+222,y+27,154,15,comparing==0?Mint:Ochre,false,false,true);  // ↳ Ruft T auf
        for(int i=0;i<run.Options.Count;i++){  // ↳ Wiederholt den Schritt, solange i<run.Options.Count
            int slot=i;  // ↳ Initialisiert slot mit i
            var option=run.Options[i];  // ↳ Initialisiert option mit run.Options[i]
            int top=y+55+i*52;  // ↳ Initialisiert top mit y+55+i*52
            string name=option.Limit switch{Valley.HandLimit=>"Handkorb",Valley.BasketLimit=>"Großer Korb",_=>"Schubkarre"};  // ↳ Initialisiert name mit den passenden Fall für option.Limit
            bool on=comparing==i;  // ↳ Initialisiert on mit comparing==i
            var area=new Rect2(x+12,top,371,47);  // ↳ Initialisiert area mit ein neues Objekt vom Typ Rect2
            RowCard(area,"Transport "+option.Limit,()=>PickEstimate(slot),on);  // ↳ Ruft RowCard auf
            Color fg=Milk,detail=Sub;  // ↳ Legt fg, detail vom Typ Color an
            T($"{name}   ·   {option.Limit}",x+24,top+14,175,16,fg);  // ↳ Ruft T auf
            T(i==0?"Vorhanden":"Kauf   "+Euro.Show(option.Price),x+24,top+34,164,14,detail);  // ↳ Ruft T auf
            string count=option.Trips==1?"1 Tour":$"{option.Trips} Touren";  // ↳ Initialisiert count mit je nach option.Trips==1 entweder "1 Tour" oder $"{option.Trips}…
            T($"{count}   ·   {option.Quantity} Stück",x+200,top+14,170,16,fg,false,false,true);  // ↳ Ruft T auf
            T($"{Meters(option.Metres)}   ·   ~ {Math.Round(option.Minutes)} min",x+174,top+34,196,14,detail,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
        int foot=y+height-62;  // ↳ Initialisiert foot mit y+height-62
        int free=selected.Storage-V.Stock-selected.Quantity+V.InHand;  // ↳ Initialisiert free mit selected.Storage-V.Stock-selected.Quantity…
        double saved=actual.Minutes-selected.Minutes;  // ↳ Initialisiert saved mit actual.Minutes-selected.Minutes
        string benefit=selected.Quantity!=actual.Quantity?$"+{selected.Quantity-actual.Quantity} Stück":  // ↳ Initialisiert benefit mit je nach selected.Quantity!=actual… entweder $"+{selected… oder Math.Abs(saved)<…
            Math.Abs(saved)<.5?"Gleiche Dauer":$"{Math.Abs(Math.Round(saved))} min "+(saved>0?"schneller":"länger");  // ↳ Verknüpft die Teilausdrücke mit <
        string result=selected.Standing>0?StillStanding(selected.Standing):  // ↳ Was auf dem Beet bleibt, „1 Stück bleibt stehen“ in der Einzahl, sonst der Vergleich oder „Nach der Ernte“.
            comparing>0?benefit:"Nach der Ernte";  // ↳ Verknüpft die Teilausdrücke mit >
        T(result,x+17,foot+3,218,16,selected.Standing>0?Coral:Milk);  // ↳ Ruft T auf
        T($"Lager   ·   {free} frei",x+225,foot+3,150,16,Sub,false,false,true);  // ↳ Ruft T auf
        void Jump(int delta){  // ↳ Definiert die lokale Funktion Jump
            int target=trip==0?(delta>0?1:selected.Trips):1+(trip-1+delta+selected.Trips)%selected.Trips;  // ↳ Initialisiert target mit je nach trip==0 entweder (delta>0?1:select… oder 1+(trip-1+delta…
            stop=Enumerable.Range(0,stops.Count).First(i=>stops[i].Tour==target);  // ↳ Setzt stop auf Enumerable.Range(0,stops.Count).First(i…
        }  // ↳ Ende von Jump
        if(selected.Trips>1||selected.Trips==1&&stops.Any(x=>x.Tour==0)){  // ↳ Führt den Zweig aus, wenn selected.Trips>1||selected.Trips=…
            Button(x+14,foot+19,50,33,"‹",()=>Jump(-1),  // ↳ Bietet „‹“ als Aktion an
                blocked:(selected.Trips>1||trip==0)?null:"Es gibt keine weitere Fahrt in dieser Auswahl.",dark:true,size:20,control:"Tour zurück");  // ↳ Übergibt (selected.Trips>1||trip==0)?null:"Es gibt…
            SwitchButton(x+71,foot+19,253,33,singleTour?"Alle Touren zeigen":trip>0?$"Nur Tour {trip} zeigen":"Erste Tour zeigen",  // ↳ Ruft SwitchButton auf
                ()=>{if(trip==0)Jump(1);singleTour=!singleTour;},singleTour,true,true,15,"Tour filtern");  // ↳ Übergibt ()=>{if(trip==0)Jump(1);singleTour…
            Button(x+331,foot+19,50,33,"›",()=>Jump(1),  // ↳ Bietet „›“ als Aktion an
                blocked:(selected.Trips>1||trip==0)?null:"Es gibt keine weitere Fahrt in dieser Auswahl.",dark:true,size:20,control:"Tour weiter");  // ↳ Übergibt (selected.Trips>1||trip==0)?null:"Es gibt…
        }else T(selected.Trips==0?"Kein Platz für eine vollständige Ernte.":$"Eine Tour   ·   {selected.Quantity} von {selected.Limit} Plätzen belegt",x+14,foot+33,367,16,Milk,true);  // ↳ Ende von Bedingung selected.Trips>1||selected.Trips…
    }  // ↳ Ende von ShowLoad

    void HomeLine(Vector2 a,Vector2 b,bool highlight){  // ↳ Definiert die Aktion HomeLine
        float len=a.DistanceTo(b);  // ↳ Initialisiert len mit a.DistanceTo(b)
        if(len<.1f)return;  // ↳ Beendet den Aufruf, falls len<.1f
        float width=highlight?4.5f:3;  // ↳ Initialisiert width mit je nach highlight entweder 4.5f oder 3
        var d=(b-a)/len;  // ↳ Initialisiert d mit (b-a)/len
        DrawLine(a,b,new Color(Pine,.86f),width+3,true);  // ↳ Ruft DrawLine auf
        // Keep the number of segments bounded even near the camera's near plane.
        float step=Math.Clamp(15,len/24,len);  // ↳ Initialisiert step mit den begrenzten Wert aus (15,len/24,len)
        for(float t=0;t<len;t+=step)  // ↳ Wiederholt den Schritt, solange t<len
            DrawLine(a+d*t,a+d*Math.Min(len,t+step*.65f),Ice,width,true);  // ↳ Ruft DrawLine auf
        if(len<26)return;  // ↳ Beendet den Aufruf, falls len<26
        var tip=a+(b-a)*.64f;  // ↳ Initialisiert tip mit a+(b-a)*.64f
        var wing=new Vector2(-d.Y,d.X)*5;  // ↳ Initialisiert wing mit new Vector2(-d.Y,d.X)*5
        DrawColoredPolygon([tip,tip-d*10+wing,tip-d*10-wing],Ice);  // ↳ Ruft DrawColoredPolygon auf
    }  // ↳ Ende von HomeLine
}  // ↳ Ende von Hud
