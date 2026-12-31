"""The sweet houses of Pawprint Harbor: capsules that are cats, and cakes: a cupcake, a macaron, an ice cream, a layer cake, a pudding and an
eclair, and the great cat teapot whose spout pours the waterfall. Round things are turned bodies under one light from the top left, in seven tones, with
the dark outline of the main town.

    python3 paw_sweets.py [out.png [name ...]]     a look at them
"""
import math, random, sys
from PIL import Image, ImageDraw
import kit
from paw_houses import *
from paw_houses import EYE, MOON, IRON, little_fish
from tudor import *

LINE = '2c1420'
CREAM = ['7a5458', 'b48c88', 'dcbcae', 'f2dcc8', 'fbeedc', 'fffaf0', 'ffffff']; PINKC = ['6e2844', 'a64a70', 'd67694', 'f29cb0', 'fabec8', 'ffdadc', 'fff4f0']; MINT = ['1e4c4a', '3a7c74', '62ae9e', '8ed2be', 'b6e8d6', 'daf8ea', 'f8fffa']; LILAC = ['3a2a5e', '604894', '8c74be', 'b29cda', 'd2c2ee', 'eae0fa', 'fffaff']
CHOCO = ['1c0c0c', '3a1a12', '5e2e1e', '844a2c', 'ac6a42', 'd49a6c', 'f6d2a6']; CARAMEL = ['42160a', '72300e', 'a65216', 'd07a24', 'ee9f40', 'fccb6c', 'fff0b8']; CUSTARD = ['74440f', 'ac741e', 'dca638', 'f6ca5c', 'fde08c', 'fff2ba', 'fffcea']; WAFFLE = ['52300f', '844e1e', 'b47632', 'd69e50', 'eec078', 'fbdea4', 'fff4d6']
BERRY = ['4e0e1e', '861e30', 'c03042', 'e25466', 'f68888', 'ffbeb6', 'ffeeda']; SKY = ['1e3a64', '3a6296', '6494c4', '90bce2', 'bcdaf4', 'def0ff', 'ffffff']; LEMON = ['7a5a10', 'b08a1e', 'dcb834', 'f6d958', 'fdec8c', 'fff8bc', 'ffffee']; BUN = ['5e3214', '925622', 'c28338', 'dfa858', 'f2ca82', 'fce4ae', 'fff6dc']; CHINA = ['6a6488', '9c98b8', 'ccc8da', 'e6e2ea', 'f6f2f2', 'fffdf8', 'ffffff']
CANDY = [BERRY, LEMON, MINT, LILAC, CARAMEL, SKY, PINKC]; BAYER4 = ((0, 8, 2, 10), (12, 4, 14, 6), (3, 11, 1, 9), (15, 7, 13, 5)); SPRINKLE = ['f26478', 'ffd860', '78d0c0', 'ffffff', 'b89ae8', '88b8f0']


# ---- how sweet things are drawn --------------------------------------------------------------------------------------------------------
def dot(x, y, ramp, k):
    x, y = int(x), int(y)
    if 0 <= x < kit.im.width and 0 <= y < kit.im.height: kit.im.load()[x, y] = tone(ramp, k)


def lit_(nx, ny, nz): n = math.sqrt(nx * nx + ny * ny + nz * nz) or 1; return (-.50 * nx - .60 * ny + .62 * nz) / n
def turned(m, y0, y1, half, stuff):
    """A body turned round the line x = m. half(y) is its half width; stuff(u, a, e, x, y) gives its ramp, what is added to the tone, and how far its skin leans up or down there."""
    for y in range(int(y0), int(math.ceil(y1))):
        h = half(y + .5)
        if h < 1: continue
        lean = max(-3.0, min(3.0, (half(y + 1.5) - half(y - .5)) / 2))
        for x in range(int(m - h) - 1, int(m + h) + 2):
            u = (x + .5 - m) / h
            if abs(u) >= 1: continue
            n = math.sqrt(1 + lean * lean); ramp, more, tip = stuff(u, math.asin(u) / math.pi, y - y0, x, y); k = 2.1 + 3.3 * lit_(u / n, -lean / n + tip, math.sqrt(1 - u * u) / n) + more + (BAYER4[y & 3][x & 3] / 16 - .47) * .5; dot(x, y, ramp, max(.6, k))


def ball(x, y, r, ramp, ry=None, more=0, line=True):
    ry = ry or r
    if line: o(x, y, r + 1, ry + 1, LINE)
    for j in range(-int(ry) - 1, int(ry) + 2):
        for i in range(-int(r) - 1, int(r) + 2):
            d_ = (i / r) ** 2 + (j / ry) ** 2
            if d_ <= 1: dot(round(x) + i, round(y) + j, ramp, 2.1 + 3.4 * lit_(i / r, j / ry, math.sqrt(1 - d_)) + more)


def gum(x, y, r, ramp):
    """A gumdrop, sugared."""
    for j in range(-int(r * 1.5), 1):
        h = r * math.sqrt(max(0, 1 - (j / (r * 1.5)) ** 2)); b(x - h - 1, y + j - (1 if j < -r else 0), h * 2 + 2, 2, LINE)
    for j in range(-int(r * 1.5) + 1, 1):
        h = r * math.sqrt(max(0, 1 - (j / (r * 1.5)) ** 2)); [dot(x + i, y + j, ramp, 3.9 - i / r * 1.4 - (j + r * 1.5) / r * .5 + (1.2 if (i * 7 + j * 5) % 11 == 0 else 0)) for i in range(-int(h), int(h) + 1)]


def drip(m, y, half, bulge, ramp, seed=1, low=3, high=10, step=10, top=4, back=False):
    """Icing that has run over an edge: a ring at y that hangs down in drops; bulge is how much lower the ring is in front."""
    dice = random.Random(seed); ends = []; a = -.5
    while a < .5: ends.append((a, dice.uniform(low, high), dice.uniform(.42, .56))); a += step / (math.pi * half) * dice.uniform(.8, 1.15)
    px = kit.im.load(); W, H = kit.im.size
    for x in range(int(m - half), int(m + half) + 1):
        u = (x + .5 - m) / half
        if abs(u) >= 1: continue
        a = math.asin(u) / math.pi; y0 = y + bulge * math.sqrt(1 - u * u); long = 1.5; mid = 0; wide = step / (math.pi * half)
        for c, n, w in ends:
            q = (a - c) / (wide * w)
            if abs(q) < 1 and n * (1 - q * q) ** .5 + 1.5 > long: long = n * (1 - q * q) ** .5 + 1.5; mid = q
        y1 = y0 + long
        for j in range(int(y0 - top), int(y1) + 1):
            t = (j - y0) / max(1, long); k = 4.7 - 1.5 * ((u + 1) / 2) ** 1.4 - mid * .9 - (1.7 if j > y1 - 1.6 else 0) + (.9 if j < y0 - top + 1.5 else 0); dot(x, j, ramp, max(1, k))
        for j in (1, 2, 3):
            q = int(y1) + j
            if 0 <= x < W and 0 <= q < H and px[x, q][3]: px[x, q] = tuple(round(v * (.60 + .11 * j)) for v in px[x, q][:3]) + (255,)


def beads(m, y, half, bulge, r=3, step=11, ramps=CANDY, drop=False, at0=0):
    n = max(1, int(math.pi * half / step)); all_ = []
    for i in range(n): a = ((i + .5) / n - .5) * math.pi * .94; all_.append((abs(a), m + math.sin(a) * half, y + bulge * math.cos(a), ramps[(i + at0) % len(ramps)]))
    for _, x, e, ramp in sorted(all_, key=lambda q: -q[0]): (gum if drop else ball)(x, e, r, ramp)


def sprinkle(points, seed=1):
    dice = random.Random(seed)
    for x, y in points: c_ = dice.choice(SPRINKLE); dx, dy = dice.choice(((2, 0), (0, 2), (1, 1), (1, -1))); b(x, y + 1, 1, 1, dark(c_, .4)); b(x + dx, y + dy + 1, 1, 1, dark(c_, .4)); b(x, y, 1, 1, c_); b(x + dx, y + dy, 1, 1, c_); (dx == 2 or dy == 2) and b(x + dx // 2, y + dy // 2, 1, 1, c_)


def soft_ear(x, y, w, h, ramp, s=1, inner=None, pattern=None, thick=5):
    """An ear without shingles: a rounded wedge with a rosy inside."""
    inner = inner or PINKC; tip = x + s * w * .20
    def at(i, j, w_, up=0):
        t = (y - j - up) / h
        if not 0 <= t <= 1: return None
        mid = x + (tip - x) * t; hw = w_ / 2 * (1 - t ** 1.5) ** .72; return (i - mid) / hw if hw > .4 and abs(i - mid) <= hw else None
    for j in range(int(y - h) - 2, int(y) + 2):
        for i in range(int(x - w), int(x + w) + thick + 2):
            u, back = at(i + .5, j + .5, w), at(i + .5 - thick * .7, j + .5, w * .96, 1); t = (y - j) / h
            if u is not None:
                k = 3.9 - u * 1.5 + t * .5; col = ramp; f = u / .58
                if abs(f) < 1 and t < .72 - abs(f) * .10: col = inner; k = 3.7 - f * .6 - (1 - t) * .5 - (1.4 if f < -.70 else 0)
                elif pattern: k += pattern(i, j)
                dot(i, j, col, k)
            elif back is not None: dot(i, j, ramp, 1.5 - (.6 if back > .7 else 0))


def outline(col=LINE):
    """One dark row round everything that is there."""
    im = kit.im; px = im.load(); W, H = im.size; todo = []
    for y in range(H):
        for x in range(W):
            if px[x, y][3] < 200 and any(0 <= x + i < W and 0 <= y + j < H and px[x + i, y + j][3] == 255 for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))): todo.append((x, y))
    for q in todo: px[q] = rgb(col)


def big_eye(x, y, r, look, shut, ring=CHOCO, lid=CREAM):
    """A window for an eye, in a frame of biscuit: large, dark and shining."""
    x, y = round(x), round(y); glass = EYE[look]; o(x, y, r + 4, r + 4, LINE)
    for j in range(-r - 3, r + 4):
        for i in range(-r - 3, r + 4):
            q = math.hypot(i, j)
            if r + .2 < q <= r + 3.2: dot(x + i, y + j, ring, 3.4 - (i + j) / r * 1.1 - (1.2 if q > r + 2.6 else 0))
            elif q <= r + .2:
                pupil = (i / (r * .62)) ** 2 + ((j - .4) / (r * .80)) ** 2 < 1; k = 3.6 - q / r * 1.3 + j / r * 1.1
                if shut and j < (r * .12 if shut == 1 else r * .66) - (abs(i) / r) ** 2 * 2: dot(x + i, y + j, lid, 4.2 - (i + j) / r * .8 - (2.2 if j > (r * .12 if shut == 1 else r * .66) - (abs(i) / r) ** 2 * 2 - 1.2 else 0))
                else: kit.im.load()[x + i, y + j] = tone(OAK, .1) if pupil else tone(glass, k)
    if not shut: g = max(3, r // 3); o(x - r * .30, y - r * .36, g * .62, g * .62, 'ffffff'); b(x + r * .22, y + r * .30, 2, 2, 'ffffff'); b(x - r * .1, y + r * .55, 2, 1, glass[4])
    if shut < 2: lamp(x, y, r * 3 if shut else r * 4)


def cat_face(m, y, gap, r, look, shut, ring, lid, k=1.0, cheek=1.0):
    [big_eye(m + a * gap, y, r, look, shut, ring, lid) for a in (-1, 1)]; [o(m + a * (gap + r * .75), y + r + 5, 5.4 * cheek, 3 * cheek, 'f08c9c') or o(m + a * (gap + r * .75) - 1, y + r + 4, 2.4 * cheek, 1.2 * cheek, 'ffc6cc') for a in (-1, 1)]
    e = y + r - 1; nose(m, e, 1.05 * k); l([(m, e + 5 * k), (m, e + 8 * k)], LINE, 2); [kit.d.arc((m + a * 5 * k - 5 * k, e + 3 * k, m + a * 5 * k + 5 * k, e + 11 * k), 20, 160, fill='#' + LINE, width=2) for a in (-1, 1)]


def sweet_door(m, low, w, h, ring=CREAM, slab=CHOCO):
    """A bar of chocolate in a ring of icing, with a flap for cats."""
    r = w / 2; ins = lambda x, y, g: (abs(x) <= r + g and (y <= h - r or math.hypot(x, y - (h - r)) <= r + g)) and y >= 0
    for j in range(-1, int(h) + 7):
        for i in range(-int(r) - 7, int(r) + 8):
            x, y = i, j
            if ins(x, y, 0): v = (h - j) ; sq = (i + int(r)) % (int(r)) if r else 0; f = (h - j) % 9; dot(m + i, low - 1 - j, slab, 3.6 - i / r * .5 + (1.2 if sq == 1 or f == 1 else 0) - (1.6 if sq == 0 or f == 0 else 0))
            elif ins(x, y, 5): dot(m + i, low - 1 - j, ring, 0.2 if not ins(x, y, 4) or ins(x, y, 1) and not ins(x, y, 0) else 4.6 - i / r * .7 - ((i + j) % 5 == 0) * 1.2)
    o(m + r - 3, low - h * .42, 1.6, 1.6, 'ffe07c'); flap(m, low, '7a3c28'); print_(m, low - h + 8, 1.3, 'ffd860')


def pane(x, y, w, h, ramp=CREAM, blooms=None, seed=1):
    """A lit window under a hood of icing."""
    window(x, y, w, h, True, None, blooms, arch=True); c = x + w / 2 - .5
    for i in range(-int(w / 2) - 3, int(w / 2) + 4):
        t = i / (w / 2 + 3); e = y - 3 + 5 * t * t * 1.6; long = 3 + (2 if (i + seed) % 6 in (0, 1, 2) else 0); [dot(c + i, e + j, ramp, 4.8 - t * .8 - (2.4 if j == long - 1 or j == 0 and False else 0)) for j in range(long)]; dot(c + i, e - 1, [LINE] * 7, 0)


def cane(x0, y0, x1, y1, w=6, ramp=BERRY):
    """A stick of rock, white and red."""
    n = max(1, int(math.hypot(x1 - x0, y1 - y0))); ux, uy = (x1 - x0) / n, (y1 - y0) / n
    for g in (1, 0):
        for a in range(-g, n + 1 + g):
            for e in range(-w * 2 - 2 * g, w * 2 + 1 + 2 * g):
                q = e / 4
                if abs(q) > w / 2 + g: continue
                x, y = x0 + ux * a - uy * q, y0 + uy * a + ux * q
                if g: dot(x, y, [LINE] * 7, 0)
                else: dot(x, y, ramp if ((a + q * .9) // 4) % 2 else CREAM, 4.4 - q / w * 2.6 if ((a + q * .9) // 4) % 2 == 0 else 3.6 - q / w * 2.2)


def bell_(x, y): o(x, y, 6, 6, OAK[0]); o(x, y, 5, 5, 'd89a2c'); o(x - 1, y - 1, 3.4, 3.4, 'fbd968'); b(x - 3, y - 3, 2, 2, 'fff8d0'); b(x - 5, y + 1, 10, 1, '8a5a14'); b(x - 1, y + 2, 2, 3, OAK[0]); lamp(x, y, 26)
def paws_(m, g, gap, col=CREAM):
    for s in (-1, 1): x = m + s * gap; ball(x, g - 5, 10, col, 6.4); [b(x + a, g - 4, 1, 4, col[1]) for a in (-3, 3)]


def collar_(m, y, half, ramp, bulge=5, bell=True):
    for x in range(int(m - half) - 1, int(m + half) + 2):
        u = (x + .5 - m) / (half + 1)
        if abs(u) >= 1: continue
        e = y + bulge * math.sqrt(1 - u * u); [dot(x, e + j, [LINE] * 7 if j in (0, 8) else ramp, 4.4 - 2 * ((u + 1) / 2) - j * .16 + (.8 if j == 1 else 0) - (1.3 if (x - round(m)) % 12 == 0 else 0)) for j in range(9)]
    if bell: bell_(m, y + bulge + 11)


def end_(name, m, G, wide, blooms, left=None, right=None):
    """The outline, and what stands beside the house."""
    outline(); w = kit.im.width; left and left(); right and right(); shade(m + 6, G + 2, wide, 6); finish(name, m, G)


def lolly(x, g, r, ramp, h=0, small=False):
    """A lollipop as high as a lamp."""
    h = h or r * 3; b(x - 2, g - h, 5, h, LINE); b(x - 1, g - h, 3, h, 'fff6e8'); b(x + 1, g - h, 1, h, 'd8b8b0'); y = g - h; o(x, y, r + 1, r + 1, LINE)
    for j in range(-r, r + 1):
        for i in range(-r, r + 1):
            q = math.hypot(i, j)
            if q <= r: turn = (math.atan2(j, i) / math.tau + q / r * .9) * 5; dot(x + i, y + j, ramp if turn % 1 < .5 else CREAM, 4.4 - (i + j) / r * 1.0 - (1.4 if q > r - 1.2 else 0))
    o(x - r * .4, y - r * .45, r * .22, r * .16, 'ffffff')


# ---- six of them -----------------------------------------------------------------------------------------------------------------------
W_, G_, M_ = 136, 156, 64                                                            # the picture, the ground, the middle


def cupcake(f):
    """Strawberry cream on a pleated cup, a cherry on the top."""
    begin(W_, G_ + 12); random.seed(5); m, G = M_, G_; low = G - 4; top = 24; line = 98; tail(m + 34, G - 14, 76, CREAM, 1, 13, BERRY, .9)
    [soft_ear(m + s * 24, 56, 28, 40, PINKC, s, LILAC, thick=4) for s in (-1, 1)]
    fy = 66
    def half(y): t = (y - top) / (line - top); return (47 * min(1, 1.02 * max(0, t) ** .52)) * (1 if t < .90 else 1 - (t - .9) * 1.6)
    def cream(u, a, e, x, y):
        calm = max(0, min(1, 2.6 - 2.2 * math.hypot((x - m) / 36, (y - fy - 4) / 24))); r = ((y + u * 7) / 15.5) % 1; return PINKC, (1 - calm) * (-1.5 if r < .10 else .5 if r < .3 else 0), (1 - calm) * (r - .5) * 1.7
    cup = lambda y: 40 - (y - line) * .15
    def paper(u, a, e, x, y): n = (a * 26) % 1; return (MINT if int(a * 26 + 40) % 2 else CREAM), .5 - n * 1.3 - (1.6 if n < .14 else 0) + (.8 if e < 3 else 0), 0
    turned(m, line - 5, low, cup, paper); turned(m, top, line, half, cream); drip(m, line - 6, 45, 4, PINKC, 3, 2, 8, 12, 5)
    sprinkle([(m + dx, top + dy) for dx, dy in ((-10, 12), (7, 8), (18, 17), (-22, 24), (3, 19), (30, 34), (-35, 40), (38, 54), (-41, 58), (-7, 27), (12, 29), (-38, 72), (40, 70), (24, 74), (-22, 72))], 4)
    ball(m, top - 4, 8, BERRY); b(m - 4, top - 9, 3, 2, 'fff0e4'); l([(m, top - 12), (m + 4, top - 18), (m + 9, top - 20)], CHOCO[2], 2)
    cat_face(m, fy, 19, 10, 'green', f, CHOCO, PINKC); [pane(m + a - 5, line + 16, 10, 13, CREAM, ['ffffff', 'ffd45c']) for a in (-25, 25)]; sweet_door(m, low + 1, 19, 34); bell_(m, line + 7); steps(m, low + 1, 26, 2); outline(); whiskers(m - 40, m + 40, fy + 11, 12); paws_(m, G + 5, 28, CREAM)
    end_('ph_cap0-%d' % f, m, G, 54, None, lambda: gum(m - 52, G + 4, 6, LEMON), lambda: (gum(m + 53, G + 5, 5, MINT), gum(m + 62, G + 4, 6, BERRY)))


def macaron(f):
    """Two shells the colour of violets, cream between them."""
    begin(W_, G_ + 12); random.seed(6); m, G = M_, G_; low = G - 4; tail(m + 36, G - 14, 78, LILAC, 1, 13, CREAM, .9); [soft_ear(m + s * 25, 52, 29, 38, LILAC, s, PINKC, thick=4) for s in (-1, 1)]
    wall = lambda u, a, e, x, y: (CREAM, (-1.1 if (int(a * 40 + 60) % 4 == 0) else 0) - e * .012, 0); turned(m, 100, low, lambda y: 40 - max(0, y - low + 16) * .16, wall)
    [cane(m + a, 112, m + a, low - 1, 5, BERRY) for a in (-37, 37)]
    foot = lambda ramp: lambda u, a, e, x, y: (ramp, (noise(a * 60, y / 1.6, 4) - .5) * 3.6 - .3, 0)
    skin = lambda u, a, e, x, y: (LILAC, (noise(x / 1.6, y / 1.6, 8) - .5) * .8, 0)
    turned(m, 97, 107, lambda y: 47 - max(0, y - 101) * 1.1, skin); turned(m, 91, 98, lambda y: 47 + (.8 if y < 95 else 0), foot(LILAC)); turned(m, 83, 92, lambda y: 44 + 2 * math.sin((y - 83) / 9 * math.pi), lambda u, a, e, x, y: (CREAM, (noise(a * 30, 2, 3) - .5) * 1.2, 0)); turned(m, 77, 84, lambda y: 47 + (.8 if y > 79 else 0), foot(LILAC))
    turned(m, 22, 78, lambda y: 47 * math.sqrt(max(0, 1 - max(0, (62 - y) / 40) ** 2.1)), skin)
    o(m - 20, 34, 8, 3, LILAC[6]); cat_face(m, 56, 19, 10, 'amber', f, CREAM, LILAC); [ball(m + a, 24 - (a == 0) * 4, 4 if a else 5, q) for a, q in ((-9, BERRY), (9, SKY), (0, LEMON))]
    [pane(m + a - 5, 118, 10, 13, PINKC, ['d8a8f0', 'ffffff']) for a in (-23, 23)]; sweet_door(m, low + 1, 19, 34, PINKC, ['221338', '3c2458', '5c3a80', '7c56a4', '9f7cc6', 'c6a8e4', 'eedcff']); bell_(m, 106); steps(m, low + 1, 26, 2); outline(); whiskers(m - 43, m + 43, 66, 11); paws_(m, G + 5, 28)
    def pile(): [ball(m - 53, G + 1 - i * 6, 7, q, 3.4) for i, q in enumerate((PINKC, MINT, LEMON))]
    end_('ph_cap1-%d' % f, m, G, 54, None, pile, lambda: gum(m + 58, G + 4, 6, LILAC))


def icecream(f):
    """A scoop of vanilla that wears its cone for a hat."""
    begin(W_, G_ + 18); random.seed(7); m, G = M_, G_ + 6; low = G - 4; tail(m + 34, G - 14, 74, CREAM, 1, 13, MINT, .9)
    def waffle(k=6.0): return lambda u, a, e, x, y: (WAFFLE, (-1.7 if (a * 60 + y * .55) % k < 1.1 or (a * 60 - y * .55) % k < 1.1 else .5 if (a * 60 + y * .55) % k < 2.2 else 0), 0)
    turned(m, 104, low, lambda y: 41 - (y - 104) * .13, waffle(7)); turned(m, 104, 111, lambda y: 44, waffle(7))
    fy = 74; berries = [(m + dx, 74 + dy) for dx, dy in ((-34, -8), (33, 12), (-30, 20), (18, 28), (-8, 30), (34, -10))]
    turned(m, 40, 106, lambda y: 46 * math.sqrt(max(0, 1 - ((y - 78) / 40) ** 2)) if y < 78 else 46 - (y - 78) * .05, lambda u, a, e, x, y: (PINKC, (noise(x / 4, y / 3, 6) - .5) * 1.1 * (0 if math.hypot((x - m) / 32, (y - fy) / 20) < .8 else 1), 0)); drip(m, 98, 46, 4, PINKC, 9, 4, 11, 13, 6)
    [soft_ear(m + s * 29, 66, 27, 40, PINKC, s, CREAM, thick=4) for s in (-1, 1)]
    turned(m, 3, 48, lambda y: (y - 1) * .50, waffle(6)); turned(m, 42, 52, lambda y: 25 + 2 * math.sin((y - 42) / 10 * math.pi), lambda u, a, e, x, y: (CREAM, (noise(a * 26, 1, 4) - .4) * 1.4, 0)); drip(m, 49, 25, 3, CREAM, 5, 2, 6, 9, 3)
    [o(x, y, 2.4, 1.8, BERRY[2]) or b(x - 1, y - 1, 1, 1, BERRY[4]) for x, y in berries]; cat_face(m, fy, 19, 10, 'blue', f, WAFFLE, PINKC); [pane(m + a - 5, 123, 10, 13, CREAM, ['f27c8c', 'ffffff']) for a in (-25, 25)]; sweet_door(m, low + 1, 19, 34, CREAM, SKY); bell_(m, 110); steps(m, low + 1, 26, 2); outline(); whiskers(m - 42, m + 42, fy + 10, 12); paws_(m, G + 5, 28)
    end_('ph_cap2-%d' % f, m, G, 54, None, lambda: lolly(m - 54, G + 4, 8, BERRY, 26), lambda: gum(m + 56, G + 4, 6, SKY))


def layers(f):
    """Three tiers, mint and rose, strawberries on the top."""
    begin(W_ + 4, G_ + 14); random.seed(8); m, G = M_ + 2, G_ + 2; low = G - 4; tail(m + 38, G - 14, 74, MINT, 1, 13, CREAM, .9)
    seam_ = lambda ramp, lines=(): lambda u, a, e, x, y: (ramp, (noise(x / 2, y / 2, 3) - .5) * .5 - (.5 if any(abs(y - q) < 1 for q in lines) else 0), 0)
    turned(m, 100, low, lambda y: 47, seam_(MINT)); [soft_ear(m + s * 25, 46, 29, 33, PINKC, s, CREAM) for s in (-1, 1)]
    turned(m, 40, 100, lambda y: 40, seam_(PINKC)); o(m, 40, 40, 6, LINE); o(m, 39, 39, 5, CREAM[4]); drip(m, 37, 40, 5, CREAM, 4, 4, 12, 11, 5)
    beads(m, 37, 32, 3, 5, 13, [BERRY]); [b(x, 37 + e, 1, 1, 'ffe8b0') for x in range(int(m - 34), int(m + 35), 4) for e in (0, 3)]; ball(m, 29, 7, BERRY, 8); [b(m + a, 27 + e, 1, 1, 'ffe8b0') for a, e in ((-3, 0), (2, 2), (-1, 5), (3, -3))]; poly([(m - 6, 21), (m, 24), (m + 6, 21), (m + 2, 26), (m - 2, 26)], MINT[1])
    drip(m, 95, 47, 6, CREAM, 12, 3, 10, 12, 6); beads(m, 96, 47, 6, 3, 12)
    cat_face(m, 64, 18, 10, 'copper', f, CREAM, PINKC); [pane(m + a - 5, 122, 10, 13, CREAM, ['ffd2d8', 'f27c8c']) for a in (-29, 29)]; sweet_door(m, low + 1, 19, 34, CREAM); bell_(m, 108); steps(m, low + 1, 26, 2); outline(); whiskers(m - 37, m + 37, 74, 13); paws_(m, G + 5, 30)
    end_('ph_cap3-%d' % f, m, G, 58, None, lambda: ball(m - 56, G, 6, BERRY, 7), lambda: gum(m + 60, G + 4, 6, PINKC))


def pudding(f):
    """Custard, turned out of its cup, with caramel on it."""
    begin(W_ + 6, G_ + 12); random.seed(10); m, G = M_ + 4, G_; low = G - 5; tail(m + 40, G - 16, 74, CARAMEL, 1, 13, CUSTARD, .9); [soft_ear(m + s * 23, 48, 29, 34, CARAMEL, s, PINKC) for s in (-1, 1)]
    half = lambda y: 35 + (y - 40) * .115 if y > 46 else 35 * math.sqrt(max(0, 1 - ((46 - y) / 10) ** 2)) + .1
    turned(m, 38, low, half, lambda u, a, e, x, y: (CUSTARD, .2 + (noise(x / 9, y / 9, 3) - .5) * .5 - (.35 if (a * 22) % 1 < .12 else 0), 0)); turned(m, 36, 50, half, lambda u, a, e, x, y: (CARAMEL, .2, 0)); drip(m, 48, 37, 4, CARAMEL, 6, 3, 13, 12, 8); o(m - 16, 41, 9, 2, CARAMEL[6]); o(m - 5, 40, 2, 1, CARAMEL[6])
    for i, (r, y) in enumerate(((13, 35), (10, 28), (6, 22))): turned(m, y - 5, y + 3, lambda q, r=r, y=y: r * math.sqrt(max(0, 1 - ((q - y + 1) / 5) ** 2)), lambda u, a, e, x, y: (CREAM, (.7 if (a * 14 + y * .2) % 1 < .5 else -.7), 0))
    ball(m, 15, 5, BERRY); l([(m, 10), (m + 3, 5), (m + 7, 3)], CHOCO[2], 2)
    cat_face(m, 72, 19, 10, 'amber', f, CARAMEL, CUSTARD); collar_(m, 92, half(96), BERRY, 5, True); [pane(m + a - 5, 121, 10, 13, CARAMEL, ['ffffff', 'f27c8c']) for a in (-27, 27)]; sweet_door(m, low + 1, 19, 33, CREAM); steps(m, low + 1, 26, 2); outline(); whiskers(m - 37, m + 37, 82, 12); paws_(m, G + 5, 29, CUSTARD)
    end_('ph_cap5-%d' % f, m, G, 58, None, lambda: gum(m - 58, G + 4, 6, PINKC), lambda: (gum(m + 58, G + 5, 5, CARAMEL), gum(m + 66, G + 4, 5, MINT)))


def eclair(f):
    """It lies down, as cats do. Chocolate above, custard inside."""
    CW, G = 214, 124; begin(CW, G + 12); random.seed(9); HX, HY, R_ = 54, 70, 43; x0, x1 = HX, 184; low = G - 3; y0 = 50; tail(x1 - 10, G - 26, 74, CHOCO, 1, 13, CREAM, .9)
    bun_ = lambda y: 1
    for y in range(y0, low):
        for x in range(x0, x1):
            h = (low - y0) / 2 + 2; cy = y0 + h; v = (y + .5 - cy) / h; cap = x1 - 30; past = max(0, (x - cap) / 30)
            if past ** 2.2 + abs(v) ** 2.6 > 1: continue
            wave = 3 * math.sin(x * .20) + 2 * math.sin(x * .47 + 1); cut = y0 + 27 + wave * .8; mid = 80
            if y < cut: ramp, k = CHOCO, 3.2 - v * 1.5 - past * 1.4 + (1.9 if abs(v + .70 - past * .2) < .07 and x % 37 > 6 else 0) - (1.2 if y > cut - 2 else 0)
            elif y < mid + 5: ramp, k = CREAM, 4.4 - past * 1.3 - (1.7 if y < cut + 3 else 0) - (1.3 if (x + int(3 * math.sin(y * .3))) % 13 == 0 else 0)
            else: ramp, k = BUN, 3.5 - (y - mid) / 40 * 1.5 - past * 1.3 + (noise(x / 5, y / 4, 4) - .5) * 1.3 + (.9 if y < mid + 7 else 0)
            dot(x, y, ramp, max(.6, k + (BAYER4[y & 3][x & 3] / 16 - .47) * .5))
    sprinkle([(x, y0 + 5 + (x * 7) % 15) for x in range(104, 176, 6)], 3)
    for x in (112, 138, 162): ball(x, 82, 8, CARAMEL); o(x, 82, 5.6, 5.6, LINE); o(x, 82, 4.8, 4.8, GLOW[3]); o(x - 1, 81, 2.6, 2.6, GLOW[5]); b(x, 77, 1, 11, CARAMEL[1]); b(x - 5, 82, 11, 1, CARAMEL[1]); lamp(x, 82, 24)
    [soft_ear(HX + s * 24, HY - R_ + 17, 30, 33, CHOCO, s, PINKC) for s in (-1, 1)]
    half = lambda y: R_ * math.sqrt(max(0, 1 - ((y - HY) / R_) ** 2)) if y < HY else R_ - 3 * max(0, (y - low + 12) / 12) ** 2
    turned(HX, HY - R_, low, half, lambda u, a, e, x, y: (BUN, (noise(x / 5, y / 4, 7) - .5) * 1.0, 0)); turned(HX, HY - R_, HY - 16, half, lambda u, a, e, x, y: (CHOCO, .5, 0)); drip(HX, HY - 20, half(HY - 14), 5, CHOCO, 4, 2, 8, 12, 7); o(HX - 18, HY - 33, 8, 2.6, CHOCO[6]); sprinkle([(HX + a, HY + e) for a, e in ((-9, -34), (4, -37), (15, -31), (24, -26), (-27, -24), (-2, -29))], 6)
    cat_face(HX, HY - 1, 19, 10, 'green', f, CREAM, BUN); sweet_door(HX, low + 1, 18, 27, CREAM, BERRY); steps(HX, low + 1, 24, 2); outline(); whiskers(HX - 39, HX + 39, HY + 9, 11); paws_(HX, G + 5, 26); bell_(HX + 18, low - 20)
    [pane(x, 96, 11, 12, PINKC, ['ffffff', 'ffd45c', 'f27c8c']) for x in (108, 142)]; end_('ph_cap4-%d' % f, HX, G, 60, None, None, lambda: (gum(x1 + 6, G + 4, 6, LEMON), gum(98, G + 5, 5, BERRY), shade(150, G + 2, 46, 6)))


def capsules():
    for f in range(3): cupcake(f); macaron(f); icecream(f); layers(f); eclair(f); pudding(f)


# ---- the teapot ------------------------------------------------------------------------------------------------------------------------
def pipe(points, ramp, line=True, gold=None):
    """A bent round bar through points of x, y, half width."""
    pts = []
    for i in range(len(points) - 1):
        a, b_, c, d_ = points[max(0, i - 1)], points[i], points[i + 1], points[min(len(points) - 1, i + 2)]
        for q in range(16): t = q / 16; pts.append(tuple(.5 * (2 * b_[n] + (c[n] - a[n]) * t + (2 * a[n] - 5 * b_[n] + 4 * c[n] - d_[n]) * t * t + (3 * b_[n] - a[n] - 3 * c[n] + d_[n]) * t ** 3) for n in range(3)))
    pts.append(points[-1])
    for i, (x, y, r) in enumerate(pts):
        for j in range(-int(r) - 2, int(r) + 3):
            for k_ in range(-int(r) - 2, int(r) + 3):
                q = math.hypot(k_, j)
                if q <= r + 1.2 and kit.im.load()[max(0, min(kit.im.width - 1, round(x) + k_)), max(0, min(kit.im.height - 1, round(y) + j))][3] < 200: dot(x + k_, y + j, [LINE] * 7, 0)
    for i, (x, y, r) in enumerate(pts):
        for j in range(-int(r) - 1, int(r) + 2):
            for k_ in range(-int(r) - 1, int(r) + 2):
                if math.hypot(k_, j) <= r: q = (k_ * .62 + j * .78) / r; dot(x + k_, y + j, gold if gold and gold[1](i / len(pts)) else ramp, 4.6 - (q + 1) * 1.15) if not gold or not gold[1](i / len(pts)) else dot(x + k_, y + j, gold[0], 4.2 - (q + 1) * 1.3)
    return pts


def flower(x, y, r, ramp, heart=LEMON):
    for i in range(6): t = i * math.pi / 3 + .3; o(x + math.cos(t) * r * .62, y + math.sin(t) * r * .56, r * .46, r * .44, ramp[1])
    for i in range(6): t = i * math.pi / 3 + .3; o(x + math.cos(t) * r * .58 - .4, y + math.sin(t) * r * .52 - .5, r * .38, r * .36, ramp[3 + (i in (3, 4))])
    o(x, y, r * .26, r * .26, heart[1]); o(x - .4, y - .4, r * .18, r * .18, heart[4])


def teapot():
    """The Pouring Pot: it stands on a pavilion of cake, sleeps, and pours. How bright the water is lies in it as in hills.cascade(); WorldFlow.shader makes it run."""
    from wilds import still
    W, H = 256, 262; begin(W, H); random.seed(44); G = 246; m = 104; low = G - 3
    # the handle is a tail, the spout looks up like a neck
    pipe([(42, 146, 9), (20, 152, 9), (8, 130, 9), (14, 100, 8.4), (34, 92, 8), (46, 104, 7)], CHINA, gold=(MOON, lambda t: .46 < t < .52 or .70 < t < .75 or t > .95))
    spout = pipe([(160, 158, 20), (190, 146, 16), (204, 118, 12), (214, 92, 9), (230, 86, 8)], CHINA, gold=(MOON, lambda t: t > .94 or .60 < t < .64))
    # the pavilion
    turned(m, 196, low, lambda y: 58, lambda u, a, e, x, y: (PINKC, (noise(x / 3, y / 3, 2) - .5) * .4, 0)); turned(m, low - 7, low, lambda y: 61, lambda u, a, e, x, y: (CREAM, -.6 - ((a * 24 + (y // 4) * .5) % 1 < .12) * 1.4, 0))
    turned(m, 180, 197, lambda y: 62 + 4 * math.sin((y - 180) / 17 * math.pi), lambda u, a, e, x, y: (CREAM, .3 if y < 186 else -.2, 0)); drip(m, 190, 65, 6, CREAM, 8, 4, 11, 12, 7); beads(m, 184, 62, 5, 4, 13, drop=True)
    [cane(m + a, 204, m + a, low - 2, 6) for a in (-54, -22, 22, 54)]; [pane(m + a - 6, 212, 12, 17, MINT, ['ffffff', 'f27c8c', 'ffd45c'], 2) for a in (-38, 38)]; sweet_door(m, low + 1, 24, 35, MINT); steps(m, low + 1, 32, 3)
    # the pot
    def half(y): t = (y - 124) / 60; return 72 * max(0, 1 - abs(t) ** 2.4) ** .5 if y > 124 else 72 * max(.0, 1 - (abs((y - 124) / 66)) ** 2.3) ** .5
    [soft_ear(m + s * 42, 104, 42, 60, CHINA, s, PINKC, thick=6) for s in (-1, 1)]
    turned(m, 78, 184, half, lambda u, a, e, x, y: (CHINA, 0, 0)); turned(m, 176, 184, lambda y: 40 + (y - 176) * .8, lambda u, a, e, x, y: (MOON, 0, 0))
    # the lid
    turned(m, 52, 80, lambda y: 40 * math.sqrt(max(0, 1 - ((80 - y) / 28) ** 2)) + 2, lambda u, a, e, x, y: (CHINA, 0, 0)); turned(m, 76, 86, lambda y: 47 + (1 if 78 < y < 83 else 0), lambda u, a, e, x, y: (MOON, -.2, 0)); ball(m, 46, 8, MOON); b(m - 4, 41, 3, 3, 'fffbe8'); [ball(m + a, 52, 4, MOON) for a in (-7, 7)]
    for a in range(-5, 6): x = m + a * 11.4; e = 95 + 6 * math.sqrt(max(0, 1 - (a / 6.4) ** 2)); kit.d.arc((x - 6, e - 4, x + 6, e + 5), 0, 180, fill='#d09c38', width=1); b(x - 6, e - 1, 2, 2, 'f4cc60')
    # sleeping face
    fy = 122
    for s in (-1, 1):
        kit.d.arc((m + s * 26 - 13, fy - 12, m + s * 26 + 13, fy + 8), 14, 166, fill='#' + LINE, width=4); [l([(m + s * 26 + a, fy + 6 - abs(a) * .22), (m + s * 26 + a * 1.35, fy + 11 - abs(a) * .25)], LINE, 2) for a in (-9, 0, 9)]; o(m + s * 42, fy + 14, 9, 5, 'f4a0ac'); o(m + s * 42 - 2, fy + 13, 4, 2, 'ffd0d2')
    nose(m, fy + 9, 1.8); l([(m, fy + 17), (m, fy + 22)], LINE, 2); [kit.d.arc((m + a * 8 - 8, fy + 14, m + a * 8 + 8, fy + 27), 20, 160, fill='#' + LINE, width=2) for a in (-1, 1)]
    for s, xs in ((-1, (-52, -40, -30, -60)), (1, (52, 40, 30, 60))):
        for i, (x, y, r, q) in enumerate(((xs[0], 146, 8, PINKC), (xs[1], 158, 9, LILAC), (xs[2], 146, 6, SKY), (xs[3], 134, 5, LEMON), (xs[2] - s * 8, 161, 6, CARAMEL))): [o(m + x + a, y + e, 4, 2, MINT[1 + (a > 0)]) for a, e in ((-r, 2), (r, -1))]; flower(m + x, y, r, q)
    [flower(m + a, 66, 5, q) for a, q in ((-20, PINKC), (20, LILAC), (0, SKY))]
    outline(); [(l([(m + s * 60, fy + 8 + i * 6), (m + s * 84, fy + 2 + i * 8)], LINE, 3), l([(m + s * 60, fy + 7 + i * 6), (m + s * 83, fy + 1 + i * 8)], MOON[4])) for s in (-1, 1) for i in range(3)]
    # what it pours
    lip = 88
    for y in range(lip, G - 3 + 3):
        t = (y - lip) / (G - lip); mid = 235 + 7 * math.sqrt(t) - 3; w = 7 + 5 * t
        for x in range(int(mid - w), int(mid + w) + 1): e = abs(x - mid) / w; still(x, y + (round(2 * math.sin(x * .8)) if y > G - 6 else 0), 4 if y < lip + 4 else 1.5 + .9 * math.sin((x - mid) * .62 + .6) - (e > .86))
    [ball(x, y, r, q, r * .74) for x, y, r, q in ((222, G - 4, 6, PINKC), (249, G - 5, 6, MINT), (226, G + 4, 5, LEMON), (246, G + 4, 5, LILAC))]
    paws_(m, G + 6, 40); shade(m, G + 2, 74, 8); finish('pt_teapot', m, G)


def garden_sweets():
    """What stands about between them."""
    for i, (r, ramp, h) in enumerate(((11, BERRY, 44), (9, MINT, 36), (10, LILAC, 40))): begin(28, h + 22); shade(14, h + 15, 9, 3); lolly(14, h + 14, r, ramp, h); keep('pt_lolly%d' % i, 14, h + 15)
    begin(40, 74); g = 68; shade(14, g, 9, 3); cane(13, 18, 13, g, 6); [cane(13 + 8 - 8 * math.cos(t), 18 - 8 * math.sin(t), 13 + 8 - 8 * math.cos(t + .5), 18 - 8 * math.sin(t + .5), 6) for t in (0, .5, 1.0, 1.5, 2.0, 2.5)]; l([(29, 18), (29, 25)], LINE); o(29, 31, 6, 7, LINE); o(29, 31, 5, 6, GLOW[2]); o(28, 30, 3.4, 4, GLOW[4]); b(25, 24, 9, 2, MOON[3]); lamp(29, 31, 44); keep('pt_cane', 13, g)
    begin(50, 46); g = 40; shade(25, g, 18, 4); o(25, g - 16, 17, 17, LINE)                                 # a doughnut to sit in
    for j in range(-16, 17):
        for i in range(-16, 17):
            q = math.hypot(i, j)
            if 5 < q <= 16: s = (q - 10.5) / 5.5; k = 2.1 + 3.3 * lit_(i / q * s, j / q * s, math.sqrt(max(0, 1 - s * s))); dot(25 + i, g - 16 + j, PINKC if q < 14 + 1.4 * math.sin(math.atan2(j, i) * 7) else BUN, k)
    o(25, g - 16, 5, 5, LINE); sprinkle([(25 + 10 * math.cos(t), g - 16 + 10 * math.sin(t)) for t in (q * .7 for q in range(9))], 7); keep('pt_donut', 25, g)
    begin(60, 22); g = 18; shade(30, g, 26, 3); [gum(6 + i * 12, g, 5, CANDY[i]) for i in range(5)]; keep('pt_gums', 30, g)


def iced(q, seed=1, ramp=CREAM, beads_=True, at=(0, 1), long=(3, 9)):
    """Icing on the ridge and along the eaves of a roof that is there already, and sweets on the ridge."""
    dice = random.Random(seed * 13); tall = q.eave + 3 - q.ridge; n = round(q.w); run = []; x = 0
    while x < n: w = dice.randint(8, 13); run.append((x, w, dice.uniform(*long))); x += w
    for x0, w, deep in run:
        for i in range(w):
            a = x0 + i
            if a >= n or not at[0] <= a / n <= at[1]: continue
            e = 4 + deep * math.sqrt(max(0, 1 - ((i + .5 - w / 2) / (w / 2)) ** 2)); sag = 3 * math.sin(math.pi * a / n)
            for j in range(-3, int(e) + 1): x, y = q.slope.to(a, j); dot(x, y + sag, ramp, 5.2 - a / n * 1.2 - (2.0 if j > e - 1.4 else 0) - (1 if j == -3 else 0))
            x, y = q.slope.to(a, e + 1); dot(x, y + sag, ramp, .4)
            d_ = deep * .8 * math.sqrt(max(0, 1 - ((i + .5 - w / 2) / (w / 2)) ** 2)) + 2; x, y = q.slope.to(a, tall)
            for j in range(-3, int(d_) + 1): dot(x, y + j, ramp, 4.9 - a / n * 1.2 - (2.2 if j >= int(d_) - 1 else 0))
            dot(x, y + int(d_) + 1, ramp, .4)
    if beads_:
        k = int(n / 13)
        for i in range(1, k):
            a = i * n / k
            if .24 < a / n < .76: x, y = q.slope.to(a, -2); gum(x, y + 3 * math.sin(math.pi * a / n), 3.4, CANDY[(i + seed) % len(CANDY)])


def everything(): capsules(); teapot(); garden_sweets()


if __name__ == '__main__': everything(); look(sys.argv[1] if len(sys.argv) > 1 else 'paw_sweets.png', sys.argv[2:])
