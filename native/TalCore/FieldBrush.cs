using System.Numerics;  // ↳ Verwendet Vektoren für die abgerundete Beetkante.

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

// Eine Maske besteht aus den tatsächlich bemalten Bodenmetern. Jeder Zug beginnt
// neu. Es gibt weder eine Verbindung zum letzten Zug noch ein gefülltes Rechteck.
public static class FieldBrush  // ↳ Berechnet Strich, Teilflächen und Außenkanten ohne den Hof zu ändern.
{  // ↳ Beginn von FieldBrush
    public const int Limit=4;  // ↳ Begrenzt den Durchmesser auf neun Wiesenmeter.
    public static IEnumerable<Cell> Disc(Cell centre,int radius)  // ↳ Definiert die Aktion Disc.
    {  // ↳ Beginn von Disc
        if(radius is <0 or >Limit||!centre.Inside)yield break;  // ↳ Prüft die Bedingung (radius is <0 or >Limit||!centre.Inside)yield…
        for(int z=-radius;z<=radius;z++)  // ↳ Steuert die Schleife mit int z=-radius;z<=radius;z++)
            for(int x=-radius;x<=radius;x++){  // ↳ Steuert die Schleife mit int x=-radius;x<=radius;x++)
                var cell=centre.Offset(x,z);  // ↳ Ermittelt cell für Disc.
                if(x*x+z*z<=radius*radius&&cell.Inside)yield return cell;  // ↳ Prüft die Bedingung (x*x+z*z<=radius*radius&&cell.Inside)yield…
            }  // ↳ Ende von Disc
    }  // ↳ Ende von Disc

    // Durchlaufe alle geschnittenen Felder. Bei exakt getroffenen Gitterecken
    // nehmen wir in beiden Richtungen denselben der zwei kürzesten Übergänge.
    public static IEnumerable<Cell> Sweep(Cell a,Cell b)  // ↳ Definiert die Aktion Sweep.
    {  // ↳ Beginn von Sweep
        if(!a.Inside||!b.Inside)yield break;  // ↳ Prüft die Bedingung (!a.Inside||!b.Inside)yield break;
        int dx=Math.Abs(b.X-a.X),dz=Math.Abs(b.Z-a.Z);  // ↳ Setzt dx auf Math.Abs(b.X-a.X),dz=Math.Abs(b.Z-…
        int sx=Math.Sign(b.X-a.X),sz=Math.Sign(b.Z-a.Z);  // ↳ Setzt sx auf Math.Sign(b.X-a.X),sz=Math.Sign(b.…
        int i=0,j=0;  // ↳ Setzt i auf 0,j=0;
        yield return a;  // ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
        while(i<dx||j<dz){  // ↳ Steuert die Schleife mit i<dx||j<dz)
            int side=(2*i+1)*dz-(2*j+1)*dx;  // ↳ Setzt side auf (2*i+1)*dz-(2*j+1)*dx;
            if(side<0||side==0&&sx<0){i++;a=a.Offset(sx,0);}  // ↳ Prüft die Bedingung (side<0||side==0&&sx<0){i++;a=a.Offset(sx,0);}
            else{j++;a=a.Offset(0,sz);}  // ↳ Verarbeitet den übrigen Fall.
            yield return a;  // ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
        }  // ↳ Ende von Sweep
    }  // ↳ Ende von Sweep

    // Pro Kante bleibt der Boden rechts. So braucht ein langes Beet nur einen Rand.
    // Innenlöcher und Berührungen in einem einzigen Eckpunkt brauchen mehrere Ränder.
    internal static Vector2[] Rim(IReadOnlyCollection<Cell> marks)  // ↳ Definiert die Aktion Rim.
    {  // ↳ Beginn von Rim
        var set=marks.ToHashSet();  // ↳ Ermittelt set für Rim.
        if(set.Count==0||set.Count!=marks.Count)return [];  // ↳ Prüft die Bedingung (set.Count==0||set.Count!=marks.Count)return [];
        var next=new Dictionary<Cell,Cell>();  // ↳ Ermittelt next für Rim.
        foreach(var c in set){  // ↳ Steuert die Schleife mit var c in set)
            var e=c.Offset(1,0);var se=c.Offset(1,1);var s=c.Offset(0,1);  // ↳ Ermittelt e für Rim.
            if(!set.Contains(c.Offset(0,-1))&&!next.TryAdd(c,e)||  // ↳ Prüft die Bedingung (!set.Contains(c.Offset(0,-1))&&!next.TryAdd(c,e…
               !set.Contains(e)&&!next.TryAdd(e,se)||  // ↳ Ergänzt den freien Ostrand.
               !set.Contains(s)&&!next.TryAdd(se,s)||  // ↳ Ergänzt den freien Südrand.
               !set.Contains(c.Offset(-1,0))&&!next.TryAdd(s,c))return [];  // ↳ Bricht bei einer mehrdeutigen Ecke ab, um den Rand aufzuteilen.
        }  // ↳ Ende von Rim
        var first=next.Keys.MinBy(p=>(p.Z,p.X));  // ↳ Ermittelt first für Rim.
        var cursor=first;  // ↳ Ermittelt cursor für Rim.
        var ring=new List<Vector2>();  // ↳ Ermittelt ring für Rim.
        do{  // ↳ Beginnt den Rundgang am obersten Randpunkt.
            ring.Add(new(cursor.X,cursor.Z));  // ↳ Ruft ring.Add auf.
            if(!next.Remove(cursor,out cursor))return [];  // ↳ Prüft die Bedingung (!next.Remove(cursor,out cursor))return [];
        }while(cursor!=first);  // ↳ Schließt den Rundgang erst bei Rückkehr zum Ausgangspunkt.
        if(next.Count!=0)return [];  // ↳ Prüft die Bedingung (next.Count!=0)return [];

        // Runde nur die nach außen zeigenden Ecken nach innen ab. Eine
        // ausgesparte Wiese, ein Weg oder ein fremdes Feld bleibt ganz frei.
        List<Vector2> rim=[];  // ↳ Sammelt die gerundeten Außenkanten.
        for(int i=0;i<ring.Count;i++){  // ↳ Steuert die Schleife mit int i=0;i<ring.Count;i++)
            var p=ring[i];  // ↳ Ermittelt p für Rim.
            var incoming=p-ring[(i+ring.Count-1)%ring.Count];  // ↳ Ermittelt incoming für Rim.
            var outgoing=ring[(i+1)%ring.Count]-p;  // ↳ Ermittelt outgoing für Rim.
            float cross=incoming.X*outgoing.Y-incoming.Y*outgoing.X;  // ↳ Setzt cross auf incoming.X*outgoing.Y-incoming.Y*o…
            if(cross==0)continue;  // ↳ Prüft die Bedingung (cross==0)continue;
            if(cross<0){rim.Add(p);continue;}  // ↳ Prüft die Bedingung (cross<0){rim.Add(p);continue;}
            for(int k=0;k<=4;k++){  // ↳ Steuert die Schleife mit int k=0;k<=4;k++)
                float angle=k*MathF.PI/8;  // ↳ Setzt angle auf k*MathF.PI/8;
                rim.Add(p+.44f*((MathF.Sin(angle)-1)*incoming+(1-MathF.Cos(angle))*outgoing));  // ↳ Ruft rim.Add auf.
            }  // ↳ Ende von Rim
        }  // ↳ Ende von Rim
        return rim.ToArray();  // ↳ Liefert rim.ToArray()
    }  // ↳ Ende von Rim

    // Ein bestehendes Beet hat genau einen Rand. Bei einem Loch die Maske
    // entlang einer Spalte aufteilen und beide Seiten erneut auf Inseln prüfen.
    internal static IEnumerable<BedOutline> Beds(IEnumerable<Cell> cells)  // ↳ Definiert die Aktion Beds.
    {  // ↳ Beginn von Beds
        var left=cells.ToHashSet();  // ↳ Ermittelt left für Beds.
        Queue<Cell> queue=new();  // ↳ Merkt benachbarte Zellen für die Flächensuche.
        foreach(var seed in left.OrderBy(c=>c.Z).ThenBy(c=>c.X).ToArray()){  // ↳ Steuert die Schleife mit var seed in…
            if(!left.Remove(seed))continue;  // ↳ Prüft die Bedingung (!left.Remove(seed))continue;
            List<Cell> island=[];  // ↳ Sammelt zusammenhängende Wiesenmeter eines Beets.
            queue.Enqueue(seed);  // ↳ Ruft queue.Enqueue auf.
            while(queue.TryDequeue(out var c)){  // ↳ Steuert die Schleife mit queue.TryDequeue(out var c))
                island.Add(c);  // ↳ Ruft island.Add auf.
                void Visit(Cell n){if(left.Remove(n))queue.Enqueue(n);}  // ↳ Deklariert void Visit
                Visit(c.Offset(0,-1));Visit(c.Offset(1,0));Visit(c.Offset(0,1));Visit(c.Offset(-1,0));  // ↳ Ruft Visit auf.
            }  // ↳ Ende von Visit
            var form=new BedOutline(PlotStyle.Paint,island.ToArray());  // ↳ Ermittelt form für Visit.
            if(form.Problem==""||island.Count==1){yield return form;continue;}  // ↳ Prüft die Bedingung (form.Problem==""||island.Count==1){yield…
            int min=island.Min(c=>c.X),max=island.Max(c=>c.X);  // ↳ Setzt min auf island.Min(c=>c.X),max=island.Max(…
            if(min==max){yield return form;continue;}  // ↳ Prüft die Bedingung (min==max){yield return form;continue;}
            int cut=min+(max-min)/2;  // ↳ Setzt cut auf min+(max-min)/2;
            foreach(var part in island.GroupBy(c=>c.X<=cut))  // ↳ Steuert die Schleife mit var part in island.GroupBy(c=>c.X<=cut))
                foreach(var field in Beds(part))yield return field;  // ↳ Steuert die Schleife mit var field in Beds(part))yield return field;
        }  // ↳ Ende von Visit
    }  // ↳ Ende von Visit
}  // ↳ Ende von Visit

public sealed partial class Valley  // ↳ Erweitert den Hof um die gemeinsame Prüfung der gemalten Beete.
{  // ↳ Beginn von Visit
    public BedDraft InspectPaint(IReadOnlyList<Cell> marks)  // ↳ Definiert die Aktion InspectPaint.
    {  // ↳ Beginn von InspectPaint
        if(marks.Count==0)return new([],[],"Ziehe mit gedrückter linker Maustaste über die Wiese.");  // ↳ Prüft die Bedingung (marks.Count==0)return new([],[],"Ziehe mit…
        if(marks.Count>1024||marks.Any(p=>!p.Inside))return new([],[],"Markiere bis zu 1.024 m² innerhalb der Karte.");  // ↳ Prüft die Bedingung (marks.Count>1024||marks.Any(p=>!p.Inside))retur…
        var forms=FieldBrush.Beds(marks).Take(WorkLimit+1).ToArray();  // ↳ Ermittelt forms für InspectPaint.
        if(Player.Jobs.Count+forms.Length>WorkLimit)return new([],[],"Zu viele einzelne Beete. Verbinde einige Flächen oder teile den Auftrag.");  // ↳ Prüft die Bedingung (Player.Jobs.Count+forms.Length>WorkLimit)return…
        BedDraft result=new([],[],""){Painted=forms};  // ↳ Hält Konturen und Sperrgründe für den Entwurf zusammen.
        foreach(var form in forms){  // ↳ Steuert die Schleife mit var form in forms)
            var test=InspectForm(form);  // ↳ Ermittelt test für InspectPaint.
            if(test.Ready.Count==1)result.Ready.Add(form.Anchor);  // ↳ Prüft die Bedingung (test.Ready.Count==1)result.Ready.Add(form.Ancho…
            else{  // ↳ Verarbeitet den übrigen Fall.
                result.Skipped.Add(form.Anchor);  // ↳ Ruft result.Skipped.Add auf.
                if(result.Hint=="")result=result with{Hint=test.Hint};  // ↳ Prüft die Bedingung (result.Hint=="")result=result…
            }  // ↳ Ende von InspectPaint
        }  // ↳ Ende von InspectPaint
        return result;  // ↳ Liefert result
    }  // ↳ Ende von InspectPaint

    Bloom.Result PreparePaint(IReadOnlyList<Cell> marks,bool raised)  // ↳ Plant alle geprüften Inseln gemeinsam als Handarbeit.
    {  // ↳ Beginn von InspectPaint
        var plan=InspectPaint(marks);  // ↳ Ermittelt plan für InspectPaint.
        if(plan.Hint!="")return Bloom.Result.No(plan.Hint);  // ↳ Prüft die Bedingung (plan.Hint!="")return…
        foreach(var form in plan.Painted!)  // ↳ Steuert die Schleife mit var form in plan.Painted!)
            Player.Jobs.Add(new("hoe",form.Anchor){Raised=raised,Form=form});  // ↳ Ruft Player.Jobs.Add auf.
        return Bloom.Result.Yes($"{plan.Area:0.##} m² geplant · "+(plan.Ready.Count==1?"ein Beet":$"{plan.Ready.Count} Beete"));  // ↳ Liefert Bloom.Result.Yes($"{plan.Area:0.##} m² geplant…
    }  // ↳ Ende von InspectPaint
}  // ↳ Ende von InspectPaint
