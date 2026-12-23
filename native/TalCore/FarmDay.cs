using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Der laufende Hof: Nach dem Hofaufbau nennt die Auskunft weiter, was heute ansteht.
// Dringendes steht vorn, Warten am Ende. Auch diese Auskunft löst keinen Auftrag aus und verändert keinen Wert.
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Was Angestellte im Dienst von sich aus übernehmen, nennt die Auskunft nicht noch einmal.
    bool Takes(Worker w,string tool)=>w.Auto&&w.OnDuty&&F.Minutes<w.Until&&  // ↳ Takes liefert w.Auto&&w.OnDuty&&F.Minutes<w.Until&& (w…
        (w.Duties>>Array.IndexOf(StaffTools,tool)&1)!=0&&Level(w,Demand(tool).Field)>=Demand(tool).Level;  // ↳ Verknüpft die Teilausdrücke mit !=
    bool Delegated(Tile t,string tool)=>S.Staff!=null&&By(t.Id) is {} site&&TaskOpen(tool,site)&&Wanted(tool,site)&&Crew.Any(w=>Takes(w,tool));  // ↳ Delegated liefert S.Staff!=null&&By(t.Id) is {}…
    // Unkraut zählt nur, solange es der Kultur schadet. Ein reifes Beet wird geerntet, nicht gejätet.
    bool Weedy(Tile t)=>F.Options.Weeds&&t.Weed&&!t.Ready&&!Planned(t,"weed")&&!Planned(t,"harvest")&&AssignedWorker(t.Id)==null&&!Delegated(t,"weed");  // ↳ Weedy liefert F.Options.Weeds&&t.Weed&&!t…
    // Was die Regenstation heute um Mitternacht versorgt, braucht die Kanne nicht. Die Vorschau verteilt wie der Tagesabschluss.
    HashSet<int> Sprinkled(){  // ↳ Definiert Sprinkled mit Rückgabetyp HashSet<int>
        var served=new HashSet<int>();  // ↳ Initialisiert served mit ein neues Objekt vom Typ HashSet<int>
        if(CurrentStation() is {Auto:true} plan)  // ↳ Eine ausgeschaltete Station ersetzt keinen manuellen Gießgang.
            StationPreview(plan,bed=>served.Add(bed.Id));  // ↳ Nur die heute erreichbaren und vollständig bewässerten Beete auslassen.
        return served;  // ↳ Liefert served
    }  // ↳ Ende von Sprinkled
    bool Tending(Flock f)=>Player.Jobs.Concat(Helper.Jobs).Any(j=>j.Id==f.Id&&j.Tool.StartsWith("hen_"));  // ↳ Tending liefert ob es einen Treffer in Player.Jobs.Concat(Helper… gibt
    // Stallarbeit, für die jemand eingeteilt ist oder die Angestellte im Dienst von sich aus übernehmen, bleibt bei ihnen.
    bool CoopLeft(Flock f,string tool)=>AssignedWorker(f.Id)==null&&  // ↳ CoopLeft liefert AssignedWorker(f.Id)==null&& !(S.Staff!…
        !(S.Staff!=null&&By(f.Id) is {} site&&TaskOpen(tool,site)&&Wanted(tool,site)&&Crew.Any(w=>Takes(w,tool)));  // ↳ Ergänzt die Deklaration von CoopLeft
    // Apfelbäume: Reife Äpfel fallen nach der siebten Nacht, ein trockener Baum wächst nicht weiter.
    // Vorgemerktes und was Angestellte im Dienst übernehmen, nennt die Auskunft nicht.
    bool TreeLeft(FruitTree t,string tool)=>By(t.Id) is {Owner:0} site&&!Player.Jobs.Concat(Helper.Jobs).Any(j=>j.Id==t.Id&&j.Tool==tool)&&  // ↳ TreeLeft liefert By(t.Id) is {Owner:0} site&&!Player.Jobs…
        AssignedWorker(t.Id)==null&&!(S.Staff!=null&&TaskOpen(tool,site)&&Wanted(tool,site)&&Crew.Any(w=>Takes(w,tool)));  // ↳ Verknüpft die Teilausdrücke mit ==

    StartStep DayStep(SeedChoice choice){  // ↳ Behält für den laufenden Hof die aktuelle Auswahl aus der Saatpalette bei.
        // Eigene Wege binden die Figur. Verkauft oder holt jemand anderes, geht es am Hof weiter.
        if(Player.Jobs.Any(j=>j.Tool=="sell")||Trip is {Target:Village,Returning:false,Actor:0})return new(StartStage.Selling,"","Die Ware ist unterwegs",  // ↳ Liefert eine neue Instanz mit (StartStage.Selling,"","Die Ware ist…, falls Player.Jobs.Any(j=>j.Tool=="sell")||Trip…
            "Bezahlt wird bei der Übergabe. Danach steht der Erlös in der Kasse.");  // ↳ Übergibt "Bezahlt wird bei der Übergabe. Danach…
        if(PendingPurchase is {Carrier:0,FromShop:true})return Fetching(Player);  // ↳ Liefert Fetching(Player), falls PendingPurchase is {Carrier:0…
        // Erfrieren heute Nacht Beete ohne Vlies, geht das vor: Vlies ist ein Klick in der Wirkungskette und bindet niemanden.
        if(FrostStep() is {} night)return night;  // ↳ Gibt dem vermeidbaren Frostschaden Vorrang vor den gewöhnlichen Arbeiten.
        // Solange die eigene Figur arbeitet, lassen sich weitere Beete vormerken. Markt, Fachmarkt und Nachtruhe warten auf sie.
        bool own=Player.Jobs.Count>0;  // ↳ Initialisiert own mit Player.Jobs.Count>0
        string? after=null;  // ↳ Initialisiert after mit null
        // Reife Beete zuerst: Dann kommt die Ernte in einem Gang ins Haus und geht zusammen zum Markt.
        var ripe=F.Tiles.Where(t=>Pickable(t)&&!Delegated(t,"harvest")).ToList();  // ↳ Initialisiert ripe mit eine Liste aus F.Tiles.Where(t=>Pickable(t)&&!Delegated(t…
        if(ripe.Count>0&&Stock<Capacity)return new(StartStage.Ripe,"harvest",  // ↳ Liefert eine neue Instanz mit (StartStage.Ripe,"harvest", ripe.Count=…, falls ripe.Count>0&&Stock<Capacity
            ripe.Count==1?$"{Content.Goods[ripe[0].Crop].Name} ist erntereif":$"{ripe.Count} Beete sind erntereif",  // ↳ Übergibt ripe.Count==1?$"{Content.Goods[ripe[0]…
            ripe.Count==1?"Wähle „Ernten“ und klicke das reife Beet an.":"Wähle „Ernten“ und klicke die reifen Beete nacheinander an. Du kannst auch über die Reihe ziehen.",ripe[0].Id);  // ↳ Übergibt ripe.Count==1?"Wähle „Ernten“ und klicke…
        // Ein Baum wird nur ganz abgeerntet. Passt keine Baumernte ins Lager, geht der Verkauf vor.
        var laden=S.Trees.Where(t=>t.Fruit>0&&TreeLeft(t,"pick")).ToList();  // ↳ Initialisiert laden mit eine Liste aus S.Trees.Where(t=>t.Fruit>0&&TreeLeft(t…
        var fits=laden.Where(t=>t.Fruit<=Capacity-Stock).ToList();  // ↳ Initialisiert fits mit eine Liste aus laden.Where(t=>t.Fruit<=Capacity-Stock)
        if(fits.Count>0){  // ↳ Führt den Zweig aus, wenn fits.Count>0
            // Äpfel fallen in der siebten Nacht nach der Reife, spätestens in der ersten Winternacht.
            int frost=F.Season==3?0:F.Season==2?F.Options.Length-F.Date+1:99;  // ↳ Initialisiert frost mit je nach F.Season==3 entweder 0 oder F.Season==2?F…
            int left=Math.Min(fits.Min(t=>t.RipeDay)+6-F.Day,frost);  // ↳ Initialisiert left mit den kleineren Wert aus (fits.Min(t=>t.RipeDay)+6-F.Day,frost)
            var (trees,fruits)=TreeWords(fits);var one=FruitOn(fits[0]);  // ↳ Setzt var (trees,fruits) auf TreeWords(fits)
            return new(StartStage.Ripe,"harvest",fits.Count==1?$"Der {one.Tree} trägt {fits[0].Fruit} reife {one.Plural}":$"{fits.Count} {trees} tragen reife {fruits}",  // ↳ Liefert eine neue Instanz mit (StartStage.Ripe,"harvest",fits.Count=…
                (fits.Count==1?"Wähle „Ernten“ und klicke den Baum an. ":"Wähle „Ernten“ und klicke die Bäume nacheinander an. ")+  // ↳ Übergibt (fits.Count==1?"Wähle „Ernten“ und klicke…
                (left<=0?$"Heute Nacht fallen die {fruits} vom Baum.":left==1?$"Morgen Nacht fallen die {fruits} vom Baum.":$"In {left} Tagen fallen die {fruits} vom Baum."),fits[0].Id);  // ↳ Vervollständigt den Rückgabewert von DayStep
        }  // ↳ Ende von Bedingung fits.Count>0
        var free=S.Lots.Where(l=>FreeForSale(l)>0).ToList();  // ↳ Für Marktmenge und älteste Haltbarkeit gilt derselbe Hausbestand wie im Handel.
        var chilled=!Selling&&free.Count==0?ColdSaleHint():null;  // ↳ Der Liefervergleich wird erst beim Öffnen berechnet.
        if(!own&&chilled!=null&&FindLot(chilled.SaleLot)?.Until==F.Day)return chilled;  // ↳ Macht bei letzter Haltbarkeit rechtzeitig auf die Kühlcharge aufmerksam.
        int units=free.Sum(Uncommitted),due=free.Where(l=>l.Until==F.Day).Sum(Uncommitted);  // ↳ Legt units, due vom Typ int an
        // Verkauft gerade jemand, nimmt der Markt keinen zweiten Auftrag an.
        bool market=units>0&&!Selling;  // ↳ Initialisiert market mit units>0&&!Selling
        string trips=free.Select(l=>(l.K,l.Q)).Distinct().Count()>1?" Jede Sorte und Güte ist ein eigener Gang.":units>LoadLimit?$" Du trägst {LoadLimit} Stück je Gang.":"";  // ↳ Initialisiert trips mit je nach free.Select(l=>(l.K,l.Q))… entweder " Jede Sorte und… oder units>LoadLimit?$…
        const string ToMarket="Öffne „Handel“ und wähle „Zum Markt bringen“.";  // ↳ Initialisiert ToMarket mit "Öffne „Handel“ und wähle „Zum Markt…
        // Was heute zum letzten Mal haltbar ist, geht vor. Ein volles Lager hält die reife Ernte auf.
        if(market&&(due>0||Stock>=Capacity&&ripe.Count>0||laden.Count>0)){  // ↳ Führt den Zweig aus, wenn market&&(due>0||Stock>=Capacity&&ripe…
            if(own)return Working("Sobald die Arbeit fertig ist, verkaufst du über „Handel“.");  // ↳ Liefert Working("Sobald die Arbeit fertig ist,…, falls own
            return due>0?new(StartStage.Stock,"shop",due==1?"1 Stück verdirbt heute Nacht":$"{due} Stück verderben heute Nacht",  // ↳ Liefert je nach due>0 entweder new(StartStage… oder Stock>=Capacity&&…
                    "Was heute zum letzten Mal haltbar ist, verdirbt über Nacht. "+ToMarket+trips):  // ↳ Übergibt "Was heute zum letzten Mal haltbar ist,…
                Stock>=Capacity&&ripe.Count>0?new(StartStage.Stock,"shop","Das Lager ist voll","Die reife Ernte passt erst ins Haus, wenn Platz ist. "+ToMarket+trips):  // ↳ Verknüpft die Teilausdrücke mit &&
                new(StartStage.Stock,"shop",$"Für die {TreeWords(laden).Fruits} fehlt Platz im Lager","Ein Baum wird nur ganz abgeerntet. "+ToMarket+trips);  // ↳ Vervollständigt den Rückgabewert von DayStep
        }  // ↳ Ende von Bedingung market&&(due>0||Stock>…
        // Weidetiere vor den Beeten: Durst und Hunger kosten Schafe und Ziegen Gesundheit, ein trockenes Beet nur Feuchte (BP-052.02).
        if(FoldStep() is {} fold){  // ↳ Tränke oder Heuboden reichen nicht für die Nacht.
            if(!own)return fold;  // ↳ Mit freier Figur geht der Offenstall vor.
            after??="Sobald die Arbeit fertig ist, versorgst du den Offenstall.";  // ↳ Stallarbeit nimmt der Hof erst mit freier Figur an.
        }  // ↳ Ende des Offenstalls.
        // Bienen vor den Beeten: Reicht der Vorrat im Stock nicht für die Nacht, verliert das Volk ein Fünftel (BP-052.01).
        if(HiveStep() is {} hive){  // ↳ Vorrat unter der Zehrung der Nacht und heute zu füttern.
            if(!own)return hive;  // ↳ Mit freier Figur geht der Bienenstand vor.
            after??="Sobald die Arbeit fertig ist, fütterst du die Bienen.";  // ↳ Die Beute wird allein besucht.
        }  // ↳ Ende des Bienenstands.
        // Durst: Die Kanne gibt es einmal. Hält sie jemand vom Personal oder ist der Brunnen leer, geht es mit anderer Arbeit weiter.
        StartStep? later=null;  // ↳ Initialisiert later mit null
        var sprinkled=Sprinkled();  // ↳ Initialisiert sprinkled mit Sprinkled()
        var thirsty=F.Tiles.Where(t=>Waterable(t)&&!sprinkled.Contains(t.Id)&&!Delegated(t,"water")).ToList();  // ↳ Initialisiert thirsty mit eine Liste aus F.Tiles.Where(t=>Waterable(t)&&!sprinkled…
        // Ein Baum mit trockenen Wurzeln verliert jede Nacht einen Tag. Im Winter ruht er, Regen gießt ihn.
        var dry=F.Season!=3&&F.Weather!="rain"?S.Trees.Where(t=>t.Moisture==0&&TreeLeft(t,"roots")).ToList():[];  // ↳ Initialisiert dry mit je nach F.Season!=3&&F.Weather!… entweder S.Trees.Where(t… oder []
        if(thirsty.Count+dry.Count>0){  // ↳ Führt den Zweig aus, wenn thirsty.Count+dry.Count>0
            decimal promised=Player.Jobs.Concat(Helper.Jobs).Where(j=>j.Tool is "water" or "roots").Sum(WaterRequired);  // ↳ Initialisiert promised mit die Summe für Player.Jobs.Concat(Helper.Jobs).Where(j=>j…
            int first=thirsty.Count>0?thirsty[0].Id:dry[0].Id;  // ↳ Initialisiert first mit je nach thirsty.Count>0 entweder thirsty[0].Id oder dry[0].Id
            if(CanHolder is {} watering)later=new(StartStage.WaterWork,"",$"{watering.Name} nutzt die Gießkanne","Nach diesem Auftrag ist die Kanne wieder frei.");  // ↳ Setzt later auf eine neue Instanz mit (StartStage.WaterWork,"",$"{watering.Name}…, falls CanHolder is {} watering
            else if(S.Water.Can+S.Water.Well-promised>0)return thirsty.Count>0?new(StartStage.Water,"water",  // ↳ Sonst gilt die Bedingung S.Water.Can+S.Water.Well-promised>0
                thirsty.Count==1?$"{Content.Goods[thirsty[0].Crop].Name} braucht Wasser":$"{thirsty.Count} Beete brauchen Wasser",  // ↳ Übergibt thirsty.Count==1?$"{Content.Goods[thirsty…
                thirsty.Count==1?$"Wähle „Gießen“ und klicke das Beet an. {Player.Name} holt das Wasser am Brunnen.":  // ↳ Übergibt thirsty.Count==1?$"Wähle „Gießen“ und…
                    $"Wähle „Gießen“ und klicke die Beete nacheinander an. {Player.Name} holt das Wasser am Brunnen.",first):  // ↳ Vervollständigt den Rückgabewert von DayStep
                new(StartStage.Water,"water",dry.Count==1?$"Der {FruitOn(dry[0]).Tree} braucht Wasser":$"{dry.Count} {TreeWords(dry).Trees} brauchen Wasser",  // ↳ Vervollständigt den Rückgabewert von DayStep
                    "Mit trockenen Wurzeln wächst ein Baum nicht weiter. "+(dry.Count==1?"Wähle „Gießen“ und klicke den Baum an.":"Wähle „Gießen“ und klicke die Bäume nacheinander an."),first);  // ↳ Übergibt "Mit trockenen Wurzeln wächst ein Baum…
            else if(!Queued("water")&&!Queued("fill")&&!Queued("roots"))later=new(StartStage.DryWell,"rest","Brunnen und Kanne sind leer",  // ↳ Sonst gilt die Bedingung !Queued("water")&&!Queued("fill")&&!Queued…
                WaterOffer(1).Ok?"Über Nacht fließt Wasser nach. Soforthilfe kostet Geld unter „Brunnen → Wasserlieferung“.":  // ↳ Übergibt WaterOffer(1).Ok?"Über Nacht fließt Wasser…
                "Über Nacht fließt Wasser nach. Plane die Nacht über „Ausruhen“.",first);  // ↳ Vervollständigt die Zuweisung an later
        }  // ↳ Ende von Bedingung thirsty.Count+dry.Count>0
        // Hennen legen nur, wenn Trog und Tränke gefüllt sind. Der Stall wird genannt, sobald sich dort etwas auffüllen lässt.
        // Danach die Eier: Im Nest verderben sie, und ein volles Nest hält die Hennen vom Legen ab.
        // Stallarbeit nimmt der Hof erst an, wenn die eigene Figur frei ist.
        int wheat=F.Items.GetValueOrDefault("wheat"),fodder=0;  // ↳ Legt wheat, fodder vom Typ int an
        StartStep? coop=null;  // ↳ Initialisiert coop mit null
        foreach(var f in S.Flocks.Where(f=>(f.Feed<f.Need||f.Water<f.Need)&&!Tending(f))){  // ↳ Verarbeitet jedes f aus S.Flocks.Where(f=>(f.Feed<f.Need||f…
            // Die Kanne gibt es einmal: Hält sie jemand vom Personal, wartet die Tränke.
            int feed=CoopLeft(f,"hen_feed")?f.Need-f.Feed:0,drink=CoopLeft(f,"hen_water")&&CanHolder==null?f.Need-f.Water:0;  // ↳ Legt feed, drink vom Typ int an
            if(feed>0&&wheat>=feed||drink>0&&S.Water.Can+S.Water.Well>=drink)coop??=new(StartStage.Coop,"coop",  // ↳ Setzt coop nur dann auf new(StartStage.Coop,"coop",…, wenn der Wert fehlt, falls feed>0&&wheat>=feed||drink>0&&S.Water…
                feed>0&&drink>0?"Im Stall fehlen Futter und Wasser":feed>0?"Im Stall fehlt Futter":"Im Stall fehlt Wasser",  // ↳ Übergibt feed>0&&drink>0?"Im Stall fehlen Futter…
                "Nur versorgte Hennen legen Eier. Öffne den Stall und fülle auf, was fehlt.",f.Id);  // ↳ Übergibt "Nur versorgte Hennen legen Eier. Öffne…
            // Futter kauft nur der Hof selbst, auch wenn Angestellte füttern.
            fodder+=Math.Max(0,f.Need-f.Feed);  // ↳ Ergänzt fodder um Math.Max(0,f.Need-f.Feed)
        }  // ↳ Ende von Schleife über S.Flocks.Where(f=>(f.Feed<f…
        if(coop==null&&S.Flocks.FirstOrDefault(f=>f.Eggs.Count>0&&f.Eggs.Count<=Capacity-Stock&&!Tending(f)&&CoopLeft(f,"hen_collect")) is {} nest)  // ↳ Setzt coop auf eine neue Instanz mit (StartStage.Eggs,"coop",nest.Eggs.Count=…, falls coop==null&&S.Flocks.FirstOrDefault(f=>f…
            coop=new(StartStage.Eggs,"coop",nest.Eggs.Count==1?"Im Nest liegt ein Ei":$"Im Nest liegen {nest.Eggs.Count} Eier",  // ↳ Setzt coop auf eine neue Instanz mit (StartStage.Eggs,"coop",nest.Eggs.Count=…
                "Öffne den Stall und wähle „Eier sammeln“. Im Lager kannst du sie verkaufen, im Nest verderben sie nach einigen Tagen.",nest.Id);  // ↳ Übergibt "Öffne den Stall und wähle „Eier sammeln“.…
        if(coop!=null){  // ↳ Führt den Zweig aus, wenn coop!=null
            if(!own)return coop;  // ↳ Liefert coop, falls !own
            after=coop.Stage==StartStage.Eggs?"Sobald die Arbeit fertig ist, sammelst du die Eier im Stall ein.":"Sobald die Arbeit fertig ist, versorgst du den Stall.";  // ↳ Setzt after auf je nach coop.Stage==StartStage… entweder "Sobald die… oder "Sobald die…
        }  // ↳ Ende von Bedingung coop!=null
        var weeds=F.Tiles.Where(Weedy).ToList();  // ↳ Initialisiert weeds mit eine Liste aus F.Tiles.Where(Weedy)
        if(weeds.Count>0)return new(StartStage.Weed,"weed",weeds.Count==1?"Unkraut auf einem Beet":$"Unkraut auf {weeds.Count} Beeten",  // ↳ Liefert eine neue Instanz mit (StartStage.Weed,"weed",weeds.Count=…, falls weeds.Count>0
            "Unkraut senkt mit jeder Nacht die Güte der Ernte. "+  // ↳ Übergibt "Unkraut senkt mit jeder Nacht die Güte…
            (weeds.Count==1?"Wähle „Jäten“ und klicke das Beet an.":"Wähle „Jäten“ und klicke die Beete nacheinander an."),weeds[0].Id);  // ↳ Vervollständigt den Rückgabewert von DayStep
        // Eine Kreuzung für Saat hat keine Frist. Ihr Hinweis folgt nach Verderb, Wasser, Stall und Unkraut und vor Aussaat, Einkauf und Verkauf.
        if(CrossStep() is {} seedStep)return seedStep;  // ↳ Saatreife, Sperre oder Stehenlassen verdecken keine dringende Arbeit mehr (Codeprüfung vom 20.12.).
        if(SeedHint(choice,out var empty) is {} sow)return sow;  // ↳ Dieselbe Bedarfsprüfung wie vor dem ersten Verkauf schützt vor unpassenden Empfehlungen.
        // Bezahlte Ware wartet am Fachmarkt. Holt sie schon jemand, braucht es keinen eigenen Weg.
        // Danach der Einkauf, der fehlt: erst Saat für freie Beete, dann Futter für den Stall. Zuletzt die Ware, die nicht eilt.
        if(PendingPurchase is {FromShop:true,Carrier:<0}){  // ↳ Führt den Zweig aus, wenn PendingPurchase is {FromShop:true…
            if(!own)return Waiting()!;  // ↳ Liefert Waiting()!, falls !own
            after??="Sobald die Arbeit fertig ist, holst du deinen Einkauf am Fachmarkt ab.";  // ↳ Setzt after nur dann auf "Sobald die Arbeit fertig ist,…, wenn der Wert fehlt
        }else if(PendingPurchase==null&&((empty!=null&&!Queued("sow")?Supply(empty,choice):null)??Fodder(fodder-wheat)) is {} supply){  // ↳ Bietet bei fehlender Saat den passenden Nachschub an.
            if(!own)return supply;  // ↳ Liefert supply, falls !own
            after??="Sobald die Arbeit fertig ist, geht es mit dem Einkauf weiter.";  // ↳ Setzt after nur dann auf "Sobald die Arbeit fertig ist,…, wenn der Wert fehlt
        }else if(market){  // ↳ Ende von Bedingung PendingPurchase==null&&((empty!…
            // Wie lange die älteste Ware noch hält, entscheidet, ob der Gang heute lohnt.
            int keep=free.Min(l=>l.Until)-F.Day;  // ↳ Initialisiert keep mit free.Min(l=>l.Until)-F.Day
            if(!own)return new(StartStage.Stock,"shop","Verkaufe deine Ernte",(units==1?"1 Stück liegt":$"{units} Stück liegen")+" zum Verkauf bereit. "+  // ↳ Liefert eine neue Instanz mit (StartStage.Stock,"shop","Verkaufe deine…, falls !own
                (keep<=1?"Die älteste Ware verdirbt morgen Nacht. ":$"Die älteste Ware hält noch {keep} Tage. ")+ToMarket+trips);  // ↳ Vervollständigt den Rückgabewert von DayStep
            after??="Sobald die Arbeit fertig ist, verkaufst du die Ernte über „Handel“.";  // ↳ Setzt after nur dann auf "Sobald die Arbeit fertig ist,…, wenn der Wert fehlt
        }  // ↳ Ende von Bedingung market
        if(!own&&chilled!=null)return chilled;  // ↳ Ohne Hausware lässt sich die gekühlte Charge direkt für das Dorf prüfen.
        if(own)return Working(after??AfterWork);  // ↳ Liefert Working(after??AfterWork), falls own
        if(later is {Waiting:true})return later;  // ↳ Liefert later, falls later is {Waiting:true}
        // Die Nachtruhe beginnt erst, wenn auch Mira zurück ist.
        if(Helper.Jobs.Count>0)return new(StartStage.Work,"",$"{Helper.Name} arbeitet noch",AfterWork);  // ↳ Liefert eine neue Instanz mit (StartStage.Work,"",$"{Helper.Name}…, falls Helper.Jobs.Count>0
        if(later!=null)return later;  // ↳ Liefert later, falls later!=null
        // Vor der Nacht: Eine Rate, für die das Geld fehlt, bucht die Bank nicht von selbst. Vorher gehen Löhne, Kühlstrom
        // und Police des Abends ab, vor einer späteren Rate auch die Steuern von heute, wie im Ruhefenster (RateGap).
        if(Bank.Loan is {Crisis:0} loan&&loan.Due-F.Day<=2&&RateGap(loan).Gap is >0m and var shortRate&&CreditWarning(true) is {} bill)  // ↳ Höchstens zwei Tage vor der Rate und nur mit Fehlbetrag.
            return new(StartStage.Bank,"bank",$"Für die Rate fehlen {Euro.Show(shortRate)}",bill+" Öffne die Hofkasse für Ratenplan und Alternativen.");  // ↳ Derselbe Fehlbetrag wie in der Kreditwarnung.
        if(RescueStep() is {} rescue)return rescue;  // ↳ In der Sanierung der letzte Abend ohne Rate, wenn der Cent über 8,00 € fehlt (BP-072.06).
        // Danach das Finanzamt: Steuern, für die das Geld fehlt, und eine Erklärung kurz vor Fristende (BP-071.10).
        if(TaxStep() is {} tax)return tax;  // ↳ Führt zur Seite Steuern der Hofkasse.
        if(F.Tiles.Any(t=>t.Crop!="")){  // ↳ Führt den Zweig aus, wenn F.Tiles.Any(t=>t.Crop!="")
            var next=F.Tiles.Where(t=>t.Crop!=""&&!t.Ready).MinBy(t=>t.Definition.Days-t.Age);  // ↳ Initialisiert next mit F.Tiles.Where(t=>t.Crop!=""&&!t.Ready)…
            return new(StartStage.Grow,"rest","Für heute ist alles versorgt",  // ↳ Liefert eine neue Instanz mit (StartStage.Grow,"rest","Für heute ist…
                (next==null?"":$"Nächste Ernte: {Content.Goods[next.Crop].Name}, reif {Nights(next.Definition.Days-next.Age)}. ")+"Über „Ausruhen“ vergeht die Nacht.",next?.Id??0);  // ↳ Übergibt (next==null?"":$"Nächste Ernte: {Content…
        }  // ↳ Ende von Bedingung F.Tiles.Any(t=>t.Crop!="")
        if(F.Tiles.Count>0)return new(StartStage.Tomorrow,"rest","Kein Saatgut mehr für heute",  // ↳ Liefert eine neue Instanz mit (StartStage.Tomorrow,"rest","Kein Saatgut…, falls F.Tiles.Count>0
            "Das Saatgeschenk gibt es morgen wieder. Über „Ausruhen“ vergeht die Nacht.");  // ↳ Übergibt "Das Saatgeschenk gibt es morgen wieder.…
        return new(StartStage.Bed,"hoe","Lege ein Beet an",  // ↳ Liefert eine neue Instanz mit (StartStage.Bed,"hoe","Lege ein Beet an",…
            "Wähle „Beete“. Halte die linke Taste und male auf der Wiese. „Beete anlegen“ startet die Arbeit.");  // ↳ Erklärt den Pinsel direkt beim ersten Arbeitsschritt.
    }  // ↳ Ende von DayStep

    // Futter, das am Hof fehlt, gibt es im Fachmarkt. Empfohlen wird nur, was am Regal liegt und die Kasse hergibt.
    StartStep? Fodder(int missing){  // ↳ Definiert Fodder mit Rückgabetyp StartStep?
        if(missing<=0||OnDisplay("wheat")<=0||F.Money<ShelfPrice("wheat",1))return null;  // ↳ Liefert null, falls missing<=0||OnDisplay("wheat")<=0||F…
        return new(StartStage.Fodder,"shop","Im Stall fehlt Futter",  // ↳ Liefert eine neue Instanz mit (StartStage.Fodder,"shop","Im Stall fehlt…
            $"Am Hof liegt zu wenig {RangeGoods["wheat"].Name}. Öffne „Handel“ und dort den „Fachmarkt“. {HowToBuy}",0,"wheat",Portions("wheat",missing));  // ↳ Übergibt $"Am Hof liegt zu wenig {RangeGoods…
    }  // ↳ Ende von Fodder
}  // ↳ Ende von Valley
