using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Hofübergabe (BP-072.04). Die Hofleitung geht freiwillig an eine andere Person über. Der Hof bleibt derselbe:
// Flächen, Tiere, Personal, Anlagen, Kasse, Schulden, Verträge und Lieferungen werden weder kopiert noch umgebucht.
// Die Vorschau stellt beide Personen und alles Übergehende gegenüber und verändert nichts. Erst die Bestätigung
// mit unveränderter Vorschau wechselt Name und Figur der Hofleitung und trägt die Übergabe mit ihrer Bilanz ein.
public sealed record Takeover(int Day,string From,string To,decimal Assets,decimal Debt,decimal Cash)  // ↳ Eine bestätigte Übergabe mit der Übergabebilanz des Tages.
{  // ↳ Beginn von Takeover
    public const int Limit=50;  // ↳ Begrenzt den Spielstand. Pro Tag ist ohnehin nur eine Übergabe möglich.
    [System.Text.Json.Serialization.JsonIgnore] public decimal Equity=>Assets-Debt;  // ↳ Eigenkapital der Übergabe, nur abgeleitet und nicht gespeichert.
}  // ↳ Ende von Takeover

// Eine Zeile der Gegenüberstellung: Thema, Stand bei der abgebenden Person und Stand nach der Übergabe.
public sealed record TakeoverLine(string Topic,string Before,string After);  // ↳ Reine Anzeige, die Bestätigung vergleicht sie Wort für Wort.

public sealed record TakeoverPlan(int Day,string From,bool FromMale,int Since,string To,bool ToMale,  // ↳ Vorschau einer Übergabe ohne Wirkung auf den Spielstand.
    BalanceSheet Balance,IReadOnlyList<TakeoverLine> Lines,string Reason)  // ↳ Übernimmt Bilanz, Gegenüberstellung und den Grund einer Sperre.
{  // ↳ Beginn von TakeoverPlan
    public bool Ok=>Reason=="";  // ↳ Nur eine Vorschau ohne Sperrgrund lässt sich bestätigen.
    internal int Origin {get;init;}  // ↳ Kennt die Hofinstanz. Nach dem Laden gilt eine alte Vorschau nicht mehr.
    // Listen vergleicht ein Record nur über ihre Referenz. Deshalb Bilanzzeilen und Gegenüberstellung einzeln vergleichen.
    internal bool Matches(TakeoverPlan other)=>Origin==other.Origin&&  // ↳ Dieselbe Hofinstanz wie bei der Vorschau.
        (Day,From,FromMale,Since,To,ToMale,Reason)==(other.Day,other.From,other.FromMale,other.Since,other.To,other.ToMale,other.Reason)&&  // ↳ Tag, Personen und Sperrgrund unverändert.
        Balance with{Fixed=Array.Empty<AmountLine>()}==other.Balance with{Fixed=Array.Empty<AmountLine>()}&&  // ↳ Alle Bilanzbeträge außer den Anlagenzeilen.
        Balance.Fixed.SequenceEqual(other.Balance.Fixed)&&Lines.SequenceEqual(other.Lines);  // ↳ Anlagenzeilen und jede angezeigte Zeile gleich.
}  // ↳ Ende von TakeoverPlan

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    static int valleys;  // ↳ Zählt die Hofinstanzen dieses Programmlaufs.
    readonly int origin=Interlocked.Increment(ref valleys);  // ↳ Jede geladene oder neue Instanz erhält eine eigene Nummer.

    public IReadOnlyList<Takeover> Takeovers=>S.Takeovers??(IReadOnlyList<Takeover>)[];  // ↳ Bestätigte Übergaben in zeitlicher Folge.
    // Die erste Leitung nennt die Gründung. Ohne Übergabe ist das die heutige Leitung, auch nach „Figur anpassen“.
    public string FirstLeader=>S.Takeovers is [var first,..]?first.From:S.Name;  // ↳ Die Chronik bleibt nach einer Übergabe zeitgetreu.
    public int LeaderSince=>S.Takeovers is [..,var last]?last.Day:1;  // ↳ Tag, seit dem die heutige Leitung den Hof führt.
    static string Role(bool male)=>male?"Bauer":"Bäuerin";  // ↳ Dieselben Wörter wie bei „Figur anpassen“.

    // Ein Name, der im Tal schon jemandem gehört oder später gehören kann, würde Personen verwechseln.
    bool NameInUse(string name){  // ↳ Definiert NameInUse mit Rückgabetyp bool
        bool Same(string? other)=>string.Equals(other?.Trim(),name,StringComparison.OrdinalIgnoreCase);  // ↳ Vergleicht ohne Groß- und Kleinschreibung.
        bool Person(string full)=>Same(full)||Same(full.Split(' ')[0]);  // ↳ Personal wird oft nur mit dem Vornamen genannt.
        return S.People.Skip(1).Any(a=>Same(a.Name))||neighbours.Any(Same)||S.LocalNames?.Any(n=>Same(n.Name))==true||  // ↳ Mira, Handelshaushalte und Rufnamen im Viertel.
            Applicant.All.Any(a=>Person(a.Name))||S.Staff?.Crew.Any(w=>Person(w.Name))==true||  // ↳ Bewerberinnen, Bewerber und Angestellte.
            Same(S.Village)||Same(FoundingVillage);  // ↳ Auch der Ortsname bleibt eindeutig.
    }  // ↳ Ende von NameInUse

    string? TakeoverBlock(string name){  // ↳ Grund, warum die Vorschau nicht bestätigt werden kann, sonst null.
        if(FarmClosed)return "Der Hof ist aufgegeben. Eine Übergabe ist nicht mehr möglich.";  // ↳ Nach der Betriebsaufgabe steht die Zeit still.
        if(name=="")return "Trage den Namen der Person ein, die den Hof übernimmt.";  // ↳ Ohne Namen keine Übergabe.
        if(Clean(name)!=name)return name.Length>22?"Der Name ist zu lang. Erlaubt sind 22 Zeichen.":  // ↳ Dieselbe Grenze wie beim Gründen.
            "Der Name enthält Zeichen, die das Spiel nicht speichern kann.";  // ↳ Steuerzeichen und Sonderzeichen außerhalb der Schrift.
        if(string.Equals(name,S.Name,StringComparison.OrdinalIgnoreCase))return $"{S.Name} leitet den Hof bereits.";  // ↳ Eine Übergabe braucht zwei Personen.
        if(NameInUse(name))return $"{name} lebt schon im Tal oder steht auf der Bewerbungsliste. Wähle einen anderen Namen.";  // ↳ Keine Verwechslung im Tal.
        if(Player.Jobs.Count!=0||Player.Next!=null||Player.Dispatch!=null||Trip?.Actor==0||S.Payload!=null)  // ↳ Dieselbe Bedingung wie beim Bauen auf der Baustelle.
            return "Erst die laufende Arbeit abschließen.";  // ↳ Die Hofleitung übergibt erst mit freien Händen.
        if(S.Takeovers is [..,var last]&&last.Day==F.Day)return $"Heute wurde der Hof bereits übergeben. Die nächste Übergabe ist ab Tag {F.Day+1} möglich.";  // ↳ Eine Übergabe je Tag.
        if(Takeovers.Count>=Takeover.Limit)return $"Die Hofchronik führt höchstens {Takeover.Limit} Übergaben.";  // ↳ Hält den Spielstand begrenzt.
        return null;  // ↳ Keine Sperre
    }  // ↳ Ende von TakeoverBlock

    // Die Vorschau liest Bilanz, Kredit, Liefervertrag, Vorbestellungen, Police, Löhne, Personal und Regeln aus ihren
    // eigenen Rechnungen. Sie bucht nichts und legt keine Reservierung an.
    public TakeoverPlan TakeoverPlan(string name,bool male){  // ↳ Definiert TakeoverPlan mit Rückgabetyp TakeoverPlan
        string to=(name??"").Trim();  // ↳ Führende und folgende Leerzeichen zählen nicht.
        string from=S.Name,who=to==""?"die übernehmende Person":to;  // ↳ Im Text steht vor der Eingabe eine neutrale Bezeichnung.
        var sheet=Balance();  // ↳ Dieselbe Bilanz wie im Hofbuch unter Betrieb → Bilanz.
        string duties=Duties();  // ↳ Rechnet Kredit, Vertrag, Bestellungen und Löhne nur einmal.
        var lines=new List<TakeoverLine>{  // ↳ Die Gegenüberstellung in der Reihenfolge der Anzeige.
            new("Personen",$"{from} · {Role(S.Male)} · leitet den Hof seit Tag {LeaderSince}",  // ↳ Abgebende Person mit Beginn ihrer Leitung.
                to==""?"Noch kein Name eingetragen":$"{to} · {Role(male)} · leitet den Hof ab Tag {F.Day}"),  // ↳ Übernehmende Person ab heute.
            new("Eigentum",Holdings(),$"Geht ungeteilt an {who}, nichts wird verkauft."),  // ↳ Derselbe Hof wechselt die Leitung.
            new("Kasse und Bilanz",$"Kasse {Euro.Show(F.Money)} · Vermögen {Euro.Show(sheet.Total)} · Schulden {Euro.Show(sheet.Debt)}",  // ↳ Aktiva und Gläubiger am Tag der Übergabe.
                $"Kasse und Schulden bleiben beim Hof · Eigenkapital {Euro.Show(sheet.Equity)}"),  // ↳ Keine Auszahlung und keine neue Schuld.
            new("Verpflichtungen",duties,duties==NoDuties?"Keine.":  // ↳ Ohne offene Verpflichtung gibt es nichts zu übernehmen.
                $"Gehen unverändert an {who}, mit denselben Terminen, Raten und Preisen."),  // ↳ Der Vertrag mit dem Hof besteht weiter.
            new("Zuständigkeiten",Charge(from),Charge(to==""?"neue Leitung":to)),  // ↳ Nur die Hofleitung wechselt, Vorarbeit und Regeln bleiben.
            new("Private Mittel",$"Bleiben bei {from}, sie gehören nicht zum Hof.","Wechseln nur mit eigener Vereinbarung.")  // ↳ Die Hofkasse ist keine Privatkasse.
        };  // ↳ Ende der Gegenüberstellung
        return new(F.Day,from,S.Male,LeaderSince,to,male,sheet,lines.AsReadOnly(),TakeoverBlock(to)??""){Origin=origin};  // ↳ Bindet die Vorschau an diese Hofinstanz.
    }  // ↳ Ende von TakeoverPlan

    string Holdings(){  // ↳ Zählt, was dem Hof gehört, ohne etwas anzulegen.
        int parcels=S.Land.Count(p=>p.Owner==0),beds=F.Tiles.Count;  // ↳ Eigene Flurstücke und Beete.
        int built=S.Sites.Count(x=>x.Owner==0&&!x.Grows&&x.Kind is not ("path" or "apple" or "chair" or "parasol"));  // ↳ Gebäude und Anlagen ohne Wege, Bäume und frei gestellte Terrassenmöbel.
        int birds=S.Flocks.Sum(f=>f.Birds.Count),fish=S.Fishery?.Pools.Where(p=>By(p.Id) is {Kind:"pond",Owner:0}).Sum(p=>p.Total)??0;  // ↳ Tiere im Stall und im eigenen Teich.
        // Weidetiere im Offenstall und Bienenvölker gehören wie die Hühner zum Hof (BP-052.02, BP-052.01). Bis zum 22.12.
        // fehlten sie in dieser Zeile, obwohl die Übergabe sie wie alle Tiere beim Hof lässt.
        int sheep=S.Pasture?.Herds.Sum(h=>h.Animals.Count(a=>a.Kind=="schaf"))??0,goats=S.Pasture?.Herds.Sum(h=>h.Animals.Count(a=>a.Kind=="ziege"))??0;  // ↳ Nach Art wie im Fenster am Offenstall.
        int cows=S.Pasture?.Herds.Sum(h=>h.Animals.Count(a=>a.Kind=="rind"))??0;  // ↳ Rinder bleiben wie Schafe und Ziegen beim Hof (BP-051.03).
        int colonies=S.Apiary?.Hives.Count(h=>!h.Empty)??0;  // ↳ Nur Beuten mit Volk, eine leere Beute zählt beim Bau.
        var parts=new List<string>{$"{parcels} {(parcels==1?"Flurstück":"Flurstücke")} mit {parcels*ParcelArea} m²"};  // ↳ Die Fläche in denselben Metermaßen wie beim Landkauf.
        void Add(int n,string one,string many){if(n>0)parts.Add($"{n} {(n==1?one:many)}");}  // ↳ Nennt nur Vorhandenes.
        Add(OutfieldsOwned,"Außenfläche","Außenflächen");  // ↳ Gekaufte Flächen weit draußen bleiben beim Hof (BP-012.05).
        Add(beds,"Beet","Beete");Add(built,"Bau","Bauten");Add(S.Trees.Count,"Obstbaum","Obstbäume");  // ↳ Beete, Bauten und Bäume.
        Add(birds,"Huhn","Hühner");Add(sheep,"Schaf","Schafe");Add(goats,"Ziege","Ziegen");Add(cows,"Rind","Rinder");Add(colonies,"Bienenvolk","Bienenvölker");  // ↳ Tiere in Stall, Offenstall und Beute, Rinder hinter den Ziegen wie auf der Seite Rassen.
        Add(fish,"Teichfisch","Teichfische");Add(Stock,"Stück Ware","Stück Ware");  // ↳ Fische und Lager.
        return string.Join(" · ",parts);  // ↳ Eine Zeile je Hof.
    }  // ↳ Ende von Holdings

    const string NoDuties="Keine offenen Verpflichtungen.";  // ↳ Gemeinsamer Text für Vorschau und Vergleich.
    string Duties(){  // ↳ Laufende Verpflichtungen des Hofs mit ihren Gläubigern und Terminen.
        var parts=new List<string>();  // ↳ Sammelt nur Verpflichtungen, die es heute gibt.
        if(Bank.Loan is {} loan)parts.Add(loan.Crisis>0?$"Sanierung beim Fonds, {Euro.Show(loan.Balance)} offen":  // ↳ Im Verfahren zählt die gesamte offene Schuld.
            $"Kredit beim Fonds {Euro.Show(loan.Principal)}, Rate {Euro.Show(loan.Next.Total)} an Tag {loan.Due}");  // ↳ Gläubiger, Restkapital und nächste Rate.
        if(S.Deal is {} deal&&RemainingDealWeeks().Count is var open)  // ↳ Dieselben Fristen wie im Dorfhandel.
            parts.Add($"Liefervertrag mit {Content.Buyers[deal.Buyer].Name}, {open} {(open==1?"Abholung":"Abholungen")} offen");  // ↳ Abnehmer und verbleibende Abholabende.
        if(Preorders.Count>0)parts.Add($"{Preorders.Count} {(Preorders.Count==1?"Vorbestellung":"Vorbestellungen")} im Fachmarkt");  // ↳ Zahlbar bei Abholung zum Preis des Bestelltags.
        if(PendingPurchase!=null)parts.Add("Einkauf unterwegs zum Hof");  // ↳ Die laufende Lieferung aus dem Fachmarkt.
        if(Insured)parts.Add("Ernteversicherung");  // ↳ Die Police gilt für den Hof weiter.
        if(TaxDuty() is {} tax)parts.Add(tax);  // ↳ Steuerpflicht, offene Forderungen und Erklärung bleiben beim Hof.
        int crew=Crew.Count();  // ↳ Laufende Arbeitsverträge ohne ausgeschiedene Personen.
        var staff=new List<string>();  // ↳ Arbeitsverträge und die feste Buchung von Mira.
        if(crew>0)staff.Add($"{crew} {(crew==1?"Arbeitsvertrag":"Arbeitsverträge")}");  // ↳ Angestellte mit laufendem Vertrag.
        if(MiraDays!=0)staff.Add("Mira an festen Tagen");  // ↳ Die feste Buchung gilt für den Hof weiter.
        if(staff.Count>0)parts.Add($"{string.Join(" und ",staff)}, Löhne {Euro.Show(Forecast().Days.Sum(d=>d.Wages))} in {ForecastDays} Tagen");  // ↳ Dieselbe Lohnsumme wie in der Prognose.
        return parts.Count==0?NoDuties:string.Join(" · ",parts);  // ↳ Nennt alle Verpflichtungen in einer Zeile.
    }  // ↳ Ende von Duties

    // Steuern als Verpflichtung des Hofs (BP-071.10): die laufende Pflicht, offene Forderungen mit dem frühesten Termin
    // und eine Erklärung, die noch abzugeben ist oder heute Abend beschieden wird, nach dem Ende der Pflicht auch die
    // Erklärung für die gezählten Tage des laufenden Jahres. Ohne Steuerbuch, oder wenn nach dem Ende nichts mehr offen
    // ist, nichts. Bis zum 22.12. fehlten die Steuern in der Gegenüberstellung.
    string? TaxDuty(){  // ↳ Eine Angabe in der Zeile der Verpflichtungen.
        if(S.Taxes is not {} b)return null;  // ↳ Ohne Regel nichts.
        var bits=new List<string>();  // ↳ Forderungen und Erklärung.
        if(b.Open.Count>0){  // ↳ Offene Forderungen des Finanzamts.
            int first=b.Open.Min(d=>d.Due);  // ↳ Der früheste Termin aller Forderungen.
            bits.Add($"{Euro.Show(TaxOpen)} {(first<F.Day?$"fällig seit Tag {first}":first==F.Day?"heute fällig":$"fällig an Tag {first}")}");  // ↳ Summe und Termin, kurz für die Karte.
        }  // ↳ Ende der Forderungen
        if(PendingTaxYear is {} y)bits.Add(y.Filed>0?$"Bescheid für Jahr {y.Year} heute Abend":  // ↳ Abgegeben, der Bescheid folgt am Abend.
            TaxDeadline(y) is >0 and var end?$"Erklärung für Jahr {y.Year} bis Tag {end}":$"Schätzung für Jahr {y.Year} heute Abend");  // ↳ Frist oder Schätzung wie auf der Seite Steuern.
        else if(!b.Running&&b.Years.Find(x=>!x.Closed&&(x.Days>0||x.Prepaid>0)) is {} last)bits.Add($"Erklärung für Jahr {last.Year} nach dem Jahresende");  // ↳ Nach dem Ende bleibt die Erklärung für die gezählten Tage.
        if(!b.Running&&bits.Count==0)return null;  // ↳ Beendete Pflicht ohne Rest.
        return (b.Running?"Steuerpflicht beim Finanzamt":"Steuern beim Finanzamt")+(bits.Count>0?", "+string.Join(", ",bits):"");  // ↳ Gläubiger und Termine wie beim Kredit.
    }  // ↳ Ende von TaxDuty

    string Charge(string leader){  // ↳ Wer welche Aufgabe am Hof verantwortet.
        string plan=Foreman is {} lead?$"Tagesplanung {lead.Name}":"Tagesplanung bei der Hofleitung";  // ↳ Die bestimmte Vorarbeit behält ihre Aufgabe.
        int rules=S.Rules?.Rules.Count??0;  // ↳ Betriebsregeln gehören zum Hof und nicht zur Person.
        return $"Hofleitung {leader} · {plan}"+(rules>0?$" · {rules} {(rules==1?"Betriebsregel":"Betriebsregeln")}":"");  // ↳ Nennt Leitung, Planung und Regeln.
    }  // ↳ Ende von Charge

    // Übernimmt nur eine unveränderte Vorschau. Geld, Ware, Flächen, Verträge und Personal bleiben unberührt.
    public Result ConfirmTakeover(TakeoverPlan? plan){  // ↳ Definiert ConfirmTakeover mit Rückgabetyp Result
        if(plan==null)return No("Die Vorschau fehlt.");  // ↳ Ohne Gegenüberstellung keine Übergabe.
        if(plan.Origin!=origin)return No("Die Vorschau gehört zu einem anderen Spielstand. Öffne die Hofübergabe erneut.");  // ↳ Laden vor der Bestätigung lässt die Leitung im Amt.
        if(S.Takeovers is [..,var last]&&(last.Day,last.From,last.To)==(plan.Day,plan.From,plan.To))  // ↳ Dieselbe Vorschau wurde schon übernommen.
            return No($"Die Übergabe an {plan.To} ist bereits bestätigt.");  // ↳ Eine Vorschau wirkt genau einmal.
        if(!plan.Ok)return No(plan.Reason);  // ↳ Eine gesperrte Vorschau bleibt gesperrt.
        var actual=TakeoverPlan(plan.To,plan.ToMale);  // ↳ Rechnet die Vorschau mit dem heutigen Hof neu.
        if(!actual.Matches(plan))return No("Der Hof hat sich seit der Vorschau verändert. Prüfe die Übergabe erneut.");  // ↳ Keine Übergabe auf veralteter Grundlage.
        var entry=new Takeover(F.Day,S.Name,actual.To,Euro.Round(actual.Balance.Total),Euro.Round(actual.Balance.Debt),F.Money);  // ↳ Hält die Übergabebilanz des Tages fest.
        (S.Takeovers??=[]).Add(entry);  // ↳ Höfe ohne Übergabe speichern das Feld nicht.
        Personalise(actual.To,actual.ToMale);  // ↳ Derselbe Weg wie „Figur anpassen“ setzt Name und Figur.
        Revision++;  // ↳ Anzeigen lesen den neuen Namen sofort.
        return Yes($"Hofübergabe · {entry.From} übergibt den Hof an {entry.To}. Alles Übrige bleibt beim Hof.");  // ↳ Meldung für Hofpost und Tagebuch.
    }  // ↳ Ende von ConfirmTakeover

    public static string TakeoverText(Takeover t)=>  // ↳ Text der Chronikzeile mit der gespeicherten Übergabebilanz.
        $"Von {t.From} · Vermögen {Euro.Show(t.Assets)} · Schulden {Euro.Show(t.Debt)} · Kasse {Euro.Show(t.Cash)}";  // ↳ Der Titel nennt die neue Leitung, der Text die abgebende Person und die Bilanz.

    // Beim Speichern und Laden: Tage aufsteigend bis heute, gültige Namen und Centbeträge in den Grenzen des Kredits.
    internal static bool ValidTakeovers(State s){  // ↳ Definiert ValidTakeovers mit Rückgabetyp bool
        if(s.Takeovers is not {} list)return true;  // ↳ Höfe ohne Übergabe bleiben unverändert gültig.
        if(list.Count is 0 or >Takeover.Limit)return false;  // ↳ Eine leere Liste wird nie gespeichert.
        int last=0;  // ↳ Der Tag der vorigen Übergabe.
        foreach(var t in list){  // ↳ Prüft jede Übergabe einzeln.
            if(t is not {From:{Length:>0} from,To:{Length:>0} to}||from!=Clean(from)||to!=Clean(to)||  // ↳ Namen wie beim Gründen.
                string.Equals(from,to,StringComparison.OrdinalIgnoreCase)||t.Day<=last||t.Day>s.Farm.Day||  // ↳ Zwei Personen, eine Übergabe je Tag, nicht in der Zukunft.
                !Euro.Valid(t.Assets)||!Euro.Valid(t.Debt)||!Euro.Valid(t.Cash)||t.Debt>200)return false;  // ↳ Centbeträge und höchstens die größte Kreditsumme.
            last=t.Day;  // ↳ Merkt den Tag für die Reihenfolge.
        }  // ↳ Ende der Prüfung je Übergabe
        return true;  // ↳ Alle Übergaben sind schlüssig.
    }  // ↳ Ende von ValidTakeovers
}  // ↳ Ende von Valley
