using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Bloom;  // ↳ Ordnet die Typen dem Namensraum Bloom zu

public readonly record struct Job(string Tool,Point Point,int Id=0,string Choice="",bool Diag=false){  // ↳ Verbindet die Tätigkeit mit ihrem Ziel.
    public int Density {get;init;}  // ↳ Bezeichnet die gewünschte Reihendichte.
    public int Carry {get;init;}  // ↳ Begrenzt die Entnahme bei einer Teilernte.
    public int SpotCount {get;init;}  // ↳ Enthält nur bei Punktsaat die Anzahl tatsächlich gesetzter Pflanzen.
}
// Optional site model for spatial clients. All crop accounting stays in Game.
public readonly record struct GrowthImpact(int Missing,int Grade,int Evaporation,bool Paused);  // ↳ Definiert den Datensatz GrowthImpact

public sealed partial class Game  // ↳ Definiert die Klasse Game
{  // ↳ Beginn von Game
    // Spatial farms apply rainfall to exposed soil at dawn. The original flat farm
    // retains its weather shortcut and sprinkler rules.
    public bool RainStoredInSoil {get;init;}  // ↳ Definiert die Eigenschaft RainStoredInSoil vom Typ bool
    public Func<Tile,bool>? RaisedBed {get;init;}  // ↳ Definiert die Eigenschaft RaisedBed vom Typ Func<Tile,bool>?
    public const int RaisedDrain=5;  // ↳ Initialisiert RaisedDrain mit 5
    public Action<Tile,decimal,decimal,bool>? SoilNight {get;init;}  // ↳ Die räumliche Simulation erhält die echte Entnahme nur beim Abschluss einer Nacht.
    public Func<Tile,GrowthImpact>? Conditions {get;init;}  // ↳ Definiert die Eigenschaft Conditions vom Typ Func<Tile,GrowthImpact>?
    // Optional regional chain for spatial clients. Daybreak runs once per closed day, after the
    // weather has changed and before the price change is recorded. Scarcity is a surcharge in
    // percent. Neither hook may draw from the farm's random sequence.
    public Action<Report>? Daybreak {get;init;}  // ↳ Definiert die Eigenschaft Daybreak vom Typ Action<Report>?
    // Wochenmarkt: Waren mit WeeklyDemand sind am Tag nach dem Abschluss von closing gefragter, freitags und samstags um
    // 12 %, montags um 8 % weniger. Dieselbe Regel gilt in der Nacht des Kerns und in der Börse im Tal (BP-066.11).
    public static double WeekdayDemand(int closing)=>closing%7 is 4 or 5?1.12:closing%7==0?.92:1;  // ↳ Wochentag des Folgetags (closing%7, 0 ist Montag): Freitag und Samstag 1,12, Montag 0,92, sonst 1.
    public Func<string,int>? Scarcity {get;init;}  // ↳ Definiert die Eigenschaft Scarcity vom Typ Func<string,int>?
    public Func<int,double>? WeatherDraw {get;init;}  // ↳ Die Region kann den Wetterwert für einen bestimmten Spieltag unabhängig vom Hofbetrieb liefern.
    GrowthImpact Impact(Tile t)=>Conditions?.Invoke(t)??default;  // ↳ Impact liefert Conditions?.Invoke(t… oder ersatzweise default
    public int Moisture(Tile t)=>t.Water||!RainStoredInSoil&&(S.Weather=="rain"||S.Tiles.Any(o=>o.Kind=="sprinkler"&&(o.Pos-t.Pos).Cells<=1.55))  // ↳ Moisture liefert je nach t.Water||!RainStoredInSoi… entweder 100 oder S.Options…
        ?100:S.Options.Reserve?t.Soil.Moisture:0;  // ↳ Ergänzt die Deklaration von Moisture
    public decimal ExactMoisture(Tile t){  // ↳ Definiert ExactMoisture mit Rückgabetyp decimal
        int wet=Moisture(t);  // ↳ Initialisiert wet mit Moisture(t)
        return S.Options.Reserve&&wet<100?t.Soil.ExactMoisture:wet;  // ↳ Liefert je nach S.Options.Reserve&&wet<10… entweder t.Soil.ExactMoist… oder wet
    }  // ↳ Ende von ExactMoisture
    public bool Wet(Tile t)=>Moisture(t)>=(t.Crop==""?100:Planting.For(t).Water);  // ↳ Wet liefert Moisture(t)>=(t.Crop==""?100:Planting.For…
    public bool Rotation(Tile t,string crop)=>t.Last!=""&&Book.Goods[t.Last].Family!=Book.Goods[crop].Family;  // ↳ Rotation liefert t.Last!=""&&Book.Goods[t.Last].Family!…
    // Estimate through the next harvest assuming no further fertiliser. At maturity
    // only the real deficit recorded by Grow matters. Never lose the basic harvest.
    public int HarvestUnits(Tile t)=>t.Crop==""?0:ProjectedYield(t,Impact(t).Missing);  // ↳ HarvestUnits liefert je nach t.Crop=="" entweder 0 oder ProjectedYield(t…

    // Gleiche Pflanzdichte, Nährstoffgrenze und Mindesternte auch für den
    // Vergleich mit einem anderen Standortverlust. Keine Bestandsänderung.
    public int ProjectedYield(Tile t,int local)=>t.RemainingCrop>0?t.RemainingCrop:CycleYield(t,local);  // ↳ Auf dem Beet ist nur der noch nicht geerntete Rest verfügbar.
    internal int CycleYield(Tile t,int local){  // ↳ Vergleicht Standortverluste über dieselbe ganze Kulturrunde, auch nach der ersten Ladung.
        if(t.Crop=="")return 0;  // ↳ Auf einem freien Beet steht keine Ernte.
        var pattern=Planting.For(t);  // ↳ Initialisiert pattern mit Planting.For(t)
        if(t.Density<=0||!S.Options.Nutrients)return Math.Max(1,pattern.Yield-local);  // ↳ Liefert den größeren Wert aus (1,pattern.Yield-local), falls t.Density<=0||!S.Options.Nutrients
        var s=t.Soil;  // ↳ Initialisiert s mit t.Soil
        int left=Math.Max(0,Book.Goods[t.Crop].Days-t.Age);  // ↳ Initialisiert left mit den größeren Wert aus (0,Book.Goods[t.Crop].Days-t.Age)
        bool shortfall=s.Deficit||s.N<pattern.N*left||s.P<pattern.P*left||s.K<pattern.K*left;  // ↳ Initialisiert shortfall mit s.Deficit||s.N<pattern.N*left||s.P<pattern…
        return Math.Max(1,pattern.Yield-local-(shortfall?1:0));  // ↳ Liefert den größeren Wert aus (1,pattern.Yield-local-(shortfall?1:0))
    }  // ↳ Ende von ProjectedYield
    public double WeedChance(Tile t){  // ↳ Ermittelt das nächtliche Unkrautrisiko unter Berücksichtigung der Beetart.
        if(!S.Options.Weeds||t.Crop==""||t.Weed||t.Ready)return 0;  // ↳ Liefert 0, falls !S.Options.Weeds||t.Crop==""||t.Weed||t…
        // More exposed soil between rows leaves more space for weeds. Keep
        // the same random draw and original probability at normal spacing.
        var g=Book.Goods[t.Crop];  // ↳ Initialisiert g mit Book.Goods[t.Crop]
        double chance=t.Density==-2?.20:.115*((double)g.Across/(g.Across+t.Density));  // ↳ Initialisiert chance mit je nach t.Density==-2 entweder .20 oder .115*((double)g…
        return RaisedBed?.Invoke(t)==true?chance*.5:chance;  // ↳ Liefert je nach RaisedBed?.Invoke(t)=… entweder chance*.5 oder chance
    }  // ↳ Ende von WeedChance
    // Both the forecast and the actual growth step use this water balance.
    public decimal NightMoisture(Tile t,decimal stored,bool grows,int evaporation){  // ↳ Trennt Verdunstung und zusätzlichen Feuchteverlust wachsender Hochbeete.
        if(!S.Options.Reserve)return 0;  // ↳ Liefert 0, falls !S.Options.Reserve
        int use=grows?Planting.For(t).Water:t.Crop==""?25:15;  // ↳ Initialisiert use mit je nach grows entweder Planting.For(t)… oder t.Crop==""?25:15
        if(grows&&RaisedBed?.Invoke(t)==true)use+=RaisedDrain;  // ↳ Ergänzt use um RaisedDrain, falls grows&&RaisedBed?.Invoke(t)==true
        return Math.Max(0,stored-use-evaporation);  // ↳ Liefert den größeren Wert aus (0,stored-use-evaporation)
    }  // ↳ Ende von NightMoisture
    public int Grade(Tile t)=>GradeWith(t,Impact(t).Grade);  // ↳ Grade liefert GradeWith(t,Impact(t).Grade)
    // Dieselbe Güte bei einem anderen Standorteinfluss, etwa ohne einen belegten Schaden. Keine Bestandsänderung.
    public int GradeWith(Tile t,int site)=>Math.Clamp(1-(t.Crop==""?0:Planting.For(t).GradePenalty)+(t.Feed?1:0)+(Rotation(t,t.Crop)?1:0)-Math.Min(t.Care,2)  // ↳ GradeWith liefert den begrenzten Wert aus (1-(t.Crop==""?0:Planting.For(t)…
        -(S.Options.Nutrients&&t.Soil.Deficit?1:0)-(t.Exposure>=2?1:0)-CabbagePenalty(t)+site,0,2);  // ↳ Kohl aus einer Aussaat in der Kohlpause verliert zusätzlich eine Stufe.
    public string Advice(Tile t,string crop)=>Advice(t,crop,0);  // ↳ Advice liefert Advice(t,crop,0)
    public string Advice(Tile t,string crop,int density){  // ↳ Definiert Advice mit Rückgabetyp string
        var a=Book.Goods[crop];var soil=t.Soil;  // ↳ Initialisiert a mit Book.Goods[crop]
        var first=t.Crop==""?null:Book.Goods[t.Crop];  // ↳ Initialisiert first mit je nach t.Crop=="" entweder null oder Book.Goods[t.Crop…
        int remaining=first==null?0:first.Days-t.Age+first.Regrow*(first.Cycles-t.Round-1);  // ↳ Initialisiert remaining mit je nach first==null entweder 0 oder first.Days-t.Age…
        int n=a.Days+a.Regrow*(a.Cycles-1);  // ↳ Initialisiert n mit a.Days+a.Regrow*(a.Cycles-1)
        var future=Planting.For(a,density);  // ↳ Initialisiert future mit Planting.For(a,density)
        var present=first==null?default:Planting.For(first,t.Density);  // ↳ Rechnet mit der Sorte aus dem Katalog dieses Hofs.
        if(first!=null&&t.SpotCount>0)present=present.On(t.SquareMetres).WithSpots(t.SpotCount);  // ↳ Für die Fruchtfolge zählt nur der Nährstoffbedarf der gesetzten Pflanzen.
        List<string> low=[];  // ↳ Initialisiert low mit []
        if(soil.N-present.N*remaining<n*future.N)low.Add("Stickstoff");  // ↳ Ergänzt "Stickstoff" in low, falls soil.N-present.N*remaining<n*future.N
        if(soil.P-present.P*remaining<n*future.P)low.Add("Phosphor");  // ↳ Ergänzt "Phosphor" in low, falls soil.P-present.P*remaining<n*future.P
        if(soil.K-present.K*remaining<n*future.K)low.Add("Kalium");  // ↳ Ergänzt "Kalium" in low, falls soil.K-present.K*remaining<n*future.K
        string last=t.Crop!=""?t.Crop:t.Last;  // ↳ Initialisiert last mit je nach t.Crop!="" entweder t.Crop oder t.Last
        string bonus=last!=""&&Book.Goods[last].Family!=a.Family?"Familienwechsel  ·  ":"";  // ↳ Initialisiert bonus mit je nach last!=""&&Book.Goods[last… entweder "Familienwechsel… oder ""
        string pause=PauseAdvice(t,crop);  // ↳ Hinweis zur Kohlpause aus CropRotation.cs.
        if(pause!="")bonus=pause+"  ·  "+(Cabbage(a)?"":bonus);  // ↳ Die Warnung steht vorn. Bei Kohl in der Pause hebt sie den Familienwechsel auf.
        return bonus+(!S.Options.Nutrients?"Bodenregel aus":low.Count==0?"Nährstoffe reichen":"Knapp: "+string.Join(", ",low));  // ↳ Liefert bonus+(!S.Options.Nutrients?"Bodenregel…
    }  // ↳ Ende von Advice
    void Work(int xp=1){S.Xp+=xp;if(S.Options.Health)S.Health=Math.Max(15,S.Health-1);}  // ↳ Definiert die Aktion Work
    public static bool PerennialHerb(string crop)=>crop is "chive" or "lavender" or "mint";  // ↳ Beschränkt den Rückschnitt auf Schnittlauch, Lavendel und Pfefferminze.
    public Result Apply(Job job)  // ↳ Definiert Apply mit Rückgabetyp Result
    {  // ↳ Beginn von Apply
        var tool=job.Tool;var c=job.Choice;  // ↳ Initialisiert tool mit job.Tool
        if(job.SpotCount!=0&&(tool!="seed"||job.SpotCount<0||job.Density!=0))return No("Setzpunkte gelten nur für die Aussaat mit normalem Abstand.");  // ↳ Weist unpassende Mengen vor jeder Buchung ab.
        if(tool=="walk")return Yes("");  // ↳ Ruft Yes mit "" auf, falls tool=="walk"
        if(tool is "hoe" or "build"){  // ↳ Führt den Zweig aus, wenn tool is "hoe" or "build"
            var k=tool=="hoe"?"bed":c;  // ↳ Initialisiert k mit je nach tool=="hoe" entweder "bed" oder c
            if(k!="bed"&&!Book.Decor.ContainsKey(k))return No("Objekt fehlt.");  // ↳ Meldet die Ablehnung „Objekt fehlt.“, falls k!="bed"&&!Book.Decor.ContainsKey(k)
            var tile=new Tile{Kind=k,Pos=job.Point,Diag=job.Diag};  // ↳ Initialisiert tile mit ein neues Objekt vom Typ Tile
            decimal cost=k=="bed"?0:Book.Decor[k].Cost;  // ↳ Initialisiert cost mit je nach k=="bed" entweder 0 oder Book.Decor[k]…
            if(!CanPlace(tile)||S.Tiles.Count>=200)return No("An diesem Platz ist kein Bau möglich.");  // ↳ Meldet die Ablehnung „An diesem Platz ist kein Bau möglich.“, falls !CanPlace(tile)||S.Tiles.Count>=200
            if(S.Money<cost)return No("Zu wenig Münzen.");  // ↳ Meldet die Ablehnung „Zu wenig Münzen.“, falls S.Money<cost
            tile.Id=S.Next++;S.Tiles.Add(tile);  // ↳ Setzt tile.Id auf S.Next++
            if(cost>0)BookMoney("Gestaltung",-cost);  // ↳ Ruft BookMoney auf, falls cost>0
            S.Stats[tile.Bed?"dug":"built"]++;Remember(new(){Add=tile.Id,Cost=cost});  // ↳ Erhöht S.Stats[tile.Bed?"dug":"built"] um eins
            Work(0);return Yes(tile.Bed?"Neues Beet":Book.Decor[k].Name+"  ·  −"+cost);  // ↳ Ruft Work mit 0 auf
        }  // ↳ Ende von Bedingung tool is "hoe" or "build"
        var t=S.Find(job.Id);  // ↳ Initialisiert t mit S.Find(job.Id)
        if(t==null)return No("Der Platz hat sich geändert.");  // ↳ Meldet die Ablehnung „Der Platz hat sich geändert.“, falls t==null
        if(tool=="remove"){  // ↳ Führt den Zweig aus, wenn tool=="remove"
            if(t.Crop!="")return No("Ernte zuerst die Pflanze.");  // ↳ Meldet die Ablehnung „Ernte zuerst die Pflanze.“, falls t.Crop!=""
            S.Tiles.Remove(t);Remember(new(){Removed=t});return Yes("Abgeräumt");  // ↳ Entfernt t aus S.Tiles
        }  // ↳ Ende von Bedingung tool=="remove"
        if(!t.Bed){  // ↳ Führt den Zweig aus, wenn !t.Bed
            if(t.Kind=="bench"&&tool=="hand"){S.Health=100;return Yes("Ausgeruht");}  // ↳ Führt den Zweig aus, wenn t.Kind=="bench"&&tool=="hand"
            return No(Book.Decor[t.Kind].Name+"  ·  V versetzt, der Spaten entfernt");  // ↳ Ruft No auf
        }  // ↳ Ende von Bedingung !t.Bed
        if(tool=="hand"&&t.Weed){t.Weed=false;Work();return Yes("Gejätet");}  // ↳ Führt den Zweig aus, wenn tool=="hand"&&t.Weed
        if(tool=="cutback"&&!PerennialHerb(t.Crop))return No("Kein ausdauerndes Schnittkraut.");  // ↳ Verhindert den Rückschnitt bei Kulturen, deren Wurzeln nicht wieder austreiben.
        if(tool is "basket" or "cutback"||tool=="hand"&&t.Ready){  // ↳ Führt den Zweig aus, wenn tool is "basket" or "cutback"||tool=…
            if(!t.Ready)return No("Hier ist noch nichts reif.");  // ↳ Meldet die Ablehnung „Hier ist noch nichts reif.“, falls !t.Ready
            string k=t.Crop;var g=Book.Goods[k];int q=Grade(t), units=HarvestUnits(t);  // ↳ Initialisiert k mit t.Crop
            int total=units;  // ↳ Initialisiert total mit units
            if(job.Carry>0)units=Math.Min(units,job.Carry);  // ↳ Setzt units auf den kleineren Wert aus (units,job.Carry), falls job.Carry>0
            if(!Put(k,q,units))return No("Beide Lager sind voll.");  // ↳ Meldet die Ablehnung „Beide Lager sind voll.“, falls !Put(k,q,units)
            Add(S.Collection,k,units);Add(S.Log.Harvest,k,units);S.Log.Grades[q]+=units;  // ↳ Ruft Add auf
            if(units<total){  // ↳ Führt den Zweig aus, wenn units<total
                t.RemainingCrop=total-units;t.PickedCrop+=units;  // ↳ Hält geerntete und noch stehende Menge für den nächsten Transport getrennt.
                return Yes($"+{units} {g.Name} · noch {t.RemainingCrop} auf dem Beet");  // ↳ Ruft Yes auf
            }  // ↳ Ende von Bedingung units<total
            t.RemainingCrop=t.PickedCrop=0;  // ↳ Setzt t.RemainingCrop auf t.PickedCrop=0
            S.Stats["harvests"]++;Work(3);t.Last=k;t.Round++;  // ↳ Erhöht S.Stats["harvests"] um eins
            // A deliberate cut leaves mature roots in the last productive
            // cycle. A regular final harvest can still clear the stand.
            if(tool=="cutback")t.Round=Math.Min(t.Round,g.Cycles-1);  // ↳ Hält einen weiteren Austrieb auch nach dem letzten regulären Erntezyklus offen.
            if(t.Round<g.Cycles)t.Age=g.Days-g.Regrow;  // ↳ Setzt t.Age auf g.Days-g.Regrow, falls t.Round<g.Cycles
            else{Vacate(t);t.Density=t.SpotCount=0;t.Crop="";t.Age=0;t.Round=0;}  // ↳ Räumt das Beet. Ein Kreuzblütler mit langer Standzeit startet zuvor die Kohlpause.
            t.Water=t.Feed=t.Weed=t.Soil.Deficit=false;t.Care=0;t.Exposure=t.Ripening=0;  // ↳ Setzt t.Water auf t.Feed=t.Weed=t.Soil.Deficit=false
            return Yes($"+{units} {g.Name}  ·  {Book.Quality[q]}");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung tool is "basket" or…
        if(tool=="seed"){  // ↳ Führt den Zweig aus, wenn tool=="seed"
            if(t.Crop!="")return No("Hier wächst schon etwas.");  // ↳ Meldet die Ablehnung „Hier wächst schon etwas.“, falls t.Crop!=""
            if(!Book.Crop(c)||!Planting.Valid(job.Density))return No("Ungültige Aussaat.");  // ↳ Meldet die Ablehnung „Ungültige Aussaat.“, falls !Book.Crop(c)||!Planting.Valid(job…
            if(!Planting.ValidArea(t.SquareMetres))return No("Ungültige Pflanzfläche.");  // ↳ Keine ungültige Fläche in die Mengenrechnung übernehmen.
            var layout=Planting.For(Book.Goods[c],job.Density).On(t.SquareMetres);  // ↳ Die reguläre Belegung ist die Obergrenze.
            if(job.SpotCount>layout.Plants)return No("Zu viele Setzpunkte für diese Fläche.");  // ↳ Lässt Saatgut und Beet unverändert.
            int portions=layout.WithSpots(job.SpotCount).Portions;  // ↳ Bucht nur die wirklich benötigten Portionen.
            if(S.Seeds[c]<portions)return No("Saatgut fehlt. Mit M zum Markt.");  // ↳ Meldet die Ablehnung „Saatgut fehlt. Mit M zum Markt.“, falls S.Seeds[c]<portions
            t.LocalBook=Book;t.Exposure=t.Ripening=0;S.Seeds[c]-=portions;t.Density=job.Density;t.SpotCount=job.SpotCount;S.Stats["sown"]++;t.Crop=c;t.Age=t.Round=0;  // ↳ Setzt t.LocalBook auf Book
            t.CabbagePause=SownPause(t,c);  // ↳ Kohl merkt sich die bei der Aussaat noch offene Kohlpause.
            if(t.Plan==c)t.Plan="";  // ↳ Setzt t.Plan auf "", falls t.Plan==c
            Work();return Yes(Book.Goods[c].Name+" gesät");  // ↳ Ruft Work auf
        }  // ↳ Ende von Bedingung tool=="seed"
        if(t.Ready)return No("Ernte zuerst die Pflanze.");  // ↳ Meldet die Ablehnung „Ernte zuerst die Pflanze.“, falls t.Ready
        if(tool=="compost"){  // ↳ Führt den Zweig aus, wenn tool=="compost"
            if(t.Feed||S.Items["compost"]<1)return No(t.Feed?"Bereits gedüngt.":"Kompost gibt es am Markt.");  // ↳ Ruft No auf, falls t.Feed||S.Items["compost"]<1
            if(S.Options.Nutrients){  // ↳ Führt den Zweig aus, wenn S.Options.Nutrients
                var d=t.Soil;  // ↳ Initialisiert d mit t.Soil
                d.N=Math.Min(100,d.N+40);d.P=Math.Min(100,d.P+30);d.K=Math.Min(100,d.K+40);d.Deficit=false;  // ↳ Setzt d.N auf den kleineren Wert aus (100,d.N+40)
            }  // ↳ Ende von Bedingung S.Options.Nutrients
            t.Feed=true;S.Items["compost"]--;Work();return Yes("Gedüngt");  // ↳ Setzt t.Feed auf true
        }  // ↳ Ende von Bedingung tool=="compost"
        if(tool is "water" or "hand"){  // ↳ Führt den Zweig aus, wenn tool is "water" or "hand"
            int count=0;  // ↳ Initialisiert count mit 0
            foreach(var o in S.Tiles)if(o.Bed&&!o.Ready&&(o==t||S.Up["water"]>0&&(o.Pos-t.Pos).Cells<=1.05)&&!Wet(o)){  // ↳ Verarbeitet jedes o aus S.Tiles
                o.Water=true;count++;  // ↳ Setzt o.Water auf true
            }  // ↳ Ende von Bedingung o.Bed&&!o.Ready&&(o==t||S.Up…
            if(count==0)return No("Schon feucht.");  // ↳ Meldet die Ablehnung „Schon feucht.“, falls count==0
            Work();return Yes(count==1?"Gegossen":$"{count} Beete gegossen");  // ↳ Ruft Work auf
        }  // ↳ Ende von Bedingung tool is "water" or "hand"
        return No("Wähle ein Werkzeug.");  // ↳ Meldet die Ablehnung „Wähle ein Werkzeug.“
    }  // ↳ Ende von Apply
    public void SetLength(int length)  // ↳ Definiert die Aktion SetLength
    {  // ↳ Beginn von SetLength
        if(length is not (7 or 14 or 28))return;  // ↳ Beendet den Aufruf, falls length is not (7 or 14 or 28)
        S.Calendar=S.Calendar/S.Options.Length*length+Math.Min(S.Date-1,length-1);  // ↳ Setzt S.Calendar auf S.Calendar/S.Options.Length*length+Math…
        S.Options.Length=length;  // ↳ Setzt S.Options.Length auf length
    }  // ↳ Ende von SetLength
    void Grow(IReadOnlySet<int>? meadowSeeds)  // ↳ Samenflug und gewöhnliches Unkraut nutzen dieselbe Wachstumsprüfung.
    {  // ↳ Beginn von Grow
        int thirsty=0,weeds=0,low=0;  // ↳ Legt thirsty, weeds, low vom Typ int an
        foreach(var t in S.Tiles.Where(o=>o.Bed)){  // ↳ Verarbeitet jedes t aus S.Tiles.Where(o=>o.Bed)
            var d=t.Soil;int water=Moisture(t);  // ↳ Initialisiert d mit t.Soil
            var g=Book.Goods.GetValueOrDefault(t.Crop);  // ↳ Initialisiert g mit Book.Goods.GetValueOrDefault(t.Crop)
            var use=g==null?default:Planting.For(t);  // ↳ Initialisiert use mit je nach g==null entweder default oder Planting.For(t)
            var site=g!=null&&!t.Ready?Impact(t):default;  // ↳ Initialisiert site mit je nach g!=null&&!t.Ready entweder Impact(t) oder default
            bool grows=g!=null&&!t.Ready&&water>=use.Water&&!site.Paused;  // ↳ Initialisiert grows mit g!=null&&!t.Ready&&water>=use.Water&&!site…
            decimal stored=water==100?100:d.ExactMoisture;  // ↳ Initialisiert stored mit je nach water==100 entweder 100 oder d.ExactMoisture
            decimal rest=NightMoisture(t,stored,grows,site.Evaporation);  // ↳ Prognose und Abrechnung nutzen weiterhin denselben Endwert.
            SoilNight?.Invoke(t,stored,rest,grows);  // ↳ Erst nach allen Wachstumsentscheidungen die gespeicherten Schichten fortschreiben.
            d.SetMoisture(rest);  // ↳ Der gemeinsame Wasserhaushalt wird unverändert einmal belastet.
            t.Water=false;  // ↳ Setzt t.Water auf false
            if(g==null){  // ↳ Führt den Zweig aus, wenn g==null
                int Rest(int n)=>n<70?Math.Min(n+6,70):n;  // ↳ Definiert die lokale Funktion Rest
                if(S.Options.Nutrients){d.N=Rest(d.N);d.P=Rest(d.P);d.K=Rest(d.K);}  // ↳ Führt den Zweig aus, wenn S.Options.Nutrients
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung g==null
            if(t.Ready)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls t.Ready
            if(!grows){if(!site.Paused)thirsty++;continue;}  // ↳ Führt den Zweig aus, wenn !grows
            if(S.Options.Nutrients){  // ↳ Führt den Zweig aus, wenn S.Options.Nutrients
                d.Deficit|=d.N<use.N||d.P<use.P||d.K<use.K;  // ↳ Aktualisiert d.Deficit über |= mit d.N<use.N||d.P<use.P||d.K<use…
                d.N=Math.Max(0,d.N-use.N);d.P=Math.Max(0,d.P-use.P);d.K=Math.Max(0,d.K-use.K);  // ↳ Setzt d.N auf den größeren Wert aus (0,d.N-use.N)
                if(d.Deficit)low++;  // ↳ Erhöht low um eins, falls d.Deficit
            }  // ↳ Ende von Bedingung S.Options.Nutrients
            t.Age++;S.Log.Grown++;  // ↳ Erhöht t.Age um eins
            if(S.Options.Weeds&&t.Weed)t.Care++;  // ↳ Erhöht t.Care um eins, falls S.Options.Weeds&&t.Weed
            if(!t.Ready&&S.Options.Weeds&&!t.Weed&&(Rand()<WeedChance(t)||meadowSeeds?.Contains(t.Id)==true)){t.Weed=true;weeds++;}  // ↳ Auch bei Samenflug nur eine Zufallsziehung und ein gezählter Befall.
        }  // ↳ Ende von Schleife über S.Tiles.Where(o=>o.Bed)
        if(thirsty>0)S.Log.Events.Add($"{thirsty} trockene Beete haben eine Wachstumspause eingelegt.");  // ↳ Ergänzt $"{thirsty} trockene Beete haben… in S.Log.Events, falls thirsty>0
        if(low>0)S.Log.Events.Add($"Nährstoffmangel auf {low} Beeten. Kompost oder eine Anbaupause hilft.");  // ↳ Ergänzt $"Nährstoffmangel auf {low}… in S.Log.Events, falls low>0
        if(weeds>0)S.Log.Events.Add($"Neues Unkraut auf {weeds} Beet{(weeds>1?"en":"")}. Mit der Hand jäten.");  // ↳ Ergänzt $"Neues Unkraut auf {weeds}… in S.Log.Events, falls weeds>0
    }  // ↳ Ende von Grow
    public Report Finish()=>Finish(true,null);  // ↳ Finish liefert Finish(true,null)

    // In a spatial farm each stove runs its own first unfinished batch.
    // The legacy client has one implicit stove and a pair of starter hens.
    public Report Finish(bool starterHens,IReadOnlySet<int>? activeBatches)=>Finish(starterHens,activeBatches,null);  // ↳ Den bisherigen Aufruf auch für getrennt gebaute Anwendungen behalten.
    public Report Finish(bool starterHens,IReadOnlySet<int>? activeBatches,IReadOnlySet<int>? meadowSeeds)  // ↳ Ohne Samenflug bleibt die bestehende Unkrautregel unverändert.
    {  // ↳ Beginn von Finish
        Grow(meadowSeeds);  // ↳ Aus der Wiese eingetragene Samen sind nur an diesem Abend wirksam.
        var l=S.Log;  // ↳ Initialisiert l mit S.Log
        if(starterHens)AdvanceStarterHens(l);  // ↳ Ruft AdvanceStarterHens mit l auf, falls starterHens
        var cooking=S.Kitchen.Where(b=>b.Left>0);  // ↳ Initialisiert cooking mit die Auswahl nach (b=>b.Left>0)
        foreach(var job in activeBatches==null?cooking.Take(1):cooking.Where(b=>activeBatches.Contains(b.Id))){  // ↳ Verarbeitet jedes job aus activeBatches==null?cooking.Take(1…
            if(--job.Left!=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls --job.Left!=0
            Add(l.Made,job.K,1);  // ↳ Ruft Add auf
            l.Events.Add(Book.Goods[job.K].Name+" ist fertig. Hole dein Glas in der Küche ab.");  // ↳ Ergänzt Book.Goods[job.K].Name+" ist… in l.Events
        }  // ↳ Ende von Schleife über activeBatches==null?cooking…
        return CloseDay(l);  // ↳ Liefert CloseDay(l)
    }  // ↳ Ende von Finish
    void AdvanceStarterHens(Daybook l)  // ↳ Definiert die Aktion AdvanceStarterHens
    {  // ↳ Beginn von AdvanceStarterHens
        var c=S.Chickens;  // ↳ Initialisiert c mit S.Chickens
        c.Joy=Math.Clamp(c.Joy+(c.Fed?6:-10),0,100);  // ↳ Setzt c.Joy auf den begrenzten Wert aus (c.Joy+(c.Fed?6:-10),0,100)
        l.Eggs=c.Fed?Math.Min(6-c.Eggs,c.Joy>=50?2:1):0;c.Eggs+=l.Eggs;  // ↳ Setzt l.Eggs auf je nach c.Fed entweder Math.Min(6-c.Eggs… oder 0
        l.Events.Add(!c.Fed?"Ohne Futter haben die Hennen keine neuen Eier gelegt.":l.Eggs==0?"Das Nest ist voll.":$"Im Nest liegen {l.Eggs} neue Eier.");  // ↳ Ergänzt !c.Fed?"Ohne Futter haben die… in l.Events
        c.Fed=c.Pet=false;  // ↳ Setzt c.Fed auf c.Pet=false
    }  // ↳ Ende von AdvanceStarterHens
    Report CloseDay(Daybook l)  // ↳ Definiert CloseDay mit Rückgabetyp Report
    {  // ↳ Beginn von CloseDay
        var r=new Report{Day=S.Day,Date=S.Date,Season=S.Season,Year=S.Year,Health=S.Health,Xp=S.Xp,Fame=S.Fame,  // ↳ Initialisiert r mit ein neues Objekt vom Typ Report
            Used=S.Used(true)+S.Used(false),Capacity=S.Capacity(true)+S.Capacity(false),Log=l,  // ↳ Setzt Used auf S.Used(true)+S.Used(false)
            Plus=l.Gain,Minus=l.Cost,Profit=l.Gain-l.Cost,Money=S.Money};  // ↳ Setzt Plus auf l.Gain
        S.Record["profit"]=Math.Max(S.Record["profit"],r.Profit);  // ↳ Setzt S.Record["profit"] auf den größeren Wert aus (S.Record["profit"],r.Profit)
        Add(S.Record,"gain",r.Plus);Add(S.Record,"cost",r.Minus);  // ↳ Ruft Add auf
        foreach(var (k,g) in Book.Goods){  // ↳ Setzt CloseDay fort
            var m=S.Market[k];m.History.Add(Price(k));  // ↳ Initialisiert m mit S.Market[k]
            if(m.History.Count>28)m.History.RemoveAt(0);  // ↳ Ruft m.History.RemoveAt mit 0 auf, falls m.History.Count>28
            m.Supply=Math.Max(0,(int)(m.Supply*.65)-1);  // ↳ Setzt m.Supply auf den größeren Wert aus (0,(int)(m.Supply*.65)-1)
            // Weekday demand uses no random draw. Adding a local special must never change weather or seed rolls.
            m.Interest=Book.Recipe(k)?S.Market[g.Input].Interest:  // ↳ Setzt m.Interest auf je nach Book.Recipe(k) entweder S.Market[g.Input]… oder g.WeeklyDemand?(S…
                g.WeeklyDemand?WeekdayDemand(S.Day):Math.Clamp(.65*m.Interest+.35*(.73+.54*Rand()),.82,1.18);  // ↳ Wochenmarktware nach dem Wochentag, alle anderen Waren mit gedämpftem Zufall wie bisher.
        }  // ↳ Ende von CloseDay
        S.Day++;S.Calendar++;S.Minutes=420;S.Weather=S.Forecast;S.DailySeed=false;  // ↳ Erhöht S.Day um eins
        double previous=Rand();  // ↳ Auch bei eigenständigem Wetter bleibt dieser Zug für die spätere Folge der Hofereignisse erhalten.
        double w=WeatherDraw?.Invoke(S.Day+1)??previous;  // ↳ Heute gilt bereits die gestrige Vorhersage. Erst die nächste entsteht hier.
        bool winter=(S.Calendar+1)/S.Options.Length%4==3;  // ↳ Für Schnee zählt weiterhin die Jahreszeit am angekündigten Tag.
        S.Forecast=w<.26?(winter?"snow":"rain"):w<.48?"cloud":w<.55?"mist":winter&&w>.83?"snow":"sun";  // ↳ Setzt S.Forecast auf je nach w<.26 entweder (winter?"snow":"r… oder w<.48?"cloud":w<…
        Daybreak?.Invoke(r);  // ↳ Setzt CloseDay fort
        foreach(var k in Book.Goods.Keys)r.Delta[k]=Price(k)-S.Market[k].History[^1];  // ↳ Verarbeitet jedes k aus Book.Goods.Keys
        if(S.Season!=r.Season)l.Events.Add("Die neue Jahreszeit hat begonnen.");  // ↳ Ergänzt "Die neue Jahreszeit hat… in l.Events, falls S.Season!=r.Season
        S.Health=Math.Min(100,S.Health+60);S.Log=new();S.Undo.Clear();  // ↳ Setzt S.Health auf den kleineren Wert aus (100,S.Health+60)
        S.Reports.Add(r);if(S.Reports.Count>112)S.Reports.RemoveAt(0);  // ↳ Ergänzt r in S.Reports
        TopUpOrders();  // ↳ Ruft TopUpOrders auf
        Director.Step(this,r);  // ↳ Ruft Director.Step auf
        return r;  // ↳ Liefert r
    }  // ↳ Ende von CloseDay
}  // ↳ Ende von Game
