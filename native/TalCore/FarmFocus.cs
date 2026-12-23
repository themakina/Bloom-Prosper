using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// A farm may put its weight on a few classes of the village show. A medal of the show in
// that class proves the skill, the standing of the farm opens the places, and a choice runs
// at least one season. Households then add two percentage points for every product of the
// class at the farm stand and at their door. Any combination is possible, none is required.
public sealed record FocusEntry(string Class,int From)  // ↳ Definiert den Datensatz FocusEntry
{  // ↳ Beginn von FocusEntry
    // The last day on which the focus counts, 0 while it runs on.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Until {get;init;}  // ↳ Definiert die Eigenschaft Until vom Typ int
    public bool On(int day)=>From<=day&&(Until==0||day<=Until);  // ↳ On liefert From<=day&&(Until==0||day<=Until)
}  // ↳ Ende von FocusEntry

public static class FocusBook  // ↳ Definiert die Klasse FocusBook
{  // ↳ Beginn von FocusBook
    public const int Bonus=2;  // ↳ Initialisiert Bonus mit 2
    // Places by rank: one from the second rank, two from the fourth, three from the sixth.
    static readonly int[] places=[0,1,1,2,2,3,3];  // ↳ Initialisiert places mit [0,1,1,2,2,3,3]
    public static int Places(int rank)=>places[Math.Clamp(rank,0,places.Length-1)];  // ↳ Places liefert places[Math.Clamp(rank,0,places.Length-1)]
    // The next rank that opens another place, -1 when all places are open.
    public static int NextRank(int rank){  // ↳ Definiert NextRank mit Rückgabetyp int
        for(int r=rank+1;r<HonourBook.Ranks.Length;r++)if(Places(r)>Places(rank))return r;  // ↳ Wiederholt den Schritt, solange r<HonourBook.Ranks.Length
        return -1;  // ↳ Liefert -1
    }  // ↳ Ende von NextRank
    // A focus counts for at least one season from its first day.
    public static int Earliest(FocusEntry e,int length)=>e.From+length-1;  // ↳ Earliest liefert e.From+length-1
    // Distinctions are only ever added, so the standing of a past day never sinks.
    internal static int RankAt(Chronicle c,int day)=>HonourBook.Rank(c.Honours.Where(h=>h.Day<=day).Sum(h=>HonourBook.ById[h.Id].Points));  // ↳ RankAt liefert HonourBook.Rank(c.Honours.Where(h=>h.Day<…
    internal static int MedalBefore(Chronicle c,string key,int day){  // ↳ Definiert MedalBefore mit Rückgabetyp int
        int best=0;  // ↳ Initialisiert best mit 0
        foreach(var e in c.Judged)if(e.Class==key&&e.Day<day)best=Math.Max(best,ShowBook.Score(e).Medal);  // ↳ Verarbeitet jedes e aus c.Judged
        return best;  // ↳ Liefert best
    }  // ↳ Ende von MedalBefore
    // Entries are appended with the next day as their start and only ever closed or, before
    // they start, taken back. Each rule follows from that, so honest play never fails here.
    // Called after the distinctions were checked, whose days decide the places.
    internal static bool Valid(Chronicle c,Farm f){  // ↳ Definiert Valid mit Rückgabetyp bool
        if(c.Focus is not {} list)return true;  // ↳ Liefert true, falls c.Focus is not {} list
        // The list is created by the first choice and removed with the last pending one.
        if(list.Count==0)return false;  // ↳ Liefert false, falls list.Count==0
        int length=f.Options.Length,last=0;  // ↳ Legt length, last vom Typ int an
        for(int i=0;i<list.Count;i++){  // ↳ Wiederholt den Schritt, solange i<list.Count
            var e=list[i];  // ↳ Initialisiert e mit list[i]
            if(e==null||ShowBook.Class(e.Class)==null||e.From<last||e.From<=c.Since||e.From>f.Day+1||  // ↳ Liefert false, falls e==null||ShowBook.Class(e.Class)=…
                e.Until!=0&&e.Until!=Earliest(e,length)&&(e.Until<Earliest(e,length)||e.Until>f.Day)||  // ↳ Verknüpft die Teilausdrücke mit &&
                MedalBefore(c,e.Class,e.From)==0)return false;  // ↳ Verknüpft die Teilausdrücke mit ==
            last=e.From;  // ↳ Setzt last auf e.From
            for(int j=0;j<i;j++)if(list[j] is {} p&&p.Class==e.Class&&(p.Until==0||p.Until>=e.From))return false;  // ↳ Wiederholt den Schritt, solange j<i
            int taken=0;  // ↳ Initialisiert taken mit 0
            foreach(var x in list)if(x!=null&&x.On(e.From))taken++;  // ↳ Verarbeitet jedes x aus list
            if(taken>Places(RankAt(c,e.From-1)))return false;  // ↳ Liefert false, falls taken>Places(RankAt(c,e.From-1))
        }  // ↳ Ende von Zählschleife
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Valid
}  // ↳ Ende von FocusBook

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    IReadOnlyList<FocusEntry> FocusList=>S.Chronicle?.Focus??(IReadOnlyList<FocusEntry>)Array.Empty<FocusEntry>();  // ↳ FocusList liefert S.Chronicle?.Focus oder ersatzweise (IReadOnlyList<Focus…
    public int FocusPlaces=>FocusBook.Places(Standing().Rank);  // ↳ FocusPlaces liefert FocusBook.Places(Standing().Rank)
    // Places taken tomorrow, the first day of every new choice.
    public int FocusUsed=>FocusList.Count(e=>e.On(F.Day+1));  // ↳ FocusUsed liefert FocusList.Count(e=>e.On(F.Day+1))
    public IReadOnlyList<FocusEntry> FocusEntries=>FocusList;  // ↳ FocusEntries liefert FocusList
    public bool FocusOn(string key)=>FocusList.Any(e=>e.Class==key&&e.On(F.Day));  // ↳ FocusOn liefert ob es einen Treffer in FocusList gibt
    // Percentage points a household adds at the farm stand and at its door for a product of a
    // class the farm focuses on today. Within a day this never changes: a choice starts the
    // next morning and an ended focus still counts on the day it was ended.
    public int Focus(string item)=>ShowBook.ClassOf(item) is {} c&&FocusOn(c.Key)?FocusBook.Bonus:0;  // ↳ Focus liefert je nach ShowBook.ClassOf(item) is… entweder FocusBook.Bonus oder 0
    // An agreed price may outlive the night in which a focus ends.
    internal int FocusBound(string item)=>ShowBook.ClassOf(item) is {} c&&FocusList.Any(e=>e.Class==c.Key)?FocusBook.Bonus:0;  // ↳ FocusBound liefert je nach ShowBook.ClassOf(item) is… entweder FocusBook.Bonus oder 0
    // The entry of a class that counts today or later, null without one.
    public FocusEntry? FocusOf(string key)=>FocusList.LastOrDefault(e=>e.Class==key&&(e.Until==0||e.Until>=F.Day));  // ↳ FocusOf liefert FocusList.LastOrDefault(e=>e.Class==key&&…
    FocusEntry? Ahead(string key)=>FocusList.LastOrDefault(e=>e.Class==key&&e.On(F.Day+1));  // ↳ Ahead liefert FocusList.LastOrDefault(e=>e.Class==key&&e…
    // Why a class cannot be chosen now, empty when it can.
    public string FocusBlock(string key){  // ↳ Definiert FocusBlock mit Rückgabetyp string
        if(ShowBook.Class(key) is not {} c)return "Unbekannte Schauklasse.";  // ↳ Liefert "Unbekannte Schauklasse.", falls ShowBook.Class(key) is not {} c
        if(Ahead(key) is {} run)return run.From>F.Day?"Beginnt morgen.":run.Until==0?"Läuft bereits.":$"Läuft noch bis Tag {run.Until}.";  // ↳ Liefert je nach run.From>F.Day entweder "Beginnt morgen." oder run.Until=…, falls Ahead(key) is {} run
        if(ClassMedal(key)==0)return $"Braucht eine Medaille der Dorfschau in {c.Name}.";  // ↳ Liefert $"Braucht eine Medaille der Dorfschau in…, falls ClassMedal(key)==0
        int rank=Standing().Rank,open=FocusBook.Places(rank),next=FocusBook.NextRank(rank);  // ↳ Legt rank, open, next vom Typ int an
        string later=next<0?"":$" Der nächste Platz öffnet sich mit dem Rang {HonourBook.Ranks[next].Title}.";  // ↳ Initialisiert later mit je nach next<0 entweder "" oder $" Der nächste…
        if(open==0)return $"Der erste Platz öffnet sich mit dem Rang {HonourBook.Ranks[next].Title}.";  // ↳ Liefert $"Der erste Platz öffnet sich mit dem Rang…, falls open==0
        if(FocusUsed>=open)return (open==1?"Der Platz ist belegt.":$"Alle {open} Plätze sind belegt.")+later;  // ↳ Liefert (open==1?"Der Platz ist belegt.":$"Alle…, falls FocusUsed>=open
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von FocusBlock
    public Result ChooseFocus(string key){  // ↳ Definiert ChooseFocus mit Rückgabetyp Result
        string blocked=FocusBlock(key);  // ↳ Initialisiert blocked mit FocusBlock(key)
        if(blocked!="")return No(blocked);  // ↳ Ruft No mit blocked auf, falls blocked!=""
        var entry=new FocusEntry(key,F.Day+1);  // ↳ Initialisiert entry mit ein neues Objekt vom Typ FocusEntry
        (Annals.Focus??=[]).Add(entry);  // ↳ Ergänzt entry in (Annals.Focus??=[])
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Schwerpunkt {ShowBook.Class(key)!.Name} ab Tag {entry.From}. Haushalte zahlen für diese Klasse {FocusBook.Bonus} % mehr. "+  // ↳ Ruft Yes auf
            $"Er läuft mindestens bis Tag {FocusBook.Earliest(entry,F.Options.Length)}.");  // ↳ Ergänzt die Argumente von Yes
    }  // ↳ Ende von ChooseFocus
    // A pending choice is taken back. A running focus ends today, or after its first season.
    public Result EndFocus(string key){  // ↳ Definiert EndFocus mit Rückgabetyp Result
        if(ShowBook.Class(key) is not {} c)return No("Unbekannte Schauklasse.");  // ↳ Meldet die Ablehnung „Unbekannte Schauklasse.“, falls ShowBook.Class(key) is not {} c
        var list=S.Chronicle?.Focus;  // ↳ Initialisiert list mit S.Chronicle?.Focus
        int i=list?.FindLastIndex(e=>e.Class==key&&e.On(F.Day+1))??-1;  // ↳ Initialisiert i mit list?.FindLastIndex… oder ersatzweise -1
        if(i<0)return No($"Für {c.Name} läuft kein Schwerpunkt.");  // ↳ Lehnt ab, wenn die Klasse nicht läuft. Der Satz passt auch zu „Wurzeln und Knollen“ (bis zum 23.12. „… ist kein laufender Schwerpunkt“).
        var e=list![i];  // ↳ Initialisiert e mit list![i]
        if(e.From>F.Day){  // ↳ Führt den Zweig aus, wenn e.From>F.Day
            list.RemoveAt(i);  // ↳ Ruft list.RemoveAt mit i auf
            if(list.Count==0)S.Chronicle!.Focus=null;  // ↳ Setzt S.Chronicle!.Focus auf null, falls list.Count==0
            Revision++;  // ↳ Erhöht Revision um eins
            return Yes($"Schwerpunkt {c.Name} zurückgenommen.");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung e.From>F.Day
        if(e.Until!=0)return No($"Der Schwerpunkt {c.Name} endet bereits nach Tag {e.Until}.");  // ↳ Ruft No auf, falls e.Until!=0
        int until=Math.Max(F.Day,FocusBook.Earliest(e,F.Options.Length));  // ↳ Initialisiert until mit den größeren Wert aus (F.Day,FocusBook.Earliest(e,F.Options…
        list[i]=e with{Until=until};  // ↳ Setzt list[i] auf eine Kopie von e mit angepassten Werten
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes(until==F.Day?$"Schwerpunkt {c.Name} gilt heute zum letzten Mal. Ab morgen ist der Platz frei.":  // ↳ Ruft Yes auf
            $"Schwerpunkt {c.Name} endet nach Tag {until}, eine Jahreszeit nach seinem Beginn. Danach ist der Platz frei.");  // ↳ Ergänzt die Argumente von Yes
    }  // ↳ Ende von EndFocus
}  // ↳ Ende von Valley
