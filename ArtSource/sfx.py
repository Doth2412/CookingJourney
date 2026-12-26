"""Every sound effect and customer voice. The names match the Sound enum in the game."""
from synth import *

SOUNDS = {}


def sound(function):
    SOUNDS[function.__name__] = function
    return function


def thump(f0, f1, s, curve=6):
    return np.sin(sweep(f0, f1, s, .5)) * env(int(s * RATE), .001, s, curve)


@sound
def Pick():
    return room(mix((0, .8 * np.sin(sweep(420, 880, .07)) * env(int(.07 * RATE), .002, .07, 3)), (0, .25 * band(noise(.04), 1500, 7000) * env(int(.04 * RATE)))), .12, .15)


@sound
def Place():
    return room(mix((0, thump(210, 95, .13)), (0, .35 * band(noise(.05), 500, 3500) * env(int(.05 * RATE), .001, .05)), (.045, .3 * thump(160, 90, .08))), .15, .2)


@sound
def Flip():
    """A metal scrape, a whoosh and the wet landing."""
    scrape = band(noise(.09), 2500, 9000) * np.linspace(.2, 1, int(.09 * RATE)) * (1 + .5 * np.sin(TAU * 90 * t(.09)))
    whoosh = band(noise(.16), 400, 2200) * np.sin(np.linspace(0, np.pi, int(.16 * RATE))) ** 2
    hiss = band(noise(.4), 3000, 12000) * env(int(.4 * RATE), .004, .4, 5)
    return mix((0, .4 * scrape), (.07, .8 * whoosh), (.21, thump(190, 80, .12)), (.21, .7 * hiss))


@sound
def Perfect():
    return room(mix((0, bell(1318.5, .5)), (.07, bell(1975.5, .7)), (.07, .3 * bell(3951, .4))), .5, .35)


@sound
def Trash():
    parts = [(0, thump(140, 70, .2))]
    for i in range(7):
        s = rng.uniform(.05, .1)
        parts.append((.02 + i * .035, rng.uniform(.3, .8) * band(noise(s), rng.uniform(300, 900), rng.uniform(2000, 5000)) * env(int(s * RATE))))
    return room(mix(*parts), .2, .3)


@sound
def Bell():
    x = t(1.6)
    y = sum(a * np.sin(TAU * f * x) * np.exp(-d * x) for f, a, d in ((2093, 1, 3.2), (2099, .6, 3), (4400, .5, 5), (6310, .3, 8), (8900, .2, 14)))
    y[:60] *= np.linspace(0, 1, 60)
    return room(y, .6, .25, 9000)


@sound
def Cash():
    """Ka-ching."""
    click = band(noise(.03), 1500, 8000) * env(int(.03 * RATE), .001, .03)
    return room(mix((0, .8 * click), (.05, .8 * click), (.09, bell(2093, .35, 2.7, 2)), (.15, bell(2637, .6, 2.7, 2)), (.17, .4 * bell(4186, .4))), .35, .25)


@sound
def Cheer():
    return room(mix(*[(i * .065, .8 * bell(hz(n), .5, 2, 1)) for i, n in enumerate((72, 76, 79, 84))], (.26, .5 * bell(hz(88), .7, 2, 1))), .5, .35)


@sound
def Refuse():
    """Nuh-uh."""
    part = lambda f, s: organ(f, s, (1, .7, .5, .4, .3), .01)
    return band(mix((0, part(196, .14)), (.19, part(155, .26))), 90, 2400)


@sound
def Buy():
    return room(mix(*[(i * .07, bell(hz(n), .55, 3, 1.2)) for i, n in enumerate((67, 71, 74, 79))], (0, .4 * Cash())), .4, .3)


@sound
def Throw():
    s = .24
    return band(noise(s), 500, 1600) * np.sin(np.linspace(0, np.pi, int(s * RATE))) ** 2 + .25 * np.sin(sweep(300, 700, s)) * np.sin(np.linspace(0, np.pi, int(s * RATE))) ** 3


@sound
def Splat():
    drops = [(.05 + i * .03, .4 * np.sin(sweep(500 + 200 * rng.random(), 250, .04)) * env(int(.04 * RATE))) for i in range(4)]
    return mix((0, thump(170, 60, .16)), (0, band(noise(.2), 300, 2600) * env(int(.2 * RATE), .001, .2, 5)), *drops)


@sound
def Shot():
    """A cork gun, not a weapon."""
    return room(mix((0, thump(520, 85, .13, 4)), (0, .5 * band(noise(.05), 800, 6000) * env(int(.05 * RATE), .001, .05)), (.06, .25 * thump(900, 500, .05))), .2, .25)


@sound
def Spray():
    s = .14
    return .7 * band(noise(s), 1800, 7500) * np.sin(np.linspace(0, np.pi, int(s * RATE)))


@sound
def Season():
    """Shakes of a shaker, then a sparkle."""
    shake = lambda: band(noise(.05), 4000, 12000) * np.sin(np.linspace(0, np.pi, int(.05 * RATE)))
    return room(mix((0, .6 * shake()), (.08, .7 * shake()), (.16, .8 * shake()), (.22, .5 * bell(1568, .35)), (.28, .5 * bell(2349, .5))), .3, .3)


@sound
def Done():
    return room(mix((0, thump(180, 90, .1)), (.03, .7 * bell(784, .25, 2, .8)), (.1, .7 * bell(1175, .4, 2, .8))), .25, .25)


@sound
def Knock():
    return room(mix(*[(i * .09, a * (thump(230, 140, .08) + .4 * bell(610, .08, 1.7, 2)[:int(.08 * RATE)])) for i, a in enumerate((1, .8))]), .2, .3)


@sound
def Break():
    """A machine gives up: a falling whirr, sparks and a boing."""
    s = .8
    whirr = np.sign(np.sin(sweep(420, 55, s))) * np.linspace(1, .1, int(s * RATE))
    boing = np.sin(sweep(240, 130, .5) + 5 * np.sin(TAU * 17 * t(.5))) * env(int(.5 * RATE), .003, .5, 3)
    sparks = [(rng.uniform(0, .5), .6 * band(noise(.03), 3000, 12000) * env(int(.03 * RATE), .001, .03)) for _ in range(7)]
    return room(mix((0, .5 * band(whirr, 80, 1800)), (.45, .8 * boing), *sparks), .25, .25)


@sound
def Demolish():
    s = 2.0
    rumble = band(noise(s), 25, 180) * env(int(s * RATE), .01, s, 3) * 4
    parts = [(0, rumble), (0, 1.2 * thump(110, 32, .6, 3))]
    for i in range(26):
        d = rng.uniform(.05, .16)
        parts.append((abs(rng.normal(.1, .5)) % 1.6, rng.uniform(.2, .7) * band(noise(d), rng.uniform(150, 500), rng.uniform(1200, 4000)) * env(int(d * RATE))))
    return room(mix(*parts), .7, .4, 3000)


@sound
def Click():
    return mix((0, .7 * thump(620, 480, .035, 4)), (0, .2 * band(noise(.015), 2000, 9000) * env(int(.015 * RATE))))


@sound
def Paper():
    s = .32
    crackle = band(noise(s), 1800, 9000) * (.3 + .7 * (rng.random(int(s * RATE)) > .995).astype(float).cumsum() % 2)
    return crackle * np.sin(np.linspace(0, np.pi, int(s * RATE)))


@sound
def Door():
    """The little bell above the door."""
    return room(mix((0, .5 * bell(2637, .7, 2.76, 1)), (.11, .4 * bell(2217, .8, 2.76, 1)), (.24, .25 * bell(2637, .6, 2.76, 1))), .5, .3)


@sound
def Step():
    return thump(120, 70, .07) * .8 + .3 * band(noise(.07), 300, 1800) * env(int(.07 * RATE), .001, .05)


@sound
def Chase():
    """A small squeak of a fan that runs away."""
    return np.sin(sweep(900, 1700, .09) + 2 * np.sin(TAU * 40 * t(.09))) * env(int(.09 * RATE), .005, .09, 2)


# --- loops ----------------------------------------------------------------
def crackle(seconds, per_second, low, high):
    """Random tiny pops, wrapped so that the loop has no seam."""
    n = int(seconds * RATE)
    out = np.zeros(n)
    for _ in range(int(seconds * per_second)):
        d = rng.uniform(.002, .012)
        pop = band(noise(max(d, .003)), low, high) * env(int(max(d, .003) * RATE), .0005)
        i = rng.integers(0, n)
        idx = (i + np.arange(len(pop))) % n
        out[idx] += pop * rng.uniform(.3, 1) ** 2
    return out


def slow_wave(seconds, count, depth):
    return 1 + depth * sum(np.sin(TAU * k * np.arange(int(seconds * RATE)) / (seconds * RATE) + p) for k, p in ((count, 0), (count * 2 + 1, 1), (count * 3 + 2, 4))) / 3


@sound
def Sizzle():
    s = 4
    return band(noise(s), 2600, 11000) * slow_wave(s, 3, .35) * .45 + crackle(s, 140, 1800, 9000) * 1.6 + band(noise(s), 200, 700) * .12


@sound
def Fry():
    s = 4
    n = int(s * RATE)
    out = band(noise(s), 1500, 7500) * slow_wave(s, 4, .3) * .35 + crackle(s, 60, 1200, 6000)
    for _ in range(120):  # bubbles
        d = rng.uniform(.02, .06)
        f = rng.uniform(280, 900)
        b = np.sin(sweep(f, f * 1.7, d)) * np.sin(np.linspace(0, np.pi, int(d * RATE))) ** 2
        out[(rng.integers(0, n) + np.arange(len(b))) % n] += b * rng.uniform(.1, .4)
    return out


@sound
def Pour():
    s = 2
    n = int(s * RATE)
    out = band(noise(s), 700, 5000) * slow_wave(s, 5, .3) * .5
    for _ in range(90):
        d = rng.uniform(.015, .04)
        f = rng.uniform(500, 1500)
        b = np.sin(sweep(f, f * 1.4, d)) * np.sin(np.linspace(0, np.pi, int(d * RATE))) ** 2
        out[(rng.integers(0, n) + np.arange(len(b))) % n] += b * rng.uniform(.1, .4)
    return out


@sound
def Machine():
    s = 2
    x = np.arange(int(s * RATE)) / RATE
    hum = np.sin(TAU * 55 * x) + .5 * np.sin(TAU * 110 * x + 1) + .3 * np.sin(TAU * 220 * x)
    chug = band(noise(s), 200, 1400) * (np.sin(TAU * 4 * x) > .6) * 1.3
    return .4 * hum * (1 + .2 * np.sin(TAU * 8 * x)) + band(chug, 100, 2500)


@sound
def Crowd():
    """Many voices at once. No words can be heard."""
    s = 8
    n = int(s * RATE)
    out = np.zeros(n)
    for _ in range(26):
        f = rng.uniform(95, 260)
        at = rng.uniform(0, s)
        for _ in range(9):
            v = syllable(f * rng.uniform(.9, 1.15), rng.uniform(.09, .2), rng.integers(0, 5))
            i = int(at * RATE)
            out[(i + np.arange(len(v))) % n] += v * rng.uniform(.4, 1)
            at += rng.uniform(.12, .32)
    return room(band(out, 150, 1900), 1.2, .9, 2500, loop=True)


# --- voices -----------------------------------------------------------------
VOWELS = ((750, 1250, 2600), (400, 2100, 2800), (480, 950, 2500), (330, 850, 2300), (560, 1750, 2500))  # a, i-e, o, u, e


def syllable(f, seconds, vowel, glide=1.0, rough=0.0, metal=False, size=1.0):
    """A buzz shaped by a mouth."""
    ph = sweep(f, f * glide, seconds)
    n = len(ph)
    if metal:
        source = np.sign(np.sin(ph)) * .6 + .3 * np.sin(ph * 2.01)
    else:
        source = sum(np.sin(ph * k) / k ** .9 for k in range(1, 22) if f * k < 7000)
    if rough:
        source *= 1 + rough * np.sin(TAU * 31 * np.arange(n) / RATE)
    spectrum, freq = np.fft.rfft(source), np.fft.rfftfreq(n, 1 / RATE)
    gain = .04 + sum(a * np.exp(-((freq - c * size) / (90 + c * size * .08)) ** 2) for c, a in zip(VOWELS[vowel], (1, .6, .25)))
    y = np.fft.irfft(spectrum * gain, n)
    return y * np.sin(np.linspace(0, np.pi, n)) ** .6


VOICES = {
    # customer: (pitch, seconds per syllable, options)
    'neighbour': (165, .11, {}), 'hurried': (205, .07, {}), 'mr-bay': (105, .16, {'rough': .25}), 'tourists': (245, .1, {'size': 1.12}),
    'reviewer': (125, .14, {}), 'celebrity': (300, .12, {'size': 1.15}), 'robot': (150, .1, {'metal': True}),
    'alien': (420, .08, {'size': 1.35, 'rough': .5}), 'future-self': (140, .12, {'rough': .12}),
}
# Notes in half steps above the speaker's own pitch.
MOODS = {'Hello': ((0, 3, 5), 1.12), 'Thanks': ((4, 7, 5, 9), 1.15), 'Angry': ((2, 1, -1, -4), .82)}


def voice(customer, mood):
    pitch, length, options = VOICES[customer]
    notes, glide = MOODS[mood]
    options = dict(options)
    if mood == 'Angry':
        options['rough'] = options.get('rough', 0) + .5
    parts, at = [], 0
    for i, note in enumerate(notes):
        s = length * (1.7 if i == len(notes) - 1 else 1) * rng.uniform(.9, 1.1)
        parts.append((at, syllable(pitch * 2 ** (note / 12), s, int(rng.integers(0, 5)), glide, **options)))
        at += s * .92
    return room(mix(*parts), .15, .12)


LOUDNESS = {'Step': .3, 'Click': .5, 'Pick': .6, 'Spray': .5, 'Door': .45, 'Crowd': .5, 'Machine': .5, 'Chase': .5, 'Paper': .5, 'Throw': .6}


def render(folder):
    for name, make in SOUNDS.items():
        save(os.path.join(folder, 'Sfx', name + '.wav'), level(make(), LOUDNESS.get(name, .8)))
    for customer in VOICES:
        for mood in MOODS:
            save(os.path.join(folder, 'Voices', '%s_%s.wav' % (customer.replace('-', '_'), mood)), level(voice(customer, mood), .7))
