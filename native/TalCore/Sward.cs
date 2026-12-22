using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Grasnarbe abtragen und Rasen ansäen (BP-035.05, 035.18, 035.52, 035.53). Die Wiese bleibt das Raster aus
// Succession.cs. GroundCover.Sward merkt je Meter: 0 Wiese, 1 kahl, ab 2 die gesäte Mischung.
public sealed record LawnMix(string Key,string Name,string Species,decimal Price,int Rate,float Shade,int Wear);  // ↳ Preis je m², Keimzuwachs je feuchter Nacht, Schattenempfindlichkeit und Trittgrenze.

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int BareSward=1,ClosedSward=96,OpenSward=48;  // ↳ Kahl, geschlossene Narbe und ab welcher Höhe junge Halme die Erde decken.
    public const float DarkSward=.85f;  // ↳ Ab diesem Schattenanteil keimt keine Rasensaat, die Ansaat lässt den Meter aus.
    public static readonly LawnMix[] LawnMixes=[  // ↳ Zwei Mischungen aus dem Fachhandel, Reihenfolge bestimmt den gespeicherten Wert.
        new("spiel","Spielrasen","Deutsches Weidelgras und Wiesenrispe (Lolium perenne, Poa pratensis)",.30m,14,1f,150),  // ↳ Keimt in der Sonne schnell und verträgt viel Tritt.
        new("schatten","Schattenrasen","Rotschwingel und Lägerrispe (Festuca rubra, Poa supina)",.45m,10,.4f,103)];  // ↳ Wächst langsamer, verliert im Halbschatten aber wenig.
    public static LawnMix? LawnMixFor(string key)=>LawnMixes.FirstOrDefault(m=>m.Key==key);  // ↳ Unbekannte Schlüssel liefern keine Mischung.

    public int SwardAt(Cell c)=>c.Inside&&Diary.Nature?.Land?.Sward is {} s?s[c.Index]:0;  // ↳ Ohne angelegte Narbenkarte ist jeder Meter natürliche Wiese.
    public string SwardName(Cell c)=>SwardAt(c) switch{0=>"Wiese",BareSward=>"Kahle Erde",var k=>LawnMixes[k-2].Name};  // ↳ Name für Standortansicht und Hinweise.

    // Offene Erde für das Bild: kahle Meter und Ansaat, deren Halme den Boden noch nicht decken.
    public IEnumerable<Cell> OpenSoil(){  // ↳ Definiert OpenSoil mit Rückgabetyp IEnumerable<Cell>
        if(Diary.Nature?.Land is not {Sward:{} s} m)yield break;  // ↳ Ohne Narbenkarte gibt es keine abgetragene Stelle.
        for(int i=0;i<Cell.Count;i++)  // ↳ Durchläuft jeden Meter des Tals einmal.
            if(s[i]==BareSward||s[i]>=2&&m.Grass[i]<OpenSward)yield return Cell.At(i);  // ↳ Liefert Erde, solange keine Narbe sie deckt.
    }  // ↳ Ende von OpenSoil

    // Keimzuwachs einer Nacht. Schatten bremst nach der Empfindlichkeit der Mischung, Tritt reißt junge Halme aus.
    public static int SeedlingGrowth(LawnMix mix,float shade,bool wet,int tread){  // ↳ Definiert SeedlingGrowth mit Rückgabetyp int
        float light=1-mix.Shade*Math.Clamp(shade,0,1);  // ↳ Spielrasen braucht volle Sonne, Schattenrasen verliert im Halbschatten wenig.
        int growth=(int)MathF.Round((wet?mix.Rate:mix.Rate*.5f)*light);  // ↳ Trockene Nächte halbieren das Keimen.
        int damage=tread>24?tread/(mix.Wear>ClosedSward+7?8:5):0;  // ↳ Belastbare Mischungen verlieren bei gleichem Tritt weniger Halme.
        return growth-damage;  // ↳ Kann negativ werden, wenn viel über die Ansaat gelaufen wird.
    }  // ↳ Ende von SeedlingGrowth

    public Result InspectSward(IEnumerable<Cell> cells,string mode,out List<Cell> marked)=>TendSward(cells,mode,false,out marked);  // ↳ Vorschau ohne Änderung am Hof.
    public Result TendSward(IEnumerable<Cell> cells,string mode)=>TendSward(cells,mode,true,out _);  // ↳ Führt Abtragen oder Ansaat nach erneuter Prüfung aus.

    // Der runde Wiesenpinsel malt in Zehntelmetern. Narbe und Saat liegen je ganzem Meter, ein Meter zählt, wenn die Spur ihn
    // mindestens zur Hälfte deckt. Fläche und Preis nennen genau diese Meter (BP-035.05, BP-046.03).
    public Result InspectSwardStroke(IEnumerable<Cell> pixels,string mode,out List<Cell> marked)=>SwardStroke(pixels,mode,false,out marked);  // ↳ Vorschau ohne Änderung am Hof.
    public Result TendSwardStroke(IEnumerable<Cell> pixels,string mode)=>SwardStroke(pixels,mode,true,out _);  // ↳ Prüft die Spur vor dem Auftrag erneut.
    Result SwardStroke(IEnumerable<Cell> pixels,string mode,bool apply,out List<Cell> marked){  // ↳ Rechnet die runde Spur in ganze Meter um.
        marked=[];  // ↳ Ohne gültige Spur bleibt die Vorschau leer.
        if(!PixelShares(pixels,out var shares))return No(TooLarge);  // ↳ Dieselbe Grenze wie beim Mähen.
        var metres=shares.Where(s=>s.Value>=FieldBrush.MinFinePixels).Select(s=>s.Key).OrderBy(c=>c.Z).ThenBy(c=>c.X).ToList();  // ↳ Mehrheitsregel, in fester Reihenfolge unabhängig von der Malrichtung.
        if(metres.Count==0&&shares.Count>0)return No("Die Spur deckt keinen Meter zur Hälfte. Male breiter oder wähle eine größere Spitze.");  // ↳ Ein schmaler Strich auf einer Meterkante ändert nichts.
        return TendSward(metres,mode,apply,out marked);  // ↳ Dieselbe Prüfung, Buchung und Meldung wie bisher.
    }  // ↳ Ende der runden Spur.

    // "strip" trägt die Narbe ab, ein Mischungsschlüssel sät auf kahle Stellen und Lücken nach.
    Result TendSward(IEnumerable<Cell> cells,string mode,bool apply,out List<Cell> marked){  // ↳ Vorschau und Ausführung nutzen dieselbe Auswahl.
        marked=[];  // ↳ Beginnt ohne markierte Meter.
        if(Busy||Trip?.Actor==0)return No("Zuerst den laufenden Auftrag abschließen.");  // ↳ Wie beim Mähen keine Bodenarbeit neben einem Auftrag.
        var mix=mode=="strip"?null:LawnMixFor(mode);  // ↳ Ohne Mischung wird abgetragen.
        if(mode!="strip"&&mix==null)return No("Wähle eine Rasenmischung.");  // ↳ Unbekannte Modi ändern nichts.
        if(mix!=null&&(F.Season==3||F.Weather=="snow"))return No("Im Winter keimt keine Rasensaat. Säe ab dem Frühling.");  // ↳ Keine Saat, die erst nach dem Winter aufliefe.
        int closed=0,dark=0;  // ↳ Zählt ausgelassene Meter für den Hinweis.
        foreach(var c in cells.Distinct()){  // ↳ Doppelt übermalte Meter zählen einmal.
            if(!MeadowAllowed(c))continue;  // ↳ Nur freie eigene Wiese abseits der Eingänge.
            int sward=SwardAt(c);int height=FloraAt(c).Height;  // ↳ Liest Narbe und Halmhöhe des Meters.
            if(mix==null){if(sward!=BareSward)marked.Add(c);continue;}  // ↳ Schon kahle Erde bleibt unverändert.
            if(sward!=BareSward&&(height>=ClosedSward||sward>=2)){closed++;continue;}  // ↳ Geschlossene Narbe und laufende Ansaat brauchen keine Saat.
            if(Climate.At(c).Shade>=DarkSward){dark++;continue;}  // ↳ Dauerhaft dunkle Stellen sparen die Saat.
            marked.Add(c);  // ↳ Kahle Stelle oder Lücke in der Narbe.
        }  // ↳ Ende der Auswahl
        string skipped=(closed>0?$" · {closed} m² geschlossen":"")+(dark>0?$" · {dark} m² zu dunkel":"");  // ↳ Nennt, wo keine Saat hinkommt.
        if(marked.Count==0)return No(mix==null?"Markiere Gras auf deiner freien Wiese.":  // ↳ Nichts abzutragen.
            dark>0&&closed==0?"Hier ist es zu dunkel für Rasen.":closed>0?"Die Grasnarbe ist hier geschlossen. Säe auf kahle Stellen oder Lücken.":  // ↳ Nennt den Grund ohne Kosten.
            "Markiere kahle Stellen oder Lücken auf deiner freien Wiese.");  // ↳ Sonst lag die Auswahl außerhalb der Wiese.
        if(marked.Count>WorkLimit*9)return No("Wähle eine kleinere Fläche.");  // ↳ Begrenzt eine Ansaat wie den Mähauftrag.
        decimal price=mix==null?0:marked.Count*mix.Price;  // ↳ Saat nur für tatsächlich besäte Meter.
        if(F.Money<price)return No($"Saat für {Euro.Show(price)} nötig.");  // ↳ Ohne Geld keine Buchung und keine Änderung.
        if(!apply)return Yes(mix==null?$"{marked.Count} m² Grasnarbe abtragen · bleibt kahl bis zur Ansaat":  // ↳ Die Vorschau endet vor der ersten Änderung.
            $"{marked.Count} m² {mix.Name} · {Euro.Show(price)}{skipped}");  // ↳ Nennt Fläche, Preis und ausgelassene Meter.
        if(mix!=null)Pay("Saatgut",price,"rasen."+mix.Key,marked.Count);  // ↳ Bucht die Saat über den gemeinsamen Zahlungsweg unter Saatgut.
        var m=LandMemory();var map=m.Sward??=new byte[Cell.Count];  // ↳ Schreibt in dasselbe Bodengedächtnis wie Mahd und Nachwuchs, die Narbenkarte entsteht beim ersten Eingriff.
        byte code=(byte)(mix==null?BareSward:Array.IndexOf(LawnMixes,mix)+2);  // ↳ Wert für GroundCover.Sward.
        foreach(var c in marked){  // ↳ Verarbeitet jeden markierten Meter.
            int i=c.Index;map[i]=code;  // ↳ Merkt Narbe oder Mischung.
            if(mix==null)m.Grass[i]=m.Flowers[i]=m.Wood[i]=m.Moss[i]=0;  // ↳ Mit der Narbe gehen Halme, Blüten, Gehölzsämlinge und Moos.
        }  // ↳ Ende der Änderung
        GroundRevision++;CoverRevision++;Revision++;  // ↳ Bild, Wege und Vorschauen lesen den neuen Boden.
        return Yes(mix==null?$"Grasnarbe abgetragen · {marked.Count} m² kahle Erde":  // ↳ Meldet das Abtragen.
            $"{mix.Name} gesät · {marked.Count} m² · {Euro.Show(price)}{skipped}");  // ↳ Meldet die Ansaat mit Preis.
    }  // ↳ Ende von TendSward

    // Nacht für kahle und frisch gesäte Meter. Liefert false, wenn die gewöhnliche Wiesenregel gilt.
    bool SwardNight(GroundCover m,Cell c,int load,bool cold,bool wet){  // ↳ Wird aus LandscapeNight für jeden freien Wiesenmeter gerufen.
        if(m.Sward is not {} map)return false;  // ↳ Ohne Narbenkarte gilt überall die Wiesenregel.
        int i=c.Index,sward=map[i];  // ↳ Liest den gespeicherten Zustand.
        if(sward==BareSward){m.Grass[i]=m.Flowers[i]=m.Wood[i]=m.Moss[i]=0;return true;}  // ↳ Kahle Erde bleibt bis zur Ansaat ohne Bewuchs.
        if(sward<2||sward-2>=LawnMixes.Length||m.Grass[i]>=ClosedSward)return false;  // ↳ Natürliche Wiese und geschlossener Rasen folgen der Wiesenregel.
        if(cold)return true;  // ↳ Im Winter und bei Schnee keimt nichts.
        var mix=LawnMixes[sward-2];  // ↳ Gesäte Mischung.
        int grown=m.Grass[i]+SeedlingGrowth(mix,Climate.At(c).Shade,wet,load);  // ↳ Keimen nach Licht, Feuchte und Tritt.
        m.Grass[i]=(byte)Math.Clamp(grown,0,ClosedSward);m.Flowers[i]=m.Wood[i]=0;  // ↳ Bis zur geschlossenen Narbe keine Blüten und keine Gehölze.
        return true;  // ↳ Die Wiesenregel greift erst nach dem Schließen.
    }  // ↳ Ende von SwardNight

    // Trittgrenze, ab der die Narbe dünner wird. Gesäte Mischungen behalten ihre Belastbarkeit.
    static int SwardWear(GroundCover m,int i)=>m.Sward is {} s&&s[i]>=2&&s[i]-2<LawnMixes.Length?LawnMixes[s[i]-2].Wear:103;  // ↳ Natürliche Wiese wie bisher ab 103.

    internal static bool ValidSward(byte[] map)=>map.All(s=>s<2+LawnMixes.Length);  // ↳ Spielstände nennen nur bekannte Mischungen.
}  // ↳ Ende von Valley
