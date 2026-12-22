using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int routePage,fridge,detail,detailPage,partPage,runPage;  // ↳ Legt routePage, fridge, detail, detailPage, partPage, runPage vom Typ int an
    bool removeCell;  // ↳ Legt removeCell vom Typ bool an
    Shipment draft=new(0,Valley.Village,6);  // ↳ Initialisiert draft mit eine neue Instanz mit (0,Valley.Village,6)
    Manifest? cachedTour;  // ↳ Legt cachedTour vom Typ Manifest? an
    (Valley valley,int revision,Shipment ask)? quoted;  // ↳ Legt quoted vom Typ (Valley valley,int revision,Shipment ask)? an
    int slipIndex;  // ↳ Behält die tatsächliche Position des gewählten Postens einschließlich der vorherigen Seiten.
    IReadOnlyList<PricePart> slipRows=[];  // ↳ Zeigt Preisanteile nur für die unveränderte Tour.
    internal IReadOnlyList<PricePart> SlipPriceView=>slipRows;  // ↳ Stellt der Bedienprobe die sichtbare Rechnung zur Verfügung.
    void ShowSlipPrice(Manifest plan){  // ↳ Erklärt eine tatsächliche Teilmenge in der geplanten Reihenfolge.
        var line=plan.Lines[slipIndex];var item=V.FindLot(line.Lot)!;  // ↳ Verwendet die angeklickte Charge des Ladescheins.
        T($"Posten {slipIndex+1}   ·   {S.People[line.Person].Name}",635,211,510,23,Ink,false,true);  // ↳ Verknüpft den Preis mit dem empfangenden Haushalt.
        LinkButton(1157,190,258,44,"Zum Ladeschein",()=>slipRows=[]);  // ↳ Erhält Seite und Auswahl, ohne die Runde zu starten.
        string variety=LotVariety(item);  // ↳ Liest auch bei gemischter Ladung nur die Sorte dieses Preispostens.
        T($"{line.N} × {Product(item.K)}   ·   Charge #{item.Id}   ·   Güte {Valley.Content.Quality[item.Q]}",635,variety==""?251:243,785,17,Fade);  // ↳ Trennt die beschriebene Charge von der anschließenden Preisrechnung.
        if(variety!="")T(variety,635,265,785,15,Green);  // ↳ Erhält die Sortenangabe beim Öffnen der Preisanteile.
        int y=DrawPriceRows(slipRows,635,288,785,22);  // ↳ Nutzt die Preiszeilen von Stand und Gespräch auch für die Lieferung.
        T("Bei Übergabe für diesen Posten",641,y+7,545,19,Ink,false,true);  // ↳ Unterscheidet den Teilbetrag vom gesamten Tourerlös.
        T(Euro.Show(line.Value),1220,y+7,194,19,Green,false,true,true);  // ↳ Übernimmt genau die ausgewählte Zeile des Ladescheins.
        Hint("Für den Mengenabschlag zählt jedes Stück derselben Ware in der Reihenfolge der Tour, auch aus anderen Chargen oder für andere Haushalte.",641,y+45,765,Fade,16,21);  // ↳ Erklärt die Zählung über mehrere Halte hinweg.
    }  // ↳ Ende der Preisansicht für den Ladeschein.
    static string Product(string key)=>Valley.Content.Goods[key].Name;  // ↳ Product liefert Valley.Content.Goods[key].Name
    // Loading slip, second column: number and shelf life of a lot, or the taste share of an own line on the door round.
    readonly string[] slipNotes=["","","",""];  // ↳ Initialisiert slipNotes mit ["","","",""]
    internal string SlipOrigin {get;private set;}="";  // ↳ Enthält die Zusatzzeile des tatsächlich gezeichneten Ladescheins.
    internal string TourLimitNote {get;private set;}="";  // ↳ Die Bedienprobe prüft die tatsächliche Begründung am Ladeschein.
    internal IReadOnlyList<string> SlipNotes=>slipNotes;  // ↳ SlipNotes liefert slipNotes
    internal bool SlipNotesFit=>slipNotes.All(n=>Body.GetStringSize(n,fontSize:16).X<=178);  // ↳ SlipNotesFit liefert slipNotes.All(n=>Body.GetStringSize(n…
    string SlipNote(Lot item,bool sale)=>sale&&V.TastePercent(item) is not 0 and var share?  // ↳ SlipNote liefert je nach sale&&V.TastePercent(item… entweder $"Geschmack {… oder $"#{item.Id} ·…
        $"Geschmack {(share>0?"+":"−")}{Math.Abs(share)} %":$"#{item.Id}   ·   bis Tag {item.Until}";  // ↳ Ergänzt die Deklaration von SlipNote
    static string Kwh(decimal n)=>Measures.Show(n,Unit.KilowattHour);  // ↳ Kwh liefert Measures.Show(n,Unit.KilowattHour)
    sealed record LotOrigin(Valley Farm,int Id,int Store,int Free,int Part,int Filter,int Units,(Valley Farm,string Label,Action Back)? Parent);  // ↳ Merkt die Charge und einen vorhandenen Rückweg nur für das aktuelle Lieferfenster.
    sealed record SaleChoice(Shipment Ask,PathPriority Order,int Time,int Units,SalePath? Same,SalePath? Row,int Index,int Page,int Box);  // ↳ Bewahrt die Auswahl, erteilt aber keinen alten Auftrag.
    LotOrigin? lotOrigin;  // ↳ Ein Filter ab null bezeichnet den Einstieg aus dem Prüfplan.
    SaleChoice? saleChoice;  // ↳ Ein erneuter Vergleich berechnet die Angebote aus dem aktuellen Hof.
    Shipment? comparedLoad;  // ↳ Trennt die geprüfte Auswahl von einer erst danach geänderten Tour.
    string? lotFocus;  // ↳ Stellt den Tastaturfokus erst nach dem Zeichnen der neuen Liste her.
    void CaptureLot(int panel){  // ↳ Sichert die aktuelle Auswahl vor dem regulären Reiterwechsel.
        if(routePage==7&&comparedLoad is {Lot:>0} ask){  // ↳ Nur eine konkrete Charge kann zu einer bestimmten Zeile zurückführen.
            saleChoice=new(ask,priority,timeLimit,minimumUnits,sameGoods,availablePaths.ElementAtOrDefault(selectedPath),selectedPath,pathPage,boxPage);  // ↳ Merkt auch eine leere Trefferliste und die gesetzten Grenzen.
        }  // ↳ Die Vorschau wird beim nächsten Aufruf erneut geprüft.
        if(panel!=7||draft.Lot<=0)return;  // ↳ Mischladungen behalten ihren bisherigen Weg.
        if(lotOrigin is {} prior&&prior.Farm==V&&prior.Id==draft.Lot&&prior.Store==draft.Source)return;  // ↳ Zwischen Vergleich und Tour bleibt die ursprüngliche Herkunft erhalten.
        int free=V.FindLot(draft.Lot) is {} source?V.Uncommitted(source):0;  // ↳ Die freie Gesamtmenge auch bei einem Vergleich nur weniger Stücke merken.
        lotOrigin=new(V,draft.Lot,draft.Source,free,routePage==2?partPage:0,routePage==8?filterLot:-1,  // ↳ Speichert die Identität unabhängig von der momentanen Reihenfolge.
            routePage==8?reviewCount:draft.Limit,routePage==2?detailReturn:null);  // ↳ Behält eine gewählte Prüfmenge sowie den Rückweg zur vorherigen Ansicht.
    }  // ↳ Die Auswahl gehört ausschließlich zu diesem Fenster.
    void ResumeComparison(){  // ↳ Prüft die Angebote neu und wendet passende Filter wieder an.
        PrepareSales();comparedLoad=draft;  // ↳ Beträge und verfügbare Wege kommen ausschließlich aus der neuen Vorschau.
        if(saleChoice is not {} saved||saved.Ask!=draft||dayOffers!.Options.Count==0)return;  // ↳ Bei geänderter Ladung oder fehlendem Angebot gelten die normalen Vorgaben.
        priority=saved.Order;minimumUnits=saved.Units;timeLimit=Math.Min(saved.Time,longest);sameGoods=saved.Same;  // ↳ Stellt nur die Anzeigeeinstellungen wieder her.
        FilterPaths();  // ↳ Wendet alle vier Filter auf das neue Ergebnis an.
        if(saved.Row is not {} row)return;  // ↳ Ein Vergleich ohne Treffer hatte kein ausgewähltes Ziel.
        if(availablePaths.ElementAtOrDefault(saved.Index) is {} next&&next.Stock.SequenceEqual(row.Stock)&&  // ↳ Eine bloß gleiche Zeilennummer reicht nicht zur Übernahme.
            next.Buyers.SequenceEqual(row.Buyers)&&next.CounterSale?.Stall==row.CounterSale?.Stall){  // ↳ Prüft bei gleicher Ladung die Reihenfolge der Übergaben.
            selectedPath=saved.Index;pathPage=saved.Page;boxPage=saved.Box;  // ↳ Behält das Angebot und die aufgeblätterte Ladung bei.
        }else App.Tell("Die Auswahl hat sich geändert. Prüfe die aktuellen Angebote und Filter.");  // ↳ Ein anderes Angebot muss erneut beurteilt werden.
    }  // ↳ Jede Bestätigung läuft weiter über die reguläre Verkaufsprüfung.
    void RestoreLot(LotOrigin origin,bool review){  // ↳ Sucht die ursprüngliche Kennung in der jetzt gültigen Sortierung.
        var lots=S.Lots.OrderBy(l=>l.Until).ThenBy(l=>l.Id).ToArray();  // ↳ Gleiche Ordnung wie in Chargenlager und Prüfplan.
        int index=Array.FindIndex(lots,l=>l.Id==origin.Id);  // ↳ Die alte Seite kann nach einer Änderung falsch sein.
        if(index<0){App.Tell("Die Charge ist nicht mehr vorhanden. Wähle im Bestand eine andere Charge.");return;}  // ↳ Erklärt den Rückfall zur Übersicht.
        var lot=lots[index];  // ↳ Nutzt nur die aktuell vorhandene Partie.
        if(!review){  // ↳ Das Chargenlager zeigt sieben Zeilen je Seite.
            detail=index;detailPage=index/7;partPage=origin.Part;detailReturn=origin.Parent;  // ↳ Stellt auch Herkunft und einen übergeordneten Rückweg wieder her.
            return;  // ↳ Der Prüfplan besitzt eine eigene Seitenaufteilung.
        }  // ↳ Ende des Rückwegs zur Bestandsliste.
        reviewLot=lot.Id;reviewCount=Math.Min(lot.N,origin.Units);filterLot=origin.Filter;  // ↳ Setzt die Menge höchstens auf den vorhandenen Bestand.
        var filtered=lots.Select(l=>V.InspectLot(l,policy)).Where(a=>MatchesReview(a,filterLot)).ToArray();  // ↳ Zählt nur die aktuell sichtbaren Prüflose.
        int place=Array.FindIndex(filtered,a=>a.Lot.Id==lot.Id);  // ↳ Bezieht den Filter in die Zielseite ein.
        if(place<0){filterLot=0;place=index;App.Tell("Die Charge passt nicht mehr zum Filter. Unter Alle kannst du sie erneut prüfen.");}  // ↳ Zeigt dieselbe Charge auch nach einer Umstufung.
        lotOffset=place/5;  // ↳ Der Prüfplan zeigt fünf Lose je Seite.
    }  // ↳ Ende der Wiederherstellung.
    void ReturnToLot(bool review,bool keyboard){  // ↳ Der sichtbare Rückweg kehrt ohne Eingriff in die Welt zur ursprünglichen Zeile zurück.
        FreightTab(review?8:2);  // ↳ Der Reiterwechsel und der Rückknopf nutzen denselben Wiederaufbau.
        if(keyboard)lotFocus=review?"Prüflos "+reviewLot:"Bestand "+detail;  // ↳ Nach einer Tastaturaktion erhält die gewählte Ware den Fokus.
    }  // ↳ Mausklicks erzwingen keinen Tastaturmodus.
    void CheckLotOrigin(){  // ↳ Verwirft bei einer Bestandsänderung die alte Vorschau vor der Darstellung der Ladung.
        if(lotOrigin is not {} origin)return;  // ↳ Der normale Tourplan ohne einzelne Charge ist unverändert.
        if(origin.Farm!=V||origin.Id!=draft.Lot||origin.Store!=draft.Source){lotOrigin=null;saleChoice=null;return;}  // ↳ Die manuell geänderte Auswahl ist ein eigener Entwurf.
        var lot=V.FindLot(origin.Id);  // ↳ Prüft den Lagerort anhand der Kennung.
        string reason=lot==null?"Die Charge fehlt. Wähle eine andere Charge.":lot.Store!=origin.Store?"Der Lagerort hat sich geändert. Prüfe die Charge erneut.":  // ↳ Ein anderer Lagerort braucht eine neue Planung.
            lot.HeldSince>0?"Die Charge ist gesperrt. Prüfe sie vor einer Freigabe.":lot.Until<V.F.Day?"Die Charge ist abgelaufen. Prüfe den Bestand.":  // ↳ Trennt Qualitätssperre und Haltbarkeit.
            V.Uncommitted(lot)<=0||V.IngredientHeld(lot.K,lot.Q)?"Diese Charge ist gebunden. Prüfe die laufenden Aufträge.":  // ↳ Eine Sperre hat Vorrang vor einer bloßen Mengenänderung.
            V.Uncommitted(lot)!=origin.Free?"Die freie Menge hat sich geändert. Bitte vergleiche die Charge erneut.":"";  // ↳ Eine neue Bindung darf kein altes Angebot offen lassen.
        if(reason=="")return;  // ↳ Gültige Angebote verursachen hier keine erneute Routenberechnung.
        FreightTab(2);saleChoice=null;comparedLoad=null;draft=new(0,Valley.Village,V.LoadLimit);  // ↳ Wechselt zurück zur Charge und verwirft den veralteten Auftrag.
        App.Tell(reason);  // ↳ Erklärt den Grund auch dann, wenn inzwischen eine andere Ware verfügbar wäre.
    }  // ↳ Es wird kein Ersatzauftrag angelegt.
    internal void ResetFreight(){  // ↳ Löst den Bezug zum bisherigen Hof und zu seinem Preisvergleich.
        SelectCold(0);  // ↳ Beim Hofwechsel dürfen weder Rückbaufrage noch Speicherzahlen erhalten bleiben.
        clippedLoad=null;  // ↳ Ein neuer Ladeschein oder ein anderer Hof beginnt ohne gekürzte Vorwahl.
        useView=null;  // ↳ Auch die offene Verwertungskarte enthält den bisherigen Hof und dessen Chargen.
        lotOrigin=null;saleChoice=null;comparedLoad=null;lotFocus=null;routePage=-1;  // ↳ Keine Charge oder Rückkehr eines anderen Hofs behalten.
        cachedTour=null;quoted=null;originalLoad=null;slipRows=[];  // ↳ Ein alter Ladeschein ist auch bei gleichen Kennungen ungültig.
        dayOffers=null;sameGoods=null;availablePaths=[];fitting=null;  // ↳ Bei der nächsten Auswahl Lager, Käufer und Preis neu prüfen.
    }  // ↳ Ende der hofgebundenen Auswahl.
    void OpenFreight(int panel=0,int focus=0){  // ↳ Definiert die Aktion OpenFreight
        ResetFreight();  // ↳ Ein neuer Einstieg übernimmt keine alte Tour.
        repeatDays=routeListPage=confirmRoute=0;fridge=focus;draft=new(0,Valley.Village,V.TransportLimit(false));  // ↳ Setzt repeatDays auf routeListPage=confirmRoute=0
        FreightTab(panel);App.Open("freight");  // ↳ Setzt cachedTour auf null
    }  // ↳ Ende von OpenFreight
    void FreightTab(int panel){  // ↳ Definiert die Aktion FreightTab
        SelectCold(0);  // ↳ Ein Seitenwechsel verwirft Rückbaufragen und öffnet eine vorhandene Kühlung im Betrieb.
        clippedLoad=null;  // ↳ Die gekürzte Vorwahl gilt nur für den unmittelbar geöffneten Tourentwurf.
        useView=null;  // ↳ Eine andere Lieferseite übernimmt keine offene Bestätigung.
        CaptureLot(panel);var origin=lotOrigin;lotFocus=null;  // ↳ Merkt die Herkunft vor dem Zurücksetzen der Seiten.
        if(panel is not (0 or 7))lotOrigin=null;  // ↳ Eine neue Fachansicht beendet den bisherigen Rückweg.
        slipRows=[];  // ↳ Kehrt beim Reiterwechsel zur Tourübersicht zurück.
        if(routePage is not (1 or 9)||panel is not (1 or 9))detailReturn=null;  // ↳ Beim Vergleich der Kühlstufen den Rückweg zur Regenstation behalten.
        if(panel is 3 or 4 or 6 or 7 or 8 or 11)originalLoad=null;  // ↳ Setzt originalLoad auf null, falls panel is 3 or 4 or 6 or 7 or 8 or 11
        if(panel==6){  // ↳ Führt den Zweig aus, wenn panel==6
            repeatDays=V.FindRoute(draft)?.Interval??0;  // ↳ Setzt repeatDays auf V.FindRoute(draft)?… oder ersatzweise 0
            confirmRoute=0;  // ↳ Setzt confirmRoute auf 0
        }  // ↳ Ende von Bedingung panel==6
        if(panel==7)ResumeComparison();  // ↳ Vergleicht die aktuelle Ladung und übernimmt nur passende Einstellungen.
        if(panel==8)StartReview();  // ↳ Ruft StartReview auf, falls panel==8
        routePage=panel;partPage=detail=detailPage=runPage=0;removeCell=false;  // ↳ Setzt routePage auf panel
        if(origin!=null&&origin.Farm==V&&(panel==2||panel==8&&origin.Filter>=0))RestoreLot(origin,panel==8);  // ↳ Springt sowohl über den Reiter als auch über den Link zur passenden Zeile.
    }  // ↳ Ende von FreightTab
    static readonly string[] freightTabs=["Tour planen","Kühltechnik","Chargen","Belege","Haushalte","Kompost","Pläne","Absatz","Prüfen"];  // ↳ Initialisiert freightTabs mit ["Tour planen","Kühltechnik","Chargen"…
    void FreightWindow(){  // ↳ Definiert die Aktion FreightWindow
        CheckLotOrigin();  // ↳ Zeigt bei ungültig gewordener Ladung zuerst die betroffene Charge.
        Modal(139,65,1322,745,$"{S.Village}     /     Tag {F.Day}     /     {Euro.Show(F.Money)}     /     {V.Stock} Stück im Bestand","Frische & Wege");  // ↳ Ruft Modal auf
        if(routePage==1||routePage==2&&useView==null||routePage==0&&detailReturn is {Label:"Zur Abholung"}&&originalLoad==null)ReturnButton(1081,74);  // ↳ Rückweg aus dem Ladeschein zur Zusage ohne Buchung.
        else if(lotOrigin is {} origin){  // ↳ Nutzt den freien Platz über den Reitern für den Rückweg.
            bool review=origin.Filter>=0,keyboard=HasCursor;  // ↳ Der Prüfplan besitzt einen eigenen Rückweg und eine andere Seitengröße.
            LinkButton(1081,74,250,32,review?"Zur Prüfung":"Zur Charge",()=>ReturnToLot(review,keyboard),size:16);  // ↳ Führt zur gewählten Ware ohne einen Transport auszulösen.
        }  // ↳ Der Schließknopf bleibt unabhängig davon erreichbar.
        TabStrip(434,111,841,42,freightTabs,routePage==11?4:routePage,FreightTab);  // ↳ Ruft TabStrip auf
        LinkButton(1283,111,96,42,"Handel",()=>App.Open("shop"),size:16,control:"Zum Handel");  // ↳ Ruft LinkButton auf
        switch(routePage){  // ↳ Wählt den Fall für routePage
            case 0:Tour();break;  // ↳ Behandelt den Wert 0
            case 1:CoolingRoom();break;  // ↳ Behandelt den Wert 1
            case 2:case 3:Logbook();break;  // ↳ Behandelt den Wert 2
            case 4:Customers();break;  // ↳ Behandelt den Wert 4
            case 5:RecyclingWindow();break;  // ↳ Behandelt den Wert 5
            case 6:PlanBook();break;  // ↳ Behandelt den Wert 6
            case 7:SalesPathWindow();break;  // ↳ Behandelt den Wert 7
            case 8:InspectionWindow();break;  // ↳ Behandelt den Wert 8
            case 9:CoolingComparison();break;  // ↳ Behandelt den Wert 9
            case 10:LoadComparison();break;  // ↳ Behandelt den Wert 10
            case 11:BudgetBook();break;  // ↳ Behandelt den Wert 11
        }  // ↳ Nach dem Zeichnen sind die aktuellen Treffer der gewählten Seite bekannt.
        if(lotFocus is {} label){  // ↳ Bezieht den Tastaturfokus auf die neu aufgebaute Seite.
            cursor=hits.FindLastIndex(h=>h.label==label);keyboardMenu=App.Panel;lotFocus=null;  // ↳ Fehlt die Zeile, bleibt keine fremde Aktion fokussiert.
        }  // ↳ Ende von Fallunterscheidung für routePage
    }  // ↳ Ende von FreightWindow
    void PageBar(string title,int x,int y,int width,int total,int selected,int count,Action<int> change){  // ↳ Definiert die Aktion PageBar
        int pages=Math.Max(1,(total+count-1)/count);  // ↳ Initialisiert pages mit den größeren Wert aus (1,(total+count-1)/count)
        T(title,x,y+16,width-164,18,Green,false,true);  // ↳ Ruft T auf
        if(pages==1)return;  // ↳ Beendet den Aufruf, falls pages==1
        Button(x+width-159,y,44,32,"‹",()=>change(selected-1),  // ↳ Bietet „‹“ als Aktion an
            blocked:(selected>0)?null:"Du bist am Anfang der Liste.",control:title+" zurück");  // ↳ Übergibt (selected>0)?null:"Du bist am Anfang der…
        T($"{selected+1} / {pages}",x+width-114,y+16,68,16,Ink,true);  // ↳ Ruft T auf
        Button(x+width-44,y,44,32,"›",()=>change(selected+1),  // ↳ Bietet „›“ als Aktion an
            blocked:(selected+1<pages)?null:"Es gibt keine weiteren Einträge.",control:title+" weiter");  // ↳ Übergibt (selected+1<pages)?null:"Es gibt keine…
    }  // ↳ Ende von PageBar
    string StoreText(int id)=>id==Valley.Village?"Dorfrunde   ·   Haushalte":  // ↳ StoreText liefert je nach id==Valley.Village entweder "Dorfrunde ·… oder V.DepotName(id)+"…
        V.DepotName(id)+"   ·   "+V.Stored(id)+(id==0?" Stück":$" / {V.RackCapacity(id)}");  // ↳ Verknüpft die Teilausdrücke mit +
    (Shipment Draft,int Wanted)? clippedLoad;  // ↳ Merkt nur für den unveränderten Entwurf eine durch die Traglast verkleinerte Wunschmenge.
    void SwitchCarrier(bool staff){  // ↳ Wechselt den Transport ohne Änderung von Charge, Lager, Ziel oder Kundenauswahl.
        if(staff==draft.Staff)return;  // ↳ Eine erneute Wahl derselben Person ändert den Entwurf nicht.
        int capacity=V.TransportLimit(staff);  // ↳ Beachtet die für diese Person verfügbare Tragehilfe.
        int wanted=clippedLoad is {} prior&&prior.Draft==draft?prior.Wanted:  // ↳ Stellt eine frühere Beschränkung nur bei unveränderter Tour wieder her.
            draft.Lot>0||draft.Limit<V.TransportLimit(draft.Staff)?draft.Limit:capacity;  // ↳ Nur eine automatische, bisher voll ausgelastete Tour wächst mit der Traglast.
        draft=draft with{Staff=staff,Limit=Math.Min(wanted,capacity)};  // ↳ Überschreitet weder Wunschmenge noch Ladekapazität.
        clippedLoad=wanted>capacity?(draft,wanted):null;  // ↳ Vergisst die Hilfsangabe, sobald der Wunsch vollständig erfüllt ist.
    }  // ↳ Ende des Fahrerwechsels.
    void Tour(){  // ↳ Definiert die Aktion Tour
        TourLimitNote="";  // ↳ Keine alte Begründung bei leerer, gesperrter oder bereits laufender Tour übernehmen.
        SlipOrigin="";  // ↳ Übernimmt beim Umwählen keine Namen vom vorigen Entwurf.
        int[] stores=[0,..S.Sites.Where(b=>b.Owner==0&&b.Kind=="shed"&&V.Cold(b.Id)!=null).Select(x=>x.Id).Order()];  // ↳ Initialisiert stores mit [0,..S.Sites.Where(b=>b.Owner==0&&b.Kind=…
        if(!stores.Contains(draft.Source)){  // ↳ Ein entfernter Schuppen darf keine stillschweigende Ersatzfahrt erzeugen.
            draft=new(0,Valley.Village,V.LoadLimit);FreightTab(2);App.Tell("Das Startlager fehlt. Prüfe die verfügbaren Chargen.");return;  // ↳ Weicht zur Bestandsliste aus.
        }  // ↳ Ende der Lagerprüfung.
        int[] dest=[Valley.Village,..stores.Where(x=>x!=draft.Source)];  // ↳ Initialisiert dest mit [Valley.Village,..stores.Where(x=>x!=draft…
        if(!dest.Contains(draft.Target)){draft=draft with{Target=Valley.Village};App.Tell("Das Ziel ist nicht mehr möglich. Prüfe die Dorfrunde oder wähle ein anderes Lager.");}  // ↳ Erklärt das Ausweichen bei einem fehlenden Ziel.
        var goods=S.Lots.Where(l=>l.Store==draft.Source).OrderBy(l=>l.Until).ThenBy(l=>l.Id).ToArray();  // ↳ Initialisiert goods mit ein Array aus S.Lots.Where(l=>l.Store==draft.Source)…
        int lot=Array.FindIndex(goods,l=>l.Id==draft.Lot)+1;  // ↳ Initialisiert lot mit Array.FindIndex(goods,l=>l.Id==draft.Lot)…
        if(lot==0&&draft.Lot!=0){  // ↳ Eine fehlende Einzelcharge wird nicht durch eine Mischladung ersetzt.
            draft=draft with{Lot=0};FreightTab(2);App.Tell("Die Charge fehlt im Startlager. Bitte wähle sie erneut aus.");return;  // ↳ Verlangt eine neue Auswahl im Bestand.
        }  // ↳ Automatisches Mischen bleibt nur als eigene Auswahl erhalten.
        int capacity=V.TransportLimit(draft.Staff);  // ↳ Initialisiert capacity mit V.TransportLimit(draft.Staff)
        draft=draft with{Limit=Math.Min(capacity,draft.Limit)};  // ↳ Setzt draft auf eine Kopie von draft mit angepassten Werten
        if(clippedLoad is {} prior&&prior.Draft!=draft)clippedLoad=null;  // ↳ Bei einer geänderten Auswahl zählt ausschließlich die neu angezeigte Menge.
        bool sale=draft.Target==Valley.Village;  // ↳ Initialisiert sale mit draft.Target==Valley.Village
        T("01    Ladung",170,199,210,24,Ink,false,true);  // ↳ Zeichnet den Text „01  Ladung“
        var repeat=V.FindRoute(draft);  // ↳ Initialisiert repeat mit V.FindRoute(draft)
        Button(391,182,205,34,repeat!=null?$"Plan #{repeat.Id}":V.DueRoutes>0?$"{V.DueRoutes} Pläne fällig":"Plan speichern",()=>FreightTab(6),size:16,control:"Zum Planbuch");  // ↳ Bietet „Zum Planbuch“ als Aktion an
        Choice("tour.start",170,226,427,stores.Select(StoreText).ToArray(),Array.IndexOf(stores,draft.Source),n=>{  // ↳ Ruft Choice auf
            if(stores[n]==draft.Source)return;  // ↳ Die Bestätigung derselben Quelle behält die konkrete Charge.
            draft=draft with{Source=stores[n],Lot=0,Target=stores[n]==draft.Target?Valley.Village:draft.Target};},"Startlager für die Abholung. Wechsel hebt die Chargenauswahl auf.");  // ↳ Hebt die Wahl nur bei einem anderen Startlager auf und verhindert die Fahrt zum selben Lager.
        Choice("tour.end",170,273,427,dest.Select(StoreText).ToArray(),Array.IndexOf(dest,draft.Target),n=>draft=draft with{Target=dest[n]},"Verkaufen oder in ein anderes Lager bringen.");  // ↳ Ruft Choice auf
        Choice("tour.lot",170,321,427,["Automatisch mischen",..goods.Select(l=>$"#{l.Id}   {Product(l.K)}   ·   {V.Uncommitted(l)} frei   ·   bis Tag {l.Until}")],lot,  // ↳ Ruft Choice auf
            n=>draft=draft with{Lot=n==0?0:goods[n-1].Id},"Einzelne Charge festlegen oder automatisch zusammenstellen.");  // ↳ Übergibt n=>draft=draft with{Lot=n==0?0:goods[n-1]…
        RangeField("tour.limit","Maximal",170,374,427,draft.Limit,1,capacity,n=>draft=draft with{Limit=n},"Stk.",hint:"Verfügbare Menge, freie Plätze, Traglast und Kaufkraft begrenzen die Tour.");  // ↳ Ruft RangeField auf
        Choice("tour.rank",170,424,427,["Kürzeste Haltbarkeit zuerst","Hoher Warenwert zuerst"],draft.Revenue?1:0,n=>draft=draft with{Revenue=n==1},"Preis oder knappe Restlaufzeit priorisieren.");  // ↳ Ruft Choice auf
        if(draft.Staff||V.Shift&&S.Trips<4){  // ↳ Führt den Zweig aus, wenn draft.Staff||V.Shift&&S.Trips<4
            Choice("tour.who",170,474,427,[S.Name,"Mira   ·   "+Many(4-S.Trips,"Weg","Wege")+" frei"],draft.Staff?1:0,n=>SwitchCarrier(n!=0),  // ↳ Übernimmt die Menge auch bei einer derzeit gesperrten Fahrt.
                "Feste Mengen bleiben bis zur Traglast erhalten. Automatische Vollbeladung richtet sich nach der Tragehilfe.");  // ↳ Erklärt den Unterschied zwischen konkreter Wahl und voller Kapazität.
        }else T(!V.Shift?$"Zu Fuß mit {S.Name}   ·   Hilfe im Handel buchbar":"Miras Wege sind verbraucht.",170,494,426,17,Fade);  // ↳ Ende von Bedingung draft.Staff||V.Shift&&S.Trips<4
        if(sale){  // ↳ Führt den Zweig aus, wenn sale
            T("02    Ziele",170,545,270,23,Ink,false,true);  // ↳ Zeichnet den Text „02  Ziele“
            Choice("tour.priority",170,570,427,["Schnellste Reihenfolge","Höchster Gesamterlös"],draft.Fastest?0:1,n=>draft=draft with{Fastest=n==0},"Vergleicht alle Reihenfolgen mit der gleichen Ladung. Frühere Verkäufe beeinflussen spätere Preise.");  // ↳ Ruft Choice auf
            foreach(var a in V.Buyers){  // ↳ Verarbeitet jedes a aus V.Buyers
                int bit=1<<(a.Id-2);  // ↳ Initialisiert bit mit 1<<(a.Id-2)
                Toggle("tour.b"+a.Id,170+(a.Id%2)*215,621+((a.Id-2)/2)*54,209,$"{a.Name}  ·  {V.Demand(a.Id)} Stk.",(draft.Mask&bit)!=0,  // ↳ Ruft Toggle auf
                    yes=>draft=draft with{Mask=yes?draft.Mask|bit:draft.Mask&~bit},$"Haushalt einbeziehen. Etat {Euro.Show(a.Wallet)}. Bedarf vor Prüfung des Preises.");  // ↳ Übergibt yes=>draft=draft with{Mask=yes?draft…
            }  // ↳ Ende von Schleife über V.Buyers
            if(V.Trip==null&&draft.Mask!=0&&goods.Length>0)Button(170,730,427,45,"Absatz vergleichen",CompareToday);  // ↳ Bietet „Absatz vergleichen“ als Aktion an, falls V.Trip==null&&draft.Mask!=0&&goods…
            else T("Bedarf vor Preisprüfung   ·   Zusage bis Mitternacht",170,757,427,16,Green);  // ↳ Führt den Alternativzweig aus
        }else{  // ↳ Ende von Bedingung sale
            T("02    Umlagerung",170,548,410,23,Ink,false,true);  // ↳ Zeichnet den Text „02  Umlagerung“
            Hint("Nur frische Rohwaren mit möglichem Zeitgewinn kommen in die Kühlzelle. Für die Küche oder den Stand zuerst zurück ins Hoflager bringen.",170,584,406,Fade,18,25);  // ↳ Ruft Hint auf
            if(draft.Target>0&&V.Stored(draft.Target)>=V.RackCapacity(draft.Target))  // ↳ Zeichnet den Text „Kein freier Platz am Ziel“, falls draft.Target>0&&V.Stored(draft.Target)>…
                T("Kein freier Platz am Ziel",170,748,424,18,Rust,false,true);  // ↳ Zeichnet den Text „Kein freier Platz am Ziel“
            else Button(170,727,424,43,"Kühlung einstellen",()=>{fridge=draft.Target>0?draft.Target:draft.Source;FreightTab(1);});  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Alternativzweig
        var key=(V,V.Revision,draft);  // ↳ Initialisiert key mit (V,V.Revision,draft)
        if(quoted!=key){cachedTour=V.PlanFreight(draft);freightDealNote=V.FreightDealNote(cachedTour);quoted=key;runPage=0;slipRows=[];}  // ↳ Die Warnung wird nur mit dem tatsächlichen Ladeschein neu berechnet.
        var p=cachedTour!;  // ↳ Initialisiert p mit cachedTour!
        if(slipRows.Count>0){ShowSlipPrice(p);return;}  // ↳ Blendet während der Erklärung Karte und Versandknopf aus.
        Box(626,189,805,289,Pine,18);  // ↳ Ruft Box auf
        if(V.Trip is {} busy){  // ↳ Führt den Zweig aus, wenn V.Trip is {} busy
            var actor=S.People[busy.Actor];  // ↳ Initialisiert actor mit S.People[busy.Actor]
            T(busy.Returning?"Rücktransport":busy.Loaded?"Lieferung läuft":"Abholung läuft",655,235,735,30,Milk,false,true);  // ↳ Ruft T auf
            T($"{actor.Name}   ·   {busy.Units} Stück   ·   {V.DepotName(busy.Source)}",655,284,730,21,Sub);  // ↳ Ruft T auf
            Button(655,382,280,48,"Zur Lieferung",()=>{App.Open("");View.Track(actor);},true,true,true);  // ↳ Bietet „Zur Lieferung“ als Aktion an
            if(!busy.Returning)CancelButton(952,382,295,48,"Resttour abbrechen",()=>{V.Cancel(busy.Actor==1);App.Open("");},false,true,true);  // ↳ Ruft CancelButton auf, falls !busy.Returning
            Hint("Erfolgte Übergaben bleiben bezahlt. Nach dem Laden geht die restliche Ware bei einem Abbruch zurück ins Ausgangslager.",654,528,720,Fade,21,29);return;  // ↳ Ruft Hint auf
        }  // ↳ Ende von Bedingung V.Trip is {} busy
        if(originalLoad is {} initial){  // ↳ Führt den Zweig aus, wenn originalLoad is {} initial
            // Rücknahme einer übernommenen Alternative: ein leiser Rückweg im Kopf statt einer Platte.
            LinkButton(1098,74,275,32,"Zurück zum vorigen Entwurf",()=>{draft=initial;originalLoad=null;quoted=null;},size:16,control:"Vorigen Entwurf laden");  // ↳ Ruft LinkButton auf
        }  // ↳ Ende von Bedingung originalLoad is {} initial
        if(lot>0)SlipOrigin=CargoLabel(goods[lot-1]);  // ↳ Die Einzelwahl verweist direkt auf die bereits geprüfte Lagerliste.
        if(p.Count==0){  // ↳ Auch eine gesperrte Fahrt hat eine überprüfbare Chargenauswahl.
            LoadingHelp(p);  // ↳ Begründet weiterhin die Sperre.
            if(SlipOrigin!="")T(SlipOrigin,652,501,740,16,Green);  // ↳ Die Sortenangabe stellt keine Zusage dar.
            return;  // ↳ Ohne Ladung bleibt die Abfahrt gesperrt.
        }  // ↳ Ende der gesperrten Tour.
        RouteMap(p);  // ↳ Ruft RouteMap mit p auf
        PageBar($"Ladeschein   ·   {p.Count} von {draft.Limit} Stück",635,SlipOrigin==""?494:479,786,p.Lines.Count,runPage,4,n=>runPage=n);  // ↳ Schafft Platz für die eindeutige Einzelcharge unter der Überschrift.
        if(SlipOrigin!="")T(SlipOrigin,635,521,786,16,Green);  // ↳ Ein gemischter Ladeschein bekommt keine pauschale Sortenangabe.
        int row=0;  // ↳ Initialisiert row mit 0
        Array.Fill(slipNotes,"");  // ↳ Ruft Array.Fill auf
        foreach(var line in p.Lines.Skip(runPage*4).Take(4)){  // ↳ Verarbeitet jedes line aus p.Lines.Skip(runPage*4).Take(4)
            int index=runPage*4+row;  // ↳ Merkt den vollständigen Zeilenindex vor dem Wechsel zur nächsten Ware.
            int y=537+41*row;  // ↳ Initialisiert y mit 537+41*row
            var item=V.FindLot(line.Lot)!;  // ↳ Initialisiert item mit V.FindLot(line.Lot)!
            Box(634,y,787,37,new("e6eee6"),9);  // ↳ Ruft Box auf
            Icon(item.K,655,y+18,29);  // ↳ Ruft Icon auf
            T($"{line.N} × {Product(item.K)}",679,y+18,218,17,Ink);  // ↳ Ruft T auf
            T(slipNotes[row++]=SlipNote(item,sale),901,y+18,178,16,Green);  // ↳ Ruft T auf
            T(sale?S.People[line.Person].Name:V.DepotName(draft.Target),1081,y+18,190,17,Ink);  // ↳ Ruft T auf
            if(sale&&p.CanStart)LinkButton(1274,y+1,144,35,Euro.Show(line.Value)+" ›",()=>{  // ↳ Öffnet nur für eine tatsächlich mögliche Lieferung die Rechnung.
                slipIndex=index;slipRows=V.FreightPriceParts(p,index);  // ↳ Prüft vor der Anzeige den aktuellen Plan und die echte Reihenfolge.
                if(slipRows.Count==0)quoted=null;  // ↳ Verlangt bei einer überholten Auswahl eine neue Tourvorschau.
            },size:16,control:"Ladescheinpreis "+(index+1),advice:"Zeigt die Preisanteile und den Mengenabschlag für diesen Posten.");  // ↳ Ordnet jedem Posten eine eindeutige Bedienfläche zu.
            else T(sale?Euro.Show(line.Value):"Umlagern",1277,y+18,126,17,Green,false,false,true);  // ↳ Lässt gesperrte Lieferungen und Umlagerungen unverändert.
        }  // ↳ Ende von Schleife über p.Lines.Skip(runPage*4).Take…
        if(!p.CanStart){  // ↳ Führt den Zweig aus, wenn !p.CanStart
            Hint(p.Reason,636,725,448,Rust,17,21);  // ↳ Ruft Hint auf
            Button(1104,720,318,54,"Alternativen prüfen",CompareLoads);return;  // ↳ Bietet „Alternativen prüfen“ als Aktion an
        }  // ↳ Ende von Bedingung !p.CanStart
        int noteWidth=420;  // ↳ Der ursprüngliche Zahlungshinweis bleibt auch bei einer Teilladung sichtbar.
        if(p.Remainder is {} rest){  // ↳ Nur unvollständige, tatsächlich startbare Dorfrunden erläutern.
            TourLimitNote=(rest.Cause==FreightBlock.Demand?"Bedarf gedeckt":"Kaufkraft begrenzt")+$" · {rest.Units} Stück übrig";  // ↳ Nennt den Engpass ohne private Haushaltsbeträge.
            if(draft.Mask!=15){  // ↳ Die Auswahl lässt sich vor der Freigabe auf das ganze Dorf erweitern.
                noteWidth=283;  // ↳ Hält rechts neben der Erklärung eine eigene Bedienfläche frei.
                Button(931,720,160,54,"Alle einbeziehen",()=>draft=draft with{Mask=15},size:16,control:"Alle Haushalte prüfen",  // ↳ Ändert nur den Entwurf und lässt die Vorschau neu rechnen.
                    advice:"Alle vier Haushalte für diese Vorschau wählen. Die Lieferung startet erst nach deiner Bestätigung.");  // ↳ Kündigt keine zusätzliche Abnahme an.
            }  // ↳ Ende der optionalen Erweiterung.
            T(TourLimitNote,636,726,noteWidth,15,Rust,false,true);  // ↳ Zeigt den freien Rest nach der geplanten Übergabe.
        }  // ↳ Ende der Erläuterung.
        T(sale?"Abrechnung erst bei der Übergabe":"Lagerwechsel erst nach Ankunft",636,p.Remainder==null?749:754,noteWidth,p.Remainder==null?17:15,Fade);  // ↳ Die Buchung bleibt von der Vorschau getrennt.
        Button(1104,720,318,54,sale?"Dorfrunde starten":"Umlagern",()=>{  // ↳ Ruft Button auf
            string action=sale?$"Dorfrunde · {p.Count} Stück für {Euro.Show(p.Value)}":$"{p.Count} Stück nach {V.DepotName(p.Options.Target)} umlagern";  // ↳ Ein Lagerwechsel bringt kein Geld ein.
            CheckDispatch(action,p.Lines.SelectMany(l=>Enumerable.Repeat(l.Lot,l.N)),()=>{  // ↳ Nur die tatsächlich verladenen Einheiten mit der Hausabholung vergleichen.
                if(App.Act(repeat==null?V.Send(p):V.SendPlan(repeat.Id,p))){App.Open("");View.Track(p.Options.Staff?V.Helper:V.Player);}  // ↳ Erst nach bestätigtem Auftrag zur ausführenden Person wechseln.
                else quoted=null;  // ↳ Bei einer inzwischen unmöglichen Fahrt den Ladeschein neu ermitteln.
            });  // ↳ Ende der Freigabe für die angezeigte Ladung.
        },  // ↳ Ende von anonyme Funktion
            blocked:(p.CanStart)?null:p.Reason,primary:true);  // ↳ Übergibt (p.CanStart)?null:p.Reason
    }  // ↳ Ende von Tour
    string freightDealNote="";  // ↳ Erklärt den ersten vom geplanten Abgang betroffenen Vertragstermin.
    void RouteMap(Manifest p){  // ↳ Definiert die Aktion RouteMap
        var a=draft.Staff?V.Helper:V.Player;  // ↳ Initialisiert a mit je nach draft.Staff entweder V.Helper oder V.Player
        var points=p.Legs.SelectMany(l=>l.Path).Prepend(a.At).ToArray();  // ↳ Initialisiert points mit ein Array aus p.Legs.SelectMany(l=>l.Path).Prepend(a.At)
        int xmin=points.Min(c=>c.X),xmax=points.Max(c=>c.X),zmin=points.Min(c=>c.Z),zmax=points.Max(c=>c.Z);  // ↳ Legt xmin, xmax, zmin, zmax vom Typ int an
        float scale=Math.Min(18,Math.Min(296f/Math.Max(1,xmax-xmin),195f/Math.Max(1,zmax-zmin)));  // ↳ Initialisiert scale mit den kleineren Wert aus (18,Math.Min(296f/Math.Max(1,xmax-xmin)…
        Vector2 At(Cell c)=>new(830+(c.X-(xmin+xmax)*.5f)*scale,330+(c.Z-(zmin+zmax)*.5f)*scale);  // ↳ Definiert die lokale Funktion At
        Box(648,209,363,250,new("203f38"),14);  // ↳ Ruft Box auf
        var here=At(a.At);  // ↳ Initialisiert here mit At(a.At)
        DrawCircle(here,6,Ice);  // ↳ Ruft DrawCircle auf
        var stops=new List<Vector2>();  // ↳ Initialisiert stops mit ein neues Objekt vom Typ List<Vector2>
        for(int i=0;i<p.Legs.Count;i++){  // ↳ Wiederholt den Schritt, solange i<p.Legs.Count
            foreach(var c in p.Legs[i].Path){  // ↳ Verarbeitet jedes c aus p.Legs[i].Path
                var there=At(c);DrawLine(here,there,i==0?Ice:Ochre,3.8f,true);here=there;  // ↳ Initialisiert there mit At(c)
            }  // ↳ Ende von Schleife über p.Legs[i].Path
            stops.Add(here);  // ↳ Ergänzt here in stops
        }  // ↳ Ende von Zählschleife
        int j=0;  // ↳ Initialisiert j mit 0
        foreach(var pt in stops){  // ↳ Verarbeitet jedes pt aus stops
            DrawCircle(pt,13,j==0?Ice:Ochre);  // ↳ Ruft DrawCircle auf
            T((++j).ToString(),pt.X-12,pt.Y,24,16,Ink,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Schleife über stops
        T($"{Measures.Show(Decimals.From(p.Metres),Unit.Metre)}   ·   ca. {Math.Ceiling(p.Budget)} Min.",1031,222,370,23,Milk,false,true);  // ↳ Ruft T auf
        T(p.Value>0?Euro.Show(p.Value,true):"Lagerwechsel",1031,261,356,24,Ochre,false,true);  // ↳ Ruft T auf
        if(freightDealNote!="")T(freightDealNote,1031,285,370,15,Ochre,false,true);  // ↳ Warnt unter dem Betrag vor dem gefährdeten Lageranteil und lässt den Zahlungshinweis stehen.
        for(int i=0;i<p.Legs.Count;i++){  // ↳ Wiederholt den Schritt, solange i<p.Legs.Count
            var leg=p.Legs[i];  // ↳ Initialisiert leg mit p.Legs[i]
            string text=i==0?"Abholung":leg.Person>0?S.People[leg.Person].Name:V.DepotName(draft.Target);  // ↳ Initialisiert text mit je nach i==0 entweder "Abholung" oder leg.Person>0?S…
            T($"{i+1}    {text}",1032,307+31*i,220,17,Sub);  // ↳ Ruft T auf
            T($"{Math.Ceiling(leg.Minutes)} Min.",1260,307+31*i,134,16,Milk,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von RouteMap
}  // ↳ Ende von Hud
