using System.Text.Json.Serialization;  // ↳ Der Grundriss steht nur an Eigenheimen im Spielstand.
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Eigenheim nach eigenem Grundriss (BP-021.25 bis 021.27, BP-014.03). Ein Hof hat höchstens ein Eigenheim neben dem Landhaus.
// Gebaut wird in einem Zug wie ein Bauauftrag: Der Entwurf wird geprüft, der Kostenvoranschlag bestätigt und dann sofort gebaut.
// Ein Umbau vergleicht den Entwurf mit dem gebauten Haus. Nur neue Wände, Öffnungen, Böden, Beläge und Dachflächen kosten,
// Abriss kostet nichts und bringt nichts zurück. Die Wände sperren im Wegnetz nur die Kanten, die Räume bleiben begehbar.
// Die Einrichtung (BP-021.28, 021.36) läuft über denselben Voranschlag: neue oder umgefärbte Stücke kosten den Katalogpreis,
// Umstellen kostet nichts. Stehende Möbel sperren ihre Zellen, niemand wird zugestellt. Das Möbellager (BP-021.37) gehört zum Haus:
// Einlagern und Wiederaufstellen kosten nichts, ein verkauftes Stück bringt den halben Katalogpreis vom Möbelhandel zurück, auch
// beim Abbau des ganzen Hauses. Gekauft wird immer zum vollen Preis, darum bringt kein Weg mehr Geld zurück, als er gekostet hat.

/// <summary>Kostenvoranschlag für einen Entwurf. Gilt nur für denselben Tag, Weltstand und Kassenstand.</summary>
public sealed record HomeQuote(int Day,int Revision,decimal Cash,int Site,HouseBill Bill,string Reason)  // ↳ Wie Angebote an Kasse und Schlauchwagen.
{  // ↳ Beginn von HomeQuote
    public bool Ok=>Reason=="";  // ↳ Ein leerer Grund heißt baubar.
    public decimal Cost=>Bill.Total;  // ↳ Zu zahlender Betrag ohne Rückkauf.
    public decimal Refund=>Bill.Refund;  // ↳ Rückkauf verkaufter Möbel (BP-021.37).
}  // ↳ Ende von HomeQuote

public sealed partial record Site  // ↳ Ergänzt Bauobjekte um den Grundriss des Eigenheims.
{  // ↳ Beginn von Site
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public HousePlan? House {get;init;}  // ↳ Nur Eigenheime tragen einen Grundriss.
    bool ValidHouse=>House==null?Kind!=Valley.HouseKind:Kind==Valley.HouseKind&&Owner==0&&Dir==0&&Skew==0&&Pivot==null&&  // ↳ Eigenheime liegen achsparallel auf dem eigenen Hof.
        House.Problem==""&&House.Tidy&&At==House.Anchor;  // ↳ Nur ein bewohnbarer Grundriss, verankert an seiner Nordwestecke.
}  // ↳ Ende von Site

public sealed partial class Valley  // ↳ Hausbau im Kern.
{  // ↳ Beginn von Valley
    public const string HouseKind="home";  // ↳ Bauart des Eigenheims.
    public const string FurnitureItem="einrichtung",FurnitureAsset="Einrichtung";  // ↳ Buchungsposten und Anlagenname der Möbel im Eigenheim (BP-021.36).
    public const string FurnitureSale="Möbelverkauf";  // ↳ Einnahme aus dem Rückkauf durch den Möbelhandel (BP-021.37).
    public Site? OwnHouse=>S.Sites.Find(x=>x.Kind==HouseKind&&x.Owner==0);  // ↳ Das gebaute Eigenheim oder null.

    // Prüft Lage und Zugang wie bei jedem Bau, aber mit den Wänden als gesperrten Kanten statt gesperrter Zellen.
    Result SurveyHouse(Site proposed){  // ↳ Gemeinsame Prüfung für Kostenvoranschlag und Bau.
        if(!proposed.ValidBays)return No("Ungültiger Grundriss.");  // ↳ Dieselbe Regel wie beim Laden.
        if(proposed.Cells().Any(p=>Land(p)?.Owner!=0))return No("Das ganze Haus muss auf deinem Land stehen.");  // ↳ Jede Zelle der Wohnfläche auf eigenem Grund.
        if(Land(proposed.Door)?.Owner!=0)return No("Die Haustür muss auf dein Land führen.");  // ↳ Der Laufpunkt vor der Tür gehört ebenfalls zum Hof.
        if(!Level(proposed))return No("Erst die Baufläche im Geländemenü einebnen.");  // ↳ Wie bei allen Gebäuden.
        var rest=S.Sites.Where(x=>x.Id!=proposed.Id).ToArray();  // ↳ Ein Umbau ersetzt das bisherige Haus.
        var conflict=rest.FirstOrDefault(proposed.Intersects);  // ↳ Beete, Wege und Bauten bleiben außerhalb der Wohnfläche.
        if(conflict!=null)return No($"Überschneidung mit {conflict.Spec.Name}. Verschiebe den Grundriss.");  // ↳ Benennt das Hindernis.
        if(rest.Any(proposed.BlocksEntrance))return No("Eingang freihalten. Das Haus steht vor einem Zugang.");  // ↳ Kein fremder Laufpunkt in der Wohnfläche.
        if(rest.Any(x=>x.BlocksEntrance(proposed)))return No("Vor der Haustür steht etwas. Setze die Tür an eine freie Stelle.");  // ↳ Der Laufpunkt vor der Haustür bleibt frei.
        var fresh=proposed.House!.Blocked.Where(c=>OwnHouse?.House?.Blocked.Contains(c)!=true).ToHashSet();  // ↳ Zellen, auf die ein Möbel neu gestellt wird.
        if(S.People.Any(a=>fresh.Contains(a.At)||a.Next is Cell next&&fresh.Contains(next))||CrewCells().Any(fresh.Contains))return No("Dort steht gerade jemand. Warte, bis der Platz frei ist.");  // ↳ Niemand wird zugestellt.
        var all=rest.Append(proposed).ToList();var map=MapFor(all);  // ↳ Wegnetz mit den neuen Wänden und Möbeln.
        if(!Accessible(map,all))return No("Der Bau versperrt einen Zugang oder laufenden Weg oder schließt jemanden ein.");  // ↳ Niemand wird eingeschlossen (BP-014.03).
        if(S.Staff?.Crew.Any(w=>w.OnDuty&&w.Body.Next is Cell step&&!map.Edge(w.Body.At,step))==true)return No("Jemand geht gerade durch die neue Wand. Warte einen Schritt.");  // ↳ Auch Angestellte beenden ihren begonnenen Schritt ohne Wand dazwischen.
        return Yes(proposed.Spec.Name);  // ↳ Lage und Zugang passen.
    }  // ↳ Ende von SurveyHouse

    public HomeQuote QuoteHome(HousePlan draft){  // ↳ Vorschau des Hausbaus mit Kosten und Sperrgrund.
        var old=OwnHouse;var plan=draft.Tidied();  // ↳ Böden außerhalb der Räume werden nicht gebaut.
        var bill=plan.Bill(old?.House);  // ↳ Nur Geändertes kostet.
        HomeQuote Closed(string why)=>new(F.Day,Revision,F.Money,old?.Id??0,bill,why);  // ↳ Kostenvoranschlag mit Sperrgrund.
        if(old!=null&&plan.Same(old.House!))return Closed("Der Entwurf entspricht dem gebauten Haus.");  // ↳ Nichts zu bauen.
        if(old!=null&&plan.WallKeys.Count==0)return Closed("Zum Abreißen das Haus anklicken und Abbauen wählen.");  // ↳ Der Abriss des ganzen Hauses läuft über das Hausfenster.
        if(plan.Problem!="")return Closed(plan.Problem);  // ↳ Offene Umrisse und Räume ohne Tür bleiben Entwurf.
        if(Busy)return Closed("Schließe zuerst die laufenden Arbeiten ab.");  // ↳ Wie bei jedem Bauauftrag.
        if(DwellingBlock(plan) is {} dwelling)return Closed(dwelling);  // ↳ Wer im Eigenheim wohnt, behält ein erreichbares Bett (BP-021.41).
        var site=new Site(old?.Id??F.Next,HouseKind,plan.Anchor,0,0){House=plan};  // ↳ Das künftige Haus mit bisheriger oder neuer Nummer.
        var check=SurveyHouse(site);if(!check.Ok)return Closed(check.Message);  // ↳ Lage, Land, Gelände und Zugang.
        if(F.Money<bill.Net)return Closed($"Es fehlen {Euro.Show(bill.Net-F.Money)}.");  // ↳ Nennt den fehlenden Betrag, der Rückkauf verkaufter Möbel zählt mit.
        if(!Euro.Valid(F.Log.Cost+bill.Total))return Closed("Der heutige Buchungsrahmen ist ausgeschöpft.");  // ↳ Wie bei anderen Bauaufträgen.
        if(!Euro.Valid(F.Money+bill.Refund)||!Euro.Valid(F.Log.Gain+bill.Refund))return Closed("Die Kasse ist voll.");  // ↳ Wie beim Bauteilverkauf.
        return new(F.Day,Revision,F.Money,site.Id,bill,"");  // ↳ Baubereiter Kostenvoranschlag.
    }  // ↳ Ende von QuoteHome

    public Result BuildHome(HousePlan draft,HomeQuote quote){  // ↳ Baut oder ändert das Eigenheim nach bestätigtem Kostenvoranschlag.
        var fresh=QuoteHome(draft);  // ↳ Prüft alles erneut.
        if(!fresh.Ok)return No(fresh.Reason);  // ↳ Inzwischen gesperrte Entwürfe bauen nichts.
        if(quote!=fresh)return No("Der Kostenvoranschlag ist nicht mehr aktuell. Prüfe den Entwurf erneut.");  // ↳ Ein alter Voranschlag bucht nie einen anderen Betrag (Schutz vor Preismanipulation).
        var old=OwnHouse;var plan=draft.Tidied();  // ↳ Bisheriges Haus und bereinigter Entwurf.
        var obj=new Site(fresh.Site,HouseKind,plan.Anchor,0,0){House=plan};  // ↳ Neues Bauobjekt mit gleicher Nummer beim Umbau.
        if(old?.House is {} before&&fresh.Refund>0){  // ↳ Zuerst der Rückkauf, damit er Neues mitbezahlen kann (BP-021.37).
            DisposeShare(old.Id,"ausstattung",FurnitureAsset,plan.SoldFrom(before).Sum(i=>i.Kind.Price),before.AllItems.Sum(i=>i.Kind.Price));  // ↳ Verkaufte Stücke verlassen die Anlage anteilig nach Katalogpreis.
            Game.BookMoney(FurnitureSale,fresh.Refund);  // ↳ Halber Katalogpreis über die gemeinsame Buchungsstelle.
        }  // ↳ Ende des Rückkaufs.
        Pay(ConstructionAccount,fresh.Cost-fresh.Bill.PieceCost,HouseKind,site:obj.Id);  // ↳ Wände, Öffnungen und Beläge in den Hofausbau und ins Anlagenbuch des Hauses.
        Pay(ConstructionAccount,fresh.Bill.PieceCost,FurnitureItem,site:obj.Id);  // ↳ Möbel ebenfalls in den Hofausbau, im Anlagenbuch als eigene Einrichtung des Hauses.
        if(old!=null)S.Sites.Remove(old);else F.Next++;  // ↳ Ein Umbau ersetzt das Haus, ein Neubau erhält eine neue Nummer.
        Install(obj,old);  // ↳ Behält den Bautag des ersten Baus und baut das Wegnetz neu.
        string cost=(fresh.Cost>0?$"   ·   −{Euro.Show(fresh.Cost)}":"")+(fresh.Refund>0?$"   ·   +{Euro.Show(fresh.Refund)} Rückkauf":"");  // ↳ Reiner Abriss kostet nichts, verkaufte Möbel bringen etwas zurück.
        if(old!=null&&!fresh.Bill.Shell)return Yes($"Eingerichtet   ·   {Furnished(plan.Furniture.Count)}{cost}");  // ↳ Nur die Einrichtung hat sich geändert.
        return Yes(old==null?$"Eigenheim gebaut   ·   {Rooms(plan.RoomCount)}{cost}":$"Umbau fertig   ·   {Rooms(plan.RoomCount)}{cost}");  // ↳ Bestätigung im Statusbereich.
    }  // ↳ Ende von BuildHome
    static string Furnished(int n)=>n==1?"1 Stück im Haus":$"{n} Stücke im Haus";  // ↳ Einzahl und Mehrzahl.

    // Abbau des ganzen Eigenheims: Alle Möbel, aufgestellt und eingelagert, gehen zum halben Katalogpreis an den Möbelhandel zurück.
    // Die Anlagenkarten von Haus und Einrichtung gehen beim nächsten Tagesabschluss ab, weil das Haus nicht mehr steht.
    public static decimal HomeResale(Site? home)=>home?.House?.AllItems.Sum(i=>FurnitureCatalog.Resale(i.Kind))??0;  // ↳ Rückkauf beim Abbau, 0 ohne Möbel.
    string? HomeBlock(Site home){  // ↳ Sperrgrund für den Abbau des Eigenheims oder null.
        if(DwellingBlock(null) is {} dwelling)return dwelling;  // ↳ Erst ins Landhaus ziehen, dann abbauen (BP-021.41).
        decimal resale=HomeResale(home);  // ↳ Was der Abbau für die Möbel bringt.
        return resale>0&&(!Euro.Valid(F.Money+resale)||!Euro.Valid(F.Log.Gain+resale))?"Die Kasse ist voll.":null;  // ↳ Wie beim Bauteilverkauf.
    }  // ↳ Ende von HomeBlock

    // „Hingehen“ zu einem aufgestellten Stück: Die Figur geht zum ersten erreichbaren Platz an der Bedienseite (BP-021.28).
    public Result VisitPiece(int id){  // ↳ Gewöhnlicher Gehauftrag zum richtigen Stück, auch bei gleichen Stücken.
        if(OwnHouse?.House?.Item(id) is not {} item)return No("Dieses Stück steht noch nicht im Haus. Übernimm zuerst die Einrichtung.");  // ↳ Nur gebaute Einrichtung.
        if(item.Kind.Access==FurnitureAccess.None)return No(item.Label+" wird nicht von einem Platz aus benutzt.");  // ↳ Bilder, Teppiche und Leuchten.
        if(OwnHouse!.House!.UseSpot(item) is not {} spot)return No(item.Label+" ist nicht erreichbar. Drehe das Stück oder stelle den Platz davor frei.");  // ↳ Zur Wand gedreht oder zugestellt.
        if(item.Level>0)return No($"{item.Label} steht {HouseCatalog.InStorey(item.Level)}. Hinauf geht es für eine Tätigkeit im Haus, etwa Schlafen, Lesen oder Baden.");  // ↳ Oben ist die Hofperson nur während einer Tätigkeit, der Weg endet sonst am Antritt (BP-021.31).
        return Order("walk",spot);  // ↳ Derselbe Weg wie ein Klick in den Raum.
    }  // ↳ Ende von VisitPiece
    static string Rooms(int n)=>n==1?"1 Raum":$"{n} Räume";  // ↳ Einzahl und Mehrzahl.
}  // ↳ Ende von Valley
