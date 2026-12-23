using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Hofübergabe in der Hofkasse (BP-072.04). Die Seite zeigt die Vorschau des Kerns als Gegenüberstellung und bestätigt
// genau diese Vorschau. Eingabe und Vorschau gehören zur geöffneten Hofinstanz: Nach dem Laden beginnt die Eingabe neu.
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    Valley? takeoverFor;  // ↳ Die Hofinstanz, zu der Eingabe und Vorschau gehören.
    string takeoverName="";  // ↳ Name der übernehmenden Person, wie eingetippt.
    bool takeoverMale;  // ↳ Bäuerin oder Bauer für die neue Leitung.
    TakeoverPlan? takeoverPlan;  // ↳ Zwischengespeicherte Vorschau, nur nach einer Änderung neu gerechnet.
    (int Revision,int Day,decimal Money,int Minutes,bool Busy,string Name,bool Male) takeoverKey;  // ↳ Alles, was Sperre, Bilanz oder Text ändern kann.
    internal TakeoverPlan? TakeoverDraft=>financeView==FinanceView.Takeover?takeoverPlan:null;  // ↳ Die Spielprobe liest die angezeigte Vorschau.
    internal bool TakeoverCut {get;private set;}  // ↳ Wahr, wenn die Gegenüberstellung nicht ganz auf die Karte passte.

    void OpenTakeover(){  // ↳ Öffnet die Hofübergabe mit leerer Eingabe.
        takeoverFor=V;takeoverName="";takeoverMale=S.Male;takeoverPlan=null;  // ↳ Die Figur der heutigen Leitung ist vorausgewählt.
        FinanceSection(FinanceView.Takeover);  // ↳ Dieselbe Hofkasse mit eigener Seite.
    }  // ↳ Ende von OpenTakeover

    TakeoverPlan CurrentTakeover(){  // ↳ Rechnet die Vorschau nur nach einer Änderung neu.
        if(!ReferenceEquals(takeoverFor,V)){takeoverFor=V;takeoverName="";takeoverMale=S.Male;takeoverPlan=null;}  // ↳ Laden oder neuer Hof: Die Eingabe beginnt neu.
        var key=(V.Revision,F.Day,F.Money,(int)F.Minutes,V.Busy,takeoverName,takeoverMale);  // ↳ Die Hofkasse pausiert, Änderungen kommen nur über Aktionen.
        if(takeoverPlan==null||key!=takeoverKey){takeoverPlan=V.TakeoverPlan(takeoverName,takeoverMale);takeoverKey=key;}  // ↳ Die Vorschau bucht nichts.
        return takeoverPlan;  // ↳ Dieselbe Vorschau für Anzeige und Bestätigung.
    }  // ↳ Ende von CurrentTakeover

    // Bricht bevorzugt an den Trennpunkten „ · “ um, sonst wortweise wie Hint. Die Trennpunkte gelten nur, wenn sie keine
    // zusätzliche Zeile kosten. Beträge und Flächen bleiben mit ihrer Einheit zusammen.
    List<string> TakeoverWrap(string text,float width,int size){  // ↳ Definiert TakeoverWrap mit Rückgabetyp List<string>
        bool Fits(string s)=>Body.GetStringSize(s,fontSize:size).X<=width;  // ↳ Misst mit derselben Schrift wie die Anzeige.
        text=text.Replace(" €","\u00A0€").Replace(" m²","\u00A0m²");  // ↳ Geschützte Leerzeichen vor Einheiten.
        List<string> Wrap(IEnumerable<string> parts,string glue){  // ↳ Füllt Zeilen mit Teilen, die durch glue getrennt sind.
            var lines=new List<string>();string line="";  // ↳ Fertige Zeilen und die laufende Zeile.
            foreach(var part in parts){  // ↳ Teil für Teil.
                string next=line==""?part:line+glue+part;  // ↳ Die Zeile mit dem nächsten Teil.
                if(line==""||Fits(next))line=next;  // ↳ Passt noch, oder die Zeile ist leer.
                else{lines.Add(line+glue.TrimEnd());line=part;}  // ↳ Trennpunkt bleibt am Ende der Zeile.
            }  // ↳ Ende der Teile
            if(line!="")lines.Add(line);  // ↳ Letzte Zeile.
            return lines;  // ↳ Alle Zeilen.
        }  // ↳ Ende von Wrap
        var words=Wrap(text.Split(' ',StringSplitOptions.RemoveEmptyEntries)," ");  // ↳ Dichter Umbruch wie Hint.
        var parts=Wrap(text.Split(" · ")," · ");  // ↳ Umbruch nur an den Trennpunkten.
        return parts.Count<=words.Count&&parts.All(Fits)?parts:words;  // ↳ Trennpunkte nur ohne Mehrzeilen und ohne Überlänge.
    }  // ↳ Ende von TakeoverWrap

    void TakeoverPage(){  // ↳ Gegenüberstellung und Bestätigung der Hofübergabe.
        var plan=CurrentTakeover();  // ↳ Die Vorschau zur aktuellen Eingabe.
        T("Hofübergabe vorbereiten",546,210,910,27,Ink,false,true);  // ↳ Titel wie auf den übrigen Seiten der Hofkasse.
        SearchField("takeover.name",546,239,420,takeoverName,text=>takeoverName=text,"Name der Person, die übernimmt");  // ↳ Höchstens 22 Zeichen wie beim Gründen.
        ChoiceButton(982,237,150,43,"Bäuerin",()=>takeoverMale=false,!takeoverMale,size:17);  // ↳ Figur der neuen Leitung.
        ChoiceButton(1144,237,150,43,"Bauer",()=>takeoverMale=true,takeoverMale,size:17);  // ↳ Dieselben Wörter wie bei „Figur anpassen“.
        Hint(plan.Ok?$"{plan.To} übernimmt ab heute, Tag {plan.Day}. Flächen, Tiere, Personal, Kasse und Verträge bleiben beim Hof.":plan.Reason,  // ↳ Sperrgrund oder Bereitschaft.
            546,306,910,plan.Ok?Green:Rust,17,22);  // ↳ Grün bei bestätigbarer Vorschau, sonst Rost.
        Box(546,330,920,370,Pine,18);  // ↳ Die Gegenüberstellung auf einer Karte.
        T("THEMA",571,354,130,14,Ochre);  // ↳ Spaltenkopf der Themen.
        T("BISHER",716,354,350,14,Ochre);  // ↳ Stand bei der abgebenden Person.
        T("NACH DER ÜBERGABE",1091,354,350,14,Ochre);  // ↳ Stand nach der Bestätigung.
        const int size=15;const float top=384,bottom=688;  // ↳ Schrift, Mitte der ersten Textzeile und Unterkante der Karte.
        var rows=plan.Lines.Select(row=>(Row:row,Before:TakeoverWrap(row.Before,350,size),After:TakeoverWrap(row.After,350,size))).ToArray();  // ↳ Umbruch je Spalte vorab.
        int total=rows.Sum(r=>Math.Max(r.Before.Count,r.After.Count));  // ↳ Zeilen der ganzen Gegenüberstellung.
        // Üblich sind 20 Punkte je Zeile und 10 zwischen den Themen. Viele Verpflichtungen, Tiere und ein langer Name rücken
        // erst die Themen bis auf 6 und dann die Zeilen bis auf 17 Punkte zusammen, bevor die Karte kürzt (BP-072.04).
        float step=20,gap=10;  // ↳ Zeilenabstand und Abstand zwischen den Themen.
        while(top+(total-1)*step+(rows.Length-1)*gap>bottom&&step>17){if(gap>6)gap-=2;else step--;}  // ↳ So wenig enger wie nötig.
        float y=top;TakeoverCut=false;  // ↳ Mitte der ersten Textzeile, noch nichts gekürzt.
        foreach(var (row,before,after) in rows){  // ↳ Eine Zeile je Thema.
            int room=Math.Max(1,(int)((bottom-y)/step)+1);  // ↳ Zeilen, die bis zur Unterkante noch passen.
            int n=Math.Min(room,Math.Max(before.Count,after.Count));  // ↳ Die längere Spalte bestimmt die Höhe.
            TakeoverCut|=n<Math.Max(before.Count,after.Count);  // ↳ Die Spielprobe verlangt eine vollständige Anzeige.
            void Column(List<string> lines,float x){  // ↳ Zeichnet eine Spalte und kürzt sie nur am Kartenende.
                for(int i=0;i<Math.Min(n,lines.Count);i++)T(i==n-1&&lines.Count>n?lines[i]+" …":lines[i],x,y+i*step,350,size,Milk);  // ↳ Text in heller Schrift auf der Karte.
            }  // ↳ Ende von Column
            T(row.Topic,571,y,135,size,Sub);  // ↳ Thema links.
            Column(before,716);Column(after,1091);  // ↳ Bisher und danach nebeneinander.
            y+=n*step+gap;  // ↳ Abstand zur nächsten Zeile.
            if(y>bottom){TakeoverCut|=row!=plan.Lines[^1];break;}  // ↳ Mehr passt nicht auf die Karte.
            DrawLine(new(571,y-(step+gap)/2),new(1441,y-(step+gap)/2),Line,1);  // ↳ Trennlinie mittig zwischen den Themen, bei üblichen Abständen 15 Punkte über der nächsten Zeile.
        }  // ↳ Ende der Gegenüberstellung
        ConfirmButton(546,718,340,50,"Übergabe bestätigen",()=>HandOver(plan),blocked:plan.Ok?null:plan.Reason,primary:true,  // ↳ Die einzige Haupthandlung der Seite.
            advice:"Wechselt Name und Figur der Hofleitung. Alles Übrige bleibt beim Hof.");  // ↳ Erklärt die Wirkung vor der Bestätigung.
        CancelButton(902,718,250,50,"Nicht übergeben",()=>{takeoverName="";takeoverPlan=null;FinanceSection(FinanceView.Cash);},  // ↳ Zurück zum Kassenstand ohne Änderung.
            advice:"Verwirft die Vorschau. Die bisherige Leitung bleibt im Amt.");  // ↳ Ablehnen lässt alles, wie es ist.
    }  // ↳ Ende von TakeoverPage

    void HandOver(TakeoverPlan plan){  // ↳ Übernimmt genau die angezeigte Vorschau.
        bool redress=plan.ToMale!=S.Male;  // ↳ Wechselt die Figur wie bei „Figur anpassen“.
        if(!App.Act(V.ConfirmTakeover(plan),true)){takeoverPlan=null;return;}  // ↳ Bei Ablehnung neu rechnen, damit keine veraltete Vorschau stehen bleibt.
        if(redress)View.Redress(V);  // ↳ Die neue Leitung erscheint sofort auf dem Hof.
        takeoverName="";takeoverPlan=null;  // ↳ Die Eingabe ist erledigt.
        FinanceSection(FinanceView.Cash);  // ↳ Zurück zum Kassenstand mit unveränderten Beträgen.
    }  // ↳ Ende von HandOver
}  // ↳ Ende von Hud
