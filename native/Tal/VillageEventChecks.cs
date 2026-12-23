using Godot;  // ↳ Nutzt Suchfeld und Szenenbaum von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um das Dorfleben.
{  // ↳ Beginn von Main
    // Dorfleben im Client (BP-088.01, BP-088.02). Geprüft werden der Dorfkalender ohne Termin mit den kommenden Terminen,
    // die Hofpost am Vorabend, deren Karte und Posteingang in den Kalender führen, die Zeile im Talboten als Verweis, die
    // Hofsuche, „Zeigen“ am heutigen Termin, der Festschmuck nach Uhrzeit (Girlanden, Marktstände, Planwagen über Nacht,
    // Abbau), das geschmückte Jahreszeitenfest, die Bauweise aller Mittelstücke und die Regeln für Bedienelemente. Das
    // Ansehen ändert den Spielstand nicht. Mit --tal-view und --tal-diagnose=<Name> entstehen Bilder zur Sichtprüfung.
    // BP-088.07 · Dazu der Ausblick auf das nächste Fest im Kalender, die Festtafel des großen Fests, das stille Fest ohne
    // Girlanden und Herkunft und Anlass beider Formen im Kalender. BP-088.08 · Die Hofpost nennt den Anlass des Markttags und
    // die Dorfschau den Programmpunkt des Fests aus Dorfkalender.psv, beide ganz im Fenster „Meldung“.
    IEnumerable<int> VillageEventChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Dorfleben";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.NewFarm(263,"Probe",false));Open("");yield return 0;  // ↳ Ein neuer Hof mit Dorfplatz und Gasthof.
        void Night(){var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();}  // ↳ Tageswechsel mit Hofpost am Morgen.
        void Until(Func<bool> done,string what){for(int i=0;i<9000&&!done();i++)V.Advance(.1);Must(done(),what);ObserveHof();}  // ↳ Spielt bis zur Uhrzeit.
        void Look(Vector3 at,float distance,float pitch,float yaw){Open("");World.Follow=false;World.Focus(at,distance);World.Pitch=pitch;World.Yaw=yaw;World.Camera(V,0,true);}  // ↳ Kamera für die Sichtprüfung.
        const float span=347;  // ↳ Breite der Seitenkarte wie Span im Fenster.
        void Fits(string text,int size,float width,string where,bool serif=false)=>  // ↳ Misst einen Text in der Schrift des Fensters.
            Must(Ui.SkyWidth(text,size,serif)<=width,$"Text passt nicht · {where} · {text}");  // ↳ Nennt Ort und Text.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        Must(V.VillageLife&&V.LeadEvents(true).Ok,"Spielleitung übernimmt den Dorfkalender");  // ↳ Der Dorfrat plant dann nicht dazwischen.
        int market=V.F.Day+2,trader=V.F.Day+5;  // ↳ Markttag übermorgen, Wanderhändler drei Tage später.
        Must(V.ScheduleEvent("markttag",market).Ok&&V.ScheduleEvent("haendler",trader).Ok,"Markttag und Wanderhändler geplant");  // ↳ Über dieselbe Schnittstelle wie die Spielleitung.
        var untouched=ValleyStore.Encode(V);yield return 0;  // ↳ Spielstand vor dem Ansehen.

        // Ohne Termin: kein Schmuck. Der Kalender nennt Markttag, Wanderhändler und das nächste Jahreszeitenfest.
        Must(World.FestivalShown==""&&World.FestivalNode==null,"Ohne Termin kein Festschmuck");  // ↳ Heute ist nichts.
        Open("events");yield return 0;yield return 0;  // ↳ Öffnet den Dorfkalender.
        Must(Panel=="events"&&Ui.CalendarRows.Take(2).Select(e=>e.Key).SequenceEqual(["markttag","haendler"])&&Ui.CalendarRows.Any(e=>e.Spec.Fixed),  // ↳ Kommende Termine in fester Folge.
            "Kalender mit Markttag, Wanderhändler und Fest");  // ↳ Nennt den Befund.
        Must(Ui.HasAction("Zum Talboten")&&Ui.HasAction("Dorfschau")&&!Ui.HasAction("Termin zeigen"),"Wege im Kalender ohne heutigen Termin");  // ↳ Zeigen nur mit Termin.
        foreach(var e in Ui.CalendarRows){  // ↳ Jede Zeile der Liste.
            Fits(e.Name,17,span-180,"Name in der Liste");  // ↳ Name neben dem Tag.
            Fits($"in {Math.Max(10,e.Start-V.F.Day)} Tagen",14,90,"Abstand in der Liste");  // ↳ Längste Form mit zweistelligem Abstand.
            Fits($"{e.Spec.Spot}   ·   {e.Spec.Open/60} bis {e.Spec.Close/60} Uhr",14,span-90,"Ort und Zeit in der Liste");  // ↳ Zweite Zeile.
        }  // ↳ Ende von Schleife über CalendarRows
        Fits("Es plant der Dorfrat, jeden Morgen für 4 Tage später.",14,span,"Planer");  // ↳ Längere der beiden Planerzeilen.
        // BP-088.07 · Ohne Termin zeigt der Kalender den Ausblick auf das nächste Fest. Auch die längsten Lagen passen über die
        // Trennlinie.
        var coming=V.NextFestival(V.F.Day+1)!;  // ↳ Das erste Jahreszeitenfest.
        Must(Ui.CalendarOutlook==V.FeastLine(coming.Start)&&Ui.CalendarOutlookLines<=Ui.CalendarOutlookRoom&&  // ↳ Derselbe Satz wie im Kern, ungekürzt.
            Ui.CalendarOutlook==$"{coming.Name} in {coming.Start-V.F.Day} Tagen: Verkauft dein Hof bis Tag {coming.Start-2} noch {Valley.FeastPlenty(V.F.Options.Length)} Stück, feiert das Dorf groß.",  // ↳ Ziel für ein großes Fest.
            "Ausblick auf das Fest · "+Ui.CalendarOutlook);  // ↳ Nennt den Satz.
        foreach(var longest in new[]{"Erntedankfest in 13 Tagen: Wegen des Dauerregens feiert das Dorf still, außer dein Hof verkauft bis Tag 1118 noch 65 Stück.",  // ↳ Längste stille Lage.
            "Erntedankfest in 13 Tagen: Dein Hof versorgt das Tal trotz des Dauerregens. Mit 130 weiteren Stück bis Tag 1118 feiert das Dorf groß.",  // ↳ Längste Lage mit Dank.
            "Morgen großes Frühlingsfest. Trotz des Dauerregens hat dein Hof das Tal in diesem Frühling mit 9999 Stück beliefert.",  // ↳ Längster Vorabend groß.
            "Morgen Erntedankfest wie gewohnt. Dein Hof hat das Tal trotz des Dauerregens mit 9999 Stück versorgt."})  // ↳ Längster Vorabend mit Dank.
            Must(Ui.Rows(longest,span,15).Count<=Ui.CalendarOutlookRoom,$"Ausblick passt nicht in {Ui.CalendarOutlookRoom} Zeilen · {longest}");  // ↳ Keine Auslassung.
        // BP-088.08 · Jeder Anlass und jeder Programmpunkt steht auch in der längsten Meldung ganz im Fenster „Meldung“. Die
        // Meldungen sind Obergrenzen aus den längsten Teilen: Händler mit zwei Waren, großes Fest mit dem längsten Schmuck und Grund.
        string wide=Valley.WareList(Valley.Content.Goods.Where(g=>!Valley.Content.Recipe(g.Key)&&g.Value.Base>0).OrderByDescending(g=>g.Value.Name.Length).Take(2).Select(g=>g.Key).ToList());  // ↳ Die zwei längsten Warennamen.
        foreach(var row in CalendarBook.All)  // ↳ Jeder Satz der Tabelle.
            Must(Ui.NoteFits(Valley.EventSpec(row.Kind)!.Fixed  // ↳ Programmpunkt hinter der Ankündigung am Schautag, sonst Anlass in der Hofpost.
                ?"Dorfschau · Heute ist Erntedankschau · Reiche bis zum Abend je Klasse ein Stück aus dem Hoflager ein. Die Wertung steht sofort in der Hofchronik. Dazu ist großes "+  // ↳ Längste Ankündigung der Dorfschau.
                    "Erntedankfest auf dem Dorfplatz ab 14 Uhr: Festtafel, Lampions und Wimpel über dem Platz. Trotz des Dauerregens hat dein Hof das Tal in diesem Frühling mit 9999 Stück beliefert. "+row.Text  // ↳ Längster Schmuck und Grund.
                :$"Dorfleben · Morgen kommt der Wanderhändler für 2 Tage zum Gasthof, jeweils von 9 bis 17 Uhr. Gefragt sind {wide}. {row.Text} Gäste von auswärts bringen den Haushalten mehr Lohn."),  // ↳ Längste Hofpost.
                "Meldung passt nicht ins Fenster „Meldung“ · "+row.Text);  // ↳ Nennt den Satz.
        Must(!Ui.NoteFits(string.Join(" ",Enumerable.Repeat("Dorfleben",160))),"Fenster „Meldung“ erkennt zu lange Texte");  // ↳ Gegenprobe der Messung.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Trefferflächen ohne Überlagerung, Beschriftung ungekürzt.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen legt nichts an.

        // Vorabend: Die Hofpost kündigt den Markttag an. Karte, Posteingang, Talbote und Hofsuche führen in den Kalender.
        // Sagt der Wetterbericht für den Markttag Regen an, verlegt das Dorf ihn vorher (BP-088.04). Dann nennt die Hofpost
        // den neuen Tag, der Kalender zeigt ihn als verlegt, und die Probe folgt ihm an seinen Vorabend.
        Night();yield return 0;  // ↳ Morgen des ersten Vortags.
        bool shifted=V.EventOn(market)==null;  // ↳ Hat Regen den Markttag verlegt?
        if(shifted){  // ↳ Auf Weltzahl 263 ist für den Markttag Regen angesagt.
            var moved=V.EventsAhead(V.F.Day,V.F.Day+Valley.EventHorizon).First(e=>e.Key=="markttag");  // ↳ Neuer Tag des Markttags.
            var shift=News.FirstOrDefault(n=>n.Path=="events"&&n.Day==V.F.Day);  // ↳ Meldung des Dorflebens von heute.
            Must(moved.From==market&&shift!=null&&shift.Text.StartsWith("Dorfleben · Markttag verlegt: Für morgen ist Regen angesagt. Neuer Termin",StringComparison.Ordinal),  // ↳ Was, warum und wann neu.
                "Hofpost zum verlegten Markttag · "+shift?.Text);  // ↳ Nennt die Meldung.
            Open("events");yield return 0;yield return 0;  // ↳ Kalender mit dem verlegten Markttag.
            Must(Ui.CalendarRows.FirstOrDefault() is {Key:"markttag",Moved:true},"Kalender zeigt den verlegten Markttag");  // ↳ Erste Zeile der Liste.
            Fits($"{moved.Spec.Spot}   ·   8 bis 13 Uhr   ·   verlegt",14,span-90,"verlegter Termin in der Liste");Ui.AuditFaces();  // ↳ Zweite Zeile ungekürzt.
            Open("");yield return 0;  // ↳ Schließt das Fenster.
            market=moved.Start;  // ↳ Die Probe folgt dem neuen Tag.
            while(V.F.Day<market-1){Night();yield return 0;}  // ↳ Bis zum neuen Vorabend.
        }  // ↳ Ende von Bedingung shifted
        var notice=News.FirstOrDefault(n=>n.Path=="events"&&n.Day==V.F.Day);  // ↳ Meldung des Dorflebens von heute.
        Must(notice!=null&&notice.Text.StartsWith("Dorfleben · Morgen ist Markttag auf dem Dorfplatz von 8 bis 13 Uhr.",StringComparison.Ordinal),"Hofpost am Vorabend");  // ↳ Was, wo und wann zuerst.
        Must(notice!.Text.Contains(" "+V.EventCause(V.EventOn(market)!)+" Gäste von auswärts",StringComparison.Ordinal)&&Ui.NoteFits(notice.Text),  // ↳ Anlass nach Jahreszeit und Jahr (BP-088.08), ganz im Fenster „Meldung“.
            "Hofpost mit Anlass aus dem Dorfkalender · "+notice.Text);  // ↳ Nennt die Meldung.
        Ui.ForgetAnnouncements();Ui.Present(notice!);Open("");yield return 0;yield return 0;  // ↳ Zeigt genau diese Karte.
        Must(Ui.CardPath=="events"&&Ui.HasAction("Meldung ansehen"),"Karte zur Hofpost · "+Ui.CardPath);  // ↳ Die Karte steht.
        Hit("Meldung ansehen");yield return 0;yield return 0;  // ↳ Folgt der Karte.
        Must(Panel=="events","Karte öffnet den Dorfkalender");  // ↳ Der Kalender ist offen.
        Open("inbox");yield return 0;Choose("notice",5);yield return 0;  // ↳ Posteingang, Filter Handel.
        Must(Ui.HasAction("Zum Kalender"),"Posteingang mit Weg zum Kalender");  // ↳ Die Zeile hat den Weg.
        Hit("Zum Kalender");yield return 0;yield return 0;  // ↳ Folgt dem Weg.
        Must(Panel=="events","Posteingang öffnet den Dorfkalender");  // ↳ Der Kalender ist offen.
        Open("paper");yield return 0;yield return 0;  // ↳ Talbote.
        var head=V.EventHeadline();  // ↳ Zeile des Dorflebens.
        Must(head.Head=="Dorfleben · Morgen Markttag"&&Ui.HasAction("Dorfkalender"),"Talbote mit Verweis zum Dorfkalender · "+head.Head);  // ↳ Kopf als Verweis.
        Fits(head.Detail,15,span,"Ort und Zeit im Talboten");  // ↳ Zeile unter dem Verweis.
        regions+=Ui.AuditPremium();  // ↳ Der Talbote bleibt ohne Überlagerung.
        Hit("Dorfkalender");yield return 0;yield return 0;  // ↳ Folgt dem Verweis.
        Must(Panel=="events","Talbote öffnet den Dorfkalender");  // ↳ Der Kalender ist offen.
        Open("find");yield return 0;  // ↳ Hofsuche.
        var global=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld.
        global.GrabFocus();global.Text="Markttag";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Sucht mit einem Wort aus dem Spiel.
        Hit("Treffer Dorfkalender");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="events","Hofsuche führt zum Dorfkalender");  // ↳ Der Kalender ist offen.
        Open("");yield return 0;  // ↳ Schließt das Fenster.

        // Markttag: Am frühen Morgen hängen nur die Girlanden, zur Marktzeit stehen die Stände, danach sind sie fort.
        Night();yield return 0;yield return 0;  // ↳ Morgen des Markttags.
        var today=V.EventToday!;  // ↳ Der Markttag, die folgende Prüfung schließt null aus.
        Must(today is {Key:"markttag"}&&today.Start==market,"Heute ist Markttag");  // ↳ Termin wie geplant.
        int garlands=V.EventGarlands(today).Count;  // ↳ Girlanden zwischen den Dorflaternen.
        Must(garlands>=2&&V.F.Minutes<today.Spec.Open-45&&World.FestivalShown==$"markttag|{market}|1"&&World.FestivalPieces==garlands,$"Am frühen Morgen nur Girlanden · {World.FestivalShown} · Minute {V.F.Minutes:0}");  // ↳ Stände noch nicht aufgebaut.
        Until(()=>V.F.Minutes>=600,"Zehn Uhr am Markttag");yield return 0;yield return 0;  // ↳ Mitten in der Marktzeit.
        var stalls=V.EventStage(today);  // ↳ Stellplätze aus dem Kern.
        Must(stalls.Count>=1&&stalls.All(p=>p.Kind=="stand")&&World.FestivalShown==$"markttag|{market}|2"&&World.FestivalPieces==garlands+stalls.Count&&World.FestivalGlows==0,  // ↳ Stände und Girlanden, keine Lichter.
            "Marktstände zur Marktzeit · "+World.FestivalShown);  // ↳ Nennt den gezeigten Schmuck.
        Must(World.FestivalNode?.GetNodeOrNull<MeshInstance3D>("Schmuck")?.Mesh?.GetSurfaceCount()>0&&World.FestivalNode.GetNodeOrNull("Festlichter")==null,"Schmuck im Szenenbaum");  // ↳ Ein Netz, keine Lichter.
        Open("");Focus(V.Market);World.Camera(V,0,true);yield return 0;yield return 0;Shot("dorffest-markttag");  // ↳ Bild wie nach „Zeigen“ zur Sichtprüfung.
        Look(WorldView.Locate(V.Market)+new Vector3(0,0,2),30,1.05f,0);yield return 0;yield return 0;Shot("dorffest-platz");  // ↳ Der ganze Platz von oben.
        Open("events");yield return 0;yield return 0;  // ↳ Kalender am Markttag.
        Must(Ui.HasAction("Termin zeigen")&&Ui.Faces.Any(f=>f.Id=="Termin zeigen"&&f.Role==FaceRole.Secondary),"Zeigen am heutigen Termin als Platte");  // ↳ Kamera zum Ort, darum kein Verweis mit Pfeil (BP-105.05).
        Fits(today.Name,26,span-118,"Name heute",true);Fits($"{today.Spec.Spot}   ·   8 bis 13 Uhr"+(today.Moved?"   ·   verlegt":""),16,span,"Ort heute");Fits(today.Spec.Look,14,span,"Schmuck heute");  // ↳ Zeilen des heutigen Termins.
        Fits($"Auf dem Dorfplatz: {V.Buyers.Count()} von {V.Buyers.Count()} Haushalten",15,span,"Lage heute");  // ↳ Zeile zu den Haushalten.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster mit Termin.
        Hit("Termin zeigen");yield return 0;  // ↳ Kamera zum Dorfplatz.
        Must(Panel=="events"&&Selected==V.Market.Id,"Zeigen führt zum Fachmarkt, das Fenster bleibt offen");  // ↳ Fenster und Wahl bleiben.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Until(()=>V.F.Minutes>=today.Spec.Close+65,"Nach dem Markt");yield return 0;yield return 0;  // ↳ Eine Stunde nach Marktschluss.
        Must(World.FestivalShown==$"markttag|{market}|1"&&World.FestivalPieces==garlands,"Stände nach dem Markt abgebaut");  // ↳ Girlanden bleiben bis Mitternacht.

        // Wanderhändler: Der Planwagen steht vom Morgen des ersten bis zum Abend des letzten Tages vor dem Gasthof.
        while(V.F.Day<trader){Night();yield return 0;}  // ↳ Bis zum ersten Händlertag.
        yield return 0;  // ↳ Ein Bild für den Schmuck.
        Must(World.FestivalShown=="",$"Vor der Ankunft kein Wagen · {World.FestivalShown} · Minute {V.F.Minutes:0}");  // ↳ Früh am Morgen ist er noch unterwegs.
        Until(()=>V.F.Minutes>=600,"Zehn Uhr beim Händler");yield return 0;yield return 0;  // ↳ Während der Öffnungszeit.
        var wagon=V.EventStage(V.EventToday!);  // ↳ Stellplatz aus dem Kern.
        Must(wagon.Count==1&&wagon[0].Kind=="wagen"&&V.EventGarlands(V.EventToday!).Count==0&&World.FestivalShown==$"haendler|{trader}|2"&&World.FestivalPieces==1,  // ↳ Ein Wagen, keine Girlanden.
            "Planwagen am Gasthof · "+World.FestivalShown);  // ↳ Nennt den gezeigten Schmuck.
        var inn=V.S.Sites.First(s=>s.Kind=="inn");  // ↳ Der Gasthof.
        Must(Math.Abs(wagon[0].X-inn.Door.X-.5)+Math.Abs(wagon[0].Z-inn.Door.Z-.5)<=6,"Wagen vor dem Gasthof");  // ↳ Nah an der Tür.
        Open("");Focus(inn);World.Camera(V,0,true);yield return 0;yield return 0;Shot("dorffest-haendler");  // ↳ Bild wie nach „Zeigen“ zur Sichtprüfung.
        Night();yield return 0;yield return 0;  // ↳ Zweiter Händlertag, früh am Morgen.
        Must(World.FestivalShown==$"haendler|{trader}|2","Wagen bleibt über Nacht");  // ↳ Der Händler übernachtet im Gasthof.
        Night();yield return 0;yield return 0;  // ↳ Der Tag danach.
        Must(World.FestivalShown==""&&World.FestivalNode==null,"Wagen abgefahren");  // ↳ Kein Schmuck ohne Termin.

        // Alle Mittelstücke, Stand und Wagen bauen sich, Lichter nur beim Sommerfest und Lichtermarkt.
        foreach(var key in new[]{"fruehlingsfest","sommerfest","erntedankfest","lichtermarkt","markttag"}){  // ↳ Jede Art einmal.
            var (dress,lights,glows)=Architecture.Festival(key,[(new Vector3(0,2.7f,0),new Vector3(10,2.7f,3))],[("mast",Vector3.Zero,0),("stand",new(4,0,0),90),("wagen",new(8,0,0),180),("tafel",new(12,0,0),90)]);  // ↳ Girlande, Mittelstück, Stand, Wagen und Festtafel.
            bool lit=key is "sommerfest" or "lichtermarkt";  // ↳ Feste mit Lichtern.
            Must(dress.GetSurfaceCount()>0&&(lights!=null)==lit&&(glows>0)==lit,$"Festschmuck {key}");  // ↳ Netze wie erwartet.
        }  // ↳ Ende von Schleife über Arten

        // Das erste Jahreszeitenfest: Girlanden und Mittelstück den ganzen Tag.
        var fest=V.NextFestival(V.F.Day)!;  // ↳ Das nächste Fest.
        while(V.F.Day<fest.Start){Night();yield return 0;}  // ↳ Bis zum Festtag.
        var show=News.FirstOrDefault(n=>n.Day==V.F.Day&&n.Text.StartsWith("Dorfschau · Heute ist ",StringComparison.Ordinal));  // ↳ Ankündigung der Dorfschau am Festtag.
        Must(show!=null&&V.FeastProgramme(fest.Start) is {Length:>0} item&&show.Text.Contains(item,StringComparison.Ordinal)&&Ui.NoteFits(show.Text),  // ↳ Programmpunkt des Fests (BP-088.08), ganz im Fenster „Meldung“.
            "Dorfschau mit Programmpunkt · "+show?.Text);  // ↳ Nennt die Meldung.
        yield return 0;yield return 0;  // ↳ Bilder für den Schmuck.
        var mast=V.EventStage(fest);  // ↳ Mittelstück aus dem Kern.
        Must(mast.Count==1&&mast[0].Kind=="mast"&&World.FestivalShown==$"{fest.Key}|{fest.Start}|2"&&World.FestivalPieces==V.EventGarlands(fest).Count+1,  // ↳ Girlanden und Mittelstück.
            $"{fest.Name} geschmückt · "+World.FestivalShown);  // ↳ Nennt den gezeigten Schmuck.
        Until(()=>V.F.Minutes>=660,"Elf Uhr am Festtag");yield return 0;  // ↳ Helles Licht.
        Open("");Focus(V.Market);World.Camera(V,0,true);yield return 0;yield return 0;Shot("dorffest-fest");  // ↳ Bild wie nach „Zeigen“ zur Sichtprüfung.
        Look(new((float)mast[0].X,0,(float)mast[0].Z),13,.3f,.9f);yield return 0;yield return 0;Shot("dorffest-mast");  // ↳ Mittelstück aus der Nähe, vom Platz her ohne Baumkrone davor.

        // BP-088.07 · Großes und stilles Fest. Die Probe setzt die Form für den laufenden Schautag ein, wie sie der Vorabend
        // festlegt. Schmuck und Kalender folgen im nächsten Zehn-Minuten-Fenster.
        int dressed=World.FestivalPieces;var book=V.S.Events??=new();int plenty=Valley.FeastPlenty(V.F.Options.Length);  // ↳ Schmuck des gewohnten Fests und Schwelle.
        book.Feasts=[new(fest.Start,"gross",plenty,"")];  // ↳ Großes Fest nach 60 verkauften Stück.
        Until(()=>V.F.Minutes>=690,"Halb zwölf am Festtag");yield return 0;yield return 0;  // ↳ Nächstes Fenster.
        var big=V.EventToday!;var laid=V.EventStage(big);  // ↳ Mittelstück und Festtafel.
        Must(big.Spec.Form=="gross"&&laid.Count==2&&laid[0]==mast[0]&&laid[1].Kind=="tafel"&&World.FestivalShown==$"{fest.Key}|{fest.Start}|2|gross"&&World.FestivalPieces==dressed+1,  // ↳ Tafel neben dem Mittelstück.
            "Festtafel beim großen Fest · "+World.FestivalShown);  // ↳ Nennt den Schmuck.
        Open("events");yield return 0;yield return 0;  // ↳ Kalender am großen Fest.
        Must(Ui.EventOrigin(big)==$"Großes Jahreszeitenfest zur {V.ShowName(fest.Start)}"&&Ui.EventNote(big)==$"Anlass: {plenty} Stück vom Hof in diesem Frühling",  // ↳ Form und Anlass.
            $"Kalender beim großen Fest · {Ui.EventOrigin(big)} · {Ui.EventNote(big)}");  // ↳ Nennt die Zeilen.
        Fits(Ui.EventOrigin(big),14,span,"Herkunft groß");Fits("Anlass: 9999 Stück vom Hof trotz des Dauerregens",14,span,"längster Anlass");  // ↳ Zeilen ungekürzt.
        string offer=$"Gäste von auswärts: Die Haushalte verdienen heute Abend {big.Spec.Guests-100} % mehr. Gefragt sind {Valley.WareList(big.Wares)}, Nachfrage {Valley.PushText(big.Spec.Push)}.";  // ↳ Absatz mit drei Waren.
        Must(big.Wares.Count==3&&Ui.Rows(offer,span,15).Count<=3,"Drei Waren in drei Zeilen · "+offer);  // ↳ Ohne Auslassung.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster mit Form.
        Look(new((float)laid[1].X,0,(float)laid[1].Z),9,.42f,.7f);yield return 0;yield return 0;Shot("dorffest-tafel");  // ↳ Festtafel aus der Nähe zur Sichtprüfung.
        book.Feasts=[new(fest.Start,"still",0,"duerre")];  // ↳ Stilles Fest nach einer Dürre.
        Until(()=>V.F.Minutes>=720,"Zwölf Uhr am Festtag");yield return 0;yield return 0;  // ↳ Nächstes Fenster.
        var calm=V.EventToday!;  // ↳ Dasselbe Fest still.
        Must(calm.Spec.Form=="still"&&V.EventGarlands(calm).Count==0&&V.EventStage(calm).SequenceEqual(mast)&&World.FestivalShown==$"{fest.Key}|{fest.Start}|2|still"&&World.FestivalPieces==1,  // ↳ Nur das Mittelstück.
            "Stilles Fest ohne Girlanden · "+World.FestivalShown);  // ↳ Nennt den Schmuck.
        Open("events");yield return 0;yield return 0;  // ↳ Kalender am stillen Fest.
        Must(Ui.EventOrigin(calm)==$"Stilles Jahreszeitenfest zur {V.ShowName(fest.Start)}"&&Ui.EventNote(calm)=="Anlass: Dürre in diesem Frühling",  // ↳ Form und Anlass.
            $"Kalender beim stillen Fest · {Ui.EventOrigin(calm)} · {Ui.EventNote(calm)}");  // ↳ Nennt die Zeilen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster mit Form.
        Open("");Focus(V.Market);World.Camera(V,0,true);yield return 0;yield return 0;Shot("dorffest-still");  // ↳ Platz ohne Girlanden zur Sichtprüfung.
        book.Feasts=null;  // ↳ Zurück zum gewohnten Fest.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK DORFFEST · Kalender mit kommenden Terminen, Hofpost-Karte, Posteingang, Talbote und Hofsuche führen hinein, Zeigen am Termin als Platte · "+  // ↳ Meldet das Ergebnis.
            (shifted?"Markttag wegen Regen verlegt mit Hofpost und Kalender · ":"")+  // ↳ Nennt den verlegten Markttag, wenn der Wetterbericht ihn brachte.
            $"Markttag mit {garlands} Girlanden und {stalls.Count} Ständen nach Uhrzeit, Planwagen über Nacht und Abbau · {fest.Name} mit Mittelstück · "+  // ↳ Zählt den Schmuck.
            $"Ausblick auf das Fest, großes Fest mit Festtafel und stilles ohne Girlanden mit Anlass im Kalender · Anlass des Markttags und Programmpunkt des Fests aus dem Dorfkalender "+  // ↳ BP-088.07 und BP-088.08.
            $"ungekürzt in der Hofpost, alle {CalendarBook.All.Count} Sätze auch in der längsten Meldung · {regions} Bedienflächen ohne Überlagerung · Ansehen ohne Wirkung");  // ↳ Ende der Ergebniszeile.
    }  // ↳ Ende von VillageEventChecks
}  // ↳ Ende von Main
