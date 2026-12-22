using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>The player's loudness choices. 70 % of a group is the level the game was mixed at.</summary>
public sealed class SoundMix  // ↳ Definiert die Klasse SoundMix
{  // ↳ Beginn von SoundMix
    public int All=100,Music=70,Nature=70,Work=70,Signals=70;  // ↳ Legt All, Music, Nature, Work, Signals vom Typ int an
    public bool Tunes=true;  // ↳ Initialisiert Tunes mit true

    /// <summary>Back to the mix the game was made with.</summary>
    public void Reset(){All=100;Music=Nature=Work=Signals=70;Tunes=true;}  // ↳ Definiert die Aktion Reset

    /// <summary>A slider feels even when loudness follows the square of its position.</summary>
    public static float Decibel(int percent,int normal)=>percent<=0?-80:40*MathF.Log10(percent/(float)normal);  // ↳ Decibel liefert je nach percent<=0 entweder -80 oder 40*MathF.Log10…

    public void Load(ConfigFile cfg)  // ↳ Definiert die Aktion Load
    {  // ↳ Beginn von Load
        int Read(string key,int fallback)=>Math.Clamp(cfg.GetValue("Ton",key,fallback).AsInt32(),0,100);  // ↳ Definiert die lokale Funktion Read
        All=Read("gesamt",100);Music=Read("musik",70);Nature=Read("umgebung",70);Work=Read("arbeit",70);Signals=Read("hinweise",70);  // ↳ Setzt All auf Read("gesamt",100)
        Tunes=cfg.GetValue("Ton","musik_an",true).AsBool();  // ↳ Setzt Tunes auf cfg.GetValue("Ton","musik_an",true).AsBool…
    }  // ↳ Ende von Load

    public void Store(ConfigFile cfg)  // ↳ Definiert die Aktion Store
    {  // ↳ Beginn von Store
        cfg.SetValue("Ton","gesamt",All);cfg.SetValue("Ton","musik",Music);cfg.SetValue("Ton","umgebung",Nature);  // ↳ Ruft cfg.SetValue auf
        cfg.SetValue("Ton","arbeit",Work);cfg.SetValue("Ton","hinweise",Signals);cfg.SetValue("Ton","musik_an",Tunes);  // ↳ Ruft cfg.SetValue auf
    }  // ↳ Ende von Store
}  // ↳ Ende von SoundMix

// The seasonal music. A piece is written out in Songbook, rendered on a worker
// thread shortly before it is due and played once. Then the valley is left to
// its own sounds for a while. Nothing here reads or changes the simulation's
// clock or random stream. The piece is chosen from season, light and weather.
public partial class FarmAudio  // ↳ Definiert die Klasse FarmAudio
{  // ↳ Beginn von FarmAudio
    /// <summary>
    /// Playback level of a finished piece. With the music slider at its normal 70 % a piece is about as
    /// loud as steady rain and a little above the wind, measured as weighted loudness.
    /// </summary>
    const float MusicLevel=-12;  // ↳ Initialisiert MusicLevel mit -12
    internal readonly SoundMix Mix=new();  // ↳ Initialisiert Mix mit eine neue Instanz mit ()
    AudioStreamPlayer music=null!,sample=null!;  // ↳ Legt music, sample vom Typ AudioStreamPlayer an
    float sampleWait;  // ↳ Legt sampleWait vom Typ float an
    /// <summary>How many examples the sliders have played, and for which group last.</summary>
    internal int Previews {get;private set;}  // ↳ Definiert die Eigenschaft Previews vom Typ int
    internal string Previewed {get;private set;}="";  // ↳ Definiert die Eigenschaft Previewed vom Typ string
    System.Threading.Tasks.Task<byte[]>? score;  // ↳ Legt score vom Typ System.Threading.Tasks.Task<byte[]>? an
    Piece? coming,playing;  // ↳ Legt coming, playing vom Typ Piece? an
    float pause=14;  // ↳ Initialisiert pause mit 14
    /// <summary>How often each mood has had its turn, day at index 0 and calm at index 1 (BP-104.01).</summary>
    readonly uint[] turns=new uint[2];  // ↳ Die Stücke einer Stimmung wechseln sich ab, unabhängig von der anderen Stimmung.
    /// <summary>Set while a piece of the old mood fades out after the change from day to evening or into rain.</summary>
    bool fading;  // ↳ Das laufende Stück blendet aus.
    /// <summary>Decibels per second while a piece fades out: from the music level to silence in eight seconds.</summary>
    const float FadeRate=5;  // ↳ 40 dB in acht Sekunden.
    internal int Played {get;private set;}  // ↳ Definiert die Eigenschaft Played vom Typ int
    /// <summary>Stands in for a game window in the background. Checks set it, the game asks the window.</summary>
    internal bool? Away {get;set;}  // ↳ Definiert die Eigenschaft Away vom Typ bool?
    /// <summary>Title of the piece that is sounding or waiting for the window to return, or empty.</summary>
    internal string NowPlaying=>playing!=null&&(music.Playing||music.StreamPaused)?playing.Title:"";  // ↳ NowPlaying liefert je nach playing!=null&&(music… entweder playing.Title oder ""
    /// <summary>True while a piece reaches the mixer.</summary>
    internal bool MusicSounding=>music.Playing&&!music.StreamPaused;  // ↳ MusicSounding liefert music.Playing&&!music.StreamPaused
    internal bool Composing=>score!=null;  // ↳ Composing liefert score!=null
    internal float MusicSeconds=>music.Stream is AudioStreamWav wav?(float)wav.GetLength():0;  // ↳ MusicSeconds liefert je nach music.Stream is… entweder (float)wav… oder 0

    void BuildMusic()  // ↳ Definiert die Aktion BuildMusic
    {  // ↳ Beginn von BuildMusic
        music=new AudioStreamPlayer{Name="Musik",Bus=MusicBus,VolumeDb=MusicLevel};  // ↳ Setzt music auf ein neues Objekt vom Typ AudioStreamPlayer
        AddChild(music);  // ↳ Hängt music in den Szenenbaum ein
        sample=new AudioStreamPlayer{Name="Hörbeispiel",Bus=SignalBus};  // ↳ Setzt sample auf ein neues Objekt vom Typ AudioStreamPlayer
        AddChild(sample);  // ↳ Hängt sample in den Szenenbaum ein
    }  // ↳ Ende von BuildMusic

    /// <summary>
    /// Lets the player hear a group while its slider moves. The menu pauses the valley,
    /// so without an example there would be nothing to judge the new level by.
    /// </summary>
    internal void Preview(string group)  // ↳ Definiert die Aktion Preview
    {  // ↳ Beginn von Preview
        if(!audible||bank.Count==0)return;  // ↳ Beendet den Aufruf, falls !audible||bank.Count==0
        if(group=="music"){  // ↳ Führt den Zweig aus, wenn group=="music"
            // A silent slider says nothing. The piece of the hour starts now.
            if(Mix.Tunes&&playing==null&&score==null)pause=0;  // ↳ Setzt pause auf 0, falls Mix.Tunes&&playing==null&&score==null
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung group=="music"
        if(sampleWait>0)return;  // ↳ Beendet den Aufruf, falls sampleWait>0
        var (bus,key,level)=group switch{  // ↳ Setzt var (bus,key,level) auf den passenden Fall für group
            "nature"=>(NatureBus,"tit",CallLevel("tit")),  // ↳ Für "nature" gilt (NatureBus,"tit",CallLevel("tit"))
            "work"=>(WorkBus,"leaves",.124f),  // ↳ Für "work" gilt (WorkBus,"leaves",.124f)
            _=>(SignalBus,"notice",.115f)};  // ↳ Für _ gilt (SignalBus,"notice",.115f)
        sample.Bus=bus;sample.Stream=bank[key];sample.VolumeDb=Mathf.LinearToDb(level);  // ↳ Setzt sample.Bus auf bus
        sample.Play();  // ↳ Ruft sample.Play auf
        sampleWait=.28f;Previews++;Previewed=group;  // ↳ Setzt sampleWait auf .28f
    }  // ↳ Ende von Preview

    /// <summary>Bring the five sliders to the mixer.</summary>
    internal void ApplyMix()  // ↳ Definiert die Aktion ApplyMix
    {  // ↳ Beginn von ApplyMix
        void Set(string bus,int percent,int normal)  // ↳ Definiert die lokale Funktion Set
        {  // ↳ Beginn von Set
            int index=AudioServer.GetBusIndex(bus);  // ↳ Initialisiert index mit AudioServer.GetBusIndex(bus)
            if(index<0)return;  // ↳ Beendet den Aufruf, falls index<0
            AudioServer.SetBusVolumeDb(index,SoundMix.Decibel(percent,normal));  // ↳ Ruft AudioServer.SetBusVolumeDb auf
            AudioServer.SetBusMute(index,percent<=0);  // ↳ Ruft AudioServer.SetBusMute auf
        }  // ↳ Ende von Set
        Set("Master",Mix.All,100);Set(MusicBus,Mix.Music,70);Set(NatureBus,Mix.Nature,70);  // ↳ Ruft Set auf
        Set(WorkBus,Mix.Work,70);Set(SignalBus,Mix.Signals,70);  // ↳ Ruft Set auf
    }  // ↳ Ende von ApplyMix

    /// <summary>Start rendering a piece. It begins to play as soon as it is ready.</summary>
    internal void Tune(Piece piece,uint variation)  // ↳ Definiert die Aktion Tune
    {  // ↳ Beginn von Tune
        if(score!=null||bank.Count==0)return;  // ↳ Beendet den Aufruf, falls score!=null||bank.Count==0
        coming=piece;  // ↳ Setzt coming auf piece
        score=System.Threading.Tasks.Task.Factory.StartNew(()=>{  // ↳ Setzt score auf System.Threading.Tasks.Task.Factory…
            // Rendering takes a few seconds of one processor core and must never cost a frame.
            var thread=System.Threading.Thread.CurrentThread;  // ↳ Initialisiert thread mit System.Threading.Thread.CurrentThread
            thread.Priority=System.Threading.ThreadPriority.BelowNormal;  // ↳ Setzt thread.Priority auf System.Threading.ThreadPriority…
            return Songbook.Pcm(piece,variation);  // ↳ Liefert Songbook.Pcm(piece,variation)
        },System.Threading.Tasks.TaskCreationOptions.LongRunning);  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von Tune

    void StopMusic()  // ↳ Definiert die Aktion StopMusic
    {  // ↳ Beginn von StopMusic
        if(music.Playing)music.Stop();  // ↳ Ruft music.Stop auf, falls music.Playing
        fading=false;music.VolumeDb=MusicLevel;  // ↳ Ein abgebrochenes Ausblenden hinterlässt keinen leisen Rest.
        if(playing!=null){playing=null;music.Stream=null;}  // ↳ Führt den Zweig aus, wenn playing!=null
        if(score is {IsCompleted:true}){score=null;coming=null;}  // ↳ Führt den Zweig aus, wenn score is {IsCompleted:true}
    }  // ↳ Ende von StopMusic

    void UpdateMusic(Valley v,float dt,bool enabled)  // ↳ Definiert die Aktion UpdateMusic
    {  // ↳ Beginn von UpdateMusic
        sampleWait=Math.Max(0,sampleWait-dt);  // ↳ Setzt sampleWait auf den größeren Wert aus (0,sampleWait-dt)
        if(!enabled&&sample.Playing)sample.Stop();  // ↳ Ruft sample.Stop auf, falls !enabled&&sample.Playing
        if(!enabled||!Mix.Tunes||Mix.Music<=0||Mix.All<=0){  // ↳ Führt den Zweig aus, wenn !enabled||!Mix.Tunes||Mix.Music<=0||Mix…
            StopMusic();  // ↳ Ruft StopMusic auf
            pause=Math.Max(pause,8);  // ↳ Setzt pause auf den größeren Wert aus (pause,8)
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung !enabled||!Mix.Tunes||Mix.Music<…
        // Music waits while the game window is in the background. Nothing starts and nothing is dropped meanwhile.
        bool away=Away??(!Unattended&&GetWindow() is {} window&&!window.HasFocus());  // ↳ Initialisiert away mit Away oder ersatzweise (!Unattended&&GetWin…
        if(music.StreamPaused!=away)music.StreamPaused=away;  // ↳ Setzt music.StreamPaused auf away, falls music.StreamPaused!=away
        if(away)return;  // ↳ Beendet den Aufruf, falls away
        if(score!=null){  // ↳ Führt den Zweig aus, wenn score!=null
            if(!score.IsCompleted)return;  // ↳ Beendet den Aufruf, falls !score.IsCompleted
            var done=score;score=null;  // ↳ Initialisiert done mit score
            if(!done.IsCompletedSuccessfully||coming==null){coming=null;pause=60;return;}  // ↳ Führt den Zweig aus, wenn !done.IsCompletedSuccessfully||coming=…
            music.Stream=new AudioStreamWav{  // ↳ Setzt music.Stream auf ein neues Objekt vom Typ AudioStreamWav
                Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=Songbook.Rate,Stereo=true,Data=done.Result};  // ↳ Setzt Format auf AudioStreamWav.FormatEnum.Format16Bits
            music.VolumeDb=MusicLevel;  // ↳ Setzt music.VolumeDb auf MusicLevel
            music.Play();  // ↳ Ruft music.Play auf
            playing=coming;coming=null;Played++;  // ↳ Setzt playing auf coming
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung score!=null
        if(playing!=null){  // ↳ Führt den Zweig aus, wenn playing!=null
            // When evening falls or rain sets in, the piece of the day fades out instead of playing on into the new mood.
            if(music.Playing&&!fading&&scape!=null&&Calm(v,scape)!=playing.Calm)fading=true;  // ↳ Die Stimmung hat gewechselt: Ausblenden beginnt.
            if(music.Playing&&fading){music.VolumeDb-=FadeRate*dt;if(music.VolumeDb>MusicLevel-40)return;music.Stop();}  // ↳ In acht Sekunden auf Stille, dann endet das Stück.
            if(music.Playing)return;  // ↳ Beendet den Aufruf, falls music.Playing
            // Silence between two pieces leaves room for the valley itself. After a fade the new mood follows sooner.
            playing=null;music.Stream=null;music.VolumeDb=MusicLevel;  // ↳ Setzt playing auf null und die Lautstärke zurück.
            pause=fading?20+(float)variation.NextDouble()*20:50+(float)variation.NextDouble()*70;  // ↳ Nach dem Ausblenden 20 bis 40 Sekunden, sonst 50 bis 120.
            fading=false;  // ↳ Der Übergang ist abgeschlossen.
        }  // ↳ Ende von Bedingung playing!=null
        if(Unattended||(pause-=dt)>0)return;  // ↳ Beendet den Aufruf, falls Unattended||(pause-=dt)>0
        var scene=scape??Soundscape.At(v,v.Player.X,v.Player.Z);  // ↳ Initialisiert scene mit scape oder ersatzweise Soundscape.At(v,v…
        bool calm=Calm(v,scene);  // ↳ Abend, Nacht und trübes Wetter verlangen ein ruhiges Stück.
        var (piece,colours)=Songbook.Next(v.F.Season,calm,turns[calm?1:0]++);  // ↳ Die Stücke der Stimmung wechseln sich ab, danach tauschen Melodie und Begleitung die Klangfarben.
        Tune(piece,colours);  // ↳ Erzeugt das Stück in seiner Fassung.
    }  // ↳ Ende von UpdateMusic

    /// <summary>Evening, night, rain, mist and snow ask for a calm piece.</summary>
    static bool Calm(Valley v,Soundscape scene)=>scene.Daylight<.45f||v.F.Weather is "rain" or "mist" or "snow";  // ↳ Eine Regel für Wahl und Übergang.
}  // ↳ Ende von FarmAudio
