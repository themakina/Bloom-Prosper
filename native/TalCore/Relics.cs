using Bloom;  // ↳ Ergebnisse und Begriffe des Spielkerns.
using System.Globalization;  // ↳ Liest die Nummer eines Behältnisses ohne Ländereinstellung.
namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// BP-012.02 · Fundstellen mit Beute, zweite Stufe der offenen Welt. Manche Gebiete der Landkarte ohne Ort haben einen
// verlassenen Ort wie den alten Hof einer Familie, ein Bahnwärterhaus oder einen Stollen. Jeder hat ein bis drei
// Behältnisse. Ein Gang in das Gebiet durchsucht sie der Reihe nach, bis der Rucksack voll ist. Was übrig bleibt, wartet
// auf den nächsten Gang. Ein Behältnis enthält Kleinkram oder ein Fundstück in einer von drei Seltenheiten. Weiter
// draußen sind seltene und kostbare Stücke häufiger. Fundstücke gehören zu fünf Sammlungen oder zur Ausrüstung für
// Streifzüge. Jedes Stück gibt es einmal, ein Behältnis zeigt kein Stück, das schon gefunden ist. Fundstücke bringen
// weder Geld noch Ware: Sammlungen zählen in der Hofchronik, die Ausrüstung hilft nur beim Erkunden. So bleibt die
// Hofwirtschaft, wie sie ist. Lage, Art, Behältnisse und Würfe folgen fest aus Startwert und Gebiet, der Spielstand hält
// nur fest, welche Behältnisse durchsucht und welche Stücke gefunden sind.

// Seltenheit eines Fundstücks.
public enum Rarity{Common,Rare,Precious}  // ↳ Gewöhnlich, selten und kostbar.

// Eine Sammlung von Fundstücken oder die Ausrüstung für Streifzüge.
public sealed record RelicSet(string Key,string Name,bool Gear);  // ↳ Gear kennzeichnet die Ausrüstung, die beim Erkunden hilft.

// Ein Fundstück mit Sammlung, Seltenheit, Namen, kurzem Namen für die Übersicht, Text und bei Ausrüstung der Wirkung.
public sealed record Relic(string Key,string Set,Rarity Rarity,string Name,string Short,string Note,string Effect="");  // ↳ Effect nur bei Ausrüstung.

// Ein verlassener Ort: Landschaften, in denen er liegt, Behältnisse, bevorzugte Sammlungen und seine Geschichte.
public sealed record RelicSite(string Key,string Name,string[] Forms,string[] Boxes,string[] Themes,string Story);  // ↳ Höchstens einer je Gebiet.

// Feste Daten der Fundstellen und der Fundstücke.
public static class Relics  // ↳ Katalog und Erzeugung ohne Spielstand.
{  // ↳ Beginn von Relics
    public const int Chance=30;  // ↳ Anteil der Gebiete ohne Ort, die einen verlassenen Ort haben, in Prozent.
    public const int Junk=30;  // ↳ Anteil der Behältnisse mit nur Kleinkram in Prozent.
    public const int Pack=2,BigPack=4;  // ↳ Fundstücke, die ein Gang heimbringt, mit der Kraxe vier.
    public const string Lantern="laterne",Boots="stiefel",Frame="kraxe",Glass="fernglas";  // ↳ Schlüssel der vier Ausrüstungsteile.
    public const int LanternDusk=22*60;  // ↳ Mit der Sturmlaterne darf ein Gang in die Gebiete bis 22 Uhr dauern.
    public const double BootsPace=3.0;  // ↳ Meter je Spielminute mit Wanderstiefeln, ein Viertel schneller als ohne.
    public const int GlassLookout=5;  // ↳ Mit dem Fernglas überblickt ein Aussichtspunkt fünf Gebiete in jede Richtung.
    public static readonly RelicSet[] Sets=[  // ↳ Reihenfolge der Übersicht. Neue Sammlungen hinten anfügen.
        new("karten","Ansichtskarten aus dem Tal",false),new("muenzen","Taler und Groschen",false),new("schilder","Emailleschilder",false),  // ↳ Papier, Geld und Blech.
        new("werkzeug","Werkzeug der Großeltern",false),new("steine","Steine und Fossilien",false),new("ausruestung","Ausrüstung für Streifzüge",true)];  // ↳ Hausrat, Steine und Ausrüstung.
    public static readonly Relic[] Items=[  // ↳ Neue Stücke hinten anfügen, die Wahl im Behältnis nutzt die Reihenfolge.
        new("karte_dorfplatz","karten",Rarity.Common,"Ansichtskarte vom Dorfplatz","Dorfplatz","Der Dorfplatz mit Brunnen und Linde, gestempelt vor über hundert Jahren."),  // ↳ Ansichtskarte.
        new("karte_muehle","karten",Rarity.Common,"Ansichtskarte der Mühle","Mühle","Die Mühle am Bach, als das Rad noch Korn mahlte. Auf der Rückseite Grüße an eine Tante."),  // ↳ Ansichtskarte.
        new("karte_kirchweih","karten",Rarity.Common,"Ansichtskarte zur Kirchweih","Kirchweih","Ein Festzug mit Blaskapelle zieht über die Hauptstraße des Dorfs."),  // ↳ Ansichtskarte.
        new("karte_winter","karten",Rarity.Common,"Ansichtskarte „Winter im Tal“","Winter","Verschneite Dächer und ein Pferdeschlitten vor dem Gasthaus."),  // ↳ Ansichtskarte.
        new("karte_bahnhof","karten",Rarity.Rare,"Ansichtskarte vom Bahnhof","Bahnhof","Der kleine Bahnhof des Tals mit Dampflok. Die Strecke ist heute stillgelegt."),  // ↳ Seltene Karte.
        new("karte_luftbild","karten",Rarity.Precious,"Luftbild des Tals","Luftbild","Das ganze Tal von oben, mit Höfen und Wegen, die es heute nicht mehr gibt."),  // ↳ Kostbare Karte.
        new("kupferpfennig","muenzen",Rarity.Common,"Kupferpfennig","Pfennig","Eine kleine Kupfermünze, grün angelaufen."),  // ↳ Münze.
        new("nickelgroschen","muenzen",Rarity.Common,"Nickelgroschen","Groschen","Zehn Pfennig in Nickel, das Gepräge fast abgegriffen."),  // ↳ Münze.
        new("silberkreuzer","muenzen",Rarity.Rare,"Silberkreuzer","Kreuzer","Eine dünne Silbermünze aus der Zeit, als man hier in Kreuzern rechnete."),  // ↳ Seltene Münze.
        new("taler","muenzen",Rarity.Rare,"Silbertaler","Taler","Ein schwerer Taler, früher der Lohn für viele Wochen Arbeit."),  // ↳ Seltene Münze.
        new("goldgulden","muenzen",Rarity.Precious,"Goldgulden","Gulden","Eine Goldmünze, eingenäht in einen alten Lederbeutel."),  // ↳ Kostbare Münze.
        new("schild_milch","schilder",Rarity.Common,"Schild „Milchsammelstelle“","Milch","Weiße Schrift auf Blau. Hier stellten die Höfe morgens ihre Kannen ab."),  // ↳ Schild.
        new("schild_post","schilder",Rarity.Rare,"Schild „Poststelle“","Post","Ein gelbes Schild mit Posthorn, an den Ecken abgeplatzt."),  // ↳ Seltenes Schild.
        new("schild_saatgut","schilder",Rarity.Rare,"Schild „Saatgut und Dünger“","Saatgut","Die Werbung eines Landhandels, der längst geschlossen hat."),  // ↳ Seltenes Schild.
        new("schild_schmiede","schilder",Rarity.Precious,"Schild der Dorfschmiede","Schmiede","Hufeisen und Hammer auf rotem Grund, fast ohne Rost."),  // ↳ Kostbares Schild.
        new("dengelhammer","werkzeug",Rarity.Common,"Dengelhammer","Hammer","Damit schlug man die Schneide der Sense wieder scharf."),  // ↳ Werkzeug.
        new("holzrechen","werkzeug",Rarity.Common,"Holzrechen","Rechen","Ein Rechen ganz aus Holz, die Zinken von Hand geschnitzt."),  // ↳ Werkzeug.
        new("buttermodel","werkzeug",Rarity.Rare,"Buttermodel","Model","Eine Holzform mit Ähre und Blüte, die jedem Stück Butter sein Muster gab."),  // ↳ Seltenes Werkzeug.
        new("kupferkessel","werkzeug",Rarity.Rare,"Kupferkessel","Kessel","Ein Kessel zum Einkochen, mit Nieten geflickt."),  // ↳ Seltenes Werkzeug.
        new("messingwaage","werkzeug",Rarity.Precious,"Messingwaage mit Gewichten","Waage","Eine Balkenwaage mit sieben Gewichten im Holzkasten, vollständig."),  // ↳ Kostbares Werkzeug.
        new("donnerkeil","steine",Rarity.Common,"Donnerkeil","Donnerkeil","Der versteinerte Rest eines urzeitlichen Tintenfischs. Früher hielt man ihn für einen Blitz."),  // ↳ Fossil.
        new("seeigel","steine",Rarity.Common,"Versteinerter Seeigel","Seeigel","Ein Seeigel aus Feuerstein, aus der Zeit, als hier ein Meer lag."),  // ↳ Fossil.
        new("achat","steine",Rarity.Rare,"Achatknolle","Achat","Außen grau und rau, innen gebändert in Rot und Weiß."),  // ↳ Seltener Stein.
        new("ammonit","steine",Rarity.Rare,"Ammonit","Ammonit","Ein spiralförmiges Gehäuse, so groß wie eine Hand."),  // ↳ Seltenes Fossil.
        new("bergkristall","steine",Rarity.Precious,"Bergkristall","Kristall","Ein klarer Kristall mit sechs Flächen, so groß wie ein Daumen."),  // ↳ Kostbarer Stein.
        new(Lantern,"ausruestung",Rarity.Rare,"Sturmlaterne","Laterne","Mit Licht kommst du sicher heim. Gänge in die Gebiete dürfen bis 22 Uhr dauern.","Gänge bis 22 Uhr"),  // ↳ Mehr Zeit am Abend.
        new(Boots,"ausruestung",Rarity.Rare,"Wanderstiefel","Stiefel","Feste Sohlen für Feldwege. Auf dem Weg in die Gebiete bist du ein Viertel schneller.","ein Viertel schneller"),  // ↳ Kürzere Wege.
        new(Frame,"ausruestung",Rarity.Rare,"Kraxe","Kraxe","Ein Traggestell aus Holz. Ein Gang bringt vier statt zwei Fundstücke heim.","4 Fundstücke je Gang"),  // ↳ Größerer Rucksack.
        new(Glass,"ausruestung",Rarity.Precious,"Fernglas","Fernglas","Von einem Aussichtspunkt siehst du fünf statt drei Gebiete weit.","Aussicht 5 Gebiete weit"),  // ↳ Weiter sehen.
    ];  // ↳ Ende von Items
    public static readonly RelicSite[] Sites=[  // ↳ Verlassene Orte. Neue Orte nur hinten anfügen, die Wahl nutzt den Index.
        new("hof","Verlassener Hof",["feld","wiese"],["Küchenschrank","Truhe auf dem Dachboden","Geräteschuppen"],["werkzeug","karten","muenzen"],  // ↳ Offenes Land, bekommt den Namen einer Familie.
            "Der Hof steht seit Jahrzehnten leer. Die Fensterläden hängen schief, im Hof wächst Holunder und die Stalltür schlägt im Wind."),  // ↳ Geschichte.
        new("schaeferhuette","Alte Schäferhütte",["wiese","hecken","fels"],["Wandkasten","Schlafkiste"],["werkzeug","steine","ausruestung"],  // ↳ Weiden, Hänge und Kuppen.
            "Hier wohnte der Schäfer den Sommer über bei seiner Herde. Das Strohdach ist eingefallen, die Mauern aus Feldsteinen stehen noch."),  // ↳ Geschichte.
        new("bahnwaerterhaus","Bahnwärterhaus",["feld","wiese","aue"],["Dienstschrank","Kohlenkiste","Schuppen"],["schilder","karten","ausruestung"],  // ↳ An der alten Strecke.
            "An der stillgelegten Strecke wachsen Birken zwischen den Schwellen. Das Häuschen des Bahnwärters ist verriegelt, nur die Hintertür klemmt."),  // ↳ Geschichte.
        new("jagdhuette","Verfallene Jagdhütte",["laubwald","nadelwald"],["Spind","Vorratskiste"],["ausruestung","steine"],  // ↳ Im Wald.
            "Eine Hütte aus dunklen Stämmen, halb vom Farn verschluckt. Auf dem Tisch liegt noch ein Kartenblatt des Reviers."),  // ↳ Geschichte.
        new("bootshaus","Altes Bootshaus",["weiher","aue"],["Werkzeugkiste","Bootsschrank"],["schilder","werkzeug","ausruestung"],  // ↳ Am Wasser.
            "Ein Bootshaus auf Pfählen, das Ruderboot liegt längst auf dem Grund. Im Schilf davor brüten Teichhühner."),  // ↳ Geschichte.
        new("ziegelei","Stillgelegte Ziegelei",["feld","aue"],["Kontor","Trockenschuppen","Brennkammer"],["muenzen","schilder","karten"],  // ↳ Lehm am Bach und auf den Äckern.
            "Der hohe Schornstein steht noch, die Hallen sind leer. Hier brannte man die roten Ziegel für die Dächer im Tal."),  // ↳ Geschichte.
        new("forsthaus","Verlassenes Forsthaus",["laubwald","nadelwald"],["Schreibtisch","Wandschrank","Kellerregal"],["karten","muenzen","ausruestung"],  // ↳ Am Waldrand.
            "Das Forsthaus wurde aufgegeben, als die Försterei ins Dorf zog. Im Flur hängt noch ein Geweih über der Tür."),  // ↳ Geschichte.
        new("stollen","Alter Stollen",["fels","hecken"],["Lore","Kiste des Steigers"],["steine","muenzen"],  // ↳ Im Hang und unter Kuppen.
            "Ein niedriger Eingang im Hang, mit Brettern halb vernagelt. Früher suchten sie hier nach Erz, gefunden haben sie wenig."),  // ↳ Geschichte.
    ];  // ↳ Ende von Sites
    // Was in einem Behältnis ohne Fundstück liegt.
    public static readonly string[] Clutter=["Spinnweben und alte Zeitungen","ein paar rostige Nägel","leere Einmachgläser","ein Mäusenest im Stroh",  // ↳ Kleinkram ohne Wert.
        "ein zerbrochener Krug","alte Kartoffelsäcke","morsche Bretter","eine leere Blechdose"];  // ↳ Kleinkram ohne Wert.
    // Familiennamen für verlassene Höfe, etwa „Verlassener Brennerhof“.
    static readonly string[] families=["Brenner","Haller","Kessler","Lindner","Vogt","Wagner","Huber","Seidel","Ebner","Roth","Fink","Moser"];  // ↳ Häufige Namen ohne Bezug zu Personen.
    static readonly Dictionary<string,Relic> byKey=Items.ToDictionary(i=>i.Key);  // ↳ Schneller Zugriff nach Schlüssel.
    public static Relic? Find(string key)=>byKey.GetValueOrDefault(key);  // ↳ Fundstück oder null.
    public static RelicSet Set(string key)=>Array.Find(Sets,s=>s.Key==key)!;  // ↳ Sammlung eines Fundstücks.
    public static IEnumerable<Relic> In(RelicSet set)=>Items.Where(i=>i.Set==set.Key);  // ↳ Stücke einer Sammlung in Katalogreihenfolge.
    // Sammlungen ohne die Ausrüstung, für die Hofchronik.
    public static int Collections=>Sets.Count(s=>!s.Gear);  // ↳ Fünf Sammlungen.
    // „gewöhnlich“, „selten“ oder „kostbar“.
    public static string RarityName(Rarity r)=>r switch{Rarity.Common=>"gewöhnlich",Rarity.Rare=>"selten",_=>"kostbar"};  // ↳ Klein geschrieben für Sätze und Klammern.
    // Anteile der Seltenheiten in Prozent nach Abstand vom Hof: gewöhnlich, selten, kostbar.
    public static (int Common,int Rare,int Precious) Odds(int ring)=>ring<=2?(80,18,2):ring<=5?(60,32,8):ring<=8?(45,38,17):(30,42,28);  // ↳ Weiter draußen bessere Funde.
    // Verlassener Ort in einem Gebiet oder null. Nur in Gebieten ohne Ort, damit jedes Gebiet höchstens ein Zeichen trägt.
    public static RelicSite? SiteAt(uint seed,Tract t){  // ↳ Fest je Startwert und Lage, ohne Spielstand.
        if(t.Ring==0||Countryside.SightAt(seed,t)!=null||Wind.Noise(seed,t.X,t.Z,9110)*100>=Chance)return null;  // ↳ Nicht auf dem Hof, nicht neben einem Ort, sonst in drei von zehn Gebieten.
        string form=Countryside.FormAt(seed,t).Key;  // ↳ Landschaft des Gebiets.
        var fits=Array.FindAll(Sites,s=>s.Forms.Contains(form));  // ↳ Verlassene Orte, die hierher passen.
        return fits.Length==0?null:fits[(int)(Wind.Noise(seed,t.X,t.Z,9111)*fits.Length)];  // ↳ Fester Ort aus der passenden Auswahl.
    }  // ↳ Ende von SiteAt
    // Name im Fenster, beim verlassenen Hof mit Familienname, etwa „Verlassener Brennerhof“.
    public static string SiteName(uint seed,Tract t,RelicSite s)=>s.Key=="hof"?"Verlassener "+families[(int)(Wind.Noise(seed,t.X,t.Z,9112)*families.Length)]+"hof":s.Name;  // ↳ Sonst der Name aus dem Katalog.
}  // ↳ Ende von Relics

public sealed partial class Valley  // ↳ Erweitert das Tal um Fundstellen und Fundstücke.
{  // ↳ Beginn von Valley
    // Gefunden und im Besitz des Hofs.
    public bool HasRelic(string key)=>S.Survey?.Relics?.ContainsKey(key)==true;  // ↳ Vor dem ersten Fundstück nichts.
    public int RelicCount=>S.Survey?.Relics?.Count??0;  // ↳ Zahl der gefundenen Stücke für Kopf und Hofchronik.
    // Vollständige Sammlungen ohne die Ausrüstung.
    public int SetsComplete=>Relics.Sets.Count(s=>!s.Gear&&Relics.In(s).All(i=>HasRelic(i.Key)));  // ↳ Für Rückmeldung, Übersicht und Hofchronik.
    // Fundstücke, die ein Gang heimbringt.
    public int PackSize=>HasRelic(Relics.Frame)?Relics.BigPack:Relics.Pack;  // ↳ Mit der Kraxe vier statt zwei.
    // Späteste Rückkehr eines Gangs in die Gebiete in Spielminuten.
    public int TractDusk=>HasRelic(Relics.Lantern)?Relics.LanternDusk:Outskirts.Dusk;  // ↳ Mit der Sturmlaterne 22 statt 21 Uhr.
    // Wie weit ein erkundeter Aussichtspunkt die Gegend zeigt.
    public int LookoutRange=>HasRelic(Relics.Glass)?Relics.GlassLookout:Countryside.Lookout;  // ↳ Mit dem Fernglas fünf statt drei Gebiete.
    // Menge im Auftrag eines Gangs in ein Gebiet: 1 mit Wanderstiefeln, sonst 0. Die Länge des Gangs liest sie daraus.
    public int Stride=>HasRelic(Relics.Boots)?1:0;  // ↳ Hält die Länge des Auftrags auch nach dem Laden fest.
    // Weg vom Ausgang bis zur Mitte des Gebiets und ganzer Gang mit der Ausrüstung dieses Hofs.
    public int TractWalk(Tract t,Cell gate)=>Countryside.Walk(t,gate,Stride==1);  // ↳ Für Fenster und Vorschau.
    public int TractMinutes(Tract t,Cell gate)=>Countryside.Minutes(t,gate,Stride==1);  // ↳ Hin, dort und zurück.

    // Verlassener Ort in einem Gebiet, nur außerhalb von Hof, Dorf und den Orten des Umlands.
    public RelicSite? RelicSiteIn(Tract t)=>FixedTracts().ContainsKey(t)?null:Relics.SiteAt(S.Seed,t);  // ↳ Fest je Hof.
    // Behältnisse eines verlassenen Orts mit Zustand und gefundenem Stück.
    public IReadOnlyList<(string Box,bool Searched,Relic? Relic)> RelicBoxes(Tract t){  // ↳ Für Fenster und Proben.
        if(RelicSiteIn(t) is not {} site)return [];  // ↳ Kein verlassener Ort.
        var found=S.Survey?.Relics?.Where(e=>e.Value.StartsWith(t.Id+"|",StringComparison.Ordinal)).ToDictionary(e=>e.Value,e=>Relics.Find(e.Key));  // ↳ Gefundene Stücke dieses Orts nach Behältnis.
        return [..site.Boxes.Select((name,i)=>(name,S.Survey?.Searched?.ContainsKey($"{t.Id}|{i}")==true,found?.GetValueOrDefault($"{t.Id}|{i}")))];  // ↳ In der Reihenfolge des Katalogs.
    }  // ↳ Ende von RelicBoxes
    // Noch nicht durchsuchte Behältnisse, 0 ohne verlassenen Ort.
    public int RelicOpen(Tract t)=>RelicBoxes(t).Count(b=>!b.Searched);  // ↳ Für Vorschau, Schaltfläche und Zeichen auf der Karte.

    // Fester Wurf zu Gebiet und Behältnis, unabhängig vom Tag. Eigene Folge, kein Zufallszug des Hofs.
    uint RelicRoll(Tract t,int box,int salt)=>Mix(Mix(Mix(S.Seed,8111+box*31),t.X*7919+t.Z*104729+1),salt);  // ↳ Gleich bei Vorschau, Laden und Abrechnung.
    // Inhalt eines Behältnisses beim Durchsuchen: Kleinkram oder ein noch nicht gefundenes Stück. Gewürfelt wird die
    // Seltenheit nach dem Abstand vom Hof. Ist von ihr alles gefunden, folgen die geringeren, dann die höheren Stufen.
    // Stücke aus den Sammlungen des Orts haben Vorrang.
    internal Relic? RelicIn(Tract t,int box,RelicSite site,Func<string,bool> owned){  // ↳ owned sagt, was schon gefunden ist.
        if(RelicRoll(t,box,1)%100<Relics.Junk)return null;  // ↳ Nur Kleinkram.
        var (common,rare,_)=Relics.Odds(t.Ring);uint roll=RelicRoll(t,box,2)%100;  // ↳ Anteile und Wurf.
        int tier=roll<common?0:roll<common+rare?1:2;  // ↳ Gewürfelte Seltenheit.
        foreach(int k in new[]{tier,tier-1,tier-2,tier+1,tier+2}.Where(k=>k is >=0 and <=2)){  // ↳ Erst die gewürfelte Stufe, dann darunter, dann darüber.
            var open=Relics.Items.Where(i=>(int)i.Rarity==k&&!owned(i.Key)).ToArray();  // ↳ Noch nicht gefundene Stücke dieser Stufe.
            if(open.Length==0)continue;  // ↳ Alles gefunden, nächste Stufe.
            var themed=open.Where(i=>site.Themes.Contains(i.Set)).ToArray();  // ↳ Stücke, die zu diesem Ort passen.
            var pool=themed.Length>0?themed:open;  // ↳ Sonst jedes offene Stück dieser Stufe.
            return pool[(int)(RelicRoll(t,box,3)%(uint)pool.Length)];  // ↳ Festes Stück aus der Auswahl.
        }  // ↳ Ende der Stufen
        return null;  // ↳ Alles gefunden, nur noch Kleinkram.
    }  // ↳ Ende von RelicIn
    // Durchsucht beim Gang die Behältnisse des verlassenen Orts der Reihe nach, bis der Rucksack voll ist. Kleinkram
    // braucht keinen Platz. Liefert die Rückmeldung oder "", wenn es hier nichts zu durchsuchen gibt.
    string SearchRelics(Tract t,SurveyBook book){  // ↳ Aufruf aus FinishTract nach dem Einlagern der Waren.
        if(RelicSiteIn(t) is not {} site)return "";  // ↳ Kein verlassener Ort.
        int room=PackSize,before=SetsComplete;  // ↳ Platz zu Beginn des Gangs und vollständige Sammlungen vorher.
        var found=new List<Relic>();string? junk=null;int closed=0;  // ↳ Funde, erster Kleinkram und übrige Behältnisse.
        for(int i=0;i<site.Boxes.Length;i++){  // ↳ In der Reihenfolge des Katalogs.
            string key=$"{t.Id}|{i}";  // ↳ Schlüssel im Spielstand, etwa „2,-1|0“.
            if(book.Searched?.ContainsKey(key)==true)continue;  // ↳ Schon durchsucht.
            if(found.Count>=room){closed++;continue;}  // ↳ Rucksack voll, das Behältnis bleibt zu.
            (book.Searched??=[])[key]=F.Day;  // ↳ Durchsucht an diesem Tag, das erste Behältnis legt die Liste an.
            var relic=RelicIn(t,i,site,k=>book.Relics?.ContainsKey(k)==true);  // ↳ Inhalt beim Öffnen.
            if(relic==null){junk??=Relics.Clutter[(int)(RelicRoll(t,i,4)%(uint)Relics.Clutter.Length)];continue;}  // ↳ Nur Kleinkram.
            (book.Relics??=[])[relic.Key]=key;found.Add(relic);  // ↳ Das Stück gehört jetzt dem Hof.
        }  // ↳ Ende der Behältnisse
        var parts=new List<string>();  // ↳ Teile der Rückmeldung.
        if(found.Count>0)parts.Add("Fund: "+string.Join(", ",found.Select(r=>r.Rarity==Rarity.Common?r.Name:$"{r.Name} ({Relics.RarityName(r.Rarity)}{(r.Effect==""?"":", "+r.Effect)})")));  // ↳ Seltene und kostbare Stücke mit Stufe, Ausrüstung mit Wirkung.
        else if(junk!=null)parts.Add($"{Relics.SiteName(S.Seed,t,site)}: nur {junk}");  // ↳ Durchsucht, aber nichts von Wert.
        if(closed>0)parts.Add(closed==1?"Rucksack voll, 1 Behältnis bleibt zu":$"Rucksack voll, {closed} Behältnisse bleiben zu");  // ↳ Grund für den nächsten Gang.
        if(SetsComplete>before)parts.Add("Sammlung vollständig: "+string.Join(", ",Relics.Sets.Where(s=>!s.Gear&&Relics.In(s).All(i=>HasRelic(i.Key))&&found.Any(f=>f.Set==s.Key)).Select(s=>s.Name)));  // ↳ Nur die Sammlung, die dieser Gang vollendet.
        return string.Join("   ·   ",parts);  // ↳ Leer, wenn alles schon durchsucht war.
    }  // ↳ Ende von SearchRelics

    // Ladeprüfung der Fundstellen: durchsucht nur in erkundeten Gebieten mit verlassenem Ort, an einem Tag zwischen
    // Erkundung und letztem Besuch, jedes Stück aus dem Katalog in genau einem eigenen, durchsuchten Behältnis.
    bool ValidRelics(SurveyBook b){  // ↳ Aufruf aus ValidSurvey.
        if(b.Relics!=null&&b.Searched==null)return false;  // ↳ Kein Fundstück ohne durchsuchtes Behältnis.
        foreach(var (key,day) in b.Searched??[]){  // ↳ Jedes durchsuchte Behältnis.
            int bar=key.IndexOf('|');  // ↳ Trenner zwischen Gebiet und Behältnis.
            if(bar<0||Tract.Parse(key[..bar]) is not {} t||!b.Explored.TryGetValue(t.Id,out int seen)||day<seen||day>b.Visited.GetValueOrDefault(t.Id))return false;  // ↳ Erkundet und am Tag eines Besuchs.
            if(!int.TryParse(key.AsSpan(bar+1),NumberStyles.None,CultureInfo.InvariantCulture,out int i)||key!=$"{t.Id}|{i}"||RelicSiteIn(t) is not {} site||i>=site.Boxes.Length)return false;  // ↳ Eine Schreibweise, ein vorhandenes Behältnis.
        }  // ↳ Ende der Behältnisse
        var boxes=new HashSet<string>();  // ↳ Behältnisse mit Fundstück.
        foreach(var (item,box) in b.Relics??[])  // ↳ Jedes gefundene Stück.
            if(Relics.Find(item)==null||box==null||!b.Searched!.ContainsKey(box)||!boxes.Add(box))return false;  // ↳ Bekannt, aus einem durchsuchten Behältnis, eins je Behältnis.
        return true;  // ↳ Alles stimmig.
    }  // ↳ Ende von ValidRelics
}  // ↳ Ende von Valley
