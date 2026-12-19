using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int fishAmount=1;  // ↳ Initialisiert fishAmount mit 1
    string species="carp",fishingTask="fish_catch";  // ↳ Legt species, fishingTask vom Typ string an
    bool releaseFish;  // ↳ Legt releaseFish vom Typ bool an
    int walkedTo;  // ↳ Legt walkedTo vom Typ int an
    double shoreMinutes;  // ↳ Legt shoreMinutes vom Typ double an
    internal void ResetFishing(){  // ↳ Definiert die Aktion ResetFishing
        fishingTask="fish_catch";fishAmount=1;species="carp";releaseFish=false;  // ↳ Setzt fishingTask auf "fish_catch"
        recipePage=0;walkedTo=0;  // ↳ Setzt recipePage auf 0
    }  // ↳ Ende von ResetFishing

    void FishIcon(string kind,float x,float y,float size){  // ↳ Definiert die Aktion FishIcon
        float s=size*.01f;  // ↳ Initialisiert s mit size*.01f
        Vector2 At(float u,float v)=>new(x+s*u,y+s*v);  // ↳ Definiert die lokale Funktion At
        if(kind is "lake" or "pond"){  // ↳ Führt den Zweig aus, wenn kind is "lake" or "pond"
            DrawCircle(At(0,0),s*45,new("548875"));  // ↳ Ruft DrawCircle auf
            DrawCircle(At(1,2),s*38,new("469793"));  // ↳ Ruft DrawCircle auf
            for(int i=-1;i<2;i++){  // ↳ Wiederholt den Schritt, solange i<2
                var a=At(-22+i*5,13+i*11);DrawLine(a,a+Vector2.Right*(39*s),Ice,3*s,true);  // ↳ Initialisiert a mit At(-22+i*5,13+i*11)
            }  // ↳ Ende von Zählschleife
            for(int j=0;j<3;j++){  // ↳ Wiederholt den Schritt, solange j<3
                var a=At(4+j*9,-19-j%2*13);  // ↳ Initialisiert a mit At(4+j*9,-19-j%2*13)
                DrawLine(At(9+j*5,4),a,Ochre,3*s,true);  // ↳ Ruft DrawLine auf
                DrawLine(a,a+Vector2.Up*(13*s),new("9f5726"),6*s,true);  // ↳ Ruft DrawLine auf
            }  // ↳ Ende von Zählschleife
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung kind is "lake" or "pond"
        bool carp=kind=="carp";  // ↳ Initialisiert carp mit kind=="carp"
        Color back=carp?new("965727"):new("406954"),belly=carp?new("e6ad58"):new("95b071");  // ↳ Legt back, belly vom Typ Color an
        Color fin=carp?new("b7643b"):new("497d68");  // ↳ Initialisiert fin mit je nach carp entweder new("b7643b") oder new("497d68")
        DrawColoredPolygon([At(-22,0),At(-46,-22),At(-41,0),At(-46,21)],fin);  // ↳ Ruft DrawColoredPolygon auf
        DrawColoredPolygon([At(-25,-13),At(3,-30),At(17,-15)],back);  // ↳ Ruft DrawColoredPolygon auf
        DrawColoredPolygon([At(-33,0),At(-15,-16),At(12,-21),At(34,-14),At(46,-1),At(37,6),At(17,16),At(-11,14)],back);  // ↳ Ruft DrawColoredPolygon auf
        DrawColoredPolygon([At(-30,0),At(-9,-7),At(24,-9),At(45,-1),At(30,13),At(9,18),At(-13,13)],belly);  // ↳ Ruft DrawColoredPolygon auf
        DrawColoredPolygon([At(-15,20),At(-7,1),At(10,4)],fin);  // ↳ Ruft DrawColoredPolygon auf
        DrawCircle(At(30,-5),6*s,Milk);DrawCircle(At(31,-5),3.7f*s,Pine);  // ↳ Ruft DrawCircle auf
        for(int i=0;i<4;i++)DrawLine(At(-15+8*i,-5),At(-11+8*i,0),new("ffecc781"),2*s,true);  // ↳ Wiederholt den Schritt, solange i<4
    }  // ↳ Ende von FishIcon
    void FishingWindow(Site site){  // ↳ Definiert die Aktion FishingWindow
        var pool=V.PoolAt(site.Id)!;  // ↳ Initialisiert pool mit V.PoolAt(site.Id)!
        bool lake=site.Owner==1;  // ↳ Initialisiert lake mit site.Owner==1
        int capacity=pool.Capacity(site);  // ↳ Initialisiert capacity mit pool.Capacity(site)
        int right=887;  // ↳ Initialisiert right mit 887
        void Reset(string task){fishingTask=task;fishAmount=1;releaseFish=task=="fish_give";}  // ↳ Definiert die lokale Funktion Reset
        Modal(157,84,1286,716,$"{V.Owner(site.Owner)}     /     Tag {F.Day}     /     {Euro.Show(F.Money)}",  // ↳ Ruft Modal auf
            lake?"Am Dorfsee":$"Fischteich   ·   {site.Width} × {site.Depth} m");  // ↳ Übergibt lake?"Am Dorfsee":$"Fischteich · {site…
        LinkButton(901,116,191,44,"Ufer ansehen",()=>{App.Open("");App.Focus(site);},control:"Ufer ansehen");  // ↳ Ruft LinkButton auf
        LinkButton(1106,116,225,44,"Betriebsübersicht",()=>App.Open("farm"));  // ↳ Ruft LinkButton auf
        T("Bestand",197,220,220,25,Ink,false,true);  // ↳ Zeichnet den Text „Bestand“
        T($"{pool.Total} von {capacity} Plätzen",501,221,338,18,Green,false,true,true);  // ↳ Ruft T auf
        int y=256;  // ↳ Initialisiert y mit 256
        foreach(var f in Fishery.Species){  // ↳ Verarbeitet jedes f aus Fishery.Species
            var group=pool.Group(f.Key);  // ↳ Initialisiert group mit pool.Group(f.Key)
            bool on=f.Key==species;  // ↳ Initialisiert on mit f.Key==species
            var rect=new Rect2(195,y,646,110);  // ↳ Initialisiert rect mit ein neues Objekt vom Typ Rect2
            RowCard(rect,"Art "+f.Key,()=>{species=f.Key;Reset(fishingTask);},on,radius:Botanical.Sheet);  // ↳ Ruft RowCard auf
            FishIcon(f.Key,254,y+55,91);  // ↳ Ruft FishIcon auf
            T(f.Name,318,y+31,182,23,on?Milk:Ink,false,true);  // ↳ Ruft T auf
            T(f.Latin,318,y+61,188,16,on?Sub:Fade);  // ↳ Ruft T auf
            T($"{group.Adults} groß   ·   {group.Young.Count} jung",500,y+31,308,19,on?Milk:Ink,false,true,true);  // ↳ Ruft T auf
            T($"{pool.Catchable(f.Key,lake)} fangbar",509,y+61,300,17,on?Ochre:Green,false,true,true);  // ↳ Ruft T auf
            string status=group.Young.Count>0?  // ↳ Initialisiert status mit je nach group.Young.Count>0 entweder $"Größter… oder group.Adults<2?"N…
                $"Größter Jungfisch   {group.Young.Max()} / {f.Growth} Wachstum   ·   heute +{pool.Growth(f,F.Season)}":  // ↳ Ergänzt den Wert für status
                group.Adults<2?"Nachwuchs ab zwei großen Fischen":pool.Total==capacity?"Kein Platz für Nachwuchs":  // ↳ Verknüpft die Teilausdrücke mit <
                $"Nachwuchs   {group.Clock} / {f.Breeding} günstige Tage";  // ↳ Ergänzt den Wert für status
            T(status,318,y+89,496,15,on?Sub:Fade);  // ↳ Ruft T auf
            y+=120;  // ↳ Ergänzt y um 120
        }  // ↳ Ende von Schleife über Fishery.Species
        T("Wasserqualität",199,537,320,22,Ink,false,true);  // ↳ Zeichnet den Text „Wasserqualität“
        int tomorrow=pool.NextQuality(site,F.Weather,F.Season);  // ↳ Initialisiert tomorrow mit pool.NextQuality(site,F.Weather,F.Season)
        T($"{pool.Quality} %   ·   morgen ca. {tomorrow} %",468,538,369,18,Green,false,true,true);  // ↳ Ruft T auf
        Meter(198,562,639,pool.Quality*.01,Green);  // ↳ Ruft Meter auf
        var spec=Fishery.SpeciesOf(species);  // ↳ Initialisiert spec mit Fishery.SpeciesOf(species)
        Hint(lake?$"Zwei ausgewachsene Fische jeder Art bleiben im See. Pro Tag sind insgesamt zwei Fänge erlaubt. Heute hast du {pool.Taken} entnommen.":  // ↳ Ruft Hint auf
            $"Ab {spec.Minimum} % wachsen junge {spec.Name}. Ab 65 % kann sich ein Paar vermehren. Im Winter ruht die Fortpflanzung.",  // ↳ Ergänzt die Argumente von Hint
            199,598,630,Fade,18,24);  // ↳ Übergibt 199
        if(lake){  // ↳ Führt den Zweig aus, wenn lake
            T("Eigene Fischzucht",198,694,353,20,Ink,false,true);  // ↳ Zeichnet den Text „Eigene Fischzucht“
            T("Ohne Tageskarte und Fanglimit",198,726,330,17,Green);  // ↳ Zeichnet den Text „Ohne Tageskarte und Fanglimit“
            Button(534,684,304,58,"Teich ab 82,50 € planen",()=>{  // ↳ Bietet „Teich ab 82,50 € planen“ als Aktion an
                App.StartBuilding("pond");App.Bays=App.DepthRows=1;  // ↳ Startet die Planung mit der für das Objekt passenden Platzierung.
            },control:"Eigener Teich");  // ↳ Ende von anonyme Funktion
        }else{  // ↳ Ende von Bedingung lake
            T(pool.Reeds?"Ufer bepflanzt   ·   geringerer Pflegebedarf":"Naturteich   ·   dichter Besatz belastet das Wasser",199,684,633,17,Green);  // ↳ Ruft T auf
            T($"Nachwuchs {pool.Carp.Born+pool.Tench.Born}    /    Fang {pool.Carp.Caught+pool.Tench.Caught}",199,730,331,17,Fade);  // ↳ Ruft T auf
            Button(545,710,293,43,releaseFish?"Abgabe abbrechen":"Besatz abgeben",()=>{  // ↳ Bietet „Abgabe“ als Aktion an
                Reset(releaseFish?"fish_catch":"fish_give");  // ↳ Ruft Reset auf
            },  // ↳ Ende von anonyme Funktion
                blocked:(pool.Total>0)?null:"Im Teich sind keine Fische zum Abgeben.",control:"Abgabe");  // ↳ Übergibt (pool.Total>0)?null:"Im Teich sind keine…
        }  // ↳ Ende von Alternativzweig

        Box(866,202,538,561,Pine,19);  // ↳ Ruft Box auf
        if(!lake){  // ↳ Führt den Zweig aus, wenn !lake
            TabButton(right,223,148,42,"Angeln",()=>Reset("fish_catch"),fishingTask=="fish_catch",true,true);  // ↳ Ruft TabButton auf
            TabButton(1046,223,158,42,"Einsetzen",()=>Reset("fish_stock"),fishingTask=="fish_stock",true,true);  // ↳ Ruft TabButton auf
            TabButton(1216,223,164,42,"Pflege",()=>Reset("fish_clean"),fishingTask is "fish_clean" or "fish_filter" or "fish_feed",true,true);  // ↳ Ruft TabButton auf
        }  // ↳ Ende von Bedingung !lake
        bool angling=fishingTask=="fish_catch",stock=fishingTask=="fish_stock";  // ↳ Legt angling, stock vom Typ bool an
        if(fishingTask is "fish_clean" or "fish_filter" or "fish_feed"){  // ↳ Führt den Zweig aus, wenn fishingTask is "fish_clean" or…
            void Task(string key,string label,int row){  // ↳ Definiert die lokale Funktion Task
                var preview=V.PreviewFishing(site.Id,key,species);  // ↳ Initialisiert preview mit V.PreviewFishing(site.Id,key,species)
                ChoiceButton(right,297+row*53,493,45,label+"    ·    "+(preview.Cost>0?Euro.Show(preview.Cost):"Handarbeit"),  // ↳ Ruft ChoiceButton auf
                    ()=>Reset(key),fishingTask==key,true,true,17,key);  // ↳ Übergibt ()=>Reset(key)
            }  // ↳ Ende von Task
            Task("fish_clean","Ufer säubern",0);  // ↳ Ruft Task auf
            Task("fish_feed","Zufutter kaufen und geben",1);  // ↳ Ruft Task auf
            Task("fish_filter","Pflanzfilter anlegen",2);  // ↳ Ruft Task auf
            Hint(fishingTask switch{  // ↳ Ruft Hint auf
                "fish_clean"=>"Einmal am Tag bis zu 28 Punkte Wasserqualität zurückgewinnen. Das kostet Arbeitszeit.",  // ↳ Für "fish_clean" gilt "Einmal am Tag bis zu 28 Punkte…
                "fish_filter"=>$"Schilf verbessert die Wasserqualität um 6 Punkte pro Tag. Dafür bleiben dauerhaft {6*site.Modules} statt {8*site.Modules} Plätze.",  // ↳ Für "fish_filter" gilt $"Schilf verbessert die Wasserqualität um…
                _=>$"{pool.Ration} Portion(en) erhöhen das Wachstum heute um einen Punkt. Futter belastet das Wasser mit drei Punkten."},  // ↳ Für _ gilt $"{pool.Ration} Portion(en) erhöhen das…
                right+4,486,473,Milk,18,26);  // ↳ Übergibt right+4
        }else if(releaseFish){  // ↳ Ende von Bedingung fishingTask is "fish_clean" or…
            T("Alle Fische abgeben?",right+4,330,481,27,Milk,false,true);  // ↳ Zeichnet den Text „Alle Fische abgeben?“
            Hint($"Die Teichwirtschaft übernimmt alle {pool.Total} Tiere ohne Bezahlung. Die Abgabe beider Arten wird am Ufer ausgeführt. Danach kannst du den Teich versetzen oder abbauen.",  // ↳ Ruft Hint auf
                right+4,398,474,Sub,19,29);  // ↳ Übergibt right+4
        }else{  // ↳ Ende von Bedingung releaseFish
            if(lake)T("Tageskarte und Fang",right+4,251,477,26,Milk,false,true);  // ↳ Zeichnet den Text „Tageskarte und Fang“, falls lake
            T(stock?"Jungfische   /   "+spec.Name:"Angeln   /   "+spec.Name,right+4,309,481,23,Milk,false,true);  // ↳ Ruft T auf
            if(angling&&!V.Waters.Rod){  // ↳ Führt den Zweig aus, wenn angling&&!V.Waters.Rod
                Hint("Deine Angel bleibt im Inventar. Am Dorfsee kostet der erste Fang pro Tag 2,50 € für die Karte. Pro Fisch brauchst du Köder für 0,65 €.",right+4,372,458,Sub,19,28);  // ↳ Ruft Hint auf
                T($"Markt heute   ·   {Euro.Show(V.Game.Price(species,pool.Grade))} je Fisch",right+4,524,480,19,Ochre);  // ↳ Ruft T auf
                T(F.Money<Fishery.RodPrice?$"Es fehlen {Euro.Show(Fishery.RodPrice-F.Money)} für die Angel.":"Der Kauf startet noch keinen Angelauftrag.",right+4,616,480,17,Sub);  // ↳ Ruft T auf
                ConfirmButton(right,684,493,55,"Angel kaufen   ·   "+Euro.Show(Fishery.RodPrice),()=>App.Act(V.BuyRod(),true),  // ↳ Ruft ConfirmButton auf
                    blocked:(F.Money>=Fishery.RodPrice)?null:$"Es fehlen {Bloom.Euro.Show(Fishery.RodPrice-F.Money)}. Prüfe die Hofkasse.",primary:true,dark:true,size:19,control:"Angel kaufen");  // ↳ Übergibt (F.Money>=Fishery.RodPrice)?null:$"Es…
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung angling&&!V.Waters.Rod
            int max=stock?capacity-pool.Total:Math.Min(pool.Catchable(species,lake),Math.Min(V.LoadLimit,V.Capacity-V.Stock));  // ↳ Initialisiert max mit je nach stock entweder capacity-pool… oder Math.Min(pool…
            fishAmount=Math.Clamp(fishAmount,1,Math.Max(1,max));  // ↳ Setzt fishAmount auf den begrenzten Wert aus (fishAmount,1,Math.Max(1,max))
            if(max>1)RangeField("fishing","Menge",right+4,346,476,fishAmount,1,max,n=>fishAmount=n,dark:true);  // ↳ Ruft RangeField auf, falls max>1
            else T(max==1?"Ein Fisch verfügbar":"Zurzeit keine Menge verfügbar",right+4,369,471,18,Sub);  // ↳ Führt den Alternativzweig aus
            if(stock){  // ↳ Führt den Zweig aus, wenn stock
                T($"Je Tier {Euro.Show(spec.StockPrice)}    ·    {spec.Growth} Wachstumspunkte",right+4,427,480,18,Milk);  // ↳ Ruft T auf
                Hint($"Ein Punkt je guter Nacht, mit Futter zwei. Im Winter hilft nur Futter. Ab zwei Alttieren ist alle {spec.Breeding} günstigen Tage Nachwuchs möglich.",right+4,466,470,Sub,17,23);  // ↳ Ruft Hint auf
            }else{  // ↳ Ende von Bedingung stock
                decimal revenue=V.Game.Value(species,pool.Grade,fishAmount);  // ↳ Initialisiert revenue mit V.Game.Value(species,pool.Grade,fishAmount…
                T(lake&&pool.Taken==0?"Tageskarte 2,50 €   +   Köder 0,65 € je Fisch":"Köder   ·   0,65 € je Fisch",right+4,422,481,17,Sub);  // ↳ Ruft T auf
                T($"Güte {Valley.Content.Quality[pool.Grade]}    ·    Marktwert heute {Euro.Show(revenue)}",right+4,463,481,19,Ochre);  // ↳ Ruft T auf
                Hint("Trage den Fang heim. Bis morgen verkaufen oder in der Einkochküche verarbeiten. Der Marktwert ist kein garantierter Erlös.",right+4,504,476,Sub,16,22);  // ↳ Ruft Hint auf
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Alternativzweig
        var quote=V.PreviewFishing(site.Id,fishingTask,species,releaseFish?pool.Total:angling||stock?fishAmount:1);  // ↳ Initialisiert quote mit V.PreviewFishing(site.Id,fishingTask…
        if(walkedTo!=site.Id){walkedTo=site.Id;shoreMinutes=V.FishingWalk(quote.Order);}  // ↳ Führt den Zweig aus, wenn walkedTo!=site.Id
        double duration=Valley.Length(quote.Order)*Valley.ClockRate;  // ↳ Initialisiert duration mit Valley.Length(quote.Order)*Valley…
        bool onTime=shoreMinutes>=0&&F.Minutes+shoreMinutes+duration/.8+.2<1440;  // ↳ Initialisiert onTime mit shoreMinutes>=0&&F.Minutes+shoreMinutes…
        string why=!quote.Ok?quote.Problem:shoreMinutes<0?"Kein erreichbarer Uferzugang.":!onTime?"Zu wenig Zeit für Weg und Arbeit vor Mitternacht.":  // ↳ Initialisiert why mit je nach !quote.Ok entweder quote.Problem oder shoreMinutes<0?"K…
            $"Hinweg {Math.Ceiling(shoreMinutes)} Min.    ·    Arbeit ca. {Math.Ceiling(duration/V.Rate(V.Player,quote.Order))} Min.";  // ↳ Ergänzt den Wert für why
        Hint(why,right+4,606,476,quote.Ok&&onTime?Milk:Coral,17,23);  // ↳ Ruft Hint auf
        if(quote.Ok&&onTime)T("Abrechnung am Ufer",right+4,654,470,16,Sub);  // ↳ Zeichnet den Text „Abrechnung am Ufer“, falls quote.Ok&&onTime
        Button(right,684,493,55,(releaseFish?"Alle Tiere abgeben":Valley.Label(fishingTask))+  // ↳ Bietet „Uferauftrag“ als Aktion an
            (quote.Cost>0?"   ·   "+Euro.Show(quote.Cost):""),()=>{  // ↳ Ergänzt die Argumente von Button
                if(App.Act(V.Fish(quote))){  // ↳ Führt den Zweig aus, wenn App.Act(V.Fish(quote))
                    App.Open("");View.Track(V.Player);  // ↳ Ruft App.Open mit "" auf
                }  // ↳ Ende von Bedingung App.Act(V.Fish(quote))
            },  // ↳ Ende von anonyme Funktion
            blocked:(quote.Ok&&onTime)?null:why,primary:true,dark:true,size:18,control:"Uferauftrag");  // ↳ Übergibt (quote.Ok&&onTime)?null:why
    }  // ↳ Ende von FishingWindow
}  // ↳ Ende von Hud
