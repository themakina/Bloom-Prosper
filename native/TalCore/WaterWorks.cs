using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed record BlendPlan(WaterRecipe Recipe,int Day,int Revision,decimal Money,decimal Well,Blend Can,  // ↳ Definiert den Datensatz BlendPlan
    Blend Tank,Blend After,double Metres,double Minutes,string Error)  // ↳ Übernimmt Tank vom Typ Blend
{  // ↳ Beginn von BlendPlan
    public FilterPower? Supply {get;init;}  // ↳ Ohne Anschluss bleibt der mobile Dienst für die Energie zuständig.
    public decimal Price=>Supply?.Total??Recipe.Price;  // ↳ Genau diesen Betrag wird die Hofkasse später zahlen.
    public bool Ok=>Error=="";  // ↳ Ok liefert Error==""
}  // ↳ Ende von BlendPlan

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    internal static bool WaterWork(string key)=>key is "draw_well" or "draw_tank" or "purify" or "water_sample" or "empty_can";  // ↳ WaterWork liefert key is "draw_well" or "draw_tank" or…
    public static decimal ProbeFee(bool lab)=>lab?1.95m:.35m;  // ↳ ProbeFee liefert je nach lab entweder 1.95m oder .35m

    public Result StartWaterBook(){  // ↳ Definiert StartWaterBook mit Rückgabetyp Result
        var w=S.Water;  // ↳ Initialisiert w mit S.Water
        if(w.Quality!=null)return No("Die Bilanz läuft bereits.");  // ↳ Meldet die Ablehnung „Die Bilanz läuft bereits.“, falls w.Quality!=null
        if(Busy)return No("Erst die laufende Arbeit abschließen.");  // ↳ Meldet die Ablehnung „Erst die laufende Arbeit abschließen.“, falls Busy
        w.Quality=new(){Since=F.Day,InitialTotal=w.Total,InitialLegacy=w.Can+w.Reserve,Seed=S.Seed,  // ↳ Setzt w.Quality auf eine neue Instanz mit ()
            Can=new(Legacy:w.Can),Tank=new(Legacy:w.Reserve)};  // ↳ Setzt Can auf eine neue Instanz mit (Legacy:w.Can)
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes("Herkunft neuer Entnahmen wird erfasst. Alte Bestände bleiben unbekannt.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von StartWaterBook

    public Result SaveRecipe(WaterRecipe recipe){  // ↳ Definiert SaveRecipe mit Rückgabetyp Result
        if(S.Water.Quality is not {} quality||recipe is not {Valid:true})return No("Mischung mit 0,1 bis 12 l wählen.");  // ↳ Meldet die Ablehnung „Mischung mit 0,1 bis 12 l wählen.“, falls S.Water.Quality is not {}…
        quality.Favourite=recipe;Revision++;  // ↳ Setzt quality.Favourite auf recipe
        return Yes("Mischung gespeichert. Mengen werden beim nächsten Auftrag erneut geprüft.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von SaveRecipe

    public BlendPlan PlanBlend(WaterRecipe recipe)=>PlanBlend(recipe,0,0);  // ↳ Ältere Mischungen enthalten keine Freigabe für einen Hofakku.
    public BlendPlan PlanBlend(WaterRecipe recipe,int site,int keepWh){  // ↳ Die Abzweigung gilt nur für den aktuell bestätigten Dienst.
        FilterPower? supply=null;  // ↳ Jeder neue Entwurf beginnt ohne Buchung.
        var w=S.Water;  // ↳ Initialisiert w mit S.Water
        var q=w.Quality;  // ↳ Initialisiert q mit w.Quality
        double metres=0,minutes=0;  // ↳ Legt metres, minutes vom Typ double an
        var can=q?.Can??default;  // ↳ Initialisiert can mit q?.Can oder ersatzweise default
        var tank=q?.Tank??default;  // ↳ Initialisiert tank mit q?.Tank oder ersatzweise default
        BlendPlan Quote(string error,Blend after=default)=>new(recipe,F.Day,Revision,F.Money,w.Well,can,tank,after,metres,minutes,error){Supply=supply};  // ↳ Die Preisbasis auch gegen eine Änderung zwischen Ansicht und Klick schützen.
        if(q==null)return Quote("Beginne zuerst mit der Wasserbilanz.");  // ↳ Liefert Quote("Beginne zuerst mit der Wasserbilanz…, falls q==null
        if(recipe is not {Valid:true})return Quote("Zusammen 0,1 bis 12 l. Aufbereitung benötigt Brunnenwasser.");  // ↳ Liefert Quote("Zusammen 0,1 bis 12 l. Aufbereitung…, falls recipe is not {Valid:true}
        if(site!=0||keepWh!=0){  // ↳ Ein ausdrücklicher Anschluss braucht den eigenen, ausgebauten Schuppen.
            if(!recipe.Filter||site<=0||Depot(site)==null||Cold(site) is not {Solar:true,Battery:{} battery})return Quote("Wähle einen eigenen Speicher für die Aufbereitung.");  // ↳ Kein Ersatzakku bei fehlendem Anschluss.
            supply=new(site,keepWh,recipe.Well,battery.Charge,battery.Hold);  // ↳ Nur bereits geladene Energie verwenden.
            if(!supply.Valid)return Quote("Wähle die Reserve in Schritten von 10 Wh innerhalb der Speicherkapazität.");  // ↳ Keine stillschweigende Rundung des Spielerwunsches.
        }  // ↳ Ohne Anschluss gilt weiterhin der bisherige Preis.
        if(!WaterIdle)return Quote("Schließe deine laufende Arbeit oder den letzten Schritt ab.");  // ↳ Liefert Quote("Schließe deine laufende Arbeit oder…, falls !WaterIdle
        if(StaffCanBlock is {} reason)return Quote(reason);  // ↳ Keine Mischung mit einer bereits vergebenen Kanne einplanen.
        if(w.Can+recipe.Well+recipe.Barrel>w.LitresPerCan)return Quote("Die Kanne fasst 12 l. Weniger beimischen oder zuerst gießen.");  // ↳ Liefert Quote("Die Kanne fasst 12 l. Weniger…, falls w.Can+recipe.Well+recipe.Barrel>w…
        if(w.Well<recipe.Input)return Quote("Zu wenig Brunnenwasser. Die Quelle füllt sich über Nacht.");  // ↳ Liefert Quote("Zu wenig Brunnenwasser. Die Quelle…, falls w.Well<recipe.Input
        if(recipe.Barrel>0&&Pump==null)return Quote("Für aufgefangenes Wasser brauchst du eine Regenstation.");  // ↳ Liefert Quote("Für aufgefangenes Wasser brauchst…, falls recipe.Barrel>0&&Pump==null
        if(w.Reserve<recipe.Barrel)return Quote("Tonne zu leer. Warte auf Regen oder wähle weniger.");  // ↳ Liefert Quote("Tonne zu leer. Warte auf Regen oder…, falls w.Reserve<recipe.Barrel
        if(!WaterBudget(supply?.Total??recipe.Price))return Quote("Die Aufbereitung übersteigt dein verfügbares Budget.");  // ↳ Nur den vollständigen Endbetrag verlangen.
        var point=Player.At;  // ↳ Initialisiert point mit Player.At
        foreach(var job in BlendJobs(recipe)){  // ↳ Verarbeitet jedes job aus BlendJobs(recipe)
            var path=Map.Find(point,job.Goal);  // ↳ Initialisiert path mit Map.Find(point,job.Goal)
            if(path==null)return Quote("Kein erreichbarer Weg zur Entnahmestelle.");  // ↳ Liefert Quote("Kein erreichbarer Weg zur…, falls path==null
            foreach(var next in path){  // ↳ Verarbeitet jedes next aus path
                metres+=Map.Distance(point,next);minutes+=ClockRate*Map.Cost(point,next);point=next;  // ↳ Ergänzt metres um Map.Distance(point,next)
            }  // ↳ Ende von Schleife über path
            minutes+=ClockRate*Length(job);  // ↳ Ergänzt minutes um ClockRate*Length(job)
        }  // ↳ Ende von Schleife über BlendJobs(recipe)
        var fresh=recipe.Filter?new Blend(Pure:recipe.Well):new Blend(recipe.Well);  // ↳ Initialisiert fresh mit je nach recipe.Filter entweder new Blend… oder new Blend(recipe…
        return Quote("",can+fresh+tank.Portion(recipe.Barrel));  // ↳ Liefert Quote("",can+fresh+tank.Portion(recipe…
    }  // ↳ Ende von PlanBlend

    IEnumerable<TaskOrder> BlendJobs(WaterRecipe r,FilterPower? supply=null){  // ↳ Die Stromzusage gehört nur zum Filtern, nie zur zweiten Entnahme.
        if(r.Well>0)yield return new TaskOrder(r.Filter?"purify":"draw_well",Well.Door,Well.Id,Units:(int)(r.Well*10)){Supply=supply};  // ↳ Die bestätigte Aufteilung bis zum Brunnen mitführen.
        if(r.Barrel>0&&Pump is {} pump)yield return new("draw_tank",pump.Door,pump.Id,Units:(int)(r.Barrel*10));  // ↳ Gibt new("draw_tank",pump.Door,pump.Id,Units:… als nächsten Wert aus, falls r.Barrel>0&&Pump is {} pump
    }  // ↳ Ende von BlendJobs
    bool WaterIdle=>!Busy&&Player.Next==null&&S.Payload==null&&Trip==null;  // ↳ WaterIdle liefert !Busy&&Player.Next==null&&S.Payload=…
    bool WaterBudget(decimal price)=>F.Money>=price&&Euro.Valid(F.Log.Cost+price);  // ↳ WaterBudget liefert F.Money>=price&&Euro.Valid(F.Log.Cost…
    public Result CommissionBlend(BlendPlan proposal){  // ↳ Definiert CommissionBlend mit Rückgabetyp Result
        if(proposal is not {Ok:true}||PlanBlend(proposal.Recipe,proposal.Supply?.Site??0,proposal.Supply?.KeepWh??0)!=proposal)  // ↳ Geänderte Ladung, Reserve und Kosten erneut bestätigen lassen.
            return No("Der Entwurf ist nicht mehr aktuell. Mengen, Kosten und Weg neu prüfen.");  // ↳ Ruft No auf
        Player.Jobs.AddRange(BlendJobs(proposal.Recipe,proposal.Supply));Revision++;  // ↳ Beim Antritt noch keinen Strom entnehmen.
        return Yes("Mischung beauftragt. Jede Entnahme wird erst vor Ort gebucht.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von CommissionBlend

    internal static Blend SampleSource(WaterOrigin origin,WaterLedger q)=>origin switch{  // ↳ SampleSource liefert den passenden Fall für origin
        WaterOrigin.Well=>new(.1m),WaterOrigin.Tank=>q.Tank,WaterOrigin.Can=>q.Can,_=>default  // ↳ Für WaterOrigin.Well gilt eine neue Instanz mit (.1m)
    };  // ↳ Ende von SampleSource
    public string ProbeBlock(WaterOrigin origin,bool lab){  // ↳ Definiert ProbeBlock mit Rückgabetyp string
        if(!Enum.IsDefined(origin)||S.Water.Quality is not {} q)return "Wasserbilanz fehlt.";  // ↳ Liefert "Wasserbilanz fehlt.", falls !Enum.IsDefined(origin)||S.Water.Quality…
        if(!WaterIdle)return "Schließe zuerst den laufenden Auftrag ab.";  // ↳ Liefert "Schließe zuerst den laufenden Auftrag ab…, falls !WaterIdle
        if(StaffCanBlock is {} reason)return reason;  // ↳ Das Wasserbuch belegt die Kanne während des ganzen Auftrags.
        if(!WaterBudget(ProbeFee(lab)))return "Für die Probe fehlt Geld.";  // ↳ Liefert "Für die Probe fehlt Geld.", falls !WaterBudget(ProbeFee(lab))
        if(origin==WaterOrigin.Tank&&Pump==null)return "Regenstation fehlt.";  // ↳ Liefert "Regenstation fehlt.", falls origin==WaterOrigin.Tank&&Pump==null
        var source=SampleSource(origin,q);  // ↳ Initialisiert source mit SampleSource(origin,q)
        if(source.Legacy>0)return "Die Herkunft der alten Füllung ist unbekannt. Zuerst verbrauchen.";  // ↳ Liefert "Die Herkunft der alten Füllung ist…, falls source.Legacy>0
        return source.Litres<.1m||origin==WaterOrigin.Well&&S.Water.Well<.1m?"Für die Probe fehlen 0,1 l.":"";  // ↳ Liefert je nach source.Litres<.1m||origin… entweder "Für die Probe… oder ""
    }  // ↳ Ende von ProbeBlock

    public Result ProbeWater(WaterOrigin origin,bool lab){  // ↳ Definiert ProbeWater mit Rückgabetyp Result
        string error=ProbeBlock(origin,lab);  // ↳ Initialisiert error mit ProbeBlock(origin,lab)
        if(error!="")return No(error);  // ↳ Ruft No mit error auf, falls error!=""
        var place=origin==WaterOrigin.Tank?Pump!:Well;  // ↳ Initialisiert place mit je nach origin==WaterOrigin.Tank entweder Pump! oder Well
        return VisitWater(new("water_sample",place.Door,place.Id,origin.ToString(),lab?1:0));  // ↳ Liefert VisitWater(new("water_sample",place.Door…
    }  // ↳ Ende von ProbeWater
    public Result EmptyCan(){  // ↳ Definiert EmptyCan mit Rückgabetyp Result
        if(!WaterIdle||S.Water.Quality==null||S.Water.Can<=0)return No("Keine freie, gefüllte Gießkanne.");  // ↳ Meldet die Ablehnung „Keine freie, gefüllte Gießkanne.“, falls !WaterIdle||S.Water.Quality==null||S…
        if(StaffCanBlock is {} reason)return No(reason);  // ↳ Die bereits für das Personal gefüllte Kanne behalten.
        return VisitWater(new("empty_can",Well.Door,Well.Id));  // ↳ Liefert VisitWater(new("empty_can",Well.Door,Well…
    }  // ↳ Ende von EmptyCan
    Result VisitWater(TaskOrder task){  // ↳ Definiert VisitWater mit Rückgabetyp Result
        if(Map.Find(Player.At,task.Goal)==null)return No("Kein freier Zugang zur Wasserstelle.");  // ↳ Meldet die Ablehnung „Kein freier Zugang zur Wasserstelle.“, falls Map.Find(Player.At,task.Goal)==null
        Player.Jobs.Add(task);Revision++;  // ↳ Ergänzt task in Player.Jobs
        return Yes("Weg eingeplant. Die Entnahme zählt erst vor Ort.");  // ↳ Meldet den Erfolg „Weg eingeplant. Die Entnahme zählt erst vor Ort.“
    }  // ↳ Ende von VisitWater
    internal bool ValidWaterJobs(List<TaskOrder> jobs){  // ↳ Definiert ValidWaterJobs mit Rückgabetyp bool
        if(jobs.Count is <1 or >2||S.Water.Quality==null)return false;  // ↳ Liefert false, falls jobs.Count is <1 or >2||S.Water.Quality=…
        var first=jobs[0];  // ↳ Initialisiert first mit jobs[0]
        if(first.Tool=="empty_can")return jobs.Count==1&&first==new TaskOrder("empty_can",Well.Door,Well.Id);  // ↳ Liefert jobs.Count==1&&first==new TaskOrder…, falls first.Tool=="empty_can"
        if(first.Tool=="water_sample"){  // ↳ Führt den Zweig aus, wenn first.Tool=="water_sample"
            if(jobs.Count!=1||!Enum.TryParse<WaterOrigin>(first.K,out var source)||!Enum.IsDefined(source)||first.Q is <0 or >1)return false;  // ↳ Liefert false, falls jobs.Count!=1||!Enum…
            var target=source==WaterOrigin.Tank?Pump:Well;  // ↳ Initialisiert target mit je nach source==WaterOrigin.Tank entweder Pump oder Well
            return target!=null&&first==new TaskOrder("water_sample",target.Door,target.Id,source.ToString(),first.Q);  // ↳ Liefert target!=null&&first==new TaskOrder…
        }  // ↳ Ende von Bedingung first.Tool=="water_sample"
        var recipe=new WaterRecipe(first.Tool=="draw_tank"?0:first.Units/10m,  // ↳ Initialisiert recipe mit ein neues Objekt vom Typ WaterRecipe
            jobs[^1].Tool=="draw_tank"?jobs[^1].Units/10m:0,first.Tool=="purify");  // ↳ Übergibt jobs[^1].Tool=="draw_tank"?jobs[^1]…
        if(first.Supply is {} supply&&(!recipe.Filter||!supply.Valid||supply.Well!=recipe.Well||Depot(supply.Site)==null||  // ↳ Keine fremde Menge und kein losgelöster Schuppen.
            Cold(supply.Site) is not {Solar:true,Battery:not null}))return false;  // ↳ Eine über Nacht geänderte Ladung ist zulässig und wird am Ziel erneut geprüft.
        return recipe.Valid&&recipe.Well+recipe.Barrel+S.Water.Can<=12&&jobs.SequenceEqual(BlendJobs(recipe,first.Supply));  // ↳ Insbesondere die zweite Entnahme aus der Tonne bleibt stromfrei.
    }  // ↳ Ende von ValidWaterJobs

    Result CompleteWater(TaskOrder job){  // ↳ Definiert CompleteWater mit Rückgabetyp Result
        var w=S.Water;  // ↳ Initialisiert w mit S.Water
        if(w.Quality is not {} q||!ValidWaterJobs(Player.Jobs))return No("Wasserauftrag ungültig. Rest verworfen.");  // ↳ Meldet die Ablehnung „Wasserauftrag ungültig. Rest verworfen.“, falls w.Quality is not {} q||!ValidWaterJobs…
        if(job.Tool=="empty_can"){  // ↳ Führt den Zweig aus, wenn job.Tool=="empty_can"
            decimal amount=w.Can;  // ↳ Initialisiert amount mit w.Can
            w.Consume(amount);  // ↳ Ruft w.Consume mit amount auf
            return Yes($"{Measures.Show(amount,Unit.Litre)} abgegeben und als Verbrauch erfasst.");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung job.Tool=="empty_can"
        if(job.Tool=="water_sample"){  // ↳ Führt den Zweig aus, wenn job.Tool=="water_sample"
            var site=Enum.Parse<WaterOrigin>(job.K);  // ↳ Initialisiert site mit Enum.Parse<WaterOrigin>(job.K)
            var source=SampleSource(site,q);  // ↳ Initialisiert source mit SampleSource(site,q)
            decimal price=ProbeFee(job.Q==1);  // ↳ Initialisiert price mit ProbeFee(job.Q==1)
            if(!WaterBudget(price)||source.Litres<.1m||source.Legacy>0||site==WaterOrigin.Well&&w.Well<.1m)  // ↳ Meldet die Ablehnung „Wasser oder Budget für die Probe fehlt. Keine Entnahme.“, falls !WaterBudget(price)||source.Litres<…
                return No("Wasser oder Budget für die Probe fehlt. Keine Entnahme.");  // ↳ Meldet die Ablehnung „Wasser oder Budget für die Probe fehlt. Keine Entnahme.“
            Blend sample=w.Consume(.1m,site);  // ↳ Initialisiert sample mit w.Consume(.1m,site)
            Pay("Wasserprobe",price);  // ↳ Ruft Pay auf
            q.Samples.Insert(0,new(F.Day,site,sample,job.Q==1));  // ↳ Ruft q.Samples.Insert auf
            if(q.Samples.Count>24)q.Samples.RemoveAt(24);  // ↳ Ruft q.Samples.RemoveAt mit 24 auf, falls q.Samples.Count>24
            return Yes($"Wasserprobe · 0,1 l · −{Euro.Show(price)} · Messwert im Wasserbuch.");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung job.Tool=="water_sample"
        decimal litres=job.Units/10m;  // ↳ Initialisiert litres mit job.Units/10m
        if(job.Tool=="draw_tank"){  // ↳ Führt den Zweig aus, wenn job.Tool=="draw_tank"
            if(w.Reserve<litres)return No("Nicht mehr genug Wasser in der Tonne. Bisherige Füllung bleibt erhalten.");  // ↳ Ruft No auf, falls w.Reserve<litres
            q.Move(litres,false);w.Reserve-=litres;w.Can+=litres;  // ↳ Ruft q.Move auf
        }else{  // ↳ Ende von Bedingung job.Tool=="draw_tank"
            var draw=new WaterRecipe(litres,0,job.Tool=="purify");  // ↳ Initialisiert draw mit ein neues Objekt vom Typ WaterRecipe
            var supply=job.Supply;decimal price=supply?.Total??draw.Price;  // ↳ Nur den vorab bestätigten Dienst samt tatsächlichem Netzrest belasten.
            if(w.Well<draw.Input||!WaterBudget(price))return No("Wasser oder Budget fehlt. Folgeweg entfällt.");  // ↳ Vor jeder Veränderung erneut prüfen.
            if(supply is {Battery:>0}){  // ↳ Ohne Entnahme darf die Versorgung aus dem Netz bestehen bleiben.
                var battery=Cold(supply.Site)!.Battery!;  // ↳ Die Bindung an einen aktiven Speicher hat der Auftrag bereits nachgewiesen.
                if(battery.Hold||battery.Charge<supply.KeepWh/1000m+supply.Battery)return No("Speicher gesperrt oder Nachtreserve zu knapp. Mischung erneut prüfen.");  // ↳ Keinen unbestätigten Mehrbezug aus dem Netz auslösen.
                battery.Charge-=supply.Battery;  // ↳ Nur am Ziel einmal entladen, noch vor dem nächsten Kühlbedarf.
            }  // ↳ Alle nötigen Mittel sind vorhanden.
            q.Fill(litres,draw.Filter,supply);w.Well-=draw.Input;w.Can+=litres;  // ↳ Wasser und Strom durch dieselbe Entnahme erfassen.
            w.Total+=draw.Brine;w.Daily+=draw.Brine;  // ↳ Ergänzt w.Total um draw.Brine
            Pay("Wasseraufbereitung",price);  // ↳ Die Stromkosten sind bereits enthalten und werden nachts nicht erneut bezahlt.
        }  // ↳ Ende von Alternativzweig
        return Yes($"{Measures.Show(litres,Unit.Litre)} entnommen · jetzt {Measures.Show(w.Can,Unit.Litre)} in der Kanne.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von CompleteWater
}  // ↳ Ende von Valley
