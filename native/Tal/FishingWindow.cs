using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    int fishAmount=1;
    string species="carp",fishingTask="fish_catch";
    bool releaseFish;
    int walkedTo;
    double shoreMinutes;
    internal void ResetFishing(){
        fishingTask="fish_catch";fishAmount=1;species="carp";releaseFish=false;
        recipePage=0;walkedTo=0;
    }

    void FishIcon(string kind,float x,float y,float size){
        float s=size*.01f;
        Vector2 At(float u,float v)=>new(x+s*u,y+s*v);
        if(kind is "lake" or "pond"){
            DrawCircle(At(0,0),s*45,new("548875"));
            DrawCircle(At(1,2),s*38,new("469793"));
            for(int i=-1;i<2;i++){
                var a=At(-22+i*5,13+i*11);DrawLine(a,a+Vector2.Right*(39*s),Ice,3*s,true);
            }
            for(int j=0;j<3;j++){
                var a=At(4+j*9,-19-j%2*13);
                DrawLine(At(9+j*5,4),a,Ochre,3*s,true);
                DrawLine(a,a+Vector2.Up*(13*s),new("9f5726"),6*s,true);
            }
            return;
        }
        bool carp=kind=="carp";
        Color back=carp?new("965727"):new("406954"),belly=carp?new("e6ad58"):new("95b071");
        Color fin=carp?new("b7643b"):new("497d68");
        DrawColoredPolygon([At(-22,0),At(-46,-22),At(-41,0),At(-46,21)],fin);
        DrawColoredPolygon([At(-25,-13),At(3,-30),At(17,-15)],back);
        DrawColoredPolygon([At(-33,0),At(-15,-16),At(12,-21),At(34,-14),At(46,-1),At(37,6),At(17,16),At(-11,14)],back);
        DrawColoredPolygon([At(-30,0),At(-9,-7),At(24,-9),At(45,-1),At(30,13),At(9,18),At(-13,13)],belly);
        DrawColoredPolygon([At(-15,20),At(-7,1),At(10,4)],fin);
        DrawCircle(At(30,-5),6*s,Milk);DrawCircle(At(31,-5),3.7f*s,Pine);
        for(int i=0;i<4;i++)DrawLine(At(-15+8*i,-5),At(-11+8*i,0),new("ffecc781"),2*s,true);
    }
    void FishingWindow(Site site){
        var pool=V.PoolAt(site.Id)!;
        bool lake=site.Owner==1;
        int capacity=pool.Capacity(site);
        int right=887;
        void Reset(string task){fishingTask=task;fishAmount=1;releaseFish=task=="fish_give";}
        Modal(157,84,1286,716,$"{V.Owner(site.Owner)}     /     Tag {F.Day}     /     {Euro.Show(F.Money)}",
            lake?"Am Dorfsee":$"Fischteich   ·   {site.Width} × {site.Depth} m");
        Button(901,116,191,44,"Ufer ansehen",()=>{App.Open("");App.Focus(site);},control:"Ufer ansehen");
        Button(1106,116,225,44,"Betriebsübersicht",()=>App.Open("farm"));
        T("Bestand",197,220,220,25,Ink,false,true);
        T($"{pool.Total} von {capacity} Plätzen",501,221,338,18,Green,false,true,true);
        int y=256;
        foreach(var f in Fishery.Species){
            var group=pool.Group(f.Key);
            bool on=f.Key==species;
            var rect=new Rect2(195,y,646,110);
            Box(195,y,646,110,on?Pine:Hot(rect)?Mint:new("edf0e7"),15);
            FishIcon(f.Key,254,y+55,91);
            T(f.Name,318,y+31,182,23,on?Milk:Ink,false,true);
            T(f.Latin,318,y+61,188,16,on?Sub:Fade);
            T($"{group.Adults} groß   ·   {group.Young.Count} jung",500,y+31,308,19,on?Milk:Ink,false,true,true);
            T($"{pool.Catchable(f.Key,lake)} fangbar",509,y+61,300,17,on?Ochre:Green,false,true,true);
            if(on)Box(201,y+22,4,66,Ochre,2);
            string status=group.Young.Count>0?
                $"Größter Jungfisch   {group.Young.Max()} / {f.Growth} Wachstum   ·   heute +{pool.Growth(f,F.Season)}":
                group.Adults<2?"Nachwuchs ab zwei großen Fischen":pool.Total==capacity?"Kein Platz für Nachwuchs":
                $"Nachwuchs   {group.Clock} / {f.Breeding} günstige Tage";
            T(status,318,y+89,496,15,on?Sub:Fade);
            hits.Add((rect,()=>{species=f.Key;Reset(fishingTask);},"Art "+f.Key));
            y+=120;
        }
        T("Wasserqualität",199,537,320,22,Ink,false,true);
        int tomorrow=pool.NextQuality(site,F.Weather,F.Season);
        T($"{pool.Quality} %   ·   morgen ca. {tomorrow} %",468,538,369,18,Green,false,true,true);
        Meter(198,562,639,pool.Quality*.01,Green);
        var spec=Fishery.SpeciesOf(species);
        Hint(lake?$"Zwei ausgewachsene Fische jeder Art bleiben im See. Pro Tag sind insgesamt zwei Fänge erlaubt. Heute hast du {pool.Taken} entnommen.":
            $"Ab {spec.Minimum} % wachsen junge {spec.Name}. Ab 65 % kann sich ein Paar vermehren. Im Winter ruht die Fortpflanzung.",
            199,598,630,Fade,18,24);
        if(lake){
            T("Eigene Fischzucht",198,694,353,20,Ink,false,true);
            T("Ohne Tageskarte und Fanglimit",198,726,330,17,Green);
            Button(534,684,304,58,"Teich ab 82,50 € planen",()=>{
                App.SwitchTool("build");App.Plan="pond";App.Bays=App.DepthRows=1;
            },control:"Eigener Teich");
        }else{
            T(pool.Reeds?"Ufer bepflanzt   ·   geringerer Pflegebedarf":"Naturteich   ·   dichter Besatz belastet das Wasser",199,684,633,17,Green);
            T($"Nachwuchs {pool.Carp.Born+pool.Tench.Born}    /    Fang {pool.Carp.Caught+pool.Tench.Caught}",199,730,331,17,Fade);
            Button(545,710,293,43,releaseFish?"Abgabe abbrechen":"Besatz abgeben",()=>{
                Reset(releaseFish?"fish_catch":"fish_give");
            },
                blocked:(pool.Total>0)?null:"Im Teich sind keine Fische zum Abgeben.",control:"Abgabe");
        }

        Box(866,202,538,561,Pine,19);
        if(!lake){
            TabButton(right,223,148,42,"Angeln",()=>Reset("fish_catch"),fishingTask=="fish_catch",true,true);
            TabButton(1046,223,158,42,"Einsetzen",()=>Reset("fish_stock"),fishingTask=="fish_stock",true,true);
            TabButton(1216,223,164,42,"Pflege",()=>Reset("fish_clean"),fishingTask is "fish_clean" or "fish_filter" or "fish_feed",true,true);
        }
        bool angling=fishingTask=="fish_catch",stock=fishingTask=="fish_stock";
        if(fishingTask is "fish_clean" or "fish_filter" or "fish_feed"){
            void Task(string key,string label,int row){
                var preview=V.PreviewFishing(site.Id,key,species);
                ChoiceButton(right,297+row*53,493,45,label+"    ·    "+(preview.Cost>0?Euro.Show(preview.Cost):"Handarbeit"),
                    ()=>Reset(key),fishingTask==key,true,true,17,key);
            }
            Task("fish_clean","Ufer säubern",0);
            Task("fish_feed","Zufutter kaufen und geben",1);
            Task("fish_filter","Pflanzfilter anlegen",2);
            Hint(fishingTask switch{
                "fish_clean"=>"Einmal am Tag bis zu 28 Punkte Wasserqualität zurückgewinnen. Das kostet Arbeitszeit.",
                "fish_filter"=>$"Schilf verbessert die Wasserqualität um 6 Punkte pro Tag. Dafür bleiben dauerhaft {6*site.Modules} statt {8*site.Modules} Plätze.",
                _=>$"{pool.Ration} Portion(en) erhöhen das Wachstum heute um einen Punkt. Futter belastet das Wasser mit drei Punkten."},
                right+4,486,473,Milk,18,26);
        }else if(releaseFish){
            T("Alle Fische abgeben?",right+4,330,481,27,Milk,false,true);
            Hint($"Die Teichwirtschaft übernimmt alle {pool.Total} Tiere ohne Bezahlung. Die Abgabe beider Arten wird am Ufer ausgeführt. Danach kannst du den Teich versetzen oder abbauen.",
                right+4,398,474,Sub,19,29);
        }else{
            if(lake)T("Tageskarte und Fang",right+4,251,477,26,Milk,false,true);
            T(stock?"Jungfische   /   "+spec.Name:"Angeln   /   "+spec.Name,right+4,309,481,23,Milk,false,true);
            if(angling&&!V.Waters.Rod){
                Hint("Deine Angel bleibt im Inventar. Am Dorfsee kostet der erste Fang pro Tag 2,50 € für die Karte. Pro Fisch brauchst du Köder für 0,65 €.",right+4,372,458,Sub,19,28);
                T($"Markt heute   ·   {Euro.Show(V.Game.Price(species,pool.Grade))} je Fisch",right+4,524,480,19,Ochre);
                T(F.Money<Fishery.RodPrice?$"Es fehlen {Euro.Show(Fishery.RodPrice-F.Money)} für die Angel.":"Der Kauf startet noch keinen Angelauftrag.",right+4,616,480,17,Sub);
                ConfirmButton(right,684,493,55,"Angel kaufen   ·   "+Euro.Show(Fishery.RodPrice),()=>App.Act(V.BuyRod(),true),
                    blocked:(F.Money>=Fishery.RodPrice)?null:$"Es fehlen {Bloom.Euro.Show(Fishery.RodPrice-F.Money)}. Prüfe die Hofkasse.",primary:true,dark:true,size:19,control:"Angel kaufen");
                return;
            }
            int max=stock?capacity-pool.Total:Math.Min(pool.Catchable(species,lake),Math.Min(V.LoadLimit,V.Capacity-V.Stock));
            fishAmount=Math.Clamp(fishAmount,1,Math.Max(1,max));
            if(max>1)RangeField("fishing","Menge",right+4,346,476,fishAmount,1,max,n=>fishAmount=n,dark:true);
            else T(max==1?"Ein Fisch verfügbar":"Zurzeit keine Menge verfügbar",right+4,369,471,18,Sub);
            if(stock){
                T($"Je Tier {Euro.Show(spec.StockPrice)}    ·    {spec.Growth} Wachstumspunkte",right+4,427,480,18,Milk);
                Hint($"Ein Punkt je guter Nacht, mit Futter zwei. Im Winter hilft nur Futter. Ab zwei Alttieren ist alle {spec.Breeding} günstigen Tage Nachwuchs möglich.",right+4,466,470,Sub,17,23);
            }else{
                decimal revenue=V.Game.Value(species,pool.Grade,fishAmount);
                T(lake&&pool.Taken==0?"Tageskarte 2,50 €   +   Köder 0,65 € je Fisch":"Köder   ·   0,65 € je Fisch",right+4,422,481,17,Sub);
                T($"Güte {Valley.Content.Quality[pool.Grade]}    ·    Marktwert heute {Euro.Show(revenue)}",right+4,463,481,19,Ochre);
                Hint("Trage den Fang heim. Bis morgen verkaufen oder in der Einkochküche verarbeiten. Der Marktwert ist kein garantierter Erlös.",right+4,504,476,Sub,16,22);
            }
        }
        var quote=V.PreviewFishing(site.Id,fishingTask,species,releaseFish?pool.Total:angling||stock?fishAmount:1);
        if(walkedTo!=site.Id){walkedTo=site.Id;shoreMinutes=V.FishingWalk(quote.Order);}
        double duration=Valley.Length(quote.Order)*Valley.ClockRate;
        bool onTime=shoreMinutes>=0&&F.Minutes+shoreMinutes+duration/.8+.2<1440;
        string why=!quote.Ok?quote.Problem:shoreMinutes<0?"Kein erreichbarer Uferzugang.":!onTime?"Zu wenig Zeit für Weg und Arbeit vor Mitternacht.":
            $"Hinweg {Math.Ceiling(shoreMinutes)} Min.    ·    Arbeit ca. {Math.Ceiling(duration/V.Rate(V.Player,quote.Order))} Min.";
        Hint(why,right+4,606,476,quote.Ok&&onTime?Milk:Coral,17,23);
        if(quote.Ok&&onTime)T("Abrechnung am Ufer",right+4,654,470,16,Sub);
        Button(right,684,493,55,(releaseFish?"Alle Tiere abgeben":Valley.Label(fishingTask))+
            (quote.Cost>0?"   ·   "+Euro.Show(quote.Cost):""),()=>{
                if(App.Act(V.Fish(quote))){
                    App.Open("");View.Track(V.Player);
                }
            },
            blocked:(quote.Ok&&onTime)?null:why,primary:true,dark:true,size:18,control:"Uferauftrag");
    }
}
