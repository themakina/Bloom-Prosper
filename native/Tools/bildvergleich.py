"""Prüft reproduzierbare Godot-Messläufe. Bilder sind kein Freigabekriterium."""
from argparse import ArgumentParser
from hashlib import sha256
import json
import math
from pathlib import Path
import re
from statistics import mean

VIEWS = ('Start', 'Garten', 'Ufer', 'Abend', 'Dorf', 'Region')
PROFILES = ('Niedrig', 'Mittel', 'Hoch', 'Ultra')
LEVELS = ('Vorher', *PROFILES)
SAME = 'name time weather distance pitch yaw pos width height start end method renderer frames'.split()
MEDIA = {'.png', '.jpg', '.jpeg', '.webp', '.webm', '.mp4', '.avi', '.mov', '.gif'}


def require(ok, message):
    if not ok:
        raise ValueError(message)


def verify_times(row, expected):
    durations = row['durations']
    require(len(durations) == row['frames'] and row['frames'] in expected
            and all(type(t) in (float, int) and math.isfinite(t) and t > 0 for t in durations), 'Bildzeiten')
    require(math.isclose(row['frameMs'], mean(durations))
            and math.isclose(row['fps'] * row['frameMs'], 1000), 'Mittel')
    low = row.get('low')
    if len(durations) < 100:
        require(low is None, '1 % Low ohne 100 Bilder')
    else:
        worst = sorted(durations, reverse=True)[:math.ceil(len(durations) / 100)]
        require(low is not None and math.isclose(low, 1000 / mean(worst)), '1 % Low')
    require(all(math.isfinite(row[k]) and row[k] > 0 for k in
                ('objects', 'draws', 'primitives', 'rss', 'width', 'height')), 'Rendererdaten')
    require(len(row['pos']) == 6 and all(math.isfinite(v) for v in row['pos']), 'Kamerapose')
    require(all(re.fullmatch('[A-F0-9]{64}', row[k]) for k in ('start', 'end')), 'Prüfsumme')


def read_measurement(folder, stem):
    row = json.loads((folder / (stem + '.json')).read_bytes())
    digest = sha256((folder / (stem + '.bloomtal')).read_bytes()).hexdigest().upper()
    require(digest == row['start'], 'Abweichender Hof '+stem)
    return row


def media_free(folder):
    require(not any(f.suffix.lower() in MEDIA for f in folder.rglob('*') if f.is_file()),
            'Unerwartete Medien im Messordner '+folder.name)


def check(rows):
    # The frozen 0.2.0.19 comparison also has a fifth, older client.
    levels = LEVELS if any(r['series'] == 'Vorher' for r in rows) else PROFILES
    index = {(r['name'], r['series']): r for r in rows}
    require(len(rows) == len(index) and set(index) == {(s, p) for s in VIEWS for p in levels},
            'Fehlende oder doppelte Messung')
    # Preserve the consistency checks on archived image metadata only.
    historic = any('png' in r for r in rows)
    first = rows[0]
    for view in VIEWS:
        base = index[view, 'Mittel']
        for level in levels:
            row = index[view, level]
            require(all(base[k] == row[k] for k in SAME), 'Abweichende Szene '+view+'/'+level)
            require(all(first[k] == row[k] for k in ('method', 'renderer', 'width', 'height', 'frames')),
                    'Abweichende Messumgebung')
            if 'profile' in row or not historic:
                require(row.get('profile') == level, 'Falsches Profil')
            verify_times(row, (12, 100))
        if historic:
            hashes = {index[view, k].get('png', '') for k in levels}
            require(len(hashes) == len(levels) and all(re.fullmatch('[0-9a-f]{64}', x) for x in hashes),
                    'Ungültige Archivwerte')
        require(index[view, 'Niedrig']['primitives'] < index[view, 'Ultra']['primitives'], 'Detailstufen '+view)
    print('OK Messvergleich · 6 Orte ·',len(rows),'Läufe ·',sum(r['frames'] for r in rows),
          'Bildzeiten · gleiche Kameras und Spielzustände je Ort')
    for v in VIEWS:
        print(v, '· Aufrufe', *(round(index[v,k]['draws']) for k in levels),
              '· ms', *(round(index[v,k]['frameMs'],1) for k in levels))


def read_series(root):
    rows = []
    for i, level in enumerate(PROFILES):
        source = root / ('P'+str(i))
        media_free(source)
        for name in VIEWS:
            row = read_measurement(source, name)
            require(row['name'] == name and row['round'] == 1, 'Falsche Ansicht')
            rows.append(dict(row, series=level))
    return rows


def check_cycles(rows):
    expected = [(n, v) for n in range(1, 5) for v in (VIEWS if n%2 else VIEWS[::-1])]
    require([(r['round'],r['name']) for r in rows] == expected, 'Wechselfolge')
    reference = {}
    for row in rows:
        verify_times(row, (3,))
        require(row['orphans'] == 0 and min(row['nodes'],row['resources'],row['managed']) > 0,
                'Verwaiste Nodes oder fehlende Zähler')
        base = reference.setdefault(row['name'], row)
        require(all(row[k] == base[k] for k in (*SAME, 'nodes', 'profile')), 'Abweichende Rückkehr')
    print('OK Rückkehr · 24 Wechsel · gleiche Zustände und Node-Anzahlen je Ort · Prozessbytes am Start',
          *(r['rss'] for r in rows if r['name'] == 'Start'))


def read_cycles(folder):
    media_free(folder)
    return [read_measurement(folder, f'{n}-{v}') for n in range(1,5)
            for v in (VIEWS if n%2 else VIEWS[::-1])]


def check_single(rows):
    """The short final run has one profile and each of the six cameras once."""
    require([r['name'] for r in rows] == list(VIEWS), 'Reihenfolge der sechs Ansichten')
    first = rows[0]
    require(first['profile'] in (*PROFILES, 'Sehr hoch', 'Ultra+'), 'Falsches Profil')
    for r in rows:
        require(all(r[k] == first[k] for k in ('profile', 'frames', 'method', 'renderer', 'width', 'height'))
                and r['round'] == 1, 'Abweichende Messumgebung')
        verify_times(r, (12, 100))


def compare_runs(before, after):
    """Compare validated pairs. A different state or camera invalidates the comparison."""
    require(len(before) == len(after) > 0, 'Anzahl der Vergleichsläufe')
    for left, right in zip(before, after):
        for key in (*SAME, 'profile', 'round'):
            require(key in left and key in right and left[key] == right[key],
                    f"Abweichung bei {left['name']} · {key}")
    for profile in PROFILES:
        groups = [[r for r in data if r['profile'] == profile] for data in (before, after)]
        if not groups[0]:
            continue
        def summary(group):
            times = sorted(t for row in group for t in row['durations'])
            p95 = times[math.ceil(.95 * len(times))-1]
            calls = mean(row['draws'] for row in group)
            peak = max(row['rss'] for row in group) / 2**20
            return f'{mean(times):.1f} ms · P95 {p95:.1f} ms · {calls:.0f} Aufrufe · bis {peak:.0f} MiB RSS'
        print(profile, ' · '.join([summary(groups[0]), '→', summary(groups[1])]))
    print('OK Paarvergleich ·', len(before), 'gleiche Kameras, Umgebungen und Zustandsprüfsummen')


def read_rows(path):
    return [json.loads(line) for line in path.read_text(encoding='utf-8').splitlines()]


def main():
    parser = ArgumentParser()
    parser.add_argument('file', type=Path)
    parser.add_argument('--raw', type=Path)
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument('--wechsel', action='store_true')
    mode.add_argument('--einzeln', action='store_true', help='Sechs Orte mit demselben Profil')
    parser.add_argument('--gegen', type=Path, help='JSONL der vorherigen Fassung mit identischer Messanordnung')
    args = parser.parse_args()
    if args.raw and args.einzeln:
        media_free(args.raw)
        rows = [read_measurement(args.raw, view) for view in VIEWS]
    elif args.raw:
        rows = (read_cycles if args.wechsel else read_series)(args.raw)
    else:
        rows = read_rows(args.file)
    validate = check_cycles if args.wechsel else check_single if args.einzeln else check
    validate(rows)
    if args.gegen:
        require(args.gegen.resolve() != args.file.resolve(), 'Identische Vergleichsdatei')
        before = read_rows(args.gegen)
        validate(before)
        compare_runs(before, rows)
    if args.raw:
        args.file.write_text(''.join(json.dumps(r,ensure_ascii=False,allow_nan=False)+'\n' for r in rows),
                             encoding='utf-8')


if __name__ == '__main__':
    main()
