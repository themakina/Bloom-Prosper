using System.Text.Json.Serialization;  // ↳ Lässt leere Zusatzfelder im Spielstand weg.
using Bloom;  // ↳ Nutzt Ergebnisse und den Spielkern.
using static Bloom.Result;  // ↳ Kurzform für Zusage und Ablehnung.
namespace Tal;  // ↳ Ordnet die Spielleitung dem Tal zu.

// BP-088.03 · KI-Spielleitung im Dorfkalender. Steht Bloom Dynamics auf „Täglich automatisch“, plant auf Höfen mit
// Dorfleben nicht mehr der Dorfrat mit seiner festen Würfelregel, sondern die Spielleitung. Sie liest jeden Morgen die Lage
// von Markt und Hof: Kurse und Angebot der Börse im Tal, Ware auf dem Hof und reifende Beete, ruhige Wochen im Dorf, Feste
// und schon geplante Termine. Daraus bewertet sie jeden Markttag und Wanderhändler, den der Dorfkalender in drei bis
// vierzehn Tagen erlaubt (EventCandidates), und schlägt höchstens drei Termine und „kein neuer Termin“ vor. Die Kernregel
// wählt den Vorschlag mit den meisten Punkten. Ein freigegebenes lokales Modell darf einmal am Tag einen anderen Vorschlag
// derselben Auswahl wählen (DirectorPulse). Am nächsten Morgen trägt die Spielleitung die Wahl über ScheduleEvent in den
// Dorfkalender ein, die Hofpost nennt Termin, Anlass und Herkunft. Ein Termin wirkt nur über die Wege des Dorfkalenders:
// Gästetag, Nachfrage seiner Waren am Termintag, Haushalte auf dem Platz. Preise, Kurse und Bestände setzt die Spielleitung
// nie selbst. Sie zieht keine Zufallszahl des Hofs, ihre kleine Streuung stammt aus Mix mit Weltzahl und eigenem Kanal.
// Zurück auf „Klassisch“ gibt sie die Planung am nächsten Morgen an den Dorfrat zurück, geplante Termine bleiben.

// Ein Vorschlag: ein Termin (Art und erster Tag) oder „kein neuer Termin“, Punkte der Kernregel und Anlass in Worten.
public sealed record DirectorOption(string Id,string Key,int Start,int Score,string Reason)  // ↳ Unveränderlicher Vorschlag für Auswahl und Modell.
{  // ↳ Beginn von DirectorOption
    public const string None="none";  // ↳ Kennung und Art für „kein neuer Termin“.
    public static string IdOf(string key,int start)=>key+"."+start;  // ↳ Kennung eines Termins, etwa „markttag.34“.
    // Gültig für eine Auswahl vom Tag day: bekannte wählbare Art, passende Kennung, erster Tag im Fenster, kurzer Anlass.
    internal bool Valid(int day)=>Reason is {Length:>0 and <=DirectorBook.LongestReason}&&!Reason.Any(char.IsControl)&&Score is >=-999 and <=999&&  // ↳ Anlass und Punkte begrenzt.
        (Key==None?Id==None&&Start==0:Valley.EventSpec(Key) is {Fixed:false}&&Id==IdOf(Key,Start)&&  // ↳ „Kein Termin“ ohne Tag, sonst eine wählbare Art.
        Start>=day+DirectorBook.FirstLead&&Start<=day+Valley.EventHorizon);  // ↳ Erster Tag frühestens drei, spätestens vierzehn Tage nach der Auswahl.
}  // ↳ Ende von DirectorOption

// Ein geplanter Termin im Verlauf der Spielleitung: Tag der Eintragung, Art, erster Tag, Anlass und Herkunft der Wahl.
public sealed record DirectorEntry(int Day,string Key,int Start,string Reason,bool ByModel)  // ↳ Für Kalender, Hofpost und Proben.
{  // ↳ Beginn von DirectorEntry
    internal bool Valid(int today)=>Day>=1&&Day<=today&&Valley.EventSpec(Key) is {Fixed:false}&&  // ↳ Eingetragen bis heute, nur wählbare Arten.
        Start>=Day+Valley.EventLead&&Start<=Day+Valley.EventHorizon&&  // ↳ Im Planungsfenster des Dorfkalenders.
        Reason is {Length:>0 and <=DirectorBook.LongestReason}&&!Reason.Any(char.IsControl);  // ↳ Kurzer Anlass ohne Steuerzeichen.
}  // ↳ Ende von DirectorEntry

// Spielstand der Spielleitung. Fehlt, solange sie nicht plant, ältere Programmversionen kennen das Feld nicht.
public sealed class DirectorBook  // ↳ Auswahl des Tages, Wahl und Verlauf.
{  // ↳ Beginn von DirectorBook
    // Höchstens vier Vorschläge, zwölf Einträge im Verlauf, Anlass bis 120 Zeichen. Die Wahl eines Tages wird erst am
    // nächsten Morgen eingetragen, deshalb beginnen Vorschläge einen Tag später als das Fenster des Dorfkalenders erlaubt.
    // Calm gilt als freie Tage, solange davor oder danach kein Termin bekannt ist. Occasion deckelt die Punkte aus Markt
    // und Hof, Threshold ist die Schwelle von „kein neuer Termin“.
    public const int MaxOptions=4,Kept=12,LongestReason=120,FirstLead=Valley.EventLead+1,Calm=7,Occasion=8,Threshold=20;  // ↳ Grenzen der Auswahl, des Verlaufs und der Kernregel.
    public int Day;  // ↳ Tag der Auswahl.
    public List<DirectorOption> Options=[];  // ↳ Vorschläge des Tages, bester zuerst, fest bis zum nächsten Morgen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Next;  // ↳ Gewählter Vorschlag.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Final;  // ↳ Die Wahl steht fest, das Modell fragt nicht mehr nach.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool ByModel;  // ↳ Die Wahl stammt vom lokalen Modell.
    public List<DirectorEntry> Log=[];  // ↳ Zuletzt eingetragene Termine, ältester zuerst.
    // Ladeprüfung: Vorschläge zur gespeicherten Auswahl, genau ein „kein neuer Termin“, Wahl aus der Auswahl, kurzer Verlauf.
    internal bool Valid(int today){  // ↳ Tag des Hofs beim Laden.
        if(Day<1||Day>today||Options==null||Log==null)return false;  // ↳ Tag und Listen vorhanden.
        if(Options.Count>MaxOptions||Options.Any(o=>o==null||!o.Valid(Day))||Options.Select(o=>o.Id).Distinct().Count()!=Options.Count)return false;  // ↳ Jeder Vorschlag gültig und nur einmal.
        if(Options.Count>0&&Options.Count(o=>o.Key==DirectorOption.None)!=1)return false;  // ↳ „Kein neuer Termin“ bleibt immer wählbar.
        if(Next==null?Final||ByModel||Options.Count>0:!Options.Any(o=>o.Id==Next))return false;  // ↳ Eine Wahl gibt es genau dann, wenn es eine Auswahl gibt.
        if(ByModel&&!Final)return false;  // ↳ Das Modell schließt die Wahl ab.
        return Log.Count<=Kept&&Log.All(e=>e!=null&&e.Valid(today));  // ↳ Höchstens zwölf gültige Einträge.
    }  // ↳ Ende von Valid
}  // ↳ Ende von DirectorBook

public sealed partial class Valley  // ↳ Ergänzt das Tal um die Spielleitung.
{  // ↳ Beginn von Valley
    const int DirectorChannel=0x4c454954;  // ↳ Eigener Kanal „LEIT“ für die kleine Streuung der Punkte.
    uint DirectorDraw(int key)=>Mix(Mix(S.Seed,DirectorChannel),key);  // ↳ Wurf ohne Zufallszahl des Hofs.
    // Die Spielleitung plant auf Höfen mit Dorfleben, solange Bloom Dynamics täglich automatisch entscheiden darf.
    public bool DirectorOn=>VillageLife&&Policy("dynamics") is {Mode:Assistance.Autonomous,CanOrder:true};  // ↳ Dieselbe Bedingung wie die Tagesentscheidungen am Morgen.
    public DirectorBook? Director=>S.Director;  // ↳ Lesezugriff für Fenster und Proben.
    public IReadOnlyList<DirectorOption> DirectorChoices=>S.Director?.Options??[];  // ↳ Die Auswahl des Tages.
    public DirectorOption? DirectorNext=>S.Director is {Next:{} id} d?d.Options.FirstOrDefault(o=>o.Id==id):null;  // ↳ Der gewählte Vorschlag.
    public string DirectorSource=>S.Director is {ByModel:true}?"Lokales Modell":"Kernregel";  // ↳ Wer heute gewählt hat.
    // Anlass eines von der Spielleitung geplanten Termins, für Dorfkalender und Proben. Null ohne Eintrag.
    public DirectorEntry? DirectorPlanned(string key,int start)=>S.Director?.Log.FindLast(e=>e.Key==key&&e.Start==start);  // ↳ Jüngster passender Eintrag.

    // Morgen eines neuen Tages, vor dem Dorfrat: Übernimmt oder gibt die Planung ab, trägt die Wahl von gestern ein und
    // stellt die Vorschläge für heute zusammen. Läuft nach Reife und Lieferungen der Nacht, vor allen Tagesentscheidungen.
    void DirectorMorning(){  // ↳ Aufruf aus NewDayInMind.
        if(!DirectorOn){  // ↳ Klassisch, aus oder ohne Dorfleben.
            if(S.Director==null)return;  // ↳ Die Spielleitung hat nie geplant, die Planung bleibt, wie sie ist.
            S.Director=null;Revision++;  // ↳ Auswahl und Verlauf entfallen.
            if(EventsLed)LeadEvents(false);  // ↳ Der Dorfrat plant ab heute wieder, geplante Termine bleiben.
            return;  // ↳ Nichts weiter zu tun.
        }  // ↳ Ende der Abgabe
        if(!EventsLed)LeadEvents(true);  // ↳ Der Dorfrat schweigt, solange die Spielleitung plant.
        var book=S.Director??=new(){Day=F.Day};  // ↳ Erster Morgen der Spielleitung ohne Wahl von gestern.
        if(book.Day<F.Day&&DirectorNext is {Key:not DirectorOption.None} pick&&ScheduleEvent(pick.Key,pick.Start).Ok){  // ↳ Die Wahl von gestern kommt in den Dorfkalender.
            book.Log.Add(new(F.Day,pick.Key,pick.Start,pick.Reason,book.ByModel));  // ↳ Verlauf mit Herkunft der Wahl.
            if(book.Log.Count>DirectorBook.Kept)book.Log.RemoveAt(0);  // ↳ Höchstens zwölf Einträge.
            var spec=EventSpec(pick.Key)!;  // ↳ Art des Termins.
            AddNotice($"Spielleitung · {spec.Name} {spec.Where} in {pick.Start-F.Day} Tagen, an Tag {pick.Start}. Anlass: {pick.Reason}."+  // ↳ Was, wo, wann und warum.
                (book.ByModel?" Gewählt vom lokalen Modell.":""),BulletinKind.Market,0,"events");  // ↳ Die Meldung führt zum Dorfkalender.
        }  // ↳ Ende der Eintragung
        ProposeDirector(book);  // ↳ Neue Auswahl für heute.
    }  // ↳ Ende von DirectorMorning
    // Die Kernregel stellt die Auswahl zusammen und wählt den Vorschlag mit den meisten Punkten.
    void ProposeDirector(DirectorBook book){  // ↳ Frühere Wahl entfällt.
        book.Day=F.Day;book.Options=DirectorCandidates().ToList();  // ↳ Auswahl des Tages, bester zuerst.
        book.Next=book.Options[0].Id;book.Final=book.ByModel=false;  // ↳ Die Kernwahl gilt, bis das Modell anders wählt.
        Revision++;  // ↳ Kennzeichnet die Änderung für Spielstand und Fenster.
    }  // ↳ Ende von ProposeDirector

    // Vorschläge für heute: jeder erlaubte Termin in drei bis vierzehn Tagen mit Punkten, daraus der beste je Art, dann
    // weitere Tage mit Abstand, höchstens drei Termine, dazu immer „kein neuer Termin“. Liest nur, ändert nichts.
    internal IReadOnlyList<DirectorOption> DirectorCandidates(){  // ↳ Für Kernregel, Modell und Proben.
        int first=F.Day+DirectorBook.FirstLead,last=F.Day+EventHorizon;  // ↳ Fenster der Vorschläge.
        var dates=EventsAhead(F.Day-EventMemory,last+EventHorizon);  // ↳ Bekannte Termine samt Festen, vier Wochen zurück und zwei Wochen über das Fenster hinaus.
        var all=new List<DirectorOption>();  // ↳ Alle bewerteten Termine.
        for(int start=first;start<=last;start++)  // ↳ Jeder mögliche erste Tag.
            foreach(var option in EventCandidates(start)){  // ↳ Nur Arten, die der Dorfkalender an diesem Tag erlaubt.
                var spec=EventSpec(option.Key)!;  // ↳ Art des Vorschlags.
                var (score,reason)=DirectorScore(spec,start,dates);  // ↳ Punkte und Anlass aus der Lage.
                all.Add(new(DirectorOption.IdOf(spec.Key,start),spec.Key,start,score,reason));  // ↳ Bewerteter Termin.
            }  // ↳ Ende der Arten
        var ranked=all.OrderByDescending(o=>o.Score).ThenBy(o=>o.Start).ThenBy(o=>o.Key,StringComparer.Ordinal).ToList();  // ↳ Beste Termine zuerst, bei Gleichstand der frühere.
        var pick=new List<DirectorOption>();  // ↳ Vorschläge für die Auswahl.
        foreach(var o in ranked)if(pick.Count<DirectorBook.MaxOptions-1&&pick.All(p=>p.Key!=o.Key))pick.Add(o);  // ↳ Der beste Termin jeder Art.
        foreach(var o in ranked)if(pick.Count<DirectorBook.MaxOptions-1&&!pick.Contains(o)&&pick.All(p=>Math.Abs(p.Start-o.Start)>2))pick.Add(o);  // ↳ Weitere Tage mit Abstand zu den übrigen Vorschlägen.
        pick.Add(DirectorRest(dates));  // ↳ „Kein neuer Termin“ ist immer dabei.
        return pick.OrderByDescending(o=>o.Score).ThenBy(o=>o.Start).ThenBy(o=>o.Id,StringComparer.Ordinal).ToArray();  // ↳ Bester Vorschlag zuerst.
    }  // ↳ Ende von DirectorCandidates
    // Punkte eines Termins: freie Tage seit dem letzten Termin oder Fest (am besten vier, das ergibt etwa einen Termin oder
    // ein Fest alle fünf Tage), genug freie Tage bis zum nächsten, guter Vorlauf, Abwechslung, dazu die gefragten Waren mit
    // Vorrat auf dem Hof, tiefem Kurs oder viel Angebot am Markt, zusammen höchstens acht Punkte. Der stärkste Anlass wird
    // zum Text.
    (int Score,string Reason) DirectorScore(VillageEventSpec spec,int start,IReadOnlyList<ValleyEventDate> dates){  // ↳ Liest nur.
        int end=start+spec.Days-1;  // ↳ Letzter Tag des Termins.
        int calmBefore=start-1-dates.Where(e=>e.End<start).Select(e=>e.End).DefaultIfEmpty(start-1-DirectorBook.Calm).Max();  // ↳ Freie Tage seit dem letzten Termin oder Fest.
        int calmAfter=dates.Where(e=>e.Start>end).Select(e=>e.Start).DefaultIfEmpty(end+1+DirectorBook.Calm).Min()-end-1;  // ↳ Freie Tage bis zum nächsten Termin oder Fest.
        int score=14+Before(calmBefore)+(calmAfter<=1?-20:calmAfter==2?-3:0);  // ↳ Takt nach vorn, kein Gedränge nach hinten. Ein einzelner freier Tag reicht nie.
        var previous=dates.LastOrDefault(e=>e.End<start&&!e.Spec.Fixed);  // ↳ Letzter Markttag oder Händler davor.
        if(previous?.Key==spec.Key)score-=3;  // ↳ Abwechslung zwischen Markttag und Händler.
        int lead=start-F.Day;  // ↳ Tage bis zum Termin.
        score+=lead is >=4 and <=8?2:lead>=11?-3:0;  // ↳ Genug Vorlauf für Hofpost und Talbote, nicht zu weit voraus.
        var reasons=new List<(int Points,string Text)>();  // ↳ Anlässe mit ihren Punkten.
        foreach(var ware in EventWares(spec,start)){  // ↳ Gefragte Waren des Termins.
            string name=Content.Goods[ware].Name;  // ↳ Name im Spiel.
            int own=Math.Min(DirectorStock(ware,start),12);  // ↳ Ware, die dann auf dem Hof liegt, höchstens zwölf Punkte.
            if(own>=3)reasons.Add((own,$"Bis dahin {name} auf dem Hof"));  // ↳ Der Hof kann die Nachfrage bedienen. Bis zum 23.12. „… liegt dann auf dem Hof“, falsch bei Heidelbeeren.
            int level=CourseLevel(ware);  // ↳ Kurs oder Nachfrage ohne Börse.
            if(level<=-40)reasons.Add((Math.Min((-level-30)/10,12),MarketOn?$"{name} an der Börse bei {Percent(level)}":$"Nachfrage nach {name} bei {Percent(level)}"));  // ↳ Ein Termin stützt eine schwache Ware. Ohne „steht“, das sich nach der Ware richten müsste.
            if(F.Market.TryGetValue(ware,out var quote)&&quote.Supply>=6)reasons.Add((4,$"Überangebot bei {name}"));  // ↳ Der Termin nimmt Angebot auf. Wie die Börse ohne „Viel“, das nicht zu jeder Ware passt.
        }  // ↳ Ende der Waren
        score+=Math.Min(reasons.Sum(r=>r.Points),DirectorBook.Occasion);  // ↳ Anlässe aus Markt und Hof, gedeckelt.
        score+=(int)(DirectorDraw(unchecked(start*31+Array.IndexOf(EventCatalog,spec)))%5);  // ↳ Kleine Streuung von null bis vier Punkten.
        string reason=reasons.Count>0?reasons.OrderByDescending(r=>r.Points).First().Text:  // ↳ Stärkster Anlass aus Markt und Hof.
            calmBefore>=7?$"Davor {calmBefore} Tage ohne Termin im Dorf":"Gäste von auswärts beleben das Dorf";  // ↳ Sonst Ruhe und Gäste.
        return (Math.Clamp(score,-999,999),Fit(reason,DirectorBook.LongestReason));  // ↳ Begrenzte Punkte und Text.
    }  // ↳ Ende von DirectorScore
    // Punkte für freie Tage seit dem letzten Termin oder Fest: zu dicht kostet, mit nur einem freien Tag erreicht ein Termin
    // die Schwelle auch mit allen Anlässen nicht. Vier Tage sind der Takt, längere Ruhe bringt
    // nicht mehr Punkte. So rückt der nächste Termin nicht in die Mitte zwischen zwei Feste, und es bleibt Platz für einen zweiten.
    static int Before(int calm)=>calm<=1?-20:calm==2?-2:calm switch{3=>5,4=>6,5=>5,_=>4};  // ↳ Takt der Spielleitung, ein einzelner freier Tag reicht nie.
    // Ware am Tag start: haltbare Ware auf dem Hof und Beete, die bis dahin reif sind.
    int DirectorStock(string ware,int start)=>S.Lots.Where(l=>l.K==ware&&l.Until>=start).Sum(l=>l.N)+  // ↳ Vorrat, der bis zum Termin hält.
        F.Tiles.Where(t=>t.Bed&&t.Crop==ware&&RipeDay(t)<=start).Sum(t=>Game.HarvestUnits(t));  // ↳ Ernte, die bis zum Termin reif ist.
    // „Kein neuer Termin“: feste Schwelle. Ein Termin muss gut im Takt liegen oder einen Anlass aus Markt und Hof haben.
    DirectorOption DirectorRest(IReadOnlyList<ValleyEventDate> dates){  // ↳ Immer Teil der Auswahl.
        var next=dates.FirstOrDefault(e=>!e.Spec.Fixed&&e.End>=F.Day);  // ↳ Laufender oder nächster wählbarer Termin.
        var festival=dates.FirstOrDefault(e=>e.Spec.Fixed&&e.Start>=F.Day&&e.Start<=F.Day+3);  // ↳ Fest in den nächsten drei Tagen.
        string reason=next!=null?$"{next.Name} an Tag {next.Start} steht schon im Kalender":festival!=null?$"{festival.Name} in {festival.Start-F.Day} Tagen":  // ↳ Anlass in Worten.
            "Markt und Hof geben keinen klaren Anlass";  // ↳ Keine besondere Lage.
        return new(DirectorOption.None,DirectorOption.None,0,DirectorBook.Threshold,reason);  // ↳ Vorschlag ohne Tag mit der Schwelle als Punkten.
    }  // ↳ Ende von DirectorRest

    // Text eines Vorschlags für Modell und Proben: Art, Ort, Tag, gefragte Waren und Anlass.
    public string DirectorLabel(DirectorOption o){  // ↳ Höchstens etwa 150 Zeichen.
        if(o.Key==DirectorOption.None)return "Kein neuer Termin · "+o.Reason;  // ↳ Abwarten mit Grund.
        var spec=EventSpec(o.Key)!;var wares=EventWares(spec,o.Start);  // ↳ Art und gefragte Waren.
        string asked=wares.Count==0?"":$" · gefragt {WareList(wares)} {PushText(spec.Push)}";  // ↳ Waren mit Schub.
        return $"{spec.Name} {spec.Where} an Tag {o.Start}, in {o.Start-F.Day} Tagen{asked} · {o.Reason}";  // ↳ Was, wo, wann und warum.
    }  // ↳ Ende von DirectorLabel
    public static string DirectorKind(DirectorOption o)=>o.Key==DirectorOption.None?DirectorOption.None:EventSpec(o.Key)!.Kind;  // ↳ Art für Protokoll und Modell: market, visit oder none.
    // Für das Modell: Jahreszeit, Wetter, Talindex und die Termine der nächsten zwei Wochen.
    internal string DirectorFacts(){  // ↳ Feste Fakten bis zum nächsten Morgen.
        var ahead=EventsAhead(F.Day,F.Day+EventHorizon);  // ↳ Laufende und kommende Termine.
        string calendar=ahead.Count==0?"keine Termine in zwei Wochen":string.Join(", ",ahead.Select(e=>$"{e.Name} Tag {e.Start}"));  // ↳ Kalender in Kurzform.
        return Fit($"{SeasonName} · Tag {F.Day} · {PublicWeather} · Talindex {IndexText(TalIndex)} · Dorfkalender: {calendar}",300);  // ↳ Höchstens 300 Zeichen.
    }  // ↳ Ende von DirectorFacts
    // Die Wahl des Modells über den Fachbefehl. Nur einmal am Tag und nur aus der gespeicherten Auswahl.
    internal Result ChooseDirector(string id){  // ↳ Ändert die Wahl des Tages.
        if(!DirectorOn||S.Director is not {} book||book.Day!=F.Day)return No("Die Spielleitung plant nur im Modus Täglich automatisch von Bloom Dynamics.");  // ↳ Ohne laufende Spielleitung keine Wahl.
        if(book.Final)return No("Die Wahl der Spielleitung steht für heute fest.");  // ↳ Höchstens eine Änderung.
        if(book.Options.FirstOrDefault(o=>o.Id==id) is not {} option)return No("Dieser Vorschlag steht nicht zur Wahl.");  // ↳ Nur aus der Auswahl des Kerns.
        book.Next=id;book.Final=book.ByModel=true;Revision++;  // ↳ Abschluss mit Herkunft Modell.
        return Yes("Spielleitung · "+DirectorLabel(option));  // ↳ Nennt die Wahl.
    }  // ↳ Ende von ChooseDirector
    // Rückfall nach Zeitlimit oder Fehler: die Kernwahl bleibt und ist für heute abgeschlossen.
    internal bool FinalizeDirector(string choice){  // ↳ Markiert die bestehende Wahl als endgültig.
        if(S.Director is not {Final:false} book||book.Day!=F.Day||book.Next!=choice)return false;  // ↳ Nur die unveränderte Wahl von heute.
        book.Final=true;return true;  // ↳ Herkunft bleibt die Kernregel.
    }  // ↳ Ende von FinalizeDirector
}  // ↳ Ende von Valley

// Bloom Dynamics. Die Spielleitung wählt jeden Morgen, ob und wann ein Markttag oder Wanderhändler stattfindet. Die
// Kernwahl steht schon vor den Entscheidungen des Tages fest. Ein freigegebenes lokales Modell darf einmal am Tag einen
// anderen Vorschlag derselben Auswahl wählen.
public sealed class DirectorPulse:IBloomAdapter  // ↳ Tagesentscheidung der Spielleitung.
{  // ↳ Beginn von DirectorPulse
    public const string Key="dynamics.events";  // ↳ Kennung im Katalog und im Entscheidungsprotokoll.
    public ActionSpec Spec {get;}=new(Key,"dynamics",Pulse.NewDay,Authority.Dispatch,  // ↳ Tägliche Weltentscheidung mit Auftragsrecht.
        "Dorfleben auf dem Hof, Bloom Dynamics im Modus Täglich automatisch","Keine Hofkosten","Markttage und Wanderhändler nach Lage von Markt und Hof planen",  // ↳ Voraussetzung, Kosten und Nutzen.
        "Ein Termin bringt Gäste von auswärts und mehr Nachfrage nach seinen Waren am Termintag","Nur Vorschläge des Kerns nach den Regeln des Dorfkalenders, Nachfrage im Band 0,82 bis 1,18",  // ↳ Risiko und Prüfung.
        ["economy","market","households","climate"],Priority:4){Daily=true,  // ↳ Börse, Markt, Haushalte und Wetter.
        Brief="Du bist die Spielleitung im Tal und planst Markttage und Wanderhändler. Wähle den Vorschlag, der am besten zu Markt, Hof, Jahreszeit und Dorfkalender passt, und sorge für Abwechslung ohne Gedränge. Ohne klaren Anlass wähle none."};  // ↳ Auftrag für das lokale Modell.
    public static string Name(string kind)=>kind switch{"market"=>"Markttag","visit"=>"Wanderhändler",_=>"Kein neuer Termin"};  // ↳ Name einer Art im Protokoll.
    public Snapshot Read(Valley v,Intention i){  // ↳ Auswahl und Fakten des Tages.
        if(i.Actor!=0)return Snapshot.Refuse("Kein Zugriff.","Hofleitung erforderlich.");  // ↳ Nur die Hofleitung.
        if(!v.VillageLife)return Snapshot.Refuse("Dorfleben gibt es auf Höfen mit dem neuen Dorfplatz.","Einen neuen Hof beginnen.");  // ↳ Ältere Ortsanlagen ohne Kalender.
        if(!v.DirectorOn)return Snapshot.Refuse("Die Spielleitung plant nur im Modus Täglich automatisch von Bloom Dynamics.","Im Fenster Bloom Intelligence unter Bereiche → Bloom Dynamics den Modus Täglich automatisch wählen.");  // ↳ Klassisch plant der Dorfrat.
        if(v.S.Director is not {} book)return Snapshot.Refuse("Die Spielleitung plant noch nicht.","Sie beginnt am nächsten Morgen.");  // ↳ Vor dem ersten Morgen.
        if(book.Final)return Snapshot.Refuse("Die Wahl der Spielleitung steht für heute fest.","Morgen früh trägt sie die Wahl ein und schlägt neu vor.");  // ↳ Nur eine Änderung am Tag.
        if(book.Next==null||book.Options.Count==0||book.Day!=v.F.Day)return Snapshot.Refuse("Noch keine Vorschläge für heute.","Nach dem nächsten Tageswechsel.");  // ↳ Auswahl von einem früheren Tag.
        var options=book.Options.Select(o=>new OptionNote(o.Id,v.DirectorLabel(o)){Kind=Valley.DirectorKind(o)}).ToList();  // ↳ Dieselben Texte wie in den Proben.
        string facts=v.DirectorFacts();  // ↳ Feste Fakten bis zum nächsten Morgen.
        string seal=facts+"/"+book.Next+"/"+string.Join("|",options.Select(o=>o.Label));  // ↳ Ändert sich nur mit Auswahl oder Tag.
        return new(facts,"",seal,options,book.Next,"Der gewählte Termin steht ab morgen früh im Dorfkalender.","Gilt ab morgen früh."){  // ↳ Die Kernwahl steht schon fest.
            GardenFacts=facts,Settled=true};  // ↳ Nur eine Rückfrage, keine neue Entscheidung am Morgen.
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor!=0?No("Hofleitung erforderlich."):  // ↳ Nur die Hofleitung.
        !v.DirectorOn?No("Die Spielleitung plant nur im Modus Täglich automatisch von Bloom Dynamics."):  // ↳ Klassisch plant der Dorfrat.
        v.S.Director is not {Final:false} book||book.Day!=v.F.Day?No("Die Wahl der Spielleitung steht für heute fest."):  // ↳ Höchstens eine Änderung.
        book.Options.Any(x=>x.Id==o.Id)?Yes("Vorschlag der Spielleitung geprüft."):No("Unbekannter Vorschlag.");  // ↳ Nur aus der gespeicherten Auswahl.
    public Result Execute(Valley v,Intention i,OptionNote o)=>v.ChooseDirector(o.Id);  // ↳ Derselbe Befehl für jede Wahl.
}  // ↳ Ende von DirectorPulse
