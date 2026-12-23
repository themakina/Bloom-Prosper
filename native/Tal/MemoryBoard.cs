using Godot;  // ↳ Farben von Godot.
using Bloom;  // ↳ Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Ansicht dem Tal zu.

// BP-083.05 · Erinnerungen im Tal, im Reiter „Stammkunden“ der Hofchronik umschaltbar neben der Treue der Haushalte.
// Links die vier Haushalte, rechts die vier Vertragsbetriebe. Jede Karte nennt die Haltung in Worten und Punkten,
// was daraus heute folgt und die stärkste Erinnerung. Die Ansicht rechnet nichts selbst, alles stammt aus
// PeopleMemory.cs. Einstiege: Schalter „Erinnerungen im Tal“ in der linken Spalte des Reiters, Hofpost und
// Nachrichten mit dem Weg „memory“ und die Hofsuche unter „Erinnerungen“. Angestellte stehen im Fenster Personal
// unter „Lohn und Entwicklung“, die Haltung eines Haushalts auch bei den Freunden im Dorf.
public partial class Hud  // ↳ Ergänzt die Bedienung um die Erinnerungen im Tal.
{  // ↳ Beginn von Hud
    bool memoryShown;  // ↳ Zeigt im Reiter „Stammkunden“ die Erinnerungen statt der Treue.
    internal bool MemoryShown=>chronicleTab==3&&memoryShown&&V.MemoryOn;  // ↳ Für die Bedienprobe.
    internal const int MemoryCardWidth=442,MemoryCardHeight=124,MemoryTextWidth=330;  // ↳ Kartenmaße und Breite der Erinnerungszeile, auch für die Breitenprobe.
    internal const string MemoryNote="Neue Erinnerungen wirken ab dem nächsten Morgen und verblassen mit der Zeit, Ärger über eine ausgefallene Lieferung hält länger als ein fairer Preis. "+  // ↳ Erklärt Verfall und Beginn.
        "Das Wissen eines Haushalts oder Betriebs löschst du unter Bloom Intelligence → Gespräche.";  // ↳ Weg zum Löschen.
    // Hofpost, Nachrichten und Hofsuche öffnen die Hofchronik direkt bei den Erinnerungen.
    internal void OpenMemory(){OpenChronicle(3);memoryShown=V.MemoryOn;}  // ↳ Ohne Dorfleben bleibt es bei der Treue.
    // Farbe der Haltung: Ärger rostrot, Dank grün, dazwischen ruhig.
    Color MemoryTone(int attitude,bool known)=>!known?Fade:attitude<=-4?Rust:attitude>=4?Green:Ink;  // ↳ Gleiche Grenzen wie die Worte „skeptisch“ und „zufrieden“.
    internal static string MemoryPoints(int n)=>n>0?$"+{n}":n<0?$"−{-n}":"±0";  // ↳ Vorzeichen wie in der Preisaufschlüsselung.
    // Zeile einer Erinnerung: Ware und Anlass, etwa „Tomate · gleich nach dem Kauf verdorben“.
    internal string MemoryLineText(MemoryLine m)=>(m.Ware is {} k?Product(k)+" · ":"")+(MemoryCatalog.Kinds.TryGetValue(m.Kind,out var kind)?kind.Line:m.Kind);  // ↳ Kürzer als der Text im Modellkontext.
    // Schriftgröße einer Zeile: 14 Punkte, bei langen Warennamen kleiner statt gekürzt.
    internal int MemorySize(string text,int width)=>TextWidth(text,14)<=width?14:TextWidth(text,13)<=width?13:12;  // ↳ Wie RivalSize in der Börse.
    static MemoryLine? Strongest(IReadOnlyList<MemoryLine> lines)=>lines.OrderByDescending(l=>Math.Abs(l.Strength)).ThenByDescending(l=>l.Day).FirstOrDefault();  // ↳ Stärkste Erinnerung, bei Gleichstand die neuere.
    // Für Ansicht und Breitenprobe: Name, Rolle, Haltung, Wirkung und stärkste Erinnerung je Haushalt und Betrieb.
    internal IReadOnlyList<(string Name,string Role,int Attitude,bool Known,string Effect,MemoryLine? Top)> MemoryCards(){  // ↳ Acht Karten in fester Reihenfolge.
        var cards=new List<(string,string,int,bool,string,MemoryLine?)>();  // ↳ Erst Haushalte, dann Betriebe.
        foreach(var a in V.Buyers){var lines=V.Recollections(a.Id);cards.Add((a.Name,"Haushalt · "+Valley.Occupation(a.Id),V.Attitude(a.Id),lines.Count>0,V.MemoryEffect(a.Id),Strongest(lines)));}  // ↳ Vier Haushalte.
        foreach(var (key,b) in Valley.Content.Buyers){var lines=V.FirmRecollections(key);cards.Add((b.Name,"Liefervertrag · "+Valley.FirmPlace(key),V.FirmAttitude(key),lines.Count>0,V.FirmEffect(key),Strongest(lines)));}  // ↳ Vier Betriebe.
        return cards;  // ↳ Gleiche Reihenfolge wie im Kern.
    }  // ↳ Ende von MemoryCards
    void MemoryBoard(){  // ↳ Zeichnet die acht Karten.
        var cards=MemoryCards();int homes=V.Buyers.Count();  // ↳ Haushalte links, Betriebe rechts.
        for(int i=0;i<cards.Count;i++){  // ↳ Eine Karte je Person oder Betrieb.
            bool firm=i>=homes;int row=firm?i-homes:i;  // ↳ Spalte und Zeile.
            MemoryCard(546+(firm?452:0),203+row*(MemoryCardHeight+7),cards[i]);  // ↳ Vier Zeilen je Spalte.
        }  // ↳ Ende der Karten
        Hint(MemoryNote,546,752,894,Fade,15,20);  // ↳ Verfall, Beginn und Löschen.
    }  // ↳ Ende von MemoryBoard
    void MemoryCard(float x,float y,(string Name,string Role,int Attitude,bool Known,string Effect,MemoryLine? Top) c){  // ↳ Eine Karte.
        Box(x,y,MemoryCardWidth,MemoryCardHeight,Leaf,15);  // ↳ Hintergrund wie die Stammkunden.
        var tone=MemoryTone(c.Attitude,c.Known);  // ↳ Farbe der Haltung.
        T(c.Name,x+22,y+26,200,18,Ink,false,true);  // ↳ Name.
        T(c.Known?Valley.MoodWord(c.Attitude):"ohne Erinnerung",x+226,y+26,194,16,tone,false,true,true);  // ↳ Haltung in Worten.
        T(c.Role,x+22,y+50,270,13,Fade);  // ↳ Haushalt oder Vertragsbetrieb.
        if(!c.Known){Hint("Noch keine Erinnerung an Geschäfte mit dem Hof.",x+22,y+80,398,Fade,14,17);return;}  // ↳ Ohne Erinnerung nur der Hinweis.
        T($"Haltung {MemoryPoints(c.Attitude)}",x+296,y+50,124,13,tone,false,false,true);  // ↳ Punkte von −50 bis +50.
        Hint(c.Effect,x+22,y+73,398,Ink,14,17);  // ↳ Heutige Wirkung in höchstens zwei Zeilen.
        if(c.Top is not {} m)return;  // ↳ Ohne Erinnerung keine Zeile.
        string text=MemoryLineText(m);  // ↳ Ware und Anlass.
        T(text,x+22,y+108,MemoryTextWidth,MemorySize(text,MemoryTextWidth),Fade);  // ↳ Stärkste Erinnerung.
        T(m.Active?MemoryPoints(m.Strength):"ab morgen",x+356,y+108,64,13,m.Weight<0?Rust:Green,false,false,true);  // ↳ Heutiges Gewicht oder Beginn.
    }  // ↳ Ende von MemoryCard
    // Personal: Haltung, Wirkung und die drei stärksten Erinnerungen unter „Lohn und Entwicklung“.
    void CrewMemory(string key){  // ↳ Unter den Schaltflächen der Entwicklung.
        if(!V.CrewRemembers(key))return;  // ↳ Ohne Erinnerung bleibt der Bereich frei.
        int attitude=V.CrewAttitude(key);var tone=MemoryTone(attitude,true);  // ↳ Haltung und Farbe.
        T("ERINNERT SICH",1000,456,445,14,Sub);  // ↳ Überschrift des Abschnitts.
        T(Valley.MoodWord(attitude),1000,484,300,19,tone,false,true);  // ↳ Haltung in Worten.
        T($"Haltung {MemoryPoints(attitude)}",1305,484,140,14,tone,false,false,true);  // ↳ Punkte.
        T(V.CrewEffect(key),1000,512,445,15,Ink);  // ↳ Zufriedenheit und Überstunden.
        var lines=V.CrewRecollections(key).OrderByDescending(l=>Math.Abs(l.Strength)).ThenByDescending(l=>l.Day).Take(3).ToArray();  // ↳ Die drei stärksten.
        for(int i=0;i<lines.Length;i++){  // ↳ Je Erinnerung eine Zeile.
            string text=MemoryLineText(lines[i]);float y=544+i*25;  // ↳ Anlass und Höhe.
            T(text,1000,y,370,MemorySize(text,370),Fade);  // ↳ Anlass.
            T(lines[i].Active?MemoryPoints(lines[i].Strength):"ab morgen",1375,y,70,13,lines[i].Weight<0?Rust:Green,false,false,true);  // ↳ Gewicht.
        }  // ↳ Ende der Zeilen
    }  // ↳ Ende von CrewMemory
}  // ↳ Ende von Hud
