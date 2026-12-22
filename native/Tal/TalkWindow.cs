using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    BloomTicket? talk;  // ↳ Legt talk vom Typ BloomTicket? an
    Task<MindAnswer>? suggestion;  // ↳ Legt suggestion vom Typ Task<MindAnswer>? an
    CancellationTokenSource? stopModel;  // ↳ Legt stopModel vom Typ CancellationTokenSource? an
    string proposal="",reply="",tone="",recommendation="";  // ↳ Legt proposal, reply, tone, recommendation vom Typ string an
    OptionNote? suggestedPrice;  // ↳ Bleibt eine unverbindliche Alternative für das Gegenangebot.
    void PriceSuggestion(BloomTicket ticket,string? local){  // ↳ Nur nach abgeschlossener Anfrage oder ausdrücklichem Rückfall aufrufen.
        if(staleOffer||V.Policy("market") is not {Mode:Assistance.Recommendation,Permission:>=Authority.Propose})return;  // ↳ Ohne Vorschlagsrecht nur die Gebotsauskunft zeigen.
        suggestedPrice=V.Brain.RecommendBid(ticket,local);  // ↳ Dieselben Hofgrenzen gelten für Modell und klassische Auswertung.
        if(suggestedPrice is not {} offer){recommendation="Keine der Preisvarianten passt zu den Hofgrenzen.";return;}  // ↳ Keine erfundene Alternative anbieten.
        string origin=offer.Id==local?"Lokaler Vorschlag":"Höchstes zulässiges Gebot";  // ↳ Ein verworfener Modellvorschlag ist keine Modellempfehlung.
        recommendation=$"{origin} · {Euro.Show(offer.Unit)} je Stück, zusammen {Euro.Show(offer.Total)}. Keine Zusage.";  // ↳ Den Stückpreis und die gesamte Menge getrennt erklären.
    }  // ↳ Eine Empfehlung belegt weder Ware noch Verkaufsspielraum.
    bool staleOffer;  // ↳ Legt staleOffer vom Typ bool an
    IReadOnlyList<PricePart> talkRows=[];  // ↳ Bewahrt nur die geöffnete Rechnung der laufenden Gesprächsrunde.
    internal IReadOnlyList<PricePart> TalkPriceView=>talkRows;  // ↳ Stellt der Bedienprobe die im Fenster verwendeten Centbeträge bereit.
    internal decimal? ProposedDifference=>talkRows.Count>0&&talk?.PriorUnit is decimal old&&talk.Pick is {} bid?bid.Total-old*talk.Ask.Count:null;  // ↳ Gegenüber dem unmittelbar vorigen Gebot für genau dieselbe Menge.
    void ShowTalkPrice(OptionNote bid,int count){  // ↳ Zeigt die ausgewählte Antwort ohne Zusage oder neue Modellanfrage.
        T("So entsteht das Gebot",647,215,460,24,Ink,false,true);  // ↳ Ordnet die Rechnung dem sichtbaren Gebot zu.
        LinkButton(1120,192,245,46,"Zum Gespräch",()=>talkRows=[]);  // ↳ Behält beim Zurückkehren die Runde und den Eingabeentwurf.
        T(count==1?"Alle Beträge gelten für ein Stück.":"Zuerst siehst du den Preis für ein Stück. Am Ende kommen die übrigen Stücke dazu.",647,258,748,16,Fade);  // ↳ Unterscheidet Stückpreis und Liefermenge.
        int y=DrawPriceRows(talkRows,647,294,748,22);  // ↳ Nutzt die gemeinsame Darstellung für Grundpreis, Zuschläge und Mengenanteil.
        T($"Bei Übergabe   ·   {count} × {Euro.Show(bid.Unit)}",653,y+9,518,19,Ink,false,true);  // ↳ Erklärt den gebotenen Stückpreis unabhängig von der noch nicht gesendeten Eingabe.
        T(Euro.Show(bid.Total),1195,y+9,194,19,Green,false,true,true);  // ↳ Übernimmt die Gesamtsumme direkt aus dem geprüften Angebot.
        string comparison=ProposedDifference is decimal change?$"Vorher {Euro.Show(bid.Total-change)} · Unterschied {Cash(change)} · noch keine Zusage":"Du hast noch nichts zugesagt.";  // ↳ Die Differenz ist kein Erlös und keine weitere Preiszeile.
        T(comparison,653,y+47,728,16,Fade);  // ↳ Der Vergleich verändert die Summe der Preiszeilen nicht.
    }  // ↳ Ende der Gesprächsrechnung.
    internal IReadOnlyList<(int Actor,OptionNote Bid)>? OtherOffers {get;private set;}  // ↳ Nur das geöffnete Vergleichsfenster hält die zusätzlichen Erstgebote.
    (int Actor,OptionNote Bid)? challenger;  // ↳ Nur das ausdrücklich ausgewählte Erstgebot.
    string sharedPrice="",pairFailure="";  // ↳ Weder alte Preisentwürfe noch fremde Gebote vorausfüllen.
    internal ComparedBids? BidPair {get;private set;}  // ↳ Unverbindliche Beträge der aktuellen Ansicht.
    void LeavePair(){  // ↳ Abbruch, Hofwechsel und regulärer Abschluss.
        if(talk!=null&&BidPair!=null)V.Brain.CancelComparison(talk,BidPair);  // ↳ Nur den eigenen laufenden Vergleich lösen.
        challenger=null;BidPair=null;sharedPrice=pairFailure="";  // ↳ Keine Eingabe in das nächste Gespräch mitnehmen.
    }  // ↳ Die Ausgangsfrage bleibt unangetastet.
    void CompareCounters(BloomTicket ticket,(int Actor,OptionNote Bid) rival){  // ↳ Gemeinsamen Preiswunsch eingeben und je Haushalt nachrechnen.
        T("Mitbieten lassen",647,215,423,24,Ink,false,true);  // ↳ Eigenständige Ansicht im Gespräch.
        LinkButton(1084,192,290,46,"Vergleich schließen",LeavePair);  // ↳ Ohne Absage zu den Erstgeboten zurück.
        Hint($"Du fragst {S.People[ticket.Ask.Actor].Name} und {S.People[rival.Actor].Name} nach demselben Stückpreis. Jeder rechnet mit eigenem Etat und Verlauf.",647,264,733,Fade,17,24);  // ↳ Keine Weitergabe der Gebote.
        if(BidPair is not {} pair){  // ↳ Vor der Anfrage nur die bisher sichtbaren Beträge zeigen.
            T("Dein Wunschpreis je Stück in Euro",647,374,710,19,Ink,false,true);  // ↳ Klare Einheit.
            SearchField("pair.price",647,405,274,sharedPrice,x=>{sharedPrice=x;pairFailure="";},"z. B. 3,50");  // ↳ Gesondertes Eingabefeld.
            bool valid=Euro.TryUnit(sharedPrice,out var amount);  // ↳ Dieselben Centgrenzen wie im Einzelgespräch.
            Button(944,401,421,48,"Beide fragen",()=>{  // ↳ Noch keine Bindung oder Modellanfrage.
                if(talk!=ticket||challenger!=rival||BidPair!=null||!Euro.TryUnit(sharedPrice,out var now)||now!=amount)return;  // ↳ Keine veraltete Eingabe auswerten.
                BidPair=V.Brain.CompareCounters(ticket,rival.Actor,rival.Bid,amount);  // ↳ Das neue Gebot beider Personen gemeinsam prüfen.
                if(BidPair==null)pairFailure="Kein gemeinsames Angebot. Prüfe die Hofgrenzen oder frage die Haushalte neu.";  // ↳ Kein unzulässiges Gebot weitergeben.
            },blocked:valid?null:"Positiven Stückpreis mit höchstens zwei Nachkommastellen eingeben.");  // ↳ Keine Rundung.
            Hint($"Bisher je Stück   ·   {S.People[ticket.Ask.Actor].Name} {Euro.Show(ticket.Pick!.Unit)}   ·   {S.People[rival.Actor].Name} {Euro.Show(rival.Bid.Unit)}",647,523,735,Ink,18,25);  // ↳ Jeweils der eigene Ausgangspreis.
        }else{  // ↳ Nur unveränderte Ergebnisse zur Wahl stellen.
            T($"Gemeinsamer Wunsch   ·   {Euro.Show(pair.Current.Request.Ask)} je Stück",647,355,730,19,Ink,false,true);  // ↳ Aktive Anfrage kenntlich machen.
            void Row(HouseholdStep step,int y){  // ↳ Dieselbe Warenmenge und Güte aus dem linken Bereich.
                int actor=step.Request.Actor;var price=step.Price;  // ↳ Nur das eigene Gebot dieser Person.
                T(S.People[actor].Name,647,y,255,19,Ink,false,true);  // ↳ Haushalt.
                T(Euro.Show(price.Total),905,y,188,20,Green,false,true,true);  // ↳ Vergleichbarer Gesamtbetrag.
                T($"„Ich biete {Euro.Show(price.Unit)} je Stück.“",647,y+32,450,17,Ink);  // ↳ Direkte Antwort dieses Haushalts aus dem geprüften Angebot.
                T($"Vorher je {Euro.Show(step.Request.Previous)} · {price.Metres:0.#} m · ca. {Math.Ceiling(price.Minutes)} Min.",647,y+61,448,16,Fade);  // ↳ Eigenes Vorangebot und tatsächliche Lieferstrecke.
                Button(1110,y-4,274,54,"Gespräch wählen",()=>{  // ↳ Auswahl allein reserviert keine Ware.
                    if(ticket!=talk||BidPair!=pair)return;  // ↳ Nur aus der sichtbaren Gegenüberstellung.
                    if(V.Brain.ChooseCompared(ticket,pair,actor) is {} next){StartRound(next,true);return;}  // ↳ Exaktes Gebot ohne erneute Modellwahl.
                    pairFailure="Der Vergleich ist abgelaufen. Bitte erneut aus den Geboten wählen.";  // ↳ Keine stille Neuberechnung.
                },control:"Gespräch wählen "+actor,blocked:pairFailure==""?null:pairFailure);  // ↳ Kennung bleibt je Haushalt eindeutig.
            }  // ↳ Vergleich ohne automatische Auswahl.
            Row(pair.Current,417);Row(pair.Rival,545);  // ↳ Ausreichend Abstand auch bei größerer Schrift.
        }  // ↳ Der Wunschpreis ist nach der Frage fest.
        Hint(pairFailure!=""?pairFailure:"Klassische Gebote ohne Modell. Erst die gesonderte Zusage im gewählten Gespräch reserviert die Ware.",647,689,725,pairFailure==""?Fade:Rust,17,24);  // ↳ Klare Grenze zur Lieferung.
    }  // ↳ Keine unbeabsichtigte Zusage.
    void CompareOffers(BloomTicket ticket,IReadOnlyList<(int Actor,OptionNote Bid)> offers){  // ↳ Den laufenden Preis mit echten Erstrunden weiterer Haushalte vergleichen.
        T("Andere Haushalte",647,215,460,24,Ink,false,true);  // ↳ Die linke Spalte bleibt beim ursprünglichen Haushalt.
        LinkButton(1120,192,245,46,"Zum Gespräch",()=>OtherOffers=null);  // ↳ Die ursprüngliche Runde und ihren Preisentwurf behalten.
        T($"Aktuelles Gebot   ·   {Euro.Show(ticket.Pick!.Total)} für {ticket.Ask.Count} Stück",647,267,755,21,Green,false,true);  // ↳ Vergleichbare Summen mit identischer Menge.
        Hint("Gleiche Güte und letzter übermittelter Preiswunsch. Jeder Haushalt beginnt mit seinem eigenen klassischen Erstgebot.",647,308,735,Fade,17,24);  // ↳ Eingabefelder ohne Übermittlung bleiben privat.
        if(offers.Count==0)Hint("Kein weiteres lieferbares Erstgebot innerhalb deiner Hofgrenzen.",647,399,730,Ink,19,25);  // ↳ Keine erfundenen Vergleichswerte.
        int y=394;  // ↳ Platz für bis zu drei weitere Haushalte.
        foreach(var (actor,bid) in offers){  // ↳ Nur die beim Öffnen geprüften Vergleichswerte zeichnen.
            T(S.People[actor].Name,647,y,271,19,Ink,false,true);  // ↳ Dieselbe Person wie im Kundenbuch.
            T(Euro.Show(bid.Total),923,y,197,20,Green,false,true,true);  // ↳ Gesamtbetrag vor dem Wechsel zeigen.
            T($"{Euro.Show(bid.Unit)} je Stück   ·   {bid.Metres:0.#} m   ·   ca. {Math.Ceiling(bid.Minutes)} Min.",647,y+34,481,16,Fade);  // ↳ Tatsächliche Strecke und Zeit des möglichen Verkaufs.
            Button(1144,y-24,245,43,"Gespräch wechseln",()=>{  // ↳ Platz für den gemeinsamen Preiswunsch lassen.
                if(talk!=ticket||OtherOffers!=offers)return;  // ↳ Keine Aktion aus einer verlassenen Ansicht.
                if(V.Brain.SwitchBuyer(ticket,actor,bid) is {} next){StartRound(next);return;}  // ↳ Neu prüfen und mit dem gewählten Haushalt beginnen.
                OtherOffers=null;staleOffer=true;reply="Gebot abgelaufen. Bitte erneut anfragen.";  // ↳ Bei Änderungen weder Ersatzpreis noch Auftrag einsetzen.
            },control:"Haushalt wechseln "+actor,advice:"Neue erste Runde ohne Zusage oder Absage. Dein ungesendeter Entwurf entfällt.");  // ↳ Die Konsequenz vor der Auswahl erklären.
            if(ticket.Ask.Round<2)LinkButton(1144,y+22,245,40,"Mitbieten lassen",()=>{  // ↳ Nur vor der letzten Verhandlungsrunde.
                if(talk==ticket&&OtherOffers==offers&&challenger==null)challenger=(actor,bid);  // ↳ Keine Vorauswahl im nächsten Gespräch.
            },control:"Mitbieten "+actor,advice:"Denselben Wunschpreis für beide Haushalte nennen und die Antworten unverbindlich vergleichen.");  // ↳ Keine Zusage aus der Übersicht.
            y+=97;  // ↳ Die nächste Zeile bleibt auch bei vergrößerter Schrift getrennt.
        }  // ↳ Ende der tatsächlichen Angebote.
        Hint("Ein Wechsel beendet dieses Gespräch ohne Absage oder Verkauf. Ein noch nicht gesendeter Entwurf entfällt.",647,706,733,Fade,17,24);  // ↳ Ausdrückliche Zusage bleibt im regulären Gespräch.
    }  // ↳ Keine fremden Gebote im Modellkontext.
    void BeginTalk(int stall,int actor,decimal unit){  // ↳ Definiert die Aktion BeginTalk
        var t=V.Brain.Prepare(new(NeighbourBid.Key,actor,stall,chosen,grade,App.Amount,unit,App.Staff));  // ↳ Initialisiert t mit V.Brain.Prepare(new(NeighbourBid.Key,actor…
        if(t!=null)StartRound(t);  // ↳ Ruft StartRound mit t auf, falls t!=null
    }  // ↳ Ende von BeginTalk
    void CancelTurn(){  // ↳ Definiert die Aktion CancelTurn
        stopModel?.Cancel();stopModel?.Dispose();stopModel=null;suggestion=null;  // ↳ Setzt CancelTurn fort
        reply="Klassische Auswertung";  // ↳ Setzt reply auf "Klassische Auswertung"
    }  // ↳ Ende von CancelTurn
    void StartRound(BloomTicket t,bool compared=false){  // ↳ Vergleichsergebnis bereits geprüft übernehmen.
        LeavePair();  // ↳ Veraltete Vergleiche auch beim Wechsel der Person entfernen.
        OtherOffers=null;  // ↳ Kein Vergleich aus einer früheren Runde oder einem anderen Hof.
        talkRows=[];  // ↳ Verwirft die Preiszeilen der vorherigen Runde.
        CancelTurn();talk=t;staleOffer=false;tone=recommendation="";  // ↳ Ruft CancelTurn auf
        suggestedPrice=null;  // ↳ Ein neuer Haushalt bekommt keine Empfehlung aus der vorherigen Runde.
        proposal=t.Ask.Ask>0?t.Ask.Ask.ToString("0.00",System.Globalization.CultureInfo.GetCultureInfo("de-DE")):"";  // ↳ Setzt proposal auf je nach t.Ask.Ask>0 entweder t.Ask.Ask… oder ""
        if(compared){reply="Klassisches Gebot aus dem Vergleich";PriceSuggestion(t,null);return;}  // ↳ Den gewählten Betrag nicht durch eine neue Modellantwort ersetzen.
        if(!t.Available||V.Policy("market").Mode<Assistance.Analysis)return;  // ↳ Beendet den Aufruf, falls !t.Available||V.Policy("market")…
        stopModel=new();  // ↳ Setzt stopModel auf eine neue Instanz mit ()
        suggestion=AskForWindow(t,stopModel.Token);  // ↳ Prüft die Gebotsrunde am selben Dienst und mit derselben Lastgrenze wie die Planung
        PollTalk();  // ↳ Ruft PollTalk auf
    }  // ↳ Ende von StartRound
    internal void PollTalk(){  // ↳ Definiert die Aktion PollTalk
        PollBenchmark();  // ↳ Holt die Testantwort im selben Bild wie reguläre Anfragen ab.
        PollCounsel();PollTownName();PollOpinion();PollAmends();PollDaily();PollFriend();  // ↳ Holt auch die Gesprächswahl beim Plaudern ab und verfolgt „Hingehen“.
        if(suggestion is not {IsCompleted:true} job||talk==null&&dayProposal==null)return;  // ↳ Beendet den Aufruf, falls suggestion is not {IsCompleted:true}…
        CancelTurn();  // ↳ Ruft CancelTurn auf
        if(dayProposal!=null){CompletePlan(job,dayProposal);QueueRedraw();return;}  // ↳ Führt den Zweig aus, wenn dayProposal!=null
        if(talk==null)return;  // ↳ Beendet den Aufruf, falls talk==null
        if(job.IsCompletedSuccessfully){  // ↳ Führt den Zweig aus, wenn job.IsCompletedSuccessfully
            var answer=job.Result;  // ↳ Initialisiert answer mit job.Result
            var status=V.Brain.ApplyAnswer(talk,answer);  // ↳ Initialisiert status mit V.Brain.ApplyAnswer(talk,answer)
            staleOffer=!status.Ok;reply=status.Message;  // ↳ Setzt staleOffer auf !status.Ok
            if(status.Ok&&answer.FromModel){  // ↳ Führt den Zweig aus, wenn status.Ok&&answer.FromModel
                tone=answer.Tone;  // ↳ Setzt tone auf answer.Tone
                if(talk.Selected!=answer.Choice&&talk.State.Options.FirstOrDefault(o=>o.Id==answer.Choice) is {} hint)  // ↳ Setzt recommendation auf $"Modellvorschlag {Euro.Show(hint.Unit)}…, falls talk.Selected!=answer.Choice&&talk.State…
                    recommendation=$"Modellvorschlag {Euro.Show(hint.Unit)} je Stück. Angezeigt ist das klassische Gebot.";  // ↳ Setzt recommendation auf $"Modellvorschlag {Euro.Show(hint.Unit)}…
            }  // ↳ Ende von Bedingung status.Ok&&answer.FromModel
            PriceSuggestion(talk,answer.FromModel?answer.Choice:null);  // ↳ Eine Antwort darf nur einen weiterhin zulässigen Preis vorschlagen.
        }else{reply="Lokaler Dienst nicht verfügbar · klassische Auswertung";PriceSuggestion(talk,null);}  // ↳ Beim Ausfall bleibt der geprüfte klassische Vergleich erhalten.
        QueueRedraw();  // ↳ Ruft QueueRedraw auf
    }  // ↳ Ende von PollTalk
    void CloseMind(){  // ↳ Schließt die offene Beratung.
        LeavePair();  // ↳ Abbruch und Laden ohne Fortsetzung einer alten Auswahl.
        OtherOffers=null;  // ↳ Kein Vergleich aus einer früheren Runde oder einem anderen Hof.
        talkRows=[];  // ↳ Entfernt die Preisansicht auch bei einem Wechsel des Hofs.
        StopBenchmark();  // ↳ Schließt auch die laufende Geräteprüfung.
        EndCounsel();LeaveNames();ForgetOpinion();ForgetAmends();ClearPlanner();talk=null;mindOpen=false;forgetPrompt=false;amendsText=forgetHabit="";  // ↳ Ruft ForgetOpinion auf
    }  // ↳ Ende von CloseMind
    internal bool BackFromMind(){  // ↳ Definiert BackFromMind mit Rückgabetyp bool
        if(talk==null&&!mindOpen)return false;  // ↳ Liefert false, falls talk==null&&!mindOpen
        CloseMind();ClearCursor();QueueRedraw();return true;  // ↳ Ruft CloseMind auf
    }  // ↳ Ende von BackFromMind
    void TalkWindow(){  // ↳ Definiert die Aktion TalkWindow
        var ticket=talk!;var a=ticket.Ask;var q=ticket.State;  // ↳ Initialisiert ticket mit talk!
        var person=S.People[a.Actor];var policy=V.Policy("market");  // ↳ Initialisiert person mit S.People[a.Actor]
        Modal(125,66,1350,755,$"Hofstand   /   {Product(a.Item)}   /   {a.Count} Stück   /   Runde {a.Round+1} von 3","Im Gespräch mit "+person.Name);  // ↳ Ruft Modal auf
        LinkButton(1084,99,276,48,"Zurück zu den Geboten",()=>BackFromMind(),advice:"Ohne Buchung oder Absage zum Vergleich zurückkehren.");  // ↳ Ruft LinkButton auf
        Box(155,197,447,585,Pine,18);  // ↳ Ruft Box auf
        Icon(a.Item,223,264,85);  // ↳ Ruft Icon auf
        T(Product(a.Item),286,244,290,26,Milk,false,true);  // ↳ Ruft T auf
        T($"{a.Count} Stück   ·   Güte {Valley.Content.Quality[a.Grade]}",286,282,286,18,Sub);  // ↳ Ruft T auf
        T(Valley.Occupation(a.Actor),184,354,388,23,Milk,false,true);  // ↳ Ruft T auf
        Hint(q.Condition,184,395,373,Sub,18,27);  // ↳ Ruft Hint auf
        var prior=V.Experience(a.Actor);  // ↳ Initialisiert prior mit V.Experience(a.Actor)
        T("Aus bisherigen Gesprächen",184,504,380,20,Milk,false,true);  // ↳ Zeichnet den Text „Aus bisherigen Gesprächen“
        Hint(prior==null?"Kein Verlauf verfügbar.":$"{prior.Sales} Übergaben · {prior.Refusals} Absagen · {prior.Interrupted} abgebrochene Wege. Bezahlt wurden {Euro.Show(prior.Paid)}.",184,545,374,Sub,18,26);  // ↳ Ruft Hint auf
        T("Deine Preisvorstellung",184,656,390,18,Sub);  // ↳ Platz für einen freiwilligen Vergleich lassen.
        T(a.Ask>0?Euro.Show(a.Ask)+" je Stück":"Offen für ein Gebot",184,696,390,23,Milk,false,true);  // ↳ Weiterhin nur den bereits übermittelten Preis zeigen.
        if(!ticket.Available||ticket.Pick is not {} bid){  // ↳ Führt den Zweig aus, wenn !ticket.Available||ticket.Pick is not {}…
            T("Heute kein Gebot",651,252,741,28,Rust,false,true);  // ↳ Zeichnet den Text „Heute kein Gebot“
            Hint(q.Block+" "+q.Next,651,316,717,Ink,21,31);  // ↳ Ruft Hint auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung !ticket.Available||ticket.Pick…
        if(talkRows.Count>0){ShowTalkPrice(bid,a.Count);return;}  // ↳ Während der Erklärung bleiben Eingabe und Versand ausgeblendet.
        if(challenger is {} other){CompareCounters(ticket,other);return;}  // ↳ Die alte Gesprächssteuerung bis zur Wahl ausblenden.
        if(OtherOffers is {} offers){CompareOffers(ticket,offers);return;}  // ↳ Preisvergleich statt Eingabe und Verkaufsbestätigung.
        if(suggestion==null&&!staleOffer)Button(184,716,383,48,"Andere Gebote",()=>{  // ↳ Die zusätzlichen Wege ausschließlich auf Wunsch berechnen.
            if(ticket!=talk||suggestion!=null)return;  // ↳ Eine noch laufende Beratung nicht unterbrechen.
            OtherOffers=V.Brain.OtherBids(ticket);  // ↳ Nur den zuletzt übermittelten Wunschpreis vergleichen.
            if(OtherOffers==null){staleOffer=true;reply="Gebot abgelaufen. Bitte erneut anfragen.";}  // ↳ Eine veraltete Runde bleibt gesperrt.
        },dark:true,advice:"Weitere Haushalte, Gesamtbeträge und Lieferwege für dieselbe Menge vergleichen.");  // ↳ Zugang auch im Empfehlungsmodus.
        bool waiting=suggestion!=null;  // ↳ Initialisiert waiting mit suggestion!=null
        string pre=tone=="warm"?"Danke für das Angebot! ":tone=="careful"?"Ich muss gut rechnen. ":"";  // ↳ Initialisiert pre mit je nach tone=="warm" entweder "Danke für das… oder tone=="careful"?"…
        T(waiting?"Der lokale Dienst prüft die Optionen …":reply,647,215,733,17,staleOffer?Rust:Green);  // ↳ Ruft T auf
        Hint($"„{pre}{q.Reason} Ich biete {Euro.Show(bid.Unit)} je Stück.“",647,263,746,Ink,22,30);  // ↳ Ruft Hint auf
        T(Euro.Show(bid.Total)+" bei Übergabe",647,361,458,31,Green,false,true);  // ↳ Lässt Platz für die Erklärung rechts vom Gesamtpreis.
        if(!waiting&&!staleOffer)LinkButton(1115,337,250,46,"Preis erklären",()=>{  // ↳ Öffnet nur ein bereits vorliegendes Gebot.
            talkRows=V.Brain.CounterParts(ticket);  // ↳ Prüft die ausgewählte Runde unmittelbar vor dem Öffnen.
            if(talkRows.Count==0){staleOffer=true;reply="Gebot abgelaufen. Bitte erneut anfragen.";}  // ↳ Verhindert die Übernahme eines überholten Preises.
        });  // ↳ Ende des unverbindlichen Einblicks.
        T($"{(a.Helper?"Mira":S.Name)}   ·   {bid.Metres:0.#} m   ·   ca. {Math.Ceiling(bid.Minutes)} Min.   ·   {a.Count} Stück reserviert ab Zusage",647,411,740,18,Ink);  // ↳ Ruft T auf
        Hint(recommendation!=""?recommendation:"Die Kasse ändert sich erst am Ziel. Bei Abbruch bleibt die Ware am Hof und die Lieferung gilt als ausgefallen.",647,458,726,Fade,17,24);  // ↳ Ruft Hint auf
        if(waiting){  // ↳ Führt den Zweig aus, wenn waiting
            Button(647,573,344,52,"Klassisch fortfahren",()=>{CancelTurn();PriceSuggestion(ticket,null);},true);  // ↳ Auch nach Abbruch bleibt die Empfehlung ohne Modell nutzbar.
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung waiting
        var limit=V.Brain.MarketBlock(ticket,bid);  // ↳ Eine nicht freigegebene Preisvariante bleibt zur Erklärung sichtbar.
        bool advice=policy.Mode==Assistance.Recommendation&&policy.Permission>=Authority.Propose;  // ↳ Einschließlich selbst gewählter klassischer Auskunft.
        string? block=staleOffer?"Erneut aus den Geboten wählen.":advice?(suggestedPrice==null?limit:"Empfehlung ohne Verkauf. Für eine Zusage den Modus wechseln."):!policy.CanOrder?"Nur Auskunft. Prüfe Modus und Rechte im Spielmenü.":  // ↳ Auch die Empfehlung ist keine Vertragsentscheidung.
            !V.Policy("logistics").CanOrder?"Im Spielmenü unter Bloom Logistics Aufträge zulassen.":limit;  // ↳ Eine Bestätigung erfordert sowohl Transportfreigabe als auch passenden Preis.
        if(advice&&block==null)block="Empfehlung ohne Verkauf. Keine Zusage möglich.";  // ↳ Auch bei fehlender auswertbarer Preisvariante gesperrt bleiben.
        bool floor=policy.Mode==Assistance.Autonomous;  // ↳ Initialisiert floor mit policy.Mode==Assistance.Autonomous
        bool valid=Euro.TryUnit(proposal,out var unit);  // ↳ Initialisiert valid mit Euro.TryUnit(proposal,out var unit)
        if(a.Round<2||floor){  // ↳ Führt den Zweig aus, wenn a.Round<2||floor
            T(floor?"Stückpreis für Gegenangebot oder Mindestpreis für einmalige Freigabe":"Dein Gegenangebot in Euro je Stück",647,537,746,17,Ink,false,true);  // ↳ Ruft T auf
            SearchField("talk.price",647,564,274,proposal,x=>proposal=x,"z. B. 3,50");  // ↳ Ruft SearchField auf
            if(a.Round<2)Button(944,560,421,48,"Gegenangebot",()=>{  // ↳ Bietet „Gegenangebot“ als Aktion an, falls a.Round<2
                if(V.Brain.Counter(ticket,unit) is {} next)StartRound(next);  // ↳ Ruft StartRound mit next auf, falls V.Brain.Counter(ticket,unit) is {} next
                else{staleOffer=true;reply="Gebot abgelaufen. Bitte erneut anfragen.";}  // ↳ Führt den Alternativzweig aus
            },blocked:!valid?"Positiven Preis mit maximal zwei Nachkommastellen eingeben.":staleOffer?reply:null);  // ↳ Ende von anonyme Funktion
        }  // ↳ Ende von Bedingung a.Round<2||floor
        Hint(block??(proposal!=""&&!valid?"Bitte einen positiven Betrag mit höchstens zwei Nachkommastellen eingeben.":q.Next),647,652,744,block!=null||proposal!=""&&!valid?Rust:Green,17,23);  // ↳ Ruft Hint auf
        void Agree(bool minimum){  // ↳ Definiert die lokale Funktion Agree
            if(talk!=ticket||ticket.Pick!=bid||!V.Brain.Validate(ticket,ticket.Selected,true).Ok||  // ↳ Auch ein Mitgebot muss jetzt noch gelten.
                V.PersonalOffer(a.Site,a.Item,a.Grade,a.Count,a.Helper,bid.Unit,a.Actor) is not {} order||order.Price!=bid.Total){  // ↳ Den wirklichen Käufer und seine Ladung prüfen.
                staleOffer=true;reply="Gebot abgelaufen. Bitte erneut anfragen.";return;  // ↳ Kein alter Verkauf nach einem Hofwechsel.
            }  // ↳ Erst jetzt kann der zusätzliche Abholbedarf geprüft werden.
            OfferAfterCheck(order,()=>{  // ↳ Vor einer drohenden Vertragslücke die ausdrückliche Zustimmung einholen.
                if(talk!=ticket||ticket.Pick!=bid||minimum&&(!Euro.TryUnit(proposal,out var latest)||latest!=unit))return;  // ↳ Keinen ersetzten Preis oder Entwurf zusagen.
                if(App.Act(minimum?V.Brain.Approve(ticket,unit):V.Brain.Commit(ticket,ticket.Selected))){  // ↳ Die bisherige Freigabe kontrolliert erneut Rechte, Wert und Ausführung.
                    App.Open("");View.Track(a.Helper?V.Helper:V.Player);  // ↳ Erst nach Erfolg die bestätigte Fahrt zeigen.
                }  // ↳ Bei Ablehnung im Gespräch bleiben.
            });  // ↳ Keine Reservierung durch das Öffnen der Warnung.
        }  // ↳ Ende von Agree
        if(advice&&suggestedPrice is {} suggested&&!staleOffer&&a.Round<2){  // ↳ Nur ein weiteres Gegenangebot kann den vorgeschlagenen Preis aufnehmen.
            Button(647,711,375,53,"Preis einsetzen",()=>{  // ↳ Lediglich das Eingabefeld ausfüllen.
                if(talk==ticket&&V.Brain.RecommendBid(ticket,suggested.Id)==suggested)proposal=Measures.Entry(suggested.Unit,Unit.Euro);  // ↳ Vor dem Einsetzen die geänderte Lage erneut prüfen.
                else{staleOffer=true;reply="Gebot abgelaufen. Bitte erneut anfragen.";}  // ↳ Keine veraltete Wahl in das Feld schreiben.
            },advice:"Den vorgeschlagenen Stückpreis in das Eingabefeld übernehmen. Erst Gegenangebot fragt den Haushalt erneut.");  // ↳ Der Spieler entscheidet über eine weitere Runde.
        }  // ↳ Keine Buchung und keine Erinnerung an ein unverbindliches Angebot.
        if(advice)return;  // ↳ Weder Absagen noch Zusagen sind Handlungen der Empfehlung.
        CancelButton(647,711,219,53,"Absagen",()=>{if(App.Act(V.Brain.Decline(ticket)))BackFromMind();},  // ↳ Ruft CancelButton auf
            blocked:!policy.CanOrder||staleOffer?block:null,advice:"Ohne Verkauf schließen. Die Absage zählt im Gesprächsverlauf.");  // ↳ Übergibt !policy.CanOrder||staleOffer?block:null
        if(floor)Button(880,711,220,53,"Ab Preis freigeben",()=>Agree(true),blocked:block??(!valid||unit>bid.Unit?"Mindestpreis fehlt oder liegt über dem Gebot.":null),  // ↳ Bietet „Ab Preis freigeben“ als Aktion an, falls floor
            advice:"Nur dieses Gebot freigeben, wenn es deinen Mindestpreis erreicht.");  // ↳ Übergibt "Nur dieses Gebot freigeben, wenn es…
        ConfirmButton(floor?1115:880,711,floor?250:485,53,"Lieferung zusagen",()=>Agree(false),blocked:block,primary:true,  // ↳ Ruft ConfirmButton auf
            advice:"Dieses Gebot annehmen. Wunschpreis im Eingabefeld gilt nur für ein Gegenangebot oder die Preisgrenze.");  // ↳ Übergibt "Dieses Gebot annehmen. Wunschpreis im…
    }  // ↳ Ende von TalkWindow
}  // ↳ Ende von Hud
