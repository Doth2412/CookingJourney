"""Sound building blocks on numpy arrays. Everything is mono, from -1 to 1."""
import os
import wave
import numpy as np

RATE = 44100
TAU = 2 * np.pi
rng = np.random.default_rng(7)


def t(seconds):
    return np.arange(int(seconds * RATE)) / RATE


def env(n, attack=.003, decay=None, curve=5.0):
    """Rises fast and falls like something that was hit."""
    x = np.arange(n) / RATE
    decay = decay or n / RATE
    e = np.exp(-curve * x / decay)
    a = max(1, int(attack * RATE))
    e[:a] *= np.linspace(0, 1, a)
    tail = min(n, int(.004 * RATE))
    e[-tail:] *= np.linspace(1, 0, tail)
    return e


def sweep(f0, f1, seconds, shape=1.0):
    """Phase of a tone that glides from f0 to f1."""
    x = np.linspace(0, 1, int(seconds * RATE)) ** shape
    return TAU * np.cumsum(f0 * (f1 / f0) ** x) / RATE


def noise(seconds):
    return rng.uniform(-1, 1, int(seconds * RATE))


def band(x, low, high, slope=1.5):
    """Keeps a band of frequencies. The ends of a loop still meet."""
    f = np.fft.rfftfreq(len(x), 1 / RATE)
    g = 1 / (1 + (low / np.maximum(f, 1e-3)) ** (2 * slope)) / (1 + (f / high) ** (2 * slope))
    return np.fft.irfft(np.fft.rfft(x) * g, len(x))


def room(x, seconds=.35, wet=.25, tone=5000, loop=False):
    """A small reverb. In a loop the tail runs over into the start."""
    tail = np.random.default_rng(3).normal(0, 1, int(seconds * RATE)) * np.exp(-6 * np.linspace(0, 1, int(seconds * RATE)))
    tail = band(tail, 150, tone)
    tail /= np.sqrt(np.sum(tail ** 2))
    n = len(x) if loop else len(x) + len(tail)
    size = n if loop else int(2 ** np.ceil(np.log2(n)))
    source = x if loop else np.pad(x, (0, size - len(x)))
    if loop and len(tail) > n:
        tail = tail[:n]
    wet_part = np.fft.irfft(np.fft.rfft(source, size) * np.fft.rfft(tail, size), size)[:n]
    dry = x if loop else np.pad(x, (0, n - len(x)))
    return dry + wet * wet_part


def mix(*parts):
    """Adds (start in seconds, sound) pairs."""
    n = max(int(s * RATE) + len(x) for s, x in parts)
    out = np.zeros(n)
    for s, x in parts:
        i = int(s * RATE)
        out[i:i + len(x)] += x
    return out


def level(x, peak=.8):
    m = np.max(np.abs(x))
    return x * (peak / m) if m > 0 else x


def save(path, x):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with wave.open(path, 'wb') as f:
        f.setnchannels(1)
        f.setsampwidth(2)
        f.setframerate(RATE)
        f.writeframes((np.clip(x, -1, 1) * 32767).astype('<i2').tobytes())


def hz(note):
    """Midi number to frequency."""
    return 440 * 2 ** ((note - 69) / 12)


# --- instruments: each returns one note ---------------------------------------
def pluck(f, seconds, bright=.5, damp=.996):
    """A plucked string: a burst of noise running around a loop that dulls it."""
    # The averaging adds half a sample to each round. What is left is corrected by playing it a little faster or slower.
    period = max(8, int(round(RATE / f - .5)))
    speed = f * (period + .5) / RATE
    n = int(seconds * RATE)
    line = band(np.random.default_rng(int(f * 10)).uniform(-1, 1, period), 40, 1500 + 9000 * bright)
    rows = [line]
    for _ in range(int(n * speed) // period + 2):
        line = damp * .5 * (line + np.roll(line, 1))
        rows.append(line)
    string = np.concatenate(rows)
    return np.interp(np.arange(n) * speed, np.arange(len(string)), string) * env(n, .001, seconds, 2.5)


def bell(f, seconds, ratio=3.5, index=1.6):
    x = t(seconds)
    e = env(len(x), .002, seconds, 5)
    return np.sin(TAU * f * x + index * e ** 2 * np.sin(TAU * f * ratio * x)) * e


def organ(f, seconds, parts=(1, .5, .3, .15), attack=.02, vibrato=0):
    x = t(seconds)
    ph = TAU * f * x + vibrato * np.sin(TAU * 5.5 * x) * np.clip(x * 4 - .6, 0, 1)
    y = sum(a * np.sin(ph * (i + 1)) for i, a in enumerate(parts))
    n = len(x)
    e = np.ones(n)
    a, r = int(attack * RATE), int(min(.06, seconds / 3) * RATE)
    e[:a] = np.linspace(0, 1, a)
    e[-r:] *= np.linspace(1, 0, r)
    return y * e


def saw(f, seconds, bright=1800, detune=.006, attack=.01, curve=1.5):
    x = t(seconds)
    y = sum(2 * ((x * f * (1 + d) + p) % 1) - 1 for d, p in ((-detune, 0), (0, .3), (detune, .6)))
    return band(y, 40, bright) * env(len(x), attack, seconds, curve)


def kick(deep=1.0):
    return np.sin(sweep(150, 46 * deep, .22, .35)) * env(int(.22 * RATE), .001, .22, 5)


def snare(tone=190, snap=1.0):
    n = int(.17 * RATE)
    return .6 * np.sin(sweep(tone * 1.3, tone, .17)) [:n] * env(n, .001, .1, 6) + snap * band(noise(.17), 1200, 9000) * env(n, .001, .15, 6)


def hat(seconds=.05, soft=1.0):
    return soft * band(noise(seconds), 6500, 15000) * env(int(seconds * RATE), .001, seconds, 6)


def brush(seconds=.16):
    n = int(seconds * RATE)
    return band(noise(seconds), 1800, 8000) * np.sin(np.linspace(0, np.pi, n)) ** 1.5 * .7
