using System.Globalization;  // ↳ Zahlen der Tabelle und Kilogramm in deutscher Schreibweise.
using System.Text.Json.Serialization;  // ↳ Einträge im Festbuch der Hofchronik.
using Bloom;  // ↳ Katalog, Waren und Ergebnisse stammen aus dem gemeinsamen Kern.
using static Bloom.Result;  // ↳ Zusagen und Ablehnungen wie bei allen übrigen Hofarbeiten.
namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// BP-088.06 · Mitmachen beim Jahreszeitenfest. An jedem der vier Jahreszeitenfeste ruft ein Haushalt eine kleine Aufgabe
// aus: einen Kranz für den Maibaum binden, Obst für die Festtafel bringen, einen Kürbis wiegen lassen oder Rübenlichter
// schnitzen. Die Hofperson geht dafür zum Festplatz vor dem Fachmarkt und arbeitet dort einige Spielminuten mit Ware
// aus dem Hoflager. Das bringt Freundschaft mit allen vier Haushalten und einen Eintrag in der Hofchronik, aber kein
// Geld. Die Aufgaben stehen in Festbeitraege.psv. Im Spielstand steht nur, was geschehen ist (Chronicle.Joined), ein
// Fest ohne Teilnahme hinterlässt nichts. Dasselbe Fest zählt nach dem Laden nicht doppelt, und die Arbeit muss in die
// Festzeit passen. Das Gewicht eines Kürbisses und die drei Kürbisse des Dorfs folgen fest aus Weltzahl, Charge und Tag.

// Eine Aufgabe aus der Tabelle. Class ist eine Schauklasse oder leer, dann gelten die Waren in Wares.
public sealed record FestTask(string Feast,string Key,string Name,string Kind,string Class,string[] Wares,int Count,int Minutes,int Friendship,int Person,string Call,string Thanks)  // ↳ Feste Angaben einer Festaufgabe.
{  // ↳ Beginn von FestTask
    public bool Weighs=>Kind==FestTasks.Scale;  // ↳ Beim Kürbiswiegen zählt das Gewicht des einen Stücks.
    public bool Takes(string item)=>Class!=""?ShowBook.ClassOf(item)?.Key==Class:Wares.Contains(item);  // ↳ Passt die Ware zur Aufgabe?
    public int Share=>Friendship/2;  // ↳ Punkte für jeden der drei übrigen Haushalte.
    // Was die Aufgabe braucht, etwa „3 Stück Kräuter und Blüten“, „1 × Kürbis“ oder „3 Stück Rote Bete, Kohlrabi, Sellerie oder Pastinake“.
    public string Need=>Class!=""?$"{Count} Stück {ShowBook.Class(Class)!.Name}":Wares.Length==1?$"{Count} × {Valley.Content.Goods[Wares[0]].Name}":  // ↳ Klasse oder einzelne Ware.
        $"{Count} Stück {string.Join(", ",Wares[..^1].Select(k=>Valley.Content.Goods[k].Name))} oder {Valley.Content.Goods[Wares[^1]].Name}";  // ↳ Mehrere Waren mit „oder“ vor der letzten.
}  // ↳ Ende von FestTask

// Ein Eintrag im Festbuch der Hofchronik: Tag, Aufgabe, Güte des schwächsten Stücks, gegebene Ware und beim Kürbiswiegen das Gewicht in Gramm.
public sealed record FestJoin([property:JsonRequired] int Day,[property:JsonRequired] string Task,[property:JsonRequired] int Grade,  // ↳ Tag, Aufgabe und Güte.
    [property:JsonRequired] Dictionary<string,int> Wares,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] int Grams=0);  // ↳ Ware je Schlüssel, Gewicht nur beim Kürbiswiegen.

// Vorschau des Mitmachens mit Auftrag, Aufgabe, gewählter Ware, Güte, Punkten und Sperrgrund. Dieselbe Rechnung gilt bei Planung und Fenster.
public sealed record FestQuote(TaskOrder Order,FestTask? Task,ValleyEventDate? Feast,IReadOnlyList<(Lot Lot,int N)> Pick,int Grade,int Gain,string Problem)  // ↳ Unveränderliche Vorschau.
{  // ↳ Beginn von FestQuote
    public bool Ok=>Problem=="";  // ↳ Ohne Hinderungsgrund kann der Gang vorgemerkt werden.
}  // ↳ Ende von FestQuote

public static class FestTasks  // ↳ Tabelle und feste Werte der Festaufgaben.
{  // ↳ Beginn von FestTasks
    public const string Tool="mitmachen";  // ↳ Arbeit am Festplatz, zugleich Name des Fensters und des Hilfethemas.
    public const string Gift="gabe",Scale="waage";  // ↳ Die beiden Arten von Aufgaben.
    public const int GradeBonus=5;  // ↳ Punkte je Gütestufe des schwächsten Stücks für den ausrufenden Haushalt.
    public const int Lightest=4000,Heaviest=12000;  // ↳ Grenzen eines Kürbisses auf der Waage in Gramm.
    static IReadOnlyList<FestTask>? all;  // ↳ Einmal gelesen, danach unverändert.
    public static IReadOnlyList<FestTask> All=>all??=Read();  // ↳ Schauklassen und Waren stehen dann sicher bereit.
    public static FestTask? Of(string feast)=>All.FirstOrDefault(t=>t.Feast==feast);  // ↳ Aufgabe eines Fests oder null.
    public static FestTask? Find(string key)=>All.FirstOrDefault(t=>t.Key==key);  // ↳ Aufgabe zum Schlüssel oder null.
    public static FestTask ForSeason(int season)=>Of(Valley.EventCatalog[season].Key)!;  // ↳ Aufgabe des Fests einer Jahreszeit, die Tabelle hat für jedes eine.
    public static bool Job(string tool)=>tool==Tool;  // ↳ Nur das Mitmachen ist eine Arbeit am Festplatz.

    // Liest Festbeitraege.psv aus der Programmdatei und prüft jede Zeile. Ein Fehler hält das Spiel beim Start an.
    static List<FestTask> Read(){  // ↳ Tabelle in der Folge der Datei.
        using var stream=typeof(FestTask).Assembly.GetManifestResourceStream("Festbeitraege.psv")!;  // ↳ Eingebettete Tabelle.
        using var file=new StreamReader(stream);  // ↳ Zeilenweise lesen.
        var list=new List<FestTask>();  // ↳ Gelesene Aufgaben.
        while(file.ReadLine() is {} raw){  // ↳ Jede Zeile der Tabelle.
            var line=raw.Trim();if(line.Length==0||line[0]=='#')continue;  // ↳ Leerzeilen und Erläuterungen überspringen.
            var a=line.Split('|');  // ↳ Felder der Zeile.
            if(a.Length!=11||a.Any(string.IsNullOrWhiteSpace))throw new InvalidDataException("Festbeiträge · unvollständige Zeile "+a[0]);  // ↳ Alle Felder gefüllt.
            string cls=ShowBook.Class(a[4])!=null?a[4]:"";string[] wares=cls!=""?[]:a[4].Split(' ',StringSplitOptions.RemoveEmptyEntries);  // ↳ Schauklasse oder Warenliste.
            static bool Number(string s,int min,int max,out int n)=>int.TryParse(s,NumberStyles.None,CultureInfo.InvariantCulture,out n)&&n>=min&&n<=max;  // ↳ Ganze Zahl in Grenzen.
            if(Valley.EventSpec(a[0]) is not {Fixed:true}||a[3] is not (Gift or Scale)||!Number(a[5],1,6,out int count)||!Number(a[6],10,60,out int minutes)||  // ↳ Bekanntes Fest, Art, Stück und Minuten.
               !Number(a[7],2,40,out int friendship)||!Number(a[8],2,5,out int person)||list.Any(t=>t.Feast==a[0]||t.Key==a[1])||a[1]==Tool||  // ↳ Punkte, Haushalt, je Fest eine Aufgabe, eindeutiger Schlüssel.
               wares.Any(k=>!Valley.Produce(k))||wares.Distinct().Count()!=wares.Length||  // ↳ Nur Hoferzeugnisse, jede Ware einmal.
               a[3]==Scale&&(cls!=""||wares.Length!=1||count!=1)||a[1].Length>24||a[2].Length>24||  // ↳ Gewogen wird genau ein Stück einer Ware, kurze Namen für Listen und Kopfzeilen.
               a.Skip(9).Any(t=>t.Length>140||t.Contains('·')||t.Contains('|')))  // ↳ Texte ohne Trennzeichen der Meldungen.
                throw new InvalidDataException("Festbeiträge · ungültige Angaben bei "+a[1]);  // ↳ Nennt die Aufgabe.
            list.Add(new(a[0],a[1],a[2],a[3],cls,wares,count,minutes,friendship,person,a[9],a[10]));  // ↳ Übernimmt die Aufgabe.
        }  // ↳ Ende der Zeilen
        if(Valley.EventCatalog.Where(s=>s.Fixed).Any(s=>list.All(t=>t.Feast!=s.Key)))throw new InvalidDataException("Festbeiträge · ein Jahreszeitenfest ohne Aufgabe");  // ↳ Jedes Fest hat seine Aufgabe.
        return list;  // ↳ Geprüfte Tabelle.
    }  // ↳ Ende von Read

    // Prüft das Festbuch beim Laden und Speichern. Jeder Eintrag folgt aus dem Mitmachen: ein Schautag mit Dorfleben, die
    // Aufgabe seiner Jahreszeit, je Tag höchstens ein Eintrag, genau die verlangte Menge passender Ware und beim Kürbiswiegen
    // ein Gewicht in den Grenzen der Waage. Ein leeres Festbuch steht nicht im Spielstand.
    internal static bool Valid(State s,Chronicle c){  // ↳ Aufruf aus Chronicle.Valid.
        if(c.Joined is not {} list)return true;  // ↳ Ohne Teilnahme nichts zu prüfen.
        if(list.Count==0||s.VillageEdition!=2)return false;  // ↳ Feste gibt es nur mit dem neuen Dorfplatz.
        int length=Math.Max(1,s.Farm.Options.Length),previous=0;  // ↳ Tage je Jahreszeit und letzter Festtag.
        foreach(var j in list){  // ↳ Jeder Eintrag in der Folge der Tage.
            if(j==null||j.Day<=previous||j.Day<c.Since||j.Day>s.Farm.Day||!ShowBook.Held(j.Day,length)||j.Wares==null||j.Wares.Count==0)return false;  // ↳ Aufsteigende Schautage im Zeitraum der Chronik.
            var task=ForSeason(ShowBook.Season(j.Day,length));  // ↳ Aufgabe des Fests an diesem Tag.
            if(j.Task!=task.Key||j.Grade is <0 or >2||j.Wares.Any(w=>w.Key==null||w.Value<1||!task.Takes(w.Key))||j.Wares.Values.Sum()!=task.Count)return false;  // ↳ Passende Ware in der verlangten Menge.
            if(task.Weighs?j.Grams is <Lightest or >Heaviest:j.Grams!=0)return false;  // ↳ Gewicht nur beim Kürbiswiegen.
            previous=j.Day;  // ↳ Nächster Eintrag kommt später.
        }  // ↳ Ende von Schleife über list
        return true;  // ↳ Das Festbuch ist stimmig.
    }  // ↳ Ende von Valid
}  // ↳ Ende von FestTasks

public sealed partial class Valley  // ↳ Mitmachen beim Fest als Teil des Tals.
{  // ↳ Beginn von Valley
    const int FestChannel=0x4D49544D;  // ↳ Eigener Kanal „MITM“ für Kürbisgewichte, unabhängig von allen anderen Würfen.
    static readonly CultureInfo Scales=CultureInfo.GetCultureInfo("de-DE");  // ↳ Kilogramm mit Komma wie in Kasse und Messwerten.

    // Fest des Tages mit seiner Aufgabe, null ohne Jahreszeitenfest.
    public (ValleyEventDate Feast,FestTask Task)? FestToday=>EventToday is {Spec.Fixed:true} e?(e,FestTasks.Of(e.Key)!):null;  // ↳ Nur am Schautag mit Dorfleben.
    // Nächstes Fest ab morgen mit seiner Aufgabe, für Fenster und Dorfkalender.
    public (ValleyEventDate Feast,FestTask Task)? FestNext=>NextFestival(F.Day+1) is {} e?(e,FestTasks.Of(e.Key)!):null;  // ↳ Höchstens eine Jahreszeit voraus.
    // Alle Einträge des Festbuchs in der Folge der Tage, leer ohne Teilnahme.
    public IReadOnlyList<FestJoin> FestJoined=>S.Chronicle?.Joined??(IReadOnlyList<FestJoin>)Array.Empty<FestJoin>();  // ↳ Liest nur, legt keine Chronik an.
    public FestJoin? FestJoinOn(int day)=>S.Chronicle?.Joined?.Find(j=>j.Day==day);  // ↳ Eintrag eines Festtags oder null.
    // Setzt den heutigen Namen des ausrufenden Haushalts für {wer} ein.
    public string FestText(FestTask t,string text)=>text.Replace("{wer}",t.Person<S.People.Count?Who(t.Person):"Das Dorf",StringComparison.Ordinal);  // ↳ Name nach einer Umbenennung.
    // Auftrag am Festplatz: die Tür des Fachmarkts, an der die Haushalte feiern. Die Aufgabe steht in K, die Stückzahl in Units.
    TaskOrder FestOrder(ValleyEventDate e,FestTask t)=>new(FestTasks.Tool,EventSite(e).Door,EventSite(e).Id,t.Key,0,t.Count);  // ↳ Dieselbe Form bei Planung, Spielstand und Ankunft.
    // Dauer der Arbeit am Festplatz in Sekunden bei 1×, aus den Minuten der Aufgabe.
    static double FestLength(TaskOrder j)=>(FestTasks.Find(j.K)?.Minutes??1)/ClockRate;  // ↳ Aufruf aus Length.

    // Ware aus dem Hoflager für eine Aufgabe: zuerst die beste Güte, bei gleicher Güte die kürzeste Frist, dann die ältere
    // Charge. Dieselben Sperren wie bei einem Geschenk. Höchstens count Stück.
    public IReadOnlyList<(Lot Lot,int N)> FestPick(FestTask t,int count){  // ↳ Vorschau und Buchung nutzen dieselbe Wahl.
        var list=new List<(Lot,int)>();if(count<1)return list;  // ↳ Ohne Menge keine Wahl.
        var taken=new Dictionary<(string,int),int>();  // ↳ Schon gewählte Stück je Ware und Güte.
        foreach(var lot in S.Lots.Where(l=>t.Takes(l.K)&&GiftLotBlock(l)=="").OrderByDescending(l=>l.Q).ThenBy(l=>l.Until).ThenBy(l=>l.Id)){  // ↳ Freie Chargen in fester Folge.
            int store=F.Bag[lot.K][lot.Q]+F.House[lot.K][lot.Q]-taken.GetValueOrDefault((lot.K,lot.Q));  // ↳ Was Korb und Haus dieser Güte noch tragen.
            int n=Math.Min(count,Math.Min(Uncommitted(lot),store));  // ↳ Höchstens das Freie der Charge.
            if(n<1)continue;  // ↳ Nichts mehr frei.
            list.Add((lot,n));taken[(lot.K,lot.Q)]=taken.GetValueOrDefault((lot.K,lot.Q))+n;count-=n;  // ↳ Merkt die Wahl.
            if(count==0)break;  // ↳ Genug gewählt.
        }  // ↳ Ende der Chargen
        return list;  // ↳ Höchstens count Stück.
    }  // ↳ Ende von FestPick
    // Freie Stück für eine Aufgabe im Hoflager, höchstens 99 für die Anzeige.
    public int FestFree(FestTask t)=>FestPick(t,99).Sum(p=>p.N);  // ↳ Liest nur.
    // Waren einer Gabe in Worten mit Güte, etwa „2 × Lavendel in Güte Premium und 1 × Schnittlauch in Güte A“.
    public static string FestWares(IEnumerable<(Lot Lot,int N)> pick)=>Listed(pick.GroupBy(p=>(p.Lot.K,p.Lot.Q))  // ↳ Je Ware und Güte eine Angabe.
        .Select(g=>$"{g.Sum(p=>p.N)} × {Content.Goods[g.Key.K].Name} in Güte {Content.Quality[g.Key.Q]}"));  // ↳ Menge, Name und Güte.
    // Aufzählung in Worten: „A“, „A und B“ oder „A, B und C“.
    static string Listed(IEnumerable<string> parts){var a=parts.ToArray();return a.Length<2?string.Concat(a):string.Join(", ",a[..^1])+" und "+a[^1];}  // ↳ „und“ nur vor dem letzten Teil.

    // Grund gegen das Mitmachen jetzt oder leer. Den Weg prüft erst der Befehl, denn er hängt am Standort der Figur.
    string FestBlock((ValleyEventDate Feast,FestTask Task)? today,IReadOnlyList<(Lot Lot,int N)> pick,TaskOrder order){  // ↳ Gemeinsame Prüfung für Vorschau, Fenster und Befehl.
        if(!VillageLife)return "Jahreszeitenfeste gibt es auf Höfen mit dem neuen Dorfplatz.";  // ↳ Ältere Ortsanlagen.
        if(today is not var (e,t))return FestNext is {} next?$"Heute ist kein Fest. Das nächste ist {next.Feast.Name} {EventDayText(next.Feast.Start)}.":"Heute ist kein Fest im Dorf.";  // ↳ Nennt das nächste Fest.
        if(FestJoinOn(F.Day)!=null)return $"Beim {e.Name} hast du heute schon mitgemacht.";  // ↳ Je Fest einmal, auch nach dem Laden.
        if(Player.Jobs.Any(j=>FestTasks.Job(j.Tool)))return "Die Hofperson ist schon auf dem Weg zum Fest.";  // ↳ Schon vorgemerkt.
        if(F.Minutes<e.Spec.Open)return $"Das Fest beginnt um {ClockText(e.Spec.Open)}.";  // ↳ Vor Beginn nicht.
        if(F.Minutes>=e.Spec.Close)return "Das Fest ist für heute vorbei.";  // ↳ Nach dem Ende nicht.
        int have=pick.Sum(p=>p.N);  // ↳ Was das Hoflager frei hat.
        if(have<t.Count)return have==0?$"Im Hoflager fehlt Ware für {t.Name}: {t.Need}.":$"Im Hoflager liegen nur {have} von {t.Count} Stück für {t.Name}.";  // ↳ Nennt den Mangel.
        if(Player.Jobs.Count!=0)return "Erst die laufende Arbeit abschließen.";  // ↳ Das Fest wird allein besucht.
        if(F.Minutes+Length(order)*ClockRate/.8+.2>e.Spec.Close)return $"Bis zum Ende des Fests um {ClockText(e.Spec.Close)} reicht die Zeit nicht mehr.";  // ↳ Die Arbeit passt in die Festzeit.
        return "";  // ↳ Kein Hinderungsgrund.
    }  // ↳ Ende von FestBlock
    // Tag in Worten für Sperrgründe: „morgen“ oder „an Tag 84“.
    string EventDayText(int day)=>day==F.Day+1?"morgen":$"an Tag {day}";  // ↳ Kurz und ohne Wochentag.

    // Prüft das Mitmachen ohne es vorzumerken.
    public FestQuote PreviewFest(){  // ↳ Vorschau für Fenster, Möglichkeiten und Proben.
        var today=FestToday;  // ↳ Fest und Aufgabe oder null.
        if(today is not var (e,t))return new(new(FestTasks.Tool,default),null,null,[],0,0,FestBlock(null,[],new(FestTasks.Tool,default)));  // ↳ Ohne Fest nur der Grund.
        var order=FestOrder(e,t);var pick=FestPick(t,t.Count);  // ↳ Auftrag und Ware von heute.
        int grade=pick.Count>0?pick.Min(p=>p.Lot.Q):0;  // ↳ Güte des schwächsten Stücks.
        return new(order,t,e,pick,grade,t.Friendship+FestTasks.GradeBonus*grade,FestBlock(today,pick,order));  // ↳ Vorschau mit Punkten für den ausrufenden Haushalt.
    }  // ↳ Ende von PreviewFest

    // Merkt das Mitmachen vor. Die Figur geht zum Festplatz, die Ware verlässt den Hof erst dort.
    public Result JoinFest(){  // ↳ Planungsbefehl für Fenster, Möglichkeiten und Proben.
        var quote=PreviewFest();  // ↳ Dieselbe Prüfung wie in der Vorschau.
        if(!quote.Ok)return No(quote.Problem);  // ↳ Grund unverändert nennen.
        double walk=FishingWalk(quote.Order);  // ↳ Weg von der Figur zum Festplatz in Spielminuten.
        if(walk<0)return No("Kein Weg zum Festplatz.");  // ↳ Die Tür am Festplatz muss erreichbar sein.
        int close=quote.Feast!.Spec.Close;  // ↳ Ende des Fests in Spielminuten.
        if(F.Minutes+walk+Length(quote.Order)*ClockRate/.8+.2>close)return No($"Mit dem Weg zum Festplatz reicht die Zeit bis {ClockText(close)} nicht mehr.");  // ↳ Weg und Arbeit in der Festzeit.
        Player.Jobs.Add(quote.Order);Revision++;  // ↳ Die Figur geht los.
        return Yes($"{quote.Task!.Name} vorgemerkt   ·   {quote.Task.Minutes} Minuten am Festplatz   ·   {quote.Task.Need}");  // ↳ Was die Teilnahme kostet.
    }  // ↳ Ende von JoinFest

    // Prüft einen gespeicherten oder laufenden Auftrag: heutiges Fest, genau die vorgemerkte Form und noch kein Eintrag.
    internal bool ValidFestWork(TaskOrder j)=>FestTasks.Job(j.Tool)&&FestToday is var (e,t)&&j==FestOrder(e,t)&&FestJoinOn(F.Day)==null;  // ↳ Ware und Uhrzeit prüft erst die Ankunft.

    // Führt die Aufgabe am Festplatz aus. Nur die Spielfigur macht mit. Die Ware verlässt den Bestand wie ein Geschenk.
    internal Result DoFest(Agent actor,TaskOrder j){  // ↳ Aufruf aus Complete.
        if(actor!=Player||Player.At!=j.Goal||!ValidFestWork(j))return No("Das Mitmachen beim Fest ist nicht mehr möglich.");  // ↳ Nur die Spielfigur am Festplatz.
        var (e,t)=FestToday!.Value;  // ↳ Fest und Aufgabe.
        if(F.Minutes>e.Spec.Close)return No("Das Fest ist schon vorbei.");  // ↳ Die Arbeit endet in der Festzeit.
        var pick=FestPick(t,t.Count);  // ↳ Dieselbe Wahl wie in der Vorschau, mit dem Bestand von jetzt.
        if(pick.Sum(p=>p.N)<t.Count)return No($"Im Hoflager fehlt Ware für {t.Name}: {t.Need}.");  // ↳ Ohne Buchung abbrechen.
        int grade=pick.Min(p=>p.Lot.Q),grams=t.Weighs?PumpkinGrams(pick[0].Lot):0;  // ↳ Güte des schwächsten Stücks, Gewicht vor dem Verbrauch der Charge.
        string wares=FestWares(pick);var given=new Dictionary<string,int>();  // ↳ Waren in Worten und je Schlüssel.
        foreach(var (lot,n) in pick){  // ↳ Je gewählte Charge.
            given[lot.K]=given.GetValueOrDefault(lot.K)+n;  // ↳ Für das Festbuch.
            for(int i=0;i<n;i++){  // ↳ Stück für Stück wie ein Geschenk.
                var live=FindLot(lot.Id)!;  // ↳ Die Charge im heutigen Stand.
                int bag=Math.Min(F.Bag[live.K][live.Q],1);  // ↳ Zuerst aus dem Korb, sonst aus dem Hoflager.
                F.Bag[live.K][live.Q]-=bag;F.House[live.K][live.Q]-=1-bag;  // ↳ Ein Stück verlässt den Bestand.
                ShowCost(live);  // ↳ Einkaufswert in den Eigenverbrauch wie bei Geschenk und Dorfschau.
                Consume([live.Id]);  // ↳ Die Charge wird um ein Stück kleiner.
            }  // ↳ Ende der Stücke
        }  // ↳ Ende der Chargen
        var entry=new FestJoin(F.Day,t.Key,grade,given,grams);(Annals.Joined??=[]).Add(entry);  // ↳ Eintrag im Festbuch der Hofchronik, legt sie wenn nötig an.
        int gain=t.Friendship+FestTasks.GradeBonus*grade;bool letter=false;  // ↳ Punkte für den ausrufenden Haushalt.
        for(int id=2;id<=5&&id<S.People.Count;id++){  // ↳ Alle vier Haushalte feiern mit.
            var f=Befriend(id);int before=f.Reached;  // ↳ Freundschaft anlegen oder fortsetzen.
            Gain(f,id==t.Person?gain:t.Share);letter|=Rewards(f,before)!="";  // ↳ Punkte wie im Gespräch, neue Stufen schreiben einen Brief.
        }  // ↳ Ende der Haushalte
        if(F.Log.Events.Count<500)F.Log.Events.Add($"Fest · {t.Name} am {e.Name} mit {wares}");  // ↳ Vermerk im Tagesbuch.
        Revision++;  // ↳ Fenster, Lager und Chronik lesen den neuen Stand.
        string weight=t.Weighs?$"   ·   {Kilograms(grams)}   ·   Platz {FestPlace(entry)} von 4":"";  // ↳ Ergebnis der Waage.
        return Yes($"{t.Name}   ·   {wares}{weight}   ·   +{gain} Freundschaft mit {Who(t.Person)}, +{t.Share} mit den anderen"+(letter?"   ·   Brief in der Hofpost":""));  // ↳ Rückmeldung ohne Geld.
    }  // ↳ Ende von DoFest

    // Gewicht eines Kürbisses auf der Waage: je Güte drei Kilogramm mehr, dazu bis zu zwei Kilogramm nach Weltzahl und Charge.
    int PumpkinGrams(Lot lot)=>FestTasks.Lightest+3000*lot.Q+(int)(Mix(Mix(S.Seed,FestChannel),lot.Id)%2001);  // ↳ 4 bis 12 kg, fest für jede Charge.
    // Die drei Kürbisse des Dorfs an einem Festtag, je 6 bis 11,5 kg nach Weltzahl und Tag.
    public IReadOnlyList<int> FestRivals(int day)=>[..Enumerable.Range(0,3).Select(i=>6000+(int)(Mix(Mix(S.Seed,FestChannel),unchecked(day*7+i+1))%5501))];  // ↳ Feste Gewichte ohne Spielstand.
    // Platz des eigenen Kürbisses unter den vier auf der Waage, bei gleichem Gewicht vor dem Dorf.
    public int FestPlace(FestJoin j)=>1+FestRivals(j.Day).Count(g=>g>j.Grams);  // ↳ 1 bis 4.
    // Gewicht in Kilogramm mit zwei Stellen, etwa „9,24 kg“.
    public static string Kilograms(int grams)=>(grams/1000m).ToString("0.00",Scales)+" kg";  // ↳ Deutsche Schreibweise.

    // Satz für die Ankündigung der Dorfschau in der Hofpost, „“ ohne Fest. Hinter dem Satz zum Fest (FestivalSentence).
    string FestCall(int day)=>EventOn(day) is {Spec.Fixed:true} fest?$" Zum Mitmachen: {FestTasks.Of(fest.Key)!.Name}.":"";  // ↳ Name der Aufgabe, das Fenster erklärt den Rest.

    // Zeilen der Hofchronik: je Teilnahme eine mit Aufgabe, Fest, Ware und Dank, beim Kürbiswiegen mit Gewicht und Platz.
    IEnumerable<ChronicleLine> FestLines(Func<int,int> year){  // ↳ Aufruf aus ChronicleLines.
        foreach(var j in FestJoined){  // ↳ In der Folge der Tage.
            var t=FestTasks.Find(j.Task)!;  // ↳ Aufgabe des Eintrags.
            yield return new(j.Day,year(j.Day),"Fest",$"{t.Name} am {EventSpec(t.Feast)!.Name}",FestLineText(j),0);  // ↳ Ohne Punkte des Ansehens.
        }  // ↳ Ende von Schleife über FestJoined
    }  // ↳ Ende von FestLines
    // Text einer Zeile im Festbuch, etwa „2 × Schnittlauch und 1 × Petersilie · schwächste Güte A · Dein Kranz hängt jetzt am Maibaum.“
    // Die Clientprobe misst damit auch die längsten möglichen Zeilen.
    public string FestLineText(FestJoin j){  // ↳ Gabe oder Waage mit dem Dank des Haushalts.
        var t=FestTasks.Find(j.Task)!;string wares=Listed(j.Wares.Select(w=>$"{w.Value} × {Content.Goods[w.Key].Name}"));  // ↳ Aufgabe und gegebene Ware.
        string result=t.Weighs?$"{wares} der Güte {Content.Quality[j.Grade]} · {Kilograms(j.Grams)} · Platz {FestPlace(j)} von 4":$"{wares} · schwächste Güte {Content.Quality[j.Grade]}";  // ↳ Waage oder Gabe.
        return $"{result} · {t.Thanks}";  // ↳ Ergebnis und Dank.
    }  // ↳ Ende von FestLineText
}  // ↳ Ende von Valley
