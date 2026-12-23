using Godot;  // ↳ Nutzt Eingaben und Felder von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Außenflächen.
{  // ↳ Beginn von Main
    // Außenflächen auf der Landkarte (BP-012.05). Geprüft werden die Breite aller neuen Texte für jede Fläche aus dreißig
    // Gegenden, ein unerkundetes Gebiet ohne Hinweis auf das Land, ein echter Gang mit „Heuwiese zu verkaufen“ in der Meldung,
    // Fähnchen am Zeiger und die Lage beim Gebiet, „Zur Fläche“ neben „Wieder hingehen“, die Flächenansicht mit „Kaufen“ und
    // „Weg herrichten“ samt Sperrgründen aus dem Kern, ein echter Gang über „Hingehen“ mit Schild am Ausgang, Speichern
    // unterwegs und genau dem gezeigten Erlös für das Heu, eine verpachtete Fläche ohne Gang, Rückweg zum Gebiet, die Hofsuche
    // als Einstieg und die Regeln für Bedienelemente in jeder Ansicht. Hof 263 im späten Frühling.
    IEnumerable<int> OutfieldMapChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Außenflächen";  // ↳ Benennt Fehlermeldungen dieser Probe.
        var wide=new List<string>();const float W=602;  // ↳ Zu breite Texte, gesammelt für eine Meldung, und Breite der rechten Spalte.
        void Fits(string text,int size,float width,string where,bool serif=false){  // ↳ Misst einen Text in der Schrift des Fensters.
            if(Ui.SkyWidth(text,size,serif)>width)wide.Add($"{where} · {text} · {Ui.SkyWidth(text,size,serif):0} von {width:0} px");  // ↳ Nennt Ort, Text und Breite.
        }  // ↳ Ende von Fits
        void Lines(string text,int size,float width,int most,string where){if(Ui.Rows(text,width,size).Count>most)wide.Add($"{where} · mehr als {most} Zeilen · {text}");}  // ↳ Absätze mit fester Zeilenzahl.

        // 1 · Texte jeder Fläche aus dreißig Gegenden: Kopf, Zeilen, Ertrag, Verkäufer, Preis, Weg, Schaltflächen und Zustand.
        int plots=0;  // ↳ Zahl der geprüften Flächen.
        for(uint seed=1;seed<=30;seed++){  // ↳ Dreißig Gegenden.
            var w=Valley.Create(seed);  // ↳ Frischer Hof je Gegend, ohne Spielstand der Probe.
            for(int x=-Countryside.Reach;x<=Countryside.Reach;x++)for(int z=-Countryside.Reach;z<=Countryside.Reach;z++){  // ↳ Die ganze Reichweite.
                var t=new Tract(x,z);if(w.OutfieldIn(t) is not {} h)continue;plots++;decimal most=Outfields.PriceFor(h.Base,Outfields.Most-1);  // ↳ Fläche und Preis als achte Fläche.
                Fits(w.OutfieldName(h),24,W-36,"Name",true);  // ↳ Kopf der Ansicht neben dem Fähnchen.
                Fits(Hud.PlotLine(w,h).Replace(Euro.Show(h.Base),Euro.Show(most)),17,W-24,"Zeile beim Gebiet",true);Fits($"{h.Use.Your} {h.Use.Name}   ·   {h.Area} m²   ·   {h.Lay.Name}",17,W-24,"Zeile der eigenen Fläche",true);  // ↳ Angebot und Besitz.
                Fits(Hud.PlotSub(w,h),15,W,"Unterzeile");Fits(Hud.PlotSub(w,h).Replace("Zu verkaufen","Deine Fläche"),15,W,"Unterzeile");  // ↳ Stand, Größe, Lage und Abstand.
                Lines(h.Use.Note,14,W,2,"Nutzung");Lines($"{h.Lay.Name}: {h.Lay.Note}",14,W,2,"Lage");Lines(Hud.PlotYield(w,h),14,W,3,"Ertrag "+w.OutfieldName(h));  // ↳ Absätze.
                var (who,story)=Hud.PlotRecord(w,h);Fits(who,17,W,"Verkäufer",true);Lines(story,14,W,2,"Geschichte");  // ↳ Wer verkauft und warum.
                Lines($"Grundpreis {Euro.Show(h.Base)}, als {Outfields.Most}. Fläche {(Outfields.Most-1)*25} % mehr. Bis zu {Outfields.Most} Flächen je Hof, sie zählen nicht zur Hoffläche.",14,W,2,"Preisregel");  // ↳ Längster Satz zum Preis.
                Fits($"Kaufen   ·   {Euro.Show(most)}",17,W-42,"Kaufen");Fits($"Weg herrichten   ·   {Euro.Show(Outfields.PathPrice(t))}",17,(W-8)/2-42,"Weg herrichten");  // ↳ Schaltflächen.
                if(h.Use.Leased){  // ↳ Verpachtete Fläche.
                    Fits($"Verpachtet an {h.Tenant}",17,W,"Pächter",true);Fits(Hud.PlotWay(w,h),14,W,"Weg ohne Gang");  // ↳ Kopf und Weg.
                    Lines($"Gekauft am Tag 999 für {Euro.Show(most)}   ·   99-mal Pacht, zusammen {Euro.Show(99*Outfields.RentOf(h))}",14,W,2,"Pacht bisher");  // ↳ Größte Zahlen.
                    Lines($"Nächste Pacht in 42 Tagen. {h.Tenant} zahlt dann {Euro.Show(Outfields.RentOf(h))}. Die Pacht steht in Kasse und Hofpost.",14,W,2,"Zahltag");  // ↳ Stand beim Gebiet.
                    continue;  // ↳ Kein Gang, kein Weg.
                }  // ↳ Ende der Pacht
                Fits($"{h.Use.Your} {h.Use.Name} seit Tag 999",17,W,"Besitz",true);  // ↳ Kopf nach dem Kauf.
                var goods=Valley.TreeFruits.Select(f=>f.Key).Concat(Outskirts.Goods.Select(g=>g.Key)).Concat(["carp","tench"]).Where(k=>Enumerable.Range(0,4).Any(s=>w.OutfieldStock(h,k,s)>0)).ToArray();  // ↳ Jede Ware dieser Fläche.
                string sum=h.Use.Key=="heu"?$"{999*Valley.HayCut(h,0)} kg Heu, davon {999*Valley.HayCut(h,0)} kg an den Nachbarhof":string.Join(", ",goods.Select(k=>$"999 × {Valley.Content.Goods[k].Name}"));  // ↳ Größte Summe.
                Lines($"Gekauft am Tag 999 für {Euro.Show(most)}, Weg seit Tag 999   ·   999 Gänge, zusammen {sum}",14,W,2,"Ertrag bisher");  // ↳ Zeile unter dem Besitz.
                for(int s=0;s<3;s++){  // ↳ Was ein Gang je Jahreszeit bringen kann.
                    string y=h.Use.Key=="heu"?$"{Valley.HayCut(h,s)} kg Heu":string.Join(", ",goods.Where(k=>w.OutfieldStock(h,k,s)>0).Select(k=>$"{w.OutfieldStock(h,k,s)} × {Valley.Content.Goods[k].Name}"));  // ↳ Ganzer Vorrat.
                    if(y=="")continue;Fits("Heute zu holen: "+y,17,W,"Heute",true);  // ↳ Kopf in der Ansicht.
                    Lines($"Heute zu holen: {y}. Was nicht in Korb und Lager passt, bleibt für den nächsten Gang.",14,W,2,"Heute beim Gebiet");Lines($"Heute zu holen: {y}. Auf den Heuböden ist Platz für 99999 kg, den Rest kauft der Nachbarhof.",14,W,2,"Heu beim Gebiet");  // ↳ Stand beim Gebiet.
                }  // ↳ Ende der Jahreszeiten
                if(w.OutfieldLeg(t) is {} leg){int work=Math.Max(leg.Work,Outfields.NetWork);  // ↳ Weg und längste Arbeit vor Ort.
                    Fits($"Im Nordwesten   ·   {leg.Walk} Min. hin, {work} Min. dort, {leg.Walk} Min. zurück   ·   auf deinem Weg",14,W,"Weg");Fits($"Hingehen   ·   {2*leg.Walk+work} Min.",17,(W-8)/2-42,"Hingehen");}  // ↳ Längste Zeile und Schaltfläche.
                Fits($"Unterwegs {h.Use.To} {h.Use.Name}, zurück gegen 20:59 Uhr",15,458,"Zustand auf der Karte");Fits($"{h.Use.Name}   ·   zurück gegen 20:59 Uhr",15,347,"Zustand im Umland");  // ↳ Was PlotTrip zur Not zeigt.
            }  // ↳ Ende der Gebiete
        }  // ↳ Ende der Gegenden
        int far=0;for(int r=2;r<=Countryside.Reach;r++){var t=new Tract(r,0);if(V.Gate(t) is {} g)far=Math.Max(far,V.TractWalk(t,g));}  // ↳ Weitester Weg in ein Gebiet nach Osten.
        Fits($"Wieder hingehen   ·   {2*far+Countryside.Work} Min.",17,(W-8)/2-42,"Wieder hingehen neben Zur Fläche");Fits("Zur Fläche",17,(W-8)/2-42,"Zur Fläche");  // ↳ Geteilte Reihe.
        foreach(var chip in new[]{"Land zu kaufen","Eigene Fläche"})Fits(chip,15,124,"Legende");  // ↳ Neue Einträge der Legende.
        Fits("Unterwegs zur Fläche",24,347,"Zustand im Umland",true);  // ↳ Kopf im Umland.
        Must(wide.Count==0,"Text passt nicht\n"+string.Join("\n",wide.Take(20)));  // ↳ Höchstens zwanzig Befunde auf einmal.

        // 2 · Hof 263 im späten Frühling bei Sonne, mit Geld für zwei Flächen. Die nächste Heuwiese liegt hinter erkundetem Land.
        var farm=Valley.Create(263);for(int i=0;i<20&&!(farm.F.Season==0&&farm.SeasonPart>=50);i++)Must(farm.Finish().Ok,"Tagesabschluss");  // ↳ Echte Tagesabschlüsse bis zur Mitte des Frühlings.
        farm.F.Weather="sun";farm.F.Money=3000;LoadWorld(ValleyStore.Decode(ValleyStore.Encode(farm)));Open("");yield return 0;  // ↳ Trocken und gültiger Spielstand.
        Must(V.F.Season==0&&V.SeasonPart>=50,$"Später Frühling · Tag {V.F.Day}");int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        Tract Nearest(string use)=>(from x in Enumerable.Range(-6,13) from z in Enumerable.Range(-6,13) let t=new Tract(x,z) where V.OutfieldIn(t)?.Use.Key==use orderby t.Ring,t.X,t.Z select t).First();  // ↳ Wie in der Kernprobe.
        var hay=Nearest("heu");var meadow=V.OutfieldIn(hay)!;string name=V.OutfieldName(meadow);  // ↳ Die nächste Heuwiese.
        if(!V.Reachable(hay)){ChartPath(hay,false);LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;}  // ↳ Weg durch den Nebel, dann gültiger Spielstand.
        Ui.OpenLandMap(hay);yield return 0;yield return 0;  // ↳ Das Gebiet vor dem Gang.
        Must(V.LevelOf(hay)==TractLevel.Seen&&Ui.PlotHover(V.TractInfo(hay))==null&&!Ui.HasAction("Zur Fläche")&&Ui.HasAction("Gebiet erkunden")&&!Ui.Locked("Gebiet erkunden"),"Vor dem Gang kein Hinweis auf das Land");  // ↳ Erst erkunden.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster vor dem Gang.

        // 3 · Echter Gang: die Meldung nennt das Land, danach Fähnchen am Zeiger, Lage beim Gebiet und „Zur Fläche“.
        Hit("Gebiet erkunden");yield return 0;yield return 0;  // ↳ Startet den Gang.
        Must(Panel==""&&V.Player.Jobs.Count==1&&V.Player.Jobs[0].K==hay.Key,"Erkunden über das Fenster");Drain();yield return 0;yield return 0;  // ↳ Gang, Heimweg und Einlagern.
        string Said(string head)=>V.S.Journal.FirstOrDefault(e=>e.StartsWith($"Tag {V.F.Day}  ·  {head}",StringComparison.Ordinal)) is {} e?e[(e.IndexOf("  ·  ",StringComparison.Ordinal)+5)..]:"";  // ↳ Rückmeldung im Tagebuch, ohne den Tag.
        string found=Said("Neues Gebiet");  // ↳ Meldung des Gangs.
        Must(V.Explored(hay)&&found.Contains("Heuwiese zu verkaufen",StringComparison.Ordinal),"Land beim Erkunden entdeckt · "+found);  // ↳ Nutzung in der Meldung.
        Ui.OpenLandMap(hay);yield return 0;yield return 0;  // ↳ Das erkundete Gebiet.
        Must(Ui.PlotHover(V.TractInfo(hay)) is {} sale&&sale.EndsWith("Heuwiese zu verkaufen",StringComparison.Ordinal)&&Ui.TipFor("Außenfläche")==$"{meadow.Lay.Name}: {meadow.Lay.Note}","Fähnchen am Zeiger und Lage beim Gebiet");  // ↳ Hinweise.
        Must(Ui.HasAction("Zur Fläche")&&!Ui.Locked("Zur Fläche")&&Ui.RoleOf("Zur Fläche")!=FaceRole.Primary&&Ui.Locked("Gebiet erkunden"),"Zur Fläche neben dem gesperrten Gang ins Gebiet");  // ↳ Heute schon dort gewesen.
        // Fähnchen zum Kauf auf dem Fensterpapier (BP-012.05): „Land zu kaufen“ in der Legende und das Angebot beim Gebiet stehen hell
        // auf dem dunklen Fenster. Vorher standen sie tintendunkel und waren dort kaum zu sehen.
        static float Lowest((Color Tone,Color? Ground)[] marks)=>marks.Length==0?0:marks.Min(m=>m.Ground is {} g?Hud.Contrast(m.Tone,g):0);  // ↳ Schwächster Kontrast zum Papier darunter.
        var flags=Ui.PlotSigns.ToArray();float flagLow=Lowest(flags);  // ↳ Fähnchen auf dem Fensterpapier im letzten Bild.
        Must(flags.Length==2&&flagLow>=3,$"Fähnchen in Legende und Auswahl · {flags.Length} Zeichen ab {flagLow:0.0} : 1");  // ↳ Legende und Gebiet, hell auf dunklem Fenster.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Auswahl mit Angebot.

        // 4 · Flächenansicht: Kauf zum gezeigten Preis, danach Gang und Weg, der Weg zum gezeigten Preis und danach gesperrt.
        Hit("Zur Fläche");yield return 0;yield return 0;  // ↳ Rechte Seite wechselt.
        var buy=V.PreviewBuyOutfield(hay);decimal cash=V.F.Money;  // ↳ Angebot und Kasse.
        Must(Ui.landPlot&&Ui.plotAt==hay&&!Ui.HasAction("Landkarte näher")&&buy.Ok&&Ui.HasAction("Außenfläche kaufen")&&!Ui.Locked("Außenfläche kaufen")&&Ui.RoleOf("Außenfläche kaufen")==FaceRole.Primary&&  // ↳ Ansicht statt Steuerung, Kaufen als Hauptschaltfläche.
            !Ui.HasAction("Außenfläche hingehen")&&Hud.PlotRecord(V,meadow).Head==$"Verkauft von {meadow.Seller.Name}",$"Flächenansicht vor dem Kauf · {buy.Problem}");  // ↳ Verkäufer statt Besitz.
        var crest=Ui.PlotSigns.ToArray();float crestLow=Lowest(crest);  // ↳ Fähnchen im Kopf der Flächenansicht.
        Must(crest.Length==1&&crestLow>=3,$"Fähnchen im Kopf der Flächenansicht · {crest.Length} Zeichen ab {crestLow:0.0} : 1");  // ↳ Neben dem Namen der Fläche, hell auf dunklem Fenster.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Ansicht vor dem Kauf.
        Hit("Außenfläche kaufen");yield return 0;yield return 0;  // ↳ Kauft die Fläche.
        Must(V.PlotAt(hay)!=null&&V.F.Money==cash-buy.Price&&Note.Contains(name+" gekauft",StringComparison.Ordinal),$"Kauf zum gezeigten Preis · {Note}");  // ↳ Genau der Preis.
        var path=V.PreviewOutfieldPath(hay);int slow=V.PreviewOutfield(hay).Minutes;cash=V.F.Money;  // ↳ Weg und Dauer ohne Weg.
        Must(Ui.HasAction("Außenfläche hingehen")&&!Ui.Locked("Außenfläche hingehen")&&Ui.RoleOf("Außenfläche hingehen")==FaceRole.Primary&&path.Ok&&!Ui.Locked("Außenfläche Weg")&&  // ↳ Hingehen und Weg.
            Hud.PlotToday(V,meadow).Head==$"Heute zu holen: {Valley.HayCut(meadow,0)} kg Heu"&&Hud.PlotToday(V,meadow).Line.StartsWith("Ohne Platz auf einem Heuboden",StringComparison.Ordinal),$"Eigene Fläche · {Hud.PlotToday(V,meadow).Head}");  // ↳ Ertrag des Tags ohne Offenstall.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die eigene Fläche.
        Hit("Außenfläche Weg");yield return 0;yield return 0;  // ↳ Richtet den Weg her.
        var quote=V.PreviewOutfield(hay);  // ↳ Gang mit Weg.
        Must(V.PlotAt(hay)!.Path==V.F.Day&&V.F.Money==cash-path.Price&&quote.Minutes<slow&&Ui.Locked("Außenfläche Weg")&&Ui.TipFor("Außenfläche Weg")=="Der Weg ist schon hergerichtet.",$"Weg zum gezeigten Preis · {slow} gegen {quote.Minutes} Minuten");  // ↳ Kürzer und gesperrt.
        Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Speichern und Laden nach dem Kauf.
        Ui.OpenOutfield(hay);yield return 0;yield return 0;  // ↳ Direkt in die Flächenansicht.
        Must(Ui.landPlot&&Ui.PlotHover(V.TractInfo(hay))?.EndsWith("Deine Heuwiese",StringComparison.Ordinal)==true&&V.PreviewOutfield(hay)==quote,"Nach dem Laden die eigene Fläche");  // ↳ Besitz bleibt.

        // 5 · Gang über „Hingehen“: Schild am Ausgang, Zustand in Karte und Umland, Speichern unterwegs, Heu genau wie gezeigt.
        cash=V.F.Money;int kg=Valley.HayCut(meadow,0);  // ↳ Kasse und Schnitt.
        Hit("Außenfläche hingehen");yield return 0;yield return 0;  // ↳ Startet den Gang.
        Must(Panel==""&&V.Player.Jobs.Count==1&&V.Player.Jobs[0].K==meadow.Key,"Aufbruch über das Fenster");  // ↳ Ein Auftrag am Ausgang.
        var gate=V.Player.Jobs[0].Goal;for(int i=0;i<5000&&!V.Roaming;i++)V.Advance(.1/Valley.ClockRate);  // ↳ Bis zur Ankunft am Ausgang.
        Must(V.Roaming&&V.ForayName(meadow.Key)==name&&Ui.PlotTrip(meadow,true,458).StartsWith("Unterwegs zur Heuwiese",StringComparison.Ordinal),"Unterwegs zur Fläche · "+Ui.PlotTrip(meadow,true,458));  // ↳ Zustand mit Rückkehr.
        World.Focus(WorldView.Grid(gate),20);World.Pitch=Math.Min(World.Pitch,.9f);World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Kamera über dem Ausgang.
        Must(Ui.HasAction("Wegweiser Landkarte"),"Schild am Ausgang");Hit("Wegweiser Landkarte");yield return 0;yield return 0;  // ↳ Klick auf das Schild.
        Must(Panel=="karte"&&Ui.landPlot&&Ui.plotAt==hay&&Ui.Locked("Außenfläche hingehen")&&Ui.TipFor("Außenfläche hingehen")=="Beende zuerst die laufende Arbeit.","Schild öffnet die Flächenansicht · "+Ui.TipFor("Außenfläche hingehen"));  // ↳ Ein Gang zur Zeit.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Ansicht unterwegs.
        Ui.OpenLandMap(hay);yield return 0;yield return 0;regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Karte mit goldenem Rahmen und Zustand.
        Open("umland");yield return 0;yield return 0;regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Umland nennt die Fläche.
        Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Speichern und Laden unterwegs.
        Must(V.Roaming&&V.PreviewOutfield(hay).Problem=="Beende zuerst die laufende Arbeit.","Nach dem Laden weiter unterwegs");Drain();yield return 0;yield return 0;  // ↳ Rückkehr und Heimweg.
        string mowed=Said(name+"   ·   ");  // ↳ Meldung der Rückkehr.
        Must(V.F.Money==cash+kg*Outfields.HayRate&&mowed.Contains($"{kg} kg Heu gemäht",StringComparison.Ordinal)&&V.PlotAt(hay)!.Trips==1,$"Heu wie gezeigt · {cash}+{kg*Outfields.HayRate} gegen {V.F.Money} · {mowed}");  // ↳ Alles an den Nachbarhof.
        Ui.OpenOutfield(hay);yield return 0;yield return 0;  // ↳ Ansicht nach dem Gang.
        Must(Ui.Locked("Außenfläche hingehen")&&Ui.TipFor("Außenfläche hingehen")=="Heute warst du schon dort. Morgen wieder."&&Hud.PlotRecord(V,meadow).Line.Contains($"1 Gang, zusammen {kg} kg Heu, davon {kg} kg an den Nachbarhof",StringComparison.Ordinal),  // ↳ Ein Gang je Tag, Ertrag bisher.
            "Nach dem Gang · "+Hud.PlotRecord(V,meadow).Line);  // ↳ Zeile im Fehlerfall.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Ansicht nach dem Gang.
        Hit("Landkarte Fundstücke");yield return 0;yield return 0;Must(!Ui.landPlot&&!Ui.landFinds&&Ui.landPick==hay&&Ui.HasAction("Zur Fläche"),"Zurück zum gewählten Gebiet");  // ↳ Verweis im Kopf.

        // 6 · Verpachtete Fläche: Kauf, danach kein Gang und kein Weg, der nächste Zahltag steht da.
        var leased=Enumerable.Range(-6,13).SelectMany(x=>Enumerable.Range(-6,13).Select(z=>new Tract(x,z))).Where(t=>V.OutfieldIn(t)?.Use.Leased==true).OrderBy(t=>t.Ring).ThenBy(t=>t.X).ThenBy(t=>t.Z).First();  // ↳ Nächster Acker oder Schafweide.
        var tenancy=V.OutfieldIn(leased)!;ChartPath(leased,true);LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Gebiet erkundet, gültiger Spielstand.
        Ui.OpenOutfield(leased);yield return 0;yield return 0;cash=V.F.Money;var lease=V.PreviewBuyOutfield(leased);  // ↳ Ansicht, Kasse und Angebot.
        Must(lease.Ok&&lease.Price==Outfields.PriceFor(tenancy.Base,1),$"Zweite Fläche ein Viertel teurer · {lease.Problem}");Hit("Außenfläche kaufen");yield return 0;yield return 0;  // ↳ Kauft die Fläche.
        Must(V.PlotAt(leased)!=null&&V.F.Money==cash-lease.Price&&Ui.Locked("Außenfläche hingehen")&&Ui.TipFor("Außenfläche hingehen")==$"{tenancy.Tenant} bewirtschaftet {tenancy.Use.The} {tenancy.Use.Name} und zahlt dir Pacht."&&  // ↳ Kein Gang nötig.
            !Ui.HasAction("Außenfläche Weg")&&Hud.PlotToday(V,tenancy).Head.StartsWith("Nächste Pacht",StringComparison.Ordinal),$"Verpachtet · {Ui.TipFor("Außenfläche hingehen")} · {Hud.PlotToday(V,tenancy).Head}");  // ↳ Zahltag statt Ertrag.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die verpachtete Fläche.

        // 7 · Hofsuche führt zur zuerst gekauften Fläche.
        Open("find");yield return 0;  // ↳ Öffnet die Hofsuche.
        var global=Ui.Widget<LineEdit>("global");global.GrabFocus();global.Text="außenfläche";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Sucht nach den Außenflächen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Hit("Treffer Außenflächen");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="karte"&&Ui.landPlot&&Ui.plotAt==hay,"Hofsuche führt zur eigenen Fläche");Open("");yield return 0;  // ↳ Die Heuwiese.

        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK AUSSENFLÄCHEN IM SPIEL · Texte von {plots} Flächen aus 30 Gegenden passen · {name} erst nach dem Gang mit Fähnchen, Lage am Zeiger und „Zur Fläche“ · "+  // ↳ Meldet das Ergebnis.
            $"Kauf für {Euro.Show(buy.Price)}, Weg für {Euro.Show(path.Price)} kürzt den Gang von {slow} auf {quote.Minutes} Minuten · Gang über „Hingehen“ mit Schild am Ausgang und Speichern unterwegs, {kg} kg Heu für genau {Euro.Show(kg*Outfields.HayRate)} an den Nachbarhof · "+  // ↳ Kauf, Weg und Gang.
            $"{tenancy.Use.Name} verpachtet an {tenancy.Tenant} für {Euro.Show(lease.Price)} ohne Gang · Hofsuche führt hin · {regions} Bedienflächen ohne Überlagerung · "+  // ↳ Pacht und Flächen.
            $"Fähnchen zum Kauf hell auf dem Fenster in Legende, Auswahl und Kopf ab {Math.Min(flagLow,crestLow):0.0} : 1");  // ↳ Fähnchen auf dem Fensterpapier.
    }  // ↳ Ende von OutfieldMapChecks
}  // ↳ Ende von Main
