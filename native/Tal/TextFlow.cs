using Godot;  // ↳ Nutzt die Schrift der Oberfläche zum Messen.
namespace Tal;  // ↳ Ordnet den Umbruch dem Tal zu.

// Wortweiser Umbruch für die Fließtexte der Oberfläche (BP-105.06). Eine Einheit bleibt bei ihrer Zahl:
// „21 °C“, „12,50 €“, „75 %“ oder „3,5 l“ stehen nie getrennt am Zeilenende und am Anfang der nächsten Zeile.
// Ein Maß mit Malzeichen wie „2 × 2 m“ bleibt ebenso in einer Zeile.
// Hint, Paragraph und die Zeilenzähler der Fenster nutzen dieselbe Regel, damit gezählte und gezeichnete Zeilen gleich bleiben.
public partial class Hud  // ↳ Ergänzt die Oberfläche um den gemeinsamen Umbruch.
{  // ↳ Beginn von Hud
    // Einheiten, Zeichen und Zählwörter, die direkt hinter einer Zahl stehen. Satzzeichen am Ende zählen nicht mit.
    internal static bool UnitWord(ReadOnlySpan<char> word)=>word.TrimEnd(".,;:!?)»«“”\"…") is  // ↳ „°C.“ und „€)“ gelten wie „°C“ und „€“.
        "€" or "%" or "‰" or "°C" or "°" or "ct" or "l" or "ml" or "m" or "cm" or "mm" or "km" or "m²" or "m³" or "ha"  // ↳ Geld, Anteile, Temperatur, Längen, Flächen und Mengen.
        or "m/s" or "km/h" or "l/h" or "l/m²" or "kg" or "g" or "t" or "h" or "min" or "Min" or "Std" or "s" or "kWh" or "Wh"  // ↳ Tempo, Gewichte, Zeiten und Energie.
        or "W" or "kW" or "N" or "Nm" or "Uhr" or "Stück";  // ↳ Leistung, Windkraft, Uhrzeit und Stückzahl.
    // Ein Maß wie „2 × 2 m“ oder „4 × 3“ bleibt ganz: Das Malzeichen hängt an der Zahl davor, die nächste Zahl am Malzeichen.
    // „3 × zum Brunnen“ trennt erst hinter dem Malzeichen, weil danach keine Zahl folgt.
    internal static bool Times(ReadOnlySpan<char> before,ReadOnlySpan<char> word)=>before.Length>0&&word.Length>0&&  // ↳ Nur direkt aufeinanderfolgende Wörter.
        (char.IsAsciiDigit(before[^1])&&word is "×"||before[^1]=='×'&&char.IsAsciiDigit(word[0]));  // ↳ Zahl vor dem Malzeichen oder Zahl dahinter.
    // Eine Einheit hängt an der vorigen Zahl, wenn diese mit einer Ziffer endet: „+12 %“, „(21 °C“, „1.200 €“. Dazu kommen Maße mit Malzeichen.
    internal static bool Glued(string before,string word)=>before.Length>0&&char.IsAsciiDigit(before[^1])&&UnitWord(word)||Times(before,word);  // ↳ Nur direkt aufeinanderfolgende Wörter.
    // Teilt Text an Leerzeichen und fügt jede Einheit an ihre Zahl. Mit keepEmpty bleiben doppelte Leerzeichen erhalten,
    // etwa vor und nach „·“. Ohne Einheit hinter einer Zahl liefert die Teilung das unveränderte Feld.
    internal static string[] Words(string text,bool keepEmpty=false){  // ↳ Liefert die Wörter für den Umbruch.
        var words=text.Split(' ',keepEmpty?StringSplitOptions.None:StringSplitOptions.RemoveEmptyEntries);  // ↳ Dieselbe Teilung wie bisher in Hint und Paragraph.
        int glued=0;  // ↳ Zahl der Einheiten, die an ihre Zahl rücken.
        for(int i=1;i<words.Length;i++)if(Glued(words[i-1],words[i]))glued++;  // ↳ Zählt zuerst, damit ohne Einheit nichts Neues entsteht.
        if(glued==0)return words;  // ↳ Häufigster Fall: Text ohne Zahl mit Einheit.
        var joined=new string[words.Length-glued];int n=0;  // ↳ Weniger Wörter, weil Einheiten mit ihrer Zahl ein Wort bilden.
        for(int i=0;i<words.Length;i++){  // ↳ Geht die ursprünglichen Wörter durch.
            if(i>0&&Glued(words[i-1],words[i]))joined[n-1]+=" "+words[i];  // ↳ Die Einheit folgt ihrer Zahl mit einem Leerzeichen.
            else joined[n++]=words[i];  // ↳ Jedes andere Wort bleibt für sich.
        }  // ↳ Ende der Wörter
        return joined;  // ↳ Wörter mit zusammenhängenden Einheiten.
    }  // ↳ Ende von Words
    // Zeilen eines Fließtexts bei gegebener Breite und Schriftgröße. Ein Wort beginnt eine neue Zeile, wenn es die
    // laufende Zeile zu breit macht. Ein einzelnes Wort über der Breite steht allein und wird beim Zeichnen verkleinert.
    // Die Liste gilt bis zum nächsten Aufruf. So legt das Zeichnen in jedem Bild keine neue Liste an.
    readonly List<string> rows=[];  // ↳ Gemeinsamer Zeilenpuffer der Fließtexte.
    internal List<string> Rows(string text,float width,int size,bool keepEmpty=false){  // ↳ Liefert die Zeilen des Texts.
        rows.Clear();string line="";  // ↳ Beginnt mit einer leeren Zeile.
        foreach(var word in Words(text,keepEmpty)){  // ↳ Wort für Wort, Einheiten bei ihrer Zahl.
            string next=line==""?word:line+" "+word;  // ↳ Die Zeile mit dem nächsten Wort.
            if(line!=""&&Body.GetStringSize(next,fontSize:size).X>width){rows.Add(line);line=word;}  // ↳ Zu breit: das Wort beginnt die nächste Zeile.
            else line=next;  // ↳ Passt noch: das Wort bleibt in der Zeile.
        }  // ↳ Ende der Wörter
        rows.Add(line);  // ↳ Die letzte Zeile, auch wenn sie leer ist.
        return rows;  // ↳ Zeilen in Lesereihenfolge.
    }  // ↳ Ende von Rows
}  // ↳ Ende von Hud
