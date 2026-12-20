namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // One temporary return per detail view. OnMenuChanged clears it on a
    // normal exit. Restore only input and selection, never a cached quote.
    (Valley Farm,string Label,Action Back)? detailReturn;  // ↳ Legt detailReturn vom Typ (Valley Farm,string Label,Action Back)? an
    void ReturnButton(int x,int y){  // ↳ Definiert die Aktion ReturnButton
        if(detailReturn is {} link&&link.Farm==V)  // ↳ Ruft LinkButton auf, falls detailReturn is {} link&&link.Farm==V
            LinkButton(x,y,250,32,link.Label,link.Back,size:16);  // ↳ Ruft LinkButton auf
    }  // ↳ Ende von ReturnButton
    void FromRecipe(Action open){  // ↳ Definiert die Aktion FromRecipe
        var farm=V;int kitchen=App.Selected,grade=checkedGrade;string recipe=checkedRecipe;  // ↳ Initialisiert farm mit V
        var wishes=cookingList.ToArray();  // ↳ Merkt sich beim Nachschlagen nur die Wünsche ohne Vorratszahlen.
        open();  // ↳ Ruft open auf
        if(App.Panel is not ("ledger" or "help" or "freight"))return;  // ↳ Beendet den Aufruf, falls App.Panel is not ("ledger" or "help" or…
        detailReturn=(farm,"Zurück zum Rezept",()=>{  // ↳ Setzt detailReturn auf (farm,"Zurück zum Rezept",()=>{ if(V!…
            if(V!=farm||V.Stove(kitchen)==null)return;  // ↳ Beendet den Aufruf, falls V!=farm||V.Stove(kitchen)==null
            App.Open("preserves");App.Selected=kitchen;  // ↳ Ruft App.Open mit "preserves" auf
            checkedRecipe=recipe;checkedGrade=grade;  // ↳ Setzt checkedRecipe auf recipe
            cookingList.Clear();cookingList.AddRange(wishes);  // ↳ Stellt den Entwurf beim Rückweg auf denselben Hof wieder her.
        });  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von FromRecipe
    void FromMaterials(){  // ↳ Definiert die Aktion FromMaterials
        var farm=V;int yard=materialSite;bool phase=justPhase;  // ↳ Initialisiert farm mit V
        decimal reserve=reserveCash;bool invalid=InvalidAmount("build.reserve");  // ↳ Initialisiert reserve mit reserveCash
        OpenFinance();  // ↳ Ruft OpenFinance auf
        detailReturn=(farm,"Zurück zum Material",()=>{  // ↳ Setzt detailReturn auf (farm,"Zurück zum Material",()=>{ if(V!…
            if(V!=farm||V.By(yard) is not {Kind:"yard"})return;  // ↳ Beendet den Aufruf, falls V!=farm||V.By(yard) is not {Kind:"yard"}
            OpenMaterials(yard);justPhase=phase;reserveCash=reserve;  // ↳ Ruft OpenMaterials mit yard auf
            if(invalid)invalidMeasures.Add("build.reserve");  // ↳ Ergänzt "build.reserve" in invalidMeasures, falls invalid
        });  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von FromMaterials
    void FromFreight(Action open){  // ↳ Definiert die Aktion FromFreight
        var farm=V;int page=routePage,site=fridge;  // ↳ Initialisiert farm mit V
        var parent=detailReturn;int tab=ColdTab;  // ↳ Merkt bei der Kühltechnik auch den Rückweg zur Regenstation.
        var load=draft;var previous=originalLoad;  // ↳ Initialisiert load mit draft
        int mode=trialMode,limit=trialLimit;  // ↳ Legt mode, limit vom Typ int an
        string label=page==5?"Zum Komposter":page==9?"Zum Kühlvergleich":"Zur Kühltechnik";  // ↳ Initialisiert label mit je nach page==5 entweder "Zum Komposter" oder page==9?"Zum…
        open();  // ↳ Ruft open auf
        detailReturn=(farm,label,()=>{  // ↳ Setzt detailReturn auf (farm,label,()=>{ if(V!=farm)return;…
            if(V!=farm)return;  // ↳ Beendet den Aufruf, falls V!=farm
            OpenFreight(page,site);draft=load;originalLoad=previous;  // ↳ Ruft OpenFreight auf
            if(page is 1 or 9){SelectCold(tab);detailReturn=parent;}  // ↳ Stellt den Reiter und die frühere Rückkehr ohne alte Rückbaufrage wieder her.
            if(page==9){trialMode=mode;trialLimit=limit;trialKey=null;}  // ↳ Führt den Zweig aus, wenn page==9
        });  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von FromFreight
}  // ↳ Ende von Hud
