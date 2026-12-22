using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Ernteversicherung. Eine freiwillige Police für Beete im Freiland gegen den Wetterschaden, den die
// Wirkungsketten Trockenheit, Dauerregen und optional Spätfrost an der Ernte belegen: fehlende Stück und verlorene Güte
// durch Trockenstress oder Fäulnis aus Staunässe. Beitrag und Erstattung laufen über die gemeinsame
// Buchungsstelle. Ohne Police bleibt alles wie bisher.
public enum CoverCause { Drought, Wet, Both, Frost, DryFrost, WetFrost, All }  // ↳ Definiert die Aufzählung CoverCause
public sealed record CoverClaim(int Day,int Bed,string K,int Units,int Lost,int From,int To,decimal Damage,decimal Paid)  // ↳ Definiert den Datensatz CoverClaim
{  // ↳ Beginn von CoverClaim
    // Ältere Belege kennen nur Trockenschaden.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public CoverCause Cause {get;init;}  // ↳ Definiert die Eigenschaft Cause vom Typ CoverCause
}  // ↳ Ende von CoverClaim
public sealed class CropCover  // ↳ Definiert die Klasse CropCover
{  // ↳ Beginn von CropCover
    public const int Records=8;  // ↳ Initialisiert Records mit 8
    // Die Police erstattet diesen Anteil des belegten Schadens. Den Rest trägt der Hof selbst.
    public const decimal Share=.70m;  // ↳ Initialisiert Share mit .70m
    public const string Premium="Versicherung",Payout="Entschädigung";  // ↳ Legt Premium, Payout vom Typ string an
    // Beitrag je Nacht als Anteil am Versicherungswert eines Beetes, je Stufe der Regel Trockenperioden.
    static readonly decimal[] Rates=[0,.005m,.01m,.015m];  // ↳ Initialisiert Rates mit [0,.005m,.01m,.015m]
    public static decimal RateOf(int rule)=>rule is >=0 and <=3?Rates[rule]:0;  // ↳ RateOf liefert je nach rule is >=0 and <=3 entweder Rates[rule] oder 0
    // Gegen Staunässe derselbe Satz je Stufe der Regel Dauerregen, gewichtet nach der Toleranz des Beetes:
    // staut sich Wasser schon an nassen Tagen (Ton), zählt er anderthalbfach, ab Dauerregen einfach, erst
    // bei Land unter halb. Ein Beet, das gar kein Wasser staut, zahlt dafür nichts.
    public static decimal WetFactor(int tolerance)=>tolerance switch{<=0=>1.5m,1=>1m,2=>.5m,_=>0};  // ↳ WetFactor liefert den passenden Fall für tolerance
    public static decimal WetRateOf(int rule,int tolerance)=>RateOf(rule)*WetFactor(tolerance);  // ↳ WetRateOf liefert RateOf(rule)*WetFactor(tolerance)

    // Beginn der laufenden oder letzten Police und Tag ihres Endes, 0 solange sie läuft.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Frost;  // ↳ Alte Policen behalten ihren Schutz gegen Trockenheit und Staunässe.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Adjustment;  // ↳ Rabatt oder Aufschlag in Prozent wird beim Vertragsabschluss festgeschrieben.
    public static int Tariff(decimal premiums,decimal refunds)=>premiums<10?0:refunds==0?-10:refunds>premiums?10:0;  // ↳ Erst ab zehn Euro Erfahrung zählen schadensfreie und defizitäre Verläufe.
    public int Since,Ended;  // ↳ Legt Since, Ended vom Typ int an
    // Summen seit der ersten Police. Sie stimmen mit dem rollenden Kassenbuch überein.
    public decimal Premiums,Claims;  // ↳ Legt Premiums, Claims vom Typ decimal an
    public int Cases;  // ↳ Legt Cases vom Typ int an
    public List<CoverClaim> Recent=[];  // ↳ Initialisiert Recent mit []
    [JsonIgnore] public bool Running=>Since>0&&Ended==0;  // ↳ Running liefert Since>0&&Ended==0

    public static bool Valid(State s){  // ↳ Definiert Valid mit Rückgabetyp bool
        var f=s.Farm;  // ↳ Initialisiert f mit s.Farm
        decimal paid=0,refunded=0;  // ↳ Legt paid, refunded vom Typ decimal an
        for(int i=f.Reports.Count;i>=0;i--){  // ↳ Wiederholt den Schritt, solange i>=0
            var log=i==f.Reports.Count?f.Log:f.Reports[i].Log;  // ↳ Initialisiert log mit je nach i==f.Reports.Count entweder f.Log oder f.Reports[i].Log
            paid+=log.Expense.GetValueOrDefault(Premium);  // ↳ Ergänzt paid um log.Expense.GetValueOrDefault…
            refunded+=log.Income.GetValueOrDefault(Payout);  // ↳ Ergänzt refunded um log.Income.GetValueOrDefault…
        }  // ↳ Ende von Zählschleife
        if(s.Cover is not {} c)return paid==0&&refunded==0;  // ↳ Liefert paid==0&&refunded==0, falls s.Cover is not {} c
        if(c.Adjustment is not (-10 or 0 or 10)||c.Since<1||c.Since>f.Day||c.Ended!=0&&(c.Ended<c.Since||c.Ended>f.Day)||!Euro.Valid(c.Premiums)||!Euro.Valid(c.Claims)||  // ↳ Liefert false, falls c.Since<1||c.Since>f.Day||c.Ended!=0&&(c…
           c.Recent is not {Count:<=Records}||c.Cases<c.Recent.Count||paid>c.Premiums||refunded>c.Claims||  // ↳ Ergänzt die Bedingung c.Since<1||c.Since>f.Day||c.Ended!=0&&(c…
           f.Day<=113&&(paid!=c.Premiums||refunded!=c.Claims))return false;  // ↳ Verknüpft die Teilausdrücke mit &&
        int last=0;decimal recent=0;  // ↳ Initialisiert last mit 0
        foreach(var claim in c.Recent){  // ↳ Verarbeitet jedes claim aus c.Recent
            if(claim==null||claim.Day<last||claim.Day>f.Day||claim.Bed<1||claim.K==null||!Valley.Content.Crop(claim.K)||claim.Units<1||  // ↳ Liefert false, falls claim==null||claim.Day<last||claim.Day>f…
               claim.Lost is <0 or >100||claim.From is <0 or >2||claim.To<0||claim.To>claim.From||claim.Lost==0&&claim.To==claim.From||  // ↳ Ergänzt die Bedingung claim==null||claim.Day<last||claim.Day>f…
               !Euro.Valid(claim.Damage)||claim.Damage<=0||claim.Paid<=0||claim.Paid!=Euro.Round(claim.Damage*Share)||!Enum.IsDefined(claim.Cause))return false;  // ↳ Ergänzt die Bedingung claim==null||claim.Day<last||claim.Day>f…
            last=claim.Day;recent+=claim.Paid;  // ↳ Setzt last auf claim.Day
        }  // ↳ Ende von Schleife über c.Recent
        return recent<=c.Claims;  // ↳ Liefert recent<=c.Claims
    }  // ↳ Ende von Valid
}  // ↳ Ende von CropCover

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public CropCover? Cover=>S.Cover;  // ↳ Cover liefert S.Cover
    public bool Insured=>S.Cover is {Running:true};  // ↳ Insured liefert S.Cover is {Running:true}
    // Versicherungswert je Stück: der Grundpreis der Ware nach Güte. Tagespreis, Knappheit und
    // ein voller Markt ändern ihn nicht, damit die Erstattung vor der Ernte feststeht.
    public static decimal CoverPrice(string k,int q)=>Euro.Round(Content.Goods[k].Base*(q==0?.8m:q==1?1:1.35m));  // ↳ CoverPrice liefert den gerundeten Wert aus (Content.Goods[k].Base*(q==0?.8m:q==1?1:1…
    // Versichert ist eine Kulturrunde im Freiland, die nach dem Beginn der Police begann. So fällt
    // jede trockene Nacht dieser Ernte in die Laufzeit.
    public bool Covered(Tile t)=>S.Cover is {Running:true} c&&t.Crop!=""&&Outdoors(t)&&  // ↳ Covered liefert S.Cover is {Running:true} c&&t.Crop!…
        History(t) is {} r&&Math.Max(r.Started,r.LastCut)>=c.Since;  // ↳ Ruft History mit t auf
    public decimal CoverValue(Tile t)=>t.Crop==""?0:Planting.For(t).Yield*CoverPrice(t.Crop,1);  // ↳ CoverValue liefert je nach t.Crop=="" entweder 0 oder Planting.For(t)…
    // Beitrag einer Nacht. Nur ein wachsendes Beet kann in dieser Nacht Trockenstress oder Staunässe
    // erleiden. Der Teil gegen Staunässe folgt dem Boden: Ton zahlt am meisten, Sand am wenigsten, und
    // eine Drainage senkt ihn, weil sie das Beet zwei Nässestufen mehr vertragen lässt.
    public int CoverAdjustment=>Cover is {Running:true} c?c.Adjustment:CropCover.Tariff(Cover?.Premiums??0,Cover?.Claims??0);  // ↳ Die Vorschau nennt den nächsten Tarif, der laufende Vertrag behält seinen Satz.
    public decimal FrostPremiumRate(int day){  // ↳ Kalender des Hofes einschließlich abweichender Saisonlängen benutzen.
        int season=(F.Calendar+day-F.Day)/F.Options.Length;  // ↳ Verwendet die Nacht vor dem Datumswechsel wie die eigentliche Frostprüfung.
        return season>=4&&season%4==0?CropCover.RateOf(FrostRule):0;  // ↳ Weder im geschützten ersten Jahr noch außerhalb des Frühlings wird Spätfrost berechnet.
    }  // ↳ Ende FrostPremiumRate.
    decimal AdjustRate(decimal rate)=>rate*(100+CoverAdjustment)/100m;  // ↳ Erst den Beitrag des ganzen Beetes auf Cent runden.
    decimal BaseRate(Tile t)=>CropCover.RateOf(DryRule)+CropCover.WetRateOf(WetRule,DrainageOf(t));  // ↳ Die Grunddeckung behält die Wirkung der Drainage.
    public decimal CoverRate(Tile t)=>AdjustRate(BaseRate(t)+(Cover is {Running:true,Frost:true}?FrostPremiumRate(F.Day):0m));  // ↳ Deckt Spätfrost nur nach ausdrücklicher Wahl.
    public decimal CoverPremium(Tile t)=>CoverPremium(t,F.Day);  // ↳ Reguläre Nachtbuchung.
    decimal CoverPremium(Tile t,int day){  // ↳ Plant auch einen Frühlingswechsel bei wachsendem Beet.
        if(t.Ready||!Covered(t))return 0;  // ↳ Das Ende der vereinbarten Erntezeit bleibt beitragsfrei.
        decimal rate=day==F.Day?CoverRate(t):AdjustRate(BaseRate(t)+(Cover!.Frost?FrostPremiumRate(day):0m));  // ↳ Nimmt die Boden- und Regelwerte des Hofes an.
        return rate==0?0:Math.Max(.01m,Euro.Round(CoverValue(t)*rate));  // ↳ Liefert je nach rate==0 entweder 0 oder Math.Max(.01m…
    }  // ↳ Ende von CoverPremium
    public int CoveredBeds=>F.Tiles.Count(Covered);  // ↳ CoveredBeds liefert F.Tiles.Count(Covered)
    public decimal CoverTonight=>F.Tiles.Sum(CoverPremium);  // ↳ CoverTonight liefert die Summe für F.Tiles

    public string? CoverBlock(bool frost=false)=>Insured?"Die Police läuft bereits.":  // ↳ CoverBlock liefert je nach Insured entweder "Die Police läuft… oder DryRule=…
        frost&&FrostRule==0?"Aktiviere zuerst die Regel Spätfrost.":  // ↳ Kein Aufpreis für eine abgeschaltete Regel.
        frost&&!FrostGrace&&(FrostStage>0||FrostTonight.Stage>0)?"Erst nach der Frostwarnung und dem Ende der Kältephase möglich.":  // ↳ Bereits absehbare Frostschäden bleiben ausgeschlossen.
        !frost&&DryRule==0&&WetRule==0?"Unter Trockenperioden und Dauerregen „Aus“ entsteht kein Wetterschaden.":  // ↳ Verknüpft die Teilausdrücke mit &&
        DryRule>0&&DryStage>0?"Während trockener Tage nimmt die Versicherung keine neuen Verträge an.":  // ↳ Verknüpft die Teilausdrücke mit &&
        WetRule>0&&WetStage>0?"Während nasser Tage nimmt die Versicherung keine neuen Verträge an.":null;  // ↳ Verknüpft die Teilausdrücke mit &&
    public Result TakeCover(bool frost=false){  // ↳ Definiert TakeCover mit Rückgabetyp Result
        if(CoverBlock(frost) is {} reason)return No(reason);  // ↳ Ruft No mit reason auf, falls CoverBlock() is {} reason
        var c=S.Cover??=new();  // ↳ Initialisiert c mit S.Cover??=new()
        c.Adjustment=CropCover.Tariff(c.Premiums,c.Claims);c.Frost=frost;  // ↳ Nimmt auch bei Wiederabschluss nur die früheren Zahlungen als Grundlage.
        c.Since=F.Day;c.Ended=0;  // ↳ Setzt c.Since auf F.Day
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Ernteversicherung{(frost?" mit Spätfrost":"")} ab Tag {F.Day} · Freilandbeete, die du ab jetzt säst, sind versichert.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von TakeCover
    public Result EndCover(){  // ↳ Definiert EndCover mit Rückgabetyp Result
        if(S.Cover is not {Running:true} c)return No("Keine laufende Police.");  // ↳ Meldet die Ablehnung „Keine laufende Police.“, falls S.Cover is not {Running:true} c
        c.Ended=F.Day;  // ↳ Setzt c.Ended auf F.Day
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes("Police beendet · Ab heute Nacht kein Beitrag und keine Erstattung mehr.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von EndCover

    // Vor dem Trockenstress der Nacht. Reicht die Kasse nicht, endet die Police ohne Schulden.
    string CoverNight(){  // ↳ Definiert CoverNight mit Rückgabetyp string
        if(S.Cover is not {Running:true} c)return "";  // ↳ Liefert "", falls S.Cover is not {Running:true} c
        var beds=F.Tiles.Where(t=>CoverPremium(t)>0).ToArray();  // ↳ Initialisiert beds mit ein Array aus F.Tiles.Where(t=>CoverPremium(t)>0)
        decimal premium=beds.Sum(CoverPremium);  // ↳ Initialisiert premium mit die Summe für beds
        if(premium==0)return "";  // ↳ Liefert "", falls premium==0
        if(F.Money<premium||!Euro.Valid(c.Premiums+premium)){  // ↳ Führt den Zweig aus, wenn F.Money<premium||!Euro.Valid(c.Premiums…
            c.Ended=F.Day;  // ↳ Setzt c.Ended auf F.Day
            return $"Ernteversicherung beendet · Beitrag {Euro.Show(premium)} nicht gedeckt";  // ↳ Liefert $"Ernteversicherung beendet · Beitrag…
        }  // ↳ Ende von Bedingung F.Money<premium||!Euro.Valid(c…
        Pay(CropCover.Premium,premium,"",beds.Length);  // ↳ Ruft Pay auf
        c.Premiums+=premium;  // ↳ Ergänzt c.Premiums um premium
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von CoverNight

    // Der belegte Wetterschaden, wenn das Beet jetzt geerntet würde. Fehlende Stück und Güte
    // stammen aus derselben Rechnung, die den Ertrag mindert. Verglichen wird mit derselben Ernte
    // ohne die versicherten Nächte. Hagel und sonstige Dauerschäden bleiben dabei erhalten.
    // Mit cleared wird der Rest nach einer Teilernte geräumt statt geerntet: Dann zählen nur die schon
    // gepflückten Stück und ihr Anteil an den fehlenden, abgerundet, nie mehr als bei voller Ernte.
    public CoverClaim? ClaimFor(Tile t,bool cleared=false){  // ↳ Ohne cleared gilt wie bisher die ganze Kulturrunde (Codeprüfung vom 20.12.).
        if(!Covered(t)||History(t) is not {} r)return null;  // ↳ Liefert null, falls !Covered(t)||History(t) is not {} r
        if(cleared&&t.PickedCrop<1)return null;  // ↳ Wer ohne Ernte räumt, verwirft die ganze Kultur selbst, dafür gibt es keine Erstattung.
        var dry=DryToll(t);var rot=WetToll(t);var frost=FrostToll(t);var hail=HailToll(t);  // ↳ Initialisiert dry mit DryToll(t)
        bool insuredFrost=Cover!.Frost;  // ↳ Der Tarif bleibt derselbe, auch wenn erst im Sommer geerntet wird.
        bool frozen=insuredFrost&&(frost.Missing>0||frost.Grade<0);  // ↳ Nur eine wirksame Frostfolge gehört in den Beleg.
        int unpaid=insuredFrost?hail.Missing:Math.Max(frost.Missing,hail.Missing);  // ↳ Hagel bleibt unabhängig von der Wahl unversichert.
        int scar=insuredFrost?hail.Grade:Math.Min(frost.Grade,hail.Grade);  // ↳ Erhalte den nicht versicherten Güteverlust im Vergleichsertrag.
        bool dried=dry.Missing>0||dry.Grade<0,rotten=rot.Missing>0||rot.Grade<0;  // ↳ Legt dried, rotten vom Typ bool an
        if(!dried&&!rotten&&!frozen)return null;  // ↳ Liefert null, falls !dried&&!rotten
        int units=t.PickedCrop+Game.HarvestUnits(t),lost=TollLoss(t,unpaid,Math.Max(frozen?frost.Missing:0,Math.Max(dry.Missing,rot.Missing))),now=Game.Grade(t);  // ↳ Die einmalige Erstattung umfasst den Güteverlust aller Ladungen derselben Ernte.
        if(cleared){lost=lost*t.PickedCrop/units;units=t.PickedCrop;}  // ↳ Beim Räumen zählt nur der gepflückte Anteil. Ganzzahlig abgerundet, damit Räumen nie mehr bringt als Ernten.
        int sound=Game.GradeWith(t,scar<0?scar:Nature.Damage>0?DamageGrade(t,r.GradeChange):0);  // ↳ Initialisiert sound mit Game.GradeWith(t,scar<0?scar:Nature…
        if(lost==0&&sound<=now)return null;  // ↳ Liefert null, falls lost==0&&sound<=now
        decimal full=CoverPrice(t.Crop,sound),damage=lost*full+units*(full-CoverPrice(t.Crop,now));  // ↳ Legt full, damage vom Typ decimal an
        decimal paid=Euro.Round(damage*CropCover.Share);  // ↳ Initialisiert paid mit den gerundeten Wert aus (damage*CropCover.Share)
        return damage<=0||paid<=0?null:new(F.Day,t.Id,t.Crop,units,lost,sound,now,damage,paid)  // ↳ Liefert je nach damage<=0||paid<=0 entweder null oder new(F.Day,t.Id,t…
            {Cause=frozen?(dried&&rotten?CoverCause.All:dried?CoverCause.DryFrost:rotten?CoverCause.WetFrost:CoverCause.Frost):  // ↳ Der gemeinsame Verlust wird nur einmal erstattet.
                dried&&rotten?CoverCause.Both:rotten?CoverCause.Wet:CoverCause.Drought};  // ↳ Beginn von Anfangswerte
    }  // ↳ Ende von ClaimFor
    public static string CauseName(CoverCause cause)=>cause switch{  // ↳ CauseName liefert den passenden Fall für cause
        CoverCause.Frost=>"Spätfrost",CoverCause.DryFrost=>"Trockenheit und Spätfrost",  // ↳ Nennt die am Beet gemessenen Belastungen.
        CoverCause.WetFrost=>"Staunässe und Spätfrost",CoverCause.All=>"Trockenheit, Staunässe und Spätfrost",  // ↳ Mehrere Ursachen teilen sich den Beleg.
        CoverCause.Wet=>"Staunässe",CoverCause.Both=>"Trockenheit und Staunässe",_=>"Trockenheit"};  // ↳ Für CoverCause.Wet gilt "Staunässe"
    string SettleClaim(CoverClaim claim){  // ↳ Definiert SettleClaim mit Rückgabetyp string
        if(S.Cover is not {Running:true} c||!Euro.Valid(F.Money+claim.Paid)||!Euro.Valid(c.Claims+claim.Paid))return "";  // ↳ Liefert "", falls S.Cover is not {Running:true} c||!Euro…
        Game.BookMoney(CropCover.Payout,claim.Paid,claim.K,claim.Units);  // ↳ Ruft Game.BookMoney auf
        c.Claims+=claim.Paid;c.Cases++;  // ↳ Ergänzt c.Claims um claim.Paid
        c.Recent.Add(claim);  // ↳ Ergänzt claim in c.Recent
        if(c.Recent.Count>CropCover.Records)c.Recent.RemoveRange(0,c.Recent.Count-CropCover.Records);  // ↳ Ruft c.Recent.RemoveRange auf, falls c.Recent.Count>CropCover.Records
        string name=Content.Goods[claim.K].Name;  // ↳ Initialisiert name mit Content.Goods[claim.K].Name
        F.Log.Events.Add($"Ernteversicherung · {name} von Beet {claim.Bed}: Schaden durch {CauseName(claim.Cause)} {Euro.Show(claim.Damage)}, Erstattung {Euro.Show(claim.Paid)}.");  // ↳ Ergänzt $"Ernteversicherung · {name} von… in F.Log.Events
        return $"Versicherung erstattet {Euro.Show(claim.Paid)}";  // ↳ Liefert $"Versicherung erstattet {Euro.Show(claim…
    }  // ↳ Ende von SettleClaim

    public static string CoverRule(int rule)=>CropCover.RateOf(rule) is var rate&&rate>0?  // ↳ CoverRule liefert je nach CropCover.RateOf(rule) is… entweder $"{Measures… oder "kein Beitrag"
        $"{Measures.Number(rate*100,Unit.Percent)} % je Nacht":"kein Beitrag";  // ↳ Ergänzt die Deklaration von CoverRule
    // Beitragssatz in Worten: Trockenheit nach der Regel, Staunässe nach Regel und Boden der Beete.
    public string CoverRates(){  // ↳ Definiert CoverRates mit Rückgabetyp string
        decimal dry=CropCover.RateOf(DryRule)+(Cover is {Running:true,Frost:true}?FrostPremiumRate(F.Day):0m),wet=CropCover.RateOf(WetRule);  // ↳ Legt dry, wet vom Typ decimal an
        string Pct(decimal x)=>Measures.Number(AdjustRate(x)*100,Unit.Percent)+" %";  // ↳ Definiert die lokale Funktion Pct
        return dry==0&&wet==0?"kein Beitrag":wet==0?Pct(dry)+" je Nacht":$"bis {Pct(dry+CropCover.WetRateOf(WetRule,0))} je Nacht";  // ↳ Liefert je nach dry==0&&wet==0 entweder "kein Beitrag" oder wet==0?Pct(dry)+"…
    }  // ↳ Ende von CoverRates
    public string ExplainClaim(CoverClaim c){  // ↳ Definiert ExplainClaim mit Rückgabetyp string
        string name=Content.Goods[c.K].Name;  // ↳ Initialisiert name mit Content.Goods[c.K].Name
        List<string> parts=[];  // ↳ Initialisiert parts mit []
        if(c.Lost>0)parts.Add($"{Pieces(c.Lost)} {(c.Lost==1?"fehlte":"fehlten")} zu je {Euro.Show(CoverPrice(c.K,c.From))}");  // ↳ Ergänzt $"{Pieces(c.Lost)} {(c.Lost=… in parts, falls c.Lost>0
        if(c.To<c.From)parts.Add($"{Pieces(c.Units)} {(c.Units==1?"kam":"kamen")} in Güte {Content.Quality[c.To]} statt {Content.Quality[c.From]}");  // ↳ Ergänzt $"{Pieces(c.Units)} {(c.Units=… in parts, falls c.To<c.From
        return $"Tag {c.Day} · {name} von Beet {c.Bed} durch {CauseName(c.Cause)}: {string.Join(", ",parts)}. Schaden {Euro.Show(c.Damage)}, davon {Measures.Number(CropCover.Share*100,Unit.Percent)} % erstattet.";  // ↳ Liefert $"Tag {c.Day} · {name} von Beet {c.Bed}…
    }  // ↳ Ende von ExplainClaim
}  // ↳ Ende von Valley
