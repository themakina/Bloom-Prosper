using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Einstieg bis zum laufenden Hof: erst der erste Verkauf, danach drei Beete, ein Einkauf und vier verkaufte Stück.
// Läuft der Hof, nennt dieselbe Zeile weiter, was heute ansteht.
// Karte, Zeiger und Hinweiszeile sind reine Anzeige: Sie wählen höchstens ein Werkzeug oder öffnen ein Fenster.
// Beete, Saat, Wasser, Ernte, Bezahlung, Abholung und Verkauf löst weiterhin nur der Spieler aus.
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    internal enum AimKind { None, Control, Bed, Meadow }  // ↳ Definiert die Aufzählung AimKind
    // Inside: Das Ziel liegt im gerade geöffneten Fenster. Fehlt es dort, erklärt das Fenster selbst den Grund.
    internal readonly record struct Aim(AimKind Kind,string Label="",string Caption="",int Site=0,Cell Spot=default,bool Below=false,bool Inside=false);  // ↳ Definiert den Datensatz Aim
    Aim aim;  // ↳ Legt aim vom Typ Aim an
    StartStep? aimStep;  // ↳ Legt aimStep vom Typ StartStep? an
    bool aimFresh,aimHidden;  // ↳ Legt aimFresh, aimHidden vom Typ bool an
    float aimPulse;  // ↳ Legt aimPulse vom Typ float an
    Rect2 aimBounds;  // ↳ Legt aimBounds vom Typ Rect2 an
    (Valley? world,int revision,int jobs,Cell? spot) meadow;  // ↳ Legt meadow vom Typ (Valley? world,int revision,int jobs,Cell?… an
    Valley? saleWorld;  // ↳ Legt saleWorld vom Typ Valley? an
    bool soldBefore,settledBefore,settled;  // ↳ Legt soldBefore, settledBefore, settled vom Typ bool an
    decimal firstSale;  // ↳ Legt firstSale vom Typ decimal an
    float saleAge;  // ↳ Legt saleAge vom Typ float an
    string startLine="",startHead="";  // ↳ Legt startLine, startHead vom Typ string an
    (Valley? world,int revision,int jobs,float age,StartStep? step,(string Crop,int Density,int Site) seeds) today;  // ↳ Eine geänderte Saatwahl macht den alten Tageshinweis sofort ungültig.

    // Für Spielproben: Was im letzten Bild markiert war und wo es auf dem Bildschirm liegt.
    internal Aim Pointer=>Unmarked?default:aim;  // ↳ Pointer liefert je nach Unmarked entweder default oder aim
    internal Rect2 ControlBubble{get;private set;}  // ↳ Die Formatprobe sieht auch die Sprechblase unter dem markierten Knopf.
    internal Rect2 PointerBounds=>Unmarked?default:aimBounds;  // ↳ PointerBounds liefert je nach Unmarked entweder default oder aimBounds
    internal string StartLine=>Unmarked?"":startLine;  // ↳ StartLine liefert je nach Unmarked entweder "" oder startLine
    internal string StartHead=>Unmarked?"":startHead;  // ↳ StartHead liefert je nach Unmarked entweder "" oder startHead
    // Das Ziel liegt außerhalb des Bildes. Dann bietet die Zeile an, es zu zeigen.
    internal bool PointerHidden=>!Unmarked&&aimHidden;  // ↳ PointerHidden liefert !Unmarked&&aimHidden
    // Wie oft die Zeile des laufenden Hofs die Auskunft neu geholt hat.
    internal int LineRefreshes;  // ↳ Legt LineRefreshes vom Typ int an
    // Nachtansicht, Wegweiser und Produktblatt zeichnen keine Ziele.
    bool Unmarked=>V.Resting||Explaining||sheet!=null;  // ↳ Unmarked liefert V.Resting||Explaining||sheet!=null
    // Der Zeiger führt durch beide Lernwege des Einstiegs: bis zum ersten Verkauf und weiter zum laufenden Hof.
    internal bool FirstSaleGuided=>V.HelpState.Course=="start"&&V.Lesson!=null;  // ↳ FirstSaleGuided liefert V.HelpState.Course=="start"&&V.Lesson!…
    internal bool StartGuided=>FirstSaleGuided||V.HelpState.Course=="grow"&&V.Lesson!=null;  // ↳ StartGuided liefert FirstSaleGuided||V.HelpState.Course=…
    internal bool Celebrating=>(firstSale>0||settled)&&App.Panel==""&&App.Tool=="look"&&App.WakeTime<=0&&flyout=="";  // ↳ Celebrating liefert (firstSale>0||settled)&&App.Panel==""&&App…
    // Ohne Lernweg bleibt der nächste Schritt sichtbar. Läuft der Hof, nennt die Zeile, was heute ansteht.
    bool Coached{  // ↳ Definiert die Eigenschaft Coached vom Typ bool
        get{var h=V.HelpState;return h.Prompt&&h.Level!=HelpLevel.Experte;}  // ↳ Ergänzt die Deklaration von Coached
    }  // ↳ Ende von Coached
    // Auf einem großen Hof kostet die Auskunft mehr als am ersten Tag. Sie wird neu geholt, wenn sich Spielstand oder Aufträge ändern, sonst viermal je Sekunde.
    StartStep DayLine(){  // ↳ Definiert DayLine mit Rückgabetyp StartStep
        int jobs=V.Player.Jobs.Count+V.Helper.Jobs.Count;  // ↳ Initialisiert jobs mit V.Player.Jobs.Count+V.Helper.Jobs.Count
        today.age+=elapsed;  // ↳ Ergänzt today.age um elapsed
        var seeds=(App.Crop,App.Density,seedArea);  // ↳ Dichte und Bereich können sich ohne Änderung am eigentlichen Hof ändern.
        if(today.step==null||!ReferenceEquals(today.world,V)||today.revision!=V.Revision||today.jobs!=jobs||today.seeds!=seeds||today.age>=.25f){  // ↳ Prüft die Saat bei einer neuen Auswahl vor dem regulären Zeitintervall.
            today=(V,V.Revision,jobs,0,CurrentStep(),seeds);LineRefreshes++;  // ↳ Puffert die Antwort nur für die gerade geprüfte Auswahl.
        }  // ↳ Ende von Bedingung today.step==null||!ReferenceEqua…
        return today.step!;  // ↳ Liefert today.step!
    }  // ↳ Ende von DayLine
    // Bis zum ersten Verkauf gehört der Lernweg „Dein erster Verkauf“ dazu, danach „Dein Hof wächst“.
    string Chapter=>V.HasSold?"grow":"start";  // ↳ Chapter liefert je nach V.HasSold entweder "grow" oder "start"
    bool WelcomeDue{  // ↳ Definiert die Eigenschaft WelcomeDue vom Typ bool
        get{  // ↳ Ergänzt die Deklaration von WelcomeDue
            var h=V.HelpState;  // ↳ Initialisiert h mit V.HelpState
            return h.Prompt&&F.Tiles.Count==0&&F.Day==1&&h.Read.Count==0&&h.Steps.Count==0&&h.Course==""&&h.Pinned==""&&  // ↳ Liefert h.Prompt&&F.Tiles.Count==0&&F.Day==1&&h…
                App.Panel==""&&App.Tool=="look"&&!V.Busy&&App.WakeTime<=0&&!V.HasSold;  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von get
    }  // ↳ Ende von WelcomeDue
    static string ToolName(string tool)=>tool switch{"inspect"=>"Zum Beet","rest"=>"Ausruhen","coop"=>"Stall","hive"=>"Bienenstand","bank"=>"Hofkasse","tax"=>"Steuern","chain"=>"Vlies legen",_=>Captions[Math.Max(0,Array.IndexOf(Tools,tool))]};  // ↳ ToolName liefert den passenden Fall für tool
    float Wave=>StylePrefs.Still?1:.5f+.5f*Mathf.Sin(aimPulse*5.2f);  // ↳ Wave liefert je nach StylePrefs.Still entweder 1 oder .5f+.5f*Mathf.Sin…
    StartStep CurrentStep()=>V.NextStep(App.Crop,App.Density,seedArea,App.Desk.SeedDensity);  // ↳ Der Lernweg prüft auch den beim Kulturwechsel wirksamen Abstand.
    static Aim Press(string label,string caption,bool below=false,bool inside=false)=>new(AimKind.Control,label,caption,Below:below,Inside:inside);  // ↳ Press liefert eine neue Instanz mit (AimKind.Control,label,caption,Below:below…
    // Gespräch und Baumaterial belegen dasselbe Fenster. Dann führt der Zeiger über × zurück.
    bool TradeShown=>talk==null&&materialSite<=0;  // ↳ TradeShown liefert talk==null&&materialSite<=0
    // Ziel in „Handel & Vorräte“. Aus dem Fachmarkt führt der Weg erst dorthin zurück.
    Aim Trade(string label,string caption,bool below=false){  // ↳ Definiert Trade mit Rückgabetyp Aim
        if(App.Panel!="shop")return Press("Handel","Klicke auf „Handel“");  // ↳ Liefert Press("Handel","Klicke auf „Handel“"), falls App.Panel!="shop"
        if(shopping)return Press("Handel & Vorräte","Zurück zu „Handel & Vorräte“",inside:true);  // ↳ Liefert Press("Handel & Vorräte","Zurück zu…, falls shopping
        return Press(label,caption,below,TradeShown);  // ↳ Liefert Press(label,caption,below,TradeShown)
    }  // ↳ Ende von Trade
    // Vom Preis in „Handel“ bis zur Bestellung im Fachmarkt. Bezahlt wird nur mit dem eigenen Klick.
    Aim Purchase(string item){  // ↳ Definiert Purchase mit Rückgabetyp Aim
        string name=Valley.Content.Goods[item].Name;  // ↳ Initialisiert name mit Valley.Content.Goods[item].Name
        if(App.Panel=="shop"&&shopping){  // ↳ Führt den Zweig aus, wenn App.Panel=="shop"&&shopping
            if(basketRows.Count>0)return Press("Zurück zum Warenkorb","Prüfe deinen Warenkorb",inside:true);  // ↳ Verlässt die Preisaufschlüsselung vor der Kaufempfehlung.
            if(shoppingList.Any(l=>l.Key==item))return storePane==StorePane.Basket?Press("Fachmarkt bezahlen","Bezahle mit „Direkt bestellen“",true,true):Press("Marktkorb","Öffne den Warenkorb",inside:true);  // ↳ Verweist nur bei sichtbarem Beleg auf die Kasse.
            if(storePane!=StorePane.Articles&&storePane!=StorePane.Basket)return Press("Marktartikel","Öffne die Artikelsuche",inside:true);  // ↳ Führt aus Lieferplan oder Vorbestellungen zum Produkt zurück.
            return product==item?Press("Auf die Liste","Lege "+name+" auf die Liste",inside:true):Press("Handel & Vorräte","Zurück zur Saatliste",inside:true);  // ↳ Liefert je nach product==item entweder Press("Auf die… oder Press("Handel &…
        }  // ↳ Ende von Bedingung App.Panel=="shop"&&shopping
        int index=Array.IndexOf(Main.CropsList,item);  // ↳ Initialisiert index mit Array.IndexOf(Main.CropsList,item)
        if(index<0)return default;  // ↳ Liefert default, falls index<0
        if(index/SeedRows!=shopSeedPage)return Trade(index/SeedRows>shopSeedPage?"Sortiment weiter":"Sortiment zurück","Blättere zu "+name);  // ↳ Liefert Trade(index/SeedRows>shopSeedPage?"Sortime…, falls index/SeedRows!=shopSeedPage
        return Trade("Einkauf "+item,"Klicke auf den Preis");  // ↳ Liefert Trade("Einkauf "+item,"Klicke auf den…
    }  // ↳ Ende von Purchase

    Cell? FreeMeadow(){  // ↳ Definiert FreeMeadow mit Rückgabetyp Cell?
        int jobs=V.Player.Jobs.Count;  // ↳ Initialisiert jobs mit V.Player.Jobs.Count
        if(!ReferenceEquals(meadow.world,V)||meadow.revision!=V.Revision||meadow.jobs!=jobs)meadow=(V,V.Revision,jobs,V.BedSpot());  // ↳ Setzt meadow auf (V,V.Revision,jobs,V.BedSpot()), falls !ReferenceEquals(meadow.world,V)||meadow…
        return meadow.spot;  // ↳ Liefert meadow.spot
    }  // ↳ Ende von FreeMeadow

    Cell? MeadowReturn()=>App.Drag==null&&App.Draft!=null&&App.BedPreview!=null&&App.ForeignBed?FreeMeadow():null;  // ↳ Nur eine abgeschlossene fremde Auswahl mit erreichbarer Alternative bekommt einen Rückweg.
    void ShowOwnMeadow(){  // ↳ Führt nach der ausdrücklichen Entscheidung zum nächsten geprüften Platz.
        if(MeadowReturn() is not {} spot)return;  // ↳ Behält die Zeichnung, wenn das Ziel inzwischen nicht mehr frei ist.
        App.ResetDrawing();App.Eraser=false;App.NoteTime=0;  // ↳ Löst die fremde Auswahl und macht den nächsten Strich wieder zum Malen.
        float offset=App.PaintBed?.5f:1;  // ↳ Der Pinsel belegt einen Quadratmeter, das Raster vier.
        View.Focus(new(spot.X+offset,0,spot.Z+offset),20);  // ↳ Bewegt nur die Kamera und erteilt keinen Auftrag.
    }  // ↳ Ende der Rückkehr zur eigenen Wiese.

    // Ein Klick legt ein rundes Beet von einem Meter an. In der Hofansicht aus 17 m ist das nur ein kleiner Fleck.
    // Im Lernweg fährt die Kamera nach „Beete anlegen“ einmal an die geplante Fläche heran und blickt etwas steiler
    // auf die Erde. Die Blickrichtung bleibt, die Kamera geht nie weiter weg und folgt keiner Figur, die gerade verfolgt wird (BP-136.07).
    internal const float FirstBedView=7,FirstBedTilt=.8f;  // ↳ Abstand in Metern und Neigung von 46°: Ein Beet von einem Meter füllt gut ein Sechstel der Bildhöhe.
    internal void FirstBedOrdered(){  // ↳ Aufruf nach dem ersten erfolgreichen Beetauftrag eines Hofs.
        if(!StartGuided||View.Follow)return;  // ↳ Frei gespielt oder mit verfolgter Figur bleibt die Kamera, wo sie ist.
        float left=float.MaxValue,top=float.MaxValue,right=float.MinValue,bottom=float.MinValue;  // ↳ Gemeinsamer Rahmen aller neu geplanten Flächen.
        foreach(var job in V.Player.Jobs)  // ↳ Vor dem Auftrag gab es keine Beetarbeit, jede gefundene ist neu.
            if(job is {Tool:"hoe",Form:{} form})foreach(var p in form.Rim){left=Math.Min(left,p.X);right=Math.Max(right,p.X);top=Math.Min(top,p.Y);bottom=Math.Max(bottom,p.Y);}  // ↳ Rand in Weltmetern.
        if(left>right)return;  // ↳ Ohne gezeichnete Kontur gibt es nichts zu zeigen.
        float span=Math.Max(right-left,bottom-top);  // ↳ Größte Ausdehnung der geplanten Erde.
        float range=Math.Min(View.Distance,Math.Max(FirstBedView,span*1.6f));  // ↳ Eine große Fläche passt ganz ins Bild. Die Kamera kommt nur näher, nie weiter weg.
        View.Focus(new((left+right)*.5f,0,(top+bottom)*.5f),range);  // ↳ Gleitet hin und erteilt keinen Auftrag.
        View.Pitch=Math.Max(View.Pitch,FirstBedTilt);  // ↳ Von oben verdeckt die Figur beim Umgraben weniger von der Erde.
    }  // ↳ Ende von FirstBedOrdered

    // Das Ziel folgt dem Spielstand und dem, was gerade geöffnet ist. Es wird nichts gemerkt.
    Aim ResolveAim(){  // ↳ Definiert ResolveAim mit Rückgabetyp Aim
        aimStep=null;  // ↳ Setzt aimStep auf null
        if(!StartGuided||App.MustChoose||App.Field.Visible||App.Photo||V.Resting)return default;  // ↳ Liefert default, falls !StartGuided||App.MustChoose||App.Field…
        if(App.PointSeedsActive||planningSeed||densityView)return default;  // ↳ Punktentwurf, Saatplan und Dichtevergleich haben eigene Prüfungen und Bedienwege.
        var step=aimStep=CurrentStep();  // ↳ Ziel, Sorte und Mengen stammen aus derselben Abfrage.
        string panel=App.Panel,tool=App.Tool;  // ↳ Legt panel, tool vom Typ string an
        switch(step.Stage){  // ↳ Wählt den Fall für step.Stage
            case StartStage.Bed:case StartStage.Expand:  // ↳ Behandelt den Wert StartStage.Bed
                if(tool!="hoe")return Press("Beete","Klicke auf „Beete“");  // ↳ Liefert Press("Beete","Klicke auf „Beete“"), falls tool!="hoe"
                if(MeadowReturn()!=null)return Press("Zur Wiese","Löse die Auswahl und zeige deine Wiese",true);  // ↳ Außerhalb des Hofs führt die Hilfe direkt zu einem zulässigen neuen Versuch.
                if(App.PaintBed&&App.Drag==null){  // ↳ Erst nach dem Loslassen steht fest, welche Pinselinseln gesperrt sind.
                    if(App.InkBed&&App.BedPreview is {Painted:{} fields}&&fields.Any(b=>b.Area<.5))  // ↳ Zu wenig gezeichnete Erde braucht mehr Fläche.
                        return Press("Malen","Male weiter, bis jedes Beet mindestens 0,50 m² groß ist");  // ↳ Der Radierer würde die zu kleine Fläche weiter verkleinern.
                    if(App.Draft!=null&&App.BedPreview is {Skipped.Count:>0})  // ↳ Schon eine gesperrte Insel verhindert den gesamten Auftrag. Der Bauplan nennt den Grund.
                        return Press("Radierer",App.Eraser?"Radiere nur die gesperrten Stellen aus":"Wähle den Radierer für gesperrte Stellen");  // ↳ Erhält freie Striche und überlässt die Korrektur der spielenden Person.
                    if(App.Draft==null&&App.Eraser)return Press("Malen","Wähle Malen für dein Beet");  // ↳ Nach dem letzten gelöschten Punkt würde ein Klick auf die Wiese weiter radieren.
                }  // ↳ Andere Zeichenformen dürfen weiterhin nur die freien Beete bestätigen.
                if(App.Draft!=null&&App.Drag==null&&App.BedPreview is {} draft){  // ↳ Prüft den fertigen Entwurf vor der Bestätigung.
                    if(draft.Ready.Count>0&&(!App.PaintBed||draft.Skipped.Count==0))return Press("Beete anlegen",  // ↳ Das Raster darf freie Beete aus einer gemischten Auswahl anlegen.
                        draft.Skipped.Count>0?"Bestätige nur die freien Beete":draft.Ready.Count==1?"Bestätige das Beet":"Bestätige die Beete",true);  // ↳ Benennt die Teilbestätigung ausdrücklich.
                    if(App.Layout==PlotStyle.Rectangle&&draft.Skipped.Count>0)return Press("Lösen","Löse das gesperrte Rechteck",true);  // ↳ Bei vollständig belegtem Raster bleibt die Hilfe erreichbar.
                }  // ↳ Ende der Prüfung für gezeichnete Beete.
                if(App.Drag!=null||App.Draft!=null)return default;  // ↳ Liefert default, falls App.Drag!=null||App.Draft!=null
                return FreeMeadow() is {} spot?new(AimKind.Meadow,Caption:"Klicke hier auf die Wiese",Spot:spot):default;  // ↳ Liefert je nach FreeMeadow() is {} spot entweder new(AimKind… oder default
            case StartStage.Seed:  // ↳ Behandelt den Wert StartStage.Seed
                if(panel!="seeds")return Press("Saatgut","Klicke auf „Saatgut“");  // ↳ Liefert Press("Saatgut","Klicke auf „Saatgut“"), falls panel!="seeds"
                if(step.Site==0)return default;  // ↳ Nach dem Wegfall des Ziels keine andere Fläche vorgeben.
                if(tool=="sow"&&App.Crop==step.SowCrop)return new(AimKind.Bed,Caption:"Klicke auf das freie Beet",Site:step.Site);  // ↳ Nur die im Kern bestätigte Kombination erhält einen Zielpfeil.
                int index=Array.IndexOf(Main.CropsList,step.SowCrop);  // ↳ Andernfalls führt der Pfeil zur verwendbaren Alternative.
                if(index<0)return default;  // ↳ Liefert default, falls index<0
                if(index/SeedRows!=seedPage)return Press(index/SeedRows>seedPage?"Saat weiter":"Saat zurück","Blättere zur Saat mit Vorrat");  // ↳ Liefert Press(index/SeedRows>seedPage?"Saat…, falls index/SeedRows!=seedPage
                string name=Valley.Content.Goods[Main.CropsList[index]].Name;  // ↳ Initialisiert name mit Valley.Content.Goods[Main.CropsList[index]…
                return Press(name,"Wähle "+name);  // ↳ Liefert Press(name,"Wähle "+name)
            case StartStage.SeedShop when step.Item=="":  // ↳ Ergänzt die Deklaration von Fallunterscheidung für step.Stage
                return F.DailySeed?default:Trade("+ 2 Radieschensamen   ·   täglich","Hole das Saatgeschenk");  // ↳ Liefert je nach F.DailySeed entweder default oder Trade("+ 2…
            case StartStage.SeedShop:case StartStage.Buy:  // ↳ Behandelt den Wert StartStage.SeedShop
                return Purchase(step.Item);  // ↳ Liefert Purchase(step.Item)
            case StartStage.Pickup:  // ↳ Behandelt den Wert StartStage.Pickup
                if(panel!="shop")return Press("Handel","Klicke auf „Handel“");  // ↳ Liefert Press("Handel","Klicke auf „Handel“"), falls panel!="shop"
                if(!shopping)return Press("Fachmarkt","Öffne die Abholung",inside:TradeShown);  // ↳ Liefert Press("Fachmarkt","Öffne die Abholung"…, falls !shopping
                if(storePane!=StorePane.Basket)return Press("Marktkorb","Öffne die Abholung",inside:true);  // ↳ Zeigt den Abholreiter vor dem eigentlichen Start.
                if(staffPickup)return Press("Selbst abholen","Wähle „Selbst abholen“",inside:true);  // ↳ Wechselt bei ausgewählter Hilfe zur eigenen Abholung.
                return Press("Abholung starten","Starte die Abholung",true,true);  // ↳ Liefert Press("Abholung starten","Starte die…
            case StartStage.Water:  // ↳ Behandelt den Wert StartStage.Water
                if(tool!="water")return Press("Gießen","Klicke auf „Gießen“");  // ↳ Liefert Press("Gießen","Klicke auf „Gießen“"), falls tool!="water"
                return new(AimKind.Bed,Caption:V.By(step.Site)?.Kind=="apple"?"Klicke auf den Apfelbaum":"Klicke auf das Beet",Site:step.Site);  // ↳ Liefert eine neue Instanz mit (AimKind.Bed,Caption:V.By(step.Site)?.Kind…
            case StartStage.Weed:  // ↳ Behandelt den Wert StartStage.Weed
                if(tool!="weed")return Press("Jäten","Klicke auf „Jäten“");  // ↳ Liefert Press("Jäten","Klicke auf „Jäten“"), falls tool!="weed"
                return new(AimKind.Bed,Caption:"Klicke auf das Beet",Site:step.Site);  // ↳ Liefert eine neue Instanz mit (AimKind.Bed,Caption:"Klicke auf das Beet"…
            case StartStage.Grow when step.Tool!="rest"&&V.F.Find(step.Site) is {Ripening:2}:return default;  // ↳ Eine reife Kreuzung braucht eine Entscheidung oder Platz, keine Nachtruhe.
            case StartStage.DryWell:case StartStage.Grow:case StartStage.Tomorrow:  // ↳ Behandelt den Wert StartStage.DryWell
                if(panel!="day")return Press("Ausruhen","Klicke auf „Ausruhen“");  // ↳ Liefert Press("Ausruhen","Klicke auf „Ausruhen“"), falls panel!="day"
                if(!App.Tomorrow)return Press("Morgen","Wähle „Morgen“",inside:true);  // ↳ Liefert Press("Morgen","Wähle „Morgen“"…, falls !App.Tomorrow
                return Press("Ruhe beginnen","Starte die Nachtruhe",true,true);  // ↳ Liefert Press("Ruhe beginnen","Starte die…
            case StartStage.Ripe:  // ↳ Behandelt den Wert StartStage.Ripe
                if(tool!="harvest")return Press("Ernten","Klicke auf „Ernten“");  // ↳ Liefert Press("Ernten","Klicke auf „Ernten“"), falls tool!="harvest"
                return new(AimKind.Bed,Caption:V.By(step.Site)?.Kind=="apple"?"Klicke auf den Apfelbaum":"Klicke auf das reife Beet",Site:step.Site);  // ↳ Liefert eine neue Instanz mit (AimKind.Bed,Caption:V.By(step.Site)?.Kind…
            case StartStage.Stock:  // ↳ Behandelt den Wert StartStage.Stock
                if(step.Tool=="freight")return default;  // ↳ Kühlware wird über den Liefervergleich statt über den Markt geführt.
                return Trade("Zum Markt bringen","Bringe die Ware zum Markt",true);  // ↳ Liefert Trade("Zum Markt bringen","Bringe die Ware…
            default:return default;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für step.Stage
    }  // ↳ Ende von ResolveAim

    // Hinweiszeile und Rückmeldungen teilen sich ein Band über der Werkzeugleiste. Ein Beet darunter gilt als verdeckt.
    Rect2 LineArea{  // ↳ Definiert die Eigenschaft LineArea vom Typ Rect2
        get{float z=HudZoom;return new((ScreenSize.X-1600*z)*.5f+410*z,ScreenSize.Y-900*z+682*z,780*z,82*z);}  // ↳ Ergänzt die Deklaration von LineArea
    }  // ↳ Ende von LineArea
    bool InView(Vector2 p)=>p.X>50&&p.X<ScreenSize.X-50&&p.Y>240*HudZoom&&p.Y<ScreenSize.Y-150*HudZoom&&  // ↳ InView liefert p.X>50&&p.X<ScreenSize.X-50&&p…
        !(InPanel&&!folded&&panelRect.Grow(14).HasPoint(p))&&!LineArea.Grow(22).HasPoint(p);  // ↳ Ergänzt die Deklaration von InView
    internal Vector3 AimPoint=>aim.Kind==AimKind.Bed&&V.By(aim.Site) is {} bed?WorldView.Locate(bed):new(aim.Spot.X+(App.PaintBed?.5f:1),0,aim.Spot.Z+(App.PaintBed?.5f:1));  // ↳ Zeigt auf die Mitte der jeweils angebotenen Fläche.

    // Ziele in der Welt liegen unter der Oberfläche, damit kein Fenster verdeckt wird.
    void StartMarks(){  // ↳ Definiert die Aktion StartMarks
        aim=ResolveAim();aimFresh=true;aimHidden=false;aimBounds=default;startLine=startHead="";  // ↳ Setzt aim auf ResolveAim()
        if(aim.Kind is not (AimKind.Bed or AimKind.Meadow))return;  // ↳ Beendet den Aufruf, falls aim.Kind is not (AimKind.Bed or AimKind…
        float wave=Wave;  // ↳ Initialisiert wave mit Wave
        if(aim.Kind==AimKind.Bed){  // ↳ Führt den Zweig aus, wenn aim.Kind==AimKind.Bed
            if(V.By(aim.Site) is not {} bed){aim=default;return;}  // ↳ Führt den Zweig aus, wenn V.By(aim.Site) is not {} bed
            Outline(bed,Ochre,.15f+.15f*wave,3.4f);  // ↳ Ruft Outline auf
        }else if(App.InkBed)BrushRing(AimPoint.X,AimPoint.Z,App.InkWidth/200f,0);  // ↳ Im freien Modus zeigt auch die Lernhilfe die runde Pinselspitze.
        else Boundary(aim.Spot.X,aim.Spot.Z,App.PaintBed?1:2,App.PaintBed?1:2,Ochre,.14f+.18f*wave,2.8f);  // ↳ Wechselt zum Alternativzweig.
        var point=View.OnGround(AimPoint+Vector3.Up*.3f);  // ↳ Initialisiert point mit View.OnGround(AimPoint+Vector3.Up*.3f)
        if(!View.Eye.IsPositionBehind(point)){  // ↳ Führt den Zweig aus, wenn !View.Eye.IsPositionBehind(point)
            var p=View.Eye.UnprojectPosition(point);  // ↳ Initialisiert p mit View.Eye.UnprojectPosition(point)
            if(InView(p)){  // ↳ Führt den Zweig aus, wenn InView(p)
                aimBounds=new(p-new Vector2(22,22),new Vector2(44,44));  // ↳ Setzt aimBounds auf eine neue Instanz mit (p-new Vector2(22,22),new Vector2(44,44))
                Bubble(aimBounds,aim.Caption,false);  // ↳ Ruft Bubble auf
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung InView(p)
        }  // ↳ Ende von Bedingung !View.Eye.IsPositionBehind(point…
        aimHidden=true;  // ↳ Setzt aimHidden auf true
    }  // ↳ Ende von StartMarks

    // Zeile über der Werkzeugleiste. Liefert true, wenn sie die allgemeinen Tipps ersetzt.
    bool StartTip(){  // ↳ Definiert StartTip mit Rückgabetyp bool
        bool guided=StartGuided;  // ↳ Initialisiert guided mit StartGuided
        if(!guided&&!Coached||App.MustChoose||App.Draft!=null||App.Drag!=null)return false;  // ↳ Liefert false, falls !guided&&!Coached||App.MustChoose||App…
        // Auf dem leeren Hof stellt die Willkommenskarte dieselbe Frage.
        if(WelcomeDue)return true;  // ↳ Liefert true, falls WelcomeDue
        // Die Karte zum Verkauf oder zum Hofaufbau nennt den nächsten Schritt selbst.
        if(!guided&&Celebrating)return false;  // ↳ Liefert false, falls !guided&&Celebrating
        if(App.Panel is not ("" or "garden" or "seeds" or "waterplan")){  // ↳ Führt den Zweig aus, wenn App.Panel is not ("" or "garden" or…
            // Die Sprechblase an der Leiste braucht den Platz der Tippzeile.
            return guided&&aim.Kind==AimKind.Control&&Captions.Contains(aim.Label);  // ↳ Liefert guided&&aim.Kind==AimKind…
        }  // ↳ Ende von Bedingung App.Panel is not ("" or "garden"…
        var step=guided?aimStep:V.Established?DayLine():CurrentStep();  // ↳ Zeiger und freie Hilfe beachten dieselbe Saatwahl.
        if(step==null)return false;  // ↳ Liefert false, falls step==null
        bool idle=App.Tool=="look"&&App.Panel=="";  // ↳ Initialisiert idle mit App.Tool=="look"&&App.Panel==""
        if(guided){  // ↳ Führt den Zweig aus, wenn guided
            if(aimHidden){  // ↳ Führt den Zweig aus, wenn aimHidden
                NextLine(step,aim.Kind==AimKind.Meadow?"Wiese zeigen":"Beet zeigen",()=>View.Show(AimPoint,20,.3f),"Ziel zeigen");  // ↳ Zeigt das verdeckte Ziel, in der Ego-Ansicht dreht sich der Blick dorthin (BP-100.09).
                return true;  // ↳ Liefert true
            }  // ↳ Ende von Bedingung aimHidden
            if(step.Tool=="inspect"&&idle){NextLine(step);return true;}  // ↳ Auch im Lernweg öffnet die Hinweiszeile nur das Mutterbeet.
            if(step.Waiting){WaitLine(step);return true;}  // ↳ Führt den Zweig aus, wenn step.Waiting
            // Stall, Hofkasse und Futterkauf liegen nicht an der Leiste. Dorthin führt die Schaltfläche der Zeile.
            if(aim.Kind==AimKind.None&&idle&&step.Stage is StartStage.Coop or StartStage.Eggs or StartStage.Bank or StartStage.Fodder or StartStage.Stock){NextLine(step);return true;}  // ↳ Bietet bei Kühlware den direkten Einstieg über die Hinweiszeile an.
            return aim.Kind==AimKind.Control&&(idle||Captions.Contains(aim.Label));  // ↳ Liefert aim.Kind==AimKind.Control&&(idle||Captions…
        }  // ↳ Ende von Bedingung guided
        // Fehlt im Stall etwas oder läuft Ware ab, die die Zeile nicht nennt, bleibt der Hinweis darauf stehen, bevor es zur Nachtruhe geht.
        if(V.Established&&step.Tool=="rest"&&MissingCare+DueToday>0)return false;  // ↳ Liefert false, falls V.Established&&step.Tool=…
        if(step.Waiting){  // ↳ Führt den Zweig aus, wenn step.Waiting
            if(!idle)return false;  // ↳ Liefert false, falls !idle
            WaitLine(step);return true;  // ↳ Ruft WaitLine mit step auf
        }  // ↳ Ende von Bedingung step.Waiting
        // Im Einstieg führt die Zeile auch von einem anderen Werkzeug zurück. Auf dem laufenden Hof steht sie nur, solange kein Werkzeug gewählt ist.
        bool other=!V.Established&&App.Tool is "hoe" or "sow" or "water" or "harvest" or "weed" or "feed"&&App.Tool!=step.Tool;  // ↳ Initialisiert other mit !V.Established&&App.Tool is "hoe" or "sow"…
        if(!idle&&!other)return false;  // ↳ Liefert false, falls !idle&&!other
        NextLine(step);return true;  // ↳ Ruft NextLine mit step auf
    }  // ↳ Ende von StartTip
    void WaitLine(StartStep step){  // ↳ Definiert die Aktion WaitLine
        startLine=step.Title;  // ↳ Setzt startLine auf step.Title
        Card(416,687,753,74,Pine,15);  // ↳ Ruft Card auf
        T(step.Title,433,710,719,20,Ochre,true);  // ↳ Ruft T auf
        T(step.Detail,433,740,719,16,Milk,true);  // ↳ Ruft T auf
    }  // ↳ Ende von WaitLine
    // Nach dem ersten Verkauf nennt die Kopfzeile die drei Ziele des Hofaufbaus mit ihrem Stand.
    string GoalLine()=>string.Join("   ·   ",V.GrowthGoals().Select(g=>g.Met?"✓ "+g.Short.ToUpperInvariant():$"{g.Short.ToUpperInvariant()} {g.Have}/{g.Need}"));  // ↳ GoalLine liefert string.Join(" · ",V.GrowthGoals().Select(g…
    void NextLine(StartStep step,string? action=null,Action? run=null,string control="Nächster Schritt"){  // ↳ Definiert die Aktion NextLine
        var h=V.HelpState;  // ↳ Initialisiert h mit V.HelpState
        bool guided=StartGuided;  // ↳ Initialisiert guided mit StartGuided
        string chapter=Chapter;  // ↳ Initialisiert chapter mit Chapter
        bool offer=!guided&&!V.Established&&h.Course!=chapter&&h.Steps.GetValueOrDefault(chapter)<Valley.Courses[chapter].Steps.Length;  // ↳ Initialisiert offer mit !guided&&!V.Established&&h.Course!…
        float width=guided?520:offer?369:469;  // ↳ Initialisiert width mit je nach guided entweder 520 oder offer?369:469
        startLine=step.Title;  // ↳ Setzt startLine auf step.Title
        Card(416,692,753,66,Pine,15);  // ↳ Ruft Card auf
        startHead=V.Established?"HEUTE AM HOF":V.HasSold?GoalLine():"NÄCHSTER SCHRITT";  // ↳ Setzt startHead auf je nach V.Established entweder "HEUTE AM HOF" oder V.HasSold?GoalLin…
        T(startHead,436,711,width,13,Ochre);  // ↳ Ruft T auf
        T(step.Title,436,737,width,19,Milk,false,true);  // ↳ Ruft T auf
        string caption=action??(step.Stage==StartStage.Pickup?"Abholung":step.Tool=="freight"?"Absatz prüfen":step.Item!=""?"Fachmarkt":ToolName(step.Tool));  // ↳ Der Liefervergleich allein startet keine Fahrt.
        Button(guided?968:offer?817:917,703,offer?150:188,44,caption+"   ›",run??(()=>EnterStep(step)),true,size:17,control:control,advice:step.Detail);  // ↳ Ruft Button auf
        if(offer)Button(975,703,130,44,"Weg zeigen",()=>App.UpdateGuidance(()=>V.StudyCourse(chapter)),size:16,control:"Einstieg zeigen",  // ↳ Bietet „Weg zeigen“ als Aktion an, falls offer
            advice:$"Der Lernweg „{Valley.Courses[chapter].Name}“ markiert jeweils die nächste Schaltfläche. Du führst jeden Schritt selbst aus.");  // ↳ Übergibt $"Der Lernweg „{Valley.Courses[chapter]…
        // Der Lernweg pausiert über sein eigenes × im Band. Die freie Zeile lässt sich hier abschalten.
        if(!guided)Button(1113,703,44,44,"×",HideCoach,size:21,control:"Schritt ausblenden",  // ↳ Bietet „×“ als Aktion an, falls !guided
            advice:"Blendet diese Zeile aus. Unter Hilfe › Unterstützung › Einstieg schaltest du sie wieder ein.");  // ↳ Übergibt "Blendet diese Zeile aus. Unter Hilfe ›…
    }  // ↳ Ende von NextLine
    void HideCoach(){  // ↳ Definiert die Aktion HideCoach
        Prefs(V.HelpState with{Prompt=false,Level=HelpLevel.Individuell});  // ↳ Ruft Prefs auf
        App.Tell("Nächster Schritt ausgeblendet · wieder einschalten unter Hilfe › Unterstützung › Einstieg");  // ↳ Ruft App.Tell auf
    }  // ↳ Ende von HideCoach
    // Der direkte Einstieg wählt nur das Werkzeug oder öffnet das Fenster. Im Fachmarkt liegt die Saat dann als Entwurf auf der Liste.
    internal void EnterStep(StartStep step){  // ↳ Definiert die Aktion EnterStep
        if(step.Tool=="inspect"){  // ↳ Die Tageshilfe kann noch den vorigen Hofzustand anzeigen.
            var now=CurrentStep();  // ↳ Kreuzung, Saatreife, Aufträge und Lagerplatz bei der Auswahl erneut prüfen.
            if(now.Tool!="inspect"||now.Site!=step.Site){App.Tell("Die Saatwahl hat sich geändert. Prüfe den aktuellen Hofhinweis.");return;}  // ↳ Kein anderes Beet ungefragt öffnen.
            App.Inspect(step.Site,true);return;  // ↳ Erst die eigene Auswahl im Inspektor kann Saat oder Frischernte beauftragen.
        }  // ↳ Ende der Rückkehr zur Mutterpflanze.
        if(step.Stage==StartStage.Pickup){OpenStore();return;}  // ↳ Führt den Zweig aus, wenn step.Stage==StartStage.Pickup
        // Die Frostnacht führt in die Kette Spätfrost zum Glied Vlies. Dort wählt der Vorschlag die gefährdeten Beete.
        if(step.Tool=="chain"){OpenChain("fleece","frost");return;}  // ↳ Führt den Zweig aus, wenn step.Tool=="chain"
        if(step.Tool=="freight"){  // ↳ Nutzt für Handel und Tageshilfe dieselbe bestätigungspflichtige Vorschau.
            if(V.ColdShipment(step,App.Panel=="shop"&&App.Staff) is not {} ask){App.Tell("Die Charge ist nicht mehr frei. Prüfe den Bestand unter Lieferungen.");return;}  // ↳ Übernimmt keine veraltete Lagerauswahl.
            OpenFreight();draft=ask;CompareToday();return;  // ↳ Öffnet den Vergleich mit Kühlzelle, Charge und tragbarer Teilmenge.
        }  // ↳ Die Auswahl bleibt bis zur ausdrücklichen Bestätigung ungebucht.
        if(step.Item!=""){OpenStore(step.Item,step.Units);return;}  // ↳ Führt den Zweig aus, wenn step.Item!=""
        if(step.Tool=="bank"){OpenFinance();return;}  // ↳ Führt den Zweig aus, wenn step.Tool=="bank"
        if(step.Tool=="tax"){OpenReview(3);OpenTaxes();return;}  // ↳ Das Finanzamt führt zur Seite Steuern der Hofkasse, mit offener Erklärung auf deren Reiter (BP-071.10).
        if(step.Tool is "coop" or "hive"){  // ↳ Stall, Offenstall und Bienenstand öffnen dasselbe Fenster der Tierhaltung (BP-052.01).
            if(V.By(step.Site) is {} coop){App.Focus(coop);App.Open("flock");}  // ↳ Zeigt den Ort und öffnet sein Fenster, am Bienenstand das der Imkerei.
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung step.Tool is "coop" or "hive"
        if(step.Tool=="rest")App.Open("day");  // ↳ Ruft App.Open mit "day" auf, falls step.Tool=="rest"
        else if(step.Tool!="")App.SwitchTool(step.Tool);  // ↳ Sonst gilt die Bedingung step.Tool!=""
        Vector3? target=step.Tool=="hoe"?FreeMeadow() is {} spot?new Vector3(spot.X+1,0,spot.Z+1):null:  // ↳ Initialisiert target mit je nach step.Tool=="hoe" entweder FreeMeadow() is… oder step.Site!…
            step.Site!=0&&step.Tool is "sow" or "water" or "harvest" or "weed"&&V.By(step.Site) is {} bed?WorldView.Locate(bed):null;  // ↳ Verknüpft die Teilausdrücke mit &&
        if(target is not {} at)return;  // ↳ Beendet den Aufruf, falls target is not {} at
        var point=View.OnGround(at);  // ↳ Initialisiert point mit View.OnGround(at)
        if(View.Eye.IsPositionBehind(point)||!InView(View.Eye.UnprojectPosition(point)))View.Focus(at,20);  // ↳ Ruft View.Focus auf, falls View.Eye.IsPositionBehind(point…
    }  // ↳ Ende von EnterStep

    Rect2 ToastArea{  // ↳ Definiert die Eigenschaft ToastArea vom Typ Rect2
        get{float z=HudZoom;return new((ScreenSize.X-1600*z)*.5f+421*z,ScreenSize.Y-900*z+704*z,763*z,54*z);}  // ↳ Ergänzt die Deklaration von ToastArea
    }  // ↳ Ende von ToastArea
    void Bubble(Rect2 target,string text,bool below){  // ↳ Definiert die Aktion Bubble
        const int size=16;  // ↳ Initialisiert size mit 16
        int shown=Math.Min(size+3,(int)Math.Round(size*StylePrefs.Text*.01f));  // ↳ Initialisiert shown mit den kleineren Wert aus (size+3,(int)Math.Round(size*StylePrefs…
        float w=Math.Min(470,Body.GetStringSize(text,fontSize:shown).X+36),h=shown+20;  // ↳ Legt w, h vom Typ float an
        bool up=!below&&target.Position.Y-h-16>108*HudZoom;  // ↳ Über dem Ziel nur mit Platz unter der Kopfzeile und ohne Wunsch nach unten.
        var first=new Rect2(Math.Clamp(target.GetCenter().X-w/2,10,ScreenSize.X-w-10),up?target.Position.Y-h-15:target.End.Y+15,w,h);  // ↳ Die bisherige Lage mittig über oder unter dem Ziel.
        var (place,side,gap)=BubblePlace(target,first,up,!below);  // ↳ Erste freie Lage, sonst die mit der kleinsten verdeckten Fläche.
        // Eine frische Rückmeldung behält ihren Platz. Die Markierung bleibt sichtbar.
        bool fresh=App.NoteTime>0&&App.Note!=""&&(App.Panel==""||InPanel);  // ↳ Die Rückmeldung steht gerade über der Werkzeugleiste.
        if(fresh&&(first.Intersects(ToastArea)||place.Intersects(ToastArea)))return;  // ↳ Wie bisher ohne Sprechblase, solange die Rückmeldung den Platz braucht.
        float x=place.Position.X,y=place.Position.Y;  // ↳ Linke obere Ecke der gewählten Lage.
        if(aim.Kind==AimKind.Control)ControlBubble=place;  // ↳ Erfasst das tatsächlich gezeichnete Feld nach der Prüfung auf frische Rückmeldungen.
        // Die Spitze zeigt von der gewählten Seite auf die Mitte des Ziels und bleibt innerhalb der Blase.
        // Beim knappsten Abstand ist sie kürzer, damit sie das Ziel nicht berührt.
        float cx=Math.Clamp(target.GetCenter().X,x+18,x+w-18),cy=Math.Clamp(target.GetCenter().Y,y+12,y+h-12),tip=Math.Min(10,gap-1);  // ↳ Ansatz und Länge der Spitze.
        (spike[0],spike[1],spike[2])=side switch{  // ↳ Drei Punkte der Spitze je nach Seite.
            BubbleSide.Above=>(new Vector2(cx-10,y+h-2),new Vector2(cx+10,y+h-2),new Vector2(cx,y+h+tip)),  // ↳ Über dem Ziel zeigt die Spitze nach unten.
            BubbleSide.Below=>(new Vector2(cx-10,y+2),new Vector2(cx+10,y+2),new Vector2(cx,y-tip)),  // ↳ Unter dem Ziel zeigt sie nach oben.
            BubbleSide.Left=>(new Vector2(x+w-2,cy-10),new Vector2(x+w-2,cy+10),new Vector2(x+w+tip,cy)),  // ↳ Links vom Ziel zeigt sie nach rechts.
            _=>(new Vector2(x+2,cy-10),new Vector2(x+2,cy+10),new Vector2(x-tip,cy))};  // ↳ Rechts vom Ziel zeigt sie nach links.
        DrawColoredPolygon(spike,Ochre);  // ↳ Zeichnet die Spitze ohne neues Feld je Bild.
        Box(x,y,w,h,Ochre,12,true);  // ↳ Ruft Box auf
        T(text,x+12,y+h/2,w-24,size,Ink,true);  // ↳ Ruft T auf
    }  // ↳ Ende von Bubble
    internal enum BubbleSide { Above, Below, Left, Right }  // ↳ Seite der Sprechblase am Ziel.
    readonly Vector2[] spike=new Vector2[3];  // ↳ Punkte der Spitze, in jedem Bild wiederverwendet.
    // Verdeckte Fläche der zuletzt gewählten Lage. Schaltflächen zählen dreifach, Beschriftungen einfach (BP-136.07).
    internal float BubbleCover{get;private set;}  // ↳ 0, wenn die Sprechblase nichts verdeckt.
    // Sucht eine Lage für die Sprechblase, die keine andere Schaltfläche und keine Beschriftung verdeckt (BP-136.07).
    // Reihenfolge: die bisherige Seite mittig, dann seitlich so weit verschoben, dass die Spitze noch auf die Mitte des Ziels
    // zeigt, dann die Gegenseite, links und rechts neben dem Ziel und zuletzt dieselben Lagen mit knapperen Abständen.
    // Die erste Lage ohne Überdeckung gilt. Gibt es keine, gilt die mit der kleinsten verdeckten Fläche.
    // Ziele in der Welt zeichnen ihre Blase vor der Oberfläche. Dann sind die Listen noch leer und die bisherige Lage gilt.
    static readonly int[] BubbleGaps=[15,11,8];  // ↳ Gewohnter Abstand, knapper und am knappsten mit kurzer Spitze.
    (Rect2 Place,BubbleSide Side,int Gap) BubblePlace(Rect2 target,Rect2 first,bool up,bool flip){  // ↳ Liefert Lage, Seite und Abstand der Sprechblase.
        float w=first.Size.X,h=first.Size.Y,cx=target.GetCenter().X,cy=target.GetCenter().Y;  // ↳ Größe der Blase und Mitte des Ziels.
        float lo=Math.Max(10,cx-w+18),hi=Math.Min(ScreenSize.X-w-10,cx-18);  // ↳ Seitlicher Spielraum, in dem die Spitze das Ziel trifft.
        var best=(first,up?BubbleSide.Above:BubbleSide.Below,15);float least=float.MaxValue;  // ↳ Ohne bessere Lage bleibt es bei der bisherigen.
        foreach(int gap in BubbleGaps)  // ↳ Zuerst der gewohnte Abstand, dann knappere.
            for(int turn=0;turn<4;turn++){  // ↳ Bisherige Seite, Gegenseite, links, rechts.
                var side=turn switch{0=>up?BubbleSide.Above:BubbleSide.Below,1=>up?BubbleSide.Below:BubbleSide.Above,2=>BubbleSide.Left,_=>BubbleSide.Right};  // ↳ Seite dieses Durchgangs.
                if(side==BubbleSide.Above&&!(flip&&target.Position.Y-h-gap-1>108*HudZoom))continue;  // ↳ Über dem Ziel nur unter der Kopfzeile und ohne Wunsch nach unten.
                for(int shift=0;shift<(side is BubbleSide.Above or BubbleSide.Below?3:1);shift++){  // ↳ Mittig, ganz links und ganz rechts.
                    float x=side switch{BubbleSide.Left=>target.Position.X-gap-w,BubbleSide.Right=>target.End.X+gap,_=>shift==0?first.Position.X:shift==1?lo:hi};  // ↳ Waagerechte Lage.
                    float y=side switch{BubbleSide.Above=>target.Position.Y-h-gap,BubbleSide.Below=>target.End.Y+gap,_=>Math.Clamp(cy-h/2,10,ScreenSize.Y-h-10)};  // ↳ Senkrechte Lage.
                    if(shift>0&&lo>hi)break;  // ↳ Ohne Spielraum gibt es keine verschobene Lage.
                    var place=new Rect2(x,y,w,h);  // ↳ Die geprüfte Lage.
                    float cover=Cover(place,target);  // ↳ Verdeckte Fläche dieser Lage.
                    if(cover==0){BubbleCover=0;return (place,side,gap);}  // ↳ Erste freie Lage gilt sofort.
                    if(cover<least){least=cover;best=(place,side,gap);}  // ↳ Sonst merkt sie sich die kleinste Überdeckung.
                }  // ↳ Ende der Verschiebungen
            }  // ↳ Ende der Seiten
        BubbleCover=least==float.MaxValue?0:least;  // ↳ Verdeckte Fläche der gewählten Lage.
        return best;  // ↳ Lage mit der kleinsten Überdeckung.
    }  // ↳ Ende von BubblePlace
    // Fläche, die eine Lage von anderen Schaltflächen und Beschriftungen verdeckt. Das Ziel selbst und seine Beschriftung zählen nicht.
    // Eine Lage außerhalb des Bildes zählt wie eine vollständig verdeckte.
    float Cover(Rect2 place,Rect2 target){  // ↳ Liefert die gewichtete verdeckte Fläche.
        if(!new Rect2(10,10,ScreenSize.X-20,ScreenSize.Y-20).Encloses(place))return 1e9f;  // ↳ Nur ganz sichtbare Lagen kommen in Frage.
        float sum=0;  // ↳ Summe der verdeckten Flächen.
        foreach(var f in faces)if(f.Hit>=0&&!f.Bounds.Intersects(target))sum+=3*f.Bounds.Intersection(place).Area;  // ↳ Andere Schaltflächen zählen dreifach.
        foreach(var r in inked)if(!r.Intersects(target))sum+=r.Intersection(place).Area;  // ↳ Beschriftungen außerhalb des Ziels zählen einfach.
        return sum;  // ↳ 0 heißt: nichts verdeckt.
    }  // ↳ Ende von Cover
    // Schaltflächen sind erst am Ende des Bildes bekannt. Darum liegt ihr Zeiger ganz oben.
    void StartPointer(){  // ↳ Definiert die Aktion StartPointer
        ControlBubble=default;  // ↳ Ein ausgeblendeter Hinweis darf keine alte Fläche zurücklassen.
        aimPulse=(aimPulse+elapsed)%1000;  // ↳ Setzt aimPulse auf (aimPulse+elapsed)%1000
        if(!aimFresh){aim=ResolveAim();aimHidden=false;aimBounds=default;}  // ↳ Führt den Zweig aus, wenn !aimFresh
        aimFresh=false;  // ↳ Setzt aimFresh auf false
        SaleCard();  // ↳ Ruft SaleCard auf
        if(aim.Kind==AimKind.None)return;  // ↳ Beendet den Aufruf, falls aim.Kind==AimKind.None
        bool window=App.Panel!=""&&!InPanel&&App.Panel!="context";  // ↳ Initialisiert window mit App.Panel!=""&&!InPanel&&App.Panel!…
        string caption=aim.Caption;  // ↳ Initialisiert caption mit aim.Caption
        int at=aim.Kind==AimKind.Control?hits.FindLastIndex(h=>h.label==aim.Label):-1;  // ↳ Initialisiert at mit je nach aim.Kind==AimKind.Control entweder hits.FindLastInde… oder -1
        // Ein anderes Fenster verdeckt das Ziel. Dann führt der Zeiger zu dessen Schließen.
        if(at<0&&window&&!aim.Inside){at=hits.FindIndex(h=>h.label=="×");caption="Schließe das Fenster, dann geht es weiter";}  // ↳ Führt den Zweig aus, wenn at<0&&window&&!aim.Inside
        if(at<0){  // ↳ Führt den Zweig aus, wenn at<0
            if(aim.Kind==AimKind.Control||window)aimBounds=default;  // ↳ Setzt aimBounds auf default, falls aim.Kind==AimKind.Control||window
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung at<0
        aimBounds=hits[at].rect;  // ↳ Setzt aimBounds auf hits[at].rect
        // Die Schaltfläche trägt die gemeinsame Aufmerksamkeitsmarke aller Fenster, hier kommt nur die Sprechblase dazu.
        // Das Schließen-Kreuz gibt es in manchen Bildern mehrfach. Darum bekommt dort nur dieses eine den Ring.
        if(hits[at].label==aim.Label)Attend(aim.Label);  // ↳ Ruft Attend mit aim.Label auf, falls hits[at].label==aim.Label
        else Ring(aimBounds.Grow(3),Botanical.Brass,12,2);  // ↳ Führt den Alternativzweig aus
        Bubble(aimBounds,caption,aim.Below&&caption==aim.Caption);  // ↳ Ruft Bubble auf
    }  // ↳ Ende von StartPointer

    void WelcomeCard(){  // ↳ Definiert die Aktion WelcomeCard
        float z=HudZoom;  // ↳ Initialisiert z mit HudZoom
        BeginBlock(new((ScreenSize.X-1600*z)*.5f,0),z);  // ↳ Ruft BeginBlock auf
        Card(410,112,750,160,Pine,19);  // ↳ Ruft Card auf
        Frame(new(410,112,750,160),new Color(Ochre,.5f),19,2);  // ↳ Ruft Frame auf
        Icon("radish",462,172,64);  // ↳ Ruft Icon auf
        T("WILLKOMMEN",510,137,400,13,Ochre);  // ↳ Zeichnet den Text „WILLKOMMEN“
        T("Dein Hof wartet, "+S.Name,510,166,626,25,Milk,false,true);  // ↳ Ruft T auf
        T("Erstes Ziel: ein Beet anlegen, Radieschen säen, ernten und im Dorf verkaufen.",510,197,632,16,Sub);  // ↳ Ruft T auf
        Button(430,220,240,42,"Weg zeigen",()=>App.UpdateGuidance(()=>V.StudyCourse("start")),true,size:17,control:"Einstieg zeigen",  // ↳ Bietet „Weg zeigen“ als Aktion an
            advice:"Markiert jeweils die nächste Schaltfläche bis zum ersten Verkauf. Du führst jeden Schritt selbst aus und kannst jederzeit über × pausieren.");  // ↳ Übergibt "Markiert jeweils die nächste Schaltfläche…
        Button(680,220,196,42,"Frei spielen",()=>App.UpdateGuidance(()=>{V.StudyCourse("start");V.StudyCourse("");}),size:17,control:"Einstieg frei",  // ↳ Bietet „Frei spielen“ als Aktion an
            advice:"Ohne Markierungen beginnen. Über der Werkzeugleiste steht weiter der nächste Schritt.");  // ↳ Übergibt "Ohne Markierungen beginnen. Über der…
        Button(886,220,254,42,"Alle Lernwege",()=>Explain("basics",1),size:17,control:"Lernwege",  // ↳ Bietet „Alle Lernwege“ als Aktion an
            advice:"Freiwillige Lernwege zu Einkauf, Wasser, Bauen, Verkauf und mehr.");  // ↳ Übergibt "Freiwillige Lernwege zu Einkauf, Wasser,…
        EndBlock();  // ↳ Ruft EndBlock auf
    }  // ↳ Ende von WelcomeCard

    void SaleCard(){  // ↳ Definiert die Aktion SaleCard
        if(!ReferenceEquals(saleWorld,V)){saleWorld=V;soldBefore=V.HasSold;settledBefore=V.Established;firstSale=0;settled=false;}  // ↳ Führt den Zweig aus, wenn !ReferenceEquals(saleWorld,V)
        if(!soldBefore&&V.HasSold){soldBefore=true;firstSale=F.Stats.GetValueOrDefault("revenue");saleAge=0;}  // ↳ Führt den Zweig aus, wenn !soldBefore&&V.HasSold
        // Wer mit dem ersten Verkauf schon alle Ziele erreicht, sieht nur die zweite Karte.
        if(!settledBefore&&V.Established){settledBefore=true;settled=true;firstSale=0;saleAge=0;}  // ↳ Führt den Zweig aus, wenn !settledBefore&&V.Established
        if(!Celebrating)return;  // ↳ Beendet den Aufruf, falls !Celebrating
        float z=HudZoom;  // ↳ Initialisiert z mit HudZoom
        BeginBlock(new((ScreenSize.X-1600*z)*.5f,0),z);  // ↳ Ruft BeginBlock auf
        if(!Hot(new(410,112,750,settled?218:160)))saleAge+=elapsed;  // ↳ Ergänzt saleAge um elapsed, falls !Hot(new(410,112,750,settled?218:160))
        if(saleAge>=45){firstSale=0;settled=false;EndBlock();return;}  // ↳ Führt den Zweig aus, wenn saleAge>=45
        Card(410,112,750,settled?218:160,Pine,19);  // ↳ Ruft Card auf
        Frame(new(410,112,750,settled?218:160),Ochre,19,2);  // ↳ Ruft Frame auf
        if(settled){  // ↳ Führt den Zweig aus, wenn settled
            Sign("star",462,172,56,Ochre);  // ↳ Ruft Sign auf
            T("HOFAUFBAU GESCHAFFT",510,137,400,13,Ochre);  // ↳ Zeichnet den Text „HOFAUFBAU GESCHAFFT“
            T("Dein Hof läuft",510,166,560,25,Milk,false,true);  // ↳ Zeichnet den Text „Dein Hof läuft“
            T((V.GrowthGoals().All(g=>g.Met)?"Drei Beete, ein Einkauf und vier verkaufte Stück.":"Du verkaufst regelmäßig.")+" Ab hier wählst du deine Ziele selbst.",510,197,632,16,Sub);  // ↳ Ruft T auf
            Button(430,217,199,44,GoalTitle("trial"),()=>PickGoal("trial"),size:16,control:"Aufbau Sorte");  // ↳ Öffnet den Sortenvergleich oder die fehlende Vorbereitung.
            Button(637,217,247,44,GoalTitle("dispatch"),()=>PickGoal("dispatch"),size:16,control:"Aufbau Dorf");  // ↳ Prüft die aktuellen Möglichkeiten für eine Dorftour.
            Button(892,217,248,44,GoalTitle("balance"),()=>PickGoal("balance"),size:16,control:"Aufbau Wasser");  // ↳ Öffnet die Wasserbilanz ohne eine Messung zu starten.
            Button(430,273,169,42,"Hofchronik",()=>{settled=false;OpenChronicle();},true,size:16,control:"Aufbau Chronik",  // ↳ Bietet „Hofchronik“ als Aktion an
                advice:"Auszeichnungen, Ansehen im Dorf und das laufende Hofjahr.");  // ↳ Übergibt "Auszeichnungen, Ansehen im Dorf und das…
            Button(607,273,206,42,"Möglichkeiten",()=>{settled=false;OpenJourney();},size:16,control:"Aufbau Möglichkeiten",  // ↳ Bietet „Möglichkeiten ansehen“ als Aktion an
                advice:"Zeigt, was dein Hof als Nächstes kann und was dafür noch fehlt.");  // ↳ Übergibt "Zeigt, was dein Hof als Nächstes kann und…
            Button(821,273,144,42,"Lernwege",()=>{settled=false;Explain("basics",1);},size:16,control:"Aufbau Lernwege",  // ↳ Bietet „Lernwege“ als Aktion an
                advice:"Weitere freiwillige Lernwege, zum Beispiel Einkauf mit Wagen, Wasser, Bauen oder Hühner.");  // ↳ Übergibt "Weitere freiwillige Lernwege, zum…
            Button(973,273,167,42,"Frei spielen",PauseGoal,size:16,control:"Aufbau schließen",advice:"Vorhaben pausieren und Karte schließen. Die Aufgaben für heute bleiben sichtbar.");  // ↳ Pausiert auch ein schon vor dem Aufbau angeheftetes Vorhaben.
            EndBlock();return;  // ↳ Ruft EndBlock auf
        }  // ↳ Ende von Bedingung settled
        Sign("cash",462,172,56,Ochre);  // ↳ Ruft Sign auf
        T("GESCHAFFT",510,137,400,13,Ochre);  // ↳ Zeichnet den Text „GESCHAFFT“
        T("Dein erster Verkauf",510,166,560,25,Milk,false,true);  // ↳ Zeichnet den Text „Dein erster Verkauf“
        T($"{Euro.Show(firstSale)} eingenommen. Nächstes Ziel: drei Beete, Saatgut nachkaufen, vier Stück verkaufen.",510,197,632,16,Sub);  // ↳ Nennt den Erlös des Verkaufs. Der Kassenstand oben enthält auch das Startgeld.
        Button(430,220,196,42,"Weg zeigen",()=>{firstSale=0;App.GoHome();App.UpdateGuidance(()=>V.StudyCourse("grow"));},true,size:16,control:"Erfolg Weg",  // ↳ Bietet „Weg zeigen“ als Aktion an
            advice:"Der Lernweg „Dein Hof wächst“ markiert jeweils die nächste Schaltfläche. Du führst jeden Schritt selbst aus und kannst jederzeit über × pausieren.");  // ↳ Übergibt "Der Lernweg „Dein Hof wächst“ markiert…
        Button(636,220,214,42,"Mehr Beete anlegen",()=>{firstSale=0;App.GoHome();App.SwitchTool("hoe");},size:16,control:"Erfolg Beete",  // ↳ Bietet „Mehr Beete anlegen“ als Aktion an
            advice:"Öffnet das Beetwerkzeug am Haus. Über der Werkzeugleiste steht weiter der nächste Schritt.");  // ↳ Übergibt "Öffnet das Beetwerkzeug am Haus. Über der…
        Button(860,220,222,42,"Möglichkeiten ansehen",()=>{firstSale=0;OpenJourney();},size:16,control:"Erfolg Möglichkeiten",  // ↳ Bietet „Möglichkeiten ansehen“ als Aktion an
            advice:"Zeigt, was dein Hof als Nächstes kann und was dafür noch fehlt.");  // ↳ Übergibt "Zeigt, was dein Hof als Nächstes kann und…
        Button(1092,220,48,42,"×",()=>firstSale=0,size:21,control:"Erfolg schließen",advice:"Karte schließen. Über der Werkzeugleiste steht weiter der nächste Schritt.");  // ↳ Bietet „×“ als Aktion an
        EndBlock();  // ↳ Ruft EndBlock auf
    }  // ↳ Ende von SaleCard
}  // ↳ Ende von Hud
