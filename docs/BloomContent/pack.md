# Verpackungen

[Gesamtbestand](README.md) · BP-073 · Schema 1 · Langfristiges Ziel 200–500

**Ausbauziel** Gläser, Flaschen, Dosen, Tüten, Kartons, Kisten, Säcke, Körbe, Geschenk- und Transportbehälter.

**Abnahme** Material, Fassungsvermögen, Schutz, Verschluss, Etikett, Farbe, Einkauf, Rücknahme und Pfand. Farbwahl allein ist kein neuer Typ. Volle, leere, beschädigte und zurückgegebene Gebinde nie doppelt zählen.

<a id="pack.klein"></a>
## Sturzglas

pack.klein · Glas mit Verschluss · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Gebinde mit passendem Deckel. Pro Ansatz geht genau ein Stück mit der Ware aus dem Vorrat.

ml = 212 · price = 0.65 · bottle = False

**Datenbezüge** [Behälterglas](stoff.md#stoff.glas)

**Siehe auch** [Behälterglas](stoff.md#stoff.glas) · [Engpass bei Leergut](ereignis.md#ereignis.leer) · [Apfelgelee](rezept.md#rezept.apfelgelee) · [Apfelkraut](rezept.md#rezept.apfelkraut) · [Quittengelee](rezept.md#rezept.quittengelee) · [Pflaumenkonfitüre](rezept.md#rezept.pflaumenkonfituere) · [Granatapfelgelee](rezept.md#rezept.granatapfelgelee) · [Aprikosenkonfitüre](rezept.md#rezept.aprikosenkonfituere) · [Kirschkonfitüre](rezept.md#rezept.kirschkonfituere) · [Quittenbrot](rezept.md#rezept.quittenbrot) · [Gebinde abstellen](szene.md#szene.glas) · [Blütenhonig](ware.md#ware.honig)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 212 ml · native/TalTests/ContentTests.cs · Kauf, Verbrauch und Rückbau klein

<a id="pack.weit"></a>
## Weithalsglas

pack.weit · Glas mit Verschluss · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Gebinde mit passendem Deckel. Pro Ansatz geht genau ein Stück mit der Ware aus dem Vorrat.

ml = 435 · price = 0.95 · bottle = False

**Datenbezüge** [Behälterglas](stoff.md#stoff.glas)

**Siehe auch** [Behälterglas](stoff.md#stoff.glas) · [Apfelmus](rezept.md#rezept.apfelmus) · [Pflaumenmus](rezept.md#rezept.pflaumenmus) · [Trockenpflaumen](rezept.md#rezept.trockenpflaumen) · [Aprikosenmus](rezept.md#rezept.aprikosenmus) · [Pfirsichkompott](rezept.md#rezept.pfirsichkompott) · [Birnenkompott](rezept.md#rezept.birnenkompott) · [Zwetschgenröster](rezept.md#rezept.zwetschgenroester)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 435 ml · native/TalTests/ContentTests.cs · Kauf, Verbrauch und Rückbau weit

<a id="pack.saft"></a>
## Saftflasche

pack.saft · Glas mit Verschluss · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Gebinde mit passendem Deckel. Pro Ansatz geht genau ein Stück mit der Ware aus dem Vorrat.

ml = 700 · price = 1.15 · bottle = True

**Datenbezüge** [Behälterglas](stoff.md#stoff.glas)

**Siehe auch** [Behälterglas](stoff.md#stoff.glas) · [Obstpresse mit Korb](geraet.md#geraet.presse) · [Apfelsaft](rezept.md#rezept.apfelsaft)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 700 ml · native/TalTests/ContentTests.cs · Kauf, Verbrauch und Rückbau saft

<a id="pack.kiste"></a>
## Belüftete Erntekiste

pack.kiste · Transport · Katalogisiert

Stapelbare Rücklaufkiste. Empfindliche Früchte flach einlegen.

**Siehe auch** [Apfel](ware.md#ware.apple) · [Kistenregal](innen.md#innen.regal) · [Druckstellen](schaden.md#schaden.druck) · [Obstpflücker](werk.md#werk.pflueck)

**Belege** [kuehl](Quellen.md#kuehl)

<a id="pack.karton"></a>
## Versandkarton mit Gefachen

pack.karton · Versand · Katalogisiert

Gefache gegen Glasbruch. Versandvolumen je gefülltem Karton berechnen.

**Siehe auch** [Wellpappe](stoff.md#stoff.karton)

**Belege** [spiel](Quellen.md#spiel)

<a id="pack.sack"></a>
## Kartoffelsack

pack.sack · Transport · Katalogisiert

Kennzeichnung von Los und Nettogewicht außen anbringen.

**Siehe auch** [Sackleinen](stoff.md#stoff.gewebe)

**Belege** [spiel](Quellen.md#spiel)

<a id="pack.geschenk"></a>
## Geschenkbanderole

pack.geschenk · Geschenk · Katalogisiert

Kombiniert zwei Waren zu einem Angebot. Einzellos und kürzeste Frist bewahren.

**Siehe auch** [Stabkerze](ware.md#ware.kerze) · [Blütenhonig](ware.md#ware.honig)

**Belege** [spiel](Quellen.md#spiel)

<a id="pack.pool"></a>
## Mehrwegflasche im Pool

pack.pool · Rücklauf · Katalogisiert

Pfand als Verbindlichkeit buchen und erst nach Kontrolle neu befüllen.

**Siehe auch** [Behälterglas](stoff.md#stoff.glas) · [Leergutrücknahme](dienst.md#dienst.rueck)

**Belege** [pfand](Quellen.md#pfand)
