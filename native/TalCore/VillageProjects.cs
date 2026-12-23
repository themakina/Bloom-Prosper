using System.Globalization;  // ↳ Zahlen der Tabelle unabhängig von der Spracheinstellung lesen.
using System.Text.Json.Serialization;  // ↳ Steuert, welche Angaben der Spielstand schreibt.
using Bloom;  // ↳ Ergebnisse, Euro und Katalog des Kerns.
using static Bloom.Result;  // ↳ Kurzformen Yes und No für Rückmeldungen.
namespace Tal;  // ↳ Ordnet die Dorfprojekte dem Tal zu.

// BP-088.05 · Dorfprojekte mit Beitrag des Hofs. Auf Höfen mit dem neuen Dorfplatz (Dorfleben, Valley.NewFarm) sammelt
// der Dorfrat nacheinander für die Vorhaben aus Dorfprojekte.psv, vom ersten im Sommer des ersten Jahres bis zu den
// Gästezimmern im zweiten Jahr. Jedes Vorhaben braucht Geld und Körbe aus eigener Hofware, geordnet nach den
// Schauklassen der Dorfschau. Der Hof gibt in Teilen: Geld geht als Ausgabe mit Beleg auf das Konto „Dorfprojekte“,
// Ware verlässt das Hoflager über dieselbe Buchung wie ein Geschenk (Einkaufswert in den Eigenverbrauch, kein Erlös).
// Ist alles beisammen, baut das Dorf zwei Tage. Am Morgen der Einweihung dankt der Haushalt, der um Hilfe gebeten hat,
// mit Freundschaft, Gäste kommen zur Einweihung, Hofpost und Talbote berichten. Ein fertiges Vorhaben wirkt dauerhaft
// über ein vorhandenes System (Dorfkalender, Gäste im Tal, Umland, Freundschaft) und ändert nie selbst Preise oder
// Bestände. Die übrigen drei Haushalte merken sich Gaben und Einweihung im Gedächtnis der Menschen (BP-083.05), das
// wie bei jedem Anlass ab dem nächsten Morgen in festen Grenzen auf ihre Gebote wirkt. Der Spielstand erhält seinen
// Teil erst mit der ersten Gabe, ältere Spielstände laden unverändert.

// Ein Vorhaben im Katalog. Baskets nennt je Schauklasse die Stückzahl, Effect und Amount die dauerhafte Wirkung, Look
// das Bild im Dorf. Die Texte enthalten {wer} für den heutigen Namen des Haushalts Person. Row ist die Folge im Spiel.
public sealed record VillageProjectSpec(string Key,string Name,string Place,int Person,int Opens,decimal Money,  // ↳ Feste Angaben je Vorhaben.
    IReadOnlyList<(string Class,int Count)> Baskets,string Effect,int Amount,string Look,  // ↳ Körbe, Wirkung und Bild.
    string Call,string Work,string Opening,string Thanks,string Benefit,string Short,int Row)  // ↳ Texte für Aufruf, Bau, Einweihung, Dank und Wirkung, dazu die Wirkung in einer Zeile.
{  // ↳ Beginn von VillageProjectSpec
    public int Pieces=>Baskets.Sum(b=>b.Count);  // ↳ Stück Hofware insgesamt.
    public int Need(string cls)=>Baskets.FirstOrDefault(b=>b.Class==cls).Count;  // ↳ Stückzahl einer Schauklasse, 0 wenn sie nicht gefragt ist.
    public string Where=>Place switch{"square"=>"auf dem Dorfplatz","inn"=>"am Gasthof","cafe"=>"am Café",_=>"am Talbach"};  // ↳ Ort in Sätzen.
    public string Spot=>Place switch{"square"=>"Dorfplatz","inn"=>"Gasthof","cafe"=>"Café",_=>"Talbach"};  // ↳ Ort als Wort für Listen.
}  // ↳ Ende von VillageProjectSpec

// Stand eines Vorhabens für Fenster, Talbote und Proben. Phase: „wartet“ (noch nicht ausgerufen), „sammelt“, „baut“ oder
// „fertig“. Opens ist der Tag des Aufrufs, Complete der Tag der letzten Gabe und Ready der Tag der Einweihung (je 0, solange offen).
public sealed record VillageProjectState(VillageProjectSpec Spec,int Index,string Phase,int Opens,decimal Paid,  // ↳ Vorhaben, Folge und Phase.
    IReadOnlyDictionary<string,int> Given,int Complete,int Ready)  // ↳ Gegebene Stück je Klasse und Tage des Baus.
{  // ↳ Beginn von VillageProjectState
    public decimal MoneyLeft=>Spec.Money-Paid;  // ↳ Fehlender Geldbetrag.
    public int Left(string cls)=>Math.Max(0,Spec.Need(cls)-Given.GetValueOrDefault(cls));  // ↳ Fehlende Stück einer Klasse.
    public int PiecesLeft=>Spec.Baskets.Sum(b=>Left(b.Class));  // ↳ Fehlende Stück insgesamt.
}  // ↳ Ende von VillageProjectState

// Beiträge des Hofs zu einem Vorhaben. Ein Eintrag entsteht mit der ersten Gabe und bleibt nach der Einweihung als Beleg.
public sealed class VillageProject  // ↳ Speicherteil je Vorhaben.
{  // ↳ Beginn von VillageProject
    public string Key="";  // ↳ Schlüssel im Katalog.
    public decimal Paid;  // ↳ Gegebenes Geld in Euro.
    public Dictionary<string,int> Given=[];  // ↳ Gegebene Stück je Schauklasse in der Folge der ersten Gabe.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Complete;  // ↳ Tag der letzten Gabe, fehlt, solange gesammelt wird.
}  // ↳ Ende von VillageProject
// Alle Vorhaben eines Hofs in der Folge des Katalogs. Fehlt, bis der Hof zum ersten Mal etwas gibt.
public sealed class VillageProjectBook  // ↳ Speicherteil „Projects“.
{  // ↳ Beginn von VillageProjectBook
    public List<VillageProject> Items=[];  // ↳ Ein Eintrag je begonnenem Vorhaben, nur das letzte darf noch sammeln.
}  // ↳ Ende von VillageProjectBook

public sealed partial class Valley  // ↳ Ergänzt das Tal um die Dorfprojekte.
{  // ↳ Beginn von Valley
    public const int ProjectBuildDays=2,ProjectThanks=30,ProjectGuestDay=115;  // ↳ Bautage, Freundschaft zum Dank und Gästetag zur Einweihung.
    public const decimal ProjectStep=50;  // ↳ Kleine Geldgabe des Fensters in Euro, der Rest geht mit „Rest“. Preisschutz und Clientprobe nutzen denselben Wert.
    public const string ProjectAccount="Dorfprojekte";  // ↳ Konto der Geldgaben im Haushaltsbuch, laufender Aufwand.
    public const string ProjectCause="Einweihung";  // ↳ Anlass des Gästetags, kurz genug für das Haushaltsbuch.
    public const double HutGap=2;  // ↳ Abstand zweier Markthütten in Metern, Mitte zu Mitte. Das Dach ist 1,4 Meter breit.
    static readonly string[] ProjectEffects=["regenfest","markttag","fisch","haendler","feste","plaudern","gaeste"];  // ↳ Bekannte Wirkungen, je höchstens einmal im Katalog.
    static readonly string[] ProjectLooks=["huetten","kuebel","steg","traenke","lichter","terrasse","zimmer"];  // ↳ Bekannte Bilder im Dorf.
    static IReadOnlyList<VillageProjectSpec>? projectCatalog;  // ↳ Katalog nach dem ersten Lesen.
    // Erst beim ersten Zugriff gelesen und geprüft, damit die Reihenfolge der statischen Felder in den Teilen von Valley keine Rolle spielt.
    public static IReadOnlyList<VillageProjectSpec> ProjectCatalog=>projectCatalog??=ReadProjects();  // ↳ Schauklassen und Inhalte stehen dann sicher bereit.
    public static VillageProjectSpec? ProjectSpec(string? key)=>ProjectCatalog.FirstOrDefault(p=>p.Key==key);  // ↳ Vorhaben zum Schlüssel oder null.

    // Liest Dorfprojekte.psv aus der Programmdatei und prüft jede Zeile. Ein Fehler hält das Spiel beim Start an.
    static List<VillageProjectSpec> ReadProjects(){  // ↳ Katalog in der Folge der Datei.
        using var stream=typeof(VillageProjectSpec).Assembly.GetManifestResourceStream("Dorfprojekte.psv")!;  // ↳ Eingebettete Tabelle.
        using var file=new StreamReader(stream);  // ↳ Zeilenweise lesen.
        var list=new List<VillageProjectSpec>();var effects=new HashSet<string>();  // ↳ Vorhaben und schon vergebene Wirkungen.
        while(file.ReadLine() is {} raw){  // ↳ Jede Zeile der Tabelle.
            var line=raw.Trim();if(line.Length==0||line[0]=='#')continue;  // ↳ Leerzeilen und Erläuterungen überspringen.
            var a=line.Split('|');  // ↳ Felder der Zeile.
            if(a.Length!=16||a.Any(string.IsNullOrWhiteSpace))throw new InvalidDataException("Dorfprojekte · unvollständige Zeile "+a[0]);  // ↳ Alle Felder gefüllt.
            var baskets=new List<(string,int)>();  // ↳ Körbe der Zeile.
            foreach(var part in a[6].Split(' ',StringSplitOptions.RemoveEmptyEntries)){  // ↳ Etwa „wurzel:6“.
                var b=part.Split(':');  // ↳ Klasse und Stückzahl.
                if(b.Length!=2||ShowBook.Class(b[0])==null||!int.TryParse(b[1],NumberStyles.None,CultureInfo.InvariantCulture,out int n)||n is <1 or >40||baskets.Any(x=>x.Item1==b[0]))  // ↳ Bekannte Klasse, 1 bis 40 Stück, jede einmal.
                    throw new InvalidDataException("Dorfprojekte · Korb "+part+" bei "+a[0]);  // ↳ Nennt den fehlerhaften Korb.
                baskets.Add((b[0],n));  // ↳ Übernimmt den Korb.
            }  // ↳ Ende der Körbe
            if(!int.TryParse(a[3],NumberStyles.None,CultureInfo.InvariantCulture,out int person)||person is <2 or >5||  // ↳ Einer der vier Haushalte.
               !int.TryParse(a[4],NumberStyles.None,CultureInfo.InvariantCulture,out int opens)||opens<1||  // ↳ Frühester Tag ab 1.
               !decimal.TryParse(a[5],NumberStyles.None,CultureInfo.InvariantCulture,out decimal money)||money is <1 or >5000||  // ↳ Ganze Euro bis 5.000 €.
               !int.TryParse(a[8],NumberStyles.None,CultureInfo.InvariantCulture,out int amount)||amount is <1 or >50||  // ↳ Stärke der Wirkung.
               a[2] is not ("square" or "inn" or "cafe" or "brook")||!ProjectEffects.Contains(a[7])||!effects.Add(a[7])||!ProjectLooks.Contains(a[9])||  // ↳ Ort, Wirkung und Bild aus den bekannten Werten.
               baskets.Count is <1 or >4||list.Any(p=>p.Key==a[0]||p.Name==a[1])||list.Count>0&&opens<list[^1].Opens||  // ↳ Ein bis vier Körbe, eindeutige Schlüssel und Namen, frühester Tag steigt.
               a[1].Length>24||a[15].Length>46||a.Skip(10).Any(t=>t.Length>220||t.Contains('·')||t.Contains('|')))  // ↳ Kurze Namen und Zeilen, Texte ohne Trennzeichen der Meldungen.
                throw new InvalidDataException("Dorfprojekte · ungültige Angaben bei "+a[0]);  // ↳ Nennt das Vorhaben.
            list.Add(new(a[0],a[1],a[2],person,opens,money,baskets,a[7],amount,a[9],a[10],a[11],a[12],a[13],a[14],a[15],list.Count));  // ↳ Übernimmt das Vorhaben.
        }  // ↳ Ende der Zeilen
        if(list.Count==0)throw new InvalidDataException("Dorfprojekte · leerer Katalog");  // ↳ Mindestens ein Vorhaben.
        return list;  // ↳ Geprüfter Katalog.
    }  // ↳ Ende von ReadProjects

    // Tag, an dem das Vorhaben index ausgerufen wird: das erste am frühesten Tag, jedes weitere frühestens am Tag nach der
    // Einweihung des vorigen. 0, solange das vorige nicht vollständig ist. Gilt auch für die Ladeprüfung.
    internal static int ProjectOpens(VillageProjectBook? book,int index){  // ↳ Liest nur.
        if(index<0||index>=ProjectCatalog.Count)return 0;  // ↳ Außerhalb des Katalogs.
        if(index==0)return ProjectCatalog[0].Opens;  // ↳ Das erste Vorhaben folgt nur dem Kalender.
        var prior=book?.Items?.ElementAtOrDefault(index-1);  // ↳ Beiträge zum vorigen Vorhaben.
        if(prior is not {Complete:>0})return 0;  // ↳ Das vorige ist noch nicht beisammen.
        return Math.Max(ProjectCatalog[index].Opens,prior.Complete+ProjectBuildDays+1);  // ↳ Tag nach der Einweihung oder später.
    }  // ↳ Ende von ProjectOpens
    // Ist das Vorhaben am Tag day eingeweiht? Gilt nur auf Höfen mit Dorfleben.
    static bool Opened(State s,int index,int day)=>s.VillageEdition==2&&s.Projects?.Items?.ElementAtOrDefault(index) is {Complete:>0} e&&e.Complete+ProjectBuildDays<=day;  // ↳ Bau beendet.
    // Zahl der eingeweihten Vorhaben, für die Wertung „Dorfprojekte“ der Hofchronik.
    internal static int ProjectsOpened(State s)=>Enumerable.Range(0,ProjectCatalog.Count).Count(i=>Opened(s,i,s.Farm.Day));  // ↳ Wächst nur.
    // Summe der Wirkung effect aller eingeweihten Vorhaben, 0 ohne Dorfleben. Für Kern und Ladeprüfung.
    internal static int ProjectEffect(State s,string effect){  // ↳ Liest nur.
        int sum=0;  // ↳ Gesammelte Stärke.
        for(int i=0;i<ProjectCatalog.Count;i++)if(ProjectCatalog[i].Effect==effect&&Opened(s,i,s.Farm.Day))sum+=ProjectCatalog[i].Amount;  // ↳ Nur fertige Vorhaben wirken.
        return sum;  // ↳ 0, solange nichts eingeweiht ist.
    }  // ↳ Ende von ProjectEffect
    int ProjectEffect(string effect)=>ProjectEffect(S,effect);  // ↳ Wirkung auf diesem Hof.
    // Ist das Vorhaben key auf diesem Hof eingeweiht? Für Bild, Fenster und Proben.
    public bool ProjectOpened(string key)=>ProjectSpec(key) is {} spec&&Opened(S,spec.Row,F.Day);  // ↳ Unbekannte Schlüssel sind nie fertig.
    // Größte Summe einer Wirkung im ganzen Katalog, für feste Grenzen ohne Spielstand.
    internal static int ProjectMost(string effect)=>ProjectCatalog.Where(p=>p.Effect==effect).Sum(p=>p.Amount);  // ↳ Etwa 10 für die Gäste.

    // Stand eines Vorhabens aus Katalog, Spielstand und heutigem Tag.
    VillageProjectState ProjectState(int index){  // ↳ Liest nur.
        var spec=ProjectCatalog[index];var e=S.Projects?.Items.ElementAtOrDefault(index);int opens=ProjectOpens(S.Projects,index);  // ↳ Vorhaben, Beiträge und Tag des Aufrufs.
        int ready=e is {Complete:>0}?e.Complete+ProjectBuildDays:0;  // ↳ Tag der Einweihung oder 0.
        string phase=ready>0?(ready<=F.Day?"fertig":"baut"):opens>0&&opens<=F.Day?"sammelt":"wartet";  // ↳ Phase am heutigen Tag.
        return new(spec,index,phase,opens,e?.Paid??0,new Dictionary<string,int>(e?.Given??[]),e?.Complete??0,ready);  // ↳ Kopie der Gaben, damit Fenster nichts ändern.
    }  // ↳ Ende von ProjectState
    // Das Vorhaben, um das es heute geht: das sammelnde oder bauende, sonst das nächste. null ohne Dorfleben und wenn alle fertig sind.
    public VillageProjectState? ProjectNow{get{  // ↳ Für Fenster, Hofpost, Talbote und Proben.
        if(!VillageLife)return null;  // ↳ Ältere Ortsanlagen kennen keine Dorfprojekte.
        var items=S.Projects?.Items;int n=items?.Count??0;  // ↳ Begonnene Vorhaben.
        if(n>0&&ProjectState(n-1) is {Phase:"sammelt" or "baut"} last)return last;  // ↳ Das letzte sammelt oder wird gebaut.
        return n<ProjectCatalog.Count?ProjectState(n):null;  // ↳ Das nächste oder keines mehr.
    }}  // ↳ Ende von ProjectNow
    // Eingeweihte Vorhaben in der Folge des Katalogs.
    public IReadOnlyList<VillageProjectState> ProjectsDone=>!VillageLife?[]:  // ↳ Ohne Dorfleben leer.
        Enumerable.Range(0,S.Projects?.Items.Count??0).Select(ProjectState).Where(p=>p.Phase=="fertig").ToArray();  // ↳ Nur fertige.
    // Text eines Vorhabens mit dem heutigen Namen des Haushalts.
    public string ProjectText(VillageProjectSpec spec,string text)=>text.Replace("{wer}",spec.Person<S.People.Count?Who(spec.Person):"Das Dorf",StringComparison.Ordinal);  // ↳ {wer} wird zum Namen.
    // Bedarf in Worten, etwa „300,00 € und 6 × Wurzeln und Knollen und 6 × Blattgemüse“.
    public static string ProjectNeeds(VillageProjectSpec spec)=>Euro.Show(spec.Money)+" und "+  // ↳ Geld zuerst.
        string.Join(" und ",spec.Baskets.Select(b=>$"{b.Count} × {ShowBook.Class(b.Class)!.Name}"));  // ↳ Körbe in der Folge des Katalogs.

    // Grund gegen jede Gabe heute, leer wenn das Vorhaben sammelt.
    public string ProjectBlock(){  // ↳ Gemeinsame Prüfung für Fenster und Befehle.
        if(!VillageLife)return "Dorfprojekte gibt es auf Höfen mit dem neuen Dorfplatz.";  // ↳ Ältere Ortsanlagen.
        if(FarmClosed)return "Der Hof ist aufgegeben.";  // ↳ Nach der Betriebsaufgabe gibt der Hof nichts mehr.
        if(ProjectNow is not {} now)return "Alle Vorhaben des Dorfrats sind eingeweiht.";  // ↳ Katalog abgeschlossen.
        return now.Phase switch{  // ↳ Nur ein sammelndes Vorhaben nimmt Gaben an.
            "wartet"=>$"Der Dorfrat ruft {now.Spec.Name} an Tag {now.Opens} aus.",  // ↳ Noch nicht ausgerufen.
            "baut"=>$"{now.Spec.Name}: Alles ist beisammen. Einweihung an Tag {now.Ready}.",  // ↳ Schon vollständig.
            _=>""};  // ↳ Gaben sind möglich.
    }  // ↳ Ende von ProjectBlock

    // Freie Ware der Schauklasse cls im Hoflager, wie sie eine Gabe von count Stück nehmen würde: zuerst die kürzeste
    // Frist, bei gleicher Frist die niedrigere Güte, dann die ältere Charge. Dieselben Sperren wie bei einem Geschenk.
    public IReadOnlyList<(Lot Lot,int N)> ProjectPick(string cls,int count){  // ↳ Vorschau und Buchung nutzen dieselbe Wahl.
        var list=new List<(Lot,int)>();if(count<1)return list;  // ↳ Ohne Menge keine Wahl.
        var taken=new Dictionary<(string,int),int>();  // ↳ Schon gewählte Stück je Ware und Güte.
        foreach(var lot in S.Lots.Where(l=>ShowBook.ClassOf(l.K)?.Key==cls&&GiftLotBlock(l)=="").OrderBy(l=>l.Until).ThenBy(l=>l.Q).ThenBy(l=>l.Id)){  // ↳ Freie Chargen in fester Folge.
            int store=F.Bag[lot.K][lot.Q]+F.House[lot.K][lot.Q]-taken.GetValueOrDefault((lot.K,lot.Q));  // ↳ Was Korb und Haus dieser Güte noch tragen.
            int n=Math.Min(count,Math.Min(Uncommitted(lot),store));  // ↳ Höchstens das Freie der Charge.
            if(n<1)continue;  // ↳ Nichts mehr frei.
            list.Add((lot,n));taken[(lot.K,lot.Q)]=taken.GetValueOrDefault((lot.K,lot.Q))+n;count-=n;  // ↳ Merkt die Wahl.
            if(count==0)break;  // ↳ Genug gewählt.
        }  // ↳ Ende der Chargen
        return list;  // ↳ Höchstens count Stück.
    }  // ↳ Ende von ProjectPick
    // Freie Stück einer Klasse, höchstens so viele, wie dem Vorhaben noch fehlen.
    public int ProjectAvailable(string cls)=>ProjectNow is {Phase:"sammelt"} now&&now.Left(cls) is var left&&left>0?ProjectPick(cls,left).Sum(p=>p.N):0;  // ↳ 0 ohne Bedarf.
    // Waren einer Gabe in Worten, etwa „2 × Möhre und 1 × Radieschen“.
    public static string ProjectWares(IEnumerable<(Lot Lot,int N)> pick)=>string.Join(" und ",pick.GroupBy(p=>p.Lot.K).Select(g=>$"{g.Sum(p=>p.N)} × {Content.Goods[g.Key].Name}"));  // ↳ Je Ware eine Angabe.

    // Eintrag des sammelnden Vorhabens, beim ersten Beitrag angelegt.
    VillageProject ProjectEntry(VillageProjectState now){  // ↳ Nur für das sammelnde Vorhaben.
        var book=S.Projects??=new();  // ↳ Der Hof bekommt seinen Speicherteil mit der ersten Gabe.
        if(book.Items.Count>now.Index)return book.Items[now.Index];  // ↳ Schon begonnen.
        var fresh=new VillageProject{Key=now.Spec.Key};book.Items.Add(fresh);return fresh;  // ↳ Neuer Eintrag am Ende.
    }  // ↳ Ende von ProjectEntry
    // Schließt das Vorhaben, sobald Geld und Körbe beisammen sind. Liefert den Zusatz für die Rückmeldung.
    string ProjectFinish(VillageProject e,VillageProjectSpec spec){  // ↳ Aufruf nach jeder Gabe.
        if(e.Paid<spec.Money||spec.Baskets.Any(b=>e.Given.GetValueOrDefault(b.Class)<b.Count))return "";  // ↳ Noch nicht vollständig.
        e.Complete=F.Day;  // ↳ Heute beginnt der Bau.
        if(F.Log.Events.Count<500)F.Log.Events.Add($"Dorfprojekt · {spec.Name} beisammen, Einweihung an Tag {F.Day+ProjectBuildDays}");  // ↳ Vermerk im Tagesbuch.
        return $"   ·   Alles beisammen: {spec.Work} Einweihung übermorgen.";  // ↳ Nennt Bau und Termin.
    }  // ↳ Ende von ProjectFinish

    // Grund gegen eine Geldgabe von amount Euro, leer wenn sie geht. Fenster und Befehl nutzen dieselbe Prüfung.
    public string ProjectMoneyBlock(decimal amount){  // ↳ Liest nur.
        if(ProjectBlock() is {Length:>0} block)return block;  // ↳ Nur ein sammelndes Vorhaben.
        var now=ProjectNow!;  // ↳ Das sammelnde Vorhaben.
        if(now.MoneyLeft<=0)return $"Das Geld für {now.Spec.Name} ist schon beisammen.";  // ↳ Nur noch Ware fehlt.
        if(!Euro.Valid(amount)||amount<=0||amount>now.MoneyLeft)return $"Für {now.Spec.Name} fehlen noch {Euro.Show(now.MoneyLeft)}.";  // ↳ Höchstens der fehlende Betrag.
        if(amount>F.Money)return $"In der Hofkasse fehlen {Euro.Show(amount-F.Money)}.";  // ↳ Nur vorhandenes Geld.
        if(!Euro.Valid(F.Log.Cost+amount))return "Der heutige Buchungsrahmen ist ausgeschöpft.";  // ↳ Gleiche Grenze wie bei jeder Buchung.
        return "";  // ↳ Die Gabe geht.
    }  // ↳ Ende von ProjectMoneyBlock
    // Grund gegen eine Gabe von count Stück der Schauklasse cls, leer wenn sie geht. Fenster und Befehl nutzen dieselbe Prüfung.
    public string ProjectGoodsBlock(string cls,int count){  // ↳ Liest nur.
        if(ProjectBlock() is {Length:>0} block)return block;  // ↳ Nur ein sammelndes Vorhaben.
        var now=ProjectNow!;var kind=ShowBook.Class(cls);  // ↳ Vorhaben und Schauklasse.
        if(kind==null||now.Spec.Need(cls)==0)return $"{now.Spec.Name} braucht keine Ware dieser Art.";  // ↳ Nur gefragte Klassen.
        int left=now.Left(cls);  // ↳ Noch fehlende Stück.
        if(left==0)return $"{kind.Name} für {now.Spec.Name} sind schon beisammen.";  // ↳ Korb voll.
        if(count<1||count>left)return $"Für {now.Spec.Name} fehlen noch {left} × {kind.Name}.";  // ↳ Höchstens der Rest.
        int have=ProjectPick(cls,count).Sum(p=>p.N);  // ↳ Was das Hoflager davon frei hat.
        if(have<count)return have==0?$"Im Hoflager liegt keine freie Ware der Klasse {kind.Name}.":$"Im Hoflager liegen nur {have} freie Stück der Klasse {kind.Name}.";  // ↳ Nennt den Mangel.
        return "";  // ↳ Die Gabe geht.
    }  // ↳ Ende von ProjectGoodsBlock

    // Gibt Geld für das sammelnde Vorhaben. Bucht eine Ausgabe auf dem Konto „Dorfprojekte“ mit dem Vorhaben als Beleg.
    public Result GiveProjectMoney(decimal amount){  // ↳ Teilbeträge sind möglich.
        if(ProjectMoneyBlock(amount) is {Length:>0} block)return No(block);  // ↳ Dieselbe Prüfung wie im Fenster.
        var now=ProjectNow!;  // ↳ Das sammelnde Vorhaben.
        var e=ProjectEntry(now);  // ↳ Eintrag des Vorhabens.
        Pay(ProjectAccount,amount,now.Spec.Key);  // ↳ Ausgabe mit Beleg im Haushaltsbuch.
        e.Paid+=amount;  // ↳ Schreibt die Gabe gut.
        MemorizeProjectGift(now.Spec);  // ↳ Nach der Buchung merken sich die anderen Haushalte die Gabe (BP-083.05).
        if(F.Log.Events.Count<500)F.Log.Events.Add($"Dorfprojekt · {Euro.Show(amount)} für {now.Spec.Name}");  // ↳ Vermerk im Tagesbuch.
        string done=ProjectFinish(e,now.Spec);  // ↳ Vielleicht ist jetzt alles beisammen.
        Revision++;  // ↳ Fenster und Dorf lesen den neuen Stand.
        return Yes($"{now.Spec.Name}   ·   −{Euro.Show(amount)}   ·   {(e.Paid<now.Spec.Money?$"noch {Euro.Show(now.Spec.Money-e.Paid)}":"Geld beisammen")}"+done);  // ↳ Betrag und was noch fehlt.
    }  // ↳ Ende von GiveProjectMoney

    // Gibt count Stück der Schauklasse cls aus dem Hoflager. Jedes Stück verlässt den Bestand wie ein Geschenk.
    public Result GiveProjectGoods(string cls,int count){  // ↳ Teilgaben sind möglich.
        if(ProjectGoodsBlock(cls,count) is {Length:>0} block)return No(block);  // ↳ Dieselbe Prüfung wie im Fenster.
        var now=ProjectNow!;var kind=ShowBook.Class(cls)!;var pick=ProjectPick(cls,count);  // ↳ Vorhaben, Schauklasse und die geprüfte Wahl aus dem Hoflager.
        var e=ProjectEntry(now);string wares=ProjectWares(pick);  // ↳ Eintrag und Waren in Worten vor der Buchung.
        foreach(var (lot,n) in pick)for(int i=0;i<n;i++){  // ↳ Stück für Stück wie ein Geschenk.
            var live=FindLot(lot.Id)!;  // ↳ Die Charge im heutigen Stand.
            int bag=Math.Min(F.Bag[live.K][live.Q],1);  // ↳ Zuerst aus dem Korb, sonst aus dem Hoflager.
            F.Bag[live.K][live.Q]-=bag;F.House[live.K][live.Q]-=1-bag;  // ↳ Ein Stück verlässt den Bestand.
            ShowCost(live);  // ↳ Einkaufswert in den Eigenverbrauch wie bei Geschenk und Dorfschau.
            Consume([live.Id]);  // ↳ Die Charge wird um ein Stück kleiner.
        }  // ↳ Ende der Stücke
        e.Given[cls]=e.Given.GetValueOrDefault(cls)+count;  // ↳ Schreibt die Gabe gut.
        MemorizeProjectGift(now.Spec);  // ↳ Nach der Buchung merken sich die anderen Haushalte die Gabe (BP-083.05).
        if(F.Log.Events.Count<500)F.Log.Events.Add($"Dorfprojekt · {wares} für {now.Spec.Name}");  // ↳ Vermerk im Tagesbuch.
        string done=ProjectFinish(e,now.Spec);  // ↳ Vielleicht ist jetzt alles beisammen.
        Revision++;  // ↳ Fenster, Lager und Dorf lesen den neuen Stand.
        int rest=now.Spec.Need(cls)-e.Given[cls];  // ↳ Was in dieser Klasse noch fehlt.
        return Yes($"{now.Spec.Name}   ·   {wares}   ·   {(rest>0?$"noch {rest} × {kind.Name}":$"{kind.Name} beisammen")}"+done);  // ↳ Gabe und Rest.
    }  // ↳ Ende von GiveProjectGoods

    // Morgen eines neuen Tages, Aufruf aus VillageMorning: Am Tag der Einweihung dankt der Haushalt mit Freundschaft über
    // den gemeinsamen Punkteweg, und Gäste kommen zur Einweihung, sofern kein Termin mehr Gäste bringt.
    void ProjectMorning(){  // ↳ Läuft nach dem Dorfkalender.
        if(ProjectOpenedToday() is not {} spec)return;  // ↳ Heute keine Einweihung.
        if(spec.Person<S.People.Count){var f=Befriend(spec.Person);int before=f.Reached;Gain(f,ProjectThanks);Rewards(f,before);}  // ↳ Dank des Haushalts, neue Stufen schreiben ihren Brief in die Hofpost.
        MemorizeOpening(spec);  // ↳ Die übrigen drei Haushalte merken sich die Einweihung (BP-083.05).
        if(GuestDayTonight<ProjectGuestDay)SetGuestDay(ProjectGuestDay,ProjectCause);  // ↳ Gäste zur Einweihung, ein Termin mit mehr Gästen bleibt.
        if(F.Log.Events.Count<500)F.Log.Events.Add($"Dorfprojekt · Einweihung {spec.Name}");  // ↳ Vermerk im Tagesbuch.
    }  // ↳ Ende von ProjectMorning
    // Vorhaben, das heute eingeweiht wird, oder null.
    VillageProjectSpec? ProjectOpenedToday(){  // ↳ Höchstens eines je Tag, denn jedes folgt dem vorigen.
        if(!VillageLife||S.Projects is not {} book)return null;  // ↳ Ohne Gaben keine Einweihung.
        for(int i=0;i<book.Items.Count&&i<ProjectCatalog.Count;i++)if(book.Items[i] is {Complete:>0} e&&e.Complete+ProjectBuildDays==F.Day)return ProjectCatalog[i];  // ↳ Bau heute beendet.
        return null;  // ↳ Heute nicht.
    }  // ↳ Ende von ProjectOpenedToday

    // Hofpost am Morgen: Aufruf am ersten Tag, Bau am Tag vor der Einweihung und die Einweihung selbst. Was, wo und wer
    // steht vorn, damit die Karte es in zwei Zeilen zeigt. Bedarf und Dank folgen im vollen Text.
    internal string? ProjectNotice(){  // ↳ Text oder null, für Proben auch direkt lesbar.
        if(!VillageLife)return null;  // ↳ Ohne Dorfleben keine Dorfprojekte.
        if(ProjectOpenedToday() is {} spec)  // ↳ Einweihung heute.
            return $"Dorfprojekt · Einweihung: {spec.Opening} {spec.Benefit} {ProjectText(spec,spec.Thanks)} +{ProjectThanks} Freundschaft mit {ProjectText(spec,"{wer}")}.";  // ↳ Was, Wirkung und Dank.
        if(ProjectNow is not {} now)return null;  // ↳ Alles fertig.
        if(now.Phase=="sammelt"&&now.Opens==F.Day&&now.Paid==0&&now.Given.Count==0)  // ↳ Heute ausgerufen und noch ohne Gabe.
            return $"Dorfprojekt · {now.Spec.Name} {now.Spec.Where}: {ProjectText(now.Spec,now.Spec.Call)} Gebraucht werden {ProjectNeeds(now.Spec)}. Teilgaben zählen.";  // ↳ Aufruf mit Bedarf.
        if(now.Phase=="baut"&&now.Ready==F.Day+1)return $"Dorfprojekt · {now.Spec.Name}: {now.Spec.Work} Einweihung morgen.";  // ↳ Letzter Bautag.
        return null;  // ↳ Heute nichts zu melden.
    }  // ↳ Ende von ProjectNotice
    // Zeile des Talboten am Tag des Aufrufs und am Tag danach, an den Bautagen und am Tag der Einweihung, sonst leer.
    // Kopf und Ort getrennt wie beim Dorfkalender, der Talbote zeigt den Kopf als Verweis zum Fenster „Dorfprojekt“.
    public (string Head,string Detail) ProjectHeadline(){  // ↳ Liest nur.
        if(ProjectOpenedToday() is {} spec)return ($"Dorfprojekt · Einweihung {spec.Name}",spec.Short);  // ↳ Einweihung mit Wirkung in einer Zeile.
        if(ProjectNow is not {} now)return ("","");  // ↳ Alles fertig.
        if(now.Phase=="baut")return ($"Dorfprojekt · {now.Spec.Name} im Bau",now.Ready==F.Day+1?"Einweihung morgen":"Einweihung übermorgen");  // ↳ Bautage.
        if(now.Phase=="sammelt"&&F.Day-now.Opens is 0 or 1)return ($"Dorfprojekt · Aufruf {now.Spec.Name}",$"Gesucht: {Euro.Show(now.Spec.Money)} und {now.Spec.Pieces} Stück Hofware");  // ↳ Aufruf, der Ort steht in Hofpost und Fenster.
        return ("","");  // ↳ An anderen Tagen bleibt der Platz den Meldungen.
    }  // ↳ Ende von ProjectHeadline

    // Gesprächszeile des Haushalts, der um Hilfe gebeten hat: was noch fehlt, der Bau und eine Woche nach der Einweihung
    // ein Blick auf das Ergebnis. Andere Haushalte und Höfe ohne Dorfleben sagen dazu nichts.
    internal string? ProjectTalk(int id){  // ↳ Zeile oder null, nie länger als eine Gesprächszeile.
        if(ProjectNow is {} now&&now.Spec.Person==id&&now.Phase is "sammelt" or "baut"){  // ↳ Eigenes Vorhaben im Gang.
            if(now.Phase=="baut")return $"Bald ist Einweihung. {now.Spec.Work}";  // ↳ Der Bau läuft.
            string money=now.MoneyLeft>0?Euro.Show(now.MoneyLeft):"",goods=now.PiecesLeft>0?$"{now.PiecesLeft} Stück Hofware":"";  // ↳ Was noch fehlt.
            return $"Fürs Dorfprojekt „{now.Spec.Name}“ fehlen noch {(money!=""&&goods!=""?$"{money} und {goods}":money+goods)}. Jede Gabe hilft.";  // ↳ Geld, Ware oder beides.
        }  // ↳ Ende des laufenden Vorhabens
        return ProjectsDone.LastOrDefault(p=>p.Spec.Person==id&&F.Day-p.Ready<7) is {} done?$"Hast du es schon gesehen? {done.Spec.Opening}":null;  // ↳ Eine Woche lang nach der Einweihung.
    }  // ↳ Ende von ProjectTalk

    // Ort eines Vorhabens im Dorf für „Zeigen“ und für das Bild: der Fachmarkt am Dorfplatz, der Gasthof oder das Café.
    // Der Angelsteg liegt am Talbach im Umland und hat keinen Ort auf dem Hof, dafür null.
    public Site? ProjectSite(VillageProjectSpec spec)=>!VillageLife?null:spec.Place switch{  // ↳ Dieselben Türen wie in den Wegen der Haushalte.
        "square"=>Centre,"inn"=>Residence(2),"cafe"=>Residence(4),_=>null};  // ↳ Gasthof und Café sind die Häuser ihrer Haushalte.

    // Bild der eingeweihten Vorhaben im Dorf, reine Darstellung wie der Aufbau der Termine (VillageStage.cs): Es sperrt
    // keine Wege, belegt keine Zellen und ändert keinen Spielstand. Markthütten stehen an drei Plätzen der Marktstände,
    // fern vom Mittelstück der Feste. Blumenkübel stehen am Fuß jeder Dorflaterne, die Tränke auf Rasen am Gasthof abseits
    // vom Planwagen, Tisch und Bänke auf zwei Rasenzellen vor dem Café, das Schild hängt an der Front des Gasthofs. Die
    // Lichterketten liefert ProjectLights. Gleiche Höfe zeigen dasselbe Bild, ohne Zufall.
    public IReadOnlyList<EventProp> ProjectProps(){  // ↳ Leer ohne Dorfleben und ohne eingeweihtes Vorhaben.
        if(!VillageLife||S.Projects==null)return [];  // ↳ Ohne Gaben ist nichts gebaut.
        var props=new List<EventProp>();  // ↳ Gefundene Plätze.
        var sites=new Dictionary<Cell,Site>();  // ↳ Belegte Zellen mit ihrem Bau.
        foreach(var s in S.Sites)foreach(var c in s.Cells())sites.TryAdd(c,s);  // ↳ Erster Bau je Zelle.
        var lamps=SquareGarlands();  // ↳ Laternenpaare für Girlanden und Lichterketten, an jedem Tag dieselben.
        if(ProjectOpened("marktdach")){  // ↳ Markthütten am Dorfplatz.
            var blocked=StageBlocked(Centre);  // ↳ Türen und Plätze der Haushalte.
            foreach(var m in Mast(sites,blocked,lamps))  // ↳ Mittelstück der Feste, an allen Festen derselbe Platz.
                for(int dx=-1;dx<=1;dx++)for(int dz=-1;dz<=1;dz++)blocked.Add(new Cell((int)Math.Floor(m.X)+dx,(int)Math.Floor(m.Z)+dz));  // ↳ Die Zelle des Mittelstücks und ihre Nachbarn bleiben frei.
            var huts=new List<EventProp>();  // ↳ Gewählte Hütten.
            foreach(var place in StallPlaces(Centre,sites,blocked,lamps)){  // ↳ Dieselben Plätze wie für die Stände, zum Weg gewandt, …
                if(huts.Any(h=>Math.Max(Math.Abs(h.X-place.X),Math.Abs(h.Z-place.Z))<HutGap))continue;  // ↳ … aber eine Zelle frei zwischen zwei Hütten, ihre Dächer sind breiter als eine Zelle.
                huts.Add(place with{Kind="huette"});if(huts.Count==3)break;  // ↳ Höchstens drei Hütten.
            }  // ↳ Ende der Platzwahl
            props.AddRange(huts);  // ↳ Hütten in der Folge ihrer Nähe zum Fachmarkt.
        }  // ↳ Ende der Markthütten
        if(ProjectOpened("blumen"))  // ↳ Blumenschmuck.
            foreach(var lamp in S.Sites.Where(s=>s.Owner==1&&s.Kind=="lantern").OrderBy(s=>s.Id))props.Add(new("kuebel",lamp.X,lamp.Z,lamp.Degrees));  // ↳ Kübel in der Zelle der Laterne, das Bild rückt ihn neben den Mast.
        if(ProjectOpened("haendlerplatz")){  // ↳ Tränke am Gasthof.
            var inn=Residence(2);var blocked=StageBlocked(inn);  // ↳ Türen und Plätze der Haushalte am Gasthof.
            foreach(var w in Wagon(inn,sites,blocked))foreach(var s in CellsNear(w.X,w.Z,2.1))blocked.Add(s);  // ↳ Der Planwagen des Wanderhändlers behält seinen Platz.
            if(FrontSpot(inn,"traenke",1,2,sites,blocked) is {} trough)props.Add(trough);  // ↳ Neben der Tür auf Rasen.
        }  // ↳ Ende der Tränke
        if(ProjectOpened("terrasse")&&FrontSpot(Residence(4),"terrasse",2,1,sites,StageBlocked(Residence(4))) is {} terrace)props.Add(terrace);  // ↳ Tisch und Bänke vor dem Café.
        if(ProjectOpened("gaestezimmer")){  // ↳ Schild am Gasthof.
            var inn=Residence(2);var wall=Outside(inn,1,0);var (ax,az)=FrontStep(inn);  // ↳ Zelle neben der Tür und die Richtung von der Front weg.
            props.Add(new("schild",wall.X+.5-ax*.47,wall.Z+.5-az*.47,inn.Dir*90));  // ↳ An der Wand, eine Zelle neben der Tür.
        }  // ↳ Ende des Schilds
        return props;  // ↳ Plätze für das Bild.
    }  // ↳ Ende von ProjectProps
    // Lichterketten der Dorfprojekte zwischen denselben Laternen wie die Girlanden, leer vor der Einweihung.
    public IReadOnlyList<(Site From,Site To)> ProjectLights()=>VillageLife&&ProjectOpened("lichterkette")?SquareGarlands():[];  // ↳ Dauerhaft, nicht nur an Festen.
    // Einheitsschritt von der Front eines Baus weg, in Zellen: die Zelle vor der Tür minus die Tür.
    static (int X,int Z) FrontStep(Site b){var c=Outside(b,0,1);return (c.X-b.Door.X,c.Z-b.Door.Z);}  // ↳ Gleiche Drehung wie Outside.
    // Zellen, deren Mitte höchstens r Meter von einem Punkt entfernt liegt.
    static IEnumerable<Cell> CellsNear(double x,double z,double r){  // ↳ Quadrat um den Punkt, nach Abstand gefiltert.
        for(int cx=(int)Math.Floor(x-r);cx<=(int)Math.Floor(x+r);cx++)for(int cz=(int)Math.Floor(z-r);cz<=(int)Math.Floor(z+r);cz++)  // ↳ Alle Zellen im Quadrat.
            if(Math.Sqrt(Square(cx+.5-x)+Square(cz+.5-z))<=r)yield return new(cx,cz);  // ↳ Mitte im Kreis.
    }  // ↳ Ende von CellsNear
    // Freier Rasenplatz vor einem Bau: width Zellen nebeneinander quer zur Tür, mindestens gap Zellen seitlich der Tür und
    // eine bis vier Zellen vor der Front. Vorrang hat die Nähe zur Tür, bei Gleichstand der erste Fund. null ohne Platz.
    EventProp? FrontSpot(Site anchor,string kind,int width,int gap,Dictionary<Cell,Site> sites,HashSet<Cell> blocked){  // ↳ Höchstens ein Platz.
        bool Lawn(Cell c)=>c.Inside&&!blocked.Contains(c)&&!sites.ContainsKey(c)&&Map.Free(c);  // ↳ Freier Rasen.
        EventProp? best=null;double score=double.MaxValue;  // ↳ Bester Platz bisher.
        for(int forward=1;forward<=4;forward++)for(int along=-7;along<=7;along++){  // ↳ Fenster vor dem Bau.
            if(along<=0&&along+width-1>=0||Math.Min(Math.Abs(along),Math.Abs(along+width-1))<gap)continue;  // ↳ Nicht vor der Tür und mit Abstand zu ihr.
            var cells=Enumerable.Range(0,width).Select(i=>Outside(anchor,along+i,forward)).ToArray();  // ↳ Die Zellen des Platzes.
            if(!cells.All(Lawn))continue;  // ↳ Alle frei.
            double x=cells.Average(c=>c.X+.5),z=cells.Average(c=>c.Z+.5);  // ↳ Mitte des Platzes.
            if(Nearest(x,z,Tree)<StallTree||Nearest(x,z,Lantern)<StallTree)continue;  // ↳ Frei von Kronen und Masten.
            double near=Square(along+(width-1)*.5)+Square(forward);  // ↳ Nähe zur Tür.
            if(near<score){score=near;best=new(kind,x,z,anchor.Dir*90);}  // ↳ Erster Platz bei Gleichstand bleibt.
        }  // ↳ Ende von Schleife über das Fenster
        return best;  // ↳ Platz oder null.
    }  // ↳ Ende von FrontSpot

    // Ladeprüfung: Einträge in der Folge des Katalogs, Gaben in ihren Grenzen und nur an ausgerufene Vorhaben, ein
    // vollständiges Vorhaben trägt den Tag der letzten Gabe, und nur das letzte darf noch sammeln.
    internal static bool ValidProjects(VillageProjectBook book,int day){  // ↳ Aufruf aus SnapshotRules.
        if(book.Items is not {Count:>=1} items||items.Count>ProjectCatalog.Count)return false;  // ↳ Mindestens ein Eintrag, höchstens der Katalog.
        for(int i=0;i<items.Count;i++){  // ↳ Jeder Eintrag in seiner Folge.
            var e=items[i];var spec=ProjectCatalog[i];  // ↳ Eintrag und Vorhaben.
            if(e==null||e.Key!=spec.Key||e.Given==null||!Euro.Valid(e.Paid)||e.Paid>spec.Money||e.Paid==0&&e.Given.Count==0)return false;  // ↳ Richtiges Vorhaben, Geld in den Grenzen, nur nach einer Gabe.
            if(e.Given.Any(g=>g.Key==null||spec.Need(g.Key) is var need&&(need==0||g.Value<1||g.Value>need)))return false;  // ↳ Nur gefragte Klassen bis zur Stückzahl.
            int opens=ProjectOpens(book,i);  // ↳ Tag des Aufrufs.
            if(opens<1||opens>day)return false;  // ↳ Gaben nur an ausgerufene Vorhaben.
            bool full=e.Paid==spec.Money&&spec.Baskets.All(b=>e.Given.GetValueOrDefault(b.Class)==b.Count);  // ↳ Alles beisammen?
            if(full!=e.Complete>0||e.Complete>0&&(e.Complete<opens||e.Complete>day)||e.Complete==0&&i!=items.Count-1)return false;  // ↳ Vollständig heißt mit Bautag, nur das letzte sammelt.
        }  // ↳ Ende der Einträge
        return true;  // ↳ Gültiger Teil.
    }  // ↳ Ende von ValidProjects
}  // ↳ Ende von Valley
