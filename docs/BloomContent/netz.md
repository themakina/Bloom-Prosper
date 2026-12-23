# Infrastruktur

[Gesamtbestand](README.md) · BP-044 · Schema 1 · Langfristiges Ziel 300–600

**Ausbauziel** Rohre, Schläuche, Pumpen, Ventile, Filter, Regner, Zisternen, Wasserzähler, Leitungen, Verteiler, PV, Wechselrichter, Batterie, Ladepunkte, Wärmepumpen, Heizung, Kühlung, Lüfter, Sensoren und Steuergeräte. Verkehrsobjekte in dieselbe räumliche Planung einordnen.

**Abnahme** Medien und Anschlussrichtung typisieren. Rechnerisch geschlossene Kreise dürfen keine Energie erzeugen. Bei Netzausfall Wasser, Speicher und Kühlzeit getrennt fortschreiben. Unterbrochene Wegsegmente nur lokal neu berechnen.

<a id="netz.ladung"></a>
## Ladepunkt

netz.ladung · Strom · Katalogisiert

Anschlussleistung und verfügbare Zeit begrenzen den Ladefortschritt.

**Siehe auch** [Batteriespeicher](netz.md#netz.akku) · [Wiesental E32](motor.md#motor.e32) · [Moorlauf T50](motor.md#motor.t50)

**Belege** [spiel](Quellen.md#spiel)

<a id="netz.speicher"></a>
## Regenzisterne

netz.speicher · Wasser · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Zulauf, Entnahme und Überlauf in Litern bilanzieren.

label = Faltspeicher · grams = 6000 · millilitres = 9800 · price = 29 · shelf = 8 · refill = 2 · use = Dichte Innenhülle und Anschlüsse des Regenbehälters.

**Siehe auch** [Siebfilter](netz.md#netz.filter) · [Traufrinne](modul.md#modul.trauf) · [Regensammler](netz.md#netz.sammler) · [Regenfasspumpe](netz.md#netz.fasspumpe) · [Subtropische Insel](region.md#region.insel)

**Belege** [spiel](Quellen.md#spiel) · Baustelle · Einbau an der Regenstation · Faltspeicher · native/TalTests/FittingTests.cs · Regenzisterne ein- und ausbauen

<a id="netz.filter"></a>
## Siebfilter

netz.filter · Wasser · Katalogisiert

Durchfluss bei Verschmutzung reduzieren. Wartung benötigt Arbeitszeit.

**Siehe auch** [Tropfschlauch](netz.md#netz.tropf) · [Filtereinsatz](arbeit.md#arbeit.sieb) · [Regenzisterne](netz.md#netz.speicher)

**Belege** [spiel](Quellen.md#spiel)

<a id="netz.tropf"></a>
## Tropfschlauch

netz.tropf · Bewässerung · Katalogisiert

Abstand der Auslässe und Länge bestimmen Bedarf und benetzte Reihen.

**Siehe auch** [Zonenventil](netz.md#netz.ventil) · [Folientunnel](bau.md#bau.folie) · [Verteilgleichmäßigkeit](labor.md#labor.wasser) · [Siebfilter](netz.md#netz.filter) · [Wasserverteiler](netz.md#netz.verteiler) · [Bewässerungssack](netz.md#netz.baumsack) · [Mediterrane Terrassen](region.md#region.sued) · [Terrassengarten](stil.md#stil.terrasse)

**Belege** [spiel](Quellen.md#spiel)

<a id="netz.ventil"></a>
## Zonenventil

netz.ventil · Steuerung · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Nur aus verfügbarer Versorgung zuteilen. Auch manuell schaltbar.

label = Ventilsatz · grams = 1300 · millilitres = 1500 · price = 12 · shelf = 16 · refill = 5 · use = Absperrung mit Anschlüssen für Küche oder Regenstation.

**Siehe auch** [Bodenfühler](netz.md#netz.fuehler) · [Feuchtegeführte Bewässerung](labor.md#labor.regel) · [Tropfschlauch](netz.md#netz.tropf) · [Verbrauchszähler](netz.md#netz.zaehler) · [Weidetränke](netz.md#netz.trog) · [Wasserverteiler](netz.md#netz.verteiler)

**Belege** [spiel](Quellen.md#spiel) · Baustelle · Ventilsatz · native/TalTests/FittingTests.cs · Regenzisterne ein- und ausbauen · Bauteil Zonenventil

<a id="netz.fuehler"></a>
## Bodenfühler

netz.fuehler · Messung · Katalogisiert

Messwert mit Standort und Zeitpunkt. Kein Ersatz für Wasserzufuhr.

**Siehe auch** [Verbrauchszähler](netz.md#netz.zaehler) · [Feuchtegeführte Bewässerung](labor.md#labor.regel) · [Lüftungsflügel](modul.md#modul.luft) · [Anzuchtheizmatte](modul.md#modul.heizmatte) · [Zonenventil](netz.md#netz.ventil) · [Blütenfrost](schaden.md#schaden.frost)

**Belege** [spiel](Quellen.md#spiel)

<a id="netz.zaehler"></a>
## Verbrauchszähler

netz.zaehler · Messung · Katalogisiert

Durchfluss über die Zeit integrieren und Verbrauch einer Zone zuordnen.

**Siehe auch** [Zonenventil](netz.md#netz.ventil) · [Mosterei](bau.md#bau.presse) · [Kühltheke](innen.md#innen.kuehlung) · [Kühlzelle](modul.md#modul.kalt) · [Bodenfühler](netz.md#netz.fuehler)

**Belege** [spiel](Quellen.md#spiel)

<a id="netz.trog"></a>
## Weidetränke

netz.trog · Tierhaltung · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Verfügbares Wasser und Nachfüllrate begrenzen die Versorgung.

**Datenbezüge** [Offenstall](bau.md#bau.weidestall)

**Siehe auch** [Zonenventil](netz.md#netz.ventil) · [Offenstall](bau.md#bau.weidestall) · [Geflügeltränke](geraet.md#geraet.traenke) · [Hausrind](tier.md#tier.rind)

**Belege** [spiel](Quellen.md#spiel) · Pasture · pas_trough · native/TalTests/BreedTests.cs · Hausrind an der Weidetränke

<a id="netz.pv"></a>
## Solarmodul

netz.pv · Strom · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Das Solardach mit Wechselrichter versorgt die Kühlzelle je nach Wetter und Jahreszeit. Überschüsse lassen sich speichern. Kein Stromverkauf.

**Siehe auch** [Wechselrichter](netz.md#netz.richter) · [Batteriespeicher](netz.md#netz.akku) · [Eigenverbrauch](labor.md#labor.strom) · [Pultdach](modul.md#modul.dach) · [Kühlzelle](modul.md#modul.kalt)

**Belege** [spiel](Quellen.md#spiel) · Refrigeration · Solardach · native/TalTests/LogisticsTests.cs · Solarmodul

<a id="netz.richter"></a>
## Wechselrichter

netz.richter · Strom · Katalogisiert

Eingangsleistung und Umwandlungsverluste vom nutzbaren Wechselstrom trennen.

**Siehe auch** [Batteriespeicher](netz.md#netz.akku) · [Solarmodul](netz.md#netz.pv)

**Belege** [spiel](Quellen.md#spiel)

<a id="netz.akku"></a>
## Batteriespeicher

netz.akku · Strom · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

An der Kühlzelle mit Solardach landen 90 % des Überschusses im freien Speicher, abgerundet auf 0,01 kWh. Die Reserve bleibt für spätere Tage und spart Netzstrom.

**Datenbezüge** [Kühlzelle](modul.md#modul.kalt) · [Solarmodul](netz.md#netz.pv)

**Siehe auch** [Ladepunkt](netz.md#netz.ladung) · [Kühlhaus](bau.md#bau.kuehl) · [Eigenverbrauch](labor.md#labor.strom) · [Kühlzelle](modul.md#modul.kalt) · [Solarmodul](netz.md#netz.pv) · [Wechselrichter](netz.md#netz.richter) · [Regenfasspumpe](netz.md#netz.fasspumpe)

**Belege** [spiel](Quellen.md#spiel) · Refrigeration · Batteriespeicher · native/TalTests/CoolingTrials.cs · Batteriespeicher

<a id="netz.sammler"></a>
## Regensammler

netz.sammler · Regenwasser · Katalogisiert

Ein Abzweig am Fallrohr leitet Dachwasser in einen Behälter. Für volle Speicher muss ein Überlauf frei bleiben.

**Siehe auch** [Traufrinne](modul.md#modul.trauf) · [Regenzisterne](netz.md#netz.speicher)

**Belege** [handelnetzsammler](Quellen.md#handelnetzsammler)

<a id="netz.fasspumpe"></a>
## Regenfasspumpe

netz.fasspumpe · Regenwasser · Katalogisiert

Eine kleine Pumpe fördert Wasser aus dem Fass. Förderhöhe und Druck am Schlauch bestimmen, welche Verbraucher versorgt werden können.

**Siehe auch** [Regenzisterne](netz.md#netz.speicher) · [Batteriespeicher](netz.md#netz.akku)

**Belege** [handelnetzfasspumpe](Quellen.md#handelnetzfasspumpe)

<a id="netz.sickerrohr"></a>
## Dränrohr

netz.sickerrohr · Entwässerung · Katalogisiert

Öffnungen im Rohr nehmen Sickerwasser auf. Ohne geeigneten Ablauf lässt sich Staunässe damit allein nicht beheben.

**Siehe auch** [Versickerungsschacht](netz.md#netz.schacht)

**Belege** [handelnetzsickerrohr](Quellen.md#handelnetzsickerrohr)

<a id="netz.schacht"></a>
## Versickerungsschacht

netz.schacht · Entwässerung · Katalogisiert

Ein unterirdischer Hohlraum nimmt Zufluss vorübergehend auf. Bodeneignung, Grundwasserabstand und örtliche Vorgaben begrenzen den Einsatz.

**Siehe auch** [Dränrohr](netz.md#netz.sickerrohr) · [Tauchpumpe mieten](dienst.md#dienst.tauchpumpe)

**Belege** [handelnetzschacht](Quellen.md#handelnetzschacht)

<a id="netz.teichluft"></a>
## Teichbelüfter

netz.teichluft · Teichtechnik · Katalogisiert

Luftblasen bewegen das Wasser und fördern den Gasaustausch. Die Pumpe benötigt eine Stromversorgung.

**Siehe auch** [Europäischer Laubfrosch](wild.md#wild.frosch) · [Eisfreihalter](netz.md#netz.eisfrei) · [Teichvlies](stoff.md#stoff.teichvlies) · [Teichkescher](werk.md#werk.kescher)

**Belege** [handelnetzteichluft](Quellen.md#handelnetzteichluft)

<a id="netz.eisfrei"></a>
## Eisfreihalter

netz.eisfrei · Teichtechnik · Katalogisiert

Eine örtlich offene Stelle ermöglicht im Winter Gasaustausch. Der übrige Teich kann gefroren bleiben.

**Siehe auch** [Teichbelüfter](netz.md#netz.teichluft)

**Belege** [handelnetzeisfrei](Quellen.md#handelnetzeisfrei)

<a id="netz.verteiler"></a>
## Wasserverteiler

netz.verteiler · Bewässerung · Katalogisiert

Versorgt mehrere Bewässerungsbereiche nacheinander. Durchfluss und Mindestdruck je Strang prüfen.

**Siehe auch** [Zonenventil](netz.md#netz.ventil) · [Tropfschlauch](netz.md#netz.tropf)

**Belege** [handelnetzverteiler](Quellen.md#handelnetzverteiler)

<a id="netz.baumsack"></a>
## Bewässerungssack

netz.baumsack · Baumpflege · Katalogisiert

Gibt Wasser über kleine Öffnungen am Stammfuß ab. Bei größeren Bäumen auch den äußeren Wurzelbereich berücksichtigen.

**Siehe auch** [Apfel](flora.md#fl-004) · [Tropfschlauch](netz.md#netz.tropf)

**Belege** [handelnetzbaumsack](Quellen.md#handelnetzbaumsack)

<a id="netz.well"></a>
## Brunnen

netz.well · Weltobjekt · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Hier füllst du deine Gießkanne auf.

**Siehe auch** [Reifkompost](mittel.md#mittel.kompost)

**Belege** [spiel](Quellen.md#spiel) · WorldView · well · native/TalTests/GardenRunTests.cs · Gießkanne am Brunnen

<a id="netz.lantern"></a>
## Straßenleuchte

netz.lantern · Weltobjekt · Katalogisiert · Grafisch umgesetzt

Schaltet sich bei Dämmerung ein. Die Gemeinde betreibt die Beleuchtung unabhängig von deinem Hof.

**Belege** [spiel](Quellen.md#spiel) · WorldView · lantern

<a id="netz.path"></a>
## Kiesweg

netz.path · Planbar · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

2,45 statt 1,50 m/s. Auch die Wegwahl berücksichtigt den Belag. Grundpreis 1,00 €

**Siehe auch** [Rüttelplatte mieten](dienst.md#dienst.ruettel) · [Rasengitterplatte](stoff.md#stoff.rasengitter) · [Fugenkratzer](werk.md#werk.fuge)

**Belege** [spiel](Quellen.md#spiel) · WorldView · path · native/TalTests/LinearBuildTests.cs · Stellplatz Kiesweg

<a id="netz.pump"></a>
## Regenstation

netz.pump · Planbar · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Bis 6 m bewässern, mit Solarspeicher bis 9 m. Grundpreis 110,00 €

**Siehe auch** [Traufrinne](modul.md#modul.trauf)

**Belege** [spiel](Quellen.md#spiel) · WorldView · pump · native/TalTests/LinearBuildTests.cs · Stellplatz Regenstation
