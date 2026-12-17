using Bloom;
namespace Tal;

public partial class Hud
{
    enum FinanceView { Plan, Rules, Sell, Cover }
    FinanceView financeView;
    decimal creditAmount=15;
    int creditWeeks=4,repayPage,partsPage;
    MoneyRules terms=new();
    CreditPlan? contract;
    SalvageOffer? chosenOffer;
    decimal cooling;
    readonly string[] riskNames=["Aus","Sanft","Normal","Streng"];

    void OpenFinance(){
        OpenReview(3);
        FinanceSection(V.Bank.Rules.Risk==CreditRisk.Off?FinanceView.Rules:FinanceView.Plan);
    }
    void OpenCover(){
        OpenReview(3);
        FinanceSection(FinanceView.Cover);
    }
    void FinanceSection(FinanceView view){
        financeView=view;terms=V.Bank.Rules;
        contract=null;chosenOffer=null;repayPage=partsPage=0;
        creditAmount=Math.Clamp(creditAmount,5,Math.Max(5,V.CreditLimit()));
        cooling=V.ForecastNight().Cost;
        cashReview=null;nightReview=null;
    }
    void FinanceWindow(){
        Modal(123,51,1354,766,$"{S.Village}     /     Tag {F.Day}     /     Pause","Hofkasse");
        ReturnButton(1081,58);
        void Tab(int x,string name,FinanceView section)=>
            TabButton(x,96,155,42,name,()=>FinanceSection(section),section==financeView,size:16);
        Tab(530,"Ratenplan",FinanceView.Plan);
        Tab(693,"Bauteilverkauf",FinanceView.Sell);
        Tab(856,"Kreditregeln",FinanceView.Rules);
        Tab(1019,"Versicherung",FinanceView.Cover);
        LinkButton(1182,96,150,42,"Zum Hofbuch",()=>OpenReview(0),size:16);
        var bank=V.Bank;
        var loan=bank.Loan;
        Box(155,183,347,537,Pine,18);
        T("VERFÜGBAR",178,217,294,16,Sub);
        T(Euro.Show(F.Money),178,257,300,32,Milk,false,true);
        void Row(int y,string label,decimal value){
            T(label,178,y,158,17,Sub);T(Euro.Show(value),341,y,139,17,Milk,false,false,true);
        }
        Row(307,"Restkapital",loan?.Principal??0);
        Row(340,"Bezahlte Zinsen",bank.Interest);
        Row(373,"Getilgt",bank.Repaid);
        Row(406,"Freier Fonds",bank.Funds);
        T("HEUTE NACHT   ·   SCHÄTZUNG",178,460,302,15,Ochre);
        Row(495,"Kühlung",cooling);
        decimal premium=V.CoverTonight;
        Row(528,"Versicherung",premium);
        decimal after=F.Money-cooling-premium;
        decimal payment=loan==null||loan.Due>F.Day?0:loan.Crisis==0?loan.Next.Total:
            Math.Min(loan.Balance,Euro.Round(Math.Max(0,after-Financing.ProtectedCash)/2));
        Row(561,loan?.Crisis>0?"Sanierung":"Fällige Rate",payment);
        bool shortfall=payment>after||after<0;
        Row(594,shortfall?"Fehlbetrag":"Restkasse",Math.Abs(after-payment));
        Hint(after<0?"Der Beitrag ist nicht gedeckt. Die Police endet heute Nacht ohne Schulden.":shortfall?"Die Rate bleibt offen. Verkaufe Ware, prüfe die Laufzeit oder biete Bauteile an.":
            "Ohne weitere Käufe und Einnahmen. Kühlung und Versicherung werden zuerst abgerechnet.",178,638,296,shortfall?Coral:Sub,16,22);
        Button(155,738,166,45,"Vorräte",()=>App.Open("supply"));
        Button(331,738,171,45,"Kühlkosten",()=>OpenReview(2));
        switch(financeView){
            case FinanceView.Rules:CreditRules(bank);break;
            case FinanceView.Plan:RatePreview(bank);break;
            case FinanceView.Sell:PartsOffers();break;
            case FinanceView.Cover:CoverPage();break;
        }
    }

    void CreditRules(Financing bank){
        T("Dein wirtschaftliches Risiko",546,210,805,27,Ink,false,true);
        Hint("Der manuelle Start bleibt schuldenfrei. Ein Vertrag entsteht erst mit deiner Bestätigung. Sein Zinssatz und seine Regeln gelten bis zur letzten Zahlung.",546,257,850,Fade,18,24);
        if(bank.Loan!=null){
            T("Vertrag aktiv   ·   "+riskNames[(int)terms.Risk],546,350,816,22,Green);
            T("Stundung und Verlängerung   ·   "+(terms.Aid?"einmal je Kredit":"aus"),546,401,846,19,Ink);
            T("Insolvenz mit Sanierung   ·   "+(terms.Insolvency?"aktiv":"aus"),546,442,846,19,Ink);
            T("Betriebsaufgabe   ·   "+(terms.Closure?"nach vier Wochen Sanierung und einer Woche ohne Rate":"aus"),546,483,846,19,Ink);
            Button(546,702,310,47,"Zum Vertrag",()=>FinanceSection(FinanceView.Plan),true);
        }else{
            for(int i=0;i<4;i++){
                var risk=(CreditRisk)i;
                ChoiceButton(546+219*i,327,208,46,riskNames[i],()=>terms=terms with{Risk=risk},terms.Risk==risk);
            }
            if(terms.Risk==CreditRisk.Off)T("Endlose Sandbox. Kein Kredit und kein Verfahren.",546,407,844,19,Green);
            else{
                T($"{Measures.Number(terms.Rate*100,Unit.Percent)} % je 7 Spieltage   ·   Basis {Euro.Show(terms.BaseLimit)}   ·   höchstens 200,00 €",546,407,844,19,Green);
                Toggle("credit.aid",546,459,410,"Stundung und Verlängerung",terms.Aid,n=>terms=terms with{Aid=n},"Jede Hilfe höchstens einmal. Stundung kostet eine zusätzliche Zinsperiode.");
                Toggle("credit.crisis",974,459,416,"Insolvenz mit Sanierung",terms.Insolvency,n=>terms=terms with{Insolvency=n,Closure=n&&terms.Closure},"Nach 7 Tagen Zahlungsrückstand. Du behältst den Hof.");
                if(terms.Insolvency)Toggle("credit.closure",974,503,416,"Betriebsaufgabe",terms.Closure,n=>terms=terms with{Closure=n},
                    "Freiwillig. Nach vier Wochen Sanierung endet der Hof, sobald eine Woche ohne Rate vergeht.");
            }
            ConfirmButton(546,702,310,47,"Regeln speichern",()=>{
                if(App.Act(V.SetMoneyRules(terms),true))FinanceSection(FinanceView.Plan);
            },
                blocked:(terms!=bank.Rules)?null:"Die angezeigten Regeln sind bereits gespeichert.",primary:true);
            Button(870,702,300,47,"Zum Ratenplan",()=>FinanceSection(FinanceView.Plan));
        }
        if(terms.Risk!=CreditRisk.Off){
            Hint(terms.Insolvency?"Nach sieben Tagen mit offener Rate beginnt die Sanierung. Zinsen stoppen. Der Fonds erhält ab dem Folgeabend die Hälfte der Kasse über 8,00 €. Nach der letzten Zahlung ruhen Anträge 28 Tage."+
                (terms.Closure?" Mit Betriebsaufgabe endet der Hof nach vier Wochen Sanierung, sobald eine Woche ohne Rate vergeht.":""):
                "Bei knapper Kasse bleibt die Rate offen. Sie wird jeden Abend erneut geprüft. Es gibt keine Strafzinsen und keine automatische Auflösung.",546,556,840,Ink,19,27);
        }
    }
    void RatePreview(Financing bank){
        var loan=bank.Loan;
        if(loan==null){
            T("Ein Darlehen für deinen Hof",546,207,835,26,Ink,false,true);
            if(bank.Rules.Risk==CreditRisk.Off||bank.NextApplication>F.Day){
                Hint(V.FinancePlan(CreditAction.Borrow).Reason,546,278,815,Fade,19,26);
                Button(546,352,273,48,"Regeln öffnen",()=>FinanceSection(FinanceView.Rules),true);return;
            }
            decimal limit=V.CreditLimit();
            T($"Rahmen {Euro.Show(limit)}   ·   Basis plus halber Warenumsatz der letzten 14 abgeschlossenen Tage",546,251,889,17,Green);
            bool valid=MeasureField("credit.amount",546,281,449,creditAmount,5,limit,Unit.Euro,
                value=>{creditAmount=value;contract=null;},"Auszahlung. Eine offene Finanzierung je Hof.");
            for(int i=0;i<3;i++){
                int n=2<<i;
                ChoiceButton(1024+134*i,281,126,37,n+" Wochen",()=>{creditWeeks=n;contract=null;},creditWeeks==n,size:16);
            }
            if(!valid){T("Bitte 5,00 € bis "+Euro.Show(limit)+" mit maximal zwei Nachkommastellen eingeben.",546,395,854,18,Rust);return;}
            var draft=V.FinancePlan(CreditAction.Borrow,creditAmount,creditWeeks);
            if(!draft.Ok){Hint(draft.Reason,546,365,820,Rust,19,24);return;}
            ScheduleRows(draft.After.Loan!);
            T($"Kasse danach {Euro.Show(draft.AfterCash)}     ·     Rückzahlung gesamt {Euro.Show(creditAmount+draft.FutureInterest)}",546,681,875,19,Green);
            // Zwei Stufen an einer Stelle: erst prüfen, dann verbindlich bestätigen.
            FaceButton(contract==draft?FaceRole.Confirm:FaceRole.Primary,new(546,720,363,51),contract==draft?"Kredit verbindlich aufnehmen":"Angebot prüfen",()=>{
                if(contract!=draft){contract=draft;return;}
                if(App.Act(V.AcceptFinance(draft),true))FinanceSection(FinanceView.Plan);
            },false,true,18,null,contract==draft?"Zahlt den Betrag aus und startet den Ratenplan.":"Zeigt die Bedingungen. Noch keine Buchung.");
            if(contract!=null)CancelButton(929,720,171,51,"Abbrechen",()=>contract=null);
            return;
        }
        T(loan.Crisis==0?"Dein laufender Kredit":"Sanierung läuft",546,207,805,26,Ink,false,true);
        var actions=new[]{CreditAction.Instalment,CreditAction.Settle,CreditAction.Defer,CreditAction.Extend};
        string[] labels=["Rate prüfen","Ablösen","Stunden","Strecken"];
        for(int i=0;i<actions.Length;i++){
            var a=actions[i];
            ChoiceButton(546+i*219,244,208,46,labels[i],()=>{contract=V.FinancePlan(a);repayPage=0;},contract?.Action==a,size:17);
        }
        var preview=contract is {Ok:true}?contract.After.Loan:loan;
        if(preview is {Crisis:0})ScheduleRows(preview);
        else if(preview!=null)Hint($"Noch {Euro.Show(preview.Balance)} offen. Zinsen gestoppt. Über 8,00 € wird jeden Abend die Hälfte abgeschöpft. Eine vollständige Ablösung ist freiwillig.",546,377,846,Ink,20,29);
        else T("Nach Bestätigung endet dieser Vertrag.",546,413,811,23,Green);
        if(contract is not {Ok:true} plan){
            Hint(contract?.Reason??V.CreditWarning(true)??"Die Raten werden am Fälligkeitstag automatisch abgebucht. Wähle eine Option für die Vorschau.",546,685,864,contract==null?Green:Rust,18,25);return;
        }
        T($"Jetzt zahlen {Euro.Show(-plan.Principal+plan.Charge)}   ·   Kasse danach {Euro.Show(plan.AfterCash)}   ·   Restzinsen {Euro.Show(plan.FutureInterest)}",546,678,849,18,Green);
        ConfirmButton(546,719,316,49,"Änderung bestätigen",()=>{
            if(App.Act(V.AcceptFinance(plan),true))FinanceSection(FinanceView.Plan);
        },true);
        CancelButton(879,719,201,49,"Abbrechen",()=>{contract=null;repayPage=0;});
    }
    void ScheduleRows(FarmLoan loan){
        var rows=loan.Schedule(F.Day).ToArray();
        repayPage=Math.Min(repayPage,(rows.Length-1)/5);
        PageBar($"Zinsen {Euro.Show(rows.Sum(p=>p.Interest))}   ·   je 7 Tage {Measures.Number(loan.Rate*100,Unit.Percent)} % auf Restkapital",546,343,866,rows.Length,repayPage,5,n=>repayPage=n);
        string[] labels=["Fällig","Tilgung","Zins","Abbuchung"];
        for(int i=0;i<4;i++)T(labels[i],546+i*217,406,199,17,Fade,false,false,i!=0);
        int y=446;
        foreach(var entry in rows.Skip(repayPage*5).Take(5)){
            T($"Tag {entry.Day}"+(entry.Day<F.Day?" · offen":""),546,y,194,18,entry.Day<F.Day?Rust:Ink);
            T(Euro.Show(entry.Principal),763,y,199,18,Ink,false,false,true);
            T(Euro.Show(entry.Interest),980,y,199,18,Ink,false,false,true);
            T(Euro.Show(entry.Total),1197,y,199,18,Green,false,true,true);
            y+=41;
        }
    }

    int coverClaims;
    // Read by the client probe: the insurance page is open and lists this many claims.
    internal (bool Open,int Claims) CoverView=>(App.Panel=="ledger"&&reviewTab==3&&financeView==FinanceView.Cover,coverClaims);
    void CoverPage(){
        var c=V.Cover;
        coverClaims=0;
        T("Ernteversicherung gegen Trockenheit und Staunässe",546,208,875,26,Ink,false,true);
        Hint($"Freiwillig. Versichert sind Beete im Freiland, die du nach Vertragsbeginn säst. Der Beitrag je Nacht ist ein Anteil am Grundpreis der geplanten Ernte, gegen Staunässe je nach Boden und Drainage. Nach der Ernte erstattet die Police {Measures.Number(CropCover.Share*100,Unit.Percent)} % des belegten Schadens durch Trockenheit oder Fäulnis zum Grundpreis.",546,251,850,Fade,17,23);
        string state=c is {Running:true}?$"Police seit Tag {c.Since}   ·   {V.CoveredBeds} {(V.CoveredBeds==1?"Beet":"Beete")} versichert":
            c is {Ended:>0}?$"Police beendet an Tag {c.Ended}":"Keine Police";
        T(state,546,348,846,20,c is {Running:true}?Green:Ink);
        string[] labels=["Beitrag","Heute Nacht","Beiträge gesamt","Erstattet gesamt"];
        string[] values=[V.CoverRates(),Euro.Show(V.CoverTonight),Euro.Show(c?.Premiums??0),Euro.Show(c?.Claims??0)];
        for(int i=0;i<4;i++){
            T(labels[i],546+i*217,393,199,16,Fade);
            T(values[i],546+i*217,423,199,i==0?16:19,Ink);
        }
        T(c is {Cases:>0}?$"SCHADENSBELEGE   ·   {c.Cases} {(c.Cases==1?"Fall":"Fälle")}":"SCHADENSBELEGE",546,474,846,15,Ochre);
        int y=505;
        if(c is not {Recent.Count:>0})Hint("Noch kein Schaden belegt. Er entsteht, wenn ein versichertes Beet in trockenen Tagen nicht genug Wasser bekommt oder bei Dauerregen im Wasser steht. Die Ernte zeigt ihn mit fehlenden Stück und geringerer Güte.",546,y,850,Ink,17,23);
        else foreach(var claim in c.Recent.AsEnumerable().Reverse().Take(3)){
            Hint(V.ExplainClaim(claim),546,y,850,Ink,17,23);
            y+=58;coverClaims++;
        }
        if(c is {Running:true})Button(546,702,330,47,"Police beenden",()=>App.Act(V.EndCover(),true),
            advice:"Beiträge und Erstattungen enden ab heute Nacht. Ein neuer Vertrag gilt nur für neue Aussaaten.");
        else ConfirmButton(546,702,330,47,"Police abschließen",()=>App.Act(V.TakeCover(),true),blocked:V.CoverBlock(),primary:true);
        T($"Trockenperioden {Valley.DryRuleNames[V.DryRule]}   ·   Dauerregen {Valley.DryRuleNames[V.WetRule]}",890,727,500,17,Fade);
    }

    void PartsOffers(){
        var available=S.Sites.Where(Valley.Recoverable).OrderBy(b=>b.Id).ToArray();
        T("Bauteile im Dorf verkaufen",546,208,875,26,Ink,false,true);
        Hint("Ein Verkauf baut das Objekt sofort ab. Der Haushalt bezahlt aus seinem Einkaufsbudget. Bepflanzte Beete und belegte Räume sind geschützt.",546,251,843,Fade,17,23);
        if(available.Length==0){Hint("Noch keine passenden Aufbauten. Später kannst du unter anderem Leuchten, Schuppen und Hofstände verwerten.",546,352,760,Green,19,26);return;}
        partsPage=Math.Min(partsPage,(available.Length-1)/5);
        PageBar("Eigene Aufbauten",546,312,866,available.Length,partsPage,5,n=>{partsPage=n;chosenOffer=null;});
        int y=359;
        foreach(var b in available.Skip(5*partsPage).Take(5)){
            var offer=V.Buyback(b.Id);
            T(b.Spec.Name+"  № "+b.Id,546,y+22,243,18,Ink);
            Button(797,y,138,41,"Ansehen",()=>App.Inspect(b.Id,true),size:16,control:"Aufbau "+b.Id);
            if(!offer.Ok)Hint(offer.Reason,950,y+10,455,Rust,16,19);
            else ChoiceButton(949,y,461,41,$"{V.Owner(offer.Buyer)} bietet {Euro.Show(offer.Price)}",()=>chosenOffer=offer,
                chosenOffer==offer,size:17,control:"Restwert "+b.Id);
            y+=54;
        }
        if(chosenOffer is not {} choice)return;
        T($"{choice.Asset!.Spec.Name}  № {choice.Site} entfernen    ·    Kasse danach {Euro.Show(choice.Cash+choice.Price)}",546,663,862,20,Rust);
        Button(546,709,328,52,"Abbauen und verkaufen",()=>{
            if(App.Act(V.SellParts(choice),true))FinanceSection(FinanceView.Sell);
            else chosenOffer=null;
        },true);
        Button(895,709,182,52,"Behalten",()=>chosenOffer=null);
    }
}
