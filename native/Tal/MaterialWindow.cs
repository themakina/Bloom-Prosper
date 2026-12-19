using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int materialSite;  // ↳ Legt materialSite vom Typ int an
    decimal reserveCash,orderReserve;  // ↳ Legt reserveCash, orderReserve vom Typ decimal an
    bool shareView;  // ↳ Legt shareView vom Typ bool an
    int sharePage;  // ↳ Legt sharePage vom Typ int an
    void MaterialShares(Site yard){  // ↳ Definiert die Aktion MaterialShares
        Modal(90,54,1420,750,"Eigenbau   /   Gemeinsame Vorräte","Baustellen vergleichen");  // ↳ Ruft Modal auf
        ChoiceButton(778,91,191,44,"Nächster Schritt",()=>justPhase=true,justPhase,control:"Schritt prüfen");  // ↳ Ruft ChoiceButton auf
        ChoiceButton(981,91,162,44,"Gesamtbau",()=>justPhase=false,!justPhase);  // ↳ Ruft ChoiceButton auf
        Button(1155,91,237,44,"Einzelbedarf",()=>shareView=false);  // ↳ Bietet „Einzelbedarf“ als Aktion an
        T("Rücklage",126,209,120,18,Ink,false,true);  // ↳ Zeichnet den Text „Rücklage“
        bool valid=MeasureField("build.reserve",255,190,430,reserveCash,0,Math.Min(20_000_000m,F.Money),Unit.Euro,  // ↳ Initialisiert valid mit MeasureField("build.reserve",255,190,430…
            x=>reserveCash=x,"Gilt für alle Entwürfe zusammen.");  // ↳ Übergibt x=>reserveCash=x
        var plans=V.CompareMaterials(yard.Id,justPhase,reserveCash);  // ↳ Initialisiert plans mit V.CompareMaterials(yard.Id,justPhase…
        decimal sum=plans.Sum(p=>p.Plan.Draft);  // ↳ Initialisiert sum mit die Summe für plans
        T(valid?$"Entwürfe {Euro.Show(sum)}   ·   danach in der Hofkasse {Euro.Show(F.Money-sum)}":  // ↳ Ruft T auf
            "Bitte eine gültige Rücklage eingeben.",717,209,739,20,valid?Green:Rust,false,true);  // ↳ Ergänzt die Argumente von T
        T("Zuerst die gewählte Baustelle, dann in Nummernfolge. Jeder Bestand und jeder Euro zählt nur einmal.",126,259,1290,18,Ink);  // ↳ Ruft T auf
        string[] labels=["Baustelle","Am Bau","Zulauf","Vom Hof","Fehlen","Bestellen","Entwurf","Schritte"];  // ↳ Initialisiert labels mit ["Baustelle","Am Bau","Zulauf","Vom Hof"…
        int[] columns=[139,394,489,578,675,772,896,1034,1151];  // ↳ Initialisiert columns mit [139,394,489,578,675,772,896,1034,1151]
        for(int i=0;i<labels.Length;i++)T(labels[i],columns[i],307,columns[i+1]-columns[i]-6,16,Fade,i>0);  // ↳ Wiederholt den Schritt, solange i<labels.Length
        int page=Math.Max(0,(plans.Count-1)/5);  // ↳ Initialisiert page mit den größeren Wert aus (0,(plans.Count-1)/5)
        sharePage=Math.Clamp(sharePage,0,page);  // ↳ Setzt sharePage auf den begrenzten Wert aus (sharePage,0,page)
        int y=330;  // ↳ Initialisiert y mit 330
        foreach(var row in plans.Skip(sharePage*5).Take(5)){  // ↳ Verarbeitet jedes row aus plans.Skip(sharePage*5).Take(5)
            var draft=row.Plan;  // ↳ Initialisiert draft mit row.Plan
            bool first=row.Site==yard.Id;  // ↳ Initialisiert first mit row.Site==yard.Id
            Box(122,y,1338,56,first?Mint:new("e7ede5"),10);  // ↳ Ruft Box auf
            T(row.Name+"  "+row.Site,139,y+28,241,17,Ink,false,true);  // ↳ Ruft T auf
            int[] counts=[draft.Lines.Sum(r=>r.Local),draft.Lines.Sum(r=>r.Delivery),draft.Lines.Sum(r=>r.Home),  // ↳ Initialisiert counts mit [draft.Lines.Sum(r=>r.Local),draft.Lines…
                draft.Lines.Sum(r=>r.Buy),draft.Lines.Sum(r=>r.Proposed)];  // ↳ Ruft draft.Lines.Sum mit r=>r.Buy auf
            for(int i=0;i<counts.Length;i++)  // ↳ Wiederholt den Schritt, solange i<counts.Length
                T(valid?counts[i].ToString():"–",columns[i+1],y+28,columns[i+2]-columns[i+1]-6,18,Ink,true);  // ↳ Ruft T auf
            T(valid?Euro.Show(draft.Draft):"–",896,y+28,132,17,Green,true,true);  // ↳ Ruft T auf
            T(valid?$"{draft.Covered} / {draft.Steps}":"–",1034,y+28,111,17,Ink,true);  // ↳ Ruft T auf
            Button(1165,y+7,280,42,first?"Material prüfen":"Zuerst versorgen",()=>{  // ↳ Ruft Button auf
                if(first){shareView=false;return;}  // ↳ Führt den Zweig aus, wenn first
                materialSite=row.Site;sharePage=0;  // ↳ Setzt materialSite auf row.Site
            },first,size:17,control:first?"Vorrang prüfen":"Vorrang "+row.Site,  // ↳ Ende von anonyme Funktion
                advice:first?"Einzelbedarf prüfen, dann im Fachmarkt bestätigen.":draft.Block!=""?draft.Block:"Nur die Vorschau neu aufteilen.");  // ↳ Übergibt first?"Einzelbedarf prüfen, dann im…
            y+=63;  // ↳ Ergänzt y um 63
        }  // ↳ Ende von Schleife über plans.Skip(sharePage*5).Take…
        string warning=plans.FirstOrDefault(p=>p.Plan.Block!="")?.Plan.Block??"";  // ↳ Initialisiert warning mit plans.FirstOrDefault… oder ersatzweise ""
        T(warning!=""?warning:"Entwürfe reservieren keine Teile. Bestätige jeden Einkauf und Transport einzeln.",126,669,1308,17,warning!=""?Rust:Green);  // ↳ Ruft T auf
        PageButton(121,711,190,50,"Vorherige",()=>sharePage--,enabled:sharePage>0);  // ↳ Ruft PageButton auf
        T($"{sharePage+1} / {page+1}",326,736,83,18,Ink,true);  // ↳ Ruft T auf
        PageButton(417,711,190,50,"Weitere",()=>sharePage++,enabled:sharePage<page);  // ↳ Ruft PageButton auf
        Button(984,711,476,50,"Baustelle "+yard.Id+" einzeln prüfen",()=>shareView=false,false);  // ↳ Ruft Button auf
    }  // ↳ Ende von MaterialShares
    void OpenMaterials(int id){  // ↳ Definiert die Aktion OpenMaterials
        App.Open("shop");shopping=false;materialSite=id;reserveCash=0;shareView=false;sharePage=0;  // ↳ Ruft App.Open mit "shop" auf
    }  // ↳ Ende von OpenMaterials
    void OrderParts(int id,BasketLine[] lines,decimal reserve=0){  // ↳ Definiert die Aktion OrderParts
        OpenStore(pane:StorePane.Basket);deliverySite=id;orderReserve=reserve;  // ↳ Zeigt den Materialentwurf beim Beleg mit Lieferziel und Rücklage.
        shoppingList=[..lines];product=lines[0].Key;storeQty=lines[0].Units;RefreshCart();  // ↳ Setzt shoppingList auf [..lines]
    }  // ↳ Ende von OrderParts
    void MaterialWindow(Site yard){  // ↳ Definiert die Aktion MaterialWindow
        if(shareView){MaterialShares(yard);return;}  // ↳ Führt den Zweig aus, wenn shareView
        int id=yard.Id;  // ↳ Initialisiert id mit yard.Id
        var q=V.ConstructionPlan(yard);  // ↳ Initialisiert q mit V.ConstructionPlan(yard)
        Modal(90,54,1420,750,$"Eigenbau   /   Baustelle {id}   /   {q.Name}","Material prüfen");  // ↳ Ruft Modal auf
        ChoiceButton(778,91,191,44,"Nächster Schritt",()=>justPhase=true,justPhase,control:"Schritt prüfen");  // ↳ Ruft ChoiceButton auf
        ChoiceButton(981,91,162,44,"Gesamtbau",()=>justPhase=false,!justPhase);  // ↳ Ruft ChoiceButton auf
        LinkButton(1155,91,237,44,"Zur Baustelle",()=>App.Inspect(id,true));  // ↳ Ruft LinkButton auf
        Box(121,179,846,509,new("edf0e7"),16);  // ↳ Ruft Box auf
        T($"Als Nächstes   ·   {q.Phase}",143,212,571,23,Ink,false,true);  // ↳ Ruft T auf
        T($"{q.Step} / {q.Total} montiert",721,212,222,17,Green,false,false,true);  // ↳ Ruft T auf
        string[] labels=["Bedarf","Am Bau","Zulauf","Am Hof","Zukauf","Regal","Entwurf"];  // ↳ Initialisiert labels mit ["Bedarf","Am Bau","Zulauf","Am Hof"…
        T("Bauteil",144,264,165,16,Fade);  // ↳ Zeichnet den Text „Bauteil“
        for(int i=0;i<labels.Length;i++)T(labels[i],320+90*i,264,85,16,i==6?Green:Fade,true);  // ↳ Wiederholt den Schritt, solange i<labels.Length
        Box(986,179,490,509,Pine,16);  // ↳ Ruft Box auf
        T("Hofkasse",1011,216,190,23,Milk,false,true);  // ↳ Zeichnet den Text „Hofkasse“
        T(Euro.Show(F.Money),1205,216,246,24,Ochre,false,true,true);  // ↳ Ruft T auf
        T("Rücklage nach dem Materialkauf",1011,263,435,18,Milk);  // ↳ Zeichnet den Text „Rücklage nach dem Materialkauf“
        Box(1426,286,26,36,Mint,6);  // ↳ Ruft Box auf
        bool valid=MeasureField("build.reserve",1011,286,437,reserveCash,0,Math.Min(20_000_000m,F.Money),Unit.Euro,  // ↳ Initialisiert valid mit MeasureField("build.reserve",1011,286,437…
            value=>reserveCash=value,"Dieser Betrag soll nach der Direktbestellung übrig bleiben. Transportkosten kommen gegebenenfalls hinzu.");  // ↳ Übergibt value=>reserveCash=value
        var plan=V.PlanMaterials(id,justPhase,reserveCash);  // ↳ Initialisiert plan mit V.PlanMaterials(id,justPhase,reserveCash)
        int y=285;  // ↳ Initialisiert y mit 285
        foreach(var row in plan.Lines){  // ↳ Verarbeitet jedes row aus plan.Lines
            Box(133,y,822,41,Milk,7);  // ↳ Ruft Box auf
            T(Valley.RangeGoods[row.Key].Name,143,y+20,174,16,Ink,false,true);  // ↳ Ruft T auf
            int[] n=[row.Required,row.Local,row.Delivery,row.Home,row.Buy,row.Shelf,row.Proposed];  // ↳ Initialisiert n mit [row.Required,row.Local,row.Delivery,row…
            for(int i=0;i<n.Length;i++){  // ↳ Wiederholt den Schritt, solange i<n.Length
                string value=i==6&&!valid?"–":n[i].ToString(System.Globalization.CultureInfo.InvariantCulture);  // ↳ Initialisiert value mit je nach i==6&&!valid entweder "–" oder n[i].ToString…
                if(i==6)Box(863,y+2,79,37,Mint,7);  // ↳ Ruft Box auf, falls i==6
                T(value,320+90*i,y+20,85,17,i==4&&row.Buy>0?Rust:i==6?Green:Ink,true);  // ↳ Ruft T auf
            }  // ↳ Ende von Zählschleife
            y+=46;  // ↳ Ergänzt y um 46
        }  // ↳ Ende von Schleife über plan.Lines
        T("Stückzahlen für den gewählten Umfang",144,584,455,18,Ink,false,true);  // ↳ Zeichnet den Text „Stückzahlen für den gewählten Umfang“
        if(S.Sites.Any(b=>b.Kind=="yard"&&b.Owner==0&&b.Id!=id))  // ↳ Bietet „Baustellen vergleichen“ als Aktion an, falls S.Sites.Any(b=>b.Kind=="yard"&&b.Owner=…
            Button(624,560,311,42,"Baustellen vergleichen",()=>{shareView=true;sharePage=0;},false,size:17);  // ↳ Bietet „Baustellen vergleichen“ als Aktion an
        Hint("Am Bau, im Zulauf und am Hof zählt nur, was noch gebraucht wird. Zulauf umfasst offene Lieferungen. Ware im Marktwagen ist noch unbezahlt. Erst vor Ort kannst du montieren.",144,620,794,Fade,17,22);  // ↳ Ruft Hint auf
        T("Gesamter Zukauf",1011,366,218,18,Sub);  // ↳ Zeichnet den Text „Gesamter Zukauf“
        T(Euro.Show(plan.Cost),1225,366,226,19,Milk,false,false,true);  // ↳ Ruft T auf
        T("Bestellentwurf",1011,403,216,18,Sub);  // ↳ Zeichnet den Text „Bestellentwurf“
        T(valid?Euro.Show(plan.Draft):"–",1225,403,226,21,Ochre,false,true,true);  // ↳ Ruft T auf
        T("Danach in der Kasse",1011,440,217,18,Sub);  // ↳ Zeichnet den Text „Danach in der Kasse“
        T(valid?Euro.Show(F.Money-plan.Draft):"–",1225,440,226,19,Milk,false,false,true);  // ↳ Ruft T auf
        decimal gap=plan.Cost+reserveCash-F.Money;  // ↳ Initialisiert gap mit plan.Cost+reserveCash-F.Money
        string why=!valid?"Gültige Rücklage mit höchstens zwei Nachkommastellen eingeben.":  // ↳ Initialisiert why mit je nach !valid entweder "Gültige Rücklage… oder plan.Block!…
            plan.Block!=""?plan.Block:plan.Cost==0?plan.Lines.Any(l=>l.Home>0)?"Kein Kauf nötig. Bringe die Teile vom Hof zur Baustelle.":"Alles vor Ort. Montiere die Teile an der Baustelle.":  // ↳ Verknüpft die Teilausdrücke mit !=
            plan.Lines.FirstOrDefault(l=>l.Buy>l.Shelf) is {} lacking?("Regalbestand zu klein. "+V.RestockNote(lacking.Key)).TrimEnd():  // ↳ Ruft plan.Lines.FirstOrDefault mit l=>l.Buy>l.Shelf auf
            gap>0?$"Für den ganzen Zukauf fehlen mit Rücklage {Euro.Show(gap)}. Der Entwurf enthält nur bezahlbare Teile.":  // ↳ Verknüpft die Teilausdrücke mit >
            "Der Zukauf passt ins Budget. Erst im Fachmarkt bestätigst du die Zahlung.";  // ↳ Ergänzt den Wert für why
        T(valid?$"Gedeckte Schritte   ·   {plan.Covered} / {plan.Steps}":"Entwurf pausiert",1011,494,438,19,Milk,false,true);  // ↳ Ruft T auf
        Hint(why,1011,536,433,Sub,17,22);  // ↳ Ruft Hint auf
        Button(1010,616,441,47,"Bestellung prüfen",()=>OrderParts(id,plan.Order,reserveCash),true,  // ↳ Bietet „Bestellung prüfen“ als Aktion an
            valid&&plan.Draft>0,true,18,"Materialentwurf",why);  // ↳ Übergibt valid&&plan.Draft>0
        var move=V.QuoteTransfer(id,false,justPhase);  // ↳ Initialisiert move mit V.QuoteTransfer(id,false,justPhase)
        bool canMove=move.Block==""&&!Walking;  // ↳ Initialisiert canMove mit move.Block==""&&!Walking
        if(V.PendingPurchase!=null)  // ↳ Bietet „Transport ansehen“ als Aktion an, falls V.PendingPurchase!=null
            Button(122,712,268,51,"Transport ansehen",()=>{EnterHall();SelectHall(3);},false);  // ↳ Bietet „Transport ansehen“ als Aktion an
        else if(V.Cart is {Lines.Count:>0}||plan.Cost>0)  // ↳ Sonst gilt die Bedingung V.Cart is {Lines.Count:>0}||plan.Cost>0
            Button(122,712,268,51,V.Cart is {Lines.Count:>0}?"Marktwagen prüfen":"Marktroute ansehen",  // ↳ Ruft Button auf
                ()=>ProjectTour(id,justPhase),advice:"Eigener Regalweg mit separatem Wagenlimit. Die Rücklage gilt nur im Bestellentwurf.");  // ↳ Übergibt ()=>ProjectTour(id,justPhase)
        else Button(122,712,268,51,"Zur Montage",()=>App.Inspect(id,true));  // ↳ Führt den Alternativzweig aus
        Button(403,712,268,51,"Vom Hof bringen",()=>{  // ↳ Bietet „Vom Hof bringen“ als Aktion an
            if(App.Act(V.MoveParts(move,nextOnly:justPhase),true)){App.Open("");View.Track(V.Player);}  // ↳ Führt den Zweig aus, wenn App.Act(V.MoveParts(move…
        },canMove&&!(valid&&plan.Draft>0),canMove,control:"Material bringen",advice:Walking?"Laufende Arbeit abschließen.":move.Block!=""?move.Block:"Startet den Transport der fehlenden Teile aus dem Hauslager.");  // ↳ Ende von anonyme Funktion
        Button(684,712,281,51,"Hofkasse prüfen",FromMaterials);  // ↳ Bietet „Hofkasse prüfen“ als Aktion an
        Button(986,712,490,51,Walking?"Arbeitsplan ansehen":"Bauhilfe öffnen",()=>{  // ↳ Ruft Button auf
            if(Walking)App.Open("jobs");else Explain("construction");  // ↳ Ruft App.Open mit "jobs" auf, falls Walking
        });  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von MaterialWindow
}  // ↳ Ende von Hud
