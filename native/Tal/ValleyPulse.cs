using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// What the valley decides by itself, and what the farm has decided: the day's demand,
// the neighbouring farms, the decisions of this session and the habits kept in the save.
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int habitPage;  // ↳ Legt habitPage vom Typ int an
    string forgetHabit="",dailyNote="";  // ↳ Legt forgetHabit, dailyNote vom Typ string an
    Task<MindAnswer>? dailyJob;  // ↳ Legt dailyJob vom Typ Task<MindAnswer>? an
    BloomTicket? dailyTicket;  // ↳ Legt dailyTicket vom Typ BloomTicket? an
    CancellationTokenSource? dailyStop;  // ↳ Legt dailyStop vom Typ CancellationTokenSource? an
    Valley? dailyWorld;  // ↳ Legt dailyWorld vom Typ Valley? an
    internal string DailyNote=>dailyNote;  // ↳ DailyNote liefert dailyNote
    internal bool DailyPending=>dailyJob!=null;  // ↳ DailyPending liefert dailyJob!=null

    void StopDaily(){  // ↳ Hofwechsel und Gerätewiderruf trennen dieselbe offene Tagesrückfrage vom Spiel.
        using var stop=dailyStop;  // ↳ Gibt die Quelle nach dem Abbruch wieder frei.
        dailyStop=null;dailyJob=null;dailyTicket=null;dailyNote="";  // ↳ Auch eine bereits eingetroffene, noch nicht abgeholte Antwort darf den Kernentscheid nicht ersetzen.
        stop?.Cancel();  // ↳ Nimmt eine wartende Anfrage zurück oder signalisiert dem laufenden Dienst den Abbruch.
    }  // ↳ Ende der Rücknahme ohne Änderung am Hof.

    // The kernel has already decided at daybreak. A released local model may revise each
    // daily decision once while the game goes on. Nothing waits for its answer.
    void PollDaily(){  // ↳ Definiert die Aktion PollDaily
        if(dailyWorld!=V){  // ↳ Führt den Zweig aus, wenn dailyWorld!=V
            StopDaily();dailyWorld=V;  // ↳ Der neue Hof übernimmt weder die fremde Antwort noch den alten Hinweis.
        }  // ↳ Ende von Bedingung dailyWorld!=V
        if(dailyJob==null){  // ↳ Führt den Zweig aus, wenn dailyJob==null
            if(V.S.Intelligence==null||V.Resting||!Device.Enabled)return;  // ↳ Auch der Prüfdienst benötigt die gespeicherte Freigabe am Gerät.
            if(V.Brain.NextDaily() is not {} ticket)return;  // ↳ Beendet den Aufruf, falls V.Brain.NextDaily() is not {} ticket
            dailyTicket=ticket;dailyStop=new();  // ↳ Setzt dailyTicket auf ticket
            dailyNote="Lokales Modell prüft   ·   "+DecisionNames.Title(ticket.Spec.Id);  // ↳ Setzt dailyNote auf "Lokales Modell prüft · "+DecisionNames…
            dailyJob=AskForWindow(ticket,dailyStop.Token);  // ↳ Bindet die Tagesrückfrage weiter an den aktuell geladenen Hof
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung dailyJob==null
        if(!dailyJob.IsCompleted||dailyTicket is not {} asked)return;  // ↳ Beendet den Aufruf, falls !dailyJob.IsCompleted||dailyTicket is…
        var job=dailyJob;  // ↳ Initialisiert job mit dailyJob
        dailyJob=null;dailyTicket=null;dailyStop?.Dispose();dailyStop=null;  // ↳ Setzt dailyJob auf null
        string title=DecisionNames.Title(asked.Spec.Id);  // ↳ Initialisiert title mit DecisionNames.Title(asked.Spec.Id)
        if(!job.IsCompletedSuccessfully){dailyNote="Kernregel bleibt   ·   "+title;QueueRedraw();return;}  // ↳ Führt den Zweig aus, wenn !job.IsCompletedSuccessfully
        var answer=job.Result;  // ↳ Initialisiert answer mit job.Result
        var result=V.Brain.Revise(asked,answer);  // ↳ Initialisiert result mit V.Brain.Revise(asked,answer)
        if(result.Ok&&answer.FromModel){  // ↳ Führt den Zweig aus, wenn result.Ok&&answer.FromModel
            dailyNote="Lokales Modell   ·   "+title;  // ↳ Setzt dailyNote auf "Lokales Modell · "+title
            App.Act(Result.Yes("Lokales Modell · "+result.Message));  // ↳ Ruft App.Act auf
        }else dailyNote="Kernregel bleibt   ·   "+title+"   ·   "+(answer.FromModel?result.Message:answer.Status.Split(" · ")[0]);  // ↳ Ende von Bedingung result.Ok&&answer.FromModel
        QueueRedraw();  // ↳ Ruft QueueRedraw auf
    }  // ↳ Ende von PollDaily

    bool showFarmPrices;  // ↳ Nur im Talgeschehen sichtbar.
    internal FarmOffer? ShownOffer {get;private set;}  // ↳ Nachvollziehbare erste Partie aus den sichtbaren Karten.
    int regionalFarm=-1;bool compareCrops;  // ↳ Innerhalb der Preisversuche genau einen Betrieb ansehen.
    (int Day,int Revision,int Farm) regionalKey;  // ↳ Jeder Einstieg leert den Schlüssel und lässt den vorigen Hof frei.
    IReadOnlyList<RegionalChoice> cropValues=[];  // ↳ Keine weitere Auswertung beim bloßen Neuzeichnen.
    internal int ShownFarm {get;private set;}=-1;  // ↳ Nur die sichtbare Einzelansicht meldet einen Betrieb.
    internal RegionalSale? ShownSale {get;private set;}  // ↳ Die Bedienprobe kontrolliert den tatsächlich gezeichneten Beleg.
    internal RegionalChoice? ShownCrop {get;private set;}  // ↳ Den aktuell besten Kandidaten mit dem Kern vergleichen.
    void RegionalWindow(NeighbourFarm farm){  // ↳ Historische Abnahme und heutige Vorschau auf getrennten Seiten zeigen.
        ShownFarm=farm.Id;var world=V;var policy=V.Policy("world");  // ↳ Spätere Eingaben gelten nur für dieselbe Wahl am selben Hof.
        Choice("regional.farm",658,261,427,V.Neighbours.Select(f=>Valley.EstateName(f.Id)).ToArray(),farm.Id,i=>regionalFarm=i,"Nur Verkäufe dieses Nachbarbetriebs anzeigen.");  // ↳ Keine fremden Erlöse in die Berechnung übernehmen.
        LinkButton(1100,258,328,43,"Zurück zu Preisversuchen",()=>regionalFarm=-1);  // ↳ Der Rückweg verbucht keine weitere Lieferung.
        TabButton(658,315,189,43,"Abnahmen",()=>compareCrops=false,!compareCrops,size:16,control:"Region Abnahmen");  // ↳ Auch zurückgehaltene Ware ist noch kein Verkauf.
        TabButton(858,315,213,43,"Anbauvergleich",()=>compareCrops=true,compareCrops,size:16,control:"Region Anbau");  // ↳ Heutige Werte ohne Zusage vergleichen.
        string? block=policy.Mode!=Assistance.Autonomous||!policy.CanOrder?"Unter Bloom World den Tagesentscheid erlauben.":  // ↳ Der Betrieb braucht eine ausdrückliche Freigabe.
            !policy.PricePlans?"Unter Bloom World eigene Preisgrenzen einschalten.":!F.Options.Market?"Bei festen Preisen ruht die Absatzwahl.":null;  // ↳ Ohne Marktregel keine veränderliche Nachfrage vortäuschen.
        SwitchButton(1081,315,347,43,"Absatz für alle drei Höfe",()=>{  // ↳ Die Regel gilt gemeinsam, die Betriebe rechnen getrennt.
            if(world!=V||!mindOpen||mindTab!=4||!showFarmPrices||regionalFarm!=farm.Id||policy!=V.Policy("world")||!F.Options.Market||block!=null)return;  // ↳ Keine veraltete Freigabe übernehmen.
            if(App.Act(V.ConfigureMind("world",policy with{SalesSignals=!policy.SalesSignals})))App.RememberGarden();  // ↳ Wie jede Änderung der Modulrechte speichern.
        },blocked:block,on:policy.SalesSignals,size:16,control:"Region Absatz",advice:"Ab der nächsten Aussaat berücksichtigt jeder Betrieb nur seine eigenen bezahlten Lieferungen.");  // ↳ Kein Neuverkauf durch die Umschaltung.
        T(block??(policy.SalesSignals?"Ab nächster Aussaat mit Absatzvergleich. Laufende Pläne bleiben.":"Nur Vorschau. Bisherige Wahl nach Vortagespreis und Anbauzeit."),658,385,769,16,Green);  // ↳ Die angezeigte Rangfolge ist kein Auftrag.
        if(compareCrops){ShowRegionalCrops(farm);return;}  // ↳ Die Vorschau überdeckt keine aktiven Belegfelder.
        if(farm.Book is not {} book){  // ↳ Aus alten Gesamtbeträgen keine einzelnen Verkäufe zurückrechnen.
            Hint("Noch kein Einzelbeleg. Erst wenn der Regionalmarkt bezahlt, steht die Lieferung hier. Ältere Summen bleiben links erhalten.",658,445,739,Ink,18,27);return;  // ↳ Lagerware und Absagen bleiben auf der Preisseite.
        }  // ↳ Ende des Hinweises bei fehlenden Abnahmen.
        int y=423;foreach(var sale in book.Sales){  // ↳ Höchstens sechs bezahlte Lieferungen in umgekehrter Tagesfolge.
            ShownSale??=sale;T($"Tag {sale.Day} · {sale.Units} × {Product(sale.Crop)}",661,y,527,17,Ink);  // ↳ Tagesbezug unabhängig vom laufenden Preisversuch.
            T(Euro.Show(sale.Paid),1190,y,236,17,Green,false,false,true);  // ↳ Den tatsächlichen Eingang statt eines Mindestpreises zeigen.
            T(sale.Market?$"Nachfrage {sale.Demand:0.#%}   ·   Angebot zuvor {sale.Supply} Stück   ·   Knappheit {sale.Gap} %":"Festpreis · zählt nicht für die Absatzwahl",661,y+23,763,15,Fade);y+=55;  // ↳ Öffentliches Marktinteresse vor der eigenen Lieferung.
        }  // ↳ Ende der sichtbaren Belege.
        T(book.Earlier==0?"Bis zu sechs bezahlte Lieferungen je Hof.":$"Davor {book.Earlier} Lieferungen · {book.Units} Stück · {Euro.Show(book.Paid)}",661,770,763,16,Green);  // ↳ Die ältere Summe wird nicht als Einzelpreis verwendet.
    }  // ↳ Ende der historischen Ansicht.
    void ShowRegionalCrops(NeighbourFarm farm){  // ↳ Dieselbe Sortierung wie bei einer heute begonnenen Aussaat.
        if(!F.Options.Market){Hint("Bei festen Preisen fehlen wechselnde Marktgebote. Die Betriebe wählen wie bisher nach Preis und Anbauzeit.",658,445,739,Ink);return;}  // ↳ Kein fiktiver Nachfragewert im Festpreismodus.
        var key=(F.Day,V.Revision,farm.Id);if(key!=regionalKey){cropValues=V.RegionalChoices(farm.Id);regionalKey=key;}  // ↳ Einmal je Tag, Stand und ausgewähltem Betrieb rechnen.
        T("Heute zur Probe · je Stück und Anbautag nach Saat und Abschlag",658,423,765,17,Ink);  // ↳ Der Wert ist weder ein sicherer Preis noch ein Gewinn.
        if(cropValues.Count==0){T("Zurzeit keine passende Kultur.",658,480,760,18,Fade);return;}  // ↳ Ein Betrieb darf je nach Saison ruhen.
        int y=467;foreach(var c in cropValues){  // ↳ Nur die besten drei Kulturen aus dem eigenen Sortiment.
            ShownCrop??=c;T($"{Product(c.Key)} · {c.Days} Tage",661,y,533,18,Ink);T(Euro.Show(c.Score),1200,y,226,18,Green,false,false,true);  // ↳ Der höchste Tageswert steht oben.
            string paid=c.Sold>0?$"eigene {c.Sold} Stück im Schnitt {Euro.Show(c.Paid/c.Sold)}":"noch kein eigener Vergleich";  // ↳ Die historische Menge bestimmt das Gewicht der einzelnen Partien.
            T($"Nachfrage {c.Demand:0.#%} · heute {Euro.Show(c.Today)} · {paid}",661,y+25,766,15,Fade);y+=75;  // ↳ Den eigenen Stückwert vom heutigen Angebot trennen.
        }  // ↳ Ende des Kandidatenvergleichs.
        Hint("Der heutige Stückpreis zählt doppelt, der eigene Durchschnitt einfach. Ohne Beleg zählt nur heute. Saatkosten und ein Abschlag bei Wiederholung mindern den Wert.",661,704,752,Ink,16,23);  // ↳ Die Regel auch bei fehlender Erfahrung erklären.
    }  // ↳ Ende der unverbindlichen Anbauvorschau.
    void FarmPrices(){  // ↳ Den Preisweg einer Partie je Nachbarbetrieb erläutern.
        if(regionalFarm>=0&&regionalFarm<V.Neighbours.Count){RegionalWindow(V.Neighbours[regionalFarm]);return;}  // ↳ Nur die geöffnete Seite erhält Eingabeflächen.
        T("Preisversuche",658,283,200,22,Ink,false,true);  // ↳ Platz für den getrennten Zugang zu Zahlungen lassen.
        LinkButton(866,260,243,43,"Verkaufsbelege",()=>{regionalFarm=0;compareCrops=false;regionalKey=default;});  // ↳ Immer mit einer bezahlten Abnahme beginnen.
        LinkButton(1120,260,307,43,"Zurück zum Protokoll",()=>showFarmPrices=false);  // ↳ Zugang zu den bisherigen Entscheidungen erhalten.
        int y=324;  // ↳ Drei gleich hohe Karten.
        foreach(var farm in V.Neighbours){  // ↳ Keine Berechnung oder Buchung beim Lesen.
            Box(655,y,774,151,new Color("e4eee7"),11);  // ↳ Betrieb, Preis und Ergebnis zusammenhalten.
            T(Valley.EstateName(farm.Id),673,y+23,435,19,Ink,false,true);  // ↳ Keine Namen aus dem Spielerhof.
            T(farm.Strategy,1110,y+23,292,17,Green,false,true,true);  // ↳ Ausrichtung je Betrieb.
            if(farm.Answer is {} bid){  // ↳ Das zuletzt entschiedene Angebot bleibt bis zur nächsten Partie sichtbar.
                ShownOffer??=bid;  // ↳ Getestete Werte direkt aus der dargestellten Antwort.
                string result=bid.Lost?"verdorben":bid.Sold?bid.Clearance?"Abverkauf":"verkauft":"gelagert";  // ↳ Kein Erlös bei abgelehnter oder verdorbener Ware.
                T($"Tag {bid.Day} · {bid.Units} × {Product(bid.Crop)} · {result} · {bid.Rejected} Ablehnungen",673,y+54,725,17,Ink);  // ↳ Eine Zeile pro Partie.
                T($"Minimum je Stück {Euro.Show(bid.Before)} → {Euro.Show(bid.Ask)} · Gebot gesamt {Euro.Show(bid.Offered)}",673,y+86,730,16,Ink);  // ↳ Preisforderung und echtes Gebot auseinanderhalten.
                string balance=bid.Left>0?$"{bid.Left} auf Lager · nächste Prüfung am aktiven Morgen":$"Nach Saat {Euro.Show(bid.Proceeds-bid.Seeds,true)}";  // ↳ Bei offenem Bestand keine Gewinnzahl vorwegnehmen.
                T($"Saatanteil {Euro.Show(bid.Seeds)} · {balance}",673,y+118,727,16,Fade);  // ↳ Kein erfundener Arbeitslohn oder vollständiger Betriebsgewinn.
            }else{  // ↳ Noch keine Ernte mit eigenem Preisversuch.
                Hint(farm.Plan is {OwnPrice:true} field?$"Anbaukurs {Euro.Show(field.Opening)} · erstes Angebot an Tag {field.Due}.":"Kein eigener Preisversuch. In Bloom World eigene Preisgrenzen für den nächsten Anbau einschalten.",673,y+63,714,Fade,17,25);  // ↳ Bestandspläne ausdrücklich erhalten.
            }  // ↳ Keine Ablehnung aus fehlenden Daten ableiten.
            y+=160;  // ↳ Feste Abstände bei vergrößerter Schrift.
        }  // ↳ Nur der letzte Preisversuch pro Hof bleibt erhalten.
    }  // ↳ Ohne neue Modell- oder Preisabfrage.
    void PulseWindow(){  // ↳ Definiert die Aktion PulseWindow
        ShownOffer=null;  // ↳ Keine alten Nachweise auf anderen Karten.
        ShownFarm=-1;ShownSale=null;ShownCrop=null;  // ↳ Keine Belege einer vorigen Seite als aktuell ausweisen.
        Box(151,248,466,558,Pine,16);  // ↳ Ruft Box auf
        T("Heute gefragt",181,291,385,26,Milk,false,true);  // ↳ Zeichnet den Text „Heute gefragt“
        var economy=V.Policy("economy");  // ↳ Initialisiert economy mit V.Policy("economy")
        bool lively=economy.Mode==Assistance.Autonomous;  // ↳ Initialisiert lively mit economy.Mode==Assistance.Autonomous
        if(V.DemandToday is {} focus){  // ↳ Führt den Zweig aus, wenn V.DemandToday is {} focus
            Icon(focus.Item,207,348,44);  // ↳ Ruft Icon auf
            T(Product(focus.Item),240,338,330,22,Ochre,false,true);  // ↳ Ruft T auf
            T(focus.Cause,240,366,330,16,Sub);  // ↳ Ruft T auf
            Hint("Haushalte bieten am Hofstand heute mehr dafür, höchstens bis zur Grenze des Stands.",181,404,395,Sub,16,22);  // ↳ Ruft Hint auf
        }else Hint(lively?"Heute gibt es keine besondere Nachfrage. Morgen entscheidet das Dorf neu.":  // ↳ Ende von Bedingung V.DemandToday is {} focus
            "Unter Bereiche → Bloom Economy den Modus Täglich automatisch wählen. Dann fragt das Dorf jeden Tag eine Ware besonders nach.",181,340,395,Sub,17,24);  // ↳ Ergänzt die Argumente von Hint
        T("Nachbarhöfe",181,474,190,21,Milk,false,true);  // ↳ Platz für den Wechsel zur Preisansicht lassen.
        var farms=V.Neighbours;  // ↳ Initialisiert farms mit V.Neighbours
        if(farms.Any(f=>f.Book!=null||f.Answer!=null||f.Plan is {OwnPrice:true})||farms.Count>0&&V.Policy("world").PricePlans)  // ↳ Auch Festlieferungen haben einen tatsächlichen Erlös.
            LinkButton(370,453,221,42,"Preisversuche",()=>{showFarmPrices=!showFarmPrices;regionalFarm=-1;regionalKey=default;},dark:true);  // ↳ Bei jedem Einstieg die bisherige Übersicht anbieten.
        else showFarmPrices=false;  // ↳ Bei einem Hof ohne Preispläne keine leere Ansicht.
        if(farms.Count==0||V.Policy("world").Mode!=Assistance.Autonomous&&!V.RivalsOn&&farms.All(f=>f.Plan==null&&f.Deliveries==0))  // ↳ Erklärung statt leerer Karten, solange kein Betrieb wirtschaftet. Mit der Börse wirtschaften sie auch ohne Bloom World (BP-086.02).
            Hint(V.RivalsOn?"Morgen früh säen drei Nachbarhöfe ihre ersten Kulturen und bieten die Ernte am Regionalmarkt an. Mehr im Talboten unter Börse im Tal → Nachbarhöfe.":  // ↳ Gründungstag mit Börse.
                "Unter Bereiche → Bloom World den Modus Täglich automatisch wählen. Dann wählen drei Nachbarbetriebe ihre Kulturen selbst und liefern an den Regionalmarkt.",181,518,395,Sub,17,24);  // ↳ Ohne Börse bleibt Bloom World der Weg.
        else for(int i=0;i<farms.Count;i++){  // ↳ Führt den Alternativzweig aus
            var farm=farms[i];  // ↳ Initialisiert farm mit farms[i]
            int y=516+i*96;  // ↳ Initialisiert y mit 516+i*96
            T(Valley.EstateName(farm.Id),181,y,395,19,Milk,false,true);  // ↳ Ruft T auf
            string state=farm.Answer is {Left:>0} rest?$"{rest.Left} × {Product(rest.Crop)} auf Lager":farm.Rest==V.F.Day?"Die Fläche ruht heute":"Die Fläche ruht";  // ↳ Ernte auf Lager und Brache unterscheiden.
            T(farm.Plan is {} plan?$"{Product(plan.Crop)} · {plan.Units} St. · {(plan.OwnPrice?"Angebot":"Lieferung")} Tag {plan.Due}":state,181,y+27,395,17,Sub);  // ↳ Preisversuch ohne feste Lieferzusage.
            T(farm.Deliveries==0?"Noch keine Lieferung":$"{(farm.Deliveries==1?"1 Lieferung":farm.Deliveries+" Lieferungen")}   ·   {farm.Units} Stück   ·   {Euro.Show(farm.Earned)}",181,y+52,395,16,Mint);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife

        if(showFarmPrices){FarmPrices();return;}  // ↳ Keine unsichtbaren Aktionen unter den Preiskarten.
        T("Zuletzt entschieden",658,283,420,25,Ink,false,true);  // ↳ Zeichnet den Text „Zuletzt entschieden“
        T(dailyNote,1084,285,346,15,Green,false,false,true);  // ↳ Ruft T auf
        var trail=V.Brain.Trail;  // ↳ Initialisiert trail mit V.Brain.Trail
        if(trail.Count==0)Hint("Noch ist nichts entschieden. Das Protokoll nennt zu jeder Entscheidung, ob eine Kernregel, das lokale Modell oder du selbst gewählt hast. Die letzten 24 Einträge bleiben mit dem Hof gespeichert.",658,332,740,Fade,17,24);  // ↳ Ruft Hint auf, falls trail.Count==0
        int row=320;  // ↳ Initialisiert row mit 320
        for(int i=trail.Count-1;i>=Math.Max(0,trail.Count-5);i--){  // ↳ Wiederholt den Schritt, solange i>=Math.Max(0,trail.Count-5)
            var e=trail[i];  // ↳ Initialisiert e mit trail[i]
            Box(655,row,774,41,new Color("e4eee7"),9);  // ↳ Ruft Box auf
            T($"Tag {e.Day}   {e.Minute/60:00}:{e.Minute%60:00}",670,row+21,118,15,Fade);  // ↳ Ruft T auf
            T(DecisionNames.Title(e.Action),794,row+21,172,16,Ink,false,true);  // ↳ Ruft T auf
            Gist(e.Label,972,row+21,300,15,Ink);  // ↳ Lange Angaben enden vor einem „ · “, der volle Text steht am Zeiger (BP-105.05).
            T(DecisionNames.Source(e),1278,row+21,138,15,e.Changed?Rust:Green,false,false,true);  // ↳ Ruft T auf
            row+=47;  // ↳ Ergänzt row um 47
        }  // ↳ Ende von Zählschleife

        T("Gewohnheiten des Hofes",658,590,420,24,Ink,false,true);  // ↳ Zeichnet den Text „Gewohnheiten des Hofes“
        if(!V.Policy("memory").CanRead){  // ↳ Führt den Zweig aus, wenn !V.Policy("memory").CanRead
            Hint("Bloom Memory ist ausgeschaltet. Gemerktes bleibt erhalten und wirkt erst wieder, wenn du den Bereich einschaltest.",658,632,740,Fade,17,24);  // ↳ Ruft Hint auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung !V.Policy("memory").CanRead
        var habits=V.Habits.OrderByDescending(h=>h.Value.Last).ThenBy(h=>h.Key,StringComparer.Ordinal).ToArray();  // ↳ Initialisiert habits mit ein Array aus V.Habits.OrderByDescending(h=>h.Value.Last…
        if(habits.Length==0){  // ↳ Führt den Zweig aus, wenn habits.Length==0
            Hint("Noch nichts gemerkt. Bloom Memory zählt, welche Art von Alternative du bei eigenen Entscheidungen wählst. Ab drei Entscheidungen mit klarer Mehrheit richtet sich der Vorschlag des Kerns danach.",658,632,740,Fade,17,24);  // ↳ Ruft Hint auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung habits.Length==0
        int pages=(habits.Length+2)/3;  // ↳ Initialisiert pages mit (habits.Length+2)/3
        habitPage=Math.Clamp(habitPage,0,pages-1);  // ↳ Setzt habitPage auf den begrenzten Wert aus (habitPage,0,pages-1)
        if(pages>1)PageButton(1230,568,200,40,$"Seite {habitPage+1} von {pages}   ›",()=>{habitPage=(habitPage+1)%pages;forgetHabit="";},size:16,control:"Gewohnheiten blättern");  // ↳ Ruft PageButton auf, falls pages>1
        int line=622;  // ↳ Initialisiert line mit 622
        foreach(var (key,habit) in habits.Skip(habitPage*3).Take(3)){  // ↳ Setzt PulseWindow fort
            Box(655,line,774,50,new Color("e4eee7"),10);  // ↳ Ruft Box auf
            T(DecisionNames.Title(key),670,line+25,176,17,Ink,false,true);  // ↳ Ruft T auf
            T(habit.Preferred is {} kind?$"Gewohnt   ·   {DecisionNames.Kind(key,kind)}   ·   {habit.Picks[kind]} von {habit.Total}":  // ↳ Ruft T auf
                (habit.Total==1?"1 Entscheidung":habit.Total+" Entscheidungen")+"   ·   noch keine klare Gewohnheit",852,line+25,366,16,Ink);  // ↳ Verknüpft die Teilausdrücke mit +
            RiskButton(1230,line+5,190,40,forgetHabit==key?"Wirklich vergessen":"Vergessen",()=>{  // ↳ Ruft RiskButton auf
                if(forgetHabit!=key){forgetHabit=key;return;}  // ↳ Führt den Zweig aus, wenn forgetHabit!=key
                if(App.Act(V.ForgetHabit(key)))forgetHabit="";  // ↳ Setzt forgetHabit auf "", falls App.Act(V.ForgetHabit(key))
            },forgetHabit==key,size:16,control:"Gewohnheit vergessen "+key,advice:"Löscht nur diese Gewohnheit. Aufträge, Verkäufe und Belege bleiben erhalten.");  // ↳ Ende von anonyme Funktion
            line+=58;  // ↳ Ergänzt line um 58
        }  // ↳ Ende von PulseWindow
    }  // ↳ Ende von PulseWindow
}  // ↳ Ende von Hud
