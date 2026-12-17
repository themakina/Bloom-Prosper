using Godot;
namespace Tal;

// Die Rolle sagt, was eine Schaltfläche bedeutet. Aussehen, Zustand und
// Rückmeldung entstehen daraus an einer Stelle. Salbei gehört der einen
// Haupthandlung eines Dialogs, Gold und Messing der dauerhaften Auswahl.
internal enum FaceRole:byte
{
    Secondary,  // Nebenaktion
    Primary,    // Haupthandlung, höchstens eine je Karte
    Confirm,    // Bestätigen einer Buchung oder Entscheidung
    Cancel,     // Abbrechen, Zurück, Schließen
    Critical,   // Löschen, Abreißen, Überschreiben
    Tool,       // Werkzeug der Leiste, bleibt ausgewählt
    Navigation, // Zeile der seitlichen Navigation und ihrer Listen
    Tab,        // Reiter
    Option,     // eine Wahl aus mehreren
    Switch,     // Umschalter an oder aus
    Symbol,     // reine Symbolschaltfläche
    Stepper,    // Mengensteuerung und Blättern
    Context,    // Aktion eines Kontextmenüs
    Flat        // flache Fläche in Kopfzeile, Liste oder Karte
}

[Flags]
internal enum FaceMode:ushort
{
    None=0,Hover=1,Down=2,Selected=4,Disabled=8,Locked=16,Busy=32,Success=64,Error=128,Fresh=256,Attention=512
}

// Ein gezeichnetes Bedienelement dieses Bildes: Lage, Rolle, Zustand, Schrift-
// und Flächenfarbe. Fokus, Prüfungen und Rückmeldung lesen daraus.
internal readonly record struct FaceInfo(Rect2 Bounds,string Id,FaceRole Role,FaceMode Mode,int Radius,int Hit,Color Ink,Color Ground,Color Line);

// Was eine Aktion bewirkt und was ihr fehlt. Alle Angaben stammen aus dem Spielstand.
internal readonly record struct ActionBrief(string? For=null,string? Cost=null,string? Effect=null,string? Needs=null,string? Block=null,string? Way=null)
{
    internal bool Empty=>For==null&&Cost==null&&Effect==null&&Needs==null&&Block==null&&Way==null;
}

public partial class Hud
{
    static readonly Color Clear=new(0,0,0,0);
    readonly List<FaceInfo> faces=[];
    readonly List<string> clipped=[];
    readonly Dictionary<(Color fill,Color line,int radius,int weight,bool lip),StyleBoxFlat> plates=[];
    readonly HashSet<string> attendNow=[],attendLast=[],busyNow=[],busyLast=[],freshNow=[],freshLast=[],
        lockedNow=[],lockedLast=[],openNow=[],openLast=[];
    readonly Dictionary<string,float> freshLife=[];
    readonly Dictionary<string,ActionBrief> briefs=[];
    readonly Dictionary<string,string> tight=[];
    readonly List<string> spent=[];
    Font strong=null!;
    Rect2 lastPress;
    float pressLife,elapsed,clock,echoLife;
    string echoId="",lastLabel="";
    bool echoFail;
    readonly Dictionary<Rect2,float> warm=[];
    readonly List<Rect2> coldFrames=[];
    // Erzwungener Zustand für den Musterbogen der Proben.
    FaceMode pose;
    Vector2 MouseAt=>GetLocalMousePosition();
    static bool Pressing=>Input.IsMouseButtonPressed(MouseButton.Left);
    internal IReadOnlyList<FaceInfo> Faces=>faces;

    void AdvanceInk(float dt){
        elapsed=dt;
        clock=(clock+dt)%3600;
        pressLife=Math.Max(0,pressLife-dt);
        echoLife=Math.Max(0,echoLife-dt);
        coldFrames.Clear();
        var mouse=MouseAt;
        foreach(var (rect,value) in warm){
            if(rect.HasPoint(mouse))continue;
            if(value<=dt||StylePrefs.Still)coldFrames.Add(rect);
            else warm[rect]=value-dt;
        }
        foreach(var key in coldFrames)warm.Remove(key);
        if(freshLife.Count>0){
            spent.Clear();
            foreach(var (id,life) in freshLife)if(life<=dt)spent.Add(id);else freshLife[id]=life-dt;
            foreach(var id in spent)freshLife.Remove(id);
        }
    }
    Vector2 DrawOrigin=>side?panelOrigin-new Vector2(Right,116)*panelScale:shift;
    float DrawScale=>side?panelScale:zoom;
    void Spin(string key,float x,float y,float size,Color tint,float angle){
        DrawSetTransform(DrawOrigin+new Vector2(x,y)*DrawScale,angle,Vector2.One*DrawScale);
        Sign(key,0,0,size,tint);
        DrawSetTransform(DrawOrigin,0,Vector2.One*DrawScale);
    }
    void Acknowledge(Rect2 r){
        lastPress=r;pressLife=StylePrefs.Still?0:Botanical.ClickTime;
    }
    // Einmal je Bild. Marken des letzten Bildes gelten weiter, damit die
    // Reihenfolge von Markieren und Zeichnen keine Rolle spielt.
    void BeginFaces(){
        faces.Clear();clipped.Clear();briefs.Clear();ToastShown=false;
        Carry(attendNow,attendLast);Carry(busyNow,busyLast);Carry(freshNow,freshLast);Carry(lockedNow,lockedLast);Carry(openNow,openLast);
    }
    static void Carry(HashSet<string> now,HashSet<string> last){
        if(last.Count>0)last.Clear();
        if(now.Count==0)return;
        foreach(var id in now)last.Add(id);
        now.Clear();
    }
    // Aufmerksamkeit: Die genannte Schaltfläche wird ruhig hervorgehoben, solange der Aufruf je Bild erfolgt.
    internal void Attend(string label)=>attendNow.Add(label);
    // Neu freigeschaltet: bleibt markiert, solange der Aufruf je Bild erfolgt.
    internal void Fresh(string label)=>freshNow.Add(label);
    // Verarbeitung: Die Schaltfläche nimmt bis zum Ende keine weitere Eingabe an.
    internal void Busy(string label)=>busyNow.Add(label);
    // Kosten, Wirkung, Voraussetzung und Ausweg zu einer Schaltfläche dieses Bildes.
    internal void Brief(string label,in ActionBrief brief){if(!brief.Empty)briefs[label]=brief;}
    void Echo(string label,bool failure){
        echoId=label;echoFail=failure;echoLife=Botanical.EchoTime;
    }
    internal FaceMode ModeOf(string label){
        for(int i=faces.Count-1;i>=0;i--)if(faces[i].Id==label)return faces[i].Mode;
        return FaceMode.None;
    }
    internal FaceRole? RoleOf(string label){
        for(int i=faces.Count-1;i>=0;i--)if(faces[i].Id==label)return faces[i].Role;
        return null;
    }
    FaceRole? RoleAt(int hit){
        for(int i=faces.Count-1;i>=0;i--)if(faces[i].Hit==hit)return faces[i].Role;
        return null;
    }
    // Ein Doppelklick löst dieselbe Schaltfläche nur einmal aus. Mengentasten und
    // einfache Nebenaktionen bleiben schnell wiederholbar.
    static bool Guarded(FaceRole? role)=>role is FaceRole.Primary or FaceRole.Confirm or FaceRole.Critical or FaceRole.Switch or FaceRole.Option
        or FaceRole.Tab or FaceRole.Navigation or FaceRole.Tool;

    StyleBoxFlat Plate(Color fill,Color line,int radius,int weight,bool lip){
        var key=(fill,line,radius,weight,lip);
        if(plates.TryGetValue(key,out var box))return box;
        if(plates.Count>1024)plates.Clear();
        box=new StyleBoxFlat{BgColor=fill,CornerDetail=6,AntiAliasing=true,DrawCenter=fill.A>0};
        box.SetCornerRadiusAll(radius);
        if(line.A>0){box.BorderColor=line;box.SetBorderWidthAll(weight);}
        if(lip){box.ShadowColor=new Color(Botanical.Shade,.44f);box.ShadowSize=2;box.ShadowOffset=new(0,1.5f);}
        return plates[key]=box;
    }
    static bool Bare(FaceRole role)=>role is FaceRole.Tool or FaceRole.Navigation or FaceRole.Context or FaceRole.Flat or FaceRole.Tab or FaceRole.Cancel;
    (Color fill,Color line,int weight,Color fg,bool lip) Skin(FaceRole role,FaceMode m,float heat){
        bool hc=StylePrefs.Contrast,on=(m&FaceMode.Selected)!=0;
        Color fill,hot,line,fg;int weight=1;bool lip=false;
        if((m&(FaceMode.Disabled|FaceMode.Locked))!=0){
            // Nicht verfügbar: matt und ohne Tiefe. Die Auswahlmarke bleibt sichtbar.
            bool bare=Bare(role);
            fill=bare?on?new Color(Ink,.5f):Clear:new Color(Ink,hc?1:.66f);
            line=bare?Clear:new Color(hc?Sub:Line,hc?1:.36f);
            return (fill,line,1,hc?Sub:Botanical.Dim,false);
        }
        switch(role){
            case FaceRole.Primary:case FaceRole.Confirm:
                fill=Mint;hot=Botanical.SageHigh;line=Botanical.SageHigh;fg=Ink;lip=true;break;
            case FaceRole.Critical:
                if(on){fill=Botanical.Clay;hot=Botanical.ClayHigh;line=Fault;fg=White;weight=2;lip=true;}
                else{fill=Botanical.Ember;hot=Botanical.Ember.Lerp(Botanical.Clay,.5f);line=new Color(Fault,.9f);fg=Fault;}
                break;
            case FaceRole.Cancel:
                fill=Clear;hot=new Color(Botanical.Hover,.66f);line=new Color(Sub,.5f);fg=Milk;break;
            case FaceRole.Tool:
                if(on){fill=Ochre;hot=Botanical.GoldHigh;line=Botanical.GoldHigh;fg=Ink;lip=true;}
                else{fill=Clear;hot=Botanical.Hover;line=Clear;fg=Milk;}
                break;
            case FaceRole.Navigation:case FaceRole.Context:case FaceRole.Flat:
                fill=on?new Color(Botanical.Hover,.82f):Clear;hot=on?Botanical.Hover.Lightened(.09f):Botanical.Hover;line=Clear;
                // Ein Verweis in der Kopfzeile ist so leise wie ein Reiter und hellt erst unter dem Zeiger auf.
                fg=role==FaceRole.Flat&&linkSign!=null&&!on?Sub:Milk;break;
            case FaceRole.Tab:
                fill=on?Deep:Clear;hot=on?Botanical.Hover:new Color(Botanical.Hover,.62f);line=Clear;fg=on?Milk:Sub;break;
            case FaceRole.Option:case FaceRole.Switch:
                if(on){fill=Botanical.Olive;hot=Botanical.OliveHigh;line=Botanical.Brass;fg=Milk;weight=2;lip=true;break;}
                goto default;
            default:
                fill=Botanical.Petrol;hot=Botanical.PetrolHigh;line=new Color(Botanical.Trim,.62f);fg=Milk;lip=true;break;
        }
        if(heat>0){
            fill=fill.A==0?new Color(hot.R,hot.G,hot.B,hot.A*heat):fill.Lerp(hot,heat);
            line=line.A==0?Bare(role)?new Color(Botanical.Edge,.5f*heat):line:line.Lerp(role is FaceRole.Primary or FaceRole.Confirm||on?line.Lightened(.2f):Botanical.Edge,heat);
            if((role==FaceRole.Tab||role==FaceRole.Flat&&linkSign!=null)&&!on)fg=Sub.Lerp(Milk,heat);
        }
        if((m&FaceMode.Down)!=0&&fill.A>0)fill=fill.Darkened(.15f);
        if(hc){
            // Hoher Kontrast: deckende Flächen, helle Kontur, Auswahl mit breitem Rahmen.
            if(fill.A>0)fill=new Color(fill,1);
            if(line.A>0||on)line=on?White:Milk;
            if(on)weight=3;
            fg=fill.A>.5f&&Botanical.Luma(fill)>.45f?Ink:White;
        }
        return (fill,line,weight,fg,lip);
    }

    // Zeichnet und registriert genau ein Bedienelement. Die projizierten Maße
    // gelten zugleich für Fokus, Hinweis und Animation. Befehle laufen auf der
    // ursprünglichen Eingabekante und werden nie verzögert.
    Color Face(FaceRole role,Rect2 r,string id,Action run,bool selected=false,bool enabled=true,string? tip=null,int radius=-1){
        var rr=ScreenRect(r);
        bool marked=attendNow.Count+attendLast.Count+busyNow.Count+busyLast.Count+freshNow.Count+freshLast.Count+freshLife.Count>0;
        bool busy=enabled&&(marked&&(busyNow.Contains(id)||busyLast.Contains(id))||(pose&FaceMode.Busy)!=0);
        bool live=enabled&&!busy;
        bool over=live&&(Hot(r)||(pose&FaceMode.Hover)!=0);
        float amt=warm.GetValueOrDefault(rr);
        if(over)warm[rr]=amt=StylePrefs.Still||pose!=0?Botanical.HoverTime:Math.Min(Botanical.HoverTime,amt+elapsed);
        bool down=live&&(pressLife>0&&rr==lastPress||over&&Pressing||(pose&FaceMode.Down)!=0);
        var mode=selected?FaceMode.Selected:FaceMode.None;
        if(!enabled){
            // Eine Sperre nennt ihren Grund. Reiter, Mengentasten und Symbole am
            // Anschlag sind nur gerade nicht anwendbar.
            bool locked=tip!=null&&!doneFace&&role is not (FaceRole.Stepper or FaceRole.Tab or FaceRole.Symbol);
            mode|=locked?FaceMode.Locked:FaceMode.Disabled;
            if(locked)lockedNow.Add(id);
        }else{
            // Eben noch gesperrt, jetzt frei: kurz als neu verfügbar zeigen. Das gilt für
            // Haupthandlung, Werkzeug und Navigation. Nebenaktionen werden still frei,
            // sonst leuchtet nach einem Schritt die halbe Karte.
            if(lockedLast.Count>0&&role is (FaceRole.Primary or FaceRole.Confirm or FaceRole.Tool or FaceRole.Navigation)&&
                lockedLast.Contains(id)&&!openLast.Contains(id)&&!lockedNow.Contains(id)&&!freshLife.ContainsKey(id))
                freshLife[id]=Botanical.UnlockTime;
            openNow.Add(id);
            if(busy)mode|=FaceMode.Busy;
            if(marked){
                if(attendNow.Contains(id)||attendLast.Contains(id))mode|=FaceMode.Attention;
                if(freshNow.Contains(id)||freshLast.Contains(id)||freshLife.ContainsKey(id))mode|=FaceMode.Fresh;
            }
        }
        if(echoLife>0&&id==echoId)mode|=echoFail?FaceMode.Error:FaceMode.Success;
        if(enabled)mode|=pose&(FaceMode.Success|FaceMode.Error|FaceMode.Fresh|FaceMode.Attention);
        if(over)mode|=FaceMode.Hover;
        if(down)mode|=FaceMode.Down;
        float heat=amt<=0?0:MathF.Round(5*amt/Botanical.HoverTime)*.2f;
        float px=r.Position.X,py=r.Position.Y,w=r.Size.X,h=r.Size.Y;
        int rad=radius>=0?Botanical.Corner(radius,w,h):role==FaceRole.Tool?Botanical.Panel:Botanical.Control;
        rad=Math.Min(rad,(int)(Math.Min(w,h)/3));
        var (fill,line,weight,fg,lip)=Skin(role,mode,heat);
        float sink=down?1:0;
        if(fill.A>0||line.A>0){
            DrawStyleBox(Plate(fill,line,rad,weight,lip&&!down),new(px,py+sink,w,h-sink));
            if(fill.A>.55f){
                if(h>=16&&w>=14)paper.Add((rr,fill));
                if(h>=24&&!StylePrefs.Contrast&&!Bare(role)){
                    // Innenkante: oben ein feines Licht, gedrückt ein Schatten.
                    var rim=down?new Color(Ink,.3f):new Color(1,1,1,Botanical.Luma(fill)>.45f?.36f:.09f);
                    DrawLine(new(px+rad,py+sink+1.5f),new(px+w-rad,py+sink+1.5f),rim,1);
                }
            }
        }
        var ground=fill;
        if(fill.A<.55f){
            // Flache Elemente stehen auf der Karte darunter. Deren Farbe bestimmt die Schrift.
            fg=TextOn(rr.GetCenter(),fg);
            var under=Pine;
            for(int i=paper.Count-1;i>=0;i--)if(paper[i].rect.HasPoint(rr.GetCenter())){under=paper[i].color;break;}
            ground=under.Lerp(new Color(fill,1),fill.A);
        }
        if(selected){
            // Auswahl zeigt sich zusätzlich zur Farbe über eine Messingmarke.
            var mark=StylePrefs.Contrast?White:Botanical.Brass;
            switch(role){
                case FaceRole.Navigation:case FaceRole.Context:case FaceRole.Flat:
                    float bar=Math.Min(24,h*.56f);Box(px+2,py+(h-bar)*.5f,3,bar,mark,2);break;
                case FaceRole.Tab:Box(px+7,py+h-3,w-14,3,mark,2);break;
                case FaceRole.Option:if(h>=24&&!tileFace)Box(px+w*.5f-9,py+h-5,18,2,mark,1);break;
                case FaceRole.Tool:Box(px+w*.5f-12,py+h-6,24,3,new Color(Ink,.78f),2);break;
            }
        }
        if((mode&(FaceMode.Attention|FaceMode.Fresh))!=0){
            // Ruhiger Puls. Bei reduzierter Bewegung steht der Ring still.
            float pulse=StylePrefs.Still?1:MathF.Round((.58f+.42f*MathF.Sin(clock*Botanical.PulseRate))*8)*.125f;
            if((mode&FaceMode.Fresh)!=0&&freshLife.TryGetValue(id,out float life)&&!StylePrefs.Still)
                pulse=MathF.Round(MathF.Sin(MathF.PI*Math.Clamp(life/Botanical.UnlockTime,0,1))*8)*.125f;
            if(pulse>0)Ring(new(px-3,py-3,w+6,h+6),new Color(Botanical.Brass,pulse),rad+3,2);
            // Die Eckmarke unterscheidet beide Zustände auch im Standbild:
            // Punkt für Aufmerksamkeit, Stern für neu freigeschaltet.
            var pip=new Vector2(px+w-4,py+4);
            if((mode&FaceMode.Attention)!=0){DrawCircle(pip,5,Ink,true,-1,true);DrawCircle(pip,3.4f,Botanical.Gold,true,-1,true);}
            else{DrawCircle(pip,7.5f,Ink,true,-1,true);Sign("star",pip.X,pip.Y,11,Botanical.Gold);}
        }
        if((mode&(FaceMode.Success|FaceMode.Error))!=0){
            // Rückmeldung am Auslöser: Rahmen und Zeichen, nicht nur Farbe.
            bool bad=(mode&FaceMode.Error)!=0;
            var tone=bad?Fault:Positive;
            Ring(new(px-1,py-1,w+2,h+2),tone,rad+1,2);
            var pip=new Vector2(px+w-5,py+5);
            DrawCircle(pip,8,Ink,true,-1,true);DrawCircle(pip,6.6f,tone,true,-1,true);
            Sign(bad?"close":"check",pip.X,pip.Y,9,Ink);
        }
        if(live)hits.Add((r,run,id));
        hints.Add((rr,id,enabled,tip));
        faces.Add(new(rr,id,role,mode,(int)MathF.Round(rad*DrawScale),live?hits.Count-1:-1,fg,ground,line.A>0?ground.Lerp(new Color(line,1),line.A):ground));
        return fg;
    }
    // Ältere Aufrufe: flach = Fläche ohne Platte, aktiv = ausgewählt.
    Color ActionFace(Rect2 r,string id,Action run,bool active=false,bool enabled=true,string? tip=null,
        int radius=10,bool flat=false,bool sage=false)=>
        Face(sage&&active?FaceRole.Primary:flat?FaceRole.Flat:active?FaceRole.Option:FaceRole.Secondary,r,id,run,active&&!sage,enabled,tip,radius);

    static string? SymbolOf(string title)=>title switch{"×"=>"close","‹"=>"prev","›"=>"next","+"=>"plus","−" or "–"=>"minus",_=>null};
    void FaceButton(Rect2 rect,string title,Action handler,bool primary,bool enabled,int size,string? control,string? advice)=>
        FaceButton(primary?FaceRole.Primary:FaceRole.Secondary,rect,title,handler,false,enabled,size,control,advice);
    void FaceButton(FaceRole role,Rect2 rect,string title,Action handler,bool selected,bool enabled,int size,string? control,string? advice){
        var id=control??title;
        string? symbol=SymbolOf(title);
        if(symbol!=null&&role==FaceRole.Secondary)role=title is "×" or "–"?FaceRole.Symbol:FaceRole.Stepper;
        var fg=Face(role,rect,id,handler,selected,enabled,advice);
        var mode=faces[^1].Mode;
        float w=rect.Size.X,h=rect.Size.Y,x=rect.Position.X,y=rect.GetCenter().Y+((mode&FaceMode.Down)!=0?.5f:0);
        if(symbol!=null){Sign(symbol,x+w/2,y,Math.Min(22,Math.Min(w,h)-11),fg);return;}
        // Ein Zeichen vor dem Text trägt die Bedeutung zusätzlich zur Farbe.
        string? lead=(mode&FaceMode.Busy)!=0?"busy":(mode&FaceMode.Locked)!=0?"lock":role==FaceRole.Critical?"warn":role==FaceRole.Confirm?"check":linkSign;
        // Ein Verweis hat keine Platte und braucht deshalb keinen Innenabstand.
        float left=lead!=null&&lead==linkSign?2:8,right=left;
        int step=Botanical.LabelStep(size);
        var align=HorizontalAlignment.Center;
        if(role==FaceRole.Switch){
            if(!plainSwitch&&w>=112&&strong.GetStringSize(title,fontSize:Math.Min(step,14)).X<=w-54){
                // Schieber links, Beschriftung direkt daneben: Die Lage des Knopfs zeigt den
                // Zustand unabhängig von der Farbe. Godots Umschalter tragen dieselbe Form.
                bool hc=StylePrefs.Contrast,dim=(mode&(FaceMode.Disabled|FaceMode.Locked))!=0;
                float tx=x+10,ty=y-SliderHeight*.5f;
                Box(tx,ty,SliderWidth,SliderHeight,selected?new Color(Botanical.Brass,dim?.45f:1):new Color(Ink,hc?1:dim?.5f:.72f),8);
                Ring(new(tx,ty,SliderWidth,SliderHeight),dim?new Color(Botanical.Dim,.5f):selected?Botanical.GoldHigh:hc?Milk:new Color(Sub,.6f),8);
                DrawCircle(new(tx+(selected?SliderWidth-8:8),y),5,selected?Ink:dim?new Color(Botanical.Dim,.7f):hc?Milk:Sub,true,-1,true);
                left=10+SliderWidth+8;align=HorizontalAlignment.Left;lead=(mode&FaceMode.Locked)!=0?lead:null;
            }else if(selected&&h>=24){
                // Fehlt der Platz für den Schieber, tragen Fläche, Rahmen und Messingmarke den Zustand.
                Box(x+w*.5f-9,rect.Position.Y+h-5,18,2,StylePrefs.Contrast?White:Botanical.Brass,1);
            }
        }
        if(lead!=null){
            // Das Zeichen steht nur dann vor dem Text, wenn die Beschriftung daneben in ihrem Schriftgrad
            // Platz hat. Sonst rückt es in die Ecke und die Beschriftung behält Größe und Mitte.
            // Ein Verweis braucht nur Platz für Pfeil und Beschriftung.
            bool room=lead==linkSign?strong.GetStringSize(title,fontSize:step).X+21<=w-4:w>84&&strong.GetStringSize(title,fontSize:step).X<=w-left-right-27;
            if(room){
                // Der Pfeil eines Verweises steht direkt vor der Beschriftung, beide zusammen mittig.
                if(lead==linkSign){
                    float span=21+strong.GetStringSize(title,fontSize:Math.Min(step+3,(int)Math.Round(step*StylePrefs.Text*.01f))).X;
                    left=Math.Max(left,(w-span)*.5f);align=HorizontalAlignment.Left;
                }
                if(lead=="busy"&&!StylePrefs.Still)Spin("busy",x+left+9,y,17,fg,clock*5.2f);
                else Sign(lead,x+left+9,y,17,fg);
                left+=21;
            }else if(h>=26&&lead!=linkSign)Sign(lead,x+w-9,rect.Position.Y+9,11,fg);
        }
        Label(title,x+left,y,w-left-right,h,step,fg,id,align);
    }

    // Beschriftung einer Schaltfläche in festen Schriftgraden. Reicht der Platz
    // nicht, werden erst die Trenner enger, dann der Grad kleiner, dann zwei
    // Zeilen genutzt. Gekürzt wird nur als letzter Ausweg und dann gemeldet.
    void Label(string text,float x,float y,float w,float h,int step,Color c,string id,HorizontalAlignment align=HorizontalAlignment.Center){
        int size=Math.Min(step+3,(int)Math.Round(step*StylePrefs.Text*.01f));
        float width=strong.GetStringSize(text,fontSize:size).X;
        string raw=text;
        if(width>w&&text.Contains("  ")){
            if(!tight.TryGetValue(text,out var close)){
                if(tight.Count>256)tight.Clear();
                tight[text]=close=System.Text.RegularExpressions.Regex.Replace(text,@"\s{2,}"," ");
            }
            text=close;width=strong.GetStringSize(text,fontSize:size).X;
        }
        int floor=Math.Min(size,14);
        while(size>floor&&width>w){size--;width=strong.GetStringSize(text,fontSize:size).X;}
        if(width>w&&h>=38&&text.Length>7){
            var split=SplitLabel(raw,text);
            int top=Math.Min(size,Math.Max(13,(int)((h-8)*.42f)));
            // Mit Kürzel steht die Handlung allein in der ersten Zeile und das Kürzel abgesetzt darunter.
            if(split.Key.Length>0){
                int small=top;
                float Widest(int s)=>Math.Max(strong.GetStringSize(split.Head,fontSize:s).X,Body.GetStringSize(split.Key,fontSize:s).X);
                while(small>13&&Widest(small)>w)small--;
                if(Widest(small)<=w){
                    WriteSized(strong,split.Head,x,y-small*.58f,w,small,c,align,true);
                    WriteSized(Body,split.Key,x,y+small*.58f,w,small,KeyTone(c),align,true);
                    KeyedLines.Add(id);
                    return;
                }
            }
            // Sonst am Leerzeichen nahe der Mitte teilen, nie im Kürzel. Es bleibt am Ende der zweiten Zeile abgesetzt.
            if(split.First.Length>0){
                int small=top;
                float Tail(int s)=>split.Key.Length==0?0:strong.GetStringSize(" ",fontSize:s).X+Body.GetStringSize(split.Key,fontSize:s).X;
                float Widest(int s)=>Math.Max(strong.GetStringSize(split.First,fontSize:s).X,strong.GetStringSize(split.Second,fontSize:s).X+Tail(s));
                while(small>13&&Widest(small)>w)small--;
                if(Widest(small)<=w){
                    float lower=y+small*.58f;
                    WriteSized(strong,split.First,x,y-small*.58f,w,small,c,align,true);
                    if(split.Key.Length==0){WriteSized(strong,split.Second,x,lower,w,small,c,align,true);return;}
                    float second=strong.GetStringSize(split.Second,fontSize:small).X,full=second+Tail(small);
                    float start=align==HorizontalAlignment.Left?x:align==HorizontalAlignment.Right?x+w-full:x+(w-full)*.5f;
                    WriteSized(strong,split.Second,start,lower,second+2,small,c,HorizontalAlignment.Left,true);
                    WriteSized(Body,split.Key,start+full-Body.GetStringSize(split.Key,fontSize:small).X,lower,w,small,KeyTone(c),HorizontalAlignment.Left,true);
                    KeyedLines.Add(id);
                    return;
                }
            }
        }
        // Ein Tastenkürzel am Ende bleibt lesbar, tritt aber hinter die Handlung zurück:
        // gleiche Größe und Lage, leichterer Schnitt und etwas weniger Deckkraft.
        if(width<=w&&KeyTail(raw,text) is {Key.Length:>0} part){
            float start=align==HorizontalAlignment.Left?x:align==HorizontalAlignment.Right?x+w-width:x+(w-width)*.5f;
            float tail=strong.GetStringSize(part.Key,fontSize:size).X;
            WriteSized(strong,part.Head,start,y,width-tail+2,size,c,HorizontalAlignment.Left,true);
            WriteSized(Body,part.Key,start+width-tail,y,tail+2,size,KeyTone(c),HorizontalAlignment.Left,true);
            return;
        }
        if(WriteSized(strong,text,x,y,w,size,c,align,true))clipped.Add(id);
    }
    Color KeyTone(Color c)=>StylePrefs.Contrast?c:new Color(c,c.A*(c.Luminance>.5f?.78f:.9f));
    // Beschriftungen, deren Kürzel in zwei Zeilen abgesetzt stand. Die Formatprobe zählt sie.
    internal readonly HashSet<string> KeyedLines=[];

    // Zwei Zeilen einer Beschriftung, je Text gemerkt: Handlung und Kürzel getrennt sowie
    // eine Teilung am Leerzeichen nahe der Mitte der Handlung, die nie in das Kürzel fällt.
    sealed record LabelSplit(string Head,string Key,string First,string Second);
    readonly Dictionary<string,LabelSplit> splits=[];
    LabelSplit SplitLabel(string raw,string shown){
        if(splits.TryGetValue(shown,out var split))return split;
        if(splits.Count>256)splits.Clear();
        var (head,key)=KeyTail(raw,shown);
        string body=key.Length>0?head.TrimEnd(' ','·'):shown;
        int mid=body.Length/2,cut=-1;
        for(int d=0;d<mid&&cut<0;d++){
            if(body[mid-d]==' ')cut=mid-d;
            else if(mid+d<body.Length&&body[mid+d]==' ')cut=mid+d;
        }
        return splits[shown]=cut>0?new(body,key,body[..cut].TrimEnd(' ','·'),body[(cut+1)..].TrimStart(' ','·')):new(body,key,"","");
    }

    // „Speichern   F5“, „Wissen   Strg + K“, „Handel   M“: Das Kürzel steht nach dem letzten breiten Abstand.
    static readonly System.Text.RegularExpressions.Regex KeyEnd=new(@" {2,}(F\d{1,2}|Esc|Entf|Tab|Enter|Leertaste|(?:Strg|Umschalt|Alt) \+ \S+|[A-Z])$",
        System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    readonly Dictionary<string,(string Head,string Key)> keyTails=[];
    // „raw“ ist die Beschriftung mit ihren Abständen, „shown“ die gezeichnete, bei Enge mit schmalen Abständen.
    (string Head,string Key) KeyTail(string raw,string shown){
        if(keyTails.TryGetValue(shown,out var part))return part;
        if(keyTails.Count>256)keyTails.Clear();
        var hit=raw.AsSpan().IndexOfAny(PenMarks)<0?KeyEnd.Match(raw):System.Text.RegularExpressions.Match.Empty;
        string key=hit.Success?hit.Groups[1].Value:"";
        return keyTails[shown]=key.Length>0&&shown.Length>key.Length+1&&shown.EndsWith(key,StringComparison.Ordinal)?(shown[..^key.Length],key):(shown,"");
    }

    static readonly System.Buffers.SearchValues<char> PenMarks=System.Buffers.SearchValues.Create("→←↑↓↗✓★●⇧");
    static string PenKey(char c)=>c switch{'→'=>"arrow",'←'=>"arrowleft",'↑'=>"up",'↓'=>"down",'↗'=>"open",'✓'=>"check",'★'=>"star",'●'=>"dot",_=>"shift"};
    bool Write(Font font,string text,float x,float y,float w,int size,Color c,HorizontalAlignment align)=>
        WriteSized(font,text,x,y,w,Math.Min(size+3,(int)Math.Round(size*StylePrefs.Text*.01f)),TextOn(ScreenRect(new Rect2(x,y,w,0)).GetCenter(),c),align,true);
    // Schreibt eine Zeile. Pfeile, Haken, Sterne und Punkte sind eigene
    // Federzeichen und keine Ersatzglyphen einer Systemschrift.
    bool WriteSized(Font font,string text,float x,float y,float w,int size,Color c,HorizontalAlignment align,bool toned=false){
        if(!toned)c=TextOn(ScreenRect(new Rect2(x,y,w,0)).GetCenter(),c);
        if(text.AsSpan().IndexOfAny(PenMarks)>=0){WriteMarked(font,text,x,y,w,size,c,align);return false;}
        while(size>13&&font.GetStringSize(text,fontSize:size).X>w)size--;
        bool cut=size<=13&&text.Length>1&&font.GetStringSize(text,fontSize:size).X>w;
        if(cut){
            if(ScreenRect(new Rect2(x,y-size*.72f,w,size*1.44f)).HasPoint(hoverPoint))clippedAtPointer=text;
            int lo=0,hi=text.Length;
            while(lo+1<hi){
                int mid=(lo+hi)/2;
                if(font.GetStringSize(text[..mid]+"…",fontSize:size).X>w)hi=mid;
                else lo=mid;
            }
            if(lo>0&&char.IsHighSurrogate(text[lo-1]))lo--;
            text=text[..lo].TrimEnd()+"…";
        }
        DrawString(font,new(x,y+size*.35f),text,align,w,size,c);
        return cut;
    }
    void WriteMarked(Font font,string text,float x,float y,float w,int size,Color c,HorizontalAlignment align){
        float Measure(int s){
            float total=0;int from=0;
            for(int i=0;i<=text.Length;i++){
                if(i<text.Length&&!PenMarks.Contains(text[i]))continue;
                if(i>from)total+=font.GetStringSize(text[from..i],fontSize:s).X;
                if(i<text.Length)total+=s*.94f;
                from=i+1;
            }
            return total;
        }
        float width=Measure(size);
        while(size>13&&width>w){size--;width=Measure(size);}
        float px=Math.Max(x,align==HorizontalAlignment.Center?x+(w-width)*.5f:align==HorizontalAlignment.Right?x+w-width:x);
        int start=0;
        for(int i=0;i<=text.Length;i++){
            if(i<text.Length&&!PenMarks.Contains(text[i]))continue;
            if(i>start){
                string part=text[start..i];
                DrawString(font,new(px,y+size*.35f),part,HorizontalAlignment.Left,-1,size,c);
                px+=font.GetStringSize(part,fontSize:size).X;
            }
            if(i<text.Length){Sign(PenKey(text[i]),px+size*.47f,y,size*.84f,c);px+=size*.94f;}
            start=i+1;
        }
    }

    // Rollen mit derselben Parameterfolge wie Button. Das Wahrheitsfeld nach dem
    // Befehl bedeutet hier „ausgewählt“, „an“ oder bei kritischen Aktionen „scharf
    // geschaltet“, also die zweite Stufe einer Sicherheitsabfrage. PageButton
    // blättert und zählt: Am Anschlag ist er matt, aber nicht gesperrt.
    void TabButton(float x,float y,float w,float h,string title,Action handler,bool selected=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        FaceButton(FaceRole.Tab,new(x,y,w,h),title,handler,selected,enabled,size,control,advice);
    void TabButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool selected=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        FaceButton(FaceRole.Tab,new(x,y,w,h),title,handler,selected,blocked==null,size,control,blocked??advice);
    void ChoiceButton(float x,float y,float w,float h,string title,Action handler,bool selected=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        FaceButton(FaceRole.Option,new(x,y,w,h),title,handler,selected,enabled,size,control,advice);
    void ChoiceButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool selected=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        FaceButton(FaceRole.Option,new(x,y,w,h),title,handler,selected,blocked==null,size,control,blocked??advice);
    void SwitchButton(float x,float y,float w,float h,string title,Action handler,bool on=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        FaceButton(FaceRole.Switch,new(x,y,w,h),title,handler,on,enabled,size,control,advice);
    void SwitchButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool on=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        FaceButton(FaceRole.Switch,new(x,y,w,h),title,handler,on,blocked==null,size,control,blocked??advice);
    // Umschalter in einem engen Raster, etwa Wochentage oder die Aufgaben einer Person: alle ohne
    // Schieber, damit kurze und lange Beschriftungen gleich aussehen. „An“ zeigen Fläche,
    // Messingrahmen und Marke.
    bool plainSwitch;
    void ToggleButton(float x,float y,float w,float h,string title,Action handler,bool on=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null){
        plainSwitch=true;FaceButton(FaceRole.Switch,new(x,y,w,h),title,handler,on,enabled,size,control,advice);plainSwitch=false;
    }
    void ToggleButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool on=false,bool dark=false,int size=18,string? control=null,string? advice=null){
        plainSwitch=true;FaceButton(FaceRole.Switch,new(x,y,w,h),title,handler,on,blocked==null,size,control,blocked??advice);plainSwitch=false;
    }
    void RiskButton(float x,float y,float w,float h,string title,Action handler,bool armed=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        FaceButton(FaceRole.Critical,new(x,y,w,h),title,handler,armed,enabled,size,control,advice);
    void RiskButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool armed=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        FaceButton(FaceRole.Critical,new(x,y,w,h),title,handler,armed,blocked==null,size,control,blocked??advice);
    void ContextButton(float x,float y,float w,float h,string title,Action handler,bool selected=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        FaceButton(FaceRole.Context,new(x,y,w,h),title,handler,selected,enabled,size,control,advice);
    void ContextButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool selected=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        FaceButton(FaceRole.Context,new(x,y,w,h),title,handler,selected,blocked==null,size,control,blocked??advice);
    void PageButton(float x,float y,float w,float h,string title,Action handler,bool selected=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        FaceButton(FaceRole.Stepper,new(x,y,w,h),title,handler,selected,enabled,size,control,advice);
    void PageButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool selected=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        FaceButton(FaceRole.Stepper,new(x,y,w,h),title,handler,selected,blocked==null,size,control,blocked??advice);
    // Reiterleiste in einem Schriftgrad: Die Breiten folgen den Beschriftungen, damit
    // kein Reiter umbricht oder als einziger kleiner gesetzt wird. „titles“ muss
    // eine feste Liste sein, ihre Maße werden einmal gemerkt.
    readonly Dictionary<string[],float[]> tabSpans=[];
    void TabStrip(float x,float y,float w,float h,string[] titles,int selected,Action<int> pick,int size=16,float gap=5){
        const float pad=16;
        if(!tabSpans.TryGetValue(titles,out var spans)){
            spans=new float[titles.Length];
            float sum=0;
            for(int i=0;i<titles.Length;i++)sum+=spans[i]=strong.GetStringSize(titles[i],fontSize:Botanical.LabelStep(size)).X;
            float free=w-gap*(titles.Length-1)-pad*titles.Length;
            for(int i=0;i<spans.Length;i++)spans[i]=pad+spans[i]*free/sum;
            tabSpans[titles]=spans;
        }
        for(int i=0;i<titles.Length;i++){
            int tab=i;
            TabButton(x,y,spans[i],h,titles[i],()=>pick(tab),i==selected,size:size);
            x+=spans[i]+gap;
        }
    }
    // Erledigt oder gerade ohne Wirkung: matt und ohne Schloss. Der Hinweis nennt den Zustand.
    bool doneFace;
    static readonly Action Nothing=()=>{};
    void DoneButton(float x,float y,float w,float h,string title,string note,int size=18,string? control=null){
        doneFace=true;
        FaceButton(FaceRole.Secondary,new(x,y,w,h),title,Nothing,false,false,size,control,note);
        doneFace=false;
    }
    // Bestätigen bucht oder entscheidet, Abbrechen führt ohne Folgen zurück.
    void ConfirmButton(float x,float y,float w,float h,string title,Action handler,bool primary=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        FaceButton(FaceRole.Confirm,new(x,y,w,h),title,handler,false,enabled,size,control,advice);
    void ConfirmButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool primary=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        FaceButton(FaceRole.Confirm,new(x,y,w,h),title,handler,false,blocked==null,size,control,blocked??advice);
    void CancelButton(float x,float y,float w,float h,string title,Action handler,bool primary=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        FaceButton(FaceRole.Cancel,new(x,y,w,h),title,handler,false,enabled,size,control,advice);
    void CancelButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool primary=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        FaceButton(FaceRole.Cancel,new(x,y,w,h),title,handler,false,blocked==null,size,control,blocked??advice);
    // Verweis in der Kopfzeile eines Fensters: flach und ohne Platte, damit Titel, Reiter und
    // die Haupthandlung der Karte allein stehen. Ein Pfeil zeigt die Richtung: zurück zum
    // Fenster, aus dem man kam, oder hinüber in ein anderes. Die Parameter folgen Button
    // und NoticeButton, ein fälliger Verweis bittet wie dort um Aufmerksamkeit.
    string? linkSign;
    static string? LinkSign(string title)=>title.AsSpan().IndexOfAny(PenMarks)>=0?null:
        title.StartsWith("Zum ",StringComparison.Ordinal)||title.StartsWith("Zur ",StringComparison.Ordinal)||title.StartsWith("Zurück",StringComparison.Ordinal)||title=="Tagesbuch"?"arrowleft":"open";
    void LinkButton(float x,float y,float w,float h,string title,Action handler,bool primary=false,bool enabled=true,bool dark=false,int size=17,string? control=null,string? advice=null){
        linkSign=LinkSign(control is {} id&&id.StartsWith("Zum ",StringComparison.Ordinal)?id:title);
        FaceButton(FaceRole.Flat,new(x,y,w,h),title,handler,false,enabled,size,control,advice);
        linkSign=null;
    }
    void NoticeLink(float x,float y,float w,float h,string title,Action handler,bool due=false,bool enabled=true,bool dark=false,int size=17,string? control=null,string? advice=null){
        if(due&&enabled)Attend(control??title);
        LinkButton(x,y,w,h,title,handler,false,enabled,dark,size,control,advice);
    }
    // Nebenaktion, auf die das Spiel gerade hinweist, etwa eine offene Anfrage oder
    // fällige Ware. Sie bleibt leise, damit die Haupthandlung der Karte allein steht.
    void NoticeButton(float x,float y,float w,float h,string title,Action handler,bool due=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null){
        if(due&&enabled)Attend(control??title);
        FaceButton(FaceRole.Secondary,new(x,y,w,h),title,handler,false,enabled,size,control,advice);
    }
    void NoticeButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool due=false,bool dark=false,int size=18,string? control=null,string? advice=null){
        if(due&&blocked==null)Attend(control??title);
        FaceButton(FaceRole.Secondary,new(x,y,w,h),title,handler,false,blocked==null,size,control,blocked??advice);
    }
    // Symbolschaltfläche mit eigenem Zeichen. Der Name erscheint im Hinweis und im Tastaturfokus.
    void SymbolButton(float x,float y,float w,float h,string icon,string id,Action handler,bool selected=false,bool enabled=true,string? advice=null){
        var fg=Face(selected?FaceRole.Option:FaceRole.Symbol,new(x,y,w,h),id,handler,selected,enabled,advice);
        Sign(icon,x+w/2,y+h/2,Math.Min(24,Math.Min(w,h)-10),fg);
    }
    // Auswählbare Zeile einer Liste. Zeichnet nur Fläche und Marke, der Inhalt folgt vom Aufrufer.
    Color RowFace(Rect2 r,string id,Action run,bool selected=false,bool enabled=true,string? tip=null)=>
        Face(FaceRole.Flat,r,id,run,selected,enabled,tip,Botanical.Control);

    // Auswählbare Zeile als ruhige Karte, etwa in Katalogen und Beständen. Die Auswahl
    // zeigt sich wie überall über die hellere Platte und die Messingmarke am linken Rand.
    Color RowCard(Rect2 r,string id,Action run,bool selected=false,bool enabled=true,string? tip=null,int radius=Botanical.Panel){
        Box(r.Position.X,r.Position.Y,r.Size.X,r.Size.Y,Deep,radius);
        return Face(FaceRole.Flat,r,id,run,selected,enabled,tip,radius);
    }

    // Auswählbare Kachel mit eigenem Inhalt, etwa eine Wertung oder eine Schauklasse. Platte und
    // Messingrahmen zeigen die Auswahl. Die Marke unter der Beschriftung entfällt, weil der
    // Aufrufer die Fläche selbst füllt und sie sonst wie ein Unterstrich im Text stünde.
    bool tileFace;
    Color ChoiceCard(Rect2 r,string id,Action run,bool selected=false,bool enabled=true,string? tip=null,int radius=Botanical.Panel){
        tileFace=true;
        var ink=Face(FaceRole.Option,r,id,run,selected,enabled,tip,radius);
        tileFace=false;
        return ink;
    }

    // Tastenkürzel: klein, ruhig und rechtsbündig an der Kante „right“.
    void Keycap(float right,float cy,string binding,Color fg,bool shift=false){
        if(binding==""){Sign("next",right-9,cy,15,new Color(fg,.72f));return;}
        float text=strong.GetStringSize(binding,fontSize:Botanical.KeySize).X;
        float w=Math.Max(22,text+12+(shift?13:0));
        Box(right-w,cy-10,w,20,new Color(Ink,.5f),5);
        Ring(new(right-w,cy-10,w,20),new Color(fg,.4f),5);
        if(shift)Sign("shift",right-w+11,cy,11,new Color(fg,.9f));
        WriteSized(strong,binding,right-w+(shift?17:3),cy,w-(shift?20:6),Botanical.KeySize,new Color(fg,.92f),HorizontalAlignment.Center,true);
    }
    // Zähler an einer Schaltfläche, etwa ungelesene Nachrichten.
    void Badge(float cx,float cy,int count){
        string text=count>99?"99+":count.ToString();
        float w=count>9?27:20;
        Box(cx-w*.5f,cy-10,w,20,Ochre,10);
        Ring(new(cx-w*.5f,cy-10,w,20),new Color(Ink,.55f),10);
        WriteSized(strong,text,cx-w*.5f,cy,w,13,Ink,HorizontalAlignment.Center,true);
    }
    void Toast(Rect2 r,string text,bool failure=false){
        Card(r.Position.X,r.Position.Y,r.Size.X,r.Size.Y,Pine,Botanical.Panel);
        var tint=failure?Fault:Mint;
        bool flat=r.Size.Y<50;
        Sign(failure?"error":"leaf",r.Position.X+28,r.GetCenter().Y,flat?22:26,tint);
        if(failure)Frame(r,Fault,Botanical.Panel,2);
        T(text,r.Position.X+51,r.GetCenter().Y,r.Size.X-67,flat?17:18,failure?Fault:Milk,true);
    }
    // Meldung über einem großen Fenster: im freien Streifen unter dem Fenster, sonst darüber.
    // Ist der Streifen schmal, wird die Meldung flacher. So verdeckt sie keine Schaltfläche
    // am unteren Fensterrand. Erst wenn oben und unten keine 44 Pixel frei sind, liegt sie
    // wie bisher am unteren Rand. Die Lage steht für die Proben in ToastRect.
    internal Rect2 ToastRect{get;private set;}
    internal bool ToastShown{get;private set;}
    internal bool ToastMoved{get;private set;}
    const float ToastHigh=56,ToastFlat=38,ToastGap=6;
    void WindowToast(){
        var r=new Rect2(353,816,894,ToastHigh);
        float top=900,low=0;
        for(int i=firstCard;i<dead.Count;i++){top=Math.Min(top,dead[i].Position.Y);low=Math.Max(low,dead[i].End.Y);}
        if(low+ToastGap>r.Position.Y){
            float roof=-CentreOffset.Y+4,floor=900+CentreOffset.Y-4;
            float below=floor-low-ToastGap,above=top-ToastGap-roof;
            if(below>=ToastHigh)r.Position=new(r.Position.X,Math.Min(Math.Max(816,low+ToastGap+2),floor-ToastHigh));
            else if(above>=ToastHigh)r.Position=new(r.Position.X,top-ToastGap-ToastHigh);
            else if(Math.Max(below,above)>=ToastFlat){
                float room=Math.Max(below,above),h=Math.Min(ToastHigh,room);
                r=new(r.Position.X,below>=above?low+ToastGap:top-ToastGap-h,r.Size.X,h);
            }else r.Position=new(r.Position.X,floor-ToastHigh);
        }
        ToastRect=ScreenRect(r);ToastShown=true;ToastMoved=r.Position.Y!=816||r.Size.Y!=ToastHigh;
        Toast(r,App.Note,App.NoteFailed);
    }

    // Kurzangaben zu einer Aktion als Zeilen: wofür, Kosten, Wirkung, Bedarf, Sperre, Ausweg.
    // Lange Angaben brechen einmal um. Die Trennstelle wird je Text gemerkt.
    readonly Dictionary<(string text,int width,int size),(string first,string? rest)> wraps=[];
    const int BriefHead=92;
    (string first,string? rest) Wrapped(string text,float w,int size){
        var key=(text,(int)w,size);
        if(wraps.TryGetValue(key,out var parts))return parts;
        if(wraps.Count>192)wraps.Clear();
        parts=(text,null);
        if(Body.GetStringSize(text,fontSize:size).X>w)
            for(int i=text.Length-1;i>0;i--){
                if(text[i]!=' '||Body.GetStringSize(text[..i],fontSize:size).X>w)continue;
                parts=(text[..i].TrimEnd(' ','·'),text[(i+1)..].TrimStart(' ','·'));break;
            }
        return wraps[key]=parts;
    }
    int BriefSize(int size)=>Math.Min(size+3,(int)Math.Round(size*StylePrefs.Text*.01f));
    // Prüfhilfe: Passt jede Angabe bei größter Schrift in höchstens zwei Zeilen?
    // Liefert die erste Angabe, die nicht passt, sonst null.
    internal string? BriefOverflow(in ActionBrief b,float w=496,int size=15){
        int real=size+3;float room=w-BriefHead;
        string? Over(string? value){
            if(value==null)return null;
            var (first,rest)=Wrapped(value,room,real);
            return Body.GetStringSize(first,fontSize:real).X>room||rest!=null&&Body.GetStringSize(rest,fontSize:real).X>room?value:null;
        }
        return Over(b.For)??Over(b.Cost)??Over(b.Effect)??Over(b.Needs)??Over(b.Block)??Over(b.Way);
    }
    int BriefRows(in ActionBrief b,float w,int size){
        int real=BriefSize(size),rows=0;
        void Count(string? value){if(value!=null)rows+=Wrapped(value,w-BriefHead,real).rest==null?1:2;}
        Count(b.For);Count(b.Cost);Count(b.Effect);Count(b.Needs);Count(b.Block);Count(b.Way);
        return rows;
    }
    float BriefLines(in ActionBrief b,float x,float y,float w,int size=15,int line=21){
        float top=y;
        int real=BriefSize(size);
        void Row(string icon,string head,string? value,Color tone){
            if(value==null)return;
            Sign(icon,x+8,y,15,tone);
            WriteSized(strong,head,x+22,y,BriefHead-26,13,tone,HorizontalAlignment.Left);
            var ink=tone==Sub?Milk:tone;
            var (first,rest)=Wrapped(value,w-BriefHead,real);
            WriteSized(Body,first,x+BriefHead,y,w-BriefHead,real,ink,HorizontalAlignment.Left);
            if(rest!=null){y+=line;WriteSized(Body,rest,x+BriefHead,y,w-BriefHead,real,ink,HorizontalAlignment.Left);}
            y+=line;
        }
        Row("pin","Gilt für",b.For,Sub);
        Row("cash","Kosten",b.Cost,Sub);
        Row("leaf","Wirkung",b.Effect,Sub);
        Row("check","Braucht",b.Needs,Sub);
        Row("lock","Gesperrt",b.Block,Fault);
        Row("arrow","Ausweg",b.Way,Warning);
        return y-top;
    }
}
