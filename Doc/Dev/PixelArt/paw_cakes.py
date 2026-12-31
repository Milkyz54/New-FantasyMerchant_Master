"""The houses of the crescent of Pawprint Harbor, every one of them something sweet with ears: the wedding cake that counts, the roll with a fish of
waffle on it, the pie whose lattice is a net, the pancakes that never go cold, the tower of macarons, and all the small ones between them. They have the
names, the frames and the footprints the town knows them by (Pawprint/PawMap.Houses); how sweet things are drawn is in paw_sweets.py.

    python3 paw_cakes.py [out.png [name ...]]     a look at them
"""
import math, random, sys
import kit
from paw_sweets import *
from paw_sweets import LINE
from paw_houses import EYE, MOON, IRON, ROPE, little_fish, ball_, sign, paw_sign, yarn_sign, fish_sign, kettle_sign, crescent, guest, vane, ear, print_, flap, nose, whiskers, tail, finish, cats
from tudor import *
from tudor import GLOW

BLUEB = ['1e2050', '363c84', '5660b4', '828ed6', 'acb8ec', 'd6defc', 'ffffff']; MATCHA = ['26391c', '456230', '6e8e42', '9aba62', 'c2d68c', 'e4f0c0', 'fbfde8']; TOAST = ['4e2408', '7c4012', 'a8621e', 'cc8a38', 'e6b266', 'f8d89c', 'fff0cc']; COCOA = ['26120e', '46241a', '6e3e2a', '98604a', 'c08a70', 'e2b8a0', 'f8e2d2']
GLASS = ['5c7c96', '86aabe', 'b0d0dc', 'd0e8ee', 'e8f6f8', 'f8ffff', 'ffffff']; TEA = ['5a2c14', '84481e', 'b06c32', 'd09050', 'e6b478', 'f6d6a8', 'fff0d8']; NIGHT = '221338 3c2458 5c3a80 7c56a4 9f7cc6 c6a8e4 eedcff'.split()


def plain(ramp, rough=.45, more=0.0, seed=3, grid=2.0): return lambda u, a, e, x, y: (ramp, (noise(x / grid, y / grid, seed) - .5) * rough + more, 0)
def wafer(k=7, ramp=None, more=0.0): R_ = ramp or WAFFLE; return lambda u, a, e, x, y: (R_, more + (-1.7 if (a * 70 + y * .55) % k < 1.1 or (a * 70 - y * .55) % k < 1.1 else .5 if (a * 70 + y * .55) % k < 2.2 else 0), 0)
def staves(ramp, n=24, other=None): return lambda u, a, e, x, y: (ramp if not other or int(a * n + 40) % 2 else other, .5 - ((a * n) % 1) * 1.1 - (1.5 if (a * n) % 1 < .13 else 0) + (.8 if e < 2 else 0), 0)
def baked(ramp=BUN, seed=4): return lambda u, a, e, x, y: (ramp, (noise(x / 5, y / 4, seed) - .5) * 1.2, 0)


def top_(m, y, half, bulge, ramp): o(m, y, half, bulge + 1.4, ramp[1]); o(m, y - .6, half - 1, bulge + .4, ramp[4]); o(m - half * .2, y - 1.4, half * .62, bulge * .6, ramp[5])
def tier(m, y0, y1, half, skin, ice, bulge=5, low=3, high=10, step=11, seed=1, gems=None, pearls=0, lid=True):
    """One storey of a cake, icing over its edge."""
    h = half if callable(half) else (lambda y: half); turned(m, y0, y1, h, skin); w = h(y0 + 1)
    if lid: top_(m, y0, w, bulge, ice)
    drip(m, y0 - 2, w, bulge, ice, seed, low, high, step, 4)
    if gems: beads(m, y0 - 2, w - 6, bulge * .6, 4, 12, gems)
    if pearls: pearls_(m, y1 - 3, h(y1 - 1) + 1, bulge * .5, pearls)


def pearls_(m, y, half, bulge, r=2.4, ramps=(CREAM,)):
    """A row of dots of icing round a foot or a rim, close together, without a dark line between them."""
    n = int(math.pi * half / (r * 2.1)); all_ = []
    for i in range(n): a = ((i + .5) / n - .5) * math.pi * .97; all_.append((abs(a), m + math.sin(a) * half, y + bulge * math.cos(a), ramps[i % len(ramps)]))
    for a, x, e, ramp in sorted(all_, key=lambda q: -q[0]): ball(x, e, r, ramp, r, -.5 * a, False); dot(x - r, e + r * .8, ramp, 1.2); dot(x, e + r, ramp, 1.6)


def macaron_(m, y, half, ramp, deep=11, cream=CREAM):
    """One macaron lying flat; y is the lowest row of it. Returns its top."""
    s = deep; skin = plain(ramp, .7, 0, 8, 1.6); foot = lambda u, a, e, x, y: (ramp, (noise(a * half * 1.3, y / 1.6, 4) - .5) * 3.4 - .3, 0)
    turned(m, y - s, y, lambda q: half - max(0, (q - y + s) - 4) ** 1.5 * .32, skin); turned(m, y - s - 1, y - s + 3, lambda q: half + .8, foot); turned(m, y - s - 6, y - s, lambda q: half - 3 + 1.6 * math.sin((q - y + s + 6) / 6 * math.pi), lambda u, a, e, x, y: (cream, (noise(a * 30, 2, 3) - .5) * 1.2, 0))
    turned(m, y - s - 9, y - s - 5, lambda q: half + .8, foot); t0 = y - s * 2 - 8; turned(m, t0, y - s - 8, lambda q: half * math.sqrt(max(.02, 1 - max(0, (y - s - 11 - q) / (s - 1)) ** 2.4)), skin); return t0


def cone(m, y0, y1, half, k=6): turned(m, y0, y1, lambda y: (y - y0) / (y1 - y0) * half + .4, wafer(k)); turned(m, y1 - 5, y1 + 3, lambda y: half + 1.6 * math.sin((y - y1 + 5) / 8 * math.pi), plain(CREAM, 1.2))
def scoop(m, y0, y1, half, ramp, seed=5): turned(m, y0, y1, lambda y: half * math.sqrt(max(0, 1 - ((y1 - 4 - y) / (y1 - 4 - y0)) ** 2)) if y < y1 - 4 else half, plain(ramp, 1.1, 0, seed, 3.2))


def board(m, y, s, ramp=CHOCO, ice=CREAM):
    """A name written with icing on a bar of chocolate."""
    w = kit.text_width(s) + 14; x = round(m - w / 2); kit.d.rounded_rectangle((x - 2, y - 2, x + w + 1, y + 15), 4, fill='#' + LINE); kit.d.rounded_rectangle((x - 1, y - 1, x + w, y + 14), 4, fill='#' + ice[4]); kit.d.rounded_rectangle((x + 1, y + 1, x + w - 2, y + 12), 3, fill='#' + ramp[2])
    b(x + 3, y + 1, w - 6, 1, ramp[4]); b(x + 3, y + 12, w - 6, 1, ramp[1]); [b(x + i, y + 14 + (i // 3 % 2), 3, 2, ice[4 - (i > w / 2)]) for i in range(2, w - 3, 3)]; kit.text(x + 7, y + 4, s, ramp[0]); kit.text(x + 7, y + 3, s, 'fff4d8')
    [ball(x + q, y + 6, 2.6, r_) for q, r_ in ((0, BERRY), (w - 1, BERRY))]


def lantern_(x, y, ramp=GLOW):
    """A lump of sugar with a light in it, on a hook."""
    b(x - 1, y - 8, 2, 4, LINE); o(x, y, 4.4, 5, LINE); o(x, y, 3.4, 4, ramp[2]); o(x - .6, y - .8, 2.2, 2.6, ramp[4]); b(x - 3, y - 5, 7, 2, MOON[2]); b(x - 3, y - 5, 5, 1, MOON[4]); lamp(x, y, 30)


def awning(x0, x1, y, ramp, other=CREAM, deep=11):
    """Striped fondant over a counter."""
    n = max(3, round((x1 - x0) / 7)); w = (x1 - x0) / n
    for x in range(int(x0) - 1, int(x1) + 2):
        q = (x - x0) / w; i = int(max(0, min(n - 1, q))); f = q - i; e = deep + 3 * math.sin(max(0, min(1, f)) * math.pi)
        for j in range(-1, int(e) + 2): edge = x < x0 or x > x1 or j < 0 or j > e; dot(x, y + j, [LINE] * 7 if edge else ramp if i % 2 else other, 4.6 - j / deep * 1.5 + (.8 if j < 2 else 0) - (1.3 if j > e - 1.6 else 0) - (x - x0) / (x1 - x0) * .6)


def wares(x, y, w, h, goods): shopwindow(x, y, w, h, goods); [dot(x + i, y - 4 + (1 if (i + 2) % 7 in (0, 1) else 0) + j, CREAM, 5 - j * .8) for i in range(-3, w + 3) for j in range(3 + ((i + 3) // 7) % 2)]
def wafers(m, y, w=5, h=26, lean=0): """Two rolled biscuits stuck into the cream."""; [cane(m + a, y, m + a + lean + a * .4, y - h + abs(a), w, TOAST) for a in (0, 7)]
def berry(x, y, r=5):
    ball(x, y, r, BERRY, r * 1.15); [b(x + a * r / 5, y + e * r / 5, 1, 1, 'ffe8b0') for a, e in ((-2, 0), (2, 1), (0, 3), (0, -2))]; [b(x + a, y - r * 1.15 - (a == 0), 2, 2, MINT[2 + (a < 0)]) for a in (-2, 0, 2)]


# ---- the great houses ------------------------------------------------------------------------------------------------------------------
def tally():
    """The Tally House: a wedding cake of violets with two towers, and on its top the biscuit moon that counts."""
    random.seed(61); m, G = 107, 244; low = G - 4; begin(214, G + 12)
    for s in (-1, 1):
        x = m + s * 78; cone(x, 70, 112, 21); ball(x, 68, 4, BERRY); scoop(x, 106, 136, 24, LILAC, 6 + s); [soft_ear(x + e * 13, 124, 17, 24, LILAC, e, PINKC, thick=3) for e in (-1, 1)]; turned(x, 134, low, lambda y: 20, plain(CREAM)); drip(x, 132, 24, 3, LILAC, 7 + s, 3, 9, 9, 6)
        [pane(x - 5, y, 10, 14, PINKC, q, 2) for y, q in ((152, None), (192, ['d8a8f0', 'ffffff', 'ffd2f0']))]; beads(x, 180, 20, 3, 3, 10, [PINKC, CREAM]); turned(x, low - 6, low, lambda y: 23, staves(PINKC, 16, CREAM))
    # the top storey: a small night with a moon in it
    crescent(m, 24, 17); b(m - 1, 38, 3, 8, MOON[1]); tier(m, 50, 100, 31, plain(PINKC), CREAM, 4, 3, 9, 10, 3, [BERRY, CREAM])
    y = 76; o(m, y, 16, 16, LINE); [dot(m + i, y + j, WAFFLE, 4.2 - (i + j) / 15 - (1.2 if math.hypot(i, j) > 14.4 else 0)) for j in range(-15, 16) for i in range(-15, 16) if math.hypot(i, j) <= 15.3]; o(m, y, 12.4, 12.4, LINE); o(m, y, 11.6, 11.6, '1c2454'); [b(m + a, y + e, 1, 1, 'e8ecff') for a, e in ((-8, -3), (5, -8), (8, 3), (-5, 6), (1, 9))]; crescent(m - 1, y, 8); lamp(m, y, 44)
    # the storey with the face
    [soft_ear(m + s * 41, 106, 34, 48, LILAC, s, PINKC) for s in (-1, 1)]; tier(m, 102, 172, 57, plain(LILAC), CREAM, 7, 4, 12, 12, 4, None, 0); beads(m, 101, 50, 5, 4, 14, [PINKC, CREAM]); berry(m - 27, 101, 5); berry(m + 27, 101, 5)
    cat_face(m, 137, 25, 12, 'amber', 0, MOON, LILAC, 1.25, 1.3); lamp(m, 150, 30)
    # the ground floor, garlands of cream on it
    tier(m, 172, low, 69, plain(CREAM), LILAC, 8, 4, 12, 13, 9, None, 4)
    for i in range(-3, 4):
        a = i * .40; x = m + math.sin(a) * 68; kit.d.arc((x - 12, 184 + 7 * math.cos(a), x + 12, 200 + 7 * math.cos(a)), 10, 170, fill='#' + PINKC[2], width=3); kit.d.arc((x - 12, 184 + 7 * math.cos(a), x + 12, 199 + 7 * math.cos(a)), 14, 166, fill='#' + PINKC[4], width=1)
    beads(m, 189, 69, 7, 3, 24, [BERRY, LEMON, SKY]); [pane(m + a - 6, 207, 12, 18, LILAC, ['ffffff', 'd8a8f0', 'b8c8ff'], 1) for a in (-46, 46)]
    sweet_door(m, low + 1, 32, 36, LILAC, NIGHT); b(m, low - 34, 1, 34, NIGHT[0]); steps(m, low + 1, 46, 4); board(m, 176, 'TALLY HOUSE', NIGHT, CREAM); [lantern_(m + s * 26, low - 24) for s in (-1, 1)]
    outline(); whiskers(m - 57, m + 57, 147, 12); paws_(m, G + 6, 40, CREAM); [gum(m + s * 92, G + 5, 6, q) for s, q in ((-1, MINT), (1, BERRY))]; [lolly(m + s * 60, G + 6, 7, q, 22) for s, q in ((-1, PINKC), (1, SKY))]; shade(m, G + 2, 100, 8); finish('ph_tally', m, G)


def taiyaki(x, y, k=1.0):
    """A fish of waffle, filled."""
    px = lambda i, j: dot(x + i, y + j, WAFFLE, 0)
    def inside(i, j):
        i /= k; j /= k
        if i < 24: return abs(j) <= 13 * max(0, 1 - ((i + 3) / 31) ** 2) ** .62 if -34 < i else False
        t = (i - 24) / 18; return i <= 42 and abs(j) <= 5 + 13 * t and not (t > .55 and abs(j) < (t - .55) * 14)
    for j in range(int(-24 * k), int(24 * k)):
        for i in range(int(-36 * k), int(44 * k)):
            if not inside(i, j): continue
            edge = not (inside(i - 1, j) and inside(i + 1, j) and inside(i, j - 1) and inside(i, j + 1)); near = not (inside(i - 3, j) and inside(i + 3, j) and inside(i, j - 3) and inside(i, j + 3)); I, J = i / k, j / k; scale = (I + (5 if int(J + 40) // 5 % 2 else 0)) % 10; body = -16 < I < 23
            dot(x + i, y + j, TOAST, .3 if edge else 2.4 - J / 14 if near else 3.9 - J / 11 - I / 60 - (1.4 if body and abs(J + 40) % 5 < 1.2 + abs(scale - 5) * .3 and scale > 1 else 0) - (1.8 if -17.5 < I < -16 and abs(J) < 9 else 0) - (1.4 if I > 26 and int(J + 30) % 5 == 0 else 0))
    o(x - 24 * k, y - 3 * k, 2.6 * k, 2.6 * k, LINE); b(x - 25 * k, y - 5 * k, 2, 2, 'ffffff'); l([(x - 33 * k, y + 4 * k), (x - 28 * k, y + 5 * k)], LINE, 1)


def exchange():
    """The Sprat Exchange: a blueberry cake as broad as a shop, a fish of waffle on it, and two counters under striped fondant."""
    random.seed(71); m, G = 98, 206; low = G - 4; begin(212, G + 12); tail(m + 84, 120, 78, BLUEB, 1, 14, CREAM, .9)
    [soft_ear(m + s * 50, 84, 36, 46, BLUEB, s, PINKC) for s in (-1, 1)]; scoop(m, 48, 72, 44, CREAM); taiyaki(m - 3, 42, 1.12); [ball(m + a, 66 + abs(a) * .06, 5, q) for a, q in ((-44, BLUEB), (-34, BERRY), (36, BLUEB), (46, BERRY), (-22, BLUEB), (24, BLUEB))]
    tier(m, 74, 140, lambda y: 72 - (y - 74) * -.05, lambda u, a, e, x, y: (CREAM if 34 < e < 41 else BLUEB, (noise(x / 3, y / 3, 3) - .5) * .5 - (1.1 if e in (34, 41) else 0), 0) if abs(u) > .62 else (BLUEB, (noise(x / 3, y / 3, 3) - .5) * .5, 0), CREAM, 8, 4, 13, 13, 5)
    cat_face(m, 108, 26, 12, 'copper', 0, CREAM, BLUEB, 1.25, 1.3)
    tier(m, 138, low, 78, plain(CREAM), BLUEB, 7, 3, 7, 12, 8, None, 4, False); [wares(m + s * 48 - 17, low - 34, 34, 20, q) for s, q in ((-1, ['7ab0e0', 'f29cb0', 'fde08c', 'a9e0cc']), (1, ['f29cb0', 'c8a0e8', '7ab0e0', 'fde08c']))]; [awning(m + s * 48 - 23, m + s * 48 + 23, low - 49, BLUEB) for s in (-1, 1)]
    sweet_door(m, low + 1, 28, 36, BLUEB, ['12304e', '1c4870', '2c6494', '4886b8', '74aed4', 'a8d4ee', 'e4f6ff']); b(m, low - 34, 1, 34, '12304e'); steps(m, low + 1, 38, 3); board(m, 142, 'SPRAT EXCHANGE', ['12203e', '1e3862', '2e5488', '4a78b0', '7aa8d4', 'a8d0ee', 'e0f4ff']); [lantern_(m + s * 21, low - 27) for s in (-1, 1)]
    outline(); whiskers(m - 72, m + 72, 118, 13); paws_(m, G + 6, 36, BLUEB); [little_fish(m + a, G + e, c_) for a, e, c_ in ((-78, 0, 'f29cb0'), (-68, 4, '7ab0e0'), (-86, 5, 'f6ca5c'))]; crate(m + 70, G + 5, 22, 11, ['7ab0e0', 'f29cb0', 'fde08c']); shade(m + 4, G + 2, 92, 8); finish('ph_exchange', m, G)


def loft():
    """The Net Loft: matcha cake between two wafers, and for a roof a pie whose lattice is a net with cherries caught in it."""
    random.seed(81); m, G = 70, 220; low = G - 4; begin(158, G + 12); tail(m + 46, 132, 74, MATCHA, 1, 13, CREAM, .9)
    [soft_ear(m + s * 37, 70, 32, 44, MATCHA, s, PINKC) for s in (-1, 1)]
    dome = lambda y: 53 * math.sqrt(max(0, 1 - max(0, (70 - y) / 42) ** 2.2))
    def net_(u, a, e, x, y):
        p, q = (a * 9 + e * .075) % 1, (a * 9 - e * .075) % 1; over = int(a * 9 + e * .075 + 40) % 2
        if p < .34 or q < .34: f = p if (p < .34 and (over or q >= .34)) else q; return TOAST, 1.4 - abs(f - .17) * 9, 0
        return BERRY, .2 + (noise(x / 2, y / 2, 5) - .5) * 2.2, 0
    turned(m, 74, 132, lambda y: 47, plain(MATCHA, .7)); drip(m, 76, 49, 6, CREAM, 6, 3, 9, 11, 6); turned(m, 28, 76, dome, net_); pearls_(m, 72, 53, 7, 5, (TOAST,)); berry(m, 25, 6); [ball(m + a, 33, 3.6, CREAM) for a in (-10, 10)]; cat_face(m, 107, 21, 11, 'blue', 0, WAFFLE, MATCHA, 1.15, 1.15)
    turned(m, 130, 138, lambda y: 51, wafer(6)); turned(m, 137, 144, lambda y: 48, plain(CREAM, 1.0)); turned(m, 143, low, lambda y: 49, staves(WAFFLE, 20)); drip(m, 141, 49, 6, MATCHA, 8, 2, 8, 11, 4); turned(m, low - 7, low, lambda y: 52, wafer(6))
    [wares(m + s * 31 - 9, low - 35, 19, 18, q) for s, q in ((-1, ['f26478', '78d0c0', 'c49ae8', 'ffd860']), (1, ['ffd860', 'c49ae8', 'f26478']))]; sweet_door(m, low + 1, 21, 35, MATCHA); steps(m, low + 1, 28, 2); board(m, 150, 'NET LOFT', ['1c2c12', '30481e', '48662c', '6a8a40', '9ab464', 'cce094', 'f4fccc']); [lantern_(m + s * 17, low - 26) for s in (-1, 1)]
    outline(); whiskers(m - 47, m + 47, 117, 12); paws_(m, G + 6, 30, MATCHA); [ball_(a, G + e, r_, c_) for a, e, r_, c_ in ((m - 58, 0, 7, 'f27c8c'), (m - 48, 4, 5, 'fde08c'), (m - 62, 7, 4, '78d0c0'), (m + 58, 2, 7, 'c49ae8'), (m + 68, 6, 5, 'f29cb0'))]; shade(m + 4, G + 2, 66, 7); finish('ph_loft', m, G)


def kitchen(f=0):
    """Kettle's Galley: pancakes, the last one with butter on it, a kettle on a stove pipe of wafer. f 1: closed."""
    random.seed(91); m, G = 92, 196; low = G - 4; begin(202, G + 12); x = m + 62
    # the kettle on its pipe
    turned(x, 58, 132, lambda y: 10, staves(TOAST, 8)); turned(x, 54, 61, lambda y: 15, plain(CREAM)); K_ = MINT; pipe([(x + 14, 42, 5), (x + 24, 34, 4), (x + 31, 22, 3.4)], K_); kit.d.arc((x - 15, 4, x + 15, 36), 180, 360, fill='#' + LINE, width=5); kit.d.arc((x - 14, 5, x + 14, 35), 184, 356, fill='#' + MOON[3], width=2)
    [soft_ear(x + s * 12, 30, 14, 18, K_, s, PINKC, thick=3) for s in (-1, 1)]; turned(x, 22, 56, lambda y: 21 * math.sqrt(max(0, 1 - ((y - 40) / 18) ** 2)), plain(K_, .3)); turned(x, 25, 28, lambda y: 13, plain(MOON, 0)); ball(x, 21, 3, BERRY)
    for a in (-7, 7): o(x + a, 40, 3, 3.4 if f == 0 else .9, LINE); f == 0 and b(x + a - 2, 38, 2, 2, 'ffffff')
    nose(x, 44, .7)
    # the pancakes
    def cake_(y0, y1, half, k): turned(m + k, y0, y1, lambda y: half - 6 * abs((y - (y0 + y1) / 2) / ((y1 - y0) / 2)) ** 3, lambda u, a, e, x, y: (TOAST if y < y0 + (y1 - y0) * .32 or y > y1 - (y1 - y0) * .16 else CUSTARD, (noise(x / 4, y / 3, 5) - .5) * 1.0 + (.3 if y > y0 + (y1 - y0) * .32 else 0), 0))
    cake_(76, 94, 62, -3); cake_(61, 78, 60, 3); cake_(47, 63, 56, -1); top_(m - 1, 50, 53, 7, TOAST); drip(m - 1, 48, 50, 7, CARAMEL, 5, 5, 30, 13, 5); o(m - 1, 48, 42, 5, CARAMEL[3]); o(m - 12, 46, 22, 2, CARAMEL[5])
    poly([(m - 14, 40), (m + 2, 45), (m + 17, 39), (m + 1, 34)], LINE); poly([(m - 12, 40), (m + 2, 44), (m + 15, 39), (m + 1, 35)], LEMON[5]); poly([(m - 14, 41), (m + 2, 46), (m + 2, 52), (m - 14, 47)], LEMON[3]); poly([(m + 2, 46), (m + 17, 40), (m + 17, 46), (m + 2, 52)], LEMON[2]); [berry(m + a, 46 + e, 4) for a, e in ((-28, 0), (28, 1))]
    [soft_ear(m + s * 49, 100, 38, 56, TOAST, s, PINKC) for s in (-1, 1)]; cake_(92, 142, 70, 0)
    cat_face(m, 114, 24, 12, 'amber', 0, CARAMEL, CUSTARD, 1.2, 1.25)
    turned(m, 138, low, lambda y: 74, staves(CREAM, 26, PINKC)); drip(m, 137, 75, 7, CREAM, 8, 3, 8, 12, 5); turned(m, low - 6, low, lambda y: 77, wafer(6)); board(m - 41, 150, 'GALLEY', BERRY)
    if f: x0 = m + 25; kit.d.rounded_rectangle((x0 - 3, low - 38, x0 + 45, low - 8), 3, fill='#' + LINE); [dot(x0 + i, low - 36 + j, CHOCO, 3.6 - j * .03 + (1.2 if i % 14 == 1 or j % 9 == 1 else 0) - (1.6 if i % 14 == 0 or j % 9 == 0 else 0)) for i in range(0, 43) for j in range(0, 26)]; print_(x0 + 21, low - 24, 2.4, 'ffd860')
    else: wares(m + 26, low - 34, 42, 20, ['f0e0b0', 'd87a3c', '7ab0e0', 'fff0d0', 'f29cb0']); guest(lambda: cats.peek(cats.CATS['s2']), m + 56, low - 14)
    awning(m + 19, m + 75, low - 49, BERRY); sweet_door(m, low + 1, 21, 34, CREAM); steps(m, low + 1, 28, 2); (window if f else pane)(m - 50, low - 26, 11, 15, False) if f else pane(m - 50, low - 26, 11, 15, PINKC, ['ffffff', 'ffd45c']); lantern_(m - 18, low - 26)
    outline(); whiskers(m - 69, m + 69, 124, 12); paws_(m, G + 6, 32, CUSTARD); crate(m - 88, G + 4, 18, 10, ['f29cb0', 'fde08c']); barrel(m + 80, G + 2); sack(m + 66, G + 5); shade(m + 6, G + 2, 90, 7); finish('ph_kitchen-%d' % f, m, G)


def light_():
    """The Dry Lighthouse: macarons, one on the other, a lantern of jelly that sleeps, and somebody who sleeps on its gallery."""
    random.seed(95); m, G = 60, 264; low = G - 4; begin(128, G + 12); y = low; tail(m + 26, G - 22, 74, SKY, 1, 12, CREAM, .9)
    q = turned(m + 33, 210, low, lambda y: 17, plain(CREAM)); drip(m + 33, 208, 19, 3, SKY, 4, 2, 6, 9, 5); scoop(m + 33, 194, 212, 19, SKY); berry(m + 33, 190, 4); pane(m + 34, 224, 9, 12, PINKC, ['ffffff', 'f27c8c'])
    for i, ramp in enumerate((PINKC, MINT, LEMON, LILAC, SKY)): y = macaron_(m, y, 37 - i * 2.6, ramp, 11 if i else 13, CREAM if i % 2 else CUSTARD) + 1
    top = 112; turned(m, top + 4, y + 6, lambda y: 25, plain(CREAM, .8)); turned(m, top - 2, top + 6, lambda y: 36, wafer(6)); beads(m, top + 5, 35, 3, 2.6, 9, [CREAM])
    [pane(m + a, e, 9, 12, CREAM, None, 2) for a, e in ((-14, 196), (4, 167), (-12, 140))]
    # the lantern: jelly, and it is asleep
    [soft_ear(m + s * 18, top - 40, 25, 32, SKY, s, PINKC, thick=4) for s in (-1, 1)]
    turned(m, top - 62, top - 2, lambda y: 27 * math.sqrt(max(0, 1 - max(0, (top - 34 - y) / 28) ** 2.2)), lambda u, a, e, x, y: (GLASS if abs(u) < .55 and y > top - 36 else SKY, (.5 if (x + y) % 9 == 0 else 0) - .1, 0)); o(m - 12, top - 48, 6, 3, 'ffffff'); lamp(m, top - 26, 12)
    for s in (-1, 1): kit.d.arc((m + s * 12 - 7, top - 34, m + s * 12 + 7, top - 22), 14, 166, fill='#' + LINE, width=2); o(m + s * 19, top - 18, 4, 2.2, 'f4a0ac')
    nose(m, top - 23, .8); [kit.d.arc((m + a * 4 - 4, top - 20, m + a * 4 + 4, top - 13), 20, 160, fill='#' + LINE, width=1) for a in (-1, 1)]; [turned(m, e - 5, e + 2, lambda q, r=r, e=e: r * math.sqrt(max(0, 1 - ((q - e + 1) / 5) ** 2)), staves(CREAM, 10, PINKC)) for r, e in ((13, top - 60), (9, top - 66), (5, top - 71))]; ball(m, top - 77, 4, BERRY)
    for i in range(-34, 35, 8): cane(m + i, top + 1, m + i, top - 12, 2, BERRY)
    b(m - 36, top - 15, 73, 4, LINE); b(m - 35, top - 14, 71, 2, CREAM[4]); b(m - 35, top - 13, 71, 1, CREAM[2])
    sweet_door(m - 4, low + 1, 20, 32, CREAM, ['12304e', '1c4870', '2c6494', '4886b8', '74aed4', 'a8d4ee', 'e4f6ff']); steps(m - 4, low + 1, 28, 2); lantern_(m - 21, low - 23)
    outline(); paws_(m - 4, G + 6, 28, PINKC); gum(m - 48, G + 4, 6, LEMON); gum(m - 38, G + 7, 5, MINT); shade(m + 6, G + 2, 56, 7); finish('ph_light', m, G)


# ---- the faces -------------------------------------------------------------------------------------------------------------------------
def shortcake(f):
    """Sponge and cream, strawberries cut in half between them."""
    begin(140, 172); random.seed(11); m, G = 66, 158; low = G - 4; tail(m + 37, G - 16, 78, BERRY, 1, 13, CREAM, .9); [soft_ear(m + s * 27, 56, 30, 40, CREAM, s, PINKC) for s in (-1, 1)]
    def slab(u, a, e, x, y):
        if y < 92 or y > 116: return (CREAM if y < 92 else CUSTARD), (noise(x / 3, y / 3, 4) - .5) * (.5 if y < 92 else 1.3) - (1.4 if y == 117 else 0), 0
        q = (a * 11) % 1 - .5; v = (y - 104) / 9.5; r = (q / .36) ** 2 + (v * (1.0 if v < 0 else .92)) ** 2
        if r < 1: return (PINKC if r < .30 else BERRY), (.9 if r < .30 else .2) - (.9 if r > .82 else 0), 0
        return CREAM, (noise(x / 3, y / 3, 2) - .5) * .6, 0
    turned(m, 46, low, lambda y: 47, slab); tier(m, 46, 48, 47, plain(CREAM), CREAM, 7, 3, 9, 12, 7)
    for i in range(7): a = (i / 6 - .5) * math.pi * .92; x = m + math.sin(a) * 34; e = 42 + 4 * math.cos(a); abs(a) > .3 and berry(x, e - 4, 5)
    berry(m, 34, 9); cat_face(m, 72, 20, 10, 'green', f, BERRY, CREAM, 1.05); [pane(m + a - 5, 126, 10, 14, BERRY, ['ffffff', 'ffd45c', 'f27c8c']) for a in (-28, 28)]; sweet_door(m, low + 1, 19, 33, CREAM, BERRY); bell_(m, 114); steps(m, low + 1, 26, 2)
    outline(); whiskers(m - 47, m + 47, 82, 11); paws_(m, G + 5, 29); end_('ph_face0-%d' % f, m, G, 58, None, lambda: berry(m - 56, G + 1, 6), lambda: gum(m + 58, G + 4, 6, PINKC))


def cocoa(f):
    """A mug of cocoa, and the foam on it is somebody. The handle is the tail."""
    begin(148, 176); random.seed(12); m, G = 76, 162; low = G - 4; pipe([(m - 42, 100, 7), (m - 58, 96, 7), (m - 66, 112, 7), (m - 60, 130, 7), (m - 42, 134, 7)], SKY)
    wafers(m + 26, 52, 6, 40, 6); fy = 66; [soft_ear(m + s * 25, 48, 28, 40, CREAM, s, PINKC, thick=4) for s in (-1, 1)]
    turned(m, 26, 94, lambda y: 43 * math.sqrt(max(0, 1 - ((66 - y) / 40) ** 2)) if y < 66 else 43 + (y - 66) * .12, plain(CREAM, 1.0, 0, 6, 4)); [ball(m + a, e, r, CREAM, r * .8, 0, False) for a, e, r in ((-38, 86, 10), (38, 87, 10), (-26, 92, 9), (27, 92, 9))]
    [dot(m + i, 28 + j, COCOA, 4.0 - j * .1) for j in range(-2, 13) for i in range(-24, 25) if noise(i / 2.1, j / 2.1, 7) > .60 and math.hypot(i / 24, (j - 5) / 9) < 1]
    turned(m, 92, low, lambda y: 47 - max(0, y - 138) ** 2 * .035, plain(SKY, .3)); turned(m, 88, 95, lambda y: 50, plain(CREAM, .2)); [flower(m + a, 112 + e, 5, q) for a, e, q in ((-36, 0, PINKC), (36, 0, LEMON), (-28, 32, LILAC), (30, 32, PINKC))]
    cat_face(m, fy, 19, 10, 'amber', f, CHOCO, CREAM, 1.05); [pane(m + a - 5, 120, 10, 13, CREAM, ['b8c8ff', 'ffffff']) for a in (-25, 25)]; sweet_door(m, low + 1, 19, 33, CREAM, ['12304e', '1c4870', '2c6494', '4886b8', '74aed4', 'a8d4ee', 'e4f6ff']); bell_(m, 106); steps(m, low + 1, 26, 2)
    outline(); whiskers(m - 43, m + 43, fy + 10, 11); paws_(m, G + 5, 28); end_('ph_face1-%d' % f, m, G, 56, None, lambda: [ball(m - 52 + i * 8, G + 1 - i % 2 * 5, 5, CREAM, 4.4) for i in range(3)], lambda: gum(m + 58, G + 4, 6, SKY))


def pearls(f):
    """Milk tea with pearls, a dome over it and a straw in it."""
    begin(128, 184); random.seed(13); m, G = 58, 170; low = G - 4; tail(m + 30, G - 16, 74, LILAC, 1, 12, CREAM, .9); cane(m + 12, 40, m + 26, 4, 8, PINKC)
    [soft_ear(m + s * 26, 58, 28, 38, LILAC, s, PINKC, thick=4) for s in (-1, 1)]; turned(m, 34, 64, lambda y: 41 * math.sqrt(max(0, 1 - ((62 - y) / 29) ** 2)), lambda u, a, e, x, y: (CREAM if e > 12 + 3 * math.sin(a * 20) else LILAC, .3, 0)); o(m - 17, 45, 7, 2.6, 'ffffff'); turned(m, 60, 68, lambda y: 45, plain(LILAC, .2))
    side = lambda y: 43 - (y - 66) * .06; turned(m, 67, low, side, lambda u, a, e, x, y: (TEA if y > 74 + 2 * math.sin(a * 24) else CREAM, .5 - (y - 100) * .004 + (1.2 if -.80 < u < -.70 else 0), 0))
    dice = random.Random(3)
    for i in range(26): a = dice.uniform(-.92, .92); e = low - 6 - dice.random() ** 1.5 * 30; abs(a) > .30 and ball(m + math.sin(a * 1.45) * side(e) * .94, e, 4, COCOA, 4, -.4, False)
    cat_face(m, 93, 18, 10, 'blue', f, LILAC, TEA, 1.05); [pane(m + a - 5, 126, 9, 13, LILAC, ['ffd2f0', 'ffffff', 'd8a8f0']) for a in (-26, 26)]; sweet_door(m, low + 1, 18, 33, LILAC, NIGHT); bell_(m, 120); steps(m, low + 1, 24, 2); outline(); whiskers(m - 42, m + 42, 103, 11); paws_(m, G + 5, 26)
    end_('ph_face2-%d' % f, m, G, 50, None, lambda: [ball(m - 48 + i * 7, G + 2 - (i == 1) * 6, 4, COCOA) for i in range(3)], lambda: lolly(m + 50, G + 4, 7, LILAC, 22))


def doughnuts(f):
    """Two of them, the smaller one for a hat."""
    begin(148, 170); random.seed(14); m, G = 76, 156; low = G - 4; tail(m - 40, G - 16, 76, MINT, -1, 13, CREAM, .9); [soft_ear(m + s * 32, 58, 30, 40, MINT, s, PINKC) for s in (-1, 1)]
    ring_ = lambda y0, y1, w: (lambda y: w - (y1 - y0) / 2 * .9 + (y1 - y0) / 2 * .9 * math.sqrt(max(0, 1 - ((y - (y0 + y1) / 2) / ((y1 - y0) / 2)) ** 2)))
    turned(m, 104, low, lambda y: 42, staves(CREAM, 18)); turned(m, low - 6, low, lambda y: 45, wafer(6)); turned(m, 44, 106, ring_(44, 106, 56), baked()); turned(m, 44, 88, ring_(44, 106, 56.4), plain(MINT, .4)); drip(m, 80, 54, 6, MINT, 5, 4, 13, 13, 8)
    turned(m, 22, 48, ring_(22, 48, 32), baked()); turned(m, 22, 38, ring_(22, 48, 32.4), plain(CHOCO, .3, .4)); drip(m, 34, 31, 4, CHOCO, 6, 2, 7, 9, 5); o(m, 23, 13, 3, LINE); o(m, 24, 11, 2, CHOCO[1]); o(m - 18, 27, 6, 2, CHOCO[6])
    dice = random.Random(5); sprinkle([(m + dice.uniform(-46, 46), dice.uniform(52, 60)) for _ in range(12)] + [(m + s * dice.uniform(38, 50), dice.uniform(62, 86)) for s in (-1, 1) for _ in range(5)] + [(m + dice.uniform(-24, 24), dice.uniform(28, 35)) for _ in range(9)], 5)
    cat_face(m, 76, 20, 10, 'copper', f, CREAM, MINT, 1.05); [pane(m + a - 5, 122, 10, 13, MINT, ['ffffff', 'ffe07a']) for a in (-26, 26)]; sweet_door(m, low + 1, 19, 33, MINT); bell_(m, 114); steps(m, low + 1, 26, 2)
    outline(); whiskers(m - 55, m + 55, 86, 10); paws_(m, G + 5, 28); end_('ph_face3-%d' % f, m, G, 58, None, lambda: gum(m - 56, G + 4, 6, LEMON), lambda: (gum(m + 54, G + 5, 5, PINKC), gum(m + 63, G + 4, 6, MINT)))


# ---- the long and the odd ones ---------------------------------------------------------------------------------------------------------
def loaf(f=0):
    """A loaf of milk bread that has lain down, honey on it, and its oven has a chimney of wafer."""
    CW, G = 208, 140; begin(CW, G + 12); random.seed(21); HX, HY, R_ = 62, 78, 46; x0, x1 = HX, 178; low = G - 3; y0 = 44; cx = HX + 98
    turned(cx, 14, 70, lambda y: 9, staves(TOAST, 7)); turned(cx, 9, 16, lambda y: 13, plain(CREAM, .3)); tail(x1 - 4, G - 20, 66, TOAST, 1, 13, CUSTARD, .9)
    for y in range(y0, low):
        for x in range(x0, x1):
            n = (x - x0) / 29.0; seg = n % 1; bump = 5 * (1 - (2 * seg - 1) ** 2) ** .5; h = (low - y0) / 2 + 2; c_ = y0 + h; v = (y + .5 - c_) / h; past = max(0, (x - x1 + 26) / 26); top = y0 + 6 - bump
            if past ** 2.2 + abs(v) ** 3 > 1 or y < top + past ** 2 * 14: continue
            crust = y < top + 30 + 2 * math.sin(x * .3); k = 3.6 - v * 1.1 - past * 1.4 + (noise(x / 5, y / 4, 4) - .5) * 1.0 - (1.8 if seg < .05 or seg > .96 else 0) - (seg - .5) * 1.0; dot(x, y, TOAST if crust else CUSTARD, max(.6, k + (0 if crust else .5) - (.9 if abs(y - top - 30 - 2 * math.sin(x * .3)) < 1 else 0)))
    for i in range(3): x = x0 + 58 + i * 29; w = 13; [dot(x + a, y0 + 3 + j, CARAMEL, 4.6 - j * .10 - a * .05 - (1.6 if j > 9 + 7 * math.cos(a * .42 + i) else 0)) for a in range(-w, w + 1) for j in range(0, int(11 + 7 * math.cos(a * .42 + i)) + 1) if y0 + 3 + j > y0 + 6 - 5 * (1 - (a / 14.5) ** 2) ** .5]; b(x - 7, y0 + 5, 5, 2, CARAMEL[6])
    [pane(x, 92, 11, 14, CREAM, ['ffffff', 'ffd45c', 'f27c8c']) for x in (114, 146)]; [soft_ear(HX + s * 27, HY - R_ + 16, 32, 36, TOAST, s, PINKC) for s in (-1, 1)]
    half = lambda y: R_ * math.sqrt(max(0, 1 - ((HY - y) / R_) ** 2.3)) if y < HY else R_ + 1 - 3 * max(0, (y - low + 12) / 12) ** 2
    turned(HX, HY - R_, low, half, lambda u, a, e, x, y: (TOAST if y < HY - 24 + 3 * math.sin(a * 16) else CUSTARD, (noise(x / 5, y / 4, 7) - .5) * .9 + .1, 0)); l([(HX - 12, HY - 42), (HX + 10, HY - 40)], TOAST[1], 2); l([(HX - 16, HY - 36), (HX + 15, HY - 34)], TOAST[1], 2)
    cat_face(HX, HY, 20, 10, 'green', f, TOAST, CUSTARD, 1.05); sweet_door(HX, low + 1, 19, 31, CREAM, BERRY); steps(HX, low + 1, 26, 2); outline(); whiskers(HX - 44, HX + 44, HY + 10, 11); paws_(HX, G + 5, 28, CUSTARD); bell_(HX + 21, low - 22)
    end_('ph_loaf-%d' % f, HX, G, 64, None, None, lambda: (gum(x1 + 6, G + 4, 6, CARAMEL), gum(108, G + 5, 5, PINKC), shade(140, G + 2, 56, 6)))


def cakelet(x, g, w, h, body, ice, ear_=None, seed=1, lit=True, look=None, f=0):
    """A house for one, on a plate: x its middle, g its foot."""
    e_ = ear_ or ice; [soft_ear(x + s * w * .55, g - h + 5, w * .62, w * .8, e_, s, PINKC, thick=3) for s in (-1, 1)]; turned(x, g - h, g, lambda y: w - (g - y) * -.04, staves(body, 12) if seed % 2 else plain(body)); scoop(x, g - h - w * .55, g - h + 5, w + 2, ice, seed); drip(x, g - h + 2, w + 1, 3, ice, seed, 2, 6, 8, 4); ball(x, g - h - w * .55 - 2, 3.4, BERRY)


def condo(f=0):
    """The stand for afternoon tea: three plates, small cakes on every one, and somebody lives in each."""
    begin(152, 224); random.seed(33); m, G = 66, 208; low = G - 4; tail(m + 48, G - 18, 60, PINKC, 1, 12, CREAM, .9)
    def dish(x0, x1, y, seed): c_ = (x0 + x1) / 2; w = (x1 - x0) / 2; turned(c_, y - 2, y + 7, lambda q: w - max(0, q - y - 1) * 2.4, plain(CHINA, .1)); turned(c_, y - 3, y, lambda q: w + 1, plain(MOON, .2)); pearls_(c_, y + 5, w - 8, 2, 2, (PINKC, CREAM))
    cane(m, 12, m, 180, 7, BERRY); poly([(m - 11, 15), (m - 9, -0 + 2), (m - 1, 9)], LINE); poly([(m + 11, 15), (m + 9, 2), (m + 1, 9)], LINE); ball(m, 15, 9, MOON); [b(m + a, 13, 2, 3, LINE) for a in (-5, 3)]; [poly([(m + s * 9, 13), (m + s * 8, 4), (m + s * 2, 9)], MOON[3]) for s in (-1, 1)]
    # the third plate
    cakelet(m - 20, 62, 13, 14, CREAM, MINT, seed=4); cakelet(m + 21, 62, 12, 11, PINKC, LEMON, seed=5); dish(m - 42, m + 42, 62, 1); o(m - 20, 54, 5, 5, LINE); o(m - 20, 54, 4, 4, GLOW[3]); lamp(m - 20, 54, 18); f != 1 and guest(lambda: cats.sleep(cats.CATS['s0'], f % 2), m + 22, 63) or f == 1 and guest(lambda: cats.sit(cats.CATS['s0'], 1), m + 22, 63)
    # the second
    cakelet(m + 26, 122, 18, 24, CUSTARD, CHOCO, CHOCO, 7); macaron_(m - 26, 122, 22, LILAC, 9); [soft_ear(m - 26 + s * 12, 100, 15, 19, LILAC, s, PINKC, thick=3) for s in (-1, 1)]; dish(m - 58, m + 58, 122, 2); [b(m + 26 + a, 108, 3, 4 if not f else 1, LINE) or not f and b(m + 26 + a, 108, 1, 2, 'ffffff') for a in (-9, 6)]; nose(m + 26, 113, .5); [o(m + 26 + a, 115, 2.4, 1.4, 'f08c9c') for a in (-11, 11)]; o(m - 26, 108, 9, 8, LINE); o(m - 26, 108, 8, 7, '2a1838'); guest(lambda: cats.peek(cats.CATS['s6']) if f else cats.sleep(cats.CATS['s6'], 0), m - 26, 116)
    # the first, on the ground: the door
    [soft_ear(m + s * 24, 156, 26, 26, PINKC, s, CREAM, thick=4) for s in (-1, 1)]; tier(m, 158, low, 44, plain(CREAM), PINKC, 6, 3, 10, 11, 6, None, 3); turned(m, low - 4, low + 2, lambda q: 60, plain(CHINA, .1)); turned(m, low - 5, low - 3, lambda q: 61, plain(MOON, .2))
    [pane(m + a - 5, 178, 10, 13, MINT, ['ffffff', 'f27c8c']) for a in (-27, 27)]; sweet_door(m, low - 3, 18, 29, PINKC); steps(m, low + 1, 26, 2)
    y = 138 + f; x = m + 50 + (0, 1, -1)[f]; l([(m + 50, 128), (x, y + 6)], ROPE[4]); outline(); ball_(x, y + 10, 6, 'f27c8c')
    [berry(m + a, G, 5) for a in (-60, 62)]; shade(m, G + 2, 66, 6); finish('ph_condo-%d' % f, m, G)


def box(f=0):
    """A box from the confectioner, tied with a ribbon. Somebody was quicker."""
    begin(146, 136); random.seed(41); m, G = 60, 126; low = G - 3; x0, x1, y0 = 18, 104, 54; stripe = lambda i: PINKC if i // 7 % 2 else CREAM
    # the side, the front, the inside
    for i in range(0, 25):
        for j in range(y0, low): e = j - i * .42; x = x1 + i; e < low - i * .42 and dot(x, e, stripe(i + 2), 2.6 - i * .03 + (noise(x / 3, e / 3, 2) - .5) * .4)
    for y in range(y0, low):
        for x in range(x0, x1): dot(x, y, stripe(x - x0), 4.3 - (x - x0) / 86 * .8 - (y - y0) / 80 * .6)
    poly([(x0, y0), (x0 + 22, y0 - 10), (x1 + 24, y0 - 10), (x1, y0)], '3a1a34'); [b(x, y0 + (x // 4 % 2), 4, 4, CREAM[5]) for x in range(x0, x1, 4)]
    if f: guest(lambda: cats.peek(cats.CATS['s4']), 78, y0 + 1)
    else: [ball(x, y0 - 5, 5, q) for x, q in ((40, PINKC), (54, MINT), (68, LEMON), (84, LILAC), (100, BERRY))]
    # the lid leans behind it, its corners are ears
    for x, s in ((x0 + 26, -1), (x1 + 8, 1)): soft_ear(x, y0 - 8, 33, 38, PINKC, s, CREAM, thick=5)
    poly([(x0 + 40, y0 - 11), (x0 + 36, y0 - 34), (x1 - 6, y0 - 36), (x1 - 4, y0 - 11)], LINE); [dot(x, y, CREAM, 4.6 - (y - 18) * .03 - (1.5 if (x + y) % 9 == 0 else 0)) for x in range(x0 + 40, x1 - 7) for y in range(y0 - 33, y0 - 11)]; print_((x0 + x1) / 2 + 16, y0 - 23, 2.6, PINKC[2])
    if f: guest(lambda: cats.peek(cats.CATS['s4']), 78, y0 + 1)
    # ribbon and bow
    for y in range(y0 + 4, low): [dot(x, y, MINT, 4.4 - (x - x1 + 24) * .28) for x in range(x1 - 26, x1 - 16)]
    b(x1 - 27, y0 + 4, 1, low - y0 - 4, LINE); b(x1 - 16, y0 + 4, 1, low - y0 - 4, LINE); c_ = x1 - 21; [poly([(c_, y0 + 6), (c_ + s * 17, y0 - 3), (c_ + s * 18, y0 + 14)], LINE) or poly([(c_, y0 + 6), (c_ + s * 15, y0 - 1), (c_ + s * 16, y0 + 12)], MINT[4 if s < 0 else 3]) or l([(c_ + s * 5, y0 + 6), (c_ + s * 12, y0 + 6)], MINT[2]) for s in (-1, 1)]; ball(c_, y0 + 6, 4, MINT)
    kit.d.rounded_rectangle((27, 62, 60, 74), 3, fill='#' + LINE); kit.d.rounded_rectangle((28, 63, 59, 73), 3, fill='#fff6e4'); kit.text(33, 65, 'MEOW', BERRY[2]); pane(26, low - 32, 11, 14, MINT, ['ffffff', 'ffd45c']); sweet_door(m, low + 1, 19, 31, CREAM); steps(m, low + 1, 26, 2)
    outline(); paws_(m, G + 5, 30); gum(8, G + 4, 6, LEMON); berry(x1 + 26, G, 6); shade(66, G + 2, 62, 6); finish('ph_box-%d' % f, m, G)


# ---- the small ones by the water. They breathe in their sleep. -------------------------------------------------------------------------
def snooze(m, y, gap, k=1.0):
    for s in (-1, 1): kit.d.arc((m + s * gap - 7, y - 7, m + s * gap + 7, y + 4), 16, 164, fill='#' + LINE, width=2); o(m + s * (gap + 6), y + 6, 4, 2.2, 'f08c9c')
    nose(m, y + 3, .85 * k); [kit.d.arc((m + a * 4 - 4, y + 6, m + a * 4 + 4, y + 12), 20, 160, fill='#' + LINE, width=1) for a in (-1, 1)]


def small(n, f=0):
    """0 a croissant, 1 melon bread, 2 a muffin with blueberries, 3 a cream puff."""
    begin(116, 108); random.seed(50 + n); m, G = 46, 96; low = G - 4; up = f; ramp = (TOAST, MATCHA, BLUEB, CUSTARD)[n]; tail(m + 34, G - 12, 50, (TOAST, MATCHA, TOAST, BUN)[n], 1, 10, (CUSTARD, CREAM, BLUEB, CREAM)[n], .9); top = (26, 24, 22, 30)[n] - up
    [soft_ear(m + s * 22, top + 13, 24, 27, (TOAST, MATCHA, TOAST, BUN)[n], s, PINKC, thick=4) for s in (-1, 1)]
    if n == 0:
        w = lambda y: 43 * math.sqrt(max(0, 1 - ((64 - y) / (64 - top)) ** 2)) if y < 64 else 43 - (y - 64) * .10
        turned(m, top, low, w, lambda u, a, e, x, y: (TOAST, (noise(x / 4, y / 5, 3) - .5) * .9 + .6 - 1.9 * (1 - abs(2 * ((u * 3.5 + .5 + (y - 60) * .006 * (1 if u > 0 else -1)) % 1) - 1)) ** 4 - .3 * abs(u), 0))
    elif n == 1:
        w = lambda y: 44 * math.sqrt(max(0, 1 - ((60 - y) / (60 - top)) ** 2)) if y < 60 else 44 - (y - 60) * .08
        turned(m, top, low, w, lambda u, a, e, x, y: (MATCHA if y < 74 + 2 * math.sin(a * 20) else BUN, (noise(x / 2, y / 2, 3) - .5) * .8 - (1.6 if y < 72 and ((a * 9 + e * .06) % 1 < .12 or (a * 9 - e * .06) % 1 < .12) else 0), 0))
    elif n == 2:
        turned(m, 58, low, lambda y: 36 - (y - 58) * .08, staves(BLUEB, 20, CREAM)); w = lambda y: 45 * math.sqrt(max(0, 1 - ((52 - y) / (52 - top)) ** 2)) if y < 52 else 45 - (y - 52) * 1.0
        turned(m, top, 62, w, baked(TOAST, 9)); dice = random.Random(8); [ball(m + dice.uniform(-36, 36), dice.uniform(top + 7, 36), 3.4, BLUEB, 3, 0, True) for _ in range(9)]
    else:
        w = lambda y: 43 * math.sqrt(max(0, 1 - ((62 - y) / (62 - top)) ** 2)) if y < 62 else 43 - (y - 62) * .12
        turned(m, top, low, w, baked(BUN, 12)); turned(m, 60, 71, lambda y: 45 + 2.4 * math.sin(y * 1.1), plain(CREAM, .8)); drip(m, top + 15, 30, 4, CHOCO, 5, 3, 9, 9, 10); turned(m, top - 1, top + 16, lambda y: w(y) + .6, plain(CHOCO, .3, .3)); o(m - 10, top + 6, 6, 2, CHOCO[6])
    snooze(m, 48 - up if n != 2 else 46 - up, 14); sweet_door(m, low + 1, 16, 25, CREAM, (BERRY, ['1c2c12', '30481e', '48662c', '6a8a40', '9ab464', 'cce094', 'f4fccc'], CHOCO, PINKC)[n]); steps(m, low + 1, 22, 2); [pane(m + a - 4, low - 22, 8, 11, CREAM, (['ffffff', 'ffd45c'], ['ffffff', 'b8c8ff'], ['ffd2d8', 'ffffff'], ['ffd45c', 'ffffff'])[n]) for a in (-25, 25)]
    outline(); whiskers(m - 41, m + 41, 54 - up, 8, 2); paws_(m, G + 4, 24, (CUSTARD, BUN, CREAM, CREAM)[n]); gum(m + 50, G + 3, 5, (BERRY, LEMON, SKY, PINKC)[n]); shade(m + 4, G + 1, 48, 5); finish('ph_boat%d-%d' % (n, f), m, G)


# ---- mill, gate, shed and stalls ---------------------------------------------------------------------------------------------------------
def mill(f):
    """A tower of waffle under soft ice, and the wind turns its fish of rock candy."""
    begin(148, 200); random.seed(17); g = 190; m = 74; top = g - 96; turned(m, top, g, lambda y: 25 + 10 * max(0, (y - top) / 96) ** 1.3, wafer(9)); turned(m, g - 7, g, lambda y: 39, staves(PINKC, 18, CREAM)); turned(m, top + 46, top + 54, lambda y: 32 + 1.4 * math.sin((y - top - 46) / 8 * math.pi), plain(CREAM, .6))
    [soft_ear(m + s * 21, top - 6, 25, 32, PINKC, s, CREAM, thick=4) for s in (-1, 1)]
    for r, y0, y1 in ((33, top - 22, top + 8), (25, top - 34, top - 12), (15, top - 44, top - 26)): turned(m, y0, y1, lambda y, r=r, y0=y0, y1=y1: r * math.sqrt(max(0, 1 - ((y - (y0 + y1) / 2) / ((y1 - y0) / 2)) ** 2)), lambda u, a, e, x, y: (PINKC, .3 + .9 * math.sin(a * 9 + y * .3), 0))
    berry(m, top - 47, 5); drip(m, top + 2, 29, 4, PINKC, 5, 2, 8, 10, 5); sweet_door(m, g - 2, 18, 31, CREAM); steps(m, g - 2, 24, 2); pane(m - 5, top + 24, 10, 12, CREAM); outline(); hx, hy = m, top - 6; turn = f * math.pi / 8
    for n in range(4):
        a = turn + n * math.pi / 2; ca, sa = math.cos(a), math.sin(a); at = lambda u, v: (hx + u * ca - v * sa, hy + u * sa + v * ca); R_ = (BERRY, LEMON, MINT, LILAC)[n]; cane(*at(3, 0), *at(58, 0), 3, BERRY)
        fish = lambda k: [at(16 + t * 36, 10 * k * math.sin(math.pi * t) ** .8) for t in (i / 12 for i in range(13))] + [at(16 + t * 36, -10 * k * math.sin(math.pi * t) ** .8) for t in (i / 12 for i in range(12, -1, -1))]
        poly(fish(1.16), LINE); poly(fish(1), R_[3]); poly(fish(.62), R_[4]); poly([at(49, 0), at(63, 11), at(60, 0), at(63, -11)], LINE); poly([at(51, 0), at(61, 8), at(58, 0), at(61, -8)], R_[4]); [l([at(27 + i * 6, -7), at(29 + i * 6, 0), at(27 + i * 6, 7)], R_[2]) for i in range(3)]; o(*at(22, -2), 2, 2, LINE); o(*at(34, -4), 2.4, 1.2, 'ffffff')
    ball(hx, hy, 6, MOON); b(hx - 3, hy - 3, 2, 2, 'fff3c4'); shade(m + 6, g, 48, 6); keep('pp_mill-%d' % f, m, g)


def gate():
    """Two canes that lean together, icing over them, and ears."""
    begin(140, 160); random.seed(18); g = 150; m = 70; cy = g - 62; R_ = 48
    for s in (-1, 1): cane(m + s * R_, g - 6, m + s * R_, cy, 14, BERRY if s < 0 else PINKC)
    for y in range(cy - R_ - 9, cy + 1):
        for x in range(m - R_ - 9, m + R_ + 10):
            u, v = x + .5 - m, cy + .5 - y; q = math.hypot(u, v); r = (q - R_) / 7
            if abs(r) > 1.14: continue
            red = int((math.atan2(v, u) * R_ + r * 5 + 400) // 7) % 2; dot(x, y, [LINE] * 7 if abs(r) > 1 else (PINKC if u > 0 else BERRY) if red else CREAM, 4.0 - r * .3 - (u * .3 - v * .5) / R_ * 1.4 - (.9 if abs(r) > .8 else 0))
    [soft_ear(m + s * 32, cy - 36, 32, 34, LILAC, s, PINKC) for s in (-1, 1)]
    for i in range(-54, 55): u = i / 56; y = cy - 56 * math.sqrt(1 - u * u); e = 7 + 5 * abs(math.sin(i * .33)) * (1 - abs(u) * .4); [dot(m + i, y + j, CREAM, 5.2 - (j + 3) / e * 1.6 - u * .5 - (1.6 if j > e - 1.6 else 0)) for j in range(-3, int(e) + 1)]
    [ball(m + 56 * math.sin(a), cy - 56 * math.cos(a) - 2, 4, q) for a, q in ((-.95, LEMON), (-.32, MINT), (.32, SKY), (.95, LEMON))]; crescent(m, cy - 68, 10)
    [big_eye(m + s * 13, cy - R_ + 13, 6, 'amber', 0, MOON, LILAC) for s in (-1, 1)]; nose(m, cy - R_ + 18, .9); [l([(m + s * 26, cy - 34), (m + s * 26, cy - 20)], IRON[2]) for s in (-1, 1)]; board(m, cy - 22, 'PAWPRINT', NIGHT)
    for s in (-1, 1): x = m + s * R_; turned(x, g - 11, g, lambda y: 14 - (1 if y < g - 9 else 0), wafer(6)); drip(x, g - 13, 14, 2, CREAM, 5 + s, 1, 4, 7, 3)
    outline(); [lantern_(m + s * 34, cy - 4) for s in (-1, 1)]; [flower(m + s * (R_ + a), g - 14 - e, 5, q) for s in (-1, 1) for a, e, q in ((5, 0, PINKC), (-6, 7, LEMON), (6, 14, LILAC))]; [shade(m + s * R_, g, 16, 4) for s in (-1, 1)]; keep('pt_gate', m, g)


def shed():
    """A shed of gingerbread."""
    begin(78, 74); g = 68; m = 39; [soft_ear(m + s * 17, 26, 20, 22, CHOCO, s, PINKC, thick=3) for s in (-1, 1)]
    for y in range(18, 40):
        w = 20 + (y - 18) * .62; [dot(x, y, CHOCO, 4.0 - (x - m) / w * 1.0 - (y - 18) * .03 - (1.4 if (y - 18) % 7 == 0 or (x + (y - 18) // 7 * 5) % 10 == 0 else 0)) for x in range(int(m - w), int(m + w) + 1)]
    for y in range(40, g): [dot(x, y, TOAST, 4.0 - (x - m) / 28 * 1.0 - (y - 40) * .02 + (noise(x / 4, y / 4, 3) - .5) * .8) for x in range(m - 27, m + 28)]
    for x in range(m - 33, m + 34): e = 37 + (x % 9 in (0, 1, 2, 3)) * 3; [dot(x, y, CREAM, 5 - (y - 36) * .3 - (1.6 if y == e + 1 else 0)) for y in range(36, e + 2)]
    [dot(x, 17 + j, CREAM, 5 - j * .5) for x in range(m - 21, m + 22) for j in range(3 + (x % 8 < 3) * 2)]; [ball(x, 16, 3, q) for x, q in ((m - 14, BERRY), (m, LEMON), (m + 14, MINT))]; sweet_door(m, g, 17, 24, CREAM); outline(); shade(m, g, 32, 4); keep('pp_shed', m, g)


def stalls():
    """Three of them under fondant: fish of sugar, wool of sugar, and fruit."""
    for n, (ramp, goods) in enumerate(((SKY, ('7ab0e0', 'f29cb0', 'fde08c', 'a9e0cc')), (PINKC, ('f26478', '78d0c0', 'ffd860', 'c49ae8')), (MATCHA, ('f0784c', 'f8e06c', '94c868', 'e0586c')))):
        begin(88, 88); g = 78; m = 43; [soft_ear(m + s * 23, 22, 22, 24, ramp, s, PINKC, thick=4) for s in (-1, 1)]; [cane(m + s * 31, 30, m + s * 31, g - 2, 5, BERRY) for s in (-1, 1)]; b(m - 29, 34, 58, 24, '4a2434'); glaze(m - 29, 34, 58, 9, '1a0c1470')
        for i in range(5):
            x = m - 23 + i * 11.4; l([(x, 34), (x, 39)], ROPE[3])
            if n == 0: little_fish(x, 42, goods[i % 4])
            elif n == 1: ball_(x, 43, 4, goods[i % 4])
            else: ball(x, 43, 4, (CARAMEL, LEMON, MATCHA, BERRY)[i % 4])
        turned(m, 56, g, lambda y: 34, staves(CREAM, 14, ramp)); top_(m, 56, 34, 5, WAFFLE); [ball(m - 25 + i * 8.4, 53 + 2 * math.cos((i - 3) * .5), 4.4, q) for i, q in enumerate((BERRY, LEMON, MINT, LILAC, CARAMEL, SKY, PINKC))]; drip(m, 57, 34, 4, CREAM, 3 + n, 1, 4, 8, 2)
        awning(m - 38, m + 38, 18, ramp, CREAM, 14); [ball(m + a, 17, 3, q) for a, q in ((-36, BERRY), (36, BERRY), (0, LEMON))]; outline(); lantern_(m + 37, 44); shade(m, g, 38, 5); keep('pt_stall%d' % n, m, g)


def everything():
    tally(); exchange(); loft(); kitchen(0); kitchen(1); light_(); [q(f) for f in range(3) for q in (shortcake, cocoa, pearls, doughnuts, loaf, condo)]; [box(f) for f in (0, 1)]; [small(n, f) for n in range(4) for f in (0, 1)]; [mill(f) for f in range(4)]; gate(); shed(); stalls()


if __name__ == '__main__':
    from paw_houses import look
    everything(); look(sys.argv[1] if len(sys.argv) > 1 else 'paw_cakes.png', sys.argv[2:])
