using Bloom;
using static Bloom.Result;
namespace Tal;

public sealed record VaseSpot([property:System.Text.Json.Serialization.JsonRequired]int Xmm,[property:System.Text.Json.Serialization.JsonRequired]int Zmm,[property:System.Text.Json.Serialization.JsonRequired]int Degrees){  // ↳ Tischlage und Drehung vollständig in lokalen Millimetern und Grad speichern.
    public static readonly VaseSpot Original=new(0,-258,0);  // ↳ Der bisherige Platz auf der dritten Leiste bleibt ohne Zusatzdaten gültig.
    internal string? Obstacle(ChairFinish layout){  // ↳ Die aktuelle Aufstellung des Geschirrs gilt auch nach dem Versetzen eines Tisches.
        if(Degrees is <0 or >=360)return "Wähle einen Winkel von 0 bis 359 Grad.";  // ↳ Keine mehrdeutige Drehung zulassen.
        if(Xmm is <-410 or >410||Zmm is <-410 or >410||Xmm*Xmm+Zmm*Zmm>410*410)return "Rücke die Vase vom Tischrand weg.";  // ↳ Der 45 mm breite Fußradius muss auch an den kürzeren Außenleisten getragen sein.
        if(Xmm*Xmm+Zmm*Zmm<200*200)return "Halte die Tischmitte für Mast und Blüten frei.";  // ↳ Auch nach Rückkehr des Masts müssen die Blumen Platz haben.
        if(layout.Cup(false).Near(Xmm,Zmm,147)||layout.Cup(true).Near(Xmm,Zmm,147))return "Rücke die Vase von der Tasse weg.";  // ↳ Keramik mit 64 mm und bewegte Untertassen mit 83 mm Radius trennen.
        return null;  // ↳ Ein freier Platz verlangt keine zusätzliche Reservierung.
    }  // ↳ Ende der Prüfung auf der Tischplatte.
}  // ↳ Ende der lokalen Vasenposition.
public enum BouquetPhase { Binding, Bound, Transit, Fetching, Outbound, Vase, Collecting, Returning }

// Ein Eintrag je Stiel. Bei einer Teilmenge können mehrere Stiele aus derselben Charge stammen.
public sealed record Bouquet(string K,int Q,int Day,int A,int B,int C,BouquetPhase Phase=BouquetPhase.Binding,int Sent=0,int Terrace=0)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public VaseSpot? Spot{get;init;}  // ↳ Nur eine ausdrücklich geänderte Position bis zur Abholung speichern.
    public const int Size=3;
    public int Count(int id)=>id<=0?0:(A==id?1:0)+(B==id?1:0)+(C==id?1:0);
    [System.Text.Json.Serialization.JsonIgnore] public int Length=>C>0?3:B>0?2:1;
    public int[] Stems()=>C>0?[A,B,C]:B>0?[A,B]:[A];
}

public sealed partial class Valley
{
    // Schnittblumen mit eigener Blütenform in Beet, Vase, Korb und Hofstand. Eine neue Art braucht diese Formen,
    // bevor sie hier steht (BP-035.04). Die Probe --schnittblumen gleicht die Liste mit den Blütenkulturen im Atlas ab.
    public static readonly string[] CutFlowers=["lavender","sunflower","rose","lily","zinnia","cosmos",Wildflower];  // ↳ Sechs Beetkulturen und die Wiesenblumen der eigenen Wiese.
    public static bool CutFlower(string key)=>Array.IndexOf(CutFlowers,key)>=0;  // ↳ Nur diese Blumen lassen sich zu einem Strauß binden, die Wiesenblumen kommen aus Wildflowers.cs.
    const string FlowerHold="Für den Strauß gebunden. Unter Handel → Floristik prüfen.";
    int BoundStems(int id)=>S.Bouquet is {Phase:not BouquetPhase.Transit} b?b.Count(id):0;
    TaskOrder Binding(Bouquet b)=>new("tie",Home.Door,Home.Id,b.K,b.Q,Bouquet.Size);

    public Bouquet? PlanBouquet(string key,int grade,out string reason){
        reason=S.Bouquet!=null?"Prüfe den vorhandenen Strauß in der Floristik.":
            !CutFlower(key)||grade is <0 or >2?"Wähle Rosen, Lilien, Zinnien, Schmuckkörbchen, Lavendel, Sonnenblumen oder Wiesenblumen aus dem Hauslager.":
            FarmClosed||Player.Jobs.Count>0||Player.Next!=null||S.Earth!=null||S.Payload!=null?"Beende zuerst die laufende Arbeit.":
            FreeForSale(key,grade)<Bouquet.Size?"Drei freie Stiele derselben Güte im Haus werden gebraucht.":
            Map.Find(Player.At,Home.Door)==null?"Der Weg zum Haus ist gesperrt. Mache den Eingang frei.":"";
        if(reason!="")return null;
        var ids=Allocate(key,grade,Bouquet.Size);
        return new(key,grade,F.Day,ids[0],ids[1],ids[2]);
    }

    public Result TieBouquet(Bouquet plan){
        var current=PlanBouquet(plan.K,plan.Q,out var reason);
        if(current!=plan)return No(reason!=""?reason:"Die freien Stiele haben sich geändert. Prüfe den Entwurf erneut.");
        S.Bouquet=plan;
        Player.Jobs.Add(Binding(plan));
        Revision++;
        return Yes("Drei Stiele für deinen Strauß reserviert.");
    }

    Result FinishBouquet(){
        if(S.Bouquet is not {Phase:BouquetPhase.Binding} b||!ValidBouquet()){
            S.Bouquet=null;
            return No("Der Strauß konnte nicht gebunden werden. Die übrigen Stiele sind frei.");
        }
        S.Bouquet=b with{Phase=BouquetPhase.Bound};
        return Yes("Dein Strauß ist gebunden. Stelle ihn auf die Terrasse oder verkaufe ihn am Hofstand.");
    }

    public Result UntieBouquet(Bouquet b){
        if(S.Bouquet!=b||b.Phase!=BouquetPhase.Bound)return No("Dieser Strauß ist nicht mehr frei.");
        S.Bouquet=null;
        Revision++;
        return Yes("Drei Stiele sind wieder frei. Die Haltbarkeit bleibt unverändert.");
    }

    public Trade? BouquetOffer(int stallId){
        if(S.Bouquet is not {Phase:BouquetPhase.Bound} b||By(stallId) is not {Kind:"stand",Owner:0} stall||
            FarmClosed||!CanSell(Player,false)||!ValidBouquet())return null;
        return RegionalOffer(stall,b.K,b.Q,Bouquet.Size,false,null,b);  // ↳ Der angebotene Strauß darf nicht auf lose gleichpreisige Stiele ausweichen.
    }

    public Result SellBouquet(Bouquet b,Trade offer){
        if(S.Bouquet!=b||BouquetOffer(offer.Stall)!=offer)
            return No("Strauß oder Angebot geändert. Prüfe den Verkauf erneut.");
        // Ab jetzt besitzt der Transport die Stiele. Es entsteht keine zweite Reservierung.
        S.Bouquet=b with{Phase=BouquetPhase.Transit,Sent=F.Day};
        return StartSale(offer,[b.A,b.B,b.C]);
    }

    void ReturnBouquet(Agent seller){
        if(seller==Player&&S.Bouquet is {Phase:BouquetPhase.Transit} b)
            S.Bouquet=b with{Phase=BouquetPhase.Bound,Sent=0};
    }

    internal static bool VaseJob(string tool)=>tool is "vase_fetch" or "vase_set" or "vase_collect" or "vase_return";
    public string? TableFlowers(int terraceId)=>TableFlowers(terraceId,out _);
    public string? TableFlowers(int terraceId,out int count){
        if(S.Bouquet is {Phase:BouquetPhase.Vase or BouquetPhase.Collecting} b&&b.Terrace==terraceId){
            count=b.Length;
            return b.K;
        }
        count=0;
        return null;
    }
    bool HoldsVase(int id)=>id>0&&S.Bouquet?.Terrace==id;
    const string VaseInUse="Hole den Strauß zuerst von der Terrasse zurück ins Haus.";

    // Für Vorschau, Ausführung und Laden gilt derselbe vollständige Weg.
    TaskOrder[] VaseRoute(Bouquet b,Site seat){
        seat=FurnitureLocation(seat,ChairFinish.Table);  // ↳ Die Nummer des Ensembles bleibt am Strauß, die Person läuft zum tatsächlichen Tisch.
        TaskOrder Step(string action,Site goal)=>new(action,goal.Door,goal.Id,b.K,b.Q,b.Length);
        return b.Phase switch{
            BouquetPhase.Fetching=>[Step("vase_fetch",Home),Step("vase_set",seat)],
            BouquetPhase.Outbound=>[Step("vase_set",seat)],
            BouquetPhase.Collecting=>[Step("vase_collect",seat),Step("vase_return",Home)],
            BouquetPhase.Returning=>[Step("vase_return",Home)],
            _=>[]
        };
    }

    public string? VaseFoldBlock(Site table,ChairFinish arrangement){  // ↳ Auch beim Rückstellen eines Tisches oder Schirms den freien Raum prüfen.
        if(!arrangement.Folded||!arrangement.OnDeck(ChairFinish.Table)||!arrangement.OnDeck(ChairFinish.Parasol))return null;  // ↳ Getrennt aufgestellte Möbel behindern einander nicht.
        return S.Bouquet is {Phase:not BouquetPhase.Returning} b&&b.Terrace==table.Id?"Hole zuerst die Vase ab oder versetze den Schirm.":null;  // ↳ Der gefaltete Saum trifft auch am Originalplatz die Stiele, bis die Vase abgehoben ist.
    }  // ↳ Ende des Faltvergleichs.
    public string? VaseBlock(Site table,Bouquet before,VaseSpot spot){  // ↳ Ein Entwurf gilt nur für die tatsächlich betrachtete Vase.
        if(table is not {Kind:"terrace",Owner:0}||!ReferenceEquals(table,By(table.Id))||!ReferenceEquals(before,S.Bouquet)||before is not {Phase:BouquetPhase.Vase}||before.Terrace!=table.Id)return "Wähle die Vase erneut.";  // ↳ Keine Übernahme nach Abholung, Verwelken oder Hofwechsel.
        if(Busy||FarmClosed)return "Beende zuerst die laufende Arbeit auf deinem Hof.";  // ↳ Nicht in den Transport oder eine Pause eingreifen.
        if(spot==null)return "Wähle einen Platz auf dem Tisch.";  // ↳ Ein fehlender Entwurf ist keine Rückstellung.
        if(spot==(before.Spot??VaseSpot.Original))return "Die Vase steht schon so.";  // ↳ Wiederholte Bestätigung ist wirkungslos.
        if(spot.Obstacle(table.ChairColours) is {} issue)return issue;  // ↳ Bei jeder Prüfung die tatsächlichen Tassenpositionen verwenden.
        var layout=table.ChairColours;  // ↳ Ausgangspunkt ist immer dieselbe Tischgruppe.
        return spot!=VaseSpot.Original&&layout.Folded&&layout.OnDeck(ChairFinish.Table)&&layout.OnDeck(ChairFinish.Parasol)?"Öffne den Schirm oder stelle ihn in den Garten.":null;  // ↳ Unter dem gefalteten Schirm den bisherigen Platz erhalten.
    }  // ↳ Ende der Vorschauprüfung.
    public Result MoveVase(Site table,Bouquet before,VaseSpot spot){  // ↳ Genau diesen Strauß nach ausdrücklicher Freigabe versetzen.
        if(VaseBlock(table,before,spot) is {} reason)return No(reason);  // ↳ Vor dem Schreiben alle Sperren erneut prüfen.
        S.Bouquet=before with{Spot=spot==VaseSpot.Original?null:spot};  // ↳ Nur die Lage ändern, keine Frist und keine Charge erneuern.
        Revision++;return Yes("Vase auf dem Tisch umgestellt.");  // ↳ Das Tischmodell neu zeichnen, ohne eine Zahlung auszulösen.
    }  // ↳ Ende der kostenlosen Umsetzung.
    public static string? VaseLanding(Site site)=>  // ↳ Vor dem Weg zum Haus auch über dem Standardplatz freie Höhe verlangen.
        site.ChairColours.Folded&&site.ChairColours.OnDeck(ChairFinish.Table)&&site.ChairColours.OnDeck(ChairFinish.Parasol)?"Öffne den Schirm oder versetze ihn.":  // ↳ Getrennte Möbel bleiben nutzbar.
        VaseSpot.Original.Obstacle(site.ChairColours)==null?null:"Rücke die Tasse vom Vasenplatz weg.";  // ↳ Der Anlieferplatz wird erst bei bestätigtem Transport gebraucht.
    public Result PlaceBouquet(int terraceId)=>PlanVase(terraceId,false);
    public Result CollectBouquet(int terraceId)=>PlanVase(terraceId,true);
    Result PlanVase(int id,bool collect){
        if(By(id) is not {Kind:"terrace",Owner:0} seat)return No("Wähle deine Gartenterrasse.");
        if(seat.ChairColours.InStore(ChairFinish.Table))return No("Stelle zuerst den Gartentisch auf.");  // ↳ Ein eingelagerter Tisch trägt keine Vase.
        if(S.Bouquet is not {} b||b.Phase!=(collect?BouquetPhase.Vase:BouquetPhase.Bound)||collect&&b.Terrace!=id||!ValidBouquet())
            return No(collect?"Auf dieser Terrasse steht kein freier Strauß.":"Binde im Handel zuerst einen Strauß.");
        if(FarmClosed||Player.Jobs.Count!=0||Player.Dispatch!=null||Trip?.Actor==0||S.Payload!=null||S.Earth!=null)
            return No("Schließe zuerst die laufende Arbeit ab.");
        if(!collect&&VaseLanding(seat) is {} reason)return No(reason);  // ↳ Keine Abholung am Haus starten, wenn der Stellplatz inzwischen belegt ist.
        var planned=b with{Terrace=id,Phase=collect?BouquetPhase.Collecting:BouquetPhase.Fetching};
        var route=VaseRoute(planned,seat);
        var from=Player.Next??Player.At;
        foreach(var job in route){
            if(Map.Find(from,job.Goal)==null)return No(job.Id!=Home.Id?"Mache den Zugang zum Gartentisch frei.":"Mache den Hauszugang frei.");
            from=job.Goal;
        }
        S.Bouquet=planned;
        Player.Jobs.AddRange(route);
        Revision++;
        return Yes(collect?"Strauß vom Gartentisch zurückholen.":"Strauß zum Gartentisch bringen.");
    }

    static Bouquet? AtHome(Bouquet b)=>b.Length==Bouquet.Size?b with{Terrace=0,Phase=BouquetPhase.Bound}:null;
    Result FinishVase(){
        if(S.Bouquet is not {} b||!ValidBouquet())return No("Der Weg zur Vase hat sich geändert.");
        S.Bouquet=b.Phase switch{
            BouquetPhase.Fetching=>b with{Phase=BouquetPhase.Outbound},
            BouquetPhase.Outbound=>b with{Phase=BouquetPhase.Vase},
            BouquetPhase.Collecting=>b with{Phase=BouquetPhase.Returning,Spot=null},  // ↳ Erst beim tatsächlichen Abheben endet die Tischbindung.
            _=>AtHome(b)
        };
        return Yes(b.Phase switch{
            BouquetPhase.Outbound=>"Die Blumen stehen auf dem Gartentisch.",
            BouquetPhase.Returning=>S.Bouquet==null?"Die übrigen Stiele sind im Haus wieder frei.":"Der Strauß ist wieder im Haus.",
            _=>"Blumen aufgenommen."
        });
    }

    // Vor der Abholung bleibt der Strauß am Platz. Auf dem Arm muss er erst nach Hause.
    void StopVase(){
        var b=S.Bouquet!;
        if(b.Phase==BouquetPhase.Fetching)S.Bouquet=AtHome(b);
        else if(b.Phase==BouquetPhase.Collecting)S.Bouquet=b with{Phase=BouquetPhase.Vase};
        else {
            var returning=b with{Phase=BouquetPhase.Returning};
            S.Bouquet=returning;
            Player.Jobs.AddRange(VaseRoute(returning,By(b.Terrace)!));
        }
        Say(Player.Jobs.Count==0?"Blumen bleiben an ihrem Platz.":"Die Blumen werden zuerst zum Haus zurückgebracht.");
    }

    void WiltBouquet(){
        if(S.Bouquet is not {} b||b.Stems().All(id=>FindLot(id) is {} l&&l.Until>F.Day))return;
        if(b.Terrace!=0){
            // Die normale Verderbsbuchung bleibt allein bei CloseDate. Hier ändert sich nur die Bindung.
            var fresh=b.Stems().Where(id=>FindLot(id) is {} lot&&lot.Until>F.Day).ToArray();
            if(fresh.Length>0){
                S.Bouquet=b with{A=fresh[0],B=fresh.ElementAtOrDefault(1),C=0};
                if(b.Phase!=BouquetPhase.Vase)
                    for(int i=0;i<Player.Jobs.Count;i++)Player.Jobs[i]=Player.Jobs[i] with{Units=fresh.Length};
                Revision++;
                return;
            }
            if(b.Phase!=BouquetPhase.Vase){
                Player.Jobs.Clear();Player.Road.Clear();Player.Work=0;
            }
            Revision++;
        }
        if(b.Phase==BouquetPhase.Binding)Halt(false,false);
        // Die normale Abschreibung entfernt nur die tatsächlich abgelaufenen Chargen.
        S.Bouquet=null;
    }

    internal bool ValidBouquet(){
        bool moving=Player.Jobs.Exists(j=>VaseJob(j.Tool));
        if(S.Bouquet is not {} b)return !moving&&!Player.Jobs.Exists(j=>j.Tool=="tie");
        if(b.Spot is {} spot&&(b.Phase is not (BouquetPhase.Vase or BouquetPhase.Collecting)||spot==VaseSpot.Original))return false;  // ↳ Nur eine abweichende Position auf der Tischplatte speichern.
        if(b.A<=0||b.B<0||b.C<0||b.B==0&&b.C!=0)return false;
        if(!CutFlower(b.K)||b.Q is <0 or >2||b.Day<1||b.Day>F.Day)return false;
        if(b.Day==F.Day&&b.Length<Bouquet.Size)return false;  // ↳ Vor dem ersten Tagesabschluss seit dem Binden kann noch kein Stiel verwelkt sein.
        foreach(int id in b.Stems()){
            if(FindLot(id) is not {Store:0,HeldSince:0} l||l.K!=b.K||l.Q!=b.Q||l.Day>b.Day||l.Until<F.Day||
                Carried(id)||CrewCarries(id)||Uncommitted(l)<0)return false;
        }
        if(b.Phase!=BouquetPhase.Transit&&b.Sent!=0)return false;
        if(b.Phase is BouquetPhase.Fetching or BouquetPhase.Outbound or BouquetPhase.Vase or BouquetPhase.Collecting or BouquetPhase.Returning){
            if(By(b.Terrace) is not {Kind:"terrace",Owner:0} seat||seat.ChairColours.InStore(ChairFinish.Table)||Player.Jobs.Exists(j=>j.Tool=="tie"))return false;
            if(b.Phase!=BouquetPhase.Returning&&(b.Spot??VaseSpot.Original).Obstacle(seat.ChairColours)!=null)return false;  // ↳ Kein Geschirr darf den vorgesehenen oder benutzten Platz verdecken.
            if(b.Spot!=null&&VaseFoldBlock(seat,seat.ChairColours)!=null)return false;  // ↳ Ältere Höfe mit gefaltetem Schirm am Originalplatz weiter laden und das Aufspannen erlauben.
            if(b.Phase==BouquetPhase.Vase)return !moving;
            return Player.Dispatch==null&&S.Payload==null&&S.Earth==null&&Trip?.Actor!=0&&Player.Jobs.SequenceEqual(VaseRoute(b,seat));
        }
        if(moving||b.Terrace!=0||b.Length!=Bouquet.Size)return false;
        if(b.Phase==BouquetPhase.Binding)return Player.Jobs.Count==1&&Player.Jobs[0]==Binding(b);
        if(Player.Jobs.Any(j=>j.Tool=="tie"))return false;
        if(b.Phase==BouquetPhase.Bound)return true;
        if(b.Phase!=BouquetPhase.Transit||b.Sent<b.Day||b.Sent>F.Day||Player.Dispatch is not {} ids||!ids.SequenceEqual(b.Stems()))return false;
        var job=Player.Jobs.FirstOrDefault(j=>j.Tool is "sell" or "return");
        return job!=null&&job.Units==Bouquet.Size&&job.K==b.K&&job.Q==b.Q&&
            (job.Tool=="return"||job is {RegionalPrice:true,Direct:false,Request:0,Cents:true,UnitPrice:0}&&(job.Agreed==0)==(b.Sent==F.Day)&&By(job.Id) is {Kind:"stand",Owner:0});
    }
}
