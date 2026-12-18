"""Prüft die Frischeversuche anhand der veröffentlichten Einzelreihen.
Kein Prüfergebnis hängt von der Ausführungsgeschwindigkeit ab.
"""  # ↳ Ergänzt den aktuellen Ausdruck um """
import json  # ↳ Bindet json ein.
from decimal import Decimal  # ↳ Bindet decimal import Decimal ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
from argparse import ArgumentParser  # ↳ Bindet argparse import ArgumentParser ein.

VARIANTEN = ('Markt','Täglich','Wochentour','Reststoffe','Kühlung','Solar')  # ↳ Setzt VARIANTEN auf ('Markt','Täglich','Wochentour','R…
TRANSPORT = ('Markt','Haustür','Kühlzelle','Solardach','Mira')  # ↳ Setzt TRANSPORT auf ('Markt','Haustür','Kühlzelle','So…


def check(ok, hint):  # ↳ Definiert die Funktion check
    if not ok:  # ↳ Prüft die Bedingung not ok
        raise ValueError(hint)  # ↳ Bricht mit ValueError(hint) ab.


def extract(file):  # ↳ Definiert die Funktion extract
    def keys(pairs):  # ↳ Definiert die Funktion keys
        data = dict(pairs)  # ↳ Setzt data auf dict(pairs)
        check(len(pairs)==len(data), 'Doppelte Eigenschaft in '+file.name)  # ↳ Prüft die Voraussetzung len(pairs)==len(data), 'Doppelte Eigenschaft in…
        return data  # ↳ Liefert data
    return [json.loads(line, parse_float=Decimal, object_pairs_hook=keys)  # ↳ Liefert [json.loads(line, parse_float=Decimal…
            for line in Path(file).read_text(encoding='utf-8').splitlines()]  # ↳ Steuert die Schleife mit line in…


def stripped(r, exclude=('ms','elapsed')):  # ↳ Definiert die Funktion stripped
    return {k:v for k,v in r.items() if k not in exclude}  # ↳ Liefert {k:v for k,v in r.items() if k not in exclude}


def seed(i):  # ↳ Definiert die Funktion seed
    return (263+2654435761*i) & 0xffffffff  # ↳ Liefert (263+2654435761*i) & 0xffffffff


def check_flow(row, supplied, initial, income, expense, closing):  # ↳ Definiert die Funktion check_flow
    for field in (supplied,'Sales','Lost','stock'):  # ↳ Steuert die Schleife mit field in (supplied,'Sales','Lost','stock')
        check(type(row[field]) is int and row[field]>=0, 'Unzulässige Menge '+field)  # ↳ Prüft die Voraussetzung type(row[field]) is int and row[field]>=0…
    check(row[supplied]==row['Sales']+row['Lost']+row['stock'], 'Warenbilanz')  # ↳ Prüft die Voraussetzung row[supplied]==row['Sales']+row['Lost']+row['sto…
    check(0<=row['SelfUsed']<=row['Energy'] and row['Paid']>=0,'Energie')  # ↳ Prüft die Voraussetzung 0<=row['SelfUsed']<=row['Energy'] and…
    for value in (initial,income,expense,closing,row['Paid']):  # ↳ Steuert die Schleife mit value in…
        check(value>=0 and value*100==int(value*100),'Währung')  # ↳ Prüft die Voraussetzung value>=0 and…
    check(initial+income-expense==closing,'Geldbilanz')  # ↳ Prüft die Voraussetzung initial+income-expense==closing,'Geldbilanz')


def network(rows, start, count, years):  # ↳ Definiert die Funktion network
    check(len(rows)==count,'Anzahl Versuchshöfe')  # ↳ Prüft die Voraussetzung len(rows)==count,'Anzahl Versuchshöfe')
    for i,r in enumerate(rows,start):  # ↳ Steuert die Schleife mit i,r in enumerate(rows,start)
        check((r['index'],r['seed'],r['years'])==(i,seed(i),years),'Auswahl der Testwelten')  # ↳ Prüft die Voraussetzung (r['index'],r['seed'],r['years'])==(i,seed(i),ye…
        check_flow(r,'arrivals',r['balance'],r['Turnover'],r['labour']+r['Paid'],r['end'])  # ↳ Ruft check_flow auf.
        check(r['Sales']==sum(r[k] for k in ('Used','Forwarded','Discarded','pantry')),'Haushaltsbilanz')  # ↳ Prüft die Voraussetzung r['Sales']==sum(r[k] for k in…
        check(0<=r['pantry']<=24 and min(r[k] for k in ('Used','Forwarded','Discarded'))>=0,'Vorratsgrenze')  # ↳ Prüft die Voraussetzung 0<=r['pantry']<=24 and min(r[k] for k in…
        check(r['loads']>=years*8 and r['late']==(56*years+16)//17 and r['peak']>0 and  # ↳ Prüft die Voraussetzung r['loads']>=years*8 and…
              r['stops']>0 and len(bytes.fromhex(r['digest']))==32,'Lade- und Abbruchtest')  # ↳ Ergänzt network um r['stops']>0 and…
    return rows  # ↳ Liefert rows


def farm(rows, count, years):  # ↳ Definiert die Funktion farm
    check(len(rows)==count*6,'Betriebe und Strategien')  # ↳ Prüft die Voraussetzung len(rows)==count*6,'Betriebe und Strategien')
    for i,r in enumerate(rows):  # ↳ Steuert die Schleife mit i,r in enumerate(rows)
        check((r['strategy'],r['seed'],r['years'])==(VARIANTEN[i%6],seed(i//6),years),'Versuchsplan Garten')  # ↳ Prüft die Voraussetzung (r['strategy'],r['seed'],r['years'])==(VARIANTEN…
        check(r['loads']==years and r['minimum']>=0 and r['dayFirst']>0,'Ernte und Spielstand')  # ↳ Prüft die Voraussetzung r['loads']==years and r['minimum']>=0 and…
        check_flow(r,'harvest',32,r['sales'],r['expenses'],r['end'])  # ↳ Ruft check_flow auf.
        check(0<=r['capex']<=r['expenses'],'Anschaffungen')  # ↳ Prüft die Voraussetzung 0<=r['capex']<=r['expenses'],'Anschaffungen')
    return rows  # ↳ Liefert rows


def transport(rows):  # ↳ Definiert die Funktion transport
    check(tuple(r['mode'] for r in rows)==TRANSPORT,'Transportvarianten')  # ↳ Prüft die Voraussetzung tuple(r['mode'] for r in…
    for r in rows:  # ↳ Steuert die Schleife mit r in rows
        check(r['years']==10 and r['supplied']==560,'Versuchsmenge')  # ↳ Prüft die Voraussetzung r['years']==10 and…
        salary=18*r['trips'] if r['mode']=='Mira' else 0  # ↳ Setzt salary auf 18*r['trips'] if…
        check_flow(r,'supplied',r['opening'],r['Turnover'],salary+r['Paid'],r['closing'])  # ↳ Ruft check_flow auf.
    return rows  # ↳ Liefert rows


def equal(a,b,ignored=('elapsed','ms')):  # ↳ Definiert die Funktion equal
    check(len(a)==len(b),'Wiederholung unvollständig')  # ↳ Prüft die Voraussetzung len(a)==len(b),'Wiederholung unvollständig')
    for i,(x,y) in enumerate(zip(a,b)):  # ↳ Steuert die Schleife mit i,(x,y) in enumerate(zip(a,b))
        check(stripped(x,ignored)==stripped(y,ignored),f'Wiederholung weicht ab in Zeile {i+1}')  # ↳ Prüft die Voraussetzung stripped(x,ignored)==stripped(y,ignored),f'Wiede…



def paths(runs,count,years,protected=True):  # ↳ Definiert die Funktion paths
    check(len(runs)==4*count,'Zeitfenster und Absatzstrategien')  # ↳ Prüft die Voraussetzung len(runs)==4*count,'Zeitfenster und…
    weekdays=years*56  # ↳ Setzt weekdays auf years*56
    for j,r in enumerate(runs):  # ↳ Steuert die Schleife mit j,r in enumerate(runs)
        check((r['index'],r['seed'],r['years'],r['order'])==(j//4,seed(j//4),years,  # ↳ Prüft die Voraussetzung (r['index'],r['seed'],r['years'],r['order'])==(j…
            ('Revenue','Deadline','Distance','Expiry')[j%4]),'Vergleichsfolge')  # ↳ Ergänzt paths um ('Revenue','Deadline','Distance','Ex…
        check(r['market']+r['stand']+r['doors']+r['none']==weekdays and  # ↳ Prüft die Voraussetzung r['market']+r['stand']+r['doors']+r['none']==wee…
              all(type(r[k]) is int and r[k]>=0 for k in ('market','stand','doors','none','received',  # ↳ Ruft all auf.
              'Lost','Sales','stock','loads','miss','urgent')),'Anzahl Vergleiche')  # ↳ Ergänzt paths um 'Lost','Sales','stock','loads','miss…
        check(0<r['peak']<=32 and r['peak']<=r['cases']<=weekdays*r['peak'] and  # ↳ Prüft die Voraussetzung 0<r['peak']<=32 and…
              r['cap']<=weekdays and r['loads']<=weekdays//3 and r['urgent']<=r['Sales'],'Plausibilität')  # ↳ Ergänzt paths um r['cap']<=weekdays and…
        check(r['opening']==232 and r['opening']+r['Turnover']==r['end'] and  # ↳ Prüft die Voraussetzung r['opening']==232 and…
              r['Sales']+r['stock']+r['Lost']==r['received'],'Absatzbilanz')  # ↳ Ergänzt paths um r['Sales']+r['stock']+r['Lost']==r['…
        check(r['worstLength']<.00001 and 0<=r['error']<1,'Tatsächlicher Weg und Zeitprognose')  # ↳ Prüft die Voraussetzung r['worstLength']<.00001 and…
        if protected:check(r['miss']==0,'Übergabe zu spät')  # ↳ Prüft die Bedingung protected:check(r['miss']==0,'Übergabe zu spät')
        check(0<=r['p50ms']<=r['p95ms']<=r['p99ms'],'Messverteilung')  # ↳ Prüft die Voraussetzung 0<=r['p50ms']<=r['p95ms']<=r['p99ms'],'Messverte…
    return runs  # ↳ Liefert runs


def benchmarks(rows):  # ↳ Definiert die Funktion benchmarks
    for block in ('Vorher-A','Nachher-A','Nachher-B','Vorher-B'):  # ↳ Steuert die Schleife mit block in…
        data=rows('Messung/Lieferprobe-'+block)  # ↳ Setzt data auf rows('Messung/Lieferprobe-'+block)
        check(len(data)==28,'Teilversuche Preisvergleich')  # ↳ Prüft die Voraussetzung len(data)==28,'Teilversuche Preisvergleich')
        for i,r in enumerate(data):  # ↳ Steuert die Schleife mit i,r in enumerate(data)
            check(r['units']==r['stock']==(6,48,160,360)[i//7] and  # ↳ Prüft die Voraussetzung r['units']==r['stock']==(6,48,160,360)[i//7] and
                  r['type']==('Runde','Gebote','Preisvergleich','Kassenvergleich','Nacht','Speichern','Laden')[i%7] and  # ↳ Ergänzt benchmarks um r['type']==('Runde','Gebote','Preisv…
                  r['rounds']==250 and len(bytes.fromhex(r['signature']))==32 and len(r['expected'])==4 and  # ↳ Ergänzt benchmarks um r['rounds']==250 and…
                  0<=r['p50us']<=r['p95us']<=r['p99us'] and r['allocatedPerCall']>=0,'Angebotsmessung')  # ↳ Ergänzt benchmarks um 0<=r['p50us']<=r['p95us']<=r['p99us'…
        if block=='Vorher-A':base=data  # ↳ Prüft die Bedingung block=='Vorher-A':base=data
        equal(base,data,('p50us','p95us','p99us','allocatedPerCall'))  # ↳ Ruft equal auf.
        old=paths(rows('Messung/Zielwahl-'+block),2,1,False)  # ↳ Setzt old auf paths(rows('Messung/Zielwahl-'+blo…
        if block=='Vorher-A':initial=old  # ↳ Prüft die Bedingung block=='Vorher-A':initial=old
        equal(initial,old,('p50ms','p95ms','p99ms'))  # ↳ Ruft equal auf.
    print('OK Messungen · 4 × 28 Kernproben mit je 250 Aufrufen und 4 × 448 Zielvergleichen reproduziert')  # ↳ Gibt 'OK Messungen · 4 × 28 Kernproben mit je 250… aus.
    century=paths(rows('Wege-Jahrhundert'),1,100)  # ↳ Setzt century auf paths(rows('Wege-Jahrhundert'),1,1…
    print('OK Langvergleich · 4 × 5.600 Entscheidungen ·',sum(r['cases'] for r in century),  # ↳ Gibt 'OK Langvergleich · 4 × 5.600 Entscheidungen… aus.
          'Angebote ·',sum(5600-r['none'] for r in century),'Aufträge · keine Überschreitung')  # ↳ Ergänzt benchmarks um 'Angebote ·',sum(5600-r['none'] for…
    old=paths(rows('Wege-Ohne-Reserve'),32,3,False)  # ↳ Setzt old auf paths(rows('Wege-Ohne-Reserve'),32…
    actual=paths(rows('Wege-Mit-Reserve'),32,3)  # ↳ Setzt actual auf paths(rows('Wege-Mit-Reserve'),32…
    check(sum(r['miss'] for r in old)>0,'Regression nicht belegt')  # ↳ Prüft die Voraussetzung sum(r['miss'] for r in old)>0,'Regression nicht…
    for oldrow,newrow in zip(old,actual):  # ↳ Steuert die Schleife mit oldrow,newrow in zip(old,actual)
        check(oldrow['seed']==newrow['seed'] and oldrow['order']==newrow['order'],'Falsche Paare')  # ↳ Prüft die Voraussetzung oldrow['seed']==newrow['seed'] and…
    print('OK Zeitfenster ·',len(actual)*168,'Tagesentscheidungen ·',  # ↳ Gibt 'OK Zeitfenster… aus.
          sum(r['cases'] for r in actual),'Angebote ·',sum(168-r['none'] for r in actual),'Aufträge ·',  # ↳ Ruft sum auf.
          sum(r['miss'] for r in old),'Überschreitungen vor der Korrektur, danach keine')  # ↳ Ruft sum auf.


HORIZONS = (*range(1,11),15,25,50,100)  # ↳ Setzt HORIZONS auf (*range(1,11),15,25,50,100)


def pairs(data,years):  # ↳ Definiert die Funktion pairs
    """Only compare like for like. Purchase, energy and compost are included once."""  # ↳ Ergänzt pairs um """Only compare like for like.…
    result=[[],[],[]]  # ↳ Setzt result auf [[],[],[]]
    for i in range(0,len(data),6):  # ↳ Steuert die Schleife mit i in range(0,len(data),6)
        market,daily,plain,bin_,cold,solar=data[i:i+6]  # ↳ Ergänzt pairs um market,daily,plain,bin_,cold,solar=d…
        for r in data[i:i+6]:  # ↳ Steuert die Schleife mit r in data[i:i+6]
            check(r['years']==years and r['seed']==market['seed'] and  # ↳ Prüft die Voraussetzung r['years']==years and r['seed']==market['seed']…
                  r['harvest']==market['harvest'] and r['phases']==market['phases'],  # ↳ Ergänzt pairs um r['harvest']==market['harvest'] and…
                  'Abweichender Ausgangsversuch')  # ↳ Ergänzt pairs um 'Abweichender Ausgangsversuch')
            check(r['skipped']==0 and r['started']>0 and r['dayFirst']<r['started'],'Startverlauf')  # ↳ Prüft die Voraussetzung r['skipped']==0 and r['started']>0 and…
        for x,y in ((plain,bin_),(cold,solar)):  # ↳ Steuert die Schleife mit x,y in ((plain,bin_),(cold,solar))
            for k in ('Sales','Lost','sales','stock','Energy','doorTrips','started'):  # ↳ Steuert die Schleife mit k in…
                check(x[k]==y[k],f'Unvergleichbare Paare {years} / {i} / {k}')  # ↳ Prüft die Voraussetzung x[k]==y[k],f'Unvergleichbare Paare {years} /…
        check([r['capex'] for r in data[i:i+6]]==  # ↳ Prüft die Voraussetzung [r['capex'] for r in data[i:i+6]]==
              [0,0,0,Decimal('19.90'),Decimal('137.50'),207],'Investitionen')  # ↳ Ergänzt pairs um [0,0,0,Decimal('19.90'),Decimal('137…
        check(0<=solar['Paid']<=cold['Paid'] and  # ↳ Prüft die Voraussetzung 0<=solar['Paid']<=cold['Paid'] and
              solar['end']-cold['end']==cold['Paid']-solar['Paid']-Decimal('69.50'),  # ↳ Ergänzt pairs um solar['end']-cold['end']==cold['Paid…
              'Stromersparnis und Solardach')  # ↳ Ergänzt pairs um 'Stromersparnis und Solardach')
        # A batch can still be maturing. Sifted compost may still be in storage.
        saved=plain['expenses']-bin_['expenses']+bin_['capex']  # ↳ Setzt saved auf plain['expenses']-bin_['expenses']…
        check(0<=saved<=3*bin_['compost'] and saved%3==0 and  # ↳ Prüft die Voraussetzung 0<=saved<=3*bin_['compost'] and saved%3==0 and
              2*bin_['compost']<=bin_['water']-plain['water']<=2*(bin_['compost']+1) and  # ↳ Ergänzt pairs um 2*bin_['compost']<=bin_['water']-pla…
              bin_['compost']*4<=bin_['Lost'],'Kompostbilanz')  # ↳ Ergänzt pairs um bin_['compost']*4<=bin_['Lost'],'Kom…
        for nums,reference,candidate in zip(result,(plain,plain,cold),(bin_,cold,solar)):  # ↳ Steuert die Schleife mit nums,reference,candidate in…
            nums.append(candidate['end']-reference['end'])  # ↳ Ruft nums.append auf.
    return result  # ↳ Liefert result


def horizons(rows,gardens):  # ↳ Definiert die Funktion horizons
    print('Kassenvergleich für 32 Welten · Mehrbestand in Euro · niedrigster und höchster Wert, Anzahl positiver Paare')  # ↳ Gibt 'Kassenvergleich für 32 Welten · Mehrbestand in… aus.
    print('Jahr | Komposter vs. Wochentour | Kühlzelle vs. Wochentour | Solardach vs. Kühlzelle')  # ↳ Gibt 'Jahr | Komposter vs. Wochentour | Kühlzelle… aus.
    previous=None  # ↳ Setzt previous auf None
    for year in HORIZONS:  # ↳ Steuert die Schleife mit year in HORIZONS
        data=gardens if year==100 else farm(rows(f'Laufzeiten/jahr-{year}'),32,year)  # ↳ Setzt data auf gardens if year==100 else…
        if year==5:equal(rows('Kleingarten'),data[:6])  # ↳ Prüft die Bedingung year==5:equal(rows('Kleingarten'),data[:6])
        if previous:  # ↳ Prüft die Bedingung previous
            for a,b in zip(previous,data):  # ↳ Steuert die Schleife mit a,b in zip(previous,data)
                check(a['dayFirst']==b['dayFirst'] and a['started']==b['started'] and  # ↳ Prüft die Voraussetzung a['dayFirst']==b['dayFirst'] and…
                      all(a[k]<=b[k] for k in ('harvest','Sales','Lost','sales','expenses','work',  # ↳ Ruft all auf.
                                             'phases','Energy','SelfUsed','Paid','water','compost',  # ↳ Ergänzt horizons um 'phases','Energy','SelfUsed','Paid'…
                                             'loads','metres','doorTrips')),'Fortschreibung')  # ↳ Ergänzt horizons um 'loads','metres','doorTrips')),'Fort…
        def describe(arr):  # ↳ Definiert die Funktion describe
            return f'{min(arr):.2f} bis {max(arr):.2f} ({sum(n>0 for n in arr)}/32)'.replace('.',',')  # ↳ Liefert f'{min(arr):.2f} bis {max(arr):.2f} ({sum(n>0…
        print(year,*[describe(arr) for arr in pairs(data,year)],sep=' | ')  # ↳ Gibt year,*[describe(arr) for arr in… aus.
        previous=data  # ↳ Setzt previous auf data
    print('OK Betriebsvergleich ·',len(HORIZONS),'Zeitpunkte × 32 Welten × 6 Strategien · Anschaffungen, Energierechnung und Nährstoffrücklauf')  # ↳ Gibt 'OK Betriebsvergleich… aus.


def full(folder):  # ↳ Definiert die Funktion full
    def rows(name):  # ↳ Definiert die Funktion rows
        return extract(folder/(name+'.jsonl'))  # ↳ Liefert extract(folder/(name+'.jsonl'))
    benchmarks(rows)  # ↳ Ruft benchmarks auf.
    transport(rows('Frische'))  # ↳ Ruft transport auf.
    farm(rows('Kleingarten'),1,5)  # ↳ Ruft farm auf.
    gardens=farm(rows('Gartenhandel'),32,100)  # ↳ Setzt gardens auf farm(rows('Gartenhandel'),32,100)
    horizons(rows,gardens)  # ↳ Ruft horizons auf.
    equal(gardens[:48],farm(rows('Gartenhandel-Kontrolle'),8,100))  # ↳ Ruft equal auf.
    equal(gardens,farm(rows('Gartenhandel-Exportkern'),32,100))  # ↳ Ruft equal auf.
    print('OK Handstart · 32 Welten mit je sechs Strategien aus 32,00 € und jährlichem Laden. 192 Reihen im Exportkern wiederholt.')  # ↳ Gibt 'OK Handstart · 32 Welten mit je sechs… aus.
    small=network(rows('Umland'),0,64,5)  # ↳ Setzt small auf network(rows('Umland'),0,64,5)
    equal(small,network(rows('Umland-Kontrolle'),0,64,5))  # ↳ Ruft equal auf.
    equal(small,network(rows('Umland-Exportkern'),0,64,5))  # ↳ Ruft equal auf.
    reference=network(rows('Dorfrunden'),64,24,100)  # ↳ Setzt reference auf network(rows('Dorfrunden'),64,24,1…
    repeat=network(rows('Dorfrunden-Kontrolle'),64,24,100)  # ↳ Setzt repeat auf network(rows('Dorfrunden-Kontrolle…
    equal(reference,repeat)  # ↳ Ruft equal auf.
    for data in (small,reference):  # ↳ Steuert die Schleife mit data in (small,reference)
        total=lambda k:sum(r[k] for r in data)  # ↳ Setzt total auf lambda k:sum(r[k] for r in data)
        print(f"OK Waren · {len(data)} × {data[0]['years']} Jahre · {total('arrivals')} Zugänge = {total('Sales')} Verkäufe + {total('Lost')} Verluste + {total('stock')} Bestand · {total('loads')} Speicherproben · Prüfsummen reproduziert")  # ↳ Gibt f"OK Waren · {len(data)} × {data[0]['years']}… aus.
    plan=network(rows('Lieferplaene'),64,24,100)  # ↳ Setzt plan auf network(rows('Lieferplaene'),64,24…
    equal(reference[:1]+plan[1:2],rows('Referenz-Exportkern'))  # ↳ Ruft equal auf.
    print('OK Exportkern · 64 Umläufe über fünf Jahre und zwei unterschiedliche Jahrhundertproben mit gleichem Endstand')  # ↳ Gibt 'OK Exportkern · 64 Umläufe über fünf Jahre und… aus.
    # A plan carries an id, history and metadata. Its bytes must differ,
    # but every economic, biological and scheduling outcome must match.
    equal(reference,plan,('digest','ms','peak'))  # ↳ Ruft equal auf.
    check(all(a['digest']!=b['digest'] for a,b in zip(reference,plan)),'Vorlagen fehlen')  # ↳ Prüft die Voraussetzung all(a['digest']!=b['digest'] for a,b in…
    status=rows('Lieferplaene-Proben')  # ↳ Setzt status auf rows('Lieferplaene-Proben')
    rebuilt=network(rows('Dorfrunden-Neubau'),64,24,100)  # ↳ Setzt rebuilt auf network(rows('Dorfrunden-Neubau')…
    replay=network(rows('Lieferplaene-Neubau'),64,24,100)  # ↳ Setzt replay auf network(rows('Lieferplaene-Neubau'…
    equal(reference,rebuilt)  # ↳ Ruft equal auf.
    equal(plan,replay)  # ↳ Ruft equal auf.
    fresh=rows('Lieferplaene-Neubau-Proben')  # ↳ Setzt fresh auf rows('Lieferplaene-Neubau-Proben')
    # Managed memory is sampled on a live GC. Keep the samples, but compare
    # only the decisions and simulated effects across different processes.
    equal(status,fresh,('maxBytes',))  # ↳ Ruft equal auf.
    check(all(r['maxBytes']>0 for r in fresh),'Keine Speichermessung im Neubau')  # ↳ Prüft die Voraussetzung all(r['maxBytes']>0 for r in fresh),'Keine…
    print('OK Gegenprobe · 48 Jahrhundertläufe mit den neu gebauten Testassemblies, alle Abschlüsse und Prüfsummen reproduziert')  # ↳ Gibt 'OK Gegenprobe · 48 Jahrhundertläufe mit den… aus.
    check(len(status)==len(plan),'Fehlende Planprüfungen')  # ↳ Prüft die Voraussetzung len(status)==len(plan),'Fehlende Planprüfungen')
    for r,s in zip(plan,status):  # ↳ Steuert die Schleife mit r,s in zip(plan,status)
        check(s['index']==r['index'] and s['reviewed']==800 and 0<s['templates']<=r['starts'] and  # ↳ Prüft die Voraussetzung s['index']==r['index'] and s['reviewed']==800…
              0<s['predictions']<=5600 and s['maxBytes']>0,'Zähler für Lieferpläne')  # ↳ Ergänzt rows um 0<s['predictions']<=5600 and…
    print('OK Vorlagen · gleiche Waren, Erlöse, Wegezahl und Energiebilanz mit und ohne Vorlagen ·',  # ↳ Gibt 'OK Vorlagen · gleiche Waren, Erlöse, Wegezahl… aus.
          sum(r['predictions'] for r in status),'Nachtprognosen ·',sum(r['reviewed'] for r in status),'Zeitvergleiche')  # ↳ Ruft sum auf.
    for field,value in [('stock',1),('Turnover',Decimal('0.01')),('Used',1),('seed',2)]:  # ↳ Steuert die Schleife mit field,value in…
        row=small[0]  # ↳ Setzt row auf small[0]
        try:  # ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
            network([{**row,field:row[field]+value}],0,1,5)  # ↳ Ruft network auf.
        except ValueError:  # ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
            continue  # ↳ Springt zum nächsten Durchlauf.
        raise ValueError('Negativprobe fehlt '+field)  # ↳ Bricht mit ValueError('Negativprobe fehlt '+field) ab.
    print('OK Negativproben · Bestandsfehler, Cent-Abweichung, falscher Verbrauch und falscher Seed abgewiesen')  # ↳ Gibt 'OK Negativproben · Bestandsfehler… aus.


def fast(folder, new):  # ↳ Definiert die Funktion fast
    transport(extract(new/'Frische.jsonl'))  # ↳ Ruft transport auf.
    farm(extract(new/'Kleingarten.jsonl'),1,5)  # ↳ Ruft farm auf.
    for name in ('Frische.jsonl','Kleingarten.jsonl'):  # ↳ Steuert die Schleife mit name in ('Frische.jsonl','Kleingarten.jsonl')
        equal(extract(folder/name),extract(new/name))  # ↳ Ruft equal auf.
    equal(paths(extract(folder/'Wege-Mit-Reserve.jsonl')[:4],1,3),  # ↳ Ruft equal auf.
          paths(extract(new/'Wege-Mit-Reserve.jsonl'),1,3),('p50ms','p95ms','p99ms'))  # ↳ Ruft paths auf.
    # The short simulation is re-run with saved plans and the current DLL.
    plan=network(extract(new/'Planprobe.jsonl'),0,1,5)  # ↳ Setzt plan auf network(extract(new/'Planprobe.jso…
    equal(extract(folder/'Umland.jsonl')[:1],plan,('digest','ms','peak'))  # ↳ Ruft equal auf.
    equal(extract(folder/'Planprobe.jsonl'),plan)  # ↳ Ruft equal auf.
    print('OK Kontrolllauf · 5 Transportarten, 6 Gartenstrategien und gespeicherte Pläne einschließlich Hash')  # ↳ Gibt 'OK Kontrolllauf · 5 Transportarten, 6… aus.


if __name__=='__main__':  # ↳ Prüft die Bedingung __name__=='__main__'
    args=ArgumentParser()  # ↳ Setzt args auf ArgumentParser()
    args.add_argument('folder',type=Path)  # ↳ Ruft args.add_argument auf.
    args.add_argument('--neu',type=Path)  # ↳ Ruft args.add_argument auf.
    a=args.parse_args()  # ↳ Setzt a auf args.parse_args()
    full(a.folder)  # ↳ Ruft full auf.
    if a.neu:fast(a.folder,a.neu)  # ↳ Prüft die Bedingung a.neu:fast(a.folder,a.neu)
