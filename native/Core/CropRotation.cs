namespace Bloom;  // ↳ Ordnet die Fruchtfolgeregeln dem Kern zu.

// Fruchtfolge mit Kohlpause (BP-040.04, BP-040.05). Kohlhernie überdauert im Boden. Räumt ein Kreuzblütler mit langer
// Standzeit ein Beet, beginnt dort eine Kohlpause von einem Spieljahr (vier Jahreszeiten der eingestellten Länge).
// Kohl der Gattung Brassica (Grünkohl, Kohlrabi, Brokkoli, Romanesco) aus einer Aussaat in dieser Pause verliert eine
// Gütestufe. Ölrettich ist selbst ein Wirt: Seine Räumung lässt die Pause neu beginnen. Phacelia und alle anderen
// Familien lassen eine laufende Pause weiterlaufen. Radieschen stehen nur zwei Tage und zählen nicht.
// Der Fruchtwechsel (+1 nach einer anderen Familie) bleibt eine reine Vorfruchtregel in Cultivation.cs.
public sealed partial class Game  // ↳ Ergänzt die Spielregeln des Kerns um die Kohlpause.
{  // ↳ Beginn der Fruchtfolgeregeln
    public const string Crucifers="Kreuzblütler";  // ↳ Familienname der Kreuzblütler im Katalog.
    public const int LongestYear=4*28;  // ↳ Längstes Spieljahr bei 28 Tagen je Jahreszeit, Obergrenze gespeicherter Pausen.
    // Gattung Brassica: Grünkohl, Kohlrabi, Brokkoli und Romanesco sind Kohl im Sinn der Pause.
    public static bool Cabbage(Good g)=>g.Family==Crucifers&&g.Latin.StartsWith("Brassica ",StringComparison.Ordinal);  // ↳ Erkennt Kohl an der Familie und der Gattung im lateinischen Namen.
    // Standzeit von der Aussaat bis zur letzten regulären Ernte in Wachstumstagen.
    public static int Standing(Good g)=>g.Days+g.Regrow*Math.Max(0,g.Cycles-1);  // ↳ Zählt die Tage bis zur ersten Ernte und jeden weiteren Austrieb.
    // Wirt der Kohlhernie: ein Kreuzblütler, der mindestens drei Tage steht. Radieschen (zwei Tage) bleiben ausgenommen.
    public static bool Clubroot(Good g)=>g.Family==Crucifers&&Standing(g)>=3;  // ↳ Nur lange stehende Kreuzblütler reichern den Erreger an.
    public bool Cabbage(string crop)=>crop!=""&&Book.Goods.TryGetValue(crop,out var g)&&Cabbage(g);  // ↳ Kohlprüfung über den Katalog dieses Hofs.
    public bool Clubroot(string crop)=>crop!=""&&Book.Goods.TryGetValue(crop,out var g)&&Clubroot(g);  // ↳ Wirtsprüfung über den Katalog dieses Hofs.
    public int CabbageYear=>4*S.Options.Length;  // ↳ Ein Spieljahr in Tagen, passend zur gewählten Länge der Jahreszeiten.
    // Offene Tage der Kohlpause für eine Aussaat heute. Null, wenn auf dem Beet nie ein Wirt geräumt wurde.
    public int PauseLeft(Tile t)=>t.CruciferDay<=0?0:Math.Max(0,t.CruciferDay+CabbageYear-S.Day);  // ↳ Rechnet vom Räumungstag ein Spieljahr weiter.
    // Was eine Aussaat heute auf dem Beet als Kohlpause mitbekäme. Nur Kohl trägt die Pause.
    public int SownPause(Tile t,string crop)=>Cabbage(crop)?PauseLeft(t):0;  // ↳ Andere Kulturen bleiben ohne Abzug.
    // Gütestufen, die die Kohlpause der wachsenden Kultur kostet.
    public int CabbagePenalty(Tile t)=>t.Crop!=""&&t.CabbagePause>0?1:0;  // ↳ Eine Stufe, solange die in der Pause gesäte Kohlkultur steht.
    // Vor jeder endgültigen Räumung aufrufen, solange t.Crop noch die geräumte Kultur nennt.
    public void Vacate(Tile t){  // ↳ Hält Räumungstag und Ende der Kohlpause fest.
        if(Clubroot(t.Crop))t.CruciferDay=S.Day;  // ↳ Ein geräumter Wirt lässt die Pause heute neu beginnen.
        t.CabbagePause=0;  // ↳ Die Pause der geräumten Kultur endet mit ihr.
    }  // ↳ Ende von Vacate
    // Nächstes freies Beet, auf dem Kohl heute ohne Pause stünde. Null, wenn es keines gibt.
    public Tile? PauseFree(Tile t)=>S.Tiles.Where(o=>o!=t&&o.Bed&&o.Crop==""&&PauseLeft(o)==0)  // ↳ Sucht unter den freien Beeten des Hofs.
        .OrderBy(o=>(o.Pos-t.Pos).Size).ThenBy(o=>o.Id).FirstOrDefault();  // ↳ Wählt das nächstgelegene, bei Gleichstand die kleinere Nummer.
    public static string PauseDays(int n)=>n==1?"1 Tag":$"{n} Tage";  // ↳ Schreibt die Restdauer in Einzahl oder Mehrzahl.
    // Hinweis zur Kohlpause im Saatplan, bevor gesät wird. Leer, wenn die Wahl die Pause weder trifft noch verändert.
    public string PauseAdvice(Tile t,string crop){  // ↳ Liefert den Pausenhinweis für Beet und gewählte Kultur.
        if(!Book.Goods.TryGetValue(crop,out var g))return "";  // ↳ Unbekannte Kulturen erhalten keinen Hinweis.
        bool growing=Clubroot(t.Crop);  // ↳ Ein wachsender Wirt beginnt die Pause erst bei seiner Räumung.
        int left=growing?CabbageYear:PauseLeft(t);  // ↳ Offene Tage der Pause für die nächste Aussaat.
        string span=growing?"ein Jahr ab Räumung":"noch "+PauseDays(left);  // ↳ Beschreibt den Zeitraum der Pause.
        if(Cabbage(g)){  // ↳ Kohl auf diesem Beet.
            if(left<=0)return "";  // ↳ Ohne laufende Pause gilt nur der übliche Rat.
            var free=PauseFree(t);  // ↳ Freies Beet ohne Pause zum Tauschen.
            return $"Kohlpause {span}"+(free!=null?$"  ·  Beet {free.Id} ohne Pause":"");  // ↳ Nennt Restdauer und Ausweichbeet.
        }  // ↳ Ende von Bedingung Cabbage(g)
        if(Clubroot(g))return left>0?"Kreuzblütler: Kohlpause beginnt nach Räumung neu":"Kreuzblütler: danach ein Jahr Kohlpause";  // ↳ Ölrettich verschiebt den Beginn der Pause auf seine Räumung.
        return left>0?$"Kohlpause läuft weiter, {span}":"";  // ↳ Phacelia und andere Familien lassen die Pause weiterlaufen.
    }  // ↳ Ende von PauseAdvice
    // Gemeinsame Prüfung für Kern- und Talspielstände: Tage im gültigen Bereich, Pause nur an wachsendem Kohl.
    public static bool ValidRotation(Tile t,Catalog book,int day)=>t.CruciferDay>=0&&t.CruciferDay<=day&&  // ↳ Der Räumungstag liegt nicht in der Zukunft.
        t.CabbagePause is >=0 and <=LongestYear&&(t.Bed||t.CruciferDay==0&&t.CabbagePause==0)&&  // ↳ Nur Beete tragen eine Pause, höchstens ein Spieljahr lang.
        (t.CabbagePause==0||book.Goods.TryGetValue(t.Crop,out var g)&&book.Crop(t.Crop)&&Cabbage(g));  // ↳ Eine offene Pause gehört zu wachsendem Kohl.
}  // ↳ Ende der Fruchtfolgeregeln
