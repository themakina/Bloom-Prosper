using Bloom;
namespace Tal;

public partial class Hud
{
    int materialSite;
    decimal reserveCash,orderReserve;
    bool shareView;
    int sharePage;
    void MaterialShares(Site yard){
        Modal(90,54,1420,750,"Eigenbau   /   Gemeinsame Vorräte","Baustellen vergleichen");
        ChoiceButton(778,91,191,44,"Nächster Schritt",()=>justPhase=true,justPhase,control:"Schritt prüfen");
        ChoiceButton(981,91,162,44,"Gesamtbau",()=>justPhase=false,!justPhase);
        Button(1155,91,237,44,"Einzelbedarf",()=>shareView=false);
        T("Rücklage",126,209,120,18,Ink,false,true);
        bool valid=MeasureField("build.reserve",255,190,430,reserveCash,0,Math.Min(20_000_000m,F.Money),Unit.Euro,
            x=>reserveCash=x,"Gilt für alle Entwürfe zusammen.");
        var plans=V.CompareMaterials(yard.Id,justPhase,reserveCash);
        decimal sum=plans.Sum(p=>p.Plan.Draft);
        T(valid?$"Entwürfe {Euro.Show(sum)}   ·   danach in der Hofkasse {Euro.Show(F.Money-sum)}":
            "Bitte eine gültige Rücklage eingeben.",717,209,739,20,valid?Green:Rust,false,true);
        T("Zuerst die gewählte Baustelle, dann in Nummernfolge. Jeder Bestand und jeder Euro zählt nur einmal.",126,259,1290,18,Ink);
        string[] labels=["Baustelle","Am Bau","Zulauf","Vom Hof","Fehlen","Bestellen","Entwurf","Schritte"];
        int[] columns=[139,394,489,578,675,772,896,1034,1151];
        for(int i=0;i<labels.Length;i++)T(labels[i],columns[i],307,columns[i+1]-columns[i]-6,16,Fade,i>0);
        int page=Math.Max(0,(plans.Count-1)/5);
        sharePage=Math.Clamp(sharePage,0,page);
        int y=330;
        foreach(var row in plans.Skip(sharePage*5).Take(5)){
            var draft=row.Plan;
            bool first=row.Site==yard.Id;
            Box(122,y,1338,56,first?Mint:new("e7ede5"),10);
            T(row.Name+"  "+row.Site,139,y+28,241,17,Ink,false,true);
            int[] counts=[draft.Lines.Sum(r=>r.Local),draft.Lines.Sum(r=>r.Delivery),draft.Lines.Sum(r=>r.Home),
                draft.Lines.Sum(r=>r.Buy),draft.Lines.Sum(r=>r.Proposed)];
            for(int i=0;i<counts.Length;i++)
                T(valid?counts[i].ToString():"–",columns[i+1],y+28,columns[i+2]-columns[i+1]-6,18,Ink,true);
            T(valid?Euro.Show(draft.Draft):"–",896,y+28,132,17,Green,true,true);
            T(valid?$"{draft.Covered} / {draft.Steps}":"–",1034,y+28,111,17,Ink,true);
            Button(1165,y+7,280,42,first?"Material prüfen":"Zuerst versorgen",()=>{
                if(first){shareView=false;return;}
                materialSite=row.Site;sharePage=0;
            },first,size:17,control:first?"Vorrang prüfen":"Vorrang "+row.Site,
                advice:first?"Einzelbedarf prüfen, dann im Fachmarkt bestätigen.":draft.Block!=""?draft.Block:"Nur die Vorschau neu aufteilen.");
            y+=63;
        }
        string warning=plans.FirstOrDefault(p=>p.Plan.Block!="")?.Plan.Block??"";
        T(warning!=""?warning:"Entwürfe reservieren keine Teile. Bestätige jeden Einkauf und Transport einzeln.",126,669,1308,17,warning!=""?Rust:Green);
        PageButton(121,711,190,50,"Vorherige",()=>sharePage--,enabled:sharePage>0);
        T($"{sharePage+1} / {page+1}",326,736,83,18,Ink,true);
        PageButton(417,711,190,50,"Weitere",()=>sharePage++,enabled:sharePage<page);
        Button(984,711,476,50,"Baustelle "+yard.Id+" einzeln prüfen",()=>shareView=false,false);
    }
    void OpenMaterials(int id){
        App.Open("shop");shopping=false;materialSite=id;reserveCash=0;shareView=false;sharePage=0;
    }
    void OrderParts(int id,BasketLine[] lines,decimal reserve=0){
        OpenStore();deliverySite=id;orderReserve=reserve;
        shoppingList=[..lines];product=lines[0].Key;storeQty=lines[0].Units;RefreshCart();
    }
    void MaterialWindow(Site yard){
        if(shareView){MaterialShares(yard);return;}
        int id=yard.Id;
        var q=V.ConstructionPlan(yard);
        Modal(90,54,1420,750,$"Eigenbau   /   Baustelle {id}   /   {q.Name}","Material prüfen");
        ChoiceButton(778,91,191,44,"Nächster Schritt",()=>justPhase=true,justPhase,control:"Schritt prüfen");
        ChoiceButton(981,91,162,44,"Gesamtbau",()=>justPhase=false,!justPhase);
        LinkButton(1155,91,237,44,"Zur Baustelle",()=>App.Inspect(id,true));
        Box(121,179,846,509,new("edf0e7"),16);
        T($"Als Nächstes   ·   {q.Phase}",143,212,571,23,Ink,false,true);
        T($"{q.Step} / {q.Total} montiert",721,212,222,17,Green,false,false,true);
        string[] labels=["Bedarf","Am Bau","Zulauf","Am Hof","Zukauf","Regal","Entwurf"];
        T("Bauteil",144,264,165,16,Fade);
        for(int i=0;i<labels.Length;i++)T(labels[i],320+90*i,264,85,16,i==6?Green:Fade,true);
        Box(986,179,490,509,Pine,16);
        T("Hofkasse",1011,216,190,23,Milk,false,true);
        T(Euro.Show(F.Money),1205,216,246,24,Ochre,false,true,true);
        T("Rücklage nach dem Materialkauf",1011,263,435,18,Milk);
        Box(1426,286,26,36,Mint,6);
        bool valid=MeasureField("build.reserve",1011,286,437,reserveCash,0,Math.Min(20_000_000m,F.Money),Unit.Euro,
            value=>reserveCash=value,"Dieser Betrag soll nach der Direktbestellung übrig bleiben. Transportkosten kommen gegebenenfalls hinzu.");
        var plan=V.PlanMaterials(id,justPhase,reserveCash);
        int y=285;
        foreach(var row in plan.Lines){
            Box(133,y,822,41,Milk,7);
            T(Valley.RangeGoods[row.Key].Name,143,y+20,174,16,Ink,false,true);
            int[] n=[row.Required,row.Local,row.Delivery,row.Home,row.Buy,row.Shelf,row.Proposed];
            for(int i=0;i<n.Length;i++){
                string value=i==6&&!valid?"–":n[i].ToString(System.Globalization.CultureInfo.InvariantCulture);
                if(i==6)Box(863,y+2,79,37,Mint,7);
                T(value,320+90*i,y+20,85,17,i==4&&row.Buy>0?Rust:i==6?Green:Ink,true);
            }
            y+=46;
        }
        T("Stückzahlen für den gewählten Umfang",144,584,455,18,Ink,false,true);
        if(S.Sites.Any(b=>b.Kind=="yard"&&b.Owner==0&&b.Id!=id))
            Button(624,560,311,42,"Baustellen vergleichen",()=>{shareView=true;sharePage=0;},false,size:17);
        Hint("Am Bau, im Zulauf und am Hof zählt nur, was noch gebraucht wird. Zulauf umfasst offene Lieferungen. Ware im Marktwagen ist noch unbezahlt. Erst vor Ort kannst du montieren.",144,620,794,Fade,17,22);
        T("Gesamter Zukauf",1011,366,218,18,Sub);
        T(Euro.Show(plan.Cost),1225,366,226,19,Milk,false,false,true);
        T("Bestellentwurf",1011,403,216,18,Sub);
        T(valid?Euro.Show(plan.Draft):"–",1225,403,226,21,Ochre,false,true,true);
        T("Danach in der Kasse",1011,440,217,18,Sub);
        T(valid?Euro.Show(F.Money-plan.Draft):"–",1225,440,226,19,Milk,false,false,true);
        decimal gap=plan.Cost+reserveCash-F.Money;
        string why=!valid?"Gültige Rücklage mit höchstens zwei Nachkommastellen eingeben.":
            plan.Block!=""?plan.Block:plan.Cost==0?plan.Lines.Any(l=>l.Home>0)?"Kein Kauf nötig. Bringe die Teile vom Hof zur Baustelle.":"Alles vor Ort. Montiere die Teile an der Baustelle.":
            plan.Lines.FirstOrDefault(l=>l.Buy>l.Shelf) is {} lacking?("Regalbestand zu klein. "+V.RestockNote(lacking.Key)).TrimEnd():
            gap>0?$"Für den ganzen Zukauf fehlen mit Rücklage {Euro.Show(gap)}. Der Entwurf enthält nur bezahlbare Teile.":
            "Der Zukauf passt ins Budget. Erst im Fachmarkt bestätigst du die Zahlung.";
        T(valid?$"Gedeckte Schritte   ·   {plan.Covered} / {plan.Steps}":"Entwurf pausiert",1011,494,438,19,Milk,false,true);
        Hint(why,1011,536,433,Sub,17,22);
        Button(1010,616,441,47,"Bestellung prüfen",()=>OrderParts(id,plan.Order,reserveCash),true,
            valid&&plan.Draft>0,true,18,"Materialentwurf",why);
        var move=V.QuoteTransfer(id,false,justPhase);
        bool canMove=move.Block==""&&!Walking;
        if(V.PendingPurchase!=null)
            Button(122,712,268,51,"Transport ansehen",()=>{EnterHall();SelectHall(3);},false);
        else if(V.Cart is {Lines.Count:>0}||plan.Cost>0)
            Button(122,712,268,51,V.Cart is {Lines.Count:>0}?"Marktwagen prüfen":"Marktroute ansehen",
                ()=>ProjectTour(id,justPhase),advice:"Eigener Regalweg mit separatem Wagenlimit. Die Rücklage gilt nur im Bestellentwurf.");
        else Button(122,712,268,51,"Zur Montage",()=>App.Inspect(id,true));
        Button(403,712,268,51,"Vom Hof bringen",()=>{
            if(App.Act(V.MoveParts(move,nextOnly:justPhase),true)){App.Open("");View.Track(V.Player);}
        },canMove&&!(valid&&plan.Draft>0),canMove,control:"Material bringen",advice:Walking?"Laufende Arbeit abschließen.":move.Block!=""?move.Block:"Startet den Transport der fehlenden Teile aus dem Hauslager.");
        Button(684,712,281,51,"Hofkasse prüfen",FromMaterials);
        Button(986,712,490,51,Walking?"Arbeitsplan ansehen":"Bauhilfe öffnen",()=>{
            if(Walking)App.Open("jobs");else Explain("construction");
        });
    }
}
