"""Small modelling kit. All coordinates are Unity's: x right, y up, z forward, in metres."""
import math
import os
import random
import bmesh
import bpy
from mathutils import Euler, Matrix, Vector
import palette

HERE = os.path.dirname(os.path.abspath(__file__))
MODELS = os.path.join(HERE, '..', 'Assets', 'CookingJourney', 'Models')
TAU = math.tau


def V(*v):
    return Vector(v[0] if len(v) == 1 else v)


def matrix(at=(0, 0, 0), rot=(0, 0, 0), scale=1):
    s = (scale,) * 3 if isinstance(scale, (int, float)) else scale
    return Matrix.Translation(V(at)) @ Euler([math.radians(a) for a in rot]).to_matrix().to_4x4() @ Matrix.Diagonal((*s, 1))


class Mesh:
    """One mesh object made of coloured parts. Its pivot is where `pivot` says."""

    def __init__(self, name, pivot=(0, 0, 0)):
        self.name, self.pivot = name, V(pivot)
        self.bm = bmesh.new()
        self.uv = self.bm.loops.layers.uv.new('UVMap')
        self.stack = [Matrix.Identity(4)]
        self.sheets = []  # single faces and the way they should look

    # -- placing -----------------------------------------------------------
    def push(self, at=(0, 0, 0), rot=(0, 0, 0), scale=1):
        self.stack.append(self.stack[-1] @ matrix(at, rot, scale))
        return self

    def pop(self):
        self.stack.pop()
        return self

    def __enter__(self):
        return self

    def __exit__(self, *_):
        self.pop()

    def _paint(self, faces, color, local=None):
        u = palette.uv(color)
        m = self.stack[-1] @ local if local is not None else self.stack[-1]
        verts = {v for f in faces for v in f.verts}
        for v in verts:
            v.co = m @ v.co
        for f in faces:
            for loop in f.loops:
                loop[self.uv].uv = u
        return faces

    # -- shapes ------------------------------------------------------------
    def box(self, at, size, color, bevel=.012, rot=(0, 0, 0), segs=2, taper=1):
        cube = bmesh.new()
        bmesh.ops.create_cube(cube, size=1)
        for v in cube.verts:
            v.co = Vector((v.co.x * size[0], v.co.y * size[1], v.co.z * size[2]))
            if taper != 1 and v.co.y > 0:
                v.co.x *= taper
                v.co.z *= taper
        bevel = min(bevel, min(size) * .45)
        if bevel > 0:
            bmesh.ops.bevel(cube, geom=list(cube.edges), offset=bevel, segments=segs, profile=.5, affect='EDGES', clamp_overlap=True)
        copies = {v: self.bm.verts.new(v.co) for v in cube.verts}
        faces = [self.bm.faces.new([copies[v] for v in f.verts]) for f in cube.faces]
        cube.free()
        return self._paint(faces, color, matrix(at, rot))

    def lathe(self, profile, color, at=(0, 0, 0), rot=(0, 0, 0), segs=20, scale=1, wave=None):
        """Spins (radius, height) points around y. `wave(angle, index)` may return (radius factor, height offset)."""
        rings = []
        for i, (r, y) in enumerate(profile):
            if r <= 1e-5:
                rings.append([self.bm.verts.new((0, y, 0))])
                continue
            ring = []
            for s in range(segs):
                a = s / segs * TAU
                k, dy = wave(a, i) if wave else (1, 0)
                ring.append(self.bm.verts.new((math.cos(a) * r * k, y + dy, math.sin(a) * r * k)))
            rings.append(ring)
        faces = []
        for a, b in zip(rings, rings[1:]):
            for s in range(segs):
                t = (s + 1) % segs
                if len(a) == 1 and len(b) == 1:
                    continue
                if len(a) == 1:
                    faces.append(self.bm.faces.new((a[0], b[s], b[t])))
                elif len(b) == 1:
                    faces.append(self.bm.faces.new((a[s], b[0], a[t])))
                else:
                    faces.append(self.bm.faces.new((a[s], b[s], b[t], a[t])))
        return self._paint(faces, color, matrix(at, rot, scale))

    def cyl(self, at, r, h, color, r2=None, bevel=.01, rot=(0, 0, 0), segs=20):
        """A cylinder standing on `at`, or a cone with a second radius on top."""
        r2 = r if r2 is None else r2
        b = min(bevel, h * .45, max(r, r2) * .45)
        lo, hi = max(r - b, 0), max(r2 - b, 0)
        p = [(0, 0), (lo, 0)]
        if b > 0:
            p += [(max(r - b * .3, 0), b * .3), (r, b), (r2, h - b), (max(r2 - b * .3, 0), h - b * .3)]
        p += [(hi, h), (0, h)]
        p = [q for i, q in enumerate(p) if i == 0 or q != p[i - 1]]
        return self.lathe(p, color, at, rot, segs)

    def ball(self, at, r, color, segs=18, rings=10, rot=(0, 0, 0), cut=None):
        """An ellipsoid. `cut` from -1 to 1 flattens everything below that height."""
        rx, ry, rz = (r,) * 3 if isinstance(r, (int, float)) else r
        p = []
        for i in range(rings + 1):
            t = -math.pi / 2 + math.pi * i / rings
            y, c = math.sin(t), math.cos(t)
            if cut is not None and y < cut:
                continue
            p.append((c, y))
        if cut is not None:
            p = [(0, cut), (math.sqrt(1 - cut * cut), cut)] + p
        p[-1] = (0, p[-1][1])
        if cut is None:
            p[0] = (0, p[0][1])
        return self.lathe(p, color, at, rot, segs, (rx, ry, rz))

    def capsule(self, at, r, h, color, segs=18, rot=(0, 0, 0), scale=1, rings=5):
        """Rounded tube standing on `at`, `h` tall including the caps."""
        p = [(math.cos(t) * r, r + math.sin(t) * r) for t in [-math.pi / 2 + math.pi / 2 * i / rings for i in range(rings + 1)]]
        p += [(math.cos(t) * r, h - r + math.sin(t) * r) for t in [math.pi / 2 * i / rings for i in range(rings + 1)]]
        p[0], p[-1] = (0, 0), (0, h)
        return self.lathe(p, color, at, rot, segs, scale)

    def torus(self, at, R, r, color, rot=(0, 0, 0), segs=24, sides=8, arc=1, scale=1):
        ring = []
        n = segs if arc >= 1 else segs + 1
        for i in range(n):
            a = i / segs * TAU * arc
            c = Vector((math.cos(a), 0, math.sin(a)))
            ring.append([self.bm.verts.new(c * (R + r * math.cos(b)) + Vector((0, r * math.sin(b), 0))) for b in [j / sides * TAU for j in range(sides)]])
        faces = []
        for i in range(segs):
            a, b = ring[i], ring[(i + 1) % n]
            for j in range(sides):
                k = (j + 1) % sides
                faces.append(self.bm.faces.new((a[j], b[j], b[k], a[k])))
        if arc < 1:
            faces += [self.bm.faces.new(ring[0]), self.bm.faces.new(ring[-1][::-1])]
        return self._paint(faces, color, matrix(at, rot, scale))

    def tube(self, points, r, color, sides=8, r2=None):
        """A round tube through the points."""
        pts = [V(p) for p in points]
        rings, side = [], None
        for i, p in enumerate(pts):
            d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
            if side is None:
                side = d.cross(Vector((0, 1, 0)) if abs(d.y) < .9 else Vector((1, 0, 0))).normalized()
            side = (side - d * side.dot(d)).normalized()
            up = side.cross(d)
            k = r if r2 is None else r + (r2 - r) * i / (len(pts) - 1)
            rings.append([self.bm.verts.new(p + (side * math.cos(a) + up * math.sin(a)) * k) for a in [j / sides * TAU for j in range(sides)]])
        faces = [self.bm.faces.new((a[j], b[j], b[(j + 1) % sides], a[(j + 1) % sides])) for a, b in zip(rings, rings[1:]) for j in range(sides)]
        faces += [self.bm.faces.new(rings[0]), self.bm.faces.new(rings[-1][::-1])]
        return self._paint(faces, color)

    def prism(self, outline, depth, color, at=(0, 0, 0), rot=(0, 0, 0)):
        """Extrudes an (x, y) outline along z, centred."""
        a = [self.bm.verts.new((x, y, -depth / 2)) for x, y in outline]
        b = [self.bm.verts.new((x, y, depth / 2)) for x, y in outline]
        n = len(a)
        faces = [self.bm.faces.new(a), self.bm.faces.new(b[::-1])]
        faces += [self.bm.faces.new((a[i], b[i], b[(i + 1) % n], a[(i + 1) % n])) for i in range(n)]
        return self._paint(faces, color, matrix(at, rot))

    def star(self, at, r, depth, color, points=5, inner=.5, rot=(0, 0, 0)):
        o = [(math.sin(i * math.pi / points) * (r if i % 2 == 0 else r * inner), math.cos(i * math.pi / points) * (r if i % 2 == 0 else r * inner)) for i in range(points * 2)]
        return self.prism(o, depth, color, at, rot)

    def text(self, string, at, size, color, depth=.02, rot=(0, 0, 0), bold=.012, font='Roboto-Black.ttf'):
        """Solid letters that read from +z, centred on `at`."""
        curve = bpy.data.curves.new('t', 'FONT')
        path = os.path.join(HERE, '..', 'Assets', 'CookingJourney', 'UI', 'Fonts', font)
        curve.font = bpy.data.fonts.load(path, check_existing=True)
        curve.body, curve.size, curve.extrude, curve.offset = string, size, depth / 2, bold * size
        curve.align_x, curve.align_y, curve.resolution_u = 'CENTER', 'CENTER', 3
        o = bpy.data.objects.new('t', curve)
        bpy.context.collection.objects.link(o)
        bpy.context.view_layer.update()
        me = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get()))
        bpy.data.objects.remove(o)
        letters = bmesh.new()
        letters.from_mesh(me)
        bpy.data.meshes.remove(me)
        bmesh.ops.remove_doubles(letters, verts=list(letters.verts), dist=1e-5)
        copies = {v: self.bm.verts.new(v.co) for v in letters.verts}
        faces = [self.bm.faces.new([copies[v] for v in f.verts]) for f in letters.faces]
        letters.free()
        # Letters are drawn mirrored here because Unity's x runs the other way when seen from the front.
        return self._paint(faces, color, matrix(at, rot, (-1, 1, 1)))

    def add(self, other, at=(0, 0, 0), rot=(0, 0, 0), scale=1):
        """Copies the parts of another mesh into this one."""
        me = bpy.data.meshes.new('copy')
        other.bm.to_mesh(me)
        n = len(self.bm.verts)
        self.bm.from_mesh(me)
        bpy.data.meshes.remove(me)
        self.bm.verts.ensure_lookup_table()
        m = self.stack[-1] @ matrix(at, rot, scale)
        for v in self.bm.verts[n:]:
            v.co = m @ v.co
        return self

    def sheet(self, corners, color):
        """Flat faces that are only seen from local +y. `corners` lists four points for each."""
        faces = [self.bm.faces.new([self.bm.verts.new(p) for p in quad]) for quad in corners]
        up = (self.stack[-1].to_3x3() @ Vector((0, 1, 0))).normalized()
        self.sheets += [(f, Vector((-up.x, -up.z, up.y))) for f in faces]
        return self._paint(faces, color)

    # -- output ------------------------------------------------------------
    def to_object(self):
        """Turns Unity coordinates into Blender's and gives soft bevels with flat faces."""
        for v in self.bm.verts:
            p = v.co - self.pivot
            v.co = (-p.x, -p.z, p.y)
        flat = {f for f, _ in self.sheets}
        bmesh.ops.recalc_face_normals(self.bm, faces=[f for f in self.bm.faces if f not in flat])
        for f, up in self.sheets:
            f.normal_update()
            if f.normal.dot(up) < 0:
                f.normal_flip()
        me = bpy.data.meshes.new(self.name)
        self.bm.to_mesh(me)
        self.bm.free()
        me.polygons.foreach_set('use_smooth', [True] * len(me.polygons))
        me.set_sharp_from_angle(angle=math.radians(38))
        me.materials.append(material())
        o = bpy.data.objects.new(self.name, me)
        bpy.context.collection.objects.link(o)
        o.location = (-self.pivot.x, -self.pivot.z, self.pivot.y)
        w = o.modifiers.new('Normals', 'WEIGHTED_NORMAL')
        w.keep_sharp = True
        return o


def material():
    """The shared palette material, close to what Unity shows."""
    m = bpy.data.materials.get('Palette')
    if m:
        return m
    size = palette.GRID * palette.CELL
    base = bpy.data.images.new('Palette', size, size, alpha=True)
    glow = bpy.data.images.new('PaletteGlow', size, size, alpha=True)
    b, g = [1.0, 0, 1, 1] * (size * size), [0.0, 0, 0, 1] * (size * size)
    for index, color, smooth, light in palette.cells():
        for y in range(palette.CELL):
            for x in range(palette.CELL):
                p = ((index // palette.GRID * palette.CELL + y) * size + index % palette.GRID * palette.CELL + x) * 4
                b[p:p + 4] = (*color, smooth)
                g[p:p + 4] = (*light, 1)
    base.alpha_mode = 'CHANNEL_PACKED'
    base.pixels, glow.pixels = b, g
    os.makedirs(MODELS, exist_ok=True)
    for image in (base, glow):
        image.filepath_raw = os.path.join(MODELS, image.name + '.png')
        image.file_format = 'PNG'
        image.save()
    m = bpy.data.materials.new('Palette')
    m.use_nodes = True
    t = m.node_tree
    bsdf = next(n for n in t.nodes if n.type == 'BSDF_PRINCIPLED')
    for image, socket in ((base, 'Base Color'), (glow, 'Emission Color')):
        node = t.nodes.new('ShaderNodeTexImage')
        node.image, node.interpolation = image, 'Closest'
        t.links.new(node.outputs['Color'], bsdf.inputs[socket])
    bsdf.inputs['Emission Strength'].default_value = 1.2
    bsdf.inputs['Roughness'].default_value = .65
    return m


CATALOG = {}


def model(category):
    """Registers a function that returns meshes. The first one is the root, or gives (mesh, parent name) pairs."""
    def register(function):
        CATALOG[function.__name__] = (category, function)
        return function
    return register


def build(name):
    """Makes the objects of one model. Parts are children of an empty with the model's name."""
    category, function = CATALOG[name]
    random.seed(name)
    parts = function()
    parts = parts if isinstance(parts, (list, tuple)) else [parts]
    root = bpy.data.objects.new(name, None)
    bpy.context.collection.objects.link(root)
    made = {}
    for part in parts:
        mesh, parent = part if isinstance(part, tuple) else (part, None)
        o = mesh.to_object()
        made[mesh.name] = o
        o.parent = made[parent] if parent else root
        if parent:
            o.location = o.location - sum_locations(made[parent])
    return root, list(made.values())


def sum_locations(o):
    total = Vector()
    while o is not None:
        total += o.location
        o = o.parent
    return total


def export(name):
    category, _ = CATALOG[name]
    root, parts = build(name)
    bpy.context.view_layer.update()
    folder = os.path.join(MODELS, category)
    os.makedirs(folder, exist_ok=True)
    bpy.ops.object.select_all(action='DESELECT')
    for o in [root, *parts]:
        o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(folder, name + '.fbx'), use_selection=True, object_types={'EMPTY', 'MESH'},
                             apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                             bake_space_transform=True, use_mesh_modifiers=True, mesh_smooth_type='OFF', add_leaf_bones=False,
                             bake_anim=False, path_mode='STRIP')
    return root, parts
