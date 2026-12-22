using Godot;  // ↳ Importiert Godot
using static System.MathF;  // ↳ Importiert System.MathF
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Landscape  // ↳ Definiert die Klasse Landscape
{  // ↳ Beginn von Landscape
    // Never thin the meadow by removing whole metres. Even on the smallest
    // profile every root keeps the same two low, spreading leaves. Additional
    // shoots share the seed, root and cut height when detail increases.
    static readonly Lazy<ArrayMesh[]>[] sodForms=Enumerable.Range(0,4)  // ↳ Initialisiert sodForms mit ein Array aus Enumerable.Range(0,4) .Select(level=>new…
        .Select(level=>new Lazy<ArrayMesh[]>(()=>Enumerable.Range(0,7).Select(i=>SodForm(i,level)).ToArray())).ToArray();  // ↳ Ergänzt die Argumente von Enumerable.Range(0,4)…
    static ArrayMesh SodForm(int form,int level){  // ↳ Definiert SodForm mit Rückgabetyp ArrayMesh
        var rng=new Random(75913+37*form);  // ↳ Initialisiert rng mit ein neues Objekt vom Typ Random
        var m=new Geometry();  // ↳ Initialisiert m mit ein neues Objekt vom Typ Geometry
        float R()=>rng.NextSingle();  // ↳ Definiert die lokale Funktion R
        Color dark=new("426622"),lime=new("9caf48");  // ↳ Legt dark, lime vom Typ Color an
        int count=level switch{0=>2,1=>4,2=>7,_=>10};  // ↳ Initialisiert count mit den passenden Fall für level
        for(int z=0;z<8;z++)for(int x=0;x<8;x++){  // ↳ Wiederholt den Schritt, solange z<8
            var centre=new Vector3((x+.08f+.84f*R())*.125f-.5f,-.008f,(z+.08f+.84f*R())*.125f-.5f);  // ↳ Initialisiert centre mit ein neues Objekt vom Typ Vector3
            float strength=R(),a=R()*Tau;  // ↳ Legt strength, a vom Typ float an
            var tone=dark.Lerp(lime,strength*.76f+.17f*R());  // ↳ Initialisiert tone mit dark.Lerp(lime,strength*.76f+.17f*R())
            for(int j=0;j<10;j++){  // ↳ Wiederholt den Schritt, solange j<10
                var d=Radial(a+2.4f*j+R()*.71f);  // ↳ Initialisiert d mit Radial(a+2.4f*j+R()*.71f)
                float phase=R(),h=.082f+.064f*strength+.07f*R();  // ↳ Legt phase, h vom Typ float an
                var root=centre+d*(.042f*R());  // ↳ Initialisiert root mit centre+d*(.042f*R())
                float width=R(),lean=R();  // ↳ Legt width, lean vom Typ float an
                if(j>=count)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls j>=count
                root.X=Math.Clamp(root.X,-.482f,.482f);root.Z=Math.Clamp(root.Z,-.482f,.482f);  // ↳ Setzt root.X auf den begrenzten Wert aus (root.X,-.482f,.482f)
                // The first pair spans the spaces between crowns. The finer
                // blades emerge through it at different ages and inclinations.
                bool low=j<2;  // ↳ Initialisiert low mit j<2
                float spread=low?.092f+.049f*lean:h*(.14f+.53f*lean);  // ↳ Initialisiert spread mit je nach low entweder .092f+.049f*lean oder h*(.14f+.53f*lean…
                if(low)h*=.66f;  // ↳ Multipliziert h mit .66f, falls low
                var side=d.Cross(Up)*(low?.016f+.007f*width:.005f+.006f*width);  // ↳ Initialisiert side mit d.Cross(Up)*(low?.016f+.007f*width:.005f+…
                var ridge=root+Up*(h*.69f)+d*spread*.29f;  // ↳ Initialisiert ridge mit root+Up*(h*.69f)+d*spread*.29f
                var tip=root+Up*h+d*spread;  // ↳ Initialisiert tip mit root+Up*h+d*spread
                int k=m.Add(root-side,Up,Tint(tone,.53f,phase));  // ↳ Initialisiert k mit m.Add(root-side,Up,Tint(tone,.53f,phase))
                m.Add(root+side,Up,Tint(tone,.61f,phase));  // ↳ Ergänzt root+side in m
                m.Add(tip,(Up-d*.74f).Normalized(),Tint(tone,low?1.06f:1.26f,phase));  // ↳ Ergänzt tip in m
                if(j<level){  // ↳ Führt den Zweig aus, wenn j<level
                    m.Add(ridge+side*.69f,(Up-d*.88f+side*25).Normalized(),Tint(tone,1.04f,phase));  // ↳ Ergänzt ridge+side*.69f in m
                    m.Add(ridge-side*.63f,(Up-d*.88f-side*25).Normalized(),Tint(tone,.91f,phase));  // ↳ Ergänzt ridge-side*.63f in m
                    m.Face(k,k+1,k+3);m.Face(k,k+3,k+4);m.Face(k+4,k+3,k+2);  // ↳ Ruft m.Face auf
                }else m.Face(k,k+1,k+2);  // ↳ Ende von Bedingung j<level
                if(level>0&&j<2+level)m.Far(k,k+1,k+2);  // ↳ Ruft m.Far auf, falls level>0&&j<2+level
                if(level>0&&low)m.Horizon(k,k+1,k+2);  // ↳ Ruft m.Horizon auf, falls level>0&&low
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        // Retain full silhouettes at the farm camera. Coarser index buffers
        // discard only upper shoots and never alternate whole root clusters.
        return m.Bake(sward:true);  // ↳ Liefert m.Bake(sward:true)
    }  // ↳ Ende von SodForm

    static bool GrassSpace(byte[] cells,int i)=>cells[i]==0&&cells[i+1]==0&&cells[i+2]<=ContourOnly;  // ↳ Nur gemalte Beete geben ihren Rest für Gras frei, Wege und Bauwerke bleiben gesperrt.
    readonly List<BedOutline> cuts=[],plannedCuts=[];  // ↳ Unveränderliche Beetumrisse per Referenz vergleichen, auch beim Laden in denselben Metern.
    readonly record struct GrassFoot(float X,float Z,float Radius);  // ↳ Speichert nur den sichtbaren Standkreis in Weltmetern.
    readonly List<GrassFoot> feet=[],plannedFeet=[];  // ↳ Vergleicht Lage und Radius ohne Bildaufbau bei unveränderten Sockeln.
    static bool RoundFoot(Site site)=>ChairFinish.Linked(site.Kind)||site.Pivot.HasValue&&site.Kind is ("lamp" or "pot");  // ↳ Unter dem Schirm bleibt der Rasen bis an seinen runden Fuß erhalten.
    static GrassFoot FootOf(Site site){  // ↳ Folgt der Ausrichtung des Modells statt der Mitte seines belegten Meters.
        if(site.Kind=="parasol")return new((float)site.X,(float)site.Z,Architecture.ParasolFoot);  // ↳ Die Standplatte spart nur ihren eigenen Durchmesser aus.
        if(site.Kind is "bistro" or "planter")return new((float)site.X,(float)site.Z,site.Kind=="bistro"?.316f:.218f);  // ↳ Gras endet an der Rundung von Tischfuß und Kübel.
        if(site.Kind=="chair")return new((float)site.X,(float)site.Z,.31f);  // ↳ Spart nur den Bereich der vier Füße am frei gedrehten Sitz aus.
        if(site.Kind=="lamp"){  // ↳ Der untere Ring des Leuchtenpfostens sitzt seitlich unter dem Ausleger.
            float angle=Mathf.DegToRad(site.Degrees);  // ↳ Die Welt dreht das Modell um die negative Hochachse.
            return new((float)site.X+Architecture.LampOffset*Cos(angle),(float)site.Z+Architecture.LampOffset*Sin(angle),Architecture.LampRadius);  // ↳ Entspricht dem ersten Ring in Architecture.Lamp.
        }  // ↳ Ende des Leuchtensockels.
        float height=Valley.Pots[site.Display!].Height*.01f;  // ↳ Nutzt dieselben Größenklassen wie der sichtbare Kübel in GardenStock.
        float radius=Architecture.PotRadius(height);  // ↳ Unterscheidet kleine, mittlere und große Töpfe.
        return new((float)site.X,(float)site.Z,radius*.63f);  // ↳ Der schmale Stellring lässt Gras unter dem ausladenden Rand stehen.
    }  // ↳ Ende der Sockelbestimmung.
    ImageTexture? grassCut;  // ↳ Gemeinsame einkanalige Maske für Grasnarbe, lange Halme und Randbüschel.
    Vector4 cutRect;  // ↳ Ursprung und Kehrwerte der Ausdehnung in Weltmetern.
    byte[] CutPixels(IReadOnlyList<BedOutline> cuts,out int width,out int height,out Vector4 rect){  // ↳ Liefert den tatsächlichen Inhalt der Wiesenmaske vor dem Übertragen an die Grafikkarte.
        int x0=Border,z0=Border,x1=-Border,z1=-Border;  // ↳ Begrenzung an ganzen Metern ausrichten.
        foreach(var form in cuts)foreach(var c in form.Cells){  // ↳ Auch schmale Ausläufer und negative Koordinaten einbeziehen.
            x0=Math.Min(x0,c.X);x1=Math.Max(x1,c.X+1);  // ↳ Linker und rechter Außenrand.
            z0=Math.Min(z0,c.Z);z1=Math.Max(z1,c.Z+1);  // ↳ Oberer und unterer Außenrand.
        }  // ↳ Ende des Flächenvergleichs.
        foreach(var (x,z,r) in feet){  // ↳ Nimmt nur die vom Sockel berührten Meter in die gemeinsame Textur auf.
            x0=Math.Min(x0,Math.Max(-Border,(int)Floor(x-r)));x1=Math.Max(x1,Math.Min(Border,(int)Ceiling(x+r)));  // ↳ Beschränkt den Ausschnitt auf die Breite der Wiese.
            z0=Math.Min(z0,Math.Max(-Border,(int)Floor(z-r)));z1=Math.Max(z1,Math.Min(Border,(int)Ceiling(z+r)));  // ↳ Beschränkt auch Nord- und Südrand auf die Karte.
        }  // ↳ Ende der gemeinsamen Ausdehnung.
        int scale=Math.Max(x1-x0,z1-z0)<=40?100:50;  // ↳ Ein Zentimeter je Abtastung, bei sehr weit verteilten Beeten zwei, höchstens 4000 je Achse.
        width=(x1-x0)*scale;height=(z1-z0)*scale;  // ↳ Kein Speicher für die Wiese außerhalb des Ausschnitts.
        var pixels=new byte[width*height];  // ↳ Null lässt Gras durch, 255 hält Erde frei.
        foreach(var form in cuts){  // ↳ Die tatsächlichen Außenkanten begrenzen auch konkave Beete.
            var rows=new List<float>?[form.Depth*scale];  // ↳ Schnittpunkte je Zeile, unabhängig von der Anzahl anderer Beete.
            int top=form.Cells.Min(c=>c.Z);  // ↳ In ganzen Metern, wie die belegte Fläche der Kontur.
            var rim=form.Rim;  // ↳ Dieselbe Geometrie wie bei Flächenprüfung und Bepflanzung.
            for(int i=0,j=rim.Count-1;i<rim.Count;j=i++){  // ↳ Schließt auch das letzte Randstück.
                var a=rim[j];var b=rim[i];  // ↳ Endpunkte in Weltmetern.
                if(a.Y>b.Y)(a,b)=(b,a);  // ↳ Jede gemeinsame Ecke zählt je Richtung nur einmal.
                int last=Math.Min(rows.Length,(int)Ceiling((b.Y-top)*scale-.5f));  // ↳ Die obere Grenze des Intervalls ist offen.
                for(int y=Math.Max(0,(int)Ceiling((a.Y-top)*scale-.5f));y<last;y++){  // ↳ Waagerechte Kanten haben keine Zeilenlänge.
                    float x=a.X+(b.X-a.X)*((y+.5f)/scale+top-a.Y)/(b.Y-a.Y);  // ↳ Schneidet die Kante auf Höhe der Texelmitte.
                    (rows[y]??=[]).Add((x-x0)*scale);  // ↳ Speichert die Schnittposition relativ zur Textur.
                }  // ↳ Ende der Kante.
            }  // ↳ Ende des Umrisses.
            for(int y=0;y<rows.Length;y++){  // ↳ Auch mehrere getrennte Streifen in einer Zeile gehören zum selben Beet.
                if(rows[y] is not {} row)continue;  // ↳ Freie Buchten bleiben unberührt.
                row.Sort();  // ↳ Wechselweise Eintritt und Austritt aus der Erde.
                for(int i=1;i<row.Count;i+=2){  // ↳ Jedes Paar deckt nur eine zusammenhängende Innenfläche ab.
                    int left=Math.Clamp((int)Ceiling(row[i-1]-.5f),0,width),right=Math.Clamp((int)Ceiling(row[i]-.5f),0,width);  // ↳ Zentren im halboffenen Intervall auswählen.
                    pixels.AsSpan(((top-z0)*scale+y)*width+left,right-left).Fill(255);  // ↳ Auch bereits gezeichnete Nachbarbeete bleiben erhalten.
                }  // ↳ Ende der Streifen.
            }  // ↳ Ende der Zeilen.
        }  // ↳ Ende der Beete.
        foreach(var (x,z,r) in feet){  // ↳ Ergänzt die fertige Beetmaske, ohne bereits geschnittene Stellen zu löschen.
            float cx=(x-x0)*scale,cz=(z-z0)*scale,radius=r*scale;  // ↳ Rechnet Weltkoordinaten in die aktuelle Maskenauflösung um.
            int last=Math.Min(height,(int)Ceiling(cz+radius));  // ↳ Begrenzt den letzten Streifen am Kartenrand.
            for(int y=Math.Max(0,(int)Floor(cz-radius));y<last;y++){  // ↳ Besucht nur Bildzeilen des kleinen Standrings.
                float dy=y+.5f-cz;  // ↳ Misst am Mittelpunkt des jeweiligen Bildpunkts.
                if(Abs(dy)>=radius)continue;  // ↳ Vermeidet eine negative Wurzel auf den äußeren Zeilen.
                float half=Sqrt(radius*radius-dy*dy);  // ↳ Berechnet die halbe Länge der Kreissehne.
                int left=Math.Clamp((int)Ceiling(cx-half-.5f),0,width),right=Math.Clamp((int)Ceiling(cx+half-.5f),0,width);  // ↳ Schneidet beide Seiten am Texturrand ab.
                pixels.AsSpan(y*width+left,right-left).Fill(255);  // ↳ Lässt die übrigen Grashalme im selben Meter stehen.
            }  // ↳ Ende der Kreiszeilen.
        }  // ↳ Ende der runden Sockel.
        rect=new(x0,z0,1f/(x1-x0),1f/(z1-z0));  // ↳ Weltpositionen relativ zur vollständigen Maske abbilden.
        return pixels;  // ↳ Das Bytefeld wird nach dem Hochladen nicht im Arbeitsspeicher aufbewahrt.
    }  // ↳ Ende der Maskenberechnung.

    void RefreshGrassCut(Valley valley){  // ↳ Nur die Fläche zwischen den äußersten gemalten Beeten belegen.
        plannedCuts.Clear();plannedFeet.Clear();  // ↳ Die Liste bleibt über unveränderte Spielschritte hinweg wiederverwendbar.
        foreach(var site in valley.S.Sites)  // ↳ Geteilte Beete liefern gemeinsam genau einen Außenrand.
            if(site.Grows&&site.Id==site.BedNumber&&site.Form is {Style:PlotStyle.InkBed or PlotStyle.FinePaint} form)plannedCuts.Add(form.Outer??form);  // ↳ Keine Grasnaht zwischen zwei Saatgruppen.
            else if(RoundFoot(site))plannedFeet.Add(FootOf(site));  // ↳ Fügt auch ohne vorhandenes Beet alle frei platzierten Sockel in einem Durchgang hinzu.
        if(plannedCuts.SequenceEqual(cuts)&&plannedFeet.SequenceEqual(feet))return;  // ↳ Wasser, Aussaat und Tageszeit lösen keinen erneuten Texturtransfer aus.
        feet.Clear();feet.AddRange(plannedFeet);  // ↳ Übernimmt die neue Lage erst nach dem gemeinsamen Vergleich.
        cuts.Clear();cuts.AddRange(plannedCuts);  // ↳ Erst nach einer Änderung den Kontursatz ersetzen.
        cutRect=default;  // ↳ Ohne weitere Beete bleibt die Zusatzprüfung im Shader ausgeschaltet.
        if(cuts.Count>0||feet.Count>0){  // ↳ Die Konturen liegen innerhalb der 72 Meter breiten Wiesenfläche.
            var pixels=CutPixels(cuts,out int width,out int height,out cutRect);  // ↳ Die Weltkoordinaten gehören zu genau diesen Bilddaten.
            using var image=Image.CreateFromData(width,height,false,Image.Format.R8,pixels);  // ↳ Ohne weichgezeichnete Abstandsstufen bis zur Kante schneiden.
            if(grassCut==null)grassCut=ImageTexture.CreateFromImage(image);else grassCut.SetImage(image);  // ↳ Dieselbe Texturkennung auch bei Größenänderungen verwenden.
        }  // ↳ Ende der Texturerzeugung.
        foreach(var mat in meadowFinishes){  // ↳ Alle Wiesenmaterialien folgen auch nach einem Dichtewechsel derselben Kontur.
            mat.SetShaderParameter("cut_rect",cutRect);  // ↳ Bei Abriss des letzten Beets sofort freigeben.
            mat.SetShaderParameter("bed_cut",grassCut!);  // ↳ Gemeinsam genutzte Maskendaten binden.
        }  // ↳ Ende der Materialanpassung.
    }  // ↳ Ende der Konturaktualisierung.

    internal bool ContinuousSod(){  // ↳ Definiert ContinuousSod mit Rückgabetyp bool
        int open=0;  // ↳ Initialisiert open mit 0
        for(int z=-Border;z<Border;z++)for(int x=-Border;x<Border;x++)  // ↳ Wiederholt den Schritt, solange z<Border
            if(OpenCell(x,z))open++;  // ↳ Erhöht open um eins, falls OpenCell(x,z)
        return open>0&&sectors.Where(s=>s.LowGrass).Sum(s=>s.Batch.VisibleInstanceCount)==open;  // ↳ Liefert open>0&&sectors.Where(s=>s.LowGrass).Sum(s…
    }  // ↳ Ende von ContinuousSod

    void SodLayer(uint seed){  // ↳ Definiert die Aktion SodLayer
        var material=Finish(Meadow);  // ↳ Initialisiert material mit Finish(Meadow)
        material.SetShaderParameter("understorey",true);  // ↳ Ruft material.SetShaderParameter auf
        climates.Add(material);meadowFinishes.Add(material);  // ↳ Ergänzt material in climates
        var forms=sodForms[Math.Max(density,0)].Value;  // ↳ Initialisiert forms mit sodForms[Math.Max(density,0)].Value
        for(int z0=-Border;z0<Border;z0+=Patch)for(int x0=-Border;x0<Border;x0+=Patch){  // ↳ Wiederholt den Schritt, solange z0<Border
            var slots=new Clump[Patch*Patch];  // ↳ Initialisiert slots mit new Clump[Patch*Patch]
            int i=0;  // ↳ Initialisiert i mit 0
            for(int z=z0;z<z0+Patch;z++)for(int x=x0;x<x0+Patch;x++){  // ↳ Wiederholt den Schritt, solange z<z0+Patch
                int cell=Index(x,z);  // ↳ Initialisiert cell mit Index(x,z)
                float h=.69f+.56f*Noise(x*.35f,z*.35f,seed)+.27f*Hash(x,z,seed+3);  // ↳ Initialisiert h mit .69f+.56f*Noise(x*.35f,z*.35f,seed)+…
                var rotation=new Basis(Up,Floor(4*Hash(x,z,seed+77))*PI*.5f).Scaled(new(1,h,1));  // ↳ Initialisiert rotation mit new Basis(Up,Floor(4*Hash(x,z,seed+77)…
                slots[i++]=new(cell,cell,cell,cell,new(rotation,new(x+.5f,0,z+.5f)));  // ↳ Setzt slots[i++] auf eine neue Instanz mit (cell,cell,cell,cell,new(rotation,new(x+…
            }  // ↳ Ende von Zählschleife
            int pick=(int)(Hash(x0,z0,seed+100)*forms.Length);  // ↳ Initialisiert pick mit (int)(Hash(x0,z0,seed+100)*forms.Length)
            var mm=new MultiMesh{Mesh=forms[pick],TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,InstanceCount=slots.Length};  // ↳ Initialisiert mm mit ein neues Objekt vom Typ MultiMesh
            var s=new Sector{Plants=slots,Batch=mm,Center=new(x0+Patch/2,0,z0+Patch/2),SodIndex=pick};  // ↳ Initialisiert s mit ein neues Objekt vom Typ Sector
            s.Node=new MultiMeshInstance3D{Name="Grasnarbe"+x0+"_"+z0,Multimesh=mm,MaterialOverride=material,  // ↳ Setzt s.Node auf ein neues Objekt vom Typ MultiMeshInstance3D
                ExtraCullMargin=.14f,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};  // ↳ Setzt ExtraCullMargin auf .14f
            s.Update(mask);sectors.Add(s);AddChild(s.Node);  // ↳ Ruft s.Update mit mask auf
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von SodLayer
}  // ↳ Ende von Landscape
