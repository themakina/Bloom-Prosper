using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum AdviceGroup { Geld, Vorrat, Wasser, Transport, Pflege, Entdecken }  // ↳ Definiert die Aufzählung AdviceGroup
public sealed record Recommendation(AdviceGroup Group,int Urgency,string Topic,string Title,string Cause,string Effect,string Action,string Alternative,int Site=0);  // ↳ Definiert den Datensatz Recommendation
public sealed record ReadingList  // ↳ Definiert den Datensatz ReadingList
{  // ↳ Beginn von ReadingList
    public List<string> Bookmarks {get;init;}=[];  // ↳ Definiert die Eigenschaft Bookmarks vom Typ List<string>
    public List<string> Recent {get;init;}=[];  // ↳ Definiert die Eigenschaft Recent vom Typ List<string>
    public List<AdviceGroup> Silent {get;init;}=[];  // ↳ Definiert die Eigenschaft Silent vom Typ List<AdviceGroup>
    public List<string> Opened {get;init;}=[];  // ↳ Definiert die Eigenschaft Opened vom Typ List<string>
    public List<string> Understood {get;init;}=[];  // ↳ Definiert die Eigenschaft Understood vom Typ List<string>
    public ReadingList Copy()=>this with{Bookmarks=[..Bookmarks],Recent=[..Recent],Silent=[..Silent],Opened=[..Opened],Understood=[..Understood]};  // ↳ Copy liefert eine Kopie von this mit angepassten Werten
    internal bool Valid(){  // ↳ Definiert Valid mit Rückgabetyp bool
        static bool Unique(List<string> list,int max,bool topics=false)=>list!=null&&list.Count<=max&&  // ↳ Definiert die lokale Funktion Unique
            list.All(id=>id is {Length:>0 and <=128}&&!id.Any(char.IsControl)&&(topics?Explanation.All.ContainsKey(id):id.Contains('/')))&&list.Distinct().Count()==list.Count;  // ↳ Ruft list.All auf
        return Unique(Bookmarks,2048)&&Unique(Recent,32)&&Unique(Opened,128,true)&&Unique(Understood,128,true)&&  // ↳ Liefert Unique(Bookmarks,2048)&&Unique(Recent,32…
            Silent!=null&&Silent.Count<=6&&Silent.All(Enum.IsDefined)&&Silent.Distinct().Count()==Silent.Count;  // ↳ Verknüpft die Teilausdrücke mit !=
    }  // ↳ Ende von Valid
}  // ↳ Ende von ReadingList

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public void Remember(string id,bool toggle=false,bool launch=false){  // ↳ Definiert die Aktion Remember
        var h=HelpState;  // ↳ Initialisiert h mit HelpState
        if(id.StartsWith("topic/",StringComparison.Ordinal)&&toggle){StudyTopic(id[6..],true);return;}  // ↳ Führt den Zweig aus, wenn id.StartsWith("topic/",StringComparison…
        var copy=h.Shelf.Copy();  // ↳ Initialisiert copy mit h.Shelf.Copy()
        var list=toggle?copy.Bookmarks:copy.Recent;  // ↳ Initialisiert list mit je nach toggle entweder copy.Bookmarks oder copy.Recent
        if(!list.Remove(id)||!toggle)list.Insert(0,id);  // ↳ Ruft list.Insert auf, falls !list.Remove(id)||!toggle
        if(!toggle&&list.Count>32)list.RemoveAt(32);  // ↳ Ruft list.RemoveAt mit 32 auf, falls !toggle&&list.Count>32
        if(launch&&id.StartsWith("topic/",StringComparison.Ordinal)&&!copy.Opened.Contains(id[6..]))copy.Opened.Add(id[6..]);  // ↳ Ergänzt id[6..] in copy.Opened, falls launch&&id.StartsWith("topic/"…
        var next=h with{Library=copy};  // ↳ Initialisiert next mit eine Kopie von h mit angepassten Werten
        if(toggle)ConfigureGuide(next);  // ↳ Ruft ConfigureGuide mit next auf, falls toggle
        else if(next.Valid())readingDraft=next;  // ↳ Sonst gilt die Bedingung next.Valid()
    }  // ↳ Ende von Remember
    public string Discovery(Opportunity entry){  // ↳ Definiert Discovery mit Rückgabetyp string
        if(entry.Planned)return "Geplant";  // ↳ Liefert "Geplant", falls entry.Planned
        if(HelpState.Shelf.Opened.Contains(entry.Key))return "Geöffnet";  // ↳ Liefert "Geöffnet", falls HelpState.Shelf.Opened.Contains(entry…
        if(HelpState.Read.Contains(entry.Key))return "Gelesen";  // ↳ Liefert "Gelesen", falls HelpState.Read.Contains(entry.Key)
        if(S.Guide?.Learned.Contains(entry.Key)==true)return "Entdeckt";  // ↳ Liefert "Entdeckt", falls S.Guide?.Learned.Contains(entry.Key)=…
        return entry.Ready?"Neu für dich":"Unbekannt";  // ↳ Liefert je nach entry.Ready entweder "Neu für dich" oder "Unbekannt"
    }  // ↳ Ende von Discovery
    // Forecasts and route finding are requested once per guide visit, never on a frame tick.
    public IEnumerable<Recommendation> Counsel(decimal? investment=null){  // ↳ Definiert Counsel mit Rückgabetyp IEnumerable<Recommendation>
        var h=HelpState.Shelf;  // ↳ Initialisiert h mit HelpState.Shelf
        return Suggestions(investment).Where(x=>!h.Silent.Contains(x.Group)&&!h.Understood.Contains(x.Topic))  // ↳ Liefert Suggestions(investment).Where(x=>!h.Silent…
            .OrderBy(x=>x.Urgency).ThenBy(x=>x.Group);  // ↳ Ergänzt die Argumente von Suggestions(investment)…
    }  // ↳ Ende von Counsel
    // Die nächste Rate eines laufenden Kredits. In der Sanierung gibt es keine feste Rate, die Bank nimmt jeden Abend die
    // Hälfte über 8,00 € (BP-072.06). Bis zum 23.12. stand hier auch dort die ganze Restschuld.
    public decimal RequiredCash=>Bank.Loan is {Crisis:0} loan?loan.Next.Total:0;  // ↳ Ohne Kredit und in der Sanierung null.
    // Geld, das vor einer Ausgabe gebunden bleibt: die nächste Rate und die Steuern des heutigen Abends, die die Hofkasse
    // nach der Rate einzieht (BP-071.10). Hofrat, Wegweiser und Nachtvorschau rechnen damit, vorher mit dem, was der Abend
    // vor dem Kredit bucht (AheadOfCredit). In der Sanierung bindet nur der Bedarf des Abends für Steuern und den letzten
    // Abend ohne Rate (RecoveryNeed). Bis zum 23.12. galt jeder Kauf dort als Gefahr für die nächste Rate.
    public decimal BoundCash=>Bank.Loan is {Crisis:>0}?RecoveryNeed(TaxTonight):RequiredCash+TaxTonight;  // ↳ Ohne Kredit und Steuern null.
    public string Spending(decimal amount)=>$"Einmalig {Euro.Show(amount)} · danach {Euro.Show(F.Money-amount)}. "+  // ↳ Spending liefert $"Einmalig {Euro.Show(amount)} · danach…
        (Bank.Loan is {Crisis:>0} open?$"Sanierung · {Euro.Show(open.Balance)} offen, die Bank nimmt jeden Abend die Hälfte über {Euro.Show(Financing.ProtectedCash)}.":  // ↳ In der Sanierung statt einer Rate an einem vergangenen Tag.
            Bank.Loan is {} loan?$"Nächste Rate an Tag {loan.Due} · {Euro.Show(loan.Next.Total)}.":"Kein laufender Kredit.")+  // ↳ Die Rate oder kein Kredit.
        (TaxTonight>0?$" Steuern heute Abend · {Euro.Show(TaxTonight)}.":"");  // ↳ Mit fälligen Steuern auch deren Betrag, sonst unverändert.
    // Kurzer Hinweis nach dem Betrag einer Ausgabe im Fensterkopf von Fachmarkt, Markthalle und Baumenü (BP-131.01): zuerst
    // fehlendes Guthaben, dann offene Löhne und Kühlstrom von heute, nach einer Vertragsstrafe die Police, danach die Steuern
    // des Abends und die nächste Rate, sonst die Kasse danach. Die Strafe nimmt höchstens, was nach dem Kauf noch in der
    // Kasse ist, und warnt deshalb nie allein (BP-071.10). Bis zum 23.12. kannte der Hinweis nur Steuern und Rate.
    public string SpendingRisk(decimal amount){  // ↳ amount ist der Betrag der geplanten Ausgabe.
        decimal after=F.Money-amount;var ahead=AheadOfCredit(null,after);  // ↳ Posten des Abends mit der Kasse nach dem Kauf.
        decimal own=ahead[0].Amount+ahead[1].Amount,first=ahead.Sum(p=>p.Amount);  // ↳ Löhne und Kühlstrom, dann alles vor dem Kredit.
        return after<0?"Guthaben reicht nicht":after<own?Named(ahead[..2])+" heute gefährdet":after<first?"Police heute gefährdet":  // ↳ In der Folge des Abends, die Police nur, wenn sie etwas kostet.
            Bank.Loan is {Crisis:>0}?(after<first+RecoveryNeed(0)?"Sanierungsrate heute Abend gefährdet":after<first+BoundCash?"Steuern heute Abend gefährdet":"Danach "+Euro.Show(after)):  // ↳ In der Sanierung nur der letzte Abend und die Steuern (BP-072.06).
            after<first+TaxTonight?"Steuern heute Abend gefährdet":after<first+BoundCash?"Nächste Rate gefährdet":"Danach "+Euro.Show(after);  // ↳ Danach Steuern und Rate wie bisher, sonst die Kasse nach dem Kauf.
    }  // ↳ Ende von SpendingRisk
    // Satz der Nachtvorschau unter Kosten und Folgen: was nach Strom, offenen Löhnen, Vertragsstrafe, Police, den Steuern des
    // Abends und der nächsten Rate bliebe, ohne weitere Buchungen (BP-131.01, BP-071.10). Ohne Löhne, Strafe und Police
    // bleibt der Satz wie bis zum 23.12.
    public string NightRest(decimal cooling){  // ↳ cooling ist der Kühlstrom der Nachtvorschau.
        var ahead=AheadOfCredit(cooling);List<string> posts=["Strom"];  // ↳ Dieselben Posten wie Ruhefenster und Hofkasse, der Strom wie bisher vorn.
        if(ahead[0].Amount>0)posts.Add("Löhnen");  // ↳ Offene Schichten von heute.
        if(ahead[2].Amount>0)posts.Add(Penalty);  // ↳ Eine heute verpasste Vertragsabholung.
        if(ahead[3].Amount>0)posts.Add("Police");  // ↳ Beitrag der Ernteversicherung.
        if(TaxTonight>0)posts.Add("Steuern");  // ↳ Wie bisher nur mit fälligen Steuern.
        if(Bank.Loan is {Crisis:>0} loan){  // ↳ In der Sanierung nimmt die Bank die Hälfte über 8,00 € statt einer festen Rate, wie die Kassenprognose (BP-072.06).
            decimal left=F.Money-ahead.Sum(p=>p.Amount),need=RecoveryNeed(TaxTonight);  // ↳ Kasse nach den Zahlungen vor dem Kredit und Bedarf des Abends.
            return $"Nach {string.Join(", ",posts)} und Sanierungsrate blieben {Euro.Show(left<need?left-need:left-RecoveryRate(loan,left)-TaxTonight)} ohne weitere Buchungen.";  // ↳ Fehlt Geld, steht der Fehlbetrag des Ruhefensters mit Minus da. Bis zum 23.12. zog der Satz die ganze Restschuld ab.
        }  // ↳ Ende der Sanierung
        return $"Nach {string.Join(", ",posts)} und nächster Rate blieben {Euro.Show(F.Money-ahead.Sum(p=>p.Amount)-BoundCash)} ohne weitere Buchungen.";  // ↳ Kasse nach allen Zahlungen des Abends und der nächsten Rate.
    }  // ↳ Ende von NightRest
    // Posten des Hinweises „Budget vor dem Kauf“ im Dativ: Rate und Steuern wie bisher vorn, der geschätzte Kühlstrom zuletzt.
    string BudgetPosts((decimal Amount,string Name)[] ahead){  // ↳ ahead sind die Posten des Abends nach dem Kauf.
        List<string> posts=[Bank.Loan is {Crisis:>0}?"der Sanierungsrate":"der nächsten Rate"];  // ↳ Wie bisher zuerst, in der Sanierung deren Rate (BP-072.06).
        if(TaxTonight>0)posts.Add("den Steuern des Abends");  // ↳ Nur mit fälligen Steuern.
        if(ahead[0].Amount>0)posts.Add("den offenen Löhnen");  // ↳ Schichten von heute, die noch nicht gebucht sind.
        if(ahead[2].Amount>0)posts.Add("der Vertragsstrafe");  // ↳ Eine heute verpasste Vertragsabholung.
        if(ahead[3].Amount>0)posts.Add("der Police");  // ↳ Beitrag der Ernteversicherung.
        return string.Join(", ",posts)+" und geschätztem Kühlstrom";  // ↳ Ohne Löhne, Strafe und Police der bisherige Wortlaut.
    }  // ↳ Ende von BudgetPosts
    public Tile? SaltyBed()=>S.Water.Quality is {} q?F.Tiles.FirstOrDefault(t=>!t.Ready&&  // ↳ SaltyBed liefert je nach S.Water.Quality is {} q entweder F.Tiles.FirstOrDe… oder null
        WaterValues.CropLimit(t.Crop) is {} limit&&q.SoilEc(t.Id)>limit):null;  // ↳ Ruft WaterValues.CropLimit mit t.Crop auf
    Recommendation? WaterHint(int covered){  // ↳ Sucht einen eigenen Gießhinweis neben dem bereits sichtbaren dringenden Pflanzenfall.
        Tile? dry=null;  // ↳ Merkt sich bei durchgehend belegten Zielen das erste Beet mit Bedarf.
        foreach(var bed in F.Tiles){  // ↳ Hält bei gleicher Verfügbarkeit die bisherige Beetreihenfolge ein.
            if(bed.Id==covered||bed.Crop==""||Game.Wet(bed)||S.Water.Need(bed)<=0)continue;  // ↳ Überspringt das bereits erklärte Ziel und Beete ohne Wasserbedarf.
            dry??=bed;  // ↳ Auch bei vollständiger Vergabe bleibt der Sperrgrund erreichbar.
            if(Claimant("water",bed.Id)!="")continue;  // ↳ Bevorzugt ein freies Ziel vor einer bereits geplanten Arbeit.
            dry=bed;  // ↳ Für dieses Beet ist noch niemand eingeteilt.
            break;  // ↳ Die vollständige Weg- und Vorratsprüfung genügt einmal für das gewählte Ziel.
        }  // ↳ Ende der Zielwahl.
        if(dry==null||ConsultBed(dry.Id) is not {} advice)return null;  // ↳ Ohne weiteren Befund entfällt der doppelte Rat.
        string title=advice.CanPour?"Wasser für Beet "+dry.Id:"Gießen gesperrt · Beet "+dry.Id;  // ↳ Kennzeichnet ein Hindernis schon in der knappen Tagesauswahl.
        return new(AdviceGroup.Pflege,1,"water",title,  // ↳ Erhält die bisherige Priorität und das Hilfethema.
            $"{Content.Goods[dry.Crop].Name} · mindestens {Measures.Show(advice.Missing,Unit.Litre)} bis zur Mindestfeuchte.",  // ↳ Verwendet die Restmenge aus der konkreten Gießvorschau.
            "Trockenheit kann die Entwicklung bremsen.",advice.CanPour?advice.Next:advice.Block,"work",dry.Id);  // ↳ Zeigt je nach Verfügbarkeit die Pflege oder deren tatsächlichen Sperrgrund.
    }  // ↳ Ende der Wasserhilfe im Hofrat.
    IEnumerable<Recommendation> Suggestions(decimal? investment){  // ↳ Definiert Suggestions mit Rückgabetyp IEnumerable<Recommendation>
        var night=ForecastNight();  // ↳ Initialisiert night mit ForecastNight()
        if(CreditWarning() is {} bill)  // ↳ Gibt new(AdviceGroup.Geld,0,"bank","Kredit… als nächsten Wert aus, falls CreditWarning() is {} bill
            yield return new(AdviceGroup.Geld,0,"bank","Kredit prüfen",bill,"Eine fällige Rate bindet Geld für den Betrieb.","Prüfe Fälligkeit, Rückzahlung und verfügbare Waren.","sale");  // ↳ Gibt new(AdviceGroup.Geld,0,"bank","Kredit… als nächsten Wert aus
        decimal spend=investment??TillQuote().Cost,after=F.Money-spend;  // ↳ Betrag des Kaufs und Kasse danach.
        var ahead=AheadOfCredit(night.Cost,after);decimal first=ahead.Sum(p=>p.Amount);  // ↳ Löhne, Kühlstrom, Vertragsstrafe und Police des Abends nach dem Kauf.
        if(spend>0&&after<BoundCash+first)  // ↳ Warnt, wenn nach dem Kauf das Geld des Abends, die Steuern oder die nächste Rate nicht mehr gedeckt sind.
            yield return new(AdviceGroup.Geld,0,"history","Budget vor dem Kauf",Spending(spend),  // ↳ Gibt new(AdviceGroup.Geld,0,"history","Budget… als nächsten Wert aus
                $"Nach {BudgetPosts(ahead)} blieben {Euro.Show(after-BoundCash-first)}. Weitere Umsätze sind offen.",  // ↳ Nennt Steuern, Löhne, Strafe und Police nur, wenn heute welche fällig sind.
                "Verkleinere den Einkauf oder verschiebe ihn bis nach dem Verkauf.","bank");  // ↳ Übergibt "Verkleinere den Einkauf oder verschiebe…
        if(night.Loss>0)  // ↳ Gibt new(AdviceGroup.Vorrat,0,"night","Verderb… als nächsten Wert aus, falls night.Loss>0
            yield return new(AdviceGroup.Vorrat,0,"night","Verderb vor Mitternacht",  // ↳ Gibt new(AdviceGroup.Vorrat,0,"night","Verderb… als nächsten Wert aus
                night.Saved+night.Loss==1?"1 Stück erreicht heute das Ende seiner Haltbarkeit.":$"{night.Saved+night.Loss} Stück erreichen heute das Ende ihrer Haltbarkeit.",  // ↳ Ein Stück mit „erreicht“ und „seiner“, mehrere mit „erreichen“ und „ihrer“.
                $"Voraussichtlich {Measures.Verb(night.Loss,"geht","gehen")} {night.Loss} Stück verloren. Kühlung rettet {night.Saved} für {Euro.Show(night.Cost)}.",  // ↳ Verlust und Rettung durch Kühlung, ein Stück mit „geht“.
                "Verkaufe gefährdete Ware oder prüfe Küche und Kühlung.","dispatch");  // ↳ Übergibt "Verkaufe gefährdete Ware oder prüfe Küche…
        int left=Capacity-Stock;  // ↳ Initialisiert left mit Capacity-Stock
        if(left<=Math.Max(3,Capacity/10))  // ↳ Gibt new(AdviceGroup.Vorrat,left<=0?0:1… als nächsten Wert aus, falls left<=Math.Max(3,Capacity/10)
            yield return new(AdviceGroup.Vorrat,left<=0?0:1,"inventory","Wenig Lagerplatz",  // ↳ Gibt new(AdviceGroup.Vorrat,left<=0?0:1… als nächsten Wert aus
                $"{Stock} von {Capacity} Plätzen belegt. Reservierungen binden Ware.",  // ↳ Übergibt $"{Stock} von {Capacity} Plätzen belegt.…
                "Neue Ernten können am fehlenden Platz scheitern.","Prüfe freie Ware, verkaufe sie oder plane einen Schuppen.","shed");  // ↳ Übergibt "Neue Ernten können am fehlenden Platz…
        var salty=SaltyBed();  // ↳ Initialisiert salty mit SaltyBed()
        if(salty!=null){  // ↳ Führt den Zweig aus, wenn salty!=null
            yield return new(AdviceGroup.Wasser,1,"soil","Salz am Beet "+salty.Id,  // ↳ Gibt new(AdviceGroup.Wasser,1,"soil","Salz am… als nächsten Wert aus
                $"{Content.Goods[salty.Crop].Name} · EC {S.Water.Quality!.SoilEc(salty.Id):0.00} mS/cm über dem Grenzwert {WaterValues.CropLimit(salty.Crop):0.00} mS/cm.",  // ↳ Übergibt $"{Content.Goods[salty.Crop].Name} · EC {S…
                "Bei aktiven Standorteffekten kann die Güte sinken.","Prüfe die Kulturgrenze. Vergleiche Regenwasser und gefiltertes Wasser.","mixture",salty.Id);  // ↳ Übergibt "Bei aktiven Standorteffekten kann die…
            if(S.Water.Quality!=null){  // ↳ Führt den Zweig aus, wenn S.Water.Quality!=null
                var example=new WaterRecipe(1,0,true);  // ↳ Initialisiert example mit ein neues Objekt vom Typ WaterRecipe
                yield return new(AdviceGroup.Wasser,2,"mixture","Lohnt sich die Aufbereitung?",  // ↳ Gibt new(AdviceGroup.Wasser,2,"mixture","Lohnt… als nächsten Wert aus
                    $"Beispiel für 1 l Reinwasser · {example.Input} l Brunnenwasser, {example.Brine} l Abwasser, {Euro.Show(example.Price)}.",  // ↳ Übergibt $"Beispiel für 1 l Reinwasser · {example…
                    "Weniger Salz kann die Güte schützen. Der spätere Erlös ist ungewiss.",  // ↳ Übergibt "Weniger Salz kann die Güte schützen. Der…
                    "Vergleiche den Preis mit Regenwasser und prüfe eine Probe vor dem Mischen.","probe");  // ↳ Übergibt "Vergleiche den Preis mit Regenwasser und…
            }  // ↳ Ende von Bedingung S.Water.Quality!=null
        }  // ↳ Ende von Bedingung salty!=null
        if(PendingPurchase is {} p){  // ↳ Führt den Zweig aus, wenn PendingPurchase is {} p
            var route=EstimateHaul(null,false);  // ↳ Initialisiert route mit EstimateHaul(null,false)
            string effect=route.Block!=""?route.Block:$"Geplant {(route.Loads.Length==1?"ist":"sind")} {Measures.Count(route.Loads.Length,"Ladung","Ladungen")} über {route.Metres:F0} m in etwa {route.Minutes:F1} Spielminuten.";  // ↳ Nennt Sperre oder Plan, eine einzelne Ladung mit „ist“ in der Einzahl.
            // BP-065.23 · Bei der Rückgabe führt der Weg vom Hauslager zum Markt.
            yield return new(AdviceGroup.Transport,1,"pickup",Returning?route.Loads.Length>1?"Mehrere Wege zum Markt":"Rückgabe unterwegs":  // ↳ Gibt new(AdviceGroup.Transport,1,"pickup"… als nächsten Wert aus
                route.Loads.Length>1?"Mehrere Wege zur Ausgabe":"Einkauf unterwegs",  // ↳ Verknüpft die Teilausdrücke mit >
                $"Für {p.Total()-p.Delivered} Stück steht die {(Returning?"Abgabe am Markt":"Entladung")} aus. Tragkraft je Weg bis {LoadLimit} Stück.",effect,  // ↳ Übergibt $"Für {p.Total()-p.Delivered} Stück steht…
                "Prüfe Gewicht und Volumen. Vergleiche die eigene Fahrt mit einer Schicht für Mira.","basket");  // ↳ Übergibt "Prüfe Gewicht und Volumen. Vergleiche die…
        }  // ↳ Ende von Bedingung PendingPurchase is {} p
        var plant=HelpState.Shelf.Understood.Contains("nature")?null:PlantAdvice();  // ↳ Ein ausgeblendeter Pflanzenhinweis darf keine Wasserhilfe verdrängen.
        if(plant!=null)yield return plant;  // ↳ Vorrang für die dringende Belastung mit passender Pflege.
        if(S.Flocks.Any(f=>f.Feed<f.Need||f.Water<f.Need))  // ↳ Gibt new(AdviceGroup.Pflege,1,"coop","Stall… als nächsten Wert aus, falls S.Flocks.Any(f=>f.Feed<f.Need||f.Water<f…
            yield return new(AdviceGroup.Pflege,1,"coop","Stall versorgen","Futter oder Wasser reicht nicht für den Bedarf.",  // ↳ Gibt new(AdviceGroup.Pflege,1,"coop","Stall… als nächsten Wert aus
                "Die Tiere können nicht vollständig versorgt werden.","Prüfe beide Vorräte und fülle fehlende Mengen nach.","supplies");  // ↳ Übergibt "Die Tiere können nicht vollständig…
        if(WaterHint(plant?.Site??0) is {} water)yield return water;  // ↳ Ein weiteres trockenes Beet kann einen eigenen Hinweis erhalten.
        foreach(var key in new[]{F.Tiles.Count==0?"garden":F.Tiles.Any(t=>t.Ready)?"harvest":"seed_plan",Stock>0?"dispatch":"shopping_walk",F.Tiles.Count>1?"zones":"camera"}){  // ↳ Verarbeitet jedes key aus new[]{F.Tiles.Count==0?"garden":F.Tiles…
            if(HelpState.Read.Contains(key)||HelpState.Shelf.Opened.Contains(key))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls HelpState.Read.Contains(key)||HelpState…
            var option=Possibilities().First(x=>x.Key==key);  // ↳ Initialisiert option mit Possibilities().First(x=>x.Key==key)
            if(!option.Ready)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !option.Ready
            var info=Explanation.All[key];  // ↳ Initialisiert info mit Explanation.All[key]
            yield return new(AdviceGroup.Entdecken,3,key,option.Title,option.Detail,info.Risk,info.Steps,info.First);  // ↳ Gibt new(AdviceGroup.Entdecken,3,key,option… als nächsten Wert aus
            break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
        }  // ↳ Ende von Schleife über new[]{F.Tiles.Count=…
    }  // ↳ Ende von Suggestions
}  // ↳ Ende von Valley
