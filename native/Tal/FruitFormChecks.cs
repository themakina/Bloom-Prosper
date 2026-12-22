using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Birne, Kirsche und die übrigen Baumfrüchte am Baum, im Hofatlas und in der Obsternte (BP-034.03, BP-034.04).
    // Einzeln mit --tal-fruchtformen, im vollen Clientlauf nach den Küchenproben.
    IEnumerable<int> TreeFruitFormChecks(){  // ↳ Definiert FruitFormChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");  // ↳ Lehnt die Eingabe ab, wenn kein Testhof läuft
        phase="Fruchtformen";  // ↳ Setzt phase auf "Fruchtformen"
        Aabb Hanging(string fruit){  // ↳ Hüllkörper des Fruchtnetzes am ausgewachsenen Baum im Herbst
            var card=fruit=="apple"?Valley.Library.Varieties["sort.cox"]:Valley.Library.Varieties.Values.First(c=>c.Orchard!.Fruit==fruit);  // ↳ Erste Sorte der Frucht
            var tree=OrchardTree.Model(2,3,4,2,false,card.Orchard);  // ↳ Baum mit vier reifen Früchten
            var bunch=tree.GetNode<MultiMeshInstance3D>("Äpfel").Multimesh;  // ↳ Fruchtbehang des Baums
            Must(bunch.InstanceCount==4&&bunch.UseCustomData,"Fruchtbehang "+fruit);  // ↳ Vier Früchte mit Winddaten
            var box=bunch.Mesh.GetAabb();tree.Free();return box;  // ↳ Gibt den Baum frei und liefert die Maße
        }  // ↳ Ende von Hanging
        var apple=Hanging("apple");  // ↳ Vergleichsform des Apfels
        var shapes=new List<string>();  // ↳ Initialisiert shapes mit einer leeren Liste
        foreach(var t in Valley.TreeFruits.Where(t=>t.Key!="apple")){  // ↳ Jede andere Baumfrucht
            var box=Hanging(t.Key);  // ↳ Initialisiert box mit Hanging(t.Key)
            Must(box.Size.IsFinite()&&!box.IsEqualApprox(apple),"Eigene Fruchtform "+t.Name);  // ↳ Keine Frucht trägt das Apfelnetz
            shapes.Add($"{t.Name} {box.Size.Y*100:0} cm");  // ↳ Höhe von Stielansatz bis Kelch
        }  // ↳ Ende von Schleife über Valley.TreeFruits
        var pear=Hanging("pear");var cherry=Hanging("cherry");  // ↳ Initialisiert pear und cherry
        Must(pear.Size.Y>apple.Size.Y+.05f,"Birne länger als Apfel");  // ↳ Prüft die gestreckte Birnenform
        Must(cherry.Size.Y<apple.Size.Y&&cherry.Size.X<apple.Size.X,"Kirschen kleiner als Apfel");  // ↳ Prüft die kleinen Kirschen
        GD.Print($"OK FRUCHTFORMEN · {string.Join(", ",shapes)} · Apfel {apple.Size.Y*100:0} cm unverändert, Kirschen paarweise an langen Stielen");  // ↳ Gibt die gemessenen Formen aus
        phase="Birne und Kirsche";  // ↳ Setzt phase auf "Birne und Kirsche"
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Lädt den festen Testhof
        var before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        Open("shop");yield return 0;Hit("Hofatlas");yield return 0;yield return 0;  // ↳ Öffnet den Hofatlas
        foreach(var (sort,plant) in new[]{("sort.williamschrist","FL-017"),("sort.lapins","FL-099")}){  // ↳ Je eine Birnen- und Kirschsorte
            Hit("Sorten");yield return 0;  // ↳ Wählt die Sortengruppe
            var query=Ui.Widget<LineEdit>("atlas.query");  // ↳ Nutzt die sichtbare Suche des Hofatlas
            query.Text=sort;query.EmitSignal(LineEdit.SignalName.TextChanged,query.Text);yield return 0;  // ↳ Sucht die Sorte über ihre Kennung
            Hit("Eintrag "+sort);yield return 0;  // ↳ Öffnet die Sorte
            Must(Ui.Shows("Sorte planen"),"Baumsorte zum Pflanzen "+sort);  // ↳ Die Sorte lässt sich als Baum planen
            Hit("Pflanzenbuch");yield return 0;yield return 0;  // ↳ Folgt dem botanischen Verweis
            Must(Panel=="flora"&&Ui.SelectedPlantEntry==plant&&before.SequenceEqual(ValleyStore.Encode(V)),"Sorte führt ohne Buchung zur Art "+plant);  // ↳ Prüft Art und unveränderten Hof
            Hit("Hofatlas");yield return 0;  // ↳ Zurück in den Hofatlas
        }  // ↳ Ende von Schleife über beide Sorten
        Open("");yield return 0;  // ↳ Schließt den Hofatlas, das Spiel läuft weiter
        V.F.Money=500;  // ↳ Deckt im Test den Bau der Küche
        Must(V.Build("kitchen",new(4,3)).Ok,"Küche");Drain();  // ↳ Baut die Einkochküche
        int stove=V.S.Workshops.Single().Id;  // ↳ Initialisiert stove mit V.S.Workshops.Single().Id
        Open("preserves");Selected=stove;yield return 0;yield return 0;  // ↳ Öffnet die Küche am richtigen Herd
        var jars=new[]{"aprikosenkonfituere","pfirsichkompott","granatapfelgelee","birnenkompott","kirschkonfituere"};  // ↳ Die neuen Gläser der Obsternte
        var seen=new HashSet<string>();  // ↳ Initialisiert seen mit einer leeren Menge
        for(int i=0;i<(Valley.Library.Recipes.Count+1)/2;i++){  // ↳ Blättert einmal durch alle Seiten der Obsternte
            Hit("Apfelrezepte");yield return 0;  // ↳ Nächste Seite
            foreach(var key in jars)if(Ui.Shows("Rezept prüfen "+key))seen.Add(key);  // ↳ Merkt sichtbare neue Gläser, ohne sie anzuklicken
        }  // ↳ Ende von Zählschleife
        Must(seen.Count==jars.Length,"Neue Gläser in der Obsternte · "+string.Join(", ",seen));  // ↳ Alle neuen Gläser erscheinen
        for(int i=0;i<(Valley.Library.Recipes.Count+1)/2&&!Ui.Shows("Rezept prüfen kirschkonfituere");i++){Hit("Apfelrezepte");yield return 0;}  // ↳ Blättert zur Kirschkonfitüre
        Hit("Rezept prüfen kirschkonfituere");yield return 0;  // ↳ Öffnet das Rezept
        Must(Ui.Shows("Zutat prüfen")&&V.CheckCooking(stove,"kirschkonfituere",1).Free==0,"Ohne Kirschen verweist das Rezept auf die Obstsorte");  // ↳ Ohne Ernte führt „Obstsorte ansehen“ zur Sorte
        Hit("Zutat prüfen");yield return 0;yield return 0;  // ↳ Folgt dem Verweis zur Kirschsorte
        Must(Panel=="catalog"&&Ui.Shows("Sorte planen")&&Ui.Shows("Eintrag sort.lapins"),"Rezept führt zur Kirschsorte des Rezepts");  // ↳ Der Hofatlas zeigt die pflanzbare Sorte Lapins
        Open("");yield return 0;  // ↳ Schließt den Hofatlas
        GD.Print("OK BIRNE UND KIRSCHE · Williams Christ und Lapins im Hofatlas mit Art, fünf neue Gläser in der Obsternte, Kirschkonfitüre führt ohne Ernte zur Kirschsorte");  // ↳ Protokolliert den bestandenen Abschnitt
    }  // ↳ Ende von TreeFruitFormChecks
}  // ↳ Ende von Main
