using Godot;  // ↳ Modelle, Zeiger und Tasten.
using Bloom;  // ↳ Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um das Einrichten.
{  // ↳ Beginn von Main
    // Einrichten im Spiel (BP-021.36 Katalog, BP-021.28 Aufstellen). Geprüft werden alle 143 Stücke als 3D-Modell innerhalb ihrer
    // Standfläche und unter der Decke und jedes Material aller 1052 Varianten. Danach die Bedienung im Reiter „Einrichten“: Einstieg
    // am Eigenheim auch bei 120 % Schrift, Seiten, Preisfolge und Filter des Katalogs, der Prüffall „Spüle in der Küche suchen,
    // Variante wählen, aufstellen, Kasse und Laden“, zwei gleiche Werkbänke mit der zur Wand gedrehten, Name, Drehen und Hingehen,
    // das abgehobene Dach über der Figur, Umsetzen, Umfärben, Entf und Strg + Z, ein Bild mit Umschalt, Rechtsklick und Esc,
    // Hofsuche und F1. Am Ende gelten die Bedienregeln.
    IEnumerable<int> FurnishChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Einrichten";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ein frischer Hof am Morgen des ersten Tags.

        // 1 · Jedes Stück baut sich, bleibt 8 cm innerhalb seiner Standfläche, über dem Boden und unter der Decke.
        int surfaces=0;var wrong=new List<string>();  // ↳ Zählt Teilnetze und sammelt Ausreißer.
        foreach(var piece in FurnitureCatalog.Pieces){  // ↳ In Katalogreihenfolge.
            var mesh=Architecture.LoosePiece(FurnitureCatalog.Code(piece,piece.Shades[0]));surfaces+=mesh.GetSurfaceCount();  // ↳ Erste Variante, die Form hängt nicht am Farbton.
            var box=mesh.GetAabb();float hx=piece.Width*.5f-(Architecture.KitchenRun.Contains(piece.Form)?0:.08f)+.005f,hz=piece.Depth*.5f-.08f+.005f;  // ↳ Küchenzeilen reichen seitlich bis an den Zellrand, nach hinten bis zur Wand, 5 mm Rechenspiel.
            bool fits=box.Position.X>=-hx&&box.End.X<=hx&&box.Position.Z>=-hz&&box.End.Z<=hz&&box.Position.Y>=.015f&&box.End.Y<=Architecture.HomeWall+.005f&&box.Size.Y>.005f;  // ↳ Innerhalb der Standfläche, auf dem Boden und unter der Decke.
            if(piece.Mount==FurnitureMount.Ceiling)fits&=box.End.Y>=Architecture.HomeWall-.01f;  // ↳ Deckenstücke hängen an der Decke.
            if(piece.Hangs)fits&=box.Position.Z<=-hz+.04f;  // ↳ Wand- und Fensterstücke hängen höchstens 3,5 cm vor der Wand.
            if(!fits)wrong.Add($"{piece.Id} {box.Position.X:0.00}…{box.End.X:0.00} · {box.Position.Y:0.00}…{box.End.Y:0.00} · {box.Position.Z:0.00}…{box.End.Z:0.00}");  // ↳ Lage des Ausreißers.
            if(mesh.GetSurfaceCount()==0)wrong.Add(piece.Id+" ohne Netz");  // ↳ Jede Form zeichnet etwas.
        }  // ↳ Ende der Stücke.
        Must(wrong.Count==0,"Möbelformen außerhalb ihrer Standfläche\n"+string.Join("\n",wrong));  // ↳ Keine Form ragt in Wand, Decke oder Nachbarzelle.
        int variants=0;var finishes=new HashSet<Material>();  // ↳ Zählt Varianten und sammelt die verschiedenen Materialien.
        foreach(var piece in FurnitureCatalog.Pieces)foreach(var shade in piece.Shades){finishes.Add(Architecture.FurnitureMaterial(piece,shade.Id));variants++;}  // ↳ Jede Variante findet ihr Material.
        foreach(var finish in finishes.OfType<ShaderMaterial>())  // ↳ Holz, Stoff, Lack, Leder und Metall.
            Must(finish.Shader.GetShaderUniformList().Any(u=>u.AsGodotDictionary()["name"].AsString()=="rough"),"Möbelmaterial übersetzt · "+finish.ResourceName);  // ↳ Ein Übersetzungsfehler liefert keine Parameter.
        string forms=$"{FurnitureCatalog.Pieces.Length} Stücke mit {surfaces} Teilnetzen in ihrer Standfläche · {variants} Varianten mit {finishes.Count} Materialien";  // ↳ Ergebnis der Formprobe.

        // 2 · Haus aus der Kernprobe: Wohnraum 4 × 3 m, Küche 3 × 3 m, Haustür im Süden, Innentür, Küchenfenster im Norden.
        V.F.Money=5000;int issues=Ui.FaceIssues.Count;  // ↳ Geld für die Möbel, Befunde der Bedienregeln vor dieser Probe.
        static HousePlan TwoRooms(Cell a)=>HousePlan.Empty.WithRoom(a,a.Offset(3,2)).WithRoom(a.Offset(4,0),a.Offset(6,2))  // ↳ Wohnraum und Küche.
            .WithOpening(new(a.X+1,a.Z+3,true),HouseOpening.Door).WithOpening(new(a.X+4,a.Z+1,false),HouseOpening.Door).WithOpening(new(a.X+5,a.Z,true),HouseOpening.Window);  // ↳ Haustür, Innentür und Küchenfenster.
        var door=V.Home.Door;Cell? lot=null;  // ↳ Suche vom Landhaus aus.
        foreach(var c in from x in Enumerable.Range(-HouseRim,2*HouseRim-8) from z in Enumerable.Range(-HouseRim,2*HouseRim-5)  // ↳ Jede Lage mit Platz für beide Räume.
                orderby Math.Abs(x-door.X)+Math.Abs(z-door.Z),z,x select new Cell(x,z))  // ↳ Die nächste Lage zuerst.
            if(V.QuoteHome(TwoRooms(c)).Ok){lot=c;break;}  // ↳ Baubar.
        Must(lot!=null,"Kein Bauplatz für das Eigenheim");var a=lot!.Value;  // ↳ Nordwestecke des Wohnraums.
        var house=TwoRooms(a);Must(V.BuildHome(house,V.QuoteHome(house)).Ok,"Leeres Haus gebaut");int home=V.OwnHouse!.Id;  // ↳ Den Bau mit der Maus prüft die Hausbauprobe.
        Vector2 At(float x,float z)=>World.Eye.UnprojectPosition(World.OnGround(new(x,0,z)));  // ↳ Bildpunkt eines Hofpunkts.
        void Click(Vector2 p,bool shift=false){  // ↳ Drücken und Loslassen wie mit der Maus, auf Wunsch mit gehaltener Umschalttaste.
            Must(!Ui.Covered(p),$"Zeiger verdeckt {p}");MouseAt(p);  // ↳ Der Punkt liegt auf der Karte.
            QaInput=true;try{_Input(new InputEventMouseButton{Position=p,ButtonIndex=MouseButton.Left,Pressed=false,ShiftPressed=shift});}finally{QaInput=false;}  // ↳ Loslassen mit oder ohne Umschalt.
        }  // ↳ Ende von Click
        void Aim(float x,float z){var p=At(x,z);Must(!Ui.Covered(p),$"Ziel verdeckt {p}");AimHouse(p);}  // ↳ Zeiger über einem Hofpunkt, gilt bis zum nächsten Bild.
        void Overhead(){World.Focus(new(a.X+7,0,a.Z+1.5f),16);World.Pitch=1.53f;World.Yaw=0;World.Camera(V,0,true);}  // ↳ Steil von oben, das Haus links vom Fenster.
        void Type(string id,string text){var field=Ui.Widget<LineEdit>(id);field.GrabFocus();field.Text=text;field.EmitSignal(LineEdit.SignalName.TextChanged,text);}  // ↳ Tippt in ein Eingabefeld.
        static int Pos((string Id,string Name)[] list,string id)=>Array.FindIndex(list,x=>x.Id==id)+1;  // ↳ Stelle in einer Filterliste hinter „alle“.
        static int Tone(FurniturePiece p,string id)=>Array.FindIndex(p.Shades,s=>s.Id==id);  // ↳ Stelle einer Farbe in der Liste.
        int Pieces(string id)=>HouseDraft.Furniture.Count(i=>i.Kind.Id==id);  // ↳ Zahl gleicher Stücke im Entwurf.

        // 3 · Am Eigenheim „Einrichten“ neben „Zentrieren“, auch bei größter Schrift. Der Reiter beginnt mit leerer Hand.
        Inspect(home,false);yield return 0;yield return 0;  // ↳ Karte des Eigenheims.
        Must(Ui.HasAction("Haus einrichten")&&Ui.HasAction("Haus umbauen")&&Ui.HasAction("Kamera zentrieren"),"Einrichten am Eigenheim");  // ↳ Beide Wege in den Hausbau.
        int text=Desk.Text;Desk.Text=120;yield return 0;int regions=Ui.AuditPremium();Desk.Text=text;yield return 0;  // ↳ Ohne Überlagerung bei 120 %.
        Hit("Haus einrichten");yield return 0;yield return 0;  // ↳ Öffnet den Hausbau im Reiter „Einrichten“.
        Must(Panel==HouseTool&&Tool==HouseTool&&HouseFurnish&&FurnishHand==null&&FurnishPick==0,"Reiter Einrichten offen");  // ↳ Leere Hand, nichts gewählt.
        Must(Ui.HasAction("Reiter Bauen")&&Ui.HasAction("Reiter Einrichten")&&Ui.HasAction("Zum Bauen")&&!Ui.HasAction("Raum"),"Reiter statt Werkzeuge");  // ↳ Die Werkzeuge stehen im Reiter „Bauen“.
        Must(Ui.Locked("Haus bauen")&&Ui.TipFor("Haus bauen")=="Der Entwurf entspricht dem gebauten Haus."&&Ui.Locked("Verwerfen"),"Ohne Änderung gesperrt · "+Ui.TipFor("Haus bauen"));  // ↳ Nichts zu buchen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Leerer Reiter.
        Hit("Reiter Bauen");yield return 0;Must(!HouseFurnish&&Ui.HasAction("Raum")&&Ui.HasAction("Wandhöhe"),"Reiter Bauen");regions+=Ui.AuditPremium();  // ↳ Werkzeuge unter den Reitern.
        Hit("Reiter Einrichten");yield return 0;Must(HouseFurnish,"Zurück zum Einrichten");  // ↳ Und zurück.

        // 4 · Katalog: vier Stücke je Seite, Preis auf- und absteigend, Raum- und Zweckfilter wie die Suche im Kern.
        var all=FurnitureCatalog.Pieces;  // ↳ Alle Stücke in Katalogreihenfolge.
        Must(FurnishList.Length==all.Length&&Ui.HasAction("Stück "+all[0].Name)&&Ui.HasAction("Stück "+all[3].Name)&&!Ui.HasAction("Stück "+all[4].Name)&&Ui.Locked("Möbel zurück"),"Erste Seite");  // ↳ Vier Zeilen.
        Hit("Möbel weiter");yield return 0;Must(FurnishPage==1&&Ui.HasAction("Stück "+all[4].Name),"Zweite Seite");  // ↳ Blättern.
        Choose("einrichten.ordnung",1);yield return 0;  // ↳ Preis aufsteigend.
        Must(FurnishPage==0&&FurnishList[0].Price==all.Min(p=>p.Price)&&FurnishList.Zip(FurnishList.Skip(1)).All(p=>p.First.Price<=p.Second.Price),"Preis aufsteigend");  // ↳ Neue Folge beginnt vorn.
        Choose("einrichten.ordnung",2);yield return 0;Must(FurnishList[0].Price==all.Max(p=>p.Price),"Preis absteigend");  // ↳ Teuerstes zuerst.
        int bath=Pos(FurnitureCatalog.Rooms,"bad"),wash=Pos(FurnitureCatalog.Uses,"waschen");  // ↳ Raum Bad, Zweck Waschen.
        Choose("einrichten.ordnung",0);Choose("einrichten.raum",bath);Choose("einrichten.zweck",wash);yield return 0;  // ↳ Beide Filter.
        Must(FurnishList.Length>0&&FurnishList.SequenceEqual(FurnitureCatalog.Search("",0,bath,wash,0))&&FurnishList.All(p=>p.Rooms.Contains("bad")&&p.Use=="waschen"),"Raum- und Zweckfilter");  // ↳ Wie im Kern.
        Choose("einrichten.raum",0);Choose("einrichten.zweck",0);yield return 0;  // ↳ Wieder alle.

        // 5 · Prüffall BP-021.36: in der Gruppe Küche nach „Spüle“ suchen, eine Variante wählen und aufstellen. Preis und Kasse
        // stimmen, und die Spüle steht nach dem Laden in derselben Variante. Vorher lehnt der Kern einen Platz ohne Wand ab.
        Type("einrichten.suche","Spüle");yield return 0;Choose("einrichten.gruppe",Pos(FurnitureCatalog.Groups,"kueche"));yield return 0;Ui.DismissEdit();  // ↳ Suchwort und Gruppe.
        Must(FurnishList.Length>0&&FurnishList[0].Id=="spuele"&&FurnishList.All(p=>p.Group=="kueche")&&Ui.HasAction("Stück Spüle"),"Spüle in der Küche · "+string.Join(", ",FurnishList.Select(p=>p.Name)));  // ↳ Erster Treffer.
        var sink=FurnishList[0];Hit("Stück Spüle");yield return 0;  // ↳ Nimmt die Spüle in die Hand.
        Must(FurnishHeld==FurnitureCatalog.Code(sink,sink.Shades[0])&&FurnishHand!=null,"Spüle in der Hand · "+FurnishHeld);  // ↳ Erste Variante.
        Choose("einrichten.farbe",Tone(sink,"salbei"));yield return 0;Must(FurnishHeld=="spuele.salbei","Variante Salbei · "+FurnishHeld);  // ↳ Farbe gewählt.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Karte mit Stück in der Hand.
        Overhead();yield return 0;  // ↳ Blick von oben.
        Aim(a.X+5.5f,a.Z+1.5f);  // ↳ Mitte der Küche ohne Wand im Rücken.
        Must(FurnishTarget?.At==a.Offset(5,1)&&FurnishTry.Reason=="Spüle: Der Wasseranschluss braucht eine Wand im Rücken."&&Ui.FurnishAdvice==FurnishTry.Reason,"Spüle ohne Wand · "+FurnishTry.Reason);  // ↳ Grund aus dem Kern.
        Click(At(a.X+5.5f,a.Z+1.5f));yield return 0;  // ↳ Klick trotzdem.
        Must(HouseDraft.Furniture.Count==0&&FurnishHeld=="spuele.salbei"&&Note=="Spüle: Der Wasseranschluss braucht eine Wand im Rücken.","Abgelehnt · "+Note);  // ↳ Nichts aufgestellt, die Spüle bleibt in der Hand.
        Aim(a.X+6.5f,a.Z+.5f);  // ↳ An der Nordwand der Küche.
        Must(FurnishTry.Reason==""&&Ui.FurnishAdvice=="Passt. Klicke zum Aufstellen.   Wasser an der Rückwand."&&HouseShown.Furniture.Count==1,"Spüle passt · "+Ui.FurnishAdvice);  // ↳ Vorschau im Entwurf.
        World.ShowHomeDraft(HouseShown,HouseShownView,HouseCut);Must(World.HomeDraftModel?.GetNodeOrNull<MeshInstance3D>("Einrichtung") is {Mesh:not null},"Spüle in der Vorschau");  // ↳ Das Stück steht schon im Bild.
        yield return 0;Shot("einrichtenhand");Click(At(a.X+6.5f,a.Z+.5f));yield return 0;  // ↳ Bildprobe mit der Spüle am Zeiger, dann aufstellen.
        Must(HouseDraft.Item(1) is {Piece:"spuele.salbei",Facing:0} placed&&placed.At==a.Offset(6,0)&&FurnishPick==1&&FurnishHand==null,"Spüle aufgestellt");  // ↳ Danach gewählt, die Hand ist leer.
        Must(Ui.PieceState(HouseDraft.Item(1)!)=="Neu","Neue Spüle im Kopf der Karte · "+Ui.PieceState(HouseDraft.Item(1)!));  // ↳ Noch nicht gekauft.
        var quote=HouseQuote;  // ↳ Voranschlag.
        Must(quote.Ok&&quote.Cost==sink.Price&&quote.Bill.Pieces==1&&!quote.Bill.Shell&&!Ui.Locked("Haus bauen"),$"Voranschlag Spüle · {quote.Reason} · {quote.Cost}");  // ↳ Genau der Katalogpreis.
        decimal money=V.F.Money,spent=V.F.Log.Expense.GetValueOrDefault("Hofausbau");  // ↳ Kasse und Hofausbau vorher.
        Hit("Haus bauen");yield return 0;yield return 0;  // ↳ Bestätigt die Einrichtung.
        Must(V.OwnHouse is {House:{} done}&&done.Item(1)?.Piece=="spuele.salbei"&&V.OwnHouse.Id==home&&V.F.Money==money-sink.Price&&V.F.Log.Expense.GetValueOrDefault("Hofausbau")==spent+sink.Price&&  // ↳ Kasse genau um den Preis kleiner.
            Note==$"Eingerichtet   ·   1 Stück im Haus   ·   −{Euro.Show(sink.Price)}","Spüle gekauft · "+Note);  // ↳ Meldung des Kerns.
        Must(!HouseChanged&&Ui.Locked("Haus bauen")&&FurnishPick==1,"Weiter einrichten");  // ↳ Kein zweiter Kauf, die Spüle bleibt gewählt.
        Must(Ui.PieceState(HouseDraft.Item(1)!)=="Im Haus","Gekaufte Spüle im Kopf der Karte · "+Ui.PieceState(HouseDraft.Item(1)!));  // ↳ Steht im gebauten Haus.
        Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Speichern und Laden.
        Must(V.OwnHouse?.House?.Item(1) is {Piece:"spuele.salbei"} again&&again.At==a.Offset(6,0)&&!V.Map.Free(a.Offset(6,0)),"Spüle nach dem Laden");  // ↳ Dieselbe Variante an derselben Stelle.
        World.Display(V,0,false);yield return 0;Must(World.HomeModel?.GetNodeOrNull<MeshInstance3D>("Einrichtung") is {Mesh:not null},"Spüle im gebauten Haus");  // ↳ Möbel im Hausmodell.

        // 6 · Hofsuche „Einrichten“ führt in den Reiter, F1 erklärt den Hausbau.
        Open("find");yield return 0;Type("global","Einrichten");yield return 0;  // ↳ Suchwort.
        Hit("Treffer Einrichten");yield return 0;yield return 0;Ui.DismissEdit();  // ↳ Wählt den Treffer.
        Must(Panel==HouseTool&&HouseFurnish&&HouseDraft.Item(1)!=null,"Hofsuche führt zum Einrichten");  // ↳ Entwurf beginnt beim gebauten Haus.
        KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic==HouseTool,"F1 beim Einrichten · "+Ui.GuideTopic);KeyPress(Key.Escape);yield return 0;  // ↳ Hilfe zum Hausbau.

        // 7 · Prüffall BP-021.28: zwei gleiche Werkbänke. Die zur Wand gedrehte bleibt als nicht erreichbar gekennzeichnet und
        // bekommt einen Namen. Nach dem Drehen arbeitet die Figur an ihrer freien Seite, das Stück zählt einmal, die andere bleibt nutzbar.
        Overhead();Type("einrichten.suche","Werkbank");yield return 0;Ui.DismissEdit();  // ↳ Suche über alle Gruppen.
        var bench=FurnitureCatalog.Find("werkbank")!;Must(FurnishList.Contains(bench)&&Ui.HasAction("Stück Werkbank"),"Werkbank gefunden · "+string.Join(", ",FurnishList.Select(p=>p.Name)));  // ↳ Treffer.
        Hit("Stück Werkbank");yield return 0;Must(FurnishFacing==0&&FurnishHeld=="werkbank.eiche","Werkbank zum Raum");  // ↳ Bedienseite nach Süden.
        Aim(a.X+.5f,a.Z+.5f);Must(FurnishTarget?.At==a.Offset(0,0)&&Ui.FurnishAdvice=="Passt. Klicke zum Aufstellen.","Erste Werkbank passt · "+Ui.FurnishAdvice);  // ↳ An der Nordwand des Wohnraums.
        Click(At(a.X+.5f,a.Z+.5f),true);yield return 0;  // ↳ Umschalt hält die Werkbank in der Hand.
        Must(HouseDraft.Item(2) is {Piece:"werkbank.eiche",Facing:0}&&FurnishHeld=="werkbank.eiche"&&FurnishPick==0,"Erste Werkbank, die Hand bleibt voll");  // ↳ Für die zweite.
        KeyPress(Key.R);KeyPress(Key.R);yield return 0;Must(FurnishFacing==2,"Zweimal R dreht zur Wand · "+FurnishFacing);  // ↳ Bedienseite nach Norden.
        Aim(a.X+2.5f,a.Z+.5f);  // ↳ Daneben an derselben Wand.
        Must(FurnishTarget?.At==a.Offset(2,0)&&FurnishTry.Reason==""&&Ui.FurnishAdvice=="Werkbank: Passt, ist dort aber nicht erreichbar. Drehe das Stück oder lass den Platz davor frei.","Zur Wand gedreht · "+Ui.FurnishAdvice);  // ↳ Passt, aber ohne Bedienseite.
        Click(At(a.X+2.5f,a.Z+.5f));yield return 0;  // ↳ Trotzdem aufstellen.
        Must(HouseDraft.Item(3) is {Facing:2} wall&&!HouseDraft.Reachable(wall)&&FurnishPick==3&&FurnishHand==null,"Zweite Werkbank zur Wand");  // ↳ Gewählt und rot umrandet.
        Must(Ui.Locked("Hingehen")&&Ui.TipFor("Hingehen")=="Erst nach dem Einrichten.","Hingehen erst nach dem Kauf · "+Ui.TipFor("Hingehen"));  // ↳ Nur gebaute Stücke.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Karte des gewählten Stücks.
        Hit("Name");yield return 0;Type("einrichten.name","Hobelplatz");yield return 0;  // ↳ Eigener Name.
        Desk.Text=120;yield return 0;regions+=Ui.AuditPremium();Desk.Text=text;yield return 0;  // ↳ Namensfeld bei größter Schrift.
        Hit("Benennen");yield return 0;  // ↳ Übernimmt den Namen.
        Must(HouseDraft.Item(3)?.Name=="Hobelplatz"&&HouseDraft.Item(2)?.Name==null&&FurnishNaming==null&&!Ui.Editing,"Nur die zweite benannt");  // ↳ Name am richtigen Stück.
        var pair=HouseQuote;money=V.F.Money;  // ↳ Zwei neue Werkbänke.
        Must(pair.Ok&&pair.Cost==2*bench.Price&&pair.Bill.Pieces==2,$"Voranschlag zwei Werkbänke · {pair.Reason} · {pair.Cost}");  // ↳ Der Name kostet nichts.
        Hit("Haus bauen");yield return 0;yield return 0;  // ↳ Kauf.
        Must(V.F.Money==money-2*bench.Price&&Note==$"Eingerichtet   ·   3 Stücke im Haus   ·   −{Euro.Show(2*bench.Price)}"&&FurnishPick==3,"Werkbänke gekauft · "+Note);  // ↳ Genau der Voranschlag.
        Must(V.VisitPiece(3).Message=="Hobelplatz ist nicht erreichbar. Drehe das Stück oder stelle den Platz davor frei."&&!V.Busy&&Ui.Locked("Hingehen")&&Ui.TipFor("Hingehen")=="Nicht erreichbar.","Zur Wand nicht erreichbar · "+Ui.TipFor("Hingehen"));  // ↳ Kein Gang.
        KeyPress(Key.Escape);yield return 0;Must(FurnishPick==0&&Panel==HouseTool,"Esc hebt die Wahl auf");  // ↳ Das Fenster bleibt offen.
        Click(At(a.X+3.5f,a.Z+.5f));yield return 0;Must(FurnishPick==3,"Klick wählt den Hobelplatz · "+FurnishPick);  // ↳ Auch an seiner zweiten Zelle.
        KeyPress(Key.R);yield return 0;KeyPress(Key.R);yield return 0;  // ↳ Zwei Vierteldrehungen am Platz.
        Must(HouseDraft.Item(3) is {Facing:0,Name:"Hobelplatz"} turned&&turned.At==a.Offset(2,0)&&HouseDraft.Reachable(turned)&&Pieces("werkbank")==2,"Hobelplatz zum Raum gedreht");  // ↳ Weiterhin zwei Werkbänke.
        var turn=HouseQuote;Must(turn.Ok&&turn.Cost==0&&turn.Bill.Moved==1&&turn.Bill.Pieces==0,$"Drehen kostenlos und einmal gezählt · {turn.Reason}");  // ↳ Ein Stück umgestellt.
        Hit("Haus bauen");yield return 0;yield return 0;Must(Note=="Eingerichtet   ·   3 Stücke im Haus"&&V.F.Money==money-2*bench.Price,"Gedreht · "+Note);  // ↳ Keine Buchung.
        Must(!Ui.Locked("Hingehen"),"Hingehen frei · "+Ui.TipFor("Hingehen"));Hit("Hingehen");yield return 0;Drain();yield return 0;  // ↳ Gang zur freien Seite.
        Must(V.Player.At==a.Offset(2,1),$"Figur am Hobelplatz · {V.Player.At}");  // ↳ Richtige Werkbank.
        Must(V.OwnHouse!.House!.Item(2) is {Name:null,Facing:0} first&&V.OwnHouse.House.UseSpot(first)==a.Offset(0,1),"Erste Werkbank unverändert");  // ↳ Name und Platz bleiben.
        Open("");World.Display(V,0,false);yield return 0;  // ↳ Fenster zu, gebautes Haus mit Möbeln.
        Must(World.HomeRoofLifted&&World.HomeModel?.GetNodeOrNull<MeshInstance3D>("Einrichtung") is {Mesh:not null},"Dach über der Figur abgehoben");  // ↳ Blick in die Räume.
        World.Focus(new(a.X+3.5f,0,a.Z+1.5f),11);World.Pitch=1.15f;World.Yaw=-.35f;World.Camera(V,0,true);yield return 0;Shot("eingerichtet");  // ↳ Bildprobe der Einrichtung von Süden.

        // 8 · Umsetzen, Umfärben und Einlagern mit Entf jeweils mit Strg + Z, ein Bild an der Wand mit Umschalt, Rechtsklick und Esc.
        Inspect(home,false);yield return 0;Hit("Haus einrichten");yield return 0;Overhead();yield return 0;  // ↳ Zurück in den Reiter.
        Click(At(a.X+.5f,a.Z+.5f));yield return 0;Must(FurnishPick==2,"Erste Werkbank gewählt · "+FurnishPick);  // ↳ Wahl auf der Karte.
        Hit("Umsetzen");yield return 0;Must(FurnishMoving==2&&FurnishHand?.Id==2,"Werkbank am Zeiger");  // ↳ Folgt dem Zeiger.
        KeyPress(Key.R);KeyPress(Key.R);Aim(a.X+4.5f,a.Z+2.5f);  // ↳ In die Küche, Bedienseite nach Norden.
        Must(FurnishTarget is {Facing:2} spot&&spot.At==a.Offset(4,2)&&Ui.FurnishAdvice=="Passt. Klicke zum Umsetzen.","Umsetzen in die Küche · "+Ui.FurnishAdvice);  // ↳ Passt.
        Click(At(a.X+4.5f,a.Z+2.5f));yield return 0;  // ↳ Neuer Platz.
        Must(HouseDraft.Item(2) is {Facing:2} moved&&moved.At==a.Offset(4,2)&&HouseDraft.Reachable(moved)&&FurnishMoving==0&&FurnishPick==2&&HouseQuote.Ok&&HouseQuote.Cost==0&&HouseQuote.Bill.Moved==1,"Umgesetzt · "+HouseQuote.Reason);  // ↳ Kostenlos.
        KeyPress(Key.Z,true);yield return 0;Must(HouseDraft.Item(2) is {Facing:0} home2&&home2.At==a.Offset(0,0)&&!HouseChanged,"Strg + Z setzt zurück");  // ↳ Wieder an der Nordwand.
        Click(At(a.X+6.5f,a.Z+.5f));yield return 0;Must(FurnishPick==1,"Spüle gewählt · "+FurnishPick);  // ↳ Wahl.
        Choose("einrichten.umfaerben",Tone(sink,"taubenblau"));yield return 0;  // ↳ Neue Farbe.
        Must(HouseDraft.Item(1)?.Piece=="spuele.taubenblau"&&HouseQuote.Ok&&HouseQuote.Cost==sink.Price&&HouseQuote.Bill.Pieces==1,"Umfärben kostet den Katalogpreis · "+HouseQuote.Cost);  // ↳ Neue Variante.
        KeyPress(Key.Z,true);yield return 0;Must(HouseDraft.Item(1)?.Piece=="spuele.salbei","Strg + Z färbt zurück");  // ↳ Wieder Salbei.
        Click(At(a.X+.5f,a.Z+.5f));yield return 0;KeyPress(Key.Delete);yield return 0;  // ↳ Erste Werkbank wählen und mit Entf einlagern.
        Must(HouseDraft.Item(2)==null&&HouseDraft.Stock(2)!=null&&FurnishPick==0&&HouseQuote.Ok&&HouseQuote.Cost==0&&HouseQuote.Refund==0&&HouseQuote.Bill.Stowed==1&&  // ↳ Kostenlos im Möbellager.
            Note=="Im Möbellager. Die Gruppe „Möbellager“ zeigt es wieder.","Entf lagert ein · "+HouseQuote.Reason+" · "+Note);  // ↳ Nennt den Rückweg.
        KeyPress(Key.Z,true);yield return 0;Must(HouseDraft.Item(2)!=null&&!HouseChanged,"Strg + Z holt sie zurück");  // ↳ Wieder da.
        Click(At(a.X+.5f,a.Z+.5f));yield return 0;Hit("Name");yield return 0;Type("einrichten.name","Werkbank am Fenster");yield return 0;  // ↳ Zweiter Name, diesmal mit der Eingabetaste.
        Ui.Widget<LineEdit>("einrichten.name").EmitSignal(LineEdit.SignalName.TextSubmitted,"Werkbank am Fenster");yield return 0;  // ↳ Eingabetaste im Namensfeld.
        Must(HouseDraft.Item(2)?.Name=="Werkbank am Fenster"&&FurnishNaming==null&&!Ui.Editing&&HouseQuote.Ok&&HouseQuote.Cost==0,"Eingabetaste übernimmt den Namen · "+HouseDraft.Item(2)?.Name);  // ↳ Wie „Benennen“, kostenlos.
        Must(Ui.PieceState(HouseDraft.Item(2)!)=="Geändert","Umbenannte Werkbank im Kopf der Karte · "+Ui.PieceState(HouseDraft.Item(2)!));  // ↳ Der Name gilt erst im Entwurf.
        KeyPress(Key.Z,true);yield return 0;Must(HouseDraft.Item(2)?.Name==null&&!HouseChanged,"Strg + Z nimmt den Namen zurück");  // ↳ Wieder der Katalogname.
        Must(Ui.PieceState(HouseDraft.Item(2)!)=="Im Haus","Werkbank nach Strg + Z wieder im Haus · "+Ui.PieceState(HouseDraft.Item(2)!));  // ↳ Wie gebaut.
        Type("einrichten.suche","Landschaftsbild");yield return 0;Ui.DismissEdit();Hit("Stück Landschaftsbild");yield return 0;  // ↳ Wandschmuck.
        Must(FurnishHigh&&HouseShownView==HouseView.Open,"Hohe Wände für Wandstücke");  // ↳ Wandstücke brauchen die ganze Wand.
        Aim(a.X+.2f,a.Z+1.5f);  // ↳ Innen an der Westwand.
        Must(FurnishTarget is {Facing:1} hook&&hook.At==a.Offset(0,1)&&FurnishTry.Reason=="","Bild an der Westwand · "+FurnishTry.Reason);  // ↳ Hängt an der Wand im Rücken.
        Click(At(a.X+.2f,a.Z+1.5f),true);yield return 0;  // ↳ Mit Umschalt.
        Must(Pieces("landschaftsbild")==1&&FurnishHeld!=null,"Bild hängt, die Hand bleibt voll");  // ↳ Für ein weiteres Bild.
        Click(At(a.X+.2f,a.Z+1.5f));yield return 0;  // ↳ Gleiche Wandseite.
        Must(Note=="Landschaftsbild: Hier hängt schon Landschaftsbild."&&Pieces("landschaftsbild")==1,"Ein Stück je Wandseite · "+Note);  // ↳ Grund aus dem Kern.
        MouseAt(At(a.X+3,a.Z+1.5f),true,MouseButton.Right);MouseAt(At(a.X+3,a.Z+1.5f),false,MouseButton.Right);yield return 0;  // ↳ Rechtsklick legt ab.
        Must(FurnishHeld==null&&Panel==HouseTool,"Rechtsklick legt das Bild ab");  // ↳ Das Fenster bleibt offen.
        Hit("Reiter Bauen");yield return 0;Must(HouseChanged&&Ui.HasAction("Raum"),"Bauen mit offener Einrichtung");regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Zeile „Einrichtung“ im Voranschlag.
        KeyPress(Key.Escape);yield return 0;Must(Panel==""&&Tool!=HouseTool,"Esc schließt danach das Fenster");  // ↳ Nichts mehr offen.

        // 9 · Prüffall BP-021.37: Hobelplatz einlagern, im Möbellager wiederfinden, in der Küche aufstellen und verkaufen.
        Inspect(home,false);yield return 0;Hit("Haus einrichten");yield return 0;Overhead();yield return 0;  // ↳ Zurück in den Reiter.
        Must(HouseChanged&&Note=="Dein Entwurf ist noch da. „Verwerfen“ setzt ihn auf das gebaute Haus zurück.","Entwurf mit dem Bild behalten · "+Note);  // ↳ Das Bild von vorhin ist noch Entwurf.
        Hit("Verwerfen");yield return 0;Must(!HouseChanged&&HouseDraft.Item(3)?.Name=="Hobelplatz","Verwerfen setzt auf das gebaute Haus zurück");  // ↳ Danach gilt das gebaute Haus.
        Type("einrichten.suche","");yield return 0;Ui.DismissEdit();  // ↳ Suchwort „Landschaftsbild“ löschen, das Lager filtert wie der Katalog.
        Click(At(a.X+3.5f,a.Z+.5f));yield return 0;Must(FurnishPick==3,"Hobelplatz gewählt · "+FurnishPick);  // ↳ Wahl auf der Karte.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Shot("einrichtenwahl");  // ↳ Karte mit vier Handgriffen in der ersten Reihe, Bildprobe.
        money=V.F.Money;Hit("Einlagern");yield return 0;  // ↳ Knopf statt Entf.
        Must(HouseDraft.Stock(3)?.Name=="Hobelplatz"&&HouseDraft.Item(3)==null&&FurnishPick==0&&HouseQuote.Ok&&HouseQuote.Cost==0&&HouseQuote.Bill.Stowed==1,"Hobelplatz eingelagert · "+HouseQuote.Reason);  // ↳ Name bleibt.
        Hit("Haus bauen");yield return 0;yield return 0;  // ↳ Bestätigt das Einlagern.
        Must(Note=="Eingerichtet   ·   2 Stücke im Haus"&&V.F.Money==money&&V.OwnHouse?.House?.Stock(3)!=null&&V.Map.Free(a.Offset(3,0)),"Eingelagert ohne Buchung · "+Note);  // ↳ Zellen frei, Kasse gleich.
        Choose("einrichten.gruppe",FurnishStore);yield return 0;  // ↳ Letzter Eintrag der Gruppenliste.
        Must(FurnishStoring&&FurnishStock.Length==1&&Ui.HasAction("Lager Hobelplatz 3"),"Möbellager in der Liste · "+FurnishStock.Length);  // ↳ Eingelagertes Stück mit eigenem Namen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Liste des Möbellagers.
        Hit("Lager Hobelplatz 3");yield return 0;Must(FurnishMoving==3&&FurnishHand?.Id==3&&Ui.HasAction("Verkaufen"),"Hobelplatz aus dem Lager in der Hand");  // ↳ Verkaufen steht in der Karte.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Shot("moebellager");  // ↳ Karte mit Stück aus dem Lager, Bildprobe.
        Aim(a.X+4.5f,a.Z+.5f);  // ↳ Küche unter dem Fenster.
        Must(FurnishTarget?.At==a.Offset(4,0)&&FurnishTry.Reason==""&&Ui.FurnishAdvice=="Passt. Klicke zum Aufstellen.","Aufstellen in der Küche · "+Ui.FurnishAdvice);  // ↳ Aus dem Lager wird aufgestellt.
        Click(At(a.X+4.5f,a.Z+.5f));yield return 0;  // ↳ Aufstellen.
        Must(HouseDraft.Item(3) is {Name:"Hobelplatz"} kitchen&&kitchen.At==a.Offset(4,0)&&HouseDraft.Storage.Count==0&&FurnishStock.Length==0&&FurnishPick==3&&  // ↳ Wieder im Haus, das Lager ist leer.
            HouseQuote.Ok&&HouseQuote.Cost==0&&HouseQuote.Bill.Moved==1,"Hobelplatz in der Küche · "+HouseQuote.Reason);  // ↳ Kostenlos.
        Must(Ui.PieceState(HouseDraft.Item(3)!)=="Aus dem Lager","Hobelplatz aus dem Lager im Kopf der Karte · "+Ui.PieceState(HouseDraft.Item(3)!));  // ↳ Kostenlos aus dem gebauten Möbellager, nicht „Neu“.
        Hit("Haus bauen");yield return 0;yield return 0;Must(Note=="Eingerichtet   ·   3 Stücke im Haus"&&V.F.Money==money,"Aufgestellt ohne Buchung · "+Note);  // ↳ Keine Buchung.
        decimal resale=FurnitureCatalog.Resale(bench);Hit("Verkaufen");yield return 0;  // ↳ Verkauf des gewählten Stücks.
        Must(HouseDraft.Owned(3)==null&&HouseQuote.Ok&&HouseQuote.Refund==resale&&HouseQuote.Bill.Sold==1&&HouseQuote.Bill.Net==-resale&&  // ↳ Halber Katalogpreis.
            Note==$"Hobelplatz verkauft für {Euro.Show(resale)}. Gebucht wird beim Bestätigen.","Verkauf im Entwurf · "+Note);  // ↳ Noch nicht gebucht.
        Must(V.F.Money==money,"Verkauf bucht erst beim Bestätigen");Hit("Haus bauen");yield return 0;yield return 0;  // ↳ Bestätigt den Verkauf.
        Must(V.F.Money==money+resale&&Note==$"Eingerichtet   ·   2 Stücke im Haus   ·   +{Euro.Show(resale)} Rückkauf"&&V.OwnHouse?.House?.Owned(3)==null,"Hobelplatz verkauft · "+Note);  // ↳ Einmal gutgeschrieben.
        Open("find");yield return 0;Type("global","Möbellager");yield return 0;  // ↳ Hofsuche nach dem Lager.
        Hit("Treffer Möbellager im Eigenheim");yield return 0;yield return 0;Ui.DismissEdit();  // ↳ Wählt den Treffer.
        Must(Panel==HouseTool&&HouseFurnish&&FurnishStoring&&FurnishStock.Length==0,"Hofsuche führt zum Möbellager");  // ↳ Leeres Lager mit Hinweis.
        KeyPress(Key.Escape);yield return 0;Must(Panel=="","Esc schließt das Möbellager");  // ↳ Nichts mehr offen.

        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK EINRICHTEN IM SPIEL · {forms} · Einrichten am Eigenheim auch bei 120 % Schrift, Reiter Bauen und Einrichten · Katalog mit Seiten, Preisfolge, Raum- und Zweckfilter · ",  // ↳ Formen und Katalog.
            $"Spüle in der Küche gesucht, ohne Wand abgelehnt, in Salbei für {Euro.Show(sink.Price)} aufgestellt und nach dem Laden gleich · zwei Werkbänke, die zur Wand gedrehte nicht erreichbar, benannt, gedreht und mit Hingehen erreicht · Dach über der Figur abgehoben · ",  // ↳ Prüffälle.
            $"Umsetzen, Umfärben, Einlagern mit Entf, Name mit der Eingabetaste und Strg + Z · Stand im Kopf der Karte neu, im Haus, geändert und aus dem Lager · Bild mit Umschalt, Rechtsklick und Esc · Hofsuche und F1 · ",  // ↳ Wege.
            $"Möbellager: Hobelplatz eingelagert, in der Gruppenliste gefunden, in der Küche aufgestellt und für {Euro.Show(FurnitureCatalog.Resale(bench))} verkauft, Hofsuche „Möbellager“ · {regions} Bedienflächen ohne Überlagerung");  // ↳ BP-021.37 und Flächen.
    }  // ↳ Ende von FurnishChecks
}  // ↳ Ende von Main
