using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Schaltet das Gerät nur für die abgeschlossene Bedienprobe aus.
{
    internal (string Town,string Size,string Origin,string Person) TownBoard;  // ↳ Misst die tatsächlich beschriftete Seite statt die Ortsauskunft erneut anzufordern.
    internal bool TownBoardFits()=>display.GetStringSize(TownBoard.Town,fontSize:13).X<=300&&  // ↳ Prüft mit der Spielschrift die Untergrenze vor einer Kürzung mit Auslassungspunkten.
        Body.GetStringSize(TownBoard.Size,fontSize:13).X<=Span-20&&Body.GetStringSize(TownBoard.Origin,fontSize:13).X<=Span-20&&  // ↳ Beide Wachstumszeilen haben einen eigenen Innenrand.
        Body.GetStringSize(TownBoard.Person,fontSize:13).X<=Span;  // ↳ Auch ein langer zulässiger Vorname muss mit seiner Listenposition Platz haben.
    internal void DisableNameProbe(){  // ↳ Verändert weder Windows-Profil noch lokale Konfigurationsdateien.
        if(!App.Testing)throw new InvalidOperationException();  // ↳ Kein Zugriff im laufenden Spiel.
        device=new();  // ↳ Die Freigabe des Hofs bleibt für die Gegenprobe bestehen.
    }
}

public partial class WorldView  // ↳ Die Namensprobe liest das tatsächliche Schild am aufgebauten Markt.
{
    internal string MarketNameSign(int id)=>view[id].model.GetChildren().OfType<Label3D>().Single(label=>label.Text.StartsWith("FACHMARKT",StringComparison.Ordinal)).Text;  // ↳ Das Schild muss genau einmal am aktuellen Modell hängen.
}

internal partial class CentreView  // ↳ Die Probe liest die tatsächlichen Radachsen und Warenmodelle aus der Szene.
{  // ↳ Diese Abfragen laufen nur im Fachmarkttest.
    internal Texture2D? PrintedSeed(string key){  // ↳ Liest das tatsächlich verwendete Saatbild am Verkaufsmodell.
        var mesh=models[key];  // ↳ Regal, Wagen und Warenausgabe besitzen denselben Modellschlüssel.
        var print=mesh.SurfaceGetMaterial(mesh.GetSurfaceCount()-1) as ShaderMaterial;  // ↳ Die Druckfläche kommt nach der Packungsgeometrie.
        return print?.GetShaderParameter("motif").As<Texture2D>();  // ↳ Eine fehlende Druckfläche ist kein Nachweis für ein Motiv.
    }  // ↳ Es wird keine Ersatzzeichnung durch die Prüfung erzeugt.
    internal string? DeliverySign=>replenishment.IsVisibleInTree()?replenishment.Text:null;  // ↳ Ein ausgeblendeter alter Text gilt nicht als gültiger Hinweis.
    internal Basis[] RollingAxles()=>wheels.Where(w=>w.IsVisibleInTree()).Select(w=>w.Basis).ToArray();  // ↳ Nur sichtbare Rollen zählen, der Handkorb hat keine.
    internal int LoadedModels(string key)=>trolley.GetChildren().OfType<MultiMeshInstance3D>()  // ↳ Die im Kern gespeicherte Gesamtzahl allein erkennt eine abgeschnittene Ladung nicht.
        .Where(n=>n.IsVisibleInTree()&&n.Multimesh.Mesh==models[key]).Sum(n=>n.Multimesh.InstanceCount);  // ↳ Prüft jede Artikelart unabhängig vom Platz in der Reihenfolge.
}  // ↳ Die Abfrage lässt die Anordnung der Packungen unverändert.

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    void PressObject(Cell cell,float height){  // ↳ Definiert die Aktion PressObject
        World.ShelfView(cell);World.Camera(V,0,true);World.Display(V,0,true);  // ↳ Ruft World.ShelfView mit cell auf
        Vector2 cursor=World.Eye.UnprojectPosition(WorldView.Grid(cell) with{Y=height});  // ↳ Initialisiert cursor mit World.Eye.UnprojectPosition(WorldView.Grid…
        Must(!Ui.Covered(cursor)&&ToCell(cursor)==cell,"3D-Ziel "+cell+" statt "+ToCell(cursor)+" bei "+cursor+" "+Ui.Blocker(cursor));  // ↳ Prüft !Ui.Covered(cursor)&&ToCell…
        QaInput=true;  // ↳ Setzt QaInput auf true
        foreach(bool down in new[]{true,false})  // ↳ Verarbeitet jedes down aus new[]{true,false}
            _Input(new InputEventMouseButton{Position=cursor,ButtonIndex=MouseButton.Left,Pressed=down});  // ↳ Ruft _Input auf
        QaInput=false;  // ↳ Setzt QaInput auf false
    }  // ↳ Ende von PressObject
    IEnumerable<int> DisplayGoodsChecks(){  // ↳ Vergleicht die tatsächlichen Geometrien und öffnet die Produktansichten über den Katalog.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Beginnt ohne Einkauf oder Lieferung.
        if(Ui.HasAction("Einstieg frei")){Hit("Einstieg frei");yield return 0;yield return 0;}  // ↳ Räumt den Willkommenshinweis wie beim freien Einkauf vom Preisschild.
        var shapes=new List<Vector3[]>();  // ↳ Ein bloßer Farbwechsel genügt nicht für verschiedene Werkzeugformen.
        foreach(var item in Valley.RangeGoods.Values.Where(p=>p.Kind is SupplyKind.Werkzeuge or SupplyKind.Garten or SupplyKind.Tierbedarf or SupplyKind.Küche)){  // ↳ Bezieht alle Handwerkzeuge, Gläser und Säcke ein.
            var mesh=Architecture.DisplayProduct(V.Hall.Bay(item.Key));var points=mesh.GetFaces();  // ↳ Das echte Warenmodell teilen sich Vorschau, Regal und Wagen.
            Must(points.Length>0&&shapes.All(p=>!p.SequenceEqual(points))&&World.Centre.Facing(item.Key)>0,"Eigene sichtbare Warenform für "+item.Name);  // ↳ Ein wiederholtes Ersatzmodell würde hier auffallen.
            shapes.Add(points);  // ↳ Die Vergleichsdaten bleiben auf den Test beschränkt.
        }  // ↳ Ende des Modellvergleichs.
        Must(shapes.Count>=20&&World.Centre.Supported,"20 verschiedene Handelsformen mit Bodenkontakt");  // ↳ Fünfzehn Werkzeuge, zwei Säcke und drei leere Gefäße.
        var bay=V.Hall.Bay("werk.gabel");  // ↳ Wählt das vorhandene schmale Werkzeugregal.
        World.ShelfView(bay.Shelf);World.Distance=3.4f;World.Pitch=.33f;World.Camera(V,0,true);World.Display(V,0,true);  // ↳ Nahansicht über den regulären Regalblick der Kamera.
        yield return 0;yield return 0;Shot("werkzeugregal");  // ↳ Das Regalbild dient nur der ausdrücklich gewählten internen Diagnose.
        Must(World.Centre.ShelfLabel("Grabegabel")==$"Grabegabel\n{Euro.Show(V.ShelfPrice(bay.Product,1))}  ·  1 Stk.","Werkzeugpreis und Stückzahl am Regal");  // ↳ Prüft das tatsächliche dreidimensionale Schild mit dem aktuellen Kassenpreis.
        Open("shop");yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Nutzt die normale Suche der Artikelliste.
        foreach(string key in new[]{"werk.gabel","werk.brause","wheat","pack.saft"}){  // ↳ Repräsentative Formen aus den drei Warengruppen.
            var search=Ui.Widget<LineEdit>("retail.search");  // ↳ Nach jeder Rückkehr die wieder angezeigte Eingabe verwenden.
            search.Text=Valley.RangeGoods[key].Name;search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);yield return 0;  // ↳ Die Eingabe muss das Produkt zurückliefern.
            Hit("Artikel "+key);yield return 0;Hit("Produkt ansehen");yield return 0;  // ↳ Betrachtung ohne Übernahme in die Einkaufsliste.
            Must(Ui.HasPreview&&Ui.Examining&&Frozen,"Vorschau "+key);Hit("Vorschau größer");yield return 0;  // ↳ Der Drehteller ist für jede geprüfte Ware aktiv.
            Hit("Vorschau rechts");yield return 0;yield return 0;Shot("ware-"+key);  // ↳ Bilder entstehen nur bei ausdrücklich ausgewählter Diagnose.
            Hit("Vorschau schließen");yield return 0;  // ↳ Der nächste Artikel wird über den regulären Rückweg gesucht.
        }  // ↳ Ende des Betrachtens.
        Must(V.PendingPurchase==null&&V.Cart==null&&V.F.Money==32,"Betrachten ohne Abbuchung");  // ↳ Das Anzeigen darf keinen Kauf ausgelöst haben.
        GD.Print($"OK WARENFORMEN 3D · {shapes.Count} eigenständige Geometrien, echte Produktsuche, Drehen und Vergrößern ohne Kauf");  // ↳ Der Marker erfasst die geprüften Modelle.
    }  // ↳ Ende der Produktprobe.
    IEnumerable<int> ReceivingChecks(){  // ↳ Bindet das Einräumen an zwei Lieferanten und den realen Tageswechsel.
        int text=Desk.Text;Desk.Text=120;  // ↳ Der Kamerazugang muss auch bei großer Schrift bedienbar sein.
        var farm=Valley.Create(263);farm.F.Money=100;farm.F.Forecast="cloud";  // ↳ Legt einen Liefertag ohne Schnee fest.
        Must(farm.Checkout(farm.QuoteBasket([new("pea",1),new("compost",1)])).Ok,"Hof kauft bei zwei Lieferanten");  // ↳ Leert je einen Platz beim Saatguthaus und Landhandel.
        LoadWorld(farm);Open("");yield return 0;  // ↳ Vor Ankunft steht kein Personal im Wareneingang.
        Inspect(V.Market.Id,true);yield return 0;Hit("Fachmarkt");yield return 0;Hit("Lieferplan");yield return 0;  // ↳ Navigiert aus der tatsächlichen Abholansicht.
        Must(!Ui.HasAction("Wareneingang")&&World.Centre.ReceivingClerk==null,"Keine Lieferung vor dem Tageswechsel");  // ↳ Eine offene Bestellung allein reicht nicht.
        Must(V.Finish().Ok,"Lieferung am Folgemorgen");ObserveHof();yield return 0;yield return 0;  // ↳ Beide Regalzugänge werden im Spielkern verbucht.
        Must(V.Deliveries.Count()==2&&V.F.Minutes==420&&V.OnShelf("pea")==24&&V.OnShelf("compost")==16,"Lieferung und aufgefüllte Regale");  // ↳ Die Abholung des Hofes ist davon getrennt.
        Ui.AuditPremium();var before=ValleyStore.Encode(V);  // ↳ Der Kamerablick darf keinen neuen Auftrag auslösen.
        Hit("Wareneingang");yield return 0;World.Camera(V,0,true);World.Display(V,0,true);yield return 0;  // ↳ Betrachtet den rückwärtigen Gang statt zur Ausgabe zu laufen.
        var first=World.Centre.ReceivingClerk;  // ↳ Nutzt die dargestellte Person für die Bewegungsprüfung.
        Must(first is {Visible:true}&&CentreView.ReceivingSupplier(V)=="saat"&&before.SequenceEqual(ValleyStore.Encode(V)),"Empfang ohne Buchung");  // ↳ Mit der Reihenfolge aus dem Lieferbeleg beginnen.
        var initial=first!.Position;Ui.AuditPremium();  // ↳ Prüft die schmale Seitenansicht vor dem Gang.
        V.Advance(4/Valley.ClockRate);World.Display(V,0,true);yield return 0;yield return 0;Shot("wareneingang");  // ↳ Zeit bis zur Mitte des Transportwegs.
        Must(first.Position.X>initial.X+1&&first.Position.Z is >7.5f and <8.5f&&first.FindChild("Verkaufsware",true,false) is MeshInstance3D {Mesh:not null} cargo&&cargo.IsVisibleInTree(),"Transport im abgetrennten Lagergang");  // ↳ Der Gang vor den Regalen bleibt für Kunden frei.
        var middle=first.Position;var saved=ValleyStore.Encode(V);  // ↳ Ein neuer Besuch muss an derselben Minute anschließen.
        Hit("Zurück zum Lieferplan");yield return 0;Must(Ui.HasAction("Wareneingang")&&saved.SequenceEqual(ValleyStore.Encode(V)),"Rückkehr ohne Einkauf");  // ↳ Bewahrt den bestätigten Einkauf.
        LoadWorld(ValleyStore.Decode(saved));Open("");yield return 0;  // ↳ Keine zusätzliche Speicherung eines Darstellungszustandes.
        Inspect(V.Market.Id,true);yield return 0;Hit("Fachmarkt");yield return 0;Hit("Lieferplan");yield return 0;  // ↳ Regulärer Wiedereinstieg.
        Hit("Wareneingang");yield return 0;World.Camera(V,0,true);World.Display(V,0,true);yield return 0;  // ↳ Fokussiert die neu aufgebaute Halle.
        Must(World.Centre.ReceivingClerk?.Position==middle&&V.PendingPurchase?.Total()==2,"Gleicher Einräumweg nach Laden");  // ↳ Der Auftrag des Hofes bleibt unberührt.
        V.Advance(10/Valley.ClockRate);World.Display(V,0,true);yield return 0;  // ↳ Der nächste tatsächlich gelieferte Wagen ist an der Reihe.
        Must(CentreView.ReceivingSupplier(V)=="land"&&World.Centre.ReceivingClerk?.Position==initial,"Nächster Lieferant");  // ↳ Der nächste Gang beginnt an der Annahme.
        V.F.Minutes=630;World.Display(V,0,true);yield return 0;  // ↳ Prüft die obere Schichtgrenze unabhängig von einer weiteren Fahrt.
        Must(World.Centre.ReceivingClerk==null&&CentreView.ReceivingSupplier(V)==null,"Einräumen beendet");  // ↳ Kein Einräumen außerhalb der Morgenstunden.
        KeyPress(Key.Escape);Desk.Text=text;yield return 0;  // ↳ Gibt die Ansicht für den nächsten Hof frei.
        GD.Print("OK WARENEINGANG 3D · zwei echte Lieferanten, Lagergang, Rückweg, Laden und Ende der Einräumzeit");  // ↳ Meldet den geschlossenen Zustandsvergleich.
    }  // ↳ Ende des Wareneingangs.
    IEnumerable<int> SeedPrintChecks(){  // ↳ Vergleicht die Saatmotive der beiden Packungsgrößen und öffnet die echte Produktansicht.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Die vorherige Abholung darf den Katalog nicht auf die Rampe umleiten.
        phase="Saatbilder";  // ↳ Ordnet fehlende Bilder dem Katalog zu.
        var seen=new HashSet<Texture2D>();  // ↳ Jede Kultur braucht eine eigene Druckvorlage.
        var fallback=GD.Load<Texture2D>("res://Art/seed.webp");  // ↳ Das allgemeine Saatsymbol reicht als Sortenbild nicht aus.
        foreach(var seed in Valley.RangeGoods.Values.Where(item=>item.Kind==SupplyKind.Saatgut&&!Valley.IsTradeVariety(item.Key))){  // ↳ Berücksichtigt auch künftig hinzukommende Saatarten. Handelssorten folgen nach der Schleife.
            var picture=World.Centre.PrintedSeed(seed.Key);  // ↳ Prüft die Bindung des Materials im Verkaufsraum.
            Must(picture!=null&&picture!=fallback&&picture.GetWidth()>0&&seen.Add(picture)&&  // ↳ Die Bilder zweier Kulturen dürfen nicht auf dieselbe Vorlage zurückfallen.
                picture==World.Centre.PrintedSeed("bulk."+seed.Key),"Eindeutiges Saatbild für "+seed.Key);  // ↳ Einzelportion und Sechserpack müssen dagegen zusammenpassen.
        }  // ↳ Bis hierher ist kein Einkauf erfolgt.
        int sorts=0;  // ↳ Zählt die Handelssorten im Sortiment (BP-036.04).
        foreach(var sort in Valley.RangeGoods.Values.Where(item=>Valley.IsTradeVariety(item.Key))){  // ↳ Eine Handelssorte ist keine eigene Kultur und hat keine Großpackung.
            Must(World.Centre.PrintedSeed(sort.Key) is {} print&&print==World.Centre.PrintedSeed(Valley.SeedOf(sort.Key)),"Saatbild der Kultur für "+sort.Key);  // ↳ Die Packung der Sorte zeigt das Motiv ihrer Kultur.
            sorts++;  // ↳ Für die Meldung.
        }  // ↳ Ende der Handelssorten.
        Must(seen.Count>=44&&Valley.RangeGoods.ContainsKey("paprika")&&Valley.RangeGoods.ContainsKey("aubergine")&&Valley.RangeGoods.ContainsKey("radicchio")&&Valley.RangeGoods.ContainsKey("rose")&&Valley.RangeGoods.ContainsKey("phacelia"),"Alle 44 Kulturmotive einschließlich Paprika, Aubergine, Wintergemüse, Schnittblumen und Gründüngung");  // ↳ Ein verkleinertes Sortiment darf die Prüfung nicht abkürzen.
        var pea=World.Centre.PrintedSeed("pea");decimal cash=V.F.Money;  // ↳ Hält Vorlage und Hofkasse für die Rückkehr fest.
        Open("shop");yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Wechselt über den Handel zu den Artikeln.
        var search=Ui.Widget<LineEdit>("retail.search");  // ↳ Nutzt dieselbe Suche wie beim Einkauf.
        search.Text=Valley.RangeGoods["pea"].Name;search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);yield return 0;  // ↳ Sucht nach dem aktuellen Artikelnamen.
        Hit("Artikel pea");yield return 0;Hit("Produkt ansehen");yield return 0;  // ↳ Öffnet die Einzelportion in der Großansicht.
        yield return 0;Shot("erbsenbeutel");  // ↳ Optionale Diagnose der gedruckten Kultur in der tatsächlichen Ansicht.
        Must(Ui.HasPreview&&Ui.Examining&&Frozen,"Saatbeutel als drehbares Produkt");  // ↳ Ein leeres Datenblatt reicht nicht aus.
        Hit("Vorschau größer");yield return 0;Hit("Vorschau rechts");yield return 0;  // ↳ Kontrolliert die Bedienung des Produkts.
        Hit("Vorschau schließen");yield return 0;  // ↳ Die Ansicht legt nichts auf die Liste.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Prüft die Wiederverwendung nach dem Laden.
        Must(pea==World.Centre.PrintedSeed("bulk.pea")&&V.F.Money==cash&&V.PendingPurchase==null&&V.Cart==null,"Saatansicht ohne Kauf");  // ↳ Ein Modellwechsel darf keinen zweiten Druck oder Auftrag verursachen.
        GD.Print($"OK SAATBILDER 3D · {seen.Count} eigene Motive für Einzel- und Großpackungen, {sorts} Handelssorten mit dem Motiv ihrer Kultur, vergrößern, drehen und laden ohne Kauf");  // ↳ Erfasst das gesamte Saatangebot des geprüften Markts.
    }  // ↳ Der folgende Hallenweg beginnt mit leerem Wagen.
    IEnumerable<int> CartMotionChecks(){  // ↳ Folgt der echten Einkaufsfahrt bis knapp unter die Traggrenze.
        phase="Wagen und Mischladung";  // ↳ Trennt Fehler beim Einkauf von der späteren Abholung.
        var farm=Valley.Create(263);farm.F.Money=200;  // ↳ Das Gewicht soll vor dem verfügbaren Geld begrenzen.
        LoadWorld(farm);Open("");yield return 0;  // ↳ Beginnt ohne ausgeliehenen Wagen.
        Hit("Markthalle");Drain();yield return 0;  // ↳ Erreicht die Wagenstation über den normalen Fußweg.
        Hit("Wagen Handkorb");yield return 0;  // ↳ Die erste Leihe braucht kein Fahrgestell.
        Hit("Gang 0");yield return 0;  // ↳ Nach der Korbwahl führt der erste Reiter zurück zur Wagenstation.
        Must(World.Centre.RollingAxles().Length==0,"Handkorb ohne Rollen");  // ↳ Auch eine spätere Wagenwahl darf keine Räder am Korb voraussetzen.
        Hit("Wagen Einkaufswagen");yield return 0;  // ↳ Der Wechsel am Eingang bleibt kostenlos.
        bool turned=false,rolled=false;  // ↳ Schwenkung und Drehung sind getrennte Bewegungen.
        foreach(var (key,amount) in new[]{("compost",14),("pea",5)}){  // ↳ Die letzte Saatportion liegt jenseits der alten Grenze von 18 Modellen.
            Ui.MarketObject(V.Hall.Bay(key).Shelf,true);yield return 0;  // ↳ Öffnet die passende Regalansicht.
            Ui.Widget<SpinBox>("hall.count.number").Value=amount;yield return 0;  // ↳ Wählt die Menge ohne direkten Eingriff in den Wagen.
            Hit("Einpacken");  // ↳ Der Auftrag läuft zum Artikel und packt erst am Regal ein.
            for(int i=0;i<600&&V.Busy&&!turned;i++){  // ↳ Nur bis zur ersten Kurve werden Zwischenbilder benötigt.
                V.Advance(.1/Valley.ClockRate);  // ↳ Verfolgt die Bewegung in Zehntel-Spielminuten.
                World.Display(V,.04f,false);  // ↳ Die reale Figur und der Wagen folgen der Route.
                var axles=World.Centre.RollingAxles();  // ↳ Liest die Richtung der gezeichneten Räder.
                Must(axles.Length==4,"Vier sichtbare Rollen am Einkaufswagen");  // ↳ Ein stehen gebliebener Handkorb fällt auf.
                rolled|=axles.Any(a=>Math.Abs(a.Y.Y-1)>.01f);  // ↳ Die Achsen drehen um ihre eigene Querachse.
                turned=rolled&&axles.Any(a=>Math.Abs(a.X.Z)>.02f)&&axles.Any(a=>a.X.DistanceTo(axles[0].X)>.01f);  // ↳ Innen- und Außenrollen schwenken auf unterschiedlichen Spuren.
            }  // ↳ Danach reicht der normale schnelle Testweg bis zum Regal.
            Drain();yield return 0;  // ↳ Die neue Ladung wird aus der bestätigten Entnahme aufgebaut.
        }  // ↳ Beide Artikel liegen jetzt noch unbezahlt im Wagen.
        Must(turned,"Rollen folgen einzeln der Kurve");  // ↳ Gleichlauf aller Räder würde die Gegenprobe verfehlen.
        void CheckLoad(){  // ↳ Prüft die echte Ladung vor und nach dem Laden.
            Must(V.Cart is {Size:CartSize.Einkaufswagen} cart&&Valley.LoadOf(cart.Size,cart.Lines).Grams==44975&&  // ↳ Die nächste Portion überschreitet die 45 Kilogramm des Wagens.
                World.Centre.LoadedModels("compost")==14&&World.Centre.LoadedModels("pea")==5&&  // ↳ Der letzte Artikel darf auch bei voller Ladung nicht verschwinden.
                V.F.Money==200&&V.OnShelf("pea")==19&&V.OnShelf("compost")==2,"Gemischte Ladung vor der Kasse");  // ↳ Die Entnahme reserviert den Bestand und belastet die Kasse noch nicht.
        }  // ↳ Es wird kein Kauf ausgelöst.
        CheckLoad();var saved=ValleyStore.Encode(V);  // ↳ Hält den Stand am Saatregal fest.
        Must(!V.FetchItem("pea",1).Ok&&saved.SequenceEqual(ValleyStore.Encode(V)),"Sechste Portion zu schwer");  // ↳ Keine weitere Entnahme bei 45,010 Kilogramm.
        LoadWorld(ValleyStore.Decode(saved));Open("");yield return 0;  // ↳ Beim Wiedereinstieg müssen beide Modellgruppen neu entstehen.
        CheckLoad();  // ↳ Der volle Wagen bleibt bei seinem Bestand und Preis.
        var idle=World.Centre.RollingAxles();World.Display(V,0,true);  // ↳ Die Pause bewegt weder Rahmen noch Achsen.
        Must(idle.Length==4&&idle.SequenceEqual(World.Centre.RollingAxles()),"Stillstand nach dem Laden");  // ↳ Eine reine Bildaktualisierung ist keine Fahrt.
        GD.Print("OK WAGENROLLEN 3D · Handkorb, vier einzeln schwenkende Rollen, 14 Kompost und 5 Saatportionen, Gewichtsgrenze, Laden und Stillstand");  // ↳ Der Marker folgt erst auf beide Warenprüfungen.
    }  // ↳ Die nächste Probe startet mit einem eigenen Hof.
    IEnumerable<int> SeedDockChecks(){  // ↳ Verbindet den Saatplan mit einer Teilabholung nach einem echten Halleneinkauf.
        phase="Saat an der Rampe";int previous=Desk.Text;Desk.Text=120;  // ↳ Beide Belegseiten mit großer Schrift bedienen.
        LoadWorld(Valley.Create(263));V.F.Money=200;Open("");yield return 0;  // ↳ Eigener Hof ohne Schubkarre oder andere Abholung.
        Must(V.Order("hoe",new(0,0)).Ok,"Beet für den Halleneinkauf");Drain();yield return 0;  // ↳ Die gemerkte Fläche gehört zu diesem Hof.
        int bed=V.At(new(0,0))!.Id;  // ↳ Der Beleg muss genau zu dieser Aussaat zurückführen.
        Must(V.RememberSowing(bed,"pea",0).Ok,"Erbse am Beet merken");  // ↳ Eine Saatportion reicht nach der Entladung.
        Hit("Markthalle");Drain();yield return 0;Hit("Wagen Einkaufswagen");yield return 0;  // ↳ Über die begehbare Halle zur Ausgabe gelangen.
        foreach(string key in new[]{"compost","carrot","radish","bean","pea"}){  // ↳ Die fünfte Position liegt auf beiden Belegen erst auf der zweiten Seite.
            Ui.MarketObject(V.Hall.Bay(key).Shelf,true);yield return 0;  // ↳ Die Reihenfolge entspricht dem Weg zu den Regalen.
            Ui.Widget<SpinBox>("hall.count.number").Value=key=="compost"?3:1;yield return 0;  // ↳ Drei Säcke erzwingen mindestens zwei Wege zu Fuß.
            Hit("Einpacken");Drain();yield return 0;  // ↳ Die Ware erst am Regal entnehmen.
        }  // ↳ Ende des gemischten Einkaufs.
        Hit("Gang 2");yield return 0;Hit("Kassenweg");Drain();yield return 0;  // ↳ Zur besetzten Kasse laufen.
        var bill=V.TillQuote();decimal paid=V.F.Money-bill.Cost;  // ↳ Der Kassenstand darf sich nach der Zahlung nicht erneut ändern.
        Hit("An der Kasse bezahlen");yield return 0;Hit("Alle Fahrten");yield return 0;  // ↳ Nur die erste Handladung beauftragen.
        Hit("Ab Rampe");Drain();yield return 0;  // ↳ Die ersten zwei Säcke gehen ins Haus.
        Must(V.PendingPurchase is {InHall:true,Delivered:2,Carrier:-1} order&&order.Lines[4].Key=="pea"&&V.InStore("compost")==2&&V.OrderedSeed("pea")==1,"Geladene Säcke und offene Erbsenposition");  // ↳ Die fünfte Zeile ist weiterhin bezahlt und offen.
        var partial=ValleyStore.Encode(V);  // ↳ Derselbe Zwischenstand für eine überholte und eine gültige Wahl.
        foreach(bool changed in new[]{true,false}){  // ↳ Ein anderer Saatwunsch darf nicht unbemerkt die alte Erbse auswählen.
            LoadWorld(ValleyStore.Decode(partial));yield return 0;SwitchTool("sow");yield return 0;  // ↳ Ein frischer Besuch rekonstruiert den Bedarf aus dem geladenen Hof.
            Hit("Saatplan öffnen");yield return 0;Hit("Transport und Ausgabe");yield return 0;  // ↳ Über die Saatwahl zur aktuellen Rechnung.
            Must(Panel=="hall"&&Ui.HasAction("Wagenposten pea")&&!Ui.HasAction("Wagenposten compost"),"Offene Saat auf der zweiten Ausgabeseite");  // ↳ Kein manuelles Suchen in der früheren Kompostzeile.
            Ui.AuditPremium();  // ↳ Auch die Blättertasten und die Transportwahl müssen erreichbar bleiben.
            if(changed)Must(V.RememberSowing(bed,"bean",0).Ok,"Anderen Saatwunsch zwischen Anzeige und Klick merken");  // ↳ Der Prüfzweig ersetzt nur den Wunsch ohne Ware zu verbrauchen.
            Hit("Transport planen");yield return 0;yield return 0;  // ↳ Die Position des Belegs mit vier Zeilen je Seite neu bestimmen.
            Ui.AuditStorePane("Marktkorb");  // ↳ Der Einstieg bleibt der bezahlte Marktkorb.
            Must(V.PendingPurchase is {Delivered:2,Carrier:-1,OnBoard:0} waiting&&waiting.Lines.SequenceEqual(bill.Lines)&&V.F.Money==paid&&!V.Busy&&V.InStore("compost")==2&&V.FreeSeed("pea")==0,"Kein Abtransport oder erneuter Kauf durch die Rückkehr");  // ↳ Kasse, Restposten und tatsächlicher Vorrat stimmen weiter überein.
            if(changed){  // ↳ Bei einer geänderten Auswahl bleibt die erste offene Position erreichbar.
                Must(Ui.HasAction("Nutzung compost")&&!Ui.HasAction("Nutzung pea")&&V.Diary.Sowing?.Crop=="bean","Überholte Saatposition verworfen");continue;  // ↳ Der neue Wunsch bleibt erhalten.
            }  // ↳ Ende der Gegenprobe.
            Must(Ui.HasAction("Position pea")&&Ui.HasAction("Nutzung pea")&&!Ui.HasAction("Position compost"),"Erbsenbeleg mit Rückweg auf Seite zwei");  // ↳ Kein Klick auf einen anderen Artikel zur Wiederaufnahme nötig.
            Hit("Nutzung pea");yield return 0;  // ↳ Zur gemerkten Fläche, ohne eine Fahrt zu starten.
            Must(Selected==bed&&Crop=="pea"&&Density==0&&V.ReviewSowing().Demand is {Free:0,Ordered:1}&&!Ui.HasAction("Aussaat freigeben")&&!V.Busy,"Erbsensaat erst nach Lieferung verwendbar");  // ↳ Vor der Entladung bleibt das Beet frei.
        }  // ↳ Der gültige Durchgang endet im wiederhergestellten Saatplan.
        Hit("Transport und Ausgabe");yield return 0;Hit("Ab Rampe");Drain();yield return 0;  // ↳ Erst die ausdrückliche Wahl holt die verbleibende Ware.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;  // ↳ Den abgeschlossenen Transport beim Wiedereinstieg nicht wiederholen.
        Must(V.PendingPurchase==null&&V.FreeSeed("pea")==1&&V.OrderedSeed("pea")==0&&V.InStore("compost")==3&&!Ui.HasAction("Transport und Ausgabe")&&Ui.HasAction("Aussaat freigeben"),"Rest vollständig eingelagert");  // ↳ Jetzt erst ist die Saat verfügbar.
        Hit("Aussaat freigeben");Drain();yield return 0;  // ↳ Das letzte Wort liegt bei der Hofperson.
        Must(V.F.Find(bed) is {Crop:"pea",Density:0}&&V.FreeSeed("pea")==0&&V.F.Money==paid&&V.Diary.Sowing==null,"Eine Aussaat, eine Zahlung");  // ↳ Die Portion geht genau einmal in das gewählte Beet.
        Desk.Text=previous;  // ↳ Die folgende Probe übernimmt die ursprüngliche Schriftgröße.
        GD.Print("OK SAATRAMPE 3D · fünfte Belegposition nach zwei Säcken und Laden · geänderter Wunsch verworfen, Erbsensaat gezielt wiedergefunden und erst nach Restabholung gesät");  // ↳ Belegt beide Seitenwege und die anschließende Aussaat.
    }  // ↳ Ende von SeedDockChecks.
    IEnumerable<int> MixedDockChecks(){  // ↳ Die Bestellung am Regal eingeben und am Schalter zwischen zwei Personen teilen.
        var farm=Valley.Create(263);farm.F.Money=200;  // ↳ Schicht und Einkauf sind gedeckt.
        LoadWorld(farm);Open("");yield return 0;  // ↳ Am eigenen Hof beginnen.
        Must(V.Hire().Ok,"Miras Schicht buchen");  // ↳ Eine Schichtfahrt darf den Einkauf nicht erneut belasten.
        Hit("Markthalle");Drain();yield return 0;  // ↳ Zur Wagenstation gehen.
        Hit("Wagen Einkaufswagen");yield return 0;  // ↳ Die Waren passen gemeinsam in den Marktwagen.
        Ui.MarketObject(V.Hall.Bay("compost").Shelf,true);yield return 0;  // ↳ Das echte Kompostregal öffnen.
        Ui.Widget<SpinBox>("hall.count.number").Value=3;yield return 0;  // ↳ Drei Säcke über das Mengenfeld wählen.
        Hit("Einpacken");Drain();yield return 0;  // ↳ Die erste Position in den Wagen legen.
        Ui.MarketObject(V.Hall.Bay("pea").Shelf,true);yield return 0;  // ↳ Eine Portion Saatgut dazu nehmen.
        Hit("Einpacken");Drain();yield return 0;  // ↳ Die zweite Position einpacken.
        Hit("Gang 2");yield return 0;Hit("Kassenweg");Drain();yield return 0;  // ↳ Den Wagen zur Kasse bringen.
        var bill=V.TillQuote();decimal cash=V.F.Money-bill.Cost;  // ↳ Nur einmal für alle vier Stücke bezahlen.
        Hit("An der Kasse bezahlen");yield return 0;  // ↳ Nach Zahlung wird die Ausgabe angezeigt.
        void CheckLine(string key,int ready,int moving,int done){  // ↳ Die angezeigten Spalten gegen die erwartete Teilmenge prüfen.
            var order=V.PendingPurchase!;  // ↳ Nach jedem Laden die aktuelle Bestellung lesen.
            Must(Ui.HasAction("Wagenposten "+key)&&Hud.DockAmounts(order,order.Lines.Single(l=>l.Key==key))==(ready,moving,done),"Warenausgabe "+key);  // ↳ Keine falschen Mengen auf der anderen Belegzeile.
        }  // ↳ Ende des Positionsvergleichs.
        CheckLine("compost",3,0,0);CheckLine("pea",1,0,0);  // ↳ Beide Artikel warten bezahlt am Schalter.
        var paidDock=ValleyStore.Encode(V);  // ↳ Den soeben an der Kasse bezahlten Einkauf auch ohne Schubkarre prüfen.
        Must(V.BuyBarrow().Ok,"Schubkarre vor der ersten Fahrt");  // ↳ Nur die eigene Tragkraft erhöhen, keinen größeren Korb kaufen.
        decimal wheelCash=cash-Valley.BarrowPrice;  // ↳ Die bereits bezahlte Schicht und den Einkauf kein zweites Mal abziehen.
        Ui.MarketObject(V.Hall.Dock,true);yield return 0;  // ↳ Aus der Ausgabe heraus beide Träger vergleichen.
        var ownPath=V.EstimateHaul(null,false);var helperPath=V.EstimateHaul(null,true);  // ↳ Die Verteilung unabhängig von der Anzeige im Kern abfragen.
        Must(ownPath.Block==""&&helperPath.Block==""&&ownPath.Loads.Single().Units==4&&helperPath.Loads.Select(l=>l.Units).SequenceEqual(new[]{2,2}),"Eine Karrenfahrt oder zwei Handladungen");  // ↳ Drei Säcke und die Saat passen nur zusammen auf den Karren.
        Must(!Ui.Locked("Alle Fahrten")&&Ui.HasAction("Alle Fahrten"),"Nur eine Fahrt für Mira trotz eigener Schubkarre wählbar · "+Ui.TipFor("Alle Fahrten"));  // ↳ Der eigene Einzelweg darf die Auswahl für Mira nicht sperren.
        Must(Ui.TipFor("Mira ab Rampe").Contains("2 Fahrten")&&Ui.TipFor("Mira ab Rampe").Contains("4 Wege"),"Miras Bedarf und Schichtrest unterscheiden");  // ↳ Die benötigten Fahrten vom freien Kontingent trennen.
        Hit("Alle Fahrten");yield return 0;Must(Ui.HasAction("Nur eine Fahrt"),"Nur einen Schichtweg vorsehen");  // ↳ Die Einstellung vor dem Bestätigen ändern.
        Hit("Mira ab Rampe");yield return 0;  // ↳ Nur eine Handladung ausdrücklich beauftragen.
        Must(V.PendingPurchase is {Carrier:1,Delivered:0,Repeat:false}&&V.S.Trips==1,"Mira nur einmal beauftragt");  // ↳ Keine automatische zweite Fahrt zulassen.
        for(int i=0;i<5000&&V.PendingPurchase is {OnBoard:0};i++)V.Advance(.05/Valley.ClockRate);  // ↳ Den tatsächlichen Ladevorgang abwarten.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Ui.MarketObject(V.Hall.Dock,true);yield return 0;  // ↳ Die Handladung auf dem Weg zum Hof erneut laden.
        CheckLine("compost",1,2,0);CheckLine("pea",1,0,0);  // ↳ Die Saat und ein Sack bleiben an der Rampe.
        Must(V.InStore("compost")==0&&V.InStore("pea")==0&&V.F.Money==wheelCash&&V.S.Trips==1,"Kein Eingang vor Miras Entladung");  // ↳ Während der Fahrt weder Vorrat noch Geld doppelt buchen.
        Drain();yield return 0;  // ↳ Nach genau einem Weg muss der Auftrag ruhen.
        Must(V.PendingPurchase is {Carrier:-1,Delivered:2,OnBoard:0}&&V.S.Trips==1&&V.F.Money==wheelCash&&V.InStore("compost")==2&&V.InStore("pea")==0,"Rest nach Miras Einzelweg");  // ↳ Zwei Säcke stehen am Hof zur Verfügung.
        CheckLine("compost",1,0,2);CheckLine("pea",1,0,0);  // ↳ Jede Position auf ihre verbleibende Menge prüfen.
        Must(Ui.Locked("Alle Fahrten")&&Ui.TipFor("Mira ab Rampe").Contains("1 Fahrt"),"Rest passt bei beiden in eine Fahrt");  // ↳ Die Vorschau mit der neuen Restmenge aktualisieren.
        Hit("Ab Rampe");Drain();yield return 0;  // ↳ Den gemischten Rest mit der eigenen Schubkarre einlagern.
        Must(V.PendingPurchase==null&&V.InStore("compost")==3&&V.InStore("pea")==1&&V.F.Money==wheelCash&&V.S.Trips==1&&V.S.Retail!.LastSlip!.Lines.SequenceEqual(bill.Lines),"Restfahrt ohne zweite Zahlung oder Schichtfahrt");  // ↳ Kasse und Beleg mit dem ursprünglichen Warenkorb abgleichen.
        GD.Print("OK RAMPENFAHRT · eine Karrenfahrt oder zwei Handladungen · Mira einmal, Laden, Rest selbst abgeholt");  // ↳ Den zusätzlichen Bedienweg gesondert ausweisen.
        LoadWorld(ValleyStore.Decode(paidDock));Ui.MarketObject(V.Hall.Dock,true);yield return 0;  // ↳ Den bisherigen Gegenlauf ohne Schubkarre unverändert fortsetzen.
        Hit("Alle Fahrten");yield return 0;Must(Ui.HasAction("Nur eine Fahrt"),"Einzelweg wählen");  // ↳ Den Folgetransport ausdrücklich offenlassen.
        Hit("Ab Rampe");yield return 0;  // ↳ Die erste Ladung von Hand übernehmen.
        Must(Ui.PickupNote(V.PendingPurchase!).StartsWith("Du holst 2 Stück"),"Eigene Ladung benennen");  // ↳ Keine vier Stück versprechen.
        for(int i=0;i<800&&V.PendingPurchase is {OnBoard:0};i++)V.Advance(.05/Valley.ClockRate);  // ↳ Bis zur Verladung gehen.
        yield return 0;CheckLine("compost",1,2,0);CheckLine("pea",1,0,0);  // ↳ Die Saat bleibt an der Rampe.
        Drain();LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));  // ↳ Mit zwei entladenen Säcken neu starten.
        Ui.MarketObject(V.Hall.Dock,true);yield return 0;  // ↳ Den offenen Rest an der Ausgabe wiederfinden.
        CheckLine("compost",1,0,2);CheckLine("pea",1,0,0);  // ↳ Keine frühzeitige Saatbuchung.
        Hit("Mira ab Rampe");yield return 0;  // ↳ Die bezahlte Restmenge an Mira übergeben.
        Must(Ui.PickupNote(V.PendingPurchase!).StartsWith("Mira holt 2 Stück")&&Ui.HasAction("Fahrten pausieren"),"Miras Ladung vor dem Verladen freigeben können");  // ↳ Vor dem Verladen kann die Zuständigkeit noch wechseln.
        for(int i=0;i<5000&&V.PendingPurchase is {OnBoard:0};i++)V.Advance(.05/Valley.ClockRate);  // ↳ Mira geht von ihrem Standort zur Rampe.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Ui.MarketObject(V.Hall.Dock,true);yield return 0;  // ↳ Auch mit der Mischladung unterwegs laden.
        CheckLine("compost",0,1,2);CheckLine("pea",0,1,0);  // ↳ Von jedem Artikel trägt Mira genau ein Stück.
        Must(Ui.Locked("Fahrten pausieren")&&Ui.TipFor("Fahrten pausieren").Contains("keine weitere Fahrt"),"Keine Folgetour nach der letzten Ladung");  // ↳ Die aktivierte Wiederholung darf keine weitere Fahrt vortäuschen.
        Must(V.InStore("pea")==0&&V.InStore("compost")==2&&V.F.Money==cash&&!Ui.HasAction("Ab Rampe"),"Kein Zugriff vor Entladung");  // ↳ Der Hof kann die Restmenge nicht nochmals abholen.
        Drain();yield return 0;  // ↳ Bis zur Entladung am Haus weitergehen.
        Must(V.PendingPurchase==null&&V.InStore("pea")==1&&V.InStore("compost")==3&&V.F.Money==cash&&V.S.Trips==1&&  // ↳ Ein Kassenvorgang und genau eine Fahrt durch Mira.
            V.S.Retail!.LastSlip!.Lines.SequenceEqual(bill.Lines)&&Ui.HasAction("Nachbestellen"),"Gemischter Beleg nach der letzten Fahrt");  // ↳ Aus dem vollständigen Beleg weiterarbeiten können.
        Hit("Wagenposten compost");yield return 0;  // ↳ Wählt am Schalter ausdrücklich die drei Kompostbeutel.
        var delivered=ValleyStore.Encode(V);Hit("Nachbestellen");yield return 0;yield return 0;  // ↳ Übernimmt die gelieferten Waren als neuen Entwurf.
        Must(Ui.HasAction("Position pea")&&Ui.HasAction("Position compost")&&Ui.HasAction("Nutzung compost")&&Ui.Widget<HSlider>("retail.count").Value==3&&  // ↳ Artikelwahl und Belegmenge müssen zusammenpassen.
            delivered.SequenceEqual(ValleyStore.Encode(V)),"Nachbestellen wahrt Position und Beleg ohne Kauf");  // ↳ Keine erneute Buchung beim Öffnen.
        Ui.AuditStorePane("Marktkorb");  // ↳ Kontrolliert die sichtbare Nachbestellung am Beleg.
        GD.Print("OK MISCHRAMPE 3D · drei Kompostbeutel und Erbsensaat über Regal und Kasse · Einzelweg, Miras Restladung, Laden und Nachbestellung aus dem vollständigen Beleg");  // ↳ Den Bedienweg unabhängig vom Kerntest melden.
    }  // ↳ Ende der geteilten Abholung.

    IEnumerable<int> PavilionChecks(){  // ↳ Zwei Obstbäume gehen aus dem Pavillon über die Rampe zum Hof, der Lieferant ersetzt sie einzeln.
        phase="Pflanzenpavillon";  // ↳ Trennt die begehbare Verkaufsfläche vom Schnellkauf im Katalog.
        var farm=Valley.Create(263);farm.F.Money=2000;  // ↳ Gleiche Lieferzeiten wie bei der Katalogprobe.
        LoadWorld(farm);Open("");yield return 0;  // ↳ Startet vor dem ersten Einkauf.
        const string tree="sort.bramley";  // ↳ Dieses Regal liegt auf der Außenfläche hinter der Nordwand.
        var bay=V.Hall.Bay(tree);int day=V.F.Day;  // ↳ Vergleicht die Anzeige mit dem tatsächlichen Kauftag.
        void ViewRack(int stock,int? expected){  // ↳ Prüft die sichtbaren Bäume unabhängig von Bestellung und Abholung.
            World.ShelfView(bay.Access);World.Camera(V,0,true);World.Display(V,0,true);  // ↳ Blick vom Gang auf das Verkaufsfach.
            string? sign=expected==null?null:$"Erwartet +1 · Tag {expected}";  // ↳ Die Baumschule ersetzt in diesem Zeitraum nur einen Baum je Bestellung.
            Must(World.Centre.Cutaway&&World.Centre.Facing(tree)==stock&&V.OnDisplay(tree)==stock&&  // ↳ Ein aufgespanntes Hallendach oder veraltete Modelle würden das Fach verdecken.
                World.Centre.DeliverySign==sign,"Pavillon an Tag "+V.F.Day+" · "+World.Centre.DeliverySign+" statt "+sign);  // ↳ Weder Korbware noch die vollständige Auffüllung dürfen eine Lieferung ankündigen.
        }  // ↳ Der Kamerablick ändert weder die Menge noch die Frist.
        Hit("Markthalle");Drain();yield return 0;Hit("Wagen Einkaufswagen");yield return 0;  // ↳ Zwei Bäume überschreiten das Volumen des Handkorbs.
        Must(V.Hall.Local(bay.Shelf).Z<MarketHall.North,"Baum im Außenbereich");  // ↳ Die Probe muss tatsächlich aus der eigentlichen Halle hinausführen.
        PressObject(bay.Shelf,1.08f);yield return 0;  // ↳ Klickt das projizierte Pflanzenregal statt den Artikel im Katalog.
        Ui.Widget<SpinBox>("hall.count.number").Value=2;yield return 0;  // ↳ Wählt beide Bäume gemeinsam.
        Hit("Einpacken");Drain();yield return 0;  // ↳ Die Entnahme folgt dem begehbaren Gang.
        Must(V.Player.At==bay.Access&&World.Centre.LoadedModels(tree)==2&&V.OnOrder(tree)==0,"Pavillon und Wagen");  // ↳ Im Wagen reservierte Bäume lösen noch keine Nachbestellung aus.
        ViewRack(2,null);  // ↳ Am Stand sind jetzt nur noch zwei Bäume vorhanden.
        PressObject(V.Hall.Counter,.86f);yield return 0;Hit("Kassenweg");Drain();yield return 0;  // ↳ Geht vom Außengang bis zur Kasse.
        decimal after=V.F.Money-V.TillQuote().Cost;  // ↳ Berechnet die erwartete Belastung genau einmal am tatsächlichen Kassenangebot.
        Hit("An der Kasse bezahlen");yield return 0;  // ↳ Erst der Kauf löst den Nachschubbedarf aus.
        Must(World.Centre.Packages==2&&V.InStore(tree)==0&&V.F.Money==after,"Beide Bäume bezahlt und an der Rampe");  // ↳ Die Ausgabe ist noch kein Hofvorrat.
        ViewRack(2,day+3);  // ↳ Zeigt die erste Menge statt der gesamten Fehlmenge.
        Hit("Ab Rampe");yield return 0;  // ↳ Die Figur schafft von Hand je einen Baum.
        for(int i=0;i<3000&&V.PendingPurchase is {OnBoard:0};i++)V.Advance(.05/Valley.ClockRate);  // ↳ Hält bei der ersten tatsächlichen Entnahme an.
        World.Display(V,0,true);  // ↳ Synchronisiert den verbleibenden Bestand am Tor.
        Must(V.PendingPurchase is {OnBoard:1}&&World.Centre.Packages==1&&V.InStore(tree)==0,"Ein Baum auf dem Weg, einer bereit");  // ↳ Eine Fahrt darf nicht das gesamte Abholfach räumen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Der laufende Transport übersteht die Wiederaufnahme.
        ViewRack(2,day+3);Drain();yield return 0;  // ↳ Weder Speichern noch die zweite Fahrt starten eine neue Lieferfrist.
        Must(V.PendingPurchase==null&&World.Centre.Packages==0&&V.InStore(tree)==2&&V.F.Money==after,"Beide Bäume einmal am Hof");  // ↳ Die Abholung bezahlt den Kauf nicht erneut.
        for(int night=1;night<=4;night++){  // ↳ Zwei Nächte Anfahrt, dann je ein Baum pro Tag.
            Must(V.Finish().Ok,"Pavillon am nächsten Morgen");ObserveHof();yield return 0;  // ↳ Verwendet die reguläre Nachtabrechnung.
            ViewRack(Math.Max(2,night),night<3?day+3:night==3?day+4:null);  // ↳ Bei vier Bäumen verschwindet die Prognose ohne weiteren Regalwechsel.
        }  // ↳ Auch am letzten Morgen ist die Ware am Hof von der Nachlieferung getrennt.
        GD.Print("OK PAVILLON 3D · zwei Obstbäume im Außengang, Kasse, einzelne Verladung, Laden und zwei Liefertermine am Pflanzenregal");  // ↳ Der Nachweis verlangt Fahrt und sichtbare Auffüllung.
    }  // ↳ Die folgende Katalogprobe verwendet einen unabhängigen Hof.
    IEnumerable<int> ShelfSalePlay(){  // ↳ Verfolgt den einen Restposten über Postfach, Suche, Warenkorb und zwei Käufe.
        int previous=Desk.Text;Desk.Text=120;  // ↳ Prüft den ausformulierten Rabatt mit vergrößerter Schrift.
        var farm=Valley.Create(263);farm.F.Options.Length=7;farm.F.Money=500;  // ↳ Am fünften Frühlingstag droht die Sommerpause.
        Must(farm.StarProduct("pea").Ok,"Fachmarkt ab Saisonbeginn");  // ↳ Ein gemerkter Artikel aktiviert den Markt ohne gefüllte Einkaufsliste.
        while(farm.F.Date<4)Must(farm.Finish().Ok,"Tage ohne Verkauf");  // ↳ Beide Töpfe stehen noch zum regulären Preis im Regal.
        LoadWorld(farm);Open("");ObserveHof();yield return 0;  // ↳ Das Postfach beobachtet den Übergang zum Aktionstag.
        Must(V.Finish().Ok,"Morgen der Regalaktion");ObserveHof();yield return 0;  // ↳ Die Auswahl trifft der Markt am Tageswechsel.
        string key=V.S.Retail!.Surplus!.Key,name=Valley.RangeGoods[key].Name;  // ↳ Keine Vorgabe einer Sorte im Spieltest.
        decimal money=V.F.Money,capital=V.S.Retail.Capital,unit=Euro.Round(V.ListPrice(key,1)*.90m);  // ↳ Beide Einzelbeträge werden jeweils auf den Cent gerundet.
        Must(V.Notices.Any(n=>n.Path=="supplies"&&n.Text.Contains(name)&&n.Text.Contains("unverkauft")),"Begründung im Marktpostfach");  // ↳ Belegt die nachlesbare Ursache der Preisentscheidung.
        for(int purchase=1;purchase<=2;purchase++){  // ↳ Der zweite Kauf muss denselben Artikel nach dem Laden finden.
            var before=ValleyStore.Encode(V);  // ↳ Vorschau und Listenentwurf dürfen nicht buchen.
            Inspect(V.Market.Id,true);yield return 0;Hit("Fachmarkt");yield return 0;Hit("Lieferplan");yield return 0;  // ↳ Ruft die Angebotsübersicht direkt auf.
            Must(Ui.SupplyBoardOffers().Contains($"{name} · {3-purchase} da · −10 %"),"Verbliebene Regalmenge im Lieferplan");  // ↳ Die Stückzahl folgt dem Abverkauf.
            Hit("Marktartikel");yield return 0;var search=Ui.Widget<LineEdit>("retail.search");  // ↳ Kehrt zur vorhandenen Artikelsuche zurück.
            search.Text="Restposten";search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);yield return 0;  // ↳ Findet die Aktion ohne Kenntnis des Namens.
            Hit("Artikel "+key);yield return 0;Ui.Widget<HSlider>("retail.count").Value=1;yield return 0;  // ↳ Zwei getrennte Käufe statt einer gemeinsamen Rechnung.
            Must(Ui.OfferPills.Contains("−10 %   ·   Restposten heute"),"Regalrabatt im Artikel");  // ↳ Der Preis gilt ausschließlich heute.
            Hit("Auf die Liste");yield return 0;Hit("Marktkorb");yield return 0;Hit("Warenkorbpreise");yield return 0;yield return 0;  // ↳ Prüft den Rabatt vor der Bezahlung.
            Must(Ui.BasketPriceView==(1,unit,unit)&&before.SequenceEqual(ValleyStore.Encode(V)),"Einzelpreis und Gesamtsumme vor Zahlung");  // ↳ Die Auswahl ist weiterhin unverbindlich.
            Ui.AuditPremium();Hit("Zurück zum Warenkorb");yield return 0;Hit("Fachmarkt bezahlen");yield return 0;  // ↳ Die Zahlung läuft über die reguläre Freigabe.
            Must(V.PendingPurchase!.Lines.Single()==new ReceiptLine(key,1,unit),"Kassenbeleg zum Regalpreis");  // ↳ Menge und Preis stimmen mit der Anzeige überein.
            Hit("Abholung starten");Drain();yield return 0;  // ↳ Erst am Hof ist der Topf verfügbar.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Lädt während des Aktionstages nach jeder Einzelzahlung.
            Must(V.OnShelf(key)==2-purchase&&V.InStore(key)==purchase&&V.F.Money==money-unit*purchase&&  // ↳ Jeder Topf wechselt genau einmal vom Regal ins Lager.
                V.S.Retail!.Capital==capital+unit*purchase&&V.ShelfSaleFor(key),"Restposten und beide Konten nach Laden");  // ↳ Der Händler vergibt keinen weiteren Artikelrabatt.
        }  // ↳ Beide Töpfe sind abgeholt.
        Desk.Text=previous;yield return 0;  // ↳ Stellt das Schriftprofil wieder her.
        GD.Print("OK RESTPOSTEN 3D · Marktpostfach, Suche, verbliebene Stückzahl, Einzelpreis, Abholung und beide Kassen nach jedem Laden");  // ↳ Der Marker folgt der zweiten erfolgreichen Abholung.
    }  // ↳ Ende der vollständigen Bedienprobe.
    IEnumerable<int> ShelfPauseChecks(){  // ↳ Kauft am letzten Frühlingstag vor der Sommerpause der Sträucher.
        int previous=Desk.Text;Desk.Text=120;  // ↳ Prüft die neue Erklärung mit der höchsten Schriftgröße.
        var farm=Valley.Create(263);farm.F.Options.Length=7;farm.F.Money=500;  // ↳ Sieben Sommertage und genug Geld für die reguläre Zahlung.
        while(farm.F.Date<7)Must(farm.Finish().Ok,"Letzter Frühlingstag");  // ↳ Kein direkter Eingriff in Markt oder Kalender.
        int autumn=farm.F.Day+8;var bush=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Sträucher);  // ↳ Ein Strauch kommt regulär drei Tage nach der Bestellung.
        LoadWorld(farm);Open("");yield return 0;  // ↳ Öffnet den Prüfstand vor dem ersten Einkauf.
        Inspect(V.Market.Id,true);yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Der Zugang erfolgt über den Fachmarkt der Karte.
        var field=Ui.Widget<LineEdit>("retail.search");  // ↳ Benutzt die reguläre Artikelsuche.
        field.Text=bush.Name;field.EmitSignal(LineEdit.SignalName.TextChanged,bush.Name);yield return 0;  // ↳ Sucht den tatsächlichen Artikelnamen.
        Hit("Artikel "+bush.Key);yield return 0;Ui.Widget<HSlider>("retail.count").Value=1;yield return 0;  // ↳ Lässt einen Topf als Restbestand im Regal.
        Hit("Auf die Liste");yield return 0;Hit("Marktkorb");yield return 0;Hit("Fachmarkt bezahlen");yield return 0;  // ↳ Löst den regulären Kauf zum Aktionspreis aus.
        var saved=ValleyStore.Encode(V);  // ↳ Die folgende Anzeige muss vollständig ohne Nebenwirkungen bleiben.
        Hit("Lieferplan");yield return 0;Hit("Regal & Nachschub");yield return 0;yield return 0;  // ↳ Prüft die Seite vor dem Saisonwechsel.
        Must(Ui.ShownShelf is {Available:1,OfferEnds:true,Delivery:{Tonight:0,Later:1,OnOrder:0}} plan&&plan.Delivery.Resume==autumn-3&&  // ↳ Ein Stück bleibt heute verfügbar, das zweite wird erst vor dem Herbst nachbestellt.
            plan.Delivery.Next==autumn&&V.RestockNote(bush.Key).Contains($"Bestellung an Tag {autumn-3}")&&  // ↳ Die reguläre Lieferfrist passt zum ersten Verkaufstag.
            V.PendingPurchase!.Lines.Single().Price==Euro.Round(V.ListPrice(bush.Key,1)*.75m),"Saisonpause mit Aktionspreis und Bestellabend");  // ↳ Der bestätigte Saisonschluss bleibt auf dem Abholschein.
        Ui.AuditPremium();Hit("Zurück zum Artikel");yield return 0;  // ↳ Direkter Rückweg vor der Abholung.
        Must(saved.SequenceEqual(ValleyStore.Encode(V))&&Ui.Widget<LineEdit>("retail.search").Text==bush.Name,"Keine zweite Bestellung aus der Vorschau");  // ↳ Auch die Suche bleibt erhalten.
        KeyPress(Key.Escape);Desk.Text=previous;yield return 0;  // ↳ Der folgende Prüfhof bekommt die bisherige Schriftgröße.
        GD.Print("OK SAISONPAUSE 3D · Strauch im Saisonschluss, Restbestand, Bestellabend vor dem Herbst, Rückweg und unveränderter Beleg");  // ↳ Nennt nur die geprüften Schritte.
    }  // ↳ Ende der Bedienprobe.
    IEnumerable<int> ShelfSupplyChecks(){  // ↳ Folgt drei gekauften Obstbäumen vom Katalog bis zum vollen Regal.
        var farm=Valley.Create(263);farm.F.Money=2000;  // ↳ Stellt den Testhof vor seinem ersten Fachmarkteinkauf bereit.
        string tree=Valley.Library.Varieties.Keys.First(),name=Valley.RangeGoods[tree].Name;  // ↳ Nutzt einen ganzjährig verkäuflichen Baum mit einem Stück Nachfüllgrenze.
        LoadWorld(farm);Open("");yield return 0;  // ↳ Beginnt auf einem Hof ohne Händlerbuch.
        IEnumerable<int> SelectTree(){  // ↳ Wählt nach dem Laden denselben Artikel über die Suche aus.
            Inspect(V.Market.Id,true);yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Betritt den Katalog über den Dorfplatz.
            if(V.PendingPurchase!=null){Hit("Marktartikel");yield return 0;}  // ↳ Während der Abholung öffnet sich zuerst der bezahlte Beleg.
            var field=Ui.Widget<LineEdit>("retail.search");  // ↳ Verwendet die sichtbare Artikelsuche.
            field.Text=name;field.EmitSignal(LineEdit.SignalName.TextChanged,name);yield return 0;  // ↳ Grenzt auf die benannte Sorte ein.
            Hit("Artikel "+tree);yield return 0;  // ↳ Übernimmt die tatsächlich gewählte Regalposition.
            Ui.Widget<HSlider>("retail.count").Value=3;yield return 0;yield return 0;  // ↳ Vergleicht eine Wunschmenge von drei Stück.
        }  // ↳ Ende der Artikelauswahl.
        foreach(var frame in SelectTree())yield return frame;  // ↳ Wählt den Baum vor dem Kauf.
        Hit("Auf die Liste");yield return 0;  // ↳ Merkt die Menge nur im ungespeicherten Entwurf.
        var before=ValleyStore.Encode(V);  // ↳ Trennt die vorangegangene Artikelsuche von der reinen Vorschau.
        Hit("Lieferplan");yield return 0;Hit("Regal & Nachschub");yield return 0;  // ↳ Öffnet die neue Ansicht über die Lieferanten.
        Must(Ui.ShownShelf==V.PlanShelf(tree,3)&&Ui.ShownShelf is {Available:4,Delivery.Missing:0}&&V.S.Retail==null,"Unbenutzter Fachmarkt vor dem Kauf");  // ↳ Verhindert eine Aktivierung durch Lesen.
        int controls=Ui.AuditPremium();  // ↳ Prüft die Flächen neben dem offenen Warenkorb.
        Hit("Alle Lieferanten");yield return 0;  // ↳ Wechselt innerhalb des Lieferplans zurück.
        Must(Ui.ShownShelf==null&&Ui.HasAction("Lieferant baumschule"),"Lieferanten nach Regalansicht");  // ↳ Verlangt die normale Übersicht.
        Hit("Regal & Nachschub");yield return 0;Hit("Zurück zum Artikel");yield return 0;  // ↳ Kehrt direkt zur Auswahl zurück.
        Must(Ui.Widget<HSlider>("retail.count").Value==3&&Ui.Widget<LineEdit>("retail.search").Text==name&&  // ↳ Prüft den Mengenregler und die bestehende Suche.
            !Ui.Shows("Fachmarkt bezahlen")&&before.SequenceEqual(ValleyStore.Encode(V)),"Unveränderte Liste und Vorschau ohne Buchung");  // ↳ Die Auswahl bleibt kaufbar, die Partie dabei bytegleich.
        Hit("Marktkorb");yield return 0;  // ↳ Der Entwurf bleibt auch nach dem Lieferplan im Warenkorb.
        Must(Ui.HasAction("Fachmarkt bezahlen")&&before.SequenceEqual(ValleyStore.Encode(V)),"Freigabe erst im Warenkorb");  // ↳ Der Reiterwechsel darf weder bestellen noch abbuchen.
        Hit("Fachmarkt bezahlen");yield return 0;  // ↳ Kauft ausdrücklich die drei Bäume aus der Liste.
        Must(V.PendingPurchase?.Lines.Single() is {Units:3} line&&line.Key==tree,"Beleg über drei Bäume");  // ↳ Prüft, dass die ursprüngliche Stückzahl bezahlt wurde.
        Hit("Lieferplan");yield return 0;Hit("Regal & Nachschub");yield return 0;  // ↳ Prüft den noch ausstehenden Auftrag an die Baumschule.
        Must(Ui.ShownShelf is {Available:1,Shortfall:1,Delivery:{Tonight:1,Later:2,OnOrder:0}},"Erste Lieferung reicht nicht");  // ↳ Schließt eine sofortige Auffüllung und einen bereits fahrenden Lieferwagen aus.
        Must(Ui.ShownVisitNote=="Ware in Körben wird erst nach Bezahlung nachbestellt.","Regalhilfe nach dem ersten Kauf");  // ↳ Nach dem bezahlten Beleg ersetzt der Nachschubhinweis die Erklärung des unbenutzten Fachmarkts.
        controls+=Ui.AuditPremium();  // ↳ Prüft den Rückweg bei bezahltem Beleg.
        Must(V.Finish().Ok,"Erste Bestellung");ObserveHof();yield return 0;yield return 0;  // ↳ Lässt die erste Bestellung bei offenem Lieferplan entstehen.
        Must(Ui.ShownShelf is {Delivery:{OnOrder:1,Tonight:1,Later:1}},"Über Nacht aktualisierte Regalansicht");  // ↳ Prüft alle drei Anteile des offenen Bedarfs.
        var saved=Ui.ShownShelf;  // ↳ Hält den sichtbaren Zwischenstand fest.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Lädt mit offener Abholung und bestelltem Nachschub.
        foreach(var frame in SelectTree())yield return frame;  // ↳ Ruft nach dem Laden denselben Artikel erneut auf.
        Hit("Lieferplan");yield return 0;Hit("Regal & Nachschub");yield return 0;  // ↳ Betritt den Vergleich mit derselben Wunschmenge.
        Must(Ui.ShownShelf==saved,"Regal und Anfahrt nach dem Laden");  // ↳ Schließt eine erneute Bestellung durch das Laden aus.
        for(int night=2;night<=5;night++){  // ↳ Verfolgt die verbleibenden Bestellungen und Ankünfte über vier weitere Nächte.
            Must(V.Finish().Ok,"Lieferung der Baumschule");ObserveHof();yield return 0;yield return 0;  // ↳ Lässt den Markt selbst bestellen und bezahlen.
            Must(Ui.ShownShelf==V.PlanShelf(tree,3)&&Ui.ShownShelf.Available==Math.Max(1,night-1),"Regal nach Nacht "+night);  // ↳ Erwartet an den letzten drei Morgen jeweils einen weiteren Baum.
        }  // ↳ Ende der Lieferfolge.
        Must(Ui.ShownShelf is {Available:4,Delivery.Missing:0,Shortfall:null}&&V.PendingPurchase?.Total()==3,"Getrennte Abholung bei vollem Regal");  // ↳ Der bezahlte Beleg liegt weiter an der Ausgabe.
        GD.Print("OK REGAL UND NACHSCHUB 3D · drei Bäume, Bestellung nach einer Nacht, Laden und volles Regal nach fünf Nächten · ",controls," Bedienflächen geprüft");  // ↳ Meldet die vollständige Bedienfolge.
    }  // ↳ Ende der Regalprobe.

    int CheckShelfCounts(){
        int count=0;
        foreach(var bay in V.Hall.Bays){
            var product=Valley.RangeGoods[bay.Product];
            int limit=Valley.Potted(product.Key)||product.Kind==SupplyKind.Obstbäume?4:24;
            int visible=Math.Min(Math.Min(limit,product.Shelf),V.OnDisplay(product.Key));
            Must(World.Centre.Facing(product.Key)==visible,"Regalfach "+product.Key);
            count++;
        }
        Must(count>0,"Keine Regalgruppen");
        return count;
    }

    sealed class LocalNameProbe(TaskCompletionSource<string>? late=null):ILocalInference  // ↳ Liefert zwei Ortsnamen und einen Vornamen ohne echten Modellzugriff.
    {
        public volatile bool Waiting;  // ↳ Erst nach dem Versand darf die Gegenprobe das Ziel oder die Freigabe wechseln.
        public readonly List<string> Requests=[];  // ↳ Der Spielthread prüft die Varianten nach Abschluss der jeweiligen Anfrage.
        public Task<string> Complete(ModelQuery request,CancellationToken cancel){  // ↳ Verwendet dieselbe strukturierte Antwort wie der lokale Dienst.
            cancel.ThrowIfCancellationRequested();Requests.Add(request.Context);  // ↳ Zählt nur tatsächlich ausgelöste Anfragen.
            if(late!=null){Waiting=true;return late.Task;}  // ↳ Der lokale Prüfdienst beantwortet auch bereits abgebrochene Anfragen.
            string answer=Requests.Count switch{1=>"Birkenhain",2=>"Waldbach",_=>"Jette"};  // ↳ Die Vorschau darf den ersten Ortsnamen noch nicht speichern.
            return Task.FromResult("{\"name\":\""+answer+"\"}");  // ↳ Das echte Auslesen und die Namensprüfung bleiben aktiv.
        }
    }
    IEnumerable<int> TownNameChecks(){  // ↳ Bedienprobe für Ort, Wohnplatz, Abbruch und Freigabe.
        phase="Lokale Namensvorschläge";LoadWorld(Valley.NewFarm(263));Open("");  // ↳ Nutzt eine eigene Welt ohne früheren Namensentwurf.
        var rights=new ModulePolicy(Assistance.Analysis,Permission:Authority.Propose);  // ↳ Kein automatisches Entscheidungsrecht.
        Must(V.ConfigureMind("creative",rights).Ok,"Freigabe für Vorschläge");  // ↳ Gibt den Bereich unabhängig vom Gerät frei.
        var homes=V.QuarterHomes().ToArray();string village=V.S.Village;decimal cash=V.F.Money;  // ↳ Hält den tatsächlichen Ausgangszustand fest.
        Ui.DisableNameProbe();yield return 0;Hit("Karte");yield return 0;Hit("Ortsentwicklung");yield return 0;  // ↳ Startet ohne lokales Modell.
        Must(!Ui.HasAction("Namen")&&Ui.HasAction("Ortsbewohner")&&Ui.HasAction("Ortswachstum")&&V.QuarterHomes().SequenceEqual(homes),"Ausgangsnamen ohne Modell");  // ↳ Die reguläre Ortsansicht bleibt nutzbar.
        var dummy=new LocalNameProbe();Ui.UseProbe(dummy,new MachineLoad(0,0));yield return 0;  // ↳ Das freigegebene Prüfgerät hat zunächst zu wenig Speicher.
        Hit("Namen");yield return 0;Hit("Namen vorschlagen");yield return 0;  // ↳ Der Lastschutz muss bereits vor der Modellanfrage greifen.
        Must(dummy.Requests.Count==0&&!Ui.HasAction("Namen übernehmen")&&V.S.Village==village,"Namensprüfung ohne verfügbaren Speicher");  // ↳ Kein Ersatzname bei gesperrtem Dienst.
        var load=new MachineLoad(.1,4096,512,.1);Ui.UseLoad(load);  // ↳ Genügend Reserven für den kontrollierten Aufruf.
        IEnumerable<int> Propose(){  // ↳ Nutzt die sichtbare Taste und den normalen Fenstertakt.
            Hit("Namen vorschlagen");yield return 0;  // ↳ Nur die ausdrückliche Auswahl startet die Anfrage.
            for(int i=0;i<500&&!Ui.HasAction("Namen übernehmen");i++){OS.DelayMsec(2);yield return 0;}  // ↳ Wartet begrenzt auf die Rückkehr zum Spielthread.
            Must(Ui.HasAction("Namen übernehmen"),"Geprüfter Namensvorschlag fehlt");  // ↳ Keine direkte Übergabe am Bedienweg vorbei.
        }
        foreach(int f in Propose())yield return f;  // ↳ Erster Vorschlag für den Ort.
        foreach(int f in Propose())yield return f;  // ↳ Weitere Variante für dasselbe Ziel am selben Tag.
        Must(dummy.Requests.Count==2&&dummy.Requests[0]!=dummy.Requests[1]&&V.S.Village==village,"Andere Variante ohne vorzeitige Übernahme");  // ↳ Derselbe Ort erhält eine geänderte Vorgabe.
        World.Display(V,0,true);  // ↳ Die beiden Vorschläge dürfen das bisherige Schild nicht verändern.
        Must(World.MarketNameSign(V.Market.Id)=="FACHMARKT   ·   "+village.ToUpperInvariant(),"Marktschild vor Übernahme");  // ↳ Liest den bisherigen Schriftzug direkt aus der Szene.
        Hit("Namen übernehmen");yield return 0;Must(V.S.Village=="Waldbach","Bestätigter Ortsname");  // ↳ Übernimmt erst den zweiten Entwurf.
        World.Display(V,0,true);  // ↳ Verwendet dieselbe laufende Welt ohne Laden oder Regalwechsel.
        Must(World.MarketNameSign(V.Market.Id)=="FACHMARKT   ·   WALDBACH","Marktschild nach Übernahme");  // ↳ Nur der letzte Entwurf wird gültig.
        Hit("Personenname");yield return 0;foreach(int f in Propose())yield return f;  // ↳ Die erste Person erhält eine eigene Auswahl.
        Hit("Nächste Person");yield return 0;  // ↳ Verwirft die Vorschau beim Wechsel des Wohnplatzes.
        Must(!Ui.HasAction("Namen übernehmen")&&V.QuarterHomes().SequenceEqual(homes),"Kein fremder Vorschlag auf der nächsten Person");  // ↳ Beide bisherigen Vornamen bleiben unverändert.
        foreach(int f in Propose())yield return f;Hit("Namen übernehmen");yield return 0;  // ↳ Bestätigt einen eigenen Vorschlag nur für die zweite Person.
        Must(V.QuarterHomes()[1].Name=="Jette"&&V.QuarterHomes()[0].Name==homes[0].Name&&V.F.Money==cash,"Nur die ausgewählte Person umbenannt");  // ↳ Prüft die Zielbindung ohne Kosten.
        var saved=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Lädt die bestätigten Namen aus dem regulären Speicherformat.
        Must(saved.S.Village=="Waldbach"&&saved.QuarterHomes().SequenceEqual(V.QuarterHomes()),"Bestätigte Namen nach Laden");  // ↳ Die Zuordnung zu den einzelnen Häusern bleibt erhalten.
        Hit("Ortsname");yield return 0;  // ↳ Die folgenden Abbrüche betreffen den bestätigten Ortsnamen.
        foreach(bool revoke in new[]{false,true}){  // ↳ Eine verzögerte Antwort darf auch nach Rückkehr zum ursprünglichen Ziel nicht erscheinen.
            var late=new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);  // ↳ Der Prüfablauf bestimmt den Zeitpunkt der Antwort.
            var provider=new LocalNameProbe(late);Ui.UseProbe(provider,load);  // ↳ Die normale Warteschlange und alle Rechteprüfungen bleiben aktiv.
            Hit("Namen vorschlagen");yield return 0;  // ↳ Den aktuellen Ort als Ziel der verspäteten Antwort wählen.
            for(int i=0;i<500&&!provider.Waiting;i++){OS.DelayMsec(2);yield return 0;}  // ↳ Erst nach echtem Aufruf des Prüfdienstes fortsetzen.
            Must(provider.Waiting&&Ui.HasAction("Anfrage abbrechen"),"Anfrage vor Ziel- oder Rechtewechsel");  // ↳ Keine Prüfung ohne ausstehenden Auftrag.
            if(revoke){  // ↳ Eine erneute gleichlautende Freigabe darf den alten Auftrag nicht wiederbeleben.
                Must(V.ConfigureMind("creative",rights with{Permission=Authority.Read}).Ok&&V.ConfigureMind("creative",rights).Ok,"Leserecht und erneute Freigabe");  // ↳ Beide Änderungen fallen in dasselbe Bild.
            }else{  // ↳ Ein Wechsel zur Person trennt den Auftrag selbst bei anschließender Rückkehr.
                Hit("Personenname");yield return 0;Hit("Ortsname");  // ↳ Beim Eintreffen stimmt das Ziel wieder mit der ursprünglichen Anfrage überein.
            }  // ↳ Erst jetzt antwortet der Dienst mit einem gültigen freien Namen.
            Must(V.CanName(-1,"Eichenfurt")&&late.TrySetResult("{\"name\":\"Eichenfurt\"}"),"Zulässige verspätete Antwort");  // ↳ Kein Erfolg allein durch ein ungültiges Antwortformat.
            yield return 0;yield return 0;  // ↳ Die Ansicht muss die veraltete Anfrage vollständig verworfen haben.
            Must(Ui.HasAction("Namen vorschlagen")&&!Ui.HasAction("Anfrage abbrechen")&&!Ui.HasAction("Namen übernehmen")&&  // ↳ Die neue Auswahl ist frei von einer alten Bestätigung.
                V.S.Village=="Waldbach"&&V.QuarterHomes().SequenceEqual(saved.QuarterHomes()),"Kein fremder Name nach der Rückkehr");  // ↳ Auch am anderen Ziel bleibt die bestätigte Bezeichnung bestehen.
        }  // ↳ Die folgenden Gegenproben prüfen zusätzlich das tatsächliche Abbruchsignal.
        GD.Print("OK NAMENSRÜCKKEHR · Offene Antwort nach Zielwechsel und erneutem Vorschlagsrecht verworfen");  // ↳ Diese verzögerten Antworten stammen vom Prüfdienst.
        foreach(string reason in new[]{"Anfrage abbrechen","Widerruf","Schließen"}){  // ↳ Unterscheidet Abbruch, Entzug und Fensterwechsel.
            var pending=new AnswerProbe(System.Environment.CurrentManagedThreadId);Ui.UseProbe(pending,load);  // ↳ Hält die echte Verarbeitung vor der Antwort an.
            Hit("Namen vorschlagen");yield return 0;  // ↳ Öffnet eine Anforderung mit noch ausstehender Antwort.
            for(int i=0;i<500&&!pending.Started;i++){OS.DelayMsec(2);yield return 0;}  // ↳ Erst den laufenden Versand abbrechen.
            Must(pending.Started&&Ui.HasAction("Anfrage abbrechen"),"Laufende Anfrage vor "+reason);  // ↳ Prüft den sichtbaren Abbruchweg.
            if(reason=="Widerruf")Must(V.ConfigureMind("creative",new(Assistance.Classic)).Ok,"Widerruf im offenen Fenster");  // ↳ Entzieht die Freigabe des Hofes.
            else if(reason=="Schließen")KeyPress(Key.Escape);else Hit(reason);  // ↳ Schließt das Menü oder bricht nur den Auftrag ab.
            yield return 0;  // ↳ Lässt die Oberfläche den Widerruf auswerten.
            for(int i=0;i<500&&!pending.Stopped;i++){OS.DelayMsec(2);yield return 0;}  // ↳ Die laufende Inferenz muss den Abbruch erhalten.
            Must(pending.Stopped&&V.S.Village=="Waldbach"&&!Ui.HasAction("Namen übernehmen"),"Offene Antwort nach "+reason);  // ↳ Kein später Vorschlag nach Entzug.
            if(reason=="Widerruf"){  // ↳ Schaltet den Bereich für die abschließende Abbruchprobe erneut ein.
                Must(!Ui.HasAction("Namen")&&V.ConfigureMind("creative",rights).Ok,"Verborgener Reiter bei Widerruf");  // ↳ Eine neue Freigabe stellt keine alte Vorschau wieder her.
                yield return 0;Hit("Namen");yield return 0;  // ↳ Öffnet den Reiter ausdrücklich neu.
            }
        }
        Ui.EndProbe();Must(Panel==""&&V.F.Money==cash&&!V.Busy,"Namenswahl ohne Hofauftrag");  // ↳ Schließt den simulierten Dienst vor der nächsten Probe.
        LoadWorld(saved);Open("");yield return 0;  // ↳ Derselbe Spieltag und dieselbe Welt behalten die bestätigten Namen, aber keine offenen Versuche.
        World.Display(V,0,true);  // ↳ Aktualisiert nach dem Laden auch die sichtbaren Beschriftungen.
        Must(World.MarketNameSign(V.Market.Id)=="FACHMARKT   ·   WALDBACH","Marktschild nach Laden");  // ↳ Prüft die Beschriftung unabhängig vom gespeicherten Ortsnamen.
        var resumed=new LocalNameProbe();Ui.UseProbe(resumed,load);yield return 0;  // ↳ Nutzt denselben kontrollierten Aufruf ohne Zugriff auf ein echtes Modell.
        Hit("Karte");yield return 0;Hit("Ortsentwicklung");yield return 0;Hit("Namen");yield return 0;  // ↳ Der neue Besuch beginnt beim Ortsnamen.
        foreach(int f in Propose())yield return f;  // ↳ Vergleicht die erste ungesperrte Anfrage mit der ersten nach dem Laden.
        Must(resumed.Requests.Single()==dummy.Requests[0]&&V.S.Village=="Waldbach","Weder Lastsperre noch Laden überspringt die erste Variante");  // ↳ Der frühere Namensentwurf wurde nicht ungefragt übernommen.
        Open("");Ui.EndProbe();yield return 0;  // ↳ Der zuletzt gespeicherte Ortsname bleibt bestehen.
        GD.Print("OK NAMENSVORSCHLAG · Gerät aus, Lastgrenze, zwei Varianten, Ortsname und Vorname, Laden, Zielwechsel, Abbruch, Widerruf und Schließen");  // ↳ Belegt die Bedienung mit kontrollierter Inferenz.
    }
    IEnumerable<int> TownBoardChecks(){  // ↳ Vergleicht bei neun sichtbaren Häusern den Start im Großdorf mit dem ersten echten Einzug in diese Größenklasse.
        int previous=Desk.Text;Desk.Text=120;  // ↳ Nutzt für beide Wege die große Schrift.
        try{  // ↳ Bewahrt die nachfolgenden Ortsprüfungen vor einem veränderten Schriftprofil.
            foreach(bool grown in new[]{false,true}){  // ↳ Beide Höfe erreichen dieselbe Häuserzahl auf unterschiedlichen Wegen.
                var farm=Valley.NewFarm(grown?151u:3u);string founding=farm.S.Village;  // ↳ Der erste Start hat schon neun Häuser und der zweite erst sechs.
                const string town="Wiesenbrückental",person="Maximilianemilia";  // ↳ Zwei zulässige Namen mit jeweils sechzehn Buchstaben prüfen die nutzbare Breite.
                Must(farm.AcceptName(-1,founding,town)&&farm.AcceptName(0,farm.QuarterHomes()[0].Name,person),"Lange Orts- und Personennamen im Prüfhof");  // ↳ Benutzt die normale Übernahme bereits geprüfter Namen ohne Modellaufruf.
                if(grown){  // ↳ Erreicht das neunte Haus mit realer Nachfrage, ohne das Fortschrittsbuch zu bearbeiten.
                    farm.F.Money=520;  // ↳ Deckt die vier regulär zu bezahlenden Anlagen im isolierten Prüfhof.
                    Must(farm.Build("terrace",new(3,-4),1).Ok&&farm.Build("pond",new(1,2)).Ok,"Terrasse und Teich für das Dorf");  // ↳ Erbringt dreißig Punkte.
                    foreach(int x in new[]{-4,-8}){  // ↳ Ergänzt die fehlenden zwanzig Punkte durch zwei Obstbäume.
                        Must(farm.Build("apple",new(x,1)).Ok,"Baum im Prüfhof");farm.Advance(100);  // ↳ Die Figur pflanzt jeden Baum selbst.
                    }  // ↳ Ende der beiden Pflanzungen.
                    for(int i=0;i<9;i++)Must(farm.Finish().Ok,"Ortsentwicklung bis Tag zehn");  // ↳ Drei vollständige Gruppen ergeben drei neue Häuser.
                }  // ↳ Ende des vorbereiteten Wachstums.
                LoadWorld(ValleyStore.Decode(ValleyStore.Encode(farm)));Open("");yield return 0;  // ↳ Der erste Blick auf das Viertel erfolgt nach dem Laden.
                string origin=grown?"Start 6 · Zuzug 3 · 9. Haus ab Tag 10":"Start 9 · Zuzug 0 · Großdorf ab Start";  // ↳ Leitet die erwartete Zeile unabhängig von der aktuellen Auskunft ab.
                var before=ValleyStore.Encode(V);var entrance=WorldView.Grid(V.Hall.Entrance);  // ↳ Merkt sich den gesamten Hof und das Ziel des Kameraweges.
                bool AtDoor()=>Math.Abs(World.Target.X-entrance.X)<.001f&&Math.Abs(World.Target.Z-entrance.Z)<.001f;  // ↳ Unterscheidet im gedrehten Dorf den Eingang von der Marktmitte.
                Hit("Karte");yield return 0;Hit("Ortsentwicklung");yield return 0;yield return 0;  // ↳ Öffnet den Reiter Wachstum über die Spielkarte.
                var shown=Ui.TownBoard;  // ↳ Hält die erste Anzeige zum Vergleich mit dem Rückweg fest.
                Must(Panel=="settlement"&&shown==(town,"Großdorf · 9 Häuser · 9 Personen",origin,"")&&Ui.TownBoardFits()&&  // ↳ Die aktuelle Größenklasse und der Zeitpunkt müssen zusammen sichtbar bleiben.
                    V.FoundingVillage==founding&&!AtDoor(),"Ortsname und Ursprung der neun Häuser");  // ↳ Ein neuer Ortsname ersetzt den Gründungsnamen im Spielstand nicht.
                Hit("Ortsbewohner");yield return 0;yield return 0;  // ↳ Liest die erste Wohnung mit dem übernommenen Namen.
                Must(Ui.TownBoard==(town,"","",person+" · 1 von 9")&&Ui.TownBoardFits(),"Vorname und Listenplatz");  // ↳ Die frühere Wachstumszeile darf nicht als sichtbarer Bewohner gelten.
                Hit("Zum Fachmarkt");yield return 0;Must(AtDoor()&&Panel=="settlement","Vom Wohnviertel zum Eingang schauen");  // ↳ Nur die Kamera wechselt den Standort.
                Hit("Überblick");yield return 0;Must(!AtDoor(),"Zurück zum Wohnviertel");  // ↳ Bereitet den zweiten, unabhängigen Kamerasprung vor.
                Hit("Karte");yield return 0;Hit("Fachmarkt zeigen");yield return 0;  // ↳ Springt bei offenem Bewohnerfenster über die Karte zum selben Eingang.
                Must(AtDoor()&&Panel=="settlement","Fachmarkt über die Karte zeigen");  // ↳ Die Ortsauskunft bleibt als Rückweg bestehen.
                Hit("Ortswachstum");yield return 0;yield return 0;  // ↳ Kehrt aus der Bewohnerliste zu den Herkunftsdaten zurück.
                Must(Ui.TownBoard==shown&&Ui.TownBoardFits()&&!V.Busy&&before.SequenceEqual(ValleyStore.Encode(V)),"Unveränderter Ursprung ohne Fahrt oder Kauf");  // ↳ Verhindert einen Seiteneffekt der reinen Kamerabedienung.
                KeyPress(Key.Escape);yield return 0;Must(Panel=="","Ortsauskunft schließen");  // ↳ Gibt die Welt vor dem nächsten Wechsel frei.
            }  // ↳ Ende der beiden Vergleichshöfe.
        }finally{Desk.Text=previous;}  // ↳ Stellt die Schriftgröße zuverlässig wieder her.
        GD.Print("OK ORTSTAFEL · neun Häuser von Anfang an oder ab Tag zehn, lange Namen, Bewohner und Karte zum Fachmarkt, Rückkehr bei 120 % Schrift ohne Buchung");  // ↳ Belegt die Anzeige unabhängig vom Kerntest.
    }  // ↳ Ende des Kartenweges.
    IEnumerable<int> WinterQuarterChecks(){  // ↳ Prüft einen vollen Ort an einem Schneetag mit gleichzeitigem Dorfeinkauf.
        phase="Bummel im vollen Viertel";  // ↳ Dieser Besuch soll die Geldbewegungen der vier Käufer nicht verändern.
        int previous=Desk.Text;Desk.Text=120;  // ↳ Die weitere Schaltfläche muss mit großer Schrift erreichbar sein.
        var farm=Valley.NewFarm(3);farm.F.Money=520;  // ↳ Neun Häuser stehen schon am ersten Morgen.
        Must(farm.Build("terrace",new(3,-4),1).Ok&&farm.Build("pond",new(1,2)).Ok,"Hof als Ausflugsziel");  // ↳ Die bewährte Wachstumsvorlage liefert dreißig Punkte.
        foreach(int x in new[]{-4,-8}){  // ↳ Mit beiden Bäumen wächst das Viertel ohne künstliche Handelsbuchung.
            Must(farm.Build("apple",new(x,1)).Ok,"Baum im Prüfhof");farm.Advance(100/Valley.ClockRate);  // ↳ Schließt jeden Pflanzweg tatsächlich ab.
        }  // ↳ Erst danach zählen die Tagesabschlüsse.
        for(int i=0;i<21;i++)Must(farm.Finish().Ok,"Einzug bis zum letzten Wohnplatz");  // ↳ Sieben neue Häuser zu je drei echten Tagen.
        Must(farm.QuarterSize==16&&farm.SaveBasket([new("pea",1)]).Ok,"Volles Viertel und Dorfkunden aktiviert");  // ↳ Die reguläre Einkaufsliste aktiviert die Einkaufstouren der vier Haushalte.
        farm.F.Weather="snow";  // ↳ Der Schneetag prüft die langsameren Wege vor der Halle.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(farm)));Open("");yield return 0;  // ↳ Die Tageswege stammen vollständig aus dem geladenen Hof.
        var snapshot=ValleyStore.Encode(V);decimal cash=V.F.Money,shop=V.VillageTakings,total=V.Buyers.Sum(a=>a.Wallet);  // ↳ Hält alle Gegenkonten vor dem ersten Marktbesuch fest.
        Hit("Karte");yield return 0;Hit("Ortsentwicklung");yield return 0;Hit("Ortsbewohner");yield return 0;  // ↳ Öffnet die gewohnte Bewohneransicht.
        var active=V.QuarterWalks().ToArray();  // ↳ Kopiert den wiederverwendeten Bewegungspuffer vor dem nächsten Zeitschritt.
        Must(active.Length>=2,"Mehrere ausgehende Personen am Morgen");  // ↳ Eine einzelne Person würde keinen Durchlauf der Schnellwahl belegen.
        int selected=0;  // ↳ Die Bewohnerliste beginnt am ersten Haus.
        for(int n=0;n<=active.Length;n++){  // ↳ Prüft auch den Sprung vom letzten zum ersten laufenden Bummel.
            var person=active.FirstOrDefault(w=>w.Home>selected,active[0]);selected=person.Home;  // ↳ Nimmt nur eine tatsächlich laufende oder am Regal wartende Person.
            Hit("Bummel zeigen");yield return 0;yield return 0;  // ↳ Wechselt mit genau einem Klick Anschrift und Kameraziel.
            var trip=V.QuarterOuting(selected)!.Value;  // ↳ Liest die Rückkehr aus der geplanten Weglänge.
            Must(Ui.TownBoard.Person==$"{person.Name} · {selected+1} von 16"&&Ui.QuarterHours==$"Wieder zu Hause gegen {(int)trip.End/60:00}:{(int)trip.End%60:00} Uhr"&&  // ↳ Name und Uhrzeit gehören zum selben Haus.
                Math.Abs(World.Target.X-person.At.X)<.001f&&Math.Abs(World.Target.Z-person.At.Y)<.001f,"Falsche Person beim Bummel");  // ↳ Der Blick gehört zur Person und nicht zur Haustür.
        }  // ↳ Die Kamera bleibt auf dem letzten gewählten Rundgang.
        Ui.AuditPremium();Must(snapshot.SequenceEqual(ValleyStore.Encode(V)),"Bummelauswahl ohne Buchung oder Wegauftrag");  // ↳ Die Übersicht darf den Einkauf nicht vorziehen.
        var copy=ValleyStore.Decode(snapshot);bool together=false,returned=false;  // ↳ Die zweite Welt setzt denselben Besuch nach dem Laden fort.
        while(V.F.Minutes<1438.5){  // ↳ Beobachtet beide Einkaufszeiten bis kurz vor Mitternacht.
            V.Advance(1/Valley.ClockRate);copy.Advance(1/Valley.ClockRate);  // ↳ Beide Uhren gehen um eine Spielminute weiter.
            var walkers=V.QuarterWalks();  // ↳ Die sichtbaren Hausbesitzer sind keine zusätzlichen Käufer.
            Must(walkers.SequenceEqual(copy.QuarterWalks()),"Abweichender Rückweg nach Laden");  // ↳ Prüft auch Position, Blickrichtung und aktuellen Anlass.
            together|=walkers.Count>0&&V.HallGuests.Count>0;  // ↳ Mindestens ein echter Haushaltsbesuch fällt in die Zeit eines Bummels.
            returned|=walkers.Any(w=>w.Purpose=="Auf dem Heimweg");  // ↳ Die Rückkehr gehört zum beobachteten Tagesablauf.
        }  // ↳ Die Händler rechnen nur tatsächlich verkaufte Ware ab.
        yield return 0;yield return 0;  // ↳ Aktualisiert den Schalter ohne Wechsel der gewählten Person.
        decimal paid=V.VillageTakings-shop;  // ↳ Der Umsatz wird gegen die vier Geldbörsen und deren Einträge geprüft.
        Must(together&&returned&&V.QuarterWalks().Count==0&&V.QuarterOuting(selected)==null&&Ui.Locked("Bummel zeigen")&&  // ↳ Spätabends sind alle zurück und kein weiterer Besuch auswählbar.
            Ui.QuarterHours=="Heute kein weiterer Bummel"&&Ui.Locked("Standort zeigen"),"Heimkehr und Nachtruhe im vollen Viertel");  // ↳ Auch die letzte Person lässt keine Geisterposition zurück.
        Must(paid>0&&V.F.Money==cash&&V.Buyers.Count()==4&&total-V.Buyers.Sum(a=>a.Wallet)==paid&&  // ↳ Die sechzehn Spaziergänger erhöhen weder Etat noch Umsatz.
            V.Buyers.Sum(a=>V.BudgetOf(a.Id).Last().Shop)==paid&&V.VillageTakings==copy.VillageTakings,"Nur vier Haushaltskassen beim Einkauf");  // ↳ Der Kauf ist in beiden Welten genau einmal verbucht.
        KeyPress(Key.Escape);Desk.Text=previous;yield return 0;  // ↳ Gibt den üblichen Bedienzustand für den folgenden Hallentest zurück.
        GD.Print("OK WINTERBUMMEL 3D · 16 Wohnplätze, aktive Besuche, Rückkehrzeit, Laden im Schnee, Nachtruhe und vier Haushaltskassen");  // ↳ Der Nachweis verbindet den Kamerablick mit der Gegenbuchung im Fachmarkt.
    }  // ↳ Die nächste Probe beginnt auf einem eigenen Hof.
    IEnumerable<int> QuarterSceneChecks(){  // ↳ Prüft die Ausweisung im Kartenmenü und die zugehörigen Modelle in derselben Spielwelt.
        phase="Wohnviertel und Marktbesucher";  // ↳ Prüft die neue Ortslage abseits der bisherigen Achsen.
        var village=Enumerable.Range(1,128).Select(i=>Valley.NewFarm((uint)i)).First(v=>v.Hall.Shift!=0);  // ↳ Verwendet den ersten tatsächlich versetzten Fachmarkt.
        LoadWorld(village);Open("");yield return 0;  // ↳ Startet ohne frühere Marktbesucher oder geänderte Baugrenzen.
        foreach(var f in MarketMapChecks())yield return f;  // ↳ Kontrolliert die Ortslage auf der Karte vor der Ausweisung.
        var homes=V.QuarterHomes().ToArray();var sites=V.S.Sites.Select(s=>s.Id).ToArray();  // ↳ Merkt sich Wohnadressen und alle echten Grundstücksobjekte.
        int next=V.F.Next;decimal cash=V.F.Money;V.F.Minutes=420;  // ↳ Um sieben Uhr ist die zweite Person auf dem Weg zum Regal.
        const string seed="radish";var offer=V.PlanShelf(seed,1);decimal price=V.ShelfPrice(seed,1);  // ↳ Nimmt vor dem Blick ins Viertel den normalen Artikel des ersten Katalogaufrufs samt Angebot auf.
        var purses=V.S.People.Skip(2).Select(p=>p.Wallet).ToArray();  // ↳ Nur die vier Dorfhaushalte verfügen über eine Einkaufskasse.
        Must(V.S.Retail==null&&purses.Length==4&&offer is {Baskets:0,Cart:0,Available:>0}&&price>0,"Unbenutzter Markt vor dem Rundgang");  // ↳ Ein früherer Kauf oder eine vorhandene Liste würde die Gegenprobe entwerten.
        Hit("Karte");yield return 0;Hit("Ortsentwicklung");yield return 0;  // ↳ Öffnet die Ausweisung über die Karte.
        Must(Panel=="settlement"&&V.Settlement().Zoned==Valley.HomeLimit,"Ausgangslage der Ausweisung");  // ↳ Prüft Menü und verfügbare Plätze.
        KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic=="settlement","Hilfe zur Ortsentwicklung · "+Ui.GuideTopic);  // ↳ F1 erklärt Wohnplätze und Zuzug statt der Dorfanfragen (BP-136.01).
        KeyPress(Key.Escape);yield return 0;Must(!Ui.Explaining&&Panel=="settlement","Ortsentwicklung nach der Hilfe");  // ↳ Escape schließt nur die Hilfe.
        Hit("Wohnplätze sperren");yield return 0;  // ↳ Schlägt den heutigen Bestand als Obergrenze vor.
        Must(V.Settlement().Zoned==Valley.HomeLimit,"Baustopp ohne Bestätigung");  // ↳ Die Vorschau darf den Ortsplan noch nicht verändern.
        Hit("Ausweisung bestätigen");yield return 0;Hit("Ganzes Viertel");yield return 0;  // ↳ Bestätigt den Baustopp und plant die erneute Freigabe.
        Must(V.Settlement().Zoned==homes.Length,"Baugrenze vor erneuter Freigabe");  // ↳ Nur die erste Bestätigung gilt bereits.
        Hit("Ausweisung bestätigen");yield return 0;Hit("Ortsbewohner");yield return 0;  // ↳ Wechselt von der bestätigten Planung zum einzelnen Haus.
        Hit("Haus zeigen");yield return 0;World.Camera(V,0,true);World.Display(V,0,true);  // ↳ Richtet die Spielkamera mit dem echten Bedienelement aus.
        var till=World.Centre.ToLocal(WorldView.Grid(V.Hall.Checkout));  // ↳ Rechnet die Kasse mit der tatsächlichen Modelltransformation zurück.
        Must(Math.Abs(till.X-46.5f)<.001f&&Math.Abs(till.Z-4.5f)<.001f,"Verschobene Kasse im Marktmodell");  // ↳ Der Ortswechsel verschiebt das ganze Gebäude mit dem Kassenplatz.
        var block=World.GetNode<Node3D>("Wohnviertel");int builds=World.QuarterBuilds;  // ↳ Prüft die aufgebauten Häuser direkt im Szenenbaum.
        Must(World.QuarterHouses==homes.Length&&builds>0&&block.GetNode<MeshInstance3D>("Straßen").Mesh!=null,"Häuser und Straßen");  // ↳ Erwartet begehbare Straßen als sichtbares Modell.
        foreach(var home in homes){  // ↳ Gleicht jede einzelne Hausnummer mit dem erzeugten Haus ab.
            var house=block.GetNode<MeshInstance3D>($"Wohnhaus {home.Index+1}");  // ↳ Nutzt die stabile Zuordnung zum Wohnplatz.
            Must(house.Mesh!=null&&house.IsVisibleInTree()&&house.GlobalPosition.DistanceTo(WorldView.Locate(home.Site))<.001f,"Wohnhaus "+home.Name);  // ↳ Prüft Modell und Position auch nach Drehung des Viertels.
        }
        Hit("Nächste Person");yield return 0;Hit("Standort zeigen");yield return 0;  // ↳ Folgt der zweiten Person in die Halle.
        World.Camera(V,0,true);World.Display(V,0,true);var walk=V.QuarterWalks().Single(w=>w.Home==1);  // ↳ Liest die aktuelle Position unabhängig von der Darstellung.
        var point=new Vector3(walk.At.X,.014f,walk.At.Y);  // ↳ Der Fußpunkt liegt knapp über dem Hallenboden.
        Must(walk.Walking&&V.Hall.Indoors(new Cell(Mathf.FloorToInt(point.X),Mathf.FloorToInt(point.Z)))&&World.QuarterCount>0&&  // ↳ Erwartet einen sichtbaren Marktbummel im Innenraum.
            World.QuarterPerson(walk.Home) is {} person&&person.IsVisibleInTree()&&person.Position.DistanceTo(point)<.002f&&  // ↳ Verhindert eine bloße Zählerprüfung oder die Verwechslung mit einem Stammkunden.
            person.Basis.Z.Dot(new Vector3(walk.Facing.X,0,walk.Facing.Y))>.999f&&World.Centre.TillSignal=="FREI","Marktbummel ohne Kassenbelegung");  // ↳ Prüft die Laufrichtung und die freie Kasse.
        KeyPress(Key.Escape);yield return 0;  // ↳ Schließt das Fenster ohne weiteren Auftrag.
        Must(Panel==""&&V.Settlement().Zoned==Valley.HomeLimit&&!V.Busy&&V.F.Next==next&&V.F.Money==cash&&  // ↳ Die Ausweisung kauft keine Gebäude.
            V.QuarterHomes().SequenceEqual(homes)&&V.S.Sites.Select(s=>s.Id).SequenceEqual(sites),"Ausweisung ohne Umbau am Hof");  // ↳ Weder Wohnplätze noch Grundstücke ändern sich vor dem Tagesabschluss.
        Inspect(V.Market.Id,true);yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Wechselt nach dem sichtbaren Rundgang im selben Hof direkt zum Marktangebot.
        var snapshot=ValleyStore.Encode(V);  // ↳ Die anschließende Regalansicht darf auch keine Einkaufsliste anlegen.
        Hit("Lieferplan");yield return 0;Hit("Regal & Nachschub");yield return 0;yield return 0;  // ↳ Prüft die vom Spieler aufgerufene Vorschau ohne eigene Bestellung.
        Must(Ui.ShownShelf==offer&&Ui.ShownVisitNote.Contains("Nachbarn aus dem Viertel bummeln nur")&&  // ↳ Dasselbe Regal bleibt trotz Besuch vollständig verfügbar.
            Ui.ShownVisitNote.Contains("gespeicherten Liste")&&Ui.ShownVisitNote.Contains("vier Dorfhaushalte"),"Bummel und Einkauf vor der ersten Liste unterscheiden");  // ↳ Die Ansicht erklärt getrennt, wer tatsächlich an der Kasse bezahlt.
        Must(V.S.Retail==null&&V.ShelfPrice(seed,1)==price&&V.VillageHeld(seed)==0&&V.VillageBought(seed)==0&&V.VillageTakings==0&&  // ↳ Der Gang durch die Halle erzeugt weder Rabatt noch Kundenkorb, Absatz oder Umsatz.
            V.F.Money==cash&&V.S.People.Skip(2).Select(p=>p.Wallet).SequenceEqual(purses)&&snapshot.SequenceEqual(ValleyStore.Encode(V)),"Marktbummel ohne Preis-, Bestands- oder Geldänderung");  // ↳ Prüft die Beträge aller Zahler und den vollständigen Zustand vor und nach der Vorschau.
        Hit("Zurück zum Artikel");yield return 0;Open("");yield return 0;  // ↳ Schließt den Katalog vor der vorhandenen Nachtprobe.
        GD.Print("OK VIERTELBESUCH · sichtbarer Rundgang vor der ersten Liste, vier Dorfhaushalte, Regal, Preis und Kassen unverändert");  // ↳ Belegt die Trennung zwischen einem Besuch und einem bezahlten Einkauf.
        V.F.Minutes=1439;World.Display(V,0,true);  // ↳ Behält die Kamera am Markt und prüft den letzten Tagesabschnitt.
        Must(World.QuarterCount==0&&World.Centre.Aperture<.05f&&World.QuarterBuilds==builds,"Nachtruhe ohne Neuaufbau");  // ↳ Die Besucher verschwinden und die Wohnhäuser bleiben bestehen.
        GD.Print("OK FACHMARKTLEBEN · Baugrenze, Wohnhäuser, Standort und Blickrichtung beim Marktbummel, freie und besuchte Kasse, Scan und Nachtruhe");  // ↳ Meldet die gemeinsame Probe nach dem echten Einkauf.
    }
    IEnumerable<int> HallChecks(){  // ↳ Definiert HallChecks mit Rückgabetyp IEnumerable<int>
        phase="Wegweiser";  // ↳ Setzt phase auf "Wegweiser"
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        int shelves=CheckShelfCounts();
        if(OS.GetCmdlineUserArgs().Contains("--tal-halle"))GC.Collect();
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;
        Must(CheckShelfCounts()==shelves,"Regale nach dem Laden");
        GD.Print($"OK REGALGRUPPEN · {shelves} Regale mit Bestand und Sichtgrenze vor und nach Laden");
        var axis=WeatherView.DistrictAxis(V.Hall.Turn);  // ↳ Initialisiert axis mit WeatherView.DistrictAxis(V.Hall.Turn)
        var spot=V.Hall.Checkout;  // ↳ Initialisiert spot mit V.Hall.Checkout
        var point=new Vector2(spot.X+.5f,spot.Z+.5f);  // ↳ Initialisiert point mit ein neues Objekt vom Typ Vector2
        Must(point.Dot(axis)==46.5f&&point.Dot(new Vector2(-axis.Y,axis.X))==4.5f+V.Hall.Shift,"Marktdach über Kasse und Regalen");  // ↳ Prüft „Marktdach über Kasse und Regalen“
        Must(CentreView.InAisle(new(55,2,2),new(55,0,-1))&&  // ↳ Prüft „Regalblick unter der Decke, von oben und vor der Lagerwand“
            !CentreView.InAisle(new(55,6,2),new(55,0,-1))&&  // ↳ Ergänzt die Argumente von Must
            !CentreView.InAisle(new(55,2,9),new(55,0,6)),"Regalblick unter der Decke, von oben und vor der Lagerwand");  // ↳ Ergänzt die Argumente von Must
        GD.Print("OK HALLENDACH · Drehung, Regalgasse, Trennwand und Aufsicht");  // ↳ Gibt "OK HALLENDACH · Drehung,… aus
        var before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        Hit("Hilfe");yield return 0;  // ↳ Löst „Hilfe“ im Test aus
        Must(Ui.Explaining&&Frozen&&Ui.GuideTopic=="basics","Erklärung und Pause");  // ↳ Prüft „Erklärung und Pause“
        Hit("Begriffe");yield return 0;  // ↳ Löst „Begriffe“ im Test aus
        var filter=Ui.Widget<LineEdit>("guide.search");  // ↳ Initialisiert filter mit Ui.Widget<LineEdit>("guide.search")
        filter.GrabFocus();filter.Text="Leitfaehigket";filter.EmitSignal(LineEdit.SignalName.TextChanged,filter.Text);yield return 0;  // ↳ Ruft filter.GrabFocus auf
        Must(Ui.Editing&&Ui.HasAction("Begriff Leitfähigkeit EC")&&Frozen,"Fachwort mit Tippfehler");  // ↳ Prüft „Fachwort mit Tippfehler“
        Hit("Begriff Leitfähigkeit EC");yield return 0;Hit("Begriff erklärt");yield return 0;  // ↳ Löst „Begriff Leitfähigkeit EC“ im Test aus
        Must(Ui.GuideTopic=="mixture"&&!Ui.Editing,"Wasserbuch verknüpft");  // ↳ Prüft „Wasserbuch verknüpft“
        Hit("Voriges Thema");yield return 0;  // ↳ Löst „Voriges Thema“ im Test aus
        Hit("Weiterlesen garden");yield return 0;  // ↳ Löst „Weiterlesen garden“ im Test aus
        Hit("Weiterlesen sow");yield return 0;  // ↳ Löst „Weiterlesen sow“ im Test aus
        Must(Ui.GuideTopic=="sow","Querverweise");  // ↳ Prüft „Querverweise“
        Hit("Voriges Thema");yield return 0;  // ↳ Löst „Voriges Thema“ im Test aus
        KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        Must(!Ui.Explaining&&!Frozen&&ValleyStore.Encode(V).SequenceEqual(before),"Schließen verändert den Hof");  // ↳ Prüft „Schließen verändert den Hof“
        Hit("Mehr");yield return 0;Hit("Möglichkeiten");yield return 0;  // ↳ Löst „Mehr“ im Test aus
        Hit("Möglichkeit sow");yield return 0;  // ↳ Löst „Möglichkeit sow“ im Test aus
        Hit("Anleitung öffnen");yield return 0;  // ↳ Löst „Anleitung öffnen“ im Test aus
        Hit("Werkzeug öffnen");yield return 0;  // ↳ Löst „Werkzeug öffnen“ im Test aus
        Must(Tool=="hoe","Fehlendes Beet führt zur Planung");  // ↳ Prüft „Fehlendes Beet führt zur Planung“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Hit("Lernwege");yield return 0;Hit("Lernweg shop");yield return 0;  // ↳ Löst „Lernwege“ im Test aus
        Must(V.Lesson!=null&&!V.Busy,"Freiwilliger Einstieg ohne Auftrag");  // ↳ Prüft „Freiwilliger Einstieg ohne Auftrag“
        Hit("Markthalle");yield return 0;  // ↳ Löst „Markthalle“ im Test aus
        Drain();Ui.LessonTick();yield return 0;Hit("Wagen Handkorb");Ui.LessonTick();yield return 0;  // ↳ Ruft Drain auf
        Must(V.HelpState.Steps["shop"]==2,"echter Lernfortschritt");  // ↳ Prüft „echter Lernfortschritt“
        KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic=="shopping_walk","F1 am Regal");  // ↳ Ruft KeyPress mit Key.F1 auf
        Hit("Thema merken");yield return 0;Hit("Unterstützung");yield return 0;  // ↳ Löst „Thema merken“ im Test aus
        Hit("Experte");yield return 0;Hit("Hilfe schließen");yield return 0;  // ↳ Löst „Experte“ im Test aus
        Must(Panel=="hall"&&V.Cart!=null&&Ui.HasAction("Einpacken")&&!V.HelpState.Tips&&V.HelpState.Stars.Contains("shopping_walk"),"Rückkehr");  // ↳ Prüft „Rückkehr“
        Hit("Einpacken");Drain();Ui.LessonTick();yield return 0;  // ↳ Löst „Einpacken“ im Test aus
        Must(V.Lesson?.Topic=="checkout"&&V.F.Money==32m,"Wagen bis zur Kasse");  // ↳ Prüft „Wagen bis zur Kasse“
        GD.Print("OK HILFE 3D · Kurseinstieg, F1, Zurück, Verweise, Sperrgrund, Handkorb, Hilfeprofil und Rückkehr");  // ↳ Gibt "OK HILFE 3D · Kurseinstieg, F1,… aus
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Hit("Lernwege");yield return 0;Hit("Kurse weiter");yield return 0;Hit("Lernweg finance");yield return 0;  // ↳ Löst „Lernwege“ im Test aus
        Hit("Lernschritt");yield return 0;Hit("Werkzeug öffnen");yield return 0;Ui.LessonTick();  // ↳ Löst „Lernschritt“ im Test aus
        Must(Panel=="ledger"&&V.HelpState.Steps["finance"]==1,"Kreditregeln ansehen");  // ↳ Prüft „Kreditregeln ansehen“
        Hit("Ratenplan");yield return 0;Ui.LessonTick();Hit("Zum Hofbuch");yield return 0;  // ↳ Löst „Ratenplan“ im Test aus
        Hit("Heute Nacht");yield return 0;Ui.LessonTick();  // ↳ Löst „Heute Nacht“ im Test aus
        Must(V.Lesson==null&&V.Bank.Loan==null&&V.F.Money==32&&V.Bank.Rules.Risk==CreditRisk.Off,"kostenfreie Orientierung");  // ↳ Prüft „kostenfreie Orientierung“
        Open("");yield return 0;Hit("Lernschritt");yield return 0;Hit("Lernweg finance");yield return 0;  // ↳ Ruft Open mit "" auf
        KeyPress(Key.F1);yield return 0;Hit("Lernwege");yield return 0;Hit("Schritt überspringen");yield return 0;  // ↳ Ruft KeyPress mit Key.F1 auf
        Hit("Lernweg pausieren");yield return 0;Hit("Hilfe schließen");yield return 0;  // ↳ Löst „Lernweg pausieren“ im Test aus
        Must(V.HelpState.Course==""&&V.HelpState.Progress("finance").Skipped==1&&V.F.Money==32,"Schritt überspringen");  // ↳ Prüft „Schritt überspringen“
        GD.Print("OK ORIENTIERUNG 3D · Begriffssuche mit Tippfehler, Querverweis, Ratenplan, Nachtkosten, Wiederholung, Überspringen und Pause");  // ↳ Gibt "OK ORIENTIERUNG 3D ·… aus
        phase="Einkaufsroute und Aussaat";  // ↳ Setzt phase auf "Einkaufsroute und Aussaat"
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Act(V.Order("hoe",new(0,0)));Drain();  // ↳ Ruft Act auf
        Act(V.SaveBasket([new("compost",1)]));  // ↳ Ruft Act auf
        Crop="pea";Density=0;SwitchTool("sow");yield return 0;  // ↳ Setzt Crop auf "pea"
        Hit("Saatgut nachkaufen");yield return 0;Hit("Alle freien Beete");yield return 0;Hit("Saatliste prüfen");yield return 0;  // ↳ Löst „Saatgut nachkaufen“ im Test aus
        Must(Ui.HasAction("Position pea")&&Ui.HasAction("Position compost")&&V.S.Retail!.List.Count==1,"unverbindlicher Saatentwurf");  // ↳ Prüft „unverbindlicher Saatentwurf“
        Hit("Einkaufsroute");yield return 0;  // ↳ Löst „Einkaufsroute“ im Test aus
        Must(Panel=="hall"&&!V.Busy&&V.S.Retail!.List.Count==2,"gesicherte Liste, kein Fernkauf");  // ↳ Prüft „gesicherte Liste, kein Fernkauf“
        Hit("Zur Wagenstation");Drain();yield return 0;Hit("Wagen Handkorb");yield return 0;  // ↳ Löst „Zur Wagenstation“ im Test aus
        Must(Ui.HasAction("Routenstopp pea")&&Ui.HasAction("Routenstopp compost"),"Weg und Bestandsprüfung");  // ↳ Prüft „Weg und Bestandsprüfung“
        Hit("Routenbudget");yield return 0;  // ↳ Löst „Routenbudget“ im Test aus
        var budget=Ui.Widget<LineEdit>("hall.limit.number");  // ↳ Initialisiert budget mit Ui.Widget<LineEdit>("hall.limit.number")
        void SetLimit(string amount){budget.GrabFocus();budget.Text=amount;budget.EmitSignal(LineEdit.SignalName.TextChanged,amount);}  // ↳ Definiert die lokale Funktion SetLimit
        SetLimit("13,499");yield return 0;Must(!Ui.HasAction("Wagenlimit setzen"),"unzulässige Centbruchteile");  // ↳ Ruft SetLimit mit "13,499" auf
        SetLimit("13.49");yield return 0;Hit("Wagenlimit setzen");yield return 0;  // ↳ Ruft SetLimit mit "13.49" auf
        Must(!Ui.HasAction("Rundgang starten")&&Ui.HasAction("Teileinkauf"),"Teilkauf ausdrücklich prüfen");  // ↳ Prüft „Teilkauf ausdrücklich prüfen“
        Hit("Rest prüfen");yield return 0;  // ↳ Löst „Rest prüfen“ im Test aus
        Must(Ui.HasAction("Artikel vorziehen")&&Ui.HasAction("Restlösung"),"Mengen, Grenze und Reihenfolge");  // ↳ Prüft „Mengen, Grenze und Reihenfolge“
        Hit("Artikel vorziehen");yield return 0;  // ↳ Löst „Artikel vorziehen“ im Test aus
        Must(V.S.Retail!.List[0].Key=="pea"&&V.Cart!.Lines.Count==0&&V.F.Money==32,"Priorität ohne Kauf");  // ↳ Prüft „Priorität ohne Kauf“
        Hit("Rest prüfen");yield return 0;Hit("Rest schließen");yield return 0;  // ↳ Löst „Rest prüfen“ im Test aus
        Hit("Routenbudget");yield return 0;SetLimit("13,50");yield return 0;Hit("Wagenlimit setzen");yield return 0;  // ↳ Löst „Routenbudget“ im Test aus
        Must(V.Cart!.Limit==13.50m&&V.F.Money==32,"keine Abbuchung beim Limit");  // ↳ Prüft „keine Abbuchung beim Limit“
        Hit("Rundgang starten");yield return 0;  // ↳ Löst „Rundgang starten“ im Test aus
        for(int i=0;i<2000&&V.Cart!.Lines.Count==0;i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&V.Cart!.Lines.Count==0
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(V.Cart!.Lines.Count==1&&World.Centre.InTrolley==1,"erster Regalstopp sichtbar");  // ↳ Prüft „erster Regalstopp sichtbar“
        Hit("Rundgang stoppen");Drain();yield return 0;  // ↳ Löst „Rundgang stoppen“ im Test aus
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;Hit("Markthalle");yield return 0;  // ↳ Ruft LoadWorld auf
        Hit("Rundgang starten");Drain();yield return 0;  // ↳ Löst „Rundgang starten“ im Test aus
        Must(V.Cart?.Lines.Count==2&&V.Cart.Limit==13.50m&&V.F.Money==32&&V.Player.At==V.Hall.Checkout,"keine automatische Zahlung");  // ↳ Prüft „keine automatische Zahlung“
        Hit("Zur Kassenprüfung");yield return 0;Hit("An der Kasse bezahlen");yield return 0;  // ↳ Löst „Zur Kassenprüfung“ im Test aus
        Must(V.S.Retail!.List.Count==0&&V.FreeSeed("pea")==0&&V.F.Money==18.50m,"bezahlt und noch nicht verfügbar");  // ↳ Prüft „bezahlt und noch nicht verfügbar“
        Hit("Ab Rampe");Drain();yield return 0;Hit("Wagenposten pea");yield return 0;  // ↳ Löst „Ab Rampe“ im Test aus
        Hit("Nutzung pea");yield return 0;Must(Panel=="seeds"&&Crop=="pea"&&V.FreeSeed("pea")==1,"Beleg zur Aussaat");  // ↳ Löst „Nutzung pea“ im Test aus
        Use(new(0,0),new(0,0));Drain();yield return 0;  // ↳ Ruft Use auf
        Must(V.F.Tiles.Single().Crop=="pea"&&V.FreeSeed("pea")==0,"geplante Saat verwenden");  // ↳ Prüft „geplante Saat verwenden“
        GD.Print("OK LISTE 3D · Beetbedarf, Vorschau, Handkorb, Restliste, Vorrang, zwei Regale, Stopp, Neuladen, Kasse, Abholung und Aussaat vom Beleg");  // ↳ Gibt "OK LISTE 3D · Beetbedarf,… aus
        phase="Fehlende Küche";  // ↳ Setzt phase auf "Fehlende Küche"
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        var jar=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Küche);  // ↳ Initialisiert jar mit Valley.RangeGoods.Values.First(p=>p.Kind=…
        Act(V.SaveBasket([new(jar.Key,1),new("pea",1)]));  // ↳ Ruft Act auf
        Act(V.Order("walk",V.Hall.Service));Drain();Act(V.TakeCart(CartSize.Handkorb));  // ↳ Ruft Act auf
        yield return 0;Hit("Markthalle");yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Rest prüfen");yield return 0;Hit("Restlösung");yield return 0;  // ↳ Löst „Rest prüfen“ im Test aus
        Must(Plan=="kitchen"&&V.Cart!.Lines.Count==0&&V.F.Money==32&&V.S.Retail!.List.Count==2,"Zur Küchenplanung ohne Kauf");  // ↳ Prüft „Zur Küchenplanung ohne Kauf“
        GD.Print("OK REST 3D · fehlende Küche aus der Restliste planen, Einkauf und Guthaben unverändert");  // ↳ Gibt "OK REST 3D · fehlende Küche aus… aus
        phase="Saisonregal und Dorfeinkauf";  // ↳ Setzt phase auf "Saisonregal und Dorfeinkauf"
        {  // ↳ Beginn von HallChecks
            // Die Wünsche der Dorfrunde hängen am ganzen Sortiment. Neue Waren verschieben sie, deshalb nimmt die Probe
            // ab Tal 263 den ersten Winter, in dem ein Haushalt etwas wünscht, das gerade Saison hat.
            Valley winter=null!;  // ↳ Das gefundene Wintertal
            for(uint seed=263;seed<463;seed++){  // ↳ Höchstens 200 Täler wie bei der Suche nach dem Kräuterwunsch
                winter=Valley.Create(seed);winter.F.Options.Length=7;winter.F.Money=500;  // ↳ Kurze Jahreszeiten und genug Geld wie bisher
                while(winter.F.Season<3)Must(winter.Finish().Ok,"Tageswechsel");  // ↳ Spielt bis zum Winter
                var round=winter;  // ↳ Feste Kopie für die Abfrage der Wünsche
                if(Enumerable.Range(0,Valley.VillageShoppingTimes.Length).SelectMany(i=>round.VillageVisit(i).Wanted).Any(round.InSeason))break;  // ↳ Ein Wunsch mit Saison genügt
            }  // ↳ Ende der Suche
            LoadWorld(winter);Open("");yield return 0;  // ↳ Ruft LoadWorld mit winter auf
        }  // ↳ Ende von HallChecks
        {  // ↳ Beginn von HallChecks
            var hall=V.Hall;  // ↳ Initialisiert hall mit V.Hall
            string herb=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Kräuter).Key;  // ↳ Initialisiert herb mit Valley.RangeGoods.Values.First(p=>p.Kind=…
            Hit("Markthalle");yield return 0;  // ↳ Löst „Markthalle“ im Test aus
            for(int i=0;i<1000&&V.Player.At!=hall.Door&&!hall.Indoors(V.Player.At);i++)V.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<1000&&V.Player.At!=hall.Door&&!hall…
            Drain();yield return 0;  // ↳ Ruft Drain auf
            Hit("Wagen Handkorb");yield return 0;  // ↳ Löst „Wagen Handkorb“ im Test aus
            World.Display(V,0,true);  // ↳ Ruft World.Display auf
            Must(V.Cart!=null&&!V.InSeason(herb)&&V.OnShelf(herb)>0&&World.Centre.Facing(herb)==0,"Winterregal leer");  // ↳ Prüft „Winterregal leer“
            PressObject(hall.Bay(herb).Shelf,1.08f);yield return 0;  // ↳ Ruft PressObject auf
            Must(!Ui.HasAction("Einpacken")&&V.ShelfBlock(herb,1).Contains("Frühling")&&V.InCart(herb)==0,"Saisongrund am Regal");  // ↳ Prüft „Saisongrund am Regal“
            string want=Enumerable.Range(0,Valley.VillageShoppingTimes.Length).SelectMany(i=>V.VillageVisit(i).Wanted).First(V.InSeason);  // ↳ Initialisiert want mit Enumerable.Range(0,Valley…
            Must(V.F.Minutes<630,"Dorfeinkauf noch offen");  // ↳ Prüft „Dorfeinkauf noch offen“
            int stocked=V.OnDisplay(want),seen=World.Centre.Facing(want);  // ↳ Legt stocked, seen vom Typ int an
            // The household walks to the rack. The pack leaves the shelf there and is sold only at the till.
            for(int i=0;i<1500&&V.VillageHeld(want)==0&&V.VillageBought(want)==0;i++)V.Advance(.5);  // ↳ Wiederholt den Schritt, solange i<1500&&V.VillageHeld(want)==0&&V…
            World.Display(V,0,true);yield return 0;  // ↳ Ruft World.Display auf
            var shopper=V.S.People[V.HallGuests.Single().Who];  // ↳ Initialisiert shopper mit V.S.People[V.HallGuests.Single().Who]
            Must(V.VillageHeld(want)==1&&V.VillageBought(want)==0&&V.OnDisplay(want)==stocked-1&&  // ↳ Prüft „Dorfkunde nimmt die Packung aus dem Regal“
                World.Centre.Facing(want)<=Math.Min(seen,V.OnDisplay(want))&&World.Actor(shopper).DrawnUnits==1&&  // ↳ Verknüpft die Teilausdrücke mit <=
                World.Actor(shopper).DrawnGood(0)=="pack."+want,"Dorfkunde nimmt die Packung aus dem Regal");  // ↳ Verknüpft die Teilausdrücke mit ==
            decimal purse=shopper.Wallet;  // ↳ Initialisiert purse mit shopper.Wallet
            for(int i=0;i<1500&&V.VillageBought(want)==0;i++)V.Advance(.5);  // ↳ Wiederholt den Schritt, solange i<1500&&V.VillageBought(want)==0
            World.Display(V,0,true);yield return 0;  // ↳ Ruft World.Display auf
            Must(V.VillageBought(want)==1&&V.VillageHeld(want)==0&&V.OnDisplay(want)==stocked-1&&  // ↳ Prüft „Dorfeinkauf an der Kasse bezahlt“
                shopper.Wallet==purse-V.ShelfPrice(want,1)&&V.Whereabouts(shopper)=="Mit Einkauf heim","Dorfeinkauf an der Kasse bezahlt");  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von HallChecks
        {  // ↳ Beginn von HallChecks
            // A household buys one of the two packs this round was planned for. The round drops that rack and goes on.
            // Der Wunsch des ersten Haushalts hängt am ganzen Sortiment. Neue Kulturen verschieben ihn, deshalb sucht die Probe
            // wie die Kernprobe ab Tal 263 das erste Tal, in dem er genau ein Kraut aus der Staudengärtnerei wünscht.
            uint herbs=Enumerable.Range(263,200).Select(n=>(uint)n).First(seed=>  // ↳ Erstes Tal ab 263 mit genau einem Kräuterwunsch
                Valley.Create(seed).VillageVisit(0) is (>=2,[var k])&&Valley.RangeGoods[k].Kind==SupplyKind.Kräuter);  // ↳ Haushalt ab Nummer 2, ein einziger Wunsch aus den Kräutern
            var spring=Valley.Create(herbs);spring.F.Money=1000;  // ↳ Hof mit diesem Wunsch und genug Geld
            string key=spring.VillageVisit(0).Wanted[0];  // ↳ Initialisiert key mit spring.VillageVisit(0).Wanted[0]
            Must(spring.SaveBasket([new(key,2),new("pea",1)]).Ok,"Liste für zwei Regale");  // ↳ Prüft „Liste für zwei Regale“
            LoadWorld(spring);Open("");yield return 0;  // ↳ Ruft LoadWorld mit spring auf
            Act(V.Order("walk",V.Hall.Service));Drain();Act(V.TakeCart(CartSize.Einkaufswagen));  // ↳ Ruft Act auf
            yield return 0;Hit("Markthalle");Drain();yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            Must(V.OnShelf(key)==2&&V.F.Minutes<620&&Ui.HasAction("Routenstopp "+key)&&Ui.HasAction("Routenstopp pea"),"Rundgang mit zwei Regalen");  // ↳ Prüft „Rundgang mit zwei Regalen“
            V.F.Minutes=629.5;  // ↳ Setzt V.F.Minutes auf 629.5
            var rival=V.S.People[V.VillageVisit(0).Household];var rack=V.Hall.Bay(key).Access;  // ↳ Initialisiert rival mit V.S.People[V.VillageVisit(0).Household]
            for(int i=0;i<4000&&!(V.GuestOf(rival.Id)!=null&&Math.Abs(rival.At.X-rack.X)+Math.Abs(rival.At.Z-rack.Z)<=2);i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<4000&&!(V.GuestOf(rival.Id)!=null&&Math…
            yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            Must(V.VillageHeld(key)==0&&V.Whereabouts(rival)=="Zum Regal im Fachmarkt","Haushalt kurz vor dem Regal");  // ↳ Prüft „Haushalt kurz vor dem Regal“
            Hit("Rundgang starten");yield return 0;  // ↳ Löst „Rundgang starten“ im Test aus
            for(int i=0;i<2000&&V.VillageHeld(key)==0;i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&V.VillageHeld(key)==0
            yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            Must(V.VillageHeld(key)==1&&V.Player.Jobs.Count==2&&V.Player.Jobs[0].K=="pea"&&V.Message.Contains("war zuerst am Regal")&&  // ↳ Prüft „Rundgang ohne den genommenen Artikel“
                Ui.HasAction("Rundgang stoppen"),"Rundgang ohne den genommenen Artikel");  // ↳ Ruft Ui.HasAction mit "Rundgang stoppen" auf
            Report(V.Message,false,0);  // ↳ Ruft Report auf
            Must(V.Notices[0] is {Kind:BulletinKind.Market} post&&post.Site==V.Market.Id&&post.Text==V.Message,"Meldung im Marktpostfach");  // ↳ Prüft „Meldung im Marktpostfach“
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Ruft LoadWorld auf
            Drain();yield return 0;  // ↳ Ruft Drain auf
            Must(V.Player.At==V.Hall.Checkout&&V.InCart("pea")==1&&V.InCart(key)==0&&V.OnShelf(key)==1,"Rundgang endet an der Kasse");  // ↳ Prüft „Rundgang endet an der Kasse“
        }  // ↳ Ende von HallChecks
        GD.Print("OK SAISON 3D · Winterregal ohne Kräuter, Saisongrund am Regal, Dorfkunde trägt die Packung sichtbar zur Kasse, Rundgang geht ohne den genommenen Artikel weiter, Meldung im Marktpostfach");  // ↳ Gibt "OK SAISON 3D · Winterregal ohne… aus
        phase="Kunden und Kassenschlange";  // ↳ Setzt phase auf "Kunden und Kassenschlange"
        {  // ↳ Beginn von HallChecks
            var open=Valley.Create(263);open.F.Money=1000;  // ↳ Initialisiert open mit Valley.Create(263)
            Must(open.SaveBasket([new("pea",1)]).Ok,"Liste für die Kasse");  // ↳ Prüft „Liste für die Kasse“
            LoadWorld(open);Open("");yield return 0;  // ↳ Ruft LoadWorld mit open auf
            var hall=V.Hall;  // ↳ Initialisiert hall mit V.Hall
            var (who,wanted)=V.VillageVisit(0);  // ↳ Setzt var (who,wanted) auf V.VillageVisit(0)
            var guest=V.S.People[who];string key=wanted[0];  // ↳ Initialisiert guest mit V.S.People[who]
            Act(V.Order("walk",hall.Service));Drain();Act(V.TakeCart(CartSize.Einkaufswagen));  // ↳ Ruft Act auf
            yield return 0;Hit("Markthalle");yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            PressObject(hall.Bay("pea").Shelf,1.08f);yield return 0;  // ↳ Ruft PressObject auf
            Hit("Einpacken");Drain();yield return 0;  // ↳ Löst „Einpacken“ im Test aus
            Must(V.InCart("pea")==1&&V.F.Minutes<620&&V.HallGuests.Count==0,"Ware im Wagen vor dem Dorfeinkauf");  // ↳ Prüft „Ware im Wagen vor dem Dorfeinkauf“
            V.F.Minutes=629.5;  // ↳ Setzt V.F.Minutes auf 629.5
            // The household arrives at the till with its pack in the basket.
            for(int i=0;i<8000&&V.TillPlace(who)!=0;i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<8000&&V.TillPlace(who)!=0
            PressObject(hall.Counter,.86f);yield return 0;  // ↳ Ruft PressObject auf
            Must(V.TillPlace(who)==0&&guest.At==hall.Checkout&&V.Whereabouts(guest)=="An der Kasse"&&V.Player.At==hall.Bay("pea").Access&&  // ↳ Prüft „Dorfkunde mit Korb an der Kasse“
                World.Outdoors(who)&&World.Actor(guest).DrawnUnits==1&&World.Actor(guest).DrawnGood(0)=="pack."+key&&  // ↳ Ruft World.Outdoors mit who auf
                Ui.TillLineNote().StartsWith(guest.Name+" bezahlt gerade")&&Ui.HasAction("Kassenweg"),"Dorfkunde mit Korb an der Kasse");  // ↳ Ruft Ui.TillLineNote().StartsWith auf
            // The farm joins the line behind the customer and sees its place.
            Hit("Kassenweg");yield return 0;  // ↳ Löst „Kassenweg“ im Test aus
            for(int i=0;i<2000&&V.TillPlace(0)<0;i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&V.TillPlace(0)<0
            yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            Must(V.TillPlace(0)==1&&V.Player.At==hall.Queue(1)&&V.Busy&&V.Message.StartsWith("Kasse besetzt · "+guest.Name)&&  // ↳ Prüft „Platz in der Schlange“
                Ui.TillLineNote().StartsWith("Platz 2 in der Schlange · "+guest.Name)&&Ui.HasAction("Schlange verlassen")&&  // ↳ Ruft Ui.TillLineNote().StartsWith auf
                !Ui.HasAction("An der Kasse bezahlen")&&!Ui.HasAction("Kassenweg"),"Platz in der Schlange");  // ↳ Ergänzt die Argumente von Must
            Report(V.Message,false,0);  // ↳ Ruft Report auf
            Must(V.Notices[0] is {Kind:BulletinKind.Market} queued&&queued.Text==V.Message,"Wartemeldung im Marktpostfach");  // ↳ Prüft „Wartemeldung im Marktpostfach“
            // The trolley waits beside the line, on free floor and clear of the customer ahead.
            World.Display(V,0,true);  // ↳ Ruft World.Display auf
            Must(V.GuestOf(who) is {Paying:true,Served:>0,Basket.Count:>0}&&World.Centre.TillSignal=="SCAN","Kassenscan vor dem wartenden Hof");  // ↳ Prüft den Scan bei echter Bedienung mit Ware.
            var trolley=World.Centre.TrolleyAt;  // ↳ Initialisiert trolley mit World.Centre.TrolleyAt
            Must(V.Map.Free(new(Mathf.FloorToInt(trolley.X),Mathf.FloorToInt(trolley.Z)))&&  // ↳ Prüft „Einkaufswagen neben der Schlange“
                new Vector2(trolley.X,trolley.Z).DistanceTo(new((float)guest.X,(float)guest.Z))>.95f&&  // ↳ Verknüpft die Teilausdrücke mit >
                new Vector2(trolley.X,trolley.Z).DistanceTo(new((float)V.Player.X,(float)V.Player.Z))<.8f,"Einkaufswagen neben der Schlange");  // ↳ Verknüpft die Teilausdrücke mit <
            Hit("Schlange verlassen");yield return 0;  // ↳ Löst „Schlange verlassen“ im Test aus
            Must(!V.Busy&&V.InCart("pea")==1&&V.TillPlace(0)<0&&V.TillLine.Single()==who&&Ui.HasAction("Kassenweg")&&  // ↳ Prüft „Schlange verlassen“
                !Ui.HasAction("Schlange verlassen"),"Schlange verlassen");  // ↳ Ergänzt die Argumente von Must
            // Back in line. The stored game resumes in the line, the farm moves up and pays after the customer.
            Hit("Kassenweg");yield return 0;  // ↳ Löst „Kassenweg“ im Test aus
            for(int i=0;i<2000&&V.TillPlace(0)<0;i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&V.TillPlace(0)<0
            Must(V.TillPlace(0)==1&&V.VillageBought(key)==0,"wieder angestellt");  // ↳ Prüft „wieder angestellt“
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Ruft LoadWorld auf
            guest=V.S.People[who];  // ↳ Setzt guest auf V.S.People[who]
            Hit("Markthalle");yield return 0;  // ↳ Löst „Markthalle“ im Test aus
            Must(V.TillPlace(0)==1&&Ui.HasAction("Rundgang stoppen")&&Ui.TillLineNote().StartsWith("Platz 2 in der Schlange"),"Schlange nach dem Laden");  // ↳ Prüft „Schlange nach dem Laden“
            decimal purse=guest.Wallet;  // ↳ Initialisiert purse mit guest.Wallet
            Drain();yield return 0;  // ↳ Ruft Drain auf
            Must(V.Player.At==hall.Checkout&&V.TillPlace(0)==0&&V.VillageBought(key)==1&&guest.Wallet==purse-V.ShelfPrice(key,1)&&  // ↳ Prüft „Aufrücken zur Kasse“
                Ui.HasAction("Zur Kassenprüfung"),"Aufrücken zur Kasse");  // ↳ Ruft Ui.HasAction mit "Zur Kassenprüfung" auf
            Hit("Zur Kassenprüfung");yield return 0;Hit("An der Kasse bezahlen");yield return 0;  // ↳ Löst „Zur Kassenprüfung“ im Test aus
            Must(V.PendingPurchase!=null&&V.Cart==null&&V.TillLine.Count==0,"Hof bezahlt nach dem Dorfkunden");  // ↳ Prüft „Hof bezahlt nach dem Dorfkunden“
            // The glass doors open for the customer on the way out. The farm stays at the till, out of their reach.
            bool AtDoor()=>hall.Local(guest.At) is {X:43,Z:1 or 2};  // ↳ Definiert die lokale Funktion AtDoor
            for(int i=0;i<2000&&!AtDoor();i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&!AtDoor()
            World.Display(V,0,true);yield return 0;  // ↳ Ruft World.Display auf
            Must(World.Centre.TillSignal=="BESUCH","Kassenbesuch nach dem Bezahlen");  // ↳ Die Figur bleibt an der Kasse, der Scan ist beendet.
            Must(AtDoor()&&V.Player.At==hall.Checkout&&World.Centre.Aperture>.95f&&World.Actor(guest).DrawnUnits==1&&  // ↳ Prüft „Schiebetür öffnet für den Dorfkunden“
                V.Whereabouts(guest)=="Mit Einkauf heim","Schiebetür öffnet für den Dorfkunden");  // ↳ Verknüpft die Teilausdrücke mit ==
            for(int i=0;i<6000&&V.GuestOf(who)!=null;i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<6000&&V.GuestOf(who)!=null
            World.Display(V,0,true);  // ↳ Ruft World.Display auf
            bool entering=V.QuarterWalks().Any(w=>World.Centre.AtEntrance(new(w.At.X,.014f,w.At.Y)));  // ↳ Ein anderer Spaziergänger kann die Schiebetür weiterhin offen halten.
            Must(V.Indoors(guest)&&!World.Outdoors(who)&&V.HallGuests.Count==0&&(entering?World.Centre.Aperture>.95f:World.Centre.Aperture<.05f),"Dorfkunde mit Einkauf zu Hause");  // ↳ Prüft „Dorfkunde mit Einkauf zu Hause“
        }  // ↳ Ende von HallChecks
        GD.Print("OK KASSE 3D · Schiebetür für Dorfkunden, Korb mit Packung, Kunde an der Kasse, Anstellen, Platz in der Schlange, Wagen neben der Reihe, Verlassen, Laden in der Schlange, Aufrücken und Bezahlen");  // ↳ Gibt "OK KASSE 3D · Schiebetür für… aus
        foreach(int frame in TownNameChecks())yield return frame;  // ↳ Trennt die Namensprobe vom unveränderten Marktbesuch.
        foreach(int frame in TownBoardChecks())yield return frame;  // ↳ Prüft die sichtbare Ortsherkunft nach dem Namenstest auf getrennten Höfen.
        foreach(int frame in WinterQuarterChecks())yield return frame;  // ↳ Prüft die erreichbare Bewohnerwahl vor den übrigen Ortswegen.
        foreach(int frame in QuarterSceneChecks())yield return frame;  // ↳ Ergänzt die echte Warteschlange um Besucher ohne eigenen Kauf.
        phase="Lieferplan und Lieferzeiten";  // ↳ Setzt phase auf "Lieferplan und Lieferzeiten"
        {  // ↳ Beginn von HallChecks
            // Summer, three days before the building supplier runs short.
            var farm=Valley.Create(263);farm.F.Options.Length=7;farm.F.Money=2000;  // ↳ Initialisiert farm mit Valley.Create(263)
            var early=farm.ShortageOfSeason(1)!;  // ↳ Initialisiert early mit farm.ShortageOfSeason(1)!
            while(farm.F.Day<early.From-3)Must(farm.Finish().Ok,"Tageswechsel");  // ↳ Wiederholt den Block, solange farm.F.Day<early.From-3
            LoadWorld(farm);Open("");yield return 0;  // ↳ Ruft LoadWorld mit farm auf
        }  // ↳ Ende von HallChecks
        {  // ↳ Beginn von HallChecks
            var hole=V.ShortageAhead!;  // ↳ Initialisiert hole mit V.ShortageAhead!
            string tree=Valley.Library.Varieties.Keys.First(),treeName=Valley.RangeGoods[tree].Name;  // ↳ Legt tree, treeName vom Typ string an
            Inspect(V.Market.Id,true);yield return 0;  // ↳ Ruft Inspect auf
            Hit("Fachmarkt");yield return 0;  // ↳ Löst „Fachmarkt“ im Test aus
            var find=Ui.Widget<LineEdit>("retail.search");  // ↳ Initialisiert find mit Ui.Widget<LineEdit>("retail.search")
            find.Text=treeName;find.EmitSignal(LineEdit.SignalName.TextChanged,treeName);yield return 0;  // ↳ Setzt find.Text auf treeName
            Hit("Artikel "+tree);yield return 0;Hit("Auf die Liste");yield return 0;  // ↳ Ruft Hit mit "Artikel "+tree auf
            var untouched=ValleyStore.Encode(V);  // ↳ Initialisiert untouched mit ValleyStore.Encode(V)
            Hit("Lieferplan");yield return 0;  // ↳ Löst „Lieferplan“ im Test aus
            var board=Ui.SupplyBoardLines();  // ↳ Initialisiert board mit Ui.SupplyBoardLines()
            Must(Valley.Suppliers.All(s=>Ui.HasAction("Lieferant "+s.Key))&&!Ui.HasAction("Artikel "+tree)&&board.Length==7&&  // ↳ Prüft „Lieferplan ohne Bestellung“
                board.All(l=>l.EndsWith("Regale voll",StringComparison.Ordinal))&&  // ↳ Ruft board.All auf
                board[0]=="Saatguthaus · Saatgut, Großpackungen · liefert über Nacht · Regale voll"&&  // ↳ Verknüpft die Teilausdrücke mit ==
                board[3]=="Baustoffhandel · Bauteile · liefert in 2 Tagen · Regale voll"&&  // ↳ Verknüpft die Teilausdrücke mit ==
                Ui.SupplyBoardRoad().StartsWith("Nichts unterwegs",StringComparison.Ordinal)&&  // ↳ Ruft StartsWith auf
                ValleyStore.Encode(V).SequenceEqual(untouched),"Lieferplan ohne Bestellung");  // ↳ Ruft SequenceEqual mit untouched auf
            // A row of the board opens the department of that supplier in the catalogue.
            Hit("Lieferant bau");yield return 0;  // ↳ Löst „Lieferant bau“ im Test aus
            find=Ui.Widget<LineEdit>("retail.search");  // ↳ Setzt find auf Ui.Widget<LineEdit>("retail.search")
            find.Text="Leuchtenbausatz";find.EmitSignal(LineEdit.SignalName.TextChanged,find.Text);yield return 0;  // ↳ Setzt find.Text auf "Leuchtenbausatz"
            Must(Ui.HasAction("Artikel lamp")&&!Ui.HasAction("Lieferant bau")&&!Ui.HasAction("Artikel "+tree),"Abteilung aus dem Lieferplan");  // ↳ Prüft „Abteilung aus dem Lieferplan“
            Hit("Artikel lamp");yield return 0;Hit("Auf die Liste");yield return 0;  // ↳ Löst „Artikel lamp“ im Test aus
            Must(V.SupplyLine("lamp")=="Baustoffhandel · liefert in 2 Tagen"&&V.SupplyLine(tree)=="Baumschule · liefert in 3 Tagen","Lieferant am Artikel");  // ↳ Prüft „Lieferant am Artikel“
            Hit("Marktkorb");yield return 0;  // ↳ Bestätigt beide ausgewählten Artikel am gemeinsamen Beleg.
            Hit("Fachmarkt bezahlen");yield return 0;  // ↳ Löst „Fachmarkt bezahlen“ im Test aus
            Must(V.OnShelf("lamp")==11&&V.OnShelf(tree)==3&&V.SupplyLine("lamp")=="Nachschub übermorgen · 1 Stück"&&  // ↳ Prüft „Lieferzeit am Artikel“
                V.SupplyLine(tree)=="Nachschub in 3 Tagen · 1 Stück"&&V.SupplyLine("pea")=="Saatguthaus · liefert über Nacht","Lieferzeit am Artikel");  // ↳ Verknüpft die Teilausdrücke mit ==
            Hit("Abholung starten");Drain();yield return 0;  // ↳ Löst „Abholung starten“ im Test aus
            Must(V.PendingPurchase==null&&V.InStore("lamp")==1,"Ware am Hof");  // ↳ Prüft „Ware am Hof“
            // The next morning the mailbox announces the shortage two days ahead.
            Must(V.Finish().Ok,"Tageswechsel");ObserveHof();yield return 0;  // ↳ Prüft „Tageswechsel“
            Must(V.F.Day==hole.From-2&&V.Notices.First(n=>n.Kind==BulletinKind.Market) is {} post&&post.Site==V.Market.Id&&post.Text==V.SupplyNews()&&  // ↳ Prüft „Ankündigung im Marktpostfach“
                post.Text.StartsWith($"Lieferengpass von Tag {hole.From} bis Tag {hole.Until} · Der Baustoffhandel (Bauteile) liefert dann nicht.",StringComparison.Ordinal),"Ankündigung im Marktpostfach");  // ↳ Ruft post.Text.StartsWith auf
            Open("");yield return 0;  // ↳ Ruft Open mit "" auf
            Inspect(V.Market.Id,true);yield return 0;  // ↳ Ruft Inspect auf
            Hit("Fachmarkt");yield return 0;Hit("Lieferplan");yield return 0;  // ↳ Löst „Fachmarkt“ im Test aus
            board=Ui.SupplyBoardLines();  // ↳ Setzt board auf Ui.SupplyBoardLines()
            Must(board[3]==$"Baustoffhandel · Bauteile · Engpass ab Tag {hole.From} · morgen früh   ·   1 unterwegs"&&  // ↳ Prüft „Bestellungen im Lieferplan“
                board[5]=="Baumschule · Obstbäume, Gehölze, Sträucher · liefert in 3 Tagen · übermorgen   ·   1 unterwegs"&&  // ↳ Verknüpft die Teilausdrücke mit ==
                Ui.SupplyBoardRoad()==$"morgen früh: 1 × Leuchtenbausatz     ·     übermorgen: 1 × {treeName}","Bestellungen im Lieferplan");  // ↳ Verknüpft die Teilausdrücke mit ==
            // At the rack the panel says when the missing pack arrives.
            Open("");yield return 0;  // ↳ Ruft Open mit "" auf
            Hit("Markthalle");yield return 0;  // ↳ Löst „Markthalle“ im Test aus
            for(int i=0;i<1000&&V.Player.At!=V.Hall.Door&&!V.Hall.Indoors(V.Player.At);i++)V.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<1000&&V.Player.At!=V.Hall.Door&&!V.Hall…
            Drain();yield return 0;  // ↳ Ruft Drain auf
            Hit("Wagen Handkorb");yield return 0;  // ↳ Löst „Wagen Handkorb“ im Test aus
            World.Display(V,0,true);  // ↳ Ruft World.Display auf
            PressObject(V.Hall.Bay("lamp").Shelf,1.08f);yield return 0;  // ↳ Ruft PressObject auf
            Must(Ui.HasAction("Einpacken")&&Ui.RackStatus()=="Im Wagen 0 · am Hof 1. Nachschub morgen früh · 1 Stück.","Nachschub am Regal");  // ↳ Prüft „Nachschub am Regal“
        }  // ↳ Ende von HallChecks
        GD.Print("OK LIEFERPLAN 3D · sieben Lieferanten, Abteilung aus dem Lieferplan, Lieferzeit am Artikel, Bestellung unterwegs, Ankündigung des Engpasses im Marktpostfach, Nachschub am Regal");  // ↳ Gibt "OK LIEFERPLAN 3D · sieben… aus
        phase="Angebote der Lieferanten";  // ↳ Setzt phase auf "Angebote der Lieferanten"
        {  // ↳ Beginn von HallChecks
            // The eve of the first offer days of the farm supplier, in a valley with short seasons.
            var farm=Valley.Create(263);farm.F.Options.Length=7;farm.F.Money=2000;  // ↳ Initialisiert farm mit Valley.Create(263)
            var first=Enumerable.Range(1,12).Select(farm.OfferOfWindow).First(o=>o is {Supplier.Key:"land"})!;  // ↳ Initialisiert first mit Enumerable.Range(1,12).Select(farm…
            while(farm.F.Day<first.From-1)Must(farm.Finish().Ok,"Tageswechsel");  // ↳ Wiederholt den Block, solange farm.F.Day<first.From-1
            LoadWorld(farm);Open("");ObserveHof();yield return 0;  // ↳ Ruft LoadWorld mit farm auf
        }  // ↳ Ende von HallChecks
        {  // ↳ Beginn von HallChecks
            var days=V.BargainsAhead.Single();  // ↳ Initialisiert days mit den eindeutigen Treffer aus V.BargainsAhead
            decimal list=V.ListPrice("compost",1),today=Euro.Round(list*(100-days.Percent)/100);  // ↳ Legt list, today vom Typ decimal an
            string until=$"Angebot bis Tag {days.Until}",tag=$"−{days.Percent} %";  // ↳ Legt until, tag vom Typ string an
            Inspect(V.Market.Id,true);yield return 0;  // ↳ Ruft Inspect auf
            Hit("Fachmarkt");yield return 0;Hit("Lieferplan");yield return 0;  // ↳ Löst „Fachmarkt“ im Test aus
            Must(Ui.SupplyBoardOffers()==$"Ab morgen · Landhandel · {days.Percent} % auf Garten, Tierbedarf"&&  // ↳ Prüft „Angebot am Vortag im Lieferplan“
                Ui.SupplyBoardLines()[1].StartsWith("Landhandel · Garten, Tierbedarf · Angebot ab morgen · ",StringComparison.Ordinal)&&  // ↳ Ruft StartsWith auf
                Ui.OfferPills.Count==0,"Angebot am Vortag im Lieferplan");  // ↳ Verknüpft die Teilausdrücke mit ==
            Hit("Lieferant land");yield return 0;  // ↳ Löst „Lieferant land“ im Test aus
            Hit("Artikel compost");yield return 0;  // ↳ Löst „Artikel compost“ im Test aus
            Ui.Widget<HSlider>("retail.count").Value=2;yield return 0;Hit("Auf die Liste");yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("retail… auf 2
            // A saved list opens the ledger of the farm: from then on the mailbox reports offers.
            Hit("Liste speichern");yield return 0;  // ↳ Löst „Liste speichern“ im Test aus
            Hit("Marktkorb");yield return 0;  // ↳ Prüft den Listenpreis vor dem Beginn der Aktion im Warenkorb.
            Must(Ui.OfferPills.Count==0&&V.ShelfPrice("compost",2)==list*2&&Ui.HasAction("Fachmarkt bezahlen"),"Listenpreis am Vortag");  // ↳ Prüft „Listenpreis am Vortag“
            Hit("Marktartikel");yield return 0;  // ↳ Zeigt wieder Trefferliste und Artikelkarte für den Tageswechsel.
            // The catalogue stays open over midnight: the tags appear and the quote follows the new price.
            Must(V.Finish().Ok,"Tageswechsel");ObserveHof();yield return 0;yield return 0;  // ↳ Prüft „Tageswechsel“
            Must(V.F.Day==days.From&&Panel=="shop"&&V.Notices.First(n=>n.Path=="supplies") is {} post&&post.Kind==BulletinKind.Market&&post.Site==V.Market.Id&&  // ↳ Prüft „Angebot im Marktpostfach“
                post.Text==$"{until} · Der Landhandel gibt {days.Percent} % auf Garten, Tierbedarf.","Angebot im Marktpostfach");  // ↳ Verknüpft die Teilausdrücke mit ==
            Must(Ui.OfferPills.SequenceEqual([tag,$"{tag}   ·   {until}"])&&V.ShelfPrice("compost",2)==today*2&&today<list,"Angebot im Katalog");  // ↳ Prüft „Angebot im Katalog“
            decimal money=V.F.Money;  // ↳ Initialisiert money mit V.F.Money
            Hit("Marktkorb");yield return 0;  // ↳ Öffnet den Beleg nach der Preisänderung.
            Hit("Fachmarkt bezahlen");yield return 0;  // ↳ Löst „Fachmarkt bezahlen“ im Test aus
            Must(V.F.Money==money-today*2&&V.PendingPurchase is {} paid&&paid.Lines.Single().Price==today*2,"Kauf zum Angebotspreis");  // ↳ Prüft „Kauf zum Angebotspreis“
            Hit("Abholung starten");Drain();yield return 0;  // ↳ Löst „Abholung starten“ im Test aus
            Must(V.PendingPurchase==null&&V.InStore("compost")==2,"Ware am Hof");  // ↳ Prüft „Ware am Hof“
            // The search finds what is reduced today, the order "Angebote" puts it first in the whole range.
            Inspect(V.Market.Id,true);yield return 0;  // ↳ Ruft Inspect auf
            Hit("Fachmarkt");yield return 0;  // ↳ Löst „Fachmarkt“ im Test aus
            var find=Ui.Widget<LineEdit>("retail.search");  // ↳ Initialisiert find mit Ui.Widget<LineEdit>("retail.search")
            find.Text="Angebot";find.EmitSignal(LineEdit.SignalName.TextChanged,find.Text);yield return 0;  // ↳ Setzt find.Text auf "Angebot"
            Must(Ui.HasAction("Artikel compost")&&Ui.HasAction("Artikel wheat")&&!Ui.HasAction("Artikel radish")&&Ui.OfferPills.Count(t=>t==tag)==2,"Suche nach Angeboten");  // ↳ Prüft „Suche nach Angeboten“
            find.Text="";find.EmitSignal(LineEdit.SignalName.TextChanged,find.Text);yield return 0;  // ↳ Setzt find.Text auf ""
            Must(Ui.HasAction("Artikel radish")||!Ui.HasAction("Artikel compost"),"Suche geleert");  // ↳ Prüft „Suche geleert“
            var sort=Ui.Widget<OptionButton>("retail.order");  // ↳ Initialisiert sort mit Ui.Widget<OptionButton>("retail.order")
            sort.Select(5);sort.EmitSignal(OptionButton.SignalName.ItemSelected,5L);yield return 0;yield return 0;  // ↳ Ruft sort.Select mit 5 auf
            Must(Ui.HasAction("Artikel compost")&&Ui.HasAction("Artikel wheat")&&Ui.OfferPills.Count(t=>t==tag)==2,"Angebote zuerst");  // ↳ Prüft „Angebote zuerst“
            Hit("Lieferplan");yield return 0;  // ↳ Löst „Lieferplan“ im Test aus
            Must(Ui.SupplyBoardOffers()==$"Landhandel · {days.Percent} % auf Garten, Tierbedarf · bis Tag {days.Until}"&&  // ↳ Prüft „Angebot im Lieferplan“
                Ui.SupplyBoardLines()[1].StartsWith($"Landhandel · Garten, Tierbedarf · Angebot {days.Percent} % · ",StringComparison.Ordinal),"Angebot im Lieferplan");  // ↳ Ruft StartsWith auf
            // At the rack the price line names the end of the offer, the shelf label the reduction.
            Open("");yield return 0;  // ↳ Ruft Open mit "" auf
            Hit("Markthalle");yield return 0;  // ↳ Löst „Markthalle“ im Test aus
            for(int i=0;i<1000&&V.Player.At!=V.Hall.Door&&!V.Hall.Indoors(V.Player.At);i++)V.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<1000&&V.Player.At!=V.Hall.Door&&!V.Hall…
            Drain();yield return 0;  // ↳ Ruft Drain auf
            Hit("Wagen Handkorb");yield return 0;  // ↳ Löst „Wagen Handkorb“ im Test aus
            World.Display(V,0,true);  // ↳ Ruft World.Display auf
            PressObject(V.Hall.Bay("compost").Shelf,1.08f);yield return 0;  // ↳ Ruft PressObject auf
            Must(Ui.HasAction("Einpacken")&&Ui.RackPrice()==$"{until}   ·   {Euro.Show(today)} statt {Euro.Show(list)}"&&  // ↳ Prüft „Angebot am Regal“
                World.Centre.ShelfLabel("Kompost")==$"Kompost  {tag}\n{Euro.Show(today)}  ·  {V.OnDisplay("compost")} Stk.","Angebot am Regal");  // ↳ Verknüpft die Teilausdrücke mit ==
            Hit("Einpacken");Drain();yield return 0;  // ↳ Löst „Einpacken“ im Test aus
            PressObject(V.Hall.Counter,.86f);yield return 0;  // ↳ Ruft PressObject auf
            Hit("Kassenweg");Drain();yield return 0;  // ↳ Löst „Kassenweg“ im Test aus
            money=V.F.Money;  // ↳ Setzt money auf V.F.Money
            Hit("An der Kasse bezahlen");yield return 0;  // ↳ Löst „An der Kasse bezahlen“ im Test aus
            Must(V.F.Money==money-today&&V.S.Retail!.LastSlip is {} slip&&slip.Lines.Single().Price==today&&V.F.Day==days.From,"Kasse zum Angebotspreis");  // ↳ Prüft „Kasse zum Angebotspreis“
            GD.Print($"OK ANGEBOT 3D · Vortag im Lieferplan, Meldung im Marktpostfach, Katalog über Mitternacht mit {tag}, Kauf zu {Euro.Show(today*2)} statt {Euro.Show(list*2)}, Suche und Sortierung nach Angeboten, Preiszeile und Preisschild am Regal, Kasse zu {Euro.Show(today)}");  // ↳ Gibt $"OK ANGEBOT 3D · Vortag im… aus
        }  // ↳ Ende von HallChecks
        phase="Vorbestellung beim Lieferanten";  // ↳ Setzt phase auf "Vorbestellung beim Lieferanten"
        {  // ↳ Beginn von HallChecks
            // Thirty packs of pea seed are more than the rack holds. Ordered in the catalogue, paid and collected the next morning.
            var farm=Valley.Create(263);farm.F.Money=500;farm.S.Barrow=true;  // ↳ Initialisiert farm mit Valley.Create(263)
            LoadWorld(farm);Open("");ObserveHof();yield return 0;  // ↳ Ruft LoadWorld mit farm auf
            string peaName=Valley.RangeGoods["pea"].Name;  // ↳ Initialisiert peaName mit Valley.RangeGoods["pea"].Name
            string shrub=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Sträucher).Key,shrubName=Valley.RangeGoods[shrub].Name;  // ↳ Legt shrub, shrubName vom Typ string an
            int day=V.F.Day;  // ↳ Initialisiert day mit V.F.Day
            Inspect(V.Market.Id,true);yield return 0;  // ↳ Ruft Inspect auf
            Hit("Fachmarkt");yield return 0;  // ↳ Löst „Fachmarkt“ im Test aus
            var look=Ui.Widget<LineEdit>("retail.search");  // ↳ Initialisiert look mit Ui.Widget<LineEdit>("retail.search")
            look.Text=peaName;look.EmitSignal(LineEdit.SignalName.TextChanged,look.Text);yield return 0;  // ↳ Setzt look.Text auf peaName
            Hit("Artikel pea");yield return 0;  // ↳ Löst „Artikel pea“ im Test aus
            Must(!Ui.HasAction("Vorbestellen")&&!Ui.HasAction("Vorbestellung ansehen")&&Ui.HasAction("Auf die Liste"),"im Regal keine Vorbestellung");  // ↳ Prüft „im Regal keine Vorbestellung“
            Ui.Widget<HSlider>("retail.count").Value=30;yield return 0;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("retail… auf 30
            decimal price=V.ShelfPrice("pea",30);  // ↳ Initialisiert price mit V.ShelfPrice("pea",30)
            Must(Ui.HasAction("Vorbestellen")&&!Ui.HasAction("Auf die Liste")&&V.Preorders.Count==0&&V.S.Retail==null,"Vorbestellen ab der Regalmenge");  // ↳ Prüft „Vorbestellen ab der Regalmenge“
            Hit("Vorbestellen");yield return 0;  // ↳ Löst „Vorbestellen“ im Test aus
            Must(V.PreorderOf("pea") is {Units:30,Ready:false} placed&&placed.Price==price&&placed.Due==day+1&&V.F.Money==500&&  // ↳ Prüft „Vorbestellung im Katalog“
                Ui.HasAction("Vorbestellung ansehen")&&!Ui.HasAction("Vorbestellen"),"Vorbestellung im Katalog");  // ↳ Ruft Ui.HasAction auf
            Hit("Vorbestellung ansehen");yield return 0;  // ↳ Löst „Vorbestellung ansehen“ im Test aus
            Must(Ui.SupplyBoardPreorders().Single()==$"30 × {peaName} · {Euro.Show(price)} · Lieferung morgen früh (Tag {day+1})"&&  // ↳ Prüft „Vorbestellung im Lieferplan“
                !Ui.HasAction("Vorbestellung bezahlen")&&Ui.HasAction("Vorbestellung streichen pea")&&Ui.SupplyBoardDocked()==""&&  // ↳ Ergänzt die Argumente von Must
                !Ui.HasAction("Fachmarkt bezahlen"),"Offene Vorbestellung im Auftragsreiter");  // ↳ Ergänzt die Argumente von Must
            // The board stays open over midnight. The van of the seed house came, the packs wait at the dispatch counter.
            Must(V.Finish().Ok,"Tageswechsel");ObserveHof();yield return 0;yield return 0;  // ↳ Prüft „Tageswechsel“
            Must(V.F.Day==day+1&&Panel=="shop"&&V.PreorderOf("pea") is {Ready:true}&&Ui.SupplyBoardDocked()=="Saatguthaus"&&  // ↳ Prüft „Ware an der Ausgabe“
                Ui.SupplyBoardPreorders().Single()==$"30 × {peaName} · {Euro.Show(price)} · abholbereit bis Tag {day+1+Valley.HoldDays}"&&  // ↳ Verknüpft die Teilausdrücke mit ==
                V.Notices.Any(n=>n.Path=="supplies"&&n.Kind==BulletinKind.Market&&n.Text.StartsWith($"Vorbestellung abholbereit · 30 × {peaName} für {Euro.Show(price)}",StringComparison.Ordinal))&&  // ↳ Ruft V.Notices.Any auf
                Ui.HasAction("Vorbestellung bezahlen"),"Ware an der Ausgabe");  // ↳ Ruft Ui.HasAction auf
            int seeds=V.F.Seeds["pea"];  // ↳ Initialisiert seeds mit V.F.Seeds["pea"]
            Hit("Vorbestellung bezahlen");yield return 0;  // ↳ Löst „Vorbestellung bezahlen“ im Test aus
            Must(V.F.Money==500-price&&V.Preorders.Count==0&&V.PendingPurchase is {InHall:true} waiting&&waiting.Total()==30&&  // ↳ Prüft „bezahlt, Abholung an der Ausgabe“
                V.OnShelf("pea")==24&&Ui.HasAction("Abholung starten")&&!Ui.HasAction("Vorbestellung bezahlen"),"bezahlt, Abholung an der Ausgabe");  // ↳ Verknüpft die Teilausdrücke mit ==
            Hit("Marktartikel");yield return 0;  // ↳ Während der bezahlten Abholung ist eine zweite Vorbestellung möglich.
            Ui.Widget<HSlider>("retail.count").Value=30;yield return 0;yield return 0;  // ↳ Erneut mehr als die Regalmenge wählen.
            Hit("Vorbestellen");yield return 0;yield return 0;  // ↳ Einen unabhängigen, unbezahlten Auftrag anlegen.
            Must(V.PreorderOf("pea") is {Units:30}&&Ui.HasAction("Vorbestellungen")&&Ui.HasAction("Vorbestellung ansehen"),"Storno trotz offener Abholung erreichbar");  // ↳ Reiter und Artikel müssen erreichbar bleiben.
            Hit("Vorbestellung ansehen");yield return 0;  // ↳ Die offene Bestellung im eigenen Reiter prüfen.
            Hit("Vorbestellung streichen pea");yield return 0;yield return 0;  // ↳ Nur die unbezahlte Wiederholung streichen.
            Must(V.Preorders.Count==0&&V.F.Money==500-price&&V.PendingPurchase?.Total()==30&&Ui.HasAction("Abholung starten"),"Storno bewahrt bezahlte Abholung und Kontostand");  // ↳ Der Abholreiter öffnet sich wieder.
            GD.Print("OK ABHOLSTORNO 3D · zweite Vorbestellung gestrichen, erste Abholung und Kontostand unverändert");  // ↳ Belegt den Bedienweg bei offener Abholung.
            Hit("Abholung starten");Drain();yield return 0;  // ↳ Löst „Abholung starten“ im Test aus
            Must(V.PendingPurchase==null&&V.F.Seeds["pea"]==seeds+30&&V.OnShelf("pea")==24&&V.F.Day==day+1,"dreißig Saatportionen am Hof");  // ↳ Prüft „dreißig Saatportionen am Hof“
            // Eight shrubs for a hedge: the rack holds two. The pre-order is struck off again in the board and costs nothing.
            Inspect(V.Market.Id,true);yield return 0;  // ↳ Ruft Inspect auf
            Hit("Fachmarkt");yield return 0;  // ↳ Löst „Fachmarkt“ im Test aus
            look=Ui.Widget<LineEdit>("retail.search");  // ↳ Setzt look auf Ui.Widget<LineEdit>("retail.search")
            look.Text=shrubName;look.EmitSignal(LineEdit.SignalName.TextChanged,look.Text);yield return 0;  // ↳ Setzt look.Text auf shrubName
            Hit("Artikel "+shrub);yield return 0;  // ↳ Ruft Hit mit "Artikel "+shrub auf
            Ui.Widget<HSlider>("retail.count").Value=8;yield return 0;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("retail… auf 8
            decimal money=V.F.Money;  // ↳ Initialisiert money mit V.F.Money
            Hit("Vorbestellen");yield return 0;  // ↳ Löst „Vorbestellen“ im Test aus
            Must(V.PreorderOf(shrub) is {Units:8} hedge&&hedge.Due==day+4&&Ui.HasAction("Vorbestellung ansehen"),"acht Sträucher vorbestellt");  // ↳ Prüft „acht Sträucher vorbestellt“
            Hit("Vorbestellung ansehen");yield return 0;  // ↳ Löst „Vorbestellung ansehen“ im Test aus
            Must(Ui.SupplyBoardPreorders().Single().EndsWith($"Lieferung in 3 Tagen (Tag {day+4})",StringComparison.Ordinal)&&Ui.HasAction("Vorbestellung "+shrub),"Sträucher im Auftragsreiter");  // ↳ Prüft „Sträucher im Lieferplan“
            Hit("Vorbestellung streichen "+shrub);yield return 0;  // ↳ Ruft Hit auf
            Must(V.Preorders.Count==0&&V.S.Retail!.Preorders==null&&V.F.Money==money&&Ui.SupplyBoardPreorders().Length==0&&  // ↳ Prüft „gestrichen ohne Kosten“
                !Ui.HasAction("Vorbestellung bezahlen"),"gestrichen ohne Kosten");  // ↳ Ergänzt die Argumente von Must
            GD.Print($"OK VORBESTELLUNG 3D · 30 × {peaName} über die Regalmenge hinaus im Katalog bestellt, Vorbestellungen über Mitternacht, Lieferwagen und Meldung am Morgen, {Euro.Show(price)} an der Ausgabe bezahlt und abgeholt · 8 × {shrubName} vorbestellt und kostenlos gestrichen");  // ↳ Gibt $"OK VORBESTELLUNG 3D · 30 ×… aus
        }  // ↳ Ende von HallChecks
        phase="Rückgabe an der Ausgabe";  // ↳ Setzt phase auf "Rückgabe an der Ausgabe"
        {  // ↳ Beginn von HallChecks
            // Zehn Portionen Erbsensaat abholen und am selben Tag vier an der Ausgabe zurückgeben.
            var farm=Valley.Create(263);farm.F.Money=500;farm.S.Barrow=true;  // ↳ Initialisiert farm mit Valley.Create(263)
            LoadWorld(farm);Open("");ObserveHof();yield return 0;  // ↳ Ruft LoadWorld mit farm auf
            string peaName=Valley.RangeGoods["pea"].Name;  // ↳ Initialisiert peaName mit Valley.RangeGoods["pea"].Name
            int day=V.F.Day,seeds=V.F.Seeds["pea"];  // ↳ Legt day, seeds vom Typ int an
            decimal tenPacks=V.ShelfPrice("pea",10),sixPacks=V.ListPrice("pea",6);  // ↳ Legt tenPacks, sixPacks vom Typ decimal an
            Must(V.Checkout(V.QuoteBasket([new("pea",10)])).Ok&&V.CollectGoods().Ok,"Einkauf für die Rückgabe");  // ↳ Prüft „Einkauf für die Rückgabe“
            Drain();yield return 0;  // ↳ Ruft Drain auf
            Must(V.PendingPurchase==null&&V.F.Seeds["pea"]==seeds+10&&V.F.Money==500-tenPacks,"zehn Portionen am Hof");  // ↳ Prüft „zehn Portionen am Hof“
            Hit("Markthalle");yield return 0;Drain();yield return 0;  // ↳ Löst „Markthalle“ im Test aus
            Hit("Gang 3");yield return 0;  // ↳ Löst „Gang 3“ im Test aus
            Must(Ui.HasAction("Rückgabe")&&Ui.HasAction("Nachbestellen")&&!Ui.ReturnDeskOpen,"Rückgabe am letzten Beleg");  // ↳ Prüft „Rückgabe am letzten Beleg“
            Hit("Rückgabe");yield return 0;  // ↳ Löst „Rückgabe“ im Test aus
            Must(Ui.ReturnDeskOpen&&Ui.ReturnLines().Single()==$"{peaName} · 0 von 10 · bis Tag {day+Valley.ReturnDays}"&&!Ui.HasAction("Rückgabe starten")&&  // ↳ Prüft „Schalter ohne Auswahl“
                Ui.HasAction("Rückgabe mehr pea")&&!Ui.HasAction("Rückgabe weniger pea")&&Ui.HasAction("Rückgabe schließen"),"Schalter ohne Auswahl");  // ↳ Ruft Ui.HasAction mit "Rückgabe mehr pea" auf
            Hit("Rückgabe alle pea");yield return 0;  // ↳ Löst „Rückgabe alle pea“ im Test aus
            Must(Ui.ReturnLines().Single()==$"{peaName} · 10 von 10 · bis Tag {day+Valley.ReturnDays}"&&!Ui.HasAction("Rückgabe mehr pea")&&Ui.HasAction("Rückgabe starten"),"alles gewählt");  // ↳ Prüft „alles gewählt“
            Hit("Rückgabe alle pea");yield return 0;  // ↳ Löst „Rückgabe alle pea“ im Test aus
            for(int i=0;i<4;i++){Hit("Rückgabe mehr pea");yield return 0;}  // ↳ Wiederholt den Schritt, solange i<4
            Must(Ui.ReturnLines().Single()==$"{peaName} · 4 von 10 · bis Tag {day+Valley.ReturnDays}"&&Ui.HasAction("Rückgabe starten")&&Ui.HasAction("Rückgabe weniger pea"),"vier Portionen gewählt");  // ↳ Prüft „vier Portionen gewählt“
            decimal money=V.F.Money;  // ↳ Initialisiert money mit V.F.Money
            // Vor dem Beladen freigeben und beenden. Ohne Buchung stehen dieselben Packungen erneut bereit.
            Hit("Rückgabe starten");yield return 0;  // ↳ Löst „Rückgabe starten“ im Test aus
            Must(V.Returning&&V.PendingPurchase is {Leg:CargoLeg.Back,Carrier:0,OnBoard:0} planned&&planned.Total()==4&&V.F.Money==money&&!Ui.ReturnDeskOpen&&  // ↳ Prüft „Rückgabe gestartet“
                Ui.HasAction("Fahrten pausieren"),"Rückgabe gestartet");  // ↳ Ruft Ui.HasAction mit "Fahrten pausieren" auf
            Hit("Fahrten pausieren");yield return 0;  // ↳ Löst „Fahrten pausieren“ im Test aus
            Must(V.PendingPurchase is {Carrier:-1}&&Ui.HasAction("Rückgabe beenden")&&Ui.HasAction("Ab Rampe"),"Rückgabe pausiert");  // ↳ Prüft „Rückgabe pausiert“
            Hit("Rückgabe beenden");yield return 0;  // ↳ Löst „Rückgabe beenden“ im Test aus
            Must(V.PendingPurchase==null&&V.F.Money==money&&V.F.Seeds["pea"]==seeds+10&&Ui.HasAction("Rückgabe"),"Rückgabe beendet, nichts gebucht");  // ↳ Prüft „Rückgabe beendet, nichts gebucht“
            Hit("Rückgabe");yield return 0;  // ↳ Löst „Rückgabe“ im Test aus
            for(int i=0;i<4;i++){Hit("Rückgabe mehr pea");yield return 0;}  // ↳ Wiederholt den Schritt, solange i<4
            Hit("Rückgabe starten");Drain();yield return 0;  // ↳ Löst „Rückgabe starten“ im Test aus
            Must(V.PendingPurchase==null&&V.F.Money==money+tenPacks-sixPacks&&V.F.Seeds["pea"]==seeds+6&&V.S.Retail!.LastSlip is {Returned:true}&&  // ↳ Prüft „vier Portionen zurück, Mengenrabatt für sechs“
                V.S.Retail.Shelves["pea"] is {Sold:6,Received:6}&&V.F.Log.Income[Valley.ReturnAccount]==tenPacks-sixPacks&&  // ↳ Ergänzt die Argumente von Must
                Ui.HasAction("Rückgabe"),"vier Portionen zurück, Mengenrabatt für sechs");  // ↳ Ruft Ui.HasAction mit "Rückgabe" auf
            GD.Print($"OK RÜCKGABE 3D · 10 × {peaName} gekauft, Schalter am letzten Beleg der Ausgabe, Auswahl mit + und allem, Rückgabe gestartet, pausiert und beendet ohne Buchung, 4 Portionen vom Hauslager zum Markt gebracht · +{Euro.Show(tenPacks-sixPacks)} bei Abgabe");  // ↳ Gibt $"OK RÜCKGABE 3D · 10 ×… aus
        }  // ↳ Ende von HallChecks
        phase="Begehbarer Fachmarkt";  // ↳ Setzt phase auf "Begehbarer Fachmarkt"
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        var h=V.Hall;  // ↳ Initialisiert h mit V.Hall
        Hit("Markthalle");yield return 0;  // ↳ Löst „Markthalle“ im Test aus
        Must(!Frozen&&V.Player.Jobs.Single().Goal==h.Service,"Station als Ziel");  // ↳ Prüft „Station als Ziel“
        for(int i=0;i<1000&&V.Player.At!=h.Door&&!h.Indoors(V.Player.At);i++)V.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<1000&&V.Player.At!=h.Door&&!h.Indoors(V…
        World.Display(V,0,true);  // ↳ Ruft World.Display auf
        Must(World.Centre.Supported&&World.Centre.Aperture>.95f&&World.Centre.Cutaway,"Schiebetür und Dach");  // ↳ Prüft „Schiebetür und Dach“
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Hit("Wagen Handkorb");yield return 0;  // ↳ Löst „Wagen Handkorb“ im Test aus
        Must(V.Cart!=null&&V.Player.At==h.Service,"Korb am Eingang");  // ↳ Prüft „Korb am Eingang“
        foreach(var bay in h.Bays){  // ↳ Verarbeitet jedes bay aus h.Bays
            World.ShelfView(bay.Shelf);World.Camera(V,0,true);World.Display(V,0,true);  // ↳ Ruft World.ShelfView mit bay.Shelf auf
            var pixel=World.Eye.UnprojectPosition(WorldView.Grid(bay.Shelf) with{Y=.93f});  // ↳ Initialisiert pixel mit World.Eye.UnprojectPosition(WorldView.Grid…
            Must(ToCell(pixel)==bay.Shelf,"Regalprojektion "+bay.Product);  // ↳ Prüft ToCell(pixel)==bay.Shelf
        }  // ↳ Ende von Schleife über h.Bays
        foreach(string key in new[]{"pea","compost"}){  // ↳ Verarbeitet jedes key aus new[]{"pea","compost"}
            var bay=h.Bay(key);PressObject(bay.Shelf,1.08f);yield return 0;  // ↳ Initialisiert bay mit h.Bay(key)
            Hit("Einpacken");Drain();yield return 0;  // ↳ Löst „Einpacken“ im Test aus
            Must(V.InCart(key)==1&&World.Centre.Facing(key)==V.OnDisplay(key)&&V.Player.At==bay.Access,"Regalbestand "+key);  // ↳ Prüft V.InCart(key)==1&&World.Centre…
        }  // ↳ Ende von Schleife über new[]{"pea","compost"}
        Hit("Rückgabe");Drain();yield return 0;  // ↳ Löst „Rückgabe“ im Test aus
        Must(World.Centre.InTrolley==1&&V.OnShelf("compost")==16,"Rückgabe");  // ↳ Prüft „Rückgabe“
        Hit("Einpacken");Drain();yield return 0;  // ↳ Löst „Einpacken“ im Test aus
        Must(World.Centre.InTrolley==2&&V.F.Money==32&&V.InStore("pea")==0,"Warenkorb");  // ↳ Prüft „Warenkorb“
        PressObject(h.Counter,.86f);yield return 0;  // ↳ Ruft PressObject auf
        Hit("Kassenweg");Drain();yield return 0;  // ↳ Löst „Kassenweg“ im Test aus
        Hit("An der Kasse bezahlen");yield return 0;  // ↳ Löst „An der Kasse bezahlen“ im Test aus
        Must(V.F.Money==18.50m&&World.Centre.Packages==2&&!World.ParcelAt(V.Market.Id)&&  // ↳ Prüft „Ausgabe nur an der Rampe“
            V.InStore("pea")==0&&V.Player.At==h.Checkout,"Ausgabe nur an der Rampe");  // ↳ Verknüpft die Teilausdrücke mit ==
        Hit("Ab Rampe");yield return 0;  // ↳ Löst „Ab Rampe“ im Test aus
        for(int i=0;i<1000&&V.PendingPurchase is {OnBoard:0};i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<1000&&V.PendingPurchase is {OnBoard:0}
        World.Display(V,0,true);  // ↳ Ruft World.Display auf
        Must(V.Player.At==h.Dock&&V.PendingPurchase is {OnBoard:2}&&World.Centre.Packages==0,"Verladung");  // ↳ Prüft „Verladung“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;  // ↳ Ruft LoadWorld auf
        Must(V.Player.At==V.Home.Door&&V.InStore("compost")==1&&V.InStore("pea")==1,"Heimweg");  // ↳ Prüft „Heimweg“
        Act(V.Order("hoe",new(0,0)));Drain();Act(V.Order("sow",new(0,0),"pea",-2));Drain();Act(V.Order("feed",new(0,0)));Drain();  // ↳ Ruft Act auf
        Must(V.F.Tiles.Single() is {Crop:"pea",Feed:true}&&V.InStore("compost")==0&&V.InStore("pea")==0,"Verwendung am Beet");  // ↳ Prüft „Verwendung am Beet“
        GD.Print("OK MARKTHALLE 3D · Weg, Schiebetür, Dachschnitt, Regalprojektion, Korb, Rückgabe, Kasse, Rampe, Transport, Laden, Saat und Kompost");  // ↳ Gibt "OK MARKTHALLE 3D · Weg,… aus
        foreach(var frame in PavilionChecks())yield return frame;  // ↳ Verknüpft den Außenverkauf mit der Hallen- und Vollprobe.
        foreach(var frame in ShelfSalePlay())yield return frame;  // ↳ Prüft den einzelnen Aktionsartikel vor dem allgemeinen Schlussverkauf.
        foreach(var frame in ShelfPauseChecks())yield return frame;  // ↳ Prüft die saisonale Disposition vor der ganzjährigen Lieferung.
        foreach(var frame in ShelfSupplyChecks())yield return frame;  // ↳ Prüft vor der Mischabholung den Katalog und die automatische Nachbestellung.
        foreach(var frame in DisplayGoodsChecks())yield return frame;  // ↳ Unterscheidet Werkzeuge, Säcke und Gefäße vor der Saatgutprobe.
        foreach(var frame in ReceivingChecks())yield return frame;  // ↳ Prüft die Morgenlieferung im kontrollierten Hof.
        foreach(var frame in SeedPrintChecks())yield return frame;  // ↳ Prüft die Bilder vor dem Beladen des nächsten Wagens.
        foreach(var frame in CartMotionChecks())yield return frame;  // ↳ Die Warenfahrt gehört zur begehbaren Halle und zur Vollprobe.
        foreach(var frame in SeedDockChecks())yield return frame;  // ↳ Prüft vor dem Schichtwechsel den Rückweg aus einer gemischten Teilabholung.
        foreach(var frame in MixedDockChecks())yield return frame;  // ↳ Danach den gemischten Einkauf mit einzeln gewählter Fahrt abholen.
        LoadWorld(Valley.Create(884));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(884) auf
        V.F.Money=200;Hit("Bauen");yield return 0;Hit(Spec.All["shed"].Name);yield return 0;  // ↳ Setzt V.F.Money auf 200
        var cell=new Cell(0,3);Use(cell,cell);yield return 0;Hit("Eigenbau");yield return 0;  // ↳ Initialisiert cell mit ein neues Objekt vom Typ Cell
        int id=Selected;int cap=V.Capacity;  // ↳ Initialisiert id mit Selected
        Must(Target is {Kind:"yard"}&&V.F.Money==200,"Kostenfreie Planung");  // ↳ Prüft „Kostenfreie Planung“
        var saved=ValleyStore.Encode(V);  // ↳ Initialisiert saved mit ValleyStore.Encode(V)
        Hit("Material prüfen");yield return 0;yield return 0;  // ↳ Löst „Material prüfen“ im Test aus
        Must(Frozen&&Panel=="shop"&&Ui.HasAction("Materialentwurf"),"Bedarfsansicht");  // ↳ Prüft „Bedarfsansicht“
        Hit("Schritt prüfen");yield return 0;  // ↳ Löst „Schritt prüfen“ im Test aus
        var cash=Ui.Widget<LineEdit>("build.reserve.number");  // ↳ Initialisiert cash mit Ui.Widget<LineEdit>("build.reserve.number"…
        void Reserve(string text){cash.GrabFocus();cash.Text=text;cash.EmitSignal(LineEdit.SignalName.TextChanged,text);}  // ↳ Definiert die lokale Funktion Reserve
        Reserve("1,005");yield return 0;Must(!Ui.HasAction("Materialentwurf"),"Dritte Nachkommastelle");  // ↳ Ruft Reserve mit "1,005" auf
        Hit("Hofkasse prüfen");yield return 0;Hit("Zurück zum Material");yield return 0;  // ↳ Löst „Hofkasse prüfen“ im Test aus
        Must(!Ui.HasAction("Materialentwurf")&&cash.Text=="1,005","Ungültige Eingabe bleibt gesperrt");  // ↳ Prüft „Ungültige Eingabe bleibt gesperrt“
        Reserve("200");yield return 0;Must(!Ui.HasAction("Materialentwurf"),"volle Rücklage");  // ↳ Ruft Reserve mit "200" auf
        Reserve(Measures.Entry(200-V.ShelfPrice("stoff.stein",1),Unit.Euro));yield return 0;  // ↳ Ruft Reserve auf
        var entry=cash.Text;Hit("Hofkasse prüfen");yield return 0;Hit("Zurück zum Material");yield return 0;  // ↳ Initialisiert entry mit cash.Text
        Must(cash.Text==entry&&Ui.HasAction("Materialentwurf")&&saved.SequenceEqual(ValleyStore.Encode(V)),"Rücklage und Baustelle");  // ↳ Prüft „Rücklage und Baustelle“
        GD.Print("OK BAURÜCKWEG 3D · ungültige Eingabe, Baustelle, Rücklage und Kaufentwurf nach Hofkasse");  // ↳ Gibt "OK BAURÜCKWEG 3D · ungültige… aus
        Hit("Materialentwurf");yield return 0;yield return 0;  // ↳ Löst „Materialentwurf“ im Test aus
        Ui.Widget<HSlider>("retail.count").Value=2;yield return 0;Hit("Auf die Liste");yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("retail… auf 2
        Must(!Ui.HasAction("Fachmarkt bezahlen")&&saved.SequenceEqual(ValleyStore.Encode(V)),"Mengenänderung verletzt Rücklage");  // ↳ Prüft „Mengenänderung verletzt Rücklage“
        Hit("Zum Bauplan");yield return 0;Hit("Material prüfen");yield return 0;  // ↳ Löst „Zum Bauplan“ im Test aus
        cash=Ui.Widget<LineEdit>("build.reserve.number");  // ↳ Setzt cash auf Ui.Widget<LineEdit>("build.reserve.number"…
        Reserve("134,00");yield return 0;Hit("Gesamtbau");yield return 0;  // ↳ Ruft Reserve mit "134,00" auf
        Hit("Materialentwurf");yield return 0;yield return 0;  // ↳ Löst „Materialentwurf“ im Test aus
        Must(Ui.HasAction("Fachmarkt bezahlen")&&saved.SequenceEqual(ValleyStore.Encode(V)),"nur Entwurf");  // ↳ Prüft „nur Entwurf“
        Hit("Zum Bauplan");yield return 0;  // ↳ Löst „Zum Bauplan“ im Test aus
        Hit("Material prüfen");yield return 0;Hit("Hofkasse prüfen");yield return 0;  // ↳ Löst „Material prüfen“ im Test aus
        Must(Panel=="ledger"&&V.F.Money==200&&V.PendingPurchase==null,"keine Zahlung");  // ↳ Prüft „keine Zahlung“
        Inspect(id,true);yield return 0;Hit("Material prüfen");yield return 0;  // ↳ Ruft Inspect auf
        Hit("Materialentwurf");yield return 0;Hit("Fachmarkt bezahlen");yield return 0;  // ↳ Löst „Materialentwurf“ im Test aus
        Must(V.F.Money==134&&V.PendingPurchase?.Yard==id,"Bauziel");  // ↳ Prüft „Bauziel“
        GD.Print("OK MATERIAL 3D · Rücklage, Komma, Mengenänderung, Grenze, Umfang, Abbruch, Hofkasse und Bestätigung");  // ↳ Gibt "OK MATERIAL 3D · Rücklage,… aus
        Hit("Abholung starten");Drain();yield return 0;  // ↳ Löst „Abholung starten“ im Test aus
        Inspect(id,true);yield return 0;Hit("Montieren");Drain();yield return 0;  // ↳ Ruft Inspect auf
        Must(V.By(id)?.Kind=="shed"&&V.Capacity==cap+40&&V.F.Money==134m,"Montage ohne Doppelkosten");  // ↳ Prüft „Montage ohne Doppelkosten“
        GD.Print("OK BAUPLATZ 3D · Schuppen, Materialliste, Transport zum Eingang, Montage, 66 € und 40 Plätze");  // ↳ Gibt "OK BAUPLATZ 3D · Schuppen,… aus
    }  // ↳ Ende von HallChecks
}  // ↳ Ende von Main
