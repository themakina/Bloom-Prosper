using Godot;
using Bloom;
using P=Bloom.Point;
using Path=System.IO.Path;

public partial class Garden
{
    static readonly Color Ink=new("493622"), Leaf=new("21533c"),Shade=new("12392d"),Milk=new("fff6df"),
        Line=new("dcb879"),Bright=new("fffaf0"),Sand=new("f6e5c4"),Amber=new("f6bd51"),Grass=new("36764e"),
        Green=new("e3edd2"),Muted=new("79664c"),Brick=new("9f422c"),White=Colors.White;
    readonly Dictionary<(Color,Color,int,int),StyleBoxFlat> frames=[];
    void Box(float x,float y,float w,float h,Color bg,int rounded=14,Color? border=null,int shadow=0){
        var key=(bg,border??Colors.Transparent,rounded,shadow);
        if(!frames.TryGetValue(key,out var s)){
            s=new StyleBoxFlat{BgColor=bg,BorderColor=key.Item2,ShadowSize=shadow,ShadowColor=new Color("3419065c"),ShadowOffset=new(0,shadow*.5f)};
            s.SetCornerRadiusAll(rounded);s.SetBorderWidthAll(border.HasValue?2:0);frames[key]=s;
        }
        DrawStyleBox(s,new(x,y,w,h));
    }
    void Text(float x,float y,float width,string text,int size=20,Color? color=null,bool center=false,bool heading=false){
        var font=heading?title:body;
        while(size>12&&font.GetStringSize(text,HorizontalAlignment.Left,-1,size).X>width)size--;
        DrawString(font,new(x,y),text,center?HorizontalAlignment.Center:HorizontalAlignment.Left,width,size,color??Ink);
    }
    void Pic(string key,float x,float y,float w,float h,bool flip=false,Color? tint=null){
        if(!art.TryGetValue(key,out var tex))return;
        DrawTextureRect(tex,new Rect2(x-w/2,y-h,flip?-w:w,h),false,tint);
    }
    void Tap(float x,float y,float w,float h,string label,Action action,string icon="",bool active=false,int size=20,string? tag=null){
        var rect=new Rect2(x,y,w,h);bool over=rect.HasPoint(mouse);
        buttons.Add((rect,tag??label,action));
        Box(x,y,w,h,active?over?Grass:Leaf:over?new Color("ffe6af"):Milk,Math.Min(14,(int)(h*.31f)),active?new Color("69975f"):Line,3);
        float offset=0;
        if(icon!=""){
            float s=Math.Min(h-9,42);offset=s+4;
            Pic(icon,x+10+s*.5f,y+h*.5f+s*.5f,s,s);
        }
        Text(x+6+offset,y+h*.5f+size*.34f,w-offset-12,label,size,active?Milk:Ink,true,active);
    }
    void Shadow(float x,float y,float w,float h){
        DrawSetTransform(Screen(new(x,y)),0,new(w*zoom,h*zoom));
        DrawCircle(Vector2.Zero,.5f,new Color("331b0b51"));WorldTransform();
    }
    void WorldTransform()=>DrawSetTransform(pan,0,Vector2.One*zoom);
    void Ground(Tile t){
        if(!t.Bed&&t.Kind!="stone")return;
        var a=t.Diag?new Vector2(55.154f,41.012f):new Vector2(78,0);
        var b=t.Diag?new Vector2(-55.154f,41.012f):new Vector2(0,58);
        DrawSetTransformMatrix(new Transform2D(a*zoom,b*zoom,Screen(t.Pos)));
        DrawTextureRect(art[t.Bed?"earth":"stone"],new(-.56f,-.56f,1.12f,1.12f),false);
        if(t.Bed&&game.Wet(t))DrawRect(new(-.5f,-.5f,1,1),new Color("31173462"));
        WorldTransform();
    }
    void Sprite(Tile t){
        float x=(float)t.X,y=(float)t.Y;
        if(!t.Bed){
            if(t.Kind=="stone")return;
            var def=Book.Decor[t.Kind];
            Shadow(x+3,y+10,def.W*.75f,19);
            Pic(t.Kind,x,y+15,def.W,def.H,t.Diag);return;
        }
        if(t.Feed)for(int i=0;i<5;i++)DrawCircle(new(x-24+3*MathF.Cos(i*3),y+9-i*3),2,Amber);
        if(t.Crop=="")return;
        var g=Book.Goods[t.Crop];
        float ratio=(float)t.Age/g.Days;
        float size=t.Ready?73:t.Age==0?36:53+23*ratio;
        size*=.95f+t.Id*37%11*.01f;
        float wobble=MathF.Sin(clock*2+t.Id)*1.6f;
        bool dry=!t.Ready&&!game.Wet(t);
        string key=t.Ready?t.Crop:t.Age==0?"sprout":t.Crop+"_"+t.Age;
        var tint=S.Options.Nutrients&&t.Soil.Deficit?new Color("ffce88"):dry?new Color("f2ddae"):White;
        Shadow(x+2,y+7,size*.64f,size*.26f);
        Pic(key,x+wobble,y+16,size,size*(t.Ready&&t.Crop=="sunflower"?1.27f:.97f)*(dry?.89f:1),false,tint);
        if(t.Weed)Pic("weed",x+22,y+21,39,40);
        if(t.Ready){
            float pulse=MathF.Max(0,MathF.Sin(clock*2.7f+t.Id*2.88f));
            var v=new Vector2(x+20,y-40+wobble);
            if(pulse>.16f){
                Vector2[] star=new Vector2[8];
                for(int i=0;i<8;i++){
                    float a=i*MathF.PI/4;
                    star[i]=v+new Vector2(6.6f*MathF.Cos(a),10.3f*MathF.Sin(a))*pulse*(i%2==0?1:.32f);
                }
                DrawColoredPolygon(star,new Color("fff7a4"));
                DrawCircle(v,2.1f*pulse,White);
            }
        }else if(dry){
            Vector2 v=new(x+21,y-30+wobble);
            DrawCircle(v,8,Milk);
            DrawCircle(v,6,new Color("278ac7"));
            DrawColoredPolygon([v+new Vector2(-5,-3),v+new Vector2(0,-11),v+new Vector2(5,-3)],new Color("278ac7"));
            DrawCircle(v+new Vector2(-2,1),1.7f,White);
        }
    }
    void Farmer(){
        var p=S.Player;
        float x=(float)p.X,y=(float)p.Y;
        int i=tasks.Acting?3:tasks.Walking?(((int)(tasks.Stride/15)%4) switch{0=>1,2=>2,_=>0}):0;
        Shadow(x+4,y,57,18);
        Pic("f"+(p.Face*4+i),x,y+6-(i==0?MathF.Sin(clock*2):3),139,139,p.Left);
    }
    void Patch(P p,bool diag,bool ok){
        var a=V(GardenMap.Offset(new(.48,0),diag));var b=V(GardenMap.Offset(new(0,.48),diag));var v=V(p);
        Vector2[] poly=[v-a-b,v+a-b,v+a+b,v-a+b];
        DrawColoredPolygon(poly,new Color(ok?"cafa956c":"ff584088"));
        DrawPolyline([..poly,poly[0]],ok?Milk:new Color("ffc5aa"),2,true);
    }
    void DrawFarm(){
        WorldTransform();
        DrawTextureRect(art["hof"],new(0,0,1600,1000),false);
        var plants=S.Tiles.OrderBy(t=>t.Y).ToList();
        foreach(var t in plants)Ground(t);
        Pic("cat",566,362,72,48);
        bool farmer=false,coop=false;
        foreach(var t in plants){
            if(!coop&&t.Y>680){Pic("coop",1240,692,155,168);coop=true;}
            if(!farmer&&t.Y>S.Player.Y){Farmer();farmer=true;}
            Sprite(t);
        }
        if(!coop)Pic("coop",1240,692,155,168);
        if(!farmer)Farmer();
        float wave=MathF.Sin(clock*.49f),wave2=MathF.Sin(clock*.43f+1.6f);
        Pic(MathF.Sin(clock*1.5f)>.67?"peck":"hen",995+wave*57,653+MathF.Sin(clock*.87f)*19,62,62,MathF.Cos(clock*.49f)<0);
        Pic("brown",1071+wave2*39,703+MathF.Cos(clock*.55f)*15,59,63,MathF.Cos(clock*.43f+1.6f)>0);
        Pic("chick",949+wave*56,684+MathF.Sin(clock*.87f)*18,34,32);
        if(S.Options.Motion){
            for(int i=0;i<10;i++){
                float x=1483+MathF.Sin(i*81)*50,y=365+i*14+MathF.Sin(clock*2+i)*6;
                float alpha=.22f+.2f*MathF.Sin(clock*2+i);
                DrawArc(new(x,y),6+i%3,1,2.1f,9,new Color(1,1,.9f,alpha),1.65f,true);
            }
            if(S.Weather=="sun"&&S.Season<3)for(int i=0;i<4;i++){
                float p=clock*.51f+i*13;
                float x=240+i*342+78*MathF.Cos(p),y=421+i%3*105+23*MathF.Sin(p*2.6f);
                float flap=1.5f+4*MathF.Abs(MathF.Sin(clock*9+i));
                foreach(int dir in new[]{-1,1})DrawCircle(new(x+dir*flap,y-2),flap,new Color(i%2==0?"ffe284":"bfdafd"));
                DrawLine(new(x,y-4),new(x+1,y+4),Ink,1.8f);
            }
        }
        if(S.Season>0)DrawRect(new(0,0,1600,1000),new Color(S.Season==3?"b8ddff33":S.Season==2?"f592221c":"fff8880d"));
        if(S.Weather is "mist" or "rain" or "snow" or "cloud")
            DrawRect(new(0,0,1600,1000),new Color(S.Weather=="rain"?"42557346":"dbecff21"));
        if(S.Weather is "rain" or "snow"){
            bool rain=S.Weather=="rain";
            for(int i=0;i<230;i++){
                Vector2 v=new((i*179+clock*50)%1600,(i*133+clock*(rain?500:60))%1020);
                if(rain)DrawLine(v,v+new Vector2(3,14),new Color("dceffd85"),1.4f,true);
                else DrawCircle(v,2,new Color("ffffffcc"));
            }
        }
        float night=Math.Clamp((float)(S.Minutes-1040)/210,0,1);
        if(night>0){
            DrawRect(new(0,0,1600,1000),new Color(.05f,.08f,.23f,.55f*night));
            foreach(var l in plants.Where(t=>t.Kind=="lamp"))for(int i=8;i>0;i--)
                DrawCircle(V(l.Pos)+new Vector2(0,-55),i*9,new Color(1,.75f,.24f,night*.06f));
        }
        if(!photo){
            if(tool=="soil")foreach(var t in plants.Where(t=>t.Bed)){
                int val=map=="Wasser"?game.Moisture(t):Math.Min(t.Soil.N,Math.Min(t.Soil.P,t.Soil.K));
                bool danger=map=="Wasser"?t.Crop!=""&&!game.Wet(t)&&!t.Ready:val<20;
                float x=(float)t.X,y=(float)t.Y;
                Box(x-26,y-19,52,36,map=="Plan"?Leaf:danger?Brick:map=="Wasser"?new Color("1f7193"):Grass,12,Milk);
                if(map=="Plan"&&t.Plan!="")Pic(t.Plan,x,y+15,33,33);
                else Text(x-24,y+6,48,map=="Plan"?"–":val+"%",17,White,true);
            }
            foreach(var j in tasks.Jobs)DrawCircle(V(j.Point),6,new Color("ffea92"));
            if(tool=="move"){
                if(drag!=null)DrawRect(new Rect2(V(drag.Value),V(World(mouse))-V(drag.Value)).Abs(),Milk,false,3);
                if(selected.Length>0){
                    var shift=Delta(keyTarget??World(mouse));
                    bool ok=game.Move(selected,shift,true).Ok;
                    foreach(int id in selected){var t=S.Find(id)!;Patch(t.Pos,t.Diag,true);Patch(t.Pos+shift,t.Diag,ok);}
                }
            }else if(tool is "hoe" or "build"&&page==""){
                if(drag==null){
                    var p=free?World(mouse):GardenMap.Snap(World(mouse),diagonal);
                    var t=AsTile(new(tool,p,0,decor,diagonal));Patch(p,diagonal,game.CanPlace(t));
                }else foreach(var plan in BuildPlan())Patch(plan.job.Point,diagonal,plan.valid);
            }else foreach(var j in previews)Patch(j.Point,S.Find(j.Id)?.Diag??false,true);
        }
        DrawSetTransform(Vector2.Zero);
    }
    void Hud(){
        if(photo){Tap(1200,24,235,52,"Foto speichern",Capture);Tap(1447,24,124,52,"Zurück",()=>photo=false);return;}
        Box(25,24,275,85,Milk,24,Line,7);
        Pic("face",70,103,84,84);
        Text(118,59,165,S.Name,25,Leaf,false,true);
        Pic("coin",135,95,34,34);Text(160,88,120,S.Money.ToString("N0",System.Globalization.CultureInfo.GetCultureInfo("de-DE")),22,Ink,false,true);
        buttons.Add((new Rect2(25,24,275,85),"Profil",Rename));
        Box(548,24,504,82,Milk,23,Line,7);
        Pic("spring",593,94,66,61);
        Text(633,58,150,$"Tag {S.Day}",25,Leaf,false,true);Text(633,83,166,S.Stamp,16,Muted);
        DrawLine(new(795,40),new(795,90),Line,1.5f);
        Text(814,58,104,$"{(int)S.Minutes/60:00}:{(int)S.Minutes%60:00}",23,Leaf,false,true);
        Text(814,84,104,Book.Weather[S.Weather],17,Muted);
        Tap(922,42,49,46,pause?"Los":"II",TogglePause,"",pause,18);
        Tap(982,42,54,46,S.Options.Pace+"×",Speed,"",false,19);
        Tap(1284,29,220,65,"Tag beenden",()=>Open("end"),"sun",true,23);
        Tap(1515,29,60,65,"F2",()=>Open("save"),"",false,20);
        string[] labels=["Markt","Vorrat","Hofbuch","Aufträge","Talbote"];
        string[] destinations=["market","stock","book","quests","news"];
        string[] icons=["shop","bag","book","tasks","sign"];
        for(int i=0;i<5;i++){
            int n=i;float y=242+96*i;
            bool over=new Rect2(25,y,87,86).HasPoint(mouse);
            Box(25,y,87,86,over?new Color("ffdfa3"):Milk,19,Line,5);
            Pic(icons[i],68,y+59,55,54);Text(29,y+76,79,labels[i],16,Ink,true,true);
            buttons.Add((new(25,y,87,86),labels[i],()=>Open(destinations[n])));
        }
        if(S.World.Open!=null)DrawCircle(new(103,635),10,Amber);
        Box(375,872,850,113,new Color("57361e"),24,new Color("c48e4a"),8);
        for(int i=0;i<8;i++){
            int n=i;float x=386+i*104;
            bool on=tool==keys[i],over=new Rect2(x,882,98,93).HasPoint(mouse);
            Box(x,882,98,93,on?Leaf:over?new Color("ffe3a7"):Milk,16,on?Amber:Line);
            Pic(keys[i],x+50,950,65,65);
            Text(x+4,968,90,tools[i],17,on?Milk:Ink,true,true);
            Text(x+9,904,18,(i+1).ToString(),14,on?Milk:Muted);
            buttons.Add((new(x,882,98,93),tools[i],()=>Choose(keys[n])));
        }
        void Bar(string[] text,Action<int> act,Func<int,bool> on){
            float w=Math.Min(190,1000f/text.Length),x=800-w*text.Length/2;
            for(int i=0;i<text.Length;i++){int n=i;Tap(x+i*w+3,810,w-6,50,text[i],()=>act(n),"",on(i),18);}
        }
        if(tool is "hoe" or "build"){
            Bar([diagonal?"Diagonal · R":"Gerade · R",free?"Frei · G":"Raster · G",area?"Fläche · F":"Reihe · F","Versetzen · V","Rückgängig"],
                i=>{if(i==0)diagonal=!diagonal;if(i==1)free=!free;if(i==2)area=!area;if(i==3)Choose("move");if(i==4)Undo();},
                i=>i switch{0=>diagonal,1=>free,2=>area,_=>false});
            if(drag!=null){var plan=BuildPlan().Where(m=>m.valid).ToList();Hint($"{plan.Count} Plätze  ·  {plan.Sum(h=>h.cost)} Münzen",745);}
            else if(tool=="build")Hint(Book.Decor[decor].Name+"  ·  "+Book.Decor[decor].Cost+" Münzen",745);
        }else if(tool=="soil")Bar(["Wasser","Nährstoffe","Plan","Zurück"],i=>{if(i==3)Choose("hand");else map=new[]{"Wasser","Nährstoffe","Plan"}[i];},i=>i==Array.IndexOf(new[]{"Wasser","Nährstoffe","Plan"},map));
        else if(tool=="move"){
            Bar([free?"Frei · G":"Raster · G","Rückgängig","Zurück"],i=>{if(i==0)free=!free;else if(i==1)Undo();else Choose("hand");},i=>false);
            Hint(selected.Length>0?$"{selected.Length} gewählt  ·  Ziel anklicken":"Objekt anklicken oder Auswahlrahmen ziehen",745);
        }else if(tool=="seed")Tap(674,808,252,52,Book.Goods[seed].Name+"  ·  "+S.Seeds[seed],()=>Open("seeds"),seed,true);
        else if(tasks.Jobs.Count>0)Tap(660,809,280,50,$"Arbeitsfolge  ·  {tasks.Jobs.Count}",()=>Open("queue"),"tasks",true);
        Tap(26,914,60,57,"?",()=>Open("help"),"",false,28);Tap(95,914,141,57,"Optionen",()=>Open("options"),"",false,18);
        Tap(1327,914,132,57,"Boden",()=>Choose("soil"),"sprout",tool=="soil",18);
        Tap(1470,914,48,57,"−",()=>Zoom(.85f,new(800,500)),"",false,26);
        Tap(1526,914,48,57,"+",()=>Zoom(1.16f,new(800,500)),"",false,26);
        if(tool=="hand"&&Hit(World(mouse)) is {Bed:true,Crop:not ""} hovered&&tasks.Jobs.Count==0&&mouse.Y>230&&mouse.Y<825){
            string info=Book.Goods[hovered.Crop].Name+"  ·  "+(hovered.Ready?"Ernten":!game.Wet(hovered)?"Gießen":"Versorgt")+"  ·  Umschalt + Klick für Details";
            Hint(info,805);
        }
        if(pause)Hint("Pausiert   ·   Leertaste zum Fortsetzen",132);
        if(showStats){
            Box(1190,142,380,164,Shade,17,Milk);
            Text(1212,179,340,$"{Engine.GetFramesPerSecond()} FPS   ·   {System.GC.GetTotalMemory(false)/1048576d:F1} MiB verwaltet",18,Milk);
            Text(1212,210,340,$"{S.Tiles.Count} Objekte   ·   {tasks.Jobs.Count} Arbeiten",18,Milk);
            Text(1212,242,340,$"Markt {S.Rng}   ·   Tal {S.World.Seed}",17,Milk);
            Text(1212,274,340,$"Entscheidungen {S.World.Draws}   ·   J für Details",17,Milk);
        }
    }
    void Hint(string text,float y){
        float w=Math.Clamp(body.GetStringSize(text,HorizontalAlignment.Left,-1,20).X+56,250,890);
        Box(800-w/2,y,w,48,Shade,21,new Color("e6c58e"),4);
        Text(820-w/2,y+31,w-40,text,20,Milk,true);
    }
    async void Capture(){
        photo=true;
        hideAll=true;
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        var err=GetViewport().GetTexture().GetImage().SavePng(Path.Combine(profiles.Root,$"Sonnenhof-{DateTime.Now:yyyyMMdd-HHmmss}.png"));
        hideAll=false;Toast(err==Error.Ok?"PNG im Spielstandordner gespeichert.":"Foto konnte nicht gespeichert werden.");
    }
    bool hideAll;
    public override void _Draw(){
        buttons.Clear();DrawFarm();
        if(hideAll)return;
        if(page=="")Hud();
        else DrawMenu();
        if(toast>0)Hint(notice,page==""?pause?195:128:907);
    }
}
