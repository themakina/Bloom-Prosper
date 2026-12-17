using Bloom;
namespace Tal;

public partial class Hud
{
    static readonly string[] questions=["Bewässerung","Abstand","Standort","Sorte"];
    int studyA,studyB,question;
    Tile[] references=[],variants=[];
    string[] referenceNames=[],variantNames=[],runNames=[];
    FieldTrial[] studies=[];
    int activeStudy;
    bool endStudy,showInputs;
    void OpenStudies(bool start=false){
        OpenReview(4);endStudy=showInputs=false;
        studies=(V.Diary.Trials?.Runs??[]).ToArray();
        runNames=studies.Select(r=>$"#{r.Number}   ·   {Valley.Content.Goods[r.Crop].Name}   ·   "+(r.Running?"läuft":r.Completed?"Ergebnis":"beendet")).ToArray();
        activeStudy=start||studies.Length==0?-1:0;
        var available=V.StudyBeds().ToArray();
        var pairs=available.GroupBy(t=>t.Crop).Where(g=>g.Skip(1).Any()).Select(g=>g.Key).ToHashSet();
        references=available.Where(t=>pairs.Contains(t.Crop)).OrderBy(t=>t.Crop).ThenBy(t=>t.Id).ToArray();
        referenceNames=references.Select(TrialName).ToArray();
        SelectReference(0);
    }
    static string TrialName(Tile t)=>$"{t.Definition.Name}   ·   Beet {t.Id}   ·   {t.X}, {t.Y} m";
    void SelectReference(int i){
        studyA=i;studyB=0;
        variants=references.Where(t=>t.Id!=references[i].Id&&t.Crop==references[i].Crop).ToArray();
        variantNames=variants.Select(TrialName).ToArray();
    }
    // The question "Sorte" starts with two beds that carry different seed, when the farm has such a pair.
    void SelectVarietyPair(){
        if(references.Length==0||V.StudyBlock(references[studyA].Id,variants[studyB].Id,TrialQuestion.Variety)==""||V.VarietyPair() is not {} pair)return;
        int a=Array.FindIndex(references,t=>t.Id==pair.A.Id);
        if(a<0)return;
        SelectReference(a);
        studyB=Math.Max(0,Array.FindIndex(variants,t=>t.Id==pair.B.Id));
    }
    void StudyWindow(){
        Modal(123,51,1354,766,"Hofbuch    /    Tag "+F.Day+"    /    Beobachtungen","Beetvergleich");
        ChoiceButton(568,94,189,45,"Neuer Versuch",()=>OpenStudies(true),activeStudy<0,size:17);
        if(studies.Length>0)Choice("trial.list",773,99,406,runNames,activeStudy,n=>{activeStudy=n;endStudy=showInputs=false;},"Laufende Vergleiche und die letzten 24 abgeschlossenen Versuche.");
        LinkButton(1192,94,159,45,"Hofbuch",()=>OpenReview(0),size:17);
        if(activeStudy<0)NewStudy();else ShowTrial(studies[activeStudy]);
    }
    void NewStudy(){
        T("Welche Änderung möchtest du beobachten?",167,215,754,26,Ink,false,true);
        Choice("trial.topic",966,196,451,questions,question,n=>{question=n;if(n==3)SelectVarietyPair();},"Die Frage legt fest, welche Werte im Ergebnis verglichen werden.");
        Hint(question switch{
            0=>"Wächst auf Beet B mit weniger Gießwasser genauso viel? Halte Pflanzabstand und Standort möglichst gleich. Für Mischwasser aktiviere vorher das Wasserbuch.",
            1=>"Lohnt dichteres Säen? Ändere beim Aussäen die Abstände und vergleiche Erntemenge, Güte und Saatverbrauch.",
            2=>"Wie oft bremst der Standort das Wachstum? Vergleiche z. B. Freiland und Gewächshaus. Beobachte Regen, Wassermangel und Stress.",
            _=>"Bringt die eigene Linie mehr als die Handelssaat? Säe beide am selben Tag mit gleichem Abstand und pflege beide Beete gleich. Verglichen werden Erntemenge, Güte und die Nächte bis zur Reife."
        },168,278,1208,Ink,19,27);
        if(references.Length==0){
            Box(166,362,1255,238,Pine,16);
            T("Zwei passende Beete fehlen",196,417,912,27,Milk,false,true);
            Hint("Säe dieselbe Kultur auf zwei eigenen Beeten aus. Starte die Beobachtung vor der Reife. Bereits beobachtete Pflanzen bleiben in ihrem Versuch.",197,474,850,Sub,18,24);
            Button(197,538,277,43,"Beete anlegen",()=>App.SwitchTool("hoe"),false,true,true);
            Button(490,538,280,43,"Saatgut wählen",()=>App.SwitchTool("sow"),true,true,true);
            if(studies.Length>0)Button(790,538,316,43,"Versuch ansehen",()=>activeStudy=0,false,true,true);
            return;
        }
        var a=references[studyA];var b=variants[studyB];
        void Panel(int x,string label,Tile t,string[] options,int idx,Action<int> change){
            Box(x,346,615,246,new("e4eee8"),15);
            T(label,x+24,381,554,20,Green,false,true);
            Choice("trial."+label[0],x+22,407,568,options,idx,change,"Nur wachsende Beete derselben Kultur.");
            var pattern=Planting.For(t);
            T($"{t.Age} Wachstumstage   ·   {pattern.PitchCm} × {pattern.RowCm} cm   ·   {pattern.Portions} × Saat",x+23,489,563,18,Ink);
            T($"Feuchte {t.Soil.Moisture} %   ·   N {t.Soil.N}   ·   P {t.Soil.P}   ·   K {t.Soil.K}",x+23,533,562,17,Ink);
            // Since lines differ in yield and pace, every comparison names the seed of its beds.
            if(Valley.SeedCrop(t.Crop)){
                var seed=V.StrainOf(t);
                T($"Saat   ·   {V.StrainName(seed)}   ·   {Valley.Standing(seed)}",x+23,570,562,16,question==3?Ink:Fade);
            }
        }
        Panel(166,"A    /    Referenz",a,referenceNames,studyA,SelectReference);
        Panel(807,"B    /    Variante",b,variantNames,studyB,v=>studyB=v);
        string block=V.StudyBlock(a.Id,b.Id,(TrialQuestion)question);
        string mixed=question!=3&&V.LineOf(a)!=V.LineOf(b)?"Die Beete tragen verschiedene Saat. Für diese Frage überlagern die Erbanlagen das Ergebnis. ":"";
        if(block!="")Hint(block,168,641,1203,Rust,18,25);
        else Hint(mixed+"Gezählt wird ab jetzt bis zur jeweils nächsten Ernte. Der Versuch kostet nichts und löst keine Aufträge aus. Mehrere Unterschiede erschweren die Deutung.",168,641,1203,mixed==""?Fade:Rust,18,25);
        Button(166,706,304,51,"Wasserbuch",()=>OpenWater(),size:17);
        Button(987,706,435,51,"Beobachtung starten",()=>{
            if(App.Act(V.BeginTrial(a.Id,b.Id,(TrialQuestion)question),true))OpenStudies();
        },blocked:block==""?null:block,primary:true);
    }
    void CompareInputs(FieldTrial trial){
        string crop=Valley.Content.Goods[trial.Crop].Name;
        T($"{crop}   /   Teilkosten seit Versuchsbeginn",166,193,992,25,Ink,false,true);
        Button(1158,172,265,42,"Zum Ergebnis",()=>showInputs=false,size:17);
        Box(166,231,1256,49,Pine,10);
        T("Je Versuchsbeet",191,255,488,18,Milk);
        T("A   ·   Referenz",715,255,292,18,Ice,true);
        T("B   ·   Variante",1064,255,292,18,Ochre,true);
        var a=trial.A;var b=trial.B;
        void Line(int index,string name,string left,string right){
            int y=305+44*index;
            if(index%2==0)Box(166,y-21,1256,42,new("e4eee8"),7);
            T(name,191,y,569,18,Ink);
            T(left,694,y,334,19,Green,true,true);T(right,1043,y,334,19,Green,true,true);
        }
        static string Price(decimal value)=>Euro.Show(Euro.Round(value));
        static string UnitInputs(TrialRow row)=>row.UnitInputs is {} price?Price(price):"Ernte offen";
        Line(0,"Wasser einschließlich Automatik",Litres(a.Water),Litres(b.Water));
        Line(1,"Zugeordnete Aufbereitung",Price(a.Treatment),Price(b.Treatment));
        Line(2,"Saat zum Nachkaufpreis bei Versuchsbeginn",Price(a.SeedReplacement),Price(b.SeedReplacement));
        Line(3,"Zusammen je geerntetem Stück",UnitInputs(a),UnitInputs(b));
        Line(4,"Geschätzter Erntewert am selben Markttag",Price(trial.ValueA),Price(trial.ValueB));
        var left=trial.ValueA-a.Inputs;var right=trial.ValueB-b.Inputs;
        Line(5,"Erntewert abzüglich beider Teilkosten",Price(left),Price(right));
        string gap=Euro.Show(Euro.Round(right-left),true);
        T($"Unterschied B zu A   ·   {gap} nach Teilkosten",171,588,1223,24,Ink,false,true);
        string basis=a.Untraced+b.Untraced>0?"Alte Wasseranteile ohne bekannte Kosten. ":"";
        Hint(basis+"Die Gebühr wandert anteilig mit dem Wasser. Saat ist ein Vergleichswert, bei Folgeernten entfällt sie. Arbeit, Ausstattung, Analysen und Transport fehlen. Der Verkaufspreis steht erst beim Handel fest.",172,636,1210,Fade,17,25);
        Button(166,721,292,46,"Wasserbilanz",()=>OpenWater(3),
            blocked:(S.Water.Quality!=null)?null:"Aktiviere zuerst die optionale Bilanz im Wasserbuch.");
        Button(473,721,287,46,"Chargenlager",()=>OpenFreight(2));
        Button(1098,721,324,46,"Tagesbuch",()=>OpenReview(0),true);
    }
    void ShowTrial(FieldTrial trial){
        if(showInputs&&trial.Completed){CompareInputs(trial);return;}
        string crop=Valley.Content.Goods[trial.Crop].Name;
        T($"{questions[(int)trial.Question]}    /    {crop}    /    Tag {trial.Day} bis "+(trial.Running?"heute":trial.Closed),166,202,1229,24,Ink,false,true);
        void Plot(int x,string heading,TrialRow r,decimal value){
            var pattern=Planting.For(Valley.Content.Goods[trial.Crop],r.Density);
            var harvest=r.Harvest;
            bool available=V.By(r.Id)!=null;
            Box(x,244,616,334,Pine,16);
            string seed=V.TrialSeed(trial,r);
            T($"{heading}   /   Beet {r.Id}   ·   "+(r.Roof?"unter Glas":"Freiland")+(seed==""?"":"   ·   "+seed),x+22,280,562,21,Milk,false,true);
            T($"Start   ·   Alter {r.Age} Tage   ·   {r.StartMoisture} % feucht   ·   {pattern.PitchCm} × {pattern.RowCm} cm",x+22,320,565,17,Sub);
            T($"{pattern.Portions} × Saat    ·    N {r.N}   P {r.P}   K {r.K}    ·    "+(r.Fed?"gedüngt":"ohne Dünger"),x+22,351,561,17,Sub);
            T($"{Litres(r.Water)} gegossen   ·   davon {Litres(r.Automatic)} automatisch",x+22,388,564,18,Milk);
            T(r.Untraced>0?$"{Litres(r.Untraced)} ohne Herkunft · Salzfracht unvollständig":$"{Fixed(r.Salt,3)} g Salze aus Gießwasser",x+22,417,564,16,Ice);
            T($"{r.Nights} Nächte   ·   {r.RainDays} Regen   ·   {r.DryDays} trocken   ·   {r.StressDays} belastet"+(r.Ripe>0?$"   ·   reif nach {r.Ripe}":""),x+22,447,565,16,Sub);
            T(harvest!=null?$"Ernte {harvest.Units} × {Valley.Content.Quality[harvest.Grade]}"+(trial.Completed?"   ·   "+Euro.Show(value):""):
                trial.Running?"Ernte steht aus":"Ohne Ernte beendet",x+22,488,569,21,Ochre,false,true);
            if(available)Button(x+22,516,245,41,"Zum Beet "+heading,()=>App.Inspect(r.Id,true),false,true,true,17);
            if(harvest!=null)T("Charge "+harvest.Lot+"   ·   Tag "+harvest.Day,x+280,537,312,16,Sub);
        }
        Plot(166,"A",trial.A,trial.ValueA);Plot(807,"B",trial.B,trial.ValueB);
        string message;
        if(trial.Completed){
            var a=trial.A;var b=trial.B;
            int units=b.Harvest!.Units-a.Harvest!.Units;
            string detail=trial.Question switch{
                TrialQuestion.Irrigation=>Fixed(b.Water-a.Water,1)+" l Gießwasser",
                TrialQuestion.Spacing=>(Planting.For(Valley.Content.Goods[trial.Crop],b.Density).Portions-Planting.For(Valley.Content.Goods[trial.Crop],a.Density).Portions)+" Saatportionen",
                TrialQuestion.Variety=>a.Ripe>0&&b.Ripe>0?$"{b.Ripe-a.Ripe} {(Math.Abs(b.Ripe-a.Ripe)==1?"Nacht":"Nächte")} bis zur Reife":"Reife nicht erfasst",
                _=>(b.DryDays-a.DryDays)+" Trockentage"
            };
            message=$"B minus A    ·    {units} Stück    ·    {detail}    ·    {Euro.Show(trial.ValueB-trial.ValueA,true)} geschätzte Wertdifferenz an Tag {trial.Closed}. Beide Werte zum gleichen Dorfpreis, vor Kosten und ohne Verkauf.";
        }else message=trial.Running?"Beide Flächen wie gewünscht pflegen und ernten. Der Vergleich aktualisiert sich während der Arbeit. Du kannst jederzeit pausieren oder eine andere Tätigkeit wählen.":"Beobachtung ohne vollständiges Erntepaar beendet. Teilergebnisse bleiben zur Einsicht erhalten.";
        Hint(message,168,621,1217,Ink,18,25);
        T(trial.SameStart?"Ein einzelner Versuch belegt noch keine Ursache. Wetter und Pflege können sich unterscheiden.":
            !trial.SameSeed&&trial.Question!=TrialQuestion.Variety?"Die Beete tragen verschiedene Saat. Ihre Erbanlagen können das Ergebnis dieser Frage überlagern.":
            "Abweichende Ausgangsbedingungen. Prüfe Alter, Boden und Abstand vor der Auswertung.",168,680,1212,16,Fade);
        // A variety trial leads on to the book of its line, every other question to the water it measured.
        if(trial.Question==TrialQuestion.Variety)Button(166,720,253,47,"Zuchtbuch",()=>OpenSeedBank(trial.Crop,trial.B.Line!=0?trial.B.Line:trial.A.Line,tab:2),
            control:"Zuchtbuch",advice:"Öffnet die Zuchthistorie der geprüften Linie. Dort steht das Ergebnis des Versuchs.");
        else Button(166,720,253,47,"Wasserbuch",()=>OpenWater());
        Button(433,720,267,47,"Chargenlager",()=>OpenFreight(2));
        if(trial.Completed)Button(977,720,446,47,"Kosten vergleichen",()=>showInputs=true,true);
        if(trial.Running)Button(716,720,240,47,"Beide auf Karte",()=>CompareOnMap(trial),
            blocked:(V.By(trial.A.Id)!=null&&V.By(trial.B.Id)!=null)?null:"Mindestens eines der beiden Beete existiert nicht mehr.",primary:true,size:17);
        if(trial.Running)RiskButton(977,720,446,47,endStudy?"Ja, Vergleich beenden":"Beobachtung beenden",()=>{
            if(!endStudy){endStudy=true;return;}
            if(App.Act(V.EndTrial(trial.Number)))OpenStudies();
        },endStudy);
    }
}
