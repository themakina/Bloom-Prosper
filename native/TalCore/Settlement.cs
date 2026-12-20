using Bloom;  // ↳ Verwendet die Betragsprüfung des Hofs und seine Auftragsergebnisse.
using static Bloom.Result;  // ↳ Meldet die Wirkung oder den Grund einer abgelehnten Baugrenze.
namespace Tal;  // ↳ Ordnet das Wohnviertel der bestehenden Talsimulation zu.

public sealed record SettlementView(int Homes,int Residents,string Name,int Demand,int Attraction,decimal Trade,  // ↳ Zeigt Größe, heutige Nachfrage und ihre messbaren Grundlagen.
    int NextDay,string Reason,int Zoned,int StartHomes,int Streak){  // ↳ Vereint den heutigen Bestand und die Herkunft der Wohnplätze.
    public int? NinthHomeDay {get;init;}  // ↳ Erster Morgen mit dem zugezogenen neunten Haushalt, bei neun Starthäusern ohne Einzugsdatum.
    public string Origin=>$"Start {StartHomes} · Zuzug {Homes-StartHomes}"+(StartHomes==9?" · Großdorf ab Start":  // ↳ Unterscheidet die vorgefundene Größe von jedem späteren Zuzug.
        NinthHomeDay is int day?$" · 9. Haus ab Tag {day}":"");  // ↳ Nur eine abgeschlossene Dreierfolge belegt die Schwelle.
}  // ↳ Die Auskunft gehört zur Ansicht und wird nicht als eigener Spielstand gespeichert.

public sealed record SettlementDay(int Day,int Attraction,decimal Trade);  // ↳ Belegt einen guten Tag mit dem damaligen Hofzustand und tatsächlichen Zahlungen.
public sealed class SettlementBook  // ↳ Behält pro Zuwachs drei Belege sowie höchstens zwei laufende Tage.
{  // ↳ Beginn des Wohnviertelbuchs
    public int Zoned=Valley.HomeLimit;  // ↳ Ohne Eingriff ist Platz für alle vorgesehenen Wohnungen.
    public List<SettlementDay> Progress=[];  // ↳ Höchstens 39 Tagesbelege genügen vom kleinsten Start bis zur Vollbelegung.
}  // ↳ Ende des Wohnviertelbuchs

public sealed partial class Valley  // ↳ Das Wohnviertel verändert weder die Käuferkonten noch die Grundstücke.
{  // ↳ Beginn der Ortsentwicklung
    public const int HomeLimit=16;  // ↳ Begrenzt die Zahl der Häuser im zusätzlichen Viertel.
    const int SettlementDays=3,SettlementGoal=50,PointsPerEuro=5;  // ↳ Ein weiteres Haus setzt drei aufeinanderfolgende Tage mit jeweils mindestens 50 Punkten voraus.
    static int InitialHomes(uint seed)=>3*(1+(int)(Mix(seed,315)%3));  // ↳ Leitet drei, sechs oder neun Häuser ohne Verbrauch anderer Zufallsfolgen ab.
    public int QuarterSize=>InitialHomes(S.Seed)+(S.Settlement?.Progress.Count??0)/SettlementDays;  // ↳ Der Bildaufbau liest die Größe ohne Listen, Suchen oder neue Objekte.
    static int HousingDemand(int attraction,decimal trade)=>Math.Min(100,attraction+(int)Math.Min(60m,decimal.Floor(trade*PointsPerEuro)));  // ↳ Je 20 Cent Hofkauf bringen einen Punkt bis höchstens 60 Handelspunkten.
    internal static decimal RemainingPurchases(int attraction,decimal trade)=>Math.Max(0,(SettlementGoal-attraction)/(decimal)PointsPerEuro-trade);  // ↳ Zieht bereits bezahlte Cent vor der Rundung ab, auch wenn sie noch keinen vollen Punkt ergeben.
    static decimal FarmPurchases(State state,int day){  // ↳ Liest ausschließlich die verbuchten Käufe beim Hof.
        decimal sum=0;  // ↳ Fehlende Haushaltseinträge früherer Höfe stehen für keinen nachgewiesenen Kauf.
        if(state.Budgets is {} book)foreach(var entry in book.Entries)if(entry.Day==day)sum+=entry.Farm;  // ↳ Fachmarktumsatz, Löhne und bloße Angebote bleiben außen vor.
        return sum;  // ↳ Nimmt keine zusätzliche Buchung vor.
    }  // ↳ Ende der Umsatzermittlung
    int FarmAttraction(){  // ↳ Wertet vorhandene Bepflanzung und tatsächlich gebaute Orte am Hof aus.
        int kinds=F.Tiles.Where(t=>t.Crop!="").Select(t=>t.Crop).Distinct().Take(5).Count();  // ↳ Jede aktive Beetkultur zählt nur einmal, auch auf geteilten Beeten.
        int trees=0;bool pond=false,terrace=false;  // ↳ Mehrere gleichartige Anlagen erhöhen den Wert nur bis zur jeweiligen Grenze.
        foreach(var site in S.Sites){  // ↳ Prüft die aktuell aufgestellten Objekte.
            if(site.Owner!=0)continue;  // ↳ Gemeinschaftsflächen und fremde Häuser zählen nicht zum eigenen Hof.
            if(site.Kind=="apple")trees++;  // ↳ Alle Obstsorten teilen sich den Standorttyp des Obstbaums.
            if(site.Kind=="pond")pond=true;  // ↳ Nur der eigene Teich trägt zum Wert bei.
            if(site.Kind=="terrace")terrace=true;  // ↳ Eine oder mehrere Terrassen bringen denselben Beitrag.
        }  // ↳ Ende der Hofaufnahme
        return kinds*10+Math.Min(trees,2)*10+(pond?15:0)+(terrace?15:0);  // ↳ Bis zu 50 Punkte für Kulturen, 20 für Bäume und 30 für Aufenthaltsorte.
    }  // ↳ Ende der Hofbewertung
    public SettlementView Settlement(){  // ↳ Erstellt eine Vorschau ohne Fortschritt oder Änderungen am Spielstand.
        int homes=QuarterSize,zoned=S.Settlement?.Zoned??HomeLimit;  // ↳ Auch ältere Höfe besitzen eine eindeutige Startgröße.
        int streak=(S.Settlement?.Progress.Count??0)%SettlementDays;  // ↳ Vollständige Folgen sind bereits als Häuser gezählt.
        int attraction=FarmAttraction();  // ↳ Liest die heutige Hofgestaltung.
        decimal trade=FarmPurchases(S,F.Day);  // ↳ Berücksichtigt den bereits bezahlten Handel des laufenden Tages.
        int demand=HousingDemand(attraction,trade);  // ↳ Verwendet die gleiche Rechnung wie beim Tagesabschluss.
        string name=homes switch{<6=>"Weiler",<9=>"Dorf",<13=>"Großdorf",_=>"Kleinstadt"};  // ↳ Die Größenklasse folgt der wirklichen Belegung.
        int next=homes>=zoned?0:F.Day+SettlementDays-streak;  // ↳ Der Einzug erfolgt frühestens am Morgen nach der vollständigen Folge.
        string reason=homes>=HomeLimit?"Alle Wohnplätze sind belegt.":homes>=zoned?"Baugrenze erreicht. Erhöhe sie für weitere Häuser.":  // ↳ Unterscheidet die endgültige und die selbst gewählte Grenze.
            demand<SettlementGoal?$"Heute fehlen {SettlementGoal-demand} von {SettlementGoal} Punkten. Bei gleicher Anziehung reichen {Euro.Show(RemainingPurchases(attraction,trade))} mehr an Hofkäufen.":  // ↳ Gibt bei zu geringer Nachfrage einen konkreten Ansatz.
            $"Heute genug Nachfrage. Noch {SettlementDays-streak} gute Tagesabschlüsse bis zum Einzug.";  // ↳ Der laufende Tag zählt erst nach dem Abschluss.
        int start=InitialHomes(S.Seed);  // ↳ Der Weltstartwert bestimmt die ursprüngliche Belegung unabhängig von späteren Baugrenzen.
        int? ninth=start<9&&homes>=9?S.Settlement!.Progress[(9-start)*SettlementDays-1].Day+1:null;  // ↳ Der letzte nötige Abend bringt das neunte Haus am Folgetag, auch nach Unterbrechungen.
        return new(homes,homes,name,demand,attraction,trade,next,reason,zoned,start,streak){NinthHomeDay=ninth};  // ↳ Zeigt einmalig den tatsächlichen Übergang, ohne dabei eine Meldung oder Zahlung auszulösen.
    }  // ↳ Ende der Ortsvorschau
    public Result ZoneHomes(int limit){  // ↳ Setzt die Obergrenze für künftige Einzüge.
        if(limit is <0 or >HomeLimit)return No($"Wähle eine Baugrenze von 0 bis {HomeLimit} Häusern.");  // ↳ Eine ungültige Wahl verändert den bisherigen Stand nicht.
        if(limit==(S.Settlement?.Zoned??HomeLimit))return Yes("Die Baugrenze bleibt unverändert.");  // ↳ Wiederholte Bedienung lässt auch die laufende Folge unverändert.
        var book=S.Settlement??=new();  // ↳ Legt das Buch erst bei einer wirksamen Änderung oder einem guten Tag an.
        book.Zoned=limit;  // ↳ Auch eine Grenze unter dem heutigen Bestand ist zulässig.
        if(limit<=QuarterSize)EndStreak(book);  // ↳ Beim Anhalten verfallen offene Tage, bestehende Häuser bleiben erhalten.
        Revision++;  // ↳ Macht die neue Grenze für die Bedienoberfläche sichtbar.
        return Yes(limit<=QuarterSize?"Neubau pausiert. Alle Häuser bleiben erhalten.":$"Baugrenze auf {limit} Häuser gesetzt.");  // ↳ Bestätigt die Wirkung ohne Kosten oder Abriss.
    }  // ↳ Ende der Baugrenzenwahl
    static void EndStreak(SettlementBook book){  // ↳ Verwirft nur die noch unvollständige Folge.
        int rest=book.Progress.Count%SettlementDays;  // ↳ Kein abgeschlossener Einzug wird rückgängig gemacht.
        if(rest>0)book.Progress.RemoveRange(book.Progress.Count-rest,rest);  // ↳ Entfernt höchstens die letzten zwei Einträge.
    }  // ↳ Ende der Unterbrechung
    void SettleNight(int day){  // ↳ Läuft einmal nach der Abrechnung des abgeschlossenen Tages.
        if(QuarterSize>=(S.Settlement?.Zoned??HomeLimit))return;  // ↳ Gesperrte Tage begründen keinen späteren Einzug.
        int attraction=FarmAttraction();  // ↳ Eine vorübergehende Vorschau zählt nicht als Gestaltung.
        decimal trade=FarmPurchases(S,day);  // ↳ Verwendet das Datum des abgeschlossenen Berichts, nicht das neue Kalenderdatum.
        if(HousingDemand(attraction,trade)<SettlementGoal){  // ↳ Ein zu schwacher Tag unterbricht die Folge.
            if(S.Settlement is {} current)EndStreak(current);  // ↳ Ohne Fortschritt ist kein zusätzliches Speicherfeld erforderlich.
            return;  // ↳ Belässt die vorhandene Zahl an Häusern.
        }  // ↳ Ende der Unterbrechungsprüfung
        var book=S.Settlement??=new();  // ↳ Startet bei alten Höfen ausschließlich ab dem ersten tatsächlich beobachteten guten Tag.
        book.Progress.Add(new(day,attraction,trade));  // ↳ Jeder dritte Beleg erhöht die abgeleitete Hauszahl genau einmal.
    }  // ↳ Ende der Tagesabrechnung
    internal static bool ValidSettlement(State state){  // ↳ Prüft gespeicherte Folgen vor dem Laden und Schreiben.
        if(state.Settlement is not {} book)return true;  // ↳ Ein älterer Hof benötigt keine nachträglich erfundenen Nachweise.
        int start=InitialHomes(state.Seed),today=state.Farm.Day;  // ↳ Der Start ist an die Ortskennung gebunden.
        if(book.Zoned is <0 or >HomeLimit||book.Progress==null||book.Progress.Count>(HomeLimit-start)*SettlementDays)return false;  // ↳ Begrenzt Bauziel und gesamte Geschichte.
        int previous=0;  // ↳ Jeder Tag darf höchstens einmal belegt sein.
        for(int i=0;i<book.Progress.Count;i++){  // ↳ Prüft auch die offenen Tage des nächsten Hauses.
            var entry=book.Progress[i];  // ↳ Liest den belegten Tagesabschluss.
            if(entry==null||entry.Day<=previous||entry.Day>=today||i%SettlementDays!=0&&entry.Day!=previous+1)return false;  // ↳ Zwischen Häusern sind Pausen möglich, innerhalb einer Folge nicht.
            if(entry.Attraction is <0 or >100 or 5 or 95||entry.Attraction%5!=0)return false;  // ↳ Zehnerbeiträge mit null, einem oder zwei Fünfzehnern ergeben weder 5 noch 95.
            if(!Euro.Valid(entry.Trade)||entry.Trade>4*HouseholdBook.Purse||HousingDemand(entry.Attraction,entry.Trade)<SettlementGoal)return false;  // ↳ Verlangt bezahlbare Centbeträge und eine ausreichende Tagesnachfrage.
            if(entry.Day>today-HouseholdBook.Days&&entry.Trade!=FarmPurchases(state,entry.Day))return false;  // ↳ Vergleicht alle noch verfügbaren Kaufbelege mit den vier Haushaltsbüchern.
            if(entry.Day<=today-HouseholdBook.Days&&state.Farm.Reports.LastOrDefault(r=>r.Day==entry.Day)?.Log is {} log&&entry.Trade>log.Income.Values.Sum())return false;  // ↳ Nach Ende des Haushaltsbuchs begrenzt die noch belegte Tageseinnahme die Hofkäufe.
            previous=entry.Day;  // ↳ Hält die zeitliche Reihenfolge fest.
        }  // ↳ Ende der Belegprüfung
        return book.Progress.Count%SettlementDays==0||previous==today-1&&start+book.Progress.Count/SettlementDays<book.Zoned;  // ↳ Offene Folgen müssen bis gestern reichen und dürfen nicht gesperrt sein.
    }  // ↳ Ende der Speicherprüfung
}  // ↳ Ende der Ortsentwicklung
