"""The great gates between the zones, each a landmark one can see from far off: a ruined castle over the dungeon, a water temple for the
lake, an exhibition hall for the market, a tunnel of living trees for the forest and a rose arch for home. Seen from the front; the
hero stands before the opening."""
from tudor import *
from leaves import LEAF, BARK, canopy, trunk, sprigs, boulder
from wilds import bloom
import kit

RUIN = ['14101c', '262230', '3a3546', '524c5e', '6f697a', '948d98', 'bdb4b4']
MARBLE = ['2c4058', '4c6a84', '7898aa', 'a4c0c8', 'cddedc', 'eaf2ea', 'ffffff']
GILT = ['3c200c', '6e3f12', 'a8691c', 'd89a30', 'f4c654', 'ffe894', 'fffbd8']
AQUA = ['0a2c44', '10506c', '1a7c96', '34a8b8', '6cd4d4', 'b0f2ea', 'f4fffc']
VEIL = ['160c2c', '2c1650', '4c2684', '7a40bc', 'aa70e4', 'dcb0fc', 'fbeeff']
WOOD = ['140a0a', '2c1610', '48281a', '6a4028', '8e5c38', 'b4824e', 'd8ae74']
LAWN = LEAF['green']
T = 0.0                     # where the moving parts are in their round, from 0 to 1


def turn(k=1, at=0.0): return math.sin(math.tau * (T * k + at))


def px_(x, y, col):
    x, y = round(x), round(y)
    if 0 <= x < kit.im.width and 0 <= y < kit.im.height: kit.im.putpixel((x, y), col if isinstance(col, tuple) else rgb(col))


def lum(col, f): return tuple(max(0, min(255, round(v * f))) for v in col[:3]) + (255,)


def blend(x, y, col, a):
    """A little light laid over what is already there."""
    x, y = round(x), round(y)
    if not (0 <= x < kit.im.width and 0 <= y < kit.im.height): return
    p = kit.im.getpixel((x, y))
    if p[3] < 200: return
    q = rgb(col); kit.im.putpixel((x, y), tuple(round(p[i] + (q[i] - p[i]) * a) for i in range(3)) + (255,))


def gleam(x, y, rx, ry, col, strong=.6, steps=5):
    """Light spreading over the stones round a lamp, in clean rings."""
    for j in range(int(y - ry), int(y + ry) + 1):
        for i in range(int(x - rx), int(x + rx) + 1):
            d_ = math.hypot((i - x) / rx, (j - y) / ry) + (_dither(i, j) - .5) * .12
            if d_ < 1: blend(i, j, col, strong * math.ceil((1 - d_) * steps) / steps)


def _dither(x, y): return ((0, 8, 2, 10), (12, 4, 14, 6), (3, 11, 1, 9), (15, 7, 13, 5))[int(y) % 4][int(x) % 4] / 16


# ---- stone
def jag(seed, step=6, tall=26, run=11):
    """How far a broken wall has come down at each place: whole stones are missing, never slivers."""
    return lambda i: step * round(noise(i // run + .5, seed, seed) * tall / step) if tall else 0


def masonry(x0, x1, y0, y1, ramp=RUIN, dim=0.0, seed=1, rows=7, top=None, clip=None):
    """A flat wall; top(i) tells how much of it is missing at its upper edge."""
    w, h = x1 - x0, y1 - y0; Face((x0, y0), (1, 0), (0, 1)).paint(w, h, rubble(ramp, w, h, dim, rows, seed), lambda a, e: (not top or e >= top(a)) and (not clip or clip(a, e)))
    if top:
        for i in range(int(w)): e = y0 + top(i + .5); e < y1 and (b(x0 + i, e, 1, 1, ramp[max(1, round(5 - dim))]), b(x0 + i, e + 1, 1, 1, ramp[max(1, round(4 - dim))]))


def round_tower(cx, g, r, y0, ramp=RUIN, seed=3, dim=0.0, top=None, flare=3, rows=7, hollow=0):
    """A round tower standing on g. With top it is broken off; hollow shows the dark far wall that still stands behind."""
    if hollow:
        inner = rubble(ramp, r * 3, g - y0 + hollow, 1.9 + dim, rows, seed + 7); back = jag(seed + 40, 6, 20, 8)
        for i in range(-r + 1, r):
            for y in range(int(y0 - hollow + back(i + r)), int(y0 + 34)): col = inner(i + r, y - y0 + hollow + 30); col and px_(cx + i, y, lum(col, .55 + .35 * (i + r) / (2 * r)))
    skin = rubble(ramp, r * 3.2, g - y0 + 10, dim, rows, seed)
    for y in range(int(y0), g):
        t = (y - y0) / (g - y0); w = r + flare * max(0, t - .72) / .28
        for i in range(-round(w), round(w) + 1):
            a = max(-1, min(1, i / w)); e = 4 * (1 - a * a) ** .5 * (1 if y < g - 6 else 0); u = (math.asin(a) / math.pi + .5) * r * 3.1
            if top and y < y0 + top(i + r): continue
            col = skin(min(r * 3.1, u), max(0, min(g - y0, y - y0 - e + 4)))
            if col: px_(cx + i, y, lum(col, 1.16 - .66 * ((a + 1) / 2) ** 1.5 - .10 * t))
    if top:
        for i in range(-r, r + 1): e = y0 + top(i + r); b(cx + i, e, 1, 1, ramp[5 if i < r * .2 else 4]); b(cx + i, e + 1, 1, 1, ramp[4 if i < r * .2 else 3])


def merlons(x0, x1, y, ramp=RUIN, seed=1, w=9, gap=6, h=9, lost=.3, dim=0.0):
    dice = random.Random(seed); x = x0
    while x + w <= x1:
        if dice.random() > lost: k = dice.choice((0, 0, 2)); masonry(x, x + w, y - h + k, y + 1, ramp, dim, seed + int(x), 5); b(x, y - h + k, w, 1, ramp[max(1, round(6 - dim))]); b(x + w - 1, y - h + k, 1, h - k, ramp[1])
        x += w + gap


def opening(cx, foot, w, h, inside, pointed=0.0):
    """A round or pointed opening filled by inside(u, v): u from -1 to 1, v from 0 at the crown to 1 at the sill."""
    r = w / 2
    for j in range(int(h)):
        y = foot - h + j; reach = 1.0
        if j < r * (1 + pointed): q = max(0, 1 - (j + .5) / (r * (1 + pointed))); reach = max(0, 1 - q * q) ** .5 if not pointed else max(0, 1 - q ** (1.55)) ** .8
        for i in range(-round(r * reach), round(r * reach) + 1): col = inside(i / r, j / h); col and px_(cx + i, y, col)


def ring(cx, foot, w, h, thick, ramp, seed=1, pointed=0.0, dim=0.0, block=7, lost=None):
    """The dressed stones round an opening."""
    r = w / 2; R_ = r * (1 + pointed)
    for y in range(int(foot - h - thick * 1.5), int(foot)):
        for x in range(int(cx - r - thick) - 1, int(cx + r + thick) + 2):
            j = y - (foot - h); i = x - cx; up = R_ - j
            if up > 0: edge = lambda k: (lambda q: (max(0, 1 - min(1, q) ** 2) ** .5 if not pointed else max(0, 1 - min(1, q) ** 1.55) ** .8) * (r + k))(up / (R_ + k))
            else: edge = lambda k: r + k
            if abs(i) > edge(thick) or (abs(i) <= edge(0) and up < R_): continue
            if up >= R_ + thick: continue
            along = (math.atan2(up, i) * (r + thick * .5) if up > 0 else (-up if i > 0 else up - 900)) / block; f = along - math.floor(along); n = noise(math.floor(along), 3, seed)
            if lost and n > lost: continue
            out = abs(i) > edge(thick - 1.4); px_(x, y, tone(ramp, .5 if f < .16 else 4.5 - dim - (i > 0) * .9 + (n - .5) * 1.8 + (.8 if out and i < 0 else -.9 if out else 0)))


# ---- growing things
def creeper(pts, w=5, cols=LAWN, dense=2.4, seed=1, blooms=None, stem='1c1410', shade_=0.0):
    """A climbing plant along a line of points: stems below, then many small leaves, the lit ones on top."""
    dice = random.Random(seed); marks = []
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        n = math.hypot(x1 - x0, y1 - y0); l([(x0, y0), (x1, y1)], stem, 2)
        for _ in range(int(n * dense * w / 5)):
            t = dice.random(); s = dice.gauss(0, w * .42); e = dice.gauss(0, w * .3); marks.append((dice.random() - (s + e) / w * .22 - shade_, x0 + (x1 - x0) * t + s, y0 + (y1 - y0) * t + e))
    for v, x, y in sorted(marks):
        k = max(0, min(6, int(.4 + v * 5.6))); b(x - 1, y + 1, 3, 1, cols[max(0, k - 2)]); b(x - 1, y, 3, 1, cols[k]); b(x, y - 1, 1, 1, cols[min(6, k + 1)])
    if blooms:
        for v, x, y in marks[::max(1, int(26 / max(1, w * .4)))]: co = dice.choice(blooms); b(x - 1, y, 3, 1, co); b(x, y - 1, 1, 3, co); b(x, y, 1, 1, 'fff2b0')


def hanging_vines(x0, x1, y, long, seed, cols=LAWN, step=5, blooms=None, w=2.6, shade_=.05):
    dice = random.Random(seed); x = x0
    while x < x1:
        n = dice.uniform(.35, 1) * (long(x) if callable(long) else long); y0 = y(x) if callable(y) else y; sway = dice.uniform(-2.5, 2.5)
        creeper([(x, y0), (x + sway * .6, y0 + n * .5), (x + sway, y0 + n)], w, cols, 2.6, dice.randrange(9999), blooms if dice.random() < .5 else None, shade_=shade_); x += dice.uniform(.6, 1.4) * step


def rubble_heap(x, g, w, n, seed, ramp=RUIN):
    dice = random.Random(seed)
    for _ in range(n): r = dice.uniform(3, 8); boulder(x + dice.uniform(-w, w), g - r * .5 + dice.uniform(-2, 2), r * 1.25, r * .8, dice.randrange(99), ramp)


def dead_tree(x, g, h, seed, ramp=BARK, lean=1):
    dice = random.Random(seed)
    def limb(x0, y0, a, n, w):
        if n < 5 or w < .8: return
        x1, y1 = x0 + math.cos(a) * n, y0 - math.sin(a) * n; l([(x0 + 1, y0), (x1 + 1, y1)], ramp[0], round(w) + 1); l([(x0, y0), (x1, y1)], ramp[2], max(1, round(w))); l([(x0 - w * .3, y0), (x1 - w * .3, y1)], ramp[3 if w > 2 else 2])
        for _ in range(2 + (dice.random() < .3)): limb(x1, y1, a + dice.uniform(-.8, .8), n * dice.uniform(.55, .8), w * .62)
    limb(x, g, math.pi / 2 + lean * .12, h * .36, h * .09)


def banner(x, y, w, h, col, trim='f4c654', sign=None, wave=0):
    """A hanging cloth with a swallow tail."""
    for j in range(h):
        s = round(1.4 * math.sin(j * .22 + wave)); cut = max(0, j - h + 7)
        for i in range(w):
            if abs(i - (w - 1) / 2) < cut * .8: continue
            k = .22 * math.cos((i + s) / w * 7 + wave) - .25 * i / w - .05; co = trim if i in (1, w - 2) or j in (2, 3) else col; px_(x + i + s, y + j, rgb(light(co, k) if k > 0 else dark(co, -k)))
    b(x - 2, y - 2, w + 4, 2, GILT[1]); b(x - 2, y - 2, w + 4, 1, GILT[4])
    if sign: icon(sign, x + w // 2, y + h // 2 - 2)


def torch(x, y, lit=('8c2010', 'd8481a', 'f88a28', 'ffd050', 'fff6c4'), kind='f', r=46):
    b(x - 1, y, 3, 11, WOOD[1]); b(x - 1, y, 1, 11, WOOD[4]); b(x - 3, y - 2, 7, 3, '1c1822'); b(x - 3, y - 2, 7, 1, '6a6474')
    for k, (rx, ry, e) in enumerate(((4, 7, 8), (3.4, 5.6, 7), (2.6, 4.4, 6), (1.8, 3, 5), (.8, 1.6, 4))): o(x + turn(1, k * .13 + x * .01) * k * .35, y - e + 1 - turn(2, x * .02) * (4 - k) * .3, rx, ry + turn(1, x * .017) * (1.4 - k * .25), lit[k])
    f = (T + x * .013) % 1; b(x + round(2 * math.sin(f * 7)), y - 13 - round(f * 9), 1, 2, lit[2 if f < .5 else 1]); f = (f + .5) % 1; b(x - 1 - round(math.sin(f * 6)), y - 12 - round(f * 8), 1, 1, lit[3 if f < .4 else 1]); lamp(x, y - 6, r, kind)


def plate(cx, y, word, face, rim=GILT, scale=1, letters='fff2c0'):
    """The name of the place in raised letters."""
    w = text_width(word, scale) + 12; h = 7 * scale + 8; x = round(cx - w / 2); b(x - 3, y - 2, w + 6, h + 4, '120c14'); b(x - 2, y - 1, w + 4, h + 2, rim[2]); b(x - 2, y - 1, w + 4, 1, rim[5]); b(x - 2, y - 1, 1, h + 2, rim[4]); b(x - 2, y + h, w + 4, 1, rim[1])
    b(x, y + 1, w, h - 2, face); b(x, y + 1, w, 1, dark(face, .5)); b(x, y + h - 2, w, 1, light(face, .15)); text(x + 6, y + 5, word, dark(face, .75), scale); text(x + 6, y + 4, word, letters, scale)
    for q in (x + 1, x + w - 3): b(q, y + h // 2 - 1, 2, 2, rim[4])


# ---- the five gates
def dungeon():
    W, H = 316, 252; begin(W, H); g = H - 10; m = 158; random.seed(71); shade(m, g + 1, 150, 8); d_ = lambda x: jag(x, 6, 30, 12)
    # the keep behind, long roofless, with the evening in its windows
    masonry(98, 214, 30, 170, RUIN, 1.5, 5, 7, lambda a: 8 + 5 * round(noise(a // 13, 2, 9) * 9) + (34 if a > 84 else 0) + (18 if a < 18 else 0))
    for x, y in ((112, 74), (136, 60), (170, 66)): opening(x, y + 24, 11, 24, lambda u, v: tone(VEIL, 1.4 + 2.2 * v - abs(u)), .5); ring(x, y + 24, 11, 24, 3, RUIN, x, .5, 1.2); lamp(x, y + 13, 24, 'v')
    # towers: the left one still wears the bones of its roof, the right one has fallen in half
    round_tower(52, g - 6, 30, 58, RUIN, 11, 0, lambda i: 6 * round(noise(i // 9, 4, 3) * 3), 4, 7, 12)
    for a, z in ((24, 40), (36, 46), (66, 57), (80, 63)): beam(a, 58, 52 + (z - 52) * .3, 12, 3, WOOD, .6)
    beam(29, 40, 74, 40, 3, WOOD, .3); beam(38, 26, 66, 27, 3, WOOD, .5)
    for i, (x, y, w) in enumerate(((26, 48, 18), (32, 38, 13), (38, 28, 10))): Face((x, y), (1, 0), (-.35, 1)).paint(w, 11, shingles(SHINGLE['slate'], w, 11, .7, 5, i), lambda a, e: noise(a / 3, e / 3, i) > .22)
    round_tower(262, g - 4, 33, 96, RUIN, 21, .35, lambda i: 6 * round((i * .62 + noise(i // 8, 1, 5) * 16) / 6), 4, 7, 16)
    # walls between them, and the gatehouse
    masonry(76, 118, 122, g, RUIN, .5, 31, 7, d_(31)); masonry(200, 236, 136, g, RUIN, .9, 32, 7, d_(37)); masonry(6, 28, 176, g, RUIN, .4, 33, 7, lambda a: 40 - a * 1.6 + 6 * round(noise(a // 6, 1, 3) * 3)); masonry(290, 312, 190, g, RUIN, 1, 34, 7, lambda a: a * 1.5)
    merlons(80, 118, 138, RUIN, 3, lost=.5, dim=.4)
    masonry(108, 208, 98, g, RUIN, 0, 41, 8, lambda a: max(0, 24 - 6 * round((50 - abs(a - 50)) / 6)) + (6 * round(noise(a // 11, 7, 2) * 2)))
    for x0 in (106, 194): masonry(x0, x0 + 16, 112, g, RUIN, -.4 if x0 < 150 else .7, x0, 8); b(x0 - 1, 110, 18, 4, RUIN[1]); b(x0 - 1, 110, 18, 2, RUIN[5 if x0 < 150 else 4]); b(x0 - 2, g - 12, 20, 12, RUIN[1]); masonry(x0 - 2, x0 + 18, g - 11, g, RUIN, 0, x0 + 1, 6)
    # the mouth: stairs go down into a violet dark
    def depth(u, v):
        step = int((v - .56) * 22) if v > .56 else -1
        if step >= 0: f = (v - .56) * 22 - step; lit = .7 + step * .34 - abs(u) * .8; return tone(RUIN, lit + (1.3 if f < .3 else 0)) if abs(u) < .40 + .62 * (v - .56) / .44 else tone(RUIN, .5 + step * .12)
        q = math.hypot(u * 1.1, (v - .52) * 1.7); return tone(VEIL, max(0, 3.7 - q * 5.2 + (noise(u * 5 + 3 + turn(1), v * 9 + 3 + turn(1, .25), 3) - .5) * 1.9 + turn(1, .1) * .15))
    opening(m, g - 1, 58, 84, depth, .55); ring(m, g - 1, 58, 84, 9, RUIN, 5, .55, -.4, 9); ring(m, g - 1, 58, 84, 3, RUIN, 6, .55, 1.6, 9); lamp(m, g - 44, 64, 'v')
    for x in range(m - 24, m + 25, 8): n = 26 + 5 * round(noise(x, 1, 2) * 3) - abs(x - m) // 5; b(x, g - 78 + abs(x - m) // 2, 3, n, '100c14'); b(x, g - 78 + abs(x - m) // 2, 1, n, '6a4a3c'); poly([(x, g - 79 + abs(x - m) // 2 + n), (x + 2, g - 79 + abs(x - m) // 2 + n), (x + 1, g - 73 + abs(x - m) // 2 + n)], '3a2a28')      # a rusted portcullis, half up
    for y in (g - 62, g - 50): b(m - 25, y, 51, 2, '100c14'); b(m - 25, y, 51, 1, '5a4036')
    # a horned skull over the door, and the name
    y = 112; o(m, y, 11, 10, '1a1420'); o(m, y - .5, 10, 9, 'b8ab98'); o(m - 2, y - 2, 7, 6, 'e8dcc4'); b(m - 6, y + 5, 13, 7, '1a1420'); b(m - 5, y + 5, 11, 6, 'c8baa4'); [b(m + i, y + 7, 1, 4, '3a2c34') for i in (-3, 0, 3)]; o(m - 4, y + 1, 2.6, 3, '1a0c28'); o(m + 4, y + 1, 2.6, 3, '1a0c28'); b(m - 5, y + 1, 2, 2, 'c060ff'); b(m + 4, y + 1, 2, 2, 'c060ff'); b(m, y + 4, 1, 2, '3a2c34'); lamp(m, y, 20, 'v')
    for s in (-1, 1): l([(m + s * 9, y - 5), (m + s * 17, y - 8), (m + s * 21, y - 17)], '1a1420', 5); l([(m + s * 9, y - 5), (m + s * 17, y - 8), (m + s * 21, y - 17)], 'd0bc94' if s < 0 else 'a08c70', 3)
    for x in (114, 201): gleam(x, g - 66, 34, 38, 'ff9a3c', .42); torch(x, g - 62)
    for x, y in ((44, 96), (56, 134), (258, 158)): b(x - 1, y - 1, 7, 20, RUIN[0]); b(x, y, 5, 18, '3c1a5c'); b(x + 1, y + 2, 3, 14, 'a860e0'); b(x + 1, y + 4, 2, 7, 'ecc4ff'); lamp(x + 2, y + 9, 22, 'v')
    # everything is overgrown
    dead_tree(292, g - 4, 92, 6, lean=-1); dead_tree(18, g - 3, 74, 9)
    hanging_vines(26, 80, lambda x: 62 + 4 * math.sin(x), lambda x: 60 + 50 * noise(x / 9, 1, 4), 3, step=6); hanging_vines(232, 292, lambda x: 100 + (x - 229) * .62, 70, 5, LEAF['deep'], 6); hanging_vines(110, 206, lambda x: 98 + abs(x - m) * .5, lambda x: 12 + abs(x - m) * 1.1, 7, step=6); hanging_vines(78, 116, 130, 60, 9, LEAF['deep'], 5)
    creeper([(30, g), (34, 190), (28, 150), (40, 110), (36, 74)], 9, seed=3); creeper([(290, g), (282, 196), (290, 160), (276, 128)], 9, LEAF['deep'], seed=4); creeper([(100, g), (105, 204), (98, 160), (103, 124), (122, 102)], 8, seed=5); creeper([(216, g), (211, 200), (219, 156), (211, 118)], 8, LEAF['deep'], seed=6); creeper([(80, g), (96, 206), (90, 170)], 8, seed=8)
    creeper([(124, 78), (134, 50), (128, 34)], 6, LEAF['deep'], seed=12, shade_=.2)
    rubble_heap(84, g, 20, 7, 1); rubble_heap(238, g, 24, 9, 2); rubble_heap(16, g - 1, 12, 5, 3); rubble_heap(300, g - 1, 12, 5, 4)
    for x in (70, 100, 216, 252): bush(x, g + 1, 7)
    sprigs(60, g + 2, 54, 60); sprigs(256, g + 2, 54, 60); plate(m, g - 101, 'DUNGEON', '241634', RUIN, letters='e8c8ff')
    keep('gate_dungeon', m, g)


def forest():
    W, H = 268, 236; begin(W, H); g = H - 10; m = 134; random.seed(23); shade(m, g + 1, 118, 8)
    OLD = ['120b0c', '281611', '43281a', '624027', '855b38', 'ac8050', 'd2ae78']; MOSS = LEAF['green']
    # crowns behind
    canopy([(40, 66, 34), (228, 66, 34), (74, 40, 32), (194, 40, 32), (134, 32, 34), (16, 98, 20), (252, 98, 20)], LEAF['deep'], None, .8)
    for y in range(60, g): w = 58 - 20 * max(0, (100 - y) / 40) ** 2; [px_(m + i, y, tone(LEAF['deep'], 1.2 - abs(i) / w * .5 + (noise(i / 3, y / 2.4, 9) - .5) * 1.7)) for i in range(-round(w), round(w) + 1)]
    canopy([(m - 46, 96, 18), (m + 46, 96, 18), (m - 24, 78, 19), (m + 24, 78, 19), (m, 72, 19)], LEAF['deep'], None, .8)
    # the tunnel itself: rings of branches and leaves, each deeper one smaller and further into the glow
    def inside(u, v):
        q = math.hypot(u * .95, (v - .60) * 1.25); path_ = v > .70 and abs(u) < .16 + (v - .70) * 2.0
        if path_: return tone(['3a2a1c', '5c4228', '80603a', 'a88450', 'd0b070', 'f0dc9c', 'fff8d0'], 5.2 - (v - .7) * 10 - abs(u) * 1.2 + (noise(u * 14, v * 40, 3) - .5) * 1.8)
        return tone(['0a1c1a', '123426', '1f5634', '3f8a40', '84c04e', 'd8ec7c', 'fffde0'], 6.3 - q * 8.4 + (noise(u * 6 + 3 + turn(1) * .7, v * 7 + 3 + turn(1, .25) * .7, 5) - .5) * 1.2 + turn(1) * .22)
    opening(m, g, 96, 132, inside, .12)
    for k, (w, h, dim) in enumerate(((44, 76, 1.2), (58, 94, 1.9), (76, 112, 2.6))):
        foot = g - 18 + k * 6; r = w / 2
        for side in (-1, 1):
            pts = [(m + side * (r + 1 + 2 * math.sin(t * 2.2 + k)), foot - t * 12) for t in range(int((h - r) / 12) + 1)] + [(m + side * r * math.cos(a * .26), foot - h + r - r * math.sin(a * .26)) for a in range(1, 7)]
            for (x0, y0), (x1, y1) in zip(pts, pts[1:]): beam(x0, y0, x1, y1, 4 + k, OLD, dim)
            creeper(pts, 7 + k * 2, MOSS, 1.5, 40 + k * 2 + side, shade_=.42 - k * .10, stem='0a1410')
    lamp(m, g - 62, 74, 'g')
    # two old trees grown into one another
    def bole(side):
        for y in range(38, g):
            t = (y - 38) / (g - 38); c0 = m + side * (62 - 34 * max(0, 1 - t * 1.75) ** 1.6 + 5 * math.sin(t * 5.4)); w = 15 + 13 * max(0, t - .72) ** 1.1 * 3.2 + 3 * math.sin(t * 9 + side)
            for i in range(-round(w), round(w) + 1):
                a = i / w; tw = noise((a * 3.2 + t * 5.6 * side) * 1.9, t * 7, 8 + side); k = 4.5 - (a + 1) * 1.75 + (tw - .5) * 5.2 - (1 if tw < .30 else 0) + (.4 if side < 0 else -.5)
                moss_ = noise(a * 5 + 9, t * 34, 21 + side) + .16 * (noise(i / 1.6, y / 1.6, 5) - .5) > .70 + a * .16; px_(c0 + i, y, tone(MOSS, max(.4, min(4.4, k - .3 + (noise(i / 1.3, y / 1.3, 7) - .5) * 1.6))) if moss_ else tone(OLD, max(.4, k)))
    bole(1); bole(-1)
    for s in (-1, 1):                                              # roots
        for q, (n, w) in enumerate(((26, 9), (40, 7), (-22, 7))): x = m + s * 62; beam(x + s * (6 if n > 0 else -6), g - 16, x + s * n, g - 1, w, OLD, .5 if s > 0 else 0); beam(x + s * n, g - 2, x + s * (n + (8 if n > 0 else -6)), g + 2, w - 3, OLD, .8)
    # boughs across, plaited
    for y0, y1, lift, dim in ((66, 60, 26, .5), (56, 66, 20, 0), (72, 76, 34, 1)):
        pts = [(m - 58 + i * 11.6, y0 + (y1 - y0) * i / 10 - lift * math.sin(i / 10 * math.pi) + 3 * math.sin(i * 1.9 + lift)) for i in range(11)]
        for p, q in zip(pts, pts[1:]): beam(*p, *q, 8, OLD, dim)
    canopy([(66, 34, 24), (98, 22, 22), (134, 17, 22), (170, 22, 22), (202, 34, 24), (44, 56, 20), (224, 56, 20), (26, 82, 17), (242, 82, 17)], LEAF['green'], ('ffd8ec', 'ff9cc4', 'fff4d0'), .85)
    canopy([(12, 122, 13), (256, 122, 13), (30, 108, 14), (238, 108, 14)], LEAF['lime'], None, .8)
    # curtains of vine, short in the middle so that the way stays open
    hanging_vines(34, 234, lambda x: 50 + 18 * abs((x - m) / 100) ** 1.6, lambda x: 16 + 78 * min(1, abs(x - m) / 84) ** 1.7, 13, LEAF['green'], 5, ('ff9cc4', 'ffd8ec', 'c8a0ff'), 3)
    hanging_vines(60, 208, 60, lambda x: 12 + 44 * min(1, abs(x - m) / 60) ** 2, 17, LEAF['lime'], 9, ('fff4d0', 'ffb0d0'), 2.4)
    for s, sd in ((-1, 3), (1, 5)): creeper([(m + s * 74, g), (m + s * 60, 180), (m + s * 72, 140), (m + s * 56, 100), (m + s * 60, 70)], 8, seed=sd, blooms=('ff9cc4', 'ffffff'), shade_=.1 if s > 0 else 0)
    # stones with old signs that still shine, toadstools and lights
    for x, h, s in ((30, 46, 1), (238, 42, -1)):
        for y in range(g - h, g + 1):
            t = (y - g + h) / h; w = 9 + 3 * t - (3 if t < .08 else 0); n = round(1.5 * (1 - t) * s)
            for i in range(-round(w), round(w) + 1): px_(x + i + n, y, tone(ROCK, 4.9 - (i / w + 1) * 1.6 + (noise(i / 4, y / 5, x) - .5) * 1.8)) if noise(i / 5, y / 6, x + 3) < .74 or t > .5 else px_(x + i + n, y, tone(MOSS, 4 - (i / w + 1)))
        for k, mark_ in enumerate(('101 010 101', '010 111 010', '111 001 111')):
            for j, row in enumerate(mark_.split()): [b(x - 3 + q * 2, g - h + 10 + k * 10 + j * 2, 2, 2, 'a8ffd0') for q, v in enumerate(row) if v == '1']
        gleam(x, g - h + 20, 13, 20, '5cf0b0', .35, 4); lamp(x, g - h + 22, 30, 'g')
    for x, y, r, co in ((64, g + 1, 5, '58d8c8'), (74, g + 3, 3, '58d8c8'), (196, g + 2, 5, 'e05a7c'), (207, g + 1, 3, 'e05a7c'), (48, g + 3, 3, 'e05a7c'), (222, g + 3, 4, '58d8c8')):
        b(x - 1, y - r, 3, r + 1, 'f4ead0'); o(x, y - r - 1, r, r * .7, dark(co, .4)); o(x - .5, y - r - 1.6, r - 1, r * .6, co); b(x - 2, y - r - 2, 2, 1, light(co, .7)); r > 4 and lamp(x, y - r, 14, 'g')
    for x, k in ((20, 'fern'), (92, 'fern'), (176, 'fern'), (250, 'fern')):
        for i in range(-4, 5): l([(x, g + 1), (x + i * 2, g - 7 + abs(i)), (x + i * 3.4, g - 6 + abs(i) * 1.6)], MOSS[3 + (i < 1) + (i % 2)])
    sprigs(44, g + 2, 40, 44); sprigs(224, g + 2, 40, 44)
    for i, (x, y) in enumerate(((m - 22, g - 46), (m + 18, g - 60), (m - 6, g - 88), (m + 30, g - 30), (m - 36, g - 78), (m + 40, g - 92), (30, g - 66), (240, g - 62))):      # fireflies
        a = i / 8; f = max(0, .5 + .6 * turn(1, a)); x += 3 * turn(1, a + .2); y += 3 * turn(1, a + .45); f > .2 and (blend(x - 1, y, 'c8ff70', f * .6), blend(x + 1, y, 'c8ff70', f * .6), blend(x, y - 1, 'c8ff70', f * .6), blend(x, y + 1, 'c8ff70', f * .6), blend(x, y, 'fffff0', min(1, f * 1.2)))
    plate(m, 66, 'FOREST', '1c3a26', WOOD, letters='e8ffb8')
    keep('gate_forest', m, g)


def lake():
    W, H = 264, 226; begin(W, H); g = H - 12; m = 132; random.seed(37); shade(m, g + 1, 122, 8); TILE = ['0c2238', '15405c', '1f647e', '3090a0', '58bcbc', '98e4d8', 'e4fff4']
    def dome(cx, y, r, h):
        cover = shingles(TILE, r * 3, h, 0, 5, int(cx))
        for j in range(h):
            t = j / (h - 1); w = r * math.sin(min(1, t * .98 + .06) * math.pi / 2) ** .8 + (2 if t > .92 else 0)
            for i in range(-round(w), round(w) + 1): a = i / max(1, w); col = cover((math.asin(max(-1, min(1, a))) / math.pi + .5) * r * 3 % (r * 3 - 1), j); col and px_(cx + i, y - h + j + round(2.4 * (1 - a * a)), lum(col, 1.22 - .62 * (a + 1) / 2))
        for k in range(-1, 2): [px_(cx + k * r * .55 * math.sin(min(1, j / h) * math.pi / 2), y - h + j + 2, tone(GILT, 4 - k)) for j in range(3, h)]
        b(cx - r - 2, y, r * 2 + 5, 4, GILT[1]); b(cx - r - 2, y, r * 2 + 5, 2, GILT[4]); b(cx - r - 2, y, r + 2, 1, GILT[6]); b(cx, y - h - 9, 1, 10, GILT[3]); o(cx, y - h - 3, 2.6, 2.6, GILT[3]); o(cx - .6, y - h - 3.6, 1.4, 1.4, GILT[6]); o(cx, y - h - 10, 2, 2, 'e8fbff'); lamp(cx, y - h - 10, 14, 'c')
    def column(x, y0, y1, r, dim=0.0):
        for y in range(y0, y1):
            for i in range(-r, r + 1): flute = math.cos(i / r * 8.5); px_(x + i, y, tone(MARBLE, 4.7 - dim - (i / r + 1) * 1.35 + flute * .6))
        for y, w in ((y0 - 5, r + 4), (y0 - 2, r + 2), (y1 - 2, r + 2), (y1 + 1, r + 4)): b(x - w, y, w * 2 + 1, 3, MARBLE[1]); b(x - w, y, w * 2 + 1, 2, MARBLE[4]); b(x - w, y, w + 2, 1, MARBLE[6])
        b(x - r - 2, y0 + 1, r * 2 + 5, 1, GILT[4])
    # side wings with their own falls
    for s in (-1, 1):
        x = m + s * 88; masonry(x - 24, x + 24, 104, g, MARBLE, .5 + (s > 0) * .5, 50 + s, 8); opening(x, g - 20, 26, 62, lambda u, v: tone(AQUA, 3.5 + 1.3 * math.sin(u * 13 + math.sin(v * 7) * .6) + .9 * math.sin(v * 25 + u * 9 - math.tau * T) - v * .4 + (1.8 if v > .92 else 0)), 0); ring(x, g - 20, 26, 62, 5, MARBLE, 7, 0, (s > 0) * .5)
        b(x - 27, 100, 55, 6, MARBLE[1]); b(x - 27, 100, 55, 4, MARBLE[4]); b(x - 27, 100, 55, 1, MARBLE[6]); b(x - 27, 104, 55, 1, GILT[4]); dome(x, 98, 21, 27)
        lamp(x, g - 46, 34, 'c')
    # the great arch
    masonry(m - 62, m + 62, 66, g, MARBLE, 0, 61, 9, None, lambda a, e: e > 30 - 30 * (1 - ((a - 62) / 62) ** 2) ** .5)
    def water(u, v):
        if v < .50: return tone(['4c8cc0', '7cb8d8', 'b0dcdc', 'f0e8c0', 'ffd894', 'ffb878', 'ff9c74'], v * 9.6 + (noise(u * 4, v * 16, 3) - .5) * 1.3)
        q = (v - .5) / .5; lane = max(0, 1 - abs(u + .06 * math.sin(v * 60 + math.tau * T)) / (.10 + q * .20)); return tone(AQUA, 4.4 - q * 3.2 + lane * 2.6 + (1.2 if math.sin(v * 95 + u * 5 + math.sin(u * 9 + math.tau * T) * 2 - math.tau * T) > .80 else 0))
    opening(m, g, 70, 116, water, 0)
    for i in range(-35, 36):                                       # far hills over the water
        for k, co in ((0, '3c6c8c'), (1, '28506c')): h = 7 + 6 * math.sin(i * .13 + k * 2) + 3 * math.sin(i * .31 + k) - k * 3; [px_(m + i, g - 58 - j, rgb(co)) for j in range(max(0, round(h)))]
    o(m - 4, g - 74, 6, 6, 'fff4c0'); o(m - 4, g - 74, 4, 4, 'fffdf0')
    for r, x, up in ((5, m + 14, turn(1)), (4, m - 20, turn(1, .4))):
        g += round(up * .8); b(x - r, g - 42 + r, r * 2, 2, '1c3850'); poly([(x, g - 56 + r), (x, g - 43 + r), (x + r + 2, g - 43 + r)], 'fff6e0'); poly([(x - 1, g - 53 + r), (x - 1, g - 43 + r), (x - r, g - 43 + r)], 'e8c8a8'); g -= round(up * .8)
    ring(m, g, 70, 116, 11, MARBLE, 9, 0, -.3, 9); ring(m, g, 70, 116, 3, GILT, 4, 0, .6, 40); lamp(m, g - 60, 70, 'c')
    for s in (-1, 1): column(m + s * 54, 92, g - 8, 7, .0 if s < 0 else .7)
    b(m - 68, 84, 137, 7, MARBLE[1]); b(m - 68, 84, 137, 5, MARBLE[4]); b(m - 68, 84, 137, 1, MARBLE[6]); b(m - 68, 89, 137, 1, GILT[4])
    [b(m - 64 + i * 8, 91, 4, 3, MARBLE[2 if i < 9 else 1]) for i in range(17) if abs(i - 8) > 3]
    # shell and pearl
    for k in range(-5, 6):
        a = math.radians(90 + k * 15.5); x, y = m + math.cos(a) * 25, 72 - math.sin(a) * 27; l([(m, 78), (x, y)], '7a3c50', 8)
    for k in range(-5, 6):
        a = math.radians(90 + k * 15.5); x, y = m + math.cos(a) * 25, 72 - math.sin(a) * 27; co = mix('ffd8c8', 'd87c8c', (k + 5) / 12); l([(m, 78), (x, y)], co, 5); l([(m - 1, 78), (x - 1, y)], light(co, .55)); o(x, y, 3, 3, co); o(x - 1, y - 1, 1.6, 1.6, 'fff6ea')
    o(m, 74, 8, 8, '5c7c94'); o(m, 74, 7, 7, 'c8e4ec'); o(m - 1.4, 72.4, 4.6, 4.6, 'f0fbff'); o(m - 2.6, 71, 1.8, 1.8, 'ffffff'); lamp(m, 74, 42, 'c')
    # leaping fish of gilded stone pour water into the basins
    for s in (-1, 1):
        x = m + s * 88; y = g - 74
        def bend(a): return x + s * (-15 + 28 * a), y - 15 * math.sin(a * 2.7) + 3
        for a_ in (0, .02): px, py = bend(0); poly([(px + s * 3, py - 2), (px - s * 8, py - 10), (px - s * 5, py - 1), (px - s * 10, py + 6), (px + s * 2, py + 3)], GILT[1 if a_ == 0 else 4])
        poly([(x - s * 6, y - 14), (x + s * 1, y - 24), (x + s * 9, y - 13)], GILT[1]); poly([(x - s * 4, y - 14), (x + s * 1, y - 22), (x + s * 7, y - 13)], GILT[4]); [l([(x + s * (q - 2), y - 14), (x + s * (q * .4 + 1), y - 20)], GILT[2]) for q in (0, 4)]
        for Y in range(round(y - 26), round(y + 14)):
            for X in range(round(x - 24), round(x + 25)):
                e, a = min(((X - bend(k / 30)[0]) ** 2 + (Y - bend(k / 30)[1]) ** 2, k / 30) for k in range(31)); r = 1.8 + 6.4 * math.sin(min(1, a * .95 + .06) * math.pi) ** .75; e = e ** .5
                if e > r + 1: continue
                px, py = bend(a); u, v = (X - px) / r, (Y - py) / r
                if e > r: px_(X, Y, rgb(GILT[0])); continue
                scale = math.sin(a * 62) * math.sin((v * 2.2 + (round(a * 10) % 2) * .5) * math.pi) if a < .74 else 0; px_(X, Y, tone(GILT, 4.0 - v * 1.7 - u * .4 + scale * .8 - (1.6 if abs(a - .76) < .02 else 0)))
        px, py = bend(.88); o(px, py - 2, 1.8, 1.8, 'fff8e0'); b(px + (s > 0) * .9, py - 2, 1, 2, '1a1028')
        for j in range(44): w = 1.5 + j * .06; q = x + s * (14 + 3 * min(1, j / 14)); [px_(q + i, y + 3 + j, tone(AQUA, 5.2 - abs(i) * .7 + math.sin(j * .71 + i - math.tau * T) * 1.0)) for i in range(-round(w), round(w) + 1)]
        by = g - 14; o(x, by + 8, 34, 10, MARBLE[1]); o(x, by + 6, 34, 10, MARBLE[3]); o(x - 2, by + 5, 32, 9, MARBLE[5]); o(x, by + 4, 28, 7, AQUA[1]); o(x, by + 5, 26, 6, AQUA[2])
        for _ in range(16): b(x + R(-22, 18), by + R(0, 8), R(3, 7), 1, pick(AQUA[4:]))
        o(x + s * 15, by + 2, 7 + turn(1), 2.8, AQUA[5]); o(x + s * 15, by + 1, 4.4 + turn(1, .5), 2, 'ffffff'); f = T; [px_(x + s * 15 + (10 + f * 9) * math.cos(q / 9), by + 4 + (3 + f * 2) * math.sin(q / 9), rgb(AQUA[5])) for q in range(56) if f < .85 and q % 3 and -24 < (10 + f * 9) * math.cos(q / 9) + s * 15 < 24]
        for q, co in ((-16, 'ff9cc0'), (4, 'fff0f8')): o(x + s * q, by + 6, 6, 2.4, '2f6a48'); o(x + s * q - 1, by + 5.4, 4.6, 1.6, '66b060'); o(x + s * q, by + 3, 2.6, 2.2, co); b(x + s * q, by + 2, 1, 1, 'ffe080')
    steps(m, g - 4, 74, 3, 3)
    creeper([(m - 114, g), (m - 112, 170), (m - 108, 130), (m - 100, 108)], 6, LEAF['deep'], seed=2, blooms=('ffffff', 'a8d8ff')); creeper([(m + 114, g), (m + 110, 160), (m + 112, 118)], 6, LEAF['deep'], seed=5, blooms=('ffffff', 'a8d8ff'), shade_=.15); creeper([(m - 60, 92), (m - 30, 98 - 8), (m - 24, 84)], 4, LEAF['green'], seed=8, blooms=('ffffff',))
    for x in (8, 18, W - 10, W - 20): [l([(x + i * 2, g + 3), (x + i * 3 + R(-1, 1), g - R(12, 28))], pick(['2f6a48', '4f9a50', '86c060'])) for i in range(-3, 4)]; b(x, g - 30, 3, 9, '7a4a2c'); b(x, g - 30, 1, 9, 'b07848')
    sprigs(m - 96, g + 4, 34, 26, LEAF['deep']); sprigs(m + 96, g + 4, 34, 26, LEAF['deep']); plate(m, 93, 'LAKE', '0e3c5c', GILT, letters='e4fffa')
    keep('gate_lake', m, g)


def market():
    W, H = 292, 232; begin(W, H); g = H - 12; m = 146; random.seed(53); shade(m, g + 1, 136, 8); BRICK = ['2c0f0e', '5a221a', '7e3524', '9c4c32', 'b86a48', 'd29068', 'e8b890']
    def wares(x, y, w, n, seed):
        dice = random.Random(seed)
        for i in range(n):
            q = x + (i + .5) * w / n; co = dice.choice(['e2574c', 'f4b43c', '5aa86a', '4a86c8', 'b06ac0', 'f08a4a', 'e8dcc0']); k = dice.randrange(4)
            if k == 0: o(q, y - 3, 3.4, 3.4, dark(co, .45)); o(q - .4, y - 3.4, 2.4, 2.4, co); b(q - 1, y - 5, 1, 1, 'ffffff')
            elif k == 1: b(q - 3, y - 8, 6, 8, dark(co, .45)); b(q - 2, y - 8, 4, 7, co); b(q - 1, y - 11, 2, 3, light(co, .4)); b(q - 2, y - 7, 1, 4, light(co, .6))
            elif k == 2: b(q - 4, y - 5, 8, 5, dark(co, .5)); b(q - 3, y - 5, 6, 4, co); b(q - 3, y - 5, 6, 1, light(co, .5)); b(q, y - 5, 1, 4, GILT[4])
            else: b(q - 3, y - 6, 7, 6, WOOD[1]); b(q - 2, y - 5, 5, 4, WOOD[4]); [o(q - 2 + z * 2, y - 6, 1.6, 1.6, co) for z in range(3)]
    # two show towers with copper caps
    for s in (-1, 1):
        x = m + s * 104; dim = .1 if s < 0 else .8; masonry(x - 27, x + 27, 78, g, BRICK, dim, 80 + s, 4)
        for q in (x - 27, x + 21): masonry(q, q + 6, 78, g, ROCK, dim, q, 7)
        b(x - 30, g - 9, 60, 9, ROCK[0]); masonry(x - 29, x + 29, g - 8, g, ROCK, dim, 3, 5)
        for y in (74, 134): b(x - 31, y, 62, 6, WOOD[0]); b(x - 31, y, 62, 4, GILT[3]); b(x - 31, y, 62, 1, GILT[6]); [b(q, y + 4, 3, 3, GILT[1]) for q in range(int(x) - 28, int(x) + 28, 7)]
        opening(x, 126, 28, 40, lambda u, v: tone(GLOW, 4.6 - abs(u) * 1.6 - abs(v - .5) * 2.2 - (2 if abs(u) < .05 or abs(v - .45) < .02 or (abs(u) > .45 and abs(u) < .53) else 0)), 0); ring(x, 126, 28, 40, 4, ROCK, 5, 0, dim); lamp(x, 106, 44)
        b(x - 22, 150, 45, 34, WOOD[0]); b(x - 21, 151, 43, 32, '3c1c14'); leaded(x - 21, 151, 43, 32, True, mesh=0); [b(x - 21, y, 43, 2, WOOD[4]) for y in (166, 182)]; wares(x - 20, 166, 42, 6, 5 + s); wares(x - 20, 182, 42, 6, 9 + s); lamp(x, 166, 40)
        canopy_(x - 27, 143, 54, 'c8383c' if s < 0 else '2c7c94', out=12); b(x - 25, 187, 51, 5, WOOD[0]); b(x - 25, 186, 51, 4, WOOD[4]); b(x - 25, 186, 51, 1, WOOD[6])
        barrel(x - 14, g + 2, 'd8483c'); crate(x + 3, g + 3, 18, 12, ['f4b43c', 'e2574c', '7cb850'])
        cover = shingles(SHINGLE['teal'], 130, 46, .1 + dim * .5, 5, 9 + s)                                                          # a steep cap with a little lantern room
        for j in range(46):
            w = 5 + 28 * (j / 45) ** 1.5
            for i in range(-round(w), round(w) + 1): a = i / w; col = cover((a * .5 + .5) * 128, j); col and px_(x + i, 30 + j + round(3 * (1 - a * a) * j / 45), lum(col, 1.18 - .5 * (a + 1) / 2 - .25 * (s > 0)))
        b(x - 7, 20, 14, 12, WOOD[0]); b(x - 5, 21, 10, 10, 'ffcf5c'); b(x - 1, 21, 2, 10, WOOD[2]); b(x - 3, 22, 2, 7, 'fff8d0'); poly([(x - 9, 20), (x, 8), (x + 9, 20)], SHINGLE['teal'][1]); poly([(x - 7, 19), (x, 10), (x + 1, 19)], SHINGLE['teal'][4]); lamp(x, 26, 34); b(x, 0, 1, 10, GILT[4]); [b(x + 1 + i, round(1.2 * math.sin(i * .6 - math.tau * T) * i / 13) + i // 4, 1, 7 - i // 2, light(co, .25) if math.cos(i * .6 - math.tau * T) > .3 else co) for co in (('e0463c',) if s < 0 else ('f4c040',)) for i in range(13)]
    # the hall: a great glazed gable on carved posts
    y0 = 82; masonry(m - 74, m + 74, y0, g, BRICK, 0, 91, 4); cover = plaster(PLASTER['cream'], 150, 70, 0, 6)
    peak = 16; tall = 72
    for y in range(peak + 6, y0 + 8):
        half = 74 * ((y - peak) / tall) ** .92
        for i in range(-round(half), round(half) + 1): col = cover(i + 75, y - peak); col and px_(m + i, y, col)
    R0 = 25; cy = 66
    for j in range(-R0 - 5, R0 + 6):                                  # rose window
        for i in range(-R0 - 5, R0 + 6):
            r = math.hypot(i, j); a = math.atan2(j, i)
            if r > R0 + 4.6: continue
            if r > R0: px_(m + i, cy + j, tone(GILT, 4.6 - (i + j) / 22 + (-3 if r > R0 + 3.8 or r < R0 + .8 else 0))); continue
            petal = (a / math.tau * 12) % 1; edge = min(petal, 1 - petal) * r * .52; band = 0 if r < 6 else 1 if r < 15 else 2
            if edge < .7 and r > 6 or abs(r - 6) < .8 or abs(r - 15) < .8: px_(m + i, cy + j, rgb(WOOD[1])); continue
            ramp = (GLOW, ['5c1430', '8c2040', 'c83c50', 'f07068', 'ffb090', 'ffe4c8'], ['10406c', '1c6c98', '34a0b8', '70d0c8', 'b8f0d8', 'f0fff0'])[band] if (int(a / math.tau * 12) + band) % 2 == 0 or band == 0 else ['6c3c0c', 'a8641c', 'e09c30', 'fccc58', 'ffe898', 'fffbe0']
            px_(m + i, cy + j, tone(ramp, 3.8 - r / R0 * 1.4 + (noise(i / 3, j / 3, 4) - .5) * 1.2))
    lamp(m, cy, 70)
    for s in (-1, 1):
        for w, up, dim in ((9, 0, 1.2), (6, .6, 0)): beam(m, peak - 3, m + s * 84, y0 + 6, w, WOOD, dim + (s > 0) * .6, up)
        cap = shingles(SHINGLE['crimson'], 118, 14, .1 + (s > 0) * .8, 5, 7 + s); n = math.hypot(88, 95)
        for t in range(0, 116):
            x, y = m + s * t * .76, peak - 9 + t * .82
            for e in range(12): col = cap(t, e); col and px_(x, y - 8 + e, col); col and px_(x + s, y - 8 + e, col)
        beam(m + s * 28, 50, m + s * 44, y0 + 4, 4, WOOD, .2)
    b(m - 84, y0 + 4, 169, 9, WOOD[0]); b(m - 84, y0 + 4, 169, 7, WOOD[3]); b(m - 84, y0 + 4, 169, 2, GILT[4]); b(m - 84, y0 + 10, 169, 1, GILT[2]); [o(q, y0 + 8, 1.6, 1.6, GILT[5]) for q in range(m - 80, m + 82, 10)]
    o(m, peak - 6, 11, 11, GILT[0]); o(m, peak - 6, 10, 10, GILT[3]); o(m - 1, peak - 7, 8, 8, GILT[4]); o(m, peak - 6, 6.6, 6.6, GILT[2]); o(m - .5, peak - 6.5, 5.6, 5.6, GILT[5]); b(m - 1, peak - 10, 2, 9, GILT[1]); b(m - 3, peak - 8, 5, 1, GILT[1]); b(m - 3, peak - 5, 5, 1, GILT[1]); lamp(m, peak - 6, 24)
    # the way in: a lit arcade with a red carpet and stalls on either hand
    def hall(u, v):
        if v > .74: q = (v - .74) / .26; return tone(['3a0c14', '6c1420', 'a82430', 'd84040', 'f47058', 'ffb088', 'ffe0c0'], 4.4 - abs(u) * 1.2 + q * .4 - (1.8 if abs(abs(u) - (.24 + q * .30)) < .05 else 0)) if abs(u) < .30 + q * .34 else tone(ROCK, 2 + q * 2 - (1.4 if int(v * 90) % 5 == 0 or int((u + 1) * 12 / (1 + q)) % 4 == 0 else 0))
        return tone(GLOW, 5.6 - math.hypot(u * 1.0, (v - .62) * 1.3) * 4.3 + (noise(u * 6, v * 8, 2) - .5) * .8)
    opening(m, g, 84, 104, hall, 0)
    for k, w in enumerate((34, 52, 70)):
        ring(m, g - 14 + k * 5, w, 58 + k * 16, 3, WOOD, k, 0, 1.4 - k * .5, 60); lx = m
        for s in (-1, 1): q = m + s * (w / 2 + 6); k and (b(q - 7, g - 38 + k * 8, 14, 16, WOOD[1]), wares(q - 7, g - 30 + k * 8, 14, 2, k * 3 + s), canopy_(q - 8, g - 52 + k * 7, 16, ('d8483c', '3c8c9c')[(k + (s > 0)) % 2], out=5))
        lantern(m, g - 78 - k * 8) if k == 1 else None
    ring(m, g, 84, 104, 8, ROCK, 12, 0, -.2, 9); ring(m, g, 84, 104, 3, GILT, 3, 0, .4, 30); lamp(m, g - 46, 84)
    for s in (-1, 1):
        x = m + s * 60; [b(x - 7 - k, g - 10 + k * 3, 14 + k * 2, 3, ROCK[5 - k]) for k in range(3)]
        for y in range(y0 + 14, g - 10):
            for i in range(-6, 7): tw = math.sin((y * .24 + i * .5) * s); px_(x + i, y, tone(GILT if tw > .72 else WOOD, (4.6 if tw > .72 else 3.8) - (i / 6 + 1) * 1.1))
        b(x - 9, y0 + 12, 19, 4, GILT[1]); b(x - 9, y0 + 12, 19, 2, GILT[5]); banner(x + s * 13 - 6, y0 + 20, 13, 52, '8c2036' if s < 0 else '1c5c74', wave=s)
        pot(x + s * 14, g + 2, 'ff8aa0'); pot(x + s * 22, g + 3, 'ffd45c')
    # garlands from tower to tower
    dice = random.Random(8)
    for x0, y1, x1, y2, sag in ((m - 104, 36, m - 10, 14, 20), (m + 10, 14, m + 104, 36, 20), (m - 78, y0 + 16, m, y0 + 14, 12), (m, y0 + 14, m + 78, y0 + 16, 12)):
        pts = [(x0 + (x1 - x0) * i / 24, y1 + (y2 - y1) * i / 24 + sag * math.sin(i / 24 * math.pi)) for i in range(25)]; l(pts, '2a1a18')
        for i, (x, y) in enumerate(pts[1:-1]):
            if i % 4 == 1: q = turn(1, i * .29); o(x, y + 3, 2.6, 3.2, 'c86a20'); o(x, y + 3, 1.6, 2.4, 'ffd86c' if q > -.4 else 'f0a03c'); b(x, y + 2, 1, 1 + (q > .5), 'ffffff'); i % 8 == 1 and lamp(x, y + 3, 14)
            else: co = dice.choice(['e2574c', 'f4c040', '3ca08c', '5a8cd0', 'f6ecd8']); poly([(x - 2, y + 1), (x + 2, y + 1), (x, y + 6)], co); b(x - 2, y + 1, 4, 1, light(co, .4))
    b(m - 44, g - 2, 89, 3, ROCK[2]); b(m - 44, g - 2, 89, 1, ROCK[5]); plate(m, y0 + 6, 'MARKET', '5c1424', GILT, letters='fff0b0')
    keep('gate_market', m, g)


def home():
    W, H = 132, 146; begin(W, H); g = H - 9; m = 66; random.seed(19); shade(m, g + 1, 54, 6)
    for s in (-1, 1):
        x = m + s * 38; masonry(x - 11, x + 11, g - 34, g, ROCK, (s > 0) * .7, 5 + s, 7); b(x - 13, g - 37, 27, 5, ROCK[0]); b(x - 13, g - 37, 27, 3, ROCK[5]); b(x - 13, g - 37, 27, 1, ROCK[6]); [beam(x + q, 48, x + q, g - 36, 6, dim=(s > 0) * .5) for q in (-6, 6)]
        [(beam(x - 5, y, x + 5, y - 10, 2, dim=.3), beam(x - 5, y - 10, x + 5, y, 2, dim=.6)) for y in (g - 40, g - 52, g - 64)]; beam(m + s * 29, 76, m + s * 15, 54, 5, dim=(s > 0) * .5)
    b(m - 54, 46, 109, 9, OAK[0]); b(m - 54, 46, 109, 7, OAK[3]); b(m - 54, 46, 109, 2, OAK[5]); [b(q, 48, 1, 5, OAK[1]) for q in range(m - 48, m + 52, 9)]; cover = shingles(SHINGLE['rust'], 124, 36, 0, 5, 3)
    for j in range(36):
        w = 44 + j * .42
        for i in range(-round(w), round(w) + 1): col = cover(i + 62, j); col and px_(m + i, 12 + j, lum(col, 1.1 - .34 * (i / w + 1) / 2))
    for i in range(-45, 45, 6): b(m + i, 9, 6, 5, SHINGLE['rust'][0]); b(m + i, 9, 5, 4, SHINGLE['rust'][3]); b(m + i, 9, 5, 1, SHINGLE['rust'][5])
    poly([(m - 24, 48), (m, 11), (m + 24, 48)], OAK[0]); poly([(m - 19, 47), (m, 17), (m + 19, 47)], PLASTER['cream'][3]); poly([(m, 17), (m + 19, 47), (m + 6, 47)], PLASTER['cream'][2])
    for s in (-1, 1): beam(m, 8, m + s * 27, 50, 6, up=.6 if s < 0 else -.1)
    o(m, 35, 9, 9, OAK[0]); o(m, 35, 8, 8, OAK[4])
    for j in range(-6, 7):
        for i in range(-6, 7): r = math.hypot(i, j); r < 6.5 and px_(m + i, 35 + j, rgb(OAK[1]) if i == 0 or j == 0 else tone(GLOW, 5.2 - r * .42))
    lamp(m, 35, 26)
    for s, sd in ((-1, 4), (1, 9)):
        x = m + s * 38; creeper([(x - 6, g), (x + 5, 102), (x - 6, 80), (x + 6, 58), (x, 46)], 8, LEAF['green'], 2.2, sd, ('ff7f96', 'ffd0d8', 'ffffff'), shade_=.1 * (s > 0)); creeper([(x, 48), (m + s * 24, 52), (m + s * 8, 54)], 5, LEAF['green'], 2.2, sd + 1, ('ff7f96', 'ffd0d8'), shade_=.1 * (s > 0)); lantern(m + s * 21, 72); bush(m + s * 54, g + 1, 7, ['ff9cb0', 'ffffff'])
    hanging_vines(m - 30, m + 32, 54, 12, 6, LEAF['green'], 8, ('ff7f96', 'ffd0d8')); sprigs(m - 40, g + 2, 20, 18); sprigs(m + 40, g + 2, 20, 18); plate(m, 50, 'HOME', '6a2c1c', GILT)
    keep('gate_home', m, g)


def signs():
    """Pointers on the forest trail, one for each way."""
    for word, s, face in (('LAKE', -1, '1c4a68'), ('DUNGEON', 1, '3a2450')):
        w = text_width(word, 1) + 12; W = w + 22; begin(W, 44); g = 40; m = W // 2; shade(m, g, 10, 3); beam(m, 8, m, g, 5); b(m - 3, 5, 7, 4, OAK[0]); b(m - 2, 5, 5, 2, OAK[5]); x0 = m - w // 2
        pts = lambda k: [(x0 - k, 10 - k), (x0 + w + k, 10 - k), (x0 + w + k + (8 if s > 0 else 0), 18), (x0 + w + k, 26 + k), (x0 - k, 26 + k), (x0 - k - (8 if s < 0 else 0), 18)]
        poly(pts(2), OAK[0]); poly(pts(1), OAK[4]); poly(pts(0), face); b(x0, 10, w, 1, dark(face, .5)); text(x0 + 6, 16, word, dark(face, .7), 1); text(x0 + 6, 15, word, 'fff2c0', 1); sprigs(m, g + 1, 9, 9); keep('sign_way_' + word.lower(), m, g)


def stone_(x, y, k, seed=1, ramp=RUIN): return tone(ramp, max(0, min(6, k + (noise(x / 3, y / 3, seed) - .5) * 1.7)))


def ways():
    """What stands along the last stretch of the way to each gate, and the mist and the lights that drift over it."""
    def start(W, H): begin(W, H); random.seed(W * 7 + H); return W // 2, H - 5
    # the dungeon: columns of a hall long gone, a stone knight still on guard, a fire that burns without wood
    m, g = start(46, 78); shade(m, g + 1, 19, 4); masonry(m - 12, m + 13, g - 9, g + 1, RUIN, .2, 4, 5); b(m - 12, g - 9, 25, 1, RUIN[5]); round_tower(m, g - 8, 8, 14, RUIN, 5, 0, lambda i: 5 * round(noise(i // 5, 2, 7) * 3), 2, 6)
    creeper([(m - 9, g), (m - 6, 52), (m + 5, 40), (m - 4, 26)], 6, seed=3); hanging_vines(m - 7, m + 9, 20, 22, 4, LEAF['deep'], 5); sprigs(m, g + 2, 18, 16); keep('way_pillar0', m, g)
    m, g = start(72, 50); shade(m, g + 1, 32, 4); masonry(m - 26, m - 3, g - 8, g + 1, RUIN, .2, 6, 5); b(m - 26, g - 8, 23, 1, RUIN[5]); round_tower(m - 15, g - 7, 8, 20, RUIN, 9, 0, lambda i: 4 * round(noise(i // 4, 3, 2) * 3), 2, 6)
    for i in range(27):                                                 # a drum of it has rolled away
        for j in range(17): u, v = i - 5, (j - 8) / 8; w = (1 - v * v) ** .5 * 4; -w <= u <= 21 + w and px_(m + 3 + i, g - 16 + j, stone_(i, j, (4.6 if u > 17 + 0 and u > 21 - w else 3.9) - (v + 1) * 1.4, 4))
    o(m + 28, g - 8, 3.4, 7.4, RUIN[4]); o(m + 28, g - 8, 2, 5, RUIN[3]); creeper([(m - 24, g), (m - 18, 34), (m - 12, 26)], 6, seed=5); creeper([(m + 6, g), (m + 14, g - 15), (m + 24, g - 13)], 6, LEAF['deep'], seed=8); rubble_heap(m - 1, g, 7, 3, 3); sprigs(m, g + 2, 30, 24); keep('way_pillar1', m, g)
    m, g = start(48, 92); shade(m, g + 1, 20, 4); masonry(m - 15, m + 16, g - 15, g + 1, RUIN, .1, 8, 5); b(m - 17, g - 18, 35, 5, RUIN[0]); b(m - 17, g - 18, 35, 4, RUIN[4]); b(m - 17, g - 18, 35, 1, RUIN[6])
    f = g - 18
    for y in range(f - 40, f):                                          # cloak, shoulders and arms
        t = (y - f + 40) / 40; w = 9.5 + 4.5 * t ** 1.4 if t > .16 else 4 + 34 * t
        for i in range(-round(w), round(w) + 1): fold = math.cos(i * .9 + 1.2 * t) * .9 * t; px_(m + i, y, stone_(m + i, y, 4.6 - (i / w + 1) * 1.35 + fold - .5 * t, 3))
    for y in range(f - 55, f - 38):
        w = 6.4 * max(0, 1 - ((y - f + 47) / 8.6) ** 4) ** .5
        for i in range(-round(w), round(w) + 1): px_(m + i, y, stone_(m + i, y, 5 - (i / 6 + 1) * 1.4, 6))
    b(m - 4, f - 48, 9, 2, '120c1a'); b(m, f - 50, 1, 9, '120c1a'); b(m - 3, f - 48, 2, 1, 'b878f0'); b(m + 2, f - 48, 2, 1, 'b878f0'); lamp(m, f - 47, 12, 'v'); poly([(m - 1, f - 55), (m + 2, f - 55), (m + 7, f - 63), (m + 1, f - 60)], RUIN[2])
    b(m - 2, f - 33, 5, 33, RUIN[0]); b(m - 1, f - 32, 3, 31, RUIN[5]); b(m + 1, f - 32, 1, 31, RUIN[3]); b(m - 7, f - 34, 15, 3, RUIN[1]); b(m - 7, f - 34, 15, 1, RUIN[5]); b(m - 1, f - 40, 3, 6, RUIN[2]); o(m, f - 41, 2, 2, RUIN[5]); [o(m + q, f - 36, 3, 2.6, RUIN[4 if q < 0 else 3]) for q in (-3, 3)]
    creeper([(m - 14, g), (m - 12, f), (m - 9, f - 18), (m - 11, f - 32)], 6, seed=6); creeper([(m + 15, g), (m + 13, f - 6), (m + 6, f - 14)], 5, LEAF['deep'], seed=7); sprigs(m, g + 2, 19, 16); keep('way_knight', m, g)
    global T
    for n in range(FRAMES):
        T = n / FRAMES; m, g = start(34, 62); shade(m, g + 1, 11, 3)
        for q in (-9, 9, 0): l([(m + q, g), (m + q * .35, g - 24)], '120c14', 4); l([(m + q, g), (m + q * .35, g - 24)], '4c4458' if q <= 0 else '342e40', 2)
        poly([(m - 11, g - 32), (m + 11, g - 32), (m + 6, g - 22), (m - 6, g - 22)], '120c14'); poly([(m - 10, g - 31), (m + 9, g - 31), (m + 5, g - 23), (m - 6, g - 23)], '4c4458'); b(m - 11, g - 33, 23, 3, '120c14'); b(m - 11, g - 33, 22, 1, '948ca4')
        for i in range(-9, 10):                                         # tongues of fire that never settle
            tall = 21 * (1 - (abs(i) / 10) ** 1.7) * (.52 + .55 * (.5 + .5 * math.sin(i * 1.15 + math.tau * T)) + .22 * math.sin(i * 2.3 - math.tau * T * 2)); lean = math.sin(i * .7 + math.tau * T) * 1.6
            for j in range(max(0, round(tall))): up = j / max(1, tall); px_(m + i + lean * up, g - 33 - j, tone(VEIL, 6.3 - up * 4.2 - abs(i) * .34 - (1.3 if up > .8 else 0)))
        b(m - 12, g - 31, 25, 1, '120c14')
        for q in range(3): f = (T + q / 3) % 1; b(m + round(4 * math.sin(f * 6 + q * 2)), g - 46 - round(f * 11), 1, 1 + (f < .5), VEIL[5 if f < .5 else 3])
        lamp(m, g - 40, 44, 'v'); keep(f'way_brazier-{n}', m, g)
    T = 0.0
    # and the wood round the ruin, dead a long time and held up by its ivy
    for n, (h, lean, seed) in enumerate(((104, 1, 5), (92, -1, 11))):
        m, g = start(124, 128); shade(m, g + 1, 22, 5); dead_tree(m, g, h, seed, ['100c14', '2a222e', '443a46', '685c66', '8a7c86', 'a89aa4', 'c8bcc4'], lean)
        creeper([(m - 5, g), (m - 3 + lean * 3, g - 22), (m + lean * 5, g - 46)], 9, LEAF['deep'], seed=seed, shade_=.12); hanging_vines(m - 26, m + 26, lambda x: g - h * .62 - 12 + abs(x - m) * .35, 26, seed + 2, LEAF['deep'], 9, shade_=.16); sprigs(m, g + 2, 20, 18, LEAF['deep'])
        x, y = m + lean * 14, g - round(h * .72); o(x, y, 4, 3, '0c0a14'); o(x + 3 * lean, y - 3, 2.4, 2.2, '0c0a14'); b(x + 5 * lean, y - 3, 2, 1, '8c7c4c'); b(x + 3 * lean, y - 4, 1, 1, 'c078ff'); l([(x - 3 * lean, y), (x - 8 * lean, y + 3)], '0c0a14', 2); keep(f'snag{n}', m, g)
    # the lake: marble markers with a light from the deep, and a basin where one lotus never closes
    m, g = start(40, 84); shade(m, g + 1, 15, 4); masonry(m - 11, m + 12, g - 8, g + 1, MARBLE, .3, 5, 5); b(m - 12, g - 10, 25, 3, MARBLE[1]); b(m - 12, g - 10, 25, 2, MARBLE[5])
    for y in range(18, g - 9):
        t = (y - 18) / (g - 27); w = 4.4 + 4 * t
        for i in range(-round(w), round(w) + 1): px_(m + i, y, stone_(i * 2, y, (5.1 if i < 0 else 3.4) - t * .5, 9, MARBLE))
    b(m - 6, 16, 13, 4, GILT[1]); b(m - 6, 16, 13, 3, GILT[4]); b(m - 6, 16, 13, 1, GILT[6]); poly([(m, 0), (m + 5, 8), (m, 16), (m - 5, 8)], AQUA[1]); poly([(m, 2), (m + 3, 8), (m, 14), (m - 3, 8)], AQUA[4]); poly([(m, 2), (m, 14), (m - 3, 8)], AQUA[6]); lamp(m, 8, 46, 'c')
    for k in range(-3, 4): a = math.radians(90 + k * 24); l([(m, 48), (m + math.cos(a) * 7, 46 - math.sin(a) * 8)], mix('ffe0d0', 'd08090', (k + 3) / 8), 2)
    o(m, 47, 1.6, 1.6, 'ffffff'); [b(m - 5, y, 11, 1, GILT[4]) for y in (30, 58)]; creeper([(m - 10, g), (m - 8, 58), (m - 4, 40)], 4, LEAF['deep'], seed=3, blooms=('ffffff', 'a8d8ff')); sprigs(m, g + 2, 15, 14, LEAF['deep']); keep('way_marker', m, g)
    m, g = start(60, 42); shade(m, g + 1, 25, 5); o(m, g - 6, 25, 9, MARBLE[1]); o(m, g - 8, 25, 9, MARBLE[3]); o(m - 1, g - 9, 24, 8, MARBLE[5]); o(m, g - 9, 20, 6, AQUA[0]); o(m, g - 8, 19, 5, AQUA[2]); [b(m + R(-15, 12), g - 9 + R(-3, 3), R(3, 7), 1, AQUA[4]) for _ in range(9)]
    for x, r in ((-9, 7), (8, 6)): o(m + x, g - 8, r, 2.6, '1f5a44'); o(m + x - 1, g - 8.6, r - 1.4, 1.8, '58b070')
    for k in (-3, 3, -2, 2, -1, 1, 0): a = math.radians(90 + k * 24); l([(m, g - 11), (m + math.cos(a) * 10, g - 12 - math.sin(a) * 12)], '4c5c9c', 6); l([(m, g - 11), (m + math.cos(a) * 9, g - 12 - math.sin(a) * 11)], mix('f4f8ff', '98a8f0', abs(k) / 3), 4)
    o(m, g - 14, 3, 3, 'ffe898'); o(m, g - 15, 1.6, 1.6, 'fffbe0'); gleam(m, g - 12, 22, 10, 'b8f4ff', .35); lamp(m, g - 15, 44, 'c'); keep('way_lotus', m, g)
    # the forest: toadstools as tall as a child, and a root that holds a lantern
    def toadstool(x, y, h, r, co, lean=0):
        for j in range(h): w = 2.4 + 1.6 * (j / h) ** 2; [px_(x + i + lean * (1 - j / h) ** 1.5, y - h + j, tone(['6c5c64', '988890', 'c4b4b0', 'e4d8cc', 'fbf4e4'], 3.8 - (i / w + 1) * 1.2)) for i in range(-round(w), round(w) + 1)]
        X, Y = x + lean, y - h; o(X, Y + 1, r, r * .34, dark(co, .55)); [l([(X, Y + 1), (X + i * r / 5, Y + 3 - abs(i) * .4)], light(co, .55)) for i in range(-4, 5)]
        for j in range(round(r * .8)):
            w = r * (1 - ((r * .8 - j) / (r * .8)) ** 2) ** .5; [px_(X + i, Y - r * .72 + j, tone([dark(co, .55), dark(co, .3), co, light(co, .25), light(co, .5), light(co, .75)], 4.4 - (i / max(1, w) + 1) * 1.3 - j / r * .8 + (noise(i / 3, j / 2, 4) - .5))) for i in range(-round(w), round(w) + 1)]
        for q, e in ((-.45, -.2), (.1, -.42), (.5, -.12)): o(X + q * r, Y + e * r, max(1, r * .13), max(1, r * .1), 'fffce8')
        gleam(X, Y + 5, r * 1.1, 8, light(co, .5), .3, 3); lamp(X, Y + 1, r * 2.6, 'g')
    m, g = start(56, 66); shade(m, g + 1, 22, 4); toadstool(m + 3, g, 38, 16, '2fb8a0', -4); toadstool(m - 14, g + 1, 18, 9, '3a9cc8', -2); toadstool(m + 18, g + 1, 12, 7, '5cd0a0', 2); sprigs(m, g + 2, 25, 26); keep('way_shroom0', m, g)
    m, g = start(58, 52); shade(m, g + 1, 23, 4); toadstool(m - 7, g, 26, 13, 'c85a9c', 3); toadstool(m + 13, g + 1, 18, 10, '8a68d8', 2); toadstool(m - 21, g + 1, 9, 6, 'e07aa8', -1); toadstool(m + 2, g + 3, 7, 4, '8a68d8'); sprigs(m, g + 2, 26, 26); keep('way_shroom1', m, g)
    m, g = start(76, 74); shade(m, g + 1, 32, 5); OLD = ['120b0c', '281611', '43281a', '624027', '855b38', 'ac8050', 'd2ae78']
    pts = [(m - 24, g), (m - 26, g - 16), (m - 21, g - 34), (m - 9, g - 50), (m + 8, g - 56), (m + 22, g - 50), (m + 27, g - 40)]
    for k, (p, q) in enumerate(zip(pts, pts[1:])): beam(*p, *q, 11 - k * 1.5, OLD, .2 + k * .1)
    for x, y in ((-34, g), (-14, g + 1), (-38, g - 5)): beam(m - 24, g - 9, m + x, y, 5, OLD, .5)
    beam(m - 10, g - 50, m - 16, g - 62, 4, OLD, .4); beam(m + 9, g - 56, m + 14, g - 66, 3, OLD, .6); creeper(pts[:5], 7, seed=4, shade_=.1); hanging_vines(m - 18, m + 16, lambda x: g - 50, 20, 9, LEAF['lime'], 6, ('ff9cc4', 'fff4d0')); b(m + 25, g - 40, 1, 7, '120c14'); lantern(m + 25, g - 27); lamp(m + 25, g - 27, 40); sprigs(m - 14, g + 2, 24, 26); keep('way_root', m, g)
    # the market: flags and paper lanterns
    for n, (co, co2) in enumerate((('b8283c', 'f4c654'), ('1c6c84', 'f4e4c0'))):
        m, g = start(40, 98); shade(m, g + 1, 11, 3); masonry(m - 8, m + 9, g - 8, g + 1, ROCK, 0, 4, 5); b(m - 9, g - 10, 19, 3, ROCK[1]); b(m - 9, g - 10, 19, 2, ROCK[5]); b(m - 2, 10, 5, g - 19, WOOD[0]); b(m - 1, 10, 3, g - 19, WOOD[4]); b(m + 1, 10, 1, g - 19, WOOD[2]); [b(m - 2, y, 5, 2, GILT[4]) for y in range(18, g - 12, 14)]
        o(m, 7, 4, 4, GILT[0]); o(m, 7, 3, 3, GILT[4]); o(m - 1, 6, 1.2, 1.2, GILT[6]); b(m - 14, 13, 29, 3, WOOD[0]); b(m - 14, 13, 29, 2, WOOD[4]); banner(m - 14, 17, 12, 38, co, co2, wave=n); banner(m + 3, 17, 12, 30, co2 if n == 0 else 'c8783c', 'fff2c8', wave=n + 2); pot(m - 11, g + 2, 'ff8aa0'); pot(m + 12, g + 2, 'ffd45c'); keep(f'way_flag{n}', m, g)
    m, g = start(56, 92); shade(m, g + 1, 10, 3); masonry(m - 7, m + 8, g - 6, g + 1, ROCK, 0, 3, 5); b(m - 2, 8, 5, g - 13, WOOD[0]); b(m - 1, 8, 3, g - 13, WOOD[4]); beam(m - 25, 15, m, 9, 4, WOOD); beam(m, 9, m + 25, 15, 4, WOOD, .4); o(m, 6, 4, 4, GILT[2]); o(m - 1, 5, 2, 2, GILT[6])
    for x, y, co in ((-20, 30, 'd8442c'), (20, 30, 'e88c2c'), (-10, 46, 'e8b43c'), (11, 48, 'd8442c')):
        X = m + x; b(X, 13, 1, y - 20, '2a1a18'); b(X - 3, y - 9, 7, 2, GILT[2]); o(X, y, 7.6, 8.4, dark(co, .55)); [[px_(X + i, y - 8 + j, tone([dark(co, .4), dark(co, .15), co, light(co, .35), 'ffe89c', 'fffbe0'], 4.6 - math.hypot(i / 7, (j - 8) / 8) * 3.6 - (.7 if j % 4 == 0 else 0))) for i in range(-6, 7) if math.hypot(i / 7, (j - 8) / 8) < .98] for j in range(17)]; b(X - 3, y + 7, 7, 2, GILT[3]); b(X, y + 9, 1, 5, 'c83c3c'); lamp(X, y, 30)
    pot(m - 9, g + 2, 'ff8aa0'); keep('way_lampion', m, g)
    # home: a post with roses and a light left on
    m, g = start(40, 72); shade(m, g + 1, 12, 3); beam(m, 12, m, g, 6); beam(m, 16, m + 14, 14, 4); beam(m + 1, 26, m + 10, 16, 3, dim=.4); lantern(m + 12, 26); lamp(m + 12, 26, 44); creeper([(m - 5, g), (m + 4, 50), (m - 4, 34), (m + 2, 14)], 7, LEAF['green'], 2.2, 4, ('ff7f96', 'ffd0d8', 'ffffff')); sprigs(m, g + 2, 14, 16); bush(m - 12, g + 1, 6, ['ff9cb0', 'ffffff']); keep('way_rose', m, g)
    # what drifts: mist in steps, and lights in the colour of each gate
    for n, (w, h) in enumerate(((132, 34), (104, 26), (156, 30))):
        begin(w, h)
        for y in range(h):
            for x in range(w):
                u, v = (x - w / 2) / (w / 2), (y - h * .58) / (h * .5); k = (1 - (u * u + v * v)) * 1.1 + (noise(x / 13, y / 5, 31 + n) - .5) * 1.5 + (noise(x / 5, y / 2.6, 7 + n) - .5) * .5; k = math.floor(max(0, min(.999, k)) * 5 + _dither(x, y) * .8) / 5
                if k > 0: kit.im.putpixel((x, y), (226, 234, 244, round(30 + 105 * min(1, k))))
        keep(f'mist{n}', w / 2, h / 2)
    for n, co in (('v', 'c890ff'), ('c', '90f0ff'), ('g', 'c8ff80'), ('l', 'ffd070')): begin(7, 7); b(2, 1, 3, 5, co); b(1, 2, 5, 3, co); b(2, 2, 3, 3, 'ffffff'); lamp(3, 3, 22, n); keep('wisp_' + n, 3, 3)


FRAMES = 6


def moving(name):
    """The gate in its first position, and the parts that move as small pictures of their own to lay over it."""
    import finish
    global T
    rounds, lit = [], None
    for f in range(FRAMES if name != 'home' else 1):
        T = f / FRAMES; kit.parts.clear(); kit.lamps.clear(); globals()[name](); lit = lit or {k: list(v) for k, v in kit.lamps.items()}; rounds.append(finish.all_of(dict(kit.parts))['gate_' + name])
    T = 0.0; still, px, py, _ = rounds[0]; out = {'gate_' + name: rounds[0]}; data = [r[0].load() for r in rounds]; cells = {}
    for y in range(still.height):
        for x in range(still.width):
            if any(d_[x, y] != data[0][x, y] for d_ in data[1:]): c = cells.setdefault((x // 12, y // 12), [x, y, x, y]); c[0] = min(c[0], x); c[1] = min(c[1], y); c[2] = max(c[2], x); c[3] = max(c[3], y)
    left, n = set(cells), 0
    while left:
        todo = [left.pop()]; group = list(todo)
        while todo:
            cx, cy = todo.pop()
            for q in [(cx + i, cy + j) for i in (-1, 0, 1) for j in (-1, 0, 1)]:
                if q in left: left.remove(q); todo.append(q); group.append(q)
        x0, y0, x1, y1 = min(cells[q][0] for q in group), min(cells[q][1] for q in group), max(cells[q][2] for q in group) + 1, max(cells[q][3] for q in group) + 1
        for f in range(FRAMES): out[f'part_gate_{name}{n}-{f}'] = (rounds[f][0].crop((x0, y0, x1, y1)), px - x0, py - y0, False)
        n += 1
    return out, lit


GATES = ('dungeon', 'forest', 'lake', 'market', 'home')


def rest():
    import finish
    kit.parts.clear(); kit.lamps.clear(); signs(); ways(); return finish.all_of(dict(kit.parts)), dict(kit.lamps)


if __name__ == '__main__':
    import sys
    from PIL import Image
    ims = []
    for n in sys.argv[2:] or GATES:
        out, _ = moving(n) if n != 'signs' else rest(); print(n, len(out), sum(v[0].width * v[0].height for v in out.values()), {k: v[0].size for k, v in out.items() if k.endswith('-0')}); ims += [v[0] for k, v in out.items() if not k.startswith('part_')]
        for f in range(0, FRAMES, 2 if n != 'home' else 9):
            if n in ('home', 'signs') or f == 0: continue
            im = out['gate_' + n][0].copy(); px, py = out['gate_' + n][1:3]; [im.paste(v[0], (round(px - v[1]), round(py - v[2]))) for k, v in out.items() if k.endswith(f'-{f}')]; ims.append(im) if len(sys.argv) > 3 else None
    sheet = Image.new('RGBA', (sum(i.width for i in ims) + 10 * len(ims), max(i.height for i in ims)), (62, 92, 54, 255)); x = 5
    for i in ims: sheet.alpha_composite(i, (x, sheet.height - i.height)); x += i.width + 10
    k = 3 if sheet.width < 700 else 2; sheet.resize((sheet.width * k, sheet.height * k), 0).save(sys.argv[1])
