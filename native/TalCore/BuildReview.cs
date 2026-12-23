namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

public sealed record BuildSupply(string Key,int Need,int Local,int Delivery,int Home,int Buy,int Shelf,decimal Cost);  // ↳ Trennt den Materialbedarf nach Bauplatz, bezahlter Lieferung, Hof und offenem Einkauf.
public sealed record StageSupply(string Key,int Need,int Local,int Delivery,int Home,int Buy);  // ↳ Je Teil nur die für dieses Feld verfügbaren Stücke zeigen.
public sealed record BuildStage(string Name,int Field,bool Mounted,double Minutes,StageSupply[] Parts);  // ↳ Arbeitsgang und Feld bleiben auch nach dem Einbau sichtbar.
public sealed record BuildReview(ConstructionQuote Plan,BuildSupply[] Supply,double NextMinutes,double Minutes,decimal Cost,string Advice){  // ↳ Die bestehende Gesamtvorschau um den Ablauf ergänzen.
    public BuildStage[] Stages{get;init;}=[];  // ↳ Nur die Gesamtansicht benötigt alle Felder.
}  // ↳ Ende der Bauvorschau.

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
            rows.FirstOrDefault(p=>p.Buy>p.Shelf) is {} scarce?$"Im Markt {Bloom.Measures.Lack(scarce.Buy-scarce.Shelf,RangeGoods[scarce.Key].Name)}. Prüfe den nächsten Schritt.":  // ↳ Zeigt welche Packung am Regal fehlt, eine mit „fehlt“.
            due>F.Money?$"Zum Einkauf fehlen {Bloom.Euro.Show(due-F.Money)}. Prüfe den nächsten Schritt oder verkaufe Ernte.":  // ↳ Nennt die Deckungslücke einschließlich einer noch offenen Baugebühr.
            site.Kind!="yard"?(q.Fee>0?"Wähle einen freien Platz. Eigenbau steckt ihn gegen die Baugebühr ab. Der Auftrag baut sofort.":  // ↳ Weitere Gewächshäuser und Schuppen kosten schon beim Abstecken.
                "Wähle einen freien Platz. Eigenbau steckt ihn kostenlos ab. Der Auftrag baut sofort."):  // ↳ Erklärt den Unterschied zwischen Planung und Direktkauf.
            rows.Any(row=>row.Delivery>0)?"Hole zuerst die bezahlte Ware ab.":  // ↳ Verhindert einen Rat zum erneuten Kauf bezahlter Ware.
            rows.Any(row=>row.Home>0)?"Mit Vom Hof bringst du vorhandene Teile zum Bauplatz.":  // ↳ Verweist auf den Transport für vorhandene Baustoffe.
            "Öffne Material prüfen und lege deine Rücklage für den Einkauf fest.";  // ↳ Leitet zur vorhandenen Bestellung mit Budgetgrenze weiter.
        var review=new BuildReview(q,rows,Minutes(q.Step),Enumerable.Range(q.Step,q.Total-q.Step).Sum(Minutes),cost,advice);  // ↳ Der Preis gilt für den gemeinsam kalkulierten Einkauf.
        if(nextOnly)return review;  // ↳ Für den Einzelbedarf keine weiteren Teile beanspruchen.
        var left=rows.ToDictionary(p=>p.Key);  // ↳ Nur eine Arbeitskopie der noch offenen Mengen verteilen.
        var recipes=Buildings[site.Outline].Steps;  // ↳ Dieselbe Reihenfolge wie bei der tatsächlichen Montage.
        var stages=new BuildStage[q.Total];  // ↳ Jedes Feld kommt in jeder Bauphase genau einmal an die Reihe.
        for(int n=0;n<q.Total;n++){  // ↳ Die fertigen Schritte bleiben zum Nachlesen erhalten.
            var step=recipes[n/site.Modules];  // ↳ Erst alle Fundamente, dann die weiteren Gewerke.
            bool done=n<q.Step;  // ↳ Verbaute Teile sind bereits aus dem Restbedarf entfernt.
            var parts=new List<StageSupply>();  // ↳ Keine Zuordnung gegen die echten Bestände buchen.
            foreach(var (key,need) in step.Parts){  // ↳ Gleiche Teile in späteren Feldern nicht doppelt zählen.
                if(done){parts.Add(new(key,need,0,0,0,0));continue;}  // ↳ Schon montierte Mengen benötigen keinen weiteren Vorrat.
                var row=left[key];  // ↳ Die bisher noch nicht verplanten Stücke holen.
                int local=Math.Min(need,row.Local);  // ↳ Vorrang hat der Bauplatz.
                int delivery=Math.Min(need-local,row.Delivery);  // ↳ Bezahlte und unterwegs befindliche Ware vor dem Hoflager zählen.
                int home=Math.Min(need-local-delivery,row.Home);  // ↳ Frei verfügbare Hofware für diesen Schritt vorsehen.
                int buy=need-local-delivery-home;  // ↳ Nur die verbleibende Lücke muss eingekauft werden.
                parts.Add(new(key,need,local,delivery,home,buy));  // ↳ Die Aufteilung für das ausgewählte Feld festhalten.
                left[key]=row with{Local=row.Local-local,Delivery=row.Delivery-delivery,Home=row.Home-home,Buy=row.Buy-buy};  // ↳ Spätere Felder sehen nur die Restmenge.
            }  // ↳ Ende der Materialaufteilung.
            stages[n]=new(step.Name,n%site.Modules+1,done,done?0:Minutes(n),parts.ToArray());  // ↳ Beim laufenden Schritt die schon geleistete Zeit abziehen.
        }  // ↳ Ende der Montagefolge.
        return review with{Stages=stages};  // ↳ Nur die Vorschau ergänzen, keine Bestände reservieren.
    }  // ↳ Ende von Minutes
}  // ↳ Ende von Minutes
