"""Blender 5.3.1. Bearbeitbare Pflanzenformen und die Formbibliothek des Spiels erzeugen.

Für eine isolierte Probe einen neuen Ordner angeben:
blender --background --factory-startup --python-exit-code 1 --python native/Tools/Blender/pflanzen.py -- --ausgabe ../Formprobe

Ohne Ziel wird wie bisher die Bibliothek im Projekt geschrieben. Eine bestehende
Vorlage wird dort nur mit --save-cages ersetzt. Die Früchte wachsen entlang der
Z-Achse. Bei Blättern verläuft die Breite entlang X, der Stiel entlang Y und
die Faltung entlang Z. Das Spiel biegt die Blätter um ihr jeweiliges Gelenk.
"""  # ↳ Beschreibt die getrennte Probe und den bisherigen Projektaufruf.
from argparse import ArgumentParser  # ↳ Erkennt Tippfehler im Ausgabeparameter vor dem Schreiben.
from io import BytesIO  # ↳ Bindet io import BytesIO ein.
from math import atan2, cos, sin, tau, pi, sqrt  # ↳ Bindet math import atan2, cos, sin, tau, pi, sqrt ein.
from pathlib import Path  # ↳ Bindet pathlib import Path ein.
from struct import pack  # ↳ Bindet struct import pack ein.
import sys  # ↳ Bindet sys ein.

import bpy  # ↳ Bindet bpy ein.
import bmesh  # ↳ Bindet bmesh ein.

HERE = Path(__file__).resolve().parent  # ↳ Setzt HERE auf Path(__file__).resolve().parent
parser = ArgumentParser(allow_abbrev=False)  # ↳ Wertet nur die Skriptargumente hinter dem Blender-Trenner aus.
parser.add_argument('--ausgabe', type=Path, help='Beide Dateien in einem neuen Ordner erzeugen.')  # ↳ Legt ein gemeinsames Ziel für die Probe fest.
parser.add_argument('--save-cages', action='store_true', help='Vorhandene Projektvorlage ersetzen.')  # ↳ Erhält die bisherige ausdrückliche Freigabe.
args = parser.parse_args(sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else [])  # ↳ Lässt die Optionen des Blender-Prozesses unberührt.
bpy.ops.wm.read_factory_settings(use_empty=True)  # ↳ Ruft bpy.ops.wm.read_factory_settings auf.
context = bpy.context  # ↳ Setzt context auf bpy.context
scene = context.scene  # ↳ Setzt scene auf context.scene
scene.name = "Bloom & Prosper · Kulturformen"  # ↳ Setzt scene.name auf "Bloom & Prosper · Kulturformen"
scene.render.engine = 'CYCLES'  # ↳ Setzt scene.render.engine auf 'CYCLES'
scene.render.resolution_x = 1920  # ↳ Setzt scene.render.resolution_x auf 1920
scene.render.resolution_y = 1080  # ↳ Setzt scene.render.resolution_y auf 1080
result = BytesIO()  # ↳ Setzt result auf BytesIO()
result.write(b'BPBOT01\0')  # ↳ Ruft result.write auf.
specimens = []  # ↳ Setzt specimens auf []


def cage(name, points, faces, colour, row, column):  # ↳ Definiert die Funktion cage
    mesh = bpy.data.meshes.new(name)  # ↳ Setzt mesh auf bpy.data.meshes.new(name)
    mesh.from_pydata(points, [], faces)  # ↳ Ruft mesh.from_pydata auf.
    mesh.validate(verbose=True)  # ↳ Ruft mesh.validate auf.
    mesh.update()  # ↳ Ruft mesh.update auf.
    obj = bpy.data.objects.new(name, mesh)  # ↳ Setzt obj auf bpy.data.objects.new(name, mesh)
    scene.collection.objects.link(obj)  # ↳ Ruft scene.collection.objects.link auf.
    obj.location = ((column - 1.5) * 2.85, row * 2.8, 0)  # ↳ Setzt obj.location auf ((column - 1.5) * 2.85, row *…
    mat = bpy.data.materials.new(name)  # ↳ Setzt mat auf bpy.data.materials.new(name)
    mat.diffuse_color = (*colour, 1)  # ↳ Setzt mat.diffuse_color auf (*colour, 1)
    mat.roughness = .41 if row < 2 else .65  # ↳ Setzt mat.roughness auf .41 if row < 2 else .65
    mesh.materials.append(mat)  # ↳ Ruft mesh.materials.append auf.
    for poly in mesh.polygons:  # ↳ Steuert die Schleife mit poly in mesh.polygons
        poly.use_smooth = True  # ↳ Setzt poly.use_smooth auf True
    specimens.append(obj)  # ↳ Ruft specimens.append auf.
    return obj  # ↳ Liefert obj


def write_mesh(rows, cols, vertices, triangles, lod):  # ↳ Definiert die Funktion write_mesh
    assert 8 < len(vertices) < 65536  # ↳ Prüft die Voraussetzung vertices) < 65536
    assert 0 < len(lod) < len(triangles)  # ↳ Prüft die Voraussetzung lod) < len(triangles)
    result.write(pack('<5H', rows, cols, len(vertices), len(triangles), len(lod)))  # ↳ Ruft result.write auf.
    for point in vertices:  # ↳ Steuert die Schleife mit point in vertices
        result.write(pack('<8f', *point))  # ↳ Ruft result.write auf.
    for group in (triangles, lod):  # ↳ Steuert die Schleife mit group in (triangles, lod)
        for face in group:  # ↳ Steuert die Schleife mit face in group
            assert len(set(face)) == 3 and all(0 <= i < len(vertices) for i in face)  # ↳ Prüft die Voraussetzung set(face)) == 3 and all(0 <= i < len(vertices)…
            result.write(pack('<3H', *face))  # ↳ Ruft result.write auf.


def fruit(number, pumpkin):  # ↳ Definiert die Funktion fruit
    # The uneven rib shoulders converge at a recessed stalk and at the
    # blossom scar. Pear and oxheart fruit narrow towards opposite poles.
    ribs = 9 + number if pumpkin else (6, 5, 7, 4)[number]  # ↳ Setzt ribs auf 9 + number if pumpkin else (6, 5…
    resolution = ribs * 3 if pumpkin else 14  # ↳ Setzt resolution auf ribs * 3 if pumpkin else 14
    steps = 9 if pumpkin else 7  # ↳ Setzt steps auf 9 if pumpkin else 7
    profile = (1.0, .878, .948, 1.106)[number]  # ↳ Setzt profile auf (1.0, .878, .948, 1.106)[number]
    points = [(0., 0., -1.)]  # ↳ Setzt points auf [(0., 0., -1.)]
    for j in range(1, steps):  # ↳ Steuert die Schleife mit j in range(1, steps)
        a = pi * j / steps  # ↳ Setzt a auf pi * j / steps
        y = -cos(a)  # ↳ Setzt y auf -cos(a)
        for k in range(resolution):  # ↳ Steuert die Schleife mit k in range(resolution)
            theta = k * tau / resolution  # ↳ Setzt theta auf k * tau / resolution
            slot = ribs * theta + .38 * y + .087 * cos(3 * theta + number)  # ↳ Setzt slot auf ribs * theta + .38 * y + .087 *…
            trough = (.5 + .5 * cos(slot)) ** 2  # ↳ Setzt trough auf (.5 + .5 * cos(slot)) ** 2
            if pumpkin:  # ↳ Prüft die Bedingung pumpkin
                rad = (1.084 - .24 * trough) * (1. - .058 * y)  # ↳ Setzt rad auf (1.084 - .24 * trough) * (1. -…
                rad += .031 * sin(theta * 3. + .61 * number)  # ↳ Aktualisiert rad über += mit .031 * sin(theta * 3. + .61 * number)
                z = y - .238 * max(0., y) ** 11 - .038 * trough * y  # ↳ Setzt z auf y - .238 * max(0., y) ** 11 -…
            else:  # ↳ Verarbeitet den übrigen Fall.
                shoulder = (.19, .092, .29, -.164)[number]  # ↳ Setzt shoulder auf (.19, .092, .29, -.164)[number]
                ribs_depth = (.16, .089, .213, .096)[number]  # ↳ Setzt ribs_depth auf (.16, .089, .213, .096)[number]
                rad = (1.03 + shoulder * y) * (1. - ribs_depth * trough * (.85 + .61*y))  # ↳ Setzt rad auf (1.03 + shoulder * y) * (1. -…
                rad *= 1. + .046 * sin(2 * theta + number) + .022 * cos(3 * theta)  # ↳ Aktualisiert rad über *= mit 1. + .046 * sin(2 * theta + number) + .022 *…
                z = profile * (y - .26 * max(0., y) ** 13 + .093 * max(0., -y) ** 11)  # ↳ Setzt z auf profile * (y - .26 * max(0., y)…
                z += .047 * sin(3 * theta + .61 * number) * (.58 + .42 * y)  # ↳ Aktualisiert z über += mit .047 * sin(3 * theta + .61 * number) * (.58 +…
            r = sin(a)*rad  # ↳ Setzt r auf sin(a)*rad
            points.append((r*cos(theta), r*sin(theta), z))  # ↳ Ruft points.append auf.
    points[0] = (0., 0., -1. if pumpkin else -.908 * profile)  # ↳ Setzt points[0] auf (0., 0., -1. if pumpkin else…
    top = len(points)  # ↳ Setzt top auf len(points)
    points.append((0., 0., .721 if pumpkin else .698 * profile))  # ↳ Ruft points.append auf.

    def idx(j, k):  # ↳ Definiert die Funktion idx
        return 1 + (j-1)*resolution + k % resolution  # ↳ Liefert 1 + (j-1)*resolution + k % resolution

    faces = []  # ↳ Setzt faces auf []
    for k in range(resolution):  # ↳ Steuert die Schleife mit k in range(resolution)
        faces.extend([(0, idx(1,k+1), idx(1,k)), (top, idx(steps-1,k), idx(steps-1,k+1))])  # ↳ Ruft faces.extend auf.
        for j in range(1,steps-1):  # ↳ Steuert die Schleife mit j in range(1,steps-1)
            faces.append((idx(j,k), idx(j,k+1), idx(j+1,k+1), idx(j+1,k)))  # ↳ Ruft faces.append auf.
    name = ('Kürbis' if pumpkin else 'Tomate') + ' ' + str(number+1)  # ↳ Setzt name auf ('Kürbis' if pumpkin else…
    obj = cage(name, points, faces, (.81,.219,.009) if pumpkin else (.64,.036,.007), int(pumpkin), number)  # ↳ Setzt obj auf cage(name, points, faces…
    obj['Rippen'] = ribs  # ↳ Setzt obj['Rippen'] auf ribs
    sub = obj.modifiers.new('Fruchthaut', 'SUBSURF')  # ↳ Setzt sub auf obj.modifiers.new('Fruchthaut'…
    sub.levels = sub.render_levels = 1  # ↳ Setzt sub.levels auf sub.render_levels = 1
    sub.subdivision_type = 'CATMULL_CLARK'  # ↳ Setzt sub.subdivision_type auf 'CATMULL_CLARK'
    context.view_layer.update()  # ↳ Ruft context.view_layer.update auf.
    shape = obj.evaluated_get(context.evaluated_depsgraph_get())  # ↳ Setzt shape auf obj.evaluated_get(context.evaluate…
    mesh = shape.to_mesh()  # ↳ Setzt mesh auf shape.to_mesh()
    mesh.calc_loop_triangles()  # ↳ Ruft mesh.calc_loop_triangles auf.
    xyz = [p.co.copy() for p in mesh.vertices]  # ↳ Setzt xyz auf [p.co.copy() for p in…
    # Subdivision keeps the control vertices at the beginning. Use their
    # evaluated coordinates for the second index buffer and both pole pivots.
    assert xyz[top].xy.length < .05 and xyz[0].xy.length < .05  # ↳ Prüft die Voraussetzung xyz[top].xy.length < .05 and xyz[0].xy.length <…
    off = xyz[0 if pumpkin else top]  # ↳ Setzt off auf xyz[0 if pumpkin else top]
    width = max(v.xy.length for v in xyz)  # ↳ Setzt width auf max(v.xy.length for v in xyz)
    height = (xyz[top].z-xyz[0].z)/1.81 if pumpkin else width  # ↳ Setzt height auf (xyz[top].z-xyz[0].z)/1.81 if…
    data = []  # ↳ Setzt data auf []
    for p in mesh.vertices:  # ↳ Steuert die Schleife mit p in mesh.vertices
        x,y,z = p.co-off  # ↳ Ergänzt idx um x,y,z = p.co-off
        n = p.normal  # ↳ Setzt n auf p.normal
        normal = (n.x*width,n.z*height,-n.y*width)  # ↳ Setzt normal auf (n.x*width,n.z*height,-n.y*width)
        norm = sqrt(sum(a*a for a in normal))  # ↳ Setzt norm auf sqrt(sum(a*a for a in normal))
        band = .5+.5*cos(ribs * atan2(y,x)+.38*p.co.z)  # ↳ Setzt band auf .5+.5*cos(ribs *…
        data.append((x/width, z/height-(1 if pumpkin else 0), -y/width,  # ↳ Ruft data.append auf.
                     *(a/norm for a in normal), band, p.co.z))  # ↳ Ergänzt idx um *(a/norm for a in normal), band…
    obj.data.calc_loop_triangles()  # ↳ Ruft obj.data.calc_loop_triangles auf.
    write_mesh(0,0,data,[tuple(t.vertices) for t in mesh.loop_triangles],  # ↳ Ruft write_mesh auf.
               [tuple(t.vertices) for t in obj.data.loop_triangles])  # ↳ Ergänzt idx um [tuple(t.vertices) for t in…
    shape.to_mesh_clear()  # ↳ Ruft shape.to_mesh_clear auf.


def leaf(species, variation):  # ↳ Definiert die Funktion leaf
    # Serrated tomato leaflets, lettuce wrappers and palmate pumpkin blades.
    # Preserve the midrib and the tip in the coarser index buffer.
    rows, cols = [(16,4),(32,8),(20,6)][species]  # ↳ Ergänzt leaf um rows, cols =…
    phase = variation*1.713  # ↳ Setzt phase auf variation*1.713
    points, uv, faces = [], [], []  # ↳ Ergänzt leaf um points, uv, faces = [], [], []
    for j in range(rows+1):  # ↳ Steuert die Schleife mit j in range(rows+1)
        t = j/rows  # ↳ Setzt t auf j/rows
        f = max(0., sin(pi*t))  # ↳ Setzt f auf max(0., sin(pi*t))
        for k in range(cols+1):  # ↳ Steuert die Schleife mit k in range(cols+1)
            u = 2*k/cols-1  # ↳ Setzt u auf 2*k/cols-1
            # Keep inner lettuce ribs one third from the midrib. Two
            # additional rails are reserved for the folded outer margin.
            if species == 1:  # ↳ Prüft die Bedingung species == 1
                u = (-1.,-.819,-.581,-1/3,0.,1/3,.581,.819,1.)[k]  # ↳ Setzt u auf (-1.,-.819,-.581,-1/3,0.,1/3,.581…
            q = abs(u)  # ↳ Setzt q auf abs(u)
            edge = q**2  # ↳ Setzt edge auf q**2
            twitch = .71*sin(31*t+phase+2*u)+.29*sin(53*t+3*u-phase)  # ↳ Setzt twitch auf .71*sin(31*t+phase+2*u)+.29*sin(53…
            if species == 0:  # ↳ Prüft die Bedingung species == 0
                lobes = .827 - .207*cos(6*pi*t+.48*u+phase*.18)  # ↳ Setzt lobes auf .827 -…
                width = f**.72 * (1.31-.58*t) * lobes  # ↳ Setzt width auf f**.72 * (1.31-.58*t) * lobes
                width *= 1.+(.136 if j%2 else -.127)*q**3  # ↳ Aktualisiert width über *= mit 1.+(.136 if j%2 else -.127)*q**3
                run = -.271*edge*width+.096*edge*twitch*width  # ↳ Setzt run auf -.271*edge*width+.096*edge*twitch*…
                fold = -.186*edge+.094*q*twitch+.038*sin(16*t+phase+u)  # ↳ Setzt fold auf -.186*edge+.094*q*twitch+.038*sin(…
            elif species == 1:  # ↳ Prüft die Bedingung species == 1
                width = (.58+.88*t)*f**.395*(1.+.139*edge*twitch)  # ↳ Setzt width auf (.58+.88*t)*f**.395*(1.+.139*edge*…
                scallop = .143*cos(14*pi*t+phase+1.67*u)+.079*sin(26*pi*t+phase-2*u)  # ↳ Setzt scallop auf .143*cos(14*pi*t+phase+1.67*u)+.07…
                run = width*edge*(-.213+.41*scallop)  # ↳ Setzt run auf width*edge*(-.213+.41*scallop)
                fold = edge*(.331+.168*twitch+scallop)  # ↳ Setzt fold auf edge*(.331+.168*twitch+scallop)
                fold += .146*q*sin(17*t+phase+6*u)*cos(10*t-4*u)  # ↳ Aktualisiert fold über += mit .146*q*sin(17*t+phase+6*u)*cos(10*t-4*u)
            else:  # ↳ Verarbeitet den übrigen Fall.
                lobe = cos(6*pi*t+u*.88+phase*.16)  # ↳ Setzt lobe auf cos(6*pi*t+u*.88+phase*.16)
                width = f**.54 * (1.31-.68*t) * (1.+.31*lobe*q)  # ↳ Setzt width auf f**.54 * (1.31-.68*t) *…
                width *= 1.+(.081 if j%2 else -.087)*edge  # ↳ Aktualisiert width über *= mit 1.+(.081 if j%2 else -.087)*edge
                run = width*edge*(.315*cos(4*pi*t+u*.53)-.418)  # ↳ Setzt run auf width*edge*(.315*cos(4*pi*t+u*.53)…
                fold = -.337*edge+.127*q*cos(14*u+phase+3*t)+.088*edge*twitch  # ↳ Setzt fold auf -.337*edge+.127*q*cos(14*u+phase+3…
            width = max(.0025,width)  # ↳ Setzt width auf max(.0025,width)
            x = width*u*(1.+.07*u*cos(phase))  # ↳ Setzt x auf width*u*(1.+.07*u*cos(phase))
            # The central rib rises on the adaxial side, puckering subsides
            # towards the petiole. Coordinates are in units of leaf width.
            z = width*(fold+(.046 if k==cols//2 else -.018))  # ↳ Setzt z auf width*(fold+(.046 if k==cols//2…
            points.append((x,t*2.7+run,z))  # ↳ Ruft points.append auf.
            uv.append((u,t))  # ↳ Ruft uv.append auf.

    def index(j,k):  # ↳ Definiert die Funktion index
        return j*(cols+1)+k  # ↳ Liefert j*(cols+1)+k

    for j in range(rows):  # ↳ Steuert die Schleife mit j in range(rows)
        for k in range(cols):  # ↳ Steuert die Schleife mit k in range(cols)
            faces.append((index(j,k),index(j,k+1),index(j+1,k+1),index(j+1,k)))  # ↳ Ruft faces.append auf.
    obj = cage(('Fieder','Kopfsalat','Kürbisblatt')[species]+' '+str(variation+1),points,faces,  # ↳ Setzt obj auf cage(('Fieder','Kopfsalat','Kürbis…
               [(.087,.314,.036),(.346,.562,.051),(.116,.259,.062)][species],species+2,variation)  # ↳ Ergänzt index um [(.087,.314,.036),(.346,.562,.051),(…
    mesh = obj.data  # ↳ Setzt mesh auf obj.data
    bm = bmesh.new()  # ↳ Setzt bm auf bmesh.new()
    bm.from_mesh(mesh)  # ↳ Ruft bm.from_mesh auf.
    bm.verts.ensure_lookup_table()  # ↳ Ruft bm.verts.ensure_lookup_table auf.
    inner = [v for v in bm.verts if not v.is_boundary and v.index%(cols+1)!=cols//2]  # ↳ Setzt inner auf [v for v in bm.verts if not…
    bmesh.ops.smooth_vert(bm,verts=inner,factor=.127,use_axis_x=True,use_axis_y=False,use_axis_z=True)  # ↳ Ruft bmesh.ops.smooth_vert auf.
    bm.normal_update()  # ↳ Ruft bm.normal_update auf.
    bm.to_mesh(mesh)  # ↳ Ruft bm.to_mesh auf.
    bm.free()  # ↳ Ruft bm.free auf.
    mesh.update()  # ↳ Ruft mesh.update auf.
    tex = mesh.uv_layers.new(name='Blattadern')  # ↳ Setzt tex auf mesh.uv_layers.new(name='Blattader…
    for loop in mesh.loops:  # ↳ Steuert die Schleife mit loop in mesh.loops
        u,t = uv[loop.vertex_index]  # ↳ Ergänzt index um u,t = uv[loop.vertex_index]
        tex.data[loop.index].uv=((u+1)*.5,t)  # ↳ Ergänzt index um tex.data[loop.index].uv=((u+1)*.5,t)
    mesh.calc_loop_triangles()  # ↳ Ruft mesh.calc_loop_triangles auf.
    data = []  # ↳ Setzt data auf []
    for v in mesh.vertices:  # ↳ Steuert die Schleife mit v in mesh.vertices
        u,t = uv[v.index]  # ↳ Ergänzt index um u,t = uv[v.index]
        data.append((v.co.x, v.co.y-2.7*t, v.co.z, *v.normal, u,t))  # ↳ Ruft data.append auf.
    small = []  # ↳ Setzt small auf []
    for j in range(0,rows,2):  # ↳ Steuert die Schleife mit j in range(0,rows,2)
        for k in (0,cols//2):  # ↳ Steuert die Schleife mit k in (0,cols//2)
            a,b = index(j,k), index(j,k+cols//2)  # ↳ Ergänzt index um a,b = index(j,k), index(j,k+cols//2)
            c,d = index(j+2,k+cols//2),index(j+2,k)  # ↳ Ergänzt index um c,d =…
            small.extend([(a,b,c),(a,c,d)])  # ↳ Ruft small.extend auf.
    write_mesh(rows+1,cols+1,data,[tuple(t.vertices) for t in mesh.loop_triangles],small)  # ↳ Ruft write_mesh auf.


for crop in (False,True):  # ↳ Steuert die Schleife mit crop in (False,True)
    for form in range(4):  # ↳ Steuert die Schleife mit form in range(4)
        fruit(form,crop)  # ↳ Ruft fruit auf.
for plant in range(3):  # ↳ Steuert die Schleife mit plant in range(3)
    for form in range(4):  # ↳ Steuert die Schleife mit form in range(4)
        leaf(plant,form)  # ↳ Ruft leaf auf.

if args.ausgabe is not None:  # ↳ Trennt einen Probelauf vollständig vom Projektbestand.
    folder = args.ausgabe.resolve()  # ↳ Bindet relative Pfade an das Arbeitsverzeichnis des Aufrufs.
    folder.mkdir(parents=True, exist_ok=False)  # ↳ Bricht bei einem bereits vorhandenen Ziel vor dem ersten Schreibzugriff ab.
    output = folder / 'Gartenformen.bpm'  # ↳ Gibt die Bibliothek für die Spielprobe aus.
    cages = folder / 'Gartenformen.blend'  # ↳ Speichert die bearbeitbare Vorlage daneben.
else:  # ↳ Behält für bestehende Aufrufe beide bisherigen Projektpfade bei.
    output = HERE.parent.parent / 'Tal' / 'Art' / 'Gartenformen.bpm'  # ↳ Wählt die im Spiel eingebettete Bibliothek.
    cages = HERE / 'Gartenformen.blend'  # ↳ Verwendet die Vorlage neben dem Skript.
output.write_bytes(result.getvalue())  # ↳ Schreibt beide Detailstufen der erzeugten Formen.
if not cages.exists() or args.save_cages:  # ↳ Schützt bearbeitete Vorlagen vor unbeabsichtigtem Ersetzen.
    context.preferences.filepaths.save_version = 0  # ↳ Verhindert zusätzliche Sicherungsdateien der neu erzeugten Vorlage.
    bpy.ops.wm.save_as_mainfile(filepath=str(cages), compress=True)  # ↳ Speichert die bearbeitbaren Formen am gewählten Ziel.
print('BP BOTANIK',bpy.app.version_string,len(specimens),len(result.getvalue()))  # ↳ Gibt 'BP… aus.
