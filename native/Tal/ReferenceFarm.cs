namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal bool GardenPreview;  // ↳ Legt GardenPreview vom Typ bool an
    internal TrialQuestion? GardenTrial;  // ↳ Die Auswahl gehört nur zur offenen Vorschau und wird nicht auf dem Hof gespeichert.
    internal void PreviewGarden(bool peas=false){  // ↳ Der Weg aus dem Hofbuch öffnet dieselbe Freiplatzwahl wie die Spielstände.
        Open("profiles");GardenPreview=true;GardenTrial=peas?TrialQuestion.Variety:null;  // ↳ Aktualisiert die Platzliste und wählt ohne Kauf oder Auftrag die passende Vorschau.
    }  // ↳ Ende der unverbindlichen Auswahl.
    static Valley Example()  // ↳ Definiert Example mit Rückgabetyp Valley
    {  // ↳ Beginn von Example
        using var data=typeof(Main).Assembly.GetManifestResourceStream("Tal.Schaugarten")  // ↳ Initialisiert data mit typeof(Main)… oder ersatzweise throw new InvalidDat…
            ?? throw new InvalidDataException("Der Schaugarten ist im Paket nicht enthalten.");  // ↳ Ergänzt den Wert für data
        using var bytes=new MemoryStream();  // ↳ Initialisiert bytes mit ein neues Objekt vom Typ MemoryStream
        data.CopyTo(bytes);  // ↳ Ruft data.CopyTo mit bytes auf
        var garden=ValleyStore.Decode(bytes.ToArray());  // ↳ Initialisiert garden mit ValleyStore.Decode(bytes.ToArray())
        // Only a new example shows both styles. Player saves keep their own choice.
        foreach(var tile in garden.F.Tiles)  // ↳ Verarbeitet jedes tile aus garden.F.Tiles
            if(tile.Crop!="lettuce"&&garden.By(tile.Id) is {Kind:"bed",Owner:0})  // ↳ Ruft garden.ChangeBed auf, falls tile.Crop!="lettuce"&&garden.By(tile.Id)…
                garden.ChangeBed(tile.Id,true);  // ↳ Ruft garden.ChangeBed auf
        return garden;  // ↳ Liefert garden
    }  // ↳ Ende von Example
    internal void StartExample(int target)  // ↳ Definiert die Aktion StartExample
    {  // ↳ Beginn von StartExample
        if(!GardenPreview||Panel!="profiles"||target is <1 or >3||UsedSlots[target])return;  // ↳ Beendet den Aufruf, falls !GardenPreview||Panel!…
        try  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        {  // ↳ Beginn von geschützter Abschnitt
            if(Store.Exists(target)){RefreshSlots();Tell("Der Platz ist inzwischen belegt. Wähle einen freien Platz.");return;}  // ↳ Schützt fremde Hauptdateien und Sicherungen auch nach einer veralteten Anzeige.
            var trial=GardenTrial;  // ↳ Merkt die gewählte Variante nur während des Platzwechsels.
            var garden=trial==null?Example():Valley.PeaGarden(trial==TrialQuestion.Irrigation);  // ↳ Erst die bestätigte Platzwahl erzeugt den unabhängigen Hof.
            if(loaded&&!Save(false))return;  // ↳ Beendet den Aufruf, falls loaded&&!Save(false)
            Store.Create(target,garden);  // ↳ Ruft Store.Create auf
            Slot=target;  // ↳ Setzt Slot auf target
            GardenPreview=false;  // ↳ Setzt GardenPreview auf false
            LoadWorld(garden);  // ↳ Ruft LoadWorld mit garden auf
            Preferences();  // ↳ Ruft Preferences auf
            if(trial!=null){  // ↳ Die vorbereiteten Erbsen zeigen sofort den tatsächlichen Versuchsstand.
                Ui.OpenStudies();  // ↳ Die bestehende Vergleichstafel pausiert den neuen Hof bis zur ersten eigenen Handlung.
                Tell($"Erbsenversuch auf Platz {target}. Mit „Beide auf Karte“ findest du A und B.");return;  // ↳ Ein freier Platz bleibt ein eigener Spielstand.
            }  // ↳ Ende des Einstiegs in den Feldversuch.
            World.MorningView(garden);  // ↳ Der bisherige Schaugarten behält seinen Blick auf die Terrasse.
            Tell("Schaugarten auf Platz "+target+". Du kannst hier frei weiterspielen.");  // ↳ Ruft Tell auf
        }  // ↳ Ende von geschützter Abschnitt
        catch(Exception e) when(e is IOException or InvalidDataException or UnauthorizedAccessException)  // ↳ Behandelt Exception
        {  // ↳ Beginn von Fehlerbehandlung
            Open("profiles");  // ↳ Ruft Open mit "profiles" auf
            Tell("Schaugarten konnte nicht geöffnet werden. "+e.Message);  // ↳ Ruft Tell auf
        }  // ↳ Ende von Fehlerbehandlung
    }  // ↳ Ende von StartExample
}  // ↳ Ende von Main

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    internal void MorningView(Valley v)  // ↳ Definiert die Aktion MorningView
    {  // ↳ Beginn von MorningView
        if(v.S.Sites.FirstOrDefault(b=>b.Kind=="glass"&&b.Owner==0&&  // ↳ Beendet den Aufruf, falls v.S.Sites.FirstOrDefault(b=>b.Kind=…
            v.F.Find(b.Id) is {} t&&v.S.Water.Need(t)>0) is not {} house)return;  // ↳ Ruft v.F.Find mit b.Id auf
        // The first view keeps the glass roof and the open beds together.
        Follow=false;closeBed=0;facadeHeight=0;  // ↳ Setzt Follow auf false
        Yaw=angle=.34f;  // ↳ Setzt Yaw auf angle=.34f
        Distance=radius=14.96f;Pitch=elevation=.704f;  // ↳ Setzt Distance auf radius=14.96f
        var anchor=Locate(house);  // ↳ Initialisiert anchor mit Locate(house)
        Look=Target=anchor+new Godot.Vector3(anchor.X>30?-3.048f:3.048f,0,anchor.Z< -30?3.73f:-3.73f);  // ↳ Setzt Look auf Target=anchor+new Godot.Vector3(anchor…
        Camera(v,0,true);  // ↳ Ruft Camera auf
    }  // ↳ Ende von MorningView
}  // ↳ Ende von WorldView
