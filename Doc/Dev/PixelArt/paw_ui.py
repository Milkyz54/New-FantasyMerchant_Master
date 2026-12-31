"""The windows of Pawprint Harbor: a small temple for cats. A frame of gold with a woven Greek border and icing, ears, two paws and a tail, marble columns
with a golden cat on each, somebody with a crown who looks at the title, which is a fish, and buttons that are small cats made of macaron. Packed into PawUi.png; Pawprint/PawSkin lays the corners as they are and repeats the edges and the middle. Two screen pixels a dot, like Ui.png.
PawUi.txt: name x y width height and the border that is not repeated, at the sides and above and below. Run from this folder:  python3 paw_ui.py [look OUT.png]
"""
import math, os, random, sys
from PIL import Image
import kit, paw_cats as cats
from kit import b, l, mix, o, poly

LINE, BISCUIT, ICING = '4a2430', '8a4e2c b87440 d8985a eab878 f8d8a0 fff0cc'.split(), 'c4688c e08cac f6b0c8 fcd0de fff0f4'.split()
FACE, PRINT, SPRINKLES = 'fff8ee', 'fbeadd', ('78c4e8', 'f8d468', '9ad48c', 'c49ae8')
kinds, order = {}, []


def hx(c): return tuple(int(c[i:i + 2], 16) for i in (0, 2, 4)) + (255,)
def start(name, w, h, edge=0, tall=None): kit.begin(w, h); random.seed(name); order.append(name); kinds[name] = (kit.im, edge, edge if tall is None else tall)
def mark(x, y, s=1.0):
    """How far this dot belongs to a print: pad and four toes."""
    if (x / (4.4 * s)) ** 2 + ((y - 2.2 * s) / (3.4 * s)) ** 2 < 1: return True
    return any(((x - a * s) / (1.7 * s)) ** 2 + ((y - e * s) / (2.1 * s)) ** 2 < 1 for a, e in ((-5, -1.4), (-1.9, -4.4), (1.9, -4.4), (5, -1.4)))
def paw(cx, cy, s, c, edge=None):
    px = kit.im.load(); W, H = kit.im.size
    for y in range(int(cy - 9 * s), int(cy + 9 * s)):
        for x in range(int(cx - 9 * s), int(cx + 9 * s)):
            if not (0 <= x < W and 0 <= y < H): continue
            if mark(x - cx, y - cy, s): px[x, y] = hx(c)
            elif edge and any(mark(x + i - cx, y + j - cy, s) for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))): px[x, y] = hx(edge)


def rim(x, y, w, h, R):
    """How deep a dot lies in a round rectangle, and how far along its edge."""
    i, j = min(x, w - 1 - x), min(y, h - 1 - y)
    if i < R and j < R: return R - math.hypot(R - i - .5, R - j - .5), (i - j) * .8
    return (j + .5, x) if j < i else (i + .5, y)


GOLD = '6a3a10 9a6418 cc9430 f0c04c fce48c fffbe0'.split(); MARBLE = '8a7898 b4a4bc d8ccd8 f0e8ec fffafa ffffff'.split(); SEA = '1e4a78 2e6ca4 4c94c8 7cbce4 b8e0f8 f0fbff'.split(); LEAVES = '24503a 3a7a48 5ca858 90d070 cdf09c'.split()
KEY = ('########', '#.......', '#.#####.', '#.#...#.', '#.#.#.#.', '#.#.###.', '#.#.....', '#.######')           # one turn of the meander, eight by eight


def tone(ramp, t): return ramp[max(0, min(len(ramp) - 1, int(t)))]


def window():
    n, m = 144, 40; start('window', n, n, m); px = kit.im.load(); dice = random.Random(4)
    for y in range(n):
        for x in range(n):
            d, a = rim(x, y, n, n, 16)
            if d < 0: continue
            i, j = min(x, n - 1 - x), min(y, n - 1 - y); corner = i < 26 and j < 26; k = (a - m) % 16; lit = x + y < n; wave = 16.4 + (.8 if corner else 1.7 * math.cos((k - 8) / 8 * math.pi))
            if d < 1.2: c = LINE
            elif d < 3.4: c = tone(GOLD, 4.6 - d * .3 if lit else 3.2 - d * .3)
            elif d < 4.2: c = GOLD[0]
            elif d < 12.2:                                                                                       # the woven border, sea on cream
                u, v = int(a - m) % 8, int(d - 4.2); on = KEY[min(7, v)][u] == '#' if not corner else False; c = tone(SEA, 2.4 + (.7 if lit else -.3)) if on else 'fff6e2'
            elif d < 13.0: c = GOLD[0]
            elif d < 14.4: c = tone(GOLD, 4.4 if lit else 3)
            elif d < wave: c = ICING[4 if d < 15.4 and lit else 3 if d < 16.4 else 2]
            elif d < wave + 1.1: c = ICING[0] if not lit else ICING[1]
            elif d < wave + 2.3: c = 'f0d8d0'
            else: c = PRINT if mark((x - m) % 64 - (16 if (y - m) % 64 < 32 else 48), (y - m) % 32 - 16, 1.0) else 'fdf3e2' if (x * 7 + y * 13) % 61 == 0 else FACE
            px[x, y] = hx(c)
    for sx in (0, 1):                                                                                             # a rosette with a paw in every corner
        for sy in (0, 1):
            X, Y = (14, n - 15)[sx], (14, n - 15)[sy]; o(X, Y, 12.6, 12.6, LINE); o(X, Y, 11.4, 11.4, GOLD[2]); o(X - .6, Y - .6, 10.4, 10.4, GOLD[4]); o(X, Y, 8.8, 8.8, GOLD[1]); o(X, Y, 8, 8, ICING[2]); o(X - 1, Y - 1, 6, 6, ICING[3]); paw(X, Y + .5, .95, 'fff8ee', ICING[0])
            for q in range(8): e = q * math.tau / 8 + .39; b(round(X + math.cos(e) * 10), round(Y + math.sin(e) * 10), 1, 1, 'ffffff')
    for a in range(m, n - m, 16):                                                                                 # pearls where the icing hangs low
        for x, y in ((a + 8, 16), (a + 8, n - 18), (16, a + 8), (n - 18, a + 8)): b(x - 1, y - 1, 3, 3, ICING[0]); b(x - 1, y - 1, 2, 2, 'ffffff'); b(x, y, 1, 1, 'fbe6f0')


def column():
    """Marble with a ribbon of icing round it. It stands beside the window, and a tail or two has rolled itself up for a capital."""
    W, H, top, low = 46, 112, 46, 34; start('column', W, H, 23, top); kinds['column'] = (kit.im, 23, top); px = kit.im.load(); m = (W - 1) / 2
    for y in range(30, H - 24):
        for x in range(9, W - 9):
            u = (x - m) / 13.6
            if abs(u) > 1: continue
            t = 4.4 - (u + .35) ** 2 * 2.1 - (.5 if math.sin(u * 15) < -.4 else 0); band = ((y - top) + round(u * 9)) % 32; ribbon = band < 9
            px[x, y] = hx(LINE if abs(u) > .95 else tone(ICING, t) if ribbon and 0 < band < 8 else tone(GOLD, t) if ribbon else tone(MARBLE, t))
    def block(x, y, w, h, ramp, t): b(x, y, w, h, LINE); b(x + 1, y + 1, w - 2, h - 2, tone(ramp, t)); b(x + 1, y + 1, w - 2, 1, tone(ramp, t + 1.2)); b(x + 1, y + h - 2, w - 2, 1, tone(ramp, t - 1.2))
    block(8, 28, W - 16, 6, GOLD, 3); block(3, 0, W - 6, 6, GOLD, 3); block(5, 5, W - 10, 5, MARBLE, 3.4); b(8, 10, W - 16, 18, LINE); b(9, 10, W - 18, 17, MARBLE[3]); paw(m, 18, 1.05, GOLD[2], GOLD[0])
    for s in (-1, 1):                                                                                             # the rolled tails
        X, Y = m + s * 14, 17
        for y in range(5, 30):
            for x in range(0, W):
                r = math.hypot(x - X, y - Y); a = math.atan2(y - Y, (x - X) * s)
                if r > 8.6: continue
                roll = (r - a * 8.6 / math.tau / 2.2) % 4.0; px[x, y] = hx(LINE if r > 7.6 else GOLD[1] if roll < 1.1 else tone(GOLD, 4.2 - (x - X + y - Y) * .12))
        o(X, Y, 1.6, 1.6, 'fffbe0')
    block(7, H - 34, W - 14, 6, GOLD, 3); block(5, H - 29, W - 10, 8, MARBLE, 3.4); block(3, H - 22, W - 6, 7, ICING, 3); block(1, H - 16, W - 2, 16, MARBLE, 3.4)
    for x in range(3, W - 4, 8):
        for v in range(8):
            for u in range(8):
                if KEY[v][u] == '#' and x + u < W - 3: px[x + u, H - 12 + v] = hx(SEA[2])


def guard(name, s):
    """A cat of gold on top of every column."""
    look_ = cats.Look('gilt', 'gilt', 'shut', stone=True, wears=('laurel', 'jewel')); look_.coat = look_.belly = look_.feet = ['8a5a14', 'b8801e', 'dca83a', 'f4cc60', 'fce6a0', 'fffbe4']; im = cats.sit(look_, 0, zoom=1.3).convert('RGBA')
    if s < 0: im = im.transpose(Image.FLIP_LEFT_RIGHT)
    box = im.getbbox(); start(name, 50, 50); kit.im.alpha_composite(im.crop(box), (25 - (box[2] - box[0]) // 2, 50 - (box[3] - box[1])))


def crest():
    """Above the title, in a shell of icing, somebody with a crown looks over the edge, because the title is a fish."""
    W, H = 140, 58; start('crest', W, H); m = (W - 1) / 2; g = H + 3; px = kit.im.load(); n = 11
    for y in range(H):
        for x in range(W):                                                                                        # the shell: eleven ribs with a gold line between them and round them
            r, a = math.hypot(x - m, (g - y) * 1.04), math.atan2(g - y, x - m) / math.pi * n; f = a % 1; R = 55 + 4.6 * math.sin(f * math.pi); k = int(a)
            if r > R or a <= 0 or a >= n: continue
            if r > R - 1.3: c = LINE
            elif r > R - 3.6: c = tone(GOLD, 4.4 if x < m else 3.2)
            elif r > R - 4.6: c = GOLD[1]
            elif min(f, 1 - f) * r * math.pi / n < 1.1: c = GOLD[3] if r > 30 else GOLD[1]
            else: c = tone(ICING if k % 2 else ('d8ccd8', 'f0e4ec', 'fff6fa', 'ffffff', 'ffffff'), 1.0 + (r - 26) * .07 + (1 - abs(f - .42) * 2) * 1.2)
            px[x, y] = hx(c)
    for s in (-1, 1):                                                                                             # laurel at its foot
        for i in range(8):
            x, y = m + s * (24 + i * 5.6), g - 7 - 17 * math.sin(i / 7 * 1.9)
            for q in (-1, 1): o(x, y + q * 2.6, 4.6, 2.9, LINE); o(x, y + q * 2.6, 3.6, 2.0, LEAVES[3 if q < 0 else 2]); b(round(x - 1), round(y + q * 2.6), 2, 1, LEAVES[4 if q < 0 else 3])
            if i % 3 == 1: o(x, y, 2.8, 2.8, LINE); o(x, y, 1.9, 1.9, 'ec5c74'); b(round(x - 1), round(y - 1), 1, 1, 'ffd0dc')
    own = (kit.im, kit.d); q = cats.Cat(cats.Look('white', 'white', 'open'), 1.6); q.head(cats.MX, 24); q.feet((cats.MX - 5, 32), (cats.MX + 6, 32), z=20); im = q.done().convert('RGBA'); kit.im, kit.d = own
    box = im.getbbox(); face = im.crop(box); X, Y = round(m - face.width / 2), H - face.height; kit.im.alpha_composite(face, (X, Y)); y = Y + 7
    poly([(m - 12, y + 3), (m - 14, y - 9), (m - 7, y - 4), (m, y - 13), (m + 7, y - 4), (m + 14, y - 9), (m + 12, y + 3), (m, y + 5)], LINE); poly([(m - 10.6, y + 2), (m - 12, y - 6), (m - 7, y - 2), (m, y - 10.4), (m + 7, y - 2), (m + 12, y - 6), (m + 10.6, y + 2), (m, y + 3.6)], GOLD[3]); l([(m - 10, y + 1), (m, y + 2.6), (m + 10, y + 1)], GOLD[4])
    for q, e, h_ in ((-13, -8, 'fffafa'), (0, -11.6, 'fffafa'), (13, -8, 'fffafa'), (-6, 0, '7cbce4'), (0, 0, 'ec5c74'), (6, 0, '7cbce4')): o(m + q, y + e, 2.2, 2.2, LINE); o(m + q, y + e, 1.4, 1.4, h_)


def medal():
    """At the foot of the window: a coin of the town in a garland."""
    W, H = 120, 34; start('medal', W, H); m = W / 2
    for s in (-1, 1):
        for i in range(10):
            t = i / 9; x, y = m + s * (12 + 43 * t), 14 + 9 * math.sin(t * math.pi) - 6 * t
            for q in (-1, 1): o(x + q * 1.4, y + q * 3.0, 4.0, 2.7, LINE); o(x + q * 1.4, y + q * 3.0, 3.0, 1.8, LEAVES[2 + (q < 0)])
            if i % 3 == 2: o(x, y, 3.6, 3.6, LINE); o(x, y, 2.6, 2.6, ICING[1]); o(x - .6, y - .6, 1.4, 1.4, ICING[3])
        poly([(m + s * 6, 20), (m + s * 15, 33), (m + s * 9, 31), (m + s * 5, 33)], LINE); poly([(m + s * 6, 21), (m + s * 13, 31), (m + s * 9, 29.6), (m + s * 5.6, 31)], SEA[2])
    o(m, 15, 14, 14, LINE); o(m, 15, 12.6, 12.6, GOLD[2]); o(m - .8, 14.2, 11.4, 11.4, GOLD[4]); o(m, 15, 9.8, 9.8, GOLD[1]); o(m, 15, 9, 9, GOLD[3]); paw(m, 15.6, 1.2, 'fffbe0', GOLD[0])


def swag():
    """Pearls and roses along the upper rim."""
    W, H = 92, 26; start('swag', W, H)
    for i in range(24): t = i / 23; x, y = 4 + 84 * t, 6 + 13 * math.sin(t * math.pi); o(x, y, 2.4, 2.4, LINE); o(x, y, 1.5, 1.5, 'fff6fa')
    for t, r in ((0, 4.4), (.5, 5.2), (1, 4.4)):
        x, y = 4.6 + 83 * t, 6 + 13 * math.sin(t * math.pi); [(o(x + q * 5.4, y + 1.6, 3.4, 2.2, LINE), o(x + q * 5.4, y + 1.6, 2.4, 1.3, LEAVES[2])) for q in (-1, 1)]; o(x, y, r, r, LINE); o(x, y, r - 1, r - 1, 'd8587c'); o(x - .6, y - .6, r - 2.2, r - 2.2, 'f48ca4'); o(x - 1, y - 1, 1.1, 1.1, 'ffd0dc')


def ear(name, s):
    """Stands on the upper rim of the window, near its corner: s = 1 on the left, -1 on the right."""
    W, H = 58, 48; start(name, W, H); px = kit.im.load(); X = (lambda x: x) if s > 0 else (lambda x: W - 1 - x); dice = random.Random(3)
    def side(x, y, tip, low, high):
        """Inside of an ear whose tip is at tip and that stands from low to high at the foot."""
        t = (y - tip[1]) / (H - tip[1])
        if t < 0: return -1
        l_, r_ = tip[0] + (low - tip[0]) * t ** .86, tip[0] + (high - tip[0]) * t ** .92; return min(x - l_, r_ - x, (y - tip[1]) * .8 + .3)
    for y in range(H):
        for x in range(W):
            d = side(x, y, (15, 1), 2, 56)
            if d < 0: continue
            e = side(x, y, (17.5, 11), 11, 44)
            if d < 1.3: c = LINE
            elif e > 1: c = ICING[max(0, min(3, int(2.6 - e * .12 + (dice.random() - .5) * .5)))]
            elif e > 0: c = ICING[0]
            else: c = tone(GOLD, 3.7 + (1.0 if d < 2.8 and x < 18 else 0) - x * .022 + (dice.random() - .5) * .5)
            px[X(x), y] = hx(c)
    # a drop of icing over the tip
    for y in range(0, 15):
        for x in range(W):
            d = side(x, y, (15, 1), 2, 56)
            if d >= 1.3 and y < 8 + 3.4 * math.cos((x - 15) * .8): px[X(x), y] = hx(ICING[4 if x < 15 and y > 3 else 3])
            elif d >= 1.3 and y < 9 + 3.4 * math.cos((x - 15) * .8): px[X(x), y] = hx(ICING[1])


def hold():
    """One of the two feet the window stands on."""
    W, H = 44, 27; start('paw', W, H); px = kit.im.load(); c_, r_ = (W - 1) / 2, (H - 1) / 2
    for y in range(H):
        for x in range(W):
            d = 1 - (abs((x - c_) / (c_ + .4)) ** 2.4 + abs((y - r_) / (r_ + .4)) ** 2.4)
            if d >= 0: px[x, y] = hx(LINE if d < .13 else 'ffffff' if y < 7 else 'fff4e4' if y < 15 else 'f8e0d0' if y < 21 else 'e8c0ac')
    for x in (15, 28): b(x, 16, 1, 9, 'b88470'); b(x + 1, 17, 1, 7, 'fff4e4')


def tail():
    """Curls up beside the window."""
    W, H = 62, 104; start('tail', W, H); px = kit.im.load(); way = []
    for i in range(200): t = i / 199; x = 2 + 30 * math.sin(min(1, t * 1.5) * math.pi / 2) + 14 * math.sin(max(0, t - .45) * 5.2); y = 94 - 82 * t ** .92; way.append((x, y, 8.4 - 1.6 * t if t < .92 else 8.4 - 1.6 * t - (t - .92) * 14, t))
    for y in range(H):
        for x in range(W):
            best = min(((math.hypot(x - a, y - e) - r, t, x - a) for a, e, r, t in way), key=lambda q: q[0]); d, t, u = best
            if d > 0: continue
            stripe = int(t * 9.4) % 2; tip = t > .86; c = LINE if d > -1.4 else ('fff0f4' if u < 0 else ICING[3]) if tip else BISCUIT[max(0, min(5, (1 if stripe else 3) + (1 if u < -2 else -1 if u > 4 else 0)))]; px[x, y] = hx(c)


def plate():
    """The title lies on a fish: its head on the left, its tail on the right."""
    n, h, m = 144, 40, 56; start('plate', n, h, m, 14); px = kit.im.load(); mid = (h - 1) / 2; tones = 'fcc4a8 f4a08c e47c78 cc5a6c b04460 943450'.split()
    def half(x):
        if x < 28: return 18.4 * math.sqrt(max(0, 1 - ((28 - x) / 27) ** 2))
        if x < n - m: return 18.4
        if x < n - 22: t = (x - (n - m)) / (m - 22); return 18.4 - 12.4 * t * t * (3 - 2 * t)
        t = (x - (n - 22)) / 21; return 6 + 12.6 * math.sin(min(1, t * 1.15) * math.pi / 2)
    for x in range(n):
        for y in range(h):
            r = abs(y - mid); H_ = half(x); notch = x > n - 9 and r < (x - (n - 9)) * .9
            if r > H_ or notch: continue
            fin = x >= n - 22; edge = r > H_ - 1.4 or x < 2 or (x > n - 10 and r < (x - (n - 9)) * .9 + 1.6) or x > n - 2
            t = (y - mid) / 18.4 * 2.2 + 2.9
            if edge: c = LINE
            elif r > H_ - 3: c = 'f8d078'
            elif fin: c = tones[max(0, min(5, int(t - (.9 if (y * 3 + x) % 9 < 3 else 0))))]
            elif x < 30: c = tones[max(0, min(5, int(t - 1.2)))]
            else:
                s = ((x - m) % 8 - 4 + (4 if y // 5 % 2 else 0)) % 8 - 4; c = tones[max(0, min(5, int(t + .8 + (.7 if (y % 5) > 3 - abs(s) * .5 else 0) * (.45 if m <= x < n - m else 1))))]
            px[x, y] = hx(c)
    l([(31, 4), (35, 12), (36, 20), (35, 28), (31, 36)], tones[5], 2)            # gill, eye and a small smile
    o(17, 15, 5.4, 5.4, LINE); o(17, 15, 4.2, 4.2, 'fffaf0'); o(18, 15.4, 2.6, 2.8, '3c1c30'); b(16, 13, 2, 2, 'ffffff'); l([(5, 24), (9, 27), (14, 27)], LINE, 1); o(24, 25, 2.6, 1.8, 'fcc4a8')


def slab(name, line, inner, top, low, prints=None, R=7):
    n, m = 64, 16; start(name, n, n, m); px = kit.im.load()
    for y in range(n):
        for x in range(n):
            d, _ = rim(x, y, n, n, R)
            if d < 0: continue
            px[x, y] = hx(line if d < 1.2 else (top if y < n / 2 else low) if d < 2.4 else prints if prints and mark((x - m) % 32 - 16, (y - m) % 32 - 16, .9) else inner)


def hud():
    """Small boards on the picture of the game: gold, pearls of icing and the evening."""
    n, m = 48, 14; start('hud', n, n, m); px = kit.im.load()
    for y in range(n):
        for x in range(n):
            d, a = rim(x, y, n, n, 8)
            if d < 0: continue
            px[x, y] = hx('1c1230' if d < 1.2 else (GOLD[4] if x + y < n else GOLD[2]) if d < 2.5 else GOLD[1] if d < 3.2 else (ICING[3] if int(a) % 4 < 2 else ICING[1]) if d < 4.6 else '1c1230' if d < 5.4 else '35265c' if d < 6.6 and y < n / 2 else '2a1e4a')


def brow(name, s):
    """A small ear for a board on the picture of the game."""
    W, H = 26, 20; start(name, W, H); X = (lambda x: x) if s > 0 else (lambda x: W - 1 - x)
    poly([(X(0), H - 1), (X(5), 0), (X(8), 0), (X(25), H - 1)], LINE); poly([(X(2), H - 1), (X(6), 2), (X(8), 2), (X(22), H - 1)], GOLD[3]); poly([(X(2), H - 1), (X(6), 2), (X(7), 2), (X(5), H - 1)], GOLD[4]); poly([(X(6), H - 1), (X(8), 7), (X(17), H - 1)], ICING[2]); poly([(X(8), H - 1), (X(9), 10), (X(14), H - 1)], ICING[3])


def corners(name, line, light):
    """A small golden flourish in every corner of a card."""
    im = kinds[name][0]; px = im.load(); n = im.width
    for sx in (0, 1):
        for sy in (0, 1):
            def dot(x, y, c): px[(x, n - 1 - x)[sx], (y, n - 1 - y)[sy]] = hx(c)
            for x, y in ((4, 9), (4, 8), (4, 7), (5, 6), (5, 5), (6, 5), (7, 4), (8, 4), (9, 4), (10, 5), (10, 6), (9, 7), (8, 7), (5, 10), (6, 10), (7, 9), (7, 8)): dot(x, y, line)
            dot(7, 7, light); dot(12, 4, line); dot(4, 12, line)


def night():
    """For talk and for what is said in passing: the evening over the harbor, with a paw in every corner."""
    n, m = 96, 24; start('night', n, n, m); px = kit.im.load()
    for y in range(n):
        for x in range(n):
            d, _ = rim(x, y, n, n, 11)
            if d < 0: continue
            px[x, y] = hx('1c1230' if d < 1.2 else (GOLD[4] if x + y < n else GOLD[2]) if d < 2.4 else GOLD[1] if d < 3.2 else ICING[2] if d < 4.2 else '1c1230' if d < 5 else '35265c' if y < n / 2 and d < 6.4 else '2a1e4a')
    for x, y, c in ((31, 34, 'b8a4e0'), (55, 41, '6a5a9c'), (43, 58, '8a78bc'), (63, 63, 'b8a4e0'), (36, 66, '5a4a88')): b(x, y, 1, 1, c)
    for sx in (0, 1):
        for sy in (0, 1): (o((9, n - 10)[sx], (9, n - 10)[sy], 9, 9, '1c1230'), o((9, n - 10)[sx], (9, n - 10)[sy], 7.8, 7.8, GOLD[3]), o((9, n - 10)[sx], (9, n - 10)[sy], 6.4, 6.4, '4a3a78'), paw((9, n - 10)[sx], (9.6, n - 9.4)[sy], .78, 'ffe8f0'))


def button(name, cols):
    """A small cat of macaron: two ears, a shell, the filling, and the other shell."""
    q = cols.split(); n, h, m, top = 56, 38, 20, 7; start(name, n, h, m, 14); px = kit.im.load()
    for y in range(top, h):
        for x in range(n):
            d, _ = rim(x, y - top, n, h - top, 9)
            if d < 0: continue
            fill = h - 8 <= y < h - 5; wave = y == h - 8 and x % 4 < 2
            c = q[0] if d < 1.2 else 'fff4e0' if fill and not wave else q[1] if y >= h - 5 else q[2] if y == h - 9 else q[5] if y == top + 2 and 10 < x < n - 11 else q[4] if d < 2.6 and y < 18 or y < top + 5 else q[3]
            px[x, y] = hx(c)
    for s in (0, 1):
        X = (lambda x: n - 1 - x) if s else (lambda x: x)
        poly([(X(4), 14), (X(6), 0), (X(8), 0), (X(18), 8), (X(18), 10)], q[0]); poly([(X(6), 12), (X(7), 2), (X(16), 9), (X(14), 11)], q[4]); poly([(X(8), 10), (X(8), 5), (X(13), 9)], 'f8b4c4')
        b(X(7), 11, 9 if not s else 1, 1, q[4]) if not s else b(X(15), 11, 9, 1, q[4])


def bars():
    n, h, m = 28, 18, 8; start('groove', n, h, m); px = kit.im.load()
    for y in range(h):
        for x in range(n):
            d, _ = rim(x, y, n, h, 8)
            if d >= 0: px[x, y] = hx(LINE if d < 1.2 else 'f8d8a0' if d < 2.4 else '3c2448')
    n, h, m = 20, 10, 5; start('fill', n, h, m, 4); px = kit.im.load()
    for y in range(h):
        for x in range(n):
            d, _ = rim(x, y, n, h, 5)
            if d >= 0: px[x, y] = hx(ICING[4 if y < 2 else 3 if y < 4 else 2 if y < 7 else 1])


def everything():
    window(); ear('ear_l', 1); ear('ear_r', -1); hold(); tail(); plate(); night(); bars(); column(); guard('guard_l', 1); guard('guard_r', -1); crest(); medal(); swag()
    slab('card', 'd8a888', 'fffdf8', 'ffffff', 'f4e0d0'); slab('card_on', 'c87830', 'fff2cc', 'fffbe8', 'f4cc80'); slab('well', 'd4bcb0', 'f4e6da', 'e8d4c8', 'fbf2ea'); slab('leaf', 'b89478', 'fdf3dc', 'fffbf0', 'ead8b4', None, 4); corners('card', 'e4b878', 'f4d8a8'); corners('card_on', 'd8902c', 'fce08c'); corners('leaf', 'cc9c5c', 'f0d090')
    slab('slot', LINE, '4a3a78', '6a58a0', 'f6b0c8', None, 9)
    button('green', '1c3424 2c5c38 3c7848 4c9458 88cc80 e4ffd8'); button('red', '44141f 842c44 a03c54 c04c64 f090a0 ffe4e8'); button('wood', '341a14 6c3c24 86502c a06438 dca468 ffecc8'); button('gold', '4a280c 8c5814 a86c1c c48828 f8d068 fff8d8')
    button('blue', '182848 2c5084 3c689c 4c80b8 90c4ec e8f8ff'); button('plum', '2c1844 50307c 684090 8054ac bc98e0 f4e8ff'); button('grey', '544c58 6c6470 7c7480 8c8490 b4acb8 e0dae4')
    hud(); brow('brow_l', 1); brow('brow_r', -1)


def pack():
    W = 512; x = y = tall = 0; at = {}
    for n in sorted(order, key=lambda k: -kinds[k][0].height):
        w, h = kinds[n][0].size
        if x + w + 2 > W: x, y, tall = 0, y + tall + 2, 0
        at[n] = (x, y); x += w + 2; tall = max(tall, h)
    H = 512; print('used', y + tall, 'of', H); assert y + tall <= H; out = Image.new('RGBA', (W, H))
    for n, place in at.items(): out.paste(kinds[n][0], place)
    out.save(os.path.join(kit.OUT, 'PawUi.png'), optimize=True)
    with open(os.path.join(kit.OUT, 'PawUi.txt'), 'w', newline='\n') as f: f.writelines('%s %d %d %d %d %d %d\n' % (n, *at[n], *kinds[n][0].size, *kinds[n][1:]) for n in order)


def laid(on, name, x, y, w, h):
    """The part as the game lays it, for looking at."""
    im, m, t = kinds[name]; W, H = im.size
    def spans(size, whole, edge):
        out = []; i = 0
        while i < size:
            if i < edge: out.append((i, i)); i += 1
            elif i >= size - edge: out.append((i, whole - (size - i))); i += 1
            else: out.append((i, edge + (i - edge) % max(1, whole - 2 * edge))); i += 1
        return out
    for i, u in spans(w, W, m):
        for j, v in spans(h, H, t):
            c = im.getpixel((u, v))
            if c[3]: on.putpixel((x + i, y + j), c)


def look(out):
    im = Image.new('RGBA', (700, 480), (52, 70, 84, 255)); wx, wy, w, h = 90, 90, 500, 270; put = lambda n, x, y: im.alpha_composite(kinds[n][0], (x, y))
    laid(im, 'window', wx, wy, w, h); laid(im, 'column', wx - 40, wy - 2, 46, h + 4); laid(im, 'column', wx + w - 6, wy - 2, 46, h + 4); put('guard_l', wx - 42, wy - 52); put('guard_r', wx + w - 8, wy - 52)
    put('ear_l', wx + 12, wy - 44); put('ear_r', wx + w - 70, wy - 44); put('tail', wx + w - 6, wy + h - 118); put('paw', wx + 50, wy + h - 14); put('paw', wx + w - 94, wy + h - 14); put('medal', wx + w // 2 - 60, wy + h - 18); put('swag', wx + 72, wy - 4); put('swag', wx + w - 164, wy - 4); put('crest', wx + w // 2 - 70, wy - 76)
    laid(im, 'plate', wx + 140, wy - 20, 220, 40); laid(im, 'slot', wx + 26, wy + 34, 64, 64); laid(im, 'card', wx + 100, wy + 34, 130, 40); laid(im, 'card_on', wx + 236, wy + 34, 130, 40); laid(im, 'well', wx + 100, wy + 80, 130, 40); laid(im, 'leaf', wx + 236, wy + 80, 130, 60)
    for i, n in enumerate(('green', 'red', 'wood', 'gold', 'blue', 'plum', 'grey')): laid(im, n, wx + 26 + i % 4 * 88, wy + 146 + i // 4 * 38, 82, 34)
    laid(im, 'night', 2, 410, 260, 60); laid(im, 'groove', 290, 420, 90, 18); laid(im, 'fill', 294, 424, 50, 10); im.resize((1400, 960), 0).convert('RGB').save(out)


if __name__ == '__main__': everything(); look(sys.argv[2]) if sys.argv[1:2] == ['look'] else pack()
