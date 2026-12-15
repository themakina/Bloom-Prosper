using Godot;

public partial class Garden
{
    // Eigene Melodie des Browserstands. Ein kurzer PCM-Puffer wird erst bei Bedarf erzeugt.
    void PlayMusic()
    {
        if(!S.Options.Music||focusLost||pause){
            if(music.Playing)music.Stop();
            return;
        }
        if(playingSeason!=S.Season){
            music.Stream=Theme(S.Season);playingSeason=S.Season;
        }
        if(!music.Playing)music.Play();
    }
    static AudioStreamWav Theme(int season)
    {
        int[] melody=[392,494,587,659,587,0,494,440,392,330,294,392,440,0,330,0,392,494,587,784,740,587,494,0,440,392,330,294,392,0,0,0];
        int[] bass=[196,165,131,147,196,165,131,196];
        double tune=new[]{1d,1.122,.891,.7937}[season];
        const int rate=22050;
        int n=(int)(rate*.59*melody.Length);
        short[] wave=new short[n];
        for(int i=0;i<n;i++){
            int beat=Math.Min(31,(int)(i/(.59*rate)));
            double t=i/(double)rate-beat*.59;
            double low=t+.59*(beat%4);
            double Tone(double x,double f,double decay)=>Math.Sin(x*f*tune*2*Math.PI)*Math.Min(1,45*x)*Math.Exp(-decay*x);
            wave[i]=(short)(1400*Tone(t,melody[beat],7)+1140*Tone(low,bass[beat/4],2.6));
        }
        byte[] bytes=new byte[n*2];Buffer.BlockCopy(wave,0,bytes,0,bytes.Length);
        return new(){Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=rate,Data=bytes,LoopMode=AudioStreamWav.LoopModeEnum.Forward,LoopEnd=n};
    }
}
