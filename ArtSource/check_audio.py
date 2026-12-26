"""blender -b --factory-startup -P check_audio.py   Measures what ears would complain about first."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import aud
import numpy as np
import music
from synth import RATE, hz

folder = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'CookingJourney', 'Audio')
bad = []


def load(path):
    return aud.Sound.file(path).data()[:, 0].astype(float)


def cents(x, f):
    """How far the strongest tone near f is from f."""
    size = 1 << 18
    s = np.abs(np.fft.rfft(x * np.hanning(len(x)), size))
    lo, hi = int(f * .94 * size / RATE), int(f * 1.06 * size / RATE) + 1
    return 1200 * np.log2((lo + np.argmax(s[lo:hi])) * RATE / size / f)


for kind in ('Sfx', 'Voices', 'Music'):
    for name in sorted(os.listdir(os.path.join(folder, kind))):
        if name.endswith('.meta'):
            continue
        x = load(os.path.join(folder, kind, name))
        peak, rms = np.abs(x).max(), np.sqrt(np.mean(x ** 2))
        line = '%-24s %6.2fs peak %.2f rms %.3f dc %+.4f' % (name, len(x) / RATE, peak, rms, x.mean())
        if kind == 'Music' or name in ('Sizzle.wav', 'Fry.wav', 'Pour.wav', 'Machine.wav', 'Crowd.wav'):
            step = np.abs(np.diff(x))
            seam = abs(x[0] - x[-1])
            line += '  seam %.3f (usual step %.3f)' % (seam, np.percentile(step, 99))
            if seam > np.percentile(step, 99.9) * 2 + .01:
                bad.append(name + ' clicks when it loops')
        if peak > .999 or rms < .004 or not np.isfinite(x).all():
            bad.append(name + ' level')
        if name.endswith('Melody.ogg'):
            beat = len(x) / music.BEATS
            shift = {'Act1': 12, 'Act2': -12}.get(name.split('_')[0], 0)
            off = [cents(x[int((b + .12) * beat):int((b + d) * beat)], hz(n + shift)) for b, n, d in music.SONG if d >= 1]
            line += '  tuning off by %.0f cents (median)' % np.median(np.abs(off))
            if np.median(np.abs(off)) > 15:
                bad.append(name + ' out of tune')
        print('>', line)
for song in ('Act1', 'Act2', 'Act3', 'Act4'):
    sizes = {len(load(os.path.join(folder, 'Music', '%s_%s.ogg' % (song, l)))) for l in music.LAYERS}
    print('>', song, 'layer lengths', sizes)
    if len(sizes) > 1:
        bad.append(song + ' layers drift')
from synth import pluck
for n in (45, 57, 72, 79):
    print('> pluck', n, 'off by %.1f cents' % cents(pluck(hz(n), 1.0), hz(n)))
print('> PROBLEMS', bad)
