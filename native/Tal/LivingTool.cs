using Bloom;  // ↳ Ergebnisse des Kerns.
using Godot;  // ↳ Zeiger, Farben und Zeichnen.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Wohnen im Eigenheim (BP-021.41 Wohnort, BP-021.29 Raumnutzung, BP-021.38 Raumwirkung): dritter Reiter „Wohnen“ im Hausbau neben
// „Bauen“ und „Einrichten“. Der Reiter zeigt immer das gebaute Haus: Wohnort mit „Hier wohnen“ und „Ins Landhaus ziehen“, das Bett mit
// Komfort und Raumwirkung, die Handgriffe im Haus und jeden Raum mit Nutzung, fehlendem Stück, Wirkung und Tipps. Regeln und Werte liegen
// im Kern (TalCore/HomeLife.cs). Die Handgriffe sind dieselben Einträge wie im Weltmenü am Haus (Valley.ActionsAt über Hud.Deed), ein
// fehlendes Stück nennt Valley.HomeUseMissing. Ein offener Entwurf aus „Bauen“ oder „Einrichten“ bleibt dabei unverändert erhalten.
// Wege hinein: Reiter im Hausbau, „Wohnen“ am Eigenheim, Hofsuche „Wohnen“ und Hilfe F1 „hausbau“. Klick auf der Karte wählt einen Raum
// des gewählten Geschosses (BP-021.31), die Liste nennt die Räume aller Geschosse.

public partial class Main  // ↳ Zustand und Eingaben des Wohnens.
{  // ↳ Beginn des Wohnens.
    internal bool HouseLiving;  // ↳ Reiter „Wohnen“ im Hausbau ist offen.
    internal int LivingRoom=-1,LivingPage;  // ↳ Gewählter Raum des gebauten Hauses, −1 ohne Wahl, und Seite der Raumliste.
    internal HousePlan LivingPlan=>V.OwnHouse?.House??HousePlan.Empty;  // ↳ Das gebaute Haus, ohne Eigenheim ein leerer Grundriss.
    internal void OpenLiving(){Open(HouseTool);SetLiving();}  // ↳ Hausbau direkt im Reiter „Wohnen“.
    internal void SetLiving(){HouseLiving=true;HouseFurnish=false;DropFurnish();HouseFrom=null;HouseCellFrom=null;LivingRoom=-1;LivingPage=0;}  // ↳ Wechselt in den Reiter, die Hand ist leer und kein Raum gewählt.
    internal void PickRoom(int room){LivingRoom=room>=0&&room<LivingPlan.RoomCount?room:-1;if(LivingRoom>=0)LivingPage=LivingRoom/Hud.LivingRows;}  // ↳ Wählt einen Raum und blättert die Liste zu ihm, ein Klick nach draußen hebt die Wahl auf.
    internal void LivingRelease()=>PickRoom(HouseCell is {} c?LivingPlan.RoomAt(c,HouseLevel):-1);  // ↳ Klick auf der Karte wählt den Raum unter dem Zeiger im gewählten Geschoss.
    internal bool CancelLiving(){if(Tool!=HouseTool||!HouseLiving||LivingRoom<0)return false;LivingRoom=-1;return true;}  // ↳ Esc und Rechtsklick heben zuerst die Raumwahl auf, dann schließt Esc das Fenster.
    internal void MoveHome()=>Act(V.MoveIn(),true);  // ↳ Hier wohnen: Schlaf und Mahlzeit ziehen ins Eigenheim, kostenlos.
    internal void MoveFarm()=>Act(V.MoveOut(),true);  // ↳ Zurück ins Landhaus, kostenlos.
}  // ↳ Ende des Wohnens.

public partial class Hud  // ↳ Fenster und Kartenhilfen des Wohnens.
{  // ↳ Beginn der Wohnanzeige.
    internal const int LivingRows=3;  // ↳ Räume je Seite der Liste.
    const int LivingDown=44;  // ↳ Die Geschosswahl unter den Reitern schiebt den Inhalt um eine Zeile nach unten (BP-021.31).
    static readonly (string Key,string Label,string Control)[] livingDeeds=[("meal","Kochen","Im Haus kochen"),("drink","Trinken","Im Haus trinken"),("read","Lesen","Im Haus lesen"),  // ↳ Handgriffe in der Reihenfolge des Weltmenüs am Haus.
        ("shower","Duschen","Im Haus duschen"),("bathe","Baden","Im Haus baden"),("laundry","Wäsche","Im Haus Wäsche waschen")];  // ↳ Bad und Wäsche, Essen am Tisch folgt dem Kochen.
    static string Points(int p)=>p>0?$"+{p}":p<0?$"−{-p}":"0";  // ↳ Teilpunkte der Raumwirkung mit echtem Minus.
    int HintRows(string text)=>Math.Max(1,Rows(text,Span,16,true).Count);  // ↳ Zeilen eines Hinweises in 16 Punkten, mit demselben Umbruch wie Hint samt doppelter Leerzeichen.
    // Satz zum Schlafplatz für den Reiter und das Ruhefenster: Bett, Komfort, Raum und Wirkung, sonst was dem Umzug fehlt. Der Raum liegt im Geschoss des Betts.
    internal string LivingSleep{get{  // ↳ Nur Werte des Kerns, keine eigene Rechnung.
        var plan=App.LivingPlan;  // ↳ Gebautes Haus.
        if(V.HomeBed is {} bed){int room=plan.RoomAt(bed.At,bed.Level);return $"Schlafplatz im Eigenheim: {bed.Label}, {HomeLife.ComfortName(HomeLife.Comfort(bed.Kind))}, {plan.RoomName(room)} {plan.Mood(room).Name}. Erholung {HomeLife.Signed(V.RestBonus)}.";}  // ↳ Laufender Wohnort.
        if(plan.Fixture(PieceRole.Bed) is {} next&&!V.S.MovedIn){int room=plan.RoomAt(next.At,next.Level);return $"Nach dem Umzug: {next.Label}, {HomeLife.ComfortName(HomeLife.Comfort(next.Kind))}, {plan.RoomName(room)} {plan.Mood(room).Name}. Erholung {HomeLife.Signed(plan.Bonus(next))}.";}  // ↳ Vorschau vor dem Umzug.
        return V.MoveInBlock()??"";  // ↳ Was dem Umzug fehlt, etwa ein Bett.
    }}  // ↳ Ende von LivingSleep

    void LivingPanel(bool built){  // ↳ Reiter „Wohnen“: Wohnort, Handgriffe im Haus und Räume mit Nutzung und Wirkung.
        var home=V.OwnHouse;var plan=App.LivingPlan;  // ↳ Gebautes Haus, im Entwurf geänderte Räume zählen erst nach dem Bauen.
        if(home==null){  // ↳ Ohne Eigenheim nur der erste Schritt.
            string first="Noch kein Eigenheim. Ziehe im Reiter „Bauen“ Räume auf, richte sie im Reiter „Einrichten“ ein und ziehe danach hier ein.";  // ↳ Weg zum Wohnen.
            HouseHead(built,284+HintRows(first)*20+24-116);Hint(first,Left,284,Span,Fade,16,20);return;  // ↳ Kurzes Fenster mit dem Hinweis.
        }  // ↳ Ende ohne Haus.
        string sleep=LivingSleep;int moveTop=308+LivingDown+HintRows(sleep)*20+2;  // ↳ Satz zum Schlafplatz und Lage der Umzugsknöpfe darunter.
        int rooms=plan.RoomCount,pages=Math.Max(1,(rooms+LivingRows-1)/LivingRows);App.LivingPage=Math.Clamp(App.LivingPage,0,pages-1);  // ↳ Seite im gültigen Bereich.
        int first0=App.LivingPage*LivingRows,shown=Math.Min(LivingRows,rooms-first0),listTop=moveTop+211;  // ↳ Erster Raum der Seite, Zeilen der Seite und erste Zeile der Liste.
        int pageTop=listTop+shown*48+4,cardTop=pageTop+(pages>1?44:0)+12;  // ↳ Blätterzeile nur bei mehr als drei Räumen, danach die Raumkarte.
        int pick=App.LivingRoom<rooms?App.LivingRoom:-1;var card=LivingCard(plan,pick);  // ↳ Zeilen der Raumkarte samt Farbe.
        int bottom=cardTop+(pick>=0?26:0)+card.Sum(l=>HintRows(l.Text)*20);  // ↳ Unterkante des Inhalts.
        HouseHead(built,bottom+24-116);  // ↳ Fenster endet knapp unter der Raumkarte.
        LevelRow(LevelRooms(plan,App.HouseLevel));  // ↳ Geschosswahl mit Räumen und Fläche des gezeigten Geschosses (BP-021.31).

        T(V.S.MovedIn?"Du wohnst im Eigenheim.":"Du wohnst im Landhaus.",Left,284+LivingDown,Span,18,Ink);  // ↳ Wohnort in einem Satz.
        Hint(sleep,Left,308+LivingDown,Span,V.S.MovedIn||V.MoveInBlock()==null?Fade:Coral,16,20);  // ↳ Bett mit Komfort und Raum oder was dem Umzug fehlt.
        if(V.S.MovedIn)Button(Left,moveTop,171,40,"Ins Landhaus ziehen",App.MoveFarm,blocked:V.MoveOutBlock(),size:16,control:"Ins Landhaus ziehen",advice:"Du schläfst wieder im Landhaus. Haus und Möbel bleiben stehen.");  // ↳ Auszug kostet nichts.
        else Button(Left,moveTop,171,40,"Hier wohnen",App.MoveHome,blocked:V.MoveInBlock(),primary:true,size:16,control:"Hier wohnen",advice:"Schlaf und Mahlzeit ziehen ins Eigenheim. Das Landhaus bleibt Hauslager und Verkaufsort.");  // ↳ Umzug kostet nichts.
        Button(Left+176,moveTop,171,40,"Ausruhen",()=>App.Open("day"),size:16,control:"Im Eigenheim ausruhen",advice:V.LivesInHome?"Plant die Ruhe am Bett im Eigenheim.":"Plant die Ruhe am Landhaus. Nach dem Umzug schläfst du im Bett.");  // ↳ Öffnet das Ruhefenster.

        DrawLine(new(Left,moveTop+52),new(Left+Span,moveTop+52),Line,1.5f);  // ↳ Trennt Wohnort und Handgriffe.
        T("Im Haus",Left,moveTop+70,Span,17,Ink);  // ↳ Kopf der Handgriffe.
        var rows=Handgriffe(home);  // ↳ Dieselben Einträge wie im Weltmenü am Haus.
        for(int i=0;i<livingDeeds.Length;i++){  // ↳ Sechs Handgriffe in zwei Reihen.
            var (key,label,control)=livingDeeds[i];float x=Left+i%3*118,y=moveTop+86+i/3*42;  // ↳ Drei je Reihe wie die Werkzeuge im Reiter „Bauen“.
            if(rows.Any(r=>r.Key==key))Deed(home,key,x,y,111,37,false,15,control,label);  // ↳ Bereit oder mit Sperrgrund aus dem Kern, etwa „Du bist ausgeruht.“
            else Button(x,y,111,37,label,()=>{},blocked:V.HomeUseMissing(key)??"Dieser Handgriff ist hier nicht möglich.",size:15,control:control);  // ↳ Ohne Stück nennt der Kern, was fehlt.
        }  // ↳ Ende der Handgriffe.

        DrawLine(new(Left,moveTop+177),new(Left+Span,moveTop+177),Line,1.5f);  // ↳ Trennt Handgriffe und Räume.
        T("Räume",Left,moveTop+195,170,17,Ink);T($"{rooms} {(rooms==1?"Raum":"Räume")}   ·   {plan.Area} m²",Left+176,moveTop+195,171,15,Fade,false,false,true);  // ↳ Kopf der Liste mit Zahl und Fläche aller Geschosse.
        int top=listTop;  // ↳ Erste Zeile der Liste.
        for(int r=first0;r<first0+shown;r++){  // ↳ Räume dieser Seite.
            int room=r;var mood=plan.Mood(r);var uses=plan.UsesIn(r).ToArray();bool chosen=pick==r;  // ↳ Wirkung, Nutzungen und Wahl.
            string name=plan.RoomName(r),wears=$"{mood.Name} {HomeLife.Signed(mood.Percent)}";  // ↳ Name und Wirkung in Worten.
            string id=name.StartsWith("Raum ",StringComparison.Ordinal)?name:"Raum "+name;  // ↳ Bedienname „Raum Küche“, ein Raum ohne Nutzung heißt schon „Raum 2“.
            var ink=RowCard(new(Left,top,Span,44),id,()=>{App.SetHouseLevel(plan.RoomLevel(room));App.PickRoom(room);},chosen,tip:plan.TopLevel>0?$"{name}   ·   {plan.Size(r)}   ·   {HouseCatalog.StoreyName(plan.RoomLevel(r))}   ·   {wears}":$"{name}   ·   {plan.Size(r)}   ·   {wears}");  // ↳ Klick wählt den Raum und zeigt sein Geschoss, das Geschoss steht nur bei mehreren Geschossen dabei.
            Gist($"{name}   ·   {plan.Size(r)}",Left+12,top+14,220,17,ink);T(wears,Left+232,top+14,103,15,ink,false,false,true);  // ↳ Name und Größe links, Wirkung rechts.
            string use=uses.Length==0?"Ohne Nutzung":string.Join("   ·   ",uses.Select(u=>u.Ready?u.Name:u.Name+" gesperrt"));  // ↳ Nutzungen in einer Zeile.
            Gist(use,Left+12,top+33,323,15,chosen?ink:uses.Any(u=>!u.Ready)?Coral:Fade);  // ↳ Gesperrte Nutzung in Koralle.
            top+=48;  // ↳ Nächste Zeile.
        }  // ↳ Ende der Liste.
        if(pages>1){  // ↳ Blättern bei mehr als drei Räumen.
            PageButton(Left,pageTop,40,37,"‹",()=>App.LivingPage--,blocked:App.LivingPage>0?null:"Du bist am Anfang der Liste.",size:19,control:"Räume zurück");  // ↳ Vorige Seite.
            T($"{App.LivingPage+1} / {pages}",Left+44,pageTop+18,76,16,Ink,true);  // ↳ Seite von Seiten.
            PageButton(Left+124,pageTop,40,37,"›",()=>App.LivingPage++,blocked:App.LivingPage+1<pages?null:"Es gibt keine weiteren Räume.",size:19,control:"Räume weiter");  // ↳ Nächste Seite.
        }  // ↳ Ende des Blätterns.
        int at=cardTop;  // ↳ Kopf der Raumkarte.
        if(pick>=0){  // ↳ Gewählter Raum mit Teilpunkten.
            var m=plan.Mood(pick);T($"{plan.RoomName(pick)}   ·   {plan.Size(pick)}",Left,at+8,236,18,Ink);T($"{m.Name} {HomeLife.Signed(m.Percent)}",Left+240,at+8,107,17,Ink,false,false,true);  // ↳ Name, Größe und Wirkung.
            at+=26;  // ↳ Unter der Kopfzeile.
        }  // ↳ Ende des Kopfs.
        foreach(var (text,colour) in card){Hint(text,Left,at+8,Span,colour,16,20);at+=HintRows(text)*20;}  // ↳ Teilpunkte, Nutzungen, fehlende Stücke und Tipps.
    }  // ↳ Ende von LivingPanel
    // Zeilen der Raumkarte: ohne Wahl der Hinweis, sonst Teilpunkte, jede Nutzung mit Stück oder Grund und was die Wirkung hebt.
    List<(string Text,Color Colour)> LivingCard(HousePlan plan,int room){  // ↳ Gleiche Zeilen für Höhe und Zeichnen.
        if(room<0)return [("Klicke einen Raum an, in der Liste oder auf der Karte. Er zeigt Nutzung, Wirkung und was sie hebt.",Fade)];  // ↳ Erster Schritt.
        var m=plan.Mood(room);var list=new List<(string,Color)>{($"Größe {Points(m.Size)}   ·   Licht {Points(m.Light)}   ·   Beläge {Points(m.Finish)}   ·   Schmuck {Points(m.Decor)}",Fade)};  // ↳ Vier Teilpunkte.
        foreach(var u in plan.UsesIn(room))list.Add(u.Ready?($"{u.Name}   ·   {u.Piece!.Label}",Ink):($"{u.Name}: {u.Missing}",Coral));  // ↳ Stück oder Grund je Nutzung.
        if(!plan.UsesIn(room).Any())list.Add(("Noch ohne Nutzung. Bett, Herd, Dusche, Esstisch oder Sessel im Reiter „Einrichten“ geben ihm eine.",Fade));  // ↳ Leerer Raum.
        if(plan.MoodAdvice(room) is {Length:>0} tip)list.Add((tip,Fade));  // ↳ Was die Wirkung noch hebt.
        return list;  // ↳ Mindestens zwei Zeilen.
    }  // ↳ Ende von LivingCard

    void LivingMarks(){  // ↳ Name und Wirkung je Raum, Umriss des gewählten Raums und nicht erreichbare Stücke im gewählten Geschoss.
        var plan=App.LivingPlan;int level=App.HouseLevel;float up=App.HouseLift;  // ↳ Gebautes Haus, Geschoss und seine Höhe.
        foreach(var item in plan.FurnitureOn(level))if(item.Kind.Access!=FurnitureAccess.None&&!plan.Reachable(item))FurnishOutline(item,Coral,.12f);  // ↳ Zugestellte Stücke rot wie beim Einrichten.
        for(int r=0;r<plan.RoomCount;r++){  // ↳ Jeder Raum des Geschosses ein Schild.
            if(plan.RoomLevel(r)!=level)continue;  // ↳ Räume anderer Geschosse sind ausgeblendet oder verdeckt.
            var cells=plan.RoomCells(r);bool blocked=plan.UsesIn(r).Any(u=>!u.Ready);  // ↳ Zellen und gesperrte Nutzung.
            if(r==App.LivingRoom)RoomOutline(plan,r,Mint,.16f);  // ↳ Gewählter Raum mit Fläche und Rand.
            string label=$"{plan.RoomName(r)}   ·   {plan.Mood(r).Name}";  // ↳ Name und Wirkung.
            Mark(new((float)cells.Average(c=>c.X)+.5f,up+1.2f,(float)cells.Average(c=>c.Z)+.5f),label,blocked?Coral:Pine,Milk,LabelFit(label,96));  // ↳ Koralle, solange eine Nutzung gesperrt ist.
        }  // ↳ Ende der Räume.
    }  // ↳ Ende von LivingMarks
}  // ↳ Ende der Wohnanzeige.
