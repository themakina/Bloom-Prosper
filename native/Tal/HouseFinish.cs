using Bloom;  // ↳ Stellt die Beträge mit der üblichen Hofwährung dar.
using Godot;  // ↳ Zeigt das Landhaus mit dem echten Material der Fassadenbretter.
using System.Globalization;  // ↳ Formatiert Mengen mit Dezimalkomma.
namespace Tal;  // ↳ Verbindet die Gestaltungsansicht mit dem bestehenden Inspektor.

public static partial class Architecture  // ↳ Nur die Holzschalung erhält einen neuen Grundton.
{  // ↳ Beginn der Darstellung.
    internal static Color BoardTone(int rgb)=>new(((uint)rgb<<8)|255u);  // ↳ Die feste Deckkraft schützt die Schalung und ihre Schatten auch bei schwarzer Lasur.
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
        if(draft==null)ReturnFromStain();  // ↳ Verlässt die Hausvorschau nach Abbruch oder Zahlung.
    }  // ↳ Schließt die Darstellung der Hauswand ab.
    void ReturnFromStain(){  // ↳ Beide Gestaltungsansichten teilen denselben Rückweg.
        if(beforeStain is not {} saved)return;  // ↳ Ohne Ausgangsansicht ist keine Kamerafahrt nötig.
        Focus(saved.point,saved.distance);Pitch=saved.pitch;Yaw=saved.yaw;  // ↳ Abbruch und Auftrag führen zum vorigen Ausschnitt zurück.
        tracked=saved.actor;facadeHeight=saved.height;closeBed=saved.bed;beforeWork=saved.work;beforeStain=null;  // ↳ Stellt auch den vorherigen Verfolgungsmodus wieder her.
    }  // ↳ Ende der Vorschau.
}  // ↳ Ende der Weltansicht.

public partial class Hud  // ↳ Nutzt Tastatur, Skalierung und Sperrgründe des Hausinspektors.
{  // ↳ Beginn der Gestaltungsansicht.
    bool Designing=>stain!=null||chairPaint!=null||ChairDraft!=null;  // ↳ Auch beim Stellen bleibt die Terrasse frei von verdeckenden Objektkarten.
    ChairPart? sampledPart;  // ↳ Die Pipette darf nur auf gleichartige Stuhlteile übertragen.
    StainOffer? stain;  // ↳ Die Vorschau enthält das Angebot, das beim Bestätigen erneut geprüft wird.
    static readonly HouseSide[] houseSides=[HouseSide.Eingang,HouseSide.Rückseite,HouseSide.Links,HouseSide.Rechts];  // ↳ Zeigt gegenüberliegende Wände paarweise.
    int? sampledWood;  // ↳ Die Pipette merkt genau einen Farbwert für den aktuellen Besuch am Haus.
    (Site Terrace,int Target,ChairPart Part,int Rgb)? chairSample;  // ↳ Eine mitgenommene Farbe ist keine bezahlte Lasur und kein gespeicherter Entwurf.
    internal bool CarryChairSample(Site table,int part){  // ↳ Meldet nur eine tatsächlich übernommene Farbprobe an den Kartenwechsel zurück.
        chairSample=null;  // ↳ Ein Wechsel ohne gültige Probe verwirft jede ältere Übergabe.
        if(chairPaint is not {} from||part==from.Number&&ReferenceEquals(from.Before,table)||!ReferenceEquals(V.By(from.Before.Id),from.Before))return false;  // ↳ Ein absichtlich angeklicktes Teil einer anderen Terrasse ist ebenfalls zulässig.  // ↳ Nur das andere Möbel desselben unveränderten Tisches ist ein gültiges Ziel.
        if(sampledWood is not int rgb||sampledPart is not ChairPart material)return false;  // ↳ Ohne aufgenommene Farbe bleibt die gewöhnliche Kameraführung bestehen.
        if(ChairFinish.Kind(from.Number)!=ChairFinish.Kind(part)){  // ↳ Falsches Material niemals übertragen.
            App.Tell($"Die Pipette enthält {material}. Wähle ein gleiches Teil.");return false;  // ↳ Auch bei gleicher Grundfarbe keine andere Oberfläche streichen.
        }  // ↳ Bei gleicher Bauart prüft die Farbpalette zusätzlich die Fläche.
        chairSample=(table,part,material,rgb);return true;  // ↳ Erst Übertragen wendet die Farbe als Vorschau auf das passende Material an.
    }  // ↳ Schließt die Übergabe zwischen den Einzelkarten ab.
    void ReceiveChairSample(Site site,int number){  // ↳ Eine fremde Terrasse oder ein ersetztes Möbel dürfen keine Farbprobe erben.
        if(chairSample is {} sample&&ReferenceEquals(sample.Terrace,site)&&sample.Target==number){  // ↳ Die Identität schützt auch vor gleichen Nummern nach dem Laden.
            sampledWood=sample.Rgb;sampledPart=sample.Part;  // ↳ Die vorhandene Materialprüfung sperrt unpassende Ziele.
        }  // ↳ Ende der Zuordnung.
        chairSample=null;  // ↳ Erneutes Öffnen stellt keine verworfene Probe wieder her.
    }  // ↳ Ende der Farbübernahme.
    enum ColourTab { Farbfelder, Mischen, Zuletzt }  // ↳ Beide Gestaltungsfenster verwenden dieselben drei Ansichten.
    ColourTab colourTab;  // ↳ Die Auswahl verändert weder Farbton noch Zahlung.
    FacadePart? sampledFacade;  // ↳ Beim Übertragen Rahmen, Putz und Holz auch bei identischem Farbwert unterscheiden.
    bool stainDirty;  // ↳ Zeichnet die Vorschau bei einer tatsächlichen Farbänderung neu.
    readonly List<int> wallColours=[],plasterColours=[],trimColours=[],seatColours=[],frameColours=[],clothColours=[],poleColours=[],topColours=[],footColours=[],potColours=[];  // ↳ Trennt die bezahlten Farbtöne nach Flächenart im geladenen Hof.
    List<int> RecentPaint=>chairPaint?.Part switch{  // ↳ Die Auswahl der Fläche bestimmt die angebotenen Töne.
        ChairPart.Sitzfläche=>seatColours,ChairPart.Gestell=>frameColours,  // ↳ Stühle behalten getrennte Listen für Holz und Metall.
        ChairPart.Stoff=>clothColours,ChairPart.Mast=>poleColours,ChairPart.Platte=>topColours,ChairPart.Fuß=>footColours,ChairPart.Keramik=>potColours,_=>stain?.Part switch{FacadePart.Putz=>plasterColours,FacadePart.Rahmen=>trimColours,_=>wallColours}  // ↳ Zeigt die letzten Stofftöne, Mastlasuren oder Wandfarben am passenden Teil.
    };  // ↳ Ende der Flächenauswahl.
    internal void ForgetPaint(){  // ↳ Beim Laden bleiben die bezahlten Anstriche im Hof, die Auswahlhilfe beginnt leer.
        chairSample=null;  // ↳ Die Farbprobe verlässt den Hof nicht.
        wallColours.Clear();plasterColours.Clear();trimColours.Clear();seatColours.Clear();frameColours.Clear();clothColours.Clear();poleColours.Clear();topColours.Clear();footColours.Clear();potColours.Clear();  // ↳ Verhindert auch die Übernahme aus einem anderen Spielstand.
    }  // ↳ Ende der Sitzung.
    void RememberPaint(int rgb){  // ↳ Ordnet einen tatsächlich aufgetragenen Farbton dem richtigen Material zu.
        var list=RecentPaint;  // ↳ Bestimmt die Art vor dem Schließen des Entwurfs.
        list.Remove(rgb);list.Insert(0,rgb);  // ↳ Ein erneut verwendeter Ton rückt ohne Doppelung nach vorn.
        if(list.Count>4)list.RemoveAt(4);  // ↳ Vier Farbproben passen ohne zusätzliche Fensterhöhe.
    }  // ↳ Ende des Farbverlaufs.
    void FinishPaint(int rgb){  // ↳ Nur eine erfolgreiche Zahlung erreicht diese Stelle.
        if(ParasolDraft is {Style:{} style} plan){  // ↳ Ein Musterauftrag kann eine oder beide Stofffarben auftragen.
            var old=plan.Before.ChairColours.Style(plan.Before.Id);  // ↳ Vergleicht die Bahnen mit dem Zustand vor der Zahlung.
            for(int i=0;i<10;i++)if(old.Colour(i)!=style.Colour(i))RememberPaint(style.Colour(i));  // ↳ Unveränderte Farben gelangen nicht durch eine andere Bahn in den Verlauf.
        }else RememberPaint(rgb);  // ↳ Holz und Metall verwenden weiterhin genau einen Ton.
        CloseStain();  // ↳ Schließt den Auftrag und leert weiterhin die Pipette.
    }  // ↳ Ende des bezahlten Anstrichs.
    void SelectWall(HouseSide side){  // ↳ Ein Seitenwechsel übernimmt die bereits bezahlte Farbe dieser Wand.
        View.FaceHouse(side,panelOrigin.X+194*panelScale>=ScreenSize.X*.5f);  // ↳ Berücksichtigt die aktuelle Lage des Inspektors.
        if(stain?.Side==side&&stain.Before==V.HomeFinish)return;  // ↳ Erneutes Zentrieren nach dem Zoomen erhält die gewählte Farbe.
        var part=stain?.Part==FacadePart.Rahmen?FacadePart.Rahmen:V.HomeFinish.Wall(side);  // ↳ Beim Seitenwechsel den echten Belag zeigen. Die Rahmenwahl bleibt an den Fenstern.
        SelectSurface(side,part);  // ↳ Überträgt keinen unverbindlichen Entwurf auf weitere Flächen.
    }  // ↳ Ende der Seitenwahl.
    void SelectSurface(HouseSide side,FacadePart part){  // ↳ Die Auswahl verändert zunächst nur das Vorschaumodell.
        if(stain?.Side==side&&stain.Part==part&&stain.Before==V.HomeFinish)return;  // ↳ Erneutes Anklicken verwirft keine gemischte Farbe.
        int variant=V.AddressOf(V.Home).Finish;  // ↳ Originalschalung des eigenen Hauses verwenden.
        int rgb=part==FacadePart.Rahmen||part==V.HomeFinish.Wall(side)?V.HomeFinish.Sample(side,variant,part):HouseFinish.Pigment(variant,WoodTone.Original,part);  // ↳ Einen neuen Belag zunächst in seiner natürlichen Farbe zeigen.
        ChooseStain(side,WoodTone.Gemischt,rgb,part);  // ↳ Zahlungsansicht und Vorschaumodell teilen sich ein Angebot.
    }  // ↳ Bestätigte Wandfarbe und Rahmen bleiben erhalten.
    void ChooseStain(HouseSide side,WoodTone tone,int? rgb=null,FacadePart? surface=null){  // ↳ Ermittelt Preis und Verbrauch vor der Änderung.
        stain=V.QuoteStain(V.Home.Id,side,tone,rgb,surface??stain?.Part);  // ↳ Kein Abbuchen beim Ausprobieren.
        stainDirty=true;  // ↳ Zeichnet die neueste Auswahl beim nächsten Bild auch bei fehlendem Geld.
    }  // ↳ Ende der Farbauswahl.
    internal bool CloseStain(){  // ↳ Verwirft einen Entwurf beim Abbruch oder Wechsel der Ansicht.
        if(chairPaint==null)chairSample=null;  // ↳ Auch das Verlassen der Zielkarte ohne Gestaltung beendet den Wechsel.
        if(!Designing)return false;  // ↳ Lässt Esc außerhalb der Gestaltung seine bisherige Funktion.
        if(ChairDraft!=null){ChairDraft=null;DismissEdit();ChairMoveHint="";View.ShowChair(null);}  // ↳ Verwirft die Lagewahl und stellt die bestätigte Lage samt Kamera wieder her.
        else if(chairPaint!=null)View.ShowChair(null);else View.ShowStain(null);  // ↳ Farbentwürfe kehren zum eigenen Modell zurück.
        stain=null;chairPaint=null;sampledWood=null;sampledPart=null;sampledFacade=null;colourTab=ColourTab.Farbfelder;stainDirty=false;ClearCursor();return true;  // ↳ Leert auch die Pipette beim Verlassen.
    }  // ↳ Beendet den Entwurf.
    void ChooseRgb(int rgb){  // ↳ Leitet Farbfeld, Mischung und Pipette über dieselbe Vorschau.
        if(ParasolDraft is {Style:{} style} plan){  // ↳ Farbfelder, Verlauf und Pipette verwenden den gerade gewählten Stoffreiter.
            if(fabricTab==FabricTab.Stoff)ChooseFabric(plan,style with{Cloth=rgb});  // ↳ Behält Muster und Kontrast bei.
            else if(fabricTab==FabricTab.Kontrast)ChooseFabric(plan,style with{Contrast=rgb});  // ↳ Behält Muster und Hauptfarbe bei.
        }else if(chairPaint is {} c){chairPaint=V.QuoteChair(c.Before,c.Number,c.Part,rgb);stainDirty=true;}  // ↳ Andere Oberflächen behalten ihren eigenen Auftrag.
        else if(stain is {} wall)ChooseStain(wall.Side,WoodTone.Gemischt,rgb);  // ↳ Behält die Einordnung bekannter Wandfarben bei.
    }  // ↳ Ende des Abbruchs.
    void MixChannel(int shift,int value){  // ↳ Überschreibt genau einen Kanal der aktuellen Mischung.
        if(!Designing||ChairDraft!=null||colourTab!=ColourTab.Mischen||value is <0 or >255)return;  // ↳ Verzögerte Farbeingaben erreichen die Lagewahl nicht.
        int rgb=ParasolDraft?.Style is {} style&&fabricTab==FabricTab.Kontrast?style.Contrast:  // ↳ Schnelle Kanaländerungen lesen den jüngsten Entwurf des zweiten Farbtons.
            chairPaint?.Rgb??stain!.Preview.Sample(stain.Side,V.AddressOf(V.Home).Finish,stain.Part);  // ↳ Andere Farbziele behalten ihre bisherige Mischung.
        ChooseRgb((rgb&~(255<<shift))|(value<<shift));  // ↳ Ändert nur den ausgewählten Farbkanal.
    }  // ↳ Ende der Mischung.
    void WoodSample(float x,float y,int rgb){  // ↳ Zeigt im Kontrastmodus unveränderte Pigmentwerte.
        DrawCircle(new(x,y),10,Botanical.Brass,true,-1,true);  // ↳ Hebt sehr dunkle und sehr helle Töne vom Hintergrund ab.
        DrawCircle(new(x,y),8,Architecture.BoardTone(rgb),true,-1,true);  // ↳ Verwendet dieselbe Farbe wie das Haus vor der Beleuchtung.
    }  // ↳ Ende des Farbmusters.
    void StainColours(int original,int old,int rgb,int dy=0){  // ↳ Beide Ansichten teilen Farbfelder, Regler, Vergleich und Pipette.
        TabButton(Left,dy+303,111,36,"Farbfelder",()=>colourTab=ColourTab.Farbfelder,colourTab==ColourTab.Farbfelder,size:15,control:"Lasur Farbfelder",advice:"Zeigt den Originalton und fünf weitere Farben.");  // ↳ Behält beim Wechsel die laufende Mischung.
        TabButton(Left+118,dy+303,129,36,"Frei mischen",()=>colourTab=ColourTab.Mischen,colourTab==ColourTab.Mischen,size:15,control:"Lasur mischen",advice:"Mische Rot, Grün und Blau von 0 bis 255. Rechts kannst du Zahlen eingeben.");  // ↳ Öffnet die Regler und Zahlenfelder.
        TabButton(Left+254,dy+303,92,36,"Zuletzt",()=>colourTab=ColourTab.Zuletzt,colourTab==ColourTab.Zuletzt,size:15,control:"Lasur zuletzt",advice:"Zeigt bis zum Laden die letzten vier bezahlten Farben für diese Art von Fläche.");  // ↳ Auch bei leerer Liste erreichbar.
        if(colourTab==ColourTab.Zuletzt){  // ↳ Nutzt denselben Platz wie die Regler.
            var list=RecentPaint;  // ↳ Wechselt beim Anwählen eines anderen Teils mit.
            var target=chairPaint?.Part.ToString()??stain?.Part.ToString()??"Hauswand";  // ↳ Benennt die Reichweite direkt über den Farbfeldern.
            T($"{target} · bis zum Laden",Left,dy+363,Span,16,Ink);  // ↳ Erläutert die Dauer der Auswahlhilfe.
            if(list.Count==0)Hint("Hier erscheinen deine letzten vier bezahlten Farben.",Left,dy+393,Span,Fade,16,20);  // ↳ Eine bloße Vorschau legt keinen Eintrag an.
            for(int i=0;i<list.Count;i++){  // ↳ Die neueste Farbe steht oben links.
                int colour=list[i];float x=Left+i%2*177,y=dy+388+i/2*42;  // ↳ Die Schaltfläche bindet den Farbwert unabhängig von seiner Position.
                ChoiceButton(x,y,169,36,$"#{colour:X6}",()=>ChooseRgb(colour),rgb==colour,size:16,control:$"Farbton #{colour:X6}",advice:"Zeigt den Farbton am gewählten Teil. Prüfe den Preis vor der Bestätigung.");  // ↳ Verwendet dieselbe Vorschau und Kostenermittlung wie das Mischen.
                WoodSample(x+20,y+18,colour);  // ↳ Zeigt den gespeicherten Grundton ohne Schatten.
            }  // ↳ Ende der zuletzt bezahlten Farben.
        }else if(colourTab==ColourTab.Mischen){  // ↳ Alle drei Farbanteile erlauben sowohl Ziehen als auch eine genaue Zahl.
            RangeField("lasur.rot","Rot",Left,dy+346,Span,rgb>>16,0,255,n=>MixChannel(16,n));  // ↳ Oberste acht Bit.
            RangeField("lasur.gruen","Grün",Left,dy+388,Span,(rgb>>8)&255,0,255,n=>MixChannel(8,n));  // ↳ Mittlere acht Bit.
            RangeField("lasur.blau","Blau",Left,dy+430,Span,rgb&255,0,255,n=>MixChannel(0,n));  // ↳ Unterste acht Bit.
        }else for(int i=0;i<HouseFinish.Presets.Length;i++){  // ↳ Nennt die voreingestellten Farben zusätzlich zum Farbmuster.
            var tone=HouseFinish.Presets[i];float x=Left+i%2*177,y=dy+346+i/2*42;  // ↳ Unveränderte Reihenfolge der bisherigen sechs Töne.
            int colour=tone==WoodTone.Original?original:HouseFinish.Pigment(0,tone);  // ↳ Nur der Ausgangston hängt vom Bauteil ab.
            ChoiceButton(x,y,169,36,tone.ToString(),()=>ChooseRgb(colour),rgb==colour,size:16,control:"Lasur "+tone,advice:"Probiere den Farbton am gewählten Teil aus. Erst die Bestätigung kostet Geld.");  // ↳ Färbt ausschließlich die aktive Vorschau.
            WoodSample(x+20,y+18,colour);  // ↳ Zeigt den unbelichteten Grundton.
        }  // ↳ Ende der Palette.
        string? blocked=sampledWood==null?"Nimm mit der Pipette zuerst einen Farbton auf.":sampledFacade!=stain?.Part?$"Wähle wieder „{sampledFacade}“.":sampledPart!=chairPaint?.Part?$"Wähle wieder das Teil „{sampledPart}“.":null;  // ↳ Die Pipette darf nur gleichartige Teile übernehmen.
        WoodSample(Left+12,dy+486,old);T($"Alt  #{old:X6}",Left+30,dy+486,138,15,Fade);  // ↳ Die bisherige Mischung bleibt nachvollziehbar.
        WoodSample(Left+188,dy+486,rgb);T($"Neu  #{rgb:X6}",Left+206,dy+486,141,15,Ink);  // ↳ Die Kennung kann ohne Farberkennung verglichen werden.
        Button(Left,dy+505,169,37,"Pipette",()=>{sampledWood=rgb;sampledPart=chairPaint?.Part;sampledFacade=stain?.Part;},size:16,control:"Lasur aufnehmen",advice:"Merkt den Grundton ohne Licht und Schatten. Wähle eine weitere gleichartige Fläche und dort Übertragen.");  // ↳ Merkt sich auch einen offenen Entwurf.
        Button(Left+177,dy+505,169,37,"Übertragen",()=>{if(sampledFacade==stain?.Part&&sampledPart==chairPaint?.Part&&sampledWood is {} value)ChooseRgb(value);},blocked:blocked,size:15,control:"Lasur übertragen",  // ↳ Erfordert eine ausdrücklich gewählte passende Fläche.
            advice:$"Zeigt #{sampledWood:X6} nur als Vorschau. Erst die Bestätigung erteilt den Auftrag.");  // ↳ Trennt die Übernahme von der endgültigen Zahlung.
        if(sampledWood is {} sample)WoodSample(Left+195,dy+523,sample);  // ↳ Die Pipette zeigt auf einen Blick, welcher Farbton gespeichert ist.
    }  // ↳ Ende der Farbwahl.
    void StainPanel(Site home){  // ↳ Die Vorschau bleibt im bestehenden Seitenfenster.
        var plan=stain!;  // ↳ Nur die Gestaltungsansicht besitzt eine offene Auswahl.
        if(stainDirty){View.ShowStain(plan.Preview);stainDirty=false;}  // ↳ Erst nach den Eingaben für dieses Bild einmal neu aufbauen.
        Side("Haus   /   Vorschau","Fassade gestalten",674);  // ↳ Das Seitenfenster lässt Platz für die Werkzeugleiste.
        for(int i=0;i<houseSides.Length;i++){  // ↳ Die vier Ziele sind auch per Tab erreichbar.
            var side=houseSides[i];  // ↳ Die Aktion bindet immer die sichtbare Seite.
            ChoiceButton(Left+i%2*177,218+i/2*41,169,35,side.ToString(),()=>SelectWall(side),plan.Side==side,size:16,control:"Hausseite "+side,advice:"Zeigt den aktuellen Anstrich dieser Hausseite. Links und rechts gelten beim Blick auf den Eingang.");  // ↳ Kein Auftrag beim Wechsel der Blickrichtung.
        }  // ↳ Ende der Wandwahl.
        int variant=V.AddressOf(home).Finish;  // ↳ Das Originalfeld verwendet den tatsächlichen Farbton des Hofs.
        void Part(int i,FacadePart part,string help)=>ChoiceButton(Left+i*118,303,111,36,part.ToString(),  // ↳ Hausseite und Bauteil behalten ihre eigene Auswahl.
            ()=>SelectSurface(plan.Side,part),plan.Part==part,size:16,control:"Fassade "+part,advice:help);  // ↳ Auch mit der Tastatur erreichbar.
        Part(0,FacadePart.Holz,"Holzschalung mit sichtbaren Brettern. Der Belagwechsel kostet zusätzlich 4 € je m².");  // ↳ Bisherige Fassade bleibt als eigene Wahl erhalten.
        Part(1,FacadePart.Putz,"Mineralische Wandoberfläche bis zum Giebel. Der Belagwechsel kostet zusätzlich 4 € je m².");  // ↳ Den Wechsel vor der Mischfarbe erläutern.
        Part(2,FacadePart.Rahmen,"Nur die Fensterrahmen dieser Seite lackieren. Tür, Läden und Glas behalten ihr Aussehen.");  // ↳ Glas, Tür und Läden sind keine Rahmenfläche.
        StainColours(HouseFinish.Pigment(variant,WoodTone.Original,plan.Part),plan.Before.Sample(plan.Side,variant,plan.Part),plan.Preview.Sample(plan.Side,variant,plan.Part),43);  // ↳ Übergibt die drei Vergleichswerte für die gewählte Wand.
        var q=V.QuoteStain(home.Id,plan.Side,plan.Tone,plan.Rgb,plan.Part);  // ↳ Prüft die Kasse auch während der Vorschau.
        var de=CultureInfo.GetCultureInfo("de-DE");  // ↳ Mengen erhalten ein Dezimalkomma und die dazugehörige Einheit.
        T($"{q.Area.ToString("0.00",de)} m²   ·   {q.Litres.ToString("0.0",de)} l Farbe   ·   {Euro.Show(q.Price)}",Left,608,Span,17,Ink);  // ↳ Nennt Zielfläche, Materialmenge und Gesamtpreis.
        T($"Kasse   {Euro.Show(F.Money)}",Left,637,Span,17,Green);  // ↳ Beachtet zwischenzeitliche Ausgaben bis zur Vergabe.
        string? blocked=!q.Ready?q.Reason:q.Before!=plan.Before?"Wähle die Hausseite erneut.":null;  // ↳ Verhindert Aufträge aus einer überholten Ansicht.
        string detail=q.Cladding>0?$"Davon {Euro.Show(q.Cladding)} für den Wechsel zu {plan.Part}. Die Rahmen bleiben erhalten.":plan.Part==FacadePart.Rahmen?"Nur die Fensterrahmen dieser Seite werden lackiert.":"Farbe und Arbeit für die gewählte Wand. Der Belag bleibt erhalten.";  // ↳ Den Anteil der Umkleidung vor der Zahlung beziffern.
        Hint(blocked??detail,Left,662,Span,blocked==null?Fade:Rust,16,20);  // ↳ Erklärt den Direktauftrag oder nennt den Fehlbetrag.
        Button(Left,731,138,41,"Abbrechen",()=>CloseStain(),size:16,control:"Lasur abbrechen",advice:"Schließt die Vorschau und verwirft den Entwurf kostenlos.");  // ↳ Zurück zum selben Haus ohne Kosten.
        Button(Left+146,731,201,41,plan.Part==FacadePart.Holz?"Jetzt lasieren":"Jetzt streichen",()=>{  // ↳ Nur dieser Handgriff darf den Dienst beauftragen.
            if(stain==plan&&App.Act(V.ApplyStain(q),true))FinishPaint(V.HomeFinish.Sample(plan.Side,variant,plan.Part));  // ↳ Merkt erst nach erfolgreicher Zahlung den tatsächlichen Farbton der Wand.
        },blocked,primary:true,size:16,control:"Lasur beauftragen",advice:"Bezahlt nur die Arbeit und das Material am gewählten Teil. Dein Lager bleibt unverändert.");  // ↳ Die Kosten sind bereits vollständig im Angebot enthalten.
    }  // ↳ Ende der Vorschau.
}  // ↳ Ende der Hausgestaltung.
