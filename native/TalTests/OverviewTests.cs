using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

// Betriebsübersicht (BP-106.02): jede Zeile stammt aus der Rechnung ihres Bereichs, die Übersicht
// verändert nichts, und ein geladener Hof zeigt dieselben Zeilen.
static class OverviewTests  // ↳ Definiert die Klasse OverviewTests
{  // ↳ Beginn von OverviewTests
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Betriebsübersicht · "+detail);}  // ↳ Definiert die Aktion Check

    static void Same(Valley v,string when,bool reload=true){  // ↳ Definiert die Aktion Same
        var lines=v.Overview();  // ↳ Initialisiert lines mit v.Overview()
        Check(lines.Select(l=>l.Key).SequenceEqual(new[]{"cash","water","plants","staff","tasks","freight","store","harvest","weather"}),"Zeilen "+when);  // ↳ Prüft lines.Select(l=>l.Key)…
        Check(lines.All(l=>l.Level is >=0 and <=3&&l.Title!=""&&l.Value!=""&&l.Cause!=""&&v.OverviewTarget(l.Target)),"Stufe oder Ziel "+when);  // ↳ Prüft lines.All(l=>l.Level is >=0 and…
        var by=lines.ToDictionary(l=>l.Key);  // ↳ Initialisiert by mit lines.ToDictionary(l=>l.Key)
        Check(by["cash"].Value==Euro.Show(v.F.Money)&&(by["cash"].Level==3)==(v.Forecast().Short!=null),"Kasse "+when);  // ↳ Prüft by["cash"].Value==Euro.Show(v.F…
        var (need,supply)=v.WaterBalance;  // ↳ Setzt var (need,supply) auf v.WaterBalance
        Check((by["water"].Level>0)==(need>supply),"Wasser "+when);  // ↳ Prüft (by["water"].Level>0)==…
        // Lager: Belegung und, aus der Kassenprognose, was heute Nacht verdirbt. Verderb macht die Zeile mindestens beachtenswert.
        int spoil=v.Forecast().Days[0].Expiring,share=v.Capacity>0?v.Stock*100/v.Capacity:100;  // ↳ Legt spoil, share vom Typ int an
        Check(by["store"].Value==$"{v.Stock} von {v.Capacity} Plätzen belegt"&&by["store"].Level==Math.Max(share>=90?2:share>=75?1:0,spoil>0?1:0)&&  // ↳ Prüft by["store"].Value==$"{v.Stock}…
            (spoil>0)==by["store"].Cause.StartsWith($"{spoil} Stück {Measures.Verb(spoil,"verdirbt","verderben")} heute Nacht.",StringComparison.Ordinal),$"Lager {when}: {by["store"].Level} · {by["store"].Cause}");  // ↳ Verderb nur mit Ursache, ein Stück mit „verdirbt“.
        // Aufträge getrennt nach in Arbeit, wartend und blockiert, aus derselben Liste wie im Fenster Personal.
        var open=v.OpenStaffTasks();  // ↳ Initialisiert open mit v.OpenStaffTasks()
        int running=open.Count(t=>t.Holder!=""),blocked=open.Count(t=>t.Holder==""&&!t.Wanted),waiting=open.Count(t=>t.Holder==""&&t.Wanted);  // ↳ Legt running, blocked, waiting vom Typ int an
        var tasks=by["tasks"];  // ↳ Initialisiert tasks mit by["tasks"]
        var next=open.FirstOrDefault(t=>t.Holder==""&&!t.Wanted)??open.FirstOrDefault(t=>t.Holder=="");  // ↳ Initialisiert next mit open.FirstOrDefault… oder ersatzweise open.FirstOrDefault…
        Check(tasks.Value==(open.Count==0?"keine offen":$"{running} in Arbeit, {waiting} {Measures.Verb(waiting,"wartet","warten")}, {blocked} blockiert")&&tasks.Level==(blocked>0?1:0)&&  // ↳ Zählt wie das Fenster Personal, ein wartender Auftrag mit „wartet“.
            tasks.Site==(next?.Site??0),$"Aufträge {when}: {tasks.Value} · {tasks.Site}");  // ↳ Verknüpft die Teilausdrücke mit ==
        var crew=v.S.Staff?.Crew.Where(w=>!w.Left).ToList()??[];  // ↳ Initialisiert crew mit v.S.Staff?.Crew… oder ersatzweise []
        int duty=crew.Count(w=>w.OnDuty),busy=crew.Count(w=>w.OnDuty&&w.Body.Jobs.Count>0);  // ↳ Legt duty, busy vom Typ int an
        int away=crew.Count(w=>v.Absent(w,v.F.Day));  // ↳ Initialisiert away mit crew.Count(w=>v.Absent(w,v.F.Day))
        Check(by["staff"].Value==(crew.Count==0?"niemand angestellt":$"{duty} im Dienst, davon {busy} beschäftigt, {away} abwesend")&&busy<=duty,  // ↳ Prüft by["staff"].Value==(crew.Count=…
            $"Personal {when}: {by["staff"].Value}");  // ↳ Übergibt $"Personal {when}: {by["staff"].Value}"
        // Die Zeile nennt eine Person genau dann, wenn jemand fehlt oder im Dienst ohne Arbeit ist, während Aufträge warten.
        string who=by["staff"].Person;  // ↳ Initialisiert who mit by["staff"].Person
        Check((who!="")==(away>0||duty>busy&&waiting>0)&&(who==""||crew.Any(w=>w.Key==who&&(v.Absent(w,v.F.Day)||w.OnDuty&&w.Body.Jobs.Count==0))),  // ↳ Prüft (who!="")==(away>0||duty>busy&&w…
            $"Person der Zeile Personal {when}: {who}");  // ↳ Übergibt $"Person der Zeile Personal {when}: {who}"
        // Ein kritisches Beet nennt seinen Ort, ein ruhiger Garten keinen.
        var plants=by["plants"];  // ↳ Initialisiert plants mit by["plants"]
        Check((plants.Site!=0)==(plants.Level>0)&&(plants.Site==0||v.F.Find(plants.Site) is {Crop.Length:>0}),$"Ort der kritischen Pflanzen {when}");  // ↳ Prüft (plants.Site!=0)==(plants…
        Check(FreightLine(v,by["freight"]),$"Lieferungen {when}: {by["freight"].Level} · {by["freight"].Value} · {by["freight"].Cause}");  // ↳ Prüft FreightLine(v,by["freight"])
        Check(HarvestLine(v,by["harvest"]),"Ernte "+when);  // ↳ Prüft HarvestLine(v,by["harvest"])
        Check(by["weather"].Target=="chain:"+v.LeadingChain,"Wetter "+when);  // ↳ Prüft by["weather"].Target=="chain:"+v…
        // Nur lesen: der Spielstand ist danach bytegleich.
        v.FlushNotes();  // ↳ Ruft v.FlushNotes auf
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        v.Overview();v.FlushNotes();  // ↳ Ruft v.Overview auf
        Check(before.SequenceEqual(ValleyStore.Encode(v)),"Übersicht verändert den Hof "+when);  // ↳ Prüft before.SequenceEqual(ValleyStore…
        // Ein geladener Hof zeigt dieselben Zeilen.
        var again=ValleyStore.Decode(before).Overview();  // ↳ Initialisiert again mit ValleyStore.Decode(before).Overview()
        // Hält eine Probe Beete von Hand trocken, rechnet das Laden die Bodenfeuchte aus dem Feld neu. Dann bleibt nur
        // die Zeile des Personals zu vergleichen.
        if(!reload){Check(again.Single(l=>l.Key=="staff")==by["staff"],"Personal nach dem Laden anders "+when);return;}  // ↳ Führt den Zweig aus, wenn !reload
        Check(again.SequenceEqual(lines),"Nach dem Laden anders "+when+": "+string.Join(" | ",lines.Zip(again).Where(p=>p.First!=p.Second).Select(p=>p.First.Key+": "+p.First.Value+" -> "+p.Second.Value)));  // ↳ Prüft again.SequenceEqual(lines)
    }  // ↳ Ende von Same

    // Die Zeile der erwarteten Ernten folgt der Rechnung der Seite Ursachen (auch in CauseTests geprüft).
    // Reift noch nichts, nennt sie das wachsende Beet mit den wenigsten fehlenden Wachstumsnächten.
    internal static bool HarvestLine(Valley v,OverviewLine line){  // ↳ Definiert HarvestLine mit Rückgabetyp bool
        var crops=v.CropCauses();  // ↳ Initialisiert crops mit v.CropCauses()
        int ready=v.F.Tiles.Count(t=>t.Ready),units=crops.Sum(c=>c.Units),losing=crops.Count(c=>c.Losing);  // ↳ Legt ready, units, losing vom Typ int an
        var first=v.F.Tiles.Where(t=>t.Crop!=""&&!t.Ready).OrderBy(t=>t.Definition.Days-t.Age).ThenBy(t=>t.Id).FirstOrDefault();  // ↳ Initialisiert first mit den ersten Treffer oder den Standardwert aus v.F.Tiles.Where(t=>t…
        int nights=first==null?0:first.Definition.Days-first.Age;  // ↳ Initialisiert nights mit je nach first==null entweder 0 oder first.Definition…
        return line.Value==(crops.Count==0?"kein Beet bepflanzt":ready>0?$"{ready} {(ready==1?"Beet":"Beete")} erntereif, {units} Stück erwartet":  // ↳ Liefert line.Value==(crops.Count==0?"kein Beet…
                $"{units} Stück aus {(crops.Count==1?"einem Beet":$"{crops.Count} Beeten")}, reif frühestens in {(nights==1?"einer Nacht":$"{nights} Nächten")}")&&  // ↳ Vervollständigt den Rückgabewert von HarvestLine
            line.Level==(losing>0?1:0)&&line.Cause.EndsWith(losing>0?$" {losing} von {crops.Count} Beeten verlieren Güte oder Ertrag.":".",StringComparison.Ordinal)&&  // ↳ Verknüpft die Teilausdrücke mit ==
            line.Cause.StartsWith(ready>0?"Reife Ware wartet auf die Ernte.":first!=null?$"Zuerst reif: {first.Definition.Name}.":"Noch wächst nichts.",StringComparison.Ordinal)&&  // ↳ Ruft line.Cause.StartsWith auf
            line.Target==(ready>0||crops.Count==0?"harvest":"causes")&&  // ↳ Verknüpft die Teilausdrücke mit ==
            line.Site==(ready>0?v.F.Tiles.First(t=>t.Ready).Id:crops.FirstOrDefault(c=>c.Losing)?.Bed??first?.Id??0)&&  // ↳ Verknüpft die Teilausdrücke mit ==
            (first==null||nights is >=1&&nights<=first.Definition.Days);  // ↳ Vervollständigt den Rückgabewert von HarvestLine
    }  // ↳ Ende von HarvestLine

    // Die Übersicht übernimmt die erste Vertragslücke aus derselben Wochenfolge wie das Vertragsfenster.
    internal static bool FreightLine(Valley v,OverviewLine line){  // ↳ Kontrolliert die Verknüpfung zwischen Übersicht, Fristen und Lieferplan.
        var road=v.OnTheRoad;  // ↳ Unterscheidet laufende Bestellungen von Abholterminen.
        var arrivals=v.Arrivals().ToArray();  // ↳ Tatsächliche Wetter- und Liefertermine statt des ursprünglichen Fälligkeitsdatums.
        string transit=road.Count==0?"keine unterwegs":$"{road.Count} unterwegs, nächste an Tag {arrivals.Min(x=>x.Day)}";  // ↳ Die früheste Bestellung muss auch bei einer Vertragswarnung zu sehen sein.
        var weeks=v.RemainingDealWeeks();  // ↳ Vergleicht die Anzeige mit dem öffentlichen Wochenplan.
        var risk=weeks.FirstOrDefault(w=>w.Stock+w.Growing<w.Required)??weeks.FirstOrDefault(w=>w.Stock<w.Required);  // ↳ Ermittelt die erste gefährdete Zeile unabhängig vom ausgegebenen Saldo.
        if(risk==null)return line.Target=="freight"&&line.Level==(v.ShortageOn(v.F.Day)!=null||arrivals.Any(x=>x.Day>x.Load.Due)?1:0)&&  // ↳ Ohne Warnung bleibt der bisherige Lieferplan erreichbar.
            line.Value==transit+(v.Deal!=null?$", Vertragslieferung an Tag {v.Deal.Next}":"")&&line.Cause.EndsWith('.');  // ↳ Bezieht die nächste gedeckte Vertragslieferung ein.
        return line.Value.StartsWith(transit,StringComparison.Ordinal)&&line.Value.Contains($"{(v.Deal!.Schedule.Weekly?"Woche":"Termin")} {risk.Week}, Tag {risk.Day}")&&line.Target=="deal"&&  // ↳ Prüft die Zuordnung zum richtigen Abholabend.
            line.Level==(risk.Balance<0&&risk.Day<=v.F.Day+Valley.DealLead?2:1)&&line.Cause.Contains($"{risk.Required}")&&  // ↳ Nur eine bald fällige ungedeckte Menge ist wichtig.
            (risk.Balance<0?line.Cause.Contains($"{-risk.Balance} von {risk.Required} fehlen"):line.Cause.Contains("einlagern"));  // ↳ Meldet die fehlende Menge oder die nötige Ernte.
    }  // ↳ Ende der Lieferzeile.

    static string SupplyContract(){  // ↳ Definiert SupplyContract mit Rückgabetyp string
        const string k="tomato";  // ↳ Initialisiert k mit "tomato"
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Initialisiert v mit Valley.Create(263)
        var none=v.Overview().Single(l=>l.Key=="freight");  // ↳ Initialisiert none mit den eindeutigen Treffer aus v.Overview()
        Check(!none.Value.Contains("Vertrag",StringComparison.Ordinal)&&none.Target=="freight","Ohne Vertrag: "+none.Value);  // ↳ Prüft !none.Value.Contains("Vertrag"…
        var q=v.DealQuote(k);  // ↳ Initialisiert q mit v.DealQuote(k)
        Check(v.SignDeal(q).Ok&&v.Deal!.Next-v.F.Day==Valley.DealLead&&v.DealStock(k,q.Grade)==0,"Vertrag ohne Ware im Haus");  // ↳ Prüft „Vertrag ohne Ware im Haus“
        var d=v.Deal??throw new InvalidOperationException("Liefervertrag nach Abschluss nicht vorhanden");  // ↳ Verlangt den eben abgeschlossenen Vertrag für die Lieferprobe.
        string good=Valley.Content.Goods[k].Name;  // ↳ Liest den im Lieferhinweis erwarteten Warennamen.
        var bare=v.Overview().Single(l=>l.Key=="freight");  // ↳ Initialisiert bare mit den eindeutigen Treffer aus v.Overview()
        Check(bare.Level==2&&bare.Target=="deal"&&bare.Value.Contains($"{good} · Woche 1, Tag {q.First}")&&  // ↳ Die dringende erste Lücke nennt Ware und Abholtag.
            bare.Cause.Contains($"{q.Units} von {q.Units} fehlen")&&bare.Cause.Contains(Euro.Show(q.Penalty)),"Erste Woche ohne Ware · "+bare.Cause);  // ↳ Preisrisiko und fehlende Stücke stimmen mit dem Vertrag überein.
        Same(v,"mit Vertrag ohne Ware");  // ↳ Ruft Same auf
        // Ein Tomatenbeet, reif vor dem Liefertag. Was es nicht trägt, liegt im Haus.
        Tile? bed=null;  // ↳ Initialisiert bed mit null
        for(int z=0;z<=12&&bed==null;z+=2)for(int x=-2;x<=12&&bed==null;x+=2){  // ↳ Wiederholt den Schritt, solange z<=12&&bed==null
            var c=new Cell(x,z);var r=v.Order("hoe",c);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
            if(!r.Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !r.Ok
            Work(v,r);  // ↳ Ruft Work auf
            if(v.F.Seeds.GetValueOrDefault(k)<1)Work(v,v.Buy(k,1));  // ↳ Ruft Work auf, falls v.F.Seeds.GetValueOrDefault(k)<1
            Work(v,v.Order("sow",c,k));  // ↳ Ruft Work auf
            bed=v.F.Find(v.At(c)!.Id);  // ↳ Setzt bed auf v.F.Find(v.At(c)!.Id)
        }  // ↳ Ende von Zählschleife
        Check(bed is {Crop:k}&&v.Deal==d&&d.Next>=v.F.Day,"Tomaten gesät");  // ↳ Prüft „Tomaten gesät“
        bed!.Age=bed.Definition.Days;  // ↳ Setzt bed!.Age auf bed.Definition.Days
        int ripe=v.DealGrowing(k,d.Grade,d.Next);  // ↳ Initialisiert ripe mit v.DealGrowing(k,d.Grade,d.Next)
        Check(ripe>0,"Reifes Beet in Vertragsgüte");  // ↳ Prüft „Reifes Beet in Vertragsgüte“
        void Store(int n){  // ↳ Definiert die lokale Funktion Store
            int most=Planting.For(Valley.Content.Goods[k],1).Yield+Valley.YieldRoom(k);  // ↳ Initialisiert most mit Planting.For(Valley.Content.Goods[k],1)…
            for(;n>0;n-=most){  // ↳ Wiederholt den Schritt, solange n>0
                v.F.Bag[k][d.Grade]+=Math.Min(most,n);  // ↳ Ergänzt v.F.Bag[k][d.Grade] um Math.Min(most,n)
                v.S.Lots.Add(new(v.F.Next++,k,d.Grade,Math.Min(most,n),v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));  // ↳ Ergänzt new(v.F.Next++,k,d.Grade,Math… in v.S.Lots
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Store
        if(d.Units>ripe)Store(d.Units-ripe);  // ↳ Ruft Store mit d.Units-ripe auf, falls d.Units>ripe
        int missing=d.Units-v.DealStock(k,d.Grade);  // ↳ Initialisiert missing mit d.Units-v.DealStock(k,d.Grade)
        var covered=v.Overview().Single(l=>l.Key=="freight");  // ↳ Initialisiert covered mit den eindeutigen Treffer aus v.Overview()
        Check(missing>0&&missing<=ripe&&covered.Level==1&&covered.Target=="deal"&&covered.Value.Contains("Woche 2,")&&  // ↳ Die erste Ernte deckt genau die erste Lieferung, der nächste Termin bleibt gefährdet.
            covered.Cause.Contains($"Ernte {ripe} erwartet")&&covered.Cause.Contains($"{d.Units} von {2*d.Units} fehlen"),"Ernte und spätere Lücke · "+covered.Cause);  // ↳ Zählt die voraussichtliche Ernte nicht zweimal.
        Same(v,"mit Vertrag und reifem Beet");  // ↳ Prüft die Anzeige auch nach dem Laden.
        Store(missing);  // ↳ Legt die erste Wochenmenge vollständig ins Haus.
        var ready=v.Overview().Single(l=>l.Key=="freight");  // ↳ Eine haltbare Lieferung sichert nicht die Folgewoche.
        Check(ready.Target=="deal"&&ready.Level==1&&ready.Value.Contains($"Woche 2, Tag {d.Next+Valley.DealEvery}")&&  // ↳ Der Sprung bleibt trotz gedeckter erster Woche beim Vertrag.
            ready.Cause.Contains($"{d.Units} von {2*d.Units} fehlen"),"Spätere Lücke trotz vollem ersten Termin · "+ready.Cause);  // ↳ Tomatenüberschüsse verderben vor der zweiten Abholung.
        Same(v,"mit Ware nur für Woche eins");  // ↳ Prüft die berechnete Folge nach dem Laden.
        var pantry=Valley.Create(263);  // ↳ Vergleicht lang haltbare Konfitüre mit den frischen Tomaten.
        var jam=pantry.DealQuote("jam");  // ↳ Nutzt die wirkliche Wochenmenge des Cafés.
        FarmFixtures.Stock(pantry,"jam",jam.Need);  // ↳ Deckt sämtliche Abholabende aus dem Haus.
        Check(pantry.SignDeal(pantry.DealQuote("jam")).Ok,"Vertrag mit haltbarem Lager");  // ↳ Verwendet die aktuelle Vorschau nach dem Einlagern.
        var safe=pantry.Overview().Single(l=>l.Key=="freight");  // ↳ Bei voller Abdeckung hat der Lieferplan wieder Vorrang.
        Check(safe.Target=="freight"&&safe.Level==0&&safe.Cause.Contains("alle offenen Abholungen"),"Vertrag vollständig gedeckt");  // ↳ Vermeidet eine Warnung ohne Lücke.
        Same(pantry,"mit vollständiger Deckung");  // ↳ Auch die ruhige Ansicht bleibt beim Laden erhalten.
        var last=Valley.Create(263);  // ↳ Verwendet einen eigenen Vertrag, dessen letzte Woche auf die Ernte angewiesen ist.
        last.F.Money=200;  // ↳ Hält den Hof nach den ersten drei Ausfällen zahlungsfähig.
        var offer=last.DealQuote(k);  // ↳ Liest den letzten Termin aus dem wirklichen Angebot.
        Check(last.SignDeal(offer).Ok,"Vertrag für die letzte Woche");  // ↳ Schließt den Vertrag ohne vorhandene Ware.
        for(int day=last.F.Day;day<offer.Last-Valley.DealLead;day++)Check(last.Finish().Ok,"Bis vor die letzte Woche");  // ↳ Rechnet alle vorherigen Abholungen ordentlich ab.
        last.F.Seeds[k]++;  // ↳ Stellt Saat für das letzte Vertragsbeet bereit.
        Work(last,last.Order("hoe",new(0,0)));  // ↳ Legt ein einzelnes Beet an.
        Work(last,last.Order("sow",new(0,0),k));  // ↳ Bereitet die erwartete Ernte vor.
        var plant=last.F.Tiles.Single();  // ↳ Verändert nur den Entwicklungsstand derselben Pflanze.
        plant.Age=plant.Definition.Days-Valley.DealLead;  // ↳ Die früheste Reife fällt genau auf den letzten Abholabend.
        int need=Math.Min(offer.Units,last.Game.HarvestUnits(plant));  // ↳ Begrenzt die erforderliche Ernte auf den tatsächlichen Bedarf.
        FarmFixtures.Stock(last,k,offer.Units-need);  // ↳ Schließt die Lücke nur zusammen mit der erwarteten Ernte.
        plant.Soil.SetMoisture(0);plant.Water=false;  // ↳ Ohne Wasser heute fehlt genau eine Wachstumsnacht.
        var harvest=last.Overview().Single(l=>l.Key=="freight");  // ↳ Eine Ernte bleibt bis zur Einlagerung ein Risiko.
        Check(harvest.Level==1&&harvest.Target=="deal"&&harvest.Cause.Contains($"Noch {need} der")&&harvest.Cause.Contains("einlagern"),"Ernte ist kein Lagerbestand · "+harvest.Cause);  // ↳ Erwartete Reife alleine garantiert keine Lieferung.
        Check(harvest.Cause.Contains($"Woche 4 braucht heute Wasser für {need} Stück"),"Nur die ungesicherte Erntemenge melden");  // ↳ Verwendet dieselbe Restmenge wie die Vertragsansicht.
        var full=ValleyStore.Decode(ValleyStore.Encode(last));  // ↳ Prüft die Kollision separat auf einem geladenen Hof.
        FarmFixtures.Stock(full,k,full.Capacity-full.Stock);  // ↳ Auch Ware für den Abend belegt bis zur Abholung Platz.
        var due=full.HarvestCalendar().Single();  // ↳ Der erste mögliche Erntetag ist der letzte Vertragstermin.
        Check(due.Day==offer.Last&&due.ContractDue==offer.Units&&due.FreeBefore==0&&due.MissingSpace==due.Units,"Vertragsabholung schafft vor dem Abend keinen Platz");  // ↳ Weder die fällige Menge noch früherer Ausfall verändert den Lagerbedarf.
        plant.Age--;  // ↳ Verzögert die früheste Reife um eine Wachstumsnacht.
        var late=last.Overview().Single(l=>l.Key=="freight");  // ↳ Der Abholtermin selbst bleibt fest.
        Check(late.Level==2&&late.Target=="deal"&&late.Cause.Contains($"{need} von {offer.Units} fehlen"),"Verspätete Ernte erhöht die Warnstufe · "+late.Cause);  // ↳ Prüft die konkrete Lücke nach der Wachstumspause.
        Check(last.HarvestCalendar().Single().ContractDue==0,"Spätere Reife fällt nicht mehr auf den Lieferabend");  // ↳ Vermeidet die Zuordnung einer überholten Abholung.
        Same(last,"mit verspäteter letzter Ernte");  // ↳ Das Lesen der Warnung löst keine weitere Vertragsstrafe aus.
        return "Vertrag mit echter Fehlmenge in Woche 2 trotz gedeckter erster Lieferung, bei vollständigem Vorrat ruhig";  // ↳ Bestätigt die Gegenprobe zur ersten sicheren Lieferung.
    }  // ↳ Ende der Vertragsprobe.

    // Drei Radieschen ohne Kühlung bis zu ihrem letzten Tag: Erst dann kündigt die Zeile Lager den Verderb an, genau
    // so viel, wie der Tagesabschluss bucht, und ist danach wieder ruhig. Die Übersicht ändert dabei nichts und zeigt nach
    // dem Laden dieselben Zeilen.
    static int Spoilage(){  // ↳ Definiert Spoilage mit Rückgabetyp int
        const string k="radish";  // ↳ Initialisiert k mit "radish"
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Check(v.Overview().Single(l=>l.Key=="store").Level==0,"Lager am Start ruhig");  // ↳ Prüft „Lager am Start ruhig“
        // Ein Los fasst höchstens die Ernte eines Beets, wie beim Speichern geprüft.
        int most=Planting.For(Valley.Content.Goods[k],1).Yield+Valley.YieldRoom(k),until=v.F.Day+Valley.ShelfLife(k)-1;  // ↳ Legt most, until vom Typ int an
        for(int n=3;n>0;n-=most){  // ↳ Wiederholt den Schritt, solange n>0
            v.F.Bag[k][1]+=Math.Min(most,n);  // ↳ Ergänzt v.F.Bag[k][1] um Math.Min(most,n)
            v.S.Lots.Add(new(v.F.Next++,k,1,Math.Min(most,n),v.F.Day,until));  // ↳ Ergänzt new(v.F.Next++,k,1,Math.Min(most… in v.S.Lots
        }  // ↳ Ende von Zählschleife
        for(int i=0;v.F.Day<until;i++){  // ↳ Wiederholt den Schritt, solange v.F.Day<until
            Check(i<30&&!v.Overview().Single(l=>l.Key=="store").Cause.Contains("verderben",StringComparison.Ordinal),$"Vor dem letzten Tag still, Tag {v.F.Day}");  // ↳ Prüft i<30&&!v.Overview().Single(l=>l…
            var night=v.Finish();Check(night.Ok,night.Message);  // ↳ Initialisiert night mit v.Finish()
        }  // ↳ Ende von Zählschleife
        var store=v.Overview().Single(l=>l.Key=="store");  // ↳ Initialisiert store mit den eindeutigen Treffer aus v.Overview()
        Check(v.Forecast().Days[0].Expiring==3&&store.Level==1&&store.Target=="store"&&  // ↳ Prüft v.Forecast().Days[0].Expiring=…
            store.Cause=="3 Stück verderben heute Nacht. Verkaufen, verarbeiten oder kühlen rettet sie.",$"Verderb angekündigt: {store.Level} · {store.Cause}");  // ↳ Verknüpft die Teilausdrücke mit ==
        Same(v,"mit verderbender Ware");  // ↳ Ruft Same auf
        int before=v.S.Spoiled;  // ↳ Initialisiert before mit v.S.Spoiled
        var close=v.Finish();Check(close.Ok,close.Message);  // ↳ Initialisiert close mit v.Finish()
        var after=v.Overview().Single(l=>l.Key=="store");  // ↳ Initialisiert after mit den eindeutigen Treffer aus v.Overview()
        Check(v.S.Spoiled-before==3&&!after.Cause.Contains("verderben",StringComparison.Ordinal)&&after.Level==0,  // ↳ Prüft v.S.Spoiled-before==3&&!after…
            $"Verderb gebucht wie angekündigt: {v.S.Spoiled-before} · {after.Cause}");  // ↳ Übergibt $"Verderb gebucht wie angekündigt: {v.S…
        Same(v,"nach dem Verderb");  // ↳ Ruft Same auf
        return v.S.Spoiled-before;  // ↳ Liefert v.S.Spoiled-before
    }  // ↳ Ende von Spoilage

    static void Work(Valley v,Result r){  // ↳ Definiert die Aktion Work
        Check(r.Ok,r.Message);  // ↳ Prüft r.Ok
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Wiederholt den Schritt, solange v.Busy
    }  // ↳ Ende von Work

    // Zwei trockene Beete und eine Vollzeitkraft. Ohne Gießen im Pflegeplan bleibt das Gießen liegen und die Zeile
    // nennt Beet und Grund. Mit Gießen nach Bedarf übernimmt das Personal, und die Zeile zählt die Arbeit als laufend.
    static (int blocked,int running,int busy,int looks) Team(){  // ↳ Definiert Team mit Rückgabetyp (int blocked,int running,int busy,int…
        var v=Valley.Create(264);v.F.Money=400;  // ↳ Initialisiert v mit Valley.Create(264)
        var planted=new List<Tile>();  // ↳ Initialisiert planted mit ein neues Objekt vom Typ List<Tile>
        for(int z=0;z<=12&&planted.Count<2;z+=2)for(int x=-2;x<=12&&planted.Count<2;x+=2){  // ↳ Wiederholt den Schritt, solange z<=12&&planted.Count<2
            var c=new Cell(x,z);var r=v.Order("hoe",c);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
            if(!r.Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !r.Ok
            Work(v,r);  // ↳ Ruft Work auf
            string crop=v.F.Seeds.Where(p=>p.Value>0).Select(p=>p.Key).OrderBy(k=>k,StringComparer.Ordinal).FirstOrDefault()??"";  // ↳ Initialisiert crop mit v.F.Seeds.Where(p=>p… oder ersatzweise ""
            if(crop==""){Work(v,v.Buy("radish",2));crop="radish";}  // ↳ Führt den Zweig aus, wenn crop==""
            Work(v,v.Order("sow",c,crop));  // ↳ Ruft Work auf
            planted.Add(v.F.Find(v.At(c)!.Id)!);  // ↳ Ergänzt v.F.Find(v.At(c)!.Id)! in planted
        }  // ↳ Ende von Zählschleife
        Check(planted.Count==2,"Zwei Beete");  // ↳ Prüft „Zwei Beete“
        Check(v.Engage("tomke",Contract.Vollzeit).Ok,"Tomke eingestellt");  // ↳ Prüft „Tomke eingestellt“
        // Fehlt Tomke heute, nennt die Zeile Personal sie und ist zu beachten.
        var hand=v.S.Staff!.Crew.First(w=>w.Key=="tomke");  // ↳ Initialisiert hand mit v.S.Staff!.Crew.First(w=>w.Key=="tomke")
        int sick=hand.Sick;hand.Sick=v.F.Day;  // ↳ Initialisiert sick mit hand.Sick
        var absent=v.Overview().Single(l=>l.Key=="staff");  // ↳ Initialisiert absent mit den eindeutigen Treffer aus v.Overview()
        Check(absent.Person=="tomke"&&absent.Level==1&&absent.Cause=="1 von 1 fehlt heute.",$"Fehlende Person: {absent.Person} · {absent.Cause}");  // ↳ Tomke fehlt allein, die Zeile Personal sagt „1 von 1 fehlt heute.“ (BP-105.06).
        hand.Sick=sick;  // ↳ Setzt hand.Sick auf sick
        Check(v.SaveMorningSettings(v.MorningSettings with{Water=CareWater.Aus}).Ok,"Pflegeplan ohne Gießen");  // ↳ Prüft „Pflegeplan ohne Gießen“
        foreach(var t in planted)t.Soil.Moisture=5;  // ↳ Verarbeitet jedes t aus planted
        Same(v,"ohne Gießen");  // ↳ Ruft Same auf
        var tasks=v.Overview().Single(l=>l.Key=="tasks");  // ↳ Initialisiert tasks mit den eindeutigen Treffer aus v.Overview()
        Check(tasks.Level==1&&tasks.Cause.Contains("Pflegeplan ohne Gießen",StringComparison.Ordinal)&&planted.Any(t=>t.Id==tasks.Site),  // ↳ Prüft tasks.Level==1&&tasks.Cause…
            $"Blockiertes Gießen mit Beet: {tasks.Value} · {tasks.Cause} · {tasks.Site}");  // ↳ Übergibt $"Blockiertes Gießen mit Beet: {tasks…
        var plants=v.Overview().Single(l=>l.Key=="plants");  // ↳ Initialisiert plants mit den eindeutigen Treffer aus v.Overview()
        Check(planted.Any(t=>t.Id==plants.Site),"Durstiges Beet mit Ort");  // ↳ Prüft „Durstiges Beet mit Ort“
        Check(v.SaveMorningSettings(v.MorningSettings with{Water=CareWater.Bedarf}).Ok,"Pflegeplan mit Gießen");  // ↳ Prüft „Pflegeplan mit Gießen“
        int blocked=1,running=0,busy=0,looks=1;  // ↳ Legt blocked, running, busy, looks vom Typ int an
        for(int i=0;i<96&&(running==0||busy==0);i++){  // ↳ Wiederholt den Schritt, solange i<96&&(running==0||busy==0)
            v.Advance(30);  // ↳ Rückt die Simulation um 30 vor
            foreach(var t in planted)if(t.Crop!=""&&!t.Ready)t.Soil.Moisture=Math.Min(t.Soil.Moisture,5);  // ↳ Verarbeitet jedes t aus planted
            // Im Dienst bekommt Tomke das Gießen direkt zugeteilt, falls das Personal es nicht schon selbst nimmt.
            var tomke=v.S.Staff!.Crew.First(w=>w.Key=="tomke");  // ↳ Initialisiert tomke mit v.S.Staff!.Crew.First(w=>w.Key=="tomke")
            if(tomke.OnDuty&&tomke.Body.Jobs.Count==0&&v.OpenStaffTasks().FirstOrDefault(t=>t.Tool=="water"&&t.Holder=="") is {} job)  // ↳ Ruft v.AssignStaff auf, falls tomke.OnDuty&&tomke.Body.Jobs.Count=…
                v.AssignStaff("tomke","water",job.Site);  // ↳ Ruft v.AssignStaff auf
            Same(v,$"mit Team nach {(i+1)*30} s",reload:false);looks++;  // ↳ Ruft Same auf
            var open=v.OpenStaffTasks();  // ↳ Initialisiert open mit v.OpenStaffTasks()
            running+=open.Count(t=>t.Holder!=""&&t.Holder!="Du")>0?1:0;  // ↳ Ergänzt running um open.Count(t=>t.Holder!=""&&t…
            busy+=v.Overview().Single(l=>l.Key=="staff").Value.Contains(", davon 1 beschäftigt",StringComparison.Ordinal)?1:0;  // ↳ Ergänzt busy um v.Overview().Single(l=>l.Key=…
        }  // ↳ Ende von Zählschleife
        Check(running>0&&busy>0,$"Personal übernimmt das Gießen: {running} / {busy}");  // ↳ Prüft running>0&&busy>0
        return (blocked,running,busy,looks);  // ↳ Liefert (blocked,running,busy,looks)
    }  // ↳ Ende von Team

    // Ein Radieschenbeet, jede Nacht gut gewässert: Die Zeile zählt die Nächte bis zur Reife Nacht für Nacht
    // herunter, führt zu diesem Beet und meldet es am Ende als erntereif. Eine trockene Nacht hält die Zahl an.
    static (int nights,int looks) Ripening(){  // ↳ Definiert Ripening mit Rückgabetyp (int nights,int looks)
        var v=Valley.Create(265);v.F.Money=400;  // ↳ Initialisiert v mit Valley.Create(265)
        Tile? bed=null;  // ↳ Initialisiert bed mit null
        for(int z=0;z<=12&&bed==null;z+=2)for(int x=-2;x<=12&&bed==null;x+=2){  // ↳ Wiederholt den Schritt, solange z<=12&&bed==null
            var c=new Cell(x,z);var r=v.Order("hoe",c);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
            if(!r.Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !r.Ok
            Work(v,r);  // ↳ Ruft Work auf
            if(v.F.Seeds.GetValueOrDefault("radish")<1)Work(v,v.Buy("radish",2));  // ↳ Ruft Work auf, falls v.F.Seeds.GetValueOrDefault("radish")<1
            Work(v,v.Order("sow",c,"radish"));  // ↳ Ruft Work auf
            bed=v.F.Find(v.At(c)!.Id);  // ↳ Setzt bed auf v.F.Find(v.At(c)!.Id)
        }  // ↳ Ende von Zählschleife
        Check(bed!=null&&bed.Crop=="radish"&&bed.Age==0,"Radieschen gesät");  // ↳ Prüft „Radieschen gesät“
        int days=bed!.Definition.Days,counted=0,looks=0,pauseFrom=0,paused=0;  // ↳ Legt days, counted, looks, pauseFrom, paused vom Typ int an
        string Expected(int n)=>$"reif frühestens in {(n==1?"einer Nacht":$"{n} Nächten")}";  // ↳ Definiert die lokale Funktion Expected
        var start=v.Overview().Single(l=>l.Key=="harvest");  // ↳ Initialisiert start mit den eindeutigen Treffer aus v.Overview()
        Check(start.Value.EndsWith(Expected(days),StringComparison.Ordinal)&&start.Cause.StartsWith("Zuerst reif: Radieschen.",StringComparison.Ordinal)&&start.Site==bed.Id,  // ↳ Prüft start.Value.EndsWith(Expected…
            $"Frisch gesät: {start.Value} · {start.Cause} · {start.Site}");  // ↳ Übergibt $"Frisch gesät: {start.Value} · {start…
        int age=bed.Age;  // ↳ Initialisiert age mit bed.Age
        for(int i=0;i<24*(days+8)&&!bed.Ready;i++){  // ↳ Wiederholt den Schritt, solange i<24*(days+8)&&!bed.Ready
            // Nach dem ersten Wachstumsschritt bleibt das Beet einen Tag und die Nacht danach trocken: Es legt eine
            // Pause ein, und die Zahl der Nächte bleibt stehen.
            if(counted==1&&pauseFrom==0)pauseFrom=v.F.Day;  // ↳ Setzt pauseFrom auf v.F.Day, falls counted==1&&pauseFrom==0
            bool thirsty=pauseFrom>0&&v.F.Day==pauseFrom;  // ↳ Initialisiert thirsty mit pauseFrom>0&&v.F.Day==pauseFrom
            bed.Soil.Moisture=thirsty?0:Math.Max(bed.Soil.Moisture,90);  // ↳ Setzt bed.Soil.Moisture auf je nach thirsty entweder 0 oder Math.Max(bed.Soil…
            int before=v.F.Day;  // ↳ Initialisiert before mit v.F.Day
            v.Advance(30);  // ↳ Rückt die Simulation um 30 vor
            if(bed.Age!=age){  // ↳ Führt den Zweig aus, wenn bed.Age!=age
                Check(bed.Age==age+1&&!thirsty,"Ein Wachstumsschritt je feuchter Nacht");  // ↳ Prüft „Ein Wachstumsschritt je feuchter Nacht“
                age=bed.Age;counted++;  // ↳ Setzt age auf bed.Age
            }else if(thirsty&&v.F.Day!=before)paused++;  // ↳ Ende von Bedingung bed.Age!=age
            var line=v.Overview().Single(l=>l.Key=="harvest");  // ↳ Initialisiert line mit den eindeutigen Treffer aus v.Overview()
            if(!bed.Ready)Check(line.Value.EndsWith(Expected(days-bed.Age),StringComparison.Ordinal)&&line.Site==bed.Id,$"Nach {counted} Nächten: {line.Value} · {line.Site}");  // ↳ Prüft line.Value.EndsWith(Expected…, falls !bed.Ready
            if(i%24==0){Same(v,$"Reife nach {counted} Nächten",reload:false);looks++;}  // ↳ Führt den Zweig aus, wenn i%24==0
        }  // ↳ Ende von Zählschleife
        var done=v.Overview().Single(l=>l.Key=="harvest");  // ↳ Initialisiert done mit den eindeutigen Treffer aus v.Overview()
        Check(bed.Ready&&counted==days&&paused==1&&done.Value.StartsWith("1 Beet erntereif, ",StringComparison.Ordinal)&&done.Site==bed.Id&&done.Target=="harvest",  // ↳ Prüft bed.Ready&&counted==days&&paused…
            $"Reif nach {counted} von {days} Nächten, {paused} Pause: {done.Value}");  // ↳ Übergibt $"Reif nach {counted} von {days} Nächten,…
        return (counted,looks);  // ↳ Liefert (counted,looks)
    }  // ↳ Ende von Ripening

    static void InboundFocus(){  // ↳ Der Baustoffhandel liefert erst nach der Pause, der Baum kommt früher.
        var v=Valley.Create(263);v.F.Options.Length=7;v.F.Money=2000;  // ↳ Erste sommerliche Lieferpause dieses Dorfes.
        var pause=v.ShortageOfSeason(1)!;string tree=Valley.Library.Varieties.Keys.First();  // ↳ Zwei tatsächlich verschiedene Lieferanten.
        while(v.F.Day<pause.From-2)Check(v.Finish().Ok,"Bis zur Bestellung");  // ↳ Die reguläre Lieferung fällt auf den ersten gesperrten Morgen.
        Check(v.Checkout(v.QuoteBasket([new("lamp",1),new(tree,1)])).Ok,"Zwei Regale leeren");Work(v,v.CollectGoods());  // ↳ Erst die Hofabholung löst den Nachschub aus.
        Check(v.Finish().Ok,"Nachschub bestellt");var raw=ValleyStore.Encode(v);v=ValleyStore.Decode(raw);  // ↳ Der Lieferplan wird nach Laden neu ermittelt.
        var line=v.Overview().Single(x=>x.Key=="freight");var focus=v.SupplyFocus();  // ↳ Unterschiedliche tatsächliche Ankunft und markierter Lieferant.
        Check(focus.Load is {Key:"lamp",Units:1}&&focus.Load.Due==pause.From&&focus.Day==pause.Until+1&&focus.Next==pause.From+1&&  // ↳ Der Baum kommt jetzt vor der verspäteten Leuchte.
            FreightLine(v,line)&&line.Level==1&&line.Cause.Contains(Valley.RangeGoods["lamp"].Name)&&raw.SequenceEqual(ValleyStore.Encode(v)),"Verzögerte Bestellung und frühester Liefermorgen");  // ↳ Die Übersicht verändert weder Ware noch Geld.
        Check(v.Finish().Ok&&v.SupplyFocus().Load?.Key=="lamp","Nach Fortschreibung weiter zum betroffenen Lieferanten");  // ↳ Die Lieferpause bleibt bestehen, wenn der Fälligkeitstag wechselt.
        Console.WriteLine("OK LIEFERFOKUS · zwei Lieferanten, früherer Baum, verschobener Leuchtenbausatz, Termin nach Laden und am Engpasstag");  // ↳ Eigenständiger Beleg für die Lieferzeile.
    }  // ↳ Ende des Liefervergleichs.
    public static void Run(){  // ↳ Definiert die Aktion Run
        InboundFocus();  // ↳ Eine echte Nachbestellung vor den allgemeinen Überblicksproben.
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Same(v,"am Start");  // ↳ Ruft Same auf
        int looks=1;  // ↳ Initialisiert looks mit 1
        // Zwei Tage mit Nacht, Morgen und Wetterwechsel, alle zwei Spielstunden ein Blick.
        for(int i=0;i<48;i++){  // ↳ Wiederholt den Schritt, solange i<48
            v.Advance(30);  // ↳ Rückt die Simulation um 30 vor
            if(i%2==1){Same(v,$"nach {(i+1)*30} s");looks++;}  // ↳ Führt den Zweig aus, wenn i%2==1
        }  // ↳ Ende von Zählschleife
        var lines=v.Overview();  // ↳ Initialisiert lines mit v.Overview()
        var team=Team();looks+=team.looks;  // ↳ Initialisiert team mit Team()
        var ripe=Ripening();looks+=ripe.looks;  // ↳ Initialisiert ripe mit Ripening()
        var shortDeal=Valley.Create(263);var terms=shortDeal.DealQuote("tomato",new(3,2));  // ↳ Drei kurze Abstände dürfen nicht als Wochen erscheinen.
        FarmFixtures.Stock(shortDeal,"tomato",terms.Units);Check(shortDeal.SignDeal(shortDeal.DealQuote("tomato",terms.Schedule)).Ok,"Kurzer Vertrag");  // ↳ Nur die erste Lieferung ist gedeckt.
        var freight=shortDeal.Overview().Single(l=>l.Key=="freight");  // ↳ Der nächste Engpass gehört zum zweiten Abholtermin.
        Check(freight.Value.Contains($"Termin 2, Tag {terms.First+2}")&&FreightLine(shortDeal,freight),"Lieferabstand in der Übersicht");  // ↳ Gleiche Ware darf nicht zweimal zur Deckung beitragen.
        Same(shortDeal,"mit kurzem Lieferabstand");  // ↳ Das Hofbuch bleibt nach dem Laden konsistent.
        string deal=SupplyContract();  // ↳ Initialisiert deal mit SupplyContract()
        var garden=FarmFixtures.RadishGarden(g=>Work(g,Result.Yes("Beetauftrag angenommen")));  // ↳ Drei echte Beete teilen sich denselben Platz.
        int offset=0;foreach(var bed in garden.F.Tiles)bed.Age=bed.Definition.Days-offset++;  // ↳ Eine Ernte je Tag.
        int room=garden.HarvestCalendar()[0].Units+1;  // ↳ Für die zweite Ernte bleibt genau ein Platz.
        FarmFixtures.Stock(garden,"radish",garden.Capacity-room);  // ↳ Belegt Korb und Haus gemeinsam.
        var saved=ValleyStore.Encode(garden);var plan=garden.HarvestCalendar();  // ↳ Die Vorschau darf keine Charge erzeugen.
        Check(plan.Count==3&&plan[0].FreeBefore==room&&plan[0].MissingSpace==0&&plan[1].FreeBefore==1&&plan[1].MissingSpace==plan[1].Units-1&&  // ↳ Nur die erste Ernte passt vollständig.
            plan[2].FreeBefore==0&&plan[2].MissingSpace==plan[2].Units&&saved.SequenceEqual(ValleyStore.Encode(garden)),"Platz ohne Doppelzählung und ohne Buchung");  // ↳ Am dritten Tag zählt nur dessen eigener Mehrbedarf.
        int spoiled=Spoilage();  // ↳ Initialisiert spoiled mit Spoilage()
        Console.WriteLine($"OK BETRIEBSÜBERSICHT · {lines.Count} Zeilen von Kasse bis Wetter · {looks} Blicke über {v.F.Day} Tage · Werte aus Kassenprognose, Wasserbilanz, Lager, Aufträgen, Lieferungen und Wirkungsketten · Aufträge in Arbeit, wartend und blockiert mit Beet und Grund · Auslastung des Personals · Nächte bis zur ersten Reife, {ripe.nights} heruntergezählt und eine trockene Nacht ohne Wachstum · {deal} · Lagerbedarf an drei Erntetagen und vor Vertragsabholung · Verderb von {spoiled} Stück am letzten Tag angekündigt und genau so gebucht · ohne Änderung am Spielstand · nach dem Laden gleich");  // ↳ Gibt $"OK BETRIEBSÜBERSICHT · {lines… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von OverviewTests
