using Bloom;
namespace Tal;

public partial class Hud
{
    int trialMode,trialLimit;
    (Valley Farm,int Revision,int Site,int Limit)? trialKey;
    CoolingChoice[] trialRows=[];
    static readonly string[] coolingModes=["Aus","Sparsam","Intensiv"];

    void StartComparison(ColdRoom current){
        trialMode=current.Mode;trialLimit=current.Ceiling;trialKey=null;FreightTab(9);
    }
    void CoolingComparison(){
        if(V.Cold(fridge) is not {} current){FreightTab(1);return;}
        var key=(V,V.Revision,fridge,trialLimit);
        if(trialKey!=key){trialRows=V.CompareCooling(fridge,trialLimit);trialKey=key;}
        var option=trialRows[trialMode];var q=option.Room;
        T("Kühlvergleich   /   "+V.DepotName(fridge),170,212,623,26,Ink,false,true);
        T("Aktuell   ·   "+coolingModes[current.Mode]+"   /   "+Euro.Show(current.Ceiling/100m),790,213,408,17,Green,false,false,true);
        Button(1211,190,218,43,"Zur Kühltechnik",()=>FreightTab(1),size:17);
        T("Prognose für heute Nacht bei gleichem Bestand. Wähle eine Stufe und teste das tägliche Stromlimit.",171,260,1220,18,Fade);
        string[] columns=["Netzbedarf","Netzkosten","Zeitgewinn","Davon heute fällig","Strom am Hof"];
        for(int i=0;i<5;i++)T(columns[i],384+163*i,303,158,16,Green,true,true);
        T("Betrieb",1220,303,200,16,Green,true,true);
        for(int i=0;i<3;i++){
            int mode=i,y=323+i*65;var line=trialRows[i];var r=line.Room;
            bool selected=i==trialMode;
            Box(170,y,1260,58,selected?Botanical.Hover:Deep,12);
            if(selected)Box(172,y+17,3,24,Botanical.Brass,2);
            ChoiceButton(181,y+7,189,44,coolingModes[i],()=>trialMode=mode,selected,true,selected,18,"Kühlstufe "+i);
            string[] values=[Kwh(r.Grid),Euro.Show(r.Cost),r.Extra+" Stk.",r.Saved+" Stk.",Euro.Show(line.Total)];
            for(int j=0;j<5;j++)T(values[j],384+j*163,y+29,158,19,selected?Milk:Ink,true);
            T(r.Reason,1207,y+29,208,17,selected?Ochre:r.Enabled?Green:Fade,true,true);
        }
        Box(170,533,598,166,new("edf0e7"),16);
        T("Tageslimit im Entwurf",190,563,527,20,Ink,false,true);
        RangeField("trial.limit","Höchstens",190,588,556,trialLimit,0,2000,n=>trialLimit=n,"ct",hint:"Nur der Vergleich ändert sich. 100 Cent entsprechen einem Euro.");
        int need=(int)(q.Cost*100);
        Button(190,643,309,39,"Bedarf einsetzen   ·   "+Euro.Show(q.Cost),()=>trialLimit=need,
            blocked:(trialMode!=0&&q.Eligible>0&&need<=2000&&need!=trialLimit)?null:trialMode==0?"Wähle zuerst eine Kühlstufe.":q.Eligible==0?"Keine passende Ware für die Kühlung.":need>2000?"Der Bedarf übersteigt das Stromlimit.":"Dieser Bedarf ist bereits eingestellt.",size:16,control:"Strombedarf einsetzen");
        Button(509,643,237,39,"Zurücksetzen",()=>StartComparison(current),size:16);
        Box(785,533,645,166,Pine,16);
        T($"Verfügbar vor diesem Schuppen   ·   {Euro.Show(q.Available)}",805,565,602,20,Milk,false,true);
        string reason=trialMode==0?"Ausgeschaltet. Die Ware altert normal.":
            q.Eligible==0?"Hier liegt keine Ware mit weiterem Kühlbedarf.":
            need>2000?"Der Netzbedarf übersteigt das höchste Tageslimit.":
            need>trialLimit?$"Zum Limit fehlen {Euro.Show((need-trialLimit)/100m)}. Ohne Deckung bleibt die Zelle aus.":
            q.Cost>q.Available?$"In der Hofkasse fehlen {Euro.Show(q.Cost-q.Available)} für diesen Schuppen.":
            !q.Enabled?"Die Buchungsgrenze verhindert weitere Ausgaben.":
            $"{q.Eligible} Stück profitieren. Je drei Kühlpunkte verlängern die Haltbarkeit um einen Tag.";
        Hint(reason,805,601,594,Sub,17,22);
        T($"Weitere Schuppen mit Stromausfall   ·   {option.OtherStops}",805,668,598,17,option.OtherStops>0?Ochre:Ice,false,true);
        T("Strom am Hof zählt nur laufende Anlagen. Abrechnung um Mitternacht.",171,748,622,16,Fade);
        Button(802,722,243,50,"Hofkasse prüfen",()=>FromFreight(OpenFinance),size:17);
        Button(1057,722,373,50,"Einstellungen übernehmen",()=>{
            if(App.Act(V.ConfigureCold(fridge,trialMode,trialLimit)))FreightTab(1);
        },true,current.Mode!=trialMode||current.Ceiling!=trialLimit,advice:current.Mode==trialMode&&current.Ceiling==trialLimit?"Stufe und Limit sind bereits eingestellt.":"Speichert Stufe und Limit für diese und folgende Nächte. Die Vorschau reserviert kein Geld.");
    }
}
