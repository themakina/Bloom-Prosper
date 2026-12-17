using Bloom;
using Godot;
namespace Tal;

// Seite "Haushaltsbuch" unter Frische & Wege › Haushalte (BP-066.03). Links stehen Lohn, Ausgaben bei
// dir und im Fachmarkt und der Etat eines Haushalts für die letzten sieben Tage, rechts, was das Dorf
// heute von jeder Ware kaufen würde. Die Seite liest nur das Haushaltsbuch des Kerns und bucht nichts.
public partial class Hud
{
    int budgetHousehold=2,demandPage,budgetRows,demandRows;
    Valley? demandOf;
    (int Revision,int Day,decimal Money,int Minute) demandKey;
    IReadOnlyList<DoorDemand> demandShown=[];
    (int Household,string Text,float Top) doorShown=(0,"",DoorBottom);
    // Preisaufschlüsselung einer Ware für den gewählten Haushalt (BP-066.05), gerechnet je Spielminute.
    string priceGood="";
    (int Household,string Good,IReadOnlyList<PricePart> Parts) priceShown=(0,"",[]);
    const int DemandLines=9,DoorBottom=712,DoorLine=19,DoorLines=3;
    // Read by the client probe: open page, chosen household, listed days and listed goods.
    internal (bool Open,int Household,int Days,int Goods) BudgetView=>(App.Panel=="freight"&&routePage==11,budgetHousehold,budgetRows,demandRows);
    internal int FreightMask=>draft.Mask;
    internal (string Good,int Household,int Lines,decimal Sum) PriceView=>priceGood==""||!BudgetView.Open?("",0,0,0):
        (priceShown.Good,priceShown.Household,priceShown.Parts.Count,priceShown.Parts.Sum(x=>x.Amount));

    void OpenBudget(int household=0){
        if(household is >=2 and <=5)budgetHousehold=household;
        demandPage=0;
        if(App.Panel=="freight")FreightTab(11);else OpenFreight(11);
    }
    // The demand only changes with the farm, the clock or the wallets, so it is computed once per game minute.
    IReadOnlyList<DoorDemand> ShownDemand(){
        var key=(V.Revision,F.Day,F.Money,(int)F.Minutes);
        if(!ReferenceEquals(demandOf,V)||key!=demandKey){demandShown=V.VillageDemand();demandOf=V;demandKey=key;doorShown=(0,"",DoorBottom);priceShown=(0,"",[]);}
        return demandShown;
    }
    // Die Erklärung des Aufschlags an der Haustür steht unten links. Braucht sie mehr als drei Zeilen,
    // etwa mit Lieblingswaren, Vertrauen, Kundenbuch, Schausiegel und Schwerpunkt zugleich, rückt sie
    // nach oben, statt unten aus dem Fenster zu laufen. Text und Höhe gelten bis zur nächsten Spielminute.
    internal float DoorTop(string text){
        int lines=1;string line="";
        foreach(var word in text.Split(' ')){
            string next=line==""?word:line+" "+word;
            if(Body.GetStringSize(next,fontSize:14).X>578&&line!=""){lines++;line=word;}else line=next;
        }
        return DoorBottom-DoorLine*Math.Max(0,lines-DoorLines);
    }
    (string Text,float Top) ShownDoor(int id){
        ShownDemand();
        if(doorShown.Household!=id){string text=V.ExplainDoor(id);doorShown=(id,text,DoorTop(text));}
        return (doorShown.Text,doorShown.Top);
    }
    IReadOnlyList<PricePart> ShownPrice(int id,string k){
        ShownDemand();
        if(priceShown.Household!=id||priceShown.Good!=k)priceShown=(id,k,V.DoorPriceParts(id,k));
        return priceShown.Parts;
    }
    // Woraus sich der Preis des ersten Stücks an der Haustür zusammensetzt: Grundpreis, Markt, Güte,
    // Aufschläge des Haushalts und Geschmack der Sorte, jede Zeile mit ihrem Betrag in Euro.
    void PriceBreakdown(int id,string k,string name){
        T($"Preis an der Haustür · {Product(k)}",826,262,350,19,Ink,false,true);
        Button(1186,248,222,40,"Zurück zur Nachfrage",()=>priceGood="",size:15,control:"Zurück zur Nachfrage");
        T($"Erstes Stück für {name}",826,304,400,14,Fade);
        var parts=ShownPrice(id,k);
        int y=340;
        foreach(var part in parts){
            DrawLine(new(820,y-13),new(1414,y-13),Line,1);
            T(part.Label,826,y,380,15,Ink);
            T(y==340?Euro.Show(part.Amount):Cash(part.Amount),1220,y,188,15,part.Amount<0?Rust:y==340?Ink:Green,false,false,true);
            y+=24;
        }
        DrawLine(new(820,y-13),new(1414,y-13),Line,1);
        T("Preis an der Haustür",826,y,380,15,Ink,false,true);
        T(Euro.Show(parts.Sum(x=>x.Amount)),1220,y,188,15,Green,false,true,true);
        if(y<640)Hint("Jedes weitere Stück der Dorfrunde kostet etwas weniger, weil das Angebot am Markt mit jedem Stück steigt.",826,y+34,582,Fade,14,19);
    }
    void BudgetBook(){
        int id=budgetHousehold is >=2 and <=5?budgetHousehold:2;
        var a=S.People[id];
        T("Haushaltsbuch",170,210,560,25,Ink,false,true);
        Button(1115,188,312,43,"Zu den Haushalten",()=>FreightTab(4),control:"Zu den Haushalten");
        foreach(var b in V.Buyers){
            int bid=b.Id;
            TabButton(170+156*(bid-2),240,150,40,b.Name,()=>{budgetHousehold=bid;demandPage=0;},budgetHousehold==bid,size:16,control:"Haushaltsbuch "+bid);
        }

        // Seven days of the household.
        Box(170,296,618,486,Leaf,14);
        T($"{a.Name}   /   {Valley.Occupation(id)}",190,330,390,19,Ink,false,true);
        T("Etat "+Euro.Show(a.Wallet),586,330,182,19,Green,false,true,true);
        string[] heads=["Tag","Lohn","bei dir","Fachmarkt","Etat"];
        int[] hx=[190,350,450,555,665],hw=[150,90,95,100,103];
        for(int i=0;i<heads.Length;i++)T(heads[i],hx[i],368,hw[i],14,Fade,false,false,i>0);
        var days=V.BudgetOf(id).Where(e=>e.Day>F.Day-HouseholdBook.Week).ToArray();
        budgetRows=days.Length;
        int y=398;
        foreach(var d in days){
            DrawLine(new(184,y-14),new(774,y-14),Line,1);
            T(d.Day==F.Day?"Heute":$"{Valley.WeekdayNames[Valley.Weekday(d.Day)]} · Tag {d.Day}",hx[0],y,hw[0],15,Ink);
            T(d.Income==0?"–":Euro.Show(d.Income),hx[1],y,hw[1],15,Ink,false,false,true);
            T(d.Farm==0?"–":Euro.Show(d.Farm),hx[2],y,hw[2],15,d.Farm==0?Ink:Green,false,false,true);
            T(d.Shop==0?"–":Euro.Show(d.Shop),hx[3],y,hw[3],15,Ink,false,false,true);
            T(Euro.Show(d.Closing),hx[4],y,hw[4],15,Ink,false,false,true);
            y+=28;
        }
        if(days.Length>0){
            var week=V.BudgetWeek(id);
            DrawLine(new(184,y-14),new(774,y-14),Line,1);
            T(week.Day==1?"1 Tag":$"{week.Day} Tage",hx[0],y,hw[0],15,Green,false,true);
            T(Euro.Show(week.Income),hx[1],y,hw[1],15,Green,false,true,true);
            T(Euro.Show(week.Farm),hx[2],y,hw[2],15,Green,false,true,true);
            T(Euro.Show(week.Shop),hx[3],y,hw[3],15,Green,false,true,true);
            y+=28;
        }
        Hint(V.ExplainBudget(id),190,Math.Max(y+16,420),578,Fade,15,20);
        var door=ShownDoor(id);
        Hint(door.Text,190,door.Top,578,Fade,14,DoorLine);

        // What the village would buy today.
        Box(806,240,622,542,Leaf,14);
        var demand=ShownDemand();
        if(priceGood!=""&&demand.Any(g=>g.K==priceGood))PriceBreakdown(id,priceGood,a.Name);
        else{
        priceGood="";
        PageBar("Nachfrage im Dorf heute",826,256,582,demand.Count,demandPage,DemandLines,n=>demandPage=n);
        demandPage=Math.Clamp(demandPage,0,Math.Max(0,(demand.Count-1)/DemandLines));
        string[] cols=["Ware",a.Name,"Dorf","Wert"];
        int[] cx=[826,986,1206,1300],cw=[156,212,88,108];
        for(int i=0;i<cols.Length;i++)T(cols[i],cx[i],318,cw[i],14,Fade,false,false,i>1);
        var shown=demand.Skip(demandPage*DemandLines).Take(DemandLines).ToArray();
        demandRows=shown.Length;
        int row=348;
        foreach(var g in shown){
            DrawLine(new(820,row-14),new(1414,row-14),Line,1);
            var mine=g.Shares.FirstOrDefault(s=>s.Household==id);
            string good=g.K;
            RowFace(new(820,row-14,594,28),"Preis "+good,()=>priceGood=good,tip:"Preisaufschlüsselung für "+a.Name);
            T(Product(g.K),cx[0],row,cw[0],15,Ink);
            if(mine is {Units:>0})T($"{mine.Units} Stück · {Euro.Show(mine.Value)}",cx[1],row,cw[1],15,Green);
            else T(mine?.Reason is {Length:>0} why?why:"–",cx[1],row,cw[1],15,mine?.Reason=="Etat zu klein"?Rust:Fade);
            T(g.Units==0?"–":$"{g.Units} Stück",cx[2],row,cw[2],15,Ink,false,false,true);
            T(g.Units==0?"–":Euro.Show(g.Value),cx[3],row,cw[3],15,g.Units==0?Ink:Green,false,false,true);
            row+=30;
        }
        if(demand.Count==0)Hint("Heute ist keine Ware der Jahreszeit auf dem Hof oder im Handel.",826,350,582,Fade,15,20);
        Hint("Die Dorfrunde beliefert zuerst die Haushalte mit dem höchsten Aufschlag, jeden bis zu Bedarf und Etat. Mit jedem Stück fällt der Preis. Ein Klick auf eine Ware zeigt ihren Preis im Einzelnen.",
            826,642,582,Fade,14,19);
        }
        int mask=1<<(id-2);
        Button(826,718,300,44,$"Für {a.Name} planen",()=>{draft=draft with{Mask=mask,Target=Valley.Village};FreightTab(0);},
            blocked:V.Demand(id)>0?null:"Dieser Haushalt hat heute keinen weiteren Bedarf.",control:"Buch liefern "+id);
        Button(1138,718,270,44,"Stammkunden",()=>OpenChronicle(3),size:16,advice:"Kauftage, Vertrauen und Treueaufschlag je Haushalt in der Hofchronik.");
    }
}
