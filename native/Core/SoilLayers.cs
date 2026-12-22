namespace Bloom;  // ↳ Der gemeinsame Boden hält die Bilanz neben der vorhandenen Beetfeuchte.

public sealed record SoilLayers(int Day,int Top,int Deep,int Inlet,int Down,int Rise,int Evaporation,int Shallow,int Roots,int Drain){  // ↳ Jede Einheit ist ein Zehntel Prozentpunkt des gesamten Beetvorrats.
    public int Upper=>Top+Inlet-Down+Rise-Evaporation-Shallow;  // ↳ Der Oberboden nimmt Wasser auf und gibt es an Tiefe, Luft und flache Wurzeln ab.
    public int Lower=>Deep+Down-Rise-Roots-Drain;  // ↳ Dieselbe Sickerung kommt unten an, Kapillarwasser fließt zurück.
    public int Rest=>Upper+Lower;  // ↳ Der Rest entspricht der tatsächlichen Feuchte nach der Nacht, vor neuem Regen.
    public bool Valid=>Day>=0&&Top is >=0 and <=400&&Deep is >=0 and <=600&&Inlet is >=0 and <=1000&&Top+Deep+Inlet<=1000&&  // ↳ Auch ein beschädigter Stand kann höchstens eine volle Reserve zuführen.
        Down>=0&&Down<=Top+Inlet&&Top+Inlet-Down<=400&&Deep+Down<=600&&Rise>=0&&Rise<=Deep+Down&&  // ↳ Nur vorhandenes Wasser kann die Schicht wechseln.
        Evaporation is >=0 and <=1000&&Shallow is >=0 and <=1000&&Roots is >=0 and <=600&&Drain is >=0 and <=50&&  // ↳ Der Hochbeetabfluss beträgt höchstens fünf Prozentpunkte.
        Upper is >=0 and <=400&&Lower is >=0 and <=600&&(Day!=0||Inlet+Down+Rise+Evaporation+Shallow+Roots+Drain==0);  // ↳ Eine Anfangslage beschreibt ausschließlich vorhandene Feuchte.
    public static SoilLayers Start(decimal wet){  // ↳ Ohne frühere Messung gleichmäßige Sättigung für beide Speichervolumen annehmen.
        int total=(int)(wet*10),top=total*4/10;  // ↳ Der Oberboden fasst vier Zehntel, der Unterboden sechs Zehntel.
        return new(0,top,total-top,0,0,0,0,0,0,0);  // ↳ Rundungsreste bleiben im Unterboden.
    }  // ↳ Ende der Anfangslage.
    public (int Upper,int Lower,int Down) Supply(int stored,int seep){  // ↳ Tagsüber zunächst nur den Überlauf, nachts zusätzlich langsame Sickerung verteilen.
        int top=stored-Lower;  // ↳ Die seit der letzten Nacht gespeicherte Gabe fließt oben ein.
        int down=Math.Min(600-Lower,Math.Max(top-400,Math.Min(seep,Math.Max(0,top-200))));  // ↳ Oberhalb halber Füllung sickert je Bodenart unterschiedlich viel nach.
        return (top-down,Lower+down,down);  // ↳ Den Schichtwechsel nur einmal verbuchen.
    }  // ↳ Ende der internen Verteilung.
    public SoilLayers Close(int day,int stored,int rest,int seep,int demand,bool deep,int drain){  // ↳ Die bereits wirksame Nachtentnahme zerlegen, ohne zusätzlichen Verbrauch zu buchen.
        var (top,low,down)=Supply(stored,seep);  // ↳ Erst versickert das aufgenommene Wasser.
        int loss=stored-rest,plant=Math.Min(loss,demand);  // ↳ Erfolgreiches Wachstum hat Vorrang vor Abfluss und Verdunstung.
        int roots=Math.Clamp(deep?plant*2/3:plant/4,Math.Max(0,plant-top),Math.Min(plant,low));  // ↳ Tiefwurzler nutzen bevorzugt den unteren Vorrat, wenn verfügbar.
        int shallow=plant-roots;  // ↳ Die übrige Entnahme entfällt auf den Oberboden.
        int outlet=Math.Min(drain,loss-plant),evap=loss-plant-outlet;  // ↳ Nur die tatsächlich verlorene Menge aufteilen.
        int extra=Math.Max(0,outlet-(low-roots));  // ↳ Bei trockenem Unterboden fließt Drainagewasser von oben nach.
        int up=Math.Max(0,evap-(top-shallow));  // ↳ Kapillarer Aufstieg deckt Verdunstung bei erschöpfter Oberfläche.
        return new(day,Upper,Lower,stored-Rest,down+extra,up,evap,shallow,roots,outlet);  // ↳ Zwischen beiden Schichten geht kein Tropfen verloren.
    }  // ↳ Ende der Nacht.
}  // ↳ Ende der Schichtbilanz.
