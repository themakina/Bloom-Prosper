using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The Betrieb pages are a view of the paused ledger. Every figure comes from the statements
// of the core. Nothing in this window books, moves goods or changes a price.
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int enterpriseTab,enterpriseSpan=7,productPage,assetPage,enterpriseShown,enterpriseReasons;  // ↳ Legt enterpriseTab, enterpriseSpan, productPage, assetPage, enterpriseShown, enterpriseReasons vom Typ int an
    internal string EnterpriseArea {get;private set;}="";  // ↳ Die Fensterprobe liest genau die sichtbare Ergebniszeile.
    internal string EnterpriseEquity {get;private set;}="";  // ↳ Die Bedienprobe liest die tatsächlich angezeigte Eigenkapitalquote.
    internal string EnterpriseStoredPay {get;private set;}="";  // ↳ Die Fensterprobe nutzt dieselbe Lohnzeile wie das Hofbuch.
    internal string EnterpriseSpoilage {get;private set;}="";  // ↳ Hält den sichtbaren Anteil für die Bedienprobe bereit.
    bool toolsOpen;int toolPage;  // ↳ Die Werkzeugpflege bleibt eine Unteransicht der Anlagenliste.
    internal ProductComparison? ProductTime {get;private set;}  // ↳ Hält den gewählten Vergleich bis zum Verlassen der pausierten Produktansicht.
    string productChoice="";  // ↳ Initialisiert productChoice mit ""
    // Read by the client probe. Rows are the listed products or assets, Reasons the sentences shown for the chosen product.
    internal (int Tab,int Span,string Product,int Rows,int Reasons) EnterpriseView=>  // ↳ EnterpriseView liefert (enterpriseTab,enterpriseSpan…
        (enterpriseTab,enterpriseSpan,productChoice,enterpriseShown,enterpriseReasons);  // ↳ Ergänzt die Deklaration von EnterpriseView
    // Page of the ledger. 5 is the chronicle and 6 the cause-effect chain.
    internal const int EnterpriseTab=7;  // ↳ Initialisiert EnterpriseTab mit 7
    static readonly string[] enterpriseTabs=["Produkte","Ergebnis","Bilanz","Anlagen","Prognose"];  // ↳ Initialisiert enterpriseTabs mit ["Produkte","Ergebnis","Bilanz","Anlagen"…
    static readonly int[] enterpriseSpans=[1,7,28,Valley.BookWindow];  // ↳ Initialisiert enterpriseSpans mit [1,7,28,Valley.BookWindow]

    void ResetEnterprise(){  // ↳ Definiert die Aktion ResetEnterprise
        pickupRow=-1;  // ↳ Nach dem Schließen immer zuerst die normale Kassenprognose öffnen.
        toolsOpen=false;toolPage=0;  // ↳ Beim Hofwechsel keine offene Werkzeugseite übernehmen.
        ProductTime=null;  // ↳ Ein Hofwechsel darf nie Zahlen des vorigen Hofs zeigen.
        enterpriseTab=productPage=assetPage=enterpriseShown=enterpriseReasons=0;enterpriseSpan=7;productChoice="";  // ↳ Setzt enterpriseTab auf productPage=assetPage=enterpriseShown…
    }  // ↳ Ende von ResetEnterprise
    internal void OpenEnterprise(int tab=0,string product=""){  // ↳ Definiert die Aktion OpenEnterprise
        OpenReview(EnterpriseTab);  // ↳ Ruft OpenReview mit EnterpriseTab auf
        enterpriseTab=Math.Clamp(tab,0,enterpriseTabs.Length-1);productChoice=product;  // ↳ Setzt enterpriseTab auf den begrenzten Wert aus (tab,0,enterpriseTabs.Length-1)
        toolsOpen=false;toolPage=0;  // ↳ Eine Direktsuche nach Anlagen öffnet weiterhin die vollständige Liste.
    }  // ↳ Ende von OpenEnterprise
    void EnterpriseSection(int tab){  // ↳ Definiert die Aktion EnterpriseSection
        toolsOpen=false;toolPage=0;  // ↳ Ein Reiterwechsel führt zum Anfang der jeweiligen Auswertung.
        ProductTime=null;  // ↳ Eine andere Seite kehrt zur unveränderten Hauptauswahl zurück.
        enterpriseTab=tab;productPage=assetPage=enterpriseShown=enterpriseReasons=0;  // ↳ Setzt enterpriseTab auf tab
    }  // ↳ Ende von EnterpriseSection
    static string SpanName(int days)=>days==1?"Heute":days+" Tage";  // ↳ SpanName liefert je nach days==1 entweder "Heute" oder days+" Tage"
    // Wrapped text that reports where the next line starts.
    int Paragraph(string text,float x,int y,float width,Color tone,int size,int step){  // ↳ Definiert Paragraph mit Rückgabetyp int
        var (lines,shown)=Flow(text,width,size,true);  // ↳ Gemeinsamer Umbruch, Einheiten bleiben bei ihrer Zahl, ein Grad für alle Zeilen (BP-105.06).
        for(int i=0;i<lines.Count;i++){T(lines[i],x,y,width,shown,tone,exact:true);if(i<lines.Count-1)y+=step;}  // ↳ Zeichnet die Zeilen untereinander im Grad des Absatzes.
        return y+step;  // ↳ Liefert y+step
    }  // ↳ Ende von Paragraph
    void SpanButtons(){  // ↳ Definiert die Aktion SpanButtons
        for(int i=0;i<enterpriseSpans.Length;i++){  // ↳ Wiederholt den Schritt, solange i<enterpriseSpans.Length
            int days=enterpriseSpans[i];  // ↳ Initialisiert days mit enterpriseSpans[i]
            ChoiceButton(1005+112*i,189,104,38,SpanName(days),()=>{enterpriseSpan=days;productPage=0;},enterpriseSpan==days,size:16,  // ↳ Ruft ChoiceButton auf
                control:"Betrieb "+SpanName(days));  // ↳ Übergibt "Betrieb "+SpanName(days)
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von SpanButtons

    void EnterpriseWindow(){  // ↳ Definiert die Aktion EnterpriseWindow
        var sheet=V.Balance();  // ↳ Initialisiert sheet mit V.Balance()
        int span=ProductTime?.Days??enterpriseSpan;  // ↳ Die linke Hofsumme bezieht sich immer auf den aktuell betrachteten Abschnitt.
        var period=V.Earnings(span);  // ↳ Nur die Tageslänge wechselt, alle Werte stammen aus der Ergebnisrechnung.
        Modal(123,51,1354,766,$"{S.Village}     /     Tag {F.Day}     /     Pause","Betriebsrechnung");  // ↳ Ruft Modal auf
        ReturnButton(1081,58);  // ↳ Ruft ReturnButton auf
        int[] xs=[530,664,798,908,1034],ws=[126,126,102,118,128];  // ↳ Legt xs, ws vom Typ int[] an
        for(int i=0;i<enterpriseTabs.Length;i++){  // ↳ Wiederholt den Schritt, solange i<enterpriseTabs.Length
            int tab=i;  // ↳ Initialisiert tab mit i
            TabButton(xs[i],96,ws[i],42,enterpriseTabs[i],()=>EnterpriseSection(tab),enterpriseTab==i,size:17);  // ↳ Ruft TabButton auf
        }  // ↳ Ende von Zählschleife
        LinkButton(1170,96,162,42,"Zum Hofbuch",()=>OpenReview(0),size:17);  // ↳ Ruft LinkButton auf
        Box(155,183,347,537,Pine,18);  // ↳ Ruft Box auf
        T("EIGENKAPITAL",178,217,294,16,Sub);  // ↳ Zeichnet den Text „EIGENKAPITAL“
        T(Euro.Show(sheet.Equity),178,257,300,32,Milk,false,true);  // ↳ Ruft T auf
        void Row(int y,string label,string value,Color? tone=null){  // ↳ Definiert die lokale Funktion Row
            T(label,178,y,190,17,Sub);T(value,341,y,139,17,tone??Milk,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Row
        Row(307,"Kasse",Euro.Show(sheet.Cash));  // ↳ Ruft Row auf
        Row(340,"Vorräte",Euro.Show(sheet.Supplies));  // ↳ Ruft Row auf
        Row(373,"Beet, Stall und Herd",Euro.Show(sheet.Growing));  // ↳ Ruft Row auf
        Row(406,"Ware im Lager",Euro.Show(sheet.Goods));  // ↳ Ruft Row auf
        Row(439,"Anlagen",Euro.Show(sheet.Assets));  // ↳ Ruft Row auf
        Row(472,"Kredit",Cash(-sheet.Debt).TrimStart('+'),sheet.Debt>0?Coral:null);  // ↳ Ruft Row auf
        T($"{SpanName(span).ToUpperInvariant()}   ·   "+(period.From==period.To?$"TAG {period.To}":$"TAG {period.From} BIS {period.To}"),178,526,302,15,Ochre);  // ↳ Auch bei zwei verglichenen Zeiträumen die belegten Tage der Hofsumme nennen.
        Row(561,"Erlöse",Euro.Show(period.Revenue));  // ↳ Ruft Row auf
        Row(594,"Deckungsbeitrag",Cash(period.Contribution),period.Contribution<0?Coral:Mint);  // ↳ Ruft Row auf
        Row(627,"Ergebnis",Cash(period.Result),period.Result<0?Coral:Mint);  // ↳ Ruft Row auf
        Hint("Alle Zahlen stammen aus deinen Buchungen. Dieses Fenster bucht nichts.",178,672,296,Sub,15,20);  // ↳ Ruft Hint auf
        Button(155,738,166,45,"Hofkasse",()=>OpenFinance());  // ↳ Bietet „Hofkasse“ als Aktion an
        Button(331,738,171,45,"Zeitvergleich",()=>OpenReview(1));  // ↳ Bietet „Zeitvergleich“ als Aktion an
        switch(enterpriseTab){  // ↳ Wählt den Fall für enterpriseTab
            case 1:ResultSheet(period);break;  // ↳ Behandelt den Wert 1
            case 2:BalancePage(sheet);break;  // ↳ Behandelt den Wert 2
            case 3:AssetBoard();break;  // ↳ Behandelt den Wert 3
            case 4:ForecastPage();break;  // ↳ Behandelt den Wert 4
            default:ProductBoard();break;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für enterpriseTab
    }  // ↳ Ende von EnterpriseWindow

    void ProductBoard(){  // ↳ Definiert die Aktion ProductBoard
        if(ProductTime is {} comparison){ProductPeriodView(comparison);return;}  // ↳ Der Vergleich nutzt den Platz der Liste, ihre Seite und Auswahl bleiben erhalten.
        var rows=V.ProductResults(enterpriseSpan).Where(r=>r.Active||r.Stored>0).ToList();  // ↳ Initialisiert rows mit eine Liste aus V.ProductResults(enterpriseSpan).Where(r…
        EnterpriseStoredPay="";  // ↳ Beim Wechsel auf eine leere Produktseite keinen Lohn stehen lassen.
        EnterpriseSpoilage="";  // ↳ Bei leerer Liste bleibt kein Wert der vorigen Auswahl stehen.
        enterpriseShown=rows.Count;enterpriseReasons=0;  // ↳ Setzt enterpriseShown auf rows.Count
        PageBar("Deckungsbeitrag je Produkt",546,192,440,rows.Count,productPage,5,n=>productPage=n);  // ↳ Ruft PageBar auf
        SpanButtons();  // ↳ Ruft SpanButtons auf
        if(rows.Count==0){  // ↳ Führt den Zweig aus, wenn rows.Count==0
            T("Noch kein Erzeugnis in den Büchern",546,318,860,27,Ink,false,true);  // ↳ Zeichnet den Text „Noch kein Erzeugnis in den Büchern“
            Hint("Sobald du säst, erntest oder verkaufst, steht hier jedes Produkt mit Erlös, Herstellkosten und Deckungsbeitrag. Wähle oben einen längeren Zeitraum, wenn heute noch nichts gebucht ist.",546,372,780,Fade,20,28);  // ↳ Ruft Hint auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung rows.Count==0
        productPage=Math.Clamp(productPage,0,(rows.Count-1)/5);  // ↳ Setzt productPage auf den begrenzten Wert aus (productPage,0,(rows.Count-1)/5)
        if(rows.All(r=>r.K!=productChoice))productChoice=rows[0].K;  // ↳ Setzt productChoice auf rows[0].K, falls rows.All(r=>r.K!=productChoice)
        string[] heads=["Produkt","Verkauft","Erlös","Herstellkosten","Verkaufslohn","Deckungsbeitrag","je Stück"];  // ↳ Initialisiert heads mit ["Produkt","Verkauft","Erlös"…
        int[] hx=[556,716,786,890,1012,1118,1252],hw=[156,64,98,114,98,128,90];  // ↳ Legt hx, hw vom Typ int[] an
        for(int i=0;i<heads.Length;i++)T(heads[i],hx[i],258,hw[i],15,Fade,false,false,i>0);  // ↳ Wiederholt den Schritt, solange i<heads.Length
        int y=300;  // ↳ Initialisiert y mit 300
        foreach(var r in rows.Skip(productPage*5).Take(5)){  // ↳ Verarbeitet jedes r aus rows.Skip(productPage*5).Take(5)
            bool chosen=r.K==productChoice;  // ↳ Initialisiert chosen mit r.K==productChoice
            if(chosen)Box(546,y-20,899,38,Leaf,9);  // ↳ Ruft Box auf, falls chosen
            else DrawLine(new(546,y-21),new(1445,y-21),Line,1);  // ↳ Führt den Alternativzweig aus
            T(r.Name,hx[0],y,hw[0],17,Ink,false,chosen);  // ↳ Ruft T auf
            T(r.Sold.ToString(),hx[1],y,hw[1],16,Ink,false,false,true);  // ↳ Ruft T auf
            T(Euro.Show(r.Revenue),hx[2],y,hw[2],16,Ink,false,false,true);  // ↳ Ruft T auf
            T(Euro.Show(r.Cost),hx[3],y,hw[3],16,Ink,false,false,true);  // ↳ Ruft T auf
            T(Euro.Show(r.Wage),hx[4],y,hw[4],16,Ink,false,false,true);  // ↳ Ruft T auf
            T(r.Sold==0?"–":Cash(r.Margin),hx[5],y,hw[5],17,r.Margin<0?Rust:Green,false,true,true);  // ↳ Ruft T auf
            T(r.Sold==0?"–":Cash(r.UnitMargin),hx[6],y,hw[6],16,r.Margin<0?Rust:Green,false,false,true);  // ↳ Ruft T auf
            string key=r.K;  // ↳ Initialisiert key mit r.K
            ChoiceButton(1352,y-17,89,32,"Warum?",()=>productChoice=key,chosen,size:15,control:"Warum "+r.Name);  // ↳ Ruft ChoiceButton auf
            y+=40;  // ↳ Ergänzt y um 40
        }  // ↳ Ende von Schleife über rows.Skip(productPage*5)…
        var pick=rows.First(r=>r.K==productChoice);  // ↳ Initialisiert pick mit rows.First(r=>r.K==productChoice)
        Box(546,498,899,285,Leaf,14);  // ↳ Ruft Box auf
        T(pick.Name+"   ·   "+SpanName(enterpriseSpan),566,528,322,19,Ink,false,true);  // ↳ Der Knopf rechts bezieht sich auf die im Detail geöffnete Ware.
        LinkButton(894,506,211,38,"Zeiten vergleichen",()=>ProductTime=V.CompareProduct(pick.K,Math.Min(enterpriseSpan,Valley.BookWindow/2)),size:16,  // ↳ Die längste Auswahl teilt das Tagesarchiv in zwei gleich lange Hälften.
            advice:"Vergleiche zwei gleich lange Abschnitte. Bei 112 Tagen siehst du zweimal 56 Tage.");  // ↳ Die Grenze des Vergleichs schon vor dem Öffnen erklären.
        int line=560;  // ↳ Initialisiert line mit 560
        if(pick.StoredLabour>0){  // ↳ Nur tatsächlich gebundene Arbeit ausweisen, getrennt vom Verkaufslohn.
            EnterpriseStoredPay=$"Bestand heute · {Euro.Show(pick.StoredCost)} Kosten, davon {Euro.Show(pick.StoredLabour)} Arbeitslohn";  // ↳ Die Summe enthält den Anteil bereits.
            line=Paragraph(EnterpriseStoredPay,566,line,540,Ink,15,20)+3;  // ↳ Lange Beträge auf die vorhandene Breite umbrechen.
        }  // ↳ Ende der Aufschlüsselung für die noch vorhandene Ware.
        foreach(string sentence in Valley.ExplainResult(pick)){  // ↳ Verwendet exakt die ausgewählte Produktzeile der sichtbaren Tabelle.
            if(line>752)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls line>752
            line=Paragraph(sentence,566,line,540,sentence.Contains("bringt Verlust")?Rust:sentence.Contains("bringt Gewinn")?Green:Ink,15,20)+3;  // ↳ Setzt line auf Paragraph(sentence,566,line,540,sentence…
            enterpriseReasons++;  // ↳ Erhöht enterpriseReasons um eins
        }  // ↳ Ende der Erklärung zur gewählten Produktzeile.
        T("VERKAUF + VERDERB · "+SpanName(enterpriseSpan).ToUpperInvariant(),1136,528,290,14,Green);  // ↳ Benennt die Bezugsmenge und den ausgewählten Zeitraum.
        EnterpriseSpoilage=pick.SpoilagePercent is {} share?  // ↳ Nur protokollierte Stückzahlen der gewählten Ware verwenden.
            $"Verdorben {pick.Lost} von {pick.SoldOrSpoiled} · {share.ToString("0.#",System.Globalization.CultureInfo.GetCultureInfo("de-DE"))} %":  // ↳ Macht die Berechnung direkt nachprüfbar.
            "Verderb nicht berechenbar";  // ↳ Fehlende Abgänge nicht als null Prozent darstellen.
        T(EnterpriseSpoilage,1136,551,290,15,Ink);  // ↳ Zeigt die Rechnung unabhängig von der Länge der Produkterklärung.
        T("LETZTE VERKÄUFE",1136,582,290,14,Green);  // ↳ Die letzten vier Belege bleiben unterhalb der Quote sichtbar.
        var notes=V.SaleNotes(pick.K).Take(4).ToArray();  // ↳ Der Belegauszug bildet keine eigene Grundlage für die Quote.
        if(notes.Length==0)T("Noch kein Verkauf gebucht.",1136,606,290,15,Fade);  // ↳ Auch bei ausschließlichem Verderb bleibt die Verkaufsliste leer.
        int ny=606;  // ↳ Reserviert in der rechten Spalte Platz für vier Belege.
        foreach(var note in notes){  // ↳ Verarbeitet jedes note aus notes
            T($"Tag {note.Day}   ·   {(note.Via==""?"Verkauf":note.Via)}   ·   {note.Units} Stück",1136,ny,290,15,Ink);  // ↳ Ruft T auf
            T($"Erlös {Euro.Show(note.Value)}   ·   Kosten {Euro.Show(note.Cost)}",1136,ny+20,290,14,Fade);  // ↳ Ruft T auf
            ny+=44;  // ↳ Belässt unter der letzten Kostenzeile Abstand zum Kartenrand.
        }  // ↳ Ende von Schleife über notes
    }  // ↳ Ende von ProductBoard

    void ProductPeriodView(ProductComparison pair){  // ↳ Auswertung für das in der Produkttabelle gewählte Erzeugnis.
        T(Valley.ProductName(pair.Key),546,215,415,22,Ink,false,true);  // ↳ Der Artikel bleibt beim Wechsel der Zeiträume derselbe.
        for(int i=0;i<enterpriseSpans.Length;i++){  // ↳ Zwei gleich große Zeiträume müssen vollständig in den verfügbaren Tagesberichten liegen.
            int days=Math.Min(enterpriseSpans[i],Valley.BookWindow/2);  // ↳ Maximal zweimal 56 Tage statt geschätzter Zahlen aus einem älteren Jahr.
            ChoiceButton(1005+112*i,189,104,38,days==1?"1 Tag":SpanName(days),()=>ProductTime=V.CompareProduct(pair.Key,days),pair.Days==days,  // ↳ Die nächste Rechnung entsteht erst nach einer bewussten Eingabe.
                size:16,control:"Abschnitt "+days);  // ↳ Vom Zeitraum der Produktliste unabhängig bedienbar.
        }  // ↳ Ende der Abschnittsauswahl.
        T("Je Abschnitt",555,261,262,17,Fade);  // ↳ Geldwerte und Stückzahlen haben jeweils eine eigene Zeile.
        string Dates(ProductPeriod? p)=>p==null?"unvollständig":p.From==p.To?$"Tag {p.To}":$"Tag {p.From} bis {p.To}";  // ↳ Für fehlende Abschnitte keinen verkürzten Vergleich ausgeben.
        T("Davor · "+Dates(pair.Previous),824,261,300,16,Fade,false,true,true);  // ↳ Abgeschlossene Tage des unmittelbar vorangehenden Zeitraums.
        T("Jetzt · "+Dates(pair.Current),1132,261,306,16,Green,false,true,true);  // ↳ Der heutige Tag ist noch offen.
        int y=298;  // ↳ Gleichmäßiger Abstand lässt auch bei großer Schrift jede Kennzahl einzeln lesen.
        void Row(string label,Func<ProductPeriod,string> get,bool strong=false){  // ↳ Beide Spalten greifen auf dieselbe Berechnung und dieselbe Einheit zurück.
            if(strong)Box(546,y-20,899,35,Leaf,9);  // ↳ Deckungsbeiträge vor und nach Verderb betonen.
            T(label,555,y,269,17,Ink,false,strong);  // ↳ Die Benennung bleibt auch ohne verfügbare Vorperiode sichtbar.
            T(pair.Previous is {} a?get(a):"–",824,y,300,17,Ink,false,strong,true);  // ↳ Eine fehlende Buchungsreihe ist keine Reihe von Nullwerten.
            T(pair.Current is {} b?get(b):"–",1132,y,306,17,Ink,false,strong,true);  // ↳ Nur gebuchte Werte verwenden.
            y+=36;  // ↳ Der Vergleich braucht bei allen Waren gleich viele Zeilen.
        }  // ↳ Ende der Zeilendarstellung.
        Row(Valley.Content.Recipe(pair.Key)?"Fertiggestellt":"Ernte",p=>$"{p.Produced} Stück");  // ↳ Bei Verarbeitung zählen fertige Produkte statt der Zutaten.
        Row("Verkauft",p=>$"{p.Sold} Stück");  // ↳ Verkaufte Ware kann schon vor dem gewählten Zeitraum geerntet worden sein.
        Row("Erlös",p=>Euro.Show(p.Revenue));  // ↳ Nur tatsächlich gebuchte Übergaben.
        Row("Wareneinsatz",p=>Euro.Show(p.Cost));  // ↳ Herstellkosten der verkauften Stücke.
        Row("Verkaufslohn",p=>Euro.Show(p.Wage));  // ↳ Die Spalte enthält nur den zugeordneten Lohn.
        Row("Deckungsbeitrag",p=>Cash(p.Margin),true);  // ↳ Erlös abzüglich Wareneinsatz und Verkaufslohn.
        Row("Je verkauftem Stück",p=>p.UnitMargin is {} amount?Cash(amount):"ohne Verkauf");  // ↳ Fehlende Stückzahl durch Text statt 0 € kennzeichnen.
        Row("Verdorben",p=>$"{p.Lost} Stück");  // ↳ Keine Quote auf die zeitlich unabhängige Erntemenge berechnen.
        Row("Kosten des Verderbs",p=>Euro.Show(p.Loss));  // ↳ Gebuchte Herstellkosten der Verluste statt entgangener Verkaufserlöse.
        Row("Beitrag nach Verderb",p=>Cash(p.AfterLoss),true);  // ↳ Laufende Hofkosten bleiben in der Betriebsrechnung.
        T(pair.Change is {} change?"Nach Verderb · Änderung "+Cash(change):"Änderung nicht berechenbar",555,673,626,19,pair.Change<0?Rust:Ink,false,true);  // ↳ Bei unvollständigen Zeiträumen bleibt der Unterschied offen.
        LinkButton(1190,649,250,42,"Zur Produktliste",()=>ProductTime=null,size:17);  // ↳ Zurück zum vorherigen Produkt und seiner ursprünglichen Zeitspanne.
        Hint(pair.Change==null?"Für den Vergleich fehlen vollständige Tagesbuchungen. Wähle kürzere Abschnitte.":"Der laufende Tag zählt bis jetzt. Der Beitrag zieht vom Erlös Wareneinsatz, Verkaufslohn und Verderb ab. Allgemeine Hofkosten bleiben außen vor.",555,719,874,Fade,16,22);  // ↳ Die Anzeige beschreibt den Unterschied zum Gewinn des gesamten Betriebs.
        T("Auch Ware aus älteren Ernten kann jetzt verderben.",555,769,874,15,Fade);  // ↳ Kein ursächlicher Zusammenhang zwischen heutiger Ernte und heutigem Verderb.
    }  // ↳ Ende des Zeitvergleichs.
    void ResultSheet(EarningsReport e){  // ↳ Definiert die Aktion ResultSheet
        T("Ergebnis",546,208,200,23,Ink,false,true);  // ↳ Zeichnet den Text „Ergebnis“
        T(e.From==e.To?$"Tag {e.To}":$"Tag {e.From} bis {e.To}",750,210,232,16,Green,false,false,true);  // ↳ Ruft T auf
        SpanButtons();  // ↳ Ruft SpanButtons auf
        int y=262;  // ↳ Initialisiert y mit 262
        void Line(string label,decimal value,bool minus=false,bool strong=false,bool optional=false){  // ↳ Definiert die lokale Funktion Line
            if(optional&&value==0)return;  // ↳ Beendet den Aufruf, falls optional&&value==0
            if(strong)Box(546,y-19,446,36,Leaf,9);  // ↳ Ruft Box auf, falls strong
            T(label,strong?558:570,y,270,strong?18:17,strong?Ink:Fade,false,strong);  // ↳ Ruft T auf
            T(strong?Cash(value):minus?Euro.Show(-value):Euro.Show(value),842,y,138,strong?18:17,strong?(value<0?Rust:Green):Ink,false,strong,true);  // ↳ Ruft T auf
            y+=strong?42:33;  // ↳ Ergänzt y um strong?42:33
        }  // ↳ Ende von Line
        Line("Erlöse aus Verkäufen",e.Revenue);  // ↳ Ruft Line auf
        Line("Wareneinsatz",e.Goods,true);  // ↳ Ruft Line auf
        Line("Verkaufslohn",e.Wage,true);  // ↳ Ruft Line auf
        Line("Deckungsbeitrag",e.Contribution,strong:true);  // ↳ Ruft Line auf
        Line("Verderb und Eigenverbrauch",e.Losses,true);  // ↳ Ruft Line auf
        Line("Lohn ohne Zuordnung",e.IdleLabour,true);  // ↳ Ruft Line auf
        Line("Laufende Kosten",e.Overheads,true);  // ↳ Ruft Line auf
        Line("Abschreibungen",e.Depreciation,true);  // ↳ Ruft Line auf
        Line("Abgang von Anlagen",e.Disposal,true,optional:true);  // ↳ Ruft Line auf
        Line("Sonstige Erträge",e.Other,optional:true);  // ↳ Ruft Line auf
        Line("Kreditzinsen",e.Interest,true,optional:true);  // ↳ Ruft Line auf
        Line("Steuern vom Einkommen",e.Taxes,true,optional:true);  // ↳ Einkommensteuer und Zuschläge abzüglich Erstattungen, nur mit Steuerregel (BP-071.10).
        Line("Ergebnis",e.Result,strong:true);  // ↳ Ruft Line auf
        EnterpriseArea=e.ResultPerSquareMetre is {} value?  // ↳ Das Ergebnis bezieht sich auf den vollständigen Hof im gewählten Zeitraum.
            $"Ergebnis je m² · {e.FarmSquareMetres} m² Hoffläche · {value.ToString("0.00####",System.Globalization.CultureInfo.GetCultureInfo("de-DE"))} €":  // ↳ Zeigt auch Gewinne und Verluste unter einem Cent je Quadratmeter.
            "Ergebnis je m² unbekannt · konstante Fläche unbelegt";  // ↳ Kein nachträgliches Verteilen auf einen neu erworbenen Hofteil.
        T(EnterpriseArea,546,y+6,446,15,Ink);  // ↳ Nenner und Ergebnis direkt unter der Gesamtsumme.
        T("Je Arbeitsstunde unbekannt · Arbeitszeiten fehlen",546,y+28,446,15,Fade);  // ↳ Aus Schichtkosten lassen sich weder Eigenarbeit noch tatsächliche Einsatzzeiten ableiten.
        Hint("Anlagen und Vorräte werden erst durch Verbrauch, Verkauf oder Abschreibung zu Kosten.",546,y+56,446,Fade,15,20);  // ↳ Erklärt den Unterschied zwischen Ausgabe und Aufwand unter den Kennzahlen.
        int ry=262;  // ↳ Initialisiert ry mit 262
        void Pair(string label,string value,Color tone,bool strong=false){  // ↳ Definiert die lokale Funktion Pair
            T(label,1030,ry,270,16,strong?Ink:Fade,false,strong);T(value,1300,ry,145,16,tone,false,strong,true);ry+=27;  // ↳ Ruft T auf
        }  // ↳ Ende von Pair
        void Block(string title,AmountLine[] rows,string empty){  // ↳ Definiert die lokale Funktion Block
            T(title,1030,ry,415,14,Green);ry+=28;  // ↳ Ruft T auf
            if(rows.Length==0){T(empty,1030,ry,415,15,Fade);ry+=27;}  // ↳ Führt den Zweig aus, wenn rows.Length==0
            int shown=rows.Length>4?3:rows.Length;  // ↳ Initialisiert shown mit je nach rows.Length>4 entweder 3 oder rows.Length
            foreach(var row in rows.Take(shown))Pair(row.Name,Euro.Show(row.Amount),Ink);  // ↳ Verarbeitet jedes row aus rows.Take(shown)
            if(rows.Length>shown)Pair(rows.Length-shown==1?"Ein weiterer Posten":$"Weitere {rows.Length-shown} Posten",Euro.Show(rows.Skip(shown).Sum(r=>r.Amount)),Ink);  // ↳ Summiert die nicht gezeigten Zeilen, bei genau einer „Ein weiterer Posten“ (BP-105.06).
            ry+=14;  // ↳ Ergänzt ry um 14
        }  // ↳ Ende von Block
        Block("WARENEINSATZ NACH KOSTENART",e.CostOfSales,"Im Zeitraum wurde nichts verkauft.");  // ↳ Ruft Block auf
        Block("LAUFENDE KOSTEN",e.Running,"Keine laufenden Kosten gebucht.");  // ↳ Ruft Block auf
        T("VOM ERGEBNIS ZUR KASSE",1030,ry,415,14,Green);ry+=28;  // ↳ Zeichnet den Text „VOM ERGEBNIS ZUR KASSE“
        Pair("Ergebnis",Cash(e.Result),Ink);  // ↳ Ruft Pair auf
        Pair("Abschreibung und Abgang",Cash(e.Depreciation+e.Disposal),Ink);  // ↳ Ruft Pair auf
        Pair("Anschaffungen",Cash(-e.Invested),Ink);  // ↳ Ruft Pair auf
        Pair(e.StockChange<0?"Abbau von Vorräten und Ware":"Aufbau von Vorräten und Ware",Cash(-e.StockChange),Ink);  // ↳ Ruft Pair auf
        Pair("Kredit abzüglich Tilgung",Cash(e.Funding),Ink);  // ↳ Ruft Pair auf
        Pair("Veränderung der Kasse",Cash(e.CashChange),e.CashChange<0?Rust:Green,true);  // ↳ Ruft Pair auf
    }  // ↳ Ende von ResultSheet

    void BalancePage(BalanceSheet b){  // ↳ Definiert die Aktion BalancePage
        T("Bilanz",546,208,200,23,Ink,false,true);  // ↳ Zeichnet den Text „Bilanz“
        T($"Stand heute   ·   Bücher seit Tag {b.Since}",750,210,695,16,Green,false,false,true);  // ↳ Ruft T auf
        Box(546,236,437,330,Leaf,14);  // ↳ Ruft Box auf
        Box(1008,236,437,330,Leaf,14);  // ↳ Ruft Box auf
        T("VERMÖGEN",566,266,300,14,Green);  // ↳ Zeichnet den Text „VERMÖGEN“
        T("KAPITAL",1028,266,300,14,Green);  // ↳ Zeichnet den Text „KAPITAL“
        int ly=300,ry=300;  // ↳ Legt ly, ry vom Typ int an
        void Asset(string label,decimal value){  // ↳ Definiert die lokale Funktion Asset
            T(label,566,ly,250,16,Fade);T(Euro.Show(value),820,ly,143,16,Ink,false,false,true);ly+=27;  // ↳ Ruft T auf
        }  // ↳ Ende von Asset
        void Capital(string label,string value,Color tone){  // ↳ Definiert die lokale Funktion Capital
            T(label,1028,ry,250,16,Fade);T(value,1282,ry,143,16,tone,false,false,true);ry+=27;  // ↳ Ruft T auf
        }  // ↳ Ende von Capital
        Asset("Kasse",b.Cash);  // ↳ Ruft Asset auf
        Asset("Vorräte",b.Supplies);  // ↳ Ruft Asset auf
        Asset("Auf Beet, im Stall und am Herd",b.Growing);  // ↳ Ruft Asset auf
        Asset("Ware im Lager",b.Goods);  // ↳ Ruft Asset auf
        int classes=b.Fixed.Length>4?3:b.Fixed.Length;  // ↳ Initialisiert classes mit je nach b.Fixed.Length>4 entweder 3 oder b.Fixed.Length
        foreach(var item in b.Fixed.OrderByDescending(x=>x.Amount).Take(classes))Asset(item.Name,item.Amount);  // ↳ Verarbeitet jedes item aus b.Fixed.OrderByDescending(x=>x.Amount)…
        if(b.Fixed.Length>classes)Asset("Weitere Anlagen",b.Fixed.OrderByDescending(x=>x.Amount).Skip(classes).Sum(x=>x.Amount));  // ↳ Ruft Asset auf, falls b.Fixed.Length>classes
        T("Summe Vermögen",566,536,250,18,Ink,false,true);  // ↳ Zeichnet den Text „Summe Vermögen“
        T(Euro.Show(b.Total),820,536,143,18,Ink,false,true,true);  // ↳ Ruft T auf
        Capital("Kredit",Euro.Show(b.Debt),b.Debt>0?Rust:Ink);  // ↳ Ruft Capital auf
        Capital("Eigenkapital zu Beginn",Euro.Show(b.Opening),Ink);  // ↳ Ruft Capital auf
        Capital($"Ergebnis seit Tag {b.Since}",Cash(b.Earned),b.Earned<0?Rust:Green);  // ↳ Ruft Capital auf
        if(b.Unexplained!=0){  // ↳ Führt den Zweig aus, wenn b.Unexplained!=0
            Capital("Nicht gebuchte Änderungen",Cash(b.Unexplained),Rust);  // ↳ Ruft Capital auf
            ry=Paragraph("Geld, das ohne Buchung in die Kasse kam oder sie verließ.",1028,ry,400,Fade,14,19)+6;  // ↳ Setzt ry auf Paragraph("Geld, das ohne Buchung in die…
        }  // ↳ Ende von Bedingung b.Unexplained!=0
        Capital("Eigenkapital heute",Euro.Show(b.Equity),b.Equity<0?Rust:Green);  // ↳ Ruft Capital auf
        EnterpriseEquity=b.EquityPercent switch{  // ↳ Erst für die Anzeige auf eine Nachkommastelle runden.
            null=>"Nicht berechenbar",  // ↳ Ohne Vermögen gibt es keine Bezugsgröße.
            >0 and <0.1m=>"< 0,1 %",  // ↳ Kleine positive Anteile bleiben von null unterscheidbar.
            <0 and >-0.1m=>"> −0,1 %",  // ↳ Eine geringe Unterdeckung behält ihr Vorzeichen.
            >99.9m and <100=>"> 99,9 %",  // ↳ Bei noch offenem Kredit keine vollständige Eigenfinanzierung anzeigen.
            decimal share=>share.ToString("0.#",System.Globalization.CultureInfo.GetCultureInfo("de-DE"))+" %"  // ↳ Verwendet dieselbe Schreibweise wie die Produktkennzahlen.
        };  // ↳ Ende der Quotendarstellung.
        Capital("Eigenkapitalquote",EnterpriseEquity,b.Equity<0?Rust:Ink);  // ↳ Zeigt den Anteil direkt unter dem aktuellen Eigenkapital.
        T("Eigenkapital heute ÷ Summe Vermögen",1028,505,397,15,Fade);  // ↳ Beide Beträge stehen in derselben Bilanz.
        T("Summe Kapital",1028,536,250,18,Ink,false,true);  // ↳ Zeichnet den Text „Summe Kapital“
        T(Euro.Show(b.Equity+b.Debt),1282,536,143,18,Ink,false,true,true);  // ↳ Ruft T auf
        void List(int x,string title,IReadOnlyList<AmountLine> rows,string empty){  // ↳ Definiert die lokale Funktion List
            T(title,x,598,417,14,Green);  // ↳ Ruft T auf
            if(rows.Count==0)T(empty,x,628,417,15,Fade);  // ↳ Ruft T auf, falls rows.Count==0
            int y=628,shown=rows.Count>5?4:rows.Count;  // ↳ Legt y, shown vom Typ int an
            foreach(var row in rows.Take(shown)){  // ↳ Verarbeitet jedes row aus rows.Take(shown)
                T(row.Name,x,y,270,16,Ink);T(Euro.Show(row.Amount),x+274,y,143,16,Ink,false,false,true);y+=26;  // ↳ Ruft T auf
            }  // ↳ Ende von Schleife über rows.Take(shown)
            if(rows.Count>shown){  // ↳ Führt den Zweig aus, wenn rows.Count>shown
                T(rows.Count-shown==1?"Ein weiterer Posten":$"Weitere {rows.Count-shown} Posten",x,y,270,16,Fade);  // ↳ Nennt die nicht gezeigten Zeilen, bei genau einer in der Einzahl (BP-105.06).
                T(Euro.Show(rows.Skip(shown).Sum(r=>r.Amount)),x+274,y,143,16,Ink,false,false,true);  // ↳ Ruft T auf
            }  // ↳ Ende von Bedingung rows.Count>shown
        }  // ↳ Ende von List
        List(566,"VORRÄTE ZUM EINKAUFSWERT",V.SupplyCosts(),"Kein zugekaufter Vorrat.");  // ↳ Ruft List auf
        List(1028,"KOSTEN AUF BEET, STALL UND HERD",V.GrowingCosts(),"Zurzeit ist nichts in Arbeit.");  // ↳ Ruft List auf
    }  // ↳ Ende von BalancePage

    void ToolBoard(){  // ↳ Die bereits entladenen Arbeitsgeräte mit Zustand und Wartungskosten auflisten.
        var tools=V.FarmTools().ToArray();enterpriseShown=tools.Length;  // ↳ Die Kasse und das Lager an der Marktrampe genügen nicht.
        const int rows=5;toolPage=Math.Clamp(toolPage,0,Math.Max(0,(tools.Length-1)/rows));  // ↳ Auch mit allen Geräten bleibt die Liste vollständig erreichbar.
        PageBar("Werkzeuge am Hof",546,192,645,tools.Length,toolPage,rows,n=>toolPage=n);  // ↳ In der ersten Zeile zwischen den Geräteseiten wechseln.
        ToggleButton(546,243,336,42,V.UpkeepRule?"Verschleiß an":"Verschleiß aus",()=>App.Act(V.SetUpkeepRule(!V.UpkeepRule),true),V.UpkeepRule,  // ↳ Die freiwillige Hofregel mit dem Kühlfenster teilen.
            size:17,control:"Werkzeugverschleiß",advice:"Schaltet Verschleiß und Wartung für Kühlzellen und Handwerkzeuge gemeinsam um.");  // ↳ Keinen zweiten Regelsatz für dieselbe Ausrüstung anlegen.
        T("Gilt auch für die Kühlzellen des Hofs.",900,264,542,16,Fade);  // ↳ Die Wirkung auf andere Anlagen vor dem Umschalten zeigen.
        if(tools.Length==0)Hint("Kaufe im Fachmarkt ein Werkzeug und hole es an der Ausgabe ab. Nach dem Entladen siehst du hier seinen Zustand.",546,350,804,Ink,18,26);  // ↳ Von der leeren Liste zum Kauf führen.
        int y=304;  // ↳ Die Zeilen bleiben unterhalb der Wahl der Hofregel.
        foreach(var card in tools.Skip(toolPage*rows).Take(rows)){  // ↳ Für jedes Gerät nur eine Zeile vorsehen.
            var q=V.ToolService(card.Id);var spec=card.Implement!;  // ↳ Preis und Sperre stammen aus der tatsächlichen Wartungsprüfung.
            string state=!V.UpkeepRule?"Regel aus":q.Broken?"Ausgefallen":q.Wear>=Valley.WearDue?"Wartung fällig":"In Ordnung";  // ↳ Im ausgeschalteten Zustand bleibt der alte Stand sichtbar.
            T(q.Name,556,y+15,349,17,Ink,false,true);T(Valley.Label(spec.Action),556,y+39,349,15,Fade);  // ↳ Die passende Tätigkeit steht beim gekauften Gerät.
            T($"{q.Wear} % · {state}",916,y+15,243,16,q.Broken&&V.UpkeepRule?Rust:Ink);  // ↳ Den gespeicherten Verschleiß unabhängig vom Schalter zeigen.
            T(q.Broken&&V.UpkeepRule?"Normales Tempo":$"+{spec.Percent} % Tempo",916,y+39,243,15,Fade);  // ↳ Der Ausfall kostet nur den Bonus der Handarbeit.
            if(V.UpkeepRule&&q.Wear>0)Button(1160,y+4,282,43,(q.Broken?"Reparieren":"Warten")+" · "+Euro.Show(q.Price),()=>App.Act(V.ServiceTool(q),true),  // ↳ Die bezahlte Handlung an die dargestellte Vorschau binden.
                blocked:q.Ok?null:q.Reason,size:16,control:"Werkzeug warten "+q.Id,advice:"Bucht die angezeigte Instandhaltung einmal und setzt den Verschleiß zurück.");  // ↳ Laufende Einsätze und eine knappe Kasse sperren die Zahlung.
            DrawLine(new(546,y+56),new(1445,y+56),Line,1);y+=66;  // ↳ Fünf Zeilen ohne Überdeckung voneinander trennen.
        }  // ↳ Ende der sichtbaren Geräte.
        Hint("Ein abgeschlossener Einsatz mit Werkzeug zählt einen Prozentpunkt, auch beim Personal. Ab 70 % ist Wartung fällig. Bei 100 % arbeitest du ohne Zeitvorteil weiter. Wartung kostet 5 %, Reparatur 20 % des regulären Kaufpreises.",546,664,883,Fade,16,23);  // ↳ Verschleiß und Abschreibung im Hofbuch trennen.
    }  // ↳ Ende der Werkzeugpflege.
    void AssetBoard(){  // ↳ Definiert die Aktion AssetBoard
        LinkButton(1205,187,237,42,toolsOpen?"Zur Anlagenliste":"Werkzeuge",()=>toolsOpen=!toolsOpen,size:17,control:toolsOpen?"Zur Anlagenliste":"Werkzeuge am Hof");  // ↳ Die Werkzeugpflege ohne zusätzliche Registerkarte anbieten.
        if(toolsOpen){ToolBoard();return;}  // ↳ Die vorhandene Anlagenrechnung beim Zurückkehren bewahren.
        var cards=V.AssetRegister();  // ↳ Initialisiert cards mit V.AssetRegister()
        enterpriseShown=cards.Count;  // ↳ Setzt enterpriseShown auf cards.Count
        PageBar("Anlagen und Abschreibung",546,192,645,cards.Count,assetPage,8,n=>assetPage=n);  // ↳ Ruft PageBar auf
        if(cards.Count==0){  // ↳ Führt den Zweig aus, wenn cards.Count==0
            T("Noch keine Anlagen",546,318,860,27,Ink,false,true);  // ↳ Zeichnet den Text „Noch keine Anlagen“
            Hint("Gebäude, Kühltechnik, Geräte, Obstbäume und Tiere stehen hier mit Anschaffungswert, Abschreibung und Zeitwert. Der Kauf ist kein Aufwand. Die Abschreibung verteilt ihn auf die Nutzungsdauer.",546,372,780,Fade,20,28);  // ↳ Ruft Hint auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung cards.Count==0
        assetPage=Math.Clamp(assetPage,0,(cards.Count-1)/8);  // ↳ Setzt assetPage auf den begrenzten Wert aus (assetPage,0,(cards.Count-1)/8)
        string[] heads=["Anlage","Art","Kauf","Anschaffung","Abgeschrieben","Zeitwert","Restdauer"];  // ↳ Initialisiert heads mit ["Anlage","Art","Kauf","Anschaffung"…
        int[] hx=[556,738,924,1008,1118,1236,1336],hw=[176,180,78,104,112,94,105];  // ↳ Legt hx, hw vom Typ int[] an
        for(int i=0;i<heads.Length;i++)T(heads[i],hx[i],258,hw[i],15,Fade,false,false,i>1);  // ↳ Wiederholt den Schritt, solange i<heads.Length
        int y=298;  // ↳ Initialisiert y mit 298
        foreach(var a in cards.Skip(assetPage*8).Take(8)){  // ↳ Verarbeitet jedes a aus cards.Skip(assetPage*8).Take(8)
            DrawLine(new(546,y-20),new(1445,y-20),Line,1);  // ↳ Ruft DrawLine auf
            T(a.Collective?"Sammelposten":a.Name,hx[0],y,hw[0],16,Ink,false,true);  // ↳ Ruft T auf
            T(Valley.AssetClass(a.Kind),hx[1],y,hw[1],15,Fade);  // ↳ Ruft T auf
            T((a.Collective?"bis Tag ":"Tag ")+a.Day,hx[2],y,hw[2],15,Ink,false,false,true);  // ↳ Ruft T auf
            T(Euro.Show(a.Cost),hx[3],y,hw[3],16,Ink,false,false,true);  // ↳ Ruft T auf
            T(Euro.Show(a.Worn),hx[4],y,hw[4],16,Ink,false,false,true);  // ↳ Ruft T auf
            T(Euro.Show(a.Worth),hx[5],y,hw[5],16,Green,false,true,true);  // ↳ Ruft T auf
            T(a.Life==0?"kein Verschleiß":a.Left+" Tage",hx[6],y,hw[6],15,Fade,false,false,true);  // ↳ Ruft T auf
            y+=38;  // ↳ Ergänzt y um 38
        }  // ↳ Ende von Schleife über cards.Skip(assetPage*8).Take…
        Box(546,618,899,48,Leaf,12);  // ↳ Ruft Box auf
        T("Alle Anlagen",556,642,300,18,Green,false,true);  // ↳ Zeichnet den Text „Alle Anlagen“
        T(Euro.Show(cards.Sum(a=>a.Cost)),hx[3],642,hw[3],17,Ink,false,true,true);  // ↳ Ruft T auf
        T(Euro.Show(cards.Sum(a=>a.Worn)),hx[4],642,hw[4],17,Ink,false,true,true);  // ↳ Ruft T auf
        T(Euro.Show(cards.Sum(a=>a.Worth)),hx[5],642,hw[5],17,Green,false,true,true);  // ↳ Ruft T auf
        Hint("Die Abschreibung verteilt den Kaufpreis gleichmäßig auf die Nutzungsdauer und beginnt am Tag nach dem Kauf. Wege, Zäune, Leuchten, Bauteile, Zierpflanzen und Tiere einer Woche bilden einen Sammelposten. Grundstücke verlieren keinen Wert. Beim Abbau wird der Restwert ausgebucht.",546,696,880,Fade,15,21);  // ↳ Ruft Hint auf
    }  // ↳ Ende von AssetBoard
}  // ↳ Ende von Hud
