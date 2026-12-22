using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class WorldView  // ↳ Die Einbautenprobe liest Regal und Rinne direkt am sichtbaren Schuppenmodell.
{  // ↳ Beginn der Ergänzung
    internal Node3D? ModelOf(int id)=>view.TryGetValue(id,out var item)?item.model:null;  // ↳ Aktuelles Modell eines Standorts, nach dem Abräumen keines.
}  // ↳ Ende der Ergänzung

public partial class Main  // ↳ Ergänzt Main um die Probe der Einbauten
{  // ↳ Beginn von Main
    // BP-021.32 · Einbauten am Geräteschuppen mit echten Mausklicks: Der Rechtsklick auf den Schuppen öffnet das
    // Weltmenü. Ohne Teile sind „Kistenregal einbauen“ und „Traufrinne einbauen“ gesperrt und erklären den Weg zum
    // Fachmarkt. Nach dem Einkauf plant der Klick auf die Zeile den Einbau, das Modell zeigt danach Regal und Rinne
    // im Rand hinter der Rückwand. Laden und der Ausbau über dasselbe Menü stellen Modell und Teile wieder her.
    IEnumerable<int> FittingChecks(){  // ↳ Definiert FittingChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Lehnt die Probe außerhalb des Testhofs ab
        phase="Einbauten";  // ↳ Setzt phase auf "Einbauten"
        Open("");LoadWorld(Valley.Create(263));V.F.Money=900;Paused=true;yield return 0;  // ↳ Frischer Testhof mit Geld für Schuppen und Teile, die Uhr steht zwischen den Klicks
        int id=V.F.Next;bool built=false;  // ↳ Der neue Schuppen bekommt die nächste freie Nummer
        for(int ring=2;ring<=30&&!built;ring++)  // ↳ Sucht in Ringen um die Hofmitte den ersten freien Platz
            for(int x=-ring;x<=ring&&!built;x++)  // ↳ Spalten im Ring
                for(int z=-ring;z<=ring&&!built;z++)  // ↳ Zeilen im Ring
                    built=Math.Max(Math.Abs(x),Math.Abs(z))==ring&&V.Build("shed",new(x,z),0,0,1).Ok;  // ↳ Der echte Baubefehl stellt einen Schuppen mit zwei Feldern auf
        Must(built&&V.By(id) is {Kind:"shed",Bays:2},"Schuppen mit zwei Feldern");  // ↳ Prüft „Schuppen mit zwei Feldern“
        var shed=V.By(id)!;  // ↳ Der Standort bleibt beim Laden unter derselben Nummer erreichbar
        int capacity=V.F.Capacity(false);  // ↳ Lagerplätze mit leerem Schuppen
        int target=id;  // ↳ Haus, an dem Menü und Zählung gerade arbeiten, zuerst der Schuppen
        int Shown(string name)=>World.ModelOf(target) is {} model?model.FindChildren("*"+name+"*","",false,false).Count:-1;  // ↳ Zählt Regale oder Rinnen am sichtbaren Modell
        IEnumerable<int> Menu(){  // ↳ Öffnet das Weltmenü mit einem echten Rechtsklick auf den Schuppen
            Open("");World.Follow=false;World.Focus(WorldView.Locate(V.By(target)!),16);World.Pitch=.8f;World.Yaw=0;World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Schuppen mittig im Bild
            var point=World.Eye.UnprojectPosition(World.OnGround(WorldView.Locate(V.By(target)!)));  // ↳ Bildpunkt über der Mitte des Schuppens
            Must(!Ui.Covered(point),"Schuppen frei anklickbar");  // ↳ Keine Karte liegt über dem Schuppen
            Mouse(point,MouseButton.Right);yield return 0;  // ↳ Rechtsklick wie im Spiel
            Must(Panel=="context"&&Target?.Id==target,"Rechtsklick auf "+V.By(target)!.Spec.Name);  // ↳ Prüft „Rechtsklick auf den Schuppen“
            Ui.AuditWorldMenu(V.ActionsAt(target,Crop,Density),V.By(target)!.Spec.Name);  // ↳ Zeilen, Sperren, Hilfetexte und Klickflächen wie im Katalog
        }  // ↳ Ende von Menu
        WorldAction Row(string key)=>V.ActionsAt(target,Crop,Density).Single(a=>a.Key==key);  // ↳ Genau eine Menüzeile je Schlüssel
        IEnumerable<int> Click(string key){  // ↳ Klickt die Menüzeile und wartet, bis die Hofperson fertig ist
            foreach(var frame in Menu())yield return frame;  // ↳ Öffnet das Weltmenü
            var row=Row(key);  // ↳ Initialisiert row mit der Menüzeile
            Must(row.Ready,row.Label+" frei · "+row.Reason);  // ↳ Die Zeile muss ausführbar sein
            Mouse(Ui.MenuPoint(row.Label));yield return 0;  // ↳ Klick auf die Zeile
            Must(Panel==""&&V.Player.Jobs.Count==1&&V.Player.Jobs[0].Id==target&&!NoteFailed,row.Label+" geplant · "+V.Message);  // ↳ Der Klick plant genau einen Auftrag am Schuppen und schließt das Menü
            double start=Clock;Drain();yield return 0;yield return 0;  // ↳ Montage abwarten, das Modell zieht im nächsten Bild nach
            Must(Math.Abs(Clock-start-row.Minutes)<=.5,$"{row.Label} · {Clock-start:0.0} statt {row.Minutes:0.0} min");  // ↳ Weg und Arbeit wie angekündigt
        }  // ↳ Ende von Click

        // Ohne Teile: beide Einbauten gesperrt, der Klick erklärt den Sperrgrund mit dem Weg zum Fachmarkt.
        foreach(var frame in Menu())yield return frame;  // ↳ Öffnet das Weltmenü
        var rack=Row("fit:innen.regal");var gutter=Row("fit:modul.trauf");  // ↳ Beide Einbauzeilen
        Must(!rack.Ready&&rack.Reason.EndsWith("Bauteile gibt es im Fachmarkt.",StringComparison.Ordinal)&&!gutter.Ready&&Shown("Kistenregal")==0,"Ohne Teile gesperrt · "+rack.Reason);  // ↳ Sperrgrund nennt den Fachmarkt
        Mouse(Ui.MenuPoint(rack.Label));yield return 0;  // ↳ Klick auf die gesperrte Zeile
        Must(Ui.Explaining&&Panel=="context"&&V.Player.Jobs.Count==0,"Sperrgrund öffnet die Erklärung");  // ↳ Prüft „Sperrgrund öffnet die Erklärung“
        Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;  // ↳ Prüft die Erklärung und kehrt zurück
        Must(!Ui.Explaining&&Panel=="context"&&V.Player.Jobs.Count==0,"Rückkehr zum Menü ohne Auftrag");  // ↳ Prüft „Rückkehr zum Menü ohne Auftrag“

        // Einkauf im Fachmarkt: Teile für zwei Regale und eine Rinne.
        Open("");var offer=V.QuoteBasket([new("stoff.holz",4),new("stoff.stahl",2),new("modul.trauf",1),new("netz.speicher",2),new("netz.ventil",1)]);  // ↳ Initialisiert offer mit dem Angebot des Fachmarkts
        Must(offer.Block==""&&Act(V.Checkout(offer))&&Act(V.CollectGoods()),"Teile gekauft · "+offer.Block);  // ↳ Bezahlen und Abholen
        Drain();yield return 0;  // ↳ Die Teile landen im Hauslager
        Must(V.InStore("stoff.holz")==4&&V.InStore("stoff.stahl")==2&&V.InStore("modul.trauf")==1&&V.InStore("netz.speicher")==2&&V.InStore("netz.ventil")==1,"Teile im Hauslager");  // ↳ Prüft „Teile im Hauslager“
        decimal cash=V.F.Money;  // ↳ Ab hier fließt kein Geld mehr

        // Einbau über das Menü: ein Regal, eine Rinne. Das Modell zeigt beide, die Lagerplätze steigen um zehn.
        foreach(var frame in Click("fit:innen.regal"))yield return frame;  // ↳ Baut das erste Regal ein
        Must(V.FittedCount(id,"innen.regal")==1&&V.F.Capacity(false)==capacity+10&&Shown("Kistenregal")==1&&Shown("Traufrinne")==0,  // ↳ Regal im Bestand und im Modell
            $"Kistenregal eingebaut · {Shown("Kistenregal")} Regale im Modell");  // ↳ Nennt die Zahl bei einer Abweichung
        foreach(var frame in Click("fit:modul.trauf"))yield return frame;  // ↳ Baut die Rinne ein
        foreach(var frame in Click("fit:innen.regal"))yield return frame;  // ↳ Baut das zweite Regal ein
        Must(V.GutterLitres==12&&V.F.Capacity(false)==capacity+20&&Shown("Kistenregal")==2&&Shown("Traufrinne")==1&&V.F.Money==cash,  // ↳ Zwei Regale, eine Rinne, kein Geld
            $"Zwei Regale und eine Rinne im Modell · {V.GutterLitres} l, {V.F.Capacity(false)-capacity} Plätze, {Shown("Kistenregal")} Regale, {Shown("Traufrinne")} Rinnen, {cash-V.F.Money} €");  // ↳ Nennt die Werte bei einer Abweichung
        foreach(var frame in Menu())yield return frame;  // ↳ Beide Felder tragen ein Regal
        Must(!V.ActionsAt(id,Crop,Density).Any(a=>a.Key=="fit:innen.regal")&&Row("unfit:innen.regal").Ready&&!Row("fit:modul.trauf").Ready,"Volles Regalfeld, Rinne ohne Teile");  // ↳ Kein drittes Regal, die zweite Rinne fehlt im Hauslager

        // Lage im Modell: Regale, Kisten und Rinne bleiben in der Fläche des Schuppens und hinter seiner Rückwand.
        var shell=World.ModelOf(id)!;float half=shed.Bays*2,deep=shed.Rows*1.5f,back=-(shed.Rows*3-.72f)*.5f;  // ↳ Fläche von zwei Feldern zu 4 × 3 m, Rückwand des Modells
        int parts=0;  // ↳ Zählt die geprüften Einbauten
        foreach(var piece in shell.GetChildren().OfType<Node3D>().Where(n=>n.Name.ToString().Contains("Kistenregal")||n.Name.ToString().Contains("Traufrinne"))){  // ↳ Alle Einbauten am Modell
            var box=Extent(piece);parts++;  // ↳ Umfang samt Kisten in Modellkoordinaten
            Must(box.Position.X>=-half&&box.End.X<=half&&box.Position.Z>=-deep&&box.End.Z<=back-.04f&&box.Position.Y>=-.001f,$"{piece.Name} außerhalb der Fläche · {box}");  // ↳ Innerhalb der eigenen Felder, nicht in der Wand
        }  // ↳ Ende der Lageprüfung
        Must(parts==3,"Drei Einbauten am Modell");  // ↳ Prüft „Drei Einbauten am Modell“
        if(pictures){  // ↳ Nur im Bildlauf: Blick auf die Rückseite mit Regalen, Kisten und Rinne
            Open("");World.Focus(WorldView.Locate(V.By(id)!)+new Vector3(0,1.1f,0),9);World.Pitch=.24f;World.Yaw=Mathf.Pi*.84f;World.Camera(V,0,true);SwitchPhoto();  // ↳ Schräg von hinten, ohne Bedienleiste
            yield return 0;yield return 0;yield return 0;Shot("einbauten");SwitchPhoto();yield return 0;  // ↳ Haltepunkt für die Sichtprüfung mit --tal-diagnose=einbauten
        }  // ↳ Ende des Bildlaufs

        // Laden: Einbauten, Lagerplätze und Modell bleiben.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;yield return 0;yield return 0;  // ↳ Speichert und lädt den Hof
        Must(V.FittedCount(id,"innen.regal")==2&&V.GutterLitres==12&&V.F.Capacity(false)==capacity+20&&Shown("Kistenregal")==2&&Shown("Traufrinne")==1,"Einbauten nach dem Laden");  // ↳ Prüft „Einbauten nach dem Laden“

        // Ausbau über dasselbe Menü: Regal und Rinne verschwinden, die Teile liegen wieder im Hauslager.
        foreach(var frame in Click("unfit:innen.regal"))yield return frame;  // ↳ Baut ein Regal aus
        foreach(var frame in Click("unfit:modul.trauf"))yield return frame;  // ↳ Baut die Rinne aus
        Must(V.FittedCount(id,"innen.regal")==1&&V.GutterLitres==0&&Shown("Kistenregal")==1&&Shown("Traufrinne")==0&&  // ↳ Ein Regal bleibt
            V.InStore("stoff.holz")==2&&V.InStore("stoff.stahl")==1&&V.InStore("modul.trauf")==1&&V.F.Capacity(false)==capacity+10&&V.F.Money==cash,"Ausbau gibt die Teile zurück");  // ↳ Teile zurück, kein Geld
        foreach(var frame in Click("unfit:innen.regal"))yield return frame;  // ↳ Baut das letzte Regal aus
        Must(V.S.Retail?.Fitted==null&&V.F.RackSpace==0&&Shown("Kistenregal")==0&&V.CanRemoveSite(id).Ok,"Schuppen ohne Einbauten wieder abbaubar");  // ↳ Keine Rückstände

        // Regenzisterne an der Regenstation: derselbe Menüweg, die Tonne fasst 120 l mehr, das Modell zeigt den zweiten Speicher.
        int pump=V.F.Next;built=false;  // ↳ Die Station bekommt die nächste freie Nummer
        for(int ring=2;ring<=30&&!built;ring++)  // ↳ Sucht wieder in Ringen um die Hofmitte
            for(int x=-ring;x<=ring&&!built;x++)  // ↳ Spalten im Ring
                for(int z=-ring;z<=ring&&!built;z++)  // ↳ Zeilen im Ring
                    built=Math.Max(Math.Abs(x),Math.Abs(z))==ring&&V.Build("pump",new(x,z)).Ok;  // ↳ Der echte Baubefehl stellt die Regenstation auf
        Must(built&&V.By(pump) is {Kind:"pump"},"Regenstation für die Zisterne");  // ↳ Prüft „Regenstation für die Zisterne“
        target=pump;cash=V.F.Money;  // ↳ Menü und Zählung an der Station, ab hier fließt wieder kein Geld
        foreach(var frame in Click("fit:netz.speicher"))yield return frame;  // ↳ Baut die Zisterne per Menüklick ein
        var cistern=World.ModelOf(pump)!.GetChildren().OfType<Node3D>().SingleOrDefault(n=>n.Name.ToString()=="Regenzisterne");  // ↳ Zweiter Speicher am Modell
        var tank=cistern==null?new Aabb():Extent(cistern);  // ↳ Umfang in Modellkoordinaten
        Must(V.S.Water.TankCapacity==180&&Shown("Regenzisterne")==1&&V.InStore("netz.speicher")==0&&V.F.Money==cash&&  // ↳ Tonne größer, Teile gebunden, kein Geld
            tank.Position.X>=-1&&tank.End.X<=1&&tank.Position.Z>=-1&&tank.End.Z<=1&&tank.Position.Y>=-.001f,$"Regenzisterne eingebaut · {V.S.Water.TankCapacity} l · {tank}");  // ↳ Steht auf der 2 × 2 m großen Fläche der Station
        if(pictures){  // ↳ Nur im Bildlauf: Station mit Zisterne
            Open("");World.Focus(WorldView.Locate(V.By(pump)!)+new Vector3(0,.6f,0),5);World.Pitch=.3f;World.Yaw=Mathf.Pi*.25f;World.Camera(V,0,true);SwitchPhoto();  // ↳ Schräg von vorn
            yield return 0;yield return 0;yield return 0;Shot("zisterne");SwitchPhoto();yield return 0;  // ↳ Haltepunkt für die Sichtprüfung
        }  // ↳ Ende des Bildlaufs
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;yield return 0;yield return 0;  // ↳ Speichert und lädt den Hof
        Must(V.S.Water.TankCapacity==180&&Shown("Regenzisterne")==1,"Zisterne nach dem Laden");  // ↳ Tonne und Modell bleiben
        foreach(var frame in Click("unfit:netz.speicher"))yield return frame;  // ↳ Baut die Zisterne per Menüklick aus
        Must(V.S.Water.TankCapacity==60&&Shown("Regenzisterne")==0&&V.InStore("netz.speicher")==2&&V.InStore("netz.ventil")==1&&V.S.Retail?.Fitted==null&&V.F.Money==cash,  // ↳ Teile zurück, keine Rückstände
            "Zisterne ausgebaut · "+V.S.Water.TankCapacity+" l");  // ↳ Nennt die Größe bei einer Abweichung
        GD.Print("OK EINBAUTEN IM SPIEL · Rechtsklick auf den Schuppen · ohne Teile gesperrt mit Erklärung · zwei Kistenregale und eine Traufrinne per Menüklick in der angekündigten Zeit · ",  // ↳ Gibt das Ergebnis aus
            $"{parts} Einbauten im Modell innerhalb der Fläche hinter der Rückwand · Laden · Ausbau per Menüklick, Teile zurück, Schuppen wieder abbaubar · Regenzisterne an der Regenstation per Menüklick, Tonne 60 → 180 l, Modell auf der Stationsfläche, Laden, Ausbau");  // ↳ Ergänzt Lage, Laden und Ausbau
        Open("");LoadWorld(Valley.Create(263));yield return 0;  // ↳ Hinterlässt einen frischen Hof ohne offenes Fenster
    }  // ↳ Ende von FittingChecks
    // Umfang eines Teilbaums in den Koordinaten seines Elternknotens, Kisten aus Poly-Haven-Modellen eingeschlossen.
    static Aabb Extent(Node3D node){  // ↳ Definiert Extent mit Rückgabetyp Aabb
        Aabb? box=null;  // ↳ Noch kein Netz gefunden
        void Visit(Node3D n,Transform3D pose){  // ↳ Geht alle Kinder durch
            pose*=n.Transform;  // ↳ Lage des Knotens im Elternraum
            if(n is MeshInstance3D shape&&shape.Mesh!=null){var e=pose*shape.Mesh.GetAabb();box=box is {} b?b.Merge(e):e;}  // ↳ Vereinigt die Umfänge aller Netze
            foreach(var child in n.GetChildren())if(child is Node3D d)Visit(d,pose);  // ↳ Weiter in die Tiefe
        }  // ↳ Ende von Visit
        Visit(node,Transform3D.Identity);  // ↳ Beginnt am übergebenen Knoten
        return box??new Aabb();  // ↳ Leerer Umfang ohne Netz
    }  // ↳ Ende von Extent
}  // ↳ Ende von Main
