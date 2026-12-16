namespace Tal;

// Loudness and music are personal choices of the player. They are stored with
// the other preferences of this computer and never in a savegame.
public partial class Hud
{
    bool soundOpen;

    // The farm search opens the window directly.
    void OpenSound(){App.Open("options");soundOpen=true;}

    void SoundWindow()
    {
        var audio=App.Audio;
        var mix=audio.Mix;
        Modal(405,104,790,684,"Bloom & Prosper    /    Spielmenü","Ton und Musik");
        // The valley is paused while this window is open. Each change plays a short example of its group.
        void Changed(string group){audio.ApplyMix();App.Preferences();audio.Preview(group);}
        Toggle("sound.on",443,232,340,"Ton",App.Sound,on=>{App.Sound=on;App.Preferences();},
            "Schaltet alle Geräusche und die Musik ein oder aus.");
        Toggle("sound.music",808,232,340,"Musik",mix.Tunes,on=>{mix.Tunes=on;Changed("music");},
            "Saisonale Musik. Die Geräusche des Tals bleiben davon unberührt.");
        (string Id,string Group,string Label,string Tip,Func<int> Get,Action<int> Set)[] rows=[
            ("sound.all","all","Gesamt","Alle Geräusche und die Musik zusammen.",()=>mix.All,x=>mix.All=x),
            ("sound.tunes","music","Musik","Die Stücke zur Jahreszeit.",()=>mix.Music,x=>mix.Music=x),
            ("sound.nature","nature","Umgebung","Wind, Regen, Donner, Tiere und Wasser.",()=>mix.Nature,x=>mix.Nature=x),
            ("sound.work","work","Arbeit","Schritte, Werkzeuge und Handgriffe.",()=>mix.Work,x=>mix.Work=x),
            ("sound.signals","signals","Hinweise","Klicks, Münzen und Meldungen.",()=>mix.Signals,x=>mix.Signals=x)];
        for(int i=0;i<rows.Length;i++){
            var row=rows[i];
            RangeField(row.Id,row.Label,443,292+i*52,714,row.Get(),0,100,x=>{row.Set(x);Changed(row.Group);},"%",5,hint:row.Tip);
        }
        Hint("Umgebung: Wind, Regen, Donner, Tiere und Wasser. Arbeit: Schritte und Werkzeuge. Hinweise: Klicks, Münzen und Meldungen. "+
            "Beim Verstellen hörst du ein Beispiel.",443,558,714,Fade,16,22);
        Hint("Jede Jahreszeit hat ein Stück für den Tag und eines für Abend, Regen, Nebel und Schnee. Zwischen zwei Stücken bleibt es eine Weile still.",
            443,612,714,Fade,16,22);
        string title=audio.NowPlaying;
        T(!App.Sound||!mix.Tunes||mix.Music<=0||mix.All<=0?"Musik ist ausgeschaltet.":title!=""?"Gerade läuft: "+title:
            audio.Composing?"Das nächste Stück wird vorbereitet.":"Gerade ist es still.",443,686,714,16,Ink);
        Button(443,724,230,48,"Zurück",()=>soundOpen=false);
        Button(685,724,230,48,"Standardwerte",()=>{mix.Reset();App.Sound=true;Changed("all");},
            advice:"Stellt alle Regler auf die Abmischung des Spiels zurück und schaltet Ton und Musik ein.");
        Button(927,724,230,48,"Weiterspielen",()=>App.Open(""),true);
    }
}
