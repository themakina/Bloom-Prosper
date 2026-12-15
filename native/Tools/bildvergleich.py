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


def main():
    parser = ArgumentParser()
    parser.add_argument('file', type=Path)
    parser.add_argument('--raw', type=Path)
    parser.add_argument('--wechsel', action='store_true')
    args = parser.parse_args()
    if args.raw:
        rows = (read_cycles if args.wechsel else read_series)(args.raw)
    else:
        rows = [json.loads(line) for line in args.file.read_text(encoding='utf-8').splitlines()]
    (check_cycles if args.wechsel else check)(rows)
    if args.raw:
        args.file.write_text(''.join(json.dumps(r,ensure_ascii=False,allow_nan=False)+'\n' for r in rows),
                             encoding='utf-8')


if __name__ == '__main__':
    main()
