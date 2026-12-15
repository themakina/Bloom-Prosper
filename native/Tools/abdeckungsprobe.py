"""Regression: directory enumeration order varies between machines."""
import csv
from pathlib import Path
from tempfile import TemporaryDirectory
from abdeckung import HEADERS, compare_reports
from bestand import write


def run():
    with TemporaryDirectory() as folder:
        first=Path(folder)/'a.tsv'
        other=Path(folder)/'b.tsv'
        a=['core.cs','Run()',4,1,0,1]
        b=['core.cs','Stop()',7,0,1,1]
        write(first,HEADERS,[a,b])
        write(other,HEADERS,[b,a])
        compare_reports(first,other)
        invalid=[[a],[a,b,b],[b,b],[a,b,b[:-1]],[]]
        for i,v in enumerate(['other.cs','Else()',5,0,1,0]):
            changed=a.copy()
            changed[i]=v
            invalid.append([changed,b])
        for rows in invalid:
            write(other,HEADERS,rows)
            try: compare_reports(first,other)
            except ValueError: continue
            raise AssertionError(rows)
        print(f'OK Messbericht · Umordnung und {len(invalid)} Gegenproben')

if __name__=='__main__': run()
