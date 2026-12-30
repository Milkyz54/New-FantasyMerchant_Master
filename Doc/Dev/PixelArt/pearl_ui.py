"""The windows of Pearlmere: frames, buttons and trimmings of shell, pearl, gold and coral, packed into PearlUi.png. Pearlmere/PearlSkin lays the
corners as they are and repeats the edges and the middle, so one small picture fits a window of any size. Two screen pixels a dot, like Ui.png.
PearlUi.txt: name x y width height and the border that is not repeated, at the sides and above and below. Run from this folder:  python3 pearl_ui.py
"""
import math, os, random
from PIL import Image
import kit, vista as v
from clay import noise
from kit import b, l, mix, o, poly
from pearl import ROOF, branch, jelly, nautilus, paint, pearl, scallop, star, weed, whelk

NAVY, SEA, GOLD = '0e1a34', '14264a', '5a3014 8a5420 b98030 dfae4a f6d67c fff4c0'.split()
FACE = ('f3ebe2', 'f8f1e8', 'f2efe9', 'f7ece6', 'eef1ea')                 # mother-of-pearl, so pale that every word can be read on it
kinds, order = {}, []


def start(name, w, h, edge=0, tall=None): kit.begin(w, h); random.seed(name); order.append(name); kinds[name] = (kit.im, edge, edge if tall is None else tall)
def clear(x, y, w=1, h=1): kit.im.paste((0, 0, 0, 0), (x, y, x + w, y + h))


def turned(fn, n):
    """Paints one side of a square frame, seen from the top, on all four of them: fn(along, down) gives a colour or nothing."""
    px = kit.im.load()
    for d in range(n // 2):
        for a in range(d, n - d):
            q = fn(a, d)
            if q is None: continue
            q = v.hx(q) + (255,) if isinstance(q, str) else q
            for x, y in ((a, d), (a, n - 1 - d), (d, a), (n - 1 - d, a)): px[x, y] = q


def scale(x, y, w=16, h=8):
    """Fish scales: which one this dot belongs to, and how near it is to the rim of it (0 middle, 1 rim)."""
    for row in (0, 1):
        r = math.floor(y / h) + row; cx = (math.floor((x + (w / 2 if r % 2 else 0)) / w) + .5) * w - (w / 2 if r % 2 else 0); i, j = (x + .5 - cx) / (w / 2), (y + .5 - (r - 1) * h) / (h * 2)
        d = i * i + j * j
        if j >= 0 and d <= 1: return (round(cx), r), d
    return (0, 0), 1


def face(x0, y0, w, h, tones=FACE, rim='e6dcd6', wrap=64):
    px = kit.im.load()
    for y in range(h):
        for x in range(w):
            (cx, r), d = scale(x % wrap, y % wrap); t = tones[(cx // 8 * 3 + (r % 8) * 5) % len(tones)]; px[x0 + x, y0 + y] = v.hx(rim if d > .86 else mix(t, 'ffffff', .4) if d > .66 else t) + (255,)


def window():
    """The edge of a great shell: a row of small scallops with a pearl between them, a rope of gold, and the pale inside."""
    n, m = 144, 40; start('window', n, n, m); teal, rose = v.ramp(ROOF['teal']), v.ramp(ROOF['rose'])
    def side(a, d):
        k = (a - m) % 16 - 7.5; r = math.hypot(k, (11 - d) * .80)
        if d < 11:
            if r > 8.5: return None
            if r > 7.4: return 'fff4e4'
            if r > 6.5: return '7cc4a4'
            t = .66 - .30 * (abs(math.sin(math.atan2(11 - d, k) * 3.5)) < .34) - (6.5 - r) * .05; return teal[int(max(0, min(.99, t)) * len(teal))]
        if d < 12: return '0a2836'
        if d < 15: q = (a + d * 2) % 6; return GOLD[(4, 4, 3, 2, 1, 3)[q]] if d != 12 else GOLD[(5, 4, 4, 3, 2, 3)[q]]
        if d == 15: return '3c1c3c'
        if d < 19: return ('eb9a90', 'fcd0b4', 'fff0dc')[d - 16]
        if d == 19: return 'd8a594'
        return None
    turned(side, n); face(20, 20, n - 40, n - 40)
    for i in range(3): q = ('d9ccc8', 'e6dbd4', 'efe6de')[i]; b(20 + i, 20 + i, n - 40 - 2 * i, 1, q); b(20 + i, 20 + i, 1, n - 40 - 2 * i, q)
    for a in range(m - 16, n - m + 17, 16):                                # a pearl in every gap between two scallops
        for x, y in ((a - .5, 5), (a - .5, n - 6), (5, a - .5), (n - 6, a - .5)): bead(x, y)
    for sx in (0, 1):                                                      # and in every corner a larger fan with a large pearl
        for sy in (0, 1):
            cx, cy = (17.5, n - 18.5)[sx], (17.5, n - 18.5)[sy]; px = kit.im.load()
            for y in range(n):
                for x in range(n):
                    i, j = x - cx, y - cy; r = math.hypot(i, j)
                    if r > 18.6 or (i * (1 if sx else -1) < -7 and j * (1 if sy else -1) < -7): continue
                    if (i * (1 if sx else -1) + j * (1 if sy else -1)) < -6: continue
                    s = abs(math.sin(math.atan2(j, i) * 5)); t = .72 - .34 * (s < .30) - (i + j) * .010 - .10 * (int(r) % 6 == 0) + (.2 if r > 16.8 else 0); px[x, y] = rose[int(max(0, min(.99, t)) * len(rose))] + (255,)
            pearl(cx, cy, 6)


def bead(x, y): o(x, y, 2.4, 2.4, '8a80a8'); o(x - .3, y - .3, 1.8, 1.8, 'ece4ee'); b(x - 1, y - 1, 1, 1, 'ffffff')


def slab(name, line, inner, top, low, glow=None, n=48, m=9):
    """What a row of the window lies on: a leaf of shell with a drop of light at each corner."""
    start(name, n, n, m); px = kit.im.load()
    for y in range(n):
        for x in range(n):
            i, j = min(x, n - 1 - x), min(y, n - 1 - y); r = math.hypot(max(0, 6 - i), max(0, 6 - j))
            if r > 6.6: continue
            c = line if r > 5.5 or i == 0 or j == 0 else (top if y < n / 2 else low) if r > 4.5 or i == 1 or j == 1 else inner
            px[x, y] = v.hx(c) + (255,)
    b(7, n - 3, n - 14, 1, low)
    if glow: [b(x, y, 2, 2, glow) for x in (4, n - 6) for y in (4, n - 6)]


def button(name, cols):
    """Polished sea glass: round at the ends, a stripe of light above, a lip below."""
    q = cols.split(); n, h, m = 36, 30, 11; start(name, n, h, m); px = kit.im.load()
    for y in range(h):
        for x in range(n):
            i, j = min(x, n - 1 - x), min(y, h - 1 - y); r = math.hypot(max(0, 7 - i), max(0, 7 - j))
            if r > 7.5: continue
            edge = r > 6.4 or i == 0 or j == 0
            if edge: c = q[0]
            elif y > h - 7: c = q[1] if y < h - 2 else mix(q[1], q[0], .5)
            elif y == h - 7: c = q[2]
            elif r > 5.4 or j == 1 or i == 1: c = q[5] if y < 9 else q[4]
            else: c = q[4] if 3 <= y <= 5 and 8 <= x < n - 8 else q[3] if y < 15 else mix(q[3], q[2], .45)
            px[x, y] = v.hx(c) + (255,)
    b(8, 3, 4, 1, 'ffffff'); b(7, 4, 1, 1, 'ffffff')


def ribbon(name, cols):
    """The heading of a column."""
    q = cols.split(); n, h, m = 56, 26, 20; start(name, n, h, m, 9); b(6, 2, n - 12, 21, q[0]); b(6, 3, n - 12, 19, q[2]); b(6, 3, n - 12, 1, q[4]); b(6, 4, n - 12, 1, q[3]); b(6, 21, n - 12, 1, q[1]); b(6, 19, n - 12, 1, 'dfae4a'); b(6, 6, n - 12, 1, 'dfae4a')
    for sx in (0, 1):
        X = lambda x: n - 1 - x if sx else x
        poly([(X(0), 2), (X(8), 2), (X(8), 22), (X(0), 22), (X(5), 12)], q[0]); poly([(X(2), 3), (X(8), 3), (X(8), 21), (X(2), 21), (X(6), 12)], q[1 if sx else 3]); fan(X(12), 13, 8, 'f0ccac' if sx else 'fae6ca'); bead(X(12), 16)


def fan(cx, g, r, pale='fff0dc', tones=None):
    """A small scallop that stands on its hinge."""
    t_ = v.ramp(tones or ROOF['rose'])
    def f(x, y):
        i, j = x - cx, g + r * .55 - y; d = math.hypot(i, j)
        if d > r or j < 0 or abs(i) > j * 1.35 + 1.5: return None
        s = abs(math.sin(math.atan2(j, i) * 5)); return .74 - .34 * (s < .36) - i / r * .16 + (.22 if d > r - 1.5 else 0)
    paint(f, cx - r, g - r, cx + r, g + r, ' '.join('%02x%02x%02x' % q for q in t_))


def deep():
    """Night at the bottom of the sea, for talk and for what is said in passing."""
    n, m = 80, 16; start('deep', n, n, m); px = kit.im.load()
    line = (NAVY, '2a6c7c', '7cc4b4', '123850', 'dfae4a', '8a5420', NAVY)
    for d, c in enumerate(line): kit.d.rectangle((d, d, n - 1 - d, n - 1 - d), outline='#' + c)
    for y in range(7, n - 7):
        for x in range(7, n - 7):
            _, d = scale((x - m) % 48, (y - m) % 48); px[x, y] = v.hx('1a3058' if d > .84 else SEA) + (255,)
    for x in range(n):
        for y in range(n):
            if min(x, n - 1 - x) + min(y, n - 1 - y) < 4: px[x, y] = (0, 0, 0, 0)
    for sx in (0, 1):
        for sy in (0, 1): cx, cy = (6, n - 7)[sx], (6, n - 7)[sy]; o(cx, cy, 5.6, 5.6, '4a1838'); o(cx, cy, 4.8, 4.8, 'cf6a74'); o(cx, cy, 3.8, 3.8, 'fcd0b4'); pearl(cx, cy, 2.8)


def alcove():
    n, m = 32, 7; start('alcove', n, n, m); b(1, 0, n - 2, n, NAVY); b(0, 1, n, n - 2, NAVY); b(1, 1, n - 2, n - 2, '43878a'); b(1, 1, n - 2, 1, 'b0d6be'); b(2, 2, n - 4, n - 4, '0e2444'); b(3, 3, n - 6, n - 6, '1c4468'); b(3, 3, n - 6, 4, '23527a'); b(3, n - 7, n - 6, 4, '183a5c')


def bubble():
    """What somebody says, in a bubble that is one."""
    n, m = 48, 12; start('say', n, n, m); px = kit.im.load()
    for y in range(n):
        for x in range(n):
            i, j = min(x, n - 1 - x), min(y, n - 1 - y); r = math.hypot(max(0, 10 - i), max(0, 10 - j))
            if r > 10.6: continue
            px[x, y] = v.hx('2a6c7c' if r > 9.4 or i == 0 or j == 0 else '9adcd4' if r > 8.4 or i == 1 or j == 1 else 'f4fcfa') + (255,)
    b(9, 5, 5, 1, 'ffffff'); b(6, 8, 1, 4, 'ffffff'); b(n - 12, n - 5, 6, 1, 'c4ecec')
    start('tail', 20, 14); px = kit.im.load()
    for cx, cy, r in ((14, 5, 4.6), (6, 10, 2.8)): o(cx, cy, r, r, '2a6c7c'); o(cx, cy, r - 1, r - 1, '9adcd4'); o(cx - .3, cy - .3, r - 1.7, r - 1.7, 'f4fcfa')


def ball():
    """A bubble with something in it."""
    n = 32; start('bubble', n, n); px = kit.im.load(); c = (n - 1) / 2
    for y in range(n):
        for x in range(n):
            i, j = (x - c) / c, (y - c) / c; r = math.hypot(i, j)
            if r > 1: continue
            t = .5 - (i + j) * .30; px[x, y] = v.hx('3a7c94' if r > .94 else mix('7cc8d0', 'c4b4e8', max(0, min(1, .5 + (i - j) * .6))) if r > .85 else mix('cdeef0', 'eefafa', max(0, min(1, t)))) + (255,)
    b(8, 6, 6, 1, 'ffffff'); b(6, 8, 3, 1, 'ffffff'); b(6, 9, 1, 3, 'ffffff'); b(7, 7, 2, 1, 'ffffff'); b(23, 24, 2, 1, 'ffffff'); b(24, 23, 1, 1, 'ffffff')


def counters():
    """One of ten: sold already, or still room for one."""
    start('full', 10, 10); o(4.5, 4.5, 4.4, 4.4, '9c3c50'); o(4.3, 4.3, 3.5, 3.5, 'e67c78'); o(3.8, 3.8, 2.2, 2.2, 'f8b09c'); b(2, 2, 2, 2, 'ffffff')
    start('free', 10, 10); o(4.5, 4.5, 4.4, 4.4, '9cb4c4'); o(4.5, 4.5, 3.4, 3.4, 'eef4f4'); b(3, 1, 4, 1, 'c8d6de')


def bar():
    n, h, m = 28, 18, 8; start('groove', n, h, m); px = kit.im.load()
    for y in range(h):
        for x in range(n):
            i, j = min(x, n - 1 - x), min(y, h - 1 - y); r = math.hypot(max(0, 7 - i), max(0, 7 - j))
            if r > 7.6: continue
            px[x, y] = v.hx(NAVY if r > 6.6 or i == 0 or j == 0 else GOLD[3] if r > 5.6 or i == 1 or j == 1 else '14304c' if y > 5 else '0c2038') + (255,)
    n, h, m = 20, 10, 5; start('fill', n, h, m, 4); px = kit.im.load()
    for y in range(h):
        for x in range(n):
            i, j = min(x, n - 1 - x), min(y, h - 1 - y); r = math.hypot(max(0, 4 - i), max(0, 4 - j))
            if r <= 4.6: px[x, y] = v.hx(('fff4c0', 'fff4c0', 'f6d67c', 'f6d67c', 'dfae4a', 'dfae4a', 'dfae4a', 'b98030', 'b98030', '8a5420')[y]) + (255,)


def crest():
    """Over the title: a great scallop between corals."""
    W, H, c, g = 336, 92, 168, 88; start('crest', W, H); random.seed(11)
    for s in (-1, 1):
        for x, L, a, col, n_ in ((c + s * 134, 17, 1.57 - s * .30, 'e2845a', 4), (c + s * 150, 11, 1.57 - s * .62, 'f0a0b0', 4), (c + s * 104, 15, 1.57 - s * .10, 'b080d0', 4)): branch(x, g, L, a, col, n_, 4)
        for i, (x, h, col) in enumerate(((c + s * 121, 40, '4a9c6c'), (c + s * 157, 22, '58964c'), (c + s * 92, 50, '2a7674'))): weed(x, g, h, col, i * 1.7 + s, 0)
        scallop(c + s * 92, g, 34, 30, ROOF['violet'], 7, 3 + s)
    scallop(c, g, 82, 74, ROOF['rose'], 13, 5)
    for i in range(13): a = math.pi * (i + .5) / 13; x, y = c + math.cos(a) * 82 * 1.05, g - math.sin(a) * 74 * 1.05; pearl(x, y, 3)
    for x, y, r in ((22, 26, 3), (34, 14, 2), (312, 20, 3), (300, 36, 2), (326, 40, 2), (14, 44, 2)): o(x, y, r, r, '9adcd4'); o(x, y, r - 1, r - 1, 'd8f4f4'); b(x - 1, y - 1, 1, 1, 'ffffff')


def plate():
    """The title: blue enamel in gold, with a tail fin at each end."""
    n, h, m = 96, 38, 34; start('plate', n, h, m, 14)
    for sx in (0, 1):
        X = lambda x: n - 1 - x if sx else x
        for q, k in (('0e3440', 0), ('2a7674', 1), ('4a9c8c', 3)): poly([(X(26), 19), (X(10 + k), 3 + k), (X(1 + k), 2 + k), (X(8 + k), 19), (X(1 + k), 35 - k), (X(10 + k), 34 - k)], q)
        for a in (6, 11, 16, 22, 27, 32): l([(X(22), 19), (X(6), a)], '9adcd4' if a < 18 else '185258', 1)
    b(20, 1, n - 40, h - 2, '3c1c10'); b(18, 3, n - 36, h - 6, '3c1c10'); b(21, 2, n - 42, h - 4, GOLD[3]); b(19, 4, n - 38, h - 8, GOLD[3]); b(21, 2, n - 42, 1, GOLD[5]); b(21, h - 3, n - 42, 1, GOLD[1]); b(22, 5, n - 44, h - 10, '3c1c10'); b(23, 6, n - 46, h - 12, '183a6c'); b(23, 6, n - 46, 2, '10284e'); b(23, h - 8, n - 46, 1, '2f5c94')
    for x in (20.5, n - 21.5): pearl(x, h / 2 - .5, 5)


def corner(name, s):
    """What has settled in the lower corners of a window: s = 1 on the left, -1 on the right."""
    W, H, g = 96, 76, 70; start(name, W, H); X = (lambda x: x) if s > 0 else (lambda x: W - 1 - x); random.seed(5 + s); up = 1.57
    weed(X(8), g, 58, '2a7674', 1.2, 0); weed(X(20), g, 40, '4a9c6c', 3.0, 0); weed(X(3), g, 30, '58964c', .4, 0)
    branch(X(15), g, 17, up - s * .12, 'e2845a' if s > 0 else 'b080d0', 4, 4); branch(X(38), g, 12, up - s * .32, 'f0a0b0' if s > 0 else 'f0b060', 4, 3)
    o(X(20), g, 20, 5, 'b89878'); o(X(20), g - 1, 18, 4, 'e6cfa4'); o(X(52), g + 1, 22, 4, 'b89878'); o(X(52), g, 20, 3, 'e6cfa4')
    if s > 0: fan(X(54), g - 8, 13, tones=ROOF['gold']); star(X(76), g - 3, 6, 'e2845a')
    else: whelk(X(56), g + 1, 26, 24, 'rose', 4); pearl(X(76), g - 3, 4); pearl(X(83), g - 1, 3)
    for x, y, r in ((44, 34, 3), (50, 24, 2), (32, 12, 2)): o(X(x), y, r, r, '9adcd4'); o(X(x), y, r - 1, r - 1, 'd8f4f4'); b(X(x) - 1, y - 1, 1, 1, 'ffffff')


def shelf(W=640, H=84):
    """Ottoline's side of the counter: blue water, light from above, shelves with everything eight hands can find."""
    start('shelf', W, H); px = kit.im.load(); t_ = v.ramp('0e2444 123258 1a4870 246488 34849c 54a8b0 84ccc4')
    for y in range(H):
        for x in range(W):
            ray = max(0, math.sin((x + y * .62) * .020 + 1.1)) ** 6 * (1 - y / H) + max(0, math.sin((x + y * .62) * .047 + .3)) ** 9 * .5 * (1 - y / H); t = .56 - y / H * .40 + ray * .30 + (noise(x * .02, y * .03, 4) - .5) * .05 + ((x + y) % 2 - .5) * .05; px[x, y] = t_[int(max(0, min(.99, t)) * len(t_))] + (255,)
    q = random.Random(8)
    for x0, x1, y in ((368, 460, 30), (368, 460, 62)):                      # two boards of shell, and what stands on them
        b(x0, y, x1 - x0, 3, '9070bc'); b(x0, y, x1 - x0, 1, 'e2cef0'); b(x0, y + 3, x1 - x0, 1, '1a3050'); x = x0 + 8
        while x < x1 - 16:
            k = q.randrange(6); w = 12
            if k == 0: col = q.choice(('e2845a', '7cc4a4', 'f0a0b0', 'dfae4a')); b(x, y - 13, 9, 13, mix(col, '14264a', .35)); b(x + 1, y - 12, 7, 11, col); b(x + 1, y - 12, 2, 10, mix(col, 'ffffff', .5)); b(x + 2, y - 16, 5, 3, 'dfae4a')
            elif k == 1: fan(x + 7, y - 7, 9, tones=ROOF[q.choice(('gold', 'rose', 'teal'))]); w = 17
            elif k == 2: whelk(x + 7, y, 14, 15, q.choice(('rose', 'violet', 'gold')), q.randrange(9)); w = 17
            elif k == 3: [pearl(x + 3 + i * 6 - (3 if j else 0) * -1, y - 3 - j * 5, 2.8) for j in (0, 1) for i in range(3 - j)]; w = 19
            elif k == 4: star(x + 6, y - 7, 6, q.choice(('e2845a', 'f0b060'))); w = 15
            else: branch(x + 6, y, 6, 1.57, q.choice(('e2845a', 'f0a0b0', 'b080d0')), 3, 2.4); w = 16
            x += w + q.randrange(2, 7)
    for x, h, col in ((12, 13, '9adcd4'), (100, 15, 'ffd27a'), (357, 20, 'f0a0b0'), (468, 14, 'ffd27a')): b(x, 0, 1, h - 5, '7c93a0'); jelly(x, h, 5, col)
    b(0, H - 10, W, 10, '4a1838'); [b(x, H - 9, 11, 7, mix('eb9a90', 'cf6a74', (x // 12 % 2) * .5)) or b(x, H - 9, 11, 2, 'fcd0b4') for x in range(0, W, 12)]; b(0, H - 10, W, 1, 'fff0dc'); b(0, H - 2, W, 2, 'dfae4a'); b(0, H - 1, W, 1, '8a5420')


def niche(name='niche', W=72, H=62):
    """Where a thing for sale stands: a shell with the light on."""
    start(name, W, H); c, g = (W - 1) / 2, H - 9
    scallop(c, g, c - 1, H - 13, ROOF['teal'], 11, 2, False); px = kit.im.load()
    for y in range(H):
        for x in range(W):
            i, j = (x - c) / (c - 8), (g - y) / (H - 22)
            if j >= 0 and i * i + j * j < 1: r = i * i + j * j; k = max(0, 1 - math.hypot(x - c, y - g + 20) / 30); px[x, y] = v.hx(mix(mix('1c4468', '3a88a0', k), '0e2444', .5 if r > .86 else 0)) + (255,)
    b(2, g, W - 4, 7, '7e4c68'); b(2, g, W - 4, 5, 'f0ccac'); b(2, g, W - 4, 1, 'fff9ea'); b(2, g + 5, W - 4, 1, 'b07a80'); pearl(4, g + 2, 3); pearl(W - 5, g + 2, 3)


def medal():
    """The frame round a face: pearls on gold."""
    n = 84; start('medal', n, n); c = (n - 1) / 2; px = kit.im.load(); t_ = v.ramp(ROOF['rose'])
    for y in range(n):
        for x in range(n):
            i, j = x - c, y - c; r = math.hypot(i, j); a = math.atan2(j, i); s = abs(math.sin(a * 10)); R = 40 + 1.4 * s
            if r > R: continue
            if r > 33: t = .72 - .34 * (s < .32) - (i + j) * .0030 + (.2 if r > R - 1.8 else 0); px[x, y] = t_[int(max(0, min(.99, t)) * 7)] + (255,)
            elif r > 29.5: px[x, y] = v.hx(GOLD[4] if i + j < -14 else GOLD[2] if i + j > 16 else GOLD[3]) + (255,)
            elif r > 28.5: px[x, y] = v.hx('3c1c3c') + (255,)
            else: k = max(0, 1 - math.hypot(i + 8, j + 12) / 34); px[x, y] = v.hx(mix('14406a', '4aa8b4', k)) + (255,)
    for i in range(10): a = (i + .5) * math.tau / 10 + math.pi / 20 * 0; pearl(c + math.cos(a) * 36.6, c + math.sin(a) * 36.6, 2.6)


def string():
    """Pearls on a thread between the two halves of the counter: one length of it, one above the other."""
    start('string', 12, 24, 0); b(5, 0, 1, 24, 'dfae4a'); pearl(5, 6, 4); o(5, 18, 2.4, 2.4, '2a7674'); o(4.6, 17.6, 1.6, 1.6, '9adcd4'); start('drop', 22, 24); b(10, 0, 1, 6, 'dfae4a'); fan(10, 13, 11); pearl(10, 18, 3)


def purse():
    """A purse that is a clam, open a little, with gold in it."""
    start('purse', 44, 38); c = 21.5
    scallop(c, 20, 20, 17, ROOF['violet'], 7, 2, False)
    for x, y in ((9, 18), (15, 16), (22, 15), (29, 16), (34, 18), (12, 21), (19, 20), (26, 20), (32, 21)): o(x, y, 4.4, 4.4, GOLD[0]); o(x, y, 3.6, 3.6, GOLD[3]); o(x - .5, y - .5, 2.2, 2.2, GOLD[4]); b(x - 1, y - 2, 1, 1, 'ffffff')
    t_ = v.ramp(ROOF['violet'])
    def f(x, y):
        i, j = (x - c) / 21, (y - 19) / 17
        if j < 0 or i * i + j * j > 1: return None
        s = abs(math.sin(math.atan2(j, i) * 7)); return .74 - .30 * (s < .30) - i * .22 - j * .22 + (.24 if j < .12 else 0)
    paint(f, 0, 19, 43, 37, ROOF['violet'])
    pearl(c, 22, 3)


def main():
    window(); deep(); alcove(); bubble(); ball(); counters(); bar(); crest(); plate(); corner('tuft_l', 1); corner('tuft_r', -1); shelf(); niche(); medal(); string(); purse()
    slab('card', '9cc4c4', 'fdfaf4', 'ffffff', 'dfe9e6', '9adcd4'); slab('card_on', 'b98030', 'fff6da', 'fffdf0', 'f6d67c', 'f6d67c'); slab('card_off', 'c4ccd2', 'eceae8', 'f4f2f0', 'dcdcdc'); slab('tile', '185258', 'e4f4ee', 'ffffff', '9ad0c4', '4a9c8c'); slab('tile_on', '8a5420', 'fff0c0', 'fffbe8', 'f0c050', 'cf6a74')
    button('sea', '0c2c34 145054 207e78 38a896 74d4b4 e4fff0'); button('coral', '4a1428 8a2c40 c4505c e67c78 f8b09c fff0dc'); button('shell', '241c48 443470 6a5498 8c78b8 b4a4d8 f4ecff'); button('off', '6c7488 8c94a4 a8b0bc bcc4cc d0d6da eef0f0')
    ribbon('head_sea', '0c2c34 145054 1c6c6c 38a896 74d4b4'); ribbon('head_coral', '4a1428 8a2c40 b04454 e67c78 f8b09c')
    pack()


def pack():
    W = 1024; x = y = tall = 0; at = {}
    for n in sorted(order, key=lambda k: -kinds[k][0].height):
        w, h = kinds[n][0].size
        if x + w + 2 > W: x, y, tall = 0, y + tall + 2, 0
        at[n] = (x, y); x += w + 2; tall = max(tall, h)
    H = 512; print('used', y + tall, 'of', H); assert y + tall <= H; out = Image.new('RGBA', (W, H))
    for n, place in at.items(): out.paste(kinds[n][0], place)
    out.save(os.path.join(kit.OUT, 'PearlUi.png'), optimize=True)
    with open(os.path.join(kit.OUT, 'PearlUi.txt'), 'w') as f: f.writelines('%s %d %d %d %d %d %d\n' % (n, *at[n], *kinds[n][0].size, *kinds[n][1:]) for n in order)


if __name__ == '__main__': main()
