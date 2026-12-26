"""Stations, crates, machines and tools. Each stands on the bench or the floor at y = 0 and faces +z."""
from kit import *
import food


@model('Kitchen')
def griddle_3():
    return griddle(3)


@model('Kitchen')
def griddle_6():
    return griddle(6)


def griddle(columns):
    m = Mesh('Griddle')
    w = columns * .33 + .1
    m.box((0, .012, 0), (w, .05, .76), 'steel_d', .012)
    m.box((0, .034, 0), (w - .05, .016, .68), 'iron', .006)
    for z in (-.36, ):
        m.box((0, .075, z), (w, .1, .02), 'steel', .008)
    for x in (-w / 2 + .01, w / 2 - .01):
        m.box((x, .055, -.05), (.02, .06, .64), 'steel', .008)
    for i in range(columns):
        x = (i - (columns - 1) / 2) * .33
        m.cyl((x, .012, .375), .024, .03, 'black', bevel=.005, rot=(90, 0, 0), segs=14)
        m.box((x, .03, .407), (.006, .02, .004), 'g_orange', .001)
    m.box((w / 2 - .09, .044, -.31), (.12, .012, .05), 'black', .004)
    return m


@model('Kitchen')
def slot_mark():
    m = Mesh('Mark')
    m.torus((0, .001, 0), .128, .004, 'steel_d', segs=28, sides=6, scale=(1, .6, 1))
    for i in range(-3, 4):
        w = math.sqrt(.115 ** 2 - (i * .03) ** 2)
        m.box((i * .03, 0, 0), (.007, .004, w * 2), 'steel_d', .001)
    return m


@model('Kitchen')
def fryer():
    m = Mesh('Fryer')
    m.box((0, .06, 0), (.84, .12, .66), 'steel', .02)
    m.box((0, .118, 0), (.74, .012, .54), 'iron', .004)
    m.box((0, .118, 0), (.7, .016, .5), 'sun', .003)
    m.box((0, .26, -.31), (.84, .3, .05), 'steel', .02)
    m.box((0, .33, -.28), (.5, .1, .02), 'red', .01)
    m.text('GIÒN', (0, .33, -.265), .085, 'paper', .01)
    for x in (-.3, .3):
        m.cyl((x, .22, -.285), .028, .03, 'black', rot=(90, 0, 0), segs=14)
    for x in (-.18, .18):
        for a, b in (((x, .135, -.2), (.29, .012, .012)), ((x, .135, .2), (.29, .012, .012)), ((x - .145, .135, 0), (.012, .012, .41)), ((x + .145, .135, 0), (.012, .012, .41))):
            m.box(a, b, 'steel_d', .003)
        for k in range(-2, 3):
            m.box((x + k * .05, .126, 0), (.005, .005, .4), 'steel_d', .001)
        m.tube([(x, .137, .2), (x, .16, .27), (x, .17, .38)], .011, 'black', 8)
    return m


@model('Kitchen')
def drink_machine():
    m = Mesh('DrinkMachine')
    m.box((0, .38, -.16), (.62, .76, .32), 'red', .04)
    m.box((0, .62, .005), (.54, .22, .03), 'paper', .02)
    m.text('NƯỚC', (0, .66, .022), .1, 'red', .01)
    m.text('NGỌT', (0, .575, .022), .075, 'blue', .01)
    m.box((0, .3, .004), (.5, .34, .02), 'iron', .015)
    for x, c in ((-.15, 'sun'), (0, 'red'), (.15, 'leaf')):
        m.box((x, .44, .05), (.07, .06, .1), 'steel', .012)
        m.cyl((x, .37, .07), .012, .05, 'steel_d', segs=10)
        m.box((x, .475, .105), (.03, .06, .015), c, .006, (15, 0, 0))
    m.box((0, .02, .14), (.58, .04, .3), 'steel_d', .015)
    m.box((0, .041, .14), (.5, .006, .24), 'iron', .002)
    m.ball((.24, .72, .02), .018, 'g_green', 10, 6)
    return m


CRATE_CONTENT = {
    # model: (scale, places as (x, y, z, rx, ry, rz), brushes that Tint parts take)
    'bun': (1.0, [(-.085, .1, -.08, 0, 0, 0), (.09, .1, -.07, 0, 50, 0), (-.09, .1, .09, 0, 90, 0), (.085, .1, .09, 0, 130, 0), (0, .165, 0, 6, 20, 5)], None),
    'patty': (.95, [(-.08, .12, -.07, 0, 0, 0), (.09, .12, -.06, 0, 0, 0), (-.08, .12, .09, 0, 0, 0), (.08, .12, .09, 0, 0, 0), (0, .165, .01, 5, 0, 5)], 'tomato'),
    'cheese': (.85, [(-.08, .14 + i * .017, .02, 0, i * 7, 0) for i in range(4)] + [(.09, .14 + i * .017, -.02, 0, -i * 6, 0) for i in range(3)], None),
    'lettuce': (.9, [(-.08, .13, -.07, 0, 0, 0), (.08, .13, -.05, 10, 40, 0), (-.07, .14, .08, -8, 90, 0), (.09, .14, .09, 0, 10, 8), (0, .17, .01, 0, 60, 0)], None),
    'tomato': (.85, [(-.08, .14, -.07, 0, 0, 0), (.09, .14, -.06, 0, 40, 0), (-.08, .14, .09, 0, 90, 0), (.08, .14, .09, 0, 10, 0), (0, .17, .01, 8, 60, 4)], None),
    'fries': (1.05, [(-.1, .05, -.07, 0, 0, 0), (.02, .05, -.08, 0, 20, 0), (.12, .05, -.06, 0, -10, 0), (-.06, .05, .08, 0, 5, 0), (.08, .05, .08, 0, -14, 0)], 'fry'),
    'bacon': (1.0, [(0, .14 + (i // 3) * .02, -.12 + (i % 3) * .11, 0, (i * 37) % 9 - 4, 0) for i in range(6)], None),
    'sausage': (1.0, [(0, .12 + (i // 3) * .05, -.11 + (i % 3) * .11 - (i // 3) * .03, 0, (i * 37) % 9 - 4, 0) for i in range(5)], 'terracotta'),
    'shake': (.95, [(-.1, .05, -.08, 0, 0, 0), (.02, .05, -.09, 0, 60, 0), (.12, .05, -.07, 0, 30, 0), (-.06, .05, .08, 0, 90, 0), (.08, .05, .08, 0, 10, 0)], None),
    'glow': (.9, [(-.08, .14, -.07, 0, 0, 0), (.09, .14, -.06, 0, 40, 0), (-.08, .14, .09, 0, 90, 0), (.08, .14, .09, 0, 10, 0), (0, .17, .01, 8, 60, 4)], None),
    'long_fries': (.9, [(-.1, .05, -.07, 0, 0, 0), (.02, .05, -.08, 0, 20, 0), (.12, .05, -.06, 0, -10, 0), (-.06, .05, .08, 0, 5, 0), (.08, .05, .08, 0, -14, 0)], 'fry'),
    'mystery': (.95, [(-.08, .13, -.07, 0, -20, 0), (.09, .13, -.06, 0, 15, 0), (-.08, .13, .09, 0, -10, 0), (.08, .13, .09, 0, 20, 0), (0, .18, .01, 0, 0, 0)], None),
    'antigrav': (.85, [(-.08, .2 + i * .05, .02, i * 5, i * 17, 3) for i in range(3)] + [(.09, .18 + i * .06, -.02, 0, -i * 16, 8) for i in range(3)], None),
    'cosmic_fries': (1.0, [(-.1, .05, -.07, 0, 0, 0), (.02, .05, -.08, 0, 20, 0), (.12, .05, -.06, 0, -10, 0), (-.06, .05, .08, 0, 5, 0), (.08, .05, .08, 0, -14, 0)], 'lilac'),
    'black_hole': (.95, [(-.08, .14, -.07, 0, 0, 0), (.09, .16, -.06, 0, 40, 0), (-.08, .15, .09, 0, 90, 0), (.08, .14, .09, 0, 10, 0), (0, .21, .01, 12, 60, 4)], None),
}
CRATE_COLOR = {'bun': 'sun', 'patty': 'red', 'cheese': 'orange', 'lettuce': 'green', 'tomato': 'brick', 'fries': 'red', 'bacon': 'wine', 'sausage': 'terracotta',
               'shake': 'pink', 'glow': 'forest', 'long_fries': 'teal', 'mystery': 'plum', 'antigrav': 'blue', 'cosmic_fries': 'purple', 'black_hole': 'ink'}


def recolor(mesh, old, new):
    a, b = palette.uv(old), palette.uv(new)
    for f in mesh.bm.faces:
        for loop in f.loops:
            if (loop[mesh.uv].uv - Vector(a)).length < 1e-4:
                loop[mesh.uv].uv = b


def crate(name):
    m = Mesh('Crate')
    s, h = .4, .19
    m.box((0, .015, 0), (s - .02, .03, s - .02), 'wood_d', .006)
    for side in range(4):
        with m.push(rot=(0, side * 90, 0)):
            for y in (.045, .105, .165):
                m.box((0, y, s / 2 - .012), (s, .05, .018), 'wood_l' if side % 2 else 'wood', .007)
            m.box((s / 2 - .022, h / 2, s / 2 - .022), (.03, h, .03), 'wood_d', .006)
    m.box((0, .1, s / 2 + .002), (.2, .1, .014), CRATE_COLOR[name], .012)
    m.box((0, .1, s / 2 + .009), (.17, .07, .006), 'paper', .01)
    scale, places, tint = CRATE_CONTENT[name]
    parts = food.__dict__[name]()
    parts = parts if isinstance(parts, list) else [parts]
    for part in parts:
        if tint and part.name.startswith('Tint'):
            recolor(part, 'white', tint)
        lift = .03 if part.name == 'Lid' else 0
        for x, y, z, rx, ry, rz in places:
            m.add(part, (x, y + lift, z), (rx, ry, rz), scale)
    # A small picture of the content on the label.
    for part in parts:
        m.push((0, .072 if name not in ('bun', 'patty', 'cheese', 'lettuce', 'tomato', 'bacon', 'sausage', 'glow', 'mystery', 'antigrav', 'black_hole') else .1, s / 2 + .013),
               (0, 0, 0) if name in ('fries', 'long_fries', 'cosmic_fries', 'shake') else (70, 0, 0), .26 if name != 'long_fries' else .09)
        m.add(part, (0, 0, 0), (0, 0, 0), (1, 1, .15) if name in ('fries', 'long_fries', 'cosmic_fries', 'shake') else (1, .15, 1))
        m.pop()
    return m


for _name in CRATE_CONTENT:
    CATALOG['crate_' + _name] = ('Kitchen', lambda n=_name: crate(n))


@model('Kitchen')
def board():
    m = Mesh('Board')
    m.box((0, 0, 0), (.44, .03, .36), 'wood_l', .012)
    for x in (-.13, -.02, .1):
        m.box((x, .0155, 0), (.004, .002, .33), 'wood', .0005)
    m.box((0, .002, .16), (.12, .032, .02), 'wood', .008)
    m.torus((0, .0155, 0), .125, .003, 'wood', segs=28, sides=6, scale=(1, .5, 1))
    return m


@model('Kitchen')
def bell():
    m = Mesh('Bell')
    m.cyl((0, -.05, 0), .085, .022, 'black', bevel=.008)
    m.lathe([(0, -.028), (.075, -.028), (.075, -.02), (.068, .005), (.05, .03), (.02, .042), (0, .043)], 'gold', segs=24)
    m.cyl((0, .042, 0), .013, .022, 'gold', bevel=.005, segs=12)
    return m


@model('Kitchen')
def open_sign():
    """Two faces, turned by the player: OPEN on one side and CLOSED on the other."""
    stand, board_mesh = Mesh('Stand'), Mesh('Board')
    for x in (-.27, .27):
        stand.box((x, -.02, 0), (.03, .36, .03), 'wood_d', .008)
        stand.box((x, -.19, 0), (.05, .02, .16), 'wood_d', .006)
    stand.box((0, .165, 0), (.57, .025, .025), 'wood_d', .008)
    board_mesh.box((0, 0, 0), (.48, .28, .035), 'paper', .015)
    board_mesh.box((0, 0, .0165), (.44, .24, .006), 'green', .01)
    board_mesh.box((0, 0, -.0165), (.44, .24, .006), 'red', .01)
    board_mesh.text('MỞ CỬA', (0, 0, .021), .095, 'paper', .008)
    board_mesh.text('ĐÓNG CỬA', (0, 0, -.021), .08, 'paper', .008, (0, 180, 0))
    return [stand, board_mesh]


@model('Kitchen')
def computer():
    m = Mesh('Computer')
    m.box((0, .02, -.02), (.5, .4, .36), 'sand', .035, taper=.94)
    m.box((0, .035, -.195), (.42, .3, .03), 'cream', .02)
    m.box((0, .035, -.205), (.36, .24, .02), 'g_blue', .015)
    m.text('$', (-.09, .045, -.217), .16, 'g_yellow', .004, (0, 180, 0))
    for i, w in enumerate((.12, .09, .13)):
        m.box((.07, .1 - i * .05, -.216), (w, .018, .003), 'g_white', .001)
    m.box((0, -.2, -.02), (.56, .035, .4), 'cream', .012)
    m.box((0, -.2, -.26), (.44, .025, .14), 'sand', .01, (6, 0, 0))
    for r in range(3):
        for c in range(9):
            m.box((-.17 + c * .0425, -.184 - r * .003, -.225 - r * .035), (.034, .012, .026), 'paper' if (r + c) % 5 else 'red', .004)
    return m


@model('Kitchen')
def trash_bin():
    m = Mesh('Bin')
    m.lathe([(0, 0), (.19, 0), (.2, .01), (.235, .56), (.22, .56), (.19, .05), (0, .05)], 'teal', segs=24)
    m.torus((0, .56, 0), .228, .014, 'mint', segs=24, sides=8)
    m.lathe([(.225, .5), (.228, .5), (.24, .64), (.21, .66), (.205, .64)], 'paper', segs=24)
    m.text('RÁC', (0, .3, .222), .12, 'paper', .02, (-4, 0, 0))
    for i in range(5):
        a = i * 1.3
        m.box((math.cos(a) * .08, .57, math.sin(a) * .08), (.1, .05, .1), ('red', 'paper', 'sand', 'sun', 'paper')[i], .02, (i * 30, i * 40, 20))
    return m


# --- machines -------------------------------------------------------------
def eyes(m, y, z, d=.13, r=.05, look=.0):
    for s in (-1, 1):
        m.ball((s * d, y, z), (r, r * 1.15, r * .5), 'white', 14, 8)
        m.ball((s * d + look, y, z + r * .42), (r * .5, r * .6, r * .25), 'black', 12, 6)


def chimney(m, x, y, z):
    m.cyl((x, y, z), .07, .22, 'steel_d', bevel=.01, segs=14)
    m.torus((x, y + .22, z), .07, .014, 'iron', segs=16, sides=6)


@model('Machines')
def auto_fryer():
    m, spin = Mesh('Body'), Mesh('Spin', (0, 1.02, .1))
    m.box((0, .5, 0), (.8, .92, .68), 'sun', .06)
    m.box((0, .05, 0), (.74, .1, .62), 'iron', .02)
    m.box((0, 1.0, -.05), (.8, .1, .58), 'steel', .03)
    m.box((0, .82, .35), (.56, .2, .03), 'iron', .02)
    m.box((0, .82, .362), (.5, .15, .02), 'g_orange', .015)
    eyes(m, .56, .34)
    m.box((0, .36, .345), (.3, .06, .03), 'red', .02)
    chimney(m, .26, 1.03, -.18)
    with spin.push((0, 1.02, .1)):
        spin.cyl((0, 0, 0), .02, .1, 'steel_d', segs=10)
        for i in range(8):
            a = i / 8 * TAU
            spin.box((math.cos(a) * .15, .13, math.sin(a) * .15), (.03, .2, .03), 'fry', .006, (random.uniform(-15, 15), i * 40, random.uniform(-15, 15)))
        spin.cyl((0, .04, 0), .2, .03, 'steel', bevel=.01)
    return [m, spin]


@model('Machines')
def helper():
    """A kitchen hand made of a pot, a bin and good will."""
    m, spin = Mesh('Body'), Mesh('Spin', (0, 1.55, 0))
    m.capsule((0, .12, 0), .3, .95, 'leaf', scale=(1, 1, .85))
    m.box((0, .55, .2), (.42, .5, .14), 'paper', .05)
    m.box((0, .42, .275), (.2, .12, .02), 'mint', .01)
    eyes(m, .92, .24, .1, .055)
    m.tube([(-.07, .8, .26), (0, .775, .275), (.07, .8, .26)], .01, 'choc', 6)
    for s in (-1, 1):
        m.tube([(s * .28, .7, 0), (s * .42, .55, .1), (s * .4, .5, .28)], .035, 'steel_d', 8)
        m.ball((s * .4, .5, .31), .06, 'paper', 12, 8)
        m.ball((s * .13, .06, .04), (.1, .07, .14), 'iron', 12, 8)
    m.lathe([(0, 1.08), (.2, 1.06), (.21, 1.1), (.19, 1.2), (.24, 1.28), (.2, 1.38), (0, 1.42)], 'paper', segs=16)
    m.cyl((0, 1.4, 0), .02, .14, 'steel_d', segs=8)
    with spin.push((0, 1.55, 0)):
        for i in range(3):
            spin.box((math.cos(i * TAU / 3) * .13, 0, math.sin(i * TAU / 3) * .13), (.24, .012, .06), 'red', .005, (0, -i * 120, 0))
        spin.ball((0, 0, 0), .035, 'sun', 10, 6)
    return [m, spin]


@model('Machines')
def conveyor():
    m, spin = Mesh('Body'), Mesh('Spin', (.45, 1.22, -.1))
    m.box((0, .3, 0), (1.4, .52, .74), 'blue', .05)
    for x in (-.55, .55):
        m.box((x, .04, 0), (.16, .08, .7), 'iron', .02)
    m.box((0, .6, .05), (1.46, .1, .5), 'iron', .045)
    for i in range(11):
        m.box((-.65 + i * .13, .655, .05), (.09, .014, .44), 'rubber', .004)
    m.box((-.35, .92, -.1), (.5, .5, .52), 'sky', .06)
    m.box((-.35, .82, .165), (.36, .22, .03), 'black', .02)
    m.box((-.35, 1.05, .165), (.3, .1, .02), 'g_cyan', .015)
    b = Mesh('b')
    food.bun_bottom(b)
    food.bun_top(b)
    for x in (.05, .36):
        m.add(b, (x, .665, .05), (0, x * 90, 0), 1.15)
    m.cyl((.45, .62, -.3), .035, .6, 'steel_d', segs=12)
    m.box((.45, 1.22, -.22), (.12, .12, .22), 'steel', .03)
    with spin.push((.45, 1.22, -.1)):
        spin.torus((0, 0, 0), .16, .03, 'orange', (90, 0, 0), 20, 8)
        for i in range(4):
            spin.box((0, 0, 0), (.3, .035, .03), 'steel', .008, (0, 0, i * 45))
    chimney(m, -.2, 1.15, -.2)
    return [m, spin]


@model('Machines')
def robot():
    m, spin = Mesh('Body'), Mesh('Spin', (0, 1.93, 0))
    m.box((0, .2, 0), (.6, .3, .5), 'iron', .08)
    for s in (-1, 1):
        for z in (-.18, 0, .18):
            m.cyl((s * .33 - .04, .11, z), .11, .08, 'rubber', bevel=.02, rot=(0, 0, -90), segs=16)
    m.lathe([(0, .36), (.16, .36), (.2, .4), (.34, .75), (.36, 1.0), (.26, 1.2), (0, 1.24)], 'steel', segs=20, scale=(1, 1, .8))
    m.box((0, .88, .27), (.34, .24, .06), 'iron', .03)
    for i in range(3):
        m.ball((-.1 + i * .1, .92, .305), .024, ('g_red', 'g_yellow', 'g_green')[i], 10, 6)
    m.box((0, .82, .3), (.24, .03, .01), 'g_cyan', .004)
    m.cyl((0, 1.22, 0), .07, .1, 'iron', segs=14)
    m.box((0, 1.52, 0), (.52, .42, .42), 'steel', .1)
    m.box((0, 1.53, .19), (.4, .24, .06), 'black', .05)
    for s in (-1, 1):
        m.ball((s * .09, 1.54, .225), (.045, .06, .015), 'g_cyan', 14, 8)
        m.cyl((s * .24, 1.52, 0), .07, .06, 'red', rot=(0, 0, -90 * s), segs=14)
        m.tube([(s * .33, 1.02, 0), (s * .52, .9, .08), (s * .46, .74, .32)], .045, 'iron', 8)
        m.ball((s * .33, 1.04, 0), .09, 'red', 14, 8)
        for a in (-1, 1):
            m.box((s * .46 + a * .045, .74, .39), (.025, .05, .12), 'steel_d', .01, (0, -a * 10, 0))
    m.cyl((0, 1.72, 0), .012, .2, 'steel_d', segs=8)
    with spin.push((0, 1.93, 0)):
        spin.box((0, 0, 0), (.26, .05, .02), 'red', .01)
        spin.ball((.13, 0, 0), .035, 'g_red', 10, 6)
        spin.ball((-.13, 0, 0), .035, 'g_red', 10, 6)
    return [m, spin]


@model('Machines')
def clone():
    """You, from a tube."""
    m, spin = Mesh('Body'), Mesh('Spin', (0, .3, 0))
    m.cyl((0, 0, 0), .44, .2, 'navy', bevel=.04, segs=28)
    m.torus((0, .2, 0), .38, .025, 'g_pink', segs=32, sides=8)
    m.cyl((0, 1.72, 0), .42, .16, 'navy', bevel=.04, segs=28)
    m.torus((0, 1.72, 0), .38, .025, 'g_pink', segs=32, sides=8)
    for i in range(4):
        a = i / 4 * TAU + .78
        m.tube([(math.cos(a) * .39, .18, math.sin(a) * .39), (math.cos(a) * .39, 1.74, math.sin(a) * .39)], .02, 'steel', 8)
    m.box((0, .1, .43), (.26, .1, .06), 'g_cyan', .02)
    with spin.push((0, .3, 0)):
        spin.capsule((0, .05, 0), .23, .95, 'skin', scale=(1, 1, .85))
        spin.lathe([(.2, .1), (.236, .25), (.236, .45), (.225, .5)], 'paper', segs=18, scale=(1.02, 1, .88))
        eyes(spin, .74, .17, .085, .045)
        spin.lathe([(0, .92), (.17, .9), (.18, .94), (.16, 1.02), (.2, 1.1), (.16, 1.18), (0, 1.21)], 'white', segs=16)
        for s in (-1, 1):
            spin.ball((s * .3, .42, .05), .06, 'skin', 12, 8)
    return [m, spin]


@model('Machines')
def endless_line():
    m, spin = Mesh('Body'), Mesh('Spin', (0, 1.32, .02))
    m.box((0, .32, 0), (2.2, .5, .96), 'purple', .07)
    m.box((0, .06, 0), (2.1, .1, .9), 'ink', .03)
    m.box((0, .59, 0), (2.26, .06, .8), 'ink', .025)
    for i in range(15):
        m.box((-1.0 + i * .143, .625, 0), (.1, .014, .7), 'rubber', .004)
    b = Mesh('b')
    food.bun_bottom(b)
    food.bun_top(b)
    for i in range(5):
        for z in (-.18, .18):
            m.add(b, (-.88 + i * .44, .635, z), (0, i * 50, 0), 1.1)
    for x in (-.95, .95):
        m.tube([(x, .6, -.4), (x, 1.32, -.4), (x, 1.4, 0), (x, 1.32, .4), (x, .6, .4)], .05, 'steel', 10)
    for i in range(12):
        m.ball((-1.02 + i * .185, .32, .485), .025, ('g_pink', 'g_cyan', 'g_yellow')[i % 3], 10, 6)
    with spin.push((0, 1.32, .02), (90, 0, 0)):
        for a in (0, 1):
            spin.torus(((a - .5) * .62, 0, 0), .3, .06, 'g_purple', segs=28, sides=8)
    chimney(m, .8, .62, -.38)
    return [m, spin]


# --- tools: held at the lower right, pointing at +z ------------------------------
@model('Tools')
def hand():
    """The player's glove. The palm carries food at the origin."""
    m = Mesh('Hand')
    m.ball((0, -.045, -.02), (.085, .04, .095), 'skin', 18, 10)
    for i, x in enumerate((-.055, -.018, .02, .056)):
        m.tube([(x, -.045, .04), (x * 1.1, -.04, .09), (x * 1.12, -.018, .115 - abs(i - 1.5) * .008)], .0175, 'skin', 10)
        m.ball((x * 1.12, -.018, .115 - abs(i - 1.5) * .008), .0175, 'skin', 10, 6)
    m.tube([(-.07, -.045, -.03), (-.115, -.03, .01), (-.12, -.005, .035)], .019, 'skin', 10)
    m.ball((-.12, -.005, .035), .019, 'skin', 10, 6)
    m.tube([(0, -.05, -.09), (.02, -.075, -.2), (.06, -.13, -.45)], .055, 'paper', 14, .075)
    m.torus((.003, -.052, -.105), .055, .016, 'red', (78, 0, 8), 20, 8)
    return m


@model('Tools')
def patty_gun():
    m = Mesh('Gun')
    m.cyl((0, 0, -.12), .062, .34, 'red', bevel=.02, rot=(90, 0, 0), segs=20)
    m.lathe([(.05, 0), (.078, .02), (.088, .1), (.075, .1), (.05, .03)], 'steel', (0, 0, .2), (90, 0, 0), 20)
    m.torus((0, 0, .1), .064, .012, 'sun', (90, 0, 0), 20, 8)
    m.torus((0, 0, -.02), .064, .012, 'sun', (90, 0, 0), 20, 8)
    m.box((0, -.11, -.08), (.045, .15, .06), 'black', .015, (-14, 0, 0))
    m.torus((0, -.075, -.015), .035, .008, 'black', (0, 0, 90), 14, 6)
    m.cyl((0, .06, -.02), .075, .14, 'glass', bevel=.015)
    for i in range(4):
        m.cyl((0, .065 + i * .033, -.02), .066, .024, 'tomato', bevel=.008)
    m.cyl((0, .2, -.02), .08, .02, 'steel', bevel=.006)
    m.box((-.066, .03, .02), (.01, .03, .1), 'g_yellow', .004)
    return m


@model('Tools')
def sauce_hose():
    m = Mesh('Hose')
    m.cyl((0, 0, -.1), .035, .3, 'steel', bevel=.01, rot=(90, 0, 0), segs=16)
    m.lathe([(.036, 0), (.05, .02), (.026, .12), (.018, .12), (.018, .02)], 'gold', (0, 0, .2), (90, 0, 0), 16)
    m.box((0, .05, -.02), (.026, .025, .16), 'red', .01, (-12, 0, 0))
    m.box((0, -.07, -.06), (.04, .1, .045), 'black', .012, (-12, 0, 0))
    m.tube([(0, 0, -.1), (0, -.01, -.18), (.05, -.08, -.28), (.14, -.2, -.4)], .032, 'tomato', 12)
    for i in range(4):
        m.torus((0, 0, -.06 + i * .07), .037, .006, 'orange', (90, 0, 0), 16, 6)
    return m


@model('Tools')
def gravity_glove():
    m = Mesh('Glove')
    m.ball((0, 0, 0), (.085, .05, .1), 'navy', 18, 10)
    for i, x in enumerate((-.055, -.018, .02, .056)):
        m.tube([(x, 0, .06), (x * 1.3, .015, .12), (x * 1.4, .01, .165 - abs(i - 1.5) * .012)], .02, 'plum', 10)
        m.ball((x * 1.4, .01, .165 - abs(i - 1.5) * .012), .021, 'g_purple', 10, 6)
    m.tube([(-.07, 0, 0), (-.12, .01, .04), (-.13, .02, .075)], .021, 'plum', 10)
    m.torus((0, .045, 0), .045, .012, 'g_purple', segs=24, sides=8)
    m.ball((0, .045, 0), (.034, .02, .034), 'g_white', 14, 8)
    m.tube([(0, 0, -.07), (.02, -.03, -.2), (.06, -.09, -.42)], .062, 'navy', 14, .08)
    m.torus((.003, -.004, -.09), .064, .014, 'steel', (80, 0, 8), 20, 8)
    m.torus((.012, -.018, -.15), .067, .008, 'g_cyan', (78, 0, 8), 20, 8)
    return m


@model('Tools')
def drone():
    m, spin = Mesh('Drone'), Mesh('Spin', (0, 0, 0))
    m.lathe([(0, -.03), (.12, -.03), (.17, -.012), (.175, 0), (.165, .002), (.12, -.012), (0, -.012)], 'white', segs=24)
    m.torus((0, -.014, 0), .165, .006, 'g_cyan', segs=24, sides=6)
    m.ball((0, -.035, 0), (.06, .035, .06), 'red', 14, 8)
    for i in range(4):
        a = i / 4 * TAU + .78
        m.tube([(math.cos(a) * .12, -.02, math.sin(a) * .12), (math.cos(a) * .22, -.02, math.sin(a) * .22)], .008, 'iron', 6)
        m.cyl((math.cos(a) * .22, -.03, math.sin(a) * .22), .016, .03, 'iron', bevel=.004, segs=8)
        m.cyl((math.cos(a) * .22, .002, math.sin(a) * .22), .065, .004, 'glass', bevel=.001, segs=16)
    return m


@model('Tools')
def tray():
    """Carries four things in a row, at x 0 to -0.57."""
    m = Mesh('Tray')
    m.box((-.285, -.012, 0), (.86, .018, .3), 'teal', .008)
    for z in (-.15, .15):
        m.box((-.285, .002, z), (.88, .03, .016), 'mint', .006)
    for x in (-.72, .15):
        m.box((x, .002, 0), (.016, .03, .3), 'mint', .006)
    m.ball((.16, -.04, .02), (.05, .045, .08), 'skin', 14, 8)
    m.ball((.14, .012, .04), (.028, .022, .045), 'skin', 10, 6)
    m.tube([(.17, -.05, -.05), (.19, -.09, -.2), (.22, -.15, -.45)], .055, 'paper', 14, .075)
    return m
