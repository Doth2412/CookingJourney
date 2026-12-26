"""Everything that can be eaten. Pieces stand on y = 0. Parts called Tint* take the colour of how well they are done."""
from kit import *


def bun_bottom(m, color='bun'):
    m.lathe([(0, 0), (.085, 0), (.1, .008), (.105, .022), (.1, .036)], 'bun')
    m.lathe([(.1, .036), (.097, .043), (0, .045)], 'bun_l')


def bun_top(m):
    m.lathe([(0, 0), (.1, 0), (.105, .006)], 'bun_l')
    dome = [(.105 * math.cos(t) ** .75, .008 + .068 * math.sin(t)) for t in [math.pi / 2 * i / 7 for i in range(7)]] + [(0, .076)]
    m.lathe([(.105, .006)] + dome, 'bun')
    for i in range(26):
        a, r = i * 2.4, .088 * math.sqrt((i + .5) / 26)
        t = math.acos(min(1, (r / .105) ** (1 / .75)))
        m.ball((math.cos(a) * r, .0085 + .068 * math.sin(t), math.sin(a) * r), (.0065, .003, .004), 'paper', 6, 4, (0, -math.degrees(a) + i * 40, 0))


@model('Food')
def bun():
    top = Mesh('Lid')
    bun_top(top)
    bottom = Mesh('Base')
    bun_bottom(bottom)
    return [top, bottom]


def patty_half(m, top):
    rough = lambda a, i: (1 + .025 * math.sin(a * 5) + .018 * math.sin(a * 11 + 1), 0)
    if top:
        m.lathe([(.108, .0225), (.106, .036), (.092, .044), (0, .046)], 'white', wave=rough, segs=28)
        for i in range(-2, 3):
            w = math.sqrt(.085 ** 2 - (i * .032) ** 2)
            m.box((i * .032, .0455, 0), (.009, .004, w * 2), 'mark', .002)
    else:
        m.lathe([(0, 0), (.092, .001), (.106, .009), (.108, .0225)], 'white', wave=rough, segs=28)


@model('Food')
def patty():
    a, b = Mesh('TintTop'), Mesh('TintBottom')
    patty_half(a, True)
    patty_half(b, False)
    return [a, b]


@model('Food')
def cheese():
    m = Mesh('Cheese')
    n, s = 8, .105
    top = [[None] * (n + 1) for _ in range(n + 1)]
    low = [[None] * (n + 1) for _ in range(n + 1)]
    for i in range(n + 1):
        for j in range(n + 1):
            x, z = (i / n * 2 - 1) * s, (j / n * 2 - 1) * s
            droop = -max(0, math.hypot(x, z) - .1) * .75
            top[i][j], low[i][j] = m.bm.verts.new((x, .012 + droop, z)), m.bm.verts.new((x, .001 + droop, z))
    faces = []
    for i in range(n):
        for j in range(n):
            faces.append(m.bm.faces.new((top[i][j], top[i][j + 1], top[i + 1][j + 1], top[i + 1][j])))
            faces.append(m.bm.faces.new((low[i][j], low[i + 1][j], low[i + 1][j + 1], low[i][j + 1])))
    for k in range(n):
        for a, b, c, d in ((top[k][0], top[k + 1][0], low[k + 1][0], low[k][0]), (top[k + 1][n], top[k][n], low[k][n], low[k + 1][n]),
                           (top[0][k + 1], top[0][k], low[0][k], low[0][k + 1]), (top[n][k], top[n][k + 1], low[n][k + 1], low[n][k])):
            faces.append(m.bm.faces.new((a, b, c, d)))
    m._paint(faces, 'cheese')
    return m


def leaf(m, r, y, phase, color):
    wave = lambda a, i: (1 + (.07 * math.sin(a * 7 + phase) if i in (2, 3) else 0), (.012 * math.sin(a * 9 + phase) if i in (2, 3) else 0))
    m.lathe([(0, y), (r * .7, y), (r, y + .003), (r, y + .008), (r * .7, y + .007), (0, y + .007)], color, segs=36, wave=wave)


@model('Food')
def lettuce():
    m = Mesh('Lettuce')
    leaf(m, .122, 0, 0, 'lettuce_d')
    leaf(m, .118, .008, 2, 'lettuce')
    return m


@model('Food')
def tomato():
    m = Mesh('Tomato')
    for i, (x, z) in enumerate(((-.042, -.03), (.045, -.022), (0, .045))):
        m.cyl((x, i * .003, z), .058, .016, 'red', bevel=.005, segs=18)
        m.cyl((x, i * .003 + .0135, z), .049, .004, 'tomato', bevel=.001, segs=18)
        for k in range(5):
            a = k / 5 * TAU + i
            m.ball((x + math.cos(a) * .028, i * .003 + .0175, z + math.sin(a) * .028), (.011, .0015, .006), 'butter', 8, 4, (0, -math.degrees(a), 0))
    return m


@model('Food')
def bacon():
    m = Mesh('Bacon')
    for s, z in enumerate((-.03, .03)):
        for lane, (dz, color) in enumerate(((-.018, 'bacon'), (-.004, 'bacon_f'), (.009, 'bacon'), (.02, 'bacon_f'))):
            w = .008 if color == 'bacon' else .0055
            line = [(x, .009 + .007 * math.sin(x * 70 + s * 2), z + dz + .004 * math.sin(x * 40 + s)) for x in [-.125 + .25 * i / 20 for i in range(21)]]
            for a, b in ((line, color),):
                top = [m.bm.verts.new((x, y + .003, zz + k)) for x, y, zz in a for k in (-w, w)]
                low = [m.bm.verts.new((x, y - .003, zz + k)) for x, y, zz in a for k in (-w, w)]
                f = []
                for i in range(20):
                    p = i * 2
                    f += [m.bm.faces.new((top[p], top[p + 1], top[p + 3], top[p + 2])), m.bm.faces.new((low[p], low[p + 2], low[p + 3], low[p + 1])),
                          m.bm.faces.new((top[p], top[p + 2], low[p + 2], low[p])), m.bm.faces.new((top[p + 1], low[p + 1], low[p + 3], top[p + 3]))]
                f += [m.bm.faces.new((top[0], low[0], low[1], top[1])), m.bm.faces.new((top[40], top[41], low[41], low[40]))]
                m._paint(f, b)
    return m


@model('Food')
def sausage():
    parts = []
    for name, y0 in (('TintBottom', -1), ('TintTop', 1)):
        m = Mesh(name)
        for z in (-.034, .034):
            pts = [(x, .027 + (x / .13) ** 2 * .008, z) for x in [-.11 + .22 * i / 10 for i in range(11)]]
            if y0 < 0:
                m.tube(pts, .0255, 'white', 12)
                for x in (-.11, .11):
                    m.ball((x, .0328, z), .0255, 'white', 12, 8)
            else:
                for i in range(-3, 4):
                    m.box((i * .028, .0535, z), (.006, .005, .034), 'mark', .002, (0, 35, 0))
        parts.append(m)
    return parts


def carton(m, color, stripe, h=.1):
    m.lathe([(0, 0), (.048, 0), (.05, .004), (.064, h), (.06, h), (.046, .01), (0, .01)], color, segs=4, rot=(0, 45, 0), scale=(1.15, 1, .8))
    m.box((0, h * .5, .0445), (.052, .05, .004), stripe, .008, (8, 0, 0))


def sticks(m, color, count, y, length, spread, thick=.0115):
    for i in range(count):
        x, z = ((i % 5) - 2) * .021, ((i // 5) - (count / 5 - 1) / 2) * .02
        h = length * random.uniform(.78, 1.05)
        lean_x, lean_z = -x * 170 * spread, z * 200 * spread
        with m.push((x * .85, y - .012, z * .85), (lean_z, 0, lean_x)):
            m.box((0, h / 2, 0), (thick, h, thick), color, .002, (0, random.uniform(0, 40), 0), 1)


@model('Food')
def fries():
    box, top = Mesh('Carton'), Mesh('TintTop')
    carton(box, 'red', 'sun')
    sticks(top, 'white', 15, .03, .13, 1)
    return [box, top]


@model('Food')
def long_fries():
    box, top = Mesh('Carton'), Mesh('TintTop')
    carton(box, 'teal', 'sun', .12)
    sticks(top, 'white', 15, .03, .56, .35)
    return [box, top]


@model('Food')
def cosmic_fries():
    box, top = Mesh('Carton'), Mesh('TintTop')
    carton(box, 'plum', 'g_purple')
    sticks(top, 'white', 15, .03, .14, 1.3)
    for i in range(7):
        a = i * 2.4
        box.star((math.cos(a) * .075, .13 + (i % 3) * .035, math.sin(a) * .06), .014, .006, 'g_yellow', rot=(20 * i, 50 * i, 0))
    return [box, top]


@model('Food')
def soda():
    m, fill = Mesh('Cup'), Mesh('Fill', (0, .012, 0))
    m.lathe([(0, 0), (.036, 0), (.038, .004), (.047, .15), (.0445, .15), (.036, .012), (0, .012)], 'glass', segs=20)
    m.lathe([(.0405, .045), (.0425, .045), (.0455, .105), (.0435, .105)], 'red', segs=20)
    m.ball((0, .076, .0435), (.02, .02, .003), 'paper', 14, 8, (-4, 0, 0))
    m.torus((0, .15, 0), .046, .003, 'white', segs=20, sides=6)
    m.tube([(.012, .02, 0), (.018, .17, .0), (.024, .195, 0), (.05, .21, 0)], .0045, 'red', 8)
    fill.lathe([(0, .013), (.0345, .013), (.043, .142), (0, .142)], 'choc', segs=20)
    for i in range(3):
        fill.box((math.cos(i * 2.1) * .018, .142, math.sin(i * 2.1) * .018), (.018, .016, .018), 'sky', .003, (20 * i, 30 * i, 10))
    return [m, fill]


@model('Food')
def shake():
    m, fill = Mesh('Glass'), Mesh('Fill', (0, .03, 0))
    m.lathe([(0, 0), (.034, 0), (.036, .005), (.014, .014), (.014, .022), (.03, .034), (.05, .15), (.047, .15), (.028, .04), (0, .034)], 'glass', segs=20)
    fill.lathe([(0, .036), (.029, .04), (.046, .143), (0, .143)], 'pink', segs=20)
    for i, (r, y) in enumerate(((.044, .15), (.035, .168), (.023, .184), (.011, .197))):
        fill.torus((0, y, 0), r * .6, r * .5, 'paper', segs=18, sides=8, scale=(1, .8, 1))
        fill.ball((0, y, 0), (r * .8, r * .4, r * .8), 'paper', 14, 6)
    fill.ball((0, .213, 0), .013, 'red', 12, 8)
    fill.tube([(0, .222, 0), (.006, .236, 0), (.016, .243, 0)], .0016, 'green', 6)
    m.tube([(-.02, .05, .012), (-.034, .235, .014)], .005, 'mint', 8)
    return [m, fill]


@model('Food')
def glow():
    m = Mesh('Glow')
    wave = lambda a, i: (1 + (.13 * math.sin(a * 6) + .06 * math.sin(a * 11) if i in (1, 2, 3) else 0), 0)
    m.lathe([(0, 0), (.095, 0), (.106, .007), (.095, .014), (.04, .016), (0, .016)], 'g_green', segs=40, wave=wave)
    for i in range(7):
        a = i * 2.4
        m.ball((math.cos(a) * (.03 + .008 * i), .016, math.sin(a) * (.03 + .008 * i)), (.009, .005, .009), 'leaf', 10, 6)
    return m


@model('Food')
def mystery():
    m = Mesh('Mystery')
    wave = lambda a, i: (1 + .06 * math.sin(a * 5 + i), 0)
    m.lathe([(0, 0), (.08, 0), (.094, .012), (.09, .035), (.066, .056), (.03, .066), (0, .068)], 'jelly', segs=30, wave=wave)
    for x, z, r in ((-.03, .062, .02), (.032, .058, .014), (.004, .074, .009)):
        y = .045
        m.ball((x, y, z), r, 'white', 12, 8)
        m.ball((x, y + .002, z + r * .72), r * .5, 'black', 10, 6)
    for i in range(5):
        a = math.pi + i * .75
        m.ball((math.cos(a) * .06, .052, math.sin(a) * .05), .01, 'g_purple', 10, 6)
    return m


@model('Food')
def antigrav():
    m = Mesh('Antigrav')
    m.box((0, .013, 0), (.195, .012, .195), 'cyan', .005, (0, 0, 2))
    for i in range(9):
        a = i * 2.4
        s = random.uniform(.012, .022)
        m.box((math.cos(a) * .085, .02 + .006 * (i % 3), math.sin(a) * .085), (s, s, s), 'g_cyan' if i % 2 else 'cyan', .003, (30 * i, 50 * i, 20 * i))
    return m


@model('Food')
def black_hole():
    m = Mesh('BlackHole')
    m.ball((0, .036, 0), (.056, .036, .056), 'black', 24, 12)
    m.torus((0, .036, 0), .085, .012, 'g_orange', (9, 0, 5), 32, 8, scale=(1, .35, 1))
    m.torus((0, .036, 0), .104, .006, 'g_yellow', (9, 0, 5), 32, 6, scale=(1, .4, 1))
    m.torus((0, .036, 0), .066, .005, 'g_white', (9, 0, 5), 32, 6, scale=(1, .5, 1))
    return m
