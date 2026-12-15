using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    // A guide is a temporary view. The open panel, selected object and drafts survive Back.
    string guideTopic="",guideNote="";
    readonly Stack<string> guideTrail=[];
    Dictionary<string,Opportunity> articles=[];
    int guideTab,coursePage;
    internal bool Explaining=>guideTopic!="";
    internal string GuideTopic=>guideTopic;
    readonly List<(Rect2 bounds,string label,bool allowed,string? tip)> hints=[];
    static readonly string[] guideTabs=["Anleitung","Lernwege","Begriffe","Unterstützung"];
    string ContextTopic(){
        string? named=App.Target?.Kind;
        if(App.Panel is "info" or "context"&&F.Tiles.Find(t=>t.Id==App.Selected) is {} plot)
            return plot.Crop==""?"sow":plot.Ready?"harvest":S.Water.Need(plot)>0?"water":plot.Weed?"weed":"book";
        return App.Panel switch{
            "hall"=>hallTab switch{2=>"checkout",3 when V.PendingPurchase==null&&S.Retail?.LastSlip!=null=>"receipt",3=>"pickup",4=>"shopping_route",_=>"shopping_walk"},
            "seeds" when planningSeed=>"seed_plan",
            "shop" when materialSite>0=>"construction",
            "shop" when shopping=>V.PendingPurchase==null?"supplies":"pickup",
            "shop"=>"sale","help" when waterBook=>"mixture",
            "help" when journey&&Explanation.All.ContainsKey(journeyKey)=>journeyKey,
            "camera"=>"camera","graphics" or "options" or "desk"=>"settings",
            "build"=>App.Plan switch{"apple" or "pot"=>"supplies",_=>"construction"},
            "jobs" or "route" or "zones"=>"work","supply"=>"stock","garden"=>"garden","seeds"=>"sow",
            "station"=>"pump","waterplan"=>"water","farm"=>"work","day"=>"rest","profiles"=>"saving",
            "village"=>"village","land"=>"land","terrain"=>"earth","flock"=>"coop",
            "fishery"=>named=="lake"?"lake":"pond","catalog"=>"atlas","flora"=>"book",
            "preserves"=>"kitchen","ledger"=>reviewTab==3?"bank":"sale",
            "freight"=>routePage switch{1 or 9=>"cool",2 or 8=>"stock",5=>"recycle",_=>"routes"},
            "inbox" or "paper"=>"post",
            "context" or "info"=>named switch{
                "yard"=>"construction","pot"=>"supplies","well"=>"water","market"=>"shopping_walk",
                "house"=>"stock","shed"=>"cool","bed"=>"sow",
                _ when named!=null&&Explanation.All.ContainsKey(named)=>named,_=>"basics"},
            _=>App.Tool switch{"hoe"=>"garden","feed" or "sow" or "weed" or "harvest" or "water"=>App.Tool,_=>"basics"}
        };
    }
    internal void ResetGuide(){
        guideTopic=guideNote="";
        guideTab=0;glossQuery="";termKey="";termPage=0;articles.Clear();guideTrail.Clear();ClearCursor();hoverAge=0;
    }
    internal void Explain(string key="",int tab=0,string note=""){
        if(App.MustChoose||App.Field.Visible||App.Listening)return;
        if(!Explaining){
            hits.Clear();articles=V.Possibilities().ToDictionary(x=>x.Key);
            guideTrail.Clear();guideNote=note;
            coursePage=Math.Max(0,Array.IndexOf(Valley.Courses.Keys.ToArray(),V.HelpState.Course))/8;
        }
        if(key=="")key=ContextTopic();
        if(!articles.ContainsKey(key))key="basics";
        if(Explaining&&key!=guideTopic&&guideTrail.Count<24)guideTrail.Push(guideTopic);
        guideTab=tab;guideTopic=key;ClearCursor();DismissEdit();QueueRedraw();
    }
    void CloseGuide(){
        hits.Clear();DismissEdit();ResetGuide();QueueRedraw();
    }
    void GoToTopic(string key){
        CloseGuide();
        if(key=="shopping_walk"&&V.Cart!=null){EnterHall();return;}
        Launch(key);
    }
    internal bool GuideInput(InputEvent e){
        if(!Explaining){
            if(e is InputEventKey{Pressed:true,Echo:false,Keycode:Key.F1}&&!App.Listening&&!App.Field.Visible&&!App.MustChoose&&!App.Drawing){
                Explain(note:FocusedHint());GetViewport().SetInputAsHandled();return true;
            }
            return false;
        }
        if(guideTab==2){
            // Let the focused Godot editor handle text. The main world has already yielded
            // input to this sheet, including pointer events over its clear/search buttons.
            if(e is InputEventMouse mouse&&FieldAt(mouse.Position))return true;
            if(Editing&&e is InputEventKey edit&&edit.Keycode is not (Key.F1 or Key.Escape or Key.F6))return true;
            if(e is InputEventMouseButton{Pressed:true})DismissEdit();
        }
        if(e is InputEventKey k&&k.Pressed&&!k.Echo){
            if(k.Keycode is Key.Escape or Key.F1)CloseGuide();
            else KeyboardAction(k);
        }
        if(e is InputEventMouseButton{Pressed:true} m){
            if(m.ButtonIndex==MouseButton.Left){ClearCursor();Click(m.Position);}
            if(m.ButtonIndex==MouseButton.Right)CloseGuide();
        }
        GetViewport().SetInputAsHandled();return true;
    }
    internal void LessonTick(){
        if(Explaining||App.MustChoose||V.HelpState.Course=="")return;
        string view=App.Panel switch{
            "seeds" when planningSeed=>"seed_demand",
            "ledger" when reviewTab==3&&financeView==FinanceView.Rules=>"rules",
            "ledger" when reviewTab==3&&financeView==FinanceView.Plan=>"instalments",
            "ledger" when reviewTab==2=>"night",_=>""
        };
        bool progressed=view!=""&&V.VisitGuideView(view);
        if(progressed)App.GuidanceChanged();
        if((progressed||App.EvaluateCourse())&&V.Lesson==null){
            string key=V.HelpState.Course;
            App.Tell((V.HelpState.Progress(key).Skipped==0?"Lernweg abgeschlossen":"Mit Lücken beendet")+" · "+Valley.Courses[key].Name);
        }
    }
    (string key,string title) Advice(){
        if(V.PendingPurchase is {} p){
            if(p.OnBoard>0)return ("pickup",$"{p.OnBoard} Stück unterwegs · Verfügbarkeit nach dem Entladen");
            return ("pickup",$"{p.Total()-p.Delivered} Stück bezahlt · Abholung prüfen");
        }
        if(ShoppingNow)return ("shopping_route","Die Regale werden besucht · Bezahlung erst an der Kasse");
        if(V.Cart?.Lines.Count>0)return ("checkout","Ware reserviert · Summe und Heimweg prüfen");
        if(V.CreditWarning() is {} bill)return ("bank",bill);
        if(DueToday>0)return ("stock",$"{DueToday} Stück heute fällig · Verkauf oder Küche prüfen");
        if(V.Capacity-V.Stock<=3)return ("stock",$"Nur {V.Capacity-V.Stock} Plätze frei · Vorräte prüfen");
        if(MissingCare>0)return ("coop","Versorgung prüfen · im Stall fehlt Futter oder Wasser");
        var saline=F.Tiles.FirstOrDefault(b=>b.Crop!=""&&b.Exposure>0);
        if(saline!=null)return ("mixture",Valley.Content.Goods[saline.Crop].Name+" · Salzbelastung prüfen");
        if(F.Tiles.Any(t=>t.Ready))return ("harvest","Erntereif · Lagerplatz und Wege prüfen");
        if(F.Tiles.Count==0)return ("garden","Erstes Beet anlegen · auf eigener Wiese beginnen");
        if(F.Tiles.Any(t=>t.Crop==""))return ("sow","Freie Beete · Kultur und Saatbedarf vergleichen");
        if(F.Tiles.Any(t=>S.Water.Need(t)>0))return ("water","Wasserbedarf · zuerst die Feuchte prüfen");
        if(V.Stock>0)return ("sale","Ernte eingelagert · Preis und Käufer vergleichen");
        return ("work","Arbeit und Wege prüfen");
    }
    void GuideRibbon(){
        if(App.MustChoose||App.Field.Visible||App.Photo)return;
        var h=V.HelpState;
        if(App.Panel is "graphics" or "profiles" or "shop" or "desk" or "flock" or "fishery" or "preserves" or "catalog" or "freight" or "flora" or "farm" or "day" or "village" or "ledger" or "help" or "options"){
            var k=ContextTopic();
            Button(24,853,190,38,"?   Hier helfen   F1",()=>Explain(k),false,true,true,16,"Kontexthilfe");
            if(V.Lesson is {} step)Button(227,853,635,38,"Lernweg   ·   "+step.Task,()=>Explain(step.Topic),false,true,true,15,"Lernschritt");
            return;
        }
        if(App.NoteTime>0&&View.InCloseUp||InPanel&&panelRect.Intersects(new Rect2(576,116,553,51)))return;
        string caption,key;
        if(h.Course!=""){
            var c=Valley.Courses[h.Course];int n=h.Steps[h.Course];
            if(V.Lesson is not {} l){
                string state=h.Progress(h.Course).Skipped==0?"✓   ":"Mit Lücken   ·   ";
                Button(577,118,450,45,state+c.Name+"   ›",()=>Explain("",1),false,true,true,16,"Lernschritt");
                Button(1034,118,56,45,"×",()=>App.UpdateGuidance(()=>V.StudyCourse("")),false,true,true,19,"Lernweg ausblenden");return;
            }
            caption=$"{n+1}/{c.Steps.Length}   ·   "+l.Task;key=l.Topic;
        }else if(h.Pinned!=""){key=h.Pinned;caption="Angeheftet    ·    "+Explanation.All[key].Tags.Split(' ')[0]+"    ›";}
        else if(h.Prompt&&h.Level==HelpLevel.Einsteiger&&ContextTopic()!="basics"){
            key=ContextTopic();caption=Explanation.All[key].Steps.Split(". ")[0]+" ›";
        }else if(h.Advice&&(h.Level==HelpLevel.Einsteiger||V.PendingPurchase!=null||V.Stock>=V.Capacity-3||DueToday>0)){
            (key,caption)=Advice();
        }else if(h.Prompt&&F.Tiles.Count==0&&F.Day==1&&h.Read.Count==0&&h.Steps.Count==0&&App.Panel==""&&!App.Drawing&&App.Tool=="look"){
            Button(577,118,317,45,"Erste Schritte   ·   Lernweg wählen",()=>Explain("basics",1),false,true,true,17,"Lernwege");return;
        }else return;
        Button(577,118,511,45,caption,()=>Explain(key),false,true,true,16,"Lernschritt");
        Button(1094,118,41,45,"×",()=>{
            if(h.Course!="")App.UpdateGuidance(()=>V.StudyCourse(""));
            else if(h.Pinned!="")Prefs(h with{Pinned=""});
            else Explain(key,3);
        },false,true,true,19,"Hinweis bearbeiten");
    }
    void Prefs(GuidanceOptions h)=>App.UpdateGuidance(()=>V.ConfigureGuide(h));
    void GuideSheet(){
        dead.Add(new(0,0,1600,900));hitStart=0;
        DrawRect(new Rect2(0,0,1600,900),new Color(.015f,.074f,.064f,.61f));
        Card(144,66,1312,768,Milk,23);
        T("WEGWEISER     /     "+S.Name,184,106,470,16,Green);
        T("Hilfe am Hof",184,147,458,33,Ink,false,true);
        for(int i=0;i<guideTabs.Length;i++){
            int tab=i;
            Button(506+170*i,102,161,45,guideTabs[i],()=>{guideTab=tab;ClearCursor();DismissEdit();},guideTab==tab,size:17);
        }
        Button(1191,102,225,45,"Zurück ins Spiel   Esc",CloseGuide,false,true,true,16,"Hilfe schließen");
        DrawLine(new(184,184),new(1416,184),Line,2);
        var h=V.HelpState;
        if(guideTab==0)GuideArticle(articles[guideTopic],h);
        if(guideTab==1)GuideCourses(h);
        if(guideTab==2)GuideGlossary();
        if(guideTab==3)GuideSettings(h);
    }
    void GuideArticle(Opportunity e,GuidanceOptions h){
        var info=Explanation.All[e.Key];
        T(e.Title,184,227,704,30,Ink,false,true);
        T(e.Planned?"GEPLANT":e.Ready?"JETZT VERFÜGBAR":"VORAUSSETZUNG FEHLT",185,271,731,16,e.Ready?Green:Rust);
        Hint(e.Detail,185,313,699,Ink,18,24);
        T("SO GEHT’S",185,410,699,16,Green);
        Hint(info.Steps,185,446,699,Ink,18,23);
        T("FOLGEN UND ALTERNATIVEN",185,558,699,16,Green);
        Hint(info.Risk,185,594,699,Ink,18,23);
        var a=Advice();
        Box(928,206,488,466,Pine,18);
        T("DEIN HOF     ·     "+Euro.Show(F.Money),954,241,436,16,Mint);
        Hint(e.Reason,954,279,430,Milk,19,24);
        string why=guideNote!=""&&guideTrail.Count==0?guideNote:e.Block!=""?e.Block:
            e.Key=="mixture"?$"Messkosten je Probe · {Euro.Show(Valley.ProbeFee(false))} oder {Euro.Show(Valley.ProbeFee(true))} im Labor.":
            e.Key=="checkout"&&V.Cart!=null?"Guthaben nach Zahlung · "+Euro.Show(F.Money-V.TillQuote().Cost):
            e.Key=="seed_plan"?SeedContext():
            e.Key=="shopping_route"&&V.Cart!=null?$"Im Wagen · {V.Cart.Lines.Sum(l=>l.Units)} Stück. Die Route ergänzt nur die fehlenden Mengen.":
            e.Key=="bank"?FinanceContext():
            e.Key=="supplies"||e.Key=="shopping_walk"?$"{Valley.RangeGoods.Count} Artikel. Die Auswahl im Katalog kostet nichts.":
            "Der Sprung öffnet die passende Ansicht. Über Aufträge und Ausgaben entscheidest du dort.";
        Hint(why,954,352,430,Ochre,17,22);
        Button(953,458,438,53,e.Link+"     ›",()=>GoToTopic(e.Key),true,true,true,19,"Werkzeug öffnen");
        T("DAZU PASSEND",954,545,430,15,Mint);
        foreach(var (id,y) in new[]{(info.First,568),(info.Second,617)})
            Button(953,y,438,40,articles[id].Title+"    ›",()=>Explain(id),false,true,true,16,"Weiterlesen "+id);
        if(h.Advice)Button(184,684,705,42,"Hofrat   ·   "+a.title+"    ›",()=>Explain(a.key),size:16,control:"Hofrat im Wegweiser");
        else T("Hofrat ausgeblendet · unter Unterstützung wieder aktivierbar",184,706,705,16,Fade);
        if(guideTrail.Count>0)Button(930,684,223,42,"‹   Voriges Thema",()=>{guideTopic=guideTrail.Pop();ClearCursor();},size:16,control:"Voriges Thema");
        Button(1165,684,251,42,"Alle Themen durchsuchen",()=>{CloseGuide();OpenJourney(e.Key);},size:16,control:"Themen durchsuchen");
        bool pinned=h.Pinned==e.Key,star=h.Stars.Contains(e.Key);
        Button(184,748,232,48,pinned?"Hinweis lösen":"Hinweis anheften",()=>Prefs(h with{Pinned=pinned?"":e.Key}),pinned,control:"Text anheften");
        Button(430,748,210,48,star?"Favorit lösen":"Favorit merken",()=>App.UpdateGuidance(()=>V.StudyTopic(e.Key,true)),star,control:"Thema merken");
        Button(654,748,237,48,h.Read.Contains(e.Key)?"Als gelesen markiert":"Als gelesen merken",()=>App.UpdateGuidance(()=>V.StudyTopic(e.Key)),h.Read.Contains(e.Key),control:"Gelesen");
        Button(929,748,219,48,"Pflanzenbuch",()=>GoToTopic("book"));
        Button(1162,748,254,48,"Hofatlas",()=>GoToTopic("atlas"));
    }
    void GuideCourses(GuidanceOptions h){
        T("Lerne im eigenen Spielstand",184,226,802,27,Ink,false,true);
        T("Vorhandene Ausstattung zählt mit. Du führst Aktionen selbst aus. Übersprungene Schritte bleiben markiert.",184,265,1210,17,Fade);
        int pages=(Valley.Courses.Count+7)/8;
        Button(987,202,120,40,"Zurück",()=>coursePage--,false,coursePage>0,size:16,control:"Kurse zurück",advice:"Zur ersten Seite der Lernwege.");
        T($"{coursePage+1} / {pages}",1117,223,155,17,Ink,true);
        Button(1287,202,129,40,"Weiter",()=>coursePage++,false,coursePage+1<pages,size:16,control:"Kurse weiter",advice:"Weitere Lernwege anzeigen.");
        int i=0;
        foreach(var (key,c) in Valley.Courses.Skip(coursePage*8).Take(8)){
            int n=h.Steps.GetValueOrDefault(key);
            bool playing=h.Course==key,done=n>=c.Steps.Length;
            int x=184+(i%2)*620,y=301+(i/2)*108;i++;
            Box(x,y,608,98,playing?Pine:new Color("e7efeb"),12);
            T(c.Name,x+16,y+25,336,19,playing?Milk:Ink,false,true);
            T($"{n} / {c.Steps.Length}",x+348,y+25,70,15,playing?Mint:Green);
            int omitted=System.Numerics.BitOperations.PopCount((uint)h.Progress(key).Skipped);
            T(done?omitted==0?"Alle Schritte erreicht":$"{omitted} übersprungen · zum Üben wiederholen":c.Steps[n].Task,x+16,y+68,576,16,playing?Mint:Ink);
            Button(x+421,y+10,171,38,done?"Wiederholen":playing?"Pausieren":n==0?"Starten":"Fortsetzen",()=>{
                App.UpdateGuidance(()=>V.StudyCourse(playing&&!done?"":key,done));CloseGuide();
            },!playing,true,playing,16,"Lernweg "+key);
        }
        if(V.Lesson is {} active){
            Button(184,751,277,46,"Schritt erklären",()=>Explain(active.Topic),true,size:17);
            Button(473,751,319,46,"Schritt überspringen",()=>App.UpdateGuidance(()=>V.SkipLesson()),size:17,control:"Schritt überspringen");
            Button(804,751,265,46,"Von vorn üben",()=>App.UpdateGuidance(()=>V.StudyCourse(h.Course,true)),size:17);
            Button(1081,751,328,46,"Lernweg pausieren",()=>App.UpdateGuidance(()=>V.StudyCourse("")),size:17);
        }else T("Du kannst jederzeit zu einem anderen Lernweg wechseln. Dein Fortschritt bleibt im Spielstand gespeichert.",184,774,1220,17,Fade);
    }
    void GuideSettings(GuidanceOptions h){
        T("Wie viel Hilfe möchtest du?",184,226,900,27,Ink,false,true);
        T("Diese Auswahl gilt nur für die Bedienung dieses Hofs. Zeit, Preise und Spielregeln bleiben gleich.",184,267,1199,18,Fade);
        foreach(var level in Enum.GetValues<HelpLevel>()){
            Button(184+310*(int)level,306,295,49,level.ToString(),()=>Prefs(level==HelpLevel.Individuell?h with{Level=level}:
                h with{Level=level,Tips=level!=HelpLevel.Experte,Advice=level!=HelpLevel.Experte,Prompt=level!=HelpLevel.Experte}),h.Level==level);
        }
        T("Einsteiger sehen zusätzliche Schritte. Standard zeigt wichtige Hinweise. Experten fragen mit F1 nach.",184,394,1207,18,Ink);
        void Option(int row,string title,string hint,bool enabled,GuidanceOptions next){
            int y=437+row*72;
            Button(184,y,385,46,title+(enabled?"   ·   An":"   ·   Aus"),()=>Prefs(next with{Level=HelpLevel.Individuell}),enabled,size:17,control:title);
            T(hint,598,y+22,812,17,Ink);
        }
        Option(0,"Kurzinfos","Hinweise für Maus und Tastaturfokus. Sperrgründe bleiben sichtbar.",h.Tips,h with{Tips=!h.Tips});
        Option(1,"Hofrat","Handlungsvorschläge zu Vorräten, Versorgung und Zahlungen.",h.Advice,h with{Advice=!h.Advice});
        Option(2,"Einstieg","Angebot eines freiwilligen Lernwegs und Schritte für Einsteiger.",h.Prompt,h with{Prompt=!h.Prompt});
        Button(184,699,362,49,"Hilfestufe zurücksetzen",()=>Prefs(h with{Level=HelpLevel.Standard,Tips=true,Advice=true,Prompt=true}));
        Button(563,699,402,49,"Kategorien der Hofpost",()=>{CloseGuide();OpenJourney("",true);});
        Button(983,699,424,49,"Schrift, Kontrast und Tasten",()=>GoToTopic("settings"));
        T("F6 setzt den Fokus. Tab wechselt das Ziel. Eingabe bestätigt. Esc bringt dich zur unveränderten Ansicht zurück.",184,791,1222,16,Fade);
    }
}
