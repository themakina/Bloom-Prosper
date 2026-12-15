using Godot;
namespace Tal;

public partial class Main
{
    void SolarChecks()
    {
        float winter=SolarCycle.At(3,1,14,12).Height,summer=SolarCycle.At(1,1,14,12).Height;
        Must(summer>winter+.5f&&winter>0,"Sonnenstand im Jahreslauf");
        int count=0;
        foreach(int length in new[]{1,7,14,28,365})
        for(int q=0;q<4;q++){
            for(int minute=0;minute<1440;minute+=3){
                var sun=SolarCycle.At(q,1,length,minute/60f);
                Must(sun.Direction.IsNormalized()&&sun.Direction.Y>0&&sun.Beam(0)>=sun.Beam(1)
                    &&sun.Beam(1)>=0&&sun.Day is >=0 and <=1&&sun.Amber is >=0 and <=1,"Himmelslicht");
                count++;
            }
            var dusk=SolarCycle.At(q,length,length,24);
            var dawn=SolarCycle.At((q+1)%4,1,length,0);
            Must(dusk.Direction.DistanceTo(dawn.Direction)<.001f&&Mathf.Abs(dusk.Day-dawn.Day)<.001f,"Kalenderübergang");
        }
        GD.Print($"OK SONNENBOGEN · {count} Zeiten, vier Jahreszeiten, fünf Kalenderlängen und Übergang am Jahresende");
    }
}
