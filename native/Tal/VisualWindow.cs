using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal readonly RenderMonitor Meter=new();  // ↳ Initialisiert Meter mit eine neue Instanz mit ()
    internal string GraphicsPath => Testing?Path.Combine(QaDir,"Grafik.cfg"):"user://Grafik.cfg";  // ↳ GraphicsPath liefert je nach Testing entweder Path.Combine… oder "user://Grafik…
    internal string MeasurementPath => Testing?Path.Combine(QaDir,"Messungen"):ProjectSettings.GlobalizePath("user://Messungen");  // ↳ MeasurementPath liefert je nach Testing entweder Path.Combine… oder ProjectSettings…

    internal void ApplyGraphics()  // ↳ Definiert die Aktion ApplyGraphics
    {  // ↳ Beginn von ApplyGraphics
        Graphics.Apply(GetViewport(),Testing);  // ↳ Ruft Graphics.Apply auf
        World.ApplyVisuals(Graphics);  // ↳ Ruft World.ApplyVisuals mit Graphics auf
        Meter.Clear();  // ↳ Leert Meter
        if(!Graphics.Save(GraphicsPath))Tell("Die Anzeige wurde geändert, aber das Profil konnte nicht gespeichert werden.");  // ↳ Ruft Tell auf, falls !Graphics.Save(GraphicsPath)
    }  // ↳ Ende von ApplyGraphics
    internal void ShowMeter()  // ↳ Definiert die Aktion ShowMeter
    {  // ↳ Beginn von ShowMeter
        Meter.Visible=!Meter.Visible;  // ↳ Setzt Meter.Visible auf !Meter.Visible
        if(Meter.Visible)Meter.Clear();  // ↳ Leert Meter, falls Meter.Visible
        Tell(Meter.Visible?"Leistungsmonitor aktiv. F7 speichert die letzten 600 Bildzeiten.":"Leistungsmonitor ausgeblendet.");  // ↳ Ruft Tell auf
    }  // ↳ Ende von ShowMeter
    internal void ExportMeasurement()  // ↳ Definiert die Aktion ExportMeasurement
    {  // ↳ Beginn von ExportMeasurement
        try  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        {  // ↳ Beginn von geschützter Abschnitt
            Meter.Export(MeasurementPath,Graphics,V,World);  // ↳ Ruft Meter.Export auf
            Tell("Messung gespeichert. Den Ordner findest du im Grafikmenü.");  // ↳ Ruft Tell auf
        }  // ↳ Ende von geschützter Abschnitt
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or InvalidOperationException)  // ↳ Behandelt Exception
        { Tell(e.Message); }  // ↳ Beginn von Fehlerbehandlung
    }  // ↳ Ende von ExportMeasurement
}  // ↳ Ende von Main

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int picturePage;  // ↳ Legt picturePage vom Typ int an
    void LiveMeter()  // ↳ Definiert die Aktion LiveMeter
    {  // ↳ Beginn von LiveMeter
        var m=App.Meter;  // ↳ Initialisiert m mit App.Meter
        if(!m.Visible||App.Panel!=""||App.Photo)return;  // ↳ Beendet den Aufruf, falls !m.Visible||App.Panel!=""||App.Photo
        const int x=1228,y=115,w=341;  // ↳ Legt x, y, w vom Typ int an
        Card(x,y,w,151,Pine,13);  // ↳ Ruft Card auf
        T($"GRAFIK    /    {App.Graphics.Title}",x+16,y+21,w-32,15,Sub);  // ↳ Ruft T auf
        T($"{m.Fps:F1} FPS",x+16,y+52,150,24,Milk,false,true);  // ↳ Ruft T auf
        T(m.Low>0?$"1 % Low   {m.Low:F1}":"1 % Low   …",x+159,y+53,165,17,Mint,false,false,true);  // ↳ Ruft T auf
        T($"Jetzt {m.Current:F1} ms    Ø {m.Average:F1} ms    ·    {m.Count} Bilder",x+16,y+80,w-32,16,Milk);  // ↳ Ruft T auf
        T($"{m.Draws} Aufrufe   ·   {m.Objects} Renderobjekte",x+16,y+105,w-32,16,Sub);  // ↳ Ruft T auf
        T($"RAM {m.Rss/1048576} MiB   ·   F7   Messung speichern",x+16,y+130,w-32,16,Mint);  // ↳ Ruft T auf
    }  // ↳ Ende von LiveMeter
    void VisualWindow()  // ↳ Definiert die Aktion VisualWindow
    {  // ↳ Beginn von VisualWindow
        var cfg=App.Graphics;  // ↳ Initialisiert cfg mit App.Graphics
        // Kopf: Profilname links, Reiter rechts auf der Linie. Der Renderer steht in der Zeile darüber.
        Modal(245,67,1110,752,"Einstellungen     /     Bild und Leistung","");  // ↳ Ruft Modal auf
        T(cfg.Title,275,139,440,33,Ink,false,true);  // ↳ Ruft T auf
        T(RenderingServer.GetCurrentRenderingMethod()+"   ·   "+RenderingServer.GetVideoAdapterName(),640,99,625,15,Fade,false,false,true);  // ↳ Ruft T auf
        for(int i=0;i<VisualSettings.DisplayOrder.Length;i++)  // ↳ Wiederholt den Schritt, solange i<VisualSettings.DisplayOrder.Length
        {  // ↳ Beginn von Zählschleife
            int level=VisualSettings.DisplayOrder[i];  // ↳ Initialisiert level mit VisualSettings.DisplayOrder[i]
            ChoiceButton(281+174*i,187,164,47,VisualSettings.Names[level],()=>{cfg.Preset(level);App.ApplyGraphics();},cfg.Profile==level,control:"Grafik "+level);  // ↳ Ruft ChoiceButton auf
        }  // ↳ Ende von Zählschleife
        TabButton(733,127,160,36,"Grundlagen",()=>picturePage=0,picturePage==0,size:16,control:"Bildseiten 0");  // ↳ Ruft TabButton auf
        TabButton(904,127,192,36,"Welt und Effekte",()=>picturePage=1,picturePage==1,size:16,control:"Bildseiten 1");  // ↳ Ruft TabButton auf
        TabButton(1107,127,158,36,"Feindetails",()=>picturePage=2,picturePage==2,size:16,control:"Bildseiten 2");  // ↳ Ruft TabButton auf
        if(picturePage==2){  // ↳ Führt den Zweig aus, wenn picturePage==2
            Paragraph(VisualSettings.Forward?"Forward+ ist aktiv.":"Compatibility und Mobile verwenden Himmelslicht und die gewählte MSAA-Stufe.",819,333,476,Ink,3,18);  // ↳ Beginnt unter der Wahl „Laubrahmen“, die oben in der rechten Spalte steht
            Paragraph("Raumlicht, Licht im Nebel und Bildglättung benötigen Forward+. FSR greift unter 100 % Auflösung.",819,411,476,Fade,3);  // ↳ Ruft Paragraph auf
            Paragraph(RenderingServer.GetCurrentRenderingMethod()=="gl_compatibility"?"Ultra+ nutzt 100 % für Bodenkontakt, Licht zwischen Blättern und den Tiefenpuffer.":"Ultra+ rendert die Welt mit 120 % Auflösung. Menüs und Spielstand bleiben unverändert.",819,489,476,Fade,4);  // ↳ Ruft Paragraph auf
        }  // ↳ Ende von Bedingung picturePage==2
        for(int i=picturePage*12;i<Math.Min(VisualSettings.Choices.Length,(picturePage+1)*12);i++)  // ↳ Wiederholt den Schritt, solange i<Math.Min(VisualSettings.Choices.Length,…
        {  // ↳ Beginn von Zählschleife
            var (caption,labels)=VisualSettings.Choices[i];  // ↳ Setzt var (caption,labels) auf VisualSettings.Choices[i]
            var key=(VisualSettings.Key)i;  // ↳ Initialisiert key mit (VisualSettings.Key)i
            int x=281+(i%12/6)*533,y=261+56*(i%6),index=i;  // ↳ Legt x, y, index vom Typ int an
            T(caption,x,y+19,186,18,Ink);  // ↳ Ruft T auf
            Choice("bild."+i,x+190,y,210,labels,cfg[key],chosen=>{  // ↳ Ruft Choice auf
                cfg.Select(index,chosen);  // ↳ Ruft cfg.Select auf
                App.ApplyGraphics();  // ↳ Ruft App.ApplyGraphics auf
            },VisualSettings.Hint(key));  // ↳ Ende von anonyme Funktion
            // Zurücksetzen gibt es nur dort, wo ein Wert vom Profil abweicht, als leise Schaltfläche ohne Platte.
            if(cfg.Changed(i))FaceButton(FaceRole.Flat,new(x+407,y,93,37),"Standard",()=>{cfg.Reset(index);App.ApplyGraphics();},false,true,15,"Standard "+i,"Setzt diesen Wert auf das gewählte Profil zurück.");  // ↳ Ruft FaceButton auf, falls cfg.Changed(i)
        }  // ↳ Ende von Zählschleife
        DrawLine(new(280,606),new(1319,606),Line,1.5f);  // ↳ Ruft DrawLine auf
        var m=App.Meter;  // ↳ Initialisiert m mit App.Meter
        T(m.Count>0?$"Ø {m.Average:F1} ms    ·    {m.Fps:F1} FPS    ·    {m.Count} Bilder    ·    RAM {m.Rss/1048576} MiB":  // ↳ Ruft T auf
            "F3 startet die Messung im Spiel. Ab 100 Bildern erscheint der 1 %-Tiefwert.",282,637,774,18,Ink);  // ↳ Ergänzt die Argumente von T
        T("VRAM und GPU-Last unbekannt",1007,637,310,16,Fade,false,false,true);  // ↳ Zeichnet den Text „VRAM und GPU-Last unbekannt“
        SwitchButton(281,666,234,44,m.Visible?"Monitor aus   F3":"Monitor an   F3",App.ShowMeter,m.Visible,control:"Leistungsmonitor");  // ↳ Ruft SwitchButton auf
        Button(524,666,270,44,"Messung speichern   F7",App.ExportMeasurement,  // ↳ Bietet „Messung speichern  F7“ als Aktion an
            blocked:(m.Count>0)?null:"Beginne zuerst eine Messung.",control:"Messung");  // ↳ Übergibt (m.Count>0)?null:"Beginne zuerst eine…
        Button(803,666,239,44,"Messordner öffnen",()=>{if(OS.ShellOpen(App.MeasurementPath)!=Error.Ok)App.Tell("Ordner nicht erreichbar.");},  // ↳ Bietet „Messordner öffnen“ als Aktion an
            blocked:(Directory.Exists(App.MeasurementPath))?null:"Der Ordner entsteht beim ersten gespeicherten Messlauf.");  // ↳ Übergibt (Directory.Exists(App.MeasurementPath)…
        Button(1051,666,264,44,"Profil zurücksetzen",()=>{cfg.Preset(cfg.Profile);App.ApplyGraphics();});  // ↳ Bietet „Profil zurücksetzen“ als Aktion an
        T(cfg.ScaledGl?"Für Tiefenschärfe und zusätzliche Kontaktschatten 100 % 3D-Auflösung wählen.":  // ↳ Ruft T auf
            "Die Änderungen gelten sofort und bleiben nach dem Neustart erhalten.",282,761,746,17,Fade);  // ↳ Ergänzt die Argumente von T
        Button(1064,736,251,49,App.TitleWaiting?"Zurück zum Hauptmenü":"Zurück zum Spiel",()=>App.Open(""),true,control:"Zurück zum Spiel");  // ↳ Aus dem Hauptmenü geöffnet führt der Weg dorthin zurück (BP-006.04).
    }  // ↳ Ende von VisualWindow
}  // ↳ Ende von Hud
