"""Kleine virtuelle Testanzeige für die GTK-3-Eingabe und Bildfreigabe."""  # ↳ Ergänzt den aktuellen Ausdruck um """Kleine virtuelle Testanzeige für…
import socket, struct, os, time, threading  # ↳ Bindet socket, struct, os, time, threading ein.

def uint(n):  # ↳ Definiert die Funktion uint
    return struct.pack('I', n & 4294967295)  # ↳ Liefert struct.pack('I', n & 4294967295)

def string(s):  # ↳ Definiert die Funktion string
    x = s.encode() + b'\x00'  # ↳ Setzt x auf s.encode() + b'\x00'
    return uint(len(x)) + x + b'\x00' * (-len(x) % 4)  # ↳ Liefert uint(len(x)) + x + b'\x00' * (-len(x) % 4)

def serve(c):  # ↳ Definiert die Funktion serve
    """Nur die für GTK 3 benötigten Wayland-Nachrichten eines einzelnen Fensters.
 Das Bild selbst wird direkt aus dem Speicher der GTK-Zeichenfläche gelesen.
 """  # ↳ Ergänzt serve um """
    c.settimeout(45)  # ↳ Ruft c.settimeout auf.
    services = {'wl_compositor': 4, 'wl_shm': 1, 'wl_output': 2, 'wl_seat': 5, 'xdg_wm_base': 1, 'wl_data_device_manager': 3, 'wl_subcompositor': 1}  # ↳ Setzt services auf {'wl_compositor': 4, 'wl_shm': 1…
    types = {1: 'display'}  # ↳ Setzt types auf {1: 'display'}
    frames = {}  # ↳ Setzt frames auf {}
    attached = {}  # ↳ Setzt attached auf {}
    surfaces = {}  # ↳ Setzt surfaces auf {}
    configured = set()  # ↳ Setzt configured auf set()

    def msg(obj, opcode, *args):  # ↳ Definiert die Funktion msg
        data = b''.join((uint(v) if type(v) == int else string(v) if type(v) == str else v for v in args))  # ↳ Setzt data auf b''.join((uint(v) if type(v) ==…
        c.sendall(uint(obj) + uint(opcode + (len(data) + 8 << 16)) + data)  # ↳ Ruft c.sendall auf.

    def done(i):  # ↳ Definiert die Funktion done
        msg(i, 0, int(time.monotonic() * 1000.0))  # ↳ Ruft msg auf.
        msg(1, 1, i)  # ↳ Ruft msg auf.

    def request(id, code, p):  # ↳ Definiert die Funktion request
        typ = types.get(id, '?')  # ↳ Setzt typ auf types.get(id, '?')
        words = struct.unpack('I' * (len(p) // 4), p)  # ↳ Setzt words auf struct.unpack('I' * (len(p) //…
        x = words[0] if words else None  # ↳ Setzt x auf words[0] if words else None
        if typ == 'display':  # ↳ Prüft die Bedingung typ == 'display'
            if not code:  # ↳ Prüft die Bedingung not code
                done(x)  # ↳ Ruft done auf.
            else:  # ↳ Verarbeitet den übrigen Fall.
                types[x] = 'registry'  # ↳ Setzt types[x] auf 'registry'
                for i, (name, v) in enumerate(services.items()):  # ↳ Steuert die Schleife mit i, (name, v) in enumerate(services.items())
                    msg(x, 0, i + 1, name, v)  # ↳ Ruft msg auf.
        elif typ == 'registry':  # ↳ Prüft die Bedingung typ == 'registry'
            name = list(services)[x - 1]  # ↳ Setzt name auf list(services)[x - 1]
            ob = words[-1]  # ↳ Setzt ob auf words[-1]
            types[ob] = name  # ↳ Setzt types[ob] auf name
            if name == 'wl_shm':  # ↳ Prüft die Bedingung name == 'wl_shm'
                msg(ob, 0, 0)  # ↳ Ruft msg auf.
                msg(ob, 0, 1)  # ↳ Ruft msg auf.
            if name == 'wl_output':  # ↳ Prüft die Bedingung name == 'wl_output'
                msg(ob, 0, 0, 0, 510, 317, 0, 'QA', 'Virtual', 0)  # ↳ Ruft msg auf.
                msg(ob, 1, 3, 1920, 1200, 60000)  # ↳ Ruft msg auf.
                msg(ob, 3, 1)  # ↳ Ruft msg auf.
                msg(ob, 2)  # ↳ Ruft msg auf.
            if name == 'wl_seat':  # ↳ Prüft die Bedingung name == 'wl_seat'
                msg(ob, 0, 1)  # ↳ Ruft msg auf.
                msg(ob, 1, 'qa')  # ↳ Ruft msg auf.
        elif typ == 'wl_compositor':  # ↳ Prüft die Bedingung typ == 'wl_compositor'
            types[x] = 'surface' if code == 0 else 'region'  # ↳ Setzt types[x] auf 'surface' if code == 0 else…
        elif typ == 'wl_seat' and code == 0:  # ↳ Prüft die Bedingung typ == 'wl_seat' and code == 0
            types[x] = 'pointer'  # ↳ Setzt types[x] auf 'pointer'
        elif typ == 'wl_shm':  # ↳ Prüft die Bedingung typ == 'wl_shm'
            types[x] = 'pool'  # ↳ Setzt types[x] auf 'pool'
        elif typ == 'pool' and code == 0:  # ↳ Prüft die Bedingung typ == 'pool' and code == 0
            types[x] = 'buffer'  # ↳ Setzt types[x] auf 'buffer'
        elif typ == 'xdg_wm_base' and code == 2:  # ↳ Prüft die Bedingung typ == 'xdg_wm_base' and code == 2
            types[x] = 'xdg_surface'  # ↳ Setzt types[x] auf 'xdg_surface'
            surfaces[words[1]] = x  # ↳ Ergänzt request um surfaces[words[1]] = x
        elif typ == 'xdg_surface' and code == 1:  # ↳ Prüft die Bedingung typ == 'xdg_surface' and code == 1
            types[x] = 'toplevel'  # ↳ Setzt types[x] auf 'toplevel'
        elif typ == 'surface':  # ↳ Prüft die Bedingung typ == 'surface'
            if code == 1:  # ↳ Prüft die Bedingung code == 1
                attached[id] = x  # ↳ Setzt attached[id] auf x
            elif code == 3:  # ↳ Prüft die Bedingung code == 3
                frames.setdefault(id, []).append(x)  # ↳ Ruft frames.setdefault auf.
            elif code == 6:  # ↳ Prüft die Bedingung code == 6
                if id in surfaces and id not in configured:  # ↳ Prüft die Bedingung id in surfaces and id not in configured
                    msg(surfaces[id], 0, len(configured) + 1)  # ↳ Ruft msg auf.
                    configured.add(id)  # ↳ Ruft configured.add auf.
                    for key, t in types.items():  # ↳ Steuert die Schleife mit key, t in types.items()
                        if t == 'wl_output':  # ↳ Prüft die Bedingung t == 'wl_output'
                            msg(id, 0, key)  # ↳ Ruft msg auf.
                            break  # ↳ Beendet die Schleife oder Fallunterscheidung.
                b = attached.pop(id, None)  # ↳ Setzt b auf attached.pop(id, None)
                if b:  # ↳ Prüft die Bedingung b
                    msg(b, 0)  # ↳ Ruft msg auf.
                if frames.get(id):  # ↳ Prüft die Bedingung frames.get(id)
                    time.sleep(0.012)  # ↳ Ruft time.sleep auf.
                    for f in frames.pop(id, []):  # ↳ Steuert die Schleife mit f in frames.pop(id, [])
                        done(f)  # ↳ Ruft done auf.
    buf = b''  # ↳ Setzt buf auf b''
    global sender, resources, views  # ↳ Ergänzt request um global sender, resources, views
    sender = msg  # ↳ Setzt sender auf msg
    resources = types  # ↳ Setzt resources auf types
    views = surfaces  # ↳ Setzt views auf surfaces
    while True:  # ↳ Steuert die Schleife mit True
        part = c.recv(65536)  # ↳ Setzt part auf c.recv(65536)
        if not part:  # ↳ Prüft die Bedingung not part
            break  # ↳ Beendet die Schleife oder Fallunterscheidung.
        buf += part  # ↳ Aktualisiert buf über += mit part
        while len(buf) >= 8:  # ↳ Steuert die Schleife mit len(buf) >= 8
            id, h = struct.unpack('II', buf[:8])  # ↳ Ergänzt request um id, h = struct.unpack('II', buf[:8])
            n = h >> 16  # ↳ Setzt n auf h >> 16
            if len(buf) < n:  # ↳ Prüft die Bedingung len(buf) < n
                break  # ↳ Beendet die Schleife oder Fallunterscheidung.
            request(id, h & 65535, buf[8:n])  # ↳ Ruft request auf.
            buf = buf[n:]  # ↳ Setzt buf auf buf[n:]

def start():  # ↳ Definiert die Funktion start
    """Lokales Socketpaar für diesen Prozess, kein Port und keine externe Anzeige."""  # ↳ Ergänzt start um """Lokales Socketpaar für diesen…
    a, b = socket.socketpair()  # ↳ Ergänzt start um a, b = socket.socketpair()
    os.environ['WAYLAND_SOCKET'] = str(b.fileno())  # ↳ Setzt os.environ['WAYLAND_SOCKET'] auf str(b.fileno())
    os.environ['GDK_BACKEND'] = 'wayland'  # ↳ Setzt os.environ['GDK_BACKEND'] auf 'wayland'
    threading.Thread(target=serve, args=(a,), daemon=True).start()  # ↳ Ruft threading.Thread auf.
    b.detach()  # ↳ Ruft b.detach auf.

def pt(x, y, action=None):  # ↳ Definiert die Funktion pt
    """Koordinaten in 24.8-Festkomma, 272 entspricht der linken Maustaste."""  # ↳ Ergänzt pt um """Koordinaten in 24.8-Festkomma…
    pointer = next((k for k, v in resources.items() if v == 'pointer'))  # ↳ Setzt pointer auf next((k for k, v in…
    surf = next(iter(views.keys()))  # ↳ Setzt surf auf next(iter(views.keys()))

    def send(op, *words):  # ↳ Definiert die Funktion send
        sender(pointer, op, *words)  # ↳ Ruft sender auf.
    now = int(time.monotonic() * 1000) & 4294967295  # ↳ Setzt now auf int(time.monotonic() * 1000) &…
    if action == 'enter':  # ↳ Prüft die Bedingung action == 'enter'
        send(0, 397, surf, x * 256, y * 256)  # ↳ Ruft send auf.
    send(2, now, x * 256, y * 256)  # ↳ Ruft send auf.
    if action in ('down', 'up'):  # ↳ Prüft die Bedingung action in ('down', 'up')
        send(3, now, now, 272, int(action == 'down'))  # ↳ Ruft send auf.
    send(5)  # ↳ Ruft send auf.
