using Godot;  // ↳ Nutzt Suchfeld, Netze und Szenenbaum von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Dorfprojekte.
{  // ↳ Beginn von Main
    // Dorfprojekte im Client (BP-088.05). Geprüft werden das Fenster vor dem Aufruf ohne Gaben, der Aufruf in der Hofpost
    // mit Karte, Posteingang, Talbote, Dorfkalender und Hofsuche als Einstiege, Geld- und Warengaben über die Zeilen mit
    // den Sperrgründen des Kerns, knappe Ware, Bau und Einweihung, der Reiter „Eingeweiht“, die Markthütten im Bild und
    // am Markttag mit Ware statt der Stände, nach allen sieben Vorhaben Blumenkübel, Tränke, Lichterketten, Terrasse und
    // Schild, die Bauweise aller Bauten und die Regeln für Bedienelemente. Mit --tal-view und --tal-diagnose=<Name>
    // entstehen Bilder zur Sichtprüfung.
    IEnumerable<int> ProjectChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Dorfprojekte";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.NewFarm(263,"Probe",false));Open("");yield return 0;  // ↳ Ein neuer Hof mit Dorfplatz, Gasthof und Café.
        void Night(){var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();}  // ↳ Tageswechsel mit Hofpost am Morgen.
        void Until(Func<bool> done,string what){for(int i=0;i<9000&&!done();i++)V.Advance(.1);Must(done(),what);ObserveHof();}  // ↳ Spielt bis zur Uhrzeit.
        void Look(Vector3 at,float distance,float pitch,float yaw){Open("");World.Follow=false;World.Focus(at,distance);World.Pitch=pitch;World.Yaw=yaw;World.Camera(V,0,true);}  // ↳ Kamera für die Sichtprüfung.
        const float span=347;  // ↳ Breite der Seitenkarte wie Span im Fenster.
        void Fits(string text,int size,float width,string where,bool serif=false)=>  // ↳ Misst einen Text in der Schrift des Fensters.
            Must(Ui.SkyWidth(text,size,serif)<=width,$"Text passt nicht · {where} · {text}");  // ↳ Nennt Ort und Text.
        static string Ware(string cls)=>ShowBook.Class(cls)!.Items.First(k=>Valley.Produce(k)&&Valley.Content.Goods.ContainsKey(k)&&Valley.ShelfLife(k)>=3);  // ↳ Erste passende Ware der Klasse wie in der Kernprobe.
        void Later(){V.Advance(10/Valley.ClockRate);ObserveHof();}  // ↳ Zehn Spielminuten, damit das Fenster den freien Bestand neu zählt.
        // Legt Ware ins Hoflager wie FarmFixtures.Stock: je Stück eine Charge, zuerst in den Korb, dann ins Haus, ohne Buchung.
        void Put(string k,int n){for(int i=0;i<n;i++){(V.F.Free(true)>0?V.F.Bag:V.F.House)[k][1]++;V.S.Lots.Add(new(V.F.Next++,k,1,1,V.F.Day,V.F.Day+Valley.ShelfLife(k)-1));}}  // ↳ Menge und Chargen bleiben gleich.
        // Gibt dem sammelnden Vorhaben alles, was fehlt, über die Befehle des Kerns, mit Ware und Geld aus der Probe.
        void GiveAll(){  // ↳ Wie ProjectTests.GiveAll, ohne Fensterwege.
            var now=V.ProjectNow!;  // ↳ Das sammelnde Vorhaben.
            V.F.Money=Math.Max(V.F.Money,now.MoneyLeft+500);  // ↳ Spielraum in der Kasse, eingelegt ohne Buchung.
            foreach(var (cls,_) in now.Spec.Baskets)Put(Ware(cls),now.Left(cls));  // ↳ Je Korb die fehlenden Stück.
            if(now.MoneyLeft>0)Must(V.GiveProjectMoney(now.MoneyLeft).Ok,"Geld für "+now.Spec.Name);  // ↳ Der ganze Rest.
            foreach(var (cls,_) in now.Spec.Baskets)if(V.ProjectNow!.Left(cls) is >0 and var left)Must(V.GiveProjectGoods(cls,left).Ok,$"{cls} für {now.Spec.Name}");  // ↳ Jeder Korb bis zum Rand.
            Must(V.ProjectNow is {Phase:"baut"} done&&done.Spec==now.Spec,"Alles beisammen für "+now.Spec.Name);  // ↳ Der Bau beginnt.
        }  // ↳ Ende von GiveAll
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        Must(V.VillageLife&&V.LeadEvents(true).Ok,"Spielleitung übernimmt den Dorfkalender");  // ↳ Der Dorfrat plant keine Markttage dazwischen.
        var first=Valley.ProjectCatalog[0];  // ↳ Die Markthütten.
        foreach(var spec in Valley.ProjectCatalog){  // ↳ Feste Zeilen aller Vorhaben im Fenster.
            Fits(spec.Name,26,span-118,"Name",true);Fits($"{spec.Spot}   ·   Wunsch von {V.ProjectText(spec,"{wer}")}",15,span,"Ort");  // ↳ Kopf des Reiters „Vorhaben“.
            Fits($"noch {Euro.Show(spec.Money)}",13,span-160,"Geld");Fits($"{spec.Spot}   ·   eingeweiht an Tag 999",14,span-24,"Kasten");  // ↳ Geldzeile und Kasten im Reiter „Eingeweiht“.
            foreach(var b in spec.Baskets){Fits(ShowBook.Class(b.Class)!.Name,15,span-160,"Klasse");Fits($"noch {b.Count} von {b.Count}   ·   999 frei",13,span-160,"Stand");}  // ↳ Zeilen der Körbe.
            foreach(var line in new[]{$"Dorfprojekt · Aufruf {spec.Name}",$"Dorfprojekt · {spec.Name} im Bau",$"Dorfprojekt · Einweihung {spec.Name}"})Fits(line,16,span-25,"Talbote");  // ↳ Verweise im Talboten mit Pfeil.
            Fits(spec.Short,15,span,"Wirkung im Talboten");Fits($"Gesucht: {Euro.Show(spec.Money)} und {spec.Pieces} Stück Hofware",15,span,"Bedarf im Talboten");  // ↳ Zeilen unter dem Verweis.
        }  // ↳ Ende von Schleife über den Katalog
        var untouched=ValleyStore.Encode(V);yield return 0;  // ↳ Spielstand vor dem Ansehen.

        // Vor dem Aufruf: Das Fenster nennt das nächste Vorhaben ohne Gaben, der Reiter „Eingeweiht“ ist noch leer.
        Ui.OpenProject();yield return 0;yield return 0;  // ↳ Öffnet das Fenster.
        Must(Panel=="projekt"&&V.ProjectNow is {Phase:"wartet",Index:0}&&Ui.HasAction("Dorfprojekt zeigen")&&Ui.HasAction("Dorfprojekt Eingeweiht")&&  // ↳ Vorhaben mit Ort und Reitern.
            !Ui.HasAction("Dorfprojekt Geld Rest")&&Ui.TipFor("Dorfprojekt Geld Rest")=="","Vor dem Aufruf ohne Gaben");  // ↳ Keine Schaltflächen für Gaben.
        Fits(Ui.ProjectPhase(V.ProjectNow!),15,span,"Phase vor dem Aufruf");  // ↳ Kopfzeile mit Tag des Aufrufs.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Trefferflächen ohne Überlagerung, Beschriftung ungekürzt.
        Hit("Dorfprojekt Eingeweiht");yield return 0;yield return 0;  // ↳ Zweiter Reiter.
        Must(Ui.ProjectDoneTab&&!Ui.HasAction("Dorfprojekt "+first.Key),"Eingeweiht noch leer");  // ↳ Keine wählbare Zeile.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft den leeren Reiter.
        Hit("Dorfprojekt Vorhaben");yield return 0;  // ↳ Zurück zum ersten Reiter.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen legt nichts an.
        Hit("Dorfprojekt zeigen");yield return 0;  // ↳ Kamera zum Dorfplatz.
        Must(Panel=="projekt"&&Selected==V.Market.Id,"Zeigen führt zum Fachmarkt, das Fenster bleibt offen");  // ↳ Fenster und Wahl bleiben.
        Open("");yield return 0;  // ↳ Schließt das Fenster.

        // Aufruf: Hofpost-Karte, Posteingang, Talbote, Dorfkalender und Hofsuche führen ins Fenster.
        while(V.F.Day<first.Opens){Night();yield return 0;}  // ↳ Bis zum Morgen des Aufrufs.
        var call=News.FirstOrDefault(n=>n.Path=="projekt"&&n.Day==V.F.Day);  // ↳ Meldung des Aufrufs.
        Must(call!=null&&call.Text.StartsWith($"Dorfprojekt · {first.Name} {first.Where}:",StringComparison.Ordinal),"Aufruf in der Hofpost · "+call?.Text);  // ↳ Was und wo zuerst.
        Ui.ForgetAnnouncements();Ui.Present(call!);Open("");yield return 0;yield return 0;  // ↳ Zeigt genau diese Karte.
        Must(Ui.CardPath=="projekt"&&Ui.HasAction("Meldung ansehen"),"Karte zum Aufruf · "+Ui.CardPath);  // ↳ Die Karte steht.
        Hit("Meldung ansehen");yield return 0;yield return 0;  // ↳ Folgt der Karte.
        Must(Panel=="projekt"&&V.ProjectNow is {Phase:"sammelt",Index:0},"Karte öffnet das Dorfprojekt");  // ↳ Das Fenster ist offen.
        Open("inbox");yield return 0;Choose("notice",5);yield return 0;  // ↳ Posteingang, Filter Handel wie die Dorftermine.
        Must(Ui.HasAction("Zum Vorhaben"),"Posteingang mit Weg zum Dorfprojekt");  // ↳ Die Zeile hat den Weg.
        Hit("Zum Vorhaben");yield return 0;yield return 0;  // ↳ Folgt dem Weg.
        Must(Panel=="projekt","Posteingang öffnet das Dorfprojekt");  // ↳ Das Fenster ist offen.
        Open("paper");yield return 0;yield return 0;  // ↳ Talbote.
        var head=V.VillageHeadline();  // ↳ Zeile des Dorflebens.
        Must(head.Panel=="projekt"&&head.Head==$"Dorfprojekt · Aufruf {first.Name}"&&Ui.HasAction("Talbote Dorfprojekt"),"Talbote mit Verweis zum Dorfprojekt · "+head.Head);  // ↳ Kopf als Verweis.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Talbote ohne Überlagerung und Kürzung.
        Hit("Talbote Dorfprojekt");yield return 0;yield return 0;  // ↳ Folgt dem Verweis.
        Must(Panel=="projekt","Talbote öffnet das Dorfprojekt");  // ↳ Das Fenster ist offen.
        Open("events");yield return 0;yield return 0;  // ↳ Dorfkalender.
        Must(Ui.HasAction("Zum Dorfprojekt"),"Dorfkalender mit Weg zum Dorfprojekt");regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Verweis rechts oben.
        Hit("Zum Dorfprojekt");yield return 0;yield return 0;  // ↳ Folgt dem Verweis.
        Must(Panel=="projekt","Dorfkalender öffnet das Dorfprojekt");  // ↳ Das Fenster ist offen.
        Open("find");yield return 0;  // ↳ Hofsuche.
        var global=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld.
        global.GrabFocus();global.Text="Markthütten";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Sucht mit dem Namen des Vorhabens.
        Hit("Treffer Dorfprojekt");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="projekt","Hofsuche führt zum Dorfprojekt");  // ↳ Das Fenster ist offen.

        // Gaben im Fenster: Sperrgründe aus dem Kern, kleine Geldgabe und Rest, knappe Ware, Teilgaben bis zum Bau.
        string wurzel=ShowBook.Class("wurzel")!.Name,blatt=ShowBook.Class("blatt")!.Name;  // ↳ Namen der beiden Körbe.
        V.F.Money=Math.Max(V.F.Money,1000);Later();yield return 0;yield return 0;  // ↳ Genug Geld in der Kasse, eingelegt von der Probe.
        Must(!Ui.HasAction($"Dorfprojekt {wurzel} Rest")&&Ui.TipFor($"Dorfprojekt {wurzel} Rest")==$"Im Hoflager liegt keine freie Ware der Klasse {wurzel}.",  // ↳ Ohne Ware gesperrt.
            "Ohne Ware gesperrt mit dem Grund des Kerns · "+Ui.TipFor($"Dorfprojekt {wurzel} Rest"));  // ↳ Nennt den gezeigten Grund.
        Fits(Ui.ProjectPhase(V.ProjectNow!),15,span,"Phase beim Sammeln");regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster beim Sammeln.
        decimal cash=V.F.Money;  // ↳ Kasse vor den Gaben.
        Hit($"Dorfprojekt Geld {Valley.ProjectStep:0} €");yield return 0;yield return 0;  // ↳ Kleine Geldgabe.
        Must(V.ProjectNow is {Paid:Valley.ProjectStep}&&V.F.Money==cash-Valley.ProjectStep&&V.Message.StartsWith($"{first.Name}   ·   −{Euro.Show(Valley.ProjectStep)}",StringComparison.Ordinal),"Kleine Geldgabe · "+V.Message);  // ↳ Buchung und Rückmeldung.
        Hit("Dorfprojekt Geld Rest");yield return 0;yield return 0;  // ↳ Der Rest des Geldes.
        Must(V.ProjectNow is {Paid:300m}&&!Ui.HasAction("Dorfprojekt Geld Rest")&&V.F.Money==cash-first.Money,"Geld beisammen");  // ↳ Die Zeile ist voll.
        string root=Ware("wurzel"),leaf=Ware("blatt");  // ↳ Möhren oder Radieschen und Salat.
        Put(root,4);Later();yield return 0;yield return 0;  // ↳ Weniger Ware, als fehlt.
        Must(Ui.HasAction($"Dorfprojekt {wurzel} 4 Stück")&&Ui.HasAction($"Dorfprojekt {wurzel} 1 Stück"),"Knappe Ware: Gabe so groß wie der freie Bestand");  // ↳ Vier statt sechs.
        Hit($"Dorfprojekt {wurzel} 1 Stück");yield return 0;yield return 0;  // ↳ Ein Stück.
        Hit($"Dorfprojekt {wurzel} 3 Stück");yield return 0;yield return 0;  // ↳ Was noch frei ist.
        Must(V.ProjectNow!.Left("wurzel")==2&&V.S.Lots.Where(l=>l.K==root).Sum(l=>l.N)==0,"Teilgaben aus dem Hoflager");  // ↳ Zwei fehlen noch, das Lager ist leer.
        Put(root,2);Put(leaf,first.Need("blatt"));Later();yield return 0;yield return 0;  // ↳ Der Rest kommt ins Lager.
        Hit($"Dorfprojekt {wurzel} Rest");yield return 0;yield return 0;  // ↳ Wurzeln beisammen.
        Hit($"Dorfprojekt {blatt} Rest");yield return 0;yield return 0;  // ↳ Blätter beisammen, damit alles.
        Must(V.ProjectNow is {Phase:"baut",Index:0}&&V.Message.Contains("Alles beisammen"),"Alles beisammen · "+V.Message);  // ↳ Der Bau beginnt.
        Fits(Ui.ProjectPhase(V.ProjectNow!),15,span,"Phase beim Bau");regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster beim Bau.
        Open("");yield return 0;  // ↳ Schließt das Fenster.

        // Einweihung: Hofpost am Morgen, Reiter „Eingeweiht“ mit Kasten, Markthütten im Bild.
        Night();yield return 0;Night();yield return 0;yield return 0;  // ↳ Zwei Bautage.
        var opening=News.FirstOrDefault(n=>n.Path=="projekt"&&n.Day==V.F.Day);  // ↳ Meldung der Einweihung.
        Must(V.ProjectOpened(first.Key)&&opening!=null&&opening.Text.StartsWith("Dorfprojekt · Einweihung: "+first.Opening,StringComparison.Ordinal),"Einweihung in der Hofpost · "+opening?.Text);  // ↳ Was steht.
        var huts=V.ProjectProps();  // ↳ Plätze aus dem Kern.
        static string Field(EventProp p)=>$"{(int)Math.Floor(p.X)},{(int)Math.Floor(p.Z)}";  // ↳ Feld eines Platzes wie in der Kennung der Bauten.
        string Leon()=>V.DailyStall is {Kind:"huette"} d?"|"+Field(d):"";  // ↳ Leons Hütte in der Kennung, leer ohne Stand (BP-058.18).
        Must(huts.Count>=1&&huts.All(p=>p.Kind=="huette")&&World.WorksShown=="1000000|0"+Leon()&&World.WorksPieces==huts.Count&&World.WorksGlows==0,  // ↳ Hütten ohne Lichter, Ware höchstens in Leons Hütte.
            $"Markthütten im Bild · {World.WorksShown} · {World.WorksPieces}");  // ↳ Nennt die gezeigten Bauten.
        Must(World.WorksNode?.GetNodeOrNull<MeshInstance3D>("Bauten")?.Mesh?.GetSurfaceCount()>0&&World.WorksNode.GetNodeOrNull("Lichterketten")==null,"Bauten im Szenenbaum");  // ↳ Ein Netz, keine Lichter.

        // Leon (BP-058.18) verkauft an seinen Arbeitstagen aus einer Markthütte. Einen eigenen Stand stellt das Bild dann nicht auf.
        for(int d=0;d<14&&(V.StallHours()==null||V.EventToday!=null);d++){Night();yield return 0;}  // ↳ Bis zu einem Arbeitstag mit Stand und ohne Termin.
        var leon=V.S.People[5];  // ↳ Leon vom Wochenmarkt.
        Until(()=>V.Whereabouts(leon)=="Am Marktstand","Leon an seiner Hütte");yield return 0;yield return 0;  // ↳ Er ist angekommen.
        Must(V.DailyStall is {Kind:"huette"} stall&&huts.Any(p=>Field(p)==Field(stall))&&World.DailyStallNode==null&&World.DailyStallShown.StartsWith("huette|",StringComparison.Ordinal)&&World.WorksShown=="1000000|0"+Leon(),  // ↳ Ware in seiner Hütte, kein zweiter Stand.
            $"Leon verkauft aus einer Markthütte · {World.WorksShown} · {World.DailyStallShown}");  // ↳ Nennt Bauten und Platz.
        Ui.OpenProject();yield return 0;yield return 0;  // ↳ Fenster nach der Einweihung.
        Must(V.ProjectNow is {Index:1,Phase:"wartet" or "sammelt"}&&Ui.HasAction("Dorfprojekt Eingeweiht"),"Danach das nächste Vorhaben");  // ↳ Blumenschmuck folgt.
        Hit("Dorfprojekt Eingeweiht");yield return 0;yield return 0;  // ↳ Zweiter Reiter.
        Must(Ui.ProjectDoneTab&&Ui.HasAction("Dorfprojekt "+first.Key),"Eingeweiht mit den Markthütten");  // ↳ Wählbare Zeile.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft den Reiter mit Kasten.
        Open("");Focus(V.Market);World.Camera(V,0,true);yield return 0;yield return 0;Shot("dorfprojekt-huetten");  // ↳ Bild wie nach „Zeigen“ zur Sichtprüfung.

        // Markttag: Die Markthütten verkaufen zur Marktzeit Ware, Stände stellt das Dorf keine mehr auf.
        int market=V.F.Day+2;  // ↳ Markttag übermorgen.
        Must(V.ScheduleEvent("markttag",market).Ok,"Markttag geplant");  // ↳ Über dieselbe Schnittstelle wie die Spielleitung.
        while(V.F.Day<market){Night();yield return 0;}  // ↳ Bis zum Markttag, Regen verlegt ihn unter den Hütten nicht mehr.
        Must(V.EventToday is {Key:"markttag"},"Heute ist Markttag unter den Markthütten");  // ↳ Termin wie geplant.
        Until(()=>V.F.Minutes>=600,"Zehn Uhr am Markttag");yield return 0;yield return 0;  // ↳ Mitten in der Marktzeit.
        Must(V.EventStage(V.EventToday!).Count==0&&World.WorksShown=="1000000|1"&&World.FestivalPieces==V.EventGarlands(V.EventToday!).Count,  // ↳ Hütten mit Ware, nur Girlanden als Schmuck.
            $"Markthütten statt Ständen · {World.WorksShown} · {World.FestivalShown}");  // ↳ Nennt Bauten und Schmuck.
        Look(WorldView.Locate(V.Market)+new Vector3(0,0,2),24,1f,0);yield return 0;yield return 0;Shot("dorfprojekt-markttag");  // ↳ Der Platz von oben.

        // Alle Vorhaben: Jedes Fenster beim Sammeln bleibt ohne Überlagerung, der Angelsteg führt ins Umland, das
        // Gästezimmer mit vier Körben verlängert das Fenster. Danach stehen Blumenkübel, Tränke, Lichterketten, Terrasse und Schild.
        for(int i=1;i<Valley.ProjectCatalog.Count;i++){  // ↳ Die übrigen sechs in ihrer Folge.
            while(V.ProjectNow is not {Phase:"sammelt"}){Night();yield return 0;}  // ↳ Bis zum Aufruf.
            var spec=V.ProjectNow!.Spec;  // ↳ Das sammelnde Vorhaben.
            V.F.Money=Math.Max(V.F.Money,spec.Money+500);Ui.OpenProject();yield return 0;yield return 0;  // ↳ Fenster mit Geld in der Kasse.
            bool shown=V.ProjectSite(spec)!=null;  // ↳ Ort im Dorf oder im Umland.
            Must(Ui.HasAction(shown?"Dorfprojekt zeigen":"Dorfprojekt Umland")&&!Ui.HasAction(shown?"Dorfprojekt Umland":"Dorfprojekt zeigen")&&  // ↳ Zeigen im Dorf, Verweis zum Umland am Talbach.
                spec.Baskets.All(b=>Ui.TipFor($"Dorfprojekt {ShowBook.Class(b.Class)!.Name} Rest").Length>0),"Fenster beim Sammeln · "+spec.Name);  // ↳ Jede Zeile mit Gabe und Erklärung.
            Fits(Ui.ProjectPhase(V.ProjectNow),15,span,"Phase · "+spec.Name);regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster jedes Vorhabens.
            Open("");GiveAll();Night();yield return 0;Night();yield return 0;  // ↳ Gaben und zwei Bautage.
            Must(V.ProjectOpened(Valley.ProjectCatalog[i].Key),"Eingeweiht: "+Valley.ProjectCatalog[i].Name);  // ↳ Fertig.
        }  // ↳ Ende von Schleife über Vorhaben
        Until(()=>V.F.Minutes>=1260,"Abend im Dorf");yield return 0;yield return 0;  // ↳ Neun Uhr abends, dunkel genug für die Lichter.
        var props=V.ProjectProps();var lights=V.ProjectLights();  // ↳ Plätze und Laternenpaare aus dem Kern.
        int lamps=V.S.Sites.Count(s=>s.Owner==1&&s.Kind=="lantern");  // ↳ Dorflaternen mit Kübel.
        Must(props.Count(p=>p.Kind=="kuebel")==lamps&&props.Count(p=>p.Kind=="traenke")==1&&props.Count(p=>p.Kind=="terrasse")==1&&props.Count(p=>p.Kind=="schild")==1&&  // ↳ Je ein Bau am Gasthof und am Café.
            lights.Count>=2&&World.WorksShown=="1111111|0"&&World.WorksPieces==props.Count+lights.Count&&World.WorksGlows>lights.Count,  // ↳ Lichterketten mit Birnen und die Laterne am Schild.
            $"Alle Bauten im Bild · {World.WorksShown} · {props.Count} Plätze · {lights.Count} Lichterketten · {World.WorksGlows} Lichter");  // ↳ Nennt die Zahlen.
        Must(World.WorksNode?.GetNodeOrNull<MeshInstance3D>("Lichterketten") is {MaterialOverride:{} glow,CastShadow:GeometryInstance3D.ShadowCastingSetting.Off}&&glow==Architecture.FestGlow,"Lichterketten leuchten ohne Schatten");  // ↳ Gleicher Leuchtstoff wie die Festlichter.
        var inn=V.ProjectSite(Valley.ProjectCatalog.First(p=>p.Key=="haendlerplatz"))!;var cafe=V.ProjectSite(Valley.ProjectCatalog.First(p=>p.Key=="terrasse"))!;  // ↳ Gasthof und Café.
        var trough=props.First(p=>p.Kind=="traenke");var terrace=props.First(p=>p.Kind=="terrasse");  // ↳ Tränke und Terrasse.
        static double Gap(EventProp p,Site b)=>Math.Sqrt(Math.Pow(p.X-b.Door.X-.5,2)+Math.Pow(p.Z-b.Door.Z-.5,2));  // ↳ Abstand zur Mitte der Tür in Metern.
        Must(Gap(trough,inn)<=9&&Gap(terrace,cafe)<=9,$"Tränke am Gasthof, Terrasse am Café · {Gap(trough,inn):0.0} m · {Gap(terrace,cafe):0.0} m");  // ↳ Höchstens vier Schritte vor und sieben neben der Tür.
        Open("");Focus(V.Market);World.Camera(V,0,true);yield return 0;yield return 0;Shot("dorfprojekt-abend");  // ↳ Lichterketten am Abend.
        static float Front(EventProp p,Site b)=>Mathf.Atan2((float)(p.X-b.Door.X-.5),(float)(p.Z-b.Door.Z-.5));  // ↳ Blick von vorn: Kamera auf der Linie von der Tür durch den Bau.
        Look(new((float)terrace.X,0,(float)terrace.Z),10,.6f,Front(terrace,cafe));yield return 0;yield return 0;Shot("dorfprojekt-terrasse");  // ↳ Terrasse aus der Nähe, ohne Dach dazwischen.
        Look(new((float)trough.X,0,(float)trough.Z),10,.6f,Front(trough,inn));yield return 0;yield return 0;Shot("dorfprojekt-gasthof");  // ↳ Tränke und Schild aus der Nähe.
        Ui.OpenProject();yield return 0;yield return 0;  // ↳ Fenster nach allen Vorhaben.
        Must(V.ProjectNow==null&&Ui.ProjectDoneTab==false&&!Ui.HasAction("Dorfprojekt Vorhaben")&&Ui.HasAction("Dorfprojekt "+Valley.ProjectCatalog[^1].Key),"Alles eingeweiht: Liste statt Vorhaben");  // ↳ Der erste Reiter ist gesperrt.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die volle Liste.
        Open("");yield return 0;  // ↳ Schließt das Fenster.

        // Alle Bauten bauen sich auch einzeln, Lichter nur bei Lichterketten und Schild.
        var (dress,glowMesh,glows)=Architecture.VillageWorks([(new Vector3(0,2.7f,0),new Vector3(10,2.7f,3))],  // ↳ Eine Lichterkette.
            [("huette",Vector3.Zero,0),("kuebel",new(3,0,0),90),("traenke",new(5,0,0),180),("terrasse",new(8,0,0),0),("schild",new(11,0,0),270)],true);  // ↳ Jeder Bau einmal, die Hütte mit Ware.
        Must(dress.GetSurfaceCount()>0&&glowMesh!=null&&glows>20,"Bauweise aller Dorfprojekte · "+glows);  // ↳ Netze wie erwartet.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK DORFPROJEKTE IM BILD · Fenster vor dem Aufruf ohne Gaben, Hofpost-Karte, Posteingang, Talbote, Dorfkalender und Hofsuche führen hinein · "+  // ↳ Meldet das Ergebnis.
            $"Gaben mit Sperrgrund, {Euro.Show(Valley.ProjectStep)} und Rest, knappe Ware als 4 Stück · {huts.Count} Markthütten, Leon an Arbeitstagen in einer Hütte, am Markttag mit Ware statt Ständen · "+  // ↳ Gaben und Hütten.
            $"nach sieben Einweihungen {lamps} Blumenkübel, Tränke, Terrasse, Schild und {lights.Count} Lichterketten mit {World.WorksGlows} Lichtern · {regions} Bedienflächen ohne Überlagerung · Ansehen ohne Wirkung");  // ↳ Zählt die Bauten.
    }  // ↳ Ende von ProjectChecks
}  // ↳ Ende von Main
