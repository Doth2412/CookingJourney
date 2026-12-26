"""blender -b --factory-startup -P export_audio.py [-- sfx Act1 ...]   Renders sounds and music. Only numpy is needed."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import aud
import music, sfx

folder = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'CookingJourney', 'Audio')
wanted = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else ['sfx', *music.SONGS]
if 'sfx' in wanted:
    sfx.render(folder)
songs = [w for w in wanted if w in music.SONGS]
if songs:
    music.render(folder, songs)
    # Music is long, so it is kept as Ogg.
    for name in os.listdir(os.path.join(folder, 'Music')):
        path = os.path.join(folder, 'Music', name)
        if name.endswith('.wav') and name.split('_')[0] in songs:
            aud.Sound.file(path).write(path[:-4] + '.ogg', 44100, 1, aud.FORMAT_S16, aud.CONTAINER_OGG, aud.CODEC_VORBIS, 112000)
            os.remove(path)
print('rendered', *wanted)
