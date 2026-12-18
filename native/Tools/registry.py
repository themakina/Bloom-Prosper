"""Erzeuge den Gesamtauftrag und das quellgebundene Register. Keine Anforderung wird stillschweigend entfernt."""  # ↳ Ergänzt den aktuellen Ausdruck um """Erzeuge den Gesamtauftrag und…
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
from collections import Counter  # ↳ Bindet collections import Counter ein.
import re, hashlib, sys  # ↳ Bindet re, hashlib, sys ein.

root=Path(__file__).resolve().parents[2]  # ↳ Setzt root auf Path(__file__).resolve().parents[2…
sources={  # ↳ Setzt sources auf {
    "G":("ENTWICKLUNGSAUFTRAG.md",45,"e3be8c79540dd1a93f522b0b2f14bc59360e0f79d0a20aab4e4f2126bbd330a0"),  # ↳ Legt den Eintrag G fest.
    "E":("ERWEITERUNG_WINDOWS.md",53,"44383178d877e794fb62015a24baec18fb88699030acf0a5c33b47a2d6e3063c")  # ↳ Legt den Eintrag E fest.
}  # ↳ Ende von Block oder Ausdruck
sections={}  # ↳ Setzt sections auf {}
def part(g,e,module,dependency,check):  # ↳ Definiert die Funktion part
    for k,nums in (("G",g),("E",e)):  # ↳ Steuert die Schleife mit k,nums in (("G",g),("E",e))
        for n in nums:  # ↳ Steuert die Schleife mit n in nums
            assert (k,n) not in sections  # ↳ Prüft die Voraussetzung k,n) not in sections
            sections[k,n]=(module,dependency,check)  # ↳ Setzt sections[k,n] auf (module,dependency,check)
part([0,1,2,40,41,43,45],[0,1,47,50,52,53,54],"Projektführung","Masterauftrag","Status und Roadmap")  # ↳ Ruft part auf.
part([3],[2],"View und Art","Grafikleitfaden","Sichtprüfung")  # ↳ Ruft part auf.
part([4],[3,5],"Core und Client","Godot .NET","Build und Szene")  # ↳ Ruft part auf.
part([5,44],[4],"Sonnenhof","Kern und Daten","Vergleich und Szene")  # ↳ Ruft part auf.
part([6,29],[7],"Cultivation","Kalender und Wetter","K4 und Vergleich")  # ↳ Ruft part auf.
part([7,9],[11],"Cultivation","Pflanzen und Boden","K4 und Vergleich")  # ↳ Ruft part auf.
part([8,31],[12,20],"Botanik","Arten und Herkunft","Inspektor und K4")  # ↳ Ruft part auf.
part([10],[],"Ökologie","Boden und Klima","Kreislauf prüfen")  # ↳ Ruft part auf.
part([11],[14],"Geometry und View","Karte und Kollision","K5 und Szene")  # ↳ Ruft part auf.
part([12,13],[13],"Tierhaltung","Futter und Inventar","K9 und Tierzustand")  # ↳ Ruft part auf.
part([14],[],"Bewässerung","Karte und Wasser","K4 und Regner")  # ↳ Ruft part auf.
part([15,16],[23],"Lager und Logistik","Mengen und Wege","K3 und Transport")  # ↳ Ruft part auf.
part([17,18],[16,34,36],"Wirtschaft","Angebot und Budgets","K8 und Preisvergleich")  # ↳ Ruft part auf.
part([19,20],[17],"Produktion","Rezepte und Waren","K2 und K3")  # ↳ Ruft part auf.
part([21,22,23],[27],"Hof und Bäuerin","Arbeitsregeln","K6 und Szene")  # ↳ Ruft part auf.
part([24],[],"Personal","Wege und Finanzen","Schichtablauf")  # ↳ Ruft part auf.
part([25,33],[19,24],"Regionen","Karte und Eigentum","Kartenwechsel")  # ↳ Ruft part auf.
part([26,36],[15],"Finanzen und Statistik","Journal und Mengen","K2 und Vergleich")  # ↳ Ruft part auf.
part([27,28],[33],"Dorf und NPCs","Personen und Budgets","Verhalten und K8")  # ↳ Ruft part auf.
part([30],[30,31,32,39],"Ereignisse","Ursache und Regeln","K8 und Folgekette")  # ↳ Ruft part auf.
part([32],[21],"Langzeitentwicklung","Weltgedächtnis","Langlauf und Funde")  # ↳ Ruft part auf.
part([34,35],[22],"Work und Menüs","Eingabe und Wege","K6 und Szene")  # ↳ Ruft part auf.
part([37,38,39],[25,42],"Regeln und Beratung","Profil und Optionen","Profilwechsel")  # ↳ Ruft part auf.
part([42],[49,51],"Dokumentation und QA","Quellstand","Register und Tests")  # ↳ Ruft part auf.
part([],[6,8],"Performance","Messfälle","Messprotokoll")  # ↳ Ruft part auf.
part([],[9,26],"Darstellung und Ton","Gerät und Optionen","Sicht- und Gerätetest")  # ↳ Ruft part auf.
part([],[10],"Profiles","Format und Validierung","K1, K7 und K11")  # ↳ Ruft part auf.
part([],[18,38],"Talbote","Journal und Meldungen","K8 und Szene")  # ↳ Ruft part auf.
part([],[28,29,40,43,44,45],"Director","Zustand und Seeds","K8, K10 und K11")  # ↳ Ruft part auf.
part([],[35],"Region","Historie und Grenzen","K10 und K11")  # ↳ Ruft part auf.
part([],[37],"Aufträge","Vorrat und Budget","K8 und K9")  # ↳ Ruft part auf.
part([],[41],"Lokale Sprachmodelle","Fakten und Validierung","Rückfall ohne Modell")  # ↳ Ruft part auf.
part([],[46],"Inhaltspakete","Katalog und Version","Ungültige Pakete")  # ↳ Ruft part auf.
part([],[48],"Windows-Export","Vorlagen und Laufzeit","Paket und Zielgerät")  # ↳ Ruft part auf.

# Manuell zugeordnete, unveränderliche Quellzeilen. Aussagen zu langfristigen
# Gesamtsystemen erhalten nie allein aufgrund der Teilmechanik den Status Getestet.
labels={"P":"Geplant","D":"In Entwicklung","T":"Teilweise implementiert","I":"Implementiert","G":"Getestet","R":"Überarbeitungsbedarf"}  # ↳ Setzt labels auf {"P":"Geplant","D":"In…
status={}  # ↳ Setzt status auf {}
def mark(src,code,ranges):  # ↳ Definiert die Funktion mark
    for part in ranges.split():  # ↳ Steuert die Schleife mit part in ranges.split()
        limits=list(map(int,part.split("-")))  # ↳ Setzt limits auf list(map(int,part.split("-")))
        for no in range(limits[0],limits[-1]+1):status[src,no]=code  # ↳ Steuert die Schleife mit no in…

mark("G","T","1-44 49-67 80-82 92-97 103 107-109 115-135 138 149-155 159 171 173-174 176-177 181 198 246 250 262 268 270 272 310 316-319 329 332 336 339 347 358 363 368-369 428 438 440-445 469-470 487-492 529 537-539 585 614 616 618 620 753 882 888 900-902 911 1017 1038-1040 1048-1051 1058 1060-1062 1068-1069 1072-1078 1086-1092 1095-1100 1126 1132 1146 1153 1157 1219-1227 1230 1249 1256 1258 1261-1263 1265 1267-1268 1359-1378 1382 1402-1418")  # ↳ Ruft mark auf.
mark("G","I","1 3 13 51 53-58 61 64 66 69-78 82 92-93 95 104-105 111 115 119 121-132 138 142-147 150-151 153 165-166 186 263 266-267 314-315 330-331 418 430 434 439 443 469-470 493-496 532 600 886-888 892 896 906 1021 1044-1047 1049-1051 1055-1057 1066 1070 1082-1085 1093 1137 1147 1152 1154-1155 1229 1231-1247 1255 1259-1260 1264 1326-1355 1362-1364 1384-1398 1402-1415")  # ↳ Ruft mark auf.
mark("G","G","98-102 108 122-131 155 161-164 168-170 187 252 255-257 431 434 493-496 532 1042-1044 1055-1056 1082-1085 1231 1233-1247 1344-1346 1384-1389 1391-1395 1397-1398")  # ↳ Ruft mark auf.
mark("G","R","86 88")  # ↳ Ruft mark auf.
mark("G","D","106 107 1072")  # ↳ Ruft mark auf.
mark("E","T","11 15-29 33-35 43-44 46-48 51 55 57 70 78 92 95 102 110 113-114 122 127 129 131-132 134 137 140-142 144 146 148 156-158 162 188-195 206 210 222 232 238 240 242 244 250-253 257 261 279-281 286 288-292 295 310-311 316 318 322 324 326 330 334-335 337-345 352-354 358 369 374-375 377-378 383-389 438 440-442 458 519 556 560 564 574-575 577 681-685 690 694 698-700 704-705 708 712 775 794 797 801 816-817 835 841 858-868 876 881-882 884-886 898 901 905-913 923 925-937 940-953 960 964 970 978 1028 1103 1107 1110 1114 1124-1129 1133 1171-1190 1194-1196 1198 1200 1202-1206 1210 1212 1214 1228-1233 1345 1357-1359 1373 1379 1383-1395 1398-1400 1405 1407-1410 1419 1423-1424 1426 1429 1433 1445 1449-1453 1455-1456 1464-1474 1481 1516 1536-1538 1542 1546 1548 1553 1566-1567 1570 1624 1628 1637 1646 1664 1666 1668-1669 1673 1678-1679 1685 1687 1693-1695 1697 1699-1701 1744-1746 1755-1763 1768 1784-1795 1815 1819 1825 1829-1849")  # ↳ Ruft mark auf.
mark("E","I","7 9 13 27 39-42 45 49 50 52-53 61-68 70 72 74 80 82 84 86 90-91 93-94 98 100 108-109 111-112 116 118 124-126 128 135-136 145 147 150 152 154 199 203 207-208 214 216 218 234 255 278-280 282-283 299 303-309 312-313 320 338-340 342 358 362-363 365 369 371-372 374 376-378 437 455-456 558 565-566 687-691 706-707 709 827 830 837 870 872 1288-1290 1396 1397 1417 1432 1435 1437-1441 1460 1522-1532 1539 1550-1552 1554-1558 1562 1564-1565 1572 1576-1578 1582-1622 1632-1636 1638-1642 1647-1660 1665 1667 1680 1704 1756-1762 1764-1766 1770-1780 1797-1801 1805-1809 1813-1814 1816-1818 1821-1825")  # ↳ Ruft mark auf.
mark("E","G","90-91 109 115 128 135-136 145 147 150 152 204 207-208 214 218 231 245-248 255 303 306-309 312 371-372 455 687-689 691 706-707 709 1396-1398 1410 1432 1435 1460 1550-1552 1554 1556-1558 1562 1564 1634-1636 1639-1641 1647-1653 1655-1660 1665 1680 1756-1760")  # ↳ Ruft mark auf.
mark("E","D","1546")  # ↳ Ruft mark auf.
# Eine Liste von Prioritäten, Verbote und ein erläuterndes Beispiel sind keine
# eigenständigen Funktionen. Der zugehörige Wortlaut bleibt im Register erhalten.
mark("E","P","268-274 314-315 336 345 370 519 794 898 901 905 908 935-937 946-947 964 970 978 1110 1114 1180 1184 1196 1198 1200 1214 1357 1389 1394 1454 1468 1472 1744")  # ↳ Ruft mark auf.
mark("E","T","17-25 110 1445 1755 1761 1795")  # ↳ Ruft mark auf.
mark("E","I","1574 1749")  # ↳ Ruft mark auf.
mark("E","G","1654")  # ↳ Ruft mark auf.
mark("G","T","1277 1286 1304 1317-1322 1344")  # ↳ Ruft mark auf.
def load(key):  # ↳ Definiert die Funktion load
    file,expected,digest=sources[key]  # ↳ Ergänzt load um file,expected,digest=sources[key]
    raw=(root/"docs"/file).read_bytes().replace(b"\r\n",b"\n")  # ↳ Setzt raw auf (root/"docs"/file).read_bytes().re…
    # Offizielle Quelltexte sind unveränderlich. Neue Aufträge erhalten neue Präfixe.
    assert hashlib.sha256(raw).hexdigest()==digest,file  # ↳ Prüft die Voraussetzung raw).hexdigest()==digest,file
    return raw.decode()  # ↳ Liefert raw.decode()

def block(source,txt):  # ↳ Definiert die Funktion block
    no=0  # ↳ Setzt no auf 0
    body=[];ids=set();rows=Counter();lines=set();heads=set()  # ↳ Setzt body auf [];ids=set();rows=Counter();lines=…
    table=False  # ↳ Setzt table auf False
    def title(line):  # ↳ Definiert die Funktion title
        nonlocal table  # ↳ Ergänzt title um nonlocal table
        table=False  # ↳ Setzt table auf False
        body.extend(["","### "+line,""])  # ↳ Ruft body.extend auf.
    title("Vorspann")  # ↳ Ruft title auf.
    for line,content in enumerate(txt.splitlines(),1):  # ↳ Steuert die Schleife mit line,content in enumerate(txt.splitlines(),1)
        content=content.strip()  # ↳ Setzt content auf content.strip()
        if not content:continue  # ↳ Prüft die Bedingung not content:continue
        if content.startswith("#"):  # ↳ Prüft die Bedingung content.startswith("#")
            m=re.match(r"^#+ (\d+)\. (.+)",content)  # ↳ Setzt m auf re.match(r"^#+ (\d+)\.…
            if m:  # ↳ Prüft die Bedingung m
                no=int(m[1]);heads.add(no);title(f"{source}{no:02d} · {m[2]}")  # ↳ Setzt no auf int(m[1]);heads.add(no);title(f"{s…
            elif "Übergeordnetes Entwicklungsziel" in content:  # ↳ Prüft die Bedingung "Übergeordnetes Entwicklungsziel" in content
                no=54;title("E54 · Übergeordnetes Entwicklungsziel")  # ↳ Setzt no auf 54;title("E54 · Übergeordnetes…
            elif "Phase " in content:title(content.lstrip("# "))  # ↳ Prüft die Bedingung "Phase " in content:title(content.lstrip("# "))
            continue  # ↳ Springt zum nächsten Durchlauf.
        lines.add(line)  # ↳ Ruft lines.add auf.
        if content.endswith(":") and not content.startswith("- "):  # ↳ Prüft die Bedingung content.endswith(":") and not…
            body.extend(["",content,""]);table=False  # ↳ Ruft body.extend auf.
            continue  # ↳ Springt zum nächsten Durchlauf.
        if not table:  # ↳ Prüft die Bedingung not table
            body.extend(["| ID | Anforderung und Kontext | Desktopstatus | Modul | Abhängigkeit | Prüfbezug |","| --- | --- | --- | --- | --- | --- |"])  # ↳ Ruft body.extend auf.
            table=True  # ↳ Setzt table auf True
        module,dep,test=sections[source,no]  # ↳ Ergänzt title um module,dep,test=sections[source,no]
        code=status.get((source,line),"P")  # ↳ Setzt code auf status.get((source,line),"P")
        if source=="E":  # ↳ Prüft die Bedingung source=="E"
            if 1632<=line<=1642:module,dep,test="Core und Client","Build","K1–K11 und Export"  # ↳ Prüft die Bedingung 1632<=line<=1642:module,dep,test="Core und…
            elif 1646<=line<=1660:module,dep,test="Garten","Kern und Art","K2–K6 und Szene"  # ↳ Prüft die Bedingung 1646<=line<=1660:module,dep,test="Garten","Kern…
            elif 1664<=line<=1674:module,dep,test="Landwirtschaft","Boden und Erträge","K4, K9 und Vergleich"  # ↳ Prüft die Bedingung 1664<=line<=1674:module,dep,test="Landwirtschaft…
            elif 1678<=line<=1689:module,dep,test="Handel","Lager und Preise","K2, K3 und K9"  # ↳ Prüft die Bedingung 1678<=line<=1689:module,dep,test="Handel","Lager…
            elif 1693<=line<=1704:module,dep,test="Director","Region","K8, K10 und K11"  # ↳ Prüft die Bedingung 1693<=line<=1704:module,dep,test="Director","Reg…
            elif 1708<=line<=1717:module,dep,test="Forschung","Herkunft und Genetik","Vererbung und Langlauf"  # ↳ Prüft die Bedingung 1708<=line<=1717:module,dep,test="Forschung","He…
            elif 1721<=line<=1730:module,dep,test="Spielwelt","Karte und Dorf","Regionenwechsel"  # ↳ Prüft die Bedingung 1721<=line<=1730:module,dep,test="Spielwelt","Ka…
            elif 1734<=line<=1747:module,dep,test="Erweiterungen","Katalog und Build","Pakete und Lasttest"  # ↳ Prüft die Bedingung 1734<=line<=1747:module,dep,test="Erweiterungen"…
        elif 1229<=line<=1247:module,dep,test="Garten","Kern und Art","K1–K6 und Szene"  # ↳ Prüft die Bedingung 1229<=line<=1247:module,dep,test="Garten","Kern…
        elif 1255<=line<=1268:module,dep,test="Landwirtschaft","Boden und Markt","K2, K4 und Vergleich"  # ↳ Prüft die Bedingung 1255<=line<=1268:module,dep,test="Landwirtschaft…
        elif 1274<=line<=1286:module,dep,test="Spezialisierung","Herkunft und Handel","Forschung und Bilanz"  # ↳ Prüft die Bedingung 1274<=line<=1286:module,dep,test="Spezialisierun…
        elif 1292<=line<=1304:module,dep,test="Spielwelt","Karte und Dorf","Regionenwechsel"  # ↳ Prüft die Bedingung 1292<=line<=1304:module,dep,test="Spielwelt","Ka…
        elif 1310<=line<=1322:module,dep,test="Erweiterungen","Katalog und Build","Pakete und Lasttest"  # ↳ Prüft die Bedingung 1310<=line<=1322:module,dep,test="Erweiterungen"…
        if source=="G" and line in (86,88):test="Ersetzt durch E03"  # ↳ Prüft die Bedingung source=="G" and line in (86,88):test="Ersetzt…
        if code=="P":test="Offen · "+test  # ↳ Prüft die Bedingung code=="P":test="Offen · "+test
        key=f"{source}{no:02d}-{line:04d}"  # ↳ Setzt key auf f"{source}{no:02d}-{line:04d}"
        assert key not in ids  # ↳ Prüft die Voraussetzung key not in ids
        ids.add(key);rows[labels[code]]+=1  # ↳ Ruft ids.add auf.
        value=re.sub(r"^(- |\d+\. )","",content).replace("|","&#124;")  # ↳ Setzt value auf re.sub(r"^(- |\d+\.…
        body.append(f"| {key} | {value} | {labels[code]} | {module} | {dep} | {test} |")  # ↳ Ruft body.append auf.
    assert heads==set(range(1,sources[source][1]+1))  # ↳ Prüft die Voraussetzung range(1,sources[source][1]+1))
    return "\n".join(body),rows,len(lines)  # ↳ Liefert "\n".join(body),rows,len(lines)

def write(file,data):  # ↳ Definiert die Funktion write
    name=root/file  # ↳ Setzt name auf root/file
    if "--check" in sys.argv:  # ↳ Prüft die Bedingung "--check" in sys.argv
        assert name.read_text(encoding="utf-8")==data,f"Regenerieren: {name}"  # ↳ Prüft die Voraussetzung encoding="utf-8")==data,f"Regenerieren: {name}"
    else:name.write_text(data,encoding="utf-8",newline="\n")  # ↳ Verarbeitet den übrigen Fall.

main,extra=load("G"),load("E")  # ↳ Ergänzt write um main,extra=load("G"),load("E")
write("Bloom-Prosper-Masterauftrag.md", """# Bloom & Prosper – Deine Welt, dein Hof

**Historische Gesamtfassung · 13. Dezember 2026**

Für den heutigen Spielstand gelten das [3D-Master-Konzept](docs/Weitental2/MASTER_CONCEPT.md) und das [aktuelle Register](FEATURE_REGISTRY.md). Die nachfolgende frühere Rangfolge gilt nur innerhalb der archivierten Aufträge.

## Geltung und Lesereihenfolge

Teil I erhält den vollständigen ursprünglichen Auftrag. Teil II ist die verbindliche Erweiterung. Bei Widersprüchen hat Teil II Vorrang. Insbesondere ersetzen dessen Abschnitte 1, 3 und 50 den früheren Browser-Vorrang und die alte Phasenfolge. Das primäre Auslieferungsziel ist BloomAndProsper.exe für Windows x64, eigenständig und offline. Alle bisherigen Spielmechaniken und die Referenzfassung bleiben erhalten.

Die beiden gleichlautenden Eingaben zur Erweiterung wurden einmal übernommen. Die Ziele beschreiben den gesamten geplanten Ausbau. Den nachgewiesenen Stand markieren PROJECT_STATUS.md, TESTING.md und FEATURE_REGISTRY.md im Quellpaket.

---

# Teil I · Ursprünglicher Entwicklungsauftrag

"""+main.rstrip()+"\n\n---\n\n# Teil II · Verbindliche Erweiterung für den Desktop\n\n"+extra.rstrip()+"\n")  # ↳ Ergänzt write um """+main.rstrip()+"\n\n---\n\n#…
a,c,na=block("G",main);b,d,nb=block("E",extra)  # ↳ Ergänzt write um a,c,na=block("G",main);b,d,nb=block(…
summary=c+d  # ↳ Setzt summary auf c+d
intro=f"""# Anforderungsregister · Bloom & Prosper 0.2.0

Stand 13. Dezember 2026. **{sum(summary.values()):,} einzeln referenzierbare Einträge** aus dem [Grundauftrag](docs/ENTWICKLUNGSAUFTRAG.md) und der [Windows-Erweiterung](docs/ERWEITERUNG_WINDOWS.md). Die gleichlautende zweite Kopie der Erweiterung wird einmal gezählt. Alle 45 und 53 nummerierten Abschnitte sind erfasst.

## Leseschlüssel

- G benennt den ursprünglichen Auftrag, E die Erweiterung. Nach dem Abschnitt folgt die vierstellige Zeilennummer im unveränderten Quelldokument. Der Vorspann erhält 00, der abschließende Zieltext der Erweiterung 54.
- Eine Listenposition oder ein zusammenhängender Quellabsatz bildet einen Eintrag. Einleitende Zeilen stehen über der zugehörigen Tabelle. Überschriften geben den Kontext. Beispiele und wiederholte Vorgaben bleiben erkennbar. Die Zahl der Einträge ist keine Anzahl unterschiedlicher Spielfunktionen.
- Der Status bezieht sich auf den nativen Stand. Geplant bedeutet auch, dass eine weitergehende Anforderung noch keinen eigenständigen Nachweis hat. Teilweise implementiert bezeichnet einen begrenzten Anwendungsfall. Getestet gilt ausschließlich für den Umfang im [Testprotokoll](TESTING.md). Bei offenen Einträgen bezeichnet der Prüfbezug das künftige Prüffeld. K1 bis K11 sind Testgruppen. Szene bezeichnet den Linux-Lauf. Die Windows-Abnahme ist offen.
- Überarbeitungsbedarf bei G04 bezeichnet die durch E03 abgelöste Plattformwahl. Die [neue Reihenfolge](ROADMAP.md) hat Vorrang vor früheren Phasenangaben. Modulnamen für geplante Funktionen bezeichnen Zuständigkeiten im Entwurf.
- Änderungen an der Zuordnung erfolgen in [registry.py](native/Tools/registry.py). Die Quellen sind über Prüfsummen gebunden. Neue Aufträge separat hinzufügen, damit bestehende IDs stabil bleiben.

| Status | Einträge |
| --- | ---: |
""".replace(f"{sum(summary.values()):,}",f"{sum(summary.values()):,}".replace(",","."))  # ↳ Ergänzt write um """.replace(f"{sum(summary.values())…
intro+="".join(f"| {v} | {summary[v]} |\n" for v in labels.values())  # ↳ Aktualisiert intro über += mit "".join(f"| {v} | {summary[v]} |\n" for v in…
write("FEATURE_REGISTRY-0.2.0.md",intro+"\n## Teil I · Grundauftrag\n"+a+"\n\n## Teil II · Windows-Erweiterung\n"+b+"\n")  # ↳ Ruft write auf.
print("Register",sum(c.values()),"+",sum(d.values()),"=",sum(summary.values()),"Einträge,",na+nb,"inhaltliche Quellzeilen",dict(summary))  # ↳ Gibt "Register",sum(c.values()),"+",sum(d.values()),"… aus.
from register3d import generate  # ↳ Bindet register3d import generate ein.
generate(root,write,strict="--check" in sys.argv or "--require-logs" in sys.argv)  # ↳ Ruft generate auf.
