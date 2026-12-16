using Godot;

namespace Tal;

/// <summary>The player's loudness choices. 70 % of a group is the level the game was mixed at.</summary>
public sealed class SoundMix
{
    public int All=100,Music=70,Nature=70,Work=70,Signals=70;
    public bool Tunes=true;

    /// <summary>Back to the mix the game was made with.</summary>
    public void Reset(){All=100;Music=Nature=Work=Signals=70;Tunes=true;}

    /// <summary>A slider feels even when loudness follows the square of its position.</summary>
    public static float Decibel(int percent,int normal)=>percent<=0?-80:40*MathF.Log10(percent/(float)normal);

    public void Load(ConfigFile cfg)
    {
        int Read(string key,int fallback)=>Math.Clamp(cfg.GetValue("Ton",key,fallback).AsInt32(),0,100);
        All=Read("gesamt",100);Music=Read("musik",70);Nature=Read("umgebung",70);Work=Read("arbeit",70);Signals=Read("hinweise",70);
        Tunes=cfg.GetValue("Ton","musik_an",true).AsBool();
    }

    public void Store(ConfigFile cfg)
    {
        cfg.SetValue("Ton","gesamt",All);cfg.SetValue("Ton","musik",Music);cfg.SetValue("Ton","umgebung",Nature);
        cfg.SetValue("Ton","arbeit",Work);cfg.SetValue("Ton","hinweise",Signals);cfg.SetValue("Ton","musik_an",Tunes);
    }
}

// The seasonal music. A piece is written out in Songbook, rendered on a worker
// thread shortly before it is due and played once. Then the valley is left to
// its own sounds for a while. Nothing here reads or changes the simulation's
// clock or random stream. The piece is chosen from season, light and weather.
public partial class FarmAudio
{
    /// <summary>
    /// Playback level of a finished piece. With the music slider at its normal 70 % a piece is about as
    /// loud as steady rain and a little above the wind, measured as weighted loudness.
    /// </summary>
    const float MusicLevel=-12;
    internal readonly SoundMix Mix=new();
    AudioStreamPlayer music=null!,sample=null!;
    float sampleWait;
    /// <summary>How many examples the sliders have played, and for which group last.</summary>
    internal int Previews {get;private set;}
    internal string Previewed {get;private set;}="";
    System.Threading.Tasks.Task<byte[]>? score;
    Piece? coming,playing;
    float pause=14;
    uint plays;
    internal int Played {get;private set;}
    /// <summary>Stands in for a game window in the background. Checks set it, the game asks the window.</summary>
    internal bool? Away {get;set;}
    /// <summary>Title of the piece that is sounding or waiting for the window to return, or empty.</summary>
    internal string NowPlaying=>playing!=null&&(music.Playing||music.StreamPaused)?playing.Title:"";
    /// <summary>True while a piece reaches the mixer.</summary>
    internal bool MusicSounding=>music.Playing&&!music.StreamPaused;
    internal bool Composing=>score!=null;
    internal float MusicSeconds=>music.Stream is AudioStreamWav wav?(float)wav.GetLength():0;

    void BuildMusic()
    {
        music=new AudioStreamPlayer{Name="Musik",Bus=MusicBus,VolumeDb=MusicLevel};
        AddChild(music);
        sample=new AudioStreamPlayer{Name="Hörbeispiel",Bus=SignalBus};
        AddChild(sample);
    }

    /// <summary>
    /// Lets the player hear a group while its slider moves. The menu pauses the valley,
    /// so without an example there would be nothing to judge the new level by.
    /// </summary>
    internal void Preview(string group)
    {
        if(!audible||bank.Count==0)return;
        if(group=="music"){
            // A silent slider says nothing. The piece of the hour starts now.
            if(Mix.Tunes&&playing==null&&score==null)pause=0;
            return;
        }
        if(sampleWait>0)return;
        var (bus,key,level)=group switch{
            "nature"=>(NatureBus,"tit",CallLevel("tit")),
            "work"=>(WorkBus,"leaves",.124f),
            _=>(SignalBus,"notice",.115f)};
        sample.Bus=bus;sample.Stream=bank[key];sample.VolumeDb=Mathf.LinearToDb(level);
        sample.Play();
        sampleWait=.28f;Previews++;Previewed=group;
    }

    /// <summary>Bring the five sliders to the mixer.</summary>
    internal void ApplyMix()
    {
        void Set(string bus,int percent,int normal)
        {
            int index=AudioServer.GetBusIndex(bus);
            if(index<0)return;
            AudioServer.SetBusVolumeDb(index,SoundMix.Decibel(percent,normal));
            AudioServer.SetBusMute(index,percent<=0);
        }
        Set("Master",Mix.All,100);Set(MusicBus,Mix.Music,70);Set(NatureBus,Mix.Nature,70);
        Set(WorkBus,Mix.Work,70);Set(SignalBus,Mix.Signals,70);
    }

    /// <summary>Start rendering a piece. It begins to play as soon as it is ready.</summary>
    internal void Tune(Piece piece,uint variation)
    {
        if(score!=null||bank.Count==0)return;
        coming=piece;
        score=System.Threading.Tasks.Task.Factory.StartNew(()=>{
            // Rendering takes a few seconds of one processor core and must never cost a frame.
            var thread=System.Threading.Thread.CurrentThread;
            thread.Priority=System.Threading.ThreadPriority.BelowNormal;
            return Songbook.Pcm(piece,variation);
        },System.Threading.Tasks.TaskCreationOptions.LongRunning);
    }

    void StopMusic()
    {
        if(music.Playing)music.Stop();
        if(playing!=null){playing=null;music.Stream=null;}
        if(score is {IsCompleted:true}){score=null;coming=null;}
    }

    void UpdateMusic(Valley v,float dt,bool enabled)
    {
        sampleWait=Math.Max(0,sampleWait-dt);
        if(!enabled&&sample.Playing)sample.Stop();
        if(!enabled||!Mix.Tunes||Mix.Music<=0||Mix.All<=0){
            StopMusic();
            pause=Math.Max(pause,8);
            return;
        }
        // Music waits while the game window is in the background. Nothing starts and nothing is dropped meanwhile.
        bool away=Away??(!Unattended&&GetWindow() is {} window&&!window.HasFocus());
        if(music.StreamPaused!=away)music.StreamPaused=away;
        if(away)return;
        if(score!=null){
            if(!score.IsCompleted)return;
            var done=score;score=null;
            if(!done.IsCompletedSuccessfully||coming==null){coming=null;pause=60;return;}
            music.Stream=new AudioStreamWav{
                Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=Songbook.Rate,Stereo=true,Data=done.Result};
            music.VolumeDb=MusicLevel;
            music.Play();
            playing=coming;coming=null;Played++;
            return;
        }
        if(playing!=null){
            if(music.Playing)return;
            // Silence between two pieces leaves room for the valley itself.
            playing=null;music.Stream=null;
            pause=50+(float)variation.NextDouble()*70;
        }
        if(Unattended||(pause-=dt)>0)return;
        var scene=scape??Soundscape.At(v,v.Player.X,v.Player.Z);
        bool calm=scene.Daylight<.45f||v.F.Weather is "rain" or "mist" or "snow";
        Tune(Songbook.Choose(v.F.Season,calm),plays++);
    }
}
