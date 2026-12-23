using System.Globalization;  // ↳ Schreibt Prozentwerte und den Talindex mit deutschem Komma.
using System.Text.Json.Serialization;  // ↳ Lässt leere Zusatzfelder im Spielstand weg.
using Bloom;  // ↳ Nutzt Ergebnisse, Geldbeträge und den Spielkern.
using static Bloom.Result;  // ↳ Kurzform für Zusage und Ablehnung.
namespace Tal;  // ↳ Ordnet die Börse dem Tal zu.

// BP-066.11 · Börse im Tal. Jede Ware ohne Rezept hat einen Kurs: eine Abweichung vom Mittel in ganzen Promille, die der
// Spielstand der Börse führt (MarketTape.Course). Jede Nacht bewegt sich der Kurs mit dem Schwung des Vortags, kehrt
// langsam zur Mitte zurück, schwankt um ein Rauschen aus Weltzahl, Tag und Ware und folgt den laufenden Marktmeldungen.
// Aus dem Kurs entsteht die Marktnachfrage des Kerns (Quote.Interest). Wochenmarktware (Good.WeeklyDemand) behält dabei
// den Wochenmarkt des Kerns (Game.WeekdayDemand): freitags und samstags mal 1,12, montags mal 0,92. Die Nachfrage bleibt
// im Band 0,82 bis 1,18. Nur in diesem Band rekonstruieren Anfragen, Lieferverträge und Spielstände ihren
// Eröffnungskurs (Requests.PossibleOpening). Sie ändert sich nur beim Tageswechsel vor den Anfragen des Tages, nie
// tagsüber. Die Börse zieht keine Zufallszahl des Hofs, Wetter und Saatwürfe bleiben gleich.
// Jeden Morgen legt die Börse nach den Lieferungen der Nacht die Auswahl der Marktmeldungen für morgen fest. Die
// Kernregel wählt die stärkste. Ein freigegebenes lokales Modell darf einmal am Tag eine andere Meldung aus derselben
// Auswahl wählen (MarketPulse).

// Eine Marktmeldung schiebt den Kurs einer Ware: Push in Promille, verteilt über Days Tage ab dem Tag Day.
public sealed record MarketNews(string Id,string Kind,string Item,int Push,int Days,string Cause)  // ↳ Unveränderlicher Eintrag für Auswahl und laufende Meldungen.
{  // ↳ Beginn von MarketNews
    public const string Calm="ruhe";  // ↳ Kennung des ruhigen Markttags ohne Kursbewegung.
    static readonly string[] Kinds=[Calm,"nachfrage","angebot","knapp","saison","erholung","gewinn"];  // ↳ Alle Arten, die der Kern vorschlagen kann.
    // Zieltag einer Auswahl oder Starttag einer laufenden Meldung.
    public int Day {get;init;}  // ↳ Für die Auswahl der Folgetag, beim Start der heutige Tag.
    internal bool Valid()=>Id is {Length:>0 and <=40}&&Kinds.Contains(Kind)&&Item!=null&&Cause is {Length:>0 and <=MarketTape.LongestCause}&&  // ↳ Prüft Kennung, Art, Ware und Text.
        !Cause.Any(char.IsControl)&&Days is >=1 and <=MarketTape.LongestNews&&Math.Abs(Push)<=MarketTape.StrongestNews&&Day>=1&&  // ↳ Begrenzt Dauer und Stärke wie die Kernregel.
        (Kind==Calm?Id==Calm&&Item==""&&Push==0:MarketTape.Traded(Item)&&Id==Kind+"."+Item&&Push!=0);  // ↳ Ein ruhiger Tag hat keine Ware, jede andere Meldung genau eine.
    // Anteil am Tag day: die Hälfte am ersten Tag, der Rest gleichmäßig, der letzte Tag nimmt den Rundungsrest.
    internal int Impulse(int day){  // ↳ Liefert den Schub dieses Tages in Promille.
        int k=day-Day;  // ↳ Wievielter Tag der Meldung, ab null.
        if(k<0||k>=Days)return 0;  // ↳ Vor dem Start und nach dem Ende wirkt die Meldung nicht.
        int first=Days==1?Push:Push/2;  // ↳ Eine eintägige Meldung wirkt ganz am ersten Tag.
        if(k==0)return first;  // ↳ Der erste Tag bekommt seinen Anteil.
        int rest=Push-first,per=rest/(Days-1);  // ↳ Teilt den Rest auf die Folgetage.
        return k<Days-1?per:rest-per*(Days-2);  // ↳ Der letzte Tag gleicht die Ganzzahlteilung aus.
    }  // ↳ Ende von Impulse
    // Höchster Ausschlag, den die Meldung ohne weiteres Rauschen am Kurs einer ruhigen Ware erreicht.
    public int Peak=>MarketTape.Response(Push,Days).Peak;  // ↳ Gleiche Rechnung wie die Nacht, nur ohne Rauschen.
    public int PeakDay=>MarketTape.Response(Push,Days).Day;  // ↳ Tag des höchsten Ausschlags, ab eins gezählt.
}  // ↳ Ende von MarketNews

// Spielstand der Börse. Fehlt bei Höfen ohne Börse, ältere Programmversionen kennen das Feld nicht.
public sealed class MarketTape  // ↳ Kurse, Meldungen und Talindex eines Hofs.
{  // ↳ Beginn von MarketTape
    public const int Band=180,Step=60,Kept=28,MaxRunning=4,MaxOptions=6,StrongestNews=60,LongestNews=4,LongestCause=120;  // ↳ Grenzen für Kurs, Tagesbewegung, Verlauf und Meldungen.
    public int Since;  // ↳ Tag, an dem die Börse für diesen Hof begann.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Paused;  // ↳ Vom Spieler angehalten: dann gilt die frühere Nachfrageregel des Kerns.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Rivals;  // ↳ BP-086.02: Die drei Nachbarhöfe wirtschaften mit der laufenden Börse nach der Kernregel und bieten am Regionalmarkt an.
    public Dictionary<string,int> Course=[];  // ↳ Kurs je Ware in Promille vom Mittel, ohne Wochenmarkt. Fehlende Waren stehen in der Mitte.
    public Dictionary<string,int> Drift=[];  // ↳ Bewegung der letzten Nacht je Ware in Promille, der Schwung für die nächste.
    public List<MarketNews> Running=[];  // ↳ Laufende Meldungen mit Starttag.
    public List<MarketNews> Options=[];  // ↳ Auswahl für morgen, fest bis Mitternacht.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Next;  // ↳ Gewählte Meldung für morgen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Final;  // ↳ Die Wahl für morgen steht fest, das Modell fragt nicht mehr nach.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool ByModel;  // ↳ Die Wahl stammt vom lokalen Modell.
    public List<int> Index=[];  // ↳ Talindex je Tagesbeginn, 1000 ist das Mittel, höchstens 28 Tage.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool WorldOn;  // ↳ Weltmarkt-Modul für diesen Hof an (BP-066.12).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public WorldReading? World;  // ↳ Zuletzt übernommene Lesung öffentlicher Verbraucherpreise.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int WorldSince;  // ↳ Tag der Übernahme, ohne Lesung null.
    // Waren mit eigenem Kurs. Eingekochtes folgt dem Kurs seiner Zutat wie bisher.
    public static bool Traded(string key)=>key!=""&&Valley.Content.Goods.ContainsKey(key)&&!Valley.Content.Recipe(key);  // ↳ Nur Waren ohne Rezept.
    internal static int Level(double interest)=>Math.Clamp((int)Math.Round((interest-1)*1000,MidpointRounding.AwayFromZero),-Band,Band);  // ↳ Nachfrage als Promille-Abstand vom Mittel.
    internal static double Interest(int level)=>1+Math.Clamp(level,-Band,Band)/1000d;  // ↳ Promille zurück in die Nachfrage des Kerns.
    // Ein Schritt des Kurses: Schwung, Rückkehr zur Mitte, Rauschen und Schub, beides begrenzt. Mit dem Weltmarkt-Modul
    // (BP-066.12) kehrt der Kurs zur Grundstimmung seiner Gruppe statt zur Mitte zurück, ohne Lesung ist sie null.
    internal static (int Level,int Move) Step1(int level,int drift,int push,int mood=0)=>  // ↳ Dieselbe Rechnung für die Nacht und für die Vorschau.
        Clamp(level,Math.Clamp(drift*3/5-(level-mood)*10/100+push,-Step,Step));  // ↳ Drei Fünftel Schwung, ein Zehntel Rückkehr zur Grundstimmung.
    static (int Level,int Move) Clamp(int level,int move){  // ↳ Hält den Kurs im Band und meldet die tatsächliche Bewegung.
        int next=Math.Clamp(level+move,-Band,Band);  // ↳ Begrenzt auf 0,82 bis 1,18.
        return (next,next-level);  // ↳ Am Rand zählt nur die mögliche Bewegung als Schwung.
    }  // ↳ Ende von Clamp
    // Verlauf einer Meldung an einer ruhigen Ware ohne Rauschen, für Anzeige und Modell.
    internal static (int Peak,int Day) Response(int push,int days){  // ↳ Höchster Ausschlag und sein Tag.
        var probe=new MarketNews("probe","nachfrage","",push,days,"probe"){Day=1};  // ↳ Nur für die Rechnung, nie gespeichert.
        int level=0,drift=0,peak=0,at=0;  // ↳ Beginnt in der Mitte ohne Schwung.
        for(int day=1;day<=14;day++){  // ↳ Zwei Wochen reichen für Anstieg und Abklingen.
            (level,drift)=Step1(level,drift,probe.Impulse(day));  // ↳ Ein Tag wie in der Nacht.
            if(Math.Abs(level)>Math.Abs(peak)){peak=level;at=day;}  // ↳ Merkt den größten Ausschlag.
        }  // ↳ Ende der Probetage
        return (peak,at);  // ↳ Liefert Ausschlag und Tag.
    }  // ↳ Ende von Response
    internal bool Valid(Farm f){  // ↳ Ladeprüfung aller Felder der Börse.
        if(Since<1||Since>f.Day||Course==null||Drift==null||Running==null||Options==null||Index==null)return false;  // ↳ Beginn und Listen müssen vorhanden sein.
        if(Course.Count>Valley.Content.Goods.Count||Course.Any(c=>!Traded(c.Key)||!f.Market.ContainsKey(c.Key)||c.Value is <-Band or >Band))return false;  // ↳ Nur bekannte Waren, Kurs im Band.
        if(Drift.Count>Valley.Content.Goods.Count||Drift.Any(d=>!Traded(d.Key)||!f.Market.ContainsKey(d.Key)||d.Value is <-Step or >Step))return false;  // ↳ Nur bekannte Waren und begrenzte Bewegung.
        if(Running.Count>MaxRunning||Running.Any(n=>n==null||!n.Valid()||n.Kind==MarketNews.Calm||n.Day<Since||n.Day>f.Day||f.Day-n.Day>=n.Days)||  // ↳ Laufende Meldungen gehören zu diesem Zeitraum.
            Running.Select(n=>n.Item).Distinct().Count()!=Running.Count)return false;  // ↳ Je Ware höchstens eine laufende Meldung.
        if(Options.Count>MaxOptions||Options.Any(n=>n==null||!n.Valid()||n.Day!=f.Day+1)||  // ↳ Die Auswahl gilt immer für den nächsten Tag.
            Options.Select(n=>n.Id).Distinct().Count()!=Options.Count||Options.Select(n=>n.Item).Distinct().Count()!=Options.Count)return false;  // ↳ Jede Meldung und jede Ware nur einmal.
        if(Options.Count>0&&!Options.Any(n=>n.Kind==MarketNews.Calm))return false;  // ↳ Ein ruhiger Tag bleibt immer wählbar.
        if(Next==null?Final||ByModel||Options.Count>0:!Options.Any(n=>n.Id==Next))return false;  // ↳ Eine Wahl gibt es genau dann, wenn es eine Auswahl gibt.
        if(ByModel&&!Final||Paused&&Options.Count>0)return false;  // ↳ Das Modell schließt die Wahl ab, eine angehaltene Börse wählt nicht.
        if(World==null?WorldSince!=0:!WorldOn||!World.Valid()||WorldSince<1||WorldSince>f.Day)return false;  // ↳ Eine Lesung nur mit Schalter, geprüft und mit Tag der Übernahme (BP-066.12).
        return Index.Count<=Kept&&Index.All(x=>x is >=1000-Band and <=1000+Band);  // ↳ Talindex im Band und höchstens 28 Tage.
    }  // ↳ Ende von Valid
}  // ↳ Ende von MarketTape

public sealed partial class Valley  // ↳ Erweitert das Tal um die Börse.
{  // ↳ Beginn von Valley
    // Die Börse läuft, wenn der Hof sie hat und nicht angehalten ist.
    public bool MarketOn=>S.Tape is {Paused:false};  // ↳ Grundlage für Anzeige, Talboten und Tagesentscheidung.
    public MarketTape? Tape=>S.Tape;  // ↳ Lesezugriff für Fenster und Proben.
    // Kurs einer Ware in Promille vom Mittel, ohne Wochenmarkt. Eingekochtes zeigt den Kurs seiner Zutat. Ohne Börse gilt
    // die Nachfrage des Kerns als Kurs.
    public int CourseLevel(string key){  // ↳ Für Fenster, Talbote, Hofpost, Modell und Kandidaten.
        string k=Content.Recipe(key)?Content.Goods[key].Input:key;  // ↳ Eingekochtes über seine Zutat.
        return S.Tape is {} t?t.Course.GetValueOrDefault(k):F.Market.TryGetValue(k,out var quote)?MarketTape.Level(quote.Interest):0;  // ↳ Gespeicherter Kurs oder die Nachfrage ohne Börse.
    }  // ↳ Ende von CourseLevel
    // Wochenmarkt heute für Wochenmarktware in Promille: freitags und samstags +120, montags −80, sonst 0. Am ersten Spieltag
    // gab es noch keine Nacht, die Nachfrage steht dann für alle Waren in der Mitte.
    public int MarketWeekday=>F.Day>1?(int)Math.Round((Bloom.Game.WeekdayDemand(F.Day-1)-1)*1000):0;  // ↳ Aus derselben Regel wie die Nacht des Kerns.
    // Waren mit Kurs und davon Wochenmarktware, für die Zeile zum Wochenmarkt im Fenster.
    public (int Weekly,int All) MarketGoods{get{  // ↳ Zählt nur Waren, die der Hof im Markt führt.
        var traded=Content.Goods.Where(g=>MarketTape.Traded(g.Key)&&F.Market.ContainsKey(g.Key)).ToArray();  // ↳ Waren mit eigenem Kurs.
        return (traded.Count(g=>g.Value.WeeklyDemand),traded.Length);  // ↳ Wochenmarktware und alle.
    }}  // ↳ Ende von MarketGoods
    // Nachfrage des Kerns aus Kurs und Wochenmarkt am Tag day, im Band der Anfragen wie die Regel des Kerns. Ein Dorftermin
    // hebt sie um calendar Promille, nur an seinem Tag und ohne den Kurs zu verschieben, so wie ohne Börse in der Nacht.
    internal static double DemandOf(Good good,int day,int level,int calendar=0){  // ↳ Für die Nacht der Börse und die Proben.
        double demand=good.WeeklyDemand&&day>1?Math.Clamp(Bloom.Game.WeekdayDemand(day-1)*MarketTape.Interest(level),.82,1.18):MarketTape.Interest(level);  // ↳ Wochentag mal Kurs, sonst der Kurs selbst.
        return calendar==0?demand:Math.Clamp(demand*(1+calendar/1000d),.82,1.18);  // ↳ Ohne Termin unverändert, sonst der Schub des Termins im Band.
    }  // ↳ Ende von DemandOf
    // Schub der Dorftermine für die Ware key am Tag day in Promille. Der Dorfkalender ergänzt diese Methode in seiner
    // eigenen Datei. Ohne ihn entfällt der Aufruf, die Nachfrage folgt dann nur Kurs und Wochenmarkt.
    partial void CalendarPush(string key,int day,ref int permille);  // ↳ Haken für Feste, Markttage und Händler im Dorf.
    internal int CalendarDemand(string key,int day){int permille=0;CalendarPush(key,day,ref permille);return permille;}  // ↳ Für die Nacht der Börse und die Proben.
    // Bewegung der letzten Nacht in Promille.
    public int CourseMove(string key)=>S.Tape?.Drift.GetValueOrDefault(Content.Recipe(key)?Content.Goods[key].Input:key)??0;  // ↳ Eingekochtes bewegt sich mit seiner Zutat.
    public int TalIndex=>S.Tape is {Index.Count:>0} t?t.Index[^1]:1000+TradedAverage();  // ↳ Letzter Tagesbeginn oder der heutige Stand.
    public int TalIndexChange=>S.Tape is {Index.Count:>1} t?t.Index[^1]-t.Index[^2]:0;  // ↳ Änderung zum Vortag in Promillepunkten.
    int TradedAverage(){  // ↳ Mittlerer Kurs aller Waren mit eigenem Kurs.
        int sum=0,count=0;  // ↳ Summe und Zahl der Kurse.
        foreach(var key in Content.Goods.Keys)if(MarketTape.Traded(key)&&F.Market.ContainsKey(key)){sum+=CourseLevel(key);count++;}  // ↳ Zählt jede Ware einmal, ohne Wochenmarkt.
        return count==0?0:sum/count;  // ↳ Ganzzahliges Mittel ohne Rundungsrichtung.
    }  // ↳ Ende von TradedAverage
    // Heute laufende Meldungen, neueste zuerst.
    public IReadOnlyList<MarketNews> MarketToday=>S.Tape is {} t?t.Running.Where(n=>n.Day<=F.Day&&F.Day-n.Day<n.Days).OrderByDescending(n=>n.Day).ThenBy(n=>n.Id,StringComparer.Ordinal).ToArray():[];  // ↳ Nur Meldungen, die heute noch wirken.
    public MarketNews? MarketTomorrow=>S.Tape is {Next:{} id} t?t.Options.FirstOrDefault(n=>n.Id==id):null;  // ↳ Die gewählte Meldung für morgen.
    public IReadOnlyList<MarketNews> MarketChoices=>S.Tape?.Options??[];  // ↳ Die ganze Auswahl für morgen.
    // Größte Kursbewegungen der letzten Nacht, steigende und fallende getrennt.
    public IReadOnlyList<(string Key,int Level,int Move)> MarketMovers(bool rising,int count)=>S.Tape is not {} t?[]:  // ↳ Ohne Börse keine Liste.
        t.Drift.Where(d=>rising?d.Value>0:d.Value<0).OrderByDescending(d=>rising?d.Value:-d.Value).ThenBy(d=>d.Key,StringComparer.Ordinal)  // ↳ Stärkste Bewegung zuerst, gleiche nach Kennung.
            .Take(Math.Clamp(count,0,12)).Select(d=>(d.Key,CourseLevel(d.Key),d.Value)).ToArray();  // ↳ Kennung, Kurs und Bewegung.
    public static string Percent(int permille)=>(permille>0?"+":permille<0?"−":"±")+(Math.Abs(permille)/10m).ToString("0.0",German)+" %";  // ↳ Promille als Prozent mit Vorzeichen.
    public static string IndexText(int index)=>(index/10m).ToString("0.0",German);  // ↳ 1023 wird zu 102,3.
    public static string NewsKind(string kind)=>kind switch{"nachfrage"=>"Nachfrage","angebot"=>"Überangebot","knapp"=>"Knappheit",  // ↳ Name jeder Art für Fenster und Modell.
        "saison"=>"Saisonwechsel","erholung"=>"Erholung","gewinn"=>"Gewinnmitnahme",_=>"Ruhiger Markttag"};  // ↳ Der ruhige Tag hat keine Ware.
    public string NewsLabel(MarketNews n)=>n.Kind==MarketNews.Calm?"Ruhiger Markttag · keine Meldung":  // ↳ Text einer Meldung für Auswahl und Modell.
        $"{NewsKind(n.Kind)} · {Content.Goods[n.Item].Name} · Kurs bis etwa {Percent(n.Peak)} in {n.PeakDay} Tagen · {n.Cause}";  // ↳ Art, Ware, erwartete Wirkung und Anlass.
    public string MarketSource=>S.Tape is {ByModel:true}?"Lokales Modell":"Kernregel";  // ↳ Wer die Meldung für morgen gewählt hat.

    // Neue Höfe beginnen mit der Börse. Heute bewegt sich nichts, die erste Auswahl gilt für morgen.
    internal void StartMarket(){  // ↳ Legt die Börse beim Gründen oder Einschalten an.
        var t=S.Tape??=new(){Since=F.Day,Rivals=true};  // ↳ Ein angehaltener Hof behält Kurse, Schwung und laufende Meldungen. Eine neue Börse bringt die Nachbarhöfe an den Markt (BP-086.02).
        if(t.Paused||t.Index.Count==0)t.Index=[Math.Clamp(1000+TradedAverage(),1000-MarketTape.Band,1000+MarketTape.Band)];  // ↳ Der Verlauf beginnt neu, eine Lücke aus der Pause würde täuschen.
        t.Paused=false;  // ↳ Läuft ab jetzt.
        ChooseOptions(t);  // ↳ Auswahl für morgen aus dem heutigen Stand.
    }  // ↳ Ende von StartMarket
    // Ein- und Ausschalten durch den Spieler. Die Preise von heute bleiben in beiden Fällen unverändert.
    public Result SetMarketCourses(bool on){  // ↳ Schaltet die Börse für diesen Hof.
        if(on==MarketOn)return No(on?"Die Börse im Tal läuft bereits.":"Die Börse im Tal ist schon aus.");  // ↳ Keine doppelte Umstellung.
        if(on)StartMarket();  // ↳ Neue Börse oder Fortsetzung mit gespeichertem Schwung.
        else{  // ↳ Anhalten.
            var t=S.Tape!;  // ↳ Die laufende Börse.
            t.Paused=true;t.Options.Clear();t.Next=null;t.Final=t.ByModel=false;  // ↳ Kurse und Schwung bleiben für später, laufende Meldungen zählen ihre Tage weiter.
        }  // ↳ Ende des Anhaltens
        Revision++;  // ↳ Kennzeichnet die Änderung für Spielstand und Fenster.
        return Yes(on?"Börse im Tal eingeschaltet. Die Kurse bewegen sich ab morgen früh.":"Börse im Tal angehalten. Ab morgen gilt wieder die Nachfrage ohne Börse.");  // ↳ Nennt den Zeitpunkt der Wirkung.
    }  // ↳ Ende von SetMarketCourses

    // Tageswechsel des Kerns: erst die Wirkungsketten, dann die Börse mit neuem Wetter und neuer Knappheit.
    void Dawnbreak(Report report){DryDawn(report);MarketDawn();}  // ↳ Beide laufen vor Preisänderung und Anfragen des neuen Tages.
    // Tageswechsel, nach dem Wetter und vor Preisänderung, Anfragen und Lieferungen des neuen Tages. Die Nacht des Kerns hat
    // die Nachfrage schon nach seiner früheren Regel gesetzt. Die laufende Börse ersetzt sie für jede Ware mit Kurs.
    void MarketDawn(){  // ↳ Wird vom Kern einmal je Nacht aufgerufen.
        if(S.Tape is not {} t)return;  // ↳ Höfe ohne Börse behalten die bisherige Nachfrage.
        int day=F.Day;  // ↳ Der neue Tag.
        t.Running.RemoveAll(n=>day-n.Day>=n.Days);  // ↳ Abgelaufene Meldungen entfallen auch bei angehaltener Börse.
        if(t.Paused)return;  // ↳ Angehalten: die Nacht des Kerns gilt unverändert.
        if(MarketTomorrow is {Kind:not MarketNews.Calm} start&&t.Running.All(n=>n.Item!=start.Item)){  // ↳ Die gewählte Meldung beginnt heute.
            t.Running.Add(start with{Day=day});  // ↳ Starttag ist der neue Tag.
            if(t.Running.Count>MarketTape.MaxRunning)t.Running.RemoveAt(0);  // ↳ Die älteste Meldung weicht.
        }  // ↳ Ende des Starts
        int common=(int)(Mix(S.Seed,day*7919+31)%17)-8;  // ↳ Gemeinsame Stimmung aller Waren, minus 8 bis plus 8 Promille.
        var course=new Dictionary<string,int>();var drift=new Dictionary<string,int>();  // ↳ Neue Kurse und neuer Schwung in Katalogreihenfolge, damit gleiche Höfe gleiche Spielstände schreiben.
        foreach(var (key,good) in Content.Goods){  // ↳ Feste Reihenfolge des Katalogs.
            if(!MarketTape.Traded(key)||!F.Market.TryGetValue(key,out var quote))continue;  // ↳ Eingekochtes folgt unten seiner Zutat.
            int hash=day*104729+NameHash(key);  // ↳ Eigener Schlüssel je Tag und Ware.
            int noise=(int)(Mix(S.Seed,hash)%37)+(int)(Mix(S.Seed^0x5bd1e995u,hash)%37)-36;  // ↳ Dreieckiges Rauschen von minus bis plus 36 Promille.
            int push=t.Running.Where(n=>n.Item==key).Sum(n=>n.Impulse(day));  // ↳ Schub der laufenden Meldung dieser Ware.
            var (level,move)=MarketTape.Step1(t.Course.GetValueOrDefault(key),t.Drift.GetValueOrDefault(key),noise+common+push,WorldMood(key));  // ↳ Ein Schritt vom gespeicherten Kurs mit Schwung und Rückkehr zur Mitte oder zur Grundstimmung des Weltmarkts.
            quote.Interest=DemandOf(good,day,level,CalendarDemand(key,day));  // ↳ Neue Nachfrage für den ganzen Tag, Wochenmarktware mit ihrem Wochentag, dazu ein Dorftermin.
            if(level!=0)course[key]=level;if(move!=0)drift[key]=move;  // ↳ Mitte und Stillstand brauchen keinen Eintrag.
        }  // ↳ Ende der Kurse
        t.Course=course;t.Drift=drift;  // ↳ Ersetzt Kurse und Schwung der letzten Nacht.
        foreach(var (key,good) in Content.Goods)  // ↳ Eingekochtes und Gläser.
            if(Content.Recipe(key)&&F.Market.TryGetValue(key,out var jar)&&F.Market.TryGetValue(good.Input,out var input))jar.Interest=input.Interest;  // ↳ Folgt der Zutat wie in der Nacht des Kerns.
        t.Index.Add(Math.Clamp(1000+TradedAverage(),1000-MarketTape.Band,1000+MarketTape.Band));  // ↳ Neuer Punkt im Talindex.
        if(t.Index.Count>MarketTape.Kept)t.Index.RemoveAt(0);  // ↳ Höchstens 28 Tage.
        ChooseOptions(t);  // ↳ Vorläufige Auswahl für den nächsten Tag, damit der Spielstand schon jetzt gültig ist.
    }  // ↳ Ende von MarketDawn
    // Am Morgen nennt die Hofpost die Meldung, die heute beginnt. Danach stellt die Börse die Auswahl für morgen noch
    // einmal zusammen, weil Nachbarbetriebe erst jetzt geliefert haben. Läuft vor allen Entscheidungen des Tages.
    void MarketMorning(){  // ↳ Meldet den Beginn einer Marktmeldung und legt die Auswahl für morgen fest.
        if(S.Tape is not {Paused:false} t)return;  // ↳ Ohne laufende Börse keine Meldung und keine Auswahl.
        foreach(var n in MarketToday.Where(n=>n.Day==F.Day))  // ↳ Nur heute begonnene Meldungen.
            MarketNotice($"Börse · {n.Cause}. Kurs {Content.Goods[n.Item].Name} {Percent(CourseLevel(n.Item))}, letzte Nacht {Percent(CourseMove(n.Item))}.",n.Item);  // ↳ Anlass, Kurs und Bewegung, neu nur zu eigener Ware (BP-137.01).
        ChooseOptions(t);  // ↳ Endgültige Auswahl des Tages mit dem Angebot nach den Lieferungen der Nacht.
    }  // ↳ Ende von MarketMorning
    // Die Kernregel stellt die Auswahl für morgen zusammen und wählt die stärkste Meldung.
    void ChooseOptions(MarketTape t){  // ↳ Neue Auswahl, frühere Wahl entfällt.
        var list=MarketCandidates(F.Day+1);  // ↳ Kandidaten für morgen.
        t.Options=list.Select(x=>x.News).ToList();  // ↳ Bewahrt die Reihenfolge nach Stärke.
        t.Next=t.Options[0].Id;t.Final=t.ByModel=false;  // ↳ Die stärkste Meldung gilt, bis das Modell anders wählt.
    }  // ↳ Ende von ChooseOptions
    static int SeasonOn(int day,int length)=>(day-1)/length%4;  // ↳ Jahreszeit eines Tages wie im Kern.
    // Kandidaten aus Fakten, die bis Mitternacht feststehen. Höchstens fünf, darunter immer ein ruhiger Tag.
    internal IReadOnlyList<(MarketNews News,int Score)> MarketCandidates(int target){  // ↳ Für Kernregel, Fenster und Proben.
        var t=S.Tape;  // ↳ Laufende Meldungen sperren ihre Ware.
        var used=t?.Running.Where(n=>target-n.Day<n.Days).Select(n=>n.Item).ToHashSet()??[];  // ↳ Ware mit Meldung am Zieltag.
        var list=new List<(MarketNews News,int Score)>();  // ↳ Gesammelte Kandidaten.
        void Add(string kind,string key,int push,int days,string cause,int score){  // ↳ Nimmt eine Meldung je Ware auf.
            if(key==""||!used.Add(key))return;  // ↳ Jede Ware nur einmal.
            push=Math.Clamp(push,-MarketTape.StrongestNews,MarketTape.StrongestNews);  // ↳ Begrenzt die Stärke.
            if(push==0)return;  // ↳ Ohne Schub keine Meldung.
            list.Add((new(kind+"."+key,kind,key,push,days,Fit(cause,MarketTape.LongestCause)){Day=target},score));  // ↳ Neue Meldung für den Zieltag.
        }  // ↳ Ende von Add
        int length=Math.Max(1,F.Options.Length),season=SeasonOn(target,length),before=SeasonOn(target-1,length);  // ↳ Jahreszeit am Zieltag und am Vortag.
        bool In(string key,int s)=>Content.Goods[key].Season.Contains(s);  // ↳ Ware in dieser Jahreszeit.
        string Name(string key)=>Content.Goods[key].Name;  // ↳ Name im Spiel.
        // Tief und hoch zählen ab der Grundstimmung des Weltmarkts (BP-066.12), sonst ab der Mitte wie bisher. So wirken
        // Meldungen nicht gegen die Grundstimmung, und ohne Modul bleibt die Auswahl unverändert.
        int Apart(string key)=>CourseLevel(key)-WorldMood(key);  // ↳ Abstand des Kurses von seinem Ruhepunkt.
        var traded=Content.Goods.Keys.Where(k=>MarketTape.Traded(k)&&F.Market.ContainsKey(k)).ToArray();  // ↳ Alle Waren mit eigenem Kurs.
        // Anlässe nennen die Ware ohne Verb, Artikel oder Zahlwort, das sich nach ihr richten müsste: Namen wie Möhre stehen
        // in der Einzahl, Heidelbeeren oder Wiesenblumen in der Mehrzahl.
        // Knappheit: Trockenheit, Nässe und Frost fehlen auch den anderen Höfen.
        var scarce=traded.Select(k=>(Key:k,Gap:Scarcity(k))).Where(x=>x.Gap>=10).OrderByDescending(x=>x.Gap).ThenBy(x=>x.Key,StringComparer.Ordinal).FirstOrDefault();  // ↳ Größte Lücke im Tal.
        if(scarce.Key!=null)Add("knapp",scarce.Key,25+scarce.Gap/2,3,$"Ernteausfälle im Tal: Knappheit bei {Name(scarce.Key)}",60+scarce.Gap);  // ↳ Stärker bei größerer Lücke. Bis zum 23.12. „… wird knapp“.
        // Überangebot: viel verkaufte Ware im Tal oder eine angekündigte Lieferung eines Nachbarbetriebs.
        var glut=traded.Select(k=>(Key:k,Units:F.Market[k].Supply)).Where(x=>x.Units>=6).OrderByDescending(x=>x.Units).ThenBy(x=>x.Key,StringComparer.Ordinal).FirstOrDefault();  // ↳ Größtes Angebot nach dieser Nacht.
        var arrival=NeighboursAct?Neighbours.Where(f=>f.Plan is {} p&&p.Due==target&&F.Market.ContainsKey(p.Crop)).OrderByDescending(f=>f.Plan!.Units).ThenBy(f=>f.Id).FirstOrDefault():null;  // ↳ Lieferung am Zieltag, nur von Betrieben, die gerade liefern dürfen (BP-086.02).
        int glutScore=glut.Key==null?0:30+2*Math.Min(glut.Units,40),arrivalScore=arrival==null?0:35+3*arrival.Plan!.Units;  // ↳ Vergleicht beide Anlässe.
        if(glut.Key!=null&&glutScore>=arrivalScore)Add("angebot",glut.Key,-(20+2*glut.Units),3,$"Überangebot bei {Name(glut.Key)}, Händler halten sich zurück",glutScore);  // ↳ Mehr Ware, stärkerer Druck. Ohne „Viel“, das zu Möhre wie zu Heidelbeeren passen müsste.
        else if(arrival!=null)Add("angebot",arrival.Plan!.Crop,-(20+5*arrival.Plan.Units),3,$"{EstateName(arrival.Id)} liefert {Name(arrival.Plan.Crop)} an den Markt",arrivalScore);  // ↳ Angekündigte Lieferung.
        // Saisonwechsel: erste Ware der neuen Jahreszeit oder Abverkauf in den letzten drei Tagen.
        int left=length-1-(target-1)%length;  // ↳ Tage bis zum Ende der Jahreszeit nach dem Zieltag.
        if(season!=before&&traded.Where(k=>In(k,season)&&!In(k,before)).OrderByDescending(k=>Content.Goods[k].Base).ThenBy(k=>Mix(S.Seed,target+NameHash(k))).FirstOrDefault() is {} fresh)  // ↳ Wertvollste neue Saisonware.
            Add("saison",fresh,35,3,$"Saisonauftakt: {Name(fresh)} wieder gefragt",55);  // ↳ Neue Ware zieht an. Bis zum 23.12. „erste Möhre sind gefragt“.
        else if(left<3&&traded.Where(k=>In(k,season)&&!In(k,(season+1)%4)).OrderByDescending(k=>Content.Goods[k].Base).ThenBy(k=>Mix(S.Seed,target+NameHash(k))).FirstOrDefault() is {} late)  // ↳ Ware, die bald aus der Saison geht.
            Add("saison",late,-35,3,$"Saisonende: Händler verkaufen {Name(late)} ab",45);  // ↳ Abverkauf drückt den Kurs.
        // Nachfrage: Lieblingswaren der Haushalte und Wünsche der Betriebe im Dorf, in der Saison des Zieltags.
        var wish=traded.Where(k=>In(k,season)&&!used.Contains(k)).Select(k=>{  // ↳ Bewertet jede Saisonware.
            int fans=Buyers.Count(a=>Favorite(a.Id,k));  // ↳ Haushalte mit dieser Lieblingsware.
            var firm=Content.Buyers.Where(b=>b.Value.Wants.Contains(k)).Select(b=>b.Key).OrderBy(b=>b,StringComparer.Ordinal).ToArray();  // ↳ Betriebe, die diese Ware suchen.
            int score=20+4*fans+4*firm.Length+(Apart(k)<-50?6:0)+(int)(Mix(S.Seed,target*131+NameHash(k))%9);  // ↳ Vorlieben, Wünsche, tiefer Kurs und etwas Abwechslung.
            return (Key:k,Fans:fans,Firm:firm.FirstOrDefault(),Firms:firm.Length,Score:score);  // ↳ Alles für Text und Stärke.
        }).OrderByDescending(x=>x.Score).ThenBy(x=>x.Key,StringComparer.Ordinal).FirstOrDefault();  // ↳ Stärkster Wunsch.
        if(wish.Key!=null)Add("nachfrage",wish.Key,30+5*(wish.Fans+wish.Firms),3,  // ↳ Mehr Interessenten, stärkerer Schub.
            wish.Firm!=null?$"{Business(wish.Firm)} kauft {Name(wish.Key)} in größeren Mengen":wish.Fans>=2?$"Haushalte im Tal fragen {Name(wish.Key)} nach":$"Händler aus der Stadt fragen {Name(wish.Key)} nach",wish.Score);  // ↳ Nennt den Anlass.
        // Kursstand: tiefe Kurse locken Käufer an, hohe Kurse bringen Gewinnmitnahmen.
        var low=traded.Where(k=>!used.Contains(k)).Select(k=>(Key:k,Level:Apart(k))).Where(x=>x.Level<=-120).OrderBy(x=>x.Level).ThenBy(x=>x.Key,StringComparer.Ordinal).FirstOrDefault();  // ↳ Tiefster Kurs.
        if(low.Key!=null)Add("erholung",low.Key,30,2,$"Schnäppchenjäger kaufen {Name(low.Key)}",32+(-low.Level-120)/2);  // ↳ Erholung vom Tief, dringender je tiefer der Kurs.
        var high=traded.Where(k=>!used.Contains(k)).Select(k=>(Key:k,Level:Apart(k))).Where(x=>x.Level>=120).OrderByDescending(x=>x.Level).ThenBy(x=>x.Key,StringComparer.Ordinal).FirstOrDefault();  // ↳ Höchster Kurs.
        if(high.Key!=null)Add("gewinn",high.Key,-30,2,$"Gewinnmitnahmen bei {Name(high.Key)}",32+(high.Level-120)/2);  // ↳ Rücksetzer vom Hoch, dringender je höher der Kurs.
        // Gute Ernte im Umland: eine Saisonkultur ohne Knappheit wird reichlich angeboten, eher wenn ihr Kurs schon hoch steht.
        var plenty=traded.Where(k=>Content.Crop(k)&&In(k,season)&&!used.Contains(k)&&Scarcity(k)<10).Select(k=>(Key:k,  // ↳ Kulturen der Jahreszeit ohne Lücke im Tal.
            Score:22+(Apart(k)>40?8:0)+(int)(Mix(S.Seed,target*733+NameHash(k))%12))).OrderByDescending(x=>x.Score).ThenBy(x=>x.Key,StringComparer.Ordinal).FirstOrDefault();  // ↳ Stärkster Anlass.
        if(plenty.Key!=null)Add("angebot",plenty.Key,-(25+(int)(Mix(S.Seed,target*389+NameHash(plenty.Key))%11)),3,$"Gute Ernte im Umland: großes Angebot an {Name(plenty.Key)}",plenty.Score);  // ↳ Druck auf den Kurs. Bis zum 23.12. „… wird reichlich angeboten“.
        // Ruhiger Markttag, mal stärker, mal schwächer als schwache Anlässe.
        int calm=28+(int)(Mix(S.Seed,target*977+5)%30);  // ↳ 28 bis 57 Punkte.
        var top=list.OrderByDescending(x=>x.Score).ThenBy(x=>x.News.Id,StringComparer.Ordinal).Take(MarketTape.MaxOptions-2).ToList();  // ↳ Höchstens vier Anlässe.
        top.Add((new(MarketNews.Calm,MarketNews.Calm,"",0,1,"Keine besondere Meldung"){Day=target},calm));  // ↳ Der ruhige Tag ist immer dabei.
        return top.OrderByDescending(x=>x.Score).ThenBy(x=>x.News.Id,StringComparer.Ordinal).ToArray();  // ↳ Stärkste Meldung zuerst.
    }  // ↳ Ende von MarketCandidates
    static string Business(string buyer)=>buyer switch{"cafe"=>"Das Wiesencafé","mill"=>"Die Mühle","inn"=>"Das Gasthaus","market"=>"Der Wochenmarkt",_=>"Ein Betrieb im Dorf"};  // ↳ Betrieb hinter den Anfragen des Dorfs.
    static string Fit(string text,int length)=>text.Length<=length?text:text[..(length-1)].TrimEnd()+"…";  // ↳ Kürzt lange Namen ohne Steuerzeichen.
    // Für das Modell: Jahreszeit, Wetter, Talindex und laufende Meldungen.
    internal string MarketFacts()=>Fit($"{SeasonName} · Tag {F.Day} · {PublicWeather} · Talindex {IndexText(TalIndex)} ({Percent(TalIndexChange)})"+  // ↳ Feste Fakten des Tages.
        (MarketToday.Count==0?" · heute keine Meldung":" · heute "+string.Join(", ",MarketToday.Select(n=>NewsKind(n.Kind)+" "+Content.Goods[n.Item].Name)))+WorldFacts(),300);  // ↳ Laufende Meldungen und, mit Weltmarkt-Modul, die Grundstimmung je Gruppe.
    // Die Wahl des Modells über den Fachbefehl. Nur einmal am Tag und nur aus der gespeicherten Auswahl.
    internal Result ChooseMarketNews(string id){  // ↳ Ändert die Meldung für morgen.
        if(S.Tape is not {Paused:false} t)return No("Die Börse im Tal ist aus.");  // ↳ Ohne Börse keine Wahl.
        if(t.Final)return No("Die Marktmeldung für morgen steht fest.");  // ↳ Höchstens eine Änderung.
        if(t.Options.FirstOrDefault(n=>n.Id==id) is not {} news)return No("Diese Meldung steht nicht zur Wahl.");  // ↳ Nur aus der Auswahl des Kerns.
        t.Next=id;t.Final=t.ByModel=true;Revision++;  // ↳ Abschluss mit Herkunft Modell.
        return Yes("Marktmeldung für morgen · "+NewsLabel(news));  // ↳ Nennt die Wahl.
    }  // ↳ Ende von ChooseMarketNews
    // Rückfall nach Zeitlimit oder Fehler: die Kernregel bleibt und ist für heute abgeschlossen.
    internal bool FinalizeMarket(string choice){  // ↳ Markiert die bestehende Wahl als endgültig.
        if(S.Tape is not {Paused:false,Final:false} t||t.Next!=choice)return false;  // ↳ Nur die unveränderte Wahl von heute.
        t.Final=true;return true;  // ↳ Herkunft bleibt die Kernregel.
    }  // ↳ Ende von FinalizeMarket
    // Zeile im Talboten. Leer ohne Börse oder vor dem ersten Tagesabschluss.
    public string MarketLine()=>S.Tape is {Paused:false,Index.Count:>1}?MarketIndexLine+" · "+MarketLead:"";  // ↳ Erst ab dem zweiten Punkt gibt es eine Änderung.
    // Vorderer Teil der Zeile: Talindex mit Änderung zum Vortag. Der Talbote zeigt ihn als Verweis zur Börse.
    public string MarketIndexLine=>$"Börse · Talindex {IndexText(TalIndex)} ({Percent(TalIndexChange)})";  // ↳ Index und Änderung.
    // Hinterer Teil: die neueste laufende Meldung oder die größte Bewegung der Nacht.
    public string MarketLead=>MarketToday.FirstOrDefault() is {} n?n.Cause:  // ↳ Heutige Meldung zuerst.
        MarketMovers(true,1).Concat(MarketMovers(false,1)).OrderByDescending(x=>Math.Abs(x.Move)).FirstOrDefault() is {Key:{} k} m?  // ↳ Sonst die größte Bewegung.
        $"{Content.Goods[k].Name} {Percent(m.Move)}":"ruhiger Handel";  // ↳ Ohne Bewegung ein ruhiger Handel.
}  // ↳ Ende von Valley

// Bloom Economy. Die Börse wählt jeden Morgen die Marktmeldung für morgen. Die Kernregel steht schon vor den
// Entscheidungen des Tages fest. Ein freigegebenes lokales Modell darf einmal am Tag eine andere Meldung aus derselben
// Auswahl wählen.
public sealed class MarketPulse:IBloomAdapter  // ↳ Tagesentscheidung der Börse.
{  // ↳ Beginn von MarketPulse
    public const string Key="economy.course";  // ↳ Kennung im Katalog und im Entscheidungsprotokoll.
    public ActionSpec Spec {get;}=new(Key,"economy",Pulse.NewDay,Authority.Dispatch,  // ↳ Tägliche Weltentscheidung mit Auftragsrecht.
        "Börse im Tal an, Modus Täglich automatisch","Keine Hofkosten","Marktmeldung für morgen aus Knappheit, Angebot, Saison und Kursstand wählen",  // ↳ Voraussetzung, Kosten und Nutzen.
        "Bewegt den Kurs einer Ware für einige Tage, höchstens bis zum Rand des Bands","Kandidaten aus Talfakten, Kurs bleibt im Band 0,82 bis 1,18",  // ↳ Risiko und Prüfung.
        ["market","households","climate","world"],Priority:5){Daily=true,  // ↳ Dieselben Abhängigkeiten wie die Tagesnachfrage.
        Brief="Du bist die Börse im Tal und wählst die Marktmeldung für morgen. Wähle die Meldung, die am besten zu Wetter, Jahreszeit, Knappheit, Angebot und Kursverlauf passt. Sie bewegt nur den Kurs einer Ware in festen Grenzen. Ohne klaren Anlass wähle ruhe."};  // ↳ Auftrag für das lokale Modell.
    public static string Name(string kind)=>Valley.NewsKind(kind);  // ↳ Name einer Art im Protokoll.
    public Snapshot Read(Valley v,Intention i){  // ↳ Auswahl und Fakten des Tages.
        if(i.Actor!=0)return Snapshot.Refuse("Kein Zugriff.","Hofleitung erforderlich.");  // ↳ Nur die Hofleitung.
        if(v.S.Tape is not {Paused:false} t)return Snapshot.Refuse("Die Börse im Tal ist aus.","Im Fenster Börse im Tal einschalten, die Hofsuche findet es unter „Börse“.");  // ↳ Ohne Börse keine Meldung.
        if(t.Final)return Snapshot.Refuse("Die Marktmeldung für morgen steht fest.","Morgen früh beginnt sie, danach wählt die Börse neu.");  // ↳ Nur eine Änderung am Tag.
        if(t.Next==null||t.Options.Count==0)return Snapshot.Refuse("Noch keine Auswahl für morgen.","Nach dem nächsten Tageswechsel.");  // ↳ Vor der ersten Nacht.
        var options=t.Options.Select(n=>new OptionNote(n.Id,v.NewsLabel(n)){Kind=n.Kind}).ToList();  // ↳ Dieselben Texte wie im Fenster.
        string facts=v.MarketFacts();  // ↳ Feste Fakten bis Mitternacht.
        string seal=facts+"/"+t.Next+"/"+string.Join("|",options.Select(o=>o.Label));  // ↳ Ändert sich nur mit Auswahl oder Tag.
        return new(facts,"",seal,options,t.Next,"Die Meldung bewegt ab morgen früh den Kurs einer Ware.","Gilt ab morgen früh."){  // ↳ Die Kernwahl steht schon fest.
            GardenFacts=facts,Settled=true};  // ↳ Nur eine Rückfrage, keine neue Entscheidung am Morgen.
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor!=0?No("Hofleitung erforderlich."):  // ↳ Nur die Hofleitung.
        v.Policy("economy").Mode!=Assistance.Autonomous?No("Die Marktmeldung wählt das Modell nur im Modus Täglich automatisch."):  // ↳ Klassisch bleibt die Kernregel.
        v.S.Tape is not {Paused:false,Final:false} t?No("Die Marktmeldung für morgen steht fest."):  // ↳ Höchstens eine Änderung.
        t.Options.Any(n=>n.Id==o.Id)?Yes("Marktmeldung geprüft."):No("Unbekannte Marktmeldung.");  // ↳ Nur aus der gespeicherten Auswahl.
    public Result Execute(Valley v,Intention i,OptionNote o)=>v.ChooseMarketNews(o.Id);  // ↳ Derselbe Befehl für jede Wahl.
}  // ↳ Ende von MarketPulse
