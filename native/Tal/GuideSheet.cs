using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // A guide is a temporary view. The open panel, selected object and drafts survive Back.
    string guideTopic="",guideNote="";  // ↳ Legt guideTopic, guideNote vom Typ string an
    readonly Stack<string> guideTrail=[];  // ↳ Initialisiert guideTrail mit []
    Dictionary<string,Opportunity> articles=[];  // ↳ Initialisiert articles mit []
    int guideTab,coursePage;  // ↳ Legt guideTab, coursePage vom Typ int an
    internal bool Explaining=>guideTopic!="";  // ↳ Explaining liefert guideTopic!=""
    internal string GuideTopic=>guideTopic;  // ↳ GuideTopic liefert guideTopic
    Site? GuideTerrace=>App.Panel=="info"&&App.Target is {Kind:"terrace",Owner:0} site&&  // ↳ Der Rückweg gilt nur am eigenen, noch ausgewählten Tisch.
        ChairFinish.Piece(App.TerracePart)?site:null;  // ↳ Gilt schon auf der Objektkarte vor dem ersten Entwurf.
    readonly List<(Rect2 bounds,string label,bool allowed,string? tip)> hints=[];  // ↳ Initialisiert hints mit []
    static readonly string[] guideTabs=["Anleitung","Lernwege","Begriffe","Unterstützung","Wissen","Hofrat"];  // ↳ Initialisiert guideTabs mit ["Anleitung","Lernwege","Begriffe"…
    string ContextTopic(){  // ↳ Definiert ContextTopic mit Rückgabetyp string
        if(GuideTerrace!=null||chairPaint!=null||ChairDraft!=null||App.GardenMove!=null)return "stuhl";  // ↳ Auch der freie Stuhlplatz öffnet die Hilfe für Sitzmöbel.
        if(stain!=null)return "lasur";  // ↳ F1 erklärt die ausgewählte Wand und den Direktauftrag.
        string? named=App.Target?.Kind;  // ↳ Initialisiert named mit App.Target?.Kind
        if(App.Panel is "info" or "context"&&F.Tiles.Find(t=>t.Id==App.Selected) is {} plot)  // ↳ Liefert je nach plot.Crop=="" entweder "sow" oder plot.Ready?"harve…, falls App.Panel is "info" or "context"&&F…
            return plot.Crop==""?"sow":plot.Ready?"harvest":S.Water.Need(plot)>0?"water":plot.Weed?"weed":"book";  // ↳ Liefert je nach plot.Crop=="" entweder "sow" oder plot.Ready?"harve…
        if(App.Panel=="flock"&&named==Pasture.Kind)return Pasture.Kind;  // ↳ F1 erklärt am Offenstall die Weidetiere statt der Hühner (BP-052.02).
        return App.Panel switch{  // ↳ Liefert den passenden Fall für App.Panel
            "hall" when receivingView=>"supplies",  // ↳ Das Einräumen gehört zum Lieferplan, unabhängig vom zuletzt besuchten Kassenreiter.
            "hall"=>hallTab switch{2=>"checkout",3 when V.PendingPurchase==null&&S.Retail?.LastSlip!=null=>"receipt",3=>"pickup",4=>"shopping_route",_=>"shopping_walk"},  // ↳ Für "hall" gilt den passenden Fall für hallTab
            "seeds" when planningSeed=>"seed_plan",  // ↳ Für "seeds" gilt "seed_plan"
            "shop" when materialSite>0=>"construction",  // ↳ Für "shop" gilt "construction"
            "shop" when shopping=>V.PendingPurchase==null?"supplies":"pickup",  // ↳ Für "shop" gilt je nach V.PendingPurchase==null entweder "supplies" oder "pickup"
            "shop"=>"sale","help" when waterBook=>waterPage switch{1=>"probe",2=>"soil",3=>"balance",_=>"mixture"},  // ↳ Für "shop" gilt "sale"
            "help" when journey&&Explanation.All.ContainsKey(journeyKey)=>journeyKey,  // ↳ Für "help" gilt journeyKey
            "camera"=>"camera","find"=>"search","graphics"=>"graphics","options" or "desk"=>"settings",  // ↳ Für "camera" gilt "camera"
            "build"=>App.Plan switch{"pot"=>"pots","path" or "fence"=>"paths","lamp"=>"lighting",_ when Explanation.All.ContainsKey(App.Plan)=>App.Plan,_=>"construction"},  // ↳ Für "build" gilt den passenden Fall für App.Plan
            "nature"=>"nature","morning"=>"morning","jobs" or "route"=>"work","zones"=>"zones","supply"=>"inventory","garden"=>"garden","seeds"=>"sow",  // ↳ Für "nature" gilt "nature"
            "station"=>"pump","waterplan" or "hose"=>"water","soil"=>"bodenart","staff"=>"crew","day"=>"rest","profiles"=>"saving",  // ↳ Die Bodenarten haben ein eigenes Thema, „soil“ bleibt die Salzbelastung im Wasserbuch (BP-136.01). Die Betriebsübersicht erklärt nicht mehr den Arbeitsplan, sie steht bei den gleichnamigen Themen.
            "village"=>"village","land"=>"land","terrain"=>"earth","flock"=>named=="hive"?"hive":"coop",  // ↳ Dorf, Land und Gelände haben eigene Themen. Die Tafel flock erklärt am Bienenstand die Imkerei und sonst den Hühnerstall (BP-052.01).
            "fishery"=>named=="lake"?"lake":named==Smokery.Kind?Smokery.Kind:"pond","catalog"=>"atlas","flora"=>"book","seedbank"=>"breeding",  // ↳ Die Tafel fishery erklärt am Dorfsee den See, an der Räucherkammer das Räuchern (BP-047.13) und sonst den Teich.
            "preserves"=>"kitchen","ledger"=>reviewTab switch{0=>"hofbuch",HarvestCalendarTab=>"harvest",1=>"history",2=>"night",3=>financeView switch{FinanceView.Taxes=>"tax",FinanceView.Cover=>"cover",FinanceView.Takeover=>"takeover",_=>"bank"},4=>"trial",ChronicleTab=>"chronicle",ChainTab=>"chain",EnterpriseTab=>"enterprise",OverviewTab=>"uebersicht",RulesTab=>"regeln",CausesTab=>"ursachen",_=>"history"},  // ↳ Verknüpft den Ernteplan mit der Erntehilfe und bewahrt die Hilfethemen der anderen Hofbuchseiten. Steuern, Versicherung und Hofübergabe der Hofkasse erklären ihr eigenes Thema, bisher kam dort die Hofkasse mit dem Kredit (BP-071.10, BP-136.01). Tagesbuch, Betriebsübersicht, Betriebsregeln und Ursachen ebenso, bis zum 23.12. kam dort der Zeitvergleich.
            "freight"=>routePage switch{1 or 9=>"cool",2 or 8=>"stock",3=>"slips",4=>"buyers",5=>"recycle",6=>"plans",7=>"dispatch",_=>"routes"},  // ↳ Für "freight" gilt den passenden Fall für routePage
            "inbox"=>"post","paper"=>"paper",  // ↳ Hofpost und Talbote. Wetterstation und Regenmesser erklären jetzt sich selbst statt des Talboten.
            "story" or "events" or "projekt" or FestTasks.Tool or "friends" or "boerse" or "rivals" or "umland" or "mixed" or "retreat" or "sky" or "rain" or "settlement" or "farm" or "karte" or Main.HouseTool=>App.Panel,  // ↳ Diese Fenster tragen ein gleichnamiges Hilfethema, auch Wetterstation, Regenmesser, Ortsentwicklung und die Betriebsübersicht. F1 und Hilfeband erklären das Fenster statt der allgemeinen Hilfe (BP-136.01), auch die Landkarte (BP-012.01).
            "help"=>"basics","context" or "info"=>named switch{  // ↳ Für "help" gilt "basics"
                "yard"=>"construction","pot"=>"pots","well"=>"water","market"=>"shopping_walk",Valley.HouseKind=>Main.HouseTool,  // ↳ Für "yard" gilt "construction"
                "hut"=>"inventory","house" or "inn"=>"buyers","shed"=>"shed","lamp" or "lantern"=>"lighting","path" or "fence"=>"paths","wood" or "border"=>"book","bed"=>"sow",  // ↳ Für "hut" gilt "inventory"
                _ when named!=null&&Explanation.All.ContainsKey(named)=>named,_=>"basics"},  // ↳ Für _ gilt named
            "" when View.Ego&&App.Tool=="look"=>"ego",  // ↳ Ohne Fenster und Werkzeug erklärt F1 die Ego-Ansicht statt der ersten Schritte. Werkzeuge ohne Fenster wie Jäten behalten ihr Thema.
            _=>App.Tool switch{"hoe"=>"garden","mow" or "mowbrush"=>"nature","feed" or "sow" or "weed" or "harvest" or "water"=>App.Tool,_=>"basics"}  // ↳ Ergänzt GuideSheet um _=>App.Tool…
        };  // ↳ Ende von ContextTopic
    }  // ↳ Ende von ContextTopic
    internal void ResetGuide(){  // ↳ Definiert die Aktion ResetGuide
        guideTopic=guideNote="";  // ↳ Setzt guideTopic auf guideNote=""
        ReviewPage=null;reviewSite=null;AfterPurchase=beforePurchase=null;ownExpense=0;offerPrice=null;objectWater=null;objectSite=0;  // ↳ Gibt beim Schließen Entwurf und Preisvergleich gemeinsam frei.
        ClearReadings();counsel=null;advicePage=0;customize=false;guideTab=0;glossQuery="";termKey="";termPage=0;articles.Clear();guideTrail.Clear();ClearCursor();hoverAge=0;  // ↳ Ruft ClearReadings auf
    }  // ↳ Ende von ResetGuide
    internal void Explain(string key="",int tab=0,string note=""){  // ↳ Definiert die Aktion Explain
        if(App.MustChoose||App.Field.Visible||App.Listening)return;  // ↳ Beendet den Aufruf, falls App.MustChoose||App.Field.Visible||App…
        if(!Explaining){  // ↳ Führt den Zweig aus, wenn !Explaining
            hits.Clear();articles=V.Possibilities().ToDictionary(x=>x.Key);  // ↳ Leert hits
            if(App.GardenMove is {} move&&articles.TryGetValue("stuhl",out var chair))  // ↳ Der Hilfelink darf die unbestätigte Lage nicht verlieren.
                articles["stuhl"]=chair with{Site=move.Table.Id,Link="Zurück zum Entwurf"};  // ↳ Benennt die Rückkehr zum Werkzeug eindeutig.
            if(GuideTerrace is {} terrace&&articles.TryGetValue("stuhl",out var seat))  // ↳ Anleitung und Kostenkarte erhalten denselben ortsbezogenen Rückweg.
                articles["stuhl"]=terrace.ChairColours.InStore(App.TerracePart)?  // ↳ Gelagerte Stücke haben weder Windlast noch einen aktiven Sitzplatz.
                    seat with{Site=terrace.Id,Link="Zurück zum Stück",Title="Im Möbellager",Detail="Farbe und Kennzeichen bleiben erhalten. Wähle die Terrasse oder einen neuen Platz."}:  // ↳ Beide Aufstellwege sind kostenlos.
                    App.TerracePart>=ChairFinish.Table?seat with{Site=terrace.Id,Link="Zurück zum Stück",Title=PieceKind(App.TerracePart),Detail="Farbe, Name und Stellplatz gehören nur diesem Stück."}:  // ↳ Keine Sitzanleitung am Kübel.
                    App.TerracePart==ChairFinish.Parasol&&chairPaint==null?  // ↳ Die Schirmkarte erklärt Windlast, die Farbansicht weiterhin die Gestaltung.
                    seat with{Site=terrace.Id,Link="Zurück zum Schirm",Title="Schirm und Wind",Detail="Die Karte schätzt die Böe am Mast. Die Windkraft in Newton (N) und ihre Angriffshöhe bestimmen das Kippmoment in Newtonmetern (Nm)."}:  // ↳ Die Einheiten beziehen sich auf denselben Standort.
                    seat with{Site=terrace.Id,Link=App.TerracePart==0?"Zurück zum Schirm":"Zurück zum Stuhl"};  // ↳ Die Hilfe führt zum selben Einzelstück zurück.
            guideTrail.Clear();guideNote=note;  // ↳ Leert guideTrail
            coursePage=Math.Max(0,Array.IndexOf(Valley.Courses.Keys.ToArray(),V.HelpState.Course))/8;  // ↳ Setzt coursePage auf Math.Max(0,Array.IndexOf(Valley.Courses…
        }  // ↳ Ende von Bedingung !Explaining
        if(key=="")key=ContextTopic();  // ↳ Setzt key auf ContextTopic(), falls key==""
        if(!articles.TryGetValue(key,out var article))throw new InvalidOperationException("Hilfethema fehlt · "+key);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !articles.TryGetValue(key,out var…
        if(Explaining&&key!=guideTopic&&guideTrail.Count<24)guideTrail.Push(guideTopic);  // ↳ Legt guideTopic auf guideTrail, falls Explaining&&key!=guideTopic&&guideTrail…
        guideTab=tab;guideTopic=key;ClearCursor();  // ↳ Setzt guideTab auf tab
        if(tab==6){  // ↳ Führt den Zweig aus, wenn tab==6
            offerPrice=key==ContextTopic()?Investment():null;  // ↳ Den Preis nur beim zugehörigen Hilfethema für die Wochenansicht anbieten.
            decision=CurrentCosts(key);outcome=Projection(key);  // ↳ Setzt decision auf CurrentCosts(key)
            remedy=NextFor(guideTrail.Count==0&&guideNote!=""?guideNote:article.Block,key);  // ↳ Setzt remedy auf NextFor(guideTrail.Count==0&&guideNote!…
            if(remedy==key)remedy=Explanation.All[key].First;  // ↳ Setzt remedy auf Explanation.All[key].First, falls remedy==key
        }DismissEdit();QueueRedraw();  // ↳ Ende von Bedingung tab==6
    }  // ↳ Ende von Explain
    void CloseGuide(){  // ↳ Definiert die Aktion CloseGuide
        hits.Clear();DismissEdit();ResetGuide();QueueRedraw();  // ↳ Leert hits
    }  // ↳ Ende von CloseGuide
    void GoToTopic(string key){  // ↳ Definiert die Aktion GoToTopic
        if(Dressing(key)){CloseGuide();return;}  // ↳ Ohne Verlust des Entwurfs direkt zur Garderobe zurückkehren
        if(key=="stuhl"&&(GuideTerrace!=null||App.GardenMove!=null)){CloseGuide();return;}  // ↳ Karte und laufender Stuhlentwurf bleiben hinter der Hilfe erhalten.
        CloseGuide();  // ↳ Ruft CloseGuide auf
        if(key=="shopping_walk"&&V.Cart!=null){EnterHall();return;}  // ↳ Führt den Zweig aus, wenn key=="shopping_walk"&&V.Cart!=null
        Launch(key);  // ↳ Ruft Launch mit key auf
    }  // ↳ Ende von GoToTopic
    internal bool GuideInput(InputEvent e){  // ↳ Definiert GuideInput mit Rückgabetyp bool
        if(!Explaining){  // ↳ Führt den Zweig aus, wenn !Explaining
            bool bedDraft=App.Tool=="hoe"&&App.Draft!=null&&App.Drag==null;  // ↳ Erst nach dem Loslassen darf F8 die Sperren des Beetentwurfs durchlaufen.
            if(e is InputEventKey{Pressed:true,Echo:false} k0&&!App.Listening&&!App.Field.Visible&&!App.MustChoose&&(!App.Drawing||bedDraft)&&!V.Resting){  // ↳ Eine offene Erklärung fängt Eingabe und Esc vor dem Zeichenwerkzeug ab.
                if(k0.Keycode==Key.F8){FocusReason(k0.ShiftPressed);}  // ↳ Führt den Zweig aus, wenn k0.Keycode==Key.F8
                else if(k0.Keycode==Key.F1){  // ↳ Sonst gilt die Bedingung k0.Keycode==Key.F1
                    string tip=FocusedHint();  // ↳ Initialisiert tip mit FocusedHint()
                    if(k0.ShiftPressed&&tip!=""){pinKey=HintTopic();pinText=tip;QueueRedraw();}  // ↳ Führt den Zweig aus, wenn k0.ShiftPressed&&tip!=""
                    else if(Dressing("saving"))Explain("saving");  // ↳ Die Tasten der Anprobe führen zur passenden Anleitung
                    else if(DeviceHelp)Explain("settings",0,tip);  // ↳ Auch mit Feldfokus erklärt F1 die beiden Zeitgrenzen und zeigt den Feldhinweis
                    else Explain(HintTopic(),tip==""?0:6,tip);  // ↳ Führt den Alternativzweig aus
                }else if(k0.CtrlPressed&&k0.Keycode==Key.K)Explain("",4);  // ↳ Ende von Bedingung k0.Keycode==Key.F1
                else if(reasonIndex>=0&&k0.Keycode is Key.Enter or Key.Space)Explain(HintTopic(),6,FocusedHint());  // ↳ Sonst gilt die Bedingung reasonIndex>=0&&k0.Keycode is Key.Enter or…
                else if(reasonIndex>=0&&k0.Keycode==Key.Escape)ClearCursor();  // ↳ Sonst gilt die Bedingung reasonIndex>=0&&k0.Keycode==Key.Escape
                else return false;  // ↳ Führt den Alternativzweig aus
                GetViewport().SetInputAsHandled();return true;  // ↳ Ruft GetViewport().SetInputAsHandled auf
            }  // ↳ Ende von Bedingung e is InputEventKey{Pressed:true…
            return false;  // ↳ Liefert false
        }  // ↳ Ende von Bedingung !Explaining
        if(guideTab is 2 or 4 or 9){  // ↳ Suche und Betragseingabe dürfen ihre Tastatureingabe selbst verarbeiten.
            // Let the focused Godot editor handle text. The main world has already yielded
            // input to this sheet, including pointer events over its clear/search buttons.
            if(e is InputEventMouse mouse&&FieldAt(mouse.Position))return true;  // ↳ Liefert true, falls e is InputEventMouse mouse&&FieldAt…
            if(Editing&&e is InputEventKey edit&&edit.Keycode is not (Key.F1 or Key.Escape or Key.F6))return true;  // ↳ Liefert true, falls Editing&&e is InputEventKey edit&&edit…
            if(e is InputEventMouseButton{Pressed:true})DismissEdit();  // ↳ Ruft DismissEdit auf, falls e is InputEventMouseButton{Pressed:true}
        }  // ↳ Ende von Bedingung guideTab is 2 or 4
        if(e is InputEventKey k&&k.Pressed&&!k.Echo){  // ↳ Führt den Zweig aus, wenn e is InputEventKey k&&k.Pressed&&!k.Echo
            if(k.Keycode is Key.Escape or Key.F1)CloseGuide();  // ↳ Ruft CloseGuide auf, falls k.Keycode is Key.Escape or Key.F1
            else if(k.CtrlPressed&&k.Keycode==Key.K){DismissEdit();guideTab=4;}  // ↳ Sonst gilt die Bedingung k.CtrlPressed&&k.Keycode==Key.K
            else if(k.Keycode==Key.Backspace&&guideTab==10)guideTab=6;  // ↳ Ohne Aktion zur Entscheidungskarte zurückkehren.
            else if(k.Keycode==Key.Backspace&&guideTab==8)guideTab=costReturn;  // ↳ Aus der Woche zum gewählten Umfang zurückkehren.
            else if(k.Keycode==Key.Backspace&&!Editing){if(guideTab!=0)guideTab=0;else if(guideTrail.Count>0)guideTopic=guideTrail.Pop();else CloseGuide();}  // ↳ Sonst gilt die Bedingung k.Keycode==Key.Backspace&&!Editing
            else KeyboardAction(k);  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Bedingung e is InputEventKey k&&k…
        if(e is InputEventMouseButton{Pressed:true} m){  // ↳ Führt den Zweig aus, wenn e is InputEventMouseButton{Pressed:true}…
            if(m.ButtonIndex==MouseButton.Left){ClearCursor();Click(m.Position);}  // ↳ Führt den Zweig aus, wenn m.ButtonIndex==MouseButton.Left
            if(m.ButtonIndex==MouseButton.Right)CloseGuide();  // ↳ Ruft CloseGuide auf, falls m.ButtonIndex==MouseButton.Right
        }  // ↳ Ende von Bedingung e is InputEventMouseButton{Press…
        GetViewport().SetInputAsHandled();return true;  // ↳ Ruft GetViewport().SetInputAsHandled auf
    }  // ↳ Ende von GuideInput
    // Der Kamerakurs misst Abstand und Blickrichtung ab dem Beginn jedes Schritts. Bisher blieb der Ausgangsabstand vom ersten
    // Versuch stehen, nach „Von vorn üben“ schloss der seither geänderte Abstand den Zoomschritt sofort ab (BP-136.04).
    int lessonStep=-1;  // ↳ Schritt des Kamerakurses, ab dem Abstand und Blickrichtung gemessen werden.
    internal void LessonTick(){  // ↳ Definiert die Aktion LessonTick
        if(V.HelpState.Course!="orientation"){lessonDistance=lessonYaw=null;lessonStep=-1;}  // ↳ Ohne Kamerakurs gilt keine Messung, ein neuer Kurs beginnt frisch.
        if(Explaining||App.MustChoose||V.HelpState.Course=="")return;  // ↳ Beendet den Aufruf, falls Explaining||App.MustChoose||V.HelpState…
        if(V.HelpState.Course=="orientation"){  // ↳ Führt den Zweig aus, wenn V.HelpState.Course=="orientation"
            int step=V.HelpState.Steps["orientation"];  // ↳ Aktueller Schritt des Kamerakurses.
            if(step!=lessonStep){lessonDistance=View.Distance;lessonYaw=View.Yaw;lessonStep=step;}  // ↳ Ein neuer Schritt, auch nach „Von vorn üben“, misst ab der jetzigen Ansicht.
            lessonDistance??=View.Distance;lessonYaw??=View.Yaw;  // ↳ Nach einem Lernweg aus der Liste ist die Messung zurückgesetzt und beginnt hier.
            if(step==0)lessonYaw=View.Yaw;  // ↳ Drehen im Zoomschritt zählt nicht schon für den Drehschritt.
        }  // ↳ Ende von Bedingung V.HelpState.Course=…
        string view=App.Panel switch{  // ↳ Initialisiert view mit den passenden Fall für App.Panel
            "" when V.HelpState.Course=="orientation"&&V.HelpState.Steps["orientation"]==0&&Math.Abs(View.Distance-lessonDistance.GetValueOrDefault())>.1f=>"camera",  // ↳ Für "" gilt "camera"
            "" when V.HelpState.Course=="orientation"&&V.HelpState.Steps["orientation"]==1&&Math.Abs(View.Yaw-lessonYaw.GetValueOrDefault())>.04f=>"turn",  // ↳ Für "" gilt "turn"
            "freight" when routePage==1=>"cold","freight" when routePage==6=>"plans",  // ↳ Für "freight" gilt "cold"
            "ledger" when reviewTab==1=>"history",  // ↳ Für "ledger" gilt "history"
            "seeds" when planningSeed=>"seed_demand",  // ↳ Für "seeds" gilt "seed_demand"
            "ledger" when reviewTab==3&&financeView==FinanceView.Rules=>"rules",  // ↳ Für "ledger" gilt "rules"
            "ledger" when reviewTab==3&&financeView==FinanceView.Plan=>"instalments",  // ↳ Für "ledger" gilt "instalments"
            "ledger" when reviewTab==2=>"night",_=>""  // ↳ Für "ledger" gilt "night"
        };  // ↳ Ende von LessonTick
        bool progressed=view!=""&&V.VisitGuideView(view);  // ↳ Initialisiert progressed mit view!=""&&V.VisitGuideView(view)
        if(progressed)App.GuidanceChanged();  // ↳ Ruft App.GuidanceChanged auf, falls progressed
        if((progressed||App.EvaluateCourse())&&V.Lesson==null){  // ↳ Führt den Zweig aus, wenn (progressed||App.EvaluateCourse())&&V…
            string key=V.HelpState.Course;  // ↳ Initialisiert key mit V.HelpState.Course
            App.Tell((V.HelpState.Progress(key).Skipped==0?"Lernweg abgeschlossen":"Mit Lücken beendet")+" · "+Valley.Courses[key].Name);  // ↳ Ruft App.Tell auf
        }  // ↳ Ende von Bedingung (progressed||App.EvaluateCourse(…
    }  // ↳ Ende von LessonTick
    (string key,string title) Advice(){  // ↳ Definiert Advice mit Rückgabetyp (string key,string title)
        if(V.PendingPurchase is {} p){  // ↳ Führt den Zweig aus, wenn V.PendingPurchase is {} p
            if(p.Leg==CargoLeg.Back)return ("pickup",p.OnBoard>0?$"{p.OnBoard} Stück unterwegs zum Markt · Geld bei Abgabe":$"{p.Total()-p.Delivered} Stück für die Rückgabe · Fahrt prüfen");  // ↳ Liefert ("pickup",p.OnBoard>0?$"{p.OnBoard} Stück…, falls p.Leg==CargoLeg.Back
            if(p.OnBoard>0)return ("pickup",$"{p.OnBoard} Stück unterwegs · Verfügbarkeit nach dem Entladen");  // ↳ Liefert ("pickup",$"{p.OnBoard} Stück unterwegs ·…, falls p.OnBoard>0
            return ("pickup",$"{p.Total()-p.Delivered} Stück bezahlt · Abholung prüfen");  // ↳ Liefert ("pickup",$"{p.Total()-p.Delivered} Stück…
        }  // ↳ Ende von Bedingung V.PendingPurchase is {} p
        if(ShoppingNow)return ("shopping_route","Die Regale werden besucht · Bezahlung erst an der Kasse");  // ↳ Liefert ("shopping_route","Die Regale werden…, falls ShoppingNow
        if(V.Cart?.Lines.Count>0)return ("checkout","Ware reserviert · Summe und Heimweg prüfen");  // ↳ Liefert ("checkout","Ware reserviert · Summe und…, falls V.Cart?.Lines.Count>0
        if(V.CreditWarning() is {} bill)return ("bank",bill);  // ↳ Liefert ("bank",bill), falls V.CreditWarning() is {} bill
        if(DueToday>0)return ("night",$"{DueToday} Stück heute fällig · Verkauf oder Küche prüfen");  // ↳ Liefert ("night",$"{DueToday} Stück heute fällig ·…, falls DueToday>0
        if(V.Capacity-V.Stock<=3)return ("inventory",$"Nur {Many(V.Capacity-V.Stock,"Platz","Plätze")} frei · Vorräte prüfen");  // ↳ Knappes Lager mit „1 Platz“ in der Einzahl (BP-105.06).
        if(MissingCare>0)return ("coop","Versorgung prüfen · im Stall fehlt Futter oder Wasser");  // ↳ Liefert ("coop","Versorgung prüfen · im Stall…, falls MissingCare>0
        var saline=V.SaltyBed();  // ↳ Initialisiert saline mit V.SaltyBed()
        if(saline!=null)return ("soil",Valley.Content.Goods[saline.Crop].Name+" · Salzbelastung prüfen");  // ↳ Liefert ("soil",Valley.Content.Goods[saline.Crop]…, falls saline!=null
        if(V.UrgentPlant() is {} hurt&&AllowAdvice("nature"))return ("nature",$"Belastung am Beet {hurt.Id} · Standort und Pflege prüfen");  // ↳ Liefert ("nature",$"Belastung am Beet {hurt.Id} ·…, falls V.UrgentPlant() is {} hurt&&AllowAdvice…
        if(F.Tiles.Any(t=>t.Ready))return ("harvest","Erntereif · Lagerplatz und Wege prüfen");  // ↳ Liefert ("harvest","Erntereif · Lagerplatz und…, falls F.Tiles.Any(t=>t.Ready)
        if(F.Tiles.Count==0)return ("garden","Erstes Beet anlegen · auf eigener Wiese beginnen");  // ↳ Liefert ("garden","Erstes Beet anlegen · auf…, falls F.Tiles.Count==0
        if(F.Tiles.Any(t=>t.Crop==""))return ("sow","Freie Beete · Kultur und Saatbedarf vergleichen");  // ↳ Liefert ("sow","Freie Beete · Kultur und…, falls F.Tiles.Any(t=>t.Crop=="")
        if(F.Tiles.Any(t=>S.Water.Need(t)>0))return ("water","Wasserbedarf · zuerst die Feuchte prüfen");  // ↳ Liefert ("water","Wasserbedarf · zuerst die…, falls F.Tiles.Any(t=>S.Water.Need(t)>0)
        if(V.Stock>0)return ("sale","Ernte eingelagert · Preis und Käufer vergleichen");  // ↳ Liefert ("sale","Ernte eingelagert · Preis und…, falls V.Stock>0
        return ("work","Arbeit und Wege prüfen");  // ↳ Liefert ("work","Arbeit und Wege prüfen")
    }  // ↳ Ende von Advice
    bool Dressing(string key)=>key=="saving"&&App.Panel=="profiles"&&closetDraft!=null;  // ↳ Die gespeicherte Hilfezuordnung außerhalb der Anprobe beibehalten
    string ShortContext(string key){  // ↳ Definiert ShortContext mit Rückgabetyp string
        if(App.Panel=="hall"&&receivingView)return "Lieferplan und Wareneingang";  // ↳ Verweist auf den geöffneten Lagergang statt auf einen erneuten Marktbesuch.
        if(Dressing(key))return "Wähle Arbeit oder Freizeit. Anziehen merkt beide Garnituren. Esc verwirft die Anprobe.";  // ↳ Den nächsten Schritt im aktiven Fenster nennen
        if(key==Main.HouseTool&&App.HouseFurnish)return "Wähle ein Stück in der Liste und klicke in einen Raum";  // ↳ Im Reiter „Einrichten“ der erste Schritt mit Möbeln statt mit Räumen.
        if(key==Main.HouseTool&&App.HouseLiving)return V.OwnHouse==null?"Baue zuerst ein Eigenheim":V.S.MovedIn?"Klicke einen Raum an und prüfe Nutzung und Wirkung":  // ↳ Im Reiter „Wohnen“ der nächste Schritt zum Einzug.
            V.MoveInBlock() is {} why?why.TrimEnd('.'):"Wähle „Hier wohnen“, dann schläfst du im Bett";  // ↳ Ohne erreichbares Bett der Grund aus dem Kern, sonst der Umzug.
        if(App.Panel is "shop" or "hall" or "build"&&Investment() is >0 and {} amount){  // ↳ Führt den Zweig aus, wenn App.Panel is "shop" or "hall" or…
            string warning=V.SpendingRisk(amount);  // ↳ Zuerst fehlendes Guthaben, dann Löhne, Kühlstrom und Police von heute, dann die Steuern des Abends, dann die nächste Rate, sonst die Kasse danach (BP-131.01).
            return $"{Euro.Show(amount)}   ·   {warning}   ›";  // ↳ Liefert $"{Euro.Show(amount)} · {warning} ›"
        }  // ↳ Ende von Bedingung App.Panel is "shop" or "hall" or…
        if(key=="cool"&&App.Panel=="freight"){  // ↳ Der nächste Schritt hängt vom gewählten Schuppen und der angezeigten Seite ab.
            if(routePage==9)return "Stufe und Limit vergleichen · erst Übernehmen ändert den Betrieb";  // ↳ Eine Probe ist unverbindlich.
            if(fridge==0)return "Zuerst einen Schuppen planen · für die Dorfrunde reicht das Hoflager";  // ↳ Ohne Standort lässt sich noch keine Zelle einbauen.
            if(V.Cold(fridge) is not {} room)return "Unter Ausbau & Wartung eine Kühlzelle einbauen";  // ↳ Der gewählte Schuppen ist noch leer.
            if(stripChoice!=null)return "Rückbau prüfen · auch Dach, Speicher und Ladung gehen verloren";  // ↳ Die Entscheidung kostet den installierten Ausbau.
            if(ColdTab==2)return "Kühlplätze und Verschleiß am gewählten Schuppen prüfen";  // ↳ Keine pauschale Kaufempfehlung bei vorhandener Zelle.
            if(ColdTab==1)return room.Solar?"Ertrag vom Dach und Netzbezug für die Nacht vergleichen":"Solardach prüfen · der Speicher braucht ein Dach";  // ↳ Speicher ist erst nach der Montage nutzbar.
            return "Stufen vergleichen · welche Ware bleibt bis morgen frisch?";  // ↳ Der Betrieb zeigt die Folgen für die eingelagerten Chargen.
        }  // ↳ Für andere Ansichten gilt die allgemeine Kurzhilfe.
        // Unterseiten des Hofbuchs nennen ihren eigenen Schritt (BP-136.01): der Absatz der Betriebsübersicht, offene Vorschläge der Betriebsregeln
        // und die Warum-Fragen unter Ursachen. Sonst stünde dort der erste Schritt der Hauptseite, etwa die Zeilen der Übersicht.
        if(App.Panel=="ledger"&&key=="uebersicht"&&reviewTab==OverviewTab&&saleList!=null)  // ↳ Nur auf der Seite „Absatz prüfen“.
            return DisplayedOutletReview==null?"Säe ein Beet aus oder merke eine freie Fläche im Saatplan":"Wähle links eine Kultur und vergleiche Preis und Kaufanfrage mit der frühesten Reife";  // ↳ Ohne Ernte der Weg zur ersten wie auf der Seite, sonst der Vergleich.
        if(App.Panel=="ledger"&&key=="regeln"&&reviewTab==RulesTab&&rulePane==1&&OpenOffers()>0)return "Bestätige einen Vorschlag mit „Ausführen“ oder verwirf ihn mit „×“";  // ↳ Nur unter „Vorschläge“ mit offenem Vorschlag.
        if(App.Panel=="ledger"&&key=="ursachen"&&reviewTab==CausesTab&&causeMode==1&&!fromHarvestCalendar)return "Wähle links eine Frage und rechts eine ihrer Ursachen, darunter steht der Rat dazu";  // ↳ Reiter „Betrieb“ wie in CausesWindow, aus dem Ernteplan bleibt das Beet.
        return HereStep(key);  // ↳ Erster Schritt, im offenen Fenster des Themas ohne den Weg dorthin (BP-136.01).
    }  // ↳ Ende von ShortContext
    // Bisher stand etwa in der offenen Hofchronik „Öffne das Hofbuch und wähle „Hofchronik““. In „Möglichkeiten am Hof“ und ohne Fenster bleibt der Weg (BP-136.01).
    // Saatgut und Gießen nennen im gewählten Werkzeug ebenso den Schritt dort. Objekthilfe und Weltmenü eines Beets sowie der Schlauchwagen führen
    // zum selben Thema, das Werkzeug ist dort aber noch nicht gewählt. Dort bleibt der Weg.
    // Ebenso im Bauplan einer Anlage und an der Regenstation ohne Station: Dort entsteht die Anlage erst. Bisher nannte die
    // Kurzhilfe im offenen Fenster von Teich, Stall oder Räucherkammer den Bau, etwa „Plane einen Teich“.
    string HereStep(string key){  // ↳ Erster Satz der Anleitung für Kurzhilfe und Hinweisband.
        var e=Explanation.All[key];  // ↳ Anleitung des Themas.
        bool open=App.Panel switch{""=>false,"help"=>waterBook,"info" or "context" or "hose" or "build"=>false,"station"=>StationBuilt,_=>true};  // ↳ Ein Fenster ist offen. Im Hilfefenster zählt nur das Wasserbuch, „Möglichkeiten am Hof“ nennen weiter den Weg. Objekthilfe, Weltmenü und Schlauchwagen sind nicht das Werkzeug ihres Themas, der Bauplan und die Regenstation ohne Station nicht das Fenster der Anlage.
        bool here=e.Path!=""&&open&&ContextTopic()==key;  // ↳ Das Fenster des Themas ist offen, im Wasserbuch etwa die Seite „Boden“.
        return (here?e.Here:e.Steps).Split(". ")[0];  // ↳ Im Fenster der Schritt dort, sonst der Weg.
    }  // ↳ Ende von HereStep
    static readonly float[] RibbonCuts=[220.5f,1107.5f,1332.5f];  // ↳ Initialisiert RibbonCuts mit [220.5f,1107.5f,1332.5f]
    void GuideRibbon(){  // ↳ Definiert die Aktion GuideRibbon
        if(App.MustChoose||App.Field.Visible||App.Photo)return;  // ↳ Beendet den Aufruf, falls App.MustChoose||App.Field.Visible||App…
        var h=V.HelpState;  // ↳ Initialisiert h mit V.HelpState
        // Großes Fenster ist jedes offene Fenster außer den Seitenfenstern (Layout.IsSide) und dem Weltmenü, wie in den Regeln
        // von LintFaces. Bisher stand hier eine eigene Liste ohne die Landkarte: Über ihrem Kopf lag das Hinweisband.
        if(App.Panel is not ("" or "context")&&!InPanel){  // ↳ Unter jedem großen Fenster, auch unter Landkarte und Pflanzenverlauf, steht der ruhige Streifen statt des Bands über dem Fensterkopf.
            var k=ContextTopic();  // ↳ Initialisiert k mit ContextTopic()
            // Unter einem Fenster steht ein einziger ruhiger Streifen statt einzelner Platten: links die
            // Hilfe, in der Mitte der nächste Schritt, rechts Wissen und Hofrat. Feine Striche trennen sie.
            void Strip(float x,float w,string title,Action run,string id,int size=16)=>  // ↳ Definiert die lokale Funktion Strip
                FaceButton(FaceRole.Flat,new(x,853,w,38),title,run,false,true,size,id,null);  // ↳ Ruft FaceButton auf
            if(App.NoteTime<=0){  // ↳ Führt den Zweig aus, wenn App.NoteTime<=0
                Card(24,853,1550,38,Pine,12);  // ↳ Ruft Card auf
                foreach(float cut in RibbonCuts)DrawLine(new(cut,862),new(cut,882),new Color(Botanical.Edge,.5f),1);  // ↳ Verarbeitet jedes cut aus RibbonCuts
                string captionText=pinText!=""?pinText:ShortContext(k);  // ↳ Initialisiert captionText mit je nach pinText!="" entweder pinText oder ShortContext(k)
                if(V.Lesson==null&&(h.Prompt||pinText!=""))Strip(227,874,captionText,()=>Explain(pinText!=""?pinKey:k,pinText==""&&Dressing(k)?0:6,pinText),"Hier mehr erfahren",15);  // ↳ Ruft Strip auf, falls V.Lesson==null&&(h.Prompt||pinText!="")
                Strip(1113,213,"Wissen   Strg + K",()=>Explain(k,4),"Wissen suchen");  // ↳ Ruft Strip auf
                Strip(1338,236,pinText!=""?"Kurzinfo lösen":"Hofrat",()=>{if(pinText!="")pinText="";else Explain(k,5);},"Rat im Menü");  // ↳ Ruft Strip auf
            }else Card(24,853,190,38,Pine,12);  // ↳ Ende von Bedingung App.NoteTime<=0
            Strip(24,190,"?   Hier helfen   F1",()=>Explain(k),"Kontexthilfe");  // ↳ Ruft Strip auf
            if(App.NoteTime<=0&&V.Lesson is {} step)Strip(227,635,"Lernweg   ·   "+step.Task,()=>Explain(step.Topic),"Lernschritt",15);  // ↳ Ruft Strip auf, falls App.NoteTime<=0&&V.Lesson is {} step
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung App.Panel is "graphics" or…
        // Neben einem links angedockten Seitenfenster rückt die Navigation hinter das Fenster (FarmHud). Das Band über dem Hof rückt
        // dann mit und beginnt hinter ihr. Bisher lag es über der Navigation, etwa über „Hof“ (BP-105.05).
        float dx=Math.Max(0,navArea.End.X+10-577);  // ↳ Verschiebung im Bild, 0 bei Fenster rechts, ohne Fenster oder mit schmaler Navigation.
        if(dx>0){BeginBlock(new(dx,0));SideRibbon(h);EndBlock();}else SideRibbon(h);  // ↳ Treffer und Flächen des Bands liegen danach an der verschobenen Stelle.
    }  // ↳ Ende von GuideRibbon
    void SideRibbon(GuidanceOptions h){  // ↳ Band über dem Hof und neben Seitenfenstern, in den Koordinaten des Bands.
        if(App.NoteTime>0&&View.InCloseUp||InPanel&&panelRect.Intersects(ScreenRect(new Rect2(576,116,553,51))))return;  // ↳ Ohne Band, wenn das Seitenfenster die Stelle des Bands im Bild deckt.
        if(App.Panel=="context")return;  // ↳ Beendet den Aufruf, falls App.Panel=="context"
        // Morgengruß und Erfolgskarte stehen an derselben Stelle wie das Band.
        if(App.WakeTime>0&&App.Panel==""&&App.Tool=="look"&&!V.Busy||Celebrating)return;  // ↳ Beendet den Aufruf, falls App.WakeTime>0&&App.Panel==""&&App.Tool=…
        if(pinText!=""){  // ↳ Führt den Zweig aus, wenn pinText!=""
            Button(577,118,499,45,pinText,()=>Explain(pinKey,6,pinText),false,true,true,16,"Fixierte Kurzinfo");  // ↳ Bietet „Fixierte Kurzinfo“ als Aktion an
            Button(1083,118,48,45,"×",()=>pinText="",false,true,true,19,"Kurzinfo lösen");return;  // ↳ Bietet „×“ als Aktion an
        }  // ↳ Ende von Bedingung pinText!=""
        // Auf dem leeren Hof geht die Begrüßung jedem anderen Hinweis vor.
        if(WelcomeDue){WelcomeCard();return;}  // ↳ Führt den Zweig aus, wenn WelcomeDue
        if(h.Goal is {} goal&&!h.GoalHidden&&App.Panel==""&&App.Tool=="look"&&!App.Drawing&&h.Pinned==""&&  // ↳ Das Vorhaben erscheint nur auf dem freien Hof ohne angehefteten Hilfeartikel.
           (h.Course==""||V.Lesson==null)&&V.CreditWarning()==null&&V.PendingPurchase==null&&V.Stock<V.Capacity-3&&DueToday==0){  // ↳ Lernschritt, fällige Lieferung und akute Warnungen haben Vorrang. Die Tageszeile bleibt immer getrennt.
            Button(577,118,499,45,GoalTitle(goal)+"   ›   "+GoalTip(goal),()=>ContinueGoal(goal),false,true,true,16,"Zum Vorhaben",GoalTip(goal));  // ↳ Ermittelt beim Öffnen neu, wo der Hof fortsetzen kann.
            Button(1083,118,48,45,"×",()=>Prefs(V.HelpState with{GoalHidden=true}),false,true,true,19,"Vorhaben ausblenden","Über Möglichkeiten und Eigene Vorhaben wieder anzeigen.");return;  // ↳ Das Ausblenden beendet weder den Lernweg noch das gewählte Ziel.
        }  // ↳ Ende des freiwilligen Hinweises.
        string caption,key;  // ↳ Legt caption, key vom Typ string an
        if(h.Course!=""){  // ↳ Führt den Zweig aus, wenn h.Course!=""
            var c=Valley.Courses[h.Course];int n=h.Steps[h.Course];  // ↳ Initialisiert c mit Valley.Courses[h.Course]
            if(V.Lesson is not {} l){  // ↳ Führt den Zweig aus, wenn V.Lesson is not {} l
                string state=h.Progress(h.Course).Skipped==0?"✓   ":"Mit Lücken   ·   ";  // ↳ Initialisiert state mit je nach h.Progress(h.Course)… entweder "✓ " oder "Mit Lücken · "
                Button(577,118,450,45,state+c.Name+"   ›",()=>Explain("",1),false,true,true,16,"Lernschritt");  // ↳ Bietet „Lernschritt“ als Aktion an
                Button(1034,118,56,45,"×",()=>App.UpdateGuidance(()=>V.StudyCourse("")),false,true,true,19,"Lernweg ausblenden");return;  // ↳ Bietet „×“ als Aktion an
            }  // ↳ Ende von Bedingung V.Lesson is not {} l
            caption=$"{n+1}/{c.Steps.Length}   ·   "+l.Task;key=l.Topic;  // ↳ Setzt caption auf $"{n+1}/{c.Steps.Length} · "+l.Task
        }else if(h.Pinned!=""){key=h.Pinned;caption="Angeheftet    ·    "+Explanation.All[key].Tags.Split(' ')[0]+"    ›";}  // ↳ Ende von Bedingung h.Course!=""
        else if(InPanel&&!App.Drawing&&h.Prompt&&h.Level!=HelpLevel.Experte){  // ↳ Sonst gilt die Bedingung InPanel&&!App.Drawing&&h.Prompt&&h.Level!…
            key=ContextTopic();  // ↳ Setzt key auf ContextTopic()
            string title=App.Panel=="inbox"?"Hofrat   ·   Dringlichkeit und Lösungen":App.Panel=="info"?"Objekthilfe   ·   Zustand und nächste Schritte":ShortContext(key);  // ↳ Initialisiert title mit je nach App.Panel=="inbox" entweder "Hofrat ·… oder App.Panel=…
            Button(577,118,553,45,"?   "+title+"    F1",()=>Explain(key,App.Panel=="inbox"?5:App.Panel is "info" or "build"||App.Panel=="hall"&&hallTab==2?6:0),false,true,true,16,"Kontexthilfe");return;  // ↳ Bietet „Kontexthilfe“ als Aktion an
        }else if(h.Prompt&&h.Level==HelpLevel.Einsteiger&&ContextTopic() is not ("basics" or "ego")){  // ↳ Kontext für Werkzeuge und Fenster. Auf dem freien Hof und in der Ego-Ansicht bleiben Rat und Warnungen.
            key=ContextTopic();caption=HereStep(key)+" ›";  // ↳ Thema des offenen Fensters, das Band nennt den ersten Schritt dort (BP-136.01).
        }else if(h.Advice&&(h.Level==HelpLevel.Einsteiger||V.CreditWarning()!=null||V.PendingPurchase!=null||V.Stock>=V.Capacity-3||DueToday>0)){  // ↳ Ende von Bedingung h.Prompt&&h.Level==HelpLevel…
            (key,caption)=Advice();  // ↳ Setzt (key,caption) auf Advice()
        }else if(h.Prompt&&F.Tiles.Count==0&&F.Day==1&&h.Read.Count==0&&h.Steps.Count==0&&App.Panel==""&&!App.Drawing&&App.Tool=="look"){  // ↳ Ende von Bedingung h.Advice&&(h.Level==HelpLevel…
            Button(577,118,317,45,"Erste Schritte   ·   Lernweg wählen",()=>Explain("basics",1),false,true,true,17,"Lernwege");return;  // ↳ Bietet „Erste Schritte  ·  Lernweg wählen“ als Aktion an
        }else return;  // ↳ Ende von Bedingung h.Prompt&&F.Tiles.Count==0&&F…
        if(h.Course==""&&h.Pinned==""&&!AllowAdvice(key))return;  // ↳ Beendet den Aufruf, falls h.Course==""&&h.Pinned==""&&!AllowAdvice…
        Button(577,118,511,45,caption,()=>Explain(key,h.Course==""&&h.Pinned==""&&h.Advice?5:0),false,true,true,16,"Lernschritt");  // ↳ Bietet „Lernschritt“ als Aktion an
        Button(1094,118,41,45,"×",()=>{  // ↳ Bietet „×“ als Aktion an
            if(h.Course!="")App.UpdateGuidance(()=>V.StudyCourse(""));  // ↳ Ruft App.UpdateGuidance mit ()=>V.StudyCourse("") auf, falls h.Course!=""
            else if(h.Pinned!="")Prefs(h with{Pinned=""});  // ↳ Sonst gilt die Bedingung h.Pinned!=""
            else Explain(key,3);  // ↳ Führt den Alternativzweig aus
        },false,true,true,19,"Hinweis bearbeiten");  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von SideRibbon
    bool AllowAdvice(string key){  // ↳ Definiert AllowAdvice mit Rückgabetyp bool
        var shelf=V.HelpState.Library;  // ↳ Initialisiert shelf mit V.HelpState.Library
        return shelf==null||!shelf.Understood.Contains(key)&&!shelf.Silent.Contains(key switch{  // ↳ Liefert shelf==null||!shelf.Understood.Contains…
            "bank" or "history"=>AdviceGroup.Geld,"stock" or "sale" or "inventory" or "night"=>AdviceGroup.Vorrat,  // ↳ Für "bank" or "history" gilt AdviceGroup.Geld
            "pickup" or "shopping_route" or "checkout"=>AdviceGroup.Transport,"mixture" or "soil"=>AdviceGroup.Wasser,  // ↳ Für "pickup" or "shopping_rout… gilt AdviceGroup.Transport
            "water" or "coop" or "harvest" or "nature"=>AdviceGroup.Pflege,_=>AdviceGroup.Entdecken  // ↳ Für "water" or "coop" or… gilt AdviceGroup.Pflege
        });  // ↳ Ende von AllowAdvice
    }  // ↳ Ende von AllowAdvice
    void Prefs(GuidanceOptions h)=>App.UpdateGuidance(()=>V.ConfigureGuide(h));  // ↳ Prefs liefert App.UpdateGuidance(()=>V.ConfigureGuide(h)…
    void GuideSheet(){  // ↳ Definiert die Aktion GuideSheet
        hitStart=0;  // ↳ Setzt hitStart auf 0
        Card(144,66,1312,768,Milk,23);  // ↳ Ruft Card auf
        T("WEGWEISER     /     "+S.Name,184,106,213,16,Green);  // ↳ Ruft T auf
        T("Hilfe am Hof",184,147,211,29,Ink,false,true);  // ↳ Zeichnet den Text „Hilfe am Hof“
        for(int i=0;i<guideTabs.Length;i++){  // ↳ Wiederholt den Schritt, solange i<guideTabs.Length
            int tab=i;  // ↳ Initialisiert tab mit i
            TabButton(406+136*i,102,129,45,guideTabs[i],()=>{guideTab=tab;ClearCursor();DismissEdit();},guideTab==tab,size:16);  // ↳ Ruft TabButton auf
        }  // ↳ Ende von Zählschleife
        LinkButton(1225,102,205,45,"Zurück ins Spiel   Esc",CloseGuide,false,true,true,16,"Hilfe schließen");  // ↳ Ruft LinkButton auf
        DrawLine(new(184,184),new(1416,184),Line,2);  // ↳ Ruft DrawLine auf
        var h=V.HelpState;  // ↳ Initialisiert h mit V.HelpState
        if(guideTab==0)GuideArticle(articles[guideTopic],h);  // ↳ Ruft GuideArticle auf, falls guideTab==0
        if(guideTab==1)GuideCourses(h);  // ↳ Ruft GuideCourses mit h auf, falls guideTab==1
        if(guideTab==2)GuideGlossary();  // ↳ Ruft GuideGlossary auf, falls guideTab==2
        if(guideTab==3)GuideSettings(h);  // ↳ Ruft GuideSettings mit h auf, falls guideTab==3
        if(guideTab==4)Knowledge(h);  // ↳ Ruft Knowledge mit h auf, falls guideTab==4
        if(guideTab==5)AdviceBoard(h);  // ↳ Ruft AdviceBoard mit h auf, falls guideTab==5
        if(guideTab==6)DecisionCard(articles[guideTopic]);  // ↳ Ruft DecisionCard mit articles[guideTopic] auf, falls guideTab==6
        if(guideTab==10)ObjectAdvice();  // ↳ Vom ausgewählten Objekt zur konkreten Handlung wechseln.
        if(guideTab==9)ExpenseEntry();  // ↳ Eigenen Betrag bei Bedarf eingeben.
        if(guideTab==8)ExpenseWindow();  // ↳ Die gemeinsame Rechnung für F1 und Bauvergleich öffnen.
        if(guideTab==7)BuildReviewWindow();  // ↳ Zeichnet die pausierte Bauvorschau im Wegweiser.
    }  // ↳ Ende von GuideSheet
    internal (string Steps,string Risk) ToolHelp(string key){  // ↳ Erklärt zuerst das aktive Werkzeug und die Folgen der nächsten Handlung.
        if(key=="stuhl"&&GuideTerrace?.ChairColours.InStore(App.TerracePart)==true)return ("Suche im Hof nach „Eingelagert“ oder dem Namen des Stücks. Jeder Treffer öffnet seine eigene Karte.","„Zurückstellen“ bringt es auf die Terrasse. Mit „Frei stellen“ wählst du einen neuen Ort. Ein Abbruch lässt es im Lager.");  // ↳ Der Hinweis führt auch ohne eine Weltmarke zum richtigen Stück.
        if(key=="stuhl"&&(App.GardenMove?.Number>=ChairFinish.Table||App.TerracePart>=ChairFinish.Table))return ("„Frei stellen“ und auf die Wiese klicken. Mit Strg und Pfeiltasten zentimeterweise verschieben, am Griff drehen und mit Enter bestätigen.","„Zurückstellen“ bringt das Stück auf die Terrasse. Name, Anstrich und der Strauß am Tisch bleiben erhalten.");  // ↳ Eigene Hilfe für Tisch und Kübel.
        if(Dressing(key))return ("Wähle Arbeit oder Freizeit. Mit den Pfeilen drehst du die Figur. Regen zeigen schaltet die Jacke zur Probe ein oder aus. Ziehe zuletzt die gewünschte Garnitur an.",  // ↳ Entwurf und Bestätigung unterscheiden
            "Anziehen übernimmt beide Garnituren kostenlos. Esc in der Garderobe verwirft die Anprobe. Erde bleibt bis zum Morgen an der jeweiligen Kleidung.");  // ↳ Den Fachwechsel und die Dauer der Spuren erklären
        if(key=="stuhl"&&App.GardenMove?.Number==ChairFinish.Parasol)return ("Klicke auf die Wiese. Ziehe den Sockel und drehe den Schirm am goldenen Griff. Der Kreis zeigt, wie weit das Dach reicht.","Auch gefaltet bleibt der Platz zum Öffnen reserviert. „Platzieren“ oder Enter bestätigt. „Abbrechen“ verwirft die Vorschau.");  // ↳ Der Dachkreis in der Stellvorschau gilt unabhängig von der sichtbaren Faltung.
        if(key=="stuhl"&&App.GardenMove!=null)return ("Wiese anklicken, Stuhl ziehen und am goldenen Griff drehen. Mit Strg und Pfeiltasten stellst du ihn auf den Zentimeter genau.","Lass den Zugang frei. „Platzieren“ oder Enter bestätigt. Esc beendet zuerst einen laufenden Zug. „Abbrechen“ verwirft den Entwurf.");  // ↳ Die Hilfeseite beschreibt die konkrete Aktion in der freien Vorschau.
        if(key=="stuhl"&&GuideTerrace!=null&&App.TerracePart==ChairFinish.Parasol&&chairPaint==null)  // ↳ Die freie Aufstellung und der Farbentwurf haben eigene Hilfetexte.
            return ("„Zuklappen“ verringert die Windlast. Der Schatten am Beet hängt vom Sonnenstand ab. Vergleiche vorher den Wert „Offen“ bei derselben Böe mit dem Modellwert.",  // ↳ Gegenüberstellung beider Stellungen ohne automatische Aktion.
                "Der Platz zum Öffnen bleibt reserviert. Der Modellwert ist keine reale Sicherheitsgrenze. Der Schirm schließt sich nicht von selbst und nimmt keinen Schaden.");  // ↳ Die Empfehlung bleibt eine reine Entscheidungshilfe.
        if(key=="stuhl"&&GuideTerrace!=null)  // ↳ Zeigt die Hilfe für das getroffene Möbel statt einer gemeinsamen Auswahl.
            return App.TerracePart==0?("„Frei stellen“ bringt den Schirm in den Garten, „Zum Tisch“ zurück. „Gestalten“ ändert Stoff, Kontrast, Muster oder Mast.","Die Vorlage ist kostenlos. Erst der Farbauftrag kostet Geld. Unter „Kennzeichen“ gibst du dem Schirm einen Namen."):  // ↳ Sowohl am Tisch als auch im Garten bleibt der Schirm selbst das Ziel der Gestaltung.
                ("„Frei stellen“ versetzt den Stuhl in den Garten, „Zum Tisch“ holt ihn zurück. „Hier sitzen“ pausiert 30 Minuten, ohne den Pausenplatz zu wechseln.","„Pipette“ merkt die Farbe. „Ziel wählen“ zeigt den anderen Stuhl. Klicke ihn an, wähle „Gestalten“, dasselbe Material und „Übertragen“.");  // ↳ Der andere Stuhl ist auch bei getrennten Standorten direkt erreichbar.
        var info=Explanation.All[key];  // ↳ Ermittelt info für GuideSheet.
        if(key=="settings"&&DeviceHelp&&draftDevice==Device&&GardenDelay is {Length:>0} delay)  // ↳ Nur das aktuelle gespeicherte Profil erklärt die Beobachtung im Hof.
            return (delay+" Auch nach sechs schnellen Testantworten gilt die Frist im Spiel.",  // ↳ Benennt die betroffene Hilfe trotz eines erfolgreichen Kurztests.
                "Das Dienstlimit zählt die Warteschlange mit. Du kannst sofort selbst wählen. Eine frische gültige Antwort derselben Hilfe vor der Frist löscht den Hinweis.");  // ↳ Eine andere Hilfe oder eine bereits gespeicherte Antwort genügt nicht.
        if(key=="settings"&&DeviceHelp)  // ↳ Lässt die allgemeine Bedienhilfe außerhalb des Gerätefensters unverändert
            return ("Unter „Leistung und Test“ wählst du CPU, GPU oder Hybrid passend zum Dienst. Das Profil prüft nur die Last. "+  // ↳ Die Auswahl verlagert keine Berechnung auf die Grafikkarte.
                (draftDevice!=Device?"Entwurf noch nicht aktiv. Vor dem Test speichern.":  // ↳ Eine offene Änderung hat Vorrang vor Ratschlägen zum gespeicherten Profil.
                DeviceBenchmark.IsSmallestPackage(Device)?"Du nutzt das kleinste Paket. Teste bei weniger Last.":  // ↳ Vermeidet einen Widerspruch zur Empfehlung der Geräteprobe.
                Array.IndexOf(setupNames,Device.Name)<0?"Teste dein eigenes Modell bei weniger Last.":"Speichere und teste bei Bedarf ein kleineres Modell."),  // ↳ Ordnet eigene Modellkennungen keiner Paketgröße zu.
                "Das Dienstlimit zählt die Warteschlange mit. Die Gartenhilfe wartet 1,4 s oder 3 s. Die frühere Grenze gilt. Du kannst sofort selbst wählen.");  // ↳ Die eigene Entscheidung bleibt auch während der Beratung frei
        if(key=="harvest"&&App.Panel=="ledger"&&reviewTab==HarvestCalendarTab)  // ↳ Beschreibt die Prognose getrennt vom Erntewerkzeug.
            return ("Wähle links den frühesten Erntetag. Über Zum Beet gelangst du zur Pflanze. Unter Ursachen siehst du, wie Güte und Menge entstehen. Blättere bei vielen Beeten weiter.",  // ↳ Erklärt Auswahl, Blättern und den direkten Weg zum Beet.
                "Jedes Beet steht einmal im Plan. Es zählt die nächste Ernte. Fehlendes Wasser oder eine Wachstumspause können den Termin verschieben.");  // ↳ Verhindert eine Verwechslung der Prognose mit einer fest zugesagten Lieferung.
        if(key=="pump"&&App.Panel=="station"&&App.Station!=null)  // ↳ Am bestehenden Gerät den freiwilligen Anschluss erklären.
            return ("Wähle unter Solarstrom einen Speicher und unter Programm bis zu 9 m. Prüfe den Kreis und die Menge. Übernimm dann den Plan.",  // ↳ Die Vorschau lässt den Wasserstand unverändert.
                "Die Kühlung hat Vorrang. Ein Abend mit Wasser über 6 m kostet 10 Wh. Bei gesperrtem oder leerem Akku bleiben bis zu 6 m nutzbar.");  // ↳ Tonne und Filter begrenzen auch den erweiterten Kreis.
        if(key=="cool")  // ↳ Unterscheidet sofort bezahlte Schuppentechnik vom Einkauf einzelner Bauteile.
            return ($"Pro Schuppenfeld passt eine Kühlzelle für {Euro.Show(Valley.Cooler.Price)}. Ein Solardach für {Euro.Show(Valley.Cooler.Solar)} setzt eine Zelle voraus.",  // ↳ Bezieht die Preise aus denselben Vorgaben wie der Kauf.
                $"Der Einbau erfolgt sofort. Der Speicher für {Euro.Show(Valley.Cooler.Battery)} lädt am Solardach. Halte die Reserve oder nutze sie vor dem Netz. Bei zu knappem Limit bleibt die Kühlung aus.");  // ↳ Sofortiger Kauf und Wahl der Versorgung vor der Tagesabrechnung.
        if(key=="construction"&&App.Target is {Kind:"yard"}&&App.Panel is "info" or "context")  // ↳ Verweist für eine bestehende Baustelle auf den zugehörigen Bedarf.
            return ("Öffne den Bauvergleich. Nächster Schritt zeigt die Packungen für eine Montage. Unter Gesamter Rest siehst du alle fehlenden Teile.",  // ↳ Unterscheidet Arbeitsgang und vollständiges Gebäude.
                "Bezahlt ist noch nicht geliefert. Bring die Teile zum Bauplatz. Erst die letzte Montage macht das Gebäude nutzbar.");  // ↳ Erklärt die getrennten Schritte zwischen Einkauf und Nutzung.
        bool freeSite=App.Panel=="build"&&App.FreeLocation&&key==ContextTopic();  // ↳ Die Ziehhilfe gilt nur für den gerade gewählten freien Entwurf.
        const string grip=" Ziehe nach dem ersten Klick die Grundfläche. Esc bricht den Zug ab.";  // ↳ Baum, Kübel und Leuchte haben keinen goldenen Drehgriff.
        if(freeSite&&!Site.Rotatable(App.Plan)&&(key!="lighting"||App.Moving!=0))return (info.Steps+grip,info.Risk);  // ↳ Die Hinweise zu Abholung, Pflege und Verwendung bleiben sichtbar.
        if(key=="lighting"&&App.Panel=="build"&&App.Moving==0)  // ↳ Erläutert die zwei Beschaffungswege bei einer neuen Leuchte.
            return ($"Auftrag {Euro.Show(Spec.All["lamp"].Price)} oder Bausatz im Fachmarkt für {Euro.Show(V.ShelfPrice("lamp",1))} abholen."+(freeSite?grip:""),  // ↳ Beide echten Preise bleiben auch neben dem Ziehhinweis lesbar.
                $"Du hast {V.InStore("lamp")} Bausätze im Lager. Der Aufbau ist sofort fertig. Ein gelagerter Bausatz wird zuerst verbraucht.");  // ↳ Verweist auf den Vorrat und vermeidet den Eindruck eines zweiten Kaufs.
        if(key=="nature"&&editingPlant!=0)  // ↳ Prüft die Bedingung (key=="nature"&&editingPlant!=0)
            return ("Ost und Süd zählen Zentimeter ab Beetmitte. West und Nord sind negativ. Die Ringe zeigen die Wurzeln. Mehr Platz verschiebt nur das Kreuz.",  // ↳ Erklärt die Vorschau und die beiden Achsen.
                "Lass 4 cm zum Rand und halte den Mindestabstand ein. Weniger geteilte Wurzeln helfen bei Nährstoffmangel. Erst Platz übernehmen versetzt die Pflanze.");  // ↳ Nennt die Grenzen und den letzten bestätigenden Schritt.
        if(key=="kitchen"&&showCookingList)  // ↳ Prüft die Bedingung (key=="kitchen"&&showCookingList)
            return ("Über Rezept suchen, Prüfen und Einplanen vergleichst du bis zu drei Ansätze. Höher gibt dem Gericht die knappsten Zutaten zuerst.",  // ↳ Liefert ("Über Rezept suchen, Prüfen und Einplanen…
                "Mus braucht zwei Äpfel, Saft vier. Mit vier Äpfeln gleicher Güte reicht es nur für eines der Rezepte. Erst Ansetzen schickt die Figur zum Herd.");  // ↳ Ergänzt GuideSheet um "Mus braucht zwei Äpfel, Saft vier.…
        if(key=="nature"&&App.Tool is "mow" or "mowbrush")  // ↳ Prüft die Bedingung (key=="nature"&&App.Tool is "mow" or "mowbrush")
            return ("Wähle Pinsel und ziehe mit der linken Maustaste über hohes Gras. Strg + Mausrad ändert die Breite. Umschalt radiert. Jetzt mähen startet die Arbeit.",  // ↳ Liefert ("Wähle Pinsel und ziehe mit der linken…
                "Blühsaum lässt einen Meter Wiese um Beete stehen. Diese Stellen leuchten gold. Der Radierer ändert nur den Entwurf.");  // ↳ Ergänzt GuideSheet um "Blühsaum lässt einen Meter Wiese…
        if(key=="garden"&&App.InkBed)  // ↳ Den freien Pinsel samt den beiden freiwilligen Rastern erklären.
            return ("Male eine Spur oder zeichne mit Kontur den Rand. Beim Loslassen füllt sich die Fläche. Frei folgt deiner Hand. 10 cm oder 1 m schalten das Raster ein.",  // ↳ Die Auswahl verändert nur den Entwurf.
                "Jedes Beet braucht 0,50 m². Eine Einbuchtung bleibt frei. Getrennte Beete brauchen getrennte Bodenmeter. Umschalt radiert.");  // ↳ Die feinere Zeichnung behält die Bodenbelegung bei.
        if(key=="paths"&&App.LaneTool&&App.Plan=="fence")  // ↳ Die Abrechnung von Zaunholz gilt unabhängig vom Wegbelag.
            return ("Ein Klick mit Gerade setzt ein Meterstück. R dreht es um die Mitte. Ziehe einen längeren Zaun oder wähle Kurve, Freihand oder Punkte.",  // ↳ Ein freier Einzelklick hat eine feste Länge.
                "Frei kostet jeder angefangene Meter 2 €. Im Raster kostet jedes neue Feld 2 €. Halte die Zugänge zum Hof offen.");  // ↳ Die Preisregeln beider Modi unterscheiden.
        if(key=="paths"&&App.LaneTool&&!App.Radial&&!App.StraightPath)  // ↳ Eine Linie kann aus Mausbewegungen oder selbst gewählten Punkten entstehen.
            return ("Frei folgt dem Zeiger. Raster setzt ganze Felder. Für eine Kurve ziehst du zuerst die Grundlinie und legst dann die Biegung fest.",  // ↳ Die Kontrollstelle folgt nach den beiden Endpunkten.
                "Prüfe Länge, Breite, Belag und Preis. Sehr enge Kurven können sich innen überschneiden. Zeichne dann einen weiteren Bogen.");  // ↳ Ein ungültiger Entwurf startet keinen Bau.
        if(key=="paths"&&App.StraightPath)  // ↳ Erläutert die beiden Längenberechnungen direkt beim Zeichnen.
            return ("Ziehe eine Gerade auf der Wiese. Frei verbindet beide Mauspunkte. Raster füllt ganze Meterfelder bis zu den Enden.",  // ↳ Der Nutzer kann die gleiche Strecke vor dem Kauf vergleichen.
                "Ein freier Kiesweg von 5 m Länge und 1 m Breite kostet 5 €. Wähle Breite und Belag, dann Strecke bauen.");  // ↳ Veranschaulicht die Kosten einer neuen Strecke.
        if(key=="paths"&&App.Radial)  // ↳ Kreiswege zeigen stattdessen den Mindestradius.
            return ("Ziehe frei von Punkt zu Punkt. Der Radius bestimmt die Biegung. R wechselt die Seite. Wähle Breite und Belag, dann Strecke bauen.",  // ↳ Erläutert die frei gewählten Enden des Bogens.
                "Für 8 m Abstand brauchst du mindestens 4 m Radius. Ein größerer Radius macht den Bogen flacher. Nur die neue Wegfläche kostet Geld.");  // ↳ Ergänzt GuideSheet um "Für 8 m Abstand brauchst du…
        if(App.Panel=="build"&&Site.Rotatable(App.Plan)&&key==ContextTopic()){  // ↳ Beim Bauen den tatsächlichen Modus erklären.
            string steps=freeSite?"Klicke auf die Wiese. Ziehe die Grundfläche mit links zum Verschieben oder den goldenen Griff zum Drehen. Strg + Pfeil bewegt den Entwurf um 1 cm.":  // ↳ Den Zeiger auf der Fläche vom Drehgriff unterscheiden.
                "Im Raster rastet der Entwurf ein. Klicke auf die Wiese. Ziehe den goldenen Griff zum Drehen. Für Schritte von 1 cm wähle „Frei“ und drücke Strg + Pfeil.";  // ↳ Ein Zentimeterschritt setzt die freie Positionierung voraus.
            string risk=freeSite?"Mit Esc oder Rechtsklick brichst du ab. Bei einer Kollision springt der Entwurf zurück. ":"Die Linie zeigt den Zugang. ";  // ↳ Geldmangel allein ist keine Kollision.
            return (steps,risk+(App.Moving!=0?"Erst die Bestätigung ändert den Standort.":Valley.HasAssembly(App.Plan)?"Bauvergleich zeigt Zeit und Einkauf. Vormerken kostet nichts.":"Halte den Eingang frei. Vormerken kostet nichts."));  // ↳ Die Kostenhilfe für den Eigenbau bleibt erhalten.
        }  // ↳ Ende der Hilfe für drehbare Objekte.
        return (info.Steps,info.Risk);  // ↳ Liefert (info.Steps,info.Risk)
    }  // ↳ Ende von GuideSheet
    // Felder der Anleitung im Hilfefenster: „So geht’s“ hat Platz für fünf Zeilen bis zur nächsten Überschrift, „Folgen und
    // Alternativen“ für vier bis zur Zeile mit dem Hofrat. Die Hilfeprobe misst jede Anleitung aus Wegweiser.psv daran (BP-105.04).
    internal const int HelpTextWidth=699,HelpTextSize=18,HelpStepRows=5,HelpRiskRows=4;  // ↳ Breite, Schriftgrad und Zeilen der beiden Felder.
    internal int HelpRows(string text)=>Rows(text,HelpTextWidth,HelpTextSize,true).Count;  // ↳ Zeilen eines Absatzes im gemeinsamen Umbruch.
    void GuideArticle(Opportunity e,GuidanceOptions h){  // ↳ Definiert die Aktion GuideArticle
        var info=Explanation.All[e.Key];  // ↳ Initialisiert info mit Explanation.All[e.Key]
        bool closet=Dressing(e.Key);  // ↳ Das F2-Thema in der geöffneten Garderobe präzisieren
        if(closet)e=e with{Title="Garderobe",Link="Zurück zur Anprobe",Reason=closetDraft!.Visiting?"Anprobe · Freizeitkleidung":"Anprobe · Arbeitskleidung",  // ↳ Die gewählte Garnitur im Hilfefenster anzeigen
            Detail="Beide Garnituren eignen sich für Arbeit und Besuch. Wähle Hemd, Hose, Regenjacke und Kopfbedeckung getrennt. Die Körpermerkmale gelten für beide."};  // ↳ Nur die offene Seite ändern
        bool profile=e.Key=="settings"&&DeviceHelp;  // ↳ Nur die geöffnete Gerätehilfe erhält die konkreten Profilwerte
        if(profile)e=e with{Title="Lokales Modell",  // ↳ Verwendet dieselbe Hilfeansicht wie die übrigen Werkzeuge
            Detail=ProfileAdvice!=""?"Test ohne Hofdaten. "+ProfileAdvice:  // ↳ Zeigt den aktuellen Befund links und erhält rechts die Hilfe zum gewählten Eingabefeld.
                "Der Benchmark prüft sechs feste Fragen ohne Hofdaten. Auch bei 6 von 6 kann eine Antwort im Spiel zu spät sein. Ob der Rat fachlich passt, prüfst du selbst.",  // ↳ Trennt die Zeitprobe von der fachlichen Bewertung
            Reason=$"Gespeichert · Dienstlimit {Device.Seconds} s · Gartenhilfe {DeviceBenchmark.GardenTime(Device)}"};  // ↳ Ein ungespeicherter Entwurf gilt noch nicht
        T(e.Title,184,227,426,28,Ink,false,true);  // ↳ Benennt die aktuelle Anleitung
        if(closet){  // ↳ Die kostenfreie Entscheidung vor Ort erklären
            Button(627,205,263,45,"Zur Anprobe   ›",CloseGuide,size:17,control:"Zur Anprobe");  // ↳ Keine neue Speicherplatzansicht öffnen
            T("KOSTENLOS · AUFTRÄGE UND LADUNG BLEIBEN ERHALTEN",185,271,731,16,Green);  // ↳ Die Folgen des Umziehens nennen
        }else if(profile){  // ↳ Kehrt zum unveränderten Geräteentwurf zurück
            Button(627,205,263,45,"Zum Geräteprofil   ›",CloseGuide,size:17,control:"Geräteprofil anzeigen");  // ↳ Schließt nur die Hilfe
            T(Device.Enabled?"AM GERÄT ERLAUBT · BEREICHE SEPARAT FREIGEBEN":"LOKALE ANFRAGEN AM GERÄT AUS",185,271,731,16,Green);  // ↳ Zeigt die gespeicherte Freigabe unabhängig von der Testempfehlung
        }else{  // ↳ Behält für die anderen Themen den Weg zur Folgenansicht
            Button(627,205,263,45,"Kosten und Folgen   ›",()=>Explain(e.Key,6),size:17,control:"Folgen prüfen");  // ↳ Bietet „Kosten und Folgen  ›“ als Aktion an
            T(e.Planned?"GEPLANT":e.Ready?"JETZT VERFÜGBAR":"VORAUSSETZUNG FEHLT",185,271,731,16,e.Ready?Green:Rust);  // ↳ Ruft T auf
        }  // ↳ Ende der Kopfzeile
        Hint(e.Detail,185,313,699,Ink,18,24);  // ↳ Ruft Hint auf
        T("SO GEHT’S",185,410,699,16,Green);  // ↳ Zeichnet den Text „SO GEHT’S“
        var help=ToolHelp(e.Key);  // ↳ Ermittelt help für GuideArticle.
        Hint(help.Steps,185,446,HelpTextWidth,Ink,HelpTextSize,23);  // ↳ Zeigt die Schritte, höchstens fünf Zeilen.
        T("FOLGEN UND ALTERNATIVEN",185,558,699,16,Green);  // ↳ Zeichnet den Text „FOLGEN UND ALTERNATIVEN“
        Hint(help.Risk,185,594,HelpTextWidth,Ink,HelpTextSize,23);  // ↳ Zeigt Folgen und Alternativen, höchstens vier Zeilen über der Zeile mit dem Hofrat.
        var a=Advice();  // ↳ Initialisiert a mit Advice()
        Box(928,206,488,466,Pine,18);  // ↳ Ruft Box auf
        T("DEIN HOF     ·     "+Euro.Show(F.Money),954,241,436,16,Mint);  // ↳ Ruft T auf
        Hint(e.Reason,954,279,430,Milk,19,24);  // ↳ Ruft Hint auf
        string why=closet?"Draußen trägst du die gewählte Jacke bei Regen und Schnee. Die Vorschau ändert das Wetter auf dem Hof nicht.":guideNote!=""&&guideTrail.Count==0?guideNote:e.Block!=""?e.Block:  // ↳ Initialisiert why mit je nach guideNote!=""&&guideTrail… entweder guideNote oder e.Block!=""?e…
            e.Key=="mixture"?$"Messkosten je Probe · {Euro.Show(Valley.ProbeFee(false))} oder {Euro.Show(Valley.ProbeFee(true))} im Labor.":  // ↳ Verknüpft die Teilausdrücke mit ==
            e.Key=="checkout"&&V.Cart!=null?"Guthaben nach Zahlung · "+Euro.Show(F.Money-V.TillQuote().Cost):  // ↳ Verknüpft die Teilausdrücke mit &&
            e.Key=="seed_plan"?SeedContext():  // ↳ Verknüpft die Teilausdrücke mit ==
            e.Key=="shopping_route"&&V.Cart!=null?$"Im Wagen · {V.Cart.Lines.Sum(l=>l.Units)} Stück. Die Route ergänzt nur die fehlenden Mengen.":  // ↳ Verknüpft die Teilausdrücke mit &&
            e.Key=="bank"?FinanceContext():  // ↳ Verknüpft die Teilausdrücke mit ==
            e.Key=="supplies"||e.Key=="shopping_walk"?$"{Valley.RangeGoods.Count} Artikel. Die Auswahl im Katalog kostet nichts.":  // ↳ Verknüpft die Teilausdrücke mit ||
            "Der Sprung öffnet die passende Ansicht. Über Aufträge und Ausgaben entscheidest du dort.";  // ↳ Ergänzt den Wert für why
        Hint(why,954,352,430,Ochre,17,22);  // ↳ Ruft Hint auf
        Button(953,458,438,53,e.Link+"     ›",()=>GoToTopic(e.Key),true,true,true,19,"Werkzeug öffnen");  // ↳ Bietet „Werkzeug öffnen“ als Aktion an
        T("DAZU PASSEND",954,545,430,15,Mint);  // ↳ Zeichnet den Text „DAZU PASSEND“
        foreach(var (id,y) in new[]{(info.First,568),(info.Second,617)})  // ↳ Setzt GuideArticle fort
            Button(953,y,438,40,articles[id].Title+"    ›",()=>Explain(id),false,true,true,16,"Weiterlesen "+id);  // ↳ Ruft Button auf
        if(h.Advice)Button(184,684,705,42,"Hofrat   ·   "+(AllowAdvice(a.key)?a.title:"Hinweise prüfen")+"    ›",()=>Explain(a.key,5),size:16,control:"Hofrat im Wegweiser");  // ↳ Bietet „Hofrat im Wegweiser“ als Aktion an, falls h.Advice
        else T("Hofrat ausgeblendet · unter Unterstützung wieder aktivierbar",184,706,705,16,Fade);  // ↳ Führt den Alternativzweig aus
        if(guideTrail.Count>0)Button(930,684,223,42,"‹   Voriges Thema",()=>{guideTopic=guideTrail.Pop();ClearCursor();},size:16,control:"Voriges Thema");  // ↳ Bietet „‹  Voriges Thema“ als Aktion an, falls guideTrail.Count>0
        Button(1165,684,251,42,"Alle Themen durchsuchen",()=>{CloseGuide();OpenJourney(e.Key);},size:16,control:"Themen durchsuchen");  // ↳ Bietet „Alle Themen durchsuchen“ als Aktion an
        bool pinned=h.Pinned==e.Key,star=h.Stars.Contains(e.Key);  // ↳ Legt pinned, star vom Typ bool an
        SwitchButton(184,748,232,48,pinned?"Hinweis lösen":"Hinweis anheften",()=>Prefs(h with{Pinned=pinned?"":e.Key}),pinned,control:"Text anheften");  // ↳ Ruft SwitchButton auf
        SwitchButton(430,748,210,48,star?"Favorit lösen":"Favorit merken",()=>App.UpdateGuidance(()=>V.StudyTopic(e.Key,true)),star,control:"Thema merken");  // ↳ Ruft SwitchButton auf
        SwitchButton(654,748,237,48,h.Read.Contains(e.Key)?"Als gelesen markiert":"Als gelesen merken",()=>App.UpdateGuidance(()=>V.StudyTopic(e.Key)),h.Read.Contains(e.Key),control:"Gelesen");  // ↳ Ruft SwitchButton auf
        Button(929,748,219,48,"Pflanzenbuch",()=>GoToTopic("book"));  // ↳ Bietet „Pflanzenbuch“ als Aktion an
        Button(1162,748,254,48,"Hofatlas",()=>GoToTopic("atlas"));  // ↳ Bietet „Hofatlas“ als Aktion an
    }  // ↳ Ende von GuideArticle
    void GuideCourses(GuidanceOptions h){  // ↳ Definiert die Aktion GuideCourses
        T("Lerne im eigenen Spielstand",184,226,802,27,Ink,false,true);  // ↳ Zeichnet den Text „Lerne im eigenen Spielstand“
        T("Vorhandene Ausstattung zählt mit. Du führst Aktionen selbst aus. Übersprungene Schritte bleiben markiert.",184,265,1210,17,Fade);  // ↳ Ruft T auf
        int pages=(Valley.Courses.Count+7)/8;  // ↳ Initialisiert pages mit (Valley.Courses.Count+7)/8
        PageButton(987,202,120,40,"Zurück",()=>coursePage--,false,coursePage>0,size:16,control:"Kurse zurück",advice:coursePage==0?"Das ist die erste Seite.":"Vorige Lernwege anzeigen.");  // ↳ Ruft PageButton auf
        T($"{coursePage+1} / {pages}",1117,223,155,17,Ink,true);  // ↳ Ruft T auf
        PageButton(1287,202,129,40,"Weiter",()=>coursePage++,false,coursePage+1<pages,size:16,control:"Kurse weiter",advice:coursePage+1==pages?"Das ist die letzte Seite.":"Weitere Lernwege anzeigen.");  // ↳ Ruft PageButton auf
        int i=0;  // ↳ Initialisiert i mit 0
        foreach(var (key,c) in Valley.Courses.Skip(coursePage*8).Take(8)){  // ↳ Setzt GuideCourses fort
            int n=h.Steps.GetValueOrDefault(key);  // ↳ Initialisiert n mit h.Steps.GetValueOrDefault(key)
            bool playing=h.Course==key,done=n>=c.Steps.Length;  // ↳ Legt playing, done vom Typ bool an
            int x=184+(i%2)*620,y=301+(i/2)*108;i++;  // ↳ Legt x, y vom Typ int an
            Box(x,y,608,98,playing?Pine:new Color("e7efeb"),12);  // ↳ Ruft Box auf
            T(c.Name,x+16,y+25,336,19,playing?Milk:Ink,false,true);  // ↳ Ruft T auf
            T($"{n} / {c.Steps.Length}",x+348,y+25,70,15,playing?Mint:Green);  // ↳ Ruft T auf
            int omitted=System.Numerics.BitOperations.PopCount((uint)h.Progress(key).Skipped);  // ↳ Initialisiert omitted mit System.Numerics.BitOperations.PopCount(…
            T(done?omitted==0?"Alle Schritte erreicht":$"{omitted} übersprungen · zum Üben wiederholen":c.Steps[n].Task,x+16,y+68,576,16,playing?Mint:Ink);  // ↳ Ruft T auf
            Button(x+421,y+10,171,38,done?"Wiederholen":playing?"Pausieren":n==0?"Starten":"Fortsetzen",()=>{  // ↳ Ruft Button auf
                lessonDistance=lessonYaw=null;App.UpdateGuidance(()=>V.StudyCourse(playing&&!done?"":key,done));CloseGuide();  // ↳ Setzt lessonDistance auf lessonYaw=null
            },false,true,playing,16,"Lernweg "+key);  // ↳ Ende von anonyme Funktion
        }  // ↳ Ende von GuideCourses
        if(V.Lesson is {} active){  // ↳ Führt den Zweig aus, wenn V.Lesson is {} active
            Button(184,751,277,46,"Schritt erklären",()=>Explain(active.Topic),true,size:17);  // ↳ Bietet „Schritt erklären“ als Aktion an
            Button(473,751,319,46,"Schritt überspringen",()=>App.UpdateGuidance(()=>V.SkipLesson()),size:17,control:"Schritt überspringen");  // ↳ Bietet „Schritt überspringen“ als Aktion an
            Button(804,751,265,46,"Von vorn üben",()=>App.UpdateGuidance(()=>V.StudyCourse(h.Course,true)),size:17);  // ↳ Bietet „Von vorn üben“ als Aktion an
            Button(1081,751,328,46,"Lernweg pausieren",()=>App.UpdateGuidance(()=>V.StudyCourse("")),size:17);  // ↳ Bietet „Lernweg pausieren“ als Aktion an
        }else T("Du kannst jederzeit zu einem anderen Lernweg wechseln. Dein Fortschritt bleibt im Spielstand gespeichert.",184,774,1220,17,Fade);  // ↳ Ende von Bedingung V.Lesson is {} active
    }  // ↳ Ende von GuideCourses
    void GuideSettings(GuidanceOptions h){  // ↳ Definiert die Aktion GuideSettings
        T("Wie viel Hilfe möchtest du?",184,226,900,27,Ink,false,true);  // ↳ Zeichnet den Text „Wie viel Hilfe möchtest du?“
        T("Diese Auswahl gilt nur für die Bedienung dieses Hofs. Zeit, Preise und Spielregeln bleiben gleich.",184,267,1199,18,Fade);  // ↳ Ruft T auf
        foreach(var level in Enum.GetValues<HelpLevel>()){  // ↳ Verarbeitet jedes level aus Enum.GetValues<HelpLevel>()
            ChoiceButton(184+310*(int)level,306,295,49,level.ToString(),()=>Prefs(level==HelpLevel.Individuell?h with{Level=level}:  // ↳ Ruft ChoiceButton auf
                h with{Level=level,Tips=level!=HelpLevel.Experte,Advice=level!=HelpLevel.Experte,Prompt=level!=HelpLevel.Experte}),h.Level==level);  // ↳ Ergänzt die Argumente von Prefs
        }  // ↳ Ende von Schleife über Enum.GetValues<HelpLevel>()
        T("Einsteiger sehen zusätzliche Schritte. Standard zeigt wichtige Hinweise. Experten fragen mit F1 nach.",184,394,1207,18,Ink);  // ↳ Ruft T auf
        void Option(int row,string title,string hint,bool enabled,GuidanceOptions next){  // ↳ Definiert die lokale Funktion Option
            int y=437+row*72;  // ↳ Initialisiert y mit 437+row*72
            SwitchButton(184,y,385,46,title+(enabled?"   ·   An":"   ·   Aus"),()=>Prefs(next with{Level=HelpLevel.Individuell}),enabled,size:17,control:title);  // ↳ Ruft SwitchButton auf
            T(hint,598,y+22,812,17,Ink);  // ↳ Ruft T auf
        }  // ↳ Ende von Option
        Option(0,"Kurzinfos","Hinweise für Maus und Tastaturfokus. Sperrgründe bleiben sichtbar.",h.Tips,h with{Tips=!h.Tips});  // ↳ Ruft Option auf
        Option(1,"Hofrat","Handlungsvorschläge zu Vorräten, Versorgung und Zahlungen.",h.Advice,h with{Advice=!h.Advice});  // ↳ Ruft Option auf
        Option(2,"Einstieg","Angebot eines freiwilligen Lernwegs und die Zeile mit dem nächsten Schritt über der Werkzeugleiste.",h.Prompt,h with{Prompt=!h.Prompt});  // ↳ Ruft Option auf
        Button(184,699,362,49,"Hilfestufe zurücksetzen",()=>{counsel=null;advicePage=0;Prefs(h with{Level=HelpLevel.Standard,Tips=true,Advice=true,Prompt=true,Library=h.Library is {} l?l with{Silent=[],Understood=[]}:null});});  // ↳ Bietet „Hilfestufe zurücksetzen“ als Aktion an
        Button(563,699,402,49,"Kategorien der Hofpost",()=>{CloseGuide();OpenJourney("",true);});  // ↳ Bietet „Kategorien der Hofpost“ als Aktion an
        Button(983,699,424,49,"Schrift, Kontrast und Tasten",()=>GoToTopic("settings"));  // ↳ Bietet „Schrift, Kontrast und Tasten“ als Aktion an
        T("F6 Fokus   ·   Tab wechseln   ·   F8 Sperrgründe   ·   Umschalt + F1 fixieren   ·   Strg + K Wissen   ·   Rücktaste zurück   ·   Esc schließen",184,791,1222,16,Fade);  // ↳ Ruft T auf
    }  // ↳ Ende von GuideSettings
}  // ↳ Ende von Hud
