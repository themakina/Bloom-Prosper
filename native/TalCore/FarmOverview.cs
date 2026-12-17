using Bloom;
namespace Tal;

// Betriebsübersicht (BP-106.02). Eine Zeile je Bereich mit Zustand, Stufe von 0 (ruhig) bis 3 (dringend),
// Ursache in einem Satz und dem Ziel, zu dem ein Klick führt. Die Übersicht liest nur, was die Bereiche
// selbst rechnen: Kassenprognose, Wasserbilanz, Personal, offene Aufträge, Lieferungen, Lager, Ernte und
// Wirkungsketten. Sie verändert keinen Spielstand.
public sealed record OverviewLine(string Key,string Title,string Value,int Level,string Cause,string Target);

public sealed partial class Valley
{
    // Ziele, die der Client kennt. Wirkungsketten tragen ihren Namen hinter "chain:", auch eine später hinzukommende Kette.
    static readonly string[] overviewPlaces=["finance","staff","tasks","freight","store","harvest","plants","causes"];
    public bool OverviewTarget(string target)=>overviewPlaces.Contains(target)||Chains().Any(c=>target=="chain:"+c.Key);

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
        lines.Add(new("plants","Kritische Pflanzen",critical==0?"keine":$"{critical} Beete",critical==0?0:frost+soggy>0?2:1,
            critical==0?"Kein Beet braucht jetzt Wasser, Vlies oder Abfluss.":
                string.Join(", ",new[]{thirsty>0?$"{thirsty} brauchen Wasser":"",frost>0?$"{frost} erfrieren heute Nacht":"",soggy>0?$"{soggy} stehen im Wasser":""}.Where(x=>x!=""))+".",
            frost>0?"chain:frost":soggy>0?"chain:wet":"plants"));

        var crew=S.Staff?.Crew.Where(w=>!w.Left).ToList()??[];
        int duty=crew.Count(w=>w.OnDuty),away=crew.Count(w=>Absent(w,F.Day));
        lines.Add(new("staff","Personal",crew.Count==0?"niemand angestellt":$"{duty} im Dienst, {away} abwesend, {crew.Count} angestellt",
            away>0?1:0,crew.Count==0?"Alle Arbeit macht der Hof selbst.":away>0?$"{away} von {crew.Count} fehlen heute.":"Alle Angestellten sind verfügbar.","staff"));

        var open=OpenStaffTasks();
        int kept=open.Count(t=>!t.Wanted);
        lines.Add(new("tasks","Offene Aufträge",$"{open.Count} offen",kept>0?1:0,
            kept>0?$"{kept} davon übernimmt das Personal nicht von selbst.":open.Count>0?"Das Personal kann alle offenen Aufträge übernehmen.":"Nichts wartet auf eine Hand.","tasks"));

        var road=OnTheRoad;
        var gap=ShortageOn(F.Day);
        lines.Add(new("freight","Lieferungen",road.Count==0?"keine unterwegs":$"{road.Count} unterwegs, nächste an Tag {road.Min(x=>x.Due)}",
            gap!=null?1:0,gap!=null?"Ein Lieferant liefert heute wegen eines Engpasses nicht.":road.Count>0?"Die Ware kommt zum genannten Morgen.":"Keine Bestellung ist offen.","freight"));

        int stock=Stock,room=Capacity;
        int share=room>0?stock*100/room:100;
        lines.Add(new("store","Lager",$"{stock} von {room} Plätzen belegt",share>=90?2:share>=75?1:0,
            share>=90?"Das Lager ist fast voll. Verkaufen oder verarbeiten schafft Platz.":share>=75?"Das Lager füllt sich.":"Im Lager ist Platz.","store"));

        // Erwartete Stück aus derselben Rechnung wie die Seite Ursachen. Reife Beete führen zur Ernte, sonst führt
        // die Zeile zu den Ursachen. Verliert ein Beet Güte oder Ertrag, ist die Zeile zu beachten.
        var crops=CropCauses();
        int ready=F.Tiles.Count(t=>t.Ready),units=crops.Sum(c=>c.Units),losing=crops.Count(c=>c.Losing);
        lines.Add(new("harvest","Erwartete Ernten",
            crops.Count==0?"kein Beet bepflanzt":ready>0?$"{ready} Beete erntereif, {units} Stück erwartet":$"{units} Stück aus {crops.Count} Beeten erwartet",
            losing>0?1:0,
            (ready>0?"Reife Ware wartet auf die Ernte.":crops.Count>0?"Noch reift nichts aus.":"Noch wächst nichts.")+
                (losing>0?$" {losing} von {crops.Count} Beeten verlieren Güte oder Ertrag.":""),
            ready>0||crops.Count==0?"harvest":"causes"));

        string lead=LeadingChain;
        var chain=Chains().First(c=>c.Key==lead);
        lines.Add(new("weather","Wetterrisiko",chain.State,Math.Clamp(chain.Stage,0,3),chain.Summary,"chain:"+chain.Key));
        return lines;
    }
}
