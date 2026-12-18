using System.Text;  // ↳ Importiert System.Text
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static class DiscoverySearch  // ↳ Definiert die Klasse DiscoverySearch
{  // ↳ Beginn von DiscoverySearch
    // Match German spelling variants and one keyboard slip. Short prefixes stay exact.
    public static string Normalize(string term)=>Umlauts(Letters(term));  // ↳ Normalize liefert Umlauts(Letters(term))
    static string Umlauts(string text)=>text.Replace("ae","a").Replace("oe","o").Replace("ue","u");  // ↳ Umlauts liefert text.Replace("ae","a").Replace("oe","o")…
    static string Letters(string term){  // ↳ Definiert Letters mit Rückgabetyp string
        var s=new StringBuilder(term.Length);  // ↳ Initialisiert s mit ein neues Objekt vom Typ StringBuilder
        foreach(var c in term.ToLowerInvariant()){  // ↳ Verarbeitet jedes c aus term.ToLowerInvariant()
            if(c=='ß')s.Append("ss");  // ↳ Hängt "ss" an s an, falls c=='ß'
            else if(char.IsLetterOrDigit(c))s.Append(c switch{'ä'=>'a','ö'=>'o','ü'=>'u',_=>c});  // ↳ Sonst gilt die Bedingung char.IsLetterOrDigit(c)
            else if(s.Length>0&&s[^1]!=' ')s.Append(' ');  // ↳ Sonst gilt die Bedingung s.Length>0&&s[^1]!=' '
        }  // ↳ Ende von Schleife über term.ToLowerInvariant()
        return s.ToString().Trim();  // ↳ Liefert s.ToString().Trim()
    }  // ↳ Ende von Letters
    // A missing letter may create an accidental digraph (Prozent -> Proent).
    // Keep that spelling for a second attempt, once per query and only for the affected words.
    public readonly record struct Query{  // ↳ Definiert den Datensatz Query
        internal string[] Words {get;}  // ↳ Definiert die Eigenschaft Words vom Typ string[]
        internal string[]? Literal {get;}  // ↳ Definiert die Eigenschaft Literal vom Typ string[]?
        public int Length=>Words?.Length??0;  // ↳ Length liefert Words?.Length oder ersatzweise 0
        internal Query(string[] words,string[]? literal){Words=words;Literal=literal;}  // ↳ Initialisiert eine Instanz von Query
    }  // ↳ Ende von Query
    public static Query Prepare(string text){  // ↳ Definiert Prepare mit Rückgabetyp Query
        string literal=Letters(text);  // ↳ Initialisiert literal mit Letters(text)
        string normal=Umlauts(literal);  // ↳ Initialisiert normal mit Umlauts(literal)
        return new(normal.Split(' ',StringSplitOptions.RemoveEmptyEntries),  // ↳ Liefert eine neue Instanz mit (normal.Split(' ',StringSplitOptions…
            normal==literal?null:literal.Split(' ',StringSplitOptions.RemoveEmptyEntries));  // ↳ Übergibt normal==literal?null:literal.Split(' '…
    }  // ↳ Ende von Prepare
    static bool Close(ReadOnlySpan<char> x,ReadOnlySpan<char> y){  // ↳ Definiert Close mit Rückgabetyp bool
        if(y.Length>x.Length)return Close(y,x);  // ↳ Liefert Close(y,x), falls y.Length>x.Length
        if(x.Length-y.Length>1)return false;  // ↳ Liefert false, falls x.Length-y.Length>1
        int i=0;  // ↳ Initialisiert i mit 0
        while(i<y.Length&&x[i]==y[i])i++;  // ↳ Wiederholt den Block, solange i<y.Length&&x[i]==y[i]
        if(i==y.Length)return true;  // ↳ Liefert true, falls i==y.Length
        if(x.Length!=y.Length)return x[(i+1)..].SequenceEqual(y[i..]);  // ↳ Liefert x[(i+1)..].SequenceEqual(y[i..]), falls x.Length!=y.Length
        if(x[(i+1)..].SequenceEqual(y[(i+1)..]))return true;  // ↳ Liefert true, falls x[(i+1)..].SequenceEqual(y[(i+1)..])
        return i+1<y.Length&&x[i]==y[i+1]&&x[i+1]==y[i]&&x[(i+2)..].SequenceEqual(y[(i+2)..]);  // ↳ Liefert i+1<y.Length&&x[i]==y[i+1]&&x[i+1]==y[i…
    }  // ↳ Ende von Close
    public static int Rank(string normalizedTitle,string normalizedText,string[] tokens){  // ↳ Definiert Rank mit Rückgabetyp int
        return Rank(normalizedTitle,normalizedText,new Query(tokens,null));  // ↳ Liefert Rank(normalizedTitle,normalizedText,new…
    }  // ↳ Ende von Rank
    public static int Rank(string normalizedTitle,string normalizedText,Query tokens){  // ↳ Definiert Rank mit Rückgabetyp int
        int score=0;  // ↳ Initialisiert score mit 0
        for(int i=0;i<tokens.Length;i++){  // ↳ Wiederholt den Schritt, solange i<tokens.Length
            string term=tokens.Words[i];  // ↳ Initialisiert term mit tokens.Words[i]
            string? other=tokens.Literal?[i];  // ↳ Initialisiert other mit tokens.Literal?[i]
            if(normalizedTitle.StartsWith(term,StringComparison.Ordinal))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls normalizedTitle.StartsWith(term…
            if(normalizedTitle.Contains(term,StringComparison.Ordinal)){score++;continue;}  // ↳ Führt den Zweig aus, wenn normalizedTitle.Contains(term…
            if(normalizedText.Contains(term,StringComparison.Ordinal)){score+=2;continue;}  // ↳ Führt den Zweig aus, wenn normalizedText.Contains(term…
            if(term.Length<4)return -1;  // ↳ Liefert -1, falls term.Length<4
            var found=false;  // ↳ Initialisiert found mit false
            ReadOnlySpan<char> words=normalizedText;  // ↳ Initialisiert words mit normalizedText
            while(!words.IsEmpty){  // ↳ Wiederholt den Block, solange !words.IsEmpty
                int end=words.IndexOf(' ');  // ↳ Initialisiert end mit words.IndexOf(' ')
                var word=end<0?words:words[..end];  // ↳ Initialisiert word mit je nach end<0 entweder words oder words[..end]
                if(Close(word,term)||other!=null&&other!=term&&Close(word,other)){found=true;break;}  // ↳ Führt den Zweig aus, wenn Close(word,term)||other!=null&&other!…
                if(end<0)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls end<0
                words=words[(end+1)..];  // ↳ Setzt words auf words[(end+1)..]
            }  // ↳ Ende von while-Schleife
            if(!found)return -1;  // ↳ Liefert -1, falls !found
            score+=5;  // ↳ Ergänzt score um 5
        }  // ↳ Ende von Zählschleife
        return score;  // ↳ Liefert score
    }  // ↳ Ende von Rank
}  // ↳ Ende von DiscoverySearch
