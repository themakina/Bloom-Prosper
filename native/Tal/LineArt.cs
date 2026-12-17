using Godot;
namespace Tal;

// Eigene Federzeichnungen auf einem 48er-Raster. Jede Zeichnung besteht aus
// einer Linie und, wo es eine geschlossene Form gibt, aus einem zarten Körper
// für eine klare Silhouette. Kleine Größen nutzen kräftigere Striche und bei
// den Werkzeugen eine vereinfachte Fassung. Je Größenstufe entsteht die Maske
// einmal und wird danach für jeden Zustand, jede Farbe und Auflösung geteilt.
internal sealed class LineArt
{
    internal static readonly Dictionary<string,string> Paths=new(){
        ["sound"]="M5 18H14L26 8V40L14 30H5ZM32 17Q37 24 32 31M37 11Q47 24 37 37",
        ["exit"]="M22 6H7V42H22M17 24H43M35 16L43 24L35 32",
        ["leaf"]="M5 45Q23 29 30 12 M13 37C4 34 4 25 4 22Q14 25 13 37 M19 30Q17 17 10 5Q25 12 19 30 M26 20Q27 8 41 2Q39 16 26 20 M20 30Q30 18 44 24Q35 33 20 30 M13 38Q24 31 34 39Q22 43 13 38",
        ["look"]="M10 4L10 38.5L19 30.5L25.3 44.5L31 42L24.9 28.3L37 28.3Z",
        ["hoe"]="M31 5L39.9 11.5M35.5 8.2L22.2 26.4M15.4 21.4L29.1 31.4L24.4 37.9Q19.7 44.4 11.1 41.8Q6 34.4 10.7 27.9Z",
        ["sow"]="M10 8.6L33.8 5.7L38.2 41.4L14.4 44.3ZM10.9 15.5L34.7 12.6M25.7 37.9L24.5 28M24.7 30Q16.9 31.4 15.4 23.5Q23.3 22.1 24.7 30M24.5 28Q32.5 27.5 32 19.5Q24 20 24.5 28",
        ["water"]="M17 19L35 19L35 38Q35 41 32 41L20 41Q17 41 17 38ZM17 35L7 21M3.5 23.5L10.5 18.5M35 23C45 23 45 37 35 37M21 19C21 10 31 10 31 19M4.5 29L4.5 31.5M9.5 31.5L9.5 34",
        ["weed"]="M24 25Q18.5 14 24 4Q29.5 14 24 25M24 25Q13 24 6 13Q17.5 12.5 24 25M24 25Q35 24 42 13Q30.5 12.5 24 25M24 25Q26.5 31 23.5 36Q21.5 40.5 24.5 45M24.8 31L29 34M23 37L19 40M5 30L17 30M31 30L43 30",
        ["feed"]="M18 7L30 7L28.5 13.5Q38 20.5 37 36Q36.5 43 24 43Q11.5 43 11 36Q10 20.5 19.5 13.5ZM19.5 13.5L28.5 13.5M24 37C17.5 34 17.5 27.5 20.5 23C27.5 25.5 29.5 31.5 24 37M24 37L22 28.5",
        ["harvest"]="M5 22L43 22M8 22L11.5 38.5Q12.3 42 16 42L32 42Q35.7 42 36.5 38.5L40 22M13 22C13 3 35 3 35 22M9.8 30.5L38.2 30.5M18 22L18.6 42M24 22L24 42M30 22L29.4 42M18.5 22Q17 15.5 22 16Q24 12 27 15.5Q31.5 15 30 22",
        ["build"]="M5 32L24 32L24 42L5 42ZM24 32L43 32L43 42L24 42M14.5 22L33.5 22L33.5 32L14.5 32ZM6.5 15.5L36.5 5L38.5 10.5L8.5 21Z",
        ["land"]="M3 32L24 20.5L45 32L24 43.5ZM24 32L24 4M24 5L38 10.5L24 16.5",
        ["shop"]="M5 18L10 7L38 7L43 18Q43 23.5 36.7 23.5Q30.4 23.5 30.4 18Q30.4 23.5 24 23.5Q17.6 23.5 17.6 18Q17.6 23.5 11.3 23.5Q5 23.5 5 18ZM9 24L9 42M39 24L39 42M9 33L39 33M5 42L43 42M17.6 18L19 7M30.4 18L29 7",
        ["home"]="M2 23L24 5L46 23M8 20V42H40V20M14 25H21V32H14ZM27 42V26H35V42M33 12V8H38V16",
        ["map"]="M3 13L16 7L31 14L45 7V35L31 42L16 35L3 42ZM16 7V35M31 14V42",
        ["supply"]="M4 14L21 6L44 11L28 20ZM4 14V36L28 42L44 33V11M28 20V42M4 22L28 28L44 20M11 11L35 16M10 29L21 32",
        ["jobs"]="M18 9H8V44H40V9H30M18 13V7H21Q21 1 27 6L28 7H31V13ZM14 23L18 27L24 20M29 24H34M14 35H25M30 35H34",
        ["save"]="M5 6H36L43 13V42H5ZM14 6V21H33V6M13 42V29H35V42M28 10V16",
        ["cash"]="M5 25C5 18 25 18 25 25C25 32 5 32 5 25V38C5 45 25 45 25 38V25M5 32C5 39 25 39 25 32M20 10C20 3 43 3 43 10C43 17 20 17 20 10V19M43 10V31Q43 37 25 36M22 18Q34 24 43 18M26 27Q37 30 43 25",
        ["box"]="M3 14L24 5L45 14V35L24 44L3 35ZM3 14L24 24L45 14M24 24V44M14 10L35 19V27",
        ["well"]="M2 14L24 3L46 14ZM10 15V32M38 15V32M7 32H41V43H7ZM5 43H43M17 32V43M31 32V43M7 37H41M24 15V23M20 23H28L27 28H21ZM35 21H42V25",
        ["moon"]="M29 4C13 20 27 42 44 30C35 53 3 45 5 23Q7 5 29 4Z",
        ["help"]="M44 24A20 20 0 1 1 4 24A20 20 0 1 1 44 24ZM16 18C16 8 34 8 32 19Q31 22 27 24Q23 26 23 30M23 36V37",
        ["settings"]="M18 9L20 3H28L30 9L34 11L40 9L44 16L39 21V27L44 32L40 39L34 37L30 39L28 45H20L18 39L14 37L8 39L4 32L9 27V21L4 16L8 9L14 11ZM32 24A8 8 0 1 1 16 24A8 8 0 1 1 32 24",
        ["more"]="M4 24a3 3 0 1 0 6 0a3 3 0 1 0-6 0M21 24a3 3 0 1 0 6 0a3 3 0 1 0-6 0M38 24a3 3 0 1 0 6 0a3 3 0 1 0-6 0",
        ["rain"]="M12 28C-1 27 2 12 13 13C18 1 35 3 36 15C49 16 45 29 37 28ZM15 33L11 41M26 33L22 44M36 33L32 41",
        ["drop"]="M24 3Q39 23 39 29A15 15 0 1 1 9 29Q9 23 24 3ZM15 29Q16 36 22 37",
        ["people"]="M31 14A8 8 0 1 1 15 14A8 8 0 1 1 31 14ZM9 42Q9 26 23 26Q37 26 37 42ZM36 9Q47 15 36 22M37 27Q45 30 45 38H41M11 9Q1 15 11 22M10 27Q3 30 3 38H5",
        ["truck"]="M2 33V10H28V33M28 18H39L46 27V34H42M16 34H31M2 34H6M16 35A5 5 0 1 1 6 35A5 5 0 1 1 16 35M42 35A5 5 0 1 1 32 35A5 5 0 1 1 42 35M34 19V26H44",
        ["freight"]="M8 9H37L43 27H15ZM15 27L10 39H39M10 18H39M23 9L29 27M14 39A4 4 0 1 1 6 39A4 4 0 1 1 14 39M41 39A4 4 0 1 1 33 39A4 4 0 1 1 41 39M15 27L6 4H2",
        ["study"]="M16 4H32M19 4V19L5 40Q4 44 11 44H38Q44 44 42 39L29 19V4M15 27Q22 23 27 27L36 29M18 34L20 35M28 37V36",
        ["lock"]="M9 21H39V43H9ZM15 21V14C15 0 33 0 33 14V21M24 29V35",
        ["unlock"]="M9 21H39V43H9ZM15 21V14C15 0 33 0 33 14M24 29V35M39 9L43 5M40 15H46",
        ["warn"]="M24 4L46 42H2ZM24 17V28M24 34V35",
        ["error"]="M44 24A20 20 0 1 1 4 24A20 20 0 1 1 44 24ZM16 16L32 32M16 32L32 16",
        ["find"]="M34 19A15 15 0 1 1 4 19A15 15 0 1 1 34 19M30 30L45 45",
        ["post"]="M3 10H45V38H3ZM3 10L24 27L45 10M4 37L18 22M44 37L30 22",
        ["star"]="M24 3L30 17L46 19L34 30L37 45L24 37L11 45L14 30L2 19L18 17Z",
        ["layers"]="M2 14L24 4L46 14L24 24ZM3 24L24 34L45 24M3 34L24 44L45 34",
        ["mow"]="M3 32V26L23 20L32 26V32M14 20V14H25V21M32 26L39 6H46M13 34A5 5 0 1 1 3 34A5 5 0 1 1 13 34M34 34A5 5 0 1 1 24 34A5 5 0 1 1 34 34M13 34H24",
        ["camera"]="M3 14H13L17 7H31L35 14H45V41H3ZM33 27A9 9 0 1 1 15 27A9 9 0 1 1 33 27",
        ["book"]="M24 12Q14 5 3 9V39Q14 35 24 42Q34 35 45 39V9Q34 5 24 12V42M10 18L17 20M10 25L17 27M31 20L38 18M31 27L38 25",
        ["check"]="M5 25L18 38L43 10",
        ["close"]="M10 10L38 38M38 10L10 38",
        ["next"]="M17 9L32 24L17 39",
        ["prev"]="M31 9L16 24L31 39",
        ["pause"]="M16 9V39M32 9V39",
        ["sun"]="M35 24A11 11 0 1 1 13 24A11 11 0 1 1 35 24M24 3V8M24 40V45M3 24H8M40 24H45M9 9L13 13M35 35L39 39M9 39L13 35M35 13L39 9",
        ["clock"]="M44 24A20 20 0 1 1 4 24A20 20 0 1 1 44 24ZM24 11V24L35 30",
        ["plus"]="M6 24H42M24 6V42",
        ["minus"]="M6 24H42",
        ["pin"]="M19 4L41 13L35 16L30 29L33 36L7 25L16 23L22 8ZM20 31L13 45",
        ["crop"]="M24 44V19M5 43H44M24 29Q2 33 4 13Q21 10 24 29M24 22Q23 3 44 4Q43 24 24 22M24 29L12 19M24 21L36 11",
        ["grade"]="M24 3L42 17L24 45L6 17ZM6 17H42M24 3L16 17L24 45L32 17Z",
        ["compare"]="M4 13H40L31 4M44 35H8L17 44M4 19V29M44 19V29",
        ["arrow"]="M8 24L40 24M28 12L40 24L28 36",
        ["arrowleft"]="M40 24L8 24M20 12L8 24L20 36",
        ["up"]="M24 40L24 8M12 20L24 8L36 20",
        ["down"]="M24 8L24 40M12 28L24 40L36 28",
        ["open"]="M13 35L35 13M18 13L35 13L35 30",
        ["shift"]="M24 6L42 25L32 25L32 41L16 41L16 25L6 25Z",
        ["busy"]="M24 6A18 18 0 1 1 6 24",
        ["dot"]="M24 14A10 10 0 1 1 23.9 14Z"
    };
    // Körper, die sich nicht aus geschlossenen Teilpfaden der Linie ergeben.
    internal static readonly Dictionary<string,string> Bodies=new(){
        ["look"]="M10 4L10 38.5L19 30.5L25.3 44.5L31 42L24.9 28.3L37 28.3Z",
        ["hoe"]="M15.4 21.4L29.1 31.4L24.4 37.9Q19.7 44.4 11.1 41.8Q6 34.4 10.7 27.9Z",
        ["sow"]="M10 8.6L33.8 5.7L38.2 41.4L14.4 44.3Z",
        ["water"]="M17 19L35 19L35 38Q35 41 32 41L20 41Q17 41 17 38Z",
        ["weed"]="M24 25Q18.5 14 24 4Q29.5 14 24 25M24 25Q13 24 6 13Q17.5 12.5 24 25M24 25Q35 24 42 13Q30.5 12.5 24 25",
        ["feed"]="M18 7L30 7L28.5 13.5Q38 20.5 37 36Q36.5 43 24 43Q11.5 43 11 36Q10 20.5 19.5 13.5Z",
        ["harvest"]="M8 22L11.5 38.5Q12.3 42 16 42L32 42Q35.7 42 36.5 38.5L40 22Z",
        ["build"]="M5 32L43 32L43 42L5 42ZM14.5 22L33.5 22L33.5 32L14.5 32ZM6.5 15.5L36.5 5L38.5 10.5L8.5 21Z",
        ["land"]="M3 32L24 20.5L45 32L24 43.5ZM24 5L38 10.5L24 16.5",
        ["shop"]="M5 18L10 7L38 7L43 18Q43 23.5 36.7 23.5Q30.4 23.5 30.4 18Q30.4 23.5 24 23.5Q17.6 23.5 17.6 18Q17.6 23.5 11.3 23.5Q5 23.5 5 18Z",
        ["home"]="M8 20L24 7L40 20V42H8Z",
        ["jobs"]="M8 9H40V44H8Z",
        ["cash"]="M5 25C5 18 25 18 25 25V38C25 45 5 45 5 38ZM20 10C20 3 43 3 43 10V31Q43 36 25 36V25Q25 20 20 19Z",
        ["supply"]="M4 14L21 6L44 11V33L28 42L4 36Z",
        ["find"]="M34 19A15 15 0 1 1 4 19A15 15 0 1 1 34 19Z",
        ["truck"]="M2 33V10H28V18H39L46 27V34H2Z",
        ["book"]="M24 12Q14 5 3 9V39Q14 35 24 42Q34 35 45 39V9Q34 5 24 12Z",
        ["study"]="M15 27Q22 23 27 27L36 29L42 39Q44 44 38 44H11Q4 44 5 40Z",
        ["sun"]="M35 24A11 11 0 1 1 13 24A11 11 0 1 1 35 24Z"
    };
    // Vereinfachte Fassungen für Größen bis 22 Punkt.
    internal static readonly Dictionary<string,string> Simple=new(){
        ["sow"]="M10 8.6L33.8 5.7L38.2 41.4L14.4 44.3ZM10.9 16L34.8 13.1M25.7 37.9L24.4 27M24.7 30Q15.9 31.5 14.3 22.7Q23.1 21.1 24.7 30M24.4 27.5Q33.4 26.9 32.8 17.9Q23.8 18.5 24.4 27.5",
        ["water"]="M17 19L35 19L35 38Q35 41 32 41L20 41Q17 41 17 38ZM17 35L7 21M3.5 23.5L10.5 18.5M35 23C45 23 45 37 35 37M21 19C21 10 31 10 31 19",
        ["weed"]="M24 25Q18.5 14 24 4Q29.5 14 24 25M24 25Q13 24 6 13Q17.5 12.5 24 25M24 25Q35 24 42 13Q30.5 12.5 24 25M24 25Q26.5 31 23.5 36Q21.5 40.5 24.5 45M5 30L16 30M32 30L43 30",
        ["feed"]="M18 7L30 7L28.5 13.5Q38 20.5 37 36Q36.5 43 24 43Q11.5 43 11 36Q10 20.5 19.5 13.5ZM19.5 13.5L28.5 13.5M24 37C17 34 17 27 20.5 22.5C28 25 30 32 24 37",
        ["harvest"]="M5 22L43 22M8 22L11.5 38.5Q12.3 42 16 42L32 42Q35.7 42 36.5 38.5L40 22M13 22C13 3 35 3 35 22M9.8 31L38.2 31",
        ["build"]="M5 32L24 32L24 42L5 42ZM24 32L43 32L43 42L24 42M14.5 21L33.5 21L33.5 32L14.5 32ZM7 14L37 5",
        ["shop"]="M5 18L10 7L38 7L43 18Q43 23.5 36.7 23.5Q30.4 23.5 30.4 18Q30.4 23.5 24 23.5Q17.6 23.5 17.6 18Q17.6 23.5 11.3 23.5Q5 23.5 5 18ZM9 24L9 42M39 24L39 42M5 42L43 42"
    };
    static readonly HashSet<string> Solid=["more","leaf","drop","dot","star"];
    internal static int Grade(float size)=>size<=22?0:size<=34?1:2;
    static readonly string[] Weights=["3.5","2.8","2.3"];
    readonly Dictionary<(string key,int grade),ImageTexture> masks=[];
    internal static string Body(string key){
        if(Solid.Contains(key))return "";
        if(Bodies.TryGetValue(key,out var body))return body;
        // Ohne eigene Angabe füllen die geschlossenen Teilpfade der Linie.
        var parts=Paths[key].Split('M',StringSplitOptions.RemoveEmptyEntries);
        return string.Concat(parts.Where(p=>p.TrimEnd().EndsWith('Z')).Select(p=>"M"+p));
    }
    internal static string Svg(string key,int grade){
        string line=grade==0&&Simple.TryGetValue(key,out var plain)?plain:Paths[key];
        string body=Body(key);
        string fill=Solid.Contains(key)?"white":"none";
        return "<svg xmlns='http://www.w3.org/2000/svg' width='48' height='48' viewBox='0 0 48 48'>"+
            (body==""?"":$"<path fill='white' fill-opacity='.2' stroke='none' d='{body}'/>")+
            $"<path stroke='white' stroke-linecap='round' stroke-linejoin='round' stroke-width='{Weights[grade]}' fill='{fill}' d='{line}'/></svg>";
    }
    internal Texture2D Get(string key,float size){
        int grade=Grade(size);
        if(masks.TryGetValue((key,grade),out var mask))return mask;
        using var img=new Image();
        if(img.LoadSvgFromString(Svg(key,grade),grade==0?2:4)!=Error.Ok)throw new System.IO.InvalidDataException("Linienzeichen "+key);
        img.FixAlphaEdges();img.GenerateMipmaps();
        return masks[(key,grade)]=ImageTexture.CreateFromImage(img);
    }
}
