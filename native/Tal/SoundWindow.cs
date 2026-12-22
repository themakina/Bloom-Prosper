namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Loudness and music are personal choices of the player. They are stored with
// the other preferences of this computer and never in a savegame.
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    bool soundOpen;  // ↳ Legt soundOpen vom Typ bool an

    // The farm search opens the window directly.
    void OpenSound(){App.Open("options");soundOpen=true;}  // ↳ Definiert die Aktion OpenSound

    void SoundWindow()  // ↳ Definiert die Aktion SoundWindow
    {  // ↳ Beginn von SoundWindow
        var audio=App.Audio;  // ↳ Initialisiert audio mit App.Audio
        var mix=audio.Mix;  // ↳ Initialisiert mix mit audio.Mix
        Modal(405,104,790,684,"Bloom & Prosper    /    Spielmenü","Ton und Musik");  // ↳ Ruft Modal auf
        // The valley is paused while this window is open. Each change plays a short example of its group.
        void Changed(string group){audio.ApplyMix();App.Preferences();audio.Preview(group);}  // ↳ Definiert die lokale Funktion Changed
        Toggle("sound.on",443,232,340,"Ton",App.Sound,on=>{App.Sound=on;App.Preferences();},  // ↳ Ruft Toggle auf
            "Schaltet alle Geräusche und die Musik ein oder aus.");  // ↳ Übergibt "Schaltet alle Geräusche und die Musik ein…
        Toggle("sound.music",808,232,340,"Musik",mix.Tunes,on=>{mix.Tunes=on;Changed("music");},  // ↳ Ruft Toggle auf
            "Saisonale Musik. Die Geräusche des Tals bleiben davon unberührt.");  // ↳ Übergibt "Saisonale Musik. Die Geräusche des Tals…
        (string Id,string Group,string Label,string Tip,Func<int> Get,Action<int> Set)[] rows=[  // ↳ Initialisiert rows mit [ ("sound.all","all","Gesamt","Alle…
            ("sound.all","all","Gesamt","Alle Geräusche und die Musik zusammen.",()=>mix.All,x=>mix.All=x),  // ↳ Ergänzt den Wert für rows
            ("sound.tunes","music","Musik","Die Stücke zur Jahreszeit.",()=>mix.Music,x=>mix.Music=x),  // ↳ Ergänzt den Wert für rows
            ("sound.nature","nature","Umgebung","Wind, Regen, Donner, Tiere und Wasser.",()=>mix.Nature,x=>mix.Nature=x),  // ↳ Ergänzt den Wert für rows
            ("sound.work","work","Arbeit","Schritte, Werkzeuge und Handgriffe.",()=>mix.Work,x=>mix.Work=x),  // ↳ Ergänzt den Wert für rows
            ("sound.signals","signals","Hinweise","Klicks, Münzen und Meldungen.",()=>mix.Signals,x=>mix.Signals=x)];  // ↳ Ergänzt den Wert für rows
        for(int i=0;i<rows.Length;i++){  // ↳ Wiederholt den Schritt, solange i<rows.Length
            var row=rows[i];  // ↳ Initialisiert row mit rows[i]
            RangeField(row.Id,row.Label,443,292+i*52,714,row.Get(),0,100,x=>{row.Set(x);Changed(row.Group);},"%",5,hint:row.Tip);  // ↳ Ruft RangeField auf
        }  // ↳ Ende von Zählschleife
        Hint("Umgebung: Wind, Regen, Donner, Tiere und Wasser. Arbeit: Schritte und Werkzeuge. Hinweise: Klicks, Münzen und Meldungen. "+  // ↳ Ruft Hint auf
            "Beim Verstellen hörst du ein Beispiel.",443,558,714,Fade,16,22);  // ↳ Ergänzt die Argumente von Hint
        Hint("Jede Jahreszeit hat ein Stück für den Tag und eines für Abend, Regen, Nebel und Schnee. Zwischen zwei Stücken bleibt es eine Weile still.",  // ↳ Ruft Hint auf
            443,612,714,Fade,16,22);  // ↳ Übergibt 443
        string title=audio.NowPlaying;  // ↳ Initialisiert title mit audio.NowPlaying
        T(!App.Sound||!mix.Tunes||mix.Music<=0||mix.All<=0?"Musik ist ausgeschaltet.":title!=""?"Gerade läuft: "+title:  // ↳ Ruft T auf
            audio.Composing?"Das nächste Stück wird vorbereitet.":"Gerade ist es still.",443,686,714,16,Ink);  // ↳ Ergänzt die Argumente von T
        // Aus dem Hauptmenü geöffnet führt „Zurück“ dorthin, sonst ins Spielmenü (BP-006.04).
        Button(443,724,230,48,"Zurück",App.TitleWaiting?()=>App.Open(""):()=>soundOpen=false);  // ↳ Schließt das Tonfenster ins Hauptmenü oder zurück ins Spielmenü.
        Button(685,724,230,48,"Standardwerte",()=>{mix.Reset();App.Sound=true;Changed("all");},  // ↳ Bietet „Standardwerte“ als Aktion an
            advice:"Stellt alle Regler auf die Abmischung des Spiels zurück und schaltet Ton und Musik ein.");  // ↳ Übergibt "Stellt alle Regler auf die Abmischung des…
        Button(927,724,230,48,"Weiterspielen",App.PlayOn,true);  // ↳ Führt ins Spiel, auch wenn das Fenster aus dem Hauptmenü kam.
    }  // ↳ Ende von SoundWindow
}  // ↳ Ende von Hud
