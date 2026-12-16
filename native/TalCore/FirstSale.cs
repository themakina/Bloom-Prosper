using Bloom;
namespace Tal;

// Der Weg vom leeren Hof zum ersten Verkauf als reine Ableitung aus dem Spielstand.
// Die Auskunft löst keinen Auftrag aus, reserviert nichts und verändert keinen Wert.
public enum StartStage { Bed, BedWork, Seed, SeedShop, SowWork, Water, WaterWork, DryWell, Grow, Ripe, HarvestWork, Stock, Selling, Work }

// Tool nennt das Werkzeug der Leiste, mit dem es weitergeht. Leer heißt warten.
public sealed record StartStep(StartStage Stage,string Tool,string Title,string Detail,int Site=0)
{
    public bool Waiting=>Tool=="";
}

public sealed partial class Valley
{
    public bool HasSold=>F.Stats.GetValueOrDefault("revenue")>0||F.Stats.GetValueOrDefault("sold")>0;
    bool Queued(string tool)=>Player.Jobs.Concat(Helper.Jobs).Any(j=>j.Tool==tool);
    bool Thirsty(Tile t)=>t.Crop!=""&&!t.Ready&&!Game.Wet(t)&&S.Water.Need(t)>0;
    static string Nights(int n)=>n<=1?"nach der nächsten Nacht":$"in {n} Nächten";
    // Ein abgelehnter Ernteauftrag nennt den Grund und die Wartezeit.
    static string Unripe(Tile bed)=>bed.Crop==""?"Hier wächst noch nichts. Säe zuerst über „Saatgut“ aus.":
        $"Noch nicht erntereif. {bed.Definition.Name} braucht noch mindestens {bed.Definition.Days-bed.Age} {(bed.Definition.Days-bed.Age==1?"Nacht":"Nächte")}.";

    // Ruhen und Verkaufen warten auf laufende Arbeit. Bis dahin gibt es nichts anzuklicken.
    const string AfterWork="Sobald die Arbeit fertig ist, vergeht die Wartezeit über „Ausruhen“.";
    StartStep Working(string then)=>new(StartStage.Work,"",$"{Player.Name} arbeitet noch",then);

    public StartStep NextStep(){
        string name=Player.Name;
        if(Selling)return new(StartStage.Selling,"","Die Ware ist unterwegs",
            "Bezahlt wird bei der Übergabe. Danach steht der Erlös in der Kasse.");
        if(InHand>0||Queued("harvest")||Queued("deliver"))return new(StartStage.HarvestWork,"",$"{name} bringt die Ernte ins Haus",
            "Erst am Haus eingelagerte Ware kannst du verkaufen. Mit 2× oder 4× geht es schneller.");
        var free=S.Lots.Where(l=>Uncommitted(l)>0&&!IngredientHeld(l.K,l.Q)).ToList();
        if(free.Count>0){
            int units=free.Sum(Uncommitted);
            // Der Weg zum Markt beginnt erst, wenn keine andere Arbeit mehr ansteht.
            if(Player.Jobs.Count>0)return Working("Sobald die Arbeit fertig ist, verkaufst du die Ernte über „Handel“.");
            return new(StartStage.Stock,"shop","Verkaufe deine Ernte",
                (units==1?"1 Stück liegt":$"{units} Stück liegen")+" im Haus. Öffne „Handel“ und wähle „Zum Markt bringen“.");
        }
        if(F.Tiles.FirstOrDefault(t=>t.Ready&&AssignedWorker(t.Id)==null) is {} ripe)return new(StartStage.Ripe,"harvest",
            $"{Content.Goods[ripe.Crop].Name} ist erntereif","Wähle „Ernten“ und klicke das reife Beet an.",ripe.Id);
        if(S.Staff!=null&&Crew.FirstOrDefault(w=>w.Load!=null||w.Body.Jobs.Any(j=>j.Tool=="harvest")) is {} harvester)
            return new(StartStage.HarvestWork,"",$"{harvester.Name} bringt die Ernte ein",
                "Die Ware wird verfügbar, sobald sie im Haus liegt.");
        if(F.Tiles.Any(Thirsty)&&CanHolder is {} watering)
            return new(StartStage.WaterWork,"",$"{watering.Name} nutzt die Gießkanne",
                "Nach diesem Auftrag ist die Kanne wieder frei.");
        if(F.Tiles.FirstOrDefault(t=>Thirsty(t)&&AssignedWorker(t.Id)==null) is {} dry){
            if(Queued("water")||Queued("fill"))return new(StartStage.WaterWork,"",$"{name} gießt",
                "Die Kanne wird am Brunnen gefüllt. Das Beet wird dunkel, sobald es feucht ist.",dry.Id);
            if(S.Water.Can+S.Water.Well<=0)return Busy?Working(AfterWork):new(StartStage.DryWell,"rest","Brunnen und Kanne sind leer",
                WaterOffer(1).Ok?"Über Nacht fließt Wasser nach. Soforthilfe kostet Geld unter „Brunnen → Wasserlieferung“.":
                "Über Nacht fließt Wasser nach. Plane die Nacht über „Ausruhen“.",dry.Id);
            return new(StartStage.Water,"water",$"{Content.Goods[dry.Crop].Name} braucht Wasser",
                $"Wähle „Gießen“ und klicke das Beet an. {name} holt das Wasser am Brunnen.",dry.Id);
        }
        if(S.Staff!=null&&F.Tiles.FirstOrDefault(t=>t.Ready||Thirsty(t)) is {} held&&AssignedWorker(held.Id) is {} busy)
            return new(StartStage.Work,"",$"{busy.Name} arbeitet am Beet","Nach dem Auftrag kannst du dort weiterarbeiten.");
        bool growing=F.Tiles.Any(t=>t.Crop!="");
        if(F.Tiles.FirstOrDefault(t=>t.Crop=="") is {} empty){
            if(Queued("sow"))return new(StartStage.SowWork,"",$"{name} sät aus","Danach braucht die Saat Wasser.",empty.Id);
            if(F.Seeds.Keys.Any(k=>Content.Crop(k)&&FreeSeed(k)>0))return new(StartStage.Seed,"sow","Säe auf dem freien Beet aus",
                "Wähle „Saatgut“, dann eine Art mit Vorrat und klicke das Beet an.",empty.Id);
            if(!growing)return new(StartStage.SeedShop,"shop","Dir fehlt Saatgut",
                "Öffne „Handel“. Dort gibt es Saatportionen und einmal täglich zwei Radieschensamen geschenkt.",empty.Id);
        }
        if(growing){
            if(Busy)return Working(AfterWork);
            var next=F.Tiles.Where(t=>t.Crop!="").MinBy(t=>t.Definition.Days-t.Age)!;
            int nights=next.Definition.Days-next.Age;
            return new(StartStage.Grow,"rest",$"{Content.Goods[next.Crop].Name} wächst",
                $"Reif {Nights(nights)}{(nights>1?", wenn das Beet feucht bleibt":"")}. Über „Ausruhen“ vergeht die Wartezeit. Vorher kannst du weitere Beete anlegen.",next.Id);
        }
        if(Queued("hoe"))return new(StartStage.BedWork,"",$"{name} legt das Beet an",
            "Danach kannst du aussäen. Mit 2× oder 4× vergeht die Zeit schneller.");
        return new(StartStage.Bed,"hoe","Lege dein erstes Beet an",
            "Wähle „Beete“, ziehe ein Feld auf deiner Wiese auf und bestätige mit „Beete anlegen“.");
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
    public bool StillCurrent(Bulletin n)=>n.Kind switch{
        BulletinKind.Discovery=>Possibilities().Any(e=>e.Key==n.Path&&e.Ready),
        BulletinKind.Harvest when n.Path=="harvest"=>F.Tiles.Any(t=>t.Ready&&!Player.Jobs.Any(j=>j.Id==t.Id&&j.Tool=="harvest")),
        BulletinKind.Supply when n.Path=="water"=>F.Tiles.Any(t=>Thirsty(t)&&!Player.Jobs.Any(j=>j.Id==t.Id&&j.Tool=="water")),
        BulletinKind.Market when n.Path=="stock"=>S.Lots.Any(l=>l.Until==F.Day),
        // Die Ankündigung der Dorfschau spricht von heute und morgen.
        BulletinKind.Honour when n.Text.StartsWith("Dorfschau · Heute ist ")||n.Text.StartsWith("Dorfschau · Morgen ist ")=>n.Day==F.Day,
        _=>true
    };
}
