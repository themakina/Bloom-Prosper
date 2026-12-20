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
    void FarmPrices(){  // ↳ Den Preisweg einer Partie je Nachbarbetrieb erläutern.
        T("Preisversuche",658,283,435,24,Ink,false,true);  // ↳ Nur regionale Abnahme ohne Handverkauf.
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
        if(farms.Any(f=>f.Answer!=null||f.Plan is {OwnPrice:true})||farms.Count>0&&V.Policy("world").PricePlans)  // ↳ Nur bei aktivierter Preiswahl oder einer bereits geplanten Partie.
            LinkButton(370,453,221,42,"Preisversuche",()=>showFarmPrices=!showFarmPrices,dark:true);  // ↳ Vorhandenes Protokoll bleibt erreichbar.
        else showFarmPrices=false;  // ↳ Bei einem Hof ohne Preispläne keine leere Ansicht.
        if(farms.Count==0||V.Policy("world").Mode!=Assistance.Autonomous&&farms.All(f=>f.Plan==null&&f.Deliveries==0))  // ↳ Ruft Hint auf, falls farms.Count==0||V.Policy("world").Mode!…
            Hint("Unter Bereiche → Bloom World den Modus Täglich automatisch wählen. Dann wählen drei Nachbarbetriebe ihre Kulturen selbst und liefern an den Regionalmarkt.",181,518,395,Sub,17,24);  // ↳ Ruft Hint auf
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
            T(e.Label,972,row+21,300,15,Ink);  // ↳ Ruft T auf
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
