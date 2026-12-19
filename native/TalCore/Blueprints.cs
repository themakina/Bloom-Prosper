using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Only the player's instructions are durable. No cached price, ownership or permission
// is carried over when an outline is recalled later.
public sealed record Blueprint(string Kind,Cell[] Points,int Style=0,int Direction=0,int Width=1,bool Paved=false,  // ↳ Definiert den Datensatz Blueprint
    int Modules=1,bool Align=true,int RowGap=0,int BedGap=0,bool Across=false)  // ↳ Übernimmt Modules vom Typ int
{  // ↳ Beginn von Blueprint
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Skew {get;init;}  // ↳ Ergänzt Blueprints um [JsonIgnore(Condition=JsonIgnoreCond…
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public FinePoint? Pivot {get;init;}  // ↳ Ergänzt Blueprints um [JsonIgnore(Condition=JsonIgnoreCond…
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Raised {get;init;}  // ↳ Definiert die Eigenschaft Raised vom Typ bool
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int ExtraRows {get;init;}  // ↳ Definiert die Eigenschaft ExtraRows vom Typ int
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Cultivar {get;init;}  // ↳ Definiert die Eigenschaft Cultivar vom Typ string?
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Radius {get;init;}  // ↳ Ergänzt Blueprints um [JsonIgnore(Condition=JsonIgnoreCond…
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool ReverseBend {get;init;}  // ↳ Ergänzt Blueprints um [JsonIgnore(Condition=JsonIgnoreCond…
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public PathEnds? Ends {get;init;}  // ↳ Behält die Feinlage beider Enden in gespeicherten Bauphasen.
    public const int CircleStyle=4;  // ↳ Die bisherigen Stilnummern bleiben erhalten.
    public const int Limit=24;  // ↳ Initialisiert Limit mit 24
    public bool Beds=>Kind=="bed";  // ↳ Beds liefert Kind=="bed"
    public bool Lane=>Kind is "path" or "fence";  // ↳ Lane liefert Kind is "path" or "fence"
    bool Fine=>Beds&&Style==(int)PlotStyle.FinePaint;  // ↳ Nur die feine Beetvorlage verwendet Pixelkoordinaten.
    [JsonIgnore] public Cell Anchor=>Fine?FieldBrush.Metre(Points[0]):Points[0];  // ↳ Liefert den ersten belegten Meter für das Platzieren und Drehen.
    bool ValidPoints=>Fine?Points is {Length:>0 and <=FieldBrush.FineLimit}&&Points.All(FieldBrush.FineInside)&&Points.Distinct().Count()==Points.Length:  // ↳ Erlaubt auch unfertige Spuren, aber keine doppelten Pixel oder fremden Einheiten.
        Points is {Length:>0 and <=1024}&&Points.All(c=>c.Inside);  // ↳ Erhält die Obergrenze und Kartenprüfung älterer Vorlagen.
    public bool Valid=>(Cultivar==null||Kind=="apple"&&Valley.Library.Varieties.ContainsKey(Cultivar))&&ValidPoints  // ↳ Prüft die Sorte und sämtliche Steuerpunkte vor dem Zugriff.
        &&(Pivot==null||Pivot.Value.ValidFor(Kind))&&Site.FitsStyle(Kind,Skew,ExtraRows)&&(Beds||Spec.Buildable.Contains(Kind))&&(Lane||Beds||Points.Length==1)  // ↳ Ergänzt Blueprints um &&(Pivot==null||Pivot.Value.ValidFor…
        &&ValidCourse()  // ↳ Prüft die Voraussetzungen freier Geraden, alter Rasterpläne und Kreiswege getrennt.
        &&(Fine||Style is >=0 and <=3||Kind=="path"&&Style==CircleStyle||Beds&&(Style is (int)PlotStyle.Marks or (int)PlotStyle.Paint||BedOutline.Individual((PlotStyle)Style)&&new BedOutline((PlotStyle)Style,Points,Direction).Problem==""))  // ↳ Erhält ältere Formen und lässt auch mehrteilige Pinselvorlagen zu.
        &&(Style!=3||(Beds||Lane)&&PlotContour.Problem(Points,Beds)=="")  // ↳ Ergänzt die Deklaration von Valid
        &&Direction is >=0 and <4&&Width is >=1 and <=5  // ↳ Ergänzt die Deklaration von Valid
        &&(Kind=="path"||Width==1&&!Paved)&&Modules is >=1 and <=3&&(Kind is "shed" or "pond"||Modules==1)  // ↳ Ergänzt die Deklaration von Valid
        &&RowGap is >=0 and <=4&&BedGap is >=0 and <=4&&(!Raised||Beds);  // ↳ Ergänzt die Deklaration von Valid
    bool ValidCourse(){  // ↳ Ordnet jedem Wegtyp ausschließlich seine eigenen gespeicherten Werte zu.
        bool arc=Kind=="path"&&Style==CircleStyle;  // ↳ Alte und neue Bögen behalten ihre Stilnummer.
        bool straight=Kind=="path"&&Style==0&&Ends!=null;  // ↳ Alte Geraden ohne feine Endpunkte bleiben Rasterwege.
        if(!arc&&!straight)return Radius==0&&!ReverseBend&&Ends==null;  // ↳ Andere Entwürfe dürfen keine Krümmungsdaten tragen.
        if(Points.Length!=2||(arc?Radius<1:Radius!=0||ReverseBend))return false;  // ↳ Verhindert den Wechsel der Geometrie durch fehlerhafte Plandaten.
        return new CircularWalk(Points[0],Points[1],Radius,Width,ReverseBend){Ends=Ends}.Layout().Inside;  // ↳ Schließt auch die Breite am Kartenrand ein.
    }  // ↳ Ende der Prüfung für gezeichnete Wege.
    public Blueprint? MoveTo(Cell anchor,int turns){  // ↳ Verschiebt oder dreht eine Kopie um den ersten Punkt.
        if(!Valid||!anchor.Inside)return null;  // ↳ Liefert null, falls !Valid||!anchor.Inside
        int n=(turns%4+4)%4;  // ↳ Initialisiert n mit (turns%4+4)%4
        int scale=Fine?FieldBrush.FineScale:1;  // ↳ Verwendet Zehntelmeter ausschließlich für den feinen Beetpinsel.
        var origin=Anchor;  // ↳ Bestimmt den Ausgangsmeter einmal für die ganze Kopie.
        Cell Convert(Cell c){  // ↳ Dreht die Maske um die Mitte des ersten belegten Meters.
            int x=c.X-origin.X*scale,z=c.Z-origin.Z*scale;  // ↳ Bewahrt den Versatz des ersten Pixels innerhalb des Meters.
            for(int i=0;i<n;i++)(x,z)=(scale-1-z,x);  // ↳ Bildet jede Pixelreihe auf die entsprechende Spalte ab.
            return new(anchor.X*scale+x,anchor.Z*scale+z);  // ↳ Setzt die gedrehte Maske am gewählten Weltmeter ein.
        }  // ↳ Ende der Punktumrechnung.
        var copy=this with{Points=Points.Select(Convert).ToArray(),Direction=(Direction+n)%4,Across=Across^(Beds&&n%2!=0)};  // ↳ Initialisiert copy mit eine Kopie von this mit angepassten Werten
        if(Ends is {} ends){  // ↳ Dreht die Zentimeteranteile zusammen mit der Sehne um den ersten Punkt.
            int dx=ends.End.X-ends.Start.X,dz=ends.End.Z-ends.Start.Z;  // ↳ Ergänzt die schon gedrehte Differenz der Ankerzellen.
            for(int i=0;i<n;i++)(dx,dz)=(-dz,dx);  // ↳ Teilt dieselbe Drehrichtung wie die übrigen Pläne.
            var goal=FinePoint.Split(copy.Points[1].X*100+ends.Start.X+dx,copy.Points[1].Z*100+ends.Start.Z+dz);  // ↳ Trägt auch negative Versätze in die richtige Nachbarzelle über.
            copy.Points[1]=goal.Cell;  // ↳ Verändert ausschließlich die kopierte Punktliste.
            copy=copy with{Ends=new(ends.Start,goal.Point)};  // ↳ Die Lage des Ausgangspunkts bleibt fest.
        }  // ↳ Alle Winkel und Zentimeter sind übertragen.
        return copy.Valid?copy:null;  // ↳ Verwirft eine Drehung über den Kartenrand.
    }  // ↳ Ende von MoveTo
}  // ↳ Ende von Blueprint
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public int PhaseCount=>S.Plans?.Count??0;  // ↳ PhaseCount liefert S.Plans?.Count oder ersatzweise 0
    public Blueprint? Phase(int index)=>index>=0&&index<PhaseCount?S.Plans![index] with{Points=S.Plans[index].Points.ToArray()}:null;  // ↳ Phase liefert je nach index>=0&&index<PhaseCoun… entweder S.Plans![index]… oder null
    public Result SavePhase(Blueprint plan){  // ↳ Definiert SavePhase mit Rückgabetyp Result
        if(!plan.Valid)return Result.No("Entwurf außerhalb der Karte oder zu viele Zeichenpunkte.");  // ↳ Liefert Result.No("Entwurf außerhalb der Karte…, falls !plan.Valid
        if(PhaseCount>=Blueprint.Limit)return Result.No("Zuerst eine ältere Bauphase löschen.");  // ↳ Liefert Result.No("Zuerst eine ältere Bauphase…, falls PhaseCount>=Blueprint.Limit
        (S.Plans??=[]).Add(plan with{Points=plan.Points.ToArray()});  // ↳ Ergänzt plan with{Points=plan.Points… in (S.Plans??=[])
        return Result.Yes($"Phase {PhaseCount} vorgemerkt. Bau und Bezahlung erst nach Bestätigung.");  // ↳ Liefert Result.Yes($"Phase {PhaseCount} vorgemerkt…
    }  // ↳ Ende von SavePhase
    public Result RemovePhase(int index){  // ↳ Definiert RemovePhase mit Rückgabetyp Result
        if(index<0||index>=PhaseCount)return Result.No("Bauphase fehlt.");  // ↳ Liefert Result.No("Bauphase fehlt."), falls index<0||index>=PhaseCount
        S.Plans!.RemoveAt(index);  // ↳ Ruft S.Plans!.RemoveAt mit index auf
        if(PhaseCount==0)S.Plans=null;  // ↳ Setzt S.Plans auf null, falls PhaseCount==0
        return Result.Yes("Vormerkung entfernt. Der Hof bleibt unverändert.");  // ↳ Liefert Result.Yes("Vormerkung entfernt. Der Hof…
    }  // ↳ Ende von RemovePhase
}  // ↳ Ende von Valley
