using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    static readonly (Injury Cause,string Name,string Aid)[] symptoms=[
        (Injury.Drought,"Trockenstress","Mit der Kanne bis zum Mindestwert gießen. Eine trockene Pflanze wächst heute nicht."),
        (Injury.Frost,"Kälte","Wärmeliebende Arten später oder unter Glas säen."),
        (Injury.Heat,"Hitze","Mehr Schatten für kühle Kulturen wählen und den Wasservorrat sichern."),
        (Injury.Salt,"Erhöhte Salzfracht","Im Wasserbuch die Wurzelzone prüfen und mineralarmes Wasser mischen."),
        (Injury.Insects,"Fraßspuren","Schädlinge ablesen und Unkraut entfernen."),
        (Injury.Mildew,"Pilzbefall","Befallene Blätter entfernen und beim nächsten Mal luftiger pflanzen."),
        (Injury.WetRoots,"Staunässe","Bei voller Reserve nicht nachgießen. Für die nächste Aussaat durchlässigeren Boden wählen."),
        (Injury.Storm,"Sturmbelastung","Empfindliche Pflanzen im Windschatten anbauen."),
        (Injury.Wheel,"Radspur","Die Schubkarre über einen befestigten Weg führen."),
        (Injury.Nutrition,"Nährstoffmangel","Kompost geben und eine Anbaupause einplanen."),
        (Injury.Mineral,"Mineralreiches Wasser","Regenwasser beimischen und die letzte Wassergabe vergleichen."),
        (Injury.Shade,"Lichtmangel","Einen sonnigeren Platz oder eine schattentolerante Sorte wählen."),
        (Injury.Wind,"Starker Wind","Hohe Triebe im Schutz eines Zauns oder einer Hecke anbauen."),
        (Injury.Crowding,"Konkurrenz","Jäten und mehr Abstand einplanen."),
        (Injury.Old,"Überalterung","Reife Ernte einbringen oder Saatgut gewinnen.")
    ];
    static string DamageNames(Injury flags)=>flags==0?"keine":
        string.Join(" · ",symptoms.Where(x=>flags.HasFlag(x.Cause)).Select(x=>x.Name));
    static string Diagnosis(Injury causes,PlantHistory? r)
    {
        var x=symptoms.FirstOrDefault(z=>causes.HasFlag(z.Cause));
        if(causes!=0)return x.Name+". "+x.Aid;
        if(r is {Scar:>0})return "Der aktuelle Standort ist verträglich. Alte Schäden bleiben an den betroffenen Pflanzenteilen sichtbar. Neue Blätter können sich gesund entwickeln.";
        if(r is {Stress:>0})return "Heute keine neue Belastung. Der Bestand erholt sich bei anhaltend guter Versorgung.";
        return "Keine akute Belastung. Die Werte sind Modellschätzungen. Im Verlauf siehst du die letzten zwölf Tageswechsel und die erwartete Ernte.";
    }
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
        T($"Vitalität {r?.Vigor??100}   ·   Stress {r?.Stress??0}   ·   Dauerschaden {r?.Scar??0}   ·   Saatgüte {Valley.Content.Quality[r?.SeedGrade??1]}",670,497,790,17,Ink);
        T("Jetzt   ·   "+DamageNames(a.Causes),670,532,786,17,a.Causes==0?Green:Rust);
        T("Dauerhafte Spuren   ·   "+DamageNames(r?.Scars??0),670,563,786,17,Fade);
        Hint(Diagnosis(a.Causes,r),670,603,761,Ink,18,23);
        string risk=V.Nature.Damage>0?$"Ertrag unter Risiko   ·   {r?.Missing??0} Stück weniger durch Umweltfolgen. Mindestens ein Stück bleibt.":
            "Zusätzliche Ernteschäden sind aus. Die bisherigen Anbauregeln gelten weiter.";
        T(risk,671,696,772,17,Green);
        CareButton("nurse",place.At);
    }

    static readonly (string Title,string Detail)[] rules=[
        ("Verwilderung","Gras, Jungbäume und Gehölze auf eigenem, ungenutztem Land. Eingänge bleiben frei."),
        ("Ausbreitung","Samen wandern mit dem Wind und leichter an Wasser- und Auslaufrändern."),
        ("Tritt & Radspuren","Leicht erzeugt nur Spuren. Ab Mittel verdichtet sich Boden. Mit Schäden leiden Pflanzen unter Rädern."),
        ("Mikroklima","Verdunstung verbraucht Bodenfeuchte. Anhaltender Stress kann Wachstumstage kosten."),
        ("Pflanzenschäden","Ermöglicht bleibende Schäden, Güte- und Mengenverluste sowie Vorteile durch Bestäubung."),
        ("Sturm","Starke Böen belasten hohe und junge Pflanzen. Dauerhafte Folgen erfordern Pflanzenschäden."),
        ("Schädlinge & Pilze","Nässe und Hitze fördern Befall. Pflege entfernt beschädigte Triebe und senkt den Stress.")
    ];
    void RulesPage()
    {
        T("Je Hof und unabhängig von der Grafik. Die klassischen Wasser-, Nährstoff- und Standortregeln bleiben separat.",142,186,1307,18,Fade);
        var options=V.Nature;
        void Set(HabitatSettings chosen){V.SetNature(chosen);App.RememberGarden();}
        string[] scale=["Aus","Leicht","Mittel","Stark"];
        for(int i=0;i<rules.Length;i++){
            var key=(NatureRule)i;
            var row=rules[i];
            int top=218+69*i;
            if(i%2==0)Box(134,top,1327,63,new("eaf1eb"),9);
            T(row.Title,151,top+20,732,19,Ink,false,true);
            T(row.Detail,151,top+45,779,16,Fade);
            for(int k=0;k<4;k++){
                int level=k;
                Button(949+123*k,top+10,115,43,scale[k],()=>Set(key switch{
                    NatureRule.Fallow=>options with{Fallow=level},NatureRule.Spread=>options with{Spread=level},
                    NatureRule.Traffic=>options with{Traffic=level},NatureRule.Climate=>options with{Climate=level},
                    NatureRule.Damage=>options with{Damage=level},NatureRule.Storm=>options with{Storm=level},
                    _=>options with{Infestation=level}
                }),level==options[key],size:16,control:row.Title+" "+scale[k],advice:row.Detail);
            }
        }
        T("Änderungen gelten sofort. Narben bleiben dokumentiert. Ausgeschaltete Erntefolgen mindern den Ertrag nicht.",142,729,1302,17,Green);
        Button(142,765,349,49,"Entspannt   ·   alles aus",()=>Set(HabitatSettings.Relaxed),options==HabitatSettings.Relaxed);
        Button(506,765,355,49,"Standard   ·   sichtbar",()=>Set(HabitatSettings.Natural),options==HabitatSettings.Natural);
        Button(875,765,345,49,"Mit Folgen   ·   alles mittel",()=>Set(HabitatSettings.Active),options==HabitatSettings.Active);
        Button(1233,765,221,49,"Zur Karte",()=>climateTab=0);
    }
}
