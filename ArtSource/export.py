"""blender -b --factory-startup -P export.py [-- name ...]   Writes every model, or the named ones, as FBX for Unity."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
import catalog

wanted = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else list(CATALOG)
for name in wanted:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    export(name)
print('exported', len(wanted))
