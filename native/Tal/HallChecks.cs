using Bloom;
using Godot;
namespace Tal;

public partial class Main
{
    void PressObject(Cell cell,float height){
        World.ShelfView(cell);World.Camera(V,0,true);World.Display(V,0,true);
        Vector2 cursor=World.Eye.UnprojectPosition(WorldView.Grid(cell) with{Y=height});
        Must(!Ui.Covered(cursor)&&ToCell(cursor)==cell,"3D-Ziel "+cell+" statt "+ToCell(cursor)+" bei "+cursor+" "+Ui.Blocker(cursor));
        QaInput=true;
        foreach(bool down in new[]{true,false})
            _Input(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.Left,Pressed=down});
        QaInput=false;
    }
    IEnumerable<int> HallChecks(){
        phase="Wegweiser";
        LoadWorld(Valley.Create(263));Open("");yield return 0;
        var axis=WeatherView.DistrictAxis(V.Hall.Turn);
        var spot=V.Hall.Checkout;
        var point=new Vector2(spot.X+.5f,spot.Z+.5f);
        Must(point.Dot(axis)==46.5f&&point.Dot(new Vector2(-axis.Y,axis.X))==4.5f,"Marktdach über Kasse und Regalen");
        Must(CentreView.InAisle(new(55,2,2),new(55,0,-1))&&
            !CentreView.InAisle(new(55,6,2),new(55,0,-1))&&
            !CentreView.InAisle(new(55,2,9),new(55,0,6)),"Regalblick unter der Decke, von oben und vor der Lagerwand");
        GD.Print("OK HALLENDACH · Drehung, Regalgasse, Trennwand und Aufsicht");
        var before=ValleyStore.Encode(V);
        Hit("Hilfe");yield return 0;
        Must(Ui.Explaining&&Frozen&&Ui.GuideTopic=="basics","Erklärung und Pause");
        Hit("Begriffe");yield return 0;
        var filter=Ui.Widget<LineEdit>("guide.search");
        filter.GrabFocus();filter.Text="Leitfaehigket";filter.EmitSignal(LineEdit.SignalName.TextChanged,filter.Text);yield return 0;
        Must(Ui.Editing&&Ui.HasAction("Begriff Leitfähigkeit EC")&&Frozen,"Fachwort mit Tippfehler");
        Hit("Begriff Leitfähigkeit EC");yield return 0;Hit("Begriff erklärt");yield return 0;
        Must(Ui.GuideTopic=="mixture"&&!Ui.Editing,"Wasserbuch verknüpft");
        Hit("Voriges Thema");yield return 0;
        Hit("Weiterlesen garden");yield return 0;
        Hit("Weiterlesen sow");yield return 0;
        Must(Ui.GuideTopic=="sow","Querverweise");
        Hit("Voriges Thema");yield return 0;
        KeyPress(Key.Escape);yield return 0;
        Must(!Ui.Explaining&&!Frozen&&ValleyStore.Encode(V).SequenceEqual(before),"Schließen verändert den Hof");
        Hit("Mehr");yield return 0;Hit("Möglichkeiten");yield return 0;
        Hit("Möglichkeit sow");yield return 0;
        Hit("Anleitung öffnen");yield return 0;
        Hit("Werkzeug öffnen");yield return 0;
        Must(Tool=="hoe","Fehlendes Beet führt zur Planung");
        Open("");yield return 0;
        Hit("Lernwege");yield return 0;Hit("Lernweg shop");yield return 0;
        Must(V.Lesson!=null&&!V.Busy,"Freiwilliger Einstieg ohne Auftrag");
        Hit("Markthalle");yield return 0;
        Drain();Ui.LessonTick();yield return 0;Hit("Wagen Handkorb");Ui.LessonTick();yield return 0;
        Must(V.HelpState.Steps["shop"]==2,"echter Lernfortschritt");
        KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic=="shopping_walk","F1 am Regal");
        Hit("Thema merken");yield return 0;Hit("Unterstützung");yield return 0;
        Hit("Experte");yield return 0;Hit("Hilfe schließen");yield return 0;
        Must(Panel=="hall"&&V.Cart!=null&&Ui.HasAction("Einpacken")&&!V.HelpState.Tips&&V.HelpState.Stars.Contains("shopping_walk"),"Rückkehr");
        Hit("Einpacken");Drain();Ui.LessonTick();yield return 0;
        Must(V.Lesson?.Topic=="checkout"&&V.F.Money==32m,"Wagen bis zur Kasse");
        GD.Print("OK HILFE 3D · Kurseinstieg, F1, Zurück, Verweise, Sperrgrund, Handkorb, Hilfeprofil und Rückkehr");
        LoadWorld(Valley.Create(263));Open("");yield return 0;
        Hit("Lernwege");yield return 0;Hit("Kurse weiter");yield return 0;Hit("Lernweg finance");yield return 0;
        Hit("Lernschritt");yield return 0;Hit("Werkzeug öffnen");yield return 0;Ui.LessonTick();
        Must(Panel=="ledger"&&V.HelpState.Steps["finance"]==1,"Kreditregeln ansehen");
        Hit("Ratenplan");yield return 0;Ui.LessonTick();Hit("Zum Hofbuch");yield return 0;
        Hit("Heute Nacht");yield return 0;Ui.LessonTick();
        Must(V.Lesson==null&&V.Bank.Loan==null&&V.F.Money==32&&V.Bank.Rules.Risk==CreditRisk.Off,"kostenfreie Orientierung");
        Open("");yield return 0;Hit("Lernschritt");yield return 0;Hit("Lernweg finance");yield return 0;
        KeyPress(Key.F1);yield return 0;Hit("Lernwege");yield return 0;Hit("Schritt überspringen");yield return 0;
        Hit("Lernweg pausieren");yield return 0;Hit("Hilfe schließen");yield return 0;
        Must(V.HelpState.Course==""&&V.HelpState.Progress("finance").Skipped==1&&V.F.Money==32,"Schritt überspringen");
        GD.Print("OK ORIENTIERUNG 3D · Begriffssuche mit Tippfehler, Querverweis, Ratenplan, Nachtkosten, Wiederholung, Überspringen und Pause");
        phase="Einkaufsroute und Aussaat";
        LoadWorld(Valley.Create(263));Open("");yield return 0;
        Act(V.Order("hoe",new(0,0)));Drain();
        Act(V.SaveBasket([new("compost",1)]));
        Crop="pea";Density=0;SwitchTool("sow");yield return 0;
        Hit("Saatgut nachkaufen");yield return 0;Hit("Alle freien Beete");yield return 0;Hit("Saatliste prüfen");yield return 0;
        Must(Ui.HasAction("Position pea")&&Ui.HasAction("Position compost")&&V.S.Retail!.List.Count==1,"unverbindlicher Saatentwurf");
        Hit("Einkaufsroute");yield return 0;
        Must(Panel=="hall"&&!V.Busy&&V.S.Retail!.List.Count==2,"gesicherte Liste, kein Fernkauf");
        Hit("Zur Wagenstation");Drain();yield return 0;Hit("Wagen Handkorb");yield return 0;
        Must(Ui.HasAction("Routenstopp pea")&&Ui.HasAction("Routenstopp compost"),"Weg und Bestandsprüfung");
        Hit("Routenbudget");yield return 0;
        var budget=Ui.Widget<LineEdit>("hall.limit.number");
        void SetLimit(string amount){budget.GrabFocus();budget.Text=amount;budget.EmitSignal(LineEdit.SignalName.TextChanged,amount);}
        SetLimit("13,499");yield return 0;Must(!Ui.HasAction("Wagenlimit setzen"),"unzulässige Centbruchteile");
        SetLimit("13.49");yield return 0;Hit("Wagenlimit setzen");yield return 0;
        Must(!Ui.HasAction("Rundgang starten")&&Ui.HasAction("Teileinkauf"),"Teilkauf ausdrücklich prüfen");
        Hit("Rest prüfen");yield return 0;
        Must(Ui.HasAction("Artikel vorziehen")&&Ui.HasAction("Restlösung"),"Mengen, Grenze und Reihenfolge");
        Hit("Artikel vorziehen");yield return 0;
        Must(V.S.Retail!.List[0].Key=="pea"&&V.Cart!.Lines.Count==0&&V.F.Money==32,"Priorität ohne Kauf");
        Hit("Rest prüfen");yield return 0;Hit("Rest schließen");yield return 0;
        Hit("Routenbudget");yield return 0;SetLimit("13,50");yield return 0;Hit("Wagenlimit setzen");yield return 0;
        Must(V.Cart!.Limit==13.50m&&V.F.Money==32,"keine Abbuchung beim Limit");
        Hit("Rundgang starten");yield return 0;
        for(int i=0;i<2000&&V.Cart!.Lines.Count==0;i++)V.Advance(.05);
        yield return 0;
        Must(V.Cart!.Lines.Count==1&&World.Centre.InTrolley==1,"erster Regalstopp sichtbar");
        Hit("Rundgang stoppen");Drain();yield return 0;
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;Hit("Markthalle");yield return 0;
        Hit("Rundgang starten");Drain();yield return 0;
        Must(V.Cart?.Lines.Count==2&&V.Cart.Limit==13.50m&&V.F.Money==32&&V.Player.At==V.Hall.Checkout,"keine automatische Zahlung");
        Hit("Zur Kassenprüfung");yield return 0;Hit("An der Kasse bezahlen");yield return 0;
        Must(V.S.Retail!.List.Count==0&&V.FreeSeed("pea")==0&&V.F.Money==18.50m,"bezahlt und noch nicht verfügbar");
        Hit("Ab Rampe");Drain();yield return 0;Hit("Wagenposten pea");yield return 0;
        Hit("Nutzung pea");yield return 0;Must(Panel=="seeds"&&Crop=="pea"&&V.FreeSeed("pea")==1,"Beleg zur Aussaat");
        Use(new(0,0),new(0,0));Drain();yield return 0;
        Must(V.F.Tiles.Single().Crop=="pea"&&V.FreeSeed("pea")==0,"geplante Saat verwenden");
        GD.Print("OK LISTE 3D · Beetbedarf, Vorschau, Handkorb, Restliste, Vorrang, zwei Regale, Stopp, Neuladen, Kasse, Abholung und Aussaat vom Beleg");
        phase="Fehlende Küche";
        LoadWorld(Valley.Create(263));Open("");yield return 0;
        var jar=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Küche);
        Act(V.SaveBasket([new(jar.Key,1),new("pea",1)]));
        Act(V.Order("walk",V.Hall.Service));Drain();Act(V.TakeCart(CartSize.Handkorb));
        yield return 0;Hit("Markthalle");yield return 0;
        Hit("Rest prüfen");yield return 0;Hit("Restlösung");yield return 0;
        Must(Plan=="kitchen"&&V.Cart!.Lines.Count==0&&V.F.Money==32&&V.S.Retail!.List.Count==2,"Zur Küchenplanung ohne Kauf");
        GD.Print("OK REST 3D · fehlende Küche aus der Restliste planen, Einkauf und Guthaben unverändert");
        phase="Saisonregal und Dorfeinkauf";
        {
            var winter=Valley.Create(263);winter.F.Options.Length=7;winter.F.Money=500;
            while(winter.F.Season<3)Must(winter.Finish().Ok,"Tageswechsel");
            LoadWorld(winter);Open("");yield return 0;
        }
        {
            var hall=V.Hall;
            string herb=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Kräuter).Key;
            Hit("Markthalle");yield return 0;
            for(int i=0;i<1000&&V.Player.At!=hall.Door&&!hall.Indoors(V.Player.At);i++)V.Advance(.1);
            Drain();yield return 0;
            Hit("Wagen Handkorb");yield return 0;
            World.Display(V,0,true);
            Must(V.Cart!=null&&!V.InSeason(herb)&&V.OnShelf(herb)>0&&World.Centre.Facing(herb)==0,"Winterregal leer");
            PressObject(hall.Bay(herb).Shelf,1.08f);yield return 0;
            Must(!Ui.HasAction("Einpacken")&&V.ShelfBlock(herb,1).Contains("Frühling")&&V.InCart(herb)==0,"Saisongrund am Regal");
            string want=Enumerable.Range(0,Valley.VillageShoppingTimes.Length).SelectMany(i=>V.VillageVisit(i).Wanted).First(V.InSeason);
            Must(V.F.Minutes<630,"Dorfeinkauf noch offen");
            int stocked=V.OnDisplay(want),seen=World.Centre.Facing(want);
            // The household walks to the rack. The pack leaves the shelf there and is sold only at the till.
            for(int i=0;i<1500&&V.VillageHeld(want)==0&&V.VillageBought(want)==0;i++)V.Advance(.5);
            World.Display(V,0,true);yield return 0;
            var shopper=V.S.People[V.HallGuests.Single().Who];
            Must(V.VillageHeld(want)==1&&V.VillageBought(want)==0&&V.OnDisplay(want)==stocked-1&&
                World.Centre.Facing(want)<=Math.Min(seen,V.OnDisplay(want))&&World.Actor(shopper).DrawnUnits==1&&
                World.Actor(shopper).DrawnGood(0)=="pack."+want,"Dorfkunde nimmt die Packung aus dem Regal");
            decimal purse=shopper.Wallet;
            for(int i=0;i<1500&&V.VillageBought(want)==0;i++)V.Advance(.5);
            World.Display(V,0,true);yield return 0;
            Must(V.VillageBought(want)==1&&V.VillageHeld(want)==0&&V.OnDisplay(want)==stocked-1&&
                shopper.Wallet==purse-V.ShelfPrice(want,1)&&V.Whereabouts(shopper)=="Mit Einkauf heim","Dorfeinkauf an der Kasse bezahlt");
        }
        {
            // A household buys one of the two packs this round was planned for. The round drops that rack and goes on.
            var spring=Valley.Create(263);spring.F.Money=1000;
            string key=spring.VillageVisit(0).Wanted[0];
            Must(spring.SaveBasket([new(key,2),new("pea",1)]).Ok,"Liste für zwei Regale");
            LoadWorld(spring);Open("");yield return 0;
            Act(V.Order("walk",V.Hall.Service));Drain();Act(V.TakeCart(CartSize.Einkaufswagen));
            yield return 0;Hit("Markthalle");Drain();yield return 0;
            Must(V.OnShelf(key)==2&&V.F.Minutes<620&&Ui.HasAction("Routenstopp "+key)&&Ui.HasAction("Routenstopp pea"),"Rundgang mit zwei Regalen");
            V.F.Minutes=629.5;
            var rival=V.S.People[V.VillageVisit(0).Household];var rack=V.Hall.Bay(key).Access;
            for(int i=0;i<4000&&!(V.GuestOf(rival.Id)!=null&&Math.Abs(rival.At.X-rack.X)+Math.Abs(rival.At.Z-rack.Z)<=2);i++)V.Advance(.05);
            yield return 0;
            Must(V.VillageHeld(key)==0&&V.Whereabouts(rival)=="Zum Regal im Fachmarkt","Haushalt kurz vor dem Regal");
            Hit("Rundgang starten");yield return 0;
            for(int i=0;i<2000&&V.VillageHeld(key)==0;i++)V.Advance(.05);
            yield return 0;
            Must(V.VillageHeld(key)==1&&V.Player.Jobs.Count==2&&V.Player.Jobs[0].K=="pea"&&V.Message.Contains("war zuerst am Regal")&&
                Ui.HasAction("Rundgang stoppen"),"Rundgang ohne den genommenen Artikel");
            Report(V.Message,false,0);
            Must(V.Notices[0] is {Kind:BulletinKind.Market} post&&post.Site==V.Market.Id&&post.Text==V.Message,"Meldung im Marktpostfach");
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;
            Drain();yield return 0;
            Must(V.Player.At==V.Hall.Checkout&&V.InCart("pea")==1&&V.InCart(key)==0&&V.OnShelf(key)==1,"Rundgang endet an der Kasse");
        }
        GD.Print("OK SAISON 3D · Winterregal ohne Kräuter, Saisongrund am Regal, Dorfkunde trägt die Packung sichtbar zur Kasse, Rundgang geht ohne den genommenen Artikel weiter, Meldung im Marktpostfach");
        phase="Kunden und Kassenschlange";
        {
            var open=Valley.Create(263);open.F.Money=1000;
            Must(open.SaveBasket([new("pea",1)]).Ok,"Liste für die Kasse");
            LoadWorld(open);Open("");yield return 0;
            var hall=V.Hall;
            var (who,wanted)=V.VillageVisit(0);
            var guest=V.S.People[who];string key=wanted[0];
            Act(V.Order("walk",hall.Service));Drain();Act(V.TakeCart(CartSize.Einkaufswagen));
            yield return 0;Hit("Markthalle");yield return 0;
            PressObject(hall.Bay("pea").Shelf,1.08f);yield return 0;
            Hit("Einpacken");Drain();yield return 0;
            Must(V.InCart("pea")==1&&V.F.Minutes<620&&V.HallGuests.Count==0,"Ware im Wagen vor dem Dorfeinkauf");
            V.F.Minutes=629.5;
            // The household arrives at the till with its pack in the basket.
            for(int i=0;i<8000&&V.TillPlace(who)!=0;i++)V.Advance(.05);
            PressObject(hall.Counter,.86f);yield return 0;
            Must(V.TillPlace(who)==0&&guest.At==hall.Checkout&&V.Whereabouts(guest)=="An der Kasse"&&V.Player.At==hall.Bay("pea").Access&&
                World.Outdoors(who)&&World.Actor(guest).DrawnUnits==1&&World.Actor(guest).DrawnGood(0)=="pack."+key&&
                Ui.TillLineNote().StartsWith(guest.Name+" bezahlt gerade")&&Ui.HasAction("Kassenweg"),"Dorfkunde mit Korb an der Kasse");
            // The farm joins the line behind the customer and sees its place.
            Hit("Kassenweg");yield return 0;
            for(int i=0;i<2000&&V.TillPlace(0)<0;i++)V.Advance(.05);
            yield return 0;
            Must(V.TillPlace(0)==1&&V.Player.At==hall.Queue(1)&&V.Busy&&V.Message.StartsWith("Kasse besetzt · "+guest.Name)&&
                Ui.TillLineNote().StartsWith("Platz 2 in der Schlange · "+guest.Name)&&Ui.HasAction("Schlange verlassen")&&
                !Ui.HasAction("An der Kasse bezahlen")&&!Ui.HasAction("Kassenweg"),"Platz in der Schlange");
            Report(V.Message,false,0);
            Must(V.Notices[0] is {Kind:BulletinKind.Market} queued&&queued.Text==V.Message,"Wartemeldung im Marktpostfach");
            // The trolley waits beside the line, on free floor and clear of the customer ahead.
            World.Display(V,0,true);
            var trolley=World.Centre.TrolleyAt;
            Must(V.Map.Free(new(Mathf.FloorToInt(trolley.X),Mathf.FloorToInt(trolley.Z)))&&
                new Vector2(trolley.X,trolley.Z).DistanceTo(new((float)guest.X,(float)guest.Z))>.95f&&
                new Vector2(trolley.X,trolley.Z).DistanceTo(new((float)V.Player.X,(float)V.Player.Z))<.8f,"Einkaufswagen neben der Schlange");
            Hit("Schlange verlassen");yield return 0;
            Must(!V.Busy&&V.InCart("pea")==1&&V.TillPlace(0)<0&&V.TillLine.Single()==who&&Ui.HasAction("Kassenweg")&&
                !Ui.HasAction("Schlange verlassen"),"Schlange verlassen");
            // Back in line. The stored game resumes in the line, the farm moves up and pays after the customer.
            Hit("Kassenweg");yield return 0;
            for(int i=0;i<2000&&V.TillPlace(0)<0;i++)V.Advance(.05);
            Must(V.TillPlace(0)==1&&V.VillageBought(key)==0,"wieder angestellt");
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;
            guest=V.S.People[who];
            Hit("Markthalle");yield return 0;
            Must(V.TillPlace(0)==1&&Ui.HasAction("Rundgang stoppen")&&Ui.TillLineNote().StartsWith("Platz 2 in der Schlange"),"Schlange nach dem Laden");
            decimal purse=guest.Wallet;
            Drain();yield return 0;
            Must(V.Player.At==hall.Checkout&&V.TillPlace(0)==0&&V.VillageBought(key)==1&&guest.Wallet==purse-V.ShelfPrice(key,1)&&
                Ui.HasAction("Zur Kassenprüfung"),"Aufrücken zur Kasse");
            Hit("Zur Kassenprüfung");yield return 0;Hit("An der Kasse bezahlen");yield return 0;
            Must(V.PendingPurchase!=null&&V.Cart==null&&V.TillLine.Count==0,"Hof bezahlt nach dem Dorfkunden");
            // The glass doors open for the customer on the way out. The farm stays at the till, out of their reach.
            bool AtDoor()=>hall.Local(guest.At) is {X:43,Z:1 or 2};
            for(int i=0;i<2000&&!AtDoor();i++)V.Advance(.05);
            World.Display(V,0,true);yield return 0;
            Must(AtDoor()&&V.Player.At==hall.Checkout&&World.Centre.Aperture>.95f&&World.Actor(guest).DrawnUnits==1&&
                V.Whereabouts(guest)=="Mit Einkauf heim","Schiebetür öffnet für den Dorfkunden");
            for(int i=0;i<6000&&V.GuestOf(who)!=null;i++)V.Advance(.05);
            World.Display(V,0,true);
            Must(V.Indoors(guest)&&!World.Outdoors(who)&&V.HallGuests.Count==0&&World.Centre.Aperture<.05f,"Dorfkunde mit Einkauf zu Hause");
        }
        GD.Print("OK KASSE 3D · Schiebetür für Dorfkunden, Korb mit Packung, Kunde an der Kasse, Anstellen, Platz in der Schlange, Wagen neben der Reihe, Verlassen, Laden in der Schlange, Aufrücken und Bezahlen");
        phase="Lieferplan und Lieferzeiten";
        {
            // Summer, three days before the building supplier runs short.
            var farm=Valley.Create(263);farm.F.Options.Length=7;farm.F.Money=2000;
            var early=farm.ShortageOfSeason(1)!;
            while(farm.F.Day<early.From-3)Must(farm.Finish().Ok,"Tageswechsel");
            LoadWorld(farm);Open("");yield return 0;
        }
        {
            var hole=V.ShortageAhead!;
            string tree=Valley.Library.Varieties.Keys.First(),treeName=Valley.RangeGoods[tree].Name;
            Inspect(V.Market.Id,true);yield return 0;
            Hit("Fachmarkt");yield return 0;
            var find=Ui.Widget<LineEdit>("retail.search");
            find.Text=treeName;find.EmitSignal(LineEdit.SignalName.TextChanged,treeName);yield return 0;
            Hit("Artikel "+tree);yield return 0;Hit("Auf die Liste");yield return 0;
            var untouched=ValleyStore.Encode(V);
            Hit("Lieferplan");yield return 0;
            var board=Ui.SupplyBoardLines();
            Must(Valley.Suppliers.All(s=>Ui.HasAction("Lieferant "+s.Key))&&!Ui.HasAction("Artikel "+tree)&&board.Length==7&&
                board.All(l=>l.EndsWith("Regale voll",StringComparison.Ordinal))&&
                board[0]=="Saatguthaus · Saatgut, Großpackungen · liefert über Nacht · Regale voll"&&
                board[3]=="Baustoffhandel · Bauteile · liefert in 2 Tagen · Regale voll"&&
                Ui.SupplyBoardRoad().StartsWith("Nichts unterwegs",StringComparison.Ordinal)&&
                ValleyStore.Encode(V).SequenceEqual(untouched),"Lieferplan ohne Bestellung");
            // A row of the board opens the department of that supplier in the catalogue.
            Hit("Lieferant bau");yield return 0;
            find=Ui.Widget<LineEdit>("retail.search");
            find.Text="Leuchtenbausatz";find.EmitSignal(LineEdit.SignalName.TextChanged,find.Text);yield return 0;
            Must(Ui.HasAction("Artikel lamp")&&!Ui.HasAction("Lieferant bau")&&!Ui.HasAction("Artikel "+tree),"Abteilung aus dem Lieferplan");
            Hit("Artikel lamp");yield return 0;Hit("Auf die Liste");yield return 0;
            Must(V.SupplyLine("lamp")=="Baustoffhandel · liefert in 2 Tagen"&&V.SupplyLine(tree)=="Baumschule · liefert in 3 Tagen","Lieferant am Artikel");
            Hit("Fachmarkt bezahlen");yield return 0;
            Must(V.OnShelf("lamp")==11&&V.OnShelf(tree)==3&&V.SupplyLine("lamp")=="Nachschub übermorgen · 1 Stück"&&
                V.SupplyLine(tree)=="Nachschub in 3 Tagen · 1 Stück"&&V.SupplyLine("pea")=="Saatguthaus · liefert über Nacht","Lieferzeit am Artikel");
            Hit("Abholung starten");Drain();yield return 0;
            Must(V.PendingPurchase==null&&V.InStore("lamp")==1,"Ware am Hof");
            // The next morning the mailbox announces the shortage two days ahead.
            Must(V.Finish().Ok,"Tageswechsel");ObserveHof();yield return 0;
            Must(V.F.Day==hole.From-2&&V.Notices.First(n=>n.Kind==BulletinKind.Market) is {} post&&post.Site==V.Market.Id&&post.Text==V.SupplyNews()&&
                post.Text.StartsWith($"Lieferengpass von Tag {hole.From} bis Tag {hole.Until} · Der Baustoffhandel (Bauteile) liefert dann nicht.",StringComparison.Ordinal),"Ankündigung im Marktpostfach");
            Open("");yield return 0;
            Inspect(V.Market.Id,true);yield return 0;
            Hit("Fachmarkt");yield return 0;Hit("Lieferplan");yield return 0;
            board=Ui.SupplyBoardLines();
            Must(board[3]==$"Baustoffhandel · Bauteile · Engpass ab Tag {hole.From} · morgen früh   ·   1 unterwegs"&&
                board[5]=="Baumschule · Obstbäume, Gehölze, Sträucher · liefert in 3 Tagen · übermorgen   ·   1 unterwegs"&&
                Ui.SupplyBoardRoad()==$"morgen früh: 1 × Leuchtenbausatz     ·     übermorgen: 1 × {treeName}","Bestellungen im Lieferplan");
            // At the rack the panel says when the missing pack arrives.
            Open("");yield return 0;
            Hit("Markthalle");yield return 0;
            for(int i=0;i<1000&&V.Player.At!=V.Hall.Door&&!V.Hall.Indoors(V.Player.At);i++)V.Advance(.1);
            Drain();yield return 0;
            Hit("Wagen Handkorb");yield return 0;
            World.Display(V,0,true);
            PressObject(V.Hall.Bay("lamp").Shelf,1.08f);yield return 0;
            Must(Ui.HasAction("Einpacken")&&Ui.RackStatus()=="Im Wagen 0 · am Hof 1. Nachschub morgen früh · 1 Stück.","Nachschub am Regal");
        }
        GD.Print("OK LIEFERPLAN 3D · sieben Lieferanten, Abteilung aus dem Lieferplan, Lieferzeit am Artikel, Bestellung unterwegs, Ankündigung des Engpasses im Marktpostfach, Nachschub am Regal");
        phase="Angebote der Lieferanten";
        {
            // The eve of the first offer days of the farm supplier, in a valley with short seasons.
            var farm=Valley.Create(263);farm.F.Options.Length=7;farm.F.Money=2000;
            var first=Enumerable.Range(1,12).Select(farm.OfferOfWindow).First(o=>o is {Supplier.Key:"land"})!;
            while(farm.F.Day<first.From-1)Must(farm.Finish().Ok,"Tageswechsel");
            LoadWorld(farm);Open("");ObserveHof();yield return 0;
        }
        {
            var days=V.BargainsAhead.Single();
            decimal list=V.ListPrice("compost",1),today=Euro.Round(list*(100-days.Percent)/100);
            string until=$"Angebot bis Tag {days.Until}",tag=$"−{days.Percent} %";
            Inspect(V.Market.Id,true);yield return 0;
            Hit("Fachmarkt");yield return 0;Hit("Lieferplan");yield return 0;
            Must(Ui.SupplyBoardOffers()==$"Ab morgen · Landhandel · {days.Percent} % auf Garten, Tierbedarf"&&
                Ui.SupplyBoardLines()[1].StartsWith("Landhandel · Garten, Tierbedarf · Angebot ab morgen · ",StringComparison.Ordinal)&&
                Ui.OfferPills.Count==0,"Angebot am Vortag im Lieferplan");
            Hit("Lieferant land");yield return 0;
            Hit("Artikel compost");yield return 0;
            Ui.Widget<HSlider>("retail.count").Value=2;yield return 0;Hit("Auf die Liste");yield return 0;
            // A saved list opens the ledger of the farm: from then on the mailbox reports offers.
            Hit("Liste speichern");yield return 0;
            Must(Ui.OfferPills.Count==0&&V.ShelfPrice("compost",2)==list*2&&Ui.HasAction("Fachmarkt bezahlen"),"Listenpreis am Vortag");
            // The catalogue stays open over midnight: the tags appear and the quote follows the new price.
            Must(V.Finish().Ok,"Tageswechsel");ObserveHof();yield return 0;yield return 0;
            Must(V.F.Day==days.From&&Panel=="shop"&&V.Notices.First(n=>n.Path=="supplies") is {} post&&post.Kind==BulletinKind.Market&&post.Site==V.Market.Id&&
                post.Text==$"{until} · Der Landhandel gibt {days.Percent} % auf Garten, Tierbedarf.","Angebot im Marktpostfach");
            Must(Ui.OfferPills.SequenceEqual([tag,$"{tag}   ·   {until}"])&&V.ShelfPrice("compost",2)==today*2&&today<list,"Angebot im Katalog");
            decimal money=V.F.Money;
            Hit("Fachmarkt bezahlen");yield return 0;
            Must(V.F.Money==money-today*2&&V.PendingPurchase is {} paid&&paid.Lines.Single().Price==today*2,"Kauf zum Angebotspreis");
            Hit("Abholung starten");Drain();yield return 0;
            Must(V.PendingPurchase==null&&V.InStore("compost")==2,"Ware am Hof");
            // The search finds what is reduced today, the order "Angebote" puts it first in the whole range.
            Inspect(V.Market.Id,true);yield return 0;
            Hit("Fachmarkt");yield return 0;
            var find=Ui.Widget<LineEdit>("retail.search");
            find.Text="Angebot";find.EmitSignal(LineEdit.SignalName.TextChanged,find.Text);yield return 0;
            Must(Ui.HasAction("Artikel compost")&&Ui.HasAction("Artikel wheat")&&!Ui.HasAction("Artikel radish")&&Ui.OfferPills.Count(t=>t==tag)==2,"Suche nach Angeboten");
            find.Text="";find.EmitSignal(LineEdit.SignalName.TextChanged,find.Text);yield return 0;
            Must(Ui.HasAction("Artikel radish")||!Ui.HasAction("Artikel compost"),"Suche geleert");
            var sort=Ui.Widget<OptionButton>("retail.order");
            sort.Select(5);sort.EmitSignal(OptionButton.SignalName.ItemSelected,5L);yield return 0;yield return 0;
            Must(Ui.HasAction("Artikel compost")&&Ui.HasAction("Artikel wheat")&&Ui.OfferPills.Count(t=>t==tag)==2,"Angebote zuerst");
            Hit("Lieferplan");yield return 0;
            Must(Ui.SupplyBoardOffers()==$"Landhandel · {days.Percent} % auf Garten, Tierbedarf · bis Tag {days.Until}"&&
                Ui.SupplyBoardLines()[1].StartsWith($"Landhandel · Garten, Tierbedarf · Angebot {days.Percent} % · ",StringComparison.Ordinal),"Angebot im Lieferplan");
            // At the rack the price line names the end of the offer, the shelf label the reduction.
            Open("");yield return 0;
            Hit("Markthalle");yield return 0;
            for(int i=0;i<1000&&V.Player.At!=V.Hall.Door&&!V.Hall.Indoors(V.Player.At);i++)V.Advance(.1);
            Drain();yield return 0;
            Hit("Wagen Handkorb");yield return 0;
            World.Display(V,0,true);
            PressObject(V.Hall.Bay("compost").Shelf,1.08f);yield return 0;
            Must(Ui.HasAction("Einpacken")&&Ui.RackPrice()==$"{until}   ·   {Euro.Show(today)} statt {Euro.Show(list)}"&&
                World.Centre.ShelfLabel("Kompost")==$"Kompost  {tag}\n{Euro.Show(today)}  ·  {V.OnDisplay("compost")} Stk.","Angebot am Regal");
            Hit("Einpacken");Drain();yield return 0;
            PressObject(V.Hall.Counter,.86f);yield return 0;
            Hit("Kassenweg");Drain();yield return 0;
            money=V.F.Money;
            Hit("An der Kasse bezahlen");yield return 0;
            Must(V.F.Money==money-today&&V.S.Retail!.LastSlip is {} slip&&slip.Lines.Single().Price==today&&V.F.Day==days.From,"Kasse zum Angebotspreis");
            GD.Print($"OK ANGEBOT 3D · Vortag im Lieferplan, Meldung im Marktpostfach, Katalog über Mitternacht mit {tag}, Kauf zu {Euro.Show(today*2)} statt {Euro.Show(list*2)}, Suche und Sortierung nach Angeboten, Preiszeile und Preisschild am Regal, Kasse zu {Euro.Show(today)}");
        }
        phase="Vorbestellung beim Lieferanten";
        {
            // Thirty packs of pea seed are more than the rack holds. Ordered in the catalogue, paid and collected the next morning.
            var farm=Valley.Create(263);farm.F.Money=500;farm.S.Barrow=true;
            LoadWorld(farm);Open("");ObserveHof();yield return 0;
            string peaName=Valley.RangeGoods["pea"].Name;
            string shrub=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Sträucher).Key,shrubName=Valley.RangeGoods[shrub].Name;
            int day=V.F.Day;
            Inspect(V.Market.Id,true);yield return 0;
            Hit("Fachmarkt");yield return 0;
            var look=Ui.Widget<LineEdit>("retail.search");
            look.Text=peaName;look.EmitSignal(LineEdit.SignalName.TextChanged,look.Text);yield return 0;
            Hit("Artikel pea");yield return 0;
            Must(!Ui.HasAction("Vorbestellen")&&!Ui.HasAction("Vorbestellung ansehen")&&Ui.HasAction("Auf die Liste"),"im Regal keine Vorbestellung");
            Ui.Widget<HSlider>("retail.count").Value=30;yield return 0;yield return 0;
            decimal price=V.ShelfPrice("pea",30);
            Must(Ui.HasAction("Vorbestellen")&&!Ui.HasAction("Auf die Liste")&&V.Preorders.Count==0&&V.S.Retail==null,"Vorbestellen ab der Regalmenge");
            Hit("Vorbestellen");yield return 0;
            Must(V.PreorderOf("pea") is {Units:30,Ready:false} placed&&placed.Price==price&&placed.Due==day+1&&V.F.Money==500&&
                Ui.HasAction("Vorbestellung ansehen")&&!Ui.HasAction("Vorbestellen"),"Vorbestellung im Katalog");
            Hit("Vorbestellung ansehen");yield return 0;
            Must(Ui.SupplyBoardPreorders().Single()==$"30 × {peaName} · {Euro.Show(price)} · Lieferung morgen früh (Tag {day+1})"&&
                !Ui.HasAction("Vorbestellung bezahlen")&&Ui.HasAction("Vorbestellung streichen pea")&&Ui.SupplyBoardDocked()==""&&
                !Ui.HasAction("Fachmarkt bezahlen"),"Vorbestellung im Lieferplan");
            // The board stays open over midnight. The van of the seed house came, the packs wait at the dispatch counter.
            Must(V.Finish().Ok,"Tageswechsel");ObserveHof();yield return 0;yield return 0;
            Must(V.F.Day==day+1&&Panel=="shop"&&V.PreorderOf("pea") is {Ready:true}&&Ui.SupplyBoardDocked()=="Saatguthaus"&&
                Ui.SupplyBoardPreorders().Single()==$"30 × {peaName} · {Euro.Show(price)} · abholbereit bis Tag {day+1+Valley.HoldDays}"&&
                V.Notices.Any(n=>n.Path=="supplies"&&n.Kind==BulletinKind.Market&&n.Text.StartsWith($"Vorbestellung abholbereit · 30 × {peaName} für {Euro.Show(price)}",StringComparison.Ordinal))&&
                Ui.HasAction("Vorbestellung bezahlen"),"Ware an der Ausgabe");
            int seeds=V.F.Seeds["pea"];
            Hit("Vorbestellung bezahlen");yield return 0;
            Must(V.F.Money==500-price&&V.Preorders.Count==0&&V.PendingPurchase is {InHall:true} waiting&&waiting.Total()==30&&
                V.OnShelf("pea")==24&&Ui.HasAction("Abholung starten")&&!Ui.HasAction("Vorbestellung bezahlen"),"bezahlt, Abholung an der Ausgabe");
            Hit("Abholung starten");Drain();yield return 0;
            Must(V.PendingPurchase==null&&V.F.Seeds["pea"]==seeds+30&&V.OnShelf("pea")==24&&V.F.Day==day+1,"dreißig Saatportionen am Hof");
            // Eight shrubs for a hedge: the rack holds two. The pre-order is struck off again in the board and costs nothing.
            Inspect(V.Market.Id,true);yield return 0;
            Hit("Fachmarkt");yield return 0;
            look=Ui.Widget<LineEdit>("retail.search");
            look.Text=shrubName;look.EmitSignal(LineEdit.SignalName.TextChanged,look.Text);yield return 0;
            Hit("Artikel "+shrub);yield return 0;
            Ui.Widget<HSlider>("retail.count").Value=8;yield return 0;yield return 0;
            decimal money=V.F.Money;
            Hit("Vorbestellen");yield return 0;
            Must(V.PreorderOf(shrub) is {Units:8} hedge&&hedge.Due==day+4&&Ui.HasAction("Vorbestellung ansehen"),"acht Sträucher vorbestellt");
            Hit("Vorbestellung ansehen");yield return 0;
            Must(Ui.SupplyBoardPreorders().Single().EndsWith($"Lieferung in 3 Tagen (Tag {day+4})",StringComparison.Ordinal)&&Ui.HasAction("Vorbestellung "+shrub),"Sträucher im Lieferplan");
            Hit("Vorbestellung streichen "+shrub);yield return 0;
            Must(V.Preorders.Count==0&&V.S.Retail!.Preorders==null&&V.F.Money==money&&Ui.SupplyBoardPreorders().Length==0&&
                !Ui.HasAction("Vorbestellung bezahlen"),"gestrichen ohne Kosten");
            GD.Print($"OK VORBESTELLUNG 3D · 30 × {peaName} über die Regalmenge hinaus im Katalog bestellt, Lieferplan über Mitternacht, Lieferwagen und Meldung am Morgen, {Euro.Show(price)} an der Ausgabe bezahlt und abgeholt · 8 × {shrubName} vorbestellt und kostenlos gestrichen");
        }
        phase="Rückgabe an der Ausgabe";
        {
            // Ten portions of pea seed are bought and brought home. Four go back the same day at the dispatch counter.
            var farm=Valley.Create(263);farm.F.Money=500;farm.S.Barrow=true;
            LoadWorld(farm);Open("");ObserveHof();yield return 0;
            string peaName=Valley.RangeGoods["pea"].Name;
            int day=V.F.Day,seeds=V.F.Seeds["pea"];
            decimal tenPacks=V.ShelfPrice("pea",10),sixPacks=V.ListPrice("pea",6);
            Must(V.Checkout(V.QuoteBasket([new("pea",10)])).Ok&&V.CollectGoods().Ok,"Einkauf für die Rückgabe");
            Drain();yield return 0;
            Must(V.PendingPurchase==null&&V.F.Seeds["pea"]==seeds+10&&V.F.Money==500-tenPacks,"zehn Portionen am Hof");
            Hit("Markthalle");yield return 0;Drain();yield return 0;
            Hit("Gang 3");yield return 0;
            Must(Ui.HasAction("Rückgabe")&&Ui.HasAction("Nachbestellen")&&!Ui.ReturnDeskOpen,"Rückgabe am letzten Beleg");
            Hit("Rückgabe");yield return 0;
            Must(Ui.ReturnDeskOpen&&Ui.ReturnLines().Single()==$"{peaName} · 0 von 10 · bis Tag {day+Valley.ReturnDays}"&&!Ui.HasAction("Rückgabe starten")&&
                Ui.HasAction("Rückgabe mehr pea")&&!Ui.HasAction("Rückgabe weniger pea")&&Ui.HasAction("Rückgabe schließen"),"Schalter ohne Auswahl");
            Hit("Rückgabe alle pea");yield return 0;
            Must(Ui.ReturnLines().Single()==$"{peaName} · 10 von 10 · bis Tag {day+Valley.ReturnDays}"&&!Ui.HasAction("Rückgabe mehr pea")&&Ui.HasAction("Rückgabe starten"),"alles gewählt");
            Hit("Rückgabe alle pea");yield return 0;
            for(int i=0;i<4;i++){Hit("Rückgabe mehr pea");yield return 0;}
            Must(Ui.ReturnLines().Single()==$"{peaName} · 4 von 10 · bis Tag {day+Valley.ReturnDays}"&&Ui.HasAction("Rückgabe starten")&&Ui.HasAction("Rückgabe weniger pea"),"vier Portionen gewählt");
            decimal money=V.F.Money;
            // Started, released again before loading and ended: nothing is booked, the desk offers the same packs again.
            Hit("Rückgabe starten");yield return 0;
            Must(V.Returning&&V.PendingPurchase is {Leg:CargoLeg.Back,Carrier:0,OnBoard:0} planned&&planned.Total()==4&&V.F.Money==money&&!Ui.ReturnDeskOpen&&
                Ui.HasAction("Fahrten pausieren"),"Rückgabe gestartet");
            Hit("Fahrten pausieren");yield return 0;
            Must(V.PendingPurchase is {Carrier:-1}&&Ui.HasAction("Rückgabe beenden")&&Ui.HasAction("Ab Rampe"),"Rückgabe pausiert");
            Hit("Rückgabe beenden");yield return 0;
            Must(V.PendingPurchase==null&&V.F.Money==money&&V.F.Seeds["pea"]==seeds+10&&Ui.HasAction("Rückgabe"),"Rückgabe beendet, nichts gebucht");
            Hit("Rückgabe");yield return 0;
            for(int i=0;i<4;i++){Hit("Rückgabe mehr pea");yield return 0;}
            Hit("Rückgabe starten");Drain();yield return 0;
            Must(V.PendingPurchase==null&&V.F.Money==money+tenPacks-sixPacks&&V.F.Seeds["pea"]==seeds+6&&V.S.Retail!.LastSlip is {Returned:true}&&
                V.S.Retail.Shelves["pea"] is {Sold:6,Received:6}&&V.F.Log.Income[Valley.ReturnAccount]==tenPacks-sixPacks&&
                Ui.HasAction("Rückgabe"),"vier Portionen zurück, Mengenrabatt für sechs");
            GD.Print($"OK RÜCKGABE 3D · 10 × {peaName} gekauft, Schalter am letzten Beleg der Ausgabe, Auswahl mit + und allem, Rückgabe gestartet, pausiert und beendet ohne Buchung, 4 Portionen vom Hauslager zum Markt gebracht · +{Euro.Show(tenPacks-sixPacks)} bei Abgabe");
        }
        phase="Begehbarer Fachmarkt";
        LoadWorld(Valley.Create(263));Open("");yield return 0;
        var h=V.Hall;
        Hit("Markthalle");yield return 0;
        Must(!Frozen&&V.Player.Jobs.Single().Goal==h.Service,"Station als Ziel");
        for(int i=0;i<1000&&V.Player.At!=h.Door&&!h.Indoors(V.Player.At);i++)V.Advance(.1);
        World.Display(V,0,true);
        Must(World.Centre.Supported&&World.Centre.Aperture>.95f&&World.Centre.Cutaway,"Schiebetür und Dach");
        Drain();yield return 0;
        Hit("Wagen Handkorb");yield return 0;
        Must(V.Cart!=null&&V.Player.At==h.Service,"Korb am Eingang");
        foreach(var bay in h.Bays){
            World.ShelfView(bay.Shelf);World.Camera(V,0,true);World.Display(V,0,true);
            var pixel=World.Eye.UnprojectPosition(WorldView.Grid(bay.Shelf) with{Y=.93f});
            Must(ToCell(pixel)==bay.Shelf,"Regalprojektion "+bay.Product);
        }
        foreach(string key in new[]{"pea","compost"}){
            var bay=h.Bay(key);PressObject(bay.Shelf,1.08f);yield return 0;
            Hit("Einpacken");Drain();yield return 0;
            Must(V.InCart(key)==1&&World.Centre.Facing(key)==V.OnDisplay(key)&&V.Player.At==bay.Access,"Regalbestand "+key);
        }
        Hit("Rückgabe");Drain();yield return 0;
        Must(World.Centre.InTrolley==1&&V.OnShelf("compost")==16,"Rückgabe");
        Hit("Einpacken");Drain();yield return 0;
        Must(World.Centre.InTrolley==2&&V.F.Money==32&&V.InStore("pea")==0,"Warenkorb");
        PressObject(h.Counter,.86f);yield return 0;
        Hit("Kassenweg");Drain();yield return 0;
        Hit("An der Kasse bezahlen");yield return 0;
        Must(V.F.Money==18.50m&&World.Centre.Packages==2&&!World.ParcelAt(V.Market.Id)&&
            V.InStore("pea")==0&&V.Player.At==h.Checkout,"Ausgabe nur an der Rampe");
        Hit("Ab Rampe");yield return 0;
        for(int i=0;i<1000&&V.PendingPurchase is {OnBoard:0};i++)V.Advance(.05);
        World.Display(V,0,true);
        Must(V.Player.At==h.Dock&&V.PendingPurchase is {OnBoard:2}&&World.Centre.Packages==0,"Verladung");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;
        Must(V.Player.At==V.Home.Door&&V.InStore("compost")==1&&V.InStore("pea")==1,"Heimweg");
        Act(V.Order("hoe",new(0,0)));Drain();Act(V.Order("sow",new(0,0),"pea",-2));Drain();Act(V.Order("feed",new(0,0)));Drain();
        Must(V.F.Tiles.Single() is {Crop:"pea",Feed:true}&&V.InStore("compost")==0&&V.InStore("pea")==0,"Verwendung am Beet");
        GD.Print("OK MARKTHALLE 3D · Weg, Schiebetür, Dachschnitt, Regalprojektion, Korb, Rückgabe, Kasse, Rampe, Transport, Laden, Saat und Kompost");
        LoadWorld(Valley.Create(884));Open("");yield return 0;
        V.F.Money=200;Hit("Bauen");yield return 0;Hit(Spec.All["shed"].Name);yield return 0;
        var cell=new Cell(0,3);Use(cell,cell);yield return 0;Hit("Eigenbau");yield return 0;
        int id=Selected;int cap=V.Capacity;
        Must(Target is {Kind:"yard"}&&V.F.Money==200,"Kostenfreie Planung");
        var saved=ValleyStore.Encode(V);
        Hit("Material prüfen");yield return 0;yield return 0;
        Must(Frozen&&Panel=="shop"&&Ui.HasAction("Materialentwurf"),"Bedarfsansicht");
        Hit("Schritt prüfen");yield return 0;
        var cash=Ui.Widget<LineEdit>("build.reserve.number");
        void Reserve(string text){cash.GrabFocus();cash.Text=text;cash.EmitSignal(LineEdit.SignalName.TextChanged,text);}
        Reserve("1,005");yield return 0;Must(!Ui.HasAction("Materialentwurf"),"Dritte Nachkommastelle");
        Hit("Hofkasse prüfen");yield return 0;Hit("Zurück zum Material");yield return 0;
        Must(!Ui.HasAction("Materialentwurf")&&cash.Text=="1,005","Ungültige Eingabe bleibt gesperrt");
        Reserve("200");yield return 0;Must(!Ui.HasAction("Materialentwurf"),"volle Rücklage");
        Reserve(Measures.Entry(200-V.ShelfPrice("stoff.stein",1),Unit.Euro));yield return 0;
        var entry=cash.Text;Hit("Hofkasse prüfen");yield return 0;Hit("Zurück zum Material");yield return 0;
        Must(cash.Text==entry&&Ui.HasAction("Materialentwurf")&&saved.SequenceEqual(ValleyStore.Encode(V)),"Rücklage und Baustelle");
        GD.Print("OK BAURÜCKWEG 3D · ungültige Eingabe, Baustelle, Rücklage und Kaufentwurf nach Hofkasse");
        Hit("Materialentwurf");yield return 0;yield return 0;
        Ui.Widget<HSlider>("retail.count").Value=2;yield return 0;Hit("Auf die Liste");yield return 0;
        Must(!Ui.HasAction("Fachmarkt bezahlen")&&saved.SequenceEqual(ValleyStore.Encode(V)),"Mengenänderung verletzt Rücklage");
        Hit("Zum Bauplan");yield return 0;Hit("Material prüfen");yield return 0;
        cash=Ui.Widget<LineEdit>("build.reserve.number");
        Reserve("134,00");yield return 0;Hit("Gesamtbau");yield return 0;
        Hit("Materialentwurf");yield return 0;yield return 0;
        Must(Ui.HasAction("Fachmarkt bezahlen")&&saved.SequenceEqual(ValleyStore.Encode(V)),"nur Entwurf");
        Hit("Zum Bauplan");yield return 0;
        Hit("Material prüfen");yield return 0;Hit("Hofkasse prüfen");yield return 0;
        Must(Panel=="ledger"&&V.F.Money==200&&V.PendingPurchase==null,"keine Zahlung");
        Inspect(id,true);yield return 0;Hit("Material prüfen");yield return 0;
        Hit("Materialentwurf");yield return 0;Hit("Fachmarkt bezahlen");yield return 0;
        Must(V.F.Money==134&&V.PendingPurchase?.Yard==id,"Bauziel");
        GD.Print("OK MATERIAL 3D · Rücklage, Komma, Mengenänderung, Grenze, Umfang, Abbruch, Hofkasse und Bestätigung");
        Hit("Abholung starten");Drain();yield return 0;
        Inspect(id,true);yield return 0;Hit("Montieren");Drain();yield return 0;
        Must(V.By(id)?.Kind=="shed"&&V.Capacity==cap+40&&V.F.Money==134m,"Montage ohne Doppelkosten");
        GD.Print("OK BAUPLATZ 3D · Schuppen, Materialliste, Transport zum Eingang, Montage, 66 € und 40 Plätze");
    }
}
