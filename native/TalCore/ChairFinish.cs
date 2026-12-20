using Bloom;  // ↳ Teilt die Geld- und Ergebnisregeln mit der Hausgestaltung.
using System.Text.Json.Serialization;  // ↳ Lässt unberührte Terrassen im bisherigen Format.
using static Bloom.Result;  // ↳ Gibt sichere Ablehnungen an die Vorschau zurück.
namespace Tal;  // ↳ Bindet die Farben an das bestehende Hofmodell.

public enum ChairPart { Sitzfläche, Gestell, Stoff, Mast, Platte, Fuß, Keramik }  // ↳ Die beiden Stühle und der Schirm teilen sich die Farbwahl der Terrasse.
public enum ParasolPattern { Wechsel, Paare, Haelften }  // ↳ Die Reihenfolge der Bahnen läuft vom ersten Schirmsegment einmal um den Mast.
public sealed record ParasolStyle([property:JsonRequired] ParasolPattern Pattern,[property:JsonRequired] int Cloth,[property:JsonRequired] int Contrast){  // ↳ Eine Vorlage beschreibt alle zehn Bahnen unabhängig von der Terrassennummer.
    public const int DefaultContrast=0xedddba;  // ↳ Der helle Stoff älterer Schirme bleibt ohne gespeicherten Farbwert erhalten.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Rotation {get;init;}  // ↳ Schritte von je einer Stoffbahn, im Standard ohne Versatz.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Wide {get;init;}  // ↳ Doppelte Breite um die Mustermitte, die Stoffmenge bleibt gleich.
    [JsonIgnore] public bool Valid=>Rotation is >=0 and <10&&Enum.IsDefined(Pattern)&&Cloth is >=0 and <=0xffffff&&Contrast is >=0 and <=0xffffff;  // ↳ Zwei gleiche deckende Farben ergeben einen einfarbigen Schirm.
    public bool Primary(int index){  // ↳ Die tatsächlichen zehn Stoffbahnen sind auch die Grenze der Vorschau.
        if(index is <0 or >=10)throw new ArgumentOutOfRangeException(nameof(index));  // ↳ Keine erfundenen Zusatzflächen.
        int shifted=(index+10-Rotation)%10;  // ↳ Ein Schritt dreht das Muster um 36 Grad um den Mast.
        return PrimaryBand(Wide?2+shifted/2:shifted);  // ↳ Der breite Ausschnitt verwendet die inneren fünf Musterspalten zweimal.
    }  // ↳ Fang, Farbe und Preis folgen der gleichen Drehung.
    bool PrimaryBand(int index)=>Pattern switch{  // ↳ Modell und Rechnung beziehen sich auf dieselben zehn Bahnen.
        ParasolPattern.Wechsel=>index%2==0,  // ↳ Die Hauptfarbe beginnt auf Bahn null und wechselt an jeder Naht.
        ParasolPattern.Paare=>index is 0 or 1 or 4 or 5 or 8,  // ↳ Nach zwei Doppelpaaren folgt je eine Einzelbahn beider Farben.
        ParasolPattern.Haelften=>index<5,  // ↳ Jede Schirmhälfte trägt fünf benachbarte Bahnen einer Farbe.
        _=>throw new ArgumentOutOfRangeException(nameof(Pattern))  // ↳ Ein unbekanntes Muster besitzt keine gültige Stoffaufteilung.
    };  // ↳ Jedes zulässige Muster hat genau fünf Hauptbahnen.
    public int Colour(int index)=>Primary(index)?Cloth:Contrast;  // ↳ Die sichtbare Farbe entscheidet über den tatsächlichen Farbbedarf.
}  // ↳ Ende des vom Ziel unabhängigen Schirmentwurfs.
public readonly record struct ParasolLoad(float Gust,double Force,double Moment,double OpenMoment,double Limit,bool Recommended){  // ↳ Spielvergleich am Mastfuß in m/s, Newton und Newtonmetern, kein Sicherheitsnachweis.
    public static ParasolLoad At(float gust,bool folded){  // ↳ Beide Stellungen mit derselben lokalen Böe vergleichen.
        if(!float.IsFinite(gust)||gust<0)throw new ArgumentOutOfRangeException(nameof(gust));  // ↳ Die Böe ist ein nicht negativer Geschwindigkeitsbetrag.
        double pressure=.5*1.225*gust*gust;  // ↳ Staudruck in Pascal bei angenommener Luftdichte von 1,225 kg/m³.
        const double openArea=2*Site.ParasolRadius*.30;  // ↳ Seitliche Projektion aus halber Dachhöhe und Volant, zusammen rund 30 cm über die Breite.
        const double foldedArea=.44;  // ↳ Gefaltet etwa 58 cm Breite mal 1,23 m Dreieckshöhe zur Hälfte plus 14 cm Volant.
        double openForce=pressure*1.2*openArea;  // ↳ Angenommener Widerstandsbeiwert 1,2 für quer angeströmten offenen Stoff.
        double force=folded?pressure*.8*foldedArea:openForce;  // ↳ Für die gebündelten Falten gilt im Modell der kleinere Beiwert 0,8.
        double openMoment=openForce*2.08;  // ↳ Mittlere Druckhöhe des offenen Dachs über der jeweiligen Standfläche in Metern.
        double moment=folded?force*1.48:openMoment;  // ↳ Der gefaltete Stoff reicht tiefer zum Mastfuß und verkürzt den Hebel.
        const double limit=40*9.81*.32;  // ↳ Modellannahme an beiden Orten, 40 kg zentrischer Ballast mit 32 cm Hebel bis zur Kippkante.
        return new(gust,force,moment,openMoment,limit,!folded&&moment>=limit);  // ↳ Nur zum Schließen raten, weder Schäden noch automatische Betätigung auslösen.
    }  // ↳ Ende der Lastabschätzung ohne Auftrieb oder dynamisches Schwingen.
}  // ↳ Die Windlast wird aktuell ermittelt und nie gespeichert.
public sealed record CupSpot([property:System.Text.Json.Serialization.JsonRequired]int Xmm,[property:System.Text.Json.Serialization.JsonRequired]int Zmm,[property:System.Text.Json.Serialization.JsonRequired]int Degrees){  // ↳ Nur die Lage von Tasse und zugehöriger Untertasse speichern.
    public static readonly CupSpot Cream=new(-221,-138,0),Teal=new(221,138,0);  // ↳ Bisherige Position und Henkelausrichtung ohne neue Pflichtdaten.
    internal string? Obstacle(){  // ↳ Der ganze Teller soll auch an den kürzeren Außenleisten sicher stehen.
        if(Degrees is <0 or >359)return "Wähle 0 bis 359 Grad für den Henkel.";  // ↳ Jede Drehung hat genau eine Darstellung.
        if(Xmm is <-375 or >375||Zmm is <-375 or >375||Xmm*Xmm+Zmm*Zmm>375*375)return "Rücke die Untertasse vom Rand weg.";  // ↳ Die 83 mm breite Auflage ab Tellermitte endet vor dem Leistenrand.
        return Xmm*Xmm+Zmm*Zmm<129*129?"Halte den Mastring in der Mitte frei.":null;  // ↳ Ring und Teller messen zusammen 46 und 83 mm ab Mitte.
    }  // ↳ Ende der Tragflächenprüfung.
    internal bool Near(int x,int z,int gap){  // ↳ Nur bereits begrenzte Millimeterwerte vergleichen.
        int dx=x-Xmm,dz=z-Zmm;return dx*dx+dz*dz<gap*gap;  // ↳ Berührung ist erlaubt, Überschneidung nicht.
    }  // ↳ Ende des Abstandstests.
}  // ↳ Ende der örtlichen Tassenlage.
public sealed partial record ChairFinish(int SeatOne=0xb78454,int FrameOne=0x304947,int SeatTwo=0xb78454,int FrameTwo=0x304947){  // ↳ Die Nummerierung folgt dem Aufbau am Tisch, auch nach Drehungen.
    public static readonly ChairFinish Original=new();  // ↳ Die ursprünglichen Brett- und Metallfarben gelten auch bei alten Höfen.
    public const int Parasol=0,OriginalPole=0x805438;  // ↳ Der Schirm hat keine Stuhlnummer. Sein Holzton entspricht dem bisherigen Mast.
    public const int Table=3,Grass=4,Lilac=5,White=6,Last=White;  // ↳ Stabile Kennungen für Tisch und die drei Kübel, auch ohne freien Standort.
    public const int OriginalTop=0xbb8554,OriginalFoot=0x304947;  // ↳ Die vorhandenen Hölzer und Metalle behalten ihren Farbton.
    public static bool Piece(int number)=>number is >=0 and <=Last;  // ↳ Die Terrasse selbst hat die Kennung −1.
    public static string Kind(int number)=>number switch{  // ↳ Der Bauplan ist eindeutig an das vorhandene Stück gebunden.
        Parasol=>"parasol",1 or 2=>"chair",Table=>"bistro",Grass or Lilac or White=>"planter",  // ↳ Alle Kübel beanspruchen dieselbe Grundfläche.
        _=>throw new ArgumentOutOfRangeException(nameof(number))  // ↳ Keine zusätzliche Ware durch fremde Kennungen.
    };  // ↳ Auswahl, Vorschau, Bestätigung und Laden nutzen dieselbe Regel.
    public static bool Linked(string kind)=>kind is "chair" or "parasol" or "bistro" or "planter";  // ↳ Freie Plätze bleiben Bestandteile der ursprünglichen Terrasse.
    public static int OriginalPot(int number,int site)=>number switch{Grass=>OriginalCloth(site),Lilac=>0x976452,White=>0xb49978,_=>throw new ArgumentOutOfRangeException(nameof(number))};  // ↳ Ton aus den bisherigen Keramikmodellen.
    public static int OriginalCloth(int id)=>(id%3) switch{0=>0x32786f,1=>0xa45639,_=>0x4e647e};  // ↳ Dieselben drei Stoffvarianten wie beim Bau der Terrasse.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Cloth {get;init;}  // ↳ Alte Spielstände brauchen keinen Stoffeintrag.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ParasolPattern? Pattern {get;init;}  // ↳ Das ursprüngliche Wechselmuster braucht keinen Eintrag.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Contrast {get;init;}  // ↳ Schwarz bleibt von der fehlenden Kontrastfarbe unterscheidbar.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Wide {get;init;}  // ↳ Ohne Vergrößerung bleiben Höfe bytegleich.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Rotation {get;init;}  // ↳ Keine Änderung der Ausrichtung des Masts.
    public ParasolStyle Style(int site)=>new(Pattern??ParasolPattern.Wechsel,Cloth??OriginalCloth(site),Contrast??ParasolStyle.DefaultContrast){Rotation=Rotation,Wide=Wide};  // ↳ Auch ein alter, bereits gefärbter Schirm behält genau seine Farben.
    internal ChairFinish Fabric(ParasolStyle style,int site)=>this with{  // ↳ Stühle, Pausenplatz und Mast bleiben bei jeder Stoffwahl erhalten.
        Rotation=style.Rotation,Wide=style.Wide,  // ↳ Die Vorlage bleibt unabhängig vom Original.
        Cloth=style.Cloth==OriginalCloth(site)?null:style.Cloth,  // ↳ Die Hauptfarbe des jeweiligen Schirms benötigt keinen Zusatzwert.
        Contrast=style.Contrast==ParasolStyle.DefaultContrast?null:style.Contrast,  // ↳ Beim Rückfärben den hellen Ausgangston wieder aus dem Modell beziehen.
        Pattern=style.Pattern==ParasolPattern.Wechsel?null:style.Pattern  // ↳ Die ursprüngliche Verteilung erhält ihre bisherige Darstellung im Spielstand.
    };  // ↳ Die bezahlte Oberfläche und die Vorschau verwenden dieselbe Farbauswahl.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Pole {get;init;}  // ↳ Auch schwarzes Holz ist von der Ausgangsfarbe unterscheidbar.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public bool? SecondChair {get;init;}  // ↳ Nur der zweite Platz braucht einen Eintrag.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? GardenOne {get;init;}  // ↳ Nur ein herausgestellter Stuhl verweist auf eine eigene Fläche.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? GardenTwo {get;init;}  // ↳ Die beiden Stühle lassen sich unabhängig voneinander zurückstellen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? GardenParasol {get;init;}  // ↳ Ohne Außenstandort bleibt der Schirm wie bisher am Tisch.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? GardenTable {get;init;}  // ↳ Die Vase folgt diesem Ort.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? GardenGrass {get;init;}  // ↳ Gräserkübel in der Gartenvorschau.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? GardenLilac {get;init;}  // ↳ Violette Hortensie.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? GardenWhite {get;init;}  // ↳ Helle Hortensie.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? TopTint {get;init;}  // ↳ Lasur der Tischplatte.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? FootTint {get;init;}  // ↳ Lack des Tischfußes.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? GrassTint {get;init;}  // ↳ Keramik am Gräserkübel.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? LilacTint {get;init;}  // ↳ Keramik der violetten Hortensie.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? WhiteTint {get;init;}  // ↳ Keramik der hellen Hortensie.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Folded {get;init;}  // ↳ Ohne gespeicherte Stellung bleibt der Schirm geöffnet.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public byte Stored {get;init;}  // ↳ Ein Bit je eigenem Stück der Terrasse. Alte Höfe haben keines eingelagert.
    public bool InStore(int number)=>Piece(number)&&(Stored&(1<<number))!=0;  // ↳ Ein freier Stellplatz im Garten allein sagt nichts über das Lager.
    public bool OnDeck(int number)=>Piece(number)&&!InStore(number)&&Garden(number)==null;  // ↳ Darstellung, Kollision und Benutzung lesen dieselbe Zuordnung.
    internal ChairFinish Place(int number,int? id)=>WithGarden(number,id) with{Stored=(byte)(Stored&~(1<<number))};  // ↳ Stellt genau dieses Stück wieder auf.
    public int? Garden(int number)=>number switch{  // ↳ Am Tisch bleibt die ursprüngliche Stellung für die Rückkehr erhalten.
        Parasol=>GardenParasol,1=>GardenOne,2=>GardenTwo,Table=>GardenTable,Grass=>GardenGrass,Lilac=>GardenLilac,White=>GardenWhite,_=>throw new ArgumentOutOfRangeException(nameof(number))  // ↳ Der Schirm und beide Stühle haben jeweils höchstens einen Stellplatz.
    };  // ↳ Ende der Standortwahl.
    public ChairFinish WithGarden(int number,int? id)=>number switch{  // ↳ Der Standortwechsel übernimmt weder Farbe noch Pausenwahl vom anderen Stuhl.
        Table=>this with{GardenTable=id},Grass=>this with{GardenGrass=id},Lilac=>this with{GardenLilac=id},White=>this with{GardenWhite=id},  // ↳ Nur der gewählte Standort wechselt.
        Parasol=>this with{GardenParasol=id},1=>this with{GardenOne=id},2=>this with{GardenTwo=id},  // ↳ Beim Versetzen bleiben alle anderen Teile und die Lasur erhalten.
        _=>throw new ArgumentOutOfRangeException(nameof(number))  // ↳ Weitere Teile sind keine bewegliche Einrichtung.
    };  // ↳ Ende der Zuordnung.
    static bool Valid(int value)=>value is >=0 and <=0xffffff;  // ↳ Nur deckende RGB-Werte sind erlaubt.
    static bool Changed(int? value,int original)=>value is not int tint||Valid(tint)&&tint!=original;  // ↳ Nur echte Farbabweichungen gehören in den Spielstand.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CupSpot? CreamCup{get;init;}  // ↳ Nur die Abweichung der hellen Tasse merken.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CupSpot? TealCup{get;init;}  // ↳ Eigene Stellung der dunklen Tasse am selben Tisch.
    public CupSpot Cup(bool teal)=>teal?TealCup??CupSpot.Teal:CreamCup??CupSpot.Cream;  // ↳ Bei älteren Höfen die bisher gezeichneten Plätze verwenden.
    public ChairFinish WithCup(bool teal,CupSpot spot)=>teal?this with{TealCup=spot==CupSpot.Teal?null:spot}:this with{CreamCup=spot==CupSpot.Cream?null:spot};  // ↳ Die unverbindliche Modellansicht und die Übernahme erhalten dieselben lokalen Werte.
    internal string? CupIssue(){  // ↳ Beim Laden und Umstellen dieselben Abstände anwenden.
        var a=Cup(false);var b=Cup(true);  // ↳ Beide Tassen folgen beim Umzug ihrer Tischplatte.
        return a.Obstacle()??b.Obstacle()??(a.Near(b.Xmm,b.Zmm,166)?"Lass Platz für die andere Untertasse.":null);  // ↳ Beide Teller haben einen Radius von 83 mm.
    }  // ↳ Ende der Platzprüfung.
    internal bool Saved(int id)=>this!=Original&&Stored<(1<<(Last+1))&&Rotation is >=0 and <10&&SecondChair!=false&&Valid(SeatOne)&&Valid(FrameOne)&&Valid(SeatTwo)&&Valid(FrameTwo)&&  // ↳ Nur die Abweichung vom ersten Platz ist als Zusatzwert zulässig.
        CreamCup!=CupSpot.Cream&&TealCup!=CupSpot.Teal&&CupIssue()==null&&  // ↳ Nur gültige Sonderpositionen und zwei getrennte Tassen laden.
        Changed(TopTint,OriginalTop)&&Changed(FootTint,OriginalFoot)&&Changed(GrassTint,OriginalPot(Grass,id))&&  // ↳ Bei den Kübeln zählt die ursprüngliche Terrassenkennung.
        Changed(LilacTint,OriginalPot(Lilac,id))&&Changed(WhiteTint,OriginalPot(White,id))&&  // ↳ Jeder weitere Stellplatz wird beim Wiederaufbau genau einmal zugeordnet.
        (GardenOne is null or >0)&&(GardenTwo is null or >0)&&(GardenOne==null||GardenOne!=GardenTwo)&&  // ↳ Nur zwei verschiedene tatsächliche Standorte dürfen gleichzeitig belegt sein.
        (GardenParasol==null||GardenParasol>0&&GardenParasol!=GardenOne&&GardenParasol!=GardenTwo)&&  // ↳ Kein Sitz darf auf denselben Stellplatz wie der Schirm verweisen.
        (Pattern is null or ParasolPattern.Paare or ParasolPattern.Haelften)&&(Contrast is not {} other||Valid(other)&&other!=ParasolStyle.DefaultContrast)&&  // ↳ Keine unbekannten Muster und keine doppelten Darstellungen der Ausgangswerte.
        (Cloth is not {} c||Valid(c)&&c!=OriginalCloth(id))&&(Pole is not {} p||Valid(p)&&p!=OriginalPole);  // ↳ Speichert nur echte Farbänderungen des jeweiligen Schirms.
    public int Sample(int number,ChairPart part,int site)=>(number,part) switch{  // ↳ Liest den ursprünglichen Stoffton aus der Kennung der Terrasse.
        (Parasol,ChairPart.Stoff)=>Cloth??OriginalCloth(site),(Parasol,ChairPart.Mast)=>Pole??OriginalPole,  // ↳ Ein unbehandeltes Teil behält seinen eigenen Farbton.
        (Table,ChairPart.Platte)=>TopTint??OriginalTop,(Table,ChairPart.Fuß)=>FootTint??OriginalFoot,  // ↳ Lasur und Metalllack sind unabhängig.
        (Grass or Lilac or White,ChairPart.Keramik)=>(number==Grass?GrassTint:number==Lilac?LilacTint:WhiteTint)??OriginalPot(number,site),  // ↳ Die Pflanze wird nie mitgefärbt.
        (1,ChairPart.Sitzfläche)=>SeatOne,(1,ChairPart.Gestell)=>FrameOne,  // ↳ Der erste Stuhl ist der voreingestellte Pausenplatz.
        (2,ChairPart.Sitzfläche)=>SeatTwo,(2,ChairPart.Gestell)=>FrameTwo,  // ↳ Der zweite steht gegenüber.
        _=>throw new ArgumentOutOfRangeException(nameof(number))  // ↳ Verhindert ein Ausweichen auf eine andere Oberfläche.
    };  // ↳ Beendet die Auswahl.
    internal ChairFinish Change(int number,ChairPart part,int rgb,int site)=>(number,part) switch{  // ↳ Ändert nur das ausdrücklich gewählte Teil.
        (Parasol,ChairPart.Stoff)=>this with{Cloth=rgb==OriginalCloth(site)?null:rgb},  // ↳ Bei Wiederherstellung verschwindet nur der Stoffeintrag.
        (Parasol,ChairPart.Mast)=>this with{Pole=rgb==OriginalPole?null:rgb},  // ↳ Beschläge und Streben werden nicht mitgestrichen.
        (Table,ChairPart.Platte)=>this with{TopTint=rgb==OriginalTop?null:rgb},(Table,ChairPart.Fuß)=>this with{FootTint=rgb==OriginalFoot?null:rgb},  // ↳ Zurücksetzen hinterlässt keine Ersatzwerte.
        (Grass,ChairPart.Keramik)=>this with{GrassTint=rgb==OriginalPot(number,site)?null:rgb},  // ↳ Nur der Gräserkübel.
        (Lilac,ChairPart.Keramik)=>this with{LilacTint=rgb==OriginalPot(number,site)?null:rgb},  // ↳ Nur der Kübel der violetten Hortensie.
        (White,ChairPart.Keramik)=>this with{WhiteTint=rgb==OriginalPot(number,site)?null:rgb},  // ↳ Nur der Kübel der hellen Hortensie.
        (1,ChairPart.Sitzfläche)=>this with{SeatOne=rgb},(1,ChairPart.Gestell)=>this with{FrameOne=rgb},  // ↳ Erhält die beiden Farben des zweiten Stuhls.
        (2,ChairPart.Sitzfläche)=>this with{SeatTwo=rgb},(2,ChairPart.Gestell)=>this with{FrameTwo=rgb},  // ↳ Erhält die beiden Farben des ersten Stuhls.
        _=>throw new ArgumentOutOfRangeException(nameof(number))  // ↳ Unbekannte Flächen können keinen Auftrag erhalten.
    };  // ↳ Schließt die unverbindliche Änderung ab.
}  // ↳ Die Farben bleiben von der Kamera unabhängig.

public sealed partial record Site{  // ↳ Die Instanz trägt die Farben beider Stühle und des Schirms.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ChairFinish? Chairs {get;init;}  // ↳ Alte Höfe und neue Terrassen bleiben ohne Zusatzfeld.
    [JsonIgnore] public ChairFinish ChairColours=>Chairs??ChairFinish.Original;  // ↳ Stellt die ursprüngliche Einrichtung ohne Nachrüstung bereit.
    public const double ParasolRadius=1.218;  // ↳ Die äußersten Stoffspitzen liegen auf diesem Kreis um den Mast.
    [JsonIgnore] public (double X,double Z) ParasolCentre=>Outline=="terrace"?Shape.World(ChairPosition.TableX,ChairPosition.TableZ):(X,Z);  // ↳ Der Mast sitzt im gedrehten Tisch oder mittig im freien Fuß.
    internal bool ParasolHits(Site other){  // ↳ Vom freien Schirm aus auch die Hindernisse jenseits seines Sockels prüfen.
        if(other.Outline is "parasol" or "terrace"){  // ↳ Auch der Schirm eines zweiten Tischs hat seinen eigenen Mittelpunkt.
            if(!other.ChairColours.OnDeck(ChairFinish.Parasol))return false;  // ↳ Ein ins Freie gestellter Schirm zählt nur noch an seinem wirklichen Ort.
            var centre=other.ParasolCentre;double dx=X-centre.X,dz=Z-centre.Z;  // ↳ Die Lage des freien Fußes ist bereits der Mittelpunkt des Dachs.
            return dx*dx+dz*dz<4*ParasolRadius*ParasolRadius-1e-9;  // ↳ Berührungen der beiden Kreise sind zulässig.
        }  // ↳ Ende des Vergleichs zweier Schirme.
        if(other.Outline is not ("hut" or "house" or "inn" or "market" or "well" or "shed" or "stand" or "glass" or "kitchen" or "coop" or "pump" or "apple" or "wood" or "lamp" or "lantern"))return false;  // ↳ Über Stühlen, niedrigen Zäunen und Beeten darf das Dach frei auskragen.
        var (u,v)=other.Shape.Local(X,Z);  // ↳ Auch bei einer Baustelle den endgültigen gedrehten Grundriss verwenden.
        double x=Math.Max(0,Math.Abs(u)-other.Width*.5),z=Math.Max(0,Math.Abs(v)-other.Depth*.5);  // ↳ Den nächsten Punkt auf der Kante oder Ecke des Hindernisses bestimmen.
        return x*x+z*z<ParasolRadius*ParasolRadius-1e-9;  // ↳ Nur das tatsächliche Hineinragen in den Schirmkreis sperren.
    }  // ↳ Ende der Dachprüfung unabhängig von Sockel, Personen und Wegen.
}  // ↳ Die Gestaltung verändert weder Baupreis noch Grundriss.

public sealed record ChairOffer(Site Before,int Number,ChairPart Part,int Rgb,decimal Area,int Ml,decimal Price,string Reason){  // ↳ Bindet die Freigabe an den bisherigen Stand genau einer Terrasse.
    public string Target=>Number switch{ChairFinish.Parasol=>"Schirm",ChairFinish.Table=>"Tisch",1 or 2=>"Stuhl",_=>"Kübel"};  // ↳ Dieselbe Zielangabe in Vorschau, Hilfe und Zahlungsbestätigung.
    public string Material=>Part switch{ChairPart.Stoff=>"Textilfarbe",ChairPart.Gestell or ChairPart.Fuß or ChairPart.Keramik=>"Lack",_=>"Lasur"};  // ↳ Der Mast besteht wie die Sitzlatten aus Holz.
    public bool Ready=>Reason=="";  // ↳ Nur vollständig geprüfte Aufträge sind bezahlbar.
    public ParasolStyle? Style {get;init;}  // ↳ Auch bei einem einfarbigen Entwurf bleibt das gewünschte Muster für die nächste Farbwahl verfügbar.
    public int ChangedPanels {get;init;}  // ↳ Zahl der gegenüber dem aufgebauten Schirm tatsächlich andersfarbigen Bahnen.
    internal ChairFinish? Fabric {get;init;}  // ↳ Die zugehörige Oberfläche bindet auch preisgleiche Farbwechsel an die geprüfte Vorschau.
    public ChairFinish Preview=>Area<=0?Before.ChairColours:Fabric??Before.ChairColours.Change(Number,Part,Rgb,Before.Id);  // ↳ Ein rein unsichtbarer Musterwechsel verändert den aufgebauten Schirm nicht.
}  // ↳ Die Vorschau reserviert kein Geld.

public sealed partial class Valley{  // ↳ Nutzt dieselbe Kasse wie die Hauslasur.
    static readonly decimal ChairFrameArea=FrameSurface();  // ↳ Berechnet die Lackfläche einmal nach den Maßen des Gestells.
    static decimal FrameSurface(){  // ↳ Verwendet die Außenflächen aus BistroSeat ohne Füße, Verbindungsstifte und verdeckte Stirnflächen.
        static double Tube(double height,double depth,double a,double b)=>Math.PI*(a+b)*Math.Sqrt(height*height+depth*depth+(a-b)*(a-b));  // ↳ Mantel eines geraden oder verjüngten Stabs in Quadratmetern.
        double side=Tube(.421,.354,.014,.013)+Tube(.421,.355,.014,.014)+Tube(.464,.102,.014,.013)+Tube(0,.360,.015,.014);  // ↳ Zwei Beine, Lehnenträger und Sitzträger auf einer Seite.
        return Euro.Round(Decimals.From(2*side+Tube(0,.380,.010,.010)));  // ↳ Die Querstrebe zwischen den beiden Seiten zählt einmal.
    }  // ↳ Rundet erst die Gesamtfläche.
    public ChairOffer QuoteParasol(Site seat,ParasolStyle style){  // ↳ Die Kalkulation vergleicht den Entwurf mit dem gegenwärtigen Schirm dieser Terrasse.
        ChairOffer Stop(string reason)=>new(seat,ChairFinish.Parasol,ChairPart.Stoff,style?.Cloth??0,0,0,0,reason);  // ↳ Unzulässige Angebote erhalten keine verwendbare Vorlage.
        if(seat is not {Kind:"terrace",Owner:0}||By(seat.Id)!=seat)return Stop("Wähle die eigene Gartenterrasse erneut.");  // ↳ Ein abgebauter oder versetzter Schirm braucht eine neue Prüfung.
        if(seat.ChairColours.InStore(ChairFinish.Parasol))return Stop("Stelle zuerst den Schirm auf.");  // ↳ Ein eingelagerter Schirm lässt sich nicht im Hof bemustern.
        if(style is not {Valid:true})return Stop("Prüfe das Muster und beide Stofffarben.");  // ↳ Ungültige Farben und Muster vor der Berechnung abweisen.
        var current=seat.ChairColours.Style(seat.Id);int changed=0;  // ↳ Auch beim ersten Anstrich zählen die vorhandenen zehn Farben.
        for(int i=0;i<10;i++)if(current.Colour(i)!=style.Colour(i))changed++;  // ↳ Beim Tausch von Farben und Muster jede sichtbare Änderung genau einmal berechnen.
        var quote=changed==0?new ChairOffer(seat,ChairFinish.Parasol,ChairPart.Stoff,style.Cloth,0,0,0,"Diese Bahnen sind bereits so gefärbt."):  // ↳ Ohne sichtbare Änderung entfallen Kauf und Material.
            ChairCost(seat,ChairFinish.Parasol,ChairPart.Stoff,style.Cloth,.56m*changed);  // ↳ Die bisherigen 2,80 Quadratmeter für fünf Bahnen mit Volant ergeben 0,56 je Bahn.
        return quote with{Style=style,ChangedPanels=changed,Fabric=seat.ChairColours.Fabric(style,seat.Id)};  // ↳ Die Vorlage und das konkrete Ergebnis gehören zur geprüften Fläche.
    }  // ↳ Ende des unverbindlichen Stoffvergleichs.
    public Result SaveParasolTemplate(ChairOffer offer){  // ↳ Ein gespeichertes Muster ist kein Auftrag zum Färben.
        if(offer?.Style is not {Valid:true} style||QuoteParasol(offer.Before,style)!=offer)return No("Prüfe den Schirmentwurf erneut.");  // ↳ Auch ein kostenloser Entwurf benötigt ein gültiges, aktuelles Angebot.
        if(S.ParasolTemplate!=style){S.ParasolTemplate=style;Revision++;}  // ↳ Nur die Hofvorlage ersetzen, auch wenn noch Geld für den Anstrich fehlt.
        return Yes("Schirmvorlage gespeichert. Der Schirm bleibt unverändert.");  // ↳ Zum Übertragen sind ein neuer Vergleich und eine eigene Freigabe erforderlich.
    }  // ↳ Ein erneutes Speichern desselben Entwurfs lässt den Hof unverändert.
    public ChairOffer QuoteChair(Site seat,int number,ChairPart part,int rgb){  // ↳ Nur die gegenwärtige eigene Terrasse ist ein zulässiges Ziel.
        ChairOffer Stop(string reason)=>new(seat,number,part,rgb,0,0,0,reason);  // ↳ Sperrt unzulässige Vorschläge ohne Betrag.
        if(seat is not {Kind:"terrace",Owner:0}||By(seat.Id)!=seat)return Stop("Wähle die eigene Gartenterrasse erneut.");  // ↳ Sperrt abgeräumte, versetzte und fremde Objekte.
        if(seat.ChairColours.InStore(number))return Stop("Stelle dieses Stück zuerst auf.");  // ↳ Kein unsichtbarer oder überholter Anstrich.
        if(rgb is <0 or >0xffffff)return Stop("Wähle die Farbe erneut.");  // ↳ Auch unmittelbar übermittelte Farbwerte müssen gültig sein.
        if(number==ChairFinish.Parasol&&part==ChairPart.Stoff)return QuoteParasol(seat,seat.ChairColours.Style(seat.Id) with{Cloth=rgb});  // ↳ Die bisherige Farbwahl verändert ausschließlich die fünf Hauptbahnen.
        decimal area=(number,part) switch{  // ↳ Schirmflächen lassen sich weder an einem Stuhl noch mit fremder Nummer bestellen.
            (1 or 2,ChairPart.Sitzfläche)=>Euro.Round(7*2*(.474m*.056m+.474m*.022m+.056m*.022m)),  // ↳ Die sieben Sitzlatten behalten ihre bisherigen Maße.
            (1 or 2,ChairPart.Gestell)=>ChairFrameArea,  // ↳ Unveränderter Lackbedarf des Gestells.
            (ChairFinish.Table,ChairPart.Platte)=>TableArea(),  // ↳ Längs- und Schnittkanten der elf Latten gehören zur Lasur.
            (ChairFinish.Table,ChairPart.Fuß)=>1.08m,  // ↳ Lackierwert für den Sockel mit Streben.
            (ChairFinish.Grass,ChairPart.Keramik)=>.65m,  // ↳ Große Außenwand mit gerolltem Rand.
            (ChairFinish.Lilac or ChairFinish.White,ChairPart.Keramik)=>.56m,  // ↳ Die niedrigeren Hortensienkübel benötigen weniger Lack.
            (ChairFinish.Parasol,ChairPart.Mast)=>.32m,  // ↳ Verjüngter Holzmast von 2,33 m mit Radien von 24 und 20 mm, ohne Beschläge.
            _=>0  // ↳ Eine fremde Zuordnung hat keine bezahlbare Fläche.
        };  // ↳ Die Bedienprobe gleicht die Flächen mit den tatsächlich gefärbten Dreiecken ab.
        if(area==0)return Stop("Wähle das Teil an der Terrasse erneut.");  // ↳ Kein Ersatzteil bei einer unzulässigen Auswahl.
        if(seat.ChairColours.Sample(number,part,seat.Id)==rgb)return new(seat,number,part,rgb,area,0,0,"Dieser Farbton ist bereits aufgetragen.");  // ↳ Verhindert Doppelzahlungen.
        return ChairCost(seat,number,part,rgb,area);  // ↳ Alle Oberflächen nutzen dieselben Mengen-, Preis- und Kassenregeln.
    }  // ↳ Ende der Flächenauswahl für einzelne Teile.
    static decimal TableArea(){  // ↳ Alle Bretter als Quader mit der tatsächlichen Länge berechnen.
        double area=0;  // ↳ Beschläge und Tassen bleiben frei.
        for(int j=-5;j<=5;j++){  // ↳ Der Mast teilt das mittlere Brett.
            double length=j==0?.928:2*Math.Sqrt(.496*.496-j*j*.086*.086);  // ↳ Metermaß des Tischmodells.
            area+=2*(length*(.081+.03)+(j==0?2:1)*.081*.03);  // ↳ Deckflächen, Längskanten und Stirnseiten.
        }  // ↳ Erst die gesamte Fläche runden.
        return Euro.Round(Decimals.From(area));  // ↳ Gleiche Mengengrundlage für Vorschau und Ausführung.
    }  // ↳ Ohne Buchung.
    ChairOffer ChairCost(Site seat,int number,ChairPart part,int rgb,decimal area){  // ↳ Erst die gesamte wirklich zu behandelnde Fläche in Materialbedarf umrechnen.
        int ml=(int)decimal.Ceiling(area*12.5m)*10;  // ↳ 125 ml pro Quadratmeter, auf volle 10 ml aufgerundet.
        decimal price=Euro.Round(area*.85m+ml*(part is ChairPart.Gestell or ChairPart.Fuß or ChairPart.Keramik ? .008m : .004m));  // ↳ Arbeit 85 Cent je Quadratmeter, Lasur und Textilfarbe 4 € je Liter, Lack 8 €.
        string reason=Busy?"Schließe zuerst laufende Arbeiten ab.":F.Money<price?$"Es fehlen {Euro.Show(price-F.Money)}.":  // ↳ Prüft laufende Arbeit und Kasse unmittelbar vor der Freigabe.
            !Euro.Valid(F.Log.Cost+price)?"Buchungsgrenze erreicht.":"";  // ↳ Beachtet die Grenze der bestehenden Tagesabrechnung.
        return new(seat,number,part,rgb,area,ml,price,reason);  // ↳ Zeigt Menge und Endpreis auch bei gesperrtem Auftrag.
    }  // ↳ Beendet die Kalkulation.
    static string GardenKind(int number)=>ChairFinish.Kind(number);  // ↳ Die Kennung allein reicht nicht zur Zuordnung eines Stellplatzes.
    public Site FurnitureLocation(Site table,int number){  // ↳ Die Terrasse bleibt der gemeinsame Bezugspunkt für Gestaltung und Kennzeichen.
        if(ChairFinish.Piece(number)&&table.ChairColours.Garden(number) is int id&&By(id) is {Owner:0} piece&&piece.Kind==GardenKind(number))return piece;  // ↳ Den tatsächlichen Standort nur beim passenden Möbeltyp liefern.
        return table;  // ↳ Am Tisch bleibt der bisherige Zugang unverändert.
    }  // ↳ Ende der Standortabfrage.
    public (Site Table,int Number)? FurnitureOwner(int pieceId){  // ↳ Vom getroffenen Gartenstuhl zurück zur ursprünglichen Objektkarte.
        if(By(pieceId) is not {Owner:0} place||!ChairFinish.Linked(place.Kind))return null;  // ↳ Fremde und nicht zur Einrichtung gehörende Dinge aussparen.
        foreach(var table in S.Sites){  // ↳ Die Zuordnung steht nur in der zugehörigen Terrasse.
            if(table is not {Kind:"terrace",Owner:0,Chairs:{} finish})continue;  // ↳ Alle anderen Gebäude besitzen keine Stühle auf der Wiese.
            for(int number=0;number<=ChairFinish.Last;number++)  // ↳ Die Gartennummer gehört zu genau einem Stück, auch bei gleichen Kübeln.
                if(finish.Garden(number)==pieceId&&place.Kind==GardenKind(number))return (table,number);  // ↳ Gemeinsame Bindung von Suche, Bedienung und Darstellung.
        }  // ↳ Ende der Suche im Hof.
        return null;  // ↳ Eine fehlende Zuordnung darf nie zum ersten Tisch führen.
    }  // ↳ Ende der Rückwärtssuche.
    internal static bool ValidGardenFurniture(Dictionary<int,Site> sites){  // ↳ Beim Laden muss jeder Stellplatz genau einmal zu einer eigenen Terrasse gehören.
        var used=new HashSet<int>();  // ↳ Ein Standort kann keine zwei Stühle aufnehmen.
        foreach(var table in sites.Values){  // ↳ Auch bei mehreren Terrassen wird jede Verknüpfung geprüft.
            if(table.Chairs is not {} seats)continue;  // ↳ Höfe ohne gestaltete Sitzgruppe benötigen keine Zuordnung.
            for(int n=ChairFinish.Parasol;n<=ChairFinish.Last;n++){  // ↳ Schirm und beide Stühle einzeln gegen die Standortliste prüfen.
                if(seats.Garden(n) is not int id)continue;  // ↳ Ein am Tisch verbliebener Stuhl hat keinen weiteren Eintrag.
                if(seats.InStore(n)||table is not {Kind:"terrace",Owner:0}||id<=table.Id||!used.Add(id)||  // ↳ Die Kennung des Stellplatzes entsteht erst nach dem Tisch.
                   !sites.TryGetValue(id,out var piece)||piece.Kind!=GardenKind(n)||piece.Owner!=0||piece.Pivot==null||piece.BuiltDay!=table.BuiltDay)return false;  // ↳ Art, Eigentum, genaue Lage und ursprünglichen Kauftag sichern.
            }  // ↳ Ende der beiden Sitzplätze.
        }  // ↳ Ende der Zuordnungsprüfung.
        return used.Count==sites.Values.Count(b=>ChairFinish.Linked(b.Kind));  // ↳ Ein Stellplatz ohne passenden Verweis darf nicht erhalten bleiben.
    }  // ↳ Ende der Bestandsprüfung.
    public ParasolLoad ParasolWind(Site table){  // ↳ Die gespeicherte Tischkennung zum aktuellen Standort des Schirms verfolgen.
        if(table is not {Kind:"terrace",Owner:0}||By(table.Id) is not {Kind:"terrace",Owner:0} current)throw new ArgumentException("Wähle die eigene Terrasse.",nameof(table));  // ↳ Keine Messung für eine entfernte oder fremde Sitzgruppe erfinden.
        var mast=FurnitureLocation(current,ChairFinish.Parasol);  // ↳ Ein herausgestellter Schirm misst auf der Wiese statt am Tisch.
        var (x,z)=mast.ParasolCentre;  // ↳ Die Drehung des versetzten Tischmittelpunkts berücksichtigen.
        var cell=new Cell((int)Math.Floor(x),(int)Math.Floor(z));  // ↳ Auch bei negativen Koordinaten die Zelle des tatsächlichen Masts nutzen.
        float height=Site.CanopyHeight+(mast.Kind=="terrace"?Site.ParasolDeck:0);  // ↳ Die Böe an der Spitze über dem Gelände messen, am Tisch einschließlich Pflaster.
        var air=Climate.WindAt(cell,Airflow,mast.Id,height:height);  // ↳ Den aktuellen Wind ohne Windschutz durch das eigene Dach abfragen.
        return ParasolLoad.At(air.Gust,current.ChairColours.Folded);  // ↳ Für die Kräfte zählt die gegenwärtige Stellung.
    }  // ↳ Ende des örtlichen Windvergleichs.
    public string? CupBlock(Site table,bool teal,CupSpot spot){  // ↳ Die Farbe bezeichnet unveränderlich ein Stück, unabhängig von der Seite.
        if(table is not {Kind:"terrace",Owner:0}||!ReferenceEquals(By(table.Id),table)||spot==null)return "Wähle die Tasse erneut.";  // ↳ Veraltete Tischkarten und fremde Stücke sperren.
        if(table.ChairColours.InStore(ChairFinish.Table))return "Stelle zuerst den Tisch auf.";  // ↳ Im Lager gibt es keine erreichbare Platte.
        if(Busy||FarmClosed)return "Beende zuerst die laufende Arbeit auf deinem Hof.";  // ↳ Auch eine bereits bestätigte Vasenlieferung bleibt ungestört.
        var layout=table.ChairColours.WithCup(teal,spot);  // ↳ Die ungewählte Tasse behält ihre Lage.
        if(layout==table.ChairColours)return "Die Tasse steht schon so.";  // ↳ Keine doppelte Bestätigung.
        if(layout.CupIssue() is {} problem)return problem;  // ↳ Rand, Mastring und andere Tasse vor den Blumen prüfen.
        return S.Bouquet is {} b&&b.Terrace==table.Id&&(b.Spot??VaseSpot.Original).Obstacle(layout)!=null?"Rücke die Tasse von der Vase weg.":null;  // ↳ Ein leerer Tisch reserviert keinen unbelegten Platz.
    }  // ↳ Ende der Tassenprüfung.
    public Result MoveCup(Site table,bool teal,CupSpot spot){  // ↳ Nur vorhandenes Geschirr auf der eigenen Platte kostenfrei umstellen.
        if(CupBlock(table,teal,spot) is {} issue)return No(issue);  // ↳ Jede Freigabe unmittelbar vor der Änderung prüfen.
        UpdateChairs(table,table.ChairColours.WithCup(teal,spot));return Yes("Tasse mit Untertasse umgestellt.");  // ↳ Keine neuen Möbel und kein Geldtransfer.
    }  // ↳ Ende der bestätigten Stellung.
    public Result FoldParasol(Site table,bool folded){  // ↳ Den vorhandenen Schirm unmittelbar und ohne Kauf bedienen.
        if(table is not {Kind:"terrace",Owner:0}||!ReferenceEquals(By(table.Id),table))return No("Wähle deine Terrasse erneut.");  // ↳ Die Freigabe gilt nur für die angezeigte Einrichtung.
        var finish=table.ChairColours;  // ↳ Standort, Farben und Sitze bleiben beim Wechsel erhalten.
        if(finish.InStore(ChairFinish.Parasol))return No("Stelle zuerst den Schirm auf.");  // ↳ Beim Auslagern bleibt die letzte Öffnung erhalten.
        if(finish.Folded==folded)return No(folded?"Der Schirm ist schon geschlossen.":"Der Schirm ist schon offen.");  // ↳ Wiederholte Eingaben verändern weder Karte noch Klima.
        if(folded&&VaseFoldBlock(table,finish with{Folded=true}) is {} vase)return No(vase);  // ↳ Auch über den direkten Schirmbefehl darf die Vase nicht verdrängt werden.
        UpdateChairs(table,finish with{Folded=folded},true);  // ↳ Die erneuerte Karte verwirft veraltete Licht- und Windwerte und erhöht die Revision.
        return Yes(folded?"Schirm geschlossen. Der Platz zum Öffnen bleibt frei.":"Schirm geöffnet.");  // ↳ Das volle Dach bleibt auch geschlossen bei jeder Platzprüfung reserviert.
    }  // ↳ Ende des manuellen Wechsels ohne Auftrag und Buchung.
    string? FurnitureBlock(Site table,int number){  // ↳ Einlagern, Aufstellen und Umzug prüfen denselben Besitz und dieselbe Belegung.
        if(table is not {Kind:"terrace",Owner:0}||!ReferenceEquals(By(table.Id),table))return "Wähle deine Terrasse erneut.";  // ↳ Alte und fremde Karten verwerfen.
        if(!ChairFinish.Piece(number))return "Wähle ein Stück deiner Terrasse.";  // ↳ Eine Terrasse lässt sich hier nicht einlagern.
        if(number is 1 or 2&&OccupiedChair(table)==number)return "Beende zuerst die Pause auf diesem Stuhl.";  // ↳ Auch der Weg zum Platz belegt den Sitz.
        if(Busy&&(Helper.Jobs.Count!=0||Player.Jobs is not [{Tool:"sit"}]))return "Schließe zuerst die laufenden Arbeiten ab.";  // ↳ Wege und aktive Arbeiten schützen.
        if(table.ChairColours.Garden(number) is int id&&(FurnitureOwner(id) is not {} owner||!ReferenceEquals(owner.Table,table)||owner.Number!=number))return "Prüfe die Zuordnung zur Terrasse.";  // ↳ Keine fremde Garteninstanz entfernen.
        return null;  // ↳ Aufstellung und Einlagerung haben noch eigene Bedingungen.
    }
    public string? StoreFurnitureBlock(Site table,int number){  // ↳ Sperrgrund für Karte und Ausführung.
        if(FurnitureBlock(table,number) is {} block)return block;  // ↳ Bei veralteter Auswahl keine Standortänderung.
        if(table.ChairColours.InStore(number))return "Dieses Stück ist schon eingelagert.";  // ↳ Doppelbetätigung schützen.
        return number==ChairFinish.Table&&HoldsVase(table.Id)?VaseInUse:null;  // ↳ Eine Vase braucht ihren wirklichen Stellplatz.
    }
    public Result StoreFurniture(Site table,int number){  // ↳ Das Stück bleibt Teil des bezahlten Terrassensatzes.
        if(StoreFurnitureBlock(table,number) is {} block)return No(block);  // ↳ Unmittelbar vor dem Umstellen noch einmal prüfen.
        var finish=table.ChairColours;  // ↳ Name, Markierung und Farben bleiben am Eigentümer.
        if(finish.Garden(number) is int id)S.Sites.Remove(By(id)!);  // ↳ Nur der belegte Gartenplatz wird frei.
        UpdateChairs(table,finish.WithGarden(number,null) with{Stored=(byte)(finish.Stored|(1<<number))},true);  // ↳ Wege, Schatten und Suche aktualisieren.
        return Yes("Eingelagert. Über die Hofsuche wieder aufstellen.");  // ↳ Die Suche führt zur selben Karte.
    }
    public Result SurveyGardenFurniture(Site table,int number,Site? target){  // ↳ Prüft einen Standortwechsel ohne Reservierung, Kauf oder Materialverbrauch.
        if(FurnitureBlock(table,number) is {} block)return No(block);  // ↳ Identische Regeln für Quelle und Arbeitszustand.
        bool parasol=number==ChairFinish.Parasol;  // ↳ Nur das Schirmdach kann über den Platz hinausragen.
        int? current=table.ChairColours.Garden(number);  // ↳ Ein eingelagertes Stück belegt keine Fläche.
        if(target==null){  // ↳ Die Rückgabe stellt den Stuhl ohne Kauf am bisherigen Tischplatz auf.
            if(table.ChairColours.OnDeck(number))return No(number>=ChairFinish.Table?"Dieses Stück steht schon auf der Terrasse.":parasol?"Der Schirm steht bereits am Tisch.":"Der Stuhl steht bereits am Tisch.");  // ↳ Keine doppelte Rückgabe zulassen.
            var restored=table.ChairColours.Place(number,null);  // ↳ Die gespeicherte Tischpose und die übrige Einrichtung bleiben erhalten.
            if(parasol){  // ↳ Beim Zurückstellen gilt wieder die gedrehte Tischmitte.
                var home=table with{Chairs=restored};  // ↳ Den bisher freien Platz am Tisch vor der Übernahme prüfen.
                if(S.Sites.Any(x=>x.Kind=="parasol"&&x.Id!=current&&x.ParasolHits(home)))return No("Ein anderer Schirm ragt über den Tisch. Versetze ihn zuerst.");  // ↳ Das bisherige eigene Dach verschwindet beim Umsetzen.
            }  // ↳ Ende der Rückkehrprüfung.
            if((parasol||number==ChairFinish.Table)&&VaseFoldBlock(table,restored) is {} vase)return No(vase);  // ↳ Tisch und gefalteter Schirm dürfen sich beim Zurückstellen nicht über der Vase treffen.
            if(ChairDeck.Block(table,restored) is {} reason)return No(reason);  // ↳ Auch nach einer Drehung der Terrasse den Antritt prüfen.
            return Yes(number>=ChairFinish.Table?"Zurück auf die Terrasse":"Zurück an den Tisch");  // ↳ Die Terrasse hält die ursprüngliche Grundfläche frei.
        }  // ↳ Ende der Rückgabeprüfung.
        if(target.Kind!=GardenKind(number)||target is not {Id:0,Owner:0,Pivot:not null,Dir:>=0 and <=3,BuiltDay:0}||!target.At.Inside||!target.ValidBays)  // ↳ Nur die Lage des ausgewählten Teils darf sich ändern.
            return No("Wähle einen freien Standort für dieses Stück.");  // ↳ Geliehene Kennungen oder ein anderer Typ sind keine gültigen Entwürfe.
        if(current==null&&(S.Sites.Count>=Cell.Count||F.Next<=table.Id||F.Next>=999_999_999||By(F.Next)!=null))return No("Kein weiterer Stellplatz verfügbar.");  // ↳ Nur das erste Herausstellen benötigt eine neue Kennung.
        var piece=target with{Id=current??F.Next,BuiltDay=table.BuiltDay};  // ↳ Beim Versetzen bleibt die bisherige Kennung erhalten.
        if(current!=null&&By(piece.Id)==piece)return No("Dieses Stück steht bereits hier.");  // ↳ Ein identischer Auftrag ändert den Hof nicht.
        return SurveyGround(piece,current??0,true,false,out _,table.Id);  // ↳ Nur das eigene Dach am Tisch fällt beim Herausstellen weg, das Pflaster bleibt belegt.
    }  // ↳ Ende der Standortvorschau.
    public Result PlaceGardenFurniture(Site table,int number,Site? target){  // ↳ Die Freigabe prüft noch einmal die aktuelle Terrasse und die Belegung.
        var check=SurveyGardenFurniture(table,number,target);if(!check.Ok)return check;  // ↳ Vor dieser Entscheidung bleiben alle Standorte unverändert.
        int? old=table.ChairColours.Garden(number),next=null;  // ↳ Ein Wechsel innerhalb der Wiese benötigt keine zweite Kennung.
        if(target==null){if(old is int id)S.Sites.Remove(By(id)!);}  // ↳ Nur den Außenstandort entfernen, niemals das gekaufte Möbel oder sein Kennzeichen.
        else{  // ↳ Das Herausstellen und das Verschieben teilen dieselbe Platzierung.
            next=old??F.Next++;  // ↳ Nur ein neuer Stellplatz verbraucht eine freie Kennung.
            var piece=target with{Id=next.Value,BuiltDay=table.BuiltDay};  // ↳ Das Alter gehört weiterhin zum Kauf der Sitzgruppe.
            if(old==null)S.Sites.Add(piece);else S.Sites[S.Sites.IndexOf(By(old.Value)!)]=piece;  // ↳ Verschieben ersetzt genau den bisherigen Eintrag.
        }  // ↳ Ende des Standortwechsels.
        UpdateChairs(table,table.ChairColours.Place(number,next),true);  // ↳ Erst mit vollständiger Zuordnung die Wege und die Hofansicht erneuern.
        if(number>=ChairFinish.Table)return Yes(Spec.All[GardenKind(number)].Name+(target==null?" steht wieder auf der Terrasse.":" steht im Garten."));  // ↳ Die Platzierung erzeugt keinen Kauf.
        if(number==ChairFinish.Parasol)return Yes(target==null?"Der Schirm steht wieder am Tisch.":"Der Schirm steht im Garten.");  // ↳ Beim Standortwechsel fallen keine neuen Kosten an.
        return Yes(target==null?"Der Stuhl steht wieder am Tisch.":"Der Stuhl steht im Garten.");  // ↳ Keine Buchung und kein neues Möbel.
    }  // ↳ Ende des kostenlosen Umstellens.
    public string? PauseChairBlock(Site seat){  // ↳ Prüft die konkrete Terrasse für Anzeige und Bestätigung.
        if(seat is not {Kind:"terrace",Owner:0}||By(seat.Id)!=seat)return "Wähle die eigene Gartenterrasse erneut.";  // ↳ Weist fremde und inzwischen veränderte Ziele ab.
        return Player.Jobs.Any(j=>j.Tool=="sit"&&j.Id==seat.Id)?"Beende zuerst die Pause an diesem Tisch.":null;  // ↳ Der Platz steht schon während des Hinwegs fest.
    }  // ↳ Die andere Terrasse bleibt unabhängig wählbar.
    public Result SetPauseChair(Site seat,int number){  // ↳ Wählt nur den Platz für die nächste Pause und startet keinen Weg.
        if(PauseChairBlock(seat) is {} reason)return No(reason);  // ↳ Prüft die Belegung auch nach einem Menüwechsel.
        if(number is not (1 or 2))return No("Klicke auf einen Stuhl.");  // ↳ Schirm und unbekannte Stühle sind keine Sitzplätze.
        if(seat.ChairColours.InStore(number))return No("Stelle diesen Stuhl zuerst auf.");  // ↳ Der Pausenplatz muss existieren.
        var next=seat.ChairColours with{SecondChair=number==2?true:null};  // ↳ Der erste Platz benötigt keinen Eintrag im Spielstand.
        if(next!=seat.ChairColours)UpdateChairs(seat,next);  // ↳ Eine wiederholte Auswahl verändert den Hof nicht.
        return Yes("Dieser Stuhl ist jetzt dein Pausenplatz.");  // ↳ Bestätigt die Wahl ohne Material und Kosten.
    }  // ↳ Der reguläre Pausenauftrag prüft weiterhin Wetter und Zugang.
    void UpdateChairs(Site seat,ChairFinish next,bool rebuild=false){  // ↳ Nur das Aufstellen im Garten oder die Rückkehr verändert die Wege.
        S.Sites[S.Sites.IndexOf(seat)]=seat with{Chairs=next==ChairFinish.Original?null:next};  // ↳ Behält Kennung, Ausrichtung, Zugänge und Vase.
        if(rebuild)Rebuild();else Revision++;  // ↳ Die vollständige Änderung wird genau einmal für die Ansicht sichtbar.
    }  // ↳ Der unveränderte Ausgangszustand bleibt ohne Zusatzdaten.
    public Result ApplyChair(ChairOffer offer){  // ↳ Prüft die Freigabe unmittelbar vor der einzigen Zahlung.
        if(offer==null)return No("Prüfe den Anstrich erneut.");  // ↳ Ohne Angebot gibt es keine Freigabe.
        var q=offer.Style is {} style?QuoteParasol(offer.Before,style):QuoteChair(offer.Before,offer.Number,offer.Part,offer.Rgb);  // ↳ Vor der Buchung auch Muster, Kontrast und jede einzelne Bahn erneut prüfen.
        if(!q.Ready)return No(q.Reason);  // ↳ Auch ein wiederholter Auftrag scheitert vor der Buchung.
        if(q!=offer)return No("Prüfe den Anstrich erneut.");  // ↳ Weist veränderte Preise oder Mengen zurück.
        var next=q.Preview;  // ↳ Übernimmt genau die sichtbare Farbe.
        Pay("Instandhaltung",q.Price,q.Part switch{ChairPart.Gestell or ChairPart.Fuß or ChairPart.Keramik=>"lack",ChairPart.Stoff=>"textilfarbe",_=>"lasur"},site:q.Before.Id);  // ↳ Der Dienst enthält das Material ohne Lagerbewegung.
        UpdateChairs(q.Before,next);  // ↳ Die Farbe ändert keinen Pausenplatz.
        return Yes($"{q.Target} · {q.Part} #{q.Rgb:X6} · −{Euro.Show(q.Price)}");  // ↳ Bestätigt den tatsächlich abgerechneten Teil.
    }  // ↳ Schließt die Einzelzahlung ab.
}  // ↳ Farbauftrag und Pausenplatz bleiben voneinander unabhängig.
