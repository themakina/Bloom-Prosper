namespace Tal;

public sealed record Term(string Name,string Aliases,string Meaning,string Example,string Topic,string Related)
{
    internal string TitleKey {get;}=DiscoverySearch.Normalize(Name);
    internal string SearchKey {get;}=DiscoverySearch.Normalize(Name+" "+Aliases+" "+Meaning+" "+Example);
}

public static class Glossary
{
    public static readonly IReadOnlyList<Term> Terms=Read();
    static readonly Dictionary<string,string> ByTopic=Terms.GroupBy(t=>t.Topic)
        .ToDictionary(g=>g.Key,g=>string.Join(" ",g.Select(t=>t.Name+" "+t.Aliases)));
    public static string Keywords(string topic)=>ByTopic.GetValueOrDefault(topic,"");
    static System.Collections.ObjectModel.ReadOnlyCollection<Term> Read(){
        List<Term> terms=[];
        HashSet<string> titles=[];
        using var stream=typeof(Glossary).Assembly.GetManifestResourceStream("Begriffe.psv")!;
        using var file=new StreamReader(stream);
        while(file.ReadLine() is {} row){
            if(row.Trim().Length==0)continue;
            var a=row.Split('|');
            if(a.Length!=6||a.Any(string.IsNullOrWhiteSpace)||!titles.Add(DiscoverySearch.Normalize(a[0]))||
                a[4]==a[5]||!Explanation.All.ContainsKey(a[4])||!Explanation.All.ContainsKey(a[5]))
                throw new InvalidDataException("Doppelter Begriff, Lücke oder unbekanntes Ziel bei "+a[0]);
            terms.Add(new(a[0],a[1],a[2],a[3],a[4],a[5]));
        }
        if(terms.Count==0)throw new InvalidDataException("Begriffe fehlen.");
        return terms.AsReadOnly();
    }
    public static Term[] Search(string input,string context){
        var tokens=DiscoverySearch.Prepare(input);
        return Terms.Select(t=>(term:t,rank:DiscoverySearch.Rank(t.TitleKey,t.SearchKey,tokens)))
            .Where(x=>x.rank>=0).OrderBy(x=>x.rank)
            .ThenBy(x=>x.term.Topic==context?0:x.term.Related==context?1:2)
            .ThenBy(x=>x.term.TitleKey,StringComparer.Ordinal).Select(x=>x.term).ToArray();
    }
}
