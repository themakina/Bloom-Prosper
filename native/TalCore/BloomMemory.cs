using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum ConversationEnd { Pending, Delivered, Cancelled, Declined }  // ↳ Definiert die Aufzählung ConversationEnd
public sealed record Exchange(long Id,int Actor,int Seller,int Site,string Item,int Grade,int Count,  // ↳ Definiert den Datensatz Exchange
    int Day,decimal Requested,decimal Unit,string Choice,ConversationEnd Outcome)  // ↳ Übernimmt Day vom Typ int
{  // ↳ Beginn von Exchange
    public decimal Total=>Unit*Count;  // ↳ Total liefert Unit*Count
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public decimal? PriorUnit {get;init;}  // ↳ Nur zugesagte Gegenangebote haben einen geprüften Vergleichspreis.
    [JsonIgnore] public decimal? PaidDifference=>Outcome==ConversationEnd.Delivered?(Unit-PriorUnit)*Count:null;  // ↳ Ohne echte Übergabe gibt es keinen Vergleich mit bezahltem Geld.
    public bool Matches(int seller,TaskOrder job)=>job.Tool=="sell"&&job.Direct&&job.Buyer==Actor&&Seller==seller&&  // ↳ Matches liefert job.Tool=="sell"&&job.Direct&&job.Buyer=…
        Site==job.Id&&Item==job.K&&Count==job.Units&&Grade==job.Q&&Unit==job.UnitPrice;  // ↳ Verknüpft die Teilausdrücke mit ==
    internal bool Valid(int day,long max)=>Id>0&&Id<=max&&Day>=1&&Day<=day&&Seller is 0 or 1&&Actor is >=2 and <=5&&  // ↳ Valid liefert Id>0&&Id<=max&&Day>=1&&Day<=day&&Seller is…
        Site>0&&Grade is >=0 and <=2&&Count is >=1 and <=Valley.CupboardSize&&Euro.Valid(Requested)&&  // ↳ Verknüpft die Teilausdrücke mit >
        (PriorUnit==null||Outcome!=ConversationEnd.Declined&&PriorUnit is >0 and <=200&&Euro.Valid(PriorUnit.Value)&&PriorUnit.Value*Count<=200)&&  // ↳ Keine Absage, ungültigen Centbeträge oder unbezahlbare Beträge als Ausgangsgebot zulassen.
        Unit>0&&Euro.Valid(Unit)&&Unit<=200&&Total<=200&&Item!=null&&Valley.Produce(Item)&&  // ↳ Verknüpft die Teilausdrücke mit >
        Choice is "match" or "careful" or "middle" or "limit"&&Enum.IsDefined(Outcome);  // ↳ Ergänzt die Deklaration von Valid
}  // ↳ Ende von Exchange

public sealed class ActorMemory  // ↳ Definiert die Klasse ActorMemory
{  // ↳ Beginn von ActorMemory
    public long Sales,Refusals,Interrupted;  // ↳ Legt Sales, Refusals, Interrupted vom Typ long an
    public int Last;  // ↳ Legt Last vom Typ int an
    public decimal Paid;  // ↳ Legt Paid vom Typ decimal an
    public List<Exchange> Recent=[];  // ↳ Initialisiert Recent mit []
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Exchange>? Earlier;  // ↳ Je Ware und Ergebnis höchstens ein älterer Nachweis für den Spieler.
    internal IEnumerable<Exchange> Receipts()=>Earlier==null?Recent:Recent.Concat(Earlier);  // ↳ Die Modellberatung bleibt auf Recent begrenzt.
    // Bloom Social. A conversation after broken promises leaves a bounded trace per household.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Goodwill,Talked;  // ↳ Legt Goodwill, Talked vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Promise;  // ↳ Legt Promise vom Typ bool an
    public int Confidence=>(int)Math.Clamp(Sales-Interrupted*2-Refusals/2+Goodwill,-6,6);  // ↳ Confidence liefert (int)Math.Clamp(Sales-Interrupted*2-Refusa…

    public Exchange? Recall(string item,int day)=>Recent.MaxBy(x=>(x.Item==item?40:0)+  // ↳ Recall liefert Recent.MaxBy(x=>(x.Item==item?40:0)+ (x…
        (x.Outcome==ConversationEnd.Delivered?12:0)+Math.Min(8,x.Count)+Math.Max(0,28-(day-x.Day)));  // ↳ Ergänzt die Argumente von Recent.MaxBy
    internal void Remember(Exchange note){  // ↳ Definiert die Aktion Remember
        if(note.Outcome==ConversationEnd.Delivered){Sales++;Paid+=note.Total;}  // ↳ Führt den Zweig aus, wenn note.Outcome==ConversationEnd.Delivered
        else if(note.Outcome==ConversationEnd.Declined)Refusals++;  // ↳ Sonst gilt die Bedingung note.Outcome==ConversationEnd.Declined
        else Interrupted++;  // ↳ Führt den Alternativzweig aus
        // A requested reliable delivery is settled by the very next handover or cancellation.
        if(Promise&&note.Outcome!=ConversationEnd.Declined){  // ↳ Führt den Zweig aus, wenn Promise&&note.Outcome!=ConversationEnd…
            Promise=false;  // ↳ Setzt Promise auf false
            Goodwill=note.Outcome==ConversationEnd.Delivered?Math.Min(3,Goodwill+2):Math.Max(-3,Goodwill-1);  // ↳ Setzt Goodwill auf je nach note.Outcome=… entweder Math.Min(3… oder Math.Max(-3…
        }  // ↳ Ende von Bedingung Promise&&note.Outcome!…
        Last=note.Day;  // ↳ Setzt Last auf note.Day
        Recent.Insert(0,note);  // ↳ Ruft Recent.Insert auf
        Earlier?.RemoveAll(x=>x.Item==note.Item&&x.Outcome==note.Outcome);  // ↳ Der neue Eintrag löst einen gleichartigen Altbeleg ab.
        if(Earlier is {Count:0})Earlier=null;  // ↳ Kein leeres Archiv in den Spielstand schreiben.
        if(Recent.Count>12){  // ↳ Die zwölf letzten Gespräche bleiben wie bisher vollständig.
            var old=Recent[12];Recent.RemoveAt(12);  // ↳ Nur ein aus dem Kurzzeitverlauf verdrängter Beleg kommt infrage.
            if(!Recent.Any(x=>x.Item==old.Item&&x.Outcome==old.Outcome))(Earlier??=[]).Insert(0,old);  // ↳ Den jüngsten Nachweis eines sonst verschwundenen Ausgangs behalten.
        }  // ↳ Wiederholungen vergrößern den Rückblick nicht.
    }  // ↳ Ende von Remember
    internal bool Valid(int owner,int day,long max){  // ↳ Definiert Valid mit Rückgabetyp bool
        if(Sales<0||Refusals<0||Interrupted<0||Sales>max||Refusals>max||Interrupted>max||  // ↳ Liefert false, falls Sales<0||Refusals<0||Interrupted<0||Sale…
            Sales+Refusals+Interrupted>max||Paid<0||Paid>Sales*200m||Paid!=Euro.Round(Paid)||  // ↳ Verknüpft die Teilausdrücke mit >
            Goodwill is <-3 or >3||Talked<0||Talked>day||Talked==0&&(Goodwill!=0||Promise)||  // ↳ Ergänzt die Bedingung Sales<0||Refusals<0||Interrupted<0||Sales>…
            Recent is not {Count:>0 and <=12}||Recent.Count!=Math.Min(12,Sales+Refusals+Interrupted))return false;  // ↳ Ergänzt die Bedingung Sales<0||Refusals<0||Interrupted<0||Sales>…
        long previous=max+1;int stamp=day;  // ↳ Initialisiert previous mit max+1
        if(Earlier!=null&&(Recent.Count!=12||Earlier.Count==0||Earlier.Count>3*Valley.Content.Goods.Count))return false;  // ↳ Ein Archiv setzt zwölf neuere Belege voraus.
        var kinds=new HashSet<(string,ConversationEnd)>();int index=0;  // ↳ Alte Belege dürfen kein bereits sichtbares Ergebnis wiederholen.
        foreach(var e in Receipts()){  // ↳ Die zeitliche Reihenfolge über die Archivgrenze hinweg prüfen.
            if(e==null||!e.Valid(day,max)||e.Actor!=owner||e.Outcome==ConversationEnd.Pending||e.Id>=previous||e.Day>stamp)return false;  // ↳ Liefert false, falls e==null||!e.Valid(day,max)||e.Actor!…
            if(!kinds.Add((e.Item,e.Outcome))&&index>=12)return false;  // ↳ Wiederholte Gespräche sind nur unter den zwölf jüngsten erlaubt.
            index++;  // ↳ Der nächste Beleg ist älter.
            previous=e.Id;stamp=e.Day;  // ↳ Setzt previous auf e.Id
        }  // ↳ Ende von Schleife über Recent
        var delivered=Receipts().Where(e=>e.Outcome==ConversationEnd.Delivered).ToArray();  // ↳ Auch ältere Belege auf Widersprüche prüfen.
        return Last==Recent[0].Day&&delivered.Length<=Sales&&  // ↳ Liefert Last==Recent[0].Day&&delivered.Length<…
            Receipts().Count(e=>e.Outcome==ConversationEnd.Declined)<=Refusals&&  // ↳ Auch ältere Belege auf Widersprüche prüfen.
            Receipts().Count(e=>e.Outcome==ConversationEnd.Cancelled)<=Interrupted&&  // ↳ Auch ältere Belege auf Widersprüche prüfen.
            (Sales==delivered.Length?Paid==delivered.Sum(e=>e.Total):Paid>delivered.Sum(e=>e.Total));  // ↳ Vervollständigt den Rückgabewert von Valid
    }  // ↳ Ende von Valid
}  // ↳ Ende von ActorMemory
internal static class MemoryWords  // ↳ Gemeinsame lokale Suche über bekannte Waren und nachgewiesene Ergebnisse.
{  // ↳ Suchtexte gelangen weder ins Modell noch in den Hof.
    internal static DiscoverySearch.Query Prepare(string text){  // ↳ Häufige Fragen auf ihre sachlichen Suchbegriffe zurückführen.
        var words=(" "+DiscoverySearch.Normalize(text)+" ").Replace(" unbezahlt "," ohnezahlung ").Replace(" zu wenig "," fehlmenge ").Replace(" nicht bezahlt "," ohnezahlung ")  // ↳ Verneinungen vor dem Zerlegen beachten.
            .Replace(" nicht abgeholt "," ausfall ").Replace(" nicht geliefert "," ausfall ").Replace(" strafe bezahlt "," strafe ");  // ↳ Eine bezahlte Strafe ist keine Einnahme.
        return DiscoverySearch.Prepare(string.Join(" ",words.Split(' ',StringSplitOptions.RemoveEmptyEntries).Where(w=>w is not  // ↳ Nur bekannte Fragewörter und Bindewörter auslassen.
            ("ich" or "mir" or "meine" or "mein" or "wir" or "uns" or "der" or "die" or "das" or "ein" or "eine" or "den" or "dem" or "ist" or "im" or "bei" or "an" or "fur" or "mit" or "und" or  // ↳ Keine fremden Partnernamen einfügen.
            "wann" or "wie" or "viel" or "wieviel" or "welche" or "welchen" or "welcher" or "wofur" or "was" or "zeig" or "zeige" or "bitte" or "letzte" or "zuletzt" or  // ↳ Gängige Einleitungen von Fragen.
            "gab" or "es" or "wurde" or "wurden" or "war" or "waren" or "hat" or "habe" or "haben" or "musste" or "bekommen" or "angebot" or "angebote" or "lieferung" or "lieferungen"))));  // ↳ Unbekannte Schlüsselworte bleiben wirksam.
    }  // ↳ Die Trefferprüfung nutzt dieselben Schreibvarianten wie die Ortsuche.
}  // ↳ Keine freie Textdeutung durch einen externen Dienst.
public sealed record ContractMemory(string Buyer,string K,int Signed,int Day,int Grade,int Units,decimal Paid,decimal Fee,decimal Bonus,bool Blocked,int Times=1){  // ↳ Merkt pro Betrieb, Ware und Ausgang nur den letzten Termin und die bisherige Häufigkeit.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Quantity {get;init;}  // ↳ Kleinere Vertragsmengen bei der Speicherung unterscheiden.
    [JsonIgnore] public int Required=>Quantity??Valley.DealMaximum(Valley.Content.Buyers[Buyer]);  // ↳ Der unterschriebene Bedarf entscheidet über die vollständige Abholung.
    [JsonIgnore] public string Result=>Blocked?"Buchungsgrenze":Units==0?"Ausfall":Units<Required?"Teilabholung":Bonus>0?"Mit Bonus":"Vollständig";  // ↳ Eine gesperrte Buchung ist keine Fehlmenge.
    internal int Match(DiscoverySearch.Query search){  // ↳ Verknüpft Fragen mit der tatsächlichen Bedeutung der Belege.
        string topic=Blocked?"gesperrt Buchungslimit":Units==0?"fehlende Ware Fehlmenge Ausfall ausgefallen ausgeblieben ohnezahlung":  // ↳ Eine nicht ausgelieferte Bestellung liefert keine Einnahme.
            Units<Required?"fehlende Ware Fehlmenge teilweise bezahlt": "erfüllt geliefert bezahlt";  // ↳ Eine Teilzahlung zählt nicht als vollständiger Termin.
        string item=DiscoverySearch.Normalize(Valley.Content.Goods[K].Name);  // ↳ Umlaute mit denselben Regeln wie in der Chronik behandeln.
        string words=topic+" "+Result+(Fee>0?" Vertragsstrafe Kosten":"")+(Paid>0?" Erlös Einnahmen":"");  // ↳ Nur tatsächlich bezahlte Beträge über Kosten oder Erlös finden.
        return DiscoverySearch.Rank(item,item+" "+DiscoverySearch.Normalize(words),search);  // ↳ Wortgruppen und Schreibvarianten ausschließlich vor Ort suchen.
    }  // ↳ Kein Freitext verlässt die Ansicht.
    internal static bool Valid(List<ContractMemory> notes,int today){  // ↳ Auch nach vielen Jahren bleibt die Größe an die Warenliste gebunden.
        if(notes.Count>5*Valley.Content.Buyers.Values.Sum(b=>b.Wants.Length))return false;  // ↳ Höchstens fünf verschiedene Ergebnisse je Ware und Betrieb.
        HashSet<(string,string,string)> found=[];long count=0;int last=today;  // ↳ An einem Tag ist nur eine Abholung möglich.
        foreach(var n in notes){  // ↳ Neuere Einträge stehen zuerst.
            if(n==null||n.K==null||n.Buyer==null||!Valley.Content.Buyers.TryGetValue(n.Buyer,out var buyer)||!buyer.Wants.Contains(n.K)||  // ↳ Keine abweichende Zuordnung zu einem fremden Betrieb.
                !Valley.Content.Goods.ContainsKey(n.K)||n.Signed<1||n.Day<=0||n.Day>=last||n.Day-n.Signed is <1 or >Valley.DealMaxLead+(Valley.DealWeeks-1)*Valley.DealMaxGap||  // ↳ Auch kurze Anläufe und lange Abstände derselben Terminregel beachten.
                n.Quantity is int quantity&&(quantity<1||quantity>=Valley.DealMaximum(buyer))||  // ↳ Die Standardmenge bleibt ohne Zusatzwert gespeichert.
                n.Grade is <0 or >2||n.Units<0||n.Units>n.Required||n.Times<=0||(count+=n.Times)>=today||  // ↳ Güte und Mengen sowie die Gesamtzahl der Termine begrenzen.
                !Euro.Valid(n.Paid)||!Euro.Valid(n.Fee)||!Euro.Valid(n.Bonus)||(n.Paid>0)!=(n.Units>0)||  // ↳ Weder Erlös ohne Ware noch kostenlose Abholung.
                n.Blocked&&(n.Units!=0||n.Fee!=0)||n.Fee>0&&n.Units==n.Required||n.Bonus>0&&n.Units!=n.Required||  // ↳ Gebühren und Bonus dürfen sich nicht widersprechen.
                !found.Add((n.Buyer,n.K,n.Result)))return false;  // ↳ Doppelte Erinnerungen nicht als weitere Lieferung anerkennen.
            last=n.Day;  // ↳ Die folgende Erinnerung muss älter sein.
        }  // ↳ Alle Angaben dienen nur dem Rückblick.
        return true;  // ↳ Die Erinnerung kann keine Zahlung auslösen.
    }  // ↳ Die Wirtschaft prüft ihre eigenen Belege weiterhin unabhängig.
}  // ↳ Abschluss der begrenzten Vertragserinnerung.
public sealed class IntelligenceBook  // ↳ Definiert die Klasse IntelligenceBook
{  // ↳ Beginn von IntelligenceBook
    public int Version=BloomDirectory.Protocol,SettingsRevision;  // ↳ Legt Version, SettingsRevision vom Typ int an
    public long Serial;  // ↳ Legt Serial vom Typ long an
    public Dictionary<string,ModulePolicy> Policies=[];  // ↳ Initialisiert Policies mit []
    public Dictionary<int,ActorMemory> Actors=[];  // ↳ Initialisiert Actors mit []
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<ContractMemory>? Contracts;  // ↳ Null für ältere Höfe und leer nach bewusstem Vergessen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MarketVolume? Volume;  // ↳ Zur Wochenprüfung genügen zwei Beträge und der letzte Zahlungstag.
    public Exchange? Pending;  // ↳ Legt Pending vom Typ Exchange? an
    public VillagePlan? Village;  // ↳ Legt Village vom Typ VillagePlan? an
    // Later additions are optional, so an older farm keeps its exact bytes until they are used.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DemandFocus? Demand;  // ↳ Legt Demand vom Typ DemandFocus? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<NeighbourFarm>? Farms;  // ↳ Legt Farms vom Typ List<NeighbourFarm>? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,HabitMemory>? Habits;  // ↳ Legt Habits vom Typ Dictionary<string,HabitMemory>? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Decision>? Trail;  // ↳ Legt Trail vom Typ List<Decision>? an
    internal bool Valid(State s){  // ↳ Definiert Valid mit Rückgabetyp bool
        if(Volume!=null&&!Volume.Valid(s.Farm.Day,Serial))return false;  // ↳ Kein negatives oder unplausibles Verkaufsvolumen laden.
        if(Contracts!=null&&!ContractMemory.Valid(Contracts,s.Farm.Day))return false;  // ↳ Unplausible Abholungen vor der Anzeige abweisen.
        if(Demand!=null&&!Demand.Valid(s.Farm.Day)||Farms!=null&&!NeighbourFarm.Valid(Farms,s.Farm.Day)||  // ↳ Liefert false, falls Demand!=null&&!Demand.Valid(s.Farm.Day…
           Trail!=null&&!Decision.Valid(Trail,s.Farm.Day)||  // ↳ Verknüpft die Teilausdrücke mit &&
           Habits!=null&&(Habits.Count is 0 or >32||Habits.Any(h=>!BloomDirectory.Key(h.Key)||h.Value==null||!h.Value.Valid(s.Farm.Day))))return false;  // ↳ Verknüpft die Teilausdrücke mit &&
        if(Village!=null&&!Village.Valid(s.Farm.Day)||Version!=BloomDirectory.Protocol||Serial is <0 or >1_000_000_000||SettingsRevision<0||  // ↳ Liefert false, falls Village!=null&&!Village.Valid(s.Farm.Day…
           Policies==null||Policies.Count>BloomDirectory.Modules.Count||Actors is not {Count:<=4}||  // ↳ Verknüpft die Teilausdrücke mit ==
           Policies.Any(x=>!BloomDirectory.Modules.ContainsKey(x.Key)||x.Value==null||!x.Value.ValidFor(x.Key))||  // ↳ Ruft Policies.Any auf
           Actors.Any(x=>x.Key is <2 or >5||x.Value==null||!x.Value.Valid(x.Key,s.Farm.Day,Serial)))return false;  // ↳ Ruft Actors.Any auf
        var ids=new HashSet<long>();  // ↳ Initialisiert ids mit ein neues Objekt vom Typ HashSet<long>
        if(Actors.Values.SelectMany(x=>x.Receipts()).Any(r=>!ids.Add(r.Id)))return false;  // ↳ Auch ältere Belege auf Widersprüche prüfen.
        if(Actors.Values.Sum(m=>m.Sales+m.Refusals+m.Interrupted)+(Pending==null?0:1)>Serial)return false;  // ↳ Liefert false, falls Actors.Values.Sum(m=>m.Sales+m.Refusals…
        if(Pending is not {} p)return true;  // ↳ Liefert true, falls Pending is not {} p
        return p.Valid(s.Farm.Day,Serial)&&p.Outcome==ConversationEnd.Pending&&p.Id==Serial&&!ids.Contains(p.Id)&&  // ↳ Liefert p.Valid(s.Farm.Day,Serial)&&p.Outcome=…
            s.People[p.Seller].Dispatch?.Count==p.Count&&s.People[p.Seller].Jobs.Count(x=>p.Matches(p.Seller,x))==1;  // ↳ Verknüpft die Teilausdrücke mit ==
    }  // ↳ Ende von Valid
}  // ↳ Ende von IntelligenceBook

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    BloomHub? brain;  // ↳ Legt brain vom Typ BloomHub? an
    public BloomHub Brain=>brain??=new(this);  // ↳ Brain liefert brain??=new(this)
    public ModulePolicy Policy(string module)=>S.Intelligence?.Policies.GetValueOrDefault(module)??new();  // ↳ Policy liefert S.Intelligence?… oder ersatzweise new()
    public Result ConfigureMind(string module,ModulePolicy policy){  // ↳ Definiert ConfigureMind mit Rückgabetyp Result
        if(!BloomDirectory.Key(module)||!BloomDirectory.Modules.ContainsKey(module)||policy==null||!policy.ValidFor(module))  // ↳ Meldet die Ablehnung „Ungültige KI-Einstellung.“, falls !BloomDirectory.Key(module…
            return No("Ungültige KI-Einstellung.");  // ↳ Meldet die Ablehnung „Ungültige KI-Einstellung.“
        if(Policy(module)==policy)return Yes("Einstellung unverändert.");  // ↳ Meldet den Erfolg „Einstellung unverändert.“, falls Policy(module)==policy
        var book=S.Intelligence??=new();  // ↳ Initialisiert book mit S.Intelligence??=new()
        if(module=="memory"&&book.Contracts==null&&Contracts.Any(d=>d.Pickups!=null))book.Contracts=EarlierPickups();  // ↳ Auch vorübergehend nachrangige Verträge bei der Lesesperre schützen.
        if(policy==new ModulePolicy())book.Policies.Remove(module);else book.Policies[module]=policy;  // ↳ Entfernt module aus book.Policies, falls policy==new ModulePolicy()
        book.SettingsRevision=book.SettingsRevision==int.MaxValue?1:book.SettingsRevision+1;  // ↳ Setzt book.SettingsRevision auf je nach book.SettingsRevision=… entweder 1 oder book.SettingsRevi…
        Revision++;  // ↳ Erhöht Revision um eins
        brain?.ClearAdvice();  // ↳ Setzt ConfigureMind fort
        return Yes($"{BloomDirectory.Modules[module].Name} · Einstellung für diesen Hof gespeichert.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von ConfigureMind
    static void AddPickup(List<ContractMemory> notes,SupplyDeal d,DealPickup slip,decimal bonus){  // ↳ Die bereits gebuchten Werte unverändert übernehmen.
        var entry=new ContractMemory(d.Buyer,d.K,d.Signed,slip.Day,d.Grade,slip.Units,slip.Paid,slip.Fee,bonus,d.LimitedDays?.Contains(slip.Day)==true){Quantity=d.Rate?.Quantity};  // ↳ Tatsächliche Menge aus der ursprünglichen Vereinbarung.
        int index=notes.FindIndex(n=>n.Buyer==entry.Buyer&&n.K==entry.K&&n.Result==entry.Result);  // ↳ Nur identische Ereignisarten desselben Abnehmers zusammenfassen.
        if(index>=0){entry=entry with{Times=notes[index].Times+1};notes.RemoveAt(index);}  // ↳ Der neue Einzelbeleg ersetzt den vergangenen.
        notes.Insert(0,entry);  // ↳ Bei gleicher Relevanz gewinnt der jüngste Termin.
    }  // ↳ Die Liste enthält weder Lagerplätze noch fremde Erinnerungen.
    List<ContractMemory> EarlierPickups(){  // ↳ Für alte Höfe nur die geprüften Einzelbelege des laufenden Vertrags auswerten.
        List<ContractMemory> notes=[];  // ↳ Aus allgemeinen Tageseinnahmen lässt sich kein Betrieb ableiten.
        if(Policy("memory").CanRead){  // ↳ Bei gesperrtem Gedächtnis auch weitere Verträge auslassen.
            var saved=Contracts.Where(d=>d.Pickups!=null).SelectMany(d=>d.Pickups!.Select(slip=>(Deal:d,Slip:slip)));  // ↳ Jede frühere Abholung gehört zu genau einem laufenden Vertrag.
            foreach(var entry in saved.OrderBy(x=>x.Slip.Day))AddPickup(notes,entry.Deal,entry.Slip,0);  // ↳ Älteste zuerst einfügen, damit der jüngste Termin oben steht.
        }  // ↳ Keine Einzelbelege abgeschlossener Altverträge erfinden.
        return notes;  // ↳ Eine reine Auskunft verändert keinen Spielstand.
    }  // ↳ Eine bereits gelöschte Liste wird niemals erneut eingelesen.
    void RememberPickup(SupplyDeal d,DealPickup pickup){  // ↳ Genau einmal pro geschlossenem Abholtermin.
        var notes=(S.Intelligence??=new()).Contracts??=EarlierPickups();  // ↳ Auch bei abgeschaltetem Gedächtnis spätere Rückübernahme dieser Belege verhindern.
        if(Policy("memory").CanRead)AddPickup(notes,d,pickup,d.Done==d.Schedule.Count?d.Bonus:0);  // ↳ Ein Bonus fällt nur bei vollständig eingehaltenem Vertrag an.
    }  // ↳ Weder Geld noch Ware werden hier verändert.
    public IReadOnlyList<ContractMemory> RecallContracts(string buyer,string search=""){  // ↳ Der Aufruf bleibt auf einen Betrieb dieses Hofs begrenzt.
        if(!Policy("memory").CanRead||!DealIntact)return [];  // ↳ Bei fehlender Lesefreigabe und unsicherem Altbeleg keine Auskunft geben.
        var notes=(S.Intelligence?.Contracts??EarlierPickups()).Where(n=>n.Buyer==buyer);  // ↳ Fremde Einträge vor der Suche entfernen.
        if(string.IsNullOrWhiteSpace(search))return notes.ToArray();  // ↳ Ohne Suchwort die zeitliche Reihenfolge beibehalten.
        var query=MemoryWords.Prepare(search);if(query.Length==0)return [];  // ↳ Fragen ohne erkennbaren Gegenstand ergeben keine Treffer.
        return notes.Select(n=>(Entry:n,Rank:n.Match(query))).Where(x=>x.Rank>=0).OrderBy(x=>x.Rank).ThenByDescending(x=>x.Entry.Day).Select(x=>x.Entry).ToArray();  // ↳ Exakte Ware vor verwandten Begriffen und Schreibfehlern anzeigen.
    }  // ↳ Die Ansicht erhält eine eigene unveränderliche Auswahl.
    public Result ForgetContracts(string buyer){  // ↳ Das Vergessen bezieht sich nur auf den ausgewählten Betrieb.
        if(RecallContracts(buyer).Count==0)return No("Keine Erinnerung für diesen Betrieb.");  // ↳ Ausgeschaltete Bereiche oder unbekannte Betriebe schützen.
        var notes=(S.Intelligence??=new()).Contracts??=EarlierPickups();  // ↳ Auch Übernahmen aus älteren Höfen selektiv vergessen.
        notes.RemoveAll(n=>n.Buyer==buyer);Revision++;  // ↳ Eine leere Liste unterbindet das Wiedererscheinen alter Abholbelege.
        return Yes("Erinnerungen gelöscht. Liefervertrag und Belege bleiben erhalten.");  // ↳ Der Vertrag und die Buchführung bleiben unverändert.
    }  // ↳ Kein Rückgriff auf Gesprächsdaten einzelner Haushalte.
    public IReadOnlyList<Exchange> RecallTalks(int actor,string search=""){  // ↳ Nur selbst einsehbare Belege des gewählten Haushalts lesen.
        if(Experience(actor) is not {} memory)return [];  // ↳ Das Leserecht gilt auch für alte Gesprächsbelege.
        if(string.IsNullOrWhiteSpace(search))return memory.Recent.ToArray();  // ↳ Ohne Suche den vertrauten Verlauf zeigen.
        var query=MemoryWords.Prepare(search);if(query.Length==0)return [];  // ↳ Nur nach erkennbaren Begriffen suchen.
        return memory.Receipts().Where(e=>{  // ↳ Die jüngsten Treffer zuerst einschließlich verdrängter Ausgänge.
            string words=e.Outcome switch{  // ↳ Eine Absage liefert weder Ware noch Erlös.
                ConversationEnd.Delivered=>"bezahlt verkauft geliefert übergeben Erlös Einnahmen Zahlung",  // ↳ Nur tatsächliche Übergaben.
                ConversationEnd.Declined=>"abgelehnt abgelehnte abgelehnten Absage abgesagt ohnezahlung",  // ↳ Vom Spieler ausgeschlagenes Gebot.
                _=>"abgebrochen Abbruch unterbrochen ohnezahlung"};  // ↳ Ein begonnener Weg ohne Bezahlung.
            string item=DiscoverySearch.Normalize(Content.Goods[e.Item].Name);  // ↳ Den sichtbaren Warennamen verwenden.
            return DiscoverySearch.Rank(item,item+" "+DiscoverySearch.Normalize(words),query)>=0;  // ↳ Alle relevanten Begriffe müssen passen.
        }).ToArray();  // ↳ Die Rückgabe enthält keine veränderbare Hofliste.
    }  // ↳ Ältere Belege fließen nicht in das Verhandlungsmodell ein.
    public ActorMemory? Experience(int actor)=>Policy("memory").CanRead?S.Intelligence?.Actors.GetValueOrDefault(actor):null;  // ↳ Experience liefert je nach Policy("memory").CanRead entweder S.Intelligence?… oder null
    public Result ForgetTalks(int actor){  // ↳ Definiert ForgetTalks mit Rückgabetyp Result
        if(S.Intelligence?.Actors.Remove(actor)!=true)return No("Keine Erinnerung für diese Person.");  // ↳ Meldet die Ablehnung „Keine Erinnerung für diese Person.“, falls S.Intelligence?.Actors.Remove(actor)!…
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes("Gespräche dieses Haushalts vergessen. Verkäufe und Belege bleiben erhalten.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von ForgetTalks
    internal void RememberDeal(Intention intent,OptionNote option,bool declined){  // ↳ Definiert die Aktion RememberDeal
        var journal=S.Intelligence??=new();  // ↳ Initialisiert journal mit S.Intelligence??=new()
        var note=new Exchange(++journal.Serial,intent.Actor,intent.Helper?1:0,intent.Site,intent.Item,intent.Grade,intent.Count,  // ↳ Initialisiert note mit ein neues Objekt vom Typ Exchange
            F.Day,intent.Ask,option.Unit,option.Id,declined?ConversationEnd.Declined:ConversationEnd.Pending);  // ↳ Übergibt F.Day
        if(declined)RecordOutcome(note);  // ↳ Ruft RecordOutcome mit note auf, falls declined
        else{  // ↳ Führt den Alternativzweig aus
            journal.Pending=note;  // ↳ Setzt journal.Pending auf note
            Brain.Publish(new(Pulse.Accepted,note.Actor,note.Site,F.Day,note.Id));  // ↳ Ruft Brain.Publish auf
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von RememberDeal
    void ResolveTalk(Agent seller,TaskOrder order,bool complete){  // ↳ Definiert die Aktion ResolveTalk
        if(S.Intelligence?.Pending is not {} pending||!pending.Matches(seller.Id,order))return;  // ↳ Beendet den Aufruf, falls S.Intelligence?.Pending is not {}…
        S.Intelligence.Pending=null;  // ↳ Setzt S.Intelligence.Pending auf null
        if(complete){  // ↳ Erst die tatsächliche Übergabe zählt, auch nach einem zwischenzeitlichen Rechtewechsel.
            var prior=NegotiatedVolume();  // ↳ Ein neuer Tag setzt nur den Tagesbetrag zurück.
            S.Intelligence.Volume=new(F.Day,prior.Today+pending.Total,prior.Week+pending.Total);  // ↳ Die Zahlung ein einziges Mal aus dem gebundenen Auftrag lesen.
        }  // ↳ Ein Abbruch verbraucht keinen Spielraum.
        RecordOutcome(pending with{Day=F.Day,Outcome=complete?ConversationEnd.Delivered:ConversationEnd.Cancelled});  // ↳ Ruft RecordOutcome auf
    }  // ↳ Ende von ResolveTalk
    void RecordOutcome(Exchange note){  // ↳ Definiert die Aktion RecordOutcome
        var book=S.Intelligence!;  // ↳ Initialisiert book mit S.Intelligence!
        if(Policy("memory").CanRead){  // ↳ Führt den Zweig aus, wenn Policy("memory").CanRead
            if(!book.Actors.TryGetValue(note.Actor,out var m))book.Actors[note.Actor]=m=new();  // ↳ Setzt book.Actors[note.Actor] auf m=new(), falls !book.Actors.TryGetValue(note.Actor,out…
            m.Remember(note);  // ↳ Ruft m.Remember mit note auf
        }  // ↳ Ende von Bedingung Policy("memory").CanRead
        var kind=note.Outcome switch{ConversationEnd.Delivered=>Pulse.Delivered,ConversationEnd.Declined=>Pulse.Declined,_=>Pulse.Cancelled};  // ↳ Initialisiert kind mit den passenden Fall für note.Outcome
        Brain.Publish(new(kind,note.Actor,note.Site,F.Day,note.Id));  // ↳ Ruft Brain.Publish auf
    }  // ↳ Ende von RecordOutcome
    void NewDayInMind(){  // ↳ Definiert die Aktion NewDayInMind
        if(S.Intelligence==null)return;  // ↳ Beendet den Aufruf, falls S.Intelligence==null
        S.Intelligence.Village=null;S.Intelligence.Demand=null;scenic.Clear();  // ↳ Setzt S.Intelligence.Village auf null
        // Arrivals first, so that the decisions of the new day already know them.
        NeighbourDawn();  // ↳ Ruft NeighbourDawn auf
        Brain.Dawn();  // ↳ Ruft Brain.Dawn auf
        Brain.Publish(new(Pulse.NewDay,0,0,F.Day,-(long)F.Day));  // ↳ Ruft Brain.Publish auf
    }  // ↳ Ende von NewDayInMind
}  // ↳ Ende von Valley
