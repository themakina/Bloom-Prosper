# Gebäudemodule

[Gesamtbestand](README.md) · BP-021 · Schema 1 · Langfristiges Ziel 500–1.500

**Ausbauziel** Fundamente, Fassaden, Dächer, Fenster, Tore, Türen, Innenräume, Anbauten, technische Anschlüsse und funktionale Ausbauten.

**Abnahme** Anker in Metern und freie Winkel, passende Öffnungen und Bewegungsflächen. Vergrößerung muss Kollision, Betriebskosten, Materialien und Nutzkapazität ändern. Abbau bei aktiven Aufträgen absichern.

<a id="modul.trauf"></a>
## Traufrinne

modul.trauf · Wasser · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Nutzbare Dachfläche und Gefälle bestimmen den Zufluss zum Speicher.

label = Rinnenset · grams = 2400 · millilitres = 9600 · price = 12.9 · shelf = 16 · refill = 4 · use = Zinkrinne mit Haltern und Fallrohr für ein Schuppenfeld.

**Siehe auch** [Regenzisterne](netz.md#netz.speicher) · [Geräteschuppen](bau.md#bau.shed) · [Regenstation](netz.md#netz.pump) · [Offenstall](bau.md#bau.weidestall) · [Regensammler](netz.md#netz.sammler)

**Belege** [spiel](Quellen.md#spiel) · Einbau am Geräteschuppen · Rinnenset · native/TalTests/FittingTests.cs · Traufrinne ein- und ausbauen

<a id="modul.tor"></a>
## Sektionaltor

modul.tor · Erschließung · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Breite und lichte Höhe statt Außenmaß für die Durchfahrt prüfen.

label = Torbausatz · grams = 5400 · millilitres = 9300 · price = 14.5 · shelf = 16 · refill = 4 · use = Lamellen und Laufschienen für ein Schuppentor.

**Siehe auch** [Verzinktes Stahlblech](stoff.md#stoff.stahl) · [Maschinenhalle](bau.md#bau.halle)

**Belege** [spiel](Quellen.md#spiel) · Baustelle · Torbausatz · native/TalTests/HallTests.cs · Eigenbau Geräteschuppen · Bauteil Sektionaltor

<a id="modul.dach"></a>
## Pultdach

modul.dach · Dach · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Neigung und Ausrichtung fließen in Entwässerung und nutzbare Modulfläche ein.

label = Dachpaket · grams = 3100 · millilitres = 9000 · price = 13 · shelf = 16 · refill = 5 · use = Gefaltete Bahnen und Befestigung für ein Dachfeld.

**Siehe auch** [Verzinktes Stahlblech](stoff.md#stoff.stahl) · [Solarmodul](netz.md#netz.pv) · [Maschinenhalle](bau.md#bau.halle) · [Bitumenschindel](stoff.md#stoff.schindel)

**Belege** [spiel](Quellen.md#spiel) · Baustelle · Dachpaket · native/TalTests/HallTests.cs · Eigenbau Hofstand · Bauteil Pultdach

<a id="modul.luft"></a>
## Lüftungsflügel

modul.luft · Fenster · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Manuelle Öffnung oder sensorgeführte Lüftung gegen Überwärmung.

label = Fensterfeld · grams = 5200 · millilitres = 9600 · price = 16.5 · shelf = 20 · refill = 5 · use = Öffenbare Lichtplatte mit Profil und Scharnieren.

**Siehe auch** [Bodenfühler](netz.md#netz.fuehler) · [Folientunnel](bau.md#bau.folie) · [Automatischer Fensteröffner](modul.md#modul.fenster)

**Belege** [spiel](Quellen.md#spiel) · Baustelle · Fensterfeld · native/TalTests/HallTests.cs · Eigenbau Gewächshaus · Bauteil Lüftungsflügel

<a id="modul.fassade"></a>
## Hinterlüftete Holzfassade

modul.fassade · Fassade · Katalogisiert

Unterkonstruktion, Luftschicht und austauschbare Bekleidung je Wandfläche.

**Siehe auch** [Lärchenholz](stoff.md#stoff.holz)

**Belege** [fas](Quellen.md#fas)

<a id="modul.sockel"></a>
## Streifenfundament

modul.sockel · Gründung · Katalogisiert

Kosten nach Umfang und Querschnitt. Toröffnungen getrennt beurteilen.

**Siehe auch** [Ortbeton](stoff.md#stoff.beton)

**Belege** [spiel](Quellen.md#spiel)

<a id="modul.rampe"></a>
## Laderampe

modul.rampe · Logistik · Katalogisiert

Lieferzone mit freier Zufahrt und passender Ladehöhe.

**Siehe auch** [Ortbeton](stoff.md#stoff.beton) · [Planenanhänger mieten](dienst.md#dienst.anhaenger) · [Treppensackkarre](werk.md#werk.karre)

**Belege** [spiel](Quellen.md#spiel)

<a id="modul.kalt"></a>
## Kühlzelle

modul.kalt · Schuppenausbau · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Isoliertes Regal für frische Ernte, Eier und Fisch. Drei Betriebsarten, Abrechnung pro Nacht und eigener Transportweg.

price = 52.5 · slots = 12 · solar = 69.5 · tariff = 0.34 · idle = 0.48 · load = 0.06 · peak = 1.8 · battery = 39.5 · capacity = 2.4

**Datenbezüge** [Geräteschuppen](bau.md#bau.shed)

**Siehe auch** [Geräteschuppen](bau.md#bau.shed) · [Solarmodul](netz.md#netz.pv) · [Batteriespeicher](netz.md#netz.akku) · [Verbrauchszähler](netz.md#netz.zaehler) · [Dorfrunde](dienst.md#dienst.runde)

**Belege** [spiel](Quellen.md#spiel) · Refrigeration · Verdichter · native/TalTests/LogisticsTests.cs · Kühlzelle

<a id="modul.schnecke"></a>
## Schneckenzaun

modul.schnecke · Beetschutz · Katalogisiert

Die abgewinkelte Kante erschwert den Zugang. Lücken und überhängende Blätter bilden mögliche Brücken.

**Siehe auch** [Pflanzschaufel](werk.md#werk.pflanz)

**Belege** [handelmodulschnecke](Quellen.md#handelmodulschnecke)

<a id="modul.kulturnetz"></a>
## Kulturschutznetz

modul.kulturnetz · Beetschutz · Katalogisiert

Die Maschenweite bestimmt, welche Insekten durchkommen. Während der Blüte brauchen manche Kulturen Zugang für Bestäuber.

**Siehe auch** [Blattlausbefall](schaden.md#schaden.laus)

**Belege** [handelmodulkulturnetz](Quellen.md#handelmodulkulturnetz)

<a id="modul.heizmatte"></a>
## Anzuchtheizmatte

modul.heizmatte · Anzucht · Katalogisiert

Wärme von unten unterstützt wärmeliebende Keimlinge. Bodentemperatur und Stromverbrauch gehören zusammen in die Planung.

**Siehe auch** [Anzuchtschale](werk.md#werk.anzuchtschale) · [Bodenfühler](netz.md#netz.fuehler)

**Belege** [handelmodulheizmatte](Quellen.md#handelmodulheizmatte)

<a id="modul.fenster"></a>
## Automatischer Fensteröffner

modul.fenster · Gewächshaus · Katalogisiert

Ein wärmeabhängiger Zylinder öffnet die Lüftung. Öffnungshub und Gewicht des Fensters müssen zusammenpassen.

**Siehe auch** [Gewächshaus](bau.md#bau.glass) · [Lüftungsflügel](modul.md#modul.luft) · [Frühbeetaufsatz](modul.md#modul.frueh)

**Belege** [handelmodulfenster](Quellen.md#handelmodulfenster)

<a id="modul.frueh"></a>
## Frühbeetaufsatz

modul.frueh · Anzucht · Katalogisiert

Eine transparente Abdeckung schützt junge Pflanzen vor Wind. Bei Sonne kann sich die Luft rasch aufheizen.

**Siehe auch** [Automatischer Fensteröffner](modul.md#modul.fenster)

**Belege** [handelmodulfrueh](Quellen.md#handelmodulfrueh)

<a id="modul.beetkante"></a>
## Verzinkte Beetkante

modul.beetkante · Einfassung · Katalogisiert

Steckbare Segmente trennen Rasen und Pflanzfläche. Anschlüsse und Ecken beeinflussen den Materialbedarf.

**Siehe auch** [Verzinktes Stahlblech](stoff.md#stoff.stahl) · [Wühlmausgitter](stoff.md#stoff.maus) · [Wurzelsperre](stoff.md#stoff.sperre)

**Belege** [handelmodulbeetkante](Quellen.md#handelmodulbeetkante)

<a id="modul.igelhaus"></a>
## Igelhaus

modul.igelhaus · Artenschutz · Katalogisiert

Ein ruhiger, trockener Rückzugsort mit geschütztem Eingang. Belegte Quartiere bei Gartenarbeiten aussparen.

**Siehe auch** [Braunbrustigel](wild.md#wild.igel)

**Belege** [handelmoduligelhaus](Quellen.md#handelmoduligelhaus)

<a id="modul.fledermaus"></a>
## Fledermauskasten

modul.fledermaus · Artenschutz · Katalogisiert

Ein Quartier mit schmalem Einflugspalt braucht eine freie Anflugbahn. Direkte Beleuchtung am Einflug vermeiden.

**Siehe auch** [Lärchenholz](stoff.md#stoff.holz)

**Belege** [handelmodulfledermaus](Quellen.md#handelmodulfledermaus)

<a id="modul.haube"></a>
## Anzuchthaube

modul.haube · Anzucht · Katalogisiert

Eine durchsichtige Haube hält die Luft feucht. Nach dem Auflaufen verringert Lüften die Kondensation.

**Siehe auch** [Anzuchtschale](werk.md#werk.anzuchtschale)

**Belege** [handelmodulhaube](Quellen.md#handelmodulhaube)

<a id="modul.wurm"></a>
## Wurmkiste

modul.wurm · Verwertung · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Kompostwürmer zersetzen geeignete organische Reste. Zu viel Futter und Staunässe stören die Rotte.

price = 64.9 · worms = 1000 · appetite = 300 · residue = 400 · humus = 40 · portion = 1000

**Datenbezüge** [Reifkompost](mittel.md#mittel.kompost)

**Siehe auch** [Regenwürmer](wild.md#wild.wurm) · [Reifkompost](mittel.md#mittel.kompost)

**Belege** [handelmodulwurm](Quellen.md#handelmodulwurm) · Recycling · Wurmkiste am Komposter · native/TalTests/CompostKitTests.cs · Wurmkiste
