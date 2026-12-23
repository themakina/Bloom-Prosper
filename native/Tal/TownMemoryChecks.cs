using Godot;  // ↳ Nutzt Ausgaben von Godot.
using Bloom;  // ↳ Nutzt Euro, Ergebnisse und das Speicherformat des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um das Gedächtnis der Nachbarorte.
{  // ↳ Beginn von Main
    // Gedächtnis der Nachbarorte (BP-012.06). Geprüft werden die Breite aller neuen Texte für jeden Ort aus dreißig Gegenden
    // mit jedem Wort der Stimmung, jeder Art des Kreises „dorf“ und je Warengruppe des Orts der Ware mit dem breitesten Namen,
    // denn für dieselbe Gruppe spricht immer dieselbe Person: das Abzeichen hinter dem Namen vor dem Markttag, das Wort rechts in
    // der Markttagszeile der Auswahl, Kopf und Satz im Streifen, der Hinweis am Tag des ersten Gangs und die Erklärungen am
    // Zeiger. Dann zeigt ein Hof ohne Dorfleben nach einem Gang nichts davon, und auf
    // einem neuen Hof mit Dorfleben führt ein echter Gang über „Losgehen“ mit Premiumeiern erst zum Hinweis, dass sich der
    // Besuch bis morgen herumspricht, am nächsten Morgen zur Stimmung in der Auswahl auf der Karte und neben dem Namen, zum Satz
    // der Person, die den Laden für Eier führt, und zu einem Eierpreis mit genau den Prozentpunkten aus dem Kern. Die Regeln für
    // Bedienelemente gelten in jeder Ansicht. Hof 263, ein naher Ort, der Eier kauft und in dieser Woche keinen Wunsch hat.
    IEnumerable<int> TownMemoryChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Dorfgedächtnis";  // ↳ Benennt Fehlermeldungen dieser Probe.
        var wide=new List<string>();var seen=new HashSet<(string,int,float,bool)>();int texts=0;  // ↳ Zu breite Texte und schon gemessene Texte, gleiche Sätze vieler Orte nur einmal.
        void Fits(string text,int size,float width,string where,bool serif=false){if(!seen.Add((text,size,width,serif)))return;texts++;if(Ui.SkyWidth(text,size,serif)>width)wide.Add($"{where} · {text} · {Ui.SkyWidth(text,size,serif):0} von {width:0} px");}  // ↳ Misst einen Text.
        void Lines(string text,int size,float width,int most,string where){if(!seen.Add((text,size,width,true)))return;texts++;if(Ui.Rows(text,width,size).Count>most)wide.Add($"{where} · mehr als {most} Zeilen · {text}");}  // ↳ Absätze mit fester Zeilenzahl.
        static string Name(string k)=>Valley.Content.Goods[k].Name;  // ↳ Name der Ware wie im Kern.

        // 1 · Texte jedes Orts aus dreißig Gegenden.
        string[] moods=[..new[]{-50,-30,-12,-4,0,4,12,30,50}.Select(Valley.MoodWord).Distinct()];  // ↳ Alle Worte der Haltung.
        string widest=moods.MaxBy(w=>Ui.SkyWidth(w,15))!;  // ↳ Breitestes Wort für die Erklärung.
        var kinds=MemoryCatalog.Kinds.Values.Where(k=>k.Circle==Valley.TownCircle).ToArray();  // ↳ Die neun Arten der Orte, seit BP-012.08 mit dem Einkauf.
        foreach(var w in moods)Fits(w,15,Hud.MoodRoom,"Stimmung in der Auswahl");  // ↳ Wort rechts in der Markttagszeile.
        int towns=0;  // ↳ Geprüfte Orte.
        for(uint seed=1;seed<=30;seed++)foreach(var t in Townships.All(seed).Values){  // ↳ Jeder Ort bis zur Reichweite.
            towns++;  // ↳ Ein Ort mehr.
            foreach(var w in moods){var box=Ui.MoodBadge(t.Name,w);if(box.End.X>Hud.LandX+Hud.LandW-198)wide.Add($"Abzeichen „{w}“ hinter {t.Name} reicht bis {box.End.X-Hud.LandX:0} von {Hud.LandW-198:0} px");}  // ↳ Vor dem Markttag rechts.
            Fits($"Heute ist Markttag in {t.Name}",17,Hud.LandW-24-Hud.MoodRoom,"Markttag mit Stimmung",true);Fits($"Dein Besuch spricht sich bis morgen in {t.Name} herum.",14,Hud.LandW,"Am Tag des Gangs");  // ↳ Auswahl und Streifen.
            var goods=Valley.Content.Goods.Keys.Where(k=>Townships.Group(k) is {} g&&t.Groups.Contains(g)).Order(StringComparer.Ordinal).ToArray();  // ↳ Waren, die der Ort kauft.
            string longest=goods.MaxBy(k=>Ui.SkyWidth(Name(k),15,true))!;  // ↳ Breitester Warenname für die Wirkung.
            string[] effects=[..new[]{-6,6}.SelectMany(n=>new[]{$"Preise {Hud.MemoryPoints(n)} %",$"Preise {Hud.MemoryPoints(n)} %   ·   {Name(longest)} {Hud.MemoryPoints(n)} %",$"{Name(longest)} {Hud.MemoryPoints(n)} %"})];  // ↳ Alle Formen der Wirkung.
            foreach(var e in effects)Lines(Hud.MoodTip(t,widest,-50,e),15,490,4,"Stimmung am Zeiger "+t.Name);  // ↳ Erklärung der Stimmung.
            var said=new List<(MemoryKind Kind,string? Ware)>();foreach(var k in kinds)if(k.Ware)foreach(var g in goods)said.Add((k,g));else said.Add((k,null));  // ↳ Jede Art mit jeder Ware.
            string[] remembered=[..said.Select(x=>Ui.MemoryLineText(new(1,x.Kind.Key,x.Ware,x.Kind.Weight,x.Kind.Weight,true,""))).OrderByDescending(x=>Ui.SkyWidth(x,15)).Take(3)];  // ↳ Die drei breitesten Erinnerungen.
            foreach(var e in effects)Fits(Ui.VoiceText(t,(t.People[0],"",""),e,[]).Head,15,Hud.LandW,"Kopf im Streifen",true);  // ↳ Der Kopf hängt nur von Ort und Wirkung ab.
            var broad=goods.GroupBy(k=>Townships.Group(k)!).Select(g=>g.MaxBy(k=>Ui.SkyWidth(Name(k),15))!).ToHashSet();  // ↳ Je Warengruppe spricht dieselbe Person, der längste Name ist der breiteste Satz.
            foreach(var (kind,ware) in said.Where(x=>x.Ware==null||broad.Contains(x.Ware))){  // ↳ Jeder Satz, den der Ort sagen kann, je Gruppe mit dem längsten Warennamen.
                string? group=ware is {} k?Townships.Group(k):null;int shop=group==null?-1:Array.FindIndex(t.Shops,s=>s.Wants.Contains(group));  // ↳ Wer spricht, wie TownVoice.
                var speaker=(t.People[Math.Max(0,shop)],kind.Saying.Replace("{ware}",ware is {} w?Name(w):"",StringComparison.Ordinal),"");  // ↳ Person und Satz.
                var (_,line,tip)=Ui.VoiceText(t,speaker,effects[0],remembered);Fits(line,14,Hud.LandW,"Satz im Streifen");texts++;  // ↳ Zeile und Zeiger hängen nur von Person und Satz ab.
                if(!tip.Contains("In Erinnerung: ",StringComparison.Ordinal))wide.Add($"Satz am Zeiger ohne Erinnerung in vier Zeilen · {tip}");  // ↳ VoiceText kürzt bis vier Zeilen, mindestens eine Erinnerung muss bleiben.
            }  // ↳ Ende der Sätze
            foreach(var (s,p) in t.Shops.Zip(t.People))Lines(Hud.TownShopTip(s,p),15,490,4,"Laden am Zeiger "+s.Name);  // ↳ Auch Läden ohne Warengruppe.
        }  // ↳ Ende der Orte
        Must(wide.Count==0,"Text passt nicht\n"+string.Join("\n",wide.Take(20)));  // ↳ Höchstens zwanzig Befunde auf einmal.
        Must(Townships.All(263).Values.SelectMany(t=>t.Shops.Zip(t.People)).Where(x=>x.First.Wants.Length==0).All(x=>Hud.TownShopTip(x.First,x.Second).EndsWith("kauft nichts vom Hof",StringComparison.Ordinal)),"Laden ohne Warengruppe ohne leeres „fragt nach“");  // ↳ Mühle, Schmiede und andere.

        // 2 · Der Ort: der nächste, der Eier kauft und in der ersten Woche keinen Wunsch hat.
        var town=Townships.All(263).Values.Where(t=>!t.Town&&t.At.Ring<=6&&t.Groups.Contains("eier")&&TownWishes.For(263,t,TownWishes.Week(4))==null)  // ↳ Ohne Wunsch an den Tagen 4 und 5.
            .OrderBy(t=>t.At.Ring).ThenBy(t=>t.At.X).ThenBy(t=>t.At.Z).First();var spot=town.At;  // ↳ Das nächste zuerst.
        void Stock(int q,int n){V.F.House["egg"][q]+=n;for(int i=0;i<n;i++)V.S.Lots.Add(new(V.F.Next++,"egg",q,1,V.F.Day,V.F.Day+Valley.ShelfLife("egg")-1));}  // ↳ Je Stück eine Charge.
        IEnumerable<int> Ready(){ChartPath(spot,true);Stock(2,8);LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;}  // ↳ Ort erkundet, Premiumeier im Haus, gültiger Spielstand.
        IEnumerable<int> Pick(){int page=V.TownWares(town).ToList().FindIndex(w=>w.K=="egg"&&w.Q==2)/Hud.TownRows;for(int i=0;i<page;i++){Hit("Dorf Waren weiter");yield return 0;yield return 0;}Hit("Dorf alle egg 2");yield return 0;yield return 0;}  // ↳ Seite der Eier, dann so viele wie möglich.

        // 3 · Ein Hof ohne Dorfleben: ein Gang wie bisher, danach weder Abzeichen noch Hinweis.
        LoadWorld(Valley.Create(263));Open("");yield return 0;foreach(int frame in Ready())yield return frame;  // ↳ Früher begonnener Hof.
        Ui.OpenTown(spot);yield return 0;yield return 0;foreach(int frame in Pick())yield return frame;  // ↳ Dorfansicht mit Auswahl.
        Hit("Ins Dorf losgehen");yield return 0;yield return 0;Must(V.TownRun!=null,"Aufbruch ohne Dorfleben");Drain();yield return 0;yield return 0;  // ↳ Gang und Heimweg.
        Ui.OpenTown(spot);yield return 0;yield return 0;  // ↳ Dorfansicht nach dem Gang.
        Must(!V.MemoryOn&&!V.TownRemembers(town)&&Ui.TownMood(town)==null&&!Ui.Shows("Stimmung im Ort")&&!Ui.Shows("Was man im Ort sagt")&&  // ↳ Nichts vom Gedächtnis.
            !Ui.TipFor("Wunsch der Woche").Contains("ab morgen",StringComparison.Ordinal),"Ohne Dorfleben keine Stimmung");  // ↳ Auch kein Hinweis.
        Open("");yield return 0;  // ↳ Fenster zu.

        // 4 · Ein neuer Hof mit Dorfleben am vierten Tag: vor dem ersten Gang keine Stimmung.
        var farm=Valley.NewFarm(263);for(int i=0;i<3;i++)Must(farm.Finish().Ok,"Nacht vor dem ersten Gang · "+farm.Message);  // ↳ Wie in der Kernprobe.
        LoadWorld(farm);Open("");yield return 0;int issues=Ui.FaceIssues.Count;foreach(int frame in Ready())yield return frame;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        Ui.OpenTown(spot);yield return 0;yield return 0;  // ↳ Dorfansicht vor dem Gang.
        Must(V.MemoryOn&&Ui.landTown&&Ui.TownMood(town)==null&&!Ui.Shows("Stimmung im Ort")&&Ui.Shows("Wunsch der Woche"),"Vor dem ersten Gang keine Stimmung");  // ↳ Streifen wie bisher.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Ansicht vor dem Gang.

        // 5 · Erster Gang über „Losgehen“: Geld wie gezeigt, am selben Tag nur der Hinweis im Streifen.
        foreach(int frame in Pick())yield return frame;var quote=V.PreviewTown(spot,[..Ui.townPick]);decimal money=V.F.Money;  // ↳ Premiumeier, Angebot und Kasse.
        Must(quote.Ok&&Ui.Picked("egg",2)>0,"Auswahl der Premiumeier · "+quote.Problem);Hit("Ins Dorf losgehen");yield return 0;yield return 0;  // ↳ Startet den Gang.
        Must(V.TownRun!=null,"Aufbruch mit Dorfleben");Drain();yield return 0;yield return 0;  // ↳ Rückkehr und Heimweg.
        Must(V.F.Money==money+quote.Total&&V.TownRemembers(town)&&V.TownVoice(town)==null,$"Erster Gang · {money}+{quote.Total} gegen {V.F.Money}");  // ↳ Erinnerung von heute, noch ohne Wirkung.
        Ui.OpenTown(spot);yield return 0;yield return 0;  // ↳ Dorfansicht nach dem Gang.
        Must(Ui.TownMood(town)==null&&!Ui.Shows("Stimmung im Ort")&&Ui.TipFor("Wunsch der Woche").EndsWith("Was du heute gebracht hast, merken sich die Leute ab morgen.",StringComparison.Ordinal),"Am Tag des Gangs nur der Hinweis · "+Ui.TipFor("Wunsch der Woche"));  // ↳ Erst morgen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Open("");yield return 0;  // ↳ Prüft die Ansicht am Tag des Gangs.

        // 6 · Am nächsten Morgen: Stimmung in der Auswahl auf der Karte, neben dem Namen, Satz im Streifen, Preis aus dem Kern.
        Must(V.Finish().Ok,"Tagesabschluss · "+V.Message);LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Nacht und gültiger Spielstand.
        var voiced=V.TownVoice(town);Must(TownWishes.For(263,town,TownWishes.Week(V.F.Day))==null&&voiced!=null,"Am nächsten Morgen wirkt die Erinnerung");var voice=voiced!.Value;  // ↳ Weiter ohne Wunsch, der Ort spricht.
        int attitude=V.TownAttitude(town),points=V.TownPoints(town,"egg");string word=Valley.MoodWord(attitude),effect=V.TownEffect(town);  // ↳ Stand aus dem Kern.
        Ui.OpenLandMap(spot);yield return 0;yield return 0;  // ↳ Auswahl des Gebiets.
        Must(Ui.TownMood(town) is {} mood&&mood.Word==word&&Ui.TipFor("Stimmung im Ort")==mood.Tip&&mood.Tip.Contains(effect,StringComparison.Ordinal)&&mood.Tip.Contains("Haltung "+Hud.MemoryPoints(attitude),StringComparison.Ordinal)&&Ui.HasAction("Ins Dorf"),  // ↳ Wort, Haltung und Wirkung.
            $"Stimmung in der Auswahl · {word} · {Ui.TipFor("Stimmung im Ort")}");  // ↳ Text im Fehlerfall.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Auswahl mit Stimmung.
        Hit("Ins Dorf");yield return 0;yield return 0;  // ↳ Dorfansicht.
        string first=voice.Person.Name.Split(' ')[0],heard=Ui.TipFor("Was man im Ort sagt");var row=V.TownWares(town).First(w=>w.K=="egg"&&w.Q==2);  // ↳ Vorname, Text am Zeiger und Eierzeile.
        Must(Ui.landTown&&Ui.TipFor("Stimmung im Ort").StartsWith($"Stimmung in {town.Name}: {word}",StringComparison.Ordinal)&&!Ui.Shows("Wunsch der Woche")&&  // ↳ Abzeichen statt Wunschstreifen.
            heard.StartsWith($"{voice.Person.Name}, {voice.Person.Job}: {Hud.Quoted(voice.Saying)}",StringComparison.Ordinal)&&heard.Contains("In Erinnerung: ",StringComparison.Ordinal)&&  // ↳ Wer spricht und woran sich der Ort erinnert.
            points>0&&voice.Saying.Contains(Name("egg"),StringComparison.Ordinal),$"Dorfansicht mit Stimmung und Satz · {heard} · Eier {points} Punkte");  // ↳ Die Premiumeier sind die stärkste Erinnerung.
        Must(row.Price==V.PreviewTown(spot,[new("egg",2,1)]).Total,$"Eierpreis in der Liste wie im Kern · {row.Price}");  // ↳ Das Fenster rechnet nichts selbst.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Open("");yield return 0;  // ↳ Prüft die Dorfansicht mit Stimmung.

        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK DORFGEDÄCHTNIS IM SPIEL · {texts} verschiedene Texte von {towns} Orten aus 30 Gegenden mit jeder Stimmung, jedem Satz und der breitesten Ware je Gruppe passen · ohne Dorfleben nach dem Gang nichts davon · "+  // ↳ Meldet das Ergebnis.
            $"{town.Name}: erster Gang über „Losgehen“ für genau {Euro.Show(quote.Total)}, am selben Tag nur der Hinweis, am nächsten Morgen „{word}“ in der Auswahl und neben dem Namen, {first} spricht über die Premiumeier, "+  // ↳ Gang und Stimmung.
            $"Eier {Hud.MemoryPoints(points)} % in der Liste wie im Kern · {regions} Bedienflächen ohne Überlagerung");  // ↳ Preis und Flächen.
    }  // ↳ Ende von TownMemoryChecks
}  // ↳ Ende von Main
