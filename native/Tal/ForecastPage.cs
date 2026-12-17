using Bloom;
using Godot;
namespace Tal;

// Page "Prognose" of the Betriebsrechnung. It shows what the core forecasts for the coming week
// and how the last forecasts compare with the evenings that followed. It reads and never books.
public partial class Hud
{
    Valley? forecastOf;
    MoneyForecast? forecastShown;
    (int Revision,int Day,decimal Money,int Minute) forecastKey;
    int forecastSentences,forecastChecks;
    // Read by the client probe: listed days, sentences and compared evenings of the page.
    internal (int Days,int Sentences,int Checks) ForecastView=>(enterpriseShown,forecastSentences,forecastChecks);
    // The ledger pauses the clock, so the forecast only changes with the farm itself.
    MoneyForecast ShownForecast(){
        var key=(V.Revision,F.Day,F.Money,(int)F.Minutes);
        if(forecastShown==null||!ReferenceEquals(forecastOf,V)||key!=forecastKey){
            forecastShown=V.Forecast();forecastOf=V;forecastKey=key;
        }
        return forecastShown;
    }
    static string VerdictName(int verdict)=>verdict<0?"darunter":verdict>0?"darüber":"im Rahmen";

    void ForecastPage(){
        var f=ShownForecast();
        enterpriseShown=f.Days.Count;
        T("Prognose",546,208,200,23,Ink,false,true);
        T($"Tag {f.Day} bis {f.Last}   ·   Kasse heute {Euro.Show(f.Cash)}",750,210,695,16,Green,false,false,true);
        void Tile(int x,string title,string value,Color tone,string note){
            Box(x,236,289,96,Leaf,14);
            T(title,x+18,262,253,14,Green);
            T(value,x+18,293,253,24,tone,false,true);
            T(note,x+18,319,253,14,Fade);
        }
        List<string> parts=[];
        if(f.Wages>0)parts.Add("Löhne "+Euro.Show(f.Wages));
        if(f.Instalments+f.Interest>0)parts.Add("Kredit "+Euro.Show(f.Instalments+f.Interest));
        if(f.Cooling>0)parts.Add("Strom "+Euro.Show(f.Cooling));
        if(f.Cover>0)parts.Add("Police "+Euro.Show(f.Cover));
        // Mehr als zwei Posten passen nur ohne Beträge in die Zeile. Die Sätze darunter nennen sie alle.
        string fixedNote=parts.Count==0?"Nichts geplant":parts.Count<=2?string.Join(" · ",parts):string.Join(" · ",parts.Select(p=>p[..p.IndexOf(' ')]));
        Tile(546,"FESTE ZAHLUNGEN",Euro.Show(f.Fixed),Ink,fixedNote);
        Tile(851,"KASSE OHNE VERKAUF",Euro.Show(f.Short?.Low??f.Low),f.Short!=null?Rust:Ink,
            f.Short is {} gap?$"Engpass am Abend von Tag {gap.Day}":$"am Abend von Tag {f.Last}");
        Tile(1156,"KASSE MIT VERKAUF",Euro.Show(f.High),Green,$"Lager {Euro.Show(f.Stock)} · Ernte {Euro.Show(f.Harvest)}");

        // Day by day.
        Box(546,350,446,433,Leaf,14);
        T("TAG FÜR TAG",566,378,300,14,Green);
        string[] heads=["Tag","Fest","Ernte","Ohne Verkauf","Mit Verkauf"];
        int[] hx=[566,648,716,802,900],hw=[88,66,76,92,82];
        for(int i=0;i<heads.Length;i++)T(heads[i],hx[i],406,hw[i],14,Fade,false,false,i>0);
        int y=436;
        foreach(var d in f.Days){
            DrawLine(new(560,y-14),new(982,y-14),Line,1);
            T(d.Day==f.Day?"Heute":$"{Valley.WeekdayNames[Valley.Weekday(d.Day)]} · Tag {d.Day}",hx[0],y,hw[0],15,Ink);
            T(d.Fixed==0?"–":Euro.Show(d.Fixed),hx[1],y,hw[1],15,Ink,false,false,true);
            T(d.Units==0?"–":Euro.Show(d.Harvest),hx[2],y,hw[2],15,d.Units==0?Ink:Green,false,false,true);
            T(Euro.Show(d.Low),hx[3],y,hw[3],15,d.Low<0?Rust:Ink,false,false,true);
            T(Euro.Show(d.High),hx[4],y,hw[4],15,Green,false,false,true);
            y+=27;
        }
        // The last evenings against what the night before had expected.
        var checks=V.ForecastChecks();
        forecastChecks=checks.Count;
        T("VORHERSAGE UND VERLAUF",566,646,300,14,Green);
        if(checks.Count==0)Hint("Nach der ersten Nacht steht hier, ob der Abend in der vorhergesagten Spanne lag und warum.",566,676,410,Fade,15,20);
        else{
            int cy=674;
            foreach(var c in checks.Skip(Math.Max(0,checks.Count-2))){
                T($"Tag {c.Day}",566,cy,62,15,Ink);
                T($"{Euro.Show(c.Low)} bis {Euro.Show(c.High)}",630,cy,168,15,Fade);
                T(Euro.Show(c.Actual),800,cy,86,15,Ink,false,false,true);
                T(VerdictName(c.Verdict),892,cy,90,15,c.Verdict<0?Rust:Green,false,false,true);
                cy+=24;
            }
            string reason=V.ExplainCheck(checks[^1]);
            int cut=reason.IndexOf(". ",StringComparison.Ordinal);
            Hint(cut<0?reason:reason[(cut+2)..],566,cy+4,410,Fade,14,18);
        }

        // In sentences.
        Box(1008,350,437,433,Leaf,14);
        T("WAS DAHINTER STEHT",1028,378,300,14,Green);
        forecastSentences=0;
        int line=408;
        foreach(string sentence in V.ExplainForecast(f)){
            if(line>748)break;
            line=Paragraph(sentence,1028,line,397,sentence.Contains("reicht die Kasse nicht")||sentence.Contains("Sanierung")?Rust:Ink,15,19)+7;
            forecastSentences++;
        }
    }
}
