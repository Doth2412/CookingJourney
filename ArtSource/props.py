"""Tables, seats and what the shop upgrades buy. Each has its pivot where the scene builder places it."""
from kit import *
from rooms import burger


@model('Props')
def table_diner():
    m = Mesh('Table')
    m.cyl((0, .68, 0), .45, .045, 'paper', bevel=.015, segs=28)
    m.torus((0, .7, 0), .45, .018, 'red', segs=28, sides=6)
    m.cyl((0, .03, 0), .05, .66, 'steel', bevel=.01, segs=14)
    m.lathe([(0, 0), (.24, 0), (.24, .02), (.06, .07), (0, .07)], 'steel_d', segs=20)
    m.cyl((.12, .725, .1), .032, .13, 'red', bevel=.012, segs=12)
    m.cyl((.05, .725, .16), .032, .13, 'sun', bevel=.012, segs=12)
    m.box((-.12, .765, .12), (.1, .08, .06), 'steel', .012)
    for s in (-1, 1):
        m.cyl((s * .68, .44, 0), .17, .08, 'red', bevel=.03, segs=20)
        m.cyl((s * .68, .02, 0), .03, .43, 'steel', bevel=.005, segs=10)
        m.cyl((s * .68, 0, 0), .13, .025, 'steel_d', bevel=.008, segs=16)
    return m


@model('Props')
def table_complex():
    m = Mesh('Table')
    m.cyl((0, .69, 0), .45, .04, 'white', bevel=.015, segs=28)
    m.torus((0, .69, 0), .43, .012, 'g_cyan', segs=28, sides=6)
    m.lathe([(0, 0), (.26, 0), (.08, .1), (.05, .4), (.12, .69), (0, .69)], 'steel', segs=18)
    m.box((.15, .75, .1), (.12, .07, .08), 'navy', .012)
    m.box((.15, .79, .1), (.1, .02, .06), 'g_pink', .004)
    for s in (-1, 1):
        m.lathe([(0, 0), (.15, 0), (.12, .2), (.19, .42), (.19, .47), (0, .47)], 'blue', (s * .7, 0, 0), segs=18)
    return m


@model('Props')
def table_space():
    m = Mesh('Table')
    m.cyl((0, .69, 0), .45, .04, 'steel', bevel=.015, segs=28)
    m.torus((0, .7, 0), .45, .022, 'g_pink', segs=28, sides=6)
    m.lathe([(0, .3), (.08, .32), (.16, .5), (.14, .69), (0, .69)], 'steel_d', segs=18)
    m.torus((0, .2, 0), .16, .02, 'g_cyan', segs=20, sides=6)
    m.torus((0, .08, 0), .1, .015, 'g_cyan', segs=20, sides=6)
    m.ball((.1, .76, .08), .045, 'g_yellow', 10, 6)
    return m


@model('Props')
def disc():
    """A floating seat, 1 wide."""
    m = Mesh('Disc')
    m.lathe([(0, -.16), (.2, -.14), (.42, -.05), (.5, 0), (.48, .03), (.42, .04), (0, .04)], 'steel', segs=32)
    m.torus((0, -.02, 0), .485, .02, 'g_green', segs=32, sides=6)
    m.lathe([(0, -.2), (.1, -.19), (.17, -.14), (0, -.14)], 'g_cyan', segs=20)
    m.lathe([(0, .041), (.38, .041), (.38, .046), (0, .046)], 'deck_l', segs=32)
    return m


@model('Props')
def shop_sign():
    """Inside view of the big shop sign. Reads from -z."""
    m = Mesh('Sign')
    m.box((0, 0, 0), (2.6, .5, .08), 'red', .04)
    m.box((0, 0, -.03), (2.48, .4, .06), 'butter', .03)
    m.text('BURGER ĐỈNH', (.12, -.01, -.066), .3, 'red', .03, (0, 180, 0))
    with m.push((-1.02, -.13, -.09), (0, 0, 0), (1.35, 1.35, .5)):
        burger(m)
    for i in range(14):
        m.ball((-1.24 + i * .19, .225, -.05), .022, 'g_yellow', 8, 6)
        m.ball((-1.24 + i * .19, -.225, -.05), .022, 'g_yellow', 8, 6)
    return m


@model('Props')
def neon():
    m = Mesh('Neon')
    m.tube([(-1.1, 0, 0), (-.72, 0, 0)], .018, 'g_pink', 8)
    m.tube([(.72, 0, 0), (1.1, 0, 0)], .018, 'g_pink', 8)
    m.text('MỞ KHUYA', (0, 0, -.01), .22, 'g_pink', .03, (0, 180, 0), .0)
    m.torus((0, 0, 0), .19, .014, 'g_cyan', (90, 0, 0), 36, 8, scale=(3.5, 1, 1))
    return m


@model('Props')
def flyers():
    """A pin board on the left wall. Faces +x."""
    m = Mesh('Flyers')
    with m.push(rot=(0, 90, 0)):
        m.box((0, 0, 0), (1.4, .9, .04), 'wood', .012)
        m.box((0, 0, .015), (1.3, .8, .02), 'sand', .005)
        for i, (x, y, r, c) in enumerate(((-.45, .16, 6, 'red'), (-.12, .1, -5, 'sun'), (.2, .17, 3, 'teal'), (.48, .08, -8, 'pink'), (-.4, -.2, -4, 'mint'), (-.04, -.22, 8, 'paper'), (.33, -.2, -3, 'orange'))):
            with m.push((x, y, .03), (0, 0, r)):
                m.box((0, 0, 0), (.25, .32, .006), c, .002)
                m.box((0, -.1, .004), (.18, .018, .003), 'paper' if c != 'paper' else 'red', 0)
                m.box((0, -.13, .004), (.12, .018, .003), 'paper' if c != 'paper' else 'red', 0)
                with m.push((0, .02, .008), (62, 0, 0), (.75, .15, .75)):
                    burger(m)
                m.ball((0, .145, .01), .014, 'red', 8, 6)
    return m


@model('Props')
def chairs():
    """A cushioned bench along the right wall. Faces -x."""
    m = Mesh('Chairs')
    m.box((0, .2, 0), (.46, .06, 2.2), 'wood', .015)
    for z in (-1, 0, 1):
        for x in (-.18, .18):
            m.box((x, .09, z), (.05, .2, .05), 'wood_d', .01)
    for i in range(3):
        c = ('teal', 'sun', 'teal')[i]
        m.box((-.02, .28, -.72 + i * .72), (.42, .12, .68), c, .05)
        m.box((.19, .58, -.72 + i * .72), (.1, .5, .68), c, .045)
    m.ball((-.04, .4, -.85), (.08, .16, .17), 'red', 14, 8, (0, 0, -18))
    return m


@model('Props')
def billboard():
    """Inside poster of the billboard campaign. Reads from -z."""
    m = Mesh('Billboard')
    m.box((0, 0, 0), (3.5, 1.4, .1), 'iron', .03)
    m.box((0, 0, -.045), (3.34, 1.24, .03), 'orange', .01)
    m.text('ĂN LÀ GHIỀN', (.55, .2, -.075), .36, 'paper', .03, (0, 180, 0))
    m.text('CÁCH ĐÂY 0 MÉT', (.55, -.25, -.075), .2, 'wine', .02, (0, 180, 0))
    with m.push((-1.15, -.36, -.12), scale=(3.4, 3.4, .8)):
        burger(m)
    return m


@model('Props')
def bus():
    m = Mesh('Bus')
    m.box((0, 1.35, 0), (6, 2.1, 1.9), 'sun', .18)
    m.box((0, 1.0, 0), (6.04, .16, 1.94), 'red', .04)
    for i in range(6):
        for s in (-1, 1):
            m.box((-2.35 + i * .88, 1.8, s * .945), (.74, .72, .03), 'glass', .05)
    m.box((2.98, 1.72, 0), (.05, .9, 1.6), 'glass', .02)
    m.text('XE DU LỊCH', (.0, .62, -.96), .36, 'red', .02, (0, 180, 0))
    for x in (-1.9, 1.9):
        for s in (-1, 1):
            m.lathe([(0, -.12), (.38, -.12), (.42, -.08), (.42, .08), (.38, .12), (0, .12)], 'rubber', (x, .42, s * .86), (90, 0, 0), 20)
            m.ball((x, .42, s * .97), (.2, .2, .04), 'steel', 14, 6)
    for z in (-.6, .6):
        m.ball((3.0, .72, z), (.05, .13, .13), 'g_yellow', 12, 6)
    return m


@model('Props')
def band():
    """Three beans on a small stage. Faces the room at -x."""
    stage, spin = Mesh('Stage'), []
    stage.box((0, .1, 0), (1.7, .2, 1.5), 'wine', .04)
    stage.box((0, .205, 0), (1.55, .02, 1.35), 'wood', .008)
    for i in range(6):
        stage.ball((-.7 + i * .28, .12, -.76), .03, 'g_yellow', 8, 6)
    out = [stage]
    for i, (x, z, c) in enumerate(((-.5, -.1, 'tomato'), (0, .2, 'teal'), (.5, -.1, 'purple'))):
        m = Mesh('Player%d' % (i + 1), (x, .21, z))
        with m.push((x, .21, z), (0, 180, 0)):
            m.capsule((0, .04, 0), .19, .95, c, scale=(1, 1, .88))
            for s in (-1, 1):
                m.ball((s * .065, .75, .16), (.038, .048, .02), 'white', 10, 6)
                m.ball((s * .065, .75, .178), (.018, .024, .01), 'black', 8, 6)
                m.ball((s * .09, 0, .04), (.06, .06, .09), 'choc', 10, 6, cut=0)
            if i == 0:
                m.ball((.06, .42, .22), (.15, .19, .05), 'orange', 14, 8, (0, 0, 60))
                m.box((-.2, .55, .24), (.34, .04, .025), 'wood_d', .008, (0, 0, -28))
                for s, y in ((-1, .55), (1, .42)):
                    m.ball((s * .17, y, .28), .05, 'skin', 10, 6)
            elif i == 1:
                m.tube([(0, .6, .22), (0, .58, .4), (0, .36, .46), (0, .3, .36), (0, .42, .32)], .03, 'gold', 8, .055)
                for s in (-1, 1):
                    m.ball((s * .07, .5, .42), .05, 'skin', 10, 6)
                m.lathe([(0, .9), (.24, .9), (.24, .915), (.14, .93), (.13, 1.03), (0, 1.04)], 'black', segs=18)
            else:
                m.cyl((0, .1, .36), .17, .3, 'red', bevel=.02, segs=18)
                m.cyl((0, .4, .36), .165, .015, 'paper', bevel=.004, segs=18)
                for s in (-1, 1):
                    m.ball((s * .17, .56, .3), .05, 'skin', 10, 6)
                    m.tube([(s * .17, .56, .3), (s * .06, .46, .4)], .01, 'wood_l', 6)
        out.append(m)
    return out


@model('Props')
def livestream():
    """A huge screen on the right. Faces -x."""
    m = Mesh('Screen')
    with m.push(rot=(0, -90, 0)):
        m.box((0, 0, 0), (3.5, 2.1, .14), 'black', .05)
        m.box((0, 0, .07), (3.34, 1.94, .02), 'g_pink', .02)
        with m.push((-.6, -.62, .16), scale=(4.2, 4.2, .6)):
            burger(m)
        m.box((1.05, .7, .095), (.95, .28, .03), 'red', .03)
        m.text('LIVE', (1.12, .7, .115), .22, 'white', .015)
        m.ball((.74, .7, .115), .05, 'white', 12, 6)
        for i, (x, y) in enumerate(((.7, .25), (1.2, .05), (.85, -.3), (1.3, -.55))):
            s = .11 + .03 * (i % 2)
            m.ball((x - s * .45, y + s * .3, .09), (s * .62, s * .62, .03), 'white', 12, 6)
            m.ball((x + s * .45, y + s * .3, .09), (s * .62, s * .62, .03), 'white', 12, 6)
            m.prism([(-s, s * .15), (s, s * .15), (0, -s)], .05, 'white', (x, y, .09))
        m.tube([(-1.2, 1.0, 0), (-1.2, 3.7, 0)], .04, 'steel_d', 8)
        m.tube([(1.2, 1.0, 0), (1.2, 3.7, 0)], .04, 'steel_d', 8)
    return m


@model('Props')
def giant_door():
    """A mouth-shaped arch above the entrance. Reads from -z."""
    m = Mesh('Door')
    for i in range(17):
        a = math.pi * i / 16
        m.ball((math.cos(a) * 2.5, -1.9 + math.sin(a) * 2.2, 0), .3, 'red' if i % 2 else 'sun', 14, 8)
    for i in range(6):
        m.box((-1.4 + i * .56, .02 - abs(i - 2.5) * .12, -.02), (.42, .4, .16), 'paper', .08)
    m.text('ĂN NGAY', (0, .75, -.1), .7, 'g_yellow', .1, (0, 180, 0))
    return m


@model('Props')
def helicopter():
    m, spin = Mesh('Body'), Mesh('Spin', (0, 1.02, 0))
    m.ball((0, 0, 0), (.95, .82, 1.35), 'green', 22, 14)
    m.ball((0, .1, -.62), (.72, .6, .8), 'glass', 20, 12)
    m.tube([(0, .15, 1.0), (0, .3, 2.0), (0, .45, 3.0)], .24, 'green', 12, .1)
    m.box((0, .75, 3.0), (.07, .8, .45), 'red', .03)
    m.torus((.1, .5, 3.05), .26, .03, 'steel', (0, 0, 90), 18, 6)
    for s in (-1, 1):
        m.tube([(s * .65, -.95, -1.2), (s * .65, -1.0, -.9), (s * .65, -1.0, 1.0)], .045, 'iron', 8)
        for z in (-.5, .5):
            m.tube([(s * .5, -.6, z), (s * .65, -1.0, z)], .035, 'iron', 6)
        m.text('SHIP', (s * .93, -.05, .25), .4, 'paper', .05, (0, s * 90, 0))
    m.cyl((0, .75, 0), .08, .3, 'iron', segs=10)
    with spin.push((0, 1.02, 0)):
        spin.cyl((0, 0, 0), .12, .08, 'red', segs=12)
        for i in range(2):
            spin.box((0, .05, 0), (6, .03, .22), 'iron', .01, (0, i * 90, 0))
    return [m, spin]


@model('Props')
def portal():
    m, spin = Mesh('Ring'), Mesh('Spin', (0, 0, 0))
    m.torus((0, 0, 0), 3.6, .38, 'plum', (90, 0, 0), 48, 12)
    m.torus((0, 0, 0), 3.2, .1, 'g_purple', (90, 0, 0), 48, 8)
    m.torus((0, 0, 0), 4.0, .1, 'g_cyan', (90, 0, 0), 48, 8)
    for i in range(12):
        a = i / 12 * TAU
        m.box((math.cos(a) * 3.6, math.sin(a) * 3.6, 0), (.5, .9, .95), 'steel', .1, (0, 0, math.degrees(a)))
        m.ball((math.cos(a) * 3.6, math.sin(a) * 3.6, -.5), .16, 'g_yellow', 10, 6)
    for arm in range(5):
        pts = [(math.cos(arm * TAU / 5 + t * .5) * t * .34, math.sin(arm * TAU / 5 + t * .5) * t * .34, 0) for t in [k * .75 for k in range(12)]]
        spin.tube(pts, .09, ('g_purple', 'g_pink', 'g_cyan', 'g_purple', 'g_blue')[arm], 6, .2)
    spin.ball((0, 0, 0), (.5, .5, .2), 'g_white', 16, 10)
    return [m, spin]


@model('Props')
def moon():
    """The moon with an advertisement on it. Faces the restaurant at -z."""
    m = Mesh('Moon')
    m.ball((0, 0, 0), 13, 'moon', 36, 22)
    for x, y, r in ((-6, 7, 2), (5, 8, 1.5), (8, -5, 2.2), (-8, -5, 1.6), (1, -9.5, 1.7)):
        n = Vector((x, y, -math.sqrt(max(0, 169 - x * x - y * y)))).normalized()
        q = n.to_track_quat('Y', 'Z').to_euler()
        m.torus(tuple(n * 12.9), r, .35, 'grey_l', tuple(math.degrees(a) for a in q), 20, 6)
    with m.push((0, -5, -14.5), scale=(36, 36, 14)):
        burger(m)
    m.text('ĂN ĐI', (0, 5.2, -14), 4.6, 'g_red', .8, (0, 180, 0))
    return m


@model('Props')
def clock():
    """The time machine: a big clock whose hands run the wrong way. Faces +z before it is turned."""
    m, spin = Mesh('Dial'), Mesh('Spin', (0, 0, 0))
    m.lathe([(0, -.15), (1.4, -.15), (1.5, -.08), (1.5, .08), (1.4, .12), (0, .12)], 'gold', rot=(90, 0, 0), segs=40)
    m.lathe([(0, .125), (1.3, .125), (1.3, .15), (0, .15)], 'paper', rot=(90, 0, 0), segs=40)
    for i in range(12):
        a = i / 12 * TAU
        m.box((math.sin(a) * 1.12, math.cos(a) * 1.12, .16), (.07, .2 if i % 3 else .3, .04), 'plum', .01, (0, 0, -math.degrees(a)))
    m.torus((0, 0, 0), 1.75, .06, 'g_cyan', (90, 0, 20), 40, 8)
    m.torus((0, 0, 0), 1.85, .05, 'g_pink', (90, 25, 0), 40, 8)
    spin.box((0, .4, .2), (.09, .9, .04), 'red', .015)
    spin.box((.3, 0, .2), (.65, .09, .04), 'plum', .015)
    spin.ball((0, 0, .21), .1, 'gold', 12, 8)
    return [m, spin]


@model('Props')
def ufo():
    m = Mesh('Ufo')
    m.lathe([(0, -.5), (.7, -.48), (1.6, -.2), (2.5, 0), (2.4, .12), (1.5, .3), (1.1, .42), (0, .42)], 'steel', segs=40)
    m.lathe([(0, 1.25), (.5, 1.2), (.9, .9), (1.1, .4)], 'glass', segs=30)
    m.torus((0, 0, 0), 2.45, .08, 'g_green', segs=40, sides=6)
    for i in range(12):
        a = i / 12 * TAU
        m.ball((math.cos(a) * 1.9, -.13, math.sin(a) * 1.9), .13, ('g_yellow', 'g_pink', 'g_cyan')[i % 3], 10, 6)
    m.ball((0, .7, 0), (.35, .4, .3), 'alien', 16, 10)
    for s in (-1, 1):
        m.ball((s * .13, .78, -.25), (.08, .11, .05), 'black', 10, 6)
    m.torus((0, -.5, 0), .6, .06, 'g_green', segs=24, sides=6)
    return m


@model('Props')
def chart_frame():
    """The robot code chart. Its text is made in the game."""
    m = Mesh('Chart')
    m.box((0, 0, -.02), (2.0, 1.2, .06), 'steel', .03)
    m.box((0, 0, .012), (1.9, 1.1, .01), 'ink', .004)
    for x in (-.9, .9):
        m.ball((x, .54, .02), .025, 'g_green', 8, 6)
    return m


@model('Props')
def title_burger():
    """The hero burger of the logo and the icon."""
    m = Mesh('Burger')
    burger(m)
    return m
