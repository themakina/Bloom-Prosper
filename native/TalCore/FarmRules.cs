using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Betriebsregeln (BP-079.01): Regeln mit Auslöser, Grenze, Tageslimit und Verlauf, die zu jeder vollen Stunde
// ihren Auslöser prüfen und sich in der Hofpost melden. Zweite Stufe: Regeln für trockene Beete, reife Ernte und
// den leeren Brunnen können ihre Handlung vorschlagen (Gießen, Ernten, Wasserlieferung) oder sie selbst ausführen,
// solange die Kosten des Tages das Kostenlimit der Regel nicht übersteigen und das Geld für Löhne, Kühlstrom, eine
// Vertragsstrafe vor weiteren Zahlungen, Police, Rate und Steuern des Abends in der Kasse bleibt (EveningHeld). Ausgeführt wird immer über dieselben Befehle wie von
// Hand. Je Handlung und Ort steht höchstens ein Vorschlag offen, deshalb bucht keine zweite Regel
// dasselbe doppelt, und das Tageslimit verhindert Schleifen. Fehlt jemand aus dem Team, kann eine Regel die Vertretung
// vorschlagen oder buchen, über dieselben Befehle wie das Fenster Personal (CoverFor, CoverNote, StandIn). Wird der
// Saatvorrat knapp, kann eine Regel die Saat der Kultur auf den meisten Beeten auf die Einkaufsliste des Fachmarkts setzen
// (SaveBasket). Das kostet nichts, gekauft wird erst im Fachmarkt.
// Trifft der Auslöser eines offenen Vorschlags nicht mehr zu (Beet gegossen, abgeerntet, Brunnen oder Saatvorrat wieder
// über der Grenze), führt die Bestätigung nichts aus, und zur nächsten vollen Stunde entfällt er mit Eintrag im Verlauf.
// Ist das Lager voll, schlägt eine Regel vor, die Ware mit dem meisten freien Vorrat in der eigenen Küche einzukochen
// (Prepare) oder auf dem Markt zum selben Preis wie von Hand zu verkaufen (Offer, Ship). Selbst handelt sie dabei nie.
// Ist für heute Nacht Frost angesagt und fallen Beete im Freiland unter ihre Frostgrenze, kann eine Regel Vlies über
// die gefährdetsten Beete vorschlagen oder bis zum Kostenlimit selbst legen, über dasselbe Angebot wie die Wirkungskette
// Spätfrost (FleeceOffer, ConfirmFleece).
public sealed class FarmRule  // ↳ Definiert die Klasse FarmRule
{  // ↳ Beginn von FarmRule
    public string Id{get;set;}="";  // ↳ Definiert die Eigenschaft Id vom Typ string
    // dry: Feuchte eines bepflanzten Beets unter der Grenze in Prozent. seeds: Samen im Vorrat unter der Grenze.
    // ripe: mindestens so viele erntereife Beete. well: Liter im Brunnen unter der Grenze. store: Lager ab der
    // Grenze in Prozent belegt. cash: Kasse unter der Grenze in Euro. absent: Jemand mit Vertrag fehlt in einer Schicht,
    // die in höchstens so vielen Stunden beginnt, und noch springt niemand ein. deal: Die nächste Lieferung aus dem
    // Liefervertrag (BP-066.06) ist in höchstens so vielen Tagen fällig, und der freie Vorrat in der Vertragsgüte reicht nicht.
    public string Trigger{get;set;}="";  // ↳ Definiert die Eigenschaft Trigger vom Typ string
    public int Limit{get;set;}  // ↳ Definiert die Eigenschaft Limit vom Typ int
    // Höchstens so viele Meldungen dieser Regel an einem Spieltag.
    public int Daily{get;set;}=1;  // ↳ Definiert die Eigenschaft Daily vom Typ int
    public bool On{get;set;}=true;  // ↳ Definiert die Eigenschaft On vom Typ bool
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? WaterCap{get;set;}  // ↳ Nur die freiwillige Grenze für den gesamten Hofverbrauch speichern.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public int? Rank{get;set;}  // ↳ Ohne neue Vorgabe behalten alte Regeln ihre Reihenfolge und ihr Speicherformat.
    [JsonIgnore]public int Priority=>Rank??Valley.NormalRank;  // ↳ Die sichtbare Grundstufe entspricht der des Personals.
    // Handlung: null meldet nur, "ask" schlägt sie zur Bestätigung vor, "auto" führt sie selbst aus, solange ihre
    // Kosten mit den heutigen eigenen Ausführungen dieser Regel höchstens Budget Euro betragen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Mode{get;set;}  // ↳ Definiert die Eigenschaft Mode vom Typ string?
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Budget{get;set;}  // ↳ Definiert die Eigenschaft Budget vom Typ int
}  // ↳ Ende von FarmRule

// Act: null Meldung, "ask" Vorschlag, "auto" selbst ausgeführt, "yes" bestätigt, "no" verworfen.
// Deed nennt die Handlung, Spent ihre Kosten.
public sealed record RuleRun(int Day,int Minute,string Rule,string Text,int Site)  // ↳ Definiert den Datensatz RuleRun
{  // ↳ Beginn von RuleRun
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Act{get;init;}  // ↳ Definiert die Eigenschaft Act vom Typ string?
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Deed{get;init;}  // ↳ Definiert die Eigenschaft Deed vom Typ string?
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Spent{get;init;}  // ↳ Definiert die Eigenschaft Spent vom Typ decimal
    // Bestätigen und Verwerfen zählen nicht zum Tageslimit der Regel.
    [JsonIgnore] internal bool Counts=>Act is null or "ask" or "auto";  // ↳ Counts liefert Act is null or "ask" or "auto"
}  // ↳ Ende von RuleRun

// Offener Vorschlag einer Regel. Er gilt bis zum Abend des Tages, an dem die Regel ihn gemacht hat.
// Person nennt bei einer Vertretung die fehlende Person, sonst steht dort nichts. Beim vollen Lager ist Site die Küche
// (cook) oder der Markt (sell).
public sealed record RuleOffer(string Rule,int Day,int Minute,string Action,int Site,int Litres,decimal Cost,string Text)  // ↳ Definiert den Datensatz RuleOffer
{  // ↳ Beginn von RuleOffer
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Person{get;init;}  // ↳ Definiert die Eigenschaft Person vom Typ string?
    // Einkaufsliste: Artikel des Fachmarkts (Saatgut) und Stückzahl. Einkochen: Rezept und verbrauchte Zutaten.
    // Verkauf: Ware und Stückzahl. Vlies: Zahl der Beete.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public decimal? WaterDose{get;init;}  // ↳ Die angekündigte vollständige Gabe getrennt von gekauften Litern halten.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Item{get;init;}  // ↳ Definiert die Eigenschaft Item vom Typ string?
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Units{get;init;}  // ↳ Definiert die Eigenschaft Units vom Typ int
    // Einkochen und Verkauf: Güte der Ware. Verkauf: Erlös, den der Markt beim Vorschlag zahlt.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Grade{get;init;}  // ↳ Definiert die Eigenschaft Grade vom Typ int
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Price{get;init;}  // ↳ Definiert die Eigenschaft Price vom Typ decimal
}  // ↳ Ende von RuleOffer

public sealed class RuleBook  // ↳ Definiert die Klasse RuleBook
{  // ↳ Beginn von RuleBook
    // Ein Spieltag bringt höchstens MaxRules × 3 gezählte Meldungen und ebenso viele Bestätigungen oder Verwerfungen.
    // Der Verlauf fasst einen solchen vollen Tag. Weil er zeitlich geordnet ist, kürzt das Abschneiden vorn nur frühere
    // Tage, und Tageslimit, Kostenlimit und "derselbe Befund" zählen immer alle heutigen Einträge.
    public const int MaxRules=12,MaxLog=MaxRules*3*2,MaxOffers=6,MaxBudget=200;  // ↳ Legt MaxRules, MaxLog, MaxOffers, MaxBudget vom Typ int an
    public List<FarmRule> Rules{get;set;}=[];  // ↳ Definiert die Eigenschaft Rules vom Typ List<FarmRule>
    public List<RuleRun> Log{get;set;}=[];  // ↳ Definiert die Eigenschaft Log vom Typ List<RuleRun>
    public int Next{get;set;}=1;  // ↳ Definiert die Eigenschaft Next vom Typ int
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<RuleOffer>? Offers{get;set;}  // ↳ Definiert die Eigenschaft Offers vom Typ List<RuleOffer>?

    public static readonly string[] Modes=["ask","auto"];  // ↳ Initialisiert Modes mit ["ask","auto"]
    // Handlung je Auslöser. Kasse und Vertrag melden nur. Das volle Lager schafft Platz (room) durch Einkochen oder Verkauf.
    public static string? ActionOf(string trigger)=>trigger switch{"dry"=>"water","seeds"=>"list","ripe"=>"harvest","well"=>"delivery","absent"=>"cover",  // ↳ ActionOf liefert den passenden Fall für trigger
        "store"=>"room","frost"=>"fleece",_=>null};  // ↳ Für "store" gilt "room"
    // Handlung eines Vorschlags zu diesem Auslöser.
    public static bool Acts(string trigger,string action)=>trigger=="store"?action is "cook" or "sell":ActionOf(trigger)==action;  // ↳ Acts liefert je nach trigger=="store" entweder action is "cook"… oder ActionOf(trigger)…
    // Einkochen und Verkauf schlägt eine Regel nur vor. Ausführen bestätigt der Spieler selbst.
    public static bool AskOnly(string trigger)=>trigger=="store";  // ↳ AskOnly liefert trigger=="store"
    public const int MaxUnits=999;  // ↳ Initialisiert MaxUnits mit 999
    public const decimal MaxPrice=100_000;  // ↳ Initialisiert MaxPrice mit 100_000
    // Höchstens so viele Beete Vlies in einem Vorschlag, wie das größte Kostenlimit bezahlt.
    public static readonly int MaxFleece=(int)(MaxBudget/FrostLedger.Fee);  // ↳ Initialisiert MaxFleece mit (int)(MaxBudget/FrostLedger.Fee)
    // Handlungen, die Geld kosten. Nur für sie lohnt ein Kostenlimit über 0 €.
    internal static bool ValidCap(int litres)=>litres is 5 or 10 or 20 or 40 or 80;  // ↳ Nur die im Hofbuch wählbaren Höchstwerte zulassen.
    public static bool Paid(string trigger)=>trigger is "well" or "absent" or "frost";  // ↳ Paid liefert trigger is "well" or "absent" or "frost"

    public static readonly string[] Triggers=["dry","seeds","ripe","well","store","cash","absent","deal","frost"];  // ↳ Initialisiert Triggers mit ["dry","seeds","ripe","well","store"…
    public static (int Min,int Max) Range(string trigger)=>trigger switch{  // ↳ Range liefert den passenden Fall für trigger
        "dry"=>(5,95),"seeds"=>(1,99),"ripe"=>(1,50),"well"=>(5,70),"store"=>(50,100),"cash"=>(5,1000),"absent"=>(2,36),"deal"=>(0,6),  // ↳ Für "dry" gilt (5,95)
        "frost"=>(1,50),_=>(0,-1)};  // ↳ Für "frost" gilt (1,50)

    // Nummer einer Regel aus ihrer Kennung "r<n>", sonst 0.
    public static int Number(string id)=>id.Length>1&&id[0]=='r'&&int.TryParse(id.AsSpan(1),out int n)&&id==$"r{n}"?n:0;  // ↳ Number liefert je nach id.Length>1&&id[0]=… entweder n oder 0

    public static bool Valid(State s){  // ↳ Definiert Valid mit Rückgabetyp bool
        if(s.Rules is not {} book)return true;  // ↳ Liefert true, falls s.Rules is not {} book
        var ids=book.Rules.Select(r=>r.Id).ToList();  // ↳ Initialisiert ids mit eine Liste aus book.Rules.Select(r=>r.Id)
        return book.Rules.Count<=MaxRules&&book.Log.Count<=MaxLog&&book.Next is >=1 and <=1_000_000&&  // ↳ Liefert book.Rules.Count<=MaxRules&&book.Log…
            ids.Distinct().Count()==ids.Count&&  // ↳ Verknüpft die Teilausdrücke mit ==
            book.Rules.All(r=>r.Priority is >=1 and <=6&&Triggers.Contains(r.Trigger)&&Number(r.Id) is var n&&n>=1&&n<book.Next&&  // ↳ Unbekannte Vorrangstufen beim Laden und Speichern abweisen.
                (r.WaterCap==null||r.Trigger=="dry"&&ValidCap(r.WaterCap.Value))&&  // ↳ Ein Verbrauchslimit gilt ausschließlich bei Feuchte.
                r.Limit>=Range(r.Trigger).Min&&r.Limit<=Range(r.Trigger).Max&&r.Daily is >=1 and <=3&&  // ↳ Verknüpft die Teilausdrücke mit >=
                (r.Mode==null||Modes.Contains(r.Mode)&&ActionOf(r.Trigger)!=null&&!(r.Mode=="auto"&&AskOnly(r.Trigger)))&&r.Budget is >=0 and <=MaxBudget&&(r.Mode=="auto"||r.Budget==0))&&  // ↳ Ergänzt die Argumente von book.Rules.All
            book.Log.All(e=>e.Day>=1&&e.Day<=s.Farm.Day&&e.Minute is >=0 and <1440&&e.Text.Length is >0 and <=512&&e.Site>=0&&  // ↳ Ruft book.Log.All auf
                Number(e.Rule) is var n&&n>=1&&n<book.Next&&e.Act is null or "ask" or "auto" or "yes" or "no"&&  // ↳ Ruft Number mit e.Rule auf
                (e.Deed==null||e.Deed.Length is >0 and <=200)&&e.Spent>=0&&e.Spent<=MaxBudget&&Euro.Valid(e.Spent))&&  // ↳ Ergänzt die Argumente von book.Log.All
            (book.Offers==null||book.Offers.Count is >0 and <=MaxOffers&&  // ↳ Vervollständigt den Rückgabewert von Valid
                book.Offers.Select(o=>(o.Action,o.Site,o.Person)).Distinct().Count()==book.Offers.Count&&  // ↳ Verknüpft die Teilausdrücke mit ==
                book.Offers.All(o=>book.Rules.Any(r=>r.Id==o.Rule&&r.Mode!=null&&Acts(r.Trigger,o.Action)&&  // ↳ Der Vorschlag gehört zu genau einer Regel.
                    (r.WaterCap is int cap?o.Action=="water"&&o.WaterDose is decimal dose&&dose>0&&dose<=cap&&dose%.01m==0:o.WaterDose==null))&&  // ↳ Alte Vorschläge behalten ihre frühere Darstellung ohne Mengenfeld.
                    o.Day>=1&&o.Day<=s.Farm.Day&&o.Minute is >=0 and <1440&&o.Site>=0&&  // ↳ Verknüpft die Teilausdrücke mit >=
                    o.Litres is >=0 and <=Irrigation.Quota&&(o.Action=="delivery")==(o.Litres>0)&&  // ↳ Ergänzt die Argumente von book.Offers.All
                    (o.Action=="cover")==(o.Person is {Length:>0 and <=40})&&  // ↳ Verknüpft die Teilausdrücke mit ==
                    (o.Action switch{  // ↳ Ergänzt die Argumente von book.Offers.All
                        "list"=>o.Item!=null&&Valley.RangeGoods.TryGetValue(o.Item,out var item)&&item.Kind==SupplyKind.Saatgut&&  // ↳ Für "list" gilt o.Item!=null&&Valley.RangeGoods…
                            o.Units>=1&&o.Units<=item.Shelf&&o.Grade==0&&o.Price==0,  // ↳ Verknüpft die Teilausdrücke mit >=
                        "cook"=>o.Item!=null&&Valley.Content.Recipe(o.Item)&&o.Units==Valley.Content.Goods[o.Item].Count&&  // ↳ Für "cook" gilt o.Item!=null&&Valley.Content.Recipe(o.Item…
                            o.Cost==Valley.Content.Goods[o.Item].Cost&&o.Grade is >=0 and <=2&&o.Price==0,  // ↳ Verknüpft die Teilausdrücke mit ==
                        "sell"=>o.Item!=null&&Valley.Produce(o.Item)&&o.Units is >=1 and <=MaxUnits&&o.Grade is >=0 and <=2&&  // ↳ Für "sell" gilt o.Item!=null&&Valley.Produce(o.Item)&&o…
                            o.Price>0&&o.Price<=MaxPrice&&Euro.Valid(o.Price)&&o.Cost==0,  // ↳ Verknüpft die Teilausdrücke mit >
                        "fleece"=>o.Item==null&&o.Site==0&&o.Units>=1&&o.Units<=MaxFleece&&o.Grade==0&&o.Price==0&&  // ↳ Für "fleece" gilt o.Item==null&&o.Site==0&&o.Units>=1&&o…
                            o.Cost==Euro.Round(o.Units*FrostLedger.Fee),  // ↳ Verknüpft die Teilausdrücke mit ==
                        _=>o.Item==null&&o.Units==0&&o.Grade==0&&o.Price==0})&&  // ↳ Für _ gilt o.Item==null&&o.Units==0&&o.Grade==0&&o…
                    o.Cost>=0&&o.Cost<=MaxBudget&&Euro.Valid(o.Cost)&&o.Text.Length is >0 and <=200))&&  // ↳ Verknüpft die Teilausdrücke mit >=
            book.Log.Zip(book.Log.Skip(1)).All(p=>(p.First.Day,p.First.Minute).CompareTo((p.Second.Day,p.Second.Minute))<=0);  // ↳ Ruft All auf
    }  // ↳ Ende von Valid
}  // ↳ Ende von RuleBook

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public IReadOnlyList<FarmRule> FarmRules=>S.Rules?.Rules??(IReadOnlyList<FarmRule>)Array.Empty<FarmRule>();  // ↳ FarmRules liefert S.Rules?.Rules oder ersatzweise (IReadOnlyList<FarmR…
    public IReadOnlyList<RuleRun> RuleLog=>S.Rules?.Log??(IReadOnlyList<RuleRun>)Array.Empty<RuleRun>();  // ↳ RuleLog liefert S.Rules?.Log oder ersatzweise (IReadOnlyList<RuleR…
    public IReadOnlyList<RuleOffer> RuleOffers=>S.Rules?.Offers??(IReadOnlyList<RuleOffer>)Array.Empty<RuleOffer>();  // ↳ RuleOffers liefert S.Rules?.Offers oder ersatzweise (IReadOnlyList<RuleO…

    public static string ModeName(string? mode)=>mode switch{"ask"=>"Vorschlag","auto"=>"Selbst",_=>"Melden"};  // ↳ ModeName liefert den passenden Fall für mode
    // Was eine Regel mit diesem Auslöser tun kann, für Fenster und Hinweise.
    public static string ActionName(string trigger)=>RuleBook.ActionOf(trigger) switch{  // ↳ ActionName liefert den passenden Fall für RuleBook.ActionOf(trigger)
        "water"=>"Beet gießen","harvest"=>"Beet ernten","delivery"=>"Wasser liefern lassen","cover"=>"Vertretung buchen",  // ↳ Für "water" gilt "Beet gießen"
        "list"=>"Saat auf die Einkaufsliste","room"=>"Einkochen oder verkaufen","fleece"=>"Vlies auflegen",_=>""};  // ↳ Für "list" gilt "Saat auf die Einkaufsliste"

    public static string RuleTitle(FarmRule r)=>r.Trigger switch{  // ↳ RuleTitle liefert den passenden Fall für r.Trigger
        "dry"=>$"Beet unter {r.Limit} % Feuchte",  // ↳ Für "dry" gilt $"Beet unter {r.Limit} % Feuchte"
        "seeds"=>$"Saatvorrat unter {r.Limit} Samen",  // ↳ Für "seeds" gilt $"Saatvorrat unter {r.Limit} Samen"
        "ripe"=>r.Limit==1?"Ein Beet erntereif":$"{r.Limit} Beete erntereif",  // ↳ Für "ripe" gilt je nach r.Limit==1 entweder "Ein Beet… oder $"{r.Limit} Beete…
        "well"=>$"Brunnen unter {r.Limit} l",  // ↳ Für "well" gilt $"Brunnen unter {r.Limit} l"
        "store"=>$"Lager ab {r.Limit} % belegt",  // ↳ Für "store" gilt $"Lager ab {r.Limit} % belegt"
        "cash"=>$"Kasse unter {r.Limit} €",  // ↳ Für "cash" gilt $"Kasse unter {r.Limit} €"
        "absent"=>$"Ausfall binnen {r.Limit} h",  // ↳ Für "absent" gilt $"Ausfall binnen {r.Limit} h"
        "deal"=>r.Limit==0?"Vertragsware fehlt am Liefertag":r.Limit==1?"Vertragsware fehlt 1 Tag vorher":$"Vertragsware fehlt {r.Limit} Tage vorher",  // ↳ Für "deal" gilt je nach r.Limit==0 entweder "Vertragsware… oder r.Limit=…
        "frost"=>r.Limit==1?"Frost bedroht ein Beet":$"Frost bedroht {r.Limit} Beete",  // ↳ Für "frost" gilt je nach r.Limit==1 entweder "Frost bedroht… oder $"Frost bedroht…
        _=>r.Trigger  // ↳ Für _ gilt r.Trigger
    };  // ↳ Ende von RuleTitle

    static string? ModeBlock(string trigger,string? mode,int budget)=>  // ↳ ModeBlock liefert je nach mode!=null&&!RuleBook… entweder "Diese Arbeitswei… oder mode!=null&&RuleB…
        mode!=null&&!RuleBook.Modes.Contains(mode)?"Diese Arbeitsweise kennt der Hof nicht.":  // ↳ Verknüpft die Teilausdrücke mit &&
        mode!=null&&RuleBook.ActionOf(trigger)==null?"Für diesen Auslöser gibt es noch keine Handlung. Die Regel meldet sich nur.":  // ↳ Verknüpft die Teilausdrücke mit &&
        mode=="auto"&&RuleBook.AskOnly(trigger)?"Einkochen und Verkauf schlägt die Regel nur vor. Ausführen bestätigst du selbst.":  // ↳ Verknüpft die Teilausdrücke mit &&
        budget<0||budget>RuleBook.MaxBudget?$"Das Kostenlimit liegt zwischen 0 und {RuleBook.MaxBudget} € am Tag.":  // ↳ Verknüpft die Teilausdrücke mit ||
        mode!="auto"&&budget!=0?"Ein Kostenlimit gilt nur, wenn die Regel selbst handelt.":null;  // ↳ Verknüpft die Teilausdrücke mit &&

    public Result AddRule(string trigger,int limit,int daily=1,string? mode=null,int budget=0){  // ↳ Definiert AddRule mit Rückgabetyp Result
        if(!RuleBook.Triggers.Contains(trigger))return No("Diesen Auslöser kennt der Hof nicht.");  // ↳ Meldet die Ablehnung „Diesen Auslöser kennt der Hof nicht.“, falls !RuleBook.Triggers.Contains(trigger)
        var (min,max)=RuleBook.Range(trigger);  // ↳ Setzt var (min,max) auf RuleBook.Range(trigger)
        if(limit<min||limit>max)return No($"Die Grenze liegt zwischen {min} und {max}.");  // ↳ Ruft No auf, falls limit<min||limit>max
        if(daily is <1 or >3)return No("Eine Regel meldet sich höchstens dreimal am Tag.");  // ↳ Meldet die Ablehnung „Eine Regel meldet sich höchstens dreimal am Tag.“, falls daily is <1 or >3
        if(ModeBlock(trigger,mode,budget) is {} block)return No(block);  // ↳ Ruft No mit block auf, falls ModeBlock(trigger,mode,budget) is {}…
        var book=S.Rules;  // ↳ Initialisiert book mit S.Rules
        if(book!=null&&book.Rules.Count>=RuleBook.MaxRules)return No($"Der Hof führt höchstens {RuleBook.MaxRules} Regeln.");  // ↳ Ruft No auf, falls book!=null&&book.Rules.Count>=RuleBook…
        if(book!=null&&book.Rules.Any(r=>r.Trigger==trigger&&r.Limit==limit))return No("Diese Regel gibt es schon.");  // ↳ Meldet die Ablehnung „Diese Regel gibt es schon.“, falls book!=null&&book.Rules.Any(r=>r.Trigger=…
        book=S.Rules??=new();  // ↳ Setzt book auf S.Rules??=new()
        var rule=new FarmRule{Id=$"r{book.Next++}",Trigger=trigger,Limit=limit,Daily=daily,Mode=mode,Budget=budget};  // ↳ Initialisiert rule mit ein neues Objekt vom Typ FarmRule
        book.Rules.Add(rule);Revision++;  // ↳ Ergänzt rule in book.Rules
        return Yes($"Regel „{RuleTitle(rule)}“ {ModeDeed(rule)}.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von AddRule
    static string ModeDeed(FarmRule r)=>r.Mode switch{  // ↳ ModeDeed liefert den passenden Fall für r.Mode
        "ask"=>$"schlägt „{ActionName(r.Trigger)}“ vor",  // ↳ Für "ask" gilt $"schlägt „{ActionName(r.Trigger)}“ vor"
        "auto"=>r.Trigger switch{  // ↳ Für "auto" gilt den passenden Fall für r.Trigger
            "well"=>$"lässt Wasser bis {r.Budget} € am Tag selbst liefern",  // ↳ Für "well" gilt $"lässt Wasser bis {r.Budget} € am Tag…
            "absent"=>$"bucht Vertretungen bis {r.Budget} € am Tag selbst",  // ↳ Für "absent" gilt $"bucht Vertretungen bis {r.Budget} € am…
            "frost"=>$"legt Vlies bis {r.Budget} € am Tag selbst",  // ↳ Für "frost" gilt $"legt Vlies bis {r.Budget} € am Tag…
            "seeds"=>"setzt Saat selbst auf die Einkaufsliste",  // ↳ Für "seeds" gilt "setzt Saat selbst auf die Einkaufsliste"
            _=>$"gibt „{ActionName(r.Trigger)}“ selbst in Auftrag"},  // ↳ Für _ gilt $"gibt „{ActionName(r.Trigger)}“ selbst in…
        _=>"meldet sich in der Hofpost"};  // ↳ Für _ gilt "meldet sich in der Hofpost"

    // Wechselt die Arbeitsweise einer Regel. Zurück auf Melden verwirft ihre offenen Vorschläge.
    public Result SetRuleMode(string id,string? mode,int budget=0){  // ↳ Definiert SetRuleMode mit Rückgabetyp Result
        if(S.Rules?.Rules.FirstOrDefault(r=>r.Id==id) is not {} rule)return No("Diese Regel gibt es nicht.");  // ↳ Meldet die Ablehnung „Diese Regel gibt es nicht.“, falls S.Rules?.Rules.FirstOrDefault(r=>r.Id=…
        if(ModeBlock(rule.Trigger,mode,budget) is {} block)return No(block);  // ↳ Ruft No mit block auf, falls ModeBlock(rule.Trigger,mode,budget) is…
        if(rule.Mode==mode&&rule.Budget==budget)return No("Die Regel arbeitet schon so.");  // ↳ Meldet die Ablehnung „Die Regel arbeitet schon so.“, falls rule.Mode==mode&&rule.Budget==budget
        rule.Mode=mode;rule.Budget=budget;  // ↳ Setzt rule.Mode auf mode
        if(mode==null)DropOffers(rule.Id);  // ↳ Ruft DropOffers mit rule.Id auf, falls mode==null
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Regel „{RuleTitle(rule)}“ {ModeDeed(rule)}.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von SetRuleMode

    void DropOffers(string rule){  // ↳ Definiert die Aktion DropOffers
        if(S.Rules?.Offers is not {} open)return;  // ↳ Beendet den Aufruf, falls S.Rules?.Offers is not {} open
        open.RemoveAll(o=>o.Rule==rule);  // ↳ Ruft open.RemoveAll mit o=>o.Rule==rule auf
        if(open.Count==0)S.Rules.Offers=null;  // ↳ Setzt S.Rules.Offers auf null, falls open.Count==0
    }  // ↳ Ende von DropOffers

    // Führt einen offenen Vorschlag über denselben Befehl aus, den das Spiel von Hand nutzt.
    public Result ConfirmRuleOffer(string action,int site,string? person=null){  // ↳ Definiert ConfirmRuleOffer mit Rückgabetyp Result
        if(S.Rules?.Offers?.Find(o=>o.Action==action&&o.Site==site&&o.Person==person) is not {} offer)return No("Diesen Vorschlag gibt es nicht mehr.");  // ↳ Meldet die Ablehnung „Diesen Vorschlag gibt es nicht mehr.“, falls S.Rules?.Offers?.Find(o=>o.Action=…
        // Abgelaufene Vorschläge räumt die nächste Prüfung zur vollen Stunde ab. Ein abgelehnter Befehl ändert nichts.
        if(offer.Day<F.Day)return No("Der Vorschlag galt nur bis gestern Abend.");  // ↳ Meldet die Ablehnung „Der Vorschlag galt nur bis gestern Abend.“, falls offer.Day<F.Day
        // Trifft der Auslöser nicht mehr zu, wird nichts ausgeführt. Der Vorschlag entfällt zur nächsten vollen Stunde.
        if(OfferStale(offer) is {} why)return No($"{why} Der Vorschlag entfällt.");  // ↳ Ruft No auf, falls OfferStale(offer) is {} why
        var done=RunOffer(offer);  // ↳ Initialisiert done mit RunOffer(offer)
        if(!done.Ok)return done;  // ↳ Liefert done, falls !done.Ok
        DropOffer(offer);  // ↳ Ruft DropOffer mit offer auf
        LogRule(offer,"yes",$"Vorschlag bestätigt: {offer.Text}.",offer.Cost);  // ↳ Ruft LogRule auf
        Revision++;  // ↳ Erhöht Revision um eins
        return done;  // ↳ Liefert done
    }  // ↳ Ende von ConfirmRuleOffer
    public Result DropRuleOffer(string action,int site,string? person=null){  // ↳ Definiert DropRuleOffer mit Rückgabetyp Result
        if(S.Rules?.Offers?.Find(o=>o.Action==action&&o.Site==site&&o.Person==person) is not {} offer)return No("Diesen Vorschlag gibt es nicht mehr.");  // ↳ Meldet die Ablehnung „Diesen Vorschlag gibt es nicht mehr.“, falls S.Rules?.Offers?.Find(o=>o.Action=…
        DropOffer(offer);  // ↳ Ruft DropOffer mit offer auf
        LogRule(offer,"no",$"Vorschlag verworfen: {offer.Text}.",0);  // ↳ Ruft LogRule auf
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Vorschlag verworfen · {offer.Text}.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von DropRuleOffer
    void DropOffer(RuleOffer offer){  // ↳ Definiert die Aktion DropOffer
        var open=S.Rules!.Offers!;  // ↳ Initialisiert open mit S.Rules!.Offers!
        open.Remove(offer);  // ↳ Entfernt offer aus open
        if(open.Count==0)S.Rules.Offers=null;  // ↳ Setzt S.Rules.Offers auf null, falls open.Count==0
    }  // ↳ Ende von DropOffer
    void LogRule(RuleOffer offer,string act,string text,decimal spent){  // ↳ Definiert die Aktion LogRule
        var book=S.Rules!;  // ↳ Initialisiert book mit S.Rules!
        book.Log.Add(new(F.Day,Math.Clamp((int)F.Minutes,0,1439),offer.Rule,text,offer.Site){Act=act,Deed=offer.Text,Spent=spent});  // ↳ Ergänzt new(F.Day,Math.Clamp((int)F… in book.Log
        if(book.Log.Count>RuleBook.MaxLog)book.Log.RemoveRange(0,book.Log.Count-RuleBook.MaxLog);  // ↳ Ruft book.Log.RemoveRange auf, falls book.Log.Count>RuleBook.MaxLog
    }  // ↳ Ende von LogRule

    // Abbruch eines offenen Vorschlags: Der Grund, wenn sein Auslöser nicht mehr zutrifft, etwa weil es geregnet hat,
    // von Hand gegossen oder geerntet wurde oder der Saatvorrat wieder reicht. null, solange der Vorschlag gilt. Vertretung
    // und Wasserpreis prüft RunOffer selbst.
    string? OfferStale(RuleOffer o){  // ↳ Definiert OfferStale mit Rückgabetyp string?
        if(S.Rules?.Rules.Find(r=>r.Id==o.Rule) is not {} rule)return null;  // ↳ Liefert null, falls S.Rules?.Rules.Find(r=>r.Id==o.Rule) is…
        var bed=o.Action is "water" or "harvest"?F.Find(o.Site):null;  // ↳ Initialisiert bed mit je nach o.Action is "water" or… entweder F.Find(o.Site) oder null
        switch(o.Action){  // ↳ Wählt den Fall für o.Action
            case "water":  // ↳ Behandelt den Wert "water"
                if(bed==null)return null;  // ↳ Liefert null, falls bed==null
                if(rule.WaterCap is int cap&&(o.WaterDose!=S.Water.Required(bed,null,null)||!FitsWaterCap(cap,o.WaterDose??0)))return "Menge, Hofverbrauch oder Wasserrücklage haben sich geändert.";  // ↳ Eine offene Zustimmung darf keine neue oder gekürzte Gabe auslösen.
                if(bed.Crop=="")return $"Auf Beet {o.Site} wächst nichts mehr.";  // ↳ Liefert $"Auf Beet {o.Site} wächst nichts mehr.", falls bed.Crop==""
                if(bed.Ready)return $"Beet {o.Site} ist inzwischen erntereif.";  // ↳ Liefert $"Beet {o.Site} ist inzwischen erntereif.", falls bed.Ready
                int moist=Game.Moisture(bed);  // ↳ Initialisiert moist mit Game.Moisture(bed)
                return moist>=rule.Limit?$"Beet {o.Site} hat inzwischen {moist} % Feuchte, die Grenze ist {rule.Limit} %.":null;  // ↳ Liefert je nach moist>=rule.Limit entweder $"Beet {o.Site}… oder null
            case "harvest":  // ↳ Behandelt den Wert "harvest"
                if(bed!=null&&CrossProtected(bed))return HarvestInfo(bed).Reason;  // ↳ Auch gespeicherte Vorschläge dürfen keine Kreuzung mehr aufgeben.
                return bed==null||bed.Ready?null:$"Auf Beet {o.Site} ist nichts mehr erntereif.";  // ↳ Verwirft eine inzwischen erledigte Ernte.
            case "delivery":  // ↳ Behandelt den Wert "delivery"
                return S.Water.Well>=rule.Limit?$"Im Brunnen stehen inzwischen {Measures.Show(S.Water.Well,Unit.Litre)}, die Grenze ist {rule.Limit} l.":null;  // ↳ Liefert je nach S.Water.Well>=rule.Limit entweder $"Im Brunnen… oder null
            case "list":{  // ↳ Behandelt den Wert "list"
                int seeds=F.Seeds.Values.Sum();  // ↳ Initialisiert seeds mit die Summe für F.Seeds.Values
                return seeds>=rule.Limit?$"Im Vorrat liegen inzwischen {seeds} Samen, die Grenze ist {rule.Limit}.":null;  // ↳ Liefert je nach seeds>=rule.Limit entweder $"Im Vorrat… oder null
            }  // ↳ Ende von Fallunterscheidung für o.Action
            case "cook":case "sell":{  // ↳ Behandelt den Wert "cook"
                int share=StoreShare();  // ↳ Initialisiert share mit StoreShare()
                if(share<rule.Limit)return $"Das Lager ist inzwischen zu {share} % belegt, die Grenze ist {rule.Limit} %.";  // ↳ Liefert $"Das Lager ist inzwischen zu {share} %…, falls share<rule.Limit
                if(o.Item is not {} item)return null;  // ↳ Liefert null, falls o.Item is not {} item
                if(o.Action=="cook"){  // ↳ Führt den Zweig aus, wenn o.Action=="cook"
                    if(By(o.Site) is not {Kind:"kitchen",Owner:0})return "Die Küche gehört nicht mehr zum Hof.";  // ↳ Liefert "Die Küche gehört nicht mehr zum Hof.", falls By(o.Site) is not {Kind:"kitchen"…
                    var g=Content.Goods[item];  // ↳ Initialisiert g mit Content.Goods[item]
                    int have=FreeIngredient(g.Input,o.Grade);  // ↳ Initialisiert have mit FreeIngredient(g.Input,o.Grade)
                    return have<o.Units?$"Für {g.Name} liegen nur noch {have} × {Content.Goods[g.Input].Name} frei.":null;  // ↳ Liefert je nach have<o.Units entweder $"Für {g.Name}… oder null
                }  // ↳ Ende von Bedingung o.Action=="cook"
                int free=AvailableStock(item,o.Grade);  // ↳ Initialisiert free mit AvailableStock(item,o.Grade)
                if(free<o.Units)return $"Frei liegen nur noch {free} × {Content.Goods[item].Name} in Güte {Content.Quality[o.Grade]}.";  // ↳ Liefert $"Frei liegen nur noch {free} × {Content…, falls free<o.Units
                decimal now=Game.Value(item,o.Grade,o.Units);  // ↳ Initialisiert now mit Game.Value(item,o.Grade,o.Units)
                return now!=o.Price?$"Der Markt zahlt inzwischen {Euro.Show(now)} statt {Euro.Show(o.Price)}.":null;  // ↳ Liefert je nach now!=o.Price entweder $"Der Markt zahlt… oder null
            }  // ↳ Ende von Fallunterscheidung für o.Action
            case "fleece":{  // ↳ Behandelt den Wert "fleece"
                // Liegt inzwischen Vlies, etwa von Hand gelegt, oder ist die Nacht milder, reicht weniger. Mehr Vlies als
                // nötig legt die Regel nicht.
                int need=FleeceNeed();  // ↳ Initialisiert need mit FleeceNeed()
                return need==0?(F.Tiles.Any(t=>FrostThreat(t)&&!Fleeced(t.Id))?"Vlies bewahrt heute Nacht kein weiteres Beet mehr vor dem Erfrieren.":  // ↳ Die übrigen gefährdeten Beete erfrieren auch unter Vlies.
                    "Heute Nacht fällt kein Beet ohne Vlies mehr unter seine Frostgrenze."):  // ↳ Alle gefährdeten Beete liegen schon unter Vlies.
                    need<o.Units?$"Inzwischen reicht Vlies über {Beds(need)}.":null;  // ↳ Verknüpft die Teilausdrücke mit <
            }  // ↳ Ende von Fallunterscheidung für o.Action
            default:return null;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für o.Action
    }  // ↳ Ende von OfferStale
    int StoreShare()=>Capacity>0?Stock*100/Capacity:100;  // ↳ StoreShare liefert je nach Capacity>0 entweder Stock*100/Capacit… oder 100

    // Die Handlung einer Regel zum Befund. null, wenn heute nichts zu tun ist, etwa weil der Brunnen nichts mehr fasst.
    RuleOffer? RulePlan(FarmRule rule,int site,string? person,int minute){  // ↳ Definiert RulePlan mit Rückgabetyp RuleOffer?
        switch(RuleBook.ActionOf(rule.Trigger)){  // ↳ Wählt den Fall für RuleBook.ActionOf(rule.Trigger)
            case "water":case "harvest":{  // ↳ Behandelt den Wert "water"
                if(rule.WaterCap is int cap&&F.Find(site) is {} target){  // ↳ Nur begrenzte Trockenregeln nennen eine konkrete Menge.
                    decimal dose=S.Water.Required(target,null,null);  // ↳ Die vollständige Gabe des normalen Gießauftrags berechnen.
                    if(!FitsWaterCap(cap,dose)||By(site) is not {Owner:0})return null;  // ↳ Keine Kürzung auf die verbleibenden Liter.
                    return new(rule.Id,F.Day,minute,"water",site,0,0,$"Beet {site} · {Measures.Show(dose,Unit.Litre)} gießen · Hoflimit {cap} l"){WaterDose=dose};  // ↳ Dieselbe Menge für Vorschlag und Verlauf ausweisen.
                }  // ↳ Unbegrenzte Regeln und Ernte bleiben unverändert.
                string tool=RuleBook.ActionOf(rule.Trigger)!;  // ↳ Initialisiert tool mit RuleBook.ActionOf(rule.Trigger)!
                if(By(site) is not {Owner:0})return null;  // ↳ Liefert null, falls By(site) is not {Owner:0}
                return new(rule.Id,F.Day,minute,tool,site,0,0,$"Beet {site} {(tool=="water"?"gießen":"ernten")}");  // ↳ Liefert eine neue Instanz mit (rule.Id,F.Day,minute,tool,site,0,0,$"Beet…
            }  // ↳ Ende von Fallunterscheidung für RuleBook.ActionOf(rule.Trigger)
            case "delivery":{  // ↳ Behandelt den Wert "delivery"
                int room=WaterOffer(1).Room;  // ↳ Initialisiert room mit WaterOffer(1).Room
                if(room<1||WaterOffer(room) is not {Ok:true} quote)return null;  // ↳ Liefert null, falls room<1||WaterOffer(room) is not…
                return new(rule.Id,F.Day,minute,"delivery",0,room,quote.Cost,$"{room} l Wasser liefern lassen für {Euro.Show(quote.Cost)}");  // ↳ Liefert eine neue Instanz mit (rule.Id,F.Day,minute,"delivery",0,room…
            }  // ↳ Ende von Fallunterscheidung für RuleBook.ActionOf(rule.Trigger)
            case "cover":{  // ↳ Behandelt den Wert "cover"
                if(person==null||Employee(person) is not {} w||CoverFor(w) is not {} p||p.Cost>RuleBook.MaxBudget)return null;  // ↳ Liefert null, falls person==null||Employee(person) is not {}…
                return new(rule.Id,F.Day,minute,"cover",0,0,p.Cost,CoverText(w,p)){Person=person};  // ↳ Liefert eine neue Instanz mit (rule.Id,F.Day,minute,"cover",0,0,p.Cost…
            }  // ↳ Ende von Fallunterscheidung für RuleBook.ActionOf(rule.Trigger)
            case "list":{  // ↳ Behandelt den Wert "list"
                // Bis zur Grenze der Regel auffüllen, mit der Saat der Kultur auf den meisten Beeten. Steht sie schon in
                // dieser Menge auf der Liste oder wächst nichts mit Saat aus dem Fachmarkt, bleibt es bei der Meldung.
                if(ListSeed() is not {} k)return null;  // ↳ Liefert null, falls ListSeed() is not {} k
                var article=RangeGoods[k];  // ↳ Initialisiert article mit RangeGoods[k]
                int units=Math.Clamp(rule.Limit-F.Seeds.Values.Sum(),1,article.Shelf);  // ↳ Initialisiert units mit den begrenzten Wert aus (rule.Limit-F.Seeds.Values.Sum(),1,article…
                if((S.Retail?.List.Find(l=>l.Key==k)?.Units??0)>=units)return null;  // ↳ Liefert null, falls (S.Retail?.List.Find(l=>l.Key==k)?…
                return new(rule.Id,F.Day,minute,"list",0,0,0,$"{units} × {article.Name} auf die Einkaufsliste"){Item=k,Units=units};  // ↳ Liefert eine neue Instanz mit (rule.Id,F.Day,minute,"list",0,0,0…
            }  // ↳ Ende von Fallunterscheidung für RuleBook.ActionOf(rule.Trigger)
            case "room":{  // ↳ Behandelt den Wert "room"
                // Die Ware mit dem meisten freien Vorrat: in einer eigenen Küche einkochen, sonst auf dem Markt verkaufen,
                // so viel wie ein Gang trägt, zum Preis wie von Hand. Kauft dort niemand zu diesem Preis, bleibt es bei der Meldung.
                if(RoomGood() is not {} pick)return null;  // ↳ Liefert null, falls RoomGood() is not {} pick
                var (k,q,free)=pick;  // ↳ Setzt var (k,q,free) auf pick
                var name=Content.Goods[k].Name;  // ↳ Initialisiert name mit Content.Goods[k].Name
                if(CookPlan(k,q) is {} cook){  // ↳ Führt den Zweig aus, wenn CookPlan(k,q) is {} cook
                    var (kitchen,recipe)=cook;  // ↳ Setzt var (kitchen,recipe) auf cook
                    var g=Content.Goods[recipe];  // ↳ Initialisiert g mit Content.Goods[recipe]
                    return new(rule.Id,F.Day,minute,"cook",kitchen,0,g.Cost,  // ↳ Liefert eine neue Instanz mit (rule.Id,F.Day,minute,"cook",kitchen,0,g…
                        $"{g.Count} × {name} in Güte {Content.Quality[q]} zu {g.Name} einkochen für {Euro.Show(g.Cost)}"){Item=recipe,Grade=q,Units=g.Count};  // ↳ Übergibt $"{g.Count} × {name} in Güte {Content…
                }  // ↳ Ende von Bedingung CookPlan(k,q) is {} cook
                int n=Math.Min(free,TransportLimit(false));  // ↳ Initialisiert n mit den kleineren Wert aus (free,TransportLimit(false))
                decimal price=Game.Value(k,q,n);  // ↳ Initialisiert price mit Game.Value(k,q,n)
                if(n<1||price<=0||price>RuleBook.MaxPrice||!Buyers.Any(b=>b.Wallet>=price))return null;  // ↳ Liefert null, falls n<1||price<=0||price>RuleBook…
                return new(rule.Id,F.Day,minute,"sell",Market.Id,0,0,  // ↳ Liefert eine neue Instanz mit (rule.Id,F.Day,minute,"sell",Market.Id,0,0…
                    $"{n} × {name} in Güte {Content.Quality[q]} auf dem Markt verkaufen für {Euro.Show(price)}"){Item=k,Grade=q,Units=n,Price=price};  // ↳ Übergibt $"{n} × {name} in Güte {Content.Quality[q…
            }  // ↳ Ende von Fallunterscheidung für RuleBook.ActionOf(rule.Trigger)
            case "fleece":{  // ↳ Behandelt den Wert "fleece"
                // Vlies wie in der Wirkungskette, die gefährdetsten Beete zuerst. Selbst legt die Regel so viel, wie das
                // Kostenlimit des Tages und die Kasse nach dem Geld des Abends noch bezahlen. Reicht es für kein Beet, wird
                // der ganze Bedarf ein Vorschlag.
                int n=Math.Min(FleeceNeed(),RuleBook.MaxFleece);  // ↳ Initialisiert n mit den kleineren Wert aus (FleeceNeed(),RuleBook.MaxFleece)
                if(n<1)return null;  // ↳ Liefert null, falls n<1
                if(rule.Mode=="auto"){  // ↳ Führt den Zweig aus, wenn rule.Mode=="auto"
                    decimal today=S.Rules!.Log.Where(e=>e.Day==F.Day&&e.Rule==rule.Id&&e.Act=="auto").Sum(e=>e.Spent);  // ↳ Initialisiert today mit die Summe für S.Rules!.Log.Where(e=>e.Day==F.Day&&e.Rule…
                    decimal free=Math.Min(rule.Budget-today,F.Money-EveningNeed().Need);  // ↳ Was Kostenlimit und Kasse nach dem Geld des Abends noch hergeben (BP-079.01).
                    int afford=(int)Math.Max(0,free/FrostLedger.Fee);  // ↳ Nur ganze Beete aus dem heute noch freien Betrag bezahlen, der Rest wird ein Vorschlag.
                    if(afford>=1)n=Math.Min(n,afford);  // ↳ Setzt n auf den kleineren Wert aus (n,afford), falls afford>=1
                }  // ↳ Ende von Bedingung rule.Mode=="auto"
                return FleecePlan(rule,minute,n);  // ↳ Liefert FleecePlan(rule,minute,n)
            }  // ↳ Ende von Fallunterscheidung für RuleBook.ActionOf(rule.Trigger)
            default:return null;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für RuleBook.ActionOf(rule.Trigger)
    }  // ↳ Ende von RulePlan
    // So viele Beete in der Reihenfolge des Vlieses von Hand, dass jedes Beet ohne Vlies darunter ist, das Vlies heute Nacht
    // vor dem Erfrieren bewahrt. Die Reihenfolge stammt aus dem Angebot der Wirkungskette und nennt diese Beete zuerst.
    // Beete, die auch unter Vlies erfrieren, und ungefährdete Beete dahinter zählen nicht mit, wie bei „Heute am Hof“.
    int FleeceNeed(){  // ↳ Definiert FleeceNeed mit Rückgabetyp int
        if(!F.Tiles.Any(FleeceSaves))return 0;  // ↳ Ohne ein Beet, das Vlies rettet, kostet die Regel nichts (Codeprüfung vom 20.12.).
        var order=FleeceOffer(FrostLedger.Beds).Sites;  // ↳ Initialisiert order mit FleeceOffer(FrostLedger.Beds).Sites
        int need=0;  // ↳ Initialisiert need mit 0
        for(int i=0;i<order.Count;i++)  // ↳ Wiederholt den Schritt, solange i<order.Count
            if(F.Find(order[i]) is {} t&&FleeceSaves(t))need=i+1;  // ↳ Zählt bis zum letzten Beet, das Vlies heute Nacht wirklich schützt.
        return need;  // ↳ Liefert need
    }  // ↳ Ende von FleeceNeed
    RuleOffer FleecePlan(FarmRule rule,int minute,int n){  // ↳ Definiert FleecePlan mit Rückgabetyp RuleOffer
        decimal cost=FleeceOffer(n).Cost;  // ↳ Dasselbe Angebot wie beim manuellen Schutz bestimmt den Betrag.
        return new(rule.Id,F.Day,minute,"fleece",0,0,cost,$"Vlies über {Beds(n)} legen für {Euro.Show(cost)}"){Units=n};  // ↳ Liefert eine neue Instanz mit (rule.Id,F.Day,minute,"fleece",0,0,cost…
    }  // ↳ Ende von FleecePlan
    static string Beds(int n)=>n==1?"1 Beet":$"{n} Beete";  // ↳ Beds liefert je nach n==1 entweder "1 Beet" oder $"{n} Beete"
    // Ware mit dem meisten freien Vorrat am Haus, bei Gleichstand nach Schlüssel und Güte. Ware, die ein laufender
    // Liefervertrag in seiner Güte oder besser braucht, und Ware, die schon am Herd gebunden ist, bleiben liegen.
    (string K,int Q,int Free)? RoomGood(){  // ↳ Definiert RoomGood mit Rückgabetyp (string K,int Q,int Free)?
        (string K,int Q,int Free)? best=null;  // ↳ Initialisiert best mit null
        foreach(var key in S.Lots.Where(l=>l.Store==0).Select(l=>l.K).Distinct().Order(StringComparer.Ordinal))  // ↳ Verarbeitet jedes key aus S.Lots.Where(l=>l.Store==0).Select(l=>l.K)…
            for(int q=0;q<=2;q++){  // ↳ Wiederholt den Schritt, solange q<=2
                if(!Produce(key)||IngredientHeld(key,q)||Contracts.Any(d=>d.K==key&&q>=d.Grade))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !Produce(key)||IngredientHeld(key,q)||S…
                int free=AvailableStock(key,q);  // ↳ Initialisiert free mit AvailableStock(key,q)
                if(free>(best?.Free??0))best=(key,q,free);  // ↳ Setzt best auf (key,q,free), falls free>(best?.Free??0)
            }  // ↳ Ende von Zählschleife
        return best;  // ↳ Liefert best
    }  // ↳ Ende von RoomGood
    // Eigene Küche mit freiem Platz und ein Rezept für diese Ware: dieselben Bedingungen wie beim Einkochen von Hand
    // (CheckCooking). Ob der Hof gerade beschäftigt ist, prüft erst das Bestätigen.
    (int Kitchen,string Recipe)? CookPlan(string k,int q){  // ↳ Definiert CookPlan mit Rückgabetyp (int Kitchen,string Recipe)?
        foreach(var w in S.Workshops.OrderBy(w=>w.Id)){  // ↳ Verarbeitet jedes w aus S.Workshops.OrderBy(w=>w.Id)
            if(By(w.Id) is not {Kind:"kitchen",Owner:0})continue;  // ↳ Wechselt zum nächsten Durchlauf, falls By(w.Id) is not {Kind:"kitchen",Owner:0}
            foreach(var recipe in Content.Goods.Where(e=>e.Value.Count>0&&e.Value.Input==k&&RecipeOpen(e.Key)).Select(e=>e.Key).Order(StringComparer.Ordinal)){  // ↳ Nur Rezepte, die der Hof schon kann. Hausrezepte erst ab ihrer Küchenstufe (BP-070.08).
                var g=Content.Goods[recipe];  // ↳ Initialisiert g mit Content.Goods[recipe]
                var c=CheckCooking(w.Id,recipe,q);  // ↳ Initialisiert c mit CheckCooking(w.Id,recipe,q)
                if(c.Slots>0&&c.Free>=g.Count&&c.Shortfall==0&&c.Water>=PotWater&&MissingPackage(recipe)==null)return (w.Id,recipe);  // ↳ Liefert (w.Id,recipe), falls c.Slots>0&&c.Free>=g.Count&&c.Shortfall=…
            }  // ↳ Ende von Schleife über Content.Goods.Where(e=>e…
        }  // ↳ Ende von Schleife über S.Workshops.OrderBy(w=>w.Id)
        return null;  // ↳ Liefert null
    }  // ↳ Ende von CookPlan
    Result RunOffer(RuleOffer o){  // ↳ Definiert RunOffer mit Rückgabetyp Result
        switch(o.Action){  // ↳ Wählt den Fall für o.Action
            case "water":case "harvest":  // ↳ Behandelt den Wert "water"
                if(o.WaterDose is decimal dose){  // ↳ Den Verbrauch bei der Freigabe erneut gegen das heutige Wasserbuch prüfen.
                    if(o.Action!="water"||S.Rules?.Rules.Find(r=>r.Id==o.Rule)?.WaterCap is not int cap||F.Find(o.Site) is not {} tile||  // ↳ Eine gelöschte oder unpassende Vorgabe schützt keinen Auftrag.
                       By(o.Site) is not {Owner:0} plot||At(CentreOf(plot))?.Id!=o.Site||S.Water.Required(tile,null,null)!=dose||!FitsWaterCap(cap,dose))  // ↳ Auch eine inzwischen geteilte Fläche erneut zuordnen.
                        return No("Beet, Wasserrücklage und Hoflimit erneut prüfen.");  // ↳ Unzulässige Entscheidung ohne Wasserentnahme abweisen.
                    var result=Order("water",CentreOf(plot));  // ↳ Die normale Kanne, Belegung und Wegeprüfung verwenden.
                    if(result.Ok)Player.Jobs[^1]=Player.Jobs[^1] with{WaterCap=cap};  // ↳ Die bestätigte Grenze gilt weiter beim Laden oder bei einer Übergabe.
                    return result;  // ↳ Den wirklichen Auftragsstatus weitergeben.
                }  // ↳ Ende der mengenbegrenzten Vergabe.
                return By(o.Site) is {Owner:0} bed?Order(o.Action,CentreOf(bed)):No("Das Beet gehört nicht mehr zum Hof.");  // ↳ Liefert je nach By(o.Site) is {Owner:0}… entweder Order(o.Action… oder No("Das Beet…
            case "delivery":{  // ↳ Behandelt den Wert "delivery"
                var quote=WaterOffer(o.Litres);  // ↳ Initialisiert quote mit WaterOffer(o.Litres)
                if(quote.Ok&&quote.Cost!=o.Cost)return No("Der Wasserpreis hat sich geändert. Die Regel schlägt die Lieferung neu vor.");  // ↳ Ruft No auf, falls quote.Ok&&quote.Cost!=o.Cost
                return ConfirmWaterDelivery(quote);  // ↳ Liefert ConfirmWaterDelivery(quote)
            }  // ↳ Ende von Fallunterscheidung für o.Action
            case "cover":{  // ↳ Behandelt den Wert "cover"
                if(o.Person==null||Employee(o.Person) is not {} w)return No("Diese Person arbeitet nicht mehr auf deinem Hof.");  // ↳ Meldet die Ablehnung „Diese Person arbeitet nicht mehr auf deinem Hof.“, falls o.Person==null||Employee(o.Person) is…
                if(CoverFor(w) is not {} p)return No(CoverNote(w) is {Length:>0} note?note:$"{w.Name} fehlt heute und morgen in keiner Schicht.");  // ↳ Ruft No auf, falls CoverFor(w) is not {} p
                if(CoverText(w,p)!=o.Text)return No("Die Vertretung hat sich geändert. Die Regel schlägt sie neu vor.");  // ↳ Ruft No auf, falls CoverText(w,p)!=o.Text
                return StandIn(w.Key);  // ↳ Liefert StandIn(w.Key)
            }  // ↳ Ende von Fallunterscheidung für o.Action
            case "list":{  // ↳ Behandelt den Wert "list"
                if(o.Item is not {} k||!RangeGoods.TryGetValue(k,out var article))return No("Diesen Artikel führt der Fachmarkt nicht mehr.");  // ↳ Meldet die Ablehnung „Diesen Artikel führt der Fachmarkt nicht mehr.“, falls o.Item is not {} k||!RangeGoods…
                int had=S.Retail?.List.Find(l=>l.Key==k)?.Units??0;  // ↳ Initialisiert had mit S.Retail?.List.Find… oder ersatzweise 0
                if(had>=o.Units)return No($"{article.Name} steht schon mit {had} Stück auf der Einkaufsliste.");  // ↳ Ruft No auf, falls had>=o.Units
                var rows=(S.Retail?.List??[]).Where(l=>l.Key!=k).Append(new(k,o.Units)).ToList();  // ↳ Initialisiert rows mit eine Liste aus (S.Retail?.List??[]).Where(l=>l.Key!=k)…
                var saved=SaveBasket(rows);  // ↳ Initialisiert saved mit SaveBasket(rows)
                return saved.Ok?Yes($"{o.Units} × {article.Name} steht auf der Einkaufsliste."):saved;  // ↳ Liefert je nach saved.Ok entweder Yes($"{o.Units} ×… oder saved
            }  // ↳ Ende von Fallunterscheidung für o.Action
            case "cook":  // ↳ Behandelt den Wert "cook"
                if(o.Item==null||By(o.Site) is not {Kind:"kitchen",Owner:0})return No("Die Küche gehört nicht mehr zum Hof.");  // ↳ Meldet die Ablehnung „Die Küche gehört nicht mehr zum Hof.“, falls o.Item==null||By(o.Site) is not…
                return Prepare(o.Site,o.Item,o.Grade);  // ↳ Liefert Prepare(o.Site,o.Item,o.Grade)
            case "sell":{  // ↳ Behandelt den Wert "sell"
                // Derselbe Verkauf wie von Hand. Zahlt der Markt inzwischen anderes, wird nichts verkauft.
                if(o.Item==null)return No("Diese Ware gibt es nicht mehr.");  // ↳ Meldet die Ablehnung „Diese Ware gibt es nicht mehr.“, falls o.Item==null
                var name=Content.Goods[o.Item].Name;  // ↳ Initialisiert name mit Content.Goods[o.Item].Name
                if(Offer(o.Site,o.Item,o.Grade,o.Units) is not {} t)  // ↳ Ruft No auf, falls Offer(o.Site,o.Item,o.Grade,o.Units) is…
                    return No(Player.Jobs.Count>0||Player.Next!=null?"Schließe zuerst deine Arbeit ab.":  // ↳ Ruft No auf
                        $"Auf dem Markt nimmt gerade niemand {o.Units} × {name} für {Euro.Show(o.Price)}. Der Vorschlag bleibt bis zum Abend offen.");  // ↳ Ergänzt die Argumente von No
                if(t.Units!=o.Units||t.Price!=o.Price)  // ↳ Ruft No auf, falls t.Units!=o.Units||t.Price!=o.Price
                    return No($"Der Markt zahlt inzwischen {Euro.Show(t.Price)} für {t.Units} × {name}. Der Vorschlag entfällt zur nächsten vollen Stunde.");  // ↳ Ruft No auf
                return Ship(t);  // ↳ Liefert Ship(t)
            }  // ↳ Ende von Fallunterscheidung für o.Action
            case "fleece":  // ↳ Behandelt den Wert "fleece"
                // Dasselbe Angebot wie in der Wirkungskette. Fehlt Geld, bleibt der Vorschlag bis zum Abend offen.
                return ConfirmFleece(FleeceOffer(o.Units));  // ↳ Liefert ConfirmFleece(FleeceOffer(o.Units))
            default:return No("Diese Handlung kennt der Hof nicht.");  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für o.Action
    }  // ↳ Ende von RunOffer
    // Geld, das der heutige Abend in der Reihenfolge von CloseDate verlangt: offene Löhne, Kühlstrom der Nachtvorschau,
    // Vertragsstrafe, Police, Rate und Steuern, wie Ruhefenster und Kassenprognose sie rechnen (BP-071.10). What nennt die
    // Posten über null. Die Strafe nimmt nur, was in der Kasse ist: Sie zählt allein dann, wenn danach Police, Rate oder
    // Steuern folgen, sonst hielte eine Regel Geld nur für die Strafe zurück.
    (decimal Need,string What) EveningNeed(){  // ↳ Betrag und Posten des Abends.
        var ahead=AheadOfCredit();decimal rate=RateOn(F.Day),tax=TaxTonight;  // ↳ Posten vor dem Kredit, dazu Rate und Steuern.
        (decimal Amount,string Name)[] due=Bank.Loan is {Crisis:>0}?[(RecoveryNeed(tax)-tax,"Sanierung"),(tax,"Steuern")]:[(rate,"Rate"),(tax,"Steuern")];  // ↳ In der Sanierung bindet der Abend nur seinen Bedarf (BP-072.06), bis zum 23.12. nichts.
        decimal later=ahead[^1].Amount+due.Sum(p=>p.Amount);  // ↳ Was nach der Strafe noch abgeht.
        (decimal Amount,string Name)[] parts=[..ahead.Where(p=>p.Name!=Penalty||later>0),..due];  // ↳ Dieselben Posten wie im Ruhefenster und in „Heute am Hof“.
        return (parts.Sum(p=>p.Amount),Named(parts));  // ↳ Summe und Aufzählung der fälligen Posten.
    }  // ↳ Ende von EveningNeed
    // Eine Regel, die selbst handelt, gibt nur aus, was nach dem Geld des Abends übrig ist. Sonst nennt die Meldung Betrag,
    // Posten und Fehlbetrag, und der Auftrag wird ein Vorschlag, den der Spieler trotzdem bestätigen kann (BP-079.01).
    // Bis zum 22.12. gab eine Regel bis zum Kostenlimit aus, auch wenn danach Rate oder Steuern des Abends offen blieben.
    string? EveningHeld(decimal cost){  // ↳ cost sind die Kosten des Auftrags, null heißt frei.
        if(cost<=0)return null;  // ↳ Gießen, Ernten und die Einkaufsliste kosten nichts.
        var (need,what)=EveningNeed();decimal left=F.Money-cost;  // ↳ Bedarf des Abends und Kasse nach dem Auftrag.
        return need<=0||left>=need?null:$"Heute Abend braucht die Kasse {Euro.Show(need)} für {what}. Mit diesem Auftrag fehlten {Euro.Show(need-left)}.";  // ↳ Ohne Bedarf entscheidet der Auftrag selbst über die Kasse.
    }  // ↳ Ende von EveningHeld

    // Saat für die Einkaufsliste: die Kultur auf den meisten Beeten, deren Saat der Fachmarkt als Saatgut führt.
    // Bei gleich vielen Beeten entscheidet der Schlüssel, damit Vorschlag und Probe dasselbe ergeben.
    string? ListSeed()=>F.Tiles.Where(t=>t.Bed&&t.Crop!=""&&RangeGoods.TryGetValue(t.Crop,out var a)&&a.Kind==SupplyKind.Saatgut)  // ↳ ListSeed liefert den ersten Treffer oder den Standardwert aus F.Tiles.Where(t=>t…
        .GroupBy(t=>t.Crop).OrderByDescending(g=>g.Count()).ThenBy(g=>g.Key,StringComparer.Ordinal).Select(g=>g.Key).FirstOrDefault();  // ↳ Ergänzt die Argumente von F.Tiles.Where(t=>t.Bed&&t…

    bool FitsWaterCap(int cap,decimal litres)=>RuleWaterBlock(cap,litres,0)==null;  // ↳ Auch vor Ort zählt nur der tatsächliche Verbrauch.
    internal string? RuleWaterBlock(int cap,decimal litres,decimal planned){  // ↳ Bei der Routenvorschau zählen vorherige Gaben desselben Tages mit.
        if(!RuleBook.ValidCap(cap)||litres<=0)return "Gießmenge neu prüfen";  // ↳ Ungültige Mengen niemals als freien Rest behandeln.
        if(litres+planned>cap-S.Water.Daily)return $"Hoflimit von {cap} l reicht nicht";  // ↳ Handarbeit verbraucht Wasser, hat selbst aber kein Limit.
        return WaterHeld(litres+planned,MorningSettings.Keep,"Wasserrücklage zu knapp");  // ↳ Rücklage und Wasser für besetzte Tränken bleiben (BP-052.02). Das bloße Füllen der Kanne zählt nicht als Verbrauch.
    }  // ↳ Für eine kleinere Gabe ist weiterhin eine ausdrückliche Wahl nötig.
    public Result SetRuleWaterCap(string id,int? cap){  // ↳ Für eine ausgewählte Feuchteregel den gesamten heutigen Verbrauch einbeziehen.
        if(S.Rules?.Rules.Find(r=>r.Id==id) is not {Trigger:"dry"} rule)return No("Wähle eine Feuchteregel.");  // ↳ Andere Regeln erwerben keine fremde Begrenzung.
        if(cap is int value&&!RuleBook.ValidCap(value))return No("Wähle eine angezeigte Litergrenze.");  // ↳ Keine heimliche Rundung.
        if(rule.WaterCap==cap)return No("Diese Grenze gilt bereits.");  // ↳ Doppelte Eingabe verwirft keinen Vorschlag.
        DropOffers(id);rule.WaterCap=cap;Revision++;  // ↳ Vorschläge verwerfen, bereits erteilte Aufträge behalten ihre eigene Grenze.
        return Yes(cap==null?"Feuchteregel ohne Hoflimit.":$"Feuchteregel bis {cap} l Hofverbrauch am Tag. Bereits erteilte Aufträge bleiben bestehen.");  // ↳ Nur eine Vorgabe ändern, nichts gießen.
    }  // ↳ Ende der Wahl des Tageslimits.
    public Result SetRuleRank(string id,int rank){  // ↳ Die Ausführungsfolge ändern, ohne offene Vorschläge oder Einträge anzutasten.
        if(rank is <1 or >6)return No("Wähle eine Stufe von Sofort bis Freie Kapazität.");  // ↳ Keine nicht auswählbaren Stufen speichern.
        if(S.Rules?.Rules.Find(r=>r.Id==id) is not {} rule)return No("Diese Regel gibt es nicht mehr.");  // ↳ Die unveränderliche Kennung schützt vor veralteter Auswahl.
        if(rank==rule.Priority)return No("Diese Stufe ist bereits gewählt.");  // ↳ Ein zweiter Klick löst keinen neuen Prüfungslauf aus.
        rule.Rank=rank==NormalRank?null:rank;Revision++;  // ↳ Normal entspricht der ursprünglichen Reihenfolge.
        return Yes($"{RuleTitle(rule)} · {RankNames[rank]} ab der nächsten Prüfung.");  // ↳ Erst die nächste volle Stunde wendet die Wahl an.
    }  // ↳ Ende der Vorrangwahl.
    public IEnumerable<FarmRule> OrderedRules()=>FarmRules.Where(r=>r.On).OrderBy(r=>r.Priority);  // ↳ Die stabile Sortierung wahrt bei gleicher Stufe die Anlagefolge, auch nach dem Laden.
    public Result SwitchRule(string id,bool on){  // ↳ Definiert SwitchRule mit Rückgabetyp Result
        if(S.Rules?.Rules.FirstOrDefault(r=>r.Id==id) is not {} rule)return No("Diese Regel gibt es nicht.");  // ↳ Meldet die Ablehnung „Diese Regel gibt es nicht.“, falls S.Rules?.Rules.FirstOrDefault(r=>r.Id=…
        if(rule.On==on)return No(on?"Die Regel ist schon an.":"Die Regel ist schon aus.");  // ↳ Ruft No auf, falls rule.On==on
        rule.On=on;Revision++;  // ↳ Setzt rule.On auf on
        if(!on)DropOffers(rule.Id);  // ↳ Ruft DropOffers mit rule.Id auf, falls !on
        return Yes(on?$"Regel „{RuleTitle(rule)}“ ist wieder an.":$"Regel „{RuleTitle(rule)}“ ruht.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von SwitchRule

    public Result RemoveRule(string id){  // ↳ Definiert RemoveRule mit Rückgabetyp Result
        if(S.Rules?.Rules.FirstOrDefault(r=>r.Id==id) is not {} rule)return No("Diese Regel gibt es nicht.");  // ↳ Meldet die Ablehnung „Diese Regel gibt es nicht.“, falls S.Rules?.Rules.FirstOrDefault(r=>r.Id=…
        S.Rules.Rules.Remove(rule);DropOffers(rule.Id);Revision++;  // ↳ Entfernt rule aus S.Rules.Rules
        // Der Verlauf bleibt, damit frühere Meldungen nachvollziehbar sind.
        return Yes($"Regel „{RuleTitle(rule)}“ entfernt.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von RemoveRule

    // Wird aus Advance mit der Uhrzeit vor und nach dem Teilschritt aufgerufen. Prüft genau einmal je volle Stunde.
    internal void RulesBetween(double from,double to){  // ↳ Definiert die Aktion RulesBetween
        if(S.Rules is not {Rules.Count:>0})return;  // ↳ Beendet den Aufruf, falls S.Rules is not {Rules.Count:>0}
        if(Math.Floor(to/60)<=Math.Floor(from/60))return;  // ↳ Beendet den Aufruf, falls Math.Floor(to/60)<=Math.Floor(from/60)
        CheckRules();  // ↳ Ruft CheckRules auf
    }  // ↳ Ende von RulesBetween

    // Prüft alle eingeschalteten Regeln und gibt zurück, wie viele sich gemeldet haben.
    public int CheckRules(){  // ↳ Definiert CheckRules mit Rückgabetyp int
        if(S.Rules is not {} book)return 0;  // ↳ Liefert 0, falls S.Rules is not {} book
        int fired=0,minute=Math.Clamp((int)F.Minutes,0,1439);  // ↳ Legt fired, minute vom Typ int an
        // Vorschläge gelten bis zum Abend. Trifft ihr Auslöser nicht mehr zu, entfallen sie mit Eintrag im Verlauf.
        if(book.Offers is {} stale){  // ↳ Führt den Zweig aus, wenn book.Offers is {} stale
            stale.RemoveAll(o=>o.Day<F.Day);  // ↳ Ruft stale.RemoveAll mit o=>o.Day<F.Day auf
            foreach(var o in stale.ToList())  // ↳ Verarbeitet jedes o aus stale.ToList()
                if(OfferStale(o) is {} why){stale.Remove(o);LogRule(o,"no",$"Vorschlag entfällt: {why}",0);}  // ↳ Führt den Zweig aus, wenn OfferStale(o) is {} why
            if(stale.Count==0)book.Offers=null;  // ↳ Setzt book.Offers auf null, falls stale.Count==0
        }  // ↳ Ende von Bedingung book.Offers is {} stale
        foreach(var rule in OrderedRules()){  // ↳ Den nächsten Auslöser erst nach dem tatsächlichen Ergebnis der vorherigen Regel prüfen.
            if(!rule.On||book.Log.Count(e=>e.Day==F.Day&&e.Rule==rule.Id&&e.Counts)>=rule.Daily)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !rule.On||book.Log.Count(e=>e.Day==F…
            if(RuleHit(rule) is not {} hit)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls RuleHit(rule) is not {} hit
            // Derselbe Befund meldet sich am selben Tag nur einmal, auch wenn das Tageslimit höher ist.
            if(book.Log.Any(e=>e.Day==F.Day&&e.Rule==rule.Id&&e.Site==hit.Site&&e.Text==hit.Text))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls book.Log.Any(e=>e.Day==F.Day&&e.Rule=…
            string text=hit.Text;string? act=null,deed=null;decimal spent=0;  // ↳ Initialisiert text mit hit.Text
            if(rule.Mode!=null&&RulePlan(rule,hit.Site,hit.Person,minute) is {} plan){  // ↳ Führt den Zweig aus, wenn rule.Mode!=null&&RulePlan(rule,hit.Site…
                // Je Handlung und Ort, bei Vertretungen je Person, steht nur ein Vorschlag offen, auch wenn zwei Regeln ihn auslösen.
                bool open=book.Offers?.Exists(o=>o.Action==plan.Action&&o.Site==plan.Site&&o.Person==plan.Person)==true;  // ↳ Initialisiert open mit book.Offers?.Exists(o=>o.Action==plan…
                decimal today=book.Log.Where(e=>e.Day==F.Day&&e.Rule==rule.Id&&e.Act=="auto").Sum(e=>e.Spent);  // ↳ Initialisiert today mit die Summe für book.Log.Where(e=>e.Day==F.Day&&e.Rule=…
                string? why=open?"Der Vorschlag steht schon offen.":null;  // ↳ Initialisiert why mit je nach open entweder "Der Vorschlag… oder null
                if(rule.Mode=="auto"&&!open){  // ↳ Führt den Zweig aus, wenn rule.Mode=="auto"&&!open
                    // Zuerst das Geld des Abends: Fehlt es, hilft ein höheres Kostenlimit nicht, und die Meldung nennt den wahren Grund.
                    if(EveningHeld(plan.Cost) is {} held)why=held;  // ↳ Löhne, Kühlstrom, Vertragsstrafe, Police, Rate und Steuern des Abends bleiben in der Kasse, der Auftrag wird ein Vorschlag (BP-079.01).
                    else if(today+plan.Cost>rule.Budget)why=$"Das Kostenlimit von {rule.Budget} € für heute reicht nicht.";  // ↳ Setzt why auf $"Das Kostenlimit von {rule.Budget} € für…, falls today+plan.Cost>rule.Budget
                    else{  // ↳ Führt den Alternativzweig aus
                        var done=RunOffer(plan);  // ↳ Initialisiert done mit RunOffer(plan)
                        if(done.Ok){text+=$" Selbst erledigt: {plan.Text}.";act="auto";deed=plan.Text;spent=plan.Cost;}  // ↳ Führt den Zweig aus, wenn done.Ok
                        else why=done.Message;  // ↳ Führt den Alternativzweig aus
                    }  // ↳ Ende von Alternativzweig
                }  // ↳ Ende von Bedingung rule.Mode=="auto"&&!open
                // Wenn die letzte erlaubte Meldung nur einen Teil finanziert, hängt der Rest an derselben Meldung.
                // Ein manuell bestätigter Rest ist keine weitere automatische Ausgabe.
                if(act=="auto"&&plan.Action=="fleece"&&book.Log.Count(e=>e.Day==F.Day&&e.Rule==rule.Id&&e.Counts)+1>=rule.Daily&&  // ↳ Führt den Zweig aus, wenn act=="auto"&&plan.Action=="fleece"&&book…
                    FleeceNeed() is >0 and var rest){  // ↳ Ruft FleeceNeed auf
                    var remainder=FleecePlan(rule,minute,Math.Min(rest,RuleBook.MaxFleece));  // ↳ Initialisiert remainder mit FleecePlan(rule,minute,Math.Min(rest…
                    if((book.Offers?.Count??0)<RuleBook.MaxOffers){  // ↳ Führt den Zweig aus, wenn (book.Offers?.Count??0)<RuleBook…
                        (book.Offers??=[]).Add(remainder);  // ↳ Ergänzt remainder in (book.Offers??=[])
                        text+=$" Rest als Vorschlag: {remainder.Text}. Bestätigen im Hofbuch unter Regeln.";  // ↳ Ergänzt text um $" Rest als Vorschlag:…
                        deed+=" · Rest als Vorschlag: "+remainder.Text;  // ↳ Ergänzt deed um " · Rest als Vorschlag: "…
                    }else text+=" Weitere Beete gefährdet. Sechs Vorschläge sind bereits offen.";  // ↳ Ende von Bedingung (book.Offers?.Count??0)<RuleBook…
                }  // ↳ Ende von Bedingung act=="auto"&&plan.Action=…
                if(act==null&&!open){  // ↳ Führt den Zweig aus, wenn act==null&&!open
                    if((book.Offers?.Count??0)>=RuleBook.MaxOffers)why="Es stehen schon sechs Vorschläge offen.";  // ↳ Setzt why auf "Es stehen schon sechs Vorschläge offen.", falls (book.Offers?.Count??0)>=RuleBook…
                    else{  // ↳ Führt den Alternativzweig aus
                        (book.Offers??=[]).Add(plan);  // ↳ Ergänzt plan in (book.Offers??=[])
                        text+=$" Vorschlag: {plan.Text}. Bestätigen im Hofbuch unter Regeln.";  // ↳ Ergänzt text um $" Vorschlag: {plan.Text}.…
                        if(rule.Mode=="auto"&&why!=null)text+=$" Selbst ging es nicht: {why}";  // ↳ Ergänzt text um $" Selbst ging es nicht:…, falls rule.Mode=="auto"&&why!=null
                        act="ask";deed=plan.Text;  // ↳ Setzt act auf "ask"
                    }  // ↳ Ende von Alternativzweig
                }  // ↳ Ende von Bedingung act==null&&!open
            }  // ↳ Ende von Bedingung rule.Mode!=null&&RulePlan(rule…
            AddNotice(text,hit.Kind,hit.Site);  // ↳ Ruft AddNotice auf
            book.Log.Add(new(F.Day,minute,rule.Id,hit.Text,hit.Site){Act=act,Deed=deed,Spent=spent});  // ↳ Ergänzt new(F.Day,minute,rule.Id,hit… in book.Log
            if(book.Log.Count>RuleBook.MaxLog)book.Log.RemoveRange(0,book.Log.Count-RuleBook.MaxLog);  // ↳ Ruft book.Log.RemoveRange auf, falls book.Log.Count>RuleBook.MaxLog
            fired++;  // ↳ Erhöht fired um eins
        }  // ↳ Ende von Schleife über book.Rules
        return fired;  // ↳ Liefert fired
    }  // ↳ Ende von CheckRules

    (string Text,int Site,BulletinKind Kind,string? Person)? RuleHit(FarmRule rule){  // ↳ Definiert RuleHit mit Rückgabetyp (string Text,int Site,BulletinKind Kind…
        switch(rule.Trigger){  // ↳ Wählt den Fall für rule.Trigger
            case "dry":{  // ↳ Behandelt den Wert "dry"
                var bed=F.Tiles.Where(t=>t.Crop!=""&&!t.Ready&&Game.Moisture(t)<rule.Limit)  // ↳ Initialisiert bed mit den ersten Treffer oder den Standardwert aus F.Tiles.Where(t=>t.Crop!…
                    .Where(t=>rule.Mode==null||rule.WaterCap is not int cap||!Game.Wet(t)&&FitsWaterCap(cap,S.Water.Required(t,null,null)))  // ↳ Eine zu große Gabe überspringen und nach einem vollständig versorgbaren Beet suchen.
                    .OrderBy(t=>Game.Moisture(t)).ThenBy(t=>t.Id).FirstOrDefault();  // ↳ Ergänzt die Argumente von F.Tiles.Where(t=>t.Crop!…
                if(bed==null)return null;  // ↳ Liefert null, falls bed==null
                int dry=F.Tiles.Count(t=>t.Crop!=""&&!t.Ready&&Game.Moisture(t)<rule.Limit);  // ↳ Initialisiert dry mit F.Tiles.Count(t=>t.Crop!=""&&!t…
                string more=dry>1?$" Insgesamt {dry} Beete liegen darunter.":"";  // ↳ Initialisiert more mit je nach dry>1 entweder $" Insgesamt… oder ""
                return ($"Regel: {Content.Goods[bed.Crop].Name} auf Beet {bed.Id} hat {Game.Moisture(bed)} % Feuchte, unter {rule.Limit} %.{more}",bed.Id,BulletinKind.Warning,null);  // ↳ Liefert ($"Regel: {Content.Goods[bed.Crop].Name}…
            }  // ↳ Ende von Fallunterscheidung für rule.Trigger
            case "seeds":{  // ↳ Behandelt den Wert "seeds"
                int seeds=F.Seeds.Values.Sum();  // ↳ Initialisiert seeds mit die Summe für F.Seeds.Values
                if(seeds>=rule.Limit)return null;  // ↳ Liefert null, falls seeds>=rule.Limit
                return ($"Regel: Im Vorrat liegen noch {seeds} Samen, unter {rule.Limit}. Der Fachmarkt liefert Saatgut nach.",0,BulletinKind.Supply,null);  // ↳ Liefert ($"Regel: Im Vorrat liegen noch {seeds}…
            }  // ↳ Ende von Fallunterscheidung für rule.Trigger
            case "ripe":{  // ↳ Behandelt den Wert "ripe"
                int ready=F.Tiles.Count(t=>t.Ready&&!CrossProtected(t));  // ↳ Geschützte Pflanzen lösen keine automatisierte Frischernte aus.
                if(ready<rule.Limit)return null;  // ↳ Liefert null, falls ready<rule.Limit
                var first=F.Tiles.Where(t=>t.Ready&&!CrossProtected(t)).OrderBy(t=>t.Id).First();  // ↳ Wählt nur unter den zuvor gezählten Beeten.
                return ($"Regel: {ready} {(ready==1?"Beet ist":"Beete sind")} erntereif, zuerst Beet {first.Id}.",first.Id,BulletinKind.Harvest,null);  // ↳ Liefert ($"Regel: {ready} {(ready==1?"Beet…
            }  // ↳ Ende von Fallunterscheidung für rule.Trigger
            case "well":{  // ↳ Behandelt den Wert "well"
                decimal well=S.Water.Well;  // ↳ Initialisiert well mit S.Water.Well
                if(well>=rule.Limit)return null;  // ↳ Liefert null, falls well>=rule.Limit
                return ($"Regel: Im Brunnen stehen noch {Measures.Show(well,Unit.Litre)}, unter {rule.Limit} l.",0,BulletinKind.Warning,null);  // ↳ Liefert ($"Regel: Im Brunnen stehen noch {Measures…
            }  // ↳ Ende von Fallunterscheidung für rule.Trigger
            case "store":{  // ↳ Behandelt den Wert "store"
                int share=StoreShare();  // ↳ Initialisiert share mit StoreShare()
                if(share<rule.Limit)return null;  // ↳ Liefert null, falls share<rule.Limit
                return ($"Regel: Das Lager ist zu {share} % belegt, Grenze {rule.Limit} %.",0,BulletinKind.Supply,null);  // ↳ Liefert ($"Regel: Das Lager ist zu {share} %…
            }  // ↳ Ende von Fallunterscheidung für rule.Trigger
            case "deal":{  // ↳ Behandelt den Wert "deal"
                var due=Contracts.Where(x=>x.Next-F.Day<=rule.Limit).Select(x=>(Deal:x,Evening:RemainingDealWeeks(x)[0])).FirstOrDefault(x=>x.Evening.Evening.Stock<x.Deal.Units);  // ↳ Ein gedeckter früherer Termin verdeckt keine offene Zusage eines anderen Abnehmers.
                if(due.Deal is not {} d)return null;  // ↳ Keine Meldung ohne absehbare Lücke.
                int left=d.Next-F.Day;var next=due.Evening;var evening=next.Evening;  // ↳ Frist und Fehlmenge gehören demselben Abnehmer.
                int today=DealStock(d.K,d.Grade);  // ↳ Der Unterschied zur verfügbaren Hausware heute erklärt den nahenden Verfall.
                string when=left==0?"heute Abend":left==1?"morgen":$"in {left} Tagen";  // ↳ Den Vorlauf in ganzen Spieltagen nennen.
                string notice=today>evening.Stock&&S.FurtherDeals==null?  // ↳ Für Ware am letzten haltbaren Abend erscheint kein vorzeitiger Verfall.
                    $"Regel: {d.Units} × {Content.Goods[d.K].Name} für {Content.Buyers[d.Buyer].Name} {when} fällig. Bis Tag {next.Day} halten ohne weitere Kühlung {evening.Stock} von {today} Stück.":  // ↳ Die Prognose nimmt keine künftige Kühlung vorweg.
                    $"Regel: Die Vertragslieferung von {d.Units} {Content.Goods[d.K].Name} an {Content.Buyers[d.Buyer].Name} ist {when} fällig, im Vorrat liegen nur {evening.Stock}.";  // ↳ Bei reiner Bestandslücke bleibt die bestehende Meldung erhalten.
                if(evening.Growing>0)notice+=$" Erwartete Ernte von {evening.Growing} Stück noch nicht im Haus.";  // ↳ Erwartete Ware ist erst nach der Einlagerung gesichert.
                return (notice,0,BulletinKind.Supply,null);  // ↳ Nur melden, weder reservieren noch verkaufen oder eine Strafe buchen.
            }  // ↳ Ende von Fallunterscheidung für rule.Trigger
            case "frost":{  // ↳ Behandelt den Wert "frost"
                // Dieselbe Warnung wie in Hofpost und Wirkungskette: Beete, deren Nacht heute unter die Frostgrenze ihrer Kultur fällt.
                var (low,stage)=FrostTonight;  // ↳ Setzt var (low,stage) auf FrostTonight
                if(stage==0)return null;  // ↳ Liefert null, falls stage==0
                // Zuerst das Beet, das auch das Vlies zuerst deckt. Beete, die schon unter Vlies erfrieren, stehen zuletzt.
                var rank=FleeceOffer(FrostLedger.Beds).Sites.Select((id,i)=>(id,i)).ToDictionary(x=>x.id,x=>x.i);  // ↳ Initialisiert rank mit FleeceOffer(FrostLedger.Beds).Sites.Select…
                var risk=F.Tiles.Where(FrostThreat).OrderBy(t=>rank.TryGetValue(t.Id,out int i)?i:int.MaxValue).ThenBy(t=>t.Id).ToList();  // ↳ Initialisiert risk mit eine Liste aus F.Tiles.Where(FrostThreat).OrderBy(t=>rank…
                if(risk.Count==0||risk.Count<rule.Limit)return null;  // ↳ Liefert null, falls risk.Count==0||risk.Count<rule.Limit
                var first=risk[0];  // ↳ Initialisiert first mit risk[0]
                return ($"Regel: {FrostStageName(stage)} erwartet, heute Nacht bis {low} °C. {(risk.Count==1?"1 Beet fällt":$"{risk.Count} Beete fallen")} unter die Frostgrenze, zuerst {Content.Goods[first.Crop].Name} auf Beet {first.Id}.",  // ↳ Liefert ($"Regel: {FrostStageName(stage)} erwartet…
                    first.Id,BulletinKind.Warning,null);  // ↳ Übergibt first.Id
            }  // ↳ Ende von Fallunterscheidung für rule.Trigger
            case "cash":{  // ↳ Behandelt den Wert "cash"
                if(F.Money>=rule.Limit)return null;  // ↳ Liefert null, falls F.Money>=rule.Limit
                return ($"Regel: In der Kasse liegen {Euro.Show(F.Money)}, unter {rule.Limit} €.",0,BulletinKind.Warning,null);  // ↳ Liefert ($"Regel: In der Kasse liegen {Euro.Show(F…
            }  // ↳ Ende von Fallunterscheidung für rule.Trigger
            case "absent":{  // ↳ Behandelt den Wert "absent"
                // Zuerst die Schicht, die am frühesten beginnt, bei gleicher Zeit nach Kennung.
                Worker? who=null;(int Day,int Start,string Why) gap=default;int lead=int.MaxValue;  // ↳ Initialisiert who mit null
                foreach(var w in Crew.OrderBy(c=>c.Key,StringComparer.Ordinal)){  // ↳ Verarbeitet jedes w aus Crew.OrderBy(c=>c.Key,StringComparer…
                    if(Uncovered(w) is not {} g)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Uncovered(w) is not {} g
                    int l=Math.Max(0,(g.Day-F.Day)*1440+g.Start-(int)F.Minutes);  // ↳ Initialisiert l mit den größeren Wert aus (0,(g.Day-F.Day)*1440+g.Start-(int)F…
                    if(l>rule.Limit*60||l>=lead)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls l>rule.Limit*60||l>=lead
                    who=w;gap=g;lead=l;  // ↳ Setzt who auf w
                }  // ↳ Ende von Schleife über Crew.OrderBy(c=>c.Key…
                if(who==null)return null;  // ↳ Liefert null, falls who==null
                string text=$"Regel: {who.Name} fehlt {(gap.Day==F.Day?"heute":"morgen")} ab {Clock(gap.Start)} Uhr ({gap.Why}), noch springt niemand ein.";  // ↳ Initialisiert text mit $"Regel: {who.Name} fehlt {(gap.Day==F…
                // Ohne Handlung, oder wenn niemand einspringen kann, nennt die Meldung den Vorschlag oder den Grund wie das Fenster Personal.
                if(rule.Mode==null||CoverFor(who)==null)text+=" "+CoverNote(who);  // ↳ Ergänzt text um " "+CoverNote(who), falls rule.Mode==null||CoverFor(who)==null
                return (text,0,BulletinKind.Warning,who.Key);  // ↳ Liefert (text,0,BulletinKind.Warning,who.Key)
            }  // ↳ Ende von Fallunterscheidung für rule.Trigger
            default:return null;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für rule.Trigger
    }  // ↳ Ende von RuleHit

    // Die nächste fehlende Vertragsschicht von heute ab jetzt oder morgen, für die noch niemand einspringt.
    // Beginn und Grund stammen aus dem Vorschlag des Fensters Personal, sonst aus der verpassten Schicht.
    (int Day,int Start,string Why)? Uncovered(Worker w){  // ↳ Definiert Uncovered mit Rückgabetyp (int Day,int Start,string Why)?
        if(w.Kind==Contract.Aushilfe||StandInBy(w)!=null||CoverNote(w)=="")return null;  // ↳ Liefert null, falls w.Kind==Contract.Aushilfe||StandInBy(w)!…
        if(CoverFor(w) is {} p)return (p.Day,p.Start,p.Why);  // ↳ Liefert (p.Day,p.Start,p.Why), falls CoverFor(w) is {} p
        int now=(int)F.Minutes;  // ↳ Initialisiert now mit (int)F.Minutes
        for(int d=F.Day;d<=F.Day+1;d++)  // ↳ Wiederholt den Schritt, solange d<=F.Day+1
            if(MissedShift(w,d) is {} m&&(d>F.Day||m.Start+m.Minutes>now))return (d,d==F.Day?Math.Max(m.Start,now):m.Start,m.Kind);  // ↳ Liefert (d,d==F.Day?Math.Max(m.Start,now):m.Start…, falls MissedShift(w,d) is {} m&&(d>F.Day||m…
        return null;  // ↳ Liefert null
    }  // ↳ Ende von Uncovered
    string CoverText(Worker w,CoverPlan p)=>  // ↳ CoverText liefert $"{p.Name.Split(' ')[0]} vertritt {w.Name…
        $"{p.Name.Split(' ')[0]} vertritt {w.Name.Split(' ')[0]} am {WeekdayNames[Weekday(p.Day)]} von {Clock(p.Start)} bis {Clock(p.Start+p.Minutes)} Uhr für {Euro.Show(p.Cost)}";  // ↳ Ergänzt die Deklaration von CoverText
}  // ↳ Ende von Valley
