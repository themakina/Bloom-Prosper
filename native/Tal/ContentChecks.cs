using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Macht die tatsächliche Auswahl für die Bedienprobe lesbar.
{  // ↳ Beginn des Lesezugriffs.
    internal bool SeedOfferMatches(string key,params BasketLine[] lines)=>shopping&&product==key&&shoppingList.SequenceEqual(lines);  // ↳ Prüft die tatsächliche Artikelauswahl und jede offene Listenposition.
    internal int AtlasFreightPage=>routePage;  // ↳ Prüft den tatsächlich erreichten Logistikreiter nach dem Verlassen der Karte.
    internal string MeasuredLayer=>layers[climateLayer];  // ↳ Meldet die tatsächlich angezeigte Ebene der Standortkarte.
    internal string SelectedPlantEntry=>activeEntry;  // ↳ Liefert die gewählte Karte unabhängig von den anderen sichtbaren Treffern.
    internal string SheetStock=>sheet?.Stock??"";  // ↳ Bestandszeile der geöffneten Produktansicht.
}  // ↳ Ende des Lesezugriffs.

public partial class WorldView  // ↳ Kontrolliert das in der Spielwelt aufgebaute Modell statt einer zweiten Beispielkrone.
{  // ↳ Im Test ist der Baum über seine gespeicherte Standortkennung eindeutig.
    internal MultiMesh? CropOnTree(int id)=>view[id].model.GetNodeOrNull<MultiMeshInstance3D>("Äpfel")?.Multimesh;  // ↳ Der gemeinsame Fruchtknoten behält seinen technischen Namen auch bei einer anderen Sorte.
}  // ↳ Ende des rein lesenden Zugriffs auf den Behang.

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> ReadingChecks(){  // ↳ Geht vom Hofatlas über echte Beete zur Standortkarte.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Verwendet einen eigenen Testhof.
        foreach(int x in new[]{0,2}){  // ↳ Bereitet zwei wählbare Standorte vor.
            Must(V.Order("hoe",new(x,0)).Ok,"Beet für Standortvergleich");Drain();  // ↳ Legt beide Beete über die normale Auftragsfolge an.
        }  // ↳ Ende der Vorbereitung.
        V.F.Weather="rain";  // ↳ Prüft die Regenmenge an einem Tag mit Niederschlag.
        var bed=V.At(new(2,0))!;  // ↳ Verwendet das zweite Beet statt der voreingestellten Position.
        var climate=V.ClimateAt(bed);  // ↳ Liest den Referenzwert aus dem Spielkern.
        Open("shop");yield return 0;  // ↳ Hält die Simulation für den Bestandsvergleich an.
        var save=ValleyStore.Encode(V);  // ↳ Schützt Geld, Ausrüstung, Boden und Zeit vor Änderungen.
        foreach(var (id,layer,expected) in new[]{  // ↳ Vergleicht die Anzeigen mit den tatsächlichen Werten des Beets.
            ("werk.messer","Feuchte",$"Bodenfeuchte   {V.Game.Moisture(V.F.Find(bed.Id)!)} %"),  // ↳ Prüft den Wasserhaushalt des Beets.
            ("werk.thermometer","Wärme",$"Boden   {climate.GroundTemperature:0.0} °C"),  // ↳ Verlangt die Bodentemperatur statt der Lufttemperatur.
            ("werk.regen","Sonne",$"Regen heute   {V.RainOn(bed):0.0} mm"),  // ↳ Prüft den Regen am Beet mit seinem Anteil im Regenschatten (BP-103.14).
            ("werk.bodentest","","")}){  // ↳ Prüft, dass der Wasserwert keinen Bodenwert vortäuscht.
            Open("shop");yield return 0;Hit("Hofatlas");yield return 0;yield return 0;  // ↳ Öffnet den Katalog wie im Handel.
            Hit("Alle Kataloge");yield return 0;  // ↳ Entfernt den vorherigen Gruppenfilter.
            var search=Ui.Widget<LineEdit>("atlas.query");  // ↳ Verwendet das sichtbare Suchfeld.
            search.Text=id;search.EmitSignal(LineEdit.SignalName.TextChanged,id);yield return 0;  // ↳ Sucht nach dem Messgerät.
            Hit("Eintrag "+id);yield return 0;  // ↳ Öffnet die gefundene Karte.
            Must(!Valley.Library.Cards[id].Playable,"Kein Gerät durch die Vorschau freigeschaltet");  // ↳ Schützt die Trennung von Kataloggerät und Standortwert.
            if(layer==""){  // ↳ Für Boden-pH fehlt ein eigener Modellwert.
                Must(!Ui.HasAction("Atlas Standortkarte"),"Keine Boden-pH-Messung mit Wasserwerten");continue;  // ↳ Erwartet ausschließlich den erklärenden Hinweis.
            }  // ↳ Ende der Gegenprobe.
            Must(Ui.Widget<OptionButton>("atlas.bed").ItemCount==3,"Standort und zwei Beetflächen");  // ↳ Prüft den Umfang der Auswahl.
            Choose("atlas.bed",2);yield return 0;yield return 0;  // ↳ Wählt das zweite Freilandbeet.
            Must(Ui.AtlasReading==expected,"Beetwert "+id+" · "+Ui.AtlasReading);  // ↳ Vergleicht die tatsächlich ausgegebene Zeile.
            if(id=="werk.thermometer")Shot("atlas-bodentemperatur");  // ↳ Ermöglicht die Bildkontrolle der Standortauswahl.
            Hit("Atlas Standortkarte");yield return 0;yield return 0;  // ↳ Öffnet das vorhandene Standortfenster.
            Must(Panel=="nature"&&Ui.MeasuredSite==bed.Id&&Ui.MeasuredLayer==layer,"Standort und Kartenebene "+id);  // ↳ Prüft das Ziel der Verknüpfung.
            Hit("Nächste Fläche");yield return 0;  // ↳ Prüft auch die freie Wahl auf der Karte.
            Must(Ui.MeasuredSite!=bed.Id,"Fläche gewechselt");  // ↳ Schließt eine fest verdrahtete Anzeige aus.
        }  // ↳ Ende der vier Katalogproben.
        Must(save.SequenceEqual(ValleyStore.Encode(V)),"Standortansicht ändert den Hof");  // ↳ Verlangt einen unveränderten Spielstand.
        GD.Print("OK MESSHILFEN · zwei Beete, Bodenfeuchte, Bodentemperatur, Regen, Standortwechsel, kein Boden-pH aus Gießwasser, Spielstand unverändert");  // ↳ Meldet die überprüften Bedienwege.
    }  // ↳ Ende der Standortprobe.
    IEnumerable<int> BaseSeedChecks(){  // ↳ Prüft den Weg einer Sortenkarte zu ihrer Handelssorte im Fachmarkt und die Abgrenzung zur reinen Katalogsorte (BP-036.04).
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Isoliert die Einkaufsprobe vom übrigen Hofatlas.
        Must(V.SaveBasket([new("tomato",3),new("radish",2)]).Ok,"Gespeicherte Einkaufsliste");  // ↳ Bereitet die Grundkultur und einen weiteren Artikel mit abweichenden Mengen vor.
        Open("shop");yield return 0;  // ↳ Pausiert den Hof vor dem Vergleich.
        byte[] before=ValleyStore.Encode(V);  // ↳ Schützt unter anderem Geld, Saatvorrat und gespeicherte Liste.
        foreach(int count in new[]{1,5}){  // ↳ Prüft die Sorte zuerst ohne Listeneintrag, danach mit einer noch ungespeicherten Menge.
            Hit("Hofatlas");yield return 0;yield return 0;  // ↳ Öffnet die Sorten aus dem Handel.
            var search=Ui.Widget<LineEdit>("atlas.query");  // ↳ Verwendet die echte Sortensuche.
            search.Text="sort.delikett";search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);yield return 0;  // ↳ Sucht eine Zuckererbse ohne eigenes Anbauprofil.
            Hit("Eintrag sort.delikett");yield return 0;  // ↳ Wählt die Sorte ausdrücklich aus.
            Must(!Ui.Shows("Sorte im Fachmarkt")&&!Ui.Shows("Grundkultur im Fachmarkt")&&Ui.HasAction("Pflanze im Buch ansehen"),"Delikett ohne Erbsenersatz");  // ↳ Verhindert den Verkauf verwandter Erbsen.
            search.Text="sort.harzfeuerf1";search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);yield return 0;  // ↳ Sucht die Tomatensorte über ihre Kennung.
            Hit("Eintrag sort.harzfeuerf1");yield return 0;yield return 0;  // ↳ Öffnet den Sorteneintrag.
            Must(!Ui.Shows("Sorte planen")&&!Ui.Shows("Grundkultur im Fachmarkt")&&Ui.HasAction("Pflanze im Buch ansehen")&&Ui.HasAction("Sorte im Fachmarkt"),"Handelssorte statt Grundkultur");  // ↳ Die Karte führt zur eigenen Saat der Sorte.
            if(count==1)Shot("atlas-handelssorte");  // ↳ Ermöglicht die Sichtprüfung beider Schaltflächen.
            Hit("Sorte im Fachmarkt");yield return 0;yield return 0;  // ↳ Öffnet den Artikel ohne Kauf oder Mengenänderung.
            BasketLine[] lines=count==1?[new("tomato",3),new("radish",2)]:[new("tomato",3),new("radish",2),new("sort.harzfeuerf1",5)];  // ↳ Der zweite Durchgang trägt die Sorte im Entwurf.
            Must(Panel=="shop"&&Ui.HasAction("Nutzung sort.harzfeuerf1")&&Ui.SeedOfferMatches("sort.harzfeuerf1",lines)&&  // ↳ Prüft den Artikel der Sorte und alle Listenpositionen.
                Ui.Widget<HSlider>("retail.count").Value==count&&before.SequenceEqual(ValleyStore.Encode(V)),"Handelssorte mit unveränderter Einkaufsliste und Kasse");  // ↳ Prüft die übernommene Stückzahl und den gesamten Spielstand.
            if(count==1){  // ↳ Erzeugt beim ersten Besuch eine Änderung, ohne die Liste zu speichern.
                Ui.Widget<HSlider>("retail.count").Value=5;yield return 0;Hit("Auf die Liste");yield return 0;  // ↳ Ändert nur den Einkaufsentwurf.
                Hit("Handel & Vorräte");yield return 0;  // ↳ Geht vom Fachmarkt direkt zurück zum Handel.
            }  // ↳ Ende der Vorbereitung des zweiten Durchgangs.
        }  // ↳ Ende beider Einkaufsproben.
        GD.Print("OK SORTENKARTE 3D · Harzfeuer F1 öffnet die eigene Sorte im Fachmarkt, Delikett ohne Erbsenersatz, Liste, Entwurf und Geld unverändert");  // ↳ Bestätigt die geprüften Einkaufswege.
    }  // ↳ Ende der Sortenprobe.
    IEnumerable<int> ResourceChecks(){  // ↳ Ruft für jede vollständig integrierte Karte die belegte Aktion am geladenen Hof auf.
        phase="Hofatlas und Integration";  // ↳ Ordnet auch einen fehlenden Treffer der richtigen Probe zu.
        var farm=Valley.Create(263);farm.F.Money+=200;  // ↳ Der Prüfhof benötigt eine Küche und Platz für leere Gefäße.
        Must(farm.Build("kitchen",new(4,3)).Ok,"Küche für die Integrationsprobe");  // ↳ Durchläuft die normale Bauprüfung.
        var saved=ValleyStore.Encode(farm);  // ↳ Vor jeder Aktion gilt derselbe gültige Ausgangszustand.
        var entries=ResourceRegister.Entries(Valley.Library,Valley.Content);  // ↳ Bestimmt die Prüfliste aus den tatsächlichen Karten.
        int actions=0;  // ↳ Zählt erst nach dem Wechsel zum passenden Ziel.
        // Eine reine Katalogkarte bildet die Gegenprobe, möglichst eine Tierart. Seit den Weidetieren (BP-052.02) war es das Rind statt
        // der Ziege, seit den Rindern (BP-051.03) die erste Tierkarte ohne Spielfunktion, sonst die erste andere Karte ohne Spielfunktion.
        var plain=entries.Where(e=>e.Gaps.Contains("ohne Spielfunktion")).OrderBy(e=>e.Group=="tier"?0:1).First();  // ↳ Folgt dem Katalog, wenn weitere Tiere spielbar werden.
        foreach(var entry in entries.Where(e=>e.Level==8||e==plain)){  // ↳ Alle vollständig integrierten Karten und die Gegenprobe.
            LoadWorld(ValleyStore.Decode(saved));yield return 0;  // ↳ Verhindert Übernahmen aus dem vorherigen Entwurf.
            Open("shop");yield return 0;Hit("Hofatlas");yield return 0;yield return 0;  // ↳ Öffnet die normale Spielansicht aus dem Handel.
            Hit("Alle Kataloge");yield return 0;  // ↳ Sucht auch Karten ohne ausführbare Spielmechanik.
            var query=Ui.Widget<LineEdit>("atlas.query");  // ↳ Verwendet das echte Suchfeld und die unveränderliche Kennung.
            query.Text=entry.Id;query.EmitSignal(LineEdit.SignalName.TextChanged,entry.Id);yield return 0;  // ↳ Stößt die Suche wie bei einer Eingabe an.
            Hit("Eintrag "+entry.Id);yield return 0;Hit("Integration");yield return 0;  // ↳ Öffnet die Einzelansicht nach der Suche.
            Must(Ui.HasAction("Zur Karte")&&!Ui.HasAction(entry.Access)&&query.Text==entry.Id,"Integrationsansicht "+entry.Id);  // ↳ Die verdeckte Aktion darf keinen Klick abfangen.
            Hit("Zur Karte");yield return 0;  // ↳ Kehrt mit der bisherigen Auswahl zur Bedienung zurück.
            Must(saved.SequenceEqual(ValleyStore.Encode(V))&&query.Text==entry.Id,"Lesen ohne Buchung "+entry.Id);  // ↳ Prüft auch den aktuellen Suchbegriff.
            if(entry.Level<8){Must(entry.Access==""&&entry.Gaps.Contains("ohne Spielfunktion"),"Katalog bleibt gesperrt");continue;}  // ↳ Aus einem Eintrag entsteht kein Tierkauf.
            Hit(entry.Access);yield return 0;  // ↳ Ruft die echte Schaltfläche über ihren angegebenen Zugang auf.
            bool target=entry.Group switch{  // ↳ Prüft das erreichte Ziel unabhängig vom Text der Aktion.
                "sort"=>Proposed(new(1,1)).Cultivar==entry.Id,  // ↳ Der Pflanzentwurf muss die gewählte Sorte tragen.
                "pack"=>Panel=="shop"&&Ui.SeedOfferMatches(entry.Id,new BasketLine(entry.Id,1)),  // ↳ Der Fachmarkt erhält das Gebinde als Entwurf.
                "rezept"=>Panel=="preserves"&&Selected==V.S.Workshops.Single().Id,  // ↳ Öffnet die vorhandene Küche.
                "schaden"=>Panel=="ledger"&&Ui.ChainName=="frost"&&Ui.ChainFocus=="blossom",  // ↳ Das richtige Kettenglied bleibt auch ohne betroffenen Baum erreichbar.
                "rasse"=>Plan==(Valley.Library.Breeds[Valley.Library.Cards[entry.Id].Key].Species=="huhn"?"coop":Pasture.Kind),  // ↳ Der Prüfhof hat keinen Stall, die Rasse plant den passenden (BP-051.03).
                _=>Panel=="freight"&&Ui.AtlasFreightPage==(entry.Id switch{"mittel.kompost"=>5,"dienst.runde"=>0,_=>1})};  // ↳ Komposter, Kühltechnik und Fahrt gehören zur Logistik.
            Must(target&&saved.SequenceEqual(ValleyStore.Encode(V)),"Ziel ohne Buchung "+entry.Id);actions++;  // ↳ Die Vorschau allein darf nichts abbuchen.
        }  // ↳ Ende der belegten Einzelwege.
        GD.Print($"OK RESSOURCENWEGE · {actions} Karten nach Laden · Filter, Kataloggrenze und Blütenfrost");  // ↳ Nennt die tatsächlich geprüften Fälle.
    }  // ↳ Ende der Bedienprobe.
    IEnumerable<int> FruitGlassChecks(){  // ↳ Die letzte Seite der Obsternte mit eigenem Baum und echtem Gebindekauf durchspielen.
        phase="Obstgläser";int text=Desk.Text;Desk.Text=120;  // ↳ Alle Beschriftungen bei großer Schrift auf erreichbare Bedienelemente prüfen.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Der Test beginnt ohne Früchte, Glas oder vorbereitete Küche.
        const string key="granatapfelgelee",variety="sort.granatapfel";  // ↳ Der Granatapfel steht auf der letzten der neuen Rezeptseiten.
        V.F.Money=500;  // ↳ Die Prüfung finanziert Baum und Küche ohne eine Kreditsituation zu erzeugen.
        Must(V.Build("kitchen",new(4,3)).Ok&&V.BuildSite(new(0,"apple",new(-4,1),0,0){Cultivar=variety}).Ok,"Küche und Granatapfelbaum");Drain();  // ↳ Der Kern verwendet dieselbe Baumfamilie wie die Baumschule.
        int stove=V.S.Workshops.Single().Id;var tree=V.By(V.S.Trees.Single().Id)!;  // ↳ Baum und Herd werden nach ihren tatsächlichen Kennungen bedient.
        for(int i=0;i<160&&V.S.Trees.Single().Fruit==0;i++){  // ↳ Die Erntezeit und der tatsächliche Fruchtansatz bestimmen das Ende.
            if(V.F.Weather!="rain"&&V.S.Trees.Single().Moisture<4){Must(V.Order("water",tree.At).Ok,"Baum gießen");Drain();}  // ↳ Trockenheit im normalen Pflegeweg behandeln.
            Must(V.Finish().Ok,"Früchte reifen lassen");  // ↳ Kein Überspringen der jahreszeitlichen Baumregeln.
        }  // ↳ Die folgenden Klicks gelten der eigenen Ernte.
        Inspect(tree.Id,false);yield return 0;  // ↳ Öffnet das Fenster des Baums mit reifen Früchten und Pflückfrist.
        var treeIssues=Ui.FaceIssues.ToHashSet();Ui.AuditFaces();  // ↳ Prüft alle Zeilen des Baumfensters auf überlappende Trefferflächen.
        var treeCovered=Ui.FaceIssues.Except(treeIssues).ToArray();  // ↳ Nur neue Befunde dieser Ansicht zählen.
        Must(treeCovered.Length==0,"Baumfenster ohne Überlagerung · "+string.Join(" / ",treeCovered));  // ↳ Ohne Korrektur ragen „Sorten im Hofatlas“ und „Krone & Standort“ in „Kamera zentrieren“.
        Must(Ui.RoleOf("Sorten im Hofatlas")==FaceRole.Flat&&Ui.RoleOf("Krone & Standort")==FaceRole.Flat,  // ↳ Wege in andere Fenster ohne Platte (BP-105.05).
            $"Hofatlas {Ui.RoleOf("Sorten im Hofatlas")} und Standort {Ui.RoleOf("Krone & Standort")} am Obstbaum als Verweise");  // ↳ Nennt die Rollen im Fehlerfall.
        Hit("Pflücken");Drain();yield return 0;  // ↳ Die Figur trägt die Granatäpfel tatsächlich ins Haus.
        var lot=V.S.Lots.Single(l=>l.K=="pomegranate");  // ↳ Nur Ware der richtigen Sorte darf im Gelee landen.
        Must(lot.N>=2&&lot.Cultivar==variety,"Sorte der Granatäpfel");  // ↳ Mindestens zwei Stück reichen für ein Glas.
        Open("preserves");Selected=stove;yield return 0;Hit("Obst und Gemüse");yield return 0;  // ↳ Auch nach einer alten Rezeptwahl mit der ersten Seite starten.
        var snapshot=ValleyStore.Encode(V);int areas=0;  // ↳ Ein Blick in die Küche darf keine Früchte beanspruchen.
        string[] keys=["pflaumenkonfituere","trockenpflaumen","aprikosenmus","pfirsichkompott",key];  // ↳ Auch die übrigen neuen Rezepte müssen zugänglich sein.
        var seen=new HashSet<string>();  // ↳ Die Registerkarte blättert stets um zwei Rezepte.
        for(int page=0;page<(Valley.Library.Recipes.Count+1)/2;page++){  // ↳ Keine feste Zahl an vorhandenen Rezeptseiten voraussetzen.
            Hit("Apfelrezepte");yield return 0;yield return 0;areas+=Ui.AuditPremium();  // ↳ Bestehende Bedienkennung der Registerkarte Obsternte.
            foreach(string item in keys)if(Ui.HasAction("Rezept prüfen "+item))seen.Add(item);  // ↳ Prüfen bleibt auch bei fehlender Zutat möglich.
        }  // ↳ Alle Seiten wurden tatsächlich gezeichnet.
        Must(seen.SetEquals(keys)&&snapshot.SequenceEqual(ValleyStore.Encode(V)),"Alle fünf Rezepte lesen ohne Verbrauch");  // ↳ Kein Rezept ist hinter dem Seitenende verborgen.
        IEnumerable<int> ChooseFruit(){  // ↳ Auch nach dem Einkauf zum richtigen Rezept zurückfinden.
            for(int i=0;i<(Valley.Library.Recipes.Count+1)/2&&!Ui.HasAction("Rezept prüfen "+key);i++){Hit("Apfelrezepte");yield return 0;}  // ↳ Den zuletzt sichtbaren Abschnitt berücksichtigen.
            Hit("Rezept prüfen "+key);yield return 0;Hit("Rezeptgüte "+lot.Q);yield return 0;  // ↳ Die wirklich geerntete Güte verwenden.
        }  // ↳ Noch keine Freigabe zum Kochen.
        foreach(var frame in ChooseFruit())yield return frame;  // ↳ Fehlendes Gebinde nachvollziehbar sperren.
        Must(!Ui.HasAction("Rezept ansetzen")&&V.Packs.Stored==0,"Gelee ohne Glas gesperrt");  // ↳ Die Frucht allein reicht nicht für einen Ansatz.
        Hit("Gebinde prüfen");yield return 0;Ui.Widget<HSlider>("pack.count").Value=1;yield return 0;  // ↳ Ein kleines Glas ist für diesen Auftrag ausreichend.
        Hit("Gebinde kaufen");yield return 0;foreach(var frame in SettleAndCarry("catalog"))yield return frame;  // ↳ Erst bezahlen und am Markt abholen.
        Hit("Zur Küche");yield return 0;foreach(var frame in ChooseFruit())yield return frame;  // ↳ Die gelieferte Verpackung muss am richtigen Herd verfügbar sein.
        int stock=V.F.Amount(lot.K);decimal cash=V.F.Money;areas+=Ui.AuditPremium();  // ↳ Einkauf und Herdkosten getrennt prüfen.
        Hit("Rezept ansetzen");Drain();yield return 0;  // ↳ Die Wahl bindet genau zwei Granatäpfel und ein kleines Glas.
        Must(V.F.Amount(lot.K)==stock-2&&V.F.Money==cash-3.10m&&V.Packs.Stored==0&&V.F.Kitchen.Single().K==key,"Einsatz und Gebinde stimmen");  // ↳ Keine zweite Abrechnung der Verpackung.
        Must(V.Finish().Ok,"Erste Nacht");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Das noch nicht fertige Glas mit seiner Sorte speichern.
        Must(V.Finish().Ok,"Zweite Nacht");Open("preserves");Selected=stove;yield return 0;  // ↳ Nach dem Laden zum selben Herd gehen.
        Hit("Abholen "+V.F.Kitchen.Single().Id);Drain();yield return 0;  // ↳ Die Spielerfigur holt das fertige Gelee ab.
        var jar=V.S.Lots.Single(l=>l.K==key);  // ↳ Der Ursprung des Glases muss dem Baum entsprechen.
        Must(jar.Cultivar==variety&&jar.Q==Math.Min(2,lot.Q+1)&&jar.Until==V.F.Day+44,"Sorte, Güte und 45 Tage Haltbarkeit");  // ↳ Der Abholtag zählt als erster Tag.
        Open("shop");yield return 0;Hit("Charge "+key+" "+jar.Q);yield return 0;yield return 0;  // ↳ Das fertige Glas im regulären Handel auswählen.
        var offer=V.Offer(V.Market.Id,key,jar.Q,1)!;cash=V.F.Money;  // ↳ Maßstab ist das heutige Angebot einschließlich Güte und Nachfrage.
        Hit("Zum Markt bringen");Drain();yield return 0;  // ↳ Erst die bestätigte Fahrt erzielt den Erlös.
        Must(V.FindLot(jar.Id)==null&&V.F.Money==cash+offer.Price,"Verkauf zum angebotenen Preis");  // ↳ Nach Verkauf ist keine zweite Entnahme möglich.
        Open("");Desk.Text=text;yield return 0;  // ↳ Den vorherigen Schriftgrad für die übrigen Bedienproben wiederherstellen.
        GD.Print($"OK OBSTGLÄSER 3D · fünf Rezepte, Granatäpfel pflücken, Glas abholen, zwei Nächte mit Laden, Verkauf für {Bloom.Euro.Show(offer.Price)}, {areas} Bedienflächen bei 120 % · Baumfenster mit reifen Früchten ohne Überlagerung, Hofatlas und Standort als Verweise");  // ↳ Nur nach der tatsächlichen Übergabe melden.
    }  // ↳ Der bereits vorhandene Apfelweg bleibt eine unabhängige Probe.
    IEnumerable<int> FruitFormChecks(){  // ↳ Je ein echter Baumschulauftrag für alle weiteren Fruchtarten im selben Testhof.
        var sizes=new HashSet<(int Width,int Height)>();  // ↳ Farbänderungen allein genügen dem Formenvergleich nicht.
        foreach(string key in new[]{"quince","plum","apricot","peach","pomegranate"}){  // ↳ Für jeden Baum gelten seine eigenen Reife- und Haltbarkeitsregeln.
            var card=Valley.Library.Varieties.Values.First(c=>c.Orchard?.Fruit==key);  // ↳ Die Zuordnung kommt aus dem Katalog der Baumschule.
            phase="Baumfrucht "+card.Name;LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Der frische Hof isoliert Ertrag und Ausgaben der gewählten Sorte.
            V.F.Money=500;var place=new Cell(-4,1);  // ↳ Gleiche Lage und ausreichender Etat unabhängig vom Preis der Jungpflanze.
            Must(Act(V.BuildSite(new Site(0,"apple",place,0,0){Cultivar=card.Id})),"Baum pflanzen");Drain();  // ↳ Der reguläre Auftrag muss vor dem ersten Tageswechsel fertig sein.
            int id=V.S.Trees.Single().Id;var spec=card.Orchard!;  // ↳ Die gespeicherte Baumkennung bleibt auch nach dem Laden bestehen.
            Must(V.F.Money==500-spec.Price&&V.By(id)!.Cultivar==card.Id,"Sortenpreis und Standort");  // ↳ Keine zweite Zahlung für die Fruchtform.
            for(int i=0;i<160&&V.Fruit(id)!.Fruit==0;i++){  // ↳ Die Probe wartet auf den eigenen Ansatz der Sorte, ohne eine Ernte einzusetzen.
                if(V.F.Weather!="rain"&&V.Fruit(id)!.Moisture<4){Must(V.Order("water",place).Ok,"Bewässern");Drain();}  // ↳ Ein einzelner gut versorgter Baum muss ohne fremde Früchte auskommen.
                Must(V.Finish().Ok,"Reifetag");  // ↳ Wetter und Reife aus dem normalen Tagesabschluss übernehmen.
            }  // ↳ Ende der Pflege bis zur ersten Ernte.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Die Ansicht entsteht aus den tatsächlich geladenen Sorten- und Ertragsdaten.
            int count=V.Fruit(id)!.Fruit;var site=V.By(id)!;  // ↳ Die neu geladene Instanz liefert die maßgeblichen Werte.
            World.Focus(WorldView.Locate(site),6);World.Yaw=0;World.Pitch=.41f;World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Spielerperspektive im freien Kameramodus.
            var fruit=World.CropOnTree(id)??throw new InvalidOperationException(phase+" · Fruchtknoten fehlt");  // ↳ Ein leerer Baum trotz vorhandener Ernte ist ein Darstellungsfehler.
            Must(count==spec.Alone&&fruit.InstanceCount==count&&fruit.UseCustomData,"Reife Stückzahl und Windanbindung");  // ↳ Die Instanzzahl im Bild folgt dem Ertrag des echten Baums.
            using var arrays=fruit.Mesh.SurfaceGetArrays(0);  // ↳ Vergleich direkt aus den Oberflächen der gezeichneten Früchte.
            var points=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Auf den Fruchtkörper unterhalb des Stielblatts beschränken.
            var body=points.Where(p=>p.Y<-.085f).ToArray();  // ↳ Stiel und Blatt dürfen die Breitenmessung nicht verfälschen.
            int width=Mathf.RoundToInt((body.Max(p=>p.Z)-body.Min(p=>p.Z))*1000),height=Mathf.RoundToInt(-body.Min(p=>p.Y)*1000);  // ↳ Maße in Millimetern reichen für den Formenvergleich.
            Must(sizes.Add((width,height))&&arrays[(int)Mesh.ArrayType.Normal].AsVector3Array().All(n=>n.IsFinite()&&n.LengthSquared()>.98f),"Eigene Kontur und gültige Lichtnormalen");  // ↳ Kein zweites bloß umgefärbtes Modell zulassen.
            Must(key switch{"quince"=>width>210&&height>270,"plum"=>width<125&&height>200,"apricot"=>width is >130 and <150,"peach"=>width is >175 and <210,"pomegranate"=>height>300,_=>false},"Fruchtmaße "+width+" × "+height);  // ↳ Verwechselte Arten erkennen, auch wenn ihre Formen untereinander verschieden sind.
            Shot("obst-"+key);Inspect(id,false);yield return 0;Hit("Pflücken");Drain();yield return 0;yield return 0;  // ↳ Der sichtbare Baum führt über seine Karte zum tatsächlichen Ernteauftrag.
            var lot=V.S.Lots.Single(l=>l.K==key);  // ↳ Nur die richtige Frucht darf das Haus erreichen.
            Must(lot.N==count&&lot.Cultivar==card.Id&&V.Fruit(id)!.Fruit==0&&World.CropOnTree(id)==null,"Sorte im Haus und abgepflückte Krone");  // ↳ Die 3D-Ansicht darf nach der Entnahme keinen zweiten Behang vortäuschen.
        }  // ↳ Ende der fünf getrennten Aufträge.
        GD.Print("OK FRUCHTFORMEN 3D · Quitte, Zwetschge, Aprikose, Pfirsich und Granatapfel, Kaufpreis, Reife, Laden, Kontur, Pflücken und leere Krone");  // ↳ Marker erst nach allen Pflanzen und zugehörigen Chargen ausgeben.
    }  // ↳ Ende des Baumvergleichs der Baumschule.
    IEnumerable<int> PotChecks(){  // ↳ Prüft den Weg von der Kübelkarte im Hofatlas zum Gartencenter und zum Aufstellen (BP-018, BP-036.03).
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Eigener Testhof im Frühling, Kräuter sind im Angebot.
        const string key="FL-032";  // ↳ Currykraut aus der Abteilung Kräuter. Die Vorgabe des Kübelplans ist Lavendel, so zählt nur die Übernahme aus dem Atlas.
        var card=Valley.Library.Cards["dekor."+key];  // ↳ Die Karte aus dem Katalog, nicht die Pflanzenart.
        Must(card.Playable&&card.Status.Contains(BloomContent.Stages[7])&&card.Links.Contains(key),"Kübelkarte spielbar, getestet und mit Art verknüpft");  // ↳ Verlangt den Beleg aus der Gartencenterprobe des Kerns.
        byte[] before=ValleyStore.Encode(V);  // ↳ Schützt Geld, Lager und Einkaufsliste.
        for(int round=0;round<2;round++){  // ↳ Zuerst ohne Kübel im Lager, danach mit einem abgeladenen Kübel.
            Open("");yield return 0;Open("shop");yield return 0;  // ↳ Beginnt im Handel statt in der Artikelansicht des Fachmarkts.
            Hit("Hofatlas");yield return 0;yield return 0;  // ↳ Öffnet den Katalog aus dem Handel.
            Hit("Alle Kataloge");yield return 0;  // ↳ Entfernt einen vorherigen Gruppenfilter.
            var search=Ui.Widget<LineEdit>("atlas.query");  // ↳ Verwendet das sichtbare Suchfeld.
            search.Text=card.Name;search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);yield return 0;  // ↳ Sucht die Karte über ihren Namen „Currykraut im Kübel“.
            Hit("Eintrag "+card.Id);yield return 0;yield return 0;  // ↳ Öffnet die Kübelkarte.
            Must(Ui.HasAction("Pflanze im Buch ansehen")&&Ui.HasAction("Kübel im Gartencenter"),"Wege zur Art und zum Artikel");  // ↳ Beide Wege stehen ohne Kauf offen.
            if(round==0){  // ↳ Ohne Vorrat bleibt das Aufstellen gesperrt und der Fachmarkt führt zum Artikel.
                Must(Ui.Shows("Kübel aufstellen")&&!Ui.HasAction("Kübel aufstellen"),"Aufstellen ohne Kübel im Lager gesperrt");  // ↳ Die Sperre nennt den fehlenden Kauf.
                Shot("atlas-kuebel");  // ↳ Ermöglicht die Sichtprüfung der Kübelkarte.
                Hit("Kübel im Gartencenter");yield return 0;yield return 0;  // ↳ Öffnet den Artikel ohne Kauf.
                Must(Panel=="shop"&&Ui.SeedOfferMatches(key)&&Ui.Shows("Gartenplatz")&&before.SequenceEqual(ValleyStore.Encode(V)),"Kübel im Gartencenter ohne Kauf");  // ↳ Prüft Artikel, leere Liste und den ganzen Spielstand.
                Must(V.Checkout(V.QuoteBasket([new(key,1)])).Ok&&V.CollectGoods().Ok,"Kübel bezahlt und Abholung geplant");  // ↳ Kauft über denselben Weg wie die Ausgabe im Fachmarkt.
                for(int i=0;i<5000&&V.Busy;i++)V.Advance(1);  // ↳ Die Hofperson holt den Kübel und lädt ihn am Haus ab.
                Must(!V.Busy&&V.InStore(key)==1,"Kübel am Haus abgeladen");  // ↳ Erst jetzt ist ein Kübel frei.
                before=ValleyStore.Encode(V);  // ↳ Neuer Vergleichsstand nach dem Kauf.
                continue;  // ↳ Wiederholt den Weg mit Kübel im Lager.
            }  // ↳ Ende des ersten Durchgangs.
            Hit("Atlasvorschau");yield return 0;yield return 0;  // ↳ Öffnet die Produktansicht der Kübelkarte.
            Must(Ui.Examining&&Ui.HasPreview&&Ui.SheetStock=="1 im Lager","Produktansicht mit Modell aus dem Gartencenter und Vorrat");  // ↳ Dasselbe Modell wie im Regal und der freie Kübel am Haus.
            KeyPress(Key.Escape);yield return 0;  // ↳ Schließt nur die Produktansicht.
            Must(!Ui.Examining&&Panel=="catalog","Produktansicht geschlossen, Hofatlas offen");  // ↳ Der Rückweg führt in den Hofatlas.
            Hit("Eintrag "+card.Id);yield return 0;yield return 0;  // ↳ Die Trefferliste beginnt nach der Produktansicht wieder beim ersten Treffer, daher die Kübelkarte erneut wählen.
            before=ValleyStore.Encode(V);  // ↳ Die Ansicht merkt sich nur das zuletzt geöffnete Produkt im Wissen.
            Hit("Kübel aufstellen");yield return 0;yield return 0;  // ↳ Wechselt in die Platzierung wie am Artikel im Fachmarkt.
            Must(Panel=="build"&&Plan=="pot"&&PotKey==key&&V.InStore(key)==1&&before.SequenceEqual(ValleyStore.Encode(V)),"Kübel in der Platzierung, Lager unverändert");  // ↳ Erst der Klick im Garten stellt den Kübel auf.
        }  // ↳ Ende beider Durchgänge.
        Open("");yield return 0;  // ↳ Beendet die Platzierung ohne Bau.
        GD.Print("OK KÜBEL 3D · Currykraut im Kübel: Art im Pflanzenbuch, Artikel im Gartencenter ohne Kauf, Produktansicht mit Modell und Vorrat, Aufstellen erst nach dem Abladen, Spielstand unverändert");  // ↳ Bestätigt die geprüften Wege der Kübelkarte.
    }  // ↳ Ende der Kübelprobe.
    IEnumerable<int> ContentChecks(){  // ↳ Bündelt die Bedienproben des Hofatlas.
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        foreach(var frame in FruitFormChecks())yield return frame;  // ↳ Beginnt die Sichtprüfung mit den Obstformen nach Freigabe des Testhofs.
        foreach(var frame in ResourceChecks())yield return frame;  // ↳ Prüft die erreichbaren Karten erst nach dem Schutz des Testhofs.
        foreach(var frame in BaseSeedChecks())yield return frame;  // ↳ Prüft den Fachmarktweg für Sortenkarten.
        foreach(var frame in PotChecks())yield return frame;  // ↳ Prüft die Wege der Kübelkarten.
        foreach(var frame in TradeSeedChecks())yield return frame;  // ↳ Prüft Saatgutbank und Kulturwahl mit gelieferten Handelssorten.
        foreach(var frame in ReadingChecks())yield return frame;  // ↳ Prüft die Standortverknüpfungen vor dem Obst- und Küchenablauf.
        phase="Hofatlas";  // ↳ Setzt phase auf "Hofatlas"
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        var before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        Open("shop");yield return 0;  // ↳ Ruft Open mit "shop" auf
        Hit("Hofatlas");yield return 0;yield return 0;  // ↳ Löst „Hofatlas“ im Test aus
        Must(Frozen&&Panel=="catalog","Katalog pausiert");  // ↳ Prüft „Katalog pausiert“
        Shot("apfel-sorten");Hit("Sorten");yield return 0;  // ↳ Beginnt bei allen Sorten ohne vorgegebene Seitenzahl.
        var query=Ui.Widget<LineEdit>("atlas.query");  // ↳ Nutzt die sichtbare Suche des Hofatlas.
        query.Text="sort.hauszwetschge";query.EmitSignal(LineEdit.SignalName.TextChanged,query.Text);yield return 0;  // ↳ Sucht unabhängig von der Anzahl weiterer Sorten.
        Hit("Eintrag sort.hauszwetschge");yield return 0;  // ↳ Öffnet eine Obstbaumsorte außerhalb der Äpfel.
        Hit("Pflanzenbuch");yield return 0;yield return 0;  // ↳ Folgt dem botanischen Verweis der Hauszwetschge.
        Must(Panel=="flora"&&Ui.SelectedPlantEntry=="FL-148"&&before.SequenceEqual(ValleyStore.Encode(V)),"Hauszwetschge führt ohne Buchung zur Pflaume");  // ↳ Prüft die ausgewählte Art und den unveränderten Hof.
        if(Valley.Library.Groups["sort"].Entries.FirstOrDefault(e=>!e.Playable&&e.Links.Any(Valley.Atlas.Names.ContainsKey)) is {} reference){  // ↳ Prüft zusätzlich eine reine Katalogsorte, sobald sie im jeweiligen Datenstand vorliegt.
            Hit("Hofatlas");yield return 0;Hit("Sorten");yield return 0;  // ↳ Wechselt vom Pflanzenbuch in die vollständige Sortengruppe.
            query=Ui.Widget<LineEdit>("atlas.query");  // ↳ Holt das neu aufgebaute Suchfeld.
            query.Text=reference.Id;query.EmitSignal(LineEdit.SignalName.TextChanged,query.Text);yield return 0;  // ↳ Findet die Sorte über ihre eindeutige Kennung.
            Hit("Eintrag "+reference.Id);yield return 0;  // ↳ Öffnet die Beschreibung ohne Pflanzauftrag.
            Must(!Ui.Shows("Sorte planen"),"Katalogsorte bietet keine Pflanzung an");  // ↳ Schließt eine irrtümliche Obstbaumpflanzung aus.
            Hit("Pflanze im Buch ansehen");yield return 0;yield return 0;  // ↳ Folgt dem direkten Verweis aus der Sortenbeschreibung.
            Must(Panel=="flora"&&reference.Links.Contains(Ui.SelectedPlantEntry)&&before.SequenceEqual(ValleyStore.Encode(V)),"Katalogsorte führt ohne Buchung zur verknüpften Pflanze");  // ↳ Prüft die Zielpflanze und den unveränderten Spielstand.
        }  // ↳ Ende der Probe für reine Katalogsorten.
        Hit("Hofatlas");yield return 0;Hit("Maschinen");yield return 0;  // ↳ Kehrt zum bestehenden Gerätevergleich zurück.
        Ui.Widget<HSlider>("atlas.energy").Value=190;yield return 0;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("atlas… auf 190
        Shot("geraetevergleich");Hit("Gerät geraet.mulch");yield return 0;  // ↳ Ruft Shot mit "geraetevergleich" auf
        Hit("‹   Verlauf");yield return 0;Hit("Gebinde");yield return 0;yield return 0;  // ↳ Löst „‹  Verlauf“ im Test aus
        Must(!Ui.Named("Gebinde kaufen")&&before.SequenceEqual(ValleyStore.Encode(V)),"kein Kauf ohne Küche");  // ↳ Prüft „kein Kauf ohne Küche“
        Hit("Alle Kataloge");yield return 0;  // ↳ Löst „Alle Kataloge“ im Test aus
        var field=Ui.Widget<LineEdit>("atlas.query");  // ↳ Initialisiert field mit Ui.Widget<LineEdit>("atlas.query")
        field.Text="Cox";field.EmitSignal(LineEdit.SignalName.TextChanged,"Cox");yield return 0;  // ↳ Setzt field.Text auf "Cox"
        Hit("Eintrag sort.cox");yield return 0;Hit("Sorte planen");yield return 0;  // ↳ Löst „Eintrag sort.cox“ im Test aus
        Must(Proposed(new(1,1)).Cultivar=="sort.cox"&&V.F.Money==32,"Planung");  // ↳ Prüft „Planung“
        World.Focus(new(0,0,1),20);World.Pitch=.87f;World.Yaw=0;yield return 0;  // ↳ Ruft World.Focus auf
        Choose("sapling",1);yield return 0;Plot(-4,1);yield return 0;yield return 0;  // ↳ Ruft Choose auf
        Must(Anchor!=null&&Proposed(Anchor.Value).Cultivar=="sort.discovery","Vorschau");  // ↳ Prüft „Vorschau“
        Shot("obstplan");Hit("Platzieren");Drain();yield return 0;  // ↳ Ruft Shot mit "obstplan" auf
        Must(V.S.Trees.Count==1&&V.F.Money==12.05m,"Echte Pflanzung");  // ↳ Prüft „Echte Pflanzung“
        // The second half explicitly supplies capital so the UI test can focus on the equipment.
        Open("");V.F.Money+=200;  // ↳ Ruft Open mit "" auf
        var result=V.Build("kitchen",new(4,3));Must(result.Ok,result.Message);  // ↳ Initialisiert result mit V.Build("kitchen",new(4,3))
        int stove=V.S.Workshops.Single().Id;  // ↳ Initialisiert stove mit V.S.Workshops.Single().Id
        var tree=V.By(V.S.Trees.Single().Id)!;  // ↳ Initialisiert tree mit V.By(V.S.Trees.Single().Id)!
        for(int i=0;i<18&&V.S.Trees[0].Fruit==0;i++){  // ↳ Wiederholt den Schritt, solange i<18&&V.S.Trees[0].Fruit==0
            if(V.F.Weather!="rain"&&V.S.Trees[0].Moisture<4){Must(V.Order("water",tree.At).Ok,"Wasser");Drain();}  // ↳ Führt den Zweig aus, wenn V.F.Weather!="rain"&&V.S.Trees[0]…
            Must(V.Finish().Ok,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“
        }  // ↳ Ende von Zählschleife
        yield return 0;yield return 0;Shot("obstgarten");  // ↳ Gibt 0 als nächsten Wert aus
        Inspect(tree.Id,false);yield return 0;Hit("Pflücken");Drain();yield return 0;  // ↳ Ruft Inspect auf
        Must(V.F.Amount("apple")==3,"Ernte");  // ↳ Prüft „Ernte“
        Open("preserves");Selected=stove;yield return 0;  // ↳ Ruft Open mit "preserves" auf
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        var saved=ValleyStore.Encode(V);  // ↳ Initialisiert saved mit ValleyStore.Encode(V)
        Hit("Sperre jam 1");yield return 0;Hit("Zutat prüfen");yield return 0;  // ↳ Löst „Sperre jam 1“ im Test aus
        Must(Panel=="flora","Anbauhinweis für fehlende Beeren");  // ↳ Prüft „Anbauhinweis für fehlende Beeren“
        Open("preserves");Selected=stove;yield return 0;Hit("Fisch");yield return 0;  // ↳ Ruft Open mit "preserves" auf
        Hit("Sperre broth 1");yield return 0;Hit("Zutat prüfen");yield return 0;  // ↳ Löst „Sperre broth 1“ im Test aus
        Must(Panel=="fishery","Dorfsee bei fehlendem Fisch");  // ↳ Prüft „Dorfsee bei fehlendem Fisch“
        Open("preserves");Selected=stove;yield return 0;Hit("Apfelrezepte");yield return 0;  // ↳ Ruft Open mit "preserves" auf
        Must(!Ui.Named("Kochen apfelmus 1"),"Kein Kochen ohne Gebinde");  // ↳ Prüft „Kein Kochen ohne Gebinde“
        Hit("Sperre apfelmus 1");yield return 0;Hit("Rezeptgüte 2");yield return 0;  // ↳ Löst „Sperre apfelmus 1“ im Test aus
        Must(!Ui.HasAction("Rezept ansetzen")&&saved.SequenceEqual(ValleyStore.Encode(V)),"keine Wirkung ohne Glas");  // ↳ Prüft „keine Wirkung ohne Glas“
        Hit("Zurück zum Herd");yield return 0;Hit("Rezept prüfen apfelmus");yield return 0;  // ↳ Löst „Zurück zum Herd“ im Test aus
        Hit("Gebinde prüfen");yield return 0;Must(Panel=="catalog","Zum richtigen Glas");  // ↳ Löst „Gebinde prüfen“ im Test aus
        Ui.Widget<HSlider>("pack.count").Value=6;yield return 0;yield return 0;Shot("glas-regal");  // ↳ Setzt Ui.Widget<HSlider>("pack… auf 6
        Hit("Gebinde kaufen");yield return 0;  // ↳ Löst „Gebinde kaufen“ im Test aus
        foreach(var frame in SettleAndCarry("catalog"))yield return frame;  // ↳ Verarbeitet jedes frame aus SettleAndCarry("catalog")
        Must(V.Packs.Paid==5.13m&&V.Packs.Stored==6,"Mengenrabatt");  // ↳ Prüft „Mengenrabatt“
        Hit("Zur Küche");yield return 0;yield return 0;Shot("obst-kueche");  // ↳ Löst „Zur Küche“ im Test aus
        Hit("Rezept prüfen apfelmus");yield return 0;Hit("Rezeptgüte 0");yield return 0;  // ↳ Löst „Rezept prüfen apfelmus“ im Test aus
        Must(!Ui.HasAction("Rezept ansetzen"),"Falsche Güte");  // ↳ Prüft „Falsche Güte“
        var beforeDetails=ValleyStore.Encode(V);  // ↳ Initialisiert beforeDetails mit ValleyStore.Encode(V)
        Hit("Hofkasse");yield return 0;Hit("Zurück zum Rezept");yield return 0;  // ↳ Löst „Hofkasse“ im Test aus
        Must(Selected==stove&&!Ui.HasAction("Rezept ansetzen"),"Fehlende Güte bleibt ausgewählt");  // ↳ Prüft „Fehlende Güte bleibt ausgewählt“
        Hit("Rezeptgüte 1");yield return 0;Hit("Wasserbuch");yield return 0;Hit("Zurück zum Rezept");yield return 0;  // ↳ Löst „Rezeptgüte 1“ im Test aus
        Must(Selected==stove&&Ui.HasAction("Rezept ansetzen"),"Güte nach Wasserbuch");  // ↳ Prüft „Güte nach Wasserbuch“
        Hit("Zutat prüfen");yield return 0;  // ↳ Löst „Zutat prüfen“ im Test aus
        Must(Panel=="freight"&&V.Packs.Stored==6,"Charge ohne Verbrauch");  // ↳ Prüft „Charge ohne Verbrauch“
        Hit("Zurück zum Rezept");yield return 0;  // ↳ Löst „Zurück zum Rezept“ im Test aus
        Must(Selected==stove&&beforeDetails.SequenceEqual(ValleyStore.Encode(V)),"Küche nach Chargenansicht");  // ↳ Prüft „Küche nach Chargenansicht“
        GD.Print("OK REZEPTRÜCKWEG 3D · gewählte Küche und Güte nach Hofkasse, Wasserbuch und Chargen");  // ↳ Gibt "OK REZEPTRÜCKWEG 3D · gewählte… aus
        Hit("Rezept ansetzen");Drain();yield return 0;  // ↳ Löst „Rezept ansetzen“ im Test aus
        GD.Print("OK REZEPT 3D · fehlendes Glas, richtige Güte, Charge, Hofatlas und Kochauftrag");  // ↳ Gibt "OK REZEPT 3D · fehlendes Glas,… aus
        Must(V.Packs.Stored==5&&V.F.Amount("apple")==1&&V.F.Kitchen.Single().K=="apfelmus","Zutaten");  // ↳ Prüft „Zutaten“
        Must(V.Finish().Ok,"Küchennacht");  // ↳ Prüft „Küchennacht“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Open("preserves");Selected=stove;yield return 0;Hit("Abholen "+V.F.Kitchen.Single().Id);Drain();yield return 0;  // ↳ Ruft Open mit "preserves" auf
        Must(V.F.Amount("apfelmus")==1&&V.Packs.Stored==5,"Laden und Abholung");  // ↳ Prüft „Laden und Abholung“
        Open("");GD.Print("OK HOFATLAS · Suche, Hauszwetschge im Pflanzenbuch, Gerätevergleich, Sortenwahl, 3D-Auftrag, Ernte, fehlendes Glas, 6 × Rabatt, Küche, Laden und Abholung");  // ↳ Ruft Open mit "" auf
        foreach(var frame in FruitGlassChecks())yield return frame;  // ↳ Nach dem Apfelweg die weiteren Obstrezepte im Spiel prüfen.
    }  // ↳ Ende von ContentChecks
}  // ↳ Ende von Main
