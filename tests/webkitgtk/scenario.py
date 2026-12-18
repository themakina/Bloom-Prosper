"""Lokale HTML-Datei über GTK 3 und die C-Schnittstelle von WebKitGTK 4.1 prüfen."""  # ↳ Ergänzt den aktuellen Ausdruck um """Lokale HTML-Datei über GTK 3 und…
import os, display, sys, time, json  # ↳ Bindet os, display, sys, time, json ein.
from ctypes import CDLL, CFUNCTYPE, c_void_p, c_char_p, c_int, c_ssize_t, c_ulong, byref  # ↳ Bindet ctypes import CDLL, CFUNCTYPE, c_void_p… ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
root = Path(__file__).resolve().parents[2]  # ↳ Setzt root auf Path(__file__).resolve().parents[2…
if Path(os.environ['XDG_DATA_HOME']).parent.parent != Path.cwd() or not __debug__:  # ↳ Prüft die Bedingung Path(os.environ['XDG_DATA_HOME']).parent.parent…
    raise RuntimeError('Bitte nur über run.py mit einem isolierten Profil starten.')  # ↳ Bricht mit RuntimeError('Bitte nur über run.py mit einem… ab.
display.start()  # ↳ Ruft display.start auf.
import gi  # ↳ Bindet gi ein.
gi.require_version('Gtk', '3.0')  # ↳ Ruft gi.require_version auf.
from gi.repository import Gtk, GLib  # ↳ Bindet gi.repository import Gtk, GLib ein.
wk = CDLL('libwebkit2gtk-4.1.so.0')  # ↳ Setzt wk auf CDLL('libwebkit2gtk-4.1.so.0')
P, S, I = (c_void_p, c_char_p, c_int)  # ↳ Ergänzt den aktuellen Ausdruck um P, S, I = (c_void_p, c_char_p…

def api(k, restype, *args):  # ↳ Definiert die Funktion api
    fn = getattr(wk, k)  # ↳ Setzt fn auf getattr(wk, k)
    fn.restype = restype  # ↳ Setzt fn.restype auf restype
    fn.argtypes = args  # ↳ Setzt fn.argtypes auf args
    return fn  # ↳ Liefert fn
g = Gtk.Window()  # ↳ Setzt g auf Gtk.Window()
g.set_decorated(False)  # ↳ Ruft g.set_decorated auf.
g.set_default_size(1600, 1000)  # ↳ Ruft g.set_default_size auf.
view = api('webkit_web_view_new', P)()  # ↳ Setzt view auf api('webkit_web_view_new', P)()
add = api('gtk_container_add', None, P, P)  # ↳ Setzt add auf api('gtk_container_add', None, P…
add(hash(g), view)  # ↳ Ruft add auf.
settings = api('webkit_web_view_get_settings', P, P)(view)  # ↳ Setzt settings auf api('webkit_web_view_get_settings'…
api('webkit_settings_set_hardware_acceleration_policy', None, P, I)(settings, 2)  # ↳ Ruft api auf.
api('webkit_settings_set_enable_write_console_messages_to_stdout', None, P, I)(settings, 1)  # ↳ Ruft api auf.
g.show_all()  # ↳ Ruft g.show_all auf.
f = root / 'Bloom-Prosper.html'  # ↳ Setzt f auf root / 'Bloom-Prosper.html'
api('webkit_web_view_load_uri', None, P, S)(view, f.as_uri().encode())  # ↳ Ruft api auf.

def loop(sec):  # ↳ Definiert die Funktion loop
    GLib.timeout_add(int(sec * 1000), Gtk.main_quit)  # ↳ Ruft GLib.timeout_add auf.
    Gtk.main()  # ↳ Ruft Gtk.main auf.

def shot(name):  # ↳ Definiert die Funktion shot
    win = g.get_window()  # ↳ Setzt win auf g.get_window()
    from gi.repository import Gdk  # ↳ Bindet gi.repository import Gdk ein.
    width, height = g.get_size()  # ↳ Ergänzt shot um width, height = g.get_size()
    pixbuf = Gdk.pixbuf_get_from_window(win, 0, 0, width, height)  # ↳ Setzt pixbuf auf Gdk.pixbuf_get_from_window(win…
    pixbuf.savev(name + '.png', 'png', [], [])  # ↳ Ruft pixbuf.savev auf.

def evaluate(script):  # ↳ Definiert die Funktion evaluate
    """Asynchrone WebKit-Abfrage im GTK-Ereigniszyklus auswerten."""  # ↳ Ergänzt evaluate um """Asynchrone WebKit-Abfrage im…
    out = []  # ↳ Setzt out auf []

    @CFUNCTYPE(None, P, P, P)  # ↳ Konfiguriert die folgende Deklaration mit @CFUNCTYPE(None, P, P, P)
    def reply(view, res, _):  # ↳ Definiert die Funktion reply
        err = P()  # ↳ Setzt err auf P()
        val = api('webkit_web_view_evaluate_javascript_finish', P, P, P, P)(view, res, byref(err))  # ↳ Setzt val auf api('webkit_web_view_evaluate_java…
        if val:  # ↳ Prüft die Bedingung val
            out.append(api('jsc_value_to_string', S, P)(val).decode())  # ↳ Ruft out.append auf.
        else:  # ↳ Verarbeitet den übrigen Fall.
            out.append('ERROR')  # ↳ Ruft out.append auf.
    api('webkit_web_view_evaluate_javascript', None, P, S, c_ssize_t, S, S, P, P, P)(view, script.encode(), -1, None, None, None, reply, None)  # ↳ Ruft api auf.
    for i in range(250):  # ↳ Steuert die Schleife mit i in range(250)
        if out:  # ↳ Prüft die Bedingung out
            if out[0] == 'ERROR':  # ↳ Prüft die Bedingung out[0] == 'ERROR'
                raise ValueError(script)  # ↳ Bricht mit ValueError(script) ab.
            return out[0]  # ↳ Liefert out[0]
        loop(0.02)  # ↳ Ruft loop auf.
    raise ValueError('timeout')  # ↳ Bricht mit ValueError('timeout') ab.

def el(a):  # ↳ Definiert die Funktion el
    return "[...document.querySelectorAll('button')].find(x=>x.offsetWidth&&!x.disabled&&x.dataset.do===%s)" % json.dumps(a)  # ↳ Liefert "[...document.querySelectorAll('button')].find(x…

def stats():  # ↳ Definiert die Funktion stats
    return json.loads(evaluate("JSON.stringify(JSON.parse(localStorage['bloom.prosper.v1.'+localStorage['bloom.prosper.v1.active']]).state)"))  # ↳ Liefert json.loads(evaluate("JSON.stringify(JSON.parse(l…

def until(cond):  # ↳ Definiert die Funktion until
    for i in range(120):  # ↳ Steuert die Schleife mit i in range(120)
        if cond():  # ↳ Prüft die Bedingung cond()
            return  # ↳ Beendet den Aufruf.
        loop(0.1)  # ↳ Ruft loop auf.
    raise AssertionError(evaluate('document.body.innerText.slice(0,200)'))  # ↳ Bricht mit AssertionError(evaluate('document.body.innerText… ab.

def visible(a):  # ↳ Definiert die Funktion visible
    return evaluate('!!' + el(a)) == 'true'  # ↳ Liefert evaluate('!!' + el(a)) == 'true'

def click(a):  # ↳ Definiert die Funktion click
    until(lambda: visible(a))  # ↳ Ruft until auf.
    pos = json.loads(evaluate("(()=>{const b=%s;b.scrollIntoView({block:'center'});let r=b.getBoundingClientRect();return JSON.stringify([Math.round(r.x+r.width/2),Math.round(r.y+r.height/2)])})()" % el(a)))  # ↳ Setzt pos auf json.loads(evaluate("(()=>{const…
    loop(0.14)  # ↳ Ruft loop auf.
    display.pt(*pos)  # ↳ Ruft display.pt auf.
    loop(0.13)  # ↳ Ruft loop auf.
    display.pt(*pos, 'down')  # ↳ Ruft display.pt auf.
    loop(0.08)  # ↳ Ruft loop auf.
    display.pt(*pos, 'up')  # ↳ Ruft display.pt auf.
    loop(0.28)  # ↳ Ruft loop auf.
    print('OK', a, pos, flush=True)  # ↳ Gibt 'OK', a, pos, flush=True aus.

def drag(x, y, u, v):  # ↳ Definiert die Funktion drag
    display.pt(x, y)  # ↳ Ruft display.pt auf.
    loop(0.1)  # ↳ Ruft loop auf.
    display.pt(x, y, 'down')  # ↳ Ruft display.pt auf.
    loop(0.1)  # ↳ Ruft loop auf.
    display.pt(u, v)  # ↳ Ruft display.pt auf.
    loop(0.12)  # ↳ Ruft loop auf.
    display.pt(u, v, 'up')  # ↳ Ruft display.pt auf.
    loop(0.35)  # ↳ Ruft loop auf.

def waitStat(key, n):  # ↳ Definiert die Funktion waitStat
    until(lambda: stats()['stats'][key] == n)  # ↳ Ruft until auf.

def text(t):  # ↳ Definiert die Funktion text
    until(lambda: t in evaluate('document.body.innerText'))  # ↳ Ruft until auf.

def restart():  # ↳ Definiert die Funktion restart
    s = stats()  # ↳ Setzt s auf stats()
    print('Relaunch', s['day'], s['money'], s['kitchen'])  # ↳ Gibt 'Relaunch', s['day'], s['money'], s['kitchen'] aus.
    assert s['day'] == 2 and s['money'] == 156 and (s['kitchen'][0]['left'] == 0) and (s['tiles'][13]['plan'] == 'carrot')  # ↳ Prüft die Voraussetzung s['kitchen'][0]['left'] == 0) and…
    click('open:bag')  # ↳ Ruft click auf.
    click('open:kitchen')  # ↳ Ruft click auf.
    click('jar:' + str(s['kitchen'][0]['id']))  # ↳ Ruft click auf.
    click('open:sell')  # ↳ Ruft click auf.
    click('sell:sauce:1:1')  # ↳ Ruft click auf.
    click('close')  # ↳ Ruft click auf.
    until(lambda: stats()['money'] > 156)  # ↳ Ruft until auf.
    assert not stats()['kitchen'] and stats()['log']['sales']['sauce'] == 1  # ↳ Prüft die Voraussetzung )['kitchen'] and…
    print('FINISHED', stats()['money'])  # ↳ Gibt 'FINISHED', stats()['money'] aus.

def first():  # ↳ Definiert die Funktion first
    click('speed')  # ↳ Ruft click auf.
    click('speed')  # ↳ Ruft click auf.
    click('tool:basket')  # ↳ Ruft click auf.
    drag(270, 468, 348, 468)  # ↳ Ruft drag auf.
    waitStat('harvests', 2)  # ↳ Ruft waitStat auf.
    click('open:bag')  # ↳ Ruft click auf.
    click('open:kitchen')  # ↳ Ruft click auf.
    click('buy:kitchen:1')  # ↳ Ruft click auf.
    click('cook:sauce:1')  # ↳ Ruft click auf.
    text('Kocht')  # ↳ Ruft text auf.
    loop(2.6)  # ↳ Ruft loop auf.
    shot('kitchencooking')  # ↳ Ruft shot auf.
    click('close')  # ↳ Ruft click auf.
    click('tool:hoe')  # ↳ Ruft click auf.
    click('area')  # ↳ Ruft click auf.
    drag(270, 642, 348, 700)  # ↳ Ruft drag auf.
    waitStat('dug', 4)  # ↳ Ruft waitStat auf.
    click('tool:relocate')  # ↳ Ruft click auf.
    drag(260, 630, 360, 710)  # ↳ Ruft drag auf.
    text('4 gewählt')  # ↳ Ruft text auf.
    drag(426, 642, 426, 642)  # ↳ Ruft drag auf.
    until(lambda: stats()['tiles'][-4]['x'] == 426)  # ↳ Ruft until auf.
    click('undo')  # ↳ Ruft click auf.
    until(lambda: stats()['tiles'][-4]['x'] == 270)  # ↳ Ruft until auf.
    click('open:guide')  # ↳ Ruft click auf.
    click('tool:soil')  # ↳ Ruft click auf.
    drag(504, 584, 504, 584)  # ↳ Ruft drag auf.
    text('Beet 14')  # ↳ Ruft text auf.
    click('plan:14:carrot')  # ↳ Ruft click auf.
    text('Jetzt säen')  # ↳ Ruft text auf.
    click('close')  # ↳ Ruft click auf.
    click('zoom:in')  # ↳ Ruft click auf.
    click('zoom:out')  # ↳ Ruft click auf.
    click('zoom:reset')  # ↳ Ruft click auf.
    click('open:end')  # ↳ Ruft click auf.
    click('finish')  # ↳ Ruft click auf.
    text('Tagesbilanz')  # ↳ Ruft text auf.
    loop(0.3)  # ↳ Ruft loop auf.
    shot('report')  # ↳ Ruft shot auf.
    click('close')  # ↳ Ruft click auf.
    click('open:saves')  # ↳ Ruft click auf.
    click('save')  # ↳ Ruft click auf.
    print('BEFORE CLOSE', stats()['money'])  # ↳ Gibt 'BEFORE CLOSE', stats()['money'] aus.
    assert stats()['money'] == 156  # ↳ Prüft die Voraussetzung )['money'] == 156
loop(1.6)  # ↳ Ruft loop auf.
until(lambda: evaluate('document.getElementById("loading")?.hidden') == 'true')  # ↳ Ruft until auf.
assert evaluate('document.fonts.status') == 'loaded'  # ↳ Prüft die Voraussetzung 'document.fonts.status') == 'loaded'
assert stats()['schema'] == 3  # ↳ Prüft die Voraussetzung )['schema'] == 3
stage = sys.argv[1]  # ↳ Setzt stage auf sys.argv[1]
display.pt(662, 771, 'enter')  # ↳ Ruft display.pt auf.
loop(0.1)  # ↳ Ruft loop auf.
if stage == 'garden':  # ↳ Prüft die Bedingung stage == 'garden'
    # Originale Klangfunktionen mit Web Audio in einen Testpuffer rendern.
    evaluate('''(()=>{
      const sound=new modules.audio.Sound()
      const a=sound.a=new OfflineAudioContext(1,44100,44100)
      sound.cue('day')
      sound.music(true,0)
      a.startRendering().then(buf=>{
        const values=buf.getChannelData(0)
        window.testPeak=values.reduce((p,n)=>Math.max(p,Math.abs(n)),0)
      })
      return true
    })()''')  # ↳ Ergänzt first um })()''')
    until(lambda: evaluate('typeof window.testPeak') == 'number')  # ↳ Ruft until auf.
    peak = float(evaluate('window.testPeak'))  # ↳ Setzt peak auf float(evaluate('window.testPeak'))
    assert .001 < peak < 1  # ↳ Prüft die Voraussetzung .001 < peak < 1
    print('Audio peak', peak)  # ↳ Gibt 'Audio peak', peak aus.
    first()  # ↳ Ruft first auf.
elif stage == 'restart':  # ↳ Prüft die Bedingung stage == 'restart'
    restart()  # ↳ Ruft restart auf.
elif stage == 'files':  # ↳ Prüft die Bedingung stage == 'files'
    target = Path(os.environ['TMPDIR']) / ('test-' + str(time.monotonic_ns()) + '.json')  # ↳ Setzt target auf Path(os.environ['TMPDIR']) /…
    events = []  # ↳ Setzt events auf []

    @CFUNCTYPE(I, P, S, P)  # ↳ Konfiguriert die folgende Deklaration mit @CFUNCTYPE(I, P, S, P)
    def destination(d, name, _):  # ↳ Definiert die Funktion destination
        events.append(('destination', name.decode()))  # ↳ Ruft events.append auf.
        api('webkit_download_set_destination', None, P, S)(d, target.resolve().as_uri().encode())  # ↳ Ruft api auf.
        return 1  # ↳ Liefert 1

    def connect(obj, signal, cb):  # ↳ Definiert die Funktion connect
        api('g_signal_connect_data', c_ulong, P, S, P, P, P, I)(obj, signal.encode(), cb, None, None, 0)  # ↳ Ruft api auf.

    @CFUNCTYPE(None, P, P, P)  # ↳ Konfiguriert die folgende Deklaration mit @CFUNCTYPE(None, P, P, P)
    def started(ctx, dl, _):  # ↳ Definiert die Funktion started
        events.append('download')  # ↳ Ruft events.append auf.
        connect(dl, 'decide-destination', destination)  # ↳ Ruft connect auf.

    @CFUNCTYPE(I, P, P, P)  # ↳ Konfiguriert die folgende Deklaration mit @CFUNCTYPE(I, P, P, P)
    def choose(w, request, _):  # ↳ Definiert die Funktion choose
        events.append(('import', source.name))  # ↳ Ruft events.append auf.
        files = (S * 2)(str(source.resolve()).encode(), None)  # ↳ Setzt files auf (S *…
        api('webkit_file_chooser_request_select_files', None, P, P)(request, files)  # ↳ Ruft api auf.
        return 1  # ↳ Liefert 1
    connect(api('webkit_web_view_get_context', P, P)(view), 'download-started', started)  # ↳ Ruft connect auf.
    connect(view, 'run-file-chooser', choose)  # ↳ Ruft connect auf.
    click('speed')  # ↳ Ruft click auf.
    click('speed')  # ↳ Ruft click auf.
    click('tool:basket')  # ↳ Ruft click auf.
    drag(972, 526, 1050, 526)  # ↳ Ruft drag auf.
    waitStat('harvests', 2)  # ↳ Ruft waitStat auf.
    click('open:bag')  # ↳ Ruft click auf.
    click('open:kitchen')  # ↳ Ruft click auf.
    click('buy:kitchen:1')  # ↳ Ruft click auf.
    click('cook:jam:1')  # ↳ Ruft click auf.
    click('close')  # ↳ Ruft click auf.
    click('tool:build')  # ↳ Ruft click auf.
    click('tool:relocate')  # ↳ Ruft click auf.
    drag(254, 565, 449, 597)  # ↳ Ruft drag auf.
    text('3 gewählt')  # ↳ Ruft text auf.
    drag(270, 700, 270, 700)  # ↳ Ruft drag auf.
    until(lambda: stats()['tiles'][10]['y'] == 700)  # ↳ Ruft until auf.
    click('open:guide')  # ↳ Ruft click auf.
    click('tool:soil')  # ↳ Ruft click auf.
    drag(504, 584, 504, 584)  # ↳ Ruft drag auf.
    click('plan:14:carrot')  # ↳ Ruft click auf.
    click('close')  # ↳ Ruft click auf.
    click('open:saves')  # ↳ Ruft click auf.
    click('export')  # ↳ Ruft click auf.
    print('EXPORT', events, target.resolve(), flush=True)  # ↳ Gibt 'EXPORT', events, target.resolve(), flush=True aus.
    until(lambda: target.exists() and target.stat().st_size > 4000)  # ↳ Ruft until auf.
    out = json.loads(target.read_text())  # ↳ Setzt out auf json.loads(target.read_text())
    assert out['state']['money'] == 155 and out['state']['kitchen'][0]['left'] == 2  # ↳ Prüft die Voraussetzung out['state']['money'] == 155 and…
    for i, source in enumerate([root / 'tests/fixtures/0.1.0.json', target], 2):  # ↳ Steuert die Schleife mit i, source in enumerate([root /…
        click('import')  # ↳ Ruft click auf.
        text('Auf welchen Platz')  # ↳ Ruft text auf.
        click('commit:' + str(i))  # ↳ Ruft click auf.
        until(lambda: evaluate('localStorage["bloom.prosper.v1.active"]') == str(i))  # ↳ Ruft until auf.
        print('IMPORTED', stats()['name'], stats()['money'], stats()['kitchen'])  # ↳ Gibt 'IMPORTED', stats()['name'], stats()['money']… aus.
        assert stats()['money'] == (283 if i == 2 else 155)  # ↳ Prüft die Voraussetzung )['money'] == (283 if i == 2 else 155)
        if i == 2:  # ↳ Prüft die Bedingung i == 2
            click('open:saves')  # ↳ Ruft click auf.
    assert stats()['kitchen'][0]['left'] == 2 and stats()['tiles'][13]['plan'] == 'carrot'  # ↳ Prüft die Voraussetzung )['kitchen'][0]['left'] == 2 and…
    assert stats()['tiles'][10]['y'] == 700  # ↳ Prüft die Voraussetzung )['tiles'][10]['y'] == 700
    target = target.with_suffix('.png')  # ↳ Setzt target auf target.with_suffix('.png')
    click('open:settings')  # ↳ Ruft click auf.
    click('photo')  # ↳ Ruft click auf.
    click('capture')  # ↳ Ruft click auf.
    until(lambda: target.exists() and target.stat().st_size > 10000)  # ↳ Ruft until auf.
    assert target.read_bytes()[:8] == bytes.fromhex('89504e470d0a1a0a')  # ↳ Prüft die Voraussetzung )[:8] == bytes.fromhex('89504e470d0a1a0a')
    print('PASS', events)  # ↳ Gibt 'PASS', events aus.
elif stage == 'layout':  # ↳ Prüft die Bedingung stage == 'layout'

    def tap(a):  # ↳ Definiert die Funktion tap
        data = evaluate("(()=>{const b=[...document.querySelectorAll('button')].find(x=>x.offsetWidth&&x.dataset.do===%s);if(!b)return 'missing';b.click();return document.body.innerText.slice(0,40)})()" % json.dumps(a))  # ↳ Setzt data auf evaluate("(()=>{const…
        if data in ['missing', 'ERROR']:  # ↳ Prüft die Bedingung data in ['missing', 'ERROR']
            raise ValueError(a + ' ' + data)  # ↳ Bricht mit ValueError(a + ' ' + data) ab.

    def check():  # ↳ Definiert die Funktion check
        result = json.loads(evaluate("JSON.stringify([innerWidth,innerHeight,\n  [...document.querySelectorAll('#hud button,#panel button')].filter(a=>a.offsetWidth).filter(b=>{\n  let r=b.getBoundingClientRect();return r.left<0||r.right>innerWidth+0.25||(!b.closest('#panel')&&r.bottom>innerHeight)\n  }).map(b=>b.dataset.do),document.querySelector('.body')?.scrollWidth-document.querySelector('.body')?.clientWidth])"))  # ↳ Setzt result auf json.loads(evaluate("JSON.stringif…
        assert result[0:2] == [w, h] and (not result[2]) and (not result[3]), result  # ↳ Prüft die Voraussetzung not result[2]) and (not result[3]), result
        return result  # ↳ Liefert result

    def pic(name):  # ↳ Definiert die Funktion pic
        loop(0.23)  # ↳ Ruft loop auf.
        shot(name)  # ↳ Ruft shot auf.
    for w, h in [(1600, 1000), (1366, 768), (1024, 768), (844, 390), (390, 844), (320, 580)]:  # ↳ Steuert die Schleife mit w, h in [(1600, 1000), (1366, 768), (1024…
        g.resize(w, h)  # ↳ Ruft g.resize auf.
        loop(0.25)  # ↳ Ruft loop auf.
        tap('tool:hand')  # ↳ Ruft tap auf.
        print(w, 'hand', check(), flush=True)  # ↳ Gibt w, 'hand', check(), flush=True aus.
        pic(f'hand{w}')  # ↳ Ruft pic auf.
        for t in ['hoe', 'seed', 'build', 'relocate', 'soil']:  # ↳ Steuert die Schleife mit t in ['hoe', 'seed', 'build', 'relocate'…
            if t == 'soil':  # ↳ Prüft die Bedingung t == 'soil'
                tap('open:guide')  # ↳ Ruft tap auf.
            tap('tool:' + t)  # ↳ Ruft tap auf.
            print(w, t, check(), flush=True)  # ↳ Gibt w, t, check(), flush=True aus.
            if t == 'soil' and w in [1600, 390, 844] or (w == 390 and t == 'build'):  # ↳ Prüft die Bedingung t == 'soil' and w in [1600, 390, 844] or (w ==…
                pic(f'{t}{w}')  # ↳ Ruft pic auf.
        tap('tool:hand')  # ↳ Ruft tap auf.
        tap('open:guide')  # ↳ Ruft tap auf.
        click('open:soil')  # ↳ Ruft click auf.
        print('soil', check())  # ↳ Gibt 'soil', check( aus.
        if w in [1600, 390]:  # ↳ Prüft die Bedingung w in [1600, 390]
            pic('soilpage' + str(w))  # ↳ Ruft pic auf.
        tap('close')  # ↳ Ruft tap auf.
        tap('open:bag')  # ↳ Ruft tap auf.
        click('open:kitchen')  # ↳ Ruft click auf.
        print('kitchen', check())  # ↳ Gibt 'kitchen', check( aus.
        if w in [1600, 390]:  # ↳ Prüft die Bedingung w in [1600, 390]
            pic('kitchen' + str(w))  # ↳ Ruft pic auf.
        tap('close')  # ↳ Ruft tap auf.
else:  # ↳ Verarbeitet den übrigen Fall.
    raise ValueError(stage)  # ↳ Bricht mit ValueError(stage) ab.
loop(0.45)  # ↳ Ruft loop auf.
g.destroy()  # ↳ Ruft g.destroy auf.
loop(0.4)  # ↳ Ruft loop auf.
