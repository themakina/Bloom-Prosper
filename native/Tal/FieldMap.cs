using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int mappedTrial;  // ↳ Legt mappedTrial vom Typ int an
    bool riskyOnly;  // ↳ Legt riskyOnly vom Typ bool an
    void OpenSalinity(){  // ↳ Definiert die Aktion OpenSalinity
        if(S.Water.Quality==null){OpenWater();return;}  // ↳ Führt den Zweig aus, wenn S.Water.Quality==null
        App.Open("");App.Overlay="salt";riskyOnly=false;  // ↳ Ruft App.Open mit "" auf
        var site=saltRows.Length>0?V.By(saltRows[0].plot.Id):null;  // ↳ Initialisiert site mit je nach saltRows.Length>0 entweder V.By(saltRows[0]… oder null
        if(site?.Grows==true)View.Focus(WorldView.Locate(site),18);  // ↳ Ruft View.Focus auf, falls site?.Grows==true
    }  // ↳ Ende von OpenSalinity
    void CompareOnMap(FieldTrial trial){  // ↳ Definiert die Aktion CompareOnMap
        if(!trial.Running)return;  // ↳ Beendet den Aufruf, falls !trial.Running
        var a=V.By(trial.A.Id);var b=V.By(trial.B.Id);  // ↳ Initialisiert a mit V.By(trial.A.Id)
        if(a==null||b==null){App.Tell("Ein Beet wurde bereits abgebaut.");return;}  // ↳ Führt den Zweig aus, wenn a==null||b==null
        var p=WorldView.Locate(a);var q=WorldView.Locate(b);  // ↳ Initialisiert p mit WorldView.Locate(a)
        mappedTrial=trial.Number;App.Open("");App.Overlay="trial";  // ↳ Setzt mappedTrial auf trial.Number
        View.Focus((p+q)*.5f,Math.Max(12,(p.DistanceTo(q)+4)*1.84f));  // ↳ Ruft View.Focus auf
        View.Pitch=Math.Max(View.Pitch,1f);  // ↳ Setzt View.Pitch auf den größeren Wert aus (View.Pitch,1f)
    }  // ↳ Ende von CompareOnMap
    FieldTrial? OnMap()=>V.Diary.Trials?.Runs.Find(t=>t.Number==mappedTrial);  // ↳ OnMap liefert V.Diary.Trials?.Runs.Find(t=>t.Number=…
    void BackToTrial(int number){  // ↳ Definiert die Aktion BackToTrial
        OpenStudies();  // ↳ Ruft OpenStudies auf
        int at=Array.FindIndex(studies,t=>t.Number==number);  // ↳ Initialisiert at mit Array.FindIndex(studies,t=>t.Number=…
        if(at>=0)activeStudy=at;  // ↳ Setzt activeStudy auf at, falls at>=0
    }  // ↳ Ende von BackToTrial
    void FieldLegend(){  // ↳ Definiert die Aktion FieldLegend
        if(App.Overlay=="trial"){  // ↳ Führt den Zweig aus, wenn App.Overlay=="trial"
            var trial=OnMap();  // ↳ Initialisiert trial mit OnMap()
            Card(24,353,395,164,Pine,12);  // ↳ Ruft Card auf
            T(trial==null?"Versuch archiviert":$"Beetvergleich #{trial.Number}   ·   {questions[(int)trial.Question]}",42,377,355,18,Milk,false,true);  // ↳ Ruft T auf
            if(trial!=null){  // ↳ Führt den Zweig aus, wenn trial!=null
                void Line(string letter,TrialRow r,int y,Color c){  // ↳ Definiert die lokale Funktion Line
                    string last=r.Harvest is {} yieldInfo?$"{yieldInfo.Units} × geerntet":$"{r.StressDays} Belastungstage";  // ↳ Initialisiert last mit je nach r.Harvest is {} yieldInfo entweder $"{yieldInfo… oder $"{r.StressDays}…
                    T($"{letter}    {Litres(r.Water)} gegossen   ·   {last}",42,y,357,16,c);  // ↳ Ruft T auf
                }  // ↳ Ende von Line
                Line("A",trial.A,409,Ice);Line("B",trial.B,437,Ochre);  // ↳ Ruft Line auf
            }  // ↳ Ende von Bedingung trial!=null
            Button(38,462,218,40,"Zum Vergleich",()=>BackToTrial(mappedTrial),false,true,true,16);  // ↳ Bietet „Zum Vergleich“ als Aktion an
            Button(265,462,139,40,"Ausblenden",()=>App.Overlay="",false,true,true,16);  // ↳ Bietet „Ausblenden“ als Aktion an
        }  // ↳ Ende von Bedingung App.Overlay=="trial"
        if(App.Overlay=="salt"&&S.Water.Quality!=null){  // ↳ Führt den Zweig aus, wenn App.Overlay=="salt"&&S.Water.Quality!…
            Card(24,353,395,181,Pine,12);  // ↳ Ruft Card auf
            T("Salze im Boden   ·   ECe ≈ dS/m",42,376,353,18,Milk,false,true);  // ↳ Zeichnet den Text „Salze im Boden  ·  ECe ≈ dS/m“
            T("! erhöht    ·    ✓ im Bereich    ·    ? kein Richtwert",42,405,360,16,Milk);  // ↳ Zeichnet den Text „! erhöht  ·  ✓ im Bereich  ·  ? kein Richtwert“
            T(V.Diary.SiteEffects?"Nur die erfasste Salzfracht zählt.":"Standorteffekte sind ausgeschaltet.",42,432,355,15,Sub);  // ↳ Ruft T auf
            SwitchButton(38,451,180,33,riskyOnly?"Alle anzeigen":"Nur erhöhte",()=>riskyOnly=!riskyOnly,riskyOnly,true,true,16,"Salzfilter");  // ↳ Ruft SwitchButton auf
            Button(226,451,177,33,"Wasserbuch",()=>OpenWater(2),false,true,true,16);  // ↳ Bietet „Wasserbuch“ als Aktion an
            Button(38,491,365,33,"Ausblenden",()=>App.Overlay="",false,true,true,16);  // ↳ Bietet „Ausblenden“ als Aktion an
        }  // ↳ Ende von Bedingung App.Overlay=="salt"&&S.Water…
    }  // ↳ Ende von FieldLegend
    void FieldMarks(){  // ↳ Definiert die Aktion FieldMarks
        if(App.Overlay=="trial"&&OnMap() is {} trial){  // ↳ Führt den Zweig aus, wenn App.Overlay=="trial"&&OnMap() is {}…
            void Pointer(string label,TrialRow row,Color colour){  // ↳ Definiert die lokale Funktion Pointer
                if(row.Harvest!=null||V.By(row.Id) is not {} site||F.Find(row.Id) is not {} tile)return;  // ↳ Beendet den Aufruf, falls row.Harvest!=null||V.By(row.Id) is not…
                Outline(site,colour,.18f,3.8f);  // ↳ Ruft Outline auf
                string text=label+"  ·  "+(tile.Ready?"Reif":tile.Soil.Moisture+" %");  // ↳ Initialisiert text mit label+" · "+(tile.Ready?"Reif":tile.Soil…
                Mark(WorldView.Locate(site)+Vector3.Up*(row.Roof?2.45f:Architecture.BedLift(site)+1.04f),text,Pine,colour,92);  // ↳ Ruft Mark auf
            }  // ↳ Ende von Pointer
            Pointer("A",trial.A,Ice);Pointer("B",trial.B,Ochre);  // ↳ Ruft Pointer auf
        }  // ↳ Ende von Bedingung App.Overlay=="trial"&&OnMap() is…
        if(App.Overlay!="salt"||S.Water.Quality is not {} q)return;  // ↳ Beendet den Aufruf, falls App.Overlay!="salt"||S.Water.Quality is…
        foreach(var tile in F.Tiles){  // ↳ Verarbeitet jedes tile aus F.Tiles
            var ec=q.SoilEc(tile.Id);var limit=WaterValues.CropLimit(tile.Crop);  // ↳ Initialisiert ec mit q.SoilEc(tile.Id)
            bool high=ec>limit;  // ↳ Initialisiert high mit ec>limit
            if(riskyOnly&&!high||V.By(tile.Id) is not {} site)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls riskyOnly&&!high||V.By(tile.Id) is not…
            var colour=high?Coral:limit.HasValue?Mint:Milk;  // ↳ Initialisiert colour mit je nach high entweder Coral oder limit.HasValue?Mi…
            Outline(site,colour,high?.31f:.14f,high?3:1.75f);  // ↳ Ruft Outline auf
            if(View.Distance>36)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls View.Distance>36
            string marker=high?"!":limit.HasValue?"✓":"?";  // ↳ Initialisiert marker mit je nach high entweder "!" oder limit.HasValue?"✓…
            Mark(WorldView.Locate(site)+Vector3.Up*(site.Kind=="glass"?2.45f:Architecture.BedLift(site)+1f),marker+" "+Fixed(ec),Pine,colour,74);  // ↳ Ruft Mark auf
        }  // ↳ Ende von Schleife über F.Tiles
    }  // ↳ Ende von FieldMarks
}  // ↳ Ende von Hud
