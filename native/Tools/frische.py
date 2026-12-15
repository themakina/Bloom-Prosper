"""Prüft die Frischeversuche anhand der veröffentlichten Einzelreihen.
Kein Prüfergebnis hängt von der Ausführungsgeschwindigkeit ab.
"""
import json
from decimal import Decimal
from pathlib import Path
from argparse import ArgumentParser

VARIANTEN = ('Markt','Täglich','Wochentour','Reststoffe','Kühlung','Solar')
TRANSPORT = ('Markt','Haustür','Kühlzelle','Solardach','Mira')


def check(ok, hint):
    if not ok:
        raise ValueError(hint)


def extract(file):
    def keys(pairs):
        data = dict(pairs)
        check(len(pairs)==len(data), 'Doppelte Eigenschaft in '+file.name)
        return data
    return [json.loads(line, parse_float=Decimal, object_pairs_hook=keys)
            for line in Path(file).read_text(encoding='utf-8').splitlines()]


def stripped(r, exclude=('ms','elapsed')):
    return {k:v for k,v in r.items() if k not in exclude}


def seed(i):
    return (263+2654435761*i) & 0xffffffff


def check_flow(row, supplied, initial, income, expense, closing):
    for field in (supplied,'Sales','Lost','stock'):
        check(type(row[field]) is int and row[field]>=0, 'Unzulässige Menge '+field)
    check(row[supplied]==row['Sales']+row['Lost']+row['stock'], 'Warenbilanz')
    check(0<=row['SelfUsed']<=row['Energy'] and row['Paid']>=0,'Energie')
    for value in (initial,income,expense,closing,row['Paid']):
        check(value>=0 and value*100==int(value*100),'Währung')
    check(initial+income-expense==closing,'Geldbilanz')


def network(rows, start, count, years):
    check(len(rows)==count,'Anzahl Versuchshöfe')
    for i,r in enumerate(rows,start):
        check((r['index'],r['seed'],r['years'])==(i,seed(i),years),'Auswahl der Testwelten')
        check_flow(r,'arrivals',r['balance'],r['Turnover'],r['labour']+r['Paid'],r['end'])
        check(r['Sales']==sum(r[k] for k in ('Used','Forwarded','Discarded','pantry')),'Haushaltsbilanz')
        check(0<=r['pantry']<=24 and min(r[k] for k in ('Used','Forwarded','Discarded'))>=0,'Vorratsgrenze')
        check(r['loads']>=years*8 and r['late']==(56*years+16)//17 and r['peak']>0 and
              r['stops']>0 and len(bytes.fromhex(r['digest']))==32,'Lade- und Abbruchtest')
    return rows


def farm(rows, count, years):
    check(len(rows)==count*6,'Betriebe und Strategien')
    for i,r in enumerate(rows):
        check((r['strategy'],r['seed'],r['years'])==(VARIANTEN[i%6],seed(i//6),years),'Versuchsplan Garten')
        check(r['loads']==years and r['minimum']>=0 and r['dayFirst']>0,'Ernte und Spielstand')
        check_flow(r,'harvest',32,r['sales'],r['expenses'],r['end'])
        check(0<=r['capex']<=r['expenses'],'Anschaffungen')
    return rows


def transport(rows):
    check(tuple(r['mode'] for r in rows)==TRANSPORT,'Transportvarianten')
    for r in rows:
        check(r['years']==10 and r['supplied']==560,'Versuchsmenge')
        salary=18*r['trips'] if r['mode']=='Mira' else 0
        check_flow(r,'supplied',r['opening'],r['Turnover'],salary+r['Paid'],r['closing'])
    return rows


def equal(a,b,ignored=('elapsed','ms')):
    check(len(a)==len(b),'Wiederholung unvollständig')
    for i,(x,y) in enumerate(zip(a,b)):
        check(stripped(x,ignored)==stripped(y,ignored),f'Wiederholung weicht ab in Zeile {i+1}')



def paths(runs,count,years,protected=True):
    check(len(runs)==4*count,'Zeitfenster und Absatzstrategien')
    weekdays=years*56
    for j,r in enumerate(runs):
        check((r['index'],r['seed'],r['years'],r['order'])==(j//4,seed(j//4),years,
            ('Revenue','Deadline','Distance','Expiry')[j%4]),'Vergleichsfolge')
        check(r['market']+r['stand']+r['doors']+r['none']==weekdays and
              all(type(r[k]) is int and r[k]>=0 for k in ('market','stand','doors','none','received',
              'Lost','Sales','stock','loads','miss','urgent')),'Anzahl Vergleiche')
        check(0<r['peak']<=32 and r['peak']<=r['cases']<=weekdays*r['peak'] and
              r['cap']<=weekdays and r['loads']<=weekdays//3 and r['urgent']<=r['Sales'],'Plausibilität')
        check(r['opening']==232 and r['opening']+r['Turnover']==r['end'] and
              r['Sales']+r['stock']+r['Lost']==r['received'],'Absatzbilanz')
        check(r['worstLength']<.00001 and 0<=r['error']<1,'Tatsächlicher Weg und Zeitprognose')
        if protected:check(r['miss']==0,'Übergabe zu spät')
        check(0<=r['p50ms']<=r['p95ms']<=r['p99ms'],'Messverteilung')
    return runs


def benchmarks(rows):
    for block in ('Vorher-A','Nachher-A','Nachher-B','Vorher-B'):
        data=rows('Messung/Lieferprobe-'+block)
        check(len(data)==28,'Teilversuche Preisvergleich')
        for i,r in enumerate(data):
            check(r['units']==r['stock']==(6,48,160,360)[i//7] and
                  r['type']==('Runde','Gebote','Preisvergleich','Kassenvergleich','Nacht','Speichern','Laden')[i%7] and
                  r['rounds']==250 and len(bytes.fromhex(r['signature']))==32 and len(r['expected'])==4 and
                  0<=r['p50us']<=r['p95us']<=r['p99us'] and r['allocatedPerCall']>=0,'Angebotsmessung')
        if block=='Vorher-A':base=data
        equal(base,data,('p50us','p95us','p99us','allocatedPerCall'))
        old=paths(rows('Messung/Zielwahl-'+block),2,1,False)
        if block=='Vorher-A':initial=old
        equal(initial,old,('p50ms','p95ms','p99ms'))
    print('OK Messungen · 4 × 28 Kernproben mit je 250 Aufrufen und 4 × 448 Zielvergleichen reproduziert')
    century=paths(rows('Wege-Jahrhundert'),1,100)
    print('OK Langvergleich · 4 × 5.600 Entscheidungen ·',sum(r['cases'] for r in century),
          'Angebote ·',sum(5600-r['none'] for r in century),'Aufträge · keine Überschreitung')
    old=paths(rows('Wege-Ohne-Reserve'),32,3,False)
    actual=paths(rows('Wege-Mit-Reserve'),32,3)
    check(sum(r['miss'] for r in old)>0,'Regression nicht belegt')
    for oldrow,newrow in zip(old,actual):
        check(oldrow['seed']==newrow['seed'] and oldrow['order']==newrow['order'],'Falsche Paare')
    print('OK Zeitfenster ·',len(actual)*168,'Tagesentscheidungen ·',
          sum(r['cases'] for r in actual),'Angebote ·',sum(168-r['none'] for r in actual),'Aufträge ·',
          sum(r['miss'] for r in old),'Überschreitungen vor der Korrektur, danach keine')


HORIZONS = (*range(1,11),15,25,50,100)


def pairs(data,years):
    """Only compare like for like. Purchase, energy and compost are included once."""
    result=[[],[],[]]
    for i in range(0,len(data),6):
        market,daily,plain,bin_,cold,solar=data[i:i+6]
        for r in data[i:i+6]:
            check(r['years']==years and r['seed']==market['seed'] and
                  r['harvest']==market['harvest'] and r['phases']==market['phases'],
                  'Abweichender Ausgangsversuch')
            check(r['skipped']==0 and r['started']>0 and r['dayFirst']<r['started'],'Startverlauf')
        for x,y in ((plain,bin_),(cold,solar)):
            for k in ('Sales','Lost','sales','stock','Energy','doorTrips','started'):
                check(x[k]==y[k],f'Unvergleichbare Paare {years} / {i} / {k}')
        check([r['capex'] for r in data[i:i+6]]==
              [0,0,0,Decimal('19.90'),Decimal('137.50'),207],'Investitionen')
        check(0<=solar['Paid']<=cold['Paid'] and
              solar['end']-cold['end']==cold['Paid']-solar['Paid']-Decimal('69.50'),
              'Stromersparnis und Solardach')
        # A batch can still be maturing. Sifted compost may still be in storage.
        saved=plain['expenses']-bin_['expenses']+bin_['capex']
        check(0<=saved<=3*bin_['compost'] and saved%3==0 and
              2*bin_['compost']<=bin_['water']-plain['water']<=2*(bin_['compost']+1) and
              bin_['compost']*4<=bin_['Lost'],'Kompostbilanz')
        for nums,reference,candidate in zip(result,(plain,plain,cold),(bin_,cold,solar)):
            nums.append(candidate['end']-reference['end'])
    return result


def horizons(rows,gardens):
    print('Kassenvergleich für 32 Welten · Mehrbestand in Euro · niedrigster und höchster Wert, Anzahl positiver Paare')
    print('Jahr | Komposter vs. Wochentour | Kühlzelle vs. Wochentour | Solardach vs. Kühlzelle')
    previous=None
    for year in HORIZONS:
        data=gardens if year==100 else farm(rows(f'Laufzeiten/jahr-{year}'),32,year)
        if year==5:equal(rows('Kleingarten'),data[:6])
        if previous:
            for a,b in zip(previous,data):
                check(a['dayFirst']==b['dayFirst'] and a['started']==b['started'] and
                      all(a[k]<=b[k] for k in ('harvest','Sales','Lost','sales','expenses','work',
                                             'phases','Energy','SelfUsed','Paid','water','compost',
                                             'loads','metres','doorTrips')),'Fortschreibung')
        def describe(arr):
            return f'{min(arr):.2f} bis {max(arr):.2f} ({sum(n>0 for n in arr)}/32)'.replace('.',',')
        print(year,*[describe(arr) for arr in pairs(data,year)],sep=' | ')
        previous=data
    print('OK Betriebsvergleich ·',len(HORIZONS),'Zeitpunkte × 32 Welten × 6 Strategien · Anschaffungen, Energierechnung und Nährstoffrücklauf')


def full(folder):
    def rows(name):
        return extract(folder/(name+'.jsonl'))
    benchmarks(rows)
    transport(rows('Frische'))
    farm(rows('Kleingarten'),1,5)
    gardens=farm(rows('Gartenhandel'),32,100)
    horizons(rows,gardens)
    equal(gardens[:48],farm(rows('Gartenhandel-Kontrolle'),8,100))
    equal(gardens,farm(rows('Gartenhandel-Exportkern'),32,100))
    print('OK Handstart · 32 Welten mit je sechs Strategien aus 32,00 € und jährlichem Laden. 192 Reihen im Exportkern wiederholt.')
    small=network(rows('Umland'),0,64,5)
    equal(small,network(rows('Umland-Kontrolle'),0,64,5))
    equal(small,network(rows('Umland-Exportkern'),0,64,5))
    reference=network(rows('Dorfrunden'),64,24,100)
    repeat=network(rows('Dorfrunden-Kontrolle'),64,24,100)
    equal(reference,repeat)
    for data in (small,reference):
        total=lambda k:sum(r[k] for r in data)
        print(f"OK Waren · {len(data)} × {data[0]['years']} Jahre · {total('arrivals')} Zugänge = {total('Sales')} Verkäufe + {total('Lost')} Verluste + {total('stock')} Bestand · {total('loads')} Speicherproben · Prüfsummen reproduziert")
    plan=network(rows('Lieferplaene'),64,24,100)
    equal(reference[:1]+plan[1:2],rows('Referenz-Exportkern'))
    print('OK Exportkern · 64 Umläufe über fünf Jahre und zwei unterschiedliche Jahrhundertproben mit gleichem Endstand')
    # A plan carries an id, history and metadata. Its bytes must differ,
    # but every economic, biological and scheduling outcome must match.
    equal(reference,plan,('digest','ms','peak'))
    check(all(a['digest']!=b['digest'] for a,b in zip(reference,plan)),'Vorlagen fehlen')
    status=rows('Lieferplaene-Proben')
    rebuilt=network(rows('Dorfrunden-Neubau'),64,24,100)
    replay=network(rows('Lieferplaene-Neubau'),64,24,100)
    equal(reference,rebuilt)
    equal(plan,replay)
    fresh=rows('Lieferplaene-Neubau-Proben')
    # Managed memory is sampled on a live GC. Keep the samples, but compare
    # only the decisions and simulated effects across different processes.
    equal(status,fresh,('maxBytes',))
    check(all(r['maxBytes']>0 for r in fresh),'Keine Speichermessung im Neubau')
    print('OK Gegenprobe · 48 Jahrhundertläufe mit den neu gebauten Testassemblies, alle Abschlüsse und Prüfsummen reproduziert')
    check(len(status)==len(plan),'Fehlende Planprüfungen')
    for r,s in zip(plan,status):
        check(s['index']==r['index'] and s['reviewed']==800 and 0<s['templates']<=r['starts'] and
              0<s['predictions']<=5600 and s['maxBytes']>0,'Zähler für Lieferpläne')
    print('OK Vorlagen · gleiche Waren, Erlöse, Wegezahl und Energiebilanz mit und ohne Vorlagen ·',
          sum(r['predictions'] for r in status),'Nachtprognosen ·',sum(r['reviewed'] for r in status),'Zeitvergleiche')
    for field,value in [('stock',1),('Turnover',Decimal('0.01')),('Used',1),('seed',2)]:
        row=small[0]
        try:
            network([{**row,field:row[field]+value}],0,1,5)
        except ValueError:
            continue
        raise ValueError('Negativprobe fehlt '+field)
    print('OK Negativproben · Bestandsfehler, Cent-Abweichung, falscher Verbrauch und falscher Seed abgewiesen')


def fast(folder, new):
    transport(extract(new/'Frische.jsonl'))
    farm(extract(new/'Kleingarten.jsonl'),1,5)
    for name in ('Frische.jsonl','Kleingarten.jsonl'):
        equal(extract(folder/name),extract(new/name))
    equal(paths(extract(folder/'Wege-Mit-Reserve.jsonl')[:4],1,3),
          paths(extract(new/'Wege-Mit-Reserve.jsonl'),1,3),('p50ms','p95ms','p99ms'))
    # The short simulation is re-run with saved plans and the current DLL.
    plan=network(extract(new/'Planprobe.jsonl'),0,1,5)
    equal(extract(folder/'Umland.jsonl')[:1],plan,('digest','ms','peak'))
    equal(extract(folder/'Planprobe.jsonl'),plan)
    print('OK Kontrolllauf · 5 Transportarten, 6 Gartenstrategien und gespeicherte Pläne einschließlich Hash')


if __name__=='__main__':
    args=ArgumentParser()
    args.add_argument('folder',type=Path)
    args.add_argument('--neu',type=Path)
    a=args.parse_args()
    full(a.folder)
    if a.neu:fast(a.folder,a.neu)
