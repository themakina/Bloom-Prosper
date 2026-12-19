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
        var availableBeds=F.Tiles.Where(t=>t.Crop==""&&!reserved.Contains(t.Id)).OrderBy(t=>t.Id).ToArray();  // ↳ Initialisiert availableBeds mit ein Array aus F.Tiles.Where(t=>t.Crop==""&&!reserved…
        var pattern=Planting.For(Content.Goods[crop],density);  // ↳ Initialisiert pattern mit Planting.For(Content.Goods[crop],density)
        int count=beds??availableBeds.Length;  // ↳ Ohne freie Fläche entsteht im Werkzeughinweis kein fiktiver Bedarf.
        return SeedQuote(crop,count,availableBeds.Length,availableBeds.Take(count).Select(t=>pattern.On(t.SquareMetres).Portions),pattern.Portions);  // ↳ Rundet für jeden Bereich getrennt.
    }  // ↳ Ende der allgemeinen Mengenplanung.
    public Result RememberSowing(int site,string crop,int density){  // ↳ Ein Klick auf Bedarf und Einkauf merkt den konkreten Bereich.
        if(By(site) is not {Owner:0,Grows:true} b||F.Find(site) is not {Crop:""})return No("Wähle einen freien Bereich.");  // ↳ Ersetzt den bisherigen Entwurf nur durch ein gültiges Ziel.
        if(PlannedSowing(site)!=null)return No("Hier ist schon eine Aussaat geplant.");  // ↳ Ein eigener oder übergebener Auftrag schützt den bisherigen Merkzettel vor dem Überschreiben.
        var draft=new SeedDraft(site,b.Form?.Slice,crop,density);  // ↳ Erkennt später auch eine Teilung bei unveränderter Hauptkennung.
        if(!draft.Valid(F.Next))return No("Kultur und Pflanzabstand prüfen.");  // ↳ Verwirft unzulässige Eingaben.
        Diary.Sowing=draft;Revision++;return Yes($"Saatplan für Bereich {site} gemerkt. Noch kein Auftrag.");  // ↳ Die Auswahl reserviert weder Geld noch Saat.
    }  // ↳ Ende der Auswahl.
    public SeedReview ReviewSowing(){  // ↳ Ermittelt beim Wiedereinstieg alle veränderlichen Werte neu.
        if(Diary.Sowing is not {} p)return new(null,0,"Kein Saatplan gemerkt.");  // ↳ Ermöglicht einen sicheren Aufruf auch ohne Entwurf.
        if(!p.Valid(F.Next))return new(null,0,"Ungültiger Saatplan. Bitte neu wählen.");  // ↳ Prüft die gemerkten Eingaben vor dem Katalogzugriff und erneut bei der Freigabe.
        if(By(p.Site) is not {Owner:0,Grows:true} b||b.Form?.Slice!=p.Slice||F.Find(p.Site) is not {} bed)  // ↳ Weicht nie auf die erste freie Nachbarfläche aus.
            return new(null,0,$"Bereich {p.Site} wurde geändert oder entfernt. Bitte neu wählen.");  // ↳ Ein Umbau erfordert eine neue Auswahl.
        if(bed.Crop!="")return new(null,0,$"Bereich {p.Site} ist mit {bed.Definition.Name} belegt. Bitte neu wählen.");  // ↳ Schützt zwischenzeitlich ausgebrachte Kulturen.
        if(PlannedSowing(p.Site)!=null)return new(null,0,"Hier ist schon eine Aussaat geplant.");  // ↳ Berücksichtigt auch die Aufträge der Belegschaft.
        int need=Planting.For(Content.Goods[p.Crop],p.Density).On(bed.SquareMetres).Portions;  // ↳ Rundet ausschließlich für die tatsächlich gewählte Fläche.
        var demand=SeedQuote(p.Crop,1,1,[need],0);  // ↳ Nutzt für den gewählten Bereich dieselbe Bestandsrechnung wie für alle freien Bereiche.
        var action=ActionsAt(p.Site,p.Crop,p.Density).FirstOrDefault(a=>a.Key=="sow");  // ↳ Die reguläre Auftragsprobe prüft auch Saatposten und Erreichbarkeit.
        return new(demand,demand.Preordered,action?.Reason??"Aussaat hier nicht möglich.");  // ↳ Die Vorschau löst keine Arbeit aus.
    }  // ↳ Ende der erneuten Prüfung.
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
        return InShipment(order,crop,order.Delivered,remaining)+6*InShipment(order,"bulk."+crop,order.Delivered,remaining);  // ↳ Zählt offene Einzelportionen und Sechserpackungen einschließlich laufender Fahrten.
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
        int held=singles+6*bundles;  // ↳ Initialisiert held mit singles+6*bundles
        int preordered=(PreorderOf(crop)?.Units??0)+6*(PreorderOf(pack)?.Units??0);  // ↳ Vorbestellte Ware senkt nur den offenen Einkauf, bis sie bezahlt und abgeholt ist.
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
