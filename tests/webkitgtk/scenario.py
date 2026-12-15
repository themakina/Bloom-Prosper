"""Lokale HTML-Datei über GTK 3 und die C-Schnittstelle von WebKitGTK 4.1 prüfen."""
import os, display, sys, time, json
from ctypes import CDLL, CFUNCTYPE, c_void_p, c_char_p, c_int, c_ssize_t, c_ulong, byref
from pathlib import Path
root = Path(__file__).resolve().parents[2]
if Path(os.environ['XDG_DATA_HOME']).parent.parent != Path.cwd() or not __debug__:
    raise RuntimeError('Bitte nur über run.py mit einem isolierten Profil starten.')
display.start()
import gi
gi.require_version('Gtk', '3.0')
from gi.repository import Gtk, GLib
wk = CDLL('libwebkit2gtk-4.1.so.0')
P, S, I = (c_void_p, c_char_p, c_int)

def api(k, restype, *args):
    fn = getattr(wk, k)
    fn.restype = restype
    fn.argtypes = args
    return fn
g = Gtk.Window()
g.set_decorated(False)
g.set_default_size(1600, 1000)
view = api('webkit_web_view_new', P)()
add = api('gtk_container_add', None, P, P)
add(hash(g), view)
settings = api('webkit_web_view_get_settings', P, P)(view)
api('webkit_settings_set_hardware_acceleration_policy', None, P, I)(settings, 2)
api('webkit_settings_set_enable_write_console_messages_to_stdout', None, P, I)(settings, 1)
g.show_all()
f = root / 'Bloom-Prosper.html'
api('webkit_web_view_load_uri', None, P, S)(view, f.as_uri().encode())

def loop(sec):
    GLib.timeout_add(int(sec * 1000), Gtk.main_quit)
    Gtk.main()

def shot(name):
    win = g.get_window()
    from gi.repository import Gdk
    width, height = g.get_size()
    pixbuf = Gdk.pixbuf_get_from_window(win, 0, 0, width, height)
    pixbuf.savev(name + '.png', 'png', [], [])

def evaluate(script):
    """Asynchrone WebKit-Abfrage im GTK-Ereigniszyklus auswerten."""
    out = []

    @CFUNCTYPE(None, P, P, P)
    def reply(view, res, _):
        err = P()
        val = api('webkit_web_view_evaluate_javascript_finish', P, P, P, P)(view, res, byref(err))
        if val:
            out.append(api('jsc_value_to_string', S, P)(val).decode())
        else:
            out.append('ERROR')
    api('webkit_web_view_evaluate_javascript', None, P, S, c_ssize_t, S, S, P, P, P)(view, script.encode(), -1, None, None, None, reply, None)
    for i in range(250):
        if out:
            if out[0] == 'ERROR':
                raise ValueError(script)
            return out[0]
        loop(0.02)
    raise ValueError('timeout')

def el(a):
    return "[...document.querySelectorAll('button')].find(x=>x.offsetWidth&&!x.disabled&&x.dataset.do===%s)" % json.dumps(a)

def stats():
    return json.loads(evaluate("JSON.stringify(JSON.parse(localStorage['bloom.prosper.v1.'+localStorage['bloom.prosper.v1.active']]).state)"))

def until(cond):
    for i in range(120):
        if cond():
            return
        loop(0.1)
    raise AssertionError(evaluate('document.body.innerText.slice(0,200)'))

def visible(a):
    return evaluate('!!' + el(a)) == 'true'

def click(a):
    until(lambda: visible(a))
    pos = json.loads(evaluate("(()=>{const b=%s;b.scrollIntoView({block:'center'});let r=b.getBoundingClientRect();return JSON.stringify([Math.round(r.x+r.width/2),Math.round(r.y+r.height/2)])})()" % el(a)))
    loop(0.14)
    display.pt(*pos)
    loop(0.13)
    display.pt(*pos, 'down')
    loop(0.08)
    display.pt(*pos, 'up')
    loop(0.28)
    print('OK', a, pos, flush=True)

def drag(x, y, u, v):
    display.pt(x, y)
    loop(0.1)
    display.pt(x, y, 'down')
    loop(0.1)
    display.pt(u, v)
    loop(0.12)
    display.pt(u, v, 'up')
    loop(0.35)

def waitStat(key, n):
    until(lambda: stats()['stats'][key] == n)

def text(t):
    until(lambda: t in evaluate('document.body.innerText'))

def restart():
    s = stats()
    print('Relaunch', s['day'], s['money'], s['kitchen'])
    assert s['day'] == 2 and s['money'] == 156 and (s['kitchen'][0]['left'] == 0) and (s['tiles'][13]['plan'] == 'carrot')
    click('open:bag')
    click('open:kitchen')
    click('jar:' + str(s['kitchen'][0]['id']))
    click('open:sell')
    click('sell:sauce:1:1')
    click('close')
    until(lambda: stats()['money'] > 156)
    assert not stats()['kitchen'] and stats()['log']['sales']['sauce'] == 1
    print('FINISHED', stats()['money'])

def first():
    click('speed')
    click('speed')
    click('tool:basket')
    drag(270, 468, 348, 468)
    waitStat('harvests', 2)
    click('open:bag')
    click('open:kitchen')
    click('buy:kitchen:1')
    click('cook:sauce:1')
    text('Kocht')
    loop(2.6)
    shot('kitchencooking')
    click('close')
    click('tool:hoe')
    click('area')
    drag(270, 642, 348, 700)
    waitStat('dug', 4)
    click('tool:relocate')
    drag(260, 630, 360, 710)
    text('4 gewählt')
    drag(426, 642, 426, 642)
    until(lambda: stats()['tiles'][-4]['x'] == 426)
    click('undo')
    until(lambda: stats()['tiles'][-4]['x'] == 270)
    click('open:guide')
    click('tool:soil')
    drag(504, 584, 504, 584)
    text('Beet 14')
    click('plan:14:carrot')
    text('Jetzt säen')
    click('close')
    click('zoom:in')
    click('zoom:out')
    click('zoom:reset')
    click('open:end')
    click('finish')
    text('Tagesbilanz')
    loop(0.3)
    shot('report')
    click('close')
    click('open:saves')
    click('save')
    print('BEFORE CLOSE', stats()['money'])
    assert stats()['money'] == 156
loop(1.6)
until(lambda: evaluate('document.getElementById("loading")?.hidden') == 'true')
assert evaluate('document.fonts.status') == 'loaded'
assert stats()['schema'] == 3
stage = sys.argv[1]
display.pt(662, 771, 'enter')
loop(0.1)
if stage == 'garden':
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
    })()''')
    until(lambda: evaluate('typeof window.testPeak') == 'number')
    peak = float(evaluate('window.testPeak'))
    assert .001 < peak < 1
    print('Audio peak', peak)
    first()
elif stage == 'restart':
    restart()
elif stage == 'files':
    target = Path(os.environ['TMPDIR']) / ('test-' + str(time.monotonic_ns()) + '.json')
    events = []

    @CFUNCTYPE(I, P, S, P)
    def destination(d, name, _):
        events.append(('destination', name.decode()))
        api('webkit_download_set_destination', None, P, S)(d, target.resolve().as_uri().encode())
        return 1

    def connect(obj, signal, cb):
        api('g_signal_connect_data', c_ulong, P, S, P, P, P, I)(obj, signal.encode(), cb, None, None, 0)

    @CFUNCTYPE(None, P, P, P)
    def started(ctx, dl, _):
        events.append('download')
        connect(dl, 'decide-destination', destination)

    @CFUNCTYPE(I, P, P, P)
    def choose(w, request, _):
        events.append(('import', source.name))
        files = (S * 2)(str(source.resolve()).encode(), None)
        api('webkit_file_chooser_request_select_files', None, P, P)(request, files)
        return 1
    connect(api('webkit_web_view_get_context', P, P)(view), 'download-started', started)
    connect(view, 'run-file-chooser', choose)
    click('speed')
    click('speed')
    click('tool:basket')
    drag(972, 526, 1050, 526)
    waitStat('harvests', 2)
    click('open:bag')
    click('open:kitchen')
    click('buy:kitchen:1')
    click('cook:jam:1')
    click('close')
    click('tool:build')
    click('tool:relocate')
    drag(254, 565, 449, 597)
    text('3 gewählt')
    drag(270, 700, 270, 700)
    until(lambda: stats()['tiles'][10]['y'] == 700)
    click('open:guide')
    click('tool:soil')
    drag(504, 584, 504, 584)
    click('plan:14:carrot')
    click('close')
    click('open:saves')
    click('export')
    print('EXPORT', events, target.resolve(), flush=True)
    until(lambda: target.exists() and target.stat().st_size > 4000)
    out = json.loads(target.read_text())
    assert out['state']['money'] == 155 and out['state']['kitchen'][0]['left'] == 2
    for i, source in enumerate([root / 'tests/fixtures/0.1.0.json', target], 2):
        click('import')
        text('Auf welchen Platz')
        click('commit:' + str(i))
        until(lambda: evaluate('localStorage["bloom.prosper.v1.active"]') == str(i))
        print('IMPORTED', stats()['name'], stats()['money'], stats()['kitchen'])
        assert stats()['money'] == (283 if i == 2 else 155)
        if i == 2:
            click('open:saves')
    assert stats()['kitchen'][0]['left'] == 2 and stats()['tiles'][13]['plan'] == 'carrot'
    assert stats()['tiles'][10]['y'] == 700
    target = target.with_suffix('.png')
    click('open:settings')
    click('photo')
    click('capture')
    until(lambda: target.exists() and target.stat().st_size > 10000)
    assert target.read_bytes()[:8] == bytes.fromhex('89504e470d0a1a0a')
    print('PASS', events)
elif stage == 'layout':

    def tap(a):
        data = evaluate("(()=>{const b=[...document.querySelectorAll('button')].find(x=>x.offsetWidth&&x.dataset.do===%s);if(!b)return 'missing';b.click();return document.body.innerText.slice(0,40)})()" % json.dumps(a))
        if data in ['missing', 'ERROR']:
            raise ValueError(a + ' ' + data)

    def check():
        result = json.loads(evaluate("JSON.stringify([innerWidth,innerHeight,\n  [...document.querySelectorAll('#hud button,#panel button')].filter(a=>a.offsetWidth).filter(b=>{\n  let r=b.getBoundingClientRect();return r.left<0||r.right>innerWidth+0.25||(!b.closest('#panel')&&r.bottom>innerHeight)\n  }).map(b=>b.dataset.do),document.querySelector('.body')?.scrollWidth-document.querySelector('.body')?.clientWidth])"))
        assert result[0:2] == [w, h] and (not result[2]) and (not result[3]), result
        return result

    def pic(name):
        loop(0.23)
        shot(name)
    for w, h in [(1600, 1000), (1366, 768), (1024, 768), (844, 390), (390, 844), (320, 580)]:
        g.resize(w, h)
        loop(0.25)
        tap('tool:hand')
        print(w, 'hand', check(), flush=True)
        pic(f'hand{w}')
        for t in ['hoe', 'seed', 'build', 'relocate', 'soil']:
            if t == 'soil':
                tap('open:guide')
            tap('tool:' + t)
            print(w, t, check(), flush=True)
            if t == 'soil' and w in [1600, 390, 844] or (w == 390 and t == 'build'):
                pic(f'{t}{w}')
        tap('tool:hand')
        tap('open:guide')
        click('open:soil')
        print('soil', check())
        if w in [1600, 390]:
            pic('soilpage' + str(w))
        tap('close')
        tap('open:bag')
        click('open:kitchen')
        print('kitchen', check())
        if w in [1600, 390]:
            pic('kitchen' + str(w))
        tap('close')
else:
    raise ValueError(stage)
loop(0.45)
g.destroy()
loop(0.4)
