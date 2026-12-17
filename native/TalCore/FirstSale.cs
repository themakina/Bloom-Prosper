using Bloom;
namespace Tal;

// Der Weg vom leeren Hof zum ersten Verkauf und weiter zum laufenden Hof als reine Ableitung aus dem Spielstand.
// Die Auskunft löst keinen Auftrag aus, reserviert nichts und verändert keinen Wert.
public enum StartStage { Bed, BedWork, Seed, SeedShop, SowWork, Water, WaterWork, DryWell, Grow, Ripe, HarvestWork, Stock, Selling, Work,
    Expand, Buy, Pickup, PickupWork, Tomorrow, Weed, Coop, Eggs, Fodder, Bank, Frost }

// Tool nennt das Werkzeug der Leiste, mit dem es weitergeht. Leer heißt warten. „coop“ und „bank“ stehen für Stall und Hofkasse,
// „chain“ für die Wirkungskette im Hofbuch.
// Item nennt beim Einkauf die empfohlene Saat, Units die empfohlenen Portionen oder die wartenden Stück.
public sealed record StartStep(StartStage Stage,string Tool,string Title,string Detail,int Site=0,string Item="",int Units=0)
{
    public bool Waiting=>Tool=="";
}

public sealed partial class Valley
{
    public bool HasSold=>F.Stats.GetValueOrDefault("revenue")>0||F.Stats.GetValueOrDefault("sold")>0;
    bool Queued(string tool)=>Player.Jobs.Concat(Helper.Jobs).Any(j=>j.Tool==tool);
    // Ein vorgemerktes Beet braucht keinen zweiten Klick. So lassen sich mehrere Beete nacheinander vormerken.
    bool Planned(Tile t,string tool)=>Player.Jobs.Concat(Helper.Jobs).Any(j=>j.Id==t.Id&&j.Tool==tool);
    bool Thirsty(Tile t)=>t.Crop!=""&&!t.Ready&&!Game.Wet(t)&&S.Water.Need(t)>0;
    // Beete, die Angestellte übernommen haben, bietet die Führung nicht noch einmal an.
    bool Pickable(Tile t)=>t.Ready&&!Planned(t,"harvest")&&!Planned(t,"save_seed")&&AssignedWorker(t.Id)==null;
    bool Waterable(Tile t)=>Thirsty(t)&&!Planned(t,"water")&&AssignedWorker(t.Id)==null;
    bool Sowable(Tile t)=>t.Crop==""&&!Planned(t,"sow")&&AssignedWorker(t.Id)==null;
    static string Nights(int n)=>n<=1?"nach der nächsten Nacht":$"in {n} Nächten";
    // Ein abgelehnter Ernteauftrag nennt den Grund und die Wartezeit.
    static string Unripe(Tile bed)=>bed.Crop==""?"Hier wächst noch nichts. Säe zuerst über „Saatgut“ aus.":
        $"Noch nicht erntereif. {bed.Definition.Name} braucht noch mindestens {bed.Definition.Days-bed.Age} {(bed.Definition.Days-bed.Age==1?"Nacht":"Nächte")}.";

    // Ruhen und Verkaufen warten auf laufende Arbeit. Bis dahin gibt es nichts anzuklicken.
    const string AfterWork="Sobald die Arbeit fertig ist, vergeht die Wartezeit über „Ausruhen“.";
    const string HowToBuy="Im Fachmarkt bezahlst du mit „Direkt bestellen“ und startest danach die Abholung.";
    StartStep Working(string then)=>new(StartStage.Work,"",$"{Player.Name} arbeitet noch",then);
    // Günstigste Saat, die im Regal liegt. Auf einem neuen Hof sind das Radieschen.
    string? SeedOnOffer()=>Content.Goods.Keys.Where(k=>Content.Crop(k)&&OnDisplay(k)>0).OrderBy(k=>ShelfPrice(k,1)).ThenBy(k=>k,StringComparer.Ordinal).FirstOrDefault();
    int SpareSeed=>F.Seeds.Keys.Where(Content.Crop).Sum(k=>Math.Max(0,FreeSeed(k)));
    // Empfohlen wird, was fehlt, höchstens aber, was am Regal liegt und die Kasse hergibt. So bleibt der Entwurf im Fachmarkt bezahlbar.
    int Portions(string crop,int wanted){
        int units=Math.Clamp(wanted,1,Math.Max(1,OnDisplay(crop)));
        while(units>1&&ShelfPrice(crop,units)>F.Money)units--;
        return units;
    }

    public StartStep NextStep(){
        // Läuft der Hof, zählt der Alltag: Dann nennt die Auskunft, was heute ansteht.
        if(Established)return DayStep();
        string name=Player.Name;
        if(Selling)return new(StartStage.Selling,"","Die Ware ist unterwegs",
            "Bezahlt wird bei der Übergabe. Danach steht der Erlös in der Kasse.");
        if(PendingPurchase is {Carrier:0,FromShop:true})return Fetching(Player);
        // Erst alle reifen Beete vormerken. Dann kommt die Ernte in einem Gang ins Haus.
        if(Stock<Capacity&&F.Tiles.FirstOrDefault(Pickable) is {} ripe){
            int open=F.Tiles.Count(Pickable);
            return new(StartStage.Ripe,"harvest",open==1?$"{Content.Goods[ripe.Crop].Name} ist erntereif":$"{open} Beete sind erntereif",
                open==1?"Wähle „Ernten“ und klicke das reife Beet an.":"Wähle „Ernten“ und klicke die reifen Beete nacheinander an. Du kannst auch über die Reihe ziehen.",ripe.Id);
        }
        if(InHand>0||Queued("harvest")||Queued("deliver"))return new(StartStage.HarvestWork,"",$"{name} bringt die Ernte ins Haus",
            "Erst am Haus eingelagerte Ware kannst du verkaufen. Mit 2× oder 4× geht es schneller.");
        var free=S.Lots.Where(l=>Uncommitted(l)>0&&!IngredientHeld(l.K,l.Q)).ToList();
        if(free.Count>0){
            int units=free.Sum(Uncommitted);
            // Der Weg zum Markt beginnt erst, wenn keine andere Arbeit mehr ansteht.
            if(Player.Jobs.Count>0)return Working("Sobald die Arbeit fertig ist, verkaufst du die Ernte über „Handel“.");
            return new(StartStage.Stock,"shop","Verkaufe deine Ernte",
                (units==1?"1 Stück liegt":$"{units} Stück liegen")+" im Haus. Öffne „Handel“ und wähle „Zum Markt bringen“."+
                (free.Select(l=>(l.K,l.Q)).Distinct().Count()>1?" Jede Sorte und Güte ist ein eigener Gang.":units>LoadLimit?$" Du trägst {LoadLimit} Stück je Gang.":""));
        }
        if(S.Staff!=null&&Crew.FirstOrDefault(w=>w.Load!=null||w.Body.Jobs.Any(j=>j.Tool=="harvest")) is {} harvester)
            return new(StartStage.HarvestWork,"",$"{harvester.Name} bringt die Ernte ein",
                "Die Ware wird verfügbar, sobald sie im Haus liegt.");
        if(F.Tiles.Any(Thirsty)&&CanHolder is {} watering)
            return new(StartStage.WaterWork,"",$"{watering.Name} nutzt die Gießkanne",
                "Nach diesem Auftrag ist die Kanne wieder frei.");
        if(F.Tiles.FirstOrDefault(Waterable) is {} dry){
            int open=F.Tiles.Count(Waterable);
            decimal promised=Player.Jobs.Concat(Helper.Jobs).Where(j=>j.Tool=="water").Sum(WaterRequired);
            if(S.Water.Can+S.Water.Well-promised>0)return new(StartStage.Water,"water",
                open==1?$"{Content.Goods[dry.Crop].Name} braucht Wasser":$"{open} Beete brauchen Wasser",
                open==1?$"Wähle „Gießen“ und klicke das Beet an. {name} holt das Wasser am Brunnen.":
                    $"Wähle „Gießen“ und klicke die Beete nacheinander an. {name} holt das Wasser am Brunnen.",dry.Id);
            if(!Queued("water")&&!Queued("fill"))return Busy?Working(AfterWork):new(StartStage.DryWell,"rest","Brunnen und Kanne sind leer",
                WaterOffer(1).Ok?"Über Nacht fließt Wasser nach. Soforthilfe kostet Geld unter „Brunnen → Wasserlieferung“.":
                "Über Nacht fließt Wasser nach. Plane die Nacht über „Ausruhen“.",dry.Id);
        }
        if((Queued("water")||Queued("fill"))&&F.Tiles.FirstOrDefault(t=>Thirsty(t)&&AssignedWorker(t.Id)==null) is {} soaking)return new(StartStage.WaterWork,"",$"{name} gießt",
            "Die Kanne wird am Brunnen gefüllt. Das Beet wird dunkel, sobald es feucht ist.",soaking.Id);
        // Zweiter Abschnitt: Nach dem ersten Verkauf wächst der Hof auf drei Beete.
        bool growth=HasSold&&!Established;
        int laid=F.Tiles.Count+Player.Jobs.Concat(Helper.Jobs).Count(j=>j.Tool=="hoe");
        if(growth&&laid<StarterBeds){
            int missing=StarterBeds-laid;
            return new(StartStage.Expand,"hoe",missing==1?"Lege ein weiteres Beet an":$"Lege {missing} weitere Beete an",
                "Jedes Beet bringt eine eigene Ernte. Wähle „Beete“, klicke auf die Wiese oder ziehe ein größeres Feld auf und bestätige mit „Beete anlegen“.");
        }
        if(S.Staff!=null&&F.Tiles.FirstOrDefault(t=>t.Ready||Thirsty(t)) is {} held&&AssignedWorker(held.Id) is {} busy)
            return new(StartStage.Work,"",$"{busy.Name} arbeitet am Beet","Nach dem Auftrag kannst du dort weiterarbeiten.");
        bool growing=F.Tiles.Any(t=>t.Crop!="");
        if(F.Tiles.FirstOrDefault(Sowable) is {} empty){
            int open=F.Tiles.Count(Sowable);
            if(F.Seeds.Keys.Any(k=>Content.Crop(k)&&FreeSeed(k)>0))return new(StartStage.Seed,"sow",
                open==1?"Säe auf dem freien Beet aus":$"Säe auf {open} freien Beeten aus",
                open==1?"Wähle „Saatgut“, dann eine Art mit Vorrat und klicke das Beet an.":
                    "Wähle „Saatgut“, dann eine Art mit Vorrat und klicke die freien Beete nacheinander an.",empty.Id);
            if(Waiting() is {} fetch)return fetch;
            if(!Queued("sow")&&(growth||!growing)&&Supply(empty) is {} supply)return supply;
        }
        // Solange noch gehackt wird, steht das Beet vor der Aussaat.
        if(Queued("sow"))return Player.Jobs.FirstOrDefault()?.Tool=="hoe"?Digging():
            new(StartStage.SowWork,"",$"{name} sät aus","Danach braucht die Saat Wasser.",F.Tiles.FirstOrDefault(t=>t.Crop=="")?.Id??0);
        if(Waiting() is {} order)return order;
        if(growth&&!HasBought&&PendingPurchase==null&&SeedOnOffer() is {} crop&&F.Money>=ShelfPrice(crop,1)){
            if(Busy)return Working("Sobald die Arbeit fertig ist, geht es mit dem Einkauf weiter.");
            return new(StartStage.Buy,"shop","Kaufe Saatgut nach",
                $"Jede Aussaat braucht eine Portion je Beet. Öffne „Handel“ und klicke auf den Preis neben {Content.Goods[crop].Name}. {HowToBuy}",0,crop,
                Portions(crop,F.Tiles.Count-SpareSeed));
        }
        if(growing){
            if(Busy)return Working(AfterWork);
            var next=F.Tiles.Where(t=>t.Crop!="").MinBy(t=>t.Definition.Days-t.Age)!;
            int nights=next.Definition.Days-next.Age;
            return new(StartStage.Grow,"rest",$"{Content.Goods[next.Crop].Name} wächst",
                $"Reif {Nights(nights)}{(nights>1?", wenn das Beet feucht bleibt":"")}. Über „Ausruhen“ vergeht die Wartezeit. Vorher kannst du weitere Beete anlegen.",next.Id);
        }
        if(Queued("hoe"))return Digging();
        if(F.Tiles.Count>0)return Busy?Working(AfterWork):new(StartStage.Tomorrow,"rest","Kein Saatgut mehr für heute",
            "Das Saatgeschenk gibt es morgen wieder. Über „Ausruhen“ vergeht die Nacht.");
        return new(StartStage.Bed,"hoe","Lege dein erstes Beet an",
            "Wähle „Beete“, ziehe ein Feld auf deiner Wiese auf und bestätige mit „Beete anlegen“.");
    }

    StartStep Digging()=>new(StartStage.BedWork,"",
        Player.Jobs.Concat(Helper.Jobs).Count(j=>j.Tool=="hoe")>1?$"{Player.Name} legt die Beete an":$"{Player.Name} legt das Beet an",
        "Danach kannst du aussäen. Mit 2× oder 4× vergeht die Zeit schneller.");

    StartStep Fetching(Agent carrier)=>new(StartStage.PickupWork,"",$"{carrier.Name} holt den Einkauf",
        "Saatgut und Material sind nutzbar, sobald sie am Haus abgeladen sind. Mit 2× oder 4× geht es schneller.");

    // Bezahlte Ware wartet am Fachmarkt, bis jemand sie holt.
    StartStep? Waiting(){
        if(PendingPurchase is not {FromShop:true} order)return null;
        if(order.Carrier>=0)return Fetching(S.People[order.Carrier]);
        int units=order.Total()-order.Delivered;
        if(Player.Jobs.Count>0)return Working("Sobald die Arbeit fertig ist, holst du deinen Einkauf am Fachmarkt ab.");
        return new(StartStage.Pickup,"shop","Hole deinen Einkauf ab",
            (units==1?"1 Stück wartet":$"{units} Stück warten")+" bezahlt am Fachmarkt. Öffne „Handel“, wähle „Abholung“ und starte die Abholung. Erst am Haus ist die Ware nutzbar.",0,"",units);
    }

    // Ohne Saat für ein freies Beet: erst das tägliche Geschenk, sonst der Einkauf.
    StartStep? Supply(Tile empty){
        if(!F.DailySeed)return new(StartStage.SeedShop,"shop","Dir fehlt Saatgut",
            "Öffne „Handel“. Dort gibt es Saatportionen und einmal täglich zwei Radieschensamen geschenkt.",empty.Id);
        if(SeedOnOffer() is not {} crop||F.Money<ShelfPrice(crop,1))return null;
        return new(StartStage.SeedShop,"shop","Dir fehlt Saatgut",
            $"Das Saatgeschenk ist für heute abgeholt. Öffne „Handel“ und klicke auf den Preis neben {Content.Goods[crop].Name}. {HowToBuy}",
            empty.Id,crop,Portions(crop,F.Tiles.Count(t=>t.Crop=="")-SpareSeed));
    }

    // Nächste freie Stelle im 2-m-Raster, die vom Haus aus erreichbar ist. Nur für die Vorschau des ersten Beets.
    public Cell? BedSpot(){
        var door=Home.Door;
        int x0=door.X-(door.X&1),z0=door.Z-(door.Z&1);
        var spots=new List<Cell>();
        for(int dz=-14;dz<=14;dz+=2)for(int dx=-14;dx<=14;dx+=2){
            Cell p=new(x0+dx,z0+dz);
            if(Math.Abs(p.X-door.X)+Math.Abs(p.Z-door.Z)>=4)spots.Add(p);
        }
        // Bevorzugt wird die Wiese schräg vor der Tür, dort liegt auch der erste Blick auf den Hof.
        var plan=InspectBeds(spots.OrderBy(p=>Math.Abs(p.X-door.X-2)+Math.Abs(p.Z-door.Z-3)).ThenByDescending(p=>p.Z).ThenBy(p=>p.X));
        return plan.Ready.Count>0?plan.Ready[0]:null;
    }

    // Eine Karte, die erst später gezeigt wird, muss noch zum Hof passen.
    // Wer schon gesät hat, braucht die Karte zur ersten Aussaat nicht mehr, auch wenn wieder ein Beet frei ist.
    public bool StillCurrent(Bulletin n)=>n.Kind switch{
        BulletinKind.Discovery when n.Path=="sow"&&F.Stats.GetValueOrDefault("sown")>0=>false,
        BulletinKind.Discovery=>Possibilities().Any(e=>e.Key==n.Path&&e.Ready),
        BulletinKind.Harvest when n.Path=="harvest"=>F.Tiles.Any(t=>t.Ready&&!Player.Jobs.Any(j=>j.Id==t.Id&&j.Tool=="harvest")),
        BulletinKind.Supply when n.Path=="water"=>F.Tiles.Any(t=>Thirsty(t)&&!Player.Jobs.Any(j=>j.Id==t.Id&&j.Tool=="water")),
        BulletinKind.Market when n.Path=="stock"=>S.Lots.Any(l=>l.Until==F.Day),
        // Die Ankündigung der Dorfschau spricht von heute und morgen.
        BulletinKind.Honour when n.Text.StartsWith("Dorfschau · Heute ist ")||n.Text.StartsWith("Dorfschau · Morgen ist ")=>n.Day==F.Day,
        _=>true
    };
}
