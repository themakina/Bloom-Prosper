# Gebäudetypen

[Gesamtbestand](README.md) · BP-014 · Schema 1 · Langfristiges Ziel 200–400

**Ausbauziel** Wohnhaus, Gewächshaus, Folientunnel, Stall, Maschinenhalle, Scheune, Lager, Kühlhaus, Silo, Werkstatt, Mühle, Käserei, Bäckerei, Mosterei, Hofladen, Forschung, Tourismus, Gewerbe und öffentliche Einrichtungen.

**Abnahme** Grundriss und Bauzustand trennen. Eigentum, Flächenkosten, Lieferung, Zugänge, Anschlüsse und Personal haben reale Folgen. Gemeindebauwerke bleiben fremd. Bei Neubau und Modernisierung auf heutige deutsche Ortsbilder achten.

<a id="bau.weidestall"></a>
## Offenstall

bau.weidestall · Tierhaltung · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Auslauf und Ruhebereich verbinden. Tränkekapazität und Zugänge begrenzen den Besatz.

**Siehe auch** [Traufrinne](modul.md#modul.trauf) · [Weidetränke](netz.md#netz.trog) · [Wiesenheu](mittel.md#mittel.heu) · [Hausziege](tier.md#tier.ziege) · [Hausrind](tier.md#tier.rind)

**Belege** [spiel](Quellen.md#spiel) · WorldView · weidestall · native/TalTests/PastureTests.cs · Offenstall

<a id="bau.halle"></a>
## Maschinenhalle

bau.halle · Wirtschaftsbau · Katalogisiert

Tordurchlass und Wendefläche gegen Fahrzeugabmessungen prüfen.

**Siehe auch** [Sektionaltor](modul.md#modul.tor) · [Pultdach](modul.md#modul.dach)

**Belege** [spiel](Quellen.md#spiel)

<a id="bau.kuehl"></a>
## Kühlhaus

bau.kuehl · Lager · Katalogisiert

Kühlzonen für einzelne Chargen mit Materialfluss vom Sortiertisch zur Rampe.

**Siehe auch** [Batteriespeicher](netz.md#netz.akku) · [Kühltheke](innen.md#innen.kuehlung)

**Belege** [kuehl](Quellen.md#kuehl)

<a id="bau.presse"></a>
## Mosterei

bau.presse · Verarbeitung · Katalogisiert

Anlieferung, Pressraum und Flaschenlager getrennt bemessen.

**Siehe auch** [Sortiertisch](innen.md#innen.tisch) · [Verbrauchszähler](netz.md#netz.zaehler) · [Obstpresse mit Korb](geraet.md#geraet.presse)

**Belege** [spiel](Quellen.md#spiel)

<a id="bau.rathaus"></a>
## Rathaus

bau.rathaus · Gemeinde · Katalogisiert

Anlaufstelle für Marktkalender und kommunale Grundstücke. Kein Spielerbesitz.

**Siehe auch** [Standplatzmiete](dienst.md#dienst.markt)

**Belege** [spiel](Quellen.md#spiel)

<a id="bau.back"></a>
## Dorfbackstube

bau.back · Gewerbe · Katalogisiert

Lager, Backraum und Verkauf mit eigener Anlieferungszeit verbinden.

**Siehe auch** [Bäckerei](firma.md#firma.back) · [Verkaufstheke](innen.md#innen.theke)

**Belege** [spiel](Quellen.md#spiel)

<a id="bau.werk"></a>
## Landwerkstatt

bau.werk · Dienstleistung · Katalogisiert

Eine Einfahrt, Stellplätze und Teilelager begrenzen die Annahme.

**Siehe auch** [Regionaler Maschinendienst](firma.md#firma.service) · [Werkbank](innen.md#innen.bank) · [Landmaschinenmechatroniker](beruf.md#beruf.mechanik)

**Belege** [spiel](Quellen.md#spiel)

<a id="bau.folie"></a>
## Folientunnel

bau.folie · Anbau · Katalogisiert

Leichtbau für geschützten Anbau. Lüftung und Bewässerung gesondert planen.

**Siehe auch** [Tropfschlauch](netz.md#netz.tropf) · [Lüftungsflügel](modul.md#modul.luft)

**Belege** [spiel](Quellen.md#spiel)

<a id="bau.pot"></a>
## Pflanzkübel

bau.pot · Weltobjekt · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Freie Gartengestaltung. Der Kübel lässt sich umstellen oder ins Lager zurückholen.

**Belege** [spiel](Quellen.md#spiel) · WorldView · pot · native/TalTests/LinearBuildTests.cs · Stellplatz Pflanzkübel

<a id="bau.apple"></a>
## Apfelbaum

bau.apple · Planbar · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Benötigt Wasser und 4 m Abstand. Zweiter Baum in 8 m Nähe erhöht den Ertrag. Grundpreis 24,00 €

**Siehe auch** [Apfel](flora.md#fl-004)

**Belege** [spiel](Quellen.md#spiel) · WorldView · apple · native/TalTests/LinearBuildTests.cs · Stellplatz Apfelbaum

<a id="bau.hut"></a>
## Landhaus

bau.hut · Weltobjekt · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Dein Zuhause. Mit G kannst du deinen Hof um Nachbarflächen erweitern.

**Siehe auch** [Dorfrunde](dienst.md#dienst.runde) · [Reifkompost](mittel.md#mittel.kompost) · [Klinker](stoff.md#stoff.klinker)

**Belege** [spiel](Quellen.md#spiel) · WorldView · hut · native/TalTests/ExpansionTests.cs · Hoferweiterung vom Landhaus

<a id="bau.house"></a>
## Wohnhaus

bau.house · Weltobjekt · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Die Bewohner kaufen frische Waren auf dem Markt.

**Belege** [spiel](Quellen.md#spiel) · WorldView · house · native/TalTests/VillageTests.cs · Einkauf aus dem Wohnhaus

<a id="bau.inn"></a>
## Gasthaus

bau.inn · Weltobjekt · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Treffpunkt der Einheimischen am Dorfplatz.

**Belege** [spiel](Quellen.md#spiel) · WorldView · inn · native/TalTests/VillageTests.cs · Treffpunkt am Gasthof

<a id="bau.market"></a>
## Dorfmarkt

bau.market · Weltobjekt · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Verkauf zum Tagespreis mit persönlicher Übergabe.

**Siehe auch** [Standplatzmiete](dienst.md#dienst.markt)

**Belege** [spiel](Quellen.md#spiel) · WorldView · market · native/TalTests/BotanyTests.cs · Grundkulturen Dorfmarkt

<a id="bau.bed"></a>
## Gartenbeet

bau.bed · Weltobjekt · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Eine Saatportion für 4 m².

**Belege** [spiel](Quellen.md#spiel) · WorldView · bed · native/TalTests/BotanyTests.cs · Grundkulturen Gartenbeet

<a id="bau.stand"></a>
## Hofstand

bau.stand · Planbar · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Dorfbewohner holen Ware bei dir ab. 10 % Preisaufschlag. Grundpreis 68,00 €

**Belege** [spiel](Quellen.md#spiel) · WorldView · stand · native/TalTests/LinearBuildTests.cs · Stellplatz Hofstand

<a id="bau.shed"></a>
## Geräteschuppen

bau.shed · Planbar · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Erweitert dein Lager um 40 Plätze. Grundpreis 85,00 €

**Siehe auch** [Dorfrunde](dienst.md#dienst.runde) · [Kistenregal](innen.md#innen.regal) · [Traufrinne](modul.md#modul.trauf) · [Kühlzelle](modul.md#modul.kalt)

**Belege** [spiel](Quellen.md#spiel) · WorldView · shed · native/TalTests/LinearBuildTests.cs · Stellplatz Geräteschuppen

<a id="bau.lake"></a>
## Dorfsee

bau.lake · Weltobjekt · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Am Steg darfst du mit einer Angel bis zu zwei Fische pro Tag entnehmen.

**Siehe auch** [Angel](werk.md#werk.angel)

**Belege** [spiel](Quellen.md#spiel) · WorldView · lake · native/TalTests/FishingTests.cs · Angeln am Dorfsee

<a id="bau.pond"></a>
## Fischteich

bau.pond · Planbar · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Freie Ausrichtung. Leerer Folienteich mit Erstfüllung vom Teichbauer. Besatz separat. Grundpreis 82,50 €

**Siehe auch** [Karpfen](tier.md#tier.carp) · [Schleie](tier.md#tier.tench) · [Europäischer Laubfrosch](wild.md#wild.frosch)

**Belege** [spiel](Quellen.md#spiel) · WorldView · pond · native/TalTests/LinearBuildTests.cs · Stellplatz Fischteich

<a id="bau.coop"></a>
## Hühnerstall

bau.coop · Planbar · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Ein Stall mit Auslauf für sechs Tiere. Hühner kaufst du separat. Grundpreis 96,00 €

**Siehe auch** [Auslaufnutzung](labor.md#labor.huhn) · [Haushuhn](tier.md#tier.huhn)

**Belege** [spiel](Quellen.md#spiel) · WorldView · coop · native/TalTests/LinearBuildTests.cs · Stellplatz Hühnerstall

<a id="bau.hive"></a>
## Bienenstand

bau.hive · Planbar · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Eine Magazinbeute auf einem Bock für ein Bienenvolk. Das Volk kaufst du separat. Grundpreis 58,00 €

**Belege** [spiel](Quellen.md#spiel) · WorldView · hive · native/TalTests/ApiaryTests.cs · Bienenstand mit Volk

<a id="bau.smoke"></a>
## Räucherkammer

bau.smoke · Planbar · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Fische aus Teich, Dorfsee und Talbach heiß räuchern. Bis zu sechs je Gang, zehn Tage haltbar. Grundpreis 145,00 €

**Siehe auch** [Räucherkarpfen](ware.md#ware.raeucherkarpfen) · [Räucherschleie](ware.md#ware.raeucherschleie) · [Räucherforelle](ware.md#ware.raeucherforelle) · [Räucherbarsch](ware.md#ware.raeucherbarsch) · [Räuchersaibling](ware.md#ware.raeuchersaibling) · [Räucheräsche](ware.md#ware.raeucheraesche) · [Räucherhecht](ware.md#ware.raeucherhecht) · [Räucherzander](ware.md#ware.raeucherzander) · [Räucherwels](ware.md#ware.raeucherwels)

**Belege** [spiel](Quellen.md#spiel) · WorldView · smoke · native/TalTests/SmokeryTests.cs · Räucherkammer bauen und räuchern

<a id="bau.kitchen"></a>
## Einkochküche

bau.kitchen · Planbar · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Früchte, Gemüse und Fisch haltbar machen. Ein Herd mit drei Plätzen. Grundpreis 124,00 €

**Siehe auch** [Waschschürze](arbeit.md#arbeit.schuerze) · [Apfelmus](rezept.md#rezept.apfelmus) · [Apfelsaft](rezept.md#rezept.apfelsaft) · [Apfelgelee](rezept.md#rezept.apfelgelee) · [Apfelkraut](rezept.md#rezept.apfelkraut) · [Pflaumenmus](rezept.md#rezept.pflaumenmus) · [Quittengelee](rezept.md#rezept.quittengelee) · [Pflaumenkonfitüre](rezept.md#rezept.pflaumenkonfituere) · [Trockenpflaumen](rezept.md#rezept.trockenpflaumen) · [Aprikosenmus](rezept.md#rezept.aprikosenmus) · [Pfirsichkompott](rezept.md#rezept.pfirsichkompott) · [Granatapfelgelee](rezept.md#rezept.granatapfelgelee) · [Aprikosenkonfitüre](rezept.md#rezept.aprikosenkonfituere) · [Birnenkompott](rezept.md#rezept.birnenkompott) · [Kirschkonfitüre](rezept.md#rezept.kirschkonfituere) · [Zwetschgenröster](rezept.md#rezept.zwetschgenroester) · [Quittenbrot](rezept.md#rezept.quittenbrot) · [Tomatensoße](rezept.md#rezept.sauce) · [Erdbeerkonfitüre](rezept.md#rezept.jam) · [Karpfenfond](rezept.md#rezept.broth) · [Schleie in Aspik](rezept.md#rezept.aspic) · [Bärlauchpesto](rezept.md#rezept.baerlauchpesto) · [Heidelbeerkonfitüre](rezept.md#rezept.heidelbeerkonfituere) · [Trockenpilze](rezept.md#rezept.trockenpilze) · [Schlehengelee](rezept.md#rezept.schlehengelee) · [Holunderblütensirup](rezept.md#rezept.holunderbluetensirup) · [Holundergelee](rezept.md#rezept.holundergelee) · [Hagebuttenmark](rezept.md#rezept.hagebuttenmark) · [Löwenzahnhonig](rezept.md#rezept.loewenzahnhonig) · [Forellencreme](rezept.md#rezept.forellencreme) · [Saurer Barsch](rezept.md#rezept.saurerbarsch) · [Bete im Glas](rezept.md#rezept.beetjar) · [Grünkohl im Glas](rezept.md#rezept.kalejar) · [Erbsensuppe](rezept.md#rezept.peasoup) · [Bohnen im Glas](rezept.md#rezept.beanjar) · [Zucchinirelish](rezept.md#rezept.zucjar) · [Basilikumpesto](rezept.md#rezept.pesto) · [Gewürzgurken](rezept.md#rezept.cucjar) · [Zwiebelconfit](rezept.md#rezept.onionjar) · [Eingelegter Knoblauch](rezept.md#rezept.garlicjar) · [Brokkolisuppe](rezept.md#rezept.brocsoup) · [Kartoffelsalat](rezept.md#rezept.potsalad) · [Selleriesalat](rezept.md#rezept.celerysalad) · [Minzsirup](rezept.md#rezept.mintsyrup) · [Paprikagewürz](rezept.md#rezept.paprikaspice) · [Chiliflocken](rezept.md#rezept.chiliflakes) · [Eingelegte Auberginen](rezept.md#rezept.auberjar)

**Belege** [spiel](Quellen.md#spiel) · WorldView · kitchen · native/TalTests/LinearBuildTests.cs · Stellplatz Einkochküche

<a id="bau.glass"></a>
## Gewächshaus

bau.glass · Planbar · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Ein Tag Vorsprung. Unter Glas ist auch bei Regen Bewässerung nötig. Grundpreis 138,00 €

**Siehe auch** [Anzuchtsubstrat](mittel.md#mittel.substrat) · [Automatischer Fensteröffner](modul.md#modul.fenster) · [Stegplatte](stoff.md#stoff.steg)

**Belege** [spiel](Quellen.md#spiel) · WorldView · glass · native/TalTests/LinearBuildTests.cs · Stellplatz Gewächshaus
