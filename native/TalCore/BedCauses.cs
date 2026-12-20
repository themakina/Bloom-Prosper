using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Ursachen für Güte und Ertrag eines Beets (BP-091.07, erste Stufe). Jeder Einfluss stammt aus derselben Rechnung,
// mit der der Kern die Güte (Game.GradeWith mit dem Standorteinfluss aus Response) und die erwartete Ernte
// (Game.ProjectedYield) bestimmt. Die Einflüsse ergeben zusammen den gerechneten Wert. Greift eine Grenze (Güte C bis A,
// Mindesternte ein Stück), steht sie als eigener Eintrag. Ein Einfluss ohne Wirkung erscheint nicht.
public sealed record BedCause(string Label,int Grade,int Units,string Advice);  // ↳ Definiert den Datensatz BedCause
public sealed record BedCauses(int Bed,string Crop,int Grade,int BaseUnits,int Units,IReadOnlyList<BedCause> Causes)  // ↳ Definiert den Datensatz BedCauses
{  // ↳ Beginn von BedCauses
    // Beide Summen müssen den Werten des Kerns entsprechen: Grundgüte B (1) und Grundertrag des Pflanzmusters.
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

        // Standorteinfluss aus dem Pflanzenmodell (Response). Trockenstress, Fäulnis und Frost treffen dieselbe Ernte nur
        // einmal: Es gilt der stärkere Verlust. Ohne Kettenschaden zählt das Schadensmodell, auch eine gute Bestäubung.
        var impact=Response(t);  // ↳ Initialisiert impact mit Response(t)
        var r=History(t);  // ↳ Initialisiert r mit History(t)
        var dry=DryToll(t);var wet=WetToll(t);var frost=FrostToll(t);  // ↳ Initialisiert dry mit DryToll(t)
        int chain=Math.Min(dry.Grade,Math.Min(wet.Grade,frost.Grade));  // ↳ Initialisiert chain mit den kleineren Wert aus (dry.Grade,Math.Min(wet.Grade,frost.Grade)…
        if(impact.Grade!=0){  // ↳ Führt den Zweig aus, wenn impact.Grade!=0
            if(chain<0&&impact.Grade==chain)  // ↳ Ruft Grade auf, falls chain<0&&impact.Grade==chain
                Grade(dry.Grade==chain?"Trockenstress":wet.Grade==chain?"Staunässe":"Frost",chain,  // ↳ Ruft Grade auf
                    dry.Grade==chain?"Rechtzeitig gießen.":wet.Grade==chain?"Nicht gießen, solange der Boden nass ist.":"Bei Frostwarnung abdecken.");  // ↳ Übergibt dry.Grade==chain?"Rechtzeitig gießen.":wet…
            else Grade(impact.Grade>0?"Bestäubung":"Schäden an der Pflanze",impact.Grade,  // ↳ Führt den Alternativzweig aus
                impact.Grade>0?"Blühende Wiesen in der Nähe halten die Bestäubung.":"Im Pflanzenverlauf nachsehen.");  // ↳ Übergibt impact.Grade>0?"Blühende Wiesen in der…
        }  // ↳ Ende von Bedingung impact.Grade!=0
        int shown=Math.Clamp(grade,0,2);  // ↳ Initialisiert shown mit den begrenzten Wert aus (grade,0,2)
        if(shown!=grade)causes.Add(new(shown<grade?"Höchste Güte":"Niedrigste Güte",shown-grade,0,shown<grade?"Besser als A geht es nicht.":"Schlechter als C geht es nicht."));  // ↳ Ergänzt new(shown<grade?"Höchste… in causes, falls shown!=grade

        var goods=Content.Goods[t.Crop];  // ↳ Initialisiert goods mit Content.Goods[t.Crop]
        var pattern=Planting.For(t);  // ↳ Initialisiert pattern mit Planting.For(t)
        int units=pattern.Yield;  // ↳ Initialisiert units mit pattern.Yield
        void Units(string label,int effect,string advice){if(effect==0)return;causes.Add(new(label,0,effect,advice));units+=effect;}  // ↳ Definiert die lokale Funktion Units
        if(r!=null){  // ↳ Führt den Zweig aus, wenn r!=null
            int chainLoss=Math.Max(dry.Missing,Math.Max(wet.Missing,frost.Missing)),damage=Nature.Damage>0?r.Missing:0;  // ↳ Legt chainLoss, damage vom Typ int an
            int loss=Math.Max(chainLoss,damage);  // ↳ Initialisiert loss mit den größeren Wert aus (chainLoss,damage)
            if(loss>0){  // ↳ Führt den Zweig aus, wenn loss>0
                if(chainLoss>=damage)  // ↳ Ruft Units auf, falls chainLoss>=damage
                    Units(dry.Missing==chainLoss?"Trockenstress":wet.Missing==chainLoss?"Staunässe":"Frost",-loss,  // ↳ Ruft Units auf
                        dry.Missing==chainLoss?"Rechtzeitig gießen.":wet.Missing==chainLoss?"Nicht gießen, solange der Boden nass ist.":"Bei Frostwarnung abdecken.");  // ↳ Übergibt dry.Missing==chainLoss?"Rechtzeitig gießen…
                else Units("Schäden an der Pflanze",-loss,"Im Pflanzenverlauf nachsehen.");  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Bedingung loss>0
            Units("Ertragslinie",BredYield(t,r),"Die Zuchtlinie trägt mehr.");  // ↳ Ruft Units auf
        }  // ↳ Ende von Bedingung r!=null
        // Wie Game.ProjectedYield: Reichen die Nährstoffe nicht bis zur Ernte, fehlt ein Stück.
        if(t.Density>0&&F.Options.Nutrients){  // ↳ Führt den Zweig aus, wenn t.Density>0&&F.Options.Nutrients
            var s=t.Soil;  // ↳ Initialisiert s mit t.Soil
            int left=Math.Max(0,goods.Days-t.Age);  // ↳ Initialisiert left mit den größeren Wert aus (0,goods.Days-t.Age)
            Units("Nährstoffe bis zur Ernte",s.Deficit||s.N<pattern.N*left||s.P<pattern.P*left||s.K<pattern.K*left?-1:0,"Vor der Ernte düngen.");  // ↳ Ruft Units auf
        }  // ↳ Ende von Bedingung t.Density>0&&F.Options.Nutrients
        if(t.RemainingCrop>0)Units("Teilernte",t.RemainingCrop-units,"Der restliche Bestand kann noch geerntet werden.");  // ↳ Ruft Units auf, falls t.RemainingCrop>0
        int harvest=Math.Max(1,units);  // ↳ Initialisiert harvest mit den größeren Wert aus (1,units)
        if(harvest!=units)causes.Add(new("Mindesternte",0,harvest-units,"Ein Stück bleibt immer."));  // ↳ Ergänzt new("Mindesternte",0… in causes, falls harvest!=units
        return new(t.Id,t.Crop,shown,pattern.Yield,harvest,causes);  // ↳ Liefert eine neue Instanz mit (t.Id,t.Crop,shown,pattern.Yield,harvest…
    }  // ↳ Ende von CausesOf

    // Alle bepflanzten Beete, die weniger als Güte A oder weniger als ihren Grundertrag bringen, die größten Verluste zuerst.
    public IReadOnlyList<BedCauses> CropCauses()=>F.Tiles.Where(t=>t.Crop!="").Select(t=>CausesOf(t.Id)!)  // ↳ CropCauses liefert eine Liste aus F.Tiles.Where(t=>t.Crop!="").Select(t…
        .OrderByDescending(c=>c.BaseUnits-c.Units).ThenBy(c=>c.Grade).ThenBy(c=>c.Bed).ToList();  // ↳ Ergänzt die Argumente von F.Tiles.Where(t=>t.Crop!="")…
}  // ↳ Ende von Valley
