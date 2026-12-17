using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    void Refuse(string name,string why)=>throw new InvalidOperationException($"Weltmenü {name} · {why}");
    IEnumerable<(Rect2 bounds,string label,bool allowed,string? tip)> MenuParts=>hints.Skip(menuFirst).Take(menuEnd-menuFirst);
    // Inside the frame, with every control inside the card and nothing drawn over it afterwards.
    void AuditFrame(string name){
        if(!new Rect2(Vector2.Zero,ScreenSize).Encloses(worldMenu)||worldMenu.Size.Y<120)Refuse(name,"liegt nicht im Bild "+worldMenu);
        var inside=MenuParts.ToList();
        foreach(var part in inside)if(!worldMenu.Grow(1).Encloses(part.bounds))Refuse(name,part.label+" ragt aus der Karte");
        for(int i=0;i<inside.Count;i++)for(int j=i+1;j<inside.Count;j++)
            if(inside[i].bounds.Grow(-1).Intersects(inside[j].bounds.Grow(-1)))Refuse(name,inside[i].label+" überdeckt "+inside[j].label);
        var core=worldMenu.Grow(-3);
        foreach(var later in hints.Skip(menuEnd))if(later.bounds.Intersects(core))Refuse(name,"wird von "+later.label+" überdeckt");
        foreach(var card in dead.Skip(menuCard+1))if(card.Intersects(core))Refuse(name,"wird von einer späteren Karte überdeckt "+card);
    }
    internal Vector2 MenuPoint(string label)=>MenuParts.Single(h=>h.label==label).bounds.GetCenter();
    internal Vector2? Spot(string label)=>hits.Where(h=>h.label==label).Select(h=>(Vector2?)h.rect.GetCenter()).LastOrDefault();
    // On the menu card, but on none of its controls.
    internal bool MenuBlank(Vector2 p)=>worldMenu.HasPoint(p)&&!MenuParts.Any(h=>h.bounds.HasPoint(p));
    internal bool CardAt(Vector2 p)=>dead.Any(r=>r.HasPoint(p));
    internal bool Concealed(string label)=>hidden.Contains(label);
    // Exact probes through the world and plates that stayed labels because of the garden centre, since the last reset.
    internal (int Probes,int Plates) Racked(bool reset=false){
        var tally=(rackProbes,rackPlates);
        if(reset)rackProbes=rackPlates=0;
        return tally;
    }
    // The drawn menu must be the catalogue, row by row, inside the frame and without overlaps.
    internal void AuditWorldMenu(IReadOnlyList<WorldAction> expected,string name){
        AuditFrame(name);
        var inside=MenuParts.ToList();
        foreach(var a in expected){
            var rows=inside.Where(h=>h.label==a.Label).ToList();
            if(rows.Count!=1)Refuse(name,$"{a.Label} steht {rows.Count}-mal im Menü");
            if(rows[0].allowed!=a.Ready)Refuse(name,a.Label+" ist anders gesperrt als im Katalog");
            if(rows[0].tip!=HandTip(a))Refuse(name,a.Label+" nennt einen anderen Text");
            if(a.Ready!=hits.Any(h=>h.label==a.Label&&h.rect==rows[0].bounds))Refuse(name,a.Label+" hat keine passende Klickfläche");
        }
        foreach(var part in new[]{"Details öffnen","Hierher zoomen","Objekthilfe","×"})
            if(inside.Count(h=>h.label==part)!=1)Refuse(name,part+" fehlt");
        if(inside.Count!=expected.Count+4+inside.Count(h=>h.label is "Markt besuchen" or "Fachmarkt und Abholung" or "Verkauf vorbereiten" or "Fischerei öffnen"
            or "Bewässerung planen" or "Hühner versorgen" or "Einkochen" or "Vorräte ansehen" or "Saatgut auswählen" or "Arbeitsplan öffnen" or WellLink or CrossLink))
            Refuse(name,"enthält unbekannte Schaltflächen");
    }
    // The inspector button of a handgriff. A tool of the same name, such as "Ernten", keeps its own role.
    internal bool? DeedReady(string control){
        for(int i=faces.Count-1;i>=0;i--)
            if(faces[i].Id==control&&faces[i].Role!=FaceRole.Tool)return (faces[i].Mode&(FaceMode.Disabled|FaceMode.Locked))==0;
        return null;
    }
    internal void AuditPerson(string name,params string[] controls){
        AuditFrame(name);
        var inside=MenuParts.ToList();
        foreach(var part in controls.Append("×"))
            if(inside.Count(h=>h.label==part)!=1)Refuse(name,part+" fehlt");
    }
}

public partial class Main
{
    void Mouse(Vector2 p,MouseButton button=MouseButton.Left){MouseAt(p,true,button);MouseAt(p,false,button);}
    double Clock=>V.F.Day*1440d+V.F.Minutes;
    // Direct work on world objects with real pointer input: menu rows from the catalogue,
    // locked rows with their reason, markers, people and the break on the terrace.
    IEnumerable<int> WorldChecks(){
        phase="Welt";
        // Apply after window creation, like the farm view check, so every format is the requested one.
        if(OS.GetCmdlineUserArgs().FirstOrDefault(s=>s.StartsWith("--tal-format=")) is {} requested){
            var parts=requested[13..].Split('x');
            var format=new Vector2I(int.Parse(parts[0]),int.Parse(parts[1]));
            Must(format.X is >=1280 and <=4096&&format.Y is >=720 and <=2160,"Prüfformat");
            GetWindow().Borderless=true;
            GetWindow().Size=format;
            for(int i=0;i<4;i++)yield return 0;
            Must(GetWindow().Size==format,"Fenster "+GetWindow().Size+" statt "+format);
        }
        var desk=Desk;
        Desk=new();
        LoadWorld(Example());Open("");
        World.Follow=false;World.Focus(WorldView.Locate(V.Home),30);World.Pitch=.9f;World.Yaw=0;World.Camera(V,0,true);
        yield return 0;yield return 0;
        var size=GetViewport().GetVisibleRect().Size;
        var before=ValleyStore.Encode(V);
        int objects=0,rows=0,locked=0;
        // Stretching keeps 16:9 windows at 1600 × 900 logical pixels. Ultrawide and narrow windows
        // widen or heighten that area. The dummy display measures all three without a renderer.
        var window=GetWindow();
        var (heldSize,heldAspect)=(window.ContentScaleSize,window.ContentScaleAspect);
        Vector2I[] areas=DisplayServer.GetName()=="headless"?[new(1600,900),new(2150,900),new(1600,1280)]:[Vector2I.Zero];
        var measured=new List<string>();
        foreach(var area in areas){
            if(area!=Vector2I.Zero){
                window.ContentScaleSize=area;window.ContentScaleAspect=Window.ContentScaleAspectEnum.Keep;
                yield return 0;yield return 0;
                Must(GetViewport().GetVisibleRect().Size==(Vector2)area,"Messfläche "+area);
            }
            size=GetViewport().GetVisibleRect().Size;
            measured.Add($"{size.X:0} × {size.Y:0}");
            objects=rows=locked=0;
            foreach(var b in V.S.Sites.GroupBy(s=>(s.Kind,s.Owner==0)).Select(g=>g.First()).ToList()){
                phase=$"Weltmenü {b.Kind} auf {size.X:0} × {size.Y:0}";
                // Rendered runs only need one position. The headless check covers the edges.
                foreach(var corner in pictures?[size*.5f]:new[]{new Vector2(8,40),size-new Vector2(8,8),size*.5f}){
                    Context(b,corner);yield return 0;
                    var expected=V.ActionsAt(b.Id,Crop,Density);
                    Must(Panel=="context"&&Target==b&&expected.Count>0,"Menü öffnet nicht");
                    Ui.AuditWorldMenu(expected,b.Kind+" "+b.Id);
                    if(corner==size*.5f){objects++;rows+=expected.Count;locked+=expected.Count(a=>!a.Ready);}
                }
                Open("");yield return 0;
            }
        }
        if(areas[0]!=Vector2I.Zero){
            window.ContentScaleSize=heldSize;window.ContentScaleAspect=heldAspect;
            yield return 0;yield return 0;
            size=GetViewport().GetVisibleRect().Size;
        }
        // Larger text, a smaller HUD and high contrast keep every control inside the card.
        foreach(var prefs in new[]{new Desk{Text=120},new Desk{HudSize=80,Contrast=true,Still=true}}){
            Desk=prefs;
            foreach(var b in V.S.Sites.GroupBy(s=>(s.Kind,s.Owner==0)).Select(g=>g.First()).ToList()){
                phase=$"Weltmenü {b.Kind} bei Schrift {prefs.Text} und HUD {prefs.HudSize}";
                Context(b,size-new Vector2(8,8));yield return 0;
                Ui.AuditWorldMenu(V.ActionsAt(b.Id,Crop,Density),b.Kind+" "+b.Id);
                if(pictures)break;
            }
            Open("");yield return 0;
        }
        Desk=new();
        Must(ValleyStore.Encode(V).AsSpan().SequenceEqual(before),"Das Menü hat den Spielstand verändert");
        Must(objects>=14&&locked>=6&&rows>locked*2,$"Zu wenig geprüft · {objects} Objekte, {rows} Zeilen, {locked} gesperrt");

        phase="Gesperrter Handgriff";
        var bed=V.S.Sites.First(s=>s.Owner==0&&s.Kind=="bed"&&V.F.Find(s.Id) is {Crop.Length:>0});
        World.Focus(WorldView.Locate(bed),16);World.Camera(V,0,true);yield return 0;yield return 0;
        var point=World.Eye.UnprojectPosition(World.OnGround(WorldView.Locate(bed)));
        Mouse(point,MouseButton.Right);yield return 0;
        Must(Panel=="context"&&Target==bed,"Rechtsklick auf das Beet");
        var feed=V.ActionsAt(bed.Id,Crop,Density).Single(a=>a.Key=="feed");
        Must(!feed.Ready&&feed.Reason.Contains("Kompost"),"Düngen ohne Kompost");
        Shot("welt-beet");
        Mouse(Ui.MenuPoint(feed.Label));yield return 0;
        Must(Ui.Explaining&&Panel=="context","Sperrgrund öffnet die Erklärung");
        Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;
        Must(!Ui.Explaining&&Panel=="context"&&Target==bed&&V.Player.Jobs.Count==0,"Rückkehr zum Menü ohne Auftrag");
        Open("");yield return 0;

        phase="Trinken am Brunnen";
        Context(V.Well,size*.5f);yield return 0;
        var drink=V.ActionsAt(V.Well.Id,Crop,Density).Single(a=>a.Key=="drink");
        double thirst=V.S.Body.Thirst,start=Clock;
        decimal well=V.S.Water.Well;
        Must(drink.Ready&&thirst>60,"Trinken ist möglich");
        Shot("welt-brunnen");
        Mouse(Ui.MenuPoint(drink.Label));yield return 0;
        Must(Panel==""&&V.Player.Jobs.Count>0&&!NoteFailed,"Klick startet den Handgriff und schließt das Menü");
        Drain();yield return 0;
        Must(V.S.Body.Thirst<thirst-40&&V.S.Water.Well<well&&Math.Abs(Clock-start-drink.Minutes)<1,
            $"Trinken · Durst {thirst:0} → {V.S.Body.Thirst:0} · {Clock-start:0.0} statt {drink.Minutes:0.0} min");
        GD.Print($"OK WELTMENÜ · Flächen {string.Join(", ",measured)} · {objects} Objektarten, {rows} Handgriffe, davon {locked} gesperrt mit Grund · drei Bildlagen, große Schrift, kleines HUD · Rechtsklick, Erklärung, Trinken in {drink.Minutes:0.0} min");

        phase="Weltmarke";
        var tree=V.S.Trees.First(t=>t.Fruit>0);
        var trunk=V.By(tree.Id)!;
        int fruit=tree.Fruit,stock=V.Stock;
        World.Focus(WorldView.Locate(trunk),17);World.Pitch=.8f;World.Camera(V,0,true);yield return 0;yield return 0;
        Shot("welt-marke");
        string apples=$"Welt pick {trunk.Id}";
        Must(Ui.HasAction(apples),"Apfelmarke ist keine Schaltfläche");
        // Far from the garden centre no plate asks the world what lies behind it.
        Ui.Racked(true);yield return 0;yield return 0;
        Must(Ui.HasAction(apples)&&Ui.Racked().Probes==0,$"Hofbild ohne Regalprobe · {Ui.Racked().Probes} Proben");
        // A card above the marker takes the click. First the menu, then the navigation of the farm view.
        var markPoint=Ui.Spot(apples)!.Value;
        Context(trunk,markPoint+new Vector2(-150,0));yield return 0;yield return 0;
        Must(Ui.MenuBlank(markPoint)&&!Ui.HasAction(apples),"Menü liegt über der Apfelmarke");
        Mouse(markPoint);yield return 0;
        Must(Panel=="context"&&Selected==trunk.Id&&V.Player.Jobs.Count==0&&tree.Fruit==fruit,"Klick auf die Menükarte erreicht die Marke darunter nicht");
        Open("");yield return 0;yield return 0;
        Must(Ui.HasAction(apples),"Marke nach dem Schließen wieder bedienbar");
        // With a tool in hand the plate is only a label. The click belongs to the tool.
        SwitchTool("weed");yield return 0;yield return 0;
        Must(!Ui.HasAction(apples)&&!Ui.Covered(markPoint),"Marke bleibt mit Werkzeug ein Schild · "+Ui.Blocker(markPoint));
        SwitchTool("look");yield return 0;yield return 0;
        Must(Ui.HasAction(apples),"Marke im Auswahlmodus wieder bedienbar");
        // The plate hangs 24 pixels above its anchor, which floats above the crown.
        var navPoint=new Vector2(130,300);
        Must(Ui.CardAt(navPoint)&&World.Ground(navPoint+new Vector2(0,24),Hud.AppleMark) is not null,"Navigation an der erwarteten Stelle");
        var aside=WorldView.Locate(trunk)-World.Ground(navPoint+new Vector2(0,24),Hud.AppleMark)!.Value;
        World.Focus(World.Target+aside with{Y=0},17);World.Pitch=.8f;World.Camera(V,0,true);
        for(int i=0;i<3;i++)yield return 0;
        Must(tree.Fruit==fruit&&Ui.Concealed(apples)&&!Ui.HasAction(apples),"Marke unter der Navigation ist nicht bedienbar");
        World.Focus(WorldView.Locate(trunk),17);World.Pitch=.8f;World.Camera(V,0,true);
        for(int i=0;i<3;i++)yield return 0;
        Must(Ui.HasAction(apples)&&!Ui.Concealed(apples),"Marke im freien Bild wieder bedienbar");
        Hit($"Welt pick {trunk.Id}");yield return 0;
        Must(Panel==""&&Selected==0&&V.Player.Jobs.Any(j=>j.Tool=="pick"&&j.Id==trunk.Id)&&!NoteFailed,"Marke startet das Pflücken");
        Drain();yield return 0;yield return 0;
        Must(tree.Fruit==0&&V.Stock==stock+fruit&&!Ui.HasAction($"Welt pick {trunk.Id}"),"Äpfel im Lager, Marke verschwunden");
        GD.Print($"OK WELTMARKE · Menükarte und Navigation decken die Marke ab, mit Werkzeug bleibt sie ein Schild · {fruit} Äpfel über die Marke am Baum gepflückt · Lager {stock} → {V.Stock}");

        phase="Person";
        var me=World.Actor(V.Player);
        World.Follow=false;World.Focus(WorldView.Locate(V.Player),9);World.Pitch=.62f;World.Camera(V,0,true);
        yield return 0;yield return 0;
        Must(me.Visible,"Figur sichtbar");
        var chest=World.Eye.UnprojectPosition(me.GlobalPosition+Vector3.Up*1.15f);
        var boots=World.Eye.UnprojectPosition(me.GlobalPosition+Vector3.Up*.04f);
        Must(World.PickPerson(V,chest)==V.Player&&World.PickPerson(V,boots)==null,"Körper wählt die Person, Füße den Boden");
        Mouse(chest,MouseButton.Right);yield return 0;
        Must(Panel=="context"&&Met==V.Player&&Target==null,"Rechtsklick auf die Figur");
        Ui.AuditPerson("Hofleitung","Person folgen","Person nah","Person ausruhen","Person Arbeitsplan");
        Shot("welt-person");
        Hit("Person folgen");yield return 0;
        Must(Panel==""&&World.Follow&&World.Tracking(V.Player),"Folgen");
        World.Follow=false;World.Focus(WorldView.Locate(V.Player),9);World.Pitch=.62f;World.Camera(V,0,true);
        yield return 0;yield return 0;
        chest=World.Eye.UnprojectPosition(me.GlobalPosition+Vector3.Up*1.15f);
        Mouse(chest);yield return 0;
        Must(Panel=="context"&&Met==V.Player,"Linksklick auf die Figur");
        Hit("Person ausruhen");yield return 0;
        Must(Panel=="day","Ausruhen aus der Karte");
        Open("");yield return 0;
        World.Distance=24;World.Camera(V,0,true);yield return 0;yield return 0;
        var plateAt=Ui.Spot("Person 0");
        SwitchTool("weed");yield return 0;yield return 0;
        Must(plateAt is {} label&&!Ui.HasAction("Person 0")&&!Ui.Covered(label),"Namensschild bleibt mit Werkzeug ein Schild");
        SwitchTool("look");yield return 0;yield return 0;
        Hit("Person 0");yield return 0;
        Must(Panel=="context"&&Met==V.Player,"Namensschild öffnet die Karte");
        Open("");yield return 0;
        // Next to the garden centre the plate stays a label whenever the hall or its yard lies behind it.
        phase="Namensschild am Fachmarkt";
        var homeAt=V.Player.At;
        var outside=V.Hall.World(35,1);
        Must(outside.Inside&&!V.Hall.Contains(outside),"Platz vor dem Fachmarkt");
        V.Player.At=outside;
        int labels=0,controls=0;
        for(int turn=0;turn<4;turn++){
            World.Focus(WorldView.Locate(V.Player),24);World.Pitch=.62f;World.Yaw=turn*Mathf.Pi/2;World.Camera(V,0,true);
            yield return 0;
            Ui.Racked(true);
            yield return 0;yield return 0;
            var centre=World.Eye.UnprojectPosition(World.OnGround(Person.Drawn(V,V.Player)+Vector3.Up*2.08f))+new Vector2(0,-24);
            bool behind=ToCell(centre) is {} under&&V.Hall.Contains(under);
            bool control=Ui.HasAction("Person 0");
            Must(!(behind&&control),"Namensschild über dem Fachmarkt bleibt Beschriftung · Blick "+turn);
            Must(control||Ui.Racked().Plates>0,"Namensschild abseits des Fachmarkts ist bedienbar · Blick "+turn);
            if(control)controls++;else labels++;
        }
        Must(labels>0&&controls>0,$"Namensschild am Fachmarkt · {labels} Beschriftungen, {controls} Schaltflächen");
        V.Player.At=homeAt;
        World.Focus(WorldView.Locate(V.Player),9);World.Pitch=.62f;World.Yaw=0;World.Camera(V,0,true);
        yield return 0;yield return 0;
        phase="Person";
        var neighbour=V.Buyers.First();
        Meet(neighbour,size*.5f);yield return 0;
        Ui.AuditPerson(neighbour.Name,"Person folgen","Person nah","Person Wohnhaus","Person Dorfhandel");
        Hit("Person Wohnhaus");yield return 0;
        Must(Panel=="info"&&Target?.Owner==neighbour.Id,"Wohnhaus aus der Karte");
        Open("");yield return 0;
        GD.Print($"OK PERSONEN · Figur per Rechts- und Linksklick, Namensschild nur im Auswahlmodus, am Fachmarkt aus vier Blickrichtungen {labels}-mal Beschriftung und {controls}-mal Schaltfläche, Folgen, Ausruhen und Wohnhaus von {neighbour.Name}");

        phase="Pause";
        var terrace=V.S.Sites.First(s=>s.Owner==0&&s.Kind=="terrace");
        Context(terrace,size*.5f);yield return 0;
        var pause=V.ActionsAt(terrace.Id,Crop,Density).Single(a=>a.Key=="sit");
        double tired=V.S.Body.Fatigue;start=Clock;
        Must(pause.Ready&&pause.Primary&&tired>20,"Pause ist möglich");
        Mouse(Ui.MenuPoint(pause.Label));yield return 0;
        Must(Panel==""&&V.Player.Jobs.LastOrDefault()?.Tool=="sit","Pause geplant");
        for(int i=0;i<4000&&!(V.Player.Action=="sit"&&V.Player.Work>=Valley.Length(V.Player.Jobs[0])*.5);i++)V.Advance(.05);
        Must(V.Player.Action=="sit","Sitzplatz erreicht");
        World.Focus(WorldView.Locate(terrace),6.5f);World.Pitch=.42f;World.Yaw=Mathf.DegToRad(-terrace.Degrees)+.5f;World.Camera(V,0,true);
        for(int i=0;i<24;i++)yield return 0;
        float deckTop=World.Rise((float)terrace.X,(float)terrace.Z)+Architecture.TerraceTable.Y;
        var frame=new Basis(Vector3.Up,Mathf.DegToRad(-terrace.Degrees));
        var table=WorldView.Locate(terrace)+frame*new Vector3(Architecture.TerraceTable.X,0,Architecture.TerraceTable.Z);
        var toTable=(table-me.Position) with{Y=0};
        float hip=me.Position.Y+me.HipHeight;
        Must(me.Seated&&terrace.Has(new(Mathf.FloorToInt(me.Position.X),Mathf.FloorToInt(me.Position.Z))),"Figur sitzt auf der Terrasse");
        Must(Math.Abs(hip-(deckTop+Architecture.TerraceSeatTop+.085f))<.02f,$"Hüfte auf Sitzhöhe · {hip-deckTop:0.000} m über dem Pflaster");
        for(int i=0;i<2;i++)Must(Math.Abs(me.BootSole(i).Y-deckTop)<.025f,$"Stiefel {i} steht auf dem Pflaster · {me.BootSole(i).Y-deckTop:0.000} m");
        Must(toTable.Length() is >.6f and <1&&me.Basis.Z.Dot(toTable.Normalized())>.97f,"Blick zum Tisch");
        Shot("welt-pause");
        // The close-up, following and the name plate stay with the seated figure, not with the entrance.
        var seated=me.Position with{Y=0};
        World.CloseUp(V.Player);World.Camera(V,0,true);yield return 0;yield return 0;
        var frameSize=GetViewport().GetVisibleRect().Size;
        var middle=World.Eye.UnprojectPosition(me.GlobalPosition+Vector3.Up*.8f);
        Must(World.InCloseUp&&(World.Target with{Y=0}).DistanceTo(seated)<.03f&&Math.Abs(middle.X-frameSize.X/2)<frameSize.X*.08f,
            $"Nahansicht zeigt die sitzende Figur · {middle.X:0} von {frameSize.X:0}");
        Shot("welt-pause-nah");
        World.StopCloseUp();World.Track(V.Player);World.Distance=24;World.Camera(V,0,true);yield return 0;yield return 0;
        var head=World.Eye.UnprojectPosition(me.GlobalPosition+Vector3.Up*2.08f);
        Must((World.Target with{Y=0}).DistanceTo(seated)<.03f&&Ui.Spot("Person 0") is {} plate&&Math.Abs(plate.X-head.X)<6,
            "Verfolgung und Namensschild bleiben bei der sitzenden Figur");
        World.Follow=false;World.Focus(WorldView.Locate(terrace),6.5f);World.Camera(V,0,true);
        Drain();
        for(int i=0;i<16;i++)yield return 0;
        Must(!me.Seated&&me.SeatShare==0&&V.Player.At==terrace.Door,"Figur steht wieder am Zugang");
        Must(V.S.Body.Fatigue<tired-5&&Math.Abs(Clock-start-pause.Minutes)<1,
            $"Pause · Müdigkeit {tired:0.0} → {V.S.Body.Fatigue:0.0} · {Clock-start:0.0} statt {pause.Minutes:0.0} min");
        GD.Print($"OK PAUSE · Sitzplatz der Gartenterrasse · Hüfte {hip-deckTop:0.00} m über dem Pflaster, Stiefel auf dem Pflaster, Blick zum Tisch, Nahansicht und Namensschild am Stuhl · Müdigkeit {tired:0} → {V.S.Body.Fatigue:0} % in {Clock-start:0} min");

        phase="Fenster am Objekt";
        // The well leads to the water delivery of the drought chain.
        Open("");yield return 0;
        Context(V.Well,size*.5f);yield return 0;yield return 0;
        Must(Ui.HasAction(Hud.WellLink),"Wasserlieferung am Brunnen");
        Ui.AuditWorldMenu(V.ActionsAt(V.Well.Id,Crop,Density),"Brunnen mit Wasserlieferung");
        Hit(Hud.WellLink);yield return 0;
        Must(Panel=="help"&&Ui.HasAction("Zum Wasserbuch"),"Brunnen öffnet die Wasserlieferung");
        Open("");yield return 0;
        // Peas flower one night before they are ripe. Only an own flowering bed that is not pollinated
        // yet leads to the cross, in the menu and in the details alike. The beds grow by real orders
        // and nights, so every state is one a game can reach and a save can hold.
        var nursery=Valley.Create(263);nursery.F.Money=600;
        LoadWorld(nursery);yield return 0;
        void Work(Result r){Must(r.Ok,r.Message);Drain();}
        void GrowDay(){
            foreach(var t in V.F.Tiles.Where(t=>t.Crop!=""&&!t.Ready)){
                var c=V.By(t.Id)!.At;
                if(t.Weed)Work(V.Order("weed",c));
                if(V.S.Water.Can+V.S.Water.Well>0&&V.S.Water.Need(t)>0)Work(V.Order("water",c));
            }
            var night=V.Finish();Must(night.Ok,night.Message);
        }
        int offered=0,withheld=0;
        IEnumerable<int> Pod(int bed,bool open,string state){
            Open("");yield return 0;
            var row=V.By(bed)!;
            Must(V.CanMother(V.F.Find(bed)!).Ok==open&&Ui.CrossOpen(row)==open,"Regel der Kreuzung · "+state);
            Context(row,size*.5f);yield return 0;yield return 0;
            Must(Ui.HasAction(Hud.CrossLink)==open,(open?"Kreuzung fehlt im Menü · ":"Kreuzung steht im Menü · ")+state);
            Ui.AuditWorldMenu(V.ActionsAt(bed,Crop,Density),"Erbsenbeet · "+state);
            Open("");yield return 0;
            Inspect(bed,false);yield return 0;yield return 0;
            Must(Panel=="info"&&Ui.HasAction(Hud.CrossLink)==open,"Details und Menü sind sich uneins · "+state);
            Open("");yield return 0;
            if(open)offered++;else withheld++;
        }
        int days=Valley.Content.Goods["pea"].Days;
        Cell first=new(-2,0),second=new(0,0);
        Tile At(Cell c)=>V.F.Find(V.At(c)!.Id)!;
        foreach(var c in new[]{first,second})Work(V.Order("hoe",c));
        Work(V.Buy("pea",2));
        Work(V.Order("sow",first,"pea",0));
        int plot=At(first).Id;
        for(int i=0;i<days+4&&At(first).Age<days-2;i++)GrowDay();
        Must(At(first).Age==days-2,"Tag vor der Blüte");
        foreach(var f in Pod(plot,false,"Tag vor der Blüte"))yield return f;
        GrowDay();
        Must(V.InBloom(At(first)),"Blühtag der Erbse");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        foreach(var f in Pod(plot,true,"Blühtag nach dem Laden"))yield return f;
        Context(V.By(plot)!,size*.5f);yield return 0;yield return 0;
        Hit(Hud.CrossLink);yield return 0;
        var bank=Ui.SeedBankView;
        Must(Panel=="seedbank"&&bank.Crop=="pea"&&bank.Tab==3&&bank.Mother==plot,"Saatgutbank mit dem Beet als Mutter");
        Open("");yield return 0;
        GrowDay();
        Must(At(first).Ready,"Reife der Erbse");
        foreach(var f in Pod(plot,false,"reifes Beet"))yield return f;
        // Own seed gives the second line a cross needs. The quicker parent is sown later, so both flower on one day.
        for(int i=0;i<3&&At(first).Ripening<2;i++)GrowDay();
        // The bed card saves the seed through the handgriff of the menu: same reason, forecast and order.
        var saving=V.ActionsAt(plot,Crop,Density).Single(a=>a.Key=="save_seed");
        Inspect(plot,false);yield return 0;yield return 0;
        Must(saving.Ready&&Ui.DeedReady("Saat gewinnen")==true&&Ui.BriefOf("Saat gewinnen") is {} seedBrief&&seedBrief.Effect==saving.Effect
            &&Ui.ControlTip("Saat gewinnen").EndsWith(Hud.HandTip(saving),StringComparison.Ordinal),"Saat gewinnen wie im Menü · "+saving.Effect);
        Hit("Saat gewinnen");yield return 0;
        Must(V.Player.Jobs.Count==1&&V.Player.Jobs[0] is {Tool:"save_seed"} seedJob&&seedJob.Id==plot,"Saatauftrag aus dem Inspektor · "+V.Message);
        Drain();Open("");yield return 0;
        var line=V.SeedLines("pea").Single();
        int lead=Genome.Head(line.Score(Trait.Pace),false);
        void SowOwn(){Must(V.ChooseSeed("pea",line.Id).Ok,"Eigene Saat wählen");Work(V.Order("sow",first,"pea",0));}
        void SowTrade(){Must(V.ChooseSeed("pea",0).Ok,"Handelssaat wählen");Work(V.Order("sow",second,"pea",0));}
        if(lead>0){SowTrade();GrowDay();SowOwn();}
        else if(lead<0){SowOwn();GrowDay();SowTrade();}
        else{SowOwn();SowTrade();}
        plot=At(first).Id;
        int donor=At(second).Id;
        Must(V.StrainOf(At(first)).Id==line.Id&&V.StrainOf(At(second)).Trade,"Eigene Linie und Handelssaat");
        for(int i=0;i<days+4&&!V.InBloom(At(first));i++)GrowDay();
        Must(V.InBloom(At(first))&&V.InBloom(At(second)),"Beide Eltern blühen am selben Tag");
        foreach(var f in Pod(plot,true,"Mutter am Blühtag"))yield return f;
        Work(V.Cross(first,donor));
        Must(V.PollenOf(At(first))!=null&&V.InBloom(At(first)),"Blüten bestäubt");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        foreach(var f in Pod(plot,false,"bestäubtes Beet nach dem Laden"))yield return f;
        foreach(var f in Pod(donor,true,"Pollenspender am Blühtag"))yield return f;
        Desk=desk;
        GD.Print($"OK OBJEKTFENSTER · Brunnen führt zur Wasserlieferung · Erbsenbeet führt am Blühtag zur Kreuzung in der Saatgutbank, mit dem Beet als Mutter · ",
            $"{offered} Zustände mit und {withheld} ohne Zeile (vor der Blüte, reif, bestäubt), in Details und Menü gleich · Saat gewinnen im Inspektor mit Grund, Wirkung und Auftrag wie im Menü · ",
            "Speichern und Laden am Blühtag und nach der Bestäubung");

        // Employees on duty are figures of the farm like everyone else. The body opens their card, the card
        // leads to the camera, the close-up and the staff window, and the end of the shift closes it again.
        phase="Angestellte";
        var team=Valley.Create(263);team.F.Money=600;
        LoadWorld(team);Open("");yield return 0;
        foreach(var c in new Cell[]{new(0,0),new(2,0),new(4,0),new(6,0)}){Work(V.Order("hoe",c));Work(V.Order("sow",c,"radish",0));}
        Must(V.F.Minutes<480,"Vier Beete vor acht Uhr");
        Must(V.Engage("tomke",Contract.Aushilfe).Ok&&V.BookShift("tomke",V.F.Day,480,120).Ok,"Aushilfe mit Schicht");
        var hand=V.Employee("tomke")!;
        for(int i=0;i<9000&&!(hand.OnDuty&&hand.Body.Next==null&&hand.Body.Work>0);i++)V.Advance(.1);
        Must(hand.OnDuty&&hand.Body.Jobs.Count>0&&hand.Body.Next==null,"Aushilfe arbeitet am Beet");
        IEnumerable<int> Frame(){
            World.Follow=false;World.Focus(WorldView.Locate(hand.Body),9);World.Pitch=.62f;World.Yaw=0;World.Camera(V,0,true);
            yield return 0;yield return 0;
        }
        // The middle of the body, where the pick runs along the figure from hip to head.
        Vector2 Torso(Person f)=>World.Eye.UnprojectPosition(f.GlobalPosition+Vector3.Up*((.45f+f.HeadHeight+.14f)/2));
        foreach(var f in Frame())yield return f;
        var figure=World.CrewFigure("tomke")!;
        Must(figure.Visible,"Figur der Aushilfe sichtbar");
        var torso=Torso(figure);
        var soles=World.Eye.UnprojectPosition(figure.GlobalPosition+Vector3.Up*.04f);
        Must(World.PickPerson(V,torso)==hand.Body&&World.PickPerson(V,soles)!=hand.Body,"Körper wählt die Aushilfe, Füße den Boden");
        Mouse(torso,MouseButton.Right);yield return 0;
        Must(Panel=="context"&&Met==hand.Body&&Target==null,"Rechtsklick auf die Aushilfe");
        Must(Ui.HasAction("Person Stopp"),"Laufende Aufträge lassen sich stoppen");
        Ui.AuditPerson("Aushilfe","Person folgen","Person nah","Person Personal","Person Aufgaben","Person Stopp");
        Shot("welt-personal");
        Hit("Person folgen");yield return 0;yield return 0;
        Must(Panel==""&&World.Follow&&World.Tracking(hand.Body),"Folgen");
        Must(new Vector2(World.Target.X-(float)hand.Body.X,World.Target.Z-(float)hand.Body.Z).Length()<.05f,"Kamera bei der Aushilfe");
        Mouse(Torso(figure));yield return 0;
        Must(Panel=="context"&&Met==hand.Body,"Linksklick auf die Aushilfe");
        Hit("Person nah");yield return 0;yield return 0;
        Must(World.InCloseUp&&World.Tracking(hand.Body),"Nahansicht der Aushilfe");
        foreach(var f in Frame())yield return f;
        foreach(var (control,tab) in new[]{("Person Personal",0),("Person Aufgaben",1)}){
            Mouse(Torso(figure));yield return 0;
            Must(Met==hand.Body,"Karte für "+control);
            Hit(control);yield return 0;
            Must(Panel=="staff"&&Ui.StaffView.Tab==tab&&Ui.StaffView.Person=="tomke",control+" öffnet das Personal");
            Open("");yield return 0;
        }
        Mouse(Torso(figure));yield return 0;
        int held=hand.Body.Jobs.Count(j=>Valley.StaffTools.Contains(j.Tool));
        Hit("Person Stopp");yield return 0;
        Must(Panel==""&&!hand.Auto&&!hand.Body.Jobs.Any(j=>Valley.StaffTools.Contains(j.Tool))&&V.Message.Contains("gestoppt"),$"{held} Aufträge gestoppt");
        // After loading, the figure is built again and answers the same way.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;
        hand=V.Employee("tomke")!;
        foreach(var f in Frame())yield return f;
        figure=World.CrewFigure("tomke")!;
        Mouse(Torso(figure),MouseButton.Right);yield return 0;
        Must(Panel=="context"&&Met==hand.Body&&!Ui.HasAction("Person Stopp"),"Karte nach dem Laden ohne Aufträge");
        Ui.AuditPerson("Aushilfe nach dem Laden","Person folgen","Person nah","Person Personal","Person Aufgaben");
        // An own order changes hands from the card, by the same rule as in the staff window.
        Paused=true;
        var dry=V.OpenStaffTasks().First(t=>t.Tool=="water"&&t.Holder=="");
        Must(V.Order("water",V.By(dry.Site)!.At).Ok,"Eigener Gießauftrag");
        yield return 0;
        Must(Met==hand.Body&&Ui.HasAction("Person übergeben"),"Karte bietet den eigenen Auftrag an");
        Ui.AuditPerson("Aushilfe mit eigenem Auftrag im Plan","Person folgen","Person nah","Person Personal","Person Aufgaben","Person übergeben");
        Hit("Person übergeben");yield return 0;
        Must(Met==hand.Body&&hand.Body.Jobs.Any(j=>j.Tool=="water"&&j.Id==dry.Site)&&!V.Player.Jobs.Any(j=>j.Id==dry.Site)&&V.Message.Contains("übergeben"),"Auftrag an die Aushilfe übergeben · "+V.Message);
        Must(Ui.HasAction("Person Stopp")&&!Ui.HasAction("Person übergeben"),"Karte zeigt den übernommenen Auftrag");
        Ui.AuditPerson("Aushilfe mit übergebenem Auftrag","Person folgen","Person nah","Person Personal","Person Aufgaben","Person Stopp");
        // The order waits at its bed on the plate of the employee, and the badge leads to her tasks.
        Open("");
        World.Focus(WorldView.Locate(V.By(dry.Site)!),12);World.Camera(V,0,true);yield return 0;yield return 0;
        string badge="Plan tomke 1";
        Must(Ui.HasAction(badge)&&Ui.TipFor(badge).StartsWith(hand.Name+"   ·   1. ")&&!Ui.HasAction("Plan 1"),"Marke der Aushilfe am Beet · "+Ui.TipFor(badge));
        var above=World.Eye.UnprojectPosition(World.OnGround(WorldView.Locate(V.By(dry.Site)!)+Vector3.Up*1.25f));
        Must(Ui.Spot(badge) is {} mark&&mark.DistanceTo(above)<2,"Marke der Aushilfe über dem Beet");
        Hit(badge);yield return 0;
        Must(Panel=="staff"&&Ui.StaffView.Tab==1&&Ui.StaffView.Person=="tomke","Marke öffnet die Aufgaben der Aushilfe");
        Open("");yield return 0;
        foreach(var f in Frame())yield return f;
        Mouse(Torso(figure),MouseButton.Right);yield return 0;
        Must(Panel=="context"&&Met==hand.Body,"Karte nach der Marke");
        Paused=false;
        Hit("Person folgen");yield return 0;
        Meet(hand.Body,size*.5f);yield return 0;
        Must(Met==hand.Body&&World.Tracking(hand.Body),"Karte und Kamera bis zum Schichtende");
        for(int i=0;i<9000&&hand.OnDuty;i++)V.Advance(.1);
        yield return 0;yield return 0;
        Must(!hand.OnDuty&&Panel==""&&!World.Follow&&!World.CrewShown("tomke"),"Schichtende schließt die Karte und löst die Kamera");
        Open("");yield return 0;
        GD.Print("OK ANGESTELLTE · Körper der Aushilfe per Rechts- und Linksklick, Füße bleiben Boden · Karte mit Auftrag, Schicht, Motivation und Zufriedenheit · ",
            $"Folgen, Nahansicht, Personal, Aufgaben und {held} {(held==1?"Auftrag":"Aufträge")} gestoppt · nach dem Laden wieder anklickbar, eigener Gießauftrag aus der Karte übergeben und mit ihrer Marke am Beet · Schichtende schließt die Karte und löst die Kamera");

        // Planned work at its place: a numbered badge at every object of the own plan, the order at hand first.
        phase="Geplante Arbeiten";
        var plan=Valley.Create(263);plan.F.Money=600;
        LoadWorld(plan);Open("");yield return 0;
        Cell sowA=new(0,0),sowB=new(3,0),fresh=new(6,0);
        Work(V.Order("hoe",sowA));Work(V.Order("hoe",sowB));Work(V.Order("sow",sowA,"radish"));Work(V.Buy("compost"));
        World.Follow=false;World.Focus(new(3,0,1),16);World.Pitch=.9f;World.Yaw=0;World.Camera(V,0,true);
        yield return 0;yield return 0;
        Must(!Ui.HasAction("Plan 1"),"Ohne Plan keine Marke");
        int bedA=V.At(sowA)!.Id;
        foreach(var (tool,cell,key) in new[]{("water",sowA,""),("hoe",fresh,""),("sow",sowB,"radish"),("feed",sowA,"")}){
            var order=V.Order(tool,cell,key);Must(order.Ok,"Geplant "+tool+" · "+order.Message);
        }
        yield return 0;yield return 0;
        var queue=V.Player.Jobs.ToList();
        int places=queue.Select(j=>j.Id!=0&&V.By(j.Id)!=null?"s"+j.Id:j.Tool=="hoe"?"h"+j.Goal:null).Where(k=>k!=null).Distinct().Count();
        int badges=Enumerable.Range(1,queue.Count).Count(n=>Ui.HasAction("Plan "+n));
        int shared=queue.FindIndex(j=>j.Id==bedA)+1;
        Must(places>=3&&badges==places,$"Eine Marke je Ort · {badges} Marken an {places} Orten für {queue.Count} Aufträge");
        Must(Ui.TipFor("Plan 1").StartsWith("1. ")&&Ui.TipFor("Plan "+shared).Contains(shared+". Gießen")&&Ui.TipFor("Plan "+shared).Contains(". Düngen"),
            "Gießen und Düngen am selben Beet in einer Marke · "+Ui.TipFor("Plan "+shared));
        var over=World.Eye.UnprojectPosition(World.OnGround(WorldView.Locate(V.By(bedA)!)+Vector3.Up*1.25f));
        Must(Ui.Spot("Plan "+shared) is {} spot&&spot.DistanceTo(over)<2,"Marke über dem Beet");
        Shot("welt-plan");
        // Seen flat along the row from afar, the badges of the three places would cover each other.
        // Each later badge moves to the right of an earlier one and keeps the height of its place.
        World.Focus(new(4,0,1),58);World.Pitch=.27f;World.Yaw=MathF.PI/2;World.Camera(V,0,true);yield return 0;yield return 0;
        var row=Ui.Faces.Where(f=>f.Id.StartsWith("Plan ",StringComparison.Ordinal)).ToList();
        int nudged=0,level=0,crossed=0;
        foreach(var f in row){
            var j=queue[int.Parse(f.Id[5..])-1];
            var ground=j.Id!=0&&V.By(j.Id) is {} at?WorldView.Locate(at):new Vector3(j.Goal.X+1,0,j.Goal.Z+1);
            var anchor=World.Eye.UnprojectPosition(World.OnGround(ground+Vector3.Up*1.25f));
            var centre=f.Bounds.GetCenter();
            if(Math.Abs(centre.Y-anchor.Y)<1&&centre.X>=anchor.X-1)level++;
            if(centre.X>anchor.X+2)nudged++;
            foreach(var g in row)if(g.Id!=f.Id&&g.Bounds.Intersects(f.Bounds))crossed++;
        }
        Must(row.Count==places&&level==places&&crossed==0&&nudged>=1,
            $"Marken nebeneinander · {row.Count} von {places} Marken, {level} auf Höhe ihres Orts, {nudged} verschoben, {crossed/2} Überdeckungen");
        World.Focus(new(3,0,1),16);World.Pitch=.9f;World.Yaw=0;World.Camera(V,0,true);yield return 0;yield return 0;
        SwitchTool("weed");yield return 0;yield return 0;
        Must(!Ui.HasAction("Plan 1"),"Mit Werkzeug bleibt die Marke Beschriftung");
        SwitchTool("look");yield return 0;yield return 0;
        Hit("Plan 2");yield return 0;
        Must(Panel=="jobs","Marke öffnet den Arbeitsplan");
        Open("");yield return 0;
        Drain();yield return 0;yield return 0;
        Must(V.Player.Jobs.Count==0&&!Ui.HasAction("Plan 1")&&V.F.Find(bedA)!.Crop=="radish","Nach der Arbeit keine Marke");
        Open("");yield return 0;
        GD.Print($"OK GEPLANTE ARBEITEN · {queue.Count} Aufträge an {places} Orten als nummerierte Marken, Gießen und Düngen am selben Beet teilen eine Marke · ",
            $"Marke über dem Beet, aus der Ferne {nudged} von {places} Marken zur Seite gerückt statt verdeckt, mit Werkzeug Beschriftung, Klick öffnet den Arbeitsplan · nach der Arbeit verschwunden");

        // The inspector runs the handgriffe of the menu: same entry, availability, reason and forecast.
        phase="Inspektor";
        LoadWorld(Example());Open("");yield return 0;
        Paused=true;
        // The show garden has a coop but no kitchen. Building waits for the running work and takes the
        // first free place on the farm, searched in rings around the yard. A new kitchen has no finished jar yet.
        Drain();
        V.F.Money+=200;
        bool built=false;
        for(int ring=0;ring<=30&&!built;ring++)
            for(int x=-ring;x<=ring&&!built;x++)
                for(int z=-ring;z<=ring&&!built;z++)
                    built=Math.Max(Math.Abs(x),Math.Abs(z))==ring&&V.Build("kitchen",new(x,z)).Ok;
        Must(built&&V.S.Workshops.Count>0,"Einkochküche im Schaugarten");
        string Control(WorldAction a)=>a.Key switch{"pick"=>"Pflücken","valve"=>"Regenzulauf","switch"=>"Leuchtenschalter",
            "water"=>"Beet gießen","save_seed"=>"Saat gewinnen",_=>a.Label};
        string[] Offered(Site b)=>b.Kind switch{
            "bed" or "glass"=>V.F.Find(b.Id) is {Crop.Length:>0} t?t.Ready?t.Ripening==2&&Valley.SeedCrop(t.Crop)?["harvest","save_seed"]:["harvest"]
                :t.Weed?["weed"]:["water"]:[],
            "apple"=>["roots","pick"],"well"=>["fill"],"pump"=>["store","valve"],"lamp"=>["switch"],
            "coop"=>["hen_collect","hen_feed","hen_water","hen_care"],"kitchen"=>["jar"],_=>[]};
        var kinds=new List<string>();
        int deeds=0,barred=0,watered=0,counselled=0;
        (int site,string control)? ready=null;
        var free=new List<(int site,string key)>();
        foreach(var b in V.S.Sites.Where(s=>s.Owner==0&&Offered(s).Length>0).GroupBy(s=>(s.Kind,Offered(s)[0])).Select(g=>g.First()).ToList()){
            Inspect(b.Id,false);yield return 0;
            Must(Panel=="info"&&Target?.Id==b.Id,"Inspektor für "+b.Kind);
            var entries=V.ActionsAt(b.Id,Crop,Density);
            foreach(var key in Offered(b)){
                var act=entries.Single(a=>a.Key==key);
                string control=Control(act);
                Must(Ui.DeedReady(control)==act.Ready,$"{b.Kind} · {control} wie im Menü {(act.Ready?"frei":"gesperrt")}");
                Must(Ui.BriefOf(control) is {} told&&(act.Ready?told.Effect==(act.Effect==""?null:act.Effect)&&told.Block==null&&told.Cost!=null:told.Block==act.Reason),
                    $"{b.Kind} · {control} · Wirkung oder Sperrgrund wie im Menü");
                deeds++;
                if(!act.Ready)barred++;
                else{
                    free.Add((b.Id,key));
                    if(key!="switch"&&key!="valve")ready??=(b.Id,control);
                }
            }
            // One main action per card: the highlighted step of the menu, or the window when nothing is due.
            if(Offered(b) is ["water"]){
                var main=Ui.Faces.Where(f=>f.Role==FaceRole.Primary&&f.Id is "Beet gießen" or "Pflanzenrat").Select(f=>f.Id).ToList();
                string want=entries.Single(a=>a.Key=="water").Primary?"Beet gießen":"Pflanzenrat";
                Must(main.Count==1&&main[0]==want,$"{b.Kind} · Haupthandlung {string.Join(" / ",main)} statt {want}");
                if(want=="Beet gießen")watered++;else counselled++;
            }
            if(b.Kind is "coop" or "kitchen"){
                string opener=b.Kind=="coop"?"Stall öffnen":"Küche öffnen";
                var own=Offered(b).Select(k=>Control(entries.Single(a=>a.Key==k))).Append(opener).ToHashSet();
                var main=Ui.Faces.Where(f=>f.Role==FaceRole.Primary&&own.Contains(f.Id)).Select(f=>f.Id).ToList();
                string want=entries.FirstOrDefault(a=>a.Primary&&Offered(b).Contains(a.Key)) is {} due?Control(due):opener;
                Must(main.Count==1&&main[0]==want,$"{b.Kind} · Haupthandlung {string.Join(" / ",main)} statt {want}");
            }
            string kind=b.Kind switch{"bed"=>"Beet","glass"=>"Gewächshaus","apple"=>"Apfelbaum","well"=>"Brunnen","pump"=>"Regenstation","lamp"=>"Leuchte",
                "coop"=>"Hühnerstall","kitchen"=>"Einkochküche",_=>b.Kind};
            if(!kinds.Contains(kind))kinds.Add(kind);
            Open("");yield return 0;
        }
        Must(kinds.Count>=7&&kinds.Contains("Hühnerstall")&&kinds.Contains("Einkochküche")&&kinds.Contains("Gewächshaus")&&deeds>=13&&barred>=2&&ready!=null,
            $"Zu wenig geprüft · {deeds} Handgriffe, {barred} gesperrt, {string.Join(", ",kinds)}");
        // A click in the inspector plans the order of the menu row. Behind other work the message names
        // its step in the work plan, the number on its badge.
        var earlier=free.First(p=>p.site!=ready!.Value.site);
        Must(V.Perform(earlier.site,earlier.key,Crop,Density).Ok,"Vorheriger Auftrag "+earlier.key);
        Inspect(ready!.Value.site,false);yield return 0;
        int planned=V.Player.Jobs.Count;
        Hit(ready.Value.control);yield return 0;
        Must(Panel=="info"&&V.Player.Jobs.Count==planned+1&&V.Player.Jobs[^1].Id==ready.Value.site,"Auftrag aus dem Inspektor · "+V.Message);
        Must(V.Message.EndsWith($"   ·   Schritt {planned+1} im Arbeitsplan",StringComparison.Ordinal),"Rückmeldung nennt den Schritt im Arbeitsplan · "+V.Message);
        // After a night the hens wait for water: the highlighted step of the menu becomes the main action of the card.
        Drain();
        Must(V.Finish().Ok,"Tagesabschluss");
        var coop=V.S.Sites.First(s=>s.Owner==0&&s.Kind=="coop");
        Inspect(coop.Id,false);yield return 0;
        var morning=V.ActionsAt(coop.Id,Crop,Density);
        string care=morning.FirstOrDefault(a=>a.Primary&&Offered(coop).Contains(a.Key))?.Label??"";
        var mains=Ui.Faces.Where(f=>f.Role==FaceRole.Primary&&(f.Id=="Stall öffnen"||morning.Any(a=>a.Label==f.Id))).Select(f=>f.Id).ToList();
        Must(care!=""&&mains.Count==1&&mains[0]==care,$"Hühnerstall am Morgen · Haupthandlung {string.Join(" / ",mains)} statt {care}");
        // A bed that dried out overnight: watering from the menu leads its card, the advice window stays the second way.
        Open("");yield return 0;
        var thirsty=V.S.Sites.FirstOrDefault(s=>s.Owner==0&&Offered(s) is ["water"]&&V.ActionsAt(s.Id,Crop,Density).Any(a=>a.Key=="water"&&a.Primary));
        Must(thirsty!=null,"Trockenes Beet am Morgen");
        Inspect(thirsty!.Id,false);yield return 0;
        var dryMains=Ui.Faces.Where(f=>f.Role==FaceRole.Primary&&f.Id is "Beet gießen" or "Pflanzenrat").Select(f=>f.Id).ToList();
        Must(dryMains.Count==1&&dryMains[0]=="Beet gießen"&&Ui.DeedReady("Pflanzenrat")==true,$"Trockenes Beet · Haupthandlung {string.Join(" / ",dryMains)} statt Beet gießen");
        int poured=V.Player.Jobs.Count;
        Hit("Beet gießen");yield return 0;
        Must(V.Player.Jobs.Count==poured+1&&V.Player.Jobs[^1] is {Tool:"water"} pour&&pour.Id==thirsty.Id,"Gießauftrag aus dem Inspektor · "+V.Message);
        watered++;
        Paused=false;
        Open("");yield return 0;
        GD.Print($"OK INSPEKTOR · {deeds} Handgriffe an {kinds.Count} Objektarten ({string.Join(", ",kinds)}) aus dem Katalog des Rechtsklickmenüs · ",
            $"{barred} gesperrt mit demselben Grund, die übrigen mit Wirkung, Dauer und Weg · am feuchten Beet führt der Pflanzenrat ({counselled}), am trockenen Gießen ({watered}) · ",
            $"{ready.Value.control} aus dem Inspektor als Schritt {planned+1} im Arbeitsplan bestätigt · ",
            $"am Morgen ist {care} die Haupthandlung am Hühnerstall, sonst das Fenster");
    }
}
