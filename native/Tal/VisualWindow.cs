using Godot;
namespace Tal;

public partial class Main
{
    internal readonly RenderMonitor Meter=new();
    internal string GraphicsPath => Testing?Path.Combine(QaDir,"Grafik.cfg"):"user://Grafik.cfg";
    internal string MeasurementPath => Testing?Path.Combine(QaDir,"Messungen"):ProjectSettings.GlobalizePath("user://Messungen");

    internal void ApplyGraphics()
    {
        Graphics.Apply(GetViewport(),Testing);
        World.ApplyVisuals(Graphics);
        Meter.Clear();
        if(!Graphics.Save(GraphicsPath))Tell("Die Anzeige wurde geändert, aber das Profil konnte nicht gespeichert werden.");
    }
    internal void ShowMeter()
    {
        Meter.Visible=!Meter.Visible;
        if(Meter.Visible)Meter.Clear();
        Tell(Meter.Visible?"Leistungsmonitor aktiv. F7 speichert die letzten 600 Bildzeiten.":"Leistungsmonitor ausgeblendet.");
    }
    internal void ExportMeasurement()
    {
        try
        {
            Meter.Export(MeasurementPath,Graphics,V,World);
            Tell("Messung gespeichert. Den Ordner findest du im Grafikmenü.");
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or InvalidOperationException)
        { Tell(e.Message); }
    }
}

public partial class Hud
{
    int picturePage;
    void LiveMeter()
    {
        var m=App.Meter;
        if(!m.Visible||App.Panel!=""||App.Photo)return;
        const int x=1228,y=115,w=341;
        Card(x,y,w,151,Pine,13);
        T($"GRAFIK    /    {App.Graphics.Title}",x+16,y+21,w-32,15,Sub);
        T($"{m.Fps:F1} FPS",x+16,y+52,150,24,Milk,false,true);
        T(m.Low>0?$"1 % Low   {m.Low:F1}":"1 % Low   …",x+159,y+53,165,17,Mint,false,false,true);
        T($"Jetzt {m.Current:F1} ms    Ø {m.Average:F1} ms    ·    {m.Count} Bilder",x+16,y+80,w-32,16,Milk);
        T($"{m.Draws} Aufrufe   ·   {m.Objects} Renderobjekte",x+16,y+105,w-32,16,Sub);
        T($"RAM {m.Rss/1048576} MiB   ·   F7   Messung speichern",x+16,y+130,w-32,16,Mint);
    }
    void VisualWindow()
    {
        var cfg=App.Graphics;
        // Kopf: Profilname links, Reiter rechts auf der Linie. Der Renderer steht in der Zeile darüber.
        Modal(245,67,1110,752,"Einstellungen     /     Bild und Leistung","");
        T(cfg.Title,275,139,440,33,Ink,false,true);
        T(RenderingServer.GetCurrentRenderingMethod()+"   ·   "+RenderingServer.GetVideoAdapterName(),640,99,625,15,Fade,false,false,true);
        for(int i=0;i<VisualSettings.DisplayOrder.Length;i++)
        {
            int level=VisualSettings.DisplayOrder[i];
            ChoiceButton(281+174*i,187,164,47,VisualSettings.Names[level],()=>{cfg.Preset(level);App.ApplyGraphics();},cfg.Profile==level,control:"Grafik "+level);
        }
        TabButton(733,127,160,36,"Grundlagen",()=>picturePage=0,picturePage==0,size:16,control:"Bildseiten 0");
        TabButton(904,127,192,36,"Welt und Effekte",()=>picturePage=1,picturePage==1,size:16,control:"Bildseiten 1");
        TabButton(1107,127,158,36,"Feindetails",()=>picturePage=2,picturePage==2,size:16,control:"Bildseiten 2");
        if(picturePage==2){
            Paragraph(VisualSettings.Forward?"Forward+ ist aktiv.":"Compatibility und Mobile verwenden Himmelslicht und die gewählte MSAA-Stufe.",819,277,476,Ink,3,18);
            Paragraph("Raumlicht, Licht im Nebel und Bildglättung benötigen Forward+. FSR greift unter 100 % Auflösung.",819,361,476,Fade,4);
            Paragraph(RenderingServer.GetCurrentRenderingMethod()=="gl_compatibility"?"Ultra+ nutzt 100 % für Bodenkontakt, Licht zwischen Blättern und den Tiefenpuffer.":"Ultra+ rendert die Welt mit 120 % Auflösung. Menüs und Spielstand bleiben unverändert.",819,481,476,Fade,4);
        }
        for(int i=picturePage*12;i<Math.Min(VisualSettings.Choices.Length,(picturePage+1)*12);i++)
        {
            var (caption,labels)=VisualSettings.Choices[i];
            var key=(VisualSettings.Key)i;
            int x=281+(i%12/6)*533,y=261+56*(i%6),index=i;
            T(caption,x,y+19,186,18,Ink);
            Choice("bild."+i,x+190,y,210,labels,cfg[key],chosen=>{
                cfg.Select(index,chosen);
                App.ApplyGraphics();
            },VisualSettings.Hint(key));
            // Zurücksetzen gibt es nur dort, wo ein Wert vom Profil abweicht, als leise Schaltfläche ohne Platte.
            if(cfg.Changed(i))FaceButton(FaceRole.Flat,new(x+407,y,93,37),"Standard",()=>{cfg.Reset(index);App.ApplyGraphics();},false,true,15,"Standard "+i,"Setzt diesen Wert auf das gewählte Profil zurück.");
        }
        DrawLine(new(280,606),new(1319,606),Line,1.5f);
        var m=App.Meter;
        T(m.Count>0?$"Ø {m.Average:F1} ms    ·    {m.Fps:F1} FPS    ·    {m.Count} Bilder    ·    RAM {m.Rss/1048576} MiB":
            "F3 startet die Messung im Spiel. Ab 100 Bildern erscheint der 1 %-Tiefwert.",282,637,774,18,Ink);
        T("VRAM und GPU-Last unbekannt",1007,637,310,16,Fade,false,false,true);
        SwitchButton(281,666,234,44,m.Visible?"Monitor aus   F3":"Monitor an   F3",App.ShowMeter,m.Visible,control:"Leistungsmonitor");
        Button(524,666,270,44,"Messung speichern   F7",App.ExportMeasurement,
            blocked:(m.Count>0)?null:"Beginne zuerst eine Messung.",control:"Messung");
        Button(803,666,239,44,"Messordner öffnen",()=>{if(OS.ShellOpen(App.MeasurementPath)!=Error.Ok)App.Tell("Ordner nicht erreichbar.");},
            blocked:(Directory.Exists(App.MeasurementPath))?null:"Der Ordner entsteht beim ersten gespeicherten Messlauf.");
        Button(1051,666,264,44,"Profil zurücksetzen",()=>{cfg.Preset(cfg.Profile);App.ApplyGraphics();});
        T(cfg.ScaledGl?"Für Tiefenschärfe und zusätzliche Kontaktschatten 100 % 3D-Auflösung wählen.":
            "Die Änderungen gelten sofort und bleiben nach dem Neustart erhalten.",282,761,746,17,Fade);
        Button(1064,736,251,49,"Zurück zum Spiel",()=>App.Open(""),true);
    }
}
