using Bloom;
namespace Tal;

// Der laufende Hof: Nach dem Hofaufbau nennt die Auskunft weiter, was heute ansteht.
// Dringendes steht vorn, Warten am Ende. Auch diese Auskunft löst keinen Auftrag aus und verändert keinen Wert.
public sealed partial class Valley
{
    // Was Angestellte im Dienst von sich aus übernehmen, nennt die Auskunft nicht noch einmal.
    bool Takes(Worker w,string tool)=>w.Auto&&w.OnDuty&&F.Minutes<w.Until&&
        (w.Duties>>Array.IndexOf(StaffTools,tool)&1)!=0&&Level(w,Demand(tool).Field)>=Demand(tool).Level;
    bool Delegated(Tile t,string tool)=>S.Staff!=null&&By(t.Id) is {} site&&TaskOpen(tool,site)&&Wanted(tool,site)&&Crew.Any(w=>Takes(w,tool));
    // Unkraut zählt nur, solange es der Kultur schadet. Ein reifes Beet wird geerntet, nicht gejätet.
    bool Weedy(Tile t)=>F.Options.Weeds&&t.Weed&&!t.Ready&&!Planned(t,"weed")&&!Planned(t,"harvest")&&AssignedWorker(t.Id)==null&&!Delegated(t,"weed");
    // Was die Regenstation heute um Mitternacht versorgt, braucht die Kanne nicht. Die Vorschau verteilt wie der Tagesabschluss.
    HashSet<int> Sprinkled(){
        var served=new HashSet<int>();
        if(Pump is {Owner:0} pump){
            var w=S.Water;var program=w.Settings();
            w.Supply(Irrigated(pump,program.Radius),w.Auto,w.Limit,program,false,null,null,bed=>served.Add(bed.Id));
        }
        return served;
    }
    bool Tending(Flock f)=>Player.Jobs.Concat(Helper.Jobs).Any(j=>j.Id==f.Id&&j.Tool.StartsWith("hen_"));
    // Stallarbeit, für die jemand eingeteilt ist oder die Angestellte im Dienst von sich aus übernehmen, bleibt bei ihnen.
    bool CoopLeft(Flock f,string tool)=>AssignedWorker(f.Id)==null&&
        !(S.Staff!=null&&By(f.Id) is {} site&&TaskOpen(tool,site)&&Wanted(tool,site)&&Crew.Any(w=>Takes(w,tool)));
    // Apfelbäume: Reife Äpfel fallen nach der siebten Nacht, ein trockener Baum wächst nicht weiter.
    // Vorgemerktes und was Angestellte im Dienst übernehmen, nennt die Auskunft nicht.
    bool TreeLeft(FruitTree t,string tool)=>By(t.Id) is {Owner:0} site&&!Player.Jobs.Concat(Helper.Jobs).Any(j=>j.Id==t.Id&&j.Tool==tool)&&
        AssignedWorker(t.Id)==null&&!(S.Staff!=null&&TaskOpen(tool,site)&&Wanted(tool,site)&&Crew.Any(w=>Takes(w,tool)));

    StartStep DayStep(){
        // Eigene Wege binden die Figur. Verkauft oder holt jemand anderes, geht es am Hof weiter.
        if(Player.Jobs.Any(j=>j.Tool=="sell")||Trip is {Target:Village,Returning:false,Actor:0})return new(StartStage.Selling,"","Die Ware ist unterwegs",
            "Bezahlt wird bei der Übergabe. Danach steht der Erlös in der Kasse.");
        if(PendingPurchase is {Carrier:0,FromShop:true})return Fetching(Player);
        // Erfrieren heute Nacht Beete ohne Vlies, geht das vor: Vlies ist ein Klick in der Wirkungskette und bindet niemanden.
        if(FrostStep() is {} night)return night;
        // Solange die eigene Figur arbeitet, lassen sich weitere Beete vormerken. Markt, Fachmarkt und Nachtruhe warten auf sie.
        bool own=Player.Jobs.Count>0;
        string? after=null;
        // Reife Beete zuerst: Dann kommt die Ernte in einem Gang ins Haus und geht zusammen zum Markt.
        var ripe=F.Tiles.Where(t=>Pickable(t)&&!Delegated(t,"harvest")).ToList();
        if(ripe.Count>0&&Stock<Capacity)return new(StartStage.Ripe,"harvest",
            ripe.Count==1?$"{Content.Goods[ripe[0].Crop].Name} ist erntereif":$"{ripe.Count} Beete sind erntereif",
            ripe.Count==1?"Wähle „Ernten“ und klicke das reife Beet an.":"Wähle „Ernten“ und klicke die reifen Beete nacheinander an. Du kannst auch über die Reihe ziehen.",ripe[0].Id);
        // Ein Baum wird nur ganz abgeerntet. Passt keine Baumernte ins Lager, geht der Verkauf vor.
        var laden=S.Trees.Where(t=>t.Fruit>0&&TreeLeft(t,"pick")).ToList();
        var fits=laden.Where(t=>t.Fruit<=Capacity-Stock).ToList();
        if(fits.Count>0){
            // Äpfel fallen in der siebten Nacht nach der Reife, spätestens in der ersten Winternacht.
            int frost=F.Season==3?0:F.Season==2?F.Options.Length-F.Date+1:99;
            int left=Math.Min(fits.Min(t=>t.RipeDay)+6-F.Day,frost);
            return new(StartStage.Ripe,"harvest",fits.Count==1?$"Der Apfelbaum trägt {fits[0].Fruit} reife Äpfel":$"{fits.Count} Apfelbäume tragen reife Äpfel",
                (fits.Count==1?"Wähle „Ernten“ und klicke den Baum an. ":"Wähle „Ernten“ und klicke die Bäume nacheinander an. ")+
                (left<=0?"Heute Nacht fallen die Äpfel vom Baum.":left==1?"Morgen Nacht fallen die Äpfel vom Baum.":$"In {left} Tagen fallen die Äpfel vom Baum."),fits[0].Id);
        }
        var free=S.Lots.Where(l=>Uncommitted(l)>0&&!IngredientHeld(l.K,l.Q)).ToList();
        int units=free.Sum(Uncommitted),due=free.Where(l=>l.Until==F.Day).Sum(Uncommitted);
        // Verkauft gerade jemand, nimmt der Markt keinen zweiten Auftrag an.
        bool market=units>0&&!Selling;
        string trips=free.Select(l=>(l.K,l.Q)).Distinct().Count()>1?" Jede Sorte und Güte ist ein eigener Gang.":units>LoadLimit?$" Du trägst {LoadLimit} Stück je Gang.":"";
        const string ToMarket="Öffne „Handel“ und wähle „Zum Markt bringen“.";
        // Was heute zum letzten Mal haltbar ist, geht vor. Ein volles Lager hält die reife Ernte auf.
        if(market&&(due>0||Stock>=Capacity&&ripe.Count>0||laden.Count>0)){
            if(own)return Working("Sobald die Arbeit fertig ist, verkaufst du über „Handel“.");
            return due>0?new(StartStage.Stock,"shop",due==1?"1 Stück verdirbt heute Nacht":$"{due} Stück verderben heute Nacht",
                    "Was heute zum letzten Mal haltbar ist, verdirbt über Nacht. "+ToMarket+trips):
                Stock>=Capacity&&ripe.Count>0?new(StartStage.Stock,"shop","Das Lager ist voll","Die reife Ernte passt erst ins Haus, wenn Platz ist. "+ToMarket+trips):
                new(StartStage.Stock,"shop","Für die Äpfel fehlt Platz im Lager","Ein Baum wird nur ganz abgeerntet. "+ToMarket+trips);
        }
        // Durst: Die Kanne gibt es einmal. Hält sie jemand vom Personal oder ist der Brunnen leer, geht es mit anderer Arbeit weiter.
        StartStep? later=null;
        var sprinkled=Sprinkled();
        var thirsty=F.Tiles.Where(t=>Waterable(t)&&!sprinkled.Contains(t.Id)&&!Delegated(t,"water")).ToList();
        // Ein Baum mit trockenen Wurzeln verliert jede Nacht einen Tag. Im Winter ruht er, Regen gießt ihn.
        var dry=F.Season!=3&&F.Weather!="rain"?S.Trees.Where(t=>t.Moisture==0&&TreeLeft(t,"roots")).ToList():[];
        if(thirsty.Count+dry.Count>0){
            decimal promised=Player.Jobs.Concat(Helper.Jobs).Where(j=>j.Tool is "water" or "roots").Sum(WaterRequired);
            int first=thirsty.Count>0?thirsty[0].Id:dry[0].Id;
            if(CanHolder is {} watering)later=new(StartStage.WaterWork,"",$"{watering.Name} nutzt die Gießkanne","Nach diesem Auftrag ist die Kanne wieder frei.");
            else if(S.Water.Can+S.Water.Well-promised>0)return thirsty.Count>0?new(StartStage.Water,"water",
                thirsty.Count==1?$"{Content.Goods[thirsty[0].Crop].Name} braucht Wasser":$"{thirsty.Count} Beete brauchen Wasser",
                thirsty.Count==1?$"Wähle „Gießen“ und klicke das Beet an. {Player.Name} holt das Wasser am Brunnen.":
                    $"Wähle „Gießen“ und klicke die Beete nacheinander an. {Player.Name} holt das Wasser am Brunnen.",first):
                new(StartStage.Water,"water",dry.Count==1?"Der Apfelbaum braucht Wasser":$"{dry.Count} Apfelbäume brauchen Wasser",
                    "Mit trockenen Wurzeln wächst ein Baum nicht weiter. "+(dry.Count==1?"Wähle „Gießen“ und klicke den Baum an.":"Wähle „Gießen“ und klicke die Bäume nacheinander an."),first);
            else if(!Queued("water")&&!Queued("fill")&&!Queued("roots"))later=new(StartStage.DryWell,"rest","Brunnen und Kanne sind leer",
                WaterOffer(1).Ok?"Über Nacht fließt Wasser nach. Soforthilfe kostet Geld unter „Brunnen → Wasserlieferung“.":
                "Über Nacht fließt Wasser nach. Plane die Nacht über „Ausruhen“.",first);
        }
        // Hennen legen nur, wenn Trog und Tränke gefüllt sind. Der Stall wird genannt, sobald sich dort etwas auffüllen lässt.
        // Danach die Eier: Im Nest verderben sie, und ein volles Nest hält die Hennen vom Legen ab.
        // Stallarbeit nimmt der Hof erst an, wenn die eigene Figur frei ist.
        int wheat=F.Items.GetValueOrDefault("wheat"),fodder=0;
        StartStep? coop=null;
        foreach(var f in S.Flocks.Where(f=>(f.Feed<f.Need||f.Water<f.Need)&&!Tending(f))){
            // Die Kanne gibt es einmal: Hält sie jemand vom Personal, wartet die Tränke.
            int feed=CoopLeft(f,"hen_feed")?f.Need-f.Feed:0,drink=CoopLeft(f,"hen_water")&&CanHolder==null?f.Need-f.Water:0;
            if(feed>0&&wheat>=feed||drink>0&&S.Water.Can+S.Water.Well>=drink)coop??=new(StartStage.Coop,"coop",
                feed>0&&drink>0?"Im Stall fehlen Futter und Wasser":feed>0?"Im Stall fehlt Futter":"Im Stall fehlt Wasser",
                "Nur versorgte Hennen legen Eier. Öffne den Stall und fülle auf, was fehlt.",f.Id);
            // Futter kauft nur der Hof selbst, auch wenn Angestellte füttern.
            fodder+=Math.Max(0,f.Need-f.Feed);
        }
        if(coop==null&&S.Flocks.FirstOrDefault(f=>f.Eggs.Count>0&&f.Eggs.Count<=Capacity-Stock&&!Tending(f)&&CoopLeft(f,"hen_collect")) is {} nest)
            coop=new(StartStage.Eggs,"coop",nest.Eggs.Count==1?"Im Nest liegt ein Ei":$"Im Nest liegen {nest.Eggs.Count} Eier",
                "Öffne den Stall und wähle „Eier sammeln“. Im Lager kannst du sie verkaufen, im Nest verderben sie nach einigen Tagen.",nest.Id);
        if(coop!=null){
            if(!own)return coop;
            after=coop.Stage==StartStage.Eggs?"Sobald die Arbeit fertig ist, sammelst du die Eier im Stall ein.":"Sobald die Arbeit fertig ist, versorgst du den Stall.";
        }
        var weeds=F.Tiles.Where(Weedy).ToList();
        if(weeds.Count>0)return new(StartStage.Weed,"weed",weeds.Count==1?"Unkraut auf einem Beet":$"Unkraut auf {weeds.Count} Beeten",
            "Unkraut senkt mit jeder Nacht die Güte der Ernte. "+
            (weeds.Count==1?"Wähle „Jäten“ und klicke das Beet an.":"Wähle „Jäten“ und klicke die Beete nacheinander an."),weeds[0].Id);
        var empty=F.Tiles.FirstOrDefault(Sowable);
        if(empty!=null&&F.Seeds.Keys.Any(k=>Content.Crop(k)&&FreeSeed(k)>0)){
            int open=F.Tiles.Count(Sowable);
            return new(StartStage.Seed,"sow",open==1?"Säe auf dem freien Beet aus":$"Säe auf {open} freien Beeten aus",
                open==1?"Wähle „Saatgut“, dann eine Art mit Vorrat und klicke das Beet an.":
                    "Wähle „Saatgut“, dann eine Art mit Vorrat und klicke die freien Beete nacheinander an.",empty.Id);
        }
        // Bezahlte Ware wartet am Fachmarkt. Holt sie schon jemand, braucht es keinen eigenen Weg.
        // Danach der Einkauf, der fehlt: erst Saat für freie Beete, dann Futter für den Stall. Zuletzt die Ware, die nicht eilt.
        if(PendingPurchase is {FromShop:true,Carrier:<0}){
            if(!own)return Waiting()!;
            after??="Sobald die Arbeit fertig ist, holst du deinen Einkauf am Fachmarkt ab.";
        }else if(PendingPurchase==null&&((empty!=null&&!Queued("sow")?Supply(empty):null)??Fodder(fodder-wheat)) is {} supply){
            if(!own)return supply;
            after??="Sobald die Arbeit fertig ist, geht es mit dem Einkauf weiter.";
        }else if(market){
            // Wie lange die älteste Ware noch hält, entscheidet, ob der Gang heute lohnt.
            int keep=free.Min(l=>l.Until)-F.Day;
            if(!own)return new(StartStage.Stock,"shop","Verkaufe deine Ernte",(units==1?"1 Stück liegt":$"{units} Stück liegen")+" zum Verkauf bereit. "+
                (keep<=1?"Die älteste Ware verdirbt morgen Nacht. ":$"Die älteste Ware hält noch {keep} Tage. ")+ToMarket+trips);
            after??="Sobald die Arbeit fertig ist, verkaufst du die Ernte über „Handel“.";
        }
        if(own)return Working(after??AfterWork);
        if(later is {Waiting:true})return later;
        // Die Nachtruhe beginnt erst, wenn auch Mira zurück ist.
        if(Helper.Jobs.Count>0)return new(StartStage.Work,"",$"{Helper.Name} arbeitet noch",AfterWork);
        if(later!=null)return later;
        // Vor der Nacht: Eine Rate, für die das Geld fehlt, bucht die Bank nicht von selbst.
        if(Bank.Loan is {Crisis:0} loan&&loan.Due-F.Day<=2&&loan.Next.Total>F.Money&&CreditWarning(true) is {} bill)
            return new(StartStage.Bank,"bank",$"Für die Rate fehlen {Euro.Show(loan.Next.Total-F.Money)}",bill+" Öffne die Hofkasse für Ratenplan und Alternativen.");
        if(F.Tiles.Any(t=>t.Crop!="")){
            var next=F.Tiles.Where(t=>t.Crop!=""&&!t.Ready).MinBy(t=>t.Definition.Days-t.Age);
            return new(StartStage.Grow,"rest","Für heute ist alles versorgt",
                (next==null?"":$"Nächste Ernte: {Content.Goods[next.Crop].Name}, reif {Nights(next.Definition.Days-next.Age)}. ")+"Über „Ausruhen“ vergeht die Nacht.",next?.Id??0);
        }
        if(F.Tiles.Count>0)return new(StartStage.Tomorrow,"rest","Kein Saatgut mehr für heute",
            "Das Saatgeschenk gibt es morgen wieder. Über „Ausruhen“ vergeht die Nacht.");
        return new(StartStage.Bed,"hoe","Lege ein Beet an",
            "Wähle „Beete“, ziehe ein Feld auf deiner Wiese auf und bestätige mit „Beete anlegen“.");
    }

    // Futter, das am Hof fehlt, gibt es im Fachmarkt. Empfohlen wird nur, was am Regal liegt und die Kasse hergibt.
    StartStep? Fodder(int missing){
        if(missing<=0||OnDisplay("wheat")<=0||F.Money<ShelfPrice("wheat",1))return null;
        return new(StartStage.Fodder,"shop","Im Stall fehlt Futter",
            $"Am Hof liegt zu wenig {RangeGoods["wheat"].Name}. Öffne „Handel“ und dort den „Fachmarkt“. {HowToBuy}",0,"wheat",Portions("wheat",missing));
    }
}
