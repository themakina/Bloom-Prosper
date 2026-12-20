using Bloom;  // ↳ Importiert Bloom
using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum TrialQuestion { Irrigation, Spacing, Site, Variety }  // ↳ Definiert die Aufzählung TrialQuestion
public sealed record TrialYield(int Day,int Lot,int Units,int Grade,int Exposure);  // ↳ Definiert den Datensatz TrialYield
public sealed class TrialRow  // ↳ Definiert die Klasse TrialRow
{  // ↳ Beginn von TrialRow
    public int Id,Density,Age,Round,StartMoisture,N,P,K;  // ↳ Legt Id, Density, Age, Round, StartMoisture, N, P, K vom Typ int an
    public double SquareMetres=4;  // ↳ Initialisiert SquareMetres mit 4
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int SpotCount;  // ↳ Alte Versuche ohne Punktzahl behalten ihre Reihensaat.
    public Planting Layout(string crop)=>Planting.For(Valley.Content.Goods[crop],Density).On(SquareMetres).WithSpots(SpotCount);  // ↳ Das Archiv nutzt die damalige Fläche und die tatsächlich ausgesäte Pflanzenzahl.
    public bool Roof,Fed;  // ↳ Legt Roof, Fed vom Typ bool an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int SeedWear;  // ↳ Der Keimkraftverlust am Saattag bleibt auch nach der Ernte erhalten.
    public int Nights,DryDays,RainDays,StressDays;  // ↳ Legt Nights, DryDays, RainDays, StressDays vom Typ int an
    // Seed line of the bed (0 = trade seed), the day of age a quick line brought along and
    // the nights until the stand was ripe (-1 while it grows). Trials of older saves carry none of them.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Line,Lead,Ripe;  // ↳ Legt Line, Lead, Ripe vom Typ int an
    public decimal Water,Automatic,Untraced,Salt;  // ↳ Legt Water, Automatic, Untraced, Salt vom Typ decimal an
    public decimal Treatment,SeedReplacement;  // ↳ Legt Treatment, SeedReplacement vom Typ decimal an
    [JsonIgnore] public decimal Inputs=>Treatment+SeedReplacement;  // ↳ Inputs liefert Treatment+SeedReplacement
    [JsonIgnore] public decimal? UnitInputs=>Harvest==null?null:Inputs/Harvest.Units;  // ↳ UnitInputs liefert je nach Harvest==null entweder null oder Inputs/Harvest…
    public TrialYield? Harvest;  // ↳ Legt Harvest vom Typ TrialYield? an
    internal bool Valid(Farm farm,string key,int start,int ended){  // ↳ Definiert Valid mit Rückgabetyp bool
        if(!double.IsFinite(SquareMetres)||SquareMetres<=0||SquareMetres>Cell.Count||Id<1||Id>=farm.Next||!Planting.Valid(Density)||Age<0||Age>=Valley.Content.Goods[key].Days||  // ↳ Liefert false, falls !double.IsFinite(SquareMetres…
            Round<0||Round>=Valley.Content.Goods[key].Cycles||StartMoisture is <0 or >100||  // ↳ Verknüpft die Teilausdrücke mit <
            N is <0 or >100||P is <0 or >100||K is <0 or >100||DryDays<0||DryDays>Nights||  // ↳ Ergänzt die Bedingung !double.IsFinite(SquareMetres…
            RainDays<0||RainDays>Nights||Roof&&RainDays>0||StressDays<0||StressDays>Nights||  // ↳ Verknüpft die Teilausdrücke mit <
            Water<0||Water>144m*farm.Day||Water%.01m!=0||Automatic<0||Automatic>Water||Automatic%.01m!=0||  // ↳ Verknüpft die Teilausdrücke mit <
            !Euro.Valid(SeedReplacement)||Treatment<0||Treatment>Water*2.7m||  // ↳ Ergänzt die Bedingung !double.IsFinite(SquareMetres…
            Untraced<0||Untraced>Water||Salt<0||Salt>Water*1.1m||  // ↳ Verknüpft die Teilausdrücke mit <
            SeedWear is <0 or >2||SeedWear>0&&Line==0||  // ↳ Handelssaat kann keine bekannte eigene Lagerzeit tragen.
            Line<0||Lead is <0 or >1||Lead>Age||Lead>0&&Line==0||Ripe<-1||Ripe>Nights||Ripe<0&&Harvest!=null)return false;  // ↳ Verknüpft die Teilausdrücke mit <
        if(SpotCount!=0&&(SpotCount<0||Roof||Density!=0||SpotCount>Planting.For(Valley.Content.Goods[key]).On(SquareMetres).Plants))return false;  // ↳ Freie Punkte sind nur im Freiland innerhalb der regulären Kapazität möglich.
        int last=ended==0?farm.Day:ended;  // ↳ Initialisiert last mit je nach ended==0 entweder farm.Day oder ended
        if(Harvest is {} h)return h.Day>=start&&h.Day<=last&&Nights==h.Day-start&&h.Grade is >=0 and <=2&&  // ↳ Liefert h.Day>=start&&h.Day<=last&&Nights==h…, falls Harvest is {} h
            h.Exposure is >=0 and <=2&&h.Units>0&&h.Units<=Layout(key).Yield+Valley.YieldRoom(key)&&h.Lot>Id&&h.Lot<farm.Next;  // ↳ Eine Teilbelegung eröffnet keinen Ernteanspruch für das gesamte Beet.
        return Nights==last-start&&(ended>0||farm.Find(Id) is {} t&&t.Crop==key&&t.Density==Density&&t.Round==Round&&t.Age>=Age&&  // ↳ Ein laufender Vergleich muss dieselbe Kultur und Anbaurunde beobachten.
            t.SpotCount==SpotCount&&(SpotCount==0||t.SquareMetres==SquareMetres));  // ↳ Beim Laden der Punktsaat müssen Plätze und Fläche mit dem wirklichen Beet übereinstimmen.
    }  // ↳ Ende von Valid
}  // ↳ Ende von TrialRow
public sealed record FieldTrial(int Number,int Day,string Crop,TrialQuestion Question,TrialRow A,TrialRow B)  // ↳ Definiert den Datensatz FieldTrial
{  // ↳ Beginn von FieldTrial
    public int Closed;  // ↳ Legt Closed vom Typ int an
    public decimal ValueA,ValueB;  // ↳ Legt ValueA, ValueB vom Typ decimal an
    [JsonIgnore] public bool Completed=>A.Harvest!=null&&B.Harvest!=null;  // ↳ Completed liefert A.Harvest!=null&&B.Harvest!=null
    [JsonIgnore] public bool Running=>Closed==0;  // ↳ Running liefert Closed==0
    [JsonIgnore] public bool SameSeed=>A.Line==B.Line;  // ↳ SameSeed liefert A.Line==B.Line
    // A variety trial compares two seed lots on purpose. Every other question needs the same seed on both beds.
    [JsonIgnore] public bool SameStart=>A.Age-A.Lead==B.Age-B.Lead&&A.Round==B.Round&&A.StartMoisture==B.StartMoisture&&  // ↳ SameStart liefert A.Age-A.Lead==B.Age-B.Lead&&A.Round==B…
        A.N==B.N&&A.P==B.P&&A.K==B.K&&A.Roof==B.Roof&&A.Density==B.Density&&A.SquareMetres==B.SquareMetres&&  // ↳ Unterschiedliche Flächen verändern die Zahl der Pflanzen auch bei gleichem Reihenabstand.
        A.SpotCount==B.SpotCount&&(SameSeed||Question==TrialQuestion.Variety);  // ↳ Ein Punktplan und eine Reihenbelegung sind unterschiedliche Ausgangsbedingungen.
    internal TrialRow? Match(int id)=>!Running?null:A.Id==id&&A.Harvest==null?A:B.Id==id&&B.Harvest==null?B:null;  // ↳ Match liefert je nach !Running entweder null oder A.Id==id&&A…
}  // ↳ Ende von FieldTrial
public sealed class TrialBook  // ↳ Definiert die Klasse TrialBook
{  // ↳ Beginn von TrialBook
    public int Serial;  // ↳ Legt Serial vom Typ int an
    public List<FieldTrial> Runs=[];  // ↳ Initialisiert Runs mit []
    internal bool Valid(State state){  // ↳ Definiert Valid mit Rückgabetyp bool
        var f=state.Farm;  // ↳ Initialisiert f mit state.Farm
        if(Runs==null||Serial<0||Runs.Count>f.Tiles.Count+24||Runs.Any(t=>t==null)||  // ↳ Liefert false, falls Runs==null||Serial<0||Runs.Count>f.Tiles…
           Runs.DistinctBy(t=>t.Number).Count()!=Runs.Count||Runs.Count(t=>!t.Running)>24)return false;  // ↳ Verknüpft die Teilausdrücke mit !=
        var plots=new HashSet<int>();  // ↳ Initialisiert plots mit ein neues Objekt vom Typ HashSet<int>
        foreach(var t in Runs){  // ↳ Verarbeitet jedes t aus Runs
            if(t.Number<1||t.Number>Serial||t.Day<1||t.Day>f.Day||!Enum.IsDefined(t.Question)||  // ↳ Liefert false, falls t.Number<1||t.Number>Serial||t.Day<1||t…
               t.Crop==null||!Valley.Content.Crop(t.Crop)||t.A==null||t.B==null||t.A.Id==t.B.Id||  // ↳ Verknüpft die Teilausdrücke mit ==
               t.Closed!=0&&(t.Closed<t.Day||t.Closed>f.Day)||!Euro.Valid(t.ValueA)||!Euro.Valid(t.ValueB)||  // ↳ Verknüpft die Teilausdrücke mit &&
               !t.A.Valid(f,t.Crop,t.Day,t.Closed)||!t.B.Valid(f,t.Crop,t.Day,t.Closed)||  // ↳ Ergänzt die Bedingung t.Number<1||t.Number>Serial||t.Day<1||t…
               !Valley.ValidTrialSeed(state,t))return false;  // ↳ Ergänzt die Bedingung t.Number<1||t.Number>Serial||t.Day<1||t…
            if(t.Completed){  // ↳ Führt den Zweig aus, wenn t.Completed
                if(t.Closed!=Math.Max(t.A.Harvest!.Day,t.B.Harvest!.Day)||t.A.Harvest.Lot==t.B.Harvest.Lot)return false;  // ↳ Liefert false, falls t.Closed!=Math.Max(t.A.Harvest!.Day,t.B…
            }else if(t.ValueA!=0||t.ValueB!=0)return false;  // ↳ Ende von Bedingung t.Completed
            if(!t.Running)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !t.Running
            if(t.A.Harvest==null&&!plots.Add(t.A.Id)||t.B.Harvest==null&&!plots.Add(t.B.Id))return false;  // ↳ Liefert false, falls t.A.Harvest==null&&!plots.Add(t.A.Id)||t…
        }  // ↳ Ende von Schleife über Runs
        return Runs.Sum(t=>t.A.Treatment+t.B.Treatment)<=(state.Water.Quality?.AppliedCost??0);  // ↳ Liefert Runs.Sum(t=>t.A.Treatment+t.B.Treatment)<=…
    }  // ↳ Ende von Valid
    public FieldTrial? OpenAt(int bed)=>Runs.Find(t=>t.Match(bed)!=null);  // ↳ OpenAt liefert Runs.Find(t=>t.Match(bed)!=null)
    internal void Watered(int bed,decimal amount,bool automatic,Blend? mix,uint seed,decimal treatment){  // ↳ Definiert die Aktion Watered
        if(OpenAt(bed)?.Match(bed) is not {} row)return;  // ↳ Beendet den Aufruf, falls OpenAt(bed)?.Match(bed) is not {} row
        row.Water+=amount;row.Treatment+=treatment;  // ↳ Ergänzt row.Water um amount
        if(automatic)row.Automatic+=amount;  // ↳ Ergänzt row.Automatic um amount, falls automatic
        row.Untraced+=mix?.Legacy??amount;  // ↳ Ergänzt row.Untraced um mix?.Legacy??amount
        if(mix is {} known)row.Salt+=WaterValues.SaltGrams(known,seed);  // ↳ Ergänzt row.Salt um WaterValues.SaltGrams(known…, falls mix is {} known
    }  // ↳ Ende von Watered
    internal void Trim(){  // ↳ Definiert die Aktion Trim
        int done=0;  // ↳ Initialisiert done mit 0
        Runs.RemoveAll(t=>!t.Running&&++done>24);  // ↳ Ruft Runs.RemoveAll auf
    }  // ↳ Ende von Trim
}  // ↳ Ende von TrialBook

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public static Valley PeaGarden(bool water=false){  // ↳ Bereitet ausschließlich für einen neuen Spielplatz zwei vergleichbare Erbsenbeete vor.
        const string crop="pea";  // ↳ Beide Versuche verwenden dieselbe Kultur und den normalen Pflanzabstand.
        var v=Create(263);  // ↳ Verwendet weder Spielstände noch Vorräte des laufenden Hofes.
        Cell left=new(0,0),right=new(3,0);  // ↳ Lässt zwischen zwei gleich großen Freilandbeeten einen Meter frei.
        void Work(Result result){  // ↳ Führt die vorbereitenden Handgriffe über die normalen Hofregeln aus.
            if(!result.Ok)throw new InvalidDataException("Erbsengarten · "+result.Message);  // ↳ Übergibt bei einer geänderten Regel keinen halbfertigen Hof.
            for(int i=0;i<8000&&v.Busy;i++)v.Advance(.05);  // ↳ Begrenzt die Wartezeit auch bei einem gesperrten Zugang.
            if(v.Busy||v.F.Day!=1)throw new InvalidDataException("Erbsengarten · Vorbereitung am ersten Tag nicht abgeschlossen.");  // ↳ Beide Aussaaten brauchen denselben Starttag.
        }  // ↳ Ende der Vorbereitung eines einzelnen Schritts.
        Work(v.StartWaterBook());Work(v.Buy(crop,water?2:1));  // ↳ Bezahlt nur die tatsächlich im Handel gekauften Portionen.
        Work(v.Order("hoe",left));Work(v.Order("hoe",right));  // ↳ Legt beide Beete mit dem normalen Werkzeug an.
        Work(v.Order("sow",left,crop));  // ↳ Die Referenz wächst immer aus Handelssaat.
        if(!water){  // ↳ Nur der Sortenversuch erhält eine vorbereitete eigene Saatportion.
            var parent=v.Founder(crop);var bank=v.Seedbook();  // ↳ Hält die Herkunft der Beispiellinie im Stammbaum sichtbar.
            int genes=parent.Genes;  // ↳ Übernimmt Geschmack, Widerstand und übrige Merkmale der Handelssaat.
            foreach(var trait in new[]{Trait.Yield,Trait.Pace}){  // ↳ Veranschaulicht Ertrag und Reife, ohne das Ernteergebnis vorzuschreiben.
                int locus=2*(int)trait;genes=Genome.With(Genome.With(genes,locus,2),locus+1,2);  // ↳ Besetzt die beiden Anlagen des Merkmals mit der höchsten Stufe.
            }  // ↳ Ende der beiden Unterschiede in der Beispiellinie.
            var line=new Strain{Id=bank.Next++,Crop=crop,Genes=genes,Dam=parent.Id,Generation=1,Filial=2,  // ↳ Die Linie ist ein vorbereiteter Ausgangsbestand dieses Gartens.
                Born=v.F.Day,Last=v.F.Day,Seeds=1,Grade=1,Saved=1};  // ↳ Genau eine Portion steht für das zweite Beet bereit.
            bank.Lines.Add(line);bank.Bred++;bank.Top=1;v.F.Seeds[crop]++;  // ↳ Führt Saatgutbank und verfügbare Gesamtmenge gemeinsam.
            if(line.Rarity>=2)bank.Rare++;  // ↳ Berücksichtigt den tatsächlichen Seltenheitswert der Linie.
            Work(v.ChooseSeed(crop,line.Id));  // ↳ Die reguläre Aussaat verbraucht auch diese Portion.
        }  // ↳ In der Wasserprobe bleibt auf beiden Seiten die Handelssaat ausgewählt.
        Work(v.Order("sow",right,crop));  // ↳ Verankert den Saatposten in der normalen Pflanzengeschichte.
        Work(v.BeginTrial(v.At(left)!.Id,v.At(right)!.Id,water?TrialQuestion.Irrigation:TrialQuestion.Variety));  // ↳ Startet vor dem ersten Guss, damit beide Wassermengen zählen.
        foreach(var at in new[]{left,right}){  // ↳ Beide Flächen erhalten dieselbe Menge aus dem Brunnen.
            Work(v.CommissionBlend(v.PlanBlend(new(10,0,water&&at==right))));  // ↳ Nur die Gegenprobe bereitet die zweite Kanne kostenpflichtig auf.
            Work(v.Irrigate(at,at,10));  // ↳ Der vorhandene Wasserweg verbucht Kosten, Salz und die tatsächliche Gabe.
        }  // ↳ Ende der ersten gemeinsamen Pflege.
        return v;  // ↳ Wetter, weitere Pflege, Ernte und Verkauf bleiben im Spiel frei.
    }  // ↳ Ende des unabhängigen Erbsengartens.

    public IEnumerable<Tile> StudyBeds(){  // ↳ Definiert StudyBeds mit Rückgabetyp IEnumerable<Tile>
        // Scan running experiments once per selection rather than once per field.
        HashSet<int>? occupied=null;  // ↳ Initialisiert occupied mit null
        if(Diary.Trials is {} book){  // ↳ Führt den Zweig aus, wenn Diary.Trials is {} book
            foreach(var trial in book.Runs){  // ↳ Verarbeitet jedes trial aus book.Runs
                if(!trial.Running)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !trial.Running
                occupied??=new();  // ↳ Setzt occupied nur dann auf new(), wenn der Wert fehlt
                if(trial.A.Harvest==null)occupied.Add(trial.A.Id);  // ↳ Ergänzt trial.A.Id in occupied, falls trial.A.Harvest==null
                if(trial.B.Harvest==null)occupied.Add(trial.B.Id);  // ↳ Ergänzt trial.B.Id in occupied, falls trial.B.Harvest==null
            }  // ↳ Ende von Schleife über book.Runs
        }  // ↳ Ende von Bedingung Diary.Trials is {} book
        foreach(var t in F.Tiles)  // ↳ Verarbeitet jedes t aus F.Tiles
            if(t.Crop!=""&&!t.Ready&&occupied?.Contains(t.Id)!=true)yield return t;  // ↳ Gibt t als nächsten Wert aus, falls t.Crop!=""&&!t.Ready&&occupied?.Contains…
    }  // ↳ Ende von StudyBeds
    internal bool CanStudy(){  // ↳ Definiert CanStudy mit Rückgabetyp bool
        if(Diary.Trials?.Runs.Count>0)return true;  // ↳ Liefert true, falls Diary.Trials?.Runs.Count>0
        HashSet<string>? crops=null;  // ↳ Initialisiert crops mit null
        foreach(var t in StudyBeds())if(!(crops??=new()).Add(t.Crop))return true;  // ↳ Verarbeitet jedes t aus StudyBeds()
        return false;  // ↳ Liefert false
    }  // ↳ Ende von CanStudy
    public string StudyBlock(int first,int second){  // ↳ Definiert StudyBlock mit Rückgabetyp string
        if(first<=0||second<=0||first==second)return "Wähle zwei verschiedene, noch wachsende Beete derselben Kultur.";  // ↳ Liefert "Wähle zwei verschiedene, noch wachsende…, falls first<=0||second<=0||first==second
        if(F.Find(first) is not {} a||F.Find(second) is not {} b||a.Crop==""||a.Ready||b.Ready||a.Crop!=b.Crop||  // ↳ Liefert "Die beiden Beete brauchen dieselbe…, falls F.Find(first) is not {} a||F.Find(second…
            By(first)?.Owner!=0||By(second)?.Owner!=0)return "Die beiden Beete brauchen dieselbe wachsende Kultur.";  // ↳ Verknüpft die Teilausdrücke mit !=
        if(Diary.Trials?.OpenAt(first)!=null||Diary.Trials?.OpenAt(second)!=null)return "Eines der Beete wird schon beobachtet.";  // ↳ Liefert "Eines der Beete wird schon beobachtet.", falls Diary.Trials?.OpenAt(first)!=null||Diary…
        if(Player.Jobs.Any(j=>j.Tool=="loosen_soil"&&(j.Id==first||j.Id==second)))  // ↳ Der Schutz einer Versuchsfläche darf eine zugesagte Lockerung nicht nachträglich sperren.
            return "Zuerst die Bodenlockerung abschließen oder abbrechen.";  // ↳ Auch bei einem Weg zum Rand der freien Kontur.
        if(Player.Jobs.Any(j=>j.Tool=="uproot"&&(j.Id==first||j.Id==second)))  // ↳ Ein gestarteter Vergleich würde die bereits geplante Entfernung bei Ankunft verhindern.
            return "Du möchtest hier Pflanzen entfernen. Schließe den Auftrag zuerst ab oder brich ihn ab.";  // ↳ Andere eigene Pflege ist mit der Beobachtung vereinbar.
        foreach(int id in new[]{first,second}){  // ↳ Sowohl die Referenz als auch die Variante erhalten Versuchsschutz.
            if(AssignedWorker(id) is not {} w)continue;  // ↳ Die Belegung anderer Beete spielt keine Rolle.
            if(w.Body.Work>0&&w.Body.Jobs[0].Id==id)continue;  // ↳ Begonnene Handarbeit wird auch unter Beobachtung regulär beendet.
            return $"{w.Name} hat noch einen Auftrag an Beet {id}. Warte bis zum Abschluss oder stoppe den Auftrag im Personalfenster.";  // ↳ Sonst würde der Versuch den Auftrag auf dem Weg verwerfen.
        }  // ↳ Ende der Prüfung beider Beete.
        if(Diary.Trials?.Serial==int.MaxValue)return "Nummernkreis der Versuche erschöpft.";  // ↳ Liefert "Nummernkreis der Versuche erschöpft.", falls Diary.Trials?.Serial==int.MaxValue
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von StudyBlock
    // The question "Sorte" needs two different seed lots on top of the common conditions.
    public string StudyBlock(int first,int second,TrialQuestion question){  // ↳ Definiert StudyBlock mit Rückgabetyp string
        string error=StudyBlock(first,second);  // ↳ Initialisiert error mit StudyBlock(first,second)
        return error!=""||question!=TrialQuestion.Variety?error:VarietyBlock(F.Find(first)!,F.Find(second)!);  // ↳ Liefert je nach error!=""||question!… entweder error oder VarietyBlock(F…
    }  // ↳ Ende von StudyBlock
    public Result BeginTrial(int first,int second,TrialQuestion question){  // ↳ Definiert BeginTrial mit Rückgabetyp Result
        if(!Enum.IsDefined(question))return No("Unbekannte Versuchsfrage.");  // ↳ Meldet die Ablehnung „Unbekannte Versuchsfrage.“, falls !Enum.IsDefined(question)
        var error=StudyBlock(first,second,question);  // ↳ Initialisiert error mit StudyBlock(first,second,question)
        if(error!="")return No(error);  // ↳ Ruft No mit error auf, falls error!=""
        TrialRow Start(Tile t)=>new(){Id=t.Id,SquareMetres=t.SquareMetres,Density=t.Density,SpotCount=t.SpotCount,  // ↳ Hält die Belegung vor der Ernte fest, auch wenn das Beet später anders bepflanzt wird.
            SeedWear=History(t)?.SeedWear??0,  // ↳ Ein späterer Nachbau derselben Linie darf den Versuch nicht verändern.
            Age=t.Age,Round=t.Round,StartMoisture=t.Soil.Moisture,  // ↳ Erfasst das Alter und die Bodenfeuchte bei Beobachtungsbeginn.
            N=t.Soil.N,P=t.Soil.P,K=t.Soil.K,Fed=t.Feed,Roof=By(t.Id)!.Kind=="glass",Line=LineOf(t),Lead=Lead(t),Ripe=-1,  // ↳ Setzt N auf t.Soil.N
            SeedReplacement=t.Round==0?Game.PurchasePrice(t.Crop,Planting.For(t).Portions):0};  // ↳ Setzt SeedReplacement auf je nach t.Round==0 entweder Game.PurchasePric… oder 0
        var log=Diary.Trials??=new();  // ↳ Initialisiert log mit Diary.Trials??=new()
        var a=F.Find(first)!;var b=F.Find(second)!;  // ↳ Initialisiert a mit F.Find(first)!
        log.Runs.Insert(0,new(++log.Serial,F.Day,a.Crop,question,Start(a),Start(b)));  // ↳ Ruft log.Runs.Insert auf
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes("Vergleich gestartet. Die Beobachtung verändert keine Pflege und belegt keine Ware.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von BeginTrial
    public Result EndTrial(int number){  // ↳ Definiert EndTrial mit Rückgabetyp Result
        if(Diary.Trials is not {} log||log.Runs.Find(t=>t.Number==number&&t.Running) is not {} trial)  // ↳ Meldet die Ablehnung „Der Versuch läuft nicht mehr.“, falls Diary.Trials is not {} log||log.Runs…
            return No("Der Versuch läuft nicht mehr.");  // ↳ Meldet die Ablehnung „Der Versuch läuft nicht mehr.“
        trial.Closed=F.Day;log.Trim();Revision++;  // ↳ Setzt trial.Closed auf F.Day
        return Yes("Beobachtung beendet. Die bisherigen Werte bleiben im Versuchsarchiv.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von EndTrial
    void StudyNight(HashSet<int> stressed){  // ↳ Definiert die Aktion StudyNight
        if(Diary.Trials is not {} log)return;  // ↳ Beendet den Aufruf, falls Diary.Trials is not {} log
        void Record(TrialRow row){  // ↳ Definiert die lokale Funktion Record
            if(row.Harvest!=null||F.Find(row.Id) is not {} t)return;  // ↳ Beendet den Aufruf, falls row.Harvest!=null||F.Find(row.Id) is not…
            row.Nights++;  // ↳ Erhöht row.Nights um eins
            // The growth of this night follows the entry. A stand found ripe here became so in the night before.
            if(row.Ripe<0&&t.Ready)row.Ripe=row.Nights-1;  // ↳ Setzt row.Ripe auf row.Nights-1, falls row.Ripe<0&&t.Ready
            if(!t.Ready){  // ↳ Führt den Zweig aus, wenn !t.Ready
                if(!Game.Wet(t))row.DryDays++;  // ↳ Erhöht row.DryDays um eins, falls !Game.Wet(t)
                else if(stressed.Contains(t.Id))row.StressDays++;  // ↳ Sonst gilt die Bedingung stressed.Contains(t.Id)
            }  // ↳ Ende von Bedingung !t.Ready
            if(F.Weather=="rain"&&!row.Roof)row.RainDays++;  // ↳ Erhöht row.RainDays um eins, falls F.Weather=="rain"&&!row.Roof
            row.Fed|=t.Feed;  // ↳ Aktualisiert row.Fed über |= mit t.Feed
        }  // ↳ Ende von Record
        foreach(var t in log.Runs)if(t.Running){Record(t.A);Record(t.B);}  // ↳ Verarbeitet jedes t aus log.Runs
    }  // ↳ Ende von StudyNight
    void TrialPicking(Lot lot,int exposure,bool fed){  // ↳ Definiert die Aktion TrialPicking
        if(Diary.Trials is not {} log||log.OpenAt(lot.Source) is not {} trial)return;  // ↳ Beendet den Aufruf, falls Diary.Trials is not {} log||log.OpenAt…
        var row=trial.Match(lot.Source)!;  // ↳ Initialisiert row mit trial.Match(lot.Source)!
        if(row.Ripe<0)row.Ripe=row.Nights;  // ↳ Setzt row.Ripe auf row.Nights, falls row.Ripe<0
        row.Harvest=new(F.Day,lot.Id,lot.N,lot.Q,exposure);row.Fed|=fed;  // ↳ Setzt row.Harvest auf eine neue Instanz mit (F.Day,lot.Id,lot.N,lot.Q,exposure)
        if(!trial.Completed)return;  // ↳ Beendet den Aufruf, falls !trial.Completed
        trial.Closed=F.Day;  // ↳ Setzt trial.Closed auf F.Day
        // Reprice both crops at one and the same spot market. No sale, money or reservation.
        decimal Value(TrialYield y)=>Game.Value(trial.Crop,y.Grade,y.Units);  // ↳ Definiert die lokale Funktion Value
        trial.ValueA=Value(trial.A.Harvest!);trial.ValueB=Value(trial.B.Harvest!);  // ↳ Setzt trial.ValueA auf Value(trial.A.Harvest!)
        if(trial.Question==TrialQuestion.Variety)VarietyResult(trial);  // ↳ Ruft VarietyResult mit trial auf, falls trial.Question==TrialQuestion.Variety
        log.Trim();  // ↳ Ruft log.Trim auf
        AddNotice($"Versuch {trial.Number} abgeschlossen · beide Ernten liegen vor.",BulletinKind.Harvest,lot.Source,"trial");  // ↳ Ruft AddNotice auf
    }  // ↳ Ende von TrialPicking
}  // ↳ Ende von Valley
