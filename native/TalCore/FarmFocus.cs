using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

// A farm may put its weight on a few classes of the village show. A medal of the show in
// that class proves the skill, the standing of the farm opens the places, and a choice runs
// at least one season. Households then add two percentage points for every product of the
// class at the farm stand and at their door. Any combination is possible, none is required.
public sealed record FocusEntry(string Class,int From)
{
    // The last day on which the focus counts, 0 while it runs on.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Until {get;init;}
    public bool On(int day)=>From<=day&&(Until==0||day<=Until);
}

public static class FocusBook
{
    public const int Bonus=2;
    // Places by rank: one from the second rank, two from the fourth, three from the sixth.
    static readonly int[] places=[0,1,1,2,2,3,3];
    public static int Places(int rank)=>places[Math.Clamp(rank,0,places.Length-1)];
    // The next rank that opens another place, -1 when all places are open.
    public static int NextRank(int rank){
        for(int r=rank+1;r<HonourBook.Ranks.Length;r++)if(Places(r)>Places(rank))return r;
        return -1;
    }
    // A focus counts for at least one season from its first day.
    public static int Earliest(FocusEntry e,int length)=>e.From+length-1;
    // Distinctions are only ever added, so the standing of a past day never sinks.
    internal static int RankAt(Chronicle c,int day)=>HonourBook.Rank(c.Honours.Where(h=>h.Day<=day).Sum(h=>HonourBook.ById[h.Id].Points));
    internal static int MedalBefore(Chronicle c,string key,int day){
        int best=0;
        foreach(var e in c.Judged)if(e.Class==key&&e.Day<day)best=Math.Max(best,ShowBook.Score(e).Medal);
        return best;
    }
    // Entries are appended with the next day as their start and only ever closed or, before
    // they start, taken back. Each rule follows from that, so honest play never fails here.
    // Called after the distinctions were checked, whose days decide the places.
    internal static bool Valid(Chronicle c,Farm f){
        if(c.Focus is not {} list)return true;
        // The list is created by the first choice and removed with the last pending one.
        if(list.Count==0)return false;
        int length=f.Options.Length,last=0;
        for(int i=0;i<list.Count;i++){
            var e=list[i];
            if(e==null||ShowBook.Class(e.Class)==null||e.From<last||e.From<=c.Since||e.From>f.Day+1||
                e.Until!=0&&e.Until!=Earliest(e,length)&&(e.Until<Earliest(e,length)||e.Until>f.Day)||
                MedalBefore(c,e.Class,e.From)==0)return false;
            last=e.From;
            for(int j=0;j<i;j++)if(list[j] is {} p&&p.Class==e.Class&&(p.Until==0||p.Until>=e.From))return false;
            int taken=0;
            foreach(var x in list)if(x!=null&&x.On(e.From))taken++;
            if(taken>Places(RankAt(c,e.From-1)))return false;
        }
        return true;
    }
}

public sealed partial class Valley
{
    IReadOnlyList<FocusEntry> FocusList=>S.Chronicle?.Focus??(IReadOnlyList<FocusEntry>)Array.Empty<FocusEntry>();
    public int FocusPlaces=>FocusBook.Places(Standing().Rank);
    // Places taken tomorrow, the first day of every new choice.
    public int FocusUsed=>FocusList.Count(e=>e.On(F.Day+1));
    public IReadOnlyList<FocusEntry> FocusEntries=>FocusList;
    public bool FocusOn(string key)=>FocusList.Any(e=>e.Class==key&&e.On(F.Day));
    // Percentage points a household adds at the farm stand and at its door for a product of a
    // class the farm focuses on today. Within a day this never changes: a choice starts the
    // next morning and an ended focus still counts on the day it was ended.
    public int Focus(string item)=>ShowBook.ClassOf(item) is {} c&&FocusOn(c.Key)?FocusBook.Bonus:0;
    // An agreed price may outlive the night in which a focus ends.
    internal int FocusBound(string item)=>ShowBook.ClassOf(item) is {} c&&FocusList.Any(e=>e.Class==c.Key)?FocusBook.Bonus:0;
    // The entry of a class that counts today or later, null without one.
    public FocusEntry? FocusOf(string key)=>FocusList.LastOrDefault(e=>e.Class==key&&(e.Until==0||e.Until>=F.Day));
    FocusEntry? Ahead(string key)=>FocusList.LastOrDefault(e=>e.Class==key&&e.On(F.Day+1));
    // Why a class cannot be chosen now, empty when it can.
    public string FocusBlock(string key){
        if(ShowBook.Class(key) is not {} c)return "Unbekannte Schauklasse.";
        if(Ahead(key) is {} run)return run.From>F.Day?"Beginnt morgen.":run.Until==0?"Läuft bereits.":$"Läuft noch bis Tag {run.Until}.";
        if(ClassMedal(key)==0)return $"Braucht eine Medaille der Dorfschau in {c.Name}.";
        int rank=Standing().Rank,open=FocusBook.Places(rank),next=FocusBook.NextRank(rank);
        string later=next<0?"":$" Der nächste Platz öffnet sich mit dem Rang {HonourBook.Ranks[next].Title}.";
        if(open==0)return $"Der erste Platz öffnet sich mit dem Rang {HonourBook.Ranks[next].Title}.";
        if(FocusUsed>=open)return (open==1?"Der Platz ist belegt.":$"Alle {open} Plätze sind belegt.")+later;
        return "";
    }
    public Result ChooseFocus(string key){
        string blocked=FocusBlock(key);
        if(blocked!="")return No(blocked);
        var entry=new FocusEntry(key,F.Day+1);
        (Annals.Focus??=[]).Add(entry);
        Revision++;
        return Yes($"Schwerpunkt {ShowBook.Class(key)!.Name} ab Tag {entry.From}. Haushalte zahlen für diese Klasse {FocusBook.Bonus} % mehr. "+
            $"Er läuft mindestens bis Tag {FocusBook.Earliest(entry,F.Options.Length)}.");
    }
    // A pending choice is taken back. A running focus ends today, or after its first season.
    public Result EndFocus(string key){
        if(ShowBook.Class(key) is not {} c)return No("Unbekannte Schauklasse.");
        var list=S.Chronicle?.Focus;
        int i=list?.FindLastIndex(e=>e.Class==key&&e.On(F.Day+1))??-1;
        if(i<0)return No($"{c.Name} ist kein laufender Schwerpunkt.");
        var e=list![i];
        if(e.From>F.Day){
            list.RemoveAt(i);
            if(list.Count==0)S.Chronicle!.Focus=null;
            Revision++;
            return Yes($"Schwerpunkt {c.Name} zurückgenommen.");
        }
        if(e.Until!=0)return No($"Der Schwerpunkt {c.Name} endet bereits nach Tag {e.Until}.");
        int until=Math.Max(F.Day,FocusBook.Earliest(e,F.Options.Length));
        list[i]=e with{Until=until};
        Revision++;
        return Yes(until==F.Day?$"Schwerpunkt {c.Name} gilt heute zum letzten Mal. Ab morgen ist der Platz frei.":
            $"Schwerpunkt {c.Name} endet nach Tag {until}, eine Jahreszeit nach seinem Beginn. Danach ist der Platz frei.");
    }
}
