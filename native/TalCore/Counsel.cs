using Bloom;

namespace Tal;

public enum AdviceGroup { Geld, Vorrat, Wasser, Transport, Pflege, Entdecken }
public sealed record Recommendation(AdviceGroup Group,int Urgency,string Topic,string Title,string Cause,string Effect,string Action,string Alternative,int Site=0);
public sealed record ReadingList
{
    public List<string> Bookmarks {get;init;}=[];
    public List<string> Recent {get;init;}=[];
    public List<AdviceGroup> Silent {get;init;}=[];
    public List<string> Opened {get;init;}=[];
    public List<string> Understood {get;init;}=[];
    public ReadingList Copy()=>this with{Bookmarks=[..Bookmarks],Recent=[..Recent],Silent=[..Silent],Opened=[..Opened],Understood=[..Understood]};
    internal bool Valid(){
        static bool Unique(List<string> list,int max,bool topics=false)=>list!=null&&list.Count<=max&&
            list.All(id=>id is {Length:>0 and <=128}&&!id.Any(char.IsControl)&&(topics?Explanation.All.ContainsKey(id):id.Contains('/')))&&list.Distinct().Count()==list.Count;
        return Unique(Bookmarks,2048)&&Unique(Recent,32)&&Unique(Opened,128,true)&&Unique(Understood,128,true)&&
            Silent!=null&&Silent.Count<=6&&Silent.All(Enum.IsDefined)&&Silent.Distinct().Count()==Silent.Count;
    }
}

public sealed partial class Valley
{
    public void Remember(string id,bool toggle=false,bool launch=false){
        var h=HelpState;
        if(id.StartsWith("topic/",StringComparison.Ordinal)&&toggle){StudyTopic(id[6..],true);return;}
        var copy=h.Shelf.Copy();
        var list=toggle?copy.Bookmarks:copy.Recent;
        if(!list.Remove(id)||!toggle)list.Insert(0,id);
        if(!toggle&&list.Count>32)list.RemoveAt(32);
        if(launch&&id.StartsWith("topic/",StringComparison.Ordinal)&&!copy.Opened.Contains(id[6..]))copy.Opened.Add(id[6..]);
        var next=h with{Library=copy};
        if(toggle)ConfigureGuide(next);
        else if(next.Valid())readingDraft=next;
    }
    public string Discovery(Opportunity entry){
        if(entry.Planned)return "Geplant";
        if(HelpState.Shelf.Opened.Contains(entry.Key))return "Geöffnet";
        if(HelpState.Read.Contains(entry.Key))return "Gelesen";
        if(S.Guide?.Learned.Contains(entry.Key)==true)return "Entdeckt";
        return entry.Ready?"Neu für dich":"Unbekannt";
    }
    // Forecasts and route finding are requested once per guide visit, never on a frame tick.
    public IEnumerable<Recommendation> Counsel(decimal? investment=null){
        var h=HelpState.Shelf;
        return Suggestions(investment).Where(x=>!h.Silent.Contains(x.Group)&&!h.Understood.Contains(x.Topic))
            .OrderBy(x=>x.Urgency).ThenBy(x=>x.Group);
    }
    public decimal RequiredCash=>Bank.Loan?.Next.Total??0;
    public string Spending(decimal amount)=>$"Einmalig {Euro.Show(amount)} · danach {Euro.Show(F.Money-amount)}. "+
        (Bank.Loan is {} loan?$"Nächste Rate an Tag {loan.Due} · {Euro.Show(loan.Next.Total)}.":"Kein laufender Kredit.");
    public Tile? SaltyBed()=>S.Water.Quality is {} q?F.Tiles.FirstOrDefault(t=>!t.Ready&&
        WaterValues.CropLimit(t.Crop) is {} limit&&q.SoilEc(t.Id)>limit):null;
    IEnumerable<Recommendation> Suggestions(decimal? investment){
        var night=ForecastNight();
        if(CreditWarning() is {} bill)
            yield return new(AdviceGroup.Geld,0,"bank","Kredit prüfen",bill,"Eine fällige Rate bindet Geld für den Betrieb.","Prüfe Fälligkeit, Rückzahlung und verfügbare Waren.","sale");
        decimal spend=investment??TillQuote().Cost;
        if(spend>0&&F.Money-spend<RequiredCash+night.Cost)
            yield return new(AdviceGroup.Geld,0,"history","Budget vor dem Kauf",Spending(spend),
                $"Nach der nächsten Rate und geschätztem Kühlstrom blieben {Euro.Show(F.Money-spend-RequiredCash-night.Cost)}. Weitere Umsätze sind offen.",
                "Verkleinere den Einkauf oder verschiebe ihn bis nach dem Verkauf.","bank");
        if(night.Loss>0)
            yield return new(AdviceGroup.Vorrat,0,"night","Verderb vor Mitternacht",
                $"{night.Saved+night.Loss} Stück erreichen heute das Ende ihrer Haltbarkeit.",
                $"Voraussichtlich gehen {night.Loss} Stück verloren. Kühlung rettet {night.Saved} für {Euro.Show(night.Cost)}.",
                "Verkaufe gefährdete Ware oder prüfe Küche und Kühlung.","dispatch");
        int left=Capacity-Stock;
        if(left<=Math.Max(3,Capacity/10))
            yield return new(AdviceGroup.Vorrat,left<=0?0:1,"inventory","Wenig Lagerplatz",
                $"{Stock} von {Capacity} Plätzen belegt. Reservierungen binden Ware.",
                "Neue Ernten können am fehlenden Platz scheitern.","Prüfe freie Ware, verkaufe sie oder plane einen Schuppen.","shed");
        var salty=SaltyBed();
        if(salty!=null){
            yield return new(AdviceGroup.Wasser,1,"soil","Salz am Beet "+salty.Id,
                $"{Content.Goods[salty.Crop].Name} · EC {S.Water.Quality!.SoilEc(salty.Id):0.00} mS/cm über dem Grenzwert {WaterValues.CropLimit(salty.Crop):0.00} mS/cm.",
                "Bei aktiven Standorteffekten kann die Güte sinken.","Prüfe die Kulturgrenze. Vergleiche Regenwasser und gefiltertes Wasser.","mixture",salty.Id);
            if(S.Water.Quality!=null){
                var example=new WaterRecipe(1,0,true);
                yield return new(AdviceGroup.Wasser,2,"mixture","Lohnt sich die Aufbereitung?",
                    $"Beispiel für 1 l Reinwasser · {example.Input} l Brunnenwasser, {example.Brine} l Abwasser, {Euro.Show(example.Price)}.",
                    "Weniger Salz kann die Güte schützen. Der spätere Erlös ist ungewiss.",
                    "Vergleiche den Preis mit Regenwasser und prüfe eine Probe vor dem Mischen.","probe");
            }
        }
        if(PendingPurchase is {} p){
            var route=EstimateHaul(null,false);
            string effect=route.Block!=""?route.Block:$"Geplant sind {route.Loads.Length} Ladungen über {route.Metres:F0} m in etwa {route.Minutes:F1} Spielminuten.";
            // BP-065.23 · A return runs the other way: from the house store to the market.
            yield return new(AdviceGroup.Transport,1,"pickup",Returning?route.Loads.Length>1?"Mehrere Wege zum Markt":"Rückgabe unterwegs":
                route.Loads.Length>1?"Mehrere Wege zur Ausgabe":"Einkauf unterwegs",
                $"Für {p.Total()-p.Delivered} Stück steht die {(Returning?"Abgabe am Markt":"Entladung")} aus. Tragkraft je Weg bis {LoadLimit} Stück.",effect,
                "Prüfe Gewicht und Volumen. Vergleiche die eigene Fahrt mit einer Schicht für Mira.","basket");
        }
        if(PlantAdvice() is {} plant)yield return plant;
        if(S.Flocks.Any(f=>f.Feed<f.Need||f.Water<f.Need))
            yield return new(AdviceGroup.Pflege,1,"coop","Stall versorgen","Futter oder Wasser reicht nicht für den Bedarf.",
                "Die Tiere können nicht vollständig versorgt werden.","Prüfe beide Vorräte und fülle fehlende Mengen nach.","supplies");
        if(F.Tiles.FirstOrDefault(t=>t.Crop!=""&&!Game.Wet(t)&&S.Water.Need(t)>0) is {} dry)
            yield return new(AdviceGroup.Pflege,1,"water","Wasser für Beet "+dry.Id,
                $"{Content.Goods[dry.Crop].Name} · mindestens {Measures.Show(Irrigation.Missing(dry),Unit.Litre)} bis zur Mindestfeuchte.",
                "Trockenheit kann die Entwicklung bremsen.","Prüfe Regen und laufende Aufträge. Gieße nur die fehlende Menge.","work",dry.Id);
        foreach(var key in new[]{F.Tiles.Count==0?"garden":F.Tiles.Any(t=>t.Ready)?"harvest":"seed_plan",Stock>0?"dispatch":"shopping_walk",F.Tiles.Count>1?"zones":"camera"}){
            if(HelpState.Read.Contains(key)||HelpState.Shelf.Opened.Contains(key))continue;
            var option=Possibilities().First(x=>x.Key==key);
            if(!option.Ready)continue;
            var info=Explanation.All[key];
            yield return new(AdviceGroup.Entdecken,3,key,option.Title,option.Detail,info.Risk,info.Steps,info.First);
            break;
        }
    }
}
