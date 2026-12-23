using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal bool StationPower;  // ↳ Der Reiter gehört zum geöffneten Fenster, nicht zum gespeicherten Bewässerungsprogramm.
    internal StationDraft? Station;  // ↳ Legt Station vom Typ StationDraft? an
    internal void StartBuilding(string kind){  // ↳ Direkte Bauaufträge benutzen dieselbe Platzierungsart wie die Bauliste.
        Plan=kind;  // ↳ Der neue Gegenstand bestimmt, ob eine freie Lage möglich ist.
        SwitchTool("build");  // ↳ Setzt Drehung, Vorschau und Lage gemeinsam zurück.
    }
    internal bool EmptyPrompt;  // ↳ Legt EmptyPrompt vom Typ bool an
    internal IReadOnlyList<Bulletin> News=>V.Notices;  // ↳ News liefert V.Notices
    internal bool EvaluateCourse(){  // ↳ Definiert EvaluateCourse mit Rückgabetyp bool
        if(!V.CheckLesson())return false;  // ↳ Liefert false, falls !V.CheckLesson()
        dirty=true;  // ↳ Setzt dirty auf true
        return true;  // ↳ Liefert true
    }  // ↳ Ende von EvaluateCourse
    internal void GuidanceChanged()=>dirty=true;  // ↳ GuidanceChanged liefert dirty=true
    internal void UpdateGuidance(Action edit){edit();GuidanceChanged();}  // ↳ Definiert die Aktion UpdateGuidance
    // A refused action, a warning, a discovery or distinction and plain news each have their own short signal.
    void Chime(BulletinKind kind,bool refused=false){  // ↳ Definiert die Aktion Chime
        if(Sound&&!Desk.Quiet&&!Testing&&V.S.Guide?.Chime!=false)Audio.Signal(Tone(kind,refused));  // ↳ Ruft Audio.Signal mit Tone(kind,refused) auf, falls Sound&&!Desk.Quiet&&!Testing&&V.S.Guide?…
    }  // ↳ Ende von Chime
    internal static string Tone(BulletinKind kind,bool refused=false)=>refused?"deny":kind switch{  // ↳ Tone liefert je nach refused entweder "deny" oder kind switch{…
        BulletinKind.Warning=>"warn",BulletinKind.Discovery or BulletinKind.Honour=>"done",_=>"notice"};  // ↳ Für BulletinKind.Warning gilt "warn"
    internal void Report(string text,bool warning,int id){  // ↳ Definiert die Aktion Report
        if(!loaded)return;  // ↳ Beendet den Aufruf, falls !loaded
        if(!warning&&(text.StartsWith("Bezahlt ·")||text.Contains("am Fachmarkt.")||text.StartsWith("Einkauf eingelagert")||text.Contains("Stück verladen ·")||  // ↳ Führt den Zweig aus, wenn !warning&&(text.StartsWith("Bezahlt ·"…
            text.Contains(" war zuerst am Regal ·")||text.Contains(" hat im Fachmarkt ")||text.StartsWith("Kasse besetzt ·")||  // ↳ Sucht " war zuerst am Regal ·" in text
            text.Contains(" wartet nicht länger und geht ohne Einkauf"))){  // ↳ Sucht " wartet nicht länger und geht… in text
            // Die Bezahlung hat der Spieler selbst ausgelöst und als Einblendung gesehen. Verladen und Einlagern kommen später dazu.
            V.AddNotice(text,BulletinKind.Market,V.Market.Id,"supplies",read:text.StartsWith("Bezahlt ·"));return;  // ↳ Ruft V.AddNotice auf
        }  // ↳ Ende von Bedingung !warning&&(text.StartsWith…
        // Eigene Aufträge und abgelehnte Klicks standen schon in der Einblendung. Ungelesen bleibt nur, was neu dazukommt.
        if(V.AddNotice(text,warning?BulletinKind.Warning:BulletinKind.Farm,id,read:true)&&warning)Chime(BulletinKind.Warning,true);  // ↳ Ruft Chime auf, falls V.AddNotice(text,warning?BulletinKind…
    }  // ↳ Ende von Report
    void ObserveHof(){  // ↳ Definiert die Aktion ObserveHof
        var item=V.Observe();  // ↳ Initialisiert item mit V.Observe()
        if(item!=null)Ui.Announce(item);  // ↳ Ruft Ui.Announce mit item auf, falls item!=null
        var staff=V.NewStaffWarnings();  // ↳ Initialisiert staff mit V.NewStaffWarnings()
        foreach(var note in staff)Ui.Present(note);  // ↳ Verarbeitet jedes note aus staff
        if(V.CarterNews is {} cart)Ui.Present(cart);  // ↳ Die Rückkehr des Fuhrmanns kommt einmal als Karte (BP-012.07), Present übergeht schon gezeigte Meldungen.
        if(item!=null)Chime(item.Kind);else if(staff.Count>0)Chime(BulletinKind.Warning);  // ↳ Ruft Chime mit item.Kind auf, falls item!=null
    }  // ↳ Ende von ObserveHof
    internal (Site Table,int Number,string Previous)? GardenMove {get;private set;}  // ↳ Die Vorschau hält genau eine Tischzuordnung, ohne freien Platz oder Geld zu buchen.
    (Site Table,(int Revision,int Part,int Orders,int Help,TaskOrder? First) Stamp,Result Check)? tableReturn;  // ↳ Merkt genau eine Rückkehrprüfung für die aktuelle Karte.
    internal Result TableReturn(Site table,int part){  // ↳ Den freien Luftraum über dem Tisch nicht bei jedem Bild neu durchsuchen.
        var stamp=(V.Revision,part,V.Player.Jobs.Count,V.Helper.Jobs.Count,V.Player.Jobs.FirstOrDefault());  // ↳ Auch eine Pause oder ein neuer Arbeitsauftrag kann die Rückkehr sperren.
        if(tableReturn is {} saved&&ReferenceEquals(saved.Table,table)&&saved.Stamp==stamp)return saved.Check;  // ↳ Nur für dasselbe Stück derselben unveränderten Terrasse wiederverwenden.
        var result=V.SurveyGardenFurniture(table,part,null);  // ↳ Die Anzeige fragt den Kern nach dem Platz am Tisch.
        tableReturn=(table,stamp,result);return result;  // ↳ Beim Klick prüft der Kern unabhängig davon noch einmal.
    }  // ↳ Ende der Vorschau für die Rückkehr.
    internal void BeginGardenMove(Site table,int number){  // ↳ Startet die bekannte freie Bauvorschau für einen vorhandenen Stuhl.
        if(Panel!="info"||TerracePart!=number||!ChairFinish.Piece(number)||!ReferenceEquals(Target,table)||table is not {Kind:"terrace",Owner:0})return;  // ↳ Auch der Schirm kann nur von der aktiven Einzelkarte seiner eigenen Terrasse aus versetzt werden.
        var actual=V.FurnitureLocation(table,number);  // ↳ Beim erneuten Versetzen beginnt der Griff auf dem aktuellen Standort.
        string previous=Plan;SwitchTool("build");  // ↳ Schließt die Karte und verwirft einen vorherigen Bearbeitungszustand.
        GardenMove=(table,number,previous);Plan=ChairFinish.Kind(number);Pivot=new FinePoint(50,50);  // ↳ Für den Schirm gilt der Mastmittelpunkt, für den Stuhl die Sitzmitte.
        if(actual.Kind==Plan){Anchor=actual.At;Pivot=actual.Pivot;PlanTurn=actual.Dir;Fine=actual.Skew;}  // ↳ Am freien Standort beginnen Stuhl und Schirm mit ihrem bisherigen Winkel und Mittelpunkt.
        SitePreviewPending=false;NoteTime=0;RefreshSite();  // ↳ Bis zum Klick auf die Wiese bleibt der Platz am Tisch unverändert.
    }  // ↳ Ende der kostenlosen Vorschau.
    internal void BackToPiece(){  // ↳ Nach Abbruch und erfolgreichem Stellen führt derselbe Weg zur Einzelkarte.
        if(GardenMove is not {} seat)return;  // ↳ Ein zweiter Klick darf kein anderes Werkzeug schließen.
        if(V.By(seat.Table.Id) is {Kind:"terrace",Owner:0})InspectPiece(seat.Table.Id,seat.Number,false);  // ↳ Nach dem Stellen zählt der aktuelle Zustand der Terrasse.
        else Open("");  // ↳ Eine entfernte Terrasse besitzt keine bearbeitbare Karte mehr.
    }  // ↳ Ende des Rückwegs.
    internal int TerracePart=-1;  // ↳ Die Hofansicht merkt nur die gerade geöffnete Einzelkarte.
    internal void InspectPiece(int id,int part,bool focus){  // ↳ Eine echte Sitzgelegenheit oder den Schirm derselben Terrasse öffnen.
        if(!ChairFinish.Piece(part)||V.By(id) is not {Owner:0,Kind:"terrace"} site){  // ↳ Bei einem alten Treffer niemals auf ein anderes Objekt ausweichen.
            Tell("Wähle ein Möbelstück deiner Terrasse.");return;  // ↳ Die vorhandene Auswahl bleibt unangetastet.
        }  // ↳ Ende der Zielprüfung.
        if(site.ChairColours.InStore(part)){Inspect(id,false);TerracePart=part;return;}  // ↳ Die Karte bleibt erreichbar, die Kamera behält den Hof im Blick.
        if(Ui.CarryChairSample(site,part)&&(Target!=site||part>=ChairFinish.Table||!site.ChairColours.OnDeck(1)||!site.ChairColours.OnDeck(2)))focus=true;  // ↳ Nach dem Schließen der Ursprungsvorschau bleibt der angeklickte entfernte Sitz im Bild.
        Inspect(id,false);TerracePart=part;  // ↳ Erst nach dem Öffnen das einzelne Möbelstück auswählen.
        if(!focus)return;  // ↳ Ein einfacher Klick lässt die Kamera stehen.
        var centre=WorldView.PieceCentre(V.FurnitureLocation(site,part),part);  // ↳ Die Kamera folgt dem tatsächlichen Möbel, auch wenn die anderen Teile längst im Garten stehen.
        World.Focus(centre,5);World.Pitch=part==ChairFinish.Parasol?.87f:.53f;  // ↳ Den Schirm von oben und den Stuhl von der Seite zeigen.
    }  // ↳ Ende der gezielten Möbelauswahl.
    internal void Inspect(int id,bool focus){  // ↳ Definiert die Aktion Inspect
        if(V.By(id) is not {} b){Tell("Dieses Objekt ist nicht mehr vorhanden.");return;}  // ↳ Führt den Zweig aus, wenn V.By(id) is not {} b
        if(b is {Kind:Pasture.Kind,Owner:0}){Open("flock");Selected=id;TerracePart=-1;if(focus)Focus(b);return;}  // ↳ Ein Klick auf den eigenen Offenstall öffnet die Tierhaltung, Versetzen und Abbau erreicht man von dort.
        if(ChairFinish.Linked(b.Kind)){  // ↳ Die freie Objektkennung führt zu ihrem Teil am ursprünglichen Tisch.
            if(V.FurnitureOwner(id) is {} seat)InspectPiece(seat.Table.Id,seat.Number,focus);  // ↳ Farbe, Kennzeichen und Pausenplatz gehören weiter zum selben Teil.
            else Tell("Wähle das Möbel erneut.");  // ↳ Bei fehlender Zuordnung keine fremde Einzelkarte öffnen.
            return;  // ↳ Die allgemeine Gebäudekarte bleibt geschlossen.
        }  // ↳ Ende der Zuordnung.
        if(b is {Kind:Smokery.Kind,Owner:0}){Open("fishery");Selected=id;TerracePart=-1;if(focus)Focus(b);return;}  // ↳ Ein Klick auf die eigene Räucherkammer öffnet ihr Fenster (BP-047.13), Versetzen und Abbau über die Gebäudekarte.
        if(b is {Kind:"hive",Owner:0}){Open("flock");Selected=id;TerracePart=-1;if(focus)Focus(b);return;}  // ↳ Ein Klick auf den eigenen Bienenstand öffnet das Fenster der Imkerei, die Gebäudekarte erreicht man von dort.
        Open("info");Selected=id;TerracePart=-1;  // ↳ Beim normalen Öffnen ist wieder das ganze Objekt ausgewählt.
        if(focus)Focus(b);  // ↳ Ruft Focus mit b auf, falls focus
    }  // ↳ Ende von Inspect
    internal void StartMenu(string menu){  // ↳ Definiert die Aktion StartMenu
        if(menu==Panel){Open("");return;}  // ↳ Führt den Zweig aus, wenn menu==Panel
        if(menu=="build")SwitchTool("build");  // ↳ Ruft SwitchTool mit "build" auf, falls menu=="build"
        else if(menu=="garden")SwitchTool("hoe");  // ↳ Sonst gilt die Bedingung menu=="garden"
        else if(menu=="staff")Ui.OpenStaff();  // ↳ Sonst gilt die Bedingung menu=="staff"
        else Open(menu);  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von StartMenu
}  // ↳ Ende von Main

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int notices,newsPage,stockPage,stockOrder;  // ↳ Legt notices, newsPage, stockPage, stockOrder vom Typ int an
    string stockFilter="";  // ↳ Initialisiert stockFilter mit ""
    void Pager(int count,int page,int size,Action<int> change,int y=637){  // ↳ Definiert die Aktion Pager
        int pages=Math.Max(1,(count+size-1)/size);  // ↳ Initialisiert pages mit den größeren Wert aus (1,(count+size-1)/size)
        PageButton(Left,y,95,38,"Zurück",()=>change(page-1),  // ↳ Ruft PageButton auf
            blocked:(page>0)?null:"Du bist am Anfang der Liste.",size:16);  // ↳ Übergibt (page>0)?null:"Du bist am Anfang der Liste…
        T($"{page+1} / {pages}",Left+99,y+19,148,17,Ink,true);  // ↳ Ruft T auf
        PageButton(Left+252,y,95,38,"Weiter",()=>change(page+1),  // ↳ Ruft PageButton auf
            blocked:(page+1<pages)?null:"Es gibt keine weiteren Einträge.",size:16);  // ↳ Übergibt (page+1<pages)?null:"Es gibt keine…
    }  // ↳ Ende von Pager
    internal StationEstimate? PumpView {get;private set;}  // ↳ Karte und Seitenfenster teilen die Prognose des aktuellen Bildes.
    void PumpCooling(StationDraft plan){  // ↳ Öffnet die Kühltechnik, ohne den noch nicht bestätigten Wasserplan zu übernehmen.
        var farm=V;var previous=App.ResumeDraft;  // ↳ Merkt den Hof und die vor dem Wechsel verfügbare Rückkehr.
        int site=V.Cold(plan.BatterySite)?.Battery!=null?plan.BatterySite:S.Sites.Where(s=>s.Owner==0&&s.Kind=="shed"&&V.Cold(s.Id)!=null)  // ↳ Öffnet den zugeordneten Speicher oder sucht einen geeigneten Schuppen.
            .OrderByDescending(s=>V.Cold(s.Id)?.Battery!=null).ThenBy(s=>s.Id).Select(s=>s.Id).FirstOrDefault();  // ↳ Bevorzugt vorhandene Speicher, ohne die Zuordnung im Entwurf zu ändern.
        OpenFreight(1,site);SelectCold(1);  // ↳ Zeigt direkt den Solarstrom oder bei fehlender Zelle den Einbau.
        detailReturn=(farm,"Zur Regenstation",()=>{  // ↳ Die Kopfleiste der Kühltechnik führt zur Auswahl zurück.
            if(V!=farm||V.Pump?.Id!=plan.Site){App.Tell("Diese Regenstation ist nicht mehr vorhanden.");return;}  // ↳ Überträgt einen Entwurf niemals auf eine neue Station.
            App.Open("station");App.Station=plan;App.StationPower=true;  // ↳ Der alte Entwurf trifft bei der nächsten Anzeige auf die aktuelle Ladung.
            App.ResumeDraft=previous;  // ↳ Verhindert nach der Rückkehr einen zweiten veralteten Entwurf über Strg und Y.
        });  // ↳ Nur der direkte Rückweg übernimmt den Entwurf.
    }  // ↳ Ende des Abstechers zur Kühltechnik.
    void PumpSolar(StationDraft plan,StationEstimate estimate){  // ↳ Wählt genau einen vorhandenen Solarspeicher und schützt dessen Mindestreserve.
        var ids=S.Sites.Where(s=>s.Owner==0&&s.Kind=="shed"&&V.Cold(s.Id)?.Battery!=null).Select(s=>s.Id).Order().Prepend(0).ToList();  // ↳ Die erste Wahl lässt die Anlage ohne Stromanschluss.
        bool missing=!ids.Contains(plan.BatterySite);  // ↳ Ein abgebautes Gerät darf nicht zum nächsten Schuppen springen.
        if(missing)ids.Add(plan.BatterySite);  // ↳ Hält die fehlende Zuordnung bis zur bewussten Korrektur sichtbar.
        string Label(int id)=>id==0?"Ohne Speicher":V.Cold(id)?.Battery is {} battery?  // ↳ Zeigt die aktuelle Ladung vor dem Abend getrennt vom verfügbaren Rest.
            $"{V.DepotName(id)} · {Kwh(battery.Charge)}":$"Speicher #{id} fehlt";  // ↳ Der Spieler erkennt den betroffenen Schuppen am Namen.
        T("Solarspeicher   ·   Kühlung zuerst",Left,281,Span,17,Ink,false,true);  // ↳ Die Pumpe greift erst nach dem Verbrauch der Kühlzelle zu.
        Choice("pump.battery",Left,301,Span,ids.Select(Label).ToArray(),ids.IndexOf(plan.BatterySite),n=>{  // ↳ Eine Auswahl verändert nur den Entwurf für diese Station.
            int id=ids[n];var current=App.Station!;  // ↳ Behält bereits eingegebene Mengen und Einstellungen bei.
            App.Station=id==0?current with{BatterySite=0,KeepWh=0,Radius=Math.Min(current.Radius,Valley.BaseReach)}:current with{BatterySite=id};  // ↳ Nur die ausdrückliche Trennung begrenzt den Radius auf die Grundreichweite.
        },"Ohne Speicher sind höchstens 6 m möglich. Ein Anschluss ändert weder Radius noch Automatik.");  // ↳ Der Anschluss allein startet keinen zusätzlichen Verbrauch.
        if(plan.BatterySite==0||missing){  // ↳ Vermeidet eine wirkungslose Eingabe für nicht vorhandene Speicher.
            T(missing?"Speicher fehlt. Wähle neu.":ids.Count==1?"Noch kein Speicher eingebaut.":"Wähle oben einen Speicher.",Left,371,Span,18,missing?Rust:Green,false,true);  // ↳ Nennt die passende Abhilfe für den gewählten Zustand.
            T("Am Schuppen brauchst du ein Solardach",Left,405,Span,16,Ink);  // ↳ Die Kühltechnik bietet den Einbau am jeweiligen Schuppen an.
            T("mit Speicher. Danach kannst du unter",Left,429,Span,16,Ink);  // ↳ Der Weg über den zweiten Reiter lässt die Wassermenge offen.
            T($"„Programm“ bis zu {Valley.SolarReach} m wählen.",Left,453,Span,16,Ink);  // ↳ Verweist auf den Regler für die tatsächliche Auswahl.
            T($"Bis {Valley.BaseReach} m brauchst du keinen Strom.",Left,495,Span,16,Green);  // ↳ Auch ohne Zusatztechnik bleibt die Grundfunktion erhalten.
            return;  // ↳ Nach der Erklärung folgt die gemeinsame Vorschau.
        }  // ↳ Ende des Hinweises ohne Speicher.
        RangeField("pump.reserve","Rest halten",Left,350,Span,plan.KeepWh,0,(int)(Valley.Cooler.Capacity*1000),  // ↳ Stellt die Untergrenze für die Pumpe in Wattstunden ein.
            n=>App.Station=App.Station! with{KeepWh=n},"Wh",step:10,hint:"So viel soll die Pumpe im Speicher lassen. Die Kühlung hat Vorrang. 1 000 Wh sind 1 kWh.");  // ↳ Verändert die Einstellung der Kühlzelle nicht.
        T($"Nach Kühlung   ·   {Kwh(estimate.Available)}",Left,410,Span,17,Ink);  // ↳ Rechnet das spätere Laden am Solardach nicht vorzeitig an.
        T($"Pumpe   ·   {Kwh(estimate.PumpEnergy)}",Left,437,Span,17,Ink);  // ↳ Nennt nur den voraussichtlichen Verbrauch der tatsächlichen Gaben.
        T($"Vor dem Laden bleiben {Kwh(estimate.Available-estimate.PumpEnergy)}",Left,464,Span,17,Green,false,true);  // ↳ Der Rest ist kein Versprechen für den nächsten Morgen.
        T($"{Kwh(Valley.PumpKwh)} je Abend mit Wasser über {Valley.BaseReach} m",Left,495,Span,16,Fade);  // ↳ Ein Abend mit mehreren entfernten Beeten zählt nur einmal.
    }  // ↳ Ende der Speicherwahl.
    // Die Station steht und das Fenster zeigt ihr Programm. Sonst zeigt es nur „Noch keine Station“ und „Standort planen“,
    // die Kurzhilfe nennt dann den Aufbau (BP-136.01).
    bool StationBuilt=>V.Pump is {} built&&App.Station is {} program&&built.Id==program.Site;  // ↳ Wahr nur mit Station und ihrem Programm im Fenster.
    void StationPanel(){  // ↳ Definiert die Aktion StationPanel
        // Ohne Station endet das Fenster rund 30 Punkte unter Kanne und Brunnen statt über 130 leeren Punkten (BP-105.05).
        Side("Technik   /   Wasser","Regenstation",StationBuilt?630:480);  // ↳ Der eingebaute Regler erhält zwei Seiten mit gemeinsamer Vorschau.
        if(V.Pump is not {} pump||App.Station is not {} plan||pump.Id!=plan.Site){  // ↳ Führt den Zweig aus, wenn V.Pump is not {} pump||App.Station is…
            Icon("sprinkler",Left+44,277,80);  // ↳ Ruft Icon auf
            T("Noch keine Station",Left+96,261,249,21,Ink);  // ↳ Zeichnet den Text „Noch keine Station“
            T($"Investition   ·   {Euro.Show(Spec.All["pump"].Price)}",Left+96,292,248,17,Fade);  // ↳ Ruft T auf
            Hint("Sammelt Regen und versorgt trockene Beete am Abend. Fülle die Tonne bei Bedarf mit der Gießkanne.",Left,354,Span,Ink);  // ↳ Ruft Hint auf
            Button(Left,469,Span,47,"Standort planen",()=>{App.StartBuilding("pump");App.RefreshSite();},true);  // ↳ Bietet „Standort planen“ als Aktion an
            T($"Kanne {Litres(S.Water.Can)}   ·   Brunnen {Litres(S.Water.Well)}",Left,559,Span,17,Green);  // ↳ Ruft T auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung V.Pump is not {} pump||App…
        var w=S.Water;var service=w.Settings();var estimate=PumpView??=V.Estimate(plan);  // ↳ Verwendet dieselbe Berechnung wie der Kreis auf dem Hof.
        bool due=service.Due(w.Pumped);  // ↳ Die Filterwartung bleibt unabhängig von der Speicherwahl.
        void Page(bool power){App.StationPower=power;App.EmptyPrompt=false;}  // ↳ Ein Reiterwechsel verwirft nur die Bestätigung zum Wasserablassen.
        TabButton(Left,220,169,40,"Programm",()=>Page(false),!App.StationPower);  // ↳ Behält die bisherigen Regler als erste Seite.
        TabButton(Left+177,220,170,40,"Solarstrom",()=>Page(true),App.StationPower);  // ↳ Speichert beim Wechsel weder Wasserwerte noch die Verbindung.
        if(App.StationPower)PumpSolar(plan,estimate);  // ↳ Anschluss und Reserve stehen auf einer eigenen Seite.
        else{  // ↳ Automatik, Feuchte und Wassermenge arbeiten auch ohne Speicher.
            T($"Tonne   {Measures.Number(w.Reserve,Unit.Litre)} / {w.TankCapacity} l",Left,281,163,18,Ink);  // ↳ Zeigt den Füllstand der Tonne.
            T($"Filter   {Measures.Number(w.Pumped-service.ServicedAt,Unit.Litre)} / {StationProgram.Interval} l",Left+170,281,177,17,due?Rust:Ink);  // ↳ Zeigt den Durchsatz seit dem letzten Filterwechsel.
            Meter(Left,300,158,(double)w.Reserve/w.TankCapacity,Green);  // ↳ Stellt den aktuellen Vorrat dar.
            Meter(Left+171,300,175,(double)(w.Pumped-service.ServicedAt)/StationProgram.Interval,due?Rust:Green);  // ↳ Markiert einen fälligen Filterwechsel.
            Toggle("auto",Left,316,Span,"Am Abend bewässern",plan.Auto,x=>App.Station=App.Station! with{Auto=x},"Bei Regen wird nur ein trockenes Gewächshaus versorgt.");  // ↳ Übernimmt beim Umschalten alle anderen Eingaben.
            int max=plan.BatterySite==0?Valley.BaseReach:Valley.SolarReach;  // ↳ Ohne Anschluss behält der Regler seine bisherige Grenze.
            RangeField("reach","Reichweite",Left,358,Span,plan.Radius,1,max,n=>App.Station=App.Station! with{Radius=n},"m",hint:"Für mehr als 6 m unter Solarstrom einen Speicher wählen.");  // ↳ Eine größere Reichweite erfordert eine eigene Eingabe.
            RangeField("threshold","Feuchte unter",Left,400,Span,plan.Limit,1,100,n=>App.Station=App.Station! with{Limit=n},"%");  // ↳ Behält die Feuchtewahl unter derselben Kennung.
            RangeField("quota","Tageslimit",Left,442,Span,plan.Quota,1,60,n=>App.Station=App.Station! with{Quota=n},"l");  // ↳ Die Erweiterung erhöht das Wasserlimit nicht.
            Toggle("fine-dose",Left,484,Span,"Feindosierung in 0,01 l",plan.Fine,x=>App.Station=App.Station! with{Fine=x},"Deckt den Pflanzenbedarf genauer. Ohne Feindosierung wird auf ganze Liter aufgerundet.");  // ↳ Lässt die Dosis unabhängig von der Reichweite wählbar.
        }  // ↳ Ende des Wasserprogramms.
        Box(Left,529,Span,85,Pine);  // ↳ Beide Reiter zeigen denselben Abendplan vor der Übernahme.
        if(estimate.Ok){  // ↳ Nur eine gültige Vorschau darf Reichweite und Gaben versprechen.
            T($"Heute {estimate.EffectiveRadius} m von {plan.Radius} m   ·   {Many(estimate.Covered,"Beet","Beete")} im Kreis",Left+12,547,Span-24,17,Milk);  // ↳ Unterscheidet Wunsch und nutzbare Reichweite.
            T($"Versorgt {estimate.Served}   ·   davon außen {estimate.Distant}   ·   {Litres(estimate.Litres)}",Left+12,572,Span-24,16,Milk);  // ↳ Zählt nur tatsächlich erreichbare Gaben und deren Wasserbedarf.
            string why=plan.BatterySite>0&&estimate.PowerReason!=""&&App.StationPower?estimate.PowerReason:estimate.Message;  // ↳ Zeigt bei einer Verkürzung auch im Programm den Grund.
            T(why,Left+12,596,Span-24,16,Sub);  // ↳ Verwendet die Entscheidung des Kerns ohne zweite Stromregel.
        }else Paragraph(estimate.Message,Left+12,549,Span-24,Ochre,3,16,23);  // ↳ Erläutert einen ungültigen Entwurf anstelle erfundener Werte.
        bool changed=V.CurrentStation()!=plan;  // ↳ Initialisiert changed mit V.CurrentStation()!=plan
        ConfirmButton(Left,624,204,46,changed?"Plan übernehmen":"Programm aktiv",()=>App.Act(V.ProgramStation(plan),true),  // ↳ Hauptschaltfläche, 20 Punkte schmaler für ein breiteres „Zurücksetzen“ daneben.
            blocked:(estimate.Ok&&changed)?null:changed?estimate.Message:"Das Programm ist bereits aktiv.",primary:true,size:16,control:"Programm übernehmen");  // ↳ Gesperrt, solange nichts geändert ist, in 16 Punkten wie „Zurücksetzen“ (BP-105.02).
        Button(Left+212,624,135,46,"Zurücksetzen",()=>App.Station=V.CurrentStation(),  // ↳ Nimmt den Entwurf zurück, breit genug für 16 Punkte mit dem Schloss in der Ecke.
            blocked:(changed)?null:"Das Programm wurde noch nicht geändert.",size:16);  // ↳ Ohne Änderung gesperrt, Grad wie die Hauptschaltfläche.
        if(App.StationPower){  // ↳ Die Wartungsleiste wird auf der Stromseite für den sicheren Abstecher frei.
            LinkButton(Left,680,Span,42,"Zur Kühltechnik",()=>PumpCooling(plan),size:17,across:true);  // ↳ Führt zum Einbau oder zur Freigabe der Reserve mit Rückweg, ↗ hinüber (BP-105.05).
            return;  // ↳ Zeigt keine übereinanderliegenden Wartungsaktionen.
        }  // ↳ Ende der Stromseite.
        bool drain=w.Reserve>0&&!V.Busy;  // ↳ Initialisiert drain mit w.Reserve>0&&!V.Busy
        RiskButton(Left+185,680,162,42,App.EmptyPrompt?"Ja, ablassen":"Tonne leeren",()=>{  // ↳ Ruft RiskButton auf
            if(!App.EmptyPrompt){App.EmptyPrompt=true;App.Tell(Measures.Show(w.Reserve,Unit.Litre)+" gehen verloren. Zum Bestätigen erneut klicken.");return;}  // ↳ Führt den Zweig aus, wenn !App.EmptyPrompt
            App.EmptyPrompt=false;App.Act(V.EmptyStation(pump.Id),true);  // ↳ Setzt App.EmptyPrompt auf false
        },  // ↳ Ende von anonyme Funktion
            blocked:(drain)?null:V.Busy?"Schließe zuerst die Arbeit ab.":"Die Tonne ist bereits leer.",armed:App.EmptyPrompt,size:15,control:"Tonne leeren");  // ↳ Übergibt (drain)?null:V.Busy?"Schließe zuerst die…
        if(due)Button(Left,680,177,42,$"Filter wechseln   ·   {Euro.Show(Valley.ServiceFee)}",()=>App.Act(V.ServiceStation(pump.Id),true),  // ↳ Ruft Button auf, falls due
            blocked:(F.Money>=Valley.ServiceFee)?null:$"Es fehlen {Bloom.Euro.Show(Valley.ServiceFee-F.Money)}. Prüfe die Hofkasse.");  // ↳ Übergibt (F.Money>=Valley.ServiceFee)?null:$"Es…
        else LinkButton(Left,680,177,42,"Zum Gerät",()=>App.Inspect(pump.Id,true),across:true);  // ↳ Sonst führt ein Verweis ↗ hinüber zur Pumpe; „Zum“ meint hier keinen Rückweg (BP-105.05).
    }  // ↳ Ende von StationPanel
    int jobPage;  // ↳ Die Seite gilt nur bis zum nächsten Fensterwechsel.
    bool jobOverview;  // ↳ In der Liste jederzeit zur bisherigen Auftragssteuerung.
    void DetailedWork(){  // ↳ Nur aktive Aufträge auflisten, ohne ihre Reihenfolge zu verändern.
        var people=new List<(Agent Body,string Key)>{(V.Player,""),(V.Helper,"")};  // ↳ Die persönliche und die einfache Hilfsschlange zuerst berücksichtigen.
        foreach(var w in V.Crew.Where(w=>w.OnDuty))people.Add((w.Body,w.Key));  // ↳ Für das Personal die richtige Personenkarte verknüpfen.
        int count=people.Sum(p=>p.Body.Jobs.Count);  // ↳ Auch nach einem Abbruch die Zahl frisch ermitteln.
        jobPage=Math.Min(jobPage,Math.Max(0,(count-1)/3));  // ↳ Leere letzte Seiten vermeiden.
        Side($"Organisation   ·   {count} Aufträge","Arbeitsliste",V.Deal==null?581:634);  // ↳ Platz unter der Arbeitsliste nur für bestehende Abholungen beanspruchen.
        WorkPickupLink(Left,697,Span,false);  // ↳ Direkt von den eingeteilten Arbeiten zur betroffenen Ware.  // ↳ Aufträge pro Person in Ausführungsfolge zeigen.
        if(count==0)Hint("Keine Arbeit eingeplant. Öffne den Arbeitsplan für die nächste Runde oder prüfe deine Meldungen.",Left,300,Span,Fade);  // ↳ Auch im Leerlauf einen nächsten Schritt anbieten.
        int row=-3*jobPage;  // ↳ Nur drei Aufträge pro Seite zeichnen.
        foreach(var (a,key) in people)for(int i=0;i<a.Jobs.Count;i++){  // ↳ Schritte je Person ab eins nummerieren.
            int slot=row++;if(slot is <0 or >=3)continue;  // ↳ Nur sichtbare Ziele erhalten Eingaben.
            var j=a.Jobs[i];int y=226+slot*123;  // ↳ Das Ziel gehört genau zu diesem Listeneintrag.
            string state=i>0?"wartet":a.Next!=null?"auf dem Weg":a.Work>0?"in Arbeit":"vorbereitet";  // ↳ Wartende Schritte sind noch nicht begonnen.
            string title=key!=""||j.Tool=="sow"?V.StaffJobTitle(j):Valley.Label(j.Tool);  // ↳ Saat und Personalaufträge tragen ihre fachliche Bezeichnung.
            Box(Left,y,Span,115,Pine,13);  // ↳ Die zwei Aktionen gehören zu derselben Person.
            T($"{a.Name}   ·   {i+1}/{a.Jobs.Count}   ·   {state}",Left+12,y+19,Span-24,16,Milk);  // ↳ Den Fortschritt unabhängig von anderen Schlangen zeigen.
            T(title,Left+12,y+45,Span-24,16,Ochre);  // ↳ Den gesamten Auftrag im Hinweis wiederholen.
            Button(Left+10,y+65,157,39,$"{j.Goal.X} / {j.Goal.Z} m",()=>{App.Open("");View.Show(new(j.Goal.X+.5f,0,j.Goal.Z+.5f),20,.2f);},dark:true,size:16,control:"Arbeitsziel "+slot,advice:title+" · Ziel auf dem Hof zeigen");  // ↳ Der Blick zum Wegziel gibt keinen neuen Auftrag, in der Ego-Ansicht dreht sich nur der Blick (BP-100.09).
            if(key!="")Button(Left+178,y+65,158,39,"Personal",()=>OpenStaff(1,key),dark:true,size:16);  // ↳ Zuständigkeit und Freigabe beim Personal klären.
            else Button(Left+178,y+65,158,39,"Zur Person",()=>{App.Open("");View.CloseUp(a);},dark:true,size:16);  // ↳ Den tatsächlichen Standort prüfen.
        }  // ↳ Ende der sichtbaren Liste.
        Pager(count,jobPage,3,n=>jobPage=n,600);  // ↳ Alle weiteren Aufträge bleiben erreichbar.
        Button(Left,649,166,41,"Arbeitsplan",()=>jobOverview=true,true,size:16);  // ↳ Abbruch und Folgeplanung bleiben im bewährten Ablauf.
        LinkButton(Left+175,649,172,41,"Meldungen",()=>App.Open("inbox"),size:16);  // ↳ Bei einer Sperre als Verweis ↗ zur gespeicherten Begründung wechseln.
    }  // ↳ Ende der ausführlichen Arbeitsliste.
    void WorkPlan(){  // ↳ Definiert die Aktion WorkPlan
        if(StylePrefs.DetailedJobs&&!jobOverview){DetailedWork();return;}  // ↳ Die kompakte Bedienung bleibt über Arbeitsplan zugänglich.
        Side("Organisation","Arbeitsplan",(HasContinuation?633:580)+(V.Deal==null?0:49));  // ↳ Die bisherige Schaltfläche zum Fortsetzen nicht verdecken.
        WorkPickupLink(Left,HasContinuation?737:687,Span,false);  // ↳ Auch ohne die ausführliche Liste die offenen Verpflichtungen anzeigen.  // ↳ Ruft Side auf
        if(HasContinuation)  // ↳ Bietet „Heute fortsetzen“ als Aktion an, falls HasContinuation
            Button(Left,689,Span,40,"Heute fortsetzen",ContinueToday,enabled:V.CanPlanMorning,size:17,control:"Heute fortsetzen",  // ↳ Bietet „Heute fortsetzen“ als Aktion an
                advice:!V.CanPlanMorning?"Zuerst die laufende Arbeit abschließen.":"Wege, Fristen und Vorräte für den nächsten Schritt neu prüfen.");  // ↳ Übergibt !V.CanPlanMorning?"Zuerst die laufende…
        int y=226;  // ↳ Initialisiert y mit 226
        foreach(var a in new[]{V.Player,V.Helper}){  // ↳ Verarbeitet jedes a aus new[]{V.Player,V.Helper}
            bool staff=a==V.Helper;  // ↳ Initialisiert staff mit a==V.Helper
            if(staff&&!V.Shift&&a.Jobs.Count==0){  // ↳ Führt den Zweig aus, wenn staff&&!V.Shift&&a.Jobs.Count==0
                var team=V.Crew.Where(w=>w.OnDuty).Take(3).ToList();  // ↳ Initialisiert team mit eine Liste aus V.Crew.Where(w=>w.OnDuty).Take(3)
                if(team.Count==0){  // ↳ Führt den Zweig aus, wenn team.Count==0
                    T("Du arbeitest heute allein.",Left,y+22,Span,18,Green);  // ↳ Zeichnet den Text „Du arbeitest heute allein.“
                    LinkButton(Left,y+51,Span,43,"Hilfe und Lohn prüfen",()=>OpenStaff(),control:"Hilfe und Lohn prüfen");  // ↳ Weg ins Personalfenster als Verweis ↗ ohne Platte (BP-105.05).
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                }  // ↳ Ende von Bedingung team.Count==0
                T("Personal im Dienst",Left,y+22,Span,18,Green);  // ↳ Zeichnet den Text „Personal im Dienst“
                for(int i=0;i<team.Count;i++){  // ↳ Wiederholt den Schritt, solange i<team.Count
                    var w=team[i];  // ↳ Initialisiert w mit team[i]
                    var first=w.Body.Jobs.FirstOrDefault();  // ↳ Initialisiert first mit den ersten Treffer oder den Standardwert aus w.Body.Jobs
                    T(FirstName(w)+"   ·   "+(first!=null?V.StaffJobTitle(first):"wartet auf Arbeit"),Left,y+48+23*i,Span,16,Ink);  // ↳ Ruft T auf
                }  // ↳ Ende von Zählschleife
                LinkButton(Left,y+51+23*team.Count,Span,43,"Aufgaben und Kosten zeigen",()=>OpenStaff(1),control:"Personal Aufgaben zeigen");  // ↳ Weg zu Aufgaben und Kosten des Teams als Verweis ↗ (BP-105.05).
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            }  // ↳ Ende von Bedingung staff&&!V.Shift&&a.Jobs.Count==0
            Box(Left,y,Span,162,Pine,13);  // ↳ Ruft Box auf
            T(a.Name+"    ·    "+a.Jobs.Count+" geplant",Left+14,y+24,Span-30,18,Milk);  // ↳ Ruft T auf
            var j=a.Jobs.FirstOrDefault();  // ↳ Initialisiert j mit den ersten Treffer oder den Standardwert aus a.Jobs
            if(j==null)T("Bereit für einen Auftrag",Left+14,y+58,Span-23,17,Sub);  // ↳ Zeichnet den Text „Bereit für einen Auftrag“, falls j==null
            else {  // ↳ Führt den Alternativzweig aus
                string step=a.Next!=null?"auf dem Weg":a.Work>0?"in Arbeit":"vorbereitet";  // ↳ Initialisiert step mit je nach a.Next!=null entweder "auf dem Weg" oder a.Work>0?"in…
                T(Valley.Label(j.Tool)+"   ·   "+step,Left+14,y+54,Span-26,17,Ochre);  // ↳ Ruft T auf
                T(a.Jobs.Count>1?"Danach    "+Valley.Label(a.Jobs[1].Tool):$"Ziel   ·   {j.Goal.X} m / {j.Goal.Z} m",Left+14,y+83,Span-26,16,Sub);  // ↳ Ruft T auf
            }  // ↳ Ende von Alternativzweig
            if(j!=null)SwitchButton(Left+12,y+108,154,40,"Nahansicht",()=>{App.Open("");View.CloseUp(a);},View.Tracking(a),true,true,16,control:"Nahansicht "+a.Id);  // ↳ Ruft SwitchButton auf, falls j!=null
            else SwitchButton(Left+12,y+108,154,40,"Verfolgen",()=>View.FollowPerson(a),View.Tracking(a),true,true,16);  // ↳ Ohne Auftrag folgt die Kamera der Person, die eigene verlässt dafür die Ego-Ansicht (BP-100.07).
            bool can=j!=null&&(a.Jobs.Count>1||j.Tool is not ("deliver" or "return"));  // ↳ Initialisiert can mit j!=null&&(a.Jobs.Count>1||j.Tool is not…
            Button(Left+176,y+108,157,40,"Abbrechen",()=>V.Cancel(staff),  // ↳ Bietet „Abbrechen“ als Aktion an
                blocked:(can)?null:"Hier gibt es keine abbrechbare Arbeit mehr. Prüfe laufende Rückwege.",dark:true,size:16);  // ↳ Übergibt (can)?null:"Hier gibt es keine abbrechbare…
            y+=177;  // ↳ Ergänzt y um 177
        }  // ↳ Ende von Schleife über new[]{V.Player,V.Helper}
        if(GardenRun.Suitable(V)){  // ↳ Führt den Zweig aus, wenn GardenRun.Suitable(V)
            Button(Left,590,166,42,"Gartenroute",PlanGarden,true,size:17);  // ↳ Bietet „Gartenroute“ als Aktion an
            LinkButton(Left+175,590,172,42,"Beete planen",()=>App.Open("zones"),size:17);  // ↳ Weg ins Zonenfenster als Verweis ↗, die Gartenroute bleibt die einzige Platte der Zeile.
        }else{  // ↳ Ende von Bedingung GardenRun.Suitable(V)
            Button(Left,590,166,42,"Morgenrunde",()=>OpenMorning(),true,size:17,control:"Morgenrunde",  // ↳ Bietet „Morgenrunde“ als Aktion an
                advice:"Prüfe Gießen, Jäten, Kompost und Ernte für alle Beete. Es wird noch nichts verbraucht.");  // ↳ Übergibt "Prüfe Gießen, Jäten, Kompost und Ernte…
            LinkButton(Left+175,590,172,42,"Beete gruppieren",()=>App.Open("zones"),size:16,control:"Beete gemeinsam planen");  // ↳ Weg ins Zonenfenster als Verweis ↗, die Morgenrunde bleibt die einzige Platte der Zeile.
        }  // ↳ Ende von Alternativzweig
        if(StylePrefs.DetailedJobs){  // ↳ Auch die gekürzte Ansicht bietet einen direkten Rückweg.
            Button(Left,642,166,36,"Arbeitsliste",()=>jobOverview=false,size:16);  // ↳ Die zuletzt betrachtete Seite wieder anzeigen.
            LinkButton(Left+175,642,172,36,"Hofbuch",()=>App.Open("ledger"),size:16);  // ↳ Die Abrechnung bleibt als Verweis ↗ erreichbar.
        }else LinkButton(Left,642,Span,36,$"Hofbuch   ·   heute {Cash(F.Log.Gain-F.Log.Cost)}",()=>App.Open("ledger"));  // ↳ Weg ins Hofbuch mit dem heutigen Saldo als Verweis ↗ (BP-105.05).
    }  // ↳ Ende von WorkPlan
    static bool Match(string hay,string query)=>query.Split(' ',StringSplitOptions.RemoveEmptyEntries).All(t=>hay.Contains(t,StringComparison.OrdinalIgnoreCase));  // ↳ Match liefert query.Split(' ',StringSplitOptions…
    void Supply(){  // ↳ Definiert die Aktion Supply
        Side("Chargen   /   Vorrat",$"Lager   {V.Stock} / {V.Capacity}",590);  // ↳ Ruft Side auf
        Meter(Left,218,Span,V.Stock/(double)Math.Max(V.Capacity,1),Green);  // ↳ Ruft Meter auf
        SearchField("stock",Left,240,Span,stockFilter,s=>{stockFilter=s;stockPage=0;},"Ware, Art oder Güte suchen");  // ↳ Ruft SearchField auf
        Choice("sortStock",Left,287,Span,["Zuerst fällig","Größte Menge","Name A–Z"],stockOrder,i=>{stockOrder=i;stockPage=0;},"Sortiere die Chargen vor der Übergabe.");  // ↳ Ruft Choice auf
        var list=S.Lots.GroupBy(l=>(l.K,l.Q)).Select(g=>new{g.Key.K,g.Key.Q,Good=Valley.Content.Goods[g.Key.K],Due=g.Min(x=>x.Until)-F.Day,Count=g.Sum(x=>x.N)})  // ↳ Initialisiert list mit die Auswahl nach (x=>Match(x.Good.Name+" "+x.Good.Latin+" "…
            .Where(x=>Match(x.Good.Name+" "+x.Good.Latin+" "+Valley.Content.Quality[x.Q],stockFilter));  // ↳ Ergänzt die Argumente von S.Lots.GroupBy(l=>(l.K,l.Q))…
        var entries=(stockOrder==1?list.OrderByDescending(x=>x.Count):stockOrder==2?list.OrderBy(x=>x.Good.Name):list.OrderBy(x=>x.Due)).ToArray();  // ↳ Initialisiert entries mit ein Array aus (stockOrder==1?list.OrderByDescending(x=>x…
        stockPage=Math.Min(stockPage,Math.Max(0,(entries.Length-1)/4));  // ↳ Setzt stockPage auf den kleineren Wert aus (stockPage,Math.Max(0,(entries.Length-1)/4…
        int y=340;  // ↳ Initialisiert y mit 340
        if(entries.Length==0)Hint(V.Stock==0?"Das Lager ist leer. Ernte reife Pflanzen und bringe die Ware zum Haus.":"Keine passenden Vorräte. Prüfe deinen Suchbegriff.",Left,y+22,Span,Fade);  // ↳ Ruft Hint auf, falls entries.Length==0
        foreach(var item in entries.Skip(stockPage*4).Take(4)){  // ↳ Verarbeitet jedes item aus entries.Skip(stockPage*4).Take(4)
            int free=V.FreeForSale(item.K,item.Q);  // ↳ Für Küche und Imbiss vorgemerkte Ware ist auch hier gebunden.
            Box(Left,y,Span,64,new("e5eee7"));  // ↳ Ruft Box auf
            Icon(item.K,Left+24,y+31,38);  // ↳ Ruft Icon auf
            T($"{item.Good.Name}   ·   {Valley.Content.Quality[item.Q]}",Left+50,y+19,198,17,Ink);  // ↳ Ruft T auf
            string until=item.Due==0?"heute fällig":$"{item.Due} T. haltbar";  // ↳ Initialisiert until mit je nach item.Due==0 entweder "heute fällig" oder $"{item.Due} T.…
            T($"{free} / {item.Count} frei   ·   {until}",Left+50,y+44,205,15,item.Due==0?Rust:Fade);  // ↳ Ruft T auf
            Button(Left+255,y+10,84,43,free==0?"Gebunden":"Handel",()=>{  // ↳ Ruft Button auf
                chosen=item.K;grade=item.Q;App.Open("shop");App.Amount=Math.Min(free,V.TransportLimit(App.Staff));  // ↳ Setzt chosen auf item.K
                lotPage=SaleGroups().FindIndex(g=>g.Key==(chosen,grade))/5;  // ↳ Zum passenden Eintrag der Handelsliste wechseln.
            },  // ↳ Ende von anonyme Funktion
                blocked:(free>0)?null:"Die Ware ist unterwegs, gesperrt oder bereits einer Arbeit zugeordnet.",size:15,control:"Anbieten "+item.K);  // ↳ Übergibt (free>0)?null:"Die Ware ist unterwegs,…
            y+=70;  // ↳ Ergänzt y um 70
        }  // ↳ Ende von Schleife über entries.Skip(stockPage*4)…
        Pager(entries.Length,stockPage,4,n=>stockPage=n,620);  // ↳ Ruft Pager auf
        LinkButton(Left,659,Span,36,"Lieferungen & Herkunft",()=>OpenFreight(2),size:17);  // ↳ Weg zu Lieferungen und Herkunft der Chargen als Verweis ↗ (BP-105.05).
    }  // ↳ Ende von Supply
    // Für die Clientprobe der Dorfnachrichten (BP-087.01): Zeilen einer Meldung im zuletzt gezeichneten Talboten, 0 ohne sie,
    // und die Zeilen, die eine beliebige Meldung in dieser Spalte bräuchte.
    internal int PaperRows(string line)=>paperLines.Find(p=>p.Line==line).Rows;  // ↳ Liest nur die gemerkten Zeilen
    internal int PaperFit(string line)=>Math.Max(2,Rows(line,Span,16,true).Count);  // ↳ Dieselbe Messung wie beim Zeichnen
    // Zeilen dieser Ausgabe und ihr Platz. Eine Meldung, die mehr als zwei Zeilen braucht, schiebt alles darunter nach unten,
    // statt in den nächsten Verweis zu laufen. Das Fenster wächst dann und rückt über der Werkzeugleiste zusammen (BP-105.06).
    readonly List<(string Line,int Rows)> paperLines=[];  // ↳ Wird in jedem Bild neu gefüllt, ohne neue Liste.
    void Paper(){  // ↳ Zeichnet den Talboten mit Ausgabe, Hofrat und Wegen.
        if(paperRace){YearPaper();return;}  // ↳ Seite „Höfe im Jahresvergleich“ im selben Fenster (BP-086.04).
        ShownRace=null;ShownRaceNote="";  // ↳ Die Tagesausgabe zeigt keinen Vergleich.
        string market=V.MarketLine();  // ↳ Börsenzeile, leer ohne laufende Börse (BP-066.11).
        var village=V.VillageHeadline();  // ↳ Termin im Dorf als Kopf und Ort (BP-088.01), dazu ein bekannter Geburtstag (BP-058.17), leer ohne beides.
        bool birthday=village.Panel=="friends",project=village.Panel=="projekt";  // ↳ Ohne Termin führt die Zeile zur Person mit Geburtstag, ohne beides zum Dorfprojekt (BP-088.05).
        string villageLine=village.Head!=""?$"{village.Head} {village.Detail}":"";  // ↳ Die Zeile zum Dorfleben, wie die Ausgabe sie nennt.
        var race=V.YearHeadline();string raceLine=V.YearLine();  // ↳ Jahresvergleich in der ersten Woche eines neuen Jahres (BP-086.04), leer an allen anderen Tagen.
        paperLines.Clear();int end=231;  // ↳ Zeilen und Ende der Ausgabe.
        foreach(var line in V.Edition()){  // ↳ Misst jede Meldung vor dem Zeichnen.
            bool link=market!=""&&line==market||villageLine!=""&&line==villageLine||raceLine!=""&&line==raceLine;  // ↳ Verweis mit einer Zeile darunter.
            int rows=link?2:Math.Max(2,Rows(line,Span,16,true).Count);  // ↳ Mindestens zwei Zeilen wie bisher, lange Meldungen mehr.
            paperLines.Add((line,rows));end+=rows*20+9;  // ↳ Zwanzig Punkte je Zeile und neun Punkte bis zur nächsten Meldung.
        }  // ↳ Ende der Messung
        int lower=Math.Max(0,end-427);  // ↳ Vier Meldungen mit je zwei Zeilen enden bei 427, darüber rückt der Hofrat nach unten.
        var tip=V.FarmAdvice();  // ↳ Vorschlag des Hofrats.
        int advice=Math.Max(0,Rows(tip.Text,Span,17,true).Count-4)*21;  // ↳ Vier Zeilen passen über die Schaltfläche, jede weitere schiebt sie weiter.
        var ask=F.World.Open;  // ↳ Offene Anfrage im Dorfhandel oder null.
        int trade=ask!=null?33:0;  // ↳ Die Anfrage steht mit ihrem Betrag in einer eigenen Zeile.
        Side(S.Village+"   /   Tag "+F.Day,"Der Talbote",581+lower+advice+trade);  // ↳ Rahmen, so hoch wie Ausgabe, Hofrat und Wege es brauchen.
        int y=231;  // ↳ Erste Meldung.
        foreach(var (line,rows) in paperLines){  // ↳ Zeichnet jede Meldung.
            if(market!=""&&line==market){  // ↳ Die Börsenzeile führt als Verweis zur Börse, der Anlass steht darunter.
                LinkButton(Left,y-13,LinkFit(V.MarketIndexLine,16),27,V.MarketIndexLine,()=>App.Open("boerse"),size:16,control:"Börse im Tal",advice:"Kurse, Talindex und Marktmeldungen");  // ↳ Talindex mit Änderung zum Vortag, links wie die übrigen Zeilen.
                T(V.MarketLead,Left,y+21,Span,15,Ink);y+=49;continue;  // ↳ Anlass in einer Zeile, zu lange Texte werden gekürzt.
            }  // ↳ Ende der Börsenzeile
            if(raceLine!=""&&line==raceLine){  // ↳ Der Kopf führt zur Seite des Jahresvergleichs, deine Plätze stehen darunter.
                LinkButton(Left,y-13,LinkFit(race.Head,16),27,race.Head,()=>ShowRace(0),size:16,control:"Talbote Jahresvergleich",advice:"Umsatz, Ergebnis und Marktanteil der vier Höfe");  // ↳ Wie die Börsenzeile links bündig.
                T(race.Detail,Left,y+21,Span,15,Ink);y+=49;continue;  // ↳ Zwei Zeilen wie die übrigen Verweise.
            }  // ↳ Ende der Zeile zum Jahresvergleich
            if(villageLine!=""&&line==villageLine){  // ↳ Die Zeile zum Dorfleben führt als Verweis zum Dorfkalender, Ort und Zeit stehen darunter.
                LinkButton(Left,y-13,LinkFit(village.Head,16),27,village.Head,birthday?()=>OpenFriend(V.BirthdayChild()?.Id??0):project?()=>OpenProject():()=>App.Open("events"),size:16,  // ↳ Kopf der Zeile, links wie die übrigen Zeilen.
                    control:birthday?"Talbote Geburtstag":project?"Talbote Dorfprojekt":"Dorfkalender",  // ↳ Ziel des Verweises für Proben und Gamepad.
                    advice:birthday?"Freunde im Dorf mit Plaudern und Geschenken":project?"Vorhaben des Dorfrats mit Gaben vom Hof":"Feste, Markttage und Besuche im Dorf");  // ↳ Ziel des Verweises nennt Fenster und Zweck.
                T(village.Detail,Left,y+21,Span,15,Ink);y+=49;continue;  // ↳ Ort und Zeiten in einer Zeile.
            }  // ↳ Ende der Zeile zum Dorfleben
            Hint(line,Left,y,Span,Ink,16,20);y+=rows*20+9;  // ↳ Meldung mit ihren gezählten Zeilen, die nächste beginnt darunter.
        }  // ↳ Ende von Schleife über die Meldungen
        T("Hofrat für heute",Left,442+lower,Span,21,Green,false,true);  // ↳ Überschrift unter der Ausgabe.
        Hint(tip.Text,Left,468+lower,Span,Ink,17,21);  // ↳ Vorschlag in so vielen Zeilen wie nötig.
        int act=548+lower+advice;  // ↳ Lage der Schaltfläche unter dem Vorschlag.
        if(tip.Site==V.Market.Id)Button(Left,act,Span,41,"Zur Warenausgabe",()=>Launch("pickup"),true);  // ↳ Bietet „Zur Warenausgabe“ als Aktion an, falls tip.Site==V.Market.Id
        else if(tip.Site>0)Button(Left,act,Span,41,"Zum Beet",()=>App.Inspect(tip.Site,true),true);  // ↳ Sonst gilt die Bedingung tip.Site>0
        else if(tip.Menu=="finance")Button(Left,act,Span,41,"Hofkasse prüfen",()=>OpenFinance(),true);  // ↳ Sonst gilt die Bedingung tip.Menu=="finance"
        else Button(Left,act,Span,41,tip.Menu=="supply"?"Vorräte prüfen":"Beet planen",()=>App.StartMenu(tip.Menu),true);  // ↳ Führt den Alternativzweig aus
        // Hofbuch, Dorfhandel, Handel und Wirkungskette führen in andere Fenster. Als Verweise ohne Platte
        // lassen sie den Vorschlag des Hofrats als einzige Handlung stehen. Eine offene Anfrage steht mit ihrem
        // Betrag in einer eigenen Zeile, so behält jeder Verweis seinen Pfeil (BP-105.05).
        int ways=act+59;  // ↳ Zeile der Verweise unter der Schaltfläche.
        if(ask==null){  // ↳ Ohne Anfrage drei Verweise in einer Zeile.
            LinkButton(Left,ways,104,43,"Hofbuch",()=>App.Open("ledger"));  // ↳ Hofbuch links.
            NoticeLink(Left+104,ways,145,43,"Dorfhandel",()=>App.Open("village"),control:"Dorfhandel");  // ↳ Dorfhandel in der Mitte.
            LinkButton(Left+249,ways,98,43,"Handel",()=>App.Open("shop"));  // ↳ Handel rechts.
        }else{  // ↳ Mit Anfrage zwei Verweise und darunter die Anfrage.
            LinkButton(Left,ways,170,40,"Hofbuch",()=>App.Open("ledger"));  // ↳ Hofbuch in der linken Hälfte.
            LinkButton(Left+177,ways,170,40,"Handel",()=>App.Open("shop"));  // ↳ Handel in der rechten Hälfte.
            NoticeLink(Left,ways+42,Span,37,$"Anfrage   ·   {Euro.Show(ask.Reward)}",()=>App.Open("village"),true,control:"Dorfhandel",  // ↳ Offene Anfrage mit Betrag, markiert bis zur Lieferung.
                advice:$"{Valley.Content.Buyers[ask.Buyer].Name}: {V.RequestOccasion(ask)}");  // ↳ Beim Zeigen nennt der Verweis Betrieb und Anlass der Anfrage (BP-065.30).
        }  // ↳ Ende der Verweise
        // Die Schaltfläche nennt die Lage, die auch die erste Zeile des Talboten nennt.
        // Beim Spätfrost zählt auch die erwartete Nacht, die der Talbote schon am Morgen ankündigt.
        string lead=V.LeadingChain;  // ↳ Initialisiert lead mit V.LeadingChain
        int stage=lead switch{"wet"=>V.WetStage,"frost"=>Math.Max(V.FrostStage,V.FrostTonight.Stage),_=>V.DryStage};  // ↳ Initialisiert stage mit den passenden Fall für lead
        string name=lead switch{"wet"=>Valley.WetStageName(stage),"frost"=>Valley.FrostStageName(stage),_=>Valley.DryStageName(stage)};  // ↳ Initialisiert name mit den passenden Fall für lead
        NoticeLink(Left,ways+48+trade,Span,37,stage>0?"Wirkungskette   ·   "+name:  // ↳ Wirkungskette unter den Verweisen.
            V.DryAftermath||V.WetAftermath||V.FrostAftermath?"Wirkungskette   ·   Erholung":"Wirkungsketten im Tal",  // ↳ Verknüpft die Teilausdrücke mit ||
            ()=>OpenChain(),stage>0,size:16,control:"Wirkungskette",advice:"Zeigt, wie Trockenheit, Dauerregen und Spätfrost auf Wasser, Ernte, Markt und Kundschaft wirken.");  // ↳ Übergibt ()=>OpenChain()
    }  // ↳ Ende von Paper
    // Text einer Zeile unter Meldungen: zwei Zeilen zu 15 Punkt in der Breite der Seitenleiste ohne Rand (BP-137.02).
    internal const int PostWidth=Span-20,PostSize=15,PostRows=2;  // ↳ Breite, Schriftgröße und Zeilen des Meldungstexts wie beim Zeichnen
    internal int PostLines(string text)=>Rows(text,PostWidth,PostSize).Count;  // ↳ Zeilen mit demselben Umbruch wie Paragraph, mehr als PostRows endet mit „…“
    void Inbox(){  // ↳ Definiert die Aktion Inbox
        Side($"{App.News.Count(n=>!n.Read)} ungelesen   ·   letzte 80 Einträge","Meldungen",581);  // ↳ Ruft Side auf
        Choice("notice",Left,226,Span,["Alle Meldungen","Ungelesen","Neu entdeckt","Ernte","Versorgung","Handel","Rückfragen und Fehler","Hof","Auszeichnungen"],notices,n=>{notices=n;newsPage=0;},"Gleichartige Ereignisse eines Tages werden zusammengefasst. Börse, Nachbarhöfe und Tagesnachfrage zu Waren, die dein Hof gerade nicht führt, stehen gelesen unter Handel.");  // ↳ Filter der Hofpost mit Erklärung, warum fremde Marktmeldungen nicht als neu zählen (BP-137.01).
        var feed=App.News.Where(n=>notices switch{  // ↳ Initialisiert feed mit eine Liste aus App.News.Where(n=>notices switch{ 0=>true…
            0=>true,1=>!n.Read,2=>n.Kind==BulletinKind.Discovery,3=>n.Kind==BulletinKind.Harvest,  // ↳ Für 0 gilt true
            4=>n.Kind==BulletinKind.Supply,5=>n.Kind==BulletinKind.Market,6=>n.Kind==BulletinKind.Warning,7=>n.Kind==BulletinKind.Farm,_=>n.Kind==BulletinKind.Honour  // ↳ Für 4 gilt n.Kind==BulletinKind.Supply
        }).ToList();  // ↳ Ende von anonyme Funktion
        newsPage=Math.Min(newsPage,Math.Max(0,(feed.Count-1)/3));  // ↳ Setzt newsPage auf den kleineren Wert aus (newsPage,Math.Max(0,(feed.Count-1)/3))
        if(feed.Count==0)Hint("Keine passenden Meldungen. Wechsle den Filter oder öffne die Möglichkeiten am Hof.",Left,314,Span,Fade);  // ↳ Ruft Hint auf, falls feed.Count==0
        int y=276;  // ↳ Initialisiert y mit 276
        foreach(var n in feed.Skip(newsPage*3).Take(3)){  // ↳ Verarbeitet jedes n aus feed.Skip(newsPage*3).Take(3)
            Box(Left,y,Span,102,n.Read?Ink:Deep);  // ↳ Ruft Box auf
            var tint=n.Warning?Warning:n.Read?Sub:Ochre;  // ↳ Initialisiert tint mit je nach n.Warning entweder Warning oder n.Read?Sub:Ochre
            Sign(NoticeSymbol(n),Left+19,y+17,21,tint);  // ↳ Ruft Sign auf
            if(!n.Read)Frame(new(Left,y,Span,102),new Color(tint,.61f),10);  // ↳ Ruft Frame auf, falls !n.Read
            T($"Tag {n.Day}   {n.Minutes/60:00}:{n.Minutes%60:00}   ·   "+(n.Read?"Gelesen":n.Warning?"Prüfen":"Neu")+(n.Count>1?" × "+n.Count:""),Left+36,y+17,187,14,tint);  // ↳ Ruft T auf
            void Read()=>App.UpdateGuidance(()=>V.Acknowledge(n));  // ↳ Definiert die lokale Funktion Read
            if(!n.Read)Button(Left+228,y+4,109,27,"Gelesen",Read,size:14);  // ↳ Bietet „Gelesen“ als Aktion an, falls !n.Read
            Paragraph(n.Text,Left+10,y+40,PostWidth,Milk,PostRows,PostSize,17);  // ↳ Text der Meldung in zwei Zeilen, dieselben Maße misst PostLines
            if(n.Site!=0&&V.By(n.Site)!=null)LinkButton(Left+9,y+68,100,27,"Zum Ort",()=>{Read();App.Inspect(n.Site,true);},size:14,across:true);  // ↳ Verweis zum Ort der Meldung, ↗ hinüber (BP-105.05).
            // Zeilenaktionen bleiben leise: Wege in andere Fenster sind Verweise ↗, nur „Gelesen“ bleibt eine Platte (BP-105.05).
            // Ungelesenes zeigen Rahmen und Farbton der Zeile.
            if(n.Kind==BulletinKind.Honour)LinkButton(Left+114,y+68,151,27,n.Path=="story"&&V.StoryOn?"Zur Talgeschichte":"Zur Hofchronik",()=>{Read();OpenChronicle(n);},size:14,across:true);  // ↳ Meldungen der Talgeschichte führen zu ihrem Kapitel, alle übrigen in die Hofchronik.
            else if(n.Path=="crew")LinkButton(Left+114,y+68,151,27,"Zum Personal",()=>{Read();OpenStaff();},size:14,across:true);  // ↳ Personalmeldungen führen ins Fenster Personal.
            else if(n.Path=="events")LinkButton(Left+114,y+68,151,27,"Zum Kalender",()=>{Read();App.Open("events");},size:14,across:true);  // ↳ Dorfleben führt in den Dorfkalender (BP-088.01).
            else if(n.Path=="memory")LinkButton(Left+114,y+68,151,27,"Zur Hofchronik",()=>{Read();OpenMemory();},size:14,across:true);  // ↳ Zu den Erinnerungen im Tal in der Hofchronik (BP-083.05).
            else if(n.Path=="projekt")LinkButton(Left+114,y+68,151,27,"Zum Vorhaben",()=>{Read();OpenProject();},size:14,across:true);  // ↳ Dorfprojekte führen ins Fenster „Dorfprojekt“ (BP-088.05).
            else if(n.Path=="friends")LinkButton(Left+114,y+68,151,27,"Zur Freundschaft",()=>{Read();OpenFriend(V.By(n.Site)?.Owner??0);},size:14,across:true);  // ↳ Briefe und Geburtstage aus dem Dorf führen zur Person.
            else if(n.Path==RegionHistory.Path)LinkButton(Left+114,y+68,151,27,"Zur Geschichte",()=>{Read();OpenOutskirts(true);},size:14,across:true);  // ↳ Entdeckte Orte führen zum Reiter „Geschichte“ im Umland (BP-093.03), ↗ hinüber wie die übrigen Wege.
            else if(Valley.NoticeChain(n.Path) is {} chain)LinkButton(Left+114,y+68,151,27,"Zur Kette",()=>{Read();OpenChain(chain:chain);},size:14,across:true);  // ↳ Meldungen einer Wirkungskette führen zu ihrer Kette.
            else if(n.Path==Valley.CarterPath)LinkButton(Left+114,y+68,151,27,"Zur Landkarte",()=>{Read();OpenCart(n);},size:14,across:true);  // ↳ Die Rückkehr des Fuhrmanns führt zur Landkarte (BP-012.07).
            else if(n.Path!="")LinkButton(Left+114,y+68,151,27,"Zur Möglichkeit",()=>{Read();OpenJourney(n.Path);},size:14,across:true);  // ↳ Übrige Meldungen mit Weg führen zur Möglichkeit.
            LinkButton(Left+270,y+68,67,27,"Text",()=>{Read();OpenNote(n);},size:14);  // ↳ Verweis zum ganzen Text der Meldung.
            y+=109;  // ↳ Ergänzt y um 109
        }  // ↳ Ende von Schleife über feed.Skip(newsPage*3).Take(3…
        Pager(feed.Count,newsPage,3,n=>newsPage=n,608);  // ↳ Ruft Pager auf
        LinkButton(Left,655,190,37,"Hinweise anpassen",()=>OpenJourney(settings:true),size:16);  // ↳ Verweis zu den Einstellungen der Hinweise, „Alle gelesen“ bleibt die Platte daneben (BP-105.05).
        Button(Left+197,655,150,37,"Alle gelesen",()=>App.UpdateGuidance(()=>{foreach(var n in feed)V.Acknowledge(n);}),  // ↳ Bietet „Alle gelesen“ als Aktion an
            blocked:(feed.Any(n=>!n.Read))?null:"Alle angezeigten Meldungen sind bereits gelesen.",size:16);  // ↳ Übergibt (feed.Any(n=>!n.Read))?null:"Alle…
    }  // ↳ Ende von Inbox
}  // ↳ Ende von Hud
