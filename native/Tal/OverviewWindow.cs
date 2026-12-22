using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Betriebsübersicht im Hofbuch (BP-106.02). Das Fenster zeigt die Zeilen aus Valley.Overview() und rechnet
// selbst nichts. Jede Zeile führt mit "Zeigen" an die Stelle, an der sich die Ursache ändern lässt. Nennt sie ein
// einzelnes Beet, einen Baum oder den Stall, führt "Zum Beet" dorthin in die Hofansicht, nennt sie eine Person,
// öffnet "Zur Person" sie im Fenster Personal. Lieferungen führt zum Lieferplan des Fachmarkts, wo Bestellungen
// unterwegs und Engpässe der Lieferanten stehen (StoreWindow.cs, StorePane.Supply). Fehlt Ware für die nächste
// Vertragslieferung, öffnet "Zeigen" den Dorfhandel gleich mit dem laufenden Liefervertrag (VillageMarket.cs, dealView).
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // Eigene Seite im Hofbuch hinter Kette (6) und Betrieb (7).
    internal const int OverviewTab=8;  // ↳ Initialisiert OverviewTab mit 8
    static readonly string[] overviewLevels=["ruhig","beachten","wichtig","dringend"];  // ↳ Initialisiert overviewLevels mit ["ruhig","beachten","wichtig","dringend"]
    internal int ReviewTab=>reviewTab;  // ↳ ReviewTab liefert reviewTab
    internal int StaffPage=>staffTab;  // ↳ StaffPage liefert staffTab
    internal void OpenOverview()=>OpenReview(OverviewTab);  // ↳ OpenOverview liefert OpenReview(OverviewTab)
    // Für die Proben: Der Fachmarkt zeigt den Lieferplan.
    internal bool SupplyBoardOpen=>storePane==StorePane.Supply;  // ↳ Erkennt den geöffneten Lieferplan am aktiven Fachmarktreiter.

    const int SaleRows=6;  // ↳ Sechs Zeilen halten auch bei großer Schrift genug Abstand.
    IReadOnlyList<Valley.OutletReview>? saleList;  // ↳ Nur die geöffnete Übersicht hält den Vergleich.
    int salePosition;  // ↳ Die Rückkehr aus dem Ernteplan behält die Auswahl.
    internal Valley.OutletReview? DisplayedOutletReview=>saleList?.ElementAtOrDefault(salePosition);  // ↳ Belegt den tatsächlich gewählten Posten im Spieltest.
    void OpenOutletReview(){  // ↳ Ermittelt beim Öffnen einmal die aktuelle Lage des pausierten Hofs.
        saleList=V.MarketOverview();salePosition=0;  // ↳ Ein gültiger Saatentwurf steht vor den schon wachsenden Kulturen.
    }  // ↳ Ende OpenOutletReview.
    void OutletDestination(Valley.OutletReview row){  // ↳ Das Ziel muss vor dem Wechsel noch gelten.
        if(row.Plan!=null){  // ↳ Ein bestehender Entwurf wird nur gelesen.
            if(V.Diary.Sowing is not {} draft||draft.Site!=row.Bed||draft.Crop!=row.Crop||V.SowingOutlet(draft)==null){OpenOutletReview();return;}  // ↳ Keine Ersatzaussaat an einer anderen Stelle.
            App.SwitchTool("sow");ResumeSeedPlan(draft);seedOutlet=OutletPage.Market;return;  // ↳ Öffnet denselben Entwurf ohne Saatfreigabe.
        }  // ↳ Ende des Sprungs zum Saatplan.
        harvestDays=V.HarvestCalendar();  // ↳ Behalte die Übersicht für die direkte Rückkehr vom Erntetag.
        int day=harvestDays.ToList().FindIndex(h=>h.Day==row.Day);  // ↳ Neu ermittelte Daten statt einer alten Zeilennummer.
        int position=day<0?-1:harvestDays[day].Beds.ToList().FindIndex(b=>b.ForStorage&&b.Crop.Bed==row.Bed&&b.Crop.Crop==row.Crop&&b.Crop.Grade==row.Grade);  // ↳ Verweist genau auf diese Kultur und Güte.
        if(position<0){OpenOutletReview();return;}  // ↳ Bei einer inzwischen veränderten Ernte die Liste erneuern.
        PickHarvestDay(day);harvestBedPage=position/HarvestPageSize;reviewTab=HarvestCalendarTab;  // ↳ Zeigt den richtigen Tag auch auf einer späteren Seite.
    }  // ↳ Ende OutletDestination.
    void OutletReviewWindow(IReadOnlyList<Valley.OutletReview> rows){  // ↳ Waren am Hof, heutige Nachfrage und früheste Reife nebeneinander.
        Modal(233,65,1134,746,$"{S.Village}     /     Tag {F.Day}     /     Betriebsübersicht","Absatz prüfen");  // ↳ Gleiche Abmessungen wie im Hofbuch.
        LinkButton(1035,111,244,43,"Zur Übersicht",()=>saleList=null,control:"Absatz zur Übersicht");  // ↳ Die Rückkehr hat keine Buchungswirkung.
        if(DisplayedOutletReview is not {} item){  // ↳ Noch keine verwertbare Ernte oder kein gültiger Entwurf.
            T("Noch keine Ernte geplant",275,245,960,25,Ink,false,true);  // ↳ Ein leerer Hof hat keine messbare Absatzlücke.
            Hint("Säe ein Beet aus oder merke eine freie Fläche im Saatplan. Hier kannst du dann vor der Aussaat Preis, Lager und Kaufanfragen vergleichen.",275,304,896,Fade,19,29);  // ↳ Der nächste mögliche Schritt steht direkt im Fenster.
            return;  // ↳ Keine leere Tabelle.
        }  // ↳ Ende Leerzustand.
        int page=salePosition/SaleRows,start=page*SaleRows;  // ↳ Auswahl und sichtbare Seite gemeinsam verschieben.
        PageBar("Kulturen",263,204,367,rows.Count,page,SaleRows,p=>salePosition=p*SaleRows);  // ↳ Ein Seitenwechsel wählt den ersten sichtbaren Posten.
        for(int i=start;i<Math.Min(start+SaleRows,rows.Count);i++){  // ↳ Nur die sichtbaren Zeilen zeichnen.
            int index=i;var line=rows[i];int y=254+(i-start)*79;  // ↳ Die Kennung bleibt bei der Auswahl eindeutig.
            string when=line.Plan==null?$"Tag {line.Day}":"Saatplan";  // ↳ Entwurf und bereits angelegte Beete erkennbar trennen.
            ChoiceButton(263,y,367,44,Valley.Content.Goods[line.Crop].Name,()=>salePosition=index,i==salePosition,size:17,control:"Absatzposten "+index);  // ↳ Kein Start einer Tätigkeit durch die Auswahl.
            T($"{when}   ·   {line.Units} Stück   ·   Güte {Valley.Content.Quality[line.Grade]}",278,y+60,350,15,Fade);  // ↳ Mehrere Reifetage derselben Kultur bleiben getrennt.
        }  // ↳ Ende der Auswahlliste.
        var market=item.Market;bool mismatch=item.TooLate||item.WrongGrade;  // ↳ Prüft Termin und Güte unabhängig.
        Box(660,200,674,105,Pine,12);  // ↳ Preis und Datumsbezug direkt zusammenhalten.
        T($"Heute · {Valley.Content.Goods[item.Crop].Name} · Güte {Valley.Content.Quality[item.Grade]}",685,231,624,19,Milk);  // ↳ Die gewählte Kultur bleibt im Detail sichtbar.
        T($"{Euro.Show(market.Unit)} für das erste Stück",685,271,624,24,Milk,false,true);  // ↳ Vermeidet eine Multiplikation mit später fallenden Stückpreisen.
        T($"Frühestens Tag {item.Day}   ·   {item.Units} Stück erwartet",670,341,654,19,Ink,false,true);  // ↳ Beschreibt eine Prognose.
        T(item.Plan is {} p?$"Für Verträge geplant {p.Allocated}   ·   offen {p.Unsecured}":"Laut Ernteplan · vor Abzug der Abholungen",670,378,654,17,Fade);  // ↳ Bruttoernte und Nettoplanung werden nicht vermischt.
        T($"Frei in allen Güten   ·   Haus {market.Home}   ·   gekühlt {market.Cold}",670,425,654,17,Ink);  // ↳ Freie Ware je Lager ohne Reservierungen.
        T($"Heute in Dorfvorräte gegangen   ·   {market.Local} Stück",670,459,654,17,Ink);  // ↳ Beobachtete Käufe sind keine Zusage.
        T(market.Requested==0?"Keine offene Kaufanfrage":$"Gesucht bis Tag {market.Until}   ·   {market.Requested} Stück in Güte {Valley.Content.Quality[market.RequestGrade]}",670,513,654,18,mismatch?Rust:Ink,false,true);  // ↳ Bereits angenommene Anfragen werden vom gemeinsamen Fachweg ausgeschlossen.
        string risk=item.TooLate?(item.WrongGrade?"Die Anfrage endet vor der Reife. Auch die Güte weicht ab.":"Die Anfrage endet vor der frühesten Reife."):item.WrongGrade?"Die angefragte Güte weicht ab.":  // ↳ Beide Abweichungen bleiben beim gemeinsamen Auftreten sichtbar.
            item.Plan!=null?market.Advice:market.Home+market.Cold>0?"Es ist noch Ware frei. Prüfe Abholungen und Haltbarkeit vor der nächsten Ernte.":"Prüfe die Nachfrage am Erntetag erneut.";  // ↳ Kein Absatzversprechen allein aufgrund eines heutigen Angebots.
        Hint(risk,670,548,644,mismatch||market.Warn?Rust:Ink,17,25);  // ↳ Benennt die Ursache zusätzlich zur Farbe.
        T("Der Preis kann sich bis zur Ernte ändern.",670,646,652,16,Fade);  // ↳ Den heutigen Preis von gebundenen Beträgen abgrenzen.
        Button(670,681,319,50,item.Plan==null?"Zum Erntetag":"Zum Saatplan",()=>OutletDestination(item),true,control:"Absatz zum Plan");  // ↳ Öffnet nur den passenden Plan.
    }  // ↳ Ende OutletReviewWindow.
    void OverviewWindow()  // ↳ Definiert die Aktion OverviewWindow
    {  // ↳ Beginn von OverviewWindow
        if(saleList!=null){OutletReviewWindow(saleList);return;}  // ↳ Eine eigene Seite hält die neun Lagezeilen übersichtlich.
        var lines=V.Overview();  // ↳ Initialisiert lines mit V.Overview()
        Modal(233,65,1134,746,$"{S.Village}    /    Tag {F.Day}    /    {Euro.Show(F.Money)}","Betriebsübersicht");  // ↳ Ruft Modal auf
        LinkButton(951,111,160,43,"Regeln",()=>OpenRules(),control:"Übersicht Regeln",  // ↳ Ruft LinkButton auf
            advice:"Betriebsregeln melden sich in der Hofpost, sobald ein Beet zu trocken wird, Saat knapp wird oder Ernte reif ist.");  // ↳ Übergibt "Betriebsregeln melden sich in der Hofpost…
        LinkButton(781,111,160,43,"Ursachen",()=>OpenCauses(),control:"Übersicht Ursachen",  // ↳ Ruft LinkButton auf
            advice:"Was Güte und Ernte jedes Beets bestimmt, aus derselben Rechnung wie Wachstum und Ernte.");  // ↳ Übergibt "Was Güte und Ernte jedes Beets bestimmt,…
        LinkButton(1121,111,160,43,"Tagesbuch",()=>reviewTab=0,control:"Übersicht Tagesbuch");  // ↳ Ruft LinkButton auf
        for(int i=0;i<lines.Count;i++){  // ↳ Wiederholt den Schritt, solange i<lines.Count
            var line=lines[i];  // ↳ Initialisiert line mit lines[i]
            float y=192+i*62;  // ↳ Initialisiert y mit 192+i*62
            Box(263,y+5,6,48,ChainTint(line.Level),3);  // ↳ Ruft Box auf
            // Mit laufender Lieferung wird der Zeilentitel zum Verweis. Er steht auf der Höhe der anderen Titel und lässt die Stufe darunter frei (BP-105.04).
            if(line.Target=="deal"&&V.OnTheRoad.Count>0)LinkButton(281,y-12,LinkFit(line.Title,16),28,line.Title,()=>ShowOverview("freight"),size:16,control:"Übersicht Nachschub",advice:"Zur Nachbestellung im Fachmarkt. Zeigen öffnet die Vertragslücke.");  // ↳ Die gefährdete Hofabholung bleibt das vorrangige Ziel, der Pfeil steht wie bei allen Verweisen vor dem Titel.
            else T(line.Title,283,y+2,206,19,Ink,false,true);  // ↳ Ruft T auf
            T(overviewLevels[line.Level],283,y+30,206,15,line.Level>=2?Rust:Fade);  // ↳ Ruft T auf
            float width=line.Site>0||line.Person!=""?558:688;  // ↳ Initialisiert width mit je nach line.Site>0||line.Person!… entweder 558 oder 688
            T(line.Value,499,y+2,width,19,Ink);  // ↳ Ruft T auf
            T(line.Cause,499,y+30,width,15,Fade);  // ↳ Ruft T auf
            if(line.Site>0){  // ↳ Führt den Zweig aus, wenn line.Site>0
                int site=line.Site;  // ↳ Initialisiert site mit line.Site
                LinkButton(1067,y+7,130,44,PlaceLabel(site),()=>App.Inspect(site,true),size:16,control:"Übersicht Ort "+line.Title,  // ↳ Ruft LinkButton auf
                    advice:"Zeigt diesen Ort in der Hofansicht und öffnet seine Angaben.");  // ↳ Übergibt "Zeigt diesen Ort in der Hofansicht und…
            }else if(line.Person!=""){  // ↳ Ende von Bedingung line.Site>0
                string key=line.Person;  // ↳ Initialisiert key mit line.Person
                LinkButton(1067,y+7,130,44,"Zur Person",()=>OpenStaff(0,key),size:16,control:"Übersicht Person "+line.Title,  // ↳ Ruft LinkButton auf
                    advice:"Öffnet diese Person im Fenster Personal.",across:true);  // ↳ ↗ hinüber wie der Verweis zum Ort darüber (BP-105.05).
            }  // ↳ Ende von Bedingung line.Person!=""
            string target=line.Target;  // ↳ Initialisiert target mit line.Target
            Button(1207,y+7,130,44,"Zeigen",()=>ShowOverview(target),size:16,control:"Übersicht "+line.Title,  // ↳ Bietet „Zeigen“ als Aktion an
                advice:OverviewAdvice(target));  // ↳ Übergibt OverviewAdvice(target)
        }  // ↳ Ende von Zählschleife
        T("Zeigen führt zur Ursache. Pläne lösen keine Buchung aus.",263,764,582,16,Fade);  // ↳ Beide Planungswege sind lesend.
        Button(879,743,205,44,"Absatz",OpenOutletReview,size:17,control:"Übersicht Absatz",advice:"Heutige Preise und Kaufanfragen mit der nächsten Ernte vergleichen.");  // ↳ Erklärt den zusätzlichen Überblick ohne das Ziel einer bestehenden Zeile zu ändern.
        Button(1097,743,240,44,"Ernteplan",OpenHarvestCalendar,size:17,control:"Ernteplan",advice:"Vergleiche früheste Reife, Güte und Ertrag für jedes Beet.");  // ↳ Öffnet die Tagesgruppen direkt in der pausierten Übersicht.
    }  // ↳ Ende von OverviewWindow

    string PlaceLabel(int site)=>V.By(site)?.Kind switch{"apple"=>"Zum Baum","coop" or Pasture.Kind=>"Zum Stall",_=>"Zum Beet"};  // ↳ Hühnerstall und Offenstall heißen beide Stall, alles Übrige ist ein Beet.

    static string OverviewAdvice(string target)=>target switch{  // ↳ OverviewAdvice liefert den passenden Fall für target
        "finance"=>"Öffnet die Hofkasse mit Kassenprognose.",  // ↳ Für "finance" gilt "Öffnet die Hofkasse mit Kassenprognose."
        "staff"=>"Öffnet das Team im Fenster Personal.",  // ↳ Für "staff" gilt "Öffnet das Team im Fenster Personal."
        "tasks"=>"Öffnet die Aufgaben im Fenster Personal.",  // ↳ Für "tasks" gilt "Öffnet die Aufgaben im Fenster Personal."
        "freight"=>"Öffnet den Lieferplan im Fachmarkt mit den Bestellungen unterwegs.",  // ↳ Für "freight" gilt "Öffnet den Lieferplan im Fachmarkt mit…
        "deal"=>"Vergleiche im Dorfhandel Lager, erwartete Ernte und fehlende Stücke bis zum Abholabend.",  // ↳ Verweist zur Ursache der Warnung in der Wochenliste.
        "store"=>"Öffnet Handel und Vorräte.",  // ↳ Für "store" gilt "Öffnet Handel und Vorräte."
        "harvest"=>"Wählt die Ernte als Werkzeug.",  // ↳ Für "harvest" gilt "Wählt die Ernte als Werkzeug."
        "plants"=>"Öffnet den Gießplan.",  // ↳ Für "plants" gilt "Öffnet den Gießplan."
        "causes"=>"Öffnet die Ursachen für Güte und Ertrag je Beet.",  // ↳ Für "causes" gilt "Öffnet die Ursachen für Güte und Ertrag…
        _=>"Öffnet die Wirkungskette mit Ursache und Rat."  // ↳ Für _ gilt "Öffnet die Wirkungskette mit Ursache und…
    };  // ↳ Ende von OverviewAdvice

    void ShowOverview(string target){  // ↳ Definiert die Aktion ShowOverview
        switch(target){  // ↳ Wählt den Fall für target
            case "finance":OpenFinance();break;  // ↳ Behandelt den Wert "finance"
            case "staff":OpenStaff();break;  // ↳ Behandelt den Wert "staff"
            case "tasks":OpenStaff(1);break;  // ↳ Behandelt den Wert "tasks"
            case "freight":  // ↳ Eine Nachbestellung des Marktes darf den privaten Warenkorb nicht ändern.
                var farm=V;var parent=detailReturn;bool rest=reviewBack;var focus=farm.SupplyFocus();  // ↳ Erneut am tatsächlichen Hof prüfen.
                OpenStore(pane:StorePane.Supply);  // ↳ Ohne Artikelschlüssel öffnen, damit keine Einkaufsposition hinzukommt.
                if(focus.Load is {} load){product=load.Key;storeQty=shoppingList.Find(x=>x.Key==product)?.Units??1;}  // ↳ Auch die Regalauskunft betrifft die betroffene Ware.
                overviewOrder=focus.Load;overviewArrival=focus.Day;  // ↳ Vollständige Sendung einschließlich ursprünglicher Fälligkeit und Menge.
                detailReturn=(farm,"Zur Betriebsübersicht",()=>{  // ↳ Der Einstieg in die Übersicht kann selbst einen Rückweg haben.
                    if(V!=farm)return;OpenReview(OverviewTab,rest);detailReturn=parent;  // ↳ Bei Hofwechsel keine fremde Bestellung oder Navigation übernehmen.
                });  // ↳ Ende des Rückwegs.
                break;  // ↳ Kein Wechsel in einen anderen Handelsbereich.  // ↳ Öffnet den Lieferplan direkt über die Hofübersicht.
            case "deal":dealView=true;dealStamp=null;App.Open("village");SelectAgreement(V.DealPriority().Contract);break;  // ↳ Behandelt den Wert "deal"
            case "store":App.Open("shop");break;  // ↳ Behandelt den Wert "store"
            case "harvest":App.SwitchTool("harvest");break;  // ↳ Behandelt den Wert "harvest"
            case "plants":App.SwitchTool("water");break;  // ↳ Behandelt den Wert "plants"
            case "causes":OpenCauses();break;  // ↳ Behandelt den Wert "causes"
            default:OpenChain("",target.StartsWith("chain:",StringComparison.Ordinal)?target[6..]:"");break;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für target
    }  // ↳ Ende von ShowOverview
}  // ↳ Ende von Hud
