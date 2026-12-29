"""Pearlmere, the merfolk's city on the back of a sleeping whale: houses, palace, things in the streets, the ground they stand on and the light
that falls through the water. No outline round anything, light from the upper left, windows always warm.

Run from this folder with Pillow installed:  python3 pearl.py [names]   shows them;   python3 pearl.py pack   writes PearlTown and PearlThings;
python3 pearl.py ground   writes Pearl_Ground.png (about two minutes)."""
import math, os, random, sys, tempfile
from PIL import Image, ImageDraw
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


def pane(x, y, w=13, h=18, lit=LIT, box=None):
    """A lit window with a round top, a sill, and sometimes a box of anemones."""
    c = x + w / 2; b(x - 2, y + 2, w + 4, h, '2a2038'); o(c - .5, y + 3, w / 2 + 1.5, 6, '2a2038'); b(x, y + 3, w, h - 3, 'e8963c'); o(c - .5, y + 4, w / 2 - .5, 5, lit); b(x, y + 4, w, h - 8, lit); b(x + 1, y + 4, max(2, w // 2 - 2), h // 2 - 2, 'fff6cc')
    b(round(c) - 1, y, 1, h, '7a4a2c'); b(x, y + h // 2 + 1, w, 1, '7a4a2c'); b(x - 3, y + h, w + 6, 2, 'efe6c4'); b(x - 3, y + h + 2, w + 6, 1, '6f8a96'); lamp(c, y + h / 2, 22)
    if box:
        b(x - 2, y + h - 1, w + 4, 4, '875534'); b(x - 2, y + h - 1, w + 4, 1, 'b07c4c')
        for i in range(0, w + 3, 3): q = random.choice((2, 3, 4)); b(x - 1 + i, y + h - 1 - q, 2, q, box if i % 2 else mix(box, 'fff0c0', .4)); b(x - 1 + i, y + h - 2 - q, 2, 1, mix(box, 'fff8e0', .6))


def door(cx, g, w=24, h=40, col='7a4028', shell='gold'):
    """High enough for one who carries a trident."""
    r = w / 2; b(cx - r - 4, g - h + r, w + 8, h - r, 'c9b888'); o(cx - .5, g - h + r, r + 3.5, r + 3, 'c9b888'); b(cx - r - 4, g - h + r, 2, h - r, 'fff0c8'); b(cx - r - 1, g - h + r, w + 2, h - r, '2a2038'); o(cx - .5, g - h + r, r + .5, r, '2a2038')
    px = kit.im.load(); c0, c1, c2 = hx(mix(col, '1c0e10', .5)), hx(col), hx(mix(col, 'ffe0a0', .28))
    for y in range(int(g - h), int(g)):
        for x in range(int(cx - r), int(cx + r)):
            e = r if y > g - h + r else math.sqrt(max(0, r * r - (g - h + r - y) ** 2))
            if abs(x - cx + .5) < e - .5: k = (x - int(cx - r)) % 6; px[x, y] = (c0 if k == 0 or x == int(cx) else c2 if k == 1 else c1) + (255,)
    for y in (g - 11, g - h + r + 3): b(cx - r, y, w, 2, 'b98030'); b(cx - r, y, w, 1, 'f6d67c')
    o(cx + 4, g - h * .42, 2, 2, 'f6d67c'); b(cx + 3, g - h * .42 - 1, 1, 1, 'fffbe0'); b(cx - r - 6, g - 3, w + 12, 3, 'c9cfb6'); b(cx - r - 6, g - 3, w + 12, 1, 'fffaea')
    if shell: scallop(cx, g - h + 1, r * .8, r * .72, ROOF[shell], 5, 2, False)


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


def sill(x0, x1, y): b(x0, y, x1 - x0, 4, 'c9b888'); b(x0, y, x1 - x0, 1, 'fff4d0'); b(x0, y + 4, x1 - x0, 2, '1c2c44')


# ---- houses -----------------------------------------------------------------------------------------------------------------------------------
def h_scallop(roof='rose', dcol='7a4028', chimney=False):
    new(140, 134, 3); wall(24, 116, 70, 130, 3)
    scallop(70, 76, 62, 64, ROOF[roof], 11, 3); sill(22, 118, 76); door(70, 130, 24, 42, dcol)
    if chimney: wall(100, 117, 8, 58, 7); b(97, 5, 23, 5, 'c9cfb6'); b(97, 5, 23, 1, 'fffaea'); b(102, 5, 13, 2, '2a2038'); b(24, 84, 26, 0, '000000'); poly([(20, 82), (54, 82), (58, 92), (16, 92)], 'f07068'); [poly([(20 + i * 9, 82), (24 + i * 9, 82), (25 + i * 9 + (i - 2), 92), (20 + i * 9 + (i - 2), 92)], 'fff6e8') for i in range(4)]
    pane(33, 94, box='e2647c'); pane(94, 94, box='f6b088'); weeds(10, 34, 131, 4, 2); weeds(108, 130, 131, 4, 5); kit.keep('h_scallop' + ('' if roof == 'rose' else '_' + roof), 70, 130)


def h_conch():
    new(124, 196, 4); wall(24, 100, 98, 192, 4); conch(60, 106, 106, 98, ROOF['gold'], 4); sill(20, 104, 106); door(62, 192, 24, 42, '8a5420', 'rose'); pane(31, 124, 11, 16); pane(82, 124, 11, 16); pane(56, 118, 13, 17); pane(29, 160, 11, 16, box='9070bc'); pane(85, 160, 11, 16, box='e2647c')
    for x in (44, 60, 76): b(x, 107, 1, 7, 'b98030'); o(x, 116, 3, 3.4, 'dfae4a'); o(x - 1, 115, 1.4, 1.4, 'fff4c0')                                    # the maker's bells
    weeds(8, 26, 193, 4, 3); weeds(98, 116, 193, 4, 8); kit.keep('h_conch', 62, 192)


def h_urchin():
    new(160, 124, 5)
    for i in range(23): a = math.pi * (i + .5) / 23; q = 66 + 5 * (i % 2); l([(80 + math.cos(a) * 44, 84 - math.sin(a) * 44), (80 + math.cos(a) * (q + 4), 84 - math.sin(a) * q)], '463070', 4); l([(79 + math.cos(a) * 44, 84 - math.sin(a) * 44), (79 + math.cos(a) * (q + 2), 84 - math.sin(a) * (q - 2))], 'b89cd8', 2); b(79 + math.cos(a) * (q + 3), 83 - math.sin(a) * q, 2, 2, 'fbf0ff')
    ball(80, 84, 53, 52, ROOF['violet'], 5, 120, lambda x, y, i, j: .13 if (x + y // 5 * 4) % 11 < 2 and y % 5 < 2 else 0); door(80, 120, 26, 36, '3a6a68', 'teal'); pane(41, 84, 13, 17, box='7cc4a4'); pane(106, 84, 13, 17, box='7cc4a4'); weeds(22, 40, 121, 3, 3); weeds(120, 140, 121, 3, 6); kit.keep('h_urchin', 80, 120)


def h_hull():
    new(200, 140, 6); wall(30, 170, 84, 136, 6)
    def f(x, y):
        u = (x - 100) / 94; top = 12 + 62 * abs(u) ** 2.6
        if abs(u) > 1 or y < top or y > 92 - 6 * (1 - u * u): return None
        r = (y - top) / 11; return .72 - (y - 12) / 80 * .34 - u * .16 - .30 * (int(y - top) % 11 == 10) - .10 * (int(y - top) % 11 == 9) - .2 * ((x + int(r) * 19) % 47 == 0) + (noise(x * .05, y * .6, 6) - .5) * .4
    paint(f, 0, 8, 200, 96, ROOF['wood']); b(92, 0, 14, 18, '5e3826'); b(92, 0, 4, 18, 'b07c4c'); b(90, 0, 18, 3, 'dcae74')
    for x in (60, 140): o(x, 58, 9, 9, 'b98030'); o(x, 58, 7, 7, '2a2038'); o(x, 58, 6, 6, LIT); o(x - 2, 56, 2.4, 2.4, 'fff6cc'); b(x - 6, 58, 13, 1, '7a4a2c'); b(x, 52, 1, 13, '7a4a2c'); lamp(x, 58, 26)
    door(100, 136, 26, 42, '3d5a7a'); pane(48, 104, box='f6d67c'); pane(138, 104, box='e2647c'); weeds(6, 34, 137, 6, 1); weeds(166, 194, 137, 6, 3); [o(26 + i * 4, 86 - (i % 2) * 3, 2.4, 2.4, ('efe6c4', 'c9cfb6')[i % 2]) for i in range(5)]; kit.keep('h_hull', 100, 136)


def h_coral():
    """Lune's tower: she keeps the songs, and the highest window."""
    new(136, 210, 7)
    for a, c in ((.45, 'e2647c'), (.95, 'f08a9a'), (1.57, 'e2647c'), (2.2, 'f08a9a'), (2.7, 'e2647c')): branch(68 + math.cos(a) * 20, 88, 32, a, c, 4, 7)
    wall(36, 100, 82, 206, 7, MARBLE); scallop(68, 90, 42, 38, ROOF['violet'], 7, 7); sill(33, 103, 90); door(68, 206, 24, 42, '5a4c8a'); pane(60, 100, 16, 22, 'c8f0ff'); pane(43, 138, 12, 17, box='e2647c'); pane(81, 138, 12, 17, box='e2647c'); b(36, 128, 64, 3, 'c9b888'); b(36, 128, 64, 1, 'fff4d0')
    for i in range(9): x = 38 + i * 7.4; y = 128 + 5 * math.sin(i / 8 * math.pi * 2) ** 2; pearl(x, y + 5, 1.4)
    weeds(18, 38, 207, 4, 3); weeds(98, 118, 207, 4, 5); kit.keep('h_coral', 68, 206)


def h_kelp():
    new(156, 134, 8); wall(34, 122, 78, 130, 8)
    def f(x, y):
        u = (x - 78) / 70; top = 16 + 48 * u * u
        if abs(u) > 1 or y < top or y > 88 + 6 * math.sin(x * .5) + 3 * math.sin(x * 1.3): return None
        return .80 - (y - top) / 74 * .5 - u * .15 - .22 * ((x * 2 + y) % 13 < 3) + (noise(x * .4, y * .06, 8) - .5) * .55
    paint(f, 0, 8, 156, 100, ROOF['kelp']); [o(x, y, 3, 2.4, c) or b(x - 1, y - 1, 1, 1, 'fffbe0') for x, y, c in ((44, 44, 'ff9ab8'), (62, 28, 'ffe08a'), (96, 30, 'ff9ab8'), (116, 50, 'd0a8ff'), (80, 20, 'ff8a9a'))]
    door(78, 130, 24, 40, '7a4028', 'coral'); pane(42, 102, 13, 16, box='ffe08a'); pane(102, 102, 13, 16, box='ff9ab8'); post(12, 131, 48); weeds(126, 150, 131, 7, 2); kit.keep('h_kelp', 78, 130)


def h_pot(big=False):
    new(150, 160, 9); band = lambda x, y, i, j: -.22 if (y - 52) % 30 in (0, 1, 2) else .10 if (y - 52) % 30 == 3 else 0
    for s in (-1, 1): l([(75 + s * 17, 31), (75 + s * 46, 35), (75 + s * 52, 66)], '8e3428', 9); l([(73 + s * 17, 29), (73 + s * 46, 33), (73 + s * 50, 64)], 'e2845a', 3)
    ball(75, 104, 64, 58, ROOF['coral'], 9, 156, band); b(52, 18, 46, 38, '8e3428'); b(53, 18, 34, 38, 'c05838'); b(55, 18, 13, 38, 'e2845a'); b(43, 10, 64, 10, 'c05838'); b(43, 10, 64, 2, 'ffdcb8'); b(43, 18, 64, 2, '8e3428')
    for i in range(9): x = 30 + i * 10; poly([(x, 56), (x + 9, 56), (x + 4, 65)], ('fff2cc', '2a9c94')[i % 2])
    door(75, 156, 28, 44, '2a7674', 'gold'); pane(26, 104, 13, 18, box='7cc4a4'); pane(111, 104, 13, 18, box='7cc4a4'); weeds(8, 28, 157, 4, 4); weeds(122, 142, 157, 4, 7); kit.keep('h_pot', 75, 156)


def h_hall():
    """The Hall of Songs."""
    new(256, 214, 10); wall(22, 234, 110, 208, 10, MARBLE, 12); scallop(128, 118, 118, 108, ROOF['teal'], 15, 10); sill(14, 242, 118)
    for i in (0, 1, 2, 5, 6, 7): x = 28 + i * 27; b(x, 124, 11, 82, 'a8b8cc'); b(x, 124, 4, 82, 'fffaea'); b(x + 9, 124, 2, 82, '5a6c92'); b(x - 3, 122, 17, 5, 'eae8d8'); b(x - 3, 122, 17, 1, 'ffffff'); b(x - 3, 202, 17, 5, 'ccd6d8')
    door(128, 208, 38, 60, '5a4c8a', 'gold'); [pane(x, 146, 11, 26) for x in (42, 69, 177, 204)]; o(128, 62, 17, 17, 'b98030'); o(128, 62, 14, 14, '185258'); o(128, 62, 12, 12, LIT); o(125, 58, 5, 5, 'fff6cc'); lamp(128, 62, 44)
    b(133, 53, 2, 16, '8a5420'); o(131, 69, 3.4, 2.6, '8a5420'); b(133, 53, 7, 3, '8a5420')                                                              # a note
    for i, c in enumerate(('7cc4a4', 'f6d67c', 'eb9a90', 'b89cd8', '7cc4a4')): o(108 + i * 10, 134, 3, 3.6, c); b(107 + i * 10, 131, 1, 1, 'ffffff')
    steps(128, 214, 60, 3, 6, 3); weeds(4, 26, 209, 6, 4); weeds(230, 252, 209, 6, 9); kit.keep('h_hall', 128, 208)


def h_palace():
    """The Tide Palace: a shell in the middle as wide as a street, towers that wind upwards, and the pearl nobody has ever dared to weigh."""
    new(500, 420, 11); G = 404
    for x, w, h, r, c in ((14, 56, 196, 100, 'violet'), (430, 56, 196, 100, 'violet'), (70, 44, 150, 82, 'gold'), (386, 44, 150, 82, 'gold')):
        wall(x, x + w, G - h, G, x + 3, MARBLE, 12); conch(x + w / 2, G - h + 6, w + 30, r, ROOF[c], x); sill(x - 5, x + w + 5, G - h + 4); [pane(x + w // 2 - 7, G - h + 24 + q * 44, 14, 22) for q in range(h // 48)]
    for x, w, h in ((106, 84, 214), (310, 84, 214)):
        wall(x, x + w, G - h, G, x, MARBLE, 12); scallop(x + w / 2, G - h + 6, w / 2 + 15, 56, ROOF['teal'], 9, x); sill(x - 6, x + w + 6, G - h + 6); [pane(x + 13 + e * 42, G - h + 26 + q * 46, 16, 26, box='f08a9a' if q == 2 else None) for q in range(4) for e in (0, 1)]
    wall(178, 322, 176, G, 5, MARBLE, 13); scallop(250, 188, 104, 112, ROOF['rose'], 17, 3); scallop(250, 188, 58, 62, 'cf6a74 eb9a90 fcd0b4 fff0dc fffaf0', 11, 5, False); sill(152, 348, 188); b(152, 194, 196, 4, 'b98030'); b(152, 194, 196, 1, 'f6d67c')
    ball(250, 54, 30, 30, ROOF['pearl'], 4); o(240, 42, 7, 6, 'ffffff'); lamp(250, 54, 120, 'w'); b(216, 80, 68, 7, 'b98030'); b(216, 80, 68, 2, 'fff4c0'); [poly([(x, 80), (x + 10, 80), (x + 5, 66)], 'dfae4a') for x in range(216, 280, 11)]
    o(250, 168, 19, 19, 'b98030'); o(250, 168, 16, 16, '463070')                                                                                        # the rose window
    for i in range(8): a = i * math.pi / 4; o(250 + math.cos(a) * 9.5, 168 + math.sin(a) * 9.5, 4.4, 4.4, ('ffd27a', 'f6a0b0', '9ae0e8', 'c8b0f0')[i % 4]); b(249 + math.cos(a) * 9.5, 166 + math.sin(a) * 9.5, 2, 2, 'fffbe0')
    o(250, 168, 4.4, 4.4, 'fff6cc'); lamp(250, 168, 60)
    [pane(190 + e * 34, 208 + q * 42, 15, 24, box='f08a9a' if q else None) for q in range(2) for e in (0, 1, 2, 3)]
    b(196, 300, 108, 104, 'c9b888'); o(250, 300, 54, 40, 'c9b888'); b(196, 300, 4, 104, 'fff4d0'); b(204, 300, 92, 104, '2a2038'); o(250, 300, 46, 33, '2a2038'); scallop(250, 302, 44, 31, ROOF['gold'], 11, 6, False); door(250, G, 66, 100, '8a3a52', None); b(249, 306, 3, 98, 'dfae4a'); b(249, 306, 1, 98, 'fff4c0')
    for x in (226, 272): ball(x, 356, 7, 7, ROOF['gold'], 3); lamp(x, 356, 30)
    for x in (158, 326): b(x, 246, 18, 78, 'a84460'); b(x, 246, 4, 78, 'eb9a90'); b(x + 16, 246, 2, 78, '7a2a4c'); poly([(x, 324), (x + 17, 324), (x + 8, 312)], '8294b4'); scallop(x + 9, 278, 7, 7, ROOF['gold'], 5, 1, False); b(x - 3, 243, 24, 4, 'dfae4a'); b(x - 3, 243, 24, 1, 'fff4c0')
    for s in (-1, 1):                                                                                                                                  # a pearl in its shell on each side of the stair
        x = 250 + s * 82; b(x - 14, 374, 28, 30, 'a8b8cc'); b(x - 14, 374, 7, 30, 'fffaea'); b(x + 9, 374, 5, 30, '8294b4'); b(x - 18, 369, 36, 6, 'eae8d8'); b(x - 18, 369, 36, 2, 'ffffff'); b(x - 10, 384, 20, 2, 'dfae4a'); scallop(x, 368, 21, 24, ROOF['gold'], 9, 3, False); ball(x, 358, 10, 10, ROOF['pearl'], 2); lamp(x, 358, 40, 'w')
    steps(250, 420, 96, 6, 9, 3); random.seed(4)
    for x, c in ((96, 'e2647c'), (404, 'e2647c'), (8, 'e2845a'), (492, 'e2845a')): [branch(x, 406, 18, a, c, 4, 5) for a in (1.0, 1.6, 2.2)]
    weeds(60, 110, 405, 7, 5); weeds(390, 440, 405, 7, 6); kit.keep('h_palace', 250, G)


def h_gate(open_=False):
    """The Sea Gate. It has been shut for four hundred years; the chains are only for show, the promise holds it."""
    new(300, 236, 12); wall(8, 74, 34, 230, 3, SUNK, 14); wall(226, 292, 34, 230, 4, SUNK, 14); wall(8, 292, 20, 72, 6, SUNK, 14)
    for x in (4, 222): b(x, 26, 74, 9, '5a7484'); b(x, 26, 74, 2, '9ab4b8'); [b(x + 4 + i * 18, 12, 11, 15, '40586e') or b(x + 4 + i * 18, 12, 4, 15, '7c93a0') for i in range(4)]
    b(74, 72, 152, 158, '08101e'); o(150, 76, 75, 40, '08101e'); px = kit.im.load()
    if not open_:
        for i in range(152):
            for j in range(-38, 158):
                x, y = 74 + i, 72 + j; d = math.hypot(i - 76, (j - 70) * .95)
                if j < 4 and ((i - 76) / 75) ** 2 + ((j - 4) / 40) ** 2 > 1: continue
                px[x, y] = hx(mix('122036', '2f5268', clip(.72 - d / 150 + (noise(x * .2, y * .2, 3) - .5) * .5 - .25 * (i % 19 == 0)))) + (255,)
        b(149, 40, 3, 190, '050a14')
        for r in (60, 44, 28):
            for a in range(0, 360): q = math.radians(a); b(150 + math.cos(q) * r, 142 + math.sin(q) * r, 2.4, 2.4, '3fb0a8' if a % 24 < 15 else '1a5058')
        ball(150, 142, 15, 15, ROOF['aqua'], 2); lamp(150, 142, 60, 'c')
        for i in range(5): y = 88 + i * 30; [o(76 + k * 7.6, y + 14 * math.sin(k / 19 * math.pi), 3.2, 2.2, 'a08a62' if k % 2 else '5a4a3a') for k in range(20)]
    else:
        for s in (-1, 1):
            for i in range(26):
                for j in range(190): x = 150 + s * (76 - i) - (s > 0); y = 40 + j; e = 76 - 75 * math.sqrt(max(0, 1 - ((36 - j) / 40) ** 2)) if j < 36 else 0; px[x, y] = px[x, y] if i < e else hx(mix('122036', '3a6478', clip(.7 - i / 40 + (noise(x * .2, y * .2, 3) - .5) * .4))) + (255,)
        im = kit.im                                                                                                                                    # through the arch one sees the way
        for y in range(36, 230):
            for x in range(100, 200):
                if px[x, y][:3] == hx('08101e'): px[x, y] = (0, 0, 0, 0)
    for x, h, c in ((20, 90, '2a7674'), (32, 60, '4a9c6c'), (262, 110, '2a7674'), (276, 70, '4a9c6c'), (250, 46, '2a7674')): weed(x, 231, h, c, x, 0, 2)
    for x in (41, 259): scallop(x, 66, 18, 17, '40586e 5a7484 7c93a0 b4c4c0', 7, 2, False)
    kit.keep('h_gate' + ('_open' if open_ else ''), 150, 230)


HOUSES = {'scallop': h_scallop, 'bakery': lambda: h_scallop('coral', '5a3014', True), 'teal': lambda: h_scallop('teal', '5a4c8a'), 'conch': h_conch, 'urchin': h_urchin, 'hull': h_hull, 'coral': h_coral, 'kelp': h_kelp, 'pot': h_pot, 'hall': h_hall, 'palace': h_palace, 'gate': h_gate, 'gate_open': lambda: h_gate(True)}


# ---- things in the streets --------------------------------------------------------------------------------------------------------------------
def t_lamp(): new(34, 64); post(10, 62, 52); kit.keep('p_lamp', 11, 62)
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


def t_market():
    for name, c, goods in (('coral', 'e2647c', 'pearls'), ('teal', '3a9a94', 'pots'), ('gold', 'dfa040', 'fruit')):
        new(112, 100, 4)
        for x in (8, 98): b(x, 24, 5, 74, '5e3826'); b(x, 24, 2, 74, 'b07c4c')
        b(4, 66, 104, 30, '875534'); b(4, 66, 104, 5, 'dcae74'); b(4, 71, 104, 2, '5e3826'); [b(4 + i * 13, 73, 1, 23, '5e3826') for i in range(8)]; scallop(56, 92, 14, 14, ROOF['gold'], 7, 1, False)
        for i in range(10):
            x = 1 + i * 11; col = c if i % 2 == 0 else 'fff2dc'; poly([(x + 3, 6), (x + 14 - 1, 6), (x + 11, 28), (x, 28)], col); b(x, 28, 11, 3, mix(col, '2a2038', .22)); o(x + 5, 31, 5, 4, mix(col, '2a2038', .10)); b(x + 3, 6, 11, 2, mix(col, 'fffbe0', .5))
        for i in range(8):
            x = 13 + i * 12
            if goods == 'pearls': b(x - 5, 58, 11, 8, ('7a2a4c', '3a5a9a')[i % 2]); [pearl(x + e, 58 - (e == 0) * 3, 2.6) for e in (-3, 0, 3)]
            if goods == 'pots': o(x, 59, 4.6, 6, ('c05838', '2a7674', 'b98030')[i % 3]); o(x - 1, 57, 2, 3, ('f6b088', '7cc4a4', 'f6d67c')[i % 3]); b(x - 3, 51, 6, 2, 'fff2cc')
            if goods == 'fruit': [o(x + e, 61 - (e == 0) * 5, 3.6, 3.4, q) or b(x + e - 2, 59 - (e == 0) * 5, 2, 1, 'fffbe0') for e, q in ((-4, 'e2647c'), (0, '94bc58'), (4, 'f6b050'))]
        for x in (20, 92): jelly(x, 41, 5); lamp(x, 41, 36)
        weeds(0, 12, 98, 2, 3); kit.keep('p_stall_' + name, 56, 97)


def t_small():
    new(60, 34); scallop(30, 22, 27, 21, ROOF['rose'], 9, 2, False); b(5, 21, 50, 6, 'a84460'); b(5, 21, 50, 2, 'eb9a90'); [b(x, 27, 5, 5, '4a667c') for x in (9, 46)]; kit.keep('p_bench', 30, 32)
    new(54, 44); o(27, 18, 25, 10, '5a6c92'); o(27, 16, 25, 10, 'ccd6d8'); o(26, 15, 23, 8, 'fffaea'); b(24, 24, 7, 17, '8294b4'); b(24, 24, 2, 17, 'eae8d8'); o(27, 41, 11, 3, '5a6c92')
    for x, y in ((15, 14), (38, 17)): o(x, y, 6, 3, '2a7674'); o(x, y - 1, 5, 2, '94bc58'); b(x - 3, y - 2, 5, 1, 'd2de84')
    kit.keep('p_table', 27, 42)
    for f in range(4):                                                                                                                              # the noodle pot
        new(70, 86); b(12, 54, 46, 28, '4a667c'); b(12, 54, 46, 3, 'c9cfb6'); b(14, 57, 8, 25, '6f8a96'); o(35, 70, 11, 9, '2a2038'); o(35, 72, 8, 6, 'e8963c'); o(35, 73, 5, 4, 'fff0a0'); lamp(35, 71, 34, 'f'); o(35, 46, 24, 12, '3a2a34'); o(34, 44, 23, 10, '6a5a68'); o(35, 38, 23, 7, '9a8a98'); o(35, 38, 20, 5, '2f7048')
        for i in range(7): x = 20 + i * 5; b(x, 36 + math.sin(i + f) * 1.4, 5, 1, ('d2de84', '94bc58')[i % 2])
        for i in range(6): u = (i / 6 + f / 4 / 6 * 1.5) % 1; o(35 + math.sin(i * 2.1 + u * 4) * 10, 32 - u * 30, 2.6 - u * 1.4, 2.6 - u * 1.4, mix('dcfaec', '58b4c0', u * .6))
        kit.keep(f'p_pot-{f}', 35, 82)
    new(60, 64); [b(x, 14, 5, 48, '5e3826') or b(x, 14, 2, 48, 'b07c4c') for x in (6, 49)]; b(2, 10, 56, 34, '875534'); b(2, 10, 56, 3, 'dcae74'); scallop(30, 11, 14, 11, ROOF['gold'], 7, 1, False)
    for x, y, w, h, c in ((7, 17, 14, 18, 'fff6dc'), (24, 16, 12, 12, 'dcfaec'), (39, 18, 14, 20, 'fff6dc'), (25, 31, 11, 10, 'fcd0b4')): b(x, y, w, h, c); [b(x + 2, y + 4 + q * 3, w - 5 + q % 2, 1, 'a89aa0') for q in range((h - 5) // 3)]; b(x + w // 2 - 1, y, 2, 2, 'e2574c')
    kit.keep('p_board', 30, 62)
    for k, c in enumerate(('coral', 'teal')): new(36, 48); ball(17, 28, 14, 18, ROOF[c], 3, None, lambda x, y, i, j: -.24 if y in (24, 25) else 0); b(9, 4, 16, 9, v_mid(ROOF[c], 2)); b(9, 4, 6, 9, v_mid(ROOF[c], 4)); b(6, 2, 22, 4, v_mid(ROOF[c], 3)); b(6, 2, 22, 1, v_mid(ROOF[c], 5)); kit.keep(f'p_jar{k}', 17, 46)
    new(52, 40); scallop(26, 24, 24, 22, ROOF['violet'], 9, 2, False); o(26, 27, 23, 9, '463070'); o(26, 26, 20, 7, 'e2cef0'); pearl(26, 23, 6); lamp(26, 23, 26, 'w'); b(4, 30, 44, 5, '6a4c98'); b(6, 30, 40, 1, 'b89cd8'); kit.keep('p_clam', 26, 36)
    for k in range(3):
        w = (44, 62, 30)[k]; new(w, 40, k + 3); f = lambda x, y: None if ((x - w / 2) / (w / 2 - 1)) ** 2 + ((y - 38) / 32) ** 2 > 1 + .24 * (noise(x * .2, y * .2, k) - .5) else .72 - (x - w / 2) / w * .5 - (y - 8) / 34 * .35 + (noise(x * .25, y * .3, k) - .5) * .4
        paint(f, 0, 0, w, 38, STONE); weeds(4, w - 4, 39, 3 + k % 2, k); kit.keep(f'p_rock{k}', w / 2, 37)
    for k, c in enumerate(('ff9a78', 'ffd070', 'e88ab8')): new(20, 18); [poly([(10 + math.cos(a) * 9, 9 + math.sin(a) * 7.4), (10 + math.cos(a + .75) * 3.6, 9 + math.sin(a + .75) * 3), (10 + math.cos(a - .75) * 3.6, 9 + math.sin(a - .75) * 3)], mix(c, '4a1838', .12 * (i % 2))) for i, a in enumerate(i_ * math.tau / 5 - 1.57 for i_ in range(5))]; o(9, 8, 2.6, 2, mix(c, 'fff8e0', .5)); kit.keep(f'p_star{k}', 10, 16)
    for k, c in enumerate(('rose', 'pearl', 'gold')): new(20, 16); scallop(10, 13, 8, 10, ROOF[c], 5, k, False); kit.keep(f'p_shell{k}', 10, 13)
    new(150, 104, 3); b(6, 74, 138, 26, '875534'); b(6, 74, 138, 4, 'dcae74'); [b(6 + i * 14, 78, 1, 22, '5e3826') for i in range(10)]                                    # a small stage
    b(10, 14, 130, 60, '3a1c44'); [b(10 + i * 6, 14, 3, 60, '52285e') for i in range(22)]
    for s in (0, 1): [poly([(75 + (1 - 2 * s) * (65 - i * 5), 12), (75 + (1 - 2 * s) * (60 - i * 5), 12), (75 + (1 - 2 * s) * (62 - i * 3.4), 74), (75 + (1 - 2 * s) * (66 - i * 3.4), 74)], ('d8485e', 'a8344e')[i % 2]) for i in range(6)]
    for i in range(10): o(15 + i * 13.4, 14, 7, 7, ('f6d67c', 'fff2dc')[i % 2]); 
    b(4, 6, 142, 8, 'b98030'); b(4, 6, 142, 2, 'fff4c0'); scallop(75, 9, 17, 9, ROOF['rose'], 7, 1, False); [jelly(x, 25, 5) or lamp(x, 25, 40) for x in (22, 128)]; kit.keep('p_stage', 75, 100)
    for f in range(4):                                                                                                                              # Veil's washing line
        new(170, 74, 2); [b(x, 8, 4, 64, '5e3826') or b(x, 8, 1, 64, 'b07c4c') for x in (4, 162)]; [b(6 + i, 12 + 7 * math.sin(i / 158 * math.pi), 1, 1, 'fff2dc') for i in range(158)]
        for i, (c, w, h) in enumerate((('9adcd4', 22, 26), ('fcd0b4', 18, 32), ('fffaf0', 26, 28), ('e2cef0', 18, 24), ('f6d67c', 20, 30))):
            x = 16 + i * 29; top = 13 + 7 * math.sin((x + w / 2) / 170 * math.pi)
            for j in range(h): k = 1.8 * math.sin(j * .18 + f / 4 * math.tau + i) * j / h; b(x + k, top + j, w, 1, c if j % 7 != 5 else mix(c, '8a6a9a', .2)); b(x + k, top + j, 3, 1, mix(c, 'ffffff', .5)); b(x + k + w - 3, top + j, 3, 1, mix(c, '5a4a80', .3))
            b(x + 2, top - 2, 2, 5, 'e8b040'); b(x + w - 4, top - 2, 2, 5, 'e8b040')
        kit.keep(f'p_wash-{f}', 85, 71)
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


THINGS = {'lamp': t_lamp, 'lamp2': t_lamp2, 'corals': t_corals, 'weeds': t_weeds, 'fountain': t_fountain, 'market': t_market, 'small': t_small, 'air': t_air, 'eye': t_eye, 'swimmers': t_swimmers, 'story': t_story, 'songrock': song_rock}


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


if __name__ == '__main__':
    a = sys.argv[1:]
    if 'pack' in a: kit.parts.clear(); [q() for q in HOUSES.values()]; longblue.pack(longblue.crop(kit.parts), 'PearlTown'); kit.parts.clear(); [q() for q in THINGS.values()]; longblue.pack(longblue.crop(kit.parts), 'PearlThings'); sys.exit()
    if 'things' in a: sheet([n for n in a if n in THINGS] or list(THINGS), THINGS, 'pearl_things.png', 1500); sys.exit()
    sheet([n for n in a if n in HOUSES] or list(HOUSES), HOUSES, 'pearl_look.png')
