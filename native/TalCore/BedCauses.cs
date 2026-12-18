using Bloom;
namespace Tal;

// Ursachen für Güte und Ertrag eines Beets (BP-091.07, erste Stufe). Jeder Einfluss stammt aus derselben Rechnung,
// mit der der Kern die Güte (Game.GradeWith mit dem Standorteinfluss aus Response) und die erwartete Ernte
// (Game.ProjectedYield) bestimmt. Die Einflüsse ergeben zusammen den gerechneten Wert. Greift eine Grenze (Güte C bis A,
// Mindesternte ein Stück), steht sie als eigener Eintrag. Ein Einfluss ohne Wirkung erscheint nicht.
public sealed record BedCause(string Label,int Grade,int Units,string Advice);
public sealed record BedCauses(int Bed,string Crop,int Grade,int BaseUnits,int Units,IReadOnlyList<BedCause> Causes)
{
    // Beide Summen müssen den Werten des Kerns entsprechen: Grundgüte B (1) und Grundertrag des Pflanzmusters.
    public int GradeSum=>1+Causes.Sum(c=>c.Grade);
    public int UnitSum=>BaseUnits+Causes.Sum(c=>c.Units);
    public bool Losing=>Causes.Any(c=>c.Grade<0||c.Units<0);
}

public sealed partial class Valley
{
    public BedCauses? CausesOf(int bed)
    {
        if(F.Find(bed) is not {} t||t.Crop=="")return null;
        var causes=new List<BedCause>();
        int grade=1;
        void Grade(string label,int effect,string advice){if(effect==0)return;causes.Add(new(label,effect,0,advice));grade+=effect;}
        Grade("Pflanzdichte",-Planting.For(t).GradePenalty,"Mit mehr Abstand säen.");
        Grade("Dünger",t.Feed?1:0,"Wirkt, solange das Beet gedüngt ist.");
        Grade("Fruchtwechsel",Game.Rotation(t,t.Crop)?1:0,"Nach einer anderen Pflanzenfamilie säen.");
        Grade("Pflegerückstand",-Math.Min(t.Care,2),"Jäten und pflegen.");
        Grade("Nährstoffmangel",F.Options.Nutrients&&t.Soil.Deficit?-1:0,"Kompost oder Dünger geben.");
        Grade("Standort",t.Exposure>=2?-1:0,"Schatten, Salz und Enge meiden.");

        // Standorteinfluss aus dem Pflanzenmodell (Response). Trockenstress, Fäulnis und Frost treffen dieselbe Ernte nur
        // einmal: Es gilt der stärkere Verlust. Ohne Kettenschaden zählt das Schadensmodell, auch eine gute Bestäubung.
        var impact=Response(t);
        var r=History(t);
        var dry=DryToll(t);var wet=WetToll(t);var frost=FrostToll(t);
        int chain=Math.Min(dry.Grade,Math.Min(wet.Grade,frost.Grade));
        if(impact.Grade!=0){
            if(chain<0&&impact.Grade==chain)
                Grade(dry.Grade==chain?"Trockenstress":wet.Grade==chain?"Staunässe":"Frost",chain,
                    dry.Grade==chain?"Rechtzeitig gießen.":wet.Grade==chain?"Nicht gießen, solange der Boden nass ist.":"Bei Frostwarnung abdecken.");
            else Grade(impact.Grade>0?"Bestäubung":"Schäden an der Pflanze",impact.Grade,
                impact.Grade>0?"Blühende Wiesen in der Nähe halten die Bestäubung.":"Im Pflanzenverlauf nachsehen.");
        }
        int shown=Math.Clamp(grade,0,2);
        if(shown!=grade)causes.Add(new(shown<grade?"Höchste Güte":"Niedrigste Güte",shown-grade,0,shown<grade?"Besser als A geht es nicht.":"Schlechter als C geht es nicht."));

        var goods=Content.Goods[t.Crop];
        var pattern=Planting.For(t);
        int units=pattern.Yield;
        void Units(string label,int effect,string advice){if(effect==0)return;causes.Add(new(label,0,effect,advice));units+=effect;}
        if(r!=null){
            int chainLoss=Math.Max(dry.Missing,Math.Max(wet.Missing,frost.Missing)),damage=Nature.Damage>0?r.Missing:0;
            int loss=Math.Max(chainLoss,damage);
            if(loss>0){
                if(chainLoss>=damage)
                    Units(dry.Missing==chainLoss?"Trockenstress":wet.Missing==chainLoss?"Staunässe":"Frost",-loss,
                        dry.Missing==chainLoss?"Rechtzeitig gießen.":wet.Missing==chainLoss?"Nicht gießen, solange der Boden nass ist.":"Bei Frostwarnung abdecken.");
                else Units("Schäden an der Pflanze",-loss,"Im Pflanzenverlauf nachsehen.");
            }
            Units("Ertragslinie",BredYield(t,r),"Die Zuchtlinie trägt mehr.");
        }
        // Wie Game.ProjectedYield: Reichen die Nährstoffe nicht bis zur Ernte, fehlt ein Stück.
        if(t.Density>0&&F.Options.Nutrients){
            var s=t.Soil;
            int left=Math.Max(0,goods.Days-t.Age);
            Units("Nährstoffe bis zur Ernte",s.Deficit||s.N<pattern.N*left||s.P<pattern.P*left||s.K<pattern.K*left?-1:0,"Vor der Ernte düngen.");
        }
        if(t.RemainingCrop>0)Units("Teilernte",t.RemainingCrop-units,"Der restliche Bestand kann noch geerntet werden.");
        int harvest=Math.Max(1,units);
        if(harvest!=units)causes.Add(new("Mindesternte",0,harvest-units,"Ein Stück bleibt immer."));
        return new(t.Id,t.Crop,shown,pattern.Yield,harvest,causes);
    }

    // Alle bepflanzten Beete, die weniger als Güte A oder weniger als ihren Grundertrag bringen, die größten Verluste zuerst.
    public IReadOnlyList<BedCauses> CropCauses()=>F.Tiles.Where(t=>t.Crop!="").Select(t=>CausesOf(t.Id)!)
        .OrderByDescending(c=>c.BaseUnits-c.Units).ThenBy(c=>c.Grade).ThenBy(c=>c.Bed).ToList();
}
