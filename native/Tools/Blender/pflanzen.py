"""Blender 4.5 LTS. Create the editable cages and the offline runtime mesh library.

blender --background --factory-startup --python-exit-code 1 --python native/Tools/Blender/pflanzen.py
Coordinates in the fruit cages use Z up. Leaf cages use X across, Y along
the petiole and Z for folds. The game's individual leaf frame bends that
rest pose without changing the hinge, UV, age or the plant's water balance.
"""
from io import BytesIO
from math import atan2, cos, sin, tau, pi, sqrt
from pathlib import Path
from struct import pack
import sys

import bpy
import bmesh

HERE = Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)
context = bpy.context
scene = context.scene
scene.name = "Bloom & Prosper · Kulturformen"
scene.render.engine = 'CYCLES'
scene.render.resolution_x = 1920
scene.render.resolution_y = 1080
result = BytesIO()
result.write(b'BPBOT01\0')
specimens = []


def cage(name, points, faces, colour, row, column):
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(points, [], faces)
    mesh.validate(verbose=True)
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    scene.collection.objects.link(obj)
    obj.location = ((column - 1.5) * 2.85, row * 2.8, 0)
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = (*colour, 1)
    mat.roughness = .41 if row < 2 else .65
    mesh.materials.append(mat)
    for poly in mesh.polygons:
        poly.use_smooth = True
    specimens.append(obj)
    return obj


def write_mesh(rows, cols, vertices, triangles, lod):
    assert 8 < len(vertices) < 65536
    assert 0 < len(lod) < len(triangles)
    result.write(pack('<5H', rows, cols, len(vertices), len(triangles), len(lod)))
    for point in vertices:
        result.write(pack('<8f', *point))
    for group in (triangles, lod):
        for face in group:
            assert len(set(face)) == 3 and all(0 <= i < len(vertices) for i in face)
            result.write(pack('<3H', *face))


def fruit(number, pumpkin):
    # The uneven rib shoulders converge at a recessed stalk and at the
    # blossom scar. Pear and oxheart fruit narrow towards opposite poles.
    ribs = 9 + number if pumpkin else (6, 5, 7, 4)[number]
    resolution = ribs * 3 if pumpkin else 14
    steps = 9 if pumpkin else 7
    profile = (1.0, .878, .948, 1.106)[number]
    points = [(0., 0., -1.)]
    for j in range(1, steps):
        a = pi * j / steps
        y = -cos(a)
        for k in range(resolution):
            theta = k * tau / resolution
            slot = ribs * theta + .38 * y + .087 * cos(3 * theta + number)
            trough = (.5 + .5 * cos(slot)) ** 2
            if pumpkin:
                rad = (1.084 - .24 * trough) * (1. - .058 * y)
                rad += .031 * sin(theta * 3. + .61 * number)
                z = y - .238 * max(0., y) ** 11 - .038 * trough * y
            else:
                shoulder = (.19, .092, .29, -.164)[number]
                ribs_depth = (.16, .089, .213, .096)[number]
                rad = (1.03 + shoulder * y) * (1. - ribs_depth * trough * (.85 + .61*y))
                rad *= 1. + .046 * sin(2 * theta + number) + .022 * cos(3 * theta)
                z = profile * (y - .26 * max(0., y) ** 13 + .093 * max(0., -y) ** 11)
                z += .047 * sin(3 * theta + .61 * number) * (.58 + .42 * y)
            r = sin(a)*rad
            points.append((r*cos(theta), r*sin(theta), z))
    points[0] = (0., 0., -1. if pumpkin else -.908 * profile)
    top = len(points)
    points.append((0., 0., .721 if pumpkin else .698 * profile))

    def idx(j, k):
        return 1 + (j-1)*resolution + k % resolution

    faces = []
    for k in range(resolution):
        faces.extend([(0, idx(1,k+1), idx(1,k)), (top, idx(steps-1,k), idx(steps-1,k+1))])
        for j in range(1,steps-1):
            faces.append((idx(j,k), idx(j,k+1), idx(j+1,k+1), idx(j+1,k)))
    name = ('Kürbis' if pumpkin else 'Tomate') + ' ' + str(number+1)
    obj = cage(name, points, faces, (.81,.219,.009) if pumpkin else (.64,.036,.007), int(pumpkin), number)
    obj['Rippen'] = ribs
    sub = obj.modifiers.new('Fruchthaut', 'SUBSURF')
    sub.levels = sub.render_levels = 1
    sub.subdivision_type = 'CATMULL_CLARK'
    context.view_layer.update()
    shape = obj.evaluated_get(context.evaluated_depsgraph_get())
    mesh = shape.to_mesh()
    mesh.calc_loop_triangles()
    xyz = [p.co.copy() for p in mesh.vertices]
    # Subdivision keeps the control vertices at the beginning. Use their
    # evaluated coordinates for the second index buffer and both pole pivots.
    assert xyz[top].xy.length < .05 and xyz[0].xy.length < .05
    off = xyz[0 if pumpkin else top]
    width = max(v.xy.length for v in xyz)
    height = (xyz[top].z-xyz[0].z)/1.81 if pumpkin else width
    data = []
    for p in mesh.vertices:
        x,y,z = p.co-off
        n = p.normal
        normal = (n.x*width,n.z*height,-n.y*width)
        norm = sqrt(sum(a*a for a in normal))
        band = .5+.5*cos(ribs * atan2(y,x)+.38*p.co.z)
        data.append((x/width, z/height-(1 if pumpkin else 0), -y/width,
                     *(a/norm for a in normal), band, p.co.z))
    obj.data.calc_loop_triangles()
    write_mesh(0,0,data,[tuple(t.vertices) for t in mesh.loop_triangles],
               [tuple(t.vertices) for t in obj.data.loop_triangles])
    shape.to_mesh_clear()


def leaf(species, variation):
    # Serrated tomato leaflets, lettuce wrappers and palmate pumpkin blades.
    # Preserve the midrib and the tip in the coarser index buffer.
    rows, cols = [(16,4),(32,8),(20,6)][species]
    phase = variation*1.713
    points, uv, faces = [], [], []
    for j in range(rows+1):
        t = j/rows
        f = max(0., sin(pi*t))
        for k in range(cols+1):
            u = 2*k/cols-1
            # Keep inner lettuce ribs one third from the midrib. Two
            # additional rails are reserved for the folded outer margin.
            if species == 1:
                u = (-1.,-.819,-.581,-1/3,0.,1/3,.581,.819,1.)[k]
            q = abs(u)
            edge = q**2
            twitch = .71*sin(31*t+phase+2*u)+.29*sin(53*t+3*u-phase)
            if species == 0:
                lobes = .827 - .207*cos(6*pi*t+.48*u+phase*.18)
                width = f**.72 * (1.31-.58*t) * lobes
                width *= 1.+(.136 if j%2 else -.127)*q**3
                run = -.271*edge*width+.096*edge*twitch*width
                fold = -.186*edge+.094*q*twitch+.038*sin(16*t+phase+u)
            elif species == 1:
                width = (.58+.88*t)*f**.395*(1.+.139*edge*twitch)
                scallop = .143*cos(14*pi*t+phase+1.67*u)+.079*sin(26*pi*t+phase-2*u)
                run = width*edge*(-.213+.41*scallop)
                fold = edge*(.331+.168*twitch+scallop)
                fold += .146*q*sin(17*t+phase+6*u)*cos(10*t-4*u)
            else:
                lobe = cos(6*pi*t+u*.88+phase*.16)
                width = f**.54 * (1.31-.68*t) * (1.+.31*lobe*q)
                width *= 1.+(.081 if j%2 else -.087)*edge
                run = width*edge*(.315*cos(4*pi*t+u*.53)-.418)
                fold = -.337*edge+.127*q*cos(14*u+phase+3*t)+.088*edge*twitch
            width = max(.0025,width)
            x = width*u*(1.+.07*u*cos(phase))
            # The central rib rises on the adaxial side, puckering subsides
            # towards the petiole. Coordinates are in units of leaf width.
            z = width*(fold+(.046 if k==cols//2 else -.018))
            points.append((x,t*2.7+run,z))
            uv.append((u,t))

    def index(j,k):
        return j*(cols+1)+k

    for j in range(rows):
        for k in range(cols):
            faces.append((index(j,k),index(j,k+1),index(j+1,k+1),index(j+1,k)))
    obj = cage(('Fieder','Kopfsalat','Kürbisblatt')[species]+' '+str(variation+1),points,faces,
               [(.087,.314,.036),(.346,.562,.051),(.116,.259,.062)][species],species+2,variation)
    mesh = obj.data
    bm = bmesh.new()
    bm.from_mesh(mesh)
    bm.verts.ensure_lookup_table()
    inner = [v for v in bm.verts if not v.is_boundary and v.index%(cols+1)!=cols//2]
    bmesh.ops.smooth_vert(bm,verts=inner,factor=.127,use_axis_x=True,use_axis_y=False,use_axis_z=True)
    bm.normal_update()
    bm.to_mesh(mesh)
    bm.free()
    mesh.update()
    tex = mesh.uv_layers.new(name='Blattadern')
    for loop in mesh.loops:
        u,t = uv[loop.vertex_index]
        tex.data[loop.index].uv=((u+1)*.5,t)
    mesh.calc_loop_triangles()
    data = []
    for v in mesh.vertices:
        u,t = uv[v.index]
        data.append((v.co.x, v.co.y-2.7*t, v.co.z, *v.normal, u,t))
    small = []
    for j in range(0,rows,2):
        for k in (0,cols//2):
            a,b = index(j,k), index(j,k+cols//2)
            c,d = index(j+2,k+cols//2),index(j+2,k)
            small.extend([(a,b,c),(a,c,d)])
    write_mesh(rows+1,cols+1,data,[tuple(t.vertices) for t in mesh.loop_triangles],small)


for crop in (False,True):
    for form in range(4):
        fruit(form,crop)
for plant in range(3):
    for form in range(4):
        leaf(plant,form)

output = HERE.parent.parent/'Tal'/'Art'/'Gartenformen.bpm'
output.write_bytes(result.getvalue())
if not (HERE/'Gartenformen.blend').exists() or '--save-cages' in sys.argv:
    context.preferences.filepaths.save_version = 0
    bpy.ops.wm.save_as_mainfile(filepath=str(HERE/'Gartenformen.blend'),compress=True)
print('BP BOTANIK',bpy.app.version_string,len(specimens),len(result.getvalue()))
