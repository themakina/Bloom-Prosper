using Bloom;
namespace Tal;

// Betriebsübersicht (BP-106.02). Eine Zeile je Bereich mit Zustand, Stufe von 0 (ruhig) bis 3 (dringend),
// Ursache in einem Satz und dem Ziel, zu dem ein Klick führt. Die Übersicht liest nur, was die Bereiche
// selbst rechnen: Kassenprognose, Wasserbilanz, Personal, offene Aufträge, Lieferungen, Lager, Ernte und
// Wirkungsketten. Sie verändert keinen Spielstand. Nennt eine Zeile ein einzelnes Beet, einen Baum oder den Stall,
// trägt sie dessen Nummer in Site, nennt sie eine Person, deren Schlüssel in Person. Ein zweiter Klick führt dorthin.
public sealed record OverviewLine(string Key,string Title,string Value,int Level,string Cause,string Target){
    public int Site {get;init;}
    public string Person {get;init;}="";
}

public sealed partial class Valley
{
    // Ziele, die der Client kennt. Wirkungsketten tragen ihren Namen hinter "chain:", auch eine später hinzukommende Kette.
    static readonly string[] overviewPlaces=["finance","staff","tasks","freight","deal","store","harvest","plants","causes"];
    public bool OverviewTarget(string target)=>overviewPlaces.Contains(target)||Chains().Any(c=>target=="chain:"+c.Key);

    // Nächte, die ein wachsendes Beet noch bis zur Reife braucht. Ein Beet wächst nur in Nächten mit genug Wasser
    // und ohne Wachstumspause (Core/Cultivation.cs), daher ist das die früheste Reife. Reife und leere Beete: 0.
    public static int NightsToRipe(Tile t)=>t.Crop==""||t.Ready?0:t.Definition.Days-t.Age;
    // Das wachsende Beet, das als erstes reif wird; bei gleicher Zahl der Nächte das mit der kleineren Nummer.
    public Tile? FirstRipening()=>F.Tiles.Where(t=>t.Crop!=""&&!t.Ready).OrderBy(NightsToRipe).ThenBy(t=>t.Id).FirstOrDefault();

    public IReadOnlyList<OverviewLine> Overview(){
        var lines=new List<OverviewLine>();

        var forecast=Forecast();
        if(forecast.Short is {} low)
            lines.Add(new("cash","Zahlungsfähigkeit",Euro.Show(F.Money),3,
                $"Die Kassenprognose sieht die Kasse an Tag {low.Day} mit {Euro.Show(low.Low)} im Minus.","finance"));
        else
            lines.Add(new("cash","Zahlungsfähigkeit",Euro.Show(F.Money),0,
                $"Die Kassenprognose bleibt bis Tag {forecast.Last} im Plus.","finance"));

        var (need,supply)=WaterBalance;
        lines.Add(new("water","Wasser",$"{supply:0.##} l verfügbar, {need:0.##} l Bedarf",need>supply?2:0,
            need>supply?$"Den Beeten fehlen {need-supply:0.##} l.":"Der Vorrat deckt den Bedarf der Beete.","chain:drought"));

        int thirsty=F.Tiles.Count(Thirsty),frost=F.Tiles.Count(FrostThreat),soggy=F.Tiles.Count(t=>Waterlogged(t));
        int critical=F.Tiles.Count(t=>Thirsty(t)||FrostThreat(t)||Waterlogged(t));
        // Das dringendste Beet: Frost vor Staunässe vor Durst.
        var worst=F.Tiles.FirstOrDefault(FrostThreat)??F.Tiles.FirstOrDefault(t=>Waterlogged(t))??F.Tiles.FirstOrDefault(Thirsty);
        lines.Add(new("plants","Kritische Pflanzen",critical==0?"keine":$"{critical} Beete",critical==0?0:frost+soggy>0?2:1,
            critical==0?"Kein Beet braucht jetzt Wasser, Vlies oder Abfluss.":
                string.Join(", ",new[]{thirsty>0?$"{thirsty} brauchen Wasser":"",frost>0?$"{frost} erfrieren heute Nacht":"",soggy>0?$"{soggy} stehen im Wasser":""}.Where(x=>x!=""))+".",
            frost>0?"chain:frost":soggy>0?"chain:wet":"plants"){Site=worst?.Id??0});

        // Aufträge aus derselben Liste wie im Fenster Personal: in Arbeit ist, was jemand hält (auch du), blockiert, was
        // das Personal nach Pflegeplan oder Vorbehalt nicht von selbst übernimmt, alles Übrige wartet.
        var open=OpenStaffTasks();
        int running=open.Count(t=>t.Holder!=""),blocked=open.Count(t=>t.Holder==""&&!t.Wanted),waiting=open.Count-running-blocked;
        var crew=S.Staff?.Crew.Where(w=>!w.Left).ToList()??[];
        int duty=crew.Count(w=>w.OnDuty),away=crew.Count(w=>Absent(w,F.Day)),busy=crew.Count(w=>w.OnDuty&&w.Body.Jobs.Count>0);
        // Die Person, um die es geht: wer heute fehlt, sonst wer im Dienst ohne Arbeit ist, während Aufträge warten.
        var who=crew.FirstOrDefault(w=>Absent(w,F.Day))??(waiting>0?crew.FirstOrDefault(w=>w.OnDuty&&w.Body.Jobs.Count==0):null);
        lines.Add(new("staff","Personal",crew.Count==0?"niemand angestellt":$"{duty} im Dienst, davon {busy} beschäftigt, {away} abwesend",
            away>0?1:0,crew.Count==0?"Alle Arbeit macht der Hof selbst.":away>0?$"{away} von {crew.Count} fehlen heute.":
                duty>busy&&waiting>0?$"{duty-busy} im Dienst ohne Arbeit, {waiting} Aufträge warten.":"Alle Angestellten sind verfügbar.","staff"){Person=who?.Key??""});

        var stuck=open.FirstOrDefault(t=>t.Holder==""&&!t.Wanted);
        lines.Add(new("tasks","Offene Aufträge",open.Count==0?"keine offen":$"{running} in Arbeit, {waiting} warten, {blocked} blockiert",blocked>0?1:0,
            stuck!=null?$"{stuck.Title}: {stuck.Kept}."+(blocked>1?$" Dazu {blocked-1} weitere.":""):
                waiting>0?(crew.Count==0?"Ohne Personal erledigst du die Aufträge selbst.":"Das Personal kann alle wartenden Aufträge übernehmen."):
                running>0?"Alle offenen Aufträge sind in Arbeit.":"Nichts wartet auf eine Hand.",
            "tasks"){Site=(stuck??open.FirstOrDefault(t=>t.Holder==""))?.Site??0});

        // Lieferungen in beide Richtungen: Bestellungen beim Fachmarkt und die nächste Lieferung aus dem Liefervertrag
        // (BP-066.06). Fehlt für sie in höchstens DealLead Tagen Ware in der Vertragsgüte, ist die Zeile zu beachten, wenn
        // die Beete die fehlenden Stück bis zum Liefertag reif tragen (DealGrowing, früheste Reife), sonst wichtig, denn
        // dann kostet die Lieferung die Vertragsstrafe. Das geht dem Engpass eines Lieferanten vor und führt zum Vertrag.
        var road=OnTheRoad;
        var gap=ShortageOn(F.Day);
        var deal=S.Deal;
        int dealLeft=deal==null?0:Math.Max(0,deal.Next-F.Day),dealMissing=deal==null?0:deal.Units-DealStock(deal.K,deal.Grade);
        bool dealShort=deal!=null&&dealLeft<=DealLead&&dealMissing>0;
        int dealRipe=dealShort?DealGrowing(deal!.K,deal.Grade,deal.Next):0;
        string dealWhen=dealLeft==0?"heute Abend":dealLeft==1?"morgen":$"in {dealLeft} Tagen",dealGood=deal==null?"":Content.Goods[deal.K].Name;
        string freight=dealShort?$"Für die Vertragslieferung {dealWhen} fehlen {dealMissing} {dealGood}, "+
                (dealRipe>=dealMissing?$"bis dahin reifen auf den Beeten {dealRipe}.":$"sonst kostet sie {Euro.Show(deal!.Penalty)} Strafe."):
            gap!=null?"Ein Lieferant liefert heute wegen eines Engpasses nicht.":road.Count>0?"Die Ware kommt zum genannten Morgen.":
            deal==null?"Keine Bestellung ist offen.":dealMissing<=0?"Die Ware für die Vertragslieferung liegt bereit.":
            $"Für die Vertragslieferung {dealWhen} fehlen noch {dealMissing} {dealGood}.";
        lines.Add(new("freight","Lieferungen",(road.Count==0?"keine unterwegs":$"{road.Count} unterwegs, nächste an Tag {road.Min(x=>x.Due)}")+
                (deal!=null?$", Vertragslieferung an Tag {deal.Next}":""),
            dealShort?(dealRipe>=dealMissing?1:2):gap!=null?1:0,freight,dealShort?"deal":"freight"));

        // Lager mit Belegung und Verderb. Was heute Nacht verdirbt, zählt die Kassenprognose aus Haltbarkeit und laufender
        // Kühlung (ForecastDay.Expiring), dieselbe Rechnung wie der Tagesabschluss. Verderb geht der Belegung vor.
        int stock=Stock,room=Capacity,spoil=forecast.Days[0].Expiring;
        int share=room>0?stock*100/room:100;
        lines.Add(new("store","Lager",$"{stock} von {room} Plätzen belegt",Math.Max(share>=90?2:share>=75?1:0,spoil>0?1:0),
            spoil>0?$"{spoil} Stück verderben heute Nacht. Verkaufen, verarbeiten oder kühlen rettet sie.":
            share>=90?"Das Lager ist fast voll. Verkaufen oder verarbeiten schafft Platz.":share>=75?"Das Lager füllt sich.":"Im Lager ist Platz.","store"));

        // Erwartete Stück aus derselben Rechnung wie die Seite Ursachen. Reife Beete führen zur Ernte, sonst führt
        // die Zeile zu den Ursachen. Verliert ein Beet Güte oder Ertrag, ist die Zeile zu beachten. Reift noch nichts,
        // nennt die Zeile das Beet, das als erstes reif wird, und die Nächte bis dahin (siehe FirstRipening).
        var crops=CropCauses();
        int ready=F.Tiles.Count(t=>t.Ready),units=crops.Sum(c=>c.Units),losing=crops.Count(c=>c.Losing);
        var first=FirstRipening();
        int nights=first==null?0:NightsToRipe(first);
        lines.Add(new("harvest","Erwartete Ernten",
            crops.Count==0?"kein Beet bepflanzt":ready>0?$"{ready} {(ready==1?"Beet":"Beete")} erntereif, {units} Stück erwartet":
                $"{units} Stück aus {(crops.Count==1?"einem Beet":$"{crops.Count} Beeten")}, reif frühestens in {(nights==1?"einer Nacht":$"{nights} Nächten")}",
            losing>0?1:0,
            (ready>0?"Reife Ware wartet auf die Ernte.":first!=null?$"Zuerst reif: {first.Definition.Name}.":"Noch wächst nichts.")+
                (losing>0?$" {losing} von {crops.Count} Beeten verlieren Güte oder Ertrag.":""),
            ready>0||crops.Count==0?"harvest":"causes"){Site=ready>0?F.Tiles.First(t=>t.Ready).Id:crops.FirstOrDefault(c=>c.Losing)?.Bed??first?.Id??0});

        string lead=LeadingChain;
        var chain=Chains().First(c=>c.Key==lead);
        lines.Add(new("weather","Wetterrisiko",chain.State,Math.Clamp(chain.Stage,0,3),chain.Summary,"chain:"+chain.Key));
        return lines;
    }
}
