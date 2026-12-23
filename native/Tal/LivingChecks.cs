using Godot;  // ↳ Figuren, Zeiger und Tasten.
using Bloom;  // ↳ Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um das Wohnen.
{  // ↳ Beginn von Main
    // Wohnen im Spiel (BP-021.41 Wohnort, BP-021.29 Raumnutzung, BP-021.38 Raumwirkung). Das Wohnhaus der Kernprobe aus vier Räumen,
    // erst leer, dann mit 13 Stücken. Geprüft werden der Reiter „Wohnen“ aus der Hofsuche ohne Haus, der leere Rohbau mit den Gründen
    // aus dem Kern, „Wohnen“ am Eigenheim auch bei 120 % Schrift, Räume mit Namen, Wirkung und Seiten, die Wahl auf der Karte mit Esc,
    // „Hier wohnen“, das Ruhefenster mit Weg zum Bett und Trinken ohne Brunnenwasser, Kochen am Herd mit Pfanne und Blick zum Herd,
    // Essen auf dem Stuhl am Esstisch und Lesen im Ohrensessel mit Sitzhöhe, Blick und Bodenkontakt vor und nach dem Laden,
    // die verborgene Figur unter der Dusche, Wäsche, F1 und der Auszug. Am Ende gelten die Bedienregeln.
    IEnumerable<int> LivingChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Wohnen";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Derselbe Hof wie in der Kernprobe.
        V.F.Money=5000;int issues=Ui.FaceIssues.Count;  // ↳ Geld für Haus und Möbel, Befunde der Bedienregeln vor dieser Probe.
        void Type(string id,string text){var field=Ui.Widget<LineEdit>(id);field.GrabFocus();field.Text=text;field.EmitSignal(LineEdit.SignalName.TextChanged,text);}  // ↳ Tippt in ein Eingabefeld.

        // 1 · Ohne Eigenheim führt die Hofsuche „Wohnen“ in den Reiter. Er nennt nur den ersten Schritt.
        Open("find");yield return 0;Type("global","Wohnen");yield return 0;  // ↳ Suchwort.
        Hit("Treffer Wohnen");yield return 0;yield return 0;Ui.DismissEdit();  // ↳ Wählt den Treffer.
        Must(Panel==HouseTool&&HouseLiving&&!HouseFurnish&&LivingRoom<0,"Hofsuche führt zum Wohnen");  // ↳ Reiter offen, kein Raum gewählt.
        Must(Ui.HasAction("Reiter Bauen")&&Ui.HasAction("Reiter Einrichten")&&Ui.HasAction("Reiter Wohnen")&&!Ui.Shows("Hier wohnen"),"Ohne Eigenheim nur der Hinweis");  // ↳ Kein Umzug ohne Haus.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Kurzes Fenster mit dem ersten Schritt.
        KeyPress(Key.Escape);yield return 0;Must(Panel=="","Esc schließt den Reiter");  // ↳ Ohne Raumwahl schließt Esc gleich.

        // 2 · Wohnhaus wie in der Kernprobe: Schlafzimmer und Bad im Norden, Wohnraum mit Haustür und Küche im Süden.
        static HousePlan Shell(Cell a)=>HousePlan.Empty.WithRoom(a,a.Offset(3,2)).WithRoom(a.Offset(4,0),a.Offset(6,2))  // ↳ Schlafzimmer und Bad.
            .WithRoom(a.Offset(0,3),a.Offset(3,5)).WithRoom(a.Offset(4,3),a.Offset(6,5))  // ↳ Wohnraum und Küche.
            .WithOpening(new(a.X+1,a.Z+6,true),HouseOpening.Door).WithOpening(new(a.X+1,a.Z+3,true),HouseOpening.Door)  // ↳ Haustür und Tür ins Schlafzimmer.
            .WithOpening(new(a.X+4,a.Z+4,false),HouseOpening.Door).WithOpening(new(a.X+4,a.Z+1,false),HouseOpening.Door)  // ↳ Türen in Küche und Bad.
            .WithOpening(new(a.X+2,a.Z,true),HouseOpening.Window).WithOpening(new(a.X+5,a.Z,true),HouseOpening.Window)  // ↳ Fenster nach Norden.
            .WithOpening(new(a.X+3,a.Z+6,true),HouseOpening.Window).WithOpening(new(a.X,a.Z+4,false),HouseOpening.Window)  // ↳ Zwei Fenster im Wohnraum.
            .WithOpening(new(a.X+5,a.Z+6,true),HouseOpening.Window);  // ↳ Küchenfenster nach Süden.
        (string Piece,int X,int Z,int Facing)[] set=[("doppelbett",0,0,0),("waschbecken",4,0,0),("dusche",6,0,0),("badewanne",5,2,2),("waschmaschine",4,2,2),  // ↳ Kennungen 1 bis 5: Bett und Bad.
            ("esstisch",2,3,0),("kuechenstuhl",2,4,2),("ohrensessel",0,3,0),("buecherregal",0,5,2),  // ↳ 6 bis 9 im Wohnraum, der Stuhl blickt zum Tisch.
            ("spuele",5,3,0),("holzherd",6,4,3),("kuehlschrank",4,3,0),("unterschrank",6,5,3)];  // ↳ 10 bis 13 in der Küche, der Herd nach Westen.
        HousePlan Furnished(Cell a){var plan=Shell(a);foreach(var s in set){var p=FurnitureCatalog.Find(s.Piece)!;plan=plan.WithItem(FurnitureCatalog.Code(p,p.Shades[0]),a.Offset(s.X,s.Z),s.Facing,out _);}return plan;}  // ↳ Erste Variante je Stück.
        var door=V.Home.Door;Cell? lot=null;  // ↳ Suche vom Landhaus aus.
        foreach(var c in from x in Enumerable.Range(-HouseRim,2*HouseRim-7) from z in Enumerable.Range(-HouseRim,2*HouseRim-7)  // ↳ Jede Lage mit Platz für das Haus.
                orderby Math.Abs(x-door.X)+Math.Abs(z-door.Z),z,x select new Cell(x,z))  // ↳ Die nächste Lage zuerst.
            if(Furnished(c) is var f&&f.Furniture.Count==set.Length&&V.QuoteHome(f).Ok){lot=c;break;}  // ↳ Rohbau und alle Stücke baubereit.
        Must(lot!=null,"Kein Bauplatz für das Wohnhaus");var a=lot!.Value;  // ↳ Nordwestecke des Schlafzimmers.
        var shell=Shell(a);Must(V.BuildHome(shell,V.QuoteHome(shell)).Ok,"Rohbau gebaut");int home=V.OwnHouse!.Id;  // ↳ Zuerst ohne Möbel.

        // 3 · Am Eigenheim „Wohnen“ neben „Einrichten“, auch bei größter Schrift. Im leeren Haus nennen alle Knöpfe den Grund aus dem Kern.
        Inspect(home,false);yield return 0;yield return 0;  // ↳ Karte des Eigenheims.
        Must(Ui.HasAction("Im Haus wohnen")&&Ui.HasAction("Haus einrichten")&&Ui.HasAction("Kamera zentrieren")&&Ui.HasAction("Haus umbauen"),"Wohnen am Eigenheim");  // ↳ Drei Wege in den Hausbau.
        int text=Desk.Text;Desk.Text=120;yield return 0;regions+=Ui.AuditPremium();Desk.Text=text;yield return 0;  // ↳ Drei Knöpfe in einer Reihe bei 120 %.
        Hit("Im Haus wohnen");yield return 0;yield return 0;  // ↳ Öffnet den Hausbau im Reiter „Wohnen“.
        Must(Panel==HouseTool&&Tool==HouseTool&&HouseLiving&&!HouseFurnish&&LivingRoom<0&&!HouseChanged,"Reiter Wohnen am leeren Haus");  // ↳ Ohne Entwurf und Wahl.
        Must(Ui.Locked("Hier wohnen")&&Ui.TipFor("Hier wohnen")=="Stelle zuerst ein Bett auf."&&Ui.LivingSleep=="Stelle zuerst ein Bett auf."&&Ui.ContextTip=="Stelle zuerst ein Bett auf","Umzug erst mit Bett · "+Ui.TipFor("Hier wohnen")+" · "+Ui.ContextTip);  // ↳ Grund aus dem Kern, auch in der Kurzhilfe.
        foreach(var (control,tool) in new[]{("Im Haus kochen","meal"),("Im Haus trinken","drink"),("Im Haus lesen","read"),("Im Haus duschen","shower"),("Im Haus baden","bathe"),("Im Haus Wäsche waschen","laundry")})  // ↳ Sechs Handgriffe.
            Must(Ui.Locked(control)&&Ui.TipFor(control)==V.HomeUseMissing(tool)&&Ui.TipFor(control).StartsWith("Stelle ",StringComparison.Ordinal),$"{control} gesperrt · {Ui.TipFor(control)}");  // ↳ Nennt das fehlende Stück.
        Must(Ui.HasAction("Raum 1")&&Ui.HasAction("Raum 3")&&!Ui.HasAction("Raum 4")&&Ui.HasAction("Räume weiter"),"Leere Räume mit Nummer");  // ↳ Drei Zeilen je Seite.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Leeres Haus.

        // 4 · Eingerichtet: Räume heißen nach ihrer Nutzung, die Zeile nennt Größe und Wirkung, die vierte steht auf Seite zwei.
        var full=Furnished(a);Must(V.BuildHome(full,V.QuoteHome(full)).Ok&&V.OwnHouse?.Id==home,"Wohnhaus eingerichtet");  // ↳ 13 Stücke.
        Open("");OpenLiving();yield return 0;yield return 0;  // ↳ Neu öffnen, damit der Entwurf dem eingerichteten Haus folgt.
        var plan=V.OwnHouse!.House!;int bedroom=plan.RoomAt(a),living=plan.RoomAt(a.Offset(0,3)),kitchen=plan.RoomAt(a.Offset(4,3));  // ↳ Räume über ihre Zellen.
        Must(plan.RoomName(bedroom)=="Schlafzimmer"&&plan.RoomName(living)=="Wohnzimmer"&&plan.RoomName(kitchen)=="Küche"&&kitchen==3,"Raumnamen · "+string.Join(", ",Enumerable.Range(0,plan.RoomCount).Select(plan.RoomName)));  // ↳ Wie in der Kernprobe.
        Must(Ui.HasAction("Raum Schlafzimmer")&&Ui.HasAction("Raum Bad")&&Ui.HasAction("Raum Wohnzimmer")&&!Ui.HasAction("Raum Küche")&&Ui.Locked("Räume zurück"),"Erste Seite der Räume");  // ↳ Drei Zeilen.
        Must(Ui.TipFor("Raum Schlafzimmer")==$"Schlafzimmer   ·   {plan.Size(bedroom)}   ·   schlicht +3 %","Zeile Schlafzimmer · "+Ui.TipFor("Raum Schlafzimmer"));  // ↳ Name, Größe und Wirkung.
        Must(!Ui.Locked("Hier wohnen")&&Ui.LivingSleep=="Nach dem Umzug: Doppelbett, gut, Schlafzimmer schlicht. Erholung +8 %."&&Ui.ContextTip=="Wähle „Hier wohnen“, dann schläfst du im Bett","Vorschau Schlafplatz · "+Ui.LivingSleep+" · "+Ui.ContextTip);  // ↳ Komfort 5 % und Raum 3 %, die Kurzhilfe nennt den Umzug.
        ShowPlan();Must(World.HomeDraftModel is {} open&&open.GetAabb().End.Y<Architecture.HomeWall+.2f,"Räume ohne Dach im Reiter Wohnen");  // ↳ Blick von oben in die Räume wie beim Einrichten.
        Hit("Räume weiter");yield return 0;Must(LivingPage==1&&Ui.HasAction("Raum Küche")&&!Ui.HasAction("Raum Bad")&&Ui.Locked("Räume weiter"),"Zweite Seite");  // ↳ Blättern.
        Hit("Raum Küche");yield return 0;Must(LivingRoom==kitchen&&LivingPage==1,"Küche in der Liste gewählt");  // ↳ Wahl über die Zeile.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Raumkarte der Küche.

        // 5 · Wahl auf der Karte: Klick ins Schlafzimmer blättert zurück, Esc hebt die Wahl auf und schließt danach das Fenster.
        World.Focus(new(a.X+7,0,a.Z+3),18);World.Pitch=1.53f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Steil von oben, das Haus links vom Fenster.
        var bedSpot=World.Eye.UnprojectPosition(World.OnGround(new(a.X+2.5f,0,a.Z+1.5f)));Must(!Ui.Covered(bedSpot),$"Schlafzimmer verdeckt {bedSpot}");  // ↳ Bildpunkt im Schlafzimmer.
        MouseAt(bedSpot);QaInput=true;try{_Input(new InputEventMouseButton{Position=bedSpot,ButtonIndex=MouseButton.Left,Pressed=false});}finally{QaInput=false;}yield return 0;  // ↳ Loslassen wie mit der Maus.
        Must(LivingRoom==bedroom&&LivingPage==0&&Ui.HasAction("Raum Schlafzimmer"),$"Klick wählt das Schlafzimmer · {LivingRoom}");  // ↳ Seite folgt der Wahl.
        Desk.Text=120;yield return 0;regions+=Ui.AuditPremium();Desk.Text=text;yield return 0;  // ↳ Längste Raumkarte mit allen Tipps bei 120 %.
        KeyPress(Key.Z,true);yield return 0;Must(!HouseChanged&&LivingRoom==bedroom,"Strg + Z ändert im Reiter Wohnen nichts");  // ↳ Kein Entwurf im Reiter.
        ShowPlan();yield return 0;Shot("wohnen");KeyPress(Key.Escape);yield return 0;Must(LivingRoom<0&&Panel==HouseTool,"Esc hebt die Raumwahl auf");  // ↳ Bildprobe, dann ohne Wahl.

        // 6 · Hier wohnen: kostenlos, Schlafplatz mit Wirkung, danach „Ins Landhaus ziehen“.
        decimal money=V.F.Money;Hit("Hier wohnen");yield return 0;  // ↳ Umzug.
        Must(V.S.MovedIn&&V.LivesInHome&&V.HomeBed?.Id==1&&V.F.Money==money&&Note=="Eingezogen   ·   Du schläfst jetzt im Eigenheim. Das Landhaus bleibt Hauslager und Verkaufsort.","Eingezogen · "+Note);  // ↳ Meldung des Kerns.
        Must(Ui.HasAction("Ins Landhaus ziehen")&&!Ui.Shows("Hier wohnen")&&Ui.LivingSleep=="Schlafplatz im Eigenheim: Doppelbett, gut, Schlafzimmer schlicht. Erholung +8 %."&&Ui.ContextTip=="Klicke einen Raum an und prüfe Nutzung und Wirkung","Schlafplatz nach dem Umzug · "+Ui.LivingSleep);  // ↳ Laufender Wohnort.

        // 7 · Ruhefenster aus dem Reiter: Weg zum Bett, Satz zum Bett, Trinken aus der Spüle auch bei leerem Brunnen.
        V.S.Body=new(60,60,50);V.S.Water.Well=0;  // ↳ Hungrig, durstig und müde, kein Wasser im Brunnen.
        Hit("Im Eigenheim ausruhen");yield return 0;yield return 0;Must(Panel=="day","Ruhefenster aus dem Reiter");  // ↳ Dieselbe Ruhe wie im Hofmenü.
        var rest=V.PlanRest(V.F.Day+(Tomorrow?1:0),WakeMinute);Must(rest!=null&&V.LivesInHome,"Ruhe am Bett geplant");  // ↳ Schlafplatz im Eigenheim.
        Must(Ui.RestWay(rest)==(rest!.Walk>.01?$"Weg zum Bett ca. {Math.Ceiling(rest.Walk)} min":"Du bist am Bett"),"Weg zum Bett · "+Ui.RestWay(rest));  // ↳ Nicht der Heimweg zum Landhaus.
        Must(!Ui.Locked("Mahlzeit")&&!Ui.Locked("Trinken")&&V.HomeRefresh("meal")?.Id==11&&V.HomeRefresh("drink")?.Id==10,"Kochen und Trinken im Eigenheim · "+Ui.TipFor("Trinken"));  // ↳ Herd und Spüle statt Landhaus und Brunnen.
        Hit("Trinken");yield return 0;  // ↳ Leitungswasser.
        Must(Panel==""&&V.Player.Jobs.FirstOrDefault() is {Tool:"drink",Piece:10} sip&&sip.Goal==plan.UseSpot(plan.Item(10)!),"Trinken an der Spüle");Drain();yield return 0;  // ↳ Gang zur Spüle.
        Must(V.S.Water.Well==0&&V.S.Body.Thirst<10&&V.Message=="Getrunken   ·   Spüle","Getrunken ohne Brunnen · "+V.Message);  // ↳ Kein Brunnenwasser.

        // 8 · Kochen im Reiter: am Herd mit Pfanne und Blick zum Herd, danach Essen auf dem Stuhl mit Blick zum Tisch.
        OpenLiving();yield return 0;yield return 0;Must(!Ui.Locked("Im Haus kochen"),"Kochen bereit · "+Ui.TipFor("Im Haus kochen"));  // ↳ Hunger und Geld reichen.
        money=V.F.Money;Hit("Im Haus kochen");yield return 0;Open("");  // ↳ Der Reiter darf offen bleiben, die Probe sieht der Figur zu.
        Must(V.Player.Jobs.FirstOrDefault() is {Tool:"meal",Piece:11},"Kochen am Herd vorgemerkt");  // ↳ Ziel vor dem Holzherd.
        for(int i=0;i<40000&&!(V.Player.Action=="meal"&&V.Player.Work>0);i++)V.Advance(.05/Valley.ClockRate);  // ↳ Weg bis vor den Herd.
        for(int i=0;i<30;i++)yield return 0;var cook=World.Actor(V.Player);  // ↳ Die Haltung blendet über.
        Must(V.Player.Action=="meal"&&cook.DrawnPose=="cook"&&cook.Visible&&cook.Basis.Z.Dot(Vector3.Right)>.9f,$"Am Herd mit Blick nach Osten · {cook.DrawnPose} · {cook.Basis.Z}");  // ↳ Der Herd steht östlich vom Platz.
        World.Focus(new(a.X+6,0,a.Z+4.5f),5);World.Pitch=1.25f;World.Yaw=-.35f;World.Camera(V,0,true);yield return 0;Shot("wohnenkochen");  // ↳ Bildprobe am Herd, steil von Süden über die Wand.
        for(int i=0;i<40000&&V.Player.Jobs.FirstOrDefault()?.Tool=="meal";i++)V.Advance(.05/Valley.ClockRate);  // ↳ Bis das Kochen endet.
        Must(V.Player.Jobs.FirstOrDefault() is {Tool:"dine",Piece:7}&&V.F.Money==money-Valley.MealPrice,"Weiter an den Tisch, 3 € bezahlt");  // ↳ Über die gemeinsame Buchung.
        var chair=plan.Item(7)!;  // ↳ Küchenstuhl vor dem Esstisch, Blick nach Norden.
        foreach(var frame in SeatCheck("Essen am Tisch","wohnenessen",new(chair.X+.5f,0,chair.Z+.5f),Vector3.Forward,.47f))yield return frame;  // ↳ Hinsetzen, Laden und Aufstehen.

        // 9 · Lesen im Ohrensessel mit Blick in den Raum, Duschen ohne sichtbare Figur, Wäsche.
        V.S.Body=V.S.Body with{Fatigue=60};OpenLiving();yield return 0;yield return 0;  // ↳ Müde genug für eine Pause.
        Must(!Ui.Locked("Im Haus lesen")&&!Ui.Locked("Im Haus duschen")&&!Ui.Locked("Im Haus baden"),"Pausen bereit");  // ↳ Alle drei Stücke stehen erreichbar.
        Hit("Im Haus lesen");yield return 0;Open("");Must(V.Player.Jobs.FirstOrDefault() is {Tool:"read",Piece:8},"Lesen im Sessel vorgemerkt");  // ↳ Ohrensessel.
        var armchair=plan.Item(8)!;  // ↳ Sessel in der Nordwestecke des Wohnraums, Blick nach Süden.
        foreach(var frame in SeatCheck("Lesen im Sessel","wohnenlesen",new(armchair.X+.5f,0,armchair.Z+.5f),Vector3.Back,.51f))yield return frame;  // ↳ Vom Platz davor in den Sessel.
        V.S.Body=V.S.Body with{Fatigue=60};OpenLiving();yield return 0;yield return 0;Hit("Im Haus duschen");yield return 0;Open("");  // ↳ Duschen.
        for(int i=0;i<40000&&!(V.Player.Action=="shower"&&V.Player.Work>0);i++)V.Advance(.05/Valley.ClockRate);  // ↳ Bis in die Dusche.
        yield return 0;yield return 0;Must(V.Player.Action=="shower"&&!World.Actor(V.Player).Visible,"Figur unter der Dusche verborgen");  // ↳ Kein Körper in der Kabine.
        Drain();yield return 0;yield return 0;Must(World.Actor(V.Player).Visible&&V.Message.StartsWith("Duschen beendet",StringComparison.Ordinal),"Nach dem Duschen wieder sichtbar · "+V.Message);  // ↳ Vor der Dusche.
        V.Player.SoilMarks=40;OpenLiving();yield return 0;yield return 0;  // ↳ Arbeitsspuren auf der Kleidung.
        Hit("Im Haus Wäsche waschen");yield return 0;Open("");Drain();yield return 0;  // ↳ Wäsche in die Maschine.
        Must(V.Player.SoilMarks==0&&V.Message=="Wäsche gewaschen   ·   Kleidung sauber","Wäsche · "+V.Message);  // ↳ Kleidung sauber.

        // 10 · F1 erklärt den Hausbau, der Auszug bringt Schlaf und Brunnen zurück.
        OpenLiving();yield return 0;KeyPress(Key.F1);yield return 0;  // ↳ Hilfe im Reiter.
        Must(Ui.Explaining&&Ui.GuideTopic==HouseTool,"F1 beim Wohnen · "+Ui.GuideTopic);KeyPress(Key.Escape);yield return 0;  // ↳ Hilfe zum Hausbau.
        Hit("Ins Landhaus ziehen");yield return 0;  // ↳ Auszug.
        Must(!V.S.MovedIn&&!V.LivesInHome&&Note=="Zurück ins Landhaus   ·   Du schläfst wieder im Landhaus."&&Ui.HasAction("Hier wohnen"),"Ausgezogen · "+Note);  // ↳ Haus und Möbel bleiben.
        V.S.Body=V.S.Body with{Thirst=60};V.S.Water.Well=0;Hit("Im Eigenheim ausruhen");yield return 0;yield return 0;  // ↳ Wieder durstig, der Brunnen weiter leer.
        Must(Ui.Locked("Trinken")&&Ui.TipFor("Trinken")=="Im Brunnen fehlt ein Liter Wasser."&&Ui.RestWay(V.PlanRest(V.F.Day+(Tomorrow?1:0),WakeMinute)).StartsWith("Heimweg",StringComparison.Ordinal),"Landhaus und Brunnen nach dem Auszug · "+Ui.TipFor("Trinken"));  // ↳ Wie vor dem Umzug.
        KeyPress(Key.Escape);yield return 0;  // ↳ Ruhefenster zu.

        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK WOHNEN IM SPIEL · Hofsuche „Wohnen“ ohne Haus · Rohbau mit Grund je Handgriff und gesperrtem Umzug · Wohnen am Eigenheim auch bei 120 % Schrift · ",  // ↳ Wege und Sperren.
            $"Räume Schlafzimmer, Bad, Wohnzimmer und Küche mit Wirkung und zwei Seiten, Wahl in der Liste und auf der Karte, Esc · Hier wohnen mit Doppelbett +8 % · ",  // ↳ Räume und Umzug.
            $"Ruhefenster mit Weg zum Bett und Leitungswasser bei leerem Brunnen · Kochen am Herd, Essen auf dem Stuhl und Lesen im Ohrensessel mit Sitzhöhe vor und nach dem Laden · ",  // ↳ Tätigkeiten.
            $"Dusche ohne sichtbare Figur, Wäsche, F1, Auszug zurück zu Landhaus und Brunnen · {regions} Bedienflächen ohne Überlagerung");  // ↳ Rest und Flächen.
    }  // ↳ Ende von LivingChecks

    // Sitzen im Eigenheim: Hingehen, Hinsetzen mit Blick in die Richtung des Stücks, Sitzhöhe und Bodenkontakt, Laden mitten in der
    // Pause und Aufstehen am Platz. Seat ist die Mitte der Sitzzelle, top die Sitzhöhe des Möbelmodells, view der Name der Bildprobe.
    // Oben im Haus nennt floorY die Höhe des Geschossbodens im Hof, auf der die Figur stehen und sitzen muss (BP-021.31).
    IEnumerable<int> SeatCheck(string name,string view,Vector3 seat,Vector3 front,float top,float floorY=float.NaN){  // ↳ Gemeinsam für Stuhl und Sessel in jedem Geschoss.
        var job=V.Player.Jobs[0];double length=Valley.Length(job);  // ↳ Laufender Auftrag am Stück.
        void AdvanceTo(double part){for(int i=0;i<80000&&!(V.Player.Next==null&&V.Player.Action==job.Tool&&V.Player.Work>=length*part);i++)V.Advance(.02/Valley.ClockRate);}  // ↳ Die Figur geht und setzt sich selbst.
        void Sitting(string when){  // ↳ Liest die gezeichnete Figur.
            var actor=World.Actor(V.Player);var hip=seat-front*(float)ChairPosition.HipBack;  // ↳ Becken leicht hinter der Sitzmitte.
            Must(V.Player.Action==job.Tool&&actor.Seated&&actor.DrawnPose=="sit"&&(actor.Position with{Y=0}).DistanceTo(hip)<.02f&&actor.Basis.Z.Dot(front)>.99f,  // ↳ Ort und Blick.
                $"{name} · {when} · sitzt {actor.Seated} · {actor.DrawnPose} · {actor.Position} statt {hip} · Blick {actor.Basis.Z}");  // ↳ Meldet die Lage.
            Must(Math.Abs(actor.HipHeight-top-.085f)<.02f&&Math.Abs(actor.BootSole(0).Y-actor.Position.Y)<.025f&&Math.Abs(actor.BootSole(1).Y-actor.Position.Y)<.025f,  // ↳ Becken auf dem Polster, Stiefel auf dem Boden.
                $"{name} · {when} · Hüfte {actor.HipHeight} statt {top+.085f} · Sohlen {actor.BootSole(0).Y - actor.Position.Y}, {actor.BootSole(1).Y - actor.Position.Y}");  // ↳ Meldet die Höhen.
            Must(float.IsNaN(floorY)||Math.Abs(actor.Position.Y-floorY)<.03f,$"{name} · {when} · Boden {actor.Position.Y} statt {floorY}");  // ↳ Oben steht der Sessel auf dem Boden des Geschosses, nicht auf dem Gelände.
        }  // ↳ Ende von Pose
        AdvanceTo(.5);for(int i=0;i<12;i++)yield return 0;Sitting("Mitte der Pause");  // ↳ Mitten in der Pause.
        World.Focus(seat,5);if(!float.IsNaN(floorY))World.Track(V.Player);World.Pitch=1.25f;World.Yaw=-.35f;World.Camera(V,0,true);yield return 0;Shot(view);  // ↳ Bildprobe des Sitzplatzes, steil von Süden über die Wand, oben mit der Kamera an der Figur im Geschoss.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;Open("");for(int i=0;i<12;i++)yield return 0;Sitting("nach dem Laden");  // ↳ Figur neu gebaut, derselbe Sitz.
        Paused=false;Drain();for(int i=0;i<12;i++)yield return 0;  // ↳ Bis zum Ende der Pause.
        Must(!World.Actor(V.Player).Seated&&V.Player.At==job.Goal&&V.Message.Contains("beendet",StringComparison.Ordinal),$"{name} · aufgestanden · {V.Message}");  // ↳ Steht wieder am Platz.
    }  // ↳ Ende von SeatCheck
}  // ↳ Ende von Main
