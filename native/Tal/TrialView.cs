using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    // One shared mesh per treatment. The letters stay legible in greyscale.
    internal static MeshInstance3D PlotMarker(char arm,Site site){  // ↳ Definiert PlotMarker mit Rückgabetyp MeshInstance3D
        bool first=arm=='A';  // ↳ Initialisiert first mit arm=='A'
        var id=("plot",first?0:1);  // ↳ Initialisiert id mit ("plot",first?0:1)
        if(!cache.TryGetValue(id,out var mesh)){  // ↳ Führt den Zweig aus, wenn !cache.TryGetValue(id,out var mesh)
            var pieces=new Builder();  // ↳ Initialisiert pieces mit ein neues Objekt vom Typ Builder
            pieces.PlotSign(first);  // ↳ Ruft pieces.PlotSign mit first auf
            cache.Add(id,mesh=pieces.Finish());  // ↳ Ergänzt id in cache
        }  // ↳ Ende von Bedingung !cache.TryGetValue(id,out var…
        var sign=new MeshInstance3D{  // ↳ Initialisiert sign mit ein neues Objekt vom Typ MeshInstance3D
            Name="Versuch"+arm,Mesh=mesh,VisibilityRangeEnd=38,  // ↳ Setzt Name auf "Versuch"+arm
            Position=site.Kind=="glass"?new(-.62f,GlassLift+.06f,1.025f):new(-.79f,BedLift(site),.91f)  // ↳ Setzt Position auf je nach site.Kind=="glass" entweder new(-.62f… oder new(-.79f,BedLift…
        };  // ↳ Ende von Anfangswerte
        Sign(sign,arm.ToString(),new(-.029f,.572f,.027f),.134f,new Color("fff7de"));  // ↳ Ruft Sign auf
        return sign;  // ↳ Liefert sign
    }  // ↳ Ende von PlotMarker
    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        public void PlotSign(bool first){  // ↳ Definiert die Aktion PlotSign
            Color backing=new("d7d9c8"),ink=new("203837"),accent=new(first?"58b4cb":"ebae4a");  // ↳ Legt backing, ink, accent vom Typ Color an
            Box(0,.274f,0,.033f,.637f,.031f,backing,Coat.Iron);  // ↳ Ruft Box auf
            Box(0,.565f,0,.33f,.203f,.04f,ink,Coat.Iron);  // ↳ Ruft Box auf
            Box(0,.668f,0,.33f,.012f,.053f,backing,Coat.Iron);  // ↳ Ruft Box auf
            Box(.101f,.565f,.023f,.019f,.144f,.006f,accent,Coat.Iron);  // ↳ Ruft Box auf
            if(!first)Box(.135f,.565f,.023f,.019f,.144f,.006f,accent,Coat.Iron);  // ↳ Ruft Box auf, falls !first
            for(int i=-1;i<=1;i+=2)  // ↳ Wiederholt den Schritt, solange i<=1
                Box(-.136f,.565f+i*.067f,.024f,.012f,.012f,.006f,backing,Coat.Iron);  // ↳ Ruft Box auf
        }  // ↳ Ende von PlotSign
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    readonly Dictionary<int,char> markedPlots=[];  // ↳ Initialisiert markedPlots mit []
    void IndexPlots(TrialBook? journal){  // ↳ Definiert die Aktion IndexPlots
        markedPlots.Clear();  // ↳ Leert markedPlots
        if(journal==null)return;  // ↳ Beendet den Aufruf, falls journal==null
        foreach(var run in journal.Runs){  // ↳ Verarbeitet jedes run aus journal.Runs
            if(!run.Running)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !run.Running
            if(run.A.Harvest==null)markedPlots.Add(run.A.Id,'A');  // ↳ Ergänzt run.A.Id in markedPlots, falls run.A.Harvest==null
            if(run.B.Harvest==null)markedPlots.Add(run.B.Id,'B');  // ↳ Ergänzt run.B.Id in markedPlots, falls run.B.Harvest==null
        }  // ↳ Ende von Schleife über journal.Runs
    }  // ↳ Ende von IndexPlots
    internal bool HasMarker(int bed,char arm)=>view.TryGetValue(bed,out var entry)&&  // ↳ HasMarker liefert view.TryGetValue(bed,out var entry)&&…
        entry.model.GetNodeOrNull<MeshInstance3D>("Versuch"+arm) is {Mesh:ArrayMesh};  // ↳ Ruft entry.model.GetNodeOrNull mit "Versuch"+arm auf
}  // ↳ Ende von WorldView
