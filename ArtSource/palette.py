"""The one colour table of the game. Every model picks its colours here, so everything shares one material."""
GRID = 10          # cells per side of the texture
CELL = 16          # pixels per cell

# name: (hex colour, smoothness 0..1)
COLORS = {
    'cream': ('F6E7CB', .15), 'paper': ('FFF6E3', .1), 'butter': ('FFD56B', .2), 'sun': ('FFC233', .25), 'orange': ('F58A2C', .25),
    'tomato': ('EE4B33', .45), 'red': ('CE352D', .3), 'brick': ('A8412F', .15), 'wine': ('7A2231', .25), 'pink': ('FF9BB0', .25),
    'hotpink': ('FF4F8B', .3), 'blush': ('F9C6B6', .15), 'skin': ('F7CFA8', .2), 'teal': ('2FA79B', .3), 'mint': ('A7DFC5', .2),
    'leaf': ('6CC23C', .25), 'green': ('3C9A4C', .2), 'forest': ('2A5D46', .2), 'sky': ('8ED1F0', .3), 'blue': ('3F7FD0', .3),
    'navy': ('2A3A66', .3), 'ink': ('1E2233', .3), 'lilac': ('B79CEB', .25), 'purple': ('7A4FD0', .3), 'plum': ('4A2F73', .3),
    'wood_l': ('DDA56C', .2), 'wood': ('B87A48', .2), 'wood_d': ('83522F', .2), 'choc': ('4F3024', .25), 'bun': ('E9A145', .4),
    'bun_d': ('CB7E2D', .3), 'bun_l': ('F8CE85', .1), 'white': ('FFFFFF', .2), 'grey_l': ('D8DCE0', .3), 'grey': ('A5ADB5', .3),
    'steel': ('C3CBD2', .6), 'steel_d': ('7F8A94', .55), 'iron': ('3B4048', .45), 'black': ('17181C', .4), 'glass': ('BFE6EE', .8),
    'mark': ('8C8078', .2), 'sand': ('E8D3A6', .1), 'tile_w': ('F4F1E8', .5), 'tile_t': ('8CCFC4', .5), 'tile_k': ('3A3F4C', .5),
    'cheese': ('FFC72C', .4), 'lettuce': ('86D141', .3), 'lettuce_d': ('5DAE2E', .3), 'fry': ('FFD85E', .3), 'bacon': ('C2402F', .45),
    'bacon_f': ('F7C9A9', .4), 'jelly': ('8A4FD0', .7), 'cyan': ('6FE8FF', .5), 'concrete': ('B9C0C8', .15), 'asphalt': ('5C606B', .1),
    'deck': ('3A4470', .4), 'deck_l': ('55619A', .4), 'rubber': ('2B2D36', .15), 'gold': ('F5B92E', .7), 'terracotta': ('D9785A', .15),
    'alien': ('8BEA6B', .4), 'grass': ('8CC95A', .1), 'moon': ('E4E2DC', .1), 'planet': ('E89254', .1), 'planet_d': ('C9693E', .1),
}
# name: hex colour of light
GLOWS = {
    'g_green': '7CFF3A', 'g_cyan': '4DF0FF', 'g_pink': 'FF4FB8', 'g_yellow': 'FFE27A', 'g_white': 'FFF1D2', 'g_purple': 'A96BFF',
    'g_orange': 'FF8A2A', 'g_red': 'FF3B30', 'g_blue': '4D8BFF',
}
ORDER = list(COLORS) + list(GLOWS)
assert len(ORDER) <= GRID * GRID


def uv(name):
    index = ORDER.index(name)
    return ((index % GRID + .5) / GRID, (index // GRID + .5) / GRID)


def rgb(hex_color):
    return tuple(int(hex_color[i:i + 2], 16) / 255 for i in (0, 2, 4))


def cells():
    """Yields (index, colour, smoothness, light) for every used cell."""
    for index, name in enumerate(ORDER):
        if name in COLORS:
            yield index, rgb(COLORS[name][0]), COLORS[name][1], (0, 0, 0)
        else:
            yield index, rgb(GLOWS[name]), .2, rgb(GLOWS[name])


def linear(channel):
    return channel / 12.92 if channel <= .04045 else ((channel + .055) / 1.055) ** 2.4
