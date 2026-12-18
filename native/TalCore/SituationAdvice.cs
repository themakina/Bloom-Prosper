using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Bloom Advisor. The counsel already lists every current hint in the kernel's order.
// Here one of them is singled out for the moment. Accepting it books nothing. It only
// opens the matching place in the client and teaches the decision memory.
public sealed class SituationAdvice:IBloomAdapter  // ↳ Definiert die Klasse SituationAdvice mit IBloomAdapter
{  // ↳ Beginn von SituationAdvice
    public const string Key="advisor.next";  // ↳ Initialisiert Key mit "advisor.next"
    public static string Name(string kind)=>Enum.GetNames<AdviceGroup>().FirstOrDefault(n=>n.ToLowerInvariant()==kind)??kind;  // ↳ Name liefert Enum.GetNames<Advice… oder ersatzweise kind
    public ActionSpec Spec {get;}=new(Key,"advisor",Pulse.Open,Authority.Propose,  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
        "Aktuelle Hinweise des Hofrats","Keine Buchung","Den Hinweis wählen, der jetzt am meisten hilft",  // ↳ Übergibt "Aktuelle Hinweise des Hofrats"
        "Ein Hinweis ersetzt keine eigene Prüfung","Hofrat, nur vorhandene Hinweise",["risk","experience","memory"],Priority:5){Own=true,  // ↳ Übergibt "Ein Hinweis ersetzt keine eigene Prüfung"
        Brief="Du bist der Hofrat. Wähle den Hinweis, der dem Hof jetzt am meisten hilft. Fristen und Verluste von heute gehen vor. Beachte Uhrzeit, Wetter und was der Hof gewöhnlich befolgt."};  // ↳ Setzt Brief auf "Du bist der Hofrat. Wähle den Hinweis,…
    internal static IReadOnlyList<Recommendation> Hints(Valley v)=>v.Counsel().Where(r=>BloomDirectory.Key(r.Topic))  // ↳ Hints liefert ein Array aus v.Counsel().Where(r=>BloomDirectory.Key(r…
        .GroupBy(r=>r.Topic).Select(g=>g.First()).Take(4).ToArray();  // ↳ Ergänzt die Argumente von v.Counsel().Where(r…
    static OptionNote Note(Recommendation r){  // ↳ Definiert Note mit Rückgabetyp OptionNote
        string text=r.Title+" · "+r.Cause;  // ↳ Initialisiert text mit r.Title+" · "+r.Cause
        return new(r.Topic,text.Length>120?text[..119]+"…":text){Kind=r.Group.ToString().ToLowerInvariant()};  // ↳ Liefert eine neue Instanz mit (r.Topic,text.Length>120?text[..119]…
    }  // ↳ Ende von Note
    public Snapshot Read(Valley v,Intention i){  // ↳ Definiert Read mit Rückgabetyp Snapshot
        if(i.Actor!=0)return Snapshot.Refuse("Nur für die Hofleitung.","Eigenes Wissen verwenden.");  // ↳ Liefert Snapshot.Refuse("Nur für die Hofleitung."…, falls i.Actor!=0
        var hints=Hints(v);  // ↳ Initialisiert hints mit Hints(v)
        if(hints.Count==0)return Snapshot.Refuse("Der Hofrat hat gerade keinen Hinweis.","Später erneut fragen.");  // ↳ Liefert Snapshot.Refuse("Der Hofrat hat gerade…, falls hints.Count==0
        var options=hints.Select(Note).ToList();  // ↳ Initialisiert options mit eine Liste aus hints.Select(Note)
        string habit=v.HabitNote(Key,Name);  // ↳ Initialisiert habit mit v.HabitNote(Key,Name)
        string facts=$"Tag {v.F.Day} · {(int)v.F.Minutes/60:00}:{(int)v.F.Minutes%60:00} Uhr · {v.PublicWeather} · {v.Stock} von {v.Capacity} Lagerplätzen belegt"+  // ↳ Initialisiert facts mit $"Tag {v.F.Day} · {(int)v.F…
            (habit==""?"":" · "+habit);  // ↳ Ergänzt den Wert für facts
        string seal=facts+"/"+string.Join("|",hints);  // ↳ Initialisiert seal mit facts+"/"+string.Join("|",hints)
        return new(facts,"",seal,options,options[0].Id,hints[0].Effect,hints[0].Action){GardenFacts=facts};  // ↳ Liefert eine neue Instanz mit (facts,"",seal,options,options[0].Id,hints…
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor==0?Yes(o.Label):No("Nur für die Hofleitung.");  // ↳ Check liefert je nach i.Actor==0 entweder Yes(o.Label) oder No("Nur für die…
    public Result Execute(Valley v,Intention i,OptionNote o)=>Hints(v).FirstOrDefault(r=>r.Topic==o.Id) is {} hint?  // ↳ Execute liefert je nach Hints(v).FirstOrDefault(r… entweder Yes(hint.Action) oder No("Der Hinweis…
        Yes(hint.Action):No("Der Hinweis ist nicht mehr aktuell.");  // ↳ Ruft Yes mit hint.Action auf
}  // ↳ Ende von SituationAdvice
