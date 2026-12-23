namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // At midnight the same unit can be in a basket, in the store or travelling to market.
    // Release expired reservations before the single stock write-off in CloseDate.
    void PrepareMidnight(decimal? eveningPrice){  // ↳ Der beim Tageswechsel einzige offene Verkauf behält seinen Preis vor der Hausabholung.
        var expired=S.Lots.Where(l=>l.Until<=F.Day).Select(l=>l.Id).ToHashSet();  // ↳ Initialisiert expired mit S.Lots.Where(l=>l.Until<=F.Day).Select(l…
        foreach(var carrier in S.People.Take(2)){  // ↳ Beide Rückwege vor der Prüfung einer parallelen Zusage bereinigen.
            if(Cargo(carrier) is not {} saved||SameCargo(carrier))continue;  // ↳ Unveränderte Ladungen bleiben unangetastet.
            if(carrier.Jobs.FirstOrDefault()?.Tool=="return")carrier.Dispatch=[..saved];  // ↳ Für den Verderb zählen die ursprünglich abgeholten Stücke.
            else Halt(carrier==Helper,false);  // ↳ Ein manipulierter Verkauf wird ohne Zahlung gestoppt.
        }  // ↳ Ende des Abgleichs vor dem Tageswechsel.
        foreach(var seller in S.People.Take(2)){  // ↳ Fristen je Ladung in der bisherigen Reihenfolge behandeln.
            if(seller.Dispatch is not {} reserved)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls seller.Dispatch is not {} reserved
            var sale=seller.Jobs.Find(j=>j.Tool=="sell");  // ↳ Initialisiert sale mit seller.Jobs.Find(j=>j.Tool=="sell")
            if(sale!=null){  // ↳ Führt den Zweig aus, wenn sale!=null
                if(!SaleIntact||reserved.Any(expired.Contains)||sale.Request!=0&&F.World.Open?.Until<=F.Day){  // ↳ Bricht geänderte Zusagen, verdorbene Lieferungen und abgelaufene Anfragen vor dem Tageswechsel ab.
                    Halt(seller==Helper,false);  // ↳ Ruft Halt auf
                }else if(sale.Request==0&&sale.Agreed==0&&eveningPrice is decimal value){  // ↳ Nur die unveränderte Zusage erhält auf beiden Seiten den gesicherten Grundbetrag.
                    seller.Jobs[seller.Jobs.IndexOf(sale)]=sale with{Agreed=value};  // ↳ Setzt seller.Jobs[seller.Jobs… auf eine Kopie von sale mit angepassten Werten
                    var buyer=S.People[sale.Buyer];  // ↳ Initialisiert buyer mit S.People[sale.Buyer]
                    buyer.Jobs[0]=buyer.Jobs[0] with{Agreed=value};  // ↳ Setzt buyer.Jobs[0] auf eine Kopie von buyer.Jobs[0] mit angepassten Werten
                    confirmedSale=CurrentSale();  // ↳ Nur die unveränderte Zusage darf zum Festpreis des Vortags werden.
                }  // ↳ Ende von Bedingung sale.Request==0&&sale.Agreed==0
            }  // ↳ Ende von Bedingung sale!=null
            if(seller.Jobs.FirstOrDefault() is not {Tool:"return"} back)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls seller.Jobs.FirstOrDefault() is not…
            if(reserved.RemoveAll(expired.Contains)==0)continue;  // ↳ Ohne Verderb weder die Bindung noch den Rückauftrag austauschen.
            BindCargo(seller);  // ↳ Nur den verbleibenden Inhalt binden, bei vollständigem Verlust die Bindung aufheben.
            if(reserved.Count>0)seller.Jobs[0]=back with{Units=reserved.Count};  // ↳ Setzt seller.Jobs[0] auf eine Kopie von back mit angepassten Werten, falls reserved.Count>0
            else {  // ↳ Führt den Alternativzweig aus
                seller.Jobs.Clear();seller.Road.Clear();seller.Dispatch=null;seller.Work=0;  // ↳ Leert seller.Jobs
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Schleife über S.People.Take(2)
        PruneTownRun(expired);  // ↳ Verdorbene Stücke fallen aus dem Korb des Handelsgangs, ein Rest ohne Auftrag entfällt (BP-012.03).
        if(S.Payload is {} carried&&carried.RemoveAll(expired.Contains)>0){  // ↳ Führt den Zweig aus, wenn S.Payload is {} carried&&carried…
            if(carried.Count==0)S.Payload=null;  // ↳ Setzt S.Payload auf null, falls carried.Count==0
            if(Player.Jobs.FirstOrDefault()?.Tool=="deliver"){  // ↳ Führt den Zweig aus, wenn Player.Jobs.FirstOrDefault()?.Tool=…
                if(S.Payload!=null)Player.Jobs[0]=ReturnToStore();  // ↳ Setzt Player.Jobs[0] auf ReturnToStore(), falls S.Payload!=null
                else {Player.Jobs.RemoveAt(0);Player.Road.Clear();Player.Work=0;}  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Bedingung Player.Jobs.FirstOrDefault()?…
        }  // ↳ Ende von Bedingung S.Payload is {} carried&&carried…
    }  // ↳ Ende von PrepareMidnight

    // Work whose preconditions still hold keeps its route, partial step and work progress.
    int RecheckJobs(){  // ↳ Definiert RecheckJobs mit Rückgabetyp int
        var jobs=Player.Jobs;  // ↳ Initialisiert jobs mit Player.Jobs
        var first=jobs.FirstOrDefault();  // ↳ Initialisiert first mit den ersten Treffer oder den Standardwert aus jobs
        if(first!=null&&WaterWork(first.Tool)&&!ValidWaterJobs(jobs)){  // ↳ Führt den Zweig aus, wenn first!=null&&WaterWork(first.Tool…
            int removed=jobs.Count;Halt(false,false);return removed;  // ↳ Initialisiert removed mit jobs.Count
        }  // ↳ Ende von Bedingung first!=null&&WaterWork(first…
        bool Obsolete(TaskOrder j)=>j.Tool switch{  // ↳ Definiert die lokale Funktion Obsolete
            "water"=>F.Find(j.Id) is not {} b||Game.Wet(b)||S.Water.Need(b)==0,  // ↳ Für "water" gilt F.Find(j.Id) is not {} b||Game.Wet(b)||S…
            "feed"=>F.Find(j.Id) is not {Ready:false,Feed:false},  // ↳ Für "feed" gilt F.Find(j.Id) is not {Ready:false…
            "weed"=>F.Find(j.Id) is not {Weed:true},  // ↳ Für "weed" gilt F.Find(j.Id) is not {Weed:true}
            "harvest"=>F.Find(j.Id) is not {Ready:true},  // ↳ Für "harvest" gilt F.Find(j.Id) is not {Ready:true}
            "cross"=>F.Find(j.Id) is not {} flower||!CanCross(flower,j.Mate).Ok,  // ↳ Für "cross" gilt F.Find(j.Id) is not {} flower||!CanCross…
            "roots"=>Fruit(j.Id) is not {Moisture:<4},  // ↳ Für "roots" gilt Fruit(j.Id) is not {Moisture:<4}
            "pick"=>Fruit(j.Id) is not {Fruit:>0},  // ↳ Für "pick" gilt Fruit(j.Id) is not {Fruit:>0}
            "cook" or "jar"=>!ValidKitchen(j),  // ↳ Für "cook" or "jar" gilt !ValidKitchen(j)
            string t when Pasture.Job(t)=>true,  // ↳ Arbeiten bei den Weidetieren gelten nur am geplanten Tag.
            Smokery.Tool=>true,  // ↳ Ein Räuchergang gilt nur am geplanten Tag, über Nacht verdirbt der frische Fisch (BP-047.13).
            FestTasks.Tool=>true,  // ↳ Das Mitmachen gilt nur am Festtag (BP-088.06).
            "dandelion" or "wildleaves" or "wildmeal" or "wildflowers"=>!ValidGardenWork(j),  // ↳ Schnee oder veränderter Bewuchs können die Ernte vor der Ankunft verhindern.
            "soil_probe"=>!ValidGardenWork(j),  // ↳ Ein inzwischen bepflanztes Beet braucht keine Messung mehr.
            "rain_gauge"=>!ValidGardenWork(j),  // ↳ Ein umgestellter Regenmesser wird am alten Platz nicht mehr abgelesen.
            GatherWork=>Fruit(j.Id) is not {Ground:>0},SortWork=>S.Windfall is not {Count:>0},  // ↳ Ganz zerfallenes Fallobst oder eine leere Kiste.
            "snack"=>!ValidBreak(j),  // ↳ Für "snack" gilt !ValidBreak(j)
            _=>j.Tool.StartsWith("fish_",StringComparison.Ordinal)||Apiary.Job(j.Tool)||j.Tool.StartsWith("hen_",StringComparison.Ordinal)&&!ValidPoultry(j)  // ↳ Teich- und Imkereiarbeiten gelten nur am geplanten Tag, Stallarbeiten solange sie gültig sind.
        };  // ↳ Ende von Obsolete
        bool preliminary=jobs.Count>=2&&jobs[0].Tool=="fill"&&Obsolete(jobs[1]);  // ↳ Initialisiert preliminary mit jobs.Count>=2&&jobs[0].Tool=…
        var remove=jobs.Where(Obsolete).ToHashSet();  // ↳ Initialisiert remove mit jobs.Where(Obsolete).ToHashSet()
        if(preliminary)remove.Add(jobs[0]);  // ↳ Ergänzt jobs[0] in remove, falls preliminary
        int count=jobs.RemoveAll(remove.Contains);  // ↳ Initialisiert count mit jobs.RemoveAll(remove.Contains)
        if(first!=jobs.FirstOrDefault()){  // ↳ Führt den Zweig aus, wenn first!=jobs.FirstOrDefault()
            Player.Road.Clear();  // ↳ Leert Player.Road
            Player.Work=0;  // ↳ Setzt Player.Work auf 0
        }  // ↳ Ende von Bedingung first!=jobs.FirstOrDefault()
        for(int i=0;i<jobs.Count;i++){  // ↳ Auch hinter einem Füllweg kann eine begonnene Wassergabe stehen.
            if(jobs[i] is not {Tool:"water",PourLeft:>0} pour||F.Find(pour.Id) is not {} bed)continue;  // ↳ Nur bereits abgemessene Restmengen sind an das alte Feuchteziel gebunden.
            decimal reachable=Irrigation.After(bed,pour.PourLeft);  // ↳ Nach dem nächtlichen Verbrauch zählt der tatsächliche Bodenstand.
            if(reachable<pour.PourGoal)jobs[i]=pour with{PourGoal=reachable};  // ↳ Keine verdunstete Feuchte nachschenken und den laufenden Weg behalten.
        }  // ↳ Unbegonnene Aufträge berechnen ihren Bedarf wie bisher erst am Beet.
        SecureLoad();  // ↳ Ruft SecureLoad auf
        return count;  // ↳ Liefert count
    }  // ↳ Ende von RecheckJobs
}  // ↳ Ende von Valley
