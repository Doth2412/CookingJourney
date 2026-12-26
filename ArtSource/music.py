"""One theme in five dresses. Each act has four layers that loop together: Bed, Drums, Melody and Sparkle."""
from synth import *

# The theme of the game, over eight bars of C, Am, F, G, C, Am, F-G, C. (beat, midi note, beats)
THEME = [(0, 76, 1), (1, 79, .5), (1.5, 76, .5), (2, 72, 1.5), (4, 74, .5), (4.5, 76, .5), (5, 72, 1), (6, 69, 1.5),
         (8, 69, .5), (8.5, 72, .5), (9, 77, 1), (10, 76, .5), (10.5, 74, .5), (11, 72, 1), (12, 74, 2), (14.5, 71, .5), (15, 74, 1),
         (16, 76, 1), (17, 79, .5), (17.5, 84, 1), (19, 79, 1), (20, 81, .5), (20.5, 79, .5), (21, 76, 1), (22, 72, 1.5),
         (24, 77, .5), (24.5, 76, .5), (25, 74, 1), (26, 71, .5), (26.5, 74, .5), (27, 79, 1), (28, 72, 2.5)]
ANSWER = [(0, 67, .5), (.5, 72, .5), (1, 76, 1), (2.5, 74, .5), (3, 72, 1), (4, 69, 1.5), (6, 72, .5), (6.5, 76, 1),
          (8, 77, 1), (9, 76, .5), (9.5, 74, .5), (10, 72, 1.5), (12, 71, 1), (13, 74, 1), (14, 79, 1.5),
          (16, 84, 1), (17, 83, .5), (17.5, 79, 1), (19, 76, 1), (20, 81, 1.5), (22, 76, 1.5),
          (24, 77, 1), (25, 81, 1), (26, 79, 1), (27, 74, 1), (28, 72, .5), (28.5, 76, .5), (29, 84, 2)]
SONG = THEME + [(b + 32, n, d) for b, n, d in ANSWER]
C, AM, F, G, EM, DM = (48, (60, 64, 67)), (45, (57, 60, 64)), (41, (57, 60, 65)), (43, (59, 62, 67)), (40, (59, 64, 67)), (38, (57, 62, 65))
BARS = [C, AM, F, G, C, AM, (41, (57, 60, 65)), C, C, EM, F, G, C, AM, DM, C]
BEATS = 64


class Track:
    def __init__(self, bpm):
        self.beat = 60 / bpm
        self.n = int(round(BEATS * self.beat * RATE))
        self.data = np.zeros(self.n)

    def put(self, beat, x, gain=1.0):
        """Notes that ring over the end carry on at the start."""
        i = int(beat * self.beat * RATE)
        while len(x):
            i %= self.n
            k = min(len(x), self.n - i)
            self.data[i:i + k] += x[:k] * gain
            x, i = x[k:], i + k

    def done(self, wet=.2, seconds=.8, tone=5000, rms=.11):
        y = room(self.data, seconds, wet, tone, loop=True)
        y *= rms / np.sqrt(np.mean(y ** 2))
        return np.tanh(y * 1.1) / 1.1


def swing(beat, amount):
    """Moves the second half of each beat back."""
    whole = np.floor(beat)
    return whole + (beat - whole) * 1 if beat % 1 != .5 else whole + .5 + amount


def melody(track, play, shift=0, late=0.0, gain=1.0, notes=SONG):
    for beat, note, beats in notes:
        track.put(swing(beat, late), play(hz(note + shift), beats * track.beat), gain)


def corner_diner():
    """Act one: ukulele, brushes and somebody whistling."""
    bpm, sw = 104, .12
    bed, drums, lead, sparkle = [Track(bpm) for _ in range(4)]
    for i, (root, chord) in enumerate(BARS):
        b = i * 4
        for beat, note in ((0, root), (2, root + 7)):
            bed.put(b + beat, pluck(hz(note), 1.0, .15, .997), 1.6)
        for beat, up in ((0, 0), (1, 0), (1.5, 1), (2.5, 1), (3, 0), (3.5, 1)):
            for k, note in enumerate(chord[::-1] if up else chord):
                bed.put(swing(b + beat, sw) + k * .025, pluck(hz(note + 12), .55, .6, .99), .33)
        for beat in range(4):
            drums.put(b + beat, brush(.2), .8 if beat % 2 else .45)
            drums.put(swing(b + beat + .5, sw), hat(.04), .22)
        drums.put(b, kick(1.2), .7)
        drums.put(b + 2, kick(1.2), .5)
        drums.put(b + 1, snare(210, .4), .3)
        drums.put(b + 3, snare(210, .4), .3)
        for beat, k in ((0, 0), (.5, 1), (1, 2), (2, 1), (2.5, 2), (3, 0)):
            sparkle.put(swing(b + beat, sw), bell(hz(chord[k] + 24), .6, 4, .8), .5)

    def whistle(f, s):
        x = t(s * .95)
        breath = band(noise(s * .95), f * .8, f * 1.3, 3)[:len(x)] * .25
        return (organ(f, s * .95, (1, .06), .04, .22) + breath * organ(f, s * .95, (1,), .04) ** 2)
    melody(lead, whistle, 12, sw)
    return [bed.done(.18), drums.done(.15, .4), lead.done(.35, 1.0), sparkle.done(.4, 1.2)]


def retro_diner():
    """Act two: rock and roll with a piano, a walking bass and a saxophone."""
    bpm, sw = 138, .16
    bed, drums, lead, sparkle = [Track(bpm) for _ in range(4)]
    for i, (root, chord) in enumerate(BARS):
        b = i * 4
        minor = (chord[1] - chord[0]) == 3 or root in (45, 40, 38)
        for beat, step in enumerate((0, 3 if minor else 4, 7, 9)):
            note = root + step if root + step < 55 else root + step - 12
            bed.put(b + beat, pluck(hz(note), .5, .12, .996), 1.8)
            bed.put(b + beat, organ(hz(note), .3, (1, .3), .01), .35)
        for beat in (.5, 1.5, 2.5, 3.5):
            for note in chord:
                bed.put(swing(b + beat, sw), bell(hz(note + 12), .3, 1, 1.4), .3)
        for beat in range(4):
            drums.put(b + beat, hat(.07), .4)
            drums.put(swing(b + beat + .5, sw), hat(.04), .3)
        for beat in (0, 2, 2.5):
            drums.put(swing(b + beat, sw), kick(), .9)
        for beat in (1, 3):
            drums.put(b + beat, snare(180, .9), .6)
        if i % 8 == 7:
            for k in range(6):
                drums.put(b + 2 + k / 3, snare(150 + 30 * k, .5), .4)
        for k in range(12):
            if k % 3 != 1:
                sparkle.put(b + k / 3, bell(hz(chord[k % 3] + 24), .22, 1, 1.8), .5 if k % 3 else .7)

    def sax(f, s):
        y = organ(f, s * .92, (1, .8, .75, .5, .4, .3, .22, .15, .1), .03, .3)
        return band(y + .12 * band(noise(s * .92), 900, 3500)[:len(y)] * np.abs(y), 180, 2900)
    melody(lead, sax, -12, sw)
    return [bed.done(.15, .5), drums.done(.15, .35), lead.done(.25, .7, 3500), sparkle.done(.25, .6)]


def food_complex():
    """Act three: shiny electro funk."""
    bpm = 120
    bed, drums, lead, sparkle = [Track(bpm) for _ in range(4)]
    for i, (root, chord) in enumerate(BARS):
        b = i * 4
        for beat, step, d in ((0, 0, .4), (.75, 0, .2), (1.5, 12, .2), (2, 0, .4), (2.75, 10, .2), (3.25, 7, .2), (3.5, 12, .25)):
            bed.put(b + beat, saw(hz(root + step), d * .9, 700, .004, .004, 2.5), .8)
        for beat in (.5, 1.5, 2.5, 3.25):
            for note in (*chord, chord[0] + 10):
                bed.put(b + beat, saw(hz(note + 12), .17, 2600, .008, .004, 3), .16)
        for beat in range(4):
            drums.put(b + beat, kick(.95), 1)
            drums.put(b + beat + .5, hat(.11), .55)
            for q in (.25, .75):
                drums.put(b + beat + q, hat(.03), .25)
        for beat in (1, 3):
            drums.put(b + beat, snare(200, 1), .55)
            drums.put(b + beat + .012, band(noise(.09), 900, 5000) * env(int(.09 * RATE), .001, .09), .5)
        for k in range(16):
            sparkle.put(b + k / 4, saw(hz(chord[(k * 2) % 3] + 24 + 12 * (k % 4 == 3)), .11, 4200, .003, .002, 4), .4 if k % 4 else .6)
    melody(lead, lambda f, s: saw(f, s * .9, 3200, .007, .012, 1.0) + .5 * organ(f, s * .9, (1,), .01, .25))
    return [bed.done(.15, .5), drums.done(.1, .3), lead.done(.3, .8), sparkle.done(.4, 1.0)]


def space_station():
    """Act four: wide, slow chords, a heartbeat and stars."""
    bpm = 108
    bed, drums, lead, sparkle = [Track(bpm) for _ in range(4)]
    for i, (root, chord) in enumerate(BARS):
        b = i * 4
        for k in range(8):
            bed.put(b + k / 2, saw(hz(root - 12 + (12 if k % 2 else 0)), bed.beat * .45, 520, .005, .005, 2), .9)
        for note in chord:
            pad = saw(hz(note + 12), 4.4 * bed.beat, 1500, .009, .4, .6)
            bed.put(b, pad, .16)
        for beat in (0, 2):
            drums.put(b + beat, kick(.9), 1)
        drums.put(b + 1.75, kick(.9), .5)
        for beat in (1, 3):
            drums.put(b + beat, room(snare(170, 1), .35, .7), .5)
        for k in range(8):
            drums.put(b + k / 2, hat(.04), .35 if k % 2 else .2)
        for k in range(16):
            note = (*chord, chord[0] + 12)[(k * 3) % 4] + 24
            sparkle.put(b + k / 4, bell(hz(note), .45, 2, 1.2), .3 + .2 * (k % 4 == 0))

    def theremin(f, s):
        return organ(f, s, (1, .35, .18, .06), .06, .45)
    melody(lead, theremin)
    return [bed.done(.35, 1.6), drums.done(.2, .6), lead.done(.55, 1.8), sparkle.done(.6, 2.0)]


def old_counter():
    """The epilogue: the theme on a music box, with nothing around it but a slow guitar."""
    bed, lead = Track(76), Track(76)
    for i, (root, chord) in enumerate(BARS):
        for k, note in enumerate((root, chord[0], chord[1], chord[2], chord[1], chord[2])):
            bed.put(i * 4 + k * .5 + (.5 if k > 2 else 0), pluck(hz(note), 2.2, .3, .998), 1.2 if k == 0 else .6)
    melody(lead, lambda f, s: bell(f, max(s, 1.2), 4, .7), 0, 0, .9)
    return [bed.done(.4, 1.6), np.zeros(0), lead.done(.55, 2.0, rms=.08), np.zeros(0)]


SONGS = {'Act1': corner_diner, 'Act2': retro_diner, 'Act3': food_complex, 'Act4': space_station, 'Epilogue': old_counter}
LAYERS = ('Bed', 'Drums', 'Melody', 'Sparkle')


def render(folder, wanted=None):
    for song, make in SONGS.items():
        if wanted and song not in wanted:
            continue
        for layer, data in zip(LAYERS, make()):
            if len(data):
                save(os.path.join(folder, 'Music', '%s_%s.wav' % (song, layer)), data)
