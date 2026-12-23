using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum BulletinKind { Farm, Warning, Discovery, Harvest, Supply, Market, Honour }  // ↳ Definiert die Aufzählung BulletinKind
public sealed record Bulletin(int Day,int Minutes,string Text,int Site,BulletinKind Kind,  // ↳ Definiert den Datensatz Bulletin
    string Path="",int Count=1,bool Read=false)  // ↳ Übernimmt Path vom Typ string
{  // ↳ Beginn von Bulletin
    public bool SameNotice(Bulletin n)=>Day==n.Day&&Kind==n.Kind&&Site==n.Site&&Text==n.Text&&Path==n.Path;  // ↳ Verlauf und wartende Karte gruppieren nur denselben Anlass am selben Ziel und Tag.
    [System.Text.Json.Serialization.JsonIgnore] public bool Warning=>Kind is BulletinKind.Warning or BulletinKind.Supply;  // ↳ Warning liefert Kind is BulletinKind.Warning or…
}  // ↳ Ende von Bulletin

public sealed class Guidance  // ↳ Definiert die Klasse Guidance
{  // ↳ Beginn von Guidance
    internal const int Limit=80;  // ↳ Initialisiert Limit mit 80
    public List<Bulletin> Notes=[];  // ↳ Initialisiert Notes mit []
    public List<string> Learned=[];  // ↳ Initialisiert Learned mit []
    public List<BulletinKind> Muted=[];  // ↳ Initialisiert Muted mit []
    public bool Chime=true;  // ↳ Initialisiert Chime mit true
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]  // ↳ Legt Help vom Typ GuidanceOptions? an
    public GuidanceOptions? Help;  // ↳ Ergänzt das Feld Help
    internal static bool Key(string k)=>k is {Length:>0 and <=32}&&k.All(x=>char.IsAsciiLetterLower(x)||x=='_');  // ↳ Key liefert k is {Length:>0 and <=32}&&k.All(x=>char…
    internal bool Valid(int day){  // ↳ Definiert Valid mit Rückgabetyp bool
        return (Help==null||Help.Valid())&&Notes is {Count:<=Limit}&&Learned is {Count:<=128}&&Muted is {Count:<=7}  // ↳ Liefert (Help==null||Help.Valid())&&Notes is…
            &&Learned.All(Key)&&Learned.Distinct().Count()==Learned.Count  // ↳ Vervollständigt den Rückgabewert von Valid
            &&Muted.All(k=>Enum.IsDefined(k))&&Muted.Distinct().Count()==Muted.Count  // ↳ Vervollständigt den Rückgabewert von Valid
            &&Notes.All(n=>n!=null&&n.Day>0&&n.Day<=day&&n.Minutes is >=0 and <1440&&  // ↳ Vervollständigt den Rückgabewert von Valid
              n.Site>=0&&n.Count is >0 and <=9999&&n.Text is {Length:>0 and <=512}&&  // ↳ Verknüpft die Teilausdrücke mit >=
              !n.Text.Any(char.IsControl)&&Enum.IsDefined(n.Kind)&&(n.Path==""||Key(n.Path))&&  // ↳ Ergänzt die Argumente von Notes.All
              (n.Kind!=BulletinKind.Discovery||Learned.Contains(n.Path)));  // ↳ Ergänzt die Argumente von Notes.All
    }  // ↳ Ende von Valid
}  // ↳ Ende von Guidance

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // A rejected command can be shown at once without touching a single byte of the save.
    // The pending UI log becomes durable on a successful action, read or explicit save.
    List<Bulletin>? pendingNotes;  // ↳ Legt pendingNotes vom Typ List<Bulletin>? an
    public IReadOnlyList<Bulletin> Notices=>pendingNotes??S.Guide?.Notes??(IReadOnlyList<Bulletin>)Array.Empty<Bulletin>();  // ↳ Notices liefert pendingNotes oder ersatzweise S.Guide?.Notes??…
    public void FlushNotes(){  // ↳ Definiert die Aktion FlushNotes
        if(readingDraft!=null)ConfigureGuide(readingDraft);  // ↳ Ruft ConfigureGuide mit readingDraft auf, falls readingDraft!=null
        if(pendingNotes==null)return;  // ↳ Beendet den Aufruf, falls pendingNotes==null
        (S.Guide??=new()).Notes=pendingNotes;  // ↳ Setzt (S.Guide??=new()).Notes auf pendingNotes
        pendingNotes=null;  // ↳ Setzt pendingNotes auf null
    }  // ↳ Ende von FlushNotes
    public bool BulletinEnabled(BulletinKind kind)=>S.Guide?.Muted.Contains(kind)!=true;  // ↳ BulletinEnabled liefert S.Guide?.Muted.Contains(kind)!=true
    public void SetBulletins(BulletinKind kind,bool enabled){  // ↳ Definiert die Aktion SetBulletins
        if(!Enum.IsDefined(kind)||enabled==BulletinEnabled(kind))return;  // ↳ Beendet den Aufruf, falls !Enum.IsDefined(kind)||enabled=…
        var list=(S.Guide??=new()).Muted;  // ↳ Initialisiert list mit (S.Guide??=new()).Muted
        if(enabled)list.Remove(kind);else list.Add(kind);  // ↳ Entfernt kind aus list, falls enabled
    }  // ↳ Ende von SetBulletins
    public void SetChime(bool enabled)=>(S.Guide??=new()).Chime=enabled;  // ↳ SetChime liefert (S.Guide??=new()).Chime=enabled
    public void Acknowledge(Bulletin item){  // ↳ Definiert die Aktion Acknowledge
        FlushNotes();  // ↳ Ruft FlushNotes auf
        if(S.Guide is not {} inbox||item.Read)return;  // ↳ Beendet den Aufruf, falls S.Guide is not {} inbox||item.Read
        int pos=inbox.Notes.IndexOf(item);  // ↳ Initialisiert pos mit inbox.Notes.IndexOf(item)
        if(pos>=0)inbox.Notes[pos]=item with{Read=true};  // ↳ Setzt inbox.Notes[pos] auf eine Kopie von item mit angepassten Werten, falls pos>=0
    }  // ↳ Ende von Acknowledge
    // read kennzeichnet eine Rückmeldung, die der Spieler schon als Einblendung gesehen hat.
    // Sie bleibt im Verlauf, zählt aber nicht als ungelesen.
    public bool AddNotice(string text,BulletinKind kind,int site=0,string path="",bool read=false){  // ↳ Definiert AddNotice mit Rückgabetyp bool
        if(!BulletinEnabled(kind)||string.IsNullOrWhiteSpace(text)||site<0||!Enum.IsDefined(kind)||  // ↳ Liefert false, falls !BulletinEnabled(kind)||string…
            path!=""&&!Guidance.Key(path)||kind==BulletinKind.Discovery&&S.Guide?.Learned.Contains(path)!=true)return false;  // ↳ Verknüpft die Teilausdrücke mit &&
        text=string.Concat(text.Take(512).Select(c=>char.IsControl(c)?' ':c)).Trim();  // ↳ Setzt text auf string.Concat(text.Take(512).Select(c…
        if(text.Length==0)return false;  // ↳ Liefert false, falls text.Length==0
        if(kind==BulletinKind.Warning)pendingNotes??=[..Notices];  // ↳ Setzt pendingNotes nur dann auf [..Notices], wenn der Wert fehlt, falls kind==BulletinKind.Warning
        else FlushNotes();  // ↳ Führt den Alternativzweig aus
        var notes=pendingNotes??(S.Guide??=new()).Notes;  // ↳ Initialisiert notes mit pendingNotes oder ersatzweise (S.Guide??=new())…
        var entry=new Bulletin(F.Day,Math.Clamp((int)(F.Minutes+1e-8),0,1439),text,site,kind,path,Read:read);  // ↳ Ein Rechenrest an der Schichtgrenze darf die Meldung nicht um eine Minute vorverlegen.
        int idx=notes.FindIndex(entry.SameNotice);  // ↳ Die Gruppe anhand desselben Schlüssels wie in der Hofpost suchen.
        if(idx>=0){  // ↳ Führt den Zweig aus, wenn idx>=0
            entry=entry with{Count=Math.Min(9999,notes[idx].Count+1),Read=read||notes[idx].Read};  // ↳ Setzt entry auf eine Kopie von entry mit angepassten Werten
            notes.RemoveAt(idx);  // ↳ Ruft notes.RemoveAt mit idx auf
        }  // ↳ Ende von Bedingung idx>=0
        notes.Insert(0,entry);  // ↳ Ruft notes.Insert auf
        if(notes.Count>Guidance.Limit)notes.RemoveAt(notes.Count-1);  // ↳ Ruft notes.RemoveAt mit notes.Count-1 auf, falls notes.Count>Guidance.Limit
        return idx<0;  // ↳ Liefert idx<0
    }  // ↳ Ende von AddNotice
    // BP-137.01 · Börse, Nachbarhöfe und Tagesnachfrage melden sich weiter zu jeder Ware. Neu zählt eine solche
    // Marktmeldung aber nur zu eigener Ware, sonst steht sie gelesen im Verlauf unter „Handel“.
    public const int OwnGoodDays=14;  // ↳ So viele Tage gilt eine geerntete, hergestellte oder verkaufte Ware noch als eigene.
    // Eigene Ware liegt im Lager oder ist unterwegs, wächst auf einem Beet oder ist dort geplant, hängt an einem eigenen
    // Obstbaum, liegt als Saat im Haus oder wurde heute oder in den letzten 14 Tagen geerntet, hergestellt oder verkauft.
    public bool OwnGood(string good)=>S.Lots.Any(l=>l.K==good&&l.N>0)||F.Tiles.Any(t=>t.Crop==good||t.Plan==good)||  // ↳ Vorrat, Beet und Beetplan zuerst, das sind die häufigsten Fälle.
        S.Trees.Any(t=>FruitOn(t).Key==good)||F.Seeds.GetValueOrDefault(good)>0||Worked(F.Log,good)||  // ↳ Obstbaum, Saat im Haus und der laufende Tag.
        F.Reports.Skip(Math.Max(0,F.Reports.Count-OwnGoodDays)).Any(r=>r.Day>=F.Day-OwnGoodDays&&Worked(r.Log,good));  // ↳ Nur die Tagesberichte der letzten 14 Tage, ältere Verkäufe zählen nicht mehr.
    static bool Worked(Daybook log,string good)=>  // ↳ Ernte, Küche und Verkauf eines Tages mit dieser Ware.
        log.Harvest.GetValueOrDefault(good)>0||log.Made.GetValueOrDefault(good)>0||log.Sales.GetValueOrDefault(good)>0;  // ↳ Liest nur den Tagesbericht und ändert nichts.
    // Marktmeldung zu einer Ware: zu eigener Ware neu, zu fremder Ware gelesen im Verlauf. Die Meldung selbst bleibt gleich.
    bool MarketNotice(string text,string good)=>AddNotice(text,BulletinKind.Market,read:!OwnGood(good));  // ↳ Derselbe Weg in die Hofpost wie bisher, nur mit Lesestand.

    // Only first access is celebrated. Losing a building or spending stock never grants an entitlement.
    sealed record Milestones(HashSet<string> Access,int Ripe,int Dry,int Spoiled,int Due,int Honours,int Pages,int Shows,StoryMark Story);  // ↳ Vergleichsstand der Hofpost, mit Talgeschichte.
    Milestones? previousAccess;  // ↳ Legt previousAccess vom Typ Milestones? an
    (int day,int revision,int signal,int sites,int shift) observed;  // ↳ Legt observed vom Typ (int day,int revision,int signal,int sites… an
    Milestones MilestoneState()=>new(Possibilities().Where(x=>x.Ready&&x.Discover).Select(x=>x.Key).ToHashSet(),  // ↳ MilestoneState liefert eine neue Instanz mit (Possibilities().Where(x=>x.Ready&&x…
        F.Tiles.Count(t=>t.Ready&&!CrossProtected(t)),F.Tiles.Count(t=>S.Water.Need(t)>0),S.Spoiled,S.Lots.Where(l=>l.Until==F.Day).Sum(l=>l.N),  // ↳ Zählt für die Meldung ausschließlich frei erntbare Beete.
        S.Chronicle?.Honours.Count??0,S.Chronicle?.Years.Count??0,S.Chronicle?.Shows?.Count??0,MarkStory());  // ↳ Übergibt die Chronikzähler und den Stand der Talgeschichte.
    public void BeginObserving(){  // ↳ Definiert die Aktion BeginObserving
        // An older farm receives its chronicle before the first comparison and therefore starts quietly.
        // The same holds for tiers that a newer catalogue adds to a farm with a chronicle.
        AdoptCatalogue();  // ↳ Ruft AdoptCatalogue auf
        AdoptProgress();  // ↳ Schon erreichte Fertigkeitsstufen und Freischaltungen gelten als bekannt und melden sich nicht nachträglich.
        previousAccess=MilestoneState();  // ↳ Setzt previousAccess auf MilestoneState()
        observed=(F.Day,Revision,Signals,S.Sites.Count,S.Shifts);  // ↳ Setzt observed auf (F.Day,Revision,Signals,S.Sites.Count,S…
        MarkStaffWarnings();  // ↳ Ruft MarkStaffWarnings auf
    }  // ↳ Ende von BeginObserving
    // Meldung zu einem neuen Rang. Ab „Bekannter Garten“ nennt sie zusätzlich die Gäste im Tal (BP-094.13).
    public static string RankNote(int rank,int points)=>$"Neuer Rang · {HonourBook.Ranks[rank].Title} · Dein Hof erreicht mit {points} Ansehen "+  // ↳ Titel und Rang wie bisher.
        $"Rang {rank+1} von {HonourBook.Ranks.Length}."+(GuestShare(rank) is >0 and var guests?$" Mehr Gäste im Tal: +{guests} % Lohn von auswärts.":"");  // ↳ Ohne Gäste bleibt der Satz weg.
    public Bulletin? Observe(){  // ↳ Definiert Observe mit Rückgabetyp Bulletin?
        var stamp=(F.Day,Revision,Signals,S.Sites.Count,S.Shifts);  // ↳ Initialisiert stamp mit (F.Day,Revision,Signals,S.Sites.Count,S…
        if(previousAccess==null){BeginObserving();return null;}  // ↳ Führt den Zweig aus, wenn previousAccess==null
        if(observed==stamp)return null;  // ↳ Liefert null, falls observed==stamp
        var before=previousAccess;  // ↳ Initialisiert before mit previousAccess
        bool tomorrow=observed.day!=F.Day;  // ↳ Initialisiert tomorrow mit observed.day!=F.Day
        bool newSeason=SeasonRun(observed.day)!=SeasonRun(F.Day);  // ↳ Eine neue Jahreszeit begann seit der letzten Beobachtung (BP-103.18).
        observed=stamp;  // ↳ Setzt observed auf stamp
        var now=previousAccess=MilestoneState();  // ↳ Initialisiert now mit previousAccess=MilestoneState()
        Bulletin? latest=null;  // ↳ Initialisiert latest mit null
        void Note(string message,BulletinKind kind,string path,int site=0){  // ↳ Definiert die lokale Funktion Note
            if(AddNotice(message,kind,site,path))latest=Notices[0];  // ↳ Setzt latest auf Notices[0], falls AddNotice(message,kind,site,path)
        }  // ↳ Ende von Note
        if(!before.Access.SetEquals(now.Access)){  // ↳ Führt den Zweig aus, wenn !before.Access.SetEquals(now.Access)
            var known=(S.Guide??=new()).Learned;  // ↳ Initialisiert known mit (S.Guide??=new()).Learned
            // A save from an earlier version starts quietly, including facilities already acquired.
            foreach(var key in before.Access.Order())if(!known.Contains(key))known.Add(key);  // ↳ Verarbeitet jedes key aus before.Access.Order()
            foreach(var x in Possibilities().Where(x=>now.Access.Contains(x.Key)&&!known.Contains(x.Key))){  // ↳ Verarbeitet jedes x aus Possibilities().Where(x=>now.Access…
                known.Add(x.Key);  // ↳ Ergänzt x.Key in known
                // Shared prerequisites unlock a family together. Announce its entry point just once.
                if(x.Key is "zones" or "probe" or "soil" or "dispatch"||HelpState.Read.Contains(x.Key))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls x.Key is "zones" or "probe" or "soil" or…
                Note($"Neu · {x.Title} · {x.Reason}",BulletinKind.Discovery,x.Key,x.Site);  // ↳ Ruft Note auf
            }  // ↳ Ende von Schleife über Possibilities().Where(x=>now…
        }  // ↳ Ende von Bedingung !before.Access.SetEquals(now…
        // Die vier häufigsten Hinweise wechseln ihren Satz von Tag zu Tag, Anlass, Zahl, Ziel und Handlungsanweisung bleiben (BP-137.03).
        if(now.Ripe>before.Ripe)Note(CountText("reif",now.Ripe),BulletinKind.Harvest,"harvest",F.Tiles.First(t=>t.Ready&&!CrossProtected(t)).Id);  // ↳ Das Ziel muss zur Zahl der frei erntbaren Beete passen, danach „Prüfe den freien Lagerplatz.“
        if(now.Dry>0&&(before.Dry==0||tomorrow))Note(CountText("durst",now.Dry),BulletinKind.Supply,"water",F.Tiles.First(t=>S.Water.Need(t)>0).Id);  // ↳ Beim ersten durstigen Beet und an jedem Morgen, danach „Prüfe die Gießmenge.“
        if(now.Due>0&&(before.Due==0||tomorrow))Note(CountText("frist",now.Due),BulletinKind.Market,"stock");  // ↳ „Heute verbrauchen oder verkaufen · “ mit dem Satz des Tages zur Ware am letzten Tag
        if(now.Spoiled>before.Spoiled)Note(CountText("verdorben",now.Spoiled-before.Spoiled),BulletinKind.Supply,"cool");  // ↳ Nur die seit der letzten Meldung verdorbene Ware, danach „Prüfe Lagerung und Kühlung.“
        if(tomorrow&&F.Weather=="rain"&&S.Water.OpenGround>=50){  // ↳ Führt den Zweig aus, wenn tomorrow&&F.Weather=="rain"&&S.Water…
            var covered=S.Sites.FirstOrDefault(b=>b.Owner==0&&b.Kind=="glass"&&  // ↳ Initialisiert covered mit den ersten Treffer oder den Standardwert aus S.Sites
                F.Find(b.Id) is {Crop.Length:>0} plant&&S.Water.Need(plant)>0);  // ↳ Ruft F.Find mit b.Id auf
            if(covered!=null)Note(WarningText("glas"),BulletinKind.Warning,"water",covered.Id);  // ↳ Wechselnde Einleitung, danach wie bisher „Bodenfeuchte prüfen.“ (BP-137.02)
        }  // ↳ Ende von Bedingung tomorrow&&F.Weather=="rain"&&S…
        if(tomorrow&&F.Weather=="snow"&&F.Tiles.Any(t=>t.Crop!=""))  // ↳ Ruft Note auf, falls tomorrow&&F.Weather=="snow"&&F.Tiles.Any…
            Note(WarningText("schnee"),BulletinKind.Warning,"nature");  // ↳ Wechselnde Einleitung, danach wie bisher der Rat zu Kälte und Standort (BP-137.02)
        if(tomorrow&&DryNotice() is {} drought)Note(drought,BulletinKind.Supply,"chain");  // ↳ Ruft Note auf, falls tomorrow&&DryNotice() is {} drought
        if(tomorrow&&WetNotice() is {} soaked)Note(soaked,BulletinKind.Supply,"chain");  // ↳ Ruft Note auf, falls tomorrow&&WetNotice() is {} soaked
        if(tomorrow&&FrostNotice() is {} frost)Note(frost,BulletinKind.Warning,"chain");  // ↳ Ruft Note auf, falls tomorrow&&FrostNotice() is {} frost
        // Hitze und Gewitter führen in ihre eigene Kette, auch wenn Trockenheit, Nässe oder Frost vorn stehen.
        if(tomorrow&&HeatNotice() is {} heat)Note(heat,BulletinKind.Warning,"chain_heat");  // ↳ Ruft Note auf, falls tomorrow&&HeatNotice() is {} heat
        if(tomorrow&&DownpourNotice() is {} storm)Note(storm.Text,storm.Kind,"chain_downpour");  // ↳ Ruft Note auf, falls tomorrow&&DownpourNotice() is {} storm
        if(tomorrow&&SupplyNews() is {} supply)Note(supply,BulletinKind.Market,"supplies",Market.Id);  // ↳ Ruft Note auf, falls tomorrow&&SupplyNews() is {} supply
        if(tomorrow)foreach(var offer in OfferNews())Note(offer,BulletinKind.Market,"supplies",Market.Id);  // ↳ Führt den Zweig aus, wenn tomorrow
        if(tomorrow)foreach(var held in PreorderNews())Note(held,BulletinKind.Market,"supplies",Market.Id);  // ↳ Führt den Zweig aus, wenn tomorrow
        if(tomorrow)foreach(var last in ReturnNews())Note(last,BulletinKind.Market,"receipt",Market.Id);  // ↳ Führt den Zweig aus, wenn tomorrow
        if(tomorrow&&CreditWarning() is {} credit)Note(credit,BulletinKind.Warning,"bank");  // ↳ Ruft Note auf, falls tomorrow&&CreditWarning() is {} credit
        if(tomorrow&&PrizeNotice() is {} prize)Note(prize,BulletinKind.Honour,"chronicle");  // ↳ Sonderpreis am Vorabend der Schau (BP-094.21), vor der Ankündigung, damit sie oben steht.
        if(tomorrow&&EventNotice() is {} village)Note(village,BulletinKind.Market,"events");  // ↳ Markttag und Wanderhändler am Vortag und am ersten Tag (BP-088).
        if(tomorrow&&ProjectNotice() is {} project)Note(project,BulletinKind.Market,"projekt");  // ↳ Aufruf, letzter Bautag und Einweihung eines Dorfprojekts kommen wie die Dorftermine als Karte und führen ins Fenster „Dorfprojekt“ (BP-088.05).
        if(tomorrow&&ShowNotice() is {} show)Note(show,BulletinKind.Honour,"chronicle");  // ↳ Ruft Note auf, falls tomorrow&&ShowNotice() is {} show
        // Vor der Jahresseite eingetragen, damit am Neujahrsmorgen zuerst die Jahresseite und danach der Frühling erscheint.
        if(newSeason)Note(SeasonNotice(),BulletinKind.Market,"season");  // ↳ Saisonware und Fachmarkt zur neuen Jahreszeit in der Hofpost.
        foreach(var progress in ProgressNews())Note(progress,BulletinKind.Honour,"skills");  // ↳ Neue Fertigkeitsstufen und Freischaltungen je einmal, ihre Karten folgen auf Rang und Auszeichnungen.
        if(tomorrow)foreach(var birthday in FriendNews())Note(birthday.Text,BulletinKind.Farm,"friends",birthday.Site);  // ↳ Bekannte Geburtstage heute und morgen führen zur Freundschaftsseite der Person
        if(S.Chronicle is {} annals){  // ↳ Führt den Zweig aus, wenn S.Chronicle is {} annals
            foreach(var entry in annals.Judged.Skip(before.Shows))Note(ShowResult(entry),BulletinKind.Honour,"chronicle");  // ↳ Verarbeitet jedes entry aus annals.Judged.Skip(before.Shows)
            if(now.Pages>before.Pages&&annals.Years.Count>0)  // ↳ Ruft Note auf, falls now.Pages>before.Pages&&annals.Years…
                Note($"Jahr {annals.Years[^1].Year} abgeschlossen · {PageText(annals.Years[^1])} Die Jahresseite steht in der Hofchronik.",BulletinKind.Honour,"chronicle");  // ↳ Ruft Note auf
            if(now.Honours>before.Honours){  // ↳ Führt den Zweig aus, wenn now.Honours>before.Honours
                int points=annals.Honours.Take(before.Honours).Sum(h=>HonourBook.ById[h.Id].Points),rank=HonourBook.Rank(points);  // ↳ Legt points, rank vom Typ int an
                foreach(var h in annals.Honours.Skip(before.Honours)){  // ↳ Verarbeitet jedes h aus annals.Honours.Skip(before.Honours)
                    var def=HonourBook.ById[h.Id];  // ↳ Initialisiert def mit HonourBook.ById[h.Id]
                    points+=def.Points;  // ↳ Ergänzt points um def.Points
                    Note($"Auszeichnung · {def.Title} · {def.Text} Ansehen {points}.",BulletinKind.Honour,"chronicle");  // ↳ Ruft Note auf
                }  // ↳ Ende von Schleife über annals.Honours.Skip(before…
                if(HonourBook.Rank(points) is var reached&&reached>rank)  // ↳ Ruft Note auf, falls HonourBook.Rank(points) is var…
                    Note(RankNote(reached,points),BulletinKind.Honour,"chronicle");  // ↳ Meldet den Rang samt den Gästen, die ab dem nächsten Lohnabend kommen.
            }  // ↳ Ende von Bedingung now.Honours>before.Honours
        }  // ↳ Ende von Bedingung S.Chronicle is {} annals
        foreach(var story in StoryNews(before.Story,now.Story))Note(story,BulletinKind.Honour,"story");  // ↳ Briefe und Dank der Talgeschichte (BP-094.14).
        Settle();  // ↳ Ruft Settle auf
        return latest;  // ↳ Liefert latest
    }  // ↳ Ende von Observe
    // Hinweise auf eine Lage am Hof gelten als gelesen, sobald die Lage vorbei ist: gegossen, geerntet, verkauft
    // oder zum ersten Mal gesät. Der Eintrag bleibt im Verlauf. Auszeichnungen, Warnungen und neue Möglichkeiten bleiben ungelesen.
    static bool Passing(Bulletin n)=>n is {Kind:BulletinKind.Harvest,Path:"harvest"} or {Kind:BulletinKind.Supply,Path:"water"} or  // ↳ Passing liefert n is {Kind:BulletinKind.Harvest…
        {Kind:BulletinKind.Market,Path:"stock"} or {Kind:BulletinKind.Discovery,Path:"sow"};  // ↳ Beginn von Passing
    void Settle(){  // ↳ Definiert die Aktion Settle
        var notes=pendingNotes??S.Guide?.Notes;  // ↳ Initialisiert notes mit pendingNotes oder ersatzweise S.Guide?.Notes
        if(notes==null)return;  // ↳ Beendet den Aufruf, falls notes==null
        for(int i=0;i<notes.Count;i++)  // ↳ Wiederholt den Schritt, solange i<notes.Count
            if(notes[i] is {Read:false} n&&Passing(n)&&!StillCurrent(n))notes[i]=n with{Read=true};  // ↳ Setzt notes[i] auf eine Kopie von n mit angepassten Werten, falls notes[i] is {Read:false} n&&Passing(n…
    }  // ↳ Ende von Settle
}  // ↳ Ende von Valley
