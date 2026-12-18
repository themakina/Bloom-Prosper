using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    enum FinanceView { Plan, Rules, Sell, Cover }  // ↳ Definiert die Aufzählung FinanceView
    FinanceView financeView;  // ↳ Legt financeView vom Typ FinanceView an
    decimal creditAmount=15;  // ↳ Initialisiert creditAmount mit 15
    int creditWeeks=4,repayPage,partsPage;  // ↳ Legt creditWeeks, repayPage, partsPage vom Typ int an
    MoneyRules terms=new();  // ↳ Initialisiert terms mit eine neue Instanz mit ()
    CreditPlan? contract;  // ↳ Legt contract vom Typ CreditPlan? an
    SalvageOffer? chosenOffer;  // ↳ Legt chosenOffer vom Typ SalvageOffer? an
    decimal cooling;  // ↳ Legt cooling vom Typ decimal an
    readonly string[] riskNames=["Aus","Sanft","Normal","Streng"];  // ↳ Initialisiert riskNames mit ["Aus","Sanft","Normal","Streng"]

    void OpenFinance(){  // ↳ Definiert die Aktion OpenFinance
        OpenReview(3);  // ↳ Ruft OpenReview mit 3 auf
        FinanceSection(V.Bank.Rules.Risk==CreditRisk.Off?FinanceView.Rules:FinanceView.Plan);  // ↳ Ruft FinanceSection auf
    }  // ↳ Ende von OpenFinance
    void OpenCover(){  // ↳ Definiert die Aktion OpenCover
        OpenReview(3);  // ↳ Ruft OpenReview mit 3 auf
        FinanceSection(FinanceView.Cover);  // ↳ Ruft FinanceSection mit FinanceView.Cover auf
    }  // ↳ Ende von OpenCover
    void FinanceSection(FinanceView view){  // ↳ Definiert die Aktion FinanceSection
        financeView=view;terms=V.Bank.Rules;  // ↳ Setzt financeView auf view
        contract=null;chosenOffer=null;repayPage=partsPage=0;  // ↳ Setzt contract auf null
        creditAmount=Math.Clamp(creditAmount,5,Math.Max(5,V.CreditLimit()));  // ↳ Setzt creditAmount auf den begrenzten Wert aus (creditAmount,5,Math.Max(5,V.CreditLimit()…
        cooling=V.ForecastNight().Cost;  // ↳ Setzt cooling auf V.ForecastNight().Cost
        cashReview=null;nightReview=null;  // ↳ Setzt cashReview auf null
    }  // ↳ Ende von FinanceSection
    void FinanceWindow(){  // ↳ Definiert die Aktion FinanceWindow
        Modal(123,51,1354,766,$"{S.Village}     /     Tag {F.Day}     /     Pause","Hofkasse");  // ↳ Ruft Modal auf
        ReturnButton(1081,58);  // ↳ Ruft ReturnButton auf
        void Tab(int x,string name,FinanceView section)=>  // ↳ Definiert die lokale Funktion Tab
            TabButton(x,96,155,42,name,()=>FinanceSection(section),section==financeView,size:16);  // ↳ Ruft TabButton auf
        Tab(530,"Ratenplan",FinanceView.Plan);  // ↳ Ruft Tab auf
        Tab(693,"Bauteilverkauf",FinanceView.Sell);  // ↳ Ruft Tab auf
        Tab(856,"Kreditregeln",FinanceView.Rules);  // ↳ Ruft Tab auf
        Tab(1019,"Versicherung",FinanceView.Cover);  // ↳ Ruft Tab auf
        LinkButton(1182,96,150,42,"Zum Hofbuch",()=>OpenReview(0),size:16);  // ↳ Ruft LinkButton auf
        var bank=V.Bank;  // ↳ Initialisiert bank mit V.Bank
        var loan=bank.Loan;  // ↳ Initialisiert loan mit bank.Loan
        Box(155,183,347,537,Pine,18);  // ↳ Ruft Box auf
        T("VERFÜGBAR",178,217,294,16,Sub);  // ↳ Zeichnet den Text „VERFÜGBAR“
        T(Euro.Show(F.Money),178,257,300,32,Milk,false,true);  // ↳ Ruft T auf
        void Row(int y,string label,decimal value){  // ↳ Definiert die lokale Funktion Row
            T(label,178,y,158,17,Sub);T(Euro.Show(value),341,y,139,17,Milk,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Row
        Row(307,"Restkapital",loan?.Principal??0);  // ↳ Ruft Row auf
        Row(340,"Bezahlte Zinsen",bank.Interest);  // ↳ Ruft Row auf
        Row(373,"Getilgt",bank.Repaid);  // ↳ Ruft Row auf
        Row(406,"Freier Fonds",bank.Funds);  // ↳ Ruft Row auf
        T("HEUTE NACHT   ·   SCHÄTZUNG",178,460,302,15,Ochre);  // ↳ Zeichnet den Text „HEUTE NACHT  ·  SCHÄTZUNG“
        Row(495,"Kühlung",cooling);  // ↳ Ruft Row auf
        decimal premium=V.CoverTonight;  // ↳ Initialisiert premium mit V.CoverTonight
        Row(528,"Versicherung",premium);  // ↳ Ruft Row auf
        decimal after=F.Money-cooling-premium;  // ↳ Initialisiert after mit F.Money-cooling-premium
        decimal payment=loan==null||loan.Due>F.Day?0:loan.Crisis==0?loan.Next.Total:  // ↳ Initialisiert payment mit je nach loan==null||loan.Due>F… entweder 0 oder loan.Crisis=…
            Math.Min(loan.Balance,Euro.Round(Math.Max(0,after-Financing.ProtectedCash)/2));  // ↳ Ruft Math.Min auf
        Row(561,loan?.Crisis>0?"Sanierung":"Fällige Rate",payment);  // ↳ Ruft Row auf
        bool shortfall=payment>after||after<0;  // ↳ Initialisiert shortfall mit payment>after||after<0
        Row(594,shortfall?"Fehlbetrag":"Restkasse",Math.Abs(after-payment));  // ↳ Ruft Row auf
        Hint(after<0?"Der Beitrag ist nicht gedeckt. Die Police endet heute Nacht ohne Schulden.":shortfall?"Die Rate bleibt offen. Verkaufe Ware, prüfe die Laufzeit oder biete Bauteile an.":  // ↳ Ruft Hint auf
            "Ohne weitere Käufe und Einnahmen. Kühlung und Versicherung werden zuerst abgerechnet.",178,638,296,shortfall?Coral:Sub,16,22);  // ↳ Ergänzt die Argumente von Hint
        Button(155,738,166,45,"Vorräte",()=>App.Open("supply"));  // ↳ Bietet „Vorräte“ als Aktion an
        Button(331,738,171,45,"Kühlkosten",()=>OpenReview(2));  // ↳ Bietet „Kühlkosten“ als Aktion an
        switch(financeView){  // ↳ Wählt den Fall für financeView
            case FinanceView.Rules:CreditRules(bank);break;  // ↳ Behandelt den Wert FinanceView.Rules
            case FinanceView.Plan:RatePreview(bank);break;  // ↳ Behandelt den Wert FinanceView.Plan
            case FinanceView.Sell:PartsOffers();break;  // ↳ Behandelt den Wert FinanceView.Sell
            case FinanceView.Cover:CoverPage();break;  // ↳ Behandelt den Wert FinanceView.Cover
        }  // ↳ Ende von Fallunterscheidung für financeView
    }  // ↳ Ende von FinanceWindow

    internal (string Rate,string Result) RepaymentExample(Financing bank){  // ↳ Erklärt die erste Rate und die Folgen der gewählten Regeln ohne einen Vertrag anzulegen.
        var loan=bank.Loan??new FarmLoan(F.Day,F.Day+7,terms.BaseLimit,terms.BaseLimit,2,terms.Rate);  // ↳ Verwendet für das Beispiel dieselbe Ratenrechnung wie für den aktiven Kredit.
        string first=bank.Loan==null?$"Beispiel für 2 Wochen · {Euro.Show(loan.Original)} leihen · erste Rate {Euro.Show(loan.Next.Total)} an Tag {loan.Due}":  // ↳ Ergänzt Row um string…
            loan.Crisis>0?$"Noch offen {Euro.Show(loan.Balance)} · seit Tag {loan.Crisis} keine neuen Zinsen":  // ↳ Ergänzt Row um loan.Crisis>0?$"Noch offen…
            $"Rate {Euro.Show(loan.Next.Total)} an Tag {loan.Due} · noch offen {Euro.Show(loan.Balance)}";  // ↳ Ergänzt Row um $"Rate {Euro.Show(loan.Next.Total)}…
        string aid=terms.Aid?"Pro Vertrag sind eine Zahlpause und eine längere Laufzeit möglich. ":"Du kannst weder aufschieben noch verlängern. ";  // ↳ Ergänzt Row um string aid=terms.Aid?"Pro Vertrag…
        string crisis=terms.Insolvency?$"Bleibt die Rate offen, beginnt an Tag {loan.Due+7} die Sanierung. ":"";  // ↳ Ergänzt Row um string…
        string effects=terms.Insolvency?  // ↳ Ergänzt Row um string effects=terms.Insolvency?
            "Zinsen stoppen. Ab dem Folgeabend geht die Hälfte des Geldes über 8 € an den Fonds. Neue Anträge nach 28 Tagen ab Tilgung."+  // ↳ Ergänzt Row um "Zinsen stoppen. Ab dem Folgeabend…
            (terms.Closure?" Ab vier Wochen Sanierung endet der Hof nach einer Woche ohne Rate.":" Der Hof bleibt dir."):  // ↳ Ergänzt Row um (terms.Closure?" Ab vier Wochen…
            "Eine offene Rate wird jeden Abend erneut geprüft. Es gibt keine Strafzinsen. Du behältst den Hof.";  // ↳ Ergänzt Row um "Eine offene Rate wird jeden Abend…
        return (first,(loan.Crisis>0?"":aid+crisis)+effects);  // ↳ Liefert (first,(loan.Crisis>0?"":aid+crisis)+effects)
    }  // ↳ Ende von Row
    void CreditRules(Financing bank){  // ↳ Definiert die Aktion CreditRules
        T("Dein wirtschaftliches Risiko",546,210,805,27,Ink,false,true);  // ↳ Zeichnet den Text „Dein wirtschaftliches Risiko“
        Hint("Der manuelle Start bleibt schuldenfrei. Ein Vertrag entsteht erst mit deiner Bestätigung. Sein Zinssatz und seine Regeln gelten bis zur letzten Zahlung.",546,257,850,Fade,18,24);  // ↳ Ruft Hint auf
        if(bank.Loan!=null){  // ↳ Führt den Zweig aus, wenn bank.Loan!=null
            T("Vertrag aktiv   ·   "+riskNames[(int)terms.Risk],546,350,816,22,Green);  // ↳ Ruft T auf
            T("Stundung und Verlängerung   ·   "+(terms.Aid?"einmal je Kredit":"aus"),546,401,846,19,Ink);  // ↳ Ruft T auf
            T("Insolvenz mit Sanierung   ·   "+(terms.Insolvency?"aktiv":"aus"),546,442,846,19,Ink);  // ↳ Ruft T auf
            T("Betriebsaufgabe   ·   "+(terms.Closure?"nach vier Wochen Sanierung und einer Woche ohne Rate":"aus"),546,483,846,19,Ink);  // ↳ Ruft T auf
            Button(546,702,310,47,"Zum Vertrag",()=>FinanceSection(FinanceView.Plan),true);  // ↳ Bietet „Zum Vertrag“ als Aktion an
        }else{  // ↳ Ende von Bedingung bank.Loan!=null
            for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
                var risk=(CreditRisk)i;  // ↳ Initialisiert risk mit (CreditRisk)i
                ChoiceButton(546+219*i,327,208,46,riskNames[i],()=>terms=terms with{Risk=risk},terms.Risk==risk);  // ↳ Ruft ChoiceButton auf
            }  // ↳ Ende von Zählschleife
            if(terms.Risk==CreditRisk.Off)T("Endlose Sandbox. Kein Kredit und kein Verfahren.",546,407,844,19,Green);  // ↳ Zeichnet den Text „Endlose Sandbox. Kein Kredit und kein Verfahren.“, falls terms.Risk==CreditRisk.Off
            else{  // ↳ Führt den Alternativzweig aus
                T($"{Measures.Number(terms.Rate*100,Unit.Percent)} % je 7 Spieltage   ·   Basis {Euro.Show(terms.BaseLimit)}   ·   höchstens 200,00 €",546,407,844,19,Green);  // ↳ Ruft T auf
                Toggle("credit.aid",546,459,410,"Stundung und Verlängerung",terms.Aid,n=>terms=terms with{Aid=n},"Jede Hilfe höchstens einmal. Stundung kostet eine zusätzliche Zinsperiode.");  // ↳ Ruft Toggle auf
                Toggle("credit.crisis",974,459,416,"Insolvenz mit Sanierung",terms.Insolvency,n=>terms=terms with{Insolvency=n,Closure=n&&terms.Closure},"Nach 7 Tagen Zahlungsrückstand. Du behältst den Hof.");  // ↳ Ruft Toggle auf
                if(terms.Insolvency)Toggle("credit.closure",974,503,416,"Betriebsaufgabe",terms.Closure,n=>terms=terms with{Closure=n},  // ↳ Ruft Toggle auf, falls terms.Insolvency
                    "Freiwillig. Nach vier Wochen Sanierung endet der Hof, sobald eine Woche ohne Rate vergeht.");  // ↳ Übergibt "Freiwillig. Nach vier Wochen Sanierung…
            }  // ↳ Ende von Alternativzweig
            ConfirmButton(546,702,310,47,"Regeln speichern",()=>{  // ↳ Ruft ConfirmButton auf
                if(App.Act(V.SetMoneyRules(terms),true))FinanceSection(FinanceView.Plan);  // ↳ Ruft FinanceSection mit FinanceView.Plan auf, falls App.Act(V.SetMoneyRules(terms),true)
            },  // ↳ Ende von anonyme Funktion
                blocked:(terms!=bank.Rules)?null:"Die angezeigten Regeln sind bereits gespeichert.",primary:true);  // ↳ Übergibt (terms!=bank.Rules)?null:"Die angezeigten…
            Button(870,702,300,47,"Zum Ratenplan",()=>FinanceSection(FinanceView.Plan));  // ↳ Bietet „Zum Ratenplan“ als Aktion an
        }  // ↳ Ende von Alternativzweig
        if(terms.Risk!=CreditRisk.Off){  // ↳ Führt den Zweig aus, wenn terms.Risk!=CreditRisk.Off
            var preview=RepaymentExample(bank);  // ↳ Aktualisiert das Zahlenbeispiel unmittelbar nach einem Regelwechsel.
            T(preview.Rate,546,558,844,18,Green,true);  // ↳ Zeigt den Hinweis zur aktuellen Auswahl.
            Hint(preview.Result,546,589,845,Ink,17,21);  // ↳ Zeigt den Hinweis zur aktuellen Auswahl.
        }  // ↳ Ende von CreditRules
    }  // ↳ Ende von CreditRules
    void RatePreview(Financing bank){  // ↳ Definiert die Aktion RatePreview
        var loan=bank.Loan;  // ↳ Initialisiert loan mit bank.Loan
        if(loan==null){  // ↳ Führt den Zweig aus, wenn loan==null
            T("Ein Darlehen für deinen Hof",546,207,835,26,Ink,false,true);  // ↳ Zeichnet den Text „Ein Darlehen für deinen Hof“
            if(bank.Rules.Risk==CreditRisk.Off||bank.NextApplication>F.Day){  // ↳ Führt den Zweig aus, wenn bank.Rules.Risk==CreditRisk.Off||bank…
                Hint(V.FinancePlan(CreditAction.Borrow).Reason,546,278,815,Fade,19,26);  // ↳ Ruft Hint auf
                Button(546,352,273,48,"Regeln öffnen",()=>FinanceSection(FinanceView.Rules),true);return;  // ↳ Bietet „Regeln öffnen“ als Aktion an
            }  // ↳ Ende von Bedingung bank.Rules.Risk==CreditRisk…
            decimal limit=V.CreditLimit();  // ↳ Initialisiert limit mit V.CreditLimit()
            T($"Rahmen {Euro.Show(limit)}   ·   Basis plus halber Warenumsatz der letzten 14 abgeschlossenen Tage",546,251,889,17,Green);  // ↳ Ruft T auf
            bool valid=MeasureField("credit.amount",546,281,449,creditAmount,5,limit,Unit.Euro,  // ↳ Initialisiert valid mit MeasureField("credit.amount",546,281,449…
                value=>{creditAmount=value;contract=null;},"Auszahlung. Eine offene Finanzierung je Hof.");  // ↳ Übergibt value=>{creditAmount=value;contract=null;}
            for(int i=0;i<3;i++){  // ↳ Wiederholt den Schritt, solange i<3
                int n=2<<i;  // ↳ Initialisiert n mit 2<<i
                ChoiceButton(1024+134*i,281,126,37,n+" Wochen",()=>{creditWeeks=n;contract=null;},creditWeeks==n,size:16);  // ↳ Ruft ChoiceButton auf
            }  // ↳ Ende von Zählschleife
            if(!valid){T("Bitte 5,00 € bis "+Euro.Show(limit)+" mit maximal zwei Nachkommastellen eingeben.",546,395,854,18,Rust);return;}  // ↳ Führt den Zweig aus, wenn !valid
            var draft=V.FinancePlan(CreditAction.Borrow,creditAmount,creditWeeks);  // ↳ Initialisiert draft mit V.FinancePlan(CreditAction.Borrow…
            if(!draft.Ok){Hint(draft.Reason,546,365,820,Rust,19,24);return;}  // ↳ Führt den Zweig aus, wenn !draft.Ok
            ScheduleRows(draft.After.Loan!);  // ↳ Ruft ScheduleRows mit draft.After.Loan! auf
            T($"Kasse danach {Euro.Show(draft.AfterCash)}     ·     Rückzahlung gesamt {Euro.Show(creditAmount+draft.FutureInterest)}",546,681,875,19,Green);  // ↳ Ruft T auf
            // Zwei Stufen an einer Stelle: erst prüfen, dann verbindlich bestätigen.
            FaceButton(contract==draft?FaceRole.Confirm:FaceRole.Primary,new(546,720,363,51),contract==draft?"Kredit verbindlich aufnehmen":"Angebot prüfen",()=>{  // ↳ Ruft FaceButton auf
                if(contract!=draft){contract=draft;return;}  // ↳ Führt den Zweig aus, wenn contract!=draft
                if(App.Act(V.AcceptFinance(draft),true))FinanceSection(FinanceView.Plan);  // ↳ Ruft FinanceSection mit FinanceView.Plan auf, falls App.Act(V.AcceptFinance(draft),true)
            },false,true,18,null,contract==draft?"Zahlt den Betrag aus und startet den Ratenplan.":"Zeigt die Bedingungen. Noch keine Buchung.");  // ↳ Ende von anonyme Funktion
            if(contract!=null)CancelButton(929,720,171,51,"Abbrechen",()=>contract=null);  // ↳ Ruft CancelButton auf, falls contract!=null
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung loan==null
        T(loan.Crisis==0?"Dein laufender Kredit":"Sanierung läuft",546,207,805,26,Ink,false,true);  // ↳ Ruft T auf
        var actions=new[]{CreditAction.Instalment,CreditAction.Settle,CreditAction.Defer,CreditAction.Extend};  // ↳ Initialisiert actions mit new[]{CreditAction.Instalment,CreditAction…
        string[] labels=["Rate prüfen","Ablösen","Stunden","Strecken"];  // ↳ Initialisiert labels mit ["Rate prüfen","Ablösen","Stunden"…
        for(int i=0;i<actions.Length;i++){  // ↳ Wiederholt den Schritt, solange i<actions.Length
            var a=actions[i];  // ↳ Initialisiert a mit actions[i]
            ChoiceButton(546+i*219,244,208,46,labels[i],()=>{contract=V.FinancePlan(a);repayPage=0;},contract?.Action==a,size:17);  // ↳ Ruft ChoiceButton auf
        }  // ↳ Ende von Zählschleife
        var preview=contract is {Ok:true}?contract.After.Loan:loan;  // ↳ Initialisiert preview mit je nach contract is {Ok:true} entweder contract.After… oder loan
        if(preview is {Crisis:0})ScheduleRows(preview);  // ↳ Ruft ScheduleRows mit preview auf, falls preview is {Crisis:0}
        else if(preview!=null)Hint($"Noch {Euro.Show(preview.Balance)} offen. Zinsen gestoppt. Über 8,00 € wird jeden Abend die Hälfte abgeschöpft. Eine vollständige Ablösung ist freiwillig.",546,377,846,Ink,20,29);  // ↳ Sonst gilt die Bedingung preview!=null
        else T("Nach Bestätigung endet dieser Vertrag.",546,413,811,23,Green);  // ↳ Führt den Alternativzweig aus
        if(contract is not {Ok:true} plan){  // ↳ Führt den Zweig aus, wenn contract is not {Ok:true} plan
            Hint(contract?.Reason??V.CreditWarning(true)??"Die Raten werden am Fälligkeitstag automatisch abgebucht. Wähle eine Option für die Vorschau.",546,685,864,contract==null?Green:Rust,18,25);return;  // ↳ Ruft Hint auf
        }  // ↳ Ende von Bedingung contract is not {Ok:true} plan
        T($"Jetzt zahlen {Euro.Show(-plan.Principal+plan.Charge)}   ·   Kasse danach {Euro.Show(plan.AfterCash)}   ·   Restzinsen {Euro.Show(plan.FutureInterest)}",546,678,849,18,Green);  // ↳ Ruft T auf
        ConfirmButton(546,719,316,49,"Änderung bestätigen",()=>{  // ↳ Ruft ConfirmButton auf
            if(App.Act(V.AcceptFinance(plan),true))FinanceSection(FinanceView.Plan);  // ↳ Ruft FinanceSection mit FinanceView.Plan auf, falls App.Act(V.AcceptFinance(plan),true)
        },true);  // ↳ Ende von anonyme Funktion
        CancelButton(879,719,201,49,"Abbrechen",()=>{contract=null;repayPage=0;});  // ↳ Ruft CancelButton auf
    }  // ↳ Ende von RatePreview
    void ScheduleRows(FarmLoan loan){  // ↳ Definiert die Aktion ScheduleRows
        var rows=loan.Schedule(F.Day).ToArray();  // ↳ Initialisiert rows mit ein Array aus loan.Schedule(F.Day)
        repayPage=Math.Min(repayPage,(rows.Length-1)/5);  // ↳ Setzt repayPage auf den kleineren Wert aus (repayPage,(rows.Length-1)/5)
        PageBar($"Zinsen {Euro.Show(rows.Sum(p=>p.Interest))}   ·   je 7 Tage {Measures.Number(loan.Rate*100,Unit.Percent)} % auf Restkapital",546,343,866,rows.Length,repayPage,5,n=>repayPage=n);  // ↳ Ruft PageBar auf
        string[] labels=["Fällig","Tilgung","Zins","Abbuchung"];  // ↳ Initialisiert labels mit ["Fällig","Tilgung","Zins","Abbuchung"]
        for(int i=0;i<4;i++)T(labels[i],546+i*217,406,199,17,Fade,false,false,i!=0);  // ↳ Wiederholt den Schritt, solange i<4
        int y=446;  // ↳ Initialisiert y mit 446
        foreach(var entry in rows.Skip(repayPage*5).Take(5)){  // ↳ Verarbeitet jedes entry aus rows.Skip(repayPage*5).Take(5)
            T($"Tag {entry.Day}"+(entry.Day<F.Day?" · offen":""),546,y,194,18,entry.Day<F.Day?Rust:Ink);  // ↳ Ruft T auf
            T(Euro.Show(entry.Principal),763,y,199,18,Ink,false,false,true);  // ↳ Ruft T auf
            T(Euro.Show(entry.Interest),980,y,199,18,Ink,false,false,true);  // ↳ Ruft T auf
            T(Euro.Show(entry.Total),1197,y,199,18,Green,false,true,true);  // ↳ Ruft T auf
            y+=41;  // ↳ Ergänzt y um 41
        }  // ↳ Ende von Schleife über rows.Skip(repayPage*5).Take…
    }  // ↳ Ende von ScheduleRows

    int coverClaims;  // ↳ Legt coverClaims vom Typ int an
    // Read by the client probe: the insurance page is open and lists this many claims.
    internal (bool Open,int Claims) CoverView=>(App.Panel=="ledger"&&reviewTab==3&&financeView==FinanceView.Cover,coverClaims);  // ↳ CoverView liefert (App.Panel=="ledger"&&reviewTab=…
    void CoverPage(){  // ↳ Definiert die Aktion CoverPage
        var c=V.Cover;  // ↳ Initialisiert c mit V.Cover
        coverClaims=0;  // ↳ Setzt coverClaims auf 0
        T("Ernteversicherung gegen Trockenheit und Staunässe",546,208,875,26,Ink,false,true);  // ↳ Zeichnet den Text „Ernteversicherung gegen Trockenheit und Staunässe“
        Hint($"Freiwillig. Versichert sind Beete im Freiland, die du nach Vertragsbeginn säst. Der Beitrag je Nacht ist ein Anteil am Grundpreis der geplanten Ernte, gegen Staunässe je nach Boden und Drainage. Nach der Ernte erstattet die Police {Measures.Number(CropCover.Share*100,Unit.Percent)} % des belegten Schadens durch Trockenheit oder Fäulnis zum Grundpreis.",546,251,850,Fade,17,23);  // ↳ Ruft Hint auf
        string state=c is {Running:true}?$"Police seit Tag {c.Since}   ·   {V.CoveredBeds} {(V.CoveredBeds==1?"Beet":"Beete")} versichert":  // ↳ Initialisiert state mit je nach c is {Running:true} entweder $"Police seit Tag… oder c is {Ended:>0}?$…
            c is {Ended:>0}?$"Police beendet an Tag {c.Ended}":"Keine Police";  // ↳ Ergänzt den Wert für state
        T(state,546,348,846,20,c is {Running:true}?Green:Ink);  // ↳ Ruft T auf
        string[] labels=["Beitrag","Heute Nacht","Beiträge gesamt","Erstattet gesamt"];  // ↳ Initialisiert labels mit ["Beitrag","Heute Nacht","Beiträge gesamt"…
        string[] values=[V.CoverRates(),Euro.Show(V.CoverTonight),Euro.Show(c?.Premiums??0),Euro.Show(c?.Claims??0)];  // ↳ Initialisiert values mit [V.CoverRates(),Euro.Show(V.CoverTonight)…
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            T(labels[i],546+i*217,393,199,16,Fade);  // ↳ Ruft T auf
            T(values[i],546+i*217,423,199,i==0?16:19,Ink);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
        T(c is {Cases:>0}?$"SCHADENSBELEGE   ·   {c.Cases} {(c.Cases==1?"Fall":"Fälle")}":"SCHADENSBELEGE",546,474,846,15,Ochre);  // ↳ Ruft T auf
        int y=505;  // ↳ Initialisiert y mit 505
        if(c is not {Recent.Count:>0})Hint("Noch kein Schaden belegt. Er entsteht, wenn ein versichertes Beet in trockenen Tagen nicht genug Wasser bekommt oder bei Dauerregen im Wasser steht. Die Ernte zeigt ihn mit fehlenden Stück und geringerer Güte.",546,y,850,Ink,17,23);  // ↳ Ruft Hint auf, falls c is not {Recent.Count:>0}
        else foreach(var claim in c.Recent.AsEnumerable().Reverse().Take(3)){  // ↳ Führt den Alternativzweig aus
            Hint(V.ExplainClaim(claim),546,y,850,Ink,17,23);  // ↳ Ruft Hint auf
            y+=58;coverClaims++;  // ↳ Ergänzt y um 58
        }  // ↳ Ende von Schleife über c.Recent.AsEnumerable()…
        if(c is {Running:true})Button(546,702,330,47,"Police beenden",()=>App.Act(V.EndCover(),true),  // ↳ Bietet „Police beenden“ als Aktion an, falls c is {Running:true}
            advice:"Beiträge und Erstattungen enden ab heute Nacht. Ein neuer Vertrag gilt nur für neue Aussaaten.");  // ↳ Übergibt "Beiträge und Erstattungen enden ab heute…
        else ConfirmButton(546,702,330,47,"Police abschließen",()=>App.Act(V.TakeCover(),true),blocked:V.CoverBlock(),primary:true);  // ↳ Führt den Alternativzweig aus
        T($"Trockenperioden {Valley.DryRuleNames[V.DryRule]}   ·   Dauerregen {Valley.DryRuleNames[V.WetRule]}",890,727,500,17,Fade);  // ↳ Ruft T auf
    }  // ↳ Ende von CoverPage

    void PartsOffers(){  // ↳ Definiert die Aktion PartsOffers
        var available=S.Sites.Where(Valley.Recoverable).OrderBy(b=>b.Id).ToArray();  // ↳ Initialisiert available mit ein Array aus S.Sites.Where(Valley.Recoverable).OrderBy…
        T("Bauteile im Dorf verkaufen",546,208,875,26,Ink,false,true);  // ↳ Zeichnet den Text „Bauteile im Dorf verkaufen“
        Hint("Ein Verkauf baut das Objekt sofort ab. Der Haushalt bezahlt aus seinem Einkaufsbudget. Bepflanzte Beete und belegte Räume sind geschützt.",546,251,843,Fade,17,23);  // ↳ Ruft Hint auf
        if(available.Length==0){Hint("Noch keine passenden Aufbauten. Später kannst du unter anderem Leuchten, Schuppen und Hofstände verwerten.",546,352,760,Green,19,26);return;}  // ↳ Führt den Zweig aus, wenn available.Length==0
        partsPage=Math.Min(partsPage,(available.Length-1)/5);  // ↳ Setzt partsPage auf den kleineren Wert aus (partsPage,(available.Length-1)/5)
        PageBar("Eigene Aufbauten",546,312,866,available.Length,partsPage,5,n=>{partsPage=n;chosenOffer=null;});  // ↳ Ruft PageBar auf
        int y=359;  // ↳ Initialisiert y mit 359
        foreach(var b in available.Skip(5*partsPage).Take(5)){  // ↳ Verarbeitet jedes b aus available.Skip(5*partsPage).Take(5)
            var offer=V.Buyback(b.Id);  // ↳ Initialisiert offer mit V.Buyback(b.Id)
            T(b.Spec.Name+"  № "+b.Id,546,y+22,243,18,Ink);  // ↳ Ruft T auf
            Button(797,y,138,41,"Ansehen",()=>App.Inspect(b.Id,true),size:16,control:"Aufbau "+b.Id);  // ↳ Bietet „Ansehen“ als Aktion an
            if(!offer.Ok)Hint(offer.Reason,950,y+10,455,Rust,16,19);  // ↳ Ruft Hint auf, falls !offer.Ok
            else ChoiceButton(949,y,461,41,$"{V.Owner(offer.Buyer)} bietet {Euro.Show(offer.Price)}",()=>chosenOffer=offer,  // ↳ Führt den Alternativzweig aus
                chosenOffer==offer,size:17,control:"Restwert "+b.Id);  // ↳ Übergibt chosenOffer==offer
            y+=54;  // ↳ Ergänzt y um 54
        }  // ↳ Ende von Schleife über available.Skip(5*partsPage)…
        if(chosenOffer is not {} choice)return;  // ↳ Beendet den Aufruf, falls chosenOffer is not {} choice
        T($"{choice.Asset!.Spec.Name}  № {choice.Site} entfernen    ·    Kasse danach {Euro.Show(choice.Cash+choice.Price)}",546,663,862,20,Rust);  // ↳ Ruft T auf
        Button(546,709,328,52,"Abbauen und verkaufen",()=>{  // ↳ Bietet „Abbauen und verkaufen“ als Aktion an
            if(App.Act(V.SellParts(choice),true))FinanceSection(FinanceView.Sell);  // ↳ Ruft FinanceSection mit FinanceView.Sell auf, falls App.Act(V.SellParts(choice),true)
            else chosenOffer=null;  // ↳ Führt den Alternativzweig aus
        },true);  // ↳ Ende von anonyme Funktion
        Button(895,709,182,52,"Behalten",()=>chosenOffer=null);  // ↳ Bietet „Behalten“ als Aktion an
    }  // ↳ Ende von PartsOffers
}  // ↳ Ende von Hud
