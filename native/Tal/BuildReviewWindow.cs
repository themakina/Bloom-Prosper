using Bloom;  // ↳ Bindet die Euroanzeige für die Preisübersicht ein.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

public partial class Hud  // ↳ Erweitert die Spieloberfläche um den Vergleich der beiden Bauweisen.
{  // ↳ Beginn der Bauansicht.
    internal BuildReview? ReviewPage{get;private set;}  // ↳ Hält den geöffneten Bauvergleich während der Spielpause konstant.
    Site? reviewSite;  // ↳ Bewahrt genau den gewählten Entwurf mit seinen Modulen und seiner Ausrichtung.
    bool nextBuildStep;  // ↳ Merkt, ob nur der bevorstehende Montageschritt angezeigt wird.
    void ShowBuildReview(Site site,bool next=false){  // ↳ Öffnet die Stückliste ohne Kauf oder Bauauftrag.
        Explain("construction",7);  // ↳ Nutzt die vorhandene Pausenansicht und deren Rückkehr zum Entwurf.
        if(!Explaining)return;  // ↳ Respektiert eine noch offene Pflichtentscheidung.
        reviewSite=site;nextBuildStep=next;  // ↳ Bindet den Vergleich an dieses Gebäude und den gewählten Arbeitsumfang.
        ReviewPage=V.ReviewBuild(site,next);  // ↳ Holt Kosten und Arbeitszeit bei jedem Umfangswechsel neu.
    }  // ↳ Ende der Vorbereitung der Stückliste.
    void BuildReviewWindow(){  // ↳ Zeigt vor dem Bau dieselbe Aufstellung wie an der abgesteckten Baustelle.
        if(reviewSite is not {} site||ReviewPage is not {} page)return;  // ↳ Zeichnet nur die vollständig geöffnete Ansicht.
        var q=page.Plan;  // ↳ Verwendet die aktuelle Bauphase und die Anzahl der einzelnen Module.
        bool placed=q.Id>0;  // ↳ Die Bestellung setzt einen bereits abgesteckten Platz voraus.
        T(q.Name+"   /   "+(placed?"Baustelle "+q.Id:"Bauvergleich"),184,225,746,28,Ink,false,true);  // ↳ Ordnet den Vergleich dem Gebäudenamen und gegebenenfalls der Baustellennummer zu.
        ChoiceButton(936,202,242,44,"Nächster Schritt",()=>ShowBuildReview(site,true),nextBuildStep,control:"Ein Bauschritt");  // ↳ Beschränkt die Einkaufsliste auf das nächste Modul der aktuellen Phase.
        ChoiceButton(1190,202,226,44,"Gesamter Rest",()=>ShowBuildReview(site),!nextBuildStep,control:"Restlicher Bau");  // ↳ Bezieht den gesamten Restbedarf wieder ein.
        T($"Als Nächstes   ·   {q.Phase}   ·   {page.NextMinutes:0.##} Spielminuten",184,283,770,20,Green,false,true);  // ↳ Nennt Bauphase, Modul und Zeit bis zur nächsten sichtbaren Änderung.
        T($"{q.Step} von {q.Total} Schritten fertig   ·   noch {page.Minutes:0.##} Spielminuten Montage",184,315,769,18,Ink);  // ↳ Trennt die verbleibende Montagezeit von den bereits abgeschlossenen Arbeitsschritten.
        T("Bauteil",195,372,205,16,Fade);  // ↳ Beschriftet die Materialspalte.
        string[] labels=["Bedarf","Vor Ort","Zulauf","Am Hof","Kaufen"];  // ↳ Macht die Aufteilung der benötigten Packungen nachvollziehbar.
        for(int i=0;i<labels.Length;i++)T(labels[i],406+i*80,372,74,16,i==4?Green:Fade,true);  // ↳ Ordnet jede Mengenangabe der passenden Spalte zu.
        T("Preis",811,372,117,16,Green,true);  // ↳ Beschriftet die Spalte für die Kosten des Zukaufs.
        int y=392;  // ↳ Reserviert Platz für alle sechs Materialarten der Küche.
        foreach(var row in page.Supply){  // ↳ Zeigt nur die im gewählten Umfang benötigten Teile.
            Box(184,y,754,39,Milk,7);  // ↳ Hinterlegt die zusammengehörigen Mengen eines Baustoffs.
            T(Valley.RangeGoods[row.Key].Name,195,y+19,206,16,Ink);  // ↳ Zeigt den Packungsnamen aus dem Fachmarkt.
            int[] n=[row.Need,row.Local,row.Delivery,row.Home,row.Buy];  // ↳ Zerlegt den Bedarf in die vier einander ausschließenden Quellen.
            for(int i=0;i<n.Length;i++)T(n[i].ToString(),406+i*80,y+19,74,17,i==4?Green:Ink,true);  // ↳ Betont die noch zu kaufende Anzahl.
            T(Euro.Show(row.Cost),811,y+19,117,17,Green,true);  // ↳ Nennt nur den Preis der fehlenden Menge.
            y+=44;  // ↳ Lässt zwischen den Materialzeilen einen schmalen Abstand.
        }  // ↳ Ende der Materialzeile.
        Paragraph("Zulauf umfasst bezahlte Lieferungen. Teile am Hof müssen noch zum Bauplatz. Wege und Transport sind im Vergleich nicht enthalten.",184,681,750,Fade,3,16,21);  // ↳ Erklärt bezahlte Lieferungen und die Grenze der Kostenschätzung.
        Box(960,262,456,459,Pine,18);  // ↳ Hinterlegt den Vergleich der beiden Bauweisen und den nächsten Schritt.
        void LineItem(string label,string amount,int top){  // ↳ Zeigt Geldbeträge rechtsbündig neben ihrem Zweck.
            T(label,983,top,221,17,Milk);  // ↳ Nennt den Bezug des Geldbetrags.
            T(amount,1206,top,185,18,Ochre,false,true,true);  // ↳ Richtet auch größere Beträge am rechten Kassenrand aus.
        }  // ↳ Ende der Betragszeile.
        LineItem(placed?"Auftrag zum Vergleich":"Auftrag sofort",Euro.Show(q.Turnkey),302);  // ↳ Nennt den Direktpreis auf der Baustelle nur noch als Vergleichswert.
        LineItem(q.Fee>0?"Material und Baugebühr":"Material insgesamt",Euro.Show(q.Materials+q.Fee),338);  // ↳ Der Eigenbau trägt dieselbe Baugebühr wie der Auftrag, der Vorteil bleibt Grundpreis minus Material.
        LineItem("Preisvorteil Eigenbau",Euro.Show(q.Saving),374);  // ↳ Vergleicht den Direktpreis mit dem gesamten Materialwert.
        DrawLine(new(983,401),new(1393,401),Sub,1);  // ↳ Trennt Gesamtpreise und noch offene Zahlungen.
        LineItem(nextBuildStep?"Zukauf für Schritt":"Zukauf bis zum Ende",Euro.Show(page.Cost),433);  // ↳ Passt die Beschriftung der Einkaufskosten an den gewählten Umfang an.
        decimal rest=F.Money-page.Cost-(placed?0:q.Fee);  // ↳ Prüft die Kasse gegen den offenen Einkauf und vor dem Abstecken auch gegen die Baugebühr.
        LineItem(rest<0?"Zum Kauf fehlen":"Danach in der Kasse",Euro.Show(Math.Abs(rest)),469);  // ↳ Zeigt entweder den verbleibenden Kassenstand oder den fehlenden Betrag.
        Paragraph(page.Advice,983,523,409,Milk,5,17,22);  // ↳ Gibt eine zum Zustand der Baustelle passende Handlung an.
        Paragraph("Heute geschätzt. Erst an der Kasse zahlst du für die Teile.",983,652,410,Mint,3,16,20);  // ↳ Erklärt den Geltungszeitraum der Preise und den Zeitpunkt der Zahlung.
        Button(184,755,280,42,"Bauanleitung",()=>Explain("construction"),size:17,control:"Bauanleitung");  // ↳ Öffnet den allgemeinen Ablauf im selben Wegweiser.
        Button(480,755,450,42,placed?"Zurück zur Baustelle":"Zurück zum Grundriss",CloseGuide,!placed,size:17,control:"Bauvergleich schließen");  // ↳ Kehrt ohne Auftrag zum Grundriss oder zur Baustelle zurück.
        if(placed)Button(960,755,456,42,"Material prüfen",()=>{CloseGuide();OpenMaterials(q.Id);justPhase=nextBuildStep;},true,size:17,control:"Zum Materialbedarf");  // ↳ Öffnet für die Baustelle die Budgetprüfung mit dem gewählten Umfang.
        else T(StakeLine(q.Fee),960,776,456,17,Green);  // ↳ Nennt vor dem Einkauf, ob das Abstecken schon Geld kostet.
    }  // ↳ Ende des geöffneten Bauvergleichs.
    static string StakeLine(decimal fee)=>fee>0?$"Abstecken kostet {Euro.Show(fee)} Baugebühr.":"Abstecken ist kostenlos. Du kaufst noch nichts.";  // ↳ Satz unter dem Bauvergleich, mit oder ohne Baugebühr (BP-014.06).
    // Platzprobe der Baugebühr mit dem Betrag für zwanzig vorhandene Häuser: Der Hinweis im Bauplan hat zwei Zeilen
    // über den Schaltflächen, der Satz im Bauvergleich eine Zeile. Liefert den ersten Text, der nicht passt, sonst "".
    internal string FeeNoteMisfit(){  // ↳ Wird von der Spielprobe der Baugebühr aufgerufen.
        foreach(string kind in Valley.FeeKinds){  // ↳ Gewächshaus und Geräteschuppen haben verschiedene Sätze.
            decimal fee=Valley.Fee(kind,20);  // ↳ Vierstellige Beträge sind der breiteste Fall.
            string note=Valley.FeeText(kind,fee),line=StakeLine(fee);  // ↳ Beide Texte aus derselben Quelle wie im Spiel.
            if(Wrapped(note,Span,15,3)>2)return note;  // ↳ Breite und Schriftgrad des Hinweises im Bauplan.
            if(Body.GetStringSize(line,fontSize:17).X>456)return line;  // ↳ Breite des Satzes unter dem Bauvergleich.
        }  // ↳ Ende der beiden Gebäudearten.
        return "";  // ↳ Alles passt.
    }  // ↳ Ende von FeeNoteMisfit.
}  // ↳ Ende der Bauansicht.
