using Bloom;  // ↳ Ergebnisse und Euro des Spielkerns.
namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// BP-012.03 · Nachbardörfer und Kleinstadt, dritte Stufe der offenen Welt nach der Landkarte (BP-012.01) und den
// Fundstellen (BP-012.02). Ab dem dritten Ring rings um den Hof liegen in bisher leeren Gebieten Dörfer, sieben bis neun
// Gebiete weit genau eine Kleinstadt. Alles folgt fest aus Startwert und Lage wie Landschaft und Orte der Landkarte:
// Name, Art, Einwohner, Läden mit Inhabern, weitere Leute, Markttag und welche Waren das Dorf braucht. Ein neuer
// Startwert ergibt eine andere Gegend. Gebiete mit Ort oder Fundstelle bleiben, wie sie sind, so wandert nichts, was ein
// Spielstand schon kennt. Zwei Dörfer liegen mindestens drei Gebiete auseinander, um die Stadt bleiben drei Gebiete frei.
// Der Spielstand hält nur fest, was die Hofperson dort verkauft hat (TownBook in TownTrade.cs).

// Art eines Dorfs: Schlüssel, Name, passende Landschaften, besonders gefragte Warengruppen, typische Läden und drei
// Fassungen der Dorfgeschichte. Neue Arten nur hinten anfügen, der Index ist ihr Salz in der Wahl.
public sealed record TownKind(string Key,string Name,string[] Forms,string[] Wants,string[] Shops,string[] Stories);  // ↳ Katalogeintrag ohne Spielstand.
// Laden oder Betrieb: Schlüssel, Name, Berufsbezeichnung für Mann und Frau, Warengruppen, die er kauft, und ein Satz
// der Inhaberin oder des Inhabers. Ein Laden ohne Warengruppe kauft nichts und gehört zum Bild des Dorfs.
public sealed record TownShop(string Key,string Name,string Man,string Woman,string[] Wants,string Line);  // ↳ Katalogeintrag ohne Spielstand.
// Ein Mensch im Dorf mit Namen, Beruf, einem Satz und dem Laden, den er führt, oder null.
public sealed record Townsfolk(string Name,string Job,string Line,string? Shop);  // ↳ Erzeugt, nicht gespeichert.
// Ein Nachbardorf oder die Kleinstadt mit allem, was aus Startwert und Lage folgt.
public sealed record Township(Tract At,string Name,TownKind Kind,bool Town,int Folk,int MarketDay,TownShop[] Shops,Townsfolk[] People,string Story)  // ↳ Erzeugt, nicht gespeichert.
{  // ↳ Beginn von Township
    public string Id=>At.Id;  // ↳ Schlüssel im Spielstand wie beim Gebiet, etwa „4,-2“.
    public string Key=>Townships.TradePrefix+At.Id;  // ↳ Ort im Auftrag des Handelsgangs, etwa „handel:4,-2“.
    // Größe in Worten, etwa „Dorf mit etwa 240 Einwohnern“.
    public string Size=>(Town?"Kleinstadt":Folk<180?"Kleines Dorf":Folk<450?"Dorf":"Großes Dorf")+$" mit etwa {Townships.Round(Folk)} Einwohnern";  // ↳ Für Karte und Fenster.
    // Art in Worten, bei der Stadt „Kleinstadt“, sonst etwa „Mühlendorf“.
    public string Title=>Town?"Kleinstadt":Kind.Name;  // ↳ Zweite Zeile im Fenster.
    // Wochentag des Markts in Worten, etwa „Samstag“.
    public string MarketName=>Townships.DayNames[MarketDay];  // ↳ Für Karte und Fenster.
    // Warengruppen, die hier jemand kauft, in der Reihenfolge des Katalogs.
    public IEnumerable<string> Groups=>Townships.Groups.Select(g=>g.Key).Where(g=>Factor(g,false)>0);  // ↳ Leer gibt es nicht, jede Art braucht etwas.
    // Preisfaktor einer Warengruppe gegenüber dem Talpreis ohne Angebot: besonders gefragt 1,30, von einem Laden gekauft
    // 1,15, in der Stadt jede Gruppe 1,20 und die besonders gefragten 1,30. Am Markttag 0,10 mehr. 0 heißt: kauft niemand.
    public decimal Factor(string group,bool market){  // ↳ Gleiche Rechnung für Vorschau, Abrechnung und Proben.
        decimal f=Kind.Wants.Contains(group)?1.30m:Town?1.20m:Shops.Any(s=>s.Wants.Contains(group))?1.15m:0m;  // ↳ Stärkste Nachfrage zuerst.
        return f==0?0:f+(market?.10m:0);  // ↳ Zuschlag nur am Markttag.
    }  // ↳ Ende von Factor
    // Stück je Tag, die das Dorf von einer Warengruppe abnimmt: mit der Einwohnerzahl wachsend, besonders gefragte
    // Gruppen das Anderthalbfache, am Markttag noch einmal das Anderthalbfache. 0, wenn niemand die Gruppe kauft.
    public int Appetite(string group,bool market){  // ↳ Grenze für Vorschau, Abrechnung und Sättigung.
        if(Factor(group,false)==0)return 0;  // ↳ Niemand kauft diese Gruppe.
        int n=Town?24+Folk/500:4+Folk/100;  // ↳ Grundmenge nach Größe.
        if(Kind.Wants.Contains(group))n=n*3/2;  // ↳ Besonders gefragt.
        return market?n*3/2:n;  // ↳ Am Markttag mehr Kundschaft.
    }  // ↳ Ende von Appetite
}  // ↳ Ende von Township

// Feste Daten der Nachbarorte und ihre Erzeugung ohne Spielstand.
public static class Townships  // ↳ Katalog und Erzeugung.
{  // ↳ Beginn von Townships
    public const string TradePrefix="handel:";  // ↳ Vorsatz des Orts im Auftrag des Handelsgangs.
    public const int First=3;  // ↳ Dörfer erst ab dem dritten Ring, das eigene Dorf und das Umland liegen näher.
    public const int Reach=20;  // ↳ Weiter draußen kein Dorf, dorthin reicht kein Tag mehr hin und zurück.
    public const int Spacing=2;  // ↳ Im Umkreis von zwei Gebieten kein zweites Dorf, also mindestens drei Gebiete Abstand.
    public const int TownRing=7,TownRingEnd=9;  // ↳ Die Kleinstadt liegt sieben bis neun Gebiete weit.
    public const int TownSpace=3;  // ↳ Im Umkreis von drei Gebieten um die Stadt kein Dorf.
    public const int Stay=40,TownStay=60;  // ↳ Spielminuten im Dorf und in der Stadt zum Handeln.
    public const double RoadPace=3.6;  // ↳ Meter je Spielminute auf der Landstraße, anderthalbmal so schnell wie auf Feldwegen.
    public const int Wares=3;  // ↳ Höchstens drei verschiedene Waren je Gang, damit der Korb überschaubar bleibt.
    public static readonly string[] DayNames=["Montag","Dienstag","Mittwoch","Donnerstag","Freitag","Samstag","Sonntag"];  // ↳ Wochentage wie Workforce.Weekday, 0 ist Montag.

    // Warengruppen, nach denen Dörfer fragen, mit Namen für das Fenster. Die Zuordnung der Waren steht in Group.
    public static readonly (string Key,string Name)[] Groups=[("gemuese","Gemüse"),("obst","Obst"),("blumen","Blumen"),  // ↳ Beete, Bäume und Schnittblumen.
        ("eier","Eier"),("milch","Milch und Käse"),("honig","Honig und Kerzen"),("fisch","Fisch"),("glas","Eingemachtes"),  // ↳ Tiere, Bienen, Teich und Küche.
        ("wild","Wildfrüchte"),("wolle","Wolle und Garn")];  // ↳ Funde aus Wald und Flur und die Weidetiere.
    public static string GroupName(string key)=>Array.Find(Groups,g=>g.Key==key).Name??key;  // ↳ Name einer Gruppe für das Fenster.
    // Stelle der Gruppe einer Ware in der Liste, ohne Gruppe hinten. Für eine feste Reihenfolge im Fenster.
    public static int GroupIndex(string key)=>Group(key) is {} g?Array.FindIndex(Groups,x=>x.Key==g):Groups.Length;  // ↳ Sortierschlüssel.
    // Warengruppe einer Ware oder null, wenn kein Dorf sie kauft. Eingemachtes zählt als Glas, nicht nach seiner Zutat.
    public static string? Group(string key){  // ↳ Aus den vorhandenen Einteilungen des Kerns, ohne eigene Warenliste.
        if(!Valley.Content.Goods.ContainsKey(key))return null;  // ↳ Unbekannte Ware.
        if(Valley.Content.Recipe(key))return "glas";  // ↳ Gläser aus der Hofküche.
        if(Valley.CutFlower(key))return "blumen";  // ↳ Schnittblumen.
        if(Apiary.IsGood(key))return "honig";  // ↳ Honig, Wachs und Kerzen.
        if(Pasture.Durable(key))return "wolle";  // ↳ Wolle und Garn der Weidetiere.
        if(Fishery.IsFish(key)||Smokery.IsGood(key)||Outskirts.Find(key) is {Place:Outskirts.Brook})return "fisch";  // ↳ Teich, Räucherkammer und Talbach.
        if(Outskirts.Find(key)!=null)return "wild";  // ↳ Funde aus Wald, Hang und Gebieten der Landkarte.
        if(key=="egg")return "eier";  // ↳ Hühnereier.
        if(key is "milch" or "kaese" or "joghurt" or Pasture.CowMilk)return "milch";  // ↳ Ziegenmilch, Frischkäse, Joghurt und die Kuhmilch der Rinder (BP-051.03).
        if(Valley.TreeFruitKey(key)||key=="berry")return "obst";  // ↳ Baumobst und Erdbeeren.
        return Valley.Content.Crop(key)?"gemuese":null;  // ↳ Übrige Beetkulturen.
    }  // ↳ Ende von Group

    // Läden und Betriebe. Neue Einträge nur hinten anfügen.
    public static readonly TownShop[] Shops=[  // ↳ Katalog der Läden.
        new("baecker","Bäckerei","Bäcker","Bäckerin",["eier","milch","obst"],"Für den Sonntagskuchen brauche ich Eier und Obst."),  // ↳ Backt mit Eiern, Milch und Obst.
        new("metzger","Metzgerei","Metzger","Metzgerin",["gemuese"],"Suppengrün und Zwiebeln gehen bei mir immer."),  // ↳ Kauft Gemüse für Suppen.
        new("gasthaus","Gasthaus","Wirt","Wirtin",["gemuese","eier","fisch","wild"],"Meine Küche nimmt, was frisch ist."),  // ↳ Kocht mit allem Frischen.
        new("kraemer","Krämerladen","Krämer","Krämerin",["glas","honig","eier"],"Eingemachtes und Honig stelle ich gern ins Regal."),  // ↳ Haltbares fürs Regal.
        new("muehle","Mühle","Müller","Müllerin",[],"Mehl habe ich genug. Frag beim Backhaus nach."),  // ↳ Kauft nichts.
        new("schmiede","Schmiede","Schmied","Schmiedin",[],"Ich beschlage Pferde und flicke Pflüge."),  // ↳ Kauft nichts.
        new("apotheke","Apotheke","Apotheker","Apothekerin",["honig","blumen"],"Honig und Lavendel brauche ich für Salben und Tee."),  // ↳ Heilkräuter und Honig.
        new("cafe","Café","Konditor","Konditorin",["obst","milch","honig"],"Ohne Obst und Sahne kein Kuchen."),  // ↳ Kuchen und Torten.
        new("blumenladen","Blumenladen","Florist","Floristin",["blumen"],"Sträuße für Feste und für den Friedhof, das ganze Jahr."),  // ↳ Schnittblumen.
        new("feinkost","Feinkostladen","Feinkosthändler","Feinkosthändlerin",["glas","honig","milch","fisch"],"Bei mir zählt die Güte. Für das Beste zahle ich gut."),  // ↳ Feine Ware.
        new("kloster","Klosterladen","Pförtner","Pförtnerin",["honig","blumen","glas"],"Wir brauchen Wachs für Kerzen und Blumen für den Altar."),  // ↳ Wachs, Blumen und Eingemachtes.
        new("kaeserei","Käserei","Käser","Käserin",[],"Käse habe ich mehr als genug. Probier den alten Bergkäse."),  // ↳ Kauft nichts.
        new("weinstube","Weinstube","Wirt","Wirtin",["eier","milch","gemuese"],"Zum neuen Wein gehört Zwiebelkuchen."),  // ↳ Kocht zum Wein.
        new("saegewerk","Sägewerk","Säger","Sägerin",[],"Bretter und Balken bekommst du hier."),  // ↳ Kauft nichts.
        new("raeucherei","Räucherei","Fischer","Fischerin",[],"Forelle aus dem Rauch, heute Morgen gefangen."),  // ↳ Kauft nichts.
        new("toepferei","Töpferei","Töpfer","Töpferin",[],"Krüge und Einmachtöpfe, alles aus unserem Lehm."),  // ↳ Kauft nichts.
        new("brauerei","Brauerei","Braumeister","Braumeisterin",[],"Der Biergarten hat Hunger. Frag in der Küche nach."),  // ↳ Kauft nichts.
        new("weberei","Weberei","Weber","Weberin",["wolle"],"Gute Wolle webe ich zu Stoff und Decken."),  // ↳ Wolle und Garn.
        new("kurhaus","Kurhaus","Küchenchef","Küchenchefin",["obst","fisch","gemuese","milch"],"Leichte Küche für die Kurgäste, nur beste Ware."),  // ↳ Leichte Küche.
        new("markt","Wochenmarkt","Marktmeister","Marktmeisterin",["gemuese","obst","eier","blumen"],"Am Markttag kaufen die Leute in großen Körben."),  // ↳ Markt im Dorf.
        new("markthalle","Markthalle","Großhändler","Großhändlerin",["gemuese","obst","eier","milch","fisch","wild"],"Ich nehme fast alles, zum Tagespreis."),  // ↳ Großhandel der Stadt.
        new("hotel","Hotel","Küchenchef","Küchenchefin",["gemuese","eier","fisch","milch","obst"],"Unsere Gäste wollen Frisches aus der Gegend."),  // ↳ Hotelküche.
    ];  // ↳ Ende von Shops
    static readonly Dictionary<string,TownShop> shopByKey=Shops.ToDictionary(s=>s.Key);  // ↳ Schneller Zugriff nach Schlüssel.
    public static TownShop Shop(string key)=>shopByKey[key];  // ↳ Laden nach Schlüssel.

    // Arten der Dörfer. Neue Arten nur hinten anfügen, ihr Index ist ihr Salz in der Wahl.
    public static readonly TownKind[] Kinds=[  // ↳ Zwölf Arten.
        new("muehle","Mühlendorf",["aue","wiese","feld"],["eier","milch"],["muehle","baecker","gasthaus"],[  // ↳ Am Bach.
            "Das Mühlrad am Bach dreht sich seit dreihundert Jahren. Der Müller mahlt Korn aus dem ganzen Tal, die Bäckerin backt daraus Brot.",  // ↳ Fassung 1.
            "Hinter dem Wehr klappert die Mühle. Wer Mehl holt, bleibt gern auf einen Schwatz, und frische Eier sind hier immer gefragt.",  // ↳ Fassung 2.
            "Am Mühlgraben stehen Fachwerkhäuser dicht an dicht. Gemahlen wird nur noch zweimal die Woche, doch das Backhaus duftet jeden Tag."]),  // ↳ Fassung 3.
        new("fischer","Fischerdorf",["weiher","aue"],["gemuese","obst"],["raeucherei","gasthaus","kraemer"],[  // ↳ Am Wasser.
            "Boote liegen kieloben am Ufer, Netze trocknen an den Zäunen. Fisch gibt es hier genug, Gemüse und Obst kaufen die Leute gern zu.",  // ↳ Fassung 1.
            "Am Steg riecht es nach Rauch aus der Räucherei. Die Fischer fahren früh hinaus und kaufen am Nachmittag, was ihr Garten nicht hergibt.",  // ↳ Fassung 2.
            "Die Häuser zeigen mit dem Giebel zum Wasser. Im Winter flicken die Fischer Netze, im Sommer tauschen sie Fisch gegen Gemüse."]),  // ↳ Fassung 3.
        new("kloster","Klosterdorf",["wiese","hecken","laubwald"],["honig","blumen"],["kloster","apotheke","gasthaus"],[  // ↳ Um ein Kloster.
            "Um die Klostermauer wuchs mit der Zeit ein Dorf. Die Schwestern ziehen Kerzen und brauchen dafür das ganze Jahr Honig und Wachs.",  // ↳ Fassung 1.
            "Die Glocke des Klosters ruft dreimal am Tag. Im Klosterladen gibt es Kräutertee, und für den Altar kauft die Pförtnerin frische Blumen.",  // ↳ Fassung 2.
            "Ein alter Kreuzgang, ein Kräutergarten und ein Dorf, das von beidem lebt. Wachs und Honig sind hier beinahe so viel wert wie Brot."]),  // ↳ Fassung 3.
        new("winzer","Winzerdorf",["hecken"],["eier","milch"],["weinstube","baecker","kraemer"],[  // ↳ Am Sonnenhang.
            "Am Sonnenhang reihen sich die Rebstöcke bis hinauf zum Wald. Zur Lese kommen Helfer von weit her, und die Weinstube kocht für alle.",  // ↳ Fassung 1.
            "Zwischen Weinbergmauern duckt sich das Dorf. Für Gärten ist kein Platz, Eier und Käse kaufen die Winzer für die Weinstube zu.",  // ↳ Fassung 2.
            "Im Herbst duftet das ganze Dorf nach Most. Die Kellertüren stehen offen, und in der Weinstube gibt es Zwiebelkuchen mit Käse."]),  // ↳ Fassung 3.
        new("holz","Holzfällerdorf",["laubwald","nadelwald"],["eier","glas"],["saegewerk","gasthaus","kraemer"],[  // ↳ Auf einer Lichtung.
            "Eine Lichtung, ein Sägewerk und Stapel von frischem Holz. Wer den ganzen Tag im Wald arbeitet, isst kräftig und kauft Vorräte ein.",  // ↳ Fassung 1.
            "Die Säge kreischt vom Morgen bis zum Abend. Die Waldarbeiter wohnen in Blockhäusern und tauschen Brennholz gegen Eier und Gläser.",  // ↳ Fassung 2.
            "Hohe Fichten rahmen das Dorf. Im Winter ist der Weg oft verschneit, darum legen die Leute Vorräte an, so viele sie bekommen."]),  // ↳ Fassung 3.
        new("bauern","Bauerndorf",["feld","wiese"],["obst","honig"],["schmiede","kraemer","gasthaus"],[  // ↳ Zwischen Äckern.
            "Große Höfe mit Scheunen und Misthaufen. Kartoffeln und Kohl haben die Bauern selbst, Obst und Honig kaufen sie gern beim Nachbarn.",  // ↳ Fassung 1.
            "Zur Erntezeit sind die Feldwege voller Wagen. Die Schmiede beschlägt Pferde und flickt Pflüge, und im Gasthaus wird viel gegessen.",  // ↳ Fassung 2.
            "Ein Dorf der Felder, flach und weit. Was die Äcker nicht tragen, kommt vom Markt: Obst aus Gärten, Honig von Imkern, Blumen."]),  // ↳ Fassung 3.
        new("berg","Bergdorf",["fels","hecken","nadelwald"],["gemuese","obst"],["kaeserei","gasthaus","kraemer"],[  // ↳ Auf der Höhe.
            "Steile Gassen, Steinhäuser und Ziegen auf jeder Wiese. Käse gibt es hier im Überfluss, Gemüse wächst auf den kargen Böden kaum.",  // ↳ Fassung 1.
            "Hoch über dem Tal liegt das Dorf, im Winter oft wochenlang eingeschneit. Wer frisches Gemüse heraufbringt, ist gern gesehen.",  // ↳ Fassung 2.
            "Die Käserei ist der Stolz des Dorfs. Ihr Bergkäse reist bis in die Stadt, doch Obst und Gemüse müssen die Leute zukaufen."]),  // ↳ Fassung 3.
        new("kur","Kurort",["wiese","aue","laubwald"],["obst","fisch","blumen"],["kurhaus","cafe","apotheke"],[  // ↳ An einer Quelle.
            "Eine warme Quelle hat das Dorf berühmt gemacht. Kurgäste gehen im Park spazieren, und das Kurhaus zahlt gut für frische Ware.",  // ↳ Fassung 1.
            "Pavillons, Bänke und ein Brunnen, aus dem es nach Schwefel riecht. Das Café braucht Obst für Kuchen, das Kurhaus Fisch und Blumen.",  // ↳ Fassung 2.
            "Seit hundert Jahren kommen Gäste zur Kur. Die Wirte achten auf Güte und zahlen dafür, denn die Gäste sind anspruchsvoll."]),  // ↳ Fassung 3.
        new("toepfer","Töpferdorf",["aue","hecken","wiese"],["gemuese","eier"],["toepferei","baecker","gasthaus"],[  // ↳ Am Lehm.
            "Der Lehm am Bach ist so gut, dass hier seit jeher getöpfert wird. Vor jedem zweiten Haus trocknen Krüge in der Sonne.",  // ↳ Fassung 1.
            "Rauch steigt aus den Brennöfen, die Töpfer arbeiten in langen Schichten. Gemüse und Eier kaufen sie zu, die Gärten sind voller Scherben.",  // ↳ Fassung 2.
            "Die Töpferwaren aus diesem Dorf gibt es bis in die Stadt. Wer hier gute Ware verkauft, bekommt manchmal einen Krug dazu."]),  // ↳ Fassung 3.
        new("brauerei","Brauereidorf",["feld","wiese","aue"],["gemuese","eier"],["brauerei","metzger","gasthaus"],[  // ↳ Um ein Sudhaus.
            "Über dem Dorf ragt das Sudhaus der Brauerei auf. Im Biergarten unter Kastanien sitzen am Abend Arbeiter und Ausflügler.",  // ↳ Fassung 1.
            "Es riecht nach Malz, wenn der Wind von der Brauerei kommt. Der Biergarten braucht Gemüse und Eier, die Metzgerei macht Würste dazu.",  // ↳ Fassung 2.
            "Die Brauerei gibt dem halben Dorf Arbeit. Zum Brauereifest im Sommer kommt die ganze Gegend, dann sind alle Vorräte schnell weg."]),  // ↳ Fassung 3.
        new("schaefer","Schäferdorf",["wiese","hecken","fels"],["gemuese","glas"],["weberei","kraemer","gasthaus"],[  // ↳ Zwischen Weiden.
            "Die Herden ziehen über die Hänge, abends klingen die Glocken heim ins Dorf. Wolle hat hier jeder, frisches Gemüse kaum jemand.",  // ↳ Fassung 1.
            "Schäferkarren stehen am Dorfrand, in der Weberei klappern die Webstühle. Gemüse und Eingemachtes sind auf den Weiden willkommen.",  // ↳ Fassung 2.
            "Im Frühling ist Schur, dann kommen Händler aus der Stadt. Den Rest des Jahres leben die Schäfer still und kaufen, was ihr Garten nicht gibt."]),  // ↳ Fassung 3.
        new("markt","Marktflecken",["feld","wiese","aue"],["gemuese","obst","eier"],["markt","baecker","metzger","kraemer"],[  // ↳ Mit Marktrecht.
            "Ein alter Marktplatz mit Brunnen und Rathaus. Am Markttag stehen hier Stände aus der ganzen Gegend, und die Leute kaufen viel.",  // ↳ Fassung 1.
            "Seit dem Mittelalter darf hier Markt gehalten werden. Das Rathaus trägt eine Uhr, nach der sich der ganze Ort richtet.",  // ↳ Fassung 2.
            "Rund um den Marktplatz drängen sich Läden und Gasthäuser. Am Markttag ist kaum ein Durchkommen, verkaufen lässt sich fast alles."]),  // ↳ Fassung 3.
    ];  // ↳ Ende von Kinds
    // Die Kleinstadt: alle Gruppen, viele Läden, Wochenmarkt am Samstag. Sie steht nicht in Kinds, weil es nur eine gibt.
    public static readonly TownKind City=new("stadt","Kleinstadt",["wiese","feld"],["gemuese","obst","eier"],  // ↳ Offene Lage.
        ["markthalle","feinkost","hotel","cafe","apotheke","blumenladen","baecker","metzger","weberei"],[  // ↳ Neun Läden.
            "Stadtmauer, Kirchtürme und ein Bahnhof: Hier endet das Land. In der Markthalle kaufen Händler und Wirte für die ganze Woche ein.",  // ↳ Fassung 1.
            "Die Stadt lebt vom Handel. Hotels, Cafés und Feinkostläden zahlen für beste Ware, und samstags füllt der Wochenmarkt den Platz.",  // ↳ Fassung 2.
            "Hinter dem alten Stadttor liegen Gassen voller Läden. Wer hier gute Ware anbietet, findet Abnehmer für fast alles vom Hof."]);  // ↳ Fassung 3.

    // Weitere Leute ohne Laden mit Beruf für Mann und Frau und einem Satz.
    static readonly (string Man,string Woman,string Line)[] villagers=[  // ↳ Bewohnerinnen und Bewohner.
        ("Pfarrer","Pfarrerin","Sonntags ist die Kirche voll, an Festen auch der Platz davor."),  // ↳ Kirche.
        ("Lehrer","Lehrerin","Die Kinder fragen mich ständig nach deinem Hof."),  // ↳ Schule.
        ("Bürgermeister","Bürgermeisterin","Wer hier ehrlich handelt, ist willkommen."),  // ↳ Rathaus.
        ("Förster","Försterin","Im Wald hinter dem Dorf stehen die schönsten Eichen."),  // ↳ Wald.
        ("Schäfer","Schäferin","Meine Herde kennt jeden Weg zwischen hier und dem Tal."),  // ↳ Weide.
        ("Imker","Imkerin","Wo viel blüht, da summt es. Dein Hof liegt gut."),  // ↳ Bienen.
        ("Briefträger","Briefträgerin","Ich komme überall hin, nur nicht pünktlich."),  // ↳ Post.
        ("Zimmerer","Zimmerin","Das halbe Dorf habe ich mit aufgebaut."),  // ↳ Handwerk.
        ("Rentner","Rentnerin","Früher gab es hier drei Bäcker und zwei Wirte."),  // ↳ Erinnerung.
        ("Gärtner","Gärtnerin","Ein Garten macht Arbeit, aber nie Langeweile."),  // ↳ Garten.
    ];  // ↳ Ende von villagers
    static readonly string[] women=["Anna","Berta","Clara","Dora","Elsa","Frieda","Greta","Hanne","Johanna","Käthe","Lene","Marie","Nora","Rosa","Tilde","Vera","Wilma","Paula"];  // ↳ Vornamen.
    static readonly string[] men=["Anton","Bruno","Carl","Emil","Franz","Georg","Hans","Jakob","Karl","Ludwig","Max","Otto","Paul","Rudi","Sepp","Theo","Valentin","Wilhelm"];  // ↳ Vornamen.
    static readonly string[] families=["Albrecht","Bauer","Berger","Eder","Fischer","Graf","Hartmann","Hofer","Keller","Krämer","Lang","Maier",  // ↳ Familiennamen.
        "Neumann","Pfeiffer","Richter","Schuster","Stein","Vogel","Walter","Weber","Winter","Zeller","Ziegler","Kuhn"];  // ↳ Häufige Namen ohne Bezug zu Personen.
    // Bausteine der Dorfnamen, etwa „Birken“ und „hausen“ zu „Birkenhausen“.
    static readonly string[] fronts=["Ober","Unter","Nieder","Hohen","Alten","Neu","Kirch","Mühl","Linden","Eichen","Birken","Buchen","Erlen",  // ↳ Lage und Bäume.
        "Tann","Rosen","Wald","Berg","Bach","Stein","Wiesen","Sonnen","Fels","Moos","Hasel","Hirsch","Kranich","Weiden","Holder"];  // ↳ Landschaft und Tiere.
    static readonly string[] tails=["au","bach","berg","brunn","dorf","feld","hausen","heim","hofen","ingen","kirchen","rode","stetten","tal",  // ↳ Alte Endungen.
        "weiler","wang","zell","furt"];  // ↳ Weitere Endungen.
    static readonly string[] cities=["Altenmarkt","Hohenburg","Kirchhain","Rosenfeld","Steinfurt","Burgstadt","Lindenfels","Marktheim","Neustadt am Wald","Bad Brunnfeld"];  // ↳ Namen der Kleinstadt.

    // Liest den Ort eines Handelsgangs, etwa „handel:4,-2“, in genau dieser Schreibweise. Alles andere ergibt null.
    public static Tract? FromKey(string? key)=>key!=null&&key.StartsWith(TradePrefix,StringComparison.Ordinal)&&  // ↳ Nur mit Vorsatz.
        Tract.Parse(key[TradePrefix.Length..]) is {} t&&key==TradePrefix+t.Id?t:null;  // ↳ Ohne zweiten Vorsatz und ohne andere Schreibweise.
    // Gehzeit vom Ausgang am Hofrand bis zum Ort auf der Landstraße in Spielminuten, mindestens eine Minute.
    public static int Walk(Tract t,Cell gate){  // ↳ Gleiche Rechnung für Vorschau, Auftrag und Ladeprüfung.
        var m=t.Middle;double dx=m.X-gate.X,dz=m.Z-gate.Z;  // ↳ Abstand in Metern.
        return Math.Max(1,(int)Math.Ceiling(Math.Sqrt(dx*dx+dz*dz)/RoadPace));  // ↳ Mit der Ware auf der Straße.
    }  // ↳ Ende von Walk
    // Ganzer Gang: hin, im Ort handeln und zurück zum Ausgang. In der Stadt dauert das Handeln länger.
    public static int Minutes(Township town,Cell gate)=>2*Walk(town.At,gate)+(town.Town?TownStay:Stay);  // ↳ Für Länge des Auftrags und Anzeige.

    // Zahl auf Zehner gerundet, ab tausend auf Hunderter, mit Tausenderpunkt, etwa „240“ oder „3.400“.
    public static string Round(int n)=>(n<1000?(n+5)/10*10:(n+50)/100*100).ToString("N0",System.Globalization.CultureInfo.GetCultureInfo("de-DE"));  // ↳ Ungefähre Angabe.
    // Fester Wurf zwischen 0 und 1 je Startwert, Gebiet und Salz. Die Werte werden nacheinander eingemischt, so ergeben
    // gespiegelte Gebiete wie 6,2 und -6,-2 verschiedene Würfe. Wind.Noise verknüpft sie nur über XOR und wäre dort gleich.
    public static float Roll(uint seed,Tract t,int salt){  // ↳ Eigene Folge der Nachbarorte.
        unchecked{  // ↳ Überlauf ist gewollt.
            uint h=Scramble(seed*0x9e3779b9u+0x7f4a7c15u);  // ↳ Startwert.
            h=Scramble(h^(uint)t.X);h=Scramble(h+(uint)t.Z*0x85ebca6bu);h=Scramble(h^(uint)salt*0xc2b2ae35u);  // ↳ Lage und Salz nacheinander.
            return (h>>8)*(1f/16777216);  // ↳ 24 Bit unter 1.
        }  // ↳ Ende von unchecked
    }  // ↳ Ende von Roll
    static uint Scramble(uint h){unchecked{h^=h>>16;h*=0x7feb352du;h^=h>>15;h*=0x846ca68bu;h^=h>>16;return h;}}  // ↳ Gleiche Mischung wie Wind.Noise.
    static int Pick(int count,uint seed,Tract t,int salt)=>(int)(Roll(seed,t,salt)*count);  // ↳ Fester Index je Gebiet, der Wurf liegt unter 1.

    // Leeres Gebiet: kein Ort der Landkarte und keine Fundstelle. Nur dort entstehen Dörfer und die Stadt.
    static bool Empty(uint seed,Tract t)=>Countryside.SightAt(seed,t)==null&&Relics.SiteAt(seed,t)==null;  // ↳ Bestehendes bleibt unverändert.
    // Kann hier ein Dorf liegen? Ab dem dritten Ring, leer und in einer Landschaft, zu der mindestens eine Art passt.
    static bool Candidate(uint seed,Tract t)=>t.Ring>=First&&t.Ring<=Reach&&forms.Contains(Countryside.FormAt(seed,t).Key)&&Empty(seed,t);  // ↳ Vorauswahl.
    static readonly HashSet<string> forms=[..Kinds.SelectMany(k=>k.Forms)];  // ↳ Landschaften mit mindestens einer Art.

    // Alle Nachbarorte bis zur Reichweite eines Spielstands, fest je Startwert. Gerechnet beim ersten Zugriff und für den
    // letzten Startwert gemerkt, denn Karte und Kern fragen viele Gebiete ab.
    sealed record Area(uint Seed,Dictionary<Tract,Township> Map);  // ↳ Startwert und seine Orte als ein Objekt.
    static Area? cache;  // ↳ Letzte Gegend. Ein Verweis wird als Ganzes gelesen, so passen Startwert und Orte auch bei einem zweiten Faden zusammen.
    public static IReadOnlyDictionary<Tract,Township> All(uint seed){  // ↳ Für Karte, Fenster, Proben und Ladeprüfung.
        if(cache is {} kept&&kept.Seed==seed)return kept.Map;  // ↳ Schon gerechnet.
        var map=new Dictionary<Tract,Township>();  // ↳ Neue Gegend.
        var city=CityAt(seed);  // ↳ Zuerst die Stadt, um sie herum bleibt Platz.
        if(city is {} c)map[c]=Make(seed,c,City,true,new HashSet<string>());  // ↳ Genau eine Stadt.
        var names=new HashSet<string>(map.Values.Select(v=>v.Name));  // ↳ Vergebene Namen.
        int r=Reach;  // ↳ Größter Abstand mit Dörfern.
        var spots=new List<Tract>();  // ↳ Gewählte Dorfgebiete.
        for(int x=-r;x<=r;x++)for(int z=-r;z<=r;z++){  // ↳ Jedes Gebiet bis zur Reichweite.
            var t=new Tract(x,z);  // ↳ Kandidat.
            if(!Candidate(seed,t)||city is {} cc&&Math.Max(Math.Abs(t.X-cc.X),Math.Abs(t.Z-cc.Z))<=TownSpace)continue;  // ↳ Nicht zu nah an der Stadt.
            if(Peak(seed,t))spots.Add(t);  // ↳ Höchster Wert im Umkreis.
        }  // ↳ Ende der Suche
        foreach(var t in spots.OrderBy(t=>t.Ring).ThenBy(t=>t.X).ThenBy(t=>t.Z)){  // ↳ Von innen nach außen, damit nahe Dörfer ihre Namen zuerst bekommen.
            var kind=KindAt(seed,t);if(kind==null)continue;  // ↳ Passende Art.
            map[t]=Make(seed,t,kind,false,names);names.Add(map[t].Name);  // ↳ Dorf mit eindeutigem Namen.
        }  // ↳ Ende der Dörfer
        cache=new(seed,map);  // ↳ Für den nächsten Zugriff.
        return map;  // ↳ Fertige Gegend.
    }  // ↳ Ende von All
    // Nachbarort in einem Gebiet oder null.
    public static Township? At(uint seed,Tract t)=>t.Ring<First||t.Ring>Reach?null:All(seed).GetValueOrDefault(t);  // ↳ Schneller Ausschluss nah am Hof und ganz draußen.
    // Himmelsrichtung eines Gebiets vom Hof aus in Worten, etwa „nordöstlich“. Norden liegt bei kleinerem Z.
    public static string Direction(Tract t){  // ↳ Acht Richtungen.
        double angle=Math.Atan2(t.X,-t.Z)*180/Math.PI;int sector=(int)Math.Round(((angle%360)+360)%360/45)%8;  // ↳ 0 ist Norden, im Uhrzeigersinn.
        return sector switch{0=>"nördlich",1=>"nordöstlich",2=>"östlich",3=>"südöstlich",4=>"südlich",5=>"südwestlich",6=>"westlich",_=>"nordwestlich"};  // ↳ Wort für den Satz.
    }  // ↳ Ende von Direction
    // Wert eines Gebiets in der Wahl der Dörfer.
    static float Score(uint seed,Tract t)=>Roll(seed,t,9302);  // ↳ Eigene Folge.
    // Ein Dorf steht, wo der Wert im Umkreis von zwei Gebieten unter allen Kandidaten am höchsten ist. Gleichstand
    // entscheidet die Lage, so bleiben zwei Dörfer immer mindestens drei Gebiete auseinander.
    static bool Peak(uint seed,Tract t){  // ↳ Örtliches Maximum.
        float mine=Score(seed,t);  // ↳ Eigener Wert.
        if(mine<.25f)return false;  // ↳ Schwache Stellen bleiben frei, sonst wäre die Gegend zu dicht.
        for(int dx=-Spacing;dx<=Spacing;dx++)for(int dz=-Spacing;dz<=Spacing;dz++){  // ↳ Umkreis.
            if(dx==0&&dz==0)continue;  // ↳ Sich selbst nicht vergleichen.
            var o=new Tract(t.X+dx,t.Z+dz);if(!Candidate(seed,o))continue;  // ↳ Nur Kandidaten zählen.
            float theirs=Score(seed,o);  // ↳ Wert des Nachbarn.
            if(theirs>mine||theirs==mine&&(o.X<t.X||o.X==t.X&&o.Z<t.Z))return false;  // ↳ Ein stärkerer Nachbar gewinnt.
        }  // ↳ Ende des Umkreises
        return true;  // ↳ Höchster Wert ringsum.
    }  // ↳ Ende von Peak
    // Lage der Kleinstadt: das leere Gebiet in offener Lage sieben bis neun Gebiete weit mit dem höchsten eigenen Wert.
    // Findet sich dort keines, sucht die Wahl bis zwölf Gebiete weit.
    public static Tract? CityAt(uint seed){  // ↳ Fest je Startwert.
        for(int end=TownRingEnd;end<=TownRingEnd+3;end+=3){  // ↳ Zuerst der vorgesehene Gürtel, dann weiter draußen.
            Tract? best=null;float top=-1;  // ↳ Bisher bestes Gebiet.
            for(int x=-end;x<=end;x++)for(int z=-end;z<=end;z++){  // ↳ Quadrat bis zum äußeren Ring.
                var t=new Tract(x,z);  // ↳ Kandidat.
                if(t.Ring<TownRing||!City.Forms.Contains(Countryside.FormAt(seed,t).Key)||!Empty(seed,t))continue;  // ↳ Offene, leere Lage im Gürtel.
                float v=Roll(seed,t,9301);if(v>top){top=v;best=t;}  // ↳ Höchster Wert gewinnt.
            }  // ↳ Ende des Quadrats
            if(best!=null)return best;  // ↳ Gefunden.
        }  // ↳ Ende der Gürtel
        return null;  // ↳ Keine offene Lage, kommt bei 8 Landschaften praktisch nicht vor.
    }  // ↳ Ende von CityAt
    // Art eines Dorfs: unter den Arten, die zur Landschaft passen, gewinnt der höchste eigene Wurf. Eine später angefügte
    // Art übernimmt so nur die Dörfer, in denen ihr Wurf gewinnt.
    static TownKind? KindAt(uint seed,Tract t){  // ↳ Fest je Startwert und Lage.
        string form=Countryside.FormAt(seed,t).Key;TownKind? best=null;float top=-1;  // ↳ Landschaft und bisher beste Art.
        for(int i=0;i<Kinds.Length;i++){  // ↳ Jede Art mit eigenem Salz.
            if(!Kinds[i].Forms.Contains(form))continue;  // ↳ Passt nicht hierher.
            float roll=Roll(seed,t,9310+i);if(roll>top){top=roll;best=Kinds[i];}  // ↳ Höchster Wurf gewinnt.
        }  // ↳ Ende der Arten
        return best;  // ↳ Art oder null.
    }  // ↳ Ende von KindAt
    // Name eines Dorfs ohne Doppelung in der Gegend: Vorderglied und Endung nach Wurf, bei schon vergebenem Namen oder
    // holprigen Paaren wie „Bachbach“ der nächste Wurf.
    static string NameFor(uint seed,Tract t,HashSet<string> taken){  // ↳ Höchstens zwölf Versuche.
        for(int i=0;i<12;i++){  // ↳ Weitere Würfe mit neuem Salz.
            string front=fronts[Pick(fronts.Length,seed,t,9400+2*i)],tail=tails[Pick(tails.Length,seed,t,9401+2*i)];  // ↳ Zwei Bausteine, eigene Salze ab 9400.
            string low=front.ToLowerInvariant();  // ↳ Für den Vergleich.
            if(low.StartsWith(tail[..Math.Min(3,tail.Length)],StringComparison.Ordinal)||tail.StartsWith(low[..Math.Min(3,low.Length)],StringComparison.Ordinal))continue;  // ↳ Kein „Bachbach“ oder „Kirchkirchen“.
            if(tail=="ingen"&&front.EndsWith("en",StringComparison.Ordinal))front=front[..^2];  // ↳ „Erlingen“ statt „Erleningen“.
            string name=front+tail;  // ↳ Zusammengesetzt.
            if(!taken.Contains(name))return name;  // ↳ Noch frei.
        }  // ↳ Ende der Würfe
        return fronts[Pick(fronts.Length,seed,t,9430)]+tails[Pick(tails.Length,seed,t,9431)]+" am "+Countryside.NameAt(seed,t);  // ↳ Mit Flurname, falls alles vergeben ist.
    }  // ↳ Ende von NameFor
    // Fuhrmann oder Fuhrfrau des Tals, fest je Startwert (BP-012.07). Person 60 auf dem Gebiet des Hofs nutzt die Salze 9530
    // bis 9532, die sonst niemand verwendet, denn auf dem Hof liegt kein Ort.
    public static Townsfolk Carter(uint seed)=>Person(seed,new Tract(0,0),60,"Fuhrmann","Fuhrfrau","Mit Pferd und Wagen fahre ich jeden Werktag über die Landstraße.",null);  // ↳ Name, Beruf und Satz.
    // Ein Mensch: Vorname nach Wurf, Familienname nach Wurf, Beruf in der passenden Form.
    static Townsfolk Person(uint seed,Tract t,int i,string man,string woman,string line,string? shop){  // ↳ Je Person eigenes Salz.
        bool female=Roll(seed,t,9350+3*i)<.5f;  // ↳ Frau oder Mann.
        string first=female?women[Pick(women.Length,seed,t,9351+3*i)]:men[Pick(men.Length,seed,t,9351+3*i)];  // ↳ Vorname.
        string family=families[Pick(families.Length,seed,t,9352+3*i)];  // ↳ Familienname.
        return new(first+" "+family,female?woman:man,line,shop);  // ↳ Person mit Beruf.
    }  // ↳ Ende von Person
    // Nachbarort aus Art und Lage: Einwohner, Markttag, Läden, Leute und eine der drei Fassungen der Geschichte.
    static Township Make(uint seed,Tract t,TownKind kind,bool town,HashSet<string> names){  // ↳ Alles fest je Startwert und Lage.
        int folk=town?3000+(int)(Roll(seed,t,9330)*3000):kind.Key=="markt"?500+(int)(Roll(seed,t,9330)*700):  // ↳ Stadt und Marktflecken größer.
            90+(int)(Roll(seed,t,9330)*430);  // ↳ Dorf mit 90 bis 520 Einwohnern.
        int market=town?5:Pick(6,seed,t,9331);  // ↳ Die Stadt am Samstag, Dörfer an einem Werktag oder Samstag.
        var shops=kind.Shops.Select(Shop).ToList();  // ↳ Typische Läden der Art.
        int extra=town?0:folk>=450?2:folk>=250?1:0;  // ↳ Größere Dörfer haben mehr Läden.
        var others=Shops.Where(s=>!kind.Shops.Contains(s.Key)&&s.Key is not ("markthalle" or "hotel" or "kurhaus" or "kloster" or "markt")).ToArray();  // ↳ Weitere passende Läden, keine Stadtbetriebe.
        for(int i=0;i<extra;i++){var s=others[Pick(others.Length,seed,t,9332+i)];if(!shops.Contains(s))shops.Add(s);}  // ↳ Ohne Doppelung.
        var people=new List<Townsfolk>();  // ↳ Inhaber zuerst.
        for(int i=0;i<shops.Count;i++)people.Add(Person(seed,t,i,shops[i].Man,shops[i].Woman,shops[i].Line,shops[i].Key));  // ↳ Je Laden eine Person.
        int more=town?3:folk>=300?2:1;  // ↳ Weitere Leute ohne Laden.
        var jobs=new HashSet<int>();  // ↳ Jeder Beruf höchstens einmal.
        for(int i=0;i<more;i++){int j=Pick(villagers.Length,seed,t,9340+i);while(!jobs.Add(j))j=(j+1)%villagers.Length;  // ↳ Nächster freier Beruf.
            var (man,woman,line)=villagers[j];people.Add(Person(seed,t,shops.Count+i,man,woman,line,null));}  // ↳ Person ohne Laden.
        string name=town?cities[Pick(cities.Length,seed,t,9320)]:NameFor(seed,t,names);  // ↳ Name der Stadt aus eigener Liste.
        return new(t,name,kind,town,folk,market,[..shops],[..people],kind.Stories[Pick(kind.Stories.Length,seed,t,9313)]);  // ↳ Fertiger Ort.
    }  // ↳ Ende von Make
}  // ↳ Ende von Townships
