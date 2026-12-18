"""Validiert die aus dem 3D-Client stammenden Einzelbilder und Kamerapaare."""  # ↳ Ergänzt den aktuellen Ausdruck um """Validiert die aus dem 3D-Client…
from argparse import ArgumentParser  # ↳ Bindet argparse import ArgumentParser ein.
from hashlib import sha256  # ↳ Bindet hashlib import sha256 ein.
import json  # ↳ Bindet json ein.
from math import isclose, isfinite  # ↳ Bindet math import isclose, isfinite ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
from statistics import fmean  # ↳ Bindet statistics import fmean ein.


def require(valid, test):  # ↳ Definiert die Funktion require
    if not valid:  # ↳ Prüft die Bedingung not valid
        raise ValueError(test)  # ↳ Bricht mit ValueError(test) ab.


def check_frames(r, size):  # ↳ Definiert die Funktion check_frames
    times=r['durations']  # ↳ Setzt times auf r['durations']
    require(len(times)==size and all(0<t and isfinite(t) for t in times), 'Ungültige Bildzeiten')  # ↳ Prüft die Voraussetzung len(times)==size and all(0<t and isfinite(t)…
    require(r['seed']==263 and r['renderer'] and isclose(fmean(times),r['frameMs']) and  # ↳ Prüft die Voraussetzung r['seed']==263 and r['renderer'] and…
            isclose(1000/fmean(times),r['fps']), 'Messwerte und Angaben stimmen nicht überein')  # ↳ Ruft isclose auf.
    return times  # ↳ Liefert times


def market(directory):  # ↳ Definiert die Funktion market
    fingerprints=set()  # ↳ Setzt fingerprints auf set()
    for distance in (13,31,53):  # ↳ Steuert die Schleife mit distance in (13,31,53)
        for visible,name in ((True,'Markt'),(False,'Gegenblick')):  # ↳ Steuert die Schleife mit visible,name in…
            data=json.loads((directory/f'Ort-{distance}-{name}.json').read_text('utf-8'))  # ↳ Setzt data auf json.loads((directory/f'Ort-{dista…
            check_frames(data,40)  # ↳ Ruft check_frames auf.
            require(data['distance']==distance and abs(data['eyeMetres']-distance)<.005 and  # ↳ Prüft die Voraussetzung data['distance']==distance and…
                    data['inView'] is visible,'Abstand oder Blickrichtung')  # ↳ Ergänzt market um data['inView'] is visible,'Abstand…
            digest=bytes.fromhex(data['saveSha256'])  # ↳ Setzt digest auf bytes.fromhex(data['saveSha256'])
            require(len(digest)==sha256().digest_size, 'Prüfsumme')  # ↳ Prüft die Voraussetzung len(digest)==sha256().digest_size, 'Prüfsumme')
            fingerprints.add(digest)  # ↳ Ruft fingerprints.add auf.
            for source,total in (('draws','drawCalls'),('shapes','primitives')):  # ↳ Steuert die Schleife mit source,total in…
                seq=data[source]  # ↳ Setzt seq auf data[source]
                require(len(seq)==40 and min(seq)>0 and isclose(fmean(seq),data[total]), 'Darstellungszähler '+name)  # ↳ Prüft die Voraussetzung len(seq)==40 and min(seq)>0 and…
    require(len(fingerprints)==1, 'Kamerawahl verändert die Welt')  # ↳ Prüft die Voraussetzung len(fingerprints)==1, 'Kamerawahl verändert die…
    print('OK Marktplatz · 3 Distanzen, 2 Blickrichtungen, 240 Bildzeiten und derselbe Spielstand')  # ↳ Gibt 'OK Marktplatz · 3 Distanzen, 2… aus.


def core(directory):  # ↳ Definiert die Funktion core
    for i,parcels,beds in ((0,1,0),(1,2,6)):  # ↳ Steuert die Schleife mit i,parcels,beds in ((0,1,0),(1,2,6))
        data=json.loads((directory/f'Profil-{i}.json').read_text('utf-8'))  # ↳ Setzt data auf json.loads((directory/f'Profil-{i}…
        times=check_frames(data,100)  # ↳ Setzt times auf check_frames(data,100)
        require(data['parcels']==parcels and data['beds']==beds and data['width']==1600, 'Messhof oder Auflösung')  # ↳ Prüft die Voraussetzung data['parcels']==parcels and data['beds']==beds…
        require(isclose(data['worstOnePercentFps'],1000/max(times)) and  # ↳ Prüft die Voraussetzung isclose(data['worstOnePercentFps'],1000/max(time…
                isclose(data['openCameraFrameMs'],fmean(times[0::20])), 'Langsamstes Bild oder Kamerafenster')  # ↳ Ruft isclose auf.
        require(min(data[k] for k in ('routeUs','simUs','processRss','saveBytes'))>0, 'Kernmessung')  # ↳ Prüft die Voraussetzung min(data[k] for k in…
    print('OK Profil · Handstart, sechs Beete, 200 Bildzeiten, 10 Fensteröffnungen und beide 1%-Werte rekonstruiert')  # ↳ Gibt 'OK Profil · Handstart, sechs Beete, 200… aus.


if __name__=='__main__':  # ↳ Prüft die Bedingung __name__=='__main__'
    p=ArgumentParser()  # ↳ Setzt p auf ArgumentParser()
    p.add_argument('directory',type=Path)  # ↳ Ruft p.add_argument auf.
    a=p.parse_args()  # ↳ Setzt a auf p.parse_args()
    market(a.directory)  # ↳ Ruft market auf.
    core(a.directory)  # ↳ Ruft core auf.
    paired=a.directory/'Parallel'  # ↳ Setzt paired auf a.directory/'Parallel'
    if paired.is_dir():  # ↳ Prüft die Bedingung paired.is_dir()
        core(paired)  # ↳ Ruft core auf.
        for i in (0,1):  # ↳ Steuert die Schleife mit i in (0,1)
            name=f'Profil-{i}.json'  # ↳ Setzt name auf f'Profil-{i}.json'
            first,second=(json.loads((folder/name).read_text('utf-8')) for folder in (a.directory,paired))  # ↳ Ergänzt core um first,second=(json.loads((folder/nam…
            require(all(first[k]==second[k] for k in ('seed','parcels','beds','sites','width','renderer')),  # ↳ Prüft die Voraussetzung all(first[k]==second[k] for k in…
                    'Abweichendes Paar')  # ↳ Ergänzt core um 'Abweichendes Paar')
        print('OK Gegenprobe · gleiche Bildgröße, Hof- und Szenengröße bei gleichzeitiger Laborlast')  # ↳ Gibt 'OK Gegenprobe · gleiche Bildgröße, Hof- und… aus.
