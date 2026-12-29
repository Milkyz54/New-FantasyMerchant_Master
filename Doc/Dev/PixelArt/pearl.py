"""Pearlmere, the merfolk's city on the back of a sleeping whale: houses, palace, things in the streets, the ground they stand on and the light
that falls through the water. No outline round anything, light from the upper left, windows always warm.

Run from this folder with Pillow installed:  python3 pearl.py [names]   shows them;   python3 pearl.py pack   writes PearlTown and PearlThings;
python3 pearl.py ground   writes Pearl_Ground.png (about two minutes)."""
import math, os, random, sys, tempfile
from PIL import Image, ImageDraw, ImageFilter
import kit, longblue, vista as v
from clay import noise
from kit import b, l, lamp, mix, o, poly
from vista import clip, hx, lerp

STONE = '1c2c44 2f4660 4a667c 6f8a96 9aaea8 c9cfb6 efe6c4'
MARBLE = '3a4668 5a6c92 8294b4 a8b8cc ccd6d8 eae8d8 fffaea'
SUNK = '0e1a30 1c2c44 2f4660 40586e 5a7484 7c93a0'
ROOF = dict(rose='4a1838 7a2a4c a84460 cf6a74 eb9a90 fcd0b4 fff0dc', teal='0e3440 185258 2a7674 4a9c8c 7cc4a4 bce6c4 ecfae0', gold='5a3014 8a5420 b98030 dfae4a f6d67c fff4c0', violet='2a1c4c 463070 6a4c98 9070bc b89cd8 e2cef0 fbf0ff',
            coral='5a1c1c 8e3428 c05838 e2845a f6b088 ffdcb8', pearl='4c4a6c 767494 a09cb4 c4c0cc e2dcdc fffaf0', wood='1c0f12 3a2018 5e3826 875534 b07c4c dcae74', kelp='0c2c28 1a4c38 2f7048 58964c 94bc58 d2de84', aqua='143a5c 1e5a80 2f86a4 58b4c0 9adcd4 dcfaec')
LIT, GOLD = 'ffd27a', 'dfae4a'


def new(w, h, seed=1): kit.begin(w, h); random.seed(seed)


def paint(fn, x0, y0, x1, y1, tones):
    px, w, h = v.pen(); t_ = v.ramp(tones); n = len(t_)
    for y in range(max(0, int(y0)), min(h, int(y1) + 1)):
        for x in range(max(0, int(x0)), min(w, int(x1) + 1)):
            t = fn(x, y)
            if t is not None: px[x, y] = t_[int(clip(t, 0, .999) * n)] + (255,)


# ---- what the houses are made of --------------------------------------------------------------------------------------------------------------
def wall(x0, x1, y0, g, seed, tones=STONE, size=11): v.wall(x0, x1, y0, g, tones, seed, size, light=lambda x, y: .18 - (x - x0) / (x1 - x0) * .36 - (.24 if y < y0 + 6 else 0) - (.12 if y > g - 5 else 0))


def scallop(cx, g, rx, ry, tones, ribs=9, seed=0, pearls=True):
    """A shell for a roof: ribs, rows of growth, a pale lip and pearls at the ends of the ribs."""
    def f(x, y):
        i, j = (x - cx) / rx, (g - y) / ry
        if j < 0: return None
        a = math.atan2(j, i); r = math.hypot(i, j); s = abs(math.sin(a * ribs)); edge = 1 + .05 * s
        if r > edge: return None
        t = .70 - i * .30 - .26 * (s < .26) - .10 * (s < .42) + .12 * (s > .82) - .13 * (int(r * 9) % 3 == 2) + (noise(x * .45, y * .45, seed) - .5) * .16 - (.20 if j < .10 else 0)
        if r > edge - .07: t += .22
        elif r > edge - .11: t -= .16
        return t
    paint(f, cx - rx - 4, g - ry - 5, cx + rx + 4, g, tones)
    if pearls:
        for k in range(ribs):
            a = math.pi * (k + .5) / ribs; x, y = cx + math.cos(a) * rx * 1.05, g - math.sin(a) * ry * 1.05; pearl(x, y, 2 if rx > 40 else 1.4)


def pearl(x, y, r):
    o(x, y, r, r, 'a89cc0'); o(x - .4, y - .4, r - .6, r - .6, 'e8dfe8'); b(x - r * .5, y - r * .6, max(1, r * .6), max(1, r * .6), 'ffffff')


def conch(cx, g, w, h, tones, seed=0):
    """A pointed shell that winds upwards."""
    def f(x, y):
        k = (g - y) / h
        if k < 0 or k > 1: return None
        lean = math.sin(k * 2.2) * w * .10; r = w / 2 * (1 - k) ** .8 * (1 + .10 * math.sin(k * 30)); i = x - cx - lean
        if abs(i) > r: return None
        u = i / max(1, r); band = (k * 7 + u * .35) % 1; return .70 - u * .34 - .32 * (band < .13) + .15 * (band > .80) + (noise(x * .4, y * .4, seed) - .5) * .18 - .10 * (int(band * 9) == 4)
    paint(f, cx - w, g - h, cx + w, g, tones); b(cx + w * .08, g - h - 6, 2, 7, 'dfae4a'); pearl(cx + w * .08 + 1, g - h - 7, 2.4)


def ball(cx, cy, rx, ry, tones, seed=0, cut=None, tex=None):
    def f(x, y):
        i, j = (x - cx) / rx, (y - cy) / ry; m = i * i + j * j
        if m > 1 or (cut is not None and y > cut): return None
        t = .60 - (i * .34 + j * .40) - (m ** 3) * .24 + (noise(x * .3, y * .3, seed) - .5) * .14
        if math.hypot(i + .36, j + .44) < .13: t += .4
        return t + (tex(x, y, i, j) if tex else 0)
    paint(f, cx - rx, cy - ry, cx + rx, cy + ry, tones)


def branch(x, y, L, a, col, n=4, w=3.0):
    if n == 0 or L < 3: o(x, y, w * .5 + .8, w * .5 + .8, mix(col, 'fff4d0', .5)); return
    X, Y = x + math.cos(a) * L, y - math.sin(a) * L; W_ = max(1, round(w)); l([(x + 1, y), (X + 1, Y)], mix(col, '1c1838', .38), W_ + 1); l([(x, y), (X, Y)], col, W_); l([(x - 1, y), (X - 1, Y)], mix(col, 'ffe8d0', .35), max(1, W_ - 2)); d = random.uniform(.32, .6)
    for s in (-1, 1): branch(X, Y, L * random.uniform(.62, .82), a + s * d, col, n - 1, w * .75)


def weed(x, g, h, col, seed=0, t=0.0, wide=1):
    for j in range(h):
        k = j / h; q = x + (math.sin(j * .16 + seed + t * math.tau) * 3.4 * (k + .15)); c = mix('0e3a3c', col, k); b(q, g - j, 2 + wide, 1, c); b(q, g - j, 1, 1, mix(c, 'fff4c0', .25))
        if j % 6 == 2 and j > 3: s = 1 if (j // 6) % 2 else -1; b(q + (2 + wide if s > 0 else -4 - wide), g - j - 1, 4 + wide, 3, mix('14504c', col, k)); b(q + (5 + wide if s > 0 else -6 - wide), g - j - 2, 3, 2, mix(col, 'fff4c0', .28 * k))


def post(x, g, h=40, col='ffd27a'):
    """A lamp: a small jellyfish of glass that hangs from a hook."""
    b(x - 1, g - h, 3, h, '3a4a5c'); b(x - 1, g - h, 1, h, '7c93a0'); b(x - 3, g - 3, 7, 3, '4a667c'); b(x - 3, g - 3, 7, 1, '9aaea8'); b(x, g - h, 9, 2, '7c93a0'); jelly(x + 9, g - h + 8, 5, col); lamp(x + 9, g - h + 8, 46)


def jelly(x, y, r, col='ffd27a'):
    o(x, y, r, r, mix(col, 'c05a30', .45)); o(x - .5, y - .8, r - 1, r - 1, col); o(x - 1, y - 1.5, r * .45, r * .45, 'fffbe0'); b(x - r, y + r * .5, r * 2 + 1, 2, mix(col, 'ffffff', .4)); [b(x - r + 1 + i * 2, y + r * .5 + 2, 1, 2 + (i * 7) % 3, mix(col, 'ffffff', .2)) for i in range(int(r))]


def weeds(x0, x1, g, n, seed): q = random.Random(seed); [weed(q.uniform(x0, x1), g, int(q.uniform(9, 24)), q.choice(('4a9c6c', '2a7674', '6ab060')), q.uniform(0, 6), 0, 0) for _ in range(n)]


def steps(cx, g, w, n, grow=4, h=3): [b(cx - w / 2 - i * grow, g - (n - i) * h, w + i * grow * 2, h, ('c9cfb6', '9aaea8')[i % 2]) or b(cx - w / 2 - i * grow, g - (n - i) * h, w + i * grow * 2, 1, 'fffaea') for i in range(n)]


# ---- how the sea builds -----------------------------------------------------------------------------------------------------------------------
# Nothing down here is made of planks, beams or bricks. A wall has grown like a shell, a window is round, a door is the two halves of one shell,
# and what a shop sells hangs beside the door as a picture on a shell, for nobody has to be able to read down here.
NACRE = '3c4670 64769c 93a9c0 bfccca e2dccb f8ecd6 fffcf0'
ROSY = '4c2a4c 7e4c68 b07a80 d8a594 f0ccac fae6ca fff9ea'
SEAGLASS = '123850 235e6c 43878a 78b2a6 b0d6be deecd0 faffea'
ASLEEP = False                                                             # the old street: nobody has lit a lamp there for four hundred years


def body(cx, g, w, h, tones=NACRE, seed=1, ribs=7, bulge=.10, flare=.10, line=9, twist=0.0, top=.90):
    """The wall of a house: it swells a little in the middle, has the ribs of a shell, and rests on a wide foot."""
    def f(x, y):
        k = (g - y) / h
        if not 0 <= k <= 1: return None
        r = w / 2 * (top + (1 - top) * (1 - k) + bulge * math.sin(math.pi * min(1, k * 1.04)) + flare * (1 - k) ** 6); u = (x - cx) / r
        if abs(u) > 1: return None
        a = math.asin(clip(u, -1, 1)); rib = math.cos(a * ribs * 2 + k * twist); grow = (y + 4 * math.cos(a) + k * twist * 2) % line
        return .70 - u * .27 - abs(u) ** 5 * .22 + .085 * rib - .13 * (rib < -.86) - .09 * (grow < 1) + .05 * (1 <= grow < 2) + (noise(x * .17, y * .24, seed) - .5) * .20 - (.20 if k > 1 - 5 / h else .10 if k > 1 - 9 / h else 0) - (.12 if y > g - 3 else 0)
    paint(f, cx - w * .7, g - h, cx + w * .7, g, tones)


def port(x, y, r=8, rim='gold', lit=LIT, box=None):
    """A round window: a ring of shell, ribs that spread from its foot, and warm light behind them."""
    c = ROOF[rim].split(); o(x + .6, y + 1, r + 3, r + 3, c[0]); o(x, y, r + 2.6, r + 2.6, c[2]); o(x - .5, y - .6, r + 2, r + 2, c[3]); o(x - 1, y - 1.2, r + 1, r + 1, c[5]); o(x, y, r + .4, r + .4, '241c36')
    if ASLEEP: o(x, y, r - .6, r - .6, '142c46'); o(x - .6, y - .8, r - 1.8, r - 1.8, '1d4560'); o(x - r * .34, y - r * .42, r * .30, r * .24, '4a7f90')
    else: o(x, y, r - .6, r - .6, 'dc7c30'); o(x - .3, y - .7, r - 1.4, r - 1.5, 'f6b04e'); o(x - .8, y - 1.4, r - 2.6, r - 2.8, 'ffdc8a'); o(x - r * .28, y - r * .36, r * .38, r * .32, 'fff8d8'); lamp(x, y, 20 + r * .6)
    if r > 5:
        for a in (.92, 1.57, 2.22):
            for q in range(1, int(r * 1.9)):
                X, Y = x + math.cos(a) * q, y + r - 1 - math.sin(a) * q
                if math.hypot(X - x, Y - y) < r - .8: b(X, Y, 1, 1, c[1] if ASLEEP else '8a4a28')
    if box:                                                                # half a shell under it, with something that blooms
        for i in range(int(r * 1.5)): q = x - r + 1.5 + i * 1.35; e = 2 + (i * 7) % 4; b(q, y + r + 1 - e, 2, e + 1, box if i % 2 else mix(box, 'fff0c0', .4)); b(q, y + r - e, 2, 1, mix(box, 'fff8e0', .6))
        for j in range(5): w_ = (r + 2) * (1 - (j / 5) ** 2 * .75); b(x - w_, y + r + 2 + j, w_ * 2, 1, ('fff4dc', 'e8c8a8', 'cfa08c', 'a87078', '7a4c64')[j])
        [b(x - r + i * (r / 2.5), y + r + 3, 1, 3, 'a87078') for i in range(1, 5)]


def portal(cx, g, w=26, h=42, tone='teal', rim='gold', fan=True):
    """A door made of the two halves of one shell. The ribs rise from the threshold, and pearls run round it."""
    r = w / 2; px = kit.im.load(); t_, c = v.ramp(ROOF[tone]), v.ramp(ROOF[rim]); top = g - h; n = len(t_); dim = .16 if ASLEEP else 0
    def inside(x, y, e):                                                   # an arch that comes to a soft point
        if y >= top + r * 1.15: return abs(x - cx) <= r + e
        j = (top + r * 1.15 - y) / (r * 1.15 + e); return 0 <= j <= 1 and abs(x - cx) <= (r + e) * (1 - j ** 1.9) ** .56
    for y in range(int(top) - 6, int(g)):
        for x in range(int(cx - r) - 7, int(cx + r) + 8):
            if not (0 <= x < kit.im.width and 0 <= y < kit.im.height): continue
            if inside(x, y, 0):
                a = math.atan2(g + 9 - y, x - cx + .5); q = math.hypot(x - cx, g + 9 - y); s = abs(math.sin((a - math.pi / 2) * 9.5)); k = .60 - (x - cx) / w * .34 - .24 * (s < .22) + .12 * (s > .86) - .13 * (int(q) % 9 == 0) + (noise(x * .4, y * .4, 3) - .5) * .10 - dim
                if abs(x - cx + .5) < 1: k = .06
                elif -2.2 < x - cx + .5 < -1: k += .2
                if y < top + 5: k -= .15
                px[x, y] = t_[int(clip(k, 0, .999) * n)] + (255,)
            elif inside(x, y, 1.2): px[x, y] = hx('241c36') + (255,)
            elif inside(x, y, 4.6): px[x, y] = c[int(clip(.74 - (x - cx) / w * .42 - (y - top) / h * .12 - dim, 0, .999) * len(c))] + (255,)
    for i in range(15):                                                    # pearls on the rim
        k = i / 14; a = math.pi * (1 - k) if True else 0; Y = top + r * 1.15
        if i in (0, 14): continue
        pearl(cx + math.cos(a) * (r + 3), Y - math.sin(a) * (r * 1.15 + 3), 1.5) if .12 < k < .88 and i % 2 == 0 else None
    for y in range(int(top + r * 1.15) + 5, int(g) - 4, 9): pearl(cx - r - 3, y, 1.4); pearl(cx + r + 2.4, y, 1.4)
    for s in (-1, 1): o(cx + s * 4 - .5, g - h * .42, 2, 2, 'b98030'); o(cx + s * 4 - 1, g - h * .42 - .5, 1.3, 1.3, 'fff0b0')
    b(cx - r - 7, g - 3, w + 14, 3, 'a8b0b4'); b(cx - r - 7, g - 3, w + 14, 1, 'fffaea')
    if fan: scallop(cx, top + 2, r * .62, r * .60, ROOF[rim], 5, 2, False); pearl(cx, top - r * .58, 2.2)


def skirt(x0, x1, g, tones, r=6, seed=0):
    """Small shells and sand that the current has pushed against the foot of a house."""
    q = random.Random(seed); n = max(2, int((x1 - x0) / (r * 1.7)))
    for i in range(n): x = x0 + (x1 - x0) * (i + .5) / n + q.uniform(-1, 1); scallop(x, g + 1, r * q.uniform(.75, 1.05), r * q.uniform(.7, 1.05), tones, 5, i, False)


def barnacles(x, y, n, seed, wide=12, high=7, col='efe6c4'):
    q = random.Random(seed)
    for _ in range(n): a, e, r = x + q.uniform(-wide, wide), y + q.uniform(-high, high), q.uniform(1.2, 2.5); o(a, e, r, r * .85, mix(col, '4a5a78', .45)); o(a - .4, e - .5, r * .75, r * .6, col); b(a - .5, e - .5, 1, 1, '3a3450')


def lace(pts, step=6, r=1.5):
    """A string of pearls along a line."""
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        L = math.hypot(x1 - x0, y1 - y0); [pearl(x0 + (x1 - x0) * k * step / L, y0 + (y1 - y0) * k * step / L, r) for k in range(int(L // step) + 1)]


def swag(x0, x1, y, dip, n, r=1.5): [pearl(x0 + (x1 - x0) * i / n, y + dip * math.sin(math.pi * i / n), r) for i in range(n + 1)]


def tube(x, g, h, w=11, tones='coral', seed=0, bend=0.0):
    """A worm's tube for a chimney: rings, a wide lip and a dark mouth."""
    def f(a, y):
        k = (g - y) / h
        if not 0 <= k <= 1: return None
        m = x + bend * math.sin(k * 2.4) * 8; r = w / 2 * (1.06 - .16 * k + (.26 if k > .90 else 0)); u = (a - m) / r
        return None if abs(u) > 1 else .66 - u * .34 - .22 * (int(g - y) % 6 == 0) + .10 * (int(g - y) % 6 == 1) + (noise(a * .4, y * .5, seed) - .5) * .16
    paint(f, x - w - 9, g - h, x + w + 9, g, ROOF[tones] if tones in ROOF else tones); m = x + bend * math.sin(2.4) * 8; o(m, g - h, w * .60, 2.6, '2a2038'); o(m, g - h - .6, w * .60, 2.4, (ROOF[tones] if tones in ROOF else tones).split()[-2]); o(m, g - h, w * .42, 1.5, '1c1430')


def plate(x, y, what, rim='gold', arm=1):
    """The sign of a shop: a round shell on a branch of coral, with a picture on it."""
    c = ROOF[rim].split(); l([(x - arm * 17, y - 13), (x + arm * 2, y - 15)], 'c86a72', 3); l([(x - arm * 17, y - 14), (x + arm * 2, y - 16)], 'f0a49a', 1); [l([(x - arm * i, y - 15), (x - arm * (i + 3), y - 20)], 'e08a88', 2) for i in (4, 11)]; b(x - 5, y - 14, 1, 5, 'fff2dc'); b(x + 5, y - 14, 1, 5, 'fff2dc')
    for i in range(12): a = i * math.tau / 12; o(x + math.cos(a) * 10, y + math.sin(a) * 9.6, 2.6, 2.6, c[3] if math.sin(a) < .3 else c[2])
    o(x, y, 10.4, 10, c[2]); o(x - .4, y - .5, 9.4, 9, 'fff6e0'); o(x + 1, y + 1.5, 7.6, 7, 'f4e2c8')
    if what == 'seed': b(x - .5, y - 1, 2, 7, '3f8a4c'); poly([(x, y), (x - 6, y - 3), (x - 3, y - 6)], '6cb060'); poly([(x + 1, y - 1), (x + 7, y - 5), (x + 3, y - 7)], '94cc6c'); o(x + .5, y + 6, 3, 1.6, '8a5a3a')
    if what == 'fish': o(x - 1, y, 5.6, 3.6, '3f8ab0'); o(x - 1.6, y - 1, 4.4, 2, '8ad0dc'); poly([(x + 3, y), (x + 8, y - 4), (x + 8, y + 4)], '2f6a94'); b(x - 5, y - 1, 1, 1, '1c1430')
    if what == 'drop': b(x - 2, y - 7, 4, 3, 'b98030'); o(x, y + 1.4, 5.4, 5, '4a9c8c'); o(x - .6, y + .6, 4.4, 3.8, '9ae0c8'); b(x - 1, y - 2, 2, 7, 'ffffff'); b(x - 3, y + 1, 6, 2, 'ffffff')
    if what == 'bread': o(x, y + 1, 7, 4.6, 'a85c28'); o(x - .4, y, 6.4, 4, 'e09a4a'); o(x - 1.4, y - 1, 4.6, 2.2, 'f8c878'); [l([(x - 4 + i * 3.4, y - 3), (x - 2.6 + i * 3.4, y + 2)], 'a85c28', 1) for i in range(3)]
    if what == 'cup': b(x - 5, y - 4, 8, 10, 'b98030'); b(x - 5, y - 4, 3, 10, 'f6d67c'); o(x + 4, y + 1, 3, 3.4, 'b98030'); o(x + 4, y + 1, 1.6, 2, 'fff6e0'); o(x - 1, y - 5, 5, 2.4, 'fffaf0')
    if what == 'stone': poly([(x - 7, y + 5), (x - 5, y - 3), (x + 1, y - 6), (x + 7, y - 1), (x + 6, y + 5)], '6f8a96'); poly([(x - 5, y - 3), (x + 1, y - 6), (x + 2, y), (x - 4, y + 2)], 'b4c4c4'); l([(x + 2, y), (x + 1, y + 5)], '3a5068')
    if what == 'claw': o(x - 1, y + 2, 5, 4.6, 'c04a3c'); o(x - 2, y + 1, 3.4, 3, 'f08a6a'); poly([(x - 4, y - 1), (x - 5, y - 8), (x, y - 3)], 'd85c48'); poly([(x + 1, y - 2), (x + 7, y - 7), (x + 5, y + 1)], 'c04a3c')
    if what == 'horse': o(x - 1, y - 4, 3.4, 2.8, 'e0a03c'); b(x - 7, y - 4, 4, 2, 'e0a03c'); o(x + 1, y + 1, 3.4, 4.4, 'f0c050'); l([(x + 1, y + 5), (x - 1, y + 7), (x - 3, y + 6)], 'e0a03c', 2); b(x - 2, y - 5, 1, 1, '1c1430'); poly([(x + 3, y - 1), (x + 7, y + 1), (x + 3, y + 3)], 'f8dc88')
    if what == 'orange': o(x, y + 1, 5.6, 5.4, 'd87420'); o(x - .8, y, 4.4, 4, 'f8a63c'); o(x - 2, y - 1.4, 1.6, 1.4, 'fff0b0'); poly([(x, y - 4), (x + 5, y - 7), (x + 3, y - 3)], '5aa050')
    if what == 'arms': [l([(x, y - 1), (x + math.cos(a) * 5, y + 1 + math.sin(a) * 4), (x + math.cos(a) * 7.4, y - 1 + math.sin(a) * 6)], 'c8486c', 2) for a in (0, .8, 1.57, 2.34, 3.14)]; o(x, y - 2.6, 4, 4, 'e8708c'); b(x - 2, y - 3, 1, 2, '1c1430'); b(x + 1, y - 3, 1, 2, '1c1430')


def grown(x0, x1, y0, y1, seed, amount=.5, tones='143a40 1f5a50 38805c 6aa46c'):
    """Moss, sand and barnacles over whatever stands there already: four hundred years of them."""
    px, w, h = v.pen(); t_ = v.ramp(tones)
    for y in range(max(0, int(y0)), min(h, int(y1))):
        for x in range(max(0, int(x0)), min(w, int(x1))):
            if not px[x, y][3]: continue
            n = noise(x * .11, y * .13, seed) + (noise(x * .5, y * .6, seed + 1) - .5) * .34 + (y - y0) / max(1, y1 - y0) * .16
            if n > 1 - amount * .72: px[x, y] = lerp(px[x, y][:3], t_[int(clip((noise(x * .4, y * .5, seed + 2)), 0, .999) * 4)], .72) + (255,)


def drapes(x0, x1, y, n, seed, long=(8, 22), cols=('2a7674', '4a9c6c', '2f7a5a')):
    q = random.Random(seed); [weed_down(q.uniform(x0, x1), y + q.uniform(-2, 2), q.uniform(*long), q.choice(cols), i) for i in range(n)]


def brim(cx, y, w, tones, n=11, seed=0):
    """The lip of a roof: a row of small folds with a shadow under them."""
    t_ = tones.split(); r = w / n / 2
    for i in range(n):
        x = cx - w / 2 + r * (2 * i + 1); o(x, y + 1.6, r + .5, 4.6, '241c36')
    for i in range(n):
        x = cx - w / 2 + r * (2 * i + 1); u = (x - cx) / w * 2; k = 5 if u < -.2 else 4 if u < .45 else 3; o(x, y, r + .4, 4.2, t_[k - 1]); o(x - .5, y - 1, r - .4, 3, t_[k]); b(x - r * .5, y - 2, max(1, r * .7), 1, t_[-1])


def whelk(cx, g, w, h, tones, seed=0, c=2.1, slant=.30, foot=.16, lean=.10):
    """A shell that winds upwards, each turn smaller than the one under it."""
    t_ = ROOF.get(tones, tones)
    def f(x, y):
        k = (g - y) / h
        if not 0 <= k < 1: return None
        m = cx + math.sin(k * 2.2) * w * lean; r = w / 2 * (1 - k) ** .74
        if k < foot: r *= .80 + .20 * math.sin(k / foot * math.pi / 2)
        T = -c * math.log(1 - k * .985); u = (x - m) / max(1, r)
        if abs(u) > 1.2: return None
        e = (T + u * slant) % 1; edge = .93 + .17 * math.sin(math.pi * min(1, e * 1.12)) ** .7
        if abs(u) > edge: return None
        s = abs(math.sin((T * 9 + u * 7)))
        return .74 - u * .33 - abs(u) ** 5 * .16 - .36 * (e < .07) + .16 * (.86 < e) - .10 * (.07 <= e < .16) - .06 * (s < .3) + (noise(x * .3, y * .3, seed) - .5) * .16 - (.12 if y > g - 3 else 0)
    paint(f, cx - w * .75, g - h, cx + w * .75, g, t_); return cx + math.sin(2.2) * w * lean, g - h


def mouth(cx, cy, rx, ry, turn=0.0, g=None, tones=ROSY, lip='fff4dc'):
    """The opening of a shell: a pale lip, rosy inside, and darker where it winds into the house."""
    px = kit.im.load(); ca, sa = math.cos(turn), math.sin(turn); t_ = v.ramp(tones); R = int(max(rx, ry)) + 5; lip, edge = hx(lip), hx('6a3c58')
    for y in range(max(0, int(cy) - R), min(kit.im.height, int(g if g else cy + R) + 1)):
        for x in range(max(0, int(cx) - R), min(kit.im.width, int(cx) + R)):
            i, j = (x - cx) * ca + (y - cy) * sa, (y - cy) * ca - (x - cx) * sa; m = math.hypot(i / rx, j / ry); w = 1 + 4.2 / min(rx, ry)
            if m > w: continue
            if m > 1: c = edge if (x - cx) * .5 + (y - cy) * .7 > 0 and m > w - .05 else lip if (x - cx) * .5 + (y - cy) * .7 < min(rx, ry) * .5 else lerp(lip, hx('d8a594'), .5)
            else: k = clip(m ** 1.7 * .92 + ((x - cx) * .22 + (y - cy) * .30) / max(rx, ry) + .04 - (.25 if ASLEEP else 0), 0, .999); c = t_[int(k * 6)]
            px[x, y] = c + (255,)


def nautilus(cx, cy, R, tones, g=None, W=2.7, start=.62, seed=0, stripe='coral', flip=1):
    """The oldest house of the sea: every room is a little larger than the last one."""
    t_, q_ = ROOF.get(tones, tones), v.ramp(ROOF[stripe]); lw = math.log(W) / math.tau; px = kit.im.load(); n = len(t_.split()); T_ = v.ramp(t_)
    for y in range(max(0, int(cy - R)), min(kit.im.height, int((g or cy + R) + 1))):
        for x in range(max(0, int(cx - R - 2)), min(kit.im.width, int(cx + R + 2))):
            i, j = (x - cx) * flip, y - cy; r = math.hypot(i, j); th = (math.atan2(j, i) - start) % math.tau; ro = R * math.exp(-lw * th); k = 0
            if r > ro or r < 1.5: continue
            while r < ro / W and k < 4: ro /= W; k += 1
            e = (r - ro / W) / (ro - ro / W); d_ = ((-i * flip * .52 - j * .70) / max(1, r)) * (e - .42) * 1.5; old = th / math.tau + k
            t = .56 + d_ * .42 + .16 * math.sin(math.pi * clip(e, 0, 1)) - .34 * (e < .07) - .16 * (.07 <= e < .15) + (noise(x * .2, y * .2, seed) - .5) * .14; ph = (old * 10.5 + e * e * .9) % 1
            if g and y > g - 3: t -= .1
            ramp = T_
            if old > .30 and ph < (.44 if e > .36 else .44 * e / .36): ramp = q_; t -= .06
            elif (old * 42 + e * 3.6) % 1 < .16: t -= .06
            px[x, y] = ramp[int(clip(t, 0, .999) * len(ramp))] + (255,)


def auger(cx, g, w, h, tones, seed=0, n=5.0, thin=.18, slant=.26):
    """A slender shell for a tower."""
    def f(x, y):
        k = (g - y) / h
        if not 0 <= k <= 1: return None
        T = k * n; r = w / 2 * (1 - thin * k) * (1 + .12 * (1 - k) ** 8); u = (x - cx) / r; e = (T + u * slant) % 1; edge = .96 + .07 * math.sin(math.pi * e)
        if abs(u) > edge: return None
        a = math.asin(clip(u, -1, 1)); rib = math.cos(a * 11 + T * 2.2)
        return .72 - u * .30 - abs(u) ** 5 * .18 - .26 * (e < .07) + .16 * (e > .88) + .07 * rib - .10 * (rib < -.84) + (noise(x * .2, y * .24, seed) - .5) * .16 - (.18 if k > 1 - 6 / h else 0)
    paint(f, cx - w, g - h, cx + w, g, ROOF.get(tones, tones))


# ---- houses -----------------------------------------------------------------------------------------------------------------------------------
def h_scallop(roof='rose', tone='teal', bakery=False):
    new(156, 138, 3); X, G = 78, 133; body(X, G, 98, 66, NACRE, 3); [barnacles(x, G - 5, 7, x, 7, 4) for x in (X - 46, X + 46)]
    if bakery: tube(X + 37, 44, 38, 13, 'coral', 2, .3); tube(X + 25, 36, 24, 9, 'rose', 4, -.2); [o(X + 41 + i * 2 - (i % 2) * 5, 5 - i * .4, 2.4 - i * .5, 2.4 - i * .5, 'dcfaec') for i in range(1)]
    scallop(X, 74, 64, 64, ROOF[roof], 11, 3); brim(X, 76, 122, ROOF[roof], 15); portal(X, G, 26, 45, tone)
    port(X - 33, 102, 8.6, roof, box='e2647c'); port(X + 33, 102, 8.6, roof, box='f6b088')
    if bakery:                                                             # a small shell over the window, and what it smells of
        scallop(X - 33, 90, 17, 11, 'c85a4c f07068 fff0dc f6a08c fff8ec', 6, 1, False); b(X - 50, 90, 34, 1, '7a2a4c'); plate(X + 66, 96, 'bread', 'gold', 1)
    skirt(X - 58, X - 22, G, ROOF['pearl'], 6, 1); skirt(X + 22, X + 58, G, ROOF['pearl'], 6, 2); weeds(8, 28, G + 1, 4, 2); weeds(128, 148, G + 1, 4, 5); kit.keep('h_scallop' + ('' if roof == 'rose' else '_' + roof), X, G)


def h_conch(name='h_conch', tone='gold', sill=('9070bc', 'e2647c'), door='rose'):
    """A shell that winds upwards. One of them is the bell tower: its upper window is open, and a bell hangs there."""
    new(132, 168, 4); X, G = 66, 163; tx, ty = whelk(X, G, 104, 150, tone, 4); b(tx - 1, ty - 8, 2, 11, 'b98030'); pearl(tx, ty - 9, 3); mouth(X + 1, G - 27, 25, 33, 0, G); portal(X + 1, G, 23, 41, door)
    port(X - 35, 128, 7.6, box=sill[0]); port(X + 37, 124, 7.6, box=sill[1]); port(X + 6, 54, 5.4)
    if name != 'h_conch_bell': port(X - 6, 86, 8); port(X + 21, 82, 6)
    else: o(X + 2, 86, 17, 16, 'b98030'); o(X + 1.4, 85.4, 15.6, 14.6, 'fff0cc'); o(X + 2, 86, 13, 12.4, '1c2a4c'); b(X - 10, 75, 24, 2, '8a5420'); b(X + 1, 76, 2, 4, 'dfae4a'); poly([(X - 3, 80), (X + 7, 80), (X + 11, 93), (X - 7, 93)], 'dfae4a'); poly([(X - 3, 80), (X + 1, 80), (X - 2, 93), (X - 7, 93)], 'fff4c0'); poly([(X + 5, 80), (X + 7, 80), (X + 11, 93), (X + 7, 93)], '9a6420'); b(X - 8, 93, 20, 2, 'b98030'); lamp(X + 2, 87, 34)
    skirt(X - 50, X - 20, G, ROOF[tone], 6, 3); skirt(X + 22, X + 50, G, ROOF['pearl'], 6, 4); weeds(6, 24, G + 1, 4, 3); weeds(110, 126, G + 1, 4, 8); kit.keep(name, X, G)


def h_urchin(name='h_urchin', tone='violet', spine=('463070', 'b89cd8', 'fbf0ff'), door='teal', sill='7cc4a4'):
    new(168, 126, 5); X, G = 84, 121
    for i in range(23): a = math.pi * (i + .5) / 23; q = 66 + 5 * (i % 2); l([(X + math.cos(a) * 44, 84 - math.sin(a) * 44), (X + math.cos(a) * (q + 4), 84 - math.sin(a) * q)], spine[0], 4); l([(X - 1 + math.cos(a) * 44, 84 - math.sin(a) * 44), (X - 1 + math.cos(a) * (q + 2), 84 - math.sin(a) * (q - 2))], spine[1], 2); b(X - 1 + math.cos(a) * (q + 3), 83 - math.sin(a) * q, 2, 2, spine[2])
    def knobs(x, y, i, j):                                                 # rows of small knobs from the top to the ground
        a = math.asin(clip(i / max(.05, math.sqrt(max(0, 1 - j * j))), -1, 1)); s = (a * 5.2) % 1; return (.11 if abs(s - .5) < .16 and (y % 7) < 3 else -.09 if abs(s - .5) < .22 and (y % 7) == 3 else -.07 if s < .06 else 0)
    ball(X, 84, 54, 53, ROOF[tone], 5, G, knobs); portal(X, G, 26, 42, door); port(X - 34, 92, 8.2, box=sill); port(X + 34, 92, 8.2, box=sill); port(X, 54, 6.4)
    skirt(X - 42, X - 20, G, ROOF[tone], 6, 3); skirt(X + 20, X + 42, G, ROOF['pearl'], 6, 5); weeds(22, 40, G + 1, 3, 3); weeds(126, 146, G + 1, 3, 6); kit.keep(name, X, G)


def h_nautilus():
    new(196, 150, 6); X, G = 98, 145; nautilus(84, 78, 104, 'pearl', G, 2.7, .62, 6); mouth(146, 122, 36, 24, .62, G); jelly(152, 112, 7); lamp(152, 112, 40)
    portal(82, G, 27, 46, 'aqua'); port(44, 112, 8.6, box='f6d67c'); port(27, 74, 6.4); port(62, 34, 6.4); port(108, 45, 6.4)
    skirt(44, 78, G, ROOF['pearl'], 6, 2); skirt(120, 172, G, ROOF['coral'], 6, 5); barnacles(170, G - 8, 9, 3, 9, 6); weeds(14, 40, G + 1, 6, 1); weeds(168, 190, G + 1, 5, 3); kit.keep('h_nautilus', X, G)


def h_coral():
    """Lune's tower: she keeps the songs, and the highest window."""
    new(164, 188, 7); X, G = 82, 183
    for a, c in ((.45, 'e2647c'), (.95, 'f08a9a'), (1.57, 'e2647c'), (2.2, 'f08a9a'), (2.7, 'e2647c')): branch(X + math.cos(a) * 18, 72, 26, a, c, 4, 7)
    auger(X, G, 66, 116, '3c4670 6a70a0 9a9cc4 c4bcd4 e6dcdc fbeee0 fffcf4', 7, 4); scallop(X, 74, 40, 36, ROOF['violet'], 7, 7); brim(X, 75, 74, ROOF['violet'], 9); portal(X, G, 25, 44, 'violet'); port(X, 94, 11, 'violet'); port(X - 21, 128, 7, 'violet', box='e2647c'); port(X + 22, 124, 7, 'violet', box='e2647c')
    swag(X - 31, X + 31, 108, 7, 12); skirt(X - 42, X - 18, G, ROOF['violet'], 6, 3); skirt(X + 18, X + 42, G, ROOF['rose'], 6, 5); weeds(28, 44, G + 1, 4, 3); weeds(118, 136, G + 1, 4, 5); kit.keep('h_coral', X, G)


def h_kelp():
    new(160, 134, 8); X, G = 80, 129; body(X, G, 96, 60, SEAGLASS, 8)
    def f(x, y):
        u = (x - X) / 70; top = 16 + 46 * u * u
        if abs(u) > 1 or y < top or y > 84 + 6 * math.sin(x * .5) + 3 * math.sin(x * 1.3) - 17 * abs(u) ** 9: return None
        return .80 - (y - top) / 74 * .5 - u * .15 - .22 * ((x * 2 + y) % 13 < 3) + (noise(x * .4, y * .06, 8) - .5) * .55
    paint(f, 0, 8, 160, 96, ROOF['kelp']); [star(x, y, 4.6, c) for x, y, c in ((46, 46, 'ff9ab8'), (66, 28, 'ffe08a'), (100, 32, 'ff9ab8'), (120, 52, 'd0a8ff'))]; pearl(X, 14, 4)
    portal(X, G, 25, 42, 'coral', fan=False); port(X - 32, 104, 8.4, 'coral', box='ffe08a'); port(X + 32, 104, 8.4, 'coral', box='ff9ab8'); post(12, G + 1, 48); skirt(X - 50, X - 20, G, ROOF['coral'], 6, 3); skirt(X + 20, X + 50, G, ROOF['pearl'], 6, 5); weeds(132, 154, G + 1, 7, 2); kit.keep('h_kelp', X, G)


def h_pot():
    """Eight hands need a round room: the shop of Ottoline."""
    new(172, 158, 9); X, G = 84, 153
    for s in (-1, 1): [branch(X + s * 30, 44, 17, math.pi / 2 - s * a, c, 4, 6) for a, c in ((1.15, 'c8486c'), (.62, 'e8708c'))]
    band = lambda x, y, i, j: -.20 if (y - 52) % 27 in (0, 1) else .10 if (y - 52) % 27 == 2 else (-.10 if abs(math.sin(math.asin(clip(i / max(.05, math.sqrt(max(0, 1 - j * j))), -1, 1)) * 9 + (y // 27))) < .16 else 0)
    ball(X, 102, 66, 58, ROOF['coral'], 9, G, band); body(X, 56, 50, 34, ROOF['coral'], 5, 7, .02, .34, 12); scallop(X, 26, 38, 20, ROOF['rose'], 9, 4); brim(X, 26, 72, ROOF['rose'], 9)
    [scallop(X - 48 + i * 13.8, 66 - abs(i - 3.5) * -2.2 + 2, 8, -9, 'a8505c e2647c fff0dc f6b0a0 fff8ec', 4, i, False) for i in range(0)]
    swag(X - 50, X + 50, 60, 13, 22, 2); portal(X, G, 30, 48, 'teal'); port(X - 40, 106, 9.4, box='7cc4a4'); port(X + 40, 106, 9.4, box='7cc4a4'); port(X, 42, 6); plate(X + 74, 72, 'arms', 'gold', 1)
    skirt(X - 52, X - 22, G, ROOF['pearl'], 6, 3); skirt(X + 22, X + 52, G, ROOF['coral'], 6, 5); barnacles(X - 50, G - 14, 9, 2, 9, 8); weeds(12, 32, G + 1, 4, 4); weeds(134, 156, G + 1, 4, 7); kit.keep('h_pot', X, G)


def h_hall():
    """The Hall of Songs."""
    new(256, 210, 10); X, G = 128, 204; body(X, G, 208, 94, NACRE, 10, 15, .03, .05, 11, 0, .96)
    for i in (0, 1, 2, 5, 6, 7): x = 31 + i * 27.7; auger(x, G - 3, 13, 84, '3c4670 7480a8 aab8cc d8dcdc fbf4e4 ffffff', i, 7, .06, .5); o(x, 120, 9, 4, 'c4ccd8'); o(x - .5, 119, 8, 3, 'fffaea'); o(x, G - 3, 9, 3.4, '94a8bc'); o(x - .5, G - 4, 8, 2.6, 'e8e4d8')
    scallop(X, 114, 118, 106, ROOF['teal'], 15, 10); brim(X, 116, 232, ROOF['teal'], 23); portal(X, G, 40, 64, 'violet')
    [port(x, 156, 8.4, 'teal') for x in (45, 72.6, 183.6, 211)]; o(X, 60, 19, 19, 'b98030'); o(X - .5, 59.4, 17.6, 17.6, 'f6d67c'); o(X, 60, 15, 15, '185258'); o(X, 60, 13, 13, LIT); o(X - 3, 56, 5, 5, 'fff6cc'); lamp(X, 60, 44); [pearl(X + math.cos(a) * 18, 60 + math.sin(a) * 18, 1.7) for a in (i * math.tau / 12 for i in range(12))]
    b(133, 51, 2, 16, '8a5420'); o(131, 67, 3.4, 2.6, '8a5420'); b(133, 51, 7, 3, '8a5420')                                                              # a note
    swag(X - 98, X - 26, 124, 9, 14); swag(X + 26, X + 98, 124, 9, 14); steps(X, 210, 62, 2, 6, 3); weeds(4, 24, G + 2, 6, 4); weeds(232, 252, G + 2, 6, 9); kit.keep('h_hall', X, G)


# ---- the old street ---------------------------------------------------------------------------------------------------------------------------
# The first street of the sea, built by the same hands as the city: shells, corals and sponges, faded and overgrown, and behind the windows no light.
def cockle(cx, g, w, h, tones, seed=0, ribs=12):
    """A shell with both halves shut, seen from in front."""
    t_ = ROOF.get(tones, tones)
    def f(x, y):
        u, k = (x - cx) / (w / 2), (g - y) / h
        if abs(u) > 1.05 or k < 0: return None
        topp = (1 - (abs(abs(u) - .27) / .76) ** 2.7) * (1 - .10 * math.exp(-(u / .07) ** 2)) if abs(u) < 1.02 else 0; low = 1 if k > .30 else .84 + .16 * (k / .30) ** .7
        if k > topp or abs(u) > low: return None
        s = 1 if u > 0 else -1; a = math.atan2(1.06 - k, (abs(u) - .16) * .95); rib = abs(math.sin(a * ribs)); q = math.hypot(1.06 - k, abs(u) - .16)
        return .72 - u * .30 - abs(u) ** 4 * .12 - .22 * (rib < .24) + .10 * (rib > .84) - .11 * (int(q * 13) % 3 == 1) - .30 * (abs(u) < .018) + (noise(x * .3, y * .3, seed) - .5) * .18 + (.12 if topp - k < .05 else 0) - (.14 if y > g - 3 else 0)
    paint(f, cx - w * .55, g - h - 2, cx + w * .55, g, t_)


def bell(cx, cy, rx, ry, tones, seed=0, g=None):
    """The bell of a jellyfish, of glass, with a hem that has folds."""
    t_ = v.ramp(ROOF.get(tones, tones)); px = kit.im.load()
    for y in range(int(cy - ry) - 1, int(cy + 9)):
        for x in range(int(cx - rx) - 4, int(cx + rx) + 5):
            if not (0 <= x < kit.im.width and 0 <= y < kit.im.height): continue
            i, j = (x - cx) / rx, (y - cy) / ry; hem = cy + 3 + 3.4 * math.cos(i * 15)
            if y > hem or (i * i + j * j > 1 if y < cy else abs(i) > 1 + (y - cy) * .010): continue
            a = math.asin(clip(i / max(.05, math.sqrt(max(.0025, 1 - min(1, j * j)))), -1, 1)) if y < cy else i * 1.57; t = .58 - i * .28 - j * .30 - .13 * (abs(math.sin(a * 5)) < .13) + (.34 if math.hypot(i + .40, j + .56) < .15 else 0) + (.22 if y > hem - 2 else 0) - (.12 if hem - 6 < y <= hem - 2 else 0) + (noise(x * .2, y * .2, seed) - .5) * .10
            px[x, y] = t_[int(clip(t, 0, .999) * len(t_))] + (255,)


def sponge(cx, g, w, h, tones, seed=0, mouth_=True):
    """A barrel that grew: ridges from the foot to the rim and a wide dark opening on top."""
    t_ = ROOF.get(tones, tones)
    def f(x, y):
        k = (g - y) / h
        if not 0 <= k <= 1: return None
        r = w / 2 * (.74 + .30 * math.sin(math.pi * (k * .78 + .14)) + .05 * math.sin(y * .5)); u = (x - cx) / r
        if abs(u) > 1: return None
        a = math.asin(clip(u, -1, 1)); rib = math.cos(a * 13 + math.sin(y * .10) * .6); return .66 - u * .32 - abs(u) ** 5 * .14 + .16 * rib - .16 * (rib < -.72) + (noise(x * .35, y * .16, seed) - .5) * .30 - (.14 if y > g - 3 else 0)
    paint(f, cx - w * .6, g - h, cx + w * .6, g, t_); r = w / 2 * (.74 + .30 * math.sin(math.pi * .92)); c = t_.split()
    if mouth_: o(cx, g - h + 1, r + 1, r * .26, c[-3]); o(cx - .5, g - h, r + .4, r * .24, c[-2]); o(cx, g - h + 1, r * .80, r * .17, '101c34')


def brain(cx, cy, rx, ry, tones, g, seed=0):
    """A coral like a brain: furrows that never cross."""
    fold = lambda x, y, i, j: (lambda n: -.26 if abs(n) < .11 else .10 if abs(n) > .34 else 0)(math.sin((noise(x * .075, y * .085, seed) * 3.1 + noise(x * .17, y * .19, seed + 3) * 1.1) * 6.0) * .5)
    ball(cx, cy, rx, ry, ROOF.get(tones, tones), seed, g, fold)


def carapace(cx, g, w, h, tones='kelp', seed=0):
    """The shield of a turtle that no longer needs it."""
    t_ = ROOF.get(tones, tones)
    def f(x, y):
        u, k = (x - cx) / (w / 2), (g - y) / h
        if k < 0 or abs(u) > 1: return None
        topp = (1 - abs(u) ** 2.5) ** .56
        if k > topp: return None
        q = k / max(.05, topp); a = math.asin(clip(u, -1, 1)) / 1.571; row = 0 if q > .70 else 1 if q > .26 else 2; n = (3, 5, 11)[row]; e = (a * n / 2 + .5 + (row == 1) * .0) % 1; v_ = (q - (.70, .26, 0)[row]) / (.30, .44, .26)[row]; line = min(e, 1 - e) * (2.4, 1.6, .9)[row]; d_ = min(line * 2.2, v_ * (.9, 1.3, .7)[row], (1 - v_) * (.9 if row else 9, 1.3, .7)[row])
        return .60 - u * .28 + (k - .5) * .16 + (-.34 if d_ < .055 else .13 if d_ < .13 else .02 if d_ < .24 else -.05 if d_ < .36 else .03) + (noise(x * .25, y * .25, seed) - .5) * .16
    paint(f, cx - w / 2 - 1, g - h, cx + w / 2 + 1, g, t_)


def age(amount=.42):
    """Before the doors, the windows and the signs are hung: the shell alone has been overgrown."""
    grown(0, kit.im.width, 4, kit.im.height, kit.im.width % 31 + kit.im.height, amount if ASLEEP else .14)


def asleep(on=True):
    global ASLEEP
    ASLEEP = on


def sunken(name, wide=150, high=140, lit=False):
    """One house of the old street: drawn like all others, then left alone for four hundred years."""
    def around(fn):
        def draw():
            asleep(not lit); new(wide, high, len(name) * 3 + ord(name[-1])); G = high - 5; X = wide / 2; fn(X, G); q = sum(map(ord, name)) % 97
            grown(0, wide, G * .55, G + 1, q + 5, .05 if lit else .12); weeds(4, 26, G + 1, 4, q); weeds(wide - 26, wide - 4, G + 1, 4, q + 3); asleep(False); kit.keep(name, round(X), G)
        OLD[name] = draw; return fn
    return around


OLD = {}


@sunken('o_seed', 150, 128)
def o_seed(X, G):
    cockle(X, G, 120, 108, 'kelp', 3); age(); drapes(X - 44, X + 44, 34, 9, 4, (10, 24)); portal(X, G, 26, 44, 'gold', 'pearl'); port(X - 35, G - 34, 8.4, 'pearl'); port(X + 35, G - 34, 8.4, 'pearl'); plate(X + 60, G - 62, 'seed'); skirt(X - 48, X - 20, G, ROOF['kelp'], 6, 1); skirt(X + 20, X + 48, G, ROOF['pearl'], 6, 2)


@sunken('o_fish', 176, 118)
def o_fish(X, G):
    """A great horn that lies in the sand, and a net that nobody mends."""
    t_ = ROOF['aqua']
    def f(x, y):
        k = (X + 66 - x) / 140
        if not 0 <= k < 1: return None
        r = 50 * (1 - k) ** .60; m = G - r * .95 - 26 * k ** 2.2; T = -2.0 * math.log(1 - k * .985); u = (y - m) / max(1, r)
        if abs(u) > 1.2 or y > G: return None
        e = (T + u * .26) % 1; edge = .93 + .15 * math.sin(math.pi * e) ** .7
        if abs(u) > edge: return None
        return .64 - u * .36 - (x - X) / 170 * .22 - .34 * (e < .07) + .15 * (e > .86) - .06 * (abs(math.sin(u * 9 + T * 5)) < .3) + (noise(x * .3, y * .3, 4) - .5) * .18
    paint(f, 0, 4, 176, G, t_); age(); mouth(X + 58, G - 42, 22, 44, .05, G); portal(X + 6, G, 26, 45, 'coral', 'pearl'); port(X - 28, G - 34, 8.2, 'pearl'); port(X - 53, G - 34, 5.8, 'pearl'); port(X + 30, G - 64, 6.4, 'pearl')
    was = kit.im.copy().load()                                             # the net hangs over the shell and nowhere else
    for i in range(-3, 16):
        for q in (-1, 1): l([(X - 92 + i * 8, G - 26 if q > 0 else G - 96), (X - 92 + i * 8 + 40, G - 96 if q > 0 else G - 26)], ('c8b890', '9a8c70')[q > 0], 1)
    now = kit.im.load(); [now.__setitem__((x, y), was[x, y]) for x in range(kit.im.width) for y in range(kit.im.height) if was[x, y][3] == 0 or x > X - 10 - (y - G) * .12 or y > G - 52 + max(0, X - 46 - x) * .5]
    for i in range(5): o(X - 63 + i * 13, G - 40 - i * 4, 3, 3, ('f6d67c', 'f6b088')[i % 2]); b(X - 64 + i * 13, G - 42 - i * 4, 1, 1, 'ffffff')
    plate(X + 34, G - 88, 'fish', arm=-1); skirt(X - 50, X - 12, G, ROOF['aqua'], 6, 4)


@sunken('o_house', 190, 150)
def o_house(X, G):
    """The largest house of the street. A lamp is by the door, and two hooks, and one coat."""
    for s in (-1, 1): whelk(X + s * 62, G, 58, 122, 'violet', 5 + s, 2.3, .3 * s, .16, 0)
    body(X, G, 104, 74, NACRE, 6); scallop(X, G - 66, 66, 66, ROOF['rose'], 13, 3); brim(X, G - 64, 126, ROOF['rose'], 15); age(.36); portal(X, G, 28, 48, 'aqua', 'pearl'); port(X - 35, G - 36, 8.8, 'pearl'); port(X + 35, G - 36, 8.8, 'pearl'); o(X, G - 94, 11, 11, '6a4c98'); port(X, G - 94, 8, 'pearl'); [port(X + s * 72, G - 40, 6.4, 'pearl') for s in (-1, 1)]
    b(X + 19, G - 50, 6, 2, 'b98030'); o(X + 24, G - 45, 3.4, 4, '3a6a78'); o(X + 23.6, G - 46, 2, 2.4, '6aa0a8')                                              # the lamp
    b(X - 25, G - 40, 8, 1, 'b98030'); b(X - 24, G - 40, 1, 3, 'dfae4a'); b(X - 19, G - 40, 1, 3, 'dfae4a'); poly([(X - 27, G - 14), (X - 24, G - 38), (X - 22, G - 38), (X - 20, G - 14)], '7a3a52'); poly([(X - 27, G - 14), (X - 24, G - 38), (X - 24, G - 14)], 'a85870')
    skirt(X - 84, X - 44, G, ROOF['violet'], 6, 2); skirt(X + 44, X + 84, G, ROOF['pearl'], 6, 5)


@sunken('o_drop', 150, 142)
def o_drop(X, G):
    body(X, G, 92, 66, SEAGLASS, 4); [weed_down(X - 52 + i * 8, G - 66, 18 + (i * 7) % 16, ('58b4c0', '9adcd4', '2f86a4')[i % 3], i) for i in (0, 1, 2, 11, 12, 13)]; bell(X, G - 66, 62, 62, 'aqua', 3); age(.32); portal(X, G, 26, 45, 'violet', 'pearl'); port(X - 32, G - 33, 8.6, 'pearl'); port(X + 32, G - 33, 8.6, 'pearl')
    for i, (x, c) in enumerate(((X - 24, '9070bc'), (X - 9, 'e2845a'), (X + 7, '7cc4a4'), (X + 22, 'dfae4a'))): b(x - 1, G - 92 - i % 2 * 5, 3, 4, 'dcfaec'); o(x + .5, G - 84 - i % 2 * 5, 5, 5, mix(c, '1e5a80', .35)); o(x - .6, G - 86 - i % 2 * 5, 2, 2, mix(c, 'ffffff', .5))         # bottles, seen through the roof
    plate(X + 62, G - 44, 'drop'); skirt(X - 46, X - 20, G, ROOF['aqua'], 6, 1); skirt(X + 20, X + 46, G, ROOF['pearl'], 6, 2)


def bakery_(X, G):
    """Baker’s Row: as round as a loaf, and two tubes for the smoke that nobody has seen for a long time."""
    tube(X + 34, G - 74, 40, 14, 'gold', 2, .3); tube(X + 20, G - 88, 26, 10, 'coral', 4, -.2)
    crust = lambda x, y, i, j: (lambda s: -.18 if s < .20 else .09 if s > .82 else 0)(abs(math.sin(math.atan2(1.10 - (y - (G - 50)) / 52, i * 1.05) * 10)))
    ball(X, G - 46, 62, 58, ROOF['coral'], 5, G, crust); scallop(X, G - 64, 44, 30, ROOF['gold'], 11, 3); brim(X, G - 63, 84, ROOF['gold'], 11); age(); portal(X, G, 26, 45, 'rose', 'pearl')
    for s in (-1, 1): port(X + s * 35, G - 34, 9.4, 'gold', box=None if ASLEEP else 'f6b088'); scallop(X + s * 35, G - 46, 16, 9, 'c85a4c f07068 fff0dc f6a08c fff8ec', 6, 1, False)
    plate(X + 62, G - 58, 'bread'); skirt(X - 48, X - 20, G, ROOF['gold'], 6, 4); skirt(X + 20, X + 48, G, ROOF['pearl'], 6, 6)
    if not ASLEEP: swag(X - 44, X + 44, G - 76, 7, 18); [o(X + 38 + e, G - 118 - i * 7, 2.6 - i * .5, 2.6 - i * .5, 'dcfaec') for i, e in enumerate((3, 6, 2))]


sunken('o_bakery', 156, 142)(bakery_); sunken('o_bakery_lit', 156, 142, True)(bakery_)


@sunken('o_cup', 150, 146)
def o_cup(X, G):
    sponge(X - 44, G, 34, 62, 'violet', 3); sponge(X + 44, G, 32, 50, 'rose', 6); sponge(X, G, 92, 122, 'gold', 4); age(); portal(X, G, 26, 45, 'teal', 'pearl'); port(X - 27, G - 44, 7.8, 'pearl'); port(X + 27, G - 44, 7.8, 'pearl'); port(X, G - 78, 7.4, 'pearl')
    [o(X - 20 + i * 9.4, G - 122 - (i * 5) % 9, 3.4 - i % 2, 3.4 - i % 2, 'a8d8dc') or b(X - 21 + i * 9.4, G - 124 - (i * 5) % 9, 1, 1, 'ffffff') for i in range(5)]; plate(X + 62, G - 68, 'cup'); skirt(X - 60, X - 20, G, ROOF['gold'], 6, 1); skirt(X + 20, X + 60, G, ROOF['pearl'], 6, 2)


@sunken('o_stone', 156, 120)
def o_stone(X, G):
    brain(X + 44, G - 18, 27, 25, 'rose', G, 7); brain(X, G - 42, 60, 58, 'pearl', G, 4); age(); portal(X, G, 26, 45, 'violet', 'pearl'); port(X - 34, G - 36, 8.4, 'pearl'); port(X + 33, G - 42, 7.8, 'pearl'); plate(X - 62, G - 62, 'stone', arm=-1)
    for i, (x, y, w) in enumerate(((X + 52, 0, 17), (X + 60, 9, 13), (X + 34, 0, 16))): b(x, G - 9 - y, w, 9, 'a8b8cc'); b(x, G - 9 - y, w, 2, 'eae8d8'); b(x + w - 3, G - 9 - y, 3, 9, '6a7ca0')
    skirt(X + 18, X + 40, G, ROOF['pearl'], 6, 2)


@sunken('o_claw', 160, 140)
def o_claw(X, G):
    """A hermit crab’s old shell; one claw still holds the hoist."""
    whelk(X - 6, G, 122, 122, 'rose', 8, 1.7, .34, .18, .04); age(); mouth(X - 2, G - 26, 27, 33, 0, G); portal(X - 2, G, 25, 43, 'gold', 'pearl'); port(X - 42, G - 32, 7.8, 'pearl'); port(X + 38, G - 34, 7.4, 'pearl'); port(X - 8, G - 78, 7.4, 'pearl')
    l([(X + 40, G - 60), (X + 58, G - 88), (X + 52, G - 112)], '8e3428', 9); l([(X + 39, G - 61), (X + 57, G - 89), (X + 51, G - 112)], 'd86a48', 5); o(X + 50, G - 118, 11, 9, 'b0442f'); o(X + 48, G - 120, 9, 7, 'e2845a'); poly([(X + 42, G - 122), (X + 34, G - 134), (X + 50, G - 127)], 'd86a48'); poly([(X + 56, G - 126), (X + 58, G - 137), (X + 63, G - 120)], 'b0442f')
    b(X + 40, G - 116, 1, 30, 'c8b890'); b(X + 34, G - 86, 13, 9, 'a8b8cc'); b(X + 34, G - 86, 13, 2, 'eae8d8'); plate(X - 66, G - 50, 'claw', arm=-1); skirt(X - 56, X - 24, G, ROOF['rose'], 6, 3); skirt(X + 22, X + 54, G, ROOF['pearl'], 6, 2)


@sunken('o_horse', 182, 118)
def o_horse(X, G):
    """The stable of the seahorses, under the shield of a turtle."""
    body(X, G, 132, 44, SEAGLASS, 5, 11, .04, .06); carapace(X, G - 34, 164, 74, 'kelp', 3); brim(X, G - 33, 158, ROOF['kelp'], 19); age(.36)
    for s in (-1, 1): portal(X + s * 21, G, 27, 42, 'aqua', 'pearl', False)
    port(X - 54, G - 22, 7, 'pearl'); port(X + 54, G - 22, 7, 'pearl'); plate(X, G - 66, 'horse', arm=0); skirt(X - 74, X - 40, G, ROOF['kelp'], 6, 3); skirt(X + 40, X + 74, G, ROOF['pearl'], 6, 2)


@sunken('o_orange', 156, 132)
def o_orange(X, G):
    for i in range(19): a = math.pi * (i + .5) / 19; q = 60 + 4 * (i % 2); l([(X + math.cos(a) * 42, G - 42 - math.sin(a) * 42), (X + math.cos(a) * q, G - 42 - math.sin(a) * q)], '8e3428', 4); l([(X - 1 + math.cos(a) * 42, G - 42 - math.sin(a) * 42), (X - 1 + math.cos(a) * (q - 2), G - 42 - math.sin(a) * (q - 2))], 'f6b088', 2)
    peel = lambda x, y, i, j: .13 if noise(x * .55, y * .55, 9) > .66 else -.13 if noise(x * .55, y * .55, 9) < .27 else 0
    ball(X, G - 44, 53, 53, '5a2410 9a4418 cc6a20 ee9430 fabe58 ffe09a fff6d4', 5, G, peel); age(); portal(X, G, 26, 44, 'kelp', 'pearl'); port(X - 33, G - 36, 8.4, 'pearl'); port(X + 33, G - 36, 8.4, 'pearl'); poly([(X, G - 96), (X + 26, G - 116), (X + 16, G - 94)], '3f8a4c'); poly([(X, G - 96), (X + 26, G - 116), (X + 6, G - 100)], '7cc068'); poly([(X - 2, G - 96), (X - 24, G - 110), (X - 14, G - 92)], '5aa050'); plate(X - 62, G - 48, 'orange', arm=-1)
    for x, y in ((X + 50, 5), (X + 60, 5), (X + 55, 13)): o(x, G - y, 5, 5, 'cc6a20'); o(x - .7, G - y - .7, 4, 4, 'fabe58')
    skirt(X - 46, X - 20, G, ROOF['gold'], 6, 3)


# ---- the palace and the gate ------------------------------------------------------------------------------------------------------------------
def h_palace():
    """The Tide Palace: one shell as wide as a street, towers that wind upwards, and the pearl nobody has ever dared to weigh."""
    new(500, 420, 11); G = 404; X = 250
    for s in (-1, 1):
        for x, w, h, r, c in ((206, 62, 196, 112, 'violet'), (160, 46, 150, 92, 'gold')):                                                               # the towers
            x = X + s * x; auger(x, G, w, h, '3c4670 6a74a4 9aa4c8 c4c8d8 e6e0dc fbf2e2 fffcf4', x % 9, h / 34, .08, .26 * s); tx, ty = whelk(x, G - h + 9, w + 26, r, c, x % 7, 2.3, .3 * s, .12, .05 * s); b(tx - 1, ty - 7, 2, 10, 'b98030'); pearl(tx, ty - 8, 3); brim(x, G - h + 8, w + 18, ROOF[c], 7)
            [port(x, G - h + 34 + q * 42, 8.4, c, box='f08a9a' if q % 2 else None) for q in range(h // 46)]
        x = X + s * 113; body(x, G, 88, 212, NACRE, x % 5, 7, .02, .04, 11, 0, .97); scallop(x, G - 206, 62, 58, ROOF['teal'], 9, x % 7); brim(x, G - 204, 116, ROOF['teal'], 13); port(x + s * 20, G - 220, 6.4, 'teal')
        [port(x + e, G - 174 + q * 44, 8.6, 'teal', box='f08a9a' if q in (1, 3) else None) for q in range(4) for e in (-19, 19)]; [swag(x - 38, x + 38, G - 154 + q * 44, 5, 15) for q in (0, 2)]
    body(X, G, 152, 226, NACRE, 5, 11, .01, .03, 12, 0, .98); scallop(X, 186, 106, 114, ROOF['rose'], 17, 3); scallop(X, 186, 60, 64, 'cf6a74 eb9a90 fcd0b4 fff0dc fffaf0', 11, 5, False); brim(X, 188, 204, ROOF['gold'], 21); swag(X - 72, X + 72, 201, 8, 26, 1.8)
    ball(X, 52, 30, 30, ROOF['pearl'], 4); o(240, 40, 7, 6, 'ffffff'); lamp(X, 52, 120, 'w')                                                             # the pearl, in a crown of shells
    for i, (e, r) in enumerate(((-30, 10), (30, 10), (-17, 13), (17, 13), (0, 15))): scallop(X + e, 90, r, r * 1.5, ROOF['gold'], 5, i, False)
    b(X - 40, 88, 80, 6, 'b98030'); b(X - 40, 88, 80, 2, 'fff4c0'); [pearl(X - 36 + i * 12, 91, 1.7) for i in range(7)]
    o(X, 166, 20, 20, 'b98030'); o(X - .5, 165.4, 18.6, 18.6, 'f6d67c'); o(X, 166, 16, 16, '463070')                                                        # the rose window
    for i in range(8): a = i * math.pi / 4; o(X + math.cos(a) * 9.5, 166 + math.sin(a) * 9.5, 4.4, 4.4, ('ffd27a', 'f6a0b0', '9ae0e8', 'c8b0f0')[i % 4]); b(X - 1 + math.cos(a) * 9.5, 164 + math.sin(a) * 9.5, 2, 2, 'fffbe0')
    o(X, 166, 4.4, 4.4, 'fff6cc'); lamp(X, 166, 60)
    [port(X + e, 228 + q * 0, 8.6, 'rose', box='f08a9a') for q in (0,) for e in (-54, -27, 27, 54)]; port(X, 226, 10, 'rose')
    o(X, 302, 58, 46, 'c9b888'); o(X - .6, 301, 57, 45, 'fff0cc'); o(X, 303, 52, 41, '6a3c58'); scallop(X, 306, 50, 42, ROOF['gold'], 13, 6, False); portal(X, G, 70, 104, 'rose', 'gold', False); lace([(X - 38, 392), (X - 38, 338)], 9, 1.8); lace([(X + 38, 392), (X + 38, 338)], 9, 1.8)
    for s in (-1, 1):
        auger(X + s * 58, G, 17, 104, '3c4670 7480a8 aab8cc d8dcdc fbf4e4 ffffff', 3, 8, .05, .5 * s); o(X + s * 58, G - 104, 13, 5, 'c4ccd8'); o(X + s * 58 - .5, G - 105.4, 12, 4, 'fffaea'); ball(X + s * 58, G - 113, 7, 7, ROOF['pearl'], 2); lamp(X + s * 58, G - 113, 26, 'w'); o(X + s * 58, G - 1, 13, 4, '94a8bc'); o(X + s * 58 - .5, G - 2, 12, 3, 'eae8d8')
        x = X + s * 74 - 6; b(x, 246, 12, 66, 'a84460'); b(x, 246, 3, 66, 'eb9a90'); b(x + 10, 246, 2, 66, '7a2a4c'); [b(x + i, 312, 2, 6 - abs(i - 5), 'a84460') for i in range(0, 12, 2)]; scallop(x + 6, 278, 6, 6, ROOF['gold'], 5, 1, False); b(x - 3, 243, 18, 4, 'dfae4a'); b(x - 3, 243, 18, 1, 'fff4c0')
        x = X + s * 84; b(x - 14, 376, 28, 28, 'a8b8cc'); b(x - 14, 376, 7, 28, 'fffaea'); b(x + 9, 376, 5, 28, '8294b4'); b(x - 18, 371, 36, 6, 'eae8d8'); b(x - 18, 371, 36, 2, 'ffffff'); b(x - 10, 385, 20, 2, 'dfae4a'); scallop(x, 370, 21, 24, ROOF['gold'], 9, 3, False); ball(x, 360, 10, 10, ROOF['pearl'], 2); lamp(x, 360, 40, 'w')
    steps(X, 420, 96, 6, 9, 3); random.seed(4)
    for x, c in ((118, 'e2647c'), (382, 'e2647c'), (16, 'e2845a'), (484, 'e2845a')): [branch(x, 406, 16, a, c, 4, 5) for a in (1.0, 1.6, 2.2)]
    for x0, x1, t in ((46, 104, 'violet'), (130, 156, 'rose'), (344, 370, 'rose'), (396, 454, 'violet')): skirt(x0, x1, G, ROOF[t], 7, x0)
    weeds(56, 104, 405, 7, 5); weeds(396, 444, 405, 7, 6); kit.keep('h_palace', X, G)


def h_gate(part=''):
    """The Sea Gate: two pillars that have grown for a thousand years and a shell over the way. It has been shut for four hundred of them; the chains are only for show, the promise holds it. Shut it is one picture; open it is two, so that one can see through the arch who walks under it."""
    new(300, 208, 12); G, X, T, WING = 202, 150, 92, 18; DEEP = '142440 263e5c 45647c 6f8e9c a0bab8 cfdccc f4f2dc'; px = kit.im.load()
    if part != '_open':
        scallop(X, T - 22, 86, 50, DEEP, 13, 6); scallop(X, T - 22, 52, 32, '263e5c 45647c 6f8e9c b0c4b8 e0d8b4 fff0c8', 9, 5, False)                      # the shell over the way
        o(X, T, 92, 52, '1c3450'); o(X - .6, T - 1, 91, 51, '6f8e9c'); o(X, T + 1, 86, 48, '45647c')
        for i in range(17): a = math.pi * (.06 + .88 * i / 16); pearl(X + math.cos(a) * 86, T - math.sin(a) * 47, 2.2)
        for y in range(T, 208):
            for x in range(300): px[x, y] = (0, 0, 0, 0)
    if part != '_arch':
        for s in (-1, 1):
            x = X + s * 109; auger(x, G, 74, 140, DEEP, 3 + s, 4.2, .10, .30 * s); scallop(x, G - 134, 44, 34, DEEP, 9, 2 + s); brim(x, G - 132, 82, DEEP, 9); whelk(x, G - 160, 26, 40, DEEP, 5, 2.2, .3 * s, .12, 0); ball(x, G - 92, 8, 8, ROOF['aqua'], 2); lamp(x, G - 92, 30, 'c'); scallop(x, G - 62, 17, 16, ROOF['gold'], 7, 2, False)
            barnacles(x - 14, G - 18, 12, 4 + s, 14, 12); barnacles(x + 14, G - 60, 8, 9 + s, 10, 12)
    hole = lambda x, y: abs(x - X + .5) < 75 and (y >= T or ((x - X + .5) / 75) ** 2 + ((y - T) / 40) ** 2 < 1) and y < G
    for y in range(40, G):
        for x in range(70, 232):
            if not hole(x, y): continue
            side = 75 - abs(x - X + .5)
            if part == '_arch': px[x, y] = (0, 0, 0, 0)
            elif part: px[x, y] = hx(mix('122036', '3a6478', clip(.7 - side / 34 + (noise(x * .2, y * .2, 3) - .5) * .4 - .2 * (int(side) % 6 == 0)))) + (255,) if side < WING and (y >= T or px[x, y][3] == 0 and y > T - 18) else px[x, y] if side >= WING and px[x, y][3] else (0, 0, 0, 0)      # its two wings, folded back
            else: d = math.hypot(x - X, (y - 130) * .95); a = math.atan2(G + 8 - y, x - X + .5); s_ = abs(math.sin((a - math.pi / 2) * 8.5)); px[x, y] = hx(mix('122036', '3f6a80', clip(.80 - d / 150 - .24 * (s_ < .2) + .08 * (s_ > .85) + (noise(x * .2, y * .2, 3) - .5) * .4))) + (255,)
    if not part:
        b(X - 1, T - 38, 3, G - T + 38, '050a14')
        for r in (54, 40, 26):
            for a in range(0, 360): q = math.radians(a); b(X + math.cos(q) * r, 132 + math.sin(q) * r, 2.4, 2.4, '3fb0a8' if a % 24 < 15 else '1a5058')
        ball(X, 132, 15, 15, ROOF['aqua'], 2); lamp(X, 132, 60, 'c')
        for i in range(4): y = 92 + i * 27; [o(77 + k * 7.6, y + 12 * math.sin(k / 19 * math.pi), 3.2, 2.2, 'a08a62' if k % 2 else '5a4a3a') for k in range(20)]
    if part != '_arch':
        for x, h, c in ((20, 86, '2a7674'), (32, 56, '4a9c6c'), (264, 104, '2a7674'), (278, 66, '4a9c6c'), (252, 42, '2a7674')): weed(x, G + 1, h, c, x, 0, 2)
    kit.keep('h_gate' + part, X, G)


HOUSES = {'scallop': h_scallop, 'bakery': lambda: h_scallop('coral', 'aqua', True), 'teal': lambda: h_scallop('teal', 'violet'), 'conch': h_conch, 'conch_bell': lambda: h_conch('h_conch_bell'), 'conch_rose': lambda: h_conch('h_conch_rose', 'rose', ('dfae4a', '7cc4a4'), 'gold'), 'conch_violet': lambda: h_conch('h_conch_violet', 'violet', ('f6d67c', 'f08a9a'), 'teal'), 'urchin': h_urchin, 'urchin_teal': lambda: h_urchin('h_urchin_teal', 'teal', ('185258', '7cc4a4', 'e2f6d8'), 'coral', 'f08a9a'), 'nautilus': h_nautilus, 'coral': h_coral, 'kelp': h_kelp, 'pot': h_pot, 'hall': h_hall, 'palace': h_palace, 'gate': h_gate, 'gate_open': lambda: h_gate('_open'), 'gate_arch': lambda: h_gate('_arch'), **OLD}


HOMES = 'scallop bakery teal conch conch_bell conch_rose conch_violet urchin urchin_teal coral kelp pot nautilus'.split()


def lights_out():
    """The homes with their light out. Only what differs from the lit house is kept: dark glass and a dark door, to lie over the picture that stands there."""
    global ASLEEP
    out = {}
    for n in HOMES:
        kit.parts.clear(); HOUSES[n](); (name, (lit, px, py, _)), = kit.parts.items(); ASLEEP = True; kit.parts.clear(); HOUSES[n](); ASLEEP = False; dark = kit.parts[name][0]
        a, e = lit.load(), dark.load(); over = Image.new('RGBA', lit.size); q = over.load()
        for y in range(lit.height):
            for x in range(lit.width):
                if a[x, y] != e[x, y]: q[x, y] = e[x, y]
        out[name + '_dark'] = (over, px, py, False)
    return out


# ---- things in the streets --------------------------------------------------------------------------------------------------------------------
def t_lamp(): new(34, 64); post(10, 62, 52); kit.keep('p_lamp', 11, 62)
def t_lost():
    """What the page has taken, as a small sign: the grey town alone tells nothing to somebody who sees no colours. And the king on his chair."""
    def out(): kit.l([(4, 19), (19, 4)], '3a1420', 5); kit.l([(4, 19), (19, 4)], 'ff7a6a', 3)
    new(24, 24); o(12, 12, 10, 10, '9ab4c8'); o(12, 12, 9, 9, 'f4ead0'); b(7, 7, 2, 3, '2a3450'); b(15, 7, 2, 3, '2a3450'); o(12, 13, 6, 5, '7a2a4c'); b(6, 8, 12, 5, 'f4ead0'); b(7, 7, 2, 3, '2a3450'); b(15, 7, 2, 3, '2a3450'); b(7, 13, 10, 1, 'ffffff'); out(); kit.keep('s_lost0', 12, 24)
    new(24, 24); kit.poly([(12, 1), (18, 10), (19, 15), (17, 20), (12, 22), (7, 20), (5, 15), (6, 10)], 'dfe6ea'); kit.poly([(12, 4), (17, 11), (17, 15), (15, 19), (12, 20), (9, 19), (7, 15), (7, 11)], '7c8894'); [b(7 + i, 9 + i % 2 * 0 + i, 2, 2, '9aa6b0') for i in range(0, 9, 3)]; b(9, 11, 2, 5, 'dfe6ea'); out(); kit.keep('s_lost1', 12, 24)
    new(24, 24); kit.poly([(1, 7), (17, 7), (22, 12), (17, 18), (1, 18)], '8a6a3a'); kit.poly([(2, 8), (16, 8), (21, 12), (16, 17), (2, 17)], 'f4ead0'); o(17.5, 12.4, 1.5, 1.5, '5a4428'); b(5, 11, 8, 1, '8a6a3a'); b(5, 14, 6, 1, '8a6a3a'); out(); kit.keep('s_lost2', 12, 24)
    import longblue_home; king = longblue_home.grown('oyster', .40); new(king.width + 2, king.height + 2); kit.im.alpha_composite(king, (1, 1)); kit.keep('s_king', king.width / 2 + 1, king.height + 1)


def t_lamp2():
    new(66, 92); b(31, 14, 4, 74, '3a4a5c'); b(31, 14, 1, 74, '9aaea8'); b(26, 84, 14, 5, '4a667c'); b(26, 84, 14, 1, 'c9cfb6'); b(12, 16, 42, 3, 'b98030'); b(12, 16, 42, 1, 'f6d67c'); pearl(33, 10, 5)
    for x in (13, 53): b(x, 18, 1, 5, 'b98030'); jelly(x, 30, 7); lamp(x, 30, 50)
    jelly(33, 34, 6, 'a8f0e8'); lamp(33, 34, 34, 'c'); kit.keep('p_lamp2', 33, 88)


def t_corals():
    for k, (c, n, L, w) in enumerate((('e2647c', 4, 16, 4.6), ('f0905a', 4, 13, 4), ('a07ad0', 4, 15, 4.2), ('f6b8c4', 3, 12, 4), ('58b4c0', 3, 12, 3.6), ('ffd070', 3, 9, 3.4))):
        new(92, 74, 5 + k); [branch(46 + x, 71, L, a, c, n, w) for x, a in ((-4, 2.2), (0, 1.57), (4, .95))]; [o(46 + x, 71, 6, 2.6, '4a667c') or b(43 + x, 69, 5, 1, '9aaea8') for x in (-8, 0, 8)]; kit.keep(f'p_coral{k}', 46, 72)


def t_weeds():
    for f in range(6):
        for k, (h, c, n) in enumerate(((92, '58a868', 3), (64, '94bc58', 3), (44, '3f9a8a', 4))):
            new(64, h + 6, 3); [weed(32 + (i - (n - 1) / 2) * 11, h + 4 - (i % 2) * 2, int(h * (1 - .16 * ((i * 2) % 3))), mix(c, ('2a7674', 'd2de84')[i % 2], .18), i * 1.7 + k, f / 6, 1) for i in range(n)]; kit.keep(f'p_weed{k}-{f}', 32, h + 4)
        for k, c in enumerate(('ff9ab8', 'ffb870', '9ae0d8')):                                                                                     # anemones
            new(34, 26); o(17, 21, 8, 4, mix(c, '4a1838', .5)); o(16, 20, 7, 3, mix(c, '7a2a4c', .3))
            for i in range(9): a = math.pi * (.12 + .76 * i / 8); q = 14 + 2 * (i % 2); X = 17 + math.cos(a) * q + 1.6 * math.sin(f / 6 * math.tau + i * .7); Y = 20 - math.sin(a) * q; l([(17 + math.cos(a) * 5, 18), (X, Y)], mix(c, '7a2a4c', .15 * (i % 2)), 2); b(X - 1, Y - 1, 2, 2, mix(c, 'fff8e0', .6))
            kit.keep(f'p_anem{k}-{f}', 17, 23)


def t_fountain():
    """The heart of the square: two tails of stone hold up the city's first pearl."""
    for f in range(4):
        new(180, 168, 2); q = lambda y, rx, ry, c: o(90, y, rx, ry, c)
        q(146, 84, 19, '5a6c92'); q(143, 84, 19, 'a8b8cc'); q(141, 83, 18, 'eae8d8'); q(141, 76, 15, '5a6c92'); q(142, 75, 14, '1e5a80'); q(143, 72, 12, '2f86a4')
        for i in range(26): a = i * 2.4 + f * .5; x, y = 90 + math.cos(a) * (18 + (i * 11) % 50), 143 + math.sin(a) * (3 + (i * 7) % 8); b(x, y, 5 - i % 3, 1, ('9adcd4', 'dcfaec')[i % 2])
        b(76, 104, 28, 38, '8294b4'); b(76, 104, 9, 38, 'eae8d8'); b(99, 104, 5, 38, '5a6c92'); o(90, 104, 20, 6, 'ccd6d8'); o(89, 102, 19, 5, 'fffaea')
        for s in (-1, 1):
            pts = [(90 + s * (6 + 20 * math.sin(i / 22 * 2.6)), 104 - i * 2.4, 7.4 - i * .16) for i in range(23)]
            for i, (x, y, rr) in enumerate(pts): o(x + 1, y, rr, rr * .8, '5a6c92'); o(x, y, rr - .6, rr * .7, 'a8b8cc'); o(x - rr * .35, y - 1, rr * .5, rr * .5, 'eae8d8'); i % 3 or b(x - 2, y, 5, 1, '8294b4')
            X, Y = pts[-1][:2]; poly([(X, Y + 4), (X + s * 24, Y - 10), (X + s * 13, Y + 3), (X + s * 26, Y + 12)], 'a8b8cc'); poly([(X, Y + 2), (X + s * 24, Y - 10), (X + s * 13, Y + 1)], 'fffaea')
        ball(90, 34, 27, 27, ROOF['pearl'], 4); o(80, 23, 7, 6, 'ffffff'); lamp(90, 34, 130, 'w'); b(72, 58, 36, 5, 'dfae4a'); b(72, 58, 36, 1, 'fff4c0')
        for i in range(9):                                                                                                                         # arcs of light water
            for s in (-1, 1): u = ((i + f / 4) / 9); x = 90 + s * (18 + 48 * u); y = 100 - 70 * u + 108 * u * u; b(x, y, 2, 3, 'dcfaec'); b(x - s * 2, y + 1, 1, 2, '9adcd4')
        for i in range(8): a = math.pi * (.1 + .8 * i / 7); scallop(90 + math.cos(a) * 80, 156 + math.sin(a) * 6 - 4, 6, 6, ROOF[('rose', 'gold')[i % 2]], 5, i, False)
        kit.keep(f'p_fountain-{f}', 90, 150)


def bowl(cx, y, w, h, tones, seed=0, ribs=9):
    """The lower half of a great clam, for a counter."""
    t_ = ROOF.get(tones, tones)
    def f(a, e):
        j = (e - y) / h; u = (a - cx) / (w / 2)
        if not 0 <= j <= 1 or abs(u) > .60 + .40 * (1 - j ** 1.9) ** .5: return None
        q = math.atan2(y + h * 1.9 - e, a - cx); s = abs(math.sin((q - math.pi / 2) * ribs * 1.5)); return .70 - u * .28 - j * .20 - .24 * (s < .22) + .11 * (s > .84) - .09 * (int(math.hypot(a - cx, y + h * 1.9 - e)) % 8 == 0) + (noise(a * .3, e * .3, seed) - .5) * .16 - (.16 if e < y + 3 else 0)
    paint(f, cx - w / 2, y, cx + w / 2, y + h, t_)
    n = 13; r = w / n / 2                                                  # its wavy lip
    for i in range(n): x = cx - w / 2 + r * (2 * i + 1); o(x, y + 1 - 1.4 * math.sin(i * 1.57), r + 1, 3.6, 'b99aa8'); o(x - .4, y - 1.4 * math.sin(i * 1.57), r + .6, 2.8, 'fff4e4'); b(x - 2, y - 2 - 1.4 * math.sin(i * 1.57), 3, 1, 'ffffff')


def stem(x, g, h, col, seed=0, w=5):
    """A post of coral: knots and short arms."""
    q = random.Random(seed); lean = lambda k: 1.4 * math.sin(k * 5 + seed)
    for i in range(int(h)): k = i / h; W_ = w * (1.1 - .25 * k); X = x + lean(k); b(X - W_ / 2, g - i, W_, 1, mix(col, '2a1838', .30)); b(X - W_ / 2, g - i, W_ * .66, 1, col); b(X - W_ / 2, g - i, max(1, W_ * .28), 1, mix(col, 'fff0dc', .45))
    for i in range(3): k = (i + .7) / 3.4; s = 1 if (i + seed) % 2 else -1; X, Y = x + lean(k), g - h * k; l([(X, Y), (X + s * 6, Y - 6)], col, 3); o(X + s * 6, Y - 6, 2.2, 2.2, mix(col, 'fff0dc', .5))
    o(x, g, w * .9, 2.4, mix(col, '2a1838', .35))


def t_market():
    for name, c, bowl_, goods in (('coral', 'rose', 'pearl', 'pearls'), ('teal', 'teal', 'coral', 'pots'), ('gold', 'gold', 'aqua', 'fruit')):
        new(116, 104, 4); X = 58; G = 100; [stem(x, G, 62, ('e2647c', 'f0905a', 'a07ad0')[('coral', 'teal', 'gold').index(name)], i + 2) for i, x in enumerate((11, 105))]; bowl(X, 66, 100, 34, bowl_, 3)
        scallop(X, 36, 54, 32, ROOF[c], 11, 5); brim(X, 38, 108, ROOF[c], 13)
        for i in range(7):
            x = 16 + i * 14
            if goods == 'pearls': scallop(x, 66, 6.5, 6, ROOF[('violet', 'rose')[i % 2]], 5, i, False); pearl(x, 61, 3); pearl(x - 4, 63, 2)
            if goods == 'pots': o(x, 60, 5, 6.4, ('8e3428', '185258', '8a5420')[i % 3]); o(x - .6, 59.4, 4.2, 5.6, ('e2845a', '4a9c8c', 'dfae4a')[i % 3]); o(x - 1.6, 57.6, 1.8, 2.8, ('ffdcb8', 'bce6c4', 'fff4c0')[i % 3]); o(x, 53.6, 3.6, 1.6, 'fff2cc'); o(x, 53.8, 2.2, .8, '2a2038')
            if goods == 'fruit': [o(x + e, 62 - (e == 0) * 5, 3.8, 3.6, mix(q, '4a1838', .3)) or o(x + e - .5, 61.5 - (e == 0) * 5, 3.2, 3, q) or b(x + e - 2, 60 - (e == 0) * 5, 2, 1, 'fffbe0') for e, q in ((-4, 'e2647c'), (4, 'f6b050'), (0, '94bc58'))]
        for x in (24, 92): b(x, 41, 1, 4, 'b98030'); jelly(x, 49, 5); lamp(x, 49, 36)
        swag(32, 84, 42, 4, 11); skirt(20, 44, G, ROOF['pearl'], 5, 3); skirt(72, 96, G, ROOF[c], 5, 4); weeds(0, 12, G + 1, 2, 3); kit.keep('p_stall_' + name, X, G)


def t_built():
    new(160, 108, 3); X, G = 80, 104                                                                                                                  # the stage: a shell that throws every voice as far as the palace
    scallop(X, 82, 72, 74, ROOF['rose'], 13, 3); scallop(X, 82, 58, 60, '3a1c44 52285e 7a3a72 a85a86 d08a98 f0c0b0', 11, 5, False); [drapes(X + s * 50 - 12, X + s * 50 + 12, 34 + 6, 7, 3 + s, (24, 40)) for s in (-1, 1)]
    body(X, G, 142, 24, NACRE, 4, 17, .02, .02, 9, 0, .98); brim(X, 82, 146, ROOF['gold'], 19); swag(X - 66, X + 66, 89, 6, 26); [b(X + s * 46, 34, 1, 8, 'b98030') or jelly(X + s * 46, 46, 6) or lamp(X + s * 46, 46, 40) for s in (-1, 1)]; pearl(X, 10, 4); skirt(X - 70, X - 34, G, ROOF['rose'], 6, 1); skirt(X + 34, X + 70, G, ROOF['pearl'], 6, 2); kit.keep('p_stage', X, G)
    new(66, 70, 2); X, G = 33, 67; stem(9, G, 50, 'e2647c', 1); stem(57, G, 50, 'e2647c', 2)                                                            # the tide board: a slab of nacre, and starfish for pins
    paint(lambda x, y: None if (abs(x - X) / 30) ** 5 + (abs(y - 32) / 20) ** 5 > 1 else .70 - (x - X) / 60 * .4 + (noise(x * .10, y * .24, 4) - .5) * .5 if (abs(x - X) / 27.4) ** 5 + (abs(y - 32) / 17.4) ** 5 < 1 else .18, 0, 8, 66, 56, NACRE)
    for x, y, w, h, c in ((9, 19, 14, 19, 'fffaf0'), (26, 17, 13, 13, 'dcfaec'), (42, 20, 14, 20, 'fffaf0'), (27, 34, 12, 11, 'fcd0b4')): b(x + 1, y + 1, w, h, '8a94b0'); b(x, y, w, h, c); [b(x + 2, y + 5 + q * 3, w - 5 + q % 2, 1, '7a88a8') for q in range((h - 6) // 3)]; star(x + w / 2, y + 1, 3, 'ff8a68')
    scallop(X, 14, 15, 13, ROOF['gold'], 7, 1, False); pearl(X, 2, 2.4); kit.keep('p_board', X, G)
    for f in range(4):                                                                                                                              # Veil’s washing line
        new(178, 78, 2); G = 75; stem(8, G, 66, 'f0905a', 1); stem(170, G, 66, 'f0905a', 4); [b(10 + i, 12 + 7 * math.sin(i / 158 * math.pi), 1, 1, 'fff2dc') for i in range(158)]
        for i, (c, w, h) in enumerate((('9adcd4', 22, 26), ('fcd0b4', 18, 32), ('fffaf0', 26, 28), ('e2cef0', 18, 24), ('f6d67c', 20, 30))):
            x = 20 + i * 29; top = 13 + 7 * math.sin((x - 4 + w / 2) / 170 * math.pi)
            for j in range(h): k = 1.8 * math.sin(j * .18 + f / 4 * math.tau + i) * j / h; b(x + k, top + j, w, 1, c if j % 7 != 5 else mix(c, '8a6a9a', .2)); b(x + k, top + j, 3, 1, mix(c, 'ffffff', .5)); b(x + k + w - 3, top + j, 3, 1, mix(c, '5a4a80', .3))
            [scallop(x + e, top + 2, 2.6, 4, ROOF['gold'], 3, i, False) for e in (3, w - 4)]
        kit.keep(f'p_wash-{f}', 89, G)
    for f in range(4):                                                                                                                              # the noodle pot, on a chimney of warm water
        new(74, 90); X, G = 37, 86; body(X, G, 54, 34, ROSY, 6, 7, .04, .16, 8); o(X, 74, 12, 10, '2a2038'); o(X, 76, 9, 7, 'dc7c30'); o(X, 77, 6, 5, 'ffd27a'); o(X, 78, 3, 3, 'fffbe0'); lamp(X, 75, 34, 'f'); o(X, 50, 25, 12, '3a2a44'); o(X - 1, 48, 24, 10, '6a5a7c'); o(X - 6, 46, 12, 6, '8a7a9c'); o(X, 42, 24, 7.4, 'c4b0c4'); o(X - .5, 41.4, 23, 6.6, 'e8dce4'); o(X, 42, 20, 5, '2f7048'); [pearl(X - 20 + i * 8, 53 + 3.4 * math.sin(math.pi * i / 5), 1.6) for i in range(6)]
        for i in range(7): x = 22 + i * 5; b(x, 40 + math.sin(i + f) * 1.4, 5, 1, ('d2de84', '94bc58')[i % 2])
        for i in range(6): u = (i / 6 + f / 4 / 6 * 1.5) % 1; o(X + math.sin(i * 2.1 + u * 4) * 10, 35 - u * 32, 2.6 - u * 1.4, 2.6 - u * 1.4, mix('dcfaec', '58b4c0', u * .6))
        skirt(12, 24, G, ROOF['coral'], 5, 2); skirt(50, 62, G, ROOF['pearl'], 5, 3); kit.keep(f'p_pot-{f}', X, G)


def t_small():
    new(60, 34); scallop(30, 22, 27, 21, ROOF['rose'], 9, 2, False); b(5, 21, 50, 6, 'a84460'); b(5, 21, 50, 2, 'eb9a90'); [b(x, 27, 5, 5, '4a667c') for x in (9, 46)]; kit.keep('p_bench', 30, 32)
    new(54, 44); o(27, 18, 25, 10, '5a6c92'); o(27, 16, 25, 10, 'ccd6d8'); o(26, 15, 23, 8, 'fffaea'); b(24, 24, 7, 17, '8294b4'); b(24, 24, 2, 17, 'eae8d8'); o(27, 41, 11, 3, '5a6c92')
    for x, y in ((15, 14), (38, 17)): o(x, y, 6, 3, '2a7674'); o(x, y - 1, 5, 2, '94bc58'); b(x - 3, y - 2, 5, 1, 'd2de84')
    kit.keep('p_table', 27, 42)
    for k, c in enumerate(('coral', 'teal')): new(36, 48); ball(17, 28, 14, 18, ROOF[c], 3, None, lambda x, y, i, j: -.24 if y in (24, 25) else 0); b(9, 4, 16, 9, v_mid(ROOF[c], 2)); b(9, 4, 6, 9, v_mid(ROOF[c], 4)); b(6, 2, 22, 4, v_mid(ROOF[c], 3)); b(6, 2, 22, 1, v_mid(ROOF[c], 5)); kit.keep(f'p_jar{k}', 17, 46)
    new(52, 40); scallop(26, 24, 24, 22, ROOF['violet'], 9, 2, False); o(26, 27, 23, 9, '463070'); o(26, 26, 20, 7, 'e2cef0'); pearl(26, 23, 6); lamp(26, 23, 26, 'w'); b(4, 30, 44, 5, '6a4c98'); b(6, 30, 40, 1, 'b89cd8'); kit.keep('p_clam', 26, 36)
    for k in range(3):
        w = (44, 62, 30)[k]; new(w, 40, k + 3); f = lambda x, y: None if ((x - w / 2) / (w / 2 - 1)) ** 2 + ((y - 38) / 32) ** 2 > 1 + .24 * (noise(x * .2, y * .2, k) - .5) else .72 - (x - w / 2) / w * .5 - (y - 8) / 34 * .35 + (noise(x * .25, y * .3, k) - .5) * .4
        paint(f, 0, 0, w, 38, STONE); weeds(4, w - 4, 39, 3 + k % 2, k); kit.keep(f'p_rock{k}', w / 2, 37)
    for k, c in enumerate(('ff9a78', 'ffd070', 'e88ab8')): new(20, 18); [poly([(10 + math.cos(a) * 9, 9 + math.sin(a) * 7.4), (10 + math.cos(a + .75) * 3.6, 9 + math.sin(a + .75) * 3), (10 + math.cos(a - .75) * 3.6, 9 + math.sin(a - .75) * 3)], mix(c, '4a1838', .12 * (i % 2))) for i, a in enumerate(i_ * math.tau / 5 - 1.57 for i_ in range(5))]; o(9, 8, 2.6, 2, mix(c, 'fff8e0', .5)); kit.keep(f'p_star{k}', 10, 16)
    for k, c in enumerate(('rose', 'pearl', 'gold')): new(20, 16); scallop(10, 13, 8, 10, ROOF[c], 5, k, False); kit.keep(f'p_shell{k}', 10, 13)
    new(230, 60); [b(3 + i, 6 + 26 * math.sin(i / 224 * math.pi), 1, 1, 'd8ccb0') for i in range(224)]                                                                    # a string of lights over the street
    for i in range(1, 12): x = 3 + i * 18.6; y = 6 + 26 * math.sin((x - 3) / 224 * math.pi); c = ('ffd27a', 'f6a0b0', 'a8f0e8')[i % 3]; b(x, y, 1, 4, 'd8ccb0'); jelly(x, y + 9, 5, c); i % 2 and lamp(x, y + 9, 34)
    kit.keep('p_string', 115, 58)


def v_mid(tones, k): return tones.split()[k]


def t_air():
    """The Stair of Air: what Fathom breathes out, one ring after the other."""
    for f in range(6):
        new(96, 250, 4)
        for i in range(30):
            u = (i + f / 6) / 30; y = 236 - u * 226; w = 24 + 9 * math.sin(i * 1.3) + u * 10; x = 48 + math.sin(i * .9 + f / 6 * 1.0) * 5; px = kit.im.load(); a = 1 - u * .85
            for j in range(-3, 4):
                for q in range(int(-w), int(w) + 1):
                    d = (q / w) ** 2 + (j / 3.4) ** 2
                    if .55 < d < 1 and 0 <= x + q < 96 and 0 <= y + j < 250: px[int(x + q), int(y + j)] = hx('dcfaec' if q < 0 and j < 1 else '9adcd4') + (int(230 * a),)
        for i in range(34): u = ((i * .618) % 1 + f / 6 * .2) % 1; r_ = 1 + (i * 7) % 4; x = 48 + math.sin(i * 2.7) * 32; y = 238 - u * 230; o(x, y, r_, r_, '58b4c0'); o(x - .4, y - .4, r_ - .7, r_ - .7, 'bce8e4'); b(x - r_ * .5, y - r_ * .5, 1, 1, 'ffffff')
        kit.keep(f'p_air-{f}', 48, 238)
    new(170, 70); o(85, 40, 82, 27, '2f4660'); o(85, 37, 82, 27, '9aaea8'); o(85, 36, 80, 25, 'eae8d8'); o(85, 37, 60, 18, 'b98030'); o(85, 36, 60, 18, 'f6d67c'); o(85, 37, 56, 16, '1e5a80'); o(85, 38, 52, 14, '58b4c0'); o(85, 39, 40, 10, 'bcf0ec'); lamp(85, 38, 90, 'c')
    for i in range(12): a = i / 12 * math.tau; scallop(85 + math.cos(a) * 70, 40 + math.sin(a) * 21.5, 7, 6, ROOF[('rose', 'pearl')[i % 2]], 5, i, False)
    kit.keep('p_airbase', 85, 36)


def t_eye():
    """Fathom looks. First shut, then not."""
    for k, gap in enumerate((0, .25, .6, 1.0)):
        new(230, 130, 3); lid = lambda x: 40 * math.sqrt(max(0, 1 - ((x - 115) / 104) ** 2)); px = kit.im.load(); sk = v.ramp('12283e 1c3c54 2c546c 44748a 6c9aa6 a0c4c4')
        for y in range(130):
            for x in range(230):
                q = ((x - 115) / 113) ** 2 + ((y - 66) / 62) ** 2
                if q > 1: continue
                h = lid(x) * gap; e = abs(y - 68)
                if e < h and abs(x - 115) < 104:
                    d = math.hypot(x - 115, (y - 68) * 1.0); c = lerp(hx('8fb4b8'), hx('d8e8dc'), clip(1 - abs(x - 115) / 110)); a = math.atan2(y - 68, x - 115)
                    if d < 56: c = lerp(hx('0c3a48'), hx('3fae9c'), clip((d - 16) / 44 + (noise(a * 8, d * .08, 2) - .5) * .8))
                    if 34 < d < 56 and y > 68: c = lerp(c, hx('f0c468'), clip((d - 34) / 30) * .55)
                    if 53 < d < 56: c = hx('0a2c3a')
                    if d < 25: c = hx('050d1a')
                    if math.hypot(x - 100, y - 50) < 9: c = hx('ffffff')
                    if math.hypot(x - 131, y - 84) < 5: c = hx('bcf0ec')
                    if d < 25 and (x * 73 + y * 151 + x * y) % 61 == 0: c = hx('ffd27a')
                    if y - 68 < -h + 9: c = lerp(c, (10, 26, 44), .45)
                    px[x, y] = tuple(int(i) for i in c) + (255,)
                else:
                    t = .55 - (y - 66) / 130 * .5 - (x - 115) / 230 * .3 + (noise(x * .06, y * .22, 5) - .5) * .5 + (.22 if h <= e < h + 4 else -.22 if h + 4 <= e < h + 7 and abs(x - 115) < 104 else 0) - .28 * (abs(math.hypot((x - 115) / 113, (y - 66) / 62) - .82) < .03); px[x, y] = sk[int(clip(t, 0, .999) * 6)] + (int(255 * clip((1 - q) * 5)),)
        if k == 0: [b(20 + i * 10, 68 + 5 * math.sin(i / 19 * math.pi), 9, 3, '0e2034') for i in range(19)]
        kit.keep(f'p_eye{k}', 115, 66)


def t_swimmers():
    for k, (a, c) in enumerate((('f6a85a', 'fff0c0'), ('7ce0d0', 'e0fff4'), ('e2647c', 'ffd8d0'), ('b89cf0', 'f0e4ff'), ('ffe08a', 'ffffff'))):
        for f in range(2): new(14, 10); o(8, 5, 4.6, 2.8, a); o(7.4, 4, 3.4, 1.4, c); poly([(4, 5), (0, 1 + f), (1, 5), (0, 9 - f)], mix(a, '4a1838', .15)); b(10, 4, 1, 1, '1c1430'); kit.keep(f's_fish{k}-{f}', 7, 5)
    for f in range(4):
        w = math.sin(f / 4 * math.tau); new(90, 56); poly([(45, 14), (4, 26 - w * 12), (24, 32 - w * 3), (45, 38), (66, 32 - w * 3), (86, 26 - w * 12)], '2f6a94'); poly([(45, 14), (4, 26 - w * 12), (24, 26 - w * 5), (45, 30)], '58a0c4'); o(45, 25, 10, 13, '3f82ac'); o(43, 21, 6, 8, '7cc4dc'); l([(45, 36), (45 + w * 2, 46), (45 - w * 2, 55)], '2f6a94', 2); [o(x, 13, 2, 2.6, 'e0fff4') or b(x, 12, 1, 2, '1c1430') for x in (39, 51)]; [b(30 + i * 5, 24 + i % 2 * 5, 2, 2, 'dcfaec') for i in range(7)]; kit.keep(f's_manta-{f}', 45, 28)
        new(66, 44); poly([(22, 26), (8, 14 - w * 9), (14, 26)], '58964c'); shell = lambda x, y, i, j: -.3 if (x + y // 7 * 5) % 11 == 0 or y % 8 == 0 else .05; ball(32, 24, 19, 13, ROOF['kelp'], 2, None, shell); o(54, 21, 7, 6, '94bc58'); o(52, 19, 4, 3, 'd2de84'); b(56, 19, 2, 3, '1c1430'); b(56, 19, 1, 1, 'ffffff'); poly([(42, 28), (34, 42 + w * 2), (28, 38 + w * 4), (32, 28)], '94bc58'); poly([(16, 28), (6, 36 + w * 3), (12, 26)], '94bc58'); kit.keep(f's_turtle-{f}', 33, 24)
        for k, c in enumerate(('ffb8dc', 'a8e8f0', 'ffe0a0')):                                                                                         # lantern jellyfish, as large as a door
            new(48, 78); q = 1 + .10 * w
            for i in range(7): x = 10 + i * 4.8; [b(x + 2.6 * math.sin(y * .16 + f / 4 * math.tau + i), 24 + y, 2 if y < 26 else 1, 1, mix(c, '3a6ab0', y / 60)) for y in range(20 + (i * 13) % 30)]
            top = [(x, y) for y in range(2, 27) for x in range(48) if ((x - 24) / (20 * q)) ** 2 + ((y - 26) / (23 / q)) ** 2 < 1]; px = kit.im.load()
            for x, y in top: t = .8 - (x - 14) / 50 - (y - 6) / 60 + .25 * (((x - 17) / 6) ** 2 + ((y - 11) / 5) ** 2 < 1); px[x, y] = hx(mix(mix(c, '4a4a90', .5), 'ffffff', clip(t))) + (238,)
            [o(5 + i * 5.4, 26, 3, 2.6, mix(c, 'ffffff', .45)) for i in range(8)]; lamp(24, 16, 44, 'w'); kit.keep(f's_jelly{k}-{f}', 24, 40)
    for k, r_ in enumerate((2, 3, 5, 8)): new(20, 20); px = kit.im.load(); [px.__setitem__((x, y), (214, 248, 240, int(255 * clip(.12 + (.75 if math.hypot(x - 10, y - 10) > r_ - 1.2 else 0) * (.6 + .4 * math.cos(math.atan2(y - 10, x - 10) + 2.3)))))) for y in range(20) for x in range(20) if math.hypot(x - 10, y - 10) <= r_]; b(10 - r_ * .5, 10 - r_ * .5, max(1, r_ // 3), max(1, r_ // 3), 'ffffff'); kit.keep(f's_bubble{k}', 10, 10)


def t_story():
    """What the story puts into one's hand."""
    new(30, 26); poly([(2, 24), (3, 6), (8, 14), (12, 3), (15, 12), (18, 2), (22, 14), (27, 5), (28, 24)], 'fff6dc'); poly([(22, 14), (27, 5), (28, 24), (22, 24)], 'd8ccb0'); [b(6, 16 + q * 3, 14 - q * 3, 1, '6a7a9a') for q in range(3)]; b(3, 23, 25, 2, 'd8ccb0'); pearl(12, 4, 1.6); kit.keep('i_receipt_crown', 15, 25)
    new(30, 34); poly([(3, 2), (26, 4), (27, 30), (20, 32), (4, 31)], 'fff8e4'); poly([(20, 32), (27, 30), (26, 24)], 'd8ccb0'); b(3, 2, 23, 2, 'e8dcc0'); [b(6, 8 + q * 4, 15 - (q * 5) % 7, 1, '2a3a6a') for q in range(5)]; o(20, 25, 3, 2, '2a3a6a'); kit.keep('i_page', 15, 31)
    new(34, 26); poly([(1, 5), (17, 8), (33, 5), (33, 23), (17, 26), (1, 23)], '7a2a4c'); poly([(3, 3), (17, 6), (17, 23), (3, 20)], 'fff8e4'); poly([(17, 6), (31, 3), (31, 20), (17, 23)], 'efe2c4'); [b(5, 7 + q * 3, 9, 1, '6a7a9a') or b(20, 7 + q * 3, 8, 1, '6a7a9a') for q in range(4)]; kit.keep('i_salesbook', 17, 25)
    new(38, 32); b(0, 0, 38, 32, 'b98030'); b(0, 0, 38, 2, 'fff4c0'); b(0, 0, 2, 32, 'f6d67c'); b(4, 4, 30, 24, '2f6a94'); b(4, 20, 30, 8, 'c8b088'); [o(x, 14, 4.4, 4.4, h) or o(x + .5, 15, 3, 3, 'ffd8b8') or b(x - 3, 19, 7, 5, t) for x, h, t in ((12, '3a9ad8', 'f6fbff'), (25, 'f0a0c4', 'ffe0f0'))]; b(16, 12, 2, 12, '875534'); b(13, 9, 9, 5, 'fff2cc'); b(14, 11, 6, 1, '875534'); kit.keep('i_painting', 19, 31)
    new(40, 26); o(16, 15, 15, 9, '1e3f7c'); o(16, 13, 15, 9, '3a6ec0'); o(16, 13, 12, 7, '1c3260'); o(15, 12, 10, 5, '2a4a8c'); b(29, 11, 11, 4, '5e3826'); b(29, 11, 11, 1, 'b07c4c'); b(4, 8, 5, 2, '8ab8f0'); b(20, 19, 4, 2, '14264a'); kit.keep('i_bluepan', 18, 24)
    new(34, 22); o(17, 13, 16, 8, 'a85c28'); o(16, 11, 15, 8, 'e09a4a'); o(14, 9, 11, 5, 'f8c878'); [l([(7 + i * 7, 6), (10 + i * 7, 13)], 'a85c28', 2) for i in range(3)]; kit.keep('i_loaf', 17, 20)
    new(26, 26); ball(13, 13, 11, 11, ROOF['aqua'], 2); o(9, 8, 3, 3, 'ffffff'); lamp(13, 13, 40, 'c'); kit.keep('i_breathpearl', 13, 24)
    for k, c in enumerate(('ffe08a', 'a8f0e8', 'ffb0c8')): new(18, 22); o(5, 17, 4.6, 3.6, c); b(8, 3, 2, 14, c); b(8, 3, 8, 3, c); b(14, 3, 2, 6, c); b(3, 15, 2, 2, 'ffffff'); kit.keep(f'i_note{k}', 9, 20)


def song_rock():
    """Where Nerissa sings on the evenings on which the song is heard: a flat rock at Mermaid Shoal with a great shell at its back."""
    for f in range(3):
        new(172, 116, 5)
        for cx, w, h, k in ((132, 60, 66, 4), (38, 56, 44, 7)):                                                                                       # two rocks behind it
            s_ = lambda x, y: None if abs((x - cx) / (w / 2)) ** 2.4 + ((y - 104) / h) ** 2 > 1 + .26 * (noise(x * .16, y * .16, k) - .5) else .66 - (x - cx) / w * .62 - (y - 104 + h) / h * .34 + (noise(x * .2, y * .34, k) - .5) * .44
            paint(s_, cx - w / 2 - 4, 104 - h - 6, cx + w / 2 + 4, 104, STONE)
        scallop(86, 76, 43, 58, ROOF['pearl'], 9, 3); scallop(86, 76, 31, 42, 'a08098 c49cb0 e0bcc4 f4d8d4 fff0e4 fffdf4', 9, 5, False)                    # the shell, rosy inside
        def seat(x, y):
            i = (x - 86) / 62; top = 76 + 7 * abs(i) ** 3 + (noise(x * .12, 2, 9) - .5) * 5
            if abs(i) > 1 - .10 * noise(3, y * .2, 4) or y < top - 6 * (1 - i * i) ** .5: return None
            if y < top + 5 * (1 - i * i) ** .5: return .80 - i * .16 + (noise(x * .24, y * .5, 6) - .5) * .30                                             # the flat of it
            crack = noise(x * .13, y * .06, 12); return .50 - i * .30 - (y - top) / 30 * .34 + (noise(x * .2, y * .26, 8) - .5) * .42 - (.22 if abs(crack - .5) < .025 else 0)
        paint(seat, 22, 62, 150, 105, STONE)
        for i, (x, h, c) in enumerate(((34, 15, '2a7674'), (41, 20, '4a9c6c'), (47, 12, '2a7674'), (118, 18, '4a9c6c'), (126, 13, '2a7674'), (131, 20, '6ab060'))):   # kelp hangs over its edge
            for j in range(h): q = x + math.sin(j * .4 + i + f * .7) * 1.6 * j / h; b(q, 80 + j, 3, 1, mix(c, '0e3a3c', j / h * .7)); b(q, 80 + j, 1, 1, mix(c, 'fff4c0', .3))
        star(64, 92, 6, 'ff9a78'); star(108, 95, 5, 'ffd070'); [pearl(x, y, 2.2) for x, y in ((55, 79), (59, 81), (115, 80))]; [o(x, y, 2.4, 1.8, 'efe6c4') or b(x - 1, y - 1, 2, 1, '4a667c') for x, y in ((78, 96), (83, 98), (91, 95), (46, 94), (124, 97))]
        for k in range(24):                                                                                                                         # the water at its foot
            x = 13 + k * 6.3; u = math.sin(k * 1.9 + f * 2.09); o(x, 104.5 + (k * 7 % 3) * .8 + u * .6, 5 + u * 1.6, 1.5 + .5 * (k % 2), ('a4dcec', 'cdeff5', 'ffffff')[(k * 5 + f) % 3])
        lamp(86, 50, 62, 'c'); lamp(86, 62, 34, 'w'); kit.keep(f'p_songrock-{f}', 86, 103)


def star(x, y, r, c):
    for i in range(5):
        a = i * math.tau / 5 - 1.57; poly([(x + math.cos(a) * r, y + math.sin(a) * r * .84), (x + math.cos(a + .75) * r * .4, y + math.sin(a + .75) * r * .34), (x + math.cos(a - .75) * r * .4, y + math.sin(a - .75) * r * .34)], mix(c, '4a1838', .12 * (i % 2)))
    o(x - 1, y - 1, 1.8, 1.4, mix(c, 'fff8e0', .5))


THINGS = {'lamp': t_lamp, 'lost': t_lost, 'lamp2': t_lamp2, 'corals': t_corals, 'weeds': t_weeds, 'fountain': t_fountain, 'market': t_market, 'built': t_built, 'small': t_small, 'air': t_air, 'eye': t_eye, 'swimmers': t_swimmers, 'story': t_story, 'songrock': song_rock}


def furniture():
    """What one can carry home from down here: furn_MER_01 to 05, as large as in life. They are packed with the marks of the small map, for the house looks for them there."""
    new(46, 50, 3)                                                                                                               # Coral Chair: a shell to lean on, arms of coral
    scallop(23, 30, 16, 22, ROOF['rose'], 7, 4, False); [pearl(23 + math.cos(math.pi * (k + .5) / 7) * 16.4, 30 - math.sin(math.pi * (k + .5) / 7) * 22.6, 1.5) for k in range(7)]
    b(8, 29, 31, 8, 'c06078'); b(8, 29, 31, 2, 'fcd0b4'); b(8, 35, 31, 2, '7a2a4c'); paint(lambda x, y: .74 - abs(x - 20) / 34 - (y - 27) / 16 + (noise(x * .3, y * .5, 5) - .5) * .2 if abs(x - 23) < 14 - abs(y - 30) * .5 else None, 8, 26, 38, 33, '2a5a74 3f86a0 66b0c0 a4dcd8 e4fbf0')
    for s in (-1, 1): branch(23 + s * 15, 45, 9, math.pi / 2 + s * .12, 'eb8a7a', 3, 3.6); b(23 + s * 13 - 2, 36, 4, 10, 'c05848'); b(23 + s * 13 - 2, 36, 1, 10, 'f6b088')
    kit.keep('furn_MER_01', 23, 46)
    new(56, 58, 5); [(b(x, 8, 3, 47, '875534'), b(x, 8, 1, 47, 'dcae74'), b(x - 2, 53, 7, 3, '5e3826')) for x in (3, 50)]         # Kelp Curtain: it hangs still in a room, and one waits for it to move
    for i in range(15): weed_down(7 + i * 3.1, 9, 34 + (i * 7) % 11, ('4a9c6c', '2a7674', '6cb464', '2f7a5a')[i % 4], i)
    b(1, 6, 54, 4, '875534'); b(1, 6, 54, 1, 'f2cf94'); b(1, 9, 54, 1, '3a2018'); [pearl(8 + i * 10, 11 + (i % 2) * 2, 2) for i in range(5)]; kit.keep('furn_MER_02', 28, 56)
    new(34, 42, 7); b(6, 35, 22, 4, '875534'); b(6, 35, 22, 1, 'dcae74'); b(8, 39, 18, 2, '3a2018')                              # Bubble Jar: water from down there, and a light that swims in it
    paint(lambda x, y: (.52 - (x - 17) / 26 - (y - 20) / 60 + (.34 if ((x - 11) / 2.2) ** 2 + ((y - 16) / 6) ** 2 < 1 else 0)) if ((x - 17) / 11) ** 4 + ((y - 23) / 12.5) ** 4 < 1 else None, 4, 8, 30, 36, '123c5a 1f6484 3490a8 62bcc4 a6e4dc effff6')
    b(11, 8, 12, 4, 'b98030'); b(11, 8, 12, 1, 'f6d67c'); jelly(18, 21, 4.2); [(o(x, y, r, r, 'bfeef0'), b(x - r * .5, y - r * .6, 1, 1, 'ffffff')) for x, y, r in ((12, 29, 1.6), (23, 27, 1.3), (14, 25, 1), (22, 14, 1.2), (20, 31, 1))]; lamp(18, 21, 30, 'w'); kit.keep('furn_MER_03', 17, 40)
    new(46, 58, 9)                                                                                                               # Whale Song Bell: under two ribs that nobody asks about
    for s in (-1, 1): [b(23 + s * (18 - 15 * max(0, (k - 24) / 28) ** 2) - 2, 54 - k, 4, 1, 'fff4d8' if s < 0 else 'dccfae') for k in range(48)]; b(23 + s * 18 - 4, 53, 8, 3, '4a6a80'); b(23 + s * 18 - 4, 53, 8, 1, '9ac4cc')
    b(16, 5, 14, 3, 'e8dcb8'); b(22, 8, 2, 6, 'b98030')
    paint(lambda x, y: (.72 - (x - 23) / 22 - (y - 14) / 70 + (.2 if y > 34 and y < 36 else 0) + (noise(x * .3, y * .3, 2) - .5) * .12) if abs(x - 23) < 5 + (y - 13) * .16 + .042 * max(0, y - 29) ** 2 else None, 8, 13, 38, 40, '3a2410 6a4418 a06a26 d09a3c f2cc6a fff2b8')
    o(23, 42, 2.4, 2.4, 'a06a26'); l([(18, 24), (21, 21), (26, 21), (29, 24), (26, 27), (21, 27), (18, 24)], '8a5420'); b(30, 24, 2, 1, '8a5420'); l([(24, 43), (26, 47), (23, 51)], '58b4c0', 2); kit.keep('furn_MER_04', 23, 56)
    new(40, 36, 11); o(20, 29, 17, 5.4, '463070'); o(20, 28, 16.4, 4.6, '9070bc'); o(18, 27, 12, 2.6, 'b89cd8'); [pearl(x, 31, 1.5) for x in (4, 36)]      # Lullaby Shell: one holds it to one's ear and hears that somebody was asked
    def shell(x, y): u = (x - 20) / 14; w = 9.5 * max(0, 1 - ((u + .1) / 1.1) ** 2) ** .5 * (1 if u < .2 else 1 - (u - .2) * .72); i = (y - 18 + u * 2.4) / max(.6, w); return None if abs(i) > 1 or abs(u) > 1 else .72 - i * .34 - u * .12 - .24 * ((u * 5 + i * .5) % 1 < .16) + (noise(x * .4, y * .4, 3) - .5) * .14
    paint(shell, 5, 6, 35, 29, '4a2a5c 7a4c84 b078a0 e0a4b0 f8d4c4 fff6e4'); o(14, 20, 5, 3.6, 'c05878'); o(14, 20.4, 3.6, 2.4, '7a2a4c'); b(10, 17, 6, 1, 'ffe4d8'); kit.keep('furn_MER_05', 20, 33)


def weed_down(x, y, h, col, seed):
    """A strand that hangs."""
    for i in range(int(h)): t = i / h; w = 2.6 * (1 - t * .7); X = x + math.sin(i * .26 + seed) * 1.2; b(X - w / 2, y + i, max(1, w), 1, mix(col, 'd2de84', .30 * (1 - t))); (i + seed) % 7 or b(X + (1.5 if (i // 7) % 2 else -3), y + i, 2, 2, mix(col, 'ecfae0', .25))


def sheet(names, table, file, wide=1500, back='#1d4a66', zoom=1):
    kit.parts.clear(); [table[n]() for n in names]; x = y = row = 0; spots = []
    for n, (im, *_) in kit.parts.items():
        if x + im.width + 8 > wide: x = 0; y += row + 8; row = 0
        spots.append((im, x, y)); x += im.width + 8; row = max(row, im.height)
    out = Image.new('RGBA', (wide, y + row), back); [out.alpha_composite(im, (a, e)) for im, a, e in spots]; path = os.path.join(os.environ.get('S', tempfile.gettempdir()), 'p' if 'S' in os.environ else '', file); out = out.resize((out.width * zoom, out.height * zoom), 0); out.save(path); print(path, out.size)


# ---- what one cannot walk through -------------------------------------------------------------------------------------------------------------
SOFT = ('p_weed', 'p_star', 'p_shell', 'p_string', 'p_air', 'p_eye', 's_', 'i_', 'p_songrock', 'furn_')                                              # kelp, bubbles, light, what lies flat on the sand, what swims
THIN = {'p_lamp': 5, 'p_lamp2': 8}                                                                                                             # of a lamp only its foot is in the way: half its width


def outline(im, px, py, low=False, slack=2.0, eaves=14):
    """The edge of a picture from its foot to its top, as a few points in units from its pivot. Holes are closed and thin things left out; under wide eaves there is no more room than somebody's shoulder needs."""
    m = im.getchannel('A').point(lambda a: 255 if a > 127 else 0); w, h = m.width + 40, m.height + 40; q = Image.new('L', (w, h)); q.paste(m, (20, 20)); q = q.filter(ImageFilter.MaxFilter(13)).filter(ImageFilter.MinFilter(13)).filter(ImageFilter.MinFilter(7)).filter(ImageFilter.MaxFilter(7)); p = q.load(); rows = []
    foot = min(h - 1, round(py) + 20)
    for y in range(h - 1 if low else foot, -1, -1):
        on = [x for x in range(w) if p[x, y]]
        if on: rows.append((y, on[0], on[-1] + 1))
        elif rows and foot - y > 12: break
    if len(rows) < 4: return []
    foot = rows[0][0] + 1 if low else foot; rows = [(foot, *rows[0][1:])] + rows; a, e = w, 0; wide = []
    for y, l_, r_ in rows[::-1]: a, e = min(a, l_), max(e, r_); wide.append((y, min(l_, a + eaves), max(r_, e - eaves)))
    rows = wide[::-1]; left, right = [(l_, y) for y, l_, _ in rows], [(r_, y) for y, _, r_ in rows]
    def thin(line):                                                                                                                             # Douglas and Peucker
        if len(line) < 3: return line
        (x0, y0), (x1, y1) = line[0], line[-1]; L = math.hypot(x1 - x0, y1 - y0) or 1; far = max(range(1, len(line) - 1), key=lambda i: abs((x1 - x0) * (y0 - line[i][1]) - (x0 - line[i][0]) * (y1 - y0)) / L)
        return thin(line[:far + 1])[:-1] + thin(line[far:]) if abs((x1 - x0) * (y0 - line[far][1]) - (x0 - line[far][0]) * (y1 - y0)) / L > slack else [line[0], line[-1]]
    edge = thin(left) + thin(right)[::-1]; edge = [k for i, k in enumerate(edge) if k != edge[i - 1]]
    return [((x - 20 - px) / 24, (py - y + 20) / 24) for x, y in edge]


def solids():
    """Everything in the city that is in the way, by the picture that stands there. Its weeds, its sign and the shells at its foot are not drawn for this."""
    global weeds, plate, skirt
    was = weeds, plate, skirt; weeds = plate = skirt = lambda *a, **k: None; kit.parts.clear(); [q() for q in HOUSES.values()]; [q() for q in THINGS.values()]; weeds, plate, skirt = was; out = {}
    for n, (im, px, py, _) in longblue.crop(kit.parts).items():
        n, _, frame = n.partition('-')
        if frame not in ('', '0') or n.startswith(SOFT) or n.startswith('h_gate'): continue
        if n in THIN: w = THIN[n] / 24; out[n] = [(-w, 0), (-w, .5), (w, .5), (w, 0)]; continue
        if n == 'p_wash': out[n] = [(-3.4, 0), (-3.4, 2.7), (3.4, 2.7), (3.4, 0)]; continue
        edge = outline(im, px, py, n in ('p_fountain', 'p_table'))
        if edge: out[n] = edge
    gate, _, py, _ = kit.parts['h_gate_open']; left = outline(gate.crop((0, 0, 96, gate.height)), 150, py); out['h_gate'] = left                            # its left pillar with the wing that is folded back; the right one is the same, turned round
    return out


def write_solids():
    out = solids(); path = os.path.join(longblue.OUT, 'PearlSolids.txt'); open(path, 'w', newline='\n').write(''.join(n + ' ' + ' '.join(f'{x:.2f} {y:.2f}' for x, y in out[n]) + '\n' for n in sorted(out))); print('PearlSolids', len(out), 'outlines,', max(map(len, out.values())), 'points at most')


if __name__ == '__main__':
    a = sys.argv[1:]
    if 'pack' in a: dark = lights_out(); kit.parts.clear(); [q() for q in HOUSES.values()]; kit.parts.update(dark); longblue.pack(longblue.crop(kit.parts), 'PearlTown'); kit.parts.clear(); [q() for q in THINGS.values()]; longblue.pack(longblue.crop(kit.parts), 'PearlThings'); write_solids(); sys.exit()
    if 'things' in a: sheet([n for n in a if n in THINGS] or list(THINGS), THINGS, 'pearl_things.png', 1500); sys.exit()
    sheet([n for n in a if n in HOUSES] or list(HOUSES), HOUSES, 'pearl_look.png')
