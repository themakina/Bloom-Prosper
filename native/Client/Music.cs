using Godot;  // ↳ Importiert Godot

public partial class Garden  // ↳ Definiert die Klasse Garden
{  // ↳ Beginn von Garden
    // Eigene Melodie des Browserstands. Ein kurzer PCM-Puffer wird erst bei Bedarf erzeugt.
    void PlayMusic()  // ↳ Definiert die Aktion PlayMusic
    {  // ↳ Beginn von PlayMusic
        if(!S.Options.Music||focusLost||pause){  // ↳ Führt den Zweig aus, wenn !S.Options.Music||focusLost||pause
            if(music.Playing)music.Stop();  // ↳ Ruft music.Stop auf, falls music.Playing
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung !S.Options.Music||focusLost||pau…
        if(playingSeason!=S.Season){  // ↳ Führt den Zweig aus, wenn playingSeason!=S.Season
            music.Stream=Theme(S.Season);playingSeason=S.Season;  // ↳ Setzt music.Stream auf Theme(S.Season)
        }  // ↳ Ende von Bedingung playingSeason!=S.Season
        if(!music.Playing)music.Play();  // ↳ Ruft music.Play auf, falls !music.Playing
    }  // ↳ Ende von PlayMusic
    static AudioStreamWav Theme(int season)  // ↳ Definiert Theme mit Rückgabetyp AudioStreamWav
    {  // ↳ Beginn von Theme
        int[] melody=[392,494,587,659,587,0,494,440,392,330,294,392,440,0,330,0,392,494,587,784,740,587,494,0,440,392,330,294,392,0,0,0];  // ↳ Initialisiert melody mit [392,494,587,659,587,0,494,440,392,330,294…
        int[] bass=[196,165,131,147,196,165,131,196];  // ↳ Initialisiert bass mit [196,165,131,147,196,165,131,196]
        double tune=new[]{1d,1.122,.891,.7937}[season];  // ↳ Initialisiert tune mit new[]{1d,1.122,.891,.7937}[season]
        const int rate=22050;  // ↳ Initialisiert rate mit 22050
        int n=(int)(rate*.59*melody.Length);  // ↳ Initialisiert n mit (int)(rate*.59*melody.Length)
        short[] wave=new short[n];  // ↳ Initialisiert wave mit new short[n]
        for(int i=0;i<n;i++){  // ↳ Wiederholt den Schritt, solange i<n
            int beat=Math.Min(31,(int)(i/(.59*rate)));  // ↳ Initialisiert beat mit den kleineren Wert aus (31,(int)(i/(.59*rate)))
            double t=i/(double)rate-beat*.59;  // ↳ Initialisiert t mit i/(double)rate-beat*.59
            double low=t+.59*(beat%4);  // ↳ Initialisiert low mit t+.59*(beat%4)
            double Tone(double x,double f,double decay)=>Math.Sin(x*f*tune*2*Math.PI)*Math.Min(1,45*x)*Math.Exp(-decay*x);  // ↳ Definiert die lokale Funktion Tone
            wave[i]=(short)(1400*Tone(t,melody[beat],7)+1140*Tone(low,bass[beat/4],2.6));  // ↳ Setzt wave[i] auf (short)(1400*Tone(t,melody[beat],7)…
        }  // ↳ Ende von Zählschleife
        byte[] bytes=new byte[n*2];Buffer.BlockCopy(wave,0,bytes,0,bytes.Length);  // ↳ Initialisiert bytes mit new byte[n*2]
        return new(){Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=rate,Data=bytes,LoopMode=AudioStreamWav.LoopModeEnum.Forward,LoopEnd=n};  // ↳ Liefert eine neue Instanz mit ()
    }  // ↳ Ende von Theme
}  // ↳ Ende von Garden
