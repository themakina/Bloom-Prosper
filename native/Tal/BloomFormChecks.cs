using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Rosen, Lilien, Zinnien und Schmuckkörbchen als Schnittblumen im Bild (BP-035.04): eigene Gestalt im Beet, Blüten erst zur Ernte,
    // eigene Vase und eigener Korb je Blumenart, dazu Strauß über Handel und Floristik bis zum Verkauf und zum Gartentisch.
    // Wiesenblumen über die Standortansicht der eigenen Wiese bis zum verkauften Wiesenstrauß. Dass die Landschaft
    // geschnittene Blüten ausblendet, prüft die Mahdprobe der Landschaft über denselben Zähler (CoverRevision).
    // Einzeln mit --tal-schnittblumen, im vollen Clientlauf nach den Fruchtformen.
    IEnumerable<int> CutFlowerChecks(){  // ↳ Definiert CutFlowerChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");  // ↳ Lehnt die Eingabe ab, wenn kein Testhof läuft
        phase="Blütenformen";  // ↳ Setzt phase auf "Blütenformen"
        (int Corners,float Height,int Blossom) Measure(string key,int stage,int variant){  // ↳ Misst ein Beet der Kultur in einem Wuchsstand
            var bed=Crops.Model(key,stage,false,false,variant,0);  // ↳ Dasselbe geteilte Modell wie im Spiel
            try{  // ↳ Gibt das Beet auch bei einem Fehler frei
                var mesh=bed.GetNode<MeshInstance3D>("Kultur").Mesh;  // ↳ Pflanzen ohne Krume
                using var arrays=mesh.SurfaceGetArrays(0);  // ↳ Liest die Eckpunkte des Netzes
                var colours=arrays[(int)Mesh.ArrayType.Color].AsColorArray();  // ↳ Farbe jeder Ecke
                int blossom=colours.Count(c=>key switch{"rose"=>c.R>.45f&&c.R>2.2f*c.G&&c.B<.4f,"lily"=>c.R>.85f&&c.G>.85f&&c.B>.8f,_=>c.R>.5f&&c.R>1.6f*c.G});  // ↳ Rote Rosen-, weiße Lilien- oder kräftig gefärbte Zungenblüten der Korbblütler
                return(colours.Length,mesh.GetAabb().Size.Y,blossom);  // ↳ Ecken, Höhe und Blütenecken
            }finally{bed.Free();}  // ↳ Ende von geschützter Abschnitt
        }  // ↳ Ende von Measure
        var sizes=new List<string>();  // ↳ Gemessene Höhen für die Ausgabe
        foreach(var (key,habit) in new[]{("rose","basil"),("lily","chive"),("zinnia","basil"),("cosmos","chive")}){  // ↳ Jede Schnittblume gegen die Wuchsform, die sie sonst geliehen hätte
            var borrowed=Measure(habit,4,0);  // ↳ Die Wuchsform, die die Art vorher geliehen hätte
            for(int v=0;v<4;v++){  // ↳ Alle vier Beetvarianten
                var young=Measure(key,2,v);var bud=Measure(key,3,v);var ripe=Measure(key,4,v);  // ↳ Jung, mit Knospen und erntereif
                Must(young.Blossom==0&&ripe.Blossom>bud.Blossom&&ripe.Blossom>0,$"Blüten erst zur Ernte {key} {v} · {young.Blossom}/{bud.Blossom}/{ripe.Blossom}");  // ↳ Junge Pflanzen tragen keine Blüten
                Must(ripe.Height>young.Height*1.25f&&ripe.Height>.6f,$"Wuchshöhe {key} {v} · {young.Height:0.00}/{ripe.Height:0.00}");  // ↳ Die Pflanzen wachsen sichtbar in die Höhe
                Must(ripe.Corners!=borrowed.Corners&&Mathf.Abs(ripe.Height-borrowed.Height)>.1f,$"Eigene Gestalt statt {habit} · {key} {v}");  // ↳ Keine geliehene Wuchsform mehr
                if(v==0)sizes.Add($"{Valley.Content.Goods[key].Name} {ripe.Height*100:0} cm");  // ↳ Höhe der ersten Variante
            }  // ↳ Ende der Varianten
        }  // ↳ Ende der Schnittblumen
        var vases=new Dictionary<string,Mesh>();  // ↳ Volle Vase je Blumenart
        foreach(string flower in Valley.CutFlowers){  // ↳ Alle Arten, die sich binden lassen
            int previous=int.MaxValue;  // ↳ Jeder verwelkte Stiel nimmt sichtbare Geometrie mit
            for(int count=Bouquet.Size;count>0;count--){  // ↳ Drei, zwei und ein Stiel
                var vase=Architecture.TableVase(flower,count,true,VaseSpot.Original);  // ↳ Derselbe Knoten wie auf dem Terrassentisch an der ursprünglichen Stelle
                try{  // ↳ Gibt den Knoten auch bei einem Fehler frei
                    int corners=vase.Mesh.GetFaces().Length;  // ↳ Zählt die Dreiecksecken
                    Must(corners>0&&corners<previous,$"Vase {flower} mit {count} Stielen");previous=corners;  // ↳ Weniger Stiele, weniger Geometrie
                    if(count==Bouquet.Size)vases[flower]=vase.Mesh;  // ↳ Merkt die volle Vase
                }finally{vase.Free();}  // ↳ Das Netz bleibt im gemeinsamen Speicher
            }  // ↳ Ende der Stielzahl
        }  // ↳ Ende der Blumenarten
        Must(vases.Values.Distinct().Count()==Valley.CutFlowers.Length,"Eigene Vase je Blumenart");  // ↳ Keine Art zeigt die Blüten einer anderen
        var baskets=new List<Mesh>();  // ↳ Körbe in der Auslage am Hofstand
        foreach(string flower in Valley.CutFlowers){  // ↳ Alle Blumenarten
            var stand=Architecture.Model("stand",3,flower);  // ↳ Hofstand mit drei Bund in der Auslage
            try{  // ↳ Gibt den Hofstand auch bei einem Fehler frei
                var display=stand.GetNode<MultiMeshInstance3D>("Auslage").Multimesh;  // ↳ Die Auslage teilt ein Netz je Ware
                Must(display.InstanceCount==3&&display.Mesh.GetFaces().Length>0,"Auslage "+flower);  // ↳ Drei sichtbare Bund
                baskets.Add(display.Mesh);  // ↳ Merkt das Netz des Bunds
            }finally{stand.Free();}  // ↳ Ende von geschützter Abschnitt
        }  // ↳ Ende der Blumenarten
        Must(baskets.Distinct().Count()==baskets.Count,"Eigener Bund je Blumenart");  // ↳ Rosen und Lilien liegen nicht als Lavendel aus
        GD.Print($"OK BLÜTENFORMEN · {string.Join(", ",sizes)} in vier Beetvarianten, Knospen ab dem dritten Stand, offene Blüten zur Ernte, eigene Vase und eigener Bund je Blumenart");  // ↳ Gibt die gemessenen Formen aus
        phase="Rosenstrauß";  // ↳ Setzt phase auf "Rosenstrauß"
        var farm=Valley.Create(263);  // ↳ Fester Testhof mit allen Haushalten
        farm.F.Money=250;  // ↳ Deckt im Test den Hofstand
        Must(farm.Build("stand",new Cell(0,5)).Ok,"Eigener Hofstand");  // ↳ Verkauf ohne Dorfweg
        foreach(var buyer in farm.Buyers)buyer.Wallet=200;  // ↳ Jeder Haushalt kann bezahlen
        farm.F.House["rose"][2]=Bouquet.Size;  // ↳ Drei Rosen in Premium im Haus
        for(int i=0;i<Bouquet.Size;i++)farm.S.Lots.Add(new(farm.F.Next++,"rose",2,1,farm.F.Day,farm.F.Day+Valley.ShelfLife("rose")-1));  // ↳ Je Stiel eine Charge mit echter Haltbarkeit
        LoadWorld(farm);yield return 0;  // ↳ Lädt den Hof
        var before=ValleyStore.Encode(V);  // ↳ Stand vor der Auswahl
        Open("shop");yield return 0;Hit("Charge rose 2");yield return 0;  // ↳ Wählt die Rosen im Handel
        Must(Ui.HasAction("Floristik"),"Floristik für Rosen");  // ↳ Rosen führen wie Lavendel zur Floristik
        Hit("Floristik");yield return 0;yield return 0;  // ↳ Öffnet die Floristik mit dem Rosenbild
        int controls=Ui.AuditPremium();  // ↳ Prüft alle Bedienflächen der Floristik
        Must(Ui.HasAction("Strauß binden")&&before.SequenceEqual(ValleyStore.Encode(V)),"Vorschau ohne Buchung");  // ↳ Erst der Klick reserviert die Stiele
        Hit("Strauß binden");yield return 0;  // ↳ Bindet den Strauß am Haus
        Must(V.S.Bouquet is {K:"rose",Phase:BouquetPhase.Binding}&&V.FreeForSale("rose",2)==0,"Rosen reserviert");  // ↳ Alle drei Stiele sind gebunden
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;  // ↳ Schließt die Arbeit im geladenen Spiel ab
        Open("shop");yield return 0;Hit("Floristik");yield return 0;yield return 0;  // ↳ Zurück zum gebundenen Strauß
        controls+=Ui.AuditPremium();  // ↳ Prüft die Verkaufsansicht
        int stall=V.S.Sites.Single(site=>site.Kind=="stand").Id;  // ↳ Der eigene Hofstand
        var quote=V.BouquetOffer(stall)!;  // ↳ Gebot für den Rosenstrauß, die Probe prüft es gleich auf null
        Must(quote!=null&&Ui.HasAction("Strauß verkaufen"),"Rosenstrauß zum Verkauf");  // ↳ Verkauf am Hofstand
        decimal money=V.F.Money;  // ↳ Kasse vor dem Verkauf
        Hit("Strauß verkaufen");yield return 0;  // ↳ Die Figur bringt den Strauß zum Hofstand
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;  // ↳ Übergabe im geladenen Spiel
        Must(V.S.Bouquet==null&&V.F.Money==money+quote!.Price,"Rosenstrauß bezahlt");  // ↳ Bezahlt wird bei der Übergabe
        GD.Print($"OK ROSENSTRAUSS 3D · drei Rosen in Premium über Handel und Floristik gebunden und am Hofstand für {quote!.Price:0.00} € verkauft, Laden nach jedem Schritt, {controls} Bedienflächen");  // ↳ Protokolliert den Weg
        phase="Lilienvase";  // ↳ Setzt phase auf "Lilienvase"
        var garden=Example();var seat=garden.S.Sites.Single(b=>b.Kind=="terrace"&&b.Owner==0);  // ↳ Der Schaugarten hat einen Gartentisch
        garden.F.House["lily"][1]=Bouquet.Size;  // ↳ Drei Lilien im Haus
        for(int i=0;i<Bouquet.Size;i++)garden.S.Lots.Add(new(garden.F.Next++,"lily",1,1,garden.F.Day,garden.F.Day+Valley.ShelfLife("lily")-1));  // ↳ Frisch geschnittene Stiele
        LoadWorld(garden);Open("");Paused=true;yield return 0;  // ↳ Hält die Uhr an
        var plan=V.PlanBouquet("lily",1,out var reason);  // ↳ Wählt die drei Stiele
        Must(plan!=null&&V.TieBouquet(plan).Ok,"Lilien binden · "+reason);Drain();yield return 0;  // ↳ Bindet am Haus
        foreach(var step in VaseMenu(seat.Id,"vase_set"))yield return step;  // ↳ Über das Weltmenü auf den Gartentisch
        Drain();yield return 0;  // ↳ Die Figur stellt die Vase auf
        Must(World.VaseAt(seat.Id) is {} shown&&shown.IsVisibleInTree()&&shown.Mesh==vases["lily"]&&V.TableFlowers(seat.Id,out int stems)=="lily"&&stems==Bouquet.Size,"Lilienvase auf dem Gartentisch");  // ↳ Die volle Lilienvase steht sichtbar
        GD.Print("OK LILIENVASE 3D · drei Lilien über das Weltmenü auf den Gartentisch, eigenes Vasennetz");  // ↳ Protokolliert den Weg
        phase="Wiesenstrauß";  // ↳ Setzt phase auf "Wiesenstrauß"
        var lawn=Valley.Create(263);lawn.F.Money=250;  // ↳ Unveränderte Startwiese im Frühling
        Must(lawn.Build("stand",new Cell(0,5)).Ok,"Hofstand für den Wiesenstrauß");  // ↳ Verkauf ohne Dorfweg
        foreach(var buyer in lawn.Buyers)buyer.Wallet=200;  // ↳ Jeder Haushalt kann bezahlen
        LoadWorld(lawn);yield return 0;  // ↳ Baut Karte und Landschaft aus demselben Spielstand
        bool Rich(Cell p)=>V.MeadowAllowed(p)&&V.FloraAt(p) is {Flowers:>=Valley.WildflowerBloom,Height:>=40};  // ↳ Ein blühendes Feld für einen Stiel
        var spot=(from z in Enumerable.Range(-11,22) from x in Enumerable.Range(-11,22) let c=new Cell(x,z)  // ↳ Feste Suchreihenfolge über den eigenen Grund
                  where !V.DandelionSite(c)&&Enumerable.Range(-1,3).All(dz=>Enumerable.Range(-1,3).All(dx=>Rich(c.Offset(dx,dz))))&&V.CanTend("wildflowers",c).Ok  // ↳ Neun blühende Felder in Armreichweite, kein Löwenzahn
                  select c).First();  // ↳ Die erste passende Stelle
        int grade=Valley.WildflowerGrade(V.WildflowerPatch(spot).Sum(p=>V.FloraAt(p).Flowers)/Valley.WildflowerStems);  // ↳ Erwartete Güte aus der mittleren Blüte
        Hit("Karte");yield return 0;Hit("Vegetation");yield return 0;  // ↳ Öffnet die echte Vegetationskarte
        Ui.OpenNature(spot);yield return 0;  // ↳ Standortansicht der gewählten Wiesenstelle
        int meadowControls=Ui.AuditPremium();  // ↳ Prüft alle Bedienflächen der Standortansicht
        Must(Ui.HasAction("Wiesenblumen schneiden")&&!Ui.HasAction("Löwenzahn pflücken"),"Blumenschnitt statt Löwenzahn");  // ↳ Hier wächst kein Löwenzahn
        Hit("Wiesenblumen schneiden");  // ↳ Erteilt den Auftrag über den Knopf
        Must(V.Busy&&!V.Order("wildflowers",spot).Ok,"Wiesenblumen nicht doppelt beauftragen");  // ↳ Ein Gang zur Zeit
        Drain();yield return 0;  // ↳ Die Figur geht hin und schneidet
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Prüft den Schnitt im geladenen Spiel
        Must(V.S.Lots.Single(l=>l.K==Valley.Wildflower) is {N:Valley.WildflowerStems} picked&&picked.Q==grade,"Drei Stiele in der erwarteten Güte");  // ↳ Eine Charge mit drei Stielen
        Open("shop");yield return 0;Hit($"Charge {Valley.Wildflower} {grade}");yield return 0;  // ↳ Wählt die Wiesenblumen im Handel
        Must(Ui.HasAction("Floristik"),"Floristik für Wiesenblumen");  // ↳ Wiesenblumen führen wie Rosen zur Floristik
        Hit("Floristik");yield return 0;yield return 0;  // ↳ Öffnet die Floristik mit dem Bild der Wiesenblumen
        meadowControls+=Ui.AuditPremium();  // ↳ Prüft die Floristik
        Must(Ui.HasAction("Strauß binden"),"Wiesenstrauß binden");  // ↳ Drei Stiele genügen
        Hit("Strauß binden");yield return 0;  // ↳ Bindet den Strauß am Haus
        Must(V.S.Bouquet is {K:Valley.Wildflower,Phase:BouquetPhase.Binding},"Wiesenblumen gebunden");  // ↳ Alle drei Stiele sind reserviert
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;  // ↳ Schließt die Arbeit im geladenen Spiel ab
        Open("shop");yield return 0;Hit("Floristik");yield return 0;yield return 0;  // ↳ Zurück zum gebundenen Strauß
        int meadowStall=V.S.Sites.Single(site=>site.Kind=="stand").Id;  // ↳ Der eigene Hofstand
        var offer=V.BouquetOffer(meadowStall);  // ↳ Gebot für den Wiesenstrauß
        Must(offer!=null&&Ui.HasAction("Strauß verkaufen"),"Wiesenstrauß zum Verkauf");  // ↳ Verkauf am Hofstand
        decimal cash=V.F.Money;  // ↳ Kasse vor dem Verkauf
        Hit("Strauß verkaufen");yield return 0;  // ↳ Die Figur bringt den Strauß zum Hofstand
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;  // ↳ Übergabe im geladenen Spiel
        Must(V.S.Bouquet==null&&V.F.Money==cash+offer!.Price,"Wiesenstrauß bezahlt");  // ↳ Bezahlt wird einmal bei der Übergabe
        GD.Print($"OK WIESENSTRAUSS 3D · Standortansicht der Wiese, drei Stiele in Güte {Valley.Content.Quality[grade]} geschnitten, über Handel und Floristik gebunden und am Hofstand für {offer!.Price:0.00} € verkauft, Laden nach jedem Schritt, {meadowControls} Bedienflächen");  // ↳ Protokolliert den Weg
    }  // ↳ Ende von CutFlowerChecks
}  // ↳ Ende von Main
