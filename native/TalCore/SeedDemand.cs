using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Verwendet dieselben Rückmeldungen wie der Aussaatauftrag.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed record SeedDemand(int Beds,int Required,int Free,int Ordered,int Basket,int Missing,  // ↳ Definiert den Datensatz SeedDemand
    int OpenBeds,BasketLine[] Target,decimal Price,decimal? LoosePrice,int Uncovered,int Preordered,int Fits,int Minimum,int NextNeed);  // ↳ Übernimmt OpenBeds vom Typ int

public sealed record SeedDraft(int Site,BedSlice? Slice,string Crop,int Density){  // ↳ Speichert nur die Auswahl, niemals einen zugesagten Bestand oder Preis.
    internal bool Valid(int next)=>Site>0&&Site<next&&Crop!=null&&Valley.Content.Crop(Crop)&&Planting.Valid(Density)&&  // ↳ Prüft Kennung, Kultur und Anbaumuster auch beim Laden.
        (Slice==null||Slice.Valid&&Slice.Parent<=Site);  // ↳ Jede weitere Teilfläche erhält eine höhere Kennung als ihr Stammbeet.
}  // ↳ Ende des Aussaatentwurfs.
public sealed record SeedReview(SeedDemand? Demand,int Preordered,string Block);  // ↳ Trennt fehlende Fläche, offene Vorbestellungen und die tatsächliche Freigabe.
public readonly record struct OutletPickup(int Day,int Grade,int Required,int Stock,int Growing,int Planned,int Missing,bool Partial){  // ↳ Beschreibt die Verteilung eines Abends im Saatplan ohne Speicherzustand.
    public int? PartialFrom {get;init;}  // ↳ Zeigt die vereinbarte Schwelle im unverbindlichen Saatplan.
    public int PlanReady {get;init;}  // ↳ Passende Planware vor der Abholung. Planned enthält nur die davon voraussichtlich abgeholten Stücke.
}  // ↳ Ende der Terminangaben im Saatplan.
public readonly record struct SeedMarketView(decimal Unit,int Local,int Home,int Cold,  // ↳ Heutiger Marktpreis des ersten Stücks, heutige Zugänge im Dorf und frei verkäufliche Vorräte dieser Kultur.
    int Requested,int RequestGrade,int Until,decimal Reward,bool Warn,string Advice);  // ↳ Die offene Kaufanfrage nennt die genaue Güte und den Gesamtbetrag, ohne eine Abnahme zu versprechen.
public sealed record SeedOutlet(int Units,int Grade,int Earliest,int Until,int Storage,int Stock,int Growing,int Required,  // ↳ Beschreibt die erste Ernte bei heutiger Aussaat und die heute freien Lagerplätze.
    int Allocated,int Unsecured,bool Frost,string Reason,IReadOnlyList<OutletPickup> Pickups){  // ↳ Nur eine Auskunft, keine Reservierung, Käuferzusage oder neue Speicherdaten.
    public SeedMarketView Market {get;init;}  // ↳ Stellt die heutige Lage der bereits berechneten ersten Ernte gegenüber.
}  // ↳ Ende der Absatzvorschau für die gewählte Fläche.

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int SeedPlanBeds=Cell.Count; // A section requires at least one separate metre cell.  // ↳ Initialisiert SeedPlanBeds mit Cell.Count
    // One parcel always holds a whole number of portions. Mix loose and six-packs
    // using the checkout prices, including line discounts. Never buy surplus for a rebate.
    public SeedDemand PlanSeed(string crop,int density,int beds)=>PlanAreas(crop,density,beds);  // ↳ Rechnet fehlende Beete weiterhin mit der Standardfläche für den Vorauskauf.
    public SeedDemand PlanOpenSeed(string crop,int density)=>PlanAreas(crop,density,null);  // ↳ Der Werkzeughinweis berücksichtigt genau die noch freien Bereiche.
    SeedDemand PlanAreas(string crop,int density,int? beds){  // ↳ Nutzt für Anzeige und Einkauf dieselbe Reihenfolge und dieselben Reservierungen.
        if(!Content.Crop(crop)||!Planting.Valid(density)||beds is <1 or >SeedPlanBeds)  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls !Content.Crop(crop)||!Planting.Valid…
            throw new ArgumentOutOfRangeException(nameof(beds),"Kultur, Pflanzabstand oder Beetanzahl prüfen.");  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab
        var reserved=Player.Jobs.Concat(StaffSowing).Where(j=>j.Tool=="sow").Select(j=>j.Id).ToHashSet();  // ↳ Initialisiert reserved mit Player.Jobs.Concat(StaffSowing).Where(j=>j…
        var pattern=Planting.For(Content.Goods[crop],density);  // ↳ Die angefragte Dichte gilt auch für freie Teilflächen.
        var availableBeds=F.Tiles.Where(t=>t.Crop==""&&!reserved.Contains(t.Id)&&(beds!=null||RowBlock(t,pattern)==null)).OrderBy(t=>t.Id).ToArray();  // ↳ Für sofort verfügbare Reihen nur passende Bereiche zählen. Die freie Mengenplanung bleibt unabhängig.
        int count=beds??availableBeds.Length;  // ↳ Ohne freie Fläche entsteht im Werkzeughinweis kein fiktiver Bedarf.
        return SeedQuote(crop,count,availableBeds.Length,availableBeds.Take(count).Select(t=>pattern.On(t.SquareMetres).Portions),pattern.Portions);  // ↳ Rundet für jeden Bereich getrennt.
    }  // ↳ Ende der allgemeinen Mengenplanung.
    readonly record struct SeedChoice(string Crop,int Density,int Site,Func<string,int>? Spacing){  // ↳ Die Auswahl bleibt flüchtig und benötigt kein neues Speicherfeld.
        public int Distance(string key){  // ↳ Der Wechsel zu einer anderen Kultur lädt auch in der Palette deren eigene Dichte.
            int d=key==Crop?Density:Spacing?.Invoke(key)??Density;  // ↳ Ohne gesonderte Vorgabe bleibt der angefragte Abstand erhalten.
            return Planting.Valid(d)?d:0;  // ↳ Für unbekannte Abstände zeigt die Hilfe das Standardmuster.
        }  // ↳ Ende der kulturbezogenen Auswahl.
        public Planting Pattern(string key)=>Planting.For(Content.Goods[key],Distance(key));  // ↳ Nutzt die reguläre Saatberechnung.
    }  // ↳ Ende der flüchtigen Auswahl.
    string? RowBlock(Tile bed,Planting pattern)=>By(bed.Id) is {Form.Slice:not null} site?  // ↳ Nur gemeinsame Beetrahmen benötigen die Abstandsprüfung an der Teilungsgrenze.
        RowSpacing(site,pattern.On(bed.SquareMetres)):null;  // ↳ Dieselben Reihenpositionen wie beim tatsächlichen Auftrag prüfen.
    static StartStep RowAdvice(string reason)=>new(StartStage.Seed,"","Reihe zu nah am Nachbarbereich",reason+" Prüfe die Punktsaat.");  // ↳ Ohne freies Ziel weder eine Reihe markieren noch unbrauchbare Saat nachbestellen.
    StartStep? SeedHint(SeedChoice choice,out Tile? empty){  // ↳ Sucht bei festem Ziel nur dort, sonst auch auf einer kleineren freien Fläche.
        empty=choice.Site==0?F.Tiles.FirstOrDefault(Sowable):F.Find(choice.Site);  // ↳ Der gewählte Bereich hat Vorrang vor der Reihenfolge im Hof.
        if(empty==null||!Sowable(empty))return choice.Site==0?null:new(StartStage.Seed,"sow","Wähle ein freies Beet","Der gewählte Bereich ist nicht mehr frei. Wähle die Fläche neu.");  // ↳ Ein entfallenes Ziel wird nicht still ersetzt.
        var first=empty;string? obstacle=null;  // ↳ Eine passende andere Kultur hat Vorrang vor der Abstandswarnung.
        StartStep? Match(string key){  // ↳ Ein Auftrag muss aus einem einzigen freien Saatposten möglich sein.
            if(!F.Seeds.ContainsKey(key)||!Content.Crop(key))return null;  // ↳ Unbekannte Waren und Nichtkulturen scheiden aus.
            int free=FreeSeed(key);if(free<1)return null;  // ↳ Vormerkungen werden nur einmal je Kultur abgezogen.
            var pattern=choice.Pattern(key);  // ↳ Verwendet dieselbe Reihenberechnung wie der Auftrag.
            int Need(Tile t)=>pattern.On(t.SquareMetres).Portions;  // ↳ Rundet den Bedarf jedes Bereichs für sich auf.
            var target=first;  // ↳ Eine bewusst gewählte Teilfläche nie durch eine andere ersetzen.
            bool Fits(Tile t)=>Sowable(t)&&RowBlock(t,pattern)==null;  // ↳ Jede Kultur bringt ihr eigenes Muster und ihren eigenen Mindestabstand mit.
            if(RowBlock(first,pattern) is {} reason){  // ↳ Die Nachbarschaft kann sich seit der letzten Auswahl geändert haben.
                obstacle??=reason;  // ↳ Den genauen Abstand des ersten abgewiesenen Vorschlags merken.
                if(choice.Site!=0||F.Tiles.FirstOrDefault(Fits) is not {} otherBed)return null;  // ↳ Nur bei freier Zielwahl ein zweites Beet suchen.
                target=otherBed;  // ↳ Bedarf und Vorrat für den tatsächlich nutzbaren Bereich berechnen.
            }  // ↳ Ende der Auswahl bei einer Abstandsverletzung.
            int need=Need(target);  // ↳ Die Portionenzahl steigt monoton mit der Fläche.
            var source=need>free?null:Source(key,need,Player.Jobs);  // ↳ Trotz ausreichender Gesamtsaat kann ein einzelner Saatposten fehlen.
            if(source is not {Ok:true}){  // ↳ Sucht nur bei freier Wahl nach einer kleineren Alternative.
                if(choice.Site!=0)return null;  // ↳ Eine feste Auswahl wird niemals durch ein anderes Beet ersetzt.
                var smallest=F.Tiles.Where(Fits).MinBy(t=>t.SquareMetres);  // ↳ Eine kleinere Fläche muss zur aktuellen Kultur passen.
                if(smallest==null||Need(smallest)>=need)return null;  // ↳ Gleiche Mengen brauchen keine zweite Postenprüfung.
                target=smallest;need=Need(target);  // ↳ Zeiger und Mengenangabe wechseln gemeinsam zum kleineren Ziel.
                if(need>free||!(source=Source(key,need,Player.Jobs)).Ok)return null;  // ↳ Auch hier muss ein einzelner Saatposten genügen.
            }  // ↳ Ende der Flächenauswahl.
            int left=source.Free-need,open=1;  // ↳ Zieht den Bedarf nur in der Vorschau vom nutzbaren Posten ab.
            if(choice.Site==0&&left>0)foreach(var other in F.Tiles){  // ↳ Nennt weitere Beete nur bei tatsächlich ausreichender Saat.
                if(other.Id==target.Id||Need(other)>left||!Fits(other))continue;  // ↳ Die angezeigte Zahl schließt gesperrte Nachbarreihen aus.
                left-=Need(other);open++;if(left==0)break;  // ↳ Jede Portion kann nur einem Bereich zugutekommen.
            }  // ↳ Ende der Reichweitenprüfung.
            return new(StartStage.Seed,"sow",open==1?"Säe auf dem freien Beet aus":$"Säe auf {open} freien Beeten aus",  // ↳ Zeigt die mit diesem Posten erreichbare Anzahl.
                $"Wähle „Saatgut“ und {Content.Goods[key].Name}. Für {target.SquareMetres:0.##} m² brauchst du {need} × Saat. {free} frei, {OrderedSeed(key)} bezahlt und noch nicht abgeladen.",target.Id){SowCrop=key};  // ↳ Bestellte Ware wird erst nach dem Abladen frei.
        }  // ↳ Ende der Prüfung einer Kultur.
        if(Match(choice.Crop) is {} selected)return selected;  // ↳ Eine passende Auswahl bleibt erhalten.
        foreach(string key in F.Seeds.Keys)if(key!=choice.Crop&&Match(key) is {} alternative)return alternative;  // ↳ Bietet eine verfügbare Alternative vor dem Einkauf an.
        return obstacle==null?null:RowAdvice(obstacle);  // ↳ Die letzte mögliche Reihe scheitert am Abstand, nicht am Vorrat.
    }  // ↳ Ende des Saatvorschlags.
    int SeedRefill(string crop,SeedChoice choice){  // ↳ Rechnet den nächsten Anbauzyklus über alle vorhandenen Flächen.
        var pattern=choice.Pattern(crop);  // ↳ Berücksichtigt den Abstand der vorgeschlagenen Kultur.
        return SeedQuote(crop,F.Tiles.Count,F.Tiles.Count,F.Tiles.Select(t=>pattern.On(t.SquareMetres).Portions),0).Missing;  // ↳ Andere Saatarten werden nicht als Teilportion angerechnet.
    }  // ↳ Ende der Vorratsberechnung.
    StartStep? Supply(Tile empty,SeedChoice choice){  // ↳ Prüft Geschenk, bestehende Zusagen und den verbleibenden Bedarf am gewählten Beet.
        bool gift=!F.DailySeed;  // ↳ Ein Geschenk darf auch nur einen Teil des Bedarfs decken.
        var crop=gift?"radish":Content.Crop(choice.Crop)&&OnDisplay(choice.Crop)>0&&F.Money>=ShelfPrice(choice.Crop,1)?choice.Crop:SeedOnOffer();  // ↳ Bei fehlendem Angebot bleibt der günstigste Ersatz erreichbar.
        if(crop==null||!gift&&F.Money<ShelfPrice(crop,1))return null;  // ↳ Ohne bezahlbaren Nachschub bleibt der bisherige Warteweg.
        var pattern=choice.Pattern(crop);  // ↳ Berechnet auch beim Ersatz den richtigen Abstand.
        if(RowBlock(empty,pattern) is {} reason){  // ↳ Ein tägliches Geschenk oder ein Nachkauf verschiebt keine vorhandene Wurzel.
            if(choice.Site!=0||F.Tiles.FirstOrDefault(t=>Sowable(t)&&RowBlock(t,pattern)==null) is not {} other)return RowAdvice(reason);  // ↳ Keine Einkaufsaufforderung für eine gesperrte Reihe.
            empty=other;  // ↳ Bei freier Wahl die Menge am geeigneten Beet erklären.
        }  // ↳ Ende der Zielprüfung vor dem Saatkauf.
        int need=pattern.On(empty.SquareMetres).Portions;  // ↳ Die erste Angabe im Hinweis gehört nur zum Ziel.
        var demand=choice.Site==0?PlanOpenSeed(crop,choice.Distance(crop)):SeedQuote(crop,1,1,[need],0);  // ↳ Die Mengenplanung fasst nur bei freier Wahl mehrere offene Beete zusammen.
        string detail=$"{Content.Goods[crop].Name} für {empty.SquareMetres:0.##} m² · {need} nötig, {demand.Free} frei, {demand.Ordered} bezahlt, {demand.Preordered} vorbestellt, {demand.Basket} im Korb. ";  // ↳ Der Warenkorb ist keine verfügbare Saat.
        if(gift)return new(StartStage.SeedShop,"shop","Dir fehlt Saatgut",detail+"Öffne „Handel“. Dort erhältst du täglich zwei Radieschensamen geschenkt.",empty.Id);  // ↳ Nach dem Geschenk wird der Fehlbedarf neu geprüft.
        if(demand.Missing==0)return new(StartStage.SeedShop,"shop","Prüfe den Saatvorrat",detail+"Prüfe die Bestellung oder den Posten in der Saatgutbank.",empty.Id);  // ↳ Verhindert einen doppelten Kauf bei bereits gedeckter Menge.
        return new(StartStage.SeedShop,"shop","Dir fehlt Saatgut",detail+$"Öffne „Handel“. {HowToBuy}",empty.Id,crop,Portions(crop,demand.Missing));  // ↳ Beachtet die vorhandene Kaufkraft und die Auslage.
    }  // ↳ Ende des Nachschubvorschlags.
    public Result RememberSowing(int site,string crop,int density){  // ↳ Ein Klick auf Bedarf und Einkauf merkt den konkreten Bereich.
        if(By(site) is not {Owner:0,Grows:true} b||F.Find(site) is not {Crop:""})return No("Wähle einen freien Bereich.");  // ↳ Ersetzt den bisherigen Entwurf nur durch ein gültiges Ziel.
        if(PlannedSowing(site)!=null)return No("Hier ist schon eine Aussaat geplant.");  // ↳ Ein eigener oder übergebener Auftrag schützt den bisherigen Merkzettel vor dem Überschreiben.
        var draft=new SeedDraft(site,b.Form?.Slice,crop,density);  // ↳ Erkennt später auch eine Teilung bei unveränderter Hauptkennung.
        if(!draft.Valid(F.Next))return No("Kultur und Pflanzabstand prüfen.");  // ↳ Verwirft unzulässige Eingaben.
        if(b.Form?.Slice!=null&&RowSpacing(b,Planting.For(Content.Goods[crop],density).On(b.Area)) is {} reason)return No(reason);  // ↳ Ein blockierter Neuentwurf darf den bisherigen Saatplan nicht ersetzen.
        Diary.Sowing=draft;Revision++;return Yes($"Saatplan für Bereich {site} gemerkt. Noch kein Auftrag.");  // ↳ Die Auswahl reserviert weder Geld noch Saat.
    }  // ↳ Ende der Auswahl.
    (Tile? Bed,string Block) SowingArea(SeedDraft p){  // ↳ Saatbedarf und Absatz verwenden exakt denselben noch freien Bereich.
        if(!p.Valid(F.Next))return (null,"Ungültiger Saatplan. Bitte neu wählen.");  // ↳ Erkennt ungültige Kultur und ungültigen Abstand.
        if(By(p.Site) is not {Owner:0,Grows:true} b||b.Form?.Slice!=p.Slice||F.Find(p.Site) is not {} bed)  // ↳ Vergleicht Eigentum, Flächenteil und Kennung.
            return (null,$"Bereich {p.Site} wurde geändert oder entfernt. Bitte neu wählen.");  // ↳ Verhindert den stillen Wechsel auf eine andere Teilfläche.
        if(bed.Crop!="")return (null,$"Bereich {p.Site} ist mit {bed.Definition.Name} belegt. Bitte neu wählen.");  // ↳ Bereits bestellte Beete liefern keinen weiteren Planertrag.
        if(PlannedSowing(p.Site)!=null)return (null,"Hier ist schon eine Aussaat geplant.");  // ↳ Berücksichtigt auch die Aufträge der Belegschaft.
        if(b.Form?.Slice!=null&&RowSpacing(b,Planting.For(Content.Goods[p.Crop],p.Density).On(bed.SquareMetres)) is {} reason)  // ↳ Nach Versetzen, Vormerken und Laden gilt der tatsächliche Platz am Rand.
            return (null,reason);  // ↳ Einkauf, Ertragsvorschau und Freigabe warten auf eine passende Lage. Der Entwurf bleibt erhalten.
        return (bed,"");  // ↳ Das echte Beet bleibt unverändert.
    }  // ↳ Ende der gemeinsamen Flächenprüfung.
    public SeedReview ReviewSowing(){  // ↳ Prüft die weiterhin gültige Merkliste und ihre Beschaffung.
        if(Diary.Sowing is not {} p)return new(null,0,"Kein Saatplan gemerkt.");  // ↳ Einen fehlenden Merkzettel nicht ersetzen.
        var area=SowingArea(p);  // ↳ Kontrolliert den Standort unabhängig von der verfügbaren Saat.
        if(area.Bed is not {} bed)return new(null,0,area.Block);  // ↳ Gibt wie bisher den konkreten Sperrgrund zurück.
        int need=Planting.For(Content.Goods[p.Crop],p.Density).On(bed.SquareMetres).Portions;  // ↳ Rundet ausschließlich für die tatsächlich gewählte Fläche.
        var demand=SeedQuote(p.Crop,1,1,[need],0);  // ↳ Nutzt für den gewählten Bereich dieselbe Bestandsrechnung wie für alle freien Bereiche.
        var action=ActionsAt(p.Site,p.Crop,p.Density).FirstOrDefault(a=>a.Key=="sow");  // ↳ Die reguläre Auftragsprobe prüft auch Saatposten und Erreichbarkeit.
        return new(demand,demand.Preordered,action?.Reason??"Aussaat hier nicht möglich.");  // ↳ Die Vorschau löst keine Arbeit aus.
    }  // ↳ Ende der erneuten Prüfung.
    // Warnung im Saatplan (BP-040.04): Kohl auf einem freien Bereich in laufender Kohlpause verliert eine Gütestufe. Dieselbe
    // Regel wie der Hinweis im Beetfenster und die Warnung im Zonenfenster. Leer ohne Kohl, ohne Pause oder nach einer Änderung der Fläche.
    public string SowingPause(SeedDraft plan)=>SowingArea(plan).Bed is {} bed&&Game.SownPause(bed,plan.Crop) is >0 and var left?  // ↳ Nur ein gültiger, freier Bereich mit Kohl in der Pause.
        $"Kohlpause noch {Game.PauseDays(left)}, {Content.Goods[plan.Crop].Name} verliert eine Gütestufe"+  // ↳ Restdauer und Folge für die geplante Kultur.
        (Game.PauseFree(bed) is {} free?$"  ·  Beet {free.Id} ohne Pause":""):"";  // ↳ Ausweichbeet wie im Beetfenster, sonst nur die Warnung.
    public SeedOutlet? SowingOutlet(SeedDraft plan){  // ↳ Rechnet nur den gemerkten Saatplan und nur dessen erste Ernte durch.
        if(plan==null||Diary.Sowing!=plan||SowingArea(plan).Bed is not {} empty)return null;  // ↳ Nach einem Austausch, einer Belegung oder Teilung ist eine neue Auswahl nötig.
        var preview=empty.At(empty.Pos);  // ↳ Die Beetkopie liest den Boden nur, sie wird nie dem Hof hinzugefügt.
        preview.LocalBook=Content;preview.Crop=plan.Crop;preview.Density=plan.Density;  // ↳ Verwendet die echte Anbaufläche, Fruchtfolge und Versorgung am Standort.
        preview.Age=preview.Round=preview.SpotCount=preview.Exposure=preview.Ripening=preview.RemainingCrop=preview.PickedCrop=0;  // ↳ Keine Resternte oder Einzelpunkte aus einem anderen Durchgang.
        preview.CabbagePause=Game.SownPause(empty,plan.Crop);  // ↳ Kohl in der laufenden Kohlpause verliert auch in der Vorschau eine Gütestufe.
        var seed=SeedPlan(plan.Crop,plan.Density,preview.SquareMetres);  // ↳ Berücksichtigt den gewählten Saatposten und seine bereits gebundenen Portionen.
        var line=Line(seed.Line);  // ↳ Ohne bekannte Zuchtlinie gelten die Werte der Handelssaat.
        int pace=line==null?0:Genome.Head(line.Score(Trait.Pace),false);  // ↳ Schnelle Linien beginnen früher, langsame benötigen eine zusätzliche Wachstumsnacht.
        if(By(plan.Site)?.Kind=="glass")preview.Age=1;  // ↳ Ein Gewächshaus startet wie bei der echten Aussaat mit einem Wachstumstag Vorsprung.
        if(pace>0)preview.Age=Math.Min(preview.Definition.Days-1,preview.Age+pace);  // ↳ Gleiche Obergrenze wie nach einer echten Aussaat.
        int first=RipeDay(preview)+Math.Max(0,-pace),until=first+ShelfLife(plan.Crop)-1;  // ↳ Früheste Ernte ohne Pflegerückstand, letzter nutzbarer Tag im Haus einschließlich.
        bool frost=FrostThreat(preview);  // ↳ Prüft nur die bevorstehende Nacht am konkreten Standort.
        int nights=frost?Math.Max(0,1-(line==null?0:Genome.Tolerance(line.Score(Trait.Hardiness)))):0;  // ↳ Die bekannte Toleranz wirkt wie bei der wachsenden Kultur.
        var toll=(S.Frost??new FrostLedger()).Toll(nights);  // ↳ Keine erfundenen Frostnächte und keine Änderung der Frostchronik.
        int bonus=line==null?0:BredYield(preview,new PlantHistory{Line=line.Id});  // ↳ Übernimmt die normale Mengenwirkung einer Zuchtlinie für die erste Ernte.
        int units=Game.ProjectedYield(preview,toll.Missing-bonus),grade=Game.GradeWith(preview,toll.Grade);  // ↳ Rechnet mit der vorhandenen Ertrags- und Güteregel ohne künftige Pflegeboni.
        int storage=Math.Max(0,Capacity-Stock);  // ↳ Heutige freie Plätze, ohne angenommene Verkäufe oder spätere Erweiterungen.
        var deals=DealIntact?Contracts.Where(d=>d.K==plan.Crop).ToArray():[];  // ↳ Dieselbe Ernte kann verschiedenen Abnehmern dienen.
        int minimum=deals.Length==0?0:deals.Min(d=>d.Grade);  // ↳ In der Summe reicht die niedrigste vertraglich nutzbare Güte.
        int stock=DealStock(plan.Crop,minimum),growing=0;OutletPickup[] rows=[];  // ↳ Die freie Ware fließt nur einmal in die Übersicht ein.
        if(deals.Length!=0){  // ↳ Nur unterschriebene Termine binden die unverbindliche Planernte.
            var days=deals.SelectMany(d=>PickupDays(d).Select(day=>(Day:day,d.Grade))).ToArray();  // ↳ Haltbarkeit und Güte gehören zu jedem einzelnen Termin.
            bool InTime(DealSupply item)=>days.Any(x=>x.Grade<=item.Grade&&item.From<=x.Day&&x.Day<=item.Until);  // ↳ Die verfügbare Menge muss wenigstens einen Abend erreichen.
            var sources=DealSources(plan.Crop).Where(InTime).ToList();  // ↳ Jede Charge und jedes Beet genau einmal einbeziehen.
            frost|=sources.Any(s=>s.Harvest&&(s.FrostLoss>0||s.FrostGrade<s.Grade));  // ↳ Erfasst auch die bedrohte Ersatzernte.
            var usable=sources.Select(s=>s.AfterFrost()).Where(s=>s.Units>0&&InTime(s)).ToList();  // ↳ Nur noch termingerechte Ware geeigneter Güte zählt.
            growing=usable.Where(s=>s.Harvest).Sum(s=>s.Units);  // ↳ Ein Beet darf auch bei mehreren Verträgen nur einmal eingehen.
            if(grade>=minimum&&storage>0)usable.Add(new(first,until,grade,Math.Min(units,storage),Harvest:true,Planned:true));  // ↳ Begrenzt den neuen Ertrag auf den verfügbaren Platz.
            List<OutletPickup> timeline=[];  // ↳ Alle Abende werden anschließend chronologisch angezeigt.
            foreach(var deal in deals){  // ↳ Die Aufteilung erfolgt nach derselben Reihenfolge wie bei der tatsächlichen Abholung.
                int closed=deal.Done+deal.Missed;var selected=new OutletPickup[deal.OpenSchedule.Count-closed];  // ↳ Abgerechnete Abende sind erledigt.
                AllocateWeeks(deal.Next,deal.Units,usable,deal.OpenSchedule,closed,null,deal.AllowPartial,selected,deal.Grade,deals.Where(x=>x!=deal));  // ↳ Frühere Abnehmer verbrauchen die passenden Stücke zuerst.
                timeline.AddRange(selected);  // ↳ Jeder Abend hat genau einen Abnehmer und eine eigene Zeile.
            }  // ↳ Ende der Vertragsfolge.
            rows=timeline.OrderBy(r=>r.Day).ToArray();  // ↳ Die Blätterfolge beginnt beim nächsten Termin der Kultur.
        }  // ↳ Ende des Abholplans.
        int allocated=rows.Sum(r=>r.Planned);  // ↳ Nur die in diesem Szenario wirklich benötigte eigene Erntemenge.
        string why=storage<units?"Heute fehlt Lagerplatz. Schaffe vor der Ernte Platz oder wähle weniger Fläche.":  // ↳ Die Rechnung setzt keine freien Plätze in der Zukunft voraus.
            deals.Length==0?"Keine bestätigte Abnahme. Prüfe den Dorfhandel oder plane eine kleinere Fläche.":  // ↳ Spätere Nachfrage bleibt offen.
            grade<minimum?"Güte zu niedrig. Prüfe Abstand, Düngung und Frostschutz vor der Aussaat.":  // ↳ Weist auf die vertragliche Gütegrenze hin.
            rows.All(r=>r.Day<first)?"Die Abholung liegt vor der Reife. Prüfe vorhandene Ware oder eine frühere Kultur.":  // ↳ Ein zu später Ertrag kann keinen früheren Termin bedienen.
            !rows.Any(r=>r.Day>=first&&r.Day<=until)?"Kein Termin in der Frischezeit. Prüfe eine spätere Aussaat.":  // ↳ Rechnet nicht mit unbestätigter Kühlung.
            !rows.Any(r=>r.Day>=first&&r.Day<=until&&grade>=r.Grade)?"Die Güte reicht an den fristgerechten Abenden nicht. Prüfe andere Termine.":  // ↳ Die niedrigste Güte allein beweist keine passende Abholung.
            allocated==0&&rows.Any(r=>r.PlanReady>0&&r.PartialFrom is int n&&r.Required-r.Missing<n)?"Die Mindestmenge ist nicht erreicht. Prüfe weitere passende Beete.":  // ↳ Die erwarteten Stücke bleiben ohne ausreichend passende Ware frei.
            allocated==0&&rows.Any(r=>r.Day>=first&&r.Day<=until&&!r.Partial&&r.Missing>0)?"Für die volle Abholung fehlt Ware. Prüfe weitere passende Beete.":  // ↳ Teilmengen werden nur nach vereinbarter Teilabnahme abgeholt.
            allocated==0?"Der Bedarf ist bereits gedeckt. Prüfe eine andere Kultur oder einen späteren Termin.":  // ↳ Bestehende Mengen ersetzen keine zusätzliche Käuferzusage.
            allocated<units?"Für den Rest ist die Nachfrage offen. Prüfe Lagerung oder eine kleinere Fläche.":  // ↳ Die übrige Ernte ist nicht für einen Verkauf festgelegt.
            "Nur bei rechtzeitiger Ernte und passender Güte. Prüfe die Termine vor der Abholung.";  // ↳ Auch rechnerische Deckung ist keine Zahlungsgarantie.
        int unsecured=units-allocated;  // ↳ Nur geplante Abholungen mindern den offenen Ernteanteil, niemals heutige Kaufanfragen.
        return new(units,grade,first,until,storage,stock,growing,rows.Sum(r=>r.Required),allocated,unsecured,frost,why,rows){  // ↳ Verwendet für beide Ansichten dieselbe Terminrechnung.
            Market=SowingMarket(plan.Crop,grade,unsecured,stock,minimum)  // ↳ Der heutige Marktwert bezieht sich auf die erwartete Güte und genau ein Stück.
        };  // ↳ Die Vorschau hinterlegt weder einen Auftrag noch einen Preis im Spielstand.
    }  // ↳ Ende der reinen Absatzvorschau.
    SeedMarketView SowingMarket(string crop,int grade,int unsecured,int stock,int minimum){  // ↳ Vergleicht die geplante Kultur mit dem heutigen Absatz ohne Probebuchung.
        int home=stock,cold=0,local=0;  // ↳ Der Plan enthält bereits alle freien Hausbestände ab der Mindestgüte des Vertrags.
        for(int q=0;q<minimum;q++)home+=FreeForSale(crop,q);  // ↳ Für den Markt auch die übrigen Güten erfassen, keine gebundene Ware.
        foreach(var lot in S.Lots)if(lot.Store>0&&lot.K==crop)cold+=FreeCooled(lot);  // ↳ Gekühlte Ware liegt getrennt und steht nicht automatisch für die Hausabholung bereit.
        if(S.Flow is {} flow)foreach(var item in flow.Food)if(item.Bought==F.Day&&item.K==crop&&item.From==0)local+=item.N;  // ↳ Nur heute bei dir eingelagerte Dorfkäufe zählen, keine Weitergabe in die Region und kein Hoftor der Nachbarhöfe.
        var request=F.World.Open;  // ↳ Liest die vorhandene Kaufanfrage, ohne selbst eine zu erzeugen.
        if(request!=null&&(request.K!=crop||request.Until<F.Day||!RequestIntact||confirmedSale.Sale?.Request==request.Id))request=null;  // ↳ Eine schon von der Spielfigur oder Mira bediente Anfrage nicht erneut anbieten.
        bool warn=unsecured>0&&(home>0||cold>0);  // ↳ Heutiger Vorrat und ungesicherte Ernte sind ein Risiko, keine gesicherte Überschussmenge.
        string advice=warn?"Überschuss möglich. Prüfe vor der Aussaat den freien Vorrat.":  // ↳ Weder Frische noch Absatz des heutigen Bestands bis zum Erntetag unterstellen.
            unsecured>0?"Abnahme noch offen. Prüfe bei der Ernte den Bedarf im Dorf.":  // ↳ Die Käufe von heute sind keine Bestellung für die Zukunft.
            "Die Ernte passt zum Abholplan, wenn Reife und Güte stimmen.";  // ↳ Auch ein vollständig gedeckter Plan bleibt eine Schätzung.
        return new(Game.Price(crop,grade),local,home,cold,request?.N??0,request?.Grade??0,request?.Until??0,request?.Reward??0,warn,advice);  // ↳ Nutzt den Marktpreis vor dem Mengenabschlag und den unveränderten Gesamtbetrag der Anfrage.
    }  // ↳ Ende des heutigen Vergleichs zum Saatplan.
    public Result FinishSeedDraft(SeedDraft expected,bool sow){  // ↳ Nur eine ausdrückliche Bestätigung oder das Verwerfen beendet den Plan.
        if(Diary.Sowing is not {} p||p!=expected)return No("Saatplan geändert. Bitte erneut prüfen.");  // ↳ Schützt vor einem zweiten Klick und veralteten Dialogen.
        if(sow){  // ↳ Beim Verwerfen bleibt die Bestellung unberührt.
            var review=ReviewSowing();  // ↳ Der Bestand kann sich seit der letzten Anzeige geändert haben.
            if(review.Block!="")return No(review.Block);  // ↳ Hält einen noch nicht ausführbaren Wunsch offen.
            var result=Perform(p.Site,"sow",p.Crop,p.Density);  // ↳ Verwendet die reguläre Aussaat samt Reservierung.
            if(!result.Ok)return result;  // ↳ Bei Ablehnung bleibt der Entwurf erhalten.
            Diary.Sowing=null;return result;  // ↳ Nur der angenommene Auftrag ersetzt den Entwurf.
        }  // ↳ Ende der Auftragsfreigabe.
        Diary.Sowing=null;Revision++;return Yes("Saatplan verworfen. Einkäufe bleiben erhalten.");  // ↳ Löscht keine Bestellung oder Vorräte.
    }  // ↳ Ende der Entscheidung.
    public int OrderedSeed(string crop){  // ↳ Die restliche bezahlte Saat gehört auch nach einem Flächenwechsel zum Hof.
        if(PendingPurchase is not {FromShop:true} order||!Content.Crop(crop))return 0;  // ↳ Zählt weder Rückgaben noch andere Artikel als Saat.
        int remaining=order.Total()-order.Delivered;  // ↳ Bereits entladene Portionen zählen zum Hofvorrat.
        return InShipment(order,crop,order.Delivered,remaining)+6*InShipment(order,"bulk."+crop,order.Delivered,remaining)+  // ↳ Zählt offene Einzelportionen und Sechserpackungen einschließlich laufender Fahrten.
            VarietyKeys(crop).Sum(key=>InShipment(order,key,order.Delivered,remaining));  // ↳ Bezahlte Sortensaat derselben Kultur kommt ebenfalls ins Saatlager.
    }  // ↳ Ende der bezahlten Restmenge.
    SeedDemand SeedQuote(string crop,int beds,int open,IEnumerable<int> areaPortions,int fallback){  // ↳ Trennt den freien Vorrat von unterwegs befindlicher und zugesagter Saat.
        int free=FreeSeed(crop),required=Math.Max(0,beds-open)*fallback;  // ↳ Nur der Vorauskauf zählt noch nicht angelegte Beete.
        int used=0,fits=0,minimum=0,next=0;  // ↳ Die Reichweite bezieht sich ausschließlich auf vorhandene Bereiche.
        foreach(int need in areaPortions){  // ↳ Die Reihenfolge der Bereiche bleibt unverändert.
            if(minimum==0||need<minimum)minimum=need;  // ↳ Eine kleinere Fläche kann gesondert gewählt werden.
            used+=need;  // ↳ Berücksichtigt alle vorherigen Bereiche.
            if(used<=free)fits++;  // ↳ Nur bereits entladene und ungebundene Saat genügt zur Aussaat.
            else if(next==0)next=need;  // ↳ Hält den Bedarf des ersten nicht gedeckten Bereichs fest.
        }  // ↳ Ende der Reichweitenprüfung.
        required+=used;  // ↳ Führt echte Flächen und etwaige Vorausplanung zusammen.
        int ordered=OrderedSeed(crop);  // ↳ Rechnet nur die noch nicht entladene Saat an.
        string pack="bulk."+crop;  // ↳ Unterscheidet Einzelportionen und Großpackungen im Warenkorb.
        int singles=InCart(crop),bundles=InCart(pack);  // ↳ Legt singles, bundles vom Typ int an
        int held=singles+6*bundles+VarietyKeys(crop).Sum(InCart);  // ↳ Sortensaat im Wagen deckt den Bedarf wie Handelssaat.
        int preordered=(PreorderOf(crop)?.Units??0)+6*(PreorderOf(pack)?.Units??0)+VarietyKeys(crop).Sum(key=>PreorderOf(key)?.Units??0);  // ↳ Vorbestellte Ware senkt nur den offenen Einkauf, bis sie bezahlt und abgeholt ist, auch bei Sorten.
        int missing=Math.Max(0,required-free-ordered-held-preordered);  // ↳ Initialisiert missing mit den größeren Wert aus (0,required-free-ordered-held-preordered)
        int available=OnShelf(crop),bulks=OnShelf(pack);  // ↳ Legt available, bulks vom Typ int an
        decimal Price(int n,int bulk)=>(n==0?0:ShelfPrice(crop,n))+(bulk==0?0:ShelfPrice(pack,bulk));  // ↳ Definiert die lokale Funktion Price
        decimal? loose=missing<=available?Price(singles+missing,bundles):null;  // ↳ Initialisiert loose mit je nach missing<=available entweder Price(singles… oder null
        int best=0,looseCount=singles,packCount=bundles;  // ↳ Legt best, looseCount, packCount vom Typ int an
        decimal total=Price(singles,bundles);  // ↳ Initialisiert total mit Price(singles,bundles)
        for(int i=0;i<=Math.Min(missing/6,bulks);i++){  // ↳ Wiederholt den Schritt, solange i<=Math.Min(missing/6,bulks)
            int n=Math.Min(available,missing-i*6);  // ↳ Initialisiert n mit den kleineren Wert aus (available,missing-i*6)
            int portions=n+6*i;  // ↳ Initialisiert portions mit n+6*i
            decimal price=Price(singles+n,bundles+i);  // ↳ Initialisiert price mit Price(singles+n,bundles+i)
            if(portions<best||portions==best&&price>total)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls portions<best||portions=…
            best=portions;total=price;looseCount=singles+n;packCount=bundles+i;  // ↳ Setzt best auf portions
        }  // ↳ Ende von Zählschleife
        List<BasketLine> target=[];  // ↳ Initialisiert target mit []
        if(looseCount>0)target.Add(new(crop,looseCount));  // ↳ Ergänzt new(crop,looseCount) in target, falls looseCount>0
        if(packCount>0)target.Add(new(pack,packCount));  // ↳ Ergänzt new(pack,packCount) in target, falls packCount>0
        return new(beds,required,free,ordered,held,missing,open,[..target],total,loose,missing-best,preordered,fits,minimum,next);  // ↳ Liefert eine neue Instanz mit (beds,required,free,ordered,held,missing…
    }  // ↳ Ende der Packungsrechnung.
}  // ↳ Ende von Valley
