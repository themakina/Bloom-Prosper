using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The farm chronicle is a view of the paused ledger. Every figure comes from the
// core. Nothing in this window books, awards or changes an entry.
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int chronicleTab,honourChoice,honourPage,chroniclePage,chronicleYear,yearPage,chronicleShown,showChoice,sealPage;  // ↳ Legt chronicleTab, honourChoice, honourPage, chroniclePage, chronicleYear, yearPage, chronicleShown, showChoice, sealPage vom Typ int an
    int menuOrigin;  // ↳ Die Rückkehr gilt der ursprünglich gewählten Zeile, auch nach Blättern auf der Karte.
    internal int VisibleMealLine=>menuOpen?innLine:0;  // ↳ Macht die angezeigte Liniennummer für den Bedienvergleich prüfbar.
    void OpenMealRow(int line){  // ↳ Öffnet die Speisekarte innerhalb des bereits geöffneten Hofbuchs.
        if(V.InnLetter(line)?.FinishedName==null)return;  // ↳ Zeigt bei einem ungültigen Verweis kein fremdes Gericht.
        chronicleTab=ShowTab;showLot=0;SelectInn(line);  // ↳ Behält Suchbegriff, Jahresfilter und Seite der Chronik bei.
        menuOrigin=line;menuOpen=true;  // ↳ Eine andere Kartenseite ändert diesen Rückweg nicht.
    }  // ↳ Ende der Auswahl aus der Chronik.
    bool menuOpen;  // ↳ Die gewählte Seite lebt nur im Fenster.
    internal string InnDish {get;private set;}="";  // ↳ Der angezeigte Name steht auch der echten Bedienprobe zur Verfügung.
    bool wishOpen;  // ↳ Die Auswahl für eine weitere Erbse gehört nur zum angezeigten Gericht.
    internal string InnWish {get;private set;}="";  // ↳ Zeigt die offene Frist oder den tatsächlichen Tag der erneuten Übergabe.
    void MenuPage(int line,bool wish=false){  // ↳ Wechselt zwischen Speisekarte und Sortenwunsch ohne den Chronikursprung zu verlieren.
        SelectInn(line);menuOpen=true;wishOpen=wish;  // ↳ Verwirft die vorige Chargenwahl auch bei zwei gleichnamigen Suppen.
    }  // ↳ Ende des Seitenwechsels.
    void OpenInnMenu(int line){  // ↳ Gasthaus, Erinnerung und abgeschlossener Brief führen zum selben Gericht.
        if(menuOrigin!=0)SelectInn(line);else ReturnToInn(line);  // ↳ Ein Umweg über den Brief erhält den Rückweg zur ursprünglichen Chronikzeile.
        menuOpen=true;  // ↳ Ohne vorherige Zeilenwahl gelten die bisherigen Einstiege der Karte.
    }  // ↳ Ende des Einstiegs in die Karte.
    void MenuBoard(){  // ↳ Zeigt jede dauerhaft aufgenommene Sorte auf ihrer eigenen Seite.
        var meals=V.InnMenu().ToArray();int page=Array.FindIndex(meals,m=>m.Line==innLine);  // ↳ Neue Gerichte verdrängen ältere nicht.
        if(page<0){SelectInn(0);ShowBoard();return;}  // ↳ Ein Hofwechsel darf kein fremdes Gericht auswählen.
        var meal=meals[page];  // ↳ Ordnet die gefundene Seite der laufenden Auswahl zu.
        bool open=meal.RepeatOpen(F);  // ↳ Nur der Kern entscheidet über das Folgefenster und die Erfüllung.
        if(wishOpen&&!open)MenuPage(meal.Line);  // ↳ Nach Fristende oder Übergabe keine alte Fahrt mehr anbieten.
        InnDish=meal.Dish;  // ↳ Auch nach einer automatischen Rückkehr gilt der damalige Sortenname.
        InnWish=open?$"Sortenwunsch bis Tag {meal.RepeatUntil(F)}":meal.RepeatDay>0?$"Sortenwunsch erfüllt an Tag {meal.RepeatDay}":"";  // ↳ Die ursprünglichen zwei Liefertage bleiben unverändert.
        if(wishOpen){WishBoard(meal);return;}  // ↳ Stellt für Preis, Lagerort und Vertragswarnung die ganze Seite bereit.
        PageBar("Speisekarte",546,199,546,meals.Length,page,1,n=>MenuPage(meals[n].Line));  // ↳ Wählt anhand der Linie statt des möglicherweise gleichen Namens.
        Button(1188,197,252,42,"Zum Gasthaus",()=>App.Inspect(S.Sites.First(b=>b.Kind=="inn").Id,true),size:17,control:"Karte Gasthaus");  // ↳ Die Hausansicht bleibt direkt erreichbar.
        Box(546,260,894,383,Pine,19);  // ↳ Reserviert eine eigene Lesefläche für das Gericht.
        T("GASTHAUS  ·  "+Valley.Content.Buyers["inn"].Name,586,306,814,18,Ochre);  // ↳ Der Betrieb kann anders heißen als die Figur am Eingang.
        Icon("peasoup",655,395,118);  // ↳ Lässt unter dem Gericht Platz für die belegten Liefertage.
        Hint(InnDish,749,370,637,Milk,25,35);  // ↳ Gibt längeren Sortennamen zwei Zeilen.
        T($"{V.ShowName(meal.ShowDay)} · Tag {meal.ShowDay} · Linie {meal.Line}",586,484,814,19,Sub);  // ↳ Unterscheidet gleichnamige Gerichte auch bei einem offenen Wunsch.
        T($"Geliefert an Tag {meal.FirstDay} und Tag {meal.SecondDay} · seither auf der Karte",586,522,814,18,Milk);  // ↳ Kennzeichnet ausschließlich die beiden ursprünglichen Übergaben.
        if(open){  // ↳ Öffnet zunächst nur eine unverbindliche Ansicht für die passende Erbsenlinie.
            T(InnWish,586,577,526,18,Ochre,false,true);  // ↳ Nennt den letzten möglichen Tag vor der Auswahl.
            T("1 Erbse · freiwillig, ohne Strafe",586,609,526,17,Milk);  // ↳ Eine nicht erfüllte Bitte erzeugt keine Kosten.
            Button(1130,570,270,46,"Sortenwunsch",()=>{  // ↳ Bindet den Klick an die gezeigte Karte und die konkrete Linie.
                if(innLine!=meal.Line||V.InnLetter(meal.Line)!=meal||!meal.RepeatOpen(F)){App.Tell("Prüfe die Speisekarte erneut.");return;}  // ↳ Verhindert den Wechsel mit einer inzwischen erledigten Bitte.
                MenuPage(meal.Line,true);  // ↳ Fordert weder eine Reservierung noch einen Versand an.
            },size:17,control:"Sortenwunsch",advice:"Prüfe freie Erbsen dieser Linie und den möglichen Erlös.");  // ↳ Kündigt den Vergleich vor jeder Lieferentscheidung an.
        }else if(InnWish!="")T(InnWish,586,587,814,18,Ochre,false,true);  // ↳ Nach der Lieferung bleibt ein Nachweis statt der Schaltfläche.
        Button(546,671,266,47,"Zum Brief",()=>SelectInn(meal.Line),size:17,control:"Karte Brief");  // ↳ Erzählt dieselbe Geschichte wie der ursprüngliche Brief.
        Button(829,671,278,47,"Zum Zuchtbuch",()=>OpenSeedBank("pea",meal.Line,tab:2),size:17,control:"Karte Zuchtbuch");  // ↳ Zeigt die Linie auch unter ihrem späteren Namen.
        Button(1124,671,316,47,"Zur Dorfschau",()=>SelectInn(0),size:17,control:"Karte Dorfschau");  // ↳ Kehrt ohne Buchung zurück.
    }  // ↳ Ende der Speisekarte.
    void WishBoard(InnInvitation meal){  // ↳ Trennt die freiwillige Folgelieferung vom abgeschlossenen Gasthausbrief.
        CurrentLetter(meal,true);  // ↳ Holt die zum aktuellen Hof und zur Linie passenden Lieferwege.
        T("Sortenwunsch · "+Valley.Content.Buyers["inn"].Name,546,218,620,23,Ink,false,true);  // ↳ Nennt den Empfänger der Dorfrunde.
        Button(1188,197,252,42,"Zur Speisekarte",()=>MenuPage(meal.Line),size:17,control:"Wunsch Speisekarte");  // ↳ Führt zum selben Gericht mit erhaltenem Chronikzugang zurück.
        Box(546,255,894,465,Leaf,16);  // ↳ Verwendet die Fläche des Gasthausbriefs für den Chargenvergleich.
        T(InnDish,573,295,838,22,Ink,false,true);  // ↳ Bewahrt den beim zweiten Liefertag gespeicherten Namen.
        T($"{InnWish} · Linie {meal.Line}",573,332,838,18,Green,false,true);  // ↳ Zeigt das Ende des Sommers und die verbindliche Herkunft.
        T("Wir hätten bis zum Ende des Sommers gern 1 Erbse dieser Linie.",573,373,838,17,Ink);  // ↳ Schon ein einzelnes Stück genügt.
        T("Freiwillig, ohne Vertrag und ohne Strafe. Nur die Übergabe zählt.",573,406,838,17,Ink);  // ↳ Das Öffnen und Prüfen hat keine wirtschaftliche Folge.
        T("Den Versand bestätigst du erst auf dem Ladeschein.",573,449,838,17,Fade);  // ↳ Die Wahl der Charge ist noch keine Freigabe.
        DrawLine(new(573,484),new(1411,484),Slate,1.5f);  // ↳ Trennt das Gericht vom wechselnden Lagerbestand.
        InnHarvest(meal,true);  // ↳ Vergleicht Preis, Ware und Vertragsfolgen auf dem gewohnten Weg.
        Button(573,643,198,46,"Zum Zuchtbuch",()=>OpenSeedBank("pea",meal.Line,tab:2),size:16,control:"Wunsch Zuchtbuch");  // ↳ Ermöglicht bei fehlender Ernte den Blick auf die richtige Linie.
    }  // ↳ Ende der Sortenanfrage.
    int innLine;  // ↳ Merkt sich nur die im Fenster gewählte Linie.
    bool declineInn;  // ↳ Eine Ablehnung benötigt einen zweiten bewussten Klick.
    internal string InnHint {get;private set;}="";  // ↳ Der sichtbare Fristtext dient zugleich der Bedienprobe.
    void SelectInn(int line){  // ↳ Die Auswahl verändert weder die Saatwahl noch das angeheftete Hofziel.
        menuOpen=wishOpen=false;InnDish=InnWish="";if(line==0)menuOrigin=0;  // ↳ Entfernt Namen und Frist der vorigen Karte beim Wechsel der Linie.
        innLine=line;declineInn=false;InnHint="";  // ↳ Beim Blättern verweist die Seite nur noch auf den gewählten Brief.
        innChoice=null;innQuote=null;InnBatch=0;InnContract="";  // ↳ Auch zwei gleichnamige Sorten haben unabhängige Chargen.
        innState=null;innPreview=null;InnBatches=[];innIndex=0;  // ↳ Beim Wechsel des Briefs die frühere Liste freigeben.
    }  // ↳ Ende des Ansichtswechsels.
    bool MissingInnDay(InnInvitation entry)=>entry.Active(F.Day)&&entry.Until==F.Day&&entry.Days<2&&(entry.Days==0||entry.FirstDay==F.Day);  // ↳ Am letzten Tag zählt eine erste Lieferung nicht zugleich als zweite.
    const string TooLateForDish="Heute endet die Einladung. Für zwei Liefertage ist es zu spät.";  // ↳ Die gewöhnliche Dorfrunde bleibt freiwillig möglich.
    InnInvitation? InnAtDoor(){  // ↳ Das Gebäude bevorzugt angenommene Wünsche mit kurzer Restfrist.
        InnInvitation? active=null,pending=null,last=null;  // ↳ Auch ein nicht mehr erfüllbarer Wunsch lässt sich am letzten Tag noch nachlesen.
        foreach(var entry in V.InnLetters){  // ↳ Ohne Wegsuche oder Lagersortierung über die wenigen Briefe gehen.
            if(entry.Pending){pending=entry;continue;}  // ↳ Von den unbeantworteten Briefen den jüngsten aufheben.
            if(entry.Days==2||!entry.Active(F.Day))continue;  // ↳ Erledigte, abgelaufene und abgelehnte Briefe nicht erneut anbieten.
            if(MissingInnDay(entry)){last??=entry;continue;}  // ↳ Ein noch erfüllbarer Wunsch geht vor.
            if(active==null||entry.Until<active.Until)active=entry;  // ↳ Bei gleicher Frist hat der frühere Schautag Vorrang.
        }  // ↳ Die Reihenfolge der Briefe selbst bleibt erhalten.
        return active??pending??last;  // ↳ Zum Blättern bleibt der gesamte Briefstapel erreichbar.
    }  // ↳ Ende der Auswahl am Gasthaus.
    void ReturnToInn(int line){  // ↳ Öffnet aus dem Zuchtbuch wieder genau diese Sorte.
        OpenChronicle(ShowTab);  // ↳ Stellt den normalen Hofbuchrahmen her.
        showChoice=ShowBook.Classes.ToList().FindIndex(c=>c.Key=="frucht");  // ↳ Beim Verlassen bleibt die passende Schauklasse aktiv.
        SelectInn(line);  // ↳ Erst nach dem Zurücksetzen des Fensters die Linie wählen.
    }  // ↳ Ende der Rückkehr zur Einladung.
    int showLot;  // ↳ Die Wahl gilt nur im geöffneten Fenster und verweist immer auf die tatsächliche Chargen-ID.
    bool showField;  // ↳ Unterseite mit Mitbewerbern und Sonderpreis der gewählten Klasse (BP-094.21), nur im geöffneten Fenster.
    // Zuletzt gezeigte Zeilen der Unterseite und Zeile des Sonderpreises, für die Bedienprobe (BP-094.21).
    internal (string[] Rows,string Prize) FieldView {get;private set;}=([],"");  // ↳ Leer, solange die Unterseite nicht gezeichnet wurde.
    internal string JuryText {get;private set;}="";  // ↳ Zuletzt gezeigtes Urteil der Jury unter der Wertung, auch für die Bedienprobe (BP-094.20).
    string chronicleQuery="";  // ↳ Initialisiert chronicleQuery mit ""
    // Read by the client probe.
    internal (int Tab,string Track,int Lines,int Year) ChronicleView=>  // ↳ ChronicleView liefert (chronicleTab,HonourBook.Tracks[Math.Clamp…
        (chronicleTab,HonourBook.Tracks[Math.Clamp(honourChoice,0,HonourBook.Tracks.Count-1)].Key,chronicleShown,chronicleYear);  // ↳ Ergänzt die Deklaration von ChronicleView
    internal (int Page,string Class) ShowView=>(honourPage,ShowBook.Classes[Math.Clamp(showChoice,0,ShowBook.Classes.Count-1)].Key);  // ↳ ShowView liefert (honourPage,ShowBook.Classes[Math.Clamp…
    static readonly string[] chronicleTabs=["Auszeichnungen","Chronik","Jahre","Stammkunden","Dorfschau","Schwerpunkte","Fertigkeiten"];  // ↳ Sieben Reiter, der letzte zeigt Fertigkeiten und Freischaltungen (BP-056.08, BP-094.07).
    static readonly Color Leaf=new("e6eee7");  // ↳ Initialisiert Leaf mit eine neue Instanz mit ("e6eee7")
    // Two columns of nine fit beside the tiers of the chosen track.
    const int TracksPerPage=18,ShowTab=4,FocusTab=5;  // ↳ Legt TracksPerPage, ShowTab, FocusTab vom Typ int an
    // The longest name of a track fits beside its count of tiers at this size.
    const int TrackNameWidth=152,TrackNameSize=15;  // ↳ Legt TrackNameWidth, TrackNameSize vom Typ int an

    void ResetChronicle(){  // ↳ Definiert die Aktion ResetChronicle
        showLot=0;  // ↳ Beim erneuten Öffnen oder Wechseln beginnt die Schau mit den Empfehlungen.
        showField=false;  // ↳ Auch ohne die Unterseite der Mitbewerber.
        SelectInn(0);  // ↳ Startet den Reiter ohne eine alte Entscheidung im Vordergrund.
        chronicleTab=honourChoice=honourPage=chroniclePage=chronicleYear=yearPage=chronicleShown=showChoice=sealPage=0;chronicleQuery="";  // ↳ Setzt chronicleTab auf honourChoice=honourPage=chroniclePage…
        unlockChoice=0;  // ↳ Ein anderer Hof beginnt bei der ersten Freischaltung.
    }  // ↳ Ende von ResetChronicle
    void OpenChronicle(int tab=0,string honour=""){  // ↳ Definiert die Aktion OpenChronicle
        OpenReview(ChronicleTab);  // ↳ Ruft OpenReview mit ChronicleTab auf
        showLot=0;  // ↳ Beim erneuten Öffnen oder Wechseln beginnt die Schau mit den Empfehlungen.
        showField=false;  // ↳ Auch ohne die Unterseite der Mitbewerber.
        SelectInn(0);  // ↳ Startet den Reiter ohne eine alte Entscheidung im Vordergrund.
        chronicleTab=tab;memoryShown=false;  // ↳ Setzt chronicleTab auf tab, die Stammkunden beginnen mit der Treue.
        if(HonourBook.ById.TryGetValue(honour,out var def)){  // ↳ Führt den Zweig aus, wenn HonourBook.ById.TryGetValue(honour,out…
            honourChoice=Math.Max(0,HonourBook.Tracks.ToList().IndexOf(def.Track));  // ↳ Setzt honourChoice auf den größeren Wert aus (0,HonourBook.Tracks.ToList().IndexOf(def…
            honourPage=honourChoice/TracksPerPage;  // ↳ Setzt honourPage auf honourChoice/TracksPerPage
        }  // ↳ Ende von Bedingung HonourBook.ById.TryGetValue…
    }  // ↳ Ende von OpenChronicle
    // A notice leads to the page that holds its entry.
    internal void OpenChronicle(Bulletin note){  // ↳ Definiert die Aktion OpenChronicle
        if(note.Path=="story"&&V.StoryOn){OpenStory(StoryNoteChapter(note,V));return;}  // ↳ Brief, Dank und Kapitelende der Talgeschichte führen zu ihrem Kapitel, an seiner Stelle in der Folge dieses Hofs.
        var (head,title,_)=HonourNote(note);  // ↳ Setzt var (head,title,_) auf HonourNote(note)
        if(note.Path==AlbumBook.Topic){OpenAlbum(note,title);return;}  // ↳ Die Meldung am Abend führt zum neuen Erzeugnis im Sammelbuch (BP-090.05).
        if(head=="Speisekarte"&&title.StartsWith("Linie ")&&int.TryParse(title.AsSpan(6),out int line)&&V.InnLetter(line)?.FinishedName!=null){OpenInnMenu(line);return;}  // ↳ Der Frühlingsgruß öffnet die zugehörige Karte, auch bei umbenannter Sorte.
        if(head is "Fertigkeit" or "Freigeschaltet"){OpenSkills(title);return;}  // ↳ Stufen und Freischaltungen führen zum Reiter Fertigkeiten mit ihrer Zeile.
        if(head=="Dorfschau")OpenChronicle(ShowTab);  // ↳ Ruft OpenChronicle mit ShowTab auf, falls head=="Dorfschau"
        else if(head=="Auszeichnung"&&HonourBook.All.FirstOrDefault(h=>h.Title==title) is {} def)OpenChronicle(0,def.Id);  // ↳ Sonst gilt die Bedingung head=="Auszeichnung"&&HonourBook.All…
        else OpenChronicle(title.StartsWith("Jahr ")?2:0);  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von OpenChronicle
    // Headline, title and body of a chronicle notice. The catalogue guarantees titles without separators.
    static (string Head,string Title,string Body) HonourNote(Bulletin note){  // ↳ Definiert HonourNote mit Rückgabetyp (string Head,string Title,string Body)
        var part=note.Text.Split(" · ",3);  // ↳ Initialisiert part mit note.Text.Split(" · ",3)
        if(part.Length==3&&part[0] is "Auszeichnung" or "Neuer Rang" or "Dorfschau" or "Speisekarte" or "Talgeschichte" or "Anliegen erfüllt" or "Fertigkeit" or "Freigeschaltet" or "Meisterbrief" or "Sammelbuch")return (part[0],part[1],part[2]);  // ↳ Auch bei der Speisekarte bleibt die Liniennummer getrennt vom frei gewählten Sortennamen. Talgeschichte und Dank halten Kapitel oder Anliegen getrennt vom Text.
        return part.Length>1?("Hofchronik",part[0],note.Text[(part[0].Length+3)..]):("Hofchronik",noticeNames[(int)note.Kind],note.Text);  // ↳ Liefert je nach part.Length>1 entweder ("Hofchronik"… oder ("Hofchronik"…
    }  // ↳ Ende von HonourNote
    // What a chronicle card shows below its title: the entry and where the farm stands with it.
    (string Body,string Line) HonourCard((string Head,string Title,string Body) entry){  // ↳ Definiert HonourCard mit Rückgabetyp (string Body,string Line)
        var fame=V.Standing();  // ↳ Initialisiert fame mit V.Standing()
        if(entry.Head=="Auszeichnung"&&HonourBook.All.FirstOrDefault(h=>h.Title==entry.Title) is {} def)  // ↳ Liefert (def.Text,$"+{def.Points} Ansehen · {fame…, falls entry.Head=="Auszeichnung"&&HonourBook…
            return (def.Text,$"+{def.Points} Ansehen   ·   {fame.Title}   ·   {fame.Points} von {HonourBook.Total}");  // ↳ Liefert (def.Text,$"+{def.Points} Ansehen · {fame…
        if(entry.Head=="Neuer Rang")  // ↳ Liefert (entry.Body,fame.Ceiling==0?"Höchster Rang…, falls entry.Head=="Neuer Rang"
            return (entry.Body,fame.Ceiling==0?"Höchster Rang im Tal":$"Nächster Rang   ·   {fame.Next} ab {fame.Ceiling} Ansehen");  // ↳ Liefert (entry.Body,fame.Ceiling==0?"Höchster Rang…
        if(entry.Head=="Speisekarte")return (entry.Body,"Die Speisekarte führt zum Brief und zur Sorte im Zuchtbuch.");  // ↳ Der Gruß enthält keine neue Auszeichnung oder Zahlung.
        if(entry.Head is "Talgeschichte" or "Anliegen erfüllt")return (entry.Body,V.StoryLine());  // ↳ Brief, Dank oder Kapitelende mit dem heutigen Stand der Geschichte.
        if(entry.Head=="Fertigkeit"&&V.Skills().FirstOrDefault(s=>entry.Title.StartsWith(s.Field.Name+" Stufe ",StringComparison.Ordinal)) is {} skill)  // ↳ Neue Stufe: Erfahrung und nächste Schwelle.
            return (entry.Body,skill.Ceiling==0?$"{skill.Points} Erfahrung   ·   höchste Stufe":$"{skill.Points} Erfahrung   ·   Stufe {skill.Level+1} ab {skill.Ceiling}");  // ↳ Die Karte zeigt den Stand von jetzt.
        if(entry.Head=="Freigeschaltet"&&Array.Find(SkillBook.Unlocks,u=>u.Title==entry.Title) is {} unlock)  // ↳ Freischaltung: Nutzen und Ort, der Grund steht in der Übersicht.
            return (unlock.Benefit,$"Zu finden unter {unlock.Where}");  // ↳ Passt in die zwei Zeilen der Karte.
        if(entry.Head=="Meisterbrief")return (entry.Body,V.MasterLine());  // ↳ Brief des Dorfrats mit den Punkten von heute oder dem Titel (BP-094.15).
        if(entry.Head=="Sammelbuch")return (entry.Body,V.AlbumLine());  // ↳ Neue Erzeugnisse des Tages mit dem Stand des Sammelbuchs von heute (BP-090.05).
        if(entry.Head=="Dorfschau")  // ↳ Liefert (entry.Body,V.ShowMedals() is {Entries:>0}…, falls entry.Head=="Dorfschau"
            return (entry.Body,V.ShowMedals() is {Entries:>0} won?$"{won.Gold} Gold   ·   {won.Silver} Silber   ·   {won.Bronze} Bronze":"Bronze ab 55, Silber ab 70, Gold ab 85 Punkten");  // ↳ Liefert (entry.Body,V.ShowMedals() is {Entries:>0}…
        if(entry.Title.Split(' ') is ["Jahr",var number,..]&&int.TryParse(number,out int year)&&V.Annals.Years.Find(y=>y.Year==year) is {} p)  // ↳ Liefert ($"{p.Harvest} Stück geerntet · {p.Sold}…, falls entry.Title.Split(' ') is ["Jahr",var…
            return ($"{Measures.Count(p.Harvest)} Stück geerntet   ·   {Measures.Count(p.Sold)} verkauft   ·   Ergebnis {Cash(p.Result)}",  // ↳ Jahressummen mit Tausenderpunkt (BP-105).
                p.Crop==""?"Die Jahresseite steht in der Hofchronik":$"Kultur des Jahres   ·   {Product(p.Crop)} mit {Measures.Count(p.CropUnits)} Stück");  // ↳ Übergibt p.Crop==""?"Die Jahresseite steht in der…
        return (entry.Body,$"{fame.Title}   ·   Ansehen {fame.Points} von {HonourBook.Total}");  // ↳ Liefert (entry.Body,$"{fame.Title} · Ansehen {fame…
    }  // ↳ Ende von HonourCard
    const int ChronicleRows=7;  // ↳ Anzeige, Seitenwechsel und Rückkehr haben dieselbe Seitengröße.
    void ChronicleSection(int tab){  // ↳ Öffnet einen Bereich der Hofchronik.
        int origin=tab==1?menuOrigin:0;  // ↳ Bewahrt das Ziel nur bei direkter Rückkehr zur Chronik.
        showLot=0;  // ↳ Beim erneuten Öffnen oder Wechseln beginnt die Schau mit den Empfehlungen.
        showField=false;  // ↳ Auch ohne die Unterseite der Mitbewerber.
        SelectInn(0);  // ↳ Startet den Reiter ohne eine alte Entscheidung im Vordergrund.
        chronicleTab=tab;chroniclePage=yearPage=sealPage=0;memoryShown=false;  // ↳ Neue Abschnitte beginnen auf der ersten Seite, die Stammkunden mit der Treue.
        if(origin>0){  // ↳ Nur der Rückweg von einer angewählten Gasthauszeile benötigt die erneute Suche.
            var rows=V.ChronicleLines(chronicleQuery,chronicleYear);  // ↳ Der aktuelle Filter bestimmt die heute gültige Reihenfolge.
            for(int i=0;i<rows.Count;i++)if(rows[i].InnLine==origin){chroniclePage=i/ChronicleRows;break;}  // ↳ Ohne Treffer bleibt die erste gültige Seite sichtbar.
        }  // ↳ Ende der Rückkehr.
    }  // ↳ Ende von ChronicleSection
    internal string ChronicleSelection {get;private set;}="";  // ↳ Die Bedienprobe vergleicht die sichtbare Auslese mit der tatsächlichen Saatgewinnung.
    void ChronicleWindow(){  // ↳ Definiert die Aktion ChronicleWindow
        var fame=V.Standing();  // ↳ Initialisiert fame mit V.Standing()
        var book=V.Annals;  // ↳ Initialisiert book mit V.Annals
        var tracks=V.HonourTracks();  // ↳ Initialisiert tracks mit V.HonourTracks()
        Modal(123,51,1354,766,$"{S.Village}     /     Tag {F.Day}     /     Jahr {F.Year}","Hofchronik");  // ↳ Ruft Modal auf
        ReturnButton(1081,58);  // ↳ Ruft ReturnButton auf
        // Sieben Abschnitte neben dem Titel. Jede Beschriftung behält 13 Pixel Rand je Seite, so passt der Rückweg zum Hofbuch vor das Schließen.
        int[] xs=[350,516,613,689,840,957,1107],ws=[158,89,68,143,109,142,124];  // ↳ Lage und Breite der Reiter, je 8 Pixel Abstand.
        for(int i=0;i<chronicleTabs.Length;i++){  // ↳ Wiederholt den Schritt, solange i<chronicleTabs.Length
            int tab=i;  // ↳ Initialisiert tab mit i
            TabButton(xs[i],96,ws[i],42,chronicleTabs[i],()=>ChronicleSection(tab),chronicleTab==i,size:17);  // ↳ Ruft TabButton auf
        }  // ↳ Ende von Zählschleife
        LinkButton(1239,96,146,42,"Zum Hofbuch",()=>OpenReview(0),size:17);  // ↳ Rückweg rechts neben den Reitern, breit genug für den Rückpfeil, 16 Punkte vor dem Schließen (BP-105.04).
        Box(155,183,347,537,Pine,18);  // ↳ Ruft Box auf
        T("ANSEHEN",178,217,294,16,Sub);  // ↳ Zeichnet den Text „ANSEHEN“
        if(V.StoryOn)LinkButton(338,200,142,34,"Talgeschichte",()=>OpenStory(),dark:true,size:15,control:"Talgeschichte",advice:V.StoryLine());  // ↳ Weg zu Kapiteln und Anliegen, deren Erfüllung Ansehen bringt.
        T(fame.Points.ToString(),178,263,150,38,Milk,false,true);  // ↳ Ruft T auf
        T($"von {HonourBook.Total}",330,270,150,16,Sub,false,false,true);  // ↳ Ruft T auf
        T(fame.Title,178,312,302,23,Ochre,false,true);  // ↳ Ruft T auf
        Meter(178,336,302,fame.Ceiling==0?1:(double)(fame.Points-fame.Floor)/(fame.Ceiling-fame.Floor),Ochre,true);  // ↳ Ruft Meter auf
        T(fame.Ceiling==0?"Höchster Rang erreicht":$"Nächster Rang   ·   {fame.Next} ab {fame.Ceiling}",178,362,302,15,Sub);  // ↳ Ruft T auf
        void Row(int y,string label,string value){  // ↳ Definiert die lokale Funktion Row
            T(label,178,y,190,17,Sub);T(value,341,y,139,17,Milk,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Row
        ChronicleSelection=$"1 von {Genome.PoolAt(fame.Rank)}";  // ↳ Dieselbe Rangstaffel wie in der Saatgutbank, direkt aus dem angezeigten Ansehen.
        Row(392,"Zuchtauslese",ChronicleSelection);  // ↳ Nur bei aktiver Auslese bleibt der beste Nachkomme im Saatgut.
        Row(418,"Auszeichnungen",$"{fame.Honours} von {fame.Total}");  // ↳ Ruft Row auf
        Row(444,"Volle Jahre",book.Years.Count.ToString());  // ↳ Ruft Row auf
        Row(470,"Stammkunden",$"{V.Buyers.Count(a=>V.PatronOf(a.Id)?.Tier(F.Day)>=2)} von {V.Buyers.Count()}");  // ↳ Ruft Row auf
        Row(496,"Medaillen",V.ShowMedals().Medals.ToString());  // ↳ Ruft Row auf
        Row(522,"Chronik seit",$"Tag {book.Since}");  // ↳ Ruft Row auf
        T("NÄCHSTES ZIEL",178,562,302,15,Ochre);  // ↳ Zeichnet den Text „NÄCHSTES ZIEL“
        // Rechts neben dem nächsten Ziel der Weg ins Sammelbuch, wie die Talgeschichte neben dem Ansehen. Für einen achten Reiter ist neben dem Titel kein Platz (BP-090.05).
        LinkButton(338,545,142,34,"Sammelbuch",()=>OpenAlbum(),dark:true,size:15,control:"Sammelbuch",advice:V.AlbumLine());  // ↳ Öffnet das Sammelbuch beim ersten Abschnitt, der Zeiger nennt den Stand.
        if(tracks.Where(t=>t.Next!=null).MaxBy(t=>t.Progress) is {Next:{} next} goal){  // ↳ Führt den Zweig aus, wenn tracks.Where(t=>t.Next!=null).MaxBy(t=>t…
            T(next.Title,178,593,302,19,Milk,false,true);  // ↳ Ruft T auf
            T(goal.Track.Aim(goal.Value,next.Need),178,621,302,15,Sub);  // ↳ Ruft T auf
            Meter(178,641,302,goal.Progress,Mint,true);  // ↳ Ruft Meter auf
        }else T("Alle Auszeichnungen eingetragen",178,593,302,18,Milk,false,true);  // ↳ Ende von Bedingung tracks.Where(t=>t.Next!=null)…
        if(menuOrigin>0)Button(178,663,300,42,"Zurück zur Chronik",()=>ChronicleSection(1),dark:true,size:16,control:"Karte Chronik");  // ↳ Führt auch nach Blättern oder dem Aufruf des Briefs zur ausgewählten Zeile.
        else if(chronicleTab==ShowTab&&V.InnLetters.Count>0&&innLine==0){  // ↳ Der übliche Zugang zu allen Briefen bleibt erhalten.
            var letter=V.InnLetters.LastOrDefault(x=>x.Pending)??V.InnLetters[^1];  // ↳ Eine offene Einladung hat beim Einstieg Vorrang.
            Button(178,663,300,42,letter.Pending?"Einladung vom Gasthaus":"Gasthaus · Einladungen",()=>{showLot=0;SelectInn(letter.Line);},dark:true,size:16,control:"Gasthausbriefe");  // ↳ Bietet die Briefe im bestehenden Schaufenster an.
        }else if(chronicleTab==3&&V.MemoryOn)Button(178,663,300,42,memoryShown?"Treue der Haushalte":"Erinnerungen im Tal",()=>memoryShown=!memoryShown,dark:true,size:16,control:"Erinnerungen",  // ↳ Umschalter im Reiter Stammkunden (BP-083.05).
            advice:memoryShown?"Kauftage, Vertrauen und Treueaufschlag je Haushalt.":"Was Haushalte und Betriebe vom Hof in Erinnerung behalten und was daraus heute folgt.");  // ↳ Nennt die andere Ansicht.
        else Hint(Valley.GuestText(fame.Rank),178,678,300,Sub,15,20);  // ↳ Ohne Briefe nennt die Spalte, was der Rang den Haushalten bringt (Gäste im Tal).
        // Wege zu Hofkasse und Haushalten sind Verweise ↗ wie im übrigen Hofbuch, keine Platten (BP-105.05).
        LinkButton(155,738,166,45,"Hofkasse",()=>OpenFinance());  // ↳ Verweis zur Hofkasse.
        LinkButton(331,738,171,45,"Haushalte",()=>OpenFreight(4));  // ↳ Verweis zu den Haushalten im Dorf.
        switch(chronicleTab){  // ↳ Wählt den Fall für chronicleTab
            case 1:ChronicleList();break;  // ↳ Behandelt den Wert 1
            case 2:YearBook(book);break;  // ↳ Behandelt den Wert 2
            case 3:if(MemoryShown)MemoryBoard();else PatronBoard();break;  // ↳ Treue der Haushalte oder Erinnerungen im Tal (BP-083.05).
            case ShowTab:if(menuOpen)MenuBoard();else if(innLine!=0)InnBoard();else ShowBoard();break;  // ↳ Hält die drei Wege unter derselben Schauklasse zusammen.
            case FocusTab:FocusBoard();break;  // ↳ Behandelt den Wert FocusTab
            case SkillTab:SkillBoard();break;  // ↳ Fertigkeiten und Freischaltungen.
            default:HonourBoard(tracks,book);break;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für chronicleTab
    }  // ↳ Ende von ChronicleWindow

    // Every name, title and text of the catalogue at its place on the board and in the left
    // column, measured with the fonts of the page at their set size. Returns the first text
    // that would have to be shrunk or cut, with the track or tier it belongs to.
    internal string HonourMisfit(){  // ↳ Definiert HonourMisfit mit Rückgabetyp string
        string found="";  // ↳ Initialisiert found mit ""
        void Fit(string owner,string text,int width,int size,bool serif=false){  // ↳ Definiert die lokale Funktion Fit
            if(found==""&&(serif?display:Body).GetStringSize(text,fontSize:size).X>width)found=$"{owner} · {text}";  // ↳ Setzt found auf $"{owner} · {text}", falls found==""&&(serif?display:Body)…
        }  // ↳ Ende von Fit
        foreach(var t in HonourBook.Tracks){  // ↳ Verarbeitet jedes t aus HonourBook.Tracks
            var tiers=HonourBook.ByTrack[t.Key];  // ↳ Initialisiert tiers mit HonourBook.ByTrack[t.Key]
            Fit(t.Key,t.Name,TrackNameWidth,TrackNameSize,true);Fit(t.Key,t.Name.ToUpperInvariant(),250,15);Fit(t.Key,t.Show(tiers[^1].Need),392,27,true);  // ↳ Ruft Fit auf
            foreach(var def in tiers){  // ↳ Verarbeitet jedes def aus tiers
                Fit(def.Id,def.Title,280,17,true);Fit(def.Id,def.Title,302,19,true);Fit(def.Id,def.Text,358,14);  // ↳ Ruft Fit auf
                Fit(def.Id,$"Tag 9999   ·   Beleg {t.Show(def.Need)}",358,14);Fit(def.Id,$"Offen   ·   {t.Ratio(def.Need,def.Need)}",358,14);  // ↳ Ruft Fit auf
                Fit(def.Id,$"Nächste Stufe   ·   {t.Ratio(def.Need,def.Need)}",392,15);Fit(def.Id,t.Aim(def.Need,def.Need),302,15);Fit(def.Id,t.Aim(0,def.Need),302,15);  // ↳ Ruft Fit auf
            }  // ↳ Ende von Schleife über tiers
        }  // ↳ Ende von Schleife über HonourBook.Tracks
        // Gäste im Tal: der Satz der linken Spalte und die Meldung zum neuen Rang auf der Karte passen je in zwei Zeilen.
        for(int rank=0;rank<HonourBook.Ranks.Length&&found=="";rank++){  // ↳ Prüft jeden Rang, die Meldung mit dem höchsten möglichen Ansehen.
            if(Wrapped(Valley.GuestText(rank),300,15,3)>2)found="Gäste im Tal · "+Valley.GuestText(rank);  // ↳ Mehr als zwei Zeilen reichen bis an die Schaltflächen.
            string note=Valley.RankNote(rank,HonourBook.Total).Split(" · ",3)[2];  // ↳ Text unter dem Titel der Karte, wie in HonourNote.
            if(rank>0&&Wrapped(note,368,16,3)>2)found="Neuer Rang · "+note;  // ↳ Die Karte zeigt höchstens zwei Zeilen und kürzt sonst mit „…“.
        }  // ↳ Ende der Prüfung je Rang
        return found;  // ↳ Liefert found
    }  // ↳ Ende von HonourMisfit
    void HonourBoard(IReadOnlyList<TrackState> tracks,Chronicle book){  // ↳ Definiert die Aktion HonourBoard
        honourChoice=Math.Clamp(honourChoice,0,tracks.Count-1);  // ↳ Setzt honourChoice auf den begrenzten Wert aus (honourChoice,0,tracks.Count-1)
        honourPage=Math.Clamp(honourPage,0,(tracks.Count-1)/TracksPerPage);  // ↳ Setzt honourPage auf den begrenzten Wert aus (honourPage,0,(tracks.Count-1…
        PageBar("Wertungen",546,196,440,tracks.Count,honourPage,TracksPerPage,n=>honourPage=n);  // ↳ Ruft PageBar auf
        T($"{tracks.Sum(t=>t.Earned)} von {HonourBook.All.Count} Stufen eingetragen",1002,210,438,16,Green,false,false,true);  // ↳ Ruft T auf
        for(int i=honourPage*TracksPerPage;i<Math.Min(tracks.Count,(honourPage+1)*TracksPerPage);i++){  // ↳ Wiederholt den Schritt, solange i<Math.Min(tracks.Count,(honourPage+1…
            var t=tracks[i];  // ↳ Initialisiert t mit tracks[i]
            int pos=i,slot=i-honourPage*TracksPerPage,x=546+slot%2*224,y=236+slot/2*56;  // ↳ Legt pos, slot, x, y vom Typ int an
            bool active=i==honourChoice;  // ↳ Initialisiert active mit i==honourChoice
            // Wertungen sind eine Auswahl: gemeinsame Kachel mit Messingkontur für die gewählte.
            var ink=ChoiceCard(new(x,y,216,50),"Wertung "+t.Track.Key,()=>honourChoice=pos,active,radius:11);  // ↳ Initialisiert ink mit ChoiceCard(new(x,y,216,50),"Wertung "+t…
            T(t.Track.Name,x+13,y+17,TrackNameWidth,TrackNameSize,ink,false,true);  // ↳ Ruft T auf
            T($"{t.Earned} / {t.Tiers.Length}",x+168,y+17,36,15,active?Ochre:Mint,false,false,true);  // ↳ Ruft T auf
            Meter(x+13,y+34,190,t.Progress,t.Next==null?Ochre:Mint,true);  // ↳ Ruft Meter auf
        }  // ↳ Ende von Zählschleife
        var chosen=tracks[honourChoice];  // ↳ Initialisiert chosen mit tracks[honourChoice]
        Box(1002,236,438,498,Pine,18);  // ↳ Ruft Box auf
        T(chosen.Track.Name.ToUpperInvariant(),1026,268,250,15,Mint);  // ↳ Ruft T auf
        T(chosen.Points>0?$"+{chosen.Points} Ansehen":"noch ohne Ansehen",1262,268,156,15,Ochre,false,false,true);  // ↳ Ruft T auf
        T(chosen.Track.Show(chosen.Value),1026,307,392,27,Milk,false,true);  // ↳ Ruft T auf
        T(chosen.Next is {} goal?$"Nächste Stufe   ·   {chosen.Track.Ratio(chosen.Value,goal.Need)}":"Alle Stufen eingetragen",1026,341,392,15,Sub);  // ↳ Ruft T auf
        for(int i=0;i<chosen.Tiers.Length;i++){  // ↳ Wiederholt den Schritt, solange i<chosen.Tiers.Length
            var def=chosen.Tiers[i];  // ↳ Initialisiert def mit chosen.Tiers[i]
            int y=376+i*70;  // ↳ Initialisiert y mit 376+i*70
            bool earned=i<chosen.Earned,next=i==chosen.Earned;  // ↳ Legt earned, next vom Typ bool an
            Sign("star",1038,y+12,21,earned?Ochre:Slate);  // ↳ Ruft Sign auf
            T(def.Title,1060,y+12,280,17,earned?Milk:Sub,false,true);  // ↳ Ruft T auf
            T($"+{def.Points}",1344,y+12,74,16,earned?Ochre:Sub,false,false,true);  // ↳ Ruft T auf
            T(def.Text,1060,y+33,358,14,Sub);  // ↳ Ruft T auf
            string state=earned&&book.Honours.Find(h=>h.Id==def.Id) is {} entry?$"Tag {entry.Day}   ·   Beleg {chosen.Track.Show(entry.Proof)}":  // ↳ Initialisiert state mit je nach earned&&book.Honours.Find… entweder $"Tag {entry.Day}… oder next?$"Offen ·…
                next?$"Offen   ·   {chosen.Track.Ratio(chosen.Value,def.Need)}":$"Offen   ·   ab {chosen.Track.Show(def.Need)}";  // ↳ Ergänzt den Wert für state
            T(state,1060,y+52,358,14,earned?Mint:next?Ochre:Sub);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
        T("Jede Stufe wird einmal eingetragen, mit Tag und Beleg. Rückbau oder eine Pause nehmen nichts zurück.",546,766,894,16,Fade);  // ↳ Ruft T auf
    }  // ↳ Ende von HonourBoard

    void ChronicleList(){  // ↳ Definiert die Aktion ChronicleList
        string[] years=["Alle Jahre",..Enumerable.Range(1,F.Year).Select(y=>"Jahr "+y)];  // ↳ Initialisiert years mit ["Alle Jahre",..Enumerable.Range(1,F.Year)…
        chronicleYear=Math.Clamp(chronicleYear,0,F.Year);  // ↳ Setzt chronicleYear auf den begrenzten Wert aus (chronicleYear,0,F.Year)
        SearchField("chronicle.find",546,203,396,chronicleQuery,s=>{chronicleQuery=s;chroniclePage=0;},"Titel, Art, Jahr oder Kultur");  // ↳ Ruft SearchField auf
        Choice("chronicle.year",956,204,200,years,chronicleYear,n=>{chronicleYear=n;chroniclePage=0;},"Einträge eines Hofjahres zeigen.");  // ↳ Ruft Choice auf
        var lines=V.ChronicleLines(chronicleQuery,chronicleYear);  // ↳ Initialisiert lines mit V.ChronicleLines(chronicleQuery…
        chronicleShown=lines.Count;  // ↳ Setzt chronicleShown auf lines.Count
        chroniclePage=Math.Min(chroniclePage,Math.Max(0,(lines.Count-1)/ChronicleRows));  // ↳ Setzt chroniclePage auf den kleineren Wert aus (chroniclePage,Math.Max(0,(lines.Count-1…
        PageBar(lines.Count==1?"1 Eintrag":$"{lines.Count} Einträge",1176,206,264,lines.Count,chroniclePage,ChronicleRows,n=>chroniclePage=n);  // ↳ Ruft PageBar auf
        if(lines.Count==0){  // ↳ Führt den Zweig aus, wenn lines.Count==0
            T("Keine passenden Einträge",546,316,800,27,Ink,false,true);  // ↳ Zeichnet den Text „Keine passenden Einträge“
            Hint("Die Suche reicht über alle Jahre. Probiere „Jahresseite“, „Rekord“, den Titel einer Auszeichnung oder eine Kultur wie „Radieschen“.",546,372,760,Fade,19,27);  // ↳ Ruft Hint auf
            Button(546,470,300,48,"Alle Einträge zeigen",()=>{chronicleQuery="";chronicleYear=0;chroniclePage=0;},true);  // ↳ Bietet „Alle Einträge zeigen“ als Aktion an
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung lines.Count==0
        int y=262;  // ↳ Initialisiert y mit 262
        foreach(var line in lines.Skip(chroniclePage*ChronicleRows).Take(ChronicleRows)){  // ↳ Beschränkt die Darstellung auf die gewählte Seite.
            if(line.InnLine>0){  // ↳ Die ganze Zeile führt zu diesem Gericht, unabhängig vom Wortlaut des Titels.
                var ink=RowCard(new(546,y,894,62),"Chronik Gericht "+line.InnLine,()=>OpenMealRow(line.InnLine),tip:line.Title,radius:12);  // ↳ Nutzt dieselbe Bedienfläche für Maus und Tastatur.
                T($"Tag {line.Day}",568,y+21,96,17,ink,false,true);  // ↳ Nennt den Tag der zweiten Übergabe.
                T($"Jahr {line.Year}",568,y+44,96,14,ink);  // ↳ Zeigt das zugehörige Hofjahr.
                Icon("peasoup",690,y+31,34);  // ↳ Verbindet Chronik und Karte durch das Gericht.
                T(line.Title,718,y+21,509,17,ink,false,true);  // ↳ Der vollständige Titel bleibt auch als Hinweis verfügbar.
                T(line.Text,718,y+44,702,14,ink);  // ↳ Behält die Schau und beide Lieferdaten bei.
                T("Speisekarte ›",1236,y+21,184,15,ink,false,true,true);  // ↳ Kennzeichnet die aufrufbare Zeile.
                y+=70;continue;  // ↳ Alle gewöhnlichen Einträge behalten ihre vorhandene Darstellung.
            }  // ↳ Ende der anklickbaren Gasthauszeile.
            Box(546,y,894,62,Leaf,12);  // ↳ Ruft Box auf
            T($"Tag {line.Day}",568,y+21,96,17,Ink,false,true);  // ↳ Ruft T auf
            T($"Jahr {line.Year}",568,y+44,96,14,Fade);  // ↳ Ruft T auf
            Sign(line.Kind switch{"Auszeichnung" or "Dorfschau" or "Meisterbrief"=>"star","Jahresseite"=>"book","Rekord"=>"grade","Hofsorte"=>"sow","Fertigkeit"=>"up",RegionHistory.Kind=>"leaf","Fest"=>"people",_=>"home"},690,y+31,25,line.Kind=="Dorfschau"?Ochre:Green);  // ↳ Zeichen je Art des Eintrags, eine neue Fertigkeitsstufe zeigt nach oben, ein Ort der Heimatkunde trägt das Blatt (BP-093.03), eine Teilnahme am Fest die Menschen (BP-088.06).
            T(line.Title,718,y+21,470,17,Ink,false,true);  // ↳ Ruft T auf
            T(line.Text,718,y+44,702,14,Fade);  // ↳ Ruft T auf
            T(line.Points>0?$"{line.Kind}   ·   +{line.Points} Ansehen":line.Kind,1196,y+21,224,14,Green,false,false,true);  // ↳ Ruft T auf
            y+=70;  // ↳ Ergänzt y um 70
        }  // ↳ Ende von Schleife über lines.Skip(chroniclePage*7)…
    }  // ↳ Ende von ChronicleList

    void YearBook(Chronicle book){  // ↳ Definiert die Aktion YearBook
        int span=4*F.Options.Length,date=(F.Day-1)%span+1;  // ↳ Legt span, date vom Typ int an
        var now=V.RunningYear();  // ↳ Initialisiert now mit V.RunningYear()
        Box(546,203,430,268,Leaf,14);  // ↳ Ruft Box auf
        T($"LAUFENDES JAHR {F.Year}",568,232,220,15,Green);  // ↳ Ruft T auf
        T($"Tag {date} von {span}",770,232,186,15,Fade,false,false,true);  // ↳ Ruft T auf
        Meter(568,251,388,(double)date/span,Green);  // ↳ Ruft Meter auf
        void Line(int y,string label,string value,Color? tone=null){  // ↳ Definiert die lokale Funktion Line
            T(label,568,y,190,17,Fade);T(value,740,y,216,17,tone??Ink,false,true,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Line
        Line(288,"Geerntet",$"{Measures.Count(now.Harvest)} Stück");  // ↳ Jahressumme mit Tausenderpunkt (BP-105).
        Line(320,"Verkauft",$"{Measures.Count(now.Sold)} Stück");  // ↳ Jahressumme mit Tausenderpunkt.
        Line(352,"Einnahmen",Euro.Show(now.Income));  // ↳ Ruft Line auf
        Line(384,"Ausgaben",Euro.Show(now.Cost));  // ↳ Ruft Line auf
        Line(416,"Ergebnis",Cash(now.Result),now.Result<0?Rust:Green);  // ↳ Ruft Line auf
        Line(448,"Kultur des Jahres",now.Crop==""?"–":$"{Product(now.Crop)}   ·   {now.CropUnits}");  // ↳ Ruft Line auf
        Box(546,485,430,256,Leaf,14);  // ↳ Ruft Box auf
        T("REKORDE",568,514,388,15,Green);  // ↳ Zeichnet den Text „REKORDE“
        if(book.Records.Count==0)Hint("Mit dem ersten Tagesabschluss stehen hier dein bester Tag, die größte Ernte und der höchste Kassenstand.",568,552,388,Fade,16,22);  // ↳ Ruft Hint auf, falls book.Records.Count==0
        int row=0;  // ↳ Initialisiert row mit 0
        foreach(var (key,name) in Chronicle.RecordNames){  // ↳ Setzt YearBook fort
            if(!book.Records.TryGetValue(key,out var mark))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !book.Records.TryGetValue(key,out var…
            int y=546+30*row++;  // ↳ Initialisiert y mit 546+30*row++
            T(name,568,y,188,16,Fade);  // ↳ Ruft T auf
            T(key switch{"ernte" or "absatz"=>$"{mark.Value:0} Stück","schau"=>$"{mark.Value:0} Punkte","gewinn" or "jahr"=>Cash(mark.Value),_=>Euro.Show(mark.Value)},748,y,122,16,Ink,false,true,true);  // ↳ Ruft T auf
            T(key=="jahr"?$"Jahr {mark.Day/span}":$"Tag {mark.Day}",876,y,80,14,Fade,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von YearBook
        PageBar("Abgeschlossene Jahre",1000,206,440,book.Years.Count,yearPage,3,n=>yearPage=n);  // ↳ Ruft PageBar auf
        if(book.Years.Count==0){  // ↳ Führt den Zweig aus, wenn book.Years.Count==0
            Hint($"Am Ende von Tag {F.Year*span} bindet die Chronik die erste Jahresseite aus deinen Tagesabschlüssen: Ernte, Verkauf, Ergebnis und die Kultur des Jahres.",1000,266,430,Fade,18,25);  // ↳ Ruft Hint auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung book.Years.Count==0
        yearPage=Math.Min(yearPage,(book.Years.Count-1)/3);  // ↳ Setzt yearPage auf den kleineren Wert aus (yearPage,(book.Years.Count-1)/3)
        int top=252;  // ↳ Initialisiert top mit 252
        foreach(var p in Enumerable.Reverse(book.Years).Skip(yearPage*3).Take(3)){  // ↳ Verarbeitet jedes p aus Enumerable.Reverse(book.Years).Skip…
            Box(1000,top,440,154,Pine,16);  // ↳ Ruft Box auf
            T($"Jahr {p.Year}",1022,top+31,190,23,Milk,false,true);  // ↳ Ruft T auf
            T(Cash(p.Result),1222,top+31,196,21,p.Result<0?Coral:Mint,false,true,true);  // ↳ Ruft T auf
            T($"{p.Harvest} geerntet   ·   {p.Sold} verkauft   ·   {p.Prime} Premium",1022,top+67,396,15,Sub);  // ↳ Ruft T auf
            T($"Einnahmen {Euro.Show(p.Income)}   ·   Ausgaben {Euro.Show(p.Cost)}",1022,top+93,396,15,Sub);  // ↳ Ruft T auf
            T(p.Crop==""?"Keine Ernte in diesem Jahr":$"Kultur des Jahres   ·   {Product(p.Crop)} mit {p.CropUnits} Stück",1022,top+124,396,16,Milk);  // ↳ Ruft T auf
            top+=163;  // ↳ Ergänzt top um 163
        }  // ↳ Ende von Schleife über Enumerable.Reverse(book…
    }  // ↳ Ende von YearBook

    void PatronBoard(){  // ↳ Definiert die Aktion PatronBoard
        foreach(var a in V.Buyers){  // ↳ Verarbeitet jedes a aus V.Buyers
            int i=a.Id-2,x=546+i%2*452,y=203+i/2*268;  // ↳ Legt i, x, y vom Typ int an
            var p=V.PatronOf(a.Id);  // ↳ Initialisiert p mit V.PatronOf(a.Id)
            int tier=p?.Tier(F.Day)??0,earned=p?.Earned??0;  // ↳ Legt tier, earned vom Typ int an
            Box(x,y,442,256,Leaf,15);  // ↳ Ruft Box auf
            T(a.Name,x+22,y+33,200,23,Ink,false,true);  // ↳ Ruft T auf
            T(Valley.Occupation(a.Id),x+22,y+61,200,15,Fade);  // ↳ Ruft T auf
            T(Patron.Names[tier],x+226,y+33,194,19,tier>0?Green:Fade,false,true,true);  // ↳ Ruft T auf
            T(tier>0?$"+{Patron.Step*tier} % an Hofstand und Haustür":"noch kein Treueaufschlag",x+196,y+61,224,15,tier>0?Green:Fade,false,false,true);  // ↳ Ruft T auf
            if(p==null){  // ↳ Führt den Zweig aus, wenn p==null
                Hint("Noch kein Einkauf. Verkaufe am Markt, am Hofstand oder bei einer Dorfrunde an diesen Haushalt.",x+22,y+112,398,Fade,17,24);  // ↳ Ruft Hint auf
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung p==null
            int floor=earned==0?0:Patron.Steps[earned-1],ceiling=earned<Patron.Steps.Length?Patron.Steps[earned]:0;  // ↳ Legt floor, ceiling vom Typ int an
            Meter(x+22,y+90,398,ceiling==0?1:(double)(p.Score-floor)/(ceiling-floor),Green);  // ↳ Ruft Meter auf
            T(ceiling==0?$"Vertrauen {p.Score}   ·   höchste Stufe erreicht":$"Vertrauen {p.Score}   ·   {Patron.Names[earned+1]} ab {ceiling}",x+22,y+115,398,15,Green);  // ↳ Ruft T auf
            T($"{p.Days} Kauftage   ·   davon {p.PrimeDays} mit Premium",x+22,y+149,398,16,Ink);  // ↳ Ruft T auf
            T($"{p.Units} Stück gekauft   ·   {Euro.Show(p.Paid)} bezahlt",x+22,y+176,398,16,Ink);  // ↳ Ruft T auf
            int pause=F.Day-p.Last;  // ↳ Initialisiert pause mit F.Day-p.Last
            bool resting=tier<earned;  // ↳ Initialisiert resting mit tier<earned
            T(resting?$"Seit {pause} Tagen kein Einkauf   ·   {Patron.Names[earned]} ruht":  // ↳ Ruft T auf
                pause==0?"Heute eingekauft":pause==1?"Letzter Einkauf gestern":$"Letzter Einkauf vor {pause} Tagen",x+22,y+203,398,15,resting?Rust:Fade);  // ↳ Verknüpft die Teilausdrücke mit ==
            if(p.Letdowns>0)T(p.Letdowns==1?"Eine Übergabe von dir abgesagt":$"{p.Letdowns} Übergaben von dir abgesagt",x+22,y+229,398,15,Rust);  // ↳ Ruft T auf, falls p.Letdowns>0
        }  // ↳ Ende von Schleife über V.Buyers
        Hint($"Ein Tag mit Einkauf zählt 1, mit Premium 2, eine von dir abgesagte Übergabe kostet 2. Ab {Patron.Known} bekannt (+{Patron.Step} %), ab {Patron.Regular} Stammkunde (+{2*Patron.Step} %), ab {Patron.Loyal} treu (+{3*Patron.Step} %). Nach {Patron.Pause} Tagen Pause ruht eine Stufe, nach {Patron.Away} zwei, bis zum nächsten Einkauf.",546,752,894,Fade,15,20);  // ↳ Ruft Hint auf
    }  // ↳ Ende von PatronBoard

    // Gold, Silber und Bronze aus den gemeinsamen Farbwerten. Text und Stern nennen die Medaille zusätzlich.
    Color MedalTone(int medal)=>medal switch{3=>Ochre,2=>Botanical.Silver,1=>Botanical.Bronze,_=>Fade};  // ↳ MedalTone liefert den passenden Fall für medal
    static string MedalText(ShowScore score)=>score.Medal==0?$"{ShowScore.Bronze-score.Total} bis Bronze":ShowBook.Medals[score.Medal];  // ↳ MedalText liefert je nach score.Medal==0 entweder $"{ShowScore… oder ShowBook.Medals…
    // One judged piece: product, points and medal, and where the points come from.
    void ShowCard(int y,string item,ShowScore score,bool counted){  // ↳ Definiert die Aktion ShowCard
        Box(1002,y,438,96,Leaf,12);  // ↳ Ruft Box auf
        Icon(item,1032,y+31,40);  // ↳ Ruft Icon auf
        T(Product(item),1060,y+20,244,17,Ink,false,true);  // ↳ Ruft T auf
        T($"{score.Total} Punkte",1312,y+20,106,16,counted?Ink:Fade,false,true,true);  // ↳ Ruft T auf
        T($"Güte {Valley.Content.Quality[score.Grade]} ({score.Quality}) · Frische {score.Fresh} % ({score.Freshness})",1060,y+40,244,13,Fade);  // ↳ Ruft T auf
        if(counted)T(MedalText(score),1312,y+40,106,14,MedalTone(score.Medal),false,false,true);  // ↳ Ruft T auf, falls counted
    }  // ↳ Ende von ShowCard
    // A farm variety of the own breeding book is named as such, any other named variety by its kind.
    static string ShowBonus(ShowScore score,bool farm=false)=>(score.Season?$"Saisonware ({ShowScore.SeasonBonus})":"außer Saison (0)")+" · "+  // ↳ ShowBonus liefert (score.Season?$"Saisonware ({ShowScore…
        (score.Named?$"{(farm?"Hofsorte":"benannte Sorte")} ({ShowScore.NameBonus})":"ohne Sorte (0)");  // ↳ Ergänzt die Deklaration von ShowBonus
    // The village show: classes on the left, the chosen class with its best lots on the
    // right. Only the button books anything, and only on the day of the show.
    Shipment? innChoice;  // ↳ Behält die gezeigte Charge samt Lager statt einer veränderlichen Listenposition.
    (Valley Farm,int Revision,int Day,InnInvitation Entry,bool Busy,bool Repeat)? innState;  // ↳ Ein Folgewunsch darf nie die frühere Angebotsliste des Briefs erben.
    InnPreview? innPreview;  // ↳ Die Beratung prüft freie Beete und Saat einmal je geänderter Lage.
    (Manifest Plan,Lot Stock)? innQuote;  // ↳ Weg und Chargenwerte gehören zusammen.
    internal IReadOnlyList<Shipment> InnBatches {get;private set;}=[];  // ↳ Auch eine leere Auswahl braucht keine erneute Suche je Bild.
    int innIndex;  // ↳ Beim Blättern ist die Position der neuen Auswahl schon bekannt.
    InnPreview? CurrentLetter(InnInvitation entry,bool repeat=false){  // ↳ Berechnet das Angebot für den Brief oder den freiwilligen Folgewunsch.
        var key=(V,V.Revision,F.Day,entry,V.Busy,repeat);  // ↳ Bei unverändertem Zustand die Chargen nicht je Bild neu suchen.
        if(innState==key)return innPreview;  // ↳ Keine weitere Sortierung im unveränderten Brief.
        innState=key;innQuote=null;InnBatch=0;InnContract="";  // ↳ Eine alte Rechnung darf nicht unter neuen Bedingungen erscheinen.
        innPreview=repeat?null:V.PreviewInn(entry.Line);  // ↳ Eine abgeschlossene Einladung braucht keine erneute Annahme.
        InnBatches=repeat?V.RepeatRoutes(entry.Line):V.InnRoutes(entry.Line);  // ↳ Bezieht nur die aktuell verfügbaren Wege der gewählten Linie.
        innIndex=0;  // ↳ Die erste passende Charge bleibt der Vorschlag beim Öffnen.
        if(innChoice!=null)while(innIndex<InnBatches.Count&&InnBatches[innIndex]!=innChoice)innIndex++;  // ↳ Ein anderes Lager gilt als neue Wahl, selbst wenn die Nummer gleich bleibt.
        return innPreview;  // ↳ Eine fehlende Linie wird vom aufrufenden Fenster behandelt.
    }  // ↳ Die Auswahl ist weder Auftrag noch Reservierung.
    void SelectInnBatch(int index){  // ↳ Blättern innerhalb derselben angezeigten Liste.
        if(index<0||index>=InnBatches.Count)return;  // ↳ Eine veraltete Taste darf keine ungeprüfte Ersatzfahrt beginnen.
        innChoice=InnBatches[index];innIndex=index;innQuote=null;  // ↳ Nur die gewählte Fahrt neu berechnen.
    }  // ↳ Ende der Auswahl im Brief.
    internal int InnBatch {get;private set;}  // ↳ Prüft die tatsächlich sichtbare Charge unabhängig von der Reihenfolge im Lager.
    internal string InnContract {get;private set;}="";  // ↳ Für die Probe gilt der im Brief abgelesene Vertragshinweis.
    void InnHarvest(InnInvitation entry,bool repeat=false){  // ↳ Gleiche Preis- und Vertragsanzeige für Erstlieferung und Folgewunsch.
        var routes=InnBatches;  // ↳ Nur die für diesen Brief geprüften Startlager berücksichtigen.
        InnBatch=0;  // ↳ Solange die Wahl fehlt, ist keine Charge für die Fahrt vorgemerkt.
        if(routes.Count==0){  // ↳ Für einen abgeschlossenen Liefertag ist der Lagerbestand unerheblich.
            InnContract="";innQuote=null;  // ↳ Die leere Auswahl trägt weder Erlös noch Warnung einer vorigen Fahrt.
            T(entry.FirstDay==F.Day?"Der heutige Liefertag zählt bereits.":"Keine freie Ernte dieser Linie. Prüfe Zuchtbuch, Lager und Reservierungen.",573,570,838,16,Fade);  // ↳ Fehlende Ernte und Tagesgrenze haben unterschiedliche Lösungen.
            return;  // ↳ Kein leerer Ladeschein.
        }  // ↳ Ein neuer Vorrat erfordert bei verschwundener Auswahl eine bewusste Entscheidung.
        var trip=innChoice??=routes[0];int index=innIndex;  // ↳ Die Auswahl übersteht Änderungen der übrigen Chargen.
        if(index==routes.Count){  // ↳ Nach Umlagerung oder anderweitiger Vergabe keinen Ersatz vorbelegen.
            InnContract="";innQuote=null;  // ↳ Die frühere Rechnung gehört nicht zur neuen Ernte.
            T($"Charge #{trip.Lot} ist dort nicht mehr frei. Wähle die Erbse für das Gasthaus neu.",573,570,838,16,Rust);  // ↳ Der Spieler sieht, weshalb die angezeigte Fahrt entfällt.
            Button(810,643,316,46,"Neu wählen",()=>SelectInnBatch(0),size:17,control:"Gasthaus neu wählen");  // ↳ Erst dieser Klick kehrt zur ersten verfügbaren Charge zurück.
            return;  // ↳ Eine ungültige Wahl bleibt ohne Wirkung.
        }  // ↳ Der zugehörige Bestand und die Vorschau sind jetzt eindeutig.
        if(innQuote==null){  // ↳ Nach dem Blättern oder einer Änderung den gewöhnlichen Ladeschein rechnen.
            var plan=V.PlanFreight(trip);  // ↳ Preis, Weg und Sperrgrund kommen von der gewählten Fahrt.
            innQuote=(plan,V.FindLot(trip.Lot)!);InnContract=V.FreightDealNote(plan);  // ↳ Nur eine reale Hausentnahme kann die Vertragsdeckung im Lager schmälern.
        }  // ↳ Weg und Gegenrechnung bleiben bis zur nächsten Änderung gültig.
        var (offer,lot)=innQuote.Value;InnBatch=lot.Id;  // ↳ Nur diese eine Erbse wird im Ladeschein vorgeschlagen.
        T($"Charge {index+1} von {routes.Count}   ·   #{lot.Id}   ·   {V.DepotName(trip.Source)}",573,528,838,17,Ink,false,true);  // ↳ Nummer und Lager unterscheiden auch äußerlich gleiche Erbsen.
        T($"Güte {Valley.Content.Quality[lot.Q]}   ·   haltbar bis Tag {lot.Until}",573,560,475,16,Fade);  // ↳ Die verbleibende Haltbarkeit macht die Reihenfolge verständlich.
        if(offer.CanStart){  // ↳ Ein blockierter Weg verspricht keinen Erlös.
            T($"1 Erbse   ·   Erlös {Euro.Show(offer.Value)}",1050,560,360,16,Green,false,true,true);  // ↳ Die Vorschau bucht weder Geld noch Ware.
            T(InnContract!=""?InnContract:repeat?"Die Dorfrunde bringt die Erbse zum Gasthaus.":"Erst die Übergabe zählt als Liefertag.",573,600,838,16,InnContract!=""?Rust:Fade);  // ↳ Bei einer drohenden Vertragslücke hat die Warnung vor dem Weghinweis Vorrang.
        }else Hint(offer.Reason,573,587,838,Rust,15,20);  // ↳ Die Sperre kann sich mit der Charge oder dem Lagerort ändern.
        var shown=innState;  // ↳ Hält für den Klick den tatsächlichen Hof, Tag und Angebotsstand fest.
        Button(810,643,316,46,"Dorfrunde prüfen",()=>{  // ↳ Bereitet genau einen Ladeschein vor, ohne ihn abzuschicken.
            if(repeat&&(shown is not {} state||state.Farm!=V||state.Day!=F.Day||state.Revision!=V.Revision||state.Busy!=V.Busy||  // ↳ Verwirft eine überholte Vorschau auch bei unveränderter Stückzahl.
                !wishOpen||innLine!=entry.Line||V.InnLetter(entry.Line)!=entry||!entry.RepeatOpen(F)||innChoice!=trip)){  // ↳ Verwechselt weder gleichnamige Suppen noch eine neu gewählte Charge.
                innState=null;App.Tell("Der Sortenwunsch hat sich geändert. Prüfe die Lieferung erneut.");return;  // ↳ Lässt die aktualisierte Vorschau vor dem nächsten Klick erscheinen.
            }  // ↳ Ende der Prüfung von Gericht und Frist.
            if(!(repeat?V.RepeatRoutes(entry.Line):V.InnRoutes(entry.Line)).Contains(trip)){  // ↳ Prüft Charge, Lager und Ziel unmittelbar beim Wechsel.
                innState=null;App.Tell(repeat?"Diese Charge ist nicht mehr frei. Prüfe den Sortenwunsch erneut.":"Diese Charge ist nicht mehr frei. Prüfe den Brief erneut.");return;  // ↳ Kein stiller Austausch gegen eine andere Ernte.
            }  // ↳ Nur eine weiterhin freie Charge gelangt in die Tour.
            OpenFreight();draft=trip;  // ↳ Der Ladeschein zeigt die aktuellen Bedingungen und verlangt eine eigene Bestätigung.
        },size:17,control:"Gasthausfahrt",blocked:repeat&&!offer.CanStart?offer.Reason:null);  // ↳ Zeigt den Sperrgrund der tatsächlichen Route auch an der Schaltfläche.
        if(routes.Count<2)return;  // ↳ Für eine einzige Charge sind keine Blättertasten erforderlich.
        Button(1140,643,130,46,"‹ Vorige",()=>SelectInnBatch((index+routes.Count-1)%routes.Count),size:16,control:"Gasthaus vorige Charge");  // ↳ Vom Anfang aus zur letzten freien Charge wechseln.
        Button(1281,643,130,46,"Nächste ›",()=>SelectInnBatch((index+1)%routes.Count),size:16,control:"Gasthaus nächste Charge");  // ↳ Der Wechsel betrifft nur den Entwurf.
    }  // ↳ Kein Eintrag geht durch die Auswahl in den Spielstand ein.
    void InnBoard(){  // ↳ Zeigt vor jeder Entscheidung Sorte, Schautag, Anbaumöglichkeit und Frist.
        var letters=V.InnLetters;int pos=0;  // ↳ Die Liste ist nach dem tatsächlichen Schautag geordnet.
        while(pos<letters.Count&&letters[pos].Line!=innLine)pos++;  // ↳ Nach dem Laden oder Umbenennen zählt die Liniennummer.
        if(pos==letters.Count||CurrentLetter(letters[pos]) is not {} offer){SelectInn(0);ShowBoard();return;}  // ↳ Bei einem fehlenden Brief wieder zur Dorfschau wechseln.
        var entry=offer.Entry;int id=entry.Line;  // ↳ Die übrigen Bedienziele verweisen auf diese konkrete Ernte.
        PageBar("Gasthaus · "+Valley.Content.Buyers["inn"].Name,546,201,550,letters.Count,pos,1,n=>SelectInn(letters[n].Line));  // ↳ Mehrere Hofsorten haben jeweils ihren eigenen Brief.
        Button(1192,198,248,40,"Zur Dorfschau",()=>SelectInn(0),size:17,control:"Zur Dorfschau");  // ↳ Beim Verlassen erfolgt keine Antwort.
        Box(546,255,894,465,Leaf,16);  // ↳ Hält die freiwillige Einladung von Verträgen und Zahlungen getrennt.
        Icon("pea",595,306,54);  // ↳ Zeigt die Erbse aus dem bestehenden Katalog.
        T($"Erbse „{offer.Name}“",641,291,770,23,Ink,false,true);  // ↳ Der Name der Hofsorte darf sich im Zuchtbuch ändern.
        T($"Linie {id} · {V.ShowName(entry.ShowDay)} an Tag {entry.ShowDay} · Ursprung #{entry.Origin}",641,325,770,16,Fade);  // ↳ Auch nach dem Verbrauch bleibt die Herkunft nachvollziehbar.
        Hint("Für die Küche wünsche ich mir an zwei verschiedenen Tagen je eine Erbse dieser Linie. Nur die Übergabe auf der Dorfrunde zum Gasthaus zählt.",573,366,838,Ink,17,22);  // ↳ Eine Bestellung oder eine Umlagerung ist kein Liefertag.
        InnHint=entry.Declined!=0?$"Abgelehnt an Tag {entry.Declined}.":offer.Until==0?"Das Saisonende liegt außerhalb des Kalenders.":  // ↳ Abgelehnte Angebote werden nicht erneut gestellt.
            entry.Pending?$"Bei Annahme heute gültig bis einschließlich Tag {offer.Until}.":entry.Active(F.Day)?$"Angenommen an Tag {entry.Accepted} · gültig bis einschließlich Tag {offer.Until}.":$"Seit Tag {offer.Until+1} beendet. Keine Verpflichtung offen.";  // ↳ Nach der Annahme bleibt der bestätigte letzte Tag fest.
        bool urgent=MissingInnDay(entry);  // ↳ Die Anzeige unterscheidet eine mögliche letzte Lieferung von einer unmöglichen zweiten.
        if(urgent)InnHint=TooLateForDish;  // ↳ Ein gewöhnlicher Verkauf am letzten Tag bleibt ein Verkauf.
        T(InnHint,573,447,838,18,urgent?Rust:Green,false,true);  // ↳ Das Datum ist vor dem ersten Klick sichtbar.
        if(offer.Until>0)T($"Volle Erbsensaison · {Valley.Content.Seasons[ShowBook.Season(offer.Until,F.Options.Length)]} · Tag {offer.Until-F.Options.Length+1} bis {offer.Until}",573,479,838,16,Fade);  // ↳ Zeigt auch den ersten geeigneten Tag für einen späteren Anbau.
        bool compare=entry.Accepted!=0&&entry.Active(F.Day)&&entry.Days<2;  // ↳ Nur ein noch offener Liefertag braucht den verfügbaren Platz für die Chargen.
        if(!compare)Hint("Freiwillig. Keine Abnahme, kein Vertrag und keine Reservierung. Auslassen oder Ablehnen kostet weder Geld noch Ansehen.",573,518,838,Fade,16,22);  // ↳ Vor der Annahme bleiben die Bedingungen vollständig sichtbar.
        if(entry.Accepted!=0){  // ↳ Die beiden Liefertage werden nur bei wirklicher Übergabe fortgeschrieben.
            string days=entry.Days switch{0=>"Noch kein Liefertag",1=>$"Erster Liefertag {entry.FirstDay}",_=>$"Erfüllt an Tag {entry.FirstDay} und {entry.SecondDay}"};  // ↳ Eine zweite Erbse am selben Tag zählt nicht doppelt.
            T($"Gasthaus · {entry.Days} von 2 · {days}"+(compare?" · freiwillig":""),573,compare?415:570,838,17,Green,false,true);  // ↳ Der Fortschritt steht im aktiven Brief beim Saisonfenster.
            if(compare)InnHarvest(entry);  // ↳ Außerhalb der Frist bleibt der Brief ein Rückblick.
        }else if(offer.Advice!="")Hint(offer.Advice,573,575,838,Green,16,22);  // ↳ Die Anbauhilfe gilt vor der Annahme.
        Button(573,643,198,46,"Zum Zuchtbuch",()=>OpenSeedBank("pea",id,tab:2),size:16,control:"Einladung Zuchtbuch");  // ↳ Öffnet die Zuchthistorie genau dieser Sorte.
        if(entry.FinishedName!=null)Button(810,643,316,46,"Speisekarte",()=>OpenInnMenu(id),size:17,control:"Brief Speisekarte");  // ↳ Auch ein abgelaufener Brief behält die Suppe.
        if(!entry.Pending)return;  // ↳ Weder Ablauf noch Ablehnung erlauben eine weitere Antwort.
        Button(784,643,158,46,"Später",()=>SelectInn(0),size:16,control:"Einladung später");  // ↳ Lässt die Frist offen und den Brief über die Schau erreichbar.
        Button(955,643,215,46,declineInn?"Ja, ablehnen":"Ablehnen",()=>{  // ↳ Verhindert eine versehentliche dauerhafte Absage.
            if(!declineInn){declineInn=true;return;}  // ↳ Erst der zweite Klick sendet die Antwort.
            if(App.Act(V.AnswerInn(offer,false)))SelectInn(id);  // ↳ Der Brief bleibt mit der Entscheidung einsehbar.
        },size:16,control:"Einladung ablehnen");  // ↳ Die Bestätigung gilt nur für die gewählte Nummer.
        Button(1183,643,229,46,"Annehmen",()=>{if(App.Act(V.AnswerInn(offer,true)))SelectInn(id);},  // ↳ Die Frist wird mit der angezeigten Vorschau abgeglichen.
            blocked:offer.Until>0?null:"Keine vollständige Saison erreichbar.",primary:true,size:16,control:"Einladung annehmen",advice:InnHint);  // ↳ Die Bestätigung nennt auch im Hinweis das Enddatum.
    }  // ↳ Ende der freiwilligen Einladung.
    void ShowLotPage(ShowClass chosen,int day){  // ↳ Eine ganze Karte je Charge lässt Platz für Sortennamen und Sperrgrund.
        var lots=V.ShowLots(chosen.Key);  // ↳ Die Seite hält keine Kopie eines früheren Lagerbestands fest.
        int index=0;  // ↳ Suche nach der Nummer statt nach einem veränderlichen Listenplatz.
        while(index<lots.Count&&lots[index].Lot.Id!=showLot)index++;  // ↳ Auch nach einer Teilung ist allein die gewählte Nummer maßgeblich.
        if(index==lots.Count){  // ↳ Ein entfernter Posten wird niemals still durch einen anderen ersetzt.
            Hint("Diese Charge ist nicht mehr vorhanden. Gehe zurück und wähle erneut.",1002,292,438,Rust,17,23);  // ↳ Die Rückkehr bleibt oben erreichbar.
            return;  // ↳ Keine Abgabe für einen verschwundenen Posten.
        }  // ↳ Ende der Prüfung der Chargennummer.
        var pick=lots[index];var lot=pick.Lot;var score=pick.Score;  // ↳ Angebot und Aktion beziehen sich auf dieselbe tatsächliche Charge.
        T(chosen.Name,1002,251,438,19,Ink,false,true);  // ↳ Zeigt die von der Jury gewertete Klasse.
        PageBar("Chargen",1002,274,438,lots.Count,index,1,n=>showLot=lots[n].Lot.Id);  // ↳ Blättert durch sämtliche Posten statt nur durch die besten drei.
        Box(1002,322,438,416,Leaf,14);  // ↳ Auch die gesperrten Posten erhalten den vollen Platz für ihre Begründung.
        T($"{Product(lot.K)} · #{lot.Id}",1020,350,402,19,Ink,false,true);  // ↳ Die aktuelle Chargennummer kann vom Ursprung abweichen.
        string variety=lot.Line>0?V.StrainName(lot.Line):lot.Cultivar!=null?Valley.FruitName(lot.Cultivar):"Ohne Sortennamen";  // ↳ Unbenannte Linien erhalten keinen erfundenen Sortennamen.
        T(variety,1020,379,402,17,Green);  // ↳ Zeigt den wirklichen Sortennamen auch bei mehreren Ernten derselben Kultur.
        T($"Herkunft · {OriginTitle(lot.Source)}",1020,410,402,15,Ink);  // ↳ Ein fehlender Herkunftsort bleibt sichtbar.
        T($"{V.DepotName(lot.Store)} · {lot.N} Stück · bis Tag {lot.Until}",1020,436,402,15,Ink);  // ↳ Nennt den Bestand und dessen tatsächliche Frist.
        T(lot.Id==lot.Origin?$"Erzeugt an Tag {lot.Day}":$"Tag {lot.Day} · aus Charge #{lot.Origin}",1020,461,402,15,Fade);  // ↳ Bei Teilchargen nennt die Chronik später die Ursprungscharge.
        T($"Tag {day} · {score.Total} Punkte · {MedalText(score)}",1020,497,402,17,pick.Ready?Green:Fade,false,true);  // ↳ Die Punkte sind eine Vorschau für die nächste Schau.
        T($"Güte {Valley.Content.Quality[lot.Q]} ({score.Quality}) · Frische {score.Fresh} % ({score.Freshness})",1020,524,402,15,Ink);  // ↳ Verwendet die Frische am Schautag und die echte Gütestufe.
        T(ShowBonus(score,V.ShowLine(lot)!=0),1020,549,402,15,Fade);  // ↳ Saison und Name haben unveränderte Zuschläge.
        if(!pick.Ready)Hint(pick.Blocked,1020,586,402,Rust,16,23);  // ↳ Eine Sperre wird erklärt und bietet keinen Abgabeknopf.
        else if(!V.ShowToday)Hint($"Vorschau für Tag {day}. Erst am Schautag kannst du ein Stück einreichen. Die Auswahl reserviert nichts.",1020,586,402,Fade,16,23);  // ↳ Keine Zusage für künftige freie Bestände.
        else{  // ↳ Nur eine aktuell freie Charge darf heute eingereicht werden.
            Hint("Ein Stück für diese Klasse. Es bleibt bei der Dorfschau und bringt kein Geld.",1020,586,402,Fade,16,23);  // ↳ Erklärt den Verbrauch vor der Entscheidung.
            Button(1020,666,402,46,$"Charge #{lot.Id} einreichen",()=>{  // ↳ Der Knopf hält nur die dargestellte Nummer zur Abgabe fest.
                if(showLot==lot.Id&&day==F.Day&&App.Act(V.EnterShow(chosen.Key,lot.Id),true))showLot=0;  // ↳ Am Abgabetag prüft der Kern erneut Sperren und die einmalige Teilnahme.
            },true,size:17,control:"Schaucharge "+lot.Id);  // ↳ Eindeutiges Bedienziel für mehrere Chargen derselben Ware.
        }  // ↳ Ende der Abgabe.
    }  // ↳ Ende der Chargenauswahl.
    // BP-094.21 · Mitbewerber und Sonderpreis der gewählten Klasse. Vor der eigenen Einreichung nennt die Seite Name,
    // Herkunft und Ware der Leute aus dem Dorf, danach alle Stücke nach Punkten mit Medaille, den Hof bei Gleichstand vorn.
    // Darunter steht der Sonderpreis der Schau mit Stifter, Ziel, Bedingung, Anlass und Vergabe. Die Seite bucht nichts.
    internal const int FieldRow=56,FieldTop=292,PrizeTop=582,PrizeWidth=402,PrizeSize=14,PrizeLine=19;  // ↳ Maße der Unterseite, auch für die Bedienprobe
    void ShowFieldPage(ShowClass chosen,int day){  // ↳ Zeichnet die Unterseite der Mitbewerber
        var field=V.ShowField(day,chosen.Key);  // ↳ Feld der Klasse zur nächsten Schau, ohne Zufallszug
        var done=day==F.Day?V.EnteredToday(chosen.Key):null;  // ↳ Punkte erst nach der eigenen Einreichung
        T(chosen.Name,1002,250,438,19,Ink,false,true);  // ↳ Die Klasse bleibt oben stehen
        T(field.Count==0?"Zu dieser Schau meldet niemand aus dem Dorf an.":$"{field.Count} Leute aus dem Dorf melden zur {V.ShowName(day)} an.",1002,274,438,14,Fade);  // ↳ Größe des Felds
        List<(string Head,string Line,bool Farm)> rows=[];  // ↳ Zeilen der Liste
        if(done==null)foreach(var p in field)rows.Add(($"{p.Who!.Name} {p.Who.From}",$"bringt {Product(p.Item)}",false));  // ↳ Vorher nur, wer was bringt
        else{  // ↳ Nach der Einreichung alle Stücke nach Punkten
            var own=new ShowPiece(null,done.Item,V.ShowScoreOf(done));  // ↳ Das Stück des Hofs
            int rank=0;  // ↳ Laufender Platz
            foreach(var p in field.Prepend(own).OrderByDescending(p=>p.Score.Total)){  // ↳ Stabil sortiert, der Hof steht bei Gleichstand vorn
                rank++;  // ↳ Platz dieses Stücks
                rows.Add(($"{rank}.   {(p.Farm?"Dein Hof":$"{p.Who!.Name} {p.Who.From}")}",$"{Product(p.Item)}   ·   {p.Score.Total} Punkte   ·   {ShowBook.Medals[p.Score.Medal]}",p.Farm));  // ↳ Platz, Name, Ware, Punkte und Medaille
            }  // ↳ Ende der Stücke
        }  // ↳ Ende der Liste
        int y=FieldTop;  // ↳ Erste Zeile unter dem Kopf
        foreach(var row in rows){  // ↳ Je Person eine Karte
            Box(1002,y,438,FieldRow-6,Leaf,12);  // ↳ Hintergrund der Zeile
            T(row.Head,1020,y+17,402,16,row.Farm?Green:Ink,false,true);  // ↳ Platz und Name
            T(row.Line,1020,y+37,402,14,row.Farm?Green:Sub);  // ↳ Ware, Punkte und Medaille
            y+=FieldRow;  // ↳ Nächste Zeile
        }  // ↳ Ende der Zeilen
        string result="";  // ↳ Letzte Zeile des Sonderpreises
        if(V.ShowPrizeOn(day) is {} prize){  // ↳ Jede Schau hat einen Sonderpreis
            var cls=ShowBook.Class(prize.Class)!;  // ↳ Klasse des Preises
            Box(1002,PrizeTop,438,741-PrizeTop,Leaf,14);  // ↳ Kasten bis zum Rand der Spalte
            T(prize.Title,1020,PrizeTop+22,PrizeWidth,17,Green,false,true);  // ↳ Stifter
            T($"{char.ToUpperInvariant(prize.Aim[0])}{prize.Aim[1..]}   ·   {cls.Name}",1020,PrizeTop+45,PrizeWidth,PrizeSize,Ink);  // ↳ Ziel und Klasse
            T(prize.Need,1020,PrizeTop+66,PrizeWidth,PrizeSize,Fade);  // ↳ Welche Stücke zählen
            Paragraph(prize.Reason,1020,PrizeTop+89,PrizeWidth,Ink,2,PrizeSize,PrizeLine);  // ↳ Anlass in höchstens zwei Zeilen
            var won=prize.Class==chosen.Key?V.PrizeOutcome(day):null;  // ↳ Vergabe erst nach der Einreichung in der Preisklasse
            if(prize.Class!=chosen.Key)result=$"Gilt in dieser Schau für {cls.Name}.";  // ↳ Andere Klasse
            else if(won==null)result="Vergabe nach deiner Einreichung in dieser Klasse.";  // ↳ Noch offen
            else result=won.Winner switch{null=>"Diesmal nicht vergeben",{Farm:true}=>"Gewonnen von deinem Hof",{} w=>$"Gewonnen von {w.Who!.Name}   ·   {Valley.PrizeValue(prize.Rule,w)}"};  // ↳ Vergabe der Jury, die Ware steht in der Liste
            T(result,1020,PrizeTop+136,PrizeWidth,15,won is {Winner.Farm:true}?Green:Ink);  // ↳ Vergabe oder Hinweis, grün beim Gewinn
        }  // ↳ Ende des Sonderpreises
        FieldView=(rows.Select(r=>r.Head+" · "+r.Line).ToArray(),result);  // ↳ Gezeichnete Zeilen für die Bedienprobe
    }  // ↳ Ende der Unterseite
    // Höchstens so viele Erzeugnisse nennt der Hinweis einer Schauklasse ohne Ware (BP-094.04). Die Beetklassen und der Stall
    // bleiben ganz. Das Eingemachte mit allen Gläsern der Hofküche endet mit „und n weitere“, damit der Hinweis über den
    // Schausiegeln endet, auch wenn Umland und Hofküche weitere Gläser bringen (BP-093.04).
    internal const int ClassNamesShown=16;  // ↳ Mehr als die größte Beetklasse mit 15 Erzeugnissen, rund acht Zeilen im Hinweis.
    string ClassNames(string[] items)=>items.Length<=ClassNamesShown?string.Join(", ",items.Select(Product)):  // ↳ Kurze Klassen vollständig.
        string.Join(", ",items.Take(ClassNamesShown).Select(Product))+$" und {items.Length-ClassNamesShown} weitere";  // ↳ Lange Klassen mit der Zahl der übrigen Erzeugnisse.
    void ShowBoard(){  // ↳ Definiert die Aktion ShowBoard
        var classes=ShowBook.Classes;  // ↳ Initialisiert classes mit ShowBook.Classes
        showChoice=Math.Clamp(showChoice,0,classes.Count-1);  // ↳ Setzt showChoice auf den begrenzten Wert aus (showChoice,0,classes.Count-1)
        int day=V.NextShow,wait=day-F.Day,season=ShowBook.Season(day,F.Options.Length);  // ↳ Legt day, wait, season vom Typ int an
        bool today=wait==0;  // ↳ Initialisiert today mit wait==0
        var won=V.ShowMedals();  // ↳ Initialisiert won mit V.ShowMedals()
        T(V.ShowName(day),546,208,250,23,Ink,false,true);  // ↳ Ruft T auf
        T(today?$"Heute   ·   Tag {day}":wait==1?$"Morgen   ·   Tag {day}":$"Tag {day}   ·   in {wait} Tagen",800,210,186,16,today?Green:Fade,false,false,true);  // ↳ Ruft T auf
        var chosen=classes[showChoice];  // ↳ Den Wechsel zur Chargenwahl nur für eine noch offene Klasse anbieten.
        bool canChoose=V.EnteredToday(chosen.Key)==null&&S.Lots.Any(l=>chosen.Items.Contains(l.K));  // ↳ Auch eine vollständig gesperrte Klasse bleibt erklärbar.
        if(showLot!=0&&V.EnteredToday(chosen.Key)!=null)showLot=0;  // ↳ Nach einer erfolgreichen Abgabe hat die Wertung Vorrang.
        string tally=won.Entries==0?"Noch keine Wertung":$"{won.Gold} Gold · {won.Silver} Silber · {won.Bronze} Bronze";  // ↳ Die Medaillen bleiben auch beim Blättern sichtbar.
        T(tally,1190,210,250,14,Green,false,false,true);  // ↳ Hält links neben der Wertung den Zugang zur Einzelwahl frei.
        if(showLot!=0)Button(1002,191,180,36,"Zurück",()=>showLot=0,size:16,control:"Zurück zur Empfehlung");  // ↳ Kehrt ohne Buchung zur selben Klasse zurück.
        else if(showField)Button(1002,191,180,36,"Zurück",()=>showField=false,size:16,control:"Zurück zur Klasse");  // ↳ Von den Mitbewerbern zurück zur Wertung der Klasse.
        else if(canChoose)Button(1002,191,180,36,"Andere Charge",()=>showLot=V.ShowLots(chosen.Key).FirstOrDefault()?.Lot.Id??0,size:16,control:"Andere Charge");  // ↳ Ermittelt beim Öffnen das erste noch vorhandene Los.
        for(int i=0;i<classes.Count;i++){  // ↳ Wiederholt den Schritt, solange i<classes.Count
            var c=classes[i];  // ↳ Initialisiert c mit classes[i]
            int pos=i,y=236+i*60;  // ↳ Legt pos, y vom Typ int an
            bool active=i==showChoice;  // ↳ Initialisiert active mit i==showChoice
            // Schauklassen sind eine Auswahl wie die Wertungen: gemeinsame Kachel, Messingkontur für die gewählte.
            var ink=ChoiceCard(new(546,y,440,54),"Schauklasse "+c.Key,()=>{showChoice=pos;showLot=0;},active,radius:11);  // ↳ Eine neue Klasse übernimmt keine frühere Auswahl.
            T(c.Name,562,y+18,290,17,ink,false,true);  // ↳ Ruft T auf
            string state;  // ↳ Legt state vom Typ string an
            if(V.EnteredToday(c.Key) is {} entered){  // ↳ Führt den Zweig aus, wenn V.EnteredToday(c.Key) is {} entered
                var score=V.ShowScoreOf(entered);  // ↳ Initialisiert score mit V.ShowScoreOf(entered)
                var place=V.ShowPlaceOf(entered);  // ↳ Platz unter den Leuten aus dem Dorf (BP-094.21)
                state=$"{(place.Field>1?$"Platz {place.Place} von {place.Field}":"Eingereicht")}   ·   {Product(entered.Item)}   ·   {score.Total} Punkte";  // ↳ Statt „Eingereicht“ der Platz, ohne Feld wie bisher
            }else if(V.ShowCandidates(c.Key).FirstOrDefault() is {} best)  // ↳ Ende von Bedingung V.EnteredToday(c.Key) is {}…
                state=best.Ready?$"{Product(best.Lot.K)}   ·   {(today?"heute":"voraussichtlich")} {best.Score.Total} Punkte":  // ↳ Setzt state auf je nach best.Ready entweder $"{Product(best… oder $"{Product(best…
                    $"{Product(best.Lot.K)}   ·   {(best.Lot.Until<day?"hält nicht bis zur Schau":"derzeit nicht frei")}";  // ↳ Vervollständigt die Zuweisung an state
            else state="Keine Ware dieser Klasse im Lager";  // ↳ Führt den Alternativzweig aus
            T(state,562,y+39,408,14,Sub);  // ↳ Ruft T auf
            // The best medal so far tells which classes still lack their gold.
            if(V.ClassMedal(c.Key) is >0 and var medal){  // ↳ Führt den Zweig aus, wenn V.ClassMedal(c.Key) is >0 and var medal
                Sign("star",960,y+18,19,MedalTone(medal));  // ↳ Ruft Sign auf
                T("bisher "+ShowBook.Medals[medal],846,y+18,102,14,MedalTone(medal),false,false,true);  // ↳ Ruft T auf
            }  // ↳ Ende von Bedingung V.ClassMedal(c.Key) is >0 and…
        }  // ↳ Ende von Zählschleife
        Box(546,660,440,81,Leaf,12);  // ↳ Ruft Box auf
        T("Güte B 25, A 40, Premium 55   ·   Frische bis 30",562,681,408,14,Ink);  // ↳ Zeichnet den Text „Güte B 25, A 40, Premium 55  ·  Frische bis 30“
        T("Saisonware 10   ·   benannte Sorte oder Hofsorte 5",562,703,408,14,Ink);  // ↳ Zeichnet den Text „Saisonware 10  ·  benannte Sorte oder Hofsorte 5“
        T("Bronze ab 55 Punkten   ·   Silber ab 70   ·   Gold ab 85",562,725,408,14,Green);  // ↳ Zeichnet den Text „Bronze ab 55 Punkten  ·  Silber ab 70  ·  Gold ab 85“

        if(showLot!=0){ShowLotPage(chosen,day);return;}  // ↳ Für alle Chargendetails vorübergehend auch den Platz der Siegel nutzen.
        if(showField){ShowFieldPage(chosen,day);return;}  // ↳ Mitbewerber und Sonderpreis nutzen ebenso die ganze rechte Spalte.
        var seasonal=chosen.Items.Where(k=>ShowBook.InSeason(k,season)).Select(Product).ToArray();  // ↳ Initialisiert seasonal mit ein Array aus chosen.Items.Where(k=>ShowBook.InSeason(k…
        T(chosen.Name,1002,250,300,19,Ink,false,true);  // ↳ Klassenname links, rechts daneben der Weg zu den Mitbewerbern
        LinkButton(1316,235,124,27,"Mitbewerber",()=>showField=true,size:15,control:"Mitbewerber",  // ↳ Öffnet die Unterseite ohne Buchung (BP-094.21)
            advice:$"{V.ShowField(day,chosen.Key).Count} Leute aus dem Dorf melden in dieser Klasse an. Dazu steht der Sonderpreis der {V.ShowName(day)}.");  // ↳ Zahl der Leute im Hinweis
        T(seasonal.Length==0?$"Zur {V.ShowName(day)} hat in dieser Klasse nichts Saison.":Listed(chosen.Key,season,"In Saison   ·   ",chosen.Items,438),1002,274,438,14,Fade);  // ↳ Saisonware der Klasse, bei Enge mit „und 3 weitere“ (BP-105.05).
        if(V.EnteredToday(chosen.Key) is {} done){  // ↳ Führt den Zweig aus, wenn V.EnteredToday(chosen.Key) is {} done
            var score=V.ShowScoreOf(done);  // ↳ Initialisiert score mit V.ShowScoreOf(done)
            ShowCard(292,done.Item,score,true);  // ↳ Ruft ShowCard auf
            T(ShowBonus(score,done.Line!=0),1060,348,358,13,Fade);  // ↳ Ruft T auf
            T(score.Medal>0?$"Eingereicht   ·   Schausiegel ab morgen bis Tag {done.Day+4*F.Options.Length}":"Eingereicht   ·   ohne Medaille kein Schausiegel",1024,371,394,14,Green);  // ↳ Ruft T auf
            // Urteile der Jury (BP-094.20): Befund und Urteil aus dem Kern, fest je Hof, Schautag und Klasse. Die Bedienprobe
            // misst jeden möglichen Absatz, er passt in drei Zeilen über dem Gasthausbrief und den Schausiegeln.
            JuryText=V.JuryVerdict(done);  // ↳ Liest nur, bucht nichts und zieht keine Zufallszahl.
            if(JuryText!=""){  // ↳ Ohne bekannte Klasse und Ware bleibt der Platz leer.
                T("Urteil der Jury",1002,412,438,18,Green,false,true);  // ↳ Überschrift wie beim Gasthausbrief darunter.
                Paragraph("„"+JuryText+"“",1002,438,438,Ink,3,15,21);  // ↳ Höchstens drei Zeilen mit dem gemeinsamen Umbruch.
            }  // ↳ Ende des Urteils.
            if(done.Item=="pea"&&V.InnLetter(done.Line) is {} letter){  // ↳ Nur eine wirklich eingereichte Hofsorte hat einen zugehörigen Brief.
                T($"{Valley.Content.Buyers["inn"].Name} · Gasthaus",1002,514,438,18,Green,false,true);  // ↳ Unter dem Urteil der Jury, mit dem Betriebsnamen aus dem bestehenden Katalog.
                Button(1002,540,438,46,letter.Pending?"Einladung prüfen":"Einladung ansehen",()=>SelectInn(done.Line),letter.Pending,control:"Einladung prüfen");  // ↳ Auch eine wiederholte Einreichung öffnet nur den vorhandenen Eintrag.
            }else T("Jede Klasse nimmt je Schau ein Stück an.",1002,514,438,15,Fade);  // ↳ Ohne Gasthausbrief bleibt Platz für die Regel der Abgabe.
        }else{  // ↳ Ende von Bedingung V.EnteredToday(chosen.Key) is {}…
            JuryText="";  // ↳ Ohne Abgabe in dieser Klasse gibt es kein Urteil.
            var picks=V.ShowCandidates(chosen.Key);  // ↳ Initialisiert picks mit V.ShowCandidates(chosen.Key)
            if(picks.Count==0)Hint($"Keine Ware dieser Klasse im Lager. Zur Klasse gehören: {ClassNames(chosen.Items)}.",1002,310,438,Fade,16,23);  // ↳ Ohne Ware nennt der Hinweis die Erzeugnisse der Klasse, lange Klassen gekürzt.
            int y=292;  // ↳ Initialisiert y mit 292
            // Das beste freie Stück trägt die Haupthandlung, weitere Erzeugnisse bleiben Nebenaktionen.
            bool lead=true;  // ↳ Initialisiert lead mit true
            foreach(var pick in picks.Take(3)){  // ↳ Verarbeitet jedes pick aus picks.Take(3)
                var lot=pick.Lot;  // ↳ Initialisiert lot mit pick.Lot
                ShowCard(y,lot.K,pick.Score,pick.Ready);  // ↳ Ruft ShowCard auf
                if(!pick.Ready)Hint(pick.Blocked,1060,y+59,358,Rust,13,15);  // ↳ Ruft Hint auf, falls !pick.Ready
                else{  // ↳ Führt den Alternativzweig aus
                    T(ShowBonus(pick.Score,V.ShowLine(lot)!=0),1060,y+56,244,13,Fade);  // ↳ Ruft T auf
                    if(today){  // ↳ Führt den Zweig aus, wenn today
                        T($"Charge #{lot.Id}   ·   ein Stück von {lot.N}",1024,y+79,270,14,Fade);  // ↳ Ruft T auf
                        Button(1312,y+58,106,30,"Einreichen",()=>App.Act(V.EnterShow(chosen.Key,lot.Id),true),lead,size:15,control:"Einreichen "+lot.K,  // ↳ Bietet „Einreichen“ als Aktion an
                            advice:$"{Product(lot.K)} · {pick.Score.Total} Punkte · {MedalText(pick.Score)}. Das Stück bleibt bei der Dorfschau und bringt kein Geld.");  // ↳ Übergibt $"{Product(lot.K)} · {pick.Score.Total}…
                        lead=false;  // ↳ Setzt lead auf false
                    }else T($"Charge #{lot.Id}   ·   Stand heute für den Schautag {day}",1024,y+79,394,14,Fade);  // ↳ Ende von Bedingung today
                }  // ↳ Ende von Alternativzweig
                y+=102;  // ↳ Ergänzt y um 102
            }  // ↳ Ende von Schleife über picks.Take(3)
            if(picks.Count>3)T(picks.Count==4?"und 1 weiteres Erzeugnis dieser Klasse im Lager":$"und {picks.Count-3} weitere Erzeugnisse dieser Klasse im Lager",1002,y-1,438,14,Fade);  // ↳ Ruft T auf, falls picks.Count>3
        }  // ↳ Ende von Alternativzweig
        var seals=V.ShowSeals();  // ↳ Initialisiert seals mit V.ShowSeals()
        Box(1002,606,438,135,Leaf,14);  // ↳ Ruft Box auf
        sealPage=Math.Clamp(sealPage,0,Math.Max(0,(seals.Count-1)/3));  // ↳ Setzt sealPage auf den begrenzten Wert aus (sealPage,0,Math.Max(0,(seals.Count-1)/3))
        PageBar(seals.Count==0?"Schausiegel":seals.Count==1?"1 Schausiegel":$"{seals.Count} Schausiegel",1024,612,394,seals.Count,sealPage,3,n=>sealPage=n);  // ↳ Ruft PageBar auf
        if(seals.Count==0)Hint("Eine Medaille gilt ab dem Tag nach der Schau ein Hofjahr lang als Schausiegel des Erzeugnisses.",1024,664,394,Fade,15,21);  // ↳ Ruft Hint auf, falls seals.Count==0
        int row=0;  // ↳ Initialisiert row mit 0
        foreach(var seal in seals.Skip(sealPage*3).Take(3)){  // ↳ Verarbeitet jedes seal aus seals.Skip(sealPage*3).Take(3)
            int y=662+26*row++;  // ↳ Initialisiert y mit 662+26*row++
            T(Product(seal.Item),1024,y,170,15,Ink,false,true);  // ↳ Ruft T auf
            T($"{ShowBook.Medals[seal.Medal]}   ·   +{seal.Medal} %",1200,y,110,15,MedalTone(seal.Medal));  // ↳ Ruft T auf
            T($"bis Tag {seal.Until}",1316,y,102,14,Fade,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Schleife über seals.Skip(sealPage*3).Take…
        Hint("Je Klasse ein Stück aus dem Hoflager, mit lückenloser Herkunft. Es bleibt bei der Dorfschau und bringt kein Geld. Für prämierte Ware zahlen Haushalte am Hofstand und an der Haustür 1, 2 oder 3 % mehr.",546,752,894,Fade,15,20);  // ↳ Ruft Hint auf
    }  // ↳ Ende von ShowBoard

    // The focus of the farm: one card per show class with its state and one action. Every
    // change counts from the next morning, so no price of the running day ever moves. The
    // page recommends no class, so none of its buttons carries the main action.
    void FocusBoard(){  // ↳ Definiert die Aktion FocusBoard
        int places=V.FocusPlaces,used=V.FocusUsed,rank=V.Standing().Rank,next=FocusBook.NextRank(rank);  // ↳ Legt places, used, rank, next vom Typ int an
        T("Schwerpunkte des Hofs",546,208,440,23,Ink,false,true);  // ↳ Zeichnet den Text „Schwerpunkte des Hofs“
        T(places==0?$"Erster Platz ab dem Rang {HonourBook.Ranks[next].Title}":$"Plätze   ·   {used} von {places} belegt",1002,210,438,16,Green,false,false,true);  // ↳ Ruft T auf
        var classes=ShowBook.Classes;  // ↳ Initialisiert classes mit ShowBook.Classes
        for(int i=0;i<classes.Count;i++){  // ↳ Wiederholt den Schritt, solange i<classes.Count
            var c=classes[i];  // ↳ Initialisiert c mit classes[i]
            int x=i<4?546:1002,y=236+i%4*106,w=i<4?440:438;  // ↳ Legt x, y, w vom Typ int an
            Box(x,y,w,96,Leaf,12);  // ↳ Ruft Box auf
            Icon(c.Items[0],x+34,y+34,40);  // ↳ Ruft Icon auf
            T(c.Name,x+64,y+26,w-200,17,Ink,false,true);  // ↳ Ruft T auf
            int medal=V.ClassMedal(c.Key);  // ↳ Initialisiert medal mit V.ClassMedal(c.Key)
            T(medal>0?"bisher "+ShowBook.Medals[medal]:"ohne Medaille",x+w-146,y+26,126,14,medal>0?MedalTone(medal):Fade,false,false,true);  // ↳ Ruft T auf
            T(c.Key=="glas"?Many(c.Items.Length,"Glas","Gläser")+" aus der Hofküche":Listed(c.Key,-1,"",c.Items,w-84),x+64,y+48,w-84,13,Fade);  // ↳ Waren der Klasse, bei Enge mit „und 7 weitere“ (BP-105.05).
            var entry=V.FocusOf(c.Key);  // ↳ Initialisiert entry mit V.FocusOf(c.Key)
            string block=V.FocusBlock(c.Key),bonus=$"+{FocusBook.Bonus} %";  // ↳ Legt block, bonus vom Typ string an
            (string state,Color tone)=entry switch{  // ↳ Setzt (string state,Color tone) auf den passenden Fall für entry
                {} e when e.From>F.Day=>($"Ab morgen   ·   {bonus}",Green),  // ↳ Beginn von Zählschleife
                {Until:0} e=>($"Seit Tag {e.From}   ·   {bonus}",Green),  // ↳ Beginn von Zählschleife
                {} e when e.Until==F.Day=>($"Letzter Tag   ·   {bonus}",Green),  // ↳ Beginn von Zählschleife
                {} e=>($"Bis Tag {e.Until}   ·   {bonus}",Green),  // ↳ Beginn von Zählschleife
                _ when medal==0=>("Braucht eine Medaille dieser Klasse",Fade),  // ↳ Für _ gilt ("Braucht eine Medaille dieser Klasse"…
                _ when places==0=>($"Erster Platz ab {HonourBook.Ranks[next].Title}",Fade),  // ↳ Für _ gilt ($"Erster Platz ab {HonourBook.Ranks[next]…
                _ when block!=""=>("Alle Plätze belegt",Fade),  // ↳ Für _ gilt ("Alle Plätze belegt",Fade)
                _=>("Frei für einen Schwerpunkt",Ink)  // ↳ Für _ gilt ("Frei für einen Schwerpunkt",Ink)
            };  // ↳ Ende von Zählschleife
            T(state,x+22,y+79,w-182,14,tone);  // ↳ Ruft T auf
            string key=c.Key,control="Schwerpunkt "+key;  // ↳ Legt key, control vom Typ string an
            if(entry is {} wait&&wait.From>F.Day)  // ↳ Bietet „Zurücknehmen“ als Aktion an, falls entry is {} wait&&wait.From>F.Day
                Button(x+w-152,y+56,136,30,"Zurücknehmen",()=>App.Act(V.EndFocus(key),true),size:15,control:control,  // ↳ Bietet „Zurücknehmen“ als Aktion an
                    advice:"Die Wahl für morgen zurücknehmen. Der Platz bleibt frei.");  // ↳ Übergibt "Die Wahl für morgen zurücknehmen. Der…
            else if(entry is {Until:0} run){  // ↳ Sonst gilt die Bedingung entry is {Until:0} run
                int end=Math.Max(F.Day,FocusBook.Earliest(run,F.Options.Length));  // ↳ Initialisiert end mit den größeren Wert aus (F.Day,FocusBook.Earliest(run,F.Options…
                Button(x+w-152,y+56,136,30,"Beenden",()=>App.Act(V.EndFocus(key),true),size:15,control:control,  // ↳ Bietet „Beenden“ als Aktion an
                    advice:end==F.Day?"Gilt heute zum letzten Mal. Ab morgen ist der Platz frei.":$"Gilt noch bis Tag {end}, eine Jahreszeit nach dem Beginn. Danach ist der Platz frei.");  // ↳ Übergibt end==F.Day?"Gilt heute zum letzten Mal. Ab…
            }else if(entry is {} ending&&ending.Until>F.Day)  // ↳ Ende von Bedingung entry is {Until:0} run
                Button(x+w-152,y+56,136,30,"Beenden",()=>{},blocked:$"Endet bereits nach Tag {ending.Until}.",size:15,control:control);  // ↳ Bietet „Beenden“ als Aktion an
            else Button(x+w-152,y+56,136,30,"Wählen",()=>App.Act(V.ChooseFocus(key),true),blocked:block==""?null:block,size:15,control:control,  // ↳ Führt den Alternativzweig aus
                advice:$"Ab morgen zahlen Haushalte für {(c.Items.Length==1?"dieses Erzeugnis":$"die {c.Items.Length} Erzeugnisse dieser Klasse")} am Hofstand und an der Haustür {FocusBook.Bonus} % mehr.");  // ↳ Übergibt $"Ab morgen zahlen Haushalte für {(c.Items…
        }  // ↳ Ende von Zählschleife
        // The places by rank, read from the same table as the rule.
        var opens=Enumerable.Range(1,HonourBook.Ranks.Length-1).Where(r=>FocusBook.Places(r)>FocusBook.Places(r-1))  // ↳ Initialisiert opens mit ein Array aus Enumerable.Range(1,HonourBook.Ranks…
            .Select(r=>$"{FocusBook.Places(r)} ab {HonourBook.Ranks[r].Title}").ToArray();  // ↳ Ergänzt die Argumente von Enumerable.Range(1…
        Box(1002,554,438,96,Leaf,12);  // ↳ Ruft Box auf
        T("Plätze nach Rang",1024,578,394,15,Ink,false,true);  // ↳ Zeichnet den Text „Plätze nach Rang“
        T(string.Join("   ·   ",opens.Take(2)),1024,602,394,14,Ink);  // ↳ Ruft T auf
        T(string.Join("   ·   ",opens.Skip(2)),1024,624,394,14,Ink);  // ↳ Ruft T auf
        Hint($"Wähle Schauklassen, in denen dein Hof schon eine Medaille der Dorfschau gewonnen hat. Ab dem nächsten Morgen zahlen Haushalte am Hofstand und an der Haustür für jedes Erzeugnis der Klasse {FocusBook.Bonus} % mehr. "+  // ↳ Ruft Hint auf
            "Ein Schwerpunkt läuft mindestens eine Jahreszeit. Jede Verbindung ist möglich, keine ist nötig.",546,692,894,Fade,15,20);  // ↳ Ergänzt die Argumente von Hint
    }  // ↳ Ende von FocusBoard
}  // ↳ Ende von Hud
