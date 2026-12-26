"""The fifteen bosses as their fight opens (owner, 2026-12-26): crouching, reaching, bristling, drawn with the pen of ink.py. The models
stand in the rooms that stages.py builds from the game's own tiles. foes.py keeps the quiet portraits of the raid board.
Run from this folder, with the pen compiled as ink.py says:  python3 dread.py [names]
One unit is one pixel of the stage; x is to the right and y up from the ground between the feet. k is the moment, as in foes.py."""
import math, os, random, sys
from multiprocessing import Pool
from PIL import Image, ImageDraw
import kit
from forge import Light, blend, folds, hide, rock
from foes import CLAW, COLUMNS, FRAMES, Foe, K, belt, curve, eye, fang, mix
from ink import Pen, bone, scales, shells, sinew, strokes

W, H, CX, GY, ROOM, BREATHS = 520, 300, 260, 284, 204, 6
R = lambda s: s.split()

# ---- colours, from nearly black to bright; the shade turns cool, the light warm -----------------------------------------------------------
BONE = R('1a0f18 4a2c28 8a5a3c c8955c ecc88c fff2cc'); GOLD = R('260c08 6a2c08 a85a0c e08c14 ffc23c fff2a0'); STEEL = R('0a0c1a 1e2640 3e4e74 6c84ac a8c2de f4fcff'); IRON = R('0a080e 1e1a26 3a3444 625a6a 9a909c e4dcdc')
RED = R('14040c 40060f 7a0e14 b02418 dc4a28 ff9058'); PLUM = R('0c0616 1c0c30 341850 542a78 8044a4 b878d8'); LEATHER = R('120808 2c1410 542a18 844820 b87434 e8ac60'); WOOD = R('140a0c 301810 5a3018 8a5226 bc8238 eebc68'); INNER = R('1c0814 48142c 843440 b8605c e09080 ffd0b0'); HORN = R('140c14 3c2628 745040 b48a60 e4c890 fffae0')
GLOW = {'green': R('04341c 0a7a3c 18c060 6cff98 d8ffe0 ffffff'), 'fire': R('5a0c04 b42c04 f06810 ffb030 ffec80 ffffff'), 'blue': R('06285a 1060b0 28a8f0 7ce0ff d8faff ffffff'), 'violet': R('28085c 5c1cb0 9c48f0 cc90ff f0dcff ffffff'), 'rose': R('4c0428 a01050 ec3080 ff80b0 ffd0e0 ffffff')}


class Dread(Foe):
    def __init__(s, light=None): Foe.__init__(s, light); s.f = Pen(W, H); s.m = (1, 0, 0, -1, CX, GY); s.above = set()
    def g(s, z=0, over=False, **k):
        """over: it lies in front of eyes and mouths, which are drawn on afterwards."""
        if over: s.above.add(len(s.f.lumps))
        return Foe.g(s, z, **k)
    def fire(s):
        im = Foe.fire(s)
        if s.above:
            who, w = s.f.who, W; mask = bytearray(W * H)
            for i, n in enumerate(who):
                if n in s.above:
                    for j in (i, i - 1, i + 1, i - w, i + w): mask[j] = 255
            im.paste(kit.im.convert('RGBA'), (0, 0), Image.frombytes('L', (W, H), bytes(mask)))
        return im
    def eye(s, x, y, r, glow, z=0):
        """A light burning in the dark of a socket."""
        s.dot(x, y, r * 1.9, glow[0]); s.dot(x, y, r * 1.35, glow[2]); s.dot(x, y, r * .85, glow[3]); s.dot(x - r * .2, y + r * .2, r * .42, glow[5])


# ---- pieces -------------------------------------------------------------------------------------------------------------------------------
def spike(F, pts, ramp=HORN, z=0, **k): F.g(z, **{**dict(soft=.6, flat=.9, gloss=.5), **k}).limb(ramp, *curve(*pts, n=4))


def along(A, B):
    """How long the way is, and its direction and the one across it."""
    L = math.hypot(B[0] - A[0], B[1] - A[1]) or 1; u = (B[0] - A[0]) / L, (B[1] - A[1]) / L; return L, u, (-u[1], u[0])


def brawn(F, ramp, A, B, r, z=0, n=3, seed=0, end=.62, amp=1.0, tex=None):
    """The muscles of a limb side by side from one joint to the next, each drawn for itself."""
    L, u, v = along(A, B); d = random.Random(seed); F.g(z, gain=.55).limb(ramp, (*A, r * .84), (*B, r * end * .9)); at = lambda t, o: (A[0] + u[0] * L * t + v[0] * o, A[1] + u[1] * L * t + v[1] * o)
    for i in range(n):
        q = (i + .5) / n * 2 - 1; m = .34 + .16 * d.random(); w = r * 1.18 / n ** .72; F.g(z + (1 - q * q) * r * .55 + i * .3, soft=1.2, flat=.8, tex=tex or sinew(amp, 3.2, 13, seed + i)).limb(ramp, *curve((*at(-.04, q * r * .42), w * .55), (*at(m, q * r * .74), w * 1.02), (*at(.72, q * r * .60), w * .78), (*at(1.02, q * r * end * .5), w * .36), n=4))


def rag(F, ramp, x0, x1, y, X, Y, wide, z=0, seed=0, curl=0.0, gain=1.0, tips=3, tex=None, tilt=0.0, bow=0.0):
    """A strip of torn cloth from its seam (x0..x1 at y) down to X, Y, ending in curled points."""
    d = random.Random(seed); n = 9; mid = lambda t: ((x0 + x1) / 2 + (X - (x0 + x1) / 2) * t ** 1.25 + bow * math.sin(math.pi * t), y + (Y - y) * t); half = lambda t: (abs(x1 - x0) * (1 - t) + wide * t) / 2 * (1 + .10 * math.sin(t * 7 + seed)); left = [(mid(t)[0] - half(t), mid(t)[1]) for t in (i / n for i in range(n + 1))]; right = [(mid(t)[0] + half(t), mid(t)[1]) for t in (i / n for i in range(n + 1))]; foot = []
    for i in range(tips * 2 - 1): t = (i + 1) / (tips * 2); a = left[-1][0] + (right[-1][0] - left[-1][0]) * t; foot.append((a + (curl * d.uniform(.5, 1.1) if i % 2 == 0 else 0), Y - (d.uniform(.5, 1.2) * wide * .55 if i % 2 == 0 else -d.uniform(.1, .5) * wide * .5)))
    F.g(z, soft=1, gain=gain, tex=tex or strokes(1.1, 90, 20, max(2.2, wide / 5), seed)).slab(ramp, left + foot + right[::-1], rise=1.6, wide=2.4, belly=wide * .26, deep=wide * .5, tilt=(tilt, 0))


def cape(F, ramp, inner, shoulder, foot, reach, z, k, side=1, n=5, seed=0, sway=0.0, long=(0, 22)):
    """Half of a torn cape: strips fanning out from one shoulder, dark lining between them."""
    d = random.Random(seed)
    for i in range(n):
        t = i / (n - 1); X = side * (reach[0] + (reach[1] - reach[0]) * t) + sway * (1 + t) * math.sin(i * 1.7 + seed); Y = foot + d.uniform(*long) + t * t * 16; w = 20 - 6 * t; a = side * (shoulder[0] * (.30 + .72 * t)); b = shoulder[1] - 3 * (1 - t) - 5 * t
        rag(F, inner, a - w * .5, a + w * .5, b, X - side * 9, Y + 9, w * 1.15, z - 14 + (i % 2) * 6, seed + 40 + i, side * 6, .8, 2, bow=side * 6); rag(F, ramp, a - w * .45, a + w * .45, b, X, Y, w * 1.05, z + (i % 2) * 7, seed + i, side * (7 + 5 * t), .92, 3, bow=side * (4 + 9 * t), tilt=-side * .15)


def loop(pts, n=3):
    """The same outline without its corners."""
    m = len(pts); out = []
    for i in range(m):
        a, b, c, d = (pts[(i + j) % m] for j in (-1, 0, 1, 2)); out += [tuple(.5 * (2 * q + (r - p) * t + (2 * p - 5 * q + 4 * r - s) * t * t + (3 * q - p - 3 * r + s) * t ** 3) for p, q, r, s in zip(a, b, c, d)) for t in (j / n for j in range(n))]
    return out


def plate(F, ramp, pts, z=0, trim=GOLD, w=2.0, rise=4.0, belly=5.0, tex=None, gloss=.4, edge=None, soft=False):
    """A piece of armour with a rim round it (edge: only these corners of the rim)."""
    if soft and not edge: pts = loop(pts)
    F.g(z, soft=1, gloss=gloss, tex=tex).slab(ramp, pts, rise=rise, wide=rise * 1.5, belly=belly, deep=16)
    if trim: run = [pts[i % len(pts)] for i in edge] if edge else [*pts, pts[0]]; F.g(z + belly * .5 + 3, soft=.4, gloss=.7, flat=.8).limb(trim, *((a, b, w) for a, b in run))


def pauldron(F, ramp, x, y, side, r, z=0, trim=GOLD, n=3, tex=None, step=(.16, -.40), seed=0, w=1.8, gloss=.35, jag=0.0):
    """A shoulder of scutes, each hanging over the next and drawn out into a point; the rim runs along the lower edge only."""
    d = random.Random(seed)
    for i in range(n - 1, -1, -1):
        q = 1 - .09 * i; at = lambda a, b: (x + side * (a * r * q + i * step[0] * r), y + b * r * q + i * step[1] * r); low = [(1.34, -.34), (.92, -.36), (.62, -.58), (.26, -.44), (-.06, -.64), (-.40, -.42), (-.70, -.50), (-.96, -.12)]
        if jag: low = [(a + d.uniform(-.05, .05), b - (jag * d.uniform(.5, 1.2) if j % 2 == 0 else -jag * .3)) for j, (a, b) in enumerate(low)]
        F.g(z - i * 7, soft=1.4, gloss=gloss, tex=tex).slab(ramp, [at(-.92, .28), at(-.52, .58), at(.02, .70), at(.52, .56), at(.90, .22), *(at(*c) for c in low)], rise=5, wide=r * .42, belly=r * .34, deep=r * .8)
        if trim: F.g(z - i * 7 + r * .16, soft=.4, gloss=.7, flat=.8).limb(trim, (*at(.98, .10), .5), *((*at(*c), w) for c in low), (*at(-.96, .10), .5))


def ribs(F, x, y, w, h, z=0, n=5, ramp=BONE, dark='0b0812'):
    """An open chest: the breastbone and the ribs that bend round to the back, nothing but dark behind them."""
    F.g(z - 9, gain=.10).ball(ramp, x, y, w * .92, h * .56, rz=2)
    for i in range(n):
        t = i / (n - 1); b = y + h * (.46 - .86 * t); q = w * (.80 + .30 * math.sin(math.pi * (t * .8 + .1))); drop = h * (.10 + .10 * t)
        for s in (-1, 1): F.g(z + (n - i) * .4, soft=.6, tex=bone(.7, 3, 8, i)).limb(ramp, *curve((x + s * w * .06, b - drop * (.4 if i < n - 2 else -.8), 1.7), (x + s * q * .55, b - drop * .6, 2.3, 2), (x + s * q * .98, b + drop * .5, 2.5, -1), (x + s * q * .80, b + drop * 1.5, 1.6, -8), n=5))
    F.g(z + 4, soft=1.4, tex=bone(.8, 3, 7, 5)).limb(ramp, (x, y + h * .50, 3.4), (x, y + h * .1, 2.6), (x, y - h * .22, 2.0), (x, y - h * .36, .8))


def spine(F, x, y0, y1, r, z=0, ramp=BONE):
    n = max(2, round(abs(y1 - y0) / (r * 1.7)))
    for i in range(n): b = y0 + (y1 - y0) * (i + .5) / n; F.g(z + i * .1, soft=.8, tex=bone(.6, 3, 8, i)).ball(ramp, x, b, r, r * .84); [F.g(z - 2, soft=.5).limb(ramp, (x + s * r * .6, b, r * .4), (x + s * r * 1.8, b + r * .3, r * .22)) for s in (-1, 1)]


def bones(F, A, B, r, z=0, ramp=BONE, seed=0):
    """A bone with its knuckles."""
    L, u, v = along(A, B); g = F.g(z, soft=1.6, tex=bone(.8, 3.5, 9, seed)); g.limb(ramp, (*A, r * 1.02), (A[0] + u[0] * L * .18, A[1] + u[1] * L * .18, r * .66), (A[0] + u[0] * L * .82, A[1] + u[1] * L * .82, r * .60), (*B, r * .95)); [g.ball(ramp, P[0] + v[0] * r * .55 * s, P[1] + v[1] * r * .55 * s, r * .74) for P in (A, B) for s in (-1, 1)]


def talons(F, ramp, x, y, r, z, turn=0, spread=1.0, curl=.5, claws=CLAW, flip=1, thin=False, tex=None):
    """An open hand, fingers crooked, long claws. It points down when turn is 0."""
    with F.on(x, y, turn, flip=flip):
        F.g(z, soft=2.2, tex=tex).ball(ramp, 0, -r * .5, r * .90, r * .92).limb(ramp, (0, r * .3, r * .55), (0, -r * .4, r * .76)); w = .24 if thin else .33
        for i, L in enumerate((1.25, 1.55, 1.5, 1.2)):
            t = math.radians((-36 + i * 24) * spread); s, c = math.sin(t), math.cos(t); b = (.60 + .08 * i) * curl; p = [(s * r * .80, -r * .50 - c * r * .70)]
            for j, (q, e) in enumerate(((.66, .3), (.58, 1.2))): p.append((p[-1][0] + math.sin(t - b * e) * L * r * q, p[-1][1] - math.cos(t - b * e) * L * r * q))
            F.g(z + 2 + i * .5, soft=.7, tex=tex).limb(ramp, (*p[0], r * w * 1.1), (*p[1], r * w * (1.15 if thin else 1.0)), (*p[2], r * w * .72)); a = t - b * 1.9; F.g(z + 3.2 + i * .5, soft=.3, gloss=.7).limb(claws, (*p[2], r * w * .72), (p[2][0] + math.sin(a) * r * .46, p[2][1] - math.cos(a) * r * .46, r * w * .46), (p[2][0] + math.sin(a - .35) * r * .95, p[2][1] - math.cos(a - .35) * r * .95, r * .03))
        F.g(z + 4, soft=.7, tex=tex).limb(ramp, (r * .60, -r * .2, r * w * 1.15), (r * 1.22, -r * .72, r * w), (r * 1.26, -r * 1.22, r * w * .7)); F.g(z + 5, soft=.3, gloss=.7).limb(claws, (r * 1.26, -r * 1.22, r * w * .7), (r * 1.10, -r * 2.0, r * .03))


def grip(F, ramp, x, y, r, z, turn=0, flip=1, thin=False):
    """A hand closed round a shaft that runs along turn (0: upright)."""
    with F.on(x, y, turn, flip=flip):
        F.g(z - 5, soft=2).ball(ramp, -r * .2, 0, r * .92, r * .98)
        for i in range(4): b = r * (.66 - i * .44); F.g(z + 3 + i * .3, soft=.7).limb(ramp, (-r * .72, b, r * .27), (r * .10, b + r * .04, r * (.27 if thin else .32)), (r * .68, b - r * .05, r * .22))
        F.g(z + 5, soft=.7).limb(ramp, (-r * .5, r * .78, r * .30), (r * .10, r * .98, r * .28), (r * .58, r * .82, r * .2))


def knuckles(F, ramp, x, y, r, z, turn=0, flip=1, tex=None):
    """A clenched fist from the front."""
    with F.on(x, y, turn, flip=flip):
        F.g(z, soft=2.4, tex=tex).ball(ramp, 0, r * .2, r * 1.02, r * .92)
        for i in range(4): q = (-.72 + i * .48) * r; F.g(z + 5 + i * .3, soft=.7, tex=tex).limb(ramp, (q, r * .42, r * .30), (q * 1.04, -r * .12, r * .33), (q, -r * .66, r * .25))
        F.g(z + 9, soft=.8).limb(ramp, (r * .92, r * .52, r * .30), (r * 1.08, -r * .06, r * .31), (r * .74, -r * .52, r * .25))


def cranium(F, x, y, r, z, glow, ramp=BONE, gape=0.0, teeth=6, turn=0, brow=1.0, lit=.22):
    """A skull that scowls: brows, sockets, cheekbones, teeth one by one and a jaw that drops."""
    with F.on(x, y, turn):
        t = bone(.8, 3, 9, 3); drop = gape * r * .55; F.g(z - 1, soft=1.4, tex=t).ball(ramp, 0, -r * .78 - drop, r * .52, r * .24).limb(ramp, (-r * .50, -r * .40 - drop * .6, r * .16), (-r * .42, -r * .74 - drop, r * .17), (0, -r * .92 - drop, r * .20), (r * .42, -r * .74 - drop, r * .17), (r * .50, -r * .40 - drop * .6, r * .16)); F.g(z - 3, gain=.05).ball(ramp, 0, -r * .5 - drop * .5, r * .5, r * .3 + drop * .5)
        F.g(z, soft=2, tex=t, lit=lit).ball(ramp, 0, r * .30, r * .92, r * .82).ball(ramp, 0, -r * .20, r * .60, r * .44); [F.g(z + 2, soft=1.2, tex=t, lit=lit).limb(ramp, (s * r * .86, r * .02, r * .15), (s * r * .56, -r * .24, r * .19), (s * r * .30, -r * .26, r * .12)) for s in (-1, 1)]
        for s in (-1, 1): F.poly([(s * r * .14, r * .02), (s * r * .34, r * .26), (s * r * .72, r * .30), (s * r * .74, r * .02), (s * r * .52, -r * .16), (s * r * .24, -r * .12)], '0b0812'); F.eye(s * r * .43, r * .06, r * .135, glow)
        F.poly([(0, -r * .10), (-r * .13, -r * .32), (-r * .03, -r * .27), (r * .03, -r * .27), (r * .13, -r * .32)], '0b0812'); [F.g(z + 5, soft=1, tex=t, lit=lit).limb(ramp, (s * r * .10, r * .16, r * .13), (s * r * .44, r * .42 * brow, r * .17), (s * r * .84, r * .36 * brow, r * .10)) for s in (-1, 1)]
        for i in range(teeth): q = ((i + .5) / teeth * 2 - 1) * r * .44; F.g(z + 4, soft=.2).limb(ramp, (q, -r * .42, r * .075), (q, -r * .60, r * .055)); F.g(z + 1.5, soft=.2).limb(ramp, (q, -r * .80 - drop, r * .07), (q, -r * .64 - drop, r * .05))


def ear(F, ramp, inner, x, y, L, up, w, z, side=1, notch=True, ring=None):
    """A long pointed ear, torn at its lower edge."""
    a = math.radians(up); u, v = (math.cos(a) * side, math.sin(a)), (-math.sin(a) * side, math.cos(a)); q = lambda t, o: (x + u[0] * L * t + v[0] * w * o, y + u[1] * L * t + v[1] * w * o); low = [q(.66, -.42), q(.60, -.16), q(.52, -.60)] if notch else [q(.55, -.55)]
    F.g(z, soft=1, tex=sinew(.5, 3, 9, 4)).slab(ramp, loop([q(0, .55), q(.35, .62), q(1.0, .12), *low, q(.12, -.72)], 2), rise=2.5, wide=3); F.g(z + 1.5, soft=.8, gain=.8).slab(inner, loop([q(.10, .26), q(.40, .34), q(.84, .08), q(.42, -.26), q(.14, -.38)], 2), rise=1, wide=2)
    if ring: X, Y = q(.40, -.52); F.g(z + 4, soft=.3, gloss=.8, flat=.6).limb(ring, *((X + math.sin(t) * w * .30, Y - w * .26 + math.cos(t) * w * .30, 1.1) for t in (i * .7 for i in range(10))))


def jaws(F, x, y, w, h, up=7, low=6, long=5.0, smile=0.0, skip=(), cols=('3c0a14', '6e1420', 'b83c40', 'e87868')):
    """A mouth full of teeth, seen from the front: black within, a tongue, every tooth with its own dark line."""
    n = 24; e = lambda t: t * 2 - 1; T = [(x + e(t) * w, y + h * .5 * math.sin(math.pi * t) ** .6 + smile * e(t) ** 2) for t in (i / n for i in range(n + 1))]; B = [(x + e(t) * w, y - h * .6 * math.sin(math.pi * t) ** .6 + smile * e(t) ** 2) for t in (i / n for i in range(n + 1))]
    F.poly([(a, b + 1.3) for a, b in T] + [(a, b - 1.3) for a, b in reversed(B)], '0b0812'); F.poly([(x + (a - x) * .84, y + (b - y) * .78 - h * .05) for a, b in T + B[::-1]], cols[0])
    if h > 9: F.dot(x, y - h * .36, w * .50, cols[1], h * .26); F.dot(x, y - h * .33, w * .42, cols[2], h * .19); F.dot(x - w * .08, y - h * .28, w * .26, cols[3], h * .08); F.line([(x, y - h * .18), (x, y - h * .5)], cols[1], 1)
    for row, P, m, d in (('u', T, up, -1), ('l', B, low, 1)):
        for i in range(m):
            if (row, i) in skip: continue
            t = (i + .5) / m; a, b = P[round(t * n)]; q = min(long * ((1.25 if i in (1, m - 2) else .70 + .22 * (i % 2)) if row == 'u' else (1.0 if i in (0, m - 1) else .62 + .16 * (i % 2))), h * .62); W_ = w / m * .86; X = a - e(t) * 1.2
            F.poly([(a - W_ - 1, b - d * 1), (X, b + d * (q + 1.8)), (a + W_ + 1, b - d * 1)], '0b0812'); F.poly([(a - W_, b), (X, b + d * q), (a + W_, b)], 'b08850'); F.poly([(a - W_, b), (X - .3, b + d * q * .9), (a + W_ * .35, b)], 'f2deac'); F.line([(a - W_ * .5, b), (X - W_ * .2, b + d * q * .55)], 'fffbe6', 1)


def brute(F, x, y, r, z, ramp, iris, gape=0.0, jaw=1.1, nose=1.0, tusks=1.0, teeth=8, turn=0, seed=0, wide=1.0, lit=.12, smile=.16, long=.30, beak=0.0, scowl=.62):
    """The head of an orc, an ogre or a goblin: a heavy brow over slit eyes and a jaw full of teeth that drops with gape. beak: how far the nose hangs."""
    with F.on(x, y, turn):
        t = sinew(.7, 3.4, r * .8, seed); drop = gape * r * .62; J = r * jaw * wide; skin = dict(soft=2.2, tex=hide(.8, 4, 8, seed), lit=lit); m, h = -r * .40 - drop * .42, r * (.26 + 1.0 * gape)
        F.g(z, **skin).ball(ramp, 0, r * .26, r * .92 * wide, r * .84); F.g(z + 1, **skin).ball(ramp, 0, -r * .60 - drop * .80, J * .82, r * .42 + drop * .16).ball(ramp, 0, -r * .84 - drop, J * .42, r * .20)
        for s in (-1, 1): F.g(z + 2, **{**skin, 'tex': t}).limb(ramp, *curve((s * r * .86 * wide, r * .10, r * .20), (s * J * .84, -r * .24 - drop * .3, r * .26), (s * J * .74, -r * .62 - drop * .8, r * .22), (s * J * .40, -r * .86 - drop, r * .14), n=4)); F.g(z + 4, **{**skin, 'tex': t}).ball(ramp, s * r * .56 * wide, -r * .10, r * .30, r * .20, a=s * 24)
        F.g(z + r * .50, **skin).limb(ramp, *((q * J * .72, m + h * .5 * math.cos(q * 1.5) + r * (.13 + smile * q * q), r * .12) for q in (i / 5 - 1 for i in range(11)))); jaws(F, 0, m, J * .72, h, teeth, teeth - 1, r * long, r * smile)
        for s in (-1, 1):
            eye(F, s * r * .43 * wide, r * .10, r * .30, r * .19, iris, s, scowl, brow='0b0812', white='ffe9a0'); F.g(z + 8, over=True, soft=1.4, tex=t, lit=lit).limb(ramp, (s * r * .05, r * .17, r * .13), (s * r * .40, r * .40, r * .17), (s * r * .90 * wide, r * .56, r * .09))
            if tusks: spike(F, [(s * J * .58, m - h * .55 + r * .04, r * .15), (s * J * .72, m - h * .30 + r * .16 * tusks, r * .15), (s * J * .64, m - h * .3 + r * .60 * tusks, .3)], BONE, z + r * .8, over=True, tex=bone(.7, 3, 7, 2))
        g = F.g(z + r * .62, over=True, soft=1.6, tex=sinew(.5, 3, 7, 8), lit=lit); g.limb(ramp, (0, r * .30, r * .10), (0, r * .06, r * .15 * nose), (r * .03, -r * .08 - r * .5 * beak, r * .19 * nose), (r * .03, -r * .10 - r * .78 * beak, r * .10 * nose)); [g.ball(ramp, r * .03 + s * r * .19 * nose, -r * .10 - r * .36 * beak, r * .13 * nose, r * .11 * nose) for s in (-1, 1)]


def quill(F, x, y, a, L, w, ramp, z=0, seed=0):
    """A feather from its foot at x, y, a degrees from upright, with a pale shaft and a ragged edge."""
    t = math.radians(a); s, c = math.sin(t), math.cos(t); q = lambda u, v: (x + s * u * L + c * v * w, y + c * u * L - s * v * w); d = random.Random(seed); F.g(z, soft=.6, tex=strokes(1.2, 90 - a + 34, 5, 1.7, seed, q(.5, 0))).slab(ramp, [q(0, -.12), q(.2, -.7), q(.48, -1.0), q(.56, -.6), q(.62, -1.0), q(.88, -.7), q(1.05, .1), q(.92, .74), q(.72, 1.0), q(.66, .62), q(.56, 1.0), q(.2, .7), q(0, .12)], rise=1.8, wide=w * .8); F.g(z + 2, soft=.3).limb(BONE, (*q(0, 0), .9), (*q(.5, .06), .7), (*q(.98, .1), .3))


def loose(F, ramp, x, y, w, h, z, seed=0, n=3, sway=0.0, gain=1.0):
    """A torn loincloth."""
    for i in range(n): t = (i + .5) / n * 2 - 1; rag(F, ramp, x + t * w - w / n * 1.2, x + t * w + w / n * 1.2, y, x + t * w * 1.25 + sway, y - h * (1 - .25 * t * t), w / n * 2.3, z + (2 - abs(t)) * 2 + (i % 2) * 5, seed + i, sway * .3, gain, 3)


# ---- 4 the Skeleton Lord: a dead king in a torn red cape, arms open, his greatsword burning green ------------------------------------------
def skeleton_lord(F, k):
    up = 2.0 * k.b - 9 * k.w + 7 * k.r; lean = 1.5 * k.j; sway = 2.2 * math.sin(k.b * math.pi) + 7 * k.r; t = bone(.8, 3.5, 9, 1)
    for s in (-1, 1):
        cape(F, RED, PLUM, (46, 141 + up), 4, (28 + 6 * k.r, 104 + 16 * k.r), -34, k, s, 6, 5 if s > 0 else 9, sway)
        hip, knee, heel = (s * 15, 74 + up * .7), (s * 27, 42 + up * .3), (s * 31, 9); bones(F, hip, knee, 6.0, -4, seed=3); bones(F, knee, heel, 5.2, -3, seed=4)
        plate(F, STEEL, [(s * 20, 38), (s * 27, 47 + up * .3), (s * 36, 38), (s * 37, 22), (s * 31, 12), (s * 24, 20)], 4, w=1.5, rise=2.5, belly=4); spike(F, [(s * 28, 43 + up * .3, 4), (s * 35, 51 + up * .3, 2.6), (s * 38, 61 + up * .3, .3)], GOLD, 9)
        F.g(3, soft=1.6, gloss=.4).limb(STEEL, (s * 28, 9, 6.5), (s * 36, 5, 6), (s * 47, 2.5, 1.2)); F.g(6, soft=.4, gloss=.7).limb(GOLD, (s * 24, 12, 1.5), (s * 31, 8.5, 1.5), (s * 38, 12, 1.5))
    rag(F, PLUM, -17, 17, 76 + up * .7, 0, 22, 32, -6, 21, 0, .7, 3); rag(F, RED, -9, 9, 75 + up * .7, -3 + sway, 8, 15, 13, 23, 8 + sway, 1.0, 3, bow=3)
    for s in (-1, 1): plate(F, STEEL, [(s * 8, 77 + up * .7), (s * 27, 75 + up * .7), (s * 33, 56 + up * .5), (s * 25, 46 + up * .5), (s * 14, 56 + up * .5)], 7, w=1.5, rise=2.5, belly=5)
    spine(F, lean * .3, 78 + up * .7, 104 + up, 5.4, -2); ribs(F, lean * .5, 117 + up, 31, 42, 4); F.g(16, soft=.5, gloss=.7).limb(GOLD, *((math.sin(a) * 27, 79 + up * .7 - 5 * math.cos(a), 3.4) for a in (-1.4 + i * .35 for i in range(9)))); cranium(F, 0, 76 + up * .7, 7.5, 19, GLOW['green'], teeth=4)
    for i, s in ((0, -1), (1, 1)): rag(F, RED, s * 14 - 12, s * 14 + 12, 146 + up, s * 8 + lean, 116 + up, 20, 10 + i, 31 + i, -s * 4, 1.0, 2, bow=-s * 6)
    F.g(15, soft=2, tex=strokes(1.0, 0, 14, 3, 6)).limb(RED, *((math.sin(a) * 27 + lean, 140 + up - 13 * math.cos(a), 6.4) for a in (-1.5 + i * .3 for i in range(11)))); F.g(18, soft=.6, gloss=.4).ball(GLOW['green'], lean, 128 + up, 4.2, 5.4); F.g(17, soft=.5, gloss=.7).ball(GOLD, lean, 128 + up, 6.6, 7.8)
    H_, sh = mix(k, (-79, 74), (-60, 62), (-92, 104)), (-46, 136 + up); el = mix(k, (-70, 104), (-74, 92), (-80, 116)); bones(F, sh, el, 6, 0, seed=6); bones(F, el, H_, 5.2, 2, seed=7); plate(F, STEEL, [(el[0] - 8, el[1] - 2), (el[0] + 7, el[1] + 1), (H_[0] + 8, H_[1] + 8), (H_[0] - 7, H_[1] + 6)], 7, w=1.6, rise=2.5, belly=5); talons(F, BONE, H_[0], H_[1], 8.6, 9, mix(k, -8, 6, -46), 1.1, .5, HORN, thin=True, tex=t)
    G, tip = mix(k, (76, 82), (58, 78), (80, 128)), mix(k, 164, 150, 18); sh = (46, 136 + up); el = mix(k, (72, 110), (76, 96), (78, 116)); bones(F, sh, el, 6, 0, seed=8); bones(F, el, G, 5.2, 2, seed=9); plate(F, STEEL, [(el[0] - 7, el[1] + 1), (el[0] + 8, el[1] - 1), (G[0] + 7, G[1] + 6), (G[0] - 7, G[1] + 6)], 7, w=1.6, rise=2.5, belly=5)
    with F.on(*G, -tip):
        grip(F, BONE, 0, 0, 8, 16); F.g(12, soft=.6).limb(LEATHER, (0, -15, 2.6), (0, 12, 2.6)); F.g(14, soft=.5, gloss=.7).ball(GOLD, 0, -18, 4.6); F.g(15, soft=.6, gloss=.7).limb(GOLD, *curve((-21, 20, 1.0), (-13, 13, 3.0), (0, 14, 3.6), (13, 13, 3.0), (21, 20, 1.0)))
        F.g(9, soft=.5, gloss=.5).slab(STEEL, [(-8, 14), (-9, 40), (-6.5, 43), (-8.6, 48), (-7.6, 82), (0, 108), (7.6, 84), (8, 68), (5.4, 65), (8.4, 60), (9, 30), (8, 14)], rise=5, wide=8); F.g(13, soft=.3, lit=.85).limb(GLOW['green'], (0, 18, 1.9), (.6, 44, 1.5), (-.6, 70, 1.3), (0, 92, .5)); [F.g(14, soft=.2, lit=.85).limb(GLOW['green'], (s * 1, b, .9), (s * 4.6, b + 4, .8), (s * 2.4, b + 8, .5)) for s, b in ((1, 26), (-1, 38), (1, 50), (-1, 62))]
    for s in (-1, 1):
        x, y = s * 50, 143 + up; [spike(F, [(x + s * a, y + b, 4.6), (x + s * (a + 5 + c * .4), y + b + 10, 3), (x + s * (a + 6 + c), y + b + 21, .3)], GOLD, 21) for a, b, c in ((-6, 8, 0), (7, 5, 8), (17, -3, 14))]
        plate(F, BONE, [(x - s * 22, y + 9), (x - s * 6, y + 15), (x + s * 14, y + 10), (x + s * 25, y - 5), (x + s * 23, y - 17), (x + s * 5, y - 22), (x - s * 13, y - 13)], 22, w=2.6, rise=5, belly=9, tex=bone(1.0, 5, 11, 4 + s), gloss=0, soft=True); plate(F, BONE, [(x + s * 2, y - 17), (x + s * 21, y - 12), (x + s * 23, y - 27), (x + s * 9, y - 33)], 14, w=2.0, rise=3, belly=5, tex=bone(1, 4, 9, 9), gloss=0)
    x, y = lean, 158 + up; rag(F, RED, -19 + x, 19 + x, y + 8, x, y - 22, 34, 12, 51, 0, .8, 2)
    for s in (-1, 1): F.g(20, soft=2, tex=strokes(1, 70 * s, 12, 3, 8)).limb(RED, *curve((x, y + 17, 5), (x + s * 13, y + 12, 6), (x + s * 18, y - 2, 6), (x + s * 13, y - 17, 5), n=4)); spike(F, [(x + s * 12, y + 11, 5.5), (x + s * 27, y + 13, 5), (x + s * 38, y + 25, 3.6), (x + s * 34, y + 43, .3)], HORN, 24, tex=shells(.5, 5, 1.5))
    cranium(F, x, y, 14.5, 24, GLOW['green'], gape=.12 + .75 * k.r + .1 * k.w, teeth=6)
    for i, (a, h) in enumerate(((-13, 15), (-7, 19), (0, 27), (7, 19), (13, 15))): F.g(31 - abs(a) * .2, soft=.5, gloss=.7).slab(GOLD, [(x + a - 4.6, y + 9 - abs(a) * .16), (x + a * 1.12, y + 9 + h), (x + a + 4.6, y + 9 - abs(a) * .16)], rise=3, wide=3)
    F.g(35, soft=.5, gloss=.7).limb(GOLD, *((x + math.sin(a) * 16.5, y + 11 - 4 * math.cos(a), 2.7) for a in (-1.4 + i * .35 for i in range(9)))); F.g(37, soft=.4, gloss=.6).ball(GLOW['rose'], x, y + 8, 3.0, 3.6)


# ---- 5 the Orc Warlord: bent under his own weight, a banner on his back, an axe as tall as a man -------------------------------------------
ORC = R('0a120e 1a3018 345420 5c8230 94b440 d8e47c')
def orc_warlord(F, k):
    up = 2 * k.b - 9 * k.w + 6 * k.r; j = 1.5 * k.j; sway = 3 * math.sin(k.b * math.pi) + 8 * k.r; mail = shells(.6, 5, 1.0, 3)
    with F.on(-30, 128 + up, 9): F.g(-46, soft=.6).limb(WOOD, (0, -30, 2.4), (0, 84, 2.2)); F.g(-45, soft=.5).limb(WOOD, (-24, 66, 2), (24, 66, 2)); spike(F, [(0, 82, 3.4), (0, 90, 3), (0, 100, .3)], STEEL, -44); rag(F, RED, -21, 21, 66, sway * .8, 14, 40, -44, 71, 3 + sway * .5, 1.0, 4, bow=3); cranium(F, sway * .3, 42, 9, -36, GLOW['fire'], teeth=5); [spike(F, [(s * 7 + sway * .3, 47, 2.6), (s * 14 + sway * .3, 50, 2), (s * 15 + sway * .3, 59, .3)], HORN, -34) for s in (-1, 1)]
    for s in (-1, 1):
        hip, knee, heel = (s * 20, 66 + up * .8), (s * 42, 42 + up * .4), (s * 44, 10); brawn(F, ORC, hip, knee, 17, -8, 3, 11 + s); brawn(F, ORC, knee, heel, 12, -4, 2, 13 + s); plate(F, IRON, [(s * 29, 40), (s * 42, 52 + up * .4), (s * 56, 40), (s * 55, 18), (s * 44, 9), (s * 32, 18)], 6, w=2.0, rise=3, belly=7); spike(F, [(s * 43, 46 + up * .3, 5), (s * 50, 53 + up * .3, 3.4), (s * 57, 65 + up * .3, .3)], HORN, 14)
        F.g(5, soft=2, gloss=.35).ball(IRON, s * 49, 7, 16, 8).ball(IRON, s * 44, 11, 11, 9); [F.g(9 + i * .3, soft=.4, gloss=.5).limb(STEEL, (s * (52 + i * 5) - s * 6, 8, 3.2), (s * (56 + i * 6) - s * 6, 2, .5)) for i in range(3)]
    rag(F, LEATHER, -15, 15, 70 + up, sway * .4, 14, 28, 4, 75, sway * .4, .9, 3)
    for i, a in enumerate((-30, -15, 15, 30, 0)): plate(F, IRON, [(a - 9, 73 + up), (a + 9, 73 + up), (a * 1.18 + 10, 50 + up * .7), (a * 1.18, 42 + up * .7), (a * 1.18 - 10, 50 + up * .7)], 7 + (i == 4) * 5 + (i % 2) * 2, w=1.4, rise=2, belly=4)
    F.g(0, soft=5, tex=hide(.8, 6, 11, 5)).ball(ORC, j * .3, 92 + up, 38, 26).ball(ORC, j * .5, 116 + up, 48, 28); [F.g(8, soft=2, tex=sinew(.9, 5, 18, 21 + s)).ball(ORC, s * 21 + j * .5, 116 + up, 23, 18, a=-s * 12) for s in (-1, 1)]; [F.g(6 + (1 - i) * .3, soft=1.4, tex=sinew(.6, 3, 9, 25 + i)).ball(ORC, s * 9.5 + j * .4, 94 + up - i * 10, 9.5, 6.4) for i in range(2) for s in (-1, 1)]
    F.g(17, soft=1, flat=.7, tex=strokes(.7, 0, 9, 3, 3)).limb(LEATHER, *((math.sin(a) * 41, 74 + up - 5 * math.cos(a), 6) for a in (-1.45 + i * .29 for i in range(11)))); cranium(F, 0, 69 + up, 9.5, 23, GLOW['fire'], teeth=5, gape=.2); F.g(16, soft=1, flat=.7, tex=strokes(.7, 40, 9, 3, 4)).limb(LEATHER, *curve((-44, 134 + up, 4.6), (-12, 112 + up, 4.8), (30, 80 + up, 4.6), n=5)); [F.g(22, soft=.5, gloss=.7).ball(GOLD, a, b + up, 2.6) for a, b in ((-31, 126), (-12, 112), (8, 98))]
    S, E, G = (-55, 136 + up), mix(k, (-82, 98), (-86, 98), (-92, 124)), mix(k, (-84, 58), (-70, 72), (-104, 164)); brawn(F, ORC, S, E, 19, 4, 3, 31); brawn(F, ORC, E, G, 15.5, 8, 3, 33, end=.7); F.g(16, soft=1.2, flat=.8).limb(IRON, *((E[0] + (G[0] - E[0]) * t, E[1] + (G[1] - E[1]) * t, 14.5 - 4 * t) for t in (.42, .66, .92))); [spike(F, [(E[0] + (G[0] - E[0]) * t - 8, E[1] + (G[1] - E[1]) * t, 3.6), (E[0] + (G[0] - E[0]) * t - 21, E[1] + (G[1] - E[1]) * t + 5, .3)], HORN, 22) for t in (.5, .8)]
    k.r > .5 and talons(F, ORC, G[0], G[1] + 6, 12, 14, -168, 1.0, .9, CLAW, -1) or knuckles(F, ORC, G[0], G[1] - 6, 13, 14, -6)
    G, tip = mix(k, (80, 74), (70, 92), (78, 150)), mix(k, -8, -34, 22); S, E = (55, 136 + up), mix(k, (86, 104), (88, 116), (90, 138)); brawn(F, ORC, S, E, 19, 4, 3, 37); brawn(F, ORC, E, G, 15.5, 8, 3, 39, end=.7); F.g(16, soft=1.2, flat=.8).limb(IRON, *((E[0] + (G[0] - E[0]) * t, E[1] + (G[1] - E[1]) * t, 14.5 - 4 * t) for t in (.2, .45, .72)))
    with F.on(*G, -tip if tip > 0 else tip):
        grip(F, ORC, 0, 0, 11, 24); F.g(20, soft=.7, tex=strokes(.8, 90, 14, 2, 6)).limb(WOOD, (0, -56, 3.6), (0, 82, 3.6)); [F.g(22, soft=.5, tex=shells(.6, 3, 0)).limb(LEATHER, (0, b, 4.4), (0, b + 14, 4.4)) for b in (-46, 26)]; spike(F, [(0, -54, 4), (0, -66, .3)], STEEL, 21)
        for s, w in ((1, 1.0), (-1, .82)): F.g(22, soft=.6, gloss=.55, tex=bone(.35, 5, 14, 8)).slab(STEEL, [(s * 2, 56), (s * 12, 62), (s * 26 * w, 46), (s * 38 * w, 34), (s * 43 * w, 62), (s * 39 * w, 90), (s * 26 * w, 80), (s * 12, 70), (s * 2, 78)], rise=5, wide=9)
        F.g(26, soft=.8, gloss=.6).ball(GOLD, 0, 67, 7.5, 10); F.g(32, soft=.4, gloss=.8).ball(GLOW['fire'], 0, 67, 3.6, 5); spike(F, [(0, 78, 4.4), (0, 90, 3), (0, 104, .3)], STEEL, 24)
    for s in (-1, 1):
        x, y = s * 58, 142 + up
        for a, b, c in ((-10, 10, -2), (5, 10, 7), (18, 2, 15)): spike(F, [(x + s * a, y + b, 6.4), (x + s * (a + c * .5), y + b + 13, 4.4), (x + s * (a + c), y + b + 27, .3)], HORN, 27, tex=bone(.7, 3, 7, 3))
        for i in (1, 0): q = 1 - i * .12; plate(F, IRON, [(x - s * 25 * q, y + 6 - i * 19), (x - s * 6, y + 15 - i * 17), (x + s * 16, y + 10 - i * 17), (x + s * 27 * q, y - 8 - i * 14), (x + s * 20 * q, y - 21 - i * 13), (x - s * 4, y - 20 - i * 15), (x - s * 21, y - 9 - i * 17)], 28 - i * 9, w=2.6, rise=5, belly=10 - i * 3, tex=bone(.4, 6, 13, 14 + s + i), soft=True)
        [F.g(44, soft=.4, gloss=.8).ball(GOLD, x + s * a, y + b, 2.2) for a, b in ((-13, 1), (3, 5), (15, -4), (6, -11))]
    x, y = j, 142 + up; [ear(F, ORC, INNER, x + s * 14, y + 6, 27, 14 + 10 * k.r, 8, 28, s, True, GOLD if s < 0 else None) for s in (-1, 1)]; brute(F, x, y, 21, 34, ORC, ('7a1008', 'e04010', 'ffa030'), .14 + .62 * k.r, 1.16, 1.2, 1.3, 6, seed=3, smile=.10)
    for i in range(9): t = i / 8; a = x - 1.5 + 3 * (i % 2); b = y + 17 + 3 * math.sin(t * 3); L = 20 + 12 * math.sin(math.pi * (.15 + .7 * t)); q = (t - .5) * 34; spike(F, [(a + q * .42, b - abs(q) * .16, 4.2), (a + q * .8, b + L * .6, 3.2), (a + q * 1.2 + 3, b + L, .3)], RED, 40 - abs(q) * .3, gloss=0, tex=sinew(1.0, 3, 9, i))


# ---- 2 the Goblin Chief: all ears, nose and elbows, crouched to spring, a jawbone for a blade -----------------------------------------------
GOBLIN = R('08120e 143020 26582a 4c8a30 8cc040 dcec84'); TEAL = R('06141c 0c3440 146872 24a49c 74e0c4 e0fff0'); AMBER = R('240a08 6a2a08 b4600c f0a020 ffd860 fff8c8')
def goblin_chief(F, k):
    up = 2 * k.b - 10 * k.w + 9 * k.r; j = 1.5 * k.j; sway = 2.5 * math.sin(k.b * math.pi) + 7 * k.r
    for s in (-1, 1):
        hip, knee, heel = (s * 17, 52 + up * .8), (s * 50, 46 + up * .5), (s * 41, 12); brawn(F, GOBLIN, hip, knee, 14, -6, 3, 41 + s); brawn(F, GOBLIN, knee, heel, 10, -2, 2, 43 + s); F.g(6, soft=1.4, tex=bone(.8, 3, 8, 4)).ball(BONE, *knee, 8.6, 8); spike(F, [(knee[0] + s * 2, knee[1] + 4, 4), (knee[0] + s * 9, knee[1] + 12, 2.6), (knee[0] + s * 10, knee[1] + 23, .3)], HORN, 12)
        F.g(2, soft=.8, tex=strokes(.8, 0, 6, 2, 4)).limb(LEATHER, *((s * 43.5 + math.sin(a) * 8, 27 - 2 * math.cos(a), 3) for a in (-1.4 + i * .4 for i in range(8)))); F.g(4, soft=2, tex=sinew(.7, 4, 9, 6)).ball(GOBLIN, s * 47, 7, 15, 7.5).ball(GOBLIN, s * 42, 11, 9, 8)
        for i in range(3): x = s * (44 + i * 8) - s * 4; F.g(8 + i * .3, soft=.8).limb(GOBLIN, (x - s * 4, 8, 4.6), (x + s * 4, 4.6, 4.2)); F.g(11 + i * .3, soft=.3, gloss=.7).limb(HORN, (x + s * 5, 5.4, 3), (x + s * 11, 4, 2), (x + s * 15, .6, .3))
    loose(F, LEATHER, 0, 56 + up * .8, 20, 40, 2, 61, 3, sway * .5, .95); rag(F, RED, -7, 7, 58 + up * .8, sway * .7, 14, 13, 16, 66, 4 + sway * .4, 1.0, 2)
    F.g(0, soft=5, tex=hide(.8, 5, 9, 5)).ball(GOBLIN, j * .3, 70 + up, 27, 21).ball(GOBLIN, j * .5, 92 + up, 38, 22); [F.g(6, soft=1.6, tex=sinew(.9, 4, 14, 21 + s)).ball(GOBLIN, s * 16 + j * .5, 92 + up, 17, 12, a=-s * 14) for s in (-1, 1)]; [F.g(5, soft=1, tex=sinew(.5, 3, 9, 3)).limb(GOBLIN, *curve((s * 3, 82 + up - i * 6, 1.8), (s * 15, 79 + up - i * 6, 2.6), (s * 25, 83 + up - i * 7, 1.6), n=4)) for i in range(3) for s in (-1, 1)]
    F.g(14, soft=1, flat=.7, tex=strokes(.7, 0, 8, 2.6, 3)).limb(LEATHER, *((math.sin(a) * 29, 58 + up * .8 - 4 * math.cos(a), 4.6) for a in (-1.45 + i * .29 for i in range(11)))); [cranium(F, a, 52 + up * .8 - abs(a) * .1, 6.6, 19, GLOW['fire'], teeth=4, turn=-a * .6) for a in (-21, 21)]; F.g(20, soft=.8, gloss=.7).ball(GOLD, 0, 53 + up * .8, 7, 7); F.g(24, soft=.4, gloss=.7).ball(GLOW['fire'], 0, 53 + up * .8, 3.6)
    n = 13
    for i in range(n): a = -1.35 + i * 2.7 / (n - 1); x, y = math.sin(a) * 33 + j * .5, 101 + up - 20 * math.cos(a); L = 13 - 4 * abs(a); F.g(17, soft=.4).ball(LEATHER, x, y, 2.6); spike(F, [(x, y - 1, 2.6), (x + math.sin(a) * 1.5, y - L * .6, 2.2), (x + math.sin(a) * 1, y - L, .3)], BONE, 19 + (i % 2) * 2, tex=bone(.6, 3, 7, i))
    S, E, G = (-38, 102 + up), mix(k, (-68, 76), (-72, 82), (-76, 112)), mix(k, (-86, 34), (-62, 40), (-98, 142)); brawn(F, GOBLIN, S, E, 12, 4, 3, 31); brawn(F, GOBLIN, E, G, 10, 8, 3, 33, end=.62); [F.g(16, soft=.6, gloss=.7).limb(GOLD, *((E[0] + (G[0] - E[0]) * t + math.cos(q) * 8 * along(E, G)[2][0], E[1] + (G[1] - E[1]) * t + math.cos(q) * 8 * along(E, G)[2][1], 1.8) for q in (i * .52 for i in range(7)))) for t in (.62, .78)]; talons(F, GOBLIN, *G, 10.5, 14, mix(k, 4, -20, -160), 1.15, .7, HORN, -1 if k.r > .5 else 1)
    G, tip = mix(k, (74, 78), (58, 92), (82, 132)), mix(k, 24, -40, 58); S, E = (38, 102 + up), mix(k, (70, 92), (72, 100), (74, 114)); brawn(F, GOBLIN, S, E, 12, 4, 3, 37); brawn(F, GOBLIN, E, G, 10, 8, 2, 39, end=.7)
    with F.on(*G, -tip):
        grip(F, GOBLIN, 0, 0, 9, 26); F.g(20, soft=.7, tex=strokes(.8, 90, 9, 2, 6)).limb(WOOD, (0, -36, 3.2), (0, 40, 3.2)); F.g(22, soft=.5, tex=shells(.6, 3, 0)).limb(LEATHER, (0, 28, 4.4), (0, 42, 4.6)); [quill(F, 0, -30, a, 17, 3.4, r, 22 + i, i) for i, (a, r) in enumerate(((150, RED), (196, TEAL), (174, AMBER)))]
        F.g(20, soft=1, tex=bone(1.0, 4, 10, 7)).limb(BONE, *curve((0, 34, 5), (1, 56, 7), (12, 76, 7), (32, 84, 5.4), (50, 76, 3), (60, 62, .4), n=5)); [spike(F, [(a, b, 3.2), (a + c * .6, b + e * .6, 2.4), (a + c, b + e, .3)], BONE, 21, tex=bone(.5, 3, 6, 3)) for a, b, c, e in ((7, 60, 9, -9), (15, 70, 8, -12), (25, 77, 6, -14), (36, 78, 3, -14), (46, 74, 0, -13))]
    for s in (-1, 1): x, y = s * 40, 108 + up; F.g(18, soft=2, tex=strokes(1.3, 90 - s * 20, 7, 2, 9 + s)).ball(LEATHER, x, y - 2, 17, 12); [F.g(20 + i % 2, soft=.6, tex=strokes(1, 90, 5, 1.6, i)).limb(LEATHER, (x + s * a, y - 6, 4), (x + s * (a * 1.3), y - 16, 2.8), (x + s * (a * 1.45), y - 23, .4)) for i, a in enumerate((-12, -5, 3, 11))]
    skull_x, skull_y = -42, 113 + up; cranium(F, skull_x, skull_y, 12.5, 26, GLOW['fire'], teeth=5, turn=10); [spike(F, [(skull_x + s * 9, skull_y + 7, 4), (skull_x + s * 19, skull_y + 12, 3), (skull_x + s * 21, skull_y + 26, .3)], HORN, 27) for s in (-1, 1)]; [spike(F, [(42 + a, 112 + up, 4.6), (42 + a * 1.7, 126 + up, 3), (42 + a * 2.6, 142 + up - a * .4, .3)], HORN, 26 + a * .1) for a in (-6, 3, 12)]
    x, y = 2 + j, 112 + up
    for i in range(11): t = i / 10 * 2 - 1; L = 54 - 15 * t * t + 3 * (i % 2); quill(F, x + math.sin(t * 1.3) * 20, y + 12 + 4 * math.cos(t * 1.4), t * 74 + sway * .6, L, 7.4, (RED, TEAL, AMBER)[i % 3], 28 - abs(t) * 8 + (i % 2) * 5, i)
    for s in (-1, 1): ear(F, GOBLIN, INNER, x + s * 15, y + 2, 50, 12 + 12 * k.r - 8 * k.w, 13, 33, s, True, GOLD); [F.g(40, soft=.4, gloss=.8).ball(GOLD, x + s * (40 + i * 6), y + 8 + i * 2, 2.4) for i in range(2)]
    brute(F, x, y, 22, 38, GOBLIN, ('8a2008', 'f07010', 'ffd040'), .16 + .60 * k.r, 1.20, 1.15, 0, 10, seed=5, wide=1.08, smile=.34, beak=.42)
    F.g(52, soft=.6, tex=strokes(.8, 0, 6, 2, 3)).limb(LEATHER, *((x + math.sin(a) * 23.5, y + 14 - 5 * math.cos(a), 4) for a in (-1.4 + i * .35 for i in range(9)))); [F.g(57, soft=.4, gloss=.7).ball(r, x + math.sin(a) * 23, y + 14 - 5 * math.cos(a), 3) for a, r in ((-.9, GLOW['blue']), (-.42, GOLD), (0, GLOW['fire']), (.42, GOLD), (.9, GLOW['blue']))]


# ---- the Goblin King of the raids: as wide as he is high, a stolen crown, a stolen cloak, a belly full of stolen dinners -------------------
ERMINE = R('2c2434 5c5064 9a90a0 d0c8cc f4f0ea ffffff')
def goblin_king(F, k):
    up = 2.2 * k.b - 9 * k.w + 7 * k.r; j = 1.5 * k.j; sway = 2.5 * math.sin(k.b * math.pi) + 7 * k.r
    for s in (-1, 1): cape(F, RED, PLUM, (62, 138 + up), 4, (44 + 5 * k.r, 104 + 14 * k.r), -40, k, s, 6, 15 if s > 0 else 19, sway, (0, 8)); [F.g(-26 + (i % 2) * 3, soft=3, tex=strokes(1.2, 60 * s, 5, 2, i)).ball(ERMINE, s * (46 + i * 11 + (sway * (1 + i / 6) * .6 if i > 2 else 0)), 7 + abs(i - 2) * 1.5 + i * i * .35, 8, 6.4) for i in range(6)]
    for s in (-1, 1):
        hip, knee, heel = (s * 24, 46 + up * .6), (s * 48, 32 + up * .3), (s * 47, 10); brawn(F, GOBLIN, hip, knee, 17, -4, 3, 41 + s); brawn(F, GOBLIN, knee, heel, 13, 0, 2, 43 + s); F.g(4, soft=2, tex=sinew(.7, 4, 9, 6)).ball(GOBLIN, s * 52, 7, 17, 8).ball(GOBLIN, s * 47, 12, 11, 9)
        for i in range(3): x = s * (46 + i * 9) - s * 4; F.g(9 + i * .3, soft=.8).limb(GOBLIN, (x - s * 4, 8, 5), (x + s * 4, 4.8, 4.6)); F.g(12 + i * .3, soft=.3, gloss=.7).limb(HORN, (x + s * 5, 5.4, 3), (x + s * 11, 3.6, 2), (x + s * 14, .6, .3))
    loose(F, PLUM, 0, 44 + up * .5, 30, 34, 4, 61, 3, sway * .4); F.g(0, soft=6, tex=hide(.7, 6, 11, 5)).ball(GOBLIN, j * .3, 74 + up * .8, 54 + 3 * k.r, 44).ball(GOBLIN, j * .5, 116 + up, 50, 28); belly = R('1c2410 48501c 868a34 c0bc58 ece890 fffcd4'); F.g(16, soft=4, tex=hide(.6, 5, 12, 8)).ball(belly, j * .4, 70 + up * .8, 38 + 2 * k.b + 2 * k.r, 34); F.dot(j * .4, 58 + up * .8, 2.6, '1c2410', 1.8)
    for a, b, c, e in ((-22, 84, -10, 66), (-27, 78, -15, 60), (20, 60, 28, 76)): F.line([(a, b + up * .8), ((a + c) / 2 + 1, (b + e) / 2 + up * .8), (c, e + up * .8)], '6a1a14', 1); [F.line([(a + (c - a) * t - 2.4, b + (e - b) * t + up * .8 - 1), (a + (c - a) * t + 2.4, b + (e - b) * t + up * .8 + 1)], '1c2410', 1) for t in (.2, .5, .8)]
    F.g(34, soft=1, flat=.7, tex=strokes(.7, 0, 9, 3, 3)).limb(LEATHER, *((math.sin(a) * 50, 44 + up * .6 - 8 * math.cos(a), 6) for a in (-1.4 + i * .28 for i in range(11)))); F.g(40, soft=1, gloss=.8).ball(GOLD, 0, 36 + up * .6, 10, 9); F.g(46, soft=.5, gloss=.8).ball(GLOW['rose'], 0, 36 + up * .6, 5, 4.6); [F.g(38, soft=1, tex=strokes(.7, 90, 6, 2, i)).ball(LEATHER, q, 34 + up * .6 - abs(q) * .02, 7, 9) for i, q in enumerate((-30, 30))]; [F.g(44, soft=.4, gloss=.8).ball(GOLD, q, 43 + up * .6, 2.6) for q in (-32, -27, 28, 33)]
    S, E, G = (-52, 126 + up), mix(k, (-84, 96), (-88, 92), (-92, 124)), mix(k, (-80, 58), (-58, 66), (-108, 158)); brawn(F, GOBLIN, S, E, 17, 8, 3, 31); brawn(F, GOBLIN, E, G, 14, 14, 3, 33, end=.7); F.g(24, soft=.8, gloss=.8).limb(GOLD, *((E[0] + (G[0] - E[0]) * .78 + math.cos(q) * 11 * along(E, G)[2][0], E[1] + (G[1] - E[1]) * .78 + math.cos(q) * 11 * along(E, G)[2][1], 3) for q in (i * .52 for i in range(7)))); talons(F, GOBLIN, *G, 12.5, 24, mix(k, 6, -18, -158), 1.1, .75, HORN, -1 if k.r > .5 else 1)
    G, tip = mix(k, (84, 74), (70, 86), (88, 134)), mix(k, 6, -22, 28); S, E = (52, 126 + up), mix(k, (88, 100), (90, 108), (90, 122)); brawn(F, GOBLIN, S, E, 17, 8, 3, 37); brawn(F, GOBLIN, E, G, 14, 14, 3, 39, end=.7)
    with F.on(*G, -tip):
        grip(F, GOBLIN, 0, 0, 11, 32); F.g(28, soft=.6, gloss=.8, tex=shells(.4, 9, 0)).limb(GOLD, (0, -62, 3.4), (0, 70, 3.4)); F.g(30, soft=.6, gloss=.8).ball(GOLD, 0, -62, 5.4); [F.g(31, soft=.6, gloss=.8).ball(GOLD, 0, b, 5.4, 3) for b in (20, 62)]
        [spike(F, [(s * 3, 66, 3.4), (s * 15, 74, 3.4), (s * 15, 90, 2.6), (s * 5, 101, .4)], GOLD, 31, gloss=.8) for s in (-1, 1)]; F.g(33, soft=.6, gloss=.9).ball(GLOW['rose'], 0, 83, 9.4, 10.6)
    x, y = 2 + j, 140 + up
    for i in range(15): a = -1.62 + i * 3.24 / 14; F.g(38 - abs(a) * 7 + (i % 2) * 2, soft=2.4, tex=strokes(1.2, 90 - math.degrees(a) * .8, 6, 2, i)).ball(ERMINE, x + math.sin(a) * 57, 128 + up - 25 * math.cos(a), 11.5, 10.5); i % 2 and spike(F, [(x + math.sin(a) * 56, 126 + up - 25 * math.cos(a), 2.6), (x + math.sin(a) * 58, 117 + up - 26 * math.cos(a), .4)], IRON, 48 - abs(a) * 7, gloss=0)
    F.g(40, soft=.8, gloss=.8).ball(GOLD, x, 97 + up, 8, 8.6); F.g(46, soft=.5, gloss=.8).ball(GLOW['blue'], x, 97 + up, 4.6, 5.2)
    for s in (-1, 1): ear(F, GOBLIN, INNER, x + s * 20, y + 6, 62, 14 + 10 * k.r - 8 * k.w, 16, 42, s, True, GOLD)
    brute(F, x, y, 27, 48, GOBLIN, ('8a2008', 'f07010', 'ffd040'), .20 + .52 * k.r, 1.24, 1.4, .8, 10, seed=5, wide=1.14, smile=.30, beak=.16); F.g(82, over=True, soft=.5, gloss=.8).limb(GOLD, *((x + 7 + math.sin(t) * 3.4, y - 9 + math.cos(t) * 3.4, 1.1) for t in (i * .7 for i in range(10))))
    with F.on(x - 1, y + 21, 7):
        for i, (a, h) in enumerate(((-21, 18), (-11, 23), (0, 30), (11, 23), (21, 18))): F.g(66 - abs(a) * .3, soft=.5, gloss=.75).slab(GOLD, [(a - 6.4, 2 - abs(a) * .1), (a * 1.05 - 3, 11), (a * 1.18, h), (a * 1.05 + 3, 11), (a + 6.4, 2 - abs(a) * .1)], rise=3, wide=3); F.g(70 - abs(a) * .3, soft=.4, gloss=.8).ball(GOLD, a * 1.2, h + 2, 2.8); F.g(71 - abs(a) * .3, soft=.4, gloss=.8).ball(GLOW[('blue', 'rose', 'green', 'rose', 'blue')[i]], a * 1.08, 10, 2.6)
        F.g(68, soft=.5, gloss=.8).limb(GOLD, *((math.sin(a) * 25, 3 - 6 * math.cos(a), 3.8) for a in (-1.4 + i * .35 for i in range(9)))); [F.g(76, soft=.4, gloss=.8).ball(GLOW[c], math.sin(a) * 24, 3 - 6 * math.cos(a), 2.6) for a, c in ((-.9, 'green'), (-.45, 'rose'), (0, 'blue'), (.45, 'rose'), (.9, 'green'))]


# ---- the Ogre of the raids: a hill of muscle on short legs, one fist on the ground, a whole tree for a club -----------------------------------
OGRE = R('150a0e 3c1c1a 74402a ac6c3c dca060 fcd8a0'); BELLY = R('2a1614 603426 a06a40 d0a066 f0d098 fff0c8')
def ogre(F, k):
    up = 2.2 * k.b - 10 * k.w + 8 * k.r; j = 1.5 * k.j; sway = 2 * math.sin(k.b * math.pi) + 5 * k.r
    for s in (-1, 1):
        hip, knee, heel = (s * 24, 46 + up * .7), (s * 52, 34 + up * .4), (s * 50, 10); brawn(F, OGRE, hip, knee, 19, -4, 3, 41 + s); brawn(F, OGRE, knee, heel, 14, 0, 2, 43 + s); F.g(4, soft=2, tex=sinew(.7, 4, 9, 6)).ball(OGRE, s * 55, 8, 18, 8.4).ball(OGRE, s * 50, 13, 12, 9)
        for i in range(3): x = s * (48 + i * 10) - s * 4; F.g(9 + i * .3, soft=.8).limb(OGRE, (x - s * 4, 8, 5.4), (x + s * 4, 5, 5)); F.g(12 + i * .3, soft=.3, gloss=.6).limb(HORN, (x + s * 6, 5.6, 3.6), (x + s * 11, 4, 2.6), (x + s * 14, .8, .6))
        F.g(9, soft=.8, tex=strokes(.9, 0, 5, 2, 4)).limb(LEATHER, *((s * 51 + math.sin(a) * 13, 22 - 3 * math.cos(a), 3.4) for a in (-1.4 + i * .4 for i in range(8))))
    F.g(0, soft=6, tex=hide(.8, 6, 11, 5)).ball(OGRE, j * .3, 76 + up * .8, 48, 40).ball(OGRE, j * .5, 116 + up, 60, 32); F.g(12, soft=4, tex=hide(.7, 5, 12, 8)).ball(BELLY, j * .4, 70 + up * .8, 36 + 1.5 * k.b + 2 * k.r, 32); [F.g(13, soft=2.4, tex=sinew(.9, 5, 18, 21 + s)).ball(OGRE, s * 25 + j * .5, 112 + up, 27, 18, a=-s * 10) for s in (-1, 1)]; F.dot(j * .4, 60 + up * .8, 2.8, '2a1614', 2)
    for q in ([(-34, 96), (-22, 88), (-8, 84)], [(-31, 89), (-19, 81), (-6, 78)], [(14, 64), (20, 74), (22, 88)]): F.line([(a, b + up * .8) for a, b in q], '6e1a18', 1.4); F.line([(a, b + 1.4 + up * .8) for a, b in q], 'fcd8a0', .5)
    loose(F, LEATHER, 0, 48 + up * .6, 36, 38, 18, 61, 5, sway * .4, .95); F.g(34, soft=1, flat=.7, tex=shells(.9, 6, 2.0, 3)).limb(LEATHER, *((math.sin(a) * 47, 49 + up * .6 - 8 * math.cos(a), 5.4) for a in (-1.4 + i * .28 for i in range(11)))); cranium(F, 0, 38 + up * .6, 12.5, 42, GLOW['fire'], teeth=6, gape=.2); [spike(F, [(q * 10, 44 + up * .6, 3.6), (q * 20, 48 + up * .6, 3), (q * 22, 60 + up * .6, .3)], HORN, 40) for q in (-1, 1)]; [cranium(F, q, 38 + up * .6 + abs(q) * .06, 7, 40, GLOW['fire'], teeth=4, turn=-q * .4) for q in (-31, 31)]
    S, E, G = (-60, 128 + up), mix(k, (-94, 84), (-92, 78), (-104, 116)), mix(k, (-94, 30), (-86, 26), (-112, 154)); brawn(F, OGRE, S, E, 22, 6, 4, 31); brawn(F, OGRE, E, G, 18, 12, 3, 33, end=.76); F.g(24, soft=1, flat=.8, tex=strokes(.9, 20, 6, 2.4, 5)).limb(LEATHER, *((E[0] + (G[0] - E[0]) * t, E[1] + (G[1] - E[1]) * t, 17 - 4 * t) for t in (.50, .82))); [spike(F, [(E[0] + (G[0] - E[0]) * t - 10, E[1] + (G[1] - E[1]) * t, 3.6), (E[0] + (G[0] - E[0]) * t - 23, E[1] + (G[1] - E[1]) * t + 6, .3)], STEEL, 30) for t in (.55, .78)]
    k.r > .5 and talons(F, OGRE, G[0], G[1] + 4, 16, 20, -165, 1.0, .8, HORN, -1) or knuckles(F, OGRE, G[0], G[1] - 9, 17, 22, 4)
    G, tip = mix(k, (82, 92), (66, 100), (88, 142)), mix(k, 20, -30, 32); S, E = (60, 128 + up), mix(k, (92, 108), (92, 118), (100, 126)); brawn(F, OGRE, S, E, 22, 6, 4, 37); brawn(F, OGRE, E, G, 18, 12, 3, 39, end=.76)
    with F.on(*G, -tip):
        grip(F, OGRE, 0, 0, 14, 36); trunk = strokes(1.2, 90, 16, 2.6, 6); F.g(28, soft=2, tex=trunk).limb(WOOD, (0, -34, 7), (0, 14, 7.5), (0, 44, 13), (1, 74, 17.5), (0, 96, 16), (0, 104, 11)); F.g(30, soft=.8).ball(WOOD, 0, -36, 8.6, 6)
        for b, w in ((38, 13.6), (62, 18), (88, 18.4)): F.g(33, soft=.6, gloss=.6, flat=.95, tex=bone(.4, 4, 9, b)).limb(IRON, (-w, b + 1, 3.4), (-w * .5, b - 2.4, 3.6, 5), (w * .5, b - 2.4, 3.6, 5), (w, b + 1, 3.4))
        for a, b, c in ((-1, 50, 13), (1, 52, 14), (-1, 76, 17), (1, 75, 17), (-1, 97, 14), (1, 96, 14)): spike(F, [(a * c, b, 4.6), (a * (c + 9), b + 3, 2.8), (a * (c + 18), b + 5, .3)], STEEL, 31)
        for a, b in ((-5, 51), (6, 54), (-7, 76), (5, 75), (0, 98)): F.g(44, soft=.4, gloss=.6).ball(STEEL, a, b, 4.2); F.g(48, soft=.3, gloss=.7).ball(STEEL, a - .4, b + .6, 1.9)
    x, y = -64, 138 + up; [spike(F, [(x + a, y + b, 6), (x + a - 4 + c * .3, y + b + 15, 4), (x + a - 6 + c, y + b + 30, .3)], HORN, 27, tex=bone(.7, 3, 7, 3)) for a, b, c in ((12, 8, 6), (-4, 8, -3), (-18, 0, -12))]
    for i in (1, 0): plate(F, STEEL, [(x + 28, y + 7 - i * 18), (x + 8, y + 16 - i * 17), (x - 16, y + 11 - i * 17), (x - 29, y - 7 - i * 14), (x - 22, y - 21 - i * 13), (x + 4, y - 20 - i * 15), (x + 23, y - 9 - i * 17)], 30 - i * 9, IRON, w=3, rise=5, belly=11 - i * 3, tex=bone(.55, 6, 13, 14 + i), soft=True)
    [F.g(47, soft=.4, gloss=.7).ball(IRON, x + a, y + b, 2.5) for a, b in ((14, 1), (-3, 5), (-17, -4), (-7, -12))]; F.g(24, soft=1, flat=.7, tex=strokes(.7, 40, 9, 3, 4)).limb(LEATHER, *curve((-46, 124 + up, 5), (-6, 108 + up, 5.4), (46, 122 + up, 5), n=5))
    [F.g(26 + i % 2, soft=2, tex=strokes(1.3, 90 - i * 9, 7, 2, i)).limb(IRON, (62 + a, 146 + up - abs(a) * .3, 7), (66 + a * 1.4, 131 + up, 5.4), (68 + a * 1.6, 120 + up, .5)) for i, a in enumerate((-20, -10, 0, 10, 20))]
    x, y = j, 137 + up
    for s in (-1, 1): ear(F, OGRE, INNER, x + s * 20, y + 2, 28, 4 + 10 * k.r, 10, 34, s, True, GOLD if s > 0 else None); spike(F, [(x + s * 17, y + 17, 9), (x + s * 38, y + 20, 8.4), (x + s * 54, y + 34, 6), (x + s * 50, y + 60, .4)], HORN, 40, tex=shells(.7, 6, 2.0, 2))
    for i in range(9): q = i / 8 * 2 - 1; spike(F, [(x + q * 13, y + 20 - q * q * 4, 4.6), (x + q * 19 + 2, y + 33 - q * q * 5, 3.4), (x + q * 25 + 5, y + 43 - q * q * 9 + 3 * (i % 2), .3)], IRON, 44 - abs(q) * 5, gloss=0, tex=sinew(1.1, 3, 8, i))
    brute(F, x, y, 27, 42, OGRE, ('7a1008', 'e04010', 'ffb040'), .20 + .58 * k.r, 1.16, 1.5, 1.45, 7, seed=7, wide=1.04, smile=.12, beak=.06)


# ---- 7 the Lich: a crowned skull above an empty robe that never touches the ground ---------------------------------------------------------
NIGHT = R('080816 121840 24387a 3e5eb0 7298e0 c0dcff'); PAGE = R('3a2a24 8a6c48 c8aa74 ecd8a4 fff6d8 ffffff')
def soul(F, x, y, r, a, z, glow='green', back=False):
    """A small ghost: a burning face and the tail it draws behind it."""
    t = math.radians(a); q = lambda d, o: (x + math.sin(t) * d + math.cos(t) * o, y - math.cos(t) * d + math.sin(t) * o); g = GLOW[glow]; F.g(z, soft=2, lit=1.78).limb(g, *curve((*q(0, 0), r), (*q(r * 1.5, r * .3), r * .74), (*q(r * 2.7, -r * .3), r * .42), (*q(r * 4.0, r * .5), .3), n=5)); [F.dot(*q(-r * .1, e * r * .36), r * .24, g[0], r * .30) for e in (-1, 1)]; F.dot(*q(r * .52, 0), r * .20, g[0], r * .28)


def lich(F, k):
    up = 12 + 3 * k.b - 6 * k.w + 10 * k.r; j = 1.5 * k.j; sway = 3 * math.sin(k.b * math.pi) + 6 * k.r; t = k.b * math.pi
    for i, (a, b, r, c) in enumerate(((-96, 150, 7, 120), (100, 34, 6.4, -70), (-112, 52, 6, -64), (66, 178, 5.6, -120))): soul(F, a * (1 + .10 * k.r) + 3 * math.sin(t + i * 2), b + 4 * math.cos(t + i) + 8 * k.r, r + k.r, c + 10 * math.sin(t + i), -30)
    for s in (-1, 1): cape(F, NIGHT, PLUM, (44, 140 + up), 8, (34 + 6 * k.r, 78 + 20 * k.r), -36, k, s, 5, 25 if s > 0 else 29, sway, (0, 12))
    for i in range(7): q = i / 6 * 2 - 1; rag(F, NIGHT if i % 2 else PLUM, q * 24 - 8, q * 24 + 8, 96 + up, q * (50 + 9 * k.r) + sway * .8 * math.sin(i * 1.4), 10 + 5 * abs(q) + 3 * (i % 2), 21, -8 + (1 - abs(q)) * 6 + (i % 2) * 6, 81 + i, q * 6 + sway * .5, .95, 3, bow=q * 7, tilt=-q * .2)
    F.g(4, soft=3, tex=strokes(1.0, 88, 18, 3.2, 7)).limb(NIGHT, (0, 142 + up, 24), (0, 118 + up, 23), (0, 96 + up, 25)); ribs(F, j * .4, 122 + up, 20, 34, 28, 4)
    for s in (-1, 1): rag(F, NIGHT, s * 19 - 11, s * 19 + 11, 148 + up, s * 25, 34 + up * .8, 24, 32, 91 + s, s * 5 + sway * .3, 1.0, 2, bow=s * 5, tilt=s * .1); F.g(42, soft=.5, gloss=.7).limb(GOLD, *curve((s * 9, 148 + up, 1.9), (s * 12, 110 + up, 1.9), (s * 11, 74 + up, 1.9), (s * 14, 40 + up * .8, 1.6), n=5))
    rag(F, RED, -9, 9, 100 + up, sway * .4, 18 + up * .5, 17, 36, 95, sway * .5, 1.0, 3); [F.g(46, soft=.5, gloss=.7).slab(GOLD, [(sway * .2 * (i + 1) * .5, 84 + up - i * 19), (-5 + sway * .1 * i, 78 + up - i * 19), (sway * .2 * (i + 1) * .5, 71 + up - i * 19), (5 + sway * .1 * i, 78 + up - i * 19)], rise=2, wide=3) for i in range(3)]; [F.g(49, soft=.4, lit=.5).ball(GLOW['green'], sway * .12 * i, 78 + up - i * 19, 2.6) for i in range(3)]
    F.g(44, soft=.8, gloss=.7).limb(GOLD, *((math.sin(a) * 27, 98 + up - 5 * math.cos(a), 3.4) for a in (-1.4 + i * .35 for i in range(9)))); cranium(F, 0, 94 + up, 8, 50, GLOW['green'], teeth=4)
    H_ = mix(k, (-76, 98), (-56, 92), (-88, 148)); G = mix(k, (76, 100), (62, 98), (80, 140))
    for s, P in ((-1, H_), (1, G)):
        S = (s * 42, 138 + up); E = ((S[0] + P[0]) / 2 + s * 12, (S[1] + P[1] + up) / 2 - 10 + 8 * k.r); P = (P[0], P[1] + up); F.g(20, soft=2, tex=strokes(1.0, 60 * s, 12, 3, 5)).limb(NIGHT, (*S, 13), (*E, 14), (P[0] - s * 6, P[1] + 2, 12)); bones(F, E, P, 4.6, 22, seed=5)
        for i in range(4): q = i / 3; a, b = E[0] + (P[0] - E[0]) * q, E[1] + (P[1] - E[1]) * q; rag(F, (NIGHT, PLUM)[i % 2], a - 8, a + 8, b, a + s * 5 - sway * s * .4, b - 38 - 14 * q, 15, 17 + (i % 2) * 5, 101 + i + s, s * 4, .95, 2)
        F.g(32, soft=.6, gloss=.7).limb(GOLD, *((P[0] - s * 7 + math.cos(q) * 3 * s, P[1] + 1 + math.sin(q) * 12, 2.2) for q in (-1.5 + i * .5 for i in range(7))))
    H_, G = (H_[0], H_[1] + up), (G[0], G[1] + up); talons(F, BONE, *H_, 8.2, 34, mix(k, -96, -80, -130), 1.0, .55, HORN, 1, thin=True, tex=bone(.7, 3, 7, 2))
    with F.on(H_[0] - 20, H_[1] + 24 + 3 * k.b, 7 + 5 * math.sin(t)):
        F.g(26, soft=.8).slab(LEATHER, [(-25, -10), (0, -14), (25, -10), (25, 13), (0, 9), (-25, 13)], rise=2)
        for s in (-1, 1): F.g(30, soft=1, tex=strokes(.35, 0, 9, 2.2, 3)).slab(PAGE, [(0, -10), (s * 9, -7), (s * 23, -7.6), (s * 23, 14), (s * 9, 14.6), (0, 11)], rise=2, wide=5, belly=1); [F.line([(s * 5, 9 - i * 4), (s * (19 - 4 * (i == 3)), 9.6 - i * 4)], '6c1c2c' if i == 0 else '5a4434', .8) for i in range(4)]
        F.g(36, soft=.5, gloss=.6).ball(GLOW['rose'], 0, -13, 2.6)
    [F.g(38, soft=1, lit=.75).ball(GLOW['green'], H_[0] - 20 + math.sin(t + i * 1.7) * 15, H_[1] + 50 + i * 9 + 3 * math.cos(t + i), 3.4 - i * .7) for i in range(4)]
    with F.on(*G, mix(k, -6, 10, -16)):
        grip(F, BONE, 0, 0, 8, 40, thin=True); F.g(36, soft=.7, tex=strokes(1.0, 90, 12, 1.8, 6)).limb(WOOD, *curve((-2, -92, 1.8), (1, -50, 3), (-1, 0, 3.2), (1, 36, 3.4), (0, 58, 4), n=5)); [F.g(38, soft=.5, gloss=.7).ball(GOLD, 0, b, 4.6, 2.6) for b in (22, 52)]
        [spike(F, [(s * 2, 56, 3.6), (s * 15, 64, 3.6), (s * 17, 80, 2.8), (s * 8, 95, .4)], GOLD, 38, gloss=.7) for s in (-1, 1)]; [spike(F, [(s * 14, 66, 2.4), (s * 23, 70, 2), (s * 27, 80, .3)], GOLD, 37, gloss=.7) for s in (-1, 1)]; q = 1 + .35 * k.r + .08 * math.sin(t * 2)
        F.g(41, soft=3, lit=1.92).limb(GLOW['green'], *curve((0, 70, 8 * q), (1, 80, 8.6 * q), (-3 * q, 92 * (1 + .04 * k.r), 5 * q), (3, 104 + 14 * k.r, .4), n=5)).limb(GLOW['green'], (5, 78, 4 * q), (9 * q, 92, .4)).limb(GLOW['green'], (-5, 78, 4 * q), (-10 * q, 89, .4))
    for s in (-1, 1):
        x, y = s * 46, 146 + up; [spike(F, [(x + s * a, y + 6, 4.6), (x + s * (a + 4 + c * .5), y + 19, 3), (x + s * (a + c), y + 32, .3)], HORN, 45) for a, c in ((4, 3), (15, 14))]; plate(F, NIGHT, [(x - s * 20, y + 8), (x - s * 4, y + 13), (x + s * 15, y + 7), (x + s * 23, y - 8), (x + s * 14, y - 17), (x - s * 6, y - 14), (x - s * 19, y - 7)], 40, w=2.4, rise=4, belly=9, tex=strokes(.9, 60 * s, 10, 3, 3), soft=True, gloss=.2); cranium(F, x + s * 2, y - 1, 9.4, 54, GLOW['green'], teeth=4, turn=-s * 10)
    x, y = j, 158 + up
    for s in (-1, 1):                                                                                      # the tall collar, and thin white hair
        for i in (1, 0): plate(F, (NIGHT, PLUM)[i], [(x + s * (9 + i * 7), y - 22), (x + s * (20 + i * 8), y - 8), (x + s * (23 + i * 10), y + 12), (x + s * (32 + i * 14), y + 38 - i * 9), (x + s * (16 + i * 10), y + 20), (x + s * (10 + i * 8), y - 2)], 34 - i * 8, w=1.9, rise=2.5, belly=3, tex=strokes(.9, 80, 14, 3, 5), gloss=.1)
        [F.g(47, soft=.6, tex=sinew(.8, 3, 9, i)).limb(ERMINE, *curve((x + s * (12 - i), y + 4, 2.4), (x + s * (16 + i * 2), y - 14, 2.4), (x + s * (12 + i * 4), y - 34 - i * 7, .3), n=4)) for i in range(3)]
    cranium(F, x, y, 16, 46, GLOW['green'], gape=.12 + .75 * k.r + .1 * k.w, teeth=6, lit=.30); [F.g(52 - abs(q) * .3, soft=.6, tex=sinew(.8, 3, 9, i)).limb(ERMINE, *curve((x + q, y - 15 - 9 * k.r, 2.6), (x + q * 1.3, y - 27 - 9 * k.r, 2.4), (x + q * .8 + 2, y - 43 + abs(q) * 1.6 - 9 * k.r, .3), n=4)) for i, q in enumerate((-8, -4, 0, 4, 8))]
    for i, (a, h) in enumerate(((-17, 20), (-9, 25), (0, 36), (9, 25), (17, 20))): F.g(56 - abs(a) * .2, soft=.5, gloss=.75).slab(GOLD, [(x + a - 5, y + 10 - abs(a) * .16), (x + a * 1.1 - 2.6, y + 20), (x + a * 1.22, y + 10 + h), (x + a * 1.1 + 2.6, y + 20), (x + a + 5, y + 10 - abs(a) * .16)], rise=3, wide=3)
    F.g(60, soft=.5, gloss=.75).limb(GOLD, *((x + math.sin(a) * 19, y + 12 - 5 * math.cos(a), 3.0) for a in (-1.4 + i * .35 for i in range(9)))); [F.g(64, soft=.4, lit=.35).ball(GLOW['green'], x + math.sin(a) * 18, y + 12 - 5 * math.cos(a), r) for a, r in ((-.8, 2.4), (0, 3.6), (.8, 2.4))]


# ---- 9 the Phantom Knight: armour with nobody in it, only violet fire ------------------------------------------------------------------------
GHOST = R('0a0a1c 1e2248 3c4680 6876b4 a8b6e4 f4f6ff'); SHROUD = R('0c0618 201040 3c2078 6438b4 9c70e8 dcc0ff')
def mailed(F, A, B, r, z, ramp=GHOST, seed=0, spur=0):
    """A limb in plate, one hoop over the next."""
    L, u, v = along(A, B); F.g(z, soft=1.2, gloss=.5, tex=shells(.7, r * .9, r * .35, seed)).limb(ramp, (*A, r * 1.06), (A[0] + u[0] * L * .5, A[1] + u[1] * L * .5, r * .98), (*B, r * .74)); F.g(z + 7, soft=1, gloss=.6).ball(ramp, *B, r * .84); spur and spike(F, [(B[0] + spur * r * .4, B[1], r * .42), (B[0] + spur * r * 1.4, B[1] + r * .5, r * .28), (B[0] + spur * r * 2.1, B[1] + r * 1.5, .3)], GOLD, z + 8, gloss=.7)


def blaze(F, x, y, w, h, z, glow, t, lean=0.0, n=5, lit=1.62, seed=0):
    """Fire as a few tongues that never stand still."""
    g = F.g(z, soft=2.4, lit=lit)
    for i in range(n): q = i / max(1, n - 1) * 2 - 1; L = h * (1 - .50 * abs(q)) * (.90 + .16 * math.sin(t * 2 + i * 2.1 + seed)); g.limb(GLOW[glow], *curve((x + q * w * .62, y, w * .36), (x + q * w * .80 + 2 * math.sin(t + i), y + L * .36, w * .30), (x + q * w * .50 + lean * L * .6, y + L * .72, w * .16), (x + q * w * .62 + lean * L + 3 * math.sin(t + i * 1.7), y + L, .3), n=4))


def phantom_knight(F, k):
    up = 2 * k.b - 8 * k.w + 6 * k.r; j = 1.5 * k.j; sway = 3 * math.sin(k.b * math.pi) + 9 * k.r; t = k.b * math.pi
    for s in (-1, 1):
        cape(F, SHROUD, PLUM, (44, 142 + up), 4, (30 + 6 * k.r, 92 + 22 * k.r), -36, k, s, 6, 35 if s > 0 else 39, sway); hip, knee, heel = (s * 17, 72 + up * .7), (s * 30, 42 + up * .3), (s * 33, 12); mailed(F, hip, knee, 13, -4, seed=1, spur=s); mailed(F, knee, heel, 10.5, 0, seed=2); F.g(8, soft=1, gloss=.5).slab(GHOST, [(s * 24, 38), (s * 31, 44), (s * 39, 38), (s * 38, 18), (s * 32, 11), (s * 26, 18)], rise=3, wide=6, belly=3); F.g(6, soft=1.6, gloss=.5, tex=shells(.6, 5, 1)).limb(GHOST, (s * 30, 10, 8), (s * 40, 6.4, 7.4), (s * 55, 3, 1.4)); F.g(14, soft=.4, gloss=.7).limb(GOLD, (s * 25, 15, 1.6), (s * 33, 11, 1.8), (s * 41, 15, 1.6))
    for i, a in enumerate((-27, 27, -14, 14, 0)): plate(F, GHOST, [(a * .8 - 8, 78 + up), (a * .8 + 8, 78 + up), (a * 1.12 + 9, 54 + up * .7), (a * 1.12, 45 + up * .7), (a * 1.12 - 9, 54 + up * .7)], 6 + i * 2.4, w=1.6, rise=2.4, belly=4)
    F.g(4, soft=3, gloss=.5, tex=shells(.5, 8, 5, 4)).limb(GHOST, (j * .3, 82 + up, 22), (j * .5, 100 + up, 25)); F.g(8, soft=2, gloss=.55, tex=bone(.3, 7, 14, 6)).slab(GHOST, [(-36, 142 + up), (0, 148 + up), (36, 142 + up), (34, 118 + up), (17, 102 + up), (0, 95 + up), (-17, 102 + up), (-34, 118 + up)], rise=5, wide=10, belly=10, deep=30); F.g(26, soft=.5, gloss=.7).limb(GOLD, (-31, 122 + up, 1.8), (-14, 105 + up, 1.8), (0, 99 + up, 2), (14, 105 + up, 1.8), (31, 122 + up, 1.8)); F.g(26, soft=.6, gloss=.55).slab(GHOST, [(0, 146 + up), (4, 124 + up), (0, 102 + up), (-4, 124 + up)], rise=4, wide=4); F.g(30, soft=.8, gloss=.8).ball(GOLD, 0, 124 + up, 8, 9.4); F.g(36, soft=.5, lit=.45).ball(GLOW['violet'], 0, 124 + up, 5, 6.2); F.g(20, soft=.8, gloss=.7).limb(GOLD, *((math.sin(a) * 28, 82 + up - 5 * math.cos(a), 3.6) for a in (-1.4 + i * .35 for i in range(9))))
    held = 1 - k.r; G = mix(k, (0, 100), (0, 112), (98, 150)); tip = mix(k, 180, 180, 30); E = mix(k, (-52, 102), (-54, 108), (-78, 122)); P = mix(k, (-6, 108), (-6, 120), (-104, 150)); mailed(F, (-48, 134 + up), E, 13, 14, seed=5, spur=-1); mailed(F, E, P, 10.5, 30 if held > .5 else 18, seed=6)
    talons(F, GHOST, *P, 9.6, 26, -128, 1.05, .6, STEEL, 1) if k.r > .5 else grip(F, GHOST, G[0], G[1] + 7, 9.6, 58, 0, -1)
    E = mix(k, (52, 102), (54, 108), (90, 116)); mailed(F, (48, 134 + up), E, 13, 14, seed=7, spur=1); mailed(F, E, (G[0] + 4 * held, G[1]), 10.5, 30 if held > .5 else 18, seed=8)
    with F.on(*G, -tip):
        grip(F, GHOST, 0, 0, 9.6, 56); F.g(50, soft=.6, tex=shells(.6, 3, 0)).limb(LEATHER, (0, -20, 3), (0, 14, 3)); F.g(52, soft=.6, gloss=.8).ball(GOLD, 0, -24, 5.6); F.g(57, soft=.4, lit=.45).ball(GLOW['violet'], 0, -24, 3); F.g(52, soft=.7, gloss=.7).limb(GOLD, *curve((-29, 10, .8), (-19, 19, 3.4), (0, 16, 4.6), (19, 19, 3.4), (29, 10, .8), n=5)); F.g(56, soft=.5, lit=.45).ball(GLOW['violet'], 0, 16, 4.2)
        F.g(46, soft=.5, gloss=.5).slab(GHOST, [(-9, 16), (-12, 24), (-9, 30), (-10.5, 78), (0, 100), (10.5, 78), (9, 30), (12, 24), (9, 16)], rise=5, wide=10); F.g(51, soft=.4, gain=.55).slab(GHOST, [(-2.8, 22), (-2.4, 72), (0, 80), (2.4, 72), (2.8, 22)], rise=.5, wide=1); [F.g(53, soft=.2, lit=.8).slab(GLOW['violet'], [(0, b + 5), (-1.9, b), (0, b - 5), (1.9, b)], rise=.6, wide=1) for b in (32, 46, 60)]
    for s in (-1, 1):
        x, y = s * 52, 145 + up; [spike(F, [(x + s * a, y + b, 5.4), (x + s * (a + 5 + c * .5), y + b + 14, 3.8), (x + s * (a + 5 + c), y + b + 31, .3)], GHOST, 33, gloss=.7) for a, b, c in ((-4, 8, 2), (12, 4, 14))]
        for i in (2, 1, 0): q = 1 - i * .10; plate(F, GHOST, [(x - s * 23 * q, y + 7 - i * 13), (x - s * 5, y + 14 - i * 12), (x + s * 15, y + 9 - i * 12), (x + s * 26 * q, y - 6 - i * 11), (x + s * 19 * q, y - 18 - i * 10), (x - s * 3, y - 17 - i * 11), (x - s * 20, y - 8 - i * 12)], 38 - i * 8, w=2.2, rise=5, belly=9 - i * 2, tex=bone(.3, 6, 13, 14 + s + i), soft=True)
        blaze(F, x + s * 4, y - 40, 9, 20 + 14 * k.r, 6, 'violet', t + s, s * .3, 3, 1.44)
    x, y = j, 162 + up; blaze(F, x + 3, y + 13, 15, 46 + 16 * k.r, 38, 'violet', t, .40 + .10 * math.sin(t), 6, 1.44, 2)
    for s in (-1, 1): [spike(F, [(x + s * 14, y + 6 - i * 5, 4.8), (x + s * (25 + i * 2), y + 13 - i * 6, 3.8), (x + s * (33 + i * 2), y + 32 - i * 16, .3)], GHOST, 40 - i * 2, gloss=.7) for i in range(3)]
    F.g(40, soft=2, gloss=.55, tex=bone(.25, 6, 13, 3)).ball(GHOST, x, y + 3, 17.5, 19).ball(GHOST, x, y - 11, 13, 10); F.g(54, soft=1, gloss=.55).slab(GHOST, [(x, y + 8), (x - 15, y + 3), (x - 15, y - 8), (x - 8, y - 20), (x, y - 25), (x + 8, y - 20), (x + 15, y - 8), (x + 15, y + 3)], rise=4, wide=8, belly=4, deep=14)
    F.g(62, soft=.5, gloss=.75).limb(GOLD, (x - 17, y + 7, 1.8), (x - 6, y + 2, 2), (x, y - 1, 2.2), (x + 6, y + 2, 2), (x + 17, y + 7, 1.8)); F.g(61, soft=.5, gloss=.75).limb(GOLD, (x, y - 2, 1.8), (x, y - 23, 1.4)); F.g(60, soft=.5, gloss=.75).limb(GOLD, (x, y + 22, 2), (x, y + 2, 2.4))
    for s in (-1, 1):
        F.poly([(x + s * 3, y - 5), (x + s * 13, y + .5), (x + s * 13.5, y - 3.6), (x + s * 5, y - 9)], '0b0812'); F.eye(x + s * 7.6, y - 4.4, 2.3 + .7 * k.r, GLOW['violet']); [F.line([(x + s * (4 + i * 3), y - 12), (x + s * (3.6 + i * 2.6), y - 18 + i)], '0b0812', 1.2) for i in range(3)]


# ---- 3 and 8 the wolves: head low, shoulders high, every hair on end ---------------------------------------------------------------------------
WOLF = R('0a1020 1c3050 3c6090 6c98c4 b0d4ec f8ffff'); FROST = R('0c1a34 1c5080 48a0d0 8cdcf4 d8faff ffffff'); FELL = R('0c0618 24103c 482468 7440a0 a874d4 e4c4ff'); NOSE = R('06060c 10101c 24243a 50506c 9c9cb8 ffffff')
def tufts(F, ramp, x, y, rx, ry, a0, a1, n, L, r, z, seed=0, droop=.25, gain=1.0, amp=1.0):
    """Locks of hair standing out all round, from a0 to a1 degrees clockwise from straight up."""
    d = random.Random(seed)
    for i in range(n):
        a = math.radians(a0 + (a1 - a0) * (i + .5) / n + d.uniform(-5, 5)); s, c = math.sin(a), math.cos(a); l = L * d.uniform(.75, 1.2); X, Y = x + s * rx, y + c * ry; b = d.uniform(-.25, .25)
        F.g(z + (i % 3) * 1.7, soft=.8, gain=gain, tex=sinew(amp, 3.2, 9, seed + i)).limb(ramp, *curve((X - s * L * .3, Y - c * L * .3, r * .9), (X + s * l * .35 + c * b * l * .3, Y + c * l * .35 - s * b * l * .3, r), (X + s * l + c * b * l, Y + c * l - s * b * l - droop * l, .3), n=4))


def paw(F, ramp, x, y, r, z, way=0.0, claws=HORN, spread=1.0):
    F.g(z, soft=2.4, tex=sinew(.7, 4, 8, 3)).ball(ramp, x, y + r * .62, r * 1.10 * spread, r * .66)
    for i in range(4): q = (i - 1.5) / 1.5; X = x + q * r * .86 * spread + way * r * .3; F.g(z + 4 + (1 - abs(q)) * 2, soft=.9, tex=sinew(.5, 3, 6, i)).ball(ramp, X, y + r * .40, r * .34, r * .42); F.g(z + 8 + (1 - abs(q)) * 2, soft=.3, gloss=.7).limb(claws, (X + q * r * .10, y + r * .34, r * .15), (X + q * r * .22 + way * r * .3, y + r * .08, r * .11), (X + q * r * .30 + way * r * .5, y - r * .16, .3))


def wolf_head(F, x, y, r, z, ramp, pale, iris, gape, turn=0.0, seed=0, lay=0.0):
    """A snarling wolf from the front: pricked ears, a long muzzle drawn up in folds, the lips off the teeth. lay turns the ears back."""
    with F.on(x, y, turn):
        drop = gape * r * .52; t = lambda n, a=.9: dict(soft=2, tex=sinew(a, 4, r * .5, seed + n), lit=.12); q = lambda s, *p: [(s * r * a, r * b) for a, b in p]
        for s in (-1, 1):
            F.g(z + 1, **t(1)).slab(ramp, loop(q(s, (.16, .62), (.44 + .1 * lay, 1.22), (.86 + .30 * lay, 1.86 - .34 * lay), (1.0 + .06 * lay, 1.10), (.92, .36), (.5, .3)), 2), rise=3, wide=4); F.g(z + 4, soft=1, gain=.62).slab(INNER, loop(q(s, (.40, .66), (.60 + .1 * lay, 1.16), (.84 + .27 * lay, 1.58 - .3 * lay), (.90 + .05 * lay, 1.04), (.80, .52)), 2), rise=1, wide=3)
            tufts(F, pale, s * r * .50, -r * .02, r * .34, r * .34, 90 * s - 20, 90 * s + 70 * s, 6, r * .70, r * .13, z - 3, seed + 11 + s, .3)
        F.g(z + 3, **t(2)).ball(ramp, 0, r * .30, r * .72, r * .56); [F.g(z + 4, **t(3)).ball(ramp, s * r * .44, r * .00, r * .32, r * .34, a=s * 24) for s in (-1, 1)]; [F.g(z + 7, **t(8)).limb(pale, *curve((s * r * .30, r * .58, r * .10), (s * r * .52, r * .44, r * .13), (s * r * .82, r * .50, r * .02), n=3)) for s in (-1, 1)]
        m = -r * .74 - drop * .38; h = r * .24 + drop * 1.10; F.g(z + 3, **t(4, .5)).ball(pale, 0, -r * 1.00 - drop, r * .31, r * .20).ball(ramp, 0, -r * .80 - drop * .7, r * .42, r * .26); tufts(F, pale, 0, -r * 1.04 - drop, r * .18, r * .08, 140, 220, 3, r * .26, r * .09, z + 2, seed + 31, .1)
        g = F.g(z + r * .36, **t(5, .8)); g.limb(ramp, (0, r * .52, r * .15), (0, r * .20, r * .20), (0, -r * .14, r * .25), (0, -r * .36, r * .27)); jaws(F, 0, m, r * .47, h, 8, 7, r * .30, -r * .12)
        for s in (-1, 1):                                                                                # pads beside the nose, the lip drawn up over the fang, folds along the muzzle
            F.g(z + r * .50, over=True, **t(6, .6)).limb(ramp, (s * r * .10, -r * .46, r * .17), (s * r * .27, -r * .52, r * .15), (s * r * .44, -r * .58 - drop * .1, r * .10), (s * r * .56, -r * .76 - drop * .3, r * .06)); [F.g(z + r * .46 + i, over=True, soft=.8).limb(ramp, (s * r * (.10 + i * .02), r * (.10 - i * .17), r * .055), (s * r * (.26 + i * .05), r * (.02 - i * .17), r * .06), (s * r * (.36 + i * .06), r * (-.12 - i * .15), r * .02)) for i in range(3)]
        F.g(z + r * .80, over=True, soft=1, gloss=.8).ball(NOSE, 0, -r * .32, r * .21, r * .14).ball(NOSE, 0, -r * .40, r * .10, r * .10); [F.dot(s * r * .10, -r * .35, r * .05, '000000') for s in (-1, 1)]
        for s in (-1, 1): eye(F, s * r * .37, r * .20, r * .20, r * .12, iris, s, 1.0, brow='0b0812', white='fdf6e0', slit=False); F.g(z + r * .50, over=True, **t(7)).limb(ramp, (s * r * .09, r * .15, r * .09), (s * r * .30, r * .37, r * .12), (s * r * .66, r * .56, r * .05))


def beast(F, k, ramp, pale, iris, seed=0, cursed=False):
    up = 2.4 * k.b - 9 * k.w + 5 * k.r; j = 1.5 * k.j; t = k.b * math.pi; wag = 6 * math.sin(t) + 10 * k.r; claws = HORN if cursed else FROST
    # tail, back and hind legs lie behind
    tail = curve((96, 96 + up, 13), (124, 104 + up, 15), (146, 132 + wag, 13), (150 - wag * .4, 166 + wag * .6, 6), n=6); F.g(-30, soft=3, tex=sinew(1.0, 5, 13, seed)).limb(ramp, *tail)
    for i, (a, b, r) in enumerate(tail[3:-1:2]): tufts(F, pale if i > 4 else ramp, a, b, r * .5, r * .5, 20, 160, 3, r * 1.5, r * .36, -27 + i * .4, seed + i, -.2); tufts(F, ramp, a, b, r * .5, r * .5, -120, -20, 3, r * 1.3, r * .34, -29 + i * .4, seed + 9 + i, -.2)
    for (h, n, e, f), z, g in ((((70, 78), (92, 50), (74, 28), (68, 4)), -26, .62), (((96, 84), (118, 54), (104, 28), (112, 4)), -8, 1.0)):
        F.g(z - 1, soft=4, gain=g, tex=sinew(1.0, 5, 15, seed + 3)).ball(ramp, h[0], h[1] - 4 + up, 25, 32, a=-18); brawn(F, ramp, (h[0] + 4, h[1] - 14 + up * .6), n, 17, z, 3, seed + 5); brawn(F, ramp, n, e, 11, z + 2, 2, seed + 6); brawn(F, ramp, e, (f[0] + 2, f[1] + 10), 8, z + 4, 2, seed + 7, end=.8); paw(F, ramp, f[0], f[1], 13, z + 6, .3, claws)
    F.g(-14, soft=8, tex=sinew(1.0, 6, 22, seed + 1)).limb(ramp, (6, 108 + up, 40), (46, 98 + up, 33), (90, 92 + up, 28)); F.g(-10, soft=5, tex=sinew(.8, 5, 14, seed + 2)).ball(ramp, 40, 80 + up, 34, 22)
    for i in range(9): q = i / 8; tufts(F, (ramp, pale)[i % 2], 12 + q * 84, 128 + up - q * 16, 8, 6, 16, 74, 4, 26 - 8 * q, 5.4, -9 + (i % 2) * 2 - q * 4, seed + 50 + i, -.05)
    if cursed:
        [spike(F, [(16 + i * 17, 126 + up - i * 3.4, 6), (24 + i * 18, 148 + up - i * 3 - abs(i - 2) * 3, 4.4), (36 + i * 19, 172 + up - i * 8 - abs(i - 2) * 3, .3)], HORN, 2 - i, tex=bone(.8, 3, 8, i)) for i in range(5)]; F.g(-2, gain=.05).ball(ramp, 62, 84 + up, 27, 19, rz=2, a=-8)
        for i in range(5): spike(F, [(44 + i * 10, 101 + up - i * 1.4, 2.6), (40 + i * 10.4, 84 + up - i, 3.0), (47 + i * 10, 68 + up, .8)], BONE, 5, tex=bone(.7, 3, 7, i))
    else: [spike(F, [(14 + i * 17, 126 + up - i * 3.4, 6.4), (22 + i * 17.6, 144 + up - i * 3 - abs(i - 2) * 3, 5.4), (32 + i * 18, 170 + up - i * 7 - abs(i - 2) * 4, .3)], FROST, 2 - i, gloss=.8, flat=.7) for i in range(5)]
    # forelegs and chest
    for (h, n, e, f), z in ((((-32, 96), (-60, 62), (-56, 30), (-64, 3)), 6), (((18, 92), (32, 58), (18, 30), (22, 2)), 12)):
        h = (h[0], h[1] + up); F.g(z, soft=4, tex=sinew(1.0, 5, 15, seed + 4)).ball(ramp, h[0], h[1], 25, 31, a=14 if h[0] < 0 else -14); brawn(F, ramp, h, n, 18, z + 3, 4, seed + 8); brawn(F, ramp, n, e, 12.5, z + 6, 3, seed + 9); brawn(F, ramp, e, (f[0], f[1] + 12), 10, z + 7, 2, seed + 10, end=.84); tufts(F, pale, n[0] + (-6 if h[0] < 0 else 6), n[1], 6, 8, 100 if h[0] > 0 else -170, 170 if h[0] > 0 else -100, 4, 15, 3.8, z + 5, seed + 12, .1); paw(F, ramp, f[0], f[1], 16, z + 10, -.1 if h[0] < 0 else .1, claws, 1.08)
    X, Y = mix(k, (-24, 88), (-16, 74), (-30, 108)); X += j; Y += up * .6
    tufts(F, ramp, X + 6, Y + 6, 36, 32, -150, 150, 23, 42, 6.6, 12, seed + 60, .10, .8); tufts(F, ramp, X + 3, Y + 1, 29, 27, -170, 170, 25, 34, 6.0, 20, seed + 61, .16); tufts(F, pale, X, Y - 4, 21, 22, 100, 260, 13, 42, 5.4, 26, seed + 62, .16)
    if cursed:
        for s in (-1, 1):
            q = lambda a, b: (X + s * a, Y + b); run = [(*q(9, 22), 5.4), (*q(22, 38), 5), (*q(24, 58), 4.4), (*q(37, 76), 3.6), (*q(35, 98), .4)]; spike(F, run, HORN, 30, tex=bone(.9, 3, 9, 3))
            for a, b, c, e in ((22, 40, 41, 47), (24, 56, 9, 74), (33, 70, 54, 79), (30, 64, 46, 60)): spike(F, [(*q(a, b), 3.6), (*q((a + c) / 2 + 1, (b + e) / 2 - 1), 2.8), (*q(c, e + 7), .3)], HORN, 29, tex=bone(.8, 3, 7, 5))
    wolf_head(F, X, Y + 4, 32, 40, ramp, pale, iris, .30 + .80 * k.r - .1 * k.w, 0, seed, .55 + .3 * k.w)
    if cursed:
        for i in range(7): a = -1.25 + i * 2.5 / 6; x, y = X + math.sin(a) * 40, Y - 25 - 14 * math.cos(a); spike(F, [(x - 2, y + 3, 3.4), (x + math.sin(a) * 5, y - 5, 2.6), (x + math.sin(a) * 8, y - 16, .3)], IRON, 47, gloss=.7)
        F.g(44, soft=.8, gloss=.6, tex=shells(.7, 6, 1)).limb(IRON, *((X + math.sin(a) * 41, Y - 21 - 14 * math.cos(a), 4) for a in (-1.3 + i * .26 for i in range(11)))); F.g(52, soft=.6, lit=1.8).ball(GLOW['rose'], X, Y - 36, 5, 6)


def alpha_wolf(F, k): beast(F, k, WOLF, R('16243c 40688c 88b4d0 c8e4f0 f4fcff ffffff'), ('0a4090', '20a8f0', 'b0f4ff'), 3)
def cursed_alpha(F, k):
    with F.on(flip=-1): beast(F, k, FELL, R('1a0a2c 442468 7c50a4 b080d8 dcb8f8 fff4ff'), ('900820', 'ff2c40', 'ffb070'), 7, True)


# ---- the Red Dragon of the raids: he crouches over the town with his wings spread, and the fire is already in his throat --------------------
DRAGON = R('16060e 440a16 881418 c42c1c f0642e ffba78'); SCUTE = R('260e0a 66300f ac6c1c e4ac3c fce084 fffad4'); WEB = R('1e0816 4e1026 863028 c05e34 e89c5c ffd8a0')
def wing(F, root, elbow, wrist, tips, foot, z, k, seed=0, r=8.0, side=-1):
    """A bat's wing: skin stretched between long fingers, torn at its edge. foot is where the skin meets the body."""
    d = random.Random(seed); fingers = [curve(wrist, ((wrist[0] + p[0]) / 2 + (p[1] - wrist[1]) * .10 * side, (wrist[1] + p[1]) / 2 - (p[0] - wrist[0]) * .10 * side), p, n=6) for p in tips]; ends = [*tips, foot]; runs = [*fingers, curve(wrist, ((wrist[0] + elbow[0]) / 2, (wrist[1] + elbow[1]) / 2), elbow, foot, n=4)]
    for i in range(len(ends) - 1):
        A, B = ends[i], ends[i + 1]; mx, my = (A[0] + B[0]) / 2, (A[1] + B[1]) / 2; pull = .34; c = (mx + (wrist[0] - mx) * pull, my + (wrist[1] - my) * pull); edge = []
        for q in range(1, 10): t = q / 10; x = (1 - t) ** 2 * A[0] + 2 * t * (1 - t) * c[0] + t * t * B[0]; y = (1 - t) ** 2 * A[1] + 2 * t * (1 - t) * c[1] + t * t * B[1]; e = d.uniform(-2.6, 2.0) if q % 2 else d.uniform(0, 5); edge.append((x + (x - wrist[0]) * .012 * e, y + (y - wrist[1]) * .012 * e))
        a = math.degrees(math.atan2(-(my - wrist[1]), mx - wrist[0])); F.g(z + (i % 2) * 1.5, soft=1, tex=strokes(1.0, a, 34, 7, seed + i, dither=1.0)).slab(WEB, [*runs[i], *edge, *reversed(runs[i + 1])], rise=1, wide=4, belly=5, deep=26, tilt=(.16 * (1 if i % 2 else -1), .05))
        for _ in range(3): t, q = d.uniform(.45, .82), d.uniform(.25, .75); x, y = wrist[0] + (A[0] + (B[0] - A[0]) * q - wrist[0]) * t * .86, wrist[1] + (A[1] + (B[1] - A[1]) * q - wrist[1]) * t * .86; F.g(z + 8, gain=.18).ball(WEB, x, y, d.uniform(1, 2.2), d.uniform(.8, 1.6), rz=.6)
    for i, run in enumerate(fingers): m = len(run) - 1; F.g(z + 8, soft=1, tex=sinew(.9, 3, 16, seed + i)).limb(DRAGON, *((x, y, r * (.58 - .42 * q / m)) for q, (x, y) in enumerate(run))); (x0, y0), (x1, y1) = run[-2], run[-1]; L, u, v = along((x0, y0), (x1, y1)); spike(F, [(x1 - u[0] * 3, y1 - u[1] * 3, r * .34), (x1 + u[0] * 5, y1 + u[1] * 5, r * .28), (x1 + u[0] * 13 + v[0] * 4 * side, y1 + u[1] * 13 + v[1] * 4 * side, .3)], HORN, z + 9)
    brawn(F, DRAGON, root, elbow, r * 1.7, z + 10, 3, seed + 3, end=.7); brawn(F, DRAGON, elbow, wrist, r * 1.25, z + 12, 3, seed + 4, end=.66); F.g(z + 15, soft=1.6, tex=scales(.8, 3, 4)).ball(DRAGON, *wrist, r * .92); F.g(z + 15, soft=1.6, tex=scales(.8, 3, 4)).ball(DRAGON, *elbow, r * 1.05); spike(F, [(wrist[0], wrist[1] + 3, r * .55), (wrist[0] + side * 3, wrist[1] + 13, r * .42), (wrist[0] + side * 15, wrist[1] + 23, .3)], HORN, z + 16); spike(F, [(elbow[0], elbow[1], r * .5), (elbow[0] + side * 10, elbow[1] + 5, r * .36), (elbow[0] + side * 20, elbow[1] + 3, .3)], HORN, z + 16)


def drake_foot(F, x, y, r, z, way=1, seed=0):
    F.g(z, soft=2, tex=scales(.8, 4, 4, seed)).ball(DRAGON, x, y + r * .62, r * .96, r * .72)
    for i in range(3): q = i - 1; X = x + way * r * .55 + q * r * .62; F.g(z + 3 + i * .5, soft=1, tex=shells(.7, 3.6, 1.0)).limb(DRAGON, (X - way * r * .3, y + r * .62, r * .38), (X + way * r * .22, y + r * .42, r * .36)); F.g(z + 6 + i * .5, soft=.4, gloss=.8).limb(HORN, (X + way * r * .32, y + r * .42, r * .27), (X + way * r * .82, y + r * .30, r * .19), (X + way * r * 1.20, y - r * .06, .3))
    F.g(z + 1, soft=.4, gloss=.8).limb(HORN, (x - way * r * .8, y + r * .5, r * .2), (x - way * r * 1.3, y + r * .02, .3))


def dragon(F, k):
    up = 2.2 * k.b - 8 * k.w + 6 * k.r; j = 1.5 * k.j; t = k.b * math.pi; flap = 3 * math.sin(t) - 10 * k.w + 9 * k.r; hot = max(k.w, k.r)
    f = lambda x, y, a=1.0: (x * (1 + .06 * k.r - .04 * k.w), y + flap * a)
    wing(F, (22, 106 + up), f(46, 156, .5), f(74, 198), (f(166, 194, .9), f(196, 146, .7), f(178, 98, .5)), (62, 92 + up), -66, k, 5, 6.6, 1); wing(F, (-30, 106 + up), f(-66, 156, .5), f(-94, 196), (f(-196, 190, .9), f(-214, 136, .7), f(-186, 84, .5)), (-84, 74 + up), -46, k, 9, 8, -1)
    tail = curve((-84, 62 + up, 23), (-122, 36, 17), (-160, 26, 12), (-196, 44 + 3 * math.sin(t), 7), (-206, 78 + 5 * math.sin(t) + 8 * k.r, 2.6), n=6); F.g(-22, soft=2, tex=scales(1.0, 4, 5, 3)).limb(DRAGON, *tail)
    for i in range(2, len(tail) - 2, 2): (a, b, r), (c, e, _) = tail[i], tail[i + 1]; L, u, v = along((a, b), (c, e)); v = v if v[1] > 0 or i > 16 else (-v[0], -v[1]); spike(F, [(a + v[0] * r * .7, b + v[1] * r * .7, r * .36), (a + v[0] * r * 1.4 + u[0] * 3, b + v[1] * r * 1.4 + u[1] * 3, r * .24), (a + v[0] * r * 1.9 + u[0] * 8, b + v[1] * r * 1.9 + u[1] * 8, .3)], HORN, -20)
    (a, b, _), (c, e, _) = tail[-3], tail[-1]; L, u, v = along((a, b), (c, e)); F.g(-14, soft=.8, tex=strokes(.8, 60, 9, 3)).slab(DRAGON, [(c + u[0] * x + v[0] * y, e + u[1] * x + v[1] * y) for x, y in ((-8, 0), (-4, 13), (8, 10), (28, 0), (8, -10), (-4, -13))], rise=3, wide=6)
    F.g(-12, soft=5, gain=.6, tex=scales(.9, 5, 5)).ball(DRAGON, -20, 52 + up * .7, 24, 28); drake_foot(F, -14, 2, 13, -8, 1, 3)
    F.g(0, soft=9, tex=scales(1.1, 9, 6, 1)).ball(DRAGON, -38, 76 + up, 56, 40, a=-8).ball(DRAGON, 14, 86 + up, 42, 42); F.g(10, soft=3, tex=shells(1.0, 8, 4, 2)).limb(SCUTE, (30, 98 + up, 20), (34, 74 + up, 24), (18, 52 + up, 22), (-10, 44 + up, 17))
    if hot > .3: F.g(14, soft=2, lit=1.2 + .55 * hot).ball(GLOW['fire'], 34, 80 + up, 9 + 4 * hot, 12 + 5 * hot)
    for (h, n, e, ft), z in ((((46, 80), (66, 50), (60, 24), (66, 2)), 4), (((-2, 86), (-22, 50), (4, 26), (12, 1)), 30)): h = (h[0], h[1] + up); F.g(z, soft=3, tex=scales(1.0, 5, 5, 4)).ball(DRAGON, *h, 22, 27, a=16); brawn(F, DRAGON, h, n, 17, z + 4, 4, 11); brawn(F, DRAGON, n, e, 13, z + 7, 3, 13, end=.74); [F.g(z + 13 + i, soft=.8, gloss=.3, tex=bone(.5, 4, 9, i)).ball(SCUTE, n[0] + (e[0] - n[0]) * q - 2, n[1] + (e[1] - n[1]) * q + 2, 9.6 - i * 1.4, 6.6, a=20) for i, q in enumerate((.18, .46, .74))]; spike(F, [(n[0] - 4, n[1] + 2, 5), (n[0] - 13, n[1] + 6, 3.6), (n[0] - 21, n[1] + 14, .3)], HORN, z + 9); drake_foot(F, *ft, 15, z + 10, 1, 5)
    F.g(24, soft=4, tex=scales(1.0, 7, 6, 6)).ball(DRAGON, -66, 58 + up * .8, 29, 34, a=20); brawn(F, DRAGON, (-60, 44 + up * .6), (-40, 34), 16, 28, 3, 17); brawn(F, DRAGON, (-40, 34), (-70, 18), 11, 31, 2, 19, end=.8); drake_foot(F, -60, 1, 14, 34, 1, 7)
    hx, hy = mix(k, (116, 92), (92, 120), (134, 112)); hx += j; hy += up * .4; neck = curve((-20, 66 + up, 24), (8, 104 + up, 31), mix(k, (44, 136, 27), (30, 142, 27), (50, 134, 27)), mix(k, (84, 134, 21), (62, 152, 21), (94, 140, 21)), (hx - 6, hy + 6, 17), n=7); F.g(36, soft=3, tex=scales(1.1, 6, 6, 8)).limb(DRAGON, *((a, b, r, -74 * max(0, 1 - i / 8)) for i, (a, b, r) in enumerate(neck)))
    under = [(a + r * .30, b - r * .52, r * .62, -74 * max(0, 1 - i / 8)) for i, (a, b, r) in enumerate(neck)]; F.g(46, soft=2, tex=shells(1.0, 7, 3.4, 4)).limb(SCUTE, *under)
    ridge = [(-104, 84 + up, 12), (-84, 104 + up, 15), (-60, 114 + up, 17), (-34, 118 + up, 18), (-10, 126 + up, 18)] + [(a - r * .5, b + r * .72, r * .74) for a, b, r in neck[9:-3:3]]
    for i, (a, b, h) in enumerate(ridge): spike(F, [(a, b, h * .34), (a - h * .30, b + h * .62, h * .26), (a - h * .85, b + h * 1.25, .3)], HORN, 40 if i > 4 else 6)
    with F.on(hx, hy, mix(k, -16, 8, -4)):
        g = .34 - .16 * k.w + .70 * k.r; s_ = lambda n, a=1.0: dict(soft=2, tex=scales(a, 4, 4, n), lit=.08)
        for z, o in ((50, 7), (78, 0)): spike(F, [(-6 + o, 13, 7.4), (-26 + o, 27, 7), (-52 + o, 27, 5), (-74 + o, 42, .4)], HORN, z, tex=shells(.7, 5, 1.6, 3)); spike(F, [(-10 + o, 5, 5), (-28 + o, 9, 4.4), (-46 + o, 3, .4)], HORN, z - 1, tex=shells(.7, 4, 1.4, 5))
        with F.on(0, -7, -(8 + 34 * g)):
            F.g(56, **s_(3)).limb(DRAGON, (-4, 0, 11), (20, -3, 8.6), (42, 0, 5.4)); F.g(60, soft=1.4, tex=shells(.8, 5, 2)).limb(SCUTE, (-4, -6, 6), (18, -9, 5.4), (38, -5, 3)); F.g(62, soft=.8, gain=.8).limb(RED, (4, 4, 4.4), (22, 3, 4), (37, 6 + 2 * k.j, 1.6)); [spike(F, [(a, b, 2.6), (a - 1, b + h, .3)], BONE, 66) for a, b, h in ((44, 3, 12), (36, 4, 9), (28, 4, 8), (20, 4, 7), (12, 4, 6))]; [spike(F, [(-2 - i * 5, -7 + i * 2, 3), (-10 - i * 6, -16 + i * 3, .3)], HORN, 58) for i in range(3)]
        F.g(50, gain=.10).ball(RED, 14, -9 - 8 * g, 22, 8 + 9 * g, rz=2); hot > .3 and F.g(54, soft=2, lit=1.25 + .65 * hot).ball(GLOW['fire'], 10, -9 - 9 * g, 10 + 8 * hot, 5 + 7 * g)
        F.g(64, **s_(1)).ball(DRAGON, 0, 5, 19, 16).limb(DRAGON, (4, 5, 14.6), (26, 5, 11), (46, 2, 8.4)); F.g(70, **s_(2)).ball(DRAGON, 48, 5, 7.4, 6.6); F.g(68, **s_(4)).ball(DRAGON, -5, -5, 13, 11); [spike(F, [(a, b, 2.8), (a + .5, b - h, .3)], BONE, 74) for a, b, h in ((50, -3, 14), (42, -4, 10), (34, -4, 12), (26, -4, 8), (18, -4, 9), (10, -5, 7))]
        F.g(80, soft=1.2, tex=scales(.7, 3, 4, 5), lit=.10).limb(DRAGON, (-8, 13, 6.4), (8, 16, 6.6), (22, 11, 4.4), (34, 9, 2.4)); [spike(F, [(-8 + i * 9, 17, 3.2), (-13 + i * 9, 25 - i, .3)], HORN, 82) for i in range(3)]; spike(F, [(46, 9, 4.4), (50, 17, 3), (47, 27, .3)], HORN, 78); eye(F, 11, 7.6, 7.4, 4.8, ('8a1408', 'ff9010', 'ffec60'), 1, .50, brow='0b0812', white='ffe070'); F.dot(51, 6, 1.8, '0b0812', 1.3); [spike(F, [(-12, -4 - i * 7, 4), (-24, -7 - i * 9, 3), (-36, -5 - i * 13, .3)], HORN, 66 - i) for i in range(3)]
        if k.r > .5: blaze_run = curve((26, -14, 9), (56, -24, 13), (86, -26 + 4 * k.j, 10), (112, -20, .6), n=5); F.g(63, soft=4, lit=1.74).limb(GLOW['fire'], *blaze_run).limb(GLOW['fire'], *curve((50, -20, 8), (74, -10 + 3 * k.j, 6), (96, -4, .5), n=4)).limb(GLOW['fire'], *curve((46, -26, 7), (70, -40, 6), (92, -44 - 3 * k.j, .5), n=4))


# ---- the Spider Queen of the raids: a crown and a shell above eight legs, and every lamp she ate still glowing in her ------------------------
CHITIN = R('0a0616 1e1038 3c2068 663a9c a06cd0 e4c0ff'); ASH = R('1c1028 4a2c5c 86589a bc8cc4 e8c4e4 fff0fa'); SILK = R('2c2440 5c5278 9488b0 c8c0dc f0ecfa ffffff')
def spider_leg(F, pts, r, z, seed=0, glow='rose'):
    """Three joints of black shell with bristles and burning rings."""
    n = len(pts) - 1
    for i in range(n):
        A, B = pts[i], pts[i + 1]; q = r * (1 - .20 * i); L, u, v = along(A, B); v = v if v[1] > 0 or (v[1] == 0) else (-v[0], -v[1]); at = lambda t, o=0: (A[0] + u[0] * L * t + v[0] * o, A[1] + u[1] * L * t + v[1] * o); last = i == n - 1
        F.g(z + i * 3, soft=1.4, gloss=.45, tex=shells(.8, 7, 2.0, seed + i)).limb(CHITIN, (*A, q * .78), (*at(.22), q * 1.10), (*at(.70), q * .80), (*at(1), .4 if last else q * .66))
        for t in (.30, .52) if not last else (.24,): F.g(z + i * 3 + 2, soft=.5, lit=.30).limb(GLOW[glow], (*at(t, -q * .8), 1.1), (*at(t + .02, 0), 1.7, q * .75), (*at(t, q * .8), 1.1))
        for j in range(5): t = .16 + j * .15; X, Y = at(t, q * .8); spike(F, [(X, Y, 1.7), (X + v[0] * 7 + u[0] * 3, Y + v[1] * 7 + u[1] * 3, .3)], CHITIN, z + i * 3 - 1)
        if not last: F.g(z + i * 3 + 4, soft=1, gloss=.6).ball(CHITIN, *B, q * .86); spike(F, [(B[0], B[1] + q * .3, q * .5), (B[0] - u[0] * q * .4, B[1] + q * 1.5, q * .3), (B[0] - u[0] * q * 1.2, B[1] + q * 2.7, .3)], HORN, z + i * 3 + 5)


def spider_queen(F, k):
    up = 2.4 * k.b - 9 * k.w + 7 * k.r; j = 1.5 * k.j; t = k.b * math.pi; w = 1.6 * math.sin(t)
    F.g(-70, soft=4, gloss=.35, tex=hide(.9, 7, 12, 5)).ball(CHITIN, 0, 128 + up, 60, 52); [F.g(-26 - i, soft=1, lit=.10).slab(GLOW['rose'], loop([(0, y + h + up), (w_, y + h * .4 + up), (w_ * .4, y + up), (w_ * .9, y - h * .5 + up), (0, y - h + up), (-w_ * .9, y - h * .5 + up), (-w_ * .4, y + up), (-w_, y + h * .4 + up)], 2), rise=2, wide=5, belly=3) for i, (y, h, w_) in enumerate(((158, 13, 17),))]; [F.g(-30, soft=1, lit=.10).ball(GLOW['rose'], s * 38, 150 + up, 5.4, 9, a=-s * 30) for s in (-1, 1)]; tufts(F, CHITIN, 0, 128 + up, 58, 50, -100, 100, 25, 14, 2.4, -72, 5, 0)
    for s in (-1, 1):
        spider_leg(F, [(s * 20, 74 + up), (s * 112, 146 + up + w), (s * 150, 86), (s * 172, 14)], 8.6, -44, 1); spider_leg(F, [(s * 22, 70 + up), (s * 94, 118 + up - w), (s * 122, 56), (s * 132, 0)], 9.4, -14, 5)
        spider_leg(F, [(s * 22, 62 + up), (s * 66, 92 + up + w), (s * 82, 42), (s * 80, -1)], 9.4, 8, 9); A = mix(k, (s * 66, 138 + up), (s * 56, 128), (s * 74, 168)); B = mix(k, (s * 98, 128 + 2 * w), (s * 78, 140), (s * 112, 194)); C = mix(k, (s * 112, 88 + 3 * w), (s * 98, 100), (s * 132, 150)); spider_leg(F, [(s * 20, 80 + up), A, B, C], 8.4, 26, 13)
    F.g(0, soft=5, gloss=.4, tex=hide(.7, 6, 11, 7)).ball(CHITIN, 0, 64 + up, 38, 27); [plate(F, CHITIN, [(q * .74 - 9, 66 + up), (q * .74 + 9, 66 + up), (q * 1.05 + 10, 34 + up * .6), (q * 1.12, 16 + 3 * abs(q) / 14 + up * .4), (q * 1.05 - 10, 34 + up * .6)], 18 + 6 - abs(q) * .26, w=1.7, rise=3, belly=5, tex=shells(.5, 9, 3, i)) for i, q in enumerate((-32, 32, -16, 16, 0))]
    for i in range(3): F.g(33 + i, soft=.8, lit=.12).ball(GLOW['rose'], 0, 54 - i * 13 + up * .7, 4.4 - i * .7, 5.6 - i * .8)
    F.g(24, soft=3, gloss=.4, tex=shells(.7, 7, 5, 3)).limb(CHITIN, (j * .2, 70 + up, 19), (j * .4, 88 + up, 15.5), (j * .6, 106 + up, 22), (j * .6, 116 + up, 24)); plate(F, CHITIN, [(-26, 125 + up), (0, 118 + up), (26, 125 + up), (22, 104 + up), (10, 90 + up), (0, 84 + up), (-10, 90 + up), (-22, 104 + up)], 34, w=2, rise=4, belly=8, tex=shells(.4, 9, 6, 4)); F.g(50, soft=.8, gloss=.8).ball(GOLD, j * .6, 108 + up, 7, 8); F.g(56, soft=.5, lit=.2).ball(GLOW['rose'], j * .6, 108 + up, 4.6, 5.6)
    for s in (-1, 1):
        S, E, P = (s * 28, 122 + up), mix(k, (s * 50, 100), (s * 48, 98), (s * 54, 118)), mix(k, (s * 46, 74), (s * 30, 84), (s * 74, 140)); brawn(F, ASH, S, E, 7.4, 30, 2, 31); mailed(F, E, P, 7.4, 36, CHITIN, 5, 0); talons(F, ASH, *P, 7.4, 46, mix(k, s * 14, s * -34, s * 128), 1.2, .6, CLAW if s > 0 else CLAW, s, thin=True)
        [spike(F, [(s * (30 + a), 126 + up + b, 4.4), (s * (36 + a * 1.5), 140 + up + b, 3), (s * (36 + a * 2.2), 156 + up + b - a, .3)], HORN, 40) for a, b in ((-4, 2), (6, 0), (15, -6))]; pauldron(F, CHITIN, s * 34, 122 + up, s, 21, 44, n=3, tex=shells(.5, 6, 4, 6), w=1.5, gloss=.55)
    x, y = j, 146 + up
    for i in range(12): q = i / 11 * 2 - 1; F.g(20 - abs(q) * 4 + (i % 2) * 2, soft=1.2, tex=sinew(1.1, 3, 14, i)).limb(CHITIN, *curve((x + q * 10, y + 9, 5), (x + q * 22, y - 4, 5.4), (x + q * 27 + w * q, y - 30, 4.4), (x + q * 36 + 2 * w, y - 56 - 6 * (i % 3), .3), n=4))
    t_ = dict(soft=2, lit=.20, tex=sinew(.25, 3, 9, 3)); F.g(44, **t_).ball(ASH, x, y + 3, 13, 14.5).limb(ASH, (x, y - 4, 10), (x, y - 13, 5)); F.g(40, **t_).limb(ASH, (x, y - 12, 5.4), (x, y - 24, 6))
    for s in (-1, 1):
        ear(F, ASH, INNER, x + s * 11, y + 1, 19, 24, 5, 41, s, False, GOLD); eye(F, x + s * 5.8, y - .5, 5.0, 3.0, ('700430', 'f02878', 'ffb0d0'), s, .72, brow='0b0812', white='ffe0ec'); [F.dot(x + s * a, y + b, c, 'ff5a9c') for a, b, c in ((3.0, 7.0, 1.1), (7.2, 6.6, 1.0))]; [F.dot(x + s * a - .3, y + b + .3, .5, 'ffffff') for a, b in ((3.0, 7.0), (7.2, 6.6))]
        F.g(57, soft=1, lit=.2).limb(ASH, (x + s * 2, y + 1.6, 1.4), (x + s * 7, y + 4.6, 1.5), (x + s * 12, y + 5.4, .6)); spike(F, [(x + s * 10, y + 15, 5.6), (x + s * 24, y + 24, 5), (x + s * 27, y + 42, 3.6), (x + s * 12, y + 56, .3)], HORN, 48, tex=shells(.6, 5, 1.6, 2))
    F.g(56, soft=.8, lit=.2).limb(ASH, (x, y + 1, 1.1), (x, y - 5, 1.8)); g = .4 + 2.6 * k.r; F.poly([(x - 5, y - 8), (x, y - 7), (x + 5, y - 8), (x + 3, y - 9.6 - g), (x, y - 10.4 - g * 1.3), (x - 3, y - 9.6 - g)], '0b0812'); [F.poly([(x + s * 3.6, y - 7.6), (x + s * 2.8, y - 12.6), (x + s * 1.6, y - 7.6)], 'fffbe6') for s in (-1, 1)]; [F.line([(x + s * 7.4, y - 4), (x + s * 6, y - 11)], 'f02878', 1) for s in (-1, 1)]
    for i, (a, h) in enumerate(((-13, 15), (-6.5, 20), (0, 28), (6.5, 20), (13, 15))): F.g(60 - abs(a) * .2, soft=.5, gloss=.75).slab(GOLD, [(x + a - 3.8, y + 12 - abs(a) * .14), (x + a * 1.15 - 2, y + 20), (x + a * 1.3, y + 11 + h), (x + a * 1.15 + 2, y + 20), (x + a + 3.8, y + 12 - abs(a) * .14)], rise=3, wide=3)
    F.g(63, soft=.5, gloss=.75).limb(GOLD, *((x + math.sin(a) * 15, y + 13 - 3.6 * math.cos(a), 2.3) for a in (-1.4 + i * .35 for i in range(9)))); F.g(66, soft=.4, lit=.2).ball(GLOW['rose'], x, y + 9.6, 3, 3.6)


# ---- the Stone Golem of the raids: a piece of the mountain that stood up, trees, ruins and all ------------------------------------------------
STONE = R('0c1014 242c34 46525a 72808a a6b2b0 e0e8da'); MOSS = R('08160e 16341a 2e5c24 52882e 8cba44 d4ec84'); PINE = R('06120e 0e2a1c 1c4a2c 326e3a 5c9a4c a4cc78')
def stone(F, x, y, rx, ry, z=0, seed=0, a=0.0, ramp=STONE, n=9, belly=.55):
    """A boulder with broken sides."""
    d = random.Random(seed); c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); pts = []
    for i in range(n): q = math.tau * (i + d.uniform(-.28, .28)) / n; r = d.uniform(.90, 1.08); u, v = math.cos(q) * rx * r, math.sin(q) * ry * r; pts.append((x + u * c - v * s, y + u * s + v * c))
    F.g(z, soft=1, tex=rock(1.0, min(rx, ry) * .42 + 3, min(rx, ry) * .6 + 5, seed)).slab(ramp, pts, rise=min(rx, ry) * .30, wide=min(rx, ry) * .42, belly=min(rx, ry) * belly, deep=min(rx, ry)); return pts


def moss(F, x, y, w, z, seed=0, hang=8.0):
    d = random.Random(seed); g = F.g(z, soft=2, tex=hide(1.2, 3, 5, seed)); n = max(3, round(w / 5))
    for i in range(n): q = (i + .5) / n * 2 - 1; g.ball(MOSS, x + q * w, y - q * q * w * .30, w / n * 1.6, 5.4 - 2 * abs(q))
    for i in range(n): q = (i + .5) / n * 2 - 1; X = x + q * w * .94; Y = y - q * q * w * .30 - 3; l = hang * d.uniform(.4, 1.3); F.g(z + 1, soft=.8, tex=sinew(1, 3, 5, i)).limb(MOSS, (X, Y + 2, 2.8), (X + d.uniform(-1, 1), Y - l * .5, 2.0), (X + d.uniform(-1.5, 1.5), Y - l, .3))


def vein(F, pts, z, glow='blue', r=1.3, lit=.45): F.g(z, soft=.4, lit=lit).limb(GLOW[glow], *((a, b, r * (1 - .5 * i / len(pts))) for i, (a, b) in enumerate(pts)))


def shard(F, x, y, a, L, w, ramp, z=0, gain=1.0):
    """A crystal from its foot: one side in the light, one in the shade, a bright edge between them."""
    t = math.radians(a); s, c = math.sin(t), math.cos(t); q = lambda u, v: (x + s * u * L + c * v * w, y + c * u * L - s * v * w); F.g(z, soft=.4, gloss=.5, gain=gain, tex=strokes(.35, 90 - a, 22, 4, z)).slab(ramp, [q(0, -.55), q(.16, -.95), q(.74, -.90), q(1, -.05), q(.78, .22), q(.1, .22), q(-.04, 0)], rise=1.2, wide=1.6, tilt=(-c * .55, -.25 - s * .3)); F.g(z + .4, soft=.4, gloss=.5, gain=gain * .92, tex=strokes(.35, 90 - a, 22, 4, z + 3)).slab(ramp, [q(-.04, 0), q(.1, .22), q(.78, .22), q(1, -.05), q(.76, .92), q(.14, .90), q(0, .55)], rise=1.2, wide=1.6, tilt=(c * .62, .22 + s * .3)); F.g(z + 1.6, soft=.3, lit=.6, gain=gain).limb(ramp, (*q(.10, .22), .7), (*q(.78, .22), .8), (*q(.99, -.03), .3))


def pine(F, x, y, h, z, lean=0.0, seed=0):
    F.g(z, soft=.6).limb(WOOD, (x, y - 2, h * .06), (x + lean * h * .5, y + h * .5, h * .04))
    for i in range(4): q = i / 4; w = h * (.30 - .055 * i); b = y + h * (.16 + q * .66); X = x + lean * (b - y); F.g(z + 1 + i, soft=1, tex=strokes(1.2, 80, 5, 1.8, seed + i)).slab(PINE, [(X, b + h * .32), (X - w * .55, b + h * .10), (X - w, b - h * .03), (X - w * .5, b), (X - w * .2, b - h * .05), (X + w * .2, b), (X + w * .5, b - h * .05), (X + w, b - h * .02), (X + w * .5, b + h * .11)], rise=2, wide=4, belly=3)


def golem(F, k):
    up = 2 * k.b - 8 * k.w + 6 * k.r; j = 1.5 * k.j; t = k.b * math.pi
    pine(F, -36, 148 + up, 52, -30, -.10, 3); pine(F, -60, 142 + up, 38, -26, -.2, 5); [stone(F, 38 + i * 1.5, 150 + up + i * 13, 10.5 - i * .5, 7, -28 + i, 70 + i, 6, BONE, 7, .3) for i in range(4)]; stone(F, 44, 204 + up - 2, 14, 5, -22, 77, 10, BONE, 8, .3)
    for s in (-1, 1): stone(F, s * 30, 40 + up * .5, 21, 23, -6, 11 + s, 0); stone(F, s * 36, 11, 27, 12, 0, 13 + s, 0); [stone(F, s * (30 + i * 10), 6, 6.4, 6.4, 8 + i * .3, 15 + i + s, 0, STONE, 6) for i in range(3)]; moss(F, s * 34, 20, 16, 12, 17 + s, 6)
    stone(F, 0, 58 + up * .7, 33, 21, 0, 21); [stone(F, a, 76 + up * .8, 19, 15, 5, 23 + i, a * .3) for i, a in enumerate((-22, 20))]; stone(F, 0, 106 + up, 62, 41, 6, 25, 0, STONE, 11, .42); [stone(F, a, b + up, c, e, 24, 27 + i, h) for i, (a, b, c, e, h) in enumerate(((-34, 112, 27, 22, 8), (33, 111, 28, 21, -10), (-16, 88, 17, 13, -6), (18, 87, 17, 12, 8)))]; moss(F, 0, 141 + up, 52, 22, 31, 11)
    q = 1 + .10 * math.sin(t) + .3 * k.r; F.g(36, gain=.10).ball(STONE, j * .3, 101 + up, 17, 19, rz=2)
    for a, L, w in ((180, 21, 6), (0, 25, 7), (-32, 17, 5), (34, 18, 5), (150, 14, 4.4), (-150, 14, 4.4)): shard(F, j * .3 + math.sin(math.radians(a)) * 3, 101 + up + math.cos(math.radians(a)) * 3, a, L * q, w, GLOW['blue'], 42 - abs(a) * .02)
    for run in ([(-14, 104), (-24, 109), (-30, 104), (-44, 112), (-54, 108)], [(14, 106), (26, 100), (34, 106), (48, 102)], [(-8, 88), (-16, 78), (-12, 68), (-20, 58)], [(9, 88), (14, 76), (24, 70)]): vein(F, [(a, b + up) for a, b in run], 48, r=1.4 + .5 * k.r, lit=.35)
    for s in (-1, 1):
        S = (s * 74, 128 + up); E = mix(k, (s * 101, 88), (s * 103, 86), (s * 108, 134)); G = mix(k, (s * 104, 48), (s * 98, 44), (s * 112, 178)); f = 1 if k.r < .5 else -1; stone(F, *E, 22, 21, 10, 41 + s, 10 * s); stone(F, *S, 37, 30, 20, 43 + s, -8 * s, STONE, 10); moss(F, S[0], S[1] + 25, 29, 44, 45 + s, 13); [shard(F, S[0] + s * a, S[1] + 22, s * b, L, 6, GLOW['blue'], 40) for a, b, L in ((-8, -10, 24), (6, 16, 30), (17, 44, 20))]
        stone(F, G[0], G[1], 28, 31, 26, 47 + s, 4 * s, STONE, 10); vein(F, [(G[0] - 12, G[1] + 16), (G[0] - 4, G[1] + 6), (G[0] - 9, G[1] - 4), (G[0] + 3, G[1] - 13)], 60, lit=.35); vein(F, [(G[0] + 4, G[1] + 17), (G[0] + 12, G[1] + 7), (G[0] + 7, G[1] - 2)], 60, lit=.35); f > 0 and moss(F, G[0], G[1] + 25, 20, 48, 49 + s, 9)
        for i in range(4): x = G[0] + (i - 1.5) * 13; stone(F, x, G[1] - f * (31 + (2 if i in (1, 2) else 0)), 8, 11, 34 + i, 51 + i * 3 + s, 0, STONE, 7)
        stone(F, G[0] - s * 27, G[1] - f * 20, 8, 12, 40, 63 + s, -s * 20, STONE, 7)
    x, y = j, 136 + up; stone(F, x, y - 11 - 5 * k.r, 22, 13, 40, 81, 0); F.g(41, gain=.06).ball(STONE, x, y - 4 - 3 * k.r, 19, 6 + 5 * k.r, rz=1.5); stone(F, x, y + 6, 25, 17, 44, 83, 0); [stone(F, x + a, y + 13, 13.5, 6.6, 62, 85 + i, b) for i, (a, b) in enumerate(((-12, -14), (12, 14)))]; stone(F, x, y + 1, 6, 9, 62, 89, 0, STONE, 7); moss(F, x, y + 24, 20, 66, 91, 5)
    for s in (-1, 1): F.poly([(x + s * 5, y + 7), (x + s * 19, y + 11), (x + s * 18, y + 1), (x + s * 7, y - 1)], '0b0812'); F.poly([(x + s * 7, y + 5), (x + s * 17, y + 8), (x + s * 16, y + 2.6), (x + s * 8, y + 1)], GLOW['blue'][2]); F.poly([(x + s * 9, y + 5), (x + s * 16, y + 6.6), (x + s * 15, y + 3.6), (x + s * 9.6, y + 2.6)], GLOW['blue'][4]); F.dot(x + s * 12, y + 4.6, 1.2, 'ffffff')
    for i in range(6): a = -14 + i * 5.6; F.g(58, soft=.4).slab(STONE, [(x + a - 2.4, y - 5 - 3 * k.r), (x + a, y - 11 - 3 * k.r - 2 * (i % 2)), (x + a + 2.4, y - 5 - 3 * k.r)] if i % 2 else [(x + a - 2.4, y - 13 - 7 * k.r), (x + a, y - 6 - 7 * k.r), (x + a + 2.4, y - 13 - 7 * k.r)], rise=1.4, wide=2)


# ---- 1 the Slime King: a wave of jelly about to break, with everything it swallowed still in it ----------------------------------------------
JELLY = R('04160e 0a3a1e 148034 3cbc44 94ec60 f0ffc0'); SUNK = [blend(a, b, .56) for a, b in zip(BONE, JELLY)]; SUNKEN = [blend(a, b, .50) for a, b in zip(STEEL, JELLY)]; SUNGOLD = [blend(a, b, .36) for a, b in zip(GOLD, JELLY)]
def slime_king(F, k):
    q = 3 * k.b; w = 1 + .03 * k.b + .10 * k.w - .05 * k.r; h = 1 - .02 * k.b - .13 * k.w + .10 * k.r; t = k.b * math.pi; j = 1.5 * k.j; X = lambda a: a * w + j; Y = lambda b: b * h; d = random.Random(3); wet = dict(soft=12, gloss=.55, tex=hide(.45, 14, 26, 4))
    g = F.g(0, **wet); g.ball(JELLY, X(0), Y(70), 78 * w, 66 * h).ball(JELLY, X(-6), Y(118), 56 * w, 42 * h).ball(JELLY, X(4), Y(146), 36 * w, 24 * h).ball(JELLY, X(0), Y(24), 102 * w, 25)
    for i in range(13): a = i / 12 * 2 - 1; g.ball(JELLY, X(a * 118), 9 + 3 * math.sin(i * 2.3), 17 + 4 * math.sin(i * 1.3 + 1), 10 + 3 * math.cos(i * 1.9), z=(1 - a * a) * 20)
    for s, z in ((-1, 14), (1, 10)):                                                                     # two arms that are only waves for now
        A, B, C, D_ = (s * 62, 84), mix(k, (s * 100, 104), (s * 104, 88), (s * 104, 138)), mix(k, (s * 122, 128), (s * 124, 104), (s * 126, 178)), mix(k, (s * 108 + s * 2 * math.sin(t), 146), (s * 118, 124), (s * 104, 204)); F.g(z, **{**wet, 'soft': 5}).limb(JELLY, *curve((X(A[0]), Y(A[1]), 30), (X(B[0]), Y(B[1]), 21), (X(C[0]), C[1], 14.5), (X(D_[0]), D_[1], 7), n=6))
        for i in range(4): a = (X(C[0]) + (i - 1.5) * 8 * 1.0, C[1] - 6 - (i % 2) * 4); l = 12 + 9 * ((i * 7 + (s > 0) * 3) % 4) / 3 + 3 * math.sin(t + i); F.g(z + 13, soft=2, gloss=.6).limb(JELLY, (*a, 4), (a[0], a[1] - l * .6, 2.2), (a[0], a[1] - l, 3.6))
    for i, (a, b, l, r) in enumerate(((-72, 64, 30, 6), (-52, 40, 22, 5), (70, 70, 34, 6.4), (50, 44, 24, 5), (-20, 34, 14, 4), (22, 32, 15, 4.6), (88, 40, 16, 4), (-90, 38, 14, 4))): y = Y(b); l += 4 * math.sin(t + i); F.g(58 - abs(a) * .5, soft=2.4, gloss=.6).limb(JELLY, (X(a), y, r * .8), (X(a * 1.02), y - l * .6, r * .56), (X(a * 1.03), y - l, r))
    with F.on(X(-60), Y(98) + q, 24): cranium(F, 0, 0, 14, 36, GLOW['green'], ramp=SUNK, teeth=5, gape=.5, lit=0)                                         # what it had for dinner
    with F.on(X(58), Y(104) + q, -28): F.g(38, soft=.6, gloss=.4).slab(SUNKEN, [(-4, 0), (-4.4, 34), (0, 46), (4.4, 34), (4, 0)], rise=3, wide=4); F.g(42, soft=.5, gloss=.5).limb(SUNGOLD, (-12, 0, 2.4), (12, 0, 2.4)); F.g(42, soft=.5).limb(SUNK, (0, -2, 2.4), (0, -14, 2.4)); F.g(43, soft=.5, gloss=.5).ball(SUNGOLD, 0, -17, 3.6)
    [bones(F, (X(a), Y(b) + q), (X(c), Y(e) + q), 3.4, 44, SUNK, i) for i, (a, b, c, e) in enumerate(((-84, 52, -62, 38), (34, 26, 56, 18), (-34, 18, -58, 14)))]; F.g(34, soft=2, gloss=.4).ball(SUNKEN, X(84), Y(66), 13, 13); F.g(42, soft=1, gloss=.4).ball(SUNGOLD, X(84), Y(66), 5); F.g(36, soft=.6, gloss=.4).limb(SUNGOLD, *((X(84) + math.cos(a) * 12.4, Y(66) + math.sin(a) * 12.4, 1.8) for a in (i * .42 for i in range(16))))
    for i in range(17): a, b = d.uniform(-92, 92), d.uniform(14, 150); r = d.uniform(1.8, 5); abs(a) < 88 - b * .36 and F.g(62 - abs(a) * .4 - b * .06, soft=.6, gloss=.9, gain=1.1).ball(JELLY, X(a), Y(b) + 3 * math.sin(t + i), r)
    m = Y(66) - 4 * k.r; mh = 30 + 40 * k.r - 6 * k.w; F.g(60, **{**wet, 'soft': 4}).limb(JELLY, *((X(math.sin(a) * 54), m + 8 + mh * .52 * math.cos(a) + 7, 8) for a in (-1.45 + i * .29 for i in range(11)))); jaws(F, X(0), m + 6, 52 * w, mh, 9, 8, 15 + 4 * k.r, 9, cols=('06281a', '0a4424', '18843a', '4cc858')); [F.line([(X(a), m + 4 + mh * .40), (X(a + 1), m + 6 - mh * .44)], '58d060', 1.4) for a in (-26, -7, 17, 31)]
    for s in (-1, 1): eye(F, X(s * 27), Y(114), 16, 10.5 + 1.5 * k.r, ('a03004', 'ff9a10', 'fff060'), s, .52, brow='061c12', white='fff6b0'); F.g(64, over=True, **{**wet, 'soft': 3}).limb(JELLY, (X(s * 7), Y(118), 5), (X(s * 26), Y(131), 7), (X(s * 50), Y(133), 3.4))
    with F.on(X(5), Y(158), 9 + 3 * math.sin(t)):
        for i, (a, u) in enumerate(((-26, 22), (-14, 28), (0, 37), (14, 28), (26, 22))): F.g(46 - abs(a) * .3, soft=.5, gloss=.75).slab(GOLD, [(a - 7.6, 2 - abs(a) * .1), (a * 1.05 - 3.4, 13), (a * 1.18, u), (a * 1.05 + 3.4, 13), (a + 7.6, 2 - abs(a) * .1)], rise=3, wide=3); F.g(50 - abs(a) * .3, soft=.4, gloss=.8).ball(GOLD, a * 1.2, u + 2, 3.2); F.g(51 - abs(a) * .3, soft=.4, gloss=.8).ball(GLOW[('blue', 'rose', 'violet', 'rose', 'blue')[i]], a * 1.08, 12, 2.8)
        F.g(48, soft=.5, gloss=.8).limb(GOLD, *((math.sin(a) * 31, 3 - 7 * math.cos(a), 4.4) for a in (-1.4 + i * .35 for i in range(9)))); [F.g(57, soft=.4, gloss=.8).ball(GLOW[c], math.sin(a) * 30, 3 - 7 * math.cos(a), 3) for a, c in ((-.9, 'violet'), (-.45, 'rose'), (0, 'blue'), (.45, 'rose'), (.9, 'violet'))]; [F.g(44, soft=1.6, gloss=.6).limb(JELLY, (a, -3, 3.6), (a, -12 - b, 2.4), (a, -17 - b, 3.2)) for a, b in ((-22, 0), (-9, 5), (12, 2), (24, 6))]


# ---- 6 the Elder Elemental: ice round a coal that will not go out ----------------------------------------------------------------------------
ICE = R('0a1030 1c3a78 3a78c0 70bcec bcecff ffffff'); DEEP = R('0c0830 281c70 4c40b0 8078dc b8b4f8 f0f0ff')
def elder_elemental(F, k):
    up = 14 + 4 * k.b - 8 * k.w + 9 * k.r; j = 1.5 * k.j; t = k.b * math.pi; o = 1 + .16 * k.r - .08 * k.w; R_ = lambda a: math.radians(a)
    for i in range(9): a = -84 + i * 21; L = (58, 44, 66, 50, 76, 50, 66, 44, 58)[i] * o; shard(F, math.sin(R_(a)) * 18, 128 + up + math.cos(R_(a)) * 12, a, L, 10 + 2 * (i % 2), (DEEP, ICE)[i % 2], -44 + (i % 2) * 5)
    for i, (a, x, y, L, w) in enumerate(((180, 0, 66, 62, 15), (190, -14, 72, 54, 13), (170, 14, 72, 54, 13), (204, -26, 82, 44, 11), (156, 26, 82, 44, 11), (222, -34, 94, 34, 10), (138, 34, 94, 34, 10))): shard(F, x, y + up, a, L + 3 * math.sin(t + i), w, (ICE, DEEP)[i % 2], -10 + (6 - i) * 2.4)
    for s in (-1, 1):
        for i, (a, x, y, L, w) in enumerate(((26, 40, 112, 58, 14), (58, 44, 112, 46, 13), (92, 42, 106, 38, 12), (-4, 30, 120, 44, 12), (124, 36, 98, 34, 11))): shard(F, s * x, y + up, s * a, L * o, w, (DEEP, ICE)[(i + (s > 0)) % 2], 14 + (4 - i) * 2)
        G = mix(k, (s * 96, 72), (s * 76, 82), (s * 112, 122)); G = (G[0], G[1] + up * .8 + 3 * math.sin(t + s)); c = mix(k, 176, 196, 60) * s if s > 0 else -mix(k, 176, 196, 60)
        F.g(20, soft=1, lit=1.55).ball(GLOW['blue'], *G, 9 + 2 * k.r); [shard(F, G[0] + math.sin(R_(c + a)) * 5, G[1] + math.cos(R_(c + a)) * 5, c + a, L, w, (ICE, DEEP)[i % 2], 26 + i) for i, (a, L, w) in enumerate(((-46, 24, 5), (-20, 32, 5.4), (6, 34, 5.4), (32, 29, 5), (78, 20, 5)))]; shard(F, G[0] - math.sin(R_(c)) * 6, G[1] - math.cos(R_(c)) * 6, c + 180, 26, 11, DEEP, 24)
        for i in range(3): q = (i + 1) / 4; a, b = s * 52 + (G[0] - s * 52) * q, 108 + up + (G[1] - 108 - up) * q; shard(F, a, b - 6 + 3 * math.sin(t + i * 2), s * (20 + i * 50), 13, 5, ICE, 8)
    q = 1 + .12 * math.sin(t) + .45 * k.r + .15 * k.w; F.g(30, gain=.05).ball(DEEP, 0, 96 + up, 25, 27, rz=2); F.g(33, soft=4, lit=1.80).ball(GLOW['fire'], 0, 96 + up, 15 * q, 16 * q); blaze(F, 0, 96 + up, 15 * q, 34 * q, 32, 'fire', t, 0, 5, 1.7)
    for i in range(8): a = 22.5 + i * 45; shard(F, math.sin(R_(a)) * (22 + 6 * k.r), 96 + up + math.cos(R_(a)) * (23 + 6 * k.r), a, 20, 8, (ICE, DEEP)[i % 2], 44)
    x, y = j, 146 + up; F.g(40, gain=.05).ball(DEEP, x, y, 19, 22, rz=2)
    for i, (a, b, c, L, w) in enumerate(((-15, -4, -24, 38, 10), (15, -4, 24, 38, 10), (-9, 6, -12, 44, 10), (9, 6, 12, 44, 10), (0, 9, 0, 54, 11))): shard(F, x + a, y + b, c, L * (1 + .06 * k.r), w, (DEEP, ICE)[(i + 1) % 2], 50 + i * 2)
    for i in range(9): a = (i - 4) * 4.6; shard(F, x + a, y - 11 - abs(i - 4) * -1.2 - 3 * k.r * (abs(i - 4) < 3), 180 - a * 1.6, 30 - abs(i - 4) * 4 + 2 * math.sin(t + i), 4.4, ERMINE if i % 2 else ICE, 54 - abs(i - 4))
    for s in (-1, 1): F.poly([(x + s * 3, y - 2), (x + s * 14, y + 5), (x + s * 13, y - 3), (x + s * 6, y - 6)], GLOW['fire'][1]); F.poly([(x + s * 4.6, y - 2), (x + s * 13, y + 3.4), (x + s * 12, y - 2.4), (x + s * 6.6, y - 4.8)], GLOW['fire'][3]); F.poly([(x + s * 6.6, y - 1.8), (x + s * 11.4, y + 1.4), (x + s * 10.8, y - 1.8), (x + s * 7.6, y - 3.2)], 'fffbe0')
    if k.r > .5: F.poly([(x - 7, y - 9), (x + 7, y - 9), (x + 5, y - 17), (x, y - 20), (x - 5, y - 17)], GLOW['fire'][1]); F.poly([(x - 4.6, y - 10.6), (x + 4.6, y - 10.6), (x + 3, y - 15.6), (x, y - 17.6), (x - 3, y - 15.6)], GLOW['fire'][4])
    for i, (g, c) in enumerate((('fire', 0), ('blue', 1.571), ('green', 3.142), ('violet', 4.712))): a = c + .5 * math.sin(t) + .5; X, Y = math.cos(a) * 128 * o, 118 + up + math.sin(a) * 74; back = 58 if math.sin(a) < 0 else -50; F.g(back, soft=2, lit=1.7).ball(GLOW[g], X, Y, 7 + k.r).limb(GLOW[g], *curve((X, Y, 5.4), (X + math.sin(a) * 13, Y - math.cos(a) * 10, 3.4), (X + math.sin(a) * 26 - math.cos(a) * 4, Y - math.cos(a) * 16, .3), n=4))


# ---- 10 the Abyss Lord: a bone mask, six eyes, a crown of thorns behind him and the deep below ------------------------------------------------
ABYSS = R('0a0410 260e2a 4c1c4a 7c3270 b45a9c f0a8d4'); CRUST = R('08060c 1c121c 3a2632 604252 947088 d8b8c4'); EMBERS = R('240408 6c1008 c03408 ff7c18 ffc850 fffbd0')
def abyss_lord(F, k):
    up = 2.4 * k.b - 9 * k.w + 7 * k.r; j = 1.5 * k.j; t = k.b * math.pi; hot = .3 + .7 * max(k.w, k.r)
    with F.on(0, 122 + up, 5 * math.sin(t) + 14 * k.r):
        F.g(-60, soft=1, gloss=.5, tex=shells(.8, 8, 2, 3)).limb(EMBERS, *((math.sin(a) * 92, math.cos(a) * 80, 4.6) for a in (i * math.tau / 40 for i in range(41)))); [spike(F, [(math.sin(a) * 92, math.cos(a) * 80, 5), (math.sin(a) * (106 + 8 * (i % 2)), math.cos(a) * (93 + 8 * (i % 2)), 3.2), (math.sin(a) * (120 + 16 * (i % 2)), math.cos(a) * (106 + 16 * (i % 2)), .3)], EMBERS, -58) for i, a in enumerate(q * math.tau / 16 for q in range(16)) if math.cos(a) > -.55]
    for s in (-1, 1):                                                                                      # arms of the deep instead of legs
        for i, (a, b, r, z, c) in enumerate(((58, 26, 15, -20, 0), (92, 40, 14, -10, 1.3), (122, 16, 12, 6, 2.6), (72, 10, 15, 16, 4), (34, 8, 16, 26, 5.2))):
            v = math.sin(t + c) * 4; run = curve((s * 14, 62 + up * .7, r * 1.35), (s * a * .56, 40 - i * 3 + v * .4, r * 1.12), (s * a, 10 + (3 if i > 2 else 6), r * .82), (s * (a + 26), 10 + b * .3 + v, r * .5), (s * (a + 28 - 8 * (i % 2)), 26 + b * .55 + v * 2 + 14 * k.r, r * .28), (s * (a + 12), 30 + b * .5 + v * 2 + 14 * k.r, .5), n=6); F.g(z, soft=2.4, gloss=.35, tex=shells(.7, 6, 2.6, i)).limb(ABYSS, *run)
            for q in range(3, len(run) - 7, 3): x, y, w = run[q]; F.g(z + w * .9, soft=.8).ball(ASH, x + s * w * .10, y - w * .52, w * .27, w * .20); F.g(z + w * .9 + 2.2, gain=.3).ball(ABYSS, x + s * w * .10, y - w * .54, w * .12, w * .09)
    for q in (-1, 0, 1): run = curve((q * 12, 60 + up * .7, 17), (q * 19, 34, 15), (q * 26 + 3 * math.sin(t + q), 9, 12), (q * 40 + 5, 5, 6), (q * 50 + 9, 14, .5), n=6); F.g(30 - abs(q) * 2, soft=2.4, gloss=.35, tex=shells(.7, 6, 2.6, 7 + q)).limb(ABYSS, *run)
    F.g(24, soft=6, tex=hide(1.0, 6, 11, 5)).ball(CRUST, 0, 74 + up, 31, 27).ball(CRUST, j * .5, 112 + up, 52, 32); [F.g(38, soft=2.4, tex=sinew(1.0, 5, 18, 21 + s)).ball(CRUST, s * 23 + j * .5, 114 + up, 25, 19, a=-s * 12) for s in (-1, 1)]; [F.g(38 - i, soft=1.4, tex=sinew(.7, 3, 9, 25 + i)).ball(CRUST, s * 10 + j * .4, 92 + up - i * 11, 10, 6.8) for i in range(3) for s in (-1, 1)]
    for run in ([(-6, 104), (-16, 100), (-22, 108), (-36, 104), (-44, 112)], [(6, 104), (18, 101), (24, 109), (38, 105), (46, 113)], [(-2, 94), (-5, 82), (1, 74), (-3, 62)], [(-9, 112), (-14, 122), (-26, 126)], [(9, 112), (15, 122), (27, 125)]): vein(F, [(a + j * .4, b + up) for a, b in run], 58, 'fire', 1.5 + 1.0 * hot, .16 + .3 * hot)
    [shard(F, j * .5, 104 + up, a, L * (1 + .16 * k.r), w, GLOW['fire'], 60 + i) for i, (a, L, w) in enumerate(((180, 19, 7.4), (0, 15, 7.4)))]
    for s in (-1, 1):
        S = (s * 58, 128 + up); E = mix(k, (s * 92, 98), (s * 90, 92), (s * 98, 128)); G = mix(k, (s * 96, 60), (s * 76, 66), (s * 118, 166)); brawn(F, CRUST, S, E, 19, 30, 4, 31 + s); brawn(F, CRUST, E, G, 15.5, 36, 3, 33 + s, end=.7); vein(F, [(S[0] + (E[0] - S[0]) * q + 3 * (i % 2), S[1] + (E[1] - S[1]) * q) for i, q in enumerate((.35, .5, .7, .85))], 58, 'fire', 1.4, .2 + .3 * hot); talons(F, CRUST, *G, 14, 46, mix(k, s * 8, s * -14, s * 158), 1.15, .75, HORN, s if k.r < .5 else -s)
        [spike(F, [(E[0] + (G[0] - E[0]) * q + s * 9, E[1] + (G[1] - E[1]) * q, 4), (E[0] + (G[0] - E[0]) * q + s * 20, E[1] + (G[1] - E[1]) * q + 5, 2.6), (E[0] + (G[0] - E[0]) * q + s * 30, E[1] + (G[1] - E[1]) * q + 16, .3)], HORN, 44) for q in (.15, .5)]
        for a, b, c in ((-12, 10, -4), (3, 11, 5), (17, 4, 16)): spike(F, [(S[0] + s * a, S[1] + b, 6.6), (S[0] + s * (a + c * .5), S[1] + b + 15, 4.6), (S[0] + s * (a + c), S[1] + b + 34, .3)], HORN, 50, tex=bone(.8, 3, 7, 3))
        pauldron(F, CRUST, S[0] + s * 1, S[1] - 1, s, 30, 56, None, 3, bone(1.1, 5, 10, 14 + s), (.12, -.42), 5 + s, gloss=.12, jag=.16)
        for run in ([(-17, 6), (-8, 0), (-10, -7), (1, -13)], [(4, 14), (9, 4), (18, 1), (23, -8)], [(-3, 14), (-6, 7)]): vein(F, [(S[0] + s * a, S[1] + b) for a, b in run], 84, 'fire', 1.3, .14 + .3 * hot)
    x, y = j, 146 + up; g = .10 + .75 * k.r; bone_ = lambda n: dict(soft=2, lit=.24, tex=bone(.9, 4, 9, n))
    for s in (-1, 1):
        spike(F, [(x + s * 13, y + 13, 9.4), (x + s * 34, y + 14, 9), (x + s * 52, y + 28, 7), (x + s * 50, y + 52, 4), (x + s * 38, y + 66, .4)], HORN, 58, tex=shells(.8, 6, 2.0, 2)); spike(F, [(x + s * 16, y + 3, 5), (x + s * 30, y - 1, 4.4), (x + s * 40, y + 8, .4)], HORN, 57, tex=shells(.8, 5, 1.6, 4)); spike(F, [(x + s * 14, y - 9, 4.4), (x + s * 25, y - 16, 3.6), (x + s * 29, y - 6, .4)], HORN, 56)
    F.g(60, **bone_(3)).ball(BONE, x, y - 24 - 12 * g, 12, 6).limb(BONE, (x - 14, y - 12 - 6 * g, 3.4), (x - 10, y - 23 - 12 * g, 4), (x + 10, y - 23 - 12 * g, 4), (x + 14, y - 12 - 6 * g, 3.4)); F.g(58, gain=.05).ball(CRUST, x, y - 17 - 5 * g, 13, 8 + 8 * g, rz=2); k.r > .5 and F.g(59, soft=2, lit=1.6).ball(GLOW['fire'], x, y - 20, 9, 6)
    F.g(64, **bone_(1)).slab(BONE, loop([(x, y + 24), (x - 17, y + 17), (x - 21, y + 1), (x - 13, y - 9), (x - 7, y - 20), (x, y - 24), (x + 7, y - 20), (x + 13, y - 9), (x + 21, y + 1), (x + 17, y + 17)], 2), rise=5, wide=9, belly=7, deep=17)
    for i in range(8): a = (i - 3.5) * 3.2; spike(F, [(x + a, y - 17 + abs(a) * .5, 1.9), (x + a * .96, y - 27 + abs(a) * .5 - 2 * (i % 2), .3)], BONE, 78); spike(F, [(x + a, y - 25 - 12 * g + abs(a) * .2, 1.8), (x + a * .96, y - 18 - 12 * g + abs(a) * .2, .3)], BONE, 74)
    for a, b, r in ((8.6, 3, 5.4), (12.4, 13, 3.4), (6.0, 14.6, 2.4)):
        for s in (-1, 1): F.poly([(x + s * (a - r * 1.0), y + b - r * .30), (x + s * (a + r * .1), y + b + r * .50), (x + s * (a + r * 1.15), y + b + r * .78), (x + s * (a + r * 1.0), y + b - r * .10), (x + s * a, y + b - r * .72)], '0b0812'); F.dot(x + s * a, y + b, r * .46, GLOW['fire'][1], r * .42); F.dot(x + s * a, y + b, r * .32, GLOW['fire'][3], r * .30); F.dot(x + s * a, y + b, max(.5, r * .15), 'fffbe0')
    F.poly([(x, y - 5), (x - 3.4, y - 12), (x - .8, y - 10.6), (x + .8, y - 10.6), (x + 3.4, y - 12)], '0b0812'); shard(F, x, y + 15, 0, 16, 5, GLOW['fire'], 84); [F.line(q, '1a0f18', 1) for q in ([(x - 16, y + 9), (x - 11, y + 5), (x - 13, y - 2)], [(x + 4, y + 22), (x + 6, y + 17), (x + 3, y + 13)], [(x + 17, y + 5), (x + 15, y - 3)])]


FOES = {'SLIME_KING': slime_king, 'ELDER_ELEMENTAL': elder_elemental, 'ABYSS_LORD': abyss_lord, 'BS004': spider_queen, 'BS005': golem, 'ALPHA_WOLF': alpha_wolf, 'CURSED_ALPHA': cursed_alpha, 'BS003': dragon, 'SKELETON_LORD': skeleton_lord, 'ORC_WARLORD': orc_warlord, 'GOBLIN_CHIEF': goblin_chief, 'BS001': goblin_king, 'BS002': ogre, 'LICH': lich, 'PHANTOM_KNIGHT': phantom_knight}
LAMPS = {'SKELETON_LORD': ('ffb060', (.9, -.1))}


def draw(name, i, k=1.0):
    rim, side = LAMPS.get(name, ('ffc890', (.85, -.3))); F = Dread(Light(rim=rim, side=side, strength=.8, key=.82, amb=.24, brush=.05, shadow=.84))
    with F.on(k=k): FOES[name](F, K(*FRAMES[i]))
    return F.fire()


# ---- into the game ---------------------------------------------------------------------------------------------------------------------------
BOARD = 'BS001', 'BS002', 'BS003', 'BS004', 'BS005'                       # the raid board shows these in a portrait of their own (foes.py)


def fit(name): return min(1.0, ROOM / max(GY - draw(name, i).getbbox()[1] for i in range(BREATHS)))                   # standing quietly, all of it shows


def sheet(name):
    """All moments in rows of four, in cells of one size, and the cell: width, height, the foot from the left and from the top."""
    k = fit(name); got = [draw(name, i, k) for i in range(len(FRAMES))]; boxes = [im.getbbox() for im in got]; x0, y0, x1, y1 = (f(b[i] for b in boxes) for i, f in enumerate((min, min, max, max))); w, h = x1 - x0, y1 - y0; out = Image.new('RGBA', (w * COLUMNS, h * (len(got) // COLUMNS)))
    for i, im in enumerate(got): out.paste(im.crop((x0, y0, x1, y1)), (i % COLUMNS * w, i // COLUMNS * h))
    a = out.getchannel('A'); p = out.convert('RGB').quantize(255, method=Image.MEDIANCUT, kmeans=1, dither=0).convert('RGBA'); p.putalpha(a); p.paste((0, 0, 0, 0), None, a.point(lambda v: 0 if v else 255)); return p, (w, h, CX - x0, GY - y0)


def write(only=()):
    """One picture for each boss, <boss>.bytes, or <boss>_stage.bytes where the raid board has the other name, and their cells in Boss.txt."""
    folder = os.path.join(kit.OUT, 'Boss'); path = os.path.join(folder, 'Boss.txt'); lines = {q.split()[0]: q for q in open(path).read().splitlines()} if os.path.exists(path) else {}; names = list(only or FOES)
    with Pool(8) as pool: done = pool.map(sheet, names, 1)
    for name, (im, cell) in zip(names, done): key = name + '_stage' * (name in BOARD); im.save(os.path.join(folder, key + '.bytes'), 'PNG', optimize=True); lines[key] = f'{key} {" ".join(map(str, cell))}'; print(key, im.size, cell)
    open(path, 'w', newline='\n').write('\n'.join(sorted(lines.values())) + '\n')


if __name__ == '__main__': write(sys.argv[1:])
