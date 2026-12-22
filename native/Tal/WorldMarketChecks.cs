using System.Globalization;  // ↳ Schreibt Zahlen der Probenantwort mit Punkt.
using Godot;  // ↳ Nutzt das Suchfeld von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um das Weltmarkt-Modul.
{  // ↳ Beginn von Main
    // Antwort im Format von Eurostat (JSON-stat 2.0, dünne Werteliste) für zwei Monate. Reihenfolge der Raten: alle Waren,
    // Fisch, Milch und Eier, Obst, Gemüse, je Monat in Prozent zum Vorjahresmonat.
    static string WorldAnswer(string before,string month,double[] first,double[] second){  // ↳ Wie die echte Antwort, nur kleiner.
        string[] codes=["TOTAL","CP0113","CP0114","CP0116","CP0117"];  // ↳ Kennungen nach ECOICOP 2.
        var values=new List<string>();  // ↳ Flache Position = Gruppe · 2 + Monat.
        for(int c=0;c<codes.Length;c++){values.Add($"\"{2*c}\":{first[c].ToString(CultureInfo.InvariantCulture)}");values.Add($"\"{2*c+1}\":{second[c].ToString(CultureInfo.InvariantCulture)}");}  // ↳ Beide Monate.
        return "{\"version\":\"2.0\",\"class\":\"dataset\",\"source\":\"ESTAT\",\"id\":[\"freq\",\"unit\",\"coicop18\",\"geo\",\"time\"],\"size\":[1,1,5,1,2],\"dimension\":{"+  // ↳ Kopf.
            "\"freq\":{\"category\":{\"index\":{\"M\":0}}},\"unit\":{\"category\":{\"index\":{\"RCH_A\":0}}},"+  // ↳ Monatlich, jährliche Rate.
            "\"coicop18\":{\"category\":{\"index\":{"+string.Join(",",codes.Select((c,i)=>$"\"{c}\":{i}"))+"}}},\"geo\":{\"category\":{\"index\":{\"DE\":0}}},"+  // ↳ Gruppen und Land.
            $"\"time\":{{\"category\":{{\"index\":{{\"{before}\":0,\"{month}\":1}}}}}}}},\"value\":{{"+string.Join(",",values)+"}}";  // ↳ Monate und Werte.
    }  // ↳ Ende von WorldAnswer
    static int WorldPosts(Valley v)=>v.Notices.Count(n=>n.Kind==BulletinKind.Market&&n.Text.StartsWith("Weltmarkt · ",StringComparison.Ordinal));  // ↳ Meldungen des Weltmarkts in der Hofpost.

    // Weltmarkt-Modul (BP-066.12) im Fenster der Börse. Geprüft werden mit einer Ersatzquelle statt Eurostat: Verweis und
    // Ansicht, Einschalten mit erstem Abruf, Übernahme in den Spielstand und Hofpost, Zwischenspeicher, Abruf von Hand
    // höchstens einmal je Minute, Fehler ohne Verlust der Zahlen, erneuter Versuch nach 30 Minuten, neuer Monat, Ruhe für zwölf
    // Stunden, Laden ohne Netz, keine älteren Zahlen über neuere, beschädigter Zwischenspeicher, Ausschalten ohne weiteren
    // Abruf, Rückweg, Zurücksetzen beim Fensterwechsel, angehaltene Börse, Hofsuche, Hof ohne Börse, Breiten und Bedienregeln.
    IEnumerable<int> WorldMarketChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Weltmarkt";  // ↳ Benennt Fehlermeldungen dieser Probe.
        var feed=PriceFeed;string cache=System.IO.Path.Combine(QaDir,"Weltmarkt.json");  // ↳ Abruf und Datei der Probe.
        File.Delete(cache);feed.Forget();  // ↳ Beginnt ohne Zwischenspeicher.
        var now=new DateTime(2026,12,20,17,0,0,DateTimeKind.Utc);feed.Clock=()=>now;  // ↳ Feste Uhr.
        double[] october=[2.9,4.2,-2.2,-2.0,8.8],november=[2.7,5.2,-1.8,-0.8,9.2],december=[2.5,4.0,-1.0,0.6,7.0];  // ↳ Raten je Monat.
        string answer=WorldAnswer("2026-10","2026-11",october,november);bool offline=false;int calls=0;  // ↳ Zustand der Ersatzquelle.
        feed.Source=async stop=>{  // ↳ Antwortet wie Eurostat oder wie ein Rechner ohne Netz.
            Interlocked.Increment(ref calls);await Task.Delay(5,stop).ConfigureAwait(false);  // ↳ Läuft wirklich im Hintergrund.
            return offline?throw new HttpRequestException("ohne Netz"):answer;  // ↳ Kein Netz oder Antwort.
        };  // ↳ Ende der Ersatzquelle
        IEnumerable<int> Settle(){var watch=System.Diagnostics.Stopwatch.StartNew();for(int i=0;(feed.Busy||i<2)&&watch.ElapsedMilliseconds<5000;i++)yield return 0;}  // ↳ Wartet Bild für Bild, höchstens fünf Sekunden, auf das Ende des Abrufs.
        LoadWorld(Valley.NewFarm(263));Open("");yield return 0;  // ↳ Ein neuer Hof mit Börse.
        int issues=Ui.FaceIssues.Count;const float span=347;  // ↳ Befunde vor dieser Probe, Breite der Seitenkarte.
        void Fits(string text,int size,float width,string where)=>Must(Ui.MarketWidth(text,size)<=width,$"Text passt nicht · {where} · {text}");  // ↳ Eine Zeile.
        int Lines(string text,int size){int lines=1;string s="";foreach(var part in text.Split(' ')){string next=s==""?part:s+" "+part;if(s!=""&&Ui.MarketWidth(next,size)>span){lines++;s=part;}else s=next;}Must(Ui.MarketWidth(s,size)<=span,"Wort zu lang · "+s);return lines;}  // ↳ Zeilen wie im Fenster.

        // Aus: Verweis in der Börse, Ansicht mit Erklärung, kein Abruf.
        Open("boerse");yield return 0;yield return 0;  // ↳ Fenster der Börse.
        Must(Ui.HasAction("Weltmarkt")&&Ui.HasAction("Zum Talboten")&&Ui.HasAction("Börse anhalten")&&!Ui.WorldShown,"Börse mit Verweis zum Weltmarkt");  // ↳ Weltmarkt unten neben den Nachbarhöfen, Rückweg oben im Kopf.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Zwei Verweise ohne Überlagerung.
        Hit("Weltmarkt");yield return 0;yield return 0;  // ↳ Folgt dem Verweis.
        Must(Panel=="boerse"&&Ui.WorldShown&&Ui.HasAction("Weltmarkt einschalten")&&Ui.HasAction("Zur Börse")&&!Ui.Shows("Weltmarkt abrufen")&&Ui.WorldState=="Das Modul ist für diesen Hof aus.","Ansicht Weltmarkt mit Schalter");  // ↳ Noch aus.
        Must(calls==0&&!feed.Busy&&!V.WorldOn,"Ohne Modul kein Abruf");  // ↳ Kein Netz ohne Zustimmung.
        int idea=Lines(Hud.WorldIdea,16),privacy=Lines(Hud.WorldPrivacy,15),needs=Lines(Hud.WorldNeedsCourse,16);  // ↳ Zeilen der Erklärungen.
        Must(idea<=7&&privacy<=6&&needs<=4,$"Erklärung passt über die Schalter · {idea}, {privacy} und {needs} Zeilen");  // ↳ 270 + 6 · 21 bleibt über 430, 430 + 5 · 19 weit über 628.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Shot("weltmarkt-aus");  // ↳ Haltepunkt für die Bildprobe.
        var untouched=ValleyStore.Encode(V);Open("");yield return 0;Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen verändert nichts.

        // Einschalten: erster Abruf, Übernahme mit Hofpost, Zwischenspeicher.
        Ui.OpenWorldMarket();yield return 0;yield return 0;  // ↳ Direkt in die Ansicht.
        Hit("Weltmarkt einschalten");foreach(var f in Settle())yield return f;  // ↳ Schaltet ein und wartet auf den Abruf.
        Must(V.WorldOn&&calls==1&&V.WorldPrices is {Period:"2026-11",Total:27} w&&w.Rates["gemuese"]==92&&w.Rates["fisch"]==52&&V.WorldMood("tomato")==32,"Einschalten holt die Zahlen von November");  // ↳ Jüngster vollständiger Monat.
        Must(WorldPosts(V)==1&&V.Notices[0].Text.StartsWith("Weltmarkt · November 2026: Gemüse +9,2 %",StringComparison.Ordinal),"Hofpost zum Monat · "+V.Notices[0].Text);  // ↳ Eine Nachricht.
        Must(File.Exists(cache)&&new FileInfo(cache).Length<WorldFeed.Stored&&!File.ReadAllText(cache).Contains("263")&&feed.Error==""&&feed.Fetched==now,"Zwischenspeicher ohne Hofdaten");  // ↳ Nur Lesung und Zeiten.
        Must(Ui.WorldShown&&Ui.HasAction("Weltmarkt ausschalten")&&Ui.Shows("Weltmarkt abrufen")&&!Ui.HasAction("Weltmarkt abrufen")&&Ui.WorldState=="Eurostat   ·   November 2026","Ansicht mit Zahlen, Abruf eben erst");  // ↳ Höchstens einmal je Minute.
        Must(Ui.WorldFetch=="Abgerufen heute "+now.ToLocalTime().ToString("HH:mm",CultureInfo.InvariantCulture)+". Der nächste Abruf folgt nach zwölf Stunden.","Stand des Abrufs · "+Ui.WorldFetch);  // ↳ Ortszeit.
        // Breiten: jede Gruppe mit den größten Werten, jeder Monat, jeder Hinweis, jeder Stand des Abrufs.
        var widest=new WorldReading(WorldReading.Eurostat,"2026-09",-WorldReading.Largest,WorldReading.Groups.ToDictionary(g=>g.Key,g=>-WorldReading.Largest));  // ↳ Längste Zahlen.
        foreach(var row in Hud.WorldRows(widest)){Fits(row.Name,15,Hud.WorldName,"Gruppe");Fits(row.Rate,15,Hud.WorldRate,"Vorjahr");Fits(Valley.Percent(-WorldReading.Reach),15,span-Hud.WorldName-Hud.WorldRate,"Im Tal");}  // ↳ Drei Spalten.
        for(int month=1;month<=12;month++)Fits($"Eurostat   ·   {WorldReading.Month($"2026-{month:00}")}",17,span,"Kopfzeile");  // ↳ Auch September.
        Fits("Zuerst die Börse einschalten",17,span,"Kopfzeile");Fits("Das Modul ist für diesen Hof aus.",17,span,"Kopfzeile");Fits("An, die Zahlen folgen",17,span,"Kopfzeile");  // ↳ Übrige Stände.
        Must(Lines(Hud.WorldHow,15)<=3&&Lines(Hud.WorldPaused,15)<=3&&Lines(Hud.WorldWaiting,16)<=3,"Hinweise in drei Zeilen");  // ↳ Ohne Auslassung.
        string[] errors=["Keine Verbindung zu Eurostat.","Eurostat antwortet nicht innerhalb von 20 Sekunden.","Eurostat antwortet mit Status 503.","Eurostat liefert keine lesbare Antwort.","Abruf abgebrochen.",  // ↳ Gründe des Abrufs.
            "Kein Datensatz im Format JSON-stat.","Unerwartete Dimensionen.","Warengruppe oder Monat fehlt.","Kennungen passen nicht zur Größe: coicop18","unit ohne RCH_A.","geo ohne DE.","Zu viele Werte.",  // ↳ Gründe der Lesung.
            "Keine Warengruppe des Tals in den Daten.","Werte außerhalb der Grenzen.","Kein Monat mit allen Werten.","Daten nicht lesbar: InvalidOperationException","Leere oder zu große Antwort."];  // ↳ Alle Gründe.
        foreach(var why in errors)Must(Lines($"Abruf 31.12. 23:59 fehlgeschlagen: {why} Es gelten die bisherigen Zahlen.",14)<=3,"Fehler in drei Zeilen · "+why);  // ↳ Längste Fassung mit Hinweis, 494 + 2 · 18 bleibt über dem Abruf bei 578.
        Must(Lines("Abgerufen 31.12. 23:59. Der nächste Abruf folgt nach zwölf Stunden.",14)<=2&&Lines("Abruf bei Eurostat läuft …",14)==1,"Stand in höchstens zwei Zeilen");  // ↳ Erfolg und laufend.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Shot("weltmarkt-an");  // ↳ Haltepunkt für die Bildprobe.

        // Fehler: die Zahlen bleiben, der Grund steht im Fenster, der nächste Versuch nach 30 Minuten.
        now=now.AddMinutes(2);offline=true;yield return 0;yield return 0;  // ↳ Zwei Minuten später ohne Netz.
        Must(Ui.HasAction("Weltmarkt abrufen")&&!feed.Due,"Abruf von Hand wieder frei, automatisch noch nicht fällig");  // ↳ Zwölf Stunden Ruhe.
        Hit("Weltmarkt abrufen");foreach(var f in Settle())yield return f;  // ↳ Abruf von Hand.
        Must(calls==2&&feed.Error=="Keine Verbindung zu Eurostat."&&V.WorldPrices?.Period=="2026-11"&&Ui.WorldFetch.EndsWith("Es gelten die bisherigen Zahlen.",StringComparison.Ordinal),"Fehler behält die Zahlen · "+Ui.WorldFetch);  // ↳ Nichts verloren.
        now=now.AddMinutes(29);yield return 0;yield return 0;Must(calls==2&&!feed.Busy,"Kein neuer Versuch vor 30 Minuten");  // ↳ Kein Dauerfeuer.
        offline=false;answer=WorldAnswer("2026-11","2026-12",november,december);now=now.AddMinutes(2);foreach(var f in Settle())yield return f;  // ↳ Neuer Monat bei Eurostat.
        Must(calls==3&&feed.Error==""&&V.WorldPrices is {Period:"2026-12",Total:25}&&WorldPosts(V)==2&&V.WorldMood("tomato")==(70-25)/2,"Neuer Versuch nach 30 Minuten bringt Dezember");  // ↳ Hofpost zum neuen Monat.
        now=now.AddHours(11);for(int i=0;i<3;i++)yield return 0;Must(calls==3,"Zwölf Stunden Ruhe nach Erfolg");  // ↳ Höchstens zweimal am Tag.
        now=now.AddHours(1.5);foreach(var f in Settle())yield return f;Must(calls==4&&WorldPosts(V)==2&&feed.Error=="","Gleiche Zahlen ohne neue Hofpost");  // ↳ Nur Abrufzeit neu.

        // Laden ohne Netz und ein neuerer Spielstand als der Zwischenspeicher.
        offline=true;var saved=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(saved));yield return 0;yield return 0;  // ↳ Spielstand neu geladen.
        Must(V.WorldOn&&V.WorldPrices?.Period=="2026-12"&&calls==4,"Laden ohne Netz behält die Zahlen");  // ↳ Die Lesung steht im Spielstand.
        Must(V.LinkWorld(new WorldReading(WorldReading.Eurostat,"2027-01",20,new(){["gemuese"]=40})).Ok,"Neuere Zahlen im Spielstand");yield return 0;yield return 0;  // ↳ Etwa von einem anderen Rechner.
        Must(V.WorldPrices?.Period=="2027-01","Ältere Zahlen ersetzen keine neueren");  // ↳ Der Zwischenspeicher hat Dezember.
        // Neustart des Spiels: der Zwischenspeicher wird gelesen, eine beschädigte Datei zählt wie keine.
        feed.Forget();Must(feed.Reading?.Period=="2026-12"&&feed.Fetched!=null&&feed.Error=="","Neustart liest den Zwischenspeicher");  // ↳ Stand bleibt.
        string good=File.ReadAllText(cache);  // ↳ Für die Wiederherstellung.
        foreach(var damaged in (string[])["{\"Source\":\"x\",\"Period\":\"2026-13\",\"Rates\":{\"kaffee\":5}}",good[..^9],new string('[',40),"null"]){  // ↳ Ungültige Lesung, abgeschnitten, zu tief, leer.
            File.WriteAllText(cache,damaged);feed.Forget();Must(feed.Reading==null&&feed.Fetched==null&&feed.Error=="","Beschädigter Zwischenspeicher zählt wie keiner · "+damaged[..Math.Min(20,damaged.Length)]);  // ↳ Kein Absturz.
        }  // ↳ Ende der Schäden
        File.WriteAllText(cache,good);feed.Forget();Must(feed.Reading?.Period=="2026-12"&&!feed.Due,"Zwischenspeicher wiederhergestellt");  // ↳ Weiter wie vor dem Schaden.

        // Ausschalten: Zahlen verworfen, kein weiterer Abruf.
        Ui.OpenWorldMarket();yield return 0;yield return 0;  // ↳ Ansicht Weltmarkt.
        Hit("Weltmarkt ausschalten");yield return 0;yield return 0;  // ↳ Schalter.
        Must(!V.WorldOn&&V.WorldPrices==null&&V.WorldMood("tomato")==0&&Ui.HasAction("Weltmarkt einschalten"),"Ausschalten verwirft die Zahlen");  // ↳ Ab der nächsten Nacht zur Mitte.
        now=now.AddDays(2);offline=false;for(int i=0;i<4;i++)yield return 0;Must(calls==4&&!feed.Busy,"Ohne Modul kein Abruf, auch wenn fällig");  // ↳ Kein Netz.
        Hit("Zur Börse");yield return 0;yield return 0;Must(Panel=="boerse"&&!Ui.WorldShown&&Ui.HasAction("Börse anhalten"),"Rückweg zur Börse");  // ↳ Wieder die Kurse.
        Hit("Weltmarkt");yield return 0;Open("paper");yield return 0;Open("boerse");yield return 0;yield return 0;  // ↳ Fensterwechsel.
        Must(!Ui.WorldShown&&Ui.HasAction("Börse anhalten"),"Fensterwechsel öffnet wieder die Kurse");  // ↳ Zurückgesetzt.

        // Angehaltene Börse mit eingeschaltetem Modul: Hinweis statt Lesehilfe.
        Must(Act(V.SetMarketCourses(false)),"Börse angehalten");Ui.OpenWorldMarket();yield return 0;yield return 0;  // ↳ Angehalten.
        Hit("Weltmarkt einschalten");foreach(var f in Settle())yield return f;  // ↳ Schaltet ein, holt die Zahlen erneut.
        Must(V.WorldOn&&V.WorldPrices?.Period=="2026-12"&&V.WorldMood("tomato")==0&&calls==5,"Angehalten wirkt die Grundstimmung nicht");  // ↳ Ohne laufende Börse null.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Shot("weltmarkt-angehalten");  // ↳ Prüft die Ansicht.
        Must(Act(V.SetMarketCourses(true)),"Börse läuft wieder");Must(V.WorldMood("tomato")==22,"Mit laufender Börse wieder die Grundstimmung");  // ↳ Dezember: (70−25)/2.
        Open("");yield return 0;  // ↳ Schließt das Fenster.

        // Hofsuche: „Inflation“ führt zur Ansicht Weltmarkt.
        Open("find");yield return 0;  // ↳ Öffnet die Hofsuche.
        var global=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld.
        global.GrabFocus();global.Text="Inflation";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Tippt den Suchbegriff.
        Hit("Treffer Weltmarkt");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="boerse"&&Ui.WorldShown,"Hofsuche führt zum Weltmarkt");Open("");yield return 0;  // ↳ Ansicht offen.

        // Ein bestehender Hof ohne Börse: nur der Hinweis und der Rückweg.
        LoadWorld(Valley.Create(263));Ui.OpenWorldMarket();yield return 0;yield return 0;  // ↳ Probenhof wie bisher.
        Must(V.Tape==null&&Ui.WorldShown&&Ui.HasAction("Zur Börse")&&!Ui.Shows("Weltmarkt einschalten")&&!V.SetWorldMarket(true).Ok,"Hof ohne Börse");  // ↳ Erst die Börse.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die kurze Ansicht.
        Hit("Zur Börse");yield return 0;yield return 0;Must(Ui.HasAction("Börse einschalten"),"Dort lässt sich die Börse einschalten");Open("");yield return 0;  // ↳ Rückweg.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        feed.Source=null;feed.Clock=()=>DateTime.UtcNow;File.Delete(cache);feed.Forget();  // ↳ Spätere Proben beginnen ohne Weltmarkt.
        GD.Print($"OK WELTMARKT FENSTER · Verweis in der Börse und Hofsuche „Inflation“ · Einschalten holt November 2026 (Gemüse +9,2 %, im Tal +3,2 %), Hofpost je Monat, Zwischenspeicher ohne Hofdaten · "+  // ↳ Meldet das Ergebnis.
            $"Abruf von Hand höchstens einmal je Minute, Fehler behält die Zahlen, neuer Versuch nach 30 Minuten, zwölf Stunden Ruhe · Laden ohne Netz, ältere Zahlen ersetzen keine neueren, beschädigter Speicher zählt wie keiner · "+  // ↳ Abruf und Speicher.
            $"Ausschalten ohne weiteren Abruf, angehaltene Börse ohne Wirkung, Hof ohne Börse · {regions} Bedienflächen ohne Überlagerung · {calls} Abrufe nur über die Ersatzquelle");  // ↳ Zählt Flächen und Abrufe.
    }  // ↳ Ende von WorldMarketChecks
}  // ↳ Ende von Main
