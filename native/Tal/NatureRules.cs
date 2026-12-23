using static Tal.PlantGuidance;  // ↳ Importiert Tal.PlantGuidance
using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    string plantFigures="";  // ↳ Initialisiert plantFigures mit ""
    // The figures line of the plant page as drawn last, and whether it fits at the smallest size without being cut.
    internal string PlantFigures=>plantFigures;  // ↳ PlantFigures liefert plantFigures
    internal bool PlantFiguresFit=>Body.GetStringSize(plantFigures,fontSize:13).X<=790;  // ↳ PlantFiguresFit liefert Body.GetStringSize(plantFigures…
    static readonly (string Title,Injury Mask,string Look,string Check)[] leafGroups=[  // ↳ Sichtbare Formen sind Anhaltspunkte. Die Ursachen stammen aus der Feldbeobachtung.
        ("Welke",Injury.Drought,"Hängende Blätter und Spitzen","Prüfe vor dem Gießen die Feuchte. Auch älterer Stress kann Blätter hängen lassen."),  // ↳ Die Haltung allein beweist keinen Wassermangel.
        ("Wurzelstau",Injury.WetRoots,"Nasse Wurzeln trotz schlaffer Blätter","Gieße bei Staunässe nicht nach. Prüfe Boden und Drainage am Standort."),  // ↳ Trennt den Gegenfall von trockenem Boden.
        ("Blässe",Injury.Nutrition|Injury.Shade|Injury.Crowding,"Helle Flächen zwischen den Blattadern","Prüfe Nährstoffe, Licht und Platz. Entferne Unkraut, wenn es die Kultur bedrängt."),  // ↳ Berücksichtigt auch Konkurrenz und Schatten.
        ("Flecken",Injury.Mildew,"Helle Flecken und staubiger Belag","Prüfe unter Befallswege den Pilzbefall. Pflege betroffene Beete im Pflanzenverlauf."),  // ↳ Unterscheidet Belag und Fraß.
        ("Löcher",Injury.Insects,"Löcher und angefressene Ränder","Prüfe unter Befallswege die Blattläuse im Beet und mögliche Quellen in der Nähe."),  // ↳ Die Ursache muss zum Befund passen.
        ("Blattrand",Injury.Heat|Injury.Salt|Injury.Mineral,"Trockene oder verfärbte Ränder","Prüfe Hitze am Standort und die Wasserqualität im Wasserbuch."),  // ↳ Randschäden können mehrere Ursachen haben.
        ("Knick",Injury.Storm|Injury.Wind|Injury.Wheel,"Geneigte oder geknickte Triebe","Vergleiche Wind und Böen am Standort. Führe die Karre um das Beet herum."),  // ↳ Trennt mechanische Einwirkung vom Wasserbedarf.
        ("Blattverlust",Injury.Old|Injury.Frost,"Fehlendes Blattgewebe oder abgestorbene Triebe","Prüfe Alter und Kälte. Im Bestand erkennst du abgestorbene Pflanzen und Schäden am Gewebe.")  // ↳ Keine erfundene Blattzahl je Pflanze.
    ];  // ↳ Jede bekannte Belastung gehört genau einer Vergleichsgruppe an.
    int leafGroup=-1;  // ↳ Ohne Auswahl bleiben Verlauf und Befallswege unverändert.
    internal (int Bed,string Shape,Injury Now,Injury? Old,string Advice) LeafReading {get;private set;}  // ↳ Gibt der Bedienprobe die tatsächlich dargestellten Befunde.
    void ShowLeafGuide(Tile tile){  // ↳ Beginnt mit dem ersten akuten Befund, danach mit der ersten bleibenden Spur.
        var current=V.BedFindings(tile).Causes;var flags=current==0?V.History(tile)?.Scars??0:current;  // ↳ Eine fehlende Akte bleibt in der Anzeige ausdrücklich unbekannt.
        leafGroup=Math.Max(0,Array.FindIndex(leafGroups,g=>(g.Mask&flags)!=0));pestPanel=false;  // ↳ Bei unbelasteten Pflanzen zunächst die Wasserversorgung zeigen.
    }  // ↳ Ändert weder die Pflanze noch ihre Pflege.
    internal float LeafInk {get;private set;}  // ↳ Helligkeit der tatsächlich gezeichneten Formen für die Bedienprobe.
    void LeafShape(int index,float x,float y){  // ↳ Feste Konturen bleiben auch bei reduzierter Bewegung und ohne Farbinformation lesbar.
        var pen=TextOn(ScreenRect(new(x-12,y-12,24,24)).GetCenter(),Ink);  // ↳ Dieselbe kontrastreiche Zeichenfarbe wie bei der benachbarten Beschriftung verwenden.
        LeafInk=Math.Min(LeafInk,Botanical.Luma(pen));  // ↳ Prüft auch das dunkelste der acht Symbole in der Kontrastansicht.
        void Line(float a,float b,float c,float d)=>DrawLine(new(x+a,y+b),new(x+c,y+d),pen,2.4f,true);  // ↳ Zeichnet im selben Maßstab wie die Beschriftung.
        if(index<2){BedIcons(new(false,false,index==0,index==1),true,x-8,y,pen);return;}  // ↳ Verwendet den Tropfen und die Wellen des Beetfensters.
        if(index==6){Line(-8,12,-4,-3);Line(-4,-3,11,3);Line(-4,-3,-11,-8);Line(11,3,9,-3);return;}  // ↳ Knick mit seitlich weggekipptem Zweig.
        Line(-11,11,8,-8);Line(-8,8,-10,-2);Line(-10,-2,-4,-9);  // ↳ Gemeinsame Mittelrippe und linke Blatthälfte.
        if(index==7){Line(-5,5,5,6);Line(1,-1,0,-8);return;}  // ↳ Nur die Adern bleiben an der offenen Seite.
        Line(-4,-9,10,-10);Line(10,-10,9,3);Line(9,3,3,8);Line(3,8,-8,8);  // ↳ Geschlossenes Blatt für die übrigen Merkmale.
        if(index==2){Line(-4,4,-5,-4);Line(0,0,6,1);return;}  // ↳ Blattadern kennzeichnen ausbleichende Zwischenräume.
        if(index==5){Line(-6,-1,-2,-6);Line(-2,-6,4,-7);Line(7,2,2,5);return;}  // ↳ Doppelte Kante für Randschäden.
        foreach(var p in new[]{new Vector2(-4,-3),new Vector2(4,3)}){  // ↳ Vollpunkte und offene Kreise bleiben unabhängig von der Farbe unterscheidbar.
            if(index==3)DrawCircle(new Vector2(x,y)+p,2.5f,pen);else DrawArc(new Vector2(x,y)+p,2.6f,0,Mathf.Tau,14,pen,2,true);  // ↳ Fleck oder Loch.
        }  // ↳ Ende der beiden Markierungen.
    }  // ↳ Das Piktogramm löst selbst keine Eingabe aus.
    void LeafGuide(Site place,Tile tile,Injury now,PlantHistory? history){  // ↳ Nutzt dieselben Messwerte und Narben wie der Pflanzenverlauf.
        var signs=V.Signs(tile);  // ↳ Zeigt Reife und Kreuzung mit denselben Zeichen wie auf der Beetkarte.
        string phase=signs.Ready?"Erntereif":Valley.Atlas.Profiles[tile.Crop].Stage(tile);  // ↳ Auch eine Kreuzung behält ihre Wachstumsphase.
        LeafInk=1;BedIcons(signs,false,670,275,TextOn(ScreenRect(new(670,264,40,22)).GetCenter(),Ink));int width=IconWidth(signs,false);  // ↳ Hält Korb und Verzweigung voneinander getrennt.
        T(phase+(signs.Cross?" · Kreuzung":"")+"   /   Wähle ein mögliches Anzeichen.",670+width,275,779-width,18,Ink);  // ↳ Benennt die Formen unabhängig von Farbe und Ton.
        for(int i=0;i<leafGroups.Length;i++){  // ↳ Zwei Spalten mit vier gleich hohen Feldern.
            int pick=i,x=675+i%2*399,y=302+i/2*50;var g=leafGroups[i];  // ↳ Hält die gewählte Form beim Vergleich mit dem Nachbarbeet fest.
            bool active=(now&g.Mask)!=0,scar=((history?.Scars??0)&g.Mask)!=0;  // ↳ Ein neues Problem und alter Schaden können gleichzeitig vorliegen.
            string state=active?(scar?"jetzt und Spur":"jetzt"):scar?"alte Spur":history==null?"keine Akte":"kein Befund";  // ↳ Fehlende Vorgeschichte nie als gesund ausgeben.
            LeafShape(i,x+13,y+21);  // ↳ Ergänzt die Beschriftung außerhalb der Taste.
            ChoiceButton(x+34,y,344,42,g.Title+" · "+state,()=>leafGroup=pick,pick==leafGroup,size:17,control:"Blatt "+g.Title,advice:g.Look);  // ↳ Jeder Eintrag ist mit Maus und Tastatur erreichbar.
        }  // ↳ Auch unbelastete Formen lassen sich nachschlagen.
        var selected=leafGroups[leafGroup];var live=now&selected.Mask;Injury? old=history==null?null:history.Scars&selected.Mask;  // ↳ Wechselt nur die gewählte Gruppe im Detailbereich.
        string water=signs.Soggy?"Staunässe":signs.Dry?"Wasserbedarf":"Feuchte";  // ↳ Dieselbe Vorrangregel wie auf der Bodenkarte.
        string advice=leafGroup==0&&signs.Soggy?"Staunässe. Gieße nicht nach. Prüfe unter Wurzelstau die aktuellen Befunde.":selected.Check;  // ↳ Bei nasser Erde keine gegenteilige Empfehlung.
        LeafReading=(tile.Id,selected.Title,live,old,advice);  // ↳ Die Angaben sind an die tatsächlich gemessene Fläche gebunden.
        Card(666,514,792,233,Pine,14);  // ↳ Der Lesebereich ersetzt nur während der Blattansicht das Tagesdiagramm.
        T(selected.Look,685,544,749,19,Milk,false,true);  // ↳ Das Merkmal wird durch Text und Form beschrieben.
        T("Jetzt · "+DamageNames(live),685,578,748,17,Milk);  // ↳ Eine reine Altspur gilt nicht als aktive Belastung.
        T("Dauerhafte Spuren · "+(old.HasValue?DamageNames(old.Value):"unbekannt"),685,608,748,17,Milk);  // ↳ Auch bei Altständen ohne Akte fehlt kein Negativhinweis.
        BedIcons(signs,true,685,639,Milk);  // ↳ Wiederholt die aktuelle Wassermarkierung auch bei einer anderen gewählten Form.
        T($"{water} {V.Game.Moisture(tile)} % · Mindestfeuchte {Planting.For(tile).Water} % · Beet #{tile.Id}",707,639,724,17,Mint);  // ↳ Ein Prozentwert ohne Mindestwert reicht für eine Entscheidung nicht aus.
        Hint(advice,685,681,741,Milk,17,24);  // ↳ Begründet die nächste Kontrolle ohne automatische Behandlung.
        Button(669,780,250,44,"Zum Verlauf",()=>leafGroup=-1,size:17);  // ↳ Führt direkt zurück zu Verlauf und Pflege.
        Button(933,780,248,44,"Zum Bestand",()=>{leafGroup=-1;climateTab=3;},size:17);  // ↳ Zeigt die Einzelpflanzen im aktuellen Beet.
        Button(1195,780,263,44,"Pflanze ansehen",()=>App.Inspect(place.Id,true),true,size:17);  // ↳ Holt die tatsächliche Kultur mit dem üblichen Kamerawinkel heran.
    }  // ↳ Keine Pflege, Auswahl oder Buchung am Hof verändert.
    bool pestPanel;  // ↳ Den Befall anstelle der Tagesbalken aufklappen.
    internal PestNight? ShownPests {get;private set;}  // ↳ Die angezeigte Quelle für den Spielabgleich festhalten.
    void PestPage(Tile tile,PlantHistory? history){  // ↳ Die letzte abgeschlossene Nacht vom heutigen Pflegezustand trennen.
        ShownPests=history?.Pests;  // ↳ Ohne Nachweis gibt es keine unterstellte Übertragung.
        string Via(int id,int before,int after)=>id>0?$"von Beet #{id}":after>before?"vor Ort":after<before?"abgeklungen":"unverändert";  // ↳ Die Richtung stammt aus der damaligen Belastung.
        string line=ShownPests is {}?$"Tag {history!.Last} · vor und nach der Nacht · heute":"Aktueller Befall · keine aufgezeichnete Übertragung";  // ↳ Auch alte Akten ohne Wege bleiben lesbar.
        T(line,684,292,748,18,Milk,false,true);  // ↳ Die Zahlen sind Druckwerte und keine Tierzählung.
        string mildew=ShownPests is {} a?$"{a.FungusBefore} → {a.FungusAfter} · {Via(a.FungusFrom,a.FungusBefore,a.FungusAfter)} · ":"";  // ↳ Die Sporen kommen bei warmem, feuchtem Wetter.
        string aphids=ShownPests is {} b?$"{b.AphidsBefore} → {b.AphidsAfter} · {Via(b.AphidsFrom,b.AphidsBefore,b.AphidsAfter)} · ":"";  // ↳ Für Läuse gilt eine eigene Ausbreitungsgrenze.
        T($"Falscher Mehltau · {mildew}jetzt {history?.Infection??0} / 100",684,330,748,17,Milk);  // ↳ Der Verlauf umfasst auch die bereits erfolgte Pflege.
        T($"{Valley.AphidName(tile.Crop)} · {aphids}jetzt {history?.Insects??0} / 100",684,362,748,17,Milk);  // ↳ Pro Kultur eine typische Modellart nennen.
        T(V.Nature.Infestation==0?"Befall ist aus. Vorhandene Werte klingen ab.":"Freiland · gleiche Kultur ab 26 Punkten · Sporen bis 4 m, Läuse bis 3 m",684,404,749,16,Mint);  // ↳ Die Spielgrenzen am Ort zeigen.
        T("Pflege nur hier. Behandle auch die Quelle, um neuen Eintrag zu verhindern.",684,439,749,16,Mint);  // ↳ Der Pflegeauftrag bleibt auf die ausgewählte Kultur beschränkt.
    }  // ↳ Ende der Befallsansicht.
    void HealthPage(Site? place,Tile? t)  // ↳ Definiert die Aktion HealthPage
    {  // ↳ Beginn von HealthPage
        ShownPests=null;LeafReading=default;  // ↳ Beim Beetwechsel nie die Quelle des vorherigen Standorts übernehmen.
        if(t==null||t.Crop==""||place==null){  // ↳ Führt den Zweig aus, wenn t==null||t.Crop==""||place==null
            T("Ein bepflanztes Beet wählen",676,207,747,25,Green,false,true);  // ↳ Zeichnet den Text „Ein bepflanztes Beet wählen“
            Hint("Die hellen Punkte markieren Beete. Klicke auf einen Punkt oder springe direkt zu einer Kultur. Die ersten Messwerte entstehen nach einem Tageswechsel.",676,265,698,Ink,19,27);  // ↳ Ruft Hint auf
            var first=F.Tiles.FirstOrDefault(b=>b.Crop!="");  // ↳ Initialisiert first mit den ersten Treffer oder den Standardwert aus F.Tiles
            Button(675,385,338,46,"Zur ersten Kultur",()=>sampleCell=Valley.CentreOf(V.By(first!.Id)!),  // ↳ Bietet „Zur ersten Kultur“ als Aktion an
                blocked:first==null?"Säe zuerst eine Kultur aus.":null,primary:true);  // ↳ Übergibt first==null?"Säe zuerst eine Kultur aus…
            Button(1027,385,374,46,"Zur Standortkarte",()=>climateTab=0);  // ↳ Bietet „Zur Standortkarte“ als Aktion an
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung t==null||t.Crop==""||place==null
        var r=V.History(t);  // ↳ Initialisiert r mit V.History(t)
        var a=V.BedFindings(t);  // ↳ Zeigt am Ziel des Hofrats denselben aktuellen Staunässebefund
        int n=V.Game.HarvestUnits(t),q=V.Game.Grade(t);  // ↳ Legt n, q vom Typ int an
        T(Valley.Content.Goods[t.Crop].Name+"   /   "+Valley.Atlas.Profiles[t.Crop].Stage(t),672,194,382,23,Ink,false,true);  // ↳ Ruft T auf
        T($"Prognose   ·   {n} Stück   /   {Valley.Content.Quality[q]}   /   {Euro.Show(V.Game.Value(t.Crop,q,n))} zum Tagespreis",672,234,776,18,Green);  // ↳ Ruft T auf
        SwitchButton(1068,168,180,41,"Blattbild",()=>{if(leafGroup>=0)leafGroup=-1;else ShowLeafGuide(t);},leafGroup>=0,size:17,control:"Blattbild",advice:"Anzeichen, aktuelle Belastungen und bleibende Spuren vergleichen.");  // ↳ Eine zweite Betätigung führt zum Verlauf zurück.
        SwitchButton(1260,168,198,41,"Befallswege",()=>{leafGroup=-1;pestPanel=!pestPanel;},pestPanel,size:17,control:"Befallswege",advice:"Sieh dir Sporen, Blattläuse und die Wirkung deiner Pflege an.");  // ↳ Wechselt vom Blattbild direkt zur aufgezeichneten Übertragung.
        if(leafGroup>=0){LeafGuide(place,t,a.Causes,r);return;}  // ↳ Zeigt jeweils nur eine Darstellung desselben Beets.
        Card(666,265,792,201,Pine,14);  // ↳ Ruft Card auf
        if(pestPanel)PestPage(t,r);else{  // ↳ Diagnose und Pflege bleiben unter beiden Ansichten bedienbar.
        T("Verlauf   ·   Tagesende",684,289,291,17,Milk,false,true);  // ↳ Zeichnet den Text „Verlauf  ·  Tagesende“
        T("Vitalität",964,289,118,16,Mint);  // ↳ Zeichnet den Text „Vitalität“
        T("Feuchte",1096,289,127,16,Ice);  // ↳ Zeichnet den Text „Feuchte“
        T("Dauerschaden",1240,289,194,16,Coral);  // ↳ Zeichnet den Text „Dauerschaden“
        if(r==null||r.Days.Count==0)T("Noch kein abgeschlossener Wachstumstag.",686,361,745,18,Sub,true);  // ↳ Zeichnet den Text „Noch kein abgeschlossener Wachstumstag.“, falls r==null||r.Days.Count==0
        else{  // ↳ Führt den Alternativzweig aus
            for(int i=0;i<r.Days.Count;i++){  // ↳ Wiederholt den Schritt, solange i<r.Days.Count
                var row=r.Days[i];int x=694+63*i;  // ↳ Initialisiert row mit r.Days[i]
                void Bar(int offset,int amount,Color tint){  // ↳ Definiert die lokale Funktion Bar
                    float h=Math.Clamp(amount,0,100)*.76f;  // ↳ Initialisiert h mit Math.Clamp(amount,0,100)*.76f
                    DrawRect(new Rect2(x+offset,401-h,12,h),tint);  // ↳ Ruft DrawRect auf
                }  // ↳ Ende von Bar
                Bar(0,row.Vigor,Mint);Bar(15,row.Water,Ice);Bar(30,row.Damage,Coral);  // ↳ Ruft Bar auf
                T(row.Stress>24?"! "+row.Day:row.Day.ToString(),x-7,428,56,15,Milk,true);  // ↳ Ruft T auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende der unveränderten Tagesbalken.
        int thirst=r?.Thirst??0,rot=r?.Rot??0;  // ↳ Legt thirst, rot vom Typ int an
        string Figures(bool counted)=>r==null?"Pflanzenakte fehlt   ·   Vitalität, Stress, Dauerschaden und Saatgüte unbekannt":  // ↳ Ersetzt fehlende Messungen nicht durch eine gesunde Pflanze
            $"Vitalität {r.Vigor}   ·   Stress {r.Stress}   ·   Dauerschaden {r.Scar}   ·   Saatgüte {Valley.Content.Quality[r.SeedGrade]}"+  // ↳ Zeigt nur aufgezeichnete Werte einschließlich belegter Nullwerte
            (thirst>0?$"   ·   Trockenstress {thirst} {(thirst==1?"Tag":"Tage")}"+(counted?V.CountedNote(t!,thirst):""):"")+  // ↳ Ergänzt die Deklaration von Figures
            (rot>0?$"   ·   Fäulnis {rot} {(rot==1?"Nacht":"Nächte")}"+(counted?V.CountedNote(t!,rot):""):"");  // ↳ Ergänzt die Deklaration von Figures
        // Own lines count stress days and rot nights by their hardiness. The count stands beside them while the line fits uncut.
        plantFigures=Figures(true);  // ↳ Setzt plantFigures auf Figures(true)
        if(!PlantFiguresFit)plantFigures=Figures(false);  // ↳ Setzt plantFigures auf Figures(false), falls !PlantFiguresFit
        Twofold(plantFigures,670,497,790,17,Ink);  // ↳ Werte der Pflanzenakte, bei Enge in zwei Zeilen zu 15 Punkten statt in einer zu 13 (BP-105.06).
        T("Jetzt   ·   "+DamageNames(a.Causes),670,532,786,17,a.Causes==0?Green:Rust);  // ↳ Ruft T auf
        T("Dauerhafte Spuren   ·   "+(r==null?"unbekannt":DamageNames(r.Scars)),670,563,786,17,Fade);  // ↳ Trennt eine fehlende Akte von einer Kultur ohne bleibende Schäden
        Hint(Diagnosis(a.Causes,r),670,603,761,Ink,18,23);  // ↳ Ruft Hint auf
        string risk=V.Nature.Damage==0?"Zusätzliche Ernteschäden sind aus. Die bisherigen Anbauregeln gelten weiter.":  // ↳ Kennzeichnet die abgeschaltete Schadensregel
            r==null?"Ernteverlust durch Umweltfolgen ohne Pflanzenakte unbekannt.":  // ↳ Fehlende Aufzeichnungen belegen keinen Verlust von null Stück
            r.LossDay==F.Day&&V.LossBlock(t)==null?"Nur diese Nacht ist ein Totalausfall möglich. Unter Bestand kannst du widerrufen.":  // ↳ Keine garantierte Mindesternte bei ausdrücklich zugelassener Ausnahme.
            $"Ertrag unter Risiko   ·   {r.Missing} Stück weniger durch Umweltfolgen. Mindestens ein Stück bleibt.";  // ↳ Verwendet die gespeicherte Minderungsmenge
        T(risk,671,696,772,17,Green);  // ↳ Ruft T auf
        // Im Freiland entscheidet der Boden, ab welcher Nässe sich Wasser an den Wurzeln staut, und die Kultur,
        // ab welcher Nacht sie erfriert. Vom Frost steht nur das Wichtigste in der Zeile.
        if((V.WetRule>0||V.FrostRule>0)&&place.Kind=="bed"){  // ↳ Führt den Zweig aus, wenn (V.WetRule>0||V.FrostRule>0)&&place.Kind…
            int hold=V.DrainageOf(t),nights=V.History(t)?.Frost??0;  // ↳ Legt hold, nights vom Typ int an
            bool soggy=V.WetRule>0&&V.Waterlogged(t),threat=V.FrostThreat(t),covered=V.Fleeced(t.Id);  // ↳ Legt soggy, threat, covered vom Typ bool an
            string frost=V.FrostRule==0?"":threat?(covered?"erfriert trotz Vlies heute Nacht":"erfriert heute Nacht"):  // ↳ Initialisiert frost mit je nach V.FrostRule==0 entweder "" oder threat?(covered?"…
                nights>0?$"{nights} {(nights==1?"Frostnacht":"Frostnächte")}":covered?"unter Vlies":"";  // ↳ Verknüpft die Teilausdrücke mit >
            string soil=$"Boden {V.BedSoil(t)}{(V.Sunken(t)?" in einer Senke":"")}   ·   {(hold>=3?"keine Staunässe":"Staunässe "+Valley.ToleranceName(hold))}";  // ↳ Initialisiert soil mit $"Boden {V.BedSoil(t)}{(V.Sunken(t)?" in…
            string wet=V.WetRule==0?"":frost!=""?soil+(V.Drained(t.Id)?"   ·   Drainage":"")+(soggy?"   ·   im Wasser":""):  // ↳ Initialisiert wet mit je nach V.WetRule==0 entweder "" oder frost!=""?soil+(V…
                soil+$"   ·   {(V.Drained(t.Id)?"Drainage liegt":"ohne Drainage")}"+(soggy?"   ·   steht jetzt im Wasser":"");  // ↳ Verknüpft die Teilausdrücke mit +
            T(string.Join("   ·   ",new[]{wet,frost}.Where(x=>x!="")),671,719,772,17,soggy||threat||nights>0?Rust:Fade);  // ↳ Ruft T auf
        }  // ↳ Ende von Bedingung (V.WetRule>0||V.FrostRule>0…
        CareButton("nurse",place.At);  // ↳ Ruft CareButton auf
    }  // ↳ Ende von HealthPage

    static readonly (string Title,string Detail)[] rules=[  // ↳ Initialisiert rules mit [ ("Verwilderung","Gras, Jungbäume und…
        ("Verwilderung","Gras, Jungbäume und Gehölze auf eigenem, ungenutztem Land. Eingänge bleiben frei."),  // ↳ Ergänzt das Feld rules
        ("Ausbreitung","Ab Mittel tragen Wind, Ameisen und abfließender Regen einzelne Samen."),  // ↳ Ergänzt das Feld rules
        ("Tritt & Radspuren","Leicht erzeugt nur Spuren. Ab Mittel verdichtet sich Boden. Mit Schäden leiden Pflanzen unter Rädern."),  // ↳ Ergänzt das Feld rules
        ("Mikroklima","Verdunstung verbraucht Bodenfeuchte. Anhaltender Stress kann Wachstumstage kosten."),  // ↳ Ergänzt das Feld rules
        ("Pflanzenschäden","Stark kann Pflanzen töten. Totalausfall nur nach Bestätigung unter Bestand."),  // ↳ Ergänzt das Feld rules
        ("Sturm","Böen in Kronenhöhe legen Triebe um oder brechen sie. Dauerhafte Folgen erfordern Pflanzenschäden."),  // ↳ Ergänzt das Feld rules
        ("Schädlinge & Pilze","Nässe und Wärme fördern Befall. Prüfe im Pflanzenverlauf die Befallswege und pflege auch Nachbarbeete.")  // ↳ Ergänzt das Feld rules
    ];  // ↳ Ergänzt das Feld rules
    static readonly (string Title,string Detail)[] chainRules=[  // ↳ Initialisiert chainRules mit [ ("Trockenperioden","Tage ohne…
        ("Trockenperioden","Tage ohne Niederschlag senken den Brunnen, belasten Kulturen und verknappen die Ware im Tal."),  // ↳ Ergänzt das Feld chainRules
        ("Dauerregen","Anhaltender Regen staut Wasser in schweren Böden, lässt Kulturen faulen und verknappt verderbliche Ware."),  // ↳ Ergänzt das Feld chainRules
        ("Spätfrost","Klare Frühlingsnächte unter null erfrieren junge Kulturen und Obstblüten und verknappen junge Ware.")  // ↳ Obstblüten aller Obstarten wie in der Spätfrostkette, bis zum 23.12. „Apfelblüten“.
    ];  // ↳ Ergänzt das Feld chainRules
    int meadowRoutePage=-1;  // ↳ Nur die sichtbare Seite der vergangenen Nacht merken.
    internal Cell SeedLocation=>sampleCell;  // ↳ Prüft die tatsächlich gewählte Karte nach dem Sprung aus einer Zeile.
    internal int? ShownJoint {get;private set;}  // ↳ Angezeigten Moosbestand am gewählten Pflastermeter prüfen.
    void MeadowRoutePage(){  // ↳ Jeder Weg nennt genau eine Quelle, ein Ziel und die transportierte Art.
        var routes=V.LastSeedRoutes;  // ↳ Nur ablesen, keine erneute Verteilung.
        const int rows=5;int last=Math.Max(0,(routes.Count-1)/rows);meadowRoutePage=Math.Min(meadowRoutePage,last);  // ↳ Wechsel auf einen kleineren Bestand bleibt sicher.
        T($"Samenwege · letzte Nacht · {routes.Count} Einträge",146,187,1040,24,Ink,false,true);  // ↳ Gezählt werden Einträge, nicht geerntete Pflanzen.
        Button(1160,161,291,43,"Zurück zu Spielregeln",()=>meadowRoutePage=-1,size:16);  // ↳ Einfacher Rückweg ohne Umschalten der Ausbreitung.
        Hint("Ab Ausbreitung Mittel wandert Löwenzahn mit dem Wind. Ameisen tragen Veilchensamen auf lockerem Boden. Regen spült Breitwegerich bergab. Im Beet ist ein Eintrag noch keine Keimung.",148,233,1289,Fade,17,24);  // ↳ Wetter, Bodenzustand und Art verbinden.
        if(routes.Count==0)T("Kein Eintrag in der letzten Nacht. Lass einen blühenden Wiesenstreifen stehen.",150,328,1250,19,Ink);  // ↳ Auch vor dem ersten Tageswechsel verständlich.
        for(int r=0;r<rows;r++){  // ↳ Die übrigen Wege sind über die Seiten erreichbar.
            int index=meadowRoutePage*rows+r;if(index>=routes.Count)break;  // ↳ Die letzte Seite kann kürzer sein.
            var way=routes[index];int y=300+57*r;  // ↳ Eine Zeile pro angekommenem Samen.
            string spot=way.Bed>0?$"Eintrag an Beet #{way.Bed}":way.Via switch{SeedWay.Regen=>"Bodendeckung",SeedWay.Ameise=>"Blühangebot",_=>"Rosette"};  // ↳ Die Wirkung richtet sich nach Ziel und Art.
            Box(140,y,1316,52,new Color("e4eee7"),9);  // ↳ Quelle und Ziel gehören sichtbar zu derselben Beobachtung.
            T(way.Species,153,y+27,225,18,Ink,false,true);T(way.Via.ToString(),386,y+27,133,16,Green);  // ↳ Keine Farbcodierung nötig.
            T(spot,528,y+27,306,17,Ink);  // ↳ Keine zusätzliche Wassergabe oder Tierbuchung.
            Button(847,y+5,292,42,$"Von {way.Source.X} / {way.Source.Z}",()=>{meadowRoutePage=-1;OpenNature(way.Source);},size:16,control:"Samenquelle "+index);  // ↳ Die tatsächliche Wiese aufsuchen.
            Button(1151,y+5,289,42,$"Nach {way.Target.X} / {way.Target.Z}",()=>{meadowRoutePage=-1;OpenNature(way.Target);},size:16,control:"Samenziel "+index);  // ↳ Am Ziel nachsehen, ob gejätet werden muss.
        }  // ↳ Ende der Wege.
        if(last>0){  // ↳ Keine unnötige Seitenleiste für einen kleinen Hof.
            Button(143,601,213,42,"Vorherige Seite",()=>meadowRoutePage--,blocked:meadowRoutePage==0?"Erste Seite.":null,size:16);  // ↳ Die erste Seite nicht unterschreiten.
            T($"{meadowRoutePage+1} / {last+1}",367,622,119,17,Ink,true);  // ↳ Sichtbarer Stand.
            Button(498,601,213,42,"Nächste Seite",()=>meadowRoutePage++,blocked:meadowRoutePage==last?"Letzte Seite.":null,size:16);  // ↳ Die letzte Seite nicht überschreiten.
        }  // ↳ Ende der Seitenwahl.
        ShownJoint=null;  // ↳ Bei einem Standortwechsel keinen alten Plattenwert behalten.
        if(V.At(sampleCell) is {Pavers:true,Owner:0}){  // ↳ Nutzflächen und Dorfplatz behalten ihre bisherige Anzeige.
            ShownJoint=V.FloraAt(sampleCell).Moss;  // ↳ Identischer Bestand für die Standortkarte und das Pflastermaterial.
            Box(140,659,1316,152,new Color("e4eee7"),12);  // ↳ Derselbe Platz wie bei Wiesenpflege.
            T($"Pflaster {sampleCell.X} / {sampleCell.Z}   ·   Fugenmoos {ShownJoint} / 255",157,691,905,19,Ink,false,true);  // ↳ Keine scheinbare Bodenfeuchte unter versiegelten Platten nennen.
            string spread=V.Nature.Spread==0?"Ausbreitung ist ausgeschaltet.":"Ab 16 Punkten kann Moos auf angrenzende Platten übergehen.";  // ↳ Die eigene Einstellung bestimmt die Erklärung.
            Hint(spread+" Regen und Nebel fördern den Bewuchs. Schatten hält Feuchte, Schritte reiben Moos ab.",157,726,870,Ink,17,24);  // ↳ Natürliche Pflege durch die Wahl der Laufwege.
            Button(1060,743,374,47,"Andere Stelle wählen",()=>{meadowRoutePage=-1;climateTab=0;},size:16);  // ↳ Auf benachbarte Meter wechseln.
            return;  // ↳ Auf Stein weder Säge noch Grabegabel anbieten.
        }  // ↳ Ende des Pflasters.
        var ground=V.FloraAt(sampleCell);bool woody=ground.Woody&&V.MeadowAllowed(sampleCell);  // ↳ Erst kräftiges Wildholz entfernen, dann den freiliegenden Boden lockern.
        var check=woody?V.CheckWildWood(sampleCell):V.CheckLoosening(sampleCell);  // ↳ Die Karte bezieht sich auf genau einen Standort.
        Box(140,659,1316,152,new Color("e4eee7"),12);  // ↳ Boden und Wildgehölze teilen sich den Arbeitsbereich.
        string plant=ground.Mature?"Wildbaum":V.WildHedge(sampleCell)?"Hecke":"Wildgehölz";  // ↳ Dieselben Reifegrenzen wie im Landschaftsbild.
        string label=woody?$"{plant} · {Vegetation.BrushHeight(ground.Shrubs):F2} m":"Boden";  // ↳ Bei Gehölzen die tatsächliche Schattenhöhe nennen.
        T($"{label} {sampleCell.X} / {sampleCell.Z}   ·   Verdichtung {ground.Compaction} / 255   ·   Spuren {ground.Tracks} / 255",157,691,940,19,Ink,false,true);  // ↳ Koordinaten und Belastung vor der Bestätigung prüfen.
        Hint(check.Message,157,726,872,check.Ok?Green:Rust,17,24);  // ↳ Bei fehlendem Werkzeug den Kauf und die Abholung erklären.
        Button(1060,681,374,47,woody?"Wildgehölz roden":"Mit Grabegabel lockern",()=>{  // ↳ Wahl nach dem angezeigten Zustand festhalten.
            if(App.Act(woody?V.ClearWildWood(sampleCell):V.LoosenSoil(sampleCell))){meadowRoutePage=-1;App.Open("");}  // ↳ Bei veränderter Lage keinen Ersatzauftrag erteilen.
        },blocked:check.Ok?null:check.Message,size:17,primary:true);  // ↳ Der Fachbefehl prüft den Einsatz nochmals.
        Button(1060,743,374,47,"Andere Stelle wählen",()=>{meadowRoutePage=-1;climateTab=0;},size:16);  // ↳ Zurück zur ursprünglichen Standortkarte.
    }  // ↳ Ende des Samenfensters.
    void RulesPage()  // ↳ Definiert die Aktion RulesPage
    {  // ↳ Beginn von RulesPage
        if(meadowRoutePage>=0){MeadowRoutePage();return;}  // ↳ Die Beobachtungen brauchen keine neue Registerkarte.
        T("Die Einstellungen gelten je Hof. Grafik, Wasser und Nährstoffe bleiben getrennt.",142,186,977,18,Fade);  // ↳ Den Platz rechts für die Beobachtungen freihalten.
        Button(1160,161,291,43,"Samenwege & Boden",()=>meadowRoutePage=0,size:17,control:"Samenwege");  // ↳ Die letzte Nacht aus den Spielregeln öffnen.
        var options=V.Nature;  // ↳ Initialisiert options mit V.Nature
        int dry=V.DryRule,rain=V.WetRule,frost=V.FrostRule;  // ↳ Legt dry, rain, frost vom Typ int an
        // Eine Regel der Wetterketten wird zuerst gesetzt. Lehnt der Kern sie ab, bleibt auch die Vorgabe stehen.
        void Set(HabitatSettings chosen,Func<Result>? weather=null){  // ↳ Definiert die lokale Funktion Set
            if(weather!=null&&!App.Act(weather()))return;  // ↳ Beendet den Aufruf, falls weather!=null&&!App.Act(weather())
            if(chosen!=options)V.SetNature(chosen);  // ↳ Ruft V.SetNature mit chosen auf, falls chosen!=options
            App.RememberGarden();  // ↳ Ruft App.RememberGarden auf
        }  // ↳ Ende von Set
        string[] scale=["Aus","Leicht","Mittel","Stark"];  // ↳ Initialisiert scale mit ["Aus","Leicht","Mittel","Stark"]
        // Sieben Vegetationsregeln und die Regeln der drei Wetterketten in einer Liste. Zehn Zeilen passen nur enger.
        for(int i=0;i<rules.Length+chainRules.Length;i++){  // ↳ Wiederholt den Schritt, solange i<rules.Length+chainRules.Length
            int chain=i-rules.Length;  // ↳ Initialisiert chain mit i-rules.Length
            var key=(NatureRule)Math.Min(i,rules.Length-1);  // ↳ Initialisiert key mit (NatureRule)Math.Min(i,rules.Length-1)
            var row=chain<0?rules[i]:chainRules[chain];  // ↳ Initialisiert row mit je nach chain<0 entweder rules[i] oder chainRules[chain]
            int top=212+51*i,now=chain switch{0=>dry,1=>rain,2=>frost,_=>options[key]};  // ↳ Legt top, now vom Typ int an
            if(i%2==0)Box(134,top,1327,48,new("eaf1eb"),9);  // ↳ Ruft Box auf, falls i%2==0
            T(row.Title,151,top+15,732,19,Ink,false,true);  // ↳ Ruft T auf
            T(row.Detail,151,top+36,779,16,Fade);  // ↳ Ruft T auf
            for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
                int level=k;  // ↳ Initialisiert level mit k
                ChoiceButton(949+123*k,top+4,115,40,scale[k],()=>{  // ↳ Ruft ChoiceButton auf
                    if(chain==0){Set(options,()=>V.SetDryRule(level));return;}  // ↳ Führt den Zweig aus, wenn chain==0
                    if(chain==1){Set(options,()=>V.SetWetRule(level));return;}  // ↳ Führt den Zweig aus, wenn chain==1
                    if(chain==2){Set(options,()=>V.SetFrostRule(level));return;}  // ↳ Führt den Zweig aus, wenn chain==2
                    Set(key switch{  // ↳ Ruft Set auf
                        NatureRule.Fallow=>options with{Fallow=level},NatureRule.Spread=>options with{Spread=level},  // ↳ Für NatureRule.Fallow gilt eine Kopie von options mit angepassten Werten
                        NatureRule.Traffic=>options with{Traffic=level},NatureRule.Climate=>options with{Climate=level},  // ↳ Für NatureRule.Traffic gilt eine Kopie von options mit angepassten Werten
                        NatureRule.Damage=>options with{Damage=level},NatureRule.Storm=>options with{Storm=level},  // ↳ Für NatureRule.Damage gilt eine Kopie von options mit angepassten Werten
                        _=>options with{Infestation=level}  // ↳ Für _ gilt eine Kopie von options mit angepassten Werten
                    });  // ↳ Ende von anonyme Funktion
                },level==now,size:16,control:row.Title+" "+scale[k],advice:row.Detail);  // ↳ Ende von anonyme Funktion
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        T("Änderungen gelten sofort. Narben bleiben dokumentiert. Ausgeschaltete Erntefolgen mindern den Ertrag nicht.",142,729,1302,17,Green);  // ↳ Ruft T auf
        // Jede Vorgabe stellt die sieben Vegetationsregeln und alle drei Wetterketten.
        void Preset(float x,float w,string title,HabitatSettings chosen,int level)=>  // ↳ Definiert die lokale Funktion Preset
            ChoiceButton(x,765,w,49,title,()=>Set(chosen,()=>V.SetChainRules(level,level,level)),options==chosen&&dry==level&&rain==level&&frost==level,size:17);  // ↳ Ruft ChoiceButton auf
        Preset(142,296,"Entspannt   ·   alles aus",HabitatSettings.Relaxed,0);  // ↳ Ruft Preset auf
        Preset(450,268,"Standard   ·   sichtbar",HabitatSettings.Natural,DryLedger.DefaultRule);  // ↳ Ruft Preset auf
        Preset(730,318,"Mit Folgen   ·   alles mittel",HabitatSettings.Active,2);  // ↳ Ruft Preset auf
        Button(1060,765,214,49,"Wirkungskette",()=>OpenChain(),size:17,advice:"Zeigt, wie Trockenheit, Dauerregen und Spätfrost auf Wasser, Ernte, Markt und Kundschaft wirken.");  // ↳ Bietet „Wirkungskette“ als Aktion an
        Button(1286,765,168,49,"Zur Karte",()=>climateTab=0,size:17);  // ↳ Bietet „Zur Karte“ als Aktion an
    }  // ↳ Ende von RulesPage
}  // ↳ Ende von Hud
