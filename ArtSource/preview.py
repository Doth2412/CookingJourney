"""blender -b --factory-startup -P preview.py -- out.png name name ...   Renders a contact sheet to look at."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
import catalog

args = sys.argv[sys.argv.index('--') + 1:]
out, names = args[0], args[1:]
yaw, pitch = float(os.environ.get('YAW', 25)), float(os.environ.get('PITCH', 25))
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [i.identifier for i in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
cols = int(os.environ.get('COLS', math.ceil(math.sqrt(len(names) * 1.6))))
rows = math.ceil(len(names) / cols)
r = Euler((math.radians(90 - pitch), 0, math.radians(yaw))).to_matrix()
right, up = r @ Vector((1, 0, 0)), r @ Vector((0, 1, 0))
for i, name in enumerate(names):
    root, parts = build(name)
    bpy.context.view_layer.update()
    corners = [o.matrix_world @ Vector(c) for o in parts for c in o.bound_box]
    us, vs = [c.dot(right) for c in corners], [c.dot(up) for c in corners]
    size = max(max(us) - min(us), max(vs) - min(vs))
    s = .92 / size
    center = right * (max(us) + min(us)) / 2 + up * (max(vs) + min(vs)) / 2
    root.scale = (s, s, s)
    root.location = right * (i % cols - (cols - 1) / 2) - up * (i // cols - (rows - 1) / 2) - center * s
    print(name, 'tris', sum(len(p.vertices) - 2 for o in parts for p in o.data.polygons), 'size %.2f' % size)
cam = bpy.data.objects.new('cam', bpy.data.cameras.new('cam'))
scene.collection.objects.link(cam)
cam.data.type, cam.data.ortho_scale = 'ORTHO', max(cols, rows * 1)
cam.data.clip_end = 500
cam.rotation_euler = r.to_euler()
cam.location = r @ Vector((0, 0, 60))
scene.camera = cam
for rot, e in (((50, 0, 35 + yaw), 3.2), ((60, 0, 240 + yaw), 1)):
    sun = bpy.data.objects.new('sun', bpy.data.lights.new('sun', 'SUN'))
    sun.data.energy, sun.data.angle = e, .1
    sun.rotation_euler = [math.radians(a) for a in rot]
    scene.collection.objects.link(sun)
w = bpy.data.worlds.new('w')
scene.world = w
w.use_nodes = True
bg = next(n for n in w.node_tree.nodes if n.type == 'BACKGROUND')
bg.inputs[0].default_value, bg.inputs[1].default_value = (.75, .8, .9, 1), .7
scene.view_settings.view_transform = 'Standard'
scene.render.resolution_x, scene.render.resolution_y = 1500, int(1500 * rows / cols)
scene.eevee.taa_render_samples = 16
scene.render.filepath = os.path.abspath(out)
bpy.ops.render.render(write_still=True)
