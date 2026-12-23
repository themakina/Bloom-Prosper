using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Der Weg vom leeren Hof zum ersten Verkauf und weiter zum laufenden Hof als reine Ableitung aus dem Spielstand.
// Die Auskunft löst keinen Auftrag aus, reserviert nichts und verändert keinen Wert.
public enum StartStage { Bed, BedWork, Seed, SeedShop, SowWork, Water, WaterWork, DryWell, Grow, Ripe, HarvestWork, Stock, Selling, Work,  // ↳ Definiert die Aufzählung StartStage
    Expand, Buy, Pickup, PickupWork, Tomorrow, Weed, Coop, Eggs, Fodder, Bank, Frost }  // ↳ Definiert den Auswahlwert Expand

// Tool nennt das Werkzeug der Leiste, mit dem es weitergeht. Leer heißt warten. „coop“ und „bank“ stehen für Stall und Hofkasse,
// „chain“ für die Wirkungskette im Hofbuch.
// Item nennt beim Einkauf die empfohlene Saat, Units die empfohlenen Portionen oder die wartenden Stück.
public sealed record StartStep(StartStage Stage,string Tool,string Title,string Detail,int Site=0,string Item="",int Units=0)  // ↳ Definiert den Datensatz StartStep
{  // ↳ Beginn von StartStep
    public bool Waiting=>Tool=="";  // ↳ Ohne Werkzeug kann nur der Abschluss der laufenden Arbeit abgewartet werden.
    public int SaleLot {get;init;}  // ↳ Verweist für den Liefervergleich auf die konkrete Charge im Kühlraum.
    public string SowCrop {get;init;}="";  // ↳ Nennt die geeignete Kultur unabhängig vom Einkaufsartikel und löst keinen Kauf aus.
}  // ↳ Ende von StartStep

public readonly record struct BedSigns(bool Ready,bool Cross,bool Dry,bool Soggy);  // ↳ Reife und laufende Kreuzung können am selben Beet zusammentreffen.
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public bool HasSold=>F.Stats.GetValueOrDefault("revenue")>0||F.Stats.GetValueOrDefault("sold")>0;  // ↳ HasSold liefert F.Stats.GetValueOrDefault("revenue")>0||F…
    bool Queued(string tool)=>Player.Jobs.Concat(Helper.Jobs).Any(j=>j.Tool==tool);  // ↳ Queued liefert ob es einen Treffer in Player.Jobs.Concat(Helper… gibt
    // Ein vorgemerktes Beet braucht keinen zweiten Klick. So lassen sich mehrere Beete nacheinander vormerken.
    bool Planned(Tile t,string tool)=>Player.Jobs.Concat(Helper.Jobs).Any(j=>j.Id==t.Id&&j.Tool==tool);  // ↳ Planned liefert ob es einen Treffer in Player.Jobs.Concat(Helper… gibt
    bool Thirsty(Tile t)=>t.Crop!=""&&!t.Ready&&!Game.Wet(t)&&S.Water.Need(t)>0;  // ↳ Thirsty liefert t.Crop!=""&&!t.Ready&&!Game.Wet(t)&&S…
    public BedSigns Signs(Tile t){  // ↳ Karte und Inspektor lesen nur die gegenwärtige Kultur und ihre Bodenwerte.
        if(t.Crop=="")return default;  // ↳ Ein geräumtes Beet übernimmt keine Signale der letzten Kultur.
        bool wet=Waterlogged(t);  // ↳ Hohe Feuchte allein beweist keine Staunässe.
        return new(t.Ready,CrossProtected(t),!wet&&Thirsty(t),wet);  // ↳ Dieselbe Mutter wie beim Ernteschutz und derselbe Wasserbedarf wie im Hofrat.
    }  // ↳ Ende der aktuellen Beetzeichen.
    // Beete, die Angestellte übernommen haben, bietet die Führung nicht noch einmal an.
    bool AwaitingHarvest(Tile t)=>t.Ready&&!Planned(t,"harvest")&&!Planned(t,"save_seed")&&!Planned(t,"uproot")&&AssignedWorker(t.Id)==null;  // ↳ Eine vorgemerkte Arbeit hat Vorrang vor einem neuen Vorschlag.
    bool Pickable(Tile t)=>AwaitingHarvest(t)&&!CrossProtected(t);  // ↳ Empfiehlt nur Frischware ohne Verlust einer Kreuzung.
    bool Waterable(Tile t)=>Thirsty(t)&&!Planned(t,"water")&&AssignedWorker(t.Id)==null;  // ↳ Waterable liefert Thirsty(t)&&!Planned(t,"water"…
    bool Sowable(Tile t)=>t.Crop==""&&!Planned(t,"sow")&&AssignedWorker(t.Id)==null;  // ↳ Sowable liefert t.Crop==""&&!Planned(t,"sow"…
    static string Nights(int n)=>n<=1?"nach der nächsten Nacht":$"in {n} Nächten";  // ↳ Nights liefert je nach n<=1 entweder "nach der… oder $"in {n} Nächten"
    // Ein abgelehnter Ernteauftrag nennt den Grund und die Wartezeit.
    static string Unripe(Tile bed)=>bed.Crop==""?"Hier wächst noch nichts. Säe zuerst über „Saatgut“ aus.":  // ↳ Unripe liefert je nach bed.Crop=="" entweder "Hier wächst noch… oder $"Noch nicht…
        $"Noch nicht erntereif. {bed.Definition.Name} braucht noch mindestens {bed.Definition.Days-bed.Age} {(bed.Definition.Days-bed.Age==1?"Nacht":"Nächte")}.";  // ↳ Ergänzt die Deklaration von Unripe

    // Ruhen und Verkaufen warten auf laufende Arbeit. Bis dahin gibt es nichts anzuklicken.
    const string AfterWork="Sobald die Arbeit fertig ist, vergeht die Wartezeit über „Ausruhen“.";  // ↳ Initialisiert AfterWork mit "Sobald die Arbeit fertig ist, vergeht die…
    const string HowToBuy="Im Fachmarkt bezahlst du mit „Direkt bestellen“ und startest danach die Abholung.";  // ↳ Initialisiert HowToBuy mit "Im Fachmarkt bezahlst du mit „Direkt…
    StartStep Working(string then)=>new(StartStage.Work,"",$"{Player.Name} arbeitet noch",then);  // ↳ Working liefert eine neue Instanz mit (StartStage.Work,"",$"{Player.Name}…
    // Günstigste Saat, die im Regal liegt. Auf einem neuen Hof sind das Radieschen.
    string? SeedOnOffer()=>Content.Goods.Keys.Where(k=>Content.Crop(k)&&OnDisplay(k)>0).OrderBy(k=>ShelfPrice(k,1)).ThenBy(k=>k,StringComparer.Ordinal).FirstOrDefault();  // ↳ SeedOnOffer liefert den ersten Treffer oder den Standardwert aus Content.Goods.Keys.Where…
    // Empfohlen wird, was fehlt, höchstens aber, was am Regal liegt und die Kasse hergibt. So bleibt der Entwurf im Fachmarkt bezahlbar.
    int Portions(string crop,int wanted){  // ↳ Definiert Portions mit Rückgabetyp int
        int units=Math.Clamp(wanted,1,Math.Max(1,OnDisplay(crop)));  // ↳ Initialisiert units mit den begrenzten Wert aus (wanted,1,Math.Max(1,OnDisplay(crop)))
        while(units>1&&ShelfPrice(crop,units)>F.Money)units--;  // ↳ Wiederholt den Block, solange units>1&&ShelfPrice(crop,units)>F.Money
        return units;  // ↳ Liefert units
    }  // ↳ Ende von Portions

    public StartStep NextStep()=>NextStep("radish",0);  // ↳ Ohne aktive Auswahl gilt der normale Reihenabstand.
    public StartStep NextStep(string cropKey,int density,int site=0,Func<string,int>? spacing=null){  // ↳ Der Client kann den gewählten Bereich und die Vorgaben anderer Kulturen mitgeben.
        var choice=new SeedChoice(cropKey,density,site,spacing);  // ↳ Die Auswahl gilt nur für diese Abfrage.
        // Läuft der Hof, zählt der Alltag: Dann nennt die Auskunft, was heute ansteht.
        if(Established)return DayStep(choice);  // ↳ Beide Hofphasen prüfen die Saat mit derselben Auswahl.
        string name=Player.Name;  // ↳ Initialisiert name mit Player.Name
        if(Selling)return new(StartStage.Selling,"","Die Ware ist unterwegs",  // ↳ Liefert eine neue Instanz mit (StartStage.Selling,"","Die Ware ist…, falls Selling
            "Bezahlt wird bei der Übergabe. Danach steht der Erlös in der Kasse.");  // ↳ Übergibt "Bezahlt wird bei der Übergabe. Danach…
        if(PendingPurchase is {Carrier:0,FromShop:true})return Fetching(Player);  // ↳ Liefert Fetching(Player), falls PendingPurchase is {Carrier:0…
        // Erst alle reifen Beete vormerken. Dann kommt die Ernte in einem Gang ins Haus.
        if(Stock<Capacity&&F.Tiles.FirstOrDefault(Pickable) is {} ripe){  // ↳ Führt den Zweig aus, wenn Stock<Capacity&&F.Tiles.FirstOrDefault…
            int open=F.Tiles.Count(Pickable);  // ↳ Initialisiert open mit F.Tiles.Count(Pickable)
            return new(StartStage.Ripe,"harvest",open==1?$"{Content.Goods[ripe.Crop].Name} ist erntereif":$"{open} Beete sind erntereif",  // ↳ Liefert eine neue Instanz mit (StartStage.Ripe,"harvest",open=…
                open==1?"Wähle „Ernten“ und klicke das reife Beet an.":"Wähle „Ernten“ und klicke die reifen Beete nacheinander an. Du kannst auch über die Reihe ziehen.",ripe.Id);  // ↳ Übergibt open==1?"Wähle „Ernten“ und klicke das…
        }  // ↳ Ende von Bedingung Stock<Capacity&&F.Tiles…
        // Eine bestäubte Mutterpflanze bleibt für Saat stehen. Ihr Hinweis hat keine Frist und wartet deshalb, solange
        // ein Beet Wasser braucht, das noch niemand gießt. Dann folgt er erst nach dem Gießen weiter unten.
        bool parched=F.Tiles.Any(Waterable);  // ↳ Wahr, solange ein trockenes Beet auf die Gießkanne wartet (Codeprüfung vom 20.12.).
        if(!parched&&CrossStep() is {} seedStep)return seedStep;  // ↳ Ohne trockenes Beet bleibt die Kreuzung vor Einlagern und Verkauf wie bisher.
        if(InHand>0||Queued("harvest")||Queued("deliver"))return new(StartStage.HarvestWork,"",$"{name} bringt die Ernte ins Haus",  // ↳ Liefert eine neue Instanz mit (StartStage.HarvestWork,"",$"{name} bringt…, falls InHand>0||Queued("harvest")||Queued…
            "Erst am Haus eingelagerte Ware kannst du verkaufen. Mit 2× oder 4× geht es schneller.");  // ↳ Übergibt "Erst am Haus eingelagerte Ware kannst du…
        var free=S.Lots.Where(l=>FreeForSale(l)>0).ToList();  // ↳ Die Marktmenge stammt ausschließlich aus dem Hauslager.
        if(free.Count==0&&ColdSaleHint() is {} chilled)return chilled;  // ↳ Verweist gekühlte Ware in den Liefervergleich.
        if(free.Count>0){  // ↳ Führt den Zweig aus, wenn free.Count>0
            int units=free.Sum(Uncommitted);  // ↳ Initialisiert units mit die Summe für free
            // Der Weg zum Markt beginnt erst, wenn keine andere Arbeit mehr ansteht.
            if(Player.Jobs.Count>0)return Working("Sobald die Arbeit fertig ist, verkaufst du die Ernte über „Handel“.");  // ↳ Liefert Working("Sobald die Arbeit fertig ist,…, falls Player.Jobs.Count>0
            return new(StartStage.Stock,"shop","Verkaufe deine Ernte",  // ↳ Liefert eine neue Instanz mit (StartStage.Stock,"shop","Verkaufe deine…
                (units==1?"1 Stück liegt":$"{units} Stück liegen")+" im Haus. Öffne „Handel“ und wähle „Zum Markt bringen“."+  // ↳ Übergibt (units==1?"1 Stück liegt":$"{units} Stück…
                (free.Select(l=>(l.K,l.Q)).Distinct().Count()>1?" Jede Sorte und Güte ist ein eigener Gang.":units>LoadLimit?$" Du trägst {LoadLimit} Stück je Gang.":""));  // ↳ Vervollständigt den Rückgabewert von NextStep
        }  // ↳ Ende von Bedingung free.Count>0
        if(S.Staff!=null&&Crew.FirstOrDefault(w=>w.Load!=null||w.Body.Jobs.Any(j=>j.Tool=="harvest")) is {} harvester)  // ↳ Liefert eine neue Instanz mit (StartStage.HarvestWork,"",$"{harvester…, falls S.Staff!=null&&Crew.FirstOrDefault(w=>w…
            return new(StartStage.HarvestWork,"",$"{harvester.Name} bringt die Ernte ein",  // ↳ Liefert eine neue Instanz mit (StartStage.HarvestWork,"",$"{harvester…
                "Die Ware wird verfügbar, sobald sie im Haus liegt.");  // ↳ Übergibt "Die Ware wird verfügbar, sobald sie im…
        if(F.Tiles.Any(Thirsty)&&CanHolder is {} watering)  // ↳ Liefert eine neue Instanz mit (StartStage.WaterWork,"",$"{watering.Name}…, falls F.Tiles.Any(Thirsty)&&CanHolder is {}…
            return new(StartStage.WaterWork,"",$"{watering.Name} nutzt die Gießkanne",  // ↳ Liefert eine neue Instanz mit (StartStage.WaterWork,"",$"{watering.Name}…
                "Nach diesem Auftrag ist die Kanne wieder frei.");  // ↳ Übergibt "Nach diesem Auftrag ist die Kanne wieder…
        if(F.Tiles.FirstOrDefault(Waterable) is {} dry){  // ↳ Führt den Zweig aus, wenn F.Tiles.FirstOrDefault(Waterable) is {}…
            int open=F.Tiles.Count(Waterable);  // ↳ Initialisiert open mit F.Tiles.Count(Waterable)
            decimal promised=Player.Jobs.Concat(Helper.Jobs).Where(j=>j.Tool=="water").Sum(WaterRequired);  // ↳ Initialisiert promised mit die Summe für Player.Jobs.Concat(Helper.Jobs).Where(j=>j…
            if(S.Water.Can+S.Water.Well-promised>0)return new(StartStage.Water,"water",  // ↳ Liefert eine neue Instanz mit (StartStage.Water,"water", open=…, falls S.Water.Can+S.Water.Well-promised>0
                open==1?$"{Content.Goods[dry.Crop].Name} braucht Wasser":$"{open} Beete brauchen Wasser",  // ↳ Übergibt open==1?$"{Content.Goods[dry.Crop].Name}…
                open==1?$"Wähle „Gießen“ und klicke das Beet an. {name} holt das Wasser am Brunnen.":  // ↳ Übergibt open==1?$"Wähle „Gießen“ und klicke das…
                    $"Wähle „Gießen“ und klicke die Beete nacheinander an. {name} holt das Wasser am Brunnen.",dry.Id);  // ↳ Vervollständigt den Rückgabewert von NextStep
            if(!Queued("water")&&!Queued("fill"))return Busy?Working(AfterWork):new(StartStage.DryWell,"rest","Brunnen und Kanne sind leer",  // ↳ Liefert je nach Busy entweder Working(AfterWork… oder new(StartStage…, falls !Queued("water")&&!Queued("fill")
                WaterOffer(1).Ok?"Über Nacht fließt Wasser nach. Soforthilfe kostet Geld unter „Brunnen → Wasserlieferung“.":  // ↳ Übergibt WaterOffer(1).Ok?"Über Nacht fließt Wasser…
                "Über Nacht fließt Wasser nach. Plane die Nacht über „Ausruhen“.",dry.Id);  // ↳ Vervollständigt den Rückgabewert von NextStep
        }  // ↳ Ende von Bedingung F.Tiles.FirstOrDefault(Waterable…
        if((Queued("water")||Queued("fill"))&&F.Tiles.FirstOrDefault(t=>Thirsty(t)&&AssignedWorker(t.Id)==null) is {} soaking)return new(StartStage.WaterWork,"",$"{name} gießt",  // ↳ Liefert eine neue Instanz mit (StartStage.WaterWork,"",$"{name} gießt",…, falls (Queued("water")||Queued("fill"))&&F…
            "Die Kanne wird am Brunnen gefüllt. Das Beet wird dunkel, sobald es feucht ist.",soaking.Id);  // ↳ Übergibt "Die Kanne wird am Brunnen gefüllt. Das…
        // War ein Beet trocken, nennt die Zeile die Kreuzung erst hier, nach Verkauf und Gießen.
        if(parched&&CrossStep() is {} lateSeed)return lateSeed;  // ↳ Trockene Beete gehen der Kreuzung vor (Codeprüfung vom 20.12.).
        // Zweiter Abschnitt: Nach dem ersten Verkauf wächst der Hof auf drei Beete.
        bool growth=HasSold&&!Established;  // ↳ Initialisiert growth mit HasSold&&!Established
        int laid=BedsLaid;  // ↳ Zählt angelegte und bestellte Beete wie der Lernweg „Dein Hof wächst“ (BP-136.09).
        if(growth&&laid<StarterBeds){  // ↳ Führt den Zweig aus, wenn growth&&laid<StarterBeds
            int missing=StarterBeds-laid;  // ↳ Initialisiert missing mit StarterBeds-laid
            return new(StartStage.Expand,"hoe",missing==1?"Lege ein weiteres Beet an":$"Lege {missing} weitere Beete an",  // ↳ Liefert eine neue Instanz mit (StartStage.Expand,"hoe",missing==1?"Lege…
                "Wähle „Beete“. Male für jedes weitere Beet einen eigenen Strich mit Abstand und bestätige mit „Beete anlegen“.");  // ↳ Erklärt den Pinsel direkt beim ersten Arbeitsschritt.
        }  // ↳ Ende von Bedingung growth&&laid<StarterBeds
        if(S.Staff!=null&&F.Tiles.FirstOrDefault(t=>t.Ready||Thirsty(t)) is {} held&&AssignedWorker(held.Id) is {} busy)  // ↳ Liefert eine neue Instanz mit (StartStage.Work,"",$"{busy.Name} arbeitet…, falls S.Staff!=null&&F.Tiles.FirstOrDefault(t…
            return new(StartStage.Work,"",$"{busy.Name} arbeitet am Beet","Nach dem Auftrag kannst du dort weiterarbeiten.");  // ↳ Liefert eine neue Instanz mit (StartStage.Work,"",$"{busy.Name} arbeitet…
        bool growing=F.Tiles.Any(t=>t.Crop!="");  // ↳ Initialisiert growing mit ob es einen Treffer in F.Tiles gibt
        if(SeedHint(choice,out var empty) is {} sow)return sow;  // ↳ Markiert nur Beete mit einem ausreichend großen freien Saatposten.
        if(empty!=null){  // ↳ Wartende Lieferungen gehen einem neuen Einkauf vor.
            if(Waiting() is {} fetch)return fetch;  // ↳ Liefert fetch, falls Waiting() is {} fetch
            if(!Queued("sow")&&(growth||!growing)&&Supply(empty,choice) is {} supply)return supply;  // ↳ Berücksichtigt den tatsächlichen Fehlbedarf.
        }  // ↳ Ende der Nachschubprüfung bei einem freien Beet.
        // Solange noch gehackt wird, steht das Beet vor der Aussaat.
        if(Queued("sow"))return Player.Jobs.FirstOrDefault()?.Tool=="hoe"?Digging():  // ↳ Liefert je nach Player.Jobs.FirstOrDefaul… entweder Digging() oder new(StartStage…, falls Queued("sow")
            new(StartStage.SowWork,"",$"{name} sät aus","Danach braucht die Saat Wasser.",F.Tiles.FirstOrDefault(t=>t.Crop=="")?.Id??0);  // ↳ Vervollständigt den Rückgabewert von NextStep
        if(Waiting() is {} order)return order;  // ↳ Liefert order, falls Waiting() is {} order
        if(growth&&!HasBought&&PendingPurchase==null&&SeedOnOffer() is {} crop&&F.Money>=ShelfPrice(crop,1)){  // ↳ Führt den Zweig aus, wenn growth&&!HasBought&&PendingPurchase=…
            if(Busy)return Working("Sobald die Arbeit fertig ist, geht es mit dem Einkauf weiter.");  // ↳ Liefert Working("Sobald die Arbeit fertig ist,…, falls Busy
            return new(StartStage.Buy,"shop","Kaufe Saatgut nach",  // ↳ Liefert eine neue Instanz mit (StartStage.Buy,"shop","Kaufe Saatgut…
                $"Fläche und Abstand bestimmen den Bedarf. Öffne „Handel“ und klicke auf den Preis neben {Content.Goods[crop].Name}. {HowToBuy}",0,crop,  // ↳ Erläutert den Nachkauf für die nächste Runde.
                Portions(crop,SeedRefill(crop,choice)));  // ↳ Rechnet alle Flächen einzeln und berücksichtigt den Vorrat derselben Kultur.
        }  // ↳ Ende von Bedingung growth&&!HasBought&&PendingPurch…
        if(growing){  // ↳ Führt den Zweig aus, wenn growing
            if(Busy)return Working(AfterWork);  // ↳ Liefert Working(AfterWork), falls Busy
            var next=F.Tiles.Where(t=>t.Crop!="").MinBy(t=>t.Definition.Days-t.Age)!;  // ↳ Initialisiert next mit F.Tiles.Where(t=>t.Crop!="").MinBy(t=>t…
            int nights=next.Definition.Days-next.Age;  // ↳ Initialisiert nights mit next.Definition.Days-next.Age
            return new(StartStage.Grow,"rest",$"{Content.Goods[next.Crop].Name} wächst",  // ↳ Liefert eine neue Instanz mit (StartStage.Grow,"rest",$"{Content.Goods…
                $"Reif {Nights(nights)}{(nights>1?", wenn das Beet feucht bleibt":"")}. Über „Ausruhen“ vergeht die Wartezeit. Vorher kannst du weitere Beete anlegen.",next.Id);  // ↳ Übergibt $"Reif {Nights(nights)}{(nights>1?", wenn…
        }  // ↳ Ende von Bedingung growing
        if(Queued("hoe"))return Digging();  // ↳ Liefert Digging(), falls Queued("hoe")
        if(F.Tiles.Count>0)return Busy?Working(AfterWork):new(StartStage.Tomorrow,"rest","Kein Saatgut mehr für heute",  // ↳ Liefert je nach Busy entweder Working(AfterWork… oder new(StartStage…, falls F.Tiles.Count>0
            "Das Saatgeschenk gibt es morgen wieder. Über „Ausruhen“ vergeht die Nacht.");  // ↳ Übergibt "Das Saatgeschenk gibt es morgen wieder.…
        return new(StartStage.Bed,"hoe","Lege dein erstes Beet an",  // ↳ Liefert eine neue Instanz mit (StartStage.Bed,"hoe","Lege dein erstes…
            "Wähle „Beete“. Halte die linke Taste und male auf der Wiese. „Beete anlegen“ startet die Arbeit.");  // ↳ Erklärt den Pinsel direkt beim ersten Arbeitsschritt.
    }  // ↳ Ende von NextStep

    StartStep Digging()=>new(StartStage.BedWork,"",  // ↳ Digging liefert eine neue Instanz mit (StartStage.BedWork,"", Player.Jobs.Concat…
        Player.Jobs.Concat(Helper.Jobs).Count(j=>j.Tool=="hoe")>1?$"{Player.Name} legt die Beete an":$"{Player.Name} legt das Beet an",  // ↳ Übergibt Player.Jobs.Concat(Helper.Jobs).Count(j=>j…
        "Danach kannst du aussäen. Mit 2× oder 4× vergeht die Zeit schneller.");  // ↳ Übergibt "Danach kannst du aussäen. Mit 2× oder 4×…

    StartStep Fetching(Agent carrier)=>new(StartStage.PickupWork,"",$"{carrier.Name} holt den Einkauf",  // ↳ Fetching liefert eine neue Instanz mit (StartStage.PickupWork,"",$"{carrier.Name}…
        "Saatgut und Material sind nutzbar, sobald sie am Haus abgeladen sind. Mit 2× oder 4× geht es schneller.");  // ↳ Übergibt "Saatgut und Material sind nutzbar, sobald…

    // Bezahlte Ware wartet am Fachmarkt, bis jemand sie holt.
    StartStep? Waiting(){  // ↳ Definiert Waiting mit Rückgabetyp StartStep?
        if(PendingPurchase is not {FromShop:true} order)return null;  // ↳ Liefert null, falls PendingPurchase is not {FromShop:true}…
        if(order.Carrier>=0)return Fetching(S.People[order.Carrier]);  // ↳ Liefert Fetching(S.People[order.Carrier]), falls order.Carrier>=0
        int units=order.Total()-order.Delivered;  // ↳ Initialisiert units mit order.Total()-order.Delivered
        if(Player.Jobs.Count>0)return Working("Sobald die Arbeit fertig ist, holst du deinen Einkauf am Fachmarkt ab.");  // ↳ Liefert Working("Sobald die Arbeit fertig ist,…, falls Player.Jobs.Count>0
        return new(StartStage.Pickup,"shop","Hole deinen Einkauf ab",  // ↳ Liefert eine neue Instanz mit (StartStage.Pickup,"shop","Hole deinen…
            (units==1?"1 Stück wartet":$"{units} Stück warten")+" bezahlt am Fachmarkt. Öffne „Handel“, wähle „Abholung“ und starte die Abholung. Erst am Haus ist die Ware nutzbar.",0,"",units);  // ↳ Übergibt (units==1?"1 Stück wartet":$"{units} Stück…
    }  // ↳ Ende von Waiting

    // Nächste freie Stelle im 2-m-Raster, die vom Haus aus erreichbar ist. Nur für die Vorschau des ersten Beets.
    public Cell? BedSpot(){  // ↳ Definiert BedSpot mit Rückgabetyp Cell?
        var door=Home.Door;  // ↳ Initialisiert door mit Home.Door
        int x0=door.X-(door.X&1),z0=door.Z-(door.Z&1);  // ↳ Legt x0, z0 vom Typ int an
        var spots=new List<Cell>();  // ↳ Initialisiert spots mit ein neues Objekt vom Typ List<Cell>
        for(int dz=-14;dz<=14;dz+=2)for(int dx=-14;dx<=14;dx+=2){  // ↳ Wiederholt den Schritt, solange dz<=14
            Cell p=new(x0+dx,z0+dz);  // ↳ Initialisiert p mit eine neue Instanz mit (x0+dx,z0+dz)
            if(Math.Abs(p.X-door.X)+Math.Abs(p.Z-door.Z)>=4)spots.Add(p);  // ↳ Ergänzt p in spots, falls Math.Abs(p.X-door.X)+Math.Abs(p.Z-door.Z…
        }  // ↳ Ende von Zählschleife
        // Bevorzugt wird die Wiese schräg vor der Tür, dort liegt auch der erste Blick auf den Hof.
        var plan=InspectBeds(spots.OrderBy(p=>Math.Abs(p.X-door.X-2)+Math.Abs(p.Z-door.Z-3)).ThenByDescending(p=>p.Z).ThenBy(p=>p.X));  // ↳ Initialisiert plan mit InspectBeds(spots.OrderBy(p=>Math.Abs(p…
        return plan.Ready.Count>0?plan.Ready[0]:null;  // ↳ Liefert je nach plan.Ready.Count>0 entweder plan.Ready[0] oder null
    }  // ↳ Ende von BedSpot

    // Eine Karte, die erst später gezeigt wird, muss noch zum Hof passen.
    // Wer schon gesät hat, braucht die Karte zur ersten Aussaat nicht mehr, auch wenn wieder ein Beet frei ist.
    public bool StillCurrent(Bulletin n)=>n.Kind switch{  // ↳ StillCurrent liefert den passenden Fall für n.Kind
        BulletinKind.Discovery when n.Path=="sow"&&F.Stats.GetValueOrDefault("sown")>0=>false,  // ↳ Für BulletinKind.Discovery gilt false
        BulletinKind.Discovery=>Possibilities().Any(e=>e.Key==n.Path&&e.Ready),  // ↳ Für BulletinKind.Discovery gilt ob es einen Treffer in Possibilities() gibt
        BulletinKind.Harvest when n.Path=="harvest"=>F.Tiles.Any(Pickable),  // ↳ Bestäubte Pflanzen halten keine Empfehlung zur Frischernte offen.
        BulletinKind.Supply when n.Path=="water"=>F.Tiles.Any(t=>Thirsty(t)&&!Player.Jobs.Any(j=>j.Id==t.Id&&j.Tool=="water")),  // ↳ Für BulletinKind.Supply gilt ob es einen Treffer in F.Tiles gibt
        BulletinKind.Market when n.Path=="events"=>n.Day==F.Day,  // ↳ Die Karte zu Markttag oder Wanderhändler gilt nur an ihrem Tag, die Hofpost behält sie (BP-088).
        BulletinKind.Market when n.Path=="projekt"=>n.Day==F.Day,  // ↳ Die Karte zu Aufruf, letztem Bautag oder Einweihung eines Dorfprojekts gilt nur an ihrem Tag, die Hofpost behält sie (BP-088.05).
        BulletinKind.Market when n.Path=="stock"=>S.Lots.Any(l=>l.Until==F.Day),  // ↳ Für BulletinKind.Market gilt ob es einen Treffer in S.Lots gibt
        BulletinKind.Market when n.Path=="season"=>n.Day==F.Day,  // ↳ Die Karte zur neuen Jahreszeit gilt nur an ihrem ersten Tag, die Hofpost behält sie.
        BulletinKind.Market or BulletinKind.Warning when n.Path==CarterPath=>n.Day==F.Day,  // ↳ Die Rückkehr des Fuhrmanns erscheint nur an ihrem Tag als Karte (BP-012.07).
        // Die Ankündigung der Dorfschau spricht von heute und morgen.
        BulletinKind.Honour when n.Text.StartsWith("Dorfschau · Heute ist ")||n.Text.StartsWith("Dorfschau · Morgen ist ")=>n.Day==F.Day,  // ↳ Für BulletinKind.Honour gilt n.Day==F.Day
        _=>true  // ↳ Für _ gilt true
    };  // ↳ Ende von StillCurrent
}  // ↳ Ende von Valley
