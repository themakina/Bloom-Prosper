using static Tal.PlantGuidance;
using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    string plantFigures="";
    // The figures line of the plant page as drawn last, and whether it fits at the smallest size without being cut.
    internal string PlantFigures=>plantFigures;
    internal bool PlantFiguresFit=>Body.GetStringSize(plantFigures,fontSize:13).X<=790;
    void HealthPage(Site? place,Tile? t)
    {
        if(t==null||t.Crop==""||place==null){
            T("Ein bepflanztes Beet wählen",676,207,747,25,Green,false,true);
            Hint("Die hellen Punkte markieren Beete. Klicke auf einen Punkt oder springe direkt zu einer Kultur. Die ersten Messwerte entstehen nach einem Tageswechsel.",676,265,698,Ink,19,27);
            var first=F.Tiles.FirstOrDefault(b=>b.Crop!="");
            Button(675,385,338,46,"Zur ersten Kultur",()=>sampleCell=Valley.CentreOf(V.By(first!.Id)!),
                blocked:first==null?"Säe zuerst eine Kultur aus.":null,primary:true);
            Button(1027,385,374,46,"Zur Standortkarte",()=>climateTab=0);
            return;
        }
        var r=V.History(t);
        var a=V.InspectPlant(t);
        int n=V.Game.HarvestUnits(t),q=V.Game.Grade(t);
        T(Valley.Content.Goods[t.Crop].Name+"   /   "+Valley.Atlas.Profiles[t.Crop].Stage(t),672,194,782,25,Ink,false,true);
        T($"Prognose   ·   {n} Stück   /   {Valley.Content.Quality[q]}   /   {Euro.Show(V.Game.Value(t.Crop,q,n))} zum Tagespreis",672,234,776,18,Green);
        Card(666,265,792,201,Pine,14);
        T("Verlauf   ·   Tagesende",684,289,291,17,Milk,false,true);
        T("Vitalität",964,289,118,16,Mint);
        T("Feuchte",1096,289,127,16,Ice);
        T("Dauerschaden",1240,289,194,16,Coral);
        if(r==null||r.Days.Count==0)T("Noch kein abgeschlossener Wachstumstag.",686,361,745,18,Sub,true);
        else{
            for(int i=0;i<r.Days.Count;i++){
                var row=r.Days[i];int x=694+63*i;
                void Bar(int offset,int amount,Color tint){
                    float h=Math.Clamp(amount,0,100)*.76f;
                    DrawRect(new Rect2(x+offset,401-h,12,h),tint);
                }
                Bar(0,row.Vigor,Mint);Bar(15,row.Water,Ice);Bar(30,row.Damage,Coral);
                T(row.Stress>24?"! "+row.Day:row.Day.ToString(),x-7,428,56,15,Milk,true);
            }
        }
        int thirst=r?.Thirst??0,rot=r?.Rot??0;
        string Figures(bool counted)=>$"Vitalität {r?.Vigor??100}   ·   Stress {r?.Stress??0}   ·   Dauerschaden {r?.Scar??0}   ·   Saatgüte {Valley.Content.Quality[r?.SeedGrade??1]}"+
            (thirst>0?$"   ·   Trockenstress {thirst} {(thirst==1?"Tag":"Tage")}"+(counted?V.CountedNote(t!,thirst):""):"")+
            (rot>0?$"   ·   Fäulnis {rot} {(rot==1?"Nacht":"Nächte")}"+(counted?V.CountedNote(t!,rot):""):"");
        // Own lines count stress days and rot nights by their hardiness. The count stands beside them while the line fits uncut.
        plantFigures=Figures(true);
        if(!PlantFiguresFit)plantFigures=Figures(false);
        T(plantFigures,670,497,790,17,Ink);
        T("Jetzt   ·   "+DamageNames(a.Causes),670,532,786,17,a.Causes==0?Green:Rust);
        T("Dauerhafte Spuren   ·   "+DamageNames(r?.Scars??0),670,563,786,17,Fade);
        Hint(Diagnosis(a.Causes,r),670,603,761,Ink,18,23);
        string risk=V.Nature.Damage>0?$"Ertrag unter Risiko   ·   {r?.Missing??0} Stück weniger durch Umweltfolgen. Mindestens ein Stück bleibt.":
            "Zusätzliche Ernteschäden sind aus. Die bisherigen Anbauregeln gelten weiter.";
        T(risk,671,696,772,17,Green);
        // Im Freiland entscheidet der Boden, ab welcher Nässe sich Wasser an den Wurzeln staut, und die Kultur,
        // ab welcher Nacht sie erfriert. Vom Frost steht nur das Wichtigste in der Zeile.
        if((V.WetRule>0||V.FrostRule>0)&&place.Kind=="bed"){
            int hold=V.DrainageOf(t),nights=V.History(t)?.Frost??0;
            bool soggy=V.WetRule>0&&V.Waterlogged(t),threat=V.FrostThreat(t),covered=V.Fleeced(t.Id);
            string frost=V.FrostRule==0?"":threat?(covered?"erfriert trotz Vlies heute Nacht":"erfriert heute Nacht"):
                nights>0?$"{nights} {(nights==1?"Frostnacht":"Frostnächte")}":covered?"unter Vlies":"";
            string soil=$"Boden {V.BedSoil(t)}{(V.Sunken(t)?" in einer Senke":"")}   ·   {(hold>=3?"keine Staunässe":"Staunässe "+Valley.ToleranceName(hold))}";
            string wet=V.WetRule==0?"":frost!=""?soil+(V.Drained(t.Id)?"   ·   Drainage":"")+(soggy?"   ·   im Wasser":""):
                soil+$"   ·   {(V.Drained(t.Id)?"Drainage liegt":"ohne Drainage")}"+(soggy?"   ·   steht jetzt im Wasser":"");
            T(string.Join("   ·   ",new[]{wet,frost}.Where(x=>x!="")),671,719,772,17,soggy||threat||nights>0?Rust:Fade);
        }
        CareButton("nurse",place.At);
    }

    static readonly (string Title,string Detail)[] rules=[
        ("Verwilderung","Gras, Jungbäume und Gehölze auf eigenem, ungenutztem Land. Eingänge bleiben frei."),
        ("Ausbreitung","Samen und Laub wandern mit der Luft am Ort, Samen leichter an Wasser- und Auslaufrändern."),
        ("Tritt & Radspuren","Leicht erzeugt nur Spuren. Ab Mittel verdichtet sich Boden. Mit Schäden leiden Pflanzen unter Rädern."),
        ("Mikroklima","Verdunstung verbraucht Bodenfeuchte. Anhaltender Stress kann Wachstumstage kosten."),
        ("Pflanzenschäden","Wirkt auf Güte und Ertrag. Stark kann bei Dürre, Pilz oder Sturm Einzelpflanzen töten."),
        ("Sturm","Böen in Kronenhöhe legen Triebe um oder brechen sie. Dauerhafte Folgen erfordern Pflanzenschäden."),
        ("Schädlinge & Pilze","Nässe und Hitze fördern Befall. Pflege entfernt beschädigte Triebe und senkt den Stress.")
    ];
    static readonly (string Title,string Detail)[] chainRules=[
        ("Trockenperioden","Tage ohne Niederschlag senken den Brunnen, belasten Kulturen und verknappen die Ware im Tal."),
        ("Dauerregen","Anhaltender Regen staut Wasser in schweren Böden, lässt Kulturen faulen und verknappt verderbliche Ware."),
        ("Spätfrost","Klare Frühlingsnächte unter null erfrieren junge Kulturen und Apfelblüten und verknappen junge Ware.")
    ];
    void RulesPage()
    {
        T("Je Hof und unabhängig von der Grafik. Die klassischen Wasser-, Nährstoff- und Standortregeln bleiben separat.",142,186,1307,18,Fade);
        var options=V.Nature;
        int dry=V.DryRule,rain=V.WetRule,frost=V.FrostRule;
        // Eine Regel der Wetterketten wird zuerst gesetzt. Lehnt der Kern sie ab, bleibt auch die Vorgabe stehen.
        void Set(HabitatSettings chosen,Func<Result>? weather=null){
            if(weather!=null&&!App.Act(weather()))return;
            if(chosen!=options)V.SetNature(chosen);
            App.RememberGarden();
        }
        string[] scale=["Aus","Leicht","Mittel","Stark"];
        // Sieben Vegetationsregeln und die Regeln der drei Wetterketten in einer Liste. Zehn Zeilen passen nur enger.
        for(int i=0;i<rules.Length+chainRules.Length;i++){
            int chain=i-rules.Length;
            var key=(NatureRule)Math.Min(i,rules.Length-1);
            var row=chain<0?rules[i]:chainRules[chain];
            int top=212+51*i,now=chain switch{0=>dry,1=>rain,2=>frost,_=>options[key]};
            if(i%2==0)Box(134,top,1327,48,new("eaf1eb"),9);
            T(row.Title,151,top+15,732,19,Ink,false,true);
            T(row.Detail,151,top+36,779,16,Fade);
            for(int k=0;k<4;k++){
                int level=k;
                ChoiceButton(949+123*k,top+4,115,40,scale[k],()=>{
                    if(chain==0){Set(options,()=>V.SetDryRule(level));return;}
                    if(chain==1){Set(options,()=>V.SetWetRule(level));return;}
                    if(chain==2){Set(options,()=>V.SetFrostRule(level));return;}
                    Set(key switch{
                        NatureRule.Fallow=>options with{Fallow=level},NatureRule.Spread=>options with{Spread=level},
                        NatureRule.Traffic=>options with{Traffic=level},NatureRule.Climate=>options with{Climate=level},
                        NatureRule.Damage=>options with{Damage=level},NatureRule.Storm=>options with{Storm=level},
                        _=>options with{Infestation=level}
                    });
                },level==now,size:16,control:row.Title+" "+scale[k],advice:row.Detail);
            }
        }
        T("Änderungen gelten sofort. Narben bleiben dokumentiert. Ausgeschaltete Erntefolgen mindern den Ertrag nicht.",142,729,1302,17,Green);
        // Jede Vorgabe stellt die sieben Vegetationsregeln und alle drei Wetterketten.
        void Preset(float x,float w,string title,HabitatSettings chosen,int level)=>
            ChoiceButton(x,765,w,49,title,()=>Set(chosen,()=>V.SetChainRules(level,level,level)),options==chosen&&dry==level&&rain==level&&frost==level,size:17);
        Preset(142,296,"Entspannt   ·   alles aus",HabitatSettings.Relaxed,0);
        Preset(450,268,"Standard   ·   sichtbar",HabitatSettings.Natural,DryLedger.DefaultRule);
        Preset(730,318,"Mit Folgen   ·   alles mittel",HabitatSettings.Active,2);
        Button(1060,765,214,49,"Wirkungskette",()=>OpenChain(),size:17,advice:"Zeigt, wie Trockenheit, Dauerregen und Spätfrost auf Wasser, Ernte, Markt und Kundschaft wirken.");
        Button(1286,765,168,49,"Zur Karte",()=>climateTab=0,size:17);
    }
}
