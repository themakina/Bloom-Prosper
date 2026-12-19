using Bloom;  // ↳ Nutzt die echten Saatmuster und die Bodenregeln des Spielkerns.
using Godot;  // ↳ Ordnet die vier Muster im selben Fenster an.
namespace Tal;  // ↳ Gehört zur nativen Hofansicht.

public partial class Hud  // ↳ Der Vergleich bleibt neben dem Beet und ändert keinen Hofauftrag.
{  // ↳ Beginn des Dichtevergleichs.
    bool densityView;  // ↳ Blendet anstelle der Saatliste die Auswirkungen ein.
    int densitySite;  // ↳ Ein im Vergleich angeklicktes Beet ist nur eine Rechengrundlage.
    static readonly string[] sowChoices=["Weit","Normal","Eng","Einzelexemplar","Anzahl"];  // ↳ Behält die bisherigen vier Kennungen und ergänzt die freie Stückzahl.
    static string PatternName(int value)=>sowChoices[value==-2?3:value+1];  // ↳ Ordnet den Dichtewert der deutschen Bezeichnung zu.
    internal bool CloseDensity(){  // ↳ Esc kehrt zur Kulturwahl zurück.
        if(!densityView)return false;  // ↳ Andere Fenster verarbeiten ihre eigene Rückkehr.
        densityView=false;return true;  // ↳ Die gewählte Kultur und Dichte bleiben erhalten.
    }  // ↳ Ende der Rückkehr.
    internal bool CompareBed(Vector2 position){  // ↳ Ein Weltklick im Vergleich löst niemals die Aussaat aus.
        if(!densityView)return false;  // ↳ Überlässt der normalen Saatansicht ihre bisherigen Klicks.
        if(App.ToCell(position) is Cell at&&V.At(at) is {Grows:true,Owner:0} site&&F.Find(site.Id) is {Crop:""})densitySite=site.Id;  // ↳ Rechnet alle vier Varianten auf derselben leeren Fläche.
        else App.Tell("Wähle für den Vergleich ein eigenes leeres Beet.");  // ↳ Das bisherige Vergleichsbeet bleibt bis zu einer gültigen Wahl erhalten.
        return true;  // ↳ Verbraucht auch einen Klick auf ungeeigneten Boden.
    }  // ↳ Ende des Flächenwechsels.
    void PickDensity(int index){  // ↳ Die Anzahl führt zur gezielten Verteilung im Beet.
        if(index==4){  // ↳ Die Stückzahl ist kein fünfter Wert der gespeicherten Dichte.
            if(seedArea!=0&&V.By(seedArea) is not {Kind:"bed",Owner:0})App.Tell("Wähle für einzelne Pflanzpunkte ein eigenes Freilandbeet.");  // ↳ Hält den Anbau unter Glas auf seinen zulässigen Mustern.
            else App.BeginPointSeeds(seedArea,true);  // ↳ Die Zahl lässt sich vor der Aussaat am tatsächlichen Ziel prüfen.
        }else App.Density=index==3?-2:index-1;  // ↳ Eine manuelle Auswahl gilt bis zur nächsten frischen Saatwahl.
    }  // ↳ Ende der Dichteauswahl.
    void DensityPanel(){  // ↳ Alle Folgen stammen aus derselben Rechnung wie Aussaat und Wachstum.
        var crop=App.Crop;var g=Valley.Content.Goods[crop];  // ↳ Hält die Kultur beim Wechsel des Musters fest.
        var plot=V.By(densitySite) is {Owner:0,Grows:true} b&&F.Find(b.Id) is {Crop:""}?b:null;  // ↳ Ein zwischenzeitlich belegtes oder entferntes Ziel fällt als Referenz weg.
        double area=plot?.Area??4;  // ↳ Kennzeichnet die Standardfläche ausdrücklich als Beispiel.
        Side("Garten   /   Aussaat","Pflanzdichte",614);  // ↳ Nutzt den bestehenden Seitenbereich der Saatliste.
        T(g.Name,Left,230,Span,19,Green,false,true);  // ↳ Bindet alle Werte sichtbar an die ausgewählte Kultur.
        string at=plot==null?"Beispiel · 4 m²":$"Beet {plot.BedNumber} · {area:0.##} m²";  // ↳ Nennt die tatsächliche Bezugsfläche.
        T(at+"   ·   Beet zum Vergleich anklicken",Left,255,Span,15,Fade);  // ↳ Erklärt den sicheren Weltklick.
        int line=0;  // ↳ Sortiert die vier Möglichkeiten nach wachsender Pflanzendichte.
        foreach(int d in new[]{-2,-1,0,1}){  // ↳ Das Einzelexemplar skaliert wie im Kern mit der tatsächlichen Fläche.
            var p=Planting.For(g,d).On(area);bool selected=App.Density==d;  // ↳ Nutzt dieselbe Mengenrundung wie die Reservierung.
            int y=272+line++*65;string name=PatternName(d);  // ↳ Jede Wahl erhält eine eigene Tastaturkennung.
            RowCard(new(Left,y,Span,61),"Dichte "+name,()=>App.Density=d,selected,  // ↳ Wählen verändert nur die Vorschau.
                tip:$"{name} · {p.Plants} Pflanzplätze · {p.Portions} Saatportionen · Grundernte {p.Yield} Stück pro Durchgang.",radius:Botanical.Control);  // ↳ Die Kurzwerte bleiben im Hinweis vollständig lesbar.
            var ink=selected?Milk:Ink;  // ↳ Verwendet die zum Auswahlhintergrund gehörige Schriftfarbe.
            T(d==-2&&p.Plants>1?"1 je 4 m²":name,Left+10,y+17,150,16,ink,false,true);  // ↳ Auf großen Beeten das flächenabhängige Einzelmuster von einem einzigen gesetzten Punkt unterscheiden.
            T($"{p.Plants} Plätze · {p.Portions} × Saat",Left+147,y+17,189,15,ink,false,false,true);  // ↳ Trennt die Pflanzenzahl vom tatsächlichen Saatverbrauch.
            int start=Planting.StartWater(g,d);  // ↳ Verwendet die Feuchteschwelle der ersten Wachstumsphase.
            T($"Start {start} % Feuchte  ·  Erntebasis {p.Yield}  ·  Güte {(p.GradePenalty>0?"−"+p.GradePenalty:"±0")}",Left+10,y+43,327,15,selected?Sub:Green);  // ↳ Der Gütewert beschreibt nur den Einfluss des Abstands.
        }  // ↳ Ende der vier Muster.
        var chosen=Planting.For(g,App.Density).On(area);  // ↳ Zeigt weitere Wirkungen des gerade gewählten Musters.
        var target=new Tile{Id=plot?.Id??0,Crop=crop,Density=App.Density,SquareMetres=area};  // ↳ Die Risikorechnung liest die Hochbeetkennung, sie verändert den Bestand nicht.
        string weeds=F.Options.Weeds?$"Unkraut {V.Game.WeedChance(target):0.#%}":"Unkraut aus";  // ↳ Berücksichtigt die aktuelle Spielregel und ein erhöhtes Beet.
        string nutrients=F.Options.Nutrients?$"N {chosen.N} · P {chosen.P} · K {chosen.K} je Wachstumstag":"Nährstoffe aus";  // ↳ Zeigt keine Kosten für deaktivierte Nährstoffregeln.
        T(nutrients+"  ·  "+weeds,Left,544,Span,15,Ink);  // ↳ Setzt Verbrauch und Unkrautrisiko zum Muster in Beziehung.
        T(App.Density==1&&F.Options.Nutrients?"Nährstoffmangel kann 1 Stück kosten.":"Wetter und Pflege beeinflussen die Ernte.",Left,566,Span,15,Fade);  // ↳ Verwechselt die Erntebasis nicht mit einer Zusage.
        var prefs=App.Desk;bool own=prefs.SeedOverrides.ContainsKey(crop);  // ↳ Persönliche Einstellungen werden ohne Hofdaten gespeichert.
        T($"Vorgabe  ·  {PatternName(prefs.RowDensity)}  ·  hier {PatternName(prefs.SeedDensity(crop))}",Left,590,Span,15,Green);  // ↳ Macht Ausnahmen direkt sichtbar.
        string? blocked=App.Density==-2?"Wähle Weit, Normal oder Eng für eine Reihenvorgabe.":null;  // ↳ Ein einmaliger Einzelanbau überschreibt keine Reiheneinstellung.
        Button(Left,607,169,35,"Für alle Kulturen",()=>{prefs.RowDensity=App.Density;App.PersistDesk();},blocked:blocked,size:15,  // ↳ Behält Ausnahmen anderer Kulturen beim Ändern der gemeinsamen Vorgabe.
            advice:"Im aktiven Profil speichern. Eigene Kulturvorgaben bleiben erhalten.");  // ↳ Erklärt, welche Wahl beim nächsten Öffnen gilt.
        Button(Left+177,607,170,35,"Für diese Kultur",()=>{prefs.SeedOverrides[crop]=App.Density;App.PersistDesk();},blocked:blocked,size:15,  // ↳ Eine Sonderregel gilt ausschließlich für die sichtbare Kultur.
            advice:"Diese Reihendichte für "+g.Name+" merken.");  // ↳ Verankert den Namen direkt an der Auswahl.
        Button(Left,651,169,39,"Vorgabe erben",()=>{prefs.SeedOverrides.Remove(crop);App.Density=prefs.RowDensity;App.PersistDesk();},  // ↳ Entfernt nur die Sonderregel dieser Kultur.
            blocked:own?null:"Diese Kultur verwendet bereits die gemeinsame Vorgabe.",size:15);  // ↳ Nennt den Grund, falls keine Ausnahme besteht.
        Button(Left+177,651,170,39,"Zur Saatwahl",()=>CloseDensity(),primary:true,size:16);  // ↳ Schließt den Vergleich ohne einen Auftrag zu erteilen.
        T("Speichert im aktiven Profil. Die Saat bleibt frei.",Left,709,Span,15,Fade);  // ↳ Unterscheidet eine persönliche Vorgabe von der Reservierung.
    }  // ↳ Ende des Dichtevergleichs.
}  // ↳ Ende der Saatansicht.
