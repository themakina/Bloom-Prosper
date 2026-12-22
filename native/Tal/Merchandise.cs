using Godot;  // ↳ Importiert Godot
using static System.MathF;  // ↳ Importiert System.MathF
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    // One retail catalogue per process. Materials and meshes can be retained
    // across loads, while actual stock counts always belong to the new farm.
    static readonly Dictionary<string,ArrayMesh> assortment=[];  // ↳ Initialisiert assortment mit []
    static readonly Dictionary<(string,int),ArrayMesh> installations=[];  // ↳ Initialisiert installations mit []
    static readonly Dictionary<CartSize,ArrayMesh> carts=[];  // ↳ Initialisiert carts mit []
    static ArrayMesh? caster;  // ↳ Legt caster vom Typ ArrayMesh? an
    internal static ArrayMesh Wheel()  // ↳ Definiert Wheel mit Rückgabetyp ArrayMesh
    {  // ↳ Beginn von Wheel
        if(caster!=null)return caster;  // ↳ Liefert caster, falls caster!=null
        var b=new Builder();  // ↳ Initialisiert b mit ein neues Objekt vom Typ Builder
        b.Caster();  // ↳ Ruft b.Caster auf
        return caster=b.Finish();  // ↳ Liefert caster=b.Finish()
    }  // ↳ Ende von Wheel

    // The farm's illustrated crop cards also identify the packet in the
    // aisle, cart and dispatch stack. One extra printed face per seed type.
    static Shader? lithography;  // ↳ Legt lithography vom Typ Shader? an
    static readonly HashSet<string> drawings=["tomato","radish","carrot","lettuce","pumpkin","berry","lavender","sunflower"];  // ↳ Initialisiert drawings mit ["tomato","radish","carrot","lettuce"…
    static readonly Dictionary<string,Texture2D> seedImages=[];  // ↳ Einzel- und Großpackungen teilen sich eine Druckvorlage pro Art.
    static string SeedDrawing(string key){  // ↳ Zeichnet die Arten ohne vorhandenes Kartenbild in einem gemeinsamen Rahmen von 64 Punkten.
        static string Paint(string ink,string body)=>$"<path fill='#{ink}' d='{body}'/>";  // ↳ Geschlossene Farbflächen halten Früchte auch in der Regalansicht erkennbar.
        static string Line(string ink,string marks)=>$"<path fill='none' stroke='#{ink}' stroke-width='2' d='{marks}'/>";  // ↳ Feine Linien ergänzen Blattadern und Fruchtstruktur.
        static string Peas(int x,int y,int r)=>$"<circle cx='{x}' cy='{y}' r='{r}' fill='#c7df60' stroke='#447334' stroke-width='1.4'/>";  // ↳ Die Körner liegen in der geöffneten Hülse.
        const string leaf="438052",lime="9bc858",light="e4ed99",dark="235948";  // ↳ Wiederkehrende Druckfarben verbinden die unterschiedlichen Pflanzenbilder.
        string Leaf(string path)=>Paint(leaf,path);  // ↳ Das mittlere Blattgrün bildet den Grundton der Kräuter.
        string Vein(string path)=>Line(light,path);  // ↳ Helle Rippen folgen der Form des jeweiligen Blatts.
        return key switch{  // ↳ Form, Farbe und Anschnitt orientieren sich am Erntegut.
            "paprika"=>Paint("96241f","M31 18C17 8 5 18 10 38Q12 60 25 54Q32 61 41 54Q54 57 55 31Q56 11 38 16Z")+  // ↳ Breite Blockpaprika mit drei gerundeten Fruchtkammern.
                Paint("df3924","M30 19C8 8 8 28 14 46Q18 55 24 51L39 49Q48 56 52 33Q55 13 35 19Z")+  // ↳ Die beiden Schultern enden oberhalb der mittleren Kammer.
                Paint("f1532c","M23 27Q31 14 40 25L38 46Q36 58 27 52Q22 45 23 27Z")+Line("ffb77c","M15 30Q14 23 19 21M27 34Q26 26 31 25")+  // ↳ Licht an der gewölbten Schale.
                Leaf("M19 18L28 15Q30 8 38 5L41 9Q34 10 34 16L45 18L35 19L31 23L28 19Z")+Line("9cc451","M31 16Q32 10 38 7"),  // ↳ Grüner Kelch mit kurzem Stiel.
            "chili"=>Paint("558537","M14 18Q28 9 30 25Q32 45 23 57Q25 37 15 29Q10 25 14 18Z")+Line("b9d65b","M18 20Q25 19 26 28")+  // ↳ Schmale grüne Schote hinter der reifen Cayenne.
                Paint("a91d20","M42 14Q57 10 54 28Q50 49 9 57Q34 43 37 25Q37 17 42 14Z")+  // ↳ Spitze und gebogene Silhouette bleiben auch aus der Entfernung erkennbar.
                Paint("eb3923","M42 17Q55 12 49 29Q43 44 19 52Q37 40 39 26Z")+Line("ffad70","M42 27Q43 20 47 20M40 32L37 36")+  // ↳ Heller Streifen auf der roten Schote.
                Paint(dark,"M12 22L15 17Q13 11 9 10L11 7Q18 9 19 16L26 17L20 20L19 24L16 21ZM38 18L44 13L50 11L54 5L57 7L53 14L55 20L48 16L44 19L44 16Z"),  // ↳ Unterschiedlich gerichtete Stiele.
            "chard"=>Leaf("M30 49Q7 43 11 33Q1 20 16 16Q17 1 32 9Q49 1 50 16Q66 20 52 35Q54 46 30 49Z")+  // ↳ Das gewellte Mangoldblatt umschließt den roten Stiel.
                Paint("d94b52","M24 58L32 12L35 59Z")+Line("ed8070","M29 36L16 24M32 29L45 16M30 41L48 32"),  // ↳ Rote Seitenadern setzen den Stiel fort.
            "beet"=>Leaf("M30 27Q1 17 18 6Q29 4 30 27M33 27Q31 4 52 5Q58 18 33 27")+  // ↳ Zwei Blätter wachsen aus dem Rübenkopf.
                Paint("933055","M28 21C-1 18 9 52 29 53L37 61L35 53C58 48 61 17 34 22Z")+Line("df6b7e","M17 35Q16 27 26 27M31 25L42 11"),  // ↳ Rote Bete läuft in eine feine Wurzel aus.
            "spinach"=>Leaf("M31 55Q-5 49 13 21Q35 -9 49 17Q57 26 51 31L58 45Q49 54 31 55Z")+  // ↳ Das Spinatblatt hat einen langen Rücken und zwei seitliche Spitzen.
                Vein("M25 60L37 13M31 35L19 25M33 31L46 23M27 48L15 39M29 44L47 37"),  // ↳ Die helle Mittelrippe führt bis zum Stiel.
            "kale"=>Paint(dark,"M28 53Q8 58 14 46Q1 45 10 34Q-1 25 14 23Q5 12 25 15Q24 1 36 8Q48 0 49 18Q63 15 53 30Q67 37 51 40Q59 54 35 50Z")+  // ↳ Der Blattrand des Grünkohls ist stark gekraust.
                Line("88b776","M26 60L38 14M29 46L14 35M31 38L45 31L48 23M34 30L22 21M33 45L47 43"),  // ↳ Verzweigte Stiele verbinden die Blattlappen.
            "kohlrabi"=>Leaf("M30 40L17 18Q2 25 7 7Q23 3 21 16L33 30L31 14Q21 11 32 3Q42 9 36 16L36 28L45 15Q47 5 60 9Q60 24 48 19L37 40Z")+  // ↳ Die Blattstiele sitzen oben an der Kohlrabiknolle.
                Paint("9ebb59","M31 24C58 24 57 56 32 57C4 57 6 22 31 24Z")+Vein("M18 39Q18 31 30 29M16 45L19 48"),  // ↳ Helle Knolle mit Ansatz einer Blattnarbe.
            "pea"=>Leaf("M5 55Q15 6 54 11L60 5L56 17Q50 57 5 55Z")+Paint(lime,"M9 51Q21 20 53 15Q42 45 9 51Z")+  // ↳ Offene Erbsenschote in schräger Lage.
                Peas(18,43,5)+Peas(28,35,6)+Peas(38,26,6)+Peas(47,19,4)+Vein("M13 52Q46 50 53 23"),  // ↳ Die vier Körner folgen der Hülse.
            "bean"=>Leaf("M9 54Q31 44 27 19L31 9Q47 48 9 54M24 58Q52 44 34 9L41 12Q65 45 24 58Z")+  // ↳ Zwei lange grüne Bohnen hängen an einem Stiel.
                Line("82b849","M19 47Q35 37 32 12L23 5M35 52Q55 37 37 13L32 12"),  // ↳ Die Bohnennaht bleibt auf der Außenseite sichtbar.
            "zucchini"=>Paint("35613a","M13 39Q31 30 43 14L52 21Q43 42 29 55C13 65 3 50 13 39Z")+  // ↳ Zucchini mit schmalem Hals und dickerem Fruchtende.
                Paint("9ab64c","M40 16L50 9L52 3L59 8L54 14L54 24Z")+Line("90ba5d","M16 48Q29 42 43 23M23 52Q35 45 47 24"),  // ↳ Die längs laufenden Streifen beginnen am Stiel.
            "basil"=>Leaf("M31 54Q-2 52 6 25Q32 25 31 54M33 39Q35 8 59 18Q62 40 33 39Z")+  // ↳ Basilikum hat gegenständige Blätter.
                Paint("82bc50","M31 34Q9 20 23 4Q43 11 31 34Z")+Vein("M34 60L31 30L25 14M32 51L14 35M32 38L51 23"),  // ↳ Die junge Spitze öffnet sich über dem Blattpaar.
            "chive"=>Leaf("M27 59L9 17L32 52L28 7L36 51L53 19L38 59Z")+Line(dark,"M32 59L44 17M34 59L17 26")+  // ↳ Schlanke Schnittlauchröhren stehen im Büschel.
                Paint("985aaa","M30 18L34 12L34 6L41 7L46 3L49 8L56 9L54 15L58 20L51 23L48 29L41 26L34 27L34 21Z")+Line("e9bad3","M42 10L39 14M49 14L46 19M39 20L42 22"),  // ↳ Der violette Blütenball sitzt auf einem eigenen Stängel.
            "cucumber"=>Paint("33785a","M7 43Q21 17 46 9C57 4 63 18 54 24L20 55C13 62 2 53 7 43Z")+  // ↳ Abgerundete Gurke mit ungleichmäßigem Rand.
                Line("9ac760","M12 43Q25 24 47 14M18 47L19 45M24 36L25 34M34 34L35 33M42 24L44 22M49 19L50 19"),  // ↳ Kurze Punkte und Lichtkante zeichnen die Schale.
            "onion"=>Paint("cb7c36","M24 8Q33 19 14 29C-3 49 30 66 49 51Q65 35 42 23Q33 18 36 6L31 12Z")+  // ↳ Die gelbe Zwiebel trägt einen trockenen Hals.
                Line("ffe39b","M27 23Q9 40 23 49M32 26Q28 43 32 51M39 25Q54 37 42 50")+Line("9e6138","M31 55L25 60M34 55L36 60"),  // ↳ Bogenlinien kennzeichnen die Schichten.
            "garlic"=>Paint("ae819c","M24 56Q2 52 8 36Q10 28 24 24L34 4L40 8L35 24Q59 26 57 43Q55 57 24 56Z")+  // ↳ Violette Haut fasst die einzelnen Zehen zusammen.
                Paint("f5e1be","M17 51Q4 39 25 28Q17 37 17 51M23 52Q21 32 32 27Q44 39 35 54ZM40 52Q46 40 38 29Q62 43 40 52Z"),  // ↳ Drei helle Zehen sind am Knoblauch erkennbar.
            "lambslettuce"=>Leaf("M32 38C-1 45 -1 19 13 18Q26 16 32 38M32 38C30 4 54 1 57 18Q57 31 32 38M32 38C67 24 65 56 45 51Z")+  // ↳ Die Löffelblätter des Feldsalats bilden eine Rosette.
                Paint(lime,"M32 38C6 28 21 -3 34 9Q44 19 32 38M32 38C11 31 5 62 24 57Q35 54 32 38Z")+Vein("M19 49L32 38L47 20M32 38L30 18"),  // ↳ Die Blattpaare laufen zum Zentrum.
            "parsley"=>Leaf("M16 58L28 34L12 31L4 18L13 20L10 9L23 16L29 6L35 20L48 4L48 12L60 9L54 24L41 29L56 31L59 42L50 41L50 50L36 47L31 39L20 60Z")+  // ↳ Die Blattspitzen der Petersilie sind tief eingeschnitten.
                Vein("M20 56L31 35L48 17M30 36L17 23M33 33L48 40M30 32L28 20"),  // ↳ Vom Hauptstiel gehen drei Blattgruppen aus.
            "fennel"=>Line("568655","M25 43L19 13L9 9M32 46L37 6M28 26L13 19M34 26L51 10M40 44L48 21L58 18M43 33L54 30")+  // ↳ Feine Fenchelzweige über der Knolle.
                Paint("b3ca68","M30 58Q3 56 15 36L23 23L29 34L39 24L40 35L51 30Q60 57 30 58Z")+Vein("M26 33Q14 43 28 54M37 32Q41 47 34 54M45 39L40 51"),  // ↳ Die Blattbasen liegen schalenförmig übereinander.
            "broccoli"=>Paint("94ba56","M25 59L26 42L10 28L17 20L29 33L30 16L39 20L36 37L52 21L54 33L38 46L40 59Z")+  // ↳ Starker verzweigter Brokkolistrunk.
                Paint(dark,"M18 36Q1 39 6 23Q9 15 16 16Q18 3 35 9Q46 4 48 17Q65 16 58 33Q53 42 43 35Q31 45 18 36Z")+Line("579b54","M11 26Q14 18 21 24M24 16Q30 11 35 16M39 25Q48 18 53 25M23 31Q28 24 33 30"),  // ↳ Einzelne Röschen gliedern den Blütenkopf.
            "watermelon"=>Leaf("M5 18L59 18Q54 55 31 54Q9 51 5 18Z")+Paint("f7e2a4","M8 18H56Q51 48 31 49Q13 48 8 18Z")+  // ↳ Halbmond mit dunkler Schale und hellem Innenrand.
                Paint("d94648","M10 18H54Q49 45 31 46Q16 45 10 18Z")+Line("532d37","M19 26L20 29M27 34L28 36M33 25L33 29M40 35L41 32M46 25L45 27"),  // ↳ Dunkle Kerne kennzeichnen das rote Fruchtfleisch.
            "broadbean"=>Paint("849c46","M7 47Q1 35 16 29Q16 17 29 17Q36 3 53 11L60 6L55 16Q60 30 46 35Q40 49 28 45Q13 60 7 47Z")+  // ↳ Die breite Hülse der Ackerbohne wölbt sich über den Kernen.
                Paint("d8d98a","M10 40Q18 26 26 37Q30 49 16 48ZM23 27Q33 13 40 26Q41 39 28 34ZM36 17Q50 6 52 20Q54 30 42 26Z")+Line("6b592f","M15 41L19 38M27 29L32 25M42 20L46 17"),  // ↳ Die großen Bohnen tragen dunkle Nabelstreifen.
            "potato"=>Paint("a46a3e","M26 28C18 2 51 2 55 16C65 34 45 50 26 28Z")+Paint("d39d51","M6 39C10 22 42 14 46 38C54 60 2 66 6 39Z")+  // ↳ Zwei ungleich geformte Kartoffeln mit ockerfarbener Schale.
                Line("7e4a31","M16 39L18 38M29 46L32 45M35 32L36 34M43 14L46 16M52 22L50 24")+Line("f2cb81","M15 34Q20 27 29 28"),  // ↳ Kleine Augen und helle Schalenkante.
            "celery"=>Leaf("M24 34L7 28L6 14L14 16L18 8L23 17L27 6L39 4L40 16L52 9L50 18L59 20L53 32L38 36Z")+  // ↳ Das Selleriegrün fächert sich über der Knolle auf.
                Paint("b7a579","M14 44L19 33L23 34L22 26L31 32L38 27L39 34Q57 37 46 52L42 58L31 54L23 59Z")+Line("f5e1ab","M19 43Q27 37 35 40M28 49L31 48M40 45L43 43"),  // ↳ Helle Rippen und Wurzelansätze an der erdigen Schale.
            "mint"=>Paint("287b63","M31 35L20 34L23 31L13 30L14 23L7 18L11 8L24 8L23 13L30 14L29 20L36 23ZM35 39L39 25L45 25L47 19L59 18L57 32L53 32L51 41L44 38L39 44Z")+  // ↳ Gezähnte Minzblätter sitzen sich paarweise gegenüber.
                Paint("65ad67","M31 48L20 53L18 49L8 49L5 37L16 36L17 40L25 39Z")+Vein("M30 57L34 34L15 14M33 41L53 24M31 47L14 42M23 23L23 17"),  // ↳ Die hellen Nerven verbinden Blätter und Spross.
            "romanesco"=>Leaf("M8 58Q3 45 17 44L32 53L47 44Q61 45 56 58Z")+Paint("a6c64c","M32 5L51 47Q32 55 13 47Z")+  // ↳ Spitzer Romanescokopf über einem Blattkranz.
                Paint("cde274","M32 9L38 21L26 21ZM24 25L30 35L18 35ZM40 25L46 35L34 35ZM32 33L38 44L26 44ZM19 38L24 46L14 46ZM45 38L50 46L40 46Z")+  // ↳ Die Röschen stehen selbst wieder als kleine Spitzen.
                Line("6f9a35","M32 5L32 51M22 24Q32 31 42 24M16 37Q32 46 48 37"),  // ↳ Spirallinien gliedern den Kegel.
            "oilradish"=>Leaf("M30 31Q9 29 7 9Q25 7 30 31M34 31Q38 5 57 7Q55 29 34 31")+Vein("M30 31L13 12M34 31L52 11")+  // ↳ Zwei raue Rettichblätter.
                Paint("eef0e4","M26 31Q32 27 38 31L34 59Q32 63 30 59Z")+Paint("9cc45a","M26 31Q32 27 38 31L37 37Q32 34 27 37Z")+  // ↳ Lange weiße Pfahlwurzel mit grüner Schulter.
                Line("b9b8a8","M29 42L31 43M33 48L35 49M30 54L31 55")+  // ↳ Feine Seitenwurzeln an der Rübe.
                "<circle cx='49' cy='41' r='3.4' fill='#efe6f5'/><circle cx='54' cy='47' r='3' fill='#e2d3ef'/><circle cx='47' cy='50' r='2.6' fill='#f4eef8'/>",  // ↳ Helle Blüten der Zwischenfrucht.
            "phacelia"=>Leaf("M30 60Q28 45 20 41Q8 41 6 31Q16 31 22 37Q20 27 12 21Q22 19 28 31L30 60Z")+  // ↳ Gefiedertes Phaceliablatt links.
                Leaf("M34 60Q36 47 44 43Q56 43 58 33Q48 33 42 39Q44 29 52 23Q42 21 36 33L34 60Z")+Line(dark,"M32 60L32 27Q32 15 42 11Q50 9 50 17")+  // ↳ Rechts ein zweites Blatt, der Blütenstand rollt sich ein.
                "<circle cx='32' cy='27' r='3.4' fill='#7b78d6'/><circle cx='33' cy='20' r='3.4' fill='#8f8ce0'/><circle cx='37' cy='14' r='3.4' fill='#7b78d6'/>"+  // ↳ Blauviolette Blüten entlang der Wickel.
                "<circle cx='43' cy='11' r='3.2' fill='#8f8ce0'/><circle cx='48' cy='12' r='3' fill='#7b78d6'/><circle cx='50' cy='17' r='2.6' fill='#a9a6ec'/>",  // ↳ Die jüngsten Blüten sitzen am eingerollten Ende.
            "aubergine"=>Line(dark,"M17 17L9 7")+Paint("3d1f4a","M20 22Q34 14 48 30Q60 48 46 56Q34 62 24 48Q14 34 20 22Z")+  // ↳ Längliche, dunkelviolette Aubergine am kurzen Stiel.
                Paint("5b3470","M24 26Q34 20 44 32Q52 44 44 50Q36 54 28 44Z")+Line("9a7ab0","M28 30Q34 26 40 31")+  // ↳ Glanzlicht auf der glatten Schale.
                Leaf("M13 21L21 13L31 17L27 23L19 29Z")+Line(dark,"M18 22L25 19"),  // ↳ Grüner Kelch über der Schulter der Frucht.
            "leek"=>Leaf("M27 33L13 3L21 5L31 31Z")+Leaf("M37 33L51 3L43 5L33 31Z")+Paint(dark,"M30 33L29 1L35 3L35 33Z")+  // ↳ Breite Lauchblätter fächern sich aus dem Schaft.
                Paint("eef0dc","M26 60L26 32L38 32L38 60Q32 63 26 60Z")+Paint("b7d08a","M26 32L38 32L38 38L26 38Z")+  // ↳ Weißer Schaft mit grünem Übergang.
                Line("c9c7b0","M28 60L26 63M32 61L32 64M36 60L38 63"),  // ↳ Kurze Wurzeln am Fuß der Stange.
            "parsnip"=>Leaf("M30 21Q22 9 14 6Q15 17 30 23Z")+Leaf("M34 21Q40 7 50 4Q51 17 34 23Z")+Vein("M30 21L18 9M34 21L46 8")+  // ↳ Gefiedertes Laub über der Rübe.
                Paint("e8dcb0","M22 21Q32 16 42 21L34 58Q32 62 30 58Z")+  // ↳ Cremeweiße, spitz zulaufende Pastinake.
                Line("b8a878","M27 30L31 31M33 38L36 38M29 44L32 45M31 51L33 52"),  // ↳ Feine Querringe auf der Schale.
            "scorzonera"=>Leaf("M30 23L20 3L26 5L32 21Z")+Leaf("M34 23L46 5L40 5L32 21Z")+  // ↳ Schmale, grasartige Blätter.
                Paint("2a2420","M28 23L36 23L34 60Q32 63 30 60Z")+Line("5a5048","M31 32L30 34M34 40L35 42M31 48L30 50")+  // ↳ Lange schwarze Wurzel mit feinen Rissen.
                "<circle cx='14' cy='14' r='5.5' fill='#f2c537'/><circle cx='14' cy='14' r='2' fill='#c99a1c'/>",  // ↳ Gelbe Korbblüte der Schwarzwurzel.
            "radicchio"=>Paint("6b1430","M10 38Q8 18 32 14Q56 18 54 38Q52 56 32 58Q12 56 10 38Z")+  // ↳ Runder, dunkelroter Kopf.
                Paint("9a2246","M16 38Q16 24 32 20Q48 24 48 38Q46 50 32 52Q18 50 16 38Z")+  // ↳ Hellere innere Blätter.
                Line("f2e6ea","M32 56L32 22M32 40L20 28M32 40L44 28M32 48L22 42M32 48L42 42"),  // ↳ Weiße Blattrippen kennzeichnen den Radicchio.
            "rose"=>Line(dark,"M32 34L30 62")+Leaf("M30 50Q18 44 13 52Q22 58 30 53Z")+Leaf("M31 45Q42 38 49 44Q42 52 31 48Z")+  // ↳ Stiel mit zwei Rosenblättern.
                Paint("a3172d","M32 6Q50 8 50 22Q50 36 32 38Q14 36 14 22Q14 8 32 6Z")+Paint("d6334a","M32 12Q44 14 44 23Q42 32 32 32Q22 32 20 23Q22 14 32 12Z")+  // ↳ Gefüllte rote Blüte.
                Line("7a0f22","M26 20Q32 14 38 20Q36 28 30 26Q28 22 32 21"),  // ↳ Die eingerollten inneren Blütenblätter.
            "lily"=>Line(dark,"M32 62L32 24")+Leaf("M32 52Q20 48 15 38Q26 40 32 47Z")+Leaf("M32 44Q44 40 49 30Q38 32 32 39Z")+  // ↳ Hoher Stiel mit schmalen Blättern.
                Paint("f7f4ea","M30 26Q22 16 8 14Q14 8 24 10Q28 4 32 2Q36 4 40 10Q50 8 56 14Q42 16 34 26Z")+  // ↳ Weiße Trichterblüte der Madonnenlilie.
                Line("d9d2bc","M32 24L32 6M30 22L16 12M34 22L48 12")+Line("e2a92a","M32 20L27 10M32 20L37 10"),  // ↳ Blütenadern und gelbe Staubgefäße.
            "zinnia"=>Line(dark,"M32 36L32 62")+Leaf("M32 53Q20 51 15 43Q26 43 32 49Z")+  // ↳ Kräftiger Stiel mit einem Blatt.
                Paint("e0584a","M32 6L38 14L48 10L46 20L56 24L48 30L54 38L44 38L40 48L32 42L24 48L20 38L10 38L16 30L8 24L18 20L16 10L26 14Z")+  // ↳ Äußerer Kranz der gefüllten Zinnie.
                Paint("f08a5d","M32 14L36 20L42 18L41 24L47 27L41 30L43 35L37 34L34 40L32 36L30 40L27 34L21 35L23 30L17 27L23 24L22 18L28 20Z")+"<circle cx='32' cy='27' r='4' fill='#e9c53a'/>",  // ↳ Innerer Kranz und gelbe Mitte.
            "cosmos"=>Line(dark,"M32 34L32 62M32 50L18 40M32 46L46 38")+Line(lime,"M20 42L16 38M24 44L22 40M44 40L48 36M40 42L42 38")+  // ↳ Fein gefiederte Blätter des Schmuckkörbchens.
                Paint("e58bbd","M32 6Q38 14 32 26Q26 14 32 6ZM52 16Q46 24 34 27Q42 16 52 16ZM56 34Q46 36 35 30Q46 26 56 34ZM44 50Q36 42 33 31Q42 38 44 50ZM20 50Q22 38 31 31Q28 42 20 50ZM8 34Q16 26 29 30Q18 36 8 34ZM12 16Q22 16 30 27Q18 24 12 16Z")+  // ↳ Acht rosafarbene Zungenblüten.
                "<circle cx='32' cy='28' r='4.5' fill='#e8b52c'/>",  // ↳ Gelbe Scheibe in der Blütenmitte.
            _=>""  // ↳ Neue Kulturarten brauchen eine eigene Zeichnung und fallen bei der Sortimentsprüfung auf.
        };  // ↳ Die Karten der ursprünglichen Kulturen werden separat eingelesen.
    }  // ↳ Jede Zeichnung gehört eindeutig zu einem Saatgut.
    static Texture2D SeedImage(string crop){  // ↳ Erzeugt die Druckvorlage nur beim ersten Modell einer Art.
        if(seedImages.TryGetValue(crop,out var image))return image;  // ↳ Auch nach dem Laden bleibt die bestehende Textur verwendbar.
        if(drawings.Contains(crop))return seedImages[crop]=GD.Load<Texture2D>($"res://Art/{crop}.webp");  // ↳ Die vorhandenen Kartenbilder bleiben unverändert.
        var body=SeedDrawing(crop);  // ↳ Die übrigen Arten haben botanische Linienzeichnungen.
        using var paper=new Image();  // ↳ Gibt die Arbeitsfläche nach dem Hochladen frei.
        string print="<svg xmlns='http://www.w3.org/2000/svg' width='64' height='64' stroke-linecap='round' stroke-linejoin='round'>"+body+"</svg>";  // ↳ Alle Zeichnungen passen in dieselbe Druckfläche.
        if(body==""||paper.LoadSvgFromString(print,3)!=Error.Ok)return seedImages[crop]=GD.Load<Texture2D>("res://Art/seed.webp");  // ↳ Ein neuer, noch ungezeichneter Artikel bleibt benutzbar, die Sortimentsprobe meldet den Ersatz.
        paper.FixAlphaEdges();paper.GenerateMipmaps();  // ↳ Erhält farbige Ränder auch bei der Verkleinerung im Regal.
        return seedImages[crop]=ImageTexture.CreateFromImage(paper);  // ↳ Teilt dieselbe Auflösung mit der vergrößerten Produktansicht.
    }  // ↳ Die Druckvorlage ist unabhängig vom jeweiligen Bestand.
    static void PrintPacket(ArrayMesh mesh,string crop)  // ↳ Definiert die Aktion PrintPacket
    {  // ↳ Beginn von PrintPacket
        lithography??=new Shader{Code="""
            shader_type spatial;
            render_mode diffuse_burley;
            uniform sampler2D motif : source_color,filter_linear_mipmap_anisotropic,repeat_disable;
            void fragment(){
                vec2 page=UV*1.07-.035;
                vec4 ink=texture(motif,page);
                vec3 pulp=vec3(.923,.875,.763);
                float fleck=sin(dot(UV,vec2(71.,276.)))*sin(412.*UV.x);
                vec3 stock=OUTPUT_IS_SRGB?pulp:pow(pulp,vec3(2.2));
                ALBEDO=mix(stock,ink.rgb,.94*ink.a)*(.984+.016*fleck);
                ROUGHNESS=.74+.032*fleck;
                SPECULAR=.128;
            }
            """};  // ↳ Ende von Anfangswerte
        var art=new ShaderMaterial{Shader=lithography,ResourceName="Saatbild "+crop};  // ↳ Initialisiert art mit ein neues Objekt vom Typ ShaderMaterial
        art.SetShaderParameter("motif",SeedImage(crop));  // ↳ Alle Saatpackungen zeigen das passende Bild in der bedruckten Vorderfläche.
        var front=new Batch();  // ↳ Initialisiert front mit ein neues Objekt vom Typ Batch
        front.Add(new(-.082f,.199f,.004f),Z,new(0,0),Colors.White);  // ↳ Ergänzt new(-.082f,.199f,.004f) in front
        front.Add(new(.082f,.199f,.004f),Z,new(1,0),Colors.White);  // ↳ Ergänzt new(.082f,.199f,.004f) in front
        front.Add(new(.082f,.035f,.004f),Z,new(1,1),Colors.White);  // ↳ Ergänzt new(.082f,.035f,.004f) in front
        front.Add(new(-.082f,.035f,.004f),Z,new(0,1),Colors.White);  // ↳ Ergänzt new(-.082f,.035f,.004f) in front
        front.indices.AddRange([0,1,2,0,2,3]);  // ↳ Ruft front.indices.AddRange mit [0,1,2,0,2,3] auf
        front.Attach(mesh,Coat.Linen);  // ↳ Ruft front.Attach auf
        mesh.SurfaceSetMaterial(mesh.GetSurfaceCount()-1,art);  // ↳ Ruft mesh.SurfaceSetMaterial auf
    }  // ↳ Ende von PrintPacket

    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        public void Caster()  // ↳ Definiert die Aktion Caster
        {  // ↳ Beginn von Caster
            Turn(-X*.029f,X*.029f,.078f,.078f,new("283236"),Coat.Iron,16);  // ↳ Ruft Turn auf
            Turn(-X*.032f,X*.032f,.054f,.054f,silver,Coat.Iron,12);  // ↳ Ruft Turn auf
            Turn(-X*.038f,X*.038f,.018f,.018f,graphite,Coat.Iron,10);  // ↳ Ruft Turn auf
            for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
                float a=k*Mathf.Pi*.5f;  // ↳ Initialisiert a mit k*Mathf.Pi*.5f
                var axle=Y*Cos(a)+Z*Sin(a);  // ↳ Initialisiert axle mit Y*Cos(a)+Z*Sin(a)
                var p=axle*.036f;  // ↳ Initialisiert p mit axle*.036f
                Turn(p-X*.033f,p+X*.033f,.009f,.009f,k==0?saffron:iron,Coat.Iron,5);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Caster

        // Sewn, pinched shoulders and a reinforced base. A section of the seam
        // is left turned out. Use the pack volume to distinguish feed from soil.
        void Sack(SupplyItem item)  // ↳ Definiert die Aktion Sack
        {  // ↳ Beginn von Sack
            bool soil=item.Kind==SupplyKind.Garten;  // ↳ Initialisiert soil mit item.Kind==SupplyKind.Garten
            Color baseTint=soil?new("276351"):new("c78443");  // ↳ Initialisiert baseTint mit je nach soil entweder new("276351") oder new("c78443")
            float h=soil?.334f:.267f,w=soil?.102f:.091f;  // ↳ Legt h, w vom Typ float an
            float heft=Math.Clamp(item.Shelf/24f,.33f,1);  // ↳ Initialisiert heft mit den begrenzten Wert aus (item.Shelf/24f,.33f,1)
            h*=.86f+.14f*heft;  // ↳ Multipliziert h mit .86f+.14f*heft
            const int sides=12;  // ↳ Initialisiert sides mit 12
            Vector3 Point(int i,int j){  // ↳ Definiert die lokale Funktion Point
                float a=i*Mathf.Tau/sides;  // ↳ Initialisiert a mit i*Mathf.Tau/sides
                float r=j switch{0=>.83f,1=>1,2=>1.01f,3=>.88f,_=>.98f};  // ↳ Initialisiert r mit den passenden Fall für j
                float depth=j switch{0=>.72f,1=>.91f,2=>.86f,3=>.58f,_=>.053f};  // ↳ Initialisiert depth mit den passenden Fall für j
                float y=j switch{0=>.001f,1=>h*.148f,2=>h*.654f,3=>h*.848f,_=>h*.96f};  // ↳ Initialisiert y mit den passenden Fall für j
                return new Vector3(w*r*Cos(a),y+(j==3?.007f*Sin(3*a):0),depth*w*Sin(a)+.007f*Sin(j*1.8f)+.005f*Sin(4*a+j*.747f));  // ↳ Liefert ein neues Objekt vom Typ Vector3
            }  // ↳ Ende von Point
            for(int k=0;k<4;k++)for(int i=0;i<sides;i++){  // ↳ Wiederholt den Schritt, solange k<4
                var a=Point(i,k);var b=Point(i+1,k);  // ↳ Initialisiert a mit Point(i,k)
                var c=Point(i+1,k+1);var d=Point(i,k+1);  // ↳ Initialisiert c mit Point(i+1,k+1)
                Panel(Coat.Linen,Tone(baseTint,1+.055f*Cos(i*1.4f)),(a+b)*new Vector3(1,0,1),a,b,c,d,.88f);  // ↳ Ruft Panel auf
                if(k==1&&i<6){  // ↳ Führt den Zweig aus, wenn k==1&&i<6
                    var offset=(a+b)*new Vector3(.024f,0,.024f);  // ↳ Initialisiert offset mit (a+b)*new Vector3(.024f,0,.024f)
                    Panel(Coat.Linen,paper,offset,a.Lerp(d,.21f)+offset,b.Lerp(c,.21f)+offset,  // ↳ Ruft Panel auf
                        b.Lerp(c,.87f)+offset,a.Lerp(d,.87f)+offset);  // ↳ Übergibt b.Lerp(c,.87f)+offset
                }  // ↳ Ende von Bedingung k==1&&i<6
            }  // ↳ Ende von Zählschleife
            // Folded paper sack, piping and sewn seam.
            for(int j=1;j<=6;j++)  // ↳ Wiederholt den Schritt, solange j<=6
                Box((j-3.5f)*w*.27f,h*.975f,.0139f,.015f,.003f,.002f,baseTint,Coat.Linen);  // ↳ Ruft Box auf
            Box(0,h*.973f,.005f,w*2,.018f,.016f,paper,Coat.Linen);  // ↳ Ruft Box auf
            Box(0,h*.985f,.014f,w*2,.004f,.002f,baseTint,Coat.Linen);  // ↳ Ruft Box auf
            // Print the mark on the same facets as the curved paper band.
            Vector3 Mark(float x,float y){  // ↳ Definiert die lokale Funktion Mark
                float angle=Acos(Math.Clamp(x,-1,1))*sides/Mathf.Tau;  // ↳ Initialisiert angle mit Acos(Math.Clamp(x,-1,1))*sides/Mathf.Tau
                int i=(int)angle;  // ↳ Initialisiert i mit (int)angle
                var a=Point(i,1);var b=Point(i+1,1);  // ↳ Initialisiert a mit Point(i,1)
                var c=Point(i+1,2);var d=Point(i,2);  // ↳ Initialisiert c mit Point(i+1,2)
                return a.Lerp(d,y).Lerp(b.Lerp(c,y),angle-i)+(a+b)*new Vector3(.024f,0,.024f)+Z*.0018f;  // ↳ Liefert a.Lerp(d,y).Lerp(b.Lerp(c,y),angle-i)+(a+b…
            }  // ↳ Ende von Mark
            if(!soil){  // ↳ Weizen erkennt man an der Ähre, Kompost am Keimling.
                for(int n=0;n<4;n++)foreach(int side in new[]{-1,1}){  // ↳ Gegenständige Ährchen entlang des Halms.
                    float y=.33f+.11f*n;  // ↳ Verteilt die Körner auf dem gewölbten Etikett.
                    Panel(Coat.Linen,baseTint,Z,Mark(0,y),Mark(.26f*side,y+.15f),Mark(.22f*side,y+.04f));  // ↳ Jede Spitze folgt der Sackoberfläche.
                }  // ↳ Ende der Ährenhälften.
                Panel(Coat.Linen,baseTint,Z,Mark(-.025f,.25f),Mark(.025f,.25f),Mark(.025f,.79f),Mark(-.025f,.79f));return;  // ↳ Schmaler Mittelhalm.
            }  // ↳ Ende des Futteretiketts.
            for(int i=-1;i<=1;i+=2){  // ↳ Wiederholt den Schritt, solange i<=1
                Panel(Coat.Linen,baseTint,Z,Mark(0,.42f),Mark(i*.44f,.689f),Mark(i*.173f,.473f),Mark(0,.37f));  // ↳ Ruft Panel auf
                for(int j=0;j<2;j++){  // ↳ Wiederholt den Schritt, solange j<2
                    float y=.729f+.061f*j;  // ↳ Initialisiert y mit .729f+.061f*j
                    float width=i*(.4f-.12f*j);  // ↳ Initialisiert width mit i*(.4f-.12f*j)
                    Panel(Coat.Linen,baseTint,Z,Mark(0,y),Mark(width,y),Mark(width,y+.025f),Mark(0,y+.025f));  // ↳ Ruft Panel auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            Panel(Coat.Linen,baseTint,Z,Mark(-.039f,.25f),Mark(.039f,.25f),Mark(.039f,.58f),Mark(-.039f,.58f));  // ↳ Ruft Panel auf
        }  // ↳ Ende von Sack

        void Packet(SupplyItem item)  // ↳ Definiert die Aktion Packet
        {  // ↳ Beginn von Packet
            string key=Valley.SeedOf(item.Key);  // ↳ Initialisiert key mit Valley.SeedOf(item.Key)
            bool bulk=item.Kind==SupplyKind.Großpackungen;  // ↳ Initialisiert bulk mit item.Kind==SupplyKind.Großpackungen
            var tint=new Color(key switch{  // ↳ Initialisiert tint mit ein neues Objekt vom Typ Color
                "tomato"=>"cd402d","radish"=>"d24458","carrot"=>"f58b2e","beet"=>"8c3658",  // ↳ Für "tomato" gilt "cd402d"
                "berry"=>"cd2b44","chive"=>"9775af","lavender"=>"8a73b1","kohlrabi"=>"94b755",  // ↳ Für "berry" gilt "cd2b44"
                "pumpkin"=>"e57831","sunflower"=>"edaf26","bean"=>"639450","zucchini"=>"417050",  // ↳ Für "pumpkin" gilt "e57831"
                "pea"=>"82ae39","lettuce"=>"7dab55","spinach"=>"457e55","chard"=>"b83f53",  // ↳ Für "pea" gilt "82ae39"
                "kale"=>"3c7357","cucumber"=>"4d7d3b","onion"=>"c79a52","garlic"=>"b9ad97","lambslettuce"=>"6c9a48",  // ↳ Für "kale" gilt "3c7357"
                "parsley"=>"3f8a3c","fennel"=>"9fbf6b","broccoli"=>"3f6e3a","watermelon"=>"d2464f","broadbean"=>"8fa35a",  // ↳ Für "parsley" gilt "3f8a3c"
                "potato"=>"a87f4a","celery"=>"b5b47a","mint"=>"4fa585","rose"=>"b5304b","lily"=>"d9cfae","zinnia"=>"d1314f","cosmos"=>"e27fb0",  // ↳ Für "potato" gilt "a87f4a", Schnittblumen tragen ihre Blütenfarbe
                "paprika"=>"c8321e","chili"=>"a8231a","aubergine"=>"4b2a4f",  // ↳ Paprika und Chili tragen ein kräftiges Rot, die Aubergine ein dunkles Violett auf der Saattüte.
                "leek"=>"4f7d4a","parsnip"=>"d6c79a","scorzonera"=>"5a4a3e","radicchio"=>"8c2440",  // ↳ Lauch Blaugrün, Pastinake Creme, Schwarzwurzel Dunkelbraun, Radicchio Weinrot auf der Saattüte.
                "romanesco"=>"8fb446","oilradish"=>"7f9c5a","phacelia"=>"6f72c4",_=>"4e984e"});  // ↳ Romanesco, Ölrettich und Phacelia bekommen eigene Tüten
            float d=bulk?.143f:.034f;  // ↳ Initialisiert d mit je nach bulk entweder .143f oder .034f
            Box(0,.133f,-d*.5f,.175f,.264f,d,bulk?new("b89363"):paper,Coat.Linen);  // ↳ Ruft Box auf
            Box(0,.262f,-d*.5f,.18f,.024f,d+.003f,Tone(paper,.92f),Coat.Linen);  // ↳ Ruft Box auf
            Box(0,.231f,.002f,.176f,.049f,.004f,fir,Coat.Linen);  // ↳ Ruft Box auf
            Box(0,.015f,.003f,.176f,.023f,.005f,tint,Coat.Linen);  // ↳ Ruft Box auf
            // A folded seal, two registration bars and a hanging slot.
            Box(0,.259f,.005f,.036f,.009f,.004f,graphite,Coat.Linen);  // ↳ Ruft Box auf
            if(bulk){  // ↳ Auf der breiten Packung steht ein Korn für jede der sechs enthaltenen Portionen.
                for(int j=0;j<6;j++){  // ↳ Der Abstand lässt die Anzahl auch aus der Nähe abzählen.
                    var seed=new Vector3((j-2.5f)*.023f,.231f,.005f);  // ↳ Legt die Körner in die grüne Kopfleiste.
                    Turn(seed,seed+Z*.002f,.0075f,.0075f,paper,Coat.Linen,8);  // ↳ Das helle Zeichen hebt sich von der dunklen Banderole ab.
                }  // ↳ Das Pflanzenbild darunter bleibt vollständig frei.
            }else for(int j=0;j<3;j++)  // ↳ Bei der Einzelportion bleibt die bisherige Schriftleiste erhalten.
                Box(-.013f*j,.229f+.012f*j,.005f,.115f-.026f*j,.0043f,.002f,paper,Coat.Linen);  // ↳ Die Linien laufen zur Aufhängung hin schmaler zu.
        }  // ↳ Ende von Packet

        void ToolCard(string key){  // ↳ Eine gemeinsame Hängekarte trägt das echte Werkzeugprofil statt einer allgemeinen Schaufel.
            Box(0,.162f,0,.208f,.32f,.025f,graphite,Coat.Iron);  // ↳ Die Karte bleibt innerhalb des Regalfachs.
            Box(0,.303f,.014f,.207f,.035f,.005f,saffron,Coat.Linen);  // ↳ Kopfleiste in der Farbe der Werkzeugabteilung.
            Box(0,.304f,.018f,.042f,.009f,.005f,graphite,Coat.Iron);  // ↳ Dunkler Aufhängeschlitz direkt unter dem oberen Kartenrand.
            Vector3 P(float x,float y,float z=.04f)=>new(x*.001f,y*.001f,z);  // ↳ Die kleinen Werkzeugkonturen sind in Millimetern auf der Vorderseite angelegt.
            void Bar(float x,float y,float u,float v,float width,Color colour)=>  // ↳ Verbinder zwischen zwei Griff- oder Schneidenpunkten.
                Beam(P(x,y),P(u,v),width*.001f,.017f,colour,Coat.Iron);  // ↳ Gibt den flachen Profilen auch beim Drehen sichtbare Tiefe.
            void Pin(float x,float y,float radius,Color colour)=>Turn(P(x,y,.05f),P(x,y,.061f),radius*.001f,radius*.001f,colour);  // ↳ Bolzen und Nieten bleiben vor dem jeweiligen Profil sichtbar.
            void Grip(int height){  // ↳ Holzstiel mit farbiger Manschette und durchgehendem Rundgriff.
                Turn(P(0,16),P(0,height),.012f,.009f,oak,Coat.Timber);  // ↳ Der schlanke Schaft verjüngt sich zum Kopf.
                Turn(P(0,13),P(0,81),.018f,.015f,saffron);  // ↳ Ein breiteres Endstück unterscheidet die Griffseite.
                Turn(P(0,81),P(0,90),.015f,.015f,iron);  // ↳ Ein Metallring verbindet Griffschale und Schaft.
            }  // ↳ Ende des universellen Handgriffs.
            switch(key){  // ↳ Jedes erhältliche Handwerkzeug hat sein eigenes Profil, der Spaten bereits ein eigenes Modell.
                case "werk.schnur":  // ↳ Spule mit zwei Flanschen, Wicklungen und einem freien Ende.
                    Turn(P(0,145,.02f),P(0,145,.104f),.073f,.073f,oak,Coat.Linen,18);  // ↳ Sichtbarer zylindrischer Spulenkörper.
                    foreach(float z in new[]{.024f,.105f})Turn(P(0,145,z),P(0,145,z+.008f),.085f,.085f,saffron,Coat.Linen,20);  // ↳ Zwei Randteller halten die Wicklung zusammen.
                    for(int j=0;j<5;j++)Turn(P(0,145,.113f+j*.001f),P(0,145,.114f+j*.001f),.067f-j*.01f,.067f-j*.01f,j%2==0?oak:paper,Coat.Linen,20);  // ↳ Konzentrische Wickellagen.
                    Turn(P(0,145,.118f),P(0,145,.12f),.016f,.016f,graphite);  // ↳ Das innere Loch bleibt erkennbar.
                    Beam(P(60,98,.118f),P(83,28,.118f),.006f,.006f,paper,Coat.Linen);return;  // ↳ Das freie Schnurende liegt vor dem unteren Flansch.
                case "werk.pflueck":  // ↳ Obstpflücker mit Stofftasche und gezahnter Öffnung.
                    Grip(189);Turn(P(0,119,.061f),P(0,211,.061f),.038f,.059f,paper,Coat.Linen,14);  // ↳ Sammeltasche vor dem Griff.
                    Turn(P(0,208,.061f),P(0,220,.061f),.064f,.064f,saffron);  // ↳ Stabiler Sammelring.
                    for(int i=-2;i<=2;i++)Bar(i*22,218,i*25,261-Math.Abs(i)*4,7,saffron);return;  // ↳ Fünf Finger lösen den Apfel vom Ast.
                case "werk.pendel":  // ↳ Offene pendelnde Hacke.
                    Grip(181);Bar(-59,175,59,175,13,silver);  // ↳ Querjoch mit Lagerung an beiden Enden.
                    foreach(int i in new[]{-1,1}){Bar(i*55,175,i*76,247,10,aluminium);Pin(i*55,175,8,brass);}  // ↳ Gelenke und Seitenstreben.
                    Bar(-80,249,80,249,20,silver);Bar(-79,259,79,259,4,paper);return;  // ↳ Gerade geschärfte Arbeitskante.
                case "werk.schippe":  // ↳ Breites Blatt für loses Material.
                case "werk.pflanz":  // ↳ Schlanke zugespitzte Pflanzschaufel.
                    bool broad=key=="werk.schippe";int w=broad?71:43;  // ↳ Der Umriss bleibt auch in der Regalansicht unterschiedlich.
                    Grip(163);Bar(-w,175,w,175,35,silver);  // ↳ Breite Schulter am Ansatz.
                    Panel(Coat.Iron,silver,Z,P(-w,175),P(w,175),P(broad?w:12,258),P(broad?-w:-12,258));  // ↳ Blattbreite zum vorderen Ende hin.
                    if(!broad)Panel(Coat.Iron,aluminium,Z,P(-12,258),P(12,258),P(0,277));  // ↳ Spitze zum Einstechen in den Boden.
                    foreach(int i in new[]{-1,1})Bar(i*w,160,i*(broad?w:12),258,6,iron);  // ↳ Gefalzte Seitenränder.
                    Bar(0,155,0,225,7,aluminium);return;  // ↳ Prägesicke zur Verstärkung.
                case "werk.ernte":  // ↳ Gekreuzte Griffe und gebogene, kurze Schneiden.
                    foreach(int i in new[]{-1,1}){  // ↳ Beide Scherenhälften laufen auf demselben Gelenk.
                        Bar(i*54,23,0,154,19,aluminium);Bar(i*54,23,i*18,110,27,saffron);  // ↳ Gepolsterte Griffe auf Metallträgern.
                        Bar(0,154,i*25,229,15,silver);Bar(i*25,229,i*18,268,9,silver);  // ↳ Spitz zulaufende Scherenhälften.
                    }  // ↳ Ende der beiden Scherenhälften.
                    Pin(0,154,16,brass);return;  // ↳ Sichtbare Lagerschraube.
                case "werk.ratsche":  // ↳ Birnenförmiger Ratschenkopf mit Vierkant.
                    Grip(208);Turn(P(0,221),P(0,221,.076f),.047f,.043f,aluminium,Coat.Iron,14);  // ↳ Dicker Kopf über dem schlanken Schaft.
                    Box(0,.221f,.089f,.033f,.033f,.034f,iron,Coat.Iron);return;  // ↳ Der Mitnehmer steht über der Stirnfläche.
                case "werk.brause":  // ↳ Trichterförmiger Gießaufsatz mit Lochplatte.
                    Turn(P(0,150,.013f),P(0,150,.092f),.028f,.092f,fir);  // ↳ Anschluss und sich weitende Tülle.
                    Turn(P(0,150,.092f),P(0,150,.1f),.09f,.09f,brass,Coat.Iron,20);  // ↳ Messingfarbene Brauseplatte.
                    for(int i=-3;i<=3;i++)for(int j=-3;j<=3;j++)if(i*i+j*j<=10)  // ↳ Löcher liegen nur innerhalb des runden Kopfes.
                        Turn(P(i*23,150+j*23,.1f),P(i*23,150+j*23,.102f),.005f,.005f,graphite,Coat.Iron,6);return;  // ↳ Kontrastreiche Wasseraustritte.
                case "werk.baumsaege":  // ↳ Leicht geneigte Säge mit Einzelzähnen.
                    Bar(-58,25,-15,109,32,saffron);Bar(-15,109,68,263,31,silver);  // ↳ Griff und langes Sägeblatt.
                    for(int i=0;i<9;i++)Bar(-29+9*i,119+17*i,-42+9*i,119+17*i,8,aluminium);return;  // ↳ Freie Zahnreihe.
                case "werk.gabel":  // ↳ Vierkantige Zinken mit freiem Zwischenraum.
                    Grip(154);Bar(-66,156,66,156,19,silver);  // ↳ Der Schaft endet an der Zinkenschulter.
                    for(int i=-3;i<=3;i+=2)Turn(P(i*21,156),P(i*21,271),.009f,.003f,silver);return;  // ↳ Vier zum Ende verjüngte Spitzen.
                case "werk.sichel":  // ↳ Nach innen gekrümmter Halbmond.
                    Bar(-66,21,-66,141,23,oak);Bar(-66,21,-66,86,28,saffron);  // ↳ Der Versatz hält die Sichelmitte frei.
                    Vector3 arc=P(-66,141);  // ↳ Start am oberen Ende des Griffs.
                    for(int i=1;i<=14;i++){  // ↳ Kurze Segmente bilden den Bogen auch aus schräger Ansicht.
                        float angle=Mathf.Pi-i*.18f;var end=P(75*Cos(angle),141+110*Sin(angle));  // ↳ Gleichmäßige Winkelabstände mit elliptischem Radius.
                        Beam(arc,end,.026f-i*.0014f,.013f,silver,Coat.Iron);arc=end;  // ↳ Die Schneide verjüngt sich zur Spitze.
                    }return;  // ↳ Ende des Sichelbogens.
                case "werk.pinsel":  // ↳ Bestäubungspinsel mit feinen Borsten.
                    Grip(192);Turn(P(0,172),P(0,209),.014f,.027f,aluminium);  // ↳ Konische Zwinge.
                    for(int i=-3;i<=3;i++)Bar(i*7,206,i*13,268-i*i,7,i%2==0?paper:brass);return;  // ↳ Gespreizte Naturborsten.
                case "werk.hippe":  // ↳ Gebogene Messerklinge mit genieteten Griffschalen.
                    Bar(-27,24,-7,142,35,oak);Pin(-23,51,6,brass);Pin(-10,124,6,brass);  // ↳ Nieten markieren den kurzen Holzgriff.
                    Bar(-7,141,16,231,34,silver);Bar(16,231,42,253,25,silver);Bar(42,253,73,239,11,silver);return;  // ↳ Nach innen gebogene Spitze.
                case "werk.pinzette":  // ↳ Zwei lange, aufeinander zulaufende Federarme.
                    foreach(int i in new[]{-1,1}){Bar(0,24,i*23,149,10,silver);Bar(i*23,149,i*10,269,8,silver);}  // ↳ Zwei schmale Greifspitzen.
                    Pin(0,25,9,brass);return;  // ↳ Gemeinsames Ende.
                case "werk.edelspaten":  // ↳ Edelstahl-Spaten (BP-023.10): breites, poliertes Blatt mit Trittkante und Glanzstreifen.
                    Grip(150);Bar(-50,152,50,152,10,aluminium);  // ↳ Trittkante quer über dem Blatt.
                    Panel(Coat.Iron,silver,Z,P(-48,152),P(48,152),P(44,262),P(-44,262));  // ↳ Rechteckiges Blatt wie beim Spaten, nur heller.
                    Bar(-20,172,-20,248,4,paper);return;  // ↳ Ein heller Streifen zeigt die polierte Fläche.
                case "werk.saemaschine":  // ↳ Handsämaschine (BP-023.10): Saatkasten über einem Laufrad am Schiebestiel.
                    Grip(140);Bar(0,140,0,236,12,iron);  // ↳ Rahmen vom Stiel bis zur Radachse.
                    Box(0,.19f,.055f,.07f,.05f,.03f,saffron,Coat.Linen);  // ↳ Saatkasten mit den Säscheiben.
                    Turn(P(0,248,.03f),P(0,248,.075f),.032f,.032f,graphite,Coat.Iron,16);  // ↳ Laufrad zieht die Rille.
                    Bar(-30,272,30,272,6,silver);return;  // ↳ Furchenschar hinter dem Rad.
                case "werk.teleskop":  // ↳ Teleskop-Obstpflücker (BP-023.10): ausziehbarer Stiel mit kleinem Korb und drei Fingern.
                    Turn(P(0,16),P(0,150),.012f,.012f,aluminium);Turn(P(0,150),P(0,206),.009f,.009f,silver);  // ↳ Zwei Rohrstufen zeigen den Auszug.
                    Turn(P(0,148),P(0,156),.015f,.015f,saffron);  // ↳ Klemmring zwischen den Rohren.
                    Turn(P(0,206,.061f),P(0,216,.061f),.05f,.05f,saffron);  // ↳ Schmaler Fangring des Korbs.
                    for(int i=-1;i<=1;i++)Bar(i*20,214,i*26,254,6,saffron);return;  // ↳ Drei Finger lösen die Frucht.
                case "werk.radhacke":  // ↳ Radhacke (BP-023.10): Laufrad vor einer queren Hackklinge am langen Stiel.
                    Bar(-12,20,0,170,12,oak);Bar(-34,32,10,32,9,saffron);  // ↳ Schräger Stiel mit Quergriff.
                    Bar(0,170,0,236,9,iron);Bar(-42,212,42,212,10,silver);  // ↳ Rahmen und quer liegende Hackklinge.
                    Turn(P(0,250,.03f),P(0,250,.07f),.036f,.036f,graphite,Coat.Iron,16);return;  // ↳ Das Rad führt die Klinge.
                case "werk.erntemesser":  // ↳ Erntemesser (BP-023.10): kurzer Holzgriff und breite, gebogene Klinge.
                    Bar(-20,24,-4,130,30,oak);Pin(-16,52,6,brass);Pin(-7,108,6,brass);  // ↳ Genieteter Griff.
                    Bar(-4,130,10,200,26,silver);Bar(10,200,6,250,18,silver);Bar(6,250,-14,268,9,silver);return;  // ↳ Die Klinge biegt sich zur Spitze zurück.
                case "werk.streuschaufel":  // ↳ Streuschaufel (BP-023.10): sehr breites, leichtes Blatt mit hochgezogenen Rändern.
                    Grip(140);Panel(Coat.Iron,aluminium,Z,P(-78,150),P(78,150),P(70,250),P(-70,250));  // ↳ Breites Aluminiumblatt.
                    Bar(-78,150,-70,250,6,silver);Bar(78,150,70,250,6,silver);return;  // ↳ Seitenränder halten das Streugut.
                case "werk.pflanzspaten":  // ↳ Pflanzspaten (BP-023.10): schmales, spitzes Blatt mit Trittkante.
                    Grip(170);Bar(-32,172,32,172,8,iron);  // ↳ Schmale Trittkante.
                    Panel(Coat.Iron,silver,Z,P(-30,172),P(30,172),P(18,250),P(-18,250));  // ↳ Blatt verjüngt sich nach unten.
                    Panel(Coat.Iron,aluminium,Z,P(-18,250),P(18,250),P(0,282));return;  // ↳ Spitze sticht das Pflanzloch.
                case "werk.akkuschrauber":  // ↳ Akkuschrauber (BP-023.10): Pistolengriff mit Wechselakku, Motorkopf und Bit.
                    Bar(0,48,0,140,34,graphite);Box(0,.036f,.05f,.06f,.03f,.04f,saffron,Coat.Linen);  // ↳ Griff mit Akku am Fuß.
                    Bar(-40,152,50,152,40,saffron);Bar(50,152,74,152,16,iron);  // ↳ Motorkopf und Bohrfutter.
                    Bar(74,152,94,152,4,silver);Bar(-6,118,8,118,10,iron);return;  // ↳ Bit vorn und Drücker am Griff.
                case "werk.messingbrause":  // ↳ Messingbrause (BP-023.10): langer Hals mit großer runder Brauseplatte und zwei Düsenringen.
                    Bar(0,30,0,158,14,brass);Turn(P(0,190,.013f),P(0,190,.1f),.03f,.1f,brass);  // ↳ Hals und weite Tülle.
                    Turn(P(0,190,.1f),P(0,190,.108f),.098f,.098f,brass,Coat.Iron,24);  // ↳ Große Brauseplatte.
                    for(int k=0;k<12;k++){float a=k*Mathf.Pi/6;  // ↳ Zwölf Winkel für die Düsenringe.
                        foreach(float r in new[]{40f,75f})Turn(P(r*Cos(a),190+r*Sin(a),.108f),P(r*Cos(a),190+r*Sin(a),.11f),.005f,.005f,graphite,Coat.Iron,6);  // ↳ Feine Düsen auf zwei Ringen.
                    }return;  // ↳ Ende der Düsenringe.
                case "werk.astschere":  // ↳ Teleskop-Astschere (BP-023.10): langer Stiel, Hakenschneide und Zugschnur.
                    Turn(P(0,16),P(0,190),.011f,.011f,aluminium);Turn(P(0,186),P(0,194),.014f,.014f,saffron);  // ↳ Ausziehbarer Stiel mit Klemmring.
                    Bar(0,190,-30,230,14,silver);Bar(-30,230,-10,262,10,silver);  // ↳ Gegenhaken umfasst den Ast.
                    Bar(0,190,24,240,12,silver);Bar(8,30,24,240,2,saffron);return;  // ↳ Schneide und Zugschnur bis zum Griff.
                case "werk.spatengabel":  // ↳ Spatengabel (BP-023.10): vier flache, breite Zinken unter einer Schulter.
                    Grip(150);Bar(-60,152,60,152,20,silver);  // ↳ Kräftige Schulter am Schaftende.
                    for(int i=-3;i<=3;i+=2)Bar(i*20,152,i*20,268,14,silver);return;  // ↳ Flache Zinken statt runder Spitzen.
                case "werk.sense":  // ↳ Sense (BP-023.10): schräger Holzbaum mit zwei Griffen und langem, gebogenem Blatt.
                    Bar(-40,20,10,256,14,oak);Bar(-62,108,-22,120,10,oak);Bar(-30,190,8,200,10,oak);  // ↳ Sensenbaum und beide Griffe.
                    Bar(10,258,-30,250,16,silver);Bar(-30,250,-66,232,12,silver);Bar(-66,232,-88,210,8,silver);return;  // ↳ Das Blatt verjüngt sich zur Spitze.
                case "werk.bestaeubung":  // ↳ Bestäubungsset (BP-023.10): Etui mit Pinzette, zwei Pinseln und Lupe.
                    Box(0,.15f,.03f,.17f,.24f,.016f,saffron,Coat.Linen);  // ↳ Offenes Etui als Unterlage.
                    Bar(-52,60,-42,240,6,silver);Bar(-32,60,-42,240,6,silver);  // ↳ Pinzette mit gemeinsamer Spitze.
                    foreach(int x in new[]{-6,22}){Bar(x,60,x,226,8,oak);Bar(x,226,x,258,11,paper);}  // ↳ Zwei Pinsel mit hellen Borsten.
                    Turn(P(56,200,.05f),P(56,200,.06f),.024f,.024f,silver);Bar(56,176,56,90,7,graphite);return;  // ↳ Lupe mit Stiel.
                case "werk.saatsieb":  // ↳ Saatgutsiebe (BP-023.10): drei runde Siebe übereinander, nach oben kleiner.
                    for(int i=0;i<3;i++){  // ↳ Drei Maschenweiten.
                        Turn(P(0,90+i*70,.03f),P(0,90+i*70,.07f),.072f-i*.01f,.072f-i*.01f,i==1?fir:oak,Coat.Timber,20);  // ↳ Holzrahmen je Sieb.
                        Bar(-60+i*10,90+i*70,60-i*10,90+i*70,2,silver);Bar(0,30+i*80,0,150+i*60,2,silver);  // ↳ Gespannte Drähte des Gitters.
                    }return;  // ↳ Ende der Siebe.
                case "werk.kopflupe":  // ↳ Kopflupe (BP-023.10): Stirnband mit vorgeklapptem Lupenglas.
                    Vector3 band=P(70,150);  // ↳ Start rechts am Stirnband.
                    for(int k=1;k<=12;k++){var next=P(70*Cos(k*Mathf.Pi/6),150+50*Sin(k*Mathf.Pi/6));Beam(band,next,.01f,.012f,graphite,Coat.Linen);band=next;}  // ↳ Elliptisches Kopfband aus Segmenten.
                    Bar(0,200,0,232,8,iron);Turn(P(0,248,.05f),P(0,248,.07f),.036f,.036f,silver);  // ↳ Gelenk und Lupenfassung.
                    Turn(P(0,248,.07f),P(0,248,.072f),.03f,.03f,paper);return;  // ↳ Helles Glas in der Fassung.
                case "werk.rolle":  // ↳ Rollkultivator (BP-023.10): drei Sternräder auf einer Achse unter einer Gabel.
                    Grip(150);Bar(-62,152,62,152,14,silver);  // ↳ Querjoch am Schaftende trägt beide Gabelarme.
                    foreach(int i in new[]{-1,1})Bar(i*58,152,i*58,232,9,silver);  // ↳ Zwei Gabelarme reichen bis zur Achse.
                    Turn(P(-58,232,.05f),P(58,232,.05f),.006f,.006f,iron);  // ↳ Durchgehende Achse der drei Räder.
                    for(int i=-1;i<=1;i++)for(int k=0;k<6;k++){  // ↳ Jedes Rad hat sechs Zacken im gleichen Winkelabstand.
                        float a=k*Mathf.Pi/3;Bar(i*36,232,i*36+28*Cos(a),232+28*Sin(a),7,aluminium);  // ↳ Zacken laufen vom Radmittelpunkt nach außen.
                    }return;  // ↳ Ende der Sternräder.
                case "werk.sauzahn":  // ↳ Sauzahn (BP-023.10): ein einzelner, nach vorn gebogener Zinken mit kleinem Gänsefuß.
                    Grip(160);Turn(P(0,160),P(0,176),.016f,.016f,iron);  // ↳ Metallhülse verbindet Stiel und Zinken.
                    Bar(0,176,10,214,16,silver);Bar(10,214,26,244,14,silver);Bar(26,244,30,268,12,silver);  // ↳ Drei Abschnitte biegen den Zinken nach vorn und verjüngen ihn.
                    Panel(Coat.Iron,aluminium,Z,P(18,262),P(42,262),P(30,284));return;  // ↳ Der Gänsefuß an der Spitze bricht den Boden auf.
                case "werk.schere":  // ↳ Bypass-Schere (BP-023.10): gebogene Schneide gleitet an einem breiten Gegenhaken vorbei.
                    Bar(-48,22,-6,150,22,saffron);Bar(44,30,6,150,22,graphite);  // ↳ Zwei ungleiche Griffe, einer mit farbiger Hülle.
                    Bar(-6,150,8,212,18,silver);Bar(8,212,-4,262,11,silver);  // ↳ Schlanke, gebogene Schneide.
                    Bar(6,150,30,198,26,iron);Bar(30,198,22,232,18,iron);  // ↳ Breiter Gegenhaken neben der Schneide.
                    Pin(0,152,14,brass);Bar(-20,96,20,100,5,aluminium);return;  // ↳ Gelenkschraube und Feder zwischen den Griffen.
                default:Box(0,.15f,.049f,.037f,.247f,.045f,oak);return;  // ↳ Neue Werkzeuge erhalten zunächst eine neutrale Halterung.
            }  // ↳ Ende der Werkzeugauswahl.
        }  // ↳ Ende der Werkzeugkarte.
        void Jar(string name)  // ↳ Definiert die Aktion Jar
        {  // ↳ Beginn von Jar
            bool juice=name=="pack.saft";  // ↳ Initialisiert juice mit name=="pack.saft"
            float h=juice?.266f:name=="pack.klein"?.122f:.186f;  // ↳ Initialisiert h mit je nach juice entweder .266f oder name=="pack…
            float r=juice?.052f:name=="pack.klein"?.049f:.069f;  // ↳ Initialisiert r mit je nach juice entweder .052f oder name=="pack…
            float neck=juice?.026f:r*.91f;  // ↳ Initialisiert neck mit je nach juice entweder .026f oder r*.91f
            var pale=new Color("b3daca");  // ↳ Initialisiert pale mit ein neues Objekt vom Typ Color
            Turn(Y*.004f,Y*(h*.77f),r,r,pale,Coat.Glass,12);  // ↳ Ruft Turn auf
            Turn(Y*(h*.77f),Y*(h*.95f),r,neck,pale,Coat.Glass,12);  // ↳ Ruft Turn auf
            Turn(Y*(h*.95f),Y*h,neck,neck,pale,Coat.Glass,12);  // ↳ Ruft Turn auf
            Turn(Y*h,Y*(h+.019f),neck+.004f,neck+.004f,juice?fir:brass,Coat.Iron,12);  // ↳ Ruft Turn auf
            Turn(Y*(h*.26f),Y*(h*.58f),r+.001f,r+.001f,paper,Coat.Linen,12);  // ↳ Ruft Turn auf
            int bands=name=="pack.klein"?1:juice?3:2;  // ↳ Ein, zwei oder drei erhabene Ringe unterscheiden die Gefäßformen ohne Farberkennung.
            for(int i=0;i<bands;i++){  // ↳ Gleichmäßiger Abstand auf dem Papieretikett.
                float y=h*(.41f+(i-(bands-1)*.5f)*.09f);  // ↳ Zentriert den Ringblock auf jeder Glasgröße.
                Turn(Y*y,Y*(y+h*.045f),r+.002f,r+.002f,juice?fir:brass,Coat.Linen,12,false);  // ↳ Die Kennung bleibt beim Drehen rundum sichtbar.
            }  // ↳ Ende der Glasmarkierung.
        }  // ↳ Ende von Jar

        bool Technical(string key)  // ↳ Definiert Technical mit Rückgabetyp bool
        {  // ↳ Beginn von Technical
            switch(key){  // ↳ Wählt den Fall für key
                case "netz.speicher":  // ↳ Behandelt den Wert "netz.speicher"
                    Turn(Y*.012f,Y*.26f,.095f,.098f,fir,Coat.Iron,12);  // ↳ Ruft Turn auf
                    foreach(float y in new[]{.023f,.183f,.26f})Turn(Y*y,Y*(y+.014f),.104f,.104f,graphite,Coat.Iron,12);  // ↳ Verarbeitet jedes y aus new[]{.023f,.183f,.26f}
                    Turn(new(0,.071f,.078f),new(0,.071f,.128f),.016f,.015f,brass);  // ↳ Ruft Turn auf
                    Turn(Y*.274f,Y*.301f,.038f,.038f,silver);  // ↳ Ruft Turn auf
                    return true;  // ↳ Liefert true
                case "modul.dach":  // ↳ Behandelt den Wert "modul.dach"
                    for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
                        Box(0,.014f+k*.031f,0,.201f,.028f,.278f,iron,Coat.Iron);  // ↳ Ruft Box auf
                        for(int i=-1;i<=1;i++)Box(i*.079f,.029f+k*.031f,0,.018f,.026f,.28f,silver,Coat.Iron);  // ↳ Wiederholt den Schritt, solange i<=1
                    }  // ↳ Ende von Zählschleife
                    return true;  // ↳ Liefert true
                case "modul.luft":  // ↳ Behandelt den Wert "modul.luft"
                    Box(0,.135f,-.011f,.203f,.27f,.127f,iron,Coat.Iron);  // ↳ Ruft Box auf
                    for(int k=0;k<8;k++)Box(0,.046f+.025f*k,.061f,.17f,.011f,.039f,silver,Coat.Iron);  // ↳ Wiederholt den Schritt, solange k<8
                    return true;  // ↳ Liefert true
                case "modul.tor":  // ↳ Behandelt den Wert "modul.tor"
                    for(int i=-2;i<=2;i++)Box(i*.039f,.165f,0,.037f,.331f,.108f,Vary(oak));  // ↳ Wiederholt den Schritt, solange i<=2
                    for(int i=-1;i<=1;i+=2)Box(0,.166f+i*.11f,.057f,.197f,.019f,.018f,iron,Coat.Iron);  // ↳ Wiederholt den Schritt, solange i<=1
                    return true;  // ↳ Liefert true
                case "stoff.stahl":  // ↳ Behandelt den Wert "stoff.stahl"
                    for(int i=-1;i<=1;i+=2)for(int k=0;k<3;k++){  // ↳ Wiederholt den Schritt, solange i<=1
                        float h=.039f+k*.081f,x=i*.048f;  // ↳ Legt h, x vom Typ float an
                        foreach(int j in new[]{-1,1})Box(x,h+j*.032f,0,.092f,.012f,.276f,silver,Coat.Iron);  // ↳ Verarbeitet jedes j aus new[]{-1,1}
                        Box(x,h,0,.014f,.068f,.276f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                    }  // ↳ Ende von Zählschleife
                    return true;  // ↳ Liefert true
                case "lamp":  // ↳ Behandelt den Wert "lamp"
                    Turn(Vector3.Zero,Y*.038f,.092f,.061f,iron);  // ↳ Ruft Turn auf
                    Turn(Y*.038f,Y*.213f,.052f,.058f,new("ffecbd"),Coat.Glass,9);  // ↳ Ruft Turn auf
                    Turn(Y*.214f,Y*.273f,.088f,.014f,fir);  // ↳ Ruft Turn auf
                    for(int i=-1;i<=1;i+=2)Box(.056f*i,.132f,0,.008f,.2f,.011f,iron,Coat.Iron);  // ↳ Wiederholt den Schritt, solange i<=1
                    return true;  // ↳ Liefert true
            }  // ↳ Ende von Fallunterscheidung für key
            return false;  // ↳ Liefert false
        }  // ↳ Ende von Technical
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
