using System.Text.Json.Serialization;  // ↳ Steuert, welche Angaben der Spielstand schreibt.
using Bloom;  // ↳ Nutzt Euro, Ergebnisse, Pflanzmuster und das Hauptbuch des Kerns.
using static Bloom.Result;  // ↳ Kurzformen Yes und No für Rückmeldungen.
namespace Tal;  // ↳ Ordnet Lüftung und Schattierung dem Tal zu.

// BP-045.06 · BP-045.07 · BP-045.01 · Lüftung und Schattierung des Gewächshauses.
// Ein Gewächshaus ohne Eintrag bleibt geschlossen und rechnet genau wie bisher: ClimateGrid.At legt den Glasüberschuss
// 4,6 °C plus 0,28 °C je Lichtstunde auf die Außenluft, die Feuchte steigt um 9 Punkte. Der Dachflügel lässt sich von
// Hand öffnen und schließen. Ein gekaufter Fensteröffner (Wachszylinder) öffnet einen entriegelten Flügel ohne Strom ab
// 17 °C Innenluft und steht bei 26 °C ganz offen. Er folgt der Wärme mit Verzögerung: beim Erwärmen in etwa 20 Minuten,
// beim Abkühlen in etwa einer Stunde. Ein von Hand geschlossener Flügel ist sofort zu. Ein Schattiergewebe unter dem Dach
// überspannt die Reihen von der Rückwand her zur Hälfte oder ganz und nimmt ihnen die Hälfte des Lichts.
// Der Tagesverlauf entsteht in 10-Minuten-Schritten aus Außenluft, Sonnenhöhe und den Handgriffen des Tages. Er braucht
// keinen Takt im Spielablauf: Die Handgriffe stehen mit ihrer Minute im Spielstand, bis zum Tagesende gilt der zuletzt
// gewählte Zustand. Das Hofklima nimmt daraus die mittlere Öffnung zwischen 11 und 17 Uhr (Wärme und Feuchte) und den
// Lichtanteil des Gewebes. Bleibt die Lüftung am Abend offen, erreicht die Nachtkälte des Tals auch die Pflanzen unter
// Glas. Ein geschlossenes Glashaus gilt nachts weiter als geschützt wie bisher.

// Ein Handgriff des Tages: ab dieser Minute gelten Lüftung und Schattierung.
public sealed record GlassStep([property:JsonRequired] int Minute,[property:JsonRequired] int Vent,[property:JsonRequired] int Shade);  // ↳ Minute 0 bis 1439, Lüftung 0 bis 2, Schattierung in Vierteln.

public sealed class GlassRoom  // ↳ Speicherteil eines Gewächshauses mit Öffner, Gewebe oder geänderter Lüftung.
{  // ↳ Beginn von GlassRoom
    public const int Shut=0,Open=1,Auto=2;  // ↳ Lüftung: geschlossen, von Hand offen, Fensteröffner arbeitet.
    public const int Quarters=4,Half=2,LogLimit=96;  // ↳ Gewebe in Vierteln der Tiefe, halbe Bahn, höchstens 96 Wechsel am Tag.
    public const decimal OpenerPrice=46,ClothPrice=24;  // ↳ Getrennte Preise, kein Paket: Fensteröffner und Schattiergewebe.
    public int Site;  // ↳ Objektnummer des Gewächshauses.
    public int Opener,Cloth;  // ↳ Einbautag von Fensteröffner und Gewebe, 0 ohne.
    public int Vent,Shade;  // ↳ Lüftung und ausgezogene Viertel jetzt.
    public int Day,DawnVent,DawnShade;  // ↳ Tag des Protokolls und Zustand um 0 Uhr dieses Tages.
    public List<GlassStep> Log=[];  // ↳ Wechsel an Tag Day in zeitlicher Folge.
    internal int Stamp;  // ↳ Zählt jede Änderung, damit der Tagesverlauf neu entsteht.
    internal GlassDay? Cached;  // ↳ Zuletzt berechneter Tagesverlauf.
    internal ClimateGrid? CachedGrid;  // ↳ Hofklima, aus dem der Verlauf stammt.
    internal int CachedStamp=-1,CachedDay;  // ↳ Änderungsstand und Tag des Verlaufs.
    internal string? CachedSky;  // ↳ Wetter des Verlaufs.
}  // ↳ Ende von GlassRoom

// Tagesverlauf in 10-Minuten-Schritten von 0 bis 24 Uhr samt Tageswerten für Hofklima, Nacht und Reihen.
public sealed class GlassDay  // ↳ Rechenergebnis, nicht gespeichert.
{  // ↳ Beginn von GlassDay
    public const int Step=10,Steps=1440/Step+1;  // ↳ 145 Stützstellen, die letzte um Mitternacht.
    public readonly float[] Opening=new float[Steps],Inside=new float[Steps],Outside=new float[Steps];  // ↳ Flügelstellung 0 bis 1, Luft innen und außen in °C.
    public readonly byte[] Vent=new byte[Steps],Shade=new byte[Steps];  // ↳ Lüftung und Gewebe je Stützstelle.
    public readonly float[] Covered=new float[GlassRoom.Quarters+1];  // ↳ Anteil des Tageslichts, in dem mindestens q Viertel überspannt waren.
    public float Vented,Night,Light=1,Warm,Sky;  // ↳ Öffnung 11 bis 17 Uhr, Öffnung am Abend und in der Nacht, Lichtanteil, Außenluft, Licht im Freien.
}  // ↳ Ende von GlassDay

// Vorschau vor dem Kauf: Nachmittagsluft heute geschlossen und mit Öffner, erfasste Hitzetage der Kultur.
public sealed record GlassOutlook(int Closed,int Vented,int HotDays,int Observed,decimal Price);  // ↳ Ganze Grad wie HeatToday, Tage aus der Pflanzengeschichte.

public sealed partial class Valley  // ↳ Ergänzt das Tal um Lüftung und Schattierung unter Glas.
{  // ↳ Beginn von Valley
    // Volle Öffnung nimmt 58 % des Glasüberschusses und die ganze Zusatzfeuchte. Das Gewebe hält die Hälfte des Lichts ab.
    public const float VentCool=.58f,ClothLoss=.5f;  // ↳ Wirkung von Lüftung und Gewebe.
    public const float OpenerStart=17,OpenerFull=26;  // ↳ Wachszylinder beginnt bei 17 °C und ist bei 26 °C ganz offen.
    const float NightGlass=1.5f,NightOpen=.2f;  // ↳ Nachts hält geschlossenes Glas 1,5 °C, ab 20 % mittlerer Öffnung wirkt die Nachtkälte.
    static readonly float OpenStep=1-MathF.Exp(-GlassDay.Step/20f),CloseStep=1-MathF.Exp(-GlassDay.Step/60f);  // ↳ Anteil der Annäherung je Schritt: öffnen in 20, schließen in 60 Minuten.
    const int WarmFrom=660/GlassDay.Step,WarmTo=1020/GlassDay.Step,EveningFrom=1140/GlassDay.Step,NightSteps=360/GlassDay.Step;  // ↳ 11 bis 17 Uhr, ab 19 Uhr und sechs Nachtstunden nach Mitternacht.

    public GlassRoom? GlassOf(int site)=>S.Glass?.Find(g=>g.Site==site);  // ↳ Speicherteil des Gewächshauses oder null.
    static bool OwnGlass(Site? b)=>b is {Kind:"glass",Owner:0};  // ↳ Nur das eigene Gewächshaus hat Lüftung und Gewebe.

    // Was das Hofklima am Gewächshaus braucht: Lichtanteil, Rest des Glasüberschusses und Rest der Zusatzfeuchte.
    internal readonly record struct GlassAir(float Light,float Keep,float Damp)  // ↳ Alle drei 1 im geschlossenen Haus ohne Gewebe.
    {  // ↳ Beginn von GlassAir
        public static readonly GlassAir Closed=new(1,1,1);  // ↳ Bisheriges Glashaus.
    }  // ↳ Ende von GlassAir
    internal GlassAir GlassAirOf(int site)  // ↳ Tageswirkung von Lüftung und Gewebe für ClimateGrid.At.
    {  // ↳ Beginn von GlassAirOf
        if(GlassOf(site) is not {} room||By(site) is not {} b||!OwnGlass(b))return GlassAir.Closed;  // ↳ Ohne Eintrag rechnet das Glashaus wie bisher.
        var day=GlassToday(room,b);  // ↳ Tagesverlauf aus dem Zwischenspeicher oder neu.
        return new(day.Light,1-VentCool*day.Vented,1-day.Vented);  // ↳ Ohne Öffnung und Gewebe genau 1, 1 und 1.
    }  // ↳ Ende von GlassAirOf

    // Tagesverlauf des Gewächshauses, solange sich Handgriffe, Hofklima und Wetter nicht ändern.
    internal GlassDay GlassToday(GlassRoom room,Site b)  // ↳ Rechnet höchstens einmal je Stand.
    {  // ↳ Beginn von GlassToday
        var grid=Climate;  // ↳ Hofklima des heutigen Tages.
        if(room.Cached is {} done&&room.CachedGrid==grid&&room.CachedStamp==room.Stamp&&room.CachedDay==F.Day&&room.CachedSky==F.Weather)return done;  // ↳ Unveränderter Stand.
        var day=Simulate(room,b);  // ↳ Neuer Verlauf.
        room.Cached=day;room.CachedGrid=grid;room.CachedStamp=room.Stamp;room.CachedDay=F.Day;room.CachedSky=F.Weather;  // ↳ Merkt Ergebnis und Schlüssel.
        return day;  // ↳ Liefert den Verlauf.
    }  // ↳ Ende von GlassToday

    // Außenluft im Tageslauf: am kältesten um 5 Uhr (Nachttief wie in der Frostkette), am wärmsten um 14:30 Uhr.
    static float Outdoor(int minute,float warm,float low)  // ↳ Kosinusbogen zwischen Nachttief und Tageswert.
    {  // ↳ Beginn von Outdoor
        const float Dawn=300,Peak=870;  // ↳ 5:00 und 14:30 Uhr.
        float shape=minute<Dawn?.5f+.5f*MathF.Cos(MathF.PI*(minute+1440-Peak)/(1440+Dawn-Peak)):  // ↳ Nach Mitternacht kühlt es bis 5 Uhr weiter ab.
            minute<Peak?.5f-.5f*MathF.Cos(MathF.PI*(minute-Dawn)/(Peak-Dawn)):  // ↳ Am Vormittag steigt die Luft bis 14:30 Uhr.
            .5f+.5f*MathF.Cos(MathF.PI*(minute-Peak)/(1440+Dawn-Peak));  // ↳ Danach fällt sie bis zum nächsten Morgen.
        return low+(warm-low)*shape;  // ↳ Zwischen Nachttief und Tageswert.
    }  // ↳ Ende von Outdoor
    // Der Wachszylinder dehnt sich mit der Innenluft: zu unter 17 °C, ganz offen ab 26 °C, dazwischen weich.
    static float Wax(float inside)  // ↳ Zielstellung des Öffners.
    {  // ↳ Beginn von Wax
        float x=Math.Clamp((inside-OpenerStart)/(OpenerFull-OpenerStart),0,1);  // ↳ Anteil zwischen Anfangs- und Volltemperatur.
        return x*x*(3-2*x);  // ↳ Weicher Übergang ohne Sprung.
    }  // ↳ Ende von Wax
    // Reihe row von rows ist überspannt, sobald mindestens so viele Viertel ausgezogen sind, dass ihre Mitte bedeckt ist.
    internal static int Quarter(int row,int rows)=>Math.Clamp((int)MathF.Floor(GlassRoom.Quarters*(row+.5f)/Math.Max(1,rows))+1,1,GlassRoom.Quarters);  // ↳ Benötigte Viertel ab der Rückwand.

    GlassDay Simulate(GlassRoom room,Site b)  // ↳ Rechnet den Tag aus Außenluft, Sonne und Handgriffen.
    {  // ↳ Beginn von Simulate
        var day=new GlassDay();  // ↳ Leerer Verlauf.
        var open=Climate.At(CentreOf(b),b.Id);  // ↳ Luft und Licht am Gewächshaus ohne Glas, wie in ClimateAt.
        float warm=open.Temperature,low=warm-NightDrop(F.Weather),light=open.SunHours*.87f;  // ↳ Tageswert, Nachttief wie in der Frostkette und Licht unter Glas.
        float noon=MathF.Max(.05f,SunPosition.At(F.Season,F.Date,F.Options.Length,12.05f).Height);  // ↳ Sonnenhöhe zur Mittagszeit als Bezug.
        bool today=room.Day==F.Day;  // ↳ Nur heutige Handgriffe ändern den Tag.
        int vent=today?room.DawnVent:room.Vent,shade=today?room.DawnShade:room.Shade,next=0;  // ↳ Zustand um 0 Uhr.
        float p=0,sunSum=0;  // ↳ Flügelstellung und Summe der Sonnenhöhen.
        Span<float> covered=stackalloc float[GlassRoom.Quarters+1];  // ↳ Sonne unter mindestens q Vierteln Gewebe.
        for(int k=0;k<GlassDay.Steps;k++){  // ↳ Alle zehn Minuten von 0 bis 24 Uhr.
            int minute=k*GlassDay.Step;  // ↳ Uhrzeit der Stützstelle.
            while(today&&next<room.Log.Count&&room.Log[next].Minute<=minute){vent=room.Log[next].Vent;shade=room.Log[next].Shade;next++;}  // ↳ Übernimmt Handgriffe bis zu dieser Minute.
            float sun=MathF.Max(0,SunPosition.At(F.Season,F.Date,F.Options.Length,minute/60f).Height)/noon;  // ↳ Sonnenhöhe relativ zum Mittag.
            float outside=Outdoor(minute,warm,low);  // ↳ Außenluft zu dieser Zeit.
            float excess=NightGlass+(4.6f-NightGlass+light*(1-ClothLoss*shade/(float)GlassRoom.Quarters)*.28f)*sun;  // ↳ Glasüberschuss: nachts 1,5 °C, mittags wie im Hofklima, Gewebe dämpft den Sonnenanteil.
            if(vent==GlassRoom.Shut)p=0;  // ↳ Verriegelter oder von Hand geschlossener Flügel ist sofort zu.
            else if(vent==GlassRoom.Open)p=1;  // ↳ Von Hand geöffneter Flügel steht ganz offen.
            else if(k==0)for(int i=0;i<8;i++)p=Wax(outside+excess*(1-VentCool*p));  // ↳ Um Mitternacht steht der Öffner im Gleichgewicht mit der Luft.
            else{float aim=Wax(outside+excess*(1-VentCool*p));p+=(aim-p)*(aim>p?OpenStep:CloseStep);}  // ↳ Danach folgt er der Innenluft verzögert, schließen dauert länger.
            day.Opening[k]=p;day.Outside[k]=outside;day.Inside[k]=outside+excess*(1-VentCool*p);  // ↳ Hält Stellung und Luft fest.
            day.Vent[k]=(byte)vent;day.Shade[k]=(byte)shade;sunSum+=sun;  // ↳ Hält Zustand und Sonne fest.
            for(int q=1;q<=shade;q++)covered[q]+=sun;  // ↳ Sonne über den überspannten Vierteln.
        }  // ↳ Ende der Stützstellen.
        float warmHours=0,evening=0;  // ↳ Summen für Tag und Nacht.
        for(int k=WarmFrom;k<=WarmTo;k++)warmHours+=day.Opening[k];  // ↳ Öffnung in den warmen Stunden.
        for(int k=EveningFrom;k<GlassDay.Steps;k++)evening+=day.Opening[k];  // ↳ Öffnung am Abend bis Mitternacht.
        day.Vented=warmHours/(WarmTo-WarmFrom+1);  // ↳ Mittlere Öffnung zwischen 11 und 17 Uhr.
        day.Night=(evening+day.Opening[^1]*NightSteps)/(GlassDay.Steps-EveningFrom+NightSteps);  // ↳ Abend und Nacht mit dem Stand um Mitternacht.
        float shaded=0;  // ↳ Summe der überspannten Anteile.
        for(int q=1;q<=GlassRoom.Quarters;q++){day.Covered[q]=sunSum>0?covered[q]/sunSum:0;shaded+=day.Covered[q];}  // ↳ Lichtanteil je Viertel.
        day.Light=1-ClothLoss*shaded/GlassRoom.Quarters;  // ↳ Mittleres Licht im Haus, ohne Gewebe genau 1.
        day.Warm=warm;day.Sky=open.SunHours;  // ↳ Für Vorschau und Nacht.
        return day;  // ↳ Liefert den Verlauf.
    }  // ↳ Ende von Simulate

    // Nachmittagsluft unter Glas wie in ClimateAt: Außenluft plus gelüfteter Glasüberschuss mit dem Licht des Tages.
    static float Afternoon(GlassDay d)=>d.Warm+(4.6f+d.Sky*(.87f*d.Light)*.28f)*(1-VentCool*d.Vented);  // ↳ Gleiche Rechnung und Reihenfolge wie im Hofklima.
    // Nachtluft unter Glas, wenn die Lüftung am Abend und in der Nacht offen blieb, sonst null wie bisher.
    public int? GlassNight(Site b)  // ↳ Ganze Grad wie das Nachttief der Frostkette.
    {  // ↳ Beginn von GlassNight
        if(!OwnGlass(b)||GlassOf(b.Id) is not {} room)return null;  // ↳ Ohne Eintrag bleibt das Haus geschützt.
        var day=GlassToday(room,b);  // ↳ Heutiger Verlauf.
        return day.Night<NightOpen?null:NightLow(day.Warm+NightGlass*(1-VentCool*day.Night),F.Weather);  // ↳ Offener Flügel lässt die Nachtkälte herein.
    }  // ↳ Ende von GlassNight

    // Licht der einzelnen Pflanze: Reihen unter dem Gewebe erhalten weniger, die übrigen das volle Licht unter Glas.
    internal LocalClimate GlassRow(Site b,Planting layout,int plant,LocalClimate micro)  // ↳ Verteilt das Hausmittel auf die Reihen.
    {  // ↳ Beginn von GlassRow
        if(!OwnGlass(b)||GlassOf(b.Id) is not {Cloth:>0} room||GlassToday(room,b) is not {Light:<1f} day)return micro;  // ↳ Ohne Gewebe unverändert.
        float share=1-ClothLoss*day.Covered[Quarter(plant/Math.Max(1,layout.Across),layout.Rows)];  // ↳ Lichtanteil dieser Reihe über den Tag.
        return micro with{SunHours=micro.SunHours/day.Light*share};  // ↳ Vom Hausmittel zur Reihe.
    }  // ↳ Ende von GlassRow

    // Zustand zu einer Minute des heutigen Tages.
    static (int Vent,int Shade) StateAt(GlassRoom? room,int day,int minute)  // ↳ Liest das Tagesprotokoll.
    {  // ↳ Beginn von StateAt
        if(room==null)return (GlassRoom.Shut,0);  // ↳ Ohne Eintrag geschlossen und ohne Gewebe.
        if(room.Day!=day)return (room.Vent,room.Shade);  // ↳ Heute noch kein Wechsel.
        int vent=room.DawnVent,shade=room.DawnShade;  // ↳ Zustand um 0 Uhr.
        foreach(var s in room.Log){if(s.Minute>minute)break;vent=s.Vent;shade=s.Shade;}  // ↳ Alle Wechsel bis zur Minute.
        return (vent,shade);  // ↳ Liefert den Zustand.
    }  // ↳ Ende von StateAt
    int Now=>(int)Math.Clamp(Math.Floor(F.Minutes),0,1439);  // ↳ Aktuelle Spielminute des Tages.

    // Stellung des Dachflügels jetzt, 0 zu bis 1 ganz offen. Hand sofort, Öffner aus dem Verlauf.
    public float GlassOpening(int site)  // ↳ Für Bild und Proben.
    {  // ↳ Beginn von GlassOpening
        if(By(site) is not {} b||!OwnGlass(b)||GlassOf(site) is not {} room)return 0;  // ↳ Ohne Eintrag geschlossen.
        int minute=Now;var (vent,_)=StateAt(room,F.Day,minute);  // ↳ Zustand dieser Minute.
        if(vent!=GlassRoom.Auto)return vent==GlassRoom.Open?1:0;  // ↳ Hand: ganz offen oder zu.
        var day=GlassToday(room,b);int k=Math.Min(GlassDay.Steps-2,minute/GlassDay.Step);  // ↳ Stützstelle vor der Minute.
        float f=Math.Clamp((minute-k*GlassDay.Step)/(float)GlassDay.Step,0,1);  // ↳ Anteil bis zur nächsten Stützstelle.
        return day.Opening[k]+(day.Opening[k+1]-day.Opening[k])*f;  // ↳ Linear zwischen zwei Stützstellen.
    }  // ↳ Ende von GlassOpening
    // Ausgezogene Viertel jetzt.
    public int GlassShade(int site)=>OwnGlass(By(site))?StateAt(GlassOf(site),F.Day,Now).Shade:0;  // ↳ Für Bild und Proben.

    // Einstrahlung auf Reihe row von rows zur Minute minute in W/m² unter Glas, ohne Schatten der Nachbarn.
    public float RowLight(int site,int row,int rows,int minute)  // ↳ Zeigt, welche Reihen das Gewebe abdeckt.
    {  // ↳ Beginn von RowLight
        if(!OwnGlass(By(site)))return 0;  // ↳ Nur eigene Gewächshäuser.
        int shade=StateAt(GlassOf(site),F.Day,Math.Clamp(minute,0,1439)).Shade;  // ↳ Gewebe zu dieser Minute.
        float sun=MathF.Max(0,SunPosition.At(F.Season,F.Date,F.Options.Length,minute/60f).Height);  // ↳ Sonnenhöhe als Sinus.
        return 1000*sun*ClimateGrid.Flux(F.Weather)*.87f*(shade>=Quarter(row,rows)?1-ClothLoss:1);  // ↳ Klare Sonne, Wetter, Glas und Gewebe.
    }  // ↳ Ende von RowLight

    // ---------------------------------------------------------------------------------------------------------------
    // Handgriffe: Der Hofbesitzer geht zur Tür des Gewächshauses. Lüftung, Gewebe und Einbau ändern sich erst bei
    // Ankunft. Der Auftrag nutzt den vorhandenen Schaltauftrag "switch_site" mit eigenem Teil in K.
    internal static bool GlassJob(string part)=>part is "vent" or "shade" or "fit_vent" or "fit_shade";  // ↳ Teile des Gewächshauses.
    internal static double GlassSeconds(string part)=>part switch{"vent"=>1.2,"shade"=>2,"fit_vent"=>12,_=>16};  // ↳ Dauer in Spielminuten bei 1×.

    // Gründe, aus denen der Handgriff am heutigen Stand nicht passt. Geld prüft erst GlassMoney.
    string? GlassConflict(Site b,string part,int units)  // ↳ Bauliche und zeitliche Gründe.
    {  // ↳ Beginn von GlassConflict
        var room=GlassOf(b.Id);  // ↳ Vorhandener Speicherteil.
        bool opener=room?.Opener>0,cloth=room?.Cloth>0;  // ↳ Eingebaute Teile.
        int vent=room?.Vent??GlassRoom.Shut,shade=room?.Shade??0;  // ↳ Heutiger Zustand.
        if(room!=null&&room.Day==F.Day&&room.Log.Count>=GlassRoom.LogLimit&&part is "vent" or "shade" or "fit_vent")return "Für heute sind genug Wechsel eingetragen.";  // ↳ Begrenzt das Tagesprotokoll.
        return part switch{  // ↳ Je Teil eigene Gründe.
            "vent"=>units is <GlassRoom.Shut or >GlassRoom.Auto?"Unbekannte Stellung.":units==vent?"Bereits eingestellt.":  // ↳ Gültige und neue Stellung.
                units==GlassRoom.Auto&&!opener?"Erst einen Fensteröffner einbauen.":  // ↳ Selbsttätig nur mit Öffner.
                units==GlassRoom.Open&&opener?"Der Fensteröffner führt den Flügel. Entriegle ihn, dann öffnet er bei Wärme.":null,  // ↳ Mit Öffner keine Handstellung.
            "shade"=>!cloth?"Erst ein Schattiergewebe anbringen.":units is <0 or >GlassRoom.Quarters?"Unbekannte Bahnlänge.":  // ↳ Gewebe vorhanden und Länge gültig.
                units==shade?"Bereits eingestellt.":null,  // ↳ Nur echte Wechsel.
            "fit_vent"=>units!=1?"Unbekannter Einbau.":opener?"Der Fensteröffner ist bereits eingebaut.":null,  // ↳ Ein Öffner je Gewächshaus.
            "fit_shade"=>units!=1?"Unbekannter Einbau.":cloth?"Das Schattiergewebe hängt bereits.":null,  // ↳ Ein Gewebe je Gewächshaus.
            _=>"Unbekannter Handgriff."};  // ↳ Andere Teile gibt es nicht.
    }  // ↳ Ende von GlassConflict
    string? GlassMoney(string part)  // ↳ Kasse und Buchungsrahmen für den Einbau.
    {  // ↳ Beginn von GlassMoney
        if(part is not ("fit_vent" or "fit_shade"))return null;  // ↳ Handgriffe kosten nichts.
        decimal price=part=="fit_vent"?GlassRoom.OpenerPrice:GlassRoom.ClothPrice;  // ↳ Getrennte Preise.
        string item=part=="fit_vent"?"den Fensteröffner":"das Schattiergewebe";  // ↳ Benennt das Teil.
        return F.Money<price?$"Für {item} fehlen {Euro.Show(price-F.Money)}.":!WaterBudget(price)?"Der heutige Buchungsrahmen ist ausgeschöpft.":null;  // ↳ Wie bei der Wetterstation.
    }  // ↳ Ende von GlassMoney

    public Result SetVent(int site,int vent)=>GlassOrder(site,"vent",vent);  // ↳ 0 schließen, 1 von Hand öffnen, 2 Öffner entriegeln.
    public Result SetShade(int site,int quarters)=>GlassOrder(site,"shade",quarters);  // ↳ 0 einziehen, 2 halb, 4 ganz ausziehen.
    public Result FitOpener(int site)=>GlassOrder(site,"fit_vent",1);  // ↳ Fensteröffner einbauen.
    public Result FitCloth(int site)=>GlassOrder(site,"fit_shade",1);  // ↳ Schattiergewebe anbringen.
    Result GlassOrder(int site,string part,int units)  // ↳ Stellt den Auftrag wie beim Schalten einer Leuchte ein.
    {  // ↳ Beginn von GlassOrder
        if(By(site) is not {} b||!OwnGlass(b))return No("Kein eigenes Gewächshaus.");  // ↳ Nur das eigene Gewächshaus.
        if(StaffClaim("switch_site",b,Player.Jobs) is {} held)return No(held);  // ↳ Pflege und Handgriffe am selben Gewächshaus teilen sich das Arbeitsziel.
        if((GlassConflict(b,part,units)??GlassMoney(part)) is {} why)return No(why);  // ↳ Nennt den Sperrgrund.
        if(Player.Jobs.Count!=0||Player.Dispatch!=null||Trip?.Actor==0)return No("Erst die aktuelle Tätigkeit beenden.");  // ↳ Wie beim Schaltauftrag.
        var approaches=b.Entrance?new HashSet<Cell>{b.Door}:  // ↳ Zugang über die Tür.
            new HashSet<Cell>{b.At.Offset(1,0),b.At.Offset(-1,0),b.At.Offset(0,1),b.At.Offset(0,-1)};  // ↳ Sonst die Nachbarfelder.
        approaches.RemoveWhere(p=>!Map.Free(p));  // ↳ Nur freie Felder.
        if(approaches.Count==0||Map.Nearest(Player.Next??Player.At,approaches) is not {} goal)return No("Kein freier Platz an der Tür.");  // ↳ Ohne Zugang kein Auftrag.
        Player.Jobs.Add(new("switch_site",goal,b.Id,part,Units:units));  // ↳ Derselbe Schaltauftrag wie an Leuchte und Zulauf.
        Revision++;return Yes(GlassWord(part,units)+" · Auftrag angenommen.");  // ↳ Neuer Hofstand.
    }  // ↳ Ende von GlassOrder
    static string GlassWord(string part,int units)=>part switch{  // ↳ Name des Handgriffs in Meldungen.
        "vent"=>units switch{GlassRoom.Open=>"Dachfenster öffnen",GlassRoom.Auto=>"Fensteröffner entriegeln",_=>"Dachfenster schließen"},  // ↳ Lüftung.
        "shade"=>units==0?"Schattierung einziehen":units==GlassRoom.Quarters?"Schattierung ganz ausziehen":"Schattierung halb ausziehen",  // ↳ Gewebe.
        "fit_vent"=>"Fensteröffner einbauen",_=>"Schattiergewebe anbringen"};  // ↳ Einbau.

    // Beim Laden und bei Ankunft: Der Auftrag passt zu Tür, Gewächshaus und heutigem Stand.
    internal bool ValidGlassJob(TaskOrder j)  // ↳ Prüft Ort, Teil und Stellung.
    {  // ↳ Beginn von ValidGlassJob
        if(By(j.Id) is not {} b||!OwnGlass(b)||!Map.Free(j.Goal))return false;  // ↳ Eigenes Gewächshaus und freier Standplatz.
        if(b.Entrance?b.Door!=j.Goal:Math.Abs(b.At.X-j.Goal.X)+Math.Abs(b.At.Z-j.Goal.Z)!=1)return false;  // ↳ Standplatz an der Tür.
        return GlassConflict(b,j.K,j.Units)==null&&j==new TaskOrder("switch_site",j.Goal,b.Id,j.K,Units:j.Units);  // ↳ Keine weiteren Angaben im Auftrag.
    }  // ↳ Ende von ValidGlassJob
    Result TurnGlass(Agent a,TaskOrder j)  // ↳ Führt den Handgriff bei Ankunft aus.
    {  // ↳ Beginn von TurnGlass
        if(a!=Player||a.At!=j.Goal||!ValidGlassJob(j))return No("Auftrag am Gewächshaus überholt. Bitte den Zustand erneut ansehen.");  // ↳ Veralteter Auftrag ändert nichts.
        if(GlassMoney(j.K) is {} why)return No(why);  // ↳ Kasse reicht nicht mehr.
        var room=GlassOf(j.Id);  // ↳ Vorhandener Speicherteil.
        if(room==null)(S.Glass??=[]).Add(room=new(){Site=j.Id});  // ↳ Legt ihn beim ersten Handgriff an.
        switch(j.K){  // ↳ Je Teil.
            case "fit_vent":  // ↳ Fensteröffner einbauen.
                Pay("Ausbau",GlassRoom.OpenerPrice,"vent",0,j.Id);room.Opener=F.Day;  // ↳ Bucht das Gerät über den gemeinsamen Buchungsweg.
                Change(room,GlassRoom.Auto,room.Shade);  // ↳ Der eingebaute Öffner arbeitet sofort.
                return Yes($"Fensteröffner eingebaut · öffnet ab {OpenerStart:0} °C · −{Euro.Show(GlassRoom.OpenerPrice)}");  // ↳ Meldet Wirkung und Preis.
            case "fit_shade":  // ↳ Schattiergewebe anbringen.
                Pay("Ausbau",GlassRoom.ClothPrice,"shade",0,j.Id);room.Cloth=F.Day;room.Stamp++;  // ↳ Bucht das Gewebe, es bleibt eingezogen.
                return Yes($"Schattiergewebe angebracht · eingezogen · −{Euro.Show(GlassRoom.ClothPrice)}");  // ↳ Meldet Preis.
            case "vent":Change(room,j.Units,room.Shade);return Yes(GlassWord(j.K,j.Units));  // ↳ Stellt die Lüftung um.
            default:Change(room,room.Vent,j.Units);return Yes(GlassWord(j.K,j.Units));  // ↳ Zieht das Gewebe aus oder ein.
        }  // ↳ Ende der Teile.
    }  // ↳ Ende von TurnGlass
    // Schreibt einen Wechsel ins Tagesprotokoll. Am ersten Wechsel eines Tages wird der Vortag abgeschlossen.
    void Change(GlassRoom room,int vent,int shade)  // ↳ Gilt ab der aktuellen Minute.
    {  // ↳ Beginn von Change
        if(room.Day!=F.Day){room.DawnVent=room.Vent;room.DawnShade=room.Shade;room.Log.Clear();room.Day=F.Day;}  // ↳ Neuer Tag beginnt mit dem Zustand vom Vorabend.
        room.Log.Add(new(Now,vent,shade));room.Vent=vent;room.Shade=shade;room.Stamp++;  // ↳ Neuer Zustand mit Minute.
    }  // ↳ Ende von Change

    // Speicherteil beim Laden und Speichern: eigenes Gewächshaus, gültige Tage, Protokoll in zeitlicher Folge.
    internal bool ValidGlass()  // ↳ Prüft alle Einträge.
    {  // ↳ Beginn von ValidGlass
        if(S.Glass==null)return true;  // ↳ Höfe ohne Eintrag speichern das Feld nicht.
        if(S.Glass.Count==0)return false;  // ↳ Eine leere Liste entsteht nicht.
        var seen=new HashSet<int>();  // ↳ Ein Eintrag je Gewächshaus.
        foreach(var r in S.Glass){  // ↳ Prüft jeden Eintrag.
            if(r==null||!seen.Add(r.Site)||!OwnGlass(By(r.Site))||r.Log==null||r.Log.Count>GlassRoom.LogLimit)return false;  // ↳ Eigenes Gewächshaus, begrenztes Protokoll.
            if(r.Opener<0||r.Opener>F.Day||r.Cloth<0||r.Cloth>F.Day||r.Day<0||r.Day>F.Day||r.Log.Count>0&&r.Day==0)return false;  // ↳ Tage nicht in der Zukunft.
            bool Fits(int vent,int shade)=>vent is >=GlassRoom.Shut and <=GlassRoom.Auto&&(vent!=GlassRoom.Auto||r.Opener>0)&&  // ↳ Selbsttätig nur mit Öffner.
                shade is >=0 and <=GlassRoom.Quarters&&(shade==0||r.Cloth>0);  // ↳ Gewebe nur, wenn angebracht.
            if(!Fits(r.Vent,r.Shade)||r.Vent==GlassRoom.Open&&r.Opener>0||!Fits(r.DawnVent,r.DawnShade))return false;  // ↳ Mit Öffner keine Handstellung.
            int previous=0;  // ↳ Minuten in zeitlicher Folge.
            foreach(var s in r.Log){if(s==null||s.Minute<previous||s.Minute>1439||!Fits(s.Vent,s.Shade))return false;previous=s.Minute;}  // ↳ Jeder Wechsel gültig.
            var (vent,shade)=r.Log.Count>0?(r.Log[^1].Vent,r.Log[^1].Shade):(r.DawnVent,r.DawnShade);  // ↳ Zuletzt eingetragener Zustand.
            if(vent!=r.Vent||shade!=r.Shade)return false;  // ↳ Muss dem heutigen Zustand entsprechen.
        }  // ↳ Ende der Einträge.
        return true;  // ↳ Alles stimmig.
    }  // ↳ Ende von ValidGlass

    // ---------------------------------------------------------------------------------------------------------------
    // Vorschau für Kauf und Handgriffe. Sie rechnet mit einer Kopie des Speicherteils und ändert nichts am Hof.
    GlassRoom Sketch(Site b,int vent,int shade,bool opener,bool cloth)  // ↳ Wie das Haus mit diesem Zustand ab jetzt wäre.
    {  // ↳ Beginn von Sketch
        var now=GlassOf(b.Id);  // ↳ Heutiger Stand oder keiner.
        var copy=new GlassRoom{Site=b.Id,Opener=now?.Opener??0,Cloth=now?.Cloth??0,Vent=now?.Vent??0,Shade=now?.Shade??0,  // ↳ Übernimmt Teile und Zustand.
            Day=now?.Day??0,DawnVent=now?.DawnVent??0,DawnShade=now?.DawnShade??0,Log=[..now?.Log??[]]};  // ↳ Übernimmt das Tagesprotokoll.
        if(opener&&copy.Opener==0)copy.Opener=F.Day;  // ↳ Angenommener Einbau heute.
        if(cloth&&copy.Cloth==0)copy.Cloth=F.Day;  // ↳ Angenommenes Gewebe.
        if(vent!=copy.Vent||shade!=copy.Shade)Change(copy,vent,shade);  // ↳ Wechsel ab jetzt.
        return copy;  // ↳ Liefert die Kopie.
    }  // ↳ Ende von Sketch
    int AfternoonWith(Site b,int vent,int shade,bool opener=false,bool cloth=false)=>(int)MathF.Floor(Afternoon(Simulate(Sketch(b,vent,shade,opener,cloth),b)));  // ↳ Ganze Grad wie HeatToday.

    // Vorschau vor dem Einbau des Öffners: heute geschlossen gegen selbsttätig und die erfassten Hitzetage der Kultur.
    public GlassOutlook OpenerOutlook(int site)  // ↳ Preis, Wärme und Hitzetage ohne Buchung.
    {  // ↳ Beginn von OpenerOutlook
        if(By(site) is not {} b||!OwnGlass(b))return new(0,0,0,0,GlassRoom.OpenerPrice);  // ↳ Kein Gewächshaus.
        int shade=GlassOf(site)?.Shade??0;  // ↳ Das Gewebe bleibt, wie es ist.
        var days=F.Find(site) is {} t&&History(t) is {} h?h.Days:[];  // ↳ Erfasste Tage der heutigen Kultur.
        return new(AfternoonWith(b,GlassRoom.Shut,shade),AfternoonWith(b,GlassRoom.Auto,shade,opener:true),  // ↳ Geschlossen und mit Öffner.
            days.Count(o=>o.Causes.HasFlag(Injury.Heat)),days.Count,GlassRoom.OpenerPrice);  // ↳ Hitzetage, erfasste Tage und Preis.
    }  // ↳ Ende von OpenerOutlook

    // Handgriffe am Gewächshaus im Rechtsklickmenü, nach den Beetarbeiten.
    IEnumerable<Handle> GlassHandles(Site b)  // ↳ Lüftung, Öffner, Gewebe.
    {  // ↳ Beginn von GlassHandles
        var room=GlassOf(b.Id);  // ↳ Heutiger Stand.
        int vent=room?.Vent??GlassRoom.Shut,shade=room?.Shade??0;  // ↳ Lüftung und Gewebe jetzt.
        Handle Vent(string key,int to,Func<string> effect)=>new(key,GlassWord("vent",to),()=>SetVent(b.Id,to),effect);  // ↳ Lüftungsgriff.
        if(room?.Opener>0)  // ↳ Mit Öffner: entriegeln oder verriegeln.
            yield return vent==GlassRoom.Auto?  // ↳ Je nach Stellung.
                new("vent_lock","Dachfenster verriegeln",()=>SetVent(b.Id,GlassRoom.Shut),()=>$"Der Flügel bleibt zu. Heute am Nachmittag etwa {AfternoonWith(b,GlassRoom.Shut,shade)} °C unter Glas."):  // ↳ Hand schließt sofort.
                Vent("vent_auto",GlassRoom.Auto,()=>$"Öffnet ab {OpenerStart:0} °C ohne Strom und schließt beim Abkühlen verzögert. Heute am Nachmittag etwa {AfternoonWith(b,GlassRoom.Auto,shade)} °C.");  // ↳ Öffner arbeitet.
        else{  // ↳ Ohne Öffner: von Hand.
            yield return vent==GlassRoom.Open?  // ↳ Je nach Stellung.
                Vent("vent_shut",GlassRoom.Shut,()=>$"Hält die Wärme im Glashaus, auch in der Nacht. Heute am Nachmittag etwa {AfternoonWith(b,GlassRoom.Shut,shade)} °C."):  // ↳ Schließen.
                Vent("vent_open",GlassRoom.Open,()=>$"Heute am Nachmittag etwa {AfternoonWith(b,GlassRoom.Open,shade)} statt {AfternoonWith(b,vent,shade)} °C unter Glas. Vor kalten Nächten wieder schließen.");  // ↳ Öffnen.
            yield return new("fit_vent",GlassWord("fit_vent",1),()=>FitOpener(b.Id),()=>OpenerText(OpenerOutlook(b.Id))){Money=GlassRoom.OpenerPrice};  // ↳ Einbau mit Vorschau.
        }  // ↳ Ende ohne Öffner.
        if(room?.Cloth>0){  // ↳ Mit Gewebe: Bahn wählen.
            foreach(int to in new[]{0,GlassRoom.Half,GlassRoom.Quarters})  // ↳ Einziehen, halb, ganz.
                if(to!=shade)yield return new(to==0?"shade_in":to==GlassRoom.Half?"shade_half":"shade_full",GlassWord("shade",to),()=>SetShade(b.Id,to),()=>ShadeText(b,to));  // ↳ Nur echte Wechsel.
        }else yield return new("fit_shade",GlassWord("fit_shade",1),()=>FitCloth(b.Id),()=>  // ↳ Gewebe anbringen.
            "Hängt eingezogen unter dem Dach. Ausgezogen erhalten die überspannten Reihen die Hälfte des Lichts und das Glashaus bleibt kühler."){Money=GlassRoom.ClothPrice};  // ↳ Wirkung vor dem Kauf.
    }  // ↳ Ende von GlassHandles
    static string OpenerText(GlassOutlook o)=>$"Öffnet ab {OpenerStart:0} °C ohne Strom. Heute am Nachmittag geschlossen {o.Closed} °C, mit Öffner etwa {o.Vented} °C. "+  // ↳ Nutzen heute.
        (o.Observed==0?"Für die heutige Kultur sind noch keine Tage erfasst.":$"Die Kultur hier litt an {o.HotDays} von {o.Observed} erfassten Tagen unter Hitze.");  // ↳ Tatsächliche Hitzetage.
    string ShadeText(Site b,int to)  // ↳ Licht der überspannten Reihen und Luft im Haus.
    {  // ↳ Beginn von ShadeText
        int noon=12*60;float open=RowLight(b.Id,0,GlassRoom.Quarters,noon);  // ↳ Mittagslicht einer freien Reihe heute.
        int air=AfternoonWith(b,GlassOf(b.Id)?.Vent??GlassRoom.Shut,to);  // ↳ Nachmittagsluft mit dieser Bahn.
        string area=to==0?"Alle Reihen":to==GlassRoom.Quarters?"Alle Reihen":"Die hintere Hälfte der Reihen";  // ↳ Betroffene Fläche.
        return to==0?$"{area} erhalten wieder das volle Licht, mittags etwa {open:0} W/m². Heute am Nachmittag etwa {air} °C.":  // ↳ Einziehen.
            $"{area} erhalten mittags etwa {open*(1-ClothLoss):0} statt {open:0} W/m². Heute am Nachmittag etwa {air} °C.";  // ↳ Ausziehen.
    }  // ↳ Ende von ShadeText
}  // ↳ Ende von Valley
