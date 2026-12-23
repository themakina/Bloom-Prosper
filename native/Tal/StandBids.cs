using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int compareAt;  // ↳ Legt compareAt vom Typ int an
    (Valley valley,int revision,int site,string key,int grade,int units,bool staff,bool valid,decimal asking,bool detail,bool available)? stallSignature;  // ↳ Legt stallSignature vom Typ (Valley valley,int revision,int site… an
    Trade? marketQuote,localQuote;  // ↳ Legt marketQuote, localQuote vom Typ Trade? an
    IReadOnlyList<StandBid> standBids=[];  // ↳ Initialisiert standBids mit []
    readonly Dictionary<int,Trade?> personal=[];  // ↳ Initialisiert personal mit []
    readonly Dictionary<int,CustomerVoice> heard=[];  // ↳ Satz je Haushalt zum gezeigten Gebot, mit den Geboten neu gerechnet (BP-066.13).
    internal IReadOnlyDictionary<int,CustomerVoice> StandHeard=>heard;  // ↳ Für die Clientprobe: genau die gezeigten Sätze.
    internal StandEstimate? StandAccount {get;private set;}  // ↳ Die Ansicht benutzt dieselbe geprüfte Menge wie die Gebote.
    internal decimal StandLoss {get;private set;}  // ↳ Nur die Unterdeckung des selbst gesetzten Preises wird hervorgehoben.
    bool showingAccount;  // ↳ Ersetzt die Zusagen während des Blicks auf die Belege.
    internal bool TestingPrices {get;private set;}  // ↳ Der Reiter gilt nur für den gerade geöffneten Vergleich.
    internal readonly record struct StandTrial(decimal Unit,int Buyers,decimal? Revenue,decimal? Rest,string? Block);  // ↳ Keine Übergabe bedeutet unbekannte Beträge statt eines fiktiven Umsatzes.
    internal StandTrial SavedTrial {get;private set;}  // ↳ Hält einen einzigen Stückpreis samt letzter Prüfung nur in diesem Fenster.
    StandTrial typedTrial;  // ↳ Verwendet das Angebot aus der ohnehin berechneten Haushaltsliste.
    internal StandTrial CurrentTrial=>showingAccount?typedTrial:default;  // ↳ Außerhalb der Ansicht gibt es keinen sichtbaren Preisversuch.
    const int StandPageSize=3;  // ↳ Drei Herkunftsblöcke lassen Platz für große Schrift und die Rückkehr zu den Geboten.
    bool showingStandGoods;  // ↳ Die Warenansicht ist ein eigener Reiter der Kostenkontrolle.
    int standGoodsPage;  // ↳ Seitenwechsel verändern weder Preiswunsch noch Verkaufsmenge.
    readonly record struct StandOriginRow(string Header,string Variety,string Origin);  // ↳ Drei kurze Zeilen je Posten trennen Stückzahl, Sorte und Herkunft.
    StandEstimate? goodsBasis;  // ↳ Nur der zuletzt angezeigte Kostenauszug liefert die zugehörige Ladung.
    StandOriginRow[] standGoods=[];  // ↳ Namen und Herkunftstexte nur beim ersten Blick auf eine neue Zusammenstellung aufbereiten.
    internal IReadOnlyList<string> StandOrigins=>showingStandGoods&&goodsBasis==StandAccount  // ↳ Für die Bedienprobe zählen ausschließlich die tatsächlich sichtbaren Zeilen.
        ?standGoods.Skip(standGoodsPage*StandPageSize).Take(StandPageSize).Select(r=>$"{r.Header} · {r.Variety} · {r.Origin}").ToArray():[];  // ↳ Verwendet die ausgegebenen Texte ohne eigene Herleitung der Herkunft.
    void CloseStandReview(){  // ↳ Der Rückweg belässt die normale Stückpreiseingabe im Handel.
        showingStandGoods=false;standGoodsPage=0;goodsBasis=null;standGoods=[];  // ↳ Beim Schließen auch die Verweise auf Chargen des bisherigen Hofs freigeben.
        SavedTrial=default;TestingPrices=false;showingAccount=false;  // ↳ Weder eine Reservierung noch eine Gesprächserinnerung entsteht.
    }  // ↳ Ende der vorübergehenden Gegenüberstellung.
    static StandTrial TestStandPrice(decimal unit,StandSheet sheet,decimal cost){  // ↳ Fasst nur Angebote für eine einzige Übergabe der gesamten Menge zusammen.
        if(sheet.Deals.Values.FirstOrDefault() is {} offer)  // ↳ Beim festen Stückpreis ist der Erlös für alle erreichbaren Haushalte gleich.
            return new(unit,sheet.Deals.Count,offer.Price,offer.Price-cost,null);  // ↳ Der Verkaufslohn ist noch nicht abgezogen.
        var bids=sheet.Bids;  // ↳ Bezieht Ablehnungen aus der Fachrechnung, ohne neue Preisgrenzen festzulegen.
        string reason=bids.Count==0?"Ware nicht frei. Bestand und Reservierungen prüfen.":  // ↳ Für diese Auswahl liegt kein möglicher Haushalt vor.
            bids.Any(b=>b.Accepts)?"Übergabe gesperrt. Transport und Weg zum Stand prüfen.":  // ↳ Ein passender Haushalt allein sichert keine mögliche Lieferung.
            bids.Any(b=>b.Reason=="Preis zu hoch")?"Über dem Gebot. Preis senken.":  // ↳ Ein erreichbarer Haushalt würde die Menge benötigen.
            bids.Any(b=>b.Reason=="Etat zu klein")?"Etat zu klein. Preis senken oder weniger anbieten.":  // ↳ Eine kleinere Menge kann ins Budget passen.
            bids.Any(b=>b.Reason=="Vorrat reicht")?"Bedarf zu gering. Weniger anbieten oder abwarten.":  // ↳ Ein niedrigerer Preis schafft keinen Bedarf.
            "Kein Zugang. Weg zum Stand prüfen.";  // ↳ Für keinen Haushalt ist der Stand erreichbar.
        return new(unit,0,null,null,reason);  // ↳ Eine ausgebliebene Übergabe erzeugt weder Erlös noch Verlust.
    }  // ↳ Ende der Auswertung der aktuellen Angebote.
    long accountSerial;  // ↳ Eine echte Gesprächsabsage ändert das Gedächtnis auch ohne Warenbewegung.
    int explainedBid;  // ↳ Merkt den Haushalt, dessen Stückgebot im Vergleich geöffnet ist.
    internal bool BidTasteShown=>bidRows?.Any(p=>p.Label.StartsWith("Geschmack der Ladung "))==true;  // ↳ Die Bedienprobe liest dieselbe Preiszerlegung wie das geöffnete Gebot.
    IReadOnlyList<PricePart>? bidRows;  // ↳ Nutzt die Preiszeilen nur für die unveränderte Auswahl im pausierten Handel.
    internal (int Person,int Units,decimal Unit,decimal? Total) BidView=>  // ↳ Macht die tatsächlich angezeigte Rechnung der Bedienprobe zugänglich.
        (explainedBid,App.Amount,bidRows?.Sum(p=>p.Amount)??0,personal.GetValueOrDefault(explainedBid)?.Price);  // ↳ Trennt die Preisgrenze von einer möglichen eigenen Vorgabe.
    int DrawPriceRows(IReadOnlyList<PricePart> rows,int x,int top,int width,int step){  // ↳ Zeichnet die vorhandenen Preiszeilen für Stand und Verhandlung.
        int y=top;  // ↳ Beginnt unter der Erklärung zur gewählten Menge.
        foreach(var part in rows){  // ↳ Jede Zeile enthält ausschließlich die Veränderung zum vorherigen Zwischenpreis.
            DrawLine(new(x,y-step/2),new(x+width,y-step/2),Line,1);  // ↳ Trennt die Preisbestandteile optisch.
            T(part.Label,x+6,y,width-210,16,Ink);  // ↳ Zeigt den Einfluss in der Reihenfolge des Spielkerns.
            T(y==top?Euro.Show(part.Amount):Cash(part.Amount),x+width-200,y,194,16,part.Amount<0?Rust:y==top?Ink:Green,false,false,true);  // ↳ Kennzeichnet Zu- und Abschläge mit Vorzeichen.
            y+=step;  // ↳ Rückt zur nächsten Zeile vor.
        }  // ↳ Ende der Einzelbeträge.
        DrawLine(new(x,y-step/2),new(x+width,y-step/2),Line,2);  // ↳ Trennt die Summe von ihren Bestandteilen.
        return y;  // ↳ Liefert die Position für Gebotsgrenze oder vereinbarte Summe.
    }  // ↳ Ende der gemeinsamen Preisanzeige.
    IReadOnlyList<IReadOnlyList<PricePart>> marketRows=[];  // ↳ Hält die Centzeilen einer geprüften Fahrt für die geöffnete Ansicht.
    int marketPiece;  // ↳ Wählt ein Stück innerhalb der angebotenen Menge.
    internal (int Count,decimal Unit,decimal Total) MarketPriceView=>marketRows.Count==0||marketQuote==null?default:  // ↳ Außerhalb der Rechnung gibt es keinen angezeigten Preis.
        (marketRows.Count,marketRows[marketPiece].Sum(p=>p.Amount),marketQuote.Price);  // ↳ Verknüpft den gewählten Stückpreis mit dem tatsächlichen Gesamtangebot.
    void ExplainMarket(Trade offer){  // ↳ Prüft das angeklickte Angebot noch einmal beim Öffnen.
        marketRows=V.MarketParts(offer);marketPiece=0;  // ↳ Neue Menge oder Güte beginnt beim ersten Stück.
        if(marketRows.Count==0)stallSignature=null;  // ↳ Ein überholtes Angebot löst eine neue Abfrage im Handel aus.
    }  // ↳ Ende der Auswahl.
    bool MarketPriceWindow(){  // ↳ Bleibt innerhalb des Handels und behält die Auswahl beim Zurückgehen bei.
        if(marketRows.Count==0)return false;  // ↳ Ohne Auswahl bleibt der reguläre Handel sichtbar.
        if(stallSignature is not {} sig||sig.valley!=V||sig.revision!=V.Revision||sig.available!=V.SellerAvailable(sig.staff)||marketQuote is not {} offer||  // ↳ Verwirft die Aufschlüsselung nach Schließen, Laden oder Hofänderung.
            offer.K!=chosen||offer.Q!=grade||offer.Staff!=App.Staff||offer.Units!=App.Amount){  // ↳ Zeigt nie eine andere Güte oder die frühere Gesamtmenge an.
            marketRows=[];return false;  // ↳ Das Handelsfenster holt das passende Angebot.
        }  // ↳ Ende der Gültigkeitsprüfung.
        Modal(176,100,1248,697,$"Handel   /   Dorfmarkt   /   Tag {F.Day}","Preise dieser Fahrt");  // ↳ Nutzt denselben Rahmen wie die Angebotskarte.
        LinkButton(1052,141,258,41,"Zurück zum Handel",()=>marketRows=[]);  // ↳ Erst auf der Hauptkarte ist der Versand möglich.
        T($"{Product(chosen)}   ·   Güte {Valley.Content.Quality[grade]}   ·   {offer.Units} Stück",212,229,1150,23,Ink,false,true);  // ↳ Bezieht die Rechnung auf die bestätigte Auswahl.
        const int perPage=5;  // ↳ Lässt auch beim Handkarren genügend Platz für die Summe.
        int page=marketPiece/perPage;  // ↳ Die Auswahl bestimmt die Seite.
        PageBar("Einzelpreise",212,268,432,offer.Units,page,perPage,n=>marketPiece=n*perPage);  // ↳ Öffnet beim Blättern das erste Stück der neuen Seite.
        for(int i=page*perPage;i<Math.Min(offer.Units,(page+1)*perPage);i++){  // ↳ Zeigt die Preise in Reihenfolge der Abrechnung.
            int piece=i;  // ↳ Bindet die Schaltfläche an ihre Zeile.
            ChoiceButton(212,317+i%perPage*51,432,44,$"Stück {i+1}     ·     {Euro.Show(marketRows[i].Sum(p=>p.Amount))}",  // ↳ Auch bei gleichem Preis bleibt jedes Stück anwählbar.
                ()=>marketPiece=piece,i==marketPiece,control:"Marktstück "+(i+1));  // ↳ Ändert nur den Blick auf die Rechnung.
        }  // ↳ Ende der Stückliste.
        var view=MarketPriceView;  // ↳ Zeigt den Einzelpreis und die Summe desselben Angebots.
        T("Bei Übergabe",212,606,230,21,Ink,false,true);  // ↳ Die Vorschau ist noch kein Zahlungseingang.
        T(Euro.Show(view.Total),439,606,205,22,Green,false,true,true);  // ↳ Der angezeigte Gesamtbetrag stammt aus dem Angebot aller Seiten.
        T($"Stück {marketPiece+1} von {offer.Units}",709,284,640,21,Green,false,true);  // ↳ Ordnet die Preisänderungen der gewählten Einheit zu.
        int y=DrawPriceRows(marketRows[marketPiece],709,337,655,33);  // ↳ Verwendet dieselbe Darstellung wie der Gebotsvergleich.
        T("Stückpreis",715,y+8,416,19,Ink,false,true);  // ↳ Trennt den Einzelpreis vom Erlös der Fahrt.
        T(Euro.Show(view.Unit),1158,y+8,200,19,Green,false,true,true);  // ↳ Summiert die angezeigten Centbeträge.
        if(F.Options.Market){  // ↳ Ohne Marktbewegungen wirken weder Zulieferungen noch Mengenabschläge.
            T($"Schon am Markt: {F.Market[chosen].Supply} Stück   ·   zuvor auf dieser Fahrt: {marketPiece}",709,605,655,17,Fade);  // ↳ Trennt das Tagesangebot von den früheren Einheiten dieser Fahrt.
            int gap=V.Scarcity(chosen);  // ↳ Die tatsächliche Knappheit geht bereits in den regionalen Preiseinfluss ein.
            if(gap>0)T($"Regionales Angebot enthält bereits +{gap} % wegen Knappheit.",709,640,655,17,Fade);  // ↳ Erläutert den gemeinsamen Faktor ohne eine weitere Preiszeile.
            var farms=V.Neighbours.Where(f=>f.LastDay==F.Day&&f.Last==chosen).Select(f=>Valley.EstateName(f.Id));  // ↳ Nur heutige Lieferungen genau dieser Ware gehören hierher.
            string names=string.Join(", ",farms);  // ↳ Die Gesamtmenge eines Nachbarhofs über mehrere Tage ist kein Tageswert.
            if(names!="")Hint($"Heute geliefert: {names}. Für Nachbarhöfe gibt es keinen eigenen Abschlag.",709,gap>0?675:640,655,Fade,17,23);  // ↳ Zeigt die Herkunft ohne einen zweiten Abschlag zu erfinden.
        }else T("Feste Marktpreise ohne Mengenabschlag.",709,605,655,17,Fade);  // ↳ Erklärt gleichbleibende Preise bei ausgeschalteten Marktbewegungen.
        int free=V.FreeForSale(chosen,grade);  // ↳ Berücksichtigt Qualitätsprüfungen und bestehende Bindungen.
        T($"{free} Stück frei   ·   nach Zusage noch {free-offer.Units} frei",212,650,467,17,Fade);  // ↳ Rechnet nur mit verkaufbarer Ware dieser Güte.
        T("Erst „Zum Markt bringen“ reserviert die Ware. Bezahlt wird bei der Übergabe.",212,735,1141,18,Ink);  // ↳ Trennt Prüfung, Reservierung und Bezahlung.
        return true;  // ↳ Blendet während der Erklärung alle Verkaufsaktionen aus.
    }  // ↳ Ende der Dorfmarktrechnung.

    void BidBudget(int person){  // ↳ Merkt für die Rückkehr nur die Auswahl, kein bindendes Angebot.
        var farm=V;int stand=compareAt,detail=explainedBid,amount=App.Amount,quality=grade;  // ↳ Hält Hof, Stand, Preisseite und Menge der gewählten Güte fest.
        string item=chosen,price=asking;bool staff=App.Staff;  // ↳ Behält die genaue Preiseingabe und die Wahl der Transportperson.
        OpenBudget(person);  // ↳ Öffnet das Buch des angeklickten Haushalts ohne Kauf oder Zusage.
        detailReturn=(farm,"Zurück zu den Geboten",()=>{  // ↳ Nutzt den bestehenden Rückweg, der beim Verlassen der Seite verfällt.
            if(V!=farm||V.By(stand) is not {Kind:"stand",Owner:0} stall||V.FreeForSale(item,quality)<=0)return;  // ↳ Prüft die Partie, den Hofstand und den freien Bestand erneut.
            App.Open("shop");App.OfferId=compareAt=stand;chosen=item;grade=quality;  // ↳ Stellt nach dem Menüwechsel Ware und Stand für Vergleich und Handel wieder her.
            App.Staff=staff&&V.Shift&&S.Trips<4;  // ↳ Lässt die Helferin nur bei weiterhin möglicher Fahrt ausgewählt.
            App.Amount=Math.Min(amount,Math.Min(V.TransportLimit(App.Staff),V.FreeForSale(item,quality)));  // ↳ Begrenzt die frühere Auswahl auf die jetzige Ladung.
            askFor=(V,stand,item,quality);asking=price;  // ↳ Bindet die Preiseingabe wieder an denselben Stand und dieselbe Ware.
            decimal unit=0;bool valid=string.IsNullOrWhiteSpace(price)||Euro.TryUnit(price,out unit);  // ↳ Ungültige Eingaben bleiben gesperrt.
            QuoteMarket(stall,valid,unit);explainedBid=detail;  // ↳ Berechnet alle Gebote frisch und öffnet gegebenenfalls wieder die ursprüngliche Preisrechnung.
        });  // ↳ Ende des Rückwegs.
    }  // ↳ Ende des Einstiegs aus den Kundengeboten.
    void ShowBidPrice(Site stall,StandBid bid){  // ↳ Erklärt das vorhandene Haushaltsgebot ohne neue Preisberechnung oder Zusage.
        bidRows??=V.StandBidParts(stall.Id,chosen,grade,App.Amount,bid.Person);  // ↳ Verwendet dieselben Preisanteile wie das Gespräch.
        T($"Gebot von {S.People[bid.Person].Name} je Stück",620,205,355,23,Ink,false,true);  // ↳ Lässt rechts Platz für das zugehörige Haushaltsbuch.
        LinkButton(984,186,202,42,"Haushaltsbuch",()=>BidBudget(bid.Person),control:"Buch zum Gebot");  // ↳ Verbindet die Preisrechnung direkt mit Etat und Vorrat.
        LinkButton(1200,186,225,42,"Alle Gebote",()=>explainedBid=0);  // ↳ Kehrt ohne Änderung der Menge und des Wunschpreises zurück.
        T($"{Product(chosen)}   ·   {App.Amount} Stück   ·   Güte {Valley.Content.Quality[grade]}",620,250,800,18,Fade);  // ↳ Zeigt Menge und Güte der aktuellen Auswahl.
        int y=DrawPriceRows(bidRows,620,294,800,25);  // ↳ Verwendet dieselbe Preisansicht wie das Gespräch.
        T("Höchstes Gebot je Stück",626,y+5,590,19,Ink,false,true);  // ↳ Erklärt, dass ein niedrigerer eigener Preis möglich ist.
        T(Euro.Show(bid.Limit),1220,y+5,194,19,Green,false,true,true);  // ↳ Zeigt die vom Haushalt berechnete Preisgrenze.
        if(personal.GetValueOrDefault(bid.Person) is {} offer){  // ↳ Verwendet für die Summe nur ein tatsächlich vorliegendes Verkaufsangebot.
            string source=string.IsNullOrWhiteSpace(asking)?"Haushaltsgebot":"Dein Preis";  // ↳ Unterscheidet automatisches Gebot und eigene Vorgabe.
            T($"{source}   ·   {offer.Units} × {Euro.Show(offer.UnitPrice)}",626,y+42,590,19,Ink,false,true);  // ↳ Nennt die Stückzahl und den für die Zusage geltenden Preis.
            T(Euro.Show(offer.Price),1220,y+42,194,19,Green,false,true,true);  // ↳ Übernimmt die Gesamtsumme des versandfähigen Angebots.
        }else T("Keine Zusage möglich. Prüfe Menge, Preis und Weg.",626,y+42,785,17,Rust);  // ↳ Vermeidet bei fehlendem Angebot eine scheinbar zahlbare Summe.
        T("Die Zeilen zeigen Änderungen je Stück. Erst unter „Alle Gebote“ kannst du zusagen.",626,y+80,792,16,Fade);  // ↳ Macht die unverbindliche Vorschau und den Rückweg deutlich.
    }  // ↳ Ende der Gebotsaufschlüsselung.
    // A frozen store only recomputes paths when the offer or the farm changes.
    // Ship always validates again, including the buyer, amount and route.
    void AcceptSale(Trade offer)=>OfferAfterCheck(offer,()=>ReleaseSale(offer));  // ↳ Freie Ware sofort, betroffene Vertragsware erst nach bewusster Entscheidung.
    void ReleaseSale(Trade offer){  // ↳ Beide Ansichten verwenden dieselbe Freigabe und denselben Rückweg bei geänderter Ware.
        var result=V.Ship(offer,out bool changedLots);  // ↳ Der Kern prüft die ursprünglich gezeigte Entnahme und das aktuelle Gebot.
        if(App.Act(result)){  // ↳ Nur nach wirksamer Bestätigung zur Fahrt wechseln.
            App.Open("");View.Track(offer.Staff?V.Helper:V.Player);return;  // ↳ Der Verkäufer bleibt während der Fahrt im Blick.
        }  // ↳ Eine Ablehnung hält das Handelsfenster offen.
        stallSignature=null;  // ↳ Auch ohne Tick keine älteren Gebote oder Kostendaten übernehmen.
        if(!changedLots||V.By(offer.Stall) is not {Kind:"stand",Owner:0} stall||  // ↳ Bei Marktverkäufen und anderen Sperren die aktuelle Ansicht erhalten.
           chosen!=offer.K||grade!=offer.Q||App.Amount!=offer.Units||App.Staff!=offer.Staff||  // ↳ Eine inzwischen ausdrücklich geänderte Auswahl nicht überschreiben.
           V.FreeForSale(chosen,grade)<App.Amount)return;  // ↳ Eine andere Stückzahl erst vom Spieler auswählen lassen.
        compareAt=stall.Id;  // ↳ Auch vom Direktverkauf zur Chargenübersicht dieses Hofstands führen.
        decimal unit=0;  // ↳ Leere Eingabe lässt die Haushalte einzeln bieten.
        bool valid=string.IsNullOrWhiteSpace(asking)||Euro.TryUnit(asking,out unit);  // ↳ Den eigenen Preis so übernehmen, wie er im Feld steht.
        QuoteMarket(stall,valid,unit);  // ↳ Preise, Zuordnung und Herkunft für die nächste bewusste Wahl erneut ermitteln.
        if(StandAccount!=null)showingAccount=showingStandGoods=true;  // ↳ „Alle Gebote“ führt ohne Reservierung zur erneuten Bestätigung.
    }  // ↳ Ende der Freigabe am Verkaufsstand.
    void QuoteMarket(Site? stall,bool valid,decimal unit){  // ↳ Definiert die Aktion QuoteMarket
        bool available=V.SellerAvailable(App.Staff);  // ↳ Auch eine neue Vormerkung ohne Uhrfortschritt ändert die Verfügbarkeit.
        var signature=(V,V.Revision,stall?.Id??0,chosen,grade,App.Amount,App.Staff,valid,unit,compareAt!=0,available);  // ↳ Initialisiert signature mit (V,V.Revision,stall?.Id??0,chosen,grade…
        long serial=S.Intelligence?.Serial??0;  // ↳ Erkennt eine Absage nach der Rückkehr aus dem Gespräch.
        if(signature==stallSignature&&accountSerial==serial)return;  // ↳ Keine erneute Chargenrechnung im unveränderten Fenster.
        var old=stallSignature;  // ↳ Unterscheidet eine neue Auswahl von geänderten Geboten für dieselbe Ware.
        if(old is not {} previous||previous.valley!=V||previous.site!=stall?.Id||previous.key!=chosen||previous.grade!=grade||  // ↳ Bindet den Versuch an Hof, Stand, Ware und Güte.
            previous.units!=App.Amount||previous.staff!=App.Staff||compareAt==0){  // ↳ Ein Wechsel der Auswahl beginnt bei der ersten tatsächlich entnommenen Charge.
            SavedTrial=default;standGoodsPage=0;  // ↳ Beim reinen Preiswechsel bleiben Seite und gemerkter Vergleich erhalten.
        }  // ↳ Ende der Auswahlprüfung.
        bool refreshSaved=SavedTrial.Unit>0&&(old?.revision!=V.Revision||old?.available!=available||accountSerial!=serial);  // ↳ Beim Tippen allein bleibt die geprüfte andere Seite unverändert.
        typedTrial=default;  // ↳ Keine alten Beträge in einer neuen Prüfung.
        accountSerial=serial;  // ↳ Bezieht die Belegansicht auf die aktuellen Gespräche.
        if(stallSignature==null||compareAt==0)CloseStandReview();  // ↳ Ein neuer Aufruf beginnt immer im Rückblick.
        bool regional=compareAt==0&&valid&&unit==0;  // ↳ Nur die automatische Regionalabnahme braucht weder Haushaltsgebote noch eine Verlustwarnung.
        StandAccount=stall==null||regional?null:V.StandCosts(chosen,grade,App.Amount);  // ↳ Prüft die freien Chargen vor der Preiszusage.
        if(StandAccount==null&&showingAccount)CloseStandReview();  // ↳ Ohne belegbare Kosten fällt auch die zugehörige Ansicht weg.
        StandLoss=valid&&StandAccount!=null?StandAccount.LossAt(unit):0;  // ↳ Leere und fehlerhafte Eingaben lösen keinen Verlust aus.
        if(stallSignature==null||compareAt==0)explainedBid=0;  // ↳ Beginnt jeden neuen Vergleich in der Übersicht.
        bidRows=null;  // ↳ Verwirft überholte Preiszeilen nach Änderungen an Hof, Ware, Menge oder Vorgabe.
        stallSignature=signature;  // ↳ Setzt stallSignature auf signature
        marketQuote=V.Offer(V.Market.Id,chosen,grade,App.Amount,App.Staff);  // ↳ Setzt marketQuote auf V.Offer(V.Market.Id,chosen,grade,App…
        localQuote=null;personal.Clear();standBids=[];  // ↳ Setzt localQuote auf null
        heard.Clear();  // ↳ Keine Sätze zu einem früheren Preis, einer anderen Ware oder Menge.
        if(stall==null)return;  // ↳ Beendet den Aufruf, falls stall==null
        if(regional){  // ↳ Die Gebotsliste berechnet ihre eigenen Wege erst beim Öffnen.
            localQuote=V.Offer(stall.Id,chosen,grade,App.Amount,App.Staff);return;  // ↳ Die Regionalabnahme bleibt ein eigenständiges Angebot.
        }  // ↳ Nur der eigene Preis und der Vergleich benötigen die einzelnen Haushalte.
        if(compareAt!=0&&StandAccount is {} review){  // ↳ Auch eine unvollständige Eingabe darf die gemerkte Seite nicht veralten lassen.
            if(refreshSaved&&(!valid||SavedTrial.Unit!=unit))  // ↳ Identische Preise nutzen unten dieselbe reguläre Abfrage.
                SavedTrial=TestStandPrice(SavedTrial.Unit,V.CompareStand(stall.Id,chosen,grade,App.Amount,App.Staff,SavedTrial.Unit),review.Cost);  // ↳ Die Haushalte und die Lieferbarkeit werden erneut geprüft.
            if(!valid||unit<=0)typedTrial=new(0,0,null,null,"Links einen positiven Stückpreis in Euro eingeben.");  // ↳ Die Einzelgebote sind kein gemeinsamer Testpreis.
        }  // ↳ Ende der getrennten Prüfung bei einer geänderten Ausgangslage.
        if(!valid){  // ↳ Eine fehlerhafte Eingabe erlaubt keine Zusage.
            standBids=V.Bids(stall.Id,chosen,grade,App.Amount,0);return;  // ↳ Setzt standBids auf V.Bids(stall.Id,chosen,grade,App.Amount,0)
        }  // ↳ Ende von Bedingung !valid
        var sheet=V.CompareStand(stall.Id,chosen,grade,App.Amount,App.Staff,unit);  // ↳ Initialisiert sheet mit V.CompareStand(stall.Id,chosen,grade,App…
        standBids=sheet.Bids;  // ↳ Setzt standBids auf sheet.Bids
        if(compareAt!=0){  // ↳ Führt den Zweig aus, wenn compareAt!=0
            if(unit>0&&StandAccount is {} estimate){  // ↳ Nutzt für die aktuelle Seite den bereits vorliegenden festen Preis.
                typedTrial=TestStandPrice(unit,sheet,estimate.Cost);  // ↳ Ein einziger Rechenweg für Anzeige und spätere Käuferauswahl.
                if(SavedTrial.Unit==unit)SavedTrial=typedTrial;  // ↳ Ein gleicher Preis muss auf beiden Seiten denselben aktuellen Stand zeigen.
            }  // ↳ Das reguläre Angebot bleibt unberührt.
            foreach(var (buyer,deal) in sheet.Deals)personal.Add(buyer,deal);  // ↳ Setzt QuoteMarket fort
            foreach(var bid in standBids)if(V.StandVoice(bid,chosen,grade,App.Amount,unit) is {} voice)heard[bid.Person]=voice;  // ↳ Dieselben Gebote wie die Karten, ohne Buchung (BP-066.13).
        }else localQuote=sheet.Preferred;  // ↳ Beim selbst gewählten Preis gilt das passende Haushaltsangebot.
    }  // ↳ Ende von QuoteMarket
    void TrialRow(int y,string name,StandTrial trial){  // ↳ Zwei Zeilenblöcke lassen auch bei großer Schrift Platz für Gründe und Summen.
        DrawLine(new(620,y-27),new(1420,y-27),Line,1);  // ↳ Trennt die beiden Preise sichtbar.
        T(name,622,y,180,18,Ink,false,true);  // ↳ Ordnet den Wert eindeutig der Eingabe oder dem Merkplatz zu.
        if(trial.Unit<=0){  // ↳ Weder leere noch unfertige Preise als kostenlose Angebote darstellen.
            T(trial.Block??"Links einen Preis eingeben und „Preis merken“ wählen.",622,y+43,792,17,Fade);  // ↳ Benennt den unmittelbar nächsten Schritt.
            return;  // ↳ Ohne Preis gibt es keine aussagekräftige Käuferzahl.
        }  // ↳ Ende des Eingabehinweises.
        T($"{Euro.Show(trial.Unit)} je Stück",805,y,344,17,Ink);  // ↳ Verwendet die deutsche Geldanzeige auch bei Punkteingabe.
        T(Many(trial.Buyers,"möglicher Käufer","mögliche Käufer"),1154,y,264,17,Ink,false,false,true);  // ↳ Jeder Haushalt wäre eine Alternative für dieselbe Menge.
        if(trial.Block is {} reason){  // ↳ Gesperrte Übergaben bleiben ohne rechnerischen Gewinn.
            T(reason,622,y+43,792,17,Rust);return;  // ↳ Der Grund enthält eine Abhilfe, auch ohne Farbe verständlich.
        }  // ↳ Ende der blockierten Variante.
        T("Erlös bei Übergabe",622,y+39,445,17,Ink);  // ↳ Kein gebuchter Verkauf und keine Hochrechnung für mehrere Kunden.
        T(Euro.Show(trial.Revenue!.Value),1072,y+39,346,17,Ink,false,false,true);  // ↳ Betrag für genau eine Übergabe.
        T("Rest vor Verkaufslohn",622,y+76,445,17,Ink);  // ↳ Der Rest berücksichtigt die oben ausgewiesenen Herstellkosten.
        T(Euro.Show(trial.Rest!.Value),1072,y+76,346,17,trial.Rest<0?Rust:Green,false,true,true);  // ↳ Auch negative Ergebnisse bleiben als solche sichtbar.
    }  // ↳ Ende eines Preisversuchs.
    void StandTrialView(StandEstimate review){  // ↳ Diese Ansicht ändert ausschließlich das lokale Eingabefeld und den Merkplatz.
        T("Herstellkosten dieser Menge",622,293,445,17,Ink);  // ↳ Beide Alternativen verwenden dieselbe Kostenauswahl.
        T(Euro.Show(review.Cost),1072,293,346,17,Ink,false,false,true);  // ↳ Der Wert kommt aus dem bestehenden Kostenbuch.
        Button(622,324,364,44,"Preis merken",()=>SavedTrial=CurrentTrial,  // ↳ Kopiert nur die geprüfte Eingabe und keine Zusage.
            blocked:CurrentTrial.Unit>0?null:"Links einen gültigen Stückpreis eingeben.",control:"Preis merken");  // ↳ Auch ein abgelehnter Preis eignet sich als Vergleich.
        Button(1002,324,414,44,"Preis übernehmen",()=>asking=SavedTrial.Unit.ToString("0.00",System.Globalization.CultureInfo.GetCultureInfo("de-DE")),  // ↳ Schreibt den gemerkten Preis ohne Währungssymbol in das bestehende Feld.
            blocked:SavedTrial.Unit>0?null:"Zuerst einen Preis merken.",control:"Preis übernehmen");  // ↳ Eine neue Käuferauswahl bleibt für den Verkauf erforderlich.
        TrialRow(422,"Gemerkt",SavedTrial);  // ↳ Der gespeicherte Preis wird bei Änderungen neu beurteilt.
        TrialRow(568,"Eingabe",CurrentTrial);  // ↳ Das linke Feld steuert die zweite Alternative.
        T("Links den zweiten Preis eingeben. Beide gelten für dieselbe Menge.",622,714,796,16,Fade);  // ↳ Beschreibt den Vergleich ohne automatische Auswahl einer Strategie.
        T("Übernehmen ändert nur das Feld. Zusagen kannst du unter „Alle Gebote“.",622,753,796,16,Fade);  // ↳ Trennt den Versuch ausdrücklich vom Verkauf.
    }  // ↳ Ende der beiden unverbindlichen Preisvarianten.
    StandOriginRow StandOrigin(StandParcel parcel){  // ↳ Trägt nur Informationen aus der gewählten Charge und dem zugehörigen Zuchtbuch zusammen.
        var lot=parcel.Lot;  // ↳ Die gesamte Lagerzahl der Charge kann größer als der geplante Verkauf sein.
        string header=$"Charge #{lot.Id} · {parcel.Units} Stück · bis Tag {lot.Until}";  // ↳ Die tatsächliche Haltbarkeit berücksichtigt bereits erfolgte Kühlung.
        string variety=LotVariety(lot);  // ↳ Stand, Chargenansicht und Fahrt prüfen Linie, Art und Obstnamen nach derselben Regel.
        if(variety=="")variety="Sorte nicht erfasst";  // ↳ Eine fehlende Angabe belegt weder Handelssaat noch eine bestimmte Hoflinie.
        return new(header,variety,$"Ursprung #{lot.Origin} · {OriginTitle(lot.Source)} · Tag {lot.Day}");  // ↳ Bei geteilten Chargen bleibt der Ursprung von der aktuellen Nummer unterscheidbar.
    }  // ↳ Ende der Herkunftszeilen.
    void StandGoodsView(StandEstimate review){  // ↳ Die Ansicht erklärt die Entnahmereihenfolge, ohne eine manuelle Chargenauswahl anzubieten.
        if(!ReferenceEquals(goodsBasis,review)){  // ↳ Der vorhandene Preisvergleich erneuert den Auszug nach Änderungen am Hof oder an der Eingabe.
            standGoods=review.Cargo.Select(StandOrigin).ToArray();goodsBasis=review;  // ↳ Nur einmal je neuem Auszug, ohne weiteren Zugriff auf die Lagerverteilung.
            standGoodsPage=Math.Clamp(standGoodsPage,0,Math.Max(0,(standGoods.Length-1)/StandPageSize));  // ↳ Fällt eine Charge weg, bleibt eine erreichbare Seite offen.
        }  // ↳ Unveränderte Bilder nutzen die vorbereiteten Texte.
        PageBar("Meine Chargen",620,272,799,standGoods.Length,standGoodsPage,StandPageSize,page=>standGoodsPage=page);  // ↳ Auch bei vielen Einzelposten lässt sich die gesamte Ladung durchsehen.
        int first=standGoodsPage*StandPageSize;  // ↳ Die Anzeige behält die Reihenfolge der Kostenrechnung bei.
        for(int i=first;i<Math.Min(first+StandPageSize,standGoods.Length);i++){  // ↳ Jede Charge erhält ihren eigenen Block, auch bei gleichem Namen.
            int y=321+(i-first)*127;var row=standGoods[i];  // ↳ Reserviert je drei voneinander getrennte Schriftzeilen.
            Box(620,y,799,116,Leaf,14);  // ↳ Umfasst genau einen tatsächlich benötigten Posten.
            T(row.Header,640,y+23,759,17,Ink,false,true);  // ↳ Nummer, Teilmenge und Haltbarkeit gehören zusammen.
            T(row.Variety,640,y+58,759,18,Green,false,true);  // ↳ Auch ein unbekannter Sortenname erhält eine eigene Zeile.
            T(row.Origin,640,y+92,759,16,Ink);  // ↳ Der Herkunftsort kann inzwischen abgebaut worden sein.
        }  // ↳ Ende der sichtbaren Chargen.
        T("Zuerst kommt die Ware mit der kürzesten Haltbarkeit.",620,728,799,16,Ink);  // ↳ Die Vorschau folgt der Entnahme aus dem freien Bestand.
        T("Bei gleicher Frist zählt die kleinere Chargennummer. Erst eine Zusage reserviert.",620,763,799,15,Fade);  // ↳ Das Blättern bleibt unverbindlich.
    }  // ↳ Ende der Herkunftsansicht.
    void StandAccountView(StandEstimate review,decimal unit){  // ↳ Trennt die Kosten der aktuellen Auswahl vom Absatz früherer Lieferungen.
        TabButton(620,186,161,42,"Rückblick",()=>{TestingPrices=false;showingStandGoods=false;},!TestingPrices&&!showingStandGoods,size:17,control:"Rückblick");  // ↳ Die bisherige Einstiegsansicht bleibt erhalten.
        TabButton(789,186,193,42,"Preise testen",()=>{TestingPrices=true;showingStandGoods=false;},TestingPrices,size:17,control:"Preise testen");  // ↳ Ein Preisversuch bleibt beim Lesen der Warenherkunft erhalten.
        TabButton(990,186,185,42,"Meine Ware",()=>{TestingPrices=false;showingStandGoods=true;},showingStandGoods,size:17,control:"Meine Ware");  // ↳ Getrennter Leseweg neben den Preisen, mit Abstand zum Rückweg.
        LinkButton(1200,186,225,42,"Alle Gebote",CloseStandReview,control:"Alle Gebote");  // ↳ Beim Verlassen wird nur die vorübergehende Gegenüberstellung verworfen.
        T($"{Product(chosen)}   ·   Güte {Valley.Content.Quality[grade]}   ·   {review.Units} Stück",620,248,796,18,Fade);  // ↳ Bezieht die Warnung auf die angebotenen freien Chargen.
        if(showingStandGoods){StandGoodsView(review);return;}  // ↳ Die Warenliste hat keine verdeckten Preis- oder Zusageknöpfe.
        if(TestingPrices){StandTrialView(review);return;}  // ↳ Die Reiter teilen sich dieselbe Auswahl ohne verdeckte Schaltflächen.
        void Amount(int y,string label,decimal value,Color color){  // ↳ Trennt die Beträge mit Platz für große Summen ab.
            T(label,622,y,527,17,Ink);T(Euro.Show(value),1153,y,264,18,color,false,true,true);  // ↳ Verwendet die gewohnte Euroanzeige.
        }  // ↳ Ende der Betragszeile.
        Amount(289,"Gebuchte Herstellkosten dieser Auswahl",review.Cost,Ink);  // ↳ Ohne fiktiven Preis für geschenkte Saat oder Eigenarbeit.
        if(unit>0&&CurrentTrial.Buyers==0){  // ↳ Auch der Rückblick zeigt keine erwartete Marge für unverkäufliche Angebote.
            T(CurrentTrial.Block??"Keine Übergabe möglich.",622,340,792,17,Rust);  // ↳ Verweist auf die aktuelle Hürde statt eines Scheinerlöses.
        }else if(unit>0){  // ↳ Der reguläre Kostenvergleich bleibt bei möglichen Verkäufen erhalten.
            Amount(325,$"Dein Preis   ·   {review.Units} × {Euro.Show(unit)}",review.Units*unit,Ink);  // ↳ Bewertet die gesamte Menge auch vor der Haushaltswahl.
            decimal difference=review.Units*unit-review.Cost;  // ↳ Zusätzlicher Verkaufslohn ist erst nach der Arbeit bekannt.
            Amount(361,difference<0?"Verlust vor Verkaufslohn":"Rest nach Herstellkosten, vor Verkaufslohn",Math.Abs(difference),difference<0?Rust:Green);  // ↳ Eine Unterdeckung bleibt ausdrücklich erlaubt.
        }else T("Für den Vergleich links einen gültigen Stückpreis eingeben.",622,340,792,17,Fade);  // ↳ Bei ungültiger Eingabe nur die Kosten ausweisen.
        DrawLine(new(620,395),new(1420,395),Line,2);  // ↳ Die folgenden Belege beziehen sich auf abgeschlossene Verkäufe.
        T("Bisherige Verkäufe dieser Ware",620,428,790,21,Ink,false,true);  // ↳ Die gespeicherten Posten kennen keine einzelne Güte oder Standnummer.
        T("Alle Hofstände und Güten   ·   aus den letzten 40 Verkaufsposten des Betriebs",620,466,803,16,Fade);  // ↳ Nennt die begrenzte Reichweite der Belege.
        if(review.Sales.FirstOrDefault() is {} last){  // ↳ Nur tatsächliche Verkäufe erscheinen im Rückblick.
            decimal revenue=review.Sales.Sum(s=>s.Value),cost=review.Sales.Sum(s=>s.Cost);  // ↳ Fasst nur die markierten Standumsätze der ausgewählten Ware zusammen.
            Amount(502,$"Erlös für {review.Sales.Sum(s=>s.Units)} Stück",revenue,Green);  // ↳ Der Standaufschlag ist bereits im Beleg enthalten.
            Amount(536,"Herstellkosten der verkauften Stücke",cost,Ink);  // ↳ Historische Kosten stammen aus dem damaligen Abgang.
            Amount(570,"Ergebnis vor Verkaufslohn",revenue-cost,revenue<cost?Rust:Green);  // ↳ Zeigt die Wirkung eines Unterkostenverkaufs ohne weitere Buchung.
            T($"Zuletzt an Tag {last.Day}   ·   {last.Units} Stück   ·   Erlös {Euro.Show(last.Value)}   ·   Kosten {Euro.Show(last.Cost)}",620,610,802,16,Fade);  // ↳ Liefert einen konkreten Beleg zum Vergleich.
        }else T("Kein passender Hofstandverkauf in den Belegen.",620,520,790,17,Fade);  // ↳ Eine fehlende Historie ist keine Aussage über frühere Spieljahre.
        DrawLine(new(620,640),new(1420,640),Line,1);  // ↳ Absagen gehören nicht zu den abgerechneten Mengen.
        T("Von dir abgelehnte Gebote für diese Ware",620,678,796,20,Ink,false,true);  // ↳ Eine Absage des Hofs ist keine Ablehnung durch den Haushalt.
        if(review.Declined is {Count:>0} refusals){  // ↳ Kein Zugriff auf Gespräche bei abgeschalteter Erinnerung.
            var latest=refusals[0];  // ↳ Die jüngste ausdrückliche Absage steht zuerst.
            T($"{refusals.Count} gemerkt   ·   zuletzt Tag {latest.Day}   ·   {S.People[latest.Actor].Name} bot {Euro.Show(latest.Unit)} je Stück",620,716,801,17,Ink);  // ↳ Keine abgebrochene Fahrt und keine Preisprüfung zählen mit.
        }else T(review.Declined==null?"Gesprächserinnerung ist aus.":"Keine passende Absage in der Erinnerung.",620,716,800,17,Fade);  // ↳ Unterscheidet fehlende Leserechte von fehlenden Belegen.
        T("Je Haushalt zählen nur die letzten 12 gemerkten Gespräche. Preisabfragen zählen nicht.",620,756,801,16,Fade);  // ↳ Macht die begrenzte Gesprächshistorie transparent.
    }  // ↳ Ende des Rückblicks.
    void CompareOffers(Site stall){  // ↳ Definiert die Aktion CompareOffers
        Modal(139,65,1322,745,$"{S.Village}   /   Tag {F.Day}   /   Hofstand #{stall.Id}   /   {Euro.Show(F.Money)}","Kundengebote");  // ↳ Ruft Modal auf
        LinkButton(1088,109,259,43,"Zurück zum Handel",()=>{CloseStandReview();compareAt=0;});  // ↳ Der direkte Rückweg verwirft ebenfalls den Merkplatz.
        int free=Math.Min(V.TransportLimit(App.Staff),V.AvailableStock(chosen,grade));  // ↳ Initialisiert free mit den kleineren Wert aus (V.TransportLimit(App.Staff),V…
        App.Amount=Math.Clamp(App.Amount,1,free);  // ↳ Setzt App.Amount auf den begrenzten Wert aus (App.Amount,1,free)
        bool auto=string.IsNullOrWhiteSpace(asking);  // ↳ Initialisiert auto mit string.IsNullOrWhiteSpace(asking)
        decimal unit=0;  // ↳ Initialisiert unit mit 0
        bool valid=auto||Euro.TryUnit(asking,out unit);  // ↳ Initialisiert valid mit auto||Euro.TryUnit(asking,out unit)
        QuoteMarket(stall,valid,unit);  // ↳ Ruft QuoteMarket auf
        Box(168,192,419,298,Pine,18);  // ↳ Ruft Box auf
        Icon(chosen,228,257,75);  // ↳ Ruft Icon auf
        T(Product(chosen),289,231,272,25,Milk,false,true);  // ↳ Ruft T auf
        T($"Güte {Valley.Content.Quality[grade]}   ·   {free} verfügbar",289,271,264,17,Sub);  // ↳ Ruft T auf
        // A medal of the village show raises every bid for this product by the same share.
        // So does a focus of the farm on the show class of the product.
        int focus=V.Focus(chosen);  // ↳ Initialisiert focus mit V.Focus(chosen)
        if(V.SealOf(chosen) is {} seal)T(focus>0?$"Siegel {ShowBook.Medals[seal.Medal]} +{seal.Medal} %   ·   Schwerpunkt +{focus} %":  // ↳ Ruft T auf, falls V.SealOf(chosen) is {} seal
            $"Schausiegel {ShowBook.Medals[seal.Medal]}   ·   +{seal.Medal} % je Gebot",289,297,264,15,Ochre);  // ↳ Ergänzt die Argumente von T
        else if(focus>0)T($"Schwerpunkt   ·   +{focus} % je Gebot",289,297,264,15,Ochre);  // ↳ Sonst gilt die Bedingung focus>0
        if(free==1)T("1 Stück anbieten",191,332,360,18,Milk);  // ↳ Zeichnet den Text „1 Stück anbieten“, falls free==1
        else RangeField("bids.amount","Menge",190,311,374,App.Amount,1,free,n=>App.Amount=n,dark:true);  // ↳ Führt den Alternativzweig aus
        T("Dein Preis je Stück",191,384,170,17,Milk);  // ↳ Zeichnet den Text „Dein Preis je Stück“
        SearchField("bids.price",361,362,201,asking,s=>asking=s,"Haushaltsgebot");  // ↳ Ruft SearchField auf
        Button(191,425,370,43,"Einzelgebote verwenden",()=>asking="",  // ↳ Bietet „Einzelgebote verwenden“ als Aktion an
            blocked:(!auto)?null:"Die Einzelgebote werden bereits automatisch verwendet.",dark:true);  // ↳ Übergibt (!auto)?null:"Die Einzelgebote werden…
        T("Verkaufsvergleich",171,539,399,23,Ink,false,true);  // ↳ Zeichnet den Text „Verkaufsvergleich“
        T("Dorfmarkt",171,588,212,18,Fade);  // ↳ Zeichnet den Text „Dorfmarkt“
        T(marketQuote==null?"Kein Angebot":Euro.Show(marketQuote.Price),372,588,205,21,Green,false,true,true);  // ↳ Ruft T auf
        if(StandLoss>0&&personal.Count>0)T($"Verlust vor Verkaufslohn   ·   {Euro.Show(StandLoss)}",171,631,410,17,Rust,false,true);  // ↳ Nur eine mögliche Übergabe darf einen Verlust ankündigen.
        else T($"Transport durch {(App.Staff?"Mira":S.Name)}",171,631,403,17,Green);  // ↳ Ruft T auf
        if(personal.Values.OfType<Trade>().OrderByDescending(p=>p.Price).ThenBy(p=>p.Minutes).FirstOrDefault() is {} best){  // ↳ Führt den Zweig aus, wenn personal.Values.OfType<Trade>()…
            T($"Bestes Angebot   ·   {S.People[best.Buyer].Name}",171,680,418,21,Green,false,true);  // ↳ Ruft T auf
            T($"{Euro.Show(best.Price)} für {best.Units} Stück   ·   ca. {Math.Ceiling(best.Minutes)} Min.",171,719,418,18,Ink);  // ↳ Ruft T auf
            if(marketQuote!=null){  // ↳ Führt den Zweig aus, wenn marketQuote!=null
                decimal diff=best.Price-marketQuote.Price;  // ↳ Initialisiert diff mit best.Price-marketQuote.Price
                T($"Differenz zum Markt   {Cash(diff)}",171,757,418,18,diff<0?Rust:Green);  // ↳ Ruft T auf
            }  // ↳ Ende von Bedingung marketQuote!=null
        }else Hint("Frische, Bedarf, Vorrat, Vorlieben und Weg beeinflussen den Preis. Versuche eine kleinere Menge oder einen anderen Absatzweg.",171,680,403,Fade,17,23);  // ↳ Ende von Bedingung personal.Values.OfType<Trade>()…
        if(StandAccount is {} review){  // ↳ Bietet die Auswertung nur für eine verfügbare Menge an.
            if(showingAccount){StandAccountView(review,valid?unit:0);return;}  // ↳ Während der Auswertung gibt es keine Verkaufsaktionen.
            LinkButton(807,109,263,43,"Kosten und Absatz",()=>{showingAccount=true;explainedBid=0;});  // ↳ Öffnet die Kostenwarnung mit belegtem Absatz und gemerkten Absagen.
        }  // ↳ Ende der Belegauswahl.
        if(explainedBid!=0&&standBids.FirstOrDefault(b=>b.Person==explainedBid) is {} detail){  // ↳ Öffnet nur ein weiterhin vorhandenes Gebot.
            ShowBidPrice(stall,detail);return;  // ↳ Blendet während der Erklärung alle Zusagen aus.
        }  // ↳ Ende der Einzelansicht.
        explainedBid=0;bidRows=null;  // ↳ Die Übersicht behält keine Zeilen des zuvor gewählten Haushalts.
        T(V.DemandToday?.Item==chosen?"Direktverkauf · heute gefragt":"Direkter Verkauf an einen Haushalt",620,205,727,23,Ink,false,true);  // ↳ Ruft T auf
        if(standBids.Any(b=>b.Trust!=0||b.DemandBoost!=0||b.Loyal!=0))  // ↳ Zeichnet den Text „Zu- und Abschläge in Prozentpunkten“, falls standBids.Any(b=>b.Trust!=0||b…
            T("Zu- und Abschläge in Prozentpunkten",1020,204,394,16,Fade,false,false,true);  // ↳ Zeichnet den Text „Zu- und Abschläge in Prozentpunkten“
        T(valid?auto?"Ohne Vorgabe bietet jeder Haushalt seinen individuellen Preis.":"Jede Zusage gilt für die gesamte Menge. Preise in Euro je Stück.":"Gib einen positiven Preis mit höchstens zwei Nachkommastellen ein.",620,241,780,17,valid?Fade:Rust);  // ↳ Ruft T auf
        if(standBids.Count==0)Hint("Diese Charge ist für eine andere Arbeit vorgemerkt. Wähle im Handel eine andere Ware.",623,305,692,Fade,20,29);  // ↳ Ruft Hint auf, falls standBids.Count==0
        // Mehrere Gebote, eine Haupthandlung: Es führt dasselbe Gebot wie unter „Bestes Angebot“.
        int leadBuyer=0;decimal top=-1;double quick=0;  // ↳ Initialisiert leadBuyer mit 0
        foreach(var bid in standBids)if(personal.GetValueOrDefault(bid.Person) is {} o&&(o.Price>top||o.Price==top&&o.Minutes<quick)){  // ↳ Verarbeitet jedes bid aus standBids
            top=o.Price;quick=o.Minutes;leadBuyer=bid.Person;  // ↳ Setzt top auf o.Price
        }  // ↳ Ende von Bedingung personal.GetValueOrDefault(bid…
        int row=0;  // ↳ Initialisiert row mit 0
        foreach(var bid in standBids){  // ↳ Verarbeitet jedes bid aus standBids
            int y=272+132*row++;  // ↳ Vier Karten zu 124 Punkten mit Platz für den Satz des Haushalts, die letzte endet bei 792.
            var a=S.People[bid.Person];  // ↳ Initialisiert a mit S.People[bid.Person]
            decimal price=auto?bid.Limit:unit;  // ↳ Initialisiert price mit je nach auto entweder bid.Limit oder unit
            var offer=personal.GetValueOrDefault(bid.Person);  // ↳ Initialisiert offer mit personal.GetValueOrDefault(bid.Person)
            Box(619,y,808,124,new("e4eee7"),15);  // ↳ Karte des Haushalts.
            LinkButton(628,y+6,321,39,$"{a.Name} · {Valley.Occupation(a.Id)}",()=>BidBudget(a.Id),size:17,control:"Gebotsbuch "+a.Id,advice:"Haushaltsbuch mit Etat, Vorrat und Wochenvergleich öffnen.");  // ↳ Der Name führt ohne Umweg zum Buch genau dieses Haushalts.
            LinkButton(961,y+6,205,39,$"Gebot {Euro.Show(bid.Limit)} / St. ›",()=>explainedBid=bid.Person,size:16,  // ↳ Öffnet die Stückrechnung dieses Haushalts ohne Versand.
                control:"Gebot erklären "+bid.Person,advice:"Zeigt die Preisbestandteile und die Summe für die gewählte Menge.");  // ↳ Gibt jeder erklärbaren Preisgrenze einen eindeutigen Bediennamen.
            string effect=bid.Trust==0&&bid.DemandBoost==0?"":$"   ·   Nachfrage +{bid.DemandBoost}   ·   Vertrauen {bid.Trust:+0;-0;0}";  // ↳ Initialisiert effect mit je nach bid.Trust==0&&bid… entweder "" oder $" · Nachfrage…
            if(heard.GetValueOrDefault(bid.Person) is {} voice)T($"„{voice.Text}“",638,y+57,532,16,VoiceInk(voice.Group));  // ↳ Was der Haushalt zu diesem Preis sagt, in der Farbe seiner Gruppe.
            T($"{Euro.Show(a.Wallet)} Etat   ·   Bedarf {bid.Units}   ·   Vorrat {bid.Supplies}{effect}",638,y+83,532,16,Ink);  // ↳ Etat, Bedarf, Vorrat und Zuschläge unter dem Satz.
            T($"{bid.Fresh} % Frische   ·   {(bid.Likes>0?"Lieblingsware":"Standardware")}   ·   {Measures.Show(Decimals.From(bid.Metres),Unit.Metre)} Fußweg"+  // ↳ Ruft T auf
                (bid.Loyal>0?$"   ·   {Patron.Names[bid.Loyal/Patron.Step]} +{bid.Loyal}":""),638,y+108,534,16,Fade);  // ↳ Frische, Vorliebe, Weg und Stammkundschaft in der letzten Zeile.
            string label=offer!=null?Euro.Show(offer.Price)+" zusagen":!valid?"Eingabe prüfen":bid.Reason!=""?bid.Reason:price==0?"Kein Budget":"Weg belegt";  // ↳ Initialisiert label mit je nach offer!=null entweder Euro.Show(offer… oder !valid?"Eingabe…
            Button(1180,y+9,228,45,label,()=>{  // ↳ Ruft Button auf
                if(offer!=null)AcceptSale(offer);  // ↳ Eine geänderte Entnahme vor einer neuen Zusage anzeigen.
            },  // ↳ Ende von anonyme Funktion
                blocked:(offer!=null)?null:"Derzeit kein gültiges Gebot. Prüfe Menge, Preis und Käuferbudget.",primary:bid.Person==leadBuyer,size:17,control:"Zusage "+bid.Person);  // ↳ Übergibt (offer!=null)?null:"Derzeit kein gültiges…
            Button(1180,y+61,228,43,"Verhandeln",()=>BeginTalk(stall.Id,bid.Person,unit),  // ↳ Bietet „Verhandeln“ als Aktion an
                blocked:!valid?"Preis prüfen. Leer lassen oder einen gültigen Stückpreis eingeben.":  // ↳ Übergibt !valid?"Preis prüfen. Leer lassen oder…
                    !V.Policy("market").CanRead?"Spielmenü → Bloom Intelligence → Bloom Market einschalten.":  // ↳ Die allgemeine Sperre hat Vorrang vor der einzelnen Auswahl.
                    V.Policy("market").Limits?.Allows(bid.Person)==false?"Bloom Market → Hofgrenzen. Verhandeln für diesen Haushalt einschalten.":null,  // ↳ Nur Verhandlungen sperren, nicht den gewöhnlichen Handverkauf.
                control:"Verhandeln "+bid.Person,advice:offer!=null?$"Etwa {Math.Ceiling(offer.Minutes)} Min. · Zwei Gegenangebote möglich.":"Preis besprechen oder Grund der Absage prüfen.");  // ↳ Übergibt "Verhandeln "+bid.Person
        }  // ↳ Ende von Schleife über standBids
    }  // ↳ Ende von CompareOffers
}  // ↳ Ende von Hud
