using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // An optional second opinion. Only the UI thread reads the world and presents the selection.
    BloomTicket? opinion;  // ↳ Legt opinion vom Typ BloomTicket? an
    Task<MindAnswer>? opinionJob;  // ↳ Legt opinionJob vom Typ Task<MindAnswer>? an
    CancellationTokenSource? opinionStop;  // ↳ Legt opinionStop vom Typ CancellationTokenSource? an
    Action<OptionNote>? showOpinion;  // ↳ Legt showOpinion vom Typ Action<OptionNote>? an
    string opinionText="";  // ↳ Initialisiert opinionText mit ""
    long opinionStarted,opinionDeadline;  // ↳ Trennt den tatsächlichen Start von der gewählten Abholfrist
    ModelTiming? opinionTiming;  // ↳ Nur die offene Gartenfrage hält ihre Versandmessung.
    readonly Dictionary<string,string> missedGardenLimits=[];  // ↳ Merkt je Gartenhilfe nur die betroffene Bezeichnung im laufenden Hof.
    internal void ResetGardenLimits()=>missedGardenLimits.Clear();  // ↳ Kein Eintrag gehört zum Spielstand oder zu einem anderen Geräteprofil.
    string LateGardenActions=>missedGardenLimits.Count==0||!Device.Enabled?"":  // ↳ Zeigt nur die im aktuellen Hof betroffenen Gartenhilfen.
        "Im Spiel zu spät · "+string.Join(", ",missedGardenLimits.Values);  // ↳ Ein Name pro Hilfe genügt auch bei mehrfacher Überschreitung.
    string GardenNext=>benchmark is {Done:true,AllTimely:false}?"Testergebnis beachten oder selbst wählen.":  // ↳ Bei unvollständigen oder fehlerhaften Proben dem konkreten Befund Vorrang geben.
        Device.LongerGardenAdvice?"Last senken oder selbst wählen.":  // ↳ Bei der längsten Wartezeit bleibt die Handwahl frei.
        Device.Seconds<3?"Dienstlimit prüfen oder selbst wählen.":"3 s testen oder selbst wählen.";  // ↳ Die längere Frist nur bei passendem Dienstlimit anbieten.
    internal string GardenDelay=>LateGardenActions is {Length:>0} names?names+". "+GardenNext:"";  // ↳ F1 verbindet die beiden Zeilen der Leistungsseite.
    void RememberGardenLimit(BloomTicket ticket,bool missed,bool used){  // ↳ Ein Prüfauftrag oder ein Treffer im Antwortspeicher belegt keine frische Antwort.
        if(!missed&&!used)return;  // ↳ Sperre, Abbruch und ungültige Antwort verändern keinen früheren Befund.
        string module=ticket.Spec.Module;  // ↳ Für jede der drei direkten Hilfen ist genau ein eigener Bereich zuständig.
        string label=ticket.Spec.Id switch{"botany.bed"=>"Pflanzenrat","creative.seat"=>"Sitzplatz","priority.morning"=>"Morgenrunde",_=>""};  // ↳ Bezieht keine weiteren Modellaufträge ein.
        if(label=="")return;  // ↳ Neue Fachaufgaben benötigen einen eigenen Nachweis.
        var rights=V.Policy(module);  // ↳ Prüft bei der Abholung erneut die aktuelle Fachfreigabe.
        if(used||!Device.Enabled||rights.Mode<Assistance.Analysis||rights.Permission<Authority.Propose)missedGardenLimits.Remove(module);  // ↳ Ein frischer gültiger Vorschlag entlastet allein diese Hilfe.
        else missedGardenLimits[module]=label;  // ↳ Ein weiteres Fristversäumnis erzeugt keinen zweiten Eintrag.
    }  // ↳ Ende der örtlichen Zuordnung.
    string ManualNotice{  // ↳ Definiert die Eigenschaft ManualNotice vom Typ string
        get{  // ↳ Ergänzt die Deklaration von ManualNotice
            int separator=opinionText.IndexOf('·');  // ↳ Initialisiert separator mit opinionText.IndexOf('·')
            string reason=separator>0?opinionText[..separator].Trim():opinionText;  // ↳ Initialisiert reason mit je nach separator>0 entweder opinionText[.… oder opinionText
            if(reason.Length>29)reason="Keine gültige Empfehlung";  // ↳ Setzt reason auf "Keine gültige Empfehlung", falls reason.Length>29
            return reason+" · freie Wahl";  // ↳ Liefert reason+" · freie Wahl"
        }  // ↳ Ende von get
    }  // ↳ Ende von ManualNotice

    void ForgetOpinion(bool collected=false){  // ↳ Trennt einen manuellen Abbruch vom regulären Abholen einer Antwort
        opinionStop?.Cancel();opinionStop?.Dispose();opinionStop=null;  // ↳ Schließt vor der Messung einen nachträglichen Versand aus
        if(App.Testing&&!collected&&opinion is {} pending&&opinionJob is {} job)  // ↳ Ein bereits beendeter Vorgang wird beim Schließen nicht erneut erfasst
            FinishGarden(pending,job,ReplyKind.Cancelled,System.Environment.TickCount64);  // ↳ Erfasst Themenwechsel, Schließen und Laden als bewusste Rücknahme
        if(!collected)opinionTiming=null;  // ↳ Bei eigener Auswahl oder Fensterwechsel bleibt keine offene Zeitmessung zurück.
        opinion=null;opinionJob=null;showOpinion=null;opinionText="";  // ↳ Setzt opinion auf null
    }  // ↳ Ende von ForgetOpinion
    void RequestOpinion(Intention ask,Action<OptionNote> present){  // ↳ Definiert die Aktion RequestOpinion
        ForgetOpinion();  // ↳ Ruft ForgetOpinion auf
        if(V.Brain.Prepare(ask) is not {Available:true} ticket){  // ↳ Führt den Zweig aus, wenn V.Brain.Prepare(ask) is not…
            opinionText="Klassische Auswahl · keine Modellfreigabe";return;  // ↳ Setzt opinionText auf "Klassische Auswahl · keine…
        }  // ↳ Ende von Bedingung V.Brain.Prepare(ask) is not…
        opinion=ticket;opinionStop=new();showOpinion=present;  // ↳ Setzt opinion auf ticket
        opinionStarted=System.Environment.TickCount64;  // ↳ Erfasst den Start vor Lastprüfung, Warteschlange und Dienstaufruf
        opinionDeadline=opinionStarted+DeviceBenchmark.GardenLimit(Device);  // ↳ Bindet nur die drei ausdrücklich angefragten Gartenhilfen an die gespeicherte Wahl
        opinionText="Lokale Anfrage läuft · du kannst sofort selbst wählen.";  // ↳ Setzt opinionText auf "Lokale Anfrage läuft · du kannst sofort…
        opinionTiming=new();  // ↳ Auch im Spiel unterscheidet der Versandzeitpunkt einen Dienstaufruf von einer bloß wartenden Anfrage.
        opinionJob=AskForWindow(ticket,opinionStop.Token,opinionTiming);  // ↳ Erfasst den Versand für den Fristvermerk und in der Probe zusätzlich die Zeitwerte.
        PollOpinion();  // ↳ Ruft PollOpinion auf
    }  // ↳ Ende von RequestOpinion
    void PollOpinion(){  // ↳ Definiert die Aktion PollOpinion
        if(opinionJob is not {} job||opinion is not {} ticket)return;  // ↳ Beendet den Aufruf, falls opinionJob is not {} job||opinion is not…
        long now=System.Environment.TickCount64;  // ↳ Nutzt denselben Abholzeitpunkt für Frist und Spielprobe
        bool late=now>=opinionDeadline;  // ↳ Verwirft auch exakt auf der Frist abgeholte Antworten
        if(!late&&!job.IsCompleted)return;  // ↳ Beendet den Aufruf, falls !late&&!job.IsCompleted
        var show=showOpinion;  // ↳ Bewahrt die Darstellung bis zur Prüfung der Wahl
        string pick="";  // ↳ Nur eine vom Kern bestätigte Antwort darf eine Kennung liefern
        bool sent=opinionTiming?.Read().Sent==true;  // ↳ Vor dem Abbruch prüfen, ob die Gartenhilfe den lokalen Anbieter bereits aufgerufen hat.
        bool missed=sent&&late&&Device.Seconds*1000>opinionDeadline-opinionStarted&&  // ↳ Ein früheres oder gleichzeitiges Dienstlimit belegt keinen Engpass der Gartenfrist.
            (!job.IsCompleted||job.IsCompletedSuccessfully&&job.Result.Kind==ReplyKind.Local);  // ↳ Keine abgelehnte Auswahl oder bereits gemeldete Dienststörung als Fristproblem deuten.
        ForgetOpinion(collected:true);  // ↳ Trennt die Verbindung ohne einen zusätzlichen Widerruf in der Messung
        opinionText=late?"Zeitlimit erreicht · wähle selbst.":  // ↳ Setzt opinionText auf je nach late entweder "Zeitlimit… oder !job.IsCompletedS…
            !job.IsCompletedSuccessfully?"Anfrage abgebrochen · wähle selbst.":  // ↳ Vervollständigt die Zuweisung an opinionText
            job.Result.FromModel?"Die Auswahl hat sich geändert · prüfe die aktuellen Möglichkeiten.":job.Result.Status;  // ↳ Vervollständigt die Zuweisung an opinionText
        if(!late&&job.IsCompletedSuccessfully&&job.Result is {FromModel:true} answer&&  // ↳ Führt den Zweig aus, wenn !late&&job.IsCompletedSuccessfully&&job…
           V.Brain.ApplyAnswer(ticket,answer).Ok&&ticket.State.Options.FirstOrDefault(x=>x.Id==answer.Choice) is {} choice){  // ↳ Ruft V.Brain.ApplyAnswer auf
            opinionText="Lokale Empfehlung · "+choice.Label;  // ↳ Setzt opinionText auf "Lokale Empfehlung · "+choice.Label
            show?.Invoke(choice);pick=choice.Id;  // ↳ Merkt die übernommene Kennung unabhängig von der Beschriftung des Fensters
        }  // ↳ Ende von Bedingung !late&&job.IsCompletedSuccessful…
        RememberGardenLimit(ticket,missed,sent&&pick!=""&&job.Result.Kind==ReplyKind.Local);  // ↳ Nur eine geprüfte und übernommene frische Auswahl hebt den jeweiligen Hinweis auf.
        if(!App.Testing)opinionTiming=null;  // ↳ Nach der Abholung verbleibt im Spiel allein die Bezeichnung der betroffenen Hilfe.
        if(App.Testing){  // ↳ Erfasst das Ergebnis erst nach Prüfung und Anzeige im jeweiligen Fenster
            var kind=late?ReplyKind.TimedOut:!job.IsCompletedSuccessfully?ReplyKind.Error:job.Result.Kind;  // ↳ Späte Antworten dürfen nicht als übernommen zählen
            if(pick==""&&kind is ReplyKind.Local or ReplyKind.Cached)kind=ReplyKind.Stale;  // ↳ Die Lage hat sich vor der Übernahme geändert
            FinishGarden(ticket,job,kind,now,pick);  // ↳ Zählt die Abholung einmal unabhängig vom anschließenden Schließen
        }  // ↳ Ende der Messung ohne Einfluss auf den Hof
        if(!late&&sent&&job.IsCompletedSuccessfully&&job.Result.Kind==ReplyKind.Error&&  // ↳ Eine unzulässige Antwort, fehlende Rechenreserve oder Zeitnot belegt keinen Dienstfehler.
           ticket.Spec.Id=="botany.bed"&&ticket.Ask.Site==bedTarget&&PlantActive)  // ↳ Nur die laufende Frage am selben Beet kann dessen bestätigten Zugang aufheben.
            EndCounsel("Modellanfrage fehlgeschlagen.");  // ↳ Nach einmaliger Abholung sofort zum Standort mit Pflege und erneuter Prüfung zurückkehren.
        QueueRedraw();  // ↳ Ruft QueueRedraw auf
    }  // ↳ Ende von PollOpinion

    BedAdvice? bedDraft;  // ↳ Legt bedDraft vom Typ BedAdvice? an
    string careFocus="",plantQuestion="";  // ↳ Legt careFocus, plantQuestion vom Typ string an
    BedTopic topic;  // ↳ Legt topic vom Typ BedTopic an
    // Sperrgründe am Beet. Gießen bestätigen und Lokalen Rat fragen nennen dieselben Worte (BP-136.01).
    const string DoseInvalid="Bitte eine gültige Menge mit bis zu zwei Dezimalstellen eingeben.";  // ↳ Die Eingabe ist keine Menge.
    internal const string DoseAgain=" Ändere die Frage oder stelle die Menge selbst ein.";  // ↳ Folgt auf den Fehler einer Menge im Fragetext, die Probe vergleicht damit.
    const string OtherCropBlock="Wähle die passende Pflanze oder klicke oben auf „Wasser“ für dieses Beet.";  // ↳ Die Frage nennt eine andere Kultur.
    const string QuestionUnknown="Frag nach hängenden Blättern, Wasser, letzter Pflege, Licht oder Ernte.";  // ↳ Die Frage hat kein erkanntes Thema.
    string quantityError="";  // ↳ Initialisiert quantityError mit ""
    bool quantityInQuestion;  // ↳ Legt quantityInQuestion vom Typ bool an
    void AskPlant(string text){  // ↳ Liest ausschließlich Eingaben der aktiven Beratung.
        if(!PlantActive)return;  // ↳ Ein spätes Feldsignal darf keine bereits geschlossene Beratung ändern.
        ForgetOpinion();careFocus="";  // ↳ Ruft ForgetOpinion auf
        plantQuestion=text;  // ↳ Setzt plantQuestion auf text
        var query=bedDraft?.ReadQuestion(text);  // ↳ Initialisiert query mit bedDraft?.ReadQuestion(text)
        topic=query?.Topic??BedTopic.Unknown;  // ↳ Setzt topic auf query?.Topic oder ersatzweise BedTopic.Unknown
        quantityError=query?.Problem??"";  // ↳ Setzt quantityError auf query?.Problem oder ersatzweise ""
        quantityInQuestion=query?.Litres!=null;  // ↳ Setzt quantityInQuestion auf query?.Litres!=null
        if(query?.Litres is {} litres&&bedDraft is {} current){  // ↳ Führt den Zweig aus, wenn query?.Litres is {} litres&&bedDraft is…
            invalidMeasures.Remove("bed.dose");  // ↳ Entfernt "bed.dose" aus invalidMeasures
            bedDraft=V.ConsultBed(current.Id,litres);  // ↳ Setzt bedDraft auf V.ConsultBed(current.Id,litres)
        }  // ↳ Ende von Bedingung query?.Litres is {}…
    }  // ↳ Ende von AskPlant
    // Kurzangaben am Auslöser „Gießen bestätigen“. Alle Zahlen stammen aus der
    // Vorschau des Beets: Bedarf, Vorrat in Kanne und Brunnen, Fehlmenge und Teilgabe.
    BedAdvice? pourFor;  // ↳ Legt pourFor vom Typ BedAdvice? an
    string? pourBlock;  // ↳ Legt pourBlock vom Typ string? an
    (decimal can,decimal well,int morning,int bought,decimal cash) pourStock;  // ↳ Legt pourStock vom Typ (decimal can,decimal well,int morning,int… an
    ActionBrief pourBrief;  // ↳ Legt pourBrief vom Typ ActionBrief an
    ActionBrief PourBrief(BedAdvice a,string? blocked){  // ↳ Definiert PourBrief mit Rückgabetyp ActionBrief
        var w=S.Water;  // ↳ Initialisiert w mit S.Water
        // In einer Trockenperiode füllt sich der Brunnen am Morgen nur bis zu seiner Ergiebigkeit.
        var spell=S.Dry is {Rule:>0,Yield:<100} dry?dry:null;  // ↳ Initialisiert spell mit je nach S.Dry is {Rule:>0… entweder dry oder null
        var now=(w.Can,w.Well,spell?.Well??-1,spell?.Bought??0,F.Money);  // ↳ Initialisiert now mit (w.Can,w.Well,spell?.Well??-1,spell?…
        if(ReferenceEquals(pourFor,a)&&pourBlock==blocked&&pourStock==now)return pourBrief;  // ↳ Liefert pourBrief, falls ReferenceEquals(pourFor,a)&&pourBlock=…
        pourFor=a;pourBlock=blocked;pourStock=now;  // ↳ Setzt pourFor auf a
        string L(decimal litres)=>Measures.Entry(litres,Unit.Litre)+" "+Measures.Symbol(Unit.Litre);  // ↳ Definiert die lokale Funktion L
        decimal stock=w.Can+w.Well,lack=Math.Max(0,a.Missing-stock);  // ↳ Legt stock, lack vom Typ decimal an
        var p=a.Water;  // ↳ Initialisiert p mit a.Water
        bool pour=blocked==null;  // ↳ Initialisiert pour mit blocked==null
        string need=$"Bedarf {L(a.Missing)} · Vorrat {L(stock)}"+(lack>0?$" · es fehlen {L(lack)}":"");  // ↳ Initialisiert need mit $"Bedarf {L(a.Missing)} · Vorrat {L(stock…
        string? way=lack>0?  // ↳ Initialisiert way mit je nach lack>0 entweder spell==null?… oder blocked!=null&&a…
            spell==null?(stock>0?$"Heute {L(stock)} als Teilgabe. ":"")+$"„Ausruhen“ bringt dich zum Morgen. Dann stehen wieder {w.WellCapacity} l im Brunnen.":  // ↳ Verknüpft die Teilausdrücke mit ==
            $"„Ausruhen“ bringt am Morgen zurzeit {spell.Well} l."+(V.WaterOffer(1).Ok?" Sofort hilft „Brunnen → Wasserlieferung“.":  // ↳ Verknüpft die Teilausdrücke mit +
                stock>0?$" Heute reichen {L(stock)} für eine Teilgabe.":""):  // ↳ Verknüpft die Teilausdrücke mit >
            blocked!=null&&a.Dose>stock?$"Menge auf höchstens {L(stock)} verringern.":null;  // ↳ Verknüpft die Teilausdrücke mit &&
        return pourBrief=new(  // ↳ Liefert pourBrief=new( For:Valley.Content.Goods[a…
            For:Valley.Content.Goods[a.Crop].Name+" · dieses Beet",  // ↳ Übergibt Valley.Content.Goods[a.Crop].Name+" ·…
            Cost:pour?$"{L(a.Dose)} Wasser · kein Geld"+(p.Draw>0?$" · vorher am {(V.HosedBed(a.Id)?"Schlauch":"Brunnen")} +{L(p.Draw)}":""):null,  // ↳ Menge, Kosten und Ort der Füllung: Schlauch am Beet oder Brunnen (BP-042.09).
            Effect:pour?(p.Short>0?"Teilgabe · ":"")+$"Feuchte {Measures.Show(p.Before,Unit.Percent)} → {Measures.Show(p.After,Unit.Percent)}"+  // ↳ Übergibt pour?(p.Short>0?"Teilgabe · ":"")…
                (p.Short>0?$" · danach fehlen {L(p.Short)}":" · Mindestfeuchte erreicht")+$" · Rest {L(p.CanAfter+p.WellAfter)}":null,  // ↳ Vervollständigt den Rückgabewert von PourBrief
            Needs:need,Block:blocked,Way:way);  // ↳ Übergibt need
    }  // ↳ Ende von PourBrief
    static string BedQuestion(string crop)=>crop switch{  // ↳ BedQuestion liefert den passenden Fall für crop
        "tomato"=>"Warum hängt meine Tomate?","lettuce"=>"Warum hängt mein Kopfsalat?",  // ↳ Für "tomato" gilt "Warum hängt meine Tomate?"
        "pumpkin"=>"Warum hängt mein Kürbis?",_=>"Was braucht meine Pflanze?"  // ↳ Für "pumpkin" gilt "Warum hängt mein Kürbis?"
    };  // ↳ Ende von BedQuestion
    bool CanAskPlant{  // ↳ Die Freigabe am Gerät ist unabhängig vom jeweiligen Spielstand.
        get{
            if(OperatingSystem.IsBrowser()||!Device.Enabled||!Device.Valid())return false;  // ↳ Ohne gültiges lokales Geräteprofil gibt es keine Sprechstunde.
            var rights=V.Policy("botany");  // ↳ Liest nur die aktuelle Freigabe und erstellt keinen Modellauftrag.
            return rights.Mode>=Assistance.Analysis&&rights.Permission>=Authority.Propose;  // ↳ Leserechte allein erlauben keine Empfehlungen.
        }
    }
    internal Func<CancellationToken,Task<bool>>? ProbeBedReady {get;set;}  // ↳ Nur die Bedienprobe kann eine verzögerte Antwort ohne Netz simulieren.
    ModelEndpoint? bedDevice;  // ↳ Das Ergebnis gilt allein für das angefragte Profil.
    Valley? bedWorld;  // ↳ Gleiche Beetnummern verschiedener Höfe dürfen sich nie eine Prüfung teilen.
    int bedTarget;  // ↳ Hält den Auftrag am ursprünglich ausgewählten Standort fest.
    string bedCrop="",bedNotice="";  // ↳ Ein Kulturwechsel entwertet die Antwort ebenso wie der Wechsel des Beets.
    Task<bool>? bedCheck;  // ↳ Der Hauptfaden liest nur vollständig abgeschlossene Prüfungen.
    CancellationTokenSource? bedStop;  // ↳ Der Standort kann jede noch laufende Prüfung sofort abbrechen.
    bool bedHealth;  // ↳ Nur den Stand der Diagnosefreigabe im offenen Fenster merken.
    long bedRenew;  // ↳ Die nächste Prüfung richtet sich nach der verstrichenen echten Zeit.
    bool BedContext=>bedWorld==V&&bedDevice==Device&&App.Panel=="nature"&&CanAskPlant&&  // ↳ Weder ein neuer Hof noch der Entzug der Freigabe darf die Eingabe öffnen.
        MeasuredSite==bedTarget&&F.Find(bedTarget)?.Crop==bedCrop;  // ↳ Prüft die Zuordnung auch beim Wechsel innerhalb der Standortkarte.
    bool PlantActive=>climateTab==4&&bedDraft!=null&&BedContext;  // ↳ Sichert auch die kurze Zeit zwischen Eingabe und Neuzeichnen.
    void EndCounsel(string notice=""){  // ↳ Beendet die Bereitschaftsprüfung und jede zugehörige Beratung gemeinsam.
        bedStop?.Cancel();bedStop?.Dispose();bedStop=null;bedCheck=null;  // ↳ Ein verspätetes Ergebnis wird nicht mehr ausgewertet.
        if(climateTab==4){climateTab=0;ForgetOpinion();DismissEdit();}  // ↳ Andere offene Beratungen behalten ihren eigenen Abbruchweg.
        bedWorld=null;bedDevice=null;bedDraft=null;bedCrop=plantQuestion=careFocus="";  // ↳ Vergisst private Eingaben vor dem nächsten Öffnen.
        if(notice=="")bedTarget=0;bedNotice=notice;  // ↳ Bei Abbruch bleibt die normale Standortansicht ohne Fehlermeldung.
    }
    void CheckBedService(){  // ↳ Startet ausschließlich eine angeforderte Prüfung oder deren fällige Erneuerung.
        bedStop=new();var token=bedStop.Token;  // ↳ Der Abbruch gilt nur für diese Abfrage.
        bedCheck=App.Testing&&probeService!=null?Task.FromResult(true):  // ↳ Der ausdrücklich eingesetzte Prüfdienst benötigt keine echte Verbindung.
            App.Testing&&ProbeBedReady is {} check?check(token):BedService.Ready(Device,token);  // ↳ Im Spiel entscheidet ausschließlich die lokale Modellliste.
    }
    void PollCounsel(){  // ↳ Nutzt den bestehenden Fenstertakt ohne eigenen Timer oder Hintergrundschleife.
        if(bedWorld==null)return;  // ↳ Ein geschlossener Pflanzenrat fragt weder Einstellungen noch Dienst ab.
        if(!BedContext||climateTab!=(bedDraft==null?0:4)){  // ↳ Auch ein anderer Standortreiter beendet die laufende Prüfung.
            EndCounsel();QueueRedraw();return;  // ↳ Die Antwort darf keine frühere Ansicht wiederherstellen.
        }
        long now=System.Environment.TickCount64;  // ↳ Die Simulationsgeschwindigkeit beeinflusst das Intervall nicht.
        bool health=V.Policy("health").CanRead;  // ↳ Eine geänderte Diagnosefreigabe entwertet den letzten Modellrat.
        if(health!=bedHealth){bedHealth=health;ForgetOpinion();careFocus="";QueueRedraw();}  // ↳ Eingabe, Standort und Handpflege bleiben erhalten.
        if(bedCheck==null&&now>=bedRenew)CheckBedService();  // ↳ Erneuert erst zehn Sekunden nach dem letzten Erfolg.
        if(bedCheck is not {IsCompleted:true} done)return;  // ↳ Während der ersten Prüfung bleibt der Standort vollständig bedienbar.
        bedStop?.Dispose();bedStop=null;bedCheck=null;  // ↳ Gibt die abgeschlossene Prüfung ohne erneuten Versand frei.
        if(!done.IsCompletedSuccessfully||!done.Result){  // ↳ Auch bei einem Dienstabbruch bleibt die klassische Pflege erhalten.
            EndCounsel("Lokales Modell nicht erreichbar.");  // ↳ Kurzer Hinweis mit Platz für die unmittelbaren Auswege am selben Beet.
            QueueRedraw();return;  // ↳ Entfernt gegebenenfalls laufende Eingaben aus der Ansicht.
        }
        bedRenew=now+10_000;  // ↳ Nur das geöffnete Fenster darf eine Folgeprüfung auslösen.
        if(bedDraft!=null)return;  // ↳ Eine Erneuerung verändert weder die Frage noch die eingegebene Wassermenge.
        bedDraft=V.ConsultBed(bedTarget);  // ↳ Liest den aktuellen Beetstand erst nach der Freigabe.
        if(bedDraft==null){EndCounsel();QueueRedraw();return;}  // ↳ Eine inzwischen entfernte Kultur hat keine Sprechstunde.
        climateTab=4;invalidMeasures.Remove("bed.dose");  // ↳ Erst jetzt darf die Eingabe erscheinen.
        AskPlant(BedQuestion(bedDraft.Crop));ClearCursor();QueueRedraw();  // ↳ Startet mit der passenden Frage und ohne automatische Modellanfrage.
    }
    internal void OpenCounsel(Site site){  // ↳ Nur ein ausdrückliches Öffnen löst die erste lokale Prüfung aus.
        OpenNature(site);  // ↳ Bis zur Zusage bleibt der reguläre Standort sichtbar.
        if(!CanAskPlant||F.Find(site.Id) is not {Crop.Length:>0} tile)return;  // ↳ Bei deaktivierter KI wird kein Dienst kontaktiert.
        if(MeasuredSite!=site.Id)sampleCell=site.Cells().FirstOrDefault(c=>V.At(c)?.Id==site.Id,site.At);  // ↳ Eine ausgesparte Mitte darf die Prüfung nicht zu einem fremden Beet führen.
        if(MeasuredSite!=site.Id)return;  // ↳ Zeigt ohne sichere Zuordnung nur die Standortdaten.
        bedWorld=V;bedDevice=Device;bedTarget=site.Id;bedCrop=tile.Crop;  // ↳ Bindet die Prüfung an diesen Hof und diese Kultur.
        bedRenew=0;PollCounsel();  // ↳ Sofortige Prüfantworten stehen bereits beim ersten Zeichnen bereit.
    }
    void BedWindow(){  // ↳ Definiert die Aktion BedWindow
        if(bedDraft is not {} a||V.By(a.Id) is not {} place||F.Find(a.Id)?.Crop!=a.Crop){  // ↳ Führt den Zweig aus, wenn bedDraft is not {} a||V.By(a.Id) is not…
            Modal(206,231,1188,236,"Pflanzenrat","Das Beet hat sich geändert. Bitte erneut untersuchen.");return;  // ↳ Ruft Modal auf
        }  // ↳ Ende von Bedingung bedDraft is not {} a||V.By(a.Id)…
        void Back(int tab){EndCounsel();climateTab=tab;}  // ↳ Definiert die lokale Funktion Back
        void Set(decimal dose){  // ↳ Passt die Vorschau des gewählten Beets an.
            if(!PlantActive)return;  // ↳ Verwirft Feldsignale nach dem Schließen.
            ForgetOpinion();careFocus="";  // ↳ Ruft ForgetOpinion auf
            if(quantityInQuestion||quantityError!="")AskPlant("Muss ich heute gießen?");  // ↳ Ruft AskPlant auf, falls quantityInQuestion||quantityError!=""
            bedDraft=V.ConsultBed(place.Id,dose);  // ↳ Setzt bedDraft auf V.ConsultBed(place.Id,dose)
        }  // ↳ Ende von Set
        string L(decimal litres)=>Measures.Entry(litres,Unit.Litre)+" "+Measures.Symbol(Unit.Litre);  // ↳ Definiert die lokale Funktion L
        Modal(187,58,1226,784,$"Pflanzenrat   /   {Valley.Content.Goods[a.Crop].Name}   /   Tag {F.Day}","");  // ↳ Ruft Modal auf
        SearchField("bed.question",225,110,655,plantQuestion,AskPlant,BedQuestion(a.Crop));  // ↳ Ruft SearchField auf
        TabButton(899,110,137,39,"Blätter",()=>AskPlant(BedQuestion(a.Crop)),topic==BedTopic.Symptoms,size:17);  // ↳ Ruft TabButton auf
        TabButton(1046,110,137,39,"Wasser",()=>AskPlant("Muss ich heute gießen?"),topic==BedTopic.Water,size:17);  // ↳ Ruft TabButton auf
        TabButton(1193,110,134,39,"Zuletzt",()=>AskPlant("Wann habe ich zuletzt gegossen?"),topic==BedTopic.Care,size:17);  // ↳ Ruft TabButton auf
        var reply=a.Explain(topic);  // ↳ Initialisiert reply mit a.Explain(topic)
        if(quantityInQuestion){  // ↳ Führt den Zweig aus, wenn quantityInQuestion
            string answer=a.Missing==a.Dose?"Ja, damit erreicht das Beet die Mindestfeuchte.":  // ↳ Initialisiert answer mit je nach a.Missing==a.Dose entweder "Ja, damit… oder $"Das ist eine…
                $"Das ist eine Teilgabe. Danach fehlen noch {L(a.Missing-a.Dose)}.";  // ↳ Ergänzt den Wert für answer
            reply=new($"Reichen {L(a.Dose)}?",a.CanPour?answer+" "+a.Outlook:a.Block,  // ↳ Setzt reply auf eine neue Instanz mit ($"Reichen {L(a.Dose)}?",a.CanPour?answer…
                a.CanPour?"Die Vorschau rechts zeigt die gewählte Menge. Erst nach deiner Bestätigung wird gegossen.":a.Next);  // ↳ Übergibt a.CanPour?"Die Vorschau rechts zeigt die…
        }  // ↳ Ende von Bedingung quantityInQuestion
        T("Am Beet gemessen",225,203,540,23,Green,false,true);  // ↳ Zeichnet den Text „Am Beet gemessen“
        var facts=a.Observation.Split('\n');  // ↳ Initialisiert facts mit a.Observation.Split('\n')
        T(facts[0],225,250,560,18,Ink);  // ↳ Ruft T auf
        T(facts[1],225,283,560,18,Ink);  // ↳ Ruft T auf
        T("Letzte Pflege   ·   "+a.LastCare,225,323,560,18,Fade);  // ↳ Ruft T auf
        T(reply.Heading,225,384,540,23,Green,false,true);  // ↳ Ruft T auf
        Hint(reply.Finding,225,429,532,Ink,19,27);  // ↳ Ruft Hint auf
        Hint(reply.Action,225,557,532,Green,19,27);  // ↳ Ruft Hint auf
        DrawLine(new(795,190),new(795,645),Line,1.5f);  // ↳ Ruft DrawLine auf
        var p=a.Water;  // ↳ Initialisiert p mit a.Water
        T(a.Missing>0?"Wasser dosieren":"Wasser und nächste Arbeit",831,203,537,23,Green,false,true);  // ↳ Ruft T auf
        T($"Kanne {L(S.Water.Can)}   ·   Brunnen {L(S.Water.Well)}   ·   Tonne {L(S.Water.Reserve)}",831,250,532,19,Ink);  // ↳ Ruft T auf
        string? blocked=a.CanPour?null:a.Block;  // ↳ Initialisiert blocked mit je nach a.CanPour entweder null oder a.Block
        if(a.Missing>0){  // ↳ Führt den Zweig aus, wenn a.Missing>0
            bool valid=MeasureField("bed.dose",831,281,522,Math.Max(.01m,a.Dose),.01m,a.Missing,  // ↳ Initialisiert valid mit MeasureField("bed.dose",831,281,522,Math…
                Unit.Litre,Set,"Wassermenge für dieses Beet.");  // ↳ Übergibt Unit.Litre
            if(!valid){blocked=DoseInvalid;ForgetOpinion();careFocus="";}  // ↳ Führt den Zweig aus, wenn !valid
            if(quantityError!="")blocked=quantityError+DoseAgain;  // ↳ Setzt blocked auf quantityError+" Ändere die Frage oder…, falls quantityError!=""
            if(topic==BedTopic.OtherCrop)blocked=OtherCropBlock;  // ↳ Setzt blocked auf "Wähle die passende Pflanze oder klicke…, falls topic==BedTopic.OtherCrop
            var brief=PourBrief(a,blocked);  // ↳ Initialisiert brief mit PourBrief(a,blocked)
            Brief("Gießen bestätigen",brief);  // ↳ Ruft Brief auf
            if(blocked==null){  // ↳ Führt den Zweig aus, wenn blocked==null
                T($"Feuchte   {Measures.Show(p.Before,Unit.Percent)}   →   {Measures.Show(p.After,Unit.Percent)}",831,371,516,21,Green,false,true);  // ↳ Ruft T auf
                Meter(831,395,512,(double)p.After/100d,Green);  // ↳ Ruft Meter auf
            }  // ↳ Ende von Bedingung blocked==null
            // Am Auslöser: Verbrauch, Wirkung, Bedarf gegen Vorrat und der Weg aus einer Sperre.
            BriefLines(brief with{For=null},831,blocked==null?441:377,519,17,24);  // ↳ Ruft BriefLines auf
            ConfirmButton(831,588,519,52,careFocus=="water"?"Empfohlene Menge bestätigen":"Gießen bestätigen",()=>{  // ↳ Ruft ConfirmButton auf
                if(!PlantActive||InvalidAmount("bed.dose")||quantityError!=""||a!=bedDraft||topic==BedTopic.OtherCrop)return;  // ↳ Beendet den Aufruf, falls InvalidAmount("bed.dose"…
                if(App.Act(V.ConfirmPour(a)))App.Open("");else OpenCounsel(place);  // ↳ Ruft App.Open mit "" auf, falls App.Act(V.ConfirmPour(a))
            },blocked:blocked,control:"Gießen bestätigen");  // ↳ Ende von anonyme Funktion
        }else{  // ↳ Ende von Bedingung a.Missing>0
            T(a.Block,831,318,520,22,Green,false,true);  // ↳ Ruft T auf
            Meter(831,358,510,(double)p.Before/100d,Green);  // ↳ Ruft Meter auf
            if(a.FollowUp is {} work&&topic!=BedTopic.OtherCrop){  // ↳ Führt den Zweig aus, wenn a.FollowUp is {} work&&topic!=BedTopic…
                T(Valley.Label(work.Tool)+(work.Tool=="feed"?"   ·   1 Portion Kompost":"   ·   keine Kaufkosten"),831,405,518,19,Green,false,true);  // ↳ Weist den Materialeinsatz der Düngung unmittelbar vor der Bestätigung aus
                Hint(work.Description,831,448,512,Ink,19,26);  // ↳ Ruft Hint auf
                if(work.Block!="")Hint(work.Block,831,552,514,Rust,17,22);  // ↳ Ruft Hint auf, falls work.Block!=""
                ConfirmButton(831,594,519,48,Valley.Label(work.Tool)+" bestätigen",()=>{  // ↳ Ruft ConfirmButton auf
                    if(!PlantActive||a!=bedDraft||topic==BedTopic.OtherCrop)return;  // ↳ Beendet den Aufruf, falls a!=bedDraft||topic==BedTopic.OtherCrop
                    if(App.Act(V.ConfirmBedWork(a)))App.Open("");else OpenCounsel(place);  // ↳ Ruft App.Open mit "" auf, falls App.Act(V.ConfirmBedWork(a))
                },blocked:work.Block==""?null:work.Block,control:"Beetarbeit bestätigen");  // ↳ Ende von anonyme Funktion
            }else Hint("Kanne und Brunnen bleiben unverändert. Im Pflanzenverlauf kannst du frühere Belastungen und die Blattgesundheit prüfen.",831,414,500,Ink,19,27);  // ↳ Ende von Bedingung a.FollowUp is {} work&&topic!…
        }  // ↳ Ende von Alternativzweig
        DrawLine(new(225,671),new(1370,671),Line,1.5f);  // ↳ Ruft DrawLine auf
        string scope=bedHealth?"Direkt am Beet berechnet · der lokale Modellrat ist optional.":"Pflanzengesundheit aus · das Modell erhält nur Standort und Wasserwerte.";  // ↳ Vor dem Klick den Umfang der Anfrage erläutern.
        T(opinionText==""?scope:opinionText,225,706,1130,18,Fade);  // ↳ Freie Wahl der nächsten Arbeit bewahren.
        // Die lokale Anfrage läuft im Hintergrund. Solange zeigt die Schaltfläche Verarbeitung und nimmt keine zweite an.
        if(opinionJob!=null)Busy("Lokalen Rat fragen");  // ↳ Ruft Busy mit "Lokalen Rat fragen" auf, falls opinionJob!=null
        // Gesperrt nennt der Rat, was fehlt: eine erkannte Frage, die passende Pflanze oder eine eindeutige Menge. Bisher blieb er
        // dann ohne Hinweis matt (BP-136.01).
        string? askBlock=topic==BedTopic.Unknown?QuestionUnknown:topic==BedTopic.OtherCrop?OtherCropBlock:  // ↳ Zuerst das Thema der Frage.
            quantityError!=""?quantityError+DoseAgain:InvalidAmount("bed.dose")?DoseInvalid:null;  // ↳ Dann die Menge, sonst frei.
        Button(225,751,240,49,"Lokalen Rat fragen",()=>{if(PlantActive&&a==bedDraft)RequestOpinion(new("botany.bed",0,a.Id,Grade:(int)topic,Ask:a.Dose),x=>careFocus=x.Id);},  // ↳ Bietet „Lokalen Rat fragen“ als Aktion an
            blocked:askBlock);  // ↳ Mit Grund gesperrt, solange Frage, Pflanze oder Menge nicht passen.
        // Eine Empfehlung des lokalen Rats lenkt die Aufmerksamkeit, sie wählt nichts aus.
        if(careFocus is "site" or "history")Attend(careFocus=="site"?"Standort":"Verlauf und Pflege");  // ↳ Ruft Attend auf, falls careFocus is "site" or "history"
        Button(479,751,170,49,"Standort",()=>Back(0));  // ↳ Bietet „Standort“ als Aktion an
        Button(663,751,239,49,"Verlauf und Pflege",()=>Back(1));  // ↳ Bietet „Verlauf und Pflege“ als Aktion an
        Button(916,751,232,49,"Pflanze ansehen",()=>App.Inspect(place.Id,true));  // ↳ Bietet „Pflanze ansehen“ als Aktion an
        CancelButton(1162,751,188,49,"Abbrechen",()=>App.Open(""),control:"Beetrat schließen");  // ↳ Ruft CancelButton auf
    }  // ↳ Ende von BedWindow
}  // ↳ Ende von Hud
