using System.Globalization;  // ↳ Bienenzahlen mit deutschem Tausenderpunkt.
using System.Text.Json.Serialization;  // ↳ Optionale Felder bleiben in Spielständen ohne Bienen unsichtbar.
using Bloom;  // ↳ Katalog, Waren und Ergebnisse stammen aus dem gemeinsamen Kern.
using static Bloom.Result;  // ↳ Zusagen und Ablehnungen wie bei allen übrigen Hofarbeiten.
namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// Imkerei am eigenen Hof (BP-052.01, Honig und Wachs aus BP-054). Ein Bienenstand trägt eine Beute mit höchstens
// einem Volk. Das Volk folgt der Jahreszeit, sammelt an Flugtagen Tracht aus dem Tal, der eigenen Wiese, blühenden
// Beeten und der Obstblüte, füllt zuerst den Wintervorrat im Brutraum und lagert erst den Überschuss im Honigraum ein.
// Geerntet wird nur dieser Überschuss, Winterfutter bleibt im Brutraum. Aus den Wachsplatten zieht die Hofperson am
// Stand Stabkerzen, Restwachs bleibt im Ziehtopf. Alle Werte sind ganze Zahlen ohne Zufallszug.
public sealed class Colony  // ↳ Ein Bienenvolk in der Beute eines Bienenstands.
{  // ↳ Beginn von Colony
    public int Id;  // ↳ Nummer des Bienenstands, eine Beute je Stand.
    public int Bees;  // ↳ Arbeiterinnen, 0 bei leerer Beute.
    public int Stores;  // ↳ Futtervorrat im Brutraum in Gramm, wird nie geerntet.
    public int Honey;  // ↳ Honig im Honigraum in Gramm, nur dieser ist erntbar.
    public int Since;  // ↳ Tag, an dem das jetzige Volk eingezogen ist.
    public int Checked;  // ↳ Tag der letzten Durchsicht, 0 ohne Durchsicht.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Hungry;  // ↳ Nächte in Folge, in denen das Futter nicht reichte.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Gain;  // ↳ Eintrag der letzten Nacht in Gramm vor der Zehrung.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Used;  // ↳ Zehrung der letzten Nacht in Gramm.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Fed;  // ↳ Heute schon Futter gegeben, höchstens eine Gabe am Tag.
    [JsonIgnore] public bool Empty=>Bees==0;  // ↳ Eine leere Beute nimmt ein neues Volk auf.
    [JsonIgnore] public int Food=>Stores+Honey;  // ↳ Im Notfall zehrt das Volk auch vom Honigraum.
}  // ↳ Ende von Colony

public sealed class Apiary  // ↳ Alle Bienenstände des Hofs mit gemeinsamer Tracht und Wachsrest.
{  // ↳ Beginn von Apiary
    public const decimal ColonyPrice=120m,FeedPrice=4.50m;  // ↳ Ableger mit junger Königin und eine Gabe Zuckerlösung.
    public const int StartBees=8000,StartStores=4000;  // ↳ Ein Ableger bringt Bienen und etwas Futter mit.
    public const int StoreTarget=14000,SuperLimit=30000;  // ↳ Wintervorrat im Brutraum und Fassung des Honigraums in Gramm.
    public const int JarGrams=250,MinHarvest=1000,FeedGrams=3000;  // ↳ Inhalt eines Sturzglases, kleinste Ernte und eine Futtergabe.
    public const int PlateGrams=100,WaxPerKilo=20,Weak=3000;  // ↳ Wachsplatte, Entdeckelungswachs je Kilo Honig und Untergrenze eines Volks.
    public const int RipeDays=3,Pollinators=8000,MeadowLimit=4000;  // ↳ Durchsicht gilt am selben und an drei weiteren Tagen, Bestäubung ab 8 000 Bienen, Wiesentracht höchstens 4 kg.
    public const int MaxHarvest=24,MaxPlates=6,WaxLimit=50_000;  // ↳ Höchstmengen einer Ernte und des gesammelten Wachsrests.
    public const int CandleGrams=40,FrameWicks=8;  // ↳ Wachs einer Stabkerze und Dochte im Ziehrahmen, also höchstens acht Kerzen je Gang.
    public const int DripLimit=PlateGrams+CandleGrams;  // ↳ Mehr Restwachs kann ein Gang nicht hinterlassen, denn eine Platte wird erst geschmolzen, wenn das Wachs für die nächste Kerze fehlt.
    public const decimal WickPrice=.25m;  // ↳ Ein Baumwolldocht je Kerze.
    public int Since;  // ↳ Tag des ersten Bienenstands.
    public int Wax;  // ↳ Entdeckelungswachs, das noch keine volle Platte ergibt, in Gramm.
    public int Bought,Lost,Given;  // ↳ Gekaufte, eingegangene und abgegebene Völker.
    public long Jars,Plates;  // ↳ Insgesamt geerntete Gläser Honig und Wachsplatten.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Drip;  // ↳ Restwachs im Ziehtopf in Gramm. Es gehört zu den nächsten Kerzen und wird nie wieder eine Platte.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public long Candles;  // ↳ Insgesamt gezogene Kerzen, Spielstände ohne Kerzen speichern beide Felder nicht.
    public List<Colony> Hives=[];  // ↳ Eine Beute je Bienenstand in Bauordnung.

    public static readonly string[] Goods=["honig","wachs","kerze"];  // ↳ Waren der Imkerei, Schlüssel wie die Karten ware.honig, ware.wachs und ware.kerze.
    public static bool IsGood(string key)=>key is "honig" or "wachs" or "kerze";  // ↳ Honig und Wachs entstehen nur am Bienenstand, Kerzen nur aus dessen Wachs.
    public static bool Job(string tool)=>tool.StartsWith("bee_",StringComparison.Ordinal);  // ↳ Alle Arbeiten an der Beute tragen dieses Kürzel.
    public static readonly string[] Tools=["bee_buy","bee_check","bee_harvest","bee_feed","bee_candle","bee_give"];  // ↳ Alle Arbeiten in der Reihenfolge des Fensters.
    static readonly CultureInfo German=CultureInfo.GetCultureInfo("de-DE");  // ↳ Schreibweise wie in Kasse und Messwerten.
    public static string Count(int n)=>n.ToString("#,##0",German);  // ↳ Bienenzahlen mit Tausenderpunkt, etwa 8.000.
    // Gewicht ruhig lesbar in der gemeinsamen Schreibweise (BP-105.06). Abgerundet, damit die Anzeige nie mehr
    // verspricht als vorhanden ist, etwa vor „Ernte ab 1 kg“ oder beim Wintervorrat.
    public static string Weight(int grams)=>Measures.Weight(grams);  // ↳ Etwa 370 g Zehrung, 2,1 kg Honig und 14 kg Vorrat statt drei Nachkommastellen.
    public static string Strength(int bees)=>bees==0?"leer":bees<Pollinators?"schwach":bees<20000?"mittel":"stark";  // ↳ Kurzes Urteil über die Volksstärke.
    internal static void AddGoods(Catalog c){  // ↳ Trägt Honig, Wachs und Kerzen in den Katalog des Tals ein.
        // Wochennachfrage ohne Zufallszug: Wetter und Würfe bestehender Höfe bleiben gleich.
        // Das Café nimmt Honig, der Wochenmarkt Honig, Wachs und Kerzen. Ohne Vorrat entstehen daraus keine Anfragen.
        c.Buyers["cafe"].Wants=[..c.Buyers["cafe"].Wants,"honig"];  // ↳ Honig zu Kuchen und Tee.
        c.Buyers["market"].Wants=[..c.Buyers["market"].Wants,"honig","wachs","kerze"];  // ↳ Marktstand mit Honig, Wachsplatten und Kerzen.
        c.Goods.Add("honig",new Good{Name="Blütenhonig",Latin="Mel",Family="Imkerei",Base=16.90m,Yield=MaxHarvest,Season=[2,3],  // ↳ Ein Glas mit 250 g, gefragt in Herbst und Winter.
            WeeklyDemand=true,Note="Sturzglas mit 250 g aus dem Honigraum. Lange haltbar."});  // ↳ Hinweis für Katalog und Lager.
        c.Goods.Add("wachs",new Good{Name="Bienenwachs",Latin="Cera flava",Family="Imkerei",Base=6.40m,Yield=MaxPlates,Season=[3],  // ↳ Eine Platte mit 100 g, gefragt im Winter.
            WeeklyDemand=true,Note="Wachsplatte mit 100 g aus der Entdeckelung beim Schleudern."});  // ↳ Hinweis für Katalog und Lager.
        c.Goods.Add("kerze",new Good{Name="Stabkerze",Latin="Candela cerea",Family="Imkerei",Base=7.90m,Yield=FrameWicks,Season=[2,3],  // ↳ Eine gezogene Kerze, gefragt in Herbst und Winter.
            WeeklyDemand=true,Note="Gezogene Stabkerze aus 40 g eigenem Bienenwachs mit Baumwolldocht."});  // ↳ Hinweis für Katalog und Lager.
    }  // ↳ Ende von AddGoods

    // Sollstärke im Lauf der Jahreszeit (Anteil 0 bis 99): Aufbau im Frühling, Höhepunkt im Sommer, Winterbienen.
    public static int Target(int season,int part)=>season switch{0=>12000+280*part,1=>42000-120*part,2=>30000-180*part,_=>12000-20*part};  // ↳ Frühling 12 000 bis 40 000, Winter etwa 10 000 Bienen.
    // Zehrung je Nacht: Brutpflege im Frühling und Sommer, weniger Brut im Herbst, Wintertraube im Winter.
    public static int Need(int bees,int season)=>bees*(season switch{2=>12,3=>35,_=>18})/1000;  // ↳ Gramm je 1 000 Bienen und Nacht.
    // Sammelleistung an einem sonnigen Flugtag.
    public static int Reach(int bees)=>bees*60/1000;  // ↳ 60 g je 1 000 Bienen, ein starkes Volk trägt bis 2,4 kg ein.
    // Anteil eines Volks an der Tracht des Tages. Reicht sie nicht für alle, teilen die Völker sie nach ihrer Sammelleistung.
    // Nachtlauf und Warnung vor knappem Futter rechnen mit derselben Regel (BP-052.01).
    public static int Share(int pool,long demand,int reach)=>demand<=pool?reach:(int)(pool*(long)reach/Math.Max(1,demand));  // ↳ Volle Leistung oder anteilig nach Stärke.
    static readonly int[][] Flow=[[3000,12000,9000],[10000,6000,2000],[2000,1000,0],[0,0,0]];  // ↳ Tracht im Tal je Drittel der Jahreszeit in Gramm.
    // Gemeinsame Tracht der Umgebung: Weide und Löwenzahn, Obst- und Rapsblüte, Linde und Klee, Spätsommer, Efeu.
    public static int ValleyFlow(int season,int third)=>Flow[Math.Clamp(season,0,3)][Math.Clamp(third,0,2)];  // ↳ Alle Völker des Hofs teilen diese Menge.
    // Nektar eines blühenden Beets je Quadratmeter und Flugtag. Tomaten bieten keinen Nektar.
    public static int Nectar(string crop,bool flowers)=>crop switch{"lavender"=>60,"sunflower"=>50,"pumpkin" or "zucchini"=>35,  // ↳ Lavendel und Sonnenblume tragen am meisten.
        "cucumber" or "broadbean"=>30,"berry" or "watermelon"=>25,"bean"=>15,"pea"=>10,"tomato"=>0,_=>flowers?15:0};  // ↳ Andere bestäubungsbedürftige Kulturen mit 15 g.
    public static bool Ripe(Colony h,int day)=>h.Checked>0&&day-h.Checked<=RipeDays;  // ↳ Nach einer Durchsicht gilt der Honig drei Tage als geprüft reif.
}  // ↳ Ende von Apiary

// Tracht eines Tages in Gramm: Tal, eigene Wiese, blühende Beete und Obstblüte, dazu der Flug in Prozent.
public readonly record struct BeeForage(int Valley,int Meadow,int Beds,int Blossom,int Weather)  // ↳ Wird für Fenster und Nacht gleich berechnet.
{  // ↳ Beginn von BeeForage
    public int Own=>Meadow+Beds+Blossom;  // ↳ Was der eigene Hof zur Tracht beiträgt.
    public int Total=>(Valley+Own)*Weather/100;  // ↳ Bei Regen, Nebel und im Winter fliegen keine Bienen.
}  // ↳ Ende von BeeForage

// Vorschau einer Arbeit an der Beute mit Kosten, Menge und Güte.
public sealed record HiveQuote(TaskOrder Order,decimal Cost,int Units,int Plates,int Grade,string Problem)  // ↳ Dieselbe Rechnung gilt bei Planung und Ankunft, Plates zählt die Wachsplatten einer Ernte.
{  // ↳ Beginn von HiveQuote
    public bool Ok=>Problem=="";  // ↳ Ohne Hinderungsgrund kann die Arbeit vorgemerkt werden.
}  // ↳ Ende von HiveQuote

public sealed partial class Valley  // ↳ Imkerei als Teil des Tals.
{  // ↳ Beginn von Valley
    public Colony? Colony(int id)=>S.Apiary?.Hives.Find(h=>h.Id==id);  // ↳ Das Volk in der Beute eines Bienenstands.
    // Zehrung der kommenden Nacht nach Stärke und Jahreszeit, wie sie HiveNight abzieht (BP-052.01). Die Nacht legt
    // zuerst die Tracht des Tages dazu, bei Regen, Nebel und im Winter tragen die Bienen nichts ein. Die Warnung zählt
    // die Tracht so, wie sie jetzt im Fenster steht. So hungert kein Volk, ohne dass Hofzeile, Fenster und Ruhefenster
    // es vorher nennen, und an einem guten Flugtag warnt nichts, nur weil der Stock gerade leer ist.
    public int HiveNeed(Colony h)=>h.Empty?0:Apiary.Need(h.Bees,F.Season);  // ↳ Gramm, die das Volk heute Nacht zehrt, eine leere Beute zehrt nichts.
    public int HiveGain(Colony h){  // ↳ Tracht, die das Volk heute Nacht einträgt, nach dem Stand der Anzeige.
        if(h.Empty||S.Apiary is not {} a)return 0;  // ↳ Eine leere Beute sammelt nichts.
        int pool=ShownForage().Total;if(pool==0)return 0;  // ↳ Kein Flugtag, nichts einzutragen.
        return Apiary.Share(pool,a.Hives.Where(x=>!x.Empty).Sum(x=>(long)Apiary.Reach(x.Bees)),Apiary.Reach(h.Bees));  // ↳ Derselbe Anteil wie im Nachtlauf.
    }  // ↳ Ende von HiveGain
    public bool HiveShort(Colony h)=>!h.Empty&&h.Food<HiveNeed(h)&&h.Food+HiveGain(h)<HiveNeed(h);  // ↳ Vorrat und Tracht zusammen reichen nicht, die Tracht wird nur bei knappem Vorrat gezählt.
    public int HivesShort=>S.Apiary?.Hives.Count(HiveShort)??0;  // ↳ Völker mit zu knappem Vorrat, für Ruhefenster und Proben.
    // „Heute am Hof“ nennt nach dem Offenstall und vor den Beeten einen Bienenstand, dessen Vorrat nicht für die Nacht
    // reicht (BP-136.10). Bis zum 22.12. stand Hunger erst nach der ersten Hungernacht im Tagesbuch, und ein spät im
    // Herbst gekauftes Volk verhungerte im Winter, ohne dass Hofzeile oder Ruhefenster davor warnten. Genannt wird nur
    // ein Stand, den die Hofperson heute füttern kann.
    internal StartStep? HiveStep(){  // ↳ Aufruf aus DayStep in FarmDay.cs.
        if(S.Apiary is not {} a)return null;  // ↳ Höfe ohne Bienenstand.
        foreach(var h in a.Hives){  // ↳ Stände in Bauordnung.
            if(!HiveShort(h)||Player.Jobs.Concat(Helper.Jobs).Any(j=>j.Id==h.Id&&Apiary.Job(j.Tool)))continue;  // ↳ Genug Vorrat oder schon eine Arbeit am Stand vorgemerkt.
            if(BeeProblem("bee_feed",h,Apiary.FeedPrice,true)!="")continue;  // ↳ Heute nicht zu füttern, etwa schon gefüttert oder ohne Geld.
            string need=Apiary.Weight(HiveNeed(h));int gain=HiveGain(h);  // ↳ Zehrung der Nacht in der Schreibweise des Fensters und die Tracht von heute.
            return new(StartStage.Coop,"hive",h.Hungry>0?"Die Bienen hungern":"Den Bienen fehlt Futter für die Nacht",  // ↳ Der Weg öffnet das Fenster des Bienenstands.
                (h.Hungry>0?(h.Hungry==1?"Das Futter reichte eine Nacht nicht. ":$"Das Futter reichte {h.Hungry} Nächte nicht. ")+$"Heute Nacht zehrt das Volk etwa {need}. ":  // ↳ Bisherige Hungernächte und Bedarf.
                    $"Das Volk zehrt heute Nacht etwa {need}, im Stock liegen {Apiary.Weight(h.Food)}. ")+  // ↳ Bedarf und Vorrat.
                (gain>0?$"Die Tracht von heute bringt nur etwa {Apiary.Weight(gain)}. ":"")+  // ↳ An einem schwachen Flugtag reicht auch die Tracht nicht.
                (h.Hungry>=2?"Ohne Futter überlebt es die Nacht nicht. ":"Jede Hungernacht kostet ein Fünftel der Bienen, die dritte in Folge überlebt das Volk nicht. ")+  // ↳ Folge nach der Nachtregel.
                "Öffne den Bienenstand und gib Winterfutter.",h.Id);  // ↳ Weg und Handgriff.
        }  // ↳ Ende der Stände.
        return null;  // ↳ Alle Völker kommen durch die Nacht.
    }  // ↳ Ende von HiveStep
    // Baupläne, die der Spieler aufstellen kann. Der Bienenstand steht nicht in Spec.Buildable, damit Bauraster,
    // Bauvorrat und Bauprüfungen anderer Pläne unverändert bleiben. Er wird über das Hofmenü geplant.
    // Planbar sind die Baupläne aus Spec.Buildable, der Bienenstand (BP-052.01), der Offenstall der Weidetiere (BP-052.02)
    // und die Räucherkammer (BP-047.13).
    public static bool Plannable(string kind)=>Spec.Buildable.Contains(kind)||kind=="hive"||kind==Pasture.Kind||kind==Smokery.Kind;  // ↳ Gemeinsame Freigabe für Prüfung, Bau und Katalog, jetzt auch für die Räucherkammer.
    public int SeasonPart=>(F.Date-1)*100/Math.Max(1,F.Options.Length);  // ↳ Fortschritt der Jahreszeit von 0 bis 99.
    int SeasonThird=>(F.Date-1)*3/Math.Max(1,F.Options.Length);  // ↳ Erstes, mittleres oder letztes Drittel der Jahreszeit.
    static decimal JarPrice=>Library.Packaging["pack.klein"].Container!.Price;  // ↳ Preis eines Sturzglases mit Deckel aus dem Katalog.

    // Tracht von heute. Die eigene Wiese zählt mit ihren Blüten, Beete erst ab halber Kulturzeit, Obstbäume im Frühling.
    public BeeForage Forage(){  // ↳ Berechnet die gemeinsame Tracht für alle Völker.
        int weather=F.Season==3?0:F.Weather switch{"sun"=>100,"cloud"=>60,_=>0};  // ↳ Flugwetter wie bei den Wildbienen.
        int meadow=0;  // ↳ Summe der Blütenwerte auf eigenem Grund.
        foreach(var parcel in S.Land){  // ↳ Durchläuft die eigenen Parzellen.
            if(parcel.Owner!=0)continue;  // ↳ Fremde Flächen zählen zur Tracht im Tal.
            for(int z=parcel.Key.Z*ParcelSide-12;z<parcel.Key.Z*ParcelSide+12;z++)  // ↳ Zeilen der Parzelle.
            for(int x=parcel.Key.X*ParcelSide-12;x<parcel.Key.X*ParcelSide+12;x++){  // ↳ Spalten der Parzelle.
                var c=new Cell(x,z);  // ↳ Eine Meterzelle.
                if(Blooming(c))meadow+=FloraAt(c).Flowers;  // ↳ Dieselbe Blühschwelle wie bei den Wildbienen.
            }  // ↳ Ende der Spalten.
        }  // ↳ Ende der Parzellen.
        int beds=0;  // ↳ Nektar aus blühenden Beeten.
        foreach(var t in F.Tiles){  // ↳ Durchläuft alle Beete.
            if(t.Crop==""||t.Ready||t.Age*2<t.Definition.Days||By(t.Id) is not {Kind:"bed",Owner:0})continue;  // ↳ Nur offene eigene Beete zwischen halber Kulturzeit und Reife.
            int area=Math.Max(1,(int)Math.Round(t.SquareMetres));  // ↳ Fläche in ganzen Quadratmetern.
            bool flowers=Atlas.Profiles.TryGetValue(t.Crop,out var plant)&&PlantRange.For(plant).Flowers;  // ↳ Blüht die Kultur für Bestäuber?
            beds+=Apiary.Nectar(t.Crop,flowers)*area;  // ↳ Nektar je Quadratmeter mal Fläche.
        }  // ↳ Ende der Beete.
        int blossom=0;  // ↳ Obstblüte im Frühling.
        if(F.Season==0&&SeasonPart is >=20 and <60)  // ↳ Blütezeit der Obstbäume in der Mitte des Frühlings.
            foreach(var tree in S.Trees)if(tree.Days>=6&&tree.Frost==0)blossom+=250;  // ↳ Tragfähige Bäume ohne Blütenfrost bieten je 250 g.
        return new(Apiary.ValleyFlow(F.Season,SeasonThird),Math.Min(Apiary.MeadowLimit,meadow/24),beds,blossom,weather);  // ↳ Die Wiese bringt je Blütenpunkt etwa 40 mg.
    }  // ↳ Ende von Forage

    (int Day,int Revision,BeeForage Value)? forageSeen;  // ↳ Zwischenspeicher nur für Fenster und Handgriffe, nie für den Nachtlauf.
    // Tracht für die Anzeige. Sie gilt bis zur nächsten Änderung am Hof, damit ein offenes Fenster nicht jedes Bild alle Felder zählt.
    public BeeForage ShownForage(){  // ↳ Dieselbe Rechnung wie Forage, nur zwischengespeichert.
        if(forageSeen is {} seen&&seen.Day==F.Day&&seen.Revision==Revision)return seen.Value;  // ↳ Unveränderter Hof, gleiche Tracht.
        var value=Forage();forageSeen=(F.Day,Revision,value);return value;  // ↳ Neu zählen und merken.
    }  // ↳ Ende von ShownForage

    // Honigbienen bestäuben blühende Freilandbeete. Ihre Punkte stehen neben den Besuchen der Wildbienen,
    // zusammen höchstens neun, damit derselbe Besuch nicht doppelt zählt.
    public int HiveVisits(){  // ↳ Punkte aller starken Völker an einem Flugtag.
        if(!FlyingDay||S.Apiary is not {} a)return 0;  // ↳ Kein Flug bei Regen und im Winter.
        int points=0;  // ↳ Summe über alle Völker.
        foreach(var h in a.Hives)if(h.Bees>=Apiary.Pollinators)points+=1+h.Bees/15000;  // ↳ Ein starkes Volk zählt mehr als ein Ableger.
        return Math.Min(6,points);  // ↳ Höchstens sechs Punkte aus der Imkerei.
    }  // ↳ Ende von HiveVisits

    // Ladung einer Ernte. Volle Wachsplatten aus dem Wachsrest früherer Ernten bekommen zuerst einen Platz, ein Platz
    // bleibt immer für Honig. Der Rest sind ganze Gläser aus dem Honigraum, begrenzt durch Korb und Lager.
    public (int Jars,int Plates) HarvestLoad(Colony h){  // ↳ Gläser und Platten, die heute in Korb und Lager passen.
        int room=Math.Max(0,Math.Min(LoadLimit,Capacity-Stock));  // ↳ Freie Plätze in Korb und Lager.
        int plates=Math.Min(Math.Min((S.Apiary?.Wax??0)/Apiary.PlateGrams,Apiary.MaxPlates),Math.Max(0,room-1));  // ↳ Fertige Platten, höchstens sechs, ohne den letzten Platz.
        int jars=Math.Max(0,Math.Min(Math.Min(h.Honey/Apiary.JarGrams,Apiary.MaxHarvest),room-plates));  // ↳ Ganze Gläser im übrigen Platz.
        return (jars,jars>0?plates:0);  // ↳ Ohne Honigernte keine Platte.
    }  // ↳ Ende von HarvestLoad

    // Ein Gang am Ziehrahmen. Zuerst geht das Restwachs aus dem Ziehtopf in die Kerzen, eine weitere Platte wird erst
    // geschmolzen, wenn das Wachs für die nächste Kerze fehlt. Neue Kerzen brauchen Platz im Korb und im Lager, eine
    // verbrauchte Platte macht dort einen Platz frei. Reservierte Platten für Verkauf oder Lieferung bleiben unberührt.
    public (int Plates,int Candles) CandleLoad(){  // ↳ Platten und Kerzen eines Gangs, wie bei Vorschau und Ankunft.
        if(S.Apiary is not {} a)return (0,0);  // ↳ Ohne Imkerei kein Wachs.
        int have=AvailableStock("wachs",1),room=Math.Max(0,Capacity-Stock),carry=Math.Max(0,LoadLimit);  // ↳ Freie Platten, freie Lagerplätze und was die Figur trägt.
        int plates=0,candles=0;  // ↳ Noch nichts geschmolzen und gezogen.
        while(candles<Apiary.FrameWicks){  // ↳ Höchstens acht Dochte im Rahmen.
            if(a.Drip+plates*Apiary.PlateGrams<(candles+1)*Apiary.CandleGrams){  // ↳ Für die nächste Kerze fehlt Wachs.
                if(plates==have)break;  // ↳ Keine freie Platte mehr.
                plates++;continue;  // ↳ Die nächste Platte schmelzen.
            }  // ↳ Ende des Nachschmelzens.
            if(candles+1>carry||candles+1-plates>room)break;  // ↳ Die Kerze passt nicht mehr in Korb oder Lager.
            candles++;  // ↳ Eine Kerze mehr am Rahmen.
        }  // ↳ Ende des Gangs.
        return (candles>0?plates:0,candles);  // ↳ Ohne Kerze wird keine Platte geschmolzen.
    }  // ↳ Ende von CandleLoad

    public HiveQuote PreviewBees(int site,string tool){  // ↳ Prüft eine Arbeit an der Beute ohne sie vorzumerken.
        var b=By(site);  // ↳ Der gewählte Bienenstand.
        var order=new TaskOrder(tool,b?.Door??default,site);  // ↳ Ein Auftrag ohne Ware und Menge, die Menge folgt bei Ankunft.
        if(b is not {Kind:"hive",Owner:0}||Colony(site) is not {} h||!Apiary.Job(tool))  // ↳ Nur eigene Bienenstände.
            return new(order,0,0,0,0,"Wähle einen eigenen Bienenstand.");  // ↳ Ohne Stand keine Arbeit.
        var (cost,units,plates,grade)=BeeTerms(tool,h);  // ↳ Kosten, Menge, Platten und Güte wie bei Ankunft.
        string problem=BeeProblem(tool,h,cost,true);  // ↳ Grund gegen die Arbeit oder leer.
        if(problem==""&&Player.Jobs.Count!=0)problem="Erst die laufende Arbeit abschließen.";  // ↳ Die Beute wird allein besucht.
        if(problem==""&&F.Minutes+Length(order)*ClockRate>=1440)problem="Zu wenig Zeit vor Mitternacht.";  // ↳ Die Arbeit endet vor dem Tageswechsel.
        return new(order,cost,units,plates,grade,problem);  // ↳ Vorschau für Fenster und Handgriffe.
    }  // ↳ Ende von PreviewBees

    // Kosten, Menge und Güte einer Arbeit. Gläser zahlt die Ernte, Futter und Ableger die jeweilige Arbeit.
    (decimal Cost,int Units,int Plates,int Grade) BeeTerms(string tool,Colony h){  // ↳ Gemeinsame Rechnung für Vorschau und Ankunft.
        if(tool=="bee_buy")return (Apiary.ColonyPrice,1,0,0);  // ↳ Ein Ableger.
        if(tool=="bee_feed")return (Apiary.FeedPrice,Apiary.FeedGrams,0,0);  // ↳ Eine Futtergabe in Gramm.
        if(tool=="bee_candle"){var (used,made)=CandleLoad();return (made*Apiary.WickPrice,made,used,1);}  // ↳ Je Kerze ein Docht, die Platten stammen aus dem Lager.
        if(tool!="bee_harvest")return (0,0,0,0);  // ↳ Durchsicht und Abgabe kosten nichts.
        var (jars,plates)=HarvestLoad(h);  // ↳ Ganze Gläser und fertige Platten mit Platz in Korb und Lager.
        return (jars*JarPrice,jars,plates,Apiary.Ripe(h,F.Day)?2:1);  // ↳ Nur Gläser kosten Geld, nach einer Durchsicht beste Güte.
    }  // ↳ Ende von BeeTerms

    string BeeProblem(string tool,Colony h,decimal cost,bool checkout){  // ↳ Grund gegen eine Arbeit oder leer.
        switch(tool){  // ↳ Je Arbeit eigene Bedingungen.
            case "bee_buy":  // ↳ Ein Volk einsetzen.
                if(!h.Empty)return "In der Beute lebt bereits ein Volk.";  // ↳ Eine Beute je Volk.
                if(F.Season==3)return "Ableger gibt es erst wieder im Frühling.";  // ↳ Im Winter keine Völker.
                break;  // ↳ Weiter mit der Kasse.
            case "bee_check":  // ↳ Durchsicht des Volks.
                if(h.Empty)return "Die Beute ist leer.";  // ↳ Ohne Volk nichts zu prüfen.
                if(F.Season==3)return "Im Winter bleibt die Beute geschlossen.";  // ↳ Die Wintertraube nicht stören.
                if(h.Checked==F.Day)return "Heute schon durchgesehen.";  // ↳ Eine Durchsicht am Tag.
                break;  // ↳ Weiter.
            case "bee_harvest":  // ↳ Honig ernten.
                if(h.Empty)return "Die Beute ist leer.";  // ↳ Ohne Volk kein Honig.
                if(F.Season==3)return "Im Winter bleibt der Honig beim Volk.";  // ↳ Keine Ernte in der Winterruhe.
                if(h.Honey<Apiary.MinHarvest)return $"Erst ab {Apiary.MinHarvest/1000} kg im Honigraum ernten.";  // ↳ Mindestens vier Gläser.
                if(checkout&&HarvestLoad(h).Jars==0)return LoadLimit<1?"Der Korb ist voll.":"Im Lager ist kein Platz frei.";  // ↳ Ohne Platz bleibt der Honig in der Beute. Gespeicherte Aufträge prüfen den Platz erst am Stand, denn Angestellte füllen das Lager unterwegs.
                break;  // ↳ Weiter mit der Kasse.
            case "bee_feed":  // ↳ Futter geben.
                if(h.Empty)return "Die Beute ist leer.";  // ↳ Ohne Volk kein Futter.
                if(h.Fed)return "Heute schon gefüttert.";  // ↳ Eine Gabe am Tag.
                if(h.Honey>=Apiary.JarGrams&&!HiveShort(h))return "Erst den Honig ernten. Futter darf nicht in den Honig.";  // ↳ Zuckerlösung nur ohne erntbaren Honig. Reicht der Vorrat nicht für die Nacht, geht die Notfütterung vor: Unter 1 kg Honig und im Winter lässt sich nicht ernten, bis zum 22.12. blieb das Volk dann ohne Futter.
                if(h.Food>Apiary.StoreTarget-Apiary.FeedGrams)return "Der Wintervorrat ist voll.";  // ↳ Kein Futter über den Vorrat hinaus.
                break;  // ↳ Weiter mit der Kasse.
            case "bee_give":  // ↳ Volk abgeben.
                if(h.Empty)return "Die Beute ist leer.";  // ↳ Nichts abzugeben.
                break;  // ↳ Weiter.
            case "bee_candle":  // ↳ Kerzen ziehen, auch ohne Volk und im Winter.
                if(checkout&&CandleLoad().Candles==0)return CandleBlock();  // ↳ Gespeicherte Aufträge prüfen Wachs und Platz erst am Stand.
                break;  // ↳ Weiter mit der Kasse.
            default:return "Unbekannte Arbeit am Bienenstand.";  // ↳ Fremde Kürzel ablehnen.
        }  // ↳ Ende der Fallunterscheidung.
        if(checkout&&cost>F.Money)return $"Es fehlen {Euro.Show(cost-F.Money)}.";  // ↳ Die Kasse muss die Arbeit tragen.
        if(checkout&&!Euro.Valid(F.Log.Cost+cost))return "Heutiger Buchungsrahmen ausgeschöpft.";  // ↳ Tagesrahmen der Buchungen.
        return "";  // ↳ Kein Hinderungsgrund.
    }  // ↳ Ende von BeeProblem

    // Grund, warum kein Gang am Ziehrahmen möglich ist: zuerst fehlendes Wachs, dann der Platz für die Kerzen.
    string CandleBlock(){  // ↳ Nur aufgerufen, wenn CandleLoad keine Kerze ergibt.
        int drip=S.Apiary?.Drip??0;  // ↳ Restwachs im Ziehtopf.
        if(drip<Apiary.CandleGrams&&AvailableStock("wachs",1)==0)  // ↳ Weder Restwachs noch eine freie Platte.
            return F.Stock("wachs",1)>0?"Die Wachsplatten sind für Verkauf oder Lieferung vorgemerkt.":"Für Kerzen fehlen Wachsplatten. Sie entstehen bei der Honigernte.";  // ↳ Reservierte Platten bleiben unberührt.
        return LoadLimit<1?"Der Korb ist voll.":"Im Lager ist kein Platz für Kerzen frei.";  // ↳ Sonst fehlt der Platz.
    }  // ↳ Ende von CandleBlock

    // Merkt eine Arbeit an der Beute vor. Bezahlt wird erst am Bienenstand.
    public Result Beekeeping(int site,string tool){  // ↳ Planungsbefehl für Fenster und Handgriffe.
        var quote=PreviewBees(site,tool);  // ↳ Dieselbe Prüfung wie in der Vorschau.
        if(!quote.Ok)return No(quote.Problem);  // ↳ Grund unverändert nennen.
        double walk=FishingWalk(quote.Order);  // ↳ Weg von der Figur zum Stand in Spielminuten.
        if(walk<0)return No("Kein Weg zum Bienenstand.");  // ↳ Der Stand muss erreichbar sein.
        if(F.Minutes+walk+Length(quote.Order)*ClockRate/.8+.2>=1440)return No("Mit dem Weg zum Bienenstand reicht die Zeit heute nicht mehr.");  // ↳ Weg und Arbeit vor Mitternacht.
        Player.Jobs.Add(quote.Order);Revision++;  // ↳ Die Figur geht zum Stand.
        return Yes($"{Label(tool)} vorgemerkt"+(quote.Cost>0?$"   ·   {Euro.Show(quote.Cost)} am Bienenstand":""));  // ↳ Kosten fallen erst bei Ankunft an.
    }  // ↳ Ende von Beekeeping

    // Handgriffe für Weltmenü und Kontextkarte. Vorschau und Auftrag laufen über Beekeeping, Abgeben bleibt im Fenster mit Rückfrage.
    IEnumerable<Handle> BeeHandles(Site b,Colony h){  // ↳ Aufruf aus HandlesAt in WorldActions.cs.
        if(h.Empty){  // ↳ Leere Beute: einsetzen.
            yield return new("bee_buy",Label("bee_buy"),()=>Beekeeping(b.Id,"bee_buy"),  // ↳ Ableger kaufen.
                ()=>$"{Apiary.Count(Apiary.StartBees)} Bienen und {Apiary.Weight(Apiary.StartStores)} Futter"){Needs=Euro.Show(Apiary.ColonyPrice),Money=Apiary.ColonyPrice,Lead=true};  // ↳ Preis wird erst am Stand gezahlt.
        }else{  // ↳ Arbeiten am Volk.
            var harvest=PreviewBees(b.Id,"bee_harvest");  // ↳ Menge, Güte und Glaskosten der nächsten Ernte.
            bool checkFirst=harvest.Ok&&harvest.Grade<2;  // ↳ Vor einer Ernte ohne Durchsicht steht die Durchsicht vorn.
            Handle Check(bool lead)=>new("bee_check",Label("bee_check"),()=>Beekeeping(b.Id,"bee_check"),  // ↳ Durchsicht.
                ()=>$"Honig bis Tag {F.Day+Apiary.RipeDays} in Güte {Content.Quality[2]}"){Lead=lead};  // ↳ Wirkung der Durchsicht.
            if(checkFirst)yield return Check(true);  // ↳ Erst durchsehen.
            yield return new("bee_harvest",Label("bee_harvest"),()=>Beekeeping(b.Id,"bee_harvest"),  // ↳ Honig ernten.
                ()=>$"+{Measures.Count(harvest.Units,"Glas","Gläser")}"+(harvest.Plates>0?$" · +{Measures.Count(harvest.Plates,"Wachsplatte","Wachsplatten")}":"")+$" · Güte {Content.Quality[harvest.Grade]}"){  // ↳ Ertrag der Ernte, ein Glas und eine Platte in der Einzahl.
                Needs=harvest.Cost>0?Euro.Show(harvest.Cost):"",Money=harvest.Cost,Lead=true};  // ↳ Gläser zahlt die Ernte.
            if(!checkFirst)yield return Check(false);  // ↳ Sonst steht die Durchsicht hinter der Ernte.
            yield return new("bee_feed",Label("bee_feed"),()=>Beekeeping(b.Id,"bee_feed"),  // ↳ Winterfutter.
                ()=>$"Vorrat {Apiary.Weight(h.Stores)} → {Apiary.Weight(h.Stores+h.Honey+Apiary.FeedGrams)}"){  // ↳ Neuer Vorrat nach der Gabe.
                Needs=Euro.Show(Apiary.FeedPrice),Money=Apiary.FeedPrice,Lead=F.Season==2&&h.Food<Apiary.StoreTarget-Apiary.FeedGrams||HiveShort(h)};  // ↳ Im Herbst und bei knappem Vorrat ist Füttern die Hauptarbeit, auch vor den Kerzen im Winter.
        }  // ↳ Ende der Arbeiten am Volk.
        if(F.Stock("wachs",1)==0&&(S.Apiary?.Drip??0)<Apiary.CandleGrams)yield break;  // ↳ Kerzen erscheinen erst, wenn Wachs im Haus oder im Ziehtopf ist.
        var candle=PreviewBees(b.Id,"bee_candle");  // ↳ Kerzen, Platten und Dochtkosten des nächsten Gangs.
        yield return new("bee_candle",Label("bee_candle"),()=>Beekeeping(b.Id,"bee_candle"),  // ↳ Kerzen ziehen, auch an leerer Beute.
            ()=>$"+{Measures.Count(candle.Units,"Kerze","Kerzen")}"+(candle.Plates>0?$" · −{Measures.Count(candle.Plates,"Wachsplatte","Wachsplatten")}":"")){  // ↳ Ertrag und Verbrauch des Gangs, eine Kerze und eine Platte in der Einzahl.
            Needs=candle.Cost>0?Euro.Show(candle.Cost):"",Money=candle.Cost,Lead=F.Season==3};  // ↳ Im Winter ist Kerzenziehen die Hauptarbeit am Stand.
    }  // ↳ Ende von BeeHandles

    // Prüft einen gespeicherten oder laufenden Auftrag ohne Kasse, denn Geld kann sich unterwegs ändern.
    internal bool ValidBeeWork(TaskOrder j)=>Apiary.Job(j.Tool)&&By(j.Id) is {Kind:"hive",Owner:0} b&&  // ↳ Nur am eigenen Stand.
        j==new TaskOrder(j.Tool,b.Door,b.Id)&&Colony(b.Id) is {} h&&BeeProblem(j.Tool,h,0,false)=="";  // ↳ Genau die vorgemerkte Form.

    internal Result DoBees(Agent actor,TaskOrder j){  // ↳ Führt die Arbeit am Bienenstand aus.
        if(actor!=Player||Player.At!=j.Goal||!ValidBeeWork(j))return No("Die Arbeit am Bienenstand ist nicht mehr möglich.");  // ↳ Nur die Spielfigur am Stand.
        var a=S.Apiary!;var h=Colony(j.Id)!;  // ↳ Imkerei und Volk.
        var (cost,units,plates,grade)=BeeTerms(j.Tool,h);  // ↳ Rechnung bei Ankunft.
        string problem=BeeProblem(j.Tool,h,cost,true);  // ↳ Jetzt auch mit Kasse.
        if(problem!="")return No(problem);  // ↳ Ohne Buchung abbrechen.
        switch(j.Tool){  // ↳ Je Arbeit die Wirkung.
            case "bee_buy":  // ↳ Ableger einsetzen.
                Pay("Tierkauf",cost);  // ↳ Das Volk wird wie Hühner als Tier im Anlagevermögen gebucht.
                h.Bees=Apiary.StartBees;h.Stores=Apiary.StartStores;h.Honey=0;  // ↳ Bienen und mitgebrachtes Futter.
                h.Since=F.Day;h.Checked=0;h.Hungry=h.Gain=h.Used=0;h.Fed=false;  // ↳ Neuer Verlauf für das neue Volk.
                a.Bought++;Revision++;  // ↳ Zählt den Kauf für die Bestandsbilanz.
                return Yes($"Bienenvolk eingesetzt   ·   {Apiary.Count(Apiary.StartBees)} Bienen   ·   −{Euro.Show(cost)}");  // ↳ Rückmeldung mit Kosten.
            case "bee_check":  // ↳ Durchsicht.
                h.Checked=F.Day;Revision++;  // ↳ Die nächste Ernte gilt drei Tage als geprüft reif.
                return Yes($"Volk durchgesehen   ·   {Apiary.Weight(h.Stores)} Vorrat   ·   {Apiary.Weight(h.Honey)} im Honigraum");  // ↳ Nennt Vorrat und Honig.
            case "bee_feed":  // ↳ Winterfutter.
                Pay("Bienenfutter",cost);  // ↳ Eine Gabe Zuckerlösung, in der Betriebsrechnung liegt sie bis zur nächsten Honigernte auf dem Volk.
                h.Stores+=h.Honey+Apiary.FeedGrams;h.Honey=0;h.Fed=true;Revision++;  // ↳ Ein kleiner Rest aus dem Honigraum geht mit in den Brutraum.
                return Yes($"Winterfutter gegeben   ·   Vorrat {Apiary.Weight(h.Stores)}   ·   −{Euro.Show(cost)}");  // ↳ Rückmeldung mit neuem Vorrat.
            case "bee_give":  // ↳ Abgabe an den Imkerverein.
                a.Given++;h.Bees=h.Stores=h.Honey=0;h.Hungry=h.Gain=h.Used=0;h.Fed=false;Revision++;  // ↳ Das Volk geht mit Vorrat und Honig.
                return Yes("Das Volk hat beim Imkerverein ein neues Zuhause. Die Beute ist leer.");  // ↳ Kein Erlös.
            case "bee_harvest":  // ↳ Honigernte.
                Pay("Imkereibedarf",cost,"pack.klein",units);  // ↳ Gläser mit Deckel für die Ernte, die Honigcharge trägt sie mit dem Futter des Volks.
                h.Honey-=units*Apiary.JarGrams;  // ↳ Nur der Inhalt der vollen Gläser verlässt den Honigraum.
                HiveLot("honig",grade,units,j.Id);a.Jars+=units;  // ↳ Eine Charge mit Herkunft vom Bienenstand.
                if(plates>0){HiveLot("wachs",1,plates,j.Id);a.Wax-=plates*Apiary.PlateGrams;a.Plates+=plates;}  // ↳ Platten aus dem Wachsrest früherer Ernten, eine eigene Ware und kein Teil des Honigs.
                a.Wax=Math.Min(Apiary.WaxLimit,a.Wax+units*Apiary.JarGrams*Apiary.WaxPerKilo/1000);  // ↳ Das Entdeckelungswachs dieser Ernte gehört zur nächsten Platte, der Wachsklotz fasst höchstens 50 kg.
                Revision++;  // ↳ Fenster und Lager aktualisieren.
                return Yes($"{Measures.Count(units,"Glas","Gläser")} {Content.Goods["honig"].Name}"+(plates>0?$" und {plates} × {Content.Goods["wachs"].Name}":"")+  // ↳ Rückmeldung zur Ernte, etwa „1 Glas Blütenhonig“.
                    $"   ·   Güte {Content.Quality[grade]}   ·   −{Euro.Show(cost)}");  // ↳ Mit Güte und Glaskosten.
            case "bee_candle":  // ↳ Kerzen ziehen.
                Pay("Imkereibedarf",cost);  // ↳ Die Dochte dieses Gangs, die neue Kerzencharge trägt sie wie der Honig seine Gläser.
                if(plates>0){  // ↳ Geschmolzene Platten verlassen das Lager wie ein Schaustück der Dorfschau.
                    int bag=Math.Min(F.Bag["wachs"][1],plates);  // ↳ Zuerst die Platten im Korb.
                    F.Bag["wachs"][1]-=bag;F.House["wachs"][1]-=plates-bag;  // ↳ Der Rest kommt aus dem Haus.
                    UseLots("wachs",1,plates);  // ↳ Die ältesten freien Chargen zuerst, reservierte bleiben.
                }  // ↳ Ende der Platten.
                a.Drip+=plates*Apiary.PlateGrams-units*Apiary.CandleGrams;  // ↳ Was nicht in die Kerzen geht, bleibt im Ziehtopf und nie wieder als Platte im Lager.
                HiveLot("kerze",grade,units,j.Id,false);a.Candles+=units;Revision++;  // ↳ Die Kerzen sind eine eigene Charge mit dem Stand als Quelle, keine Ernte.
                return Yes($"{units} × {Content.Goods["kerze"].Name} gezogen"+(plates>0?$"   ·   {Measures.Count(plates,"Wachsplatte","Wachsplatten")} geschmolzen":"")+$"   ·   −{Euro.Show(cost)}");  // ↳ Rückmeldung mit Platten und Dochtkosten, eine Platte in der Einzahl.
            default:return No("Unbekannte Arbeit am Bienenstand.");  // ↳ Fremde Kürzel ablehnen.
        }  // ↳ Ende der Fallunterscheidung.
    }  // ↳ Ende von DoBees

    // Legt Honig, Wachs oder Kerzen als Charge mit dem Bienenstand als Quelle an. Erst der Korb, dann das Haus.
    void HiveLot(string k,int q,int n,int source,bool harvest=true){  // ↳ Gemeinsamer Weg für alle Waren der Imkerei.
        int bag=Math.Min(F.Free(true),n);  // ↳ Was in den Korb passt.
        F.Bag[k][q]+=bag;F.House[k][q]+=n-bag;  // ↳ Der Rest steht im Haus.
        F.Collection[k]=F.Collection.GetValueOrDefault(k)+n;  // ↳ Sammlung des Hofs.
        if(harvest){  // ↳ Kerzen sind verarbeitetes Wachs und keine Ernte des Tages.
            F.Log.Harvest[k]=F.Log.Harvest.GetValueOrDefault(k)+n;  // ↳ Tagesbuch der Ernte.
            F.Log.Grades[q]+=n;  // ↳ Güteverteilung des Tages.
        }  // ↳ Ende der Ernte.
        S.Lots.Add(new(F.Next++,k,q,n,F.Day,F.Day+ShelfLife(k)-1){Source=source});  // ↳ Die Charge kennt ihren Bienenstand.
    }  // ↳ Ende von HiveLot

    // Nachtlauf nach der Bestäubung: gemeinsame Tracht teilen, Vorrat vor Honig, Zehrung, Hunger, Stärke.
    internal void HiveNight(){  // ↳ Einmal je Tagesabschluss.
        if(S.Apiary is not {} a)return;  // ↳ Höfe ohne Bienenstand bleiben unverändert.
        foreach(var h in a.Hives){h.Fed=false;h.Gain=h.Used=0;}  // ↳ Tageswerte neu beginnen.
        var living=a.Hives.Where(h=>!h.Empty).ToList();  // ↳ Nur besetzte Beuten.
        if(living.Count==0)return;  // ↳ Ohne Volk keine Rechnung.
        int season=F.Season,part=SeasonPart,pool=Forage().Total;  // ↳ Tracht des abgelaufenen Tages.
        long demand=living.Sum(h=>(long)Apiary.Reach(h.Bees));  // ↳ Was alle Völker zusammen eintragen könnten.
        int lost=0,hungry=0;  // ↳ Ereignisse der Nacht.
        foreach(var h in living){  // ↳ Jedes Volk für sich.
            int reach=Apiary.Reach(h.Bees);  // ↳ Eigene Sammelleistung.
            int gain=Apiary.Share(pool,demand,reach);  // ↳ Bei knapper Tracht anteilig nach Stärke.
            h.Gain=gain;h.Stores+=gain;  // ↳ Zuerst in den Brutraum.
            if(h.Stores>Apiary.StoreTarget){  // ↳ Der Wintervorrat ist voll.
                h.Honey=Math.Min(Apiary.SuperLimit,h.Honey+h.Stores-Apiary.StoreTarget);h.Stores=Apiary.StoreTarget;  // ↳ Nur der Überschuss geht in den Honigraum.
            }  // ↳ Ende des Überschusses.
            int need=Apiary.Need(h.Bees,season);h.Used=need;  // ↳ Zehrung der Nacht.
            if(h.Stores>=need){h.Stores-=need;h.Hungry=0;}  // ↳ Der Vorrat reicht.
            else if(h.Food>=need){h.Honey-=need-h.Stores;h.Stores=0;h.Hungry=0;}  // ↳ Sonst zehrt das Volk vom Honigraum.
            else{  // ↳ Das Futter ist aufgebraucht.
                h.Stores=h.Honey=0;h.Hungry++;h.Bees-=h.Bees/5;hungry++;  // ↳ Ein Fünftel der Bienen geht verloren.
                if(h.Hungry>=3||h.Bees<Apiary.Weak){h.Bees=h.Hungry=h.Gain=h.Used=0;a.Lost++;lost++;continue;}  // ↳ Nach drei Nächten oder zu schwach geht das Volk ein, die Beute ist leer.
            }  // ↳ Ende des Hungers.
            int target=Apiary.Target(season,part);  // ↳ Sollstärke der Jahreszeit.
            if(h.Bees<target&&season!=3&&h.Food>=1000)h.Bees+=Math.Min(2500,target-h.Bees);  // ↳ Mit Futter wächst das Volk.
            else if(h.Bees>target)h.Bees-=Math.Min(season==3?200:2500,h.Bees-target);  // ↳ Alte Bienen sterben, im Winter langsam.
        }  // ↳ Ende der Völker.
        if(lost>0)F.Log.Events.Add(lost==1?"Ein Bienenvolk ist verhungert. Die Beute ist leer.":$"{lost} Bienenvölker sind verhungert.");  // ↳ Meldung im Tagesbericht.
        else if(hungry>0)F.Log.Events.Add("Bienen ohne Futter   ·   Gib Winterfutter am Bienenstand.");  // ↳ Warnung vor dem Verlust.
    }  // ↳ Ende von HiveNight

    // Preis, Korb und Lager für Honig und Wachs. Neue Höfe und ältere Spielstände erhalten sie leer, wie neue Kulturen.
    internal static void StockApiary(Farm f){  // ↳ Aufruf aus StartGarden und AdoptCatalog.
        foreach(var k in Apiary.Goods){f.Market.TryAdd(k,new());f.Bag.TryAdd(k,new int[3]);f.House.TryAdd(k,new int[3]);}  // ↳ Je Ware ein Tagespreis und drei Güten.
    }  // ↳ Ende von StockApiary

    // Legt beim ersten Bienenstand die Imkerei an.
    void InstallHive(Site b){  // ↳ Aufruf aus Install.
        S.Apiary??=new(){Since=F.Day};  // ↳ Der erste Stand eröffnet die Imkerei.
        S.Apiary.Hives.Add(new(){Id=b.Id});  // ↳ Eine leere Beute.
    }  // ↳ Ende von InstallHive

    internal static void ValidateApiary(State s){  // ↳ Prüft die Imkerei beim Laden.
        void Check(bool ok){if(!ok)throw new InvalidDataException("Ungültige Imkerei oder Honigbilanz.");}  // ↳ Eine Meldung für alle Fehler.
        var f=s.Farm;  // ↳ Hof des Spielstands.
        var stands=s.Sites.Where(b=>b.Kind=="hive").ToList();  // ↳ Alle Bienenstände.
        Check(stands.All(b=>b.Owner==0));  // ↳ Bienenstände gehören immer zum eigenen Hof.
        if(s.Apiary is not {} a){Check(stands.Count==0);return;}  // ↳ Ohne Imkerei kein Stand.
        Check(a.Since>=1&&a.Since<=f.Day&&a.Wax is >=0 and <=Apiary.WaxLimit&&a.Bought>=0&&a.Lost>=0&&a.Given>=0&&  // ↳ Zähler im gültigen Bereich.
            a.Jars>=0&&a.Plates>=0&&a.Jars<=f.Collection.GetValueOrDefault("honig")&&a.Plates<=f.Collection.GetValueOrDefault("wachs"));  // ↳ Geerntet ist höchstens, was der Hof gesammelt hat.
        Check(a.Drip is >=0 and <Apiary.DripLimit&&a.Candles>=0&&a.Candles<=f.Collection.GetValueOrDefault("kerze")&&  // ↳ Ziehtopf im Rahmen, Kerzen nur aus der Imkerei.
            a.Candles*Apiary.CandleGrams+a.Drip<=a.Plates*Apiary.PlateGrams);  // ↳ Kerzen und Restwachs stammen aus geernteten Platten, nie aus dem Nichts.
        Check(a.Hives.Count==stands.Count&&a.Hives.Select(h=>h.Id).SequenceEqual(stands.Select(b=>b.Id).Order()));  // ↳ Je Stand genau eine Beute in Bauordnung.
        foreach(var h in a.Hives){  // ↳ Jede Beute.
            Check(h.Bees==0?h.Stores==0&&h.Honey==0&&h.Hungry==0&&h.Gain==0&&h.Used==0:h.Bees is >=Apiary.Weak and <=60_000);  // ↳ Leere Beuten tragen weder Vorrat noch Honig noch Tageswerte.
            Check(h.Stores is >=0 and <=Apiary.StoreTarget&&h.Honey is >=0 and <=Apiary.SuperLimit&&h.Hungry is >=0 and <=2);  // ↳ Vorrat und Honigraum im Rahmen.
            Check(h.Since>=0&&h.Since<=f.Day&&h.Checked>=0&&h.Checked<=f.Day&&h.Gain>=0&&h.Used>=0&&(!h.Fed||h.Bees>0));  // ↳ Tage und Tageswerte plausibel.
        }  // ↳ Ende der Beuten.
        Check(a.Bought-a.Lost-a.Given==a.Hives.Count(h=>h.Bees>0));  // ↳ Jedes lebende Volk wurde gekauft und nicht abgegeben.
    }  // ↳ Ende von ValidateApiary
}  // ↳ Ende von Valley
