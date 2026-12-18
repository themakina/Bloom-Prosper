using Godot;
using Bloom;
namespace Tal;

// Godot owns focus, drag capture and text editing. A stable key keeps the same
// control alive across HUD repaints. All callbacks edit a draft or send a command.
public partial class Hud
{
    readonly Dictionary<string,Control> fields=[];
    readonly Dictionary<string,Action<int>> changes=[];
    readonly Dictionary<string,Action<string>> edits=[];
    readonly HashSet<string> live=[];
    bool setting;
    Theme fieldTheme=null!;
    internal T Widget<T>(string id) where T:Control=>(T)fields[id];
    internal bool Editing=>GetViewport().GuiGetFocusOwner() is LineEdit l&&l.IsVisibleInTree();
    internal void ProfileField(LineEdit field){
        field.Theme=fieldTheme;field.AddThemeFontSizeOverride("font_size",22);AddChild(field);
    }
    internal bool FieldAt(Vector2 p)=>App.Field.Visible&&App.Field.GetGlobalRect().HasPoint(p)||
        App.Seed.Visible&&App.Seed.GetGlobalRect().HasPoint(p)||fields.Values.Any(f=>f.Visible&&f.GetGlobalRect().HasPoint(p));
    internal void DismissEdit(){GetViewport().GuiReleaseFocus();}

    internal void OnMenuChanged(){if(Examining)CloseSheet();CloseList();watching=0;watchLife=0;ClearSeats();CloseMind();soundOpen=false;detailReturn=null;materialSite=0;checkedRecipe="";planningSeed=false;shopping=false;waterBook=false;ResetJourney();ResetReview();ResetStaff();lakePrompt=false;garden=null;morning=null;settingsCamera=false;askFor=null;compareAt=0;stallSignature=null;purchaseCount=1;stamp=default;ClearCursor();}
    bool themeContrast;
    int ToggleSize=>Math.Min(Botanical.LabelSmall+3,(int)Math.Round(Botanical.LabelSmall*StylePrefs.Text*.01f));
    // Eingabefelder, Auswahllisten, Regler und Umschalter gehören Godot, weil
    // dort Fokus, Ziehen und Texteingabe liegen. Ihr Aussehen kommt aus denselben
    // Gestaltungswerten wie die gezeichneten Schaltflächen: Felder sind dunkle
    // Mulden mit feiner Kontur, Umschalter tragen Platte und Schieber der Rolle
    // „Umschalter“. Bei hohem Kontrast wird das Thema neu aufgebaut.
    void MakeTheme(){
        fieldTheme??=new Theme{DefaultFont=Body,DefaultFontSize=Botanical.BodySize};
        bool hc=themeContrast=StylePrefs.Contrast;
        StyleBoxFlat Well(Color fill,Color line,int weight){
            var box=Style(fill,Botanical.Control);
            box.ContentMarginLeft=8;box.ContentMarginRight=8;box.BorderColor=line;
            box.SetBorderWidthAll(weight);return box;
        }
        // Fokus liegt wie bei den gezeichneten Schaltflächen als heller Ring außen um die Form.
        StyleBoxFlat Halo(){
            var box=Style(Colors.Transparent,Botanical.Control+3);
            box.DrawCenter=false;box.BorderColor=hc?White:Milk;box.SetBorderWidthAll(2);box.SetExpandMarginAll(3);return box;
        }
        var contour=hc?Milk:new Color(Botanical.Edge,.82f);
        foreach(string cls in new[]{"LineEdit","OptionButton","Button"}){
            fieldTheme.SetStylebox("normal",cls,Well(Ink,contour,1));
            fieldTheme.SetStylebox("hover",cls,Well(hc?Ink:Botanical.Hover,hc?White:Botanical.Edge,1));
            fieldTheme.SetStylebox("pressed",cls,Well(Slate,hc?White:Botanical.Edge,1));
            fieldTheme.SetStylebox("focus",cls,Halo());
            foreach(string k in new[]{"font_color","font_hover_color","font_pressed_color","font_focus_color","caret_color"})
                fieldTheme.SetColor(k,cls,hc?White:Milk);
            fieldTheme.SetColor("font_placeholder_color",cls,Sub);
            fieldTheme.SetColor("selection_color",cls,Green);
        }
        // Umschalter: Platte, Kontur und Auswahlrahmen der Rolle, der Schieber als Textur.
        StyleBoxFlat Rocker(FaceMode mode,float heat){
            var (fill,line,weight,_,lip)=Skin(FaceRole.Switch,mode,heat);
            var box=(StyleBoxFlat)Plate(fill,line,Botanical.Control,weight,lip).Duplicate();
            box.ContentMarginLeft=10;box.ContentMarginRight=8;return box;
        }
        const string toggle="CheckButton";
        fieldTheme.SetStylebox("normal",toggle,Rocker(FaceMode.None,0));
        fieldTheme.SetStylebox("hover",toggle,Rocker(FaceMode.Hover,1));
        fieldTheme.SetStylebox("pressed",toggle,Rocker(FaceMode.Selected,0));
        fieldTheme.SetStylebox("hover_pressed",toggle,Rocker(FaceMode.Selected|FaceMode.Hover,1));
        fieldTheme.SetStylebox("disabled",toggle,Rocker(FaceMode.Disabled,0));
        fieldTheme.SetStylebox("focus",toggle,Halo());
        fieldTheme.SetFont("font",toggle,strong);fieldTheme.SetFontSize("font_size",toggle,ToggleSize);
        fieldTheme.SetConstant("h_separation",toggle,8);
        foreach(string k in new[]{"font_color","font_hover_color","font_pressed_color","font_hover_pressed_color","font_focus_color"})
            fieldTheme.SetColor(k,toggle,hc?White:Milk);
        fieldTheme.SetColor("font_disabled_color",toggle,hc?Sub:Botanical.Dim);
        foreach(string k in new[]{"button_checked_color","button_unchecked_color"})fieldTheme.SetColor(k,toggle,Colors.White);
        var on=Slider(Botanical.Brass,Botanical.GoldHigh,Ink,true);
        var off=Slider(new Color(Ink,hc?1:.72f),hc?Milk:new Color(Sub,.6f),hc?Milk:Sub,false);
        var onDim=Slider(new Color(Botanical.Brass,.45f),new Color(Botanical.Dim,.5f),new Color(Ink,.8f),true);
        var offDim=Slider(new Color(Ink,.5f),new Color(Botanical.Dim,.4f),new Color(Botanical.Dim,.7f),false);
        foreach(string side in new[]{"","_mirrored"}){
            fieldTheme.SetIcon("checked"+side,toggle,on);fieldTheme.SetIcon("unchecked"+side,toggle,off);
            fieldTheme.SetIcon("checked_disabled"+side,toggle,onDim);fieldTheme.SetIcon("unchecked_disabled"+side,toggle,offDim);
        }
        fieldTheme.SetStylebox("panel","PopupMenu",Well(Pine,hc?Milk:new Color(Botanical.Edge,.62f),1));
        fieldTheme.SetStylebox("hover","PopupMenu",Well(Botanical.Hover,Colors.Transparent,0));
        fieldTheme.SetColor("font_color","PopupMenu",Milk);fieldTheme.SetColor("font_hover_color","PopupMenu",Mint);
        fieldTheme.SetConstant("v_separation","PopupMenu",12);
        foreach(string kind in new[]{"slider","grabber_area","grabber_area_highlight"}){
            var box=Style(kind=="slider"?Slate:kind=="grabber_area"?Mint:Milk,4);
            box.ContentMarginTop=4;box.ContentMarginBottom=4;fieldTheme.SetStylebox(kind,"HSlider",box);
        }
        foreach(string key in new[]{"grabber","grabber_highlight"}){
            int n=key=="grabber"?22:26;
            using var pic=Image.CreateEmpty(n,n,false,Image.Format.Rgba8);
            for(int y=0;y<n;y++)for(int x=0;x<n;x++){
                float r=new Vector2(x+.5f-n*.5f,y+.5f-n*.5f).Length();
                if(r<n*.5f)pic.SetPixel(x,y,r<n*.5f-3?Ochre:Pine);
            }
            fieldTheme.SetIcon(key,"HSlider",ImageTexture.CreateFromImage(pic));
        }
        // Zahlenfelder: Die Pfeile sind Platten der Rolle „Mengentaste“ mit eigenen Winkeln,
        // wie die gezeichneten Tasten − und +. Am Ende des Bereichs wird der Pfeil matt.
        const string spin="SpinBox";
        StyleBoxFlat Step(FaceMode mode,float heat,bool up){
            var (fill,line,weight,_,_)=Skin(FaceRole.Stepper,mode,heat);
            var box=(StyleBoxFlat)Plate(fill,line,Botanical.Control,weight,false).Duplicate();
            // Außen rund, zur Mitte gerade: Beide Pfeile lesen sich als ein Paar.
            if(up){box.CornerRadiusBottomLeft=2;box.CornerRadiusBottomRight=2;}
            else{box.CornerRadiusTopLeft=2;box.CornerRadiusTopRight=2;}
            return box;
        }
        foreach(bool up in new[]{true,false}){
            string side=up?"up":"down";
            var mark=Chevron(up);
            foreach(var (state,box,mode,heat) in new[]{("","",FaceMode.None,0f),("_hover","_hovered",FaceMode.Hover,1f),
                ("_pressed","_pressed",FaceMode.Hover|FaceMode.Down,1f),("_disabled","_disabled",FaceMode.Disabled,0f)}){
                fieldTheme.SetIcon(side+state,spin,mark);
                fieldTheme.SetStylebox(side+"_background"+box,spin,Step(mode,heat,up));
                fieldTheme.SetColor(side+state+"_icon_modulate",spin,Skin(FaceRole.Stepper,mode,heat).fg);
            }
        }
        fieldTheme.SetConstant("buttons_width",spin,ArrowWidth);
        fieldTheme.SetConstant("field_and_buttons_separation",spin,3);
        fieldTheme.SetConstant("buttons_vertical_separation",spin,2);
    }
    // Winkel der Zahlenfeldpfeile, 10 × 6 mit runden Enden, weiß. Die Farbe
    // des Zustands kommt aus dem Thema. Vierfach abgetastet wie der Schieber.
    internal const int ArrowWidth=22;
    static ImageTexture? upMark,downMark;
    internal static ImageTexture Chevron(bool up){
        if((up?upMark:downMark) is {} done)return done;
        const int fine=4,W=10,H=6;
        const float stroke=1.8f,inset=1.2f;
        using var pic=Image.CreateEmpty(W*fine,H*fine,false,Image.Format.Rgba8);
        var a=new Vector2(inset,up?H-inset:inset);
        var tip=new Vector2(W*.5f,up?inset:H-inset);
        var b=new Vector2(W-inset,a.Y);
        static float Segment(Vector2 p,Vector2 s,Vector2 e){
            var d=e-s;float t=Math.Clamp((p-s).Dot(d)/d.LengthSquared(),0,1);return (p-(s+d*t)).Length();
        }
        for(int y=0;y<H*fine;y++)for(int x=0;x<W*fine;x++){
            var p=new Vector2((x+.5f)/fine,(y+.5f)/fine);
            float distance=Math.Min(Segment(p,a,tip),Segment(p,tip,b))-stroke*.5f;
            pic.SetPixel(x,y,new Color(1,1,1,Math.Clamp(.5f-distance*fine,0,1)));
        }
        pic.GenerateMipmaps();
        var texture=ImageTexture.CreateFromImage(pic);
        texture.SetSizeOverride(new(W,H));
        return up?upMark=texture:downMark=texture;
    }
    // Schieber des Umschalters in derselben Form wie am gezeichneten Schalter:
    // Kapsel 28 × 16, Knopf links für aus und rechts für an. Dreifach
    // abgetastet, damit die Kanten auch bei großer Skalierung ruhig bleiben.
    const int SliderWidth=28,SliderHeight=16;
    static ImageTexture Slider(Color track,Color ring,Color knob,bool on){
        const int fine=3;
        float half=SliderHeight*.5f;
        using var pic=Image.CreateEmpty(SliderWidth*fine,SliderHeight*fine,false,Image.Format.Rgba8);
        static float Cover(float distance)=>Math.Clamp(.5f-distance*fine,0,1);
        static Color Over(Color under,Color top){
            float a=top.A+under.A*(1-top.A);
            if(a<=0)return Colors.Transparent;
            float u=under.A*(1-top.A);
            return new((top.R*top.A+under.R*u)/a,(top.G*top.A+under.G*u)/a,(top.B*top.A+under.B*u)/a,a);
        }
        for(int y=0;y<SliderHeight*fine;y++)for(int x=0;x<SliderWidth*fine;x++){
            float px=(x+.5f)/fine,py=(y+.5f)/fine;
            float capsule=new Vector2(px-Math.Clamp(px,half,SliderWidth-half),py-half).Length()-half;
            float button=new Vector2(px-(on?SliderWidth-half:half),py-half).Length()-5;
            var c=new Color(track,track.A*Cover(capsule));
            c=Over(c,new Color(ring,ring.A*Cover(Math.Abs(capsule+.5f)-.5f)));
            c=Over(c,new Color(knob,knob.A*Cover(button)));
            pic.SetPixel(x,y,c);
        }
        pic.GenerateMipmaps();
        var texture=ImageTexture.CreateFromImage(pic);
        texture.SetSizeOverride(new(SliderWidth,SliderHeight));
        return texture;
    }

    C Field<C>(string id,Rect2 r,string hint,Func<C> init) where C:Control{
        if(!fields.TryGetValue(id,out var field)){
            field=init();field.Theme=fieldTheme;
            field.FocusMode=FocusModeEnum.All;field.MouseFilter=MouseFilterEnum.Stop;
            fields.Add(id,field);AddChild(field);
        }
        live.Add(id);field.Visible=true;
        float scale=side?panelScale:zoom;
        field.Scale=Vector2.One*scale;
        // Erst die Größe, dann die Lage: Seit Godot 4.8 wächst ein Feld mit Rechts-nach-links-Anordnung
        // beim Ändern der Größe nach links. So steht jedes Feld unabhängig davon an seinem Platz.
        field.Size=r.Size;field.Position=ScreenRect(r).Position;
        field.TooltipText=hint;
        return (C)field;
    }
    void Change(string id,int value){
        if(!setting&&live.Contains(id)&&changes.TryGetValue(id,out var action)){
            action(value);QueueRedraw();
        }
    }

    void RangeField(string id,string label,float x,float y,float width,int value,int low,int high,
        Action<int> set,string unit="",int step=1,bool dark=false,string? hint=null)
    {
        string tip=$"{label} · {low} bis {high} {unit}, Schritt {step} {unit}. "+(hint??"Ziehen oder rechts eine Zahl eingeben.");
        int gap=label==""?0:Math.Min(119,(int)width/3);
        if(label!="")T(label,x,y+18,gap-5,16,dark?Milk:Ink);
        bool hasUnit=unit!="";
        float numeric=hasUnit?101:86;
        var number=Field(id+".number",new(x+width-numeric,y,numeric,36),tip,()=>{
            var c=new SpinBox{Rounded=true,Alignment=HorizontalAlignment.Center,UpdateOnTextChanged=false};
            c.ValueChanged+=v=>Change(id,(int)Math.Round(v));return c;
        });
        // Das Zahlenfeld braucht mit seinen Pfeilen mehr als die Vorgabe. Es bleibt
        // trotzdem innerhalb der genannten Breite, der Regler gibt den Platz ab.
        float need=number.GetCombinedMinimumSize().X;
        if(need>numeric){
            numeric=Math.Min(need,width-gap-48);
            number.Position=ScreenRect(new(x+width-numeric,y,numeric,36)).Position;number.Size=new(numeric,36);
        }
        var s=Field(id,new(x+gap,y,width-gap-numeric-12,36),tip,()=>{
            var c=new HSlider{Scrollable=false};
            c.ValueChanged+=v=>Change(id,(int)Math.Round(v));return c;
        });
        changes[id]=set;
        setting=true;
        foreach(var c in new Godot.Range[]{s,number}){
            c.MinValue=low;c.MaxValue=high;c.Step=step;
            if((int)c.Value!=value)c.SetValueNoSignal(Math.Clamp(value,low,high));
        }
        // Godot 4.8 replaces Suffix with Format. "%s" keeps the number as the field
        // shows it and appends the unit after a space like Suffix did; a percent sign
        // in the unit is doubled for the format string. Units are not translated.
        number.FormatAutoTranslateMode=Node.AutoTranslateModeEnum.Disabled;
        number.Format=hasUnit?"%s "+unit.Replace("%","%%"):"";setting=false;
    }

    void Choice(string id,float x,float y,float w,string[] options,int current,Action<int> set,string tip){
        var c=Field(id,new(x,y,w,37),tip,()=>{
            var control=new OptionButton{FitToLongestItem=false,ClipText=true};
            control.ItemSelected+=v=>Change(id,(int)v);return control;
        });
        changes[id]=set;
        if(c.ItemCount!=options.Length||options.Where((s,i)=>s!=c.GetItemText(i)).Any()){
            c.Clear();foreach(var name in options)c.AddItem(name);
        }
        if(c.Selected!=current)c.Select(current);
    }

    void Toggle(string id,float x,float y,float w,string label,bool value,Action<bool> set,string tip){
        var c=Field(id,new(x,y,w,36),tip,()=>{
            // Schieber links, Beschriftung direkt daneben, wie am gezeichneten Umschalter.
            // Die Leserichtung des Textes bleibt unverändert.
            var control=new CheckButton{LayoutDirection=LayoutDirectionEnum.Rtl,TextDirection=TextDirection.Ltr,
                Alignment=HorizontalAlignment.Right,ClipText=true};
            control.Toggled+=v=>Change(id,v?1:0);return control;
        });
        c.Text=label;c.SetPressedNoSignal(value);changes[id]=i=>set(i!=0);
    }
    void SearchField(string id,float x,float y,float width,string query,Action<string> set,string hint){
        var s=Field(id,new(x,y,width,39),hint,()=>{
            var control=new LineEdit{ClearButtonEnabled=true,MaxLength=64};
            control.TextChanged+=txt=>{if(live.Contains(id)){edits[id](txt);QueueRedraw();}};
            return control;
        });
        if(s.Text!=query)s.Text=query;
        s.PlaceholderText=hint;edits[id]=set;
    }

    // Sliders and buttons use integral ticks. The text editor retains incomplete
    // input, so a half-entered number can never silently confirm an older draft.
    readonly HashSet<string> invalidMeasures=[];
    internal bool InvalidAmount(string id)=>invalidMeasures.Contains(id);
    bool MeasureField(string id,float x,float y,float width,decimal value,decimal low,
        decimal high,Unit unit,Action<decimal> set,string tip,decimal? precision=null){
        decimal step=precision??Measures.Step(unit);
        // Keep the familiar tenth-litre buttons. Sliders and typed
        // doses can resolve the smaller fraction without rounding.
        decimal button=unit==Unit.Litre?Math.Max(.1m,step):step;
        decimal Increment()=>Input.IsKeyPressed(Key.Ctrl)?step:Input.IsKeyPressed(Key.Shift)?10*button:button;
        string key=id+".number";
        string info=tip+"  "+Measures.Show(low,unit)+" – "+Measures.Show(high,unit)+". Komma oder Punkt möglich. Strg für feine, Umschalt für große Schritte.";
        var editor=Field(key,new(x+width-159,y,93,36),info,()=>{
            var c=new LineEdit{MaxLength=18,Alignment=HorizontalAlignment.Center,SelectAllOnFocus=true};
            c.TextChanged+=txt=>{if(!setting&&live.Contains(key)){edits[key](txt);QueueRedraw();}};
            c.TextSubmitted+=_=>{if(!InvalidAmount(id))DismissEdit();};
            return c;
        });
        edits[key]=text=>{
            if(Measures.TryRead(text,unit,out var next)&&Measures.Fits(next,unit,low,high)&&next%step==0){
                invalidMeasures.Remove(id);set(next);
            }else invalidMeasures.Add(id);
        };
        void Choose(decimal next){
            invalidMeasures.Remove(id);
            next=Math.Clamp(next,low,high);
            editor.Text=Measures.Entry(next,unit);set(next);
        }
        var slider=Field(id,new(x,y,width-211,36),info,()=>{
            var s=new HSlider{Scrollable=false};
            s.ValueChanged+=v=>Change(id,(int)Math.Round(v));return s;
        });
        changes[id]=ticks=>Choose(ticks*step);
        setting=true;
        slider.MinValue=(double)(low/step);slider.MaxValue=(double)(high/step);slider.Step=1;
        slider.SetValueNoSignal((double)(value/step));
        if(!editor.HasFocus()&&!InvalidAmount(id))editor.Text=Measures.Entry(value,unit);
        setting=false;
        Button(x+width-202,y,36,36,"−",()=>Choose(value-Increment()),
            blocked:(value>low||InvalidAmount(id))?null:"Untergrenze erreicht · "+Measures.Show(low,unit),control:id+".minus",advice:info);
        Button(x+width-59,y,36,36,"+",()=>Choose(value+Increment()),
            blocked:(value<high||InvalidAmount(id))?null:"Obergrenze erreicht · "+Measures.Show(high,unit),control:id+".plus",advice:info);
        T(Measures.Symbol(unit),x+width-20,y+18,20,17,Ink,true);
        return !InvalidAmount(id);
    }

    void HideUnused(){
        invalidMeasures.RemoveWhere(id=>!live.Contains(id));
        foreach(var (id,control) in fields)if(control.Visible&&!live.Contains(id)){
            if(control is LineEdit l&&l.HasFocus()||control is SpinBox b&&b.GetLineEdit().HasFocus())DismissEdit();
            control.Visible=false;
        }
    }
    void Meter(float x,float y,float width,double amount,Color fill,bool dark=false){
        float w=width*(float)Math.Clamp(amount,0,1);
        Box(x,y,width,7,dark?Slate:Line,3);if(w>1)Box(x,y,w,7,fill,3);
    }
}
