using Bloom;  // ↳ Zeigt die vorhandene Kasse in Euro an.
using Godot;  // ↳ Nutzt das reale Terrassenmodell für die Vorschau.
using System.Globalization;  // ↳ Zeigt die Fläche mit deutschem Dezimalkomma.
namespace Tal;  // ↳ Erweitert das vorhandene Gestaltungswerkzeug.

public static partial class Architecture{  // ↳ Erstellt nur für eine individuell gestaltete Terrasse ein separates Modell.
    internal static ArrayMesh PaintedTerrace(int variant,ChairFinish colours){  // ↳ Die zwölf saisonalen Ausgangsmodelle bleiben unberührt.
        if(colours==ChairFinish.Original)return cache[("terrace",variant)];  // ↳ Nach Abbruch kann die gemeinsame Geometrie wiederverwendet werden.
        var builder=new Builder();builder.Terrace(variant,colours);return builder.Finish();  // ↳ Färbt ausschließlich die vorgesehenen Bauteile im bestehenden Modell.
    }  // ↳ Kein Farbentwurf verbleibt im gemeinsamen Modellspeicher.
}  // ↳ Schließt den Modellbau ab.

public partial class WorldView{  // ↳ Richtet die Ansicht auf den ausgewählten Stuhl.
    ChairOffer? chairPreview;  // ↳ Der Entwurf ist flüchtig und gehört nie zum Spielstand.
    internal Mesh ChairMesh(int id)=>((MeshInstance3D)view[id].model).Mesh;  // ↳ Erlaubt den Vergleich mit dem tatsächlich sichtbaren Tisch.
    internal static Vector3 ChairCentre(Site site,int number){  // ↳ Berechnet den Mittelpunkt aus den echten Modellmaßen.
        var chair=number==1?Architecture.TerraceChair:Architecture.OtherChair;  // ↳ Nutzt dieselben Platzkoordinaten wie beim Aufbau.
        var offset=Architecture.TerraceTable+new Vector3(chair.X,0,chair.Y);  // ↳ Die Drehung betrifft auch die versetzte Tischmitte.
        return Locate(site)+offset.Rotated(Vector3.Up,-Mathf.DegToRad(site.Degrees));  // ↳ Auch freie Drehwinkel behalten die Platznummer.
    }  // ↳ Liefert eine Position in der Spielwelt.
    internal void FaceChair(Site site,int number,ChairPart part,bool panelRight){  // ↳ Richtet die Kamera auf den gewählten Platz oder die passende Höhe des Schirms.
        beforeStain??=(Target,Distance,Pitch,Yaw,tracked,facadeHeight,closeBed,beforeWork);  // ↳ Alle Teilwechsel kehren zur selben Ausgangskamera zurück.
        if(number==ChairFinish.Parasol){  // ↳ Der Schirm steht mittig auf dem gedrehten Tisch.
            bool cloth=part==ChairPart.Stoff;  // ↳ Die Stoffbahnen sind über dem Tisch sichtbar, der Holzschaft darunter.
            Yaw=-Mathf.DegToRad(site.Degrees);  // ↳ Blickt zwischen den beiden Stühlen zum Mast.
            var centre=Locate(site)+Architecture.TerraceTable.Rotated(Vector3.Up,Yaw);  // ↳ Berücksichtigt den Versatz des Tischs auf der Terrasse.
            var shift=Vector3.Right.Rotated(Vector3.Up,Yaw)*(panelRight?1:-1)*(cloth?.63f:.18f);  // ↳ Hält das Ziel neben der Farbwahl frei.
            Focus(centre+shift,cloth?4.6f:1.26f);facadeHeight=cloth?2.16f:1.38f;Pitch=cloth?.85f:.22f;  // ↳ Zeigt oben das Stoffmuster und unten den Schaft ohne das Dach dazwischen.
            return;  // ↳ Vermeidet die Ausrichtung auf einen Stuhl.
        }  // ↳ Ende der Schirmansicht.
        Yaw=(number==1?.3f:-.3f)-Mathf.DegToRad(site.Degrees);  // ↳ Zeigt die Sitzfläche vom Terrassenzugang aus.
        var offset=Vector3.Right.Rotated(Vector3.Up,Yaw)*(panelRight?.25f:-.25f);  // ↳ Hält das bearbeitete Stück neben dem Inspektor sichtbar.
        Focus(ChairCentre(site,number)+offset,1.72f);facadeHeight=.48f;Pitch=.72f;  // ↳ Zeigt die Latten und das tragende Gestell gemeinsam.
    }  // ↳ Die Auswahl ändert nicht die Ausrichtung der Terrasse.
    bool UnderParasol(Vector3 eye){  // ↳ Nur die gezielte Nahansicht darf unter dem Schirm bleiben.
        if(chairPreview is not {} c||radius>1.8f||Follow||eye.Y-Look.Y>=1.8f)return false;  // ↳ Bei freiem Blick aus der Ferne bleibt die übliche Dachhöhe wirksam.
        var shape=c.Before.Shape;  // ↳ Die lokalen Koordinaten berücksichtigen auch die freie Drehung der Terrasse.
        bool OnDeck(Vector3 p){  // ↳ Ein Sicherheitsabstand hält die Kamera innerhalb der Terrassenfläche.
            var (x,z)=shape.Local(p.X,p.Z);return Math.Abs(x)<c.Before.Width*.5-.05&&Math.Abs(z)<c.Before.Depth*.5-.05;  // ↳ Auch an einem Nachbarhaus liegt das Auge noch auf dem eigenen Platz.
        }  // ↳ Schließt die Prüfung in Tischkoordinaten ab.
        return OnDeck(eye)&&OnDeck(Look);  // ↳ Die ganze Sichtlinie liegt innerhalb desselben rechteckigen Grundrisses.
    }  // ↳ Außerhalb gelten weiterhin alle übrigen Dachabstände.
    internal void ShowChair(ChairOffer? draft){  // ↳ Aktualisiert nur die sichtbare Instanz, ohne weitere Knoten anzulegen.
        var site=(draft??chairPreview)?.Before;chairPreview=draft;  // ↳ Bei Abbruch gilt noch die Kennung des alten Entwurfs.
        if(site!=null&&valley.By(site.Id) is {} current&&view.TryGetValue(site.Id,out var entry))  // ↳ Ein abgebauter Tisch wird niemals wiederhergestellt.
            ((MeshInstance3D)entry.model).Mesh=Architecture.PaintedTerrace(valley.F.Season*3+site.Id%3,draft?.Preview??current.ChairColours);  // ↳ Verwendet nach Abbruch die tatsächlich bezahlten Farben.
        if(draft==null)ReturnFromStain();  // ↳ Kehrt nach Abbruch und Zahlung zum Ausgangsblick zurück.
    }  // ↳ Beendet die Vorschau.
}  // ↳ Die Ansicht hält keine dauerhaften Farben.

public partial class Hud{  // ↳ Teilt den Farbmischer mit der bestehenden Hausansicht.
    ChairOffer? chairPaint;  // ↳ Hält genau einen unbezahlten Oberflächenentwurf.
    void SelectChair(Site site,int number,ChairPart part){  // ↳ Ein Wechsel wählt die bezahlte Farbe des neuen Ziels.
        View.FaceChair(site,number,part,panelOrigin.X+194*panelScale>=ScreenSize.X*.5f);  // ↳ Zentriert das gewählte Teil neben dem offenen Fenster.
        if(chairPaint is {} previous&&previous.Before==site&&previous.Number==number&&previous.Part==part)return;  // ↳ Ein erneuter Klick richtet nur die Kamera aus.
        chairPaint=V.QuoteChair(site,number,part,site.ChairColours.Sample(number,part,site.Id));stainDirty=true;  // ↳ Verwirft die vorherige Vorschau ohne die Pipette zu leeren.
    }  // ↳ Beendet die Auswahl.
    void ChairPanel(Site site){  // ↳ Zeigt beide festen Plätze und die jeweils zwei bearbeitbaren Teile.
        var plan=chairPaint!;  // ↳ Der Inspektor ruft das Fenster nur mit gewähltem Platz auf.
        if(stainDirty){View.ShowChair(plan);stainDirty=false;}  // ↳ Fasst mehrere Reglerbewegungen eines Bildes zusammen.
        bool shade=plan.Number==ChairFinish.Parasol;  // ↳ Im selben Fenster gibt es zwei Plätze und einen Schirm.
        Side($"Vorschau · #{site.Id}",shade?"Schirm gestalten":"Stuhl gestalten",630);  // ↳ Zeigt die gerade gewählte Art.
        for(int i=0;i<2;i++){  // ↳ Die Stuhlwahl bleibt mit beiden Teilen erreichbar.
            int number=i+1;  // ↳ Bindet jede Nummer einzeln an die Schaltfläche.
            ChoiceButton(Left+i*118,218,110,35,"Stuhl "+number,()=>SelectChair(site,number,shade?ChairPart.Sitzfläche:plan.Part),number==plan.Number,size:16,control:"Stuhl "+number,advice:number==(site.ChairColours.SecondChair==true?2:1)?"Zeigt den Pausenplatz. Ein Wechsel verwirft den Entwurf.":"Zeigt den gegenüberliegenden Stuhl. Ein Wechsel verwirft den Entwurf.");  // ↳ Beim Wechsel vom Schirm beginnt die Wahl am Sitz.
        }  // ↳ Ende der Stuhlwahl.
        ChoiceButton(Left+236,218,110,35,"Schirm",()=>SelectChair(site,ChairFinish.Parasol,shade?plan.Part:ChairPart.Stoff),shade,size:16,control:"Schirm",advice:"Zeigt die farbigen Stoffbahnen oder den Holzmast am gewählten Tisch.");  // ↳ Nimmt keinen Ton von einem Stuhl mit.
        void Surface(float x,ChairPart part,string advice){  // ↳ Die zweite Reihe zeigt genau die beiden möglichen Oberflächen.
            ChoiceButton(x,259,169,35,part.ToString(),()=>SelectChair(site,plan.Number,part),plan.Part==part,size:16,control:(shade?"Schirm ":"Stuhl ")+part,advice:advice);  // ↳ Ein Teilwechsel wählt den tatsächlich bezahlten Farbton.
        }  // ↳ Ende der Teilauswahl.
        if(shade){  // ↳ Stoff und Mast brauchen unterschiedliche Materialien.
            Surface(Left,ChairPart.Stoff,"Färbt die fünf farbigen Bahnen und ihren Volant. Die hellen Bahnen und Nähte bleiben erhalten.");  // ↳ Erklärt den zweifarbigen Schirm.
            Surface(Left+177,ChairPart.Mast,"Lasiert den hölzernen Mast. Streben, Beschläge und Tisch bleiben unverändert.");  // ↳ Trennt den Schaft von der restlichen Konstruktion.
        }else{  // ↳ Der Stuhl behält seine beiden bisherigen Oberflächen.
            Surface(Left,ChairPart.Sitzfläche,"Lasiert nur die sieben Sitzlatten. Die Lehne bleibt im Original.");  // ↳ Bezieht sich auf den gewählten Sitz.
            Surface(Left+177,ChairPart.Gestell,"Lackiert nur das Metallgestell. Beschläge und Füße behalten ihre Farben.");  // ↳ Bezieht sich auf das gewählte Gestell.
        }  // ↳ Ende der zweiten Reihe.
        StainColours(ChairFinish.Original.Sample(plan.Number,plan.Part,site.Id),plan.Before.ChairColours.Sample(plan.Number,plan.Part,site.Id),plan.Rgb);  // ↳ Nutzt beim Wiederherstellen genau die ursprüngliche Stoffvariante dieser Terrasse.
        var q=V.QuoteChair(plan.Before,plan.Number,plan.Part,plan.Rgb);  // ↳ Prüft die aktuelle Kasse und den bisherigen Zustand vor der Freigabe.
        T($"{q.Area.ToString("0.00",CultureInfo.GetCultureInfo("de-DE"))} m² · {q.Ml} ml {q.Material} · {Euro.Show(q.Price)}",Left,565,Span,17,Ink);  // ↳ Der Endpreis gilt für genau eine Oberfläche.
        T($"Kasse   {Euro.Show(F.Money)}",Left,594,Span,17,Green);  // ↳ Vergleicht den Auftrag mit dem aktuellen Restbetrag.
        string? blocked=q.Ready?null:q.Reason;  // ↳ Sperrt unbezahlbare oder unveränderte Töne.
        Hint(blocked??$"{q.Target} · {q.Part}. Der Preis enthält Arbeit und {q.Material}.",Left,619,Span,blocked==null?Fade:Rust,16,20);  // ↳ Der Dienst braucht keine eigene Lagerware.
        Button(Left,688,138,41,"Abbrechen",()=>CloseStain(),size:16,control:"Lasur abbrechen",advice:"Verwirft den Entwurf und leert die Pipette.");  // ↳ Stellt die bezahlten Farben wieder her.
        Button(Left+146,688,201,41,q.Part==ChairPart.Stoff?"Jetzt färben":"Jetzt streichen",()=>{  // ↳ Nur hier kann der Auftrag Geld kosten.
            if(chairPaint==plan&&App.Act(V.ApplyChair(q),true))FinishPaint(q.Rgb);  // ↳ Merkt die bezahlte Farbe nur für diese Art von Stuhlteil und schließt die Vorschau.
        },blocked,primary:true,size:16,control:shade?"Schirm beauftragen":"Stuhl beauftragen",advice:"Bezahlt nur das gewählte Teil. Der Lagerbestand bleibt unverändert.");  // ↳ Bindet die Freigabe an genau den angezeigten Stuhl oder Schirm.
    }  // ↳ Schließt die Terrassenansicht ab.
}  // ↳ Die Bedienung verändert weder Pausenzeit noch Sitzposition.
