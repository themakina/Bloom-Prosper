using Godot;  // ↳ Nutzt Farben, Punkte und Linien von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet das Fenster dem Tal zu.

// BP-066.11 · Seitenfenster „Börse im Tal“: Talindex mit dem Verlauf der letzten Tage, Wochenmarkt und laufende
// Marktmeldungen, die Meldung für morgen mit ihrer Herkunft, die größten Bewegungen der letzten Nacht und der Schalter der Börse. Unten führt
// ein Verweis zur Ansicht Weltmarkt (WorldBoard.cs, BP-066.12). Das Fenster
// rechnet nichts selbst. Kurse, Meldungen und Auswahl stammen aus MarketCourse.cs. Einstiege: der Verweis in der ersten
// Marktzeile des Talboten und die Hofsuche unter „Börse“, „Kurs“, „Aktie“ und „Talindex“.
public partial class Hud  // ↳ Ergänzt die Bedienung um die Börse im Tal.
{  // ↳ Beginn von Hud
    // Für die Proben: Breite eines Textes in der Leseschrift ohne Vergrößerung durch die Einstellungen.
    internal float MarketWidth(string text,int size)=>Body.GetStringSize(text,fontSize:size).X;  // ↳ Misst wie T bei normaler Schrift.
    // Für die Proben: die Zeilen unter „Heute“, wie das Fenster sie schreibt. Zuerst der Wochenmarkt, dann laufende Meldungen.
    internal IReadOnlyList<(string Text,string Value,int Level)> MarketRows{get{  // ↳ Höchstens drei Zeilen mit Farbe nach dem Vorzeichen.
        var rows=new List<(string Text,string Value,int Level)>();  // ↳ Gesammelte Zeilen.
        int weekday=V.MarketWeekday;var (weekly,all)=V.MarketGoods;  // ↳ Wochenmarkt heute und betroffene Waren.
        if(weekday!=0&&weekly>0)rows.Add((MarketDay(weekday,weekly,all),Valley.Percent(weekday),weekday));  // ↳ Freitag, Samstag oder Montag.
        foreach(var n in V.MarketToday.Take(3-rows.Count)){var (text,value)=MarketRow(n);rows.Add((text,value,V.CourseLevel(n.Item)));}  // ↳ Laufende Meldungen mit ihrem Kurs.
        return rows;  // ↳ Liefert die Zeilen.
    }}  // ↳ Ende von MarketRows
    // Zeile zum Wochenmarkt: wie viele Waren mit Kurs heute zusätzlich gefragt sind oder weniger.
    internal static string MarketDay(int weekday,int weekly,int all)=>$"{(weekday>0?"Wochenmarkt":"Nach dem Markt")}   ·   {weekly} von {all} Waren";  // ↳ Die übrigen Waren folgen nur ihrem Kurs.
    // Eine laufende Meldung: Ware und Art links, heutiger Kurs rechts.
    internal static (string Text,string Value) MarketRow(MarketNews n,int level)=>  // ↳ Für Fenster und Breitenprobe.
        ($"{Valley.Content.Goods[n.Item].Name}   ·   {Valley.NewsKind(n.Kind)}",Valley.Percent(level));  // ↳ Zwei Spalten, der Kurs unter der Spaltenüberschrift.
    (string Text,string Value) MarketRow(MarketNews n)=>MarketRow(n,V.CourseLevel(n.Item));  // ↳ Mit dem heutigen Kurs.
    internal const int MarketText=277;  // ↳ Breite der linken Spalte, rechts bleibt Platz für den Kurs.
    // Schreibt einen Text in höchstens most Zeilen. Was nicht passt, kürzt die letzte Zeile mit Auslassungspunkten.
    void MarketLines(string text,float x,float y,float w,Color c,int size,int line,int most){  // ↳ Wie Hint, aber begrenzt.
        string s="";int lines=1;  // ↳ Laufende Zeile und ihre Nummer.
        foreach(var part in text.Split(' ')){  // ↳ Wort für Wort.
            string next=s==""?part:s+" "+part;  // ↳ Zeile mit dem nächsten Wort.
            if(lines<most&&s!=""&&Body.GetStringSize(next,fontSize:size).X>w){T(s,x,y,w,size,c);y+=line;s=part;lines++;}  // ↳ Neue Zeile, solange erlaubt.
            else s=next;  // ↳ Wort passt oder letzte Zeile.
        }  // ↳ Ende der Wörter
        T(s,x,y,w,size,c);  // ↳ Letzte Zeile, bei Überlänge gekürzt.
    }  // ↳ Ende von MarketLines

    void MarketBoard(){  // ↳ Zeichnet das Seitenfenster.
        if(marketWorld){WorldBoard();return;}  // ↳ Unteransicht Weltmarkt (BP-066.12) im selben Fenster.
        Side($"Markt   /   Tag {F.Day}","Börse im Tal",610);  // ↳ Rahmen mit Titel und Schließen, endet über der Werkzeugleiste.
        if(!V.MarketOn){MarketOff();return;}  // ↳ Ohne laufende Börse nur Erklärung und Schalter.
        var tape=V.Tape!;  // ↳ Die laufende Börse.
        // Talindex: Mittel aller Kurse, 100 ist das langjährige Mittel.
        T("Talindex",Left,238,170,15,Sub);  // ↳ Beschriftung.
        T(Valley.IndexText(V.TalIndex),Left,268,110,26,Ink,false,true);  // ↳ Heutiger Stand groß.
        int change=V.TalIndexChange;  // ↳ Änderung zum Vortag in Promillepunkten.
        T(tape.Index.Count>1?$"{Valley.Percent(change)} zum Vortag":"Verlauf ab der ersten Nacht",Left+116,270,Span-116,15,change<0?Rust:Green);  // ↳ Richtung in Farbe.
        MarketChart(tape.Index,new(Left,290,Span,46));  // ↳ Verlauf der letzten bis zu 28 Tage.
        // Heute laufende Meldungen.
        T("Heute",Left,356,MarketText,15,Sub);T("Kurs",Left+MarketText,356,Span-MarketText,15,Sub,false,false,true);  // ↳ Überschrift und Spaltenkopf.
        var rows=MarketRows;  // ↳ Höchstens drei Zeilen.
        if(rows.Count==0){T("Heute läuft keine Marktmeldung.",Left,378,Span,15,Fade);T("Die Kurse folgen Schwung und Zufall.",Left,400,Span,15,Fade);}  // ↳ Ruhiger Markt in zwei Zeilen der Meldungsliste (BP-105.05).
        for(int i=0;i<rows.Count;i++){  // ↳ Eine Zeile je Wochenmarkt oder Meldung.
            T(rows[i].Text,Left,378+22*i,MarketText,15,Ink);  // ↳ Wochenmarkt oder Ware und Art.
            T(rows[i].Value,Left+MarketText,378+22*i,Span-MarketText,15,rows[i].Level<0?Rust:Green,false,false,true);  // ↳ Wirkung oder Kurs rechtsbündig.
        }  // ↳ Ende der Zeilen
        // Meldung für morgen mit Herkunft der Wahl.
        T($"Morgen   ·   {V.MarketSource}",Left,446,Span,15,Sub);  // ↳ Wahl der Kernregel oder des lokalen Modells.
        if(V.MarketTomorrow is {} next){  // ↳ Gewählte Meldung.
            T(next.Kind==MarketNews.Calm?"Ruhiger Markttag":MarketTitle(next),Left,470,Span,16,Ink,false,true);  // ↳ Ware und Art.
            T(next.Kind==MarketNews.Calm?$"Keine Meldung, {V.MarketChoices.Count} standen zur Wahl":MarketReach(next),Left,492,Span,15,Ink);  // ↳ Erwartete Wirkung.
            if(next.Kind!=MarketNews.Calm)MarketLines(next.Cause,Left,514,Span,Fade,15,19,2);  // ↳ Anlass in höchstens zwei Zeilen.
        }  // ↳ Ende der Meldung für morgen
        // Größte Bewegungen der letzten Nacht, steigende links, fallende rechts.
        T("Größte Bewegungen der letzten Nacht",Left,562,Span,15,Sub);  // ↳ Überschrift.
        var up=V.MarketMovers(true,2);var down=V.MarketMovers(false,2);  // ↳ Je zwei Waren.
        for(int i=0;i<2;i++){  // ↳ Zwei Zeilen.
            if(i<up.Count){string move=MarketMove(up[i].Key,up[i].Move);T(move,Left,584+22*i,MoveWidth,MoveSize(move),Green);}  // ↳ Steigender Kurs in der linken Hälfte.
            if(i<down.Count){string move=MarketMove(down[i].Key,down[i].Move);T(move,Left+177,584+22*i,MoveWidth,MoveSize(move),Rust);}  // ↳ Fallender Kurs in der rechten Hälfte.
        }  // ↳ Ende der Zeilen
        if(up.Count+down.Count==0)T("Letzte Nacht hat sich kein Kurs bewegt.",Left,584,Span,15,Fade);  // ↳ Ohne Bewegung.
        Button(Left,628,Span,40,"Börse anhalten",()=>App.Act(V.SetMarketCourses(false),true),size:16,control:"Börse anhalten",  // ↳ Schalter, die Preise von heute bleiben.
            advice:"Ab morgen gilt wieder die Nachfrage ohne Börse. Kurse und Schwung bleiben für später erhalten.");  // ↳ Erklärt die Folgen.
        MarketLinks();  // ↳ Wege zu den Nachbarhöfen, zum Weltmarkt und zum Talboten.
    }  // ↳ Ende von MarketBoard
    // Texte der Meldung für morgen und der Bewegungen, auch für die Breitenprobe.
    internal static string MarketTitle(MarketNews n)=>$"{Valley.Content.Goods[n.Item].Name}   ·   {Valley.NewsKind(n.Kind)}";  // ↳ Ware und Art.
    internal static string MarketReach(MarketNews n)=>$"Kurs bis etwa {Valley.Percent(n.Peak)} in {n.PeakDay} Tagen";  // ↳ Erwartete Wirkung ohne Rauschen.
    internal static string MarketMove(string key,int move)=>$"{Valley.Content.Goods[key].Name}   {Valley.Percent(move)}";  // ↳ Ware und Bewegung der Nacht.
    internal const int MoveWidth=170;  // ↳ Halbe Breite der Seitenkarte je Bewegung.
    // Schriftgröße einer Bewegung: 15 wie die übrigen Zeilen. Lange Warennamen wie Schmuckkörbchen oder Rainfarn-Phacelia
    // passen mit 15 nicht in die halbe Breite und stehen deshalb in 13, statt gekürzt zu werden.
    internal int MoveSize(string text)=>MarketWidth(text,15)<=MoveWidth?15:13;  // ↳ Für Fenster und Breitenprobe.
    // Ohne laufende Börse: was sie tut, wie weit sie reicht, und der Schalter.
    void MarketOff(){  // ↳ Erklärung und Einschalten.
        T(V.Tape==null?"Die Börse ist für diesen Hof aus.":"Die Börse ist angehalten.",Left,238,Span,17,Ink,false,true);  // ↳ Stand.
        Hint("Mit der Börse bewegt sich jede Nacht der Kurs jeder Ware: mit Schwung, Rückkehr zur Mitte und Marktmeldungen aus Knappheit, Angebot, Saison und Nachfrage. "+  // ↳ Was sie tut.
            "Der Kurs wirkt auf Marktpreis, Gebote am Hofstand und Anfragen und bleibt höchstens 18 % über oder unter dem Mittel. Die Preise von heute ändern sich beim Einschalten nicht.",Left,270,Span,Ink,16,21);  // ↳ Grenzen und Zeitpunkt.
        if(V.Tape!=null)Hint("Kurse und Schwung bleiben erhalten. Laufende Meldungen zählen ihre Tage auch in der Pause und wirken nach dem Einschalten weiter, solange sie laufen.",Left,470,Span,Fade,15,19);  // ↳ Was beim Fortsetzen gilt.
        Button(Left,628,Span,40,"Börse einschalten",()=>App.Act(V.SetMarketCourses(true),true),primary:true,size:16,control:"Börse einschalten",  // ↳ Hauptschaltfläche.
            advice:"Die Kurse bewegen sich ab morgen früh.");  // ↳ Zeitpunkt der Wirkung.
        MarketLinks();  // ↳ Wege zu den Nachbarhöfen, zum Weltmarkt und zum Talboten.
    }  // ↳ Ende von MarketOff
    // Unten zwei Verweise nebeneinander, zu den Nachbarhöfen am Markt (BP-086.02) und zum Weltmarkt (BP-066.12). Oben im Kopf der Rückweg zum Talboten.
    void MarketLinks(){  // ↳ Wege in andere Ansichten unten, der Rückweg oben im Kopf.
        // Drei Verweise passen mit ihren Pfeilen nicht in eine Zeile. Der Rückweg steht deshalb wie vom Standard vorgesehen im Fensterkopf
        // rechts neben dem Titel, die beiden Wege hinüber teilen sich unten die Breite wie bei den Nachbarhöfen (BP-105.04).
        float back=LinkFit("Zum Talboten",15),half=(Span-8)/2;  // ↳ Breite des Rückwegs samt Pfeil, halbe Breite unten.
        LinkButton(Left+Span-back,161,back,38,"Zum Talboten",()=>App.Open("paper"),size:15,control:"Zum Talboten");  // ↳ Rückweg zum Marktbericht, rechtsbündig in der Titelzeile.
        LinkButton(Left,678,half,36,"Nachbarhöfe",()=>App.Open("rivals"),size:15,control:"Nachbarhöfe");  // ↳ Felder, Kassen und Lieferungen der Konkurrenz.
        LinkButton(Left+half+8,678,half,36,"Weltmarkt",()=>marketWorld=true,size:15,control:"Weltmarkt",advice:"Echte Verbraucherpreise als Grundstimmung der Kurse");  // ↳ Unteransicht Weltmarkt im selben Fenster (BP-066.12).
    }  // ↳ Ende von MarketLinks
    // Verlauf des Talindex als Linie über der Mittellinie 100.
    void MarketChart(IReadOnlyList<int> index,Rect2 box){  // ↳ Zeichnet höchstens 28 Punkte.
        float mid=box.Position.Y+box.Size.Y/2;  // ↳ Höhe der Mittellinie.
        DrawLine(new(box.Position.X,mid),new(box.End.X,mid),Line,1);  // ↳ Mittellinie 100.
        if(index.Count<2)return;  // ↳ Ein Punkt ergibt noch keine Linie.
        int reach=Math.Max(20,index.Max(x=>Math.Abs(x-1000)));  // ↳ Größter Abstand zur Mitte, mindestens 2 Punkte des Index.
        float step=box.Size.X/(MarketTape.Kept-1),scale=box.Size.Y/2/reach;  // ↳ Feste Tagesbreite, gleicher Maßstab nach oben und unten.
        var points=new Vector2[index.Count];  // ↳ Ein Punkt je Tag.
        for(int i=0;i<index.Count;i++)points[i]=new(box.End.X-step*(index.Count-1-i),mid-(index[i]-1000)*scale);  // ↳ Heute steht rechts.
        DrawPolyline(points,index[^1]<index[0]?Rust:Green,2,true);  // ↳ Farbe nach der Richtung über den ganzen Verlauf.
        DrawCircle(points[^1],3.5f,index[^1]<1000?Rust:Green);  // ↳ Heutiger Stand als Punkt.
    }  // ↳ Ende von MarketChart
}  // ↳ Ende von Hud
