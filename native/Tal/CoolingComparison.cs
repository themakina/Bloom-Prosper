using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int trialMode,trialLimit;  // ↳ Legt trialMode, trialLimit vom Typ int an
    (Valley Farm,int Revision,int Site,int Limit)? trialKey;  // ↳ Legt trialKey vom Typ (Valley Farm,int Revision,int Site,int… an
    CoolingChoice[] trialRows=[];  // ↳ Initialisiert trialRows mit []
    static readonly string[] coolingModes=["Aus","Sparsam","Intensiv"];  // ↳ Initialisiert coolingModes mit ["Aus","Sparsam","Intensiv"]

    void StartComparison(ColdRoom current){  // ↳ Definiert die Aktion StartComparison
        trialMode=current.Mode;trialLimit=current.Ceiling;trialKey=null;FreightTab(9);  // ↳ Setzt trialMode auf current.Mode
    }  // ↳ Ende von StartComparison
    // Ware, die von der Kühlung im Schuppen profitiert, „1 Stück profitiert“ in der Einzahl (BP-105.06).
    internal static string CoolGain(int n)=>$"{n} Stück {Measures.Verb(n,"profitiert","profitieren")}. Je drei Kühlpunkte verlängern die Haltbarkeit um einen Tag.";  // ↳ Zahl, Verb und die Regel der Kühlpunkte.
    void CoolingComparison(){  // ↳ Definiert die Aktion CoolingComparison
        if(V.Cold(fridge) is not {} current){FreightTab(1);return;}  // ↳ Führt den Zweig aus, wenn V.Cold(fridge) is not {} current
        var key=(V,V.Revision,fridge,trialLimit);  // ↳ Initialisiert key mit (V,V.Revision,fridge,trialLimit)
        if(trialKey!=key){trialRows=V.CompareCooling(fridge,trialLimit);trialKey=key;}  // ↳ Führt den Zweig aus, wenn trialKey!=key
        var option=trialRows[trialMode];var q=option.Room;  // ↳ Initialisiert option mit trialRows[trialMode]
        T("Kühlvergleich   /   "+V.DepotName(fridge),170,212,623,26,Ink,false,true);  // ↳ Ruft T auf
        T("Aktuell   ·   "+coolingModes[current.Mode]+"   /   "+Euro.Show(current.Ceiling/100m),790,213,408,17,Green,false,false,true);  // ↳ Ruft T auf
        Button(1211,190,218,43,"Zur Kühltechnik",()=>FreightTab(1),size:17);  // ↳ Bietet „Zur Kühltechnik“ als Aktion an
        T("Prognose für heute Nacht bei gleichem Bestand. Wähle eine Stufe und teste das tägliche Stromlimit.",171,260,1220,18,Fade);  // ↳ Ruft T auf
        string[] columns=["Netzbedarf","Netzkosten","Zeitgewinn","Davon heute fällig","Strom am Hof"];  // ↳ Initialisiert columns mit ["Netzbedarf","Netzkosten","Zeitgewinn"…
        for(int i=0;i<5;i++)T(columns[i],384+163*i,303,158,16,Green,true,true);  // ↳ Wiederholt den Schritt, solange i<5
        T("Betrieb",1220,303,200,16,Green,true,true);  // ↳ Zeichnet den Text „Betrieb“
        for(int i=0;i<3;i++){  // ↳ Wiederholt den Schritt, solange i<3
            int mode=i,y=323+i*65;var line=trialRows[i];var r=line.Room;  // ↳ Legt mode, y vom Typ int an
            bool selected=i==trialMode;  // ↳ Initialisiert selected mit i==trialMode
            Box(170,y,1260,58,selected?Botanical.Hover:Deep,12);  // ↳ Ruft Box auf
            if(selected)Box(172,y+17,3,24,Botanical.Brass,2);  // ↳ Ruft Box auf, falls selected
            ChoiceButton(181,y+7,189,44,coolingModes[i],()=>trialMode=mode,selected,true,selected,18,"Kühlstufe "+i);  // ↳ Ruft ChoiceButton auf
            string[] values=[Kwh(r.Grid),Euro.Show(r.Cost),r.Extra+" Stk.",r.Saved+" Stk.",Euro.Show(line.Total)];  // ↳ Initialisiert values mit [Kwh(r.Grid),Euro.Show(r.Cost),r.Extra+"…
            for(int j=0;j<5;j++)T(values[j],384+j*163,y+29,158,19,selected?Milk:Ink,true);  // ↳ Wiederholt den Schritt, solange j<5
            T(r.Reason,1207,y+29,208,17,selected?Ochre:r.Enabled?Green:Fade,true,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
        Box(170,533,598,166,new("edf0e7"),16);  // ↳ Ruft Box auf
        T("Tageslimit im Entwurf",190,563,527,20,Ink,false,true);  // ↳ Zeichnet den Text „Tageslimit im Entwurf“
        RangeField("trial.limit","Höchstens",190,588,556,trialLimit,0,2000,n=>trialLimit=n,"ct",hint:"Nur der Vergleich ändert sich. 100 Cent entsprechen einem Euro.");  // ↳ Ruft RangeField auf
        int need=(int)(q.Cost*100);  // ↳ Initialisiert need mit (int)(q.Cost*100)
        Button(190,643,309,39,"Bedarf einsetzen   ·   "+Euro.Show(q.Cost),()=>trialLimit=need,  // ↳ Bietet „Strombedarf einsetzen“ als Aktion an
            blocked:(trialMode!=0&&q.Eligible>0&&need<=2000&&need!=trialLimit)?null:trialMode==0?"Wähle zuerst eine Kühlstufe.":q.Eligible==0?"Keine passende Ware für die Kühlung.":need>2000?"Der Bedarf übersteigt das Stromlimit.":"Dieser Bedarf ist bereits eingestellt.",size:16,control:"Strombedarf einsetzen");  // ↳ Übergibt (trialMode!=0&&q.Eligible>0&&need<…
        Button(509,643,237,39,"Zurücksetzen",()=>StartComparison(current),size:16);  // ↳ Bietet „Zurücksetzen“ als Aktion an
        Box(785,533,645,166,Pine,16);  // ↳ Ruft Box auf
        T($"Verfügbar vor diesem Schuppen   ·   {Euro.Show(q.Available)}",805,565,602,20,Milk,false,true);  // ↳ Ruft T auf
        string reason=trialMode==0?"Ausgeschaltet. Die Ware altert normal.":  // ↳ Initialisiert reason mit je nach trialMode==0 entweder "Ausgeschaltet.… oder q.Eligible=…
            q.Eligible==0?"Hier liegt keine Ware mit weiterem Kühlbedarf.":  // ↳ Verknüpft die Teilausdrücke mit ==
            need>2000?"Der Netzbedarf übersteigt das höchste Tageslimit.":  // ↳ Verknüpft die Teilausdrücke mit >
            need>trialLimit?$"Zum Limit fehlen {Euro.Show((need-trialLimit)/100m)}. Ohne Deckung bleibt die Zelle aus.":  // ↳ Verknüpft die Teilausdrücke mit >
            q.Cost>q.Available?$"In der Hofkasse fehlen {Euro.Show(q.Cost-q.Available)} für diesen Schuppen.":  // ↳ Verknüpft die Teilausdrücke mit >
            !q.Enabled?"Die Buchungsgrenze verhindert weitere Ausgaben.":  // ↳ Ergänzt den Wert für reason
            CoolGain(q.Eligible);  // ↳ Ware mit weiterem Kühlbedarf, „1 Stück profitiert“ in der Einzahl.
        Hint(reason,805,601,594,Sub,17,22);  // ↳ Ruft Hint auf
        T($"Weitere Schuppen mit Stromausfall   ·   {option.OtherStops}",805,668,598,17,option.OtherStops>0?Ochre:Ice,false,true);  // ↳ Ruft T auf
        T("Strom am Hof zählt nur laufende Anlagen. Abrechnung um Mitternacht.",171,748,622,16,Fade);  // ↳ Ruft T auf
        Button(802,722,243,50,"Hofkasse prüfen",()=>FromFreight(OpenFinance),size:17);  // ↳ Bietet „Hofkasse prüfen“ als Aktion an
        Button(1057,722,373,50,"Einstellungen übernehmen",()=>{  // ↳ Bietet „Einstellungen übernehmen“ als Aktion an
            if(App.Act(V.ConfigureCold(fridge,trialMode,trialLimit)))FreightTab(1);  // ↳ Ruft FreightTab mit 1 auf, falls App.Act(V.ConfigureCold(fridge,trialMode…
        },true,current.Mode!=trialMode||current.Ceiling!=trialLimit,advice:current.Mode==trialMode&&current.Ceiling==trialLimit?"Stufe und Limit sind bereits eingestellt.":"Speichert Stufe und Limit für diese und folgende Nächte. Die Vorschau reserviert kein Geld.");  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von CoolingComparison
}  // ↳ Ende von Hud
