namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// BP-012.04 · Wünsche aus den Nachbardörfern. In jeder Woche hat in gut der Hälfte der Dörfer und fast immer in der
// Kleinstadt jemand einen Wunsch: eine Warengruppe, eine Menge und einen Anlass, etwa Eier für die Kirmes. Wer bis Sonntag
// in einem Gang mindestens so viele Stück dieser Gruppe hinbringt, bekommt für genau diese Stück ein Viertel mehr. Der Wunsch
// folgt fest aus Startwert, Ort und Woche wie alles an den Nachbarorten, der Spielstand hält nur fest, welche Wünsche erfüllt
// sind (TownVisit.Granted in TownTrade.cs). Ein unerfüllter Wunsch kostet nichts, in der nächsten Woche kommt ein neuer.

// Ein Wunsch der Woche: Woche ab dem ersten Spieltag, Warengruppe, Stück, wer ihn hat und warum. Erzeugt, nicht gespeichert.
public sealed record TownWish(int Week,string Group,int Units,Townsfolk Person,string Reason)  // ↳ Für Kern, Fenster und Proben.
{  // ↳ Beginn von TownWish
    public int First=>Week*7+1;  // ↳ Montag der Woche, Tag 1 ist ein Montag.
    public int Due=>Week*7+7;  // ↳ Sonntag der Woche, der letzte Tag für den Wunsch.
}  // ↳ Ende von TownWish

// Erzeugung und Texte der Wünsche ohne Spielstand.
public static class TownWishes  // ↳ Katalog und Würfe.
{  // ↳ Beginn von TownWishes
    public const decimal Bonus=1.25m;  // ↳ Ein Viertel mehr für jedes gewünschte Stück.
    public const float VillageOdds=.55f,TownOdds=.8f;  // ↳ Anteil der Wochen mit Wunsch im Dorf und in der Stadt.
    // Woche eines Spieltags, Tag 1 bis 7 ist Woche 0.
    public static int Week(int day)=>Math.Max(0,day-1)/7;  // ↳ Wie Workforce.Weekday mit Montag als erstem Tag.

    // Anlässe je Warengruppe, in der Ich-Form der Person. Neue Sätze nur hinten anfügen, sonst ändern sich Wünsche in
    // vorhandenen Spielständen.
    public static readonly IReadOnlyDictionary<string,string[]> Reasons=new Dictionary<string,string[]>{  // ↳ Vier Anlässe je Gruppe.
        ["gemuese"]=["Für das Erntedankfest kochen wir eine große Suppe.","Am Wochenende feiert eine Hochzeitsgesellschaft bei uns.",  // ↳ Feste.
            "Die Schulküche braucht frisches Gemüse für die Kinder.","Meine Gäste wollen leichte Kost vom Land."],  // ↳ Alltag.
        ["obst"]=["Ich backe Kuchen für das Gemeindefest.","Die Kinder wünschen sich Obst für den Wandertag.",  // ↳ Feste und Ausflug.
            "Für die Kirmes setze ich eine Bowle an.","Meine Mutter hat Geburtstag, sie liebt frisches Obst."],  // ↳ Feier.
        ["blumen"]=["Am Sonntag ist Taufe in der Kirche.","Für die Hochzeit am Samstag fehlt noch der Tischschmuck.",  // ↳ Feste.
            "Das Grab meiner Eltern soll schön aussehen.","Der Gesangverein feiert Jubiläum, wir schmücken den Saal."],  // ↳ Andenken und Verein.
        ["eier"]=["Für die Kirmes backe ich Kuchen für das halbe Dorf.","Meine eigenen Hühner legen gerade nicht.",  // ↳ Backen und Not.
            "Zum Frühstück meiner Gäste gehören frische Eier.","Für die Nudeln zum Dorffest brauche ich viele Eier."],  // ↳ Gäste und Fest.
        ["milch"]=["Im Kindergarten soll es frische Milch geben.","Für den Käsekuchen zum Pfarrfest fehlt mir Quark.",  // ↳ Kinder und Fest.
            "Bei uns gehen Milchkaffee und Kuchen gerade gut.","Meine Enkel sind zu Besuch und trinken Milch wie Wasser."],  // ↳ Café und Besuch.
        ["honig"]=["Gegen die Erkältung im Haus hilft Honig am besten.","Für die Lebkuchen brauche ich Honig.",  // ↳ Heilmittel und Backen.
            "In der Kapelle fehlen Kerzen für die Andacht.","Zum Tee für die Kurgäste gehört Honig vom Land."],  // ↳ Kirche und Gäste.
        ["fisch"]=["Am Freitag gibt es bei uns Fisch.","Die Gäste fragen nach Fisch aus der Gegend.",  // ↳ Brauch und Gäste.
            "Zum Fischessen des Anglervereins fehlt uns Fang.","Mein Vater wird achtzig und wünscht sich Fisch."],  // ↳ Verein und Feier.
        ["glas"]=["Für den Basar der Landfrauen brauche ich Eingemachtes.","Im Laden fragen die Leute nach Gläsern vom Hof.",  // ↳ Basar und Kundschaft.
            "Der Winter wird lang und die Vorratskammer ist leer.","Ich packe Körbe als Geschenk für die Nachbarn."],  // ↳ Vorrat und Geschenk.
        ["wild"]=["Ich setze einen Likör aus Wildfrüchten an.","Für die Kräuterführung brauche ich etwas aus dem Wald.",  // ↳ Likör und Führung.
            "Aus Wildfrüchten mache ich Tee und Saft für den Winter.","Die Gäste wollen schmecken, was in den Wäldern wächst."],  // ↳ Vorrat und Gäste.
        ["wolle"]=["Für den Winter stricke ich Pullover für die Enkel.","Wir weben Decken für das neue Gasthaus.",  // ↳ Stricken und Weben.
            "Der Handarbeitskreis trifft sich am Donnerstag.","Für den Weihnachtsmarkt filze ich Hausschuhe."]};  // ↳ Verein und Markt.

    // Wunsch eines Orts in einer Woche oder null. Die Woche geht in den Startwert ein, so ergeben gleiche Orte in anderen
    // Wochen andere Würfe. Die Salze ab 9500 nutzt sonst niemand.
    public static TownWish? For(uint seed,Township town,int week){  // ↳ Gleiche Rechnung für Karte, Fenster, Vorschau und Abrechnung.
        if(week<0)return null;  // ↳ Vor dem ersten Tag gibt es keine Woche.
        uint s=unchecked(seed^((uint)week*0x632be5abu+0x5bd1e995u));var t=town.At;  // ↳ Eigene Folge je Woche.
        if(Townships.Roll(s,t,9500)>=(town.Town?TownOdds:VillageOdds))return null;  // ↳ Nicht jede Woche wünscht sich jemand etwas.
        var groups=town.Groups.ToArray();if(groups.Length==0)return null;  // ↳ Jeder Ort kauft etwas, sicher ist sicher.
        string g=groups[Math.Min(groups.Length-1,(int)(Townships.Roll(s,t,9501)*groups.Length))];  // ↳ Eine Gruppe, die der Ort kauft.
        var buyers=town.People.Where(p=>p.Shop!=null&&Townships.Shop(p.Shop).Wants.Contains(g)).ToArray();  // ↳ Läden, die diese Gruppe kaufen.
        var pool=buyers.Length>0?buyers:town.People.Where(p=>p.Shop==null).ToArray();if(pool.Length==0)pool=town.People;  // ↳ Sonst jemand ohne Laden.
        var who=pool[Math.Min(pool.Length-1,(int)(Townships.Roll(s,t,9502)*pool.Length))];  // ↳ Wer den Wunsch hat.
        int units=town.Town?8+(int)(Townships.Roll(s,t,9503)*7):4+(int)(Townships.Roll(s,t,9503)*5);  // ↳ Im Dorf 4 bis 8, in der Stadt 8 bis 14 Stück.
        units=Math.Min(units,town.Appetite(g,false));  // ↳ Nie mehr, als der Ort an einem gewöhnlichen Tag nimmt.
        var lines=Reasons[g];string why=lines[Math.Min(lines.Length-1,(int)(Townships.Roll(s,t,9504)*lines.Length))];  // ↳ Anlass.
        return new(week,g,units,who,why);  // ↳ Fertiger Wunsch.
    }  // ↳ Ende von For
}  // ↳ Ende von TownWishes

public sealed partial class Valley  // ↳ Erweitert das Tal um die Wünsche der Nachbarorte.
{  // ↳ Beginn von Valley
    // Wunsch eines Orts in der Woche eines Tags, erfüllt oder nicht, sonst null.
    public TownWish? TownWishOn(Township town,int day)=>TownWishes.For(S.Seed,town,TownWishes.Week(day));  // ↳ Für Fenster und Abrechnung.
    // Hat der Hof diesen Wunsch schon erfüllt?
    public bool WishGranted(Township town,TownWish wish)=>S.Towns?.Visits.GetValueOrDefault(town.Id)?.Granted.Contains(wish.Week)==true;  // ↳ Aus dem Buch der Handelsgänge.
    // Offener Wunsch eines Orts an einem Tag oder null.
    public TownWish? OpenWish(Township town,int day)=>TownWishOn(town,day) is {} w&&!WishGranted(town,w)?w:null;  // ↳ Nur ein offener Wunsch bringt mehr.
    // Erfüllte Wünsche in allen Orten zusammen.
    public int WishesGranted=>S.Towns?.Visits.Values.Sum(v=>v.Granted.Count)??0;  // ↳ Für Fenster und Proben.
}  // ↳ Ende von Valley
