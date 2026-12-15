"""Pack matched trials as integers. The browser only selects measured results."""
from decimal import Decimal
from html import escape
import json

METRICS = {
    'end': ('Kassenstand', '€',100),
    'sales': ('Verkaufserlöse','€',100),
    'expenses': ('Alle Ausgaben','€',100),
    'capex': ('davon Anschaffungen','€',100),
    'Paid': ('davon Kühlstrom','€',100),
    'harvest': ('Geerntet','Stück',1),
    'Sales': ('Verkauft','Stück',1),
    'Lost': ('Verdorben','Stück',1),
    'stock': ('Auf Lager','Stück',1),
    'doorTrips': ('Dorfrunden','',1),
    'work': ('Aktionen im Versuch','',1),
    'metres': ('Zu Fuß','m',10),
    'water': ('Wasser','l',1),
    'compost': ('Gesiebter Kompost','Portionen',1),
    'Energy': ('Kühlbedarf','kWh',100),
    'SelfUsed': ('davon Solarstrom','kWh',100),
}
STEPS = [*range(1,11),15,25,50,100]
MODES = ['Markt','Täglich','Wochentour','Reststoffe','Kühlung','Solar']
LABELS = ['Dorfmarkt','Tägliche Lieferung','Wochentour','Wochentour + Kompost','Wochentour + Kühlung','Wochentour + Kühlung und Solar']
CAPTIONS = [
    'Direkt zum Markt, sobald Ware verfügbar ist.',
    'Täglich mögliche Bestellungen der Haushalte bedienen.',
    'Nach der Startphase nur noch alle sieben Tage ausliefern.',
    'Wöchentlich ausliefern und aus Pflanzenresten am Haus Kompost gewinnen.',
    'Am Schuppen intensiv kühlen und wöchentlich ausliefern.',
    'Intensiv kühlen, einen Teil des Stroms selbst erzeugen und wöchentlich ausliefern.',
]


def dataset(tests):
    plan={'years':STEPS,'labels':LABELS,'notes':CAPTIONS,'fields':METRICS,
          'seeds':[(263+2654435761*i)%2**32 for i in range(32)],'runs':[]}
    for y in STEPS:
        path=tests/('Gartenhandel.jsonl' if y==100 else f'Laufzeiten/jahr-{y}.jsonl')
        series=[]
        for i,line in enumerate(path.read_text().splitlines()):
            r=json.loads(line,parse_float=Decimal)
            assert (r['seed'],r['strategy'],r['years'])==(plan['seeds'][i//6],MODES[i%6],y)
            assert r['sales']-r['expenses']+32==r['end']
            assert r['harvest']==r['Sales']+r['Lost']+r['stock']
            values=[]
            for k,(_,_,scale) in METRICS.items():
                v=r[k]*scale
                assert int(v)==v
                values.append(int(v))
            series.append(values)
        assert len(series)==192
        plan['runs'].append(series)
    return plan


def compare(tests):
    data=dataset(tests)
    def choose(key,label,options,default):
        choices=''.join(f'<option value="{i}"'+(' selected' if i==default else '')+'>'+escape(str(value))+'</option>' for i,value in enumerate(options))
        return f'<label>{label}<select id="farm-{key}">{choices}</select></label>'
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
"""
