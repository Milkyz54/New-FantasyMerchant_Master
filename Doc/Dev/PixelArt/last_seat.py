"""The last page of The Empty Seat: a table seen from above on the morning after, two loaves wrapped one by one, and between them the old map of the
carter with two rings of charcoal. A stage of 640 x 360 dots; the uppermost 25 and the lowest 44 lie under the bars of the scene. Nothing is written on it.
    python3 last_seat.py sheet out.png [names]    a look at them
    python3 last_seat.py pack [names]             writes them where the game loads them"""
import math, os, random, sys
from concurrent.futures import ProcessPoolExecutor
from PIL import Image, ImageDraw
import clay, kit
from clay import Clay, noise
from empty_seat import under
from kit import b, l, o, poly
from paw_rooms import H_, shade
from paw_seat import begin, grain, lay, on, paint
from tudor import tone
from vista import clip, hx, lerp

W, H = 640, 360
HOME = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/PixelArt/Tales')
TABLE = '2a1420 4c2a2a 7a4a34 a46c44 c48e5c e0b47c f4d8a4'.split()
SHEET = '7a5444 b88a54 d8b078 eccc94 f8e2b4 fdeecb fff6de'.split()              # the paper of the journal
WRAP = '6a4438 98704c c09a6c dcbc8c f0d8ac fcecc8'.split(); CRUST = '5a2a1c 8c4a24 c07a38 e0a456 f4c87c fce8b0'.split()
INK, OLD, COAL = '5a4048', '8c6a58', '2c2430'
MAP = (320, 176, 262, 218, -3.0)                                                # middle, size and turn of the map on the table
HOLE = (28, -14)                                                                # the deep place in the road, counted from the middle of the map
CS, SN = math.cos(math.radians(MAP[4])), math.sin(math.radians(MAP[4]))


def on_map(x, y): u, q = x - MAP[0], y - MAP[1]; return u * CS + q * SN, q * CS - u * SN
def off_map(u, q): return MAP[0] + u * CS - q * SN, MAP[1] + u * SN + q * CS


def wood(x, y):
    """Broad boards with the grain running across the picture, worn pale where plates have stood."""
    k = int((y + 20) // 76); e = (y + 20) % 76; u = x + H_(k, 2, 5) * 400
    if e < 2: return TABLE, .4 + noise(x / 9, y, 2) * .6
    t = 3.5 + grain(u * .8, y * 1.3, 1, 31 + k) * 1.05 + (H_(k, 7, 3) - .5) * .7 + (.8 if e < 4 else -.8 if e > 73 else 0)
    for i in range(3):                                                          # a knot, and the lines that go round it
        a, w = H_(k, i, 8) * 1100 - 100, 14 + 66 * H_(k, i, 9); d = math.hypot((u - a) / 2.4, y + 20 - k * 76 - w)
        if d < 13: t += (.9 * math.sin(d * 1.9 + noise(u / 6, y / 6, 4) * 2) - .5) * (1 - d / 13)
    return TABLE, t


def table():
    begin(seed=4); paint(wood, 0, 0, W, H); dice = random.Random(8)
    for _ in range(16): x, y, w = dice.randint(10, 600), dice.randint(20, 330), dice.randint(6, 26); l([(x, y), (x + w, y + dice.randint(-3, 3))], TABLE[1]); l([(x + 1, y + 1), (x + w - 1, y + 1 + dice.randint(-2, 2))], TABLE[4])
    for _ in range(150): x, y = dice.randint(0, 639), dice.randint(20, 330); b(x, y, dice.choice((1, 1, 2)), 1, dice.choice(('f8ecd4', 'e8d0a8')))                             # flour is never quite gone from here
    # the light of a window lies over it, with the cross of the frame in it
    def f(x, y):
        s = x + (y - 180) * .52; k = 0
        for a, z in ((96, 262), (284, 450)): k = max(k, clip(min(s - a, z - s) / 5))
        v = y + (x - 320) * .10; k *= clip(min(v - 34, 318 - v) / 5) * (0 if abs(v - 172) < 7 else 1); k *= .82 + .18 * noise(x / 40, y / 30, 5)
        d = 1 - .30 * clip((math.hypot((x - 320) / 380, (y - 180) / 230) - .55) * 1.6); k = round(k * 5 + (noise(x / 3, y / 3, 7) - .5) * .8) / 5
        return .74 * d + .30 * k, .71 * d + .26 * k, .84 * d + .06 * k
    shade(f); return kit.im


# ---- the map ----------------------------------------------------------------------------------------------------------------------------------
ROAD = [(-122, 74), (-96, 66), (-72, 50), (-52, 40), (-30, 34), (-10, 20), (6, 2), (28, -14), (46, -34), (52, -56), (70, -72), (88, -78)]


def run(pts, step=1.0):
    """Points along a soft line through these."""
    out = []; P = [pts[0]] + list(pts) + [pts[-1]]
    for i in range(1, len(P) - 2):
        p, a, z, n = P[i - 1:i + 3]; m = max(1, int(math.dist(a, z) / step))
        for j in range(m): t = j / m; out.append(tuple(.5 * (2 * a[k] + (z[k] - p[k]) * t + (2 * p[k] - 5 * a[k] + 4 * z[k] - n[k]) * t * t + (3 * a[k] - p[k] - 3 * z[k] + n[k]) * t ** 3) for k in (0, 1)))
    return out + [pts[-1]]


def chart():
    """The carter's map, drawn with a pen long ago and unfolded so often that it has a cross in it."""
    begin(seed=5); im = kit.im; w, h = MAP[2] / 2, MAP[3] / 2; px = im.load()
    lake = lambda u, q: 1 - math.hypot((u + 74 + 10 * math.sin(q / 17)) / (44 + 7 * math.sin(u / 11)), (q + 46) / (32 + 5 * math.sin(u / 13 + 1)))
    river = run([(-40, -28), (-20, -16), (-8, 10), (4, 34), (30, 58), (38, 112)]); road = run(ROAD)
    near = lambda pts, u, q: min(((u - a) ** 2 + (q - e) ** 2, i) for i, (a, e) in enumerate(pts) if abs(u - a) < 9 and abs(q - e) < 9) if any(abs(u - a) < 9 and abs(q - e) < 9 for a, e in pts) else (99, 0)
    for y in range(40, 320):
        for x in range(160, 480):
            u, q = on_map(x, y); d = min(w - abs(u) + (noise(3, q / 5, 9) - .5) * 4.4, h - abs(q) + (noise(u / 5, 7, 9) - .5) * 4.4)
            if d < 0: continue
            g = noise(u / 3.1, q / 2.3, 9) * .5 + noise(u / 36, q / 28, 13) * .5; t = 4.7 + (g - .5) * 2.2 - (2.8 if d < 1 else 1.5 if d < 3 else .6 if d < 9 else 0)
            for c_ in (abs(u + 4), abs(q - 3)): t += -1.5 if c_ < .7 else .6 if c_ < 2 else 0                      # where it has been folded
            t += (.42 if (u + 4) * (q - 3) > 0 else 0); stain = math.hypot(u - 88, (q - 66) * 1.05)
            if 22 < stain < 26: t -= .7 * noise(u / 6, q / 6, 3)
            c = tone(SHEET, t)[:3]; k = lake(u, q)
            if k > 0:
                c = lerp(c, hx('8cb4c4'), .55 if k > .05 else .1)
                if k < .05: c = hx(INK)
                elif abs((q + noise(u / 9, 3, 5) * 5) % 9 - 4) < .8 and noise(u / 7, q // 9, 6) > .48 and k > .16: c = lerp(c, hx('4a7490'), .75)
            r = near(river, u, q)[0]
            if r < 6.4 and k <= .05: c = lerp(c, hx('8cb4c4'), .6) if r < 2.6 else hx(OLD) if noise(u / 3, q / 3, 2) > .3 else c
            r, i = near(road, u, q)
            if r < 9.4: c = lerp(c, hx('fff6de'), .6) if r < 4.4 else hx(INK) if noise(u / 5, q / 5, 12) > .28 else c
            px[x, y] = tuple(int(e) for e in c) + (255,)
    kit.d = ImageDraw.Draw(im); at = lambda u, q: tuple(round(e) for e in off_map(u, q)); dice = random.Random(3)
    def hill(u, q, r):
        x, y = at(u, q); l([(x - r, y), (x - r * .55, y - r * .7), (x, y - r), (x + r * .6, y - r * .62), (x + r, y)], INK); [l([(x + r * .1 + i * 3, y - r * .82 + i * 2.2), (x + r * .1 + i * 3 + 3, y - r * .3 + i * 2)], OLD) for i in range(max(2, int(r / 4)))]
    for u, q, r in ((92, -34, 11), (108, -22, 9), (76, -26, 8), (102, 4, 8), (-104, 14, 8), (-90, 22, 6)): hill(u, q, r)
    def tree(u, q):
        x, y = at(u, q); poly([(x - 3, y), (x, y - 8), (x + 3, y)], '9cae7c'); l([(x - 3, y), (x, y - 8), (x + 3, y), (x - 3, y)], INK); b(x, y + 1, 1, 2, INK)
    for u, q in sorted(((-2, -70), (8, -76), (18, -68), (4, -60), (24, -80), (-14, -78), (14, 72), (24, 80), (66, 40), (76, 48), (58, 50), (84, 38), (70, 60), (-60, 76), (-50, 84), (-26, 74)), key=lambda e: e[1]): tree(u, q)
    def house(u, q, k=1.0, roof='c07060'):
        x, y = at(u, q); w_ = round(4 * k); b(x - w_, y - round(5 * k), w_ * 2, round(6 * k), 'fff0cc'); poly([(x - w_ - 2, y - round(5 * k)), (x, y - round(10 * k)), (x + w_ + 2, y - round(5 * k))], roof); l([(x - w_ - 2, y - round(5 * k)), (x, y - round(10 * k)), (x + w_ + 2, y - round(5 * k))], INK)
        l([(x - w_, y - round(5 * k)), (x - w_, y + 1), (x + w_, y + 1), (x + w_, y - round(5 * k))], INK); b(x - 1, y - 2, 2, 3, INK)
    for q in ((-34, -74, .9), (-22, -80, .9), (-28, -62, 1.0), (92, -84, 1.5, 'd09858')): house(*q)                         # the town, and home at the end of the road
    x, y = at(104, -84); l([(x, y), (x, y - 9)], INK); o(x, y - 11, 4, 4, INK); o(x, y - 11, 3, 3, '9cae7c')
    x, y = at(*HOLE); o(x, y, 5, 3.4, INK); o(x, y + .6, 3.6, 2.2, OLD); [b(x + i, y - 5 + j, 1, 2, INK) for i, j in ((-5, 0), (5, 1), (0, -2))]       # the deep place in the road
    # the rose of the winds, without a letter
    x, y = at(-98, 92); [poly([(x, y), (x + a * 4, y + e * 4), (x + a * 13 if e == 0 else x, y + e * 13 if a == 0 else y)], INK if a + e > 0 else OLD) for a, e in ((0, -1), (1, 0), (0, 1), (-1, 0))]; o(x, y, 2, 2, 'fff6de')
    return kit.im


def coal(r, wide, dark, seed, wob, gap):
    """A ring drawn with a piece of charcoal, as a mask: (dot, how far along the round it lies)."""
    out = []; cx, cy = off_map(*HOLE)
    for y in range(int(cy - r - 9), int(cy + r + 10)):
        for x in range(int(cx - r - 9), int(cx + r + 10)):
            a = math.atan2(y - cy, x - cx); e = (a + math.pi * .62) % (2 * math.pi) / (2 * math.pi); R = r + wob * math.sin(a * 2 + seed) + wob * .6 * math.sin(a * 3 + seed * 2) + (e - .5) * gap; d = abs(math.hypot(x - cx, (y - cy) * 1.06) - R)
            for turn in (0, 1):                                                 # the end runs a little over the beginning
                k = clip(1.15 - d / wide) * dark * (.62 + .62 * noise(x / 1.7, y / 1.7, seed)); k *= .72 + .5 * noise(a * 5, r, seed + 3)
            if k > .16 and noise(x * 1.3, y * 1.3, seed + 9) < .55 + k * .6: out.append((x, y, e, k))
    return out


def rings(n, part=1.0):
    """The marks alone. n = 1: what the child has drawn, thin and careful; n = 2: what stood round it in the morning."""
    begin(seed=6); px = kit.im.load()
    for x, y, e, k in coal(17, 1.7, .74, 5, .8, 1.6) if n == 1 else coal(29, 3.1, 1.12, 11, 1.4, 3.2):
        if e <= part: px[x, y] = hx(COAL) + (int(clip(round(k * 5) / 5, 0, .94) * 255),)
    return kit.im


# ---- bread and paper ---------------------------------------------------------------------------------------------------------------------------
def parcel(seed):
    """A loaf in its paper, from above: the crust looks out at one end, the sheet is folded under at the other, and a string holds it together."""
    clay.SCALE = 2; c = Clay(68, 92); lin = lambda x, y: (noise(x / 8, y / 12, seed) - .5) * .8 + (noise(x * .9, y * 1.1, seed + 3) - .5) * .24
    slash = lambda x, y: min(abs((y - e) + (x - 34) * .42 - 1.6 * math.sin((x - 20) * .16)) for e in (13, 24, 35)); bake = lambda x, y: (noise(x / 2.6, y / 2.2, seed + 7) - .5) * 1.0 + (1.5 if slash(x, y) < 1.4 else -.9 if slash(x, y) < 2.6 else 0)
    q = c.lump(z=-2, tex=bake, soft=3); q.limb(CRUST, (34, 18, 14.6), (34, 28, 17.6), (34, 44, 19))
    q = c.lump(z=0, tex=lin, soft=3); q.limb(WRAP, (34, 43, 20.4), (34, 54, 21.4), (34, 66, 20.6), (34, 72, 18.4))                                  # the paper round the loaf
    for i, (x, y, r) in enumerate(((16.5, 30, 4.4), (22, 32.6, 4.2), (28.5, 33.6, 4.0), (35.5, 33.8, 4.0), (42, 32.8, 4.2), (48, 31, 4.2), (52.4, 28.6, 3.8))):                           # its edge, turned over in soft folds
        s = c.lump(z=3 + (i % 2) * 1.6, tex=lin); s.limb(WRAP, (x, y, r), (34 + (x - 34) * 1.02, y + 13, r * .9))
    e = c.lump(z=5, tex=lin); e.slab(WRAP, [(16, 76), (34, 63), (52, 76), (48, 86), (34, 88.6), (20, 86)], rise=2.6)                                        # the end that was folded over
    f = c.lump(z=9, tex=lin); f.slab(WRAP, [(17, 77), (31, 70), (37, 88), (20, 86.6)], rise=1.6)
    c.fire(); im = kit.im; px = im.load(); d = ImageDraw.Draw(im); RED_ = [hx(q) + (255,) for q in ('7a3a34', 'a84a40', 'd06a54', 'f09a7c')]
    def dot(x, y, k): 0 <= x < im.width and 0 <= y < im.height and px[x, y][3] and im.putpixel((int(x), int(y)), RED_[k] if k >= 0 else tuple(int(e * .66) for e in px[x, y][:3]) + (255,))
    for x in range(im.width):                                                   # once across, once along as far as the paper goes
        y = 108 + 7 * math.sin(clip((x - 24) / 88) * math.pi); [dot(x, int(y) + i, (1, 2 + (x // 2 % 3 == 0), 0, -1, -1)[i]) for i in range(5)]
    for y in range(66, 180): x = 68 + 1.5 * math.sin(y / 17); [dot(int(x) + i, y, (1, 2 + (y // 2 % 3 == 0), 0, -1)[i]) for i in range(4)]
    for s in (-1, 1):                                                           # a bow
        loop = [(68, 113), (68 + s * 9, 103), (68 + s * 19, 103), (68 + s * 21, 110), (68 + s * 12, 115), (68, 114)]; end = [(68, 114), (68 + s * 8, 124), (68 + s * 10, 134)]
        d.line([(x + 2, y + 3) for x, y in loop], fill=hx('9a744e') + (255,), width=4); d.line(loop, fill=RED_[0], width=5); d.line(loop, fill=RED_[2], width=3); d.line([(x, y - 1) for x, y in loop[1:4]], fill=RED_[3], width=1); d.line(end, fill=RED_[0], width=4); d.line(end, fill=RED_[2], width=2)
    d.ellipse([63, 108, 74, 118], fill=RED_[2], outline=RED_[0]); d.line([(66, 111), (69, 110)], fill=RED_[3], width=1)
    clay.SCALE = 1; kit.outline('4a2428'); return kit.im


def turned(im, a): return im.rotate(a, Image.NEAREST, expand=True)


def trimmed(im): return im.crop(im.getbbox())


def paper(n):
    """The sheet the second loaf was wrapped in, as it lies in front of one: open, folded once, and folded once more to go into a pocket. A line of quick
    writing can be seen on it as long as it is open, but nobody can read it from here."""
    begin(200, 150, 7); im = kit.im; px = im.load(); w, h = ((86, 58), (86, 30), (44, 30))[n]; cx, cy = 100, (75, 103, 103)[n]; cx += (0, 0, 42)[n]
    for y in range(150):
        for x in range(200):
            u, q = x - cx, y - cy; e = (noise(3, y / 5, 21) - .5) * 3, (noise(x / 5, 7, 21) - .5) * 3; d = min(w - abs(u) + e[0], h - abs(q) + e[1])
            if d < 0: continue
            g = noise(x / 3.1, y / 2.3, 4) * .5 + noise(x / 24, y / 17, 8) * .5; t = 3.9 + (g - .5) * 2.0 - (2.4 if d < 1 else .9 if d < 3 else 0)
            for k, a in ((u + 30, .5), (u - 34, .4), (q + 2, .6), (u * .7 + q - 8, .45)): t += -.9 * a if abs(k) < .7 else .8 * a if abs(k - 1.6) < 1 else 0        # the creases of the loaf
            if n: t -= .8 * clip((q + h) / 4) * 0; t += .5 if q < -h + 5 else 0
            px[x, y] = tone(WRAP, t)[:3] + (255,)
            if n == 0:
                for row, a, z in ((-26, -66, 58), (-10, -66, 30)):
                    i = u - a; tall = .8 + 3.2 * noise(i / 3.3, row, 16) ** 2; wave = tall * math.sin(i * (.95 + .2 * noise(i / 9, row, 5)) + row) + 1.6 * (noise(i / 2.4, row, 6) - .5)
                    if 0 <= i <= z - a and noise(i / 10, row, 3) > .30 and abs(q - row - wave) < .85: px[x, y] = hx(COAL) + (255,)
    for x in range(cx - w, cx + w) if n else ():                                # the fold is a soft edge without any tear in it
        for i, k in ((0, 2.0), (1, 5.4), (2, 5.0)): px[x, cy - h + 1 + i] = tone(WRAP, k + noise(x / 4, 2, 2) - .4)[:3] + (255,)
    for y in range(cy - h + 2, cy + h - 1) if n == 2 else ():
        for i, k in ((0, 2.0), (1, 5.4)): px[cx - w + 1 + i, y] = tone(WRAP, k)[:3] + (255,)
    kit.d = ImageDraw.Draw(im); return kit.im


def stick():
    """A piece of charcoal, used for something once and kept."""
    begin(60, 26, 8); px = kit.im.load()
    for y in range(26):
        for x in range(60):
            u, q = x - 30, y - 13 + (x - 30) * .16; r = 4.2 + 1.2 * noise(x / 6, 3, 5) - (2.4 * clip((abs(u) - 20) / 7))
            if abs(u) < 26 and abs(q) < r: px[x, y] = hx(('15111b', '241e2c', '3a3444', '5a5468', '8a8498')[int(clip(2.3 - q / r * 1.7 + (noise(x / 2, y / 2, 3) - .5) * 1.6, 0, 4))]) + (255,)
    return kit.im


def wagon(child, n):
    """The wagon of long ago as a child draws it on a map: ink on paper, and two on the bench. Who sits in front is the one who drives."""
    begin(54, 32, 9); g = 27; b(9, 13, 24, 10, 'fff0cc'); l([(9, 13), (9, 23), (33, 23), (33, 13)], INK); b(12, 15, 9, 4, 'a8c8c8'); l([(12, 15), (21, 15), (21, 19), (12, 19), (12, 15)], INK); b(25, 16, 5, 7, 'd8a070'); l([(25, 23), (25, 16), (30, 16), (30, 23)], INK)
    poly([(6, 13), (11, 7), (31, 7), (36, 13)], 'c07060'); l([(6, 13), (11, 7), (31, 7), (36, 13), (6, 13)], INK); [l([(13 + i * 5, 8), (11 + i * 5, 12)], '9a4c48') for i in range(4)]; b(26, 2, 3, 5, 'e8d8b8'); l([(26, 7), (26, 2), (28, 2), (28, 7)], INK)
    l([(33, 20), (41, 20)], INK)                                                 # the bench, and the shaft to the horse
    def sits(x, big):
        y = 19; h = 7 if big else 5; b(x - 1, y - h, 3, h, '5c8c78' if big else 'c05848'); b(x - 1, y - h - 3, 3, 3, 'fbd8b4'); l([(x - 2, y - h), (x - 2, y), (x + 2, y), (x + 2, y - h)], INK)
        if big: b(x - 3, y - h - 3, 7, 1, INK); b(x - 1, y - h - 5, 3, 2, 'e0b858')
        else: b(x - 1, y - h - 4, 3, 1, '4a7490'); b(x + 2, y - h - 3, 1, 1, INK)
    for x, big in ((36, not child), (40, child))[::-1] if not child else ((36, True), (40, False)): sits(x, big)
    kit.outline(INK)
    for x in (14, 28):
        o(x, g - 4, 4, 4, INK); o(x, g - 4, 3, 3, 'f8e2b4'); b(x, g - 4, 1, 1, INK); [b(round(x + 2 * math.cos(a + n * .8)), round(g - 4 + 2 * math.sin(a + n * .8)), 1, 1, OLD) for a in (0, 1.57, 3.14, 4.71)]
    # the horse
    b(44, 16, 7, 4, 'c08858'); poly([(49, 16), (51, 10), (53, 11), (52, 17)], 'c08858'); l([(43, 17), (44, 16), (49, 16), (51, 10), (53, 12), (52, 14)], INK); l([(44, 20), (50, 20)], INK); b(42, 17, 1, 4, INK)
    for x, k in ((44, n % 2), (46, 1 - n % 2), (49, n % 2), (51, 1 - n % 2)): l([(x, 20), (x - (1 if k else 0), g - 1)], INK)
    l([(41, 15), (50, 14)], OLD); return kit.im


def whole():
    """Everything that lies on the table when the page begins."""
    im = table().convert('RGBA'); lay(im, chart(), sx=5, sy=6, a=110); lay(im, trimmed(turned(parcel(3), 12)), 34, 72, 9, 11, 120)
    lay(im, trimmed(turned(parcel(8), -9)), 462, 94, 9, 11, 120); lay(im, stick(), 404, 282, 3, 4, 110); return im.convert('RGB')


def shadowed(im, x=4, y=5): big = Image.new('RGBA', (im.width + 8, im.height + 8)); return lay(big, im, 0, 0, x, y, 110)
def ring_box(im): x, y = off_map(*HOLE); return im.crop((int(x) - 40, int(y) - 40, int(x) + 40, int(y) + 40))


ALL = {'seatTable': whole} | {f'seatRing{i}': (lambda i: lambda: ring_box(rings(1, (i + 1) / 6)))(i) for i in range(6)} | {'seatRound': lambda: ring_box(rings(2))}
ALL |= {f'seatWrap{i}': (lambda i: lambda: shadowed(paper(i)))(i) for i in range(3)} | {f'seatInk{c * 4 + i}': (lambda c, i: lambda: wagon(c == 1, i))(c, i) for c in (0, 1) for i in range(4)}


def look(n=2):
    """The page at one moment: 0 the table, 1 the first ring, 2 both, 3 to 5 the paper, 6 and 7 the wagon on its way."""
    im = whole().convert('RGBA')
    if 0 < n < 6: lay(im, rings(1))
    if 1 < n < 6: lay(im, rings(2))
    if 2 < n < 6: lay(im, shadowed(paper(n - 3)), 220, 176)
    if n > 5: x, y = off_map(*((-52, 40), HOLE)[n - 6]); lay(im, wagon(n == 7, 1).rotate(0 if n == 6 else -14, Image.NEAREST), x - 27, y - 27)
    return im.convert('RGB')


LOOKS = {f'look{i}': (lambda i: lambda: look(i))(i) for i in range(8)}


def one(name): return (ALL | LOOKS)[name]()


def pictures(names):
    with ProcessPoolExecutor(3) as pool: return dict(zip(names, pool.map(one, names)))


if __name__ == '__main__':
    if sys.argv[1] == 'pack': [im.save(os.path.join(HOME, n + '.png')) for n, im in pictures(sys.argv[2:] or list(ALL)).items()]
    else:
        pics = pictures(sys.argv[3:] or list(LOOKS)); wide = max(p.width for p in pics.values()); sheet = Image.new('RGB', (wide, sum(p.height + 6 for p in pics.values())), (24, 20, 30)); y = 0
        for p in pics.values(): p = p.convert('RGBA'); sheet.paste(p, (0, y), p); y += p.height + 6
        sheet.save(sys.argv[2])
