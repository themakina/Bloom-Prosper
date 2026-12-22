using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
using System.Text.Json;  // ↳ Importiert System.Text.Json
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    bool mindOpen,forgetPrompt;  // ↳ Legt mindOpen, forgetPrompt vom Typ bool an
    int mindTab,relative=2,historyPage;  // ↳ Legt mindTab, relative, historyPage vom Typ int an
    string moduleId="market",mindQuery="",deviceStatus="";  // ↳ Legt moduleId, mindQuery, deviceStatus vom Typ string an
    BloomTicket? inspection,mindCare,deskPreview;  // ↳ Legt inspection, mindCare, deskPreview vom Typ BloomTicket? an
    // How a module with a decision of its own appears under "Bereiche".
    sealed record ModuleFace(Assistance[] Modes,bool Rights,bool Budget,string Go="",string Action="",int Tab=-1);  // ↳ Definiert den Datensatz ModuleFace
    static readonly Assistance[] Linked=[Assistance.Off,Assistance.Classic],Informed=[..Linked,Assistance.Analysis],  // ↳ Legt Linked, Informed, Choosing, Complete, EveryDay vom Typ Assistance[] an
        Choosing=[..Informed,Assistance.Decision],Complete=[..Choosing,Assistance.Autonomous],EveryDay=[..Linked,Assistance.Autonomous];  // ↳ Ergänzt das Feld Linked
    static ModuleFace Face(string id)=>id switch{  // ↳ Face liefert den passenden Fall für id
        "market"=>new(marketModes,true,true,"Zum Handel"),  // ↳ Empfehlung ist nur für das konkrete Verhandlungsfenster eingerichtet.
        "dynamics"=>new(Complete,true,true,"Zur Tagesplanung","dynamics.outing",3),  // ↳ Für "dynamics" gilt eine neue Instanz mit (Complete,true,true,"Zur Tagesplanung"…
        "botany"=>new(Choosing,true,true,"Zur Tagesplanung","botany.route",3),  // ↳ Für "botany" gilt eine neue Instanz mit (Choosing,true,true,"Zur Tagesplanung"…
        "logistics"=>new(Choosing,true,true,"Zur Tagesplanung",DispatchPlanner.Key,3),  // ↳ Für "logistics" gilt eine neue Instanz mit (Choosing,true,true,"Zur Tagesplanung"…
        "climate"=>new(Choosing,true,true,"Zur Tagesplanung",SiteOutlook.Key,3),  // ↳ Für "climate" gilt eine neue Instanz mit (Choosing,true,true,"Zur Tagesplanung"…
        "advisor"=>new(Choosing,true,true,"Zur Tagesplanung",SituationAdvice.Key,3),  // ↳ Die Übernahme eines Hinweises im Hofrat eigens freigeben.
        "relations"=>new(Choosing,true,true,"Zu den Gesprächen",Tab:2),  // ↳ Die Aussprache kann gespeichertes Vertrauen verändern und braucht daher eine Freigabe.
        "economy" or "world"=>new(EveryDay,true,true,"Zum Talgeschehen",Tab:4),  // ↳ Für "economy" or "world" gilt eine neue Instanz mit (EveryDay,true,true,"Zum Talgeschehen"…
        "memory"=>new(Informed,false,false,"Zum Gedächtnis",Tab:4),  // ↳ Für "memory" gilt eine neue Instanz mit (Informed,false,false,"Zum Gedächtnis"…
        "households"=>new(Linked,false,false),  // ↳ Für "households" gilt eine neue Instanz mit (Linked,false,false)
        _=>new(Informed,false,false)};  // ↳ Für _ gilt eine neue Instanz mit (Informed,false,false)
    ModelEndpoint? device;  // ↳ Legt device vom Typ ModelEndpoint? an
    ModelEndpoint draftDevice=new();  // ↳ Initialisiert draftDevice mit eine neue Instanz mit ()
    string DevicePath=>App.Testing?Path.Combine(App.QaDir,"KI.json"):ProjectSettings.GlobalizePath("user://KI.json");  // ↳ DevicePath liefert je nach App.Testing entweder Path.Combine(App… oder ProjectSettings…
    ModelEndpoint Device=>device??=ReadDevice();  // ↳ Device liefert device??=ReadDevice()
    ModelEndpoint ReadDevice(){  // ↳ Definiert ReadDevice mit Rückgabetyp ModelEndpoint
        if(OperatingSystem.IsBrowser())return new();  // ↳ Liefert eine neue Instanz mit (), falls OperatingSystem.IsBrowser()
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            var f=new FileInfo(DevicePath);  // ↳ Initialisiert f mit ein neues Objekt vom Typ FileInfo
            if(f.Exists&&f.Length<=2048&&JsonSerializer.Deserialize<ModelEndpoint>(File.ReadAllText(f.FullName)) is {} ep&&ep.Valid())return ep;  // ↳ Liefert ep, falls f.Exists&&f.Length<=2048&&JsonSerializer…
        }catch(Exception e) when(e is IOException or UnauthorizedAccessException or JsonException){}  // ↳ Ende von geschützter Abschnitt
        return new();  // ↳ Liefert eine neue Instanz mit ()
    }  // ↳ Ende von ReadDevice
    void SaveDevice(){  // ↳ Die manuelle Bestätigung hat auch bei unveränderten Werten Vorrang.
        DropSetupChoice();  // ↳ Eine spätere Erfolgsmeldung darf eine ausdrückliche Sperre nicht wieder öffnen.
        WriteDevice();  // ↳ Bei einem Schreibfehler bleibt die bisherige Gerätewahl wirksam.
    }  // ↳ Ende der persönlichen Wahl.
    void WriteDevice(){  // ↳ Für automatische und manuelle Übernahme dieselbe lokale Datei verwenden.
        if(OperatingSystem.IsBrowser()||!draftDevice.Valid())return;  // ↳ Beendet den Aufruf, falls OperatingSystem.IsBrowser(…
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            File.WriteAllText(DevicePath+".tmp",JsonSerializer.Serialize(draftDevice));  // ↳ Ruft File.WriteAllText auf
            File.Move(DevicePath+".tmp",DevicePath,true);  // ↳ Ruft File.Move auf
            if(device!=draftDevice){  // ↳ Erst ein erfolgreich gespeicherter Wechsel entzieht dem bisherigen Profil die Freigabe.
                ResetGardenLimits();  // ↳ Erst ein erfolgreich gespeicherter Profilwechsel oder Widerruf verwirft die bisherigen Hinweise.
                StopBenchmark();  // ↳ Eine abgeschlossene Messung gilt nur für die bisherigen Einstellungen.
                if(DailyPending&&(Device with{LongerGardenAdvice=draftDevice.LongerGardenAdvice})!=draftDevice)StopDaily();  // ↳ Nur die Gartenfrist betrifft die laufende Dorfentscheidung nicht.
            }  // ↳ Unverändertes Speichern erhält laufende Prüfungen und Tagesanfragen.
            device=draftDevice;deviceStatus="Auf diesem Gerät gespeichert.";  // ↳ Setzt device auf draftDevice
        }catch(Exception e) when(e is IOException or UnauthorizedAccessException){  // ↳ Ende von geschützter Abschnitt
            deviceStatus="Speichern fehlgeschlagen. Prüfe den Schreibzugriff.";  // ↳ Setzt deviceStatus auf "Speichern fehlgeschlagen. Prüfe den…
        }  // ↳ Ende von Fehlerbehandlung
    }  // ↳ Ende der Gerätesicherung.
    double lastTime,lastCpu,loadCpu;  // ↳ Legt lastTime, lastCpu, loadCpu vom Typ double an
    Task<MindAnswer> AskForWindow(BloomTicket ticket,CancellationToken stop,ModelTiming? timing=null)=>  // ↳ Bündelt die fünf Fensteranfragen ohne ihre Freigaben oder Abholfristen zu verändern
        V.Brain.AskLocal(ticket,Device,LocalLoad(),stop,probeService,timing);  // ↳ Nur eine ausdrücklich eingerichtete Probe ersetzt den regulären lokalen Dienst
    MachineLoad LocalLoad(){  // ↳ Definiert LocalLoad mit Rückgabetyp MachineLoad
        if(probeLoad is {} controlled)return controlled;  // ↳ Prüft die vorgegebene Last im gesamten Testfenster einschließlich der Verhandlung
        if(OperatingSystem.IsBrowser())return new(1,0);  // ↳ Liefert eine neue Instanz mit (1,0), falls OperatingSystem.IsBrowser()
        using var self=Process.GetCurrentProcess();  // ↳ Initialisiert self mit Process.GetCurrentProcess()
        double now=Time.GetTicksMsec()*.001,cpu=self.TotalProcessorTime.TotalSeconds;  // ↳ Legt now, cpu vom Typ double an
        if(lastTime>0&&now-lastTime>.1)loadCpu=Math.Clamp((cpu-lastCpu)/(now-lastTime)/System.Environment.ProcessorCount,0,1);  // ↳ Setzt loadCpu auf den begrenzten Wert aus ((cpu-lastCpu)/(now-lastTime)/System…, falls lastTime>0&&now-lastTime>.1
        if(now-lastTime>.1){lastTime=now;lastCpu=cpu;}  // ↳ Führt den Zweig aus, wenn now-lastTime>.1
        long vram=(long)(RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.VideoMemUsed)/1048576);  // ↳ Initialisiert vram mit (long)(RenderingServer.GetRenderingInfo…
        return MachineLoad.Local(loadCpu,vram>0?vram:null);  // ↳ Liefert MachineLoad.Local(loadCpu,vram>0?vram:null…
    }  // ↳ Ende von LocalLoad
    // What the load guard measures right now. The window reads it once a second.
    double gateAt=-1;  // ↳ Initialisiert gateAt mit -1
    MachineLoad gateLoad;  // ↳ Legt gateLoad vom Typ MachineLoad an
    string GateNote(bool fresh=false){  // ↳ Definiert GateNote mit Rückgabetyp string
        double now=Time.GetTicksMsec()*.001;  // ↳ Initialisiert now mit Time.GetTicksMsec()*.001
        if(fresh||gateAt<0||now-gateAt>=1){gateAt=now;gateLoad=LocalLoad();}  // ↳ Führt den Zweig aus, wenn fresh||gateAt<0||now-gateAt>=1
        string limit=gateLoad.Limit(Device);  // ↳ Initialisiert limit mit gateLoad.Limit(Device)
        if(limit!="")return "Jetzt gesperrt   ·   "+limit;  // ↳ Liefert "Jetzt gesperrt · "+limit, falls limit!=""
        string spare=gateLoad.SpareMb>=10240?$"{gateLoad.SpareMb/1024} GiB":$"{gateLoad.SpareMb} MiB";  // ↳ Initialisiert spare mit je nach gateLoad.SpareMb>=10240 entweder $"{gateLoad… oder $"{gateLoad…
        return $"Jetzt möglich   ·   {spare} Arbeitsspeicher frei   ·   Spiel nutzt {gateLoad.Cpu*100:0} % des Prozessors";  // ↳ Liefert $"Jetzt möglich · {spare} Arbeitsspeicher…
    }  // ↳ Ende von GateNote
    CareRouteLimits? careDraft;  // ↳ Der Entwurf gehört ausschließlich zur aktuellen Bereichsansicht.
    void CareLimitWindow(CareRouteLimits draft){  // ↳ Wasser und geplante Zeit für den einzelnen bestätigten Pflegeweg begrenzen.
        var farm=V;var policy=V.Policy("botany");  // ↳ Eine veraltete Bestätigung weder auf einen anderen Hof noch auf neue Einstellungen übertragen.
        Box(151,250,447,556,Pine,18);  // ↳ Den Geltungsbereich unabhängig vom aktuellen Entwurf zeigen.
        T("Pflegewege",178,296,390,23,Milk,false,true);  // ↳ Den Einstieg auch über die Tagesplanung benennen.
        Hint("Diese Grenzen gelten für Tagesplanung → Pflegewege vergleichen. Die Morgenrunde von Hand, der Pflanzenrat und die kurze Behandlung bleiben unabhängig.",178,354,388,Milk,18,26);  // ↳ Kein allgemeines Hoflimit versprechen.
        T("Bisher gespeichert",178,614,391,19,Milk,false,true);  // ↳ Den letzten bestätigten Rahmen vom Entwurf trennen.
        Hint(policy.Care?.Caption()??"Ohne Pflegegrenzen",178,656,388,Sub,17,24);  // ↳ Keine neuen Zahlen als bereits wirksame Wahl ausgeben.
        T("Pflegegrenzen je Weg",651,286,745,25,Ink,false,true);  // ↳ Keine Tages- oder Wochenabrechnung vortäuschen.
        Toggle("route.cap",650,333,751,"Gießmenge begrenzen",draft.Water!=null,enabled=>{  // ↳ Auch reines Jäten ohne Wasser als eigene Wahl zulassen.
            if(V==farm&&careDraft!=null)careDraft=careDraft with{Water=enabled?0m:null};  // ↳ Der Schalter verändert zunächst nur den Entwurf.
        },"Bei null Litern bleiben nur Wege ohne Gießen möglich.");  // ↳ Die Null ist für Wasser eine echte Schranke.
        bool valid=true;  // ↳ Bei ausgeschalteter Mengengrenze gibt es kein Zahlenfeld zu prüfen.
        if(draft.Water is decimal litres){  // ↳ Nur die tatsächlich genutzte Eingabe sichtbar halten.
            T("Höchstens Liter",651,429,252,17,Ink);  // ↳ Mit der Einheit der Morgenrunde arbeiten.
            valid=MeasureField("route.water",924,411,499,litres,0,84,Unit.Litre,x=>{  // ↳ Auf den Hundertstelliter genau auswählen.
                if(V==farm&&careDraft?.Water!=null)careDraft=careDraft with{Water=x};  // ↳ Verspätete Texteingaben können die Grenze nicht wieder einschalten.
            },"Gesamte Gießmenge über alle Beete dieses Weges.");  // ↳ Den Rahmen klar von der Menge je Beet unterscheiden.
        }else T("Es gilt die Wasserrücklage der Morgenrunde.",651,429,753,17,Fade);  // ↳ Die bestehende Rücklage bleibt immer geschützt.
        T("Höchstens Minuten",651,509,263,17,Ink);  // ↳ Die Zeitgrenze bezieht sich auf die gesamte Vorschau.
        RangeField("route.time","",924,491,499,draft.Minutes,0,1440,x=>{  // ↳ Dieselbe Minutenauflösung wie bei Lieferfahrten.
            if(V==farm&&careDraft!=null)careDraft=careDraft with{Minutes=x};  // ↳ Die Auswahl ohne Auftrag oder vorherige Speicherung ändern.
        },hint:"Geschätzte Dauer mit Fußweg und Nachfüllen. Null bedeutet keine Zeitgrenze.");  // ↳ Die tatsächliche Arbeitsdauer kann abweichen.
        Hint("Mit Wassergrenze gilt je Beet höchstens die bestätigte Menge. Bei 0 l kannst du nur ohne Gießen arbeiten. Die Rücklage bleibt bestehen.",651,580,756,Ink,17,24);  // ↳ Keine geschätzte Restmenge als Zusage ausgeben.
        Hint("0 Minuten lässt die Zeit offen. Geprüft wird die geschätzte Dauer beim Start. Bereits bestätigte Wege bleiben bestehen.",651,668,756,Fade,16,22);  // ↳ Kein Abbruch einer bereits begonnenen Pflege.
        Button(650,750,241,46,"Abbrechen",()=>careDraft=null);  // ↳ Nicht bestätigte Änderungen verwerfen.
        Button(900,750,241,46,"Ohne Grenzen",()=>careDraft=new(),advice:"Erst Speichern entfernt die Grenzen für neue Wege.");  // ↳ Die bisherige Regel nicht sofort abschalten.
        ConfirmButton(1150,750,278,46,"Grenzen speichern",()=>{  // ↳ Erst nach ausdrücklicher Zustimmung die geprüfte Freigabe ändern.
            if(farm!=V||careDraft!=draft||policy!=V.Policy("botany")||!mindOpen||mindTab!=0||moduleId!="botany"||InvalidAmount("route.water")&&draft.Water!=null)return;  // ↳ Ungültige oder veraltete Angaben können den vorigen Wert nicht bestätigen.
            if(App.Act(V.ConfigureMind("botany",policy with{Care=draft==new CareRouteLimits()?null:draft}))){  // ↳ Ohne Grenzen wieder die frühere unveränderte Einstellung verwenden.
                careDraft=null;App.RememberGarden();SelectModule("botany");  // ↳ Die gespeicherte Grenze und aktuelle Rechte erneut anzeigen.
            }  // ↳ Ende der bestätigten Eingabe.
        },blocked:valid?null:"Bitte die Gießmenge mit höchstens zwei Nachkommastellen eingeben.",primary:true);  // ↳ Bei ungültiger Eingabe keine stille Rückkehr zum alten Wert.
    }  // ↳ Ende des Pflegefensters.
    TourLimits? tourDraft;  // ↳ Nur der aktuelle Entwurf für Bloom Logistics.
    void TourWindow(TourLimits draft){  // ↳ Persönliche Empfänger und Zeitbedarf von der Preisverhandlung getrennt einstellen.
        var farm=V;var policy=V.Policy("logistics");  // ↳ Vor der Übernahme noch einmal den Hof und die Regel prüfen.
        Box(151,250,447,556,Pine,18);  // ↳ Die Haushalte haben einen eigenen Bereich.
        T("Erlaubte Haushalte",178,296,393,23,Milk,false,true);  // ↳ Nur persönlich belieferte Käufer.
        for(int i=2;i<=5;i++){  // ↳ Vier einzelne Schalter wie für die Kundengebote.
            int actor=i;  // ↳ Die aktuelle Person für diesen Schalter festhalten.
            Toggle("tour.buyer."+actor,177,340+(i-2)*58,394,S.People[actor].Name+" · "+Valley.Occupation(actor),draft.Allows(actor),  // ↳ Die bisher bestätigte Auswahl zeigen.
                allow=>{if(V==farm&&tourDraft!=null)tourDraft=tourDraft.WithBuyer(actor,allow);},  // ↳ Noch keine Freigabeänderung.
                "Aus schließt diese Person von der geplanten Verkaufstour aus.");  // ↳ Regionalen Verkauf separat erklären.
        }  // ↳ Keine fremden Haushalte im Entwurf.
        Hint("Regionalmarkt und anonyme Abnahme bleiben möglich. Für Gespräche am Hofstand gelten die Hofgrenzen in Bloom Market.",178,609,392,Sub,17,24);  // ↳ Keine falsche Zusage einer allgemeinen Verkaufssperre.
        T("Tourgrenzen",651,286,722,25,Ink,false,true);  // ↳ Grenzen für den Auftrag aus der Tagesplanung.
        T("Höchstens Stück",651,360,263,17,Ink);  // ↳ Transportmittel und Wunschmenge wirken gemeinsam.
        RangeField("tour.load","",924,342,499,draft.Units,0,Valley.BarrowLimit,x=>tourDraft=tourDraft! with{Units=x},hint:"Ladegrenze je Tour. Die tatsächliche Tragkraft gilt weiterhin.");  // ↳ Keine größeren Transportmittel voraussetzen.
        T("Höchstens Minuten",651,435,263,17,Ink);  // ↳ Einschließlich Reserve.
        RangeField("tour.time","",924,417,499,draft.Minutes,0,1440,x=>tourDraft=tourDraft! with{Minutes=x},hint:"Geplante Dauer einschließlich Zeitreserve bis zur Rückkehr.");  // ↳ Nur ganze Spielminuten.
        T("Mindesterlös",651,510,263,17,Ink);  // ↳ Gesamtbetrag der Tour.
        bool valid=MeasureField("tour.minimum",924,492,499,draft.Minimum,0,99999,Unit.Euro,x=>tourDraft=tourDraft! with{Minimum=x},"Mindesterlös der ganzen Tour vor Lohn und Kosten.");  // ↳ Unzulässige Centbeträge nicht übernehmen.
        Hint("0 lässt die jeweilige Grenze frei. Die Zeit enthält die Rückkehrreserve. Der Mindesterlös gilt für die ganze Tour vor Kosten.",651,572,763,Ink,18,25);  // ↳ Klare Bedeutung aller drei Grenzwerte.
        Hint("Nur für Tagesplanung → Verkaufstour planen. Eigene Handaufträge und bereits zugesagte Fahrten bleiben bestehen.",651,658,762,Fade,16,22);  // ↳ Unveränderte manuelle Alternative.
        Button(650,750,241,46,"Abbrechen",()=>tourDraft=null);  // ↳ Keinen Wert anwenden.
        Button(900,750,241,46,"Ohne Grenzen",()=>tourDraft=new(),advice:"Erst nach dem Speichern werden die Grenzen aufgehoben.");  // ↳ Nur den Entwurf löschen.
        ConfirmButton(1150,750,278,46,"Grenzen speichern",()=>{  // ↳ Erst Zustimmung ändert die Regel.
            if(farm!=V||tourDraft!=draft||policy!=V.Policy("logistics")||!mindOpen||mindTab!=0||moduleId!="logistics")return;  // ↳ Keine alte Bestätigung nach Hofwechsel.
            if(App.Act(V.ConfigureMind("logistics",policy with{Tour=draft==new TourLimits()?null:draft}))){tourDraft=null;SelectModule("logistics");}  // ↳ Offene Vorschläge verwerfen und erneut rechnen.
        },blocked:valid?null:"Bitte den Mindesterlös in Cent prüfen.",primary:true);  // ↳ Keine Bruchteile eines Cents übernehmen.
    }  // ↳ Keine Lieferung durch das Speichern.
    MarketLimits? marketDraft;  // ↳ Die laufende Eingabe ändert die gültige Freigabe noch nicht.
    static readonly Assistance[] marketModes=[..Complete,Assistance.Recommendation];  // ↳ Die bestehenden fünf Auswahlplätze bleiben unverändert.
    void MarketWindow(MarketLimits draft){  // ↳ Nur der verhandelte Hofstandverkauf hat diese freiwilligen Grenzen.
        var farm=V;var policy=V.Policy("market");var used=V.NegotiatedVolume();  // ↳ Alle Angaben beziehen sich auf den aktuellen Hof.
        Box(151,250,447,556,Pine,18);  // ↳ Geltungsbereich und Herkunft der Beträge neben den Eingaben zeigen.
        T("Verhandelte Verkäufe",178,296,393,23,Milk,false,true);  // ↳ Den Rahmen vom Einkauf und von Verträgen unterscheiden.
        T("Heute bezahlt",178,341,185,16,Sub);T(Euro.Show(used.Today),368,341,206,18,Ochre,false,true,true);  // ↳ Nur tatsächlich übergebene Lieferungen.
        int start=F.Day-(F.Day-1)%7;  // ↳ Kalenderwoche ab dem ersten Spieltag.
        T($"Tag {start} bis {(long)start+6}",178,384,205,16,Sub);T(Euro.Show(used.Week),385,384,189,18,Ochre,false,true,true);  // ↳ Kein Verbrauch durch offene Angebote.
        T("Verhandeln erlauben",178,433,390,21,Milk,false,true);  // ↳ Der Schalter betrifft nur das Gespräch am Stand.
        for(int i=2;i<=5;i++){  // ↳ Die vier Kontakte mit unveränderlicher Zuordnung im Hof.
            int actor=i;  // ↳ Die Eingabe an genau die sichtbare Person binden.
            Toggle("market.buyer."+actor,177,454+(i-2)*48,394,S.People[actor].Name+" · "+Valley.Occupation(actor),draft.Allows(actor),  // ↳ Die Tätigkeit hilft bei gleichen Namen.
                allow=>{if(V==farm&&marketDraft!=null)marketDraft=marketDraft.WithBuyer(actor,allow);},  // ↳ Alle anderen Entwurfswerte erhalten.
                "Nur für Kundengebote → Verhandeln. Aus sperrt Gespräch und Modellfrage. Direkte Gebote bleiben erreichbar.");  // ↳ Kein Verbot für normale Spielhandlungen.
        }  // ↳ Keine Namensdaten an einen Modelldienst übertragen.
        Hint("Nur verhandelte Verkäufe zählen bei Übergabe. Vergessen setzt Beträge nicht zurück. Zusagen bleiben bestehen.",178,675,389,Sub,16,23);  // ↳ Auch beim Sperren keinen laufenden Weg aufheben.
        T("Hofgrenzen",651,286,722,25,Ink,false,true);  // ↳ Die Werte werden erst beim Speichern wirksam.
        bool valid=true;  // ↳ Jede fehlerhafte Eingabe sperrt die gemeinsame Übernahme.
        void Field(string key,int y,string label,decimal amount,decimal max,Action<decimal> change,string tip){  // ↳ Geldbeträge auf Cent genau eingeben.
            T(label,651,y+18,260,17,Ink);  // ↳ Betrag und Beschriftung nebeneinander anordnen.
            valid&=MeasureField("market."+key,924,y,499,amount,0,max,Unit.Euro,change,tip);  // ↳ Die gemeinsame deutsche Maßeingabe verwenden.
        }  // ↳ Alle Eingaben bleiben im Entwurf.
        Field("day",322,"Tagesrahmen",draft.Daily,99999,x=>marketDraft=marketDraft! with{Daily=x},"Maximaler Verkaufswert an einem Tag. Null lässt den Tag frei.");  // ↳ Keine Abbuchung vom Konto.
        Field("week",378,"Wochenrahmen",draft.Weekly,99999,x=>marketDraft=marketDraft! with{Weekly=x},"Verkaufswert pro Kalenderwoche ab Tag eins. Null setzt keine Grenze.");  // ↳ Kein gleitendes Zeitfenster.
        Field("cash",434,"Kasse vor Zusage",draft.Cash,99999,x=>marketDraft=marketDraft! with{Cash=x},"Mindestguthaben vor Zusage ohne den künftigen Erlös.");  // ↳ Tatsächliche verfügbare Kasse prüfen.
        Field("floor",490,"Mindestpreis",draft.Floor,200,x=>marketDraft=marketDraft! with{Floor=x},"Preis je Stück, unabhängig von der Menge.");  // ↳ Kein neuer Preis für bestehende Verträge.
        T("Freier Rest in Stück",651,564,260,17,Ink);  // ↳ Auf die angebotene Ware und Güte beziehen.
        RangeField("market.keep","",924,546,499,draft.Keep,0,999,x=>marketDraft=marketDraft! with{Keep=x},hint:"So viel von der Ware in dieser Güte muss nach der Zusage frei bleiben.");  // ↳ Nur ganze Stücke zulassen.
        T("Preisabweichung",651,620,260,17,Ink);  // ↳ Die Vergleichsbasis unten erläutern.
        RangeField("market.diff","",924,602,499,draft.Deviation,0,100,x=>marketDraft=marketDraft! with{Deviation=x},unit:"%",hint:"Größte Abweichung vom klassischen Stückgebot dieser Runde. 100 schaltet die Grenze ab.");  // ↳ Prozent auf den Preis der aktuellen Runde beziehen.
        Hint("0 € lässt den Betrag frei. Die Abweichung gilt zum klassischen Stückgebot dieser Runde. 0 % erlaubt nur diesen Preis, 100 % lässt ihn frei.",651,678,770,Fade,16,23);  // ↳ Unterschied zwischen Geldgrenze und Preisabstand.
        Button(650,750,241,46,"Abbrechen",()=>marketDraft=null);  // ↳ Bestehende Freigabe unverändert lassen.
        Button(900,750,241,46,"Ohne Grenzen",()=>marketDraft=new(),advice:"Alle Felder zurücksetzen. Erst Speichern hebt die Grenzen auf.");  // ↳ Noch keine Änderung am Hof.
        ConfirmButton(1150,750,278,46,"Grenzen speichern",()=>{  // ↳ Nur ausdrücklich bestätigte Werte übernehmen.
            if(farm!=V||marketDraft!=draft||policy!=V.Policy("market")||!mindOpen||mindTab!=0)return;  // ↳ Eine inzwischen geänderte Auswahl nicht überschreiben.
            if(App.Act(V.ConfigureMind("market",policy with{Limits=draft==new MarketLimits()?null:draft}))){marketDraft=null;SelectModule("market");}  // ↳ Der vorhandene Freigabeweg entwertet alte Angebote.
        },blocked:valid?null:"Bitte die markierte Eingabe berichtigen.",primary:true,advice:"Für künftige Verhandlungszusagen in diesem Hof übernehmen.");  // ↳ Laufende Lieferungen bleiben unverändert.
    }  // ↳ Keine Änderungen an Gerät oder anderen Bereichen.
    void OpenMind(){  // ↳ Definiert die Aktion OpenMind
        careDraft=null;  // ↳ Kein Entwurf aus einer früheren Sitzung oder einem anderen Hof.
        showFarmPrices=false;  // ↳ Bei jedem Einstieg die Standardansicht öffnen.
        tourDraft=null;  // ↳ Nicht gespeicherte Tourgrenzen nur in der aktuellen Ansicht halten.
        mindOpen=true;mindTab=0;forgetPrompt=false;mindQuery="";deviceStatus="";  // ↳ Setzt mindOpen auf true
        marketDraft=null;  // ↳ Ein früherer Hof kann keine Eingaben mitbringen.
        memoryBuyer=contractQuery="";historyPage=0;  // ↳ Keine Abholsuche in einen neuen Hof oder einen anderen Reiter übernehmen.
        CloseSetupPage();draftDevice=Device;SelectModule("market");  // ↳ Setzt draftDevice auf Device
    }  // ↳ Ende von OpenMind
    void SelectModule(string id){  // ↳ Definiert die Aktion SelectModule
        moduleId=id;mindCare=inspection=deskPreview=null;  // ↳ Setzt moduleId auf id
        if(!V.Policy(id).CanRead)return;  // ↳ Beendet den Aufruf, falls !V.Policy(id).CanRead
        foreach(var spec in ActionDirectory.Standard.In(id)){  // ↳ Verarbeitet jedes spec aus ActionDirectory.Standard.In(id)
            if(spec.Right==Authority.Read)inspection=V.Brain.Prepare(new(spec.Id,0));  // ↳ Setzt inspection auf V.Brain.Prepare(new(spec.Id,0)), falls spec.Right==Authority.Read
            if(spec.Id=="botany.nurse"&&V.Policy("health").CanRead&&V.UrgentPlant() is {} plant)mindCare=V.Brain.Prepare(new(spec.Id,0,plant.Id));  // ↳ Kein indirekter Befund über die Beetnummer ohne Diagnosefreigabe.
        }  // ↳ Ende von Schleife über ActionDirectory.Standard.In…
        if(Face(id) is {Action:{Length:>0} action}&&id is not ("botany" or "dynamics"))deskPreview=V.Brain.Prepare(new(action,0));  // ↳ Setzt deskPreview auf V.Brain.Prepare(new(action,0)), falls Face(id) is {Action:{Length:>0}…
    }  // ↳ Ende von SelectModule
    // What a module without a comparison of its own reports about the running day.
    string? LiveNote(string id,ModulePolicy p)=>id switch{  // ↳ LiveNote liefert den passenden Fall für id
        "economy"=>V.DemandToday is {} d?$"Heute gefragt · {Product(d.Item)}. {d.Cause}. Haushalte bieten am Hofstand dafür mehr.":  // ↳ Für "economy" gilt je nach V.DemandToday is {} d entweder $"Heute gefragt ·… oder p.Mode==Assistanc…
            p.Mode==Assistance.Autonomous?"Heute gibt es keine besondere Nachfrage. Morgen entscheidet das Dorf neu.":  // ↳ Verknüpft die Teilausdrücke mit ==
            "Im Modus Täglich automatisch wählt das Dorf jeden Morgen eine gefragte Ware aus Saison, Wetter und Vortagespreisen.",  // ↳ Ergänzt die Deklaration von LiveNote
        "world"=>V.Neighbours.Count==0||p.Mode!=Assistance.Autonomous&&!V.RivalsOn?"Im Modus Täglich automatisch wählen drei Nachbarbetriebe ihre Kulturen selbst und liefern an den Regionalmarkt.":  // ↳ Ohne Betriebe oder ohne Freigabe die Erklärung, sonst der Stand der drei Betriebe, auch wenn sie mit der Börse nach der Kernregel wirtschaften (BP-086.02).
            string.Join("   ·   ",V.Neighbours.Select(f=>Valley.EstateName(f.Id)+" "+(f.Plan is {} plan?$"{Product(plan.Crop)} bis Tag {plan.Due}":f.Answer is {Left:>0}?"lagert":"ruht"))),  // ↳ Zurückgestellte Ware nicht als Brache bezeichnen.
        "relations"=>"Frühere Übergaben, Absagen und Abbrüche beeinflussen weitere Gebote. Nach Ärger kannst du unter Gespräche um eine Aussprache bitten.",  // ↳ Für "relations" gilt "Frühere Übergaben, Absagen und Abbrüche…
        _=>deskPreview is {} t?t.Available?t.State.Condition:t.State.Block+" "+t.State.Next:null};  // ↳ Für _ gilt je nach deskPreview is {} t entweder t.Available?t… oder null
    void IntelligenceWindow(){  // ↳ Definiert die Aktion IntelligenceWindow
        Modal(113,50,1374,800,$"{S.Village}    /    Spielmenü    /    Tag {F.Day}","Bloom Intelligence");  // ↳ Ruft Modal auf
        LinkButton(1179,85,195,44,"Zum Spielmenü",()=>BackFromMind());  // ↳ Ruft LinkButton auf
        string[] tabs=["Bereiche","Lokales Modell","Gespräche","Tagesplanung","Talgeschehen"];  // ↳ Initialisiert tabs mit ["Bereiche","Lokales Modell","Gespräche"…
        for(int i=0;i<tabs.Length;i++){  // ↳ Wiederholt den Schritt, solange i<tabs.Length
            int tab=i;  // ↳ Initialisiert tab mit i
            TabButton(151+i*180,174,170,46,tabs[i],()=>OpenMindTab(tab),mindTab==tab);  // ↳ Ruft TabButton auf
        }  // ↳ Ende von Zählschleife
        T(Device.Enabled?"Lokal   ·   "+Device.Name:"Klassisch   ·   lokales Modell aus",1060,195,382,17,Green,false,true,true);  // ↳ Ruft T auf
        if(mindTab==1)DeviceWindow();  // ↳ Ruft DeviceWindow auf, falls mindTab==1
        else if(mindTab==2)MemoryWindow();  // ↳ Sonst gilt die Bedingung mindTab==2
        else if(mindTab==3)DayWindow();  // ↳ Sonst gilt die Bedingung mindTab==3
        else if(mindTab==4)PulseWindow();  // ↳ Sonst gilt die Bedingung mindTab==4
        else ModuleWindow();  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von IntelligenceWindow
    void OpenMindTab(int tab){  // ↳ Definiert die Aktion OpenMindTab
        careDraft=null;  // ↳ Verlassen der Seite ist keine Bestätigung.
        showFarmPrices=false;  // ↳ Beim Reiterwechsel mit dem Protokoll beginnen.
        tourDraft=null;  // ↳ Nicht gespeicherte Tourgrenzen nur in der aktuellen Ansicht halten.
        marketDraft=null;  // ↳ Beim Verlassen des Profils unbestätigte Eingaben verwerfen.
        if(mindTab==tab)return;  // ↳ Ein weiterer Klick auf den offenen Reiter erhält laufende Prüfungen und eigene Planentscheidungen.
        CloseSetupPage();devicePerformance=false;  // ↳ Nach einem echten Hauptwechsel beginnt das Gerätefenster wieder bei der Verbindung.
        StopBenchmark();  // ↳ Verwirft die Messung beim Tabwechsel.
        ClearPlanner();ForgetAmends();mindTab=tab;forgetPrompt=false;forgetHabit="";  // ↳ Ruft ClearPlanner auf
        memoryBuyer=contractQuery="";historyPage=0;  // ↳ Keine Abholsuche in einen neuen Hof oder einen anderen Reiter übernehmen.
    }  // ↳ Ende von OpenMindTab
    void ModuleWindow(){  // ↳ Definiert die Aktion ModuleWindow
        if(careDraft is {} care){CareLimitWindow(care);return;}  // ↳ Keine verdeckten Bereichsschalter unter dem Entwurf.
        if(tourDraft is {} limits){TourWindow(limits);return;}  // ↳ Bevor die Bereichsauswahl wieder bedienbar ist zuerst den Entwurf abschließen.
        if(marketDraft is {} draft){MarketWindow(draft);return;}  // ↳ Das Profil ersetzt nur während der Bearbeitung die Bereichsliste.
        var modules=BloomDirectory.List.Where(m=>string.Join(" ",m.Id,m.Name,m.Purpose,m.Inputs,m.Decision).Contains(mindQuery,StringComparison.OrdinalIgnoreCase)).ToArray();  // ↳ Initialisiert modules mit ein Array aus BloomDirectory.List.Where(m=>string.Join("…
        Box(150,249,466,562,Pine,17);  // ↳ Ruft Box auf
        T("Zuständigkeiten",175,285,401,23,Milk,false,true);  // ↳ Zeichnet den Text „Zuständigkeiten“
        SearchField("mind.query",175,320,415,mindQuery,q=>{mindQuery=q;}, "Suchen, z. B. Wasser oder Personal");  // ↳ Ruft SearchField auf
        if(modules.Length==0){T("Kein Treffer. Suche kürzen.",175,417,410,18,Sub);return;}  // ↳ Führt den Zweig aus, wenn modules.Length==0
        int index=Array.FindIndex(modules,m=>m.Id==moduleId);  // ↳ Initialisiert index mit Array.FindIndex(modules,m=>m.Id==moduleId)
        if(index<0){SelectModule(modules[0].Id);index=0;}  // ↳ Führt den Zweig aus, wenn index<0
        Choice("mind.module",175,383,415,modules.Select(m=>m.Name).ToArray(),index,i=>SelectModule(modules[i].Id),"Bereich auswählen. Vorbereitete Bereiche sind gekennzeichnet.");  // ↳ Ruft Choice auf
        var m=modules[index];  // ↳ Initialisiert m mit modules[index]
        T($"System {m.System:00}   ·   {modules.Length} Treffer",175,462,405,16,Sub);  // ↳ Ruft T auf
        Hint(m.Purpose+".",175,507,404,Milk,20,26);  // ↳ Ruft Hint auf
        Hint("Grundlage · "+m.Inputs+".",175,592,396,Sub,17,24);  // ↳ Ruft Hint auf
        Hint("Grenze · "+m.Boundary+".",175,685,396,Sub,17,24);  // ↳ Ruft Hint auf
        var p=V.Policy(moduleId);  // ↳ Initialisiert p mit V.Policy(moduleId)
        var face=Face(m.Id);  // ↳ Initialisiert face mit Face(m.Id)
        bool market=m.Id=="market",linked=m.Id=="households",daily=face.Modes==EveryDay;  // ↳ Legt market, linked, daily vom Typ bool an
        bool active=linked||ActionDirectory.Standard.In(m.Id).Count>0;  // ↳ Initialisiert active mit linked||ActionDirectory.Standard.In(m.Id)…
        string badge=!active?"Vorbereitet":linked?"Mit dem Hofstand verknüpft":daily?"Entscheidet täglich selbst":face.Budget?"Aktion verfügbar":"Auskunft";  // ↳ Initialisiert badge mit je nach !active entweder "Vorbereitet" oder linked?"Mit dem…
        T(m.Name,662,278,487,29,Ink,false,true);  // ↳ Ruft T auf
        if(!market)T(badge,1154,278,282,17,Green,false,true,true);  // ↳ Im Markt belegt die Rückkehr zu den Standardrechten diesen Platz.
        if(!active){  // ↳ Führt den Zweig aus, wenn !active
            Hint($"Vorgesehen · {m.Decision}. Hier gibt es bislang keinen eigenen KI-Zugriff. Die normale Spielfunktion bleibt davon unberührt.",662,355,739,Ink,20,29);  // ↳ Ruft Hint auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung !active
        void Set(ModulePolicy policy){  // ↳ Definiert die lokale Funktion Set
            if(V.ConfigureMind(m.Id,policy).Ok){  // ↳ Erst die tatsächlich wirksame Änderung kann eine Gartenfreigabe zurücknehmen.
                var current=V.Policy(m.Id);  // ↳ Die Rechte des gespeicherten Bereichs gelten auch für den Fristvermerk.
                if(current.Mode<Assistance.Analysis||current.Permission<Authority.Propose)missedGardenLimits.Remove(m.Id);  // ↳ Eine abgeschaltete Hilfe gibt keinen Hinweis mehr auf ihre frühere Frist.
                App.RememberGarden();SelectModule(m.Id);  // ↳ Aktualisiert wie bisher die Auswahl und den Hof.
            }  // ↳ Ende der Freigabeänderung.
        }  // ↳ Ende von Set
        string[] modes=face.Modes.Select(x=>x switch{Assistance.Off=>"Aus",Assistance.Classic=>"Klassisch",Assistance.Analysis=>"Analyse",  // ↳ Initialisiert modes mit ein Array aus face.Modes.Select(x=>x switch{Assistance…
            Assistance.Decision=>"Entscheidung",Assistance.Recommendation=>"Empfehlung",_=>market?"Autonom mit Preisgrenze":"Täglich automatisch"}).ToArray();  // ↳ Auskunft mit konkretem Preisvorschlag getrennt anzeigen.
        T("Modus",662,337,205,17,Fade);  // ↳ Zeichnet den Text „Modus“
        // A stored mode that this module does not offer shows as the nearest lower one.
        Choice("mind.mode",882,318,548,modes,Math.Max(0,Array.FindLastIndex(face.Modes,x=>x<=p.Mode)),  // ↳ Ruft Choice auf
            i=>Set(p with{Mode=face.Modes[i]}),"Aus betrifft nur diese Unterstützung. Verbindliche Spielregeln gelten immer.");  // ↳ Übergibt i=>Set(p with{Mode=face.Modes[i]})
        if(linked||!p.CanRead){  // ↳ Führt den Zweig aus, wenn linked||!p.CanRead
            Hint(!p.CanRead?"Diesen Bereich einschalten, um seine Unterstützung zu nutzen.":"Einzelne Haushalte handeln am eigenen Hofstand über freie Ware.",662,401,723,Ink,20,29);  // ↳ Ruft Hint auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung linked||!p.CanRead
        if(face.Rights){  // ↳ Führt den Zweig aus, wenn face.Rights
            T("Freigabe",662,397,188,17,Fade);  // ↳ Zeichnet den Text „Freigabe“
            string right=daily||m.Id=="dynamics"&&p.Mode==Assistance.Autonomous?"Tagesentscheid erlauben":m.Id=="advisor"?"Hinweis nach Zustimmung öffnen":"Auftrag nach Zustimmung";  // ↳ Ein Hinweis ist kein Arbeitsauftrag.
            Choice("mind.right",882,378,548,["Nur lesen","Vorschläge",right],(int)p.Permission,  // ↳ Nur die dritte Freigabe erlaubt die bewusste Übernahme.
                i=>Set(p with{Permission=(Authority)i}),daily?"Ohne Auftragsfreigabe ruht die tägliche Entscheidung.":  // ↳ Die Tagesfreigabe darf keine Einzelbestätigung versprechen.
                    m.Id=="advisor"?"Du öffnest den Hinweis selbst. Mit aktivem Gedächtnis merkt sich der Hofrat deine Wahl. Es beginnt keine Arbeit.":  // ↳ Gedächtnis und Arbeitsbuchung unterscheiden.
                    m.Id=="relations"?"Nur mit Auftragsfreigabe kann die Aussprache das Vertrauen ändern.":"Für einen Arbeitsauftrag müssen der Bereich und Bloom Logistics zustimmen.");  // ↳ Das Änderungsrecht der Aussprache erläutern.
        }  // ↳ Ende von Bedingung face.Rights
        else if(m.Id is "creative" or "priority"){  // ↳ Vorschläge zur Gestaltung und zum ersten Schritt separat freigeben.
            T("Freigabe",662,397,188,17,Fade);  // ↳ Dieselbe Zeile wie bei den anderen Bereichen nutzen.
            Choice("mind.right",882,378,548,["Nur lesen","Vorschläge"],p.Permission==Authority.Read?0:1,  // ↳ Frühere Auftragsrechte gelten hier höchstens als Vorschlagsrecht.
                i=>Set(p with{Permission=(Authority)i}),m.Id=="priority"?"Ab Analyse darf das lokale Modell den ersten Schritt der Morgenrunde vorziehen. Du kannst jederzeit umsortieren.":  // ↳ Empfehlungen können keinen Auftrag starten.
                "Ab Analyse mit lokalem Modell unter Karte → Ortsentwicklung → Namen. Erst deine Bestätigung übernimmt den Vorschlag.");  // ↳ Der Ortsname bleibt bis zur Bestätigung unverändert.
        }  // ↳ Keine autonome Gestaltung anbieten.
        int[] times=[5,15,60,180];  // ↳ Initialisiert times mit [5,15,60,180]
        if(!face.Budget){  // ↳ Führt den Zweig aus, wenn !face.Budget
            T("Mindestabstand",662,457,212,17,Fade);  // ↳ Zeichnet den Text „Mindestabstand“
            Choice("mind.interval",882,438,548,times.Select(x=>x+" Spielminuten").ToArray(),Array.IndexOf(times,p.Interval),  // ↳ Ruft Choice auf
                i=>Set(p with{Interval=times[i]}),"Mindestabstand für automatische Berichte ab Analyse bei passenden Ereignissen.");  // ↳ Übergibt i=>Set(p with{Interval=times[i]})
        }else{  // ↳ Ende von Bedingung !face.Budget
            T("Modellbudget",662,457,212,17,Fade);  // ↳ Zeichnet den Text „Modellbudget“
            Choice("mind.tier",882,438,548,["Klein · 320","Ausgewogen · 512","Detailliert · 768"],(int)p.Tier,i=>Set(p with{Tier=(ModelTier)i}),"Obergrenze des Kontextbudgets, bei Last reduziert.");  // ↳ Ruft Choice auf
        }  // ↳ Ende von Alternativzweig
        if(m.Id=="world")Toggle("world.price",662,497,756,"Eigene Preisgrenzen der Nachbarhöfe",p.PricePlans,  // ↳ Freiwillige Änderung nur für neu geplante Kulturen.
            enable=>Set(p with{PricePlans=enable}),"Ab dem nächsten Anbau im Tagesbetrieb. Zu niedrige Gebote können die Lieferung um höchstens zwei aktive Tage verschieben.");  // ↳ Alte Pläne bleiben bestehen.
        if(m.Id=="botany")Button(1050,493,382,46,"Pflegegrenzen",()=>careDraft=p.Care??new(),advice:"Liter und geplante Minuten für Pflegewege der Tagesplanung festlegen.");  // ↳ Rechts neben der optionalen Kurzpflege.
        if(m.Id=="logistics")Button(662,493,366,46,"Tourgrenzen",()=>tourDraft=p.Tour??new(),advice:"Empfänger, Menge, Mindesterlös und verfügbare Zeit für die Tagesplanung wählen.");  // ↳ Vor der Auswahl sind noch keine Waren gebunden.
        if(market)RangeField("mind.strength","Intensität",662,497,768,p.Strength,1,3,i=>Set(p with{Strength=i}),hint:"Stärkere Reaktion auf Vorgeschichte und Verhandlungsrunden.");  // ↳ Ruft RangeField auf, falls market
        Box(659,560,776,159,new("e4eee7"),15);  // ↳ Ruft Box auf
        string live=LiveNote(m.Id,p)??inspection?.State.Condition??"Handel → Kundengebote → Verhandeln. Dort wählst du einen Haushalt und kannst zwei Gegenangebote machen.";  // ↳ Initialisiert live mit LiveNote(m.Id,p) oder ersatzweise inspection?.State…
        Hint(live,681,595,726,Ink,19,26);  // ↳ Ruft Hint auf
        string tip=market?p.Mode switch{  // ↳ Initialisiert tip mit je nach market entweder p.Mode switch{… oder daily?(p.Mode=…
            Assistance.Classic=>"Preis und Gespräch folgen den klassischen Regeln.",  // ↳ Für Assistance.Classic gilt "Preis und Gespräch folgen den klassischen…
            Assistance.Analysis=>"Das Modell darf beraten. Über diesen Dialog ist keine Zusage möglich.",  // ↳ Für Assistance.Analysis gilt "Das Modell darf beraten. Über diesen…
            Assistance.Recommendation=>"Du kannst einen geprüften Gegenpreis ausprobieren. Hier gibt es keine Zusage oder Absage.",  // ↳ Eine Empfehlung löst keinen Auftrag aus.
            Assistance.Autonomous=>"Eine einmalige Preisfreigabe muss auch deine gespeicherten Hofgrenzen einhalten.",  // ↳ Kein Umgehen der Regeln über den zweiten Knopf.
            _=>"Das Modell darf ein geprüftes Gebot wählen. Du bestätigst die Lieferung."}:  // ↳ Für _ gilt "Das Modell darf ein geprüftes Gebot…
            m.Id=="world"&&p.PricePlans?"Bei täglicher Freigabe gelten ab dem nächsten Anbau eigene Mindestpreise. Unter Talgeschehen siehst du die Preisversuche.":  // ↳ Sichtbarer Zugang zum Ergebnis.
            daily?(p.Mode==Assistance.Autonomous?"Der Kern entscheidet am Morgen. Ein freigegebenes lokales Modell darf einmal am Tag ändern.":  // ↳ Ergänzt den Wert für tip
                "Klassisch zeigt nur, was zur Wahl stünde. Nichts davon wirkt auf das Spiel."):  // ↳ Ergänzt den Wert für tip
            m.Id=="dynamics"&&p.Mode==Assistance.Autonomous?p.CanOrder?"Am Morgen höchstens eine automatische Modellfrage. Ein bestätigtes Tagesziel bleibt auch nach dem Laden erhalten.":"Ohne Tagesfreigabe ruht die automatische Dorfplanung." :  // ↳ Eine spätere eigene Planung ist davon unabhängig.
            m.Id=="botany"&&p.Care!=null?"Pflegeweg · "+p.Care.Caption()+". Manuelle Morgenrunde unabhängig.":  // ↳ Die gespeicherte Grenze im normalen Bereich anzeigen.
            m.Id=="health"?"Aus sperrt Sprechstunde und Kurzpflege. Der lokale Einzelrat bleibt für Standort und Wasser verfügbar.":  // ↳ Die Zuständigkeit für die Befunde von der normalen Pflege abgrenzen.
            m.Id=="priority"?"Morgenrunde · Bei mehreren Schritten darf das Modell ab Analyse mit Vorschlagsrecht einen Schritt vorziehen. Du startest die Runde selbst.":  // ↳ Die Wirkung ist eine veränderbare Reihenfolge.
            m.Id=="advisor"?!p.CanOrder?"Zum Öffnen eines Hinweises brauchst du die Freigabe im Modus Klassisch oder Entscheidung.":"Erst mit deiner Wahl öffnet sich der Hinweis. Es beginnt keine Arbeit.":  // ↳ Freigabe im Tagesplan erläutern.
            m.Id=="relations"?!p.CanOrder?"Für die Aussprache brauchst du einen Auftrag im Modus Klassisch oder Entscheidung.":p.Mode>=Assistance.Decision?"Ein freigegebenes lokales Modell darf für den Haushalt antworten.":"Der Haushalt antwortet nach festen Regeln.":  // ↳ Zugriffsgrenze vor Modelloption erklären.
            V.Brain.Notice(m.Id) is {} n?"Letzter Bericht · "+n:m.Decision+".";  // ↳ Ruft V.Brain.Notice mit m.Id auf
        Hint(tip,681,664,720,Green,16,22);  // ↳ Ruft Hint auf
        // Liegt ein Pflegevorschlag zur Bestätigung vor, ist er die Haupthandlung.
        if(market)Button(662,749,366,46,"Zum Handel",()=>App.Open("shop"),mindCare==null);  // ↳ Bietet „Zum Handel“ als Aktion an, falls market
        else if(face.Go!="")Button(662,749,366,46,face.Go,()=>{  // ↳ Sonst gilt die Bedingung face.Go!=""
            OpenMindTab(face.Tab);  // ↳ Ruft OpenMindTab mit face.Tab auf
            if(face.Action!="")PlanDecision(face.Action);  // ↳ Ruft PlanDecision mit face.Action auf, falls face.Action!=""
        },mindCare==null);  // ↳ Ende von anonyme Funktion
        if(mindCare is {} ticket)ConfirmButton(662,493,366,46,"Beet "+ticket.Ask.Site+" pflegen",()=>{  // ↳ Ruft ConfirmButton auf, falls mindCare is {} ticket
            if(App.Act(V.Brain.Commit(ticket,ticket.Selected))){App.Open("");View.Track(V.Player);}  // ↳ Führt den Zweig aus, wenn App.Act(V.Brain.Commit(ticket,ticket…
        },blocked:!p.CanOrder?"Nur Auskunft. Modus und Rechte prüfen.":ticket.Available?null:ticket.State.Block,  // ↳ Ende von anonyme Funktion
          advice:ticket.State.Condition+" "+ticket.Spec.Cost,primary:true);  // ↳ Übergibt ticket.State.Condition+" "+ticket.Spec…
        if(market)Button(1050,749,382,46,"Hofgrenzen",()=>marketDraft=p.Limits??new(),advice:"Tages- und Wochenrahmen, Stückpreis, Kasse und freien Bestand prüfen.");  // ↳ Alle bestätigten Grenzwerte sind über das Profil erreichbar.
        else Button(1050,749,382,46,"Bereich zurücksetzen",()=>Set(new(){Tour=p.Tour,Care=p.Care}),advice:"Modus und Rechte zurücksetzen. Gespeicherte Tour- und Pflegegrenzen bleiben bestehen.");  // ↳ Ein Wechsel des Modus darf die Grenzen nicht still aufheben.
        if(market)LinkButton(1150,254,280,45,"Bereich zurücksetzen",()=>Set(new(){Limits=p.Limits}),advice:"Modus und Rechte zurücksetzen. Gespeicherte Hofgrenzen bleiben bestehen.");  // ↳ Ein einfacher Reset darf die Sicherung nicht aufheben.
    }  // ↳ Ende von ModuleWindow
}  // ↳ Ende von Hud
