using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// One direct manipulation at an object in the world. Availability, the wording of a
// refusal and the forecast come from the command that later queues the work.
// Minutes and metres describe this step from the end of the current work list.
public sealed record WorldAction(string Key,string Label,bool Ready,string Reason,string Effect,string Needs,  // ↳ Definiert den Datensatz WorldAction
    double Minutes,double Metres,decimal Money,decimal Water,bool Primary);  // ↳ Übernimmt Minutes vom Typ double

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int PauseMinutes=30,PauseRelief=10;  // ↳ Legt PauseMinutes, PauseRelief vom Typ int an

    sealed record Handle(string Key,string Label,Func<Result> Plan,Func<string> Effect)  // ↳ Definiert den Datensatz Handle
    {  // ↳ Beginn von Handle
        // A planning command may accept work that the arrival check would drop.
        public Func<string?>? Guard {get;init;}  // ↳ Definiert die Eigenschaft Guard vom Typ Func<string?>?
        public string Needs {get;init;}="";  // ↳ Definiert die Eigenschaft Needs vom Typ string
        public decimal Money {get;init;}  // ↳ Definiert die Eigenschaft Money vom Typ decimal
        public Func<decimal>? Drawn {get;init;}  // ↳ Definiert die Eigenschaft Drawn vom Typ Func<decimal>?
        public bool Lead {get;init;}  // ↳ Definiert die Eigenschaft Lead vom Typ bool
    }  // ↳ Ende von Handle

    // A plain walk is not work. A direct action at an object replaces it.
    bool Strolling=>Player.Jobs.Count>0&&Player.Jobs.TrueForAll(j=>j.Tool=="walk");  // ↳ Strolling liefert Player.Jobs.Count>0&&Player.Jobs…

    // Ego-Ansicht (BP-100.03): Ein Schritt in Blickrichtung ersetzt nur einen reinen Laufweg, nie begonnene Arbeit.
    public Result EgoStep(Cell goal)  // ↳ Lenkt die Hofperson in der Ego-Ansicht über denselben Gehbefehl wie „Hingehen“.
    {  // ↳ Beginn von EgoStep
        if(Player.Jobs.Count>0&&!Strolling)return No("Erst den laufenden Auftrag abschließen.");  // ↳ Aufträge mit Arbeit, Ware oder Geld bleiben unangetastet.
        if(Player.Jobs.Count==1&&Player.Jobs[0].Goal==goal)return Yes("");  // ↳ Dasselbe Ziel erneut zu setzen ändert weder Weg noch Revision.
        var kept=Player.Jobs.ToArray();  // ↳ Merkt sich den bisherigen Laufweg für eine Ablehnung.
        Player.Jobs.Clear();  // ↳ Der neue Schritt ersetzt den alten Laufweg vollständig.
        var result=Order("walk",goal);  // ↳ Dieselbe Prüfung auf Region, freien Platz und Besuch wie beim Gehbefehl.
        if(!result.Ok){Player.Jobs.AddRange(kept);return result;}  // ↳ Ein blockiertes Feld lässt den vorigen Weg unverändert weiterlaufen.
        if(kept.Length>0){Player.Road.Clear();Player.Work=0;Revision++;}  // ↳ Wie bei einem Handgriff endet nur der begonnene Fußschritt, der Rest des alten Wegs entfällt.
        return result;  // ↳ Meldet den angenommenen Gehbefehl.
    }  // ↳ Ende von EgoStep

    public IReadOnlyList<WorldAction> ActionsAt(int site,string seed="",int density=0)  // ↳ Definiert ActionsAt mit Rückgabetyp IReadOnlyList<WorldAction>
    {  // ↳ Beginn von ActionsAt
        if(By(site) is not {} b)return [];  // ↳ Liefert [], falls By(site) is not {} b
        var list=new List<WorldAction>();  // ↳ Initialisiert list mit ein neues Objekt vom Typ List<WorldAction>
        bool lead=false;  // ↳ Initialisiert lead mit false
        foreach(var handle in HandlesAt(b,seed,density)){  // ↳ Verarbeitet jedes handle aus HandlesAt(b,seed,density)
            var action=Assess(handle);  // ↳ Initialisiert action mit Assess(handle)
            if(action.Ready&&handle.Lead&&!lead){action=action with{Primary=true};lead=true;}  // ↳ Führt den Zweig aus, wenn action.Ready&&handle.Lead&&!lead
            list.Add(action);  // ↳ Ergänzt action in list
        }  // ↳ Ende von Schleife über HandlesAt(b,seed,density)
        return list;  // ↳ Liefert list
    }  // ↳ Ende von ActionsAt

    public Result Perform(int site,string key,string seed="",int density=0)  // ↳ Definiert Perform mit Rückgabetyp Result
    {  // ↳ Beginn von Perform
        if(By(site) is not {} b)return No("Dieses Objekt gibt es nicht mehr.");  // ↳ Meldet die Ablehnung „Dieses Objekt gibt es nicht mehr.“, falls By(site) is not {} b
        var handle=HandlesAt(b,seed,density).FirstOrDefault(h=>h.Key==key);  // ↳ Initialisiert handle mit den ersten Treffer oder den Standardwert aus HandlesAt(b,seed,density…
        if(handle==null)return No("Dieser Handgriff ist hier nicht möglich.");  // ↳ Meldet die Ablehnung „Dieser Handgriff ist hier nicht möglich.“, falls handle==null
        if(handle.Guard?.Invoke() is {} refusal)return No(refusal);  // ↳ Ruft No mit refusal auf, falls handle.Guard?.Invoke() is {} refusal
        bool stroll=Strolling;  // ↳ Initialisiert stroll mit Strolling
        var kept=stroll?Player.Jobs.ToArray():null;  // ↳ Initialisiert kept mit je nach stroll entweder Player.Jobs… oder null
        if(stroll)Player.Jobs.Clear();  // ↳ Leert Player.Jobs, falls stroll
        var result=handle.Plan();  // ↳ Initialisiert result mit handle.Plan()
        if(kept==null)return result;  // ↳ Liefert result, falls kept==null
        if(!result.Ok){Player.Jobs.Clear();Player.Jobs.AddRange(kept);return result;}  // ↳ Führt den Zweig aus, wenn !result.Ok
        // Keep the half-finished footstep, drop only the rest of the old route.
        Player.Road.Clear();Player.Work=0;Revision++;  // ↳ Leert Player.Road
        return result;  // ↳ Liefert result
    }  // ↳ Ende von Perform

    // Queue through the real command, read the appended work and take it out again.
    // Planning commands only append to the player's list and count a revision.
    WorldAction Assess(Handle handle)  // ↳ Definiert Assess mit Rückgabetyp WorldAction
    {  // ↳ Beginn von Assess
        WorldAction Blocked(string reason)=>new(handle.Key,handle.Label,false,reason,"",handle.Needs,0,0,handle.Money,0,false);  // ↳ Definiert die lokale Funktion Blocked
        if(handle.Guard?.Invoke() is {} refusal)return Blocked(refusal);  // ↳ Liefert Blocked(refusal), falls handle.Guard?.Invoke() is {} refusal
        var kept=Player.Jobs.ToArray();  // ↳ Initialisiert kept mit ein Array aus Player.Jobs
        var flowers=S.Bouquet;  // ↳ Auch die reservierte Terrasse gehört nur zur Vorschau.
        int revision=Revision;  // ↳ Initialisiert revision mit Revision
        bool stroll=Strolling;  // ↳ Initialisiert stroll mit Strolling
        if(stroll)Player.Jobs.Clear();  // ↳ Leert Player.Jobs, falls stroll
        Result result;TaskOrder[] queued;  // ↳ Legt result vom Typ Result an
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            result=handle.Plan();  // ↳ Setzt result auf handle.Plan()
            queued=Player.Jobs.Skip(stroll?0:kept.Length).ToArray();  // ↳ Setzt queued auf ein Array aus Player.Jobs.Skip(stroll?0:kept.Length)
        }finally{  // ↳ Ende von geschützter Abschnitt
            Player.Jobs.Clear();Player.Jobs.AddRange(kept);Revision=revision;S.Bouquet=flowers;  // ↳ Leert Player.Jobs
        }  // ↳ Ende von Aufräumarbeiten
        if(!result.Ok)return Blocked(result.Message);  // ↳ Liefert Blocked(result.Message), falls !result.Ok
        var from=stroll||kept.Length==0?Player.Next??Player.At:kept[^1].Goal;  // ↳ Initialisiert from mit je nach stroll||kept.Length==0 entweder Player.Next??Play… oder kept[^1].Goal
        var (minutes,metres,water)=Forecast(from,queued,stroll||kept.Length==0);  // ↳ Setzt var (minutes,metres,water) auf Forecast(from,queued,stroll||kept.Length=…
        return new(handle.Key,handle.Label,true,"",handle.Effect(),handle.Needs,minutes,metres,handle.Money,  // ↳ Liefert eine neue Instanz mit (handle.Key,handle.Label,true,"",handle…
            water+(handle.Drawn?.Invoke()??0),false);  // ↳ Übergibt water+(handle.Drawn?.Invoke()??0)
    }  // ↳ Ende von Assess

    // The same walking costs, work lengths and refill rule as the simulation step.
    (double Minutes,double Metres,decimal Water) Forecast(Cell from,IReadOnlyList<TaskOrder> queued,bool fromHere)  // ↳ Definiert Forecast mit Rückgabetyp (double Minutes,double Metres,decimal…
    {  // ↳ Beginn von Forecast
        double seconds=0,metres=0;  // ↳ Legt seconds, metres vom Typ double an
        decimal can=S.Water.Can,well=S.Water.Well,used=0;  // ↳ Legt can, well, used vom Typ decimal an
        var at=from;  // ↳ Initialisiert at mit from
        if(fromHere&&Player.Next is Cell step){  // ↳ Führt den Zweig aus, wenn fromHere&&Player.Next is Cell step
            seconds+=(1-Player.Alpha)*Map.Cost(Player.At,step);  // ↳ Ergänzt seconds um (1-Player.Alpha)*Map.Cost…
            metres+=(1-Player.Alpha)*Map.Distance(Player.At,step);  // ↳ Ergänzt metres um (1-Player.Alpha)*Map.Distance…
        }  // ↳ Ende von Bedingung fromHere&&Player.Next is Cell…
        void Walk(Cell goal){  // ↳ Definiert die lokale Funktion Walk
            if(at==goal||Map.Find(at,goal) is not {} road)return;  // ↳ Beendet den Aufruf, falls at==goal||Map.Find(at,goal) is not {}…
            foreach(var next in road){seconds+=Map.Cost(at,next);metres+=Map.Distance(at,next);at=next;}  // ↳ Verarbeitet jedes next aus road
        }  // ↳ Ende von Walk
        foreach(var job in queued){  // ↳ Verarbeitet jedes job aus queued
            decimal need=job.Tool=="hen_water"&&S.Flocks.Find(f=>f.Id==job.Id) is {} flock?flock.Need-flock.Water:  // ↳ Initialisiert need mit je nach job.Tool=="hen_water"&&S… entweder flock.Need-flock… oder job.Tool=…
                job.Tool=="cook"?KitchenWater(job):WaterRequired(job);  // ↳ Küchenaufträge mit Trichter oder Flaschen brauchen mehr Wasser.
            if(job.Tool=="fill"){  // ↳ Führt den Zweig aus, wenn job.Tool=="fill"
                Walk(job.Goal);seconds+=Length(job);  // ↳ Ruft Walk mit job.Goal auf
                decimal drawn=Math.Min(well,S.Water.LitresPerCan-can);can+=drawn;well-=drawn;  // ↳ Initialisiert drawn mit den kleineren Wert aus (well,S.Water.LitresPerCan-can)
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung job.Tool=="fill"
            do{  // ↳ Durchläuft den Block mindestens einmal
            if(well>0&&can<need&&job.Tool is "water" or "roots"){  // ↳ Führt den Zweig aus, wenn well>0&&can<need&&job.Tool is "water" or…
                Walk(HoseServes(Player,job)?job.Goal:Well.Door);seconds+=Duration("fill");  // ↳ Füllt am Brunnen, mit Schlauchwagen am Beet (BP-042.09).
                decimal drawn=Math.Min(well,S.Water.LitresPerCan-can);can+=drawn;well-=drawn;  // ↳ Initialisiert drawn mit den kleineren Wert aus (well,S.Water.LitresPerCan-can)
            }  // ↳ Ende von Bedingung well>0&&can<need&&job.Tool is…
            Walk(job.Goal);  // ↳ Ruft Walk mit job.Goal auf
            seconds+=Length(job)/Rate(Player,job);  // ↳ Ergänzt seconds um Length(job)/Rate(Player,job)
            decimal poured=Math.Min(can,need);can-=poured;used+=poured;need-=poured;  // ↳ Initialisiert poured mit den kleineren Wert aus (can,need)
            }while(job.Tool=="water"&&need>0&&well>0);  // ↳ Ende von Schleife über queued
        }  // ↳ Ende von Schleife über queued
        return (seconds*ClockRate,metres,used);  // ↳ Liefert (seconds*ClockRate,metres,used)
    }  // ↳ Ende von Forecast

    string? Room(int units)=>units>LoadLimit?"Die Ernte passt nicht in den Korb.":  // ↳ Room liefert je nach units>LoadLimit entweder "Die Ernte passt… oder units>Capacity-St…
        units>Capacity-Stock?$"Im Lager sind nur {Capacity-Stock} von {units} nötigen Plätzen frei.":null;  // ↳ Verknüpft die Teilausdrücke mit >

    static string Percent(double value)=>Math.Round(value).ToString("0",System.Globalization.CultureInfo.InvariantCulture);  // ↳ Percent liefert Math.Round(value).ToString("0",System…

    IEnumerable<Handle> HandlesAt(Site b,string seed,int density)  // ↳ Definiert HandlesAt mit Rückgabetyp IEnumerable<Handle>
    {  // ↳ Beginn von HandlesAt
        if(b.Owner==0){  // ↳ Führt den Zweig aus, wenn b.Owner==0
            if(b.Grows&&F.Find(b.Id) is {} bed){  // ↳ Führt den Zweig aus, wenn b.Grows&&F.Find(b.Id) is {} bed
                foreach(var handle in BedHandles(b,bed,seed,density))yield return handle;  // ↳ Verarbeitet jedes handle aus BedHandles(b,bed,seed,density)
                if(b.Kind=="glass")foreach(var handle in GlassHandles(b))yield return handle;  // ↳ Danach Lüftung, Fensteröffner und Schattierung (BP-045.06/07).
            }else if(b.Kind=="apple"&&Fruit(b.Id) is {} tree){  // ↳ Ende von Bedingung b.Grows&&F.Find(b.Id) is {} bed
                yield return new("pick",Label("pick"),()=>Order("pick",b.At),()=>$"+{tree.Fruit} {FruitOn(tree).Plural}"){  // ↳ Gibt new("pick",Label("pick"),()=>Order("pick"… als nächsten Wert aus
                    Guard=()=>tree.Fruit>0?Room(tree.Fruit):null,Lead=true};  // ↳ Setzt Guard auf ()=>tree.Fruit>0?Room(tree.Fruit):null
                if(tree.Ground>0)yield return new(GatherWork,Label(GatherWork),()=>Order(GatherWork,b.At),()=>CanTend(GatherWork,b.At).Message){Lead=true};  // ↳ Nur mit Fallobst unter dem Baum (BP-034.13).
                yield return new("roots",Label("roots"),()=>Order("roots",b.At),  // ↳ Gibt new("roots",Label("roots"),()=>Order… als nächsten Wert aus
                    ()=>$"Wurzelwasser {tree.Moisture} → {Math.Min(4,tree.Moisture+(int)Math.Min(S.Water.Can+S.Water.Well,4-tree.Moisture))} von 4 l"){Lead=true};  // ↳ Übergibt ()=>$"Wurzelwasser {tree.Moisture} → {Math…
                yield return new("prune",Label("prune"),()=>Order("prune",b.At),()=>CanTend("prune",b.At).Message);  // ↳ Gibt new("prune",Label("prune"),()=>Order… als nächsten Wert aus
            }else if(b.Kind=="well"){  // ↳ Ende von Bedingung b.Kind=="apple"&&Fruit(b.Id) is…
                yield return new("fill","Kanne füllen",()=>Order("fill",b.At),  // ↳ Gibt new("fill","Kanne füllen",()=>Order("fill"… als nächsten Wert aus
                    ()=>$"+{Measures.Show(Math.Min(S.Water.Well,S.Water.LitresPerCan-S.Water.Can),Unit.Litre)} in der Kanne"){  // ↳ Übergibt ()=>$"+{Measures.Show(Math.Min(S.Water…
                    Guard=()=>S.Water.Can>=S.Water.LitresPerCan?"Die Kanne ist voll.":S.Water.Well<=0?"Der Brunnen füllt sich über Nacht.":null,Lead=true};  // ↳ Setzt Guard auf ()=>S.Water.Can>=S.Water.LitresPerCan?"Die…
                yield return new("drink","Trinken",()=>Refresh("drink",false),  // ↳ Am Brunnen immer Brunnenwasser, auch wer im Eigenheim wohnt.
                    ()=>$"Durst {Percent(S.Body.Thirst)} → {Percent(Math.Max(0,S.Body.Thirst-60))} %"){  // ↳ Übergibt ()=>$"Durst {Percent(S.Body.Thirst)} →…
                    Needs="1 l",Drawn=()=>1,Lead=true};  // ↳ Setzt Needs auf "1 l"
            }else if(b.Kind=="pump"){  // ↳ Ende von Bedingung b.Kind=="well"
                yield return new("store","Kanne in Tonne leeren",()=>Order("store",b.At),  // ↳ Gibt new("store","Kanne in Tonne leeren",()… als nächsten Wert aus
                    ()=>$"+{Measures.Show(Math.Min(S.Water.Can,S.Water.TankCapacity-S.Water.Reserve),Unit.Litre)} in der Regenstation"){  // ↳ Übergibt ()=>$"+{Measures.Show(Math.Min(S.Water.Can…
                    Guard=()=>S.Water.Can<=0?"Die Kanne ist leer.":S.Water.Reserve>=S.Water.TankCapacity?"Die Tonne ist voll.":null,Lead=true};  // ↳ Setzt Guard auf ()=>S.Water.Can<=0?"Die Kanne ist leer.":S…
                yield return Switch(b);  // ↳ Gibt Switch(b) als nächsten Wert aus
            }else if(b.Kind=="lamp"){  // ↳ Ende von Bedingung b.Kind=="pump"
                yield return Switch(b);  // ↳ Gibt Switch(b) als nächsten Wert aus
            }else if(b.Kind=="coop"&&S.Flocks.Find(f=>f.Id==b.Id) is {} flock){  // ↳ Ende von Bedingung b.Kind=="lamp"
                yield return new("hen_collect",Label("hen_collect"),()=>Poultry(b.Id,"collect"),  // ↳ Gibt new("hen_collect",Label("hen_collect"),()… als nächsten Wert aus
                    ()=>{int n=Math.Min(LoadLimit,flock.Eggs.Count);return n==1?"+1 Ei":$"+{n} Eier";}){Lead=true};  // ↳ Übergibt ()=>{int n=Math.Min(LoadLimit,flock.Eggs…
                yield return new("hen_feed",Label("hen_feed"),()=>Poultry(b.Id,"feed"),  // ↳ Gibt new("hen_feed",Label("hen_feed"),()… als nächsten Wert aus
                    ()=>"Der Trog reicht danach für heute."){Needs=flock.Need>flock.Feed?$"{flock.Need-flock.Feed} × Futter":"",Lead=true};  // ↳ Übergibt ()=>"Der Trog reicht danach für heute."
                yield return new("hen_water",Label("hen_water"),()=>Poultry(b.Id,"water"),  // ↳ Gibt new("hen_water",Label("hen_water"),()… als nächsten Wert aus
                    ()=>"Die Tränke reicht danach für heute."){Lead=true};  // ↳ Übergibt ()=>"Die Tränke reicht danach für heute."
                yield return new("hen_care",Label("hen_care"),()=>Poultry(b.Id,"care"),  // ↳ Gibt new("hen_care",Label("hen_care"),()… als nächsten Wert aus
                    ()=>$"Wohlbefinden {flock.Joy} → {Math.Min(100,flock.Joy+CareJoy(true))} %");  // ↳ Die Vorschau nennt denselben Wert wie die eigene Pflege, mit oder ohne Ruhige Hand.
            }else if(b.Kind=="kitchen"&&Stove(b.Id) is {} stove){  // ↳ Ende von Bedingung b.Kind=="coop"&&S.Flocks.Find(f…
                int batch=stove.Ready.Count>0?stove.Ready.Keys.Min():0;  // ↳ Initialisiert batch mit je nach stove.Ready.Count>0 entweder stove.Ready.Keys… oder 0
                yield return new("jar",Label("jar"),()=>FetchJar(b.Id,batch),  // ↳ Gibt new("jar",Label("jar"),()=>FetchJar(b.Id… als nächsten Wert aus
                    ()=>$"1 × {Content.Goods[Pot(batch)!.K].Name} · haltbar ab Tag {stove.Ready[batch]}"){Lead=true};  // ↳ Übergibt ()=>$"1 × {Content.Goods[Pot(batch)!.K]…
            }else if(b.Kind=="hive"&&Colony(b.Id) is {} colony){  // ↳ Handgriffe am Bienenstand aus Apiary.cs.
                foreach(var handle in BeeHandles(b,colony))yield return handle;  // ↳ Dieselben Arbeiten wie im Fenster der Imkerei.
            }else if(b.Kind==Smokery.Kind){  // ↳ Handgriffe an der Räucherkammer aus Smokery.cs (BP-047.13).
                foreach(var handle in SmokeHandles(b))yield return handle;  // ↳ Je Fischart mit freiem Vorrat ein Räuchergang wie im Fenster.
            }else if(b.Kind=="hut"){  // ↳ Ende von Bedingung b.Kind=="kitchen"&&Stove(b.Id)…
                if(S.Windfall is {Count:>0})yield return new(SortWork,Label(SortWork),()=>Order(SortWork,b.At),()=>CanTend(SortWork,b.At).Message){Lead=true};  // ↳ Nur mit gefüllter Fallobstkiste.
                yield return new("snack",Label("snack"),()=>Refresh("snack"),  // ↳ Gibt new("snack",Label("snack"),()=>Refresh… als nächsten Wert aus
                    ()=>$"1 × {Content.Goods[Snack()!.K].Name} · Hunger {Percent(S.Body.Hunger)} → {Percent(Math.Max(0,S.Body.Hunger-40))} %");  // ↳ Übergibt ()=>$"1 × {Content.Goods[Snack()!.K].Name}…
                yield return new("meal",Label("meal"),()=>Refresh("meal",false),  // ↳ Am Landhaus die bezahlte Mahlzeit, auch wer im Eigenheim wohnt.
                    ()=>$"Hunger {Percent(S.Body.Hunger)} → {Percent(Math.Max(0,S.Body.Hunger-65))} %"){  // ↳ Übergibt ()=>$"Hunger {Percent(S.Body.Hunger)} →…
                    Needs=Euro.Show(MealPrice),Money=MealPrice};  // ↳ Setzt Needs auf Euro.Show(MealPrice)
            }else if(b.Kind==HouseKind&&b.House is {} plan){  // ↳ Alltag im Eigenheim (BP-021.41): Kochen, Trinken und Pausen an den eigenen Möbeln.
                foreach(var handle in HomeHandles(plan))yield return handle;  // ↳ Dieselben Wege wie im Reiter „Wohnen“.
            }else if(b.Kind=="chair"&&FurnitureOwner(b.Id) is {} owner){  // ↳ Die Aktion am Gartenstuhl folgt genau diesem Sitz, auch bei anderer Vorliebe.
                yield return new("sit","Hier sitzen",()=>PauseHere(owner.Table,owner.Number),RestEffect){Lead=true};  // ↳ Weg und Zeit aus dem tatsächlichen Auftrag vorhersagen.
            }else if(b.Kind=="terrace"){  // ↳ Ende von Bedingung b.Kind=="hut"
                yield return new("sit",Label("sit"),()=>Pause(b.Id),RestEffect){Lead=true};  // ↳ Am Tisch gilt wie bisher der bevorzugte Platz.
                if(S.Bouquet?.Phase==BouquetPhase.Bound)
                    yield return new("vase_set",Label("vase_set"),()=>PlaceBouquet(b.Id),()=>"Strauß aus dem Haus auf den Tisch stellen. Die Haltbarkeit bleibt gleich.");
                if(S.Bouquet?.Phase==BouquetPhase.Vase&&HoldsVase(b.Id))
                    yield return new("vase_collect",Label("vase_collect"),()=>CollectBouquet(b.Id),()=>"Die frischen Stiele kommen zurück ins Haus.");
            }  // ↳ Ende von Bedingung b.Kind=="terrace"
            foreach(var handle in FittingHandles(b))yield return handle;  // ↳ Einbauten wie Kistenregal und Traufrinne an passenden eigenen Häusern (BP-021.32).
        }  // ↳ Ende von Bedingung b.Owner==0
        yield return new("walk","Hingehen",()=>Approach(b) is {} goal?Order("walk",goal):No("Kein freier Platz am Objekt."),  // ↳ Gibt new("walk","Hingehen",()=>Approach(b) is… als nächsten Wert aus
            ()=>b.Entrance&&b.Solid?"Zum Eingang gehen.":"Direkt dorthin gehen."){  // ↳ Übergibt ()=>b.Entrance&&b.Solid?"Zum Eingang gehen…
            Guard=()=>Player.Next==null&&Player.Jobs.Count==0&&Approach(b)==Player.At?"Du stehst schon hier.":null};  // ↳ Setzt Guard auf ()=>Player.Next==null&&Player.Jobs.Count=…
    }  // ↳ Ende von HandlesAt

    IEnumerable<Handle> BedHandles(Site b,Tile bed,string seed,int density)  // ↳ Definiert BedHandles mit Rückgabetyp IEnumerable<Handle>
    {  // ↳ Beginn von BedHandles
        if(bed.Crop==""){  // ↳ Führt den Zweig aus, wenn bed.Crop==""
            if(Content.Crop(seed)&&Planting.Valid(density)){  // ↳ Führt den Zweig aus, wenn Content.Crop(seed)&&Planting.Valid…
                var good=Content.Goods[seed];var pattern=Planting.For(good,density).On(bed.SquareMetres);  // ↳ Initialisiert good mit Content.Goods[seed]
                var source=Source(seed,pattern.Portions,Player.Jobs);  // ↳ Initialisiert source mit Source(seed,pattern.Portions,Player.Jobs)
                yield return new("sow",good.Name+" säen",()=>Order("sow",b.At,seed,density),  // ↳ Gibt new("sow",good.Name+" säen",()=>Order… als nächsten Wert aus
                    ()=>(pattern.Plants==1?"1 Platz":$"{pattern.Plants} Plätze")+$" · reif nach {good.Days} Tagen"){  // ↳ Übergibt ()=>(pattern.Plants==1?"1…
                    Needs=source.Line>0?$"{pattern.Portions} × {source.Name}":$"{pattern.Portions} × Saat",Lead=true};  // ↳ Setzt Needs auf je nach source.Line>0 entweder $"{pattern… oder $"{pattern…
            }  // ↳ Ende von Bedingung Content.Crop(seed)&&Planting…
            if(b.Kind=="bed"&&SoilProbeCrop(b.Id,seed) is {} probe)  // ↳ Freilandbeet mit gewählter oder geplanter Kultur (BP-103.15).
                yield return new("soil_probe",Label("soil_probe"),()=>Order("soil_probe",b.At,probe.Crop),()=>SoilProbeEffect(b.Id,probe));  // ↳ Misst in der Saattiefe dieser Kultur.
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung bed.Crop==""
        string name=Content.Goods[bed.Crop].Name;  // ↳ Initialisiert name mit Content.Goods[bed.Crop].Name
        yield return new("harvest",Label("harvest"),()=>Order("harvest",b.At),  // ↳ Gibt new("harvest",Label("harvest"),()=>Order… als nächsten Wert aus
            ()=>$"{Game.HarvestUnits(bed)} × {name} · Güte {Content.Quality[Game.Grade(bed)]}"+  // ↳ Übergibt ()=>$"{Game.HarvestUnits(bed)} × {name} ·…
                (Bloom.Game.PerennialHerb(bed.Crop)&&bed.Round+1>=bed.Definition.Cycles?" · Letzte Ernte räumt das Beet. Rückschnitt erhält die Wurzeln.":"")){  // ↳ Setzt BedHandles fort
            Guard=()=>bed.Ready?Room(Picking(bed)):null,Lead=true};  // ↳ Setzt Guard auf ()=>bed.Ready?Room(Picking(bed)):null
        if(Bloom.Game.PerennialHerb(bed.Crop))  // ↳ Gibt new("cutback","Zurückschneiden",()=>Order… als nächsten Wert aus, falls Bloom.Game.PerennialHerb(bed.Crop)
            yield return new("cutback","Zurückschneiden",()=>Order("cutback",b.At),  // ↳ Gibt new("cutback","Zurückschneiden",()=>Order… als nächsten Wert aus
                ()=>$"{Game.HarvestUnits(bed)} × {name}. Wurzeln bleiben, neue Ernte nach {bed.Definition.Regrow} Wachstumsnächten."){  // ↳ Übergibt ()=>$"{Game.HarvestUnits(bed)} × {name}.…
                Guard=()=>bed.Ready?Room(Picking(bed)):null};  // ↳ Setzt Guard auf ()=>bed.Ready?Room(Picking(bed)):null
        yield return new("weed",Label("weed"),()=>Order("weed",b.At),()=>"Unkraut entfernen. Die Güte bleibt erhalten."){Lead=true};  // ↳ Gibt new("weed",Label("weed"),()=>Order("weed"… als nächsten Wert aus
        yield return new("water",Label("water"),()=>Order("water",b.At),()=>{  // ↳ Gibt new("water",Label("water"),()=>Order… als nächsten Wert aus
            var p=S.Water.Preview(bed,null,null);  // ↳ Initialisiert p mit S.Water.Preview(bed,null,null)
            return $"Bodenfeuchte {Percent((double)p.Before)} → {Percent((double)p.After)} %"+(p.Draw>0?" · vorher Kanne füllen":"");  // ↳ Liefert $"Bodenfeuchte {Percent((double)p.Before)}…
        }){Lead=true};  // ↳ Ende von anonyme Funktion
        yield return new("feed",Label("feed"),()=>Order("feed",b.At),()=>b.Form?.Slice!=null  // ↳ Die Vorschau unterscheidet den Teilbereich vom ganzen Beet.
            ?$"Nur #{b.Id} düngen. Nachbarn unverändert.":"Kompost einarbeiten. Gleicht fehlende Nährstoffe aus."){Needs="1 × Kompost"};  // ↳ Auch im Mischbeet benötigt genau ein Ziel eine Portion.
        if(SeedCrop(bed.Crop))  // ↳ Gibt new("save_seed",Label("save_seed"),()… als nächsten Wert aus, falls SeedCrop(bed.Crop)
            // The bed gives as many portions as it would give harvest units. A pollinated bed gives the seed of the cross.
            yield return new("save_seed",Label("save_seed"),()=>Order("save_seed",b.At),  // ↳ Gibt new("save_seed",Label("save_seed"),()… als nächsten Wert aus
                ()=>$"{Portions(SeedPortions(bed))} {(History(bed) is {Sire:>0}?"der Kreuzung ":"")}statt Ernte"+  // ↳ Übergibt ()=>$"{Portions(SeedPortions(bed))} {…
                    (Selecting(bed) is {} chosen?$", Auslese {TraitShort(chosen)}":"")+". Das Beet wird geräumt.");  // ↳ Setzt BedHandles fort
        yield return new("nurse",Label("nurse"),()=>Order("nurse",b.At),()=>NursingEffect(b,bed));  // ↳ Die gemeinsame Auftragsprüfung erklärt auch gesunde Pflanzen und vergebene Arbeit.
    }  // ↳ Ende von BedHandles

    Handle Switch(Site b)  // ↳ Definiert Switch mit Rückgabetyp Handle
    {  // ↳ Beginn von Switch
        var control=ControlFor(b)!;  // ↳ Initialisiert control mit ControlFor(b)!
        bool on=!Connected(b.Id);  // ↳ Initialisiert on mit !Connected(b.Id)
        return new(b.Kind=="pump"?"valve":"switch",on?control.TurnOn:control.TurnOff,()=>SetFixture(b.Id,on),()=>control.Effect){Lead=b.Kind=="lamp"};  // ↳ Liefert eine neue Instanz mit (b.Kind=="pump"?"valve":"switch"…
    }  // ↳ Ende von Switch

    // The entrance, or for posts and trees the nearest free neighbouring square.
    Cell? Approach(Site b)  // ↳ Definiert Approach mit Rückgabetyp Cell?
    {  // ↳ Beginn von Approach
        if(!b.Solid)return b.At;  // ↳ Liefert b.At, falls !b.Solid
        if(b.Entrance)return Map.Free(b.Door)?b.Door:null;  // ↳ Liefert je nach Map.Free(b.Door) entweder b.Door oder null, falls b.Entrance
        var around=new HashSet<Cell>();  // ↳ Initialisiert around mit ein neues Objekt vom Typ HashSet<Cell>
        foreach(var cell in b.Cells())  // ↳ Verarbeitet jedes cell aus b.Cells()
            foreach(var (dx,dz) in new (int,int)[]{(1,0),(-1,0),(0,1),(0,-1)})  // ↳ Setzt Approach fort
                if(Map.Free(cell.Offset(dx,dz)))around.Add(cell.Offset(dx,dz));  // ↳ Ergänzt cell.Offset(dx,dz) in around, falls Map.Free(cell.Offset(dx,dz))
        return around.Count==0?null:Map.Nearest(Player.Next??Player.At,around);  // ↳ Liefert je nach around.Count==0 entweder null oder Map.Nearest…
    }  // ↳ Ende von Approach

    // A short rest at the garden table. Time passes at the normal pace, sleep stays at the house.
    (WayMap Map,Cell From,Cell Door,bool Reachable)? pauseAccess;  // ↳ Die Objektkarte fragt denselben Zugang häufig ab. Beim Kartenwechsel verfällt das Ergebnis.
    public string RestEffect()=>$"Müdigkeit −{Percent(Math.Min(S.Body.Fatigue,PauseRelief))} % nach {PauseMinutes} Minuten";  // ↳ Die gleiche Erholung gilt am Tisch und auf der Wiese.
    static int PauseNumber(Site table,int? chosen)=>chosen??(table.ChairColours.SecondChair==true?2:1);  // ↳ Aufträge ohne Einzelwahl verwenden weiter den gespeicherten Lieblingsplatz.
    Cell? PauseDoor(Site table,int number){  // ↳ Ein Auftrag behält seine Tischkennung, aber der Weg endet am tatsächlichen Standort.
        if(table.ChairColours.InStore(number))return null;  // ↳ Eine gespeicherte Vorliebe ersetzt keinen Sitzplatz.
        if(table.ChairColours.Garden(number) is not int id)return table.Door;  // ↳ Auch ältere, fest am Tisch stehende Stühle behalten ihren Zugang.
        var place=FurnitureLocation(table,number);  // ↳ Eine fehlende Verknüpfung darf den Weg nicht still an die Terrasse umleiten.
        if(place is not {Kind:"chair",Owner:0,Pivot:not null}||place.Id!=id||FurnitureOwner(id) is not {} owner||  // ↳ Prüft beide Richtungen der Zuordnung.
            !ReferenceEquals(owner.Table,table)||owner.Number!=number)return null;  // ↳ Auch der zweite Platz desselben Tisches ist ein eigenes Ziel.
        return place.Door;  // ↳ Dieser Zugang folgt der tatsächlichen Drehung auf der Wiese.
    }  // ↳ Ende der gemeinsamen Zielprüfung für Vorschau, Auftrag und Laden.
    public int OccupiedChair(Site seat){  // ↳ Der Auftrag reserviert einen konkreten Stuhl ab dem Hinweg bis zum Ende oder Abbruch.
        if(seat is not {Kind:"terrace",Owner:0}||Player.Jobs is not [{Tool:"sit"} job]||job.Id!=seat.Id||!ReferenceEquals(By(seat.Id),seat))return 0;  // ↳ Die Kennung allein reicht bei einem gewechselten Hof nicht aus.
        int number=PauseNumber(seat,job.Chair);  // ↳ Die Sperre gilt ab dem Hinweg an genau diesem Möbelstück.
        return number is 1 or 2?number:0;  // ↳ Weder der Schirm noch ein unbekannter Platz kann belegt sein.
    }  // ↳ Ende der Belegungsabfrage.
    public string? PauseHereBlock(Site seat,int number)=>PauseHereBlock(seat,number,out _);  // ↳ Die Anzeige verwendet dieselbe Zielprüfung wie die Bestätigung.
    string? PauseHereBlock(Site seat,int number,out Cell door){  // ↳ Übergibt nur den in diesem Aufruf geprüften Zugang.
        door=default;  // ↳ Bei Ablehnung entsteht kein Auftrag.
        if(seat is not {Kind:"terrace",Owner:0}||!ReferenceEquals(By(seat.Id),seat))return "Wähle deine Gartenterrasse.";  // ↳ Eine alte Objektkarte darf nicht den nächsten Tisch auswählen.
        if(number is not (1 or 2))return "Klicke auf einen Stuhl.";  // ↳ Nur ein Stuhl kann eine Pause aufnehmen.
        if(seat.ChairColours.InStore(number))return "Stelle den Stuhl über die Hofsuche wieder auf.";  // ↳ Der Schirm hat keinen Sitzplatz.
        if(Player.Jobs.Count!=0||Player.Dispatch!=null||Trip?.Actor==0)return "Erst die aktuelle Arbeit beenden.";  // ↳ Ein anderer Weg wird nicht stillschweigend abgebrochen.
        if(F.Weather is "rain" or "snow")return F.Weather=="rain"?"Bei Regen bleibt der Sitzplatz nass.":"Bei Schnee bleibt der Sitzplatz frei.";  // ↳ Nur trockenes Wetter erlaubt die Pause.
        if(S.Body.Fatigue<1)return "Du bist ausgeruht.";  // ↳ Die Erholung setzt Müdigkeit voraus.
        if(ChairDeck.Block(seat,seat.ChairColours) is {} obstruction)return obstruction;  // ↳ Beide Antritte am Tisch müssen frei bleiben.
        if(PauseDoor(seat,number) is not {} target)return "Wähle den Gartenstuhl erneut.";  // ↳ Ohne gültige Verbindung bleibt der Weg gesperrt.
        var from=Player.Next??Player.At;door=target;  // ↳ Bei einem Standortwechsel auch den gespeicherten Wegbefund neu prüfen.
        if(pauseAccess is not {} access||access.Map!=Map||access.From!=from||access.Door!=door){  // ↳ Der Wegeplan ist unveränderlich und wird nach einem Umbau ersetzt.
            access=(Map,from,door,Map.Find(from,door)!=null);pauseAccess=access;  // ↳ Speichert nur die Erreichbarkeit, niemals Wetter oder eine Handlungserlaubnis.
        }  // ↳ Ende der Wegprüfung.
        return access.Reachable?null:"Kein Zugang zum Sitzplatz.";  // ↳ Die Vorschau verändert weder Hof noch Arbeitsliste.
    }  // ↳ Ende der Sperrgründe.
    public Result Pause(int site)=>By(site) is {Kind:"terrace",Owner:0} seat?StartPause(seat,null):No("Wähle deine Gartenterrasse.");  // ↳ Der Tisch behält die bisherige Pausenwahl und das bisherige Speicherformat.
    public Result PauseHere(Site seat,int number)=>StartPause(seat,number);  // ↳ Die direkte Wahl ändert den gespeicherten Pausenplatz nicht.
    static TaskOrder PauseOrder(Site table,int? chosen,Cell door)=>new("sit",door,table.Id){  // ↳ Start und Ladeprüfung leiten den Auftrag aus demselben geprüften Zugang ab.
        Chair=chosen,GardenSeat=table.ChairColours.Garden(PauseNumber(table,chosen))  // ↳ Auch bei einem gemeinsamen Antritt muss der konkrete Gartenstuhl stimmen. Am Tisch bleibt das Feld leer.
    };  // ↳ Ende der Bindung an den Sitzplatz.
    Result StartPause(Site seat,int? number){  // ↳ Beide Wege legen erst nach vollständiger Prüfung genau einen kostenlosen Auftrag an.
        if(PauseHereBlock(seat,PauseNumber(seat,number),out var door) is {} reason)return No(reason);  // ↳ Der nächste Schritt führt zur bestätigten Sitzposition.
        Player.Jobs.Add(PauseOrder(seat,number,door));  // ↳ Die einmalige Auswahl und die gespeicherte Vorgabe verwenden beide die aktuelle Standortkennung.
        Revision++;  // ↳ Die Karten zeigen die Belegung bereits auf dem Hinweg.
        return Yes(Label("sit")+" vorgemerkt");  // ↳ Die Erholung folgt wie bisher erst nach der vollständigen Pause.
    }  // ↳ Ende der Pausenplanung.
    internal bool ValidPause(TaskOrder j)=>Player.Jobs.Count==1&&By(j.Id) is {Kind:"terrace",Owner:0} seat&&  // ↳ Nur ein einziger eigener Sitzauftrag ist erlaubt.
        (j.Chair is null or 1 or 2)&&ChairDeck.Block(seat,seat.ChairColours)==null&&  // ↳ Alte Aufträge ohne Sitz bleiben gültig.
        PauseDoor(seat,PauseNumber(seat,j.Chair)) is {} door&&j==PauseOrder(seat,j.Chair,door);  // ↳ Eine vertauschte Zuordnung bei gleicher Tür vor dem Laden und vor der Erholung ablehnen.
    Result FinishPause(TaskOrder j)  // ↳ Definiert FinishPause mit Rückgabetyp Result
    {  // ↳ Beginn von FinishPause
        if(!ValidPause(j))return No("Der Sitzplatz steht nicht mehr bereit.");  // ↳ Meldet die Ablehnung „Der Sitzplatz steht nicht mehr bereit.“, falls !ValidPause(j)
        var body=S.Body;  // ↳ Initialisiert body mit S.Body
        double relief=Math.Min(body.Fatigue,PauseRelief);  // ↳ Initialisiert relief mit den kleineren Wert aus (body.Fatigue,PauseRelief)
        S.Body=body with{Fatigue=body.Fatigue-relief};  // ↳ Setzt S.Body auf eine Kopie von body mit angepassten Werten
        return Yes($"Pause beendet   ·   Müdigkeit −{Percent(relief)} %");  // ↳ Ruft Yes auf
    }  // ↳ Ende von FinishPause
}  // ↳ Ende von Valley
