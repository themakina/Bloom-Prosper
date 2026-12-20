using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Ursachen für Güte und Ertrag eines Beets (BP-091.07, erste Stufe). Jeder Einfluss stammt aus derselben Rechnung,
// mit der der Kern die Güte (Game.GradeWith mit dem Standorteinfluss aus Response) und die erwartete Ernte
// (Game.ProjectedYield) bestimmt. Die Einflüsse ergeben zusammen den gerechneten Wert. Greift eine Grenze (Güte C bis A,
// Mindesternte ein Stück), steht sie als eigener Eintrag. Ein Einfluss ohne Wirkung erscheint nicht.
public sealed record BedCause(string Label,int Grade,int Units,string Advice);  // ↳ Definiert den Datensatz BedCause
public sealed record BedWeather(string Label,int Count,string Measure,int Grade,int Missing,string Advice);  // ↳ Die Einzelwirkung gilt vor dem Vergleich mit anderen Verlusten.
public sealed record BedCauses(int Bed,string Crop,int Grade,int BaseUnits,int Units,IReadOnlyList<BedCause> Causes)  // ↳ Definiert den Datensatz BedCauses
{  // ↳ Beginn von BedCauses
    // Beide Summen müssen den Werten des Kerns entsprechen: Grundgüte B (1) und Grundertrag des Pflanzmusters.
    public IReadOnlyList<BedWeather> Weather {get;init;}=[];  // ↳ Einzelbelege bleiben außerhalb der Summenzeilen.
    public int WeatherGrade {get;init;}  // ↳ Wirksamer Güteabzug vor der Begrenzung auf A bis C.
    public int WeatherLoss {get;init;}  // ↳ Angerechnete Stück vor Zucht, Mindesternte und Teilernte.
    public int GradeSum=>1+Causes.Sum(c=>c.Grade);  // ↳ GradeSum liefert 1+Causes.Sum(c=>c.Grade)
    public int UnitSum=>BaseUnits+Causes.Sum(c=>c.Units);  // ↳ UnitSum liefert BaseUnits+Causes.Sum(c=>c.Units)
    public bool Losing=>Causes.Any(c=>c.Grade<0||c.Units<0);  // ↳ Losing liefert ob es einen Treffer in Causes gibt
}  // ↳ Ende von BedCauses

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public BedCauses? CausesOf(int bed)  // ↳ Definiert CausesOf mit Rückgabetyp BedCauses?
    {  // ↳ Beginn von CausesOf
        if(F.Find(bed) is not {} t||t.Crop=="")return null;  // ↳ Liefert null, falls F.Find(bed) is not {} t||t.Crop==""
        var causes=new List<BedCause>();  // ↳ Initialisiert causes mit ein neues Objekt vom Typ List<BedCause>
        int grade=1;  // ↳ Initialisiert grade mit 1
        void Grade(string label,int effect,string advice){if(effect==0)return;causes.Add(new(label,effect,0,advice));grade+=effect;}  // ↳ Definiert die lokale Funktion Grade
        Grade("Pflanzdichte",-Planting.For(t).GradePenalty,"Mit mehr Abstand säen.");  // ↳ Ruft Grade auf
        Grade("Dünger",t.Feed?1:0,"Wirkt, solange das Beet gedüngt ist.");  // ↳ Ruft Grade auf
        Grade("Fruchtwechsel",Game.Rotation(t,t.Crop)?1:0,"Nach einer anderen Pflanzenfamilie säen.");  // ↳ Ruft Grade auf
        Grade("Kohlpause",-Game.CabbagePenalty(t),$"Gesät {Game.PauseDays(t.CabbagePause)} zu früh. Kohl erst ein Jahr nach Kreuzblütlern säen.");  // ↳ Kohl aus einer Aussaat in der Kohlpause (BP-040.04).
        Grade("Pflegerückstand",-Math.Min(t.Care,2),"Jäten und pflegen.");  // ↳ Ruft Grade auf
        Grade("Nährstoffmangel",F.Options.Nutrients&&t.Soil.Deficit?-1:0,"Kompost oder Dünger geben.");  // ↳ Ruft Grade auf
        Grade("Standort",t.Exposure>=2?-1:0,"Schatten, Salz und Enge meiden.");  // ↳ Ruft Grade auf

        var impact=Response(t);var r=History(t);  // ↳ Die Ernte selbst entscheidet über beide Abzüge.
        var weather=new List<BedWeather>();  // ↳ Nur belegte Einzelwirkungen öffnen die Detailseite.
        void Document(string label,int count,(int Missing,int Grade) toll,string advice,bool hail=false){  // ↳ Die gespeicherten Ereignisse bleiben von der Regelstufe getrennt.
            if(toll!=(0,0))weather.Add(new(label,count,hail?"Treffer":count==1?"Nacht":"Nächte",toll.Grade,toll.Missing,advice));  // ↳ Wirkungslos gebliebene Zähler auslassen.
        }  // ↳ Ende der Belegaufnahme.
        if(r!=null){  // ↳ Ohne Verlauf keine Witterungsschäden unterstellen.
            Document("Trockenstress",r.Thirst,DryToll(t),"Vor dem Gießen den Bedarf prüfen.");  // ↳ Vergangene Trockenheit belegt keinen heutigen Durst.
            Document("Staunässe",r.Rot,WetToll(t),"Bei nassem Boden mit dem Gießen warten.");  // ↳ Dieselbe Regel wie bei der Pflanzenreaktion verwenden.
            Document("Frost",r.Frost,FrostToll(t),"Bei Frostwarnung abdecken.");  // ↳ Die Linie kann den Frostschaden abmildern.
            Document("Hagel",r.Hail,HailToll(t),HailNetted(t.Id)?"Das Netz wehrt weiteren Hagel ab.":"Vor dem nächsten Hagel ein Netz prüfen.",true);  // ↳ Auch reine Güteverluste zählen.
        }  // ↳ Ende der wirksamen Wetterbelege.
        (string Label,string Advice) Explain(int effect,bool quality){  // ↳ Gleich starke Einflüsse nur einmal verrechnen.
            var leaders=weather.Where(w=>(quality?w.Grade:-w.Missing)==effect).ToArray();  // ↳ Die stärkste Ursache kann je Wert eine andere sein.
            return leaders.Length==1?(leaders[0].Label,leaders[0].Advice):("Mehrere Wetterfolgen","Unter Wetter die Einzelwirkungen vergleichen.");  // ↳ Bei Gleichstand keinen einzelnen Verursacher behaupten.
        }  // ↳ Ende der gemeinsamen Erläuterung.
        int weatherGrade=impact.Grade<0&&weather.Any(w=>w.Grade==impact.Grade)?impact.Grade:0;  // ↳ Die Wettergüte hat in der Pflanzenreaktion Vorrang.
        if(impact.Grade!=0&&weatherGrade==0)Grade(impact.Grade>0?"Bestäubung":"Schäden an der Pflanze",impact.Grade,  // ↳ Für andere Ursachen keine Witterung erfinden.
            impact.Grade>0?"Blühende Wiesen in der Nähe halten die Bestäubung.":"Im Pflanzenverlauf nachsehen.");  // ↳ Zum vorhandenen Nachweis führen.
        if(weatherGrade<0){var why=Explain(weatherGrade,true);Grade(why.Label,weatherGrade,why.Advice);}  // ↳ Höchstens ein Abzug je Messgröße.
        int shown=Math.Clamp(grade,0,2);  // ↳ Initialisiert shown mit den begrenzten Wert aus (grade,0,2)
        if(shown!=grade)causes.Add(new(shown<grade?"Höchste Güte":"Niedrigste Güte",shown-grade,0,shown<grade?"Besser als A geht es nicht.":"Schlechter als C geht es nicht."));  // ↳ Ergänzt new(shown<grade?"Höchste… in causes, falls shown!=grade

        var goods=Content.Goods[t.Crop];  // ↳ Initialisiert goods mit Content.Goods[t.Crop]
        var pattern=Planting.For(t);  // ↳ Initialisiert pattern mit Planting.For(t)
        int units=pattern.Yield;  // ↳ Initialisiert units mit pattern.Yield
        void Units(string label,int effect,string advice){if(effect==0)return;causes.Add(new(label,0,effect,advice));units+=effect;}  // ↳ Definiert die lokale Funktion Units
        int weatherLoss=0;  // ↳ Stärkere Pflanzenschäden verdrängen den Mengenabzug durch Wetter.
        if(r!=null){  // ↳ Den bereits verrechneten Zuchtvorteil als eigene Zeile ausweisen.
            int bred=BredYield(t,r),loss=impact.Missing+bred;  // ↳ Die Summe folgt der Ernte auch bei weiteren möglichen Schäden.
            if(loss>0&&weather.Any(w=>w.Missing==loss)){  // ↳ Nur ein belegter Treffer darf den Abzug erklären.
                weatherLoss=loss;var why=Explain(-loss,false);Units(why.Label,-loss,why.Advice);  // ↳ Gleiche Verluste erscheinen zusammen.
            }else if(loss>0)Units("Schäden an der Pflanze",-loss,"Im Pflanzenverlauf nachsehen.");  // ↳ Die Witterung kostet hier keine zusätzlichen Stücke.
            Units("Ertragslinie",bred,"Die Zuchtlinie trägt mehr.");  // ↳ Der Zuchtvorteil bleibt unverändert.
        }  // ↳ Ende der pflanzenbezogenen Mengenrechnung.
        if(t.Density>0&&F.Options.Nutrients){  // ↳ Führt den Zweig aus, wenn t.Density>0&&F.Options.Nutrients
            var s=t.Soil;  // ↳ Initialisiert s mit t.Soil
            int left=Math.Max(0,goods.Days-t.Age);  // ↳ Initialisiert left mit den größeren Wert aus (0,goods.Days-t.Age)
            Units("Nährstoffe bis zur Ernte",s.Deficit||s.N<pattern.N*left||s.P<pattern.P*left||s.K<pattern.K*left?-1:0,"Vor der Ernte düngen.");  // ↳ Ruft Units auf
        }  // ↳ Ende von Bedingung t.Density>0&&F.Options.Nutrients
        if(t.RemainingCrop>0)Units("Teilernte",t.RemainingCrop-units,"Der restliche Bestand kann noch geerntet werden.");  // ↳ Ruft Units auf, falls t.RemainingCrop>0
        int harvest=Math.Max(1,units);  // ↳ Initialisiert harvest mit den größeren Wert aus (1,units)
        if(harvest!=units)causes.Add(new("Mindesternte",0,harvest-units,"Bei lebenden Pflanzen bleibt ein Stück."));  // ↳ Ein vollständiger Verlust ist nur nach ausdrücklicher Freigabe am letzten Trieb möglich.
        return new(t.Id,t.Crop,shown,pattern.Yield,harvest,causes){Weather=weather,WeatherGrade=weatherGrade,WeatherLoss=weatherLoss};  // ↳ Belege zeigen, ohne sie erneut zu buchen.
    }  // ↳ Ende von CausesOf

    // Alle bepflanzten Beete, die weniger als Güte A oder weniger als ihren Grundertrag bringen, die größten Verluste zuerst.
    public IReadOnlyList<BedCauses> CropCauses()=>F.Tiles.Where(t=>t.Crop!="").Select(t=>CausesOf(t.Id)!)  // ↳ CropCauses liefert eine Liste aus F.Tiles.Where(t=>t.Crop!="").Select(t…
        .OrderByDescending(c=>c.BaseUnits-c.Units).ThenBy(c=>c.Grade).ThenBy(c=>c.Bed).ToList();  // ↳ Ergänzt die Argumente von F.Tiles.Where(t=>t.Crop!="")…
}  // ↳ Ende von Valley
