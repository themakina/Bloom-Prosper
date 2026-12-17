namespace Tal;

public partial class Hud
{
    // One temporary return per detail view. OnMenuChanged clears it on a
    // normal exit. Restore only input and selection, never a cached quote.
    (Valley Farm,string Label,Action Back)? detailReturn;
    void ReturnButton(int x,int y){
        if(detailReturn is {} link&&link.Farm==V)
            LinkButton(x,y,250,32,link.Label,link.Back,size:16);
    }
    void FromRecipe(Action open){
        var farm=V;int kitchen=App.Selected,grade=checkedGrade;string recipe=checkedRecipe;
        open();
        if(App.Panel is not ("ledger" or "help" or "freight"))return;
        detailReturn=(farm,"Zurück zum Rezept",()=>{
            if(V!=farm||V.Stove(kitchen)==null)return;
            App.Open("preserves");App.Selected=kitchen;
            checkedRecipe=recipe;checkedGrade=grade;
        });
    }
    void FromMaterials(){
        var farm=V;int yard=materialSite;bool phase=justPhase;
        decimal reserve=reserveCash;bool invalid=InvalidAmount("build.reserve");
        OpenFinance();
        detailReturn=(farm,"Zurück zum Material",()=>{
            if(V!=farm||V.By(yard) is not {Kind:"yard"})return;
            OpenMaterials(yard);justPhase=phase;reserveCash=reserve;
            if(invalid)invalidMeasures.Add("build.reserve");
        });
    }
    void FromFreight(Action open){
        var farm=V;int page=routePage,site=fridge;
        var load=draft;var previous=originalLoad;
        int mode=trialMode,limit=trialLimit;
        string label=page==5?"Zum Komposter":page==9?"Zum Kühlvergleich":"Zur Kühltechnik";
        open();
        detailReturn=(farm,label,()=>{
            if(V!=farm)return;
            OpenFreight(page,site);draft=load;originalLoad=previous;
            if(page==9){trialMode=mode;trialLimit=limit;trialKey=null;}
        });
    }
}
