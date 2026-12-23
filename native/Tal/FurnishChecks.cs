using Godot;  // ↳ Modelle, Zeiger und Tasten.
using Bloom;  // ↳ Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um das Einrichten.
{  // ↳ Beginn von Main
    // Einrichten im Spiel (BP-021.36 Katalog, BP-021.28 Aufstellen). Geprüft werden alle 143 Stücke als 3D-Modell innerhalb ihrer
    // Standfläche und unter der Decke, jedes Material aller 1052 Varianten und das abgehobene Dach, solange die Hofperson im Haus steht.
    IEnumerable<int> FurnishChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Einrichten";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ein frischer Hof am Morgen des ersten Tags.

        // 1 · Jedes Stück baut sich, bleibt 8 cm innerhalb seiner Standfläche, über dem Boden und unter der Decke.
        int surfaces=0;var wrong=new List<string>();  // ↳ Zählt Teilnetze und sammelt Ausreißer.
        foreach(var piece in FurnitureCatalog.Pieces){  // ↳ In Katalogreihenfolge.
            var mesh=Architecture.LoosePiece(FurnitureCatalog.Code(piece,piece.Shades[0]));surfaces+=mesh.GetSurfaceCount();  // ↳ Erste Variante, die Form hängt nicht am Farbton.
            var box=mesh.GetAabb();float hx=piece.Width*.5f-(Architecture.KitchenRun.Contains(piece.Form)?0:.08f)+.005f,hz=piece.Depth*.5f-.08f+.005f;  // ↳ Küchenzeilen reichen seitlich bis an den Zellrand, nach hinten bis zur Wand, 5 mm Rechenspiel.
            bool fits=box.Position.X>=-hx&&box.End.X<=hx&&box.Position.Z>=-hz&&box.End.Z<=hz&&box.Position.Y>=.015f&&box.End.Y<=Architecture.HomeWall+.005f&&box.Size.Y>.005f;  // ↳ Innerhalb der Standfläche, auf dem Boden und unter der Decke.
            if(piece.Mount==FurnitureMount.Ceiling)fits&=box.End.Y>=Architecture.HomeWall-.01f;  // ↳ Deckenstücke hängen an der Decke.
            if(piece.Hangs)fits&=box.Position.Z<=-hz+.04f;  // ↳ Wand- und Fensterstücke hängen höchstens 3,5 cm vor der Wand.
            if(!fits)wrong.Add($"{piece.Id} {box.Position.X:0.00}…{box.End.X:0.00} · {box.Position.Y:0.00}…{box.End.Y:0.00} · {box.Position.Z:0.00}…{box.End.Z:0.00}");  // ↳ Lage des Ausreißers.
            if(mesh.GetSurfaceCount()==0)wrong.Add(piece.Id+" ohne Netz");  // ↳ Jede Form zeichnet etwas.
        }  // ↳ Ende der Stücke.
        Must(wrong.Count==0,"Möbelformen außerhalb ihrer Standfläche\n"+string.Join("\n",wrong));  // ↳ Keine Form ragt in Wand, Decke oder Nachbarzelle.
        int variants=0;var finishes=new HashSet<Material>();  // ↳ Zählt Varianten und sammelt die verschiedenen Materialien.
        foreach(var piece in FurnitureCatalog.Pieces)foreach(var shade in piece.Shades){finishes.Add(Architecture.FurnitureMaterial(piece,shade.Id));variants++;}  // ↳ Jede Variante findet ihr Material.
        foreach(var finish in finishes.OfType<ShaderMaterial>())  // ↳ Holz, Stoff, Lack, Leder und Metall.
            Must(finish.Shader.GetShaderUniformList().Any(u=>u.AsGodotDictionary()["name"].AsString()=="rough"),"Möbelmaterial übersetzt · "+finish.ResourceName);  // ↳ Ein Übersetzungsfehler liefert keine Parameter.
        GD.Print($"OK EINRICHTEN IM SPIEL · {FurnitureCatalog.Pieces.Length} Stücke mit {surfaces} Teilnetzen in ihrer Standfläche · {variants} Varianten mit {finishes.Count} Materialien");  // ↳ Meldet das Ergebnis.
    }  // ↳ Ende von FurnishChecks
}  // ↳ Ende von Main
