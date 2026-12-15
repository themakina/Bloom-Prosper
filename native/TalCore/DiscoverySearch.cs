using System.Text;
namespace Tal;

public static class DiscoverySearch
{
    // Match German spelling variants and one keyboard slip. Short prefixes stay exact.
    public static string Normalize(string term)=>Umlauts(Letters(term));
    static string Umlauts(string text)=>text.Replace("ae","a").Replace("oe","o").Replace("ue","u");
    static string Letters(string term){
        var s=new StringBuilder(term.Length);
        foreach(var c in term.ToLowerInvariant()){
            if(c=='ß')s.Append("ss");
            else if(char.IsLetterOrDigit(c))s.Append(c switch{'ä'=>'a','ö'=>'o','ü'=>'u',_=>c});
            else if(s.Length>0&&s[^1]!=' ')s.Append(' ');
        }
        return s.ToString().Trim();
    }
    // A missing letter may create an accidental digraph (Prozent -> Proent).
    // Keep that spelling for a second attempt, once per query and only for the affected words.
    public readonly record struct Query{
        internal string[] Words {get;}
        internal string[]? Literal {get;}
        public int Length=>Words?.Length??0;
        internal Query(string[] words,string[]? literal){Words=words;Literal=literal;}
    }
    public static Query Prepare(string text){
        string literal=Letters(text);
        string normal=Umlauts(literal);
        return new(normal.Split(' ',StringSplitOptions.RemoveEmptyEntries),
            normal==literal?null:literal.Split(' ',StringSplitOptions.RemoveEmptyEntries));
    }
    static bool Close(ReadOnlySpan<char> x,ReadOnlySpan<char> y){
        if(y.Length>x.Length)return Close(y,x);
        if(x.Length-y.Length>1)return false;
        int i=0;
        while(i<y.Length&&x[i]==y[i])i++;
        if(i==y.Length)return true;
        if(x.Length!=y.Length)return x[(i+1)..].SequenceEqual(y[i..]);
        if(x[(i+1)..].SequenceEqual(y[(i+1)..]))return true;
        return i+1<y.Length&&x[i]==y[i+1]&&x[i+1]==y[i]&&x[(i+2)..].SequenceEqual(y[(i+2)..]);
    }
    public static int Rank(string normalizedTitle,string normalizedText,string[] tokens){
        return Rank(normalizedTitle,normalizedText,new Query(tokens,null));
    }
    public static int Rank(string normalizedTitle,string normalizedText,Query tokens){
        int score=0;
        for(int i=0;i<tokens.Length;i++){
            string term=tokens.Words[i];
            string? other=tokens.Literal?[i];
            if(normalizedTitle.StartsWith(term,StringComparison.Ordinal))continue;
            if(normalizedTitle.Contains(term,StringComparison.Ordinal)){score++;continue;}
            if(normalizedText.Contains(term,StringComparison.Ordinal)){score+=2;continue;}
            if(term.Length<4)return -1;
            var found=false;
            ReadOnlySpan<char> words=normalizedText;
            while(!words.IsEmpty){
                int end=words.IndexOf(' ');
                var word=end<0?words:words[..end];
                if(Close(word,term)||other!=null&&other!=term&&Close(word,other)){found=true;break;}
                if(end<0)break;
                words=words[(end+1)..];
            }
            if(!found)return -1;
            score+=5;
        }
        return score;
    }
}
