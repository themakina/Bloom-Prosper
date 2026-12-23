using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    static readonly string[] urgencyNames=["VOR DEM NÄCHSTEN SCHRITT","HEUTE","BEI GELEGENHEIT","ZUM ENTDECKEN"];  // ↳ Initialisiert urgencyNames mit ["VOR DEM NÄCHSTEN SCHRITT","HEUTE","BEI…
    Recommendation[]? counsel;  // ↳ Legt counsel vom Typ Recommendation[]? an
    int advicePage;  // ↳ Legt advicePage vom Typ int an
    bool customize;  // ↳ Legt customize vom Typ bool an
    string decision="",outcome="",remedy="",pinText="",pinKey="";  // ↳ Legt decision, outcome, remedy, pinText, pinKey vom Typ string an
    internal string GuideOutcome=>outcome;  // ↳ Die Spielprobe liest die Folgen der offenen Hilfe unter „Kosten und Folgen“.
    float? lessonDistance,lessonYaw;  // ↳ Legt lessonDistance, lessonYaw vom Typ float? an
    // Absatz in höchstens max Zeilen, die letzte erlaubte endet bei mehr Text mit „…“. Bei großer Schrift behält er die Zeilenzahl der
    // Grundgröße, nach der sich viele Fenster richten. Mit grow hält der Aufrufer max Zeilen frei, dann darf er bis eine Zeile vor max wachsen.
    void Paragraph(string text,float x,float y,float width,Color color,int max,int size=17,int step=23,bool grow=false){  // ↳ Zeichnet einen Absatz.
        var (lines,shown)=Flow(text,width,size,most:grow?max:0);  // ↳ Gemeinsamer Umbruch, Einheiten bleiben bei ihrer Zahl, ein Grad für alle Zeilen (BP-105.06).
        for(int i=0;i<lines.Count;i++){  // ↳ Zeichnet Zeile für Zeile.
            if(i==max-1&&lines.Count>max){T(lines[i]+" …",x,y,width,shown,color,exact:true);return;}  // ↳ Mehr Zeilen als Platz: die letzte erlaubte Zeile endet mit Auslassung.
            T(lines[i],x,y,width,shown,color,exact:true);y+=step;  // ↳ Zeile im Grad des Absatzes zeichnen und zur nächsten rücken.
        }  // ↳ Ende der Zeilen
    }  // ↳ Ende von Paragraph
    string ObjectState(Site b){  // ↳ Definiert ObjectState mit Rückgabetyp string
        if(F.Find(b.Id) is {Crop.Length:>0} t){  // ↳ Führt den Zweig aus, wenn F.Find(b.Id) is {Crop.Length:>0} t
            var p=Planting.For(t);  // ↳ Initialisiert p mit Planting.For(t)
            return $"{Valley.Content.Goods[t.Crop].Name} · {(t.Ready?"erntereif":$"{t.Age} von {t.Definition.Days} Tagen")}. Feuchte {V.Game.Moisture(t)} % · Ziel ab {p.Water} % · bis zum Ziel {Measures.Show(S.Water.Required(t,null,0),Unit.Litre)}. "+  // ↳ Liefert $"{Valley.Content.Goods[t.Crop].Name} · {…
                (t.Weed?"Unkraut senkt die Güte. ":"")+$"Prognose {V.Game.HarvestUnits(t)} Stück, Güte {Valley.Content.Quality[V.Game.Grade(t)]}.";  // ↳ Vervollständigt den Rückgabewert von ObjectState
        }  // ↳ Ende von Bedingung F.Find(b.Id) is {Crop.Length:>0}…
        if(b.Kind=="pump"&&V.CurrentStation() is {} a)return $"{(a.Auto?"Automatik":"Handbetrieb")} · Eingestellt {a.Radius} m · Vorrat {S.Water.Reserve} l · Filterwechsel {Euro.Show(Valley.ServiceFee)}.";  // ↳ Liefert $"{(a.Auto?"Automatik":"Handbetrieb")} ·…, falls b.Kind=="pump"&&V.CurrentStation() is {}…
        if(b is {Kind:Smokery.Kind,Owner:0})return SmokeState();  // ↳ Fang im Haus, Späne und Frist an der Räucherkammer (BP-047.13).
        if(b.Kind=="shed")return $"{b.Modules*40} Lagerplätze. Am Hof {(V.Capacity-V.Stock==1?"ist insgesamt 1 Platz":$"sind insgesamt {V.Capacity-V.Stock} Plätze")} frei. Prüfe Restzeit und Strombedarf.";  // ↳ Nennt die Lagerplätze des Schuppens und die freien Plätze am Hof, „1 Platz“ in Einzahl (BP-105.06).
        return b.Spec.Benefit;  // ↳ Liefert b.Spec.Benefit
    }  // ↳ Ende von ObjectState
    decimal? Investment(){  // ↳ Definiert Investment mit Rückgabetyp decimal?
        if(App.Panel=="land"&&S.Land.Find(p=>p.Key==App.PlotKey) is {Owner:-1} parcel&&V.Adjacent(parcel))return V.LandPrice(parcel);  // ↳ Nur das ausgewählte angrenzende Grundstück bewerten.
        if(App.Panel=="terrain"&&App.EarthQuote is {} earth)return earth.Price;  // ↳ Bei Erdarbeiten zählt der ausgewiesene Zukauf.
        if(App.Panel==Main.HouseTool&&App.HouseChanged)return App.HouseQuote.Cost;  // ↳ Im Hausbau zählt der Voranschlag des offenen Entwurfs (BP-021.25).
        if(stain is {} wall)return V.QuoteStain(V.Home.Id,wall.Side,wall.Tone,wall.Rgb,wall.Part).Price;  // ↳ Den Preis der konkreten Hausseite übernehmen.
        if(chairPaint is {} finish)return finish.Price;  // ↳ Nur die tatsächlich gewählten Bauteile vergleichen.
        if(App.Panel=="build"&&!App.LaneTool&&App.GardenMove==null)return V.BuildCost(App.Proposed(App.Anchor??App.Hover??new(0,0)),App.Moving);  // ↳ Für das vorhandene Möbel ist keine Investition zu planen.
        if(App.Panel=="shop"&&shopping&&checkout is {Cost:>0})return checkout.Cost;  // ↳ Liefert checkout.Cost, falls App.Panel=="shop"&&shopping&&checkout is…
        if(App.Panel=="hall"&&V.Cart!=null)return V.TillQuote().Cost;  // ↳ Liefert V.TillQuote().Cost, falls App.Panel=="hall"&&V.Cart!=null
        if(App.Panel=="help"&&waterBook&&waterPage is 0 or 5)return FilterQuote().Price;  // ↳ Auch die Hilfe zeigt den bestätigungsfähigen Endbetrag mit Netzstrom.
        return null;  // ↳ Liefert null
    }  // ↳ Ende von Investment
    // Tragkraft mit freien Lagerplätzen und Transportprognose im Hofrat. Ein freier Platz und eine einzelne Ladung stehen in
    // der Einzahl (BP-105.06), die Proben lesen dieselben Sätze.
    internal static string CarryNote(int load,int free)=>$"Tragkraft {load} Stück · {Many(free,"Lagerplatz","Lagerplätze")} frei.";  // ↳ Etwa „Tragkraft 12 Stück · 1 Lagerplatz frei.“
    internal static string HaulNote(HaulEstimate q)=>$"Transportprognose · {Many(q.Loads.Length,"Ladung","Ladungen")}, {q.Metres:F0} m, etwa {q.Minutes:F1} Spielminuten. "+  // ↳ Wege und Zeit der Abholung.
        $"Je Weg höchstens {q.Capacity} Stück, {q.Kg} kg und {q.Litres} l. Verfügbar nach Entladung.";  // ↳ Tragkraft je Weg.
    string CurrentCosts(string key){  // ↳ Definiert CurrentCosts mit Rückgabetyp string
        if(key=="stuhl"&&GuideTerrace!=null&&App.TerracePart==ChairFinish.Parasol&&chairPaint==null)return "Aufspannen und Zuklappen sind kostenlos. „Gestalten“ zeigt vor dem Farbauftrag einen eigenen Preis.";  // ↳ Falten verbraucht weder Farbe noch Geld.
        if(key=="stuhl"&&App.GardenMove?.Number>=ChairFinish.Table)return "Kostenlos versetzen. Die Bepflanzung oder die Vase bleibt beim Stück.";  // ↳ Die Zuordnung bleibt auch beim Laden erhalten.
        if(key=="stuhl"&&App.GardenMove?.Number==ChairFinish.Parasol)return "Du versetzt deinen Schirm kostenlos. Erst Platzieren bestätigt den Standort.";  // ↳ Die Standortwahl enthält keinen Kauf und keinen Farbauftrag.
        if(key=="stuhl"&&App.GardenMove!=null)return "Du stellst deinen eigenen Stuhl kostenlos um. Erst Platzieren ändert seinen Standort.";  // ↳ Für die Vorschau wird kein zweites Möbel bestellt.
        if(key=="stuhl"&&ChairDraft!=null)return "Stellen und Zurücksetzen sind kostenlos. Erst Übernehmen verändert diesen Stuhl.";  // ↳ Der Anstrich ist ein eigener Auftrag.
        if(key=="stuhl")return chairPaint is {} c?$"{c.Target} · {c.Part} · {c.Ml} ml · {Euro.Show(c.Price)} für Arbeit und Material. Die Vorschau ist kostenlos.":  // ↳ Nennt den Einzelpreis am gewählten Teil der Terrasse.
            "Pro m² kostet die Arbeit 0,85 €. Ein Liter Lasur kostet 4 €, Lack 8 €. Der Dienst rechnet 125 ml je m² in Schritten von 10 ml ab.";  // ↳ Erklärt die kleine Materialmenge.
        if(key=="lasur")return stain is {} wall?$"Hausseite {wall.Side} · {wall.Part} · {Euro.Show(V.QuoteStain(V.Home.Id,wall.Side,wall.Tone,wall.Rgb,wall.Part).Price)} für Material und Arbeit. Die Vorschau ist kostenlos.":  // ↳ Zeigt den tatsächlichen Betrag der gegenwärtigen Auswahl.
            "Je Quadratmeter 0,85 € für die Arbeit. Ein Liter Lasur kostet 4,00 € und reicht für 8 m². Die Menge wird auf Zehntelliter aufgerundet.";  // ↳ Erklärt den Ansatz auch außerhalb der Vorschau.
        if(key==ContextTopic()&&Investment() is {} cost)return V.Spending(cost);  // ↳ Liefert V.Spending(cost), falls key==ContextTopic()&&Investment() is {}…
        if(Valley.Plannable(key))return $"Direktbau ab {Euro.Show(Spec.All[key].Price)}. "+Spec.All[key].Benefit;  // ↳ Baumenü, Bienenstand und Offenstall nennen Preis und Nutzen aus derselben Freigabe.
        return key switch{  // ↳ Liefert den passenden Fall für key
            "bank" or "history"=>FinanceContext(),  // ↳ Für "bank" or "history" gilt FinanceContext()
            "garden" or "harvest" or "weed" or "water" or "feed" or "sow"=>  // ↳ Für "garden" or "harvest" or… gilt $"Grundzeit je Arbeitsgang {Valley…
                $"Grundzeit je Arbeitsgang {Valley.Duration(key=="garden"?"hoe":key)*Valley.ClockRate:0.##} Spielminuten ohne Wege und Werkzeugbonus. "+  // ↳ Verknüpft die Teilausdrücke mit +
                (key=="sow"?SeedContext():key=="feed"?$"Kompost am Hof · {F.Items.GetValueOrDefault("compost")}.":CarryNote(V.LoadLimit,V.Capacity-V.Stock)),  // ↳ Saat, Kompost oder Tragkraft mit freien Lagerplätzen.
            "probe" or "soil" or "balance" or "mixture"=>TermContext("mixture"),  // ↳ Für "probe" or "soil" or… gilt TermContext("mixture")
            "plans" or "routes" or "slips" or "buyers" or "dispatch"=>TermContext("basket"),  // ↳ Für "plans" or "routes" or… gilt TermContext("basket")
            "zones" or "work"=>$"{Many(F.Tiles.Count,"Beet","Beete")}, {Many(S.Zones.Count,"Zone","Zonen")} und {Many(V.Player.Jobs.Count,"eigener Auftrag","eigene Aufträge")}. Die Planung ist kostenlos.",  // ↳ Zählt Beete, Zonen und eigene Aufträge mit passender Einzahl (BP-105.06).
            "paths" when App.LaneTool&&App.RoadHint!=""=>App.RoadHint,  // ↳ Ergänzt Paragraph um "paths" when…
            "paths"=>"Kies kostet 1 € je m², Pflaster 3 €. Ein Zaun kostet 2 € je Segment. Vorhandene Stücke bleiben erhalten.",  // ↳ Ergänzt Paragraph um "paths"=>"Kies kostet 1 € je m²…
            "construction" or "lighting"=>$"Kiesweg je m² {Euro.Show(Spec.All["path"].Price)}, Leuchte {Euro.Show(Spec.All["lamp"].Price)}. Vor dem Bau Zugang und Endpreis prüfen.",  // ↳ Ergänzt Paragraph um "construction" or…
            "inventory" or "night" or "rest"=>TermContext("stock"),  // ↳ Für "inventory" or "night" or… gilt TermContext("stock")
            "supplies" or "checkout"=>TermContext("shopping_walk"),  // ↳ Für "supplies" or "checkout" gilt TermContext("shopping_walk")
            "camera"=>$"Zoom · {Bound("in")} / {Bound("out")}    Drehen · {Bound("ccw")} / {Bound("cw")}    Übersicht · {Bound("overview")}.",  // ↳ Belegte Tasten mit den Zeichen der Tastenübersicht, etwa Bild↑ statt Pageup (BP-105.07).
            "chain"=>ChainCosts(),  // ↳ Für "chain" gilt ChainCosts()
            _=>TermContext(key)  // ↳ Für _ gilt TermContext(key)
        };  // ↳ Ende von CurrentCosts
    }  // ↳ Ende von CurrentCosts
    string ChainCosts(){  // ↳ Definiert ChainCosts mit Rückgabetyp string
        var offer=V.WaterOffer(1);  // ↳ Initialisiert offer mit V.WaterOffer(1)
        return "Lesen und Regelwahl kosten nichts und pausieren die Uhr. "+(offer.Room>0?  // ↳ Liefert "Lesen und Regelwahl kosten nichts und…
            $"Eine Wasserlieferung kostet heute {Euro.Show(offer.Rate)} je Liter, höchstens {offer.Room} l.":  // ↳ Vervollständigt den Rückgabewert von ChainCosts
            "Eine Wasserlieferung ist erst möglich, wenn der Brunnen nach trockenen Tagen weniger liefert.")+  // ↳ Vervollständigt den Rückgabewert von ChainCosts
            (V.DrainOffer(1).Room>0?$" Eine Drainage kostet einmalig {Euro.Show(WetLedger.Fee)} je Beet.":"");  // ↳ Vervollständigt den Rückgabewert von ChainCosts
    }  // ↳ Ende von ChainCosts
    string Projection(string key){  // ↳ Definiert Projection mit Rückgabetyp string
        if(key=="stuhl"&&(App.TerracePart>=ChairFinish.Table||App.GardenMove?.Number>=ChairFinish.Table))return "Zum Versetzen Frei stellen wählen. Mit Zurückstellen kommt das Stück zur Terrasse zurück.";  // ↳ Auswahl und tatsächlicher Stellplatz bleiben verbunden.
        if(key=="stuhl"&&App.GardenMove?.Number==ChairFinish.Parasol)return "Das Quadrat zeigt den Sockel, der Kreis das Dach. Lass Platz zu hohen Bauten und anderen Schirmen. „Zum Tisch“ bringt den Schirm zurück.";  // ↳ Keine Sitz- oder Zugangsangaben auf dem Schirmentwurf.
        if(key=="stuhl"&&App.GardenMove!=null)return "Zugang und Stellfläche müssen frei sein. Der Stuhl behält seine Farbe und sein Kennzeichen. „Zum Tisch“ bringt ihn zurück.";  // ↳ Die Rückkehr erfolgt auf der Einzelkarte.
        if(key=="stuhl"&&ChairDraft!=null)return "Dieser Stuhl bleibt am Tisch. Lass Platz für den Einstieg. Während einer Pause bleibt nur der freie Stuhl beweglich.";  // ↳ Der zweite Stuhl kann bereits im Garten stehen.
        if(key=="stuhl"&&chairPaint?.Number==ChairFinish.Parasol)return "Stoff und Kontrast wählen die Farben. Unter Muster speicherst du eine Hofvorlage. Nur geänderte Bahnen kosten Geld. Der Mast ist separat.";  // ↳ Erklärt den kostenlosen Entwurf und die getrennte Mastlasur.
        if(key=="stuhl"&&GuideTerrace!=null&&App.TerracePart==ChairFinish.Parasol)return "Erreicht das offene Kippmoment den Modellwert, empfiehlt das Spiel einen geschlossenen Schirm. Der Platz zum Aufspannen bleibt reserviert.";  // ↳ Auch beim freien Standort ist die Warnung keine automatische Handlung.
        if(key=="stuhl")return "Die Lehne bleibt im Original. Beide Plätze behalten beim Drehen und Versetzen der Terrasse ihre Farben. Beim Abbau gibt es keine Erstattung.";  // ↳ Erklärt die Bindung an den Tisch.
        if(key=="lasur")return "Die Lasur ändert sofort nur die gewählte Wand einschließlich ihres Giebels. Fenster, Rahmen, Nachbarhäuser und Vorräte bleiben unverändert.";  // ↳ Erklärt die Reichweite vor der unwiderruflichen Zahlung.
        if(key==ContextTopic()&&App.Panel is "info" or "context"&&App.Target is {} obj)return ObjectState(obj);  // ↳ Liefert ObjectState(obj), falls key==ContextTopic()&&App.Panel is "info"…
        if(key is "stock" or "cool" or "sale" or "night" or "rest" or "history" or "bank" or "inventory" or "dispatch"){  // ↳ Führt den Zweig aus, wenn key is "stock" or "cool" or "sale" or…
            var n=V.ForecastNight();  // ↳ Initialisiert n mit V.ForecastNight()
            return $"Prognose für heute Nacht · {n.Saved} Stück durch Kühlung gerettet, {n.Loss} gefährdet. Strom {Euro.Show(n.Cost)}. {V.NightRest(n.Cost)}";  // ↳ Rest nach Strom, offenen Löhnen, Vertragsstrafe, Police, Steuern und nächster Rate aus dem Kern (BP-131.01).
        }  // ↳ Ende von Bedingung key is "stock" or "cool" or…
        if(key is "shopping_walk" or "supplies" or "checkout" or "pickup" or "receipt"){  // ↳ Führt den Zweig aus, wenn key is "shopping_walk" or "supplies" or…
            var q=App.Panel=="shop"&&shopping?haul:V.EstimateHaul(V.PendingPurchase==null?V.TillQuote():null,false);  // ↳ Initialisiert q mit je nach App.Panel=="shop"&&shoppi… entweder haul oder V.EstimateHaul(V…
            if(q!=null&&q.Loads.Length>0)return HaulNote(q);  // ↳ Transportprognose, sobald eine Ladung geplant ist.
            return TermContext("pickup");  // ↳ Liefert TermContext("pickup")
        }  // ↳ Ende von Bedingung key is "shopping_walk" or…
        if(key is "water" or "soil" or "probe" or "balance" or "mixture"){  // ↳ Führt den Zweig aus, wenn key is "water" or "soil" or "probe" or…
            bool mixing=App.Panel=="help"&&waterBook&&waterPage is 0 or 5;  // ↳ Mischung und Stromwahl beruhen auf derselben Vorschau.
            var r=mixing?formula:new WaterRecipe(1,0,true);  // ↳ Außerhalb des Entwurfs ein Beispiel ohne Anschluss zeigen.
            return $"Mischbeispiel · {r.Input} l aus dem Brunnen, {r.Barrel} l Regenwasser, {r.Brine} l Abwasser, {Euro.Show(mixing?FilterQuote().Price:r.Price)}. In der Kanne {S.Water.Can} von {S.Water.LitresPerCan} l.";  // ↳ Liefert $"Mischbeispiel · {r.Input} l aus dem…
        }  // ↳ Ende von Bedingung key is "water" or "soil" or…
        if(key is "sow" or "seed_plan" or "book"&&Valley.Content.Crop(App.Crop))return HarvestOutlook(App.Crop);  // ↳ Liefert HarvestOutlook(App.Crop), falls key is "sow" or "seed_plan" or…
        if(key is "garden" or "trial" or "harvest" or "feed" or "weed"){  // ↳ Führt den Zweig aus, wenn key is "garden" or "trial" or "harvest"…
            var found=F.Tiles.FirstOrDefault(t=>t.Crop!=""&&(key!="harvest"||t.Ready));  // ↳ Initialisiert found mit den ersten Treffer oder den Standardwert aus F.Tiles
            if(found!=null&&V.By(found.Id) is {} bed)return $"Beispiel Nr. {found.Id} · "+ObjectState(bed);  // ↳ Liefert $"Beispiel Nr. {found.Id} · "+ObjectState…, falls found!=null&&V.By(found.Id) is {} bed
            return SeedContext();  // ↳ Liefert SeedContext()
        }  // ↳ Ende von Bedingung key is "garden" or "trial" or…
        if(key=="chain")return V.Chain(V.LeadingChain).Summary;  // ↳ Liefert V.Chain(V.LeadingChain).Summary, falls key=="chain"
        return Explanation.All[key].Risk;  // ↳ Liefert Explanation.All[key].Risk
    }  // ↳ Ende von Projection
    static string NextFor(string text,string key){  // ↳ Definiert NextFor mit Rückgabetyp string
        string s=DiscoverySearch.Normalize(text);  // ↳ Initialisiert s mit DiscoverySearch.Normalize(text)
        if(s.Contains("lagerplatz")||s.Contains("platz im lager"))return "inventory";  // ↳ Liefert "inventory", falls s.Contains("lagerplatz")||s.Contains…
        if(s.Contains("hofkasse")||s.Contains("geld")||s.Contains("guthaben")||s.Contains("kasse fehlt"))return "bank";  // ↳ Liefert "bank", falls s.Contains("hofkasse")||s.Contains…
        if(s.Contains("schicht")||s.Contains("mira"))return "staff";  // ↳ Liefert "staff", falls s.Contains("schicht")||s.Contains("mira"…
        if(s.Contains("abhol")||s.Contains("bezahlt"))return "pickup";  // ↳ Liefert "pickup", falls s.Contains("abhol")||s.Contains…
        if(s.Contains("saat"))return key=="seed_plan"?"supplies":"seed_plan";  // ↳ Liefert je nach key=="seed_plan" entweder "supplies" oder "seed_plan", falls s.Contains("saat")
        if(s.Contains("liefer")||s.Contains("ladung"))return "routes";  // ↳ Liefert "routes", falls s.Contains("liefer")||s.Contains…
        if(s.Contains("wasser"))return "water";  // ↳ Liefert "water", falls s.Contains("wasser")
        if(s.Contains("material")||s.Contains("kompost")||s.Contains("kauf"))return "supplies";  // ↳ Liefert "supplies", falls s.Contains("material")||s.Contains…
        if(s.Contains("arbeit")||s.Contains("auftrag"))return "work";  // ↳ Liefert "work", falls s.Contains("arbeit")||s.Contains…
        return Explanation.All[key].First;  // ↳ Liefert Explanation.All[key].First
    }  // ↳ Ende von NextFor
    decimal? offerPrice;  // ↳ Bei Aufruf der Karte den dort gezeigten Preis festhalten.
    decimal ownExpense;  // ↳ Ein eigener Betrag gehört nur zur geöffneten Hilfe.
    void ExpenseEntry(){  // ↳ Auch einen fremden Preiszettel oder mehrere geplante Anschaffungen als Summe prüfen.
        T("Eigene Ausgabe prüfen",184,245,1000,27,Ink,false,true);  // ↳ Die freie Vergleichsrechnung von der Auswahl trennen.
        Paragraph("Trage den heutigen Gesamtpreis ein. Die Rechnung prüft sieben Abende mit den bestehenden Verpflichtungen am Hof. Bereits bezahlte Ware und eingeplante Löhne sind berücksichtigt.",184,309,846,Ink,4,19,26);  // ↳ Doppelzählungen beim Eintragen vermeiden.
        T("Einmaliger Betrag",184,444,550,19,Green);  // ↳ Nur mit einer heute fälligen Ausgabe rechnen.
        bool ok=MeasureField("help.expense",184,469,639,ownExpense,0,20_000_000m,Unit.Euro,n=>ownExpense=n,"Heute zu zahlender Betrag in Euro.");  // ↳ Auf den Cent genau mit den üblichen Spielreglern arbeiten.
        string? reason=!ok?"Betrag mit höchstens zwei Nachkommastellen eingeben.":ownExpense<=0?"Trage einen Preis über null ein.":null;  // ↳ Ungültige Eingaben übergehen nie den letzten gültigen Wert.
        T(reason??"Der Vergleich bucht nichts und ändert deinen Entwurf nicht.",184,561,1160,18,ok?Ink:Rust);  // ↳ Keine Kaufbestätigung versprechen.
        Button(184,682,394,48,"Zurück zu Kosten und Folgen",()=>{DismissEdit();guideTab=6;},size:17,control:"Eigene Ausgabe schließen");  // ↳ Zum bisherigen Artikel zurückgehen.
        Button(600,682,430,48,"Sieben Tage prüfen",()=>{if(InvalidAmount("help.expense")||ownExpense<=0)return;DismissEdit();ShowExpense(ownExpense,"Eigene Ausgabe");},blocked:reason,primary:true,size:17,control:"Eigene Woche prüfen");  // ↳ Rechnen erst nach der bewussten Wahl.
    }  // ↳ Ende der Eigenrechnung.
    int costReturn;  // ↳ Der Rückweg behält die Auswahl im Bauvergleich oder auf der Entscheidungskarte.
    string costName="";  // ↳ Der Vergleich gehört zum angezeigten Auftrag.
    decimal costAmount;  // ↳ Den besprochenen Preis nur im offenen Wegweiser halten.
    MoneyForecast? beforePurchase;  // ↳ Aktueller Plan ohne diese Ausgabe.
    internal MoneyForecast? AfterPurchase{get;private set;}  // ↳ Vorschau abzüglich des Einmalpreises, ohne Auftrag oder Reservierung.
    internal string ExpenseWhy{get;private set;}="";  // ↳ Satz unter „Kasse und Verpflichtungen“ im zuletzt gezeichneten Vergleich, für die Sanierungsprobe.
    void ShowExpense(decimal price,string subject){  // ↳ Nur beim bewussten Aufruf rechnen.
        costReturn=guideTab;costName=subject;costAmount=price;  // ↳ Die Herkunft für die Rückkehr merken.
        beforePurchase=V.Forecast();AfterPurchase=V.AfterExpense(price);  // ↳ Beide Wochen kommen aus derselben Hofbuchrechnung.
        guideTab=8;  // ↳ Der Hof bleibt während des Lesens angehalten.
    }  // ↳ Ende der beiden Vergleichsrechnungen.
    void ExpenseWindow(){  // ↳ Die Wirkung einer Ausgabe ohne zusätzliche Umsätze zeigen.
        if(beforePurchase is not {} before)return;  // ↳ Nie einen alten Vergleich nach einem Hofwechsel zeigen.
        var after=AfterPurchase;  // ↳ Bei fehlender Deckung sind die späteren Beträge unbekannt.
        T(costName,184,224,720,26,Ink,false,true);  // ↳ Die Auswahl auch auf der Folgeseite benennen.
        T($"Einmalig heute   ·   {Euro.Show(costAmount)}",184,268,720,20,Green);  // ↳ Den Betrag von den laufenden Kosten trennen.
        T("Abend",184,328,156,17,Fade);T("Ohne Kauf",361,328,236,17,Fade);T("Nach Kauf",621,328,236,17,Green);  // ↳ Die zwei Kassenstände stehen direkt nebeneinander.
        for(int i=0;i<before.Days.Count;i++){  // ↳ Alle sieben Abende ausgehend vom aktuellen Hoftag darstellen.
            int y=370+i*48;var day=before.Days[i];  // ↳ Je Zeile denselben Tag vergleichen.
            if(i%2==0)Box(176,y-21,704,42,Milk,7);  // ↳ Das Querlesen zwischen den Beträgen erleichtern.
            T($"Tag {day.Day}",184,y,156,18,Ink);  // ↳ Den Zeitpunkt möglicher Engpässe sichtbar machen.
            T(Euro.Show(day.Low),361,y,236,18,day.Low<0?Rust:Ink);  // ↳ Schon vor dem Kauf fehlende Mittel zeigen.
            T(after==null?"–":Euro.Show(after.Days[i].Low),621,y,236,18,after?.Days[i].Low<0?Rust:Green);  // ↳ Ohne Deckung keinen fiktiven Verlauf zeichnen.
        }  // ↳ Ende der Abendübersicht.
        Box(901,205,515,494,Pine,18);  // ↳ Grund und nächste Handlung separat lesbar halten.
        string why=after==null?(costAmount>F.Money?$"Heute fehlen {Euro.Show(costAmount-F.Money)}.":"Der Tagesrahmen reicht heute nicht.")  // ↳ Eine sofortige Sperre hat Vorrang.
            :after.Closing>0?$"Ohne weitere Einnahmen endet der Hof am Abend von Tag {after.Closing}, weil eine ganze Woche keine Sanierungsrate fließt.":  // ↳ Das Ende vor jedem Engpass (BP-072.06). Bis zum 23.12. nannte der Vergleich nur die Kasse.
            after.Short is {} at?$"Am Abend von Tag {at.Day} fehlen {Euro.Show(-at.Low)} ohne weitere Einnahmen.":$"Am Abend von Tag {after.Last} bleiben {Euro.Show(after.Low)} ohne weitere Einnahmen.";  // ↳ Den ersten Engpass benennen.
        ExpenseWhy=why;T("KASSE UND VERPFLICHTUNGEN",927,245,460,16,Mint);  // ↳ Merkt den Satz für die Spielprobe und erklärt die Verpflichtungen bei unverändertem Betrieb.
        Paragraph(why,927,289,457,Milk,3,18,24);  // ↳ Ursache und Betrag nennen.
        if(after!=null){  // ↳ Nur für durchführbare Zahlungen konkrete Kosten nennen.
            Paragraph($"Sieben Tage · Löhne {Euro.Show(after.Wages)}, Kredit {Euro.Show(after.Instalments+after.Interest)}, Kühlstrom {Euro.Show(after.Cooling)}, Versicherung {Euro.Show(after.Cover)}{(after.Taxes>0?$", Steuern {Euro.Show(after.Taxes)}":"")}. Heutiges Strafrisiko {Euro.Show(after.MissedPickup)}.",927,387,457,Milk,5,16,21);  // ↳ Die Einzelposten sind in den Kassenständen bereits enthalten, Steuern nur bei einer Zahlung an das Finanzamt (BP-071.10).
            if(after.CoolingShortDay>0)Paragraph($"Kühlung gefährdet an Tag {after.CoolingShortDay}. Prüfe die Kühltechnik.",927,510,457,Ochre,2,17,22);  // ↳ Geringere Stromkosten durch Ausfall ausdrücklich einordnen.
        }  // ↳ Ende der Kostenteile.
        string next=costReturn==7&&!nextBuildStep?"Prüfe im Bauvergleich zunächst nur den nächsten Schritt.":"Prüfe im Hofbuch die Prognose oder verschiebe den Kauf.";  // ↳ Beim Eigenbau ist eine kleinere Bestellung direkt erreichbar.
        Paragraph(next,927,598,457,Mint,3,17,23);  // ↳ Einen praktischen Rückweg anbieten.
        T("Schätzung mit heutigen Einstellungen. Neue Betriebskosten und Umsätze bleiben offen.",184,709,1210,16,Fade);  // ↳ Kein Versprechen für die Zukunft.
        Button(184,752,452,46,costReturn==7?"Zurück zum Bauvergleich":costReturn==9?"Betrag ändern":costReturn==10?"Zurück zur Technik":"Zurück zu Kosten und Folgen",()=>guideTab=costReturn,true,size:17,control:"Zurück zur Ausgabe");  // ↳ Die Vorschau verlässt den Auftrag unverändert.
        if(costReturn==6)Button(901,752,515,46,"Eigener Betrag",()=>{ownExpense=Math.Min(costAmount,20_000_000m);guideTab=9;},size:17,control:"Eigener Betrag");  // ↳ Alternativen prüfen, ohne den Angebotspreis zu verändern.
        if(costReturn==7&&!nextBuildStep&&reviewSite is {} site)Button(901,752,515,46,"Nur nächsten Schritt prüfen",()=>ShowBuildReview(site,true),size:17,control:"Kleineren Zukauf prüfen");  // ↳ Abhilfe ohne Kauf, mit neuer Stückliste.
    }  // ↳ Ende der Siebentageansicht.
    bool firstDrain;  // ↳ Die Drainagereihenfolge nur beim Öffnen ermitteln.
    int objectSite;  // ↳ Ein Ortswechsel darf den Vorschlag nicht auf ein anderes Objekt übertragen.
    WorldAction? objectWater;  // ↳ Weg und Arbeit einmal beim Öffnen aus dem Handgriff des Beets übernehmen.
    void ShowObjectAdvice(Site b){  // ↳ Die Auskunft ist nur lesend.
        objectSite=b.Id;guideTab=10;  // ↳ Die Objektansicht gilt nur im angehaltenen Wegweiser.
        firstDrain=F.Find(b.Id) is {} t&&V.Waterlogged(t)&&!V.Drained(b.Id)&&V.DrainOffer(1).Sites.FirstOrDefault()==b.Id;  // ↳ Das tatsächliche erste Beet im Angebot vormerken.
        objectWater=b.Kind=="shed"?null:V.ActionsAt(b.Id).FirstOrDefault(a=>a.Key=="water");  // ↳ Dieselbe Personal- und Vorratsprüfung wie am Beet verwenden.
    }  // ↳ Ende der Auftragsvorschau.
    void ObjectAdvice(){  // ↳ Den nächsten Schritt auf das ausgewählte Objekt begrenzen.
        Button(184,750,380,45,"Zurück zu Kosten und Folgen",()=>guideTab=6,size:17,control:"Objekthinweis schließen");  // ↳ Kein Klick in der Hilfe bucht einen Auftrag.
        if(App.Target is not {Owner:0} b||b.Id!=objectSite){T("Wähle das Objekt erneut.",184,237,840,20,Rust);return;}  // ↳ Ein fehlendes Ziel nie stillschweigend ersetzen.
        if(b.Kind=="shed"){ShedAdvice(b);return;}  // ↳ Am eigenen Schuppen den Ausbaustand vergleichen.
        if(F.Find(b.Id) is not {Crop.Length:>0} t)return;  // ↳ Ein abgeerntetes Beet erhält keinen Pflegeaufruf.
        int moisture=V.Game.Moisture(t),need=Planting.For(t).Water;var signs=V.Signs(t);  // ↳ Die tatsächliche Feuchte und die kulturspezifische Schwelle trennen.
        string finding=signs.Soggy?"Staunässe":signs.Dry?"Wasserbedarf":moisture>=WetLedger.Soggy?"Sehr feucht":"Bedarf gedeckt";  // ↳ Nur die Kernregel erkennt echte Staunässe.
        T($"{Valley.Content.Goods[t.Crop].Name}   ·   Beet {b.Id}",184,234,1130,27,Ink,false,true);  // ↳ Bei Mischkultur den betroffenen Teil nennen.
        T($"{finding}   ·   Boden {moisture} %   ·   Ziel ab {need} %",184,295,1140,21,Green);  // ↳ Hängende Blätter allein erklären die Ursache nicht.
        string why=signs.Soggy?$"{V.BedSoil(t)} staut bei dieser Nässe Wasser. Gieße heute nicht nach."  // ↳ Bei überlastetem Boden das Angebot prüfen.
            :signs.Dry?$"Zur Zielmenge fehlen {Measures.Show(S.Water.Required(t,null,0),Unit.Litre)}. Prüfe vor dem Gießen die freie Kanne und den Weg zum Beet."  // ↳ Den wirklichen Bedarf ohne Zusage beziffern.
            :moisture>=WetLedger.Soggy?"Aktuell liegt keine Staunässe vor. Warte mit dem Gießen und beobachte den Standort.":"Prüfe den Standort und die Feuchte vor dem nächsten Gießen.";  // ↳ Hohe Feuchte allein ist keine Staunässe.
        Paragraph(why,184,359,1080,Ink,3,20,27);  // ↳ Grund und passende Gegenmaßnahme verbinden.
        void Go(Action action){if(App.Target?.Id!=b.Id||objectSite!=b.Id)return;CloseGuide();action();}  // ↳ Die richtige Zielansicht ohne Auftrag öffnen.
        if(signs.Soggy){  // ↳ Das Angebot reiht alle betroffenen Beete nach Risiko.
            Paragraph(V.Drained(b.Id)?"Hier liegt schon eine Drainage. Verfolge die Nässe am Standort.":(firstDrain?"Dieses Beet steht in der Drainageliste an erster Stelle.":"Prüfe zuerst die Reihenfolge der Beete im Angebot.")+$" Je Beet {Euro.Show(WetLedger.Fee)}. Die Verlegung erfolgt bei Bestätigung sofort.",184,484,1080,Green,3,19,26);  // ↳ Bereits verlegte Entwässerung nie nochmals empfehlen.
            if(!V.Drained(b.Id))Button(594,638,381,48,"Drainageliste prüfen",()=>Go(()=>OpenChain(chain:"wet")),true,size:17,control:"Zum Drainageangebot");  // ↳ Vor einer Zahlung noch Umfang und Orte prüfen.
        }else if(signs.Dry&&objectWater is {} a){  // ↳ Nur bei echtem Wasserbedarf die Auftragsfolge erläutern.
            Paragraph(HandTip(a),184,484,1080,a.Ready?Green:Rust,4,19,26);  // ↳ Einschließlich Weg und möglichem Füllen aus dem Handgriff.
            if(!a.Ready&&V.StaffBlock("water",b.Id)!=null)Button(594,638,381,48,"Zuteilung prüfen",()=>Go(()=>OpenStaff(1,V.StaffHolder("water",b.Id)?.Key??"")),true,size:17,control:"Zur Wasserzuteilung");  // ↳ Bei belegter Kanne zum Personal gehen.
            else if(!a.Ready&&S.Water.Can==0&&S.Water.Well==0)Button(594,638,381,48,"Wasserlieferung prüfen",()=>Go(()=>OpenChain(chain:"drought")),true,size:17,control:"Zur Wasserlieferung");  // ↳ Bei leerem Brunnen zu den Voraussetzungen der Lieferung gehen.
            else Button(594,638,381,48,a.Ready?"Zum Gießen am Beet":"Arbeitsplan prüfen",()=>Go(()=>{if(a.Ready)App.Inspect(b.Id,true);else App.Open("jobs");}),true,size:17,control:"Zur Beetarbeit");  // ↳ Erst am Beet selbst beginnt der bestätigte Auftrag.
        }  // ↳ Ende der Maßnahmen bei abweichender Feuchte.
        Button(184,638,380,48,"Standort prüfen",()=>Go(()=>OpenNature(b)),size:17,control:"Zum Beetstandort");  // ↳ Den Messpunkt am selben Beet öffnen.
    }  // ↳ Ende der Feuchteauskunft.
    void ShedAdvice(Site b){  // ↳ Vor dem Umbau alle Preise des gewählten Schuppens gegenüberstellen.
        var cold=V.Cold(b.Id);var spec=Valley.Cooler;var service=V.ServiceQuote(b.Id);  // ↳ Die Angebotswerte der Kühltechnik verwenden.
        T($"Schuppen {b.Id}   ·   {cold?.Racks??0} von {b.Modules} Feldern belegt",184,234,1180,26,Ink,false,true);  // ↳ Nur der gewählte Schuppen zählt.
        T("Soforteinbau und Service enthalten Arbeit und Material. Kein eigener Transport oder Zeitauftrag.",184,280,1190,18,Fade);  // ↳ Den Unterschied zu selbst montierten Gebäuden erklären.
        void Item(int y,string title,decimal price,string text,string? block,string control){  // ↳ Teil, Preis, Nutzen und Sperre beieinander zeigen.
            T(title,184,y,297,19,Ink,false,true);  // ↳ Sichtbare Bezeichnung des Bauteils.
            Paragraph(block??text,490,y,569,block==null?Green:Fade,3,16,21);  // ↳ Die Voraussetzung hat Vorrang vor dem Nutzen.
            Button(1096,y-16,320,43,block!=null?"Derzeit gesperrt":Euro.Show(price)+"   ·   prüfen",()=>ShowExpense(price,title),blocked:block,size:16,control:control,advice:text);  // ↳ Vor der Entscheidung sieben Abende ohne Kauf vergleichen.
        }  // ↳ Ende der Preiszeile.
        Item(350,"Kühlzelle",spec.Price,$"Ein Feld für {spec.Slots} weitere Kühlplätze.",cold?.Racks>=b.Modules?"Alle Felder belegt. Prüfe eine Erweiterung des Schuppens.":null,"Kühlzellenpreis prüfen");  // ↳ Ein Modul benötigt ein freies Feld.
        Item(438,"Solardach",spec.Solar,"Eigenstrom zuerst für die Kühlung.",cold==null?"Baue zuerst eine Kühlzelle ein.":cold.Solar?"Bereits installiert.":null,"Dachpreis prüfen");  // ↳ Den bisherigen Ausbau beachten.
        Item(526,"Speicher",spec.Battery,$"{spec.Capacity:0.##} kWh für Überschüsse am Solardach.",cold?.Solar!=true?"Montiere zuerst das Solardach.":cold.Battery!=null?"Bereits eingebaut.":null,"Speicherpreis prüfen");  // ↳ Pro Solardach nur ein Speicher.
        Item(614,service.Action,service.Cost,$"Verschleiß {service.Wear} %. Danach beginnt die Zelle wieder bei 0 %.",service.Ok?null:service.Reason,"Servicepreis prüfen");  // ↳ Den Preis für Wartung und Reparatur aktuell unterscheiden.
        void OpenRoom(int page){if(App.Target?.Id!=b.Id||objectSite!=b.Id)return;CloseGuide();OpenFreight(1,b.Id);SelectCold(page);}  // ↳ Den Schuppen durch den Wechsel der Ansicht behalten.
        Button(600,750,380,45,"Ausbau und Wartung",()=>OpenRoom(2),true,size:17,control:"Zum Schuppenausbau");  // ↳ Im Technikfenster den Einbau oder Service erneut prüfen.
        Button(1000,750,416,45,"Solarstrom und Speicher",()=>OpenRoom(1),blocked:cold==null?"Baue zuerst eine Kühlzelle ein.":null,size:17,control:"Zum Solardach");  // ↳ Den Stromvergleich im richtigen Reiter zeigen.
    }  // ↳ Ende der Schuppenauskunft.
    void DecisionCard(Opportunity e){  // ↳ Definiert die Aktion DecisionCard
        string note=guideTrail.Count==0?guideNote:"";  // ↳ Initialisiert note mit je nach guideTrail.Count==0 entweder guideNote oder ""
        var info=Explanation.All[e.Key];  // ↳ Initialisiert info mit Explanation.All[e.Key]
        var b=e.Key==ContextTopic()&&App.Panel is "context" or "info"?App.Target:null;  // ↳ Initialisiert b mit je nach e.Key==ContextTopic(… entweder App.Target oder null
        T(b==null?e.Title:b.Spec.Name+"  ·  "+b.Id+"   /   "+V.Owner(b.Owner),184,229,725,29,Ink,false,true);  // ↳ Ruft T auf
        void Row(int y,string label,string value){  // ↳ Definiert die lokale Funktion Row
            T(label,185,y,680,15,Green);  // ↳ Ruft T auf
            Paragraph(value,185,y+33,680,Ink,4);  // ↳ Ruft Paragraph auf
        }  // ↳ Ende von Row
        Row(287,"VORAUSSETZUNG UND BEDIENUNG",e.Reason.TrimEnd('.')+". "+info.Steps);  // ↳ Ruft Row auf
        Row(427,"KOSTEN, ZEIT UND MITTEL",decision);  // ↳ Ruft Row auf
        Row(566,"WIRKUNG UND AUSSICHT",outcome);  // ↳ Ruft Row auf
        Box(901,205,515,506,Pine,18);  // ↳ Ruft Box auf
        T(e.Planned?"GEPLANT":note!=""?"DEINE AUSWAHL":e.Ready?"MÖGLICHER NÄCHSTER SCHRITT":"VORAUSSETZUNG FEHLT",927,240,462,15,Mint);  // ↳ Ruft T auf
        Paragraph(note!=""?note:e.Block!=""?e.Block:e.Detail,927,276,457,Milk,5);  // ↳ Ruft Paragraph auf
        T("BEACHTE",927,415,453,15,Ochre);  // ↳ Zeichnet den Text „BEACHTE“
        Paragraph(info.Risk,927,450,457,Milk,5);  // ↳ Ruft Paragraph auf
        bool seedShop=e.Key is "sow" or "seed_plan"&&Valley.RangeGoods.ContainsKey(App.Crop)&&V.FreeSeed(App.Crop)==0&&F.Tiles.Any(t=>t.Crop=="");  // ↳ Initialisiert seedShop mit e.Key is "sow" or "seed_plan"&&Valley…
        Button(927,589,461,44,seedShop?"Passende Saat im Fachmarkt   ›":e.Link+"  ›",()=>{  // ↳ Bietet „Entscheidung öffnen“ als Aktion an
            if(seedShop)ShowProduct(Valley.RangeGoods[App.Crop]);else GoToTopic(e.Key);  // ↳ Ruft ShowProduct auf, falls seedShop
        },true,true,true,17,"Entscheidung öffnen");  // ↳ Ende von anonyme Funktion
        Button(927,647,461,43,"Auch möglich  ·  "+articles[remedy].Title,()=>Explain(remedy),false,true,true,16,"Voraussetzung erklären");  // ↳ Bietet „Voraussetzung erklären“ als Aktion an
        Button(184,745,220,48,"‹  Anleitung",()=>guideTab=0);  // ↳ Bietet „‹ Anleitung“ als Aktion an
        Button(416,745,222,48,"Begriffe dazu",()=>{glossQuery=termKey="";termPage=0;guideTab=2;});  // ↳ Bietet „Begriffe dazu“ als Aktion an
        if(offerPrice is decimal price&&price>0)Button(650,745,220,48,"Sieben Tage prüfen",()=>ShowExpense(price,e.Title),size:16,control:"Ausgabe prüfen");  // ↳ Die Rechnung gilt nur für die konkrete Auswahl unter der Hilfe.
        else Button(650,745,220,48,"Eigener Betrag",()=>guideTab=9,size:17,control:"Eigener Betrag");  // ↳ Bietet „Zum Hofrat“ als Aktion an
        if(b is {Owner:0}&&(b.Kind=="shed"||F.Find(b.Id) is {Crop.Length:>0}))  // ↳ Fachhinweise nur für ein konkretes eigenes Ziel anbieten.
            Button(184,687,680,40,b.Kind=="shed"?"Ausbau und Wartung vergleichen":"Wasserbedarf prüfen",()=>ShowObjectAdvice(b),size:17,control:"Am Objekt prüfen");  // ↳ Den Objektbezug für den nächsten Schritt behalten.
        Button(901,745,515,48,articles[remedy].Link+"  ›",()=>GoToTopic(remedy),size:17,control:"Alternative öffnen");  // ↳ Bietet „Alternative öffnen“ als Aktion an
    }  // ↳ Ende von DecisionCard
    void AdviceBoard(GuidanceOptions h){  // ↳ Definiert die Aktion AdviceBoard
        T("Hofrat",184,229,319,29,Ink,false,true);  // ↳ Zeichnet den Text „Hofrat“
        Button(1052,206,363,44,customize?"‹   Empfehlungen":"Hinweise anpassen",()=>customize=!customize,size:17);  // ↳ Ruft Button auf
        var library=h.Shelf;  // ↳ Initialisiert library mit h.Shelf
        void Save(ReadingList list){  // ↳ Definiert die lokale Funktion Save
            Prefs(h with{Level=HelpLevel.Individuell,Library=list});  // ↳ Ruft Prefs auf
            counsel=null;advicePage=0;  // ↳ Setzt counsel auf null
        }  // ↳ Ende von Save
        if(customize){  // ↳ Führt den Zweig aus, wenn customize
            T("Wähle die Bereiche für deinen Hofrat. „Zurücksetzen“ zeigt auch verstandene Hinweise wieder.",184,277,1214,17,Fade);  // ↳ Ruft T auf
            int i=0;  // ↳ Initialisiert i mit 0
            foreach(var group in Enum.GetValues<AdviceGroup>()){  // ↳ Verarbeitet jedes group aus Enum.GetValues<AdviceGroup>()
                int y=323+i++*60;  // ↳ Initialisiert y mit 323+i++*60
                bool off=library.Silent.Contains(group);  // ↳ Initialisiert off mit library.Silent.Contains(group)
                SwitchButton(184,y,430,45,group+(off?"   ·   Aus":"   ·   An"),()=>{  // ↳ Ruft SwitchButton auf
                    var list=library.Copy();if(!list.Silent.Remove(group))list.Silent.Add(group);Save(list);  // ↳ Initialisiert list mit library.Copy()
                },!off,control:"Hinweise "+group);  // ↳ Ende von anonyme Funktion
                T(group switch{  // ↳ Ruft T auf
                    AdviceGroup.Geld=>"Raten und Liquidität nach einer Ausgabe",AdviceGroup.Wasser=>"Salzgehalt und Kosten der Aufbereitung",  // ↳ Für AdviceGroup.Geld gilt "Raten und Liquidität nach einer Ausgabe"
                    AdviceGroup.Vorrat=>"Freie Plätze, Verderb und Kühlung",AdviceGroup.Transport=>"Tragkraft, Ladungen und Abholung",  // ↳ Für AdviceGroup.Vorrat gilt "Freie Plätze, Verderb und Kühlung"
                    AdviceGroup.Pflege=>"Pflanzengesundheit, Gießbedarf und Stall",_=>"Bislang ungeöffnete Funktionen am Hof"  // ↳ Für AdviceGroup.Pflege gilt "Pflanzengesundheit, Gießbedarf und Stall"
                },655,y+22,739,17,Ink);  // ↳ Ende von Schleife über Enum.GetValues<AdviceGroup>(…
            }  // ↳ Ende von Schleife über Enum.GetValues<AdviceGroup>(…
            Button(184,732,518,48,"Hofrat zurücksetzen",()=>Save(library with{Silent=[],Understood=[]}));  // ↳ Bietet „Hofrat zurücksetzen“ als Aktion an
            Button(715,732,700,48,"Alle Hilfestufen und Kurzinfos",()=>guideTab=3);  // ↳ Bietet „Alle Hilfestufen und Kurzinfos“ als Aktion an
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung customize
        counsel??=V.Counsel(Investment()).ToArray();  // ↳ Setzt counsel nur dann auf V.Counsel(Investment())…, wenn der Wert fehlt
        T(h.Advice?"Nach Dringlichkeit geordnet. Du entscheidest selbst.":"Automatische Hinweise aus. Hier kannst du jederzeit nachlesen.",184,272,1220,17,Fade);  // ↳ Ruft T auf
        if(counsel.Length==0){  // ↳ Führt den Zweig aus, wenn counsel.Length==0
            T("Keine offenen Hinweise in den gewählten Bereichen.",185,398,1176,22,Ink);  // ↳ Zeichnet den Text „Keine offenen Hinweise in den gewählten Bereichen.“
            Button(184,479,440,48,"Wissen durchsuchen",()=>guideTab=4,true);return;  // ↳ Bietet „Wissen durchsuchen“ als Aktion an
        }  // ↳ Ende von Bedingung counsel.Length==0
        var a=counsel[advicePage];  // ↳ Initialisiert a mit counsel[advicePage]
        Box(184,313,720,399,Pine,16);  // ↳ Ruft Box auf
        T(urgencyNames[a.Urgency]+"     /     "+a.Group,210,351,662,16,Ochre);  // ↳ Ruft T auf
        T(a.Title,210,400,666,26,Milk,false,true);  // ↳ Ruft T auf
        Paragraph(a.Cause,210,453,661,Milk,4,18,23);  // ↳ Ruft Paragraph auf
        T("MÖGLICHE FOLGE",210,555,663,15,Mint);  // ↳ Zeichnet den Text „MÖGLICHE FOLGE“
        Paragraph(a.Effect,210,596,661,Milk,4,18,23);  // ↳ Ruft Paragraph auf
        T("DAS KANNST DU TUN",946,341,454,16,Green);  // ↳ Zeichnet den Text „DAS KANNST DU TUN“
        Paragraph(a.Action,946,383,462,Ink,5,18,23);  // ↳ Ruft Paragraph auf
        Button(945,507,470,44,articles[a.Topic].Link+"   ›",()=>{  // ↳ Bietet „Rat ausführen“ als Aktion an
            if(a is {Topic:"nature",Site:>0}&&V.By(a.Site) is {} plant){  // ↳ Führt den Zweig aus, wenn a is {Topic:"nature",Site:>0}&&V.By(a…
                CloseGuide();OpenNature(plant);climateTab=1;  // ↳ Ruft CloseGuide auf
            }else GoToTopic(a.Topic);  // ↳ Ende von Bedingung a is {Topic:"nature",Site:>0}&&V…
        },true,control:"Rat ausführen");  // ↳ Ende von anonyme Funktion
        Button(945,561,470,44,"Erklären   ·   "+articles[a.Topic].Title,()=>Explain(a.Topic),size:16,control:"Rat erklären");  // ↳ Bietet „Rat erklären“ als Aktion an
        Button(945,615,470,44,"Alternative   ·   "+articles[a.Alternative].Title,()=>Explain(a.Alternative),size:16);  // ↳ Ruft Button auf
        if(a.Site>0)Button(945,669,470,44,"Zum Ort   ·   "+a.Site,()=>{CloseGuide();App.Inspect(a.Site,true);});  // ↳ Ruft Button auf, falls a.Site>0
        PageButton(184,744,218,49,"‹   Zurück",()=>advicePage--,enabled:advicePage>0,advice:advicePage==0?"Das ist der erste Hinweis.":"Vorheriger Hinweis.");  // ↳ Ruft PageButton auf
        T($"{advicePage+1} / {counsel.Length}",411,766,259,18,Ink,true);  // ↳ Ruft T auf
        PageButton(684,744,220,49,"Weiter   ›",()=>advicePage++,enabled:advicePage+1<counsel.Length,advice:advicePage+1==counsel.Length?"Keine weiteren Hinweise.":"Nächster Hinweis.");  // ↳ Ruft PageButton auf
        Button(945,744,470,49,"Verstanden   ·   Thema ausblenden",()=>{  // ↳ Bietet „Verstanden  ·  Thema ausblenden“ als Aktion an
            var list=library.Copy();list.Understood.Add(a.Topic);Save(list);  // ↳ Initialisiert list mit library.Copy()
        },size:17,control:"Hinweis verstanden");  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von AdviceBoard
}  // ↳ Ende von Hud
