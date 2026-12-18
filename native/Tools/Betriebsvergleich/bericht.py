"""Offline-Fassung des Betriebsvergleichs. Einlesen, prüfen, ohne Netz öffnen."""  # ↳ Ergänzt den aktuellen Ausdruck um """Offline-Fassung des…
from argparse import ArgumentParser  # ↳ Bindet argparse import ArgumentParser ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
import subprocess  # ↳ Bindet subprocess ein.
import sys  # ↳ Bindet sys ein.
from farmcompare import compare  # ↳ Bindet farmcompare import compare ein.

HERE=Path(__file__).resolve().parent  # ↳ Setzt HERE auf Path(__file__).resolve().parent
sys.path.insert(0,str(HERE.parent))  # ↳ Ruft sys.path.insert auf.
from zeilenhilfe import separate  # ↳ Trennt die Lesehinweise vom historischen Skript.
VERSION='0.2.0.18'  # Festes Herkunftskennzeichen des veröffentlichten Vollversuchs  # ↳ Setzt VERSION auf '0.2.0.18' # Festes…

DOC=HERE.parents[2]/'docs/Weitental2'  # ↳ Setzt DOC auf HERE.parents[2]/'docs/Weitental2'
PAGE=DOC/'Betriebsvergleich.html'  # ↳ Setzt PAGE auf DOC/'Betriebsvergleich.html'
TESTS=DOC/('Tests'+VERSION.split('.')[-1])  # ↳ Setzt TESTS auf DOC/('Tests'+VERSION.split('.')[-1…


def build():  # ↳ Definiert die Funktion build
    style=(HERE/'stil.css').read_text(encoding='utf-8')  # ↳ Setzt style auf (HERE/'stil.css').read_text(encodi…
    logic=(HERE/'vergleich.js').read_text(encoding='utf-8')  # ↳ Setzt logic auf (HERE/'vergleich.js').read_text(en…
    logic=''.join(separate(line.rstrip('\n'))[0]+('\n' if line.endswith('\n') else '') for line in logic.splitlines(True))  # ↳ Bewahrt beim Einbetten die ursprünglichen Zeilen und die letzte Zeilenschaltung.
    body=compare(TESTS).replace('<script src="vergleich.js?v=0218" defer></script>',  # ↳ Setzt body auf compare(TESTS).replace('<script…
                                '<script>'+logic+'</script>')  # ↳ Ergänzt build um '<script>'+logic+'</script>')
    if 'src=' in body or 'http:' in body or 'https:' in body:  # ↳ Prüft die Bedingung 'src=' in body or 'http:' in body or 'https:'…
        raise ValueError('Externe Abhängigkeit')  # ↳ Bricht mit ValueError('Externe Abhängigkeit') ab.
    return """<!doctype html>
<html lang="de"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>Betriebsvergleich · Bloom &amp; Prosper</title>
<style>
:root{--soft:#365344;color:#153c30;background:#f5f7f1;font:16px system-ui}
*{box-sizing:border-box}
body{margin:0}
main{max-width:66rem;margin:auto;padding:1.5rem clamp(.8rem,3vw,2.2rem)}
header{font-weight:700;color:#20694a;font-size:.94rem}
h2{font:700 clamp(2rem,5vw,3.3rem)/1.1 Georgia,serif;margin:1.5rem 0}
p{line-height:1.6;max-width:54rem}
.filterrow{display:grid;gap:.75rem}
label{display:grid;font-weight:600;font-size:.88rem;gap:.38rem}
select{min-width:0;display:block;width:100%;font:1rem system-ui;color:inherit;padding:.7rem;background:white;border-radius:.65rem;border:1px solid #8dafa0}
:focus-visible{outline:3px solid #006533;outline-offset:2px}
summary{font-weight:700;color:#144f3b;cursor:pointer;padding:.85rem 0}
.wide{overflow:auto;border-radius:.75rem;border:1px solid #d1ddd2}
table{width:100%;border-collapse:collapse;font-size:.92rem;background:white;white-space:nowrap;text-align:right;font-variant-numeric:tabular-nums}
th,td{padding:.67rem;border-bottom:1px solid #d1ddd2}
th:first-child{text-align:left}
thead{background:#e3efe1}
footer{border-top:1px solid #ccd8d0;padding:1.2rem 0;font-size:.9rem}
a{color:#144f3b}
@media(max-width:520px){.filterrow{display:flex;flex-direction:column}}
"""+style+"""
</style></head><body><main class="edition">
<header>Bloom &amp; Prosper · """+VERSION+""" · Simulation Lab</header>
"""+body+"""
<footer><a href="TESTING.md">Versuchsbedingungen und Grenzen</a> · <a href="FRISCHE.md">Lieferungen im Spiel</a></footer>
</main></body></html>
"""  # ↳ Ergänzt build um """


def main():  # ↳ Definiert die Funktion main
    args=ArgumentParser()  # ↳ Setzt args auf ArgumentParser()
    args.add_argument('--check',action='store_true')  # ↳ Ruft args.add_argument auf.
    a=args.parse_args()  # ↳ Setzt a auf args.parse_args()
    page=build()  # ↳ Setzt page auf build()
    if a.check:  # ↳ Prüft die Bedingung a.check
        if PAGE.read_text(encoding='utf-8')!=page:  # ↳ Prüft die Bedingung PAGE.read_text(encoding='utf-8')!=page
            raise ValueError('Betriebsvergleich weicht von den Messungen ab')  # ↳ Bricht mit ValueError('Betriebsvergleich weicht von den… ab.
    else:  # ↳ Verarbeitet den übrigen Fall.
        PAGE.write_text(page,encoding='utf-8')  # ↳ Ruft PAGE.write_text auf.
    subprocess.run(['node',str(HERE/'compare-test.cjs'),str(PAGE)],check=True)  # ↳ Ruft subprocess.run auf.


if __name__=='__main__':  # ↳ Prüft die Bedingung __name__=='__main__'
    main()  # ↳ Ruft main auf.
