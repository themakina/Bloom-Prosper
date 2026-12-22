using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Grasnarbe abtragen und Rasen ansäen (BP-035.05, 035.18, 035.52, 035.53). Die Wiese bleibt das Raster aus
// Succession.cs. GroundCover.Sward merkt je Meter: 0 Wiese, 1 kahl, ab 2 die gesäte Mischung. Ein Meter, den der runde
// Pinsel nur anschneidet, steht in GroundCover.SwardParts mit denselben Werten je Zehntelmeter (BP-046.03). Sein Eintrag in
// Sward nennt dann die Art des Wiesenteils: 0 Wiese oder die Mischung eines geschlossenen Rasens.
public sealed record LawnMix(string Key,string Name,string Species,decimal Price,int Rate,float Shade,int Wear);  // ↳ Preis je m², Keimzuwachs je feuchter Nacht, Schattenempfindlichkeit und Trittgrenze.

// Ein angeschnittener Meter: Codes nennt je Zehntelmeter 0 Wiesenteil, 1 kahle Erde oder ab 2 junge Saat dieser Mischung,
// Heights die Keimhöhe jedes gesäten Zehntelmeters. Der Wiesenteil nutzt Höhe, Blüten und Gehölz des Meters aus dem Raster.
public sealed record SwardPart(int Field,byte[] Codes,byte[] Heights);  // ↳ Meterindex und je 100 Werte, zeilenweise von Nordwesten.

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int BareSward=1,ClosedSward=96,OpenSward=48;  // ↳ Kahl, geschlossene Narbe und ab welcher Höhe junge Halme die Erde decken.
    public const float DarkSward=.85f;  // ↳ Ab diesem Schattenanteil keimt keine Rasensaat, die Ansaat lässt den Meter aus.
    const int FinePixels=FieldBrush.FineScale*FieldBrush.FineScale;  // ↳ Zehntelmeter je Meter.
    public static readonly LawnMix[] LawnMixes=[  // ↳ Zwei Mischungen aus dem Fachhandel, Reihenfolge bestimmt den gespeicherten Wert.
        new("spiel","Spielrasen","Deutsches Weidelgras und Wiesenrispe (Lolium perenne, Poa pratensis)",.30m,14,1f,150),  // ↳ Keimt in der Sonne schnell und verträgt viel Tritt.
        new("schatten","Schattenrasen","Rotschwingel und Lägerrispe (Festuca rubra, Poa supina)",.45m,10,.4f,103)];  // ↳ Wächst langsamer, verliert im Halbschatten aber wenig.
    public static LawnMix? LawnMixFor(string key)=>LawnMixes.FirstOrDefault(m=>m.Key==key);  // ↳ Unbekannte Schlüssel liefern keine Mischung.

    public int SwardAt(Cell c)=>c.Inside&&Diary.Nature?.Land?.Sward is {} s?s[c.Index]:0;  // ↳ Ohne angelegte Narbenkarte ist jeder Meter natürliche Wiese, ein Teilmeter zählt hier als Wiese.
    public int SwardPixelAt(Cell pixel)=>SwardPartAt(FieldBrush.Metre(pixel)) is {} part&&part.Codes[Local(pixel)]!=0?part.Codes[Local(pixel)]:SwardAt(FieldBrush.Metre(pixel));  // ↳ Narbe eines Zehntelmeters, im Wiesenteil die Art des Meters.
    public SwardPart? SwardPartAt(Cell c){  // ↳ Angeschnittener Meter oder null, auch für Bild und Proben.
        if(!c.Inside||Diary.Nature?.Land?.SwardParts is not {} parts)return null;  // ↳ Ohne Teilmeter gibt es nichts zu suchen.
        int low=0,high=parts.Count-1,i=c.Index;  // ↳ Die Liste ist nach Meterindex sortiert.
        while(low<=high){  // ↳ Halbiert den Suchbereich.
            int mid=(low+high)/2,field=parts[mid].Field;  // ↳ Meter in der Mitte des Bereichs.
            if(field==i)return parts[mid];  // ↳ Gefunden.
            if(field<i)low=mid+1;else high=mid-1;  // ↳ Weiter in der passenden Hälfte.
        }  // ↳ Ende der Suche.
        return null;  // ↳ Ganzer Meter.
    }  // ↳ Ende von SwardPartAt
    public IEnumerable<Cell> SwardPartCells()=>(Diary.Nature?.Land?.SwardParts??[]).Select(p=>Cell.At(p.Field));  // ↳ Alle angeschnittenen Meter für die Grasmaske des Bilds.
    static int Within(int v)=>(v%FieldBrush.FineScale+FieldBrush.FineScale)%FieldBrush.FineScale;  // ↳ Lage im Meter, auch westlich und nördlich des Ursprungs.
    static int Local(Cell pixel)=>Within(pixel.X)+FieldBrush.FineScale*Within(pixel.Z);  // ↳ Zeilenweise Nummer des Zehntelmeters im Meter.
    static Cell PixelOf(Cell c,int p)=>new(c.X*FieldBrush.FineScale+p%FieldBrush.FineScale,c.Z*FieldBrush.FineScale+p/FieldBrush.FineScale);  // ↳ Zehntelmeter p des Meters c.
    public string SwardName(Cell c){  // ↳ Name für Standortansicht und Hinweise.
        if(SwardPartAt(c) is not {} part)return SwardAt(c) switch{0=>"Wiese",BareSward=>"Kahle Erde",var k=>LawnMixes[k-2].Name};  // ↳ Ganzer Meter.
        List<string> pieces=[];int meadow=part.Codes.Count(k=>k==0),bare=part.Codes.Count(k=>k==BareSward),kind=SwardAt(c);  // ↳ Flächen im angeschnittenen Meter und Art des Wiesenteils.
        if(meadow>0)pieces.Add(MownArea(meadow)+(kind==0?" Wiese":" "+LawnMixes[kind-2].Name));  // ↳ Nennt den Wiesenrest zuerst, geschlossener Rasen mit seiner Mischung.
        if(bare>0)pieces.Add(MownArea(bare)+" kahle Erde");  // ↳ Dann die abgetragene Fläche.
        foreach(var mix in part.Codes.Where(k=>k>=2).GroupBy(k=>k).OrderBy(g=>g.Key))pieces.Add(MownArea(mix.Count())+" "+LawnMixes[mix.Key-2].Name);  // ↳ Dann jede gesäte Mischung.
        return string.Join(" · ",pieces);  // ↳ Etwa „0,63 m² Wiese · 0,37 m² kahle Erde“.
    }  // ↳ Ende von SwardName

    // Offene Erde für das Bild: kahle Meter und Ansaat, deren Halme den Boden noch nicht decken.
    public IEnumerable<Cell> OpenSoil(){  // ↳ Definiert OpenSoil mit Rückgabetyp IEnumerable<Cell>
        if(Diary.Nature?.Land is not {Sward:{} s} m)yield break;  // ↳ Ohne Narbenkarte gibt es keine abgetragene Stelle.
        var parts=m.SwardParts;int next=0;  // ↳ Teilmeter liefert OpenSoilPixels, die Liste ist nach Meterindex sortiert.
        for(int i=0;i<Cell.Count;i++){  // ↳ Durchläuft jeden Meter des Tals einmal.
            if(parts!=null&&next<parts.Count&&parts[next].Field==i){next++;continue;}  // ↳ Angeschnittene Meter zeigen Erde je Zehntelmeter.
            if(s[i]==BareSward||s[i]>=2&&m.Grass[i]<OpenSward)yield return Cell.At(i);  // ↳ Liefert Erde, solange keine Narbe sie deckt.
        }  // ↳ Ende der Meter.
    }  // ↳ Ende von OpenSoil
    // Dasselbe in angeschnittenen Metern je Zehntelmeter, in den Koordinaten von FieldBrush.
    public IEnumerable<Cell> OpenSoilPixels(){  // ↳ Kahle und noch nicht gedeckte gesäte Zehntelmeter.
        foreach(var part in Diary.Nature?.Land?.SwardParts??[]){  // ↳ Nur Teilmeter, ganze Meter liefert OpenSoil.
            var c=Cell.At(part.Field);  // ↳ Meter des Eintrags.
            for(int p=0;p<FinePixels;p++)  // ↳ Jeder Zehntelmeter einmal.
                if(part.Codes[p]==BareSward||part.Codes[p]>=2&&part.Heights[p]<OpenSward)yield return PixelOf(c,p);  // ↳ Erde, solange keine Narbe sie deckt.
        }  // ↳ Ende der Teilmeter.
    }  // ↳ Ende von OpenSoilPixels

    // Keimzuwachs einer Nacht. Schatten bremst nach der Empfindlichkeit der Mischung, Tritt reißt junge Halme aus.
    public static int SeedlingGrowth(LawnMix mix,float shade,bool wet,int tread){  // ↳ Definiert SeedlingGrowth mit Rückgabetyp int
        float light=1-mix.Shade*Math.Clamp(shade,0,1);  // ↳ Spielrasen braucht volle Sonne, Schattenrasen verliert im Halbschatten wenig.
        int growth=(int)MathF.Round((wet?mix.Rate:mix.Rate*.5f)*light);  // ↳ Trockene Nächte halbieren das Keimen.
        int damage=tread>24?tread/(mix.Wear>ClosedSward+7?8:5):0;  // ↳ Belastbare Mischungen verlieren bei gleichem Tritt weniger Halme.
        return growth-damage;  // ↳ Kann negativ werden, wenn viel über die Ansaat gelaufen wird.
    }  // ↳ Ende von SeedlingGrowth

    public Result InspectSward(IEnumerable<Cell> cells,string mode,out List<Cell> marked)=>TendSward(cells,mode,false,out marked);  // ↳ Vorschau ohne Änderung am Hof.
    public Result TendSward(IEnumerable<Cell> cells,string mode)=>TendSward(cells,mode,true,out _);  // ↳ Führt Abtragen oder Ansaat nach erneuter Prüfung aus.

    // Der runde Wiesenpinsel malt in Zehntelmetern, Abtragen und Ansaat treffen genau diese Zehntelmeter (BP-035.05, BP-046.03).
    // Fläche und Preis zählen die geänderten Zehntelmeter, 100 ergeben einen Quadratmeter. marked liefert die geänderten Pixel.
    public Result InspectSwardStroke(IEnumerable<Cell> pixels,string mode,out List<Cell> marked)=>SwardStroke(pixels,mode,false,out marked);  // ↳ Vorschau ohne Änderung am Hof.
    public Result TendSwardStroke(IEnumerable<Cell> pixels,string mode)=>SwardStroke(pixels,mode,true,out _);  // ↳ Prüft die Spur vor dem Auftrag erneut.
    Result SwardStroke(IEnumerable<Cell> pixels,string mode,bool apply,out List<Cell> marked){  // ↳ Ordnet die Spur ihren Metern zu.
        marked=[];var trace=pixels as IReadOnlyCollection<Cell>??pixels.ToList();  // ↳ Die Spur wird zweimal gelesen.
        if(!PixelShares(trace,out _))return No(TooLarge);  // ↳ Dieselbe Grenze wie beim Mähen.
        Dictionary<Cell,List<int>> pick=[];HashSet<Cell> seen=[];  // ↳ Zehntelmeter je Meter, jedes Pixel einmal.
        foreach(var p in trace){  // ↳ Liest die Spur in der gemalten Reihenfolge.
            if(!FieldBrush.FineInside(p)||!seen.Add(p))continue;  // ↳ Punkte außerhalb der Karte und doppelte Pixel zählen nicht.
            var c=FieldBrush.Metre(p);  // ↳ Meter des Pixels.
            if(!pick.TryGetValue(c,out var local))pick[c]=local=[];  // ↳ Erster Zehntelmeter dieses Meters.
            local.Add(Local(p));  // ↳ Lage im Meter.
        }  // ↳ Ende der Spur.
        return SwardWork(pick,mode,apply,true,out marked);  // ↳ Dieselbe Prüfung, Buchung und Meldung wie bei ganzen Metern.
    }  // ↳ Ende der runden Spur.

    // "strip" trägt die Narbe ab, ein Mischungsschlüssel sät auf kahle Stellen und Lücken nach. Ganze Meter wählen alle Zehntelmeter.
    Result TendSward(IEnumerable<Cell> cells,string mode,bool apply,out List<Cell> marked){  // ↳ Vorschau und Ausführung nutzen dieselbe Auswahl.
        var all=Enumerable.Range(0,FinePixels).ToList();  // ↳ Ein ganzer Meter besteht aus allen Zehntelmetern.
        return SwardWork(cells.Distinct().ToDictionary(c=>c,_=>all),mode,apply,false,out marked);  // ↳ Doppelt übermalte Meter zählen einmal, marked nennt die Meter.
    }  // ↳ Ende von TendSward

    static string SwardArea(int pixels,bool fine)=>fine||pixels%FinePixels!=0?MownArea(pixels):$"{pixels/FinePixels} m²";  // ↳ Pinselspur auf Hundertstel genau, ganze Meter ohne Nachkommastellen.
    Result SwardWork(Dictionary<Cell,List<int>> pick,string mode,bool apply,bool fine,out List<Cell> marked){  // ↳ Prüft und ändert die gewählten Zehntelmeter.
        marked=[];  // ↳ Beginnt ohne markierte Stellen.
        if(Busy||Trip?.Actor==0)return No("Zuerst den laufenden Auftrag abschließen.");  // ↳ Wie beim Mähen keine Bodenarbeit neben einem Auftrag.
        var mix=mode=="strip"?null:LawnMixFor(mode);  // ↳ Ohne Mischung wird abgetragen.
        if(mode!="strip"&&mix==null)return No("Wähle eine Rasenmischung.");  // ↳ Unbekannte Modi ändern nichts.
        if(mix!=null&&(F.Season==3||F.Weather=="snow"))return No("Im Winter keimt keine Rasensaat. Säe ab dem Frühling.");  // ↳ Keine Saat, die erst nach dem Winter aufliefe.
        int closed=0,dark=0,count=0;  // ↳ Ausgelassene und geänderte Zehntelmeter.
        List<(Cell Metre,List<int> Pixels)> work=[];  // ↳ Geänderte Zehntelmeter je Meter.
        foreach(var c in pick.Keys.OrderBy(c=>c.Z).ThenBy(c=>c.X)){  // ↳ Feste Reihenfolge unabhängig von der Malrichtung.
            if(!MeadowAllowed(c))continue;  // ↳ Nur freie eigene Wiese abseits der Eingänge.
            var part=SwardPartAt(c);int whole=SwardAt(c),height=FloraAt(c).Height;  // ↳ Narbe und Halmhöhe des Wiesenteils.
            bool shady=mix!=null&&Climate.At(c).Shade>=DarkSward;  // ↳ Dauerhaft dunkle Meter sparen die Saat.
            List<int> take=[];  // ↳ Zehntelmeter, die sich in diesem Meter ändern.
            foreach(int p in pick[c]){  // ↳ Jeder gewählte Zehntelmeter.
                int here=part?.Codes[p]??whole;  // ↳ Narbe an dieser Stelle.
                if(mix==null){if(here!=BareSward)take.Add(p);continue;}  // ↳ Abtragen nimmt Wiese und Saat, schon kahle Erde bleibt.
                if(here!=BareSward&&(here>=2||height>=ClosedSward)){closed++;continue;}  // ↳ Geschlossene Narbe und laufende Ansaat brauchen keine Saat.
                if(shady){dark++;continue;}  // ↳ Hier keimt keine Saat.
                take.Add(p);  // ↳ Kahle Stelle oder Lücke in der Narbe.
            }  // ↳ Ende des Meters.
            if(take.Count==0)continue;  // ↳ Nichts zu ändern.
            work.Add((c,take));count+=take.Count;  // ↳ Merkt die Änderung.
            if(fine)foreach(int p in take)marked.Add(PixelOf(c,p));else marked.Add(c);  // ↳ Pinselspur nennt Pixel, Meterauswahl Meter.
        }  // ↳ Ende der Auswahl
        string skipped=(closed>0?$" · {SwardArea(closed,fine)} geschlossen":"")+(dark>0?$" · {SwardArea(dark,fine)} zu dunkel":"");  // ↳ Nennt, wo keine Saat hinkommt.
        if(count==0)return No(mix==null?"Markiere Gras auf deiner freien Wiese.":  // ↳ Nichts abzutragen.
            dark>0&&closed==0?"Hier ist es zu dunkel für Rasen.":closed>0?"Die Grasnarbe ist hier geschlossen. Säe auf kahle Stellen oder Lücken.":  // ↳ Nennt den Grund ohne Kosten.
            "Markiere kahle Stellen oder Lücken auf deiner freien Wiese.");  // ↳ Sonst lag die Auswahl außerhalb der Wiese.
        if(count>WorkLimit*9*FinePixels)return No("Wähle eine kleinere Fläche.");  // ↳ Begrenzt eine Ansaat wie den Mähauftrag.
        decimal price=mix==null?0:Math.Ceiling(count*mix.Price*100/FinePixels)/100;  // ↳ Saat nur für die geänderte Fläche, angefangene Cent aufgerundet.
        if(F.Money<price)return No($"Saat für {Euro.Show(price)} nötig.");  // ↳ Ohne Geld keine Buchung und keine Änderung.
        string area=SwardArea(count,fine);  // ↳ Geänderte Fläche für Vorschau und Meldung.
        if(!apply)return Yes(mix==null?$"{area} Grasnarbe abtragen · bleibt kahl bis zur Ansaat":  // ↳ Die Vorschau endet vor der ersten Änderung.
            $"{area} {mix.Name} · {Euro.Show(price)}{skipped}");  // ↳ Nennt Fläche, Preis und ausgelassene Stellen.
        if(mix!=null)Pay("Saatgut",price,"rasen."+mix.Key,(count+FinePixels-1)/FinePixels);  // ↳ Bucht die Saat über den gemeinsamen Zahlungsweg unter Saatgut, Menge in angefangenen Quadratmetern.
        var m=LandMemory();var map=m.Sward??=new byte[Cell.Count];  // ↳ Schreibt in dasselbe Bodengedächtnis wie Mahd und Nachwuchs, die Narbenkarte entsteht beim ersten Eingriff.
        byte code=(byte)(mix==null?BareSward:Array.IndexOf(LawnMixes,mix)+2);  // ↳ Wert für GroundCover.Sward und SwardPart.Codes.
        foreach(var (c,take) in work)MarkSward(m,map,c,take,code);  // ↳ Ändert jeden Meter genau an den gewählten Stellen.
        GroundRevision++;CoverRevision++;Revision++;  // ↳ Bild, Wege und Vorschauen lesen den neuen Boden.
        return Yes(mix==null?$"Grasnarbe abgetragen · {area} kahle Erde":  // ↳ Meldet das Abtragen.
            $"{mix.Name} gesät · {area} · {Euro.Show(price)}{skipped}");  // ↳ Meldet die Ansaat mit Preis.
    }  // ↳ Ende von SwardWork

    // Setzt die gewählten Zehntelmeter eines Meters auf kahle Erde oder Saat. Saat auf einer Lücke keimt ab der Halmhöhe
    // der Wiese, auf kahler Erde ab null, wie bei ganzen Metern.
    void MarkSward(GroundCover m,byte[] map,Cell c,List<int> take,byte code){  // ↳ Ein Meter je Aufruf.
        int i=c.Index;var part=SwardPartAt(c);  // ↳ Bisheriger Zustand des Meters.
        bool lawn=part==null&&map[i]>=2&&m.Grass[i]>=ClosedSward;  // ↳ Geschlossener Rasen eines ganzen Meters wird zum Wiesenteil seiner Mischung.
        var codes=part?.Codes.ToArray()??Enumerable.Repeat(lawn?(byte)0:map[i],FinePixels).ToArray();  // ↳ Ein ganzer Meter hat überall denselben Wert.
        var heights=part?.Heights.ToArray()??Enumerable.Repeat(map[i]>=2&&!lawn?m.Grass[i]:(byte)0,FinePixels).ToArray();  // ↳ Ein keimender Meter behält seine Keimhöhe je Zehntelmeter.
        foreach(int p in take){  // ↳ Jeder geänderte Zehntelmeter.
            heights[p]=code>=2&&codes[p]==0?m.Grass[i]:(byte)0;  // ↳ Saat auf einer Lücke behält die Halmhöhe, sonst beginnt die Keimhöhe bei null.
            codes[p]=code;  // ↳ Kahl oder Mischung.
        }  // ↳ Ende der Änderung
        if(code==BareSward&&!MeadowCentre(codes)&&m.Dandelions!=null)m.Dandelions[i]=0;  // ↳ Mit der Narbe in der Metermitte geht auch die Rosette des Meters.
        StoreSward(m,map,c,codes,heights);  // ↳ Fasst den Meter zusammen.
    }  // ↳ Ende von MarkSward

    // Ganz Wiese, ganz kahl oder gleichmäßig gesät steht wieder im Meterraster, alles andere als Teilmeter.
    void StoreSward(GroundCover m,byte[] map,Cell c,byte[] codes,byte[] heights){  // ↳ Hält die gespeicherte Form eindeutig.
        int i=c.Index;var parts=m.SwardParts??=[];  // ↳ Die Liste entsteht beim ersten Teilmeter.
        int at=parts.BinarySearch(new SwardPart(i,[],[]),PartOrder);  // ↳ Lage des Meters in der sortierten Liste.
        bool whole=WholeSward(codes,heights);  // ↳ Lässt sich der Meter als ganzer Meter speichern?
        if(whole){  // ↳ Ganzer Meter.
            if(at>=0)parts.RemoveAt(at);  // ↳ Kein Teilmeter mehr.
            if(codes[0]!=0)map[i]=codes[0];  // ↳ Kahl oder Mischung für den ganzen Meter, ein ganzer Wiesenteil behält seine Art.
            if(codes[0]==BareSward)m.Grass[i]=m.Flowers[i]=m.Wood[i]=m.Moss[i]=0;  // ↳ Mit der Narbe gehen Halme, Blüten, Gehölzsämlinge und Moos.
            else if(codes[0]>=2)m.Grass[i]=heights[0];  // ↳ Die Keimhöhe wird die Halmhöhe des Meters, Blüten und Gehölz gehen in der Nacht.
        }else{  // ↳ Teilmeter.
            var next=new SwardPart(i,codes,heights);  // ↳ Neuer Stand des Meters.
            if(at>=0)parts[at]=next;else parts.Insert(~at,next);  // ↳ Ersetzt oder fügt sortiert ein.
            if(!codes.Contains((byte)0)){map[i]=0;m.Grass[i]=m.Flowers[i]=m.Wood[i]=m.Moss[i]=0;}  // ↳ Ohne Wiesenteil keine Halme, Blüten oder Gehölze im Raster.
            else if(map[i]==BareSward)map[i]=0;  // ↳ Im Meterraster steht die Art des Wiesenteils.
        }  // ↳ Ende der Unterscheidung
        if(parts.Count==0)m.SwardParts=null;  // ↳ Eine leere Liste wird nicht gespeichert.
    }  // ↳ Ende von StoreSward
    // Löwenzahn steht in der Metermitte (Dandelions.cs im Client). Ein Teilmeter trägt ihn nur, solange die vier mittleren
    // Zehntelmeter Wiese sind.
    static bool MeadowCentre(byte[] codes)=>codes[44]==0&&codes[45]==0&&codes[54]==0&&codes[55]==0;  // ↳ Zeilen 4 und 5, Spalten 4 und 5.
    internal bool MeadowCentre(Cell c)=>SwardPartAt(c) is not {} part||MeadowCentre(part.Codes);  // ↳ Ganze Meter folgen weiter Höhe und Blüten des Rasters.
    static readonly Comparer<SwardPart> PartOrder=Comparer<SwardPart>.Create((a,b)=>a.Field.CompareTo(b.Field));  // ↳ Sortiert Teilmeter nach Meterindex.
    static bool WholeSward(byte[] codes,byte[] heights)=>codes.All(k=>k==codes[0])&&(codes[0]<2||heights.All(h=>h==heights[0]));  // ↳ Überall gleich und bei Saat gleich hoch.

    // Nacht für kahle und frisch gesäte Meter. Liefert false, wenn die gewöhnliche Wiesenregel gilt.
    bool SwardNight(GroundCover m,Cell c,int load,bool cold,bool wet){  // ↳ Wird aus LandscapeNight für jeden freien Wiesenmeter gerufen.
        if(m.Sward is not {} map)return false;  // ↳ Ohne Narbenkarte gilt überall die Wiesenregel.
        if(SwardPartAt(c) is {} part)return PartNight(m,map,c,part,load,cold,wet);  // ↳ Angeschnittene Meter keimen je Zehntelmeter.
        int i=c.Index,sward=map[i];  // ↳ Liest den gespeicherten Zustand.
        if(sward==BareSward){m.Grass[i]=m.Flowers[i]=m.Wood[i]=m.Moss[i]=0;return true;}  // ↳ Kahle Erde bleibt bis zur Ansaat ohne Bewuchs.
        if(sward<2||sward-2>=LawnMixes.Length||m.Grass[i]>=ClosedSward)return false;  // ↳ Natürliche Wiese und geschlossener Rasen folgen der Wiesenregel.
        if(cold)return true;  // ↳ Im Winter und bei Schnee keimt nichts.
        var mix=LawnMixes[sward-2];  // ↳ Gesäte Mischung.
        int grown=m.Grass[i]+SeedlingGrowth(mix,Climate.At(c).Shade,wet,load);  // ↳ Keimen nach Licht, Feuchte und Tritt.
        m.Grass[i]=(byte)Math.Clamp(grown,0,ClosedSward);m.Flowers[i]=m.Wood[i]=0;  // ↳ Bis zur geschlossenen Narbe keine Blüten und keine Gehölze.
        return true;  // ↳ Die Wiesenregel greift erst nach dem Schließen.
    }  // ↳ Ende von SwardNight

    // Die Mahd kürzt junge Saat im angeschnittenen Meter wie die Halmhöhe eines ganz gesäten Meters, nach demselben Anteil.
    void MowSeedlings(GroundCover m,Cell c,int share){  // ↳ share in Hundertsteln wie MowingPart.
        if(SwardPartAt(c) is not {} part||!part.Codes.Any(k=>k>=2))return;  // ↳ Ohne junge Saat bleibt der Teilmeter unverändert.
        var heights=part.Heights.ToArray();  // ↳ Neue Keimhöhen.
        for(int p=0;p<FinePixels;p++)if(part.Codes[p]>=2&&heights[p]>23)heights[p]=(byte)Toward(heights[p],23,share);  // ↳ Schnitthöhe 23 wie in CutSelection, niedrigere Keimlinge bleiben.
        StoreSward(m,m.Sward!,c,part.Codes.ToArray(),heights);  // ↳ Gleich hohe Saat kann danach als ganzer Meter stehen.
    }  // ↳ Ende von MowSeedlings

    // Nacht eines angeschnittenen Meters: Jeder gesäte Zehntelmeter keimt nach Licht, Feuchte und Tritt des Meters. Erreicht er
    // die geschlossene Narbe, wird er Wiese. Liefert false, wenn der Wiesenteil heute der Wiesenregel folgt.
    bool PartNight(GroundCover m,byte[] map,Cell c,SwardPart part,int load,bool cold,bool wet){  // ↳ Gleiche Regeln wie für ganze Meter.
        int i=c.Index;  // ↳ Index im Wiesenraster.
        if(!cold&&part.Codes.Any(k=>k>=2)){  // ↳ Im Winter und bei Schnee keimt nichts.
            var codes=part.Codes.ToArray();var heights=part.Heights.ToArray();  // ↳ Neuer Stand, der alte bleibt bis zum Speichern unverändert.
            bool meadow=codes.Contains((byte)0);int first=0;float shade=Climate.At(c).Shade;  // ↳ Wiesenteil vor der Nacht, erste geschlossene Mischung und Schatten des Meters.
            for(int p=0;p<FinePixels;p++){  // ↳ Jeder Zehntelmeter.
                if(codes[p]<2)continue;  // ↳ Wiesenteil und kahle Erde keimen nicht.
                int grown=heights[p]+SeedlingGrowth(LawnMixes[codes[p]-2],shade,wet,load);  // ↳ Derselbe Keimzuwachs wie im ganzen Meter.
                if(grown>=ClosedSward){if(first==0)first=codes[p];codes[p]=0;heights[p]=0;continue;}  // ↳ Geschlossene Narbe wächst mit dem Wiesenteil zusammen.
                heights[p]=(byte)Math.Clamp(grown,0,ClosedSward-1);  // ↳ Tritt kann junge Halme bis auf null zurückwerfen.
            }  // ↳ Ende der Zehntelmeter
            if(first>0&&!meadow){map[i]=(byte)first;m.Grass[i]=ClosedSward;m.Flowers[i]=m.Wood[i]=m.Moss[i]=0;}  // ↳ Die erste geschlossene Narbe wird ein Wiesenteil aus Rasen ihrer Mischung.
            StoreSward(m,map,c,codes,heights);  // ↳ Ganz geschlossen steht der Meter wieder im Meterraster.
        }  // ↳ Ende des Keimens
        if(SwardPartAt(c) is {} now){  // ↳ Der Meter bleibt angeschnitten.
            if(now.Codes.Contains((byte)0))return false;  // ↳ Der Wiesenteil folgt der Wiesenregel.
            m.Grass[i]=m.Flowers[i]=m.Wood[i]=m.Moss[i]=0;return true;  // ↳ Ohne Wiesenteil bleibt der Meter frei von Halmen, Blüten und Gehölz.
        }  // ↳ Ende des Teilmeters.
        return map[i]==BareSward||map[i]>=2&&m.Grass[i]<ClosedSward;  // ↳ Wieder ganzer Meter: kahl oder keimend wartet bis zur nächsten Nacht, Wiese und Rasen folgen der Wiesenregel.
    }  // ↳ Ende von PartNight

    // Trittgrenze, ab der die Narbe dünner wird. Gesäte Mischungen behalten ihre Belastbarkeit.
    static int SwardWear(GroundCover m,int i)=>m.Sward is {} s&&s[i]>=2&&s[i]-2<LawnMixes.Length?LawnMixes[s[i]-2].Wear:103;  // ↳ Natürliche Wiese wie bisher ab 103.

    internal static bool ValidSward(byte[] map)=>map.All(s=>s<2+LawnMixes.Length);  // ↳ Spielstände nennen nur bekannte Mischungen.
    // Teilmeter nur zu einer Narbenkarte, aufsteigend nach Meter, mit bekannten Werten und Keimhöhen nur für Saat unter der
    // geschlossenen Narbe. Der Meter im Raster nennt die Art des Wiesenteils, ohne Wiesenteil 0. Ein Meter, der sich ganz
    // speichern ließe, darf nicht als Teilmeter stehen.
    internal static bool ValidSwardParts(List<SwardPart> parts,byte[]? map){  // ↳ Prüft den geladenen Spielstand.
        if(map==null||parts.Count is 0 or >Cell.Count)return false;  // ↳ Eine leere Liste wird nicht gespeichert.
        int last=-1;  // ↳ Vorheriger Meterindex.
        foreach(var part in parts){  // ↳ Jeder Teilmeter.
            if(part is not {Codes.Length:FinePixels,Heights.Length:FinePixels}||part.Field<=last||part.Field>=Cell.Count)return false;  // ↳ Vollständig, sortiert und eindeutig.
            int kind=map[part.Field];if(kind==BareSward||kind!=0&&!part.Codes.Contains((byte)0))return false;  // ↳ Art nur für einen vorhandenen Wiesenteil.
            for(int p=0;p<FinePixels;p++){  // ↳ Jeder Zehntelmeter.
                int code=part.Codes[p],height=part.Heights[p];  // ↳ Gespeicherte Werte.
                if(code>=2+LawnMixes.Length||(code<2?height!=0:height>=ClosedSward))return false;  // ↳ Bekannte Mischung, Keimhöhe nur für junge Saat.
            }  // ↳ Ende der Zehntelmeter
            if(WholeSward(part.Codes,part.Heights))return false;  // ↳ Ganze Meter stehen im Meterraster.
            last=part.Field;  // ↳ Nächster Eintrag muss dahinter liegen.
        }  // ↳ Ende der Teilmeter
        return true;  // ↳ Gültige Teilmeter.
    }  // ↳ Ende von ValidSwardParts
}  // ↳ Ende von Valley
