"""Zincrae, who reads the night: lavender hair out of a deep hood sewn with stars, a moon on her brow, and between her hands whatever is
handed to her. The hands are real ones (hands.py) seen at their true size, lit by what floats between them. heroes.py puts her on a page."""
import math, random
from PIL import Image
import couple, hands, kit
from couple import GOLD, Look, curve, lock
from forge import blend, drawn_out, folds, hide, strands
from hands import Hand, Scene, spin

NIGHT = '0c0824 1c1348 332474 5438a8 8260dc bca4fc'.split(); DEEP = '080618 120c34 22185a 3a2a86 5c46b8 9480e4'.split(); WINE = '240a3c 481468 7c24a0 b244cc e07cec fcc4ff'.split(); GOWN = '0a0a2a 161c52 28388a 465cc0 7890ec bcd0ff'.split()
MOON = '4a5cb0 7c98e0 b4d0fc dceeff f8fcff ffffff'.split(); ROSEGOLD = '5a2418 a04c28 dc8c48 fcc470 ffe8a8 fffae0'.split(); GLASS = '1c3a8c 2c7cd4 5cc4f4 a8ecff e4fdff ffffff'.split()
LOOK = (0, 'c4a4f4', 'wavy', '9a5cf0', '7a5ac8', 1); HAIR = '2c1c60 5836a0 8862d0 ae8af0 ceb2fc ecdcff'.split()


def look(): q = Look(*LOOK); q.hair = HAIR; return q

UP = ((-1, 0, 0), (0, 0, 1), (0, 1, 0))                                   # her left hand, palm to the sky, the thumb towards us
OPEN = {'index': (10, -4, 8, 4), 'middle': (2, 2, 12, 8), 'ring': (-7, 8, 16, 10), 'pinky': (-18, 10, 18, 12), 'thumb': (52, -10, 40, 0, -6)}


def star(d, x, y, r, col, K, thin=.55):
    """A small star of four points, sewn on or in the air."""
    for i in range(-round(r * K), round(r * K) + 1):
        w = max(0, round(r * K * .30 * (1 - abs(i) / (r * K + .01)) ** 2 - .2)); [d.point((round(x * K) + a, round(y * K) + b_), col) for j in range(-w, w + 1) for a, b_ in ((i, j), (j, i))]


def cloak(f, g, q):
    """Gown, cape, and a shoulder cape edged with gold; the sleeves open like bells."""
    g.g(-20, soft=9, flat=.4, gain=.86, tex=folds(.8, 90, 11, 70, 3)).slab(DEEP, [(58, 104), (106, 104), (128, 126), (142, 170), (150, 224), (14, 224), (22, 170), (36, 126)], rise=7, wide=16)
    for s_ in (-1, 1):                                                     # the lining shows where the cape falls open
        g.g(-9, soft=5, flat=.5, tex=folds(.7, 90 + s_ * 6, 7, 60, s_)).slab(WINE, [(83 + s_ * 12, 118), (83 + s_ * 27, 126), (83 + s_ * 40, 224), (83 + s_ * 15, 224)], rise=4, wide=9)
    g.g(0, soft=7, flat=.5, tex=folds(.6, 90, 6, 60, 5), gain=.9).slab(GOWN, [(66, 104), (100, 104), (101, 128), (96, 146), (108, 224), (58, 224), (69, 146), (64, 128)], rise=6, wide=14)
    g.g(8, flat=.6, tex=folds(.6, 88, 4, 40)).slab(WINE, [(78, 146), (88, 146), (93, 224), (73, 224)], rise=2, wide=5); [g.g(12, gloss=.8, flat=.7).limb(GOLD, *curve((83 + s_ * 5, 146, 1.0), (83 + s_ * 7, 180, 1.0), (83 + s_ * 11, 224, 1.0))) for s_ in (-1, 1)]
    g.g(12, gloss=.5, flat=.7, tex=folds(.5, 4, 3, 20)).limb(WINE, *curve((66, 142, 3.4), (83, 146, 3.8), (99, 142, 3.4))); [g.g(15, gloss=.9, flat=.6).limb(GOLD, *curve((66, 142 + e, .8), (83, 146 + e, .9), (99, 142 + e, .8))) for e in (-3.4, 3.4)]


def bell(g, a, e, w, s_, z):
    """A sleeve from the shoulder to the wrist that widens and hangs, lined with wine and edged with gold."""
    g.g(z, soft=5, flat=.7, gain=.92, tex=folds(.5, 70 * s_, 6, 26, 3)).limb(NIGHT, *curve((*a, 10), (*e, 11.5), (w[0], w[1] + 3, 11.4)))
    x, y = w; lip = [(x - s_ * 4 + 9.6 * math.cos(t) * .62 - s_ * 1.0 * math.sin(t), y + 4.6 + 13.6 * math.sin(t) + (6.4 if math.sin(t) > 0 else 0) * math.sin(t) ** 2) for t in (i / 24 * math.tau for i in range(25))]
    g.g(z + 5, flat=.35, tex=folds(.8, 80, 3, 14)).slab(WINE, lip, rise=1, wide=4); g.g(z + 7, gloss=.9, flat=.7).limb(GOLD, *[(u, v, 1.25) for u, v in lip]); g.g(z + 6, flat=.3).slab(['0c0420', '1a0834', '30104c', '4a1c68', '6a2c8a', '8a48a8'], [(x - s_ * 4 + (u - x + s_ * 4) * .62, y + 4 + (v - y - 4) * .60 - 1.4) for u, v in lip], rise=.4)


def mantle(g):
    for s_ in (-1, 1):
        rim = [(83 + s_ * 3, 106), (83 + s_ * 10, 119), (83 + s_ * 22, 129), (83 + s_ * 36, 131), (83 + s_ * 43, 124)]; g.g(17, soft=6, flat=.6, gain=.92, tex=folds(.42, 60 * s_, 8, 26, 2 + s_)).slab(NIGHT, [(83 + s_ * 2, 103), *rim, (83 + s_ * 37, 111), (83 + s_ * 24, 101)], rise=5, wide=11, belly=3)
        g.g(23, gloss=.9, flat=.7).limb(GOLD, *curve(*[(x, y, 1.2) for x, y in rim])); g.g(22, gloss=.9, flat=.7).limb(GOLD, *curve(*[(x + s_ * 1.6, y - 4.2, .55) for x, y in rim[1:]]))
        for i in range(5): t = .16 + i * .2; k = min(3, int(t * 4)); u = t * 4 - k; x, y = (rim[k][j] + (rim[k + 1][j] - rim[k][j]) * u for j in (0, 1)); g.g(24, gloss=1).limb(GOLD, (x, y + 1, .5), (x, y + 3.4, .5)); g.g(25, gloss=1.4).ball(GLASS if i % 2 else MOON, x, y + 5, 1.5, 1.9)
    g.g(27, gloss=1).ball(GOLD, 84, 108, 5.6); g.g(31, gloss=1.8).ball(GLASS, 84, 107.8, 4.0); [g.g(26, gloss=.9).limb(GOLD, (84 + s_ * 4, 108, 1.8), (84 + s_ * 11, 106 - 2, .6)) for s_ in (-1, 1)]


def hood(h, q):
    """Cloth in rings from the brow to the back of the head, with a soft peak; its edge is gold, and pearls of glass hang from it."""
    c = h.c
    for d in range(7):
        f0, R = 9 - d * 8.0, 41.5 - .20 * d ** 2.1; pts = [(f0 - 5 * max(0, -math.cos(a)), -4 - (R + 3.2 * max(0, math.cos(a)) ** 6) * math.cos(a), (R - 3.0 * max(0, -math.cos(a))) * math.sin(a), 8.2 - .3 * d) for a in (math.radians(v) for v in range(-142, 143, 8))]
        h.tube(c.lump(z=2.4 - d * .5, soft=5, flat=.84, gain=.92, tex=folds(.42, 60, 9, 40, d)), NIGHT if d < 6 else DEEP, pts)
    h.tube(c.lump(z=2.5, soft=7, flat=.84, gain=.92, tex=folds(.42, 160, 8, 30, 3)), NIGHT, curve((-4, -38, -2, 17), (-6, -51, -8, 14.6), (-8, -60, -22, 10.6), (-8, -60, -38, 7.0), (-6, -50, -50, 4.0), (-5, -38, -55, 1.2)))      # the peak falls over to one side
    X, Y, Z = h.at(-5, -37, -55); c.lump(z=Z + 6, gloss=.9).limb(GOLD, (X, Y - 3, .7), (X, Y + 3, .7)); c.lump(z=Z + 8, gloss=1.1, flat=.6).limb(ROSEGOLD, *[(X + 4.6 * math.cos(t), Y + 8 + 4.6 * math.sin(t), 1.9 * math.sin(i / 14 * math.pi) ** .8 + .3) for i in range(15) for t in (math.radians(-60 + i / 14 * 300),)])
    edge = [(14.5 - 5 * max(0, -math.cos(a)), -4 - (39 + 3.2 * max(0, math.cos(a)) ** 6) * math.cos(a), (39 - 3 * max(0, -math.cos(a))) * math.sin(a)) for a in (math.radians(v) for v in range(-138, 139, 4))]
    h.tube(c.lump(z=5.0, gloss=.9, flat=.8), GOLD, [(*p, 1.5) for p in edge]); h.tube(c.lump(z=3.2, soft=2, flat=.7), WINE, [(p[0] - 2, -4 + (p[1] + 4) * .93, p[2] * .93, 2.6) for p in edge])
    for a in (-62, -44, -26, 26, 44, 62):                                    # small moons and drops along the edge
        t = math.radians(a); X, Y, Z = h.at(15.5, -4 - (39.4 + 3 * math.cos(t) ** 6) * math.cos(t), 39.4 * math.sin(t)); c.lump(z=Z + 7, gloss=1.3).ball(MOON if a % 4 else GLASS, X, Y, 1.9)


def tresses(f, q):
    """Hair that has slipped out of the hood and lies over the shoulders in long waves."""
    O = couple.OX, couple.OY
    for s_ in (-1, 1):
        for i, (dx, w, long, z) in enumerate(((0, 5.8, 58, 7), (-4.6, 4.2, 46, 8), (4.6, 4.0, 50, 8.6), (1.4, 2.0, 64, 10))):
            far = s_ > 0; x0 = 83 + s_ * 27 + dx * s_; pts = [(O[0] + x0 + s_ * (16 * t - 9 * t * t) + 3.4 * math.sin(t * 7.4 + i * .5) * s_ * (.3 + t), O[1] + 92 - 7 * far + long * t, w * (.80 + .34 * math.sin(min(1, t * 1.25) * math.pi)) * max(.10, 1 - max(0, t - .55) ** 1.4 * 3.0)) for t in (j / 11 for j in range(12))]
            f.lump(z=z - 9 * far, tex=strands(1.25, 5.5, 34, i + 3 * s_, .5), flat=.8, gain=.90).limb(q.hair, *pts)


def diadem(h):
    """A thin chain over the fringe with a crescent lying on its back and a drop of glass under it."""
    c = h.c; pts = [h.at(*h.on(a, -15 + 7.4 * (1 - (a / 62) ** 2) - 3, 37.4)) for a in range(-62, 63, 4)]; c.lump(z=6, gloss=1, flat=.7).limb(GOLD, *[(x, y, .8, z) for x, y, z in pts]); X, Y, Z = h.at(*h.on(0, -13, 38.6))
    c.lump(z=Z + 7, gloss=1.1, flat=.6).limb(ROSEGOLD, *[(X + 7.2 * math.cos(t), Y - 3.6 + 7.2 * math.sin(t), 2.7 * math.sin((t + .35) / (math.pi + .7) * math.pi) ** .8 + .3) for t in (-.35 + i / 16 * (math.pi + .7) for i in range(17))]); c.lump(z=Z + 10, gloss=1.9).ball(GLASS, X, Y - 4.4, 3.0, 3.4); c.lump(z=Z + 9, gloss=1.4).ball(GLASS, X, Y + 8.6, 1.5, 2.3)


def dressed(h): q = look(); hood(h, q); diadem(h); tresses(h.c, q)


def palms(im, K, q, at, side, size=.158, tilt=(24, 38, 30)):
    """One open hand as hands.py models it, a few pixels wide: drawn large, then brought down tone by tone. side 1 is her left hand; the other is its mirror."""
    fine = 5; den = size * K * fine; box = (-215, -215, 330, 330); model = Hand(OPEN, (UP, spin('x', -tilt[0]), spin('y', tilt[2]), spin('z', tilt[1])), (0, 0, 0), 1.0, 1.18, (12, 0)); raw = hands.drawn(Scene(model), box, den); W = round(box[2] * den); w = W // fine; paint = {0: drawn_out(q.skin), 1: drawn_out(WINE)}; px = im.load(); X0, Y0 = at[0] * K, at[1] * K
    for y in range(w):
        for x in range(w):
            some = [raw[(y * fine + j) * W + x * fine + i] for j in range(fine) for i in range(fine)]; on = [n - 1 for n in some if n]
            if len(on) < fine * fine * .46: continue
            nails_ = [n for n in on if n // 12 == 1]; what = 1 if len(nails_) > len(on) * .42 else 0; own = [n % 12 for n in on if n // 12 == what]; tone = sum(own) / len(own)
            tone = tone * 1.06 + 2.5; u, v = round(X0 + side * (x + box[0] * size * K)), round(Y0 + y + box[1] * size * K)
            if box[0] + x / (size * K) > 14 or not (0 <= u < im.width and 0 <= v < im.height): continue         # the arm is inside the sleeve
            px[u, v] = tuple(bytes.fromhex(paint[what][int(max(0, min(11, tone)))])) + (255,)


def after(im, K, q, shut):
    """What is sewn on and what is in the air: stars on the cloth, the hands, and dust between them."""
    d = kit.ImageDraw.Draw(im); O = lambda x, y: (x + couple.OX, y + couple.OY)
    for x, y, r, col in ((24, 196, 2.4, 'd0a84a'), (33, 180, 1.3, 'ffe08a'), (134, 184, 2.4, 'd0a84a'), (126, 200, 1.4, 'ffe08a')): star(d, *O(x, y), r, bytes.fromhex(col)[0:3] and tuple(bytes.fromhex(col)) + (255,), K)
    palms(im, K, q, O(117, 140), 1); palms(im, K, q, O(49, 140), -1)
