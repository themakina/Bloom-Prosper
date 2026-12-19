"""Dateiübersicht, Prüfung und lokale Zeilenansicht für Bloom & Prosper."""  # ↳ Ergänzt den aktuellen Ausdruck um """Dateiübersicht, Prüfung und…
import argparse  # ↳ Bindet argparse ein.
import ast  # ↳ Bindet ast ein.
import collections  # ↳ Bindet collections ein.
import json  # ↳ Bindet json ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
import posixpath  # ↳ Git und glTF verwenden Schrägstriche auf allen Plattformen.
import re  # ↳ Bindet re ein.
import subprocess  # ↳ Bindet subprocess ein.
import sys  # ↳ Bindet sys ein.
from urllib.parse import unquote, urlsplit  # ↳ Zerlegt lokale Modellverweise ohne Netzwerkzugriff.
import webbrowser  # ↳ Bindet webbrowser ein.
from xml.etree import ElementTree  # ↳ Bindet xml.etree import ElementTree ein.

from arbeitsplan import areas  # ↳ Bindet arbeitsplan import areas ein.
from zeilenhilfe import CODE, separate, explain  # ↳ Bindet zeilenhilfe import CODE, separate, explain ein.

ROOT = Path(__file__).resolve().parents[2]  # ↳ Setzt ROOT auf Path(__file__).resolve().parents[2…
LIST = 'docs/Entwicklung/Dateien.tsv'  # ↳ Setzt LIST auf 'docs/Entwicklung/Dateien.tsv'
START = 'native/Core/Planting.cs'  # ↳ Setzt START auf 'native/Core/Planting.cs'
EXTRA = {'.csproj', '.props', '.yml', '.css', '.godot', '.tscn', '.cfg', '.html', '.in', '.sln', '.svg', '.gitattributes', '.gitignore'}  # ↳ Setzt EXTRA auf {'.csproj', '.props', '.yml'…
ARCHIVE = ('Historie/', 'docs/Hofgarten/Archiv/', 'tests/fixtures/',  # ↳ Trennt geschützte Referenzen von den aktiven Eingaben.
           'native/Tools/Pruefwechsel-', 'native/Tools/Dezimalwechsel-', 'native/Tools/Ortswechsel-')  # ↳ Behält frühere Signaturvergleiche als Referenz.
GENERATED = {'Anforderungsregister.html','FEATURE_REGISTRY.md','MIGRATION_MATRIX.md',  # ↳ Setzt GENERATED auf {'Anforderungsregister.html','FEAT…
             'REGISTRY_AUDIT.md','MECHANIKEN.tsv','docs/Weitental2/Betriebsvergleich.html',  # ↳ Ergänzt den aktuellen Ausdruck um 'REGISTRY_AUDIT.md','MECHANIKEN.tsv'…
             'docs/Hofgarten/ABHAENGIGKEITEN.md','docs/Weitental2/Pflanzenbestand.tsv',  # ↳ Ergänzt den aktuellen Ausdruck um 'docs/Hofgarten/ABHAENGIGKEITEN.md'…
             'native/Tal/packages.lock.json','native/Tal/packages.export.lock.json',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/Tal/packages.lock.json','nat…
             'vorschau/browser/package-lock.json',LIST}  # ↳ Ergänzt den aktuellen Ausdruck um 'vorschau/browser/package-lock.json'…
MAGIC = {'.ttf':b'\0\1\0\0','.woff':b'wOFF','.webp':b'RIFF','.png':b'\x89PNG\r\n\x1a\n',  # ↳ Setzt MAGIC auf {'.ttf':b'\0\1\0\0','.woff':b'wOFF…
         '.jpg':b'\xff\xd8','.bloomtal':b'BPTAL','.bak':b'BPTAL','.bpm':b'BPBOT',  # ↳ Legt den Eintrag .jpg fest.
         '.bundle':b'# v2 git bundle','.hdr':b'#?RADIANCE','.pdf':b'%PDF'}  # ↳ Legt den Eintrag .bundle fest.
GROUPS = [  # ↳ Setzt GROUPS auf [
    ('native/TalTests/', 'Kernproben und Windows-Paket'), ('native/Checks/', 'Kompatibilitätsprüfung'),  # ↳ Ergänzt den aktuellen Ausdruck um ('native/TalTests/', 'Kernproben…
    ('native/TalCore/Inhalte/', 'Katalogquelle'), ('native/TalCore/Flora/', 'Pflanzenbuch'),  # ↳ Ergänzt den aktuellen Ausdruck um ('native/TalCore/Inhalte/'…
    ('native/TalCore/', 'Hofsimulation'), ('native/Core/', 'Gemeinsame Spielregeln'),  # ↳ Ergänzt den aktuellen Ausdruck um ('native/TalCore/'…
    ('native/Tal/Art/', 'Spielgrafik'), ('native/Tal/Surfaces/', 'Oberflächen'),  # ↳ Ergänzt den aktuellen Ausdruck um ('native/Tal/Art/', 'Spielgrafik')…
    ('native/Tal/Haven/', 'Modelle und Materialien'), ('native/Tal/', 'Godot-Client'),  # ↳ Ergänzt den aktuellen Ausdruck um ('native/Tal/Haven/', 'Modelle und…
    ('native/Tools/', 'Entwicklungswerkzeug'),  # ↳ Ergänzt den aktuellen Ausdruck um ('native/Tools/'…
    ('native/Licenses/', 'Lizenznachweis'), ('native/', 'Projekt und Start'),  # ↳ Ergänzt den aktuellen Ausdruck um ('native/Licenses/'…
    ('docs/Entwicklung/', 'Entwicklungsanleitung'), ('docs/BloomContent/', 'Katalog'),  # ↳ Ergänzt den aktuellen Ausdruck um ('docs/Entwicklung/'…
    ('docs/Hofgarten/', 'Funktionsregister'), ('docs/Weitental2/Tests','Prüfprotokoll und Messdaten'),  # ↳ Ergänzt den aktuellen Ausdruck um ('docs/Hofgarten/'…
    ('docs/Weitental2/', 'Spielhilfe und Fachtexte'),  # ↳ Ergänzt den aktuellen Ausdruck um ('docs/Weitental2/', 'Spielhilfe…
    ('docs/', 'Dokumentation'), ('Historie/', 'Quellarchiv'), ('vorschau/', 'Fachmarktvorschau'),  # ↳ Ergänzt den aktuellen Ausdruck um ('docs/', 'Dokumentation')…
    ('tests/fixtures/', 'Alte Spielstände für den Kompatibilitätstest'),  # ↳ Hält die Eingaben für Bloom.Checks erkennbar.
    ('.github/', 'GitHub Actions')]  # ↳ Ergänzt den aktuellen Ausdruck um ('.github/', 'GitHub Actions')]
TASKS = {  # ↳ Setzt TASKS auf {
    'native/Core/Planting.cs':'Berechnet Pflanzplätze, Saatportionen und Grundertrag je Beetfläche.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/Core/Planting.cs':'Berechnet…
    'native/TalCore/BedOutline.cs':'Prüft die Geometrie einzelner Beete und verteilt die Wurzeln.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/TalCore/BedOutline.cs':'Prüf…
    'native/TalCore/BedSections.cs':'Teilt Beete und führt die Bodenwerte leerer Bereiche wieder zusammen.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/TalCore/BedSections.cs':'Tei…
    'native/Core/Cultivation.cs':'Bucht Pflege, Wachstum, Rückschnitt und Ernte.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/Core/Cultivation.cs':'Bucht…
    'native/TalCore/Irrigation.cs':'Rechnet Bodenfeuchte, Kannenvolumen und Teilgaben gegeneinander ab.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/TalCore/Irrigation.cs':'Rech…
    'native/TalCore/ValleyStore.cs':'Speichert und lädt Höfe und prüft den Datenbestand.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/TalCore/ValleyStore.cs':'Spe…
    'native/Tal/FreeBeds.cs':'Baut Boden, Rand und Bepflanzung aus den gemeinsamen Konturen auf.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/Tal/FreeBeds.cs':'Baut…
    'native/TalCore/Activity.cs':'Koordiniert die Ausführung und den Abschluss von Arbeitsaufträgen.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/TalCore/Activity.cs':'Koordi…
    'native/Tal/SketchPanel.cs':'Stellt Werkzeuge und Vorschau zum Zeichnen bereit.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/Tal/SketchPanel.cs':'Stellt…
    'native/TalTests/ShapeTests.cs':'Prüft Flächen, geteilte Beete und den Fortbestand beim Laden.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/TalTests/ShapeTests.cs':'Prü…
    'native/Tal/GardenChecks.cs':'Prüft die Bedienwege im Godot-Client.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/Tal/GardenChecks.cs':'Prüft…
    'native/TalCore/Valley.cs':'Verbindet Hofzustand, Zeit und gemeinsame Spielregeln.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/TalCore/Valley.cs':'Verbinde…
    'native/Tal/Main.cs':'Steuert den Einstieg in den Godot-Client.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/Tal/Main.cs':'Steuert den…
    'native/TalTests/FarmFixtures.cs':'Bündelt Speicherproben, Chargen und den Radieschenhof. Jeder Test behält seine eigenen Wartebedingungen.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/TalTests/FarmFixtures.cs':'B…
    'native/Tools/Probe.props':'Teilt das ausführbare Projektformat und TalCore zwischen sechs Prüfprogrammen.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/Tools/Probe.props':'Teilt…
    'native/Tools/Methoden/Zeilen.cs':'Liest C# mit Roslyn und vergleicht Syntax und Codeelemente.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/Tools/Methoden/Zeilen.cs':'L…
    'native/Tools/quellblick.py':'Prüft den Git-Bestand und erzeugt diese lokale Leseansicht.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/Tools/quellblick.py':'Prüft…
    'native/Tools/zeilenhilfe.py':'Liest markierte Erklärungen und ergänzt Lesehilfen für geschützte Abschnitte.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/Tools/zeilenhilfe.py':'Liest…
    'native/Tools/arbeitsplan.py':'Verbindet Anforderungen, Methoden und Prüffälle.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/Tools/arbeitsplan.py':'Verbi…
    'native/Tools/inhalte.py':'Validiert die Katalogquellen und erzeugt die veröffentlichten Übersichten.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/Tools/inhalte.py':'Validiert…
    'native/Tools/dokulinks.py':'Prüft relative Markdown-Links und Abschnittsziele.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/Tools/dokulinks.py':'Prüft…
    'native/Tools/registry.py':'Erzeugt das Register aus den zentralen Fachquellen.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/Tools/registry.py':'Erzeugt…
    'native/Tools/quellblick.html.in':'Legt die Offline-Ansicht und ihre Suche fest. Der Generator setzt die Daten beim Erstellen ein.',  # ↳ Ergänzt den aktuellen Ausdruck um 'native/Tools/quellblick.html.in':'L…
    'vorschau/browser/quellblick.mjs':'Prüft die Leseansicht mit Chromium in drei Größen.',  # ↳ Ergänzt den aktuellen Ausdruck um 'vorschau/browser/quellblick.mjs':'P…
    'docs/Entwicklung/Einstieg.md':'Erklärt den ersten lokalen Start und wo eine Änderung hingehört.',  # ↳ Ergänzt den aktuellen Ausdruck um 'docs/Entwicklung/Einstieg.md':'Erkl…
    'AGENTS.md':'Startregeln für KI und Entwickler.', 'PROJECT_STATUS.md':'Legt den Einstieg und den geprüften Stand fest.',  # ↳ Legt den Eintrag AGENTS.md fest.
    'README.md':'Einstieg für Spieler und Verweis zur Dokumentation.', LIST:'Index aller versionierten Dateien.'}  # ↳ Legt den Eintrag README.md fest.


def git(*args):  # ↳ Definiert die Funktion git
    return subprocess.check_output(['git',*args],cwd=ROOT)  # ↳ Liefert subprocess.check_output(['git',*args],cwd=ROOT)


def inventory():  # ↳ Definiert die Funktion inventory
    entries = {}  # ↳ Setzt entries auf {}
    for entry in git('ls-files','-s','-z').decode().split('\0'):  # ↳ Steuert die Schleife mit entry in…
        if not entry:  # ↳ Prüft die Bedingung not entry
            continue  # ↳ Springt zum nächsten Durchlauf.
        meta, name = entry.split('\t',1)  # ↳ Ergänzt inventory um meta, name = entry.split('\t',1)
        mode, digest, stage = meta.split()  # ↳ Ergänzt inventory um mode, digest, stage = meta.split()
        if stage != '0' or mode not in {'100644','100755'}:  # ↳ Prüft die Bedingung stage != '0' or mode not in {'100644','100755'}
            raise ValueError('Ungeklärter Git-Eintrag '+name)  # ↳ Bricht mit ValueError('Ungeklärter Git-Eintrag '+name) ab.
        entries[name] = digest  # ↳ Setzt entries[name] auf digest
    return entries  # ↳ Liefert entries


def role(name):  # ↳ Unterscheidet aktive Quellen, abgeleitete Dateien, Ressourcen und Referenzen.
    if name.startswith(ARCHIVE) or re.match(r'docs/Weitental2/Tests\d+/',name):  # ↳ Markiert geschützte Eingaben und abgeschlossene Proben.
        return 'Referenz'  # ↳ Liefert 'Referenz'
    if (name in GENERATED or name.startswith('docs/BloomContent/') and not name.endswith('.psv') or  # ↳ Prüft die Bedingung (name in GENERATED or…
        name.startswith('docs/Hofgarten/') and name.endswith('.tsv') or name.endswith(('.import','.uid'))):  # ↳ Ruft name.startswith auf.
        return 'Erzeugt'  # ↳ Liefert 'Erzeugt'
    if name.startswith('native/Licenses/') or name.endswith(('.woff','.svg','.hdr','.ttf','.jpg','.webp','.png','.blend','.bin','.gltf','.bloomtal','.bpm')):  # ↳ Prüft die Bedingung name.startswith('native/Licenses/') or…
        return 'Ressource'  # ↳ Liefert 'Ressource'
    return 'Quelle'  # ↳ Liefert 'Quelle'


def area(name):  # ↳ Definiert die Funktion area
    return next((label for prefix,label in GROUPS if name.startswith(prefix)), 'Projekt')  # ↳ Liefert next((label for prefix,label in GROUPS if…


def godot_partner(name, text, paths, project, uids):  # ↳ Ordnet jede vorhandene Begleitdatei ihrem versionierten Original zu.
    original, kind = name.rsplit('.',1)  # ↳ Entfernt nur die Endung der Begleitdatei.
    if original not in paths:  # ↳ Eine rein lokale Kopie reicht in einer frischen Arbeitskopie nicht aus.
        raise ValueError('Godot-Original fehlt im Git-Bestand '+original)  # ↳ Nennt auch bei verwaisten Skriptkennungen die erwartete Datei.
    if kind=='import':  # ↳ Eine Importdatei darf nicht auf ein anderes vorhandenes Bild zeigen.
        fields = collections.defaultdict(list)  # ↳ Bewahrt doppelte Einträge für die Prüfung auf.
        for key, value in re.findall(r'^[ \t]*(uid|source_file)[ \t]*=(.*)$',text,re.M):  # ↳ Liest die verwendeten Godot-Felder ohne Zugriff auf den Editor.
            fields[key].append(value.strip())  # ↳ Akzeptiert auch Windows-Zeilenenden und Abstände am Gleichheitszeichen.
        source = 'res://'+original.removeprefix(project)  # ↳ Godot bezieht die Pfade auf den Projektordner.
        if fields['source_file']!=['"'+source+'"']:  # ↳ Verlangt genau die zum Namen passende Quelle.
            raise ValueError('Godot-Import erwartet genau eine Quelle '+source)  # ↳ Meldet fehlende und widersprüchliche Einträge.
        if len(fields['uid'])!=1 or not re.fullmatch(r'"[^"]+"',fields['uid'][0]):  # ↳ Schließt fehlende und doppelte Deklarationen aus.
            raise ValueError('Godot-Import ohne eindeutige ID')  # ↳ Der Dateiname erscheint im Prüfbericht.
        uid = fields['uid'][0][1:-1]  # ↳ Entfernt die Anführungszeichen vor dem gemeinsamen Vergleich.
    else:  # ↳ Skripte ohne versionierte Begleitdatei bleiben zulässig.
        uid = text.strip()  # ↳ Die separate Kennungsdatei enthält nur die ID.
    if not re.fullmatch(r'uid://[a-z0-9]+',uid):  # ↳ Wendet dieselbe Formatkontrolle auf beide Quellen an.
        raise ValueError('Godot-ID')  # ↳ Die Dateiprüfung ergänzt den betroffenen Pfad.
    if uid in uids:  # ↳ Schließt Überschneidungen zwischen Import- und Skriptkennungen ein.
        raise ValueError(f'Godot-ID {uid} bereits in {uids[uid]}')  # ↳ Zeigt beide Seiten der Kollision.
    uids[uid] = name  # ↳ Die Zuordnung gilt nur für den laufenden Prüfdurchgang.


def model_links(name, doc, paths, project):  # ↳ Prüft die externen Puffer und Bildquellen eines glTF-Modells.
    for group in ('buffers','images'):  # ↳ Eingebettete Bilddaten können auf einen Pufferabschnitt zeigen.
        items = doc.get(group,[]) if isinstance(doc,dict) else None  # ↳ Beide Listen sind optional.
        if not isinstance(items,list) or not all(isinstance(item,dict) for item in items):  # ↳ Erkennt beschädigte Einträge vor der Pfadauswertung.
            raise ValueError('Ungültige glTF-Liste '+group)  # ↳ Der übrige Git-Bestand wird trotzdem geprüft.
        for item in items:  # ↳ Prüft jeden lokalen Bild- oder Pufferverweis.
            if group=='images' and 'bufferView' in item and 'uri' not in item:  # ↳ Dieses Bild benötigt keine separate Datei.
                continue  # ↳ Der zugehörige Puffer wird bereits oben geprüft.
            uri = item.get('uri')  # ↳ Externe Quellen benötigen einen nichtleeren Verweis.
            if not isinstance(uri,str) or not uri:  # ↳ Behandelt beschädigte Verweise als normalen Prüffehler.
                raise ValueError('glTF-Verweis fehlt in '+group)  # ↳ Verortet die Lücke in der Bild- oder Pufferliste.
            ref = urlsplit(uri)  # ↳ Hier wird kein Link geöffnet.
            if ref.scheme=='data':  # ↳ Daten direkt im Modell brauchen keinen Eintrag in Git.
                continue  # ↳ Für eingebettete Daten gilt kein Dateipfad.
            local = unquote(ref.path,errors='strict')  # ↳ Löst auch Leerzeichen und kodierte Pfadbestandteile vor dem Vergleich auf.
            target = posixpath.normpath(posixpath.join(posixpath.dirname(name),local))  # ↳ Relative Unterordner beziehen sich auf das Modell.
            if (ref.scheme or ref.netloc or not local or '\\' in local or target not in paths or  # ↳ Prüft auch unter Windows die exakte Schreibweise aus Git.
                    not target.startswith(project)):  # ↳ Verhindert Verweise aus dem exportierbaren Projekt heraus.
                raise ValueError('Kein lokales glTF-Ziel im Git-Bestand '+uri)  # ↳ Fremde Quellen werden nicht heruntergeladen.
            asset = (ROOT/target).resolve()  # ↳ Prüft nach dem Git-Abgleich auch das tatsächliche Ziel im Arbeitsbaum.
            if not asset.is_relative_to(ROOT/project) or not asset.is_file():  # ↳ Auch umgeleitete Unterordner müssen im Projekt bleiben.
                raise ValueError('glTF-Datei fehlt im Projekt '+uri)  # ↳ Gibt bei einer fehlenden Datei zusätzlich das betroffene Modell an.
            if group=='buffers' and asset.stat().st_size != item.get('byteLength'):  # ↳ Vergleicht die Größe des versionierten Puffers mit dem Modell.
                raise ValueError('Abweichender Modellpuffer '+uri)  # ↳ Erkennt abgeschnittene oder ausgetauschte Daten.


def checked(path, data, paths, projects):  # ↳ Nutzt den bereits einmal eingelesenen Git-Bestand.
    suffix = path.suffix  # ↳ Wählt die zum Dateityp passende Prüfung.
    name = path.relative_to(ROOT).as_posix()  # ↳ Vergleicht Dateipfade in der Schreibweise des Index.
    project = next((root for root in projects if name.startswith(root)),None)  # ↳ Das nächstgelegene versionierte Godot-Projekt bestimmt den Geltungsbereich.
    if project is not None and suffix in {'.jpg','.webp','.hdr','.ttf','.gltf'} and name+'.import' not in paths:  # ↳ Die importierten Ressourcen des Spiels benötigen ihre Einstellungen.
        raise ValueError('Godot-Import fehlt im Git-Bestand '+name+'.import')  # ↳ Prüft auch die Gegenrichtung vom Original zum Import.
    if not data:  # ↳ Prüft die Bedingung not data
        raise ValueError('Leere Datei')  # ↳ Bricht mit ValueError('Leere Datei') ab.
    if suffix in MAGIC:  # ↳ Prüft die Bedingung suffix in MAGIC
        if not data.startswith(MAGIC[suffix]) or suffix=='.webp' and data[8:12]!=b'WEBP':  # ↳ Prüft die Bedingung not data.startswith(MAGIC[suffix]) or…
            raise ValueError('Dateikennung passt nicht zum Format')  # ↳ Bricht mit ValueError('Dateikennung passt nicht zum… ab.
        return 'Dateikennung'  # ↳ Liefert 'Dateikennung'
    if suffix in {'.bin','.blend','.bloom'}:  # ↳ Prüft die Bedingung suffix in {'.bin','.blend','.bloom'}
        return 'Binärbestand'  # ↳ Liefert 'Binärbestand'
    text = data.decode('utf-8-sig')  # ↳ Setzt text auf data.decode('utf-8-sig')
    if suffix in {'.json','.gltf'}:  # ↳ Prüft die Bedingung suffix in {'.json','.gltf'}
        doc = json.loads(text)  # ↳ Setzt doc auf json.loads(text)
        if suffix == '.gltf':  # ↳ Prüft die Bedingung suffix == '.gltf'
            model_links(name,doc,paths,project or '')  # ↳ Prüft Modellbilder und Puffer einschließlich der externen Dateigrößen.
        return 'glTF und Puffer' if suffix == '.gltf' else 'JSON'  # ↳ Liefert 'glTF und Puffer' if suffix == '.gltf' else…
    if suffix == '.jsonl':  # ↳ Prüft die Bedingung suffix == '.jsonl'
        for line in text.splitlines():  # ↳ Steuert die Schleife mit line in text.splitlines()
            if line.strip():  # ↳ Prüft die Bedingung line.strip()
                json.loads(line)  # ↳ Ruft json.loads auf.
        return 'JSON-Zeilen'  # ↳ Liefert 'JSON-Zeilen'
    if suffix in {'.csproj','.props','.svg'}:  # ↳ Prüft die Bedingung suffix in {'.csproj','.props','.svg'}
        ElementTree.fromstring(text)  # ↳ Ruft ElementTree.fromstring auf.
        return 'SVG-XML' if suffix == '.svg' else 'Projekt-XML'  # ↳ Liefert 'SVG-XML' if suffix == '.svg' else 'Projekt-XML'
    if suffix == '.py':  # ↳ Prüft die Bedingung suffix == '.py'
        ast.parse(text,filename=str(path))  # ↳ Ruft ast.parse auf.
        return 'Python-Syntax'  # ↳ Liefert 'Python-Syntax'
    if suffix in {'.import','.uid'}:  # ↳ Godot-Kennungen sind über beide Arten von Begleitdateien eindeutig.
        if project is None:  # ↳ Lokale, nicht versionierte Projektdateien können keine Referenz begründen.
            raise ValueError('Godot-Projekt fehlt im Git-Bestand')  # ↳ Kein Zugriff auf Verzeichnisse außerhalb des Projekts.
        godot_partner(name,text,paths,project,projects[project])  # ↳ Prüft die Zuordnung ohne Aufruf des Editors.
        return 'Godot-Original' if suffix=='.import' else 'Godot-ID'  # ↳ Der Dateiindex behält seine bestehenden Bezeichnungen.
    return 'Quelltext' if suffix in CODE else 'UTF-8'  # ↳ Liefert 'Quelltext' if suffix in CODE else 'UTF-8'


def read_index():  # ↳ Definiert die Funktion read_index
    """Verwendet Dateinamen aus Git und folgt keinen Verweisen aus Nutzdaten."""  # ↳ Ergänzt read_index um """Verwendet Dateinamen aus Git und…
    paths = inventory()  # ↳ Setzt paths auf inventory()
    roots = [p.removesuffix('project.godot') for p in paths if posixpath.basename(p)=='project.godot']  # ↳ Ermittelt Godot-Projekte aus Git statt aus lokalen Dateien.
    projects = {p:{} for p in sorted(roots,key=len,reverse=True)}  # ↳ Führt die Kennungen pro Projekt und prüft tiefere Ordner zuerst.
    files = areas()  # ↳ Setzt files auf areas()
    identical = collections.defaultdict(list)  # ↳ Setzt identical auf collections.defaultdict(list)
    for name, blob in paths.items():  # ↳ Steuert die Schleife mit name, blob in paths.items()
        identical[blob].append(name)  # ↳ Ergänzt read_index um identical[blob].append(name)
    rows = []  # ↳ Setzt rows auf []
    failures = []  # ↳ Setzt failures auf []
    for name, blob in sorted(paths.items()):  # ↳ Steuert die Schleife mit name, blob in sorted(paths.items())
        p = ROOT/name  # ↳ Setzt p auf ROOT/name
        try:  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
            if any(char in name for char in '\r\n\t'):  # ↳ Prüft die Bedingung any(char in name for char in '\r\n\t')
                raise ValueError('Dateiname lässt sich nicht in die Tabelle schreiben')  # ↳ Bricht mit ValueError('Dateiname lässt sich nicht in die… ab.
            if p.is_symlink() or not p.resolve().is_relative_to(ROOT) or not p.is_file():  # ↳ Prüft die Bedingung p.is_symlink() or not…
                raise ValueError('Kein regulärer Pfad im Repository')  # ↳ Bricht mit ValueError('Kein regulärer Pfad im Repository') ab.
            data = p.read_bytes()  # ↳ Setzt data auf p.read_bytes()
            test = checked(p, data, paths, projects)  # ↳ Verbindet die Einzelprüfung mit dem gemeinsamen Git-Bestand.
        except (ValueError, OSError, SyntaxError, ElementTree.ParseError) as problem:  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
            failures.append(f'{name} · {problem}')  # ↳ Ruft failures.append auf.
            continue  # ↳ Springt zum nächsten Durchlauf.
        owner = files.get(name,{})  # ↳ Setzt owner auf files.get(name,{})
        codes = ' '.join('BP-'+k for k in owner.get('ids',[]))  # ↳ Setzt codes auf ' '.join('BP-'+k for k in…
        label = area(name)  # ↳ Setzt label auf area(name)
        if not codes and name.startswith(('native/Tools/', '.github/workflows/')):  # ↳ Prüft die Bedingung not codes and name.startswith(('native/Tools/'…
            codes = 'BP-115'  # ↳ Setzt codes auf 'BP-115'
        twins = identical[blob]  # ↳ Setzt twins auf identical[blob]
        peer = twins[0] if len(twins)>1 else ''  # ↳ Setzt peer auf twins[0] if len(twins)>1 else ''
        if peer==name:  # ↳ Prüft die Bedingung peer==name
            peer=twins[1]  # ↳ Setzt peer auf twins[1]
        rows.append(dict(path=name, group=label, role=role(name), type=owner.get('role',''),  # ↳ Ruft rows.append auf.
                         bp=codes, test=test, same=peer, bytes=len(data), git=blob,  # ↳ Setzt bp auf codes, test=test, same=peer…
                         task=TASKS.get(name,'')))  # ↳ Setzt task auf TASKS.get(name,'')))
    if failures:  # ↳ Prüft die Bedingung failures
        raise ValueError('\n'.join(failures))  # ↳ Bricht mit ValueError('\n'.join(failures)) ab.
    return rows  # ↳ Übergibt die vollständig geprüften Pfade an Index und Ansicht.


def table(rows):  # ↳ Definiert die Funktion table
    # Die Indexdatei enthält weder die eigene Größe noch einen selbstbezüglichen Hash.
    keys = ['path','role','group','type','bp','test','same']  # ↳ Setzt keys auf ['path','role','group','type','bp'…
    header = 'Datei\tStand\tBereich\tRolle\tAnforderungen\tFormprüfung\tInhaltsgleich mit'  # ↳ Setzt header auf 'Datei\tStand\tBereich\tRolle\tAnf…
    return header+'\n'+''.join('\t'.join(row[k] or '–' for k in keys)+'\n' for row in rows)  # ↳ Liefert header+'\n'+''.join('\t'.join(row[k] or '–' for…


def revisions():  # ↳ Definiert die Funktion revisions
    """Liest die letzte Änderung je Pfad auf der ersten Elternlinie des aktuellen Stands."""  # ↳ Ergänzt revisions um """Liest die letzte Änderung je…
    result = {}  # ↳ Setzt result auf {}
    stamp = ''  # ↳ Setzt stamp auf ''
    header = True  # ↳ Setzt header auf True
    history = git('log','--first-parent','--no-renames','--format=%x00%h %cs','--name-only','-z','HEAD')  # ↳ Setzt history auf git('log','--first-parent','--no-r…
    for item in history.decode('utf-8',errors='replace').split('\0'):  # ↳ Steuert die Schleife mit item in…
        if not item:  # ↳ Prüft die Bedingung not item
            header = True  # ↳ Setzt header auf True
        elif header:  # ↳ Prüft die Bedingung header
            stamp = item  # ↳ Setzt stamp auf item
            header = False  # ↳ Setzt header auf False
        else:  # ↳ Verarbeitet den übrigen Fall.
            result.setdefault(item.lstrip('\n'),stamp)  # ↳ Ruft result.setdefault auf.
    changed = git('diff','HEAD','--name-only','-z').decode().split('\0')  # ↳ Setzt changed auf git('diff','HEAD','--name-only','-…
    for name in changed:  # ↳ Steuert die Schleife mit name in changed
        result[name] = 'lokal geändert'  # ↳ Setzt result[name] auf 'lokal geändert'
    return result  # ↳ Liefert result


def source_rows(path):  # ↳ Definiert die Funktion source_rows
    if (path.suffix or path.name) not in CODE|EXTRA or path.name in {'Anforderungsregister.html','Betriebsvergleich.html'}:  # ↳ Prüft die Bedingung (path.suffix or path.name) not in CODE|EXTRA or…
        return []  # ↳ Liefert []
    entries = []  # ↳ Setzt entries auf []
    scope = ''  # ↳ Setzt scope auf ''
    for line in path.read_text(encoding='utf-8-sig').splitlines():  # ↳ Steuert die Schleife mit line in…
        content, note = separate(line)  # ↳ Ergänzt source_rows um content, note = separate(line)
        title = re.match(r'\s*(?:async\s+)?(?:def|class|function)\s+([\w-]+)',content)  # ↳ Setzt title auf re.match(r'\s*(?:async\s+)?(?:def|…
        if title:  # ↳ Prüft die Bedingung title
            scope = title[1]  # ↳ Setzt scope auf title[1]
        if content.strip() and not note.strip():  # ↳ Prüft die Bedingung not note and content.strip()
            note = explain(content,scope)  # ↳ Setzt note auf explain(content,scope)
            if note=='Hinweis im Quelltext':  # ↳ Prüft die Bedingung note=='Hinweis im Quelltext'
                note = 'Kommentar im Original'  # ↳ Setzt note auf 'Kommentar im Original'
            if not note.strip():  # ↳ Prüft die Laufzeittexte auch beim Öffnen der Ansicht.
                raise ValueError(f"{path} Zeile {len(entries)+1} ohne Lesehilfe")  # ↳ Meldet die betroffene Stelle im Original.
        entries.append([content, note])  # ↳ Ruft entries.append auf.
    return entries  # ↳ Liefert entries


def render(rows, destination):  # ↳ Definiert die Funktion render
    if destination.exists() and not destination.is_file():  # ↳ Prüft die Bedingung destination.exists() and not…
        raise ValueError('Das Ziel muss eine HTML-Datei sein')  # ↳ Bricht mit ValueError('Das Ziel muss eine HTML-Datei sein') ab.
    if destination.suffix.lower() != '.html' or destination.is_symlink():  # ↳ Prüft die Bedingung destination.suffix.lower() != '.html' or…
        raise ValueError('Nur eine eigene lokale HTML-Datei als Ziel wählen')  # ↳ Bricht mit ValueError('Nur eine eigene lokale HTML-Datei… ab.
    if destination.resolve().is_relative_to(ROOT) and destination.resolve().relative_to(ROOT).as_posix() in inventory():  # ↳ Prüft die Bedingung destination.resolve().is_relative_to(ROOT) and…
        raise ValueError('Keine versionierte Datei als Ausgabe überschreiben')  # ↳ Bricht mit ValueError('Keine versionierte Datei als… ab.
    if destination.exists() and not destination.read_bytes().startswith(b'<!doctype html>\n<!-- Bloom-Quellblick -->'):  # ↳ Prüft die Bedingung destination.exists() and not…
        raise ValueError('Die gewählte Datei stammt nicht aus der Zeilenansicht')  # ↳ Bricht mit ValueError('Die gewählte Datei stammt nicht aus… ab.
    history = revisions()  # ↳ Setzt history auf revisions()
    for item in rows:  # ↳ Steuert die Schleife mit item in rows
        item['change'] = history.get(item['path'],'unbekannt')  # ↳ Setzt item['change'] auf history.get(item['path'],'unbekann…
        item['lines'] = source_rows(ROOT/item['path'])  # ↳ Setzt item['lines'] auf source_rows(ROOT/item['path'])
    doc = (ROOT/'native/Tools/quellblick.html.in').read_text(encoding='utf-8')  # ↳ Setzt doc auf (ROOT/'native/Tools/quellblick.htm…
    content = {'rev':git('rev-parse','--short','HEAD').decode().strip(), 'rows':rows, 'start':START,  # ↳ Setzt content auf {'rev':git('rev-parse','--short','…
               'modified':bool(git('status','--porcelain','--untracked-files=no'))}  # ↳ Legt den Eintrag modified fest.
    payload = json.dumps(content,ensure_ascii=False,separators=(',',':')).replace('<',r'\u003c')  # ↳ Setzt payload auf json.dumps(content,ensure_ascii=Fa…
    if doc.count('@@DATEN@@') != 1:  # ↳ Prüft die Bedingung doc.count('@@DATEN@@') != 1
        raise ValueError('Vorlage enthält keine eindeutige Einfügestelle')  # ↳ Bricht mit ValueError('Vorlage enthält keine eindeutige… ab.
    destination.parent.mkdir(exist_ok=True,parents=True)  # ↳ Ruft destination.parent.mkdir auf.
    destination.write_text(doc.replace('@@DATEN@@',payload),encoding='utf-8',newline='\n')  # ↳ Ruft destination.write_text auf.
    print(destination.resolve())  # ↳ Gibt destination.resolve( aus.


def main():  # ↳ Definiert die Funktion main
    parser = argparse.ArgumentParser(description=__doc__)  # ↳ Setzt parser auf argparse.ArgumentParser(descriptio…
    mode=parser.add_mutually_exclusive_group()  # ↳ Setzt mode auf parser.add_mutually_exclusive_grou…
    mode.add_argument('--check',action='store_true',help='Dateien prüfen und Index vergleichen')  # ↳ Ruft mode.add_argument auf.
    mode.add_argument('--index',action='store_true',help='Dateien.tsv aus dem Git-Index aktualisieren')  # ↳ Ruft mode.add_argument auf.
    parser.add_argument('--ausgabe',type=Path,default=ROOT/'dist/Quellblick.html')  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--oeffnen',action='store_true',help='Lokale Ausgabe im Browser öffnen')  # ↳ Ruft parser.add_argument auf.
    args=parser.parse_args()  # ↳ Setzt args auf parser.parse_args()
    rows=read_index()  # ↳ Setzt rows auf read_index()
    text=table(rows)  # ↳ Setzt text auf table(rows)
    index=ROOT/LIST  # ↳ Setzt index auf ROOT/LIST
    if args.index:  # ↳ Prüft die Bedingung args.index
        if index.is_symlink() or not index.resolve().is_relative_to(ROOT):  # ↳ Prüft die Bedingung index.is_symlink() or not…
            raise ValueError('Ungültiger Indexpfad')  # ↳ Bricht mit ValueError('Ungültiger Indexpfad') ab.
        index.write_text(text,encoding='utf-8',newline='\n')  # ↳ Ruft index.write_text auf.
    if args.check:  # ↳ Prüft die Bedingung args.check
        count = nonempty = 0  # ↳ Setzt count auf nonempty = 0
        for row in rows:  # ↳ Steuert die Schleife mit row in rows
            lines = source_rows(ROOT/row['path'])  # ↳ Setzt lines auf source_rows(ROOT/row['path'])
            if not lines:  # ↳ Prüft die Bedingung not lines
                continue  # ↳ Springt zum nächsten Durchlauf.
            count += 1  # ↳ Aktualisiert count über += mit 1
            nonempty += sum(bool(code.strip()) for code,_ in lines)  # ↳ Zählt nur erklärungsbedürftige Zeilen aus den geprüften Paaren.
        print(f"OK · {nonempty} nichtleere Zeilen mit Lesehilfe in {count} Dateien")  # ↳ Gibt f"OK · {nonempty} nichtleere Zeilen mit… aus.
    if args.check and index.read_text(encoding='utf-8') != text:  # ↳ Prüft die Bedingung args.check and…
        raise ValueError('Dateien.tsv weicht ab. Erst neue Pfade mit Git erfassen und --index ausführen.')  # ↳ Bricht mit ValueError('Dateien.tsv weicht ab. Erst neue… ab.
    if not (args.index or args.check):  # ↳ Prüft die Bedingung not (args.index or args.check)
        render(rows,args.ausgabe)  # ↳ Ruft render auf.
        if args.oeffnen:  # ↳ Prüft die Bedingung args.oeffnen
            webbrowser.open(args.ausgabe.resolve().as_uri())  # ↳ Ruft webbrowser.open auf.
    twins={r['git'] for r in rows if r['same']}  # ↳ Setzt twins auf {r['git'] for r in rows if…
    print(f"OK · {len(rows)} Dateien · {len(twins)} Gruppen mit identischem Inhalt")  # ↳ Gibt f"OK · {len(rows)} Dateien · {len(twins)}… aus.
    return 0  # ↳ Liefert 0


if __name__=='__main__':  # ↳ Prüft die Bedingung __name__=='__main__'
    try:  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
        sys.exit(main())  # ↳ Ruft sys.exit auf.
    except (ValueError, OSError, subprocess.SubprocessError) as exc:  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
        sys.exit(str(exc))  # ↳ Ruft sys.exit auf.
