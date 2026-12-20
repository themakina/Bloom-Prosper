namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

public sealed record BuildSupply(string Key,int Need,int Local,int Delivery,int Home,int Buy,int Shelf,decimal Cost);  // ↳ Trennt den Materialbedarf nach Bauplatz, bezahlter Lieferung, Hof und offenem Einkauf.
public sealed record BuildReview(ConstructionQuote Plan,BuildSupply[] Supply,double NextMinutes,double Minutes,decimal Cost,string Advice);  // ↳ Fasst Baufortschritt, Montagezeit, offenen Einkauf und den nächsten Schritt zusammen.

public sealed partial class Valley  // ↳ Ergänzt BuildReview um public sealed partial class Valley
{  // ↳ Beginn von BuildReview
    // Der Vergleich beobachtet genau einen Entwurf. Er bucht weder Material noch Geld.
    public BuildReview ReviewBuild(Site site,bool nextOnly=false){  // ↳ Vergleicht Material und Montagezeit für einen Vorschlag oder die aktuelle Baustelle.
        var q=ConstructionPlan(site);  // ↳ Nutzt dieselben verbauten und bereitliegenden Teile wie der Montageauftrag.
        var rows=q.Parts.Where(p=>nextOnly?p.Next>0:p.Need>p.Installed).Select(p=>{  // ↳ Zeigt nur im gewählten Umfang noch benötigte Baustoffe.
            int need=nextOnly?p.Next:p.Need-p.Installed;  // ↳ Bereits montierte Teile gehören nicht zum Restbedarf.
            int local=Math.Min(need,p.Staged);  // ↳ Zählt bei Teilansicht höchstens den Bedarf des nächsten Arbeitsgangs.
            int delivery=Math.Min(need-local,p.Held+p.OnRoute+p.Purchased);  // ↳ Bezahlte Lieferungen können den fehlenden Anteil decken.
            int buy=NeededPacks(p,nextOnly);  // ↳ Übernimmt die Fehlmenge direkt aus der Einkaufsplanung.
            return new BuildSupply(p.Key,need,local,delivery,need-local-delivery-buy,buy,OnShelf(p.Key),ShelfPrice(p.Key,buy));  // ↳ Der verbleibende Anteil kommt aus dem freien Hoflager.
        }).ToArray();  // ↳ Hält den Vergleich über die gesamte geöffnete Hilfe stabil.
        var yard=site.Kind=="yard"?site:site with{Kind="yard",BuildAs=site.Kind};  // ↳ Ermittelt die Arbeitsgänge des Grundrisses ohne eine Baustelle zu speichern.
        double Minutes(int index){  // ↳ Rechnet jeden echten Montageauftrag in Spielminuten um.
            var task=PartTask(yard,index,false);  // ↳ Wählt die zum Modul gehörende Bauphase.
            double done=q.Id>0&&task==Player.Jobs.FirstOrDefault()?Player.Work:0;  // ↳ Zieht die bereits geleistete Arbeit nur beim laufenden Schritt dieser Baustelle ab.
            return Math.Max(0,Length(task)-done)*ClockRate/Rate(Player,task);  // ↳ Bezieht die aktuelle Arbeitsgeschwindigkeit ein und behandelt den Weg getrennt.
        }  // ↳ Ende von Minutes
        decimal cost=rows.Sum(row=>row.Cost);  // ↳ Addiert nur den heutigen Wert der noch zu kaufenden Packungen.
        decimal due=cost+(site.Kind=="yard"?0:q.Fee);  // ↳ Vor dem Abstecken kommt eine Baugebühr zum Einkauf hinzu, danach ist sie bezahlt.
        string advice=Player.Jobs.Any(j=>q.Id>0&&j.Id==q.Id&&AssemblyJob(j.Tool))?"Die Arbeit läuft. Prüfe den Bedarf erneut, wenn die Figur fertig ist.":  // ↳ Vermeidet eine zweite Aufforderung zum Montieren.
            site.Kind=="yard"&&PendingPurchase?.Yard==q.Id?"Schließe die Lieferung an diese Baustelle ab.":  // ↳ Bis zum Entladen sperrt die Lieferung die Montage.
            site.Kind=="yard"&&q.Block==""?"Der nächste Schritt ist bereit. Wähle Montieren auf der Baustelle.":  // ↳ Verweist bei vollständig bereitgelegten Teilen auf die ausführbare Aktion.
            rows.FirstOrDefault(p=>p.Buy>p.Shelf) is {} scarce?$"Im Markt fehlen {scarce.Buy-scarce.Shelf} × {RangeGoods[scarce.Key].Name}. Prüfe den nächsten Schritt.":  // ↳ Zeigt welche Packung am Regal fehlt.
            due>F.Money?$"Zum Einkauf fehlen {Bloom.Euro.Show(due-F.Money)}. Prüfe den nächsten Schritt oder verkaufe Ernte.":  // ↳ Nennt die Deckungslücke einschließlich einer noch offenen Baugebühr.
            site.Kind!="yard"?(q.Fee>0?"Wähle einen freien Platz. Eigenbau steckt ihn gegen die Baugebühr ab. Der Auftrag baut sofort.":  // ↳ Weitere Gewächshäuser und Schuppen kosten schon beim Abstecken.
                "Wähle einen freien Platz. Eigenbau steckt ihn kostenlos ab. Der Auftrag baut sofort."):  // ↳ Erklärt den Unterschied zwischen Planung und Direktkauf.
            rows.Any(row=>row.Delivery>0)?"Hole zuerst die bezahlte Ware ab.":  // ↳ Verhindert einen Rat zum erneuten Kauf bezahlter Ware.
            rows.Any(row=>row.Home>0)?"Mit Vom Hof bringst du vorhandene Teile zum Bauplatz.":  // ↳ Verweist auf den Transport für vorhandene Baustoffe.
            "Öffne Material prüfen und lege deine Rücklage für den Einkauf fest.";  // ↳ Leitet zur vorhandenen Bestellung mit Budgetgrenze weiter.
        return new(q,rows,Minutes(q.Step),Enumerable.Range(q.Step,q.Total-q.Step).Sum(Minutes),cost,advice);  // ↳ Zeigt die Zeit bis zur nächsten Veränderung und bis zur Fertigstellung.
    }  // ↳ Ende von Minutes
}  // ↳ Ende von Minutes
