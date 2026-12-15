"""Validiert die aus dem 3D-Client stammenden Einzelbilder und Kamerapaare."""
from argparse import ArgumentParser
from hashlib import sha256
import json
from math import isclose, isfinite
from pathlib import Path
from statistics import fmean


def require(valid, test):
    if not valid:
        raise ValueError(test)


def check_frames(r, size):
    times=r['durations']
    require(len(times)==size and all(0<t and isfinite(t) for t in times), 'Ungültige Bildzeiten')
    require(r['seed']==263 and r['renderer'] and isclose(fmean(times),r['frameMs']) and
            isclose(1000/fmean(times),r['fps']), 'Messwerte und Angaben stimmen nicht überein')
    return times


def market(directory):
    fingerprints=set()
    for distance in (13,31,53):
        for visible,name in ((True,'Markt'),(False,'Gegenblick')):
            data=json.loads((directory/f'Ort-{distance}-{name}.json').read_text('utf-8'))
            check_frames(data,40)
            require(data['distance']==distance and abs(data['eyeMetres']-distance)<.005 and
                    data['inView'] is visible,'Abstand oder Blickrichtung')
            digest=bytes.fromhex(data['saveSha256'])
            require(len(digest)==sha256().digest_size, 'Prüfsumme')
            fingerprints.add(digest)
            for source,total in (('draws','drawCalls'),('shapes','primitives')):
                seq=data[source]
                require(len(seq)==40 and min(seq)>0 and isclose(fmean(seq),data[total]), 'Darstellungszähler '+name)
    require(len(fingerprints)==1, 'Kamerawahl verändert die Welt')
    print('OK Marktplatz · 3 Distanzen, 2 Blickrichtungen, 240 Bildzeiten und derselbe Spielstand')


def core(directory):
    for i,parcels,beds in ((0,1,0),(1,2,6)):
        data=json.loads((directory/f'Profil-{i}.json').read_text('utf-8'))
        times=check_frames(data,100)
        require(data['parcels']==parcels and data['beds']==beds and data['width']==1600, 'Messhof oder Auflösung')
        require(isclose(data['worstOnePercentFps'],1000/max(times)) and
                isclose(data['openCameraFrameMs'],fmean(times[0::20])), 'Langsamstes Bild oder Kamerafenster')
        require(min(data[k] for k in ('routeUs','simUs','processRss','saveBytes'))>0, 'Kernmessung')
    print('OK Profil · Handstart, sechs Beete, 200 Bildzeiten, 10 Fensteröffnungen und beide 1%-Werte rekonstruiert')


if __name__=='__main__':
    p=ArgumentParser()
    p.add_argument('directory',type=Path)
    a=p.parse_args()
    market(a.directory)
    core(a.directory)
    paired=a.directory/'Parallel'
    if paired.is_dir():
        core(paired)
        for i in (0,1):
            name=f'Profil-{i}.json'
            first,second=(json.loads((folder/name).read_text('utf-8')) for folder in (a.directory,paired))
            require(all(first[k]==second[k] for k in ('seed','parcels','beds','sites','width','renderer')),
                    'Abweichendes Paar')
        print('OK Gegenprobe · gleiche Bildgröße, Hof- und Szenengröße bei gleichzeitiger Laborlast')
