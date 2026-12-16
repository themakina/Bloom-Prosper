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
    void MakeTheme(){
        fieldTheme=new Theme{DefaultFont=Body,DefaultFontSize=Botanical.BodySize};
        StyleBoxFlat Surface(Color c,int r,int edge=0){
            var box=Style(c,r);
            box.ContentMarginLeft=8;box.ContentMarginRight=8;box.BorderColor=Mint;
            box.SetBorderWidthAll(edge);return box;
        }
        foreach(string cls in new[]{"LineEdit","OptionButton","CheckButton","Button"}){
            fieldTheme.SetStylebox("normal",cls,Surface(Ink,9,1));
            fieldTheme.SetStylebox("hover",cls,Surface(Botanical.Hover,9,1));
            fieldTheme.SetStylebox("pressed",cls,Surface(Slate,9,1));
            fieldTheme.SetStylebox("focus",cls,Surface(Colors.Transparent,9,2));
            foreach(string k in new[]{"font_color","font_hover_color","font_pressed_color","font_focus_color","caret_color"})
                fieldTheme.SetColor(k,cls,Milk);
            fieldTheme.SetColor("font_placeholder_color",cls,Sub);
            fieldTheme.SetColor("selection_color",cls,Green);
        }
        fieldTheme.SetStylebox("panel","PopupMenu",Surface(Pine,12,1));
        fieldTheme.SetStylebox("hover","PopupMenu",Surface(Botanical.Hover,8));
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
        field.Position=ScreenRect(r).Position;field.Size=r.Size;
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
        int numeric=hasUnit?101:86;
        var s=Field(id,new(x+gap,y,width-gap-numeric-12,36),tip,()=>{
            var c=new HSlider{Scrollable=false};
            c.ValueChanged+=v=>Change(id,(int)Math.Round(v));return c;
        });
        var number=Field(id+".number",new(x+width-numeric,y,numeric,36),tip,()=>{
            var c=new SpinBox{Rounded=true,Alignment=HorizontalAlignment.Center,UpdateOnTextChanged=false};
            c.ValueChanged+=v=>Change(id,(int)Math.Round(v));return c;
        });
        changes[id]=set;
        setting=true;
        foreach(var c in new Godot.Range[]{s,number}){
            c.MinValue=low;c.MaxValue=high;c.Step=step;
            if((int)c.Value!=value)c.SetValueNoSignal(Math.Clamp(value,low,high));
        }
        number.Suffix=unit;setting=false;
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
            var control=new CheckButton();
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
