using Bloom;  // ↳ Nutzt Euro und das Speicherformat des Kerns.
using System.Text.Json;  // ↳ Liest und schreibt Grundrisse wie im Spielstand.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-021.33 · Dachformen, Dachneigung und Giebel des Eigenheims. Ohne Hof: Katalog mit acht Formen und Flachdachdeckungen,
// Höhen und Giebelflächen jeder Form an einem Haus von 8 × 6 m, Firstrichtung und hohe Seite, Winkelhaus mit durchgehender
// Kehle an der Innenecke, keine Mulde auf einem Steildach, Kosten für Deckung und neue Giebel ohne doppelten Belag,
// Speicherform, alte Spielstände als Walmdach und ungültige Angaben, Weg eines Tropfens an Traufe, Ortgang, Giebel und Attika.
// Auf dem Hof aus Seed 263: Wechsel zum Satteldach mit genau dem Voranschlag, Laden und Regenschatten im Haus.
public static class RoofTests  // ↳ Bündelt die Proben der Dachformen.
{  // ↳ Beginn von RoofTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Dachformen · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static bool Near(float a,float b,float e=2e-3f)=>MathF.Abs(a-b)<=e;  // ↳ Meterangaben mit kleiner Toleranz.
    static readonly Cell O=new(0,0);  // ↳ Ursprung der Grundrisse ohne Hof.
    // Rechteckhaus mit w × d Metern und Haustür in der Südwand, nordwestliche Ecke bei a.
    internal static HousePlan Box(Cell a,int w,int d)=>HousePlan.Empty.WithRoom(a,a.Offset(w-1,d-1)).WithOpening(new(a.X+1,a.Z+d,true),HouseOpening.Door);  // ↳ Ein Raum mit Haustür.
    // Winkelhaus: Wohnteil 4 × 3 m, Flügel 3 × 2 m im Osten, ohne Trennwand, Innenecke bei (4,2).
    static HousePlan Ell()=>HousePlan.Empty.WithRoom(O,new(3,2)).WithRoom(new(4,0),new(6,1)).WithoutLine((4,0),(4,2)).WithOpening(new(1,3,true),HouseOpening.Door);  // ↳ Wie der Winkelraum der Hausbauprobe.
    static string Sq(decimal m)=>$"{m:0.##} m²";  // ↳ Fläche ohne überflüssige Nullen.
    static decimal Side(HouseRoof roof,bool alongX,int line)=>roof.Gables.Where(g=>g.Key.Wall.AlongX==alongX&&(alongX?g.Key.Wall.Z:g.Key.Wall.X)==line).Sum(g=>roof.GableAt(g.Key));  // ↳ Giebelfläche über einer Wandlinie.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        string catalog=Catalog();  // ↳ Formen, Stufen und Deckungen.
        string forms=Forms();  // ↳ Höhen und Giebel je Form.
        string costs=Costs();  // ↳ Voranschlag ohne Hof.
        string store=Store();  // ↳ Speicherform und Gegenproben.
        string rain=Rain();  // ↳ Weg eines Tropfens.
        string farm=Farm();  // ↳ Bau, Laden und Regenschatten auf dem Hof.
        Console.WriteLine($"OK DACHFORMEN · {catalog} · {forms} · {costs} · {store} · {rain} · {farm}");  // ↳ Meldet die geprüften Fälle.
    }  // ↳ Ende von Run

    static string Catalog()  // ↳ Katalog der Dachformen und Deckungen.
    {  // ↳ Beginn von Catalog
        var forms=RoofCatalog.Forms;  // ↳ Alle Formen.
        Check(forms.Length==8&&forms.Select(f=>f.Id).Distinct().Count()==8&&forms.Select(f=>f.Name).Distinct().Count()==8&&forms[0].Id==RoofCatalog.Default,"Acht Formen mit eindeutigen Kennungen");  // ↳ Walmdach zuerst als Vorgabe.
        foreach(var f in forms.Where(f=>!f.Flat))  // ↳ Jedes Steildach.
            Check(f.Steps.Length==3&&f.Pitch.Length==3&&f.Factor.Length==3&&f.Pitch[0]<f.Pitch[1]&&f.Pitch[1]<f.Pitch[2]&&f.Factor[0]<f.Factor[1]&&f.Factor[1]<f.Factor[2]&&f.Advice!="",$"Drei Stufen · {f.Name}");  // ↳ Steiler kostet mehr.
        var flat=RoofCatalog.Of("flach");  // ↳ Flachdach.
        Check(flat.Flat&&flat.Factor is [1m]&&!flat.Gables&&RoofCatalog.Of(null).Id=="walm"&&RoofCatalog.Of("walm").Rate(RoofCatalog.Middle)==1m,"Flachdach ohne Stufen, Walmdach mittel zum bisherigen Preis");  // ↳ Alte Häuser kosten gleich viel.
        Check(RoofCatalog.Turns(RoofCatalog.Of("walm")).Length==0&&RoofCatalog.Turns(RoofCatalog.Of("sattel")).SequenceEqual(RoofCatalog.Ridges)&&RoofCatalog.Turns(RoofCatalog.Of("pult")).SequenceEqual(RoofCatalog.Highs)&&  // ↳ Richtungswahl je Form.
            forms.All(f=>RoofCatalog.TurnNames(f).Length==RoofCatalog.Turns(f).Length),"Richtungen je Form");  // ↳ Ein Name je Richtung.
        var flats=HouseCatalog.FlatRoofs;  // ↳ Deckungen für das Flachdach.
        Check(flats.Length==6&&flats.Select(m=>m.Id).Distinct().Count()==6&&!flats.Any(m=>HouseCatalog.Find(HouseCatalog.Roofs,m.Id)!=null)&&HouseCatalog.Find(flats,HouseCatalog.FlatRoof)!=null&&  // ↳ Getrennte Listen mit Vorgabe.
            HouseCatalog.Roofing("gruen.sedum")!.Price==9m&&HouseCatalog.Roofing(HouseCatalog.Roof)!.Price==6m,$"Flachdachdeckungen · {flats.Length}");  // ↳ Beide Listen in einer Suche.
        return $"Katalog mit {forms.Length} Dachformen in je drei Neigungen, Flachdach mit {flats.Length} Deckungen in {HouseCatalog.FlatRoofRanges.Length} Arten";  // ↳ Zahlen aus dem Katalog.
    }  // ↳ Ende von Catalog

    // Höhen über der Traufe und Giebelflächen an einem Haus von 8 × 6 m. Mittlere Stufe: Steigung 0,62 wie bisher.
    static string Forms()  // ↳ Jede Form einmal.
    {  // ↳ Beginn von Forms
        var box=Box(O,8,6);var hip=box.RoofModel;  // ↳ Walmdach als Vorgabe.
        Check(box.RoofKind.Id=="walm"&&box.RoofStep==1&&box.RoofRidge==""&&Near(hip.Top,1.86f)&&hip.GableArea==0&&hip.Gables.Count==0&&  // ↳ Firsthöhe 0,62 × 3 m.
            Near(hip.Rise(0,3),0)&&Near(hip.Rise(-.5f,3),-.31f)&&hip.Covers(-.5f,3)&&!hip.Covers(-.6f,3)&&Near(hip.Height(4,3),4.61f),$"Walmdach · First {hip.Top}");  // ↳ Traufe, Überstand und First.
        var gable=box.WithRoofForm("sattel");var g=gable.RoofModel;  // ↳ Satteldach, First automatisch.
        Check(gable.Form=="sattel"&&gable.Ridge==null&&g.GableArea==11.16m&&Side(g,false,0)==5.58m&&Side(g,false,8)==5.58m&&g.Gables.Keys.All(k=>!k.Wall.AlongX)&&  // ↳ Giebel an den Schmalseiten.
            g.GableAt(new(new(0,2,false),false))+g.GableAt(new(new(0,2,false),true))==1.55m&&Near(g.Top,1.86f)&&Near(g.Rise(-.5f,3),1.86f)&&Near(g.Rise(4,0),0)&&Near(g.Rise(4,-.5f),-.31f),  // ↳ Mittleres Giebelstück, Ortgang auf Firsthöhe.
            $"Satteldach · {g.GableArea} m² Giebel");  // ↳ Zwei Dreiecke von 6 m Breite und 1,86 m Höhe.
        var turned=gable.WithRidge("ns");var n=turned.RoofModel;  // ↳ First in Nord-Süd-Richtung.
        Check(n.GableArea==19.84m&&Side(n,true,0)==9.92m&&Side(n,true,6)==9.92m&&Near(n.Top,2.48f)&&gable.WithRidge("ow").RoofModel.GableArea==g.GableArea&&gable.WithRidge("auto").Same(gable),$"Firstrichtung · {n.GableArea} m²");  // ↳ Giebel an den Längsseiten.
        var steep=gable.WithPitch(2).RoofModel;var low=gable.WithPitch(0).RoofModel;  // ↳ 45° und 25°.
        Check(steep.GableArea==18m&&Near(steep.Top,3f)&&Near(low.Top,1.398f)&&low.GableArea<g.GableArea&&gable.WithPitch(1).Same(gable),$"Neigung · 45° {steep.GableArea} m², 25° {low.GableArea} m²");  // ↳ Giebel wachsen mit der Neigung.
        var crip=gable.WithRoofForm("krueppelwalm").RoofModel;  // ↳ Krüppelwalm.
        Check(crip.GableArea==8.36m&&Near(crip.Top,1.86f)&&Near(crip.Rise(0,3),.93f)&&crip.Rise(1,3)>crip.Rise(0,3),$"Krüppelwalm · {crip.GableArea} m²");  // ↳ Giebel bis 0,93 m, darüber ein kleiner Walm.
        var mansard=box.WithRoofForm("mansard").RoofModel;var mhip=box.WithRoofForm("mansardwalm").RoofModel;  // ↳ Mansarde mit und ohne Giebel.
        Check(mansard.GableArea==24.92m&&Near(mansard.Top,2.928f)&&Near(mansard.Rise(4,1),2.2f)&&mhip.GableArea==0&&Near(mhip.Top,2.928f)&&Near(mhip.Rise(4,.5f),1.1f),$"Mansarde · {mansard.GableArea} m²");  // ↳ Steiler Unterteil auf einem Meter.
        var vault=box.WithRoofForm("bogen").RoofModel;  // ↳ Bogendach.
        Check(Near(vault.Top,1.3125f)&&Side(vault,false,0)==Side(vault,false,8)&&vault.GableArea is >9m and <9.5m&&vault.Rise(4,1)-vault.Rise(4,0)>vault.Rise(4,3)-vault.Rise(4,2),$"Bogendach · {vault.GableArea} m²");  // ↳ Gewölbe, außen steiler als oben.
        var shed=box.WithRoofForm("pult");var s=shed.RoofModel;  // ↳ Pultdach, hohe Seite Süd.
        Check(shed.RoofRidge=="s"&&s.GableArea==14.82m&&Side(s,true,6)==8.48m&&Side(s,true,0)==0&&Side(s,false,0)==3.17m&&Near(s.Rise(4,0),0)&&Near(s.Rise(4,6),1.056f)&&Near(s.Top,1.144f),$"Pultdach · {s.GableArea} m²");  // ↳ Drei Wände bis unter die Fläche.
        var west=shed.WithRidge("w").RoofModel;  // ↳ Hohe Seite West.
        Check(west.GableArea==19.72m&&Side(west,false,0)==8.46m&&Side(west,false,8)==0&&Near(west.Rise(0,3),1.408f)&&shed.WithRidge("n").RoofModel.GableArea==s.GableArea,$"Hohe Seite · {west.GableArea} m²");  // ↳ Richtung ändert die Giebel.
        var flat=box.WithRoofForm("flach");var f=flat.RoofModel;  // ↳ Flachdach.
        Check(flat.RoofMaterial==HouseCatalog.FlatRoof&&f.GableArea==0&&f.Overhang==0&&Near(f.Top,RoofCatalog.Parapet)&&!f.Covers(-.1f,3)&&f.Covers(0,3)&&Near(f.Rise(4,3),0),"Flachdach ohne Überstand hinter der Attika");  // ↳ Kies als Vorgabe.

        // Winkelhaus mit Satteldach: Giebel an beiden Stirnseiten, eine durchgehende Kehle von der Innenecke ins Dach.
        var ell=Ell().WithRoofForm("sattel");var e=ell.RoofModel;  // ↳ Winkelhaus.
        Check(ell.Problem==""&&e.Gables.Keys.Select(k=>k.Wall.X).Distinct().Order().SequenceEqual([0,7])&&e.Gables.Keys.All(k=>!k.Wall.AlongX)&&Side(e,false,0)>Side(e,false,7)&&Side(e,false,7)==.62m,$"Winkelhaus · Giebel {e.GableArea} m², West {Side(e,false,0)}, Flügel {Side(e,false,7)}");  // ↳ Westgiebel 3 m, Flügelgiebel 2 m.
        foreach(float d in new[]{.25f,.5f,.75f})  // ↳ Punkte auf der Kehle.
            Check(e.Rise(4-d,2-d)<e.Rise(4-d+.25f,2-d-.25f)-.1f&&e.Rise(4-d,2-d)<e.Rise(4-d-.25f,2-d+.25f)-.1f,$"Kehle an der Innenecke · {d}");  // ↳ Beiderseits steigt die Fläche.
        int smooth=0,drains=0;  // ↳ Geprüfte Nachbarpaare und Punkte mit Gefälle.
        foreach(var plan in new[]{ell,box}.SelectMany(p=>RoofCatalog.Forms.Where(f=>!f.Flat).Select(f=>p.WithRoofForm(f.Id))))  // ↳ Jedes Steildach an beiden Grundrissen.
        {  // ↳ Beginn der Formen
            var r=plan.RoofModel;float slope=r.Form.Id switch{"mansard" or "mansardwalm"=>2.2f,"krueppelwalm"=>1.6f*r.Pitch,"bogen"=>2.25f*r.Pitch,_=>r.Pitch};  // ↳ Steilster Abschnitt der Form, beim Bogen im Überstand.
            for(float x=-.5f;x<=plan.Width+.5f;x+=.25f)for(float z=-.5f;z<=plan.Depth+.5f;z+=.25f){  // ↳ Viertelmeterpunkte über dem Haus.
                if(!r.Covers(x,z))continue;  // ↳ Nur gedeckte Punkte.
                bool edge=false,lower=false;  // ↳ Rand des Dachs und tieferer Nachbar.
                for(int di=-1;di<=1;di++)for(int dj=-1;dj<=1;dj++){  // ↳ Acht Nachbarn.
                    if(di==0&&dj==0)continue;float nx=x+di*.25f,nz=z+dj*.25f;  // ↳ Lage des Nachbarn.
                    if(!r.Covers(nx,nz)){edge=true;continue;}  // ↳ Außerhalb des Dachs.
                    float diff=r.Rise(nx,nz)-r.Rise(x,z);smooth++;  // ↳ Höhenunterschied.
                    Check(MathF.Abs(diff)<=slope*.25f+1e-3f,$"Sprung in der Dachfläche · {r.Form.Name} bei {x}/{z}");  // ↳ Die Fläche ist geschlossen, ohne Stufen.
                    lower|=diff<-1e-4f;  // ↳ Wasser kann dorthin abfließen.
                }  // ↳ Ende der Nachbarn.
                if(edge)continue;  // ↳ Am Rand läuft das Wasser über die Traufe ab.
                Check(lower,$"Mulde im Dach · {r.Form.Name} bei {x}/{z}");drains++;  // ↳ Kein Punkt, an dem Regen stehen bleibt.
            }  // ↳ Ende der Punkte.
        }  // ↳ Ende der Formen.
        return $"Walmdach First 1,86 m, Satteldach {Sq(g.GableArea)} Giebel, Firstrichtung {Sq(n.GableArea)}, 45° {Sq(steep.GableArea)}, Krüppelwalm {Sq(crip.GableArea)}, Mansarde {Sq(mansard.GableArea)}, " +  // ↳ Giebelflächen.
            $"Bogendach {Sq(vault.GableArea)}, Pultdach {Sq(s.GableArea)}, Flachdach ohne Überstand · Winkelhaus mit Kehle an der Innenecke, {smooth} Nachbarpaare ohne Sprung, {drains} Punkte mit Gefälle ohne Mulde";  // ↳ Winkelhaus und Flächen.
    }  // ↳ Ende von Forms

    // Kosten: Neue Form, Neigung oder Deckung decken das ganze Dach neu zum Faktor der Form. Neue Giebelfläche kostet Mauerwerk
    // mit Grundputz und den Fassadenbelag ihrer Seite, kleinere Giebel bringen nichts zurück. Der Belag eines Giebels zählt nur einmal.
    static string Costs()  // ↳ Voranschläge ohne Hof.
    {  // ↳ Beginn von Costs
        var box=Box(O,8,6);var fresh=box.Bill(null);  // ↳ Neubau mit Walmdach.
        Check(fresh.RoofArea==48&&fresh.RoofCost==288m&&fresh.GableArea==0&&fresh.GableCost==0&&fresh.Total==892m,$"Neubau mit Walmdach · {fresh}");  // ↳ 28 m Wand, Tür, 48 m² Dielen und Ziegel wie bisher.
        var gable=box.WithRoofForm("sattel");var gb=gable.Bill(box);  // ↳ Satteldach auf dem gebauten Haus.
        Check(gb.RoofArea==48&&gb.RoofCost==273.6m&&gb.GableArea==11.16m&&gb.GableCost==51.34m&&gb.Total==324.94m&&gb.Walls+gb.Doors+gb.FloorArea==0&&gb.CoverArea==0&&gb.Shell,$"Satteldach · {gb}");  // ↳ 5,70 € je m² und 4,60 € je m² Giebel.
        var back=gable.WithRoofForm("walm");var bb=back.Bill(gable);  // ↳ Zurück zum Walmdach.
        Check(back.Same(box)&&bb.RoofCost==288m&&bb.GableArea==0&&bb.Total==288m,$"Zurück zum Walmdach · {bb}");  // ↳ Neue Deckung, kein Erlös für Giebel.
        var steep=gable.WithPitch(2);var sb=steep.Bill(gable);  // ↳ 45° auf dem Satteldach.
        Check(sb.RoofCost==331.2m&&sb.GableArea==6.84m&&sb.GableCost==31.46m&&sb.Total==362.66m,$"Steiler · {sb}");  // ↳ Nur der Zuwachs der Giebel.
        var flatter=steep.WithPitch(0);var fb=flatter.Bill(steep);  // ↳ Von 45° auf 25°.
        Check(fb.RoofCost==259.2m&&fb.GableArea==0&&fb.Total==259.2m,$"Flacher · {fb}");  // ↳ Kleinere Giebel kosten nichts.
        var slate=gable.WithRoof("schiefer.grau");var rb=slate.Bill(gable);  // ↳ Schiefer auf dem Satteldach.
        Check(rb.RoofCost==364.8m&&rb.GableArea==0&&rb.Total==364.8m,$"Schiefer auf dem Satteldach · {rb}");  // ↳ 8 € × 0,95.
        var brick=gable.WithCovering(gable.FacadeSides(),"klinker.rot");var kb=brick.Bill(gable);  // ↳ Klinker auf Fassade und Giebel.
        Check(kb.CoverArea==82.16m&&kb.CoverCost==369.72m&&kb.GableArea==0&&kb.RoofArea==0,$"Klinker samt Giebel · {kb}");  // ↳ 71 m² Wand und 11,16 m² Giebel.
        var faced=box.WithCovering(box.FacadeSides(),"klinker.rot");var later=faced.WithRoofForm("sattel");var lb=later.Bill(faced);  // ↳ Erst Klinker, dann Giebel.
        Check(lb.GableCost==101.56m&&lb.CoverArea==0&&lb.Total==375.16m,$"Giebel im Klinker · {lb}");  // ↳ 4,60 € Mauerwerk und 4,50 € Klinker je m².
        var once=later.Bill(null);  // ↳ Neubau mit Klinker und Satteldach.
        Check(once.CoverArea==71m&&once.CoverCost==319.5m&&once.GableCost==101.56m&&once.Total==1298.66m,$"Neubau ohne doppelten Belag · {once}");  // ↳ Der Giebel zahlt seinen Klinker einmal.
        var flat=box.WithRoofForm("flach");var green=flat.WithRoof("gruen.sedum");  // ↳ Flachdach mit Kies, dann Gründach.
        Check(flat.Bill(box).RoofCost==240m&&green.Bill(flat).RoofCost==432m&&ReferenceEquals(flat.WithRoof("ziegel.naturrot"),flat)&&ReferenceEquals(box.WithRoof("kies.grau"),box)&&  // ↳ Deckungen nur zur passenden Form.
            green.WithRoofForm("sattel").Roof==null&&green.WithRoofForm("sattel").RoofMaterial==HouseCatalog.Roof&&slate.WithRoofForm("pult").Roof=="schiefer.grau",$"Flachdach · {green.Bill(flat)}");  // ↳ Zwischen Flach- und Steildach gilt die Vorgabe.
        Check(ReferenceEquals(box.WithRidge("ns"),box)&&ReferenceEquals(flat.WithPitch(2),flat)&&ReferenceEquals(gable.WithRidge("s"),gable)&&ReferenceEquals(box.WithRoofForm("gold"),box)&&ReferenceEquals(gable.WithPitch(3),gable),"Ungültige Wahl ändert nichts");  // ↳ Keine leeren Rücknahmeschritte.
        var wing=gable.WithRoom(new(8,0),new(10,5)).WithoutLine((8,0),(8,6));var wb=wing.Bill(gable);  // ↳ Anbau verlängert das Haus nach Osten.
        Check(wing.Problem==""&&wb.RoofArea==18&&wb.RoofCost==102.6m&&wb.GableArea==5.58m&&wb.GableCost==25.67m&&Side(wing.RoofModel,false,11)==5.58m&&Side(wing.RoofModel,false,8)==0,$"Anbau am Satteldach · {wb}");  // ↳ Nur der neue Ostgiebel kostet.
        return $"Satteldach auf dem Walmhaus {Euro.Show(gb.Total)} mit {Sq(gb.GableArea)} Giebel, zurück {Euro.Show(bb.Total)}, 45° {Euro.Show(sb.Total)}, flacher {Euro.Show(fb.Total)}, Schiefer {Euro.Show(rb.Total)}, " +  // ↳ Dachwechsel.
            $"Klinker samt Giebel {Euro.Show(kb.Total)}, Giebel im Klinker {Euro.Show(lb.Total)}, Neubau ohne doppelten Belag {Euro.Show(once.Total)}, Gründach {Euro.Show(green.Bill(flat).Total)}, Anbau mit neuem Giebel {Euro.Show(wb.Total)}";  // ↳ Beläge und Anbau.
    }  // ↳ Ende von Costs

    static string Store()  // ↳ Speicherform und ungültige Angaben.
    {  // ↳ Beginn von Store
        var box=Box(O,8,6);var plan=box.WithRoofForm("sattel").WithPitch(2).WithRidge("ns").WithRoof("schiefer.grau");  // ↳ Alle Abweichungen auf einmal.
        string json=JsonSerializer.Serialize(plan,Data.Json);var back=JsonSerializer.Deserialize<HousePlan>(json,Data.Json)!;  // ↳ Schreibweise des Spielstands.
        Check(json.Contains("\"form\":\"sattel\"",StringComparison.Ordinal)&&json.Contains("\"pitch\":2",StringComparison.Ordinal)&&json.Contains("\"ridge\":\"ns\"",StringComparison.Ordinal)&&  // ↳ Nur die Eingaben.
            back.Same(plan)&&back.Problem==""&&back.RoofModel.GableArea==plan.RoofModel.GableArea&&plan.ShellSignature!=box.ShellSignature,"Speicherform · "+json);  // ↳ Gleiches Dach nach dem Lesen.
        string old=JsonSerializer.Serialize(box,Data.Json);var walm=JsonSerializer.Deserialize<HousePlan>(old,Data.Json)!;  // ↳ Spielstand ohne Dachform.
        Check(!old.Contains("form",StringComparison.Ordinal)&&!old.Contains("pitch",StringComparison.Ordinal)&&!old.Contains("ridge",StringComparison.Ordinal)&&walm.RoofKind.Id=="walm"&&walm.RoofStep==1&&walm.Bill(null).Total==892m,"Alter Spielstand als Walmdach");  // ↳ Frühere Häuser bleiben gleich.
        string[] w=box.Walls;string[]? d=box.Doors;  // ↳ Gültige Wände und Haustür.
        var spoiled=new (string Name,HousePlan Plan)[]{  // ↳ Je ein Fehler in sonst gültigen Angaben.
            ("Vorgabeform gespeichert",new(w,d,form:"walm")),("unbekannte Form",new(w,d,form:"kuppel")),("mittlere Neigung gespeichert",new(w,d,form:"sattel",pitch:1)),  // ↳ Vorgaben und fremde Formen.
            ("Neigung 3",new(w,d,form:"sattel",pitch:3)),("Neigung am Flachdach",new(w,d,form:"flach",pitch:0)),("Vorgaberichtung gespeichert",new(w,d,form:"sattel",ridge:"auto")),  // ↳ Stufen nur für Steildächer.
            ("hohe Seite am Satteldach",new(w,d,form:"sattel",ridge:"s")),("Firstrichtung am Walmdach",new(w,d,ridge:"ow")),("First am Pultdach",new(w,d,form:"pult",ridge:"ns")),  // ↳ Richtungen nur, wo die Form sie kennt.
            ("Kies am Steildach",new(w,d,roof:"kies.grau")),("Ziegel am Flachdach",new(w,d,roof:"ziegel.naturrot",form:"flach")),("Vorgabekies gespeichert",new(w,d,roof:HouseCatalog.FlatRoof,form:"flach"))};  // ↳ Deckungen zur Form.
        foreach(var (name,bad) in spoiled)Check(bad.Problem=="Ungültiger Grundriss."&&bad.RoofModel.Empty,$"Gegenprobe {name} · {bad.Problem}");  // ↳ Jeder Fehler wird erkannt, ohne Dach.
        Check(new HousePlan(w,d,form:"pult",ridge:"o").Problem==""&&new HousePlan(w,d,form:"flach",roof:"bahn.anthrazit").Problem=="","Gültige Gegenstücke");  // ↳ Die Gegenproben prüfen nur die Fehler.
        return $"Form, Neigung und Richtung nur bei Abweichung gespeichert, alter Spielstand als Walmdach, {spoiled.Length} ungültige Dachangaben abgelehnt";  // ↳ Speicherform.
    }  // ↳ Ende von Store

    // Weg eines Tropfens am Haus von 8 × 6 m, Wind 8 m/s: Unter Traufe und Ortgang hält das Dach senkrechten Regen ab,
    // Wind treibt ihn unter den Überstand bis an die Wand, im Lee reicht der Schatten so weit, wie ein Tropfen vom First treibt.
    static string Rain()  // ↳ Regenschutz aus dem Höhenfeld.
    {  // ↳ Beginn von Rain
        float vertical=float.PositiveInfinity,slant=ClimateGrid.RainFall/8f;  // ↳ Senkrecht und bei 8 m/s.
        var r=Box(O,8,6).WithRoofForm("sattel").RoofModel;  // ↳ Satteldach mit Giebeln im Westen und Osten.
        Check(r.Blocks(4,-.3f,0,0,-1,vertical)&&!r.Blocks(4,-.55f,0,0,-1,vertical)&&r.Blocks(-.3f,3,0,-1,0,vertical)&&!r.Blocks(-.55f,3,0,-1,0,vertical)&&r.Blocks(4,3,0,0,1,vertical),"Senkrechter Regen an Traufe und Ortgang");  // ↳ Überstand von 50 cm.
        Check(!r.Blocks(4,-.3f,0,0,-1,slant)&&r.Blocks(4,6.3f,0,0,-1,slant)&&!r.Blocks(4,-1,0,0,-1,slant),"Schräger Regen unter der Traufe");  // ↳ Von Norden bis an die Wand, im Süden geschützt.
        Check(r.Blocks(4,10.2f,0,0,-1,slant)&&!r.Blocks(4,10.7f,0,0,-1,slant)&&r.Blocks(10,3,0,-1,0,slant)&&!r.Blocks(10,3,4.7f,-1,0,slant),"Schatten hinter Traufe und Giebel");  // ↳ Etwa 4,4 m im Lee, über dem First nichts.
        var f=Box(O,8,6).WithRoofForm("flach").RoofModel;  // ↳ Flachdach mit Attika.
        Check(!f.Blocks(4,-.1f,0,0,-1,vertical)&&f.Blocks(4,.1f,0,0,-1,vertical)&&f.Blocks(4,10.8f,0,0,-1,slant)&&!f.Blocks(4,11.3f,0,0,-1,slant),"Flachdach mit Attika");  // ↳ Ohne Überstand, Schatten bis 5 m.
        return "Tropfen an Traufe, Ortgang, Giebel und Attika, Schatten im Lee bis zur Firsthöhe";  // ↳ Weg des Regens.
    }  // ↳ Ende von Rain

    // Auf dem Hof: Das gebaute Haus erhält ein Satteldach mit 45°, gebucht wird genau der Voranschlag, der Grundriss übersteht
    // das Laden, und im Haus kommt kein Regen an.
    static string Farm()  // ↳ Bau, Laden und Regenschatten.
    {  // ↳ Beginn von Farm
        var v=Valley.Create(263);v.F.Money=5000;  // ↳ Starthof mit Geld.
        var lot=HouseTests.Lot(v);Check(lot!=null,"Kein Bauplatz");var a=lot!.Value;var plan=HouseTests.TwoRooms(a);  // ↳ Haus mit zwei Räumen.
        var inside=(X:a.X+5.5,Z:a.Z+1.5);float before=v.Climate.RainShare(inside.X,inside.Z);  // ↳ Mitte der Küche vor dem Bau.
        Check(v.BuildHome(plan,v.QuoteHome(plan)).Ok&&v.Climate.Homes.Count==1&&v.Climate.RainShare(inside.X,inside.Z)==0&&before>0,$"Regenschatten im Haus · vorher {before}");  // ↳ Im Haus kommt kein Regen an.
        var gable=plan.WithRoofForm("sattel").WithPitch(2);var quote=v.QuoteHome(gable);decimal money=v.F.Money,spent=v.F.Log.Expense.GetValueOrDefault("Hofausbau");  // ↳ Voranschlag für das neue Dach.
        Check(quote.Ok&&quote.Bill.RoofArea==21&&quote.Bill.GableArea==gable.RoofModel.GableArea&&quote.Bill.GableArea>0&&!v.BuildHome(gable.WithPitch(0),quote).Ok&&v.F.Money==money,$"Voranschlag Satteldach · {quote.Reason} · {quote.Bill}");  // ↳ Gilt nur für seinen Entwurf.
        var built=v.BuildHome(gable,quote);  // ↳ Baut das neue Dach.
        Check(built.Ok&&built.Message.StartsWith("Umbau fertig",StringComparison.Ordinal)&&v.F.Money==money-quote.Cost&&v.F.Log.Expense.GetValueOrDefault("Hofausbau")==spent+quote.Cost&&v.OwnHouse!.House!.Same(gable),$"Satteldach gebaut · {built.Message}");  // ↳ Genau der Voranschlag im Hofausbau.
        Check(v.Climate.Homes.Count==1&&ReferenceEquals(v.Climate.Homes[0].Roof,v.OwnHouse!.House!.RoofModel)&&v.Climate.RainShare(inside.X,inside.Z)==0,"Regenschatten mit neuem Dach");  // ↳ Das Klima liest das neue Dach.
        v=FarmFixtures.CheckedReload(v,Check);  // ↳ Speichert und lädt den Hof.
        Check(v.OwnHouse is {House:{} loaded}&&loaded.Same(gable)&&loaded.RoofKind.Id=="sattel"&&loaded.RoofStep==2&&v.Climate.RainShare(inside.X,inside.Z)==0,"Nach dem Laden");  // ↳ Dachform aus dem Spielstand.
        return $"Satteldach mit 45° für {Euro.Show(quote.Cost)} im Hofausbau, Voranschlag einer anderen Neigung abgelehnt, nach dem Laden gleich, im Haus kein Regen";  // ↳ Hofteil.
    }  // ↳ Ende von Farm
}  // ↳ Ende von RoofTests
