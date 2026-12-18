"""Pack matched trials as integers. The browser only selects measured results."""  # ↳ Ergänzt den aktuellen Ausdruck um """Pack matched trials as integers.…
from decimal import Decimal  # ↳ Bindet decimal import Decimal ein.
from html import escape  # ↳ Bindet html import escape ein.
import json  # ↳ Bindet json ein.

METRICS = {  # ↳ Setzt METRICS auf {
    'end': ('Kassenstand', '€',100),  # ↳ Legt den Eintrag end fest.
    'sales': ('Verkaufserlöse','€',100),  # ↳ Legt den Eintrag sales fest.
    'expenses': ('Alle Ausgaben','€',100),  # ↳ Legt den Eintrag expenses fest.
    'capex': ('davon Anschaffungen','€',100),  # ↳ Legt den Eintrag capex fest.
    'Paid': ('davon Kühlstrom','€',100),  # ↳ Legt den Eintrag Paid fest.
    'harvest': ('Geerntet','Stück',1),  # ↳ Legt den Eintrag harvest fest.
    'Sales': ('Verkauft','Stück',1),  # ↳ Legt den Eintrag Sales fest.
    'Lost': ('Verdorben','Stück',1),  # ↳ Legt den Eintrag Lost fest.
    'stock': ('Auf Lager','Stück',1),  # ↳ Legt den Eintrag stock fest.
    'doorTrips': ('Dorfrunden','',1),  # ↳ Legt den Eintrag doorTrips fest.
    'work': ('Aktionen im Versuch','',1),  # ↳ Legt den Eintrag work fest.
    'metres': ('Zu Fuß','m',10),  # ↳ Legt den Eintrag metres fest.
    'water': ('Wasser','l',1),  # ↳ Legt den Eintrag water fest.
    'compost': ('Gesiebter Kompost','Portionen',1),  # ↳ Legt den Eintrag compost fest.
    'Energy': ('Kühlbedarf','kWh',100),  # ↳ Legt den Eintrag Energy fest.
    'SelfUsed': ('davon Solarstrom','kWh',100),  # ↳ Legt den Eintrag SelfUsed fest.
}  # ↳ Ende von Block oder Ausdruck
STEPS = [*range(1,11),15,25,50,100]  # ↳ Setzt STEPS auf [*range(1,11),15,25,50,100]
MODES = ['Markt','Täglich','Wochentour','Reststoffe','Kühlung','Solar']  # ↳ Setzt MODES auf ['Markt','Täglich','Wochentour','R…
LABELS = ['Dorfmarkt','Tägliche Lieferung','Wochentour','Wochentour + Kompost','Wochentour + Kühlung','Wochentour + Kühlung und Solar']  # ↳ Setzt LABELS auf ['Dorfmarkt','Tägliche…
CAPTIONS = [  # ↳ Setzt CAPTIONS auf [
    'Direkt zum Markt, sobald Ware verfügbar ist.',  # ↳ Ergänzt den aktuellen Ausdruck um 'Direkt zum Markt, sobald Ware…
    'Täglich mögliche Bestellungen der Haushalte bedienen.',  # ↳ Ergänzt den aktuellen Ausdruck um 'Täglich mögliche Bestellungen der…
    'Nach der Startphase nur noch alle sieben Tage ausliefern.',  # ↳ Ergänzt den aktuellen Ausdruck um 'Nach der Startphase nur noch alle…
    'Wöchentlich ausliefern und aus Pflanzenresten am Haus Kompost gewinnen.',  # ↳ Ergänzt den aktuellen Ausdruck um 'Wöchentlich ausliefern und aus…
    'Am Schuppen intensiv kühlen und wöchentlich ausliefern.',  # ↳ Ergänzt den aktuellen Ausdruck um 'Am Schuppen intensiv kühlen und…
    'Intensiv kühlen, einen Teil des Stroms selbst erzeugen und wöchentlich ausliefern.',  # ↳ Ergänzt den aktuellen Ausdruck um 'Intensiv kühlen, einen Teil des…
]  # ↳ Ende von Block oder Ausdruck


def dataset(tests):  # ↳ Definiert die Funktion dataset
    plan={'years':STEPS,'labels':LABELS,'notes':CAPTIONS,'fields':METRICS,  # ↳ Setzt plan auf {'years':STEPS,'labels':LABELS,'no…
          'seeds':[(263+2654435761*i)%2**32 for i in range(32)],'runs':[]}  # ↳ Legt den Eintrag seeds fest.
    for y in STEPS:  # ↳ Steuert die Schleife mit y in STEPS
        path=tests/('Gartenhandel.jsonl' if y==100 else f'Laufzeiten/jahr-{y}.jsonl')  # ↳ Setzt path auf tests/('Gartenhandel.jsonl' if…
        series=[]  # ↳ Setzt series auf []
        for i,line in enumerate(path.read_text().splitlines()):  # ↳ Steuert die Schleife mit i,line in…
            r=json.loads(line,parse_float=Decimal)  # ↳ Setzt r auf json.loads(line,parse_float=Decima…
            assert (r['seed'],r['strategy'],r['years'])==(plan['seeds'][i//6],MODES[i%6],y)  # ↳ Prüft die Voraussetzung r['seed'],r['strategy'],r['years'])==(plan['seed…
            assert r['sales']-r['expenses']+32==r['end']  # ↳ Prüft die Voraussetzung r['sales']-r['expenses']+32==r['end']
            assert r['harvest']==r['Sales']+r['Lost']+r['stock']  # ↳ Prüft die Voraussetzung r['harvest']==r['Sales']+r['Lost']+r['stock']
            values=[]  # ↳ Setzt values auf []
            for k,(_,_,scale) in METRICS.items():  # ↳ Steuert die Schleife mit k,(_,_,scale) in METRICS.items()
                v=r[k]*scale  # ↳ Setzt v auf r[k]*scale
                assert int(v)==v  # ↳ Prüft die Voraussetzung v)==v
                values.append(int(v))  # ↳ Ruft values.append auf.
            series.append(values)  # ↳ Ruft series.append auf.
        assert len(series)==192  # ↳ Prüft die Voraussetzung series)==192
        plan['runs'].append(series)  # ↳ Ergänzt dataset um plan['runs'].append(series)
    return plan  # ↳ Liefert plan


def compare(tests):  # ↳ Definiert die Funktion compare
    data=dataset(tests)  # ↳ Setzt data auf dataset(tests)
    def choose(key,label,options,default):  # ↳ Definiert die Funktion choose
        choices=''.join(f'<option value="{i}"'+(' selected' if i==default else '')+'>'+escape(str(value))+'</option>' for i,value in enumerate(options))  # ↳ Setzt choices auf ''.join(f'<option value="{i}"'+('…
        return f'<label>{label}<select id="farm-{key}">{choices}</select></label>'  # ↳ Liefert f'<label>{label}<select…
    return """
<section id="vergleich" class="comparison" aria-labelledby="comp-title">
<h2 id="comp-title">Was bleibt am Jahresende übrig?</h2>
<p>Ein Beet, 32,00 € Startgeld und sechs Arten zu wirtschaften. Wähle zwei davon aus. Beide Höfe starten in derselben Welt und bauen in derselben Reihenfolge Radieschen, Salat, Beeren, Möhren und Tomaten an. Alle Beträge summieren sich ab dem ersten Tag.</p>
<noscript>Welt 263 nach fünf Jahren. Eine Wochentour ohne Kühlung ergab 1.250,96 € in der Kasse, mit Kühlung 1.981,76 €. Für den interaktiven Vergleich bitte JavaScript einschalten.</noscript>
<div id="farm-widget" hidden>
<form class="filterrow farmgrid" id="farm-select" aria-label="Zwei Betriebe vergleichen">
""" + choose('a','Hof A',LABELS,2)+choose('b','Hof B',LABELS,4)+choose('years','Jahr',STEPS,4)+choose('seed','Welt',data['seeds'],0)+"""
</form>
<div id="farm-notes"></div>
<div class="comp-cards" id="farm-result" role="status" aria-live="polite" aria-atomic="true"></div>
<p id="farm-rank"></p>
<div id="farm-series"></div>
<details><summary>Alle Kennzahlen der beiden Höfe</summary>
<div class="wide" role="region" aria-label="Vergleichstabelle, seitlich verschiebbar" tabindex="0"><table id="farm-rows"></table></div>
<p>Die Ausgaben enthalten die Anschaffungen und den Netzstrom bereits. Die Aktionszahl umfasst die vom Versuch übergebenen und geprüften Spielbefehle, keine Mausklicks und keine Arbeitsstunden. Energie und Wasser beziehen sich auf den gesamten Zeitraum.</p>
</details>
</div>
<p class="trial-note">Alle Zahlen stammen aus Spielabläufen im Simulationskern. Ein Jahr dauert 56 Tage. Die vier Wochenbetriebe verkaufen anfangs täglich an die Haushalte, bis sie 270 € erreicht haben. Das ist eine Regel des Versuchs. Im Spiel darfst du früher investieren. Eigene Arbeit, Restwerte und Abschreibungen sind in der Kasse nicht bewertet. Was du verdienst, hängt auch von deiner Spielweise ab.</p>
<script type="application/json" id="farm-sample">"""+json.dumps(data,ensure_ascii=False,separators=(',',':')).replace('<','\\u003c')+"""</script>
<script src="vergleich.js?v=0218" defer></script>
</section>
"""  # ↳ Ergänzt choose um """
