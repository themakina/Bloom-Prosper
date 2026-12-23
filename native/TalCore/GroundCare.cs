using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    internal static bool GardenWork(string tool)=>tool is "mow" or "prune" or "nurse" or "uproot" or "dandelion" or "wildleaves" or "wildmeal" or "loosen_soil" or "clear_wood" or "soil_probe" or "wildflowers" or "rain_gauge"||WindfallWork(tool);  // ↳ Gemeinsame Prüfung für Pflege, Wildsalat, Wiesenblumen, Bodenarbeiten, Regenmesser und beide Fallobstgänge.

    // Feste Standorte von FL-120 auf eigener freier Wiese, auch während die Rosette nach Pflücken oder Mahd nachwächst.
    public bool DandelionSite(Cell c)=>c.Inside&&(Diary.Nature?.Land?.Dandelions?[c.Index]>0||Wind.Noise(S.Seed,c.X,c.Z,120)<1f/32)&&MeadowAllowed(c)&&MeadowCentre(c);  // ↳ Alte und angeflogene Fundorte, auf angeschnittenen Metern nur mit Wiese in der Mitte (BP-046.03), dort bietet die Standortansicht das Pflücken an, sonst den Blumenschnitt.
    public bool DandelionAt(Cell c)=>DandelionSite(c)&&F.Season!=3&&F.Weather!="snow"&&  // ↳ Im Winter und bei Schneefall ist kein Wildsalat verfügbar.
        FloraAt(c) is {Height:>72,Flowers:>46,Shrubs:<10};  // ↳ Alte Standorte und neu angeflogene Rosetten brauchen dieselbe offene Wiese.

    public bool SeedHeadAt(Cell c)=>c.Inside&&Diary.Nature?.Land?.Dandelions?[c.Index]==2&&DandelionAt(c);  // ↳ Nur sichtbare reife Samenstände sind Pusteblumen.
    public bool FreshLeaves=>Diary.Nature?.Greens?.Day==F.Day;  // ↳ Die eine Portion kann nur am Tag der Ernte verbraucht werden.
    public Site? LeafKitchen=>S.Sites.FirstOrDefault(s=>s is {Kind:"kitchen",Owner:0}&&Stove(s.Id)!=null);  // ↳ Standortvorschlag, weitere eigene Küchen bleiben frei wählbar.
    Result PrepareLeaves(Site? kitchen){  // ↳ Derselbe Zugang gilt vor dem Auftrag und bei Ankunft.
        if(kitchen is not {Kind:"kitchen",Owner:0}||Stove(kitchen.Id)==null)return No("Wähle eine eigene Küche.");  // ↳ Nur eine vorhandene eigene Küche ist geeignet.
        if(!FreshLeaves)return No("Pflücke heute eine Portion Löwenzahn für die Küche.");  // ↳ Keine zweite Verwendung oder Vorrat über Nacht.
        if(S.Body.Hunger<1)return No("Du bist noch satt. Die Blätter halten bis heute Abend.");  // ↳ Kein Verbrauch ohne Hunger.
        return Yes("Eine Portion zubereiten und essen. Bis zu 5 Punkte weniger Hunger.");  // ↳ Derselbe Nährwert wie beim Sofortverzehr.
    }  // ↳ Ende der Prüfung am Herd.
    Result WildSalad(Cell c,bool collect=false){  // ↳ Vor dem Losgehen und vor dem Pflücken gelten dieselben Voraussetzungen.
        if(!DandelionAt(c))return No("Hier wächst gerade kein Löwenzahn. Nach dem Mähen müssen Gras und Blüten nachwachsen.");  // ↳ Ein entfernter Bestand kann nicht erneut geerntet werden.
        if(collect){  // ↳ Für die eigene Küche darf auch eine satte Figur pflücken.
            if(FreshLeaves)return No("Eine Portion wartet schon auf die Zubereitung.");  // ↳ Das Bündel niemals überschreiben.
            if(LeafKitchen==null)return No("Baue zuerst eine eigene Küche.");  // ↳ Keine unbrauchbare Ernte auf einem Hof ohne Herd.
            return Yes("Eine Portion für die Küche. Verdirbt beim Tageswechsel.");  // ↳ Vor dem Pflücken auf die kurze Haltbarkeit hinweisen.
        }  // ↳ Ende der Sammelprüfung.
        if(S.Body.Hunger<1)return No("Du bist noch satt. Lass den Löwenzahn stehen.");  // ↳ Verbraucht keine Blätter ohne Hunger.
        return Yes("Junge Blätter sofort als Wildsalat essen. Bis zu 5 Punkte weniger Hunger.");  // ↳ Die Blätter gelangen nicht ins Warenlager.
    }

    bool ForkSpace(Cell c,Site? site){  // ↳ Der Bodenwert gilt für den ganzen Meter, auch unter einer freien Kontur.
        if(!c.Inside||Land(c)?.Owner!=0||!Map.Free(c))return false;  // ↳ Nur eigene begehbare Böden.
        if(site==null)return MeadowAllowed(c);  // ↳ Keine Eingänge bearbeiten.
        return site is {Kind:"bed",Raised:false,Owner:0}&&site.Has(c)&&!InTrial(site.Id)&&  // ↳ Kein Hochbeet oder laufender Vergleich.
            !S.Sites.Any(s=>s.Id!=site.Id&&(s.Has(c)||s.Entrance&&s.Door==c));  // ↳ Keine fremden Randstücke oder weiteren Zugänge in demselben Bodenmeter.
    }  // ↳ Ende der Bodengrenze.
    public Result CheckLoosening(Cell c){  // ↳ Die Vorschau legt weder Auftrag noch Bodenänderung an.
        if(Player.Jobs.Count!=0||Trip?.Actor==0)return No("Zuerst den laufenden Auftrag abschließen.");  // ↳ Eigenständige Arbeit wie beim Mähen.
        if(!c.Inside)return No("Außerhalb der Region.");  // ↳ Keine ungültige Rasteradresse lesen.
        var site=At(c);  // ↳ Eine Freiform darf am Rand mehrere Bodenmeter berühren.
        if(!ForkSpace(c,site))return No("Nur freie eigene Wiese oder eindeutiger Freilandbeetmeter außerhalb eines Versuchs.");  // ↳ Auch bei unklaren Grenzen sperren.
        if(FloraAt(c).Compaction==0)return No("Hier ist der Boden bereits locker.");  // ↳ Reine Trittspuren rechtfertigen keine Bearbeitung.
        if(InStore("werk.gabel")==0)return No("Kaufe im Fachmarkt eine Grabegabel und hole sie ab.");  // ↳ Eine reine Bestellung stellt kein Arbeitsgerät bereit.
        if(StaffClaim("loosen_soil",site,Player.Jobs) is {} held)return No(held);  // ↳ Keine parallele Pflege desselben Beets.
        if(Map.Find(Player.Next??Player.At,c)==null)return No("Keine Verbindung zu dieser Bodenstelle.");  // ↳ Standort vor der Bestätigung prüfen.
        return Yes("Mit der Grabegabel nur diesen Bodenmeter lockern. Spuren und Verdichtung sinken auf null.");  // ↳ Nachbarn und Pflanzen bleiben bestehen.
    }  // ↳ Ende der Vorschau.
    public Result LoosenSoil(Cell c){  // ↳ Bestätigung wiederholt die aktuelle fachliche Prüfung.
        var check=CheckLoosening(c);if(!check.Ok)return check;  // ↳ Veraltete Karte oder inzwischen belegtes Ziel abweisen.
        Player.Jobs.Add(new("loosen_soil",c,At(c)?.Id??0));  // ↳ Der Auftrag geht zum ausgewählten Meter und reserviert gegebenenfalls das Beet.
        Revision++;return Yes("Grabegabel · Boden lockern vorgemerkt");  // ↳ Noch keine Wirkung vor dem Weg.
    }  // ↳ Ende der Beauftragung.
    public int SincePruning(int id)=>Diary.Nature?.Pruned.GetValueOrDefault(id) is >0 and var day?F.Day-day:-1;  // ↳ SincePruning liefert je nach Diary.Nature?.Pruned… entweder F.Day-day oder -1

    public Result CanTend(string tool,Cell p)  // ↳ Definiert CanTend mit Rückgabetyp Result
    {  // ↳ Beginn von CanTend
        if(!p.Inside||Land(p)?.Owner!=0)return No("Auf dem eigenen Grundstück arbeiten.");  // ↳ Meldet die Ablehnung „Auf dem eigenen Grundstück arbeiten.“, falls !p.Inside||Land(p)?.Owner!=0
        if(tool=="soil_probe")return SoilProbeBlock(p);  // ↳ Bodenmessung nur an einem freien eigenen Beet (BP-103.15).
        if(WindfallWork(tool))return WindfallReady(tool,p);  // ↳ Fallobst am eigenen Obstbaum auflesen oder am Haus sichten.
        if(tool=="wildmeal"){  // ↳ Zubereitung als eigener Weg zu einer gewählten Küche.
            if(Player.Jobs.Count!=0||Trip?.Actor==0)return No("Zuerst den laufenden Auftrag abschließen.");  // ↳ Kein zweiter Verbrauch in derselben Liste.
            var kitchen=At(p);var ready=PrepareLeaves(kitchen);  // ↳ Echte Küche am gewählten Kartenpunkt prüfen.
            return ready.Ok&&Map.Find(Player.Next??Player.At,kitchen!.Door)==null?No("Kein Zugang zur Küche."):ready;  // ↳ Tür statt Gebäudeinnerem ansteuern.
        }  // ↳ Ende der Wegeprüfung.
        if(tool is "dandelion" or "wildleaves"){  // ↳ Vor der Auswahl auch die Erreichbarkeit und laufende Arbeiten prüfen.
            if(Player.Jobs.Count!=0||Trip?.Actor==0)return No("Zuerst den laufenden Auftrag abschließen.");  // ↳ Keine zweite Pflückrunde auf Vorrat.
            var ready=WildSalad(p,tool=="wildleaves");  // ↳ Prüft den aktuellen Bestand und den Hunger ohne eine Änderung.
            return ready.Ok&&Map.Find(Player.Next??Player.At,p)==null?No("Kein Zugang zum Löwenzahn."):ready;  // ↳ Die Figur muss zur Pflanze gelangen können.
        }
        if(tool=="wildflowers"){  // ↳ Wiesenblumen für einen Strauß, BP-035.04 in Wildflowers.cs.
            if(Player.Jobs.Count!=0||Trip?.Actor==0)return No("Zuerst den laufenden Auftrag abschließen.");  // ↳ Wie beim Löwenzahn ein einzelner Gang.
            var cut=Wildflowers(p);  // ↳ Prüft Blüte, Jahreszeit und Lager ohne eine Änderung.
            return cut.Ok&&Map.Find(Player.Next??Player.At,p)==null?No("Kein Zugang zu dieser Stelle der Wiese."):cut;  // ↳ Die Figur muss die Stelle erreichen können.
        }
        if(tool=="mow"){  // ↳ Führt den Zweig aus, wenn tool=="mow"
            if(!MeadowAllowed(p))return No("Wähle eine freie Wiesenfläche abseits der Eingänge.");  // ↳ Meldet die Ablehnung „Wähle eine freie Wiesenfläche abseits der Eingänge.“, falls !MeadowAllowed(p)
            int area=CuttingArea(p).Count();  // ↳ Initialisiert area mit CuttingArea(p).Count()
            return area==0?No("Die Wiese ist schon kurz. Einige Tage nachwachsen lassen."):  // ↳ Liefert je nach area==0 entweder No("Die Wiese ist… oder Yes($"{area} m²…
                Yes($"{area} m² kürzen. Blüten fallen aus, {HayPreview(MowingHay(p,511))}.");  // ↳ Mit Offenstall nennt die Vorschau das Heu für den Heuboden (BP-052.05).
        }  // ↳ Ende von Bedingung tool=="mow"
        var site=At(p);  // ↳ Initialisiert site mit At(p)
        if(site==null||site.Owner!=0)return No("Wähle einen eigenen Baum oder ein bepflanztes Beet.");  // ↳ Meldet die Ablehnung „Wähle einen eigenen Baum oder ein bepflanztes Beet.“, falls site==null||site.Owner!=0
        if(tool=="prune"){  // ↳ Führt den Zweig aus, wenn tool=="prune"
            if(site.Kind!="apple"||Fruit(site.Id) is not {} t)return No("Ein eigener Obstbaum ist erforderlich.");  // ↳ Jede Obstart lässt sich schneiden, darum Obstbaum (bis zum 23.12. „Apfelbaum“).
            if(t.Stage<2)return No("Ab sechs feuchten Wachstumstagen ist die Krone groß genug.");  // ↳ Meldet die Ablehnung „Ab sechs feuchten Wachstumstagen ist die Krone groß genug.“, falls t.Stage<2
            if(t.Fruit>0)return No("Erst alle reifen Früchte pflücken.");  // ↳ Meldet die Ablehnung „Erst alle reifen Früchte pflücken.“, falls t.Fruit>0
            if(SincePruning(t.Id) is >=0 and <6)return No("Sechs Tage zwischen zwei Schnitten abwarten.");  // ↳ Meldet die Ablehnung „Sechs Tage zwischen zwei Schnitten abwarten.“, falls SincePruning(t.Id) is >=0 and <6
            return Yes("Krone lichten. Weniger Schatten und Windschutz bis zum Neuaustrieb.");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung tool=="prune"
        if(tool=="uproot"){  // ↳ Führt den Zweig aus, wenn tool=="uproot"
            if(!site.Grows||F.Find(site.Id) is not {Crop.Length:>0} plant)return No("Auf diesem Beet wächst keine Kultur.");  // ↳ Meldet die Ablehnung „Auf diesem Beet wächst keine Kultur.“, falls !site.Grows||F.Find(site.Id) is not…
            if(Diary.Trials?.OpenAt(site.Id)!=null)return No("Beende zuerst den Beetvergleich.");  // ↳ Meldet die Ablehnung „Beende zuerst den Beetvergleich.“, falls Diary.Trials?.OpenAt(site.Id)!=null
            return Yes($"{plant.Definition.Name} mit Wurzeln entfernen. Keine Ernte oder Saat zurück. Das Beet bleibt.");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung tool=="uproot"
        if(tool!="nurse"||!site.Grows||F.Find(site.Id) is not {Crop.Length:>0} bed)  // ↳ Meldet die Ablehnung „Ein bepflanztes Beet ist erforderlich.“, falls tool!="nurse"||!site.Grows||F.Find(site…
            return No("Ein bepflanztes Beet ist erforderlich.");  // ↳ Meldet die Ablehnung „Ein bepflanztes Beet ist erforderlich.“
        if(History(bed) is not {} r||r.Infection+r.Insects+r.Stress<1)  // ↳ Meldet die Ablehnung „Keine Belastung oder befallenen Blätter gefunden.“, falls History(bed) is not {} r||r.Infection+r…
            return No("Keine Belastung oder befallenen Blätter gefunden.");  // ↳ Meldet die Ablehnung „Keine Belastung oder befallenen Blätter gefunden.“
        return Yes("Schädlinge ablesen und befallene Triebe entfernen. Alte Schäden bleiben sichtbar.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von CanTend

    // Verbleib des Schnittguts in der Vorschau eines Halts: ohne Offenstall wie bisher Humus, sonst Heu oder der Grund dagegen.
    string HayPreview(int grams)=>S.Pasture==null||grams<=0?"Schnittgut wird zu Humus":  // ↳ Höfe ohne Offenstall behalten den alten Satz.
        HayFromCut(grams) is var hay&&hay>0?$"etwa {Pasture.Weight(hay)} Heu für den Heuboden"+(hay<grams?", der Rest wird zu Humus":""):  // ↳ Heu mit Menge, Überschuss als Humus.
        !HayWeather?"bei nassem Wetter wird das Schnittgut zu Humus":"der Heuboden ist voll, das Schnittgut wird zu Humus";  // ↳ Grund, warum kein Heu entsteht.

    // A bit represents one square metre within arm's reach. Zero is reserved
    // for the original single mowing job from the vegetation inspector.
    static int CutSlot(Cell goal,Cell point)=>(point.Z-goal.Z+1)*3+point.X-goal.X+1;  // ↳ Nummer 0 bis 8 des Feldes in Armreichweite, zeilenweise von Nordwest.
    static int CutBit(Cell goal,Cell point)=>1<<CutSlot(goal,point);  // ↳ Das Bit dieses Feldes in der Schnittmaske.
    // Anteil eines Feldes in Hundertsteln (= gemalte Zehntelmeter). Ohne Eintrag gilt der ganze Meter wie in älteren Spielständen.
    public static int MowingPart(TaskOrder task,int slot)=>(int)(task.Share>>(7*slot)&127) is var part&&part!=0?part:100;  // ↳ Liest die sieben Bit des Feldes, 0 steht für den vollen Meter.
    public static int MowingPixels(TaskOrder task){  // ↳ Zählt die noch zu mähende Fläche eines Halts in Zehntelmetern.
        int pixels=0;  // ↳ Beginnt ohne Fläche.
        for(int i=0;i<9;i++)if((task.Cut&(1<<i))!=0)pixels+=MowingPart(task,i);  // ↳ Nur markierte Felder tragen bei, ein ganzer Meter zählt 100.
        return pixels;  // ↳ 100 Pixel ergeben einen Quadratmeter.
    }  // ↳ Ende der Flächenzählung.
    static readonly System.Globalization.CultureInfo Metres=System.Globalization.CultureInfo.GetCultureInfo("de-DE");  // ↳ Schreibt Flächen unabhängig von der Rechnersprache mit Komma.
    public static string MownArea(int pixels)=>(pixels/100m).ToString("0.00",Metres)+" m²";  // ↳ Zeigt die gemalte Fläche auf den Hundertstel Quadratmeter genau, etwa „7,09 m²“.
    static bool ValidShare(TaskOrder task){  // ↳ Prüft gespeicherte Teilflächen eines Mähhalts.
        if(task.Share<0)return false;  // ↳ Das oberste Bit gehört zu keinem Feld.
        for(int i=0;i<9;i++){  // ↳ Neun Felder zu je sieben Bit.
            long part=task.Share>>(7*i)&127;  // ↳ Anteil des Feldes in Hundertsteln.
            if(part>=100||part!=0&&(task.Cut&(1<<i))==0)return false;  // ↳ Höchstens 99 Hundertstel und nur bei einem markierten Feld.
        }  // ↳ Ende der Felder.
        return true;  // ↳ Alle Anteile passen zur Schnittmaske.
    }  // ↳ Ende der Anteilsprüfung.
    public static IEnumerable<Cell> MowingSquares(TaskOrder task){  // ↳ Definiert MowingSquares mit Rückgabetyp IEnumerable<Cell>
        if(task.Tool!="mow")yield break;  // ↳ Beendet die Folge, falls task.Tool!="mow"
        for(int i=0;i<9;i++)if((task.Cut&(1<<i))!=0)  // ↳ Wiederholt den Schritt, solange i<9
            yield return task.Goal.Offset(i%3-1,i/3-1);  // ↳ Gibt task.Goal.Offset(i%3-1,i/3-1) als nächsten Wert aus
    }  // ↳ Ende von MowingSquares

    public IEnumerable<Cell> Lawn(Cell start,Cell end){  // ↳ Definiert Lawn mit Rückgabetyp IEnumerable<Cell>
        if(!start.Inside||!end.Inside)yield break;  // ↳ Beendet die Folge, falls !start.Inside||!end.Inside
        int dx=end.X<start.X?-1:1,dz=end.Z<start.Z?-1:1;  // ↳ Legt dx, dz vom Typ int an
        for(int z=0;z<=Math.Abs(end.Z-start.Z);z++)  // ↳ Wiederholt den Schritt, solange z<=Math.Abs(end.Z-start.Z)
            for(int x=0;x<=Math.Abs(end.X-start.X);x++){  // ↳ Wiederholt den Schritt, solange x<=Math.Abs(end.X-start.X)
                var cell=start.Offset(x*dx,z*dz);  // ↳ Initialisiert cell mit start.Offset(x*dx,z*dz)
                if(MeadowAllowed(cell)&&FloraAt(cell).Cuttable)yield return cell;  // ↳ Gibt cell als nächsten Wert aus, falls MeadowAllowed(cell)&&FloraAt(cell)…
            }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Lawn

    Result MowLawn(Cell start,Cell end){  // ↳ Definiert MowLawn mit Rückgabetyp Result
        return MowMarked(Lawn(start,end).ToArray(),start,end);  // ↳ Liefert MowMarked(Lawn(start,end).ToArray(),start…
    }  // ↳ Ende von MowLawn

    public Result MowBrush(IEnumerable<Cell> cells,bool margin=false)  // ↳ Definiert die Aktion MowBrush.
        =>BrushPlan(cells,margin,true,out _,out _);  // ↳ Erteilt den Mähauftrag nach erneuter Prüfung.

    public Result InspectMowing(IEnumerable<Cell> cells,bool margin,out List<Cell> cut,out List<Cell> spared)  // ↳ Definiert die Aktion InspectMowing.
        =>BrushPlan(cells,margin,false,out cut,out spared);  // ↳ Ermittelt Schnitt und Blühsaum ohne Arbeitsauftrag.

    // Der runde Mähpinsel übergibt Zehntelmeter (FieldBrush.LawnTrail). Ein Wiesenmeter wird nur zu dem Anteil
    // gemäht, den die Spur tatsächlich überstreicht. Vorschau und Auftrag zählen dieselben Pixel (BP-046.03).
    public Result MowStroke(IEnumerable<Cell> pixels,bool margin=false)  // ↳ Erteilt den Mähauftrag für eine runde Pinselspur.
        =>StrokePlan(pixels,margin,true,out _,out _,out _);  // ↳ Prüft die Spur vor dem Auftrag erneut.
    public Result InspectStroke(IEnumerable<Cell> pixels,bool margin,out List<Cell> cut,out List<Cell> spared,out int covered)  // ↳ Vorschau der runden Spur ohne Änderung am Hof.
        =>StrokePlan(pixels,margin,false,out cut,out spared,out covered);  // ↳ covered zählt die gemähten Zehntelmeter, 100 ergeben einen Quadratmeter.
    internal const string TooLarge="Höchstens 1.024 m² pro Entwurf. Teile die Fläche auf.";  // ↳ Gemeinsame Grenze aller runden Wiesenspuren.
    // Zählt die Zehntelmeter einer Spur je Wiesenmeter, jedes Pixel einmal, auch wenn sich Striche kreuzen. false bei mehr als 1.024 m².
    internal static bool PixelShares(IEnumerable<Cell> pixels,out Dictionary<Cell,int> shares){  // ↳ Mähen, Abtragen und Ansaat teilen dieselbe Zählung (BP-046.03, BP-035.05).
        shares=[];HashSet<Cell> seen=[];  // ↳ Höchstens 100 Pixel je Meter.
        foreach(var p in pixels){  // ↳ Liest die gesamte Spur.
            if(!FieldBrush.FineInside(p)||!seen.Add(p))continue;  // ↳ Punkte außerhalb der Karte und doppelte Pixel zählen nicht.
            if(seen.Count>FieldBrush.LawnLimit)return false;  // ↳ Bricht vor dem Zählen einer übergroßen Spur ab.
            var metre=FieldBrush.Metre(p);shares[metre]=shares.GetValueOrDefault(metre)+1;  // ↳ Ordnet das Pixel seinem Wiesenmeter zu.
        }  // ↳ Ende der Spur.
        return true;  // ↳ Die Spur passt in einen Entwurf.
    }  // ↳ Ende der Zählung.
    Result StrokePlan(IEnumerable<Cell> pixels,bool margin,bool apply,out List<Cell> cut,out List<Cell> spared,out int covered){  // ↳ Fasst die Pixel je Wiesenmeter zusammen.
        cut=[];spared=[];covered=0;  // ↳ Ohne gültige Spur bleibt die Vorschau leer.
        if(!PixelShares(pixels,out var shares))return No(TooLarge);  // ↳ Begrenzt Speicher und Prüfaufwand eines Entwurfs.
        var order=shares.Keys.OrderBy(c=>c.Z).ThenBy(c=>c.X).ToArray();  // ↳ Dieselbe Spur ergibt unabhängig von der Malrichtung dieselben Halte.
        var result=BrushPlan(order,margin,apply,out cut,out spared,shares);  // ↳ Beetsaum, hohes Gras und Erreichbarkeit gelten wie beim Meterpinsel.
        covered=cut.Sum(c=>shares[c]);  // ↳ Nur die tatsächlich gemähten Teile zählen, nicht der Blühsaum.
        return result;  // ↳ Meldet Fläche und Halte oder den Sperrgrund.
    }  // ↳ Ende der runden Spur.

    Result BrushPlan(IEnumerable<Cell> cells,bool margin,bool apply,out List<Cell> cut,out List<Cell> spared,IReadOnlyDictionary<Cell,int>? shares=null){  // ↳ Wählt die tatsächlich mähbaren Felder und lässt auf Wunsch einen Saum stehen.
        cut=[];spared=[];  // ↳ Setzt cut auf [];spared=[];
        HashSet<Cell> beds=[];  // ↳ Vermerkt die von eigenen Beeten belegten Zellen.
        if(margin)beds.UnionWith(S.Sites.Where(s=>s.Kind=="bed"&&s.Owner==0).SelectMany(s=>s.Cells()));  // ↳ Prüft die Bedingung (margin)beds.UnionWith(S.Sites.Where(s=>s.Kind==…
        bool BesideBed(Cell c){  // ↳ Prüft den einen Meter breiten Saum einschließlich der Ecken.
            for(int z=-1;z<=1;z++)  // ↳ Steuert die Schleife mit int z=-1;z<=1;z++)
                for(int x=-1;x<=1;x++)  // ↳ Steuert die Schleife mit int x=-1;x<=1;x++)
                    if(beds.Contains(c.Offset(x,z)))return true;  // ↳ Prüft die Bedingung (beds.Contains(c.Offset(x,z)))return true;
            return false;  // ↳ Liefert false
        }  // ↳ Ende von BesideBed
        foreach(var c in cells.Distinct()){  // ↳ Steuert die Schleife mit var c in cells.Distinct())
            if(!MeadowAllowed(c)||!FloraAt(c).Cuttable)continue;  // ↳ Prüft die Bedingung (!MeadowAllowed(c)||!FloraAt(c).Cuttable)continu…
            if(margin&&BesideBed(c))spared.Add(c);  // ↳ Prüft die Bedingung (margin&&BesideBed(c))spared.Add(c);
            else cut.Add(c);  // ↳ Verarbeitet den übrigen Fall.
        }  // ↳ Ende von BesideBed
        if(cut.Count==0)return No(spared.Count>0?"Alles am Beetrand. Weiter außen malen oder Blühsaum ausschalten.":"Markiere hohes Gras auf deiner Wiese.");  // ↳ Prüft die Bedingung (cut.Count==0)return No(spared.Count>0?"Alles…
        return MowMarked(cut.ToArray(),new(cut.Min(p=>p.X),cut.Min(p=>p.Z)),new(cut.Max(p=>p.X),cut.Max(p=>p.Z)),apply,shares);  // ↳ Gibt die Anteile der runden Spur an die Halte weiter.
    }  // ↳ Ende von BesideBed

    Result MowMarked(Cell[] squares,Cell start,Cell end,bool apply=true,IReadOnlyDictionary<Cell,int>? shares=null){  // ↳ Ermittelt Halte und Erreichbarkeit für Vorschau und Ausführung.
        if(Busy||Trip?.Actor==0)return No("Zuerst den laufenden Auftrag abschließen.");  // ↳ Meldet die Ablehnung „Zuerst den laufenden Auftrag abschließen.“, falls Busy||Trip?.Actor==0
        if(squares.Length==0)return No("Wähle hohes Gras auf der eigenen freien Wiese.");  // ↳ Meldet die Ablehnung „Wähle hohes Gras auf der eigenen freien Wiese.“, falls squares.Length==0
        int dx=end.X<start.X?-1:1,dz=end.Z<start.Z?-1:1;  // ↳ Legt dx, dz vom Typ int an
        var blocks=squares.GroupBy(p=>(X:Math.Abs(p.X-start.X)/3,Z:Math.Abs(p.Z-start.Z)/3))  // ↳ Initialisiert blocks mit squares.GroupBy(p=>(X:Math.Abs(p.X-start.X…
            .OrderBy(b=>b.Key.Z).ThenBy(b=>b.Key.X*(b.Key.Z%2==0?1:-1));  // ↳ Ergänzt die Argumente von squares.GroupBy(p=>(X:Math…
        var pending=new List<TaskOrder>();  // ↳ Initialisiert pending mit ein neues Objekt vom Typ List<TaskOrder>
        var at=Player.Next??Player.At;  // ↳ Initialisiert at mit Player.Next oder ersatzweise Player.At
        foreach(var block in blocks){  // ↳ Verarbeitet jedes block aus blocks
            var centre=start.Offset((block.Key.X*3+1)*dx,(block.Key.Z*3+1)*dz);  // ↳ Initialisiert centre mit start.Offset((block.Key.X*3+1)*dx,(block…
            var uncut=block.ToList();  // ↳ Initialisiert uncut mit eine Liste aus block
            while(uncut.Count>0){  // ↳ Wiederholt den Block, solange uncut.Count>0
                // If the centre is a bed, a gate, or outside the parcel, work
                // from the closest selected lawn square and split the pass.
                var goal=uncut.MinBy(p=>Math.Abs(p.X-centre.X)+Math.Abs(p.Z-centre.Z));  // ↳ Initialisiert goal mit uncut.MinBy(p=>Math.Abs(p.X-centre.X)+Math…
                if(!Map.Free(goal)||Map.Find(at,goal)==null)return No("Ein Teil der Wiese ist nicht erreichbar.");  // ↳ Meldet die Ablehnung „Ein Teil der Wiese ist nicht erreichbar.“, falls !Map.Free(goal)||Map.Find(at,goal)==null
                int mask=0;long share=0;  // ↳ Schnittmaske und Teilflächen dieses Halts.
                for(int i=uncut.Count-1;i>=0;i--){  // ↳ Wiederholt den Schritt, solange i>=0
                    var p=uncut[i];  // ↳ Initialisiert p mit uncut[i]
                    if(Math.Abs(p.X-goal.X)>1||Math.Abs(p.Z-goal.Z)>1)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Math.Abs(p.X-goal.X)>1||Math.Abs(p…
                    mask|=CutBit(goal,p);  // ↳ Aktualisiert mask über |= mit CutBit(goal,p)
                    if(shares!=null&&shares[p]<100)share|=(long)shares[p]<<7*CutSlot(goal,p);  // ↳ Ein angeschnittener Meter merkt seinen Anteil, ein ganz überstrichener bleibt 0.
                    uncut.RemoveAt(i);  // ↳ Ruft uncut.RemoveAt mit i auf
                }  // ↳ Ende von Zählschleife
                pending.Add(new TaskOrder("mow",goal){Cut=mask,Share=share});  // ↳ Der Halt mäht genau die markierten Felder zu ihrem Anteil.
                if(pending.Count>WorkLimit)return No("Mehr als 128 Mähstopps. Wähle eine kleinere Fläche.");  // ↳ Meldet die Ablehnung „Mehr als 128 Mähstopps. Wähle eine kleinere Fläche.“, falls pending.Count>WorkLimit
                at=goal;  // ↳ Setzt at auf goal
            }  // ↳ Ende von while-Schleife
        }  // ↳ Ende von Schleife über blocks
        string area=shares==null?$"{squares.Length} m²":MownArea(squares.Sum(p=>shares[p]));  // ↳ Die runde Spur nennt die tatsächlich überstrichene Fläche, Rechteck und Meterauswahl ganze Meter.
        int hay=S.Pasture==null?0:HayFromCut(pending.Sum(t=>MowingHay(t.Goal,t.Cut,t.Share)));  // ↳ Heu aller Halte bei heutigem Wetter und freiem Heuboden (BP-052.05).
        if(!apply)return Yes($"{area} · {pending.Count} "+(pending.Count==1?"Halt":"Halte")+(hay>0?$" · etwa {Pasture.Weight(hay)} Heu":""));  // ↳ Die Vorschau endet vor der ersten Änderung am Hof.
        Player.Jobs.AddRange(pending);  // ↳ Ruft Player.Jobs.AddRange mit pending auf
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Rasen mähen   ·   {area}   ·   "+(hay>0?$"etwa {Pasture.Weight(hay)} Heu für den Heuboden.":"Schnittgut bleibt als Mulch liegen."));  // ↳ Meldet dieselbe Fläche wie die Vorschau und das erwartete Heu.
    }  // ↳ Ende von MowMarked

    internal bool ValidMowing(IReadOnlyList<TaskOrder> jobs){  // ↳ Definiert ValidMowing mit Rückgabetyp bool
        if(jobs.Count>WorkLimit)return false;  // ↳ Liefert false, falls jobs.Count>WorkLimit
        HashSet<Cell> marked=[];  // ↳ Initialisiert marked mit []
        foreach(var task in jobs){  // ↳ Verarbeitet jedes task aus jobs
            if(task.Cut is <1 or >511||(task.Cut&16)==0||!ValidShare(task)||  // ↳ Lehnt fremde Masken und Teilflächen ohne markiertes Feld ab.
               task!=new TaskOrder("mow",task.Goal){Cut=task.Cut,Share=task.Share}||  // ↳ Außer Maske und Anteilen keine weiteren Angaben im Mähauftrag.
               !MeadowAllowed(task.Goal)||!Map.Free(task.Goal))return false;  // ↳ Ergänzt die Bedingung task.Cut is <1 or >511||(task.Cut&16)==0||…
            foreach(var p in MowingSquares(task))if(!marked.Add(p)||!MeadowAllowed(p))return false;  // ↳ Verarbeitet jedes p aus MowingSquares(task)
        }  // ↳ Ende von Schleife über jobs
        return true;  // ↳ Liefert true
    }  // ↳ Ende von ValidMowing

    internal bool ValidGardenWork(TaskOrder j)  // ↳ Definiert ValidGardenWork mit Rückgabetyp bool
    {  // ↳ Beginn von ValidGardenWork
        if(j.Tool=="clear_wood")return ValidWildWood(j);  // ↳ Säge, Auftrag und Stamm am gespeicherten Standort prüfen.
        if(j.Tool=="loosen_soil"){  // ↳ Auch nach einem Tageswechsel darf eine inzwischen lockere Stelle noch als Wegziel bestehen.
            if(!j.Goal.Inside)return false;  // ↳ Keine manipulierte Koordinate an die Geometrie geben.
            var site=At(j.Goal);  // ↳ Das aktuelle Beet muss weiterhin zum Auftrag gehören.
            return InStore("werk.gabel")>0&&j==new TaskOrder("loosen_soil",j.Goal,site?.Id??0)&&ForkSpace(j.Goal,site)&&  // ↳ Keine fremde Zielnummer, Menge oder Nutzlast.
                (site==null||AssignedWorker(site.Id)==null);  // ↳ Auch nach Laden bleibt das Ziel in einer Hand.
        }  // ↳ Ende der Prüfung des Bodenauftrags.
        if(j.Tool=="wildmeal")return By(j.Id) is {} kitchen&&j==new TaskOrder("wildmeal",kitchen.Door,kitchen.Id)&&PrepareLeaves(kitchen).Ok;  // ↳ Keine fremde Tür oder Mahlzeit ohne Bündel.
        if(j.Tool is "dandelion" or "wildleaves")return j==new TaskOrder(j.Tool,j.Goal)&&WildSalad(j.Goal,j.Tool=="wildleaves").Ok&&Map.Free(j.Goal);  // ↳ Nur ein reiner Pflückauftrag an einer vorhandenen Pflanze ist gültig.
        if(j.Tool=="soil_probe")return By(j.Id) is {} probe&&ValidSoilProbe(j,probe);  // ↳ Messung nur an einem weiterhin freien eigenen Beet.
        if(j.Tool=="wildflowers")return j==new TaskOrder("wildflowers",j.Goal)&&Wildflowers(j.Goal).Ok&&Map.Free(j.Goal);  // ↳ Ein reiner Schnittauftrag an einer blühenden Stelle.
        if(j.Tool=="rain_gauge")return ValidGaugeReading(j);  // ↳ Ablesen nur, solange der Regenmesser am Platz des Auftrags steht (BP-103.14).
        if(j.Tool=="mow")return j==new TaskOrder("mow",j.Goal)&&j.Goal.Inside&&Land(j.Goal)?.Owner==0&&Map.Free(j.Goal);  // ↳ Liefert j==new TaskOrder("mow",j.Goal)&&j.Goal…, falls j.Tool=="mow"
        if(By(j.Id) is not {Owner:0} b)return false;  // ↳ Liefert false, falls By(j.Id) is not {Owner:0} b
        if(j.Tool=="uproot")return b.Grows&&F.Find(j.Id) is {Crop.Length:>0} plant&&  // ↳ Liefert b.Grows&&F.Find(j.Id) is {Crop.Length:>0}…, falls j.Tool=="uproot"
            j==new TaskOrder("uproot",b.Door,b.Id,plant.Crop);  // ↳ Verknüpft die Teilausdrücke mit ==
        if(j!=new TaskOrder(j.Tool,b.Door,b.Id))return false;  // ↳ Liefert false, falls j!=new TaskOrder(j.Tool,b.Door,b.Id)
        if(WindfallWork(j.Tool))return WindfallTarget(j,b);  // ↳ Auflesen am Obstbaum, Sichten am Haus.
        return j.Tool=="nurse"?b.Grows:j.Tool=="prune"&&b.Kind=="apple";  // ↳ Liefert je nach j.Tool=="nurse" entweder b.Grows oder j.Tool=="prune"&&…
    }  // ↳ Ende von ValidGardenWork

    static (int Infection,int Insects,int Stress,int Vigor) AfterNursing(PlantHistory r)=>  // ↳ Vorschau und Ausführung verwenden dieselben Grenzen für eine Pflege.
        (Math.Max(0,r.Infection-54),Math.Max(0,r.Insects-63),Math.Max(0,r.Stress-13),Math.Min(100-r.Scar/3,r.Vigor+6));  // ↳ Narben begrenzen die Erholung weiterhin.
    string NursingEffect(Site site,Tile bed){  // ↳ Nennt die Wirkung einer einzelnen Behandlung am ausgewählten Standort.
        var history=History(bed)!;var after=AfterNursing(history);  // ↳ Der Auftrag wurde bereits auf vorhandene Belastung geprüft.
        var sample=BedFindings(bed);  // ↳ Dieselben Bodenwerte und Regeln wie im Pflanzenrat trennen Trockenheit und Staunässe.
        string water=sample.Causes.HasFlag(Injury.WetRoots)?"Staunässe, nicht gießen":sample.Causes.HasFlag(Injury.Drought)?"Trockenheit, Gießen prüfen":"Bodenfeuchte";  // ↳ Die Pflege selbst verändert die Wasserversorgung nicht.
        string scope=site.Form?.Slice!=null?$"Nur #{site.Id}, Nachbarn unverändert. ":$"#{site.Id} · ";  // ↳ Der Umriss des gesamten Beets darf keine Mitbehandlung nahelegen.
        string change=string.Join(", ",new[]{history.Insects>0?$"Insekten {history.Insects} → {after.Insects}":null,  // ↳ Führt ausschließlich vorhandene Belastungen auf.
            history.Infection>0?$"Infektion {history.Infection} → {after.Infection}":null,history.Stress>0?$"Stress {history.Stress} → {after.Stress}":null}.Where(x=>x!=null));  // ↳ Der verbleibende Befall wird auch bei einer Teilwirkung ausgewiesen.
        return $"{scope}{water} ({sample.Water} %). {change}. Narben bleiben. 0 l · 0 €";  // ↳ Keine Bewässerung oder zusätzliche Ausgabe durch die Behandlung.
    }  // ↳ Ende der Wirkungsvorschau.

    Result FinishGardenWork(TaskOrder j)  // ↳ Definiert FinishGardenWork mit Rückgabetyp Result
    {  // ↳ Beginn von FinishGardenWork
        if(j.Tool=="soil_probe")return FinishSoilProbe(j);  // ↳ Misst bei Ankunft, das Beet wird dort erneut geprüft.
        if(j.Tool=="rain_gauge")return FinishRainGauge(j);  // ↳ Liest bei Ankunft ab und leert den Becher.
        if(WindfallWork(j.Tool))return FinishWindfall(j);  // ↳ Fallobst prüft und bucht selbst.
        if(j.Tool=="clear_wood")return FinishWildWood(j);  // ↳ Reisig erst nach vollendeter Arbeit gutschreiben.
        if(j.Tool=="loosen_soil"){  // ↳ Erst bei Abschluss die ausgewählte Zelle verändern.
            if(!ValidGardenWork(j)||FloraAt(j.Goal).Compaction==0)return No("Diese Stelle kann nicht mehr gelockert werden.");  // ↳ Keine zweite Wirkung.
            var ground=LandMemory();int i=j.Goal.Index;  // ↳ Oberfläche und Verdichtung gehören demselben Bodenraster an.
            ground.Compaction[i]=ground.Tracks[i]=0;  // ↳ Keine zusätzlichen Nährstoffe, Ernte oder Bewässerung.
            GroundRevision++;CoverRevision++;  // ↳ Raster und sichtbaren Bewuchs gemeinsam auffrischen.
            return Yes("Ein Bodenmeter mit der Grabegabel gelockert.");  // ↳ Nur die tatsächliche Arbeit melden.
        }  // ↳ Ende der Lockerung.
        if(j.Tool=="wildmeal"){  // ↳ Erst beim tatsächlichen Abschluss wird das Bündel verwendet.
            if(!ValidGardenWork(j))return No("Keine frischen Blätter oder keine passende Küche mehr.");  // ↳ Auch nach Abbruch oder Verlegung niemals unberechtigt essen.
            Diary.Nature!.Greens=null;  // ↳ Die einzige Portion vollständig verbrauchen.
            S.Body=S.Body with{Hunger=Math.Max(0,S.Body.Hunger-5)};  // ↳ Gleichwertig zum Essen auf der Wiese.
            return Yes("Wildsalat in der Küche zubereitet und gegessen.");  // ↳ Kein verkäuflicher Artikel oder bezahltes Essen.
        }  // ↳ Ende der Zubereitung.
        if(j.Tool is "dandelion" or "wildleaves"){  // ↳ Bei Ankunft kann sich der Bestand seit der Vorschau geändert haben.
            var ready=WildSalad(j.Goal,j.Tool=="wildleaves");if(!ready.Ok)return ready;  // ↳ Erst nach erneuter Prüfung wird die Pflanze genutzt.
            if(LandMemory().Dandelions is {} stages)stages[j.Goal.Index]=0;  // ↳ Pflücken verhindert den nächsten Samenflug.
            LandMemory().Flowers[j.Goal.Index]=9;  // ↳ Die Rosette treibt wie nach der Mahd neu aus. Gras und Nachbarpflanzen bleiben stehen.
            GroundRevision++;CoverRevision++;  // ↳ Auch bei unverändertem Bodenbelag die sichtbaren Blüten erneuern.
            if(j.Tool=="wildleaves"){  // ↳ Sofort essen und mitnehmen schließen einander aus.
                EnvironmentBook().Greens=new(j.Goal,F.Day);  // ↳ Genau ein heute geerntetes Bündel.
                return Yes("1 Portion Blätter bis Tagesende. Wähle unter Vegetation → Standort deine Küche.");  // ↳ Den Weg zur Verwendung direkt nennen.
            }  // ↳ Ende des Sammelns.
            S.Body=S.Body with{Hunger=Math.Max(0,S.Body.Hunger-5)};  // ↳ Der kleine Salat sättigt weniger als eine Mahlzeit.
            return Yes("Löwenzahn gepflückt und die jungen Blätter als Wildsalat gegessen.");  // ↳ Meldet die tatsächliche Nutzung erst nach der Ernte.
        }
        if(j.Tool=="wildflowers")return CutWildflowers(j.Goal);  // ↳ Prüft bei Ankunft erneut und schneidet dann.
        var at=j.Tool=="mow"?j.Goal:By(j.Id)?.At??j.Goal;  // ↳ Initialisiert at mit je nach j.Tool=="mow" entweder j.Goal oder By(j.Id)?.At??j…
        var check=CanTend(j.Tool,at);  // ↳ Initialisiert check mit CanTend(j.Tool,at)
        if(!check.Ok)return check;  // ↳ Liefert check, falls !check.Ok
        if(j.Tool=="mow")return j.Cut==0?CutGrass(at):CutSelection(at,j.Cut,j.Share);  // ↳ Der Halt mäht jedes markierte Feld zu seinem gespeicherten Anteil.
        if(j.Tool=="prune"){  // ↳ Führt den Zweig aus, wenn j.Tool=="prune"
            EnvironmentBook().Pruned[j.Id]=F.Day;  // ↳ Setzt EnvironmentBook().Pruned[j.Id] auf F.Day
            climate=null;  // ↳ Setzt climate auf null
            return Yes($"{FruitOf(By(j.Id)?.Cultivar).Tree} ausgelichtet · die Krone treibt nach.");  // ↳ Nennt den Baum nach seiner Frucht, etwa „Kirschbaum ausgelichtet“, bis zum 23.12. immer „Apfelbaum“.
        }  // ↳ Ende von Bedingung j.Tool=="prune"
        if(j.Tool=="uproot"){  // ↳ Führt den Zweig aus, wenn j.Tool=="uproot"
            var t=F.Find(j.Id)!;  // ↳ Initialisiert t mit F.Find(j.Id)!
            if(t.Crop!=j.K)return No("Die Kultur hat sich geändert.");  // ↳ Meldet die Ablehnung „Die Kultur hat sich geändert.“, falls t.Crop!=j.K
            var name=t.Definition.Name;  // ↳ Initialisiert name mit t.Definition.Name
            var claim=ClaimFor(t,true);  // ↳ Nach einer Teilernte bleibt der Anspruch für die schon gepflückten Stück bestehen (Codeprüfung vom 20.12.).
            ClearPlant(t);  // ↳ Ruft ClearPlant mit t auf
            Stubble(t);  // ↳ Ruft Stubble mit t auf
            climate=null;  // ↳ Setzt climate auf null
            string refund=claim!=null?SettleClaim(claim):"";  // ↳ Bucht die Erstattung über denselben Weg wie die letzte Pflückung, einmal je Kulturrunde.
            return Yes($"{name} entfernt. Das Beet ist frei für die Aussaat."+(refund!=""?"  ·  "+refund:""));  // ↳ Nennt die Erstattung wie bei der Ernte hinter der Meldung.
        }  // ↳ Ende von Bedingung j.Tool=="uproot"
        var r=History(F.Find(j.Id)!)!;  // ↳ Initialisiert r mit History(F.Find(j.Id)!)!
        r.Record(new(F.Day,"nurse"));  // ↳ Ruft r.Record mit new(F.Day,"nurse") auf
        (r.Infection,r.Insects,r.Stress,r.Vigor)=AfterNursing(r);  // ↳ Verwendet die Vorschauwerte mit dem Zustand bei Arbeitsende.
        return Yes("Pflanze gepflegt · bei anhaltender Nässe und Enge ist neuer Befall möglich.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von FinishGardenWork
}  // ↳ Ende von Valley
