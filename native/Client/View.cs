using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
using P=Bloom.Point;  // ↳ Verwendet P als Kürzel für Bloom.Point
using Path=System.IO.Path;  // ↳ Verwendet Path als Kürzel für System.IO.Path

public partial class Garden  // ↳ Definiert die Klasse Garden
{  // ↳ Beginn von Garden
    static readonly Color Ink=new("493622"), Leaf=new("21533c"),Shade=new("12392d"),Milk=new("fff6df"),  // ↳ Legt Ink, Leaf, Shade, Milk, Line, Bright, Sand, Amber, Grass, Green, Muted, Brick, White vom Typ Color an
        Line=new("dcb879"),Bright=new("fffaf0"),Sand=new("f6e5c4"),Amber=new("f6bd51"),Grass=new("36764e"),  // ↳ Ergänzt das Feld Ink
        Green=new("e3edd2"),Muted=new("79664c"),Brick=new("9f422c"),White=Colors.White;  // ↳ Ergänzt das Feld Ink
    readonly Dictionary<(Color,Color,int,int),StyleBoxFlat> frames=[];  // ↳ Initialisiert frames mit []
    void Box(float x,float y,float w,float h,Color bg,int rounded=14,Color? border=null,int shadow=0){  // ↳ Definiert die Aktion Box
        var key=(bg,border??Colors.Transparent,rounded,shadow);  // ↳ Initialisiert key mit (bg,border??Colors.Transparent,rounded…
        if(!frames.TryGetValue(key,out var s)){  // ↳ Führt den Zweig aus, wenn !frames.TryGetValue(key,out var s)
            s=new StyleBoxFlat{BgColor=bg,BorderColor=key.Item2,ShadowSize=shadow,ShadowColor=new Color("3419065c"),ShadowOffset=new(0,shadow*.5f)};  // ↳ Setzt s auf ein neues Objekt vom Typ StyleBoxFlat
            s.SetCornerRadiusAll(rounded);s.SetBorderWidthAll(border.HasValue?2:0);frames[key]=s;  // ↳ Ruft s.SetCornerRadiusAll mit rounded auf
        }  // ↳ Ende von Bedingung !frames.TryGetValue(key,out var…
        DrawStyleBox(s,new(x,y,w,h));  // ↳ Ruft DrawStyleBox auf
    }  // ↳ Ende von Box
    void Text(float x,float y,float width,string text,int size=20,Color? color=null,bool center=false,bool heading=false){  // ↳ Definiert die Aktion Text
        var font=heading?title:body;  // ↳ Initialisiert font mit je nach heading entweder title oder body
        while(size>12&&font.GetStringSize(text,HorizontalAlignment.Left,-1,size).X>width)size--;  // ↳ Wiederholt den Block, solange size>12&&font.GetStringSize(text…
        DrawString(font,new(x,y),text,center?HorizontalAlignment.Center:HorizontalAlignment.Left,width,size,color??Ink);  // ↳ Ruft DrawString auf
    }  // ↳ Ende von Text
    void Pic(string key,float x,float y,float w,float h,bool flip=false,Color? tint=null){  // ↳ Definiert die Aktion Pic
        if(!art.TryGetValue(key,out var tex))return;  // ↳ Beendet den Aufruf, falls !art.TryGetValue(key,out var tex)
        DrawTextureRect(tex,new Rect2(x-w/2,y-h,flip?-w:w,h),false,tint);  // ↳ Ruft DrawTextureRect auf
    }  // ↳ Ende von Pic
    void Tap(float x,float y,float w,float h,string label,Action action,string icon="",bool active=false,int size=20,string? tag=null){  // ↳ Definiert die Aktion Tap
        var rect=new Rect2(x,y,w,h);bool over=rect.HasPoint(mouse);  // ↳ Initialisiert rect mit ein neues Objekt vom Typ Rect2
        buttons.Add((rect,tag??label,action));  // ↳ Ergänzt (rect,tag??label,action) in buttons
        Box(x,y,w,h,active?over?Grass:Leaf:over?new Color("ffe6af"):Milk,Math.Min(14,(int)(h*.31f)),active?new Color("69975f"):Line,3);  // ↳ Ruft Box auf
        float offset=0;  // ↳ Initialisiert offset mit 0
        if(icon!=""){  // ↳ Führt den Zweig aus, wenn icon!=""
            float s=Math.Min(h-9,42);offset=s+4;  // ↳ Initialisiert s mit den kleineren Wert aus (h-9,42)
            Pic(icon,x+10+s*.5f,y+h*.5f+s*.5f,s,s);  // ↳ Ruft Pic auf
        }  // ↳ Ende von Bedingung icon!=""
        Text(x+6+offset,y+h*.5f+size*.34f,w-offset-12,label,size,active?Milk:Ink,true,active);  // ↳ Ruft Text auf
    }  // ↳ Ende von Tap
    void Shadow(float x,float y,float w,float h){  // ↳ Definiert die Aktion Shadow
        DrawSetTransform(Screen(new(x,y)),0,new(w*zoom,h*zoom));  // ↳ Ruft DrawSetTransform auf
        DrawCircle(Vector2.Zero,.5f,new Color("331b0b51"));WorldTransform();  // ↳ Ruft DrawCircle auf
    }  // ↳ Ende von Shadow
    void WorldTransform()=>DrawSetTransform(pan,0,Vector2.One*zoom);  // ↳ WorldTransform liefert DrawSetTransform(pan,0,Vector2.One*zoom)
    void Ground(Tile t){  // ↳ Definiert die Aktion Ground
        if(!t.Bed&&t.Kind!="stone")return;  // ↳ Beendet den Aufruf, falls !t.Bed&&t.Kind!="stone"
        var a=t.Diag?new Vector2(55.154f,41.012f):new Vector2(78,0);  // ↳ Initialisiert a mit je nach t.Diag entweder new Vector2(55… oder new Vector2(78,0)
        var b=t.Diag?new Vector2(-55.154f,41.012f):new Vector2(0,58);  // ↳ Initialisiert b mit je nach t.Diag entweder new Vector2(-55… oder new Vector2(0,58)
        DrawSetTransformMatrix(new Transform2D(a*zoom,b*zoom,Screen(t.Pos)));  // ↳ Ruft DrawSetTransformMatrix auf
        DrawTextureRect(art[t.Bed?"earth":"stone"],new(-.56f,-.56f,1.12f,1.12f),false);  // ↳ Ruft DrawTextureRect auf
        if(t.Bed&&game.Wet(t))DrawRect(new(-.5f,-.5f,1,1),new Color("31173462"));  // ↳ Ruft DrawRect auf, falls t.Bed&&game.Wet(t)
        WorldTransform();  // ↳ Ruft WorldTransform auf
    }  // ↳ Ende von Ground
    void Sprite(Tile t){  // ↳ Definiert die Aktion Sprite
        float x=(float)t.X,y=(float)t.Y;  // ↳ Legt x, y vom Typ float an
        if(!t.Bed){  // ↳ Führt den Zweig aus, wenn !t.Bed
            if(t.Kind=="stone")return;  // ↳ Beendet den Aufruf, falls t.Kind=="stone"
            var def=Book.Decor[t.Kind];  // ↳ Initialisiert def mit Book.Decor[t.Kind]
            Shadow(x+3,y+10,def.W*.75f,19);  // ↳ Ruft Shadow auf
            Pic(t.Kind,x,y+15,def.W,def.H,t.Diag);return;  // ↳ Ruft Pic auf
        }  // ↳ Ende von Bedingung !t.Bed
        if(t.Feed)for(int i=0;i<5;i++)DrawCircle(new(x-24+3*MathF.Cos(i*3),y+9-i*3),2,Amber);  // ↳ Führt den Zweig aus, wenn t.Feed
        if(t.Crop=="")return;  // ↳ Beendet den Aufruf, falls t.Crop==""
        var g=Book.Goods[t.Crop];  // ↳ Initialisiert g mit Book.Goods[t.Crop]
        float ratio=(float)t.Age/g.Days;  // ↳ Initialisiert ratio mit (float)t.Age/g.Days
        float size=t.Ready?73:t.Age==0?36:53+23*ratio;  // ↳ Initialisiert size mit je nach t.Ready entweder 73 oder t.Age==0?36:53…
        size*=.95f+t.Id*37%11*.01f;  // ↳ Multipliziert size mit .95f+t.Id*37%11*.01f
        float wobble=MathF.Sin(clock*2+t.Id)*1.6f;  // ↳ Initialisiert wobble mit MathF.Sin(clock*2+t.Id)*1.6f
        bool dry=!t.Ready&&!game.Wet(t);  // ↳ Initialisiert dry mit !t.Ready&&!game.Wet(t)
        string key=t.Ready?t.Crop:t.Age==0?"sprout":t.Crop+"_"+t.Age;  // ↳ Initialisiert key mit je nach t.Ready entweder t.Crop oder t.Age==0?"sprout"…
        var tint=S.Options.Nutrients&&t.Soil.Deficit?new Color("ffce88"):dry?new Color("f2ddae"):White;  // ↳ Initialisiert tint mit je nach S.Options.Nutrients&&t… entweder new Color… oder dry?new Color…
        Shadow(x+2,y+7,size*.64f,size*.26f);  // ↳ Ruft Shadow auf
        Pic(key,x+wobble,y+16,size,size*(t.Ready&&t.Crop=="sunflower"?1.27f:.97f)*(dry?.89f:1),false,tint);  // ↳ Ruft Pic auf
        if(t.Weed)Pic("weed",x+22,y+21,39,40);  // ↳ Ruft Pic auf, falls t.Weed
        if(t.Ready){  // ↳ Führt den Zweig aus, wenn t.Ready
            float pulse=MathF.Max(0,MathF.Sin(clock*2.7f+t.Id*2.88f));  // ↳ Initialisiert pulse mit den größeren Wert aus (0,MathF.Sin(clock*2.7f+t.Id*2.88f))
            var v=new Vector2(x+20,y-40+wobble);  // ↳ Initialisiert v mit ein neues Objekt vom Typ Vector2
            if(pulse>.16f){  // ↳ Führt den Zweig aus, wenn pulse>.16f
                Vector2[] star=new Vector2[8];  // ↳ Initialisiert star mit new Vector2[8]
                for(int i=0;i<8;i++){  // ↳ Wiederholt den Schritt, solange i<8
                    float a=i*MathF.PI/4;  // ↳ Initialisiert a mit i*MathF.PI/4
                    star[i]=v+new Vector2(6.6f*MathF.Cos(a),10.3f*MathF.Sin(a))*pulse*(i%2==0?1:.32f);  // ↳ Setzt star[i] auf v+new Vector2(6.6f*MathF.Cos(a),10…
                }  // ↳ Ende von Zählschleife
                DrawColoredPolygon(star,new Color("fff7a4"));  // ↳ Ruft DrawColoredPolygon auf
                DrawCircle(v,2.1f*pulse,White);  // ↳ Ruft DrawCircle auf
            }  // ↳ Ende von Bedingung pulse>.16f
        }else if(dry){  // ↳ Ende von Bedingung t.Ready
            Vector2 v=new(x+21,y-30+wobble);  // ↳ Initialisiert v mit eine neue Instanz mit (x+21,y-30+wobble)
            DrawCircle(v,8,Milk);  // ↳ Ruft DrawCircle auf
            DrawCircle(v,6,new Color("278ac7"));  // ↳ Ruft DrawCircle auf
            DrawColoredPolygon([v+new Vector2(-5,-3),v+new Vector2(0,-11),v+new Vector2(5,-3)],new Color("278ac7"));  // ↳ Ruft DrawColoredPolygon auf
            DrawCircle(v+new Vector2(-2,1),1.7f,White);  // ↳ Ruft DrawCircle auf
        }  // ↳ Ende von Bedingung dry
    }  // ↳ Ende von Sprite
    void Farmer(){  // ↳ Definiert die Aktion Farmer
        var p=S.Player;  // ↳ Initialisiert p mit S.Player
        float x=(float)p.X,y=(float)p.Y;  // ↳ Legt x, y vom Typ float an
        int i=tasks.Acting?3:tasks.Walking?(((int)(tasks.Stride/15)%4) switch{0=>1,2=>2,_=>0}):0;  // ↳ Initialisiert i mit je nach tasks.Acting entweder 3 oder tasks.Walking?((…
        Shadow(x+4,y,57,18);  // ↳ Ruft Shadow auf
        Pic("f"+(p.Face*4+i),x,y+6-(i==0?MathF.Sin(clock*2):3),139,139,p.Left);  // ↳ Ruft Pic auf
    }  // ↳ Ende von Farmer
    void Patch(P p,bool diag,bool ok){  // ↳ Definiert die Aktion Patch
        var a=V(GardenMap.Offset(new(.48,0),diag));var b=V(GardenMap.Offset(new(0,.48),diag));var v=V(p);  // ↳ Initialisiert a mit V(GardenMap.Offset(new(.48,0),diag))
        Vector2[] poly=[v-a-b,v+a-b,v+a+b,v-a+b];  // ↳ Initialisiert poly mit [v-a-b,v+a-b,v+a+b,v-a+b]
        DrawColoredPolygon(poly,new Color(ok?"cafa956c":"ff584088"));  // ↳ Ruft DrawColoredPolygon auf
        DrawPolyline([..poly,poly[0]],ok?Milk:new Color("ffc5aa"),2,true);  // ↳ Ruft DrawPolyline auf
    }  // ↳ Ende von Patch
    void DrawFarm(){  // ↳ Definiert die Aktion DrawFarm
        WorldTransform();  // ↳ Ruft WorldTransform auf
        DrawTextureRect(art["hof"],new(0,0,1600,1000),false);  // ↳ Ruft DrawTextureRect auf
        var plants=S.Tiles.OrderBy(t=>t.Y).ToList();  // ↳ Initialisiert plants mit eine Liste aus S.Tiles.OrderBy(t=>t.Y)
        foreach(var t in plants)Ground(t);  // ↳ Verarbeitet jedes t aus plants
        Pic("cat",566,362,72,48);  // ↳ Ruft Pic auf
        bool farmer=false,coop=false;  // ↳ Legt farmer, coop vom Typ bool an
        foreach(var t in plants){  // ↳ Verarbeitet jedes t aus plants
            if(!coop&&t.Y>680){Pic("coop",1240,692,155,168);coop=true;}  // ↳ Führt den Zweig aus, wenn !coop&&t.Y>680
            if(!farmer&&t.Y>S.Player.Y){Farmer();farmer=true;}  // ↳ Führt den Zweig aus, wenn !farmer&&t.Y>S.Player.Y
            Sprite(t);  // ↳ Ruft Sprite mit t auf
        }  // ↳ Ende von Schleife über plants
        if(!coop)Pic("coop",1240,692,155,168);  // ↳ Ruft Pic auf, falls !coop
        if(!farmer)Farmer();  // ↳ Ruft Farmer auf, falls !farmer
        float wave=MathF.Sin(clock*.49f),wave2=MathF.Sin(clock*.43f+1.6f);  // ↳ Legt wave, wave2 vom Typ float an
        Pic(MathF.Sin(clock*1.5f)>.67?"peck":"hen",995+wave*57,653+MathF.Sin(clock*.87f)*19,62,62,MathF.Cos(clock*.49f)<0);  // ↳ Ruft Pic auf
        Pic("brown",1071+wave2*39,703+MathF.Cos(clock*.55f)*15,59,63,MathF.Cos(clock*.43f+1.6f)>0);  // ↳ Ruft Pic auf
        Pic("chick",949+wave*56,684+MathF.Sin(clock*.87f)*18,34,32);  // ↳ Ruft Pic auf
        if(S.Options.Motion){  // ↳ Führt den Zweig aus, wenn S.Options.Motion
            for(int i=0;i<10;i++){  // ↳ Wiederholt den Schritt, solange i<10
                float x=1483+MathF.Sin(i*81)*50,y=365+i*14+MathF.Sin(clock*2+i)*6;  // ↳ Legt x, y vom Typ float an
                float alpha=.22f+.2f*MathF.Sin(clock*2+i);  // ↳ Initialisiert alpha mit .22f+.2f*MathF.Sin(clock*2+i)
                DrawArc(new(x,y),6+i%3,1,2.1f,9,new Color(1,1,.9f,alpha),1.65f,true);  // ↳ Ruft DrawArc auf
            }  // ↳ Ende von Zählschleife
            if(S.Weather=="sun"&&S.Season<3)for(int i=0;i<4;i++){  // ↳ Führt den Zweig aus, wenn S.Weather=="sun"&&S.Season<3
                float p=clock*.51f+i*13;  // ↳ Initialisiert p mit clock*.51f+i*13
                float x=240+i*342+78*MathF.Cos(p),y=421+i%3*105+23*MathF.Sin(p*2.6f);  // ↳ Legt x, y vom Typ float an
                float flap=1.5f+4*MathF.Abs(MathF.Sin(clock*9+i));  // ↳ Initialisiert flap mit 1.5f+4*MathF.Abs(MathF.Sin(clock*9+i))
                foreach(int dir in new[]{-1,1})DrawCircle(new(x+dir*flap,y-2),flap,new Color(i%2==0?"ffe284":"bfdafd"));  // ↳ Verarbeitet jedes dir aus new[]{-1,1}
                DrawLine(new(x,y-4),new(x+1,y+4),Ink,1.8f);  // ↳ Ruft DrawLine auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung S.Options.Motion
        if(S.Season>0)DrawRect(new(0,0,1600,1000),new Color(S.Season==3?"b8ddff33":S.Season==2?"f592221c":"fff8880d"));  // ↳ Ruft DrawRect auf, falls S.Season>0
        if(S.Weather is "mist" or "rain" or "snow" or "cloud")  // ↳ Ruft DrawRect auf, falls S.Weather is "mist" or "rain" or "snow"…
            DrawRect(new(0,0,1600,1000),new Color(S.Weather=="rain"?"42557346":"dbecff21"));  // ↳ Ruft DrawRect auf
        if(S.Weather is "rain" or "snow"){  // ↳ Führt den Zweig aus, wenn S.Weather is "rain" or "snow"
            bool rain=S.Weather=="rain";  // ↳ Initialisiert rain mit S.Weather=="rain"
            for(int i=0;i<230;i++){  // ↳ Wiederholt den Schritt, solange i<230
                Vector2 v=new((i*179+clock*50)%1600,(i*133+clock*(rain?500:60))%1020);  // ↳ Initialisiert v mit eine neue Instanz mit ((i*179+clock*50)%1600,(i*133+clock*…
                if(rain)DrawLine(v,v+new Vector2(3,14),new Color("dceffd85"),1.4f,true);  // ↳ Ruft DrawLine auf, falls rain
                else DrawCircle(v,2,new Color("ffffffcc"));  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung S.Weather is "rain" or "snow"
        float night=Math.Clamp((float)(S.Minutes-1040)/210,0,1);  // ↳ Initialisiert night mit den begrenzten Wert aus ((float)(S.Minutes-1040)/210,0,1)
        if(night>0){  // ↳ Führt den Zweig aus, wenn night>0
            DrawRect(new(0,0,1600,1000),new Color(.05f,.08f,.23f,.55f*night));  // ↳ Ruft DrawRect auf
            foreach(var l in plants.Where(t=>t.Kind=="lamp"))for(int i=8;i>0;i--)  // ↳ Verarbeitet jedes l aus plants.Where(t=>t.Kind=="lamp")
                DrawCircle(V(l.Pos)+new Vector2(0,-55),i*9,new Color(1,.75f,.24f,night*.06f));  // ↳ Ruft DrawCircle auf
        }  // ↳ Ende von Bedingung night>0
        if(!photo){  // ↳ Führt den Zweig aus, wenn !photo
            if(tool=="soil")foreach(var t in plants.Where(t=>t.Bed)){  // ↳ Führt den Zweig aus, wenn tool=="soil"
                int val=map=="Wasser"?game.Moisture(t):Math.Min(t.Soil.N,Math.Min(t.Soil.P,t.Soil.K));  // ↳ Initialisiert val mit je nach map=="Wasser" entweder game.Moisture(t) oder Math.Min(t.Soil.N…
                bool danger=map=="Wasser"?t.Crop!=""&&!game.Wet(t)&&!t.Ready:val<20;  // ↳ Initialisiert danger mit je nach map=="Wasser" entweder t.Crop!=""&&!game… oder val<20
                float x=(float)t.X,y=(float)t.Y;  // ↳ Legt x, y vom Typ float an
                Box(x-26,y-19,52,36,map=="Plan"?Leaf:danger?Brick:map=="Wasser"?new Color("1f7193"):Grass,12,Milk);  // ↳ Ruft Box auf
                if(map=="Plan"&&t.Plan!="")Pic(t.Plan,x,y+15,33,33);  // ↳ Ruft Pic auf, falls map=="Plan"&&t.Plan!=""
                else Text(x-24,y+6,48,map=="Plan"?"–":val+"%",17,White,true);  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Schleife über plants.Where(t=>t.Bed)
            foreach(var j in tasks.Jobs)DrawCircle(V(j.Point),6,new Color("ffea92"));  // ↳ Verarbeitet jedes j aus tasks.Jobs
            if(tool=="move"){  // ↳ Führt den Zweig aus, wenn tool=="move"
                if(drag!=null)DrawRect(new Rect2(V(drag.Value),V(World(mouse))-V(drag.Value)).Abs(),Milk,false,3);  // ↳ Ruft DrawRect auf, falls drag!=null
                if(selected.Length>0){  // ↳ Führt den Zweig aus, wenn selected.Length>0
                    var shift=Delta(keyTarget??World(mouse));  // ↳ Initialisiert shift mit Delta(keyTarget??World(mouse))
                    bool ok=game.Move(selected,shift,true).Ok;  // ↳ Initialisiert ok mit game.Move(selected,shift,true).Ok
                    foreach(int id in selected){var t=S.Find(id)!;Patch(t.Pos,t.Diag,true);Patch(t.Pos+shift,t.Diag,ok);}  // ↳ Verarbeitet jedes id aus selected
                }  // ↳ Ende von Bedingung selected.Length>0
            }else if(tool is "hoe" or "build"&&page==""){  // ↳ Ende von Bedingung tool=="move"
                if(drag==null){  // ↳ Führt den Zweig aus, wenn drag==null
                    var p=free?World(mouse):GardenMap.Snap(World(mouse),diagonal);  // ↳ Initialisiert p mit je nach free entweder World(mouse) oder GardenMap.Snap…
                    var t=AsTile(new(tool,p,0,decor,diagonal));Patch(p,diagonal,game.CanPlace(t));  // ↳ Initialisiert t mit AsTile(new(tool,p,0,decor,diagonal))
                }else foreach(var plan in BuildPlan())Patch(plan.job.Point,diagonal,plan.valid);  // ↳ Ende von Bedingung drag==null
            }else foreach(var j in previews)Patch(j.Point,S.Find(j.Id)?.Diag??false,true);  // ↳ Ende von Bedingung tool is "hoe" or "build"&&page=…
        }  // ↳ Ende von Bedingung !photo
        DrawSetTransform(Vector2.Zero);  // ↳ Ruft DrawSetTransform mit Vector2.Zero auf
    }  // ↳ Ende von DrawFarm
    void Hud(){  // ↳ Definiert die Aktion Hud
        if(photo){Tap(1200,24,235,52,"Foto speichern",Capture);Tap(1447,24,124,52,"Zurück",()=>photo=false);return;}  // ↳ Führt den Zweig aus, wenn photo
        Box(25,24,275,85,Milk,24,Line,7);  // ↳ Ruft Box auf
        Pic("face",70,103,84,84);  // ↳ Ruft Pic auf
        Text(118,59,165,S.Name,25,Leaf,false,true);  // ↳ Ruft Text auf
        Pic("coin",135,95,34,34);Text(160,88,120,S.Money.ToString("N0",System.Globalization.CultureInfo.GetCultureInfo("de-DE")),22,Ink,false,true);  // ↳ Ruft Pic auf
        buttons.Add((new Rect2(25,24,275,85),"Profil",Rename));  // ↳ Ergänzt (new Rect2(25,24,275,85)… in buttons
        Box(548,24,504,82,Milk,23,Line,7);  // ↳ Ruft Box auf
        Pic("spring",593,94,66,61);  // ↳ Ruft Pic auf
        Text(633,58,150,$"Tag {S.Day}",25,Leaf,false,true);Text(633,83,166,S.Stamp,16,Muted);  // ↳ Ruft Text auf
        DrawLine(new(795,40),new(795,90),Line,1.5f);  // ↳ Ruft DrawLine auf
        Text(814,58,104,$"{(int)S.Minutes/60:00}:{(int)S.Minutes%60:00}",23,Leaf,false,true);  // ↳ Ruft Text auf
        Text(814,84,104,Book.Weather[S.Weather],17,Muted);  // ↳ Ruft Text auf
        Tap(922,42,49,46,pause?"Los":"II",TogglePause,"",pause,18);  // ↳ Ruft Tap auf
        Tap(982,42,54,46,S.Options.Pace+"×",Speed,"",false,19);  // ↳ Ruft Tap auf
        Tap(1284,29,220,65,"Tag beenden",()=>Open("end"),"sun",true,23);  // ↳ Ruft Tap auf
        Tap(1515,29,60,65,"F2",()=>Open("save"),"",false,20);  // ↳ Ruft Tap auf
        string[] labels=["Markt","Vorrat","Hofbuch","Aufträge","Talbote"];  // ↳ Initialisiert labels mit ["Markt","Vorrat","Hofbuch","Aufträge"…
        string[] destinations=["market","stock","book","quests","news"];  // ↳ Initialisiert destinations mit ["market","stock","book","quests","news"]
        string[] icons=["shop","bag","book","tasks","sign"];  // ↳ Initialisiert icons mit ["shop","bag","book","tasks","sign"]
        for(int i=0;i<5;i++){  // ↳ Wiederholt den Schritt, solange i<5
            int n=i;float y=242+96*i;  // ↳ Initialisiert n mit i
            bool over=new Rect2(25,y,87,86).HasPoint(mouse);  // ↳ Initialisiert over mit new Rect2(25,y,87,86).HasPoint(mouse)
            Box(25,y,87,86,over?new Color("ffdfa3"):Milk,19,Line,5);  // ↳ Ruft Box auf
            Pic(icons[i],68,y+59,55,54);Text(29,y+76,79,labels[i],16,Ink,true,true);  // ↳ Ruft Pic auf
            buttons.Add((new(25,y,87,86),labels[i],()=>Open(destinations[n])));  // ↳ Ergänzt (new(25,y,87,86),labels[i],()… in buttons
        }  // ↳ Ende von Zählschleife
        if(S.World.Open!=null)DrawCircle(new(103,635),10,Amber);  // ↳ Ruft DrawCircle auf, falls S.World.Open!=null
        Box(375,872,850,113,new Color("57361e"),24,new Color("c48e4a"),8);  // ↳ Ruft Box auf
        for(int i=0;i<8;i++){  // ↳ Wiederholt den Schritt, solange i<8
            int n=i;float x=386+i*104;  // ↳ Initialisiert n mit i
            bool on=tool==keys[i],over=new Rect2(x,882,98,93).HasPoint(mouse);  // ↳ Legt on, over vom Typ bool an
            Box(x,882,98,93,on?Leaf:over?new Color("ffe3a7"):Milk,16,on?Amber:Line);  // ↳ Ruft Box auf
            Pic(keys[i],x+50,950,65,65);  // ↳ Ruft Pic auf
            Text(x+4,968,90,tools[i],17,on?Milk:Ink,true,true);  // ↳ Ruft Text auf
            Text(x+9,904,18,(i+1).ToString(),14,on?Milk:Muted);  // ↳ Ruft Text auf
            buttons.Add((new(x,882,98,93),tools[i],()=>Choose(keys[n])));  // ↳ Ergänzt (new(x,882,98,93),tools[i],()… in buttons
        }  // ↳ Ende von Zählschleife
        void Bar(string[] text,Action<int> act,Func<int,bool> on){  // ↳ Definiert die lokale Funktion Bar
            float w=Math.Min(190,1000f/text.Length),x=800-w*text.Length/2;  // ↳ Legt w, x vom Typ float an
            for(int i=0;i<text.Length;i++){int n=i;Tap(x+i*w+3,810,w-6,50,text[i],()=>act(n),"",on(i),18);}  // ↳ Wiederholt den Schritt, solange i<text.Length
        }  // ↳ Ende von Bar
        if(tool is "hoe" or "build"){  // ↳ Führt den Zweig aus, wenn tool is "hoe" or "build"
            Bar([diagonal?"Diagonal · R":"Gerade · R",free?"Frei · G":"Raster · G",area?"Fläche · F":"Reihe · F","Versetzen · V","Rückgängig"],  // ↳ Ruft Bar auf
                i=>{if(i==0)diagonal=!diagonal;if(i==1)free=!free;if(i==2)area=!area;if(i==3)Choose("move");if(i==4)Undo();},  // ↳ Übergibt i=>{if(i==0)diagonal=!diagonal;if(i==1…
                i=>i switch{0=>diagonal,1=>free,2=>area,_=>false});  // ↳ Übergibt i=>i switch{0=>diagonal,1=>free,2=>area,_…
            if(drag!=null){var plan=BuildPlan().Where(m=>m.valid).ToList();Hint($"{plan.Count} Plätze  ·  {plan.Sum(h=>h.cost)} Münzen",745);}  // ↳ Führt den Zweig aus, wenn drag!=null
            else if(tool=="build")Hint(Book.Decor[decor].Name+"  ·  "+Book.Decor[decor].Cost+" Münzen",745);  // ↳ Sonst gilt die Bedingung tool=="build"
        }else if(tool=="soil")Bar(["Wasser","Nährstoffe","Plan","Zurück"],i=>{if(i==3)Choose("hand");else map=new[]{"Wasser","Nährstoffe","Plan"}[i];},i=>i==Array.IndexOf(new[]{"Wasser","Nährstoffe","Plan"},map));  // ↳ Ende von Bedingung tool is "hoe" or "build"
        else if(tool=="move"){  // ↳ Sonst gilt die Bedingung tool=="move"
            Bar([free?"Frei · G":"Raster · G","Rückgängig","Zurück"],i=>{if(i==0)free=!free;else if(i==1)Undo();else Choose("hand");},i=>false);  // ↳ Ruft Bar auf
            Hint(selected.Length>0?$"{selected.Length} gewählt  ·  Ziel anklicken":"Objekt anklicken oder Auswahlrahmen ziehen",745);  // ↳ Ruft Hint auf
        }else if(tool=="seed")Tap(674,808,252,52,Book.Goods[seed].Name+"  ·  "+S.Seeds[seed],()=>Open("seeds"),seed,true);  // ↳ Ende von Bedingung tool=="move"
        else if(tasks.Jobs.Count>0)Tap(660,809,280,50,$"Arbeitsfolge  ·  {tasks.Jobs.Count}",()=>Open("queue"),"tasks",true);  // ↳ Sonst gilt die Bedingung tasks.Jobs.Count>0
        Tap(26,914,60,57,"?",()=>Open("help"),"",false,28);Tap(95,914,141,57,"Optionen",()=>Open("options"),"",false,18);  // ↳ Ruft Tap auf
        Tap(1327,914,132,57,"Boden",()=>Choose("soil"),"sprout",tool=="soil",18);  // ↳ Ruft Tap auf
        Tap(1470,914,48,57,"−",()=>Zoom(.85f,new(800,500)),"",false,26);  // ↳ Ruft Tap auf
        Tap(1526,914,48,57,"+",()=>Zoom(1.16f,new(800,500)),"",false,26);  // ↳ Ruft Tap auf
        if(tool=="hand"&&Hit(World(mouse)) is {Bed:true,Crop:not ""} hovered&&tasks.Jobs.Count==0&&mouse.Y>230&&mouse.Y<825){  // ↳ Führt den Zweig aus, wenn tool=="hand"&&Hit(World(mouse)) is…
            string info=Book.Goods[hovered.Crop].Name+"  ·  "+(hovered.Ready?"Ernten":!game.Wet(hovered)?"Gießen":"Versorgt")+"  ·  Umschalt + Klick für Details";  // ↳ Initialisiert info mit Book.Goods[hovered.Crop].Name+" · "+…
            Hint(info,805);  // ↳ Ruft Hint auf
        }  // ↳ Ende von Bedingung tool=="hand"&&Hit(World(mouse))…
        if(pause)Hint("Pausiert   ·   Leertaste zum Fortsetzen",132);  // ↳ Zeigt den Hinweis „Pausiert  ·  Leertaste zum Fortsetzen“, falls pause
        if(showStats){  // ↳ Führt den Zweig aus, wenn showStats
            Box(1190,142,380,164,Shade,17,Milk);  // ↳ Ruft Box auf
            Text(1212,179,340,$"{Engine.GetFramesPerSecond()} FPS   ·   {System.GC.GetTotalMemory(false)/1048576d:F1} MiB verwaltet",18,Milk);  // ↳ Ruft Text auf
            Text(1212,210,340,$"{S.Tiles.Count} Objekte   ·   {tasks.Jobs.Count} Arbeiten",18,Milk);  // ↳ Ruft Text auf
            Text(1212,242,340,$"Markt {S.Rng}   ·   Tal {S.World.Seed}",17,Milk);  // ↳ Ruft Text auf
            Text(1212,274,340,$"Entscheidungen {S.World.Draws}   ·   J für Details",17,Milk);  // ↳ Ruft Text auf
        }  // ↳ Ende von Bedingung showStats
    }  // ↳ Ende von Hud
    void Hint(string text,float y){  // ↳ Definiert die Aktion Hint
        float w=Math.Clamp(body.GetStringSize(text,HorizontalAlignment.Left,-1,20).X+56,250,890);  // ↳ Initialisiert w mit den begrenzten Wert aus (body.GetStringSize(text…
        Box(800-w/2,y,w,48,Shade,21,new Color("e6c58e"),4);  // ↳ Ruft Box auf
        Text(820-w/2,y+31,w-40,text,20,Milk,true);  // ↳ Ruft Text auf
    }  // ↳ Ende von Hint
    async void Capture(){  // ↳ Definiert die Aktion Capture
        photo=true;  // ↳ Setzt photo auf true
        hideAll=true;  // ↳ Setzt hideAll auf true
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);  // ↳ Setzt Capture fort
        var err=GetViewport().GetTexture().GetImage().SavePng(Path.Combine(profiles.Root,$"Sonnenhof-{DateTime.Now:yyyyMMdd-HHmmss}.png"));  // ↳ Initialisiert err mit GetViewport().GetTexture().GetImage()…
        hideAll=false;Toast(err==Error.Ok?"PNG im Spielstandordner gespeichert.":"Foto konnte nicht gespeichert werden.");  // ↳ Setzt hideAll auf false
    }  // ↳ Ende von Capture
    bool hideAll;  // ↳ Legt hideAll vom Typ bool an
    public override void _Draw(){  // ↳ Definiert die Aktion _Draw
        buttons.Clear();DrawFarm();  // ↳ Leert buttons
        if(hideAll)return;  // ↳ Beendet den Aufruf, falls hideAll
        if(page=="")Hud();  // ↳ Ruft Hud auf, falls page==""
        else DrawMenu();  // ↳ Führt den Alternativzweig aus
        if(toast>0)Hint(notice,page==""?pause?195:128:907);  // ↳ Ruft Hint auf, falls toast>0
    }  // ↳ Ende von _Draw
}  // ↳ Ende von Garden
