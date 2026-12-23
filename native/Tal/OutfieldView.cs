using Godot;  // ↳ Nutzt Flächen, Linien und Farben von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet das Fenster dem Tal zu.

// BP-012.05 · Außenflächen auf der Landkarte. In erkundeten Gebieten zeigt ein dunkles Fähnchen Land zu kaufen, eine eigene
// Fläche trägt es auf goldenem Grund. Rechts beim gewählten Gebiet stehen Nutzung, Größe und Preis, „Zur Fläche“ zeigt statt
// Steuerung, Legende und Gebiet die Flächenansicht: Nutzung und Lage, Ertrag je Jahreszeit, Verkäufer oder bisherige Gänge,
// was heute ansteht, der Weg und „Kaufen“, „Hingehen“ und „Weg herrichten“. Zahlen, Sperrgründe und Start stammen aus
// OutfieldWork.cs im Spielkern, das Fenster rechnet nichts selbst. Die Texte sind statisch mit dem Hof als Angabe, damit die
// Probe sie für jede Fläche aus dreißig Gegenden messen kann.
public partial class Hud  // ↳ Ergänzt die Landkarte um die Außenflächen.
{  // ↳ Beginn von Hud
    internal bool landPlot;  // ↳ Rechts die Flächenansicht statt Steuerung, Legende und Gebiet.
    internal Tract plotAt;  // ↳ Gebiet der gezeigten Fläche.

    // Öffnet die Landkarte gleich mit der Ansicht einer Fläche. Schild am Hofrand, Hofsuche und Probe nutzen diesen Weg.
    internal void OpenOutfield(Tract at){OpenLandMap(at);ShowOutfield(at);}  // ↳ Karte mit der Fläche in der Mitte.
    // Wechselt rechts zur Flächenansicht, Dorfansicht und Fundstücke treten zurück.
    internal void ShowOutfield(Tract at){plotAt=at;landPlot=true;landTown=false;landFinds=false;}  // ↳ Nur eine rechte Seite zur Zeit.
    // Hofsuche „Außenflächen“: die zuerst gekaufte Fläche, sonst das nächste erkundete Angebot, sonst die Karte mit dem
    // Vorschlag zum Erkunden.
    internal void OpenNearestOutfield(){  // ↳ Ring für Ring vom Hof aus.
        if(V.OwnedOutfields() is {Count:>0} own){OpenOutfield(own[0].Outfield.At);return;}  // ↳ Eigene Fläche zuerst.
        var known=(S.Survey?.Explored.Keys.AsEnumerable()??[]).Select(k=>Tract.Parse(k)).OfType<Tract>();  // ↳ Erkundete Gebiete aus dem Buch der Erkundung.
        foreach(var t in known.OrderBy(t=>t.Ring).ThenBy(t=>t.X).ThenBy(t=>t.Z))if(V.OutfieldIn(t)!=null){OpenOutfield(t);return;}  // ↳ Erstes Angebot in fester Reihenfolge.
        OpenLandMap();  // ↳ Noch kein Angebot bekannt, die Karte schlägt ein Gebiet zum Erkunden vor.
    }  // ↳ Ende von OpenNearestOutfield

    // Fähnchen einer Fläche auf der Karte, in der Legende und rechts beim Gebiet: dunkel zum Kauf, auf goldenem Grund im
    // eigenen Besitz. Auf dem Fensterpapier von Legende, Auswahl und Flächenansicht (onPaper) steht das Fähnchen zum Kauf in der
    // Farbe der Schrift daneben, hell auf dem dunklen Fenster. Vorher stand es dort tintendunkel vor „Land zu kaufen“ (BP-012.05).
    void PlotSign(Vector2 c,float size,bool owned,bool onPaper=false){  // ↳ Mitte und Kantenlänge, onPaper außerhalb der Kartenfläche.
        if(owned){DrawCircle(c,size*.6f,Ink);DrawCircle(c,size*.6f-Math.Max(1.5f,size*.08f),Ochre);}  // ↳ Goldene Scheibe mit dunklem Rand.
        Sign("land",c.X,c.Y,owned?size*.8f:size,owned?Pine:onPaper?PaperSign(c,plotSigns):Ink);  // ↳ Feld mit Fähnchen, auf der Scheibe etwas kleiner, zum Kauf auf dem Fenster hell.
    }  // ↳ Ende von PlotSign
    // Zeile am Zeiger über einem erkundeten Gebiet mit Fläche, sonst null.
    internal string? PlotHover(TractView v)=>v.Level!=TractLevel.Known||V.OutfieldIn(v.Tract) is not {} h?null:  // ↳ Erst nach dem Erkunden.
        $"{v.Name}   ·   {v.Form!.Name}   ·   "+(V.PlotAt(v.Tract)!=null?$"{h.Use.Your} {h.Use.Name}":$"{h.Use.Name} zu verkaufen");  // ↳ Flurname, Landschaft und Fläche.

    // Zeile beim gewählten Gebiet, etwa „Heuwiese zu verkaufen   ·   2200 m²   ·   253,00 €“ oder „Deine Heuwiese   ·   2200 m²
    // ·   Südhang“.
    internal static string PlotLine(Valley v,Outfield h)=>v.PlotAt(h.At)!=null?$"{h.Use.Your} {h.Use.Name}   ·   {h.Area} m²   ·   {h.Lay.Name}":  // ↳ Eigene Fläche.
        $"{h.Use.Name} zu verkaufen   ·   {h.Area} m²   ·   {Euro.Show(v.OutfieldPrice(h))}";  // ↳ Angebot mit heutigem Preis.
    // Zweite Zeile der Ansicht: Stand, Größe, Lage und Abstand.
    internal static string PlotSub(Valley v,Outfield h)=>$"{(v.PlotAt(h.At)==null?"Zu verkaufen":h.Use.Leased?"Verpachtet":"Deine Fläche")}   ·   {h.Area} m²   ·   {h.Lay.Name}   ·   {LandRing(h.At)}";  // ↳ Etwa „Zu verkaufen   ·   2200 m²   ·   Südhang   ·   2 Gebiete vom Hof“.
    // Ertrag je Jahreszeit in Worten, aus den Vorräten des Kerns.
    internal static string PlotYield(Valley v,Outfield h){  // ↳ Für Ansicht und Probe.
        var seasons=Valley.Content.Seasons;  // ↳ Frühling, Sommer, Herbst und Winter.
        switch(h.Use.Key){  // ↳ Je Nutzung eigene Sätze.
            case "heu":return $"Je Schnitt {Valley.HayCut(h,0)} kg Heu: im Frühling ab der Mitte, im Sommer und im Herbst als Grummet {Valley.HayCut(h,2)} kg. "+  // ↳ Drei Schnitte im Jahr.
                $"Was auf keinen Heuboden passt, kauft der Nachbarhof für {Euro.Show(Outfields.HayRate)} je kg.";  // ↳ Rest an den Nachbarhof.
            case "obst":  // ↳ Bäume und Früchte je Jahreszeit.
                string Ripe(int s)=>string.Join(", ",Valley.TreeFruits.Where(f=>v.OutfieldStock(h,f.Key,s)>0).Select(f=>v.OutfieldStock(h,f.Key,s) is var n&&n==1?$"1 {f.Name}":$"{n} {f.Plural}"));  // ↳ Etwa „7 Äpfel, 7 Zwetschgen“.
                string summer=Ripe(1),autumn=Ripe(2);  // ↳ Die beiden Erntezeiten.
                return $"{Outfields.TreeText(h)}. Im Sommer {(summer==""?"reift nichts":summer)}, im Herbst {(autumn==""?"nichts mehr":autumn)}.";  // ↳ Etwa „2 Apfelbäume und 2 Zwetschgenbäume. Im Sommer 7 Äpfel, 7 Zwetschgen, im Herbst …“.
            case "wald":  // ↳ Vorrat je Jahreszeit.
                var parts=Enumerable.Range(0,4).Select(s=>(Season:seasons[s],Goods:Outskirts.Goods.Where(g=>v.OutfieldStock(h,g.Key,s)>0).Select(g=>$"{v.OutfieldStock(h,g.Key,s)} × {g.Name}").ToArray())).Where(p=>p.Goods.Length>0);  // ↳ Nur Jahreszeiten mit Waren.
                return "Vorrat im "+string.Join(", im ",parts.Select(p=>$"{p.Season} {string.Join(" und ",p.Goods)}"))+". Je Gang ein Stück mehr als im freien Gebiet.";  // ↳ Etwa „Vorrat im Frühling 4 × Bärlauch, im Sommer 6 × Heidelbeeren“.
            case "teich":  // ↳ Angeln und Abfischen.
                int open=v.OutfieldStock(h,"carp",0)+v.OutfieldStock(h,"tench",0),carp=v.OutfieldStock(h,"carp",2),tench=v.OutfieldStock(h,"tench",2);  // ↳ Vorrat im Frühling und im Herbst.
                return $"Im Frühling und Sommer mit eigener Angel 1 bis 2 Fische je Gang, bis zu {open} je Jahreszeit. Im Herbst wird abgefischt: {carp} Karpfen"+  // ↳ Angeln und Abfischen.
                    (tench==0?"":tench==1?" und 1 Schleie":$" und {tench} Schleien")+". Im Winter friert der Weiher zu.";  // ↳ Schleien nur, wo der Weiher groß genug ist.
            default:return $"{h.Tenant} bewirtschaftet {h.Use.The} {h.Use.Name} und zahlt {Euro.Show(Outfields.RentOf(h))} Pacht "+  // ↳ Verpachtete Fläche.
                (h.Use.Key=="weide"?"am ersten Morgen von Frühling, Sommer und Herbst.":"am ersten Morgen des Herbsts.")+" Hingehen musst du nicht.";  // ↳ Zahltage.
        }  // ↳ Ende der Nutzungen
    }  // ↳ Ende von PlotYield
    // Verkäufer und Anlass vor dem Kauf, danach Kauf, Weg und was die Fläche gebracht hat.
    internal static (string Head,string Line) PlotRecord(Valley v,Outfield h){  // ↳ Für Ansicht und Probe.
        if(v.PlotAt(h.At) is not {} p)return ($"Verkauft von {h.Seller.Name}",h.Seller.Story);  // ↳ Wer verkauft und warum.
        string bought=$"Gekauft am Tag {p.Bought} für {Euro.Show(p.Price)}"+(p.Path>0?$", Weg seit Tag {p.Path}":"");  // ↳ Kauf und Weg.
        if(h.Use.Leased)return ($"Verpachtet an {h.Tenant}",bought+"   ·   "+(p.Rents==0?"noch keine Pacht erhalten":$"{p.Rents}-mal Pacht, zusammen {Euro.Show(p.Rents*Outfields.RentOf(h))}"));  // ↳ Pacht bisher.
        string sum=h.Use.Key=="heu"?(p.Yield.GetValueOrDefault(Outfields.Hay) is var kg&&kg>0?$"{kg} kg Heu"+(p.HaySold>0?$", davon {p.HaySold} kg an den Nachbarhof":""):""):  // ↳ Heu in kg.
            string.Join(", ",p.Yield.Select(e=>$"{e.Value} × {Valley.Content.Goods[e.Key].Name}"));  // ↳ Ware je Art.
        return ($"{h.Use.Your} {h.Use.Name} seit Tag {p.Bought}",bought+"   ·   "+(p.Trips==0?"noch nicht dort gewesen":Many(p.Trips,"Gang","Gänge")+(sum==""?"":", zusammen "+sum)));  // ↳ Gänge und Ertrag.
    }  // ↳ Ende von PlotRecord
    // Was heute ansteht: beim Angebot Preis und Folge, bei eigener Fläche der Ertrag des Tags, bei Pacht der nächste Zahltag.
    // Blocked meldet einen Sperrgrund aus dem Kern.
    internal static (string Head,string Line,bool Blocked) PlotToday(Valley v,Outfield h){  // ↳ Für Ansicht, Auswahl und Probe.
        if(v.PlotAt(h.At)==null){  // ↳ Angebot.
            int n=v.OutfieldsOwned;  // ↳ Schon gekaufte Flächen.
            return ($"Preis {Euro.Show(v.OutfieldPrice(h))}",n>=Outfields.Most?$"Mehr als {Outfields.Most} Außenflächen kann dein Hof nicht bewirtschaften.":  // ↳ Grenze.
                n==0?$"Die erste Außenfläche kostet den Grundpreis, jede weitere ein Viertel davon mehr. Bis zu {Outfields.Most} Flächen je Hof, sie zählen nicht zur Hoffläche.":  // ↳ Erste Fläche.
                $"Grundpreis {Euro.Show(h.Base)}, als {n+1}. Fläche {n*25} % mehr. Bis zu {Outfields.Most} Flächen je Hof, sie zählen nicht zur Hoffläche.",n>=Outfields.Most);  // ↳ Weitere Fläche.
        }  // ↳ Ende des Angebots
        if(h.Use.Leased){int days=v.NextRent(h)??0;return ($"Nächste Pacht {(days==1?"morgen":$"in {days} Tagen")}",$"{h.Tenant} zahlt dann {Euro.Show(Outfields.RentOf(h))}. Die Pacht steht in Kasse und Hofpost.",false);}  // ↳ Zahltag.
        var q=v.PreviewOutfield(h.At);  // ↳ Angebot des Gangs aus dem Kern.
        string hint=h.Use.Key=="heu"?(v.HayRoom<1000?"Ohne Platz auf einem Heuboden kauft der Nachbarhof das ganze Heu.":$"Auf den Heuböden ist Platz für {v.HayRoom/1000} kg, den Rest kauft der Nachbarhof."):  // ↳ Wohin das Heu geht.
            "Was nicht in Korb und Lager passt, bleibt für den nächsten Gang.";  // ↳ Rest bleibt draußen.
        return (q.Yield==""?"Heute nichts zu holen":$"Heute zu holen: {q.Yield}",q.Ok?hint:q.Problem,!q.Ok);  // ↳ Ertrag und Sperrgrund.
    }  // ↳ Ende von PlotToday
    // Weg zur Fläche in Worten, dieselbe Rechnung wie der Auftrag.
    internal static string PlotWay(Valley v,Outfield h){  // ↳ Für Ansicht und Probe.
        if(h.Use.Leased)return $"Im {LandBearing(h.At)}   ·   {LandRing(h.At)}   ·   der Pächter kommt selbst hin";  // ↳ Kein Gang nötig.
        if(v.OutfieldLeg(h.At) is not {} leg)return "Kein freier Weg zum Hofrand in dieser Richtung.";  // ↳ Rand verbaut.
        return $"Im {LandBearing(h.At)}   ·   {leg.Walk} Min. hin, {leg.Work} Min. dort, {leg.Walk} Min. zurück"+(v.PlotAt(h.At) is {Path:>0}?"   ·   auf deinem Weg":h.Lay.Key=="weg"?"   ·   am Feldweg":"");  // ↳ Hin, dort und zurück.
    }  // ↳ Ende von PlotWay
    // Ziel eines Gangs zur Fläche, etwa „zur Heuwiese“.
    internal static string PlotGoing(Outfield h)=>$"{h.Use.To} {h.Use.Name}";  // ↳ Mit Artikel im Dativ.
    // Zeile eines laufenden Gangs zur Fläche in 15 Punkten für Landkarte (lead) und Umland, mit Rückkehr, sobald die Figur
    // unterwegs ist. Ist der volle Name zu breit, steht nur die Nutzung da, etwa „Unterwegs zur Streuobstwiese, zurück gegen
    // 17:30 Uhr“ oder „Heuwiese am Erlengrund   ·   zurück gegen 17:30 Uhr“.
    internal string PlotTrip(Outfield h,bool lead,float width){  // ↳ Für Zustandszeilen und Probe.
        string when=V.ForayBack is {} back?$"zurück gegen {Valley.Clock(Math.Min(back,24*60-1))} Uhr":"";  // ↳ Rückkehr erst unterwegs.
        string Line(string name)=>lead?$"Unterwegs {h.Use.To} {name}"+(when==""?"":", "+when):name+(when==""?"":"   ·   "+when);  // ↳ Satz oder Name mit Rückkehr.
        string full=Line(V.OutfieldName(h));  // ↳ Mit Flurname.
        return SkyWidth(full,15)<=width?full:Line(h.Use.Name);  // ↳ Zur Not nur die Nutzung.
    }  // ↳ Ende von PlotTrip

    // Rechts beim gewählten Gebiet: Fähnchen, Nutzung mit Größe und Preis oder Besitz, darunter Nutzung oder Stand von heute.
    void PlotBrief(Outfield h){  // ↳ An der Stelle des entdeckten Orts.
        bool mine=V.PlotAt(h.At)!=null;var today=PlotToday(V,h);  // ↳ Besitz und heutiger Stand.
        PlotSign(new(LandX+9,600),18,mine,onPaper:true);T(PlotLine(V,h),LandX+24,600,LandW-24,17,Ink,false,true);  // ↳ Fähnchen und Zeile auf dem Fenster.
        Paragraph(mine?$"{today.Head}. {today.Line}":h.Use.Note,LandX,622,LandW,Fade,2,14,18);  // ↳ Stand der eigenen Fläche oder was die Nutzung bedeutet.
        hints.Add((new(LandX,590,LandW,20),"Außenfläche",true,$"{h.Lay.Name}: {h.Lay.Note}"));  // ↳ Lage am Zeiger.
    }  // ↳ Ende von PlotBrief

    // Die Flächenansicht rechts: Kopf, Nutzung und Lage, Ertrag, Verkäufer oder Besitz, heute, Weg und die Handlungen.
    void OutfieldView(){  // ↳ Anstelle von Steuerung, Legende und Gebiet.
        var t=plotAt;  // ↳ Gemerkte Fläche.
        if(!V.Explored(t)||V.OutfieldIn(t) is not {} h){landPlot=false;LandControls(LandSpans[landZoom]);LandLegend();LandChoice(V.TractInfo(landPick));return;}  // ↳ Ohne erkundetes Angebot die gewöhnliche Seite.
        var plot=V.PlotAt(t);string name=V.OutfieldName(h);  // ↳ Besitz und Name.
        PlotSign(new(LandX+13,236),24,plot!=null,onPaper:true);T(name,LandX+36,234,LandW-36,24,Ink,false,true);  // ↳ Fähnchen und Name auf dem Fenster.
        T(PlotSub(V,h),LandX,260,LandW,15,Green);Paragraph(h.Use.Note,LandX,286,LandW,Ink,2,14,18);  // ↳ Stand, Größe, Lage und Nutzung.
        Paragraph($"{h.Lay.Name}: {h.Lay.Note}",LandX,330,LandW,Fade,2,14,18);  // ↳ Was die Lage bedeutet.
        DrawLine(new(LandX,366),new(LandX+LandW,366),Line,1);  // ↳ Trennt Fläche und Ertrag.
        T("Ertrag",LandX,388,LandW,17,Ink,false,true);Paragraph(PlotYield(V,h),LandX,412,LandW,Ink,3,14,18);  // ↳ Je Jahreszeit in bis zu drei Zeilen.
        DrawLine(new(LandX,474),new(LandX+LandW,474),Line,1);  // ↳ Trennt Ertrag und Besitz.
        var (who,story)=PlotRecord(V,h);T(who,LandX,496,LandW,17,Ink,false,true);Paragraph(story,LandX,520,LandW,Fade,2,14,18);  // ↳ Verkäufer oder bisherige Gänge.
        DrawLine(new(LandX,560),new(LandX+LandW,560),Line,1);  // ↳ Trennt Besitz und heute.
        var (head,line,blocked)=PlotToday(V,h);T(head,LandX,582,LandW,17,Ink,false,true);Paragraph(line,LandX,606,LandW,blocked?Rust:Fade,2,14,18);  // ↳ Preis, Ertrag oder Zahltag.
        T(PlotWay(V,h),LandX,713,LandW,14,Fade);  // ↳ Weg über den Schaltflächen.
        if(plot==null){  // ↳ Angebot: kaufen.
            var buy=V.PreviewBuyOutfield(t);  // ↳ Vorschau aus dem Kern.
            Button(LandX,736,LandW,38,$"Kaufen   ·   {Euro.Show(buy.Price)}",()=>App.Act(V.BuyOutfield(buy),true),blocked:buy.Ok?null:buy.Problem,primary:buy.Ok,size:17,control:"Außenfläche kaufen",  // ↳ Kauft genau die gezeigte Fläche.
                advice:h.Use.Leased?$"{name} kaufen. {h.Tenant} bewirtschaftet sie weiter und zahlt dir die Pacht.":$"{name} kaufen. Danach gehst du selbst hin und holst den Ertrag.");  // ↳ Was der Kauf bringt.
            return;  // ↳ Mehr gibt es vor dem Kauf nicht.
        }  // ↳ Ende des Angebots
        var quote=V.PreviewOutfield(t);  // ↳ Vorschau des Gangs aus dem Kern.
        if(h.Use.Leased){Button(LandX,736,LandW,38,"Hingehen",()=>{},blocked:quote.Problem,size:17,control:"Außenfläche hingehen");return;}  // ↳ Verpachtet: der Grund steht an der gesperrten Schaltfläche.
        var path=V.PreviewOutfieldPath(t);float half=(LandW-8)/2;string to=PlotGoing(h);  // ↳ Weg und halbe Breite.
        Button(LandX,736,half,38,"Hingehen"+(quote.Minutes>0?$"   ·   {quote.Minutes} Min.":""),()=>{if(App.Act(V.GoToOutfield(quote),true))App.Open("");},  // ↳ Startet genau die gezeigte Vorschau und gibt den Blick frei.
            blocked:quote.Ok?null:quote.Problem,primary:quote.Ok,size:17,control:"Außenfläche hingehen",advice:$"{char.ToUpper(to[0])}{to[1..]} gehen und den Ertrag heimbringen.");  // ↳ Sperrgrund aus dem Kern.
        Button(LandX+half+8,736,half,38,$"Weg herrichten   ·   {Euro.Show(path.Price)}",()=>App.Act(V.BuildOutfieldPath(path),true),blocked:path.Ok?null:path.Problem,size:17,control:"Außenfläche Weg",  // ↳ Einmal je Fläche.
            advice:"Ein fester Weg bis an die Fläche. Danach geht der Gang gut ein Drittel schneller.");  // ↳ Was der Weg bringt.
    }  // ↳ Ende von OutfieldView
}  // ↳ Ende von Hud
