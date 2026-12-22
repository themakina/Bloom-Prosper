using System.Text.RegularExpressions;  // ↳ Importiert System.Text.RegularExpressions
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum BedTopic { Symptoms, Water, Care, Site, Harvest, Unknown, OtherCrop }  // ↳ Definiert die Aufzählung BedTopic

public readonly record struct BedReply(string Heading,string Finding,string Action);  // ↳ Definiert den Datensatz BedReply

public sealed record BedWork(string Tool,string Description,string Block);  // ↳ Definiert den Datensatz BedWork

public sealed record BedAdvice(int Id,string Crop,string Stamp,string Observation,string LastCare,  // ↳ Definiert den Datensatz BedAdvice
    string Cause,string Next,decimal Missing,decimal Dose,WaterPreview Water,string Block)  // ↳ Übernimmt Cause vom Typ string
{  // ↳ Beginn von BedAdvice
    public string LastWater {get;init;}="";  // ↳ Definiert die Eigenschaft LastWater vom Typ string
    public string Trend {get;init;}="";  // ↳ Definiert die Eigenschaft Trend vom Typ string
    public string Outlook {get;init;}="";  // ↳ Definiert die Eigenschaft Outlook vom Typ string
    public string Exposure {get;init;}="";  // ↳ Definiert die Eigenschaft Exposure vom Typ string
    public string Ripeness {get;init;}="";  // ↳ Definiert die Eigenschaft Ripeness vom Typ string
    public BedWork? FollowUp {get;init;}  // ↳ Definiert die Eigenschaft FollowUp vom Typ BedWork?
    public bool CanPour=>Block==""&&Dose>0;  // ↳ CanPour liefert Block==""&&Dose>0

    static readonly (string Key,string Stem)[] Varieties=[  // ↳ Initialisiert Varieties mit [ ("tomato","tomat"),("lettuce","salat"),…
        ("tomato","tomat"),("lettuce","salat"),("pumpkin","kuerbis"),("radish","radies"),  // ↳ Ergänzt das Feld Varieties
        ("carrot","moehr"),("carrot","karott"),("berry","erdbeer"),("lavender","lavendel"),  // ↳ Ergänzt das Feld Varieties
        ("sunflower","sonnenblum"),("chard","mangold"),("beet","rote bete"),("beet","rote beete"),  // ↳ Ergänzt das Feld Varieties
        ("spinach","spinat"),("kale","gruenkohl"),("kohlrabi","kohlrabi"),("pea","erbse"),  // ↳ Ergänzt das Feld Varieties
        ("bean","bohn"),("zucchini","zucchin"),("basil","basilikum"),("chive","schnittlauch"),  // ↳ Ergänzt das Feld Varieties
        ("apple","apfel"),("apple","aepfel"),  // ↳ Ergänzt das Feld Varieties
        ("pear","birne"),("cherry","kirsche"),("quince","quitte"),("plum","zwetschg"),("plum","pflaume"),  // ↳ Baumfrüchte (BP-034.03) wachsen nicht im Beet, eine Frage nach ihnen gilt einer anderen Pflanze.
        ("apricot","aprikose"),("peach","pfirsich"),("pomegranate","granata"),  // ↳ „kirsche“ statt „kirsch“, damit die Kirschtomate beim Tomatenbeet bleibt.
        ("cucumber","gurke"),("onion","zwiebel"),("garlic","knoblauch"),("lambslettuce","feldsalat"),  // ↳ Ergänzt das Feld Varieties
        ("lambslettuce","rapunzel"),("parsley","petersil"),("fennel","fenchel"),("broccoli","brokkoli"),  // ↳ Ergänzt das Feld Varieties
        ("watermelon","melone"),("broadbean","ackerbohne"),("broadbean","puffbohne"),("broadbean","dicke bohne"),  // ↳ Ergänzt das Feld Varieties
        ("potato","kartoffel"),("celery","sellerie"),("mint","minze"),  // ↳ Ergänzt das Feld Varieties
        ("paprika","paprika"),("chili","chili"),("chili","peperon"),("chili","cayenne"),  // ↳ Erkennt Gemüsepaprika und Cayenne-Chili, auch als Peperoni, als eigene Kulturen.
        ("romanesco","romanesco"),("oilradish","oelrettich"),("phacelia","phacelia"),("phacelia","bienenfreund"),  // ↳ Erkennt die Kulturen zur Kohlpause in Beetfragen.
        ("rose","rosen"),("rose","edelrose"),("lily","lilie"),("zinnia","zinnie"),("cosmos","schmuckkörbchen"),("cosmos","kosmee"),  // ↳ „rosen“ statt „rose“, damit eine Salatrosette beim Salat bleibt.
        ("aubergine","aubergin"),("aubergine","melanzan"),("aubergine","eierfrucht"),  // ↳ Aubergine heißt auch Melanzani oder Eierfrucht.
        ("leek","lauch"),("leek","porree"),("onion","lauchzwiebel"),("parsnip","pastinak"),  // ↳ Lauch heißt auch Porree. Schnittlauch, Knoblauch und Lauchzwiebel sind länger und gehen dem Lauch vor.
        ("scorzonera","schwarzwurzel"),("radicchio","radicchio")  // ↳ Schwarzwurzel und Radicchio haben eigene Beete.
    ];  // ↳ Ergänzt das Feld Varieties

    // Only a single, explicit forward-looking quantity can update the preview.
    // A previous dose, an interval or a partial number must never silently select water.
    public (BedTopic Topic,decimal? Litres,string Problem) ReadQuestion(string question){  // ↳ Definiert ReadQuestion mit Rückgabetyp (BedTopic Topic,decimal? Litres,string…
        var topic=Interpret(question);  // ↳ Initialisiert topic mit Interpret(question)
        if(topic is BedTopic.OtherCrop or BedTopic.Care||string.IsNullOrWhiteSpace(question)||question.Length>96||  // ↳ Liefert (topic,null,""), falls topic is BedTopic.OtherCrop or BedTopic…
            !question.Any(char.IsDigit))return (topic,null,"");  // ↳ Ergänzt die Bedingung topic is BedTopic.OtherCrop or BedTopic…
        string lower=question.ToLowerInvariant();  // ↳ Initialisiert lower mit question.ToLowerInvariant()
        const string units=@"(?:milliliter[n]?|ml|liter[n]?|l)";  // ↳ Initialisiert units mit @"(?:milliliter[n]?|ml|liter[n]?|l)"
        if(!Regex.IsMatch(lower,@"(?:\b|(?<=\d))"+units+@"\b")&&  // ↳ Liefert (topic,null,""), falls !Regex.IsMatch(lower,@"(?:\b|(?<=\d))"…
            (lower.Contains('%')||lower.Contains('°')||lower.Contains("feucht")||lower.Contains("tagen")||  // ↳ Ergänzt die Bedingung !Regex.IsMatch(lower,@"(?:\b|(?<=\d))"…
            topic!=BedTopic.Water&&!lower.Contains("reich")&&!lower.Contains("genug")))return (topic,null,"");  // ↳ Verknüpft die Teilausdrücke mit &&
        const string invalid="Nenne eine einzelne positive Wassermenge, etwa 1,2 l oder 700 ml.";  // ↳ Initialisiert invalid mit "Nenne eine einzelne positive Wassermenge,…
        var amount=Regex.Match(lower,@"(?<![\p{L}\d.,])(\d+(?:[,.]\d+)?)\s*("+units+@")\b");  // ↳ Initialisiert amount mit Regex.Match(lower,@"(?<![\p{L}\d.,])(\d+…
        if(!amount.Success||lower.Remove(amount.Index,amount.Length).Any(char.IsDigit)||  // ↳ Liefert (BedTopic.Water,null,invalid), falls !amount.Success||lower.Remove(amount…
            Regex.IsMatch(lower,@"[+−–—-]\s*\d|\b(minus|kein\w*|nicht|nie|ohne|weniger|mehr als|höchstens|maximal)\b"))  // ↳ Ruft Regex.IsMatch auf
            return (BedTopic.Water,null,invalid);  // ↳ Liefert (BedTopic.Water,null,invalid)
        if(Missing==0)return (BedTopic.Water,null,"");  // ↳ Liefert (BedTopic.Water,null,""), falls Missing==0
        var raw=amount.Groups[1].Value;  // ↳ Initialisiert raw mit amount.Groups[1].Value
        decimal value;  // ↳ Legt value vom Typ decimal an
        if(amount.Groups[2].Value.StartsWith('m')){  // ↳ Führt den Zweig aus, wenn amount.Groups[2].Value.StartsWith('m')
            if(raw.Length>6||!int.TryParse(raw,out int ml))return (BedTopic.Water,null,invalid);  // ↳ Liefert (BedTopic.Water,null,invalid), falls raw.Length>6||!int.TryParse(raw,out int…
            value=ml/1000m;  // ↳ Setzt value auf ml/1000m
        }else if(!Measures.TryRead(raw,Unit.Litre,out value))return (BedTopic.Water,null,invalid);  // ↳ Ende von Bedingung amount.Groups[2].Value…
        if(value>Missing)return (BedTopic.Water,null,  // ↳ Liefert (BedTopic.Water,null, $"Für dieses Beet…, falls value>Missing
            $"Für dieses Beet reichen {Measures.Show(Missing,Unit.Litre)}. Wähle höchstens diese Menge.");  // ↳ Übergibt $"Für dieses Beet reichen {Measures.Show…
        if(!Measures.Fits(value,Unit.Litre,.01m,Missing))return (BedTopic.Water,null,invalid);  // ↳ Liefert (BedTopic.Water,null,invalid), falls !Measures.Fits(value,Unit.Litre,.01m…
        return (BedTopic.Water,value,"");  // ↳ Liefert (BedTopic.Water,value,"")
    }  // ↳ Ende von ReadQuestion

    // The longest name wins: "Feldsalat" names lamb's lettuce, not the head lettuce inside the word.
    bool NamesOtherCrop(string q){  // ↳ Definiert NamesOtherCrop mit Rückgabetyp bool
        foreach(var (key,stem) in Varieties.OrderByDescending(x=>x.Stem.Length)){  // ↳ Setzt NamesOtherCrop fort
            if(!q.Contains(stem,StringComparison.Ordinal))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !q.Contains(stem,StringComparison…
            if(key!=Crop)return true;  // ↳ Liefert true, falls key!=Crop
            q=q.Replace(stem,"|",StringComparison.Ordinal);  // ↳ Setzt q auf q.Replace(stem,"|",StringComparison…
        }  // ↳ Ende von NamesOtherCrop
        return false;  // ↳ Liefert false
    }  // ↳ Ende von NamesOtherCrop

    // Free text stays in the client. A model sees only the selected topic and verified facts.
    public BedTopic Interpret(string question)  // ↳ Definiert Interpret mit Rückgabetyp BedTopic
    {  // ↳ Beginn von Interpret
        if(string.IsNullOrWhiteSpace(question))return BedTopic.Symptoms;  // ↳ Liefert BedTopic.Symptoms, falls string.IsNullOrWhiteSpace(question)
        if(question.Length>96)return BedTopic.Unknown;  // ↳ Liefert BedTopic.Unknown, falls question.Length>96
        string q=question.ToLowerInvariant().Replace("ß","ss").Replace("ü","ue").Replace("ä","ae").Replace("ö","oe");  // ↳ Initialisiert q mit question.ToLowerInvariant().Replace("ß"…
        bool Has(params string[] words)=>words.Any(w=>q.Contains(w,StringComparison.Ordinal));  // ↳ Definiert die lokale Funktion Has
        if(NamesOtherCrop(q))return BedTopic.OtherCrop;  // ↳ Liefert BedTopic.OtherCrop, falls NamesOtherCrop(q)
        if((Has("zuletzt","letzte","schon","gestern","verlauf","bisher","habe ich","hatte","vorhin","wurde")||Has("wann")&&Has("gegoss","gepfleg","gewaess"))&&  // ↳ Liefert BedTopic.Care, falls (Has("zuletzt","letzte","schon"…
            Has("wasser","waess","giess","gegoss","gepfleg","pflege","zuletzt","verlauf","liter"," ml"," l "))return BedTopic.Care;  // ↳ Ruft Has auf
        if(Has("haeng","welk","schlapp","matt","blaett","krank","stress","gelb","befall","gesund"))  // ↳ Liefert BedTopic.Symptoms, falls Has("haeng","welk","schlapp","matt"…
            return BedTopic.Symptoms;  // ↳ Liefert BedTopic.Symptoms
        if(Has("wasser","waess","giess","gegoss","regen","trocken","nass","feucht","dunkle erde","dunkel","giessstelle","pfuetze","durst","liter","kanne"))  // ↳ Liefert BedTopic.Water, falls Has("wasser","waess","giess","gegoss"…
            return BedTopic.Water;  // ↳ Liefert BedTopic.Water
        if(Has("braucht","fehlt"))return BedTopic.Symptoms;  // ↳ Liefert BedTopic.Symptoms, falls Has("braucht","fehlt")
        if(Has("pflege","gemacht","verlauf","behandel","zuletzt"))return BedTopic.Care;  // ↳ Liefert BedTopic.Care, falls Has("pflege","gemacht","verlauf"…
        if(Has("licht","sonne","schatten","standort","hitze","kalt","warm","temperatur","wind"))return BedTopic.Site;  // ↳ Liefert BedTopic.Site, falls Has("licht","sonne","schatten"…
        if(Has("reif","ernte","pflueck","wachsen","wuchs"))return BedTopic.Harvest;  // ↳ Liefert BedTopic.Harvest, falls Has("reif","ernte","pflueck","wachsen"…
        return BedTopic.Unknown;  // ↳ Liefert BedTopic.Unknown
    }  // ↳ Ende von Interpret

    public BedReply Explain(BedTopic topic)=>topic switch{  // ↳ Explain liefert den passenden Fall für topic
        BedTopic.Care=>new("Bisherige Pflege",LastWater+". "+Trend,Next),  // ↳ Für BedTopic.Care gilt eine neue Instanz mit ("Bisherige Pflege",LastWater+". "+Trend…
        BedTopic.Water=>new("Wasser und Wetter",Outlook+" "+Trend,Next),  // ↳ Für BedTopic.Water gilt eine neue Instanz mit ("Wasser und Wetter",Outlook+" "+Trend…
        BedTopic.Site=>new("Licht und Temperatur",Exposure,Next),  // ↳ Für BedTopic.Site gilt eine neue Instanz mit ("Licht und Temperatur",Exposure,Next)
        BedTopic.Harvest=>new("Reife und Entwicklung",Ripeness+" "+Trend,Next),  // ↳ Für BedTopic.Harvest gilt eine neue Instanz mit ("Reife und Entwicklung",Ripeness+" "…
        BedTopic.OtherCrop=>new("Andere Kultur",$"Hier wächst {Valley.Content.Goods[Crop].Name}. Öffne für die andere Pflanze ihr eigenes Beet.",Next),  // ↳ Für BedTopic.OtherCrop gilt eine neue Instanz mit ("Andere Kultur",$"Hier wächst {Valley…
        BedTopic.Unknown=>new("Frage zum ausgewählten Beet","Frag nach hängenden Blättern, Wasser, letzter Pflege, Licht oder Ernte. Die Messwerte oben gelten für dieses Beet.",Next),  // ↳ Für BedTopic.Unknown gilt eine neue Instanz mit ("Frage zum ausgewählten Beet","Frag nach…
        _=>new("Mögliche Ursache",Cause,Next)  // ↳ Für _ gilt eine neue Instanz mit ("Mögliche Ursache",Cause,Next)
    };  // ↳ Ende von Explain
}  // ↳ Ende von BedAdvice

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public BedSample BedFindings(Tile bed){  // ↳ Liefert den gemeinsamen Befund für Pflanzenrat, Sprechstunde, Hofrat und Pflanzenverlauf
        var sample=InspectPlant(bed);  // ↳ Übernimmt die gemessenen Werte und Belastungen unverändert aus der Simulation
        return Waterlogged(bed,sample.Water)?sample with{Causes=sample.Causes|Injury.WetRoots}:sample;  // ↳ Ergänzt aktuelle Staunässe für die Auskunft ohne zusätzlichen Schaden
    }  // ↳ Ende des gemeinsamen Befunds

    // A draft never reserves water. The regular job still draws and pours at the actual stops.
    public BedAdvice? ConsultBed(int id,decimal? litres=null)  // ↳ Definiert ConsultBed mit Rückgabetyp BedAdvice?
    {  // ↳ Beginn von ConsultBed
        if(By(id) is not {Grows:true} place||F.Find(id) is not {Crop.Length:>0} bed)return null;  // ↳ Liefert null, falls By(id) is not {Grows:true} place||F.Find…
        var sample=BedFindings(bed);  // ↳ Bezieht die aktuelle Staunässe in die Antwort ein
        var history=History(bed);  // ↳ Initialisiert history mit History(bed)
        var stock=S.Water;  // ↳ Initialisiert stock mit S.Water
        string wet=Measures.Number(Game.ExactMoisture(bed),Unit.Percent);  // ↳ Initialisiert wet mit Measures.Number(Game.ExactMoisture(bed)…
        int goal=Planting.For(bed).Water;  // ↳ Initialisiert goal mit Planting.For(bed).Water
        decimal gap=Game.Wet(bed)?0:Irrigation.Missing(bed);  // ↳ Initialisiert gap mit je nach Game.Wet(bed) entweder 0 oder Irrigation…
        decimal dose=litres??Math.Min(gap,stock.Can+stock.Well);  // ↳ Initialisiert dose mit litres oder ersatzweise Math.Min(gap,stock…
        bool valid=gap>0&&Measures.Fits(dose,Unit.Litre,.01m,gap)&&Irrigation.ValidPour(dose,bed);  // ↳ Initialisiert valid mit gap>0&&Measures.Fits(dose,Unit.Litre,.01m…
        var water=stock.Preview(bed,null,valid?dose:0m);  // ↳ Initialisiert water mit stock.Preview(bed,null,valid?dose:0m)
        string site=place.Kind=="glass"?"Unter Glas · Regen erreicht das Beet nicht":"Im Freiland";  // ↳ Initialisiert site mit je nach place.Kind=="glass" entweder "Unter Glas ·… oder "Im Freiland"
        string facts=$"{site} · {Content.Weather[F.Weather]} · {sample.Site.Temperature:0} °C";  // ↳ Initialisiert facts mit $"{site} · {Content.Weather[F.Weather]} ·…
        string observation=$"Bodenfeuchte {wet} % · Bedarf ab {goal} % · Wiese {stock.OpenGround} %";  // ↳ Initialisiert observation mit $"Bodenfeuchte {wet} % · Bedarf ab {goal}…
        string last=history?.Care?.Describe(F.Day)??"Keine Pflege aufgezeichnet";  // ↳ Initialisiert last mit history?.Care?… oder ersatzweise "Keine Pflege…
        string lastWater=history?.LastWater is {} saved?"Letzte Wassergabe · "+saved.Describe(F.Day):"Keine Wassergabe für diese Kultur aufgezeichnet";  // ↳ Initialisiert lastWater mit je nach history?.LastWater is {}… entweder "Letzte Wassergab… oder "Keine Wassergabe…
        bool fresh=history?.LastWater?.SurfaceWater(F.Day,F.Minutes)>.18f;  // ↳ Initialisiert fresh mit history?.LastWater?.SurfaceWater(F.Day,F…
        string trend=fresh?gap>0  // ↳ Initialisiert trend mit je nach fresh entweder gap>0 ?$"Trotz… oder history?.Days…
            ?$"Trotz der dunklen Gießstelle fehlen der Wurzelzone noch {Measures.Show(gap,Unit.Litre)}."  // ↳ Ergänzt den Wert für trend
            :"Die Gießstelle trocknet an der Oberfläche ab. Der Boden hat noch genug Wasser.":  // ↳ Ergänzt den Wert für trend
            history?.Days.LastOrDefault() is {} prior  // ↳ Ergänzt den Wert für trend
            ?$"Feuchte an Tag {prior.Day} bei der Tagesmessung {prior.Water} %, jetzt {wet} %."  // ↳ Ergänzt den Wert für trend
            :"Für den Vergleich fehlt noch die erste Tagesmessung.";  // ↳ Ergänzt den Wert für trend
        var flags=sample.Causes;  // ↳ Nutzt denselben Nässebefund wie die Sprechstunde
        string why=bed.Ready?"Die Pflanze ist erntereif. Ältere Blätter können jetzt nachgeben.":  // ↳ Initialisiert why mit je nach bed.Ready entweder "Die Pflanze ist… oder gap>0?place.Kind=…
            gap>0?place.Kind=="glass"?"Trockenstress ist wahrscheinlich. Auch nach Regen bleibt das Beet unter Glas auf seine eigene Wasserreserve angewiesen.":  // ↳ Verknüpft die Teilausdrücke mit >
                "Die Wurzeln finden zu wenig Wasser. Dadurch können die Blätter an Spannung verlieren.":  // ↳ Ergänzt den Wert für why
            flags.HasFlag(Injury.WetRoots)?"Bei Staunässe kann den Wurzeln Sauerstoff fehlen. Dadurch können die Blätter hängen.":  // ↳ Erklärt den Messbefund, ohne bereits eingetretenen Wurzelschaden zu behaupten
            flags.HasFlag(Injury.Heat)?"Bei der gemessenen Hitze können Blätter auch in feuchter Erde vorübergehend hängen.":  // ↳ Ruft flags.HasFlag mit Injury.Heat auf
            flags.HasFlag(Injury.Insects)||flags.HasFlag(Injury.Mildew)?"Fraß oder Pilzbefall könnte die Pflanze schwächen. Prüfe auch die Blattunterseiten.":  // ↳ Verknüpft die Teilausdrücke mit ||
            flags!=0?PlantGuidance.Diagnosis(flags,history):  // ↳ Verknüpft die Teilausdrücke mit !=
            history is {Stress:>0} or {Scar:>0}?"Frühere Belastungen wirken nach. Die Pflanze braucht Zeit zur Erholung.":  // ↳ Ergänzt den Wert für why
            "Die Messwerte zeigen keinen akuten Wassermangel. Eine eindeutige Ursache lässt sich daraus nicht ableiten.";  // ↳ Ergänzt den Wert für why
        var work=gap==0?BedWorkAt(place,bed,flags):null;  // ↳ Verwendet dieselbe geprüfte Einzelarbeit für Text und Bestätigung
        string next=bed.Ready&&CrossProtected(bed)?HarvestInfo(bed).Reason:bed.Ready?"Nicht gießen. Die Ernte ist jetzt möglich.":  // ↳ Zeigt statt Frischernte den Zeitpunkt der Saatgewinnung.
            gap>0?$"Bis zum Bedarf fehlen {Measures.Show(gap,Unit.Litre)}. Gieße am Boden und prüfe morgen die Triebe.":  // ↳ Verknüpft die Teilausdrücke mit >
            (flags&(Injury.Insects|Injury.Mildew))!=0?"Nicht gießen. Prüfe befallene Triebe im Pflanzenverlauf und nutze bei Bedarf „Pflanzen pflegen“.":  // ↳ Verknüpft die Teilausdrücke mit !=
            flags.HasFlag(Injury.WetRoots)?"Nicht gießen. Lass die Erde abtrocknen und prüfe vor der nächsten Saat die Bodendurchlässigkeit.":  // ↳ Ruft flags.HasFlag mit Injury.WetRoots auf
            work?.Tool=="weed"?"Nicht gießen. Entferne das Unkraut mit „Jäten“, damit die Kultur weniger Konkurrenz hat.":  // ↳ Nennt die bestätigbare Handarbeit vor dem Einsatz von Kompost
            work?.Tool=="feed"?"Nicht gießen. Für den Nährstoffmangel braucht dieses Beet eine Portion Kompost.":  // ↳ Zeigt den Verbrauch auch bei knappem Vorrat
            flags.HasFlag(Injury.Nutrition)&&bed.Feed?"Nicht gießen. Bereits gedüngt. Plane vor der nächsten Saat eine Anbaupause ein.":  // ↳ Verhindert eine zweite Empfehlung bei verbleibendem Mangel
            history?.LastWater?.Day==F.Day?"Nicht gießen. Die heutige Wassergabe reicht aus. Gib den Blättern Zeit, sich aufzurichten.":  // ↳ Verknüpft die Teilausdrücke mit ==
            "Nicht gießen. Kontrolliere die Feuchte und den Verlauf beim nächsten Tageswechsel.";  // ↳ Ergänzt den Wert für next
        string block=place.Owner!=0?"Nur auf dem eigenen Hof möglich.":gap==0?"Jetzt nicht gießen.":  // ↳ Initialisiert block mit je nach place.Owner!=0 entweder "Nur auf dem… oder gap==0?"Jetzt…
            stock.Can+stock.Well==0?"Kein Wasser mehr. Der Brunnen füllt sich über Nacht.":  // ↳ Verknüpft die Teilausdrücke mit ==
            !valid?"Wähle die Menge in Schritten von 0,01 l bis zum Bedarf.":  // ↳ Ergänzt den Wert für block
            water.Given!=dose?"Vorrat reicht nicht. Menge verringern.":  // ↳ Verknüpft die Teilausdrücke mit !=
            Player.Jobs.Count!=0||Player.Next!=null||Trip?.Actor==0?"Beende zuerst den laufenden Auftrag.":  // ↳ Verknüpft die Teilausdrücke mit ||
            water.Draw>0&&Map.Find(Player.At,Well.Door)==null||  // ↳ Verknüpft die Teilausdrücke mit ||
            Map.Find(water.Draw>0?Well.Door:Player.At,place.Door)==null?"Zugang zum Beet oder Brunnen versperrt.":"";  // ↳ Verknüpft die Teilausdrücke mit ==
        if(block==""){  // ↳ Führt den Zweig aus, wenn block==""
            var check=StageTask([],"water",place.At,"",0,100,dose);  // ↳ Initialisiert check mit StageTask([],"water",place.At,"",0,100…
            if(!check.Ok)block=check.Message;  // ↳ Setzt block auf check.Message, falls !check.Ok
        }  // ↳ Ende von Bedingung block==""
        if(gap>0&&block!="")next=$"Bei {wet} % Bodenfeuchte fehlen noch {Measures.Show(gap,Unit.Litre)}. Die Wassergabe ist gesperrt. Prüfe den Bedarf nach der Freigabe erneut.";  // ↳ Nennt den Messwert und verweist auf die konkrete Abhilfe statt zum gesperrten Gießen aufzufordern.
        string stamp=FormattableString.Invariant($"{Brain.Session}/{Revision}/{F.Day}/{F.Minutes:R}/{F.Weather}/{Player.At}/{place.At}/{place.Door}/{history?.Started}/{bed.Age}/{flags}/{stock.Can}/{stock.Well}");  // ↳ Initialisiert stamp mit FormattableString.Invariant($"{Brain…
        string sun=sample.Site.SunHours.ToString("0.#",System.Globalization.CultureInfo.GetCultureInfo("de-DE"));  // ↳ Initialisiert sun mit sample.Site.SunHours.ToString("0.#",System…
        return new(id,bed.Crop,stamp,facts+"\n"+observation,last,why,next,gap,dose,water,block){  // ↳ Liefert eine neue Instanz mit (id,bed.Crop,stamp,facts+"\n"+observation…
            LastWater=lastWater,Trend=trend,  // ↳ Setzt LastWater auf lastWater
            FollowUp=work,  // ↳ Übernimmt genau die zuvor geprüfte Arbeit mit ihrem Sperrgrund
            Outlook=$"Morgen voraussichtlich {Content.Weather[F.Forecast]}. "+(place.Kind=="glass"?  // ↳ Setzt Outlook auf $"Morgen voraussichtlich {Content.Weather…
                "Das Glasdach hält Regen ab.":"Niederschlag erreicht die Erde hier direkt."),  // ↳ Vervollständigt den Rückgabewert von ConsultBed
            Exposure=$"Sonnenlicht {sun} h, Bedarf {sample.Range.Hours} h. Boden {sample.Site.GroundTemperature:0} °C, Luft {sample.Site.Temperature:0} °C. "+  // ↳ Setzt Exposure auf $"Sonnenlicht {sun} h, Bedarf {sample…
                (flags.HasFlag(Injury.Heat)?"Hitzestress ist möglich.":flags.HasFlag(Injury.Frost)?"Die Kultur ist kälteempfindlich.":  // ↳ Vervollständigt den Rückgabewert von ConsultBed
                flags.HasFlag(Injury.Shade)?"Der Bestand bekommt zu wenig Licht.":"Aktuell kein Hinweis auf Licht- oder Temperaturstress."),  // ↳ Ruft flags.HasFlag mit Injury.Shade auf
            Ripeness=bed.Ready?"Erntereif.":$"Noch nicht reif. Wachstum {bed.Age} von {bed.Definition.Days} Tagen."+  // ↳ Setzt Ripeness auf je nach bed.Ready entweder "Erntereif." oder $"Noch nicht reif…
                (history is {Delayed:true}?" Der letzte Wachstumstag ist ausgefallen.":"")  // ↳ Vervollständigt den Rückgabewert von ConsultBed
        };  // ↳ Ende von Anfangswerte
    }  // ↳ Ende von ConsultBed

    // Never queue an alternative implicitly. The quoted job reuses the same
    // checks and work queue as a direct order from the selected site.
    BedWork? BedWorkAt(Site place,Tile bed,Injury flags)  // ↳ Definiert BedWorkAt mit Rückgabetyp BedWork?
    {  // ↳ Beginn von BedWorkAt
        bool pests=(flags&(Injury.Insects|Injury.Mildew))!=0;  // ↳ Initialisiert pests mit (flags&(Injury.Insects|Injury.Mildew))!=0
        bool feed=flags.HasFlag(Injury.Nutrition)&&!flags.HasFlag(Injury.WetRoots)&&!bed.Feed;  // ↳ Erst nach Abtrocknen und nur einmal je Kultur düngen
        if(bed.Ready&&CrossProtected(bed))return null;  // ↳ Der Pflanzenrat bietet keine Abkürzung an der Einzelentscheidung vorbei.
        string tool=bed.Ready?"harvest":pests?"nurse":bed.Weed?"weed":feed?"feed":"";  // ↳ Die übrigen Pflegewege bleiben unverändert.
        if(tool=="")return null;  // ↳ Liefert null, falls tool==""
        int n=bed.Ready?Game.HarvestUnits(bed):0;  // ↳ Initialisiert n mit je nach bed.Ready entweder Game.HarvestUnits… oder 0
        string detail=tool switch{  // ↳ Initialisiert detail mit den passenden Fall für tool
            "harvest"=>$"{n} Stück · {Content.Quality[Game.Grade(bed)]} · {Capacity-Stock} Lagerplätze frei. "+  // ↳ Für "harvest" gilt $"{n} Stück · {Content.Quality[Game.Grade…
                (SeedCrop(bed.Crop)?bed.RemainingCrop>0?BloomState(bed):"Für Saatgut die Pflanzen stehen lassen.":"Die Ernte räumt das Beet."),  // ↳ Die Beratung darf nach der ersten Teilernte nicht erneut zum Warten auf Saat raten.
            "weed"=>"Unkraut entfernen. Deine Kultur bleibt stehen.",  // ↳ Beschreibt die Handarbeit ohne Verbrauch
            "feed"=>$"1 Portion Kompost einarbeiten. Vorrat {F.Items["compost"]}, danach {Math.Max(0,F.Items["compost"]-1)}. Hebt die Nährstoffwerte im Boden an.",  // ↳ Legt den geteilten Bestand vor der Bestätigung offen
            _=>NursingEffect(place,bed)  // ↳ Zeigt bei nachgewiesenem Befall dieselbe Wirkung und Restbelastung wie der Handgriff am Beet.
        };  // ↳ Ende von BedWorkAt
        string blocked=place.Owner!=0?"Nur auf dem eigenen Hof möglich.":  // ↳ Initialisiert blocked mit je nach place.Owner!=0 entweder "Nur auf dem… oder !CanPlanMorning?"…
            !CanPlanMorning?"Beende zuerst den laufenden Auftrag.":  // ↳ Ergänzt den Wert für blocked
            n>Capacity-Stock?"Erst Platz im Lager schaffen.":  // ↳ Verknüpft die Teilausdrücke mit >
            bed.Ready&&Picking(bed)>LoadLimit?"Die Ernte passt nicht in den Transportbehälter.":  // ↳ Verknüpft die Teilausdrücke mit &&
            Map.Find(Player.At,place.Door)==null||bed.Ready&&Map.Find(place.Door,Home.Door)==null?  // ↳ Verknüpft die Teilausdrücke mit ||
                "Der Arbeitsweg ist versperrt.":"";  // ↳ Ergänzt den Wert für blocked
        if(blocked==""){  // ↳ Führt den Zweig aus, wenn blocked==""
            var status=StageTask([],tool,place.At,"",0,100,null);  // ↳ Initialisiert status mit StageTask([],tool,place.At,"",0,100,null)
            if(!status.Ok)blocked=status.Message;  // ↳ Setzt blocked auf status.Message, falls !status.Ok
        }  // ↳ Ende von Bedingung blocked==""
        return new(tool,detail,blocked);  // ↳ Liefert eine neue Instanz mit (tool,detail,blocked)
    }  // ↳ Ende von BedWorkAt

    public Result ConfirmBedWork(BedAdvice draft)  // ↳ Definiert ConfirmBedWork mit Rückgabetyp Result
    {  // ↳ Beginn von ConfirmBedWork
        if(draft.FollowUp is not {Block:""} job||ConsultBed(draft.Id,draft.Dose)!=draft)  // ↳ Liefert Result.No("Die Pflege ist nicht mehr…, falls draft.FollowUp is not {Block:""}…
            return Result.No("Die Pflege ist nicht mehr verfügbar. Bitte erneut prüfen.");  // ↳ Liefert Result.No("Die Pflege ist nicht mehr…
        return Order(job.Tool,By(draft.Id)!.At);  // ↳ Liefert Order(job.Tool,By(draft.Id)!.At)
    }  // ↳ Ende von ConfirmBedWork

    public Result ConfirmPour(BedAdvice draft)  // ↳ Definiert ConfirmPour mit Rückgabetyp Result
    {  // ↳ Beginn von ConfirmPour
        if(!draft.CanPour||ConsultBed(draft.Id,draft.Dose)!=draft)  // ↳ Liefert Result.No("Menge, Vorrat oder Beet hat…, falls !draft.CanPour||ConsultBed(draft.Id…
            return Result.No("Menge, Vorrat oder Beet hat sich geändert. Bitte erneut prüfen.");  // ↳ Liefert Result.No("Menge, Vorrat oder Beet hat…
        return QueueTask("water",By(draft.Id)!.At,"",0,100,draft.Dose);  // ↳ Liefert QueueTask("water",By(draft.Id)!.At,"",0…
    }  // ↳ Ende von ConfirmPour
}  // ↳ Ende von Valley

internal sealed class PlantConsult:IBloomAdapter  // ↳ Definiert die Klasse PlantConsult mit IBloomAdapter
{  // ↳ Beginn von PlantConsult
    public ActionSpec Spec {get;}=new("botany.bed","botany",Pulse.Condition,Authority.Propose,  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
        "Frage am bepflanzten Beet","Kostenlose Auskunft","Nächste Pflege aus Messwerten wählen",  // ↳ Übergibt "Frage am bepflanzten Beet"
        "Hängende Blätter haben mehrere mögliche Ursachen","Nutzer prüft Menge und bestätigt selbst",["health"],Priority:8);  // ↳ Übergibt "Hängende Blätter haben mehrere mögliche…
    public Snapshot Read(Valley v,Intention i){  // ↳ Definiert Read mit Rückgabetyp Snapshot
        if(i.Actor!=0||i.Grade is <0 or >(int)BedTopic.Harvest||i.Ask<0||  // ↳ Liefert Snapshot.Refuse("Kein bepflanztes Beet…, falls i.Actor!=0||i.Grade is <0 or >(int…
            v.ConsultBed(i.Site,i.Ask==0?null:i.Ask) is not {} a)  // ↳ Ruft v.ConsultBed auf
            return Snapshot.Refuse("Kein bepflanztes Beet gewählt.","Pflanze untersuchen.");  // ↳ Liefert Snapshot.Refuse("Kein bepflanztes Beet…
        List<OptionNote> steps=[];  // ↳ Initialisiert steps mit []
        if(a.CanPour)steps.Add(new("water","Wurzeln gießen · "+Measures.Show(a.Dose,Unit.Litre)));  // ↳ Ergänzt new("water","Wurzeln gießen · "… in steps, falls a.CanPour
        bool health=v.Policy("health").CanRead;  // ↳ Bei gesperrter Diagnose bleibt die Standortberatung erhalten.
        if(health&&a.FollowUp is {Block:""} work)steps.Add(new(work.Tool,Valley.Label(work.Tool)));  // ↳ Eine abgeleitete Pflege würde sonst den Befund verraten.
        steps.Add(new("history","Verlauf und letzte Pflege prüfen"));  // ↳ Ergänzt new("history","Verlauf und… in steps
        steps.Add(new("site","Licht, Temperatur und Boden prüfen"));  // ↳ Ergänzt new("site","Licht, Temperatur… in steps
        var topic=(BedTopic)i.Grade;  // ↳ Initialisiert topic mit (BedTopic)i.Grade
        if(!health){  // ↳ Nur ausdrücklich freigegebene Standortdaten für den lokalen Einzelrat zusammenstellen.
            string basic=$"{a.Observation} · Bedarf {Measures.Show(a.Missing,Unit.Litre)} · Vorrat {Measures.Show(v.S.Water.Can+v.S.Water.Well,Unit.Litre)}";  // ↳ Keine letzten Arbeiten, Symptome oder Ursachen übertragen.
            string safe=topic==BedTopic.Site?"site":topic==BedTopic.Care?"history":steps[0].Id;  // ↳ Nur bereits geprüfte Handlungsziele zulassen.
            return new(basic,"",a.Stamp+basic,steps,safe,"Standort und Wasser ohne Diagnose.","Bei Bedarf den Verlauf selbst prüfen."){GardenFacts=basic};  // ↳ Die vollständige Zustandskennung bleibt allein im Spiel.
        }  // ↳ Bei erteilter Diagnosefreigabe gilt der ausführliche Befund.
        var response=a.Explain(topic);  // ↳ Initialisiert response mit a.Explain(topic)
        string facts=$"{response.Heading} · {Valley.Content.Goods[a.Crop].Name} · {a.Observation} · {a.LastCare} · {response.Finding} · {a.Next}";  // ↳ Initialisiert facts mit $"{response.Heading} · {Valley.Content…
        if(a.FollowUp is {} alt)facts+=" "+alt.Description+" "+alt.Block;  // ↳ Ergänzt facts um " "+alt.Description+" "+alt…, falls a.FollowUp is {} alt
        string pick=topic==BedTopic.Site?"site":topic==BedTopic.Care||topic==BedTopic.Harvest&&steps[0].Id!="harvest"?"history":steps[0].Id;  // ↳ Initialisiert pick mit je nach topic==BedTopic.Site entweder "site" oder topic==BedTopic…
        var finding=topic switch{  // ↳ Initialisiert finding mit den passenden Fall für topic
            BedTopic.Site=>a.Exposure,BedTopic.Harvest=>a.Ripeness,  // ↳ Für BedTopic.Site gilt a.Exposure
            BedTopic.Care=>a.LastWater,BedTopic.Water=>a.Outlook,_=>a.Cause  // ↳ Für BedTopic.Care gilt a.LastWater
        };  // ↳ Ende von Read
        var evidence=$"{response.Heading} · {Valley.Content.Goods[a.Crop].Name} · {a.Observation} · {a.LastCare} · {finding}";  // ↳ Initialisiert evidence mit $"{response.Heading} · {Valley.Content…
        if(a.Missing==0)evidence+=" · Nicht gießen";  // ↳ Ergänzt evidence um " · Nicht gießen", falls a.Missing==0
        else evidence+=" · Bedarf "+Measures.Show(a.Missing,Unit.Litre)+" · Vorrat "+Measures.Show(v.S.Water.Can+v.S.Water.Well,Unit.Litre);  // ↳ Führt den Alternativzweig aus
        return new(facts,"",a.Stamp+facts+evidence,steps,pick,response.Finding,a.Next){GardenFacts=evidence};  // ↳ Liefert eine neue Instanz mit (facts,"",a.Stamp+facts+evidence,steps…
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote choice)=>Result.Yes(choice.Label);  // ↳ Check liefert Result.Yes(choice.Label)
    public Result Execute(Valley v,Intention i,OptionNote choice)=>Result.No("Pflanzenrat ist nur eine Auskunft.");  // ↳ Execute liefert Result.No("Pflanzenrat ist nur eine…
}  // ↳ Ende von PlantConsult
