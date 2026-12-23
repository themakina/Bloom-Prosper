using Bloom;  // ↳ Importiert Bloom für Lager, Chargen und Kalender.
using static Bloom.Result;  // ↳ Importiert Yes und No.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Fallobst (BP-034.13). Reife Früchte, die eine Woche nicht gepflückt werden, fallen unter ihren Baum. Dort fault
// jede Nacht ein Teil, und faule Früchte zerfallen nach und nach im Boden. „Fallobst auflesen“ bringt alle Früchte
// unter einem Baum ungesichtet in die Fallobstkiste, „Fallobst sichten“ am Haus trennt die gesunden für Saft und
// Küche von den faulen. Der Behang am Baum bleibt dabei unberührt. Alle Schritte rechnen ohne Zufallszug, damit
// Wetter und Hofereignisse ihre bisherige Würfelfolge behalten.
public sealed record WindfallBox(int Tree,string Fruit,string? Cultivar,int N,int Rotten)  // ↳ Aufgelesenes Fallobst eines Baums, noch nicht gesichtet.
{  // ↳ Beginn von WindfallBox
    public int Sound=>N-Rotten;  // ↳ Gesunde Früchte in diesem Teil der Kiste.
    public bool Valid=>Tree>0&&N>0&&Rotten>=0&&Rotten<=N&&Valley.TreeFruitKey(Fruit);  // ↳ Mindestens eine Frucht, nie mehr faule als aufgelesene.
}  // ↳ Ende von WindfallBox

public sealed partial class Valley  // ↳ Ergänzt den Hof um Fallobst.
{  // ↳ Beginn von Valley
    public const string GatherWork="gather_fallen",SortWork="sort_fallen";  // ↳ Die beiden Arbeitsgänge im Auftragssystem.
    internal static bool WindfallWork(string tool)=>tool is GatherWork or SortWork;  // ↳ Beide Gänge laufen wie Pflegearbeiten einzeln.
    public IReadOnlyList<WindfallBox> WindfallBoxes=>S.Windfall??[];  // ↳ Inhalt der Fallobstkiste.
    // Jede Nacht fault ein Drittel der gesunden Früchte, aufgerundet, nach einem Regentag die Hälfte. Am Boden
    // zerfällt zuvor eine faule Frucht. In der Kiste fault das Obst trocken weiter, zerfällt aber nicht.
    internal static int Rot(int sound,bool wet)=>wet?(sound+1)/2:(sound+2)/3;  // ↳ Ganze Früchte, aufgerundet, ohne Zufall.
    void WindfallNight()  // ↳ Läuft im Tageswechsel vor dem Fallen neuer Früchte.
    {  // ↳ Beginn von WindfallNight
        bool wet=F.Weather=="rain";  // ↳ Nach einem Regentag verdirbt nasses Fallobst schneller.
        foreach(var t in S.Trees){  // ↳ Jeder Baum mit Früchten am Boden.
            if(t.Ground==0)continue;  // ↳ Nichts gefallen.
            if(t.Rotten>0){t.Ground--;t.Rotten--;}  // ↳ Eine faule Frucht zerfällt im Boden.
            t.Rotten+=Rot(t.Ground-t.Rotten,wet);  // ↳ Ein Teil der gesunden Früchte beginnt zu faulen.
        }  // ↳ Ende von Schleife über S.Trees
        if(S.Windfall is {} box)S.Windfall=box.Select(w=>w with{Rotten=w.Rotten+Rot(w.Sound,false)}).ToList();  // ↳ Ungesichtetes Obst in der Kiste.
    }  // ↳ Ende von WindfallNight
    // Fällt reifes Obst, liegt es gesund unter dem Baum. Der Zähler S.Fallen bleibt die Summe aller gefallenen Früchte.
    void Drop(FruitTree t)  // ↳ Aus FruitNight, wenn die Ernte zu lange hängt oder der Winter kommt.
    {  // ↳ Beginn von Drop
        F.Log.Events.Add(t.Fruit==1?$"1 {FruitOn(t).Name} ist vom Baum gefallen und liegt darunter.":$"{t.Fruit} {FruitOn(t).Plural} sind vom Baum gefallen und liegen darunter.");  // ↳ Meldung im Tagesabschluss, eine einzelne Frucht in der Einzahl.
        S.Fallen+=t.Fruit;t.Ground+=t.Fruit;  // ↳ Gefallen und am Boden.
        t.Fruit=0;t.LastPick=t.Days;t.RipeDay=0;  // ↳ Der nächste Ansatz folgt wie nach dem Pflücken.
    }  // ↳ Ende von Drop
    // Kurzer Stand für Standortfenster und Weltmenü, leer ohne Fallobst.
    public string WindfallNote(FruitTree t)=>t.Ground==0?"":  // ↳ Nur mit Früchten am Boden.
        $"Fallobst: {t.Ground} {(t.Ground==1?FruitOn(t).Name:FruitOn(t).Plural)}, {t.Rotten} davon faul";  // ↳ Menge und faule Früchte.
    // Prüft beide Gänge vor dem Auftrag und bei der Ankunft.
    internal Result WindfallReady(string tool,Cell p)  // ↳ Aus CanTend.
    {  // ↳ Beginn von WindfallReady
        var site=At(p);  // ↳ Angeklicktes Objekt.
        if(tool==GatherWork){  // ↳ Fallobst unter einem Baum.
            if(site is not {Kind:"apple",Owner:0}||Fruit(site.Id) is not {} t)return No("Wähle einen eigenen Obstbaum.");  // ↳ Nur eigene Bäume.
            var fruit=FruitOf(site.Cultivar);  // ↳ Frucht des Baums.
            if(t.Ground==0)return No($"Unter diesem {fruit.Tree} liegt kein Fallobst.");  // ↳ Nichts aufzulesen.
            return Yes($"{t.Ground} {(t.Ground==1?fruit.Name:fruit.Plural)} auflesen, davon {t.Rotten} faul. Der Behang am Baum bleibt.");  // ↳ Vorschau mit faulen Früchten.
        }  // ↳ Ende von Bedingung GatherWork
        if(site is not {Kind:"hut",Owner:0})return No("Fallobst wird am Haus gesichtet.");  // ↳ Sichten nur am eigenen Haus.
        if(S.Windfall is not {Count:>0} box)return No("Die Fallobstkiste ist leer. Lies zuerst Fallobst unter einem Baum auf.");  // ↳ Nichts zu sichten.
        int sound=box.Sum(w=>w.Sound),rotten=box.Sum(w=>w.Rotten);  // ↳ Ergebnis der Sichtung.
        if(sound>Capacity-Stock)return No($"Im Lager sind nur {Capacity-Stock} von {sound} nötigen Plätzen frei.");  // ↳ Gesunde Früchte brauchen Platz.
        return Yes($"{sound} gesunde Früchte in Güte {Content.Quality[0]} ins Lager für Saft und Küche, {rotten} faule aussortiert.");  // ↳ Vorschau der Sichtung.
    }  // ↳ Ende von WindfallReady
    // Ein gespeicherter Auftrag muss zum Ziel passen: Auflesen an einem eigenen Obstbaum, Sichten am Haus.
    internal bool WindfallTarget(TaskOrder j,Site b)=>j.Tool==GatherWork?b.Kind=="apple"&&Fruit(b.Id)!=null:b.Kind=="hut";  // ↳ Aus ValidGardenWork.
    // Erledigt einen Gang bei der Ankunft. Davor gilt dieselbe Prüfung wie beim Auftrag.
    internal Result FinishWindfall(TaskOrder j)  // ↳ Aus FinishGardenWork.
    {  // ↳ Beginn von FinishWindfall
        var site=By(j.Id)!;var check=WindfallReady(j.Tool,site.At);  // ↳ Stand bei der Ankunft.
        if(!check.Ok)return check;  // ↳ Inzwischen aufgelesen, zerfallen oder kein Platz.
        if(j.Tool==GatherWork){  // ↳ Auflesen.
            var t=Fruit(j.Id)!;var fruit=FruitOf(site.Cultivar);int n=t.Ground,rotten=t.Rotten;  // ↳ Alles unter dem Baum.
            var box=S.Windfall??=[];int i=box.FindIndex(w=>w.Tree==j.Id);  // ↳ Ein Eintrag je Baum.
            if(i<0)box.Add(new(j.Id,fruit.Key,site.Cultivar,n,rotten));  // ↳ Neuer Teil der Kiste.
            else box[i]=box[i] with{N=box[i].N+n,Rotten=box[i].Rotten+rotten};  // ↳ Zweites Auflesen am selben Baum.
            t.Ground=t.Rotten=0;  // ↳ Unter dem Baum liegt nichts mehr, der Behang bleibt.
            return Yes($"{n} {(n==1?fruit.Name:fruit.Plural)} aufgelesen, {rotten} davon faul · vor der Verarbeitung am Haus sichten");  // ↳ Hinweis auf den nächsten Gang.
        }  // ↳ Ende von Bedingung GatherWork
        // Gesunde Früchte kommen in Güte B ins Lager und halten wie gepflückte Früchte derselben Sorte. Eine kürzere
        // Frist bräuchte ein eigenes Merkmal der Charge, die Güte allein unterscheidet Fallobst nicht von anderer Ware.
        int kept=0,culled=0;  // ↳ Gesunde und faule Früchte der ganzen Kiste.
        HashSet<string> sorted=[];  // ↳ Ein Sichtgang kann gesunde Früchte derselben Art von mehreren Bäumen enthalten.
        foreach(var w in S.Windfall!){  // ↳ Jeder Baum für sich, mit eigener Sorte.
            culled+=w.Rotten;  // ↳ Faule Früchte kommen nicht ins Lager.
            if(w.Sound==0)continue;  // ↳ Alles verdorben.
            int bag=Math.Min(w.Sound,F.Free(true));F.Bag[w.Fruit][0]+=bag;F.House[w.Fruit][0]+=w.Sound-bag;  // ↳ Erst in den Korb, der Rest ins Hauslager, einfache Güte.
            F.Collection[w.Fruit]=F.Collection.GetValueOrDefault(w.Fruit)+w.Sound;  // ↳ Zählt wie eine Ernte.
            RecordHarvest(w.Fruit,0,w.Sound,sorted.Add(w.Fruit));  // ↳ Je Fruchtart alle Mengen buchen und nur beim ersten gesunden Anteil einen Erntegang zählen.
            F.Log.Harvest[w.Fruit]=F.Log.Harvest.GetValueOrDefault(w.Fruit)+w.Sound;F.Log.Grades[0]+=w.Sound;  // ↳ Tagesbilanz der Ernte.
            int most=Math.Max(1,Content.Goods[w.Fruit].Yield);  // ↳ Eine Charge fasst höchstens eine volle Baumernte.
            for(int left=w.Sound;left>0;left-=most){  // ↳ Mehrfach aufgelesenes Obst eines Baums verteilt sich auf mehrere Chargen.
                var lot=new Lot(F.Next++,w.Fruit,0,Math.Min(left,most),F.Day,F.Day){Cultivar=w.Cultivar,Source=w.Tree};  // ↳ Eigene Charge mit Sorte und Herkunftsbaum.
                S.Lots.Add(lot with{Until=F.Day+FreshDays(lot)-1});  // ↳ Frist nach Sorte oder Ware wie beim Pflücken.
            }  // ↳ Ende von Schleife über die Chargen
            kept+=w.Sound;  // ↳ Summe der gesunden Früchte.
        }  // ↳ Ende von Schleife über S.Windfall
        S.Windfall=null;  // ↳ Die Kiste ist leer.
        if(culled>0)F.Log.Events.Add($"{culled} faule Früchte aus dem Fallobst aussortiert.");  // ↳ Verlust im Tagesabschluss.
        return Yes($"Fallobst gesichtet · {kept} gesund ins Lager, {culled} faul aussortiert");  // ↳ Ergebnis der Sichtung.
    }  // ↳ Ende von FinishWindfall
    // Spielstandprüfung für Winterruhe und Fallobst: Ruhe in zulässiger Reihenfolge, auch je Waldbaumart, nie mehr faule als liegende
    // Früchte, jeder Teil der Kiste mit gültiger Baumkennung, passender Frucht und Sorte, jeder Baum nur einmal.
    internal static bool OrchardValid(State s)=>  // ↳ Aus SnapshotRules.
        s.Trees.All(t=>(t.Rest?.Valid(s.Farm.Day)??true)&&t.Ground>=0&&t.Rotten>=0&&t.Rotten<=t.Ground)&&  // ↳ Zustand je Baum.
        (s.WildRest is not {} wild||wild.Count==WildNeeds.Count&&wild.All(w=>WildNeeds.ContainsKey(w.Key)&&w.Value?.Valid(s.Farm.Day)==true))&&  // ↳ Jede Waldbaumart genau einmal.
        (s.Windfall is not {} box||box.Count>0&&box.DistinctBy(w=>w.Tree).Count()==box.Count&&  // ↳ Keine leere Kiste im Spielstand, ein Eintrag je Baum.
            box.All(w=>w is {Valid:true}&&w.Tree<s.Farm.Next&&(w.Cultivar==null?w.Fruit=="apple":  // ↳ Bäume ohne Sorte tragen Äpfel.
                Library.Varieties.TryGetValue(w.Cultivar,out var card)&&card.Orchard?.Fruit==w.Fruit)));  // ↳ Sorte und Frucht passen zusammen.
}  // ↳ Ende von Valley
