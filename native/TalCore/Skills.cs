using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Fertigkeiten der Hofleitung (BP-056.08). Jede Arbeit, die die Hofleitung selbst abschließt, zählt Erfahrung in
// genau einem Fach. Fünf Stufen machen die eigene Arbeit in diesem Fach je Stufe um 2 % schneller. Angestellte
// lernen weiter nach ihren eigenen Qualifikationen (BP-025.03), Mira arbeitet unverändert.
// Freischaltungen (BP-094.07) öffnen sich über Fertigkeitsstufen oder den Rang der Hofchronik. Sie fügen nur
// etwas hinzu und sperren nichts, was das Grundspiel schon bietet. Jede meldet sich einmal und bleibt in der
// Übersicht nachlesbar. Gemeldet wird, was seit dem Laden neu erreicht ist. Deshalb speichert der Hof nur die
// Erfahrung und die Tage der erreichten Stufen, und ein älterer Spielstand meldet nichts nachträglich.
public sealed record SkillField(string Key,string Name,string Work);  // ↳ Fach mit Schlüssel, Namen und der Arbeit, die mit jeder Stufe schneller geht.
public sealed record SkillState(SkillField Field,int Points,int Level,int Floor,int Ceiling,int Day)  // ↳ Anzeige eines Fachs, abgeleitet aus dem Spielstand und nicht gespeichert.
{  // ↳ Beginn von SkillState
    public string Title=>SkillBook.Titles[Level];  // ↳ Bezeichnung der erreichten Stufe, dieselben Wörter wie beim Personal ab Stufe 1.
    public int Percent=>Level*SkillBook.Percent;  // ↳ Tempovorteil der erreichten Stufe für die eigene Arbeit in diesem Fach.
    public double Progress=>Ceiling==0?1:(double)(Points-Floor)/(Ceiling-Floor);  // ↳ Anteil auf dem Weg zur nächsten Stufe, an der höchsten Stufe voll.
}  // ↳ Ende von SkillState
// Eine Freischaltung öffnet sich über eine Fertigkeitsstufe, über einen Rang oder über das zuerst Erreichte von beiden.
public sealed record Unlock(string Key,string Title,string Benefit,string Where,string Path,string Field="",int Level=0,int Rank=0);  // ↳ Schlüssel bleiben gespeichert und ändern sich nie.
public sealed record UnlockState(Unlock Def,bool Open,int Day,string Need,double Progress);  // ↳ Anzeige einer Freischaltung mit Tag, Voraussetzung und Fortschritt.

public sealed class SkillBook  // ↳ Gespeicherte Erfahrung und erreichte Stufen.
{  // ↳ Beginn von SkillBook
    public const int Ceiling=999_999,Percent=2,Knack=15,CareJoy=8,CalmJoy=12;  // ↳ Obergrenze je Fach, Tempo je Stufe und die Werte der Kniffe.
    public static readonly SkillField[] Fields=[  // ↳ Die vier Fächer in fester Reihenfolge.
        new("garten","Gärtnern","im Beet und im Garten"),  // ↳ Hacken, Säen, Gießen, Jäten, Düngen, Ernten, Saatgut, Kompost und Sammeln im Talwald und am Talhang.
        new("tiere","Tierhaltung","mit den Tieren"),  // ↳ Hühner, Schafe und Ziegen versorgen und pflegen, Eier, Wolle und Milch, Teich, Fische und Angeln am Talbach, Bienen, Honig und Kerzen. Kurz genug für zwei Zeilen der Meldekarte.
        new("kueche","Küche","in der Hofküche"),  // ↳ Einkochen, Gläser abholen, Frischkäse und Joghurt.
        new("handel","Handel","bei Verkauf und Transport")];  // ↳ Verkaufen, Dorfrunde, Ware laden, liefern und einlagern.
    public static readonly int[] Need=[0,25,90,220,450,900];  // ↳ Erfahrung, ab der die Stufen 0 bis 5 gelten.
    public static readonly string[] Titles=["am Anfang","angelernt","geübt","erfahren","Fachkraft","meisterlich"];  // ↳ Ab Stufe 1 dieselben Wörter wie bei den Qualifikationen des Personals.
    // Nur echte Arbeit zählt. Gehen, Wasser holen, Pausen, Essen, Bauen und Käufe bringen keine Erfahrung. Tiere und
    // Völker einsetzen, abgeben und Heu kaufen sind Käufe und Übergaben. Verarbeitung zählt in der Küche, wenn Lebensmittel
    // entstehen, sonst im Fach des Rohstoffs, wie das Straußbinden im Gärtnern. Ein Streifzug ins Umland zählt im Fach
    // seines Orts: Angeln am Talbach wie Angeln am Dorfsee in der Tierhaltung, Sammeln im Talwald und am Talhang wie Fallobst
    // auflesen im Gärtnern (BP-093.01, BP-093.04). Den Ort trägt der Auftrag in K, alle anderen Handgriffe brauchen ihn nicht.
    public static SkillField? FieldOf(string tool,string place="")=>tool switch{  // ↳ Ordnet einen abgeschlossenen Handgriff genau einem Fach zu, einen Streifzug nach seinem Ort.
        "hoe" or "sow" or "water" or "weed" or "feed" or "harvest" or "pick" or "plant" or "roots" or "uproot" or "mow" or "prune" or "nurse"  // ↳ Beetarbeit und Obstbäume.
            or "gather_fallen" or "sort_fallen"  // ↳ Fallobst unter dem Baum auflesen und am Haus sichten gehört zur Obsternte (BP-034.13).
            or "save_seed" or "cross" or "blend" or "sift" or "tie"  // ↳ Saatgut, Kreuzung, Kompost und Strauß binden zählen zum Gärtnern.
            or "pas_compost"=>Fields[0],  // ↳ Reifen Mist zu Kompost umsetzen zählt wie Kompost ansetzen und sieben.
        "hen_feed" or "hen_water" or "hen_care" or "hen_collect" or "hen_breed"  // ↳ Hühner versorgen, pflegen, Eier sammeln und brüten lassen.
            or "fish_filter" or "fish_catch" or "fish_stock" or "fish_clean" or "fish_feed" or "fish_probe" or "fish_skim"  // ↳ Teich anlegen, angeln, besetzen, pflegen, zufüttern, Wasser messen und Laub abschöpfen.
            or "pas_water" or "pas_care" or "pas_muck" or "pas_shear" or "pas_milk" or "pas_sort" or "pas_spin"  // ↳ Weidetiere tränken, pflegen, ausmisten, scheren, melken, Heu sichten und die eigene Wolle spinnen (BP-052.02, 054.01).
            or "bee_check" or "bee_harvest" or "bee_feed" or "bee_candle"=>Fields[1],  // ↳ Bienen durchsehen, Honig ernten, füttern und Kerzen aus dem eigenen Wachs ziehen (BP-052.01).
        "cook" or "jar" or "pas_cheese" or "pas_yogurt" or Smokery.Tool=>Fields[2],  // ↳ Einkochen, fertige Gläser abholen, Frischkäse und Joghurt aus der eigenen Milch, Räucherfisch aus dem eigenen Fang (BP-047.13).
        "sell" or "handout" or "load" or "deliver" or "return" or "unload" or "packrun"  // ↳ Verkauf, Dorfrunde, Laden, Einlagern und Transport eigener Ware. Verladen und Entladen von Einkäufen zählt wie jeder Kauf nicht.
            or "vase_set" or "vase_collect"=>Fields[3],  // ↳ Sträuße im Dorf aufstellen und wieder einsammeln.
        Outskirts.Tool=>place switch{Outskirts.Brook=>Fields[1],Outskirts.Forest or Outskirts.Hill=>Fields[0],_=>Townships.FromKey(place)!=null?Fields[3]:null},  // ↳ Talbach zählt in der Tierhaltung, Talwald und Talhang im Gärtnern, ein Handelsgang ins Nachbardorf im Handel (BP-012.03), ein Streifzug ohne bekannten Ort gar nicht.
        _=>null};  // ↳ Alle übrigen Handgriffe zählen nicht.
    public static int Weight(string tool)=>tool=="cook"?3:1;  // ↳ Einkochen ist ein langer Handgriff und zählt dreifach, alle anderen einfach.
    public static int LevelOf(int points){  // ↳ Stufe, die eine Erfahrungsmenge erreicht.
        int level=0;  // ↳ Beginnt am Anfang.
        while(level+1<Need.Length&&points>=Need[level+1])level++;  // ↳ Steigt, solange die nächste Schwelle erreicht ist.
        return level;  // ↳ Liefert die höchste erreichte Stufe.
    }  // ↳ Ende von LevelOf
    public static SkillField? Field(string key)=>Array.Find(Fields,f=>f.Key==key);  // ↳ Sucht ein Fach über seinen gespeicherten Schlüssel.
    // Der Katalog wird nur ergänzt. Gespeicherte Schlüssel behalten ihre Bedeutung.
    public static readonly Unlock[] Unlocks=[  // ↳ Alle Freischaltungen in der Reihenfolge der Übersicht.
        new("schwerpunkt1","Erster Schwerpunkt","Ein Platz für einen Schwerpunkt des Hofs. Für dessen Erzeugnisse zahlen Haushalte 2 % mehr.",  // ↳ Vorhandene Regel BP-094.05, hier nur gemeldet und erklärt.
            "Hofchronik › Schwerpunkte","focus",Rank:1),  // ↳ Öffnet sich mit dem Rang Bekannter Garten.
        new("zwetschgenroester","Hausrezept Zwetschgenröster","Zwetschgen in einer Nacht zu Röster einkochen. Das Gasthaus nimmt die Gläser ab.",  // ↳ Neues Rezept BP-070.08, der Schlüssel ist die Ware.
            "Hofküche › Rezept prüfen","kitchen","kueche",2),  // ↳ Öffnet sich mit Küche Stufe 2.
        new("auslese4","Auslese aus vier Nachkommen","Beim Saatgewinnen mit Auslese bleibt der beste von vier Nachkommen statt von drei.",  // ↳ Vorhandene Regel BP-038.10 und neuer Weg über das Gärtnern.
            "Saatgutbank › Merkmale","seedbank","garten",3,Rank:2),  // ↳ Öffnet sich mit Gärtnern Stufe 3 oder dem Rang Geschätzter Hof.
        new("ruhe","Ruhige Hand",$"Pflegst du die Hühner selbst, steigt ihr Wohlbefinden um {CalmJoy} statt {CareJoy} Punkte.",  // ↳ Mehr Wohlbefinden heißt öfter Eier der besten Güte.
            "Hühnerstall › Hühner pflegen","flock","tiere",3),  // ↳ Öffnet sich mit Tierhaltung Stufe 3.
        new("einkochen","Eingespielte Küche",$"Einkochen geht dir {Knack} % schneller von der Hand.",  // ↳ Gilt zusätzlich zum Tempo der Küchenstufe.
            "Hofküche › Einkochen","kitchen","kueche",3),  // ↳ Öffnet sich mit Küche Stufe 3.
        new("uebergabe","Flinke Übergabe",$"Verkaufen, Dorfrunde, Ware abholen und Einlagern gehen dir {Knack} % schneller.",  // ↳ Gilt zusätzlich zum Tempo der Handelsstufe.
            "Handel","trade","handel",3),  // ↳ Öffnet sich mit Handel Stufe 3.
        new("schwerpunkt2","Zweiter Schwerpunkt","Ein weiterer Platz für einen Schwerpunkt des Hofs.",  // ↳ Vorhandene Regel BP-094.05.
            "Hofchronik › Schwerpunkte","focus",Rank:3),  // ↳ Öffnet sich mit dem Rang Angesehener Betrieb.
        new("quittenbrot","Hausrezept Quittenbrot","Quitten in drei Nächten zu Quittenbrot eindicken. Das Café nimmt die Gläser ab.",  // ↳ Neues Rezept BP-070.08, der Schlüssel ist die Ware.
            "Hofküche › Rezept prüfen","kitchen","kueche",4),  // ↳ Öffnet sich mit Küche Stufe 4.
        new("auslese5","Auslese aus fünf Nachkommen","Beim Saatgewinnen mit Auslese bleibt der beste von fünf Nachkommen.",  // ↳ Vorhandene Regel BP-038.10 und neuer Weg über das Gärtnern.
            "Saatgutbank › Merkmale","seedbank","garten",5,Rank:4),  // ↳ Öffnet sich mit Gärtnern Stufe 5 oder dem Rang Musterhof.
        new("teich","Teichkunde",$"Angeln, Fische einsetzen, Zufüttern und Teich pflegen gehen dir {Knack} % schneller.",  // ↳ Gilt zusätzlich zum Tempo der Tierhaltungsstufe.
            "Teich › Angeln","fishery","tiere",5),  // ↳ Öffnet sich mit Tierhaltung Stufe 5.
        new("schwerpunkt3","Dritter Schwerpunkt","Ein dritter Platz für einen Schwerpunkt des Hofs.",  // ↳ Vorhandene Regel BP-094.05.
            "Hofchronik › Schwerpunkte","focus",Rank:5)];  // ↳ Öffnet sich mit dem Rang Aushängeschild des Tals.
    // Freischaltung eines Hausrezepts: gleicher Schlüssel wie die Ware und eine Küchenstufe, nie über den Rang.
    public static Unlock? RecipeLock(string recipe)=>Array.Find(Unlocks,u=>u.Key==recipe&&u.Path=="kitchen"&&u.Field=="kueche"&&u.Rank==0&&u.Key!="einkochen");  // ↳ Der Kniff Eingespielte Küche ist kein Rezept.
    // Gespeicherte Töpfe eines Hausrezepts setzen die Stufe voraus. Erfahrung geht nie verloren.
    public static bool Knows(SkillBook? book,string recipe)=>RecipeLock(recipe) is not {} u||LevelOf(book?.Points.GetValueOrDefault(u.Field)??0)>=u.Level;  // ↳ Prüfung beim Laden ohne Hof.
    // Handgriffe, die ein Kniff zusätzlich beschleunigt.
    public static string? KnackOf(string tool)=>tool switch{  // ↳ Liefert den Schlüssel der Freischaltung, die diesen Handgriff schneller macht.
        "cook"=>"einkochen",  // ↳ Eingespielte Küche.
        "sell" or "handout" or "load" or "deliver" or "unload"=>"uebergabe",  // ↳ Flinke Übergabe.
        "fish_catch" or "fish_stock" or "fish_clean" or "fish_feed"=>"teich",  // ↳ Teichkunde.
        _=>null};  // ↳ Andere Handgriffe haben keinen Kniff.

    public int Since=1;  // ↳ Tag, ab dem dieser Hof Erfahrung zählt.
    public Dictionary<string,int> Points=[];  // ↳ Erfahrung je Fach, nur Fächer mit Erfahrung stehen im Spielstand.
    public Dictionary<string,int[]> Reached=[];  // ↳ Tag je erreichter Stufe eines Fachs, der erste Wert gehört zu Stufe 1.

    // Jeder Wert stammt aus einer abgeschlossenen eigenen Arbeit.
    internal static bool Valid(State s){  // ↳ Prüft die Fertigkeiten beim Speichern und Laden.
        if(s.Skills is not {} b)return true;  // ↳ Höfe ohne Fertigkeiten speichern das Feld nicht.
        int day=s.Farm.Day;  // ↳ Heutiger Spieltag.
        if(b.Points==null||b.Reached==null||b.Since<1||b.Since>day)return false;  // ↳ Vollständig und nicht aus der Zukunft.
        if(b.Points.Any(p=>Field(p.Key)==null||p.Value is <0 or >Ceiling))return false;  // ↳ Nur bekannte Fächer mit erlaubter Erfahrung.
        foreach(var (key,days) in b.Reached){  // ↳ Die Stufen jedes Fachs folgen lückenlos aufeinander.
            if(!b.Points.ContainsKey(key)||days==null||days.Length<1||days.Length>Need.Length-1)return false;  // ↳ Höchstens fünf Stufen und nur in einem Fach mit Erfahrung.
            for(int i=0;i<days.Length;i++)if(days[i]<b.Since||days[i]>day||i>0&&days[i]<days[i-1])return false;  // ↳ Im gezählten Zeitraum und ohne Rückschritt im Datum.
        }  // ↳ Ende der Prüfung je Fach
        // Die Wirkung folgt allein der Erfahrung. Ändern spätere Fassungen die Schwellen, bleiben ältere Stufen als
        // Chronik stehen, und fehlende trägt der nächste Handgriff im Fach nach.
        return true;  // ↳ Alle Angaben sind stimmig.
    }  // ↳ Ende von Valid
}  // ↳ Ende von SkillBook

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public int SkillPoints(string field)=>S.Skills?.Points.GetValueOrDefault(field)??0;  // ↳ Erfahrung der Hofleitung in einem Fach.
    public int SkillLevel(string field)=>SkillBook.LevelOf(SkillPoints(field));  // ↳ Erreichte Stufe in einem Fach.
    int[] SkillDays(string field)=>S.Skills?.Reached.GetValueOrDefault(field)??[];  // ↳ Tage der eingetragenen Stufen eines Fachs.
    public IReadOnlyList<SkillState> Skills()=>SkillBook.Fields.Select(f=>{  // ↳ Alle vier Fächer für die Anzeige.
        int points=SkillPoints(f.Key),level=SkillBook.LevelOf(points);  // ↳ Erfahrung und Stufe dieses Fachs.
        bool top=level+1==SkillBook.Need.Length;  // ↳ An der höchsten Stufe gibt es kein nächstes Ziel.
        int day=SkillDays(f.Key) is {Length:>0} days?days[^1]:0;  // ↳ Tag der zuletzt erreichten Stufe, ohne Stufe 0.
        return new SkillState(f,points,level,SkillBook.Need[level],top?0:SkillBook.Need[level+1],day);  // ↳ Untere und obere Schwelle für den Fortschrittsbalken.
    }).ToArray();  // ↳ Feste Reihenfolge Gärtnern, Tierhaltung, Küche, Handel.
    // Tempo der eigenen Arbeit: 2 % je Stufe im Fach des Handgriffs, dazu ein freigeschalteter Kniff.
    internal double SkillRate(TaskOrder job){  // ↳ Wird nur für die Hofleitung in PersonalRate angewendet.
        if(S.Skills==null||SkillBook.FieldOf(job.Tool,job.K) is not {} field)return 1;  // ↳ Ohne Erfahrung oder ohne Fach unverändert. Ein Streifzug geht mit der Stufe im Fach seines Orts schneller.
        int percent=SkillLevel(field.Key)*SkillBook.Percent;  // ↳ Tempo der Stufe.
        if(SkillBook.KnackOf(job.Tool) is {} knack&&Knack(knack))percent+=SkillBook.Knack;  // ↳ Ein freigeschalteter Kniff kommt hinzu.
        return 1+percent*.01;  // ↳ Faktor auf das bisherige Arbeitstempo.
    }  // ↳ Ende von SkillRate
    // Ein Kniff gilt ab der Stufe, die ihn öffnet. Der Rang wird nur gelesen, wenn die Stufe noch fehlt.
    internal bool Knack(string key)=>Array.Find(SkillBook.Unlocks,u=>u.Key==key) is {} u&&Open(u,null);  // ↳ Prüft, ob eine Freischaltung offen ist.
    // Hausrezepte (BP-070.08): Ein Rezept mit gleichnamiger Freischaltung lässt sich erst ab deren Küchenstufe ansetzen.
    public bool RecipeOpen(string recipe)=>SkillBook.RecipeLock(recipe) is not {} u||Open(u,null);  // ↳ Alle übrigen Rezepte bleiben wie bisher offen.
    public string? RecipeBlock(string recipe)=>RecipeOpen(recipe)?null:SkillBook.RecipeLock(recipe) is {} u?  // ↳ Grund für Küche, Kochplan und Vorschau.
        $"Hausrezept · Du lernst es mit {SkillBook.Field(u.Field)!.Name} Stufe {u.Level} ({SkillBook.Titles[u.Level]}). Bisher Stufe {SkillLevel(u.Field)}.":null;  // ↳ Nennt Ziel und Stand.
    bool Open(Unlock u,int? rank)=>u.Field!=""&&SkillLevel(u.Field)>=u.Level||u.Rank>0&&(rank??Standing().Rank)>=u.Rank;  // ↳ Stufe oder Rang reicht.
    // Auslese über das Gärtnern: ab Stufe 3 aus vier, ab Stufe 5 aus fünf Pflanzen. Der Rang kann mehr geben.
    internal int SkillPool=>SkillLevel("garten") switch{>=5=>5,>=3=>4,_=>0};  // ↳ Wird in der Saatgutbank mit dem Wert des Rangs verglichen.
    // Wohlbefinden, um das eine Pflege die Hühner hebt. Die Ruhige Hand wirkt nur bei eigener Pflege.
    internal int CareJoy(bool own)=>own&&Knack("ruhe")?SkillBook.CalmJoy:SkillBook.CareJoy;  // ↳ Angestellte pflegen weiter mit dem bisherigen Wert.

    // Wird nach jeder abgeschlossenen eigenen Arbeit aufgerufen, auch wenn der Lernpfad schweigt. place ist der Ort eines Streifzugs.
    internal void GainSkill(string tool,string place=""){  // ↳ Zählt Erfahrung und trägt neu erreichte Stufen ein.
        if(SkillBook.FieldOf(tool,place) is not {} field)return;  // ↳ Nur Handgriffe mit Fach zählen, ein Streifzug im Fach seines Orts.
        var book=S.Skills??=new(){Since=F.Day};  // ↳ Der erste zählende Handgriff legt das Fertigkeitsbuch an.
        int after=book.Points[field.Key]=Math.Min(SkillBook.Ceiling,book.Points.GetValueOrDefault(field.Key)+SkillBook.Weight(tool));  // ↳ Erfahrung danach, nach oben begrenzt.
        var days=SkillDays(field.Key);int level=SkillBook.LevelOf(after);  // ↳ Bisher eingetragene Stufen und die Stufe nach diesem Handgriff.
        if(level>days.Length)book.Reached[field.Key]=[..days,..Enumerable.Repeat(F.Day,level-days.Length)];  // ↳ Jede neue Stufe genau einmal mit heutigem Tag.
    }  // ↳ Ende von GainSkill

    // Was beim Laden oder beim ersten Blick auf einen Hof schon erreicht ist, meldet sich nicht. Der Vergleich
    // lebt wie die übrigen Meldungen nur im Speicher und verändert den Spielstand nicht.
    (int[] Steps,HashSet<string> Open)? progressSeen;  // ↳ Stand beim letzten Blick: Stufen je Fach und offene Freischaltungen.
    int[] SkillSteps()=>SkillBook.Fields.Select(f=>SkillDays(f.Key).Length).ToArray();  // ↳ Zahl der eingetragenen Stufen je Fach in fester Reihenfolge.
    HashSet<string> OpenUnlocks(){  // ↳ Schlüssel aller heute offenen Freischaltungen.
        int rank=Standing().Rank;  // ↳ Rang einmal lesen.
        return SkillBook.Unlocks.Where(u=>Open(u,rank)).Select(u=>u.Key).ToHashSet();  // ↳ Stufe oder Rang reicht.
    }  // ↳ Ende von OpenUnlocks
    internal void AdoptProgress()=>progressSeen=(SkillSteps(),OpenUnlocks());  // ↳ Wird aus BeginObserving aufgerufen, bevor Meldungen verglichen werden.
    // Neue Stufen und Freischaltungen seit dem letzten Blick, je genau einmal. Die Reihenfolge der Liste ist die
    // Reihenfolge der Einträge. Die Karten zeigen den jüngsten Eintrag zuerst, also die Stufe vor dem Kniff.
    internal List<string> ProgressNews(){  // ↳ Wird aus Observe aufgerufen und merkt sich das Gemeldete im Speicher.
        var news=new List<string>();  // ↳ Texte der neuen Meldungen.
        if(progressSeen is not {} seen){AdoptProgress();return news;}  // ↳ Ohne früheren Blick gilt alles als bekannt.
        var open=OpenUnlocks();  // ↳ Heute offene Freischaltungen.
        int rank=Standing().Rank;  // ↳ Rang für den Grund der Meldung.
        foreach(var u in SkillBook.Unlocks.Where(u=>open.Contains(u.Key)&&!seen.Open.Contains(u.Key)))  // ↳ Neu offen in Katalogreihenfolge.
            news.Add($"Freigeschaltet · {u.Title} · {u.Benefit} {Reason(u,rank)} {u.Where}.");  // ↳ Nennt Nutzen, Grund und den Weg zur Funktion.
        var steps=SkillSteps();  // ↳ Heute eingetragene Stufen je Fach.
        for(int i=0;i<steps.Length;i++){  // ↳ Fächer in fester Reihenfolge.
            var f=SkillBook.Fields[i];  // ↳ Fach dieser Stelle.
            for(int level=seen.Steps[i]+1;level<=steps[i];level++)  // ↳ Stufen, die seit dem letzten Blick erreicht wurden.
                news.Add($"Fertigkeit · {f.Name} Stufe {level} · Jetzt {SkillBook.Titles[level]}: Die Arbeit {f.Work} geht dir {level*SkillBook.Percent} % schneller von der Hand.");  // ↳ Nennt das neue Tempo.
        }  // ↳ Ende der Stufen
        progressSeen=(steps,open);  // ↳ Alles bis hierher ist gemeldet.
        return news;  // ↳ Liefert die Texte in der Reihenfolge der Einträge.
    }  // ↳ Ende von ProgressNews
    // Der Grund nennt, was die Freischaltung tatsächlich geöffnet hat.
    string Reason(Unlock u,int rank)=>u.Field!=""&&SkillLevel(u.Field)>=u.Level?$"Grund: {SkillBook.Field(u.Field)!.Name} Stufe {u.Level}. Zu finden unter":  // ↳ Die Fertigkeit war zuerst da.
        $"Grund: Rang {HonourBook.Ranks[u.Rank].Title}. Zu finden unter";  // ↳ Sonst der Rang der Hofchronik.
    static string Condition(Unlock u)=>u.Field==""?$"Rang {HonourBook.Ranks[u.Rank].Title}":  // ↳ Nur über den Rang.
        u.Rank==0?$"{SkillBook.Field(u.Field)!.Name} Stufe {u.Level}":$"{SkillBook.Field(u.Field)!.Name} Stufe {u.Level} oder Rang {HonourBook.Ranks[u.Rank].Title}";  // ↳ Stufe oder beides.

    // Übersicht aller Freischaltungen: offen mit Tag, gesperrt mit Voraussetzung und Fortschritt zur nächsten Bedingung.
    public IReadOnlyList<UnlockState> Unlocks(){  // ↳ Ansicht für die Seite Fertigkeiten.
        var fame=Standing();  // ↳ Ansehen und Rang einmal lesen.
        return SkillBook.Unlocks.Select(u=>{  // ↳ Jede Freischaltung in Katalogreihenfolge.
            int skillDay=u.Field!=""&&SkillDays(u.Field) is var days&&days.Length>=u.Level?days[u.Level-1]:0;  // ↳ Tag der öffnenden Stufe.
            int rankDay=u.Rank>0?RankDay(u.Rank):0;  // ↳ Tag des öffnenden Rangs.
            bool open=Open(u,fame.Rank);  // ↳ Offen über Stufe oder Rang.
            int day=new[]{skillDay,rankDay}.Where(d=>d>0).DefaultIfEmpty(0).Min();  // ↳ Der frühere der beiden Tage zählt.
            if(open&&day==0)day=S.Skills?.Since??F.Day;  // ↳ Eine beim Laden übernommene Stufe hat keinen eigenen Tag.
            double skill=u.Field==""?0:Math.Min(1,(double)SkillPoints(u.Field)/SkillBook.Need[u.Level]);  // ↳ Fortschritt zur Stufe.
            double honour=u.Rank==0?0:Math.Min(1,(double)fame.Points/HonourBook.Ranks[u.Rank].Points);  // ↳ Fortschritt zum Rang.
            return new UnlockState(u,open,open?day:0,Condition(u),open?1:Math.Max(skill,honour));  // ↳ Der weitere Weg bestimmt den Balken.
        }).ToArray();  // ↳ Feste Reihenfolge des Katalogs.
    }  // ↳ Ende von Unlocks
    // Erster Tag, an dem die Auszeichnungen den Rang erreicht haben.
    int RankDay(int rank){  // ↳ Liest nur die eingetragenen Auszeichnungen.
        int points=0;  // ↳ Summe des Ansehens bis zum jeweiligen Tag.
        foreach(var h in Annals.Honours.OrderBy(h=>h.Day)){  // ↳ Auszeichnungen in zeitlicher Folge.
            points+=HonourBook.ById[h.Id].Points;  // ↳ Ansehen dieser Auszeichnung hinzurechnen.
            if(HonourBook.Rank(points)>=rank)return h.Day;  // ↳ Tag, an dem der Rang erreicht war.
        }  // ↳ Ende der Auszeichnungen
        return 0;  // ↳ Rang noch nicht erreicht.
    }  // ↳ Ende von RankDay
    // Je erreichter Stufe eine Zeile in der Hofchronik, mit dem Kniff, den diese Stufe öffnet.
    internal IEnumerable<ChronicleLine> SkillLines(Func<int,int> year)=>SkillBook.Fields.SelectMany(f=>SkillDays(f.Key).Select((day,i)=>{  // ↳ Ansicht, kein zusätzliches Speicherfeld.
        int level=i+1;  // ↳ Der erste Tag gehört zu Stufe 1.
        var knacks=SkillBook.Unlocks.Where(u=>u.Field==f.Key&&u.Level==level).Select(u=>u.Title).ToArray();  // ↳ Kniffe dieser Stufe.
        return new ChronicleLine(day,year(day),"Fertigkeit",$"{f.Name} Stufe {level}",  // ↳ Titel der Chronikzeile.
            $"Jetzt {SkillBook.Titles[level]} · Die Arbeit {f.Work} geht {level*SkillBook.Percent} % schneller."+  // ↳ Text mit dem neuen Tempo, ohne Namen, damit er nach einer Übergabe stimmt.
            (knacks.Length>0?$" Freigeschaltet: {string.Join(", ",knacks)}.":""),0);  // ↳ Nennt einen geöffneten Kniff.
    }));  // ↳ Ende von SkillLines
}  // ↳ Ende von Valley
