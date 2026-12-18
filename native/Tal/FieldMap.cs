using Godot;
namespace Tal;

public partial class Hud
{
    int mappedTrial;
    bool riskyOnly;
    void OpenSalinity(){
        if(S.Water.Quality==null){OpenWater();return;}
        App.Open("");App.Overlay="salt";riskyOnly=false;
        var site=saltRows.Length>0?V.By(saltRows[0].plot.Id):null;
        if(site?.Grows==true)View.Focus(WorldView.Locate(site),18);
    }
    void CompareOnMap(FieldTrial trial){
        if(!trial.Running)return;
        var a=V.By(trial.A.Id);var b=V.By(trial.B.Id);
        if(a==null||b==null){App.Tell("Ein Beet wurde bereits abgebaut.");return;}
        var p=WorldView.Locate(a);var q=WorldView.Locate(b);
        mappedTrial=trial.Number;App.Open("");App.Overlay="trial";
        View.Focus((p+q)*.5f,Math.Max(12,(p.DistanceTo(q)+4)*1.84f));
        View.Pitch=Math.Max(View.Pitch,1f);
    }
    FieldTrial? OnMap()=>V.Diary.Trials?.Runs.Find(t=>t.Number==mappedTrial);
    void BackToTrial(int number){
        OpenStudies();
        int at=Array.FindIndex(studies,t=>t.Number==number);
        if(at>=0)activeStudy=at;
    }
    void FieldLegend(){
        if(App.Overlay=="trial"){
            var trial=OnMap();
            Card(24,353,395,164,Pine,12);
            T(trial==null?"Versuch archiviert":$"Beetvergleich #{trial.Number}   ·   {questions[(int)trial.Question]}",42,377,355,18,Milk,false,true);
            if(trial!=null){
                void Line(string letter,TrialRow r,int y,Color c){
                    string last=r.Harvest is {} yieldInfo?$"{yieldInfo.Units} × geerntet":$"{r.StressDays} Belastungstage";
                    T($"{letter}    {Litres(r.Water)} gegossen   ·   {last}",42,y,357,16,c);
                }
                Line("A",trial.A,409,Ice);Line("B",trial.B,437,Ochre);
            }
            Button(38,462,218,40,"Zum Vergleich",()=>BackToTrial(mappedTrial),false,true,true,16);
            Button(265,462,139,40,"Ausblenden",()=>App.Overlay="",false,true,true,16);
        }
        if(App.Overlay=="salt"&&S.Water.Quality!=null){
            Card(24,353,395,181,Pine,12);
            T("Salze im Boden   ·   ECe ≈ dS/m",42,376,353,18,Milk,false,true);
            T("! erhöht    ·    ✓ im Bereich    ·    ? kein Richtwert",42,405,360,16,Milk);
            T(V.Diary.SiteEffects?"Nur die erfasste Salzfracht zählt.":"Standorteffekte sind ausgeschaltet.",42,432,355,15,Sub);
            SwitchButton(38,451,180,33,riskyOnly?"Alle anzeigen":"Nur erhöhte",()=>riskyOnly=!riskyOnly,riskyOnly,true,true,16,"Salzfilter");
            Button(226,451,177,33,"Wasserbuch",()=>OpenWater(2),false,true,true,16);
            Button(38,491,365,33,"Ausblenden",()=>App.Overlay="",false,true,true,16);
        }
    }
    void FieldMarks(){
        if(App.Overlay=="trial"&&OnMap() is {} trial){
            void Pointer(string label,TrialRow row,Color colour){
                if(row.Harvest!=null||V.By(row.Id) is not {} site||F.Find(row.Id) is not {} tile)return;
                Outline(site,colour,.18f,3.8f);
                string text=label+"  ·  "+(tile.Ready?"Reif":tile.Soil.Moisture+" %");
                Mark(WorldView.Locate(site)+Vector3.Up*(row.Roof?2.45f:Architecture.BedLift(site)+1.04f),text,Pine,colour,92);
            }
            Pointer("A",trial.A,Ice);Pointer("B",trial.B,Ochre);
        }
        if(App.Overlay!="salt"||S.Water.Quality is not {} q)return;
        foreach(var tile in F.Tiles){
            var ec=q.SoilEc(tile.Id);var limit=WaterValues.CropLimit(tile.Crop);
            bool high=ec>limit;
            if(riskyOnly&&!high||V.By(tile.Id) is not {} site)continue;
            var colour=high?Coral:limit.HasValue?Mint:Milk;
            Outline(site,colour,high?.31f:.14f,high?3:1.75f);
            if(View.Distance>36)continue;
            string marker=high?"!":limit.HasValue?"✓":"?";
            Mark(WorldView.Locate(site)+Vector3.Up*(site.Kind=="glass"?2.45f:Architecture.BedLift(site)+1f),marker+" "+Fixed(ec),Pine,colour,74);
        }
    }
}
