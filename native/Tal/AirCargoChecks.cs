using Godot;
using Bloom;

namespace Tal;

// Pollen, leaves and dust in the picture travel in the stream that carries
// leaves and seeds through the night in the core and that the wind map shows.
public partial class Main
{
    static int FieldIndex(Cell c)=>(c.Z+36)*72+c.X+36;
    static Cell FieldOf(int seat)=>new((seat>>2)%72-36,(seat>>2)/72-36);

    IEnumerable<int> AirCargoChecks()
    {
        // The yard of the core readings on its fourth day: two sheds with a
        // gap, a fence, a gravel path and leaves on the meadow. Cloud with
        // gusts of 7.6 m/s at two in the afternoon, dry ground.
        var yard=Valley.Create(263);
        yard.F.Money=5000;
        Must(yard.Build("shed",new(-6,2)).Ok&&yard.Build("shed",new(1,2)).Ok
            &&yard.BuildLine("fence",Enumerable.Range(6,5).Select(x=>new Cell(x,0))).Ok
            &&yard.BuildLine("path",Enumerable.Range(4,4).Select(x=>new Cell(x,8))).Ok,"Hof der Luftfracht");
        for(int day=1;day<4;day++){yard.F.Weather="sun";Must(yard.Finish().Ok,"Tageswechsel");}
        yard.F.Weather="cloud";yard.F.Minutes=14*60;
        var land=yard.Diary.Nature!.Land!;
        foreach(var c in new Cell[]{new(9,-8),new(3,-2),new(-1,-2),new(-10,4)})land.Litter[FieldIndex(c)]=60;
        LoadWorld(yard);yield return 0;yield return 0;
        var save=ValleyStore.Encode(V);
        var field=World.AirCargo;
        var flow=field.CargoFlow;
        var regional=V.Airflow;
        Must(WindField.Heading(flow)==WindField.Heading(regional)&&flow.Speed==1
            &&MathF.Abs(flow.Gust-regional.Gust/regional.Speed)<1e-4f,"Strömung zum Talwind");
        // Every texel is the reading of the core at the centre of its field.
        var grid=V.Climate;
        var bytes=field.CurrentBytes;
        int walls=0;
        for(int i=0;i<72*72;i++){
            var c=new Cell(i%72-36,i/72-36);
            var (x,z)=WindField.StreamOf(bytes,flow,c.X+.5f,c.Z+.5f);
            if(grid.Walled(c)){
                walls++;
                Must(bytes[4*i+2]==0&&x==0&&z==0,"Keine Strömung in der Wand "+c);
                continue;
            }
            var core=grid.Stream(c.X+.5f,c.Z+.5f,flow);
            Must(MathF.Abs(x-core.X)<.012f&&MathF.Abs(z-core.Z)<.012f&&MathF.Abs(bytes[4*i+2]*4/255f-core.Gust)<.01f,"Strömung im Feld "+c);
        }
        // The way of the cargo shader on the same bytes against the way of the
        // core: in the open, through the gap, in the pocket, along the wall.
        float worst=0;
        foreach(var (x,z) in new[]{(9.5f,-7.5f),(-.5f,-3.5f),(-3.5f,5.5f),(3.5f,-1.5f),(.5f,.5f),(-9.5f,4.5f),(9.5f,-1.5f)}){
            var core=grid.Drift(x,z,flow,12);
            var (px,pz)=WindField.Carried(bytes,flow,x,z,12);
            worst=MathF.Max(worst,MathF.Sqrt((px-core.X)*(px-core.X)+(pz-core.Z)*(pz-core.Z)));
            Must(!grid.Blocked(px,pz),"Weg im Bild endet in einer Wand");
        }
        Must(worst<.4f,$"Weg im Bild und im Kern {worst:0.00} m");
        // Dust, ground height, litter and blossom as the core reads them.
        var sources=field.SourceBytes;
        var dust=V.DustSources();
        int dusty=dust.Count(b=>b!=0);
        Must(dusty>=4&&Enumerable.Range(0,72*72).All(i=>sources[4*i]==dust[i])&&V.DrynessAt(new(5,8))>.8f&&sources[4*FieldIndex(new(5,8))]==(byte)MathF.Round(.45f*V.DrynessAt(new(5,8))*255),"Staubquellen im Bild");
        Must(sources[4*FieldIndex(new(9,-8))+2]==60&&sources[4*FieldIndex(new(-5,3))+2]==0&&field.LooseLeaves>=4,"Laub im Bild");
        Must(sources[4*FieldIndex(new(0,-9))+3]>200&&sources[4*FieldIndex(new(-5,3))+3]==0
            &&Math.Abs(sources[4*FieldIndex(new(0,-9))+1]-128)<=1,"Blüten und Bodenhöhe");
        // On a gusty spring day pollen, leaves and dust are in the air, all
        // over the valley; in rain and in a calm nothing lifts off the ground.
        var life=World.AirLife;
        Must(life.Shows(0)&&life.Shows(4)&&life.Shows(5)&&!life.Shows(1),"Blütenstaub, Laub und Staub in Böen");
        Must(new[]{0,1,4,5}.All(k=>life.Node(k).CustomAabb==LivingAir.Reach)&&LivingAir.Reach.HasPoint(new(35,1,-35)),"Sichtbar im ganzen Tal");
        // Blown leaves and dust start on the fields where they lie, up to
        // three to a field, and keep their seat while it stays in view.
        life.Ground(field.Pickup,field.Picks,new(1000,1000));
        life.Ground(field.Pickup,field.Picks,new(0,0));life.Show(V.F.Season,V.F.Weather,1);
        var leafSeats=life.Seats(4).ToArray();
        var dustSeats=life.Seats(5).ToArray();
        var leafFields=leafSeats.Where(s=>s>=0).Select(FieldOf).ToList();
        Must(leafFields.Count==12&&leafFields.Distinct().Count()==4&&leafFields.All(c=>sources[4*FieldIndex(c)+2]>=8),"Laubtreiben startet am Laub");
        Must(dustSeats.Count(s=>s>=0)==8&&dustSeats.Where(s=>s>=0).Select(FieldOf).All(c=>sources[4*FieldIndex(c)]>=3),"Staub startet am Kiesweg");
        life.Ground(field.Pickup,field.Picks,new(3,0));life.Show(V.F.Season,V.F.Weather,1);
        Must(life.Seats(4).SequenceEqual(leafSeats),"Laub behält seinen Platz");
        life.Ground(field.Pickup,field.Picks,new(6,0));life.Show(V.F.Season,V.F.Weather,1);
        var shifted=life.Seats(4).ToArray();
        Must(shifted.Length==leafSeats.Length&&shifted.Count(s=>s>=0)==9&&Enumerable.Range(0,shifted.Length)
            .All(n=>leafSeats[n]<0||FieldOf(leafSeats[n])==new Cell(-10,4)?shifted[n]<0:shifted[n]==leafSeats[n]),"Laub außer Sicht gibt seinen Platz frei");
        V.F.Weather="rain";World.Display(V,.1f,false);
        Must(World.AirDetails==0&&!life.Shows(4)&&!life.Shows(5),"Nasses Laub und Staub bleiben liegen");
        V.F.Weather="cloud";World.Display(V,.1f,false);
        life.Conditions(1,2,true);life.Show(0,"sun",1);
        Must(life.Shows(0)&&!life.Shows(4)&&!life.Shows(5),"Ruhige Luft hebt nichts auf");
        World.Display(V,.1f,false);
        // The gust front, the cloud shadows and the drifting air move on at
        // the pace of each moment: a new wind does not throw them about.
        var before=field.Travel;
        var wind=V.Airflow;
        World.Display(V,.5f,false);
        var after=field.Travel;
        Must(MathF.Abs(after.W-before.W-WindField.Pace(wind.Speed)*.5f)<.003f&&MathF.Abs(after.Z-before.Z-wind.Speed*.5f)<.003f
            &&MathF.Abs(after.X-before.X-wind.X*wind.Speed*.5f)<.003f&&MathF.Abs(after.Y-before.Y-wind.Z*wind.Speed*.5f)<.003f,"Weg der Böenfront");
        World.Display(V,.5f,true);
        Must(field.Travel==after,"Pause hält die Luft an");
        // Later the same afternoon the valley wind has clearly changed.
        int shift=Enumerable.Range(1,14).Select(k=>30*k).FirstOrDefault(m=>MathF.Abs(Wind.At(V.S.Seed,V.F.Day,V.F.Weather,(float)(V.F.Minutes+m)/60).Speed-wind.Speed)>.3f);
        Must(shift>0,"Neuer Wind am Nachmittag");
        V.F.Minutes+=shift;
        var later=V.Airflow;
        World.Display(V,.5f,false);
        var next=field.Travel;
        Must(MathF.Abs(next.W-after.W-WindField.Pace(later.Speed)*.5f)<.003f,"Front bleibt beim Windwechsel an ihrem Ort");
        Must(WindField.Code.Contains("phase=u-bp_drift.w+delay*pace")&&!WindField.Code.Contains("t*pace"),"Böenfront ohne Zeitfaktor");
        V.F.Minutes-=shift;World.Display(V,.1f,false);
        // The wind map shows the way and the cargo of a field.
        regional=V.Airflow;
        Cell open=new(9,-8),gravel=new(5,8),shed=new(-5,3);
        var pocket=Enumerable.Range(0,576).Select(i=>new Cell(i%24-12,i/24-12))
            .FirstOrDefault(c=>V.At(c)==null&&grid.WindAt(c,regional).Character==AirCharacter.Eddy);
        Must(grid.WindAt(pocket,regional).Character==AirCharacter.Eddy,"Wirbel hinter dem Schuppen");
        Ui.OpenNature(open);yield return 0;
        Hit("Klima Wind");yield return 0;
        var cargo=Ui.SelectedCargo.GetValueOrDefault();
        var way=new List<(float X,float Z)>();
        grid.Drift(open.X+.5f,open.Z+.5f,regional,10,way);
        Must(Ui.SelectedCargo!=null&&cargo==V.CargoAt(open,regional)&&Ui.CargoTrail.SequenceEqual(way)&&way.Count>20
            &&cargo.LeavesMove&&!cargo.Trapped&&Hud.CargoNote(cargo,open).StartsWith("In 10 s trägt die Luft Leichtes"),"Weg und Laub im Standortfenster");
        Ui.OpenNature(pocket);yield return 0;
        Must(Ui.SelectedCargo is {Trapped:true}&&Hud.CargoNote(Ui.SelectedCargo.Value,pocket).StartsWith("Leichtes kreist"),"Tasche hinter der Wand");
        Ui.OpenNature(gravel);yield return 0;
        Must(Ui.SelectedCargo is {Dust:>.4f} gravelCargo&&Hud.CargoNote(gravelCargo,gravel).Contains("Staub"),"Staub am Kiesweg");
        Ui.OpenNature(shed);yield return 0;
        Must(Ui.SelectedCargo==null&&Ui.CargoTrail.Count==0,"Drinnen steht die Luft");
        Hit("Klima Sonne");yield return 0;
        Open("");yield return 0;
        Must(ValleyStore.Encode(V).SequenceEqual(save),"Luftfracht verändert den Hof");
        GD.Print($"OK LUFTFRACHT · Bild und Kern auf einer Strömung ({walls} Wandfelder) · Weg im Bild nach 12 m höchstens {MathF.Round(worst*100)} cm vom Kern · {dusty} Staubquellen, Laub auf {field.LooseLeaves} Feldern · Blütenstaub, Laubtreiben und Staub in Böen, nichts bei Regen und Windstille · Laubtreiben und Staub starten an ihren Feldern ({leafFields.Count} und {dustSeats.Count(s=>s>=0)} Plätze) und behalten sie · Böenfront und Wolkenschatten im Takt bei Windwechsel und Pause · Standortfenster mit Weg, Wirbel, Laub und Staub");
    }
}
