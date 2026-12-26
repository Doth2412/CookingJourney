"""The four restaurants, in scene coordinates: the kitchen at z -2.4..1.2, the guests towards +z.
Sizes match the colliders in KitchenSceneBuilder and ExpansionBuilder."""
from kit import *
import food

BENCH, BACK = .88, -1.75


def tiles(m, x0, x1, z0, z1, y, size, colors, pick=lambda i, j: (i + j) % 2):
    nx, nz = max(1, round((x1 - x0) / size)), max(1, round((z1 - z0) / size))
    dx, dz = (x1 - x0) / nx, (z1 - z0) / nz
    by = {}
    for i in range(nx):
        for j in range(nz):
            by.setdefault(colors[pick(i, j) % len(colors)], []).append((x0 + i * dx, z0 + j * dz))
    for color, spots in by.items():
        m.sheet([((x, y, z), (x, y, z + dz), (x + dx, y, z + dz), (x + dx, y, z)) for x, z in spots], color)


def slab(m, x0, x1, y0, y1, z0, z1, color, bevel=0):
    """A box given by its limits."""
    m.box(((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2), (x1 - x0, y1 - y0, z1 - z0), color, bevel)


def wall(m, length, height, holes, thick, bands):
    """A wall along x from 0, facing +z at z = 0, with rectangular holes (x0, x1, y0, y1). `bands` are (y, color)."""
    xs = sorted({0, length, *[h[0] for h in holes], *[h[1] for h in holes]})
    ys = sorted({0, height, *[h[2] for h in holes], *[h[3] for h in holes], *[b[0] for b in bands]})
    for x0, x1 in zip(xs, xs[1:]):
        for y0, y1 in zip(ys, ys[1:]):
            cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
            if any(h[0] < cx < h[1] and h[2] < cy < h[3] for h in holes):
                continue
            color = [c for y, c in bands if y <= cy][-1]
            slab(m, x0, x1, y0, y1, -thick, 0, color)


def window(m, x0, x1, y0, y1, frame='paper', bars=(1, 1), depth=.1):
    t = .07
    for a in ((x0 - t, x1 + t, y0 - t, y0), (x0 - t, x1 + t, y1, y1 + t), (x0 - t, x0, y0, y1), (x1, x1 + t, y0, y1)):
        slab(m, *a, -depth - .02, .03, frame, .012)
    slab(m, x0 - .13, x1 + .13, y0 - t - .05, y0 - t, -depth, .1, frame, .015)
    for i in range(bars[0]):
        x = x0 + (x1 - x0) * (i + 1) / (bars[0] + 1)
        slab(m, x - .02, x + .02, y0, y1, -depth / 2 - .02, -depth / 2 + .02, frame)
    for i in range(bars[1]):
        y = y0 + (y1 - y0) * (i + 1) / (bars[1] + 1)
        slab(m, x0, x1, y - .02, y + .02, -depth / 2 - .02, -depth / 2 + .02, frame)


def pot_plant(m, at, s=1, pot='terracotta'):
    with m.push(at, (0, 0, 0), s):
        m.lathe([(0, 0), (.13, 0), (.18, .28), (.2, .28), (.2, .34), (.17, .34), (.16, .3), (0, .3)], pot, segs=16)
        for i in range(9):
            a = i * 2.4
            r = .1 + .02 * i
            with m.push((math.cos(a) * .03, .3, math.sin(a) * .03), (0, -math.degrees(a), 0)):
                m.ball((r * .9, .34 + (9 - i) * .045, 0), (.2, .035, .085), 'green' if i % 2 else 'leaf', 10, 6, (0, 0, 40 + (9 - i) * 4))
        m.tube([(0, .3, 0), (0, .62, 0)], .02, 'forest', 6)


def lamp(m, at, drop, shade='red', r=.2, light='g_white'):
    x, y, z = at
    m.tube([(x, y, z), (x, y - drop, z)], .01, 'black', 6)
    m.lathe([(.03, 0), (.05, -.02), (r * .6, -.1), (r, -.2), (r - .015, -.2), (r * .55, -.1), (0, -.04)], shade, (x, y - drop, z), segs=20)
    m.ball((x, y - drop - .16, z), .065, light, 12, 8)


def picture(m, at, w, h, frame, back, thing, scale, rot=(0, 0, 0)):
    with m.push(at, rot):
        m.box((0, 0, 0), (w, h, .04), frame, .012)
        m.box((0, 0, .018), (w - .08, h - .08, .012), back, .004)
        if thing:
            with m.push((0, -.02, .03), (62, 0, 0), (scale, scale * .25, scale)):
                thing(m)


def burger(m, y=0, big=True):
    """A display burger, .3 tall and .21 wide."""
    parts = [(food.bun, 0, ['Base'], None), (food.lettuce, .045, None, None), (food.patty, .06, None, 'bun_d'), (food.cheese, .104, None, None),
             (food.tomato, .112, None, None), (food.bun, .135, ['Lid'], None)]
    for f, h, only, tint in parts:
        made = f()
        for p in made if isinstance(made, list) else [made]:
            if only and p.name not in only:
                continue
            if tint:
                import kitchen
                kitchen.recolor(p, 'white', 'choc')
                kitchen.recolor(p, 'mark', 'black')
            m.add(p, (0, y + h, 0))


def jar(m, at, color, s=1):
    with m.push(at, scale=s):
        m.cyl((0, 0, 0), .05, .13, color, bevel=.015, segs=14)
        m.cyl((0, .13, 0), .046, .03, 'paper', bevel=.008, segs=14)


def bench(m, x0, x1, front=-1.4, back=-2.3, doors='steel', top='steel_d'):
    """Steel cupboards the machines stand on. The top is at bench height."""
    slab(m, x0 + .03, x1 - .03, .1, .82, back, front - .04, doors, .01)
    slab(m, x0 + .06, x1 - .06, 0, .1, back, front - .1, 'iron')
    slab(m, x0, x1, .82, BENCH, back, front, top, .015)
    n = max(1, round((x1 - x0) / .75))
    w = (x1 - x0 - .06) / n
    for i in range(n):
        x = x0 + .03 + w * (i + .5)
        m.box((x, .46, front - .035), (w - .04, .66, .025), 'grey_l', .015)
        m.box((x, .7, front - .01), (w * .5, .03, .03), 'steel_d', .01)


def counter(m, x0, x1, color='red', stripe='paper', z=.9):
    slab(m, x0 + .02, x1 - .02, .08, .94, z - .27, z + .27, color, .015)
    slab(m, x0 + .05, x1 - .05, 0, .08, z - .22, z + .22, 'iron')
    slab(m, x0, x1, .94, 1.0, z - .3, z + .3, 'wood_l', .018)
    for y in (.3, .36):
        slab(m, x0, x1, y, y + .025, z + .262, z + .282, stripe, .005)
    n = max(1, round((x1 - x0) / 1.0))
    w = (x1 - x0) / n
    for i in range(n):
        m.box((x0 + w * (i + .5), .66, z + .27), (w - .16, .36, .02), stripe if i % 2 else 'sun', .012)
        m.box((x0 + w * (i + .5), .48, z - .27), (w - .1, .7, .02), 'wood', .012)
        m.box((x0 + w * (i + .5), .6, z - .282), (w - .22, .02, .01), 'wood_d', .004)


@model('Rooms')
def first_kitchen():
    m, props = Mesh('Room'), Mesh('Props')
    tiles(m, -3, 3, -2.4, 1.0, 0, .5, ('tile_w', 'tile_t'))
    slab(m, -3, 3, -.1, -.005, -2.4, 1.0, 'grey')
    # Back wall with a tiled splash zone.
    slab(m, -3, 3, 0, 3, -2.49, -2.39, 'cream')
    with m.push((0, 0, -2.385), (90, 0, 0)):
        tiles(m, -3, 3, -1.65, -.88, 0, .1925, ('tile_w', 'tile_w', 'tile_t'), lambda i, j: (i * 2 + j * 5) % 7)
    slab(m, -3, 3, 1.65, 1.69, -2.4, -2.36, 'teal', .008)
    bench(props, -2.95, 2.95)
    counter(props, -3, 3)
    # Side shelf for the crates.
    for y in (.08, .42):
        slab(props, -2.93, -2.37, y, y + .035, -1.33, .53, 'wood', .008)
    slab(props, -2.96, -2.34, .75, .8, -1.36, .56, 'wood_l', .012)
    for x in (-2.92, -2.38):
        for z in (-1.31, .51):
            slab(props, x - .03, x + .03, 0, .76, z - .03, z + .03, 'wood_d', .008)
    for i in range(5):
        jar(props, (-2.65 + (i % 2) * .14, .455, -1.1 + i * .3), ('tomato', 'sun', 'leaf', 'orange', 'purple')[i], 1.5)
        props.box((-2.66, .22, -1.05 + i * .36), (.4, .2, .28), 'sand', .03)
    # Hood over the first griddle.
    slab(props, -1.0, .2, 2.0, 2.14, -2.38, -1.62, 'steel', .02)
    props.box((-.4, 2.32, -2.12), (.8, .4, .5), 'steel', .03, taper=.6)
    slab(props, -.6, -.2, 2.5, 3.0, -2.36, -2.0, 'steel_d', .02)
    slab(props, -.95, .15, 1.985, 2.0, -2.3, -1.68, 'iron')
    for x in (-.75, -.05):
        props.ball((x, 1.985, -1.95), (.07, .02, .07), 'g_white', 12, 6)
    # Rail with tools.
    props.tube([(.45, 1.62, -2.33), (1.5, 1.62, -2.33)], .012, 'steel_d', 8)
    for i, c in enumerate(('red', 'black', 'wood', 'teal')):
        x = .6 + i * .25
        props.tube([(x, 1.62, -2.32), (x, 1.42, -2.32)], .013, c, 6)
        if i % 2:
            props.ball((x, 1.34, -2.32), (.045, .06, .025), 'steel', 12, 8)
        else:
            props.box((x, 1.35, -2.32), (.09, .13, .012), 'steel', .005)
    # Shelf with jars and plates.
    slab(props, .5, 2.7, 2.06, 2.1, -2.38, -2.12, 'wood', .01)
    for x in (.7, 2.5):
        props.box((x, 2.0, -2.26), (.03, .12, .22), 'wood_d', .006)
    for i in range(6):
        jar(props, (.66 + i * .17, 2.1, -2.25), ('tomato', 'sun', 'leaf', 'choc', 'orange', 'pink')[i], 1.25)
    for i in range(6):
        props.cyl((1.95, 2.1 + i * .018, -2.25), .12 - i * .002, .016, 'paper', bevel=.004, segs=20)
    for i in range(3):
        props.cyl((2.35, 2.1 + i * .06, -2.25), .06 + .01 * i, .07, ('teal', 'sun', 'red')[i], r2=.07 + .01 * i, segs=16)
    picture(props, (1.6, 2.52, -2.36), .7, .5, 'wood_d', 'butter', lambda q: burger(q), 1.5)
    props.lathe([(0, 0), (.2, 0), (.21, .02), (.2, .04), (0, .04)], 'red', (2.55, 2.55, -2.38), (90, 0, 0), 24)
    props.lathe([(0, .03), (.17, .03), (.17, .045), (0, .045)], 'paper', (2.55, 2.55, -2.38), (90, 0, 0), 24)
    props.box((2.55, 2.61, -2.33), (.018, .12, .008), 'black')
    props.box((2.59, 2.55, -2.33), (.09, .018, .008), 'black')
    return [m, props]


def street(m, z0, half, seed, height=(4, 9), depth=6):
    """A pavement, a road and toy houses, all seen from inside."""
    rnd = random.Random(seed)
    slab(m, -half, half, -.12, -.03, z0, z0 + 1.6, 'concrete')
    slab(m, -half, half, -.14, -.07, z0 + 1.6, z0 + depth, 'asphalt')
    slab(m, -half, half, -.12, -.03, z0 + depth, z0 + depth + 2, 'concrete')
    for i in range(int(half)):
        slab(m, -half + i * 2, -half + i * 2 + 1, -.07, -.065, z0 + 1.6 + (depth - 1.6) / 2 - .07, z0 + 1.6 + (depth - 1.6) / 2 + .07, 'paper')
    x = -half
    colors = ['butter', 'terracotta', 'mint', 'lilac', 'blush', 'sky', 'cream', 'orange', 'pink']
    k = 0
    while x < half:
        w, h = rnd.uniform(2.4, 4), rnd.uniform(*height)
        z = z0 + depth + 2
        slab(m, x, x + w - .08, -.05, h, z, z + 2, colors[k % len(colors)], .04)
        slab(m, x - .05, x + w - .03, h, h + .18, z - .1, z + 2, 'paper', .04)
        slab(m, x + .1, x + w - .18, 0, .9 if k % 2 else 1.0, z - .03, z, 'brick' if k % 2 else 'teal')
        columns = 2 if w < 3.2 else 3
        for i in range(columns):
            for j in range(int((h - 1.4) / 1.5)):
                cx, cy = x + (w - .08) * (i + .5) / columns, 2.0 + j * 1.5
                slab(m, cx - .33, cx + .33, cy - .42, cy + .42, z - .05, z, 'paper', .01)
                slab(m, cx - .27, cx + .27, cy - .36, cy + .36, z - .07, z - .04, 'g_yellow' if rnd.random() < .3 else 'glass')
        slab(m, x + w / 2 - .35, x + w / 2 + .25, 0, 1.6, z - .08, z, 'wood_d', .015)
        x += w
        k += 1
    for i in range(int(half / 2.2)):
        tx = -half + 2 + i * 4.4
        if abs(tx) < 1.4:
            tx += 2.2
        tree(m, (tx, -.03, z0 + depth + .9), rnd.uniform(.8, 1.15))


def tree(m, at, s=1):
    with m.push(at, scale=s):
        m.cyl((0, 0, 0), .11, 1.2, 'wood_d', r2=.08, segs=10)
        for x, y, z, r in ((0, 1.9, 0, .72), (.4, 1.6, .1, .48), (-.42, 1.65, -.05, .5), (.05, 2.4, 0, .5)):
            m.ball((x, y, z), r, 'green' if r < .6 else 'leaf', 12, 8)


def car(m, at, color, rot=0):
    with m.push(at, (0, rot, 0)):
        m.box((0, .42, 0), (2.1, .42, .95), color, .12)
        m.box((-.05, .78, 0), (1.15, .42, .84), 'glass', .12, taper=.85)
        m.box((-.05, .97, 0), (1.0, .08, .74), color, .035)
        for x in (-.65, .65):
            for z in (-.45, .45):
                m.lathe([(0, -.07), (.2, -.07), (.22, -.04), (.22, .04), (.2, .07), (0, .07)], 'rubber', (x, .24, z), (90, 0, 0), 16)
                m.ball((x, .24, z * 1.14), (.1, .1, .03), 'steel', 12, 6)
        for z in (-.3, .3):
            m.ball((1.04, .45, z), (.03, .07, .09), 'g_yellow', 10, 6)


@model('Rooms')
def shop_1():
    """Act one: a tiny warm corner diner."""
    m, props, top = Mesh('Room'), Mesh('Props'), Mesh('Ceiling')
    tiles(m, -3, 3, 1.0, 6, -.002, .25, ('wood_l', 'wood', 'wood_l', 'wood_l', 'wood'), lambda i, j: (i * 3 + (j // 4 + i) * 2) % 5)
    slab(m, -3, 3, -.1, -.01, 1.0, 6, 'wood_d')
    bands = [(0, 'terracotta'), (1.0, 'cream')]
    # Side walls: x runs along the wall.
    with m.push((-3, 0, 6.0), (0, 90, 0)):
        wall(m, 8.45, 3, [(1.0, 2.9, 1.1, 2.35)], .1, bands)
        slab(m, 0, 8.45, .97, 1.05, -.02, .04, 'paper', .01)
        slab(m, 0, 8.45, 0, .12, -.02, .03, 'wood_d', .01)
        slab(m, 0, 8.45, 2.9, 3.0, -.02, .05, 'paper', .01)
        window(m, 1.0, 2.9, 1.1, 2.35, bars=(1, 1))
    with m.push((3, 0, -2.45), (0, -90, 0)):
        wall(m, 8.45, 3, [], .1, bands)
        slab(m, 0, 8.45, .97, 1.05, -.02, .04, 'paper', .01)
        slab(m, 0, 8.45, 0, .12, -.02, .03, 'wood_d', .01)
        slab(m, 0, 8.45, 2.9, 3.0, -.02, .05, 'paper', .01)
    # Front wall seen from inside, with two windows and the door.
    with m.push((3, 0, 6.0), (0, 180, 0)):
        wall(m, 6, 3, [(.45, 1.95, .9, 2.35), (2.3, 3.7, 0, 2.45), (4.05, 5.55, .9, 2.35)], .1, bands)
        window(m, .45, 1.95, .9, 2.35, bars=(1, 0))
        window(m, 4.05, 5.55, .9, 2.35, bars=(1, 0))
        slab(m, 2.2, 2.3, 0, 2.55, -.13, .05, 'green', .015)
        slab(m, 3.7, 3.8, 0, 2.55, -.13, .05, 'green', .015)
        slab(m, 2.2, 3.8, 2.45, 2.55, -.13, .05, 'green', .015)
        slab(m, 0, 6, 2.9, 3.0, -.02, .05, 'paper', .01)
    # The open door.
    with m.push((.7, 0, 6.05), (0, -100, 0)):
        slab(m, 0, .06, 0, 2.4, -.03, .03, 'green', .01)
        slab(m, .06, 1.2, 0, .9, -.03, .03, 'green', .01)
        slab(m, .06, 1.2, 2.25, 2.4, -.03, .03, 'green', .01)
        slab(m, 1.14, 1.26, 0, 2.4, -.03, .03, 'green', .01)
        m.ball((1.08, 1.05, .06), .04, 'gold', 10, 6)
    slab(props, -.6, .6, .0, .02, 5.2, 5.85, 'brick', .006)
    props.text('XIN CHÀO', (0, .024, 5.52), .17, 'paper', .006, (-90, 180, 0))
    # Awning outside.
    for i in range(10):
        c = 'red' if i % 2 else 'paper'
        props.box((-2.7 + i * .6, 2.62, 6.55), (.6, .04, 1.05), c, .005, (-18, 0, 0))
        props.ball((-2.7 + i * .6, 2.46, 7.05), (.3, .13, .03), c, 12, 6)
    # Pictures, plants and lamps.
    picture(props, (2.97, 1.75, 2.0), .8, .62, 'wood_d', 'butter', lambda q: burger(q), 1.9, (0, -90, 0))
    picture(props, (2.97, 1.95, 3.1), .55, .7, 'gold', 'mint', lambda q: burger(q), 1.3, (0, -90, 0))
    picture(props, (2.97, 1.65, 5.1), .8, .55, 'wood_d', 'blush', lambda q: burger(q), 1.6, (0, -90, 0))
    picture(props, (-2.97, 1.8, 1.7), .7, .62, 'red', 'sky', lambda q: burger(q), 1.6, (0, 90, 0))
    pot_plant(props, (-2.65, 0, 5.6), 1.35)
    pot_plant(props, (2.65, 0, 5.6), 1.2, 'teal')
    for x, z in ((-1.5, 2.6), (1.5, 2.6), (0, 4.4)):
        lamp(props, (x, 3, z), .55, 'red' if x else 'sun')
    lamp(props, (-1.2, 3, .9), .6, 'teal', .17)
    lamp(props, (.2, 3, .9), .6, 'teal', .17)
    # A row of bunting.
    for i in range(12):
        t = i / 11
        x = -2.8 + 5.6 * t
        y = 2.78 - math.sin(t * math.pi) * .22
        props.prism([(-.09, 0), (.09, 0), (0, -.2)], .012, ('red', 'sun', 'teal', 'paper')[i % 4], (x, y, 1.45))
    props.tube([(-3 + 6 * i / 14, 2.86 - math.sin(i / 14 * math.pi) * .29, 1.45) for i in range(15)], .008, 'wood_d', 6)
    slab(top, -3.05, 3.05, 3.0, 3.06, -2.45, 6.05, 'paper')
    for z in (-1.3, .3, 1.9, 3.5, 5.1):
        slab(top, -3, 3, 2.88, 3.0, z - .07, z + .07, 'wood', .015)
    out = Mesh('Outside')
    street(out, 6.05, 15, 1)
    car(out, (3.4, -.07, 9.2), 'red')
    car(out, (-4.6, -.07, 10.6), 'sun', 180)
    for x in (-2.1, 2.1):
        pot_plant(out, (x, -.03, 6.5), 1.2)
    with out.push((-3.1, 0, 2)):
        slab(out, -8, -.1, -.12, -.05, -3, 6, 'grass')
        tree(out, (-2.4, 0, 1.4), 1.2)
        tree(out, (-4.4, 0, 3), 1.4)
        tree(out, (-3.2, 0, 4.6), 1)
    return [m, props, top, out]


def shop_window_wall(m, length, height, holes, bands, frame, thick=.1, bars=(1, 1)):
    wall(m, length, height, holes, thick, bands)
    for h in holes:
        if h[2] > 0:
            window(m, *h, frame, bars)


@model('Rooms')
def shop_2():
    """Act two: a big retro diner."""
    m, props, top, out = Mesh('Room'), Mesh('Props'), Mesh('Ceiling'), Mesh('Outside')
    W, F, H = 7, 11, 3.6
    tiles(m, -W, W, 1.0, F, -.01, .5, ('red', 'cream'))
    tiles(m, -W, -3, -2.45, 1.0, -.01, .5, ('tile_w', 'tile_t'))
    tiles(m, 3, W, -2.45, 1.0, -.01, .5, ('tile_w', 'tile_t'))
    bands = [(0, 'teal'), (1.0, 'butter')]
    with m.push((-W, 0, F), (0, 90, 0)):
        shop_window_wall(m, F + 2.45, H, [(1 + i * 2.5, 2.9 + i * 2.5, 1.1, 2.8) for i in range(4)], bands, 'paper')
        slab(m, 0, F + 2.45, .97, 1.06, -.02, .05, 'red', .01)
        slab(m, 0, F + 2.45, 0, .14, -.02, .03, 'iron', .01)
    with m.push((W, 0, -2.45), (0, -90, 0)):
        shop_window_wall(m, F + 2.45, H, [(4.2 + i * 2.5, 6.1 + i * 2.5, 1.1, 2.8) for i in range(3)], bands, 'paper')
        slab(m, 0, F + 2.45, .97, 1.06, -.02, .05, 'red', .01)
        slab(m, 0, F + 2.45, 0, .14, -.02, .03, 'iron', .01)
    with m.push((W, 0, F), (0, 180, 0)):
        shop_window_wall(m, 14, H, [(.6, 2.7, .9, 2.8), (3.1, 5.2, .9, 2.8), (5.5, 8.5, 0, 2.7), (8.8, 10.9, .9, 2.8), (11.3, 13.4, .9, 2.8)], bands, 'paper', bars=(1, 0))
        for x in (5.4, 6.95, 8.5):
            slab(m, x, x + .1, 0, 2.7, -.12, .05, 'steel', .015)
        slab(m, 5.4, 8.6, 2.7, 2.82, -.12, .05, 'steel', .015)
    slab(m, -W, W, 0, H, -2.55, -2.46, 'butter')
    with m.push((0, 0, -2.45), (90, 0, 0)):
        for a, b in ((-W, -3), (3, W)):
            tiles(m, a, b, -1.65, -.88, 0, .1925, ('tile_w', 'tile_w', 'tile_t'), lambda i, j: (i * 2 + j * 5) % 7)
    # Booth sofas along both long walls, in front of the windows.
    for s in (-1, 1):
        for i in range(3):
            z = 4.2 + i * 2.35
            if s > 0 and i == 0:
                continue
            for dz in (-.85, .85):
                props.box((s * 6.45, .28, z + dz), (.95, .3, .5), 'red', .06)
                props.box((s * 6.45, .75, z + dz * 1.28), (.95, .85, .14), 'red', .06)
                props.box((s * 6.45, 1.17, z + dz * 1.28), (.99, .06, .18), 'paper', .025)
            props.box((s * 6.45, .74, z), (.9, .05, .7), 'paper', .02)
            props.box((s * 6.45, .37, z), (.1, .72, .1), 'steel', .02)
            props.cyl((s * 6.5, .765, z), .035, .13, 'red', bevel=.012, segs=12)
            props.cyl((s * 6.4, .765, z + .12), .035, .13, 'sun', bevel=.012, segs=12)
    # Jukebox near the door.
    with props.push((-3.0, 0, 10.6), (0, 180, 0)):
        props.box((0, .62, 0), (.85, 1.2, .5), 'purple', .08)
        props.lathe([(0, -.25), (.42, -.25), (.42, .25), (0, .25)], 'purple', (0, 1.2, 0), (90, 0, 0), 28)
        props.torus((0, 1.2, .24), .34, .035, 'g_pink', (90, 0, 0), 28, 8)
        props.torus((0, 1.2, .24), .25, .025, 'g_yellow', (90, 0, 0), 28, 8)
        props.box((0, .95, .25), (.5, .22, .03), 'g_cyan', .015)
        props.box((0, .42, .25), (.6, .5, .03), 'gold', .02)
        for i in range(5):
            props.box((-.2 + i * .1, .42, .27), (.03, .42, .02), 'wood_d', .006)
    pot_plant(props, (2.6, 0, 10.4), 1.6, 'teal')
    pot_plant(props, (-6.5, 0, 10.4), 1.6)
    pot_plant(props, (6.5, 0, 10.4), 1.6, 'sun')
    for x in (-4.5, -1.5, 1.5, 4.5):
        for z in (3.2, 6, 8.8):
            lamp(props, (x, H, z), .7, ('red', 'teal', 'sun')[int(z) % 3], .26)
    # Pictures over the kitchen wing.
    for x, c in ((-5.2, 'mint'), (-3.9, 'blush'), (6.2, 'sky')):
        picture(props, (x, 2.4, -2.43), .85, .85, 'gold', c, lambda q: burger(q), 2.2)
    slab(top, -W, W, H, H + .06, -2.5, F, 'paper')
    for x in (-3.5, 0, 3.5):
        slab(top, x - .09, x + .09, H - .14, H, -2.5, F, 'teal', .02)
    slab(top, -W, W, H - .1, H, 1.0, 1.12, 'red', .015)
    street(out, 11.05, 22, 2, (5, 11), 8)
    car(out, (-4, -.07, 14.4), 'blue')
    car(out, (9, -.07, 16.4), 'orange', 180)
    for s in (-1, 1):
        for i in range(5):
            tree(out, (s * (9.5 + i % 2 * 1.6), 0, -1 + i * 2.6), 1 + .1 * i)
        slab(out, min(s * 7.06, s * 18), max(s * 7.06, s * 18), -.12, -.05, -4, 11, 'grass')
    return [m, props, top, out]


@model('Rooms')
def shop_3():
    """Act three: a food complex with neon, glass and a skyline."""
    m, props, top, out = Mesh('Room'), Mesh('Props'), Mesh('Ceiling'), Mesh('Outside')
    W, F, H = 12, 18.5, 7
    tiles(m, -W, W, 1.0, F, -.01, 1, ('grey_l', 'white', 'grey_l'), lambda i, j: (i * i + j) % 3)
    tiles(m, -W, -3, -2.45, 1.0, -.01, .5, ('tile_w', 'grey_l'))
    tiles(m, 3, W, -2.45, 1.0, -.01, .5, ('tile_w', 'grey_l'))
    for z in (3.35, 6.35, 9.4):  # walking lanes
        slab(m, -W + .3, W - .3, -.02, -.004, z, z + .12, 'sun')
    bands = [(0, 'navy'), (.5, 'grey_l'), (4.6, 'sky')]
    side = [(1 + i * 3.4, 3.9 + i * 3.4, 1.0, 5.8) for i in range(6)]
    with m.push((-W, 0, F), (0, 90, 0)):
        shop_window_wall(m, F + 2.45, H, side[:5], bands, 'white', bars=(1, 2))
        slab(m, 0, F + 2.45, .48, .54, -.02, .04, 'g_cyan', .01)
        slab(m, 0, F + 2.45, 6.3, 6.4, -.02, .06, 'g_pink', .02)
    with m.push((W, 0, -2.45), (0, -90, 0)):
        shop_window_wall(m, F + 2.45, H, [(a + 3, b + 3, c, d) for a, b, c, d in side[:5]], bands, 'white', bars=(1, 2))
        slab(m, 0, F + 2.45, .48, .54, -.02, .04, 'g_cyan', .01)
        slab(m, 0, F + 2.45, 6.3, 6.4, -.02, .06, 'g_pink', .02)
    with m.push((W, 0, F), (0, 180, 0)):
        shop_window_wall(m, 24, H, [(.8, 3.6, .9, 5.8), (4.1, 6.9, .9, 5.8), (7.4, 10.2, .9, 5.8), (10.5, 13.5, 0, 3.4), (13.8, 16.6, .9, 5.8), (17.1, 19.9, .9, 5.8), (20.4, 23.2, .9, 5.8)], bands, 'white', bars=(1, 2))
        slab(m, 10.35, 10.5, 0, 3.5, -.12, .06, 'g_cyan', .015)
        slab(m, 13.5, 13.65, 0, 3.5, -.12, .06, 'g_cyan', .015)
        slab(m, 10.35, 13.65, 3.4, 3.55, -.12, .06, 'g_cyan', .015)
    slab(m, -W, W, 0, H, -2.55, -2.46, 'navy')
    with m.push((0, 0, -2.45), (90, 0, 0)):
        for a, b in ((-W, -3), (3, W)):
            tiles(m, a, b, -1.8, -.88, 0, .23, ('tile_w', 'grey_l'))
    # A giant burger above the kitchen.
    with props.push((0, 4.1, -2.0), (0, 0, 0), (7.5, 7.5, 5)):
        burger(props)
    props.torus((0, 4.9, -2.3), 1.7, .05, 'g_yellow', (90, 0, 0), 40, 8)
    for s, t in ((1, 'NHANH'), (-1, 'NGON')):
        props.text(t, (s * 4.6, 5.1, -2.35), 1.15, 'g_pink' if s > 0 else 'g_cyan', .08)
        slab(props, s * 4.6 - 1.9, s * 4.6 + 1.9, 4.2, 4.27, -2.42, -2.34, 'g_yellow', .02)
    # Columns, plants and hanging lamps.
    for x in (-11.4, 11.4):
        for z in (4.6, 8.0, 11.4, 14.8):
            props.cyl((x, 0, z), .28, 7, 'white', bevel=.02, segs=18)
            props.torus((x, 2.6, z), .29, .035, 'g_cyan', segs=20, sides=6)
            pot_plant(props, (x * .955, 0, z + 1.6), 1.7, 'navy')
    for x in (-7.5, -2.5, 2.5, 7.5):
        for z in (4.5, 8.5, 12.5):
            props.tube([(x, H, z), (x, 5.6, z)], .012, 'steel_d', 6)
            props.torus((x, 5.5, z), .55, .05, 'g_white', segs=28, sides=8)
            props.torus((x, 5.58, z), .55, .04, 'steel', segs=28, sides=8)
    slab(top, -W, W, H, H + .08, -2.5, F, 'grey_l')
    for i in range(7):
        x = -9 + i * 3
        slab(top, x - .1, x + .1, H - .3, H, -2.5, F, 'white', .02)
    for z in (3, 7, 11, 15):
        slab(top, -W, W, H - .2, H, z - .08, z + .08, 'white', .02)
    # Outside: towers.
    rnd = random.Random(7)
    slab(out, -60, 60, -.3, -.1, F, 70, 'asphalt')
    slab(out, -60, -12.1, -.3, -.1, -20, F, 'concrete')
    slab(out, 12.1, 60, -.3, -.1, -20, F, 'concrete')
    for i in range(34):
        a = math.radians(-115 + i * 7)
        d = rnd.uniform(26, 48)
        x, z = math.sin(a) * d, math.cos(a) * d + 6
        w, h = rnd.uniform(4, 7), rnd.uniform(9, 30)
        c = ('blue', 'lilac', 'teal', 'navy', 'grey', 'steel_d', 'purple')[i % 7]
        with out.push((x, -.2, z), (0, math.degrees(a), 0)):
            out.box((0, h / 2, 0), (w, h, w), c, .1)
            for j in range(int(h / 1.6)):
                if rnd.random() < .85:
                    out.box((0, 1.2 + j * 1.6, -w / 2), (w * .82, .5, .06), 'g_yellow' if rnd.random() < .3 else 'glass', 0)
            if i % 3 == 0:
                out.cyl((0, h, 0), .08, 2.4, 'steel_d', segs=6)
                out.ball((0, h + 2.4, 0), .22, 'g_red', 8, 6)
    return [m, props, top, out]


@model('Rooms')
def shop_4():
    """Act four: a deck in space."""
    m, props, out = Mesh('Room'), Mesh('Props'), Mesh('Outside')
    tiles(m, -18, 18, -2.5, 36, -.01, 1.5, ('deck', 'deck_l', 'deck', 'deck'), lambda i, j: (i * 5 + j * 3) % 8 if (i * 5 + j * 3) % 8 < 2 else 0)
    slab(m, -18, 18, -.6, -.03, -2.5, 36, 'ink')
    for z in (3.2, 6.3, 9.3, 18.4, 21.6):
        slab(m, -17.6, 17.6, -.02, -.002, z, z + .07, 'g_cyan')
    for x in (-15.6, 15.6):
        slab(m, x, x + .07, -.02, -.002, 1.4, 35.5, 'g_purple')
    slab(m, -18, 18, 0, 3, -2.55, -2.46, 'plum')
    with m.push((0, 0, -2.45), (90, 0, 0)):
        for a, b in ((-18, -3), (3, 18)):
            tiles(m, a, b, -1.8, -.88, 0, .46, ('deck_l', 'deck'))
    slab(m, -18, 18, 2.95, 3.08, -2.6, -2.3, 'g_cyan', .03)
    # Railing with light on top.
    for i in range(25):
        for s in (-1, 1):
            slab(props, s * 17.6 - .05, s * 17.6 + .05, 0, 1.0, i * 1.5 - .05, i * 1.5 + .05, 'steel_d', .01)
        slab(props, -17.6 + i * 1.466 - .05, -17.6 + i * 1.466 + .05, 0, 1.0 if abs(-17.6 + i * 1.466) > 2.5 else .02, 35.4, 35.5, 'steel_d', .01)
    for s in (-1, 1):
        slab(props, s * 17.6 - .06, s * 17.6 + .06, 1.0, 1.08, -.1, 35.5, 'g_pink', .02)
        slab(props, min(s * 2.6, s * 17.6), max(s * 2.6, s * 17.6), 1.0, 1.08, 35.38, 35.52, 'g_pink', .02)
        for z in (6, 14, 22, 30):  # lamp posts
            props.tube([(s * 16.6, 0, z), (s * 16.6, 3.0, z), (s * 16.2, 3.5, z), (s * 15.5, 3.55, z)], .07, 'steel', 8)
            props.ball((s * 15.4, 3.45, z), (.3, .14, .3), 'g_white', 14, 8)
            with props.push((s * 16.4, 0, z + 3.6)):
                props.lathe([(0, 0), (.45, 0), (.55, .4), (.48, .4), (0, .34)], 'steel', segs=16)
                for k in range(6):
                    a = k * 1.05
                    props.ball((math.cos(a) * .2, .55 + .1 * (k % 3), math.sin(a) * .2), (.12, .28, .12), ('g_green', 'purple', 'hotpink')[k % 3], 10, 6, (math.sin(a) * 25, 0, -math.cos(a) * 25))
    # Giant burger satellite over the kitchen.
    with props.push((0, 4.2, -3.4), (12, 0, 0), (9, 9, 9)):
        burger(props)
    props.torus((0, 5.1, -3.4), 2.1, .09, 'g_yellow', (12, 0, 8), 44, 8)
    # Sky.
    rnd = random.Random(4)
    for i in range(420):
        a, b = rnd.uniform(0, 360), math.degrees(math.asin(rnd.uniform(-.25, 1)))
        p = Euler((math.radians(-b), math.radians(a), 0)).to_matrix() @ Vector((0, 0, 170))
        r = rnd.uniform(.12, .5) * (2 if i % 23 == 0 else 1)
        out.ball(tuple(p), r, ('g_white', 'g_white', 'g_white', 'g_yellow', 'g_cyan', 'g_pink')[i % 6], 5, 3)
    with out.push((-45, 25, 100), (20, 0, 15)):
        out.ball((0, 0, 0), 17.5, 'planet', 36, 22)
        for y, r, c in ((6, 16.55, 'planet_d'), (-2, 17.45, 'butter'), (-8, 15.7, 'planet_d')):
            out.torus((0, y, 0), r - .55, .75, c, segs=40, sides=8, scale=(1, 1.6, 1))
        out.lathe([(22, -.1), (30, -.1), (30, .1), (22, .1), (22, -.1)], 'sand', segs=64)
        out.lathe([(31, -.1), (33.5, -.1), (33.5, .1), (31, .1), (31, -.1)], 'lilac', segs=64)
    with out.push((60, 8, 120)):
        out.ball((0, 0, 0), 9, 'teal', 24, 14)
        for i in range(6):
            a = i * 1.1
            out.ball((math.cos(a) * 7, math.sin(a * 1.7) * 5, -5), (3, 2.2, 3), 'leaf', 12, 8)
    for i in range(26):
        a, d = rnd.uniform(0, TAU), rnd.uniform(28, 60)
        x, z = math.cos(a) * d, math.sin(a) * d + 16
        s = rnd.uniform(.5, 2.2)
        wave = lambda t, k, q=i: (1 + .16 * math.sin(t * 3 + q + k) + .1 * math.sin(t * 5 + q), 0)
        with out.push((x, rnd.uniform(-10, 16), z), (rnd.uniform(0, 360), rnd.uniform(0, 360), 0), s):
            out.lathe([(0, -1), (.6, -.8), (1, -.2), (.95, .4), (.5, .85), (0, 1)], 'grey' if i % 2 else 'lilac', segs=9, wave=wave)
    return [m, props, out]


@model('Rooms')
def wing():
    """The second griddle's bench, right of the first kitchen."""
    m = Mesh('Props')
    bench(m, 3.05, 6.95)
    slab(m, 3.2, 4.4, 2.0, 2.14, -2.38, -1.62, 'steel', .02)
    m.box((3.8, 2.32, -2.12), (.8, .4, .5), 'steel', .03, taper=.6)
    slab(m, 4.6, 6.8, 1.95, 1.99, -2.42, -2.15, 'wood', .01)
    for i in range(9):
        jar(m, (4.75 + i * .23, 1.99, -2.28), ('tomato', 'sun', 'leaf', 'choc', 'orange', 'pink', 'teal', 'red', 'purple')[i], 1.3)
    return m


@model('Rooms')
def far_wing():
    m = Mesh('Props')
    bench(m, 6.95, 11.85)
    counter(m, 5.0, 8.2)
    return m


@model('Rooms')
def left_wing():
    m = Mesh('Props')
    bench(m, -6.4, -3.4)
    slab(m, -6.05, -3.75, 2.1, 2.24, -2.4, -1.62, 'steel', .02)
    m.box((-4.9, 2.42, -2.12), (1.7, .4, .5), 'steel', .03, taper=.6)
    return m


@model('Rooms')
def balcony():
    m = Mesh('Room')
    slab(m, -10, 10, 3.0, 3.2, 13.9, 17.3, 'white', .03)
    slab(m, -10, 10, 3.02, 3.14, 13.86, 13.9, 'g_pink')
    tiles(m, -9.95, 9.95, 13.95, 17.25, 3.202, 1, ('grey_l', 'white'))
    for i in range(5):
        x = -9 + i * 4.5
        m.cyl((x, 0, 14.2), .15, 3, 'white', bevel=.02, segs=16)
        m.torus((x, 2.2, 14.2), .16, .025, 'g_cyan', segs=16, sides=6)
    # The rail is low enough to throw food over.
    for i in range(21):
        slab(m, -10 + i - .02, -10 + i + .02, 3.2, 3.62, 13.95, 13.99, 'steel')
    slab(m, -10, 10, 3.62, 3.67, 13.93, 14.01, 'red', .012)
    return m
