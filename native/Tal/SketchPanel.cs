using Godot;

namespace Tal;

public partial class Hud
{
    void SketchMarks()
    {
        if(App.Tool=="mowbrush"){
            foreach(var p in App.RoadPreview)Boundary(p.X,p.Z,1,1,Mint,.34f,1.8f);
            return;
        }
        if(App.Tool=="hoe"){
            if(App.BedPreview is not {} beds)return;
            if(beds.Form is {} shape){
                MarkForm(shape,beds.Ready.Count==1?Mint:Coral,.32f,2,App.RaisedBeds);
                return;
            }
            foreach(var p in beds.Ready)Boundary(p.X,p.Z,2,2,Mint,.34f,1.8f,App.RaisedBeds?Architecture.FieldLift+.13f:.13f);
            foreach(var p in beds.Skipped)Boundary(p.X,p.Z,2,2,Coral,.22f,1.8f);
            return;
        }
        var stroke=App.RoadPreview;
        var outline=stroke.ToHashSet();
        var tint=App.RoadOK?Mint:Coral;
        var existing=S.Sites.Where(b=>b.Owner==0&&b.Kind==App.Plan).Select(b=>b.At).ToHashSet();
        foreach(var p in stroke){
            int edges=(outline.Contains(p.Offset(0,-1))?0:1)|(outline.Contains(p.Offset(1,0))?0:2)|
                (outline.Contains(p.Offset(0,1))?0:4)|(outline.Contains(p.Offset(-1,0))?0:8);
            Boundary(p.X,p.Z,1,1,existing.Contains(p)?Ice:tint,.45f,2.4f,edges:edges);
            if(App.Plan=="path"&&App.Pavers&&!existing.Contains(p)&&View.Distance<48)
                Boundary(p.X+.1f,p.Z+.14f,.8f,.72f,Pine,.06f,1.1f);
        }
        if(App.Chord is {} bend&&App.Hover is Cell hand){
            Vector3 a=WorldView.Grid(bend.a),b=WorldView.Grid(bend.b),control=WorldView.Grid(hand);
            a=View.OnGround(a);b=View.OnGround(b);control=View.OnGround(control);
            var camera=View.Eye;
            if(camera.IsPositionBehind(a)||camera.IsPositionBehind(b)||camera.IsPositionBehind(control))return;
            var u=camera.UnprojectPosition(a);var v=camera.UnprojectPosition(b);var m=camera.UnprojectPosition(control);
            DrawDashedLine(u,m,Milk,1.75f,7);DrawDashedLine(m,v,Milk,1.75f,7);
            foreach(var point in new[]{u,m,v}){
                DrawCircle(point,7,Pine);
                DrawCircle(point,4,point==m?Ochre:Milk);
            }
        }
    }

    string BedTradeoff(bool raised){
        string weed=F.Options.Weeds?raised?"Halbes Unkrautrisiko":"Normales Unkrautrisiko":"Unkraut aus";
        string water=!F.Options.Reserve?"Reserve aus":raised?$"−{Bloom.Game.RaisedDrain} Pkt. Feuchte":"kein Mehrbedarf";
        return weed+" · "+water;
    }
    string BedAdvice(bool raised){
        string effect=raised?$"Bei Wachstum halbiert sich die Chance auf neues Unkraut. Das Beet verliert dabei nachts bis zu {Bloom.Game.RaisedDrain} zusätzliche Prozentpunkte Bodenfeuchte.":
            "Die Erde hält mehr Wasser als im Hochbeet. Bei Wachstum gilt die normale Chance auf neues Unkraut.";
        return effect+(!F.Options.Weeds?" Unkraut ist ausgeschaltet.":"")+(!F.Options.Reserve?" Ohne Wasserreserve entfällt der Unterschied beim Wasser.":"");
    }
    void GardenPanel()
    {
        Side("Garten   /   Handarbeit","Beete anlegen",630);
        void Form(float x,int y,int w,string label,PlotStyle layout,string tip){
            ChoiceButton(x,y,w,37,label,()=>{
                App.ResetDrawing();App.Layout=layout;App.PlanTurn=0;
            },App.Layout==layout,size:15,advice:tip);
        }
        Form(Left,224,83,"Rechteck",PlotStyle.Rectangle,"Eine Gruppe aus 2 × 2 m großen Beeten aufziehen.");
        Form(Left+88,224,83,"Pinsel",PlotStyle.Marks,"Mehrere getrennte Beetgruppen markieren. Umschalt entfernt Stellen.");
        Form(Left+176,224,83,"Umriss",PlotStyle.Outline,"Eine geschlossene Fläche mit einzelnen Beeten füllen.");
        Form(Left+264,224,83,"Punkte",PlotStyle.Corners,"Nur vollständige 2 × 2 m große Beete innerhalb der Ecken.");
        Form(Left,269,113,"Rund / Oval",PlotStyle.Oval,"Ein Beet aufziehen. Gleiche Breite und Höhe ergeben einen Kreis.");
        Form(Left+117,269,113,"Dreieck",PlotStyle.Triangle,"Ein Dreieck aufziehen. Beginne auf der Seite der Spitze.");
        Form(Left+234,269,113,"Freiform",PlotStyle.Polygon,"Ein einziges Beet mit eigenen Ecken. Auch nach innen versetzte Ecken sind möglich.");
        if(App.SingleBed){
            T("Ein zusammenhängendes Beet",Left,338,Span,20,Green,false,true);
            Hint(App.Nodes?"Ecken anklicken und ziehen. Entf löscht die markierte Ecke. Die letzte Kante schließt sich automatisch.":
                App.Layout==PlotStyle.Oval?"Ziehe Breite und Höhe auf. Für einen Kreis wähle gleiche Maße.":"Von der Spitze zur Grundseite ziehen. +90° dreht das Beet. Für ein schiefes Dreieck mit Freiform drei Ecken setzen.",
                Left,367,Span,Fade,16,20);
            Hint("Die Fläche bestimmt den Bedarf. Für mehrere Kulturen danach das leere Beet wählen und aufteilen.",Left,449,Span,Green,16,20);
        }else{
            ChoiceButton(Left,321,168,37,"2-m-Raster",()=>{App.Aligned=true;App.UpdateDraft();},App.Aligned,size:16);
            ChoiceButton(Left+178,321,169,37,"Metergenau",()=>{App.Aligned=false;App.UpdateDraft();},!App.Aligned,size:16);
            RangeField("rows","Reihenlücke",Left,376,Span,App.RowGap,0,4,n=>{App.RowGap=n;App.UpdateDraft();},"m");
            RangeField("beds","Beetlücke",Left,422,Span,App.BedGap,0,4,n=>{App.BedGap=n;App.UpdateDraft();},"m");
            Toggle("across",Left,470,214,"Reihen drehen",App.Across,v=>{App.Across=v;App.UpdateDraft();},"Abstände über die andere Achse anwenden");
            Button(Left+224,470,123,36,"Vorgaben",()=>{App.RowGap=App.BedGap=0;App.Across=App.RaisedBeds=false;App.Aligned=true;App.UpdateDraft();},size:16);
        }
        ChoiceButton(Left,516,168,37,"Ebenerdig",()=>App.RaisedBeds=false,!App.RaisedBeds,size:16,advice:BedAdvice(false));
        ChoiceButton(Left+178,516,169,37,"Hochbeet",()=>App.RaisedBeds=true,App.RaisedBeds,size:16,advice:BedAdvice(true));
        Box(Left,562,Span,62,Pine,13);
        var plan=App.BedPreview;
        int nBeds=plan?.Ready.Count??0;
        T(plan?.Form is {} form?$"{form.Width} × {form.Depth} m · {form.Area:0.##} m² · 1 Beet":
            $"{nBeds*4} m² · {nBeds} Saatportionen · {plan?.Skipped.Count??0} ausgelassen",Left+12,580,323,15,Milk);
        T(BedTradeoff(App.RaisedBeds),Left+12,605,323,15,Sub);
        Hint(App.SingleBed?(App.ShapeError!=""?App.ShapeError:plan?.Hint is {Length:>0} reason?reason:"Grün passt. Rot markiert eine gesperrte Fläche."):
            App.Brush?"Ziehen ergänzt. Klick auf Markierung oder Umschalt + Ziehen entfernt. Strg + Z macht rückgängig.":
            App.Nodes?"Nur ganze Beete passen in den Umriss. Entf löscht die gewählte Ecke.":
            App.Draft!=null?"Abstände bis zur Bestätigung anpassen. Aussaat separat unter Saatgut.":
            App.Layout==PlotStyle.Outline?"Eine freie Kontur zeichnen. Beim Loslassen schließt sich der Umriss.":
            "Eine Fläche aufziehen. Jedes Beet misst 2 × 2 m.",Left,642,Span,Fade,16,20);
        Button(Left,689,101,43,"Lösen",App.ResetDrawing,
            blocked:(App.Draft!=null)?null:"Zeichne zuerst den Verlauf.",size:16);
        Button(Left+111,689,236,43,"Beete anlegen",App.ConfirmStroke,
            blocked:(App.Draft!=null&&nBeds>0)?null:"Markiere einen freien Platz auf deiner Wiese.",primary:true);
    }

    void LaneControls()
    {
        string[] styles=["Gerade","Kurve","Freihand","Punkte"];
        for(int i=0;i<styles.Length;i++){
            int index=i;
            ChoiceButton(Left+i*88,449,83,37,styles[i],()=>{
                App.ResetDrawing();App.Trace=(Main.TraceMode)index;
            },(int)App.Trace==i,size:15);
        }
        if(App.Plan=="path"){
            RangeField("path","Breite",Left,496,Span,App.PathWidth,1,5,n=>{App.PathWidth=n;App.UpdateDraft();},"m");
            Choice("paving",Left,543,Span,["Kies     ·     1 €/m²     ·     2,45 m/s","Pflaster     ·     3 €/m²     ·     2,85 m/s"],
                App.Pavers?1:0,n=>{App.Pavers=n==1;App.UpdateDraft();},"Nur neu angelegte Stücke werden berechnet.");
        }else{
            Button(Left,504,Span,36,$"Einzelstück drehen    ·    R    {App.PlanTurn*90}°",()=>App.PlanTurn=(App.PlanTurn+1)%4,size:17);
            T("Ein Segment pro Meter   ·   2 €",Left,565,Span,16,Fade);
        }
        T(App.RoadHint!=""?App.RoadHint:"Strecke auf der Wiese ziehen",Left,602,Span,16,App.RoadOK||App.RoadHint==""?Ink:Rust,true);
        bool pending=App.Chord!=null||App.Draft!=null;
        Button(Left,632,132,42,pending?"Verwerfen":"Rücknahme",()=>{if(App.Nodes&&App.Draft!=null)App.ResetDrawing();else App.UndoDrawing();},
            blocked:(pending||V.CanUndoLine)?null:"Es gibt keine Kurve oder neue Strecke zum Zurücknehmen.",size:16,control:pending?"Kurve abbrechen":"Bau zurücknehmen");
        Button(Left+142,632,205,42,"Strecke bauen",App.ConfirmStroke,
            blocked:(App.Draft!=null&&App.RoadOK)?null:App.Draft==null?"Setze die Punkte der Strecke.":App.ShapeError!=""?App.ShapeError:"Prüfe Zugang, Guthaben und Verlauf.",primary:true,size:17);
    }
    void SketchStatus()
    {
        string hint,detail;
        bool issue=false;
        if(App.LaneTool){
            hint=App.Trace switch{
                Main.TraceMode.Curve when App.Chord!=null=>"Bogen mit der Maus formen. Klicken zum Fixieren.",
                Main.TraceMode.Curve=>"Vom Anfang bis zum Ende ziehen, dann Bogen formen.",
                Main.TraceMode.Freehand=>"Maustaste halten und frei zeichnen. Loslassen zum Planen.",
                _=>"Klicken oder eine gerade Strecke ziehen."
            };
            if(App.Draft!=null)hint="Entwurf anpassen, dann bestätigen. Esc verwirft.";
            detail=App.RoadHint!=""?App.RoadHint:App.Plan=="path"?"Kiesweg   ·   1 € je m²":"Holzzaun   ·   2 € je Segment";
            issue=!App.RoadOK&&App.RoadHint!="";
        }else{
            var plan=App.BedPreview;
            int blocked=plan?.Skipped.Count??0;
            issue=blocked>0;
            hint=issue?$"{blocked} ausgelassen   ·   {plan!.Hint}":"Die Figur legt die Beete von Hand an. Orange zeigt offene Arbeiten.";
            detail=plan==null?"Boden auswählen":$"{plan.Ready.Count} "+(plan.Ready.Count==1?"Beet":"Beete")+$"   ·   {plan.Area:0.##} m²";
        }
        if(App.Nodes)PointTools(ref detail,ref hint,ref issue);
        Card(416,687,753,74,Pine,15);
        T(detail,433,710,719,21,issue?Coral:Ochre,true);
        T(hint,433,740,719,17,Milk,true);
    }
}

public partial class Hud
{
    void PhaseTray(){
        if(!App.CanPlan)return;
        bool active=(App.Draft!=null||App.Anchor!=null)&&App.ShapeError=="";
        if(!active&&V.PhaseCount==0)return;
        int index=Math.Clamp(App.PhaseIndex,0,Math.Max(0,V.PhaseCount-1));
        var b=S.Plans?.ElementAtOrDefault(index);
        Card(436,619,729,59,Pine,13);
        Button(446,629,110,39,"Vormerken",App.Remember,
            blocked:(active)?null:"Zeichne einen gültigen Grundriss oder wähle einen freien Standort.",dark:true,size:16);
        SwitchButton(563,629,90,39,App.ShiftPhase?"Ziel wählen":"Versetzen",()=>{App.ShiftPhase=!App.ShiftPhase;App.ErasePhase=false;
            if(App.ShiftPhase)App.Tell("Klicke auf den neuen Ausgangspunkt. Esc bricht ab.");},
            blocked:(active)?null:"Zeichne einen gültigen Grundriss oder wähle einen freien Standort.",on:App.ShiftPhase,dark:true,size:15,control:"Vorlage versetzen");
        Button(660,629,67,39,"+90°",()=>{if(App.ActivePhase() is {} d)App.ShiftPlan(d.Points[0],1);},
            blocked:(active)?null:"Zeichne einen gültigen Grundriss oder wähle einen freien Standort.",dark:true,size:15);
        if(b==null){T("Entwurf für später speichern   ·   kostenlos",745,649,399,16,Sub,true);return;}
        Button(738,629,47,39,"‹",()=>{App.PhaseIndex=(index+V.PhaseCount-1)%V.PhaseCount;App.ErasePhase=false;},
            blocked:(V.PhaseCount>1)?null:"Erst bei mehreren gespeicherten Bauphasen kannst du wechseln.",dark:true,size:22,control:"Phase zurück");
        Button(791,629,202,39,$"{index+1}/{V.PhaseCount}   {(b.Raised?"Hochbeet":Spec.All[b.Kind].Name)} öffnen",()=>App.Recall(b),false,true,true,15,"Phase öffnen");
        Button(999,629,47,39,"›",()=>{App.PhaseIndex=(index+1)%V.PhaseCount;App.ErasePhase=false;},
            blocked:(V.PhaseCount>1)?null:"Erst bei mehreren gespeicherten Bauphasen kannst du wechseln.",dark:true,size:22,control:"Phase weiter");
        RiskButton(1052,629,103,39,App.ErasePhase?"Ja, löschen":"Löschen",()=>{
            if(!App.ErasePhase){App.ErasePhase=true;return;}
            App.Act(V.RemovePhase(index),true);App.ErasePhase=false;App.PhaseIndex=Math.Max(0,index-1);
        },App.ErasePhase,true,true,15,"Phase löschen");
    }
}

public partial class Hud
{
    bool crossCut;
    int cutPosition;
    (Site Site,bool Cross,int Cut)? splitKey;
    BedOutline[] pieces=[];
    void OpenMixedBed(Site site){
        App.Open("mixed");App.Selected=site.Id;
        crossCut=site.D>site.W;
        cutPosition=Math.Max(1,Math.Max(site.D,site.W)/2);
        splitKey=null;
        App.Focus(site);
    }
    void MixedBedPanel(){
        if(App.Target is not {Kind:"bed"} b)return;
        Side($"Beet {b.BedNumber}   /   {b.Area:0.##} m²","Mischkultur",580);
        Hint("Unterteile die freie Fläche. Jeder Bereich lässt sich einzeln säen, gießen und ernten.",Left,234,Span,Ink,17,21);
        void SetAxis(bool cross){
            crossCut=cross;cutPosition=Math.Max(1,(cross?b.D:b.W)/2);
        }
        ChoiceButton(Left,296,169,38,"Links / rechts",()=>SetAxis(false),!crossCut,size:16);
        ChoiceButton(Left+177,296,170,38,"Oben / unten",()=>SetAxis(true),crossCut,size:16);
        int extent=crossCut?b.D:b.W;
        if(extent>2)RangeField("mixed.cut","Teilen bei",Left,350,Span,cutPosition,1,extent-1,value=>cutPosition=value,"m");
        else T(extent==2?"In der Mitte teilen · 1 m":"Hier ist keine weitere Teilung möglich.",Left,369,Span,16,Fade);
        if(splitKey!=(b,crossCut,cutPosition)){
            splitKey=(b,crossCut,cutPosition);
            pieces=b.Field().Divide(b.BedNumber,crossCut,cutPosition);
        }
        bool valid=pieces.Length==2;
        if(valid){
            MarkForm(pieces[0],Mint,.36f,3,b.Raised);MarkForm(pieces[1],Ochre,.36f,3,b.Raised);
            Box(Left,400,Span,48,Pine,10);
            T($"Grün    {pieces[0].Area:0.##} m²",Left+12,424,154,17,Mint);
            T($"Gold    {pieces[1].Area:0.##} m²",Left+180,424,154,17,Ochre);
        }else Hint("Jeder Teil braucht mindestens 0,5 m² und eine zusammenhängende Fläche.",Left,405,Span,Rust,16,20);
        Button(Left,461,Span,42,"Bereich teilen",()=>{
            if(App.Act(V.SplitBed(b.Id,crossCut,cutPosition),true))App.Inspect(b.Id,false);
        },blocked:V.Busy?"Zuerst die Arbeit abschließen.":valid?null:"Ändere die Richtung oder die Position.",primary:true);
        int n=S.Sites.Count(s=>s.BedNumber==b.BedNumber);
        T(n==1?"Ein gemeinsamer Beetrand":$"Beet {b.BedNumber} hat {n} Bereiche.",Left,532,Span,17,Green);
        Button(Left,555,Span,40,"Alle Bereiche vereinen",()=>{
            if(App.Act(V.JoinBed(b.Id),true))App.Inspect(b.BedNumber,true);
        },blocked:n==1?"Dieses Beet ist noch nicht geteilt.":S.Sites.Any(s=>s.BedNumber==b.BedNumber&&F.Find(s.Id)?.Crop!="")?"Erst alle Bereiche leeren.":null,size:16);
        Button(Left,611,Span,40,"Zum Beet",()=>App.Inspect(b.Id,false),size:16);
    }
}
