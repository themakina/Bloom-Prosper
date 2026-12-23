using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    enum FinanceView { Plan, Rules, Sell, Cover, Cash, Takeover, Taxes }  // ↳ Der Kassenstand ist eine eigene lesende Ansicht, Hofübergabe und Steuern sind seine Unterseiten.
    FinanceView financeView,cashOrigin;  // ↳ Merkt den Reiter, dessen Vorschau beim Blick auf den Kassenstand erhalten bleibt.
    bool showClaims,includeFrost;  // ↳ Trennt die Belege von Abschluss und Kündigung der Police.
    decimal creditAmount=15;  // ↳ Initialisiert creditAmount mit 15
    int creditWeeks=4,repayPage,partsPage;  // ↳ Legt creditWeeks, repayPage, partsPage vom Typ int an
    MoneyRules terms=new();  // ↳ Initialisiert terms mit eine neue Instanz mit ()
    CreditPlan? contract;  // ↳ Legt contract vom Typ CreditPlan? an
    SalvageOffer? chosenOffer;  // ↳ Legt chosenOffer vom Typ SalvageOffer? an
    internal string CashEstimate {get;private set;}="";  // ↳ Die Spielprobe liest die tatsächlich angezeigte Schätzung.
    internal string CashHint {get;private set;}="";  // ↳ Die Spielprobe liest den Satz unter dem Kassenstand.
    internal readonly List<(string Name,decimal Value)> NightRows=[];  // ↳ Posten der Schätzung „Heute Nacht“ im letzten Bild, die Spielprobe liest sie. Behält ihre Größe von Bild zu Bild.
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
        financeView=view;terms=V.Bank.Rules;showClaims=includeFrost=false;  // ↳ Öffnet die gewählte Seite mit den aktuellen Regeln und der Police vor den Belegen.
        contract=null;chosenOffer=null;repayPage=partsPage=claimPage=0;  // ↳ Verwirft alte Angebote und setzt die drei Seitenzähler zurück.
        creditAmount=Math.Clamp(creditAmount,5,Math.Max(5,V.CreditLimit()));  // ↳ Setzt creditAmount auf den begrenzten Wert aus (creditAmount,5,Math.Max(5,V.CreditLimit()…
        cooling=V.ForecastNight().Cost;  // ↳ Setzt cooling auf V.ForecastNight().Cost
        cashReview=null;nightReview=null;  // ↳ Setzt cashReview auf null
    }  // ↳ Ende von FinanceSection
    void FinanceTab(FinanceView view){  // ↳ Beim Nachschlagen und Zurückkehren bleibt die unterbrochene Auswahl bestehen.
        if(view==financeView)return;  // ↳ Ein Klick auf den offenen Reiter verwirft keinen Entwurf.
        if(view==FinanceView.Cash){cashOrigin=financeView;financeView=view;}  // ↳ Hält auch den gewählten Ratenplan und die Regelvorschau fest.
        else if(financeView==FinanceView.Cash&&view==cashOrigin)financeView=view;  // ↳ Die Ansicht allein bestätigt weder Kredit noch Verkauf.
        else FinanceSection(view);  // ↳ Beim Wechsel zu einer anderen Aufgabe endet die Vorschau wie bisher.
    }  // ↳ Ende von FinanceTab
    void FinanceWindow(){  // ↳ Legt die Hofkasse am rechten Rand ab und lässt die Karte links frei.
        EndBlock();  // ↳ Beendet die mittige Ausrichtung des Hofbuchs vor der ersten Schaltfläche.
        BeginBlock(new(ScreenSize.X-1496-30,CentreOffset.Y));  // ↳ Die rechte Fensterkante bei 1496 hält auch im Breitbild 30 Punkte Abstand.
        Modal(516,10,980,800,$"{S.Village}     /     Tag {F.Day}     /     Pause","Hofkasse");  // ↳ Hält unter der Kasse Platz für Meldungen und die Hilfe frei.
        ReturnButton(1134,18);  // ↳ Behält den Rückweg zur aufrufenden Detailseite oberhalb der Beträge.
        void Tab(int x,int width,string name,FinanceView section)=>  // ↳ Gibt längeren Beschriftungen mehr Raum.
            TabButton(x,125,width,43,name,()=>FinanceTab(section),section==financeView||section==FinanceView.Cash&&financeView is FinanceView.Takeover or FinanceView.Taxes,size:16);  // ↳ Hofübergabe und Steuern liegen unter dem Kassenstand.
        Tab(546,146,"Kassenstand",FinanceView.Cash);  // ↳ Stellt Kreditstand und Nachtkosten nebeneinander.
        Tab(698,126,"Ratenplan",FinanceView.Plan);  // ↳ Zeigt das Angebot oder den laufenden Vertrag.
        Tab(830,163,"Bauteilverkauf",FinanceView.Sell);  // ↳ Öffnet die Restwertangebote.
        Tab(999,153,"Kreditregeln",FinanceView.Rules);  // ↳ Behält den Einstieg für Höfe ohne Kreditrahmen.
        Tab(1158,163,"Versicherung",FinanceView.Cover);  // ↳ Führt zu Police und Belegen.
        LinkButton(1327,125,139,43,"Zum Hofbuch",()=>OpenReview(0),size:16);  // ↳ Führt ins übergeordnete Hofbuch.
        var bank=V.Bank;  // ↳ Liest den gebuchten Kreditstand unabhängig von Entwürfen.
        var loan=bank.Loan;  // ↳ Nur die laufende Finanzierung ist für heute Nacht relevant.
        var (wages,_,risk,premium)=V.EveningCosts(cooling);  // ↳ Offene Löhne, Vertragsstrafe nach Löhnen und Kühlung, Police auch nach Abschluss oder Kündigung, wie in „Heute am Hof“ (BP-071.10).
        decimal after=F.Money-wages-cooling-risk-premium;  // ↳ Zieht Löhne, geschätzte Kühlung, Strafe und Beitrag vor der Rate ab. Bis zum 23.12. fehlten die Löhne.
        var (rescue,need)=V.RecoveryEvening(after);  // ↳ In der Sanierung Rate und Bedarf des Abends aus dem Kern, wie die Bank sie bucht (BP-072.06).
        decimal payment=loan==null||loan.Due>F.Day?0:loan.Crisis==0?loan.Next.Total:rescue;  // ↳ Berücksichtigt nur heute fällige Zahlungen, in der Sanierung die Hälfte über 8,00 €.
        decimal tax=V.TaxTonight;  // ↳ Heute fällige Steuern und Zuschläge, das Finanzamt kommt nach der Rate (BP-071.10).
        bool shortfall=payment+tax>after||after<0||after<need;  // ↳ In der Sanierung auch, wenn der Schutzbetrag Steuern oder am letzten Abend die Rate verhindert. Bis zum 23.12. stand dort Restkasse.
        string label=shortfall?"Fehlbetrag":"Restkasse";  // ↳ Zeigt einen ungedeckten Betrag ausdrücklich als Fehlbetrag.
        decimal balance=shortfall&&need>0?need-after:Math.Abs(after-payment-tax);  // ↳ In der Sanierung fehlt, was bis zum Bedarf des Abends fehlt, wie im Ruhefenster.
        T($"Verfügbar   {Euro.Show(F.Money)}",768,82,306,18,Ink);  // ↳ Lässt die heutige Kasse auf allen Reitern sichtbar.
        CashEstimate=$"{label} geschätzt   {Euro.Show(balance)}";  // ↳ Zeigt sowohl Restkasse als auch Fehlbetrag mit Centwert.
        T(CashEstimate,1080,82,330,17,shortfall?Rust:Green,false,false,true);  // ↳ Warnt vor einer Lücke, bevor der Spieler eine Zahlung bestätigt. Endet zehn Punkte vor dem Schließen bei 1420, lange Beträge werden kleiner statt darunter zu laufen.
        switch(financeView){  // ↳ Baut nur die sichtbare Seite auf.
            case FinanceView.Cash:CashPosition(bank,premium,payment,label,balance,shortfall,risk);break;  // ↳ Erklärt die Kopfbeträge ohne Buchung.
            case FinanceView.Rules:CreditRules(bank);break;  // ↳ Zeigt Kreditregeln und Rückzahlungsbeispiel.
            case FinanceView.Plan:RatePreview(bank);break;  // ↳ Öffnet den Ratenplan.
            case FinanceView.Sell:PartsOffers();break;  // ↳ Öffnet den Bauteilverkauf.
            case FinanceView.Cover:CoverPage();break;  // ↳ Öffnet die Versicherungsseiten.
            case FinanceView.Takeover:TakeoverPage();break;  // ↳ Gegenüberstellung und Bestätigung der Hofübergabe (BP-072.04).
            case FinanceView.Taxes:TaxPage();break;  // ↳ Steuerpflicht, Erklärung und Bescheid (BP-071.10).
        }  // ↳ Ende der Seitenwahl
        EndBlock();  // ↳ Überträgt die Trefferflächen einschließlich Betrag und Schaltern an den rechten Rand.
        BeginBlock(CentreOffset);  // ↳ Meldungen und Hilfe bleiben zentriert.
    }  // ↳ Ende von FinanceWindow

    void CashPosition(Financing bank,decimal premium,decimal payment,string label,decimal balance,bool shortfall,decimal risk){  // ↳ Vergleicht gebuchte Werte mit der erwarteten Nacht.
        decimal tax=V.TaxTonight;  // ↳ Dieselben Steuern des Abends wie im Kopf, die Signatur bleibt wie im Methodenvergleich (BP-071.10).
        T("Kassenstand und nächste Zahlungen",546,210,910,27,Ink,false,true);  // ↳ Ordnet die beiden Übersichten zeitlich ein.
        Box(546,257,450,335,Pine,18);  // ↳ Fasst die bereits gebuchten Finanzwerte zusammen.
        Box(1016,257,450,335,Pine,18);  // ↳ Trennt die Schätzung vom tatsächlichen Stand.
        void Row(int x,int y,string name,decimal value){  // ↳ Richtet die Geldbeträge beider Spalten rechtsbündig aus.
            if(x==1041)NightRows.Add((name,value));  // ↳ Merkt die Posten der rechten Spalte in ihrer Reihenfolge.
            T(name,x,y,185,17,Sub);  // ↳ Benennt den Posten.
            T(Euro.Show(value),x+188,y,212,18,Milk,false,false,true);  // ↳ Zeigt auch große Kassenwerte mit Centbetrag.
        }  // ↳ Ende von Row
        T("KREDIT UND FONDS",571,302,400,17,Ochre);  // ↳ Trennt Kreditbeträge vom verfügbaren Bargeld im Kopf.
        Row(571,365,"Restkapital",bank.Loan?.Principal??0);  // ↳ Zeigt das noch offene Kapital.
        Row(571,420,"Bezahlte Zinsen",bank.Interest);  // ↳ Nennt die bislang gezahlten Zinsen.
        Row(571,475,"Getilgt",bank.Repaid);  // ↳ Zeigt die bisherigen Tilgungen.
        Row(571,544,"Freier Fonds",bank.Funds);  // ↳ Nennt die verfügbaren Mittel des Fonds.
        T("HEUTE NACHT   ·   SCHÄTZUNG",1041,302,400,17,Ochre);  // ↳ Kennzeichnet die Beträge als Vorausschau.
        NightRows.Clear();  // ↳ Jedes Bild zählt die Posten neu.
        decimal wages=V.EveningCosts(cooling).Wages;  // ↳ Offene Löhne von heute wie im Kopf, die Signatur bleibt.
        bool taxed=V.Taxes!=null,paid=wages>0;int rows=3+(taxed?1:0)+(paid?1:0);  // ↳ Steuerbuch und offene Löhne bringen je eine Zeile.
        int step=rows switch{3=>55,4=>46,_=>39},top=rows switch{3=>365,4=>354,_=>346};  // ↳ Drei und vier Zeilen wie bisher, fünf rücken enger bis vor die Restkasse.
        if(paid)Row(1041,top,"Löhne",wages);  // ↳ Schichten von heute, die noch nicht gebucht sind, zuerst wie am Abend.
        int at=paid?top+step:top;  // ↳ Die übrigen Zeilen folgen darunter.
        Row(1041,at,"Kühlung",cooling);  // ↳ Zeigt die Kosten der geplanten Kühlung.
        Row(1041,at+step,"Versicherung",premium);  // ↳ Nennt den Beitrag der aktuellen Police.
        Row(1041,at+2*step,bank.Loan?.Crisis>0?"Sanierung":"Fällige Rate",payment);  // ↳ Erklärt den heute fälligen Kreditanteil.
        if(taxed)Row(1041,at+3*step,"Steuern",tax);  // ↳ Vorauszahlung, Nachzahlung und Zuschläge des Abends (BP-071.10).
        Row(1041,544,label,balance);  // ↳ Übernimmt Restkasse oder Fehlbetrag aus dem Kopf.
        bool crisis=bank.Loan is {Crisis:>0},last=crisis&&V.ClosingDay()==F.Day&&payment==0;  // ↳ In der Sanierung endet der Hof am letzten Abend ohne einen Cent Rate (BP-072.06).
        CashHint=risk>0?$"Bei heutigem Vorrat sind {Euro.Show(risk)} Vertragsstrafe eingerechnet. Mögliche Erlöse aus einer Teilabholung bleiben offen.":  // ↳ Erklärt den bedingten Abzug ohne automatische Buchung.
            premium>0&&F.Money<wages+cooling+premium?"Der Beitrag ist nicht gedeckt. Die Police endet heute Nacht ohne Schulden.":  // ↳ Nach Löhnen und Kühlung reicht es nicht für den Beitrag.
            shortfall&&last?$"Heute ist der letzte Abend ohne Sanierungsrate. Bleibt nach den Zahlungen davor kein Cent über {Euro.Show(Financing.ProtectedCash)}, endet der Hof. Verkaufe Ware oder biete Bauteile an.":  // ↳ Bis zum 23.12. stand hier Restkasse in Grün.
            shortfall&&(crisis&&tax>0||tax>0&&balance<=tax)?  // ↳ In der Sanierung nimmt die Bank immer ihre Hälfte, offen bleiben dann die Steuern. Sonst ist die Rate gedeckt, die Steuern nicht: der Fehlbetrag ist höchstens so groß wie die Steuern.
            "Die Steuern bleiben offen und werden an den nächsten Abenden eingezogen. Auf offene Steuern fällt je angefangenen Monat 1 % Säumniszuschlag an.":shortfall?"Die Rate bleibt offen. Verkaufe Ware, prüfe die Laufzeit oder biete Bauteile an.":  // ↳ Unterscheidet einen fehlenden Beitrag von einer offenen Rate.
            paid?"Ohne weitere Käufe und Einnahmen. Löhne, Kühlung und Versicherung werden zuerst abgerechnet.":"Ohne weitere Käufe und Einnahmen. Kühlung und Versicherung werden zuerst abgerechnet.";  // ↳ Erläutert die Grenzen der Schätzung, offene Löhne gehen am Abend zuerst ab.
        Hint(CashHint,546,635,910,risk>0||shortfall?Rust:Fade,18,24);  // ↳ Strafe und Fehlbetrag in Rost, sonst die Grenzen der Schätzung.
        Button(546,714,212,48,"Vorräte",()=>App.Open("supply"));  // ↳ Öffnet den verfügbaren Bestand.
        Button(774,714,212,48,"Kühlkosten",()=>OpenReview(2));  // ↳ Führt zur Nachtplanung im Hofbuch.
        Button(1002,714,212,48,"Hofübergabe",OpenTakeover,advice:"Stellt Leitung, Eigentum, Kasse und Verpflichtungen vor einer Übergabe gegenüber. Noch keine Änderung.");  // ↳ Führt zur Übergabe der Hofleitung.
        Button(1230,714,212,48,"Steuern",OpenTaxes,advice:"Steuerpflicht, Vorauszahlungen, Erklärung und Bescheid. Noch keine Änderung.");  // ↳ Führt zur Seite der Steuern (BP-071.10).
    }  // ↳ Ende von CashPosition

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
        var stage=V.Restructuring();  // ↳ In der letzten Woche ist eine gezielte Umstellung möglich.
        T(stage!=null?"Restrukturierung":loan.Crisis==0?"Dein laufender Kredit":"Sanierung läuft",546,207,805,26,Ink,false,true);  // ↳ Ruft T auf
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
        if(stage!=null&&contract==null){  // ↳ Während einer Ablösevorschau gelten nur deren eigene Bedingungen.
            T($"Letzter Abend ohne Rate · Tag {stage.Deadline}",546,486,843,20,Ink,false,true);  // ↳ Der Termin gehört zur gewählten Betriebsregel.
            T(stage.Payment>0?$"Heute bei gleicher Kasse · {Euro.Show(stage.Payment)} Rate":$"Für die kleinste Rate fehlen {Euro.Show(stage.Shortfall)} in der Kasse.",546,523,842,18,stage.Payment>0?Green:Rust);  // ↳ Nur der aktuell gedeckte Betrag ist erreichbar.
            Button(546,550,370,47,"Bauteilverkauf prüfen",()=>FinanceSection(FinanceView.Sell),size:17,control:"Restrukturierung prüfen",advice:"Angebote und Abendrate vergleichen. Erst der bestätigte Verkauf baut ein Objekt ab.");  // ↳ Kein automatischer Verkauf.
        }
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

    int coverClaims,claimPage;  // ↳ Zählt die sichtbaren Fälle und die Seite der gespeicherten Schadensbelege.
    const int ClaimsPerPage=3;  // ↳ Hält auch für mehrzeilige Erklärungen genug Platz vor.
    internal (bool Open,int Claims) CoverView=>(App.Panel=="ledger"&&reviewTab==3&&financeView==FinanceView.Cover,coverClaims);  // ↳ CoverView liefert (App.Panel=="ledger"&&reviewTab=…
    void CoverPage(){  // ↳ Definiert die Aktion CoverPage
        var c=V.Cover;  // ↳ Initialisiert c mit V.Cover
        coverClaims=0;  // ↳ Setzt coverClaims auf 0
        TabButton(546,193,166,43,"Police",()=>showClaims=false,!showClaims);  // ↳ Zeigt Vertragsbedingungen und die verfügbare Aktion.
        TabButton(723,193,235,43,"Schadensbelege",()=>showClaims=true,showClaims);  // ↳ Trennt die Belege von der Schaltfläche zum Beenden.
        string state=c is {Running:true}?$"Police seit Tag {c.Since}   ·   {V.CoveredBeds} {(V.CoveredBeds==1?"Beet":"Beete")} versichert":  // ↳ Hält den Versicherungsstand auf beiden Seiten sichtbar.
            c is {Ended:>0}?$"Police beendet an Tag {c.Ended}":"Keine Police";  // ↳ Unterscheidet beendete und fehlende Verträge.
        T(state,976,214,484,17,c is {Running:true}?Green:Ink,false,false,true);  // ↳ Nennt die Laufzeit neben den beiden Reitern.
        string[] labels=["Beitrag","Heute Nacht","Beiträge gesamt","Erstattet gesamt"];  // ↳ Trennt Satz, nächste Zahlung und bisherige Beträge.
        string[] values=[V.CoverRates(),Euro.Show(V.CoverTonight),Euro.Show(c?.Premiums??0),Euro.Show(c?.Claims??0)];  // ↳ Liest die gebuchten Versicherungswerte.
        for(int i=0;i<4;i++){  // ↳ Hält beide Ansichten der Police vergleichbar.
            T(labels[i],546+i*230,288,221,16,Fade);  // ↳ Beschriftet die jeweilige Summe.
            T(values[i],546+i*230,321,221,i==0?16:19,Ink);  // ↳ Zeigt Rate oder Betrag.
        }  // ↳ Ende der Versicherungswerte
        if(showClaims){  // ↳ Der Belegblick ermöglicht keine Vertragsänderung.
            int stored=c?.Recent.Count??0;  // ↳ Trennt die gespeicherten Einzelbelege von der Gesamtzahl aller Schäden.
            claimPage=Math.Min(claimPage,Math.Max(0,stored-1)/ClaimsPerPage);  // ↳ Verhindert leere Folgeseiten.
            PageBar("Schadensbelege",546,375,910,stored,claimPage,ClaimsPerPage,n=>claimPage=n);  // ↳ Erreicht über die gemeinsame Seitenauswahl jeden gespeicherten Fall.
            if(c is {Cases:>0})T($"{c.Cases} {(c.Cases==1?"Fall":"Fälle")} insgesamt   ·   {stored} gespeichert",796,391,490,16,Fade);  // ↳ Die Summen oben umfassen auch ältere Fälle ohne Einzelbeleg.
            if(c is not {Recent.Count:>0})Hint("Noch kein Schaden belegt. Bei der letzten Teilernte siehst du hier den Grund, fehlende Stücke, Güteverlust und Erstattung.",546,460,900,Ink,18,25);  // ↳ Erklärt, wann die ersten Belege erscheinen.
            else foreach(var claim in c.Recent.AsEnumerable().Reverse().Skip(claimPage*ClaimsPerPage).Take(ClaimsPerPage)){  // ↳ Beginnt mit dem neuesten Schaden und zeigt pro Seite bis zu drei Fälle.
                Hint(V.ExplainClaim(claim),546,455+105*coverClaims,910,Ink,17,24);  // ↳ Reserviert je Fall Platz für vier Zeilen.
                coverClaims++;  // ↳ Zählt nur tatsächlich sichtbare Belege.
            }  // ↳ Ende der Belegliste
            return;  // ↳ Verhindert die gleichzeitige Anzeige von Belegen und Kündigung.
        }  // ↳ Ende der Belegansicht
        bool active=c is {Running:true};  // ↳ Keine Wahl anbieten, solange eine Police läuft.
        string title=!active?"Freilandbeete versichern":c!.Frost?"Ernteversicherung mit Spätfrost":"Ernteversicherung ohne Spätfrost";  // ↳ Zeigt alten Höfen den tatsächlichen Schutz.
        T(title,546,391,900,24,Ink,false,true);  // ↳ Benennt die gewählte Deckung über dem Beitrag.
        Hint($"Ab der Aussaat im Freiland. Die Grunddeckung ersetzt {Measures.Number(CropCover.Share*100,Unit.Percent)} % des Wertverlusts durch Trockenheit und Staunässe. Der Beitrag richtet sich nach Erntewert, Boden und Drainage. Hagel bleibt ausgeschlossen.",546,437,900,Ink,17,25);  // ↳ Erklärt Grundlage und Grenze der Zahlung.
        string frost=V.FrostRule==0?"Spätfrost ist ausgeschaltet.":$"Spätfrost ab dem zweiten Frühling · zusätzlich {Valley.CoverRule(V.FrostRule)} im Frühling";  // ↳ Nennt den Satz vor dem persönlichen Zu- oder Abschlag.
        T(active&&!c!.Frost?"Spätfrost ist in dieser Police nicht enthalten.":frost,546,543,900,17,Ink);  // ↳ Trennt den Zusatzschutz von der Grunddeckung.
        string tariff=V.CoverAdjustment switch{<0=>"10 % Rabatt · bisher ohne Erstattung",>0=>"10 % Zuschlag · Erstattungen über Beiträgen",_=>"Grundtarif"};  // ↳ Die Stufe ist bis zur Kündigung fest.
        T($"{tariff} bei Abschluss · ab 10 € Beiträgen zählt die bisherige Bilanz",546,582,900,16,Fade);  // ↳ Gibt die Mindesthöhe der gezahlten Beiträge an.
        T($"Trockenheit {Valley.DryRuleNames[V.DryRule]}   ·   Regen {Valley.DryRuleNames[V.WetRule]}   ·   Spätfrost {Valley.DryRuleNames[V.FrostRule]}",546,637,900,17,Ink);  // ↳ Zeigt auch abgeschaltete Regeln vor dem Kauf.
        if(c is {Running:true})Button(546,702,330,47,"Police beenden",()=>App.Act(V.EndCover(),true),  // ↳ Bietet bei aktiver Police die Kündigung an.
            advice:"Beiträge und Erstattungen enden ab heute Nacht. Ein neuer Vertrag gilt nur für neue Aussaaten.");  // ↳ Erklärt die Folgen einer Kündigung.
        else{  // ↳ Wahl vor der ersten Abbuchung.
            ChoiceButton(546,702,205,47,"Grunddeckung",()=>includeFrost=false,selected:!includeFrost,size:17,  // ↳ Die Tarifwahl schließt noch keine Police ab.
                advice:"Trockenheit und Staunässe für neu gesäte Freilandbeete.");  // ↳ Erläutert den bestehenden Grundtarif.
            ChoiceButton(761,702,230,47,"Mit Spätfrost",()=>includeFrost=true,selected:includeFrost,size:17,  // ↳ Der Aufpreis bleibt vor Abschluss sichtbar.
                advice:"Grunddeckung und Spätfrost. Kosten für Frost nur im Frühling ab Jahr zwei.");  // ↳ Keine doppelte Erstattung je Verlust.
            bool selectedFrost=includeFrost;  // ↳ Gebucht wird genau die am Knopf benannte Variante.
            ConfirmButton(1001,702,438,47,selectedFrost?"Mit Spätfrost abschließen":"Police abschließen",()=>{  // ↳ Ein einzelner bestätigender Abschluss je Ansicht.
                if(includeFrost!=selectedFrost)return;  // ↳ Nach einem Tarifwechsel erst die neu gezeichnete Bestätigung akzeptieren.
                var result=V.TakeCover(selectedFrost);  // ↳ Der Kern prüft die Bedingungen unmittelbar vor der Zusage erneut.
                if(result.Ok)includeFrost=false;  // ↳ Ein neuer Abschluss beginnt wieder ohne Zusatzkosten.
                App.Act(result,true);  // ↳ Meldet Abschluss oder konkreten Sperrgrund.
            },blocked:V.CoverBlock(selectedFrost),advice:"Ab der nächsten Aussaat auf dem Freiland. Jeder Verlust wird nur einmal erstattet.");  // ↳ Nur die gewählte Variante bestätigen.
        }  // ↳ Ende der Tarifwahl.
    }  // ↳ Ende von CoverPage

    void PartsOffers(){  // ↳ Definiert die Aktion PartsOffers
        PotWarning="";  // ↳ Ein Wechsel des Angebots löscht den bisherigen Verlusthinweis.
        bool current=false;  // ↳ Die Auswahl muss noch unter den gerade angezeigten, gültigen Angeboten sein.
        var available=S.Sites.Where(Valley.Recoverable).OrderBy(b=>b.Id).ToArray();  // ↳ Initialisiert available mit ein Array aus S.Sites.Where(Valley.Recoverable).OrderBy…
        T("Bauteile im Dorf verkaufen",546,208,875,26,Ink,false,true);  // ↳ Zeichnet den Text „Bauteile im Dorf verkaufen“
        Hint("Ein Verkauf baut das Objekt sofort ab. Der Haushalt bezahlt aus seinem Einkaufsbudget. Bepflanzte Beete und belegte Räume sind geschützt.",546,251,843,Fade,17,23);  // ↳ Ruft Hint auf
        if(available.Length==0){Hint("Noch keine passenden Aufbauten. Später kannst du unter anderem Leuchten, Schuppen und Hofstände verwerten.",546,352,760,Green,19,26);return;}  // ↳ Führt den Zweig aus, wenn available.Length==0
        partsPage=Math.Min(partsPage,(available.Length-1)/5);  // ↳ Setzt partsPage auf den kleineren Wert aus (partsPage,(available.Length-1)/5)
        PageBar("Eigene Aufbauten",546,312,866,available.Length,partsPage,5,n=>{partsPage=n;chosenOffer=null;});  // ↳ Ruft PageBar auf
        int y=359;  // ↳ Initialisiert y mit 359
        foreach(var b in available.Skip(5*partsPage).Take(5)){  // ↳ Verarbeitet jedes b aus available.Skip(5*partsPage).Take(5)
            var offer=V.Buyback(b.Id);  // ↳ Initialisiert offer mit V.Buyback(b.Id)
            if(offer.Ok&&chosenOffer==offer)current=true;  // ↳ Vergleicht Preis, Kasse, Käufer und jede betroffene Restmenge.
            T(b.Spec.Name+"  № "+b.Id,546,y+22,243,18,Ink);  // ↳ Ruft T auf
            LinkButton(797,y,138,41,"Ansehen",()=>App.Inspect(b.Id,true),size:16,control:"Aufbau "+b.Id);  // ↳ Verweis zum Aufbau wie „Ansehen“ in Hofübersicht und Tierhaltung, die Platte daneben bleibt der Verkauf (BP-105.05).
            if(!offer.Ok){  // ↳ Ohne Angebot steht der Grund, warum der Aufbau nicht verkauft werden kann.
                var (lines,shown)=Flow(offer.Reason,455,16,true);  // ↳ Gemeinsamer Umbruch wie bei Hint, ein Grad für alle Zeilen.
                float top=y+22-(lines.Count-1)*19/2f;  // ↳ Mitte des Grunds auf der Mitte der Zeile, eine Zeile steht so auf Höhe des Namens statt zwölf Pixel darüber (BP-105.06).
                for(int i=0;i<lines.Count;i++)T(lines[i],950,top+i*19,455,shown,Rust,exact:true);  // ↳ Zeichnet jede Zeile mit 19 Pixeln Abstand im Grad des Grunds.
            }  // ↳ Ende des Grunds.
            else ChoiceButton(949,y,461,41,$"{V.Owner(offer.Buyer)} bietet {Euro.Show(offer.Price)}",()=>chosenOffer=offer,  // ↳ Führt den Alternativzweig aus
                chosenOffer==offer,size:17,control:"Restwert "+b.Id);  // ↳ Übergibt chosenOffer==offer
            y+=54;  // ↳ Ergänzt y um 54
        }  // ↳ Ende von Schleife über available.Skip(5*partsPage)…
        if(chosenOffer is not {} choice)return;  // ↳ Beendet den Aufruf, falls chosenOffer is not {} choice
        if(!current){  // ↳ Keine veraltete Zahlung oder Verlustmenge zur Bestätigung anbieten.
            chosenOffer=null;T("Das Angebot hat sich geändert. Bitte erneut auswählen.",546,663,862,18,Rust);return;  // ↳ Das neue Angebot erfordert eine eigene Entscheidung.
        }  // ↳ Eine aktuelle Auswahl ist weiterhin unverbindlich.
        if(choice.Loss is {} loss){  // ↳ Dieselbe Folge wie beim Abbau auf der Küchenkarte.
            PotWarning=loss.Warning;  // ↳ Den Verlust niemals in den Verkaufserlös einrechnen.
            T($"{PotWarning} · {loss.Yield}",546,636,862,17,Rust);  // ↳ Auch bei fünf Angeboten noch oberhalb der Kassenwerte sichtbar.
        }  // ↳ Andere Aufbauten behalten ihre unveränderte Ansicht.
        T($"{choice.Asset!.Spec.Name}  № {choice.Site} entfernen    ·    Kasse danach {Euro.Show(choice.Cash+choice.Price)}",546,663,862,20,Rust);  // ↳ Ruft T auf
        if(V.Restructuring(choice) is {} after){  // ↳ Auch bei der Rücknahme die Abendwirkung des wirklichen Gebots prüfen.
            string effect=after.Shortfall>0?$"Weiter fehlen {Euro.Show(after.Shortfall)}":after.NewDeadline is int due?$"Nächste Frist · Tag {due}":"Kredit getilgt";  // ↳ Eine zu geringe Zahlung darf keine Rettung versprechen.
            T($"Bei gleicher Kasse heute Abend · Rate {Euro.Show(after.Payment)} · {effect}",546,691,865,16,after.Shortfall>0?Rust:Green);  // ↳ Zahlungsziel unter der ausdrücklichen Annahme konstanter Kasse.
        }
        Button(546,709,328,52,"Abbauen und verkaufen",()=>{  // ↳ Bietet „Abbauen und verkaufen“ als Aktion an
            if(App.Act(V.SellParts(choice),true))FinanceSection(FinanceView.Sell);  // ↳ Ruft FinanceSection mit FinanceView.Sell auf, falls App.Act(V.SellParts(choice),true)
            else chosenOffer=null;  // ↳ Führt den Alternativzweig aus
        },true,advice:choice.Loss?.Details);  // ↳ Rezept, Güte und Milliliter vor dem Verkaufen nachlesen.
        Button(895,709,182,52,"Behalten",()=>chosenOffer=null);  // ↳ Bietet „Behalten“ als Aktion an
    }  // ↳ Ende von PartsOffers
}  // ↳ Ende von Hud
