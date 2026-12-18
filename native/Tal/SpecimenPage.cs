using static Tal.PlantGuidance;
using Bloom;
namespace Tal;

public partial class Hud
{
    int selectedShoot;
    void SpecimenPage(Site place,Tile t)
    {
        var r=V.History(t);
        var layout=Planting.For(t);
        int n=layout.Plants;
        selectedShoot=Math.Clamp(selectedShoot,0,n-1);
        var s=V.Specimen(t,selectedShoot);
        var p=V.RootLocation(t,selectedShoot);
        var m=V.Climate.At(p,t.Id,place.Kind=="glass");
        int gone=0;
        T(Valley.Content.Goods[t.Crop].Name+"   /   Einzelpflanzen",671,192,770,24,Ink,false,true);
        T("Nummer und Wuchs in % des Normalwerts   ·   ! belastet    × abgestorben",671,228,783,17,Fade);
        int across=n>42?7:layout.Across;
        int width=Math.Min(168,788/across);
        int start=selectedShoot/42*42;
        if(n>42){
            Button(1270,173,48,35,"‹",()=>selectedShoot=Math.Max(0,start-42),blocked:start==0?"Erste Seite":null,control:"Pflanzen zurück");
            T($"{start+1}–{Math.Min(n,start+42)}",1320,191,82,15,Green,true);
            Button(1406,173,48,35,"›",()=>selectedShoot=Math.Min(n-1,start+42),blocked:start+42>=n?"Letzte Seite":null,control:"Pflanzen weiter");
        }
        for(int i=0;i<n;i++){
            var data=V.Specimen(t,i);
            if(data.Dead)gone++;
            if(i<start||i>=start+42)continue;
            int slot=i;
            string label=(data.Dead?"×":data.Stress>=48?"!":"")+(i+1)+(data.Dead?"  tot":" · "+data.Height+"%");
            ChoiceButton(669+(i-start)%across*width,251+(i-start)/across*43,width-5,38,label,
                ()=>selectedShoot=slot,i==selectedShoot,size:15,control:"Pflanzplatz "+(i+1),
                advice:$"Stress {data.Stress} / 100 · Gewebeschaden {data.Necrosis} / 100. Anklicken für Standort und Hilfe.");
        }
        Card(667,522,795,103,Pine,13);
        string status=s.Dead?$"Zersetzung {s.Decay} %":$"Wuchs {s.Height} %";
        T($"Nr. {selectedShoot+1}    ·    {status}    /    Stress {s.Stress}    /    Gewebeschaden {s.Necrosis} von 100",682,550,761,18,Milk,false,true);
        T($"Wurzel {p.X} / {p.Z}    ·    {m.SunHours:0.0} h Licht    ·    {m.Breeze:0.0} m/s Wind    ·    {m.GroundTemperature:0.0} °C Boden",682,579,762,17,Mint);
        T($"{n-gone} von {n} leben    ·    Ernteprognose {V.Game.HarvestUnits(t)} Stück    ·    Narben bleiben nach der Erholung.",682,606,762,16,Sub);
        var reading=V.InspectPlant(t);
        string help=r?.Shoots==null?"Ab dem ersten Tageswechsel siehst du individuelle Messwerte. Jeder Platz beginnt mit 100 %.":
            s.Dead?"Abgestorben. Das Gewebe wird zu Humus. Schäden im Beet durch "+DamageNames(r.Scars)+". Die übrigen Pflanzen weiter versorgen.":
            Diagnosis(reading.Causes,r);
        Hint(help,673,651,772,Ink,17,21);
        CareButton("nurse",place.At);
    }
}
