using Bloom;  // ↳ Beträge in der Hofwährung.
using Godot;  // ↳ Zeiger, Tasten und Zeichnen.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Einrichten im Hausbau (BP-021.28 Aufstellen, Drehen, Umsetzen; BP-021.36 Katalog): Reiter „Einrichten“ neben „Bauen“ im selben Fenster.
// Stücke kommen aus TalCore/Einrichtung.psv, Regeln aus HousePlan.Fits, Preise aus HousePlan.Bill. Alles bleibt Entwurf, bis „Einrichten“
// oder „Umbauen“ den Kostenvoranschlag des Kerns bestätigt (Valley.BuildHome). Das 3D-Modell entsteht in FurnitureModel.cs.
// Wege hinein: Reiter im Hausbau, „Einrichten“ am Eigenheim, Hofsuche „Einrichten“ und Hilfe F1 „hausbau“.
// Bedienung: Geschoss wählen, Stück in der Liste wählen, Farbe wählen, auf der Karte klicken. R dreht, Umschalt hält ein neues Stück für weitere,
// Entf lagert das gewählte Stück ein, Esc und Rechtsklick legen ab oder heben die Wahl auf. Möbellager (BP-021.37): letzter
// Eintrag der Gruppenliste, ein Klick nimmt ein eingelagertes Stück in die Hand, „Verkaufen“ gibt es zum halben Katalogpreis zurück.

public partial class Main  // ↳ Zustand und Eingaben des Einrichtens.
{  // ↳ Beginn des Einrichtens.
    internal bool HouseFurnish;  // ↳ Reiter „Einrichten“ im Hausbau ist offen.
    internal string FurnishQuery="";  // ↳ Suchwörter der Liste.
    internal int FurnishGroup,FurnishRoom,FurnishUse,FurnishOrder,FurnishPage;  // ↳ Filter als Stelle in ihrer Liste plus eins, Sortierung und Seite.
    internal string? FurnishHeld;  // ↳ Stück aus dem Katalog in der Hand als „stück.farbe“, null ohne.
    internal int FurnishFacing;  // ↳ Richtung des gehaltenen oder umgesetzten Stücks: 0 Süd, 1 Ost, 2 Nord, 3 West.
    internal int FurnishMoving,FurnishPick;  // ↳ Kennung des umgesetzten und des gewählten Stücks, 0 ohne.
    internal string? FurnishNaming;  // ↳ Name im Eingabefeld, null ohne offene Eingabe.
    (string Key,FurniturePiece[] List)? furnishList;  // ↳ Letzte Trefferliste und ihre Filter.
    (string Key,HousePlan Plan,string Reason)? furnishTry;  // ↳ Letzte Probe des gehaltenen Stücks.

    internal static int FurnishStore=>FurnitureCatalog.Groups.Length+1;  // ↳ Letzter Eintrag der Gruppenliste zeigt das Möbellager (BP-021.37).
    internal bool FurnishStoring=>FurnishGroup==FurnishStore;  // ↳ Die Liste zeigt eingelagerte Stücke statt des Katalogs.
    internal FurniturePiece[] FurnishList{get{  // ↳ Treffer nach Suche, Filtern und Sortierung, im Möbellager über alle Gruppen.
        int group=FurnishStoring?0:FurnishGroup;string key=$"{FurnishQuery}|{group}|{FurnishRoom}|{FurnishUse}|{FurnishOrder}";  // ↳ Alles, wovon die Liste abhängt.
        if(furnishList is {} last&&last.Key==key)return last.List;  // ↳ Gleiche Filter, gleiche Liste.
        var hits=FurnitureCatalog.Search(FurnishQuery,group,FurnishRoom,FurnishUse,FurnishOrder);furnishList=(key,hits);return hits;  // ↳ Neu nur bei geänderten Filtern.
    }}  // ↳ Ende von FurnishList
    internal HouseItem[] FurnishStock{get{  // ↳ Eingelagerte Stücke nach denselben Suchwörtern, Filtern und derselben Sortierung wie der Katalog.
        var rank=FurnishList.Select((p,i)=>(p.Id,i)).ToDictionary(x=>x.Id,x=>x.i);  // ↳ Stelle jedes passenden Stücks in der Trefferliste.
        return HouseDraft.Storage.Where(i=>rank.ContainsKey(i.Kind.Id)).OrderBy(i=>rank[i.Kind.Id]).ThenBy(i=>i.Id).ToArray();  // ↳ Gleiche Stücke nach Kennung.
    }}  // ↳ Ende von FurnishStock
    internal HouseItem? FurnishHand=>FurnishMoving>0?HouseDraft.Owned(FurnishMoving):FurnishHeld is {} code?new HouseItem(0,code,0,0,FurnishFacing):null;  // ↳ Was gerade am Zeiger hängt, auch ein Stück aus dem Lager.
    internal bool FurnishHigh=>FurnishHand?.Kind.Mount is FurnitureMount.Wall or FurnitureMount.Window or FurnitureMount.Ceiling;  // ↳ Hängendes braucht hohe Wände in der Vorschau.
    internal HouseItem? FurnishTarget{get{  // ↳ Lage des Stücks am Zeiger, null ohne Ziel.
        if(FurnishHand is not {} hand)return null;  // ↳ Nichts in der Hand.
        var kind=hand.Kind;  // ↳ Katalogeintrag.
        if(kind.Hangs){if(HouseAim is not {} side)return null;var (at,facing)=HousePlan.OnWall(side);return hand with{X=at.X,Z=at.Z,Facing=facing,Level=HouseLevel};}  // ↳ Wand- und Fensterstücke an der gezielten Wandseite des gewählten Geschosses.
        if(HouseCell is not {} c)return null;  // ↳ Kein Boden unter dem Zeiger.
        int wide=FurnishFacing%2==0?kind.Width:kind.Depth,deep=FurnishFacing%2==0?kind.Depth:kind.Width;  // ↳ Ausdehnung nach der Drehung.
        return hand with{X=c.X-(wide-1)/2,Z=c.Z-(deep-1)/2,Facing=FurnishFacing,Level=HouseLevel};  // ↳ Zeiger in der Mitte der Standfläche, im gewählten Geschoss (BP-021.31).
    }}  // ↳ Ende von FurnishTarget
    internal (HousePlan Plan,string Reason) FurnishTry{get{  // ↳ Entwurf mit dem Stück am Ziel, sonst der Grund des Kerns.
        if(FurnishTarget is not {} t)return (HouseDraft,"");  // ↳ Ohne Ziel bleibt der Entwurf.
        string key=HouseDraft.Signature+"#"+t;  // ↳ Entwurf und Ziel.
        if(furnishTry is {} last&&last.Key==key)return (last.Plan,last.Reason);  // ↳ Gleiche Probe wie im letzten Bild.
        var plan=FurnishMoving>0?HouseDraft.Moved(FurnishMoving,t.At,t.Facing,out string why,t.Level):HouseDraft.WithItem(t.Piece,t.At,t.Facing,out why,t.Level);  // ↳ Probe über den Kern, ein umgesetztes Stück zieht ins gewählte Geschoss.
        furnishTry=(key,plan,why);return (plan,why);  // ↳ Für die nächsten Bilder merken.
    }}  // ↳ Ende von FurnishTry
    HousePlan FurnishShown=>FurnishTarget!=null&&FurnishTry is {Reason:""} fit?fit.Plan:HouseDraft;  // ↳ Die Welt zeigt das Stück am Ziel, solange es dort passt.

    internal void OpenFurnish(){Open(HouseTool);SetFurnish(true);}  // ↳ Hausbau direkt im Reiter „Einrichten“.
    internal void OpenFurnishStore(){OpenFurnish();FurnishGroup=FurnishStore;FurnishPage=0;}  // ↳ Reiter „Einrichten“ mit der Liste des Möbellagers (BP-021.37).
    internal void SetFurnish(bool on){HouseFurnish=on;HouseLiving=false;DropFurnish();HouseFrom=null;HouseCellFrom=null;}  // ↳ Wechselt zwischen „Bauen“ und „Einrichten“, verlässt „Wohnen“ und legt Gehaltenes ab.
    internal void DropFurnish(){FurnishHeld=null;FurnishMoving=0;FurnishPick=0;FurnishNaming=null;furnishTry=null;}  // ↳ Hand leeren und Wahl aufheben.
    internal void FilterFurnish(Action change){change();FurnishPage=0;}  // ↳ Jeder neue Filter beginnt auf der ersten Seite.
    internal void TakeStored(HouseItem item){FurnishMoving=item.Id;FurnishFacing=item.Facing;FurnishHeld=null;FurnishPick=0;FurnishNaming=null;}  // ↳ Stück aus dem Möbellager folgt dem Zeiger wie beim Umsetzen.
    internal void TakePiece(FurniturePiece p){  // ↳ Nimmt ein Stück aus der Liste, eine schon gewählte Farbe desselben Stücks bleibt.
        string shade=FurnishHeld is {} held&&held.StartsWith(p.Id+".",StringComparison.Ordinal)?held[(p.Id.Length+1)..]:p.Shades[0].Id;  // ↳ Gleiches Stück, gleiche Farbe.
        FurnishHeld=p.Id+"."+shade;FurnishMoving=0;FurnishPick=0;FurnishNaming=null;  // ↳ Neues Stück in der Hand, keine Wahl daneben.
    }  // ↳ Ende von TakePiece
    internal void ShadeHeld(string shade){if(FurnishHeld is {} held)FurnishHeld=held[..(held.IndexOf('.')+1)]+shade;}  // ↳ Andere Farbe für das gehaltene Stück.
    void FurnishStep(HousePlan next,string why){if(why!=""){Tell(why);NoteFailed=true;return;}EditHouse(next);}  // ↳ Schritt mit Rücknahme oder Grund im Statusbereich.
    internal void TurnFurnish(){  // ↳ R dreht das gehaltene oder das gewählte Stück um eine Vierteldrehung.
        if(FurnishHand!=null){FurnishFacing=(FurnishFacing+1)%4;return;}  // ↳ Am Zeiger dreht nur die Vorschau.
        if(FurnishPick>0)FurnishStep(HouseDraft.Turned(FurnishPick,out string why),why);  // ↳ Aufgestelltes Stück dreht sich am Platz.
    }  // ↳ Ende von TurnFurnish
    internal void MoveFurnish(){if(HouseDraft.Item(FurnishPick) is {} item){FurnishMoving=item.Id;FurnishFacing=item.Facing;FurnishHeld=null;FurnishNaming=null;}}  // ↳ Umsetzen: Das Stück folgt dem Zeiger bis zum nächsten Klick.
    internal void StowFurnish(){  // ↳ Einlagern: Das gewählte Stück kommt samt Ablagestücken kostenlos ins Möbellager (BP-021.37).
        if(FurnishPick==0)return;  // ↳ Nichts gewählt.
        var next=HouseDraft.Stowed(FurnishPick,out string why);if(why!=""){Tell(why);NoteFailed=true;return;}  // ↳ Grund des Kerns im Statusbereich.
        EditHouse(next);FurnishPick=0;FurnishNaming=null;Tell("Im Möbellager. Die Gruppe „Möbellager“ zeigt es wieder.");  // ↳ Nennt den Rückweg.
    }  // ↳ Ende von StowFurnish
    internal void SellFurnish(){  // ↳ Verkaufen: Das gewählte oder aus dem Lager gehaltene Stück verlässt den Entwurf, der Rückkauf folgt beim Bestätigen.
        int id=FurnishPick>0?FurnishPick:FurnishMoving;if(HouseDraft.Owned(id) is not {} item)return;  // ↳ Stück im Haus oder im Lager.
        EditHouse(HouseDraft.WithoutItem(id));FurnishPick=0;FurnishMoving=0;FurnishNaming=null;  // ↳ Ablagestücke kommen ins Lager, Strg + Z holt alles zurück.
        Tell($"{item.Label} verkauft für {Euro.Show(FurnitureCatalog.Resale(item.Kind))}. Gebucht wird beim Bestätigen.");  // ↳ Nennt den Rückkauf vor der Buchung.
    }  // ↳ Ende von SellFurnish
    internal void RecolourFurnish(string shade){if(FurnishPick>0)FurnishStep(HouseDraft.Recoloured(FurnishPick,shade,out string why),why);}  // ↳ Andere Farbe für ein aufgestelltes Stück.
    internal void NameFurnish(){  // ↳ Übernimmt den eingegebenen Namen, ein leeres Feld gibt den Katalognamen zurück.
        if(FurnishPick==0||FurnishNaming is not {} name)return;  // ↳ Keine offene Eingabe.
        var next=HouseDraft.Renamed(FurnishPick,name,out string why);if(why!=""){Tell(why);NoteFailed=true;return;}  // ↳ Gleiche Regeln wie Kennzeichen.
        EditHouse(next);FurnishNaming=null;Ui.DismissEdit();  // ↳ Name im Entwurf, Feld schließen.
    }  // ↳ Ende von NameFurnish
    internal void VisitFurnish(){if(FurnishPick>0)Act(V.VisitPiece(FurnishPick),true);}  // ↳ Hingehen als gewöhnlicher Gehauftrag zur Bedienseite.
    internal bool CancelFurnish(){  // ↳ Esc und Rechtsklick: erst Namensfeld, dann Hand, dann Wahl.
        if(Tool!=HouseTool||!HouseFurnish)return false;  // ↳ Nur im Reiter „Einrichten“.
        if(FurnishNaming!=null){FurnishNaming=null;Ui.DismissEdit();return true;}  // ↳ Eingabe verwerfen.
        if(FurnishMoving>0){FurnishMoving=0;return true;}  // ↳ Stück bleibt am alten Platz.
        if(FurnishHeld!=null){FurnishHeld=null;return true;}  // ↳ Stück zurück in den Katalog.
        if(FurnishPick>0){FurnishPick=0;return true;}  // ↳ Wahl aufheben.
        return false;  // ↳ Nichts offen, Esc schließt das Fenster.
    }  // ↳ Ende von CancelFurnish

    internal void FurnishRelease(Vector2 at,bool more){  // ↳ Klick auf der Karte im Reiter „Einrichten“, more hält ein neues Stück für weitere Plätze.
        AimHouse(at);  // ↳ Zelle und Wandseite unter dem Zeiger.
        if(FurnishHand is {} hand){  // ↳ Aufstellen oder Umsetzen.
            if(FurnishTarget==null){Tell(hand.Kind.Hangs?"Klicke auf die Innenseite einer Wand.":"Klicke in einen Raum.");return;}  // ↳ Kein Ziel.
            var (plan,why)=FurnishTry;if(why!=""){Tell(why);NoteFailed=true;return;}  // ↳ Passt nicht, der Grund steht im Statusbereich.
            int id=FurnishMoving>0?FurnishMoving:plan.Furniture.Max(i=>i.Id);EditHouse(plan);  // ↳ Ein neues Stück trägt die höchste Kennung.
            if(more&&FurnishMoving==0)return;  // ↳ Mit Umschalt bleibt ein neues Stück in der Hand für den nächsten Platz.
            FurnishMoving=0;FurnishHeld=null;FurnishPick=id;  // ↳ Sonst ist das Stück danach gewählt.
            return;  // ↳ Fertig.
        }  // ↳ Ende des Aufstellens.
        FurnishPick=FurnishAt()?.Id??0;FurnishNaming=null;  // ↳ Klick wählt ein Stück oder hebt die Wahl auf.
    }  // ↳ Ende von FurnishRelease
    static readonly FurnitureMount[] furnishLayers=[FurnitureMount.Surface,FurnitureMount.Floor,FurnitureMount.Seat,FurnitureMount.Ceiling,FurnitureMount.Rug];  // ↳ Von oben nach unten.
    internal HouseItem? FurnishAt(){  // ↳ Stück unter dem Zeiger: an der getroffenen Wand, sonst von oben nach unten, zuletzt an der nahen Wand.
        var plan=HouseDraft;int level=HouseLevel;  // ↳ Entwurf und gewähltes Geschoss.
        if(houseAimRay&&HouseAim is {} wall&&plan.ItemOn(wall,level) is {} hung)return hung;  // ↳ Der Blick trifft ein Bild oder einen Hängeschrank.
        if(HouseCell is {} c)foreach(var mount in furnishLayers)if(plan.ItemAt(c,mount,level) is {} hit)return hit;  // ↳ Ablage, Möbel, Sitz, Decke, Teppich.
        return HouseAim is {} side?plan.ItemOn(side,level):null;  // ↳ Neben einer Wand das Stück daran.
    }  // ↳ Ende von FurnishAt
}  // ↳ Ende des Einrichtens.

public partial class Hud  // ↳ Fenster und Kartenhilfen des Einrichtens.
{  // ↳ Beginn der Einrichtungsanzeige.
    static readonly string[] furnishGroups=["Alle Gruppen",..FurnitureCatalog.Groups.Select(g=>g.Name)];  // ↳ Gruppenfilter mit „alle“ vorn.
    static readonly string[] furnishRooms=["Alle Räume",..FurnitureCatalog.Rooms.Select(r=>r.Name)];  // ↳ Raumfilter.
    static readonly string[] furnishUses=["Jeder Zweck",..FurnitureCatalog.Uses.Select(u=>u.Name)];  // ↳ Zweckfilter.
    const int FurnishRows=4;  // ↳ Stücke je Seite der Liste.
    const int FurnishDown=44;  // ↳ Die Geschosswahl unter den Reitern schiebt die Liste um eine Zeile nach unten (BP-021.31).
    static string PieceFacts(FurniturePiece p)=>$"{p.Size}   ·   {FurnitureCatalog.Name(FurnitureCatalog.Uses,p.Use)}"+(p.Needs.Length>0?"   ·   "+string.Join(", ",p.Needs.Select(n=>FurnitureCatalog.Name(FurnitureCatalog.Connections,n))):"");  // ↳ Maß, Zweck und Anschlüsse in einer Zeile.
    // Stand des gewählten Stücks rechts im Kopf seiner Karte: „Im Haus“, „Geändert“, wenn Platz, Richtung, Farbe oder Name im Entwurf
    // vom gebauten Haus abweichen, „Aus dem Lager“ aus dem gebauten Möbellager, sonst „Neu“. Vorher stand dort das Maß, das die Zeile
    // darunter schon nennt (BP-021.28).
    internal static string PieceState(HousePlan? built,HouseItem item)=>built?.Item(item.Id) is {} done?(done==item?"Im Haus":"Geändert"):(built?.Stock(item.Id)!=null?"Aus dem Lager":"Neu");  // ↳ Gebautes Haus gegen Entwurf.
    internal string PieceState(HouseItem item)=>PieceState(V.OwnHouse?.House,item);  // ↳ Für FurnishPanel und die Einrichtungsprobe.
    static string Count(int n)=>n==1?"1 Stück":$"{n} Stücke";  // ↳ Einzahl und Mehrzahl.
    internal static string FurnishSummary(HouseBill b){  // ↳ Änderungen der Einrichtung in einem Satz.
        var parts=new List<string>();  // ↳ Höchstens fünf Teile.
        if(b.Pieces>0)parts.Add($"{Count(b.Pieces)} neu für {Euro.Show(b.PieceCost)}");  // ↳ Neue und umgefärbte Stücke kosten den Katalogpreis.
        if(b.Moved>0)parts.Add($"{b.Moved} umgestellt");  // ↳ Umstellen kostet nichts.
        if(b.Stowed>0)parts.Add($"{b.Stowed} eingelagert");  // ↳ Einlagern kostet nichts (BP-021.37).
        if(b.Sold>0)parts.Add($"{b.Sold} verkauft für +{Euro.Show(b.Refund)}");  // ↳ Rückkauf zum halben Katalogpreis.
        if(b.Shell)parts.Add($"Umbau {Euro.Show(b.Total-b.PieceCost)}");  // ↳ Offene Änderungen am Haus selbst.
        return parts.Count==0?"Neue Stücke kosten den Katalogpreis. Umstellen und Einlagern sind kostenlos, Verkaufen bringt die Hälfte.":string.Join("   ·   ",parts);  // ↳ Erster Hinweis oder Übersicht.
    }  // ↳ Ende von FurnishSummary
    internal string FurnishAdvice{get{  // ↳ Hinweis unter dem gehaltenen Stück, auch für Proben.
        if(App.FurnishTarget is not {} t)return App.FurnishHand?.Kind.Hangs==true?"Zeige auf die Innenseite einer Wand.":"Zeige in einen Raum.";  // ↳ Noch kein Ziel.
        var (plan,why)=App.FurnishTry;if(why!="")return why;  // ↳ Grund aus dem Kern.
        if(!plan.Reachable(t))return t.Label+": Passt, ist dort aber nicht erreichbar. Drehe das Stück oder lass den Platz davor frei.";  // ↳ Zur Wand gedreht oder zugestellt.
        return "Passt. Klicke zum "+(App.HouseDraft.Item(App.FurnishMoving)!=null?"Umsetzen.":"Aufstellen.")+(t.Kind.Needs.Length>0?"   "+FurnitureCatalog.NeedText(t.Kind)+".":"");  // ↳ Bestätigung mit Anschluss, ein Stück aus dem Lager wird aufgestellt.
    }}  // ↳ Ende von FurnishAdvice

    void FurnishPanel(HomeQuote q,bool built){  // ↳ Reiter „Einrichten“: Katalog, Hand oder Wahl, Übersicht und Buchung.
        var plan=App.HouseDraft;var list=App.FurnishList;var hand=App.FurnishHand;var pick=hand==null?plan.Item(App.FurnishPick):null;  // ↳ Entwurf, Treffer, gehaltenes und gewähltes Stück.
        bool storing=App.FurnishStoring;var stock=storing?App.FurnishStock:[];int rows=storing?stock.Length:list.Length;  // ↳ Möbellager oder Katalog in derselben Liste (BP-021.37).
        int pages=Math.Max(1,(rows+FurnishRows-1)/FurnishRows);App.FurnishPage=Math.Clamp(App.FurnishPage,0,pages-1);  // ↳ Seite im gültigen Bereich.
        string advice=hand!=null?FurnishAdvice:pick!=null?(pick.Kind.Access==FurnitureAccess.None||plan.Reachable(pick)?PieceFacts(pick.Kind):"Nicht erreichbar. Drehe das Stück oder stelle den Platz davor frei."):  // ↳ Hinweis zur Hand oder zum gewählten Stück.
            storing?"Klicke ein eingelagertes Stück an und dann in einen Raum. Aufstellen aus dem Lager ist kostenlos.":"Wähle ein Stück aus der Liste und klicke auf der Karte. Ein Klick auf ein aufgestelltes Stück wählt es.";  // ↳ Zeile unter dem Kopf der Karte.
        bool warn=hand!=null?App.FurnishTarget!=null&&App.FurnishTry.Reason!="":pick!=null&&pick.Kind.Access!=FurnitureAccess.None&&!plan.Reachable(pick);  // ↳ Rot bei Grund oder fehlendem Zugang.
        int adviceLines=Math.Max(1,Rows(advice,Span,16).Count);  // ↳ Zeilen des Hinweises.
        int cardTop=600+FurnishDown,adviceTop=(hand!=null?690:640)+FurnishDown;  // ↳ Kopf der Karte und Lage des Hinweises, mit Stück in der Hand unter Farbe und Drehen.
        int cardEnd=hand!=null?adviceTop+adviceLines*20:pick!=null?adviceTop+adviceLines*20+90:adviceTop+adviceLines*20;  // ↳ Unterkante der Karte, mit gewähltem Stück unter beiden Reihen der Handgriffe.
        string summary=FurnishSummary(q.Bill);int summaryLines=Math.Max(1,Rows(summary,Span,16).Count);  // ↳ Übersicht der Änderungen.
        bool blocked=!q.Ok&&q.Bill.Changes;int statusTop=cardEnd+18+summaryLines*20+4,statusLines=blocked?Math.Max(1,Rows(q.Reason,Span,16).Count):0;  // ↳ Sperrgrund nur, wenn sich etwas ändert.
        int buttons=statusTop+statusLines*20+(blocked?10:0);  // ↳ Lage der Schaltflächen.
        HouseHead(built,buttons+44+24-116);  // ↳ Fenster endet knapp unter den Schaltflächen.
        int placed=plan.FurnitureOn(App.HouseLevel).Count();LevelRow(placed==0?"Noch keine Stücke":placed==1?"1 Stück aufgestellt":$"{placed} Stücke aufgestellt");  // ↳ Geschosswahl mit den Stücken des Geschosses (BP-021.31).

        SearchField("einrichten.suche",Left,268+FurnishDown,171,App.FurnishQuery,s=>App.FilterFurnish(()=>App.FurnishQuery=s),"Suchen, etwa Spüle");  // ↳ Name, Gruppe, Zweck, Raum oder Farbe.
        Choice("einrichten.gruppe",Left+176,269+FurnishDown,171,[..furnishGroups,$"Möbellager ({plan.Storage.Count})"],App.FurnishGroup,i=>App.FilterFurnish(()=>App.FurnishGroup=i),"Gruppe des Katalogs wählen. Zuletzt das Möbellager mit eingelagerten Stücken.");  // ↳ Zehn Gruppen und das Möbellager.
        Choice("einrichten.raum",Left,314+FurnishDown,171,furnishRooms,App.FurnishRoom,i=>App.FilterFurnish(()=>App.FurnishRoom=i),"Nur Stücke für diesen Raum zeigen.");  // ↳ Raumfilter.
        Choice("einrichten.zweck",Left+176,314+FurnishDown,171,furnishUses,App.FurnishUse,i=>App.FilterFurnish(()=>App.FurnishUse=i),"Nur Stücke für diesen Zweck zeigen.");  // ↳ Zweckfilter.
        int y=359+FurnishDown;  // ↳ Erste Zeile der Liste.
        foreach(var item in stock.Skip(App.FurnishPage*FurnishRows).Take(FurnishRows)){  // ↳ Eingelagerte Stücke der aktuellen Seite.
            var stored=item;bool chosen=App.FurnishMoving==item.Id;decimal resale=FurnitureCatalog.Resale(item.Kind);  // ↳ Gehaltenes Stück hervorgehoben, Rückkauf aus dem Katalog.
            string shade=Array.Find(item.Kind.Shades,x=>x.Id==item.Shade)?.Name??item.Shade;  // ↳ Name der Variante.
            var ink=RowCard(new(Left,y,Span,44),$"Lager {item.Label} {item.Id}",()=>App.TakeStored(stored),chosen,tip:$"{item.Label}   ·   {shade}   ·   im Möbellager   ·   Rückkauf {Euro.Show(resale)}");  // ↳ Klick nimmt das Stück in die Hand.
            Gist(item.Label,Left+12,y+14,240,17,ink);T("Im Lager",Left+252,y+14,83,15,chosen?ink:Fade,false,false,true);  // ↳ Name links, Lagerort rechts.
            Gist($"{shade}   ·   {item.Kind.Size}   ·   Rückkauf {Euro.Show(resale)}",Left+12,y+33,323,15,chosen?ink:Fade);  // ↳ Variante, Maß und Rückkauf.
            y+=48;  // ↳ Nächste Zeile.
        }  // ↳ Ende des Lagers.
        if(storing&&stock.Length==0)Hint(plan.Storage.Count==0?"Das Möbellager ist leer. „Einlagern“ oder Entf legt ein gewähltes Stück hierher.":"Kein eingelagertes Stück passt. Lösche ein Suchwort oder wähle „Alle“ in einem Filter.",Left,385+FurnishDown,Span,Fade,16,20);  // ↳ Leeres Lager oder leere Treffer.
        foreach(var p in storing?[]:list.Skip(App.FurnishPage*FurnishRows).Take(FurnishRows)){  // ↳ Stücke der aktuellen Seite.
            var piece=p;bool chosen=hand?.Kind.Id==p.Id;  // ↳ Gehaltenes Stück hervorgehoben.
            var ink=RowCard(new(Left,y,Span,44),"Stück "+p.Name,()=>App.TakePiece(piece),chosen,tip:$"{p.Name}   ·   {Euro.Show(p.Price)}   ·   {PieceFacts(p)}");  // ↳ Klick nimmt das Stück in die Hand.
            Gist(p.Name,Left+12,y+14,240,17,ink);T(Euro.Show(p.Price),Left+252,y+14,83,17,ink,false,false,true);  // ↳ Name links, Preis rechts.
            Gist(PieceFacts(p),Left+12,y+33,323,15,chosen?ink:Fade);  // ↳ Maß, Zweck und Anschlüsse.
            y+=48;  // ↳ Nächste Zeile.
        }  // ↳ Ende der Liste.
        if(!storing&&list.Length==0)Hint("Kein Stück passt. Lösche ein Suchwort oder wähle „Alle“ in einem Filter.",Left,385+FurnishDown,Span,Fade,16,20);  // ↳ Leere Trefferliste.
        PageButton(Left,553+FurnishDown,40,37,"‹",()=>App.FurnishPage--,blocked:App.FurnishPage>0?null:"Du bist am Anfang der Liste.",size:19,control:"Möbel zurück");  // ↳ Vorige Seite.
        T($"{App.FurnishPage+1} / {pages}",Left+44,571+FurnishDown,76,16,Ink,true);  // ↳ Seite von Seiten.
        PageButton(Left+124,553+FurnishDown,40,37,"›",()=>App.FurnishPage++,blocked:App.FurnishPage+1<pages?null:"Es gibt keine weiteren Stücke.",size:19,control:"Möbel weiter");  // ↳ Nächste Seite.
        Choice("einrichten.ordnung",Left+176,553+FurnishDown,171,FurnitureCatalog.Orders,App.FurnishOrder,i=>App.FilterFurnish(()=>App.FurnishOrder=i),"Reihenfolge der Liste: wie im Katalog oder nach Preis.");  // ↳ Sortierung.

        DrawLine(new(Left,cardTop-4),new(Left+Span,cardTop-4),Line,1.5f);  // ↳ Trennt Liste und Karte.
        if(hand!=null){  // ↳ Stück am Zeiger.
            var kind=hand.Kind;bool moving=App.FurnishMoving>0,stored=moving&&plan.Stock(hand.Id)!=null;  // ↳ Neu, umgesetzt oder aus dem Möbellager.
            Gist(moving?hand.Label:kind.Name,Left,cardTop+16,236,18,Ink);T(stored?"Aus dem Lager":moving?"Umsetzen":Euro.Show(kind.Price),Left+240,cardTop+16,107,17,Ink,false,false,true);  // ↳ Name und Preis oder Tätigkeit.
            if(stored)Button(Left,cardTop+32,171,37,$"Verkaufen   ·   +{Euro.Show(FurnitureCatalog.Resale(kind))}",App.SellFurnish,size:15,control:"Verkaufen",advice:"Der Möbelhandel nimmt das Stück zum halben Katalogpreis zurück. Gebucht wird beim Bestätigen.");  // ↳ Verkauf aus dem Lager (BP-021.37).
            else if(moving)Gist(PieceFacts(kind),Left,cardTop+51,171,15,Fade);  // ↳ Die Farbe ändert sich beim Umsetzen nicht.
            else ShadeChoice("einrichten.farbe",Left,cardTop+32,171,kind.Shades,Math.Max(0,Array.FindIndex(kind.Shades,s=>s.Id==hand.Shade)),i=>App.ShadeHeld(kind.Shades[i].Id),"Farbe oder Material wählen. Alle Varianten kosten gleich viel.");  // ↳ Varianten des Stücks.
            Button(Left+176,cardTop+32,84,37,"Drehen",App.TurnFurnish,size:16,control:"Drehen",advice:"Dreht das Stück um eine Vierteldrehung   ·   R");  // ↳ Wie die Taste R.
            Button(Left+265,cardTop+32,82,37,"Ablegen",()=>App.CancelFurnish(),size:16,control:"Ablegen",advice:stored?"Das Stück bleibt im Möbellager   ·   Esc":moving?"Das Stück bleibt an seinem Platz   ·   Esc":"Legt das Stück zurück in den Katalog   ·   Esc");  // ↳ Wie Esc.
        }else if(pick!=null){  // ↳ Gewähltes aufgestelltes Stück.
            var kind=pick.Kind;bool standing=V.OwnHouse?.House?.Item(pick.Id) is {} done&&done.Piece==pick.Piece;  // ↳ Schon gebaut oder nur im Entwurf.
            Gist(pick.Label,Left,cardTop+16,236,18,Ink);T(PieceState(pick),Left+240,cardTop+16,107,16,Fade,false,false,true);  // ↳ Name und Stand des Stücks. Das Maß nennt die Zeile darunter, solange das Stück erreichbar ist.
            int row=adviceTop+adviceLines*20;  // ↳ Erste Reihe der Handgriffe.
            // Die zweite Reihe steht 10 Punkte unter der ersten. So trägt ein gesperrtes „Hingehen“, dessen Beschriftung die Ecke
            // füllt, sein Schloss als Marke auf der Oberkante, ohne „Verkaufen“ darüber zu berühren (Regel „Zeichen verdeckt“, BP-105.02).
            int second=row+47;  // ↳ Zweite Reihe der Handgriffe.
            Button(Left,row,70,37,"Drehen",App.TurnFurnish,blocked:kind.Hangs?"Wand- und Fensterstücke drehen sich mit ihrer Wand.":null,size:15,control:"Drehen",advice:"Dreht das Stück am Platz   ·   R");  // ↳ Vierteldrehung gegen den Uhrzeigersinn.
            Button(Left+75,row,88,37,"Umsetzen",App.MoveFurnish,size:15,control:"Umsetzen",advice:"Das Stück folgt dem Zeiger bis zum nächsten Klick. Umstellen ist kostenlos.");  // ↳ Neuer Platz.
            Button(Left+168,row,86,37,"Einlagern",App.StowFurnish,size:15,control:"Einlagern",advice:"Legt das Stück und alles auf seiner Ablage kostenlos ins Möbellager   ·   Entf");  // ↳ Möbellager (BP-021.37).
            Button(Left+259,row,88,37,"Verkaufen",App.SellFurnish,size:15,control:"Verkaufen",advice:$"Der Möbelhandel zahlt {Euro.Show(FurnitureCatalog.Resale(kind))}, den halben Katalogpreis. Was auf der Ablage steht, kommt ins Möbellager.");  // ↳ Rückkauf beim Bestätigen.
            if(App.FurnishNaming is {} name){  // ↳ Offene Namenseingabe.
                SearchField("einrichten.name",Left,second,255,name,s=>App.FurnishNaming=s,kind.Name,App.NameFurnish);  // ↳ Leeres Feld gibt den Katalognamen zurück, die Eingabetaste übernimmt wie „Benennen“.
                Button(Left+260,second,87,39,"Benennen",App.NameFurnish,size:16,control:"Benennen",advice:"Übernimmt den Namen in den Entwurf.");  // ↳ Name übernehmen.
            }else{  // ↳ Farbe, Name und Hingehen.
                ShadeChoice("einrichten.umfaerben",Left,second,171,kind.Shades,Math.Max(0,Array.FindIndex(kind.Shades,s=>s.Id==pick.Shade)),i=>App.RecolourFurnish(kind.Shades[i].Id),"Andere Farbe wählen. Umfärben kostet den Katalogpreis.");  // ↳ Neue Variante.
                Button(Left+176,second,84,37,"Name",()=>App.FurnishNaming=pick.Name??"",size:16,control:"Name",advice:"Eigener Name, etwa „Werkbank am Fenster“.");  // ↳ Öffnet das Namensfeld.
                Button(Left+265,second,82,37,"Hingehen",App.VisitFurnish,blocked:!standing?"Erst nach dem Einrichten.":kind.Access==FurnitureAccess.None?"Wird nicht von einem Platz aus benutzt.":!plan.Reachable(pick)?"Nicht erreichbar.":pick.Level>0?$"Steht {HouseCatalog.InStorey(pick.Level)}. Hinauf geht es nur für eine Tätigkeit im Haus.":null,size:16,control:"Hingehen",advice:"Die Hofperson geht zur Bedienseite.");  // ↳ Gehauftrag zum richtigen Stück, oben nur über eine Tätigkeit wie im Kern (BP-021.31).
            }  // ↳ Ende der zweiten Reihe.
        }else T("Katalog",Left,cardTop+16,Span,18,Ink);  // ↳ Ohne Hand und Wahl ein Kopf über dem Hinweis.
        Hint(advice,Left,adviceTop,Span,warn?Coral:hand!=null?Ink:Fade,16,20);  // ↳ Ziel, Grund oder Erklärung.

        Hint(summary,Left,cardEnd+18,Span,Ink,16,20);  // ↳ Neue, umgestellte, eingelagerte und verkaufte Stücke.
        if(blocked)Hint(q.Reason,Left,statusTop,Span,Coral,16,20);  // ↳ Sperrgrund des Kerns.
        Button(Left,buttons,96,44,"Verwerfen",App.ResetHouse,blocked:App.HouseChanged?null:"Der Entwurf entspricht dem gebauten Haus.",size:16,control:"Verwerfen",advice:"Setzt den Entwurf auf das gebaute Haus zurück. Strg + Z holt ihn wieder.");  // ↳ Zurück zum gebauten Stand.
        Button(Left+105,buttons,242,44,HouseConfirm(q,built),App.ConfirmHouse,blocked:q.Ok?null:q.Reason,primary:true,size:18,control:"Haus bauen",advice:"Bucht den Betrag in den Hofausbau. Möbel stehen sofort, verkaufte bringen den halben Katalogpreis.");  // ↳ Gemeinsamer Auftrag mit dem Reiter „Bauen“.
    }  // ↳ Ende von FurnishPanel
    static string HouseConfirm(HomeQuote q,bool built)=>(!built?"Bauen":q.Bill.Shell?"Umbauen":"Einrichten")+"   ·   "+(q.Bill.Net<0?"+"+Euro.Show(-q.Bill.Net):Euro.Show(q.Bill.Net));  // ↳ Beschriftung nach Art der Änderung mit dem Saldo aus Kauf und Rückkauf.

    void FurnishMarks(){  // ↳ Standfläche, Bedienseite, Türplätze, Treppen und nicht erreichbare Stücke im gewählten Geschoss.
        var plan=App.HouseDraft;int level=App.HouseLevel;float up=App.HouseLift;  // ↳ Entwurf, Geschoss und seine Höhe.
        foreach(var item in plan.FurnitureOn(level))if(item.Kind.Access!=FurnitureAccess.None&&!plan.Reachable(item)&&item.Id!=App.FurnishMoving)FurnishOutline(item,Coral,.12f);  // ↳ Nicht erreichbare Stücke bleiben rot umrandet.
        if(App.FurnishHand is {} hand){  // ↳ Stück am Zeiger.
            if(hand.Kind.Stands){  // ↳ Stehendes braucht freie Plätze an Türen und Treppen.
                foreach(var c in plan.SwingOn(level))Boundary(c.X+.1f,c.Z+.1f,.8f,.8f,Coral,.1f,1,up+.03f);  // ↳ Plätze an Türen bleiben frei.
                foreach(var c in plan.LandingsOn(level))Boundary(c.X+.1f,c.Z+.1f,.8f,.8f,Coral,.1f,1,up+.03f);  // ↳ Antritt und Austritt der Treppen ebenso (BP-021.31).
            }  // ↳ Ende der freien Plätze.
            if(App.FurnishTarget is not {} t)return;  // ↳ Kein Ziel unter dem Zeiger.
            var (shown,why)=App.FurnishTry;bool fits=why=="";  // ↳ Probe über den Kern.
            FurnishOutline(t,fits?Mint:Coral,.18f);  // ↳ Standfläche grün oder rot.
            if(fits)foreach(var c in shown.UseCells(t))Boundary(c.X+.3f,c.Z+.3f,.4f,.4f,Milk,.4f,1.5f,up+.04f);  // ↳ Plätze an der Bedienseite.
            string label=!fits?why:shown.Reachable(t)?hand.Kind.Name:"Nicht erreichbar";  // ↳ Name, Warnung oder Grund.
            Mark(FurnishTop(t),label,fits&&shown.Reachable(t)?Pine:Coral,Milk,LabelFit(label,96));  // ↳ Schild über dem Ziel.
            return;  // ↳ Mit Hand keine weitere Wahl.
        }  // ↳ Ende der Hand.
        if(plan.Item(App.FurnishPick) is not {} pick)return;  // ↳ Nichts gewählt.
        bool reach=pick.Kind.Access==FurnitureAccess.None||plan.Reachable(pick);  // ↳ Bedienseite frei?
        FurnishOutline(pick,reach?Mint:Coral,.18f);  // ↳ Rahmen um das gewählte Stück.
        foreach(var c in plan.UseCells(pick))Boundary(c.X+.3f,c.Z+.3f,.4f,.4f,Milk,.4f,1.5f,pick.Level*HouseCatalog.Storey+.04f);  // ↳ Plätze an der Bedienseite.
        string name=reach?pick.Label:pick.Label+" · nicht erreichbar";Mark(FurnishTop(pick),name,reach?Pine:Coral,Milk,LabelFit(name,96));  // ↳ Name über dem Stück.
    }  // ↳ Ende von FurnishMarks
    static Vector3 FurnishTop(HouseItem item)=>new(item.X+item.Wide*.5f,item.Level*HouseCatalog.Storey+1.6f,item.Z+item.Deep*.5f);  // ↳ Ankerpunkt des Schilds über der Standfläche in ihrem Geschoss.
    void FurnishOutline(HouseItem item,Color c,float fill){  // ↳ Standfläche am Boden, an der Wand ein Streifen auf der Wandseite, in seinem Geschoss.
        float up=item.Level*HouseCatalog.Storey;  // ↳ Höhe des Geschosses.
        if(item.Kind.Hangs){var side=item.Hook;var w=side.Wall;float k=side.Front?.08f:-.3f;if(w.AlongX)Boundary(w.X,w.Z+k,1,.22f,c,.3f,2,up+.05f);else Boundary(w.X+k,w.Z,.22f,1,c,.3f,2,up+.05f);return;}  // ↳ Wie das Ziel beim Wandbelag.
        Boundary(item.X+.04f,item.Z+.04f,item.Wide-.08f,item.Deep-.08f,c,fill,2,up+.05f);  // ↳ Rechteck knapp innerhalb der Zellen.
    }  // ↳ Ende von FurnishOutline
}  // ↳ Ende der Einrichtungsanzeige.
