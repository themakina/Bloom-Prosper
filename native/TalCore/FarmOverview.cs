using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Betriebsübersicht (BP-106.02). Eine Zeile je Bereich mit Zustand, Stufe von 0 (ruhig) bis 3 (dringend),
// Ursache in einem Satz und dem Ziel, zu dem ein Klick führt. Die Übersicht liest nur, was die Bereiche
// selbst rechnen: Kassenprognose, Wasserbilanz, Personal, offene Aufträge, Lieferungen, Lager, Ernte und
// Wirkungsketten. Sie verändert keinen Spielstand. Nennt eine Zeile ein einzelnes Beet, einen Baum oder den Stall,
// trägt sie dessen Nummer in Site, nennt sie eine Person, deren Schlüssel in Person. Ein zweiter Klick führt dorthin.
public sealed record OverviewLine(string Key,string Title,string Value,int Level,string Cause,string Target){  // ↳ Definiert den Datensatz OverviewLine
    public int Site {get;init;}  // ↳ Definiert die Eigenschaft Site vom Typ int
    public string Person {get;init;}="";  // ↳ Definiert die Eigenschaft Person vom Typ string
}  // ↳ Ende von OverviewLine

public sealed record HarvestSlot(BedCauses Crop,bool Thirsty,bool Partial,bool ForStorage);  // ↳ Verbindet die tatsächliche Ertragsprognose mit Wasserbedarf und Teilernte.
public sealed record HarvestDay(int Day,int Units,IReadOnlyList<HarvestSlot> Beds,int FreeBefore,int StorageUnits,int ContractDue){  // ↳ Bedarf am frühesten Erntetag vor einer möglichen Abholung am Abend.
    public int MissingSpace=>Math.Max(0,StorageUnits-FreeBefore);  // ↳ Zählt nur den neuen Platzbedarf dieses Tages ohne früheren Fehlbestand.
}  // ↳ Fasst die frühestens am gleichen Spieltag erntereifen Beete zusammen.

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Ziele, die der Client kennt. Wirkungsketten tragen ihren Namen hinter "chain:", auch eine später hinzukommende Kette.
    static readonly string[] overviewPlaces=["finance","staff","tasks","freight","deal","store","harvest","plants","causes"];  // ↳ Initialisiert overviewPlaces mit ["finance","staff","tasks","freight"…
    public bool OverviewTarget(string target)=>overviewPlaces.Contains(target)||Chains().Any(c=>target=="chain:"+c.Key);  // ↳ OverviewTarget liefert overviewPlaces.Contains(target)||Chains()…

    // Nächte, die ein wachsendes Beet noch bis zur Reife braucht. Ein Beet wächst nur in Nächten mit genug Wasser
    // und ohne Wachstumspause (Core/Cultivation.cs), daher ist das die früheste Reife. Reife und leere Beete: 0.
    public static int NightsToRipe(Tile t)=>t.Crop==""||t.Ready?0:t.Definition.Days-t.Age;  // ↳ NightsToRipe liefert je nach t.Crop==""||t.Ready entweder 0 oder t.Definition…
    // Das wachsende Beet, das als erstes reif wird; bei gleicher Zahl der Nächte das mit der kleineren Nummer.
    public Tile? FirstRipening()=>F.Tiles.Where(t=>t.Crop!=""&&!t.Ready).OrderBy(NightsToRipe).ThenBy(t=>t.Id).FirstOrDefault();  // ↳ FirstRipening liefert den ersten Treffer oder den Standardwert aus F.Tiles.Where(t=>t.Crop!…

    public IReadOnlyList<HarvestDay> HarvestCalendar(){  // ↳ Plant für jedes bepflanzte Beet nur seine nächste Ernte.
        int free=Capacity-Stock;  // ↳ Wie beim Pflücken zählen auch getragene Stücke bereits zum Bestand.
        var excluded=BedsWithoutProduce();  // ↳ Saatgewinnung und Rodung erzeugen keine Erntecharge.
        var dates=Contracts.SelectMany(d=>PickupDays(d).Select(day=>(day,d.Units))).ToDictionary(p=>p.day,p=>p.Units);  // ↳ Verwendet dieselben offenen Abende wie der Dorfhandel.
        var harvests=new List<HarvestDay>();  // ↳ Hält die Tagesgruppen in aufsteigender Reihenfolge bereit.
        foreach(var group in F.Tiles.Where(t=>t.Crop!="").GroupBy(NightsToRipe).OrderBy(g=>g.Key)){  // ↳ Verwendet dieselbe früheste Reife wie die Betriebsübersicht.
            var beds=group.OrderBy(t=>t.Id).Select(t=>new HarvestSlot(CausesOf(t.Id)!,  // ↳ Ordnet gleichzeitige Ernten nach Beetnummer und nutzt den Ertrag aus der Ursachenansicht.
                !t.Ready&&S.Water.Need(t)>0,t.RemainingCrop>0,!excluded.Contains(t.Id))).ToList();  // ↳ Zeigt aktuellen Gießbedarf nur während des Wachstums und kennzeichnet Restmengen.
            int day=F.Day+group.Key,needed=beds.Where(b=>b.ForStorage).Sum(b=>b.Crop.Units);  // ↳ Nach einer Teilernte zählt nur der noch stehende Rest.
            int due=dates.GetValueOrDefault(day);  // ↳ Nur die einzelne Lieferung ist fällig, keine kumulierte Sollmenge.
            harvests.Add(new(day,beds.Sum(b=>b.Crop.Units),beds.AsReadOnly(),free,needed,due));  // ↳ Die Zusage erzeugt keine weitere Ware und schafft vor der Abholung keinen Platz.
            free=Math.Max(0,free-needed);  // ↳ Trägt nur freie Plätze weiter und zählt keine frühere Lücke doppelt.
        }  // ↳ Ende der Tagesgruppen.
        return harvests.AsReadOnly();  // ↳ Überträgt die Prognose ohne Reservierungen oder neue Termine im Spielstand.
    }  // ↳ Ende der Ernteplanung.

    public (Inbound? Load,int Day,int Next) SupplyFocus(){  // ↳ Der erste erwartete Morgen und die auffällige Sendung können verschieden sein.
        if(OnTheRoad.Count==0)return default;  // ↳ Ohne Nachschub gibt es kein vorausgewähltes Produkt.
        var arrivals=Arrivals().ToArray();var gap=ShortageOn(F.Day);  // ↳ Gleiche Lieferreihenfolge wie im Fachmarkt mit Schnee und Lieferpause.
        var focus=arrivals.FirstOrDefault(x=>x.Day>x.Load.Due);  // ↳ Sichtbar verschobene Lieferungen haben Vorrang.
        if(focus.Load==null&&gap!=null)focus=arrivals.FirstOrDefault(x=>SupplierOf(x.Load.Key)==gap.Supplier);  // ↳ Auch nach der morgendlichen Fortschreibung den betroffenen Lieferanten finden.
        if(focus.Load==null)focus=arrivals[0];  // ↳ Sonst zum nächsten geplanten Nachschub.
        return (focus.Load,focus.Day,arrivals[0].Day);  // ↳ Der früheste Morgen bleibt unabhängig von der Auswahl richtig.
    }  // ↳ Ende der Lieferauswahl.
    public (SupplyDeal? Contract,DealWeek? Risk,IReadOnlyList<DealWeek> Rows) DealPriority(){  // ↳ Tatsächliche Lücken gehen möglichen Ernteausfällen vor.
        var plans=Contracts.Select(d=>(Contract:d,Rows:RemainingDealWeeks(d))).ToArray();  // ↳ Pro Vertrag nur einmal rechnen.
        var urgent=plans.SelectMany(p=>p.Rows.Select(w=>(p.Contract,Risk:w,p.Rows))).Where(x=>x.Risk.Stock<x.Risk.Required)  // ↳ Freie Lagerware ist die sichere Deckung.
            .OrderBy(x=>x.Risk.Balance>=0).ThenBy(x=>x.Risk.Day).FirstOrDefault();  // ↳ Bei gleichem Risiko zählt der frühere Abend.
        return (urgent.Contract??Deal,urgent.Risk,urgent.Rows??[]);  // ↳ Ohne Lücke zum nächsten Abnehmer.
    }  // ↳ Ende der gemeinsamen Priorisierung.
    public sealed record OutletReview(string Crop,int Grade,int Units,int Day,int Bed,SeedMarketView Market,SeedOutlet? Plan){  // ↳ Ein Posten je Reifetag, Kultur und Güte oder die gesondert berechnete geplante Saat.
        public bool TooLate=>Market.Requested>0&&Market.Until<Day;  // ↳ Bei gleicher Frist ist eine Übergabe noch nicht ausgeschlossen.
        public bool WrongGrade=>Market.Requested>0&&Market.RequestGrade!=Grade;  // ↳ Kaufanfragen betreffen genau die gesuchte Güte.
    }  // ↳ Ende OutletReview.
    public IReadOnlyList<OutletReview> MarketOverview(){  // ↳ Der Saatentwurf ist keine zweite gebuchte Ernte.
        List<OutletReview> sales=[];  // ↳ Die erste Zeile gehört einem gültigen Entwurf.
        if(Diary.Sowing is {} draft&&SowingOutlet(draft) is {} plan)  // ↳ Prüft die freie Fläche und die aktuelle Vertragslage erneut.
            sales.Add(new(draft.Crop,plan.Grade,plan.Units,plan.Earliest,draft.Site,plan.Market,plan));  // ↳ Der Saatplan liefert alle Felder einschließlich der noch offenen Menge.
        Dictionary<(string,int),SeedMarketView> prices=[];  // ↳ Kühllager und Dorfvorräte pro Kultur und Güte nur einmal lesen.
        foreach(var day in HarvestCalendar()){  // ↳ Der Ernteplan liefert die echte Reihenfolge einschließlich Teilernte.
            foreach(var group in day.Beds.Where(x=>x.ForStorage).Select(x=>x.Crop).GroupBy(c=>(c.Crop,c.Grade))){  // ↳ Verplante Beete wie Rodungen liefern keine neue Ware.
                var (crop,grade)=group.Key;  // ↳ Keine Durchschnittspreise über mehrere Gütestufen hinweg.
                if(!prices.TryGetValue(group.Key,out var market)){  // ↳ Alle Tage nutzen denselben heutigen Preis.
                    market=SowingMarket(crop,grade,0,DealStock(crop,0),0) with{Advice="Vertrag und Abholungen separat prüfen."};  // ↳ Zeigt keine vermeintliche Deckung für bereits bepflanzte Beete.
                    prices.Add(group.Key,market);  // ↳ Der Zwischenspeicher gilt nur während dieser Abfrage.
                }  // ↳ Ende der Preisabfrage.
                sales.Add(new(crop,grade,group.Sum(c=>c.Units),day.Day,group.First().Bed,market,null));  // ↳ Ein Verweis genügt für den passenden Tag und die richtige Beetliste.
            }  // ↳ Ende der Gütegruppe.
        }  // ↳ Ende der Erntetage.
        return sales;  // ↳ Weder Waren noch Geld noch Aufträge werden gebucht.
    }  // ↳ Ende MarketOverview.
    // Satzbausteine der Übersicht. Das Verb folgt jeweils der Zahl davor: „1 braucht Wasser“, „1 wartet“, „1 von 6 fehlt“ (BP-105.06).
    internal static string BedTrouble(int thirsty,int frost,int soggy)=>string.Join(", ",new[]{  // ↳ Durst, Frost und Staunässe der kritischen Beete.
        thirsty>0?$"{thirsty} {Measures.Verb(thirsty,"braucht","brauchen")} Wasser":"",frost>0?$"{frost} {Measures.Verb(frost,"erfriert","erfrieren")} heute Nacht":"",  // ↳ Je Ursache nur mit mindestens einem Beet.
        soggy>0?$"{soggy} {Measures.Verb(soggy,"steht","stehen")} im Wasser":""}.Where(x=>x!=""))+".";  // ↳ Mit Komma getrennt, ein Punkt am Ende.
    internal static string TaskTally(int running,int waiting,int blocked)=>$"{running} in Arbeit, {waiting} {Measures.Verb(waiting,"wartet","warten")}, {blocked} blockiert";  // ↳ Zeile „Offene Aufträge“.
    internal static string DealGap(int missing,int required)=>$"{missing} von {required} {Measures.Verb(missing,"fehlt","fehlen")}";  // ↳ Fehlmenge eines Abholabends, mit und ohne Nachtgefahr.
    public IReadOnlyList<OverviewLine> Overview(){  // ↳ Definiert Overview mit Rückgabetyp IReadOnlyList<OverviewLine>
        var lines=new List<OverviewLine>();  // ↳ Initialisiert lines mit ein neues Objekt vom Typ List<OverviewLine>

        var forecast=Forecast();  // ↳ Initialisiert forecast mit Forecast()
        if(forecast.Closing>0)  // ↳ In der Sanierung mit Betriebsaufgabe zuerst das Ende des Hofs (BP-072.06). Bis zum 23.12. hieß es hier „bleibt im Plus“.
            lines.Add(new("cash","Zahlungsfähigkeit",Euro.Show(F.Money),3,  // ↳ Dringend wie ein Engpass.
                $"Ohne Verkäufe endet der Hof am Abend von Tag {forecast.Closing}, weil eine ganze Woche keine Sanierungsrate fließt.","finance"));  // ↳ Derselbe Grund wie im Hofrat, der Sprung führt zur Hofkasse.
        else if(forecast.Short is {} low)  // ↳ Sonst der erste Abend mit Kasse im Minus.
            lines.Add(new("cash","Zahlungsfähigkeit",Euro.Show(F.Money),3,  // ↳ Ergänzt new("cash","Zahlungsfähigkeit"… in lines
                forecast.MissedPickup>0?$"Bei Lieferausfall heute bis {Euro.Show(forecast.MissedPickup)} Strafe. Ohne Vertragserlös fehlen an Tag {low.Day} dann {Euro.Show(-low.Low)}.":  // ↳ Eine drohende Vertragsstrafe bleibt als bedingte Zahlung erkennbar.
                $"Die Kassenprognose sieht die Kasse an Tag {low.Day} mit {Euro.Show(low.Low)} im Minus.","finance"));  // ↳ Übergibt $"Die Kassenprognose sieht die Kasse an…
        else  // ↳ Führt den Alternativzweig aus
            lines.Add(new("cash","Zahlungsfähigkeit",Euro.Show(F.Money),0,  // ↳ Ergänzt new("cash","Zahlungsfähigkeit"… in lines
                $"Die Kassenprognose bleibt bis Tag {forecast.Last} im Plus.","finance"));  // ↳ Übergibt $"Die Kassenprognose bleibt bis Tag…

        var (need,supply)=WaterBalance;  // ↳ Setzt var (need,supply) auf WaterBalance
        lines.Add(new("water","Wasser",$"{supply:0.##} l verfügbar, {need:0.##} l Bedarf",need>supply?2:0,  // ↳ Ergänzt new("water","Wasser",$"{supply:0… in lines
            need>supply?$"Den Beeten fehlen {need-supply:0.##} l.":"Der Vorrat deckt den Bedarf der Beete.","chain:drought"));  // ↳ Übergibt need>supply?$"Den Beeten fehlen…

        int thirsty=F.Tiles.Count(Thirsty),frost=F.Tiles.Count(FrostThreat),soggy=F.Tiles.Count(t=>Waterlogged(t));  // ↳ Legt thirsty, frost, soggy vom Typ int an
        int critical=F.Tiles.Count(t=>Thirsty(t)||FrostThreat(t)||Waterlogged(t));  // ↳ Initialisiert critical mit F.Tiles.Count(t=>Thirsty(t)||FrostThreat(t…
        // Das dringendste Beet: Frost vor Staunässe vor Durst.
        var worst=F.Tiles.FirstOrDefault(FrostThreat)??F.Tiles.FirstOrDefault(t=>Waterlogged(t))??F.Tiles.FirstOrDefault(Thirsty);  // ↳ Initialisiert worst mit F.Tiles.FirstOrDefau… oder ersatzweise F.Tiles.FirstOrDefau…
        lines.Add(new("plants","Kritische Pflanzen",critical==0?"keine":critical==1?"1 Beet":$"{critical} Beete",critical==0?0:frost+soggy>0?2:1,  // ↳ Ergänzt new("plants","Kritische… in lines
            critical==0?"Kein Beet braucht jetzt Wasser, Vlies oder Abfluss.":  // ↳ Übergibt critical==0?"Kein Beet braucht jetzt…
                BedTrouble(thirsty,frost,soggy),  // ↳ Durst, Frost und Staunässe je Beet, eins mit „braucht“, „erfriert“ und „steht“.
            frost>0?"chain:frost":soggy>0?"chain:wet":"plants"){Site=worst?.Id??0});  // ↳ Übergibt frost>0?"chain:frost":soggy>0?"chain:wet":…

        // Aufträge aus derselben Liste wie im Fenster Personal: in Arbeit ist, was jemand hält (auch du), blockiert, was
        // das Personal nach Pflegeplan oder Vorbehalt nicht von selbst übernimmt, alles Übrige wartet.
        var open=OpenStaffTasks();  // ↳ Initialisiert open mit OpenStaffTasks()
        int running=open.Count(t=>t.Holder!=""),blocked=open.Count(t=>t.Holder==""&&!t.Wanted),waiting=open.Count-running-blocked;  // ↳ Legt running, blocked, waiting vom Typ int an
        var crew=S.Staff?.Crew.Where(w=>!w.Left).ToList()??[];  // ↳ Initialisiert crew mit S.Staff?.Crew.Where… oder ersatzweise []
        int duty=crew.Count(w=>w.OnDuty),away=crew.Count(w=>Absent(w,F.Day)),busy=crew.Count(w=>w.OnDuty&&w.Body.Jobs.Count>0);  // ↳ Legt duty, away, busy vom Typ int an
        // Die Person, um die es geht: wer heute fehlt, sonst wer im Dienst ohne Arbeit ist, während Aufträge warten.
        var who=crew.FirstOrDefault(w=>Absent(w,F.Day))??(waiting>0?crew.FirstOrDefault(w=>w.OnDuty&&w.Body.Jobs.Count==0):null);  // ↳ Initialisiert who mit crew.FirstOrDefault… oder ersatzweise (waiting>0?crew…
        lines.Add(new("staff","Personal",crew.Count==0?"niemand angestellt":$"{duty} im Dienst, davon {busy} beschäftigt, {away} abwesend",  // ↳ Ergänzt new("staff","Personal",crew… in lines
            away>0?1:0,crew.Count==0?"Alle Arbeit macht der Hof selbst.":away>0?$"{away} von {crew.Count} {(away==1?"fehlt":"fehlen")} heute.":  // ↳ Abwesende des Tages, eine Person mit „fehlt“.
                duty>busy&&waiting>0?$"{duty-busy} im Dienst ohne Arbeit, {(waiting==1?"1 Auftrag wartet":$"{waiting} Aufträge warten")}.":"Alle Angestellten sind verfügbar.","staff"){Person=who?.Key??""});  // ↳ Verknüpft die Teilausdrücke mit &&

        var stuck=open.FirstOrDefault(t=>t.Holder==""&&!t.Wanted);  // ↳ Initialisiert stuck mit den ersten Treffer oder den Standardwert aus open
        lines.Add(new("tasks","Offene Aufträge",open.Count==0?"keine offen":TaskTally(running,waiting,blocked),blocked>0?1:0,  // ↳ Offene Aufträge, einer mit „wartet“.
            stuck!=null?$"{stuck.Title}: {stuck.Kept}."+(blocked>1?$" Dazu {blocked-1} weitere.":""):  // ↳ Übergibt stuck!=null?$"{stuck.Title}: {stuck.Kept}…
                waiting>0?(crew.Count==0?"Ohne Personal erledigst du die Aufträge selbst.":"Das Personal kann alle wartenden Aufträge übernehmen."):  // ↳ Verknüpft die Teilausdrücke mit >
                running>0?"Alle offenen Aufträge sind in Arbeit.":"Nichts wartet auf eine Hand.",  // ↳ Verknüpft die Teilausdrücke mit >
            "tasks"){Site=(stuck??open.FirstOrDefault(t=>t.Holder==""))?.Site??0});  // ↳ Übergibt "tasks"

        // BP-106.02 · Die Terminfolge des Vertrags entscheidet auch hier über Vorrat, Ernte und erste Lücke.
        var road=OnTheRoad;  // ↳ Behält eingehende Bestellungen auch bei einem laufenden Liefervertrag im Blick.
        var gap=ShortageOn(F.Day);  // ↳ Meldet den Engpass des Lieferanten zusätzlich zum Vertragsrisiko.
        var arrival=SupplyFocus();  // ↳ Fachmarkt und Übersicht stützen sich auf dieselbe Vorschau.
        string transit=road.Count==0?"keine unterwegs":$"{road.Count} unterwegs, nächste an Tag {arrival.Next}";  // ↳ Trennt den Eintrefftag einer Bestellung vom Abholabend des Vertrags.
        var priority=DealPriority();  // ↳ Liefert die früheste gefährdete Zusage auch bei mehreren Abnehmern.
        if(priority.Contract is {} contract&&priority.Risk is {} risk){  // ↳ Vertragsanzeige und direkter Sprung verwenden dasselbe Ziel.
            var weeks=priority.Rows;  // ↳ Enthält bereits die Entnahmen aller anderen Abnehmer.
            string good=Content.Goods[contract.K].Name;  // ↳ Nennt die im Vertrag vereinbarte Ware.
            const int warningDays=3;  // ↳ Eine ungedeckte Abholung wird drei Tage vorher wichtig, unabhängig vom gewählten Vorlauf.
            int level=risk.Balance<0&&risk.Day-F.Day<=warningDays?2:1;  // ↳ Ferne Lücken und noch ausstehende Ernten bleiben Hinweise.
            string value=$"{transit} · {good} · {contract.Schedule.Label(risk.Week)}, Tag {risk.Day}"+(gap!=null?" · Lieferengpass":"");  // ↳ Trennt den gefährdeten Abholtag von den eingehenden Lieferungen.
            string cause=risk.Balance<0  // ↳ Der Saldo enthält die erwartete Ernte bereits, deshalb zählt sie nicht nochmals zur Deckung.
                ?$"Lager {risk.Stock}, Ernte {risk.Growing} erwartet, {DealGap(-risk.Balance,risk.Required)}. Bei Ausfall bis {Euro.Show(contract.Penalty)}."  // ↳ Eine mögliche Strafe ist weder sicher noch bereits gebucht, ein fehlendes Stück mit „fehlt“.
                :$"Nur {risk.Stock} von {risk.Required} im Lager. Noch {risk.Required-risk.Stock} der {risk.Growing} erwarteten Stück rechtzeitig einlagern.";  // ↳ Weist den Anteil aus, der noch geerntet und zum Hof gebracht werden muss.
            if(weeks.FirstOrDefault(w=>w.NightRisk>0) is {} night){  // ↳ Schon vor einer späteren Lücke kann die heutige Nacht eine Ernte gefährden.
                string forecastRisk=night.WarnFrost  // ↳ Stellt die Gefährdung der heutigen Nacht getrennt von bereits fehlender Ware dar.
                    ?$"Heute {(night.WarnWater?"Frost und Durst":"Frost")} · {night.NightRisk} Stück für {contract.Schedule.Label(night.Week)} gefährdet."  // ↳ Zählt auch bei zwei Ursachen jedes gefährdete Stück nur einmal.
                    :$"{contract.Schedule.Label(night.Week)} braucht heute Wasser für {night.NightRisk} Stück.";  // ↳ Bezieht die gefährdete Teilmenge auf ihre eigene Frist.
                cause=risk.Balance<0  // ↳ Die rechnerische Fehlmenge enthält keinen nur möglichen Wasserausfall.
                    ?$"Lager {risk.Stock}, Ernte {risk.Growing} erwartet, {DealGap(-risk.Balance,risk.Required)}. {forecastRisk}"  // ↳ Das Vertragsfenster zeigt die genaue Strafe, ein fehlendes Stück mit „fehlt“.
                    :$"Lager {risk.Stock}/{risk.Required}. Noch {risk.Required-risk.Stock} der {risk.Growing} einlagern. {forecastRisk}";  // ↳ Rechtzeitig gießen und die benötigte Menge einlagern.
            }  // ↳ Ende des Hinweises auf die heutige Pflege.
            lines.Add(new("freight","Lieferungen",value,level,cause,"deal"));  // ↳ Öffnet den laufenden Vertrag mit allen noch offenen Terminen.
        }else{  // ↳ Bei vollständig lagergedecktem oder fehlendem Vertrag führt die Zeile weiter zum Lieferplan.
            bool delayed=arrival.Load!=null&&arrival.Day>arrival.Load.Due;  // ↳ Eine angekündigte Verzögerung erkennen, bevor der Morgen die Frist fortschreibt.
            string cause=arrival.Load is {} load?$"{load.Units} × {RangeGoods[load.Key].Name} · "+  // ↳ Die konkrete Nachbestellung ist kein Einkauf des Spielers.
                (delayed?$"Tag {load.Due} verschoben auf voraussichtlich Tag {arrival.Day}.":gap!=null?$"Lieferpause bei {gap.Supplier.Name} bis Tag {gap.Until}.":$"Für Tag {arrival.Day} erwartet."):  // ↳ Kein garantierter Wareneingang bei künftigen Wetterwechseln.
                gap!=null?$"{gap.Supplier.Name} liefert bis Tag {gap.Until} nicht.":  // ↳ Gibt bei freier Vertragsdeckung der Fachmarktlieferung Vorrang.
                S.Deal==null?"Keine Bestellung ist offen.":"Das freie Lager deckt alle offenen Abholungen.";  // ↳ Verlangt haltbaren Vorrat über sämtliche offenen Fristen.
            lines.Add(new("freight","Lieferungen",transit+(S.Deal is {} active?$", Vertragslieferung an Tag {active.Next}":""),gap!=null||delayed?1:0,cause,"freight"));  // ↳ Behält die nächste unkritische Lieferung und den gewohnten Sprung zum Fachmarkt bei.
        }  // ↳ Ende der Lieferübersicht.

        // Lager mit Belegung und Verderb. Was heute Nacht verdirbt, zählt die Kassenprognose aus Haltbarkeit und laufender
        // Kühlung (ForecastDay.Expiring), dieselbe Rechnung wie der Tagesabschluss. Verderb geht der Belegung vor.
        int stock=Stock,room=Capacity,spoil=forecast.Days[0].Expiring;  // ↳ Legt stock, room, spoil vom Typ int an
        int share=room>0?stock*100/room:100;  // ↳ Initialisiert share mit je nach room>0 entweder stock*100/room oder 100
        lines.Add(new("store","Lager",$"{stock} von {room} Plätzen belegt",Math.Max(share>=90?2:share>=75?1:0,spoil>0?1:0),  // ↳ Ergänzt new("store","Lager",$"{stock}… in lines
            spoil==1?"1 Stück verdirbt heute Nacht. Verkaufen, verarbeiten oder kühlen rettet es.":spoil>0?$"{spoil} Stück verderben heute Nacht. Verkaufen, verarbeiten oder kühlen rettet sie.":  // ↳ Verderb heute Nacht, ein Stück mit „verdirbt“ und „es“.
            share>=90?"Das Lager ist fast voll. Verkaufen oder verarbeiten schafft Platz.":share>=75?"Das Lager füllt sich.":"Im Lager ist Platz.","store"));  // ↳ Verknüpft die Teilausdrücke mit >=

        // Erwartete Stück aus derselben Rechnung wie die Seite Ursachen. Reife Beete führen zur Ernte, sonst führt
        // die Zeile zu den Ursachen. Verliert ein Beet Güte oder Ertrag, ist die Zeile zu beachten. Reift noch nichts,
        // nennt die Zeile das Beet, das als erstes reif wird, und die Nächte bis dahin (siehe FirstRipening).
        var crops=CropCauses();  // ↳ Initialisiert crops mit CropCauses()
        int ready=F.Tiles.Count(t=>t.Ready),units=crops.Sum(c=>c.Units),losing=crops.Count(c=>c.Losing);  // ↳ Legt ready, units, losing vom Typ int an
        var first=FirstRipening();  // ↳ Initialisiert first mit FirstRipening()
        int nights=first==null?0:NightsToRipe(first);  // ↳ Initialisiert nights mit je nach first==null entweder 0 oder NightsToRipe…
        lines.Add(new("harvest","Erwartete Ernten",  // ↳ Ergänzt new("harvest","Erwartete Ernten"… in lines
            crops.Count==0?"kein Beet bepflanzt":ready>0?$"{ready} {(ready==1?"Beet":"Beete")} erntereif, {units} Stück erwartet":  // ↳ Übergibt crops.Count==0?"kein Beet…
                $"{units} Stück aus {(crops.Count==1?"einem Beet":$"{crops.Count} Beeten")}, reif frühestens in {(nights==1?"einer Nacht":$"{nights} Nächten")}",  // ↳ Ergänzt die Argumente von lines.Add
            losing>0?1:0,  // ↳ Übergibt losing>0?1:0
            (ready>0?"Reife Ware wartet auf die Ernte.":first!=null?$"Zuerst reif: {first.Definition.Name}.":"Noch wächst nichts.")+  // ↳ Übergibt (ready>0?"Reife Ware wartet auf die Ernte…
                (losing>0?$" {losing} von {crops.Count} Beeten verlieren Güte oder Ertrag.":""),  // ↳ Ergänzt die Argumente von lines.Add
            ready>0||crops.Count==0?"harvest":"causes"){Site=ready>0?F.Tiles.First(t=>t.Ready).Id:crops.FirstOrDefault(c=>c.Losing)?.Bed??first?.Id??0});  // ↳ Übergibt ready>0||crops.Count==0?"harvest":"causes"

        string lead=LeadingChain;  // ↳ Initialisiert lead mit LeadingChain
        var chain=Chains().First(c=>c.Key==lead);  // ↳ Initialisiert chain mit Chains().First(c=>c.Key==lead)
        lines.Add(new("weather","Wetterrisiko",chain.State,Math.Clamp(chain.Stage,0,3),chain.Summary,"chain:"+chain.Key));  // ↳ Ergänzt new("weather","Wetterrisiko"… in lines
        return lines;  // ↳ Liefert lines
    }  // ↳ Ende von Overview
}  // ↳ Ende von Valley
