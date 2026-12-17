using Godot;
using Bloom;
namespace Tal;

// Prüfungen der gemeinsamen Schaltflächen: Musterbogen aller Rollen und
// Zustände, Kontraste, Regeln je Karte und der Speicherbedarf je Bild.
public partial class Hud
{
    internal long DrawBytes;
    internal bool Sheet;
    internal int SheetPresses;
    readonly SortedSet<string> faceIssues=[];
    readonly HashSet<string> seenViews=[];
    internal IReadOnlyCollection<string> FaceIssues=>faceIssues;
    internal int SeenViews=>seenViews.Count;
    internal ActionBrief? BriefOf(string label)=>briefs.TryGetValue(label,out var brief)?brief:null;
    internal void FocusOn(string label){
        cursor=hits.FindLastIndex(h=>h.label==label);keyboardMenu=App.Panel;
    }
    internal FaceInfo FaceOf(string label)=>faces.Last(f=>f.Id==label);
    internal bool HasFace(string label)=>faces.Any(f=>f.Id==label);

    static float Lightness(Color c){
        var l=c.SrgbToLinear();
        return .2126f*l.R+.7152f*l.G+.0722f*l.B;
    }
    internal static float Contrast(Color a,Color b){
        float x=Lightness(a),y=Lightness(b);
        return (Math.Max(x,y)+.05f)/(Math.Min(x,y)+.05f);
    }
    int CardIndex(Vector2 p){
        // Die innerste Karte unter einem Punkt. Die Abdunklung der Welt zählt nicht.
        int best=-1;float area=ScreenSize.X*ScreenSize.Y*.97f;
        for(int i=0;i<dead.Count;i++){
            if(!dead[i].HasPoint(p))continue;
            float a=dead[i].Size.X*dead[i].Size.Y;
            if(a<area){area=a;best=i;}
        }
        return best;
    }
    // Regeln, die für jede Ansicht gelten. Die Proben sammeln sie in jedem Bild,
    // jede von einer Probe besuchte Ansicht wird so mitgeprüft.
    void LintFaces(){
        if(faces.Count==0||Sheet)return;
        string view=ViewName;
        seenViews.Add(view);
        foreach(var id in clipped)faceIssues.Add($"Gekürzt · {view} · {id}");
        var loud=faces.Where(f=>f.Role is FaceRole.Primary or FaceRole.Confirm&&(f.Mode&(FaceMode.Disabled|FaceMode.Locked))==0)
            .GroupBy(f=>CardIndex(f.Bounds.GetCenter())).Where(g=>g.Count()>1);
        foreach(var card in loud)faceIssues.Add($"Mehrere Haupthandlungen · {view} · "+string.Join(" / ",card.Select(f=>f.Id).Order()));
        // Die Kopfzeile eines Fensters trägt Ort, Titel, Reiter und Schließen. Wege in andere Fenster
        // stehen dort flach (LinkButton) und nicht als Platten neben den Reitern.
        if((Explaining||sheet!=null||App.Panel is not ("" or "context")&&!InPanel)&&WindowCard() is {} window){
            var head=new Rect2(window.Position,new Vector2(window.Size.X,HeadBand));
            foreach(var f in faces)
                if(f.Hit>=0&&f.Role is FaceRole.Secondary or FaceRole.Primary&&head.HasPoint(f.Bounds.GetCenter()))
                    faceIssues.Add($"Platte in der Kopfzeile · {view} · {f.Id}");
        }
        foreach(var f in faces){
            if(f.Hit>=0&&Math.Min(f.Bounds.Size.X,f.Bounds.Size.Y)<20*Math.Min(1,HudZoom))
                faceIssues.Add($"Kleine Trefferfläche · {view} · {f.Id} {f.Bounds.Size}");
            bool dim=(f.Mode&(FaceMode.Disabled|FaceMode.Locked))!=0;
            if(Contrast(f.Ink,f.Ground)<(dim?3f:4.5f))
                faceIssues.Add($"Kontrast {Contrast(f.Ink,f.Ground):0.0} · {view} · {f.Id}");
        }
    }
    // Höhe der Kopfzeile eines Fensters bis zur Trennlinie unter dem Titel.
    const float HeadBand=104;
    // Das Fenster einer Ansicht: die größte Karte unterhalb der Abdunklung der Welt.
    Rect2? WindowCard(){
        Rect2? best=null;float area=0,screen=ScreenSize.X*ScreenSize.Y*.97f;
        foreach(var d in dead){
            float a=d.Size.X*d.Size.Y;
            if(a<screen&&a>area){area=a;best=d;}
        }
        return best;
    }
    string ViewName=>Explaining?"Hilfe":sheet!=null?"Produkt":App.Panel==""?"Hof":App.Panel+(App.Panel=="shop"&&shopping?"/Fachmarkt":"");
    // Prüft die sichtbare Ansicht sofort und sammelt alle Befunde: Regeln der
    // Schaltflächen, Trefferflächen im Bild und keine Überlagerung.
    internal int AuditFaces(){
        LintFaces();
        string view=ViewName;
        var viewport=new Rect2(Vector2.Zero,ScreenSize).Grow(.5f);
        var bounds=hits.Select(b=>(b.rect,b.label)).Concat(fields.Where(f=>live.Contains(f.Key))
            .Select(f=>(rect:f.Value.GetGlobalRect(),label:f.Key))).ToList();
        if(bounds.Count==0)faceIssues.Add("Bedienung fehlt · "+view);
        for(int i=0;i<bounds.Count;i++){
            var (rect,label)=bounds[i];
            if(!viewport.Encloses(rect)||!rect.HasArea())faceIssues.Add($"Außerhalb · {view} · {label} {rect}");
            foreach(var next in bounds.Skip(i+1))
                if(rect.Grow(-.5f).Intersects(next.rect))faceIssues.Add($"Überlagerung · {view} · {label} {rect} / {next.label} {next.rect}");
            // Eine Meldung über einem großen Fenster verdeckt keine seiner Schaltflächen.
            if(ToastShown&&ToastRect.Intersects(rect))faceIssues.Add($"Meldung verdeckt · {view} · {label} {rect} / {ToastRect}");
        }
        if(ToastShown){
            ToastViews++;if(ToastMoved)ToastShifts++;
            if(!viewport.Encloses(ToastRect))faceIssues.Add($"Meldung außerhalb · {view} · {ToastRect}");
        }
        return bounds.Count;
    }
    internal int ToastViews,ToastShifts;
    // Pfeile der Zahlenfelder aus dem Thema: eigene Winkel statt Godots Vorgabe und der Kontrast
    // des Winkels zu seiner Platte über der Karte, für Normal, Hover, gedrückt und am Anschlag.
    internal (bool own,float live,float dim) SpinArrows(){
        bool own=true;float live=float.MaxValue,dim=float.MaxValue;
        foreach(bool up in new[]{true,false}){
            string side=up?"up":"down";
            foreach(var (icon,box,matt) in new[]{("","",false),("_hover","_hovered",false),("_pressed","_pressed",false),("_disabled","_disabled",true)}){
                var mark=fieldTheme!.GetIcon(side+icon,"SpinBox");
                own&=mark==Chevron(up)&&mark.GetSize()==new Vector2(10,6);
                var plate=((StyleBoxFlat)fieldTheme.GetStylebox(side+"_background"+box,"SpinBox")).BgColor;
                var ground=Pine.Lerp(new Color(plate,1),plate.A);
                float ratio=Contrast(fieldTheme.GetColor(side+icon+"_icon_modulate","SpinBox"),ground);
                if(matt)dim=Math.Min(dim,ratio);else live=Math.Min(live,ratio);
            }
        }
        own&=fieldTheme.GetConstant("buttons_width","SpinBox")==ArrowWidth;
        return (own,live,dim);
    }

    static readonly FaceRole[] SheetRoles=Enum.GetValues<FaceRole>();
    static readonly (string Name,FaceMode Mode)[] SheetModes=[
        ("Normal",FaceMode.None),("Hover",FaceMode.Hover),("Gedrückt",FaceMode.Hover|FaceMode.Down),("Ausgewählt",FaceMode.Selected),
        ("Deaktiviert",FaceMode.Disabled),("Gesperrt",FaceMode.Locked),("Verarbeitung",FaceMode.Busy),("Erfolg",FaceMode.Success),
        ("Fehler",FaceMode.Error),("Neu",FaceMode.Fresh),("Achtung",FaceMode.Attention)];
    static readonly string[] SheetLabels=["Ansehen","Kaufen","Bestätigen","Abbrechen","Löschen","Gießen","Lager","Wasser","Nach Bedarf","Favoriten","×","+","Umsetzen","Zeile"];
    static readonly string[] SheetNames=["Nebenaktion","Hauptaktion","Bestätigen","Abbrechen","Kritisch","Werkzeug","Navigation","Reiter","Option","Umschalter","Symbol","Menge","Kontext","Fläche"];
    static readonly string[][] SheetIds=[..SheetRoles.Select(r=>SheetModes.Select(m=>r+"/"+m.Name).ToArray())];
    Action? sheetPress;
    // Musterbogen: jede Rolle in jedem Zustand. Er dient den Proben und der
    // Sichtprüfung und erscheint nie im Spiel.
    void FaceSheet(){
        paper.Clear();hits.Clear();dead.Clear();live.Clear();hints.Clear();clippedAtPointer=valueAtPointer="";BeginFaces();
        sheetPress??=()=>SheetPresses++;
        ShadeWorld();
        BeginBlock(CentreOffset);
        Card(16,16,1568,868,Pine,Botanical.Sheet);
        T("Schaltflächen · Rollen und Zustände",40,48,700,24,Milk,false,true);
        for(int m=0;m<SheetModes.Length;m++)T(SheetModes[m].Name,134+131*m,84,123,14,Sub,true);
        for(int r=0;r<SheetRoles.Length;r++){
            float y=104+55*r;
            T(SheetNames[r],40,y+22,92,15,Sub);
            for(int m=0;m<SheetModes.Length;m++){
                var mode=SheetModes[m].Mode;
                var role=SheetRoles[r];
                bool selected=(mode&FaceMode.Selected)!=0,enabled=(mode&(FaceMode.Disabled|FaceMode.Locked))==0;
                pose=mode&~(FaceMode.Selected|FaceMode.Disabled|FaceMode.Locked);
                FaceButton(role,new(134+131*m,y,123,44),SheetLabels[r],sheetPress,selected,enabled,18,SheetIds[r][m],
                    (mode&FaceMode.Locked)!=0?"Es fehlen 4,20 €. Verkaufe zuerst Ernte im Handel.":null);
            }
        }
        pose=FaceMode.None;
        EndBlock();
        HideUnused();DrawCursor();
    }
}

public partial class Main
{
    IEnumerable<int> FaceChecks(){
        phase="Schaltflächen";
        var desk=Desk;
        Desk=new();
        LoadWorld(Example());World.MorningView(V);
        for(int i=0;i<4;i++)yield return 0;

        // 1 · Musterbogen: alle Rollen und Zustände, Kontraste, Unterscheidbarkeit.
        Ui.Sheet=true;
        int cells=0;float lowest=99,edge=99,arrows=99;
        foreach(var (contrast,assist) in new[]{(false,false),(true,false),(false,true)}){
            Desk.Contrast=contrast;Desk.ColourAssist=assist;
            for(int i=0;i<3;i++)yield return 0;
            var all=Ui.Faces;
            Must(all.Count==14*11,"Musterbogen "+all.Count);
            foreach(var f in all){
                bool dim=(f.Mode&(FaceMode.Disabled|FaceMode.Locked))!=0;
                float ratio=Hud.Contrast(f.Ink,f.Ground);
                Must(ratio>=(dim?3f:4.5f),$"Kontrast {f.Id} {ratio:0.00}");
                if(!dim)lowest=Math.Min(lowest,ratio);
                cells++;
            }
            foreach(var role in Enum.GetValues<FaceRole>()){
                var plain=Ui.FaceOf(role+"/Normal");var chosen=Ui.FaceOf(role+"/Ausgewählt");
                var off=Ui.FaceOf(role+"/Deaktiviert");var locked=Ui.FaceOf(role+"/Gesperrt");
                Must((chosen.Mode&FaceMode.Selected)!=0&&(off.Mode&FaceMode.Disabled)!=0,"Zustand "+role);
                // Sperre nur dort, wo ein Grund sinnvoll ist. Reiter, Mengen und Symbole sind am Anschlag nur matt.
                bool reason=role is not (FaceRole.Tab or FaceRole.Stepper or FaceRole.Symbol);
                Must(((locked.Mode&FaceMode.Locked)!=0)==reason,"Sperre "+role);
                Must(Ui.FaceOf(role+"/Verarbeitung").Hit<0&&(Ui.FaceOf(role+"/Verarbeitung").Mode&FaceMode.Busy)!=0,"Verarbeitung nimmt keine Eingabe an "+role);
                Must(off.Hit<0&&locked.Hit<0&&plain.Hit>=0,"Trefferfläche "+role);
                // Platten mit Kontur heben sich auch ohne Farbe von der Karte ab.
                if(role is FaceRole.Secondary or FaceRole.Option or FaceRole.Switch or FaceRole.Symbol or FaceRole.Stepper or FaceRole.Critical or FaceRole.Cancel)
                    edge=Math.Min(edge,Hud.Contrast(plain.Line,Hud.Pine));
            }
            Must(edge>=3f,$"Kontur gegen Karte {edge:0.00}");
            // Zahlenfelder: eigene Winkel auf Platten der Mengentaste, auch bei hohem Kontrast.
            var (own,live,matt)=Ui.SpinArrows();
            Must(own&&live>=4.5f&&matt>=3f,$"Pfeile der Zahlenfelder {own} {live:0.00} {matt:0.00}");
            arrows=Math.Min(arrows,live);
        }
        Desk.Contrast=Desk.ColourAssist=false;yield return 0;yield return 0;
        // Fokus und Auswahl zugleich: Der Fokus liegt außen, die Auswahl bleibt innen sichtbar.
        Ui.FocusOn("Tool/Ausgewählt");yield return 0;
        Must(Ui.HasCursor&&(Ui.FaceOf("Tool/Ausgewählt").Mode&FaceMode.Selected)!=0,"Fokus auf gewähltem Werkzeug");
        Shot("schalter");
        Ui.ClearCursor();
        // Doppelklick: Buchende und umschaltende Rollen lösen einmal aus, Mengentasten zweimal.
        int presses=Ui.SheetPresses;
        var buy=Ui.ButtonCentre("Confirm/Normal");
        Must(Ui.Click(buy)&&Ui.SheetPresses==presses+1,"Bestätigen");yield return 0;
        Must(Ui.Click(buy,true)&&Ui.SheetPresses==presses+1,"Doppelklick bucht nicht doppelt");yield return 0;
        var more=Ui.ButtonCentre("Stepper/Normal");
        Must(Ui.Click(more)&&Ui.SheetPresses==presses+2,"Menge");yield return 0;
        Must(Ui.Click(more,true)&&Ui.SheetPresses==presses+3,"Menge schnell wiederholen");yield return 0;
        Must(!Ui.Click(Ui.FaceOf("Primary/Gesperrt").Bounds.GetCenter())||Ui.SheetPresses==presses+3,"Gesperrt löst nicht aus");
        // Speicher: Der Bogen zeichnet 154 Schaltflächen ohne Zuweisung je Bild.
        for(int i=0;i<6;i++)yield return 0;
        long sheetBytes=Ui.DrawBytes;
        Must(sheetBytes<=2048,$"Musterbogen {sheetBytes} Bytes je Bild");
        Ui.Sheet=false;yield return 0;
        GD.Print($"OK SCHALTFLÄCHEN MUSTER · 14 Rollen × 11 Zustände · {cells} Kontraste ab {lowest:0.0} : 1 · Kontur {edge:0.0} : 1 · Zahlenfeldpfeile {arrows:0.0} : 1 · Fokus mit Auswahl · Doppelklick · {sheetBytes} Bytes je Bild");

        // 2 · Werkzeugwechsel: genau ein gewähltes Werkzeug, Auswahl ist keine Haupthandlung.
        LoadWorld(Example());World.MorningView(V);
        for(int i=0;i<4;i++)yield return 0;
        long idle=0;
        for(int i=0;i<8;i++){yield return 0;idle=Math.Max(idle,Ui.DrawBytes);}
        string[] tools=["Beete","Saatgut","Gießen","Jäten","Düngen","Ernten","Auswahl"];
        foreach(var tool in tools){
            Hit(tool);yield return 0;yield return 0;
            var chosen=Ui.Faces.Where(f=>f.Role==FaceRole.Tool&&(f.Mode&FaceMode.Selected)!=0).Select(f=>f.Id).ToArray();
            Must(chosen.Length==1&&chosen[0]==tool,"Gewähltes Werkzeug "+tool+" / "+string.Join(",",chosen));
            Must(Ui.Faces.Count(f=>f.Role==FaceRole.Tool)==10,"Zehn Werkzeuge");
        }
        Open("");yield return 0;
        Hit("Gießen");yield return 0;
        Must(Tool=="water"&&Panel=="waterplan"&&Ui.RoleOf("Gießen")==FaceRole.Tool,"Gießkanne");
        KeyPress(Key.F6);yield return 0;
        Ui.FocusOn("Gießen");yield return 0;
        Must(Ui.HasCursor&&(Ui.ModeOf("Gießen")&FaceMode.Selected)!=0,"Fokus und Auswahl am Werkzeug");
        KeyPress(Key.Enter);yield return 0;
        Must(Tool=="water","Eingabe am Werkzeug");
        Ui.ClearCursor();Open("");yield return 0;
        Must(Tool=="look"||Tool=="water","Werkzeug bleibt bedienbar");
        Hit("Auswahl");yield return 0;
        GD.Print($"OK WERKZEUGLEISTE · 7 Wechsel · je genau eine Auswahl · Fokus und Auswahl zugleich · Leerlauf {idle} Bytes je Bild");

        // 3 · Gießen: benötigte und verfügbare Liter, Fehlmenge, Teilgabe und Weg zum Nachfüllen.
        var bed=V.S.Sites.First(s=>s.Owner==0&&s.Grows&&V.F.Find(s.Id) is {Crop:not "",Ready:false});
        var tile=V.F.Find(bed.Id)!;
        tile.Soil.Moisture=Math.Min(tile.Soil.Moisture,12);
        decimal need=V.ConsultBed(bed.Id)!.Missing;
        Must(need>1,"Trockenes Beet "+need);
        V.S.Water.Can=1;V.S.Water.Well=0;
        Ui.OpenCounsel(bed);yield return 0;yield return 0;
        var brief=Ui.BriefOf("Gießen bestätigen");
        Must(brief is {Needs:not null,Effect:not null}&&brief.Value.Needs!.Contains(Measures.Entry(need,Unit.Litre))&&
            brief.Value.Needs.Contains(Measures.Entry(1m,Unit.Litre)),"Bedarf und Vorrat am Auslöser · "+brief);
        Must(brief is {Effect:{} effect,Way:not null}&&effect.Contains("Teilgabe"),"Teilgabe und Ausweg · "+brief);
        Must(Ui.HasAction("Gießen bestätigen"),"Teilgabe ist möglich");
        V.S.Water.Can=0;V.S.Water.Well=0;
        Ui.OpenCounsel(bed);yield return 0;yield return 0;
        brief=Ui.BriefOf("Gießen bestätigen");
        Must(!Ui.HasAction("Gießen bestätigen")&&(Ui.ModeOf("Gießen bestätigen")&FaceMode.Locked)!=0,"Ohne Wasser gesperrt");
        Must(brief is {Block:not null,Way:not null}&&brief.Value.Way!.Contains(V.S.Water.WellCapacity.ToString())&&
            brief.Value.Needs!.Contains(Measures.Entry(need,Unit.Litre)),"Fehlmenge und Nachfüllen · "+brief);
        // Trockenperiode: Der Ausweg nennt die heutige Ergiebigkeit des Brunnens und die Wasserlieferung.
        bool ledger=V.S.Dry!=null;
        var spell=V.S.Dry??=new();
        int table=spell.Table;
        spell.Table=60;
        Ui.OpenCounsel(bed);yield return 0;yield return 0;
        brief=Ui.BriefOf("Gießen bestätigen");
        Must(V.WellYield<100&&V.WaterOffer(1).Ok&&brief is {Way:{} supply}&&supply.Contains(spell.Well+" l")&&
            supply.Contains("Wasserlieferung")&&!supply.Contains(V.S.Water.WellCapacity+" l"),$"Ausweg in der Trockenperiode · Brunnen {V.WellYield} % · "+brief);
        spell.Table=table;
        if(!ledger)V.S.Dry=null;
        Ui.OpenCounsel(bed);yield return 0;yield return 0;
        int moisture=tile.Soil.Moisture;
        V.S.Water.Can=V.S.Water.LitresPerCan;V.S.Water.Well=V.S.Water.WellCapacity;
        Ui.OpenCounsel(bed);yield return 0;yield return 0;
        Must(Ui.RoleOf("Gießen bestätigen")==FaceRole.Confirm&&Ui.RoleOf("Beetrat schließen")==FaceRole.Cancel,"Bestätigen und Abbrechen");
        Ui.AuditFaces();
        Hit("Beetrat schließen");yield return 0;
        Must(Panel==""&&tile.Soil.Moisture==moisture&&V.S.Water.Can==V.S.Water.LitresPerCan,"Abbruch ohne Wirkung");
        Ui.OpenCounsel(bed);yield return 0;yield return 0;
        Hit("Gießen bestätigen");Drain();yield return 0;
        Must(tile.Soil.Moisture>moisture&&V.S.Water.Can+V.S.Water.Well<V.S.Water.LitresPerCan+V.S.Water.WellCapacity,"Gegossen");
        GD.Print($"OK GIESSEN AM AUSLÖSER · Bedarf {Measures.Show(need,Unit.Litre)} · Teilgabe bei 1 l · Sperre und Nachfüllweg ohne Wasser · Wasserlieferung in der Trockenperiode · Abbruch · Bestätigen");
        foreach(int step in ToolBriefChecks())yield return step;

        // 4 · Kauf: eine Haupthandlung, Kosten und Ausweg am Auslöser, Abbruch ohne Buchung, kein Durchklicken.
        LoadWorld(Valley.Create(263));yield return 0;
        decimal money=V.F.Money;
        Hit("Handel");yield return 0;Ui.AuditFaces();
        Hit("Fachmarkt");yield return 0;
        Must(Ui.Covered(new(40,460))&&!Ui.Click(new(40,460)),"Dialog deckt die Welt");
        void Seek(){
            var search=Ui.Widget<LineEdit>("retail.search");
            search.Text="Erbse";search.EmitSignal(LineEdit.SignalName.TextChanged,"Erbse");
        }
        Seek();yield return 0;
        Hit("Artikel pea");yield return 0;
        Must((Ui.ModeOf("Artikel pea")&FaceMode.Selected)!=0,"Artikel gewählt");
        Must((Ui.ModeOf("Fachmarkt bezahlen")&FaceMode.Locked)!=0&&Ui.RoleOf("Auf die Liste")==FaceRole.Primary,"Leere Liste: Hinzufügen ist die Haupthandlung");
        Hit("Auf die Liste");yield return 0;yield return 0;
        Must(Ui.RoleOf("Fachmarkt bezahlen")==FaceRole.Confirm&&Ui.RoleOf("Auf die Liste")==FaceRole.Secondary,"Gefüllte Liste: Bezahlen ist die Haupthandlung");
        Must((Ui.ModeOf("Fachmarkt bezahlen")&FaceMode.Fresh)!=0,"Bezahlen eben freigeschaltet");
        var cost=Ui.BriefOf("Fachmarkt bezahlen");
        Must(cost is {Cost:not null,Effect:not null}&&cost.Value.Cost!.Contains(Euro.Show(V.ShelfPrice("pea",1))),"Kosten am Auslöser · "+cost);
        Ui.AuditFaces();
        KeyPress(Key.Escape);yield return 0;
        Must(Panel==""&&V.F.Money==money&&V.PendingPurchase==null,"Abbruch ohne Buchung");
        Hit("Handel");yield return 0;Hit("Fachmarkt");yield return 0;
        Seek();yield return 0;
        Hit("Artikel pea");yield return 0;Hit("Auf die Liste");yield return 0;
        V.F.Money=0;yield return 0;yield return 0;yield return 0;
        var blocked=Ui.BriefOf("Fachmarkt bezahlen");
        Must((Ui.ModeOf("Fachmarkt bezahlen")&FaceMode.Locked)!=0&&blocked is {Block:not null,Way:not null},"Zu wenig Geld mit Ausweg · "+blocked);
        V.F.Money=money;yield return 0;yield return 0;
        var pay=Ui.ButtonCentre("Fachmarkt bezahlen");
        Must(Ui.Click(pay),"Bezahlen");yield return 0;
        decimal paid=V.F.Money;
        Must(paid==money-V.ShelfPrice("pea",1)&&V.PendingPurchase!=null,"Einmal gebucht");
        Must(Ui.Click(pay,true)||true,"Zweiter Druck");yield return 0;
        Must(V.F.Money==paid,"Doppelklick bucht nicht erneut");
        Must((Ui.ModeOf("Abholung starten")&FaceMode.Disabled)==0&&Ui.RoleOf("Abholung starten")==FaceRole.Primary,"Nächste Haupthandlung");
        // Der Hinweis am Werkzeug „Handel“ nennt die bezahlte Ware, die am Fachmarkt wartet, und den Weg dorthin.
        int waiting=V.PendingPurchase is {FromShop:true,Carrier:-1} bought?bought.Total()-bought.Delivered:0;
        var trade=Told("Handel");
        Must(waiting>0&&trade is {Needs:{} pickup,Way:{} fetch}&&pickup.Contains(waiting==1?"1 Stück wartet":$"{waiting} Stück warten")&&fetch.Contains("„Abholung“"),
            "Abholung im Hinweis „Handel“ · "+trade);
        Ui.AuditFaces();
        Open("");yield return 0;
        GD.Print($"OK KAUFDIALOG · Liste → Bezahlen {Euro.Show(money-paid)} · eine Haupthandlung je Zustand · Kosten, Sperre und Ausweg am Auslöser · Abbruch ohne Buchung · kein Doppelkauf · Abholung im Hinweis „Handel“");

        // 4b · Ruhige Menüs: Das Spielmenü ist eine Liste mit genau einer Haupthandlung und ohne Wege, die
        // das Spiel an ihrem Ort anbietet. Das Hofbuch führt über eine Seitenleiste ohne Platten, das
        // Hinweisband unter einem Fenster ist ein flacher Streifen und Fensterköpfe tragen Verweise.
        foreach(int frame in CalmMenuChecks())yield return frame;
        foreach(int frame in CalmWindowChecks())yield return frame;

        // 5 · Formate und Skalierung: Leisten, Navigation, Dialoge mit ihren Reitern, Inspektor und Seitenfenster.
        // Ohne Vorgabe laufen kleines Fenster, Full HD und Ultrawide, jeweils normal, groß und klein skaliert.
        int views=0;
        var before=GetWindow().Size;
        Vector2I[] formats=RequestedFormat() is {} only?[only]:[new(1280,720),new(1920,1080),new(2560,1080)];
        (int hud,int size,int text,bool still)[] scales=[(100,100,100,false),(100,113,120,true),(80,80,90,false)];
        // Danach zeigt jedes große Fenster für ein Bild eine Meldung. Die Prüfung sieht, dass sie keine Schaltfläche verdeckt.
        IEnumerable<int> Look(int frames=2){
            for(int i=0;i<frames;i++)yield return 0;
            views+=Ui.AuditFaces();
            if(Panel is ("" or "context")||Ui.InPanel)yield break;
            Tell("Probe · Die Meldung steht neben dem Fenster und verdeckt keine Schaltfläche.");yield return 0;
            Ui.AuditFaces();NoteTime=0;
        }
        // Reiter eines Fensters der Reihe nach, danach zurück zum ersten.
        IEnumerable<int> Pages(){
            var tabs=Ui.Faces.Where(f=>f.Role==FaceRole.Tab&&f.Hit>=0).Select(f=>f.Id).Distinct().ToArray();
            string? home=Ui.Faces.FirstOrDefault(f=>f.Role==FaceRole.Tab&&(f.Mode&FaceMode.Selected)!=0).Id;
            foreach(var tab in tabs){
                if(!Ui.HasAction(tab))continue;
                Hit(tab);foreach(int frame in Look())yield return frame;
            }
            if(home!=null&&Ui.HasAction(home)){Hit(home);yield return 0;}
        }
        foreach(var format in formats){
            foreach(int frame in UseFormat(format))yield return frame;
            foreach(var (hud,size,text,still) in scales){
                Desk=new(){HudSize=hud,Size=size,Text=text,Still=still,Contrast=still,CompactNav=still};
                LoadWorld(Example());World.MorningView(V);
                foreach(int frame in Look(3))yield return frame;
                Hit("Karte");foreach(int frame in Look(1))yield return frame;Hit("Karte");yield return 0;
                Hit("Mehr");foreach(int frame in Look(1))yield return frame;Hit("Mehr");yield return 0;
                foreach(var tool in new[]{"Gießen","Saatgut","Beete","Bauen","Land"}){
                    Hit(tool);foreach(int frame in Look())yield return frame;Open("");yield return 0;
                }
                foreach(var menu in new[]{"supply","jobs","inbox","station","find","camera","zones","terrain","waterplan"}){
                    StartMenu(menu);foreach(int frame in Look())yield return frame;
                    foreach(int frame in Pages())yield return frame;
                    Open("");yield return 0;
                }
                foreach(var window in new[]{"shop","profiles","options","desk","ledger","farm","day","help","village","catalog","flora","freight","graphics","paper"}){
                    Open(window);foreach(int frame in Look())yield return frame;
                    foreach(int frame in Pages())yield return frame;
                    Open("");yield return 0;
                }
                // Unterseiten des Hofbuchs, der Hilfe und des Spielmenüs über ihre Verweise.
                foreach(var (window,link) in new[]{("ledger","Hofchronik"),("ledger","Hofkasse"),("ledger","Zeitvergleich"),("ledger","Beetvergleich"),("ledger","Wirkungskette"),("ledger","Betrieb"),
                    ("options","Bloom Intelligence"),("options","Ton und Musik"),("help","Möglichkeiten am Hof")}){
                    Open(window);yield return 0;yield return 0;
                    if(Ui.HasAction(link)){
                        Hit(link);foreach(int frame in Look())yield return frame;
                        foreach(int frame in Pages())yield return frame;
                        // Ein geöffneter Vergleich der Tagesplanung mit Alternativen und Bestätigung.
                        if(link=="Bloom Intelligence"&&Ui.HasAction("Tagesplanung")){
                            Hit("Tagesplanung");yield return 0;
                            if(Ui.HasAction("Pflegewege vergleichen")){Hit("Pflegewege vergleichen");foreach(int frame in Look(3))yield return frame;}
                        }
                        foreach(var back in new[]{"Zum Hofbuch","Tagesbuch","Hofbuch"})if(Ui.HasAction(back)){Hit(back);yield return 0;break;}
                    }
                    Open("");yield return 0;
                }
                // Haushaltsbuch unter Frische & Wege › Haushalte.
                Open("freight");yield return 0;Hit("Haushalte");yield return 0;
                Must(Ui.HasAction("Haushaltsbuch"),"Weg ins Haushaltsbuch");
                Hit("Haushaltsbuch");yield return 0;
                Must(Ui.BudgetView.Open,"Haushaltsbuch geöffnet");
                foreach(int frame in Look())yield return frame;
                Open("");yield return 0;
                // Saatgutbank mit ihren vier Reitern.
                Ui.OpenSeedBank();foreach(int frame in Look())yield return frame;
                foreach(int frame in Pages())yield return frame;
                Open("");yield return 0;
                foreach(var kind in new[]{"hut","well","pump","glass","coop","shed","lamp","stand","kitchen","pond","market"}){
                    if(V.S.Sites.FirstOrDefault(x=>x.Kind==kind&&(x.Owner==0||kind=="market")) is not {} site)continue;
                    Inspect(site.Id,false);foreach(int frame in Look())yield return frame;Open("");yield return 0;
                }
                // Handgriffe am Objekt und die Personenkarte in der Bildmitte.
                var middle=GetViewport().GetVisibleRect().Size/2;
                if(V.S.Sites.FirstOrDefault(x=>x.Grows&&x.Owner==0&&V.F.Find(x.Id) is {Crop.Length:>0}) is {} plot){
                    Context(plot,middle);foreach(int frame in Look())yield return frame;Open("");yield return 0;
                }
                Context(V.Market,middle);foreach(int frame in Look())yield return frame;Open("");yield return 0;
                Meet(V.Player,middle);foreach(int frame in Look())yield return frame;Open("");yield return 0;
                Hit("Handel");yield return 0;Hit("Fachmarkt");foreach(int frame in Look())yield return frame;
                // Lieferplan als zweite Ansicht des Katalogs.
                if(Ui.HasAction("Lieferplan")){Hit("Lieferplan");foreach(int frame in Look())yield return frame;}
                Open("");yield return 0;
                // Personal: Bewerbungen ohne Team, danach mit einer Aushilfe und einem festen Vertrag alle Reiter,
                // beide Personen im Team und die Rückfrage zur Kündigung.
                Ui.OpenStaff();foreach(int frame in Look())yield return frame;
                var temp=Applicant.All[0];var steady=Applicant.All[1];
                Must(V.Engage(temp.Key,Contract.Aushilfe).Ok&&V.Engage(steady.Key,Contract.Teilzeit).Ok,"Einstellungen für die Formatprüfung");
                Ui.OpenStaff(0);foreach(int frame in Look())yield return frame;
                foreach(int frame in Pages())yield return frame;
                foreach(var person in new[]{"Person "+temp.Key,"Person "+steady.Key}){
                    Must(Ui.HasAction(person),person);
                    Hit(person);foreach(int frame in Look())yield return frame;
                    // Die rechte Spalte der Team-Seite zeigt einen Bereich zur Zeit: alle drei prüfen.
                    foreach(var part in new[]{"Team Zuständigkeit","Team Lohn und Entwicklung"}){Hit(part);foreach(int frame in Look())yield return frame;}
                    Hit("Team Schicht");yield return 0;
                }
                Hit("Team Lohn und Entwicklung");yield return 0;
                Hit("Kündigen");foreach(int frame in Look())yield return frame;
                Hit("Kündigung abbrechen");yield return 0;
                Open("");yield return 0;
            }
        }
        Desk=desk;NoteTime=0;
        GetWindow().Size=before;
        for(int i=0;i<4;i++)yield return 0;
        Must(Ui.FaceIssues.Count==0,$"{Ui.FaceIssues.Count} Befunde\n"+string.Join("\n",Ui.FaceIssues));
        GD.Print($"OK SCHALTFLÄCHEN FORMAT · {string.Join(", ",formats.Select(f=>f.X+" × "+f.Y))} · je {scales.Length} Skalierungen · {views} Ziele · {Ui.SeenViews} Ansichten · Meldung in {Ui.ToastViews} Fensteransichten frei, {Ui.ToastShifts} davon neben das Fenster gerückt · Kürzel in zwei Zeilen abgesetzt: {(Ui.KeyedLines.Count==0?"keins":string.Join(", ",Ui.KeyedLines.Order()))} · keine Kürzung, Überlagerung oder zweite Haupthandlung");
    }
    // 3b · Angaben an den Gartenwerkzeugen: Werte des Spielstands, Teilgaben, Sperren und Auswege,
    // gezeigt im Hinweis am Werkzeug der Leiste.
    // Angaben eines Werkzeugs der Leiste; jede passt bei größter Schrift in zwei Zeilen.
    ActionBrief? Told(string tool){
        var brief=Ui.GardenBrief(tool);
        if(brief is {} b&&Ui.BriefOverflow(b) is {} over)Must(false,$"Angabe zu lang für zwei Zeilen · {tool} · {over}");
        return brief;
    }
    IEnumerable<int> ToolBriefChecks(){
        LoadWorld(Valley.Create(263));World.MorningView(V);yield return 0;
        foreach(int x in new[]{0,2,4})Must(V.Order("hoe",new(x,0)).Ok,"Beet "+x);
        Drain();yield return 0;
        Must(V.F.Tiles.Count==3&&V.F.Tiles.All(t=>t.Crop==""),"Drei freie Beete");
        string minutes=(Valley.Duration("hoe")*Valley.ClockRate).ToString("0.#",System.Globalization.CultureInfo.GetCultureInfo("de-DE"))+" Spielminuten";
        Must(Told("Beete") is {For:{} beds,Cost:{} work}&&beds.Contains("3 Beete angelegt, 3 davon frei")&&work.StartsWith(minutes),
            "Beete und Grundzeit · "+Told("Beete"));

        // Saat für ein Beet von dreien: Teilgabe, heutiges Saatgeschenk, danach Fehlmenge mit Preis.
        V.F.Seeds["radish"]=1;V.F.DailySeed=false;
        var plan=V.PlanSeed("radish",0,3);
        var seed=Told("Saatgut");
        Must(seed is {For:{} free,Effect:{} part,Way:{} gift}&&free.Contains("3 frei")&&part.Contains("Teilgabe")&&part.Contains("1 von 3")&&
            gift.Contains("2 Radieschensamen gratis"),"Saat für ein Beet von drei mit Geschenk · "+seed);
        V.F.DailySeed=true;
        seed=Told("Saatgut");
        Must(plan.Missing==2&&seed is {Way:{} shop}&&shop.Contains("2 Portionen für "+Euro.Show(plan.Price)),"Fehlmenge mit Preis · "+seed);
        V.F.Seeds["radish"]=0;
        seed=Told("Saatgut");
        Must(seed is {Block:{} none,Way:not null,Effect:null}&&none.Contains("Zu wenig Saatgut"),"Ohne Saat gesperrt mit Ausweg · "+seed);
        V.F.Seeds["radish"]=2;
        Must(V.Order("sow",new(0,0),"radish").Ok&&V.Order("sow",new(2,0),"radish").Ok,"Aussaat");
        Drain();yield return 0;

        // Gießen: Bedarf beider Beete, Teilgabe mit einem Liter, Sperre und Weg ohne Wasser.
        var w=V.S.Water;
        decimal need=0;
        foreach(var t in V.F.Tiles)if(t.Crop!=""){t.Soil.Moisture=Math.Min(t.Soil.Moisture,12);need+=w.Required(t,100,null);}
        Must(need>1&&V.F.Tiles.Count(t=>t.Crop!=""&&!V.Game.Wet(t)&&w.Need(t)>0)==2,"Zwei trockene Beete "+need);
        w.Can=1;w.Well=0;
        var water=Told("Gießen");
        Must(water is {For:{} dry,Effect:{} some,Needs:{} stock,Way:{} refill}&&dry.Contains("2, zusammen "+Measures.Show(need,Unit.Litre))&&
            some.Contains("Teilgabe · "+Measures.Show(1m,Unit.Litre))&&stock.Contains("Kanne "+Measures.Show(1m,Unit.Litre))&&refill.Contains("Ausruhen"),
            "Teilgabe beim Gießen · "+water);
        w.Can=0;
        water=Told("Gießen");
        Must(water is {Block:"Kanne und Brunnen sind leer.",Way:{} morning}&&morning.Contains("Ausruhen"),"Ohne Wasser gesperrt · "+water);
        w.Well=w.WellCapacity;

        // Kompost für ein Beet von dreien, danach ohne Kompost. Unkraut an einem Beet.
        V.F.Items["compost"]=1;
        var feed=Told("Düngen");
        Must(feed is {For:{} open,Effect:{} share,Way:{} buy}&&open.EndsWith("· 3")&&share.Contains("1 von 3")&&
            buy.Contains(Euro.Show(V.Game.PurchasePrice("compost",1))),"Kompost für ein Beet von drei · "+feed);
        V.F.Items["compost"]=0;
        feed=Told("Düngen");
        Must(feed is {Block:"Kein Kompost am Hof.",Way:not null},"Ohne Kompost gesperrt · "+feed);
        V.F.Tiles[0].Weed=true;
        Must(Told("Jäten") is {For:"Beete mit Unkraut · 1"},"Unkraut · "+Told("Jäten"));
        V.F.Tiles[0].Weed=false;

        // Ernte: beide Beete reif. Erst Platz für alles, dann nur für ein Beet, dann ein volles Lager.
        var harvest=Told("Ernten");
        Must(harvest is {For:{} later}&&later.Contains("Radieschen"),"Nächste Ernte · "+harvest);
        foreach(var t in V.F.Tiles)if(t.Crop!="")t.Age=t.Definition.Days;
        int each=V.F.Tiles.Where(t=>t.Ready).Min(V.Game.HarvestUnits),units=V.F.Tiles.Where(t=>t.Ready).Sum(V.Game.HarvestUnits);
        Must(each<=V.LoadLimit&&V.Capacity-V.Stock>=units,"Platz für die ganze Ernte");
        harvest=Told("Ernten");
        Must(harvest is {For:{} ripe,Needs:{} room,Block:null,Way:null}&&ripe.Contains($"2, zusammen {units} Stück")&&
            room.Contains($"Lager {V.Capacity-V.Stock} Plätze frei"),"Ganze Ernte · "+harvest);
        IEnumerable<int> Fill(int free){
            var full=ValleyStore.Decode(ValleyStore.Encode(V));
            for(int i=full.Capacity-full.Stock-free;i>0;i--){
                (full.F.Free(true)>0?full.F.Bag:full.F.House)["apple"][1]++;
                full.S.Lots.Add(new(full.F.Next++,"apple",1,1,full.F.Day,full.F.Day+Valley.ShelfLife("apple")-1));
            }
            LoadWorld(full);World.MorningView(V);yield return 0;
        }
        foreach(int step in Fill(each))yield return step;
        harvest=Told("Ernten");
        Must(harvest is {Effect:{} half,Way:{} sell,Block:null}&&half.Contains("Teilgabe · Platz für 1 von 2 Beeten")&&sell.Contains("verkaufen"),
            "Lager für ein Beet von zwei · "+harvest);
        foreach(int step in Fill(0))yield return step;
        harvest=Told("Ernten");
        Must(harvest is {Block:"Das Lager ist voll.",Way:not null,Effect:null},"Volles Lager · "+harvest);

        // Bauen, Land und Handel: Grundpreise und angrenzende Grundstücke, ohne Geld Sperre und Ausweg.
        decimal cash=V.F.Money;V.F.Money=500;
        var offers=V.S.Land.Where(q=>q.Owner==-1&&V.Adjacent(q)).ToList();
        decimal cheapest=offers.Min(V.LandPrice);
        var land=Told("Land");
        Must(land is {For:{} plots,Cost:{} plotPrice,Block:null}&&plots.Contains($"{offers.Count} angrenzend zu kaufen")&&plotPrice.StartsWith(Euro.Show(cheapest)),
            "Grundstücke · "+land);
        var build=Told("Bauen");
        Must(build is {Cost:{} planPrice,Effect:{} place}&&planPrice.Contains("je Plan")&&planPrice.Contains(Euro.Show(500m))&&place.Contains("„Platzieren“"),
            "Baupläne · "+build);
        V.F.Money=0;
        land=Told("Land");build=Told("Bauen");
        Must(land is {Block:{} poor,Way:{} earn}&&poor.Contains("fehlen "+Euro.Show(cheapest))&&earn.Contains("verkaufen"),"Grundstück ohne Geld · "+land);
        Must(build is {Block:{} noPlan,Way:not null}&&noPlan.StartsWith("Für den günstigsten Plan fehlen"),"Bauen ohne Geld · "+build);
        // Feste Zahlungen der nächsten Tage: Mit einer Teilzeitkraft nennen Land und Bauen die verplanten
        // Löhne und warnen, wenn der günstigste Kauf sie nicht mehr deckt.
        Must(Applicant.All.Count>2,"Dritte Bewerbung");
        var hand=Applicant.All[2];
        V.F.Money=500;
        Must(V.Engage(hand.Key,Contract.Teilzeit).Ok,"Teilzeitkraft für feste Zahlungen");
        var ahead=V.Forecast();
        Must(ahead.Fixed>0,"Löhne in der Prognose");
        V.F.Money=cheapest+ahead.Fixed/2;
        land=Told("Land");
        Must(land is {Cost:{} planned,Way:{} squeeze,Block:null}&&planned.Contains($"bis Tag {ahead.Last} {Euro.Show(ahead.Fixed)} fest verplant")&&
            squeeze.Contains($"fehlen bis Tag {ahead.Last} {Euro.Show(ahead.Fixed-(V.F.Money-cheapest))}"),"Grundstück vor festen Zahlungen · "+land);
        V.F.Money=cheapest+ahead.Fixed+100;
        Must(Told("Land") is {Way:null,Block:null},"Genug Kasse für Kauf und feste Zahlungen · "+Told("Land"));
        Must(Told("Bauen") is {Cost:{} buildPlanned}&&buildPlanned.Contains("fest verplant"),"Bauen mit festen Zahlungen · "+Told("Bauen"));
        Must(V.Dismiss(hand.Key).Ok,"Teilzeitkraft entlassen");
        V.F.Money=cash;
        Must(Told("Handel") is {Cost:{} till,Needs:null,Way:null}&&till.Contains(Euro.Show(cash)),"Handel ohne Abholung · "+Told("Handel"));

        // Der Hinweis am Werkzeug der Leiste zeigt diese Angaben, auch mit der Tastatur.
        KeyPress(Key.F6);yield return 0;
        Ui.FocusOn("Ernten");yield return 0;yield return 0;
        Must(Ui.HasCursor&&Ui.ShownBrief=="Ernten","Angaben im Hinweis am Werkzeug · "+Ui.ShownBrief);
        Ui.ClearCursor();yield return 0;
        GD.Print($"OK WERKZEUGANGABEN · Saat für 1 von 3 Beeten mit Preis der Fehlmenge · Gießen {Measures.Show(need,Unit.Litre)} mit Teilgabe und Sperre · Kompost für 1 von 3 · Unkraut · Ernte {units} Stück, Platz für 1 von 2 Beeten, volles Lager · Land ab {Euro.Show(cheapest)} für {offers.Count} Grundstücke, Bauen und Land ohne Geld gesperrt mit Ausweg, feste Zahlungen {Euro.Show(ahead.Fixed)} bis Tag {ahead.Last} · jede Angabe bei größter Schrift in höchstens zwei Zeilen · im Hinweis am Werkzeug");
    }
    IEnumerable<int> CalmMenuChecks(){
        phase="Ruhige Menüs";
        static bool Plate(FaceInfo f)=>f.Hit>=0&&f.Role is FaceRole.Secondary or FaceRole.Primary;
        Open("options");yield return 0;yield return 0;
        var menu=Ui.Faces.Where(f=>f.Hit>=0).ToList();
        int rows=menu.Count(f=>f.Role==FaceRole.Navigation);
        Must(menu.Count(Plate)==1&&Ui.RoleOf("Weiterspielen")==FaceRole.Primary,"Spielmenü mit einer Haupthandlung · "+string.Join(", ",menu.Where(Plate).Select(f=>f.Id)));
        Must(rows==8&&menu.Count(f=>f.Role==FaceRole.Switch)==2,$"Spielmenü {rows} Zeilen");
        Must(!Ui.HasAction("Hof durchsuchen")&&!Ui.HasAction("Regenstation")&&!menu.Any(f=>f.Id.StartsWith("Lichtautomatik",StringComparison.Ordinal)),
            "Spielmenü ohne Wege, die an ihrem Ort stehen");
        foreach(var (id,panel) in new[]{("Bedienung","desk"),("Grafik","graphics"),("Spielfigur und Spielstände","profiles")}){
            Hit(id);yield return 0;yield return 0;
            Must(Panel==panel,$"Spielmenü → {id} öffnet {Panel}");
            Open("options");yield return 0;yield return 0;
        }
        Hit("Ton und Musik");yield return 0;yield return 0;
        Must(Ui.HasAction("Standardwerte"),"Ton und Musik aus dem Spielmenü");
        Hit("Weiterspielen");yield return 0;
        Must(Panel=="","Weiterspielen schließt");
        // Im Hofbuch stehen die zehn Seiten links in drei Gruppen. Keine Platte konkurriert mit den Zahlen.
        NoteTime=0;Open("ledger");yield return 0;yield return 0;
        string[] pages=["Betriebsübersicht","Heute Nacht","Wirkungskette","Hofkasse","Betrieb","Zeitvergleich","Beetvergleich","Dorfhandel","Hofchronik","Der Talbote"];
        Must(pages.All(p=>Ui.RoleOf(p)==FaceRole.Navigation),"Seiten des Hofbuchs in der Leiste · "+string.Join(", ",pages.Where(p=>Ui.RoleOf(p)!=FaceRole.Navigation)));
        Must(!Ui.Faces.Any(Plate),"Hofbuch ohne Platten · "+string.Join(", ",Ui.Faces.Where(Plate).Select(f=>f.Id)));
        // Das Hinweisband unter dem Fenster ist ein Streifen mit flachen Feldern.
        Must(new[]{"Kontexthilfe","Wissen suchen","Rat im Menü"}.All(id=>Ui.RoleOf(id)==FaceRole.Flat),"Hinweisband als Streifen");
        Hit("Zeitvergleich");yield return 0;yield return 0;
        // Der Weg zurück steht in der Kopfzeile als flacher Verweis.
        Must(Ui.RoleOf("Tagesbuch")==FaceRole.Flat,"Rückweg als Verweis");
        Hit("Tagesbuch");yield return 0;yield return 0;
        Must(Ui.RoleOf("Hofkasse")==FaceRole.Navigation,"Zurück im Hofbuch");
        Open("");yield return 0;
        GD.Print($"OK RUHIGE MENÜS · Spielmenü {rows} Zeilen in zwei Gruppen, eine Haupthandlung, zwei Umschalter · Hof durchsuchen, Regenstation und Lichtautomatik nur an ihrem Ort · Hofbuch {pages.Length} Seiten in drei Gruppen ohne Platte · Hinweisband als ein Streifen · Rückweg als Verweis in der Kopfzeile");
    }
    // Übrige dichte Fenster: Listen sind Zeilen, Wege in andere Fenster sind Verweise,
    // Gekauftes und Erledigtes steht als Zeile statt als gesperrte Platte.
    IEnumerable<int> CalmWindowChecks(){
        phase="Ruhige Fenster";
        static bool Plate(FaceInfo f)=>f.Hit>=0&&f.Role is FaceRole.Secondary or FaceRole.Primary;
        static bool Starts(FaceInfo f,string head)=>f.Id.StartsWith(head,StringComparison.Ordinal);
        Open("shop");yield return 0;yield return 0;
        var seeds=Ui.Faces.Where(f=>Starts(f,"Einkauf ")).ToList();
        Must(seeds.Count>=2&&seeds.All(f=>f.Role==FaceRole.Flat),"Saatgut im Handel als Zeilen · "+string.Join(", ",seeds.Where(f=>f.Role!=FaceRole.Flat).Select(f=>f.Id)));
        Must(Ui.RoleOf("Lieferungen")==FaceRole.Flat,"Lieferungen als Verweis");
        int plates=Ui.Faces.Count(Plate);
        bool gift=V.F.DailySeed;int bag=V.F.Up["bag"];
        V.F.DailySeed=true;V.F.Up["bag"]=1;yield return 0;
        Must(!Ui.Faces.Any(f=>Starts(f,"+ 2 Radieschensamen")||Starts(f,"Großer Korb")),"Abgeholtes Geschenk und gekaufter Korb ohne Platte");
        V.F.DailySeed=gift;V.F.Up["bag"]=bag;
        // Fachmarkt und Hofübersicht: Rückweg und Wege in andere Ansichten ohne Platte.
        Hit("Fachmarkt");yield return 0;yield return 0;
        Must(Ui.RoleOf("Handel & Vorräte")==FaceRole.Flat,"Rückweg aus dem Fachmarkt als Verweis");
        Hit("Handel & Vorräte");yield return 0;
        Open("farm");yield return 0;yield return 0;
        Must(new[]{"Bewässerung","Reife anzeigen","Personal öffnen"}.All(id=>Ui.RoleOf(id)==FaceRole.Flat),"Hofübersicht mit Verweisen");
        // Der Talbote: Neben dem Vorschlag des Hofrats führen nur Verweise in andere Fenster.
        Open("paper");yield return 0;yield return 0;
        Must(new[]{"Hofbuch","Dorfhandel","Wirkungskette"}.All(id=>Ui.RoleOf(id)==FaceRole.Flat)&&Ui.Faces.Any(f=>f.Id=="Handel"&&f.Role==FaceRole.Flat),"Talbote mit Verweisen");
        float column=Ui.Faces.First(f=>f.Id=="Hofbuch").Bounds.Position.X;
        int paper=Ui.Faces.Count(f=>Plate(f)&&f.Bounds.Position.X>=column-1&&f.Bounds.Position.Y>=200&&f.Bounds.End.Y<=700);
        Must(paper==1,$"Talbote mit {paper} Platten statt nur dem Vorschlag des Hofrats");
        // Inspektor: Wege in andere Fenster sind Verweise. Folgen und Zentrieren lenken nur die Kamera und bleiben leise.
        Inspect(V.Market.Id,false);yield return 0;yield return 0;
        var follow=Ui.Faces.Where(f=>Starts(f,"Besuch ")&&f.Id!="Besuch starten").ToList();
        Must(follow.Count>=1&&follow.All(f=>f.Role==FaceRole.Flat)&&Ui.RoleOf("Kamera zentrieren")==FaceRole.Flat,"Folgen und Kamera im Dorfmarkt ohne Platte");
        float side=Ui.Faces.First(f=>f.Id=="Waren anbieten").Bounds.Position.X;
        int market=Ui.Faces.Count(f=>Plate(f)&&f.Bounds.Position.X>=side-1&&f.Bounds.Position.Y>=200&&f.Bounds.End.Y<=700);
        var well=V.S.Sites.FirstOrDefault(x=>x.Kind=="well"&&x.Owner==0);
        Must(well!=null,"Brunnen für die Probe");
        Inspect(well!.Id,false);yield return 0;yield return 0;
        Must(Ui.RoleOf("Wasserbuch")==FaceRole.Flat&&Ui.RoleOf("Wasserlieferung")==FaceRole.Flat&&Ui.RoleOf("Kamera zentrieren")==FaceRole.Flat,"Wege am Brunnen als Verweise");
        if(V.S.Sites.FirstOrDefault(x=>x.Kind=="coop"&&x.Owner==0) is {} coop){
            Inspect(coop.Id,false);yield return 0;yield return 0;
            Must(Ui.RoleOf("Auslauf ansehen")==FaceRole.Flat,"Auslauf als Verweis");
        }
        Open("");yield return 0;
        // Bild und Leistung: "Standard" nur an Werten, die vom gewählten Profil abweichen.
        Open("graphics");yield return 0;
        int resets=0,changed=0;
        for(int page=0;page*12<VisualSettings.Choices.Length;page++){
            Hit("Bildseiten "+page);yield return 0;yield return 0;
            var marks=Ui.Faces.Where(f=>Starts(f,"Standard ")).ToList();
            int differ=Enumerable.Range(page*12,Math.Min(12,VisualSettings.Choices.Length-page*12)).Count(Graphics.Changed);
            Must(marks.Count==differ&&marks.All(f=>f.Role==FaceRole.Flat),$"Bildseite {page}: {marks.Count} Rücksetzer bei {differ} geänderten Werten");
            resets+=marks.Count;changed+=differ;
        }
        // Hofatlas und Wirkungskette: Einträge und Glieder sind ruhige Karten ohne Platte.
        Open("catalog");yield return 0;yield return 0;
        var entries=Ui.Faces.Where(f=>Starts(f,"Eintrag ")).ToList();
        Must(entries.Count>=2&&entries.All(f=>f.Role==FaceRole.Flat),"Hofatlas-Einträge als Zeilen");
        Must(Ui.Faces.Where(f=>Starts(f,"Verweis ")).All(f=>f.Role==FaceRole.Flat),"Querverweise im Hofatlas als Verweise");
        NoteTime=0;Open("ledger");yield return 0;yield return 0;
        Hit("Wirkungskette");yield return 0;yield return 0;
        var links=Ui.Faces.Where(f=>Starts(f,"Glied ")).ToList();
        Must(links.Count>=2&&links.All(f=>f.Role==FaceRole.Flat),"Glieder der Wirkungskette als Karten");
        Open("");yield return 0;
        GD.Print($"OK RUHIGE FENSTER · Handel mit {plates} Platten, {seeds.Count} Saatgutzeilen, Lieferungen als Verweis, Geschenk und Korb nach dem Kauf als Zeile · Rückweg aus dem Fachmarkt und Wege der Hofübersicht als Verweise · Talbote mit dem Vorschlag des Hofrats als einziger Platte und vier Verweisen · Dorfmarkt mit {market} Platten, {follow.Count}× Folgen und Zentrieren ohne Platte, Wasserbuch und Wasserlieferung als Verweise · Bild und Leistung {resets} Rücksetzer bei {changed} geänderten Werten · Hofatlas {entries.Count} Einträge als Zeilen · Wirkungskette {links.Count} Glieder als Karten");
    }
    // Prüfformat aus --tal-format=BREITExHÖHE, etwa 1280x720.
    static Vector2I? RequestedFormat(){
        if(OS.GetCmdlineUserArgs().FirstOrDefault(s=>s.StartsWith("--tal-format=",StringComparison.Ordinal)) is not {} requested)return null;
        var parts=requested[13..].Split('x');
        return new(int.Parse(parts[0]),int.Parse(parts[1]));
    }
    // Erst nach dem Erzeugen des Fensters setzen, damit die Fensterverwaltung nicht
    // stillschweigend die Arbeitsfläche des Desktops einsetzt.
    IEnumerable<int> UseFormat(Vector2I size){
        Must(size.X is >=1280 and <=4096&&size.Y is >=720 and <=2160,"Prüfformat");
        GetWindow().Borderless=true;
        GetWindow().Size=size;
        for(int i=0;i<4;i++)yield return 0;
        Must(GetWindow().Size==size,"Fenster "+GetWindow().Size+" statt "+size);
    }
    // Abschluss eines Probenlaufs: Regeln aus allen besuchten Ansichten.
    void FaceSummary(){
        Must(Ui.FaceIssues.Count==0,$"{Ui.FaceIssues.Count} Befunde\n"+string.Join("\n",Ui.FaceIssues));
        GD.Print($"OK SCHALTFLÄCHEN REGELN · {Ui.SeenViews} Ansichten · keine gekürzte Beschriftung · je Karte höchstens eine Haupthandlung · Trefferflächen und Kontraste eingehalten");
    }
}
