using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Einbauten am Geräteschuppen (BP-021.32). Das Modell des Schuppens ist an jeder Seite 0,34 bis 0,36 m kleiner als
// die belegten Felder. In diesem Rand stehen die Kistenregale an der Rückwand und die Fallrohre der Traufrinnen,
// die Rinne selbst hängt unter der niedrigen hinteren Traufe. Jedes Feld der Breite trägt höchstens ein Regal und
// eine Rinne, beide füllen die Felder von links nach rechts. An der Regenstation steht die Regenzisterne als zweiter
// Speicher neben der Tonne auf demselben Steinsockel. Andere Hausarten zeigen bisher keine Einbauten.
public static partial class Architecture  // ↳ Erweitert die Gebäudemodelle
{  // ↳ Beginn von Architecture
    public static void AddFittings(Node3D model,Site site,IReadOnlyDictionary<string,int> fitted){  // ↳ Hängt die Einbauten an das fertige Modell.
        if(site.Kind=="pump"){  // ↳ Regenstation mit Zisterne.
            if(fitted.Keys.Any(k=>Valley.FittingAdds(k,out string effect,out _)&&effect=="tank"))  // ↳ Nur eine eingebaute Zisterne ist sichtbar.
                model.AddChild(new MeshInstance3D{Name="Regenzisterne",Mesh=Part("zisterne",b=>b.Cistern()),Position=new(.55f,0,-.42f)});  // ↳ Hinter der Schlauchtrommel, neben der Tonne.
            return;  // ↳ Weitere Einbauten hat die Station nicht.
        }  // ↳ Ende Regenstation.
        if(site.Kind!="shed")return;  // ↳ Übrige Hausarten haben bisher keine sichtbaren Einbauten.
        int racks=0,gutters=0;  // ↳ Anzahl je Wirkung.
        foreach(var (id,count) in fitted)  // ↳ Ordnet die Einbauten nach ihrer Wirkung zu.
            if(Valley.FittingAdds(id,out string effect,out _))  // ↳ Unbekannte Karten bleiben unsichtbar.
                if(effect=="storage")racks+=count;else if(effect=="rain")gutters+=count;  // ↳ Regal oder Rinne.
        float end=(site.Rows*3-.72f)*.5f;  // ↳ Abstand der Rückwand von der Mitte, wie im Schuppenmodell.
        for(int i=0;i<site.Bays;i++){  // ↳ Jedes Feld der Breite von links nach rechts.
            float x=(i-(site.Bays-1)*.5f)*4;  // ↳ Mitte des Feldes, wie die Oberlichter der Rückwand.
            if(i<racks)model.AddChild(CrateRack($"Kistenregal {i+1}",new(x,0,-end-.21f)));  // ↳ Regal im 36 cm breiten Rand hinter dem Sockel, eigener Name je Feld.
            if(i<gutters)model.AddChild(new MeshInstance3D{Name=$"Traufrinne {i+1}",Mesh=Part("rinne",b=>b.EaveGutter()),Position=new(x,0,-end)});  // ↳ Rinne und Fallrohr ab der Rückwand, Godot vergibt sonst für Doppelnamen unlesbare Namen.
        }  // ↳ Ende der Felder.
    }  // ↳ Ende von AddFittings

    static ArrayMesh Part(string name,Action<Builder> draw){  // ↳ Baut ein Teil einmal und nutzt es für alle Schuppen.
        if(cache.TryGetValue((name,0),out var mesh))return mesh;  // ↳ Schon gebaut.
        var b=new Builder();draw(b);return cache[(name,0)]=b.Finish();  // ↳ Neues Netz im gemeinsamen Speicher.
    }  // ↳ Ende von Part

    static Node3D CrateRack(string name,Vector3 at){  // ↳ Regal mit Holzkisten aus den Poly-Haven-Modellen.
        var rack=new Node3D{Name=name,Position=at};  // ↳ Mitte des Regals am Boden.
        rack.AddChild(new MeshInstance3D{Name="Gestell",Mesh=Part("kistenregal",b=>b.CrateRack())});  // ↳ Stahlsteher und drei Böden aus Lärchenleisten.
        foreach(var (x,y) in new[]{(-.42f,.138f),(.42f,.138f),(-.38f,.578f),(.4f,1.018f)}){  // ↳ Zwei Kisten unten, je eine darüber.
            var crate=new Node3D{Name="Kiste",Position=new(x,y,0),Scale=Vector3.One*.72f};  // ↳ Auf 59 × 29 cm verkleinert, passt auf den 30 cm tiefen Boden.
            Haven.Place(crate,Haven.Prop.Crate,Vector3.Zero);  // ↳ Dieselbe Holzkiste wie im übrigen Spiel.
            rack.AddChild(crate);  // ↳ Hängt die Kiste ans Regal.
        }  // ↳ Ende der Kisten.
        return rack;  // ↳ Liefert das fertige Regal.
    }  // ↳ Ende von CrateRack

    sealed partial class Builder  // ↳ Erweitert den gemeinsamen Netzbauer
    {  // ↳ Beginn von Builder
        public void CrateRack(){  // ↳ Gestell 1,9 × 1,28 × 0,30 m, Mitte am Boden.
            var timber=new Color("a77b4f");  // ↳ Helles Lärchenholz der Böden.
            for(int sx=-1;sx<=1;sx+=2)for(int sz=-1;sz<=1;sz+=2)  // ↳ Vier Ecken.
                Box(sx*.915f,.64f,sz*.125f,.045f,1.28f,.045f,graphite,Coat.Iron);  // ↳ Steher aus Stahlprofil.
            foreach(float y in new[]{.12f,.56f,1f})Box(0,y,0,1.875f,.035f,.3f,Vary(timber,.06f));  // ↳ Drei Böden.
            Box(0,1.22f,.125f,1.83f,.03f,.03f,graphite,Coat.Iron);  // ↳ Querriegel oben an der Wandseite steift das Gestell aus.
        }  // ↳ Ende von CrateRack
        public void Cistern(){  // ↳ Zweiter Speicher, 62 cm breit, Oberkante 1,06 m, steht auf dem Sockel der Station.
            var tank=new Color("4a6b57");  // ↳ Dunkelgrüner Kunststoff wie die Tonne der Station.
            Turn(new(0,.122f,0),new(0,1.02f,0),.31f,.31f,tank,Coat.Iron,24);  // ↳ Behälter ab der Oberkante des Steinsockels.
            Turn(new(0,1.02f,0),new(0,1.06f,0),.33f,.33f,Vary(tank,.08f),Coat.Iron,24);  // ↳ Deckel mit Überstand.
            foreach(float y in new[]{.42f,.78f})Turn(new(0,y,0),new(0,y+.03f,0),.318f,.318f,graphite,Coat.Iron,24);  // ↳ Zwei Spannbänder.
            var toward=new Vector3(-.88f,0,.38f).Normalized();var up=new Vector3(0,.3f,0);  // ↳ Richtung zur Tonne der Station, Höhe des Rohrs.
            Turn(toward*.28f+up,toward*.52f+up,.028f,.028f,graphite);  // ↳ Verbindungsrohr endet in der Tonne der Station.
            Box(.16f,.26f,.27f,.06f,.06f,.06f,graphite,Coat.Iron);  // ↳ Auslasshahn vorn am Behälter.
        }  // ↳ Ende von Cistern
        public void EaveGutter(){  // ↳ Rinne unter der hinteren Traufe mit Fallrohr bis zum Boden.
            var zinc=new Color("a7b0b5");  // ↳ Mattes Zinkgrau.
            Box(0,2.6f,-.26f,3.88f,.085f,.12f,zinc,Coat.Iron);  // ↳ Rinne über die ganze Feldbreite, halb unter der Dachkante.
            for(int k=-1;k<=1;k++)Box(k*1.5f,2.655f,-.21f,.03f,.03f,.16f,graphite,Coat.Iron);  // ↳ Drei Rinnenhalter.
            Box(1.86f,2.53f,-.2f,.07f,.11f,.13f,zinc,Coat.Iron);  // ↳ Stutzen am Rinnenende.
            Box(1.86f,1.3f,-.13f,.07f,2.38f,.07f,zinc,Coat.Iron);  // ↳ Fallrohr an der Rückwand.
            Box(1.86f,.07f,-.19f,.09f,.07f,.17f,zinc,Coat.Iron);  // ↳ Rohrbogen in den Zulauf.
            foreach(float y in new[]{.6f,1.7f})Box(1.86f,y,-.09f,.1f,.03f,.02f,graphite,Coat.Iron);  // ↳ Zwei Rohrschellen.
        }  // ↳ Ende von EaveGutter
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
