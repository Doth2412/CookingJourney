"""Customers: a bean, loose hands and feet, no rig. The game moves the parts. They face +z.
Parts: Body, Eyes, HandL, HandR, FootL, FootR and sometimes Extra."""
from kit import *


class Bean:
    def __init__(self, color, r=.33, h=1.6, squash=.88, foot='choc', hand='skin', y0=.08, eye_y=None, eyes=True, pupils='black'):
        self.r, self.h, self.squash, self.y0 = r, h, squash, y0
        self.body = Mesh('Body', (0, y0, 0))
        self.body.capsule((0, y0, 0), r, h - y0, color, segs=24, scale=(1, 1, squash), rings=7)
        self.eye_y = eye_y or h - r * .95
        self.eyes = Mesh('Eyes', (0, self.eye_y, 0))
        if eyes:
            for s in (-1, 1):
                x, z = self.on(s * .33, self.eye_y)
                self.eyes.ball((x, self.eye_y, z - .012), (.062, .078, .035), 'white', 16, 10)
                self.eyes.ball((x - s * .006, self.eye_y - .002, z + .016), (.03, .04, .016), pupils, 12, 8)
                self.eyes.ball((x - s * .006 + .012, self.eye_y + .014, z + .029), (.009, .011, .005), 'white', 8, 6)
        self.hands, self.feet = [], []
        for n, s in (('L', -1), ('R', 1)):
            hx = s * (r + .1)
            hand_mesh = Mesh('Hand' + n, (hx, .72, .06))
            hand_mesh.ball((hx, .72, .06), (.075, .082, .075), hand, 14, 10)
            hand_mesh.ball((hx - s * .05, .745, .1), (.028, .038, .028), hand, 10, 6)
            self.hands.append(hand_mesh)
            fx = s * r * .47
            foot_mesh = Mesh('Foot' + n, (fx, .1, 0))
            foot_mesh.ball((fx, .0, .045), (.095, .1, .15), foot, 14, 8, cut=0)
            self.feet.append(foot_mesh)

    def radius(self, y):
        y -= self.y0
        top = self.h - self.y0
        if y < self.r:
            return math.sqrt(max(0, self.r ** 2 - (self.r - y) ** 2))
        if y > top - self.r:
            return math.sqrt(max(0, self.r ** 2 - (y - top + self.r) ** 2))
        return self.r

    def on(self, side, y):
        """The point on the front surface at `side` of the radius."""
        k = self.radius(y)
        x = side * k
        return x, math.sqrt(max(0, k * k - x * x)) * self.squash

    def shell(self, y0, y1, color, grow=.012, steps=7, mesh=None):
        ys = [y0 + (y1 - y0) * i / steps for i in range(steps + 1)]
        p = [(self.radius(y0) - .01, y0)] + [(self.radius(y) + grow, y) for y in ys] + [(self.radius(y1) - .01, y1)]
        (mesh or self.body).lathe([(max(r, .001), y) for r, y in p], color, segs=24, scale=(1, 1, self.squash))
        return self

    def mouth(self, y, w=.07, bend=.02, color='wine', r=.008):
        pts = []
        for i in range(7):
            t = i / 6 * 2 - 1
            yy = y + (t * t - 1) * bend
            k = self.radius(yy)
            x = t * w
            pts.append((x, yy, math.sqrt(k * k - x * x) * self.squash + .002))
        self.body.tube(pts, r, color, 6)
        return self

    def brows(self, color, dy=.105, tilt=0, w=.1, h=.022):
        for s in (-1, 1):
            x, z = self.on(s * .33, self.eye_y + dy)
            self.body.box((x, self.eye_y + dy, z + .006), (w, h, .025), color, .008, (0, s * 18, s * tilt))
        return self

    def cheeks(self, color='pink'):
        for s in (-1, 1):
            x, z = self.on(s * .62, self.eye_y - .11)
            self.body.ball((x, self.eye_y - .11, z - .004), (.045, .03, .014), color, 12, 6, (0, s * 35, 0))
        return self

    def sleeve(self, color):
        for m, s in zip(self.hands, (-1, 1)):
            m.torus((s * (self.r + .1), .79, .055), .052, .024, color, (0, 0, s * 12), 16, 8)
        return self

    def parts(self, *extra):
        return [self.body, self.eyes, *self.hands, *self.feet, *extra]


@model('People')
def neighbour():
    """The first regular: striped shirt, curl of hair, big smile."""
    b = Bean('skin', h=1.6)
    for i in range(6):
        b.shell(.36 + i * .075, .36 + (i + 1) * .075, 'blue' if i % 2 == 0 else 'paper', .014, 2)
    b.shell(.1, .37, 'navy', .012)
    b.mouth(1.11, .08, .035).cheeks().brows('choc').sleeve('blue')
    m = b.body
    for i in range(9):
        a = i / 9 * TAU
        m.ball((math.cos(a) * .15, 1.55, math.sin(a) * .13 - .03), (.12, .085, .12), 'choc', 12, 8)
    m.ball((0, 1.61, -.02), (.15, .07, .14), 'choc', 12, 8)
    m.ball((.05, 1.655, .11), (.07, .05, .06), 'choc', 12, 8)
    return b.parts()


@model('People')
def hurried():
    """Office worker who is late: tie, briefcase, headset, sweat."""
    b = Bean('blush', r=.29, h=1.72, foot='black')
    b.shell(.1, .5, 'ink', .012).shell(.48, 1.05, 'paper', .012)
    b.mouth(1.24, .045, -.02).brows('ink', tilt=-14).sleeve('paper')
    m = b.body
    z = b.on(0, .9)[1]
    m.prism([(-.028, 1.02), (.028, 1.02), (.018, .97), (.042, .68), (0, .62), (-.042, .68), (-.018, .97)], .02, 'red', (0, 0, z + .012))
    m.lathe([(.3, 1.45), (.302, 1.55), (.25, 1.66), (.12, 1.75), (0, 1.765)], 'ink', segs=20, scale=(1, 1, .9), at=(0, 0, -.03))
    m.box((-.1, 1.66, .2), (.2, .06, .1), 'ink', .03, (25, 0, 12))
    m.torus((0, 1.48, -.01), .3, .016, 'steel_d', (90, 0, 0), 20, 8, .5)
    for s in (-1, 1):
        m.cyl((s * .285, 1.46, -.01), .055, .05, 'black', rot=(0, 0, -90 * s), segs=14)
    m.tube([(.31, 1.44, .02), (.28, 1.3, .2), (.12, 1.24, .29)], .009, 'black', 6)
    m.ball((-.2, 1.55, .2), (.018, .028, .012), 'sky', 8, 6)
    h = b.hands[1]
    h.box((.41, .5, .06), (.08, .26, .36), 'wood_d', .025)
    h.box((.41, .52, .245), (.05, .04, .012), 'gold', .004)
    h.torus((.41, .64, .06), .05, .012, 'choc', (0, 0, 90), 14, 6)
    return b.parts()


@model('People')
def mr_bay():
    """An old man with a flat cap, a moustache, thick glasses and a cane."""
    b = Bean('skin', r=.34, h=1.42, foot='wood_d')
    b.shell(.1, .42, 'wood_d', .012).shell(.4, .92, 'lilac', .014)
    b.sleeve('lilac')
    m = b.body
    for y in (.52, .64, .76):
        m.ball((0, y, b.on(0, y)[1] + .014), (.018, .018, .01), 'purple', 8, 6)
    for s in (-1, 1):
        x, z = b.on(s * .16, .985)
        m.ball((x * 1.1, .97, z + .015), (.085, .04, .035), 'white', 14, 8, (0, s * 15, s * -14))
        ex, ez = b.on(s * .33, b.eye_y)
        m.torus((ex, b.eye_y, ez + .03), .085, .012, 'choc', (90, 0, 0), 20, 6)
        m.tube([(ex + s * .08, b.eye_y, ez + .02), (s * .33, b.eye_y + .02, 0)], .009, 'choc', 6)
        m.ball((s * .29, 1.16, -.06), (.07, .11, .13), 'white', 12, 8)
    m.tube([(-.03, b.eye_y, b.on(0, b.eye_y)[1] + .03), (.03, b.eye_y, b.on(0, b.eye_y)[1] + .03)], .009, 'choc', 6)
    m.ball((0, 1.04, b.on(0, 1.04)[1] + .015), (.04, .045, .04), 'blush', 12, 8)
    b.brows('white', .115, 8, .11, .035)
    m.lathe([(0, 1.29), (.3, 1.29), (.31, 1.31), (.29, 1.38), (.2, 1.45), (0, 1.47)], 'wood', segs=22, scale=(1, 1, .95), at=(0, 0, -.01))
    m.ball((0, 1.31, .27), (.23, .025, .13), 'wood_d', 16, 8, (12, 0, 0))
    m.ball((0, 1.475, 0), .025, 'wood_d', 10, 6)
    h = b.hands[1]
    h.tube([(.44, 0, .1), (.44, .8, .1), (.44, .85, .07), (.44, .85, .01), (.44, .81, -.01)], .018, 'wood_d', 8)
    return b.parts()


@model('People')
def tourists():
    """Bucket hat, camera, loud shirt, sunscreen."""
    b = Bean('blush', r=.33, h=1.5, foot='orange')
    b.shell(.1, .4, 'sand', .012).shell(.38, .92, 'teal', .014)
    b.mouth(1.02, .075, .04).brows('wood').sleeve('teal')
    m = b.body
    for i in range(12):
        a = i * 1.1
        y = .45 + (i % 4) * .13
        k = b.radius(y) + .014
        m.star((math.sin(a) * k, y, math.cos(a) * k * b.squash), .045, .012, ('sun', 'hotpink', 'paper')[i % 3], 5, .55, (0, math.degrees(a), 0))
    m.lathe([(0, 1.43), (.22, 1.43), (.29, 1.36), (.42, 1.29), (.42, 1.315), (.3, 1.4), (.27, 1.55), (.24, 1.58), (0, 1.585)], 'sun', segs=22, at=(0, .0, -.02))
    m.lathe([(.29, 1.39), (.305, 1.39), (.29, 1.45), (.28, 1.45)], 'hotpink', segs=22, at=(0, 0, -.02))
    z = b.on(0, .72)[1]
    m.box((0, .72, z + .06), (.2, .13, .09), 'iron', .02)
    m.cyl((0, .72, z + .1), .048, .06, 'black', rot=(90, 0, 0), segs=16)
    m.cyl((0, .72, z + .155), .032, .008, 'cyan', bevel=.002, rot=(90, 0, 0), segs=14)
    m.box((.06, .795, z + .06), (.04, .025, .04), 'red', .006)
    for s in (-1, 1):
        m.tube([(s * .1, .76, z + .04), (s * .2, .92, z - .03), (s * .23, 1.0, .08), (s * .16, 1.04, -.2)], .009, 'red', 6)
    m.ball((0, 1.1, b.on(0, 1.1)[1] + .006), (.05, .014, .012), 'white', 10, 6)
    return b.parts()


@model('People')
def reviewer():
    """A food critic nobody can read: beret, turtleneck, scarf, notebook."""
    b = Bean('skin', r=.31, h=1.66, foot='black')
    b.shell(.1, .5, 'iron', .012).shell(.48, 1.12, 'ink', .016)
    b.sleeve('ink')
    m = b.body
    m.torus((0, 1.12, 0), .27, .05, 'red', (0, 0, 0), 24, 10, scale=(1, 1, b.squash))
    m.box((.12, .98, .28), (.09, .24, .04), 'red', .018, (-6, 0, 8))
    b.mouth(1.215, .04, -.008)
    b.brows('ink', .1, -6)
    for s in (-1, 1):
        ex, ez = b.on(s * .33, b.eye_y)
        m.box((ex, b.eye_y + .045, ez + .018), (.15, .05, .035), 'skin', .015, (0, s * 14, 0))
        m.tube([(s * .012, 1.255, b.on(0, 1.25)[1] + .008), (s * .06, 1.262, b.on(.2, 1.25)[1] + .01), (s * .1, 1.285, b.on(.33, 1.27)[1] + .008)], .011, 'ink', 6, .003)
    m.ball((-.05, 1.62, -.02), (.33, .075, .31), 'wine', 20, 10, (0, 0, 9))
    m.cyl((-.06, 1.69, -.02), .012, .04, 'wine', bevel=.004, segs=8)
    l, r = b.hands
    l.box((-.4, .8, .17), (.17, .22, .025), 'paper', .008, (-35, 12, 0))
    l.box((-.4, .79, .158), (.18, .23, .012), 'red', .006, (-35, 12, 0))
    r.tube([(.41, .72, .12), (.36, .86, .16)], .012, 'sun', 6)
    return b.parts()


@model('People')
def celebrity():
    """Too much hair, star glasses, a cape and sparkles."""
    b = Bean('blush', r=.31, h=1.74, foot='gold', eyes=False)
    b.shell(.1, 1.12, 'hotpink', .014)
    b.sleeve('white').mouth(1.27, .06, .025, 'red', .012)
    m = b.body
    for s in (-1, 1):
        x, z = b.on(s * .36, b.eye_y)
        b.eyes.star((x, b.eye_y, z + .02), .12, .025, 'gold', 5, .55, (0, s * 14, 0))
        b.eyes.star((x, b.eye_y, z + .032), .092, .018, 'ink', 5, .55, (0, s * 14, 0))
    for i in range(14):
        a = i * 2.4
        y = .3 + (i % 7) * .115
        k = b.radius(y) + .016
        m.star((math.sin(a) * k, y, math.cos(a) * k * b.squash), .028, .01, 'gold', 4, .4, (0, math.degrees(a), 0))
    for x, y, z, r in ((0, 1.76, -.02, .2), (-.2, 1.7, -.03, .16), (.2, 1.7, -.03, .16), (-.3, 1.52, -.09, .14), (.3, 1.52, -.09, .14), (-.33, 1.34, -.12, .11), (.33, 1.34, -.12, .11),
                      (0, 1.6, -.2, .22), (0, 1.4, -.22, .2), (.09, 1.87, .02, .12), (-.1, 1.86, .03, .11)):
        m.ball((x, y, z), r, 'butter', 14, 9)
    m.torus((0, 1.13, 0), .29, .055, 'white', segs=22, sides=8, scale=(1, 1, .9))
    m.lathe([(.27, 1.1), (.4, .7), (.47, .25), (.455, .25), (.385, .7), (.25, 1.1)], 'purple', segs=22, at=(0, 0, -.07), scale=(1, 1, .8), wave=lambda a, i: (1 if math.sin(a) < .1 else .72, 0))
    b.hands[1].tube([(.41, .74, .12), (.41, .92, .15)], .018, 'iron', 8)
    b.hands[1].ball((.41, .94, .155), .036, 'steel', 12, 8)
    return b.parts()


@model('People')
def robot_guest():
    b = Bean('steel', r=.34, h=1.4, foot='iron', hand='steel_d', eyes=False)
    b.body = m = Mesh('Body', (0, .08, 0))
    b.eyes = e = Mesh('Eyes', (0, 1.33, 0))
    m.box((0, .56, 0), (.62, .72, .48), 'steel', .1)
    m.box((0, .62, .24), (.4, .34, .03), 'iron', .03)
    for i in range(3):
        m.ball((-.11 + i * .11, .7, .26), .028, ('g_red', 'g_yellow', 'g_green')[i], 10, 6)
    for i in range(4):
        m.box((-.12 + i * .08, .55, .26), (.05, .06 + .03 * (i % 3), .012), 'g_cyan', .004)
    m.cyl((0, .9, 0), .1, .12, 'iron', segs=16)
    m.box((0, 1.31, 0), (.68, .52, .5), 'grey_l', .12)
    m.box((0, 1.32, .235), (.54, .34, .05), 'black', .06)
    for s in (-1, 1):
        e.box((s * .12, 1.36, .266), (.085, .11, .014), 'g_cyan', .025)
        m.cyl((s * .33, 1.31, 0), .1, .06, 'red', rot=(0, 0, -90 * s), segs=16)
        m.cyl((s * .3, .74, 0), .075, .07, 'red', rot=(0, 0, -90 * s), segs=14)
        m.ball((s * .27, 1.1, .255), .018, 'steel_d', 8, 6)
    m.tube([(-.08, 1.23, .266), (0, 1.215, .266), (.08, 1.23, .266)], .01, 'g_cyan', 6)
    m.cyl((0, 1.56, 0), .014, .2, 'steel_d', segs=8)
    m.ball((0, 1.79, 0), .05, 'g_red', 12, 8)
    return b.parts()


@model('People')
def alien():
    b = Bean('alien', r=.24, h=1.2, foot='green', hand='alien', eyes=False)
    b.eyes = e = Mesh('Eyes', (0, 1.24, 0))
    m = b.body
    m.ball((0, 1.27, 0), (.4, .36, .33), 'alien', 24, 14)
    for x, y, r in ((-.17, 1.25, .1), (.17, 1.25, .1), (0, 1.38, .075)):
        z = .33 * math.sqrt(max(0, 1 - (x / .4) ** 2 - ((y - 1.27) / .36) ** 2))
        e.ball((x, y, z - .02), (r, r * 1.15, .055), 'black', 16, 10)
        e.ball((x + r * .35, y + r * .45, z + .03), (r * .26, r * .3, .012), 'white', 8, 6)
    for s in (-1, 1):
        m.tube([(s * .14, 1.58, 0), (s * .2, 1.74, .02), (s * .3, 1.84, .05)], .018, 'alien', 8)
        m.ball((s * .3, 1.86, .05), .05, 'g_green', 12, 8)
        m.ball((s * .28, 1.1, .2), (.05, .03, .02), 'pink', 10, 6, (0, s * 35, 0))
    m.tube([(-.05, 1.09, .285), (0, 1.075, .292), (.05, 1.09, .285)], .009, 'forest', 6)
    b.shell(.12, .75, 'steel', .02)
    m.torus((0, .74, 0), .24, .035, 'g_cyan', segs=20, sides=8, scale=(1, 1, .88))
    m.ball((0, .52, .22), (.055, .055, .02), 'g_yellow', 12, 6)
    return b.parts()


@model('People')
def future_self():
    """You, some years later: chef hat, goggles, grey beard and a glowing apron."""
    b = Bean('skin', r=.33, h=1.62, foot='g_cyan')
    b.shell(.1, 1.0, 'white', .014).sleeve('white')
    m = b.body
    for y in (.45, .62, .79):
        for s in (-1, 1):
            m.ball((s * .1, y, b.on(.3, y)[1] + .02), .02, 'g_cyan', 8, 6)
    m.torus((0, 1.0, 0), .29, .04, 'red', segs=22, sides=8, scale=(1, 1, .9))
    for i in range(7):
        t = i / 6 * 2 - 1
        x, z = b.on(t * .7, 1.1)
        m.ball((x, 1.1 + t * t * .06, z), (.075, .085 - abs(t) * .02, .06), 'grey_l', 12, 8)
    b.mouth(1.17, .05, .02)
    m.torus((0, 1.45, 0), .29, .03, 'iron', segs=22, sides=8, scale=(1, 1, .92))
    for s in (-1, 1):
        x, z = b.on(s * .33, 1.47)
        m.cyl((x, 1.47, z - .01), .08, .05, 'gold', rot=(84, s * 18, 0), segs=18)
        m.cyl((x + s * .012, 1.473, z + .035), .06, .012, 'g_cyan', bevel=.003, rot=(84, s * 18, 0), segs=16)
    m.lathe([(0, 1.5), (.27, 1.5), (.275, 1.52), (.255, 1.66), (.33, 1.74), (.32, 1.84), (.2, 1.92), (0, 1.94)], 'white', segs=20)
    m.lathe([(.27, 1.53), (.283, 1.53), (.275, 1.59), (.262, 1.59)], 'g_cyan', segs=20)
    return b.parts()


@model('People')
def fan():
    """A small excited fan. The game tints the body."""
    b = Bean('white', r=.17, h=.78, foot='choc', eye_y=.6)
    m = b.body
    m.torus((0, .74, 0), .1, .025, 'hotpink', segs=16, sides=6)
    m.star((0, .82, .05), .06, .02, 'gold', rot=(0, 0, 0))
    b.mouth(.5, .05, .035, 'wine', .012)
    out = [m, b.eyes]
    for s in (-1, 1):
        m.ball((s * .22, .72, .03), .045, 'skin', 10, 8)
        m.ball((s * .08, .0, .03), (.05, .06, .08), 'choc', 10, 6, cut=0)
    for part in (m, b.eyes):
        part.pivot = V(0, 0, 0)
    return out
