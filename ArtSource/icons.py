"""blender -b --factory-startup -P icons.py [-- name ...]   Renders the pictures of the UI from the models.

food_*   one ingredient            dish_*   a finished dish
order_*  a dish with its layers pulled apart, so that an order can be read at a glance
"""
import glob
import re
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
from kit import *
import catalog, food, kitchen

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, '..', 'Assets', 'CookingJourney', 'UI', 'Icons')
CONTENT = os.path.join(HERE, '..', 'Assets', 'CookingJourney', 'Scripts', 'Core', 'Content')
HEIGHTS = {'bun': .045, 'patty': .046, 'cheese': .013, 'lettuce': .016, 'tomato': .02, 'bacon': .018, 'sausage': .054, 'glow': .015,
           'mystery': .066, 'antigrav': .02, 'black_hole': .065}
COOKED = {'patty': 'wood_d', 'sausage': 'bacon', 'fries': 'fry', 'long_fries': 'fry', 'cosmic_fries': 'lilac'}


def recipes():
    """Reads the dishes from the game's own content, so that no dish is forgotten."""
    for path in sorted(glob.glob(os.path.join(CONTENT, 'Act*.cs'))):
        with open(path, encoding='utf8') as f:
            for line in re.findall(r'new Recipe\((.*?)\)', f.read()):
                words = re.findall(r'"([^"]*)"', line)
                yield words[0], [w.replace('-', '_') for w in words[2:]]


def layer(m, name, y, only=None):
    made = food.__dict__[name]()
    for part in made if isinstance(made, list) else [made]:
        if only and part.name != only:
            continue
        if part.name.startswith('Tint'):
            kitchen.recolor(part, 'white', COOKED[name])
            kitchen.recolor(part, 'mark', 'choc')
        m.add(part, (0, y + (HEIGHTS['bun'] if part.name == 'Lid' and not only else 0), 0))


def ingredient(name):
    m = Mesh(name)
    layer(m, name, 0)
    return m


def dish(ids, gap=0.0):
    m, y = Mesh('dish'), 0
    if len(ids) == 1:
        return ingredient(ids[0])
    for i, name in enumerate(ids):
        layer(m, name, y, ('Lid' if i else 'Base') if name == 'bun' else None)
        y += HEIGHTS[name] + gap
    return m


def coin():
    m = Mesh('coin')
    m.cyl((0, 0, -.02), .3, .06, 'gold', bevel=.02, rot=(90, 0, 0), segs=40)
    m.torus((0, 0, .045), .24, .02, 'sun', (90, 0, 0), 40, 8)
    m.text('$', (0, 0, .05), .34, 'bun_d', .03)
    return m


def star():
    m = Mesh('star')
    m.star((0, 0, 0), .3, .12, 'sun')
    return m


def of(name):
    return lambda: CATALOG[name][1]()


# name: (what, width, height, yaw, pitch)
ICONS = {}
for _id in ('bun', 'patty', 'cheese', 'lettuce', 'tomato', 'fries', 'soda', 'bacon', 'sausage', 'shake', 'glow', 'long_fries', 'mystery', 'antigrav',
            'cosmic_fries', 'black_hole'):
    ICONS['food_' + _id] = (lambda n=_id: ingredient(n), 128, 128, 25, 28)
for _id, _parts in recipes():
    ICONS['dish_' + _id.replace('-', '_')] = (lambda p=_parts: dish(p), 160, 160, 25, 16)
    ICONS['order_' + _id.replace('-', '_')] = (lambda p=_parts: dish(p, .034 if len(p) < 7 else .022), 160, 200, 25, 13)
ICONS.update({
    'tool_Hand': (of('hand'), 128, 128, 20, 35), 'tool_PattyGun': (of('patty_gun'), 128, 128, 60, 20),
    'tool_SauceHose': (of('sauce_hose'), 128, 128, 60, 20), 'tool_GravityGlove': (of('gravity_glove'), 128, 128, 40, 25),
    'branch_Menu': (of('title_burger'), 128, 128, 20, 14), 'branch_Kitchen': (of('griddle_3'), 128, 128, 25, 35),
    'branch_Shop': (of('open_sign'), 128, 128, 20, 12), 'coin': (coin, 96, 96, 18, 8), 'star': (star, 96, 96, 0, 0),
    'computer': (of('computer'), 128, 128, 200, 15), 'crate': (of('crate_tomato'), 128, 128, 25, 30),
    'logo_burger': (of('title_burger'), 640, 640, 20, 12),
})


def stage():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [i.identifier for i in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
    scene.render.film_transparent = True
    scene.render.image_settings.file_format = 'PNG'
    scene.render.image_settings.color_mode = 'RGBA'
    scene.view_settings.view_transform = 'Standard'
    scene.eevee.taa_render_samples = 24
    world = bpy.data.worlds.new('w')
    scene.world = world
    world.use_nodes = True
    back = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    back.inputs[0].default_value, back.inputs[1].default_value = (.9, .9, 1, 1), .75
    return scene


def outline(path, width, radius):
    """Puts a cream border around the picture, like a sticker, and shrinks it for soft edges."""
    image = bpy.data.images.load(path)
    w, h = image.size
    p = np.array(image.pixels[:], dtype=np.float32).reshape(h, w, 4)
    alpha = p[..., 3]
    y, x = np.mgrid[-radius:radius + 1, -radius:radius + 1]
    disc = np.zeros((h, w), np.float32)
    k = (x * x + y * y <= radius * radius).astype(np.float32)
    disc[:k.shape[0], :k.shape[1]] = k
    disc = np.roll(disc, (-radius, -radius), (0, 1))
    border = np.clip(np.fft.irfft2(np.fft.rfft2(alpha) * np.fft.rfft2(disc), (h, w)) / 3, 0, 1)
    cream = np.array([1, .965, .89], np.float32)
    # Blender hands out straight colour, so the picture is laid over the border here.
    out_a = alpha + border * (1 - alpha)
    rgb = (p[..., :3] * alpha[..., None] + cream * (border * (1 - alpha))[..., None]) / np.maximum(out_a, 1e-4)[..., None]
    full = np.concatenate([rgb * out_a[..., None], out_a[..., None]], 2)
    f = w // width
    small = full.reshape(h // f, f, w // f, f, 4).mean((1, 3))
    small[..., :3] /= np.maximum(small[..., 3:], 1e-4)
    result = bpy.data.images.new('result', w // f, h // f, alpha=True)
    result.pixels = small.astype(np.float32).ravel()
    result.filepath_raw, result.file_format = path, 'PNG'
    result.save()


def render(name):
    make, width, height, yaw, pitch = ICONS[name]
    scene = stage()
    random.seed(name)
    made = make()
    root = bpy.data.objects.new('root', None)
    scene.collection.objects.link(root)
    parts = []
    for part in made if isinstance(made, (list, tuple)) else [made]:
        o = (part[0] if isinstance(part, tuple) else part).to_object()
        parts.append(o)
    bpy.context.view_layer.update()
    turn = Euler((math.radians(90 - pitch), 0, math.radians(yaw))).to_matrix()
    right, up = turn @ Vector((1, 0, 0)), turn @ Vector((0, 1, 0))
    points = [o.matrix_world @ v.co for o in parts for v in o.data.vertices]
    us, vs = [p.dot(right) for p in points], [p.dot(up) for p in points]
    span = max((max(us) - min(us)) / width, (max(vs) - min(vs)) / height) * max(width, height) * 1.12
    camera = bpy.data.objects.new('cam', bpy.data.cameras.new('cam'))
    scene.collection.objects.link(camera)
    camera.data.type, camera.data.ortho_scale = 'ORTHO', span
    camera.rotation_euler = turn.to_euler()
    camera.location = right * (max(us) + min(us)) / 2 + up * (max(vs) + min(vs)) / 2 + turn @ Vector((0, 0, 20))
    scene.camera = camera
    for angles, energy in (((50, 0, 35 + yaw), 3), ((60, 0, 240 + yaw), 1)):
        sun = bpy.data.objects.new('sun', bpy.data.lights.new('sun', 'SUN'))
        sun.data.energy, sun.data.angle = energy, .2
        sun.rotation_euler = [math.radians(a) for a in angles]
        scene.collection.objects.link(sun)
    scene.render.resolution_x, scene.render.resolution_y = width * 2, height * 2
    path = os.path.abspath(os.path.join(OUT, name + '.png'))
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    outline(path, width, max(3, width * 2 // 42))


wanted = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else list(ICONS)
if wanted and wanted[0].startswith('part'):  # part1/4 renders every fourth icon
    k, n = map(int, wanted[0][4:].split('/'))
    wanted = list(ICONS)[k - 1::n]
os.makedirs(OUT, exist_ok=True)
for name in wanted:
    render(name)
print('icons', len(wanted))
