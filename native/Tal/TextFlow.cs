using Godot;  // ↳ Nutzt die Schrift der Oberfläche zum Messen.
namespace Tal;  // ↳ Ordnet den Umbruch dem Tal zu.

// Wortweiser Umbruch für die Fließtexte der Oberfläche (BP-105.06). Eine Einheit bleibt bei ihrer Zahl:
// „21 °C“, „12,50 €“, „75 %“ oder „3,5 l“ stehen nie getrennt am Zeilenende und am Anfang der nächsten Zeile.
// Ein Maß mit Malzeichen wie „2 × 2 m“ bleibt ebenso in einer Zeile.
// Hint, Paragraph und die Zeilenzähler der Fenster nutzen dieselbe Regel, damit gezählte und gezeichnete Zeilen gleich bleiben.
// Steht in der letzten Zeile nur ein Wort, rückt ein Stück der vorigen Zeile mit hinab (Witwenregel in Widow). So endet ein Absatz
// nicht mit „Bedarf“ allein in der zweiten Zeile, und die Zahl der Zeilen bleibt gleich.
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
    // Versalzeilen wie die Ortszeile großer Fenster und die Kopfzeile der Seitenfenster stehen in Großbuchstaben. Ein Einheitenzeichen
    // hinter einer Zahl behält seine Schreibweise: „Beet 294 / 4 m²“ wird „BEET 294 / 4 m²“ statt „4 M²“, „12 kg“ nicht „12 KG“.
    // Wörter wie „Uhr“, „Stück“, „Min“ und „Std“ werden groß wie jedes andere Wort.
    internal static string Caps(string text)=>string.Create(text.Length,text,static (caps,source)=>{  // ↳ Ein neuer Text wie bisher bei ToUpperInvariant und gleich lang.
        source.AsSpan().ToUpperInvariant(caps);  // ↳ Zuerst alles in Großbuchstaben.
        for(int i=2;i<source.Length;i++){  // ↳ Sucht Wörter direkt hinter einer Ziffer und einem Leerzeichen.
            if(source[i-1]!=' '||source[i]==' '||!char.IsAsciiDigit(source[i-2]))continue;  // ↳ Andere Stellen bleiben groß.
            int end=source.IndexOf(' ',i);  // ↳ Ende des Worts oder -1 am Textende.
            var word=source.AsSpan(i,(end<0?source.Length:end)-i);  // ↳ Das Wort samt Satzzeichen wie in UnitWord.
            if(UnitWord(word)&&word.TrimEnd(".,;:!?)»«“”\"…") is not ("Uhr" or "Stück" or "Min" or "Std"))word.CopyTo(caps[i..]);  // ↳ Zeichen wie m², kg, l und °C stehen wie im Ausgangstext.
        }  // ↳ Ende der Suche nach Einheiten.
    });  // ↳ Ende von Caps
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
    // Ein Trenner am Rand einer Zeile entfällt, siehe Rimless. Die Liste gilt bis zum nächsten Aufruf. So legt das
    // Zeichnen in jedem Bild keine neue Liste an.
    readonly List<string> rows=[];  // ↳ Gemeinsamer Zeilenpuffer der Fließtexte.
    internal List<string> Rows(string text,float width,int size,bool keepEmpty=false){  // ↳ Liefert die Zeilen des Texts.
        rows.Clear();string line="",head="",last="",shutHead="",shutLast="";  // ↳ Laufende Zeile, ihr Anfang vor dem letzten Wort, dieses Wort und beides für die zuletzt abgeschlossene Zeile.
        foreach(var word in Words(text,keepEmpty)){  // ↳ Wort für Wort, Einheiten bei ihrer Zahl.
            string next=line==""?word:line+" "+word;  // ↳ Die Zeile mit dem nächsten Wort.
            if(line!=""&&Body.GetStringSize(next,fontSize:size).X>width){rows.Add(line);shutHead=head;shutLast=last;line=word;head="";last=word;}  // ↳ Zu breit: Die Zeile ist fertig, das Wort beginnt die nächste.
            else{head=line;last=word;line=next;}  // ↳ Passt noch: Das Wort bleibt in der Zeile. Anfang und Wort werden ohne neue Zeichenkette gemerkt.
        }  // ↳ Ende der Wörter
        rows.Add(line);  // ↳ Die letzte Zeile, auch wenn sie leer ist.
        if(rows.Count>1&&line.Length>0&&!line.Contains(' '))Widow(width,size,shutHead,shutLast);  // ↳ Nur ein Wort in der letzten Zeile. Ein Maß wie „2 × 2 m“ zählt als mehrere.
        for(int i=0;i<rows.Count;i++)rows[i]=Rimless(rows[i],i>0,i<rows.Count-1);  // ↳ Erst nach der Witwenregel, die am Trenner teilt. Die Zahl der Zeilen bleibt.
        return rows;  // ↳ Zeilen in Lesereihenfolge.
    }  // ↳ Ende von Rows
    // Zeile ohne Trenner am Rand (BP-105.06): Bricht ein Fließtext an einem „·“ oder an einem Schrägstrich mit mehreren
    // Leerzeichen davor wie in „Wetter   /   Regen“ um, entfällt der Trenner samt Leerzeichen, wie bei den Meldungen in Folded.
    // Früher endete der Bedarf in der Dorfansicht mit „Fisch 8 ·“, und bei etwas anderer Breite begann die nächste Zeile mit „·“.
    // Ein Bruch wie „0 / 3“ bleibt. Ohne Trenner am Rand bleibt die Zeile dieselbe Zeichenkette, es entsteht nichts Neues.
    static string Rimless(string row,bool front,bool back){  // ↳ front: Vor der Zeile brach der Text um. back: Nach ihr bricht er um.
        var s=row.AsSpan();int start=0,end=s.Length;  // ↳ Grenzen der Zeile.
        var tail=s.TrimEnd(' ');  // ↳ Die Zeile ohne Leerzeichen am Ende.
        if(back&&tail.Length>2&&(tail[^1]=='·'&&tail[^2]==' '||tail.EndsWith("  /")))end=tail[..^1].TrimEnd(' ').Length;  // ↳ Trenner am Zeilenende samt Leerzeichen davor.
        var core=s[..end];  // ↳ Die Zeile bis dorthin.
        if(front&&core.Length>2&&(core[0]=='·'&&core[1]==' '||core.StartsWith("/  ")))start=end-core[1..].TrimStart(' ').Length;  // ↳ Trenner am Zeilenanfang samt Leerzeichen danach.
        return start==0&&end==s.Length?row:row[start..end];  // ↳ Eine neue Zeichenkette nur, wenn ein Trenner entfällt.
    }  // ↳ Ende von Rimless
    // Witwenregel (BP-105.06): Steht in der letzten Zeile nur ein Wort, rückt ein Stück der vorigen Zeile mit hinab, wenn es mit ihm in die
    // Breite passt. Steht in der vorigen Zeile der Trenner „   /   “, rückt alles dahinter mit, etwa „Morgen · Sonnig 12 °C“ im Talboten.
    // Sonst rückt ihr letztes Wort nach, ein Trenner „·“ oder „/“ davor entfällt am Zeilenende. Die vorige Zeile behält mindestens zwei
    // Wörter, die Zahl der Zeilen bleibt gleich. Neue Zeichenketten entstehen nur in diesem Fall, nicht in jedem Bild jedes Absatzes.
    void Widow(float width,int size,string head,string last){  // ↳ head ist die vorige Zeile ohne ihr letztes Wort last.
        string prev=rows[^2],lone=rows[^1];  // ↳ Vorige Zeile und das einzelne Wort.
        int slash=prev.LastIndexOf("   /   ",StringComparison.Ordinal);  // ↳ Letzter Trenner mit Schrägstrich in der vorigen Zeile.
        if(slash>0&&prev.AsSpan(0,slash).Contains(' ')&&prev.Length>slash+7){  // ↳ Davor bleiben zwei Wörter, dahinter steht Text.
            string moved=prev[(slash+7)..]+" "+lone;  // ↳ Alles hinter dem Trenner mit dem einzelnen Wort.
            if(Body.GetStringSize(moved,fontSize:size).X<=width){rows[^2]=prev[..slash];rows[^1]=moved;return;}  // ↳ Passt es, bricht der Absatz am Trenner.
        }  // ↳ Ende des Trenners
        if(last.Length==0||last is "·" or "/")return;  // ↳ Ohne Wort zum Nachrücken bleibt der Umbruch.
        string rest=head.TrimEnd(' ','·','/');  // ↳ Die vorige Zeile ohne ihr letztes Wort. Ein Trenner am Zeilenende entfällt.
        if(!rest.Contains(' '))return;  // ↳ Sie behält mindestens zwei Wörter.
        string pair=last+" "+lone;  // ↳ Die neue letzte Zeile.
        if(Body.GetStringSize(pair,fontSize:size).X<=width){rows[^2]=rest;rows[^1]=pair;}  // ↳ Passt sie, bleiben es gleich viele Zeilen.
    }  // ↳ Ende von Widow
    // Eine Zeile, bei Enge zwei (UI_STANDARD): Erst wird die Schrift kleiner, höchstens bis zur Größe small der zweiten Zeile. Passt der
    // Text auch dann nicht, steht er in zwei Zeilen in der Größe small, getrennt nach Folded. Früher schrumpfte eine Meldung bis auf
    // 13 Punkte, bevor sie umbrach, und stand dann kleiner als eine noch längere Meldung in zwei Zeilen (BP-105.06). Die beiden Zeilen
    // stehen um y. Mit lift 0 bleibt die erste auf y und die zweite rückt darunter, wo über der Zeile kein Platz ist.
    void Twofold(string text,float x,float y,float w,int size,Color c,bool center=false,float step=19,int small=15,float lift=.5f){  // ↳ Für Hinweise, Meldungen und Zeilen in Fenstern mit Platz für eine zweite Zeile.
        var (first,rest)=Fold(text,w,BriefSize(small));  // ↳ Zeilen in der Größe, in der T die zweite Zeile mit der gewählten Textgröße zeichnet.
        if(rest==null){T(first,x,y,w,size,c,center);return;}  // ↳ Eine Zeile, höchstens bis small verkleinert. Ein einzelnes überlanges Wort bleibt ebenso allein.
        T(first,x,y-step*lift,w,small,c,center);  // ↳ Erste Zeile über der Mitte, mit lift 0 auf y.
        T(rest,x,y+step*(1-lift),w,small,c,center);  // ↳ Zweite Zeile darunter.
    }  // ↳ Ende von Twofold
    // Titel eines Seitenfensters in der Schrift der Namen (BP-105.06): eine Zeile, höchstens bis small verkleinert. Ist er auch dann zu
    // lang, etwa „Konstantinopeler Apfelquitte“, steht er in zwei Zeilen in small, getrennt nach Folded. Früher schrumpfte ein langer
    // Sortenname im Inspektor bis auf 15 Punkte und stand kaum größer als die Zeile darüber.
    void PanelTitle(string title,float x,float y,float w,int size,int small,Color c){  // ↳ Für MarkSide und MarkHeading.
        int real=BriefSize(small);  // ↳ Größe der Titelzeilen mit der gewählten Textgröße, wie T sie zeichnet.
        var (first,rest)=Fold(title,w,real,true);  // ↳ Eine Zeile oder die gemerkte Teilung.
        if(rest==null){T(first,x,y,w,size,c,false,true);return;}  // ↳ Eine Zeile, höchstens bis small verkleinert.
        T(first,x,y-(real+2)*.5f,w,small,c,false,true);  // ↳ Erste Zeile über der Mitte.
        T(rest,x,y+(real+2)*.5f,w,small,c,false,true);  // ↳ Zweite Zeile darunter.
    }  // ↳ Ende von PanelTitle
    // Zeilen einer Meldung oder eines Titels: eine Zeile, wenn der Text in size passt, sonst die Teilung von Folded. Mit serif misst sie
    // in der Schrift der Namen wie bei einem Titel.
    (string first,string? rest) Fold(string text,float w,int size,bool serif=false)=>(serif?display:Body).GetStringSize(text,fontSize:size).X<=w?(text,null):Folded(text,w,size,serif);  // ↳ Für Twofold, PanelTitle und die Lesbarkeitsprobe.
    // Trennstelle einer Meldung oder eines Titels in zwei Zeilen: Beide Zeilen passen in size, die längere ist so kurz wie möglich. Ein
    // Trenner „·“ oder „/“ hat Vorrang vor einem Leerzeichen und entfällt an der Trennstelle. So endet die erste Zeile am Beet nicht mit
    // „Knapp:“, und nach einem Geschenk steht „Brief in der Hofpost“ nicht allein in der zweiten. Einheit, Uhrzeit und Maß bleiben bei
    // ihrer Zahl, ein Bruch wie „0 / 3“ bleibt ganz. Ein Wort mit Bindestrich wie „Garten-Stiefmütterchen“ teilt sich nach dem
    // Bindestrich, wenn an keinem Leerzeichen beide Zeilen passen. Passt keine Teilung, gilt für Meldungen der Umbruch von Wrapped, ein
    // Titel bleibt einzeilig. Gemerkt je Text, Breite, Größe und Schrift: Beim Zeichnen entsteht keine neue Zeichenkette.
    readonly Dictionary<(string text,int width,int size,bool serif),(string first,string? rest)> folds=[];  // ↳ Gemerkte Trennstellen der Meldungen und Titel.
    (string first,string? rest) Folded(string text,float w,int size,bool serif=false){  // ↳ Für Fold.
        var key=(text,(int)w,size,serif);  // ↳ Text, Breite, Größe und Schrift.
        if(folds.TryGetValue(key,out var held))return held;  // ↳ Schon gemerkt.
        if(folds.Count>192)folds.Clear();  // ↳ Hält den Speicher klein.
        var font=serif?display:Body;  // ↳ Titel in der Schrift der Namen, Meldungen in der Fließschrift.
        (string first,string? rest) fallback=serif?(text,null):Wrapped(text,w,size),plain=fallback,marked=fallback,hyphen=fallback;  // ↳ Rückfall, wenn keine Teilung passt.
        float plainBest=float.MaxValue,markedBest=float.MaxValue,hyphenBest=float.MaxValue;  // ↳ Längere Zeile der besten Teilung ohne Trenner, mit Trenner und am Bindestrich.
        for(int i=1;i<text.Length-1;i++){  // ↳ Jede Stelle im Text.
            if(text[i]=='-'&&char.IsLetter(text[i-1])&&char.IsLetter(text[i+1])){  // ↳ Bindestrich in einem Wort wie „Wald-Vergissmeinnicht“.
                float joined=Math.Max(font.GetStringSize(text[..(i+1)],fontSize:size).X,font.GetStringSize(text[(i+1)..],fontSize:size).X);  // ↳ Der Bindestrich bleibt am Ende der ersten Zeile.
                if(joined<=w&&joined<hyphenBest){hyphenBest=joined;hyphen=(text[..(i+1)],text[(i+1)..]);}  // ↳ Beste Teilung an einem Bindestrich.
                continue;  // ↳ Weiter mit der nächsten Stelle.
            }  // ↳ Ende des Bindestrichs
            if(text[i]!=' ')continue;  // ↳ Sonst wird nur an Leerzeichen getrennt.
            string before=text[..i].TrimEnd(' '),after=text[(i+1)..].TrimStart(' ');  // ↳ Beide Teile ohne Leerzeichen am Rand.
            if(FractionSlash(text,before.Length-1)||FractionSlash(text,text.Length-after.Length))continue;  // ↳ Neben einem Bruchstrich wie in „0 / 3“ wird nicht getrennt.
            string head=before.TrimEnd('·','/').TrimEnd(' '),tail=after.TrimStart('·','/').TrimStart(' ');  // ↳ Ein Trenner am Rand entfällt.
            if(head.Length==0||tail.Length==0)continue;  // ↳ Beide Zeilen tragen Text.
            bool mark=head.Length<before.Length||tail.Length<after.Length;  // ↳ An dieser Stelle stand ein Trenner.
            int gap=tail.IndexOf(' ');  // ↳ Ende des ersten Worts der zweiten Zeile.
            if(!mark&&Glued(head,gap<0?tail:tail[..gap]))continue;  // ↳ Einheit und Maß bleiben bei ihrer Zahl.
            float longer=Math.Max(font.GetStringSize(head,fontSize:size).X,font.GetStringSize(tail,fontSize:size).X);  // ↳ Die längere Zeile.
            if(longer>w)continue;  // ↳ Beide Zeilen müssen passen.
            if(mark&&longer<markedBest){markedBest=longer;marked=(head,tail);}  // ↳ Beste Teilung an einem Trenner.
            else if(!mark&&longer<plainBest){plainBest=longer;plain=(head,tail);}  // ↳ Beste Teilung an einem Leerzeichen.
        }  // ↳ Ende der Stellen
        return folds[key]=markedBest<float.MaxValue?marked:plainBest<float.MaxValue?plain:hyphen;  // ↳ Ein Trenner geht vor, dann die ausgewogenste Teilung an einem Leerzeichen, zuletzt ein Bindestrich.
    }  // ↳ Ende von Folded
    // Ein Schrägstrich mit höchstens einem Leerzeichen auf einer Seite verbindet wie in „0 / 3“ oder „0,32 € / kWh“. Als Trenner steht er
    // zwischen mehreren Leerzeichen wie in „Garten   /   Aussaat“.
    static bool FractionSlash(string text,int at){  // ↳ Für Folded.
        if(at<0||at>=text.Length||text[at]!='/')return false;  // ↳ An dieser Stelle steht kein Schrägstrich.
        int left=0,right=0;  // ↳ Leerzeichen davor und dahinter.
        while(at-left>0&&text[at-left-1]==' ')left++;  // ↳ Zählt nach links.
        while(at+right+1<text.Length&&text[at+right+1]==' ')right++;  // ↳ Zählt nach rechts.
        return left<2||right<2;  // ↳ Mit weniger als zwei Leerzeichen auf einer Seite ist er ein Bruchstrich.
    }  // ↳ Ende von FractionSlash
    // Kurzfassung einer Zeile: Passt der Text auch in 13 Punkten nicht, endet er am letzten ganzen Satz oder vor dem letzten „ · “,
    // das noch passt. Der volle Text steht am Zeiger wie bei einer gekürzten Zeile. So endet keine Zeile mitten im Wort (BP-105.06).
    // Die Kurzfassung wird je Text und Breite gemerkt, beim Zeichnen entsteht keine neue Zeichenkette.
    readonly Dictionary<(string text,int width),string> gists=[];  // ↳ Gemerkte Kurzfassungen.
    void Gist(string text,float x,float y,float w,int size,Color c,bool right=false){  // ↳ Für Listenzeilen und Kopfzeilen mit genau einer Zeile.
        string shown=GistOf(text,w);  // ↳ Ganzer Text oder Kurzfassung.
        if(shown.Length<text.Length&&ScreenRect(new Rect2(x,y-size*.72f,w,size*1.44f)).HasPoint(hoverPoint))clippedAtPointer=text;  // ↳ Den vollen Text zeigt der Hinweis am Zeiger.
        T(shown,x,y,w,size,c,false,false,right);  // ↳ Zeichnet die Zeile.
    }  // ↳ Ende von Gist
    internal string GistOf(string text,float w){  // ↳ Für Zeichnen und Proben.
        var key=(text,(int)w);  // ↳ Text und Breite.
        if(gists.TryGetValue(key,out var held))return held;  // ↳ Schon gemerkt.
        if(gists.Count>256)gists.Clear();  // ↳ Hält den Speicher klein.
        string fit=text;  // ↳ Beginnt mit dem ganzen Text.
        while(Body.GetStringSize(fit,fontSize:13).X>w){  // ↳ Solange auch die kleinste Schrift nicht reicht.
            int stop=fit.LastIndexOf(". ",StringComparison.Ordinal),part=fit.LastIndexOf(" ·",StringComparison.Ordinal);  // ↳ Letztes Satzende und letzter Trenner.
            int cut=Math.Max(stop<0?-1:stop+1,part);  // ↳ Die spätere Stelle zuerst, ein Satz behält seinen Punkt.
            if(cut<=0)break;  // ↳ Ohne Stelle bleibt der Text, WriteSized kürzt ihn und die Regel „Zeile gekürzt“ meldet ihn.
            fit=fit[..cut].TrimEnd(' ','·');  // ↳ Entfernt den hinteren Teil samt Trenner.
        }  // ↳ Ende der Kürzung
        return gists[key]=fit;  // ↳ Merkt das Ergebnis.
    }  // ↳ Ende von GistOf
    // Namensliste in einer Zeile: so viele Namen, wie hinter lead in 13 Punkten passen, danach „und 7 weitere“. Mit season ab 0
    // nur die Waren dieser Jahreszeit. Gemerkt je Liste, Jahreszeit und Breite, die Namen entstehen nur beim ersten Zeichnen (BP-105.06).
    readonly Dictionary<(string key,int season,int width),string> listed=[];  // ↳ Gemerkte Listenzeilen.
    internal string Listed(string key,int season,string lead,string[] goods,float w)=>  // ↳ Für Klassen der Dorfschau und Schwerpunkte, auch für die Lesbarkeitsprobe.
        listed.TryGetValue((key,season,(int)w),out var held)?held:ListedLine(key,season,lead,goods,w);  // ↳ Gemerkte Zeile ohne neuen Speicher, sonst einmal neu.
    string ListedLine(string key,int season,string lead,string[] goods,float w){  // ↳ Eigene Methode: Die Auswahl nach Jahreszeit entsteht so nur beim ersten Zeichnen, nicht in jedem Bild.
        if(listed.Count>64)listed.Clear();  // ↳ Wenige Listen und Breiten.
        var names=goods.Where(k=>season<0||ShowBook.InSeason(k,season)).Select(k=>Valley.Content.Goods[k].Name).ToArray();  // ↳ Namen aus dem Warenkatalog.
        string line=lead+string.Join(", ",names);  // ↳ Zuerst alle Namen.
        for(int n=names.Length-1;n>0&&Body.GetStringSize(line,fontSize:13).X>w;n--)  // ↳ Ein Name weniger, solange die Zeile auch klein nicht passt.
            line=lead+string.Join(", ",names[..n])+(names.Length-n==1?" und ein weiterer":$" und {names.Length-n} weitere");  // ↳ Der Rest wird gezählt.
        return listed[(key,season,(int)w)]=line;  // ↳ Merkt die Zeile.
    }  // ↳ Ende von ListedLine
}  // ↳ Ende von Hud
