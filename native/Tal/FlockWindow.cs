using Bloom;
using Godot;

namespace Tal;

public partial class Hud
{
    // Confirmation belongs to this visit, never to the saved flock.
    int rehomeId;
    internal void ResetPoultry()=>rehomeId=0;

    void PoultryWindow(Site coop)
    {
        int index=S.Flocks.FindIndex(f=>f.Id==coop.Id);
        if(index<0)return;
        var f=S.Flocks[index];
        int n=f.Birds.Count;
        bool hasRoom=f.HasSpace;
        bool free=V.Player.Jobs.Count==0&&V.Player.Next==null;
        bool rooster=f.Birds.Any(b=>b.Male&&b.Adult);
        int wheat=F.Items["wheat"];decimal price=V.Game.Cost("wheat");
        var water=S.Water;
        int feedDue=Math.Max(0,f.Need-f.Feed),waterDue=Math.Max(0,f.Need-f.Water);
        bool thirsty=waterDue>water.Can+water.Well;
        bool supplied=feedDue==0&&waterDue==0;
        int eggs=f.Eggs.Count;
        int expires=eggs==0?0:f.Eggs.Min(e=>e.Day)+Valley.ShelfLife("egg")-1-F.Day;
        bool space=V.Stock+eggs<=V.Capacity;

        void Work(string action,int id=0)
        {
            if(App.Act(V.Poultry(coop.Id,action,id)))App.Open("");
        }
        // Work the staff holds here, or the watering can they carry, is not offered to the owner a second time.
        string? staff(string tool)=>V.StaffBlock(tool,coop.Id);
        string Doing(string tool,string own,string done)=>V.StaffHolder(tool,coop.Id) is {} w?$"{w.Name.Split(' ')[0]} {done}":own;
        string? feedHeld=staff("hen_feed"),waterHeld=staff("hen_water"),careHeld=staff("hen_care"),eggsHeld=staff("hen_collect");
        void BuyFeed(int portions)=>OpenStore("wheat",portions);
        string BirdName(Bird bird)=>f.Birds.Any(other=>other.Id!=bird.Id&&other.Name==bird.Name)
            ? bird.Name+" · "+bird.Id : bird.Name;
        void Metric(int x,string label,string value)
        {
            DrawLine(new(x-16,95),new(x-16,144),Line,1.5f);
            T(label,x,103,121,14,Fade);
            T(value,x,134,121,22,Ink,false,true);
        }

        Modal(137,66,1326,730,$"Tierhaltung    /    Tag {F.Day}","Hühnerstall "+(index+1));
        Metric(795,"KASSE",Euro.Show(F.Money));
        Metric(942,"WEIZEN",wheat==1?"1 Portion":$"{wheat} Portionen");
        Metric(1089,"KANNE",$"{water.Can} / {water.LitresPerCan} l");
        Metric(1236,"BRUNNEN",$"{water.Well} l");

        // A hatching egg occupies a place even while the chick is still in the nest.
        T("Bestand",168,215,132,26,Ink,false,true);
        T($"{n} von {Flock.Capacity} Plätzen"+(f.Brood>0?"   ·   1 reserviert":""),296,216,218,17,Fade);
        if(n>0){
            T("Wohlbefinden",540,206,190,17,Ink);
            T(f.Joy+" %",737,206,88,18,f.Joy<30?Rust:Green,right:true);
            Box(540,226,285,8,Line,4);
            if(f.Joy>0)Box(540,226,Math.Max(7,f.Joy*2.85f),8,f.Joy<30?Rust:Green,4);
        }
        if(n==0){
            Box(168,256,657,364,new("eef0e5"),15);
            Icon("coop",497,357,140);
            T("Deine ersten Hühner",199,468,594,27,Ink,true,true);
            T("Eine Henne legt auch ohne Hahn Eier.",199,510,594,20,Green,true);
            T("Für Nachwuchs brauchst du beide und einen freien Platz.",199,543,594,18,Fade,true);
        }
        for(int i=0;i<n;i++){
            var bird=f.Birds[i];
            int y=256+i*(n==Flock.Capacity?52:62);
            Box(168,y,657,49,i%2==0?new("edf0e7"):new("f4f3e9"),11);
            Icon(bird.Adult?"hen":"chick",201,y+25,41);
            T(BirdName(bird),236,y+15,160,18,Ink);
            string sex=bird.Adult?bird.Male?"Hahn":"Henne":bird.Male?"Küken · männlich":"Küken · weiblich";
            T(sex,236,y+36,160,15,Fade);
            T(bird.Age==1?"1 Tag":$"{bird.Age} Tage",410,y+25,94,17,Ink);
            int left=Bird.Mature-bird.Growth;
            bool brooding=bird.Id==f.BroodMother&&f.Brood>0;
            string state=!bird.Adult?(left==1?"Noch 1 Nacht":$"Noch {left} Nächte"):
                brooding?"Brütet":bird.Male?"Ausgewachsen":bird.Resting?"Legepause":"Legehenne";
            T(state,514,y+25,158,17,brooding||!bird.Adult?Green:Fade);
            if(f.CanGive(bird.Id))
                Button(685,y+5,127,39,"Abgeben",()=>rehomeId=bird.Id,
                    blocked:(free)?null:"Die Figur ist beschäftigt. Prüfe den Arbeitsplan.",size:16,control:"Abgeben "+bird.Id);
            else T(!bird.Adult?"Wächst":brooding?"Bei der Brut":"Bei den Küken",684,y+25,129,15,Fade,true);
        }
        // Shared inventory means the next coop competes for the same grain.
        if(n>0){
            int demand=S.Flocks.Sum(group=>group.Need);
            int missing=Math.Max(0,demand-S.Flocks.Sum(group=>group.Feed)-wheat);
            if(n<=4){
                DrawLine(new(168,510),new(825,510),Line,1.5f);
                T("Alle Ställe zusammen",168,542,261,21,Ink,false,true);
                T(missing>0?$"Heute noch {missing} × Weizen zukaufen":"Weizen reicht für heute",
                    439,542,386,17,missing>0?Rust:Green,right:true);
            }
            Box(168,574,657,46,new("f4eddd"),11);
            T("HOFBEDARF JE NACHT",185,597,181,14,Fade);
            T($"{demand} × Weizen   ·   {demand} l Wasser",373,597,260,17,Ink,true);
            T($"Futterwert {Euro.Show(demand*price)}",641,597,166,17,Ink,right:true);
        }

        string tip=!free?"Deine Figur ist unterwegs. Schließe den Stall, damit die Arbeit weitergeht.":
            eggs>0&&expires==0?"Heute läuft die älteste Eiercharge ab. Verkaufe sie vor Mitternacht.":
            thirsty?"Heute reicht das Wasser nicht mehr. Morgen füllt sich der Brunnen.":
            feedDue>wheat?$"Kaufe noch {feedDue-wheat} × Weizen für die heutige Fütterung.":
            !supplied?"Erst mit Futter und Wasser wachsen Küken und legen Hennen Eier.":
            !space?$"Für alle Eier fehlen {V.Stock+eggs-V.Capacity} freie Plätze im Lager.":
            n==0?"Pro Nacht brauchen je zwei Tiere eine Portion Weizen und einen Liter Wasser.":
            eggs==Flock.NestCapacity?"Das Nest ist voll. Sammle Eier ein, damit die Hennen weiterlegen können.":
            f.Joy<30?"Die Hennen legen erst ab 30 % Wohlbefinden. Versorgung und Pflege helfen.":
            f.Brood>0?"Die brütende Henne macht bis zum Schlüpfen eine Legepause.":
            !hasRoom?"Alle Plätze sind belegt. Für Nachwuchs braucht es einen freien Platz.":
            "Nach drei Eiern macht eine Henne eine Nacht Pause. Gute Pflege erhöht die Qualität.";
        Box(168,632,657,66,new("e4eee6"),11);
        Hint(tip,185,653,620,Ink,17,23);
        // Eine Haupthandlung nach Dringlichkeit. Was sonst noch offen ist, zeigen die Mengen in Ocker.
        string lead=n==0?"Henne kaufen":feedDue>wheat?"Futter kaufen":feedDue>0&&feedHeld==null?"Füttern":waterDue>0&&waterHeld==null?"Tränke füllen":
            eggs>0&&space&&eggsHeld==null?"Eier sammeln":"";
        Button(168,712,322,54,$"Henne kaufen   ·   {Euro.Show(Flock.HenPrice)}",()=>Work("hen"),
            blocked:(free&&hasRoom&&F.Money>=Flock.HenPrice)?null:!free?"Die Figur ist beschäftigt.":!hasRoom?"Im Stall ist kein Platz frei.":$"Es fehlen {Bloom.Euro.Show(Flock.HenPrice-F.Money)}. Prüfe die Hofkasse.",primary:lead=="Henne kaufen",control:"Henne kaufen");
        Button(503,712,322,54,rooster?"Hahn vorhanden":$"Hahn kaufen   ·   {Euro.Show(Flock.RoosterPrice)}",()=>Work("rooster"),
            blocked:(free&&hasRoom&&!rooster&&F.Money>=Flock.RoosterPrice)?null:!free?"Die Figur ist beschäftigt.":!hasRoom?"Im Stall ist kein Platz frei.":rooster?"In diesem Stall lebt bereits ein Hahn.":$"Es fehlen {Bloom.Euro.Show(Flock.RoosterPrice-F.Money)}. Prüfe die Hofkasse.",control:"Hahn kaufen");

        // Care is decided once per night. Both actions draw from the farm's actual supplies.
        Box(851,188,581,578,Pine,18);
        T("Für die Nacht",876,222,302,26,Milk,false,true);
        T(n==0?"Stall leer":supplied?"Gut versorgt":"Versorgung offen",1186,222,221,18,
            supplied?Mint:Ochre,right:true);
        void Supply(int x,string image,string label,string amount,bool ready)
        {
            Icon(image,x+24,281,48);
            T(label,x+61,268,187,19,Milk);
            T(amount,x+61,294,194,17,ready?Sub:Ochre);
        }
        Supply(876,"wheat","Futter",$"{f.Feed} / {f.Need} "+(f.Need==1?"Portion":"Portionen"),feedDue==0);
        Supply(1150,"water","Wasser",$"{f.Water} / {f.Need} l in der Tränke",waterDue==0);
        Button(876,322,257,45,n>0&&feedDue==0?"Gefüttert":Doing("hen_feed","Füttern","füttert"),()=>Work("feed"),
            blocked:(free&&feedDue>0&&wheat>=feedDue&&feedHeld==null)?null:!free?"Warte bis zum Arbeitsende.":feedDue>0&&feedHeld!=null?feedHeld:feedDue==0?"Der Futtervorrat reicht aus.":$"Es fehlen {feedDue-wheat} Portionen Futter. Kaufe sie im Fachmarkt.",primary:lead=="Füttern",dark:true,control:"Füttern");
        Button(1150,322,257,45,n>0&&waterDue==0?"Versorgt":Doing("hen_water","Tränke füllen","füllt die Tränke"),()=>Work("water"),
            blocked:(free&&waterDue>0&&!thirsty&&waterHeld==null)?null:!free?"Warte bis zum Arbeitsende.":waterDue>0&&waterHeld!=null?waterHeld:waterDue==0?"Die Tränke ist ausreichend gefüllt.":"Es fehlt Wasser. Prüfe Kanne und Brunnen.",primary:lead=="Tränke füllen",dark:true,control:"Tränke füllen");
        Button(876,377,124,39,$"+1   ·   {Euro.Show(price)}",()=>BuyFeed(1),
            blocked:(F.Money>=price&&wheat<100_000_000)?null:wheat>=100_000_000?"Der Vorrat ist voll.":$"Es fehlen {Bloom.Euro.Show(price-F.Money)}. Prüfe die Hofkasse.",primary:lead=="Futter kaufen",dark:true,size:17,control:"Futter kaufen");
        Button(1009,377,124,39,$"+5   ·   {Euro.Show(price*5)}",()=>BuyFeed(5),
            blocked:(F.Money>=price*5&&wheat<=99_999_995)?null:wheat>99_999_995?"Für fünf Portionen fehlt Platz.":$"Es fehlen {Bloom.Euro.Show(price*5-F.Money)}. Prüfe die Hofkasse.",dark:true,size:17,control:"Vorrat kaufen");
        // While someone of the staff carries the one watering can, it stays with them.
        string? canHeld=V.StaffBlock("fill",V.Well.Id);
        Button(1150,377,257,39,"Kanne füllen",()=>{
            if(App.Act(V.Order("fill",V.Well.At)))App.Open("");
        },
            blocked:(free&&water.Can<water.LitresPerCan&&water.Well>0&&canHeld==null)?null:!free?"Warte bis zum Arbeitsende.":canHeld!=null?canHeld:
                water.Well<=0?"Der Brunnen füllt sich über Nacht.":"Die Kanne ist voll.",dark:true,size:17);
        DrawLine(new(876,435),new(1407,435),Slate,2);
        Icon("hand",900,475,42);
        T("Zuwendung",937,463,251,19,Milk);
        T(f.Cared?"Heute schon gepflegt":"Bis zu 8 Punkte pro Tag",937,488,258,16,Sub);
        Button(1211,453,196,45,f.Cared?"Gepflegt":Doing("hen_care","Pflegen","pflegt"),()=>Work("care"),
            blocked:(free&&n>0&&!f.Cared&&careHeld==null)?null:!free?"Warte bis zum Arbeitsende.":n>0&&!f.Cared&&careHeld!=null?careHeld:n==0?"Es sind keine Hühner im Stall.":"Heute bereits gepflegt.",dark:true,control:"Pflegen");
        DrawLine(new(876,517),new(1407,517),Slate,2);

        Icon("egg",903,570,51);
        T("Nest & Brut",943,557,271,23,Milk,false,true);
        int fertile=f.Eggs.Count(e=>e.Fertile);
        T($"{eggs} / {Flock.NestCapacity} Eier   ·   {fertile} befruchtet",943,585,267,17,Sub);
        if(eggs>0)
            T(expires==0?"Heute fällig":expires==1?"Bis morgen":$"Noch {expires} Tage",1212,571,195,17,
                expires==0?Coral:Mint,right:true);
        string nest=f.Brood>0?(f.Brood==1?"Das Küken schlüpft nach einer versorgten Nacht.":
            $"Das Küken schlüpft nach {f.Brood} versorgten Nächten."):
            f.CanBreed?$"Ein befruchtetes Ei wird zum Brutei. Das Küken schlüpft nach {Flock.BroodDays} versorgten Nächten."+
                (V.Crew.Any(w=>(w.Duties>>Array.IndexOf(Valley.StaffTools,"hen_collect")&1)==1)?" Das Personal lässt es dafür im Nest.":""):
            !hasRoom?"Für die Brut ist kein Platz frei.":
            !rooster?"Ein Hahn ermöglicht befruchtete Eier.":
            "Um zu brüten, brauchen die Elterntiere ein gemeinsames Ei im Nest.";
        Hint(nest,877,629,528,Milk,18,24);
        Button(876,692,257,49,Doing("hen_collect","Eier sammeln","sammelt Eier"),()=>Work("collect"),
            blocked:(free&&eggs>0&&space&&eggsHeld==null)?null:!free?"Warte bis zum Arbeitsende.":eggs>0&&eggsHeld!=null?eggsHeld:eggs==0?"Im Nest liegt noch kein Ei.":"Schaffe Platz im Lager.",primary:lead=="Eier sammeln",dark:true,control:"Eier sammeln");
        Button(1150,692,257,49,f.Brood>0?"Brut läuft":"Ei ausbrüten",()=>Work("breed"),
            blocked:(free&&f.CanBreed)?null:!free?"Warte bis zum Arbeitsende.":nest,dark:true,control:"Ei ausbrüten");

        if(rehomeId==0)return;
        var leaving=f.Birds.Find(b=>b.Id==rehomeId);
        if(leaving==null||!f.CanGive(leaving.Id)){ResetPoultry();return;}
        hits.Clear();
        DrawRect(new(0,0,1600,900),new Color(.01f,.06f,.06f,.62f));
        Modal(448,290,704,320,"Tierhaltung",BirdName(leaving)+" abgeben?",false);
        bool discard=f.Feed>n/2||f.Water>n/2;
        Hint("Das Tier zieht dauerhaft auf einen anderen Hof. Du erhältst dafür kein Geld."+
            (discard?" Überschüssige Rationen entfallen.":""),482,428,631,Ink,20,27);
        CancelButton(482,520,277,54,"Abbrechen",ResetPoultry,control:"Abgabe abbrechen");
        RiskButton(776,520,341,54,"Dauerhaft abgeben",()=>{
            ResetPoultry();Work("give",leaving.Id);
        },true,control:"Abgabe bestätigen");
    }
}
