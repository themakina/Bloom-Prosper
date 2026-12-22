using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom für gemeinsame Hilfen des Spiels
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Reiter „Fertigkeiten“ der Hofchronik (BP-056.08, BP-094.07). Oben stehen die vier Fächer der Hofleitung mit
// Stufe, Erfahrung und Tempo, darunter alle Freischaltungen. Eine gewählte Freischaltung zeigt Nutzen,
// Voraussetzung und den Weg zu ihrem Ort. Die Seite liest nur und verändert den Hof nicht.
public partial class Hud  // ↳ Ergänzt Hud um den Reiter Fertigkeiten der Hofchronik
{  // ↳ Beginn von Hud
    const int SkillTab=6;  // ↳ Siebter Reiter der Hofchronik.
    int unlockChoice;  // ↳ Gewählte Zeile der Freischaltungen.
    internal float SkillFooterTop{get;private set;}  // ↳ Für die Proben: Oberkante der Fußzeile im Bild, die Liste endet darüber.
    // Schlüssel der gewählten Freischaltung, für Proben und den Rückweg von einer Meldung.
    internal string UnlockChoice=>SkillBook.Unlocks[Math.Clamp(unlockChoice,0,SkillBook.Unlocks.Length-1)].Key;  // ↳ Liest die Auswahl innerhalb des Katalogs.
    static readonly string[] skillIcons=["hoe","hen","kitchen","basket"];  // ↳ Bild je Fach in der Reihenfolge von SkillBook.Fields.
    static readonly string[] unlockIds=SkillBook.Unlocks.Select(u=>"Freischaltung "+u.Key).ToArray();  // ↳ Feste Namen der Zeilen, einmal gebildet statt in jedem Bild.
    const string SkillFooter="Erfahrung zählt nur für Arbeit, die du selbst erledigst. Angestellte lernen nach ihren eigenen Qualifikationen.";  // ↳ Grenze der Regel unter der Seite.

    // Öffnet den Reiter. Genannt werden kann eine Freischaltung über Schlüssel oder Titel oder eine Stufe wie
    // „Gärtnern Stufe 3“. Dann steht die Freischaltung dieser Stufe oder die nächste gesperrte des Fachs im Vordergrund.
    internal void OpenSkills(string name=""){  // ↳ Öffnet den Reiter und wählt eine Freischaltung über Schlüssel, Titel oder Fach und Stufe
        OpenChronicle(SkillTab);  // ↳ Öffnet Hofbuch und Chronik beim neuen Reiter.
        int pos=Array.FindIndex(SkillBook.Unlocks,u=>u.Key==name||u.Title==name);  // ↳ Sucht zuerst eine Freischaltung mit diesem Namen.
        if(pos<0&&Array.Find(SkillBook.Fields,f=>name.StartsWith(f.Name+" Stufe ",StringComparison.Ordinal)) is {} field){  // ↳ Sonst eine Stufe eines Fachs.
            int level=int.TryParse(name.AsSpan(field.Name.Length+7),out int n)?n:0;  // ↳ Liest die Stufe aus der Meldung.
            pos=Array.FindIndex(SkillBook.Unlocks,u=>u.Field==field.Key&&u.Level==level);  // ↳ Die Freischaltung genau dieser Stufe.
            if(pos<0)pos=Array.FindIndex(SkillBook.Unlocks,u=>u.Field==field.Key&&u.Level>level);  // ↳ Sonst die nächste des Fachs.
        }  // ↳ Ende der Suche über die Stufe.
        if(pos>=0)unlockChoice=pos;  // ↳ Ohne Treffer bleibt die bisherige Auswahl.
    }  // ↳ Ende von OpenSkills

    // Texte der Seite. Sie entstehen nur bei neuem Stand des Hofs, neuem Tag oder neuer Auszeichnung.
    (Valley V,int Revision,int Day,int Honours)? skillKey;  // ↳ Stand, zu dem die Texte gebildet wurden.
    SkillState[] skillRows=[];  // ↳ Die vier Fächer.
    UnlockState[] unlockRows=[];  // ↳ Alle Freischaltungen in der Reihenfolge des Katalogs.
    string[] skillLevels=[],skillWorks=[],skillPoints=[],skillRates=[],unlockDays=[],unlockHeads=[];  // ↳ Zeilen je Fach und je Freischaltung.
    string skillSince="",unlockCount="";  // ↳ Kopfzeilen der beiden Bereiche.
    void ReadSkills(){  // ↳ Baut die Texte nur neu, wenn sich Hof, Tag oder Auszeichnungen geändert haben
        var key=(V,V.Revision,F.Day,S.Chronicle?.Honours.Count??0);  // ↳ Arbeit, Tageswechsel und Auszeichnungen ändern die Seite.
        if(skillKey==key)return;  // ↳ Sonst bleiben die gebildeten Texte gültig.
        skillKey=key;  // ↳ Merkt den neuen Stand.
        skillRows=[..V.Skills()];unlockRows=[..V.Unlocks()];  // ↳ Liest Fächer und Freischaltungen aus dem Spielkern.
        skillLevels=[..skillRows.Select(s=>$"Stufe {s.Level}   ·   {s.Title}")];  // ↳ Stufe und Bezeichnung.
        skillWorks=[..skillRows.Select(s=>"Eigene Arbeit "+s.Field.Work)];  // ↳ Was im Fach zählt.
        skillPoints=[..skillRows.Select(s=>s.Ceiling==0?$"{s.Points} Erfahrung   ·   höchste Stufe":$"{s.Points} von {s.Ceiling} Erfahrung bis Stufe {s.Level+1}")];  // ↳ Weg zur nächsten Stufe.
        skillRates=[..skillRows.Select(s=>s.Level>0?$"+{s.Percent} % schneller":$"ab Stufe 1 +{SkillBook.Percent} % schneller")];  // ↳ Tempo der eigenen Arbeit im Fach.
        unlockDays=[..unlockRows.Select(u=>u.Open?$"seit Tag {u.Day}":"")];  // ↳ Tag der Freischaltung in der Zeile.
        unlockHeads=[..unlockRows.Select(u=>u.Open?$"FREIGESCHALTET AM TAG {u.Day}":"NOCH GESPERRT")];  // ↳ Zustand im Kopf der Beschreibung.
        skillSince=S.Skills is {} book?$"Erfahrung seit Tag {book.Since}":"Erfahrung entsteht mit deiner ersten eigenen Arbeit";  // ↳ Beginn der Erfahrung.
        unlockCount=$"{unlockRows.Count(u=>u.Open)} von {unlockRows.Length} freigeschaltet";  // ↳ Stand der Freischaltungen, mit demselben Wort wie der Kopf der Beschreibung („offen“ las sich wie „noch ausstehend“).
    }  // ↳ Ende von ReadSkills

    void SkillBoard(){  // ↳ Zeichnet vier Fächer, die Liste der Freischaltungen und die gewählte Freischaltung
        ReadSkills();  // ↳ Bildet die Texte bei Bedarf neu.
        T("Fertigkeiten der Hofleitung",546,208,440,23,Ink,false,true);  // ↳ Titel des Reiters.
        T(skillSince,1002,210,438,16,Green,false,false,true);  // ↳ Beginn der Erfahrung rechts im Kopf.
        for(int i=0;i<skillRows.Length;i++){  // ↳ Eine Karte je Fach, zwei nebeneinander.
            var s=skillRows[i];  // ↳ Fach dieser Karte.
            int x=i%2==0?546:1002,y=236+i/2*106,w=i%2==0?440:438;  // ↳ Gleiches Raster wie die Schwerpunkte.
            Box(x,y,w,96,Leaf,12);  // ↳ Ruhige Karte ohne Bedienung.
            Icon(skillIcons[i],x+34,y+34,40);  // ↳ Bild des Fachs.
            T(s.Field.Name,x+64,y+26,w-264,17,Ink,false,true);  // ↳ Name des Fachs.
            T(skillLevels[i],x+w-200,y+26,180,14,s.Level>0?Green:Fade,false,false,true);  // ↳ Stufe rechts oben.
            T(skillWorks[i],x+64,y+48,w-84,13,Fade);  // ↳ Was im Fach als Erfahrung zählt.
            Meter(x+22,y+64,w-44,s.Progress,Mint,true);  // ↳ Weg innerhalb der Stufe, wie die Wertungen auf dunkler Spur.
            T(skillPoints[i],x+22,y+82,w-210,13,Ink);  // ↳ Erfahrung und nächste Stufe.
            T(skillRates[i],x+w-182,y+82,160,13,s.Level>0?Green:Fade,false,false,true);  // ↳ Tempo der eigenen Arbeit.
        }  // ↳ Ende der Fächer.
        T("Freischaltungen",546,468,300,19,Ink,false,true);  // ↳ Kopf der Liste.
        T(unlockCount,786,470,200,15,Green,false,false,true);  // ↳ Anzahl der erreichten Freischaltungen, rechtsbündig über der Liste.
        unlockChoice=Math.Clamp(unlockChoice,0,unlockRows.Length-1);  // ↳ Hält die Auswahl im Katalog.
        int step=Math.Min(28,264/Math.Max(1,unlockRows.Length)),mid=(step-2)/2;  // ↳ Bis neun Zeilen wie bisher, mehr Zeilen rücken zusammen und enden acht Punkte über der Fußzeile, statt sie zu berühren.
        for(int i=0;i<unlockRows.Length;i++){  // ↳ Eine Zeile je Freischaltung.
            var u=unlockRows[i];int y=486+i*step,pos=i;  // ↳ Zeile und Platz in der Liste.
            var ink=RowFace(new(546,y,440,step-2),unlockIds[i],()=>unlockChoice=pos,i==unlockChoice);  // ↳ Auswahl wie in anderen Listen, mindestens 20 Pixel hoch.
            Sign(u.Open?"unlock":"lock",562,y+mid,15,u.Open?Mint:Sub);  // ↳ Offenes oder geschlossenes Schloss trägt den Zustand neben der Farbe.
            T(u.Def.Title,580,y+mid,250,15,ink,false,true);  // ↳ Titel der Freischaltung, mittig in der Zeile.
            if(u.Open)T(unlockDays[i],836,y+mid,136,13,Green,false,false,true);  // ↳ Offen: der Tag.
            else Meter(866,y+mid-3,106,u.Progress,Ochre,true);  // ↳ Gesperrt: der Weg zur näheren Bedingung.
        }  // ↳ Ende der Liste.
        var c=unlockRows[unlockChoice];  // ↳ Gewählte Freischaltung.
        Box(1002,466,438,270,Pine,18);  // ↳ Beschreibung rechts neben der Liste.
        T(unlockHeads[unlockChoice],1026,496,392,15,c.Open?Mint:Ochre);  // ↳ Zustand mit Tag.
        T(c.Def.Title,1026,532,392,25,Milk,false,true);  // ↳ Titel.
        Paragraph(c.Def.Benefit,1026,568,392,Sub,3,16,22);  // ↳ Nutzen in höchstens drei Zeilen.
        T("VORAUSSETZUNG",1026,646,392,14,Mint);  // ↳ Kopf der Bedingung.
        T(c.Need,1026,668,392,16,Milk);  // ↳ Fertigkeitsstufe, Rang oder beides.
        if(!c.Open)Meter(1026,686,392,c.Progress,Ochre,true);  // ↳ Fortschritt zur näheren Bedingung.
        var (label,go,missing)=UnlockPlace(c.Def);  // ↳ Weg zum Ort der Freischaltung.
        if(go!=null)LinkButton(1026,696,392,32,label,go,size:16,control:"Ort der Freischaltung",advice:$"Zu finden unter {c.Def.Where}.");  // ↳ Führt zum Ort.
        else T(missing,1026,712,392,15,Sub);  // ↳ Fehlt der Ort, steht der Grund an seiner Stelle.
        T(SkillFooter,546,766,894,16,Fade);SkillFooterTop=inked[^1].Position.Y;  // ↳ Grenze der Regel, ihre Oberkante im Bild für die Probe.
    }  // ↳ Ende von SkillBoard

    // Weg zum Ort einer Freischaltung. Fehlt der Ort auf dem Hof, steht statt des Wegs der Grund.
    (string Label,Action? Go,string Missing) UnlockPlace(Unlock u){  // ↳ Liefert den Weg zum Ort einer Freischaltung oder den Grund, warum es ihn noch nicht gibt
        switch(u.Path){  // ↳ Je Ort ein bestehendes Fenster.
            case "focus":return ("Schwerpunkte ansehen",()=>ChronicleSection(FocusTab),"");  // ↳ Reiter Schwerpunkte derselben Chronik.
            case "seedbank":return ("Saatgutbank öffnen",()=>OpenSeedBank(),"");  // ↳ Saatgutbank mit ihren Merkmalen.
            case "trade":return ("Handel öffnen",()=>App.Open("shop"),"");  // ↳ Verkauf und Transport beginnen im Handel.
            case "flock":  // ↳ Hühnerstall des eigenen Hofs.
                if(S.Sites.Find(b=>b.Kind=="coop"&&b.Owner==0) is {} coop)return ("Hühnerstall öffnen",()=>{App.Open("flock");App.Selected=coop.Id;},"");  // ↳ Öffnet den Stall.
                return ("",null,"Noch kein Hühnerstall auf dem Hof.");  // ↳ Ohne Stall nur der Grund.
            case "kitchen":  // ↳ Hofküche des eigenen Hofs.
                if(S.Sites.Find(b=>b.Kind=="kitchen"&&b.Owner==0) is {} kitchen)return ("Hofküche öffnen",()=>{App.Open("preserves");App.Selected=kitchen.Id;},"");  // ↳ Öffnet die Küche.
                return ("",null,"Noch keine Hofküche auf dem Hof.");  // ↳ Ohne Küche nur der Grund.
            case "fishery":  // ↳ Eigener Teich, sonst der Dorfsee.
                if((S.Sites.Find(b=>b.Kind=="pond"&&b.Owner==0)??S.Sites.Find(b=>b.Kind=="lake")) is {} pool)  // ↳ Angeln geht auch am Dorfsee.
                    return (pool.Kind=="pond"?"Teich öffnen":"Dorfsee öffnen",()=>{App.Open("fishery");App.Selected=pool.Id;},"");  // ↳ Öffnet das Gewässer.
                return ("",null,"Noch kein Teich und kein Dorfsee.");  // ↳ Ohne Gewässer nur der Grund.
            default:return ("",null,"");  // ↳ Unbekannte Wege zeigen nichts.
        }  // ↳ Ende der Fallunterscheidung.
    }  // ↳ Ende von UnlockPlace

    // Texte des Reiters und der Meldekarten, die an ihrem Platz nicht ungekürzt stehen. Die Probe erwartet keine.
    internal string[] SkillMisfits(){  // ↳ Listet Texte, die nicht in ihre Fläche passen, für die Probe
        var misfits=new List<string>();  // ↳ Gesammelte Befunde.
        void Fit(string text,Font font,int size,float width,string where){  // ↳ Misst eine Zeile in ihrer Schrift.
            float w=font.GetStringSize(text,fontSize:size).X;  // ↳ Breite in Pixeln.
            if(w>width)misfits.Add($"{where} · {text} ({w:0} von {width:0} px)");  // ↳ Zu breit.
        }  // ↳ Ende von Fit
        void Lines(string text,int size,float width,int most,string where){  // ↳ Misst einen Absatz.
            int n=WrappedLines(text,width,size);  // ↳ Zeilen nach der Regel von Paragraph.
            if(n>most)misfits.Add($"{where} · {text} ({n} statt höchstens {most} Zeilen)");  // ↳ Zu lang.
        }  // ↳ Ende von Lines
        foreach(var f in SkillBook.Fields){  // ↳ Jedes Fach auf der schmaleren Karte.
            Fit(f.Name,display,17,438-264,"Fach");  // ↳ Name.
            Fit("Eigene Arbeit "+f.Work,Body,13,438-84,"Arbeit");  // ↳ Was zählt.
            for(int level=1;level<SkillBook.Need.Length;level++){  // ↳ Jede Stufe als Meldung.
                Fit($"{f.Name} Stufe {level}",display,21,325,"Kartentitel");  // ↳ Titel der Meldekarte.
                Lines($"Jetzt {SkillBook.Titles[level]}: Die Arbeit {f.Work} geht dir {level*SkillBook.Percent} % schneller von der Hand.",16,368,2,"Karte");  // ↳ Text der Meldekarte.
            }  // ↳ Ende der Stufen.
        }  // ↳ Ende der Fächer.
        for(int level=0;level<SkillBook.Need.Length;level++){  // ↳ Stufe, Erfahrung und Tempo mit den größten Werten.
            Fit($"Stufe {level}   ·   {SkillBook.Titles[level]}",Body,14,180,"Stufe");  // ↳ Stufe rechts oben.
            Fit(level+1<SkillBook.Need.Length?$"{SkillBook.Need[level+1]-1} von {SkillBook.Need[level+1]} Erfahrung bis Stufe {level+1}":$"{SkillBook.Ceiling} Erfahrung   ·   höchste Stufe",Body,13,438-210,"Erfahrung");  // ↳ Erfahrung links unten.
            Fit(level>0?$"+{level*SkillBook.Percent} % schneller":$"ab Stufe 1 +{SkillBook.Percent} % schneller",Body,13,160,"Tempo");  // ↳ Tempo rechts unten.
        }  // ↳ Ende der Stufen.
        foreach(var u in V.Unlocks()){  // ↳ Jede Freischaltung in Liste, Beschreibung und Meldekarte.
            Fit(u.Def.Title,display,15,250,"Zeile");  // ↳ Titel in der Liste.
            Fit(u.Def.Title,display,25,392,"Titel");  // ↳ Titel der Beschreibung.
            Fit(u.Def.Title,display,21,325,"Kartentitel");  // ↳ Titel der Meldekarte.
            Lines(u.Def.Benefit,16,392,3,"Nutzen");  // ↳ Nutzen in der Beschreibung.
            Lines(u.Def.Benefit,16,368,2,"Karte");  // ↳ Nutzen auf der Meldekarte.
            Fit(u.Need,Body,16,392,"Voraussetzung");  // ↳ Bedingung.
            Fit($"Zu finden unter {u.Def.Where}",Body,15,368,"Ort");  // ↳ Zweite Zeile der Meldekarte.
            Fit($"FREIGESCHALTET AM TAG {9999}",Body,15,392,"Zustand");  // ↳ Zustand mit langem Tag.
            Fit($"seit Tag {9999}",Body,13,136,"Tag");  // ↳ Tag in der Zeile.
        }  // ↳ Ende der Freischaltungen.
        foreach(var label in new[]{"Schwerpunkte ansehen","Saatgutbank öffnen","Handel öffnen","Hühnerstall öffnen","Hofküche öffnen","Teich öffnen","Dorfsee öffnen"})  // ↳ Beschriftungen der Wege.
            Fit(label,strong,16,392-25,"Weg");  // ↳ Mit Pfeil vor der Beschriftung.
        Fit(SkillFooter,Body,16,894,"Fuß");  // ↳ Satz unter der Seite.
        Fit("Erfahrung entsteht mit deiner ersten eigenen Arbeit",Body,16,438,"Kopf");  // ↳ Kopf ohne Erfahrung.
        return [..misfits];  // ↳ Leer, wenn alles passt.
    }  // ↳ Ende von SkillMisfits
}  // ↳ Ende von Hud
