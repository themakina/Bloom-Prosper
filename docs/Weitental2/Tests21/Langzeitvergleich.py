"""Aufruf im Wurzelverzeichnis von Bloom & Prosper mit dem Pfad zu den JSONL-Protokollen und der Anzahl der Ausgangslagen."""
from pathlib import Path
import sys
sys.path.insert(0,str(Path.cwd()/"native/Tools"))
import frische
folder=Path(sys.argv[1])
n=int(sys.argv[2])
def check(cond,msg):
    if not cond: raise ValueError(msg)
check(1<=n<=64,'Anzahl')
runs=[]
for i in range(n):
    rows=frische.extract(folder/f'{i}.jsonl')
    check(len(rows)==6,'Betrieb '+str(i))
    runs+=rows
frische.farm(runs,n,100)
check(len(set((r['seed'],r['strategy']) for r in runs))==n*6,'Doppelte Läufe')
print('OK',n,'Ausgangslagen mit je 6 Bewirtschaftungsweisen,',len(runs),'Läufe über je 100 Jahre,',sum(r['loads'] for r in runs),'Wiederaufnahmen')
print('OK Bestand und Absatz, Energie, Liquidität, Euro-Cent und Abschluss je Lauf')
for ref in ['Gartenhandel.jsonl','Gartenhandel-Exportkern.jsonl']:
    expected=frische.extract(Path('docs/Weitental2/Tests18')/ref)
    check(len(expected)==192,'Referenz fehlt')
    for i,(current,base) in enumerate(zip(runs,expected)):
        check(frische.stripped(current)==frische.stripped(base),f'Abweichung {ref} {i}, {current["strategy"]}')
    print('OK',ref, min(len(expected),len(runs)), 'von',len(expected),'Referenzreihen mit identischen Fachergebnissen. Laufzeit nicht verglichen.')
print('Weitere Läufe ohne historische Vergleichsreihe',max(len(runs)-192,0))
