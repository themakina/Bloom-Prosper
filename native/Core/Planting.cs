namespace Bloom;  // ↳ Ordnet die Typen dem Namensraum Bloom zu

/// <summary>One seed portion covers the normal pattern. Counts are gameplay units on a 2 m bed.</summary>
public readonly record struct Planting(int Across,int Rows,int Water,int N,int P,int K,int Portions,int Yield,int GradePenalty)  // ↳ Bündelt das Pflanzmuster und die zugehörigen Mengen für ein Referenzbeet von 4 m².
{  // ↳ Beginn von Planting
    int Count {get;init;}  // ↳ Speichert nur dann eine eigene Wurzelzahl, wenn die Fläche vom Standard abweicht.
    bool OtherDensity {get;init;}  // ↳ Setzpunkte verwenden die reguläre Dichte der Sorte.
    public int Plants=>Count>0?Count:Across*Rows;  // ↳ Für alte Höfe ohne Flächenangabe gilt weiterhin die Zahl der Plätze im Reihenraster.
    internal static bool ValidArea(double area)=>double.IsFinite(area)&&area>0&&area<=72*72;  // ↳ Flächenberechnung und Saatauftrag prüfen dieselben Grenzen.
    // Water is a moisture threshold. The soil volume, not that percentage,
    // scales with area. A packet is the smallest unit in the seed bank.
    public Planting On(double squareMetres){  // ↳ Rechnet das Standardmuster auf die nutzbare Fläche des einzelnen Bereichs um.
        if(squareMetres==4)return this;  // ↳ Behält die Spielbalance für bisherige 2 × 2 m große Beete bei.
        if(!ValidArea(squareMetres))throw new ArgumentOutOfRangeException(nameof(squareMetres));  // ↳ Weist ungültige Flächen ab, bevor sie in Saat- und Erntemengen einfließen.
        int Units(int n)=>Math.Max(1,(int)Math.Round(n*squareMetres/4,MidpointRounding.AwayFromZero));  // ↳ Rundet halbe Einheiten auf und garantiert mindestens eine Pflanze bzw. Ertragseinheit.
        return this with{Count=Units(Plants),Yield=Units(Yield),Portions=Math.Max(1,(int)Math.Ceiling(Portions*squareMetres/4-1e-8))};  // ↳ Skaliert Wurzeln und Ernte. Für Saatgut werden nur ganze Portionen aus dem Vorrat entnommen.
    }  // ↳ Ende von On
    public Planting WithSpots(int count){  // ↳ Rechnet die frei gewählten Pflanzen auf der bereits bemessenen Fläche ab.
        if(count==0)return this;  // ↳ Reihen behalten sämtliche Werte, auch bei älteren Spielständen.
        int capacity=Plants,packet=Across*Rows;  // ↳ Ein Saatpäckchen reicht für das reguläre Muster auf vier Quadratmetern.
        if(OtherDensity||count<0||count>capacity||packet<=0)throw new ArgumentOutOfRangeException(nameof(count));  // ↳ Keine Überbelegung und kein zusätzlicher Dichtebonus.
        int Need(int amount)=>(int)(((long)amount*count+capacity-1)/capacity);  // ↳ Rundet den anteiligen Nährstoffverbrauch nach oben, ohne aus null Bedarf einen Verbrauch zu machen.
        int portions=Math.Min(Portions,1+(count-1)/packet);  // ↳ Nur angebrochene Portionen zählen, höchstens so viele wie bei voller Belegung.
        int yieldUnits=Math.Max(1,(int)((long)Yield*count/capacity));  // ↳ Eine Teilbelegung liefert höchstens den entsprechenden Ertragsanteil, mindestens eine Einheit.
        return this with{Count=count,Portions=portions,Yield=yieldUnits,N=Need(N),P=Need(P),K=Need(K)};  // ↳ Die Feuchteschwelle im Boden bleibt sortenabhängig.
    }
    public int PitchCm=>(int)Math.Round(177d/Across);  // ↳ Berechnet den Spaltenabstand innerhalb der nutzbaren Breite des Standardbeets.
    public int RowCm=>(int)Math.Round(176d/Rows);  // ↳ Teilt die nutzbare Tiefe auf die Pflanzreihen auf.
    public static bool Valid(int density)=>density is >= -2 and <= 1;  // ↳ Erlaubt Einzelpflanzung und die drei vorgesehenen Reihenabstände.
    public static Planting For(Good crop,int density=0)  // ↳ Leitet Saat, Pflegebedarf und Ertrag aus der Kultur und dem gewählten Abstand ab.
    {  // ↳ Beginn von For
        if(!Valid(density)||crop.Days<1||crop.Across<2||crop.Rows<2)  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls !Valid(density)||crop.Days<1||crop…
            throw new ArgumentOutOfRangeException(nameof(density));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab
        // Wider spacing frees root space. More stems share a limited canopy on close rows.
        int Demand(int value)=>PhaseWater(value,density);  // ↳ Ändert den Pflegebedarf um ein Viertel pro Dichtestufe und rundet auf ganze Punkte.
        if(density==-2)return new(1,1,Demand(crop.Water),Demand(crop.N),Demand(crop.P),Demand(crop.K),1,1,0){OtherDensity=true};  // ↳ Reserviert genau einen Platz und eine Portion für die Einzelpflanzung.
        return new(crop.Across+density,crop.Rows,Demand(crop.Water),Demand(crop.N),Demand(crop.P),Demand(crop.K),  // ↳ Bei dichterer Pflanzung passen mehr Pflanzen in dieselbe Reihe.
            density>0?2:1,Math.Max(1,crop.Yield+density),density>0?1:0){OtherDensity=density!=0};  // ↳ Dichte Reihen benötigen zusätzliche Saat und tauschen etwas Güte gegen Menge.
    }  // ↳ Ende von For
    static int PhaseWater(int amount,int density)=>(amount*(100+25*density)+50)/100;  // ↳ Verwendet dieselbe Rundung für Vorschau und tatsächliches Wachstum.
    public static int StartWater(Good g,int density)=>PhaseWater(g.Peak>0?g.Emergence:g.Water,density);  // ↳ Die erste Nacht braucht bei gestuften Kulturen die Keimfeuchte.
    public static Planting For(Tile tile){  // ↳ Definiert For mit Rückgabetyp Planting
        var g=tile.Definition;  // ↳ Initialisiert g mit tile.Definition
        var p=For(g,tile.Density).On(tile.SquareMetres).WithSpots(tile.SpotCount);  // ↳ Wendet das Dichtemuster vor der Flächenumrechnung an.
        if(g.Peak==0)return p;  // ↳ Liefert p, falls g.Peak==0
        int target=tile.Round==0&&tile.Age==0?g.Emergence:tile.Age>=g.Days-1?g.Peak:g.Water;  // ↳ Wählt den Feuchtebedarf für Keimung, Reife oder normales Wachstum.
        return p with{Water=PhaseWater(target,tile.Density)};  // ↳ Passt nur die Zielfeuchte an. Die Literzahl ergibt sich aus der Beetfläche.
    }  // ↳ Ende von For
}  // ↳ Ende von Planting
