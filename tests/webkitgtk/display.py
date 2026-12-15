"""Kleine virtuelle Testanzeige für die GTK-3-Eingabe und Bildfreigabe."""
import socket, struct, os, time, threading

def uint(n):
    return struct.pack('I', n & 4294967295)

def string(s):
    x = s.encode() + b'\x00'
    return uint(len(x)) + x + b'\x00' * (-len(x) % 4)

def serve(c):
    """Nur die für GTK 3 benötigten Wayland-Nachrichten eines einzelnen Fensters.
 Das Bild selbst wird direkt aus dem Speicher der GTK-Zeichenfläche gelesen.
 """
    c.settimeout(45)
    services = {'wl_compositor': 4, 'wl_shm': 1, 'wl_output': 2, 'wl_seat': 5, 'xdg_wm_base': 1, 'wl_data_device_manager': 3, 'wl_subcompositor': 1}
    types = {1: 'display'}
    frames = {}
    attached = {}
    surfaces = {}
    configured = set()

    def msg(obj, opcode, *args):
        data = b''.join((uint(v) if type(v) == int else string(v) if type(v) == str else v for v in args))
        c.sendall(uint(obj) + uint(opcode + (len(data) + 8 << 16)) + data)

    def done(i):
        msg(i, 0, int(time.monotonic() * 1000.0))
        msg(1, 1, i)

    def request(id, code, p):
        typ = types.get(id, '?')
        words = struct.unpack('I' * (len(p) // 4), p)
        x = words[0] if words else None
        if typ == 'display':
            if not code:
                done(x)
            else:
                types[x] = 'registry'
                for i, (name, v) in enumerate(services.items()):
                    msg(x, 0, i + 1, name, v)
        elif typ == 'registry':
            name = list(services)[x - 1]
            ob = words[-1]
            types[ob] = name
            if name == 'wl_shm':
                msg(ob, 0, 0)
                msg(ob, 0, 1)
            if name == 'wl_output':
                msg(ob, 0, 0, 0, 510, 317, 0, 'QA', 'Virtual', 0)
                msg(ob, 1, 3, 1920, 1200, 60000)
                msg(ob, 3, 1)
                msg(ob, 2)
            if name == 'wl_seat':
                msg(ob, 0, 1)
                msg(ob, 1, 'qa')
        elif typ == 'wl_compositor':
            types[x] = 'surface' if code == 0 else 'region'
        elif typ == 'wl_seat' and code == 0:
            types[x] = 'pointer'
        elif typ == 'wl_shm':
            types[x] = 'pool'
        elif typ == 'pool' and code == 0:
            types[x] = 'buffer'
        elif typ == 'xdg_wm_base' and code == 2:
            types[x] = 'xdg_surface'
            surfaces[words[1]] = x
        elif typ == 'xdg_surface' and code == 1:
            types[x] = 'toplevel'
        elif typ == 'surface':
            if code == 1:
                attached[id] = x
            elif code == 3:
                frames.setdefault(id, []).append(x)
            elif code == 6:
                if id in surfaces and id not in configured:
                    msg(surfaces[id], 0, len(configured) + 1)
                    configured.add(id)
                    for key, t in types.items():
                        if t == 'wl_output':
                            msg(id, 0, key)
                            break
                b = attached.pop(id, None)
                if b:
                    msg(b, 0)
                if frames.get(id):
                    time.sleep(0.012)
                    for f in frames.pop(id, []):
                        done(f)
    buf = b''
    global sender, resources, views
    sender = msg
    resources = types
    views = surfaces
    while True:
        part = c.recv(65536)
        if not part:
            break
        buf += part
        while len(buf) >= 8:
            id, h = struct.unpack('II', buf[:8])
            n = h >> 16
            if len(buf) < n:
                break
            request(id, h & 65535, buf[8:n])
            buf = buf[n:]

def start():
    """Lokales Socketpaar für diesen Prozess, kein Port und keine externe Anzeige."""
    a, b = socket.socketpair()
    os.environ['WAYLAND_SOCKET'] = str(b.fileno())
    os.environ['GDK_BACKEND'] = 'wayland'
    threading.Thread(target=serve, args=(a,), daemon=True).start()
    b.detach()

def pt(x, y, action=None):
    """Koordinaten in 24.8-Festkomma, 272 entspricht der linken Maustaste."""
    pointer = next((k for k, v in resources.items() if v == 'pointer'))
    surf = next(iter(views.keys()))

    def send(op, *words):
        sender(pointer, op, *words)
    now = int(time.monotonic() * 1000) & 4294967295
    if action == 'enter':
        send(0, 397, surf, x * 256, y * 256)
    send(2, now, x * 256, y * 256)
    if action in ('down', 'up'):
        send(3, now, now, 272, int(action == 'down'))
    send(5)
