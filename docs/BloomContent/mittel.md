# Betriebsmittel

[Gesamtbestand](README.md) · BP-048 · Schema 1 · Langfristiges Ziel offen

**Ausbauziel** Organische und mineralische Dünger, Kompost, Bodenverbesserer, Substrate, Anzuchterden, Mulch, Futter und Mischungen, Betriebsstoffe, Pflanzhilfen und geeignete Pflanzenschutzmittel.

**Abnahme** Einheit, Ausstattung, Zulässigkeit, Verbrauch, Reserve und Reststoff je Anwendung prüfen. Nährstoffüberschuss erzeugt keinen unbegrenzten Zugewinn.

<a id="mittel.heu"></a>
## Wiesenheu

mittel.heu · Futter · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Wintervorrat. Lagerbedarf und Verbrauch je Tier gemeinsam kalkulieren.

**Siehe auch** [Offenstall](bau.md#bau.weidestall) · [Hausziege](tier.md#tier.ziege) · [Hausrind](tier.md#tier.rind) · [Hausschaf](tier.md#tier.schaf)

**Belege** [spiel](Quellen.md#spiel) · Pasture · mittel.heu · native/TalTests/PastureTests.cs · Heuboden

<a id="mittel.diesel"></a>
## Diesel

mittel.diesel · Betriebsstoff · Katalogisiert

Literbestand und Einstandspreis getrennt verbuchen. Last und Betriebsdauer bestimmen die Reichweite.

**Siehe auch** [Regionaler Maschinendienst](firma.md#firma.service) · [Wiesental A24](motor.md#motor.a24) · [Wiesental A42](motor.md#motor.a42) · [Riedwerk B88](motor.md#motor.b88) · [Riedwerk B115](motor.md#motor.b115)

**Belege** [ktbl](Quellen.md#ktbl)

<a id="mittel.kompost"></a>
## Reifkompost

mittel.kompost · Bodenverbesserer · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Am Haus abgelaufene Pflanzenreste sammeln, mit Wasser ansetzen, reifen lassen und als Kompost für Beete sieben.

price = 19.9 · portions = 4 · capacity = 16 · water = 2 · maturity = 6 · fines = 4000 · wood = 1000

**Datenbezüge** [Landhaus](bau.md#bau.hut) · [Brunnen](netz.md#netz.well)

**Siehe auch** [Wasserspeicher im Beet](labor.md#labor.boden) · [Landhaus](bau.md#bau.hut) · [Brunnen](netz.md#netz.well) · [Hornspäne](mittel.md#mittel.horn) · [Wurmkiste](modul.md#modul.wurm) · [Pflanzkartoffel](saat.md#saat.knolle) · [Ölrettich zur Gründüngung](saat.md#saat.oel) · [Lupinen-Wicken-Mischung](saat.md#saat.lupine) · [Küchengarten](stil.md#stil.hof) · [Kompostschaufel](werk.md#werk.schippe) · [Laubbesen](werk.md#werk.laub) · [Durchwurfsieb](werk.md#werk.sieb) · [Streuschaufel](werk.md#werk.streuschaufel)

**Belege** [spiel](Quellen.md#spiel) · Recycling · Komposter · native/TalTests/LogisticsTests.cs · Reifkompost

<a id="mittel.substrat"></a>
## Anzuchtsubstrat

mittel.substrat · Kultursubstrat · Katalogisiert

Topfvolumen und Zahl der Jungpflanzen bestimmen den Bedarf in Litern.

**Siehe auch** [Gewächshaus](bau.md#bau.glass) · [Pflanzkübel](dekor.md#dekor.topf) · [Perlit](mittel.md#mittel.perlit) · [Bimsgranulat](mittel.md#mittel.bims) · [Blähton](mittel.md#mittel.blaehton) · [Jungpflanze im Erdballen](saat.md#saat.topf) · [Beerensteckling](saat.md#saat.steck) · [Pilzbrut](saat.md#saat.brut) · [Anzuchtschale](werk.md#werk.anzuchtschale)

**Belege** [spiel](Quellen.md#spiel)

<a id="mittel.mulch"></a>
## Holzhäcksel

mittel.mulch · Bodendecke · Katalogisiert

Abdeckung für Baumscheiben. Ausgebrachte Schicht verursacht Material- und Transportbedarf.

**Siehe auch** [Küchengarten](stil.md#stil.hof) · [Holzhäcksler mieten](dienst.md#dienst.haecksler) · [Mulchfolie](stoff.md#stoff.folie) · [Kokos-Mulchscheibe](stoff.md#stoff.kokos) · [Regenwürmer](wild.md#wild.wurm)

**Belege** [spiel](Quellen.md#spiel)

<a id="mittel.mineral"></a>
## Mineralischer Mehrnährstoffdünger

mittel.mineral · Dünger · Katalogisiert

Gezielt nach Bodenwerten dosieren. Überversorgung als Kosten ohne Mehrertrag ausweisen.

**Siehe auch** [Wasserspeicher im Beet](labor.md#labor.boden)

**Belege** [spiel](Quellen.md#spiel)

<a id="mittel.stab"></a>
## Pflanzpfahl

mittel.stab · Pflanzhilfe · Katalogisiert

Stütze für junge Bäume mit eigenem Standort und späterer Wiederverwendung.

**Siehe auch** [Veredelter Jungbaum](saat.md#saat.jungapfel) · [Pflanzenbinder](mittel.md#mittel.binder)

**Belege** [spiel](Quellen.md#spiel)

<a id="mittel.kalk"></a>
## Gartenkalk

mittel.kalk · Bodenpflege · Katalogisiert

Vor dem Kalken Bodenreaktion und Zielkultur prüfen. Ein höherer pH-Wert ist nicht für jede Pflanze erwünscht.

**Siehe auch** [Wasserspeicher im Beet](labor.md#labor.boden) · [Boden-pH-Test](werk.md#werk.bodentest)

**Belege** [handelmittelkalk](Quellen.md#handelmittelkalk)

<a id="mittel.horn"></a>
## Hornspäne

mittel.horn · Bodenpflege · Katalogisiert

Organische Stickstoffquelle. Die Freisetzung hängt von Bodenleben, Feuchte und Temperatur ab.

**Siehe auch** [Reifkompost](mittel.md#mittel.kompost)

**Belege** [handelmittelhorn](Quellen.md#handelmittelhorn)

<a id="mittel.lasur"></a>
## Holzschutzlasur

mittel.lasur · Holzpflege · Katalogisiert

Ein Anstrich für geeignete Außenbauteile. Einsatzbereich und Eignung für Flächen mit Erdkontakt sind getrennt zu prüfen.

**Siehe auch** [Lärchenholz](stoff.md#stoff.holz)

**Belege** [handelmittellasur](Quellen.md#handelmittellasur)

<a id="mittel.quell"></a>
## Kokos-Quelltabletten

mittel.quell · Anzucht · Katalogisiert

Gepresstes Substrat quillt nach Wasserzugabe auf. Kleine Ballen trocknen schneller aus als größere Töpfe.

**Siehe auch** [Anzuchtschale](werk.md#werk.anzuchtschale)

**Belege** [handelmittelquell](Quellen.md#handelmittelquell)

<a id="mittel.binder"></a>
## Pflanzenbinder

mittel.binder · Rankhilfe · Katalogisiert

Lockere Schlaufen führen den Trieb am Stab. Mit zunehmender Stängeldicke den Sitz kontrollieren.

**Siehe auch** [Pflanzpfahl](mittel.md#mittel.stab) · [Tomate](flora.md#fl-195)

**Belege** [handelmittelbinder](Quellen.md#handelmittelbinder)

<a id="mittel.tafel"></a>
## Gelbtafel

mittel.tafel · Bestandskontrolle · Katalogisiert

Gelbe Klebeflächen zeigen den Zuflug bestimmter Insekten an. Im Freiland können auch Nützlinge hängen bleiben.

**Siehe auch** [Blattlausbefall](schaden.md#schaden.laus)

**Belege** [handelmitteltafel](Quellen.md#handelmitteltafel)

<a id="mittel.leim"></a>
## Leimring

mittel.leim · Obstschutz · Katalogisiert

Eine Barriere am Stamm fängt hochkriechende Insekten ab. Äste und Stützpfähle können den Ring überbrücken.

**Siehe auch** [Apfel](flora.md#fl-004)

**Belege** [handelmittelleim](Quellen.md#handelmittelleim)

<a id="mittel.perlit"></a>
## Perlit

mittel.perlit · Substrat · Katalogisiert

Das leichte mineralische Granulat schafft luftgefüllte Poren in Anzuchtsubstraten.

**Siehe auch** [Anzuchtsubstrat](mittel.md#mittel.substrat)

**Belege** [handelmittelperlit](Quellen.md#handelmittelperlit)

<a id="mittel.bentonit"></a>
## Bentonit

mittel.bentonit · Bodenpflege · Katalogisiert

Tonmineral zur Verbesserung der Speicherfähigkeit durchlässiger Böden. Für schwere Böden ist ein anderer Ansatz nötig.

**Siehe auch** [Wasserspeicher im Beet](labor.md#labor.boden)

**Belege** [handelmittelbentonit](Quellen.md#handelmittelbentonit)

<a id="mittel.bims"></a>
## Bimsgranulat

mittel.bims · Substrat · Katalogisiert

Poröses Gestein für strukturstabile Mischungen. Die Korngröße beeinflusst den Wasser- und Luftanteil.

**Siehe auch** [Anzuchtsubstrat](mittel.md#mittel.substrat)

**Belege** [handelmittelbims](Quellen.md#handelmittelbims)

<a id="mittel.blaehton"></a>
## Blähton

mittel.blaehton · Substrat · Katalogisiert

Gebrannte Tonkugeln stützen die Wurzeln in Hydrokultur. Wasserstand und Nährstoffversorgung bleiben getrennte Aufgaben.

**Siehe auch** [Anzuchtsubstrat](mittel.md#mittel.substrat)

**Belege** [handelmittelblaehton](Quellen.md#handelmittelblaehton)
