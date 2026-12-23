using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // Confirmation belongs to this visit, never to the saved flock.
    int rehomeId;  // ↳ Legt rehomeId vom Typ int an
    internal void ResetPoultry(){rehomeId=0;coopGear=false;coopBreeds=false;coopHen=0;}  // ↳ Jeder Besuch beginnt auf der Seite „Hühner“ ohne gewählte Glucke, die gewählte Rasse bleibt

    // Sperrgrund beim Füttern ohne genug Futter im Lager. Verb und Portion folgen der fehlenden Menge (BP-105.06).
    internal static string FeedShortage(int missing)=>(missing==1?"Es fehlt 1 Portion":$"Es fehlen {missing} Portionen")+" Futter. Kaufe sie im Fachmarkt.";  // ↳ Etwa „Es fehlt 1 Portion Futter.“
    // Hinweis im Hühnerstall, wenn die Eier nicht ins Lager passen. Verb und Platz folgen der Zahl (BP-105.06).
    internal static string EggRoom(int n)=>$"Für alle Eier {Measures.Verb(n,"fehlt","fehlen")} {Many(n,"freier Platz","freie Plätze")} im Lager.";  // ↳ Etwa „Für alle Eier fehlt 1 freier Platz im Lager.“
    void PoultryWindow(Site coop)  // ↳ Definiert die Aktion PoultryWindow
    {  // ↳ Beginn von PoultryWindow
        int index=S.Flocks.FindIndex(f=>f.Id==coop.Id);  // ↳ Initialisiert index mit S.Flocks.FindIndex(f=>f.Id==coop.Id)
        if(index<0)return;  // ↳ Beendet den Aufruf, falls index<0
        var f=S.Flocks[index];  // ↳ Initialisiert f mit S.Flocks[index]
        int n=f.Birds.Count;  // ↳ Initialisiert n mit f.Birds.Count
        bool hasRoom=f.HasSpace;  // ↳ Initialisiert hasRoom mit f.HasSpace
        bool free=V.Player.Jobs.Count==0&&V.Player.Next==null;  // ↳ Initialisiert free mit V.Player.Jobs.Count==0&&V.Player.Next=…
        bool rooster=f.Birds.Any(b=>b.Male&&b.Adult);  // ↳ Initialisiert rooster mit ob es einen Treffer in f.Birds gibt
        int wheat=F.Items["wheat"];decimal price=V.Game.Cost("wheat");  // ↳ Initialisiert wheat mit F.Items["wheat"]
        var water=S.Water;  // ↳ Initialisiert water mit S.Water
        int feedDue=Math.Max(0,f.Need-f.Feed),waterDue=Math.Max(0,f.Need-f.Water);  // ↳ Legt feedDue, waterDue vom Typ int an
        bool thirsty=waterDue>water.Can+water.Well;  // ↳ Initialisiert thirsty mit waterDue>water.Can+water.Well
        bool supplied=feedDue==0&&waterDue==0;  // ↳ Initialisiert supplied mit feedDue==0&&waterDue==0
        bool shut=f.Drinker is {Shut:true};  // ↳ Während der Reinigung bleibt die Rinne leer, bis der Zulauf offen ist
        int eggs=f.Eggs.Count;  // ↳ Initialisiert eggs mit f.Eggs.Count
        int expires=eggs==0?0:f.Eggs.Min(e=>e.Day)+Valley.ShelfLife("egg")-1-F.Day;  // ↳ Initialisiert expires mit je nach eggs==0 entweder 0 oder f.Eggs.Min(e=>e…
        bool space=V.Stock+eggs<=V.Capacity;  // ↳ Initialisiert space mit V.Stock+eggs<=V.Capacity

        void Work(string action,int id=0)  // ↳ Definiert die lokale Funktion Work
        {  // ↳ Beginn von Work
            if(App.Act(V.Poultry(coop.Id,action,id)))App.Open("");  // ↳ Ruft App.Open mit "" auf, falls App.Act(V.Poultry(coop.Id,action,id))
        }  // ↳ Ende von Work
        // Work the staff holds here, or the watering can they carry, is not offered to the owner a second time.
        string? staff(string tool)=>V.StaffBlock(tool,coop.Id);  // ↳ Definiert die lokale Funktion staff
        string Doing(string tool,string own,string done)=>V.StaffHolder(tool,coop.Id) is {} w?$"{w.Name.Split(' ')[0]} {done}":own;  // ↳ Definiert die lokale Funktion Doing
        string? feedHeld=staff("hen_feed"),waterHeld=staff("hen_water"),careHeld=staff("hen_care"),eggsHeld=staff("hen_collect");  // ↳ Legt feedHeld, waterHeld, careHeld, eggsHeld vom Typ string? an
        void BuyFeed(int portions)=>OpenStore("wheat",portions);  // ↳ Definiert die lokale Funktion BuyFeed
        string BirdName(Bird bird)=>f.Birds.Any(other=>other.Id!=bird.Id&&other.Name==bird.Name)  // ↳ Definiert die lokale Funktion BirdName
            ? bird.Name+" · "+bird.Id : bird.Name;  // ↳ Ergänzt die Deklaration von BirdName
        void Metric(int x,string label,string value)  // ↳ Definiert die lokale Funktion Metric
        {  // ↳ Beginn von Metric
            DrawLine(new(x-16,95),new(x-16,144),Line,1.5f);  // ↳ Ruft DrawLine auf
            T(label,x,103,121,14,Fade);  // ↳ Ruft T auf
            T(value,x,134,121,22,Ink,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Metric

        Modal(137,66,1326,730,$"Tierhaltung    /    Tag {F.Day}","Hühnerstall "+(index+1));  // ↳ Ruft Modal auf
        Metric(795,"KASSE",Euro.Show(F.Money));  // ↳ Ruft Metric auf
        Metric(942,"WEIZEN",wheat==1?"1 Portion":$"{wheat} Portionen");  // ↳ Ruft Metric auf
        Metric(1089,"KANNE",$"{water.Can} / {water.LitresPerCan} l");  // ↳ Ruft Metric auf
        Metric(1236,"BRUNNEN",$"{water.Well} l");  // ↳ Ruft Metric auf
        // Drei Seiten: Tiere und tägliche Versorgung, die Ausstattung mit Futterautomat, Tränke, Einstreu und Brutnest sowie die Rassen (BP-051.03).
        TabButton(413,111,112,43,"Hühner",()=>{coopGear=false;coopBreeds=false;},!coopGear&&!coopBreeds,size:16,control:"Seite Hühner",  // ↳ Wechselt zur Seite „Hühner“
            advice:"Tiere, Versorgung für die Nacht, Nest und Brut.");  // ↳ Übergibt die Erklärung
        TabButton(531,111,142,43,"Ausstattung",()=>{coopGear=true;coopBreeds=false;},coopGear,size:16,control:"Seite Ausstattung",  // ↳ Wechselt zur Seite „Ausstattung“
            advice:"Futterautomat, Tanktränke, Einstreu und Brutnest.");  // ↳ Übergibt die Erklärung
        TabButton(679,111,94,43,"Rassen",()=>{coopBreeds=true;coopGear=false;},coopBreeds,size:16,control:"Seite Rassen",  // ↳ Wechselt zur Seite „Rassen“
            advice:"Haushuhn und Hühnerrassen im Vergleich, Herkunft und Kauf.");  // ↳ Übergibt die Erklärung
        if(coopGear){CoopGearPage(coop,f);return;}  // ↳ Zeichnet statt der Tiere die Ausstattung
        if(coopBreeds){CoopBreedPage(coop,f);return;}  // ↳ Zeichnet statt der Tiere die Rassen

        // A hatching egg occupies a place even while the chick is still in the nest.
        T("Bestand",168,215,132,26,Ink,false,true);  // ↳ Zeichnet den Text „Bestand“
        int reserved=(f.Brood>0?1:0)+f.Clutch;  // ↳ Einzelbrut und jedes Brutei im Brutnest halten einen Platz frei
        T($"{n} von {Flock.Capacity} Plätzen"+(reserved>0?$"   ·   {reserved} reserviert":""),296,216,218,17,Fade);  // ↳ Nennt belegte und reservierte Plätze
        if(n>0){  // ↳ Führt den Zweig aus, wenn n>0
            T("Wohlbefinden",540,206,190,17,Ink);  // ↳ Zeichnet den Text „Wohlbefinden“
            T(f.Joy+" %",737,206,88,18,f.Joy<30?Rust:Green,right:true);  // ↳ Ruft T auf
            Box(540,226,285,8,Line,4);  // ↳ Ruft Box auf
            if(f.Joy>0)Box(540,226,Math.Max(7,f.Joy*2.85f),8,f.Joy<30?Rust:Green,4);  // ↳ Ruft Box auf, falls f.Joy>0
        }  // ↳ Ende von Bedingung n>0
        if(n==0){  // ↳ Führt den Zweig aus, wenn n==0
            Box(168,256,657,364,new("eef0e5"),15);  // ↳ Ruft Box auf
            Icon("coop",497,357,140);  // ↳ Ruft Icon auf
            T("Deine ersten Hühner",199,468,594,27,Ink,true,true);  // ↳ Zeichnet den Text „Deine ersten Hühner“
            T("Eine Henne legt auch ohne Hahn Eier.",199,510,594,20,Green,true);  // ↳ Zeichnet den Text „Eine Henne legt auch ohne Hahn Eier.“
            T("Für Nachwuchs brauchst du beide und einen freien Platz.",199,543,594,18,Fade,true);  // ↳ Zeichnet den Text „Für Nachwuchs brauchst du beide und einen freien Platz.“
        }  // ↳ Ende von Bedingung n==0
        bool bred=f.Birds.Any(b=>b.Breed!=null);  // ↳ Lebt eine Rasse im Stall, nennt jede Zeile die Rasse ihres Tiers (BP-051.03)
        for(int i=0;i<n;i++){  // ↳ Wiederholt den Schritt, solange i<n
            var bird=f.Birds[i];  // ↳ Initialisiert bird mit f.Birds[i]
            int y=256+i*(n==Flock.Capacity?52:62);  // ↳ Initialisiert y mit 256+i*(n==Flock.Capacity?52:62)
            Box(168,y,657,49,i%2==0?new("edf0e7"):new("f4f3e9"),11);  // ↳ Ruft Box auf
            Icon(bird.Adult?"hen":"chick",201,y+25,41);  // ↳ Ruft Icon auf
            T(BirdName(bird),236,y+15,160,18,Ink);  // ↳ Ruft T auf
            string sex=bird.Adult?bird.Male?"Hahn":"Henne":bird.Male?"Küken · männlich":"Küken · weiblich";  // ↳ Initialisiert sex mit je nach bird.Adult entweder bird.Male?"Hahn":… oder bird.Male?"Küken…
            T(sex,236,y+36,160,15,Fade);  // ↳ Ruft T auf
            if(bred){T(bird.Age==1?"1 Tag":$"{bird.Age} Tage",410,y+15,94,17,Ink);T(bird.Profile.Short,410,y+36,94,15,Fade);}  // ↳ Mit Rassen im Stall steht die Rasse unter dem Alter
            else T(bird.Age==1?"1 Tag":$"{bird.Age} Tage",410,y+25,94,17,Ink);  // ↳ Nur Haushühner: Alter wie bisher in der Mitte
            int left=Bird.Mature-bird.Growth;  // ↳ Initialisiert left mit Bird.Mature-bird.Growth
            bool brooding=f.Broody(bird.Id);  // ↳ Brütet einzeln oder sitzt als Glucke auf dem Brutnest
            string state=!bird.Adult?(left==1?"Noch 1 Nacht":$"Noch {left} Nächte"):  // ↳ Initialisiert state mit je nach !bird.Adult entweder (left==1?"Noch 1… oder brooding?"Brütet"…
                brooding?"Brütet":bird.Male?"Ausgewachsen":bird.Resting?"Legepause":"Legehenne";  // ↳ Ergänzt den Wert für state
            T(state,514,y+25,158,17,brooding||!bird.Adult?Green:Fade);  // ↳ Ruft T auf
            if(f.CanGive(bird.Id))  // ↳ Bietet „Abgeben“ als Aktion an, falls f.CanGive(bird.Id)
                Button(685,y+5,127,39,"Abgeben",()=>rehomeId=bird.Id,  // ↳ Bietet „Abgeben“ als Aktion an
                    blocked:(free)?null:"Die Figur ist beschäftigt. Prüfe den Arbeitsplan.",size:16,control:"Abgeben "+bird.Id);  // ↳ Übergibt (free)?null:"Die Figur ist beschäftigt.…
            else T(!bird.Adult?"Wächst":brooding?"Bei der Brut":"Bei den Küken",684,y+25,129,15,Fade,true);  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Zählschleife
        // Shared inventory means the next coop competes for the same grain.
        if(n>0){  // ↳ Führt den Zweig aus, wenn n>0
            int demand=S.Flocks.Sum(group=>group.Need);  // ↳ Initialisiert demand mit die Summe für S.Flocks
            int missing=Math.Max(0,demand-S.Flocks.Sum(group=>group.Feed)-wheat);  // ↳ Initialisiert missing mit den größeren Wert aus (0,demand-S.Flocks.Sum(group=>group.Feed…
            if(n<=4){  // ↳ Führt den Zweig aus, wenn n<=4
                DrawLine(new(168,510),new(825,510),Line,1.5f);  // ↳ Ruft DrawLine auf
                T("Alle Ställe zusammen",168,542,261,21,Ink,false,true);  // ↳ Zeichnet den Text „Alle Ställe zusammen“
                T(missing>0?$"Heute noch {missing} × Weizen zukaufen":"Weizen reicht für heute",  // ↳ Ruft T auf
                    439,542,386,17,missing>0?Rust:Green,right:true);  // ↳ Übergibt 439
            }  // ↳ Ende von Bedingung n<=4
            Box(168,574,657,46,new("f4eddd"),11);  // ↳ Ruft Box auf
            T("HOFBEDARF JE NACHT",185,597,181,14,Fade);  // ↳ Zeichnet den Text „HOFBEDARF JE NACHT“
            T($"{demand} × Weizen   ·   {demand} l Wasser",373,597,260,17,Ink,true);  // ↳ Ruft T auf
            T($"Futterwert {Euro.Show(demand*price)}",641,597,166,17,Ink,right:true);  // ↳ Ruft T auf
        }  // ↳ Ende von Bedingung n>0

        string tip=!free?"Deine Figur ist unterwegs. Schließe den Stall, damit die Arbeit weitergeht.":  // ↳ Initialisiert tip mit je nach !free entweder "Deine Figur ist… oder eggs>0&&expires=…
            eggs>0&&expires==0?"Heute läuft die älteste Eiercharge ab. Verkaufe sie vor Mitternacht.":  // ↳ Verknüpft die Teilausdrücke mit &&
            thirsty?"Heute reicht das Wasser nicht mehr. Morgen füllt sich der Brunnen.":  // ↳ Ergänzt den Wert für tip
            feedDue>wheat?$"Kaufe noch {feedDue-wheat} × Weizen für die heutige Fütterung.":  // ↳ Verknüpft die Teilausdrücke mit >
            !supplied?"Erst mit Futter und Wasser wachsen Küken und legen Hennen Eier.":  // ↳ Ergänzt den Wert für tip
            !space?EggRoom(V.Stock+eggs-V.Capacity):  // ↳ Zu wenig Lagerplatz für alle Eier, „fehlt 1 freier Platz“ in der Einzahl.
            n==0?"Je zwei Haushühner brauchen pro Nacht eine Portion Weizen und einen Liter Wasser. Rassen vergleichst du unter Rassen.":  // ↳ Leerer Stall: Bedarf der Hofform und Weg zu den Rassen (BP-051.03)
            eggs==Flock.NestCapacity?"Das Nest ist voll. Sammle Eier ein, damit die Hennen weiterlegen können.":  // ↳ Verknüpft die Teilausdrücke mit ==
            f.Joy<30?"Die Hennen legen erst ab 30 % Wohlbefinden. Versorgung und Pflege helfen.":  // ↳ Verknüpft die Teilausdrücke mit <
            f.Brood>0||f.Nest!=null?"Die brütende Henne macht bis zum Schlüpfen eine Legepause.":  // ↳ Gilt für Einzelbrut und Glucke im Brutnest
            !hasRoom?"Alle Plätze sind belegt. Für Nachwuchs braucht es einen freien Platz.":  // ↳ Ergänzt den Wert für tip
            bred?"Jede Rasse legt in ihrem eigenen Takt, das Haushuhn nach drei Eiern mit einer Nacht Pause. Gute Pflege erhöht die Qualität.":  // ↳ Mit Rassen im Stall verweist der Hinweis auf den Takt der Rasse
            "Nach drei Eiern macht eine Henne eine Nacht Pause. Gute Pflege erhöht die Qualität.";  // ↳ Nur Haushühner: Hinweis wie bisher
        Box(168,632,657,66,new("e4eee6"),11);  // ↳ Ruft Box auf
        Hint(tip,185,653,620,Ink,17,23);  // ↳ Ruft Hint auf
        // Eine Haupthandlung nach Dringlichkeit. Was sonst noch offen ist, zeigen die Mengen in Ocker.
        string lead=n==0?"Henne kaufen":feedDue>wheat?"Futter kaufen":feedDue>0&&feedHeld==null?"Füttern":waterDue>0&&waterHeld==null&&!shut?"Tränke füllen":  // ↳ Initialisiert lead mit je nach n==0 entweder "Henne kaufen" oder feedDue>wheat?"Fu…
            eggs>0&&space&&eggsHeld==null?"Eier sammeln":"";  // ↳ Verknüpft die Teilausdrücke mit &&
        Button(168,712,322,54,$"Henne kaufen   ·   {Euro.Show(Flock.HenPrice)}",()=>Work("hen"),  // ↳ Bietet „Henne kaufen“ als Aktion an
            blocked:(free&&hasRoom&&F.Money>=Flock.HenPrice)?null:!free?"Die Figur ist beschäftigt.":!hasRoom?"Im Stall ist kein Platz frei.":$"Es fehlen {Bloom.Euro.Show(Flock.HenPrice-F.Money)}. Prüfe die Hofkasse.",primary:lead=="Henne kaufen",control:"Henne kaufen");  // ↳ Übergibt (free&&hasRoom&&F.Money>=Flock.HenPrice…
        Button(503,712,322,54,rooster?"Hahn vorhanden":$"Hahn kaufen   ·   {Euro.Show(Flock.RoosterPrice)}",()=>Work("rooster"),  // ↳ Bietet „Hahn kaufen“ als Aktion an
            blocked:(free&&hasRoom&&!rooster&&F.Money>=Flock.RoosterPrice)?null:!free?"Die Figur ist beschäftigt.":!hasRoom?"Im Stall ist kein Platz frei.":rooster?"In diesem Stall lebt bereits ein Hahn.":$"Es fehlen {Bloom.Euro.Show(Flock.RoosterPrice-F.Money)}. Prüfe die Hofkasse.",control:"Hahn kaufen");  // ↳ Übergibt (free&&hasRoom&&!rooster&&F.Money>=Flock…

        // Care is decided once per night. Both actions draw from the farm's actual supplies.
        Box(851,188,581,578,Pine,18);  // ↳ Ruft Box auf
        T("Für die Nacht",876,222,302,26,Milk,false,true);  // ↳ Zeichnet den Text „Für die Nacht“
        T(n==0?"Stall leer":supplied?"Gut versorgt":"Versorgung offen",1186,222,221,18,  // ↳ Ruft T auf
            supplied?Mint:Ochre,right:true);  // ↳ Übergibt supplied?Mint:Ochre
        void Supply(int x,string image,string label,string amount,bool ready)  // ↳ Definiert die lokale Funktion Supply
        {  // ↳ Beginn von Supply
            Icon(image,x+24,281,48);  // ↳ Ruft Icon auf
            T(label,x+61,268,187,19,Milk);  // ↳ Ruft T auf
            T(amount,x+61,294,194,17,ready?Sub:Ochre);  // ↳ Ruft T auf
        }  // ↳ Ende von Supply
        Supply(876,"wheat","Futter",$"{f.Feed} / {f.Need} "+(f.Need==1?"Portion":"Portionen"),feedDue==0);  // ↳ Ruft Supply auf
        Supply(1150,"water","Wasser",$"{f.Water} / {f.Need} l in der Tränke",waterDue==0);  // ↳ Ruft Supply auf
        Button(876,322,257,45,n>0&&feedDue==0?"Gefüttert":Doing("hen_feed","Füttern","füttert"),()=>Work("feed"),  // ↳ Bietet „Füttern“ als Aktion an
            blocked:(free&&feedDue>0&&wheat>=feedDue&&feedHeld==null)?null:!free?"Warte bis zum Arbeitsende.":feedDue>0&&feedHeld!=null?feedHeld:feedDue==0?"Der Futtervorrat reicht aus.":FeedShortage(feedDue-wheat),primary:lead=="Füttern",dark:true,control:"Füttern");  // ↳ Sperrgrund mit der fehlenden Menge Futter.
        Button(1150,322,257,45,n>0&&waterDue==0?"Versorgt":Doing("hen_water","Tränke füllen","füllt die Tränke"),()=>Work("water"),  // ↳ Bietet „Tränke füllen“ als Aktion an
            blocked:(free&&waterDue>0&&!thirsty&&waterHeld==null&&!shut)?null:!free?"Warte bis zum Arbeitsende.":waterDue>0&&waterHeld!=null?waterHeld:waterDue==0?"Die Tränke ist ausreichend gefüllt.":  // ↳ Übergibt den Sperrgrund der Tränke
                shut?"Der Zulauf ist zur Reinigung gesperrt. Öffne ihn unter Ausstattung.":"Es fehlt Wasser. Prüfe Kanne und Brunnen.",primary:lead=="Tränke füllen",dark:true,control:"Tränke füllen");  // ↳ Nach der Reinigung zuerst den Zulauf öffnen
        Button(876,377,124,39,$"+1   ·   {Euro.Show(price)}",()=>BuyFeed(1),  // ↳ Bietet „Futter kaufen“ als Aktion an
            blocked:(F.Money>=price&&wheat<100_000_000)?null:wheat>=100_000_000?"Der Vorrat ist voll.":$"Es fehlen {Bloom.Euro.Show(price-F.Money)}. Prüfe die Hofkasse.",primary:lead=="Futter kaufen",dark:true,size:17,control:"Futter kaufen");  // ↳ Übergibt (F.Money>=price&&wheat<100_000_000…
        Button(1009,377,124,39,$"+5   ·   {Euro.Show(price*5)}",()=>BuyFeed(5),  // ↳ Bietet „Vorrat kaufen“ als Aktion an
            blocked:(F.Money>=price*5&&wheat<=99_999_995)?null:wheat>99_999_995?"Für fünf Portionen fehlt Platz.":$"Es fehlen {Bloom.Euro.Show(price*5-F.Money)}. Prüfe die Hofkasse.",dark:true,size:17,control:"Vorrat kaufen");  // ↳ Übergibt (F.Money>=price*5&&wheat<=99_999_995…
        // While someone of the staff carries the one watering can, it stays with them.
        string? canHeld=V.StaffBlock("fill",V.Well.Id);  // ↳ Initialisiert canHeld mit V.StaffBlock("fill",V.Well.Id)
        Button(1150,377,257,39,"Kanne füllen",()=>{  // ↳ Bietet „Kanne füllen“ als Aktion an
            if(App.Act(V.Order("fill",V.Well.At)))App.Open("");  // ↳ Ruft App.Open mit "" auf, falls App.Act(V.Order("fill",V.Well.At))
        },  // ↳ Ende von anonyme Funktion
            blocked:(free&&water.Can<water.LitresPerCan&&water.Well>0&&canHeld==null)?null:!free?"Warte bis zum Arbeitsende.":canHeld!=null?canHeld:  // ↳ Übergibt (free&&water.Can<water.LitresPerCan&&water…
                water.Well<=0?"Der Brunnen füllt sich über Nacht.":"Die Kanne ist voll.",dark:true,size:17);  // ↳ Verknüpft die Teilausdrücke mit <=
        DrawLine(new(876,435),new(1407,435),Slate,2);  // ↳ Ruft DrawLine auf
        Icon("hand",900,475,42);  // ↳ Ruft Icon auf
        T("Zuwendung",937,463,251,19,Milk);  // ↳ Zeichnet den Text „Zuwendung“
        T(f.Cared?"Heute schon gepflegt":"Bis zu 8 Punkte pro Tag",937,488,258,16,Sub);  // ↳ Ruft T auf
        Button(1211,453,196,45,f.Cared?"Gepflegt":Doing("hen_care","Pflegen","pflegt"),()=>Work("care"),  // ↳ Bietet „Pflegen“ als Aktion an
            blocked:(free&&n>0&&!f.Cared&&careHeld==null)?null:!free?"Warte bis zum Arbeitsende.":n>0&&!f.Cared&&careHeld!=null?careHeld:n==0?"Es sind keine Hühner im Stall.":"Heute bereits gepflegt.",dark:true,control:"Pflegen");  // ↳ Übergibt (free&&n>0&&!f.Cared&&careHeld==null…
        DrawLine(new(876,517),new(1407,517),Slate,2);  // ↳ Ruft DrawLine auf

        Icon("egg",903,570,51);  // ↳ Ruft Icon auf
        T("Nest & Brut",943,557,271,23,Milk,false,true);  // ↳ Zeichnet den Text „Nest & Brut“
        int fertile=f.Eggs.Count(e=>e.Fertile);  // ↳ Initialisiert fertile mit f.Eggs.Count(e=>e.Fertile)
        T($"{eggs} / {Flock.NestCapacity} Eier   ·   {fertile} befruchtet",943,585,267,17,Sub);  // ↳ Ruft T auf
        if(eggs>0)  // ↳ Ruft T auf, falls eggs>0
            T(expires==0?"Heute fällig":expires==1?"Bis morgen":$"Noch {expires} Tage",1212,571,195,17,  // ↳ Ruft T auf
                expires==0?Coral:Mint,right:true);  // ↳ Übergibt expires==0?Coral:Mint
        string nest=f.Nest!=null?(f.Clutch==1?"Im Brutnest liegt ein Brutei.":$"Im Brutnest liegen {f.Clutch} Bruteier.")+" Weitere markierst du unter Ausstattung.":  // ↳ Das Brutnest ersetzt solange die Einzelbrut
            f.Brood>0?(f.Brood==1?"Das Küken schlüpft nach einer versorgten Nacht.":  // ↳ Initialisiert nest mit je nach f.Brood>0 entweder (f.Brood==1?"Das… oder f.CanBreed?$"Ein…
            $"Das Küken schlüpft nach {f.Brood} versorgten Nächten.")+(f.BroodBreed is {} line?$" Es wird ein {Flock.Hen(line).Name}.":""):  // ↳ Reinrassige Einzelbrut nennt ihre Rasse (BP-051.03)
            f.CanBreed?$"Ein befruchtetes Ei wird zum Brutei. Das Küken schlüpft nach {Flock.BroodDays} versorgten Nächten."+  // ↳ Ergänzt den Wert für nest
                (V.Crew.Any(w=>(w.Duties>>Array.IndexOf(Valley.StaffTools,"hen_collect")&1)==1)?" Das Personal lässt es dafür im Nest.":""):  // ↳ Ergänzt den Wert für nest
            !hasRoom?"Für die Brut ist kein Platz frei.":  // ↳ Ergänzt den Wert für nest
            !rooster?"Ein Hahn ermöglicht befruchtete Eier.":  // ↳ Ergänzt den Wert für nest
            "Um zu brüten, brauchen die Elterntiere ein gemeinsames Ei im Nest.";  // ↳ Ergänzt den Wert für nest
        Hint(nest,877,629,528,Milk,18,24);  // ↳ Ruft Hint auf
        Button(876,692,257,49,Doing("hen_collect","Eier sammeln","sammelt Eier"),()=>Work("collect"),  // ↳ Bietet „Eier sammeln“ als Aktion an
            blocked:(free&&eggs>0&&space&&eggsHeld==null)?null:!free?"Warte bis zum Arbeitsende.":eggs>0&&eggsHeld!=null?eggsHeld:eggs==0?"Im Nest liegt noch kein Ei.":"Schaffe Platz im Lager.",primary:lead=="Eier sammeln",dark:true,control:"Eier sammeln");  // ↳ Übergibt (free&&eggs>0&&space&&eggsHeld==null…
        Button(1150,692,257,49,f.Brood>0?"Brut läuft":f.Nest!=null?"Brutnest belegt":"Ei ausbrüten",()=>Work("breed"),  // ↳ Bietet „Ei ausbrüten“ als Aktion an
            blocked:(free&&f.CanBreed)?null:!free?"Warte bis zum Arbeitsende.":nest,dark:true,control:"Ei ausbrüten");  // ↳ Übergibt (free&&f.CanBreed)?null:!free?"Warte bis…

        if(rehomeId==0)return;  // ↳ Beendet den Aufruf, falls rehomeId==0
        var leaving=f.Birds.Find(b=>b.Id==rehomeId);  // ↳ Initialisiert leaving mit f.Birds.Find(b=>b.Id==rehomeId)
        if(leaving==null||!f.CanGive(leaving.Id)){ResetPoultry();return;}  // ↳ Führt den Zweig aus, wenn leaving==null||!f.CanGive(leaving.Id)
        hits.Clear();  // ↳ Leert hits
        DrawRect(new(0,0,1600,900),new Color(.01f,.06f,.06f,.62f));  // ↳ Ruft DrawRect auf
        Modal(448,290,704,320,"Tierhaltung",BirdName(leaving)+" abgeben?",false);  // ↳ Ruft Modal auf
        int after=f.NeedWithout(leaving.Id);  // ↳ Bedarf ohne das abgegebene Tier, mit den Rationen der Rassen wie im Kern
        bool discard=f.Feed>after||f.Water>after;  // ↳ Was danach über dem Bedarf im Trog oder in der Rinne liegt, entfällt
        Hint("Das Tier zieht dauerhaft auf einen anderen Hof. Du erhältst dafür kein Geld."+  // ↳ Ruft Hint auf
            (discard?" Überschüssige Rationen entfallen.":""),482,428,631,Ink,20,27);  // ↳ Ergänzt die Argumente von Hint
        CancelButton(482,520,277,54,"Abbrechen",ResetPoultry,control:"Abgabe abbrechen");  // ↳ Ruft CancelButton auf
        RiskButton(776,520,341,54,"Dauerhaft abgeben",()=>{  // ↳ Ruft RiskButton auf
            ResetPoultry();Work("give",leaving.Id);  // ↳ Ruft ResetPoultry auf
        },true,control:"Abgabe bestätigen");  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von PoultryWindow
}  // ↳ Ende von Hud
