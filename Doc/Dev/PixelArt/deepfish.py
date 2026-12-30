"""What lives in The Long Blue: twenty-four creatures and three pieces of litter.

Each is modelled once and drawn three times: small for the bag (i_sea_*, 24 by 24, in LongBlueCatch.png), larger for the Sea Book
(sea_*, 96 by 64, in LongBlueFish.png) and twice that for the scene of joy (big_*, only the special ones). Every eye is round and wet,
because one is meant to like them. The marks of the sea chart are packed into LongBlueCatch as well.
Run from this folder with Pillow installed:  python3 deepfish.py pack   (with names, or without any word, it only shows them in deepfish_look.png)
"""
import math, os, sys, tempfile
from PIL import Image
import kit
from clay import noise
from forge import Fine, Light, folds, hide, petals, plates, strands, weave
from kit import mix

SUN = Light(rim='ffe2b0', side=(.8, -.35), strength=.9, key=.80, amb=.40, ink=.50)
S = lambda c, d='24164e', w='fff1c8': [mix(c, d, .72), mix(c, d, .48), mix(c, d, .22), c, mix(c, w, .38), mix(c, w, .74)]
rad = math.radians
ALL = {}


def creature(f): ALL[f.__name__.rstrip('_')] = f; return f


# ---- faces -----------------------------------------------------------------------------------------------------------------------------
def spots(q, x, y, rx, ry, shade):
    """Calls shade(u, v, old) for every dot of an ellipse; u and v run from -1 to 1."""
    def draw(d, K):
        px = kit.im.load(); W, H = kit.im.size; X, Y = q.turn(x, y); X, Y, A, E = X * K, Y * K, max(.8, rx * K), max(.8, ry * K)
        for j in range(max(0, int(Y - E) - 1), min(H, int(Y + E) + 2)):
            for i in range(max(0, int(X - A) - 1), min(W, int(X + A) + 2)):
                u, v = (i + .5 - X) / A, (j + .5 - Y) / E
                if u * u + v * v > 1: continue
                c = shade(u, v, px[i, j])
                if c: px[i, j] = tuple(bytes.fromhex(c)) + (255,)
    q.after.append(draw)


hexed = lambda p: '%02x%02x%02x' % p[:3]


def eye(q, x, y, r=4.2, iris='6a4ab0', white=.0, look=0.0):
    """A wet round eye. white: how much of the white shows at the sides."""
    dark = mix(iris, '140a26', .78); deep = mix(iris, '140a26', .42); pale = mix(iris, 'fff0d0', .55)

    def shade(u, v, old):
        m = math.hypot(u, v); a, e = (u - look) / (1 - white * .5), v
        if math.hypot(u + .34, v + .40) < .33 or math.hypot(u - .36, v - .40) < .17: return 'ffffff'
        if m > .84: return dark
        n = math.hypot(a, e)
        if white and n > .86: return 'd8d0e6' if v < -.35 else 'fff8f0'
        if n < .34: return '140a26'
        return pale if v > .52 else iris if v > .02 else deep
    if q.k < .5:                                             # in the bag an eye is four dots
        def small(d, K): X, Y = q.turn(x, y); i, j = round(X * K - 1), round(Y * K - 1); kit.b(i, j, 2 if r < 5 else 3, 2 if r < 3.4 else 3, '1c1030'); kit.b(i, j, 1, 1, 'ffffff')
        q.after.append(small)
    else: spots(q, x, y, r, r * 1.08, shade)


def shut(q, x, y, r=3.4, up=True, c='3a1c3c'):
    """An eye closed with contentment."""
    pts = [(x - r + 2 * r * t / 8, y + (-1 if up else 1) * r * .62 * math.sin(math.pi * t / 8)) for t in range(9)]; q.line(pts, c, max(1, 1.1 if q.k > .5 else 3))


def blush(q, x, y, rx=2.8, ry=1.7, c='ff6f86', a=.55):
    if q.k >= .5: spots(q, x, y, rx, ry, lambda u, v, old: mix(hexed(old), c, a) if old[3] else None)


def smile(q, x, y, w=5, h=1.8, c='4a1c34'): q.line([(x - w / 2 + w * t / 8, y + h * math.sin(math.pi * t / 8)) for t in range(9)], c, 1 if q.k > .5 else 2.6)


def glow(q, x, y, r, c, a=.8):
    """Light in the water round a lamp, in three steps."""
    def draw(d, K):
        px = kit.im.load(); W, H = kit.im.size; X, Y = q.turn(x, y); X, Y, R = X * K, Y * K, r * K
        for j in range(max(0, int(Y - R)), min(H, int(Y + R) + 1)):
            for i in range(max(0, int(X - R)), min(W, int(X + R) + 1)):
                m = math.hypot(i + .5 - X, j + .5 - Y) / R
                if m > 1: continue
                s = a * (.62 if m < .45 else .38 if m < .72 else .18); old = px[i, j]
                px[i, j] = tuple(bytes.fromhex(mix(hexed(old), c, s))) + (255,) if old[3] else tuple(bytes.fromhex(c)) + (round(255 * s * .8),)
    if q.k >= .5: q.after.append(draw)


def star(q, x, y, r=2.2, c='fff6d0'):
    def draw(d, K):
        X, Y = q.turn(x, y); X, Y, R = X * K, Y * K, max(1, round(r * K)); kit.b(X, Y - R, 1, R * 2 + 1, c); kit.b(X - R, Y, R * 2 + 1, 1, c); kit.b(X - R // 2, Y - R // 2, 2 * (R // 2) + 1, 2 * (R // 2) + 1, c); kit.b(X, Y, 1, 1, 'ffffff')
    q.after.append(draw)


# ---- parts -----------------------------------------------------------------------------------------------------------------------------
def rays(cx, cy, step=9, amp=.55): return lambda x, y: -amp if (math.degrees(math.atan2(y - cy, x - cx)) % step) < step * .30 else amp * .25


def fan(q, z, c, edge, cx, cy, a0, a1, r, n=5, dip=.16, start=2.0, step=9, band=.72, rise=1.4, squash=1.0):
    """A fin: rays from one point, a scalloped rim in a colour of its own."""
    pts = [(cx + math.cos(rad(a0)) * start, cy + math.sin(rad(a0)) * start * squash)]; m = n * 7
    for i in range(m + 1): t = i / m; a = rad(a0 + (a1 - a0) * t); R = r * (1 - dip + dip * abs(math.sin(math.pi * n * t)) ** .7); pts.append((cx + math.cos(a) * R, cy + math.sin(a) * R * squash))
    pts.append((cx + math.cos(rad(a1)) * start, cy + math.sin(rad(a1)) * start * squash)); rim = S(edge)
    g = q.lump(z=z, tex=rays(cx, cy, step), paint=lambda x, y: rim if math.hypot(x - cx, (y - cy) / squash) > r * band else None); g.slab(S(c), pts, rise=rise); return g


def curve(*p, n=14):
    """A soft line through points, for tails and arms. Points may carry a radius."""
    out = []; q = [p[0], *p, p[-1]]
    for i in range(1, len(q) - 2):
        for s in range(n): t = s / n; out.append(tuple(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3) for a, b, c, d in zip(q[i - 1], q[i], q[i + 1], q[i + 2])))
    return out + [tuple(p[-1])]


# ---- common ----------------------------------------------------------------------------------------------------------------------------
@creature
def kelp(q):
    for i, (x, h, r, c) in enumerate(((25, 44, 2.9, '2f8f72'), (36, 58, 3.6, '5cb25e'), (59, 56, 3.4, '34a287'), (71, 42, 2.9, '9cc658'), (48, 60, 3.0, '3f9c78'))):
        g = q.lump(z=i % 2 * 2, tex=strands(.6, fine=3, long=26, seed=i), flat=.45); pts = [(x + math.sin(j * .95 + i * 1.7) * (1.6 + j * .42), 62 - h * j / 11, r * (.62 + .55 * math.sin(math.pi * min(1, (j + 1) / 11.6)))) for j in range(12)]; g.limb(S(c), *curve(*pts, n=4))
        for j in (3, 5, 7, 9): X, Y, _ = pts[j]; s = 1 if j % 4 == 1 else -1; g.limb(S(c), (X + s * 2, Y, 1.7), (X + s * 8, Y - 4.6, .5))
        q.lump(z=5, gloss=.5).ball(S('f0b84a'), pts[2][0] + 5, pts[2][1] + 1, 2.7)
    b = q.lump(z=9, tex=folds(.5, 80, 4, 12)); c = S('f2708c'); Y = 42
    b.slab(c, [(47, Y), (36, Y - 9), (32, Y), (36, Y + 8)], rise=3, belly=2); b.slab(c, [(49, Y), (60, Y - 9), (64, Y), (60, Y + 8)], rise=3, belly=2); b.slab(c, [(46, Y + 2), (38, Y + 16), (42, Y + 14), (45, Y + 18), (49, Y + 4)]); b.slab(c, [(50, Y + 2), (58, Y + 16), (54, Y + 14), (51, Y + 18), (47, Y + 4)])
    q.lump(z=13, gloss=.3).ball(S('f7899f'), 48, Y + .5, 6.6, 6); eye(q, 45.4, Y, 1.8, '7a3a5a'); eye(q, 50.8, Y, 1.8, '7a3a5a'); smile(q, 48, Y + 2.8, 3, 1); blush(q, 43.4, Y + 3, 1.4, 1); blush(q, 52.8, Y + 3, 1.4, 1)


@creature
def shrimp(q):
    c = S('f08468'); body = curve((25, 25, 8.4), (37, 18.5, 9.6), (51, 20, 9), (62, 29, 7.4), (66, 41, 5.4), (60, 50, 3.6)); stripe = S('fbb795')
    g = q.lump(z=3, gloss=.3, paint=lambda x, y: stripe if (math.degrees(math.atan2(y - 48, x - 36)) % 23) < 8 and x > 33 else None); g.limb(c, *body)
    for i in range(5): a = 34 + i * 6.4; q.lump(z=1).limb(S('e8745c'), *curve((a, 27 + i * 2.2, 1.7), (a - 3, 36 + i * 1.6, 1.4), (a - 1, 42 + i * 1.2, .7)))
    fan(q, 1, 'f08468', 'ffd0a8', 61, 49, 70, 200, 14, 4, step=13); q.lump(z=5).slab(S('f49a78'), [(22, 19), (9, 13), (23, 25)])
    for i in range(2): q.line(curve((20, 20), (10, 10 + i * 7), (3, 14 + i * 13), (5, 25 + i * 14)), 'f8c0a0', 1)
    a = q.lump(z=6); a.limb(S('f08468'), *curve((29, 31, 2), (23, 39, 1.8), (17, 39, 1.5))); q.line([(15, 40), (15, 43)], '8a5a3a', 1)
    glow(q, 15, 49, 15, 'ffc860'); n = q.lump(z=7, tex=lambda x, y: -.6 if int(y) % 3 == 0 else .3); n.ball(S('ff9c3c', '7a1c2c', 'fffbd8'), 15, 49, 6.4, 6); q.mark(12, 42.4, '7a4024', 6, 2); q.mark(12, 54, '7a4024', 6, 2); q.mark(13, 48, 'fff2b0', 4, 4)
    eye(q, 25, 24, 5, '3a7ac0'); blush(q, 30, 30.5); smile(q, 21, 31, 3, -1.2); q.line([(20, 17), (25, 16)], '8a3a34', 1)


@creature
def sardine(q):
    back = S('3f74b4'); silver = S('d3dfe8', '34386a', 'ffffff'); line = S('7fb0dc'); g = q.lump(z=3, gloss=.6, tex=plates(.35, 3.2, 3), paint=lambda x, y: back if y < 28.5 - (x - 46) ** 2 * .003 else line if y < 31 else None)
    g.limb(silver, *curve((20, 32, 7), (34, 31, 10.6), (52, 31, 9.4), (68, 32, 4), (74, 32, 2.6))); fan(q, 1, '4a80bc', 'a8d4ee', 72, 32, -52, 52, 20, 2, .34, step=10); fan(q, 2, '4a80bc', 'a8d4ee', 45, 25, -122, -48, 13, 3, step=11); fan(q, 5, '9cc0dc', 'e4f2fa', 40, 35, 20, 100, 12, 3, step=12)
    for i in range(5): spots(q, 40 + i * 6, 27, 1.2, 1.2, lambda u, v, o: '274a86')
    eye(q, 24, 29.5, 5, '3a5aa8'); blush(q, 30, 35.5); smile(q, 18, 35.4, 4.4, 1.5)
    q.line([(56, 39), (57, 47)], 'c8a050', 1); q.lump(z=6, gloss=.5).limb(S('e0b04c'), (57, 48, 1.4), (57, 58, 1.4)); q.lump(z=6, gloss=.5).limb(S('e0b04c'), *[(57 + math.cos(rad(a)) * 4, 49 + math.sin(rad(a)) * 4, 1.2) for a in range(0, 361, 30)]); q.mark(58, 56, 'f8dc84', 3, 2)


@creature
def jelly(q):
    c = S('74cfe0', '2a2a70', 'fbffff'); g = q.lump(z=5, gloss=.7, tex=folds(.4, 90, 6, 20)); g.ball(c, 48, 23, 23, 18); g.ball(c, 48, 28, 24.5, 9); lace = q.lump(z=7)
    for i in range(9): lace.ball(S('c9f1f4', '3a4a90', 'ffffff'), 25.5 + i * 5.6, 33.5 + math.sin(math.pi * i / 8) * 2.6, 3.7, 3.4)
    for i in range(8): X = 28 + i * 5.7; q.lump(z=2 + i % 2).limb(S(('8fd8e4', 'f2a6c4', 'f4d48a')[i % 3]), *curve((X, 36, 1.9), (X + (-4, 3)[i % 2], 45, 1.6), (X + (3, -3)[i % 2], 54, 1.2), (X + (-3, 4)[i % 2], 62, .5)))
    q.lump(z=17, gloss=.5).ball(S('f7cb5e', '8a3c24', 'fffbe0'), 48, 15.5, 9.4, 8.2, rz=3); ring = q.lump(z=19, gloss=.4); ring.limb(S('fbdc84', '8a3c24', 'fffbe0'), *[(48 + math.cos(rad(a)) * 8.2, 15.5 + math.sin(rad(a)) * 7, 1.3) for a in range(0, 361, 20)])
    [spots(q, 48 + a, 15.5 + e, 1.4, 1.4, lambda u, v, o: '8a4a2c') for a in (-2.6, 2.6) for e in (-2.4, 2.4)]; q.line([(45.6, 13.2), (50.6, 17.8)], 'e8557a', 1); q.line([(50.6, 13.2), (45.6, 17.8)], 'e8557a', 1)
    eye(q, 38, 28, 3.8, '2a6aa0'); eye(q, 58, 28, 3.8, '2a6aa0'); smile(q, 48, 29.6, 4.6, 1.7); blush(q, 33.6, 32, 2.4, 1.4); blush(q, 62.4, 32, 2.4, 1.4)


@creature
def squid(q):
    dot = S('cf5f86'); g = q.lump(z=4, gloss=.4, paint=lambda x, y: dot if noise(x * .42, y * .42, 5) > .74 and x > 40 else None); g.limb(S('f3a3b8'), *curve((64, 20, 5), (52, 23, 10), (39, 27, 12.4), (28, 30, 10.4)))
    fan(q, 2, 'ec86a4', 'ffc8d4', 62, 21, -100, 58, 19, 4, .2, step=12)
    for i, (a, e) in enumerate(((8, 24), (4, 36), (9, 47), (20, 54), (32, 55))): q.lump(z=5 if i % 2 else 3).limb(S('ec8fa8'), *curve((26 + i * 2, 33 + i * .8, 3), ((26 + a) / 2 + 1, (33 + e) / 2 + 2, 2.4), (a + 3, e, 1.8), (a + 5, e - 4, 1)))
    for x, y, r, c in ((43, 51, 5.4, '8aa0b0'), (54, 53, 4.4, 'c2a68c'), (49, 45, 3.8, 'd8d2c0'), (63, 54.5, 3.2, '74a08c')): q.lump(z=2, tex=hide(.5, 3, 4, 3)).ball(S(c, '2a2446'), x, y, r, r * .8)
    spots(q, 49, 45, 1.2, 1, lambda u, v, o: 'e8557a'); q.lump(z=6).limb(S('ec8fa8'), *curve((34, 37, 3), (40, 44, 2.6), (47, 47.4, 2), (54, 47, 1.2)))
    eye(q, 24.5, 28, 4.2, '8a3a78'); eye(q, 36, 26.6, 4.8, '8a3a78'); smile(q, 30, 32.4, 3.6, 1.4); blush(q, 41.5, 32.6); blush(q, 21.6, 33.4, 2, 1.4)


@creature
def crab(q):
    c = S('ee6a48', '5a1440'); g = q.lump(z=4, tex=hide(.35, 7, 9, 2), gloss=.3, paint=lambda x, y: S('ffc79c') if y > 43.5 + ((x - 48) / 20) ** 2 * -3 else None); g.ball(c, 48, 37, 22, 15)
    for s in (-1, 1):
        a = q.lump(z=6, gloss=.3); a.limb(c, *curve((48 + s * 19, 33, 3.6), (48 + s * 29, 31, 3.8), (48 + s * 33, 22, 3.6))); a.ball(S('f58058', '5a1440'), 48 + s * 34, 14.5, 8.6, 8, a=s * -18); a.slab(S('f58058', '5a1440'), [(48 + s * 27, 14), (48 + s * 25, 1), (48 + s * 34, 9)], belly=1.5); a.slab(S('f58058', '5a1440'), [(48 + s * 35, 9), (48 + s * 43, 1), (48 + s * 43, 15)], belly=1.5)
        for i in range(3): q.lump(z=2).limb(S('d8553c', '5a1440'), *curve((48 + s * 16, 45 + i * 2, 2.6), (48 + s * (27 - i * 2), 45 + i * 4.4, 2.2), (48 + s * (30 - i * 5), 53 + i * 3.6, .8)))
    for s in (-1, 1): spots(q, 48 + s * 14.5, 41, 3.4, 2.2, lambda u, v, o: mix(hexed(o), 'ff4a6a', .5) if o[3] else None)
    eye(q, 40, 33.5, 5, '7a3a2a'); eye(q, 56, 33.5, 5, '7a3a2a'); q.line([(33.5, 25.5), (43.5, 29.5)], '6a1c34', 1.8); q.line([(62.5, 25.5), (52.5, 29.5)], '6a1c34', 1.8); smile(q, 48, 44.5, 8, -2.6, '6a1c34'); q.line([(70, 26), (74, 30)], 'ffe0c0', 1)
    q.line([(46, 17), (44, 11), (49, 9), (52, 12), (48, 14)], '8a93b0', 1); q.line([(52, 18), (56, 13)], '8a93b0', 1)


# ---- uncommon --------------------------------------------------------------------------------------------------------------------------
@creature
def seahorse(q):
    white = S('fff3ea', '8a3a78'); g = q.lump(z=4, gloss=.35, paint=lambda x, y: white if (y + x * .55) % 8 < 3.4 else None); c = S('f27aa8', '5a1c6a'); g.limb(c, *curve((41, 15, 9.6), (50, 24, 9), (54, 34, 10), (50, 44, 7), (53, 53, 5)))
    t = q.lump(z=5, gloss=.35, paint=lambda x, y: white if math.degrees(math.atan2(y - 52, x - 62)) % 60 < 26 else None); t.limb(c, *[(62 + math.cos(rad(170 - a)) * (9 - a * .0125), 52 + math.sin(rad(170 - a)) * (9 - a * .0125), 4.4 - a * .0058) for a in range(0, 560, 20)])
    q.lump(z=6).limb(c, *curve((35, 17, 5.6), (26, 20, 3.6), (19, 21.4, 3.4))); q.lump(z=7).ball(S('f7a0c0', '5a1c6a'), 17.8, 21.4, 2.6, 3.4)
    fan(q, 2, '83dccb', 'e6fff2', 60, 32, -62, 54, 20, 4, step=12)
    for i in range(5): a = 200 + i * 33; q.lump(z=3).tuft(S('ffd36e'), 42 + math.cos(rad(a)) * 7, 13 + math.sin(rad(a)) * 7, 8 - abs(i - 2), a, 2.4)
    eye(q, 38, 14.5, 4.9, '6a3aa0'); blush(q, 41, 22, 3, 1.8, 'ff4f7c'); smile(q, 30, 25, 3.4, 1.2); star(q, 80, 14, 2, 'ffe8a0'); star(q, 14, 40, 1.6, 'ffe8a0')


@creature
def inkcap(q):
    dots = S('f4e2ff', '4a2a80'); cap = q.lump(z=9, gloss=.35, paint=lambda x, y: dots if any(math.hypot((x - a), (y - e) * 1.25) < r for a, e, r in ((36, 13, 4.2), (50, 7, 3.6), (62, 14, 4.4), (48, 17.4, 3), (27, 20, 2.6), (71, 21, 2.4))) else None); cap.ball(S('7a56c0', '26124e'), 48, 19, 26, 15.5); cap.ball(S('6a48b0', '26124e'), 48, 24, 27, 5)
    q.lump(z=5, gloss=.3).ball(S('b79be6', '3a2a78'), 48, 31, 16, 12)
    for i, (a, e) in enumerate(((13, 47), (20, 58), (34, 61), (48, 62), (62, 61), (76, 58), (83, 47))): s = -1 if i < 3 else 1; q.lump(z=4 - abs(i - 3) * .6).limb(S('b79be6', '3a2a78'), *curve((38 + i * 3.4, 38, 4.4), ((48 + (a - 48) * .62), 47, 3.6), (a, e, 2.4), (a + s * 4, e - 5, 1.4), (a + s * 1, e - 8, .7)))
    eye(q, 40.4, 32, 4.4, '5a2a90'); eye(q, 55.6, 32, 4.4, '5a2a90'); smile(q, 48, 35.4, 3.6, 1.5); blush(q, 34.8, 36.6, 3.2, 2); blush(q, 61.2, 36.6, 3.2, 2)
    for x, y, r in ((87, 38, 3.4), (91, 31, 2.2), (6, 38, 2.8), (10, 31, 1.8)): spots(q, x, y, r, r, lambda u, v, o: '3a2c64' if v > -.3 or u > .1 else '6a5aa0')


@creature
def moonray(q):
    moon = S('fff0b4', '6a5a9a'); marks = ((50, 13, 5), (50, 51, 5), (37, 21, 3.6), (37, 43, 3.6), (61, 24, 3), (61, 40, 3))

    def paint(x, y):
        for i, (a, e, r) in enumerate(marks):
            if math.hypot(x - a, y - e) < r and math.hypot(x - a - r * .55, y - e + r * .2) > r * .82: return moon
    g = q.lump(z=3, gloss=.35, paint=paint, tex=folds(.14, 0, 12, 30)); c = S('5d86c4', '1c1a58'); g.slab(c, curve((18, 32), (27, 19), (44, 6), (62, 3), (61, 16), (70, 32), (61, 48), (62, 61), (44, 58), (27, 45), (18, 32), n=5), rise=5, wide=9, belly=5); g.ball(S('6d97d4', '1c1a58'), 38, 32, 19, 9.5, z=2)
    q.lump(z=2).limb(S('4a70b0', '1c1a58'), *curve((68, 32, 3), (80, 29, 1.9), (90, 34, 1.2), (95, 41, .6))); eye(q, 26, 25.4, 4, '2a3a90'); eye(q, 26, 38.6, 4, '2a3a90'); q.line(curve((20, 28.6), (18.4, 32), (20, 35.4)), '26306a', 1); blush(q, 31.6, 24, 2, 2.2, 'ff8ab0'); blush(q, 31.6, 40, 2, 2.2, 'ff8ab0'); star(q, 80, 12, 2.2); star(q, 84, 52, 1.6)


@creature
def nautilus(q):
    red = S('dd7046', '5a1c3c'); face = S('fffaf0', '8a7a90', 'ffffff'); shell = q.lump(z=5, gloss=.35, paint=lambda x, y: face if math.hypot(x - 56, y - 28) < 13.4 else red if math.sin(math.atan2(y - 28, x - 56) * 9 + math.hypot(x - 56, y - 28) * .16) > .15 else None); shell.ball(S('fbe6c4', '6a3a4a'), 56, 28, 25, 23); q.lump(z=4).limb(S('fbe6c4', '6a3a4a'), *curve((46, 47, 7), (34, 48, 8), (28, 44, 7)))
    ring = q.lump(z=27, gloss=.6); ring.limb(S('e6b450', '6a341c', 'fffbd8'), *[(56 + math.cos(rad(a)) * 14, 28 + math.sin(rad(a)) * 13.4, 1.6) for a in range(0, 361, 12)])
    for i in range(12): a = rad(i * 30); q.line([(56 + math.cos(a) * 9.6, 28 + math.sin(a) * 9.4), (56 + math.cos(a) * 11.4, 28 + math.sin(a) * 11.2)], '5a3a4a' if i % 3 else 'c0452e', 1)
    q.line([(56, 28), (56 + math.cos(rad(168)) * 5.6, 28 + math.sin(rad(168)) * 5.6)], '3a2440', 1.8); q.line([(56, 28), (56 + math.cos(rad(-96)) * 9, 28 + math.sin(rad(-96)) * 9)], '3a2440', 1.2); spots(q, 56, 28, 1.4, 1.4, lambda u, v, o: 'c0452e')
    q.lump(z=7, gloss=.3).ball(S('f4bd98', '6a2c4c'), 28, 42, 11.6, 10)
    for i in range(5): q.lump(z=6 + i % 2).limb(S('f0ac88', '6a2c4c'), *curve((21 + i * 2, 45 + i, 2.5), (12 + i * 2.6, 45 + i * 3.4, 1.9), (5 + i * 5, 50 + i * 2.6, 1.4), (4 + i * 6.4, 46 + i * 3.8, .7)))
    eye(q, 25, 39, 4.8, '8a4a2a'); blush(q, 32.6, 45.6); smile(q, 24.6, 47, 3.6, 1.4)


@creature
def betta(q):
    fan(q, 1, 'd04aa6', 'ffb04e', 52, 32, -58, 58, 37, 7, .14, step=7, band=.80, squash=.98); fan(q, 2, '8c4cd0', 'f489c8', 44, 28, -128, -40, 25, 5, .16, step=9, band=.76); fan(q, 2, '8c4cd0', 'f489c8', 42, 36, 40, 128, 25, 5, .16, step=9, band=.76)
    teal = S('38b6bc', '1c1a5a'); g = q.lump(z=6, gloss=.45, tex=plates(.45, 3.4, 3.2), paint=lambda x, y: teal if x > 38 + math.sin(y * .5) * 2 else None); g.limb(S('ee79ba', '4a1a68'), *curve((22, 33, 8.4), (33, 32, 11.4), (47, 32, 8.6), (57, 32, 4.4))); fan(q, 9, 'f59ad0', 'ffe0a0', 37, 36, 30, 118, 13, 4, step=13)
    eye(q, 25.4, 30.6, 5, '4a3ab0'); q.line([(19.6, 27.6), (17.4, 24.6)], '3a1244', 1); q.line([(22, 25.6), (21, 22.4)], '3a1244', 1); q.line([(25, 24.8), (25.4, 21.6)], '3a1244', 1); blush(q, 30.6, 37); smile(q, 18.4, 36.8, 3.6, 1.4); [star(q, x, y, r, 'fff0b0') for x, y, r in ((82, 20, 1.8), (86, 38, 1.6), (72, 52, 1.6))]


@creature
def snail(q):
    band = S('4ab4b0', '1c3a5a'); pot = q.lump(z=5, gloss=.6, paint=lambda x, y: band if 28 < y < 33.6 and int(x + (4 if 30.6 < y else 0)) % 8 < 5 else None); pot.ball(S('f0c070', '7a3a2c'), 55, 29, 22, 19); pot.ball(S('f0c070', '7a3a2c'), 55, 44, 15, 5)
    q.lump(z=7, gloss=.5).limb(S('eeb862', '7a3a2c'), *curve((74, 34, 5), (82, 27, 3.8), (85, 17, 3), (89, 13, 3))); q.lump(z=4, gloss=.5).limb(S('c07a3c', '5a2434'), *curve((37, 18, 2.4), (25, 20, 2.4), (26, 34, 2.4), (37, 38, 2.4)))
    q.lump(z=10, gloss=.5).ball(S('d08a44', '5a2434'), 55, 11.5, 10, 3.8); q.lump(z=12, gloss=.6).ball(S('e8557a', '5a1c4a'), 55, 6.4, 3.4)
    s = S('c3a6dc', '4a2a72'); q.lump(z=3, tex=hide(.3, 5, 9, 4)).limb(s, *curve((19, 53, 7.4), (36, 56, 7), (60, 57, 6.4), (78, 58.6, 3), (88, 60, 1))); h = q.lump(z=8); h.limb(s, *curve((22, 54, 7.4), (17, 45, 7.6))); h.limb(s, (13, 40, 2.4), (9, 30, 2)); h.limb(s, (21, 40, 2.4), (23, 30, 2))
    eye(q, 8.6, 27.6, 4, '7a3a90'); eye(q, 23.6, 27.6, 4, '7a3a90'); smile(q, 16, 47, 5, 1.8); blush(q, 11.4, 46.6, 2, 1.4); blush(q, 21.4, 46.6, 2, 1.4)
    [q.line(curve((87 + i * 3, 9), (85 + i * 3, 5), (88 + i * 3, 1)), ('ffffff', 'dfe8f4')[i], 1.2) for i in range(2)]; spots(q, 48, 21, 3.4, 2, lambda u, v, o: 'fff4cc')


# ---- rare ------------------------------------------------------------------------------------------------------------------------------
@creature
def angler(q):
    c = S('3f8c90', '16184a', 'd8ffe4'); g = q.lump(z=4, tex=hide(.55, 5, 7, 4), gloss=.3, paint=lambda x, y: S('9cd2b8', '1c3a5a') if y > 45 + math.sin(x * .3) * 1.4 else None); g.ball(c, 50, 36, 28, 23.5); fan(q, 1, '2f7480', '8fe0c8', 74, 36, -46, 46, 22, 4, step=11); fan(q, 2, '2f7480', '8fe0c8', 56, 17, -118, -38, 15, 4, step=11); fan(q, 24, '4c9c9c', 'a8ecd0', 60, 42, -10, 74, 14, 4, step=12)
    q.lump(z=25).slab(S('5a1c3e', '14081e'), curve((27, 41), (38, 39), (52, 41), (50, 49), (38, 52), (28, 48), (27, 41), n=4), rise=.6); [q.lump(z=27).slab(S('fff6dc', '8a7a90', 'ffffff'), [(30 + i * 5, 39.6), (34 + i * 5, 39.6), (32 + i * 5, 45)], rise=.8) for i in range(4)]; [q.lump(z=27).slab(S('fff6dc', '8a7a90', 'ffffff'), [(33 + i * 5, 51.4), (37 + i * 5, 51.4), (35 + i * 5, 46.6)], rise=.8) for i in range(3)]
    eye(q, 36, 29.6, 6.6, 'c08a2a', .5); q.line([(29, 22.4), (41, 21.4)], '173a4c', 1.6); blush(q, 48, 36, 3.2, 2, 'ff8a90', .5)
    cap = q.lump(z=12, tex=folds(.4, 60, 5, 14)); cap.slab(S('6a7ae0', '1c1a5a'), curve((38, 17), (46, 5), (62, 2), (78, 9), (72, 14), (64, 14), (57, 20), (46, 20), (38, 17), n=4), rise=4, belly=3); q.lump(z=15).limb(S('fff6ec', '6a6a9a', 'ffffff'), *curve((36, 19, 2.6), (47, 21.6, 2.8), (59, 21, 2.6))); q.lump(z=16).ball(S('fff6ec', '6a6a9a', 'ffffff'), 79, 10.6, 3.8); star(q, 56, 10, 1.7, 'fff0a0')
    q.line(curve((40, 17), (32, 5), (20, 2), (13, 9)), '7ac0b0', 1.4); glow(q, 13, 15, 15, 'ffe27a'); q.lump(z=9, gloss=.6).ball(S('ffd34e', 'a0501c', 'fffde0'), 13, 15, 5.6)


@creature
def oarfish(q):
    pts = curve((15, 27, 8), (27, 22, 8.6), (39, 29, 8.4), (49, 41, 8), (61, 46, 7.4), (72, 37, 6.4), (79, 25, 5), (89, 19, 2)); blue = S('6f9ed0'); crest = []
    g = q.lump(z=5, gloss=.7, tex=plates(.3, 3, 3), paint=lambda x, y: blue if noise(x * .5, y * .5, 2) > .72 and x > 24 else None); g.limb(S('d5e4f0', '363a78', 'ffffff'), *pts)
    for i in range(4, len(pts) - 4, 5): x, y, r = pts[i]; X, Y, _ = pts[i + 3]; a = math.degrees(math.atan2(Y - y, X - x)) - 90; crest.append((x + math.cos(rad(a)) * (r + 7 + 1.5 * math.sin(i)), y + math.sin(rad(a)) * (r + 7 + 1.5 * math.sin(i))))
    q.lump(z=3, tex=lambda x, y: -.5 if int(x * 1.1 + y * .3) % 4 == 0 else .2, paint=lambda x, y: None).slab(S('f25a4c', '6a1238', 'ffe0b0'), crest + [(p[0], p[1]) for p in pts[::-4]], rise=1.2)
    for i in range(4): x = 13 + i * 3.4; q.lump(z=4).limb(S('f25a4c', '6a1238', 'ffe0b0'), *curve((x, 21, 1.8), (x - 1 - i * .4, 12, 1.4), (x + 3 - i * 3, 4 + i, 1.2), (x + 7 - i * 4, 2 + i * 1.6, 1.8)))
    for s in (0, 1): q.line(curve((20, 34), (17 - s * 5, 44), (20 - s * 7, 53 + s * 2)), 'f25a4c', 1.3); q.lump(z=6).ball(S('f7806c', '6a1238'), 20 - s * 7, 55 + s * 2, 2.4, 3)
    eye(q, 15.6, 25.6, 5, '3a4aa0'); blush(q, 21.6, 31); smile(q, 11, 32.6, 3.6, 1.4)


@creature
def umbrella(q):
    c = S('c9527c', '3a1050'); rib = lambda x, y: -.75 if (math.degrees(math.atan2(y - 6, x - 48)) % 22) < 3.4 else .12; pale = S('f49ab4', '4a1a5a'); w = q.lump(z=4, tex=rib, gloss=.25, paint=lambda x, y: pale if math.hypot((x - 48) * .82, y - 6) > 36.5 else None)
    edge = [];  n = 6
    for i in range(n * 8 + 1): t = i / (n * 8); a = math.pi * (1 - t); R = 42 - 5.4 * abs(math.sin(math.pi * n * t)); edge.append((48 + math.cos(a) * R * 1.04, 47 - math.sin(a) * R * .60 + 5.4 * abs(math.sin(math.pi * n * t)) * .2 + 3 * math.sin(math.pi * t) + 2))
    top = [(48 + math.cos(rad(a)) * 42, 44 - math.sin(rad(a)) * 36) for a in range(0, 181, 9)]
    skirt = [(48 - 42 + 84 * i / 48, 45 + 6 * abs(math.sin(math.pi * 6 * i / 48))) for i in range(49)]; w.slab(c, top + skirt, rise=9, wide=22, belly=4)
    for s in (-1, 1): q.lump(z=3).slab(S('e0709a', '3a1050'), [(48 + s * 6, 12), (48 + s * 20, 1), (48 + s * 17, 15)], belly=1)
    for i in range(7): x = 6 + i * 14; q.lump(z=5, gloss=.6).ball(S('ffd878', '8a3a4a'), x, 46.5, 2.2)
    h = q.lump(z=2, gloss=.4); h.limb(S('f0a8be', '4a1a5a'), *curve((48, 48, 3), (48, 57, 2.6), (52, 62, 2.2), (57, 59, 1.8)))
    for s in (-1, 1): q.lump(z=1).limb(S('e0709a', '3a1050'), *curve((48 + s * 9, 48, 2.4), (48 + s * 12, 55, 1.9), (48 + s * 9, 61, 1)))
    eye(q, 38, 30, 6, '4ab0d8'); eye(q, 58, 30, 6, '4ab0d8'); smile(q, 48, 36, 5, 1.8); blush(q, 30, 37, 3.2, 2); blush(q, 66, 37, 3.2, 2); [q.line([(x, y), (x - 1.5, y + 4)], 'a8dcf8', 1.2) for x, y in ((10, 6), (22, 1), (80, 3), (90, 12), (3, 22))]


@creature
def isopod(q):
    c = S('b9add2', '322a62'); g = q.lump(z=4, gloss=.3, tex=lambda x, y: -.9 if (x + abs(y - 32) * .30) % 9 < 1.4 else .15); g.limb(c, *curve((20, 38, 10), (36, 32, 15.6), (56, 33, 15), (74, 40, 9.4), (82, 44, 5)))
    for i in range(6): X = 26 + i * 9; q.lump(z=2).limb(S('8a80aa', '322a62'), *curve((X, 45, 2.2), (X - 3, 53, 1.8), (X + 1, 60, 1.1)))
    for s in (0, 1): q.line(curve((15 + s * 5, 30), (8 + s * 6, 18), (3 + s * 10, 11)), 'cdbfe2', 1.3)
    hat = q.lump(z=17, gloss=.2); hat.ball(S('3f62b8', '14143c'), 24, 25.5, 11, 6.4, a=-12); hat.slab(S('23346e', '0c0c2a'), curve((11, 31), (19, 25.6), (34, 24), (30, 28.6), (18, 32.6), (11, 31), n=3), rise=1.4, z=3); q.lump(z=24, gloss=.6).ball(S('ffd45e', '8a3a24'), 22, 23.6, 2.4, 2)
    q.lump(z=8).limb(S('7a4428', '2a1024'), *curve((36, 18, 1.8), (48, 34, 1.8), (62, 46, 1.8))); m = q.lump(z=19, tex=weave(.3, 0, 4, 1.6)); m.slab(S('bb7a42', '4a1c24'), [(46, 32), (70, 32), (71, 50), (45, 50)], rise=2, belly=2); q.lump(z=22, tex=weave(.3, 0, 4, 1.6)).slab(S('d49454', '4a1c24'), [(45, 31), (71, 31), (69, 40), (47, 40)], rise=1.6); q.lump(z=25, gloss=.6).ball(S('ffd45e', '8a3a24'), 58, 40, 2.4)
    q.lump(z=17).slab(S('fffaf0', '8a7a98', 'ffffff'), [(50, 24), (66, 21), (69, 33), (52, 35)], rise=.8); spots(q, 63, 26.4, 1.7, 1.7, lambda u, v, o: 'e8455a'); q.line([(53.4, 28), (59, 27)], '8a7a98', 1)
    eye(q, 18.6, 38, 5.4, 'b0862a'); blush(q, 26.6, 43); smile(q, 15, 45.2, 3.4, 1.2)


@creature
def uncle(q):
    pale = S('c9e2ea', '2a3a78', 'ffffff'); g = q.lump(z=5, tex=plates(.55, 5, 4.4), gloss=.25, paint=lambda x, y: pale if noise(x * .32, y * .32, 7) > .70 and x > 36 else None); c = S('4a84b8', '16184e', 'e8f6f0'); g.limb(c, *curve((22, 34, 10.6), (38, 32, 16), (56, 33, 13), (72, 34, 7.4), (78, 34, 6)))
    fan(q, 3, '3a6ca2', 'a6d2e4', 78, 34, -58, 58, 17, 4, step=11)
    for x, y, a, z in ((40, 46, 78, 8), (56, 44, 66, 8), (46, 18, -78, 2), (60, 21, -62, 2)): q.lump(z=z).limb(S('3f76ac', '16184e'), (x, y, 3.8), (x + math.cos(rad(a)) * 6, y + math.sin(rad(a)) * 6, 4)); fan(q, z - .5, '3a6ca2', 'a6d2e4', x + math.cos(rad(a)) * 5, y + math.sin(rad(a)) * 5, a - 44, a + 44, 9.6, 3, step=16)
    w = S('f8f6ee', '7a7a9c', 'ffffff'); beard = q.lump(z=14, tex=strands(.8, 3.4, 14, 2)); [beard.limb(w, *curve((15 + i * 3.2, 43, 3.4), (14 + i * 2.8, 51, 2.8), (17 + i * 1.8, 59 - abs(i - 2) * 2.4, .9))) for i in range(5)]; [beard.limb(w, *curve((19, 41.6, 2.6), (12 + s * 14, 41 + s, 2.4), (8 + s * 22, 45, 1))) for s in (0, 1)]
    q.lump(z=16, tex=strands(.6, 3, 10, 5)).limb(w, *curve((15, 23.4, 1.8), (22, 20.6, 2.8), (31, 22, 1.6))); eye(q, 22.6, 30.6, 5.2, '4a6a8a')
    q.line([(22.6 + math.cos(rad(a)) * 7.4, 30.6 + math.sin(rad(a)) * 7.2) for a in range(0, 361, 20)], 'e6b84e', 1.2); q.line([(30, 30), (38, 27.6)], 'e6b84e', 1.2); blush(q, 32, 38)


@creature
def carpenter(q):
    belly = S('eef6fa', '4a5a92', 'ffffff'); g = q.lump(z=4, gloss=.35, paint=lambda x, y: belly if y > 40.5 - (x - 40) * .10 else None); c = S('5596d2', '14205a'); g.limb(c, *curve((26, 33, 9), (42, 32, 13.4), (60, 32, 9.6), (77, 30, 4.2)))
    q.lump(z=1).slab(S('4684c2', '14205a'), curve((75, 31), (88, 10), (94, 8), (88, 28), (93, 47), (88, 46), (75, 31), n=4), rise=2.4); q.lump(z=2).slab(S('4684c2', '14205a'), [(42, 21), (58, 3), (62, 6), (62, 25)], rise=2.4); q.lump(z=9).slab(S('4684c2', '14205a'), [(40, 40), (54, 58), (60, 56), (55, 40)], rise=2.4)
    h = q.lump(z=10, gloss=.4); h.limb(S('5f9fda', '14205a'), *curve((19, 13, 6.2), (17.4, 24, 7), (17, 33, 7.6), (17.4, 42, 7), (19, 53, 6.2)))
    eye(q, 19.4, 13, 5, '2a5ab0'); eye(q, 19.4, 53, 5, '2a5ab0'); q.line(curve((25.6, 27), (29, 33), (25.6, 39)), '173064', 1.4); blush(q, 22, 24, 1.8, 2.8); blush(q, 22, 42, 1.8, 2.8)
    q.lump(z=16, tex=weave(.3, 90, 4, 1.4)).slab(S('a8683a', '3a1424'), [(43, 17.4), (50, 17.4), (54, 47), (47, 48)], rise=1.4); q.lump(z=19, gloss=.6).slab(S('ffd45e', '8a3a24'), [(46, 30), (53, 29), (53.6, 36), (47, 37)], rise=1.4)
    q.lump(z=19).limb(S('c88a4c', '4a1c24'), (57, 40, 1.7), (68, 27, 1.7)); q.lump(z=21, gloss=.7).slab(S('c5ced8', '2c3458', 'ffffff'), [(62, 24), (70, 31), (75, 26), (67, 18)], rise=2.4)
    [q.line([(28 + i * 3, 34 + i * 2.4), (33 + i * 3, 36.4 + i * 2.4)], 'e8eef4', 1) for i in range(2)]


# ---- special ---------------------------------------------------------------------------------------------------------------------------
@creature
def manta(q):
    c = S('3546a8', '0e0c3c', 'c4d4ff'); deep = S('5a3aa8', '0e0c3c', 'e0c4ff'); g = q.lump(z=4, gloss=.3, paint=lambda x, y: deep if noise(x * .10, y * .10, 9) > .56 else None, tex=folds(.3, 0, 9, 24)); g.slab(c, curve((20, 32), (32, 20), (46, 6), (66, 0), (78, 3), (64, 18), (72, 32), (64, 46), (78, 61), (66, 64), (46, 58), (32, 44), (20, 32), n=5), rise=6, wide=11, belly=6); g.ball(S('4256c0', '0e0c3c', 'c4d4ff'), 42, 32, 20, 11, z=3)
    for s in (-1, 1): q.lump(z=6).limb(S('4256c0', '0e0c3c', 'c4d4ff'), *curve((27, 32 + s * 7, 4), (17, 32 + s * 10, 3), (11, 32 + s * 6, 1.6)))
    q.lump(z=2).limb(S('3546a8', '0e0c3c', 'c4d4ff'), *curve((70, 32, 2.8), (82, 28, 1.7), (92, 34, 1), (96, 44, .6)))
    dots = [(66, 9), (54, 15), (46, 24), (58, 30), (46, 41), (54, 50), (66, 56)]; [q.line([a, e], '8fa6ff', 1) for a, e in zip(dots, dots[1:])]; [star(q, x, y, r, 'fff4c4') for (x, y), r in zip(dots, (2.6, 2, 2.4, 3, 2.2, 2, 2.4))]; [spots(q, x, y, .9, .9, lambda u, v, o: 'cfdcff') for x, y in ((38, 17), (60, 20), (36, 47), (63, 42), (52, 36), (72, 7), (70, 60), (50, 9))]
    eye(q, 29, 24.6, 4, '6a5ae0'); eye(q, 29, 39.4, 4, '6a5ae0'); q.line(curve((22.6, 28.6), (20.8, 32), (22.6, 35.4)), '0e0c3c', 1.2); blush(q, 34.6, 24, 1.9, 2.2, 'ff8ac8'); blush(q, 34.6, 40, 1.9, 2.2, 'ff8ac8')


@creature
def receipt(q):
    paper = S('f8e8c2', '6a4a5c', 'ffffff'); ink = S('54406a', '1c1034'); red = S('e0503c', '5a1030'); rows = ((21.5, 34, 52), (27, 37, 60), (32.5, 38, 53), (38, 37, 60), (43.5, 36, 50))

    def print_(x, y):
        if math.hypot(x - 62, y - 40) < 5.4 and math.hypot(x - 62, y - 40) > 3.4 or abs(x - 62 - (y - 40)) < .8 and math.hypot(x - 62, y - 40) < 3.6: return red
        for Y, a, e in rows:
            if abs(y - Y) < 1.1 and a < x < e and int(x * 1.0) % 7 != 6: return ink
    g = q.lump(z=4, gloss=.15, tex=folds(.28, 90, 9, 30), paint=print_); g.slab(paper, curve((11, 33), (19, 21), (32, 13), (50, 11), (64, 18), (72, 30), (64, 45), (50, 53), (32, 51), (19, 44), (11, 33), n=5), rise=5, wide=12, belly=5)
    tail = [(70, 30), (80, 11)] + [(80 + (i % 2) * 5 + 3 * math.sin(i), 11 + i * 4.6) for i in range(1, 9)] + [(80, 52)]; q.lump(z=2, tex=folds(.4, 0, 5, 14)).slab(S('edd29c', '6a4a5c'), tail, rise=1.6)
    q.lump(z=2, tex=lambda x, y: -.4 if int(x) % 4 == 0 else .1).slab(S('edd29c', '6a4a5c'), [(34, 15)] + [(36 + i * 3.4, 6 - (i % 2) * 3.4 - i * .3) for i in range(7)] + [(62, 18)], rise=1.4); fan(q, 9, 'f2dcae', 'fff6dc', 33, 40, 34, 112, 14, 4, step=14)
    eye(q, 22.6, 29, 5.4, '8a5a2a'); blush(q, 27.4, 38); smile(q, 16.6, 38, 3.6, 1.3)


@creature
def mirror(q):
    def one(z, y, sg, body, fin_, light, dx, pale):
        g = q.lump(z=z, gloss=.9 * (1 if not pale else .2), tex=plates(.4, 3.4, 3), paint=lambda x, Y: S('ffffff', body, 'ffffff') if (x - (Y - y) * .8 - dx) % 17 < 3 and not pale else None); g.limb(S(body, *light), *curve((22 + dx, y, 6), (35 + dx, y - sg * .6, 9.4), (50 + dx, y, 7.4), (64 + dx, y, 3))); fan(q, z - 1, fin_, mix(fin_, 'ffffff', .6), 62 + dx, y, -46, 46, 19, 3, .2, step=11); a0, a1 = (-126, -44) if sg > 0 else (44, 126); fan(q, z - 1, fin_, mix(fin_, 'ffffff', .6), 42 + dx, y - sg * 6, a0, a1, 12, 4, step=11)
    one(6, 18, 1, 'd8ecf4', '6fcfdc', ('3a4488', 'ffffff'), 0, False); one(3, 49, -1, '7793c8', '4f74ae', ('242a66', 'b8d4f0'), 7, True)
    q.line([(4 + i * 1.0, 33.4 + math.sin(i * .55) * .8) for i in range(88)], 'bff0f6', 1.2); q.line([(16 + i, 36 + math.sin(i * .5) * .6) for i in range(30)], '8ed0e4', 1); q.line([(56 + i, 31 + math.sin(i * .5) * .6) for i in range(22)], 'e6fbff', 1)
    eye(q, 25.6, 16.6, 4.9, '3a90b0'); smile(q, 20, 22.6, 3.4, 1.3); blush(q, 31, 22.4); shut(q, 33, 50, 3.6, False, '1e2658'); smile(q, 27.4, 46, 3.2, -1.2, '1e2658')


@creature
def sailfish(q):
    def dusk(x, y): return S('ffd66a', '8a2a3a') if y < 9 else S('ffa24c', '7a1c3e') if y < 16 else S('f56a56', '5a144a') if y < 23 else S('b04a9e', '2c1050')
    s = q.lump(z=2, paint=dusk, tex=lambda x, y: -.6 if (x + y * .22) % 6 < 1.2 else .15); s.slab(S('f56a56'), [(24, 34)] + [(26 + i * 6.2, 13 - 11 * math.sin(math.pi * min(1, (i + 1.2) / 8.6)) + (2.6 if i % 2 else 0)) for i in range(8)] + [(72, 22), (68, 36)], rise=1.6); spots(q, 50, 15, 5.4, 5.4, lambda u, v, o: 'fff4c8' if math.hypot(u, v) < .72 else 'ffe08a')
    back, side = S('5a55b8', '140e44'), S('f7dca8', '7a3a5a'); g = q.lump(z=6, gloss=.5, paint=lambda x, y: back if y < 35.4 else side if y > 41.6 else None); g.limb(S('ee8458', '5a144a'), *curve((23, 40, 6.4), (36, 39, 10), (54, 39, 8.4), (70, 38, 4), (76, 37.4, 2.6))); g.limb(S('ffd978', '7a3a3a'), (19, 39.4, 3), (0, 35.6, .7))
    q.lump(z=3).slab(S('5a55b8', '140e44'), curve((74, 38), (87, 19), (93, 17), (84, 37), (93, 58), (87, 57), (74, 38), n=4), rise=2); fan(q, 9, 'ffb060', 'fff0b8', 40, 44, 26, 96, 15, 4, step=13); eye(q, 26.6, 37.4, 5, '7a3a90'); blush(q, 33, 43.4); smile(q, 22, 44, 3.4, 1.3); [star(q, x, y, r, 'fff6c8') for x, y, r in ((36, 11, 1.7), (64, 13, 1.9), (59, 24, 1.4))]


@creature
def dragon(q):
    violet = S('8a5ae0', '1c1050', 'f0d8ff'); path = curve((24, 21, 9), (36, 23, 8.6), (45, 34, 9), (56, 46, 8.8), (70, 45, 7.6), (78, 34, 6), (73, 24, 4.6), (64, 24, 3)); c = S('38bcae', '10204e', 'dcffe4'); belly = S('d8f8d4', '1c4a6a', 'ffffff')
    g = q.lump(z=5, gloss=.45, tex=plates(.45, 3.6, 3.2), paint=lambda x, y: violet if noise(x * .12, y * .16, 4) > .60 and x > 36 else None); g.limb(c, *path); g.limb(c, *curve((23, 22, 8), (14, 26, 5.4), (9, 27, 4.4)))
    edge = []
    for i in range(12, len(path) - 6, 6): x, y, r = path[i]; X, Y, _ = path[i + 3]; a = math.degrees(math.atan2(Y - y, X - x)) - 90; edge.append((x, y, r, a))
    for i, (x, y, r, a) in enumerate(edge): q.lump(z=3, paint=lambda x_, y_, i=i: None).slab(S(('7af0b0', '6adfe0', 'a08af8', 'f08ae0')[i % 4], '1c1a5a', 'ffffff'), [(x + math.cos(rad(a - 50)) * r * .9, y + math.sin(rad(a - 50)) * r * .9), (x + math.cos(rad(a - 12)) * (r + 9), y + math.sin(rad(a - 12)) * (r + 9)), (x + math.cos(rad(a + 50)) * r * .9, y + math.sin(rad(a + 50)) * r * .9)], rise=1.6)
    k = q.lump(z=9, gloss=.4); [k.limb(S('f7809a', '6a1448', 'fff0e0'), *curve(*p)) for p in (((26, 14, 2.4), (27, 7, 1.9), (22, 1, 1.1)), ((27, 8, 1.7), (33, 3, 1)), ((33, 15, 2.4), (39, 8, 1.9), (39, 1, 1.1)), ((38, 9, 1.7), (46, 6, 1)))]
    for s in (0, 1): q.line(curve((9, 28), (4 - s, 36 + s * 2), (9 + s * 5, 43 + s * 4), (6 + s * 7, 49 + s * 5)), 'ffe08a', 1.3)
    m = q.lump(z=4); [m.tuft(S('7af0b0', '1c4a6a', 'ffffff'), 32 + i * 2.6, 17 + i * 3, 10 - i, 212 + i * 36 - 180, 2.6) for i in range(4)]
    eye(q, 21.6, 20, 5.2, 'e0903a'); blush(q, 27.4, 27, 3.2, 1.9, 'ff6f9a', .6); smile(q, 13.6, 30, 4, 1.4); q.lump(z=11).limb(S('48ccba', '10204e', 'dcffe4'), *curve((42, 40, 3), (34, 42, 2.6), (27, 36, 2.4), (24, 32, 2))); [star(q, x, y, r, 'e8ffe8') for x, y, r in ((88, 12, 2.2), (54, 10, 1.7), (90, 48, 1.7), (60, 60, 1.5))]
    for i in range(4): x, y, r = path[30 + i * 12]; spots(q, x, y + r * .3, 1.5, 1.5, lambda u, v, o: 'fff6c8')


@creature
def oyster(q):
    rib = lambda cy: (lambda x, y: -.7 if (math.degrees(math.atan2(y - cy, x - 48)) % 14) < 3 else .15); up = q.lump(z=2, tex=rib(44), gloss=.3); top = [(48 + math.cos(rad(a)) * (37 - 3 * abs(math.sin(rad(a * 6.4)))), 37 - math.sin(rad(a)) * (30 - 2.4 * abs(math.sin(rad(a * 6.4))))) for a in range(0, 181, 5)]; up.slab(S('8a72c8', '20104a', 'f0dcff'), top, rise=6, wide=10, belly=3)
    q.lump(z=6, gloss=.5).ball(S('f6bcd4', '6a2a6a', 'ffffff'), 48, 36, 31, 9.6); q.lump(z=5).ball(S('d98ab8', '4a1a5a'), 48, 30, 28, 9)
    lo = q.lump(z=12, tex=rib(28), gloss=.3); low = [(48 + math.cos(rad(a)) * (39 - 3 * abs(math.sin(rad(a * 6.4)))), 41 + math.sin(rad(a)) * (21 - 2 * abs(math.sin(rad(a * 6.4))))) for a in range(0, 181, 5)]; lo.slab(S('7a62ba', '20104a', 'f0dcff'), low, rise=6, wide=10, belly=4); lo.limb(S('a68ede', '20104a', 'ffffff'), *curve((9, 41, 2), (28, 43, 2.4), (48, 43.6, 2.4), (68, 43, 2.4), (87, 41, 2)))
    glow(q, 48, 31, 17, 'fff4e0', .5); q.lump(z=15, gloss=1.1).ball(S('f7f1f8', '8a7ab8', 'ffffff'), 48, 31, 9.6)
    gold = S('ffcf4e', '8a3a24', 'fffbd8'); cr = q.lump(z=16, gloss=.7); cr.slab(gold, [(33, 12), (30, -1), (38, 5), (42, -4), (48, 3.6), (54, -4), (58, 5), (66, -1), (63, 12)], rise=2.4, belly=1.6); cr.limb(gold, *curve((33, 12.4, 2), (48, 14, 2.2), (63, 12.4, 2))); [q.lump(z=21, gloss=.9).ball(S(c, '3a0c3a'), x, y, 1.9) for x, y, c in ((40, 9.4, 'f04a6a'), (48, 9.8, '3ac8a8'), (56, 9.4, 'f04a6a'))]
    eye(q, 34, 50, 4.4, '6a3a9a'); eye(q, 62, 50, 4.4, '6a3a9a'); q.line([(29, 45.4), (38.6, 45.8)], '20104a', 1.6); q.line([(67, 45.4), (57.4, 45.8)], '20104a', 1.6); smile(q, 48, 52.6, 6, 1.8); blush(q, 28, 55.4, 2.8, 1.7); blush(q, 68, 55.4, 2.8, 1.7)


# ---- litter ----------------------------------------------------------------------------------------------------------------------------
@creature
def invoice(q):
    ink, red = S('6a5a80', '1c1034'), S('e0503c', '5a1030')

    def print_(x, y):
        if 46 < x < 68 and 38 < y < 48 and (x < 48 or x > 66 or y < 40 or y > 46 or int(x) % 4 < 2 and 41.5 < y < 44.5): return red
        for i in range(5):
            if abs(y - 14 - i * 5.4) < 1.1 and 34 < x < (60, 54, 62, 50, 44)[i] and int(x) % 8 != 7: return ink
    q.lump(z=3, gloss=.3, tex=folds(.7, 30, 8, 22, 3), paint=print_).slab(S('dfe0cc', '3a4a6a'), curve((29, 7), (48, 4), (68, 8), (70, 26), (67, 44), (72, 58), (56, 55), (42, 60), (28, 56), (31, 36), (27, 20), (29, 7), n=4), rise=3, wide=8, belly=3); [q.lump(z=9, gloss=.9).ball(S('9ad8f0', '2a5a90', 'ffffff'), x, y, r, r * 1.2) for x, y, r in ((36, 60, 2), (62, 61, 2.4), (72, 48, 1.6))]


@creature
def tin(q):
    lab = S('d8553c', '4a1030'); g = q.lump(z=3, gloss=.9, tex=lambda x, y: -.45 if int(y) % 5 == 0 else .1, paint=lambda x, y: lab if 27 < y < 46 and not 34 < y < 39 else None); g.slab(S('b8c4d0', '2a305a', 'ffffff'), curve((28, 18), (48, 20), (69, 17), (67, 34), (70, 53), (48, 57), (27, 54), (31, 36), (28, 18), n=4), rise=6, wide=12, belly=6); q.lump(z=9, gloss=.9).ball(S('8a98a8', '1c2048', 'ffffff'), 48, 18, 21, 5); q.lump(z=12).ball(S('4a5470', '0c0e2a'), 48, 18, 17, 3.4)
    q.lump(z=8, gloss=.9).slab(S('cdd8e2', '2a305a', 'ffffff'), curve((66, 16), (72, 5), (84, 3), (88, 11), (80, 14), (72, 20), (66, 16), n=4), rise=2, belly=2); q.lump(z=11).ball(S('f8f0dc', '6a4a5a'), 48, 36.5, 6, 5); spots(q, 48, 36.5, 2, 1.6, lambda u, v, o: '3f74b4')


@creature
def boot(q):
    c = S('9a5a3a', '2a0e24'); g = q.lump(z=4, gloss=.35, tex=hide(.4, 6, 9, 3)); g.slab(c, curve((36, 6), (56, 5), (57, 22), (58, 34), (70, 40), (78, 48), (77, 56), (56, 57), (37, 56), (35, 38), (37, 22), (36, 6), n=4), rise=6, wide=11, belly=4); q.lump(z=8).limb(S('3a2430', '10060e'), *curve((36, 58, 2.6), (56, 59.4, 2.6), (78, 57.6, 2.4))); q.lump(z=9).limb(S('c08050', '4a1c24'), *curve((35, 8, 2.6), (46, 9.4, 2.6), (57, 7.6, 2.6)))
    for i in range(4): q.line([(52, 18 + i * 5), (60 + i, 20 + i * 5)], 'f0d8a8', 1.4)
    q.lump(z=11).limb(S('4aa07a', '14305a'), *curve((40, 6, 2), (32, 14, 2.2), (31, 26, 1.8), (27, 33, 1))); q.lump(z=11, gloss=.6).ball(S('f4d3c0', '6a3a5a'), 66, 42, 4, 3.2)


# ---- drawing ---------------------------------------------------------------------------------------------------------------------------
def draw(name, k, w=96, h=64, dx=0, dy=0):
    q = Fine(w, h, k); q.pose(0, 0, 0, dx, dy); ALL[name](q); q.fire(SUN); return kit.im.copy()


def small(name):
    """24 by 24, as large as the creature allows."""
    a, t, z, e = draw(name, 1, 116, 84, 10, 10).getbbox(); k = min(23.4 / (z - a), 23.4 / (e - t)); im = draw(name, k, 24 / k, 24 / k, 10 - a - 10 + (24 / k - (z - a)) / 2, 10 - t - 10 + (24 / k - (e - t)) / 2); out = Image.new('RGBA', (24, 24)); out.paste(im.crop((0, 0, 24, 24)), (0, 0)); return out


SPECIAL = ('manta', 'receipt', 'mirror', 'sailfish', 'dragon', 'oyster')
LITTER = ('invoice', 'tin', 'boot')


def book():
    """Every creature on its page of the Sea Book, and small in the list beside it."""
    kit.parts.clear(); kit.lamps.clear()
    for n in ALL:
        if n not in LITTER: kit.im = draw(n, 2); kit.keep('big_' + n, 96, 64)
        kit.im = draw(n, 1); kit.keep('sea_' + n, 48, 32)


# ---- the scene of joy ------------------------------------------------------------------------------------------------------------------
def joy():
    """Six turns of the sunburst behind a special catch (twelve beams, so the sixth meets the first), and the water it leaps out of."""
    kit.parts.clear(); kit.lamps.clear(); W, H, X, Y = 480, 270, 240, 128; bands = [tuple(bytes.fromhex(c)) + (255,) for c in ('fffbe0', 'fff0b4', 'ffe08a', 'ffc868', 'fba657', 'ec7f58', 'cf5c66', 'a04474', '6f3478')]
    for f in range(6):
        kit.begin(W, H); px = kit.im.load()
        for y in range(H):
            for x in range(W):
                dx, dy = x + .5 - X, (y + .5 - Y) * 1.12; m = math.hypot(dx, dy); a = (math.degrees(math.atan2(dy, dx)) + f * 5 + 2.5 + 1.6 * math.sin(m * .035 + 1)) % 30; beam = a < 12.5 + 1.5 * math.sin(m * .05); t = (m / 286) ** .82 * 8.4 - (1.35 if beam else 0) - .6 * (((x * 2 + y * 2) % 4) / 4 + ((x ^ y) & 1) * .5 - .5) * .9
                px[x, y] = bands[int(max(0, min(8, t)))]
        kit.keep(f'joy_rays-{f}', 0, 0)
    for f in range(2):                                        # the bubble it hangs in, so that a golden fish shows on gold
        kit.begin(212, 156); px = kit.im.load()
        for y in range(156):
            for x in range(212):
                u, v = (x + .5 - 106) / (103 + f * 2), (y + .5 - 78) / (76 - f * 2); m = math.hypot(u, v)
                if m > 1: continue
                c, a = ('ffffff', 235) if m > .975 or math.hypot(u + .52, v + .56) < .11 or math.hypot(u + .66, v + .34) < .05 else ('d4f6ff', 190) if m > .94 else ('9fe4f4', 150) if m > .86 else ('6cc4e4', 128) if u * .6 + v > .42 else ('58a8d8', 112)
                if .80 < m < .90 and u > .2 and v > .2: c, a = 'fff0c0', 170
                px[x, y] = tuple(bytes.fromhex(c)) + (a,)
        kit.keep(f'joy_bubble-{f}', 106, 78)
    import random
    rnd = random.Random(7); drops = [(rnd.uniform(-1, 1), rnd.uniform(.45, 1), rnd.uniform(0, .16), rnd.choice((2, 2, 3, 3, 4, 5))) for _ in range(74)]; W, H = 300, 170
    for f in range(8):
        kit.begin(W, H); t = (f + .6) / 8
        wide, high = 40 + 74 * t ** .6, 66 * math.sin(math.pi * min(1, t * 1.25)) if t < .8 else 0
        if high > 3:                                          # the crown of water, thin and high in the middle of its life
            for i in range(int(wide * 2)):
                u = i / (wide * 2) * 2 - 1; tooth = .62 + .38 * abs(math.sin(u * 11)); h = high * tooth * (.55 + .45 * abs(u)); x = W / 2 + u * wide
                for j in range(int(h)): v = j / h; kit.b(x, H - 14 - j, 1, 1, 'ffffff' if v > .84 else 'd6f6fa' if v > .6 or (i + j) % 9 == 0 else '9fe0ee' if v > .3 else '6cc2de')
        for u, up, late, r in drops:
            s = t * 1.12 - late
            if s <= 0: continue
            x = W / 2 + u * (30 + 150 * s); y = H - 14 - (up * 330 * s - 300 * s * s)
            if y > H - 8: continue
            r *= 1 - .4 * t; kit.o(x, y, r, r * 1.15, '7fd0e8'); kit.o(x - .4, y - .4, max(.6, r - 1), max(.6, r - 1), 'd8f8fc'); kit.b(x - r * .5, y - r * .6, 1, 1, 'ffffff')
        for i in range(int(wide * 2.2)): kit.b(W / 2 - wide * 1.1 + i, H - 14 + math.sin(i * .5 + f) * 1.5, 1, 4, ('ffffff', 'd6f6fa', 'bfeef6')[i % 3])
        kit.keep(f'joy_splash-{f}', W / 2, H - 12)


def marks_and_bag():
    import longblue_maps
    kit.parts.clear(); kit.lamps.clear(); longblue_maps.marks()
    import pearl; pearl.furniture()
    import longblue_home; longblue_home.furniture()
    for n in ALL: kit.im = small(n); kit.keep('i_sea_' + n, 12, 12)
    from longblue_dishes import dishes; dishes()
    # the Sea Book on its barrel, for the deck
    kit.begin(24, 34); W = ('3a2018', '5e3826', '875534', 'b07c4c', 'dcae74')
    for x in range(20):
        t = abs((x - 6.5) / 13); bow = round(1.6 * math.sin(math.pi * x / 19)); kit.b(2 + x, 12 - (0 if 2 < x < 17 else -1), 1, 20 + bow - (0 if 2 < x < 17 else 2), W[3 if t < .25 else 2 if t < .55 else 1 if t < .9 else 0])
        for y in (16, 27): kit.b(2 + x, y + bow, 1, 2, ('d8a850', 'b07c38', '8a5a2c')[0 if t < .3 else 1 if t < .7 else 2])
    kit.o(11.5, 12.5, 9, 3, W[2]); kit.o(11.5, 12, 8, 2.4, W[4])
    kit.poly([(1, 5), (11, 7), (12, 7), (22, 5), (22, 12), (12, 14), (11, 14), (1, 12)], '2c4a86'); kit.poly([(2, 3), (7, 3), (11, 6), (11, 12), (7, 10), (2, 10)], 'fff2d0'); kit.poly([(21, 3), (16, 3), (12, 6), (12, 12), (16, 10), (21, 10)], 'f0dcb0')
    for i in range(3): kit.b(3, 5 + i * 2, 5, 1, 'c8a878'); kit.b(15, 5 + i * 2, 5, 1, 'b89468')
    kit.b(16, 5, 4, 3, '5ab0c8'); kit.b(17, 5, 1, 1, 'ffffff'); kit.keep('lb_book', 12, 32)
    # and the captain's spyglass on the rail beside the mast, for whoever wants to know what the lighthouse has on its window sill
    kit.begin(24, 20); kit.b(8, 12, 3, 7, '5e3826'); kit.b(8, 12, 1, 7, 'b07c4c'); kit.b(6, 18, 7, 2, '3a2018'); kit.b(6, 18, 7, 1, '875534'); kit.b(7, 11, 5, 2, '8a5a2c'); kit.b(7, 11, 5, 1, 'e8c060')
    for x in range(20):
        thick = 2 if x < 5 else 3 if x < 12 else 5; y = 13 - round(x * .42) - thick // 2; ring = x in (0, 4, 5, 11, 12, 18, 19); tube = ('6a3a22', '8a5232', 'b87c48') if 5 < x < 11 else ('8a5a2c', 'd8a850', 'f8e09a')
        for j in range(thick): kit.b(1 + x, y + j, 1, 1, 'fff2b8' if ring and j == 0 else 'b07c38' if ring else tube[2 if j == 0 else 0 if j == thick - 1 else 1])
    kit.b(20, 4, 1, 4, '5ab0c8'); kit.b(20, 4, 1, 1, 'ffffff'); kit.keep('lb_glass', 9, 19)


if __name__ == '__main__':
    if sys.argv[1:] == ['pack']:
        from longblue import crop, pack
        book(); pack(kit.parts, 'LongBlueFish', 1024); joy(); pack({n: p if n.startswith('joy_rays') else crop({n: p})[n] for n, p in kit.parts.items()}, 'LongBlueJoy', 1024); marks_and_bag(); pack(kit.parts, 'LongBlueCatch', 256)
    else:
        names = sys.argv[1:] or list(ALL); cols = 6; look = Image.new('RGBA', (cols * 230, -(-len(names) // cols) * 160), (36, 58, 92, 255))
        for i, n in enumerate(names):
            x, y = i % cols * 230, i // cols * 160; big = draw(n, 2) if len(names) < 7 else draw(n, 1).resize((192, 128), 0); look.alpha_composite(big, (x + 2, y + 2)); look.alpha_composite(small(n), (x + 200, y + 8))
        look.save(os.path.join(os.environ.get('S', tempfile.gettempdir()), 'p', 'deepfish_look.png')); print(look.size)
