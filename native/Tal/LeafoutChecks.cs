using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Ergänzt die Spielprobe um den Austrieb der Obstbäume.
{  // ↳ Beginn von Main
    // Winterruhe und Austrieb im Client (BP-103.04). Ein Apfel Cox Orange und eine Aprikose erleben ihren ersten
    // Winter mit Schnee an jedem Wintertag. Am Morgen, an dem nur die Aprikose ausgetrieben hat, zeigt die
    // Austriebskarte der Kronen beide Stände wie der Kern, das Standortfenster nennt Kältesumme und Austrieb, und
    // nach Speichern und Laden bleibt alles gleich. Den Vergleich zweier Winter rechnet die Kernprobe
    // (Tal.Tests --winterruhe), die Darstellung der Kronen prüft der Renderlauf mit Bild. Das Laub von Gebüsch,
    // Ahorn und Buche in der Landschaft bekommt in jedem Schritt denselben Austrieb wie der Kern (WildLeafout).
    IEnumerable<int> LeafoutChecks(){  // ↳ Definiert LeafoutChecks mit Rückgabetyp IEnumerable<int>
        phase="Austrieb";  // ↳ Name des Abschnitts im Protokoll.
        LoadWorld(Valley.Create(263));V.F.Money=500;Open("");yield return 0;  // ↳ Fester Testhof mit Geld für zwei Jungbäume.
        void Night(string sky){V.F.Forecast=sky;Must(Act(V.Finish()),"Tagesabschluss");}  // ↳ Schließt einen Tag mit vorgegebenem Wetter.
        Must(V.BuildSite(new Site(0,"apple",new(-4,1),0,0){Cultivar="sort.cox"}).Ok,"Apfelbaum pflanzen");Drain();  // ↳ Die Figur pflanzt den Apfel selbst.
        Must(V.BuildSite(new Site(0,"apple",new(-8,1),0,0){Cultivar="sort.ungarischebeste"}).Ok,"Aprikose pflanzen");Drain();  // ↳ Danach die Aprikose vier Meter daneben.
        Site apple=V.At(new(-4,1))!,apricot=V.At(new(-8,1))!;  // ↳ Standorte beider Bäume.
        FruitTree Tree(Site s)=>V.Fruit(s.Id)!;  // ↳ Baum zum Standort im aktuellen Spielstand.
        // Zeilenumbruch wie Hud.Hint, damit der Text über der Schaltfläche „Baum schneiden“ Platz findet.
        int Lines(string text){int n=1;string row="";foreach(var w in text.Split(' ')){string next=row==""?w:row+" "+w;if(row!=""&&Ui.Body.GetStringSize(next,fontSize:18).X>764){n++;row=w;}else row=next;}return n;}  // ↳ Breite 764, Schrift 18 wie im Fenster.
        void Same(string what)  // ↳ Austriebskarte gegen den Kern.
        {  // ↳ Beginn von Same
            foreach(var s in new[]{apple,apricot}){  // ↳ Beide Bäume.
                float? core=V.Leafout(Tree(s)),shown=LeafoutMap.At(s);  // ↳ Wert im Kern und gelesener Wert der Karte.
                Must(core==null?shown==null:shown!=null&&Mathf.Abs(shown.Value-Mathf.Round(core.Value*255)/255)<.0001f,$"{what} · Karte {shown} · Kern {core}");  // ↳ Auf ein Byte genau gleich.
            }  // ↳ Ende von Schleife über beide Bäume
            Must(LeafoutMap.At(new Site(0,"apple",new(-6,1),0,0))==null,what+" · freie Stelle ohne Eintrag");  // ↳ Zwischen den Bäumen gilt der Kalender.
        }  // ↳ Ende von Same

        // Erster Frühling: Noch kein Herbst erlebt, die Kronen folgen dem Kalender.
        yield return 0;  // ↳ Ein Bild baut die Karte über WindField.Begin auf.
        Same("Erster Frühling");  // ↳ Beide ohne Eintrag.
        Must(Ui.TreeNote(apple).Contains("gezählt ab dem ersten Herbsttag")&&Ui.TreeNote(apricot).StartsWith("Aprikosenbaum",StringComparison.Ordinal),"Bedarf vor dem ersten Herbst · "+Ui.TreeNote(apricot));  // ↳ Nennt Kälte- und Wärmebedarf der Art.
        // Bis zum Frühling des zweiten Jahres: Herbst mit Regen, Wolken und Sonne, Schnee an jedem Wintertag.
        int length=V.F.Options.Length;  // ↳ Tage je Jahreszeit.
        while(!(V.F.Year==2&&V.F.Season==0&&V.Sprouted(Tree(apricot)))){  // ↳ Bis die Aprikose ausgetrieben hat.
            Must(V.F.Year<3&&!(V.F.Year==2&&V.F.Season>0),"Aprikose treibt im zweiten Frühling aus");  // ↳ Spätestens zum ersten Sommermorgen.
            Tree(apple).Moisture=Tree(apricot).Moisture=4;  // ↳ Hält beide Bäume ohne Gießen gesund.
            int c=V.F.Calendar+1,season=c/length%4,day=V.F.Day+1;  // ↳ Jahreszeit und Spieltag von morgen.
            Night(season==3?"snow":season==2?(day%3==0?"rain":day%3==1?"cloud":"sun"):day%3==0?"rain":"cloud");  // ↳ Wetter wie in der Kernprobe.
            if(V.F.Season is 2 or 3&&V.F.Date>1)Must(!V.Sprouted(Tree(apple))&&!V.Sprouted(Tree(apricot)),"Winterruhe ab der ersten Herbstnacht");  // ↳ Herbst und Winter ruhen beide.
            if(V.F.Day%7==0)yield return 0;  // ↳ Gelegentlich ein Bild, damit die Probe flüssig bleibt.
        }  // ↳ Ende von while
        Must(!V.Sprouted(Tree(apple)),"Der Apfel braucht nach dem Schneewinter länger");  // ↳ Höherer Kältebedarf, später Austrieb.
        int first=V.F.Date;  // ↳ Frühlingstag, an dem die Aprikose austreibt.
        yield return 0;  // ↳ Neues Bild nach dem Tageswechsel.
        Same("Aprikose ausgetrieben, Apfel in Ruhe");  // ↳ Zwei verschiedene Stände auf der Karte.
        Must(LeafoutMap.At(apple)==1f&&LeafoutMap.At(apricot)<1f,"Kahler Apfel neben austreibender Aprikose");  // ↳ 1 heißt: Knospen noch geschlossen.
        Must(Valley.WildNeeds.Keys.All(k=>LeafoutMap.WildAt(k) is float),"Waldkronen im zweiten Frühling nach ihrer Winterruhe");  // ↳ Nach dem ersten Herbst hat jede Art einen Wert.
        string woods=string.Join(", ",Valley.WildNeeds.Keys.Select(k=>Valley.WildNames[k]+(V.S.WildRest![k].Bud>0?" ausgetrieben":" in Ruhe")));  // ↳ Stand des Walds an diesem Morgen.
        // Standortfenster des Apfels und der Aprikose.
        Ui.OpenNature(apple);yield return 0;yield return 0;  // ↳ Öffnet „Natur“ am Apfelbaum.
        string note=Ui.TreeNote(apple),bloom=Ui.TreeNote(apricot);  // ↳ Text unter „Bewuchs und Boden“.
        Must(Panel=="nature"&&Ui.HasAction("Naturarbeit prune")&&note.StartsWith(Tree(apple).Rest!.Ended>0?"Ruhe beendet am":"Winterruhe ·",StringComparison.Ordinal)&&note.Contains("Kältestunden"),"Apfel im Standortfenster · "+note);  // ↳ Stand der Ruhe am Baum.
        Must(bloom.StartsWith("Ausgetrieben am "+V.F.Date+". Frühlingstag",StringComparison.Ordinal),"Aprikose im Standortfenster · "+bloom);  // ↳ Austrieb heute.
        // Längster denkbarer Text: fünfstellige Kältesummen, beide Tage aus dem Vorjahr. Nur für die Messung gesetzt.
        var kept=Tree(apple).Rest;var (ground,rotten)=(Tree(apple).Ground,Tree(apple).Rotten);  // ↳ Echter Stand des Apfels.
        Tree(apple).Rest=new(){Since=V.F.Day-30,Ended=V.F.Day-20,Chill=99_999,Heat=9_999,LastChill=99_999,LastBud=V.F.Day-50};  // ↳ Tage im Winter und im Frühling des Vorjahrs.
        Tree(apple).Ground=Tree(apple).Rotten=99;  // ↳ Zweistelliges Fallobst (BP-034.13).
        string longest=Ui.TreeNote(apple);Tree(apple).Rest=kept;(Tree(apple).Ground,Tree(apple).Rotten)=(ground,rotten);  // ↳ Text messen, Stand sofort zurücksetzen.
        Must(longest.Contains(" in Jahr 1 ·")&&longest.Contains(" in Jahr 1. Fallobst: 99 Äpfel, 99 davon faul. Der Schnitt"),"Längster Text nennt das Vorjahr und Fallobst · "+longest);  // ↳ Beide Tage mit Jahreszahl.
        int lines=new[]{Lines(note),Lines(bloom),Lines(longest)}.Max();  // ↳ Längster der drei Texte.
        Must(lines<=5,$"Text passt über die Schaltfläche · {lines} Zeilen");  // ↳ Fünf Zeilen ab y 599 enden vor y 742.
        Ui.OpenNature(apricot);yield return 0;  // ↳ Dasselbe Fenster an der Aprikose.
        Must(Panel=="nature"&&Ui.HasAction("Naturarbeit prune"),"Aprikose im Standortfenster");  // ↳ Fenster öffnet für beide Arten.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        // Speichern und Laden: gleicher Stand, gleiche Karte.
        var saved=ValleyStore.Encode(V);  // ↳ Spielstand mit Winterruhe.
        LoadWorld(ValleyStore.Decode(saved));yield return 0;yield return 0;  // ↳ Lädt den gespeicherten Hof.
        apple=V.At(new(-4,1))!;apricot=V.At(new(-8,1))!;  // ↳ Standorte im geladenen Hof.
        Must(ValleyStore.Encode(V).SequenceEqual(saved)&&Tree(apple).Rest is {Bud:0}&&Tree(apricot).Rest is {Bud:>0},"Winterruhe nach dem Laden");  // ↳ Bytegleich, Stand erhalten.
        Same("Nach dem Laden");  // ↳ Die Karte folgt dem neuen Spielstand.
        // Weiter bis zum Austrieb des Apfels: Die Karte zieht am nächsten Morgen nach.
        while(!V.Sprouted(Tree(apple))){Must(V.F.Season==0,"Apfel treibt im Frühling aus");Tree(apple).Moisture=4;Night(V.F.Day%3==0?"rain":"cloud");}  // ↳ Frühling mit Wolken und Regen.
        yield return 0;  // ↳ Bild nach dem Austrieb.
        Same("Apfel ausgetrieben");  // ↳ Beide mit Austriebstag.
        Must(LeafoutMap.At(apple)<1f&&LeafoutMap.At(apple)>LeafoutMap.At(apricot),"Apfel nach der Aprikose");  // ↳ Späterer Austrieb, späteres Laub.
        int budded=V.F.Date;  // ↳ Frühlingstag des Austriebs.
        // Im Sommer ist die Karte leer, die Kronen folgen wieder dem Kalender.
        while(V.F.Season==0){Tree(apple).Moisture=Tree(apricot).Moisture=4;Night("cloud");}  // ↳ Bis zum ersten Sommermorgen.
        yield return 0;  // ↳ Bild im Sommer.
        Same("Sommer");  // ↳ Ohne Eintrag.
        Must(LeafoutMap.At(apple)==null&&V.Sprouted(Tree(apple))&&Ui.TreeNote(apple).StartsWith("Ausgetrieben am "+budded+". Frühlingstag",StringComparison.Ordinal),"Sommer nach dem Austrieb");  // ↳ Der Austrieb bleibt bis zum Herbst sichtbar im Text.
        GD.Print($"OK AUSTRIEBSKARTE · Schneewinter: Aprikose am {first}. Frühlingstag ausgetrieben, Apfel am {budded}. Frühlingstag · Kronenkarte gleich dem Kern vor und nach dem Laden · Waldkronen am {first}. Frühlingstag: {woods}, Laub je Art gleich dem Kern · Standortfenster mit Kältesumme und Austrieb in höchstens {lines} Zeilen · Sommer ohne Eintrag");  // ↳ Zusammenfassung.
    }  // ↳ Ende von LeafoutChecks
}  // ↳ Ende von Main
