using Bloom;  // ↳ Nutzt Ergebnisse, Geldbeträge und den Spielkern.
using static Bloom.Result;  // ↳ Kurzform für Zusage und Ablehnung.
namespace Tal;  // ↳ Ordnet die Nachbarhöfe dem Tal zu.

// BP-086.02 · Nachbarhöfe am Markt, erste Stufe der Konkurrenz. Mit der laufenden Börse im Tal wirtschaften Hof Lindenau,
// Gärtnerei Sonnenhang und Bachwiesenhof auch ohne Bloom World nach der Kernregel: Jeden Morgen sät jeder freie Betrieb
// die Saisonkultur seines eigenen Sortiments, die nach heutigem Marktgebot, Saatgut und Anbautagen am meisten bringt, und
// bietet die Ernte mit eigener Preisgrenze am Regionalmarkt an (NeighbourFarms.cs). Lieferungen erhöhen dort das Angebot
// und senken den Marktpreis der Ware über denselben Preisweg wie eigene Verkäufe (Game.Price, Quote.Supply). Saatgut
// bezahlt jeder Betrieb aus seiner eigenen Kasse aus Startkapital und Erlösen, nie aus der Hofkasse. Im Modus Täglich
// automatisch führt Bloom World die Betriebe wie bisher und das lokale Modell darf die Kulturwahl einmal am Tag ändern.

// Eine angekündigte Partie am Regionalmarkt: Betrieb, Ware, frühester Tag, Menge, ob sie schon gelagert wird, und der
// heutige Marktpreis der Güte A vor und nach dieser Menge. Die Wirkung ist mit dem heutigen Markt gerechnet, kein
// Preisversprechen für den Liefertag.
public sealed record RivalArrival(int Farm,string Crop,int Day,int Units,bool Stored,decimal Now,decimal After)  // ↳ Nur für Fenster und Proben, nie gespeichert.
{  // ↳ Beginn von RivalArrival
    public int Change=>Now<=0?0:(int)Math.Round((After-Now)*1000/Now,MidpointRounding.AwayFromZero);  // ↳ Preiswirkung in Promille, negativ bei sinkendem Preis.
}  // ↳ Ende von RivalArrival

public sealed partial class Valley  // ↳ Erweitert das Tal um die Nachbarhöfe am Markt.
{  // ↳ Beginn von Valley
    // Die Nachbarhöfe sind am Markt, solange die Börse läuft, der Spieler sie zulässt und die Marktpreise beweglich sind.
    public bool RivalsOn=>S.Tape is {Paused:false,Rivals:true}&&F.Options.Market;  // ↳ Grundlage für Kernregel, Fenster und Proben.
    // Die Kernregel führt die Betriebe, solange Bloom World sie nicht selbst im Modus Täglich automatisch führt.
    public bool RivalRule=>RivalsOn&&Policy("world") is not {Mode:Assistance.Autonomous,CanOrder:true};  // ↳ Mit Modellfreigabe bleibt alles wie in BP-086.01.
    // Liefern und Anbieten am Regionalmarkt: am Markt der Börse oder unter Bloom World.
    public bool NeighboursAct=>RivalsOn||Policy("world") is {Mode:Assistance.Autonomous,CanOrder:true};  // ↳ Gemeinsame Freigabe für Tageswechsel und Saatplan.
    // Startkapital je Betrieb: Mengenbetrieb, Premiumgärtnerei, Wettbewerbshof.
    public static decimal RivalStart(int id)=>id switch{0=>400m,1=>600m,_=>500m};  // ↳ Feste Beträge, nicht gespeichert.
    // Saatgut einer Partie: Katalogpreis der Saat anteilig nach Erntemenge, wie in der Preisprobe der Betriebe.
    internal static decimal SeedCost(string crop,int units)=>Euro.Round(Content.Goods[crop].Seed*units/Math.Max(1,Content.Goods[crop].Yield));  // ↳ Eine Rechnung für Kasse, Vergleich und Anzeige.
    // Kasse eines Betriebs: Startkapital plus bezahlte Lieferungen minus Saatgut, mit Betriebsbuch dazu Kapital der
    // Nachfolgen und Kredit, abzüglich Tilgung und Betriebskosten (BP-086.03).
    public static decimal RivalCash(NeighbourFarm farm)=>RivalStart(farm.Id)+farm.Earned-farm.Spent+  // ↳ Nie unter null, weil Kosten und Saatgut nur mit Kasse oder Kreditrahmen bezahlt werden.
        (farm.Firm is {} f?f.Equity+f.Borrowed-f.Repaid-f.Costs+f.GateIncome:0);  // ↳ Ohne Betriebsbuch wie in BP-086.02, mit Erlös am Hoftor (BP-086.03).
    // Eigenes Sortiment eines Betriebs, für Fenster und Proben.
    public static IReadOnlyList<string> RivalCrops(int id)=>Estates[id].Crops;  // ↳ Dieselbe Liste wie in der Kulturwahl.
    // Ausrichtung je Betrieb in Worten, aus den festen Preisfaktoren von NeighbourPrice.
    public static string RivalStrategy(int id)=>id switch{  // ↳ Für Fenster und Hofsuche.
        0=>"Menge · bietet 8 % unter dem Anbaukurs an",  // ↳ Faktor 0,92.
        1=>"Premium · verlangt 6 % über dem Anbaukurs",  // ↳ Faktor 1,06, lagert lieber, als billig zu verkaufen.
        _=>"Wettbewerb · bietet knapp unter dem Kurs an"};  // ↳ Faktor 0,98.

    // Legt die drei Betriebe beim ersten Morgen mit Nachbarhöfen an. Ältere Höfe mit Bloom World behalten ihre Betriebe.
    void OpenRivals(){  // ↳ Läuft vor den Lieferungen des Tages.
        if(!RivalsOn)return;  // ↳ Ohne Börse oder angehalten bleibt der Spielstand unverändert.
        var book=S.Intelligence??=new();  // ↳ Die Betriebe stehen wie bisher im Buch von Bloom Intelligence.
        book.Farms??=Enumerable.Range(0,NeighbourFarm.Count).Select(n=>new NeighbourFarm{Id=n}).ToList();  // ↳ Dieselben drei Betriebe wie unter Bloom World.
        if(book.Farms.Any(f=>f.Firm==null))foreach(var farm in book.Farms)farm.Firm??=FoundRivalFirm(farm);  // ↳ Betriebsbuch ab heute, ältere Höfe mit ihrem bisherigen Erlös und Saatgut (BP-086.03).
    }  // ↳ Ende von OpenRivals

    // Kernregel am Morgen nach den Lieferungen: Jeder freie Betrieb gewichtet seine Saisonkulturen nach seiner Reaktion
    // auf deine Verkäufe der letzten 14 Tage und die Lage im Tal (BP-086.03) und sät unter den drei besten die erste
    // lohnende, die Kasse und Kreditrahmen bezahlen. Ohne lohnende Kultur ruht seine Fläche höchstens einen Tag und
    // wartet danach auf einen lohnenden Anbau.
    void RivalMorning(){  // ↳ Läuft nach Börse und Tagesentscheidungen, vor der Hofpost des neuen Tages.
        if(!RivalRule||S.Intelligence?.Farms is not {} farms)return;  // ↳ Unter Bloom World plant der Tagesentscheid wie bisher.
        var played=PlayerCropSales();  // ↳ Deine verkauften Feldfrüchte der letzten 14 Tage, für alle Höfe gleich.
        foreach(var farm in farms){  // ↳ Feste Reihenfolge, damit gleiche Höfe gleiche Spielstände schreiben.
            if(farm.Plan!=null||farm.Answer is {Left:>0}||farm.Rest==F.Day||farm.Firm is {Closed:>0})continue;  // ↳ Feld belegt, Partie auf Lager, heute schon geruht oder aufgegeben.
            int units=HarvestUnits(farm);decimal room=RivalCash(farm)+(farm.Firm?.Room??0);var rates=SeasonRates(farm).ToArray();  // ↳ Partiemenge, Kasse mit freiem Kreditrahmen und heutige Bewertung.
            RegionalChoice? Pick(Func<string,decimal> weigh)=>rates.OrderByDescending(c=>c.Score*weigh(c.Key)).ThenBy(c=>c.Key,StringComparer.Ordinal).Take(3)  // ↳ Drei beste Kulturen nach dem Gewicht.
                .FirstOrDefault(c=>c.Price>0&&SeedCost(c.Key,units)<=room);  // ↳ Beste Kultur mit positivem Wert je Stück, die der Betrieb bezahlen kann.
            var (stance,target,weigh)=RivalReaction(farm,played);  // ↳ Preiskampf, Ausweichen, knappe Ware oder eigener Plan.
            var pick=Pick(weigh);var own=stance==RivalStance.Calm?pick:Pick(_=>1m);  // ↳ Wahl mit Reaktion und Wahl nach eigenem Plan wie in BP-086.02.
            bool real=stance switch{  // ↳ Die Reaktion zählt nur, wenn sie die Aussaat bestimmt.
                RivalStance.Fight=>pick?.Key==target,  // ↳ Preiskampf nur mit deiner Ware im Feld.
                RivalStance.Niche=>own!=null&&played.GetValueOrDefault(own.Key)>=RivalFirm.Lead&&pick!=null&&pick.Key!=own.Key,  // ↳ Ohne Reaktion hätte die Gärtnerei deine Ware gesät.
                RivalStance.Scarcity=>pick!=null&&weigh(pick.Key)>1m,_=>false};  // ↳ Knappe oder gefragte Ware im Feld.
            if(stance==RivalStance.Niche)target=own?.Key??"";  // ↳ Ausgewichen wird der Ware, die der Hof sonst gesät hätte.
            if(stance==RivalStance.Scarcity)target=pick?.Key??"";  // ↳ Die gesäte knappe Ware.
            RivalStanceNote(farm,real?stance:RivalStance.Calm,real?target:"",played,pick?.Key??"");  // ↳ Reaktion im Betriebsbuch, ein Wechsel kommt in die Hofpost.
            if(pick!=null&&RivalCover(farm,SeedCost(pick.Key,units)))PlanNeighbour(farm,pick.Key);  // ↳ Saatgut aus Kasse oder Kredit, derselbe Fachbefehl wie unter Bloom World.
            else if(!farm.Rested)PlanNeighbour(farm,NeighbourSeason.Fallow);  // ↳ Ein Ruhetag, danach wartet der Betrieb auf einen lohnenden Anbau.
        }  // ↳ Ende der Betriebe
    }  // ↳ Ende von RivalMorning

    // Schalter im Fenster „Nachbarhöfe am Markt“. Felder, Lager und Kassen bleiben erhalten.
    public Result SetRivals(bool on){  // ↳ Lässt die Nachbarhöfe zu oder hält sie an.
        if(S.Tape is not {} t)return No("Ohne Börse im Tal wirtschaften die Nachbarhöfe nur unter Bloom World.");  // ↳ Ältere Höfe ohne Börse.
        if(t.Rivals==on)return No(on?"Die Nachbarhöfe sind schon am Markt.":"Die Nachbarhöfe sind schon angehalten.");  // ↳ Keine doppelte Umstellung.
        t.Rivals=on;Revision++;  // ↳ Kennzeichnet die Änderung für Spielstand und Fenster.
        return Yes(on?"Nachbarhöfe am Markt zugelassen. Sie säen und liefern ab morgen früh.":  // ↳ Nennt den Zeitpunkt der Wirkung.
            "Nachbarhöfe angehalten. Ab morgen säen und liefern sie nicht mehr, Felder, Lager und Kassen bleiben.");  // ↳ Nichts geht verloren.
    }  // ↳ Ende von SetRivals

    // Angekündigte Partien aller Betriebe, früheste zuerst. Eine gelagerte Partie bietet der Betrieb morgen früh erneut an.
    public IReadOnlyList<RivalArrival> RivalArrivals(){  // ↳ Für Fenster und Proben.
        var list=new List<RivalArrival>();  // ↳ Höchstens eine Partie je Betrieb.
        foreach(var farm in Neighbours){  // ↳ Alle drei Betriebe.
            var (crop,units,day,stored)=farm.Answer is {Left:>0} stock?(stock.Crop,stock.Units,F.Day+1,true):  // ↳ Gelagerte Partie zuerst.
                farm.Plan is {} plan?(plan.Crop,plan.Units,Math.Max(plan.Due,F.Day+1),false):("",0,0,false);  // ↳ Nach einer Pause frühestens morgen.
            if(crop==""||!F.Market.ContainsKey(crop))continue;  // ↳ Ohne Partie keine Ankündigung.
            list.Add(new(farm.Id,crop,day,units,stored,Game.Price(crop),Game.Price(crop,1,units)));  // ↳ Preis vor und nach der Menge über den Preisweg des Markts.
        }  // ↳ Ende der Betriebe
        return list.OrderBy(a=>a.Day).ThenBy(a=>a.Farm).ToArray();  // ↳ Früheste Lieferung zuerst.
    }  // ↳ Ende von RivalArrivals

    // Zeile zu Feld oder Lager eines Betriebs.
    public string RivalField(NeighbourFarm farm){  // ↳ Für Fenster und Proben.
        if(farm.Firm is {Closed:>0} shut)return $"Aufgegeben · Nachfolge ab Tag {shut.Closed+RivalFirm.Handover}";  // ↳ Weder Feld noch Lager (BP-086.03).
        if(farm.Answer is {Left:>0} stock)return $"Lager · {stock.Units} × {Content.Goods[stock.Crop].Name} · Preisgrenze {Euro.Show(stock.Ask)}";  // ↳ Zurückgehaltene Partie mit dem Stückpreis, unter dem der Betrieb nicht verkauft.
        if(farm.Plan is {} plan)return $"Feld · {plan.Units} × {Content.Goods[plan.Crop].Name} · {(plan.OwnPrice?"Angebot":"Lieferung")} an Tag {Math.Max(plan.Due,F.Day+1)}";  // ↳ Laufender Anbau.
        if(farm.Rest==F.Day)return "Feld ruht heute, kein Erlös";  // ↳ Ruhetag.
        return Estates[farm.Id].Crops.Any(k=>Content.Crop(k)&&Content.Goods[k].Season.Contains(F.Season))?"Feld frei · wartet auf einen lohnenden Anbau":  // ↳ Saisonkulturen vorhanden, aber nicht lohnend oder angehalten.
            $"Feld frei · keine Kultur im {SeasonName}";  // ↳ Das eigene Sortiment hat in dieser Jahreszeit nichts.
    }  // ↳ Ende von RivalField
    // Zeile zum letzten bezahlten Verkauf.
    public string RivalSale(NeighbourFarm farm)=>farm.Book?.Sales is {Count:>0} sales?  // ↳ Neuester Beleg zuerst.
        $"Zuletzt Tag {sales[0].Day} · {sales[0].Units} × {Content.Goods[sales[0].Crop].Name} für {Euro.Show(sales[0].Paid)}":  // ↳ Tatsächlich gezahlter Betrag.
        farm.Deliveries>0?$"Zuletzt Tag {farm.LastDay} · {Content.Goods[farm.Last].Name}":"Noch kein Verkauf am Regionalmarkt";  // ↳ Ältere Höfe ohne Einzelbeleg.
    // Zeile zur Kasse.
    public static string RivalMoney(NeighbourFarm farm)=>$"Kasse {Euro.Show(RivalCash(farm))} · Erlös {Euro.Show(farm.Earned)} · Saatgut {Euro.Show(farm.Spent)}"+  // ↳ Startkapital plus Erlös minus Saatgut.
        (farm.Firm is {} f?$" · Kosten {Euro.Show(f.Costs)}"+(f.Loan>0?$" · Kredit {Euro.Show(f.Loan)}":""):"");  // ↳ Mit Betriebsbuch auch Pacht, Löhne, Lager, Zinsen und offener Kredit (BP-086.03).
    // Wirkung einer Partie in Worten, mit dem heutigen Markt gerechnet.
    public static string RivalEffect(RivalArrival a)=>a.Now==a.After?"Preis bleibt":$"{Euro.Show(a.Now)} → {Euro.Show(a.After)}";  // ↳ Für Fenster und Proben.
}  // ↳ Ende von Valley
