using Bloom;  // ↳ Stellt die Beträge mit der üblichen Hofwährung dar.
using Godot;  // ↳ Zeigt das Landhaus mit dem echten Material der Fassadenbretter.
using System.Globalization;  // ↳ Formatiert Mengen mit Dezimalkomma.
namespace Tal;  // ↳ Verbindet die Gestaltungsansicht mit dem bestehenden Inspektor.

public static partial class Architecture  // ↳ Nur die Holzschalung erhält einen neuen Grundton.
{  // ↳ Beginn der Darstellung.
    static readonly Color[] originalBoards=[new("963f2e"),new("823327"),new("9c4434"),new("923a2c"),new("873a31")];  // ↳ Bewahrt die fünf ursprünglichen Hofvarianten.
    internal static Color BoardTone(int variant,WoodTone tone)=>tone switch{  // ↳ Die Farbfelder und die beleuchteten Bretter verwenden denselben Grundton.
        WoodTone.Original=>originalBoards[variant],WoodTone.Honig=>new("c48639"),WoodTone.Salbei=>new("859b74"),  // ↳ Warme und grüne Lasuren.
        WoodTone.Fjord=>new("3c7183"),WoodTone.Nuss=>new("684736"),WoodTone.Kreide=>new("e6dac4"),  // ↳ Blaue, braune und helle Lasuren.
        _=>throw new ArgumentOutOfRangeException(nameof(tone))  // ↳ Unbekannte Farben sind kein gültiger Anstrich.
    };  // ↳ Ende der Farbkarte.
    internal static ArrayMesh PaintedHome(Address home,HouseFinish? finish){  // ↳ Wird nur für eine bereits vorhandene Hausinstanz aufgerufen.
        if(finish==null||finish==new HouseFinish(finish.Site))return cache[("hut",home.ModelKey)];  // ↳ Alte und vollständig zurückgefärbte Höfe nutzen das unveränderte Grundmodell.
        var builder=new Builder();  // ↳ Eigene Geometrie verhindert Farbübernahme durch Katalog oder zweite Instanz.
        builder.VillageHouse(home.Form,home.Finish,finish);  // ↳ Die vorhandenen Fenster, Läden und Rahmen werden in derselben Reihenfolge erzeugt.
        return builder.Finish();  // ↳ Entwürfe werden nicht in den dauerhaften Modellvorrat aufgenommen.
    }  // ↳ Ende der instanzweisen Darstellung.
}  // ↳ Ende der Architektur.

public partial class WorldView  // ↳ Zeigt den Entwurf unmittelbar am Haus in der Spielwelt.
{  // ↳ Beginn der Vorschau.
    HouseFinish? finishPreview;  // ↳ Dieser Entwurf gehört ausschließlich zur aktuellen Ansicht.
    (Vector3 point,float distance,float pitch,float yaw,int? actor,float height,int bed,(Vector3 point,float distance,float pitch,float yaw)? work)? beforeStain;  // ↳ Merkt auch die bisher verfolgte Person und einen laufenden Nahblick.
    internal Mesh HouseMesh=>((MeshInstance3D)view[valley.Home.Id].model).Mesh;  // ↳ Die Renderprobe liest das tatsächlich aufgestellte Modell.
    internal void FaceHouse(HouseSide side,bool panelRight){  // ↳ Betrachtet die gewählte Wand von außen.
        beforeStain??=(Target,Distance,Pitch,Yaw,tracked,facadeHeight,closeBed,beforeWork);  // ↳ Beim Seitenwechsel bleibt der erste Ausgangsblick erhalten.
        Yaw=(int)side*Mathf.Pi*.5f-Mathf.DegToRad(valley.Home.Degrees)+.17f;  // ↳ Eine leichte Schräge zeigt auch die unberührte Nachbarseite.
        var offset=Vector3.Right.Rotated(Vector3.Up,Yaw)*(panelRight?1.15f:-1.15f);  // ↳ Die Kamera lässt auf der angedockten Seite Platz für den Inspektor.
        Focus(Locate(valley.Home)+offset,11.6f);facadeHeight=2.1f;Pitch=.26f;  // ↳ Hält auch auf schmalen Bildschirmen die ganze Wand im Blick.
    }  // ↳ Ende des Seitenwechsels.
    internal void ShowStain(HouseFinish? draft){  // ↳ Der Austausch betrifft nur das Netz der eigenen Instanz.
        finishPreview=draft;  // ↳ Ein zwischenzeitlicher Neuaufbau des Hauses behält den Entwurf.
        var house=valley.Home;  // ↳ Wählt die echte Hofadresse und damit das richtige ursprüngliche Rot.
        ((MeshInstance3D)view[house.Id].model).Mesh=Architecture.PaintedHome(valley.AddressOf(house),draft??valley.S.Finish);  // ↳ Alle Anbauten und der Standort bleiben erhalten.
        if(draft!=null||beforeStain is not {} saved)return;  // ↳ Solange die Ansicht offen ist, bleibt der Blick auf der gewählten Wand.
        Focus(saved.point,saved.distance);Pitch=saved.pitch;Yaw=saved.yaw;  // ↳ Abbruch und Auftrag führen zum vorigen Ausschnitt zurück.
        tracked=saved.actor;facadeHeight=saved.height;closeBed=saved.bed;beforeWork=saved.work;beforeStain=null;  // ↳ Stellt auch den vorherigen Verfolgungsmodus wieder her.
    }  // ↳ Ende der Vorschau.
}  // ↳ Ende der Weltansicht.

public partial class Hud  // ↳ Nutzt Tastatur, Skalierung und Sperrgründe des Hausinspektors.
{  // ↳ Beginn der Gestaltungsansicht.
    StainOffer? stain;  // ↳ Die Vorschau enthält das Angebot, das beim Bestätigen erneut geprüft wird.
    static readonly HouseSide[] houseSides=[HouseSide.Eingang,HouseSide.Rückseite,HouseSide.Links,HouseSide.Rechts];  // ↳ Zeigt gegenüberliegende Wände paarweise.
    static readonly WoodTone[] woodTones=Enum.GetValues<WoodTone>();  // ↳ Die Farbauswahl folgt der gespeicherten Palette.
    void SelectWall(HouseSide side){  // ↳ Ein Seitenwechsel übernimmt die bereits bezahlte Farbe dieser Wand.
        View.FaceHouse(side,panelOrigin.X+194*panelScale>=ScreenSize.X*.5f);  // ↳ Berücksichtigt die aktuelle Lage des Inspektors.
        if(stain?.Side==side&&stain.Before==V.HomeFinish)return;  // ↳ Erneutes Zentrieren nach dem Zoomen erhält die gewählte Farbe.
        ChooseStain(side,V.HomeFinish.At(side));  // ↳ Überträgt keinen unverbindlichen Entwurf auf weitere Flächen.
    }  // ↳ Ende der Seitenwahl.
    void ChooseStain(HouseSide side,WoodTone tone){  // ↳ Ermittelt Preis und Verbrauch vor der Änderung.
        stain=V.QuoteStain(V.Home.Id,side,tone);  // ↳ Kein Abbuchen beim Ausprobieren.
        View.ShowStain(stain.Preview);  // ↳ Zeigt die Auswahl auch bei fehlendem Geld.
    }  // ↳ Ende der Farbauswahl.
    internal bool CloseStain(){  // ↳ Verwirft einen Entwurf beim Abbruch oder Wechsel der Ansicht.
        if(stain==null)return false;  // ↳ Lässt die übrigen Handgriffe des Hauses unverändert.
        stain=null;View.ShowStain(null);ClearCursor();return true;  // ↳ Zeigt wieder die gespeicherten Wandfarben.
    }  // ↳ Ende des Abbruchs.
    void StainPanel(Site home){  // ↳ Die Vorschau bleibt im bestehenden Seitenfenster.
        var plan=stain!;  // ↳ Nur die Gestaltungsansicht besitzt eine offene Auswahl.
        Side("Haus   /   Vorschau","Holz lasieren",543);  // ↳ Der Weltblick bleibt neben dem Inspektor sichtbar.
        for(int i=0;i<houseSides.Length;i++){  // ↳ Die vier Ziele sind auch per Tab einzeln erreichbar.
            var side=houseSides[i];  // ↳ Die Aktion bindet immer die sichtbare Seite.
            ChoiceButton(Left+i%2*177,221+i/2*45,169,39,side.ToString(),()=>SelectWall(side),plan.Side==side,size:16,control:"Hausseite "+side,advice:"Zeigt die bisherige Lasur dieser Wand. Links und rechts gelten beim Blick auf den Eingang.");  // ↳ Kein Auftrag beim Wechsel der Blickrichtung.
        }  // ↳ Ende der Wandwahl.
        T("Bisher   ·   "+plan.Before.At(plan.Side),Left,326,Span,16,Green);  // ↳ Nennt den ursprünglichen Ton unabhängig von Schatten.
        int variant=V.AddressOf(home).Finish;  // ↳ Das Originalfeld verwendet den tatsächlichen Farbton des Hofs.
        for(int i=0;i<woodTones.Length;i++){  // ↳ Farbmuster tragen zusätzlich einen Namen und eine Auswahlmarkierung.
            var tone=woodTones[i];float x=Left+i%2*177,y=343+i/2*44;  // ↳ Die Reihenfolge bleibt über alle Höfe stabil.
            ChoiceButton(x,y,169,38,tone.ToString(),()=>ChooseStain(plan.Side,tone),plan.Tone==tone,size:16,control:"Lasur "+tone,advice:"Probiere den Farbton am Haus aus. Erst die Bestätigung kostet Geld.");  // ↳ Gleiche Eingabe für Maus und Tastatur.
            DrawCircle(new(x+21,y+19),11,Botanical.Brass,true,-1,true);  // ↳ Die Kontur hebt auch sehr dunkle und helle Töne hervor.
            DrawCircle(new(x+21,y+19),9,Architecture.BoardTone(variant,tone),true,-1,true);  // ↳ Die Muster behalten ihre echten Farben unabhängig von der gewählten Kontrastpalette.
        }  // ↳ Ende der Farbwahl.
        var q=V.QuoteStain(home.Id,plan.Side,plan.Tone);  // ↳ Prüft die Kasse auch während der Vorschau.
        var de=CultureInfo.GetCultureInfo("de-DE");  // ↳ Mengen erhalten ein Dezimalkomma und die dazugehörige Einheit.
        T($"{q.Area.ToString("0.00",de)} m²   ·   {q.Litres.ToString("0.0",de)} l Lasur",Left,491,Span,18,Ink);  // ↳ Nennt Fläche und enthaltene Materialmenge.
        T("Arbeit und Lasur   ·   "+Euro.Show(q.Price),Left,519,Span,17,Ink);  // ↳ Der Betrag enthält bereits den Materialanteil.
        string? blocked=!q.Ready?q.Reason:q.Before!=plan.Before?"Wähle die Hausseite erneut.":null;  // ↳ Verhindert Aufträge aus einer überholten Ansicht.
        Hint(blocked??"Der Auftrag gilt sofort und nur für diese Hausseite.",Left,548,Span,blocked==null?Fade:Rust,16,20);  // ↳ Zeigt die Wirkung oder einen konkreten Sperrgrund.
        Button(Left,602,138,40,"Abbrechen",()=>CloseStain(),size:16,control:"Lasur abbrechen",advice:"Schließt die Vorschau und verwirft den Entwurf kostenlos.");  // ↳ Zurück zum selben Haus ohne Kosten.
        Button(Left+146,602,201,40,"Jetzt lasieren",()=>{  // ↳ Nur dieser Handgriff darf den Dienst beauftragen.
            if(stain==plan&&App.Act(V.ApplyStain(q),true))CloseStain();  // ↳ Ein Doppelklick oder eine geänderte Auswahl kann nicht zweimal abbuchen.
        },blocked,primary:true,size:16,control:"Lasur beauftragen",advice:"Bezahlt Arbeit und Lasur für eine Wand. Dein Lager bleibt unverändert.");  // ↳ Die Kosten sind bereits vollständig im Angebot enthalten.
    }  // ↳ Ende der Vorschau.
}  // ↳ Ende der Hausgestaltung.
