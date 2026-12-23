using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud:Control  // ↳ Definiert die Klasse Hud mit Control
{  // ↳ Beginn von Hud
    internal Main App=null!;  // ↳ Initialisiert App mit null!
    Valley V=>App.V;  // ↳ V liefert App.V
    Farm F=>V.F;  // ↳ F liefert V.F
    State S=>V.S;  // ↳ S liefert V.S
    WorldView View=>App.World;  // ↳ View liefert App.World
    public Font Body=null!;  // ↳ Initialisiert Body mit null!
    Font display=null!;  // ↳ Initialisiert display mit null!
    public static readonly Color Ink=Botanical.Ink,Pine=Botanical.Pine,Milk=Botanical.Ivory,White=Colors.White,  // ↳ Legt Ink, Pine, Milk, White, Mint, Sub, Fade, Ochre, Rust, Coral, Line, Deep, Green, Slate, Ice vom Typ Color an
        Mint=Botanical.Sage,Sub=Botanical.Soft,Fade=new("597269"),Ochre=Botanical.Gold,Rust=new("994222"),  // ↳ Ergänzt das Feld Ink
        Coral=Botanical.Error,Line=Botanical.Rule,Deep=Botanical.Deep,Green=new("2a7155"),Slate=new("204736"),Ice=Botanical.Info;  // ↳ Ergänzt das Feld Ink
    static readonly string[] Tools=["look","hoe","sow","water","weed","feed","harvest","build","land","shop"];  // ↳ Initialisiert Tools mit ["look","hoe","sow","water","weed","feed"…
    static readonly string[] Captions=["Auswahl","Beete","Saatgut","Gießen","Jäten","Düngen","Ernten","Bauen","Land","Handel"];  // ↳ Initialisiert Captions mit ["Auswahl","Beete","Saatgut","Gießen"…
    readonly Dictionary<string,Texture2D> art=[];  // ↳ Initialisiert art mit []
    readonly Dictionary<(Color,int,bool),StyleBoxFlat> styles=[];  // ↳ Initialisiert styles mit []
    readonly List<(Rect2 rect,Action handler,string label)> hits=[];  // ↳ Initialisiert hits mit []
    readonly List<Rect2> dead=[];  // ↳ Initialisiert dead mit []
    public static StyleBoxFlat Style(Color c,int r,bool shadow=false){  // ↳ Definiert Style mit Rückgabetyp StyleBoxFlat
        var box=new StyleBoxFlat{BgColor=c,CornerDetail=8,AntiAliasing=true};  // ↳ Initialisiert box mit ein neues Objekt vom Typ StyleBoxFlat
        box.SetCornerRadiusAll(r);  // ↳ Ruft box.SetCornerRadiusAll mit r auf
        if(shadow){box.ShadowColor=new Color(Botanical.Shade,.38f);box.ShadowSize=Botanical.Shadow;box.ShadowOffset=new(0,5);}  // ↳ Führt den Zweig aus, wenn shadow
        return box;  // ↳ Liefert box
    }  // ↳ Ende von Style
    public override void _Ready(){  // ↳ Definiert die Aktion _Ready
        Body=Botanical.Reading(Botanical.TextWeight);strong=Botanical.Reading(Botanical.LabelWeight);  // ↳ Setzt Body auf Botanical.Reading(Botanical.TextWeight)
        display=Botanical.Heading();TextureFilter=TextureFilterEnum.LinearWithMipmaps;MakeTheme();  // ↳ Setzt display auf Botanical.Heading()
    }  // ↳ Ende von _Ready
    // „repeat“ ist der zweite Druck eines Doppelklicks. Traf der erste die
    // Oberfläche, löst der zweite höchstens dieselbe, wiederholbare Schaltfläche
    // noch einmal aus. Er bucht nicht doppelt und erreicht weder eine Schaltfläche,
    // die inzwischen an dieselbe Stelle gerückt ist, noch die Welt dahinter.
    bool pressOnHud;  // ↳ Legt pressOnHud vom Typ bool an
    Vector2 hitPoint;  // ↳ Merkt den auslösenden Klick in den Koordinaten der Bedienoberfläche.
    internal bool Click(Vector2 p,bool repeat=false){  // ↳ Definiert Click mit Rückgabetyp bool
        for(int i=hits.Count-1;i>=0;i--)if(!(InPanel&&panelRect.HasPoint(p)&&i<hitStart)&&hits[i].rect.HasPoint(p)){  // ↳ Wiederholt den Schritt, solange i>=0
            var hit=hits[i];var role=RoleAt(i);  // ↳ Initialisiert hit mit hits[i]
            if(repeat&&pressOnHud&&(hit.label!=lastLabel||Guarded(role))){Acknowledge(hit.rect);return true;}  // ↳ Führt den Zweig aus, wenn repeat&&pressOnHud&&(hit.label!…
            Acknowledge(hit.rect);lastLabel=hit.label;pressOnHud=true;  // ↳ Ruft Acknowledge mit hit.rect auf
            int serial=App.NoteSerial;  // ↳ Initialisiert serial mit App.NoteSerial
            hitPoint=p;  // ↳ Der aktuelle Treffer bleibt auch dann genau, wenn die Maus vor dem nächsten Bild weiterzieht.
            hits.Clear();hit.handler();  // ↳ Leert hits
            if(App.NoteSerial!=serial&&role!=null&&(App.NoteFailed||role is not (FaceRole.Tool or FaceRole.Navigation or FaceRole.Tab or FaceRole.Flat)))  // ↳ Ruft Echo auf, falls App.NoteSerial!=serial&&role!=null&&(App…
                Echo(hit.label,App.NoteFailed);  // ↳ Ruft Echo auf
            QueueRedraw();return true;  // ↳ Ruft QueueRedraw auf
        }  // ↳ Ende von Bedingung !(InPanel&&panelRect.HasPoint(p…
        if(repeat&&pressOnHud)return true;  // ↳ Liefert true, falls repeat&&pressOnHud
        pressOnHud=false;  // ↳ Setzt pressOnHud auf false
        if(!Explaining&&hints.LastOrDefault(t=>t.bounds.HasPoint(p)) is {allowed:false,label:not null} stop){  // ↳ Führt den Zweig aus, wenn !Explaining&&hints.LastOrDefault(t=>t…
            Explain(TopicFor(stop.label),6,stop.tip??FallbackTip(stop.label));return true;  // ↳ Ruft Explain auf
        }  // ↳ Ende von Bedingung !Explaining&&hints.LastOrDefault…
        return false;  // ↳ Liefert false
    }  // ↳ Ende von Click
    internal bool HasAction(string name)=>hits.Any(x=>x.label==name);  // ↳ HasAction liefert ob es einen Treffer in hits gibt
    // Also finds a control that is shown but blocked, for example a purchase without enough money.
    internal bool Shows(string name)=>hits.Any(x=>x.label==name)||hints.Any(x=>x.label==name);  // ↳ Shows liefert hits.Any(x=>x.label==name)||hints.Any(x=>x…
    internal bool Named(string name){  // ↳ Definiert Named mit Rückgabetyp bool
        var row=hits.LastOrDefault(x=>x.label==name);  // ↳ Initialisiert row mit hits.LastOrDefault(x=>x.label==name)
        return row.handler!=null&&Click(row.rect.GetCenter());  // ↳ Liefert row.handler!=null&&Click(row.rect…
    }  // ↳ Ende von Named
    internal bool Covered(Vector2 p)=>FieldAt(p)||dead.Any(r=>r.HasPoint(p))||hits.Any(h=>h.rect.HasPoint(p));  // ↳ Covered liefert FieldAt(p)||dead.Any(r=>r.HasPoint(p)…
    void Box(float x,float y,float w,float h,Color c,int r=10,bool shadow=false){  // ↳ Definiert die Aktion Box
        if(w<=0||h<=0)return;  // ↳ Beendet den Aufruf, falls w<=0||h<=0
        if(h>=16&&w>=14&&c.A>.55f){  // ↳ Führt den Zweig aus, wenn h>=16&&w>=14&&c.A>.55f
            c=Botanical.Surface(c);  // ↳ Setzt c auf Botanical.Surface(c)
            paper.Add((ScreenRect(new(x,y,w,h)),c));  // ↳ Ergänzt (ScreenRect(new(x,y,w,h)),c) in paper
        }  // ↳ Ende von Bedingung h>=16&&w>=14&&c.A>.55f
        r=Botanical.Corner(r,w,h);  // ↳ Setzt r auf Botanical.Corner(r,w,h)
        if(styles.Count>768)styles.Clear();  // ↳ Leert styles, falls styles.Count>768
        var key=(c,r,shadow);  // ↳ Initialisiert key mit (c,r,shadow)
        if(!styles.TryGetValue(key,out var box))styles[key]=box=Style(c,r,shadow);  // ↳ Setzt styles[key] auf box=Style(c,r,shadow), falls !styles.TryGetValue(key,out var box)
        DrawStyleBox(box,new(x,y,w,h));  // ↳ Ruft DrawStyleBox auf
    }  // ↳ Ende von Box
    void Card(float x,float y,float w,float h,Color c,int r=17){  // ↳ Definiert die Aktion Card
        var panel=new Rect2(x,y,w,h);  // ↳ Initialisiert panel mit ein neues Objekt vom Typ Rect2
        dead.Add(panel);  // ↳ Ergänzt panel in dead
        var tone=Botanical.Surface(c);  // ↳ Initialisiert tone mit Botanical.Surface(c)
        float alpha=StylePrefs.Contrast?1:StylePrefs.Opacity*.01f*Botanical.Opacity;  // ↳ Initialisiert alpha mit je nach StylePrefs.Contrast entweder 1 oder StylePrefs…
        Box(x,y,w,h,new Color(tone,alpha),r,true);  // ↳ Ruft Box auf
        Frame(panel,StylePrefs.Contrast?Milk:new Color(Botanical.Edge,.62f),r);  // ↳ Ruft Frame auf
        // Innenkante: ein feines Licht unter der oberen Kontur gibt der Karte Tiefe.
        int corner=Botanical.Corner(r,w,h);  // ↳ Initialisiert corner mit Botanical.Corner(r,w,h)
        if(!StylePrefs.Contrast&&h>=40&&w>2*corner+8)DrawLine(new(x+corner,y+1.5f),new(x+w-corner,y+1.5f),new Color(1,1,1,.055f),1);  // ↳ Ruft DrawLine auf, falls !StylePrefs.Contrast&&h>=40&&w>2*corner…
    }  // ↳ Ende von Card
    void Icon(string key,float x,float y,float size){  // ↳ Definiert die Aktion Icon
        if(Valley.IsTradeVariety(key))key=Valley.SeedOf(key);  // ↳ Handelssorten zeigen das Bild ihrer Grundkultur (BP-036.04).
        if(key is "lake" or "pond" or "carp" or "tench"){FishIcon(key,x,y,size);return;}  // ↳ Führt den Zweig aus, wenn key is "lake" or "pond" or "carp" or…
        if(Outskirts.IsGood(key)||key is Outskirts.Forest or Outskirts.Brook or Outskirts.Hill){WildIcon(key,x,y,size);return;}  // ↳ Funde aus dem Umland und seine drei Orte sind gezeichnet, siehe OutskirtsPanel.cs.
        if(key=="hive"||Apiary.IsGood(key)){BeeIcon(key,x,y,size);return;}  // ↳ Bienenstand, Honig, Wachs und Kerzen sind gezeichnet, siehe ApiaryWindow.cs.
        if(key==Smokery.Kind||Smokery.IsGood(key)){SmokeIcon(key,x,y,size);return;}  // ↳ Räucherkammer und Räucherfische sind gezeichnet, siehe SmokehouseWindow.cs (BP-047.13).
        if(key is "rose" or "lily" or "zinnia" or "cosmos" or Valley.Wildflower){BloomIcon(key,x,y,size);return;}  // ↳ Schnittblumen mit eigener Blüte, siehe BloomForms.cs
        if(Flora.Profiles.TryGetValue(key,out var form)&&form.Added){GardenIcon(form.Model,x,y,size,key);return;}  // ↳ Zeichnet neue Beetkulturen in der Form ihres Vorbilds, Fruchtkulturen mit eigener Frucht.
        if(Valley.Content.Recipe(key)||key=="kitchen"){JarIcon(key,x,y,size);return;}  // ↳ Führt den Zweig aus, wenn Valley.Content.Recipe(key)||key=…
        if(Pasture.IsGood(key)||key is Pasture.Kind or "schaf" or "ziege" or "rind" or "heu"){FoldIcon(key,x,y,size);return;}  // ↳ Weidetiere, Heu, Offenstall und ihre Erzeugnisse haben eigene Zeichen, seit BP-051.03 auch Rind und Kuhmilch.
        if(Valley.TreeFruitKey(key)){FruitIcon(key,x,y,size);return;}  // ↳ Baumfrüchte mit eigenem Umriss, siehe FruitForms.cs
        if(!art.TryGetValue(key,out var t))art[key]=t=GD.Load<Texture2D>($"res://Art/{key}.webp");  // ↳ Setzt art[key] auf t=GD.Load<Texture2D>($"res://Art/{key}…, falls !art.TryGetValue(key,out var t)
        var dims=t.GetSize();var rect=dims*(size/Math.Max(dims.X,dims.Y));  // ↳ Initialisiert dims mit t.GetSize()
        DrawTextureRect(t,new(new Vector2(x,y)-rect*.5f,rect),false);  // ↳ Ruft DrawTextureRect auf
    }  // ↳ Ende von Icon
    string clippedAtPointer="";  // ↳ Initialisiert clippedAtPointer mit ""
    void T(string text,float x,float y,float w,int size,Color c,bool center=false,bool serif=false,bool right=false,bool exact=false){  // ↳ Definiert die Aktion T. exact: size ist schon der Grad aus Flow.
        if(!Explaining&&hoverAge>=Botanical.TipTime&&w>=18&&text.Length>0){  // ↳ Führt den Zweig aus, wenn !Explaining&&hoverAge>=Botanical…
            var area=new Rect2(x,y-size*.65f,w,size*1.3f);  // ↳ Initialisiert area mit ein neues Objekt vom Typ Rect2
            if(ScreenRect(area).HasPoint(hoverPoint)&&text.Any(char.IsDigit))valueAtPointer=text;  // ↳ Setzt valueAtPointer auf text, falls ScreenRect(area).HasPoint(hoverPoint…
        }  // ↳ Ende von Bedingung !Explaining&&hoverAge>=Botanical…
        Write(serif?display:Body,text,x,y,w,size,c,right?HorizontalAlignment.Right:center?HorizontalAlignment.Center:HorizontalAlignment.Left,exact);  // ↳ Schreibt die Zeile, mit exact im Grad des Absatzes
    }  // ↳ Ende von T
    // rows: So viele Zeilen hält der Aufrufer für den Absatz frei, wie der Talbote für jede Meldung. Bei großer Schrift nutzt ein
    // kürzerer Absatz diese Zeilen im größeren Grad, statt in seiner Zeilenzahl kleiner zu werden. Flow zählt die letzte freie Zeile mit.
    void Hint(string text,float x,float y,float width,Color c,int size=18,int line=24,int rows=0){  // ↳ Absatz in einem Grad, auf Wunsch in freigehaltenen Zeilen.
        var (lines,shown)=Flow(text,width,size,true,rows>0?rows+1:0);  // ↳ Gemeinsamer Umbruch, Einheiten bleiben bei ihrer Zahl, doppelte Leerzeichen bleiben, ein Grad für alle Zeilen (BP-105.06).
        for(int i=0;i<lines.Count;i++){T(lines[i],x,y,width,shown,c,exact:true);y+=line;}  // ↳ Zeichnet jede Zeile im Grad des Absatzes und rückt um den Zeilenabstand weiter.
    }  // ↳ Ende von Hint
    // Zeilen eines Absatzes und der Grad, in dem alle stehen (BP-105.06). Bis 100 % Textgröße bricht er um wie Rows. Darüber bricht er
    // im größten Grad bis zur gewählten Textgröße um, in dem jede Zeile passt und er nicht mehr Zeilen braucht als in der Grundgröße,
    // nach der sich Fenster, Proben und Aufrufer mit Rows(…).Count richten. Hält ein Aufrufer most Zeilen frei und richtet nichts nach
    // der Zeilenzahl aus, wie beim Brief der Talgeschichte, darf er mehr Zeilen nutzen und lässt dabei die letzte freie Zeile frei,
    // so rückt er nicht an das, was darunter steht. Gelingt das in keinem größeren Grad, bleibt er in der Grundgröße. Vorher verkleinerte das Zeichnen jede zu breite Zeile für sich, so standen
    // bei 120 % große und kleine Zeilen in einem Absatz untereinander. Das Ergebnis bleibt gemerkt, so bricht nicht jedes Bild
    // denselben Absatz mehrmals um.
    readonly Dictionary<(string Text,float Width,int Size,int Want,bool Keep,int Most),(string[] Lines,int Shown)> flows=[];  // ↳ Absätze bei mehr als 100 % Textgröße.
    internal (IReadOnlyList<string> Lines,int Shown) Flow(string text,float width,int size,bool keepEmpty=false,int most=0){  // ↳ Für Hint, Paragraph und eigene Absätze.
        int want=BriefSize(size);  // ↳ Grad in der gewählten Textgröße, wie ihn Write für eine einzelne Zeile wählt.
        if(want<=size)return (Rows(text,width,size,keepEmpty),want);  // ↳ Bis 100 % passt jede Zeile auch in want. Die Liste ist der Zeilenpuffer von Rows.
        var key=(text,width,size,want,keepEmpty,most);if(flows.TryGetValue(key,out var known))return known;  // ↳ Schon umbrochen.
        if(flows.Count>256)flows.Clear();  // ↳ Begrenzt den Speicher, wenn sich Texte laufend ändern.
        int count=Rows(text,width,size,keepEmpty).Count;  // ↳ Zeilen in der Grundgröße.
        int room=most>count?Math.Max(count,most-1):count;  // ↳ So viele Zeilen darf der Absatz in einem größeren Grad haben.
        for(int grade=want;grade>size;grade--){  // ↳ Vom gewählten Grad abwärts.
            var lines=Rows(text,width,grade,keepEmpty);  // ↳ Umbruch in diesem Grad.
            if(lines.Count<=room&&Fits(lines,width,grade))return flows[key]=([..lines],grade);  // ↳ Genug Platz und jede Zeile passt.
        }  // ↳ Ende der Grade
        return flows[key]=([..Rows(text,width,size,keepEmpty)],size);  // ↳ Sonst Umbruch und Grad der Grundgröße.
    }  // ↳ Ende von Flow
    bool Fits(List<string> lines,float width,int size){foreach(var line in lines)if(DrawnWidth(Body,line,size)>width)return false;return true;}  // ↳ Jede Zeile passt so, wie sie gezeichnet wird, auch ein einzelnes langes Wort.
    bool Hot(Rect2 r)=>ScreenRect(r).HasPoint(MouseAt);  // ↳ Hot liefert ScreenRect(r).HasPoint(MouseAt)
    // A single condition controls availability and the explanation, including keyboard navigation.
    void Button(float x,float y,float w,float h,string title,Action handler,string? blocked,bool primary=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ Button liefert Button(x,y,w,h,title,handler,primary…
        Button(x,y,w,h,title,handler,primary,blocked==null,dark,size,control,blocked??advice);  // ↳ Ruft Button auf
    void Button(float x,float y,float w,float h,string title,Action handler,bool primary=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null){  // ↳ Definiert die Aktion Button
        FaceButton(primary?FaceRole.Primary:FaceRole.Secondary,new(x,y,w,h),title,handler,false,enabled,size,control,advice);  // ↳ Ruft FaceButton auf
    }  // ↳ Ende von Button
    (string,string?) sowTip;  // ↳ Legt sowTip vom Typ (string,string?) an
    (int,string?) careTip,dueTip;  // ↳ Legt careTip, dueTip vom Typ (int,string?) an
    void Status(){  // ↳ Definiert die Aktion Status
        if(App.Panel==""&&App.Tool is "weed" or "feed" or "harvest"&&!V.Busy&&App.Drag==null)CareButton(1000,654,161,true);  // ↳ Auch ohne gespeicherte Zone gemeinsam planen.
        if(App.Panel=="morning"){  // ↳ Führt den Zweig aus, wenn App.Panel=="morning"
            if(careTab==3&&App.NoteTime<=0&&ViewedStep is {} step){TodayStatus(step);return;}  // ↳ Führt den Zweig aus, wenn careTab==3&&App.NoteTime<=0&&ViewedStep…
            Card(421,704,763,54,Pine,15);  // ↳ Ruft Card auf
            T(App.NoteTime>0?App.Note:PickingCare?"Klick markiert   ·   Umschalt + Klick entfernt   ·   Strg + Z zurück":"Planung pausiert die Uhr   ·   Nummer anklicken für Beetdetails",438,731,729,18,Milk,true);  // ↳ Ruft T auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung App.Panel=="morning"
        if(App.Panel=="route"){  // ↳ Führt den Zweig aus, wenn App.Panel=="route"
            Card(421,704,763,54,Pine,15);T(garden?.Options.Count>0?  // ↳ Ruft Card auf
                (comparing>0?"Vergleich   ·   Kein Kauf   ·   Zurück über deine Ausrüstung":"Erntewege   ·   Gestrichelt zum Haus   ·   Nummer auswählen"):  // ↳ Ergänzt die Argumente von T
                "Gartenroute   ·   Nummer auswählen   ·   Esc verwirft die Vorschau",438,731,729,19,Milk,true);return;  // ↳ Ergänzt die Argumente von T
        }  // ↳ Ende von Bedingung App.Panel=="route"
        if(V.Busy){  // ↳ Führt den Zweig aus, wenn V.Busy
            int y=V.Player.Jobs.Count>0&&V.Helper.Jobs.Count>0?624:698;  // ↳ Initialisiert y mit je nach V.Player.Jobs.Count>0&&V… entweder 624 oder 698
            foreach(var a in new[]{V.Player,V.Helper}){  // ↳ Verarbeitet jedes a aus new[]{V.Player,V.Helper}
                if(a.Jobs.Count==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls a.Jobs.Count==0
                var j=a.Jobs[0];  // ↳ Initialisiert j mit a.Jobs[0]
                Card(24,y,364,63,Pine);  // ↳ Ruft Card auf
                // Folgen ist eine Zeile wie in allen Listen: Folgt die Kamera, trägt sie Platte und Messingmarke.
                bool tracking=View.Tracking(a);  // ↳ Initialisiert tracking mit View.Tracking(a)
                var ink=Face(FaceRole.Flat,new(31,y+4,253,55),FollowId(a.Id),()=>View.CloseUp(a),tracking);  // ↳ Initialisiert ink mit Face(FaceRole.Flat,new(31,y+4,253,55)…
                var highlight=tracking?Ochre:ink;  // ↳ Initialisiert highlight mit je nach tracking entweder Ochre oder ink
                T(FollowTitle(a,j.Tool),42,y+20,210,17,highlight);  // ↳ Ruft T auf
                var mark=new Vector2(264,y+31);  // ↳ Initialisiert mark mit ein neues Objekt vom Typ Vector2
                DrawArc(mark,8,0,Mathf.Tau,24,highlight,1.4f,true);  // ↳ Ruft DrawArc auf
                DrawCircle(mark,tracking?4:2,highlight);  // ↳ Ruft DrawCircle auf
                foreach(var p in Cross)DrawLine(mark+p*6,mark+p*12,highlight,1.5f,true);  // ↳ Verarbeitet jedes p aus Cross
                bool staff=a==V.Helper;  // ↳ Initialisiert staff mit a==V.Helper
                int units=Valley.Shipping(j.Tool)||j.Tool is "sell" or "load" or "return"?j.Units:staff?0:V.InHand;  // ↳ Initialisiert units mit je nach Valley.Shipping(j.Tool… entweder j.Units oder staff?0:V.InHand
                string status=units>0?(j.Tool=="load"?"Abholung":!staff&&V.HasBarrow?"Schubkarre":"Korb")+$"   ·   {units} / {V.TransportLimit(staff)} Stück":  // ↳ Initialisiert status mit je nach units>0 entweder (j.Tool=… oder $"{a.Jobs.Count}…
                    $"{a.Jobs.Count} Auftrag"+(a.Jobs.Count==1?"":"e")+(a.Next!=null?"   ·   unterwegs":a.Work>0?"   ·   in Arbeit":"   ·   wartet");  // ↳ Verknüpft die Teilausdrücke mit +
                if(j.Tool=="earth"&&a.Work>0)status=$"Erdarbeiten   ·   {100*a.Work/j.Units:0} %";  // ↳ Setzt status auf $"Erdarbeiten · {100*a.Work/j.Units:0} %", falls j.Tool=="earth"&&a.Work>0
                if(!staff&&V.TillPlace(0)>0)status=$"Kassenschlange   ·   Platz {V.TillPlace(0)+1}";  // ↳ Setzt status auf $"Kassenschlange · Platz {V.TillPlace(0)…, falls !staff&&V.TillPlace(0)>0
                if(a.Work>0&&Valley.Length(j)>0){  // ↳ Führt den Zweig aus, wenn a.Work>0&&Valley.Length(j)>0
                    double done=Math.Clamp(a.Work/Valley.Length(j),0,1);  // ↳ Initialisiert done mit den begrenzten Wert aus (a.Work/Valley.Length(j),0,1)
                    Box(42,y+56,232,3,Slate,1);  // ↳ Ruft Box auf
                    Box(42,y+56,Math.Max(1,232*(float)done),3,Ochre,1);  // ↳ Ruft Box auf
                    if(units==0){  // ↳ Führt den Zweig aus, wenn units==0
                        string quantity=j.Tool=="sow"?$"{j.SeedCost} × Saat":j.Tool is "water" or "roots"?Litres(Math.Min(S.Water.Can,V.WaterRequired(j)))+" Wasser":a.Jobs.Count>1?"danach "+Valley.Label(a.Jobs[1].Tool):"in Arbeit";  // ↳ Initialisiert quantity mit je nach j.Tool=="sow" entweder $"{j.SeedCost} ×… oder j.Tool is "water"…
                        status=$"{(int)(100*done)} %   ·   "+quantity;  // ↳ Setzt status auf $"{(int)(100*done)} % · "+quantity
                    }  // ↳ Ende von Bedingung units==0
                }  // ↳ Ende von Bedingung a.Work>0&&Valley.Length(j)>0
                if(j.Tool=="aisle"&&V.By(j.Id) is {} house){  // ↳ Dieser freiwillige Aufenthalt hat kein festes Zeitende.
                    double left=Math.Abs(Valley.AisleDistance(house,j.Units)-a.Work);  // ↳ Nur die noch fehlende Gangstrecke anzeigen.
                    status=j.Units==0?"Gang · zum Ausgang":left<1e-6?$"Im Gang · {j.Units} cm":$"Ziel im Gang · {j.Units} cm";  // ↳ Unterwegs, am Ziel und auf dem Rückweg unterscheiden.
                }  // ↳ Wasser- und Erntemengen bleiben unverändert.
                if(j.Tool=="mow"&&j.Cut>0){  // ↳ Führt den Zweig aus, wenn j.Tool=="mow"&&j.Cut>0
                    int left=a.Jobs.Sum(Valley.MowingPixels);  // ↳ Restfläche aller Halte in Zehntelmetern, angeschnittene Meter nur zu ihrem Anteil.
                    status=$"Noch {(left%100==0?$"{left/100} m²":Valley.MownArea(left))}   ·   "+(a.Work>0?$"{100*a.Work/Valley.Length(j):0} %":"unterwegs");  // ↳ Ganze Meter wie bisher, Teilflächen mit zwei Nachkommastellen.
                }  // ↳ Ende von Bedingung j.Tool=="mow"&&j.Cut>0
                T(status,42,y+42,210,15,Sub);  // ↳ Ruft T auf
                if(j.Tool is "deliver" or "return" or "recall"&&a.Jobs.Count==1)T("Zum Haus",286,y+32,97,16,Mint,true);  // ↳ Zeichnet den Text „Zum Haus“, falls j.Tool is "deliver" or "return" or…
                else Button(291,y+10,84,43,"Stopp",()=>V.Cancel(staff),false,true,true,16);  // ↳ Führt den Alternativzweig aus
                y+=74;  // ↳ Ergänzt y um 74
            }  // ↳ Ende von Schleife über new[]{V.Player,V.Helper}
        }  // ↳ Ende von Bedingung V.Busy
        StaffStrip(!V.Busy?721:(V.Player.Jobs.Count>0&&V.Helper.Jobs.Count>0?624:698)-48);  // ↳ Ruft StaffStrip auf
        if(TodayReturn())return;  // ↳ Beendet den Aufruf, falls TodayReturn()
        if(App.Tool is "mow" or "mowbrush"){  // ↳ Führt den Zweig aus, wenn App.Tool is "mow" or "mowbrush"
            bool brush=App.Tool=="mowbrush";  // ↳ Initialisiert brush mit App.Tool=="mowbrush"
            Card(416,687,753,74,Pine,15);  // ↳ Ruft Card auf
            ChoiceButton(426,700,88,43,"Pinsel",()=>{if(!brush)App.SwitchTool("mowbrush");else if(App.Eraser)App.ToggleEraser();},brush,dark:true,size:16,control:"Mähpinsel");  // ↳ Zeigt „Pinsel“ mit der zugehörigen Bedienaktion.
            ChoiceButton(520,700,97,43,"Rechteck",()=>App.SwitchTool("mow"),!brush,dark:true,size:16,control:"Mährechteck");  // ↳ Zeigt „Rechteck“ mit der zugehörigen Bedienaktion.
            if(brush){  // ↳ Prüft die Bedingung (brush)
                SwitchButton(623,700,95,43,"Radierer",App.ToggleEraser,App.Eraser,dark:true,size:15,advice:"Alternativ Umschalt beim Ziehen halten.");  // ↳ Zeigt „Radierer“ mit der zugehörigen Bedienaktion.
                Button(724,700,40,43,"−",()=>App.SetBrush(App.BrushRadius-1),blocked:App.BrushRadius>0?null:"Feinste Spitze erreicht.",dark:true,control:"Pinsel kleiner");  // ↳ Zeigt „−“ mit der zugehörigen Bedienaktion.
                Button(770,700,40,43,"+",()=>App.SetBrush(App.BrushRadius+1),blocked:App.BrushRadius<FieldBrush.Limit?null:"Größte Spitze erreicht.",dark:true,control:"Pinsel größer");  // ↳ Zeigt „+“ mit der zugehörigen Bedienaktion.
                T($"Ø {2*App.BrushRadius+1} m · "+(App.FineLawn?Valley.MownArea(App.LawnPixels):$"{App.RoadPreview.Count} m²"),815,710,179,16,Milk,true);  // ↳ Mähen, Abtragen und Säen nennen die tatsächlich überstrichene Fläche auf Hundertstel genau, andere Pinsel ganze Meter.
                T(App.Eraser?"Ziehen entfernt":App.PadAim?"X zurück":"Strg + Z zurück",815,734,179,15,Sub,true);  // ↳ Zeigt den Hinweis zur aktuellen Auswahl, mit dem Gamepad X statt Strg + Z (BP-100.08).
                Card(416,625,753,56,Pine,14);  // ↳ Ruft Card auf.
                Card(416,563,753,56,Pine,14);  // ↳ Wahl der Arbeit auf der Wiese, BP-035.05.
                ChoiceButton(426,572,104,38,"Mähen",()=>App.SetTurf(""),App.TurfMode=="",dark:true,size:16,control:"Wiese mähen",advice:"Gras kürzen. Es wächst über Nacht nach.");  // ↳ Bisheriger Mähpinsel.
                ChoiceButton(536,572,118,38,"Abtragen",()=>App.SetTurf("strip"),App.TurfMode=="strip",dark:true,size:16,control:"Grasnarbe abtragen",advice:"Grasnarbe ganz entfernen. Die Erde bleibt kahl, bis du Rasen säst.");  // ↳ Kahle Erde ohne Kosten.
                ChoiceButton(660,572,132,38,"Spielrasen",()=>App.SetTurf("spiel"),App.TurfMode=="spiel",dark:true,size:16,control:"Spielrasen säen",advice:"0,30 € je m². Keimt in der Sonne schnell und verträgt viel Tritt.");  // ↳ Mischung für sonnige Wege und Spielflächen.
                ChoiceButton(798,572,150,38,"Schattenrasen",()=>App.SetTurf("schatten"),App.TurfMode=="schatten",dark:true,size:16,control:"Schattenrasen säen",advice:"0,45 € je m². Wächst langsamer, schließt im Halbschatten mehr Lücken.");  // ↳ Mischung für Flächen unter Kronen.
                T(App.TurfMode switch{""=>"Wächst nach","strip"=>"Bleibt kahl",_=>"Nur Lücken"},958,584,201,15,Sub,true);  // ↳ Nennt die Folge der gewählten Arbeit.
                if(App.TurfMode=="")SwitchButton(426,634,146,38,"Blühsaum",App.ToggleMargin,App.LeaveMargin,dark:true,size:16,advice:"Ein Meter Wiese um Beete bleibt stehen. Gold zeigt, wo Wildbienen weiter Futter und Nistplätze finden.");  // ↳ Zeigt „Blühsaum“ mit der zugehörigen Bedienaktion.
                string guide=App.Draft==null?App.PadAim?"A halten und mit dem Stick malen, ↑ ↓ ändern die Breite.":"Linke Taste halten und malen. Umschalt radiert.":App.RoadHint;  // ↳ Zeigt Einstieg oder berechneten Mähweg vor der Bestätigung, mit dem Gamepad A und Steuerkreuz statt Maus (BP-100.08).
                if(App.Draft!=null&&App.RoadOK){  // ↳ Prüft die Bedingung (App.Draft!=null&&App.RoadOK)
                    int left=V.NestCount(App.Spared),hit=V.NestCount(App.RoadPreview);  // ↳ Unterscheidet betroffene und durch den Blühsaum erhaltene Nistplätze.
                    if(App.Spared.Count>0)guide+=$" · {App.Spared.Count} m² Saum";  // ↳ Prüft die Bedingung (App.Spared.Count>0)guide+=$" ·…
                    if(hit>0)guide+=$" · Nistplätze im Schnitt {hit}";  // ↳ Prüft die Bedingung (hit>0)guide+=$" · Nistplätze im Schnitt {hit}";
                    else if(left>0)guide+=$" · Nistplätze geschützt {left}";  // ↳ Prüft die Bedingung (left>0)guide+=$" · Nistplätze geschützt…
                }  // ↳ Ende von Status
                if(App.NoteTime>0&&App.Note!="")guide=App.Note;  // ↳ Prüft die Bedingung (App.NoteTime>0&&App.Note!="")guide=App.Note;
                Hint(guide,585,635,450,Milk,15,18);  // ↳ Zeigt den Hinweis zur aktuellen Auswahl.
                Button(1041,634,53,38,"↶",()=>App.StepPoint(false),blocked:App.HasUndo?null:"Zeichne den ersten Strich.",dark:true,size:20,control:"Mähstrich zurück",advice:"Letzten Strich zurücknehmen · Strg + Z");  // ↳ Zeigt „↶“ mit der zugehörigen Bedienaktion.
                Button(1100,634,54,38,"↷",()=>App.StepPoint(true),blocked:App.HasRedo?null:"Nimm zuerst einen Strich zurück.",dark:true,size:20,control:"Mähstrich wiederholen",advice:"Strich wiederholen · Strg + Y");  // ↳ Zeigt „↷“ mit der zugehörigen Bedienaktion.
            }else Hint(V.S.Pasture==null?"Klicken oder Fläche ziehen. Mäht sofort. Schnittgut bleibt als Mulch.":"Klicken oder Fläche ziehen. Mäht sofort. An trockenen Tagen wird Schnittgut Heu.",635,703,350,Milk,15,19);  // ↳ Mit Offenstall kommt das Schnittgut an trockenen Tagen auf den Heuboden (BP-052.05).
            if(brush)Button(1000,700,156,43,App.TurfMode switch{""=>"Jetzt mähen","strip"=>"Jetzt abtragen",_=>"Jetzt säen"},App.ConfirmStroke,  // ↳ Bestätigt Mähen, Abtragen oder Ansaat.
                blocked:App.Draft==null?(App.TurfMode==""?"Markiere zuerst hohes Gras.":"Markiere zuerst die Fläche."):!App.RoadOK?App.RoadHint:V.Busy?"Warte, bis die Arbeit beendet ist.":null,primary:true,size:16);  // ↳ Legt den Eintrag blocked fest.
            else T("Esc beendet",1000,725,156,16,Sub,true);  // ↳ Führt den Alternativzweig aus
        }else if(App.NoteTime>0&&App.Note!=""){  // ↳ Ende von Bedingung App.Tool is "mow" or "mowbrush"
            int top=View.InCloseUp&&ScreenSize.Y<940?116:704;  // ↳ Initialisiert top mit je nach View.InCloseUp&&ScreenSiz… entweder 116 oder 704
            Toast(new(421,top,763,54),App.Note,App.NoteFailed);  // ↳ Ruft Toast auf
        }else if(App.Tool=="feed"&&App.Panel==""&&App.Drag==null&&App.Hover is {} cell&&!Covered(MouseAt)&&CompostHint(cell) is {} compost){  // ↳ Bei einem Einzelziel hat die konkrete Kompostvorschau Vorrang.
            Card(421,704,763,54,Pine,14);Hint(compost,437,720,731,Milk,15,21);  // ↳ Zwei Zeilen bieten Platz für den Weg oder einen ausführlichen Sperrgrund.
        }else if(Designing)return;  // ↳ Hält die Gestaltungsansicht frei von überlagerten Hinweisen.
        else if(App.PointSeedsActive){  // ↳ Weder Ziehen noch direkter Beetauftrag gelten für Punktpläne.
            Card(447,712,706,46,Pine,14);  // ↳ Gleiche Position wie der allgemeine Werkzeughinweis.
            T(App.SeedByCount?"Anzahl wählen   ·   Verteilen   ·   Vorschau prüfen":"Klick setzt einen Punkt   ·   Umschalt + Klick entfernt   ·   Strg + Z zurück",464,735,672,17,Milk,true);  // ↳ Das gewählte Verfahren erklären.
        }  // ↳ Ende der Saatvorschau.
        else if(StartTip()){}  // ↳ Zeigt den nächsten Schritt nach der Rückkehr zur Hofarbeit.
        else if(App.Drawing){SketchStatus();}  // ↳ Sonst gilt die Bedingung App.Drawing
        else if(App.Panel is not ("land" or "build" or "waterplan")&&(App.Tool!="look"||App.Panel!=""||MissingCare+DueToday>0||F.Tiles.Count==0)){  // ↳ Sonst gilt die Bedingung App.Panel is not ("land" or "build" or…
            // Texte mit Werten entstehen nur, wenn sich der Wert ändert. Die Zeile steht in jedem Bild.
            int missing=MissingCare,due=DueToday;  // ↳ Legt missing, due vom Typ int an
            string tip=App.Tool switch{  // ↳ Initialisiert tip mit den passenden Fall für App.Tool
                "terrain"=>"Fläche ziehen   ·   Vorschau prüfen   ·   Auftrag bestätigen   ·   Esc verwirft",  // ↳ Für "terrain" gilt "Fläche ziehen · Vorschau prüfen · Auftrag…
                Main.HouseTool=>App.HouseLiving?"Raum anklicken   ·   Esc hebt die Wahl auf":App.HouseFurnish?"Stück wählen und klicken   ·   R dreht   ·   Entf lagert ein   ·   Esc legt ab":"Ziehen oder klicken   ·   Strg + Z zurück   ·   Enter baut   ·   Esc schließt",  // ↳ Bedienung des Hausbaus in einer Zeile, beim Einrichten mit Drehen und Entfernen.
                "zones"=>"Beete anklicken oder Auswahl ziehen. Erneut wählen entfernt sie aus der Auswahl.",  // ↳ Für "zones" gilt "Beete anklicken oder Auswahl ziehen.…
                "hoe"=>"Malen mit linker Taste   ·   Umschalt entfernt   ·   Enter bestätigt",  // ↳ Erklärt Malen, Korrigieren und Bestätigen.
                "sow"=>Held(ref sowTip,App.Crop,static c=>Valley.Content.Goods[c].Name+"   ·   Freie Beete anklicken oder Auswahl ziehen"),  // ↳ Für "sow" gilt Held(ref sowTip,App.Crop,static c=>Valley…
                "water"=>"Beete markieren   ·   Bei Bedarf holt deine Figur Wasser am Brunnen",  // ↳ Für "water" gilt "Beete markieren · Bei Bedarf holt deine…
                "harvest" or "weed" or "feed"=>"Einzelnes Beet anklicken oder über mehrere Beete ziehen",  // ↳ Für "harvest" or "weed" or… gilt "Einzelnes Beet anklicken oder über…
                _ when S.Body.WorkRate<1=>"Ausruhen   ·   Müdigkeit, Hunger und Durst beeinflussen dein Arbeitstempo.",  // ↳ Für _ gilt "Ausruhen · Müdigkeit, Hunger und Durst…
                _ when missing>0=>Held(ref careTip,(int)App.Shortcut("farm"),static k=>KeyName((Key)k)+"   ·   Im Stall fehlt noch Futter oder Wasser."),  // ↳ Stallhinweis nur bei neuer Taste neu bilden, Taste wie in der Tastenübersicht (BP-105.07).
                _ when due>0=>Held(ref dueTip,due,static n=>$"Heute fällig   ·   {Many(n,"Ware","Waren")}   ·   Im Betrieb prüfen oder verkaufen."),  // ↳ Heute fällige Ware, „1 Ware“ in Einzahl (BP-105.06).
                _ when S.Workshops.Any(w=>w.Ready.Count>0)=>Bound("farm")+"   ·   Frische Gläser in der Einkochküche abholen.",  // ↳ Hinweis auf fertige Gläser mit der belegten Taste (BP-105.07).
                _ when S.Flocks.Any(f=>f.Eggs.Count>0)=>Bound("farm")+"   ·   Die Hühner haben Eier gelegt.",  // ↳ Hinweis auf frische Eier mit der belegten Taste (BP-105.07).
                _ when App.Panel=="info"&&App.Target is {Kind:"market"}=>"Wähle einen Namen für das Wohnhaus oder begleite jemanden mit „Folgen“.",  // ↳ Für _ gilt "Wähle einen Namen für das Wohnhaus oder…
                _ when App.Panel=="info"&&App.Target is {Owner:>1}=>"Am Dorfplatz kannst du deine Ernte anbieten und die Einkaufsetats vergleichen.",  // ↳ Für _ gilt "Am Dorfplatz kannst du deine Ernte…
                _ when V.Buyers.Any(View.Tracking)=>"F löst die Kamera. Über den Ortsnamen kommst du zurück zum Markt.",  // ↳ Für _ gilt "F löst die Kamera. Über den Ortsnamen…
                _ when F.Tiles.Count==0=>"Wähle Beete und ziehe deine erste Reihe auf der Wiese.",  // ↳ Für _ gilt "Wähle Beete und ziehe deine erste Reihe…
                _ when F.Tiles.All(t=>t.Crop=="")&&V.Stock==0=>"Wähle Saatgut und markiere deine Beete.",  // ↳ Für _ gilt "Wähle Saatgut und markiere deine Beete."
                _ when F.Tiles.Any(t=>t.Ready)=>"Erntereife Pflanzen   ·   Ernten wählen und über die Reihe ziehen.",  // ↳ Für _ gilt "Erntereife Pflanzen · Ernten wählen und…
                _ when F.Tiles.Any(t=>t.Crop!=""&&!V.Game.Wet(t))=>"Durstige Pflanzen   ·   Wähle Gießen und markiere deine Beete.",  // ↳ Für _ gilt "Durstige Pflanzen · Wähle Gießen und…
                _ when V.Stock>0=>"Im Handel kannst du frische Ware verkaufen.",  // ↳ Für _ gilt "Im Handel kannst du frische Ware…
                _=>"Ausruhen   ·   Stelle ein, wann du aufstehen möchtest."  // ↳ Für _ gilt "Ausruhen · Stelle ein, wann du aufstehen…
            };  // ↳ Ende von Bedingung App.Panel is not ("land" or…
            if(!V.Busy){Card(447,712,706,46,Pine,14);T(tip,464,735,672,18,Milk,true);}  // ↳ Führt den Zweig aus, wenn !V.Busy
        }  // ↳ Ende von Bedingung App.Panel is not ("land" or…
    }  // ↳ Ende von Status
    // Jedes Bild misst seinen Speicherbedarf. Die Proben lesen daraus, ob die
    // Oberfläche im Leerlauf ohne unnötige Zuweisungen auskommt.
    public override void _Draw(){  // ↳ Definiert die Aktion _Draw
        long start=GC.GetAllocatedBytesForCurrentThread();  // ↳ Initialisiert start mit GC.GetAllocatedBytesForCurrentThread()
        if(Sheet)FaceSheet();else Paint();  // ↳ Ruft FaceSheet auf, falls Sheet
        DrawBytes=GC.GetAllocatedBytesForCurrentThread()-start;  // ↳ Setzt DrawBytes auf GC.GetAllocatedBytesForCurrentThread(…
        if(App is {Testing:true,V:not null}&&Body!=null)LintFaces();  // ↳ Ruft LintFaces auf, falls App is {Testing:true,V:not null}&&Body!…
    }  // ↳ Ende von _Draw
    void Paint(){  // ↳ Definiert die Aktion Paint
        if(App==null||App.V==null||Body==null)return;  // ↳ Beendet den Aufruf, falls App==null||App.V==null||Body==null
        var previous=FocusedCareControl();  // ↳ Sichert die aktuelle Tastaturwahl vor dem Neuaufbau der Trefferflächen.
        paper.Clear();hits.Clear();dead.Clear();live.Clear();hints.Clear();clippedAtPointer=valueAtPointer="";BeginFaces();  // ↳ Leert paper
        if(release is {} ask){  // ↳ Vor einer konkurrierenden Entnahme ist nur die einzelne Freigabe bedienbar.
            ShadeWorld();BeginBlock(CentreOffset);ReleaseCard(ask);EndBlock();HideUnused();BeginOverlay();HoverTip();DrawCursor();return;  // ↳ Alle darunterliegenden Tasten und Preisfelder ausblenden, der Hinweis folgt als Zeigerschicht.
        }  // ↳ Ende der isolierten Rückfrage.
        if(sheet!=null){  // ↳ Führt den Zweig aus, wenn sheet!=null
            ShadeWorld();BeginBlock(CentreOffset);ProductView(sheet);EndBlock();HideUnused();BeginOverlay();HoverTip();DrawCursor();return;  // ↳ Produktansicht, danach Hinweis und Fokusring als Zeigerschicht.
        }  // ↳ Ende von Bedingung sheet!=null
        if(Explaining){  // ↳ Führt den Zweig aus, wenn Explaining
            ShadeWorld();BeginBlock(CentreOffset);GuideSheet();EndBlock();  // ↳ Ruft ShadeWorld auf
            HideUnused();BeginOverlay();GuideTip();DrawCursor();return;  // ↳ Blendet Unbenutztes aus, Hinweis und Fokusring folgen als Zeigerschicht.
        }  // ↳ Ende von Bedingung Explaining
        if(V.Resting){BeginBlock(CentreOffset);Night();EndBlock();HideUnused();return;}  // ↳ Führt den Zweig aus, wenn V.Resting
        if(App.Panel is "" or "context"||InPanel){  // ↳ Führt den Zweig aus, wenn App.Panel is "" or "context"||InPanel
            Marks();StartMarks();DrawSeatAccess();DrawSplitPreview();DrawPanelForms();DrawGardenRun();DrawShopPath();FarmHud();MapLegend();  // ↳ Weltmarken samt Sitzplatzzugang, Vorschau der Mischkultur, Umrissen aus Seitenfenstern, Gartenrunde und Weg zum Fachmarkt, dann Kopfleiste und Legende, alles unter den Fenstern.
            float z=HudZoom;  // ↳ Initialisiert z mit HudZoom
            BeginBlock(new((ScreenSize.X-1600*z)*.5f,ScreenSize.Y-900*z),z);  // ↳ Ruft BeginBlock auf
            Status();PhaseTray();  // ↳ Ruft Status auf
            EndBlock();  // ↳ Ruft EndBlock auf
        }  // ↳ Ende von Bedingung App.Panel is "" or…
        if(App.WakeTime>0&&App.Panel==""&&App.Tool=="look"&&!V.Busy)GoodMorning();  // ↳ Ruft GoodMorning auf, falls App.WakeTime>0&&App.Panel==""&&App.Tool=…
        if(App.Panel=="route"&&garden is {} run&&run.Current(V))ShowLoad(run);  // ↳ Ruft ShowLoad mit run auf, falls App.Panel=="route"&&garden is {}…
        if(!StartPanel())switch(App.Panel){  // ↳ Führt den Zweig aus, wenn !StartPanel()
            case "camera":CameraPanel();break;  // ↳ Behandelt den Wert "camera"
            case "context":ContextMenu();break;  // ↳ Behandelt den Wert "context"
            case "graphics":case "desk":goto case "options";  // ↳ Behandelt den Wert "graphics"
            case "find":Finder();break;  // ↳ Behandelt den Wert "find"
            case "jobs":WorkPlan();break;  // ↳ Behandelt den Wert "jobs"
            case "retreat":SeatPanel();break;  // ↳ Behandelt den Wert "retreat"
            case "settlement":SettlementPanel();break;  // ↳ Verbindet Kartenansicht und Wachstumsplanung.
            case "story":StoryPanel();break;  // ↳ Talgeschichte mit Kapiteln, Briefen und Anliegen (BP-094.14).
            case "morning":MorningPanel();break;  // ↳ Behandelt den Wert "morning"
            case "route":GardenRoute();break;  // ↳ Behandelt den Wert "route"
            case "inbox":Inbox();break;  // ↳ Behandelt den Wert "inbox"
            case "friends":FriendsPanel();break;  // ↳ Freunde im Dorf mit Plaudern und Geschenken (BP-058.01, 058.15 bis 058.17).
            case "paper":Paper();break;  // ↳ Behandelt den Wert "paper"
            case "events":VillageCalendar();break;  // ↳ Dorfkalender mit Festen, Markttagen und Besuchen (BP-088.01).
            case "projekt":ProjectWindow();break;  // ↳ Dorfprojekt mit Aufruf, Gaben und eingeweihten Vorhaben (BP-088.05).
            case FestTasks.Tool:FestWindow();break;  // ↳ Beim Fest mitmachen mit Aufgabe und Festbuch (BP-088.06).
            case "sky":SkyPanel();break;  // ↳ Wetterstation mit Talprognose (BP-103.17).
            case "title":TitleScreen();break;  // ↳ Titelbild mit Hauptmenü beim Programmstart (BP-006.03).
            case "boerse":MarketBoard();break;  // ↳ Börse im Tal mit Kursen und Marktmeldungen (BP-066.11).
            case "rivals":RivalBoard();break;  // ↳ Nachbarhöfe am Markt mit Feldern, Kassen und Preiswirkung (BP-086.02).
            case "rain":RainPanel();break;  // ↳ Regenmesser und Regenschatten am Hof (BP-103.14).
            case "hose":HosePanel();break;  // ↳ Schlauchwagen am Brunnen (BP-042.09).
            case "umland":OutskirtsPanel();break;  // ↳ Streifzug in Talwald, Talbach und Talhang (BP-093.01, BP-093.04).
            case "soil":SoilPanel();break;  // ↳ Bodenarten und Bentonit (BP-040.07).
            case "station":StationPanel();break;  // ↳ Behandelt den Wert "station"
            case "supply":Supply();break;  // ↳ Behandelt den Wert "supply"
            case "waterplan":WaterTool();break;  // ↳ Behandelt den Wert "waterplan"
            case "seeds":Seeds();break;  // ↳ Behandelt den Wert "seeds"
            case "zones":Zones();break;  // ↳ Behandelt den Wert "zones"
            case "hall":HallPanel();break;  // ↳ Behandelt den Wert "hall"
            case "info":Info();break;  // ↳ Behandelt den Wert "info"
            case "mixed":MixedBedPanel();break;  // ↳ Behandelt den Wert "mixed"
            case "build":BuildPanel();break;  // ↳ Behandelt den Wert "build"
            case "terrain":EarthPanel();break;  // ↳ Behandelt den Wert "terrain"
            case Main.HouseTool:HousePanel();break;  // ↳ Hausbau mit Werkzeugen, Belägen und Abrechnung (BP-021.25).
            case "garden":GardenPanel();break;  // ↳ Behandelt den Wert "garden"
            case "land":PlotPanel();break;  // ↳ Behandelt den Wert "land"
            case "nature":case "staff":case "flock":case "fishery":case "preserves":case "catalog":case "freight":case "flora":case "seedbank":case "farm":case "shop":case "day":case "profiles":case "village":case "ledger":case "help":case "options":case "karte":  // ↳ Große Fenster, auch die Landkarte (BP-012.01).
                hits.Clear();dead.Clear();live.Clear();hints.Clear();faces.Clear();clipped.Clear();arrowless.Clear();linkLeads.Clear();inked.Clear();cutInk.Clear();tinyInk.Clear();clippedAtPointer=valueAtPointer="";ShadeWorld();BeginBlock(CentreOffset);  // ↳ Leert Treffer, Flächen, gekürzte Texte und Zeilen, Zeilen in Kleinstschrift, Verweise ohne Pfeil, Pfeile der Verweise und Beschriftungen unter dem großen Fenster.
                if(App.Panel=="nature")NatureWindow();  // ↳ Ruft NatureWindow auf, falls App.Panel=="nature"
                else if(App.Panel=="graphics")VisualWindow();  // ↳ Sonst gilt die Bedingung App.Panel=="graphics"
                else if(App.Panel=="flock"&&App.Target is {Kind:Pasture.Kind} fold)PastureWindow(fold);  // ↳ Der Offenstall teilt sich die Tierhaltung mit dem Hühnerstall.
                else if(App.Panel=="fishery"&&App.Target is {Kind:"pond" or "lake"} pool)FishingWindow(pool);  // ↳ Sonst gilt die Bedingung App.Panel=="fishery"&&App.Target is…
                else if(App.Panel=="fishery"&&App.Target is {Kind:Smokery.Kind,Owner:0} smoke)SmokehouseWindow(smoke);  // ↳ Die Fischerei zeigt an der eigenen Räucherkammer deren Fenster (BP-047.13).
                else if(App.Panel=="flock"&&App.Target is {Kind:"coop"} flock)PoultryWindow(flock);  // ↳ Sonst gilt die Bedingung App.Panel=="flock"&&App.Target is…
                else if(App.Panel=="flock"&&App.Target is {Kind:"hive"} hive)ApiaryWindow(hive);  // ↳ Die Tierhaltung zeigt am Bienenstand das Fenster der Imkerei.
                else if(App.Panel=="preserves"&&App.Target is {Kind:"kitchen"} kitchen)KitchenWindow(kitchen);  // ↳ Sonst gilt die Bedingung App.Panel=="preserves"&&App.Target is…
                else if(App.Panel=="flora")PlantBook();  // ↳ Sonst gilt die Bedingung App.Panel=="flora"
                else if(App.Panel=="seedbank")SeedBankWindow();  // ↳ Sonst gilt die Bedingung App.Panel=="seedbank"
                else if(App.Panel=="catalog")CatalogWindow();  // ↳ Sonst gilt die Bedingung App.Panel=="catalog"
                else if(App.Panel=="freight")FreightWindow();  // ↳ Sonst gilt die Bedingung App.Panel=="freight"
                else if(App.Panel=="farm")FarmWindow();  // ↳ Sonst gilt die Bedingung App.Panel=="farm"
                else if(App.Panel=="staff")StaffWindow();  // ↳ Sonst gilt die Bedingung App.Panel=="staff"
                else if(App.Panel=="shop")Shop();else if(App.Panel=="profiles")Profiles();else if(App.Panel=="day")Day();  // ↳ Sonst gilt die Bedingung App.Panel=="shop"
                else if(App.Panel=="karte")LandMap();  // ↳ Landkarte mit Nebel und Erkunden (BP-012.01).
                else if(App.Panel=="village")VillageMarket();else if(App.Panel=="ledger")Ledger();else if(App.Panel=="desk")DeskWindow();else Help();  // ↳ Sonst gilt die Bedingung App.Panel=="village"
                if(App.NoteTime>0)WindowToast();  // ↳ Ruft WindowToast auf, falls App.NoteTime>0
                EndBlock();  // ↳ Ruft EndBlock auf
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
        }  // ↳ Ende von Fallunterscheidung für App.Panel
        FinishPanel();HideUnused();LiveMeter();  // ↳ Ruft FinishPanel auf
        if(App.Panel!=""&&!InPanel&&App.Panel!="context"){if(App.Panel!="title"){BeginBlock(CentreOffset);GuideRibbon();EndBlock();}}  // ↳ Unter Fenstern das Hinweisband, über dem Titelbild weder Band noch Begrüßung.
        else {GuideRibbon();BulletinCard();ObjectReading();SecondaryNavigation();}  // ↳ Führt den Alternativzweig aus
        RestoreCareFocus(previous);  // ↳ Aktualisiert den Fokus, bevor Hinweis und Ring gezeichnet werden.
        BeginOverlay();EgoTargetMark();EgoCrosshair();StartPointer();HoverTip();DrawCursor();  // ↳ Ab hier die Zeigerschicht: Ring am gezeigten Ziel (BP-100.09), Fadenkreuz im Mausblick (BP-100.04), Zeiger, Hinweis und Tastaturring.
    }  // ↳ Ende von Paint
    // Feste Texte der Folgezeilen, je Person und Aufgabe einmal gebildet statt in jedem Bild.
    static readonly Vector2[] Cross=[Vector2.Up,Vector2.Down,Vector2.Left,Vector2.Right];  // ↳ Initialisiert Cross mit [Vector2.Up,Vector2.Down,Vector2.Left…
    readonly Dictionary<int,string> followIds=[];  // ↳ Initialisiert followIds mit []
    readonly Dictionary<(string name,string tool),string> followTitles=[];  // ↳ Initialisiert followTitles mit []
    string FollowId(int id)=>followIds.TryGetValue(id,out var label)?label:followIds[id]="Folgen "+id;  // ↳ FollowId liefert je nach followIds.TryGetValue(id… entweder label oder followIds[id]…
    string FollowTitle(Agent a,string tool){  // ↳ Definiert FollowTitle mit Rückgabetyp string
        if(followTitles.TryGetValue((a.Name,tool),out var title))return title;  // ↳ Liefert title, falls followTitles.TryGetValue((a.Name,tool)…
        if(followTitles.Count>64)followTitles.Clear();  // ↳ Leert followTitles, falls followTitles.Count>64
        return followTitles[(a.Name,tool)]=a.Name+"   /   "+Valley.Label(tool);  // ↳ Liefert followTitles[(a.Name,tool)]=a.Name+" / "…
    }  // ↳ Ende von FollowTitle
}  // ↳ Ende von Hud

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    void SkyIcon(Vector2 at){  // ↳ Definiert die Aktion SkyIcon
        var kind=F.Weather;  // ↳ Initialisiert kind mit F.Weather
        bool night=F.Minutes<345||F.Minutes>1155;  // ↳ Initialisiert night mit F.Minutes<345||F.Minutes>1155
        void Sun(Vector2 p){  // ↳ Definiert die lokale Funktion Sun
            if(night){  // ↳ Führt den Zweig aus, wenn night
                DrawCircle(p,13,Milk,true,-1,true);  // ↳ Ruft DrawCircle auf
                DrawCircle(p+new Vector2(6,-5),11,Pine,true,-1,true);  // ↳ Ruft DrawCircle auf
                DrawCircle(p+new Vector2(11,-9),1.8f,Ochre,true,-1,true);  // ↳ Ruft DrawCircle auf
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung night
            DrawCircle(p,11,Ochre,true,-1,true);  // ↳ Ruft DrawCircle auf
            for(int i=0;i<8;i++){  // ↳ Wiederholt den Schritt, solange i<8
                var d=Vector2.Right.Rotated(Mathf.Tau*i/8);  // ↳ Initialisiert d mit Vector2.Right.Rotated(Mathf.Tau*i/8)
                DrawLine(p+d*15,p+d*20,Ochre,2.6f,true);  // ↳ Ruft DrawLine auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Sun
        if(kind=="sun"){Sun(at);return;}  // ↳ Führt den Zweig aus, wenn kind=="sun"
        if(kind=="cloud")Sun(at+new Vector2(5,-3));  // ↳ Ruft Sun mit at+new Vector2(5,-3) auf, falls kind=="cloud"
        Vector2 centre=at+new Vector2(0,kind=="cloud"?7:-3);  // ↳ Initialisiert centre mit at+new Vector2(0,kind=="cloud"?7:-3)
        DrawCircle(centre+new Vector2(-11,1),7,Milk,true,-1,true);  // ↳ Ruft DrawCircle auf
        DrawCircle(centre+new Vector2(-1,-5),11,Milk,true,-1,true);  // ↳ Ruft DrawCircle auf
        DrawCircle(centre+new Vector2(10,0),8,Milk,true,-1,true);  // ↳ Ruft DrawCircle auf
        DrawLine(centre+new Vector2(-11,3),centre+new Vector2(10,3),Milk,10,true);  // ↳ Ruft DrawLine auf
        if(kind=="mist"){  // ↳ Führt den Zweig aus, wenn kind=="mist"
            for(int i=0;i<2;i++)DrawLine(at+new Vector2(-14+6*i,10+i*6),at+new Vector2(11+4*i,10+i*6),Sub,2.3f,true);  // ↳ Wiederholt den Schritt, solange i<2
        }else if(kind is "rain" or "snow"){  // ↳ Ende von Bedingung kind=="mist"
            for(int i=-1;i<=1;i++){  // ↳ Wiederholt den Schritt, solange i<=1
                var p=at+new Vector2(10*i,11);  // ↳ Initialisiert p mit at+new Vector2(10*i,11)
                if(kind=="snow")DrawCircle(p,2.7f,Ice,true,-1,true);  // ↳ Ruft DrawCircle auf, falls kind=="snow"
                else DrawLine(p,p+new Vector2(-3,6),Ice,2.6f,true);  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung kind is "rain" or "snow"
    }  // ↳ Ende von SkyIcon
}  // ↳ Ende von Hud
