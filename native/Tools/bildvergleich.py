"""Prüft reproduzierbare Godot-Messläufe. Bilder sind kein Freigabekriterium."""  # ↳ Ergänzt den aktuellen Ausdruck um """Prüft reproduzierbare…
from argparse import ArgumentParser  # ↳ Bindet argparse import ArgumentParser ein.
from hashlib import sha256  # ↳ Bindet hashlib import sha256 ein.
import json  # ↳ Bindet json ein.
import math  # ↳ Bindet math ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
import re  # ↳ Bindet re ein.
from statistics import mean  # ↳ Bindet statistics import mean ein.

VIEWS = ('Start', 'Garten', 'Ufer', 'Abend', 'Dorf', 'Region')  # ↳ Setzt VIEWS auf ('Start', 'Garten', 'Ufer'…
PROFILES = ('Niedrig', 'Mittel', 'Hoch', 'Ultra')  # ↳ Setzt PROFILES auf ('Niedrig', 'Mittel', 'Hoch'…
LEVELS = ('Vorher', *PROFILES)  # ↳ Setzt LEVELS auf ('Vorher', *PROFILES)
SAME = 'name time weather distance pitch yaw pos width height start end method renderer frames'.split()  # ↳ Setzt SAME auf 'name time weather distance pitch…
MEDIA = {'.png', '.jpg', '.jpeg', '.webp', '.webm', '.mp4', '.avi', '.mov', '.gif'}  # ↳ Setzt MEDIA auf {'.png', '.jpg', '.jpeg'…


def require(ok, message):  # ↳ Definiert die Funktion require
    if not ok:  # ↳ Prüft die Bedingung not ok
        raise ValueError(message)  # ↳ Bricht mit ValueError(message) ab.


def verify_times(row, expected):  # ↳ Definiert die Funktion verify_times
    durations = row['durations']  # ↳ Setzt durations auf row['durations']
    require(len(durations) == row['frames'] and row['frames'] in expected  # ↳ Prüft die Voraussetzung len(durations) == row['frames'] and…
            and all(type(t) in (float, int) and math.isfinite(t) and t > 0 for t in durations), 'Bildzeiten')  # ↳ Ergänzt verify_times um and all(type(t) in (float, int) and…
    require(math.isclose(row['frameMs'], mean(durations))  # ↳ Prüft die Voraussetzung math.isclose(row['frameMs'], mean(durations))
            and math.isclose(row['fps'] * row['frameMs'], 1000), 'Mittel')  # ↳ Ergänzt verify_times um and math.isclose(row['fps'] *…
    low = row.get('low')  # ↳ Setzt low auf row.get('low')
    if len(durations) < 100:  # ↳ Prüft die Bedingung len(durations) < 100
        require(low is None, '1 % Low ohne 100 Bilder')  # ↳ Prüft die Voraussetzung low is None, '1 % Low ohne 100 Bilder')
    else:  # ↳ Verarbeitet den übrigen Fall.
        worst = sorted(durations, reverse=True)[:math.ceil(len(durations) / 100)]  # ↳ Setzt worst auf sorted(durations…
        require(low is not None and math.isclose(low, 1000 / mean(worst)), '1 % Low')  # ↳ Prüft die Voraussetzung low is not None and math.isclose(low, 1000 /…
    require(all(math.isfinite(row[k]) and row[k] > 0 for k in  # ↳ Prüft die Voraussetzung all(math.isfinite(row[k]) and row[k] > 0 for k…
                ('objects', 'draws', 'primitives', 'rss', 'width', 'height')), 'Rendererdaten')  # ↳ Ergänzt verify_times um ('objects', 'draws', 'primitives'…
    require(len(row['pos']) == 6 and all(math.isfinite(v) for v in row['pos']), 'Kamerapose')  # ↳ Prüft die Voraussetzung len(row['pos']) == 6 and all(math.isfinite(v)…
    require(all(re.fullmatch('[A-F0-9]{64}', row[k]) for k in ('start', 'end')), 'Prüfsumme')  # ↳ Prüft die Voraussetzung all(re.fullmatch('[A-F0-9]{64}', row[k]) for k…


def read_measurement(folder, stem):  # ↳ Definiert die Funktion read_measurement
    row = json.loads((folder / (stem + '.json')).read_bytes())  # ↳ Setzt row auf json.loads((folder / (stem +…
    digest = sha256((folder / (stem + '.bloomtal')).read_bytes()).hexdigest().upper()  # ↳ Setzt digest auf sha256((folder / (stem +…
    require(digest == row['start'], 'Abweichender Hof '+stem)  # ↳ Prüft die Voraussetzung digest == row['start'], 'Abweichender Hof…
    return row  # ↳ Liefert row


def media_free(folder):  # ↳ Definiert die Funktion media_free
    require(not any(f.suffix.lower() in MEDIA for f in folder.rglob('*') if f.is_file()),  # ↳ Prüft die Voraussetzung not any(f.suffix.lower() in MEDIA for f in…
            'Unerwartete Medien im Messordner '+folder.name)  # ↳ Ergänzt media_free um 'Unerwartete Medien im Messordner…


def check(rows):  # ↳ Definiert die Funktion check
    # The frozen 0.2.0.19 comparison also has a fifth, older client.
    levels = LEVELS if any(r['series'] == 'Vorher' for r in rows) else PROFILES  # ↳ Setzt levels auf LEVELS if any(r['series'] ==…
    index = {(r['name'], r['series']): r for r in rows}  # ↳ Setzt index auf {(r['name'], r['series']): r for…
    require(len(rows) == len(index) and set(index) == {(s, p) for s in VIEWS for p in levels},  # ↳ Prüft die Voraussetzung len(rows) == len(index) and set(index) == {(s…
            'Fehlende oder doppelte Messung')  # ↳ Ergänzt check um 'Fehlende oder doppelte Messung')
    # Preserve the consistency checks on archived image metadata only.
    historic = any('png' in r for r in rows)  # ↳ Setzt historic auf any('png' in r for r in rows)
    first = rows[0]  # ↳ Setzt first auf rows[0]
    for view in VIEWS:  # ↳ Steuert die Schleife mit view in VIEWS
        base = index[view, 'Mittel']  # ↳ Setzt base auf index[view, 'Mittel']
        for level in levels:  # ↳ Steuert die Schleife mit level in levels
            row = index[view, level]  # ↳ Setzt row auf index[view, level]
            require(all(base[k] == row[k] for k in SAME), 'Abweichende Szene '+view+'/'+level)  # ↳ Prüft die Voraussetzung all(base[k] == row[k] for k in SAME)…
            require(all(first[k] == row[k] for k in ('method', 'renderer', 'width', 'height', 'frames')),  # ↳ Prüft die Voraussetzung all(first[k] == row[k] for k in ('method'…
                    'Abweichende Messumgebung')  # ↳ Ergänzt check um 'Abweichende Messumgebung')
            if 'profile' in row or not historic:  # ↳ Prüft die Bedingung 'profile' in row or not historic
                require(row.get('profile') == level, 'Falsches Profil')  # ↳ Prüft die Voraussetzung row.get('profile') == level, 'Falsches Profil')
            verify_times(row, (12, 100))  # ↳ Ruft verify_times auf.
        if historic:  # ↳ Prüft die Bedingung historic
            hashes = {index[view, k].get('png', '') for k in levels}  # ↳ Setzt hashes auf {index[view, k].get('png', '')…
            require(len(hashes) == len(levels) and all(re.fullmatch('[0-9a-f]{64}', x) for x in hashes),  # ↳ Prüft die Voraussetzung len(hashes) == len(levels) and…
                    'Ungültige Archivwerte')  # ↳ Ergänzt check um 'Ungültige Archivwerte')
        require(index[view, 'Niedrig']['primitives'] < index[view, 'Ultra']['primitives'], 'Detailstufen '+view)  # ↳ Prüft die Voraussetzung index[view, 'Niedrig']['primitives'] <…
    print('OK Messvergleich · 6 Orte ·',len(rows),'Läufe ·',sum(r['frames'] for r in rows),  # ↳ Gibt 'OK Messvergleich · 6 Orte ·',len(rows),'Läufe… aus.
          'Bildzeiten · gleiche Kameras und Spielzustände je Ort')  # ↳ Ergänzt check um 'Bildzeiten · gleiche Kameras und…
    for v in VIEWS:  # ↳ Steuert die Schleife mit v in VIEWS
        print(v, '· Aufrufe', *(round(index[v,k]['draws']) for k in levels),  # ↳ Gibt v, '· Aufrufe', *(round(index[v,k]['draws'])… aus.
              '· ms', *(round(index[v,k]['frameMs'],1) for k in levels))  # ↳ Ergänzt check um '· ms'…


def read_series(root):  # ↳ Definiert die Funktion read_series
    rows = []  # ↳ Setzt rows auf []
    for i, level in enumerate(PROFILES):  # ↳ Steuert die Schleife mit i, level in enumerate(PROFILES)
        source = root / ('P'+str(i))  # ↳ Setzt source auf root / ('P'+str(i))
        media_free(source)  # ↳ Ruft media_free auf.
        for name in VIEWS:  # ↳ Steuert die Schleife mit name in VIEWS
            row = read_measurement(source, name)  # ↳ Setzt row auf read_measurement(source, name)
            require(row['name'] == name and row['round'] == 1, 'Falsche Ansicht')  # ↳ Prüft die Voraussetzung row['name'] == name and row['round'] == 1…
            rows.append(dict(row, series=level))  # ↳ Ruft rows.append auf.
    return rows  # ↳ Liefert rows


def check_cycles(rows):  # ↳ Definiert die Funktion check_cycles
    expected = [(n, v) for n in range(1, 5) for v in (VIEWS if n%2 else VIEWS[::-1])]  # ↳ Setzt expected auf [(n, v) for n in range(1, 5) for…
    require([(r['round'],r['name']) for r in rows] == expected, 'Wechselfolge')  # ↳ Prüft die Voraussetzung [(r['round'],r['name']) for r in rows] ==…
    reference = {}  # ↳ Setzt reference auf {}
    for row in rows:  # ↳ Steuert die Schleife mit row in rows
        verify_times(row, (3,))  # ↳ Ruft verify_times auf.
        require(row['orphans'] == 0 and min(row['nodes'],row['resources'],row['managed']) > 0,  # ↳ Prüft die Voraussetzung row['orphans'] == 0 and…
                'Verwaiste Nodes oder fehlende Zähler')  # ↳ Ergänzt check_cycles um 'Verwaiste Nodes oder fehlende…
        base = reference.setdefault(row['name'], row)  # ↳ Setzt base auf reference.setdefault(row['name']…
        require(all(row[k] == base[k] for k in (*SAME, 'nodes', 'profile')), 'Abweichende Rückkehr')  # ↳ Prüft die Voraussetzung all(row[k] == base[k] for k in (*SAME, 'nodes'…
    print('OK Rückkehr · 24 Wechsel · gleiche Zustände und Node-Anzahlen je Ort · Prozessbytes am Start',  # ↳ Gibt 'OK Rückkehr · 24 Wechsel · gleiche Zustände… aus.
          *(r['rss'] for r in rows if r['name'] == 'Start'))  # ↳ Ergänzt check_cycles um *(r['rss'] for r in rows if…


def read_cycles(folder):  # ↳ Definiert die Funktion read_cycles
    media_free(folder)  # ↳ Ruft media_free auf.
    return [read_measurement(folder, f'{n}-{v}') for n in range(1,5)  # ↳ Liefert [read_measurement(folder, f'{n}-{v}') for n in…
            for v in (VIEWS if n%2 else VIEWS[::-1])]  # ↳ Steuert die Schleife mit v in (VIEWS if n%2 else VIEWS[::-1])]


def check_single(rows):  # ↳ Definiert die Funktion check_single
    """The short final run has one profile and each of the six cameras once."""  # ↳ Ergänzt check_single um """The short final run has one…
    require([r['name'] for r in rows] == list(VIEWS), 'Reihenfolge der sechs Ansichten')  # ↳ Prüft die Voraussetzung [r['name'] for r in rows] == list(VIEWS)…
    first = rows[0]  # ↳ Setzt first auf rows[0]
    require(first['profile'] in (*PROFILES, 'Sehr hoch', 'Ultra+'), 'Falsches Profil')  # ↳ Prüft die Voraussetzung first['profile'] in (*PROFILES, 'Sehr hoch'…
    for r in rows:  # ↳ Steuert die Schleife mit r in rows
        require(all(r[k] == first[k] for k in ('profile', 'frames', 'method', 'renderer', 'width', 'height'))  # ↳ Prüft die Voraussetzung all(r[k] == first[k] for k in ('profile'…
                and r['round'] == 1, 'Abweichende Messumgebung')  # ↳ Ergänzt check_single um and r['round'] == 1, 'Abweichende…
        verify_times(r, (12, 100))  # ↳ Ruft verify_times auf.


def compare_runs(before, after):  # ↳ Definiert die Funktion compare_runs
    """Compare validated pairs. A different state or camera invalidates the comparison."""  # ↳ Ergänzt compare_runs um """Compare validated pairs. A…
    require(len(before) == len(after) > 0, 'Anzahl der Vergleichsläufe')  # ↳ Prüft die Voraussetzung len(before) == len(after) > 0, 'Anzahl der…
    for left, right in zip(before, after):  # ↳ Steuert die Schleife mit left, right in zip(before, after)
        for key in (*SAME, 'profile', 'round'):  # ↳ Steuert die Schleife mit key in (*SAME, 'profile', 'round')
            require(key in left and key in right and left[key] == right[key],  # ↳ Prüft die Voraussetzung key in left and key in right and left[key] ==…
                    f"Abweichung bei {left['name']} · {key}")  # ↳ Ergänzt compare_runs um f"Abweichung bei {left['name']} ·…
    for profile in PROFILES:  # ↳ Steuert die Schleife mit profile in PROFILES
        groups = [[r for r in data if r['profile'] == profile] for data in (before, after)]  # ↳ Setzt groups auf [[r for r in data if r['profile']…
        if not groups[0]:  # ↳ Prüft die Bedingung not groups[0]
            continue  # ↳ Springt zum nächsten Durchlauf.
        def summary(group):  # ↳ Definiert die Funktion summary
            times = sorted(t for row in group for t in row['durations'])  # ↳ Setzt times auf sorted(t for row in group for t…
            p95 = times[math.ceil(.95 * len(times))-1]  # ↳ Setzt p95 auf times[math.ceil(.95 *…
            calls = mean(row['draws'] for row in group)  # ↳ Setzt calls auf mean(row['draws'] for row in…
            peak = max(row['rss'] for row in group) / 2**20  # ↳ Setzt peak auf max(row['rss'] for row in group)…
            return f'{mean(times):.1f} ms · P95 {p95:.1f} ms · {calls:.0f} Aufrufe · bis {peak:.0f} MiB RSS'  # ↳ Liefert f'{mean(times):.1f} ms · P95 {p95:.1f} ms ·…
        print(profile, ' · '.join([summary(groups[0]), '→', summary(groups[1])]))  # ↳ Gibt profile, ' · '.join([summary(groups[0]), '→'… aus.
    print('OK Paarvergleich ·', len(before), 'gleiche Kameras, Umgebungen und Zustandsprüfsummen')  # ↳ Gibt 'OK Paarvergleich ·', len(before), 'gleiche… aus.


def read_rows(path):  # ↳ Definiert die Funktion read_rows
    return [json.loads(line) for line in path.read_text(encoding='utf-8').splitlines()]  # ↳ Liefert [json.loads(line) for line in…


RIDES = [(f, v, n) for f in ('Klein', 'Last') for v in VIEWS for n in range(4)]  # ↳ Jede Strecke erhält zuerst eine volle Aufwärmfahrt.
RIG = 'method renderer width height profile options platform sync limit brief version'.split()  # ↳ Verhindert den Vergleich unterschiedlicher Messumgebungen.
TRACK = 'reference start end trace pos turn finish time weather distance pitch yaw'.split()  # ↳ Hält Hof, Wetter, Uhr und Augenbewegung zusammen.

def read_rides(folder):  # ↳ Liest ausschließlich den eigenen Ordner einer Fahrserie.
    media_free(folder)  # ↳ Bild- und Filmdateien gehören nicht zur Messung.
    names = [f'{farm}-{scene}-{n}.json' for farm, scene, n in RIDES]  # ↳ Die Rundennummer gehört zum Dateinamen.
    require({p.name for p in folder.glob('*.json')} == set(names), 'Fehlende oder fremde Fahrt')  # ↳ Verhindert gemischte oder unvollständige Messordner.
    rows = [json.loads((folder / name).read_bytes()) for name in names]  # ↳ Hält die Reihenfolge der beiden Höfe fest.
    for farm in ('Klein', 'Last'):  # ↳ Vergleicht den tatsächlichen Ausgangshof mit den eingetragenen Prüfsummen.
        digest = sha256((folder / (farm + '.bloomtal')).read_bytes()).hexdigest().upper()  # ↳ Prüft die gespeicherten Originaldaten unabhängig.
        require(all(r['reference'] == digest for r in rows if r['farm'] == farm), 'Falscher Referenzhof')  # ↳ Erkennt vertauschte Referenzen.
    return rows  # ↳ Die Prüfung der Einzelwerte erfolgt auch beim Lesen einer bestehenden Zahlenreihe.

def check_rides(rows):  # ↳ Rechnet alle 48 Fahrten einschließlich des Aufwärmens nach.
    require([(r['farm'], r['name'], r['round']) for r in rows] == RIDES, 'Unvollständige Fahrfolge')  # ↳ Lässt weder eine fehlende Wiederholung noch eine doppelte Runde zu.
    base = rows[0]  # ↳ Prüft dieselbe Konfiguration auch beim Wechsel des Hofs.
    require(base['version'] == 1 and type(base['brief']) is bool and all(base[k] for k in RIG[:-3]), 'Ungültiges Fahrprofil')  # ↳ Verlangt Plattform, Adapter und vollständige Profile.
    require(rows[0]['reference'] != rows[24]['reference'], 'Identische Prüfhöfe')  # ↳ Beide Größen müssen durch unterschiedliche Referenzen belegt sein.
    for i, r in enumerate(rows):  # ↳ Bezieht auch die Aufwärmstrecke in die Prüfung des Kameraverlaufs ein.
        verify_times(r, (4,) if base['brief'] else (600,))  # ↳ Nutzt die gleiche Formel für Mittel und langsamstes Prozent wie die festen Ansichten.
        require(r['worstMs'] == max(r['durations']), 'Längste Bildzeit')  # ↳ Hält einzelne Hänger sichtbar.
        require(all(base[k] == r[k] for k in [*RIG, 'declared']), 'Verändertes Geräteprofil')  # ↳ Erlaubt innerhalb der Reihe keinen Wechsel von Gerät oder Einstellungen.
        require(all(rows[i - i % 4][k] == r[k] for k in TRACK), 'Geänderte Fahrstrecke oder Spielstand')  # ↳ Vergleicht alle Runden mit der Aufwärmfahrt am gleichen Ort.
        require(r['reference'] == rows[i - i % 24]['reference'] and all(re.fullmatch('[0-9A-F]{64}', r[k]) for k in ('reference','trace')), 'Ungültige Fahrtprüfsumme')  # ↳ Jeder Ort nutzt denselben Ausgangshof.
        require(all(len(r[k]) == 6 and all(map(math.isfinite, r[k])) for k in ('turn', 'finish')), 'Kamerawerte')  # ↳ Prüft die zusätzlichen Posen außerhalb der Startposition.
        require(r['turn'] != r['pos'] and all(math.isclose(a,b,rel_tol=1e-5,abs_tol=1e-5) for a,b in zip(r['pos'],r['finish'])), 'Wende oder Rückkehr fehlt')  # ↳ Schließt unveränderte Einzelansichten aus.
    print('OK Fahrfolge · 2 Höfe · 6 Orte · 12 Aufwärmfahrten · 36 Wiederholungsfahrten')  # ↳ Bestätigt ausschließlich die technisch vollständige Serie.
    if base['brief']:  # ↳ Vier Bilder erlauben keine Aussage über Leistung.
        print('Kurzlauf ohne Leistungsnachweis oder 1 % Low')  # ↳ Zeigt bei Softwaretests keine irreführende Zielrate.
        return  # ↳ Verzichtet auch auf einen Kurzlaufmedian.
    print(base['platform'], base['renderer'], base['method'], base['profile'], base['width'], base['height'], '· manuelle Angaben', base['declared'])  # ↳ Trennt die erfasste Umgebung von freiwilligen Zusatzangaben.
    for i in range(0,len(rows),4):  # ↳ Fasst nur die drei Messfahrten desselben Hofs und Orts zusammen.
        group = rows[i+1:i+4]  # ↳ Fahrt null bleibt aus sämtlichen Leistungsangaben heraus.
        middle = sorted(r['fps'] for r in group)[1]  # ↳ Nimmt den mittleren der drei unabhängig berechneten Durchschnittswerte.
        print(rows[i]['farm'], rows[i]['name'], f'· Median {middle:.2f} FPS')  # ↳ Eine Zeile pro Strecke ohne automatische Gerätefreigabe.
        for r in group:  # ↳ Hält abweichende Einzelwerte überprüfbar.
            print(f"  {r['round']} · {r['fps']:.2f} FPS · 1 % Low {r['low']:.2f} FPS · Mittel {r['frameMs']:.2f} ms · längstes Bild {r['worstMs']:.2f} ms · {r['rss']/2**20:.1f} MiB RSS")  # ↳ Meldet Zeiten und Prozessspeicher ohne erfundene GPU-Werte.

def pair_rides(before, after):  # ↳ Erlaubt den direkten Vergleich nur nach dem Nachweis gleicher Rahmenbedingungen.
    for x,y in zip(before,after):  # ↳ Beide Reihen sind bereits vollständig und gleich geordnet.
        require(all(x[k] == y[k] for k in RIG + TRACK), 'Abweichende Umgebung oder Strecke')  # ↳ Trennt auch Kurz- und Messläufe.
        for k in ('machine', 'driver'):  # ↳ Der dokumentierte Stand darf wechseln, Gerät und Treiber müssen bekannt und gleich sein.
            require((x['brief'] or str(x['declared'][k] or '').strip()) and x['declared'][k] == y['declared'][k], 'Gerät oder Treiber offen oder ungleich')  # ↳ Kennzeichnet fehlende manuelle Angaben bei vollständigen Vergleichen.
    print('OK Paarvergleich · gleiche Prüfhöfe, Kamerafahrten und Messumgebung')  # ↳ Belegt die Vergleichbarkeit ohne Leistungsversprechen.
def main():  # ↳ Definiert die Funktion main
    parser = ArgumentParser()  # ↳ Setzt parser auf ArgumentParser()
    parser.add_argument('file', type=Path)  # ↳ Ruft parser.add_argument auf.
    parser.add_argument('--raw', type=Path)  # ↳ Ruft parser.add_argument auf.
    mode = parser.add_mutually_exclusive_group()  # ↳ Setzt mode auf parser.add_mutually_exclusive_grou…
    mode.add_argument('--fahrten', action='store_true', help='Zwei Höfe mit sechs bewegten Ansichten und drei Wiederholungen')  # ↳ Wählt den separaten Fahrvergleich.
    mode.add_argument('--wechsel', action='store_true')  # ↳ Ruft mode.add_argument auf.
    mode.add_argument('--einzeln', action='store_true', help='Sechs Orte mit demselben Profil')  # ↳ Ruft mode.add_argument auf.
    parser.add_argument('--gegen', type=Path, help='JSONL der vorherigen Fassung mit identischer Messanordnung')  # ↳ Ruft parser.add_argument auf.
    args = parser.parse_args()  # ↳ Setzt args auf parser.parse_args()
    if args.fahrten:  # ↳ Hält das neue Format aus den bisherigen Referenzprüfungen heraus.
        rows = read_rides(args.raw) if args.raw else read_rows(args.file)  # ↳ Prüft Rohordner und weitergegebene Zahlen mit derselben Logik.
        if args.gegen:  # ↳ Meldet erst die frühere und dann die aktuelle Reihe.
            require(args.gegen.resolve() != args.file.resolve(), 'Identische Vergleichsdatei')  # ↳ Verhindert den Vergleich einer Datei mit sich selbst.
            before = read_rows(args.gegen)  # ↳ Liest den separat geprüften Vorgänger.
            check_rides(before)  # ↳ Kontrolliert dessen Vollständigkeit und Zeiten erneut.
        check_rides(rows)  # ↳ Prüft die aktuelle Messung vor dem Schreiben.
        if args.gegen:  # ↳ Erlaubt einen Paarvergleich nur für passende Daten.
            pair_rides(before, rows)  # ↳ Verlangt dieselben Referenzen und Betriebsbedingungen.
        if args.raw:  # ↳ Speichert nur die technischen Zahlen ohne den Spielstand.
            args.file.write_text(''.join(json.dumps(r,ensure_ascii=False,allow_nan=False)+'\n' for r in rows),encoding='utf-8')  # ↳ Erzeugt eine geprüfte Zeile pro Fahrt.
        return  # ↳ Fahrtserien werden nicht als Einzelansichten interpretiert.
    if args.raw and args.einzeln:  # ↳ Prüft die Bedingung args.raw and args.einzeln
        media_free(args.raw)  # ↳ Ruft media_free auf.
        rows = [read_measurement(args.raw, view) for view in VIEWS]  # ↳ Setzt rows auf [read_measurement(args.raw, view)…
    elif args.raw:  # ↳ Prüft die Bedingung args.raw
        rows = (read_cycles if args.wechsel else read_series)(args.raw)  # ↳ Setzt rows auf (read_cycles if args.wechsel else…
    else:  # ↳ Verarbeitet den übrigen Fall.
        rows = read_rows(args.file)  # ↳ Setzt rows auf read_rows(args.file)
    validate = check_cycles if args.wechsel else check_single if args.einzeln else check  # ↳ Setzt validate auf check_cycles if args.wechsel else…
    validate(rows)  # ↳ Ruft validate auf.
    if args.gegen:  # ↳ Prüft die Bedingung args.gegen
        require(args.gegen.resolve() != args.file.resolve(), 'Identische Vergleichsdatei')  # ↳ Prüft die Voraussetzung args.gegen.resolve() != args.file.resolve()…
        before = read_rows(args.gegen)  # ↳ Setzt before auf read_rows(args.gegen)
        validate(before)  # ↳ Ruft validate auf.
        compare_runs(before, rows)  # ↳ Ruft compare_runs auf.
    if args.raw:  # ↳ Prüft die Bedingung args.raw
        args.file.write_text(''.join(json.dumps(r,ensure_ascii=False,allow_nan=False)+'\n' for r in rows),  # ↳ Ruft args.file.write_text auf.
                             encoding='utf-8')  # ↳ Setzt encoding auf 'utf-8')


if __name__ == '__main__':  # ↳ Prüft die Bedingung __name__ == '__main__'
    main()  # ↳ Ruft main auf.
