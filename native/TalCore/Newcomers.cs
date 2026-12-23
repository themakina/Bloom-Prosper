using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-025.18 · Neue Bewerbungen über die Jahre. Personal.psv nennt je Person die Jahreszeit der Ankunft, die Jahreszeiten
// im Tal und die letzte Jahreszeit vor dem Wegzug. Wer im Tal ist, folgt allein aus dem Kalender, der Spielstand speichert
// dafür nichts. Eingestellte Personen bleiben, solange sie auf dem Hof arbeiten. Am ersten Morgen einer Jahreszeit meldet
// die Hofpost jede Ankunft und Rückkehr genau einmal. Ältere Spielstände zeigen beim Laden sofort die Bewerbungen ihrer
// Jahreszeit, nur die Meldungen früherer Jahreszeiten fehlen dort.
public sealed partial class Valley  // ↳ Ergänzt die Klasse Valley
{  // ↳ Beginn von Valley
    static readonly string[] seasonOf=["Frühlings","Sommers","Herbstes","Winters"];  // ↳ Wesfall der Jahreszeiten für „bis zum Ende des Sommers“.
    static readonly Dictionary<string,int> applicantIndex=Applicant.All.Select((a,i)=>(a.Key,i)).ToDictionary(x=>x.Key,x=>x.i);  // ↳ Stelle jeder Bewerbung in Personal.psv ohne Suche je Bild.
    (int Season,long Hired,IReadOnlyList<Applicant> List)? applicantList;  // ↳ Zwischenspeicher der Liste je Jahreszeit und Belegschaft.

    // Jahreszeiten seit dem ersten Frühling, dieselbe Zählung wie die Kapitel der Talgeschichte.
    int NewcomerSeason=>StoryCatalogue.SeasonIndex(F);  // ↳ 0 ist der Frühling im ersten Jahr, 5 der Sommer im zweiten.

    // Ist die Person in dieser Jahreszeit im Tal? Vor der Ankunft und nach dem Wegzug nicht, sonst nach ihren Jahreszeiten.
    public static bool InValley(Applicant a,int season)=>season>=a.Arrives&&(a.Leaves<0||season<=a.Leaves)&&(a.Seasons>>(season%4)&1)!=0;  // ↳ Rechnet allein aus den Angaben in Personal.psv.
    public bool InValley(Applicant a)=>InValley(a,NewcomerSeason);  // ↳ Dieselbe Frage für die laufende Jahreszeit.

    // Erste Jahreszeit des laufenden Aufenthalts. Ganzjährige Personen sind seit ihrer Ankunft da, Saisonkräfte seit Beginn ihrer Saison.
    static int StayStart(Applicant a,int season){  // ↳ Höchstens drei Jahreszeiten zurück, weil eine Saison kürzer als ein Jahr ist.
        if(a.Seasons==15)return a.Arrives;  // ↳ Ganzjährig im Tal.
        int s=season;  // ↳ Beginnt bei der gefragten Jahreszeit.
        for(int i=0;i<3&&s>a.Arrives&&InValley(a,s-1);i++)s--;  // ↳ Geht zurück, solange die Person schon davor im Tal war.
        return s;  // ↳ Erste Jahreszeit dieses Aufenthalts.
    }  // ↳ Ende von StayStart
    // Letzte Jahreszeit des laufenden Aufenthalts, -1 bei ganzjährigen Personen ohne Wegzug.
    static int StayEnd(Applicant a,int season){  // ↳ Höchstens drei Jahreszeiten voraus.
        if(a.Seasons==15)return a.Leaves;  // ↳ Ganzjährig bis zum Wegzug oder dauerhaft.
        int s=season;  // ↳ Beginnt bei der gefragten Jahreszeit.
        for(int i=0;i<3&&InValley(a,s+1);i++)s++;  // ↳ Geht vor, solange die Person danach noch im Tal ist.
        return s;  // ↳ Letzte Jahreszeit dieses Aufenthalts.
    }  // ↳ Ende von StayEnd

    // Bewerbungen im Fenster Personal: alle Personen im Tal und alle Beschäftigten, die neueste Ankunft zuerst. Bei gleicher
    // Ankunft gilt die Reihenfolge aus Personal.psv, zu Spielbeginn stehen also Tomke bis Bogdan wie bisher in der Liste.
    public IReadOnlyList<Applicant> Applicants{get{  // ↳ Liefert eine geteilte, unveränderliche Liste.
        int season=NewcomerSeason;long hired=0;  // ↳ Laufende Jahreszeit und Bits der Beschäftigten.
        if(S.Staff is {} book)foreach(var w in book.Crew)if(!w.Left&&applicantIndex.TryGetValue(w.Key,out int n))hired|=1L<<n;  // ↳ Beschäftigte bleiben in der Liste, auch außerhalb ihrer Jahreszeiten.
        if(applicantList is {} known&&known.Season==season&&known.Hired==hired)return known.List;  // ↳ Unverändert seit dem letzten Aufruf.
        var list=Applicant.All.Select((a,i)=>(a,i)).Where(x=>(hired>>x.i&1)!=0||InValley(x.a,season))  // ↳ Im Tal oder auf dem Hof beschäftigt.
            .OrderByDescending(x=>InValley(x.a,season)?StayStart(x.a,season):x.a.Arrives).ThenBy(x=>x.i).Select(x=>x.a).ToList().AsReadOnly();  // ↳ Neueste Ankunft oder Rückkehr zuerst.
        applicantList=(season,hired,list);  // ↳ Merkt die Liste bis zur nächsten Änderung.
        return list;  // ↳ Liefert die Liste.
    }}  // ↳ Ende von Applicants

    // Satz zur Saison: „jeden Sommer“, „jeden Herbst und Winter“ oder „von Frühling bis Herbst“.
    static string SeasonRange(int seasons){  // ↳ Die Jahreszeiten liegen lückenlos im Jahreskreis.
        int first=Enumerable.Range(0,4).First(i=>(seasons>>i&1)!=0&&(seasons>>((i+3)%4)&1)==0);  // ↳ Beginn der Saison im Jahreskreis.
        int count=Enumerable.Range(0,4).Count(i=>(seasons>>i&1)!=0);  // ↳ Zahl der Jahreszeiten.
        string Name(int i)=>Content.Seasons[(first+i)%4];  // ↳ Name der i-ten Jahreszeit ab Beginn.
        return count switch{1=>$"jeden {Name(0)}",2=>$"jeden {Name(0)} und {Name(1)}",_=>$"von {Name(0)} bis {Name(count-1)}"};  // ↳ Eine, zwei oder drei Jahreszeiten.
    }  // ↳ Ende von SeasonRange

    // Zeile im Fenster Personal unter dem Lebenslauf: wie lange die Person im Tal bleibt.
    public string StayText(Applicant a){  // ↳ Kurz genug für eine Zeile in der Spalte der Bewerbung.
        if(Employee(a.Key) is {} w)return $"Arbeitet seit Tag {w.Since} auf deinem Hof";  // ↳ Beschäftigte bleiben unabhängig von der Jahreszeit.
        int season=NewcomerSeason;  // ↳ Laufende Jahreszeit.
        if(!InValley(a,season))return AwayText(a);  // ↳ Außerhalb der Liste nur der Grund.
        int end=StayEnd(a,season);  // ↳ Letzte Jahreszeit dieses Aufenthalts.
        if(a.Leaves>=0&&(end==a.Leaves||a.Seasons==15))  // ↳ Zieht nach diesem Aufenthalt weiter.
            return $"Im Tal bis Ende {Content.Seasons[a.Leaves%4]}, Jahr {a.Leaves/4+1}   ·   zieht dann weiter";  // ↳ Zum Beispiel „bis Ende Herbst, Jahr 1“.
        if(a.Seasons!=15)  // ↳ Saisonkraft mit wiederkehrender Saison.
            return $"Im Tal {SeasonRange(a.Seasons)}{(a.Leaves>=0?$" bis Jahr {a.Leaves/4+1}":"")}   ·   diesmal bis Ende {Content.Seasons[end%4]}";  // ↳ Zum Beispiel „jeden Sommer und Herbst“.
        return a.Arrives==0?"Bleibt dauerhaft im Tal":$"Im Tal seit {StorySeason(a.Arrives)}   ·   bleibt dauerhaft";  // ↳ Ganzjährig, seit Spielbeginn oder seit der Ankunft.
    }  // ↳ Ende von StayText

    // Grund, warum eine Person gerade kein Angebot annimmt, leer für Personen im Tal.
    public string AwayText(Applicant a){  // ↳ Dieselben Wörter in HireBlock und im Fenster.
        int season=NewcomerSeason;  // ↳ Laufende Jahreszeit.
        if(InValley(a,season))return "";  // ↳ Im Tal gibt es keinen Grund.
        if(season<a.Arrives)return $"{a.Name} ist noch nicht im Tal.";  // ↳ Die Ankunft liegt noch vor dem Hof.
        if(a.Leaves>=0&&season>a.Leaves)return $"{a.Name} hat das Tal verlassen.";  // ↳ Nach dem Wegzug kommt die Person nicht wieder.
        int next=season+1;  // ↳ Sucht die nächste Jahreszeit im Tal.
        while(!InValley(a,next))next++;  // ↳ Höchstens drei Schritte, weil jede Saison wiederkehrt.
        return $"{a.Name} ist erst im {Content.Seasons[next%4]} wieder im Tal.";  // ↳ Zum Beispiel „erst im Sommer wieder im Tal“.
    }  // ↳ Ende von AwayText

    // Text der Hofpost zur Ankunft oder Rückkehr samt Dauer des Aufenthalts.
    static string ArrivalText(Applicant a,int season){  // ↳ Zum Beispiel „Neu im Tal: Jakob Wendt, …“.
        string who=a.Male?"Er":"Sie";  // ↳ Fürwort für den zweiten Satz.
        string head=season==a.Arrives?$"Neu im Tal: {a.Name}, {a.Trade}, sucht {ContractName(a.Wish)}.":  // ↳ Erste Ankunft mit Beruf.
            $"{a.Name} ist wieder im Tal und sucht {ContractName(a.Wish)}.";  // ↳ Rückkehr einer Saisonkraft.
        int end=StayEnd(a,season);  // ↳ Letzte Jahreszeit dieses Aufenthalts.
        string stay=a.Leaves>=0&&end==a.Leaves?$" {who} zieht nach dem {Content.Seasons[end%4]} weiter.":  // ↳ Letzter Aufenthalt im Tal.
            a.Seasons!=15?$" {who} bleibt bis zum Ende des {seasonOf[end%4]} und kommt{(a.Leaves>=0?$" bis Jahr {a.Leaves/4+1}":"")} jedes Jahr wieder.":  // ↳ Saisonkraft.
            a.Leaves>=0?$" {who} bleibt bis zum Ende des {seasonOf[a.Leaves%4]} von Jahr {a.Leaves/4+1}.":"";  // ↳ Ganzjährig mit späterem Wegzug, sonst dauerhaft.
        return head+stay+" Die Bewerbung liegt im Fenster Personal.";  // ↳ Der Hinweis führt über das Ziel „crew“ ins Fenster.
    }  // ↳ Ende von ArrivalText

    // Läuft in CloseDate direkt nach NewMorning. Nur am ersten Morgen einer Jahreszeit vergleicht sie die Jahreszeit davor
    // mit der neuen und meldet jede Ankunft und Rückkehr genau einmal. Beschäftigte erhalten keine Meldung.
    void NewcomersMorning(){  // ↳ Schreibt höchstens eine Meldung je Person und Jahreszeit.
        int season=NewcomerSeason;  // ↳ Die Jahreszeit des neuen Morgens.
        if(F.Date!=1||season<=0)return;  // ↳ Nur am ersten Tag einer Jahreszeit, der erste Frühling hat keinen Vorgänger.
        foreach(var a in Applicant.All)  // ↳ In der Reihenfolge aus Personal.psv.
            if(InValley(a,season)&&!InValley(a,season-1)&&Employee(a.Key)==null)  // ↳ Neu oder wieder im Tal und nicht schon auf dem Hof.
                AddNotice(ArrivalText(a,season),BulletinKind.Farm,0,"crew");  // ↳ Hofpost mit dem Weg ins Fenster Personal.
    }  // ↳ Ende von NewcomersMorning

    // Anlass zum Urlaubswunsch aus Personal.psv, mit Leerzeichen am Ende. Die Wahl hängt nur von Hof, Person und Tag ab.
    string LeaveReason(Worker w,int day){  // ↳ Bleibt beim Laden gleich, weil nichts davon gespeichert wird.
        var reasons=w.Card.Reasons;  // ↳ Anlässe der Person.
        return reasons.Count==0?"":reasons[(int)(StaffRoll(S.Seed,w.Card.Number,day,11)*reasons.Count)]+" ";  // ↳ Eigene Zufallsfolge 11, getrennt von Krankheit und Urlaubswunsch.
    }  // ↳ Ende von LeaveReason
}  // ↳ Ende von Valley
