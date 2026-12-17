using Godot;
using Bloom;
namespace Tal;

// Einstieg bis zum laufenden Hof: erst der erste Verkauf, danach drei Beete, ein Einkauf und vier verkaufte Stück.
// Läuft der Hof, nennt dieselbe Zeile weiter, was heute ansteht.
// Karte, Zeiger und Hinweiszeile sind reine Anzeige: Sie wählen höchstens ein Werkzeug oder öffnen ein Fenster.
// Beete, Saat, Wasser, Ernte, Bezahlung, Abholung und Verkauf löst weiterhin nur der Spieler aus.
public partial class Hud
{
    internal enum AimKind { None, Control, Bed, Meadow }
    // Inside: Das Ziel liegt im gerade geöffneten Fenster. Fehlt es dort, erklärt das Fenster selbst den Grund.
    internal readonly record struct Aim(AimKind Kind,string Label="",string Caption="",int Site=0,Cell Spot=default,bool Below=false,bool Inside=false);
    Aim aim;
    StartStep? aimStep;
    bool aimFresh,aimHidden;
    float aimPulse;
    Rect2 aimBounds;
    (Valley? world,int revision,int jobs,Cell? spot) meadow;
    Valley? saleWorld;
    bool soldBefore,settledBefore,settled;
    decimal firstSale;
    float saleAge;
    string startLine="",startHead="";
    (Valley? world,int revision,int jobs,float age,StartStep? step) today;

    // Für Spielproben: Was im letzten Bild markiert war und wo es auf dem Bildschirm liegt.
    internal Aim Pointer=>Unmarked?default:aim;
    internal Rect2 PointerBounds=>Unmarked?default:aimBounds;
    internal string StartLine=>Unmarked?"":startLine;
    internal string StartHead=>Unmarked?"":startHead;
    // Das Ziel liegt außerhalb des Bildes. Dann bietet die Zeile an, es zu zeigen.
    internal bool PointerHidden=>!Unmarked&&aimHidden;
    // Wie oft die Zeile des laufenden Hofs die Auskunft neu geholt hat.
    internal int LineRefreshes;
    // Nachtansicht, Wegweiser und Produktblatt zeichnen keine Ziele.
    bool Unmarked=>V.Resting||Explaining||sheet!=null;
    // Der Zeiger führt durch beide Lernwege des Einstiegs: bis zum ersten Verkauf und weiter zum laufenden Hof.
    internal bool FirstSaleGuided=>V.HelpState.Course=="start"&&V.Lesson!=null;
    internal bool StartGuided=>FirstSaleGuided||V.HelpState.Course=="grow"&&V.Lesson!=null;
    internal bool Celebrating=>(firstSale>0||settled)&&App.Panel==""&&App.Tool=="look"&&App.WakeTime<=0&&flyout=="";
    // Ohne Lernweg bleibt der nächste Schritt sichtbar. Läuft der Hof, nennt die Zeile, was heute ansteht.
    bool Coached{
        get{var h=V.HelpState;return h.Prompt&&h.Level!=HelpLevel.Experte;}
    }
    // Auf einem großen Hof kostet die Auskunft mehr als am ersten Tag. Sie wird neu geholt, wenn sich Spielstand oder Aufträge ändern, sonst viermal je Sekunde.
    StartStep DayLine(){
        int jobs=V.Player.Jobs.Count+V.Helper.Jobs.Count;
        today.age+=elapsed;
        if(today.step==null||!ReferenceEquals(today.world,V)||today.revision!=V.Revision||today.jobs!=jobs||today.age>=.25f){
            today=(V,V.Revision,jobs,0,V.NextStep());LineRefreshes++;
        }
        return today.step!;
    }
    // Bis zum ersten Verkauf gehört der Lernweg „Dein erster Verkauf“ dazu, danach „Dein Hof wächst“.
    string Chapter=>V.HasSold?"grow":"start";
    bool WelcomeDue{
        get{
            var h=V.HelpState;
            return h.Prompt&&F.Tiles.Count==0&&F.Day==1&&h.Read.Count==0&&h.Steps.Count==0&&h.Course==""&&h.Pinned==""&&
                App.Panel==""&&App.Tool=="look"&&!V.Busy&&App.WakeTime<=0&&!V.HasSold;
        }
    }
    static string ToolName(string tool)=>tool switch{"rest"=>"Ausruhen","coop"=>"Stall","bank"=>"Hofkasse","chain"=>"Vlies legen",_=>Captions[Math.Max(0,Array.IndexOf(Tools,tool))]};
    float Wave=>StylePrefs.Still?1:.5f+.5f*Mathf.Sin(aimPulse*5.2f);
    bool SeedFor(string key)=>V.FreeSeed(key)>=Planting.For(Valley.Content.Goods[key],App.Density).Portions;
    static Aim Press(string label,string caption,bool below=false,bool inside=false)=>new(AimKind.Control,label,caption,Below:below,Inside:inside);
    // Gespräch und Baumaterial belegen dasselbe Fenster. Dann führt der Zeiger über × zurück.
    bool TradeShown=>talk==null&&materialSite<=0;
    // Ziel in „Handel & Vorräte“. Aus dem Fachmarkt führt der Weg erst dorthin zurück.
    Aim Trade(string label,string caption,bool below=false){
        if(App.Panel!="shop")return Press("Handel","Klicke auf „Handel“");
        if(shopping)return Press("Handel & Vorräte","Zurück zu „Handel & Vorräte“",inside:true);
        return Press(label,caption,below,TradeShown);
    }
    // Vom Preis in „Handel“ bis zur Bestellung im Fachmarkt. Bezahlt wird nur mit dem eigenen Klick.
    Aim Purchase(string item){
        string name=Valley.Content.Goods[item].Name;
        if(App.Panel=="shop"&&shopping){
            if(shoppingList.Any(l=>l.Key==item))return Press("Fachmarkt bezahlen","Bezahle mit „Direkt bestellen“",true,true);
            return product==item?Press("Auf die Liste","Lege "+name+" auf die Liste",inside:true):Press("Handel & Vorräte","Zurück zur Saatliste",inside:true);
        }
        int index=Array.IndexOf(Main.CropsList,item);
        if(index<0)return default;
        if(index/SeedRows!=shopSeedPage)return Trade(index/SeedRows>shopSeedPage?"Sortiment weiter":"Sortiment zurück","Blättere zu "+name);
        return Trade("Einkauf "+item,"Klicke auf den Preis");
    }

    Cell? FreeMeadow(){
        int jobs=V.Player.Jobs.Count;
        if(!ReferenceEquals(meadow.world,V)||meadow.revision!=V.Revision||meadow.jobs!=jobs)meadow=(V,V.Revision,jobs,V.BedSpot());
        return meadow.spot;
    }

    // Das Ziel folgt dem Spielstand und dem, was gerade geöffnet ist. Es wird nichts gemerkt.
    Aim ResolveAim(){
        aimStep=null;
        if(!StartGuided||App.MustChoose||App.Field.Visible||App.Photo||V.Resting)return default;
        var step=aimStep=V.NextStep();
        string panel=App.Panel,tool=App.Tool;
        switch(step.Stage){
            case StartStage.Bed:case StartStage.Expand:
                if(tool!="hoe")return Press("Beete","Klicke auf „Beete“");
                if(App.Draft!=null&&App.BedPreview is {Ready.Count:>0})return Press("Beete anlegen",App.BedPreview.Ready.Count==1?"Bestätige das Beet":"Bestätige die Beete",true);
                if(App.Drag!=null||App.Draft!=null)return default;
                return FreeMeadow() is {} spot?new(AimKind.Meadow,Caption:"Klicke hier auf die Wiese",Spot:spot):default;
            case StartStage.Seed:
                if(panel!="seeds")return Press("Saatgut","Klicke auf „Saatgut“");
                if(planningSeed)return default;
                if(tool=="sow"&&SeedFor(App.Crop))return new(AimKind.Bed,Caption:"Klicke auf das freie Beet",Site:step.Site);
                int index=Array.FindIndex(Main.CropsList,SeedFor);
                if(index<0)return default;
                if(index/SeedRows!=seedPage)return Press(index/SeedRows>seedPage?"Saat weiter":"Saat zurück","Blättere zur Saat mit Vorrat");
                string name=Valley.Content.Goods[Main.CropsList[index]].Name;
                return Press(name,"Wähle "+name);
            case StartStage.SeedShop when step.Item=="":
                return F.DailySeed?default:Trade("+ 2 Radieschensamen   ·   täglich","Hole das Saatgeschenk");
            case StartStage.SeedShop:case StartStage.Buy:
                return Purchase(step.Item);
            case StartStage.Pickup:
                if(panel!="shop")return Press("Handel","Klicke auf „Handel“");
                if(!shopping)return Press("Fachmarkt","Öffne die Abholung",inside:TradeShown);
                if(staffPickup)return Press("Selbst abholen","Wähle „Selbst abholen“",inside:true);
                return Press("Abholung starten","Starte die Abholung",true,true);
            case StartStage.Water:
                if(tool!="water")return Press("Gießen","Klicke auf „Gießen“");
                return new(AimKind.Bed,Caption:V.By(step.Site)?.Kind=="apple"?"Klicke auf den Apfelbaum":"Klicke auf das Beet",Site:step.Site);
            case StartStage.Weed:
                if(tool!="weed")return Press("Jäten","Klicke auf „Jäten“");
                return new(AimKind.Bed,Caption:"Klicke auf das Beet",Site:step.Site);
            case StartStage.DryWell:case StartStage.Grow:case StartStage.Tomorrow:
                if(panel!="day")return Press("Ausruhen","Klicke auf „Ausruhen“");
                if(!App.Tomorrow)return Press("Morgen","Wähle „Morgen“",inside:true);
                return Press("Ruhe beginnen","Starte die Nachtruhe",true,true);
            case StartStage.Ripe:
                if(tool!="harvest")return Press("Ernten","Klicke auf „Ernten“");
                return new(AimKind.Bed,Caption:V.By(step.Site)?.Kind=="apple"?"Klicke auf den Apfelbaum":"Klicke auf das reife Beet",Site:step.Site);
            case StartStage.Stock:
                return Trade("Zum Markt bringen","Bringe die Ware zum Markt",true);
            default:return default;
        }
    }

    // Hinweiszeile und Rückmeldungen teilen sich ein Band über der Werkzeugleiste. Ein Beet darunter gilt als verdeckt.
    Rect2 LineArea{
        get{float z=HudZoom;return new((ScreenSize.X-1600*z)*.5f+410*z,ScreenSize.Y-900*z+682*z,780*z,82*z);}
    }
    bool InView(Vector2 p)=>p.X>50&&p.X<ScreenSize.X-50&&p.Y>240*HudZoom&&p.Y<ScreenSize.Y-150*HudZoom&&
        !(InPanel&&!folded&&panelRect.Grow(14).HasPoint(p))&&!LineArea.Grow(22).HasPoint(p);
    Vector3 AimPoint=>aim.Kind==AimKind.Bed&&V.By(aim.Site) is {} bed?WorldView.Locate(bed):new(aim.Spot.X+1,0,aim.Spot.Z+1);

    // Ziele in der Welt liegen unter der Oberfläche, damit kein Fenster verdeckt wird.
    void StartMarks(){
        aim=ResolveAim();aimFresh=true;aimHidden=false;aimBounds=default;startLine=startHead="";
        if(aim.Kind is not (AimKind.Bed or AimKind.Meadow))return;
        float wave=Wave;
        if(aim.Kind==AimKind.Bed){
            if(V.By(aim.Site) is not {} bed){aim=default;return;}
            Outline(bed,Ochre,.15f+.15f*wave,3.4f);
        }else Boundary(aim.Spot.X,aim.Spot.Z,2,2,Ochre,.14f+.18f*wave,2.8f);
        var point=View.OnGround(AimPoint+Vector3.Up*.3f);
        if(!View.Eye.IsPositionBehind(point)){
            var p=View.Eye.UnprojectPosition(point);
            if(InView(p)){
                aimBounds=new(p-new Vector2(22,22),new Vector2(44,44));
                Bubble(aimBounds,aim.Caption,false);
                return;
            }
        }
        aimHidden=true;
    }

    // Zeile über der Werkzeugleiste. Liefert true, wenn sie die allgemeinen Tipps ersetzt.
    bool StartTip(){
        bool guided=StartGuided;
        if(!guided&&!Coached||App.MustChoose||App.Draft!=null||App.Drag!=null)return false;
        // Auf dem leeren Hof stellt die Willkommenskarte dieselbe Frage.
        if(WelcomeDue)return true;
        // Die Karte zum Verkauf oder zum Hofaufbau nennt den nächsten Schritt selbst.
        if(!guided&&Celebrating)return false;
        if(App.Panel is not ("" or "garden" or "seeds" or "waterplan")){
            // Die Sprechblase an der Leiste braucht den Platz der Tippzeile.
            return guided&&aim.Kind==AimKind.Control&&Captions.Contains(aim.Label);
        }
        var step=guided?aimStep:V.Established?DayLine():V.NextStep();
        if(step==null)return false;
        bool idle=App.Tool=="look"&&App.Panel=="";
        if(guided){
            if(aimHidden){
                NextLine(step,aim.Kind==AimKind.Meadow?"Wiese zeigen":"Beet zeigen",()=>View.Focus(AimPoint,20),"Ziel zeigen");
                return true;
            }
            if(step.Waiting){WaitLine(step);return true;}
            // Stall, Hofkasse und Futterkauf liegen nicht an der Leiste. Dorthin führt die Schaltfläche der Zeile.
            if(aim.Kind==AimKind.None&&idle&&step.Stage is StartStage.Coop or StartStage.Eggs or StartStage.Bank or StartStage.Fodder){NextLine(step);return true;}
            return aim.Kind==AimKind.Control&&(idle||Captions.Contains(aim.Label));
        }
        // Fehlt im Stall etwas oder läuft Ware ab, die die Zeile nicht nennt, bleibt der Hinweis darauf stehen, bevor es zur Nachtruhe geht.
        if(V.Established&&step.Tool=="rest"&&MissingCare+DueToday>0)return false;
        if(step.Waiting){
            if(!idle)return false;
            WaitLine(step);return true;
        }
        // Im Einstieg führt die Zeile auch von einem anderen Werkzeug zurück. Auf dem laufenden Hof steht sie nur, solange kein Werkzeug gewählt ist.
        bool other=!V.Established&&App.Tool is "hoe" or "sow" or "water" or "harvest" or "weed" or "feed"&&App.Tool!=step.Tool;
        if(!idle&&!other)return false;
        NextLine(step);return true;
    }
    void WaitLine(StartStep step){
        startLine=step.Title;
        Card(416,687,753,74,Pine,15);
        T(step.Title,433,710,719,20,Ochre,true);
        T(step.Detail,433,740,719,16,Milk,true);
    }
    // Nach dem ersten Verkauf nennt die Kopfzeile die drei Ziele des Hofaufbaus mit ihrem Stand.
    string GoalLine()=>string.Join("   ·   ",V.GrowthGoals().Select(g=>g.Met?"✓ "+g.Short.ToUpperInvariant():$"{g.Short.ToUpperInvariant()} {g.Have}/{g.Need}"));
    void NextLine(StartStep step,string? action=null,Action? run=null,string control="Nächster Schritt"){
        var h=V.HelpState;
        bool guided=StartGuided;
        string chapter=Chapter;
        bool offer=!guided&&!V.Established&&h.Course!=chapter&&h.Steps.GetValueOrDefault(chapter)<Valley.Courses[chapter].Steps.Length;
        float width=guided?520:offer?369:469;
        startLine=step.Title;
        Card(416,692,753,66,Pine,15);
        startHead=V.Established?"HEUTE AM HOF":V.HasSold?GoalLine():"NÄCHSTER SCHRITT";
        T(startHead,436,711,width,13,Ochre);
        T(step.Title,436,737,width,19,Milk,false,true);
        string caption=action??(step.Stage==StartStage.Pickup?"Abholung":step.Item!=""?"Fachmarkt":ToolName(step.Tool));
        Button(guided?968:offer?817:917,703,offer?150:188,44,caption+"   ›",run??(()=>EnterStep(step)),true,size:17,control:control,advice:step.Detail);
        if(offer)Button(975,703,130,44,"Weg zeigen",()=>App.UpdateGuidance(()=>V.StudyCourse(chapter)),size:16,control:"Einstieg zeigen",
            advice:$"Der Lernweg „{Valley.Courses[chapter].Name}“ markiert jeweils die nächste Schaltfläche. Du führst jeden Schritt selbst aus.");
        // Der Lernweg pausiert über sein eigenes × im Band. Die freie Zeile lässt sich hier abschalten.
        if(!guided)Button(1113,703,44,44,"×",HideCoach,size:21,control:"Schritt ausblenden",
            advice:"Blendet diese Zeile aus. Unter Hilfe › Unterstützung › Einstieg schaltest du sie wieder ein.");
    }
    void HideCoach(){
        Prefs(V.HelpState with{Prompt=false,Level=HelpLevel.Individuell});
        App.Tell("Nächster Schritt ausgeblendet · wieder einschalten unter Hilfe › Unterstützung › Einstieg");
    }
    // Der direkte Einstieg wählt nur das Werkzeug oder öffnet das Fenster. Im Fachmarkt liegt die Saat dann als Entwurf auf der Liste.
    internal void EnterStep(StartStep step){
        if(step.Stage==StartStage.Pickup){OpenStore();return;}
        // Die Frostnacht führt in die Kette Spätfrost zum Glied Vlies. Dort wählt der Vorschlag die gefährdeten Beete.
        if(step.Tool=="chain"){OpenChain("fleece","frost");return;}
        if(step.Item!=""){OpenStore(step.Item,step.Units);return;}
        if(step.Tool=="bank"){OpenFinance();return;}
        if(step.Tool=="coop"){
            if(V.By(step.Site) is {} coop){App.Focus(coop);App.Open("flock");}
            return;
        }
        if(step.Tool=="rest")App.Open("day");
        else if(step.Tool!="")App.SwitchTool(step.Tool);
        Vector3? target=step.Tool=="hoe"?FreeMeadow() is {} spot?new Vector3(spot.X+1,0,spot.Z+1):null:
            step.Site!=0&&step.Tool is "sow" or "water" or "harvest" or "weed"&&V.By(step.Site) is {} bed?WorldView.Locate(bed):null;
        if(target is not {} at)return;
        var point=View.OnGround(at);
        if(View.Eye.IsPositionBehind(point)||!InView(View.Eye.UnprojectPosition(point)))View.Focus(at,20);
    }

    Rect2 ToastArea{
        get{float z=HudZoom;return new((ScreenSize.X-1600*z)*.5f+421*z,ScreenSize.Y-900*z+704*z,763*z,54*z);}
    }
    void Bubble(Rect2 target,string text,bool below){
        const int size=16;
        int shown=Math.Min(size+3,(int)Math.Round(size*StylePrefs.Text*.01f));
        float w=Math.Min(470,Body.GetStringSize(text,fontSize:shown).X+36),h=shown+20;
        float x=Math.Clamp(target.GetCenter().X-w/2,10,ScreenSize.X-w-10);
        bool up=!below&&target.Position.Y-h-16>108*HudZoom;
        float y=up?target.Position.Y-h-15:target.End.Y+15;
        // Eine frische Rückmeldung behält ihren Platz. Die Markierung bleibt sichtbar.
        if(App.NoteTime>0&&App.Note!=""&&(App.Panel==""||InPanel)&&new Rect2(x,y,w,h).Intersects(ToastArea))return;
        float cx=Math.Clamp(target.GetCenter().X,x+18,x+w-18);
        DrawColoredPolygon([new(cx-10,up?y+h-2:y+2),new(cx+10,up?y+h-2:y+2),new(cx,up?y+h+10:y-10)],Ochre);
        Box(x,y,w,h,Ochre,12,true);
        T(text,x+12,y+h/2,w-24,size,Ink,true);
    }
    // Schaltflächen sind erst am Ende des Bildes bekannt. Darum liegt ihr Zeiger ganz oben.
    void StartPointer(){
        aimPulse=(aimPulse+elapsed)%1000;
        if(!aimFresh){aim=ResolveAim();aimHidden=false;aimBounds=default;}
        aimFresh=false;
        SaleCard();
        if(aim.Kind==AimKind.None)return;
        bool window=App.Panel!=""&&!InPanel&&App.Panel!="context";
        string caption=aim.Caption;
        int at=aim.Kind==AimKind.Control?hits.FindLastIndex(h=>h.label==aim.Label):-1;
        // Ein anderes Fenster verdeckt das Ziel. Dann führt der Zeiger zu dessen Schließen.
        if(at<0&&window&&!aim.Inside){at=hits.FindIndex(h=>h.label=="×");caption="Schließe das Fenster, dann geht es weiter";}
        if(at<0){
            if(aim.Kind==AimKind.Control||window)aimBounds=default;
            return;
        }
        aimBounds=hits[at].rect;
        // Die Schaltfläche trägt die gemeinsame Aufmerksamkeitsmarke aller Fenster, hier kommt nur die Sprechblase dazu.
        // Das Schließen-Kreuz gibt es in manchen Bildern mehrfach. Darum bekommt dort nur dieses eine den Ring.
        if(hits[at].label==aim.Label)Attend(aim.Label);
        else Ring(aimBounds.Grow(3),Botanical.Brass,12,2);
        Bubble(aimBounds,caption,aim.Below&&caption==aim.Caption);
    }

    void WelcomeCard(){
        float z=HudZoom;
        BeginBlock(new((ScreenSize.X-1600*z)*.5f,0),z);
        Card(410,112,750,160,Pine,19);
        Frame(new(410,112,750,160),new Color(Ochre,.5f),19,2);
        Icon("radish",462,172,64);
        T("WILLKOMMEN",510,137,400,13,Ochre);
        T("Dein Hof wartet, "+S.Name,510,166,626,25,Milk,false,true);
        T("Erstes Ziel: ein Beet anlegen, Radieschen säen, ernten und im Dorf verkaufen.",510,197,632,16,Sub);
        Button(430,220,240,42,"Weg zeigen",()=>App.UpdateGuidance(()=>V.StudyCourse("start")),true,size:17,control:"Einstieg zeigen",
            advice:"Markiert jeweils die nächste Schaltfläche bis zum ersten Verkauf. Du führst jeden Schritt selbst aus und kannst jederzeit über × pausieren.");
        Button(680,220,196,42,"Frei spielen",()=>App.UpdateGuidance(()=>{V.StudyCourse("start");V.StudyCourse("");}),size:17,control:"Einstieg frei",
            advice:"Ohne Markierungen beginnen. Über der Werkzeugleiste steht weiter der nächste Schritt.");
        Button(886,220,254,42,"Alle Lernwege",()=>Explain("basics",1),size:17,control:"Lernwege",
            advice:"Freiwillige Lernwege zu Einkauf, Wasser, Bauen, Verkauf und mehr.");
        EndBlock();
    }

    void SaleCard(){
        if(!ReferenceEquals(saleWorld,V)){saleWorld=V;soldBefore=V.HasSold;settledBefore=V.Established;firstSale=0;settled=false;}
        if(!soldBefore&&V.HasSold){soldBefore=true;firstSale=F.Stats.GetValueOrDefault("revenue");saleAge=0;}
        // Wer mit dem ersten Verkauf schon alle Ziele erreicht, sieht nur die zweite Karte.
        if(!settledBefore&&V.Established){settledBefore=true;settled=true;firstSale=0;saleAge=0;}
        if(!Celebrating)return;
        float z=HudZoom;
        BeginBlock(new((ScreenSize.X-1600*z)*.5f,0),z);
        if(!Hot(new(410,112,750,160)))saleAge+=elapsed;
        if(saleAge>=45){firstSale=0;settled=false;EndBlock();return;}
        Card(410,112,750,160,Pine,19);
        Frame(new(410,112,750,160),Ochre,19,2);
        if(settled){
            Sign("star",462,172,56,Ochre);
            T("HOFAUFBAU GESCHAFFT",510,137,400,13,Ochre);
            T("Dein Hof läuft",510,166,560,25,Milk,false,true);
            T((V.GrowthGoals().All(g=>g.Met)?"Drei Beete, ein Einkauf und vier verkaufte Stück.":"Du verkaufst regelmäßig.")+" Ab hier wählst du deine Ziele selbst.",510,197,632,16,Sub);
            Button(430,220,196,42,"Hofchronik",()=>{settled=false;OpenChronicle();},true,size:16,control:"Aufbau Chronik",
                advice:"Auszeichnungen, Ansehen im Dorf und das laufende Hofjahr.");
            Button(636,220,236,42,"Möglichkeiten ansehen",()=>{settled=false;OpenJourney();},size:16,control:"Aufbau Möglichkeiten",
                advice:"Zeigt, was dein Hof als Nächstes kann und was dafür noch fehlt.");
            Button(882,220,200,42,"Lernwege",()=>{settled=false;Explain("basics",1);},size:16,control:"Aufbau Lernwege",
                advice:"Weitere freiwillige Lernwege, zum Beispiel Einkauf mit Wagen, Wasser, Bauen oder Hühner.");
            Button(1092,220,48,42,"×",()=>settled=false,size:21,control:"Aufbau schließen",advice:"Karte schließen. Über der Werkzeugleiste steht weiter, was heute am Hof ansteht.");
            EndBlock();return;
        }
        Sign("cash",462,172,56,Ochre);
        T("GESCHAFFT",510,137,400,13,Ochre);
        T("Dein erster Verkauf",510,166,560,25,Milk,false,true);
        T($"{Euro.Show(firstSale)} in der Kasse. Nächstes Ziel: drei Beete, Saatgut nachkaufen, vier Stück verkaufen.",510,197,632,16,Sub);
        Button(430,220,196,42,"Weg zeigen",()=>{firstSale=0;App.GoHome();App.UpdateGuidance(()=>V.StudyCourse("grow"));},true,size:16,control:"Erfolg Weg",
            advice:"Der Lernweg „Dein Hof wächst“ markiert jeweils die nächste Schaltfläche. Du führst jeden Schritt selbst aus und kannst jederzeit über × pausieren.");
        Button(636,220,214,42,"Mehr Beete anlegen",()=>{firstSale=0;App.GoHome();App.SwitchTool("hoe");},size:16,control:"Erfolg Beete",
            advice:"Öffnet das Beetwerkzeug am Haus. Über der Werkzeugleiste steht weiter der nächste Schritt.");
        Button(860,220,222,42,"Möglichkeiten ansehen",()=>{firstSale=0;OpenJourney();},size:16,control:"Erfolg Möglichkeiten",
            advice:"Zeigt, was dein Hof als Nächstes kann und was dafür noch fehlt.");
        Button(1092,220,48,42,"×",()=>firstSale=0,size:21,control:"Erfolg schließen",advice:"Karte schließen. Über der Werkzeugleiste steht weiter der nächste Schritt.");
        EndBlock();
    }
}
