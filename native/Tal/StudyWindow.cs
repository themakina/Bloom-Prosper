using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    static readonly string[] questions=["Bewässerung","Abstand","Standort","Sorte"];  // ↳ Initialisiert questions mit ["Bewässerung","Abstand","Standort"…
    int studyA,studyB,question;  // ↳ Legt studyA, studyB, question vom Typ int an
    Tile[] references=[],variants=[];  // ↳ Legt references, variants vom Typ Tile[] an
    string[] referenceNames=[],variantNames=[],runNames=[];  // ↳ Legt referenceNames, variantNames, runNames vom Typ string[] an
    FieldTrial[] studies=[];  // ↳ Initialisiert studies mit []
    int activeStudy;  // ↳ Legt activeStudy vom Typ int an
    bool endStudy,showInputs;  // ↳ Legt endStudy, showInputs vom Typ bool an
    internal void OpenStudies(bool start=false){  // ↳ Auch der neue Schaugarten öffnet denselben Beetvergleich im Hofbuch.
        OpenReview(4);endStudy=showInputs=false;  // ↳ Ruft OpenReview mit 4 auf
        studies=(V.Diary.Trials?.Runs??[]).ToArray();  // ↳ Setzt studies auf ein Array aus (V.Diary.Trials?.Runs??[])
        runNames=studies.Select(r=>$"#{r.Number}   ·   {Valley.Content.Goods[r.Crop].Name}   ·   "+(r.Running?"läuft":r.Completed?"Ergebnis":"beendet")).ToArray();  // ↳ Setzt runNames auf ein Array aus studies.Select(r=>$"#{r.Number} · {Valley…
        activeStudy=start||studies.Length==0?-1:0;  // ↳ Setzt activeStudy auf je nach start||studies.Length==0 entweder -1 oder 0
        var available=V.StudyBeds().ToArray();  // ↳ Initialisiert available mit ein Array aus V.StudyBeds()
        var pairs=available.GroupBy(t=>t.Crop).Where(g=>g.Skip(1).Any()).Select(g=>g.Key).ToHashSet();  // ↳ Initialisiert pairs mit available.GroupBy(t=>t.Crop).Where(g=>g…
        references=available.Where(t=>pairs.Contains(t.Crop)).OrderBy(t=>t.Crop).ThenBy(t=>t.Id).ToArray();  // ↳ Setzt references auf ein Array aus available.Where(t=>pairs.Contains(t.Crop))…
        referenceNames=references.Select(TrialName).ToArray();  // ↳ Setzt referenceNames auf ein Array aus references.Select(TrialName)
        SelectReference(0);  // ↳ Ruft SelectReference mit 0 auf
    }  // ↳ Ende von OpenStudies
    static string TrialSpacing(Planting layout,int spots)=>spots>0?(spots==1?"1 Pflanzpunkt":$"{spots} Pflanzpunkte"):  // ↳ Frei gewählte Orte haben keinen gemeinsamen Reihenabstand.
        $"{layout.PitchCm} × {layout.RowCm} cm";  // ↳ Die bisherigen Abstandswerte gelten für Reihen.
    static string TrialName(Tile t)=>$"{t.Definition.Name}   ·   Beet {t.Id}   ·   {t.X}, {t.Y} m";  // ↳ TrialName liefert $"{t.Definition.Name} · Beet {t.Id} · {t…
    void SelectReference(int i){  // ↳ Definiert die Aktion SelectReference
        studyA=i;studyB=0;  // ↳ Setzt studyA auf i
        variants=references.Where(t=>t.Id!=references[i].Id&&t.Crop==references[i].Crop).ToArray();  // ↳ Setzt variants auf ein Array aus references.Where(t=>t.Id!=references[i]…
        variantNames=variants.Select(TrialName).ToArray();  // ↳ Setzt variantNames auf ein Array aus variants.Select(TrialName)
    }  // ↳ Ende von SelectReference
    // The question "Sorte" starts with two beds that carry different seed, when the farm has such a pair.
    void SelectVarietyPair(){  // ↳ Definiert die Aktion SelectVarietyPair
        if(references.Length==0||V.StudyBlock(references[studyA].Id,variants[studyB].Id,TrialQuestion.Variety)==""||V.VarietyPair() is not {} pair)return;  // ↳ Beendet den Aufruf, falls references.Length==0||V.StudyBlock…
        int a=Array.FindIndex(references,t=>t.Id==pair.A.Id);  // ↳ Initialisiert a mit Array.FindIndex(references,t=>t.Id==pair.A…
        if(a<0)return;  // ↳ Beendet den Aufruf, falls a<0
        SelectReference(a);  // ↳ Ruft SelectReference mit a auf
        studyB=Math.Max(0,Array.FindIndex(variants,t=>t.Id==pair.B.Id));  // ↳ Setzt studyB auf den größeren Wert aus (0,Array.FindIndex(variants,t=>t.Id==pair…
    }  // ↳ Ende von SelectVarietyPair
    void StudyWindow(){  // ↳ Definiert die Aktion StudyWindow
        Modal(123,51,1354,766,"Hofbuch    /    Tag "+F.Day+"    /    Beobachtungen","Beetvergleich");  // ↳ Ruft Modal auf
        ChoiceButton(568,94,189,45,"Neuer Versuch",()=>OpenStudies(true),activeStudy<0,size:17);  // ↳ Ruft ChoiceButton auf
        if(studies.Length>0)Choice("trial.list",773,99,406,runNames,activeStudy,n=>{activeStudy=n;endStudy=showInputs=false;},"Laufende Vergleiche und die letzten 24 abgeschlossenen Versuche.");  // ↳ Ruft Choice auf, falls studies.Length>0
        LinkButton(1192,94,159,45,"Hofbuch",()=>OpenReview(0),size:17);  // ↳ Ruft LinkButton auf
        if(activeStudy<0)NewStudy();else ShowTrial(studies[activeStudy]);  // ↳ Ruft NewStudy auf, falls activeStudy<0
    }  // ↳ Ende von StudyWindow
    void NewStudy(){  // ↳ Definiert die Aktion NewStudy
        Button(486,706,480,51,"Erbsen im Schaugarten",()=>App.PreviewGarden(true),size:17,control:"Erbsen im Schaugarten",  // ↳ Die Option bleibt auch ohne zwei geeignete Beete erreichbar.
            advice:"Öffnet nur die Vorschau. Erst ein freier Spielstand startet den Vergleich, dein Hof bleibt getrennt.");  // ↳ Keine automatische Aussaat auf der eigenen Fläche.
        T("Welche Änderung möchtest du beobachten?",167,215,754,26,Ink,false,true);  // ↳ Zeichnet den Text „Welche Änderung möchtest du beobachten?“
        Choice("trial.topic",966,196,451,questions,question,n=>{question=n;if(n==3)SelectVarietyPair();},"Die Frage legt fest, welche Werte im Ergebnis verglichen werden.");  // ↳ Ruft Choice auf
        Hint(question switch{  // ↳ Ruft Hint auf
            0=>"Wächst auf Beet B mit weniger Gießwasser genauso viel? Halte Pflanzabstand und Standort möglichst gleich. Für Mischwasser aktiviere vorher das Wasserbuch.",  // ↳ Für 0 gilt "Wächst auf Beet B mit weniger Gießwasser…
            1=>"Lohnt dichteres Säen? Ändere beim Aussäen die Abstände und vergleiche Erntemenge, Güte und Saatverbrauch.",  // ↳ Für 1 gilt "Lohnt dichteres Säen? Ändere beim Aussäen…
            2=>"Wie oft bremst der Standort das Wachstum? Vergleiche z. B. Freiland und Gewächshaus. Beobachte Regen, Wassermangel und Stress.",  // ↳ Für 2 gilt "Wie oft bremst der Standort das Wachstum?…
            _=>"Bringt die eigene Linie mehr als die Handelssaat? Säe beide am selben Tag mit gleichem Abstand und pflege beide Beete gleich. Verglichen werden Erntemenge, Güte und die Nächte bis zur Reife."  // ↳ Für _ gilt "Bringt die eigene Linie mehr als die…
        },168,278,1208,Ink,19,27);  // ↳ Ende von NewStudy
        if(references.Length==0){  // ↳ Führt den Zweig aus, wenn references.Length==0
            Box(166,362,1255,238,Pine,16);  // ↳ Ruft Box auf
            T("Zwei passende Beete fehlen",196,417,912,27,Milk,false,true);  // ↳ Zeichnet den Text „Zwei passende Beete fehlen“
            Hint("Säe dieselbe Kultur auf zwei eigenen Beeten aus. Starte die Beobachtung vor der Reife. Bereits beobachtete Pflanzen bleiben in ihrem Versuch.",197,474,850,Sub,18,24);  // ↳ Ruft Hint auf
            Button(197,538,277,43,"Beete anlegen",()=>App.SwitchTool("hoe"),false,true,true);  // ↳ Bietet „Beete anlegen“ als Aktion an
            Button(490,538,280,43,"Saatgut wählen",()=>App.SwitchTool("sow"),true,true,true);  // ↳ Bietet „Saatgut wählen“ als Aktion an
            if(studies.Length>0)Button(790,538,316,43,"Versuch ansehen",()=>activeStudy=0,false,true,true);  // ↳ Bietet „Versuch ansehen“ als Aktion an, falls studies.Length>0
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung references.Length==0
        var a=references[studyA];var b=variants[studyB];  // ↳ Initialisiert a mit references[studyA]
        void Panel(int x,string label,Tile t,string[] options,int idx,Action<int> change){  // ↳ Definiert die lokale Funktion Panel
            Box(x,346,615,246,new("e4eee8"),15);  // ↳ Ruft Box auf
            T(label,x+24,381,554,20,Green,false,true);  // ↳ Ruft T auf
            Choice("trial."+label[0],x+22,407,568,options,idx,change,"Nur wachsende Beete derselben Kultur.");  // ↳ Ruft Choice auf
            var pattern=Planting.For(t);  // ↳ Initialisiert pattern mit Planting.For(t)
            T($"{t.Age} Wachstumstage  ·  {TrialSpacing(pattern,t.SpotCount)}  ·  {pattern.Portions} × Saat",x+23,489,563,18,Ink);  // ↳ Zeigt vor dem Start nur die wirklich belegten Plätze und verbrauchten Portionen.
            T($"Feuchte {t.Soil.Moisture} %   ·   N {t.Soil.N}   ·   P {t.Soil.P}   ·   K {t.Soil.K}",x+23,533,562,17,Ink);  // ↳ Ruft T auf
            // Since lines differ in yield and pace, every comparison names the seed of its beds.
            if(Valley.LineCrop(t.Crop)){  // ↳ Nennt die Saat auch bei Kulturen, deren Beete eine Handelssorte tragen können (BP-036.04).
                var seed=V.StrainOf(t);  // ↳ Initialisiert seed mit V.StrainOf(t)
                T($"Saat   ·   {V.StrainName(seed)}   ·   {Valley.Standing(seed)}",x+23,570,562,16,question==3?Ink:Fade);  // ↳ Ruft T auf
            }  // ↳ Ende von Bedingung Valley.LineCrop(t.Crop)
        }  // ↳ Ende von Panel
        Panel(166,"A    /    Referenz",a,referenceNames,studyA,SelectReference);  // ↳ Ruft Panel auf
        Panel(807,"B    /    Variante",b,variantNames,studyB,v=>studyB=v);  // ↳ Ruft Panel auf
        string block=V.StudyBlock(a.Id,b.Id,(TrialQuestion)question);  // ↳ Initialisiert block mit V.StudyBlock(a.Id,b.Id,(TrialQuestion…
        string mixed=question!=3&&V.LineOf(a)!=V.LineOf(b)?"Die Beete tragen verschiedene Saat. Für diese Frage überlagern die Erbanlagen das Ergebnis. ":"";  // ↳ Initialisiert mixed mit je nach question!=3&&V.LineOf(a)!… entweder "Die Beete tragen… oder ""
        if(block!="")Hint(block,168,641,1203,Rust,18,25);  // ↳ Ruft Hint auf, falls block!=""
        else Hint(mixed+"Gezählt wird ab jetzt bis zur jeweils nächsten Ernte. Der Versuch kostet nichts und löst keine Aufträge aus. Mehrere Unterschiede erschweren die Deutung.",168,641,1203,mixed==""?Fade:Rust,18,25);  // ↳ Führt den Alternativzweig aus
        Button(166,706,304,51,"Wasserbuch",()=>OpenWater(),size:17);  // ↳ Bietet „Wasserbuch“ als Aktion an
        Button(987,706,435,51,"Beobachtung starten",()=>{  // ↳ Bietet „Beobachtung starten“ als Aktion an
            if(App.Act(V.BeginTrial(a.Id,b.Id,(TrialQuestion)question),true))OpenStudies();  // ↳ Ruft OpenStudies auf, falls App.Act(V.BeginTrial(a.Id,b.Id,…
        },blocked:block==""?null:block,primary:true);  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von NewStudy
    void CompareInputs(FieldTrial trial){  // ↳ Definiert die Aktion CompareInputs
        string crop=Valley.Content.Goods[trial.Crop].Name;  // ↳ Initialisiert crop mit Valley.Content.Goods[trial.Crop].Name
        T($"{crop}   /   Teilkosten seit Versuchsbeginn",166,193,992,25,Ink,false,true);  // ↳ Ruft T auf
        Button(1158,172,265,42,"Zum Ergebnis",()=>showInputs=false,size:17);  // ↳ Bietet „Zum Ergebnis“ als Aktion an
        Box(166,231,1256,49,Pine,10);  // ↳ Ruft Box auf
        T("Je Versuchsbeet",191,255,488,18,Milk);  // ↳ Zeichnet den Text „Je Versuchsbeet“
        T("A   ·   Referenz",715,255,292,18,Ice,true);  // ↳ Zeichnet den Text „A  ·  Referenz“
        T("B   ·   Variante",1064,255,292,18,Ochre,true);  // ↳ Zeichnet den Text „B  ·  Variante“
        var a=trial.A;var b=trial.B;  // ↳ Initialisiert a mit trial.A
        void Line(int index,string name,string left,string right){  // ↳ Definiert die lokale Funktion Line
            int y=305+44*index;  // ↳ Initialisiert y mit 305+44*index
            if(index%2==0)Box(166,y-21,1256,42,new("e4eee8"),7);  // ↳ Ruft Box auf, falls index%2==0
            T(name,191,y,569,18,Ink);  // ↳ Ruft T auf
            T(left,694,y,334,19,Green,true,true);T(right,1043,y,334,19,Green,true,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Line
        static string Price(decimal value)=>Euro.Show(Euro.Round(value));  // ↳ Definiert die lokale Funktion Price
        static string UnitInputs(TrialRow row)=>row.UnitInputs is {} price?Price(price):"Ernte offen";  // ↳ Definiert die lokale Funktion UnitInputs
        Line(0,"Wasser einschließlich Automatik",Litres(a.Water),Litres(b.Water));  // ↳ Ruft Line auf
        Line(1,"Zugeordnete Aufbereitung",Price(a.Treatment),Price(b.Treatment));  // ↳ Ruft Line auf
        Line(2,"Saat zum Nachkaufpreis bei Versuchsbeginn",Price(a.SeedReplacement),Price(b.SeedReplacement));  // ↳ Ruft Line auf
        Line(3,"Zusammen je geerntetem Stück",UnitInputs(a),UnitInputs(b));  // ↳ Ruft Line auf
        Line(4,"Geschätzter Erntewert am selben Markttag",Price(trial.ValueA),Price(trial.ValueB));  // ↳ Ruft Line auf
        var left=trial.ValueA-a.Inputs;var right=trial.ValueB-b.Inputs;  // ↳ Initialisiert left mit trial.ValueA-a.Inputs
        Line(5,"Erntewert abzüglich beider Teilkosten",Price(left),Price(right));  // ↳ Ruft Line auf
        string gap=Euro.Show(Euro.Round(right-left),true);  // ↳ Initialisiert gap mit Euro.Show(Euro.Round(right-left),true)
        T($"Unterschied B zu A   ·   {gap} nach Teilkosten",171,588,1223,24,Ink,false,true);  // ↳ Ruft T auf
        string basis=a.Untraced+b.Untraced>0?"Alte Wasseranteile ohne bekannte Kosten. ":"";  // ↳ Initialisiert basis mit je nach a.Untraced+b.Untraced>0 entweder "Alte Wasserantei… oder ""
        Hint(basis+"Die Gebühr wandert anteilig mit dem Wasser. Saat ist ein Vergleichswert, bei Folgeernten entfällt sie. Arbeit, Ausstattung, Analysen und Transport fehlen. Der Verkaufspreis steht erst beim Handel fest.",172,636,1210,Fade,17,25);  // ↳ Ruft Hint auf
        Button(166,721,292,46,"Wasserbilanz",()=>OpenWater(3),  // ↳ Bietet „Wasserbilanz“ als Aktion an
            blocked:(S.Water.Quality!=null)?null:"Aktiviere zuerst die optionale Bilanz im Wasserbuch.");  // ↳ Übergibt (S.Water.Quality!=null)?null:"Aktiviere…
        Button(473,721,287,46,"Chargenlager",()=>OpenFreight(2));  // ↳ Bietet „Chargenlager“ als Aktion an
        Button(1098,721,324,46,"Tagesbuch",()=>OpenReview(0),true);  // ↳ Bietet „Tagesbuch“ als Aktion an
    }  // ↳ Ende von CompareInputs
    void ShowTrial(FieldTrial trial){  // ↳ Definiert die Aktion ShowTrial
        if(showInputs&&trial.Completed){CompareInputs(trial);return;}  // ↳ Führt den Zweig aus, wenn showInputs&&trial.Completed
        string crop=Valley.Content.Goods[trial.Crop].Name;  // ↳ Initialisiert crop mit Valley.Content.Goods[trial.Crop].Name
        T($"{questions[(int)trial.Question]}    /    {crop}    /    Tag {trial.Day} bis "+(trial.Running?"heute":trial.Closed),166,202,1229,24,Ink,false,true);  // ↳ Ruft T auf
        void Plot(int x,string heading,TrialRow r,decimal value){  // ↳ Definiert die lokale Funktion Plot
            var pattern=r.Layout(trial.Crop);  // ↳ Auch abgeschlossene Versuche zeigen die damalige Belegung des Felds.
            var harvest=r.Harvest;  // ↳ Initialisiert harvest mit r.Harvest
            bool available=V.By(r.Id)!=null;  // ↳ Initialisiert available mit V.By(r.Id)!=null
            Box(x,244,616,334,Pine,16);  // ↳ Ruft Box auf
            string seed=V.TrialSeed(trial,r);  // ↳ Initialisiert seed mit V.TrialSeed(trial,r)
            T($"{heading}   /   Beet {r.Id}   ·   "+(r.Roof?"unter Glas":"Freiland")+(seed==""?"":"   ·   "+seed),x+22,280,562,21,Milk,false,true);  // ↳ Ruft T auf
            T($"{r.SquareMetres:0.##} m²  ·  Start {r.Age} Tage  ·  {r.StartMoisture} % feucht  ·  {TrialSpacing(pattern,r.SpotCount)}",x+22,320,565,16,Sub);  // ↳ Nennt bei abweichenden Beetgrößen beide beobachteten Flächen.
            string age=r.SeedWear switch{1=>" · Keimkraft reduziert",2=>" · Keimkraft schwach",_=>""};  // ↳ Für beide Vergleichsbeete nur den Lagerverlust zum Zeitpunkt der Aussaat melden.
            T($"{pattern.Portions} × Saat · N {r.N} P {r.P} K {r.K} · "+(r.Fed?"gedüngt":"ohne Dünger")+age,x+22,351,561,17,Sub);  // ↳ Frühere Versuche ohne Altersangabe behalten die bekannten Startdaten.
            T($"{Litres(r.Water)} gegossen   ·   davon {Litres(r.Automatic)} automatisch",x+22,388,564,18,Milk);  // ↳ Ruft T auf
            T(r.Untraced>0?$"{Litres(r.Untraced)} ohne Herkunft · Salzfracht unvollständig":$"{Fixed(r.Salt,3)} g Salze aus Gießwasser",x+22,417,564,16,Ice);  // ↳ Ruft T auf
            T($"{r.Nights} Nächte   ·   {r.RainDays} Regen   ·   {r.DryDays} trocken   ·   {r.StressDays} belastet"+(r.Ripe>0?$"   ·   reif nach {r.Ripe}":""),x+22,447,565,16,Sub);  // ↳ Ruft T auf
            T(harvest!=null?$"Ernte {harvest.Units} × {Valley.Content.Quality[harvest.Grade]}"+(trial.Completed?"   ·   "+Euro.Show(value):""):  // ↳ Ruft T auf
                trial.Running?"Ernte steht aus":"Ohne Ernte beendet",x+22,488,569,21,Ochre,false,true);  // ↳ Ergänzt die Argumente von T
            if(available)Button(x+22,516,245,41,"Zum Beet "+heading,()=>App.Inspect(r.Id,true),false,true,true,17);  // ↳ Ruft Button auf, falls available
            if(harvest!=null)T("Charge "+harvest.Lot+"   ·   Tag "+harvest.Day,x+280,537,312,16,Sub);  // ↳ Ruft T auf, falls harvest!=null
        }  // ↳ Ende von Plot
        Plot(166,"A",trial.A,trial.ValueA);Plot(807,"B",trial.B,trial.ValueB);  // ↳ Ruft Plot auf
        string message;  // ↳ Legt message vom Typ string an
        if(trial.Completed){  // ↳ Führt den Zweig aus, wenn trial.Completed
            var a=trial.A;var b=trial.B;  // ↳ Initialisiert a mit trial.A
            int units=b.Harvest!.Units-a.Harvest!.Units;  // ↳ Initialisiert units mit b.Harvest!.Units-a.Harvest!.Units
            string detail=trial.Question switch{  // ↳ Initialisiert detail mit den passenden Fall für trial.Question
                TrialQuestion.Irrigation=>Fixed(b.Water-a.Water,1)+" l Gießwasser",  // ↳ Für TrialQuestion.Irrigation gilt Fixed(b.Water-a.Water,1)+" l Gießwasser"
                TrialQuestion.Spacing=>(b.Layout(trial.Crop).Portions-a.Layout(trial.Crop).Portions)+" × Saat",  // ↳ Vergleicht die wirklich benötigten Portionen beider Flächen.
                TrialQuestion.Variety=>a.Ripe>0&&b.Ripe>0?$"{b.Ripe-a.Ripe} {(Math.Abs(b.Ripe-a.Ripe)==1?"Nacht":"Nächte")} bis zur Reife":"Reife nicht erfasst",  // ↳ Für TrialQuestion.Variety gilt je nach a.Ripe>0&&b.Ripe>0 entweder $"{b.Ripe-a.Ripe}… oder "Reife nicht…
                _=>(b.DryDays-a.DryDays)+" Trockentage"  // ↳ Für _ gilt (b.DryDays-a.DryDays)+" Trockentage"
            };  // ↳ Ende von Bedingung trial.Completed
            message=$"B minus A    ·    {units} Stück    ·    {detail}    ·    {Euro.Show(trial.ValueB-trial.ValueA,true)} geschätzte Wertdifferenz an Tag {trial.Closed}. Beide Werte zum gleichen Dorfpreis, vor Kosten und ohne Verkauf.";  // ↳ Setzt message auf $"B minus A · {units} Stück · {detail} ·…
        }else message=trial.Running?"Beide Flächen wie gewünscht pflegen und ernten. Der Vergleich aktualisiert sich während der Arbeit. Du kannst jederzeit pausieren oder eine andere Tätigkeit wählen.":"Beobachtung ohne vollständiges Erntepaar beendet. Teilergebnisse bleiben zur Einsicht erhalten.";  // ↳ Ende von Bedingung trial.Completed
        if(trial.Crop=="pea"&&trial.Running){  // ↳ Die Beobachtung darf auch bei späterer eigener Pflege keine Wirkung zusichern.
            if(trial.Question==TrialQuestion.Variety)message="Pflege A und B gleich und ernte beide bei Reife. Prüfe danach im Hofbuch unter „Beetvergleich“, ob du die eigene Linie erneut säen möchtest.";  // ↳ Verbindet die Beobachtung mit der nächsten Saatwahl.
            if(trial.Question==TrialQuestion.Irrigation&&trial.SameSeed)message="Vergleiche Gießmenge und Salzfracht. Prüfe nach beiden Ernten unter „Kosten vergleichen“, ob sich die Aufbereitung lohnt. Sie garantiert keine bessere Güte.";  // ↳ Die Erbse hat keine eigene Schwelle für Salzschäden.
        }  // ↳ Andere Fragestellungen behalten ihre bisherigen Erläuterungen.
        Hint(message,168,615,1217,Ink,17,22);  // ↳ Trennt den Vergleich von den Hinweisen auf unterschiedliche Bedingungen.
        bool differentCare=trial.A.Water!=trial.B.Water||trial.A.Fed!=trial.B.Fed;  // ↳ Vergleicht ausschließlich die tatsächlich erfassten Gaben.
        string limits=trial.A.SquareMetres!=trial.B.SquareMetres?"Unterschiedliche Flächen. Vergleiche auch die Größe der Beete.":  // ↳ Ganze Erntemengen sind bei anderer Fläche nicht unmittelbar vergleichbar.
            trial.A.RainDays!=trial.B.RainDays?"Unterschiedlich viele Regentage. Prüfe auch die Beobachtungsdauer.":  // ↳ Abweichende Erntetage können die Wetterzählung beeinflussen.
            differentCare?"Unterschiedliche Gießmengen oder Düngung. Prüfe die Pflege beider Beete.":  // ↳ Benennt gemessene Unterschiede ohne eine Ursache zuzuschreiben.
            trial.A.SpotCount>0||trial.B.SpotCount>0?"Punktsaat im Vergleich. Beachte Pflanzenzahl, tatsächliche Abstände und Beetfläche bei der Auswertung.":  // ↳ Behält die Grenzen der frei gesetzten Punkte bei.
            trial.SameStart?"Wetter und Pflege können sich unterscheiden.":  // ↳ Gleiche Startwerte bedeuten keinen identischen Verlauf.
            !trial.SameSeed&&trial.Question!=TrialQuestion.Variety?"Die Beete tragen verschiedene Saat. Ihre Erbanlagen können das Ergebnis dieser Frage überlagern.":  // ↳ Verknüpft die Teilausdrücke mit &&
            "Abweichende Ausgangsbedingungen. Prüfe Alter, Boden und Abstand.";  // ↳ Verweist bei ungleichen Ausgangswerten auf die Messkarten.
        Hint("Ein einzelner Versuch belegt keine Ursache. "+limits,168,675,1212,Fade,16,19);  // ↳ Gilt ebenso für eine einzelne bessere Ernte und für vergleichbare Ergebnisse.
        // A variety trial leads on to the book of its line, every other question to the water it measured.
        if(trial.Question==TrialQuestion.Variety)Button(166,720,253,47,"Zuchtbuch",()=>OpenSeedBank(trial.Crop,trial.B.Line!=0?trial.B.Line:trial.A.Line,tab:2),  // ↳ Bietet „Zuchtbuch“ als Aktion an, falls trial.Question==TrialQuestion.Variety
            control:"Zuchtbuch",advice:"Öffnet die Zuchthistorie der geprüften Linie. Dort steht das Ergebnis des Versuchs.");  // ↳ Übergibt "Zuchtbuch"
        else Button(166,720,253,47,"Wasserbuch",()=>OpenWater());  // ↳ Führt den Alternativzweig aus
        Button(433,720,267,47,"Chargenlager",()=>OpenFreight(2));  // ↳ Bietet „Chargenlager“ als Aktion an
        if(trial.Completed)Button(977,720,446,47,"Kosten vergleichen",()=>showInputs=true,true);  // ↳ Bietet „Kosten vergleichen“ als Aktion an, falls trial.Completed
        if(trial.Running)Button(716,720,240,47,"Beide auf Karte",()=>CompareOnMap(trial),  // ↳ Bietet „Beide auf Karte“ als Aktion an, falls trial.Running
            blocked:(V.By(trial.A.Id)!=null&&V.By(trial.B.Id)!=null)?null:"Mindestens eines der beiden Beete existiert nicht mehr.",primary:true,size:17);  // ↳ Übergibt (V.By(trial.A.Id)!=null&&V.By(trial.B.Id)!…
        if(trial.Running)RiskButton(977,720,446,47,endStudy?"Ja, Vergleich beenden":"Beobachtung beenden",()=>{  // ↳ Ruft RiskButton auf, falls trial.Running
            if(!endStudy){endStudy=true;return;}  // ↳ Führt den Zweig aus, wenn !endStudy
            if(App.Act(V.EndTrial(trial.Number)))OpenStudies();  // ↳ Ruft OpenStudies auf, falls App.Act(V.EndTrial(trial.Number))
        },endStudy);  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von ShowTrial
}  // ↳ Ende von Hud
