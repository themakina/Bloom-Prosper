using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Jahreszeitenwechsel im Tal (BP-103.18). Am ersten Morgen einer neuen Jahreszeit nennen Hofpost und Talbote die
// Saisonware im Dorf und die Abteilungen, die der Fachmarkt jetzt wieder führt oder bis zu ihrer Saison zurücknimmt.
// Beide Texte lesen nur vorhandene Regeln: den Schritt „Jahreszeit“ der Preisaufschlüsselung und das Sortiment
// des Fachmarkts. Die Meldung bucht nichts und ändert weder Preise noch Bestände.
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Fortlaufende Jahreszeit seit Spielbeginn. Liegen zwischen zwei Beobachtungen mehrere Tage, zählt der Wechsel trotzdem einmal.
    int SeasonRun(int day)=>(Math.Max(1,day)-1)/F.Options.Length;  // ↳ Rechnet wie Farm.Season mit der Länge der Jahreszeit aus den Spielregeln.
    // Saisonware der laufenden Jahreszeit: Kulturen auf den eigenen Beeten zuerst, danach der Katalog in seiner Reihenfolge.
    public IReadOnlyList<string> SeasonCrops(){  // ↳ Liefert die Schlüssel aller Kulturen mit Saison in der laufenden Jahreszeit.
        var own=F.Tiles.Where(t=>t.Crop!="").Select(t=>t.Crop);  // ↳ Was schon wächst, steht vorn, damit der Spieler seine eigene Ware wiedererkennt.
        return own.Concat(Content.Goods.Keys).Distinct()  // ↳ Jede Kultur erscheint nur einmal.
            .Where(k=>Content.Crop(k)&&Content.Goods[k].Season.Contains(F.Season)).ToList();  // ↳ Dieselbe Saisonangabe nutzt der Dorfpreis für den Schritt „Jahreszeit“.
    }  // ↳ Ende von SeasonCrops
    // Aufschlag der Saisonware genau so, wie ihn die Preisaufschlüsselung im Dorf ausweist, etwa „12 % mehr“.
    // Ohne Marktsimulation gibt es keinen solchen Schritt und der Text nennt keine Zahl.
    string SeasonBonus(IReadOnlyList<string> crops){  // ↳ Liest den Aufschlag aus der ersten Kultur mit Marktnotierung.
        if(!F.Options.Market||crops.FirstOrDefault(F.Market.ContainsKey) is not {} key)return "";  // ↳ Ohne Markt oder Notierung entfällt die Zahl.
        string label=Game.PriceSteps(key).FirstOrDefault(s=>s.Label.StartsWith("Jahreszeit +",StringComparison.Ordinal)).Label??"";  // ↳ Nutzt dieselbe Rechnung wie die Preisaufschlüsselung (BP-066.05).
        return label==""?"":label["Jahreszeit +".Length..]+" mehr";  // ↳ Aus „Jahreszeit +12 %“ wird „12 % mehr“.
    }  // ↳ Ende von SeasonBonus
    // Nennt bis zu drei Namen und zählt den Rest: „A, B und C“ oder „A, B, C und 9 weitere“.
    static string Listing(IReadOnlyList<string> names){  // ↳ Hält Hofpost und Talbote kurz genug für Karte und Zeitung.
        if(names.Count<=1)return names.Count==0?"":names[0];  // ↳ Keine oder genau eine Angabe.
        if(names.Count<=3)return string.Join(", ",names.Take(names.Count-1))+" und "+names[^1];  // ↳ Bis zu drei Namen stehen vollständig da.
        return string.Join(", ",names.Take(3))+$" und {names.Count-3} weitere";  // ↳ Längere Listen nennen die ersten drei und zählen den Rest.
    }  // ↳ Ende von Listing
    // Abteilungen des Fachmarkts, die mit dieser Jahreszeit kommen oder gehen. Ganzjährige Abteilungen fehlen hier.
    public (IReadOnlyList<SupplyKind> Back,IReadOnlyList<SupplyKind> Gone) SeasonRange(){  // ↳ Vergleicht das Sortiment der Vorsaison mit dem der laufenden Jahreszeit.
        int now=F.Season,before=(now+3)%4;  // ↳ Die Vorsaison des Frühlings ist der Winter.
        var kinds=Enum.GetValues<SupplyKind>();  // ↳ Alle Abteilungen des Fachmarkts.
        return (kinds.Where(k=>OfferSeasons(k).Contains(now)&&!OfferSeasons(k).Contains(before)).ToList(),  // ↳ Wieder im Regal.
            kinds.Where(k=>!OfferSeasons(k).Contains(now)&&OfferSeasons(k).Contains(before)).ToList());  // ↳ Bis zur nächsten eigenen Saison im Lager.
    }  // ↳ Ende von SeasonRange
    // Ein Satz zum Fachmarkt. Wer zurückgeht, kommt mit der nächsten Jahreszeit seines Sortiments wieder.
    string SeasonShop(){  // ↳ Liefert "" in Jahreszeiten ohne Wechsel im Sortiment.
        var (back,gone)=SeasonRange();  // ↳ Liest Kommen und Gehen.
        string Names(IReadOnlyList<SupplyKind> k)=>Listing(k.Select(x=>x.ToString()).ToList());  // ↳ Die Abteilungen tragen ihre deutschen Namen.
        string text=back.Count>0?$"Neu im Fachmarkt: {Names(back)}.":"";  // ↳ Rückkehr ins Sortiment.
        if(gone.Count>0){  // ↳ Mindestens eine Abteilung verlässt das Regal.
            int next=Enumerable.Range(1,3).Select(i=>(F.Season+i)%4).First(OfferSeasons(gone[0]).Contains);  // ↳ Dieselbe Rechnung nennt der Fachmarkt bei gesperrter Ware.
            text+=(text==""?"":" ")+$"Bis zum {Content.Seasons[next]} fehlen im Fachmarkt {Names(gone)}.";  // ↳ Hängt den Satz zum Zurücknehmen an.
        }  // ↳ Ende von Bedingung gone.Count>0
        return text;  // ↳ Liefert den Satz zum Fachmarkt.
    }  // ↳ Ende von SeasonShop
    // Text der Hofpost am ersten Morgen. Vor „ · “ steht der Titel der Karte, danach Saisonware und Fachmarkt.
    public string SeasonNotice(){  // ↳ Liefert die Meldung zur laufenden Jahreszeit.
        var crops=SeasonCrops();  // ↳ Saisonware der neuen Jahreszeit.
        string bonus=SeasonBonus(crops),names=Listing(crops.Select(k=>Content.Goods[k].Name).ToList());  // ↳ Aufschlag und Namen kommen aus Katalog und Preisrechnung.
        string goods=crops.Count==0?"":bonus==""?$"Saisonware im Dorf: {names}.":$"Saisonware bringt im Dorf {bonus}: {names}.";  // ↳ Ohne Kulturen bleibt nur der Satz zum Fachmarkt.
        string shop=SeasonShop();  // ↳ Satz zum Fachmarkt oder "".
        string body=(goods+" "+shop).Trim();  // ↳ Verbindet beide Sätze.
        return $"{SeasonName} im Tal · "+(body==""?"Ein neuer Abschnitt des Jahres beginnt.":body);  // ↳ Der Titel trägt den Namen der Jahreszeit.
    }  // ↳ Ende von SeasonNotice
    // Kopfzeile des Talboten am ersten Tag einer Jahreszeit. Am ersten Spieltag erscheint noch keine Marktausgabe.
    public string SeasonHeadline(){  // ↳ Liefert "" an allen anderen Tagen.
        if(F.Day<=1||F.Date!=1)return "";  // ↳ Nur am ersten Tag einer neuen Jahreszeit.
        var crops=SeasonCrops();  // ↳ Saisonware der neuen Jahreszeit.
        string start=SeasonName switch{"Frühling"=>"Frühlingsanfang","Sommer"=>"Sommeranfang","Herbst"=>"Herbstanfang",_=>"Winteranfang"};  // ↳ Zusammengesetzte Wörter der Zeitung.
        return crops.Count==0?$"{start} im Tal":$"{start} im Tal · gefragt sind {Listing(crops.Select(k=>Content.Goods[k].Name).ToList())}";  // ↳ Dieselben Namen und dieselbe Reihenfolge wie in der Hofpost.
    }  // ↳ Ende von SeasonHeadline
}  // ↳ Ende von Valley
