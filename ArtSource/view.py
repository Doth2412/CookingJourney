"""blender -b --factory-startup -P view.py -- out.png x,y,z yaw,pitch name[@x,y,z[,ry]] ...   A look through the player's eyes."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
import catalog

out, eye, turn, *names = sys.argv[sys.argv.index('--') + 1:]
to_blender = lambda p: Vector((-p[0], -p[2], p[1]))
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [i.identifier for i in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
for item in names:
    name, _, place = item.partition('@')
    root, parts = build(name)
    p = [float(v) for v in place.split(',')] if place else [0, 0, 0]
    root.location = to_blender(p)
    root.rotation_euler = (0, 0, -math.radians(p[3]) if len(p) > 3 else 0)
    for o in parts:
        if o.name.split('.')[0] in ('Ceiling', 'Room', 'Outside'):
            o.visible_shadow = False
yaw, pitch = [math.radians(float(v)) for v in turn.split(',')]
look = to_blender((math.sin(yaw) * math.cos(pitch), -math.sin(pitch), math.cos(yaw) * math.cos(pitch)))
cam = bpy.data.objects.new('cam', bpy.data.cameras.new('cam'))
scene.collection.objects.link(cam)
cam.location = to_blender([float(v) for v in eye.split(',')])
cam.rotation_euler = look.to_track_quat('-Z', 'Y').to_euler()
cam.data.sensor_fit, cam.data.angle = 'VERTICAL', math.radians(65)
cam.data.clip_end, cam.data.clip_start = 500, .05
scene.camera = cam
sun = bpy.data.objects.new('sun', bpy.data.lights.new('sun', 'SUN'))
sun.data.energy, sun.data.angle, sun.data.color = 3, .05, (1, .95, .85)
ry, rx = math.radians(-30), math.radians(55)
sun.rotation_euler = to_blender((math.sin(ry) * math.cos(rx), -math.sin(rx), math.cos(ry) * math.cos(rx))).to_track_quat('-Z', 'Y').to_euler()
scene.collection.objects.link(sun)
w = bpy.data.worlds.new('w')
scene.world = w
w.use_nodes = True
bg = next(n for n in w.node_tree.nodes if n.type == 'BACKGROUND')
bg.inputs[0].default_value, bg.inputs[1].default_value = (.62, .8, .95, 1), .9
scene.view_settings.view_transform = 'Standard'
scene.render.resolution_x, scene.render.resolution_y = 1280, 720
scene.eevee.taa_render_samples = 16
scene.render.filepath = os.path.abspath(out)
bpy.ops.render.render(write_still=True)
