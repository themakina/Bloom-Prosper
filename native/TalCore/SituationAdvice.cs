using Bloom;
using static Bloom.Result;
namespace Tal;

// Bloom Advisor. The counsel already lists every current hint in the kernel's order.
// Here one of them is singled out for the moment. Accepting it books nothing. It only
// opens the matching place in the client and teaches the decision memory.
internal sealed class SituationAdvice:IBloomAdapter
{
    public const string Key="advisor.next";
    public static string Name(string kind)=>Enum.GetNames<AdviceGroup>().FirstOrDefault(n=>n.ToLowerInvariant()==kind)??kind;
    public ActionSpec Spec {get;}=new(Key,"advisor",Pulse.Open,Authority.Propose,
        "Aktuelle Hinweise des Hofrats","Keine Buchung","Den Hinweis wählen, der jetzt am meisten hilft",
        "Ein Hinweis ersetzt keine eigene Prüfung","Hofrat, nur vorhandene Hinweise",["risk","experience","memory"],Priority:5){Own=true,
        Brief="Du bist der Hofrat. Wähle den Hinweis, der dem Hof jetzt am meisten hilft. Fristen und Verluste von heute gehen vor. Beachte Uhrzeit, Wetter und was der Hof gewöhnlich befolgt."};
    internal static IReadOnlyList<Recommendation> Hints(Valley v)=>v.Counsel().Where(r=>BloomDirectory.Key(r.Topic))
        .GroupBy(r=>r.Topic).Select(g=>g.First()).Take(4).ToArray();
    static OptionNote Note(Recommendation r){
        string text=r.Title+" · "+r.Cause;
        return new(r.Topic,text.Length>120?text[..119]+"…":text){Kind=r.Group.ToString().ToLowerInvariant()};
    }
    public Snapshot Read(Valley v,Intention i){
        if(i.Actor!=0)return Snapshot.Refuse("Nur für die Hofleitung.","Eigenes Wissen verwenden.");
        var hints=Hints(v);
        if(hints.Count==0)return Snapshot.Refuse("Der Hofrat hat gerade keinen Hinweis.","Später erneut fragen.");
        var options=hints.Select(Note).ToList();
        string habit=v.HabitNote(Key,Name);
        string facts=$"Tag {v.F.Day} · {(int)v.F.Minutes/60:00}:{(int)v.F.Minutes%60:00} Uhr · {v.PublicWeather} · {v.Stock} von {v.Capacity} Lagerplätzen belegt"+
            (habit==""?"":" · "+habit);
        string seal=facts+"/"+string.Join("|",hints);
        return new(facts,"",seal,options,options[0].Id,hints[0].Effect,hints[0].Action){GardenFacts=facts};
    }
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor==0?Yes(o.Label):No("Nur für die Hofleitung.");
    public Result Execute(Valley v,Intention i,OptionNote o)=>Hints(v).FirstOrDefault(r=>r.Topic==o.Id) is {} hint?
        Yes(hint.Action):No("Der Hinweis ist nicht mehr aktuell.");
}
