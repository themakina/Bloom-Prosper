"""Regression: directory enumeration order varies between machines."""  # ↳ Ergänzt den aktuellen Ausdruck um """Regression: directory…
import csv  # ↳ Bindet csv ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
from tempfile import TemporaryDirectory  # ↳ Bindet tempfile import TemporaryDirectory ein.
from abdeckung import HEADERS, compare_reports  # ↳ Bindet abdeckung import HEADERS, compare_reports ein.
from bestand import write  # ↳ Bindet bestand import write ein.


def run():  # ↳ Definiert die Funktion run
    with TemporaryDirectory() as folder:  # ↳ Begrenzt die Lebensdauer von TemporaryDirectory() as folder
        first=Path(folder)/'a.tsv'  # ↳ Setzt first auf Path(folder)/'a.tsv'
        other=Path(folder)/'b.tsv'  # ↳ Setzt other auf Path(folder)/'b.tsv'
        a=['core.cs','Run()',4,1,0,1]  # ↳ Setzt a auf ['core.cs','Run()',4,1,0,1]
        b=['core.cs','Stop()',7,0,1,1]  # ↳ Setzt b auf ['core.cs','Stop()',7,0,1,1]
        write(first,HEADERS,[a,b])  # ↳ Ruft write auf.
        write(other,HEADERS,[b,a])  # ↳ Ruft write auf.
        compare_reports(first,other)  # ↳ Ruft compare_reports auf.
        invalid=[[a],[a,b,b],[b,b],[a,b,b[:-1]],[]]  # ↳ Setzt invalid auf [[a],[a,b,b],[b,b],[a,b,b[:-1]],[]…
        for i,v in enumerate(['other.cs','Else()',5,0,1,0]):  # ↳ Steuert die Schleife mit i,v in enumerate(['other.cs','Else()',5,0,1,0])
            changed=a.copy()  # ↳ Setzt changed auf a.copy()
            changed[i]=v  # ↳ Setzt changed[i] auf v
            invalid.append([changed,b])  # ↳ Ruft invalid.append auf.
        for rows in invalid:  # ↳ Steuert die Schleife mit rows in invalid
            write(other,HEADERS,rows)  # ↳ Ruft write auf.
            try: compare_reports(first,other)  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
            except ValueError: continue  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
            raise AssertionError(rows)  # ↳ Bricht mit AssertionError(rows) ab.
        print(f'OK Messbericht · Umordnung und {len(invalid)} Gegenproben')  # ↳ Gibt f'OK Messbericht · Umordnung und {len(invalid)}… aus.

if __name__=='__main__': run()  # ↳ Prüft die Bedingung __name__=='__main__': run()
