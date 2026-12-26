"""The first close-ups of the fifteen bosses: flat pixel drawings, laid on in a few steps of light (forge.py). The raid board still shows its
five (BOARD); the scenes that open the fights have had their own since 2026-12-26 (dread.py), so only those five are written.
Units are pixels of the stage, two drawn ones each; x is to the right and y up from the ground between the feet.
Each painter draws one moment: k.b breath 0..1, k.w winding up 0..1, k.r the roar 0..1, k.j a tremble."""
import math, os, random, sys
from contextlib import contextmanager
from multiprocessing import Pool
from PIL import Image, ImageDraw
import kit, vista
from forge import Fine, Light, blend, folds, hide, petals, plates, rock, strands, weave

D, COLUMNS = 1, 4; W, H, CX, GY = 460, 300, 230, 286; ROOM = 200
FRAMES = [(0, i / 6 * 2, 0, 0) for i in range(6)] + [(.45, .5, 0, 0), (.85, .5, 0, 0), (1, .6, 0, 0)] + [(.2, .3, .7, 0), (0, .1, 1, 1), (0, .2, 1, -1)]
class K:
    def __init__(k, w, b, r, j): k.w, k.b, k.r, k.j = w, .5 - .5 * math.cos(math.pi * b), r, j
def mix(k, calm, ready, roar): return tuple(a + (b - a) * k.w + (c - a) * k.r for a, b, c in zip(calm, ready, roar)) if isinstance(calm, tuple) else calm + (ready - calm) * k.w + (roar - calm) * k.r
R = lambda s: s.split()


def curve(*pts, n=6):
    out = []; P = [pts[0], *pts, pts[-1]]
    for a, b, c, d in zip(P, P[1:], P[2:], P[3:]): out += [tuple(.5 * (2 * q + (r - p) * t + (2 * p - 5 * q + 4 * r - s) * t * t + (3 * q - p - 3 * r + s) * t ** 3) for p, q, r, s in zip(a, b, c, d)) for t in (i / n for i in range(n))]
    return out + [pts[-1]]


class Part:
    def __init__(s, foe, lump): s.o, s.l = foe, lump
    def ball(s, ramp, x, y, rx, ry=None, z=0, a=0, rz=None):
        c, q = math.cos(math.radians(a)), math.sin(math.radians(a)); m = s.o.m; X, Y = s.o.p(x, y); k = s.o.k; s.l.ball(ramp, X, Y, rx * k, (ry or rx) * k, z, rz and rz * k, math.degrees(math.atan2(m[1] * c + m[3] * q, m[0] * c + m[2] * q))); return s
    def limb(s, ramp, *pts, z=0): s.l.limb(ramp, *((*s.o.p(p[0], p[1]), p[2] * s.o.k, *p[3:]) for p in pts), z=z); return s
    def slab(s, ramp, pts, z=0, rise=2.0, **k): s.l.slab(ramp, [s.o.p(*p) for p in pts], z, rise, **k); return s


class Foe:
    def __init__(s, light=None): s.f = Fine(W, H, D); s.m, s.k, s.light, s.front, s.behind, s.d = (1, 0, 0, -1, CX, GY), 1.0, light, [], [], random.Random(5)
    def p(s, x, y): a, b, c, d, e, f = s.m; return a * x + c * y + e, b * x + d * y + f
    @contextmanager
    def on(s, x=0, y=0, turn=0, k=1.0, flip=1):
        was = s.m, s.k; a, b, c, d, e, f = s.m; e, f = s.p(x, y); q, r = math.cos(math.radians(turn)) * k, math.sin(math.radians(turn)) * k; s.m = ((a * q + c * r) * flip, (b * q + d * r) * flip, -a * r + c * q, -b * r + d * q, e, f); s.k *= k
        try: yield s
        finally: s.m, s.k = was
    def g(s, z=0, **k): return Part(s, s.f.lump(z, **{**dict(soft=2.6, flat=.8), **k}))
    # ---- drawn over it or behind it, in plain colours
    def poly(s, pts, col, back=False): q = [tuple(v * D for v in s.p(*p)) for p in pts]; (s.behind if back else s.front).append(lambda d: d.polygon(q, fill='#' + col))
    def line(s, pts, col, w=.5, back=False): q = [tuple(v * D for v in s.p(*p)) for p in pts]; n = max(1, round(w * D * s.k)); (s.behind if back else s.front).append(lambda d: d.line(q, fill='#' + col, width=n, joint='curve' if n > 2 else None))
    def dot(s, x, y, r, col, ry=None, back=False): X, Y = (v * D for v in s.p(x, y)); a, b = r * D * s.k, (ry or r) * D * s.k; (s.behind if back else s.front).append(lambda d: d.ellipse((X - a, Y - b, X + a, Y + b), fill='#' + col) if a > .8 else d.point((X, Y), fill='#' + col))
    def fire(s):
        s.f.fire(s.light); im = kit.im.convert('RGBA'); d = ImageDraw.Draw(im); [q(d) for q in s.front]
        if s.behind: low = Image.new('RGBA', im.size); d = ImageDraw.Draw(low); [q(d) for q in s.behind]; low.alpha_composite(im); im = low
        return im


# ---- colours, dark to light, turning cool in the shade and warm in the light ------------------------------------------------------------
BONE = R('3a2a30 6e5648 a88c68 d8c090 f4e6b8 fffbe4'); OLD = R('2c2630 5a5058 8c8078 bcb09a e2dabc fbf6de'); GOLD = R('3c180c 7c4412 bc7c1c e8ac30 ffd458 fff4b0'); STEEL = R('161a2c 303a54 56688a 8ca2c0 c4d6e8 ffffff'); IRON = R('101018 24242e 40404c 666672 9a9aa4 dcdce0'); BLACK = R('08080f 16162a 2a2c48 484c70 7a82a8 c4d0ea')
LEATHER = R('1c0e10 3a1e18 663620 94562c c08044 e8b070'); WOOD = R('1e0f12 40221a 6c3e22 9a6230 c68c48 ecc07c'); RED = R('2c0614 5e0c20 9c1a28 d03a34 f0704c ffb080'); CLAW = R('14101a 2e2630 564a4c 8c7c6c c8b894 fff4d4'); ROYAL = R('180a30 341458 5a2484 8a40b0 bc70d8 f0b0ff'); ERMINE = R('6c6480 9c94a8 ccc4cc ece6e4 fffcf4 ffffff')
RUBY = R('4a0418 8c0c28 d82840 ff6068 ffb0a8 ffffff'); SAPPHIRE = R('081c50 104090 2878d8 60b8ff b4e8ff ffffff'); EMERALD = R('04301c 0a6034 18a050 58dc80 b8ffc0 ffffff'); AMETHYST = R('24084c 481490 7c34d0 b070ff e0c0ff ffffff')
GOBLIN = R('10241c 1e4424 366c2a 62983a 9cc452 dcec90'); GOBLIN_ = R('2a3820 50602a 808a3a b0b454 dcd884 fbf6c0'); INNER = R('4a1424 84303c c0605c e8907c ffc0a0 ffe4c8')


# ---- pieces that many of them have --------------------------------------------------------------------------------------------------------
def fang(F, x, y, X, Y, w, cols=('8a6a50', 'e8d6a4', 'fffbe0')):
    """A tooth or a spike from its root to its point, dark on one side."""
    L = math.hypot(X - x, Y - y) or 1; u, v = -(Y - y) / L * w, (X - x) / L * w; F.poly([(x + u * 1.3, y + v * 1.3), (X, Y), (x - u * 1.3, y - v * 1.3)], cols[0]); F.poly([(x + u, y + v), (x + (X - x) * .92, y + (Y - y) * .92), (x - u, y - v)], cols[1]); F.poly([(x + u, y + v), (x + (X - x) * .8, y + (Y - y) * .8), (x + u * .1, y + v * .1)], cols[2])


def eye(F, x, y, rx, ry, cols, side=1, slant=.55, open_=1.0, slit=True, look=(0, 0), brow='14081a', white='fff2c0'):
    """cols: dark, middle, light of the iris. side 1 for the eye on the right; the inner corner lies low, so it scowls."""
    ry *= open_; q = side; n = 14; up = [(x + q * (t * 2 - 1) * rx, y + ry * (slant * (t * 2 - 1) + .95 * math.sin(math.pi * t) ** .8)) for t in (i / n for i in range(n + 1))]; lo = [(x + q * (t * 2 - 1) * rx, y + ry * (slant * (t * 2 - 1) - .95 * math.sin(math.pi * t) ** .8)) for t in (i / n for i in range(n + 1))]
    F.poly([(a, b + ry * .42) for a, b in up] + [(a, b - ry * .30) for a, b in reversed(lo)], brow); F.poly(up + lo[::-1], white); a, b = x + look[0] * rx, y + look[1] * ry; r = min(ry * .98, rx * .62)
    F.dot(a, b, r, cols[0], r * 1.02); F.dot(a, b - r * .12, r * .80, cols[1], r * .80); F.dot(a, b - r * .42, r * .48, cols[2], r * .40); F.dot(a, b, r * (.20 if slit else .42), '0c0410', r * (.86 if slit else .42)); F.dot(a - r * .38, b + r * .42, max(.4, r * .24), 'ffffff'); F.line(up, brow, max(.6, ry * .26))


def maw(F, x, y, w, h, up=7, low=6, long=5.0, smile=.0, tongue=True, cols=('1a0410', '4a0c1c', 'c04050', 'f08078'), skip=()):
    """An open mouth: dark within, a tongue, two rows of teeth."""
    n = 20; e = lambda t: (t * 2 - 1); T = [(x + e(t) * w, y + h * .5 * math.sin(math.pi * t) ** .55 + smile * e(t) ** 2) for t in (i / n for i in range(n + 1))]; B = [(x + e(t) * w, y - h * .62 * math.sin(math.pi * t) ** .6 + smile * e(t) ** 2) for t in (i / n for i in range(n + 1))]
    F.poly([(a, b + .7) for a, b in T] + [(a, b - .9) for a, b in reversed(B)], '0c0208'); F.poly(T + B[::-1], cols[0]); F.poly([(x + (a - x) * .80, y + (b - y) * .74 - h * .04) for a, b in T + B[::-1]], cols[1])
    if tongue and h > 7: F.dot(x, y - h * .34, w * .48, cols[2], h * .24); F.dot(x - w * .06, y - h * .30, w * .32, cols[3], h * .13)
    for i in range(up):
        if ('u', i) in skip: continue
        t = (i + .5) / up; a, b = T[round(t * n)]; q = long * (1.25 if i in (1, up - 2) else .72 + .16 * (i % 2)); fang(F, a, b + .4, a - e(t) * .8, b - min(q, h * .62), w / up * .74)
    for i in range(low): t = (i + .5) / low; a, b = B[round(t * n)]; q = long * (.95 if i in (0, low - 1) else .60); fang(F, a, b - .4, a - e(t) * .6, b + min(q, h * .5), w / low * .66)


def horn(F, pts, ramp=BONE, z=0, rings=0, **k): run = curve(*pts, n=5); F.g(z, soft=1, flat=.9, gloss=.3, tex=plates(.45, 40, 3.4, math.degrees(math.atan2(F.p(*pts[-1][:2])[1] - F.p(*pts[0][:2])[1], F.p(*pts[-1][:2])[0] - F.p(*pts[0][:2])[0])) - 90) if rings else None, **k).limb(ramp, *run)


def arm(F, ramp, S, E, G, r, z=0, tex=None, **k):
    """Shoulder, elbow, wrist, with the muscles a drawing would give them."""
    g = F.g(z, soft=3.6, tex=tex, **k); (a, b), (c, d), (e, f) = S, E, G; u = 1 if a >= 0 else -1; g.ball(ramp, a, b, r * 1.45, r * 1.40, z=1); g.limb(ramp, (a, b, r * 1.12), ((a + c) / 2, (b + d) / 2, r * 1.10), (c, d, r * .80)); L = math.degrees(math.atan2(f - d, e - c)); g.limb(ramp, (c, d, r * .82), (c + (e - c) * .34, d + (f - d) * .34, r * 1.04), (e, f, r * .62)); g.ball(ramp, (a + c) / 2 + u * r * .2, (b + d) / 2, r * .74, r * 1.15, z=r * .5, a=math.degrees(math.atan2(d - b, c - a)) - 90); return g


def fist(F, ramp, x, y, r, z, turn=0, flip=1, claw=None):
    with F.on(x, y, turn, flip=flip):
        F.g(z, soft=2).ball(ramp, 0, 0, r * 1.12, r * 1.0); g = None
        for i in range(4): q = -.72 + i * .48; F.g(z + r * .72 + i * .2, soft=.8, flat=.9).limb(ramp, (q * r, r * .52, r * .30), (q * r * 1.03, -r * .10, r * .33), (q * r * .98, -r * .60, r * .27))
        F.g(z + r * .95, soft=.8, flat=.9).limb(ramp, (r * .98, r * .30, r * .32), (r * .72, -r * .42, r * .32), (-r * .06, -r * .54, r * .26))
        if claw: [F.g(z + r * .98, soft=.3).limb(claw, ((-.72 + i * .48) * r, -r * .56, r * .16), ((-.72 + i * .48) * r, -r * .20, r * .04)) for i in range(4)]


def grab(F, ramp, x, y, r, z, turn=0, flip=1, claw=CLAW, spread=1.0, curl=.5):
    """An open hand reaching out, fingers apart and bent, claws at their ends. It points down when turn is 0."""
    with F.on(x, y, turn, flip=flip):
        F.g(z, soft=2.4).ball(ramp, 0, -r * .55, r * .92, r * .98).limb(ramp, (0, r * .2, r * .62), (0, -r * .5, r * .8)); a = -34 * spread
        for i, L in enumerate((1.25, 1.5, 1.45, 1.15)):
            t = math.radians(a + i * 23 * spread); s, c = math.sin(t), math.cos(t); b = (.62 + .08 * i) * curl; x0, y0 = s * r * .82, -r * .55 - c * r * .66; x1, y1 = x0 + s * L * r * .72, y0 - c * L * r * .62; x2, y2 = x1 + math.sin(t - b) * L * r * .56, y1 - math.cos(t - b) * L * r * .56; F.g(z + 1 + i * .4, soft=.8, flat=.9).limb(ramp, (x0, y0, r * .33), (x1, y1, r * .32), (x2, y2, r * .24)); claw and F.g(z + 2 + i * .4, soft=.3, gloss=.4).limb(claw, (x2, y2, r * .20), (x2 + math.sin(t - b * 1.3) * r * .30, y2 - math.cos(t - b * 1.3) * r * .30, r * .15), (x2 + math.sin(t - b * 2.2) * r * .68, y2 - math.cos(t - b * 2.2) * r * .62, r * .03))
        F.g(z + 3, soft=.8, flat=.9).limb(ramp, (r * .62, -r * .25, r * .36), (r * 1.20, -r * .72, r * .32), (r * 1.22, -r * 1.22, r * .24)); claw and F.g(z + 4, soft=.3, gloss=.4).limb(claw, (r * 1.22, -r * 1.24, r * .19), (r * 1.14, -r * 1.76, r * .03))


def leg(F, ramp, hip, knee, heel, r, z=0, toes=3, way=1, claw=CLAW, tex=None, boot=None):
    g = F.g(z, soft=3.6, tex=tex); (a, b), (c, d), (e, f) = hip, knee, heel; g.limb(ramp, (a, b, r * 1.35), ((a + c) / 2, (b + d) / 2, r * 1.28), (c, d, r * .92)); g.limb(ramp, (c, d, r * .92), (c + (e - c) * .36, d + (f - d) * .36, r * 1.02), (e, f + r * .7, r * .66)); F.g(z + 4, soft=2, tex=tex).ball(ramp, c, d + r * .06, r * .76, r * .74); q = boot or ramp; h = F.g(z + 5, soft=2.4); h.ball(q, e + way * r * .34, f + r * .52, r * 1.34, r * .72).ball(q, e, f + r * .8, r * .82, r * .8)
    if toes:
        for i in range(toes): t = e + way * r * (-.55 + i * 1.62 / max(1, toes - 1)) + way * r * .15; F.g(z + 6 + r * .9 + i * .3, soft=.8).ball(q, t, f + r * .34, r * .42, r * .40); claw and F.g(z + 8 + r * .9 + i * .3, soft=.3, gloss=.4).limb(claw, (t + way * r * .10, f + r * .28, r * .22), (t + way * r * .30, f + r * .02, r * .05))


def gem(F, x, y, r, ramp, z=0): F.g(z, soft=.5, gloss=.2).ball(ramp, x, y, r); F.dot(x - r * .3, y + r * .36, r * .26, 'ffffff')


def crown(F, x, y, w, h, z, ramp=GOLD, stones=(RUBY, SAPPHIRE), n=5, arc=.16, dip=0):
    """A crown from the front: the back points, a band in a bow, points with balls, stones."""
    e = lambda t: t * 2 - 1; low = lambda t: y - arc * w * math.cos(e(t) * 1.45)
    for i in range(n - 1): t = (i + 1) / n; a = x + e(t) * w * .82; F.g(z - 6, soft=.5, gain=.62).slab(ramp, [(a - w * .15, y + h * .10), (a, y + h * .92), (a + w * .15, y + h * .10)], rise=1.4); F.g(z - 5, soft=.4, gain=.7).ball(ramp, a, y + h * .96, w * .055)
    g = F.g(z, soft=.8, flat=.7, gloss=.5)
    for i in range(n): t = (i + .5) / n; a, b = x + math.sin(e(t) * 1.35) * w * 1.0, low(t); q = w * .24 * math.cos(e(t) * .9); X = x + math.sin(e(t) * 1.35) * w * 1.14; T = b + h * (1.12 if i == n // 2 else .98); F.g(z + 1, soft=.5, gloss=.5).slab(ramp, [(a - q, b + h * .20), (a - q * .45, b + h * .52), (X, T), (a + q * .45, b + h * .52), (a + q, b + h * .20)], rise=2.0); F.g(z + 3, soft=.4, gloss=.7).ball(ramp, X, T + w * .04, w * .075); gem(F, (a + X) / 2, b + h * .46, w * .060, stones[i % len(stones)], z + 4)
    run = [(x + math.sin(e(i / 12) * 1.5) * w, low(i / 12) + h * .10, h * .155) for i in range(13)]; F.g(z + 5, soft=.5, gloss=.5).limb(ramp, *run); [F.g(z + 6, soft=.3, gloss=.5).limb(ramp, *((a, b + q * h * .15, h * .045) for a, b, _ in run)) for q in (-1, 1)]
    for i in range(n + 1): t = (i + .5) / (n + 1); gem(F, x + math.sin(e(t) * 1.4) * w, low(t) + h * .10, w * .070 * (1.25 if n % 2 and i in (n // 2, n // 2 + 1) else 1), stones[(i + 1) % len(stones)], z + 8)


def skull(F, x, y, r, z, turn=0, horns=False, eyes=None, ramp=BONE, flip=1):
    with F.on(x, y, turn, flip=flip):
        if horns: [horn(F, [(q * r * .7, r * .45, r * .26), (q * r * 1.4, r * .7, r * .20), (q * r * 1.6, r * 1.4, r * .04)], ramp, z - 1) for q in (-1, 1)]
        F.g(z, soft=2).ball(ramp, 0, r * .22, r * .95, r * .84).ball(ramp, 0, -r * .42, r * .60, r * .46); [F.g(z + 1, soft=1).ball(ramp, q * r * .56, -r * .18, r * .24, r * .20) for q in (-1, 1)]; [F.dot(q * r * .38, r * .02, r * .27, '140a14', r * .30) for q in (-1, 1)]; F.poly([(0, -r * .16), (-r * .13, -r * .42), (r * .13, -r * .42)], '140a14'); [F.line([(q * r * .17, -r * .58), (q * r * .17, -r * .84)], '3a2a30', .5) for q in (-1, 0, 1)]; F.line([(-r * .4, -r * .70), (r * .4, -r * .70)], '3a2a30', .5)
        if eyes: [F.dot(q * r * .38, r * .0, r * .13, eyes) for q in (-1, 1)]


def feather(F, x, y, a, L, w, ramp, z=0):
    """From its quill at x, y along the angle a (degrees from upright, clockwise)."""
    t = math.radians(a); s, c = math.sin(t), math.cos(t); q = lambda u, v: (x + s * u * L + c * v * w, y + c * u * L - s * v * w); F.g(z, soft=.6, flat=.6, tex=plates(.7, 30, 2.6, math.degrees(math.atan2(-c, s)) + 90 - 0)).slab(ramp, [q(0, -.12), q(.22, -.62), q(.62, -.92), q(.90, -.60), q(1.04, .10), q(.92, .70), q(.60, .95), q(.22, .60), q(0, .12)], rise=1.6); F.line([q(0, 0), q(.55, .03), q(.94, .06)], 'f6e8c4', .5); F.poly([q(.80, -.86), q(.66, -.5), q(.76, -.36)], 'f6e8c4' if False else ramp[1])


def pauldron(F, x, y, r, z, ramp, side=1, spikes=3, trim=GOLD, spike=None):
    for i in range(spikes): a = math.radians(100 - side * 14 - side * i * 34); s, c = math.cos(a), math.sin(a); horn(F, [(x + s * r * .72, y + c * r * .56, r * .22), (x + s * r * 1.15, y + c * r * .95, r * .15), (x + s * r * 1.62 + side * r * .05, y + c * r * 1.50, r * .02)], spike or BONE, z + 1)
    for i in (2, 1, 0): k = 1 - .06 * i; X, Y = x + side * i * r * .14, y - i * r * .40; F.g(z + 6 - i * 2, soft=.8, flat=.7, gloss=.5).ball(ramp, X, Y, r * 1.08 * k, r * .72 * k, a=-side * 16); n = 12; run = [(X + math.cos(t) * r * 1.04 * k + side * .0, Y + math.sin(t) * r * .68 * k - side * (math.cos(t)) * r * .24, r * .085) for t in (math.radians(198 + j * 144 / n) for j in range(n + 1))]; trim and F.g(z + 7 - i * 2, soft=.4, gloss=.5).limb(trim, *run)


def belt(F, x, y, w, z, ramp=LEATHER, h=4.0, buckle=None, bow=.10): run = [(x + math.sin(t) * w, y - bow * w * math.cos(t), h) for t in (-1.5 + i * .25 for i in range(13))]; F.g(z, soft=.8, flat=.6).limb(ramp, *run); [F.g(z + 1, soft=.3).limb(ramp, *((a, b + q * h * .86, .7) for a, b, _ in run)) for q in (-1, 1)]; buckle and buckle(x, y - bow * w)


def cloak(F, L, Rr, foot, z, ramp, folds_=8, flare=1.3, wave=0.0, hem=None, rag=0.0, gain=.85):
    """Cloth hanging behind from two points on the shoulders."""
    (x0, y0), (x1, y1) = L, Rr; n = folds_; d = random.Random(3); mid = (x0 + x1) / 2; g = F.g(z, soft=3, flat=.55, gain=gain); hems = []
    for i in range(n): t = (i + .5) / n; x = x0 + (x1 - x0) * t; y = y0 + (y1 - y0) * t; X = mid + (x - mid) * flare + wave * math.sin(i * 1.3 + 1) * 6; e = foot + d.uniform(0, rag); q = abs(x1 - x0) / n; g.limb(ramp, *curve((x, y, q * .62), ((x * 1.4 + X * .6) / 2, y * .55 + foot * .45, q * .82), (X, e + q, q * flare * .74), n=4), z=(i % 2) * 2.2); hems.append((X, e + q * .5, q * flare * .80))
    if hem: [F.g(z + 1.5, soft=2, flat=.8, gain=gain + .12).limb(hem, (a - q, b + 1, q * .62), (a, b, q * .72), (a + q, b + 1, q * .62)) for a, b, q in hems]


def flame(F, x, y, w, h, cols=('d83010', 'ff8020', 'ffd050', 'fff8c8'), lean=0.0, back=False, seed=0):
    d = random.Random(seed)
    for i, c in enumerate(cols):
        k = 1 - i * .24; a, b = w * k, h * k; q = [(-1, .10), (-1.02, .30), (-.62, .52), (-.74, .78), (-.22, .66), (.04 + lean, 1.0), (.26, .62), (.66, .84), (.62, .50), (1.0, .34), (.96, .10), (.5, -.10), (-.5, -.10)]; F.poly([(x + u * a * .5 + lean * v * a, y + v * b * d.uniform(.94, 1.06)) for u, v in q], c, back)


# ---- 1 the Slime King: a hill of living jelly under a crown, with everything it swallowed still inside ---------------------------------------
JELLY = R('06281c 0c4a28 167a34 34ac44 74dc58 ccff94')
def slime_king(F, k):
    w = 84 + 3 * k.b + 13 * k.w - 9 * k.r; h = 128 - 4 * k.b - 22 * k.w + 20 * k.r; x = 2 * k.j; g = F.g(0, soft=16, flat=.72, gloss=.0)
    g.ball(JELLY, x, h * .52, w * .80, h * .50).ball(JELLY, x * 2, h * .80, w * .54, h * .27).ball(JELLY, 0, 20, w * 1.10, 22)
    for i in range(9): t = i / 8 * 2 - 1; g.ball(JELLY, t * w * 1.12, 8 + 3 * math.cos(i * 2.1), 17 + 3 * math.sin(i * 1.7), 9 + 2 * math.cos(i), z=(1 - t * t) * 12)
    for a, b, c, r in ((-.70, .62, .26, 6), (.74, .66, .20, 7), (-.40, .34, .10, 5), (.50, .36, .12, 5.5), (.08, .24, .06, 5)): F.g(9, soft=5).limb(JELLY, (a * w, b * h, r * .5), (a * w * 1.03, (b + c) / 2 * h, r * .72), (a * w * 1.04, c * h, r))
    y = h * .80; dim = JELLY[1]; mid = JELLY[2]; pale = JELLY[4]
    # what is inside, seen through the jelly
    with F.on(-w * .52, h * .36 + k.b, 18): F.dot(0, 3, 12, '5cbc50', 10.6); F.dot(0, -6, 7.6, '5cbc50', 6); F.dot(-1.6, 5, 9, '94dc68', 7); F.dot(-4.8, 1, 3.5, dim, 3.8); F.dot(4.4, 1, 3.3, dim, 3.8); F.poly([(0, -2), (-1.6, -5.4), (1.6, -5.4)], dim); [F.line([(q * 2.6, -8), (q * 2.6, -11.6)], dim, .7) for q in (-1, 0, 1)]
    with F.on(w * .54, h * .36 - k.b, -36): F.poly([(-2.8, 5), (-2.8, 33), (0, 40), (2.8, 33), (2.8, 5)], '5cbc50'); F.poly([(-2.8, 5), (-2.8, 33), (0, 40), (0, 5)], 'a0e474'); F.line([(-8, 4.6), (8, 4.6)], 'd0b83c', 2.2); F.line([(0, 3), (0, -7)], mid, 2.6); F.dot(0, -9, 2.2, 'd0b83c')
    for i in range(20): a = F.d.uniform(-.80, .80); b = 9 + F.d.random() * 15 * (1 - abs(a)); F.dot(a * w, b, 3.6, '8c8a24', 2.0); F.dot(a * w - .3, b + .7, 3.1, 'd8c43c', 1.5); F.dot(a * w - 1, b + 1, 1.0, 'fff08c', .6)
    for a, b, c, e in ((-.16, .20, 12, 24), (.24, .16, 10, -32)):
        with F.on(a * w, b * h, e): F.line([(-c, 0), (c, 0)], '74c45c', 2.6); [F.dot(p * c, q, 2.2, '94dc68') for p in (-1, 1) for q in (-1.6, 1.6)]
    for i in range(22): a = F.d.uniform(-.74, .74); b = (F.d.random() + k.b * .03) % .92; r = F.d.uniform(.8, 2.8); q = math.sqrt(max(0, 1 - (b - .35) ** 2 * 1.8)); F.dot(a * w * q, b * h, r, pale); F.dot(a * w * q, b * h, r * .68, JELLY[3]); F.dot(a * w * q - r * .3, b * h + r * .3, max(.4, r * .28), 'f4ffd8')
    # wet light on the skin
    F.line(curve((-w * .60 + x, h * .72), (-w * .50 + x, h * .88), (-w * .30 + x, h * .985), n=6), 'd8ffa8', 2.6); F.line(curve((-w * .66 + x, h * .56), (-w * .645 + x, h * .63), n=2), 'd8ffa8', 2.2); F.line(curve((w * .70, h * .24), (w * .90, h * .19), (w * 1.0, h * .13), n=4), 'b8f484', 1.8); F.line([(-w * .9, 17), (-w * .72, 22)], 'd8ffa8', 1.8)
    s = .9 + .24 * k.r - .1 * k.w; [eye(F, x + q * w * .30, h * .70, 15, 11 * s, ('a85c08', 'f0b020', 'fff080'), q, .50, 1, brow=JELLY[0], look=(0, -.05)) for q in (-1, 1)]
    for q in (-1, 1): F.g(22, soft=2, flat=.7).limb(JELLY, *curve((x + q * w * .08, h * .70 - 1.5, 3), (x + q * w * .28, h * .775 + 1.5 * k.r, 4.6), (x + q * w * .54, h * .87 + 2 * k.r, 2.4), n=4))
    maw(F, x, h * (.44 - .03 * k.r), w * (.48 + .02 * k.r), 13 + 26 * k.r + 4 * k.w, 9, 8, 6.4 + 3 * k.r, smile=5 - 3 * k.r, cols=('0c2414', '103a1c', 'c04058', 'f48090'))
    with F.on(x * 2.4, h * 1.03, -5 + 3 * k.j): F.g(24, soft=2).ball(RED, 0, 9, 27, 18); crown(F, 0, 4, 36, 31, 30, stones=(RUBY, SAPPHIRE, AMETHYST)); [F.g(44, soft=1, tex=hide(.6, 1.6, 3)).ball(ERMINE, math.sin(t) * 38, -4 - 6 * math.cos(t), 6.2, 5.2) for t in (-1.35 + i * .27 for i in range(11))]; [F.poly([(math.sin(t) * 38 - 1, -2.4 - 6 * math.cos(t)), (math.sin(t) * 38 + 1, -2.4 - 6 * math.cos(t)), (math.sin(t) * 38, -6.4 - 6 * math.cos(t))], '1c1828') for t in (-1.2, -.72, -.24, .24, .72, 1.2)]


# ---- 2 and BS001: goblins, the chief in his feathers and the king in his furs ---------------------------------------------------------------
def goblin_head(F, k, SK, SB, iris=('9c3808', 'f09018', 'ffe860'), z=40, jaw=1.0, ears=1.0, tusk=1):
    """The chin is at 0,0; about 46 high."""
    o = k.r; d = 9 * o; flick = 3 * k.b - 10 * k.w + 9 * o
    for q in (-1, 1):
        with F.on(q * 25, 25, flick, flip=q): F.g(z - 3, soft=1.2, flat=.6).slab(SK, [(-4, 9), (12, 13), (28, 15), (48 * ears, 22), (36 * ears, 6), (24, -5), (8, -9), (-4, -8)], rise=3.4, wide=5); F.g(z - 2, soft=1, flat=.6).slab(INNER, [(2, 5), (14, 8), (28, 10), (40 * ears, 17), (30, 4), (20, -2), (6, -4)], rise=-1.0); F.line([(4, 1), (18, 5), (32, 11)], INNER[1], .8); [F.g(z + 1, soft=.4, gloss=.6).ball(GOLD, 17 + i * 6, -5 + i * 2.6, 2.5) for i in range(2)]
    g = F.g(z, soft=5, flat=.8, tex=hide(.34, 5, 9)); g.ball(SK, 0, 30, 29, 20).ball(SK, 0, 40, 20, 12); [g.ball(SK, q * 19, 19, 12, 10, z=3) for q in (-1, 1)]; F.g(z + 1, soft=4, tex=hide(.3, 5, 9)).ball(SB, 0, 6 - d, 21 * jaw, 11).ball(SB, 0, 1 - d, 12 * jaw, 8, z=3); F.g(z + 1.5, soft=3).ball(SK, 0, 17, 25, 9)
    [eye(F, q * 13, 28.6, 8.6, 6.0 + 1.2 * o - .6 * k.w, iris, q, .55, 1, brow='101c10') for q in (-1, 1)]; [F.g(z + 7, soft=1.4, flat=.8).limb(SK, *curve((q * 3.5, 30.6, 2.2), (q * 13, 36.4 + o, 3.9), (q * 24, 41 + 2 * o, 2.2), n=4)) for q in (-1, 1)]
    maw(F, 0, 11.5 - d * .55, 18.5 * jaw, 6.5 + 17 * o + 2 * k.w, 8, 7, 4.2 + 2 * o, smile=3.4 - 1.6 * o); n = F.g(z + 9, soft=3, flat=.95); n.limb(SK, (0, 34, 3.4), (.6, 27, 4.6), (1, 21, 6.6)).ball(SK, -4.6, 19.6, 3.6, 3).ball(SK, 6.4, 19.6, 3.6, 3); [F.dot(1 + q * 3.6, 18.0, 1.5, '101c10', 1.1) for q in (-1, 1)]
    if tusk: [F.g(z + 12, soft=.5, gloss=.3).limb(BONE, *curve((q * 14.5 * jaw, 6.5 - d * 1.15, 2.9), (q * 17.5 * jaw, 13 - d, 2.4), (q * 16.5 * jaw, 20.5 - d * .9, .5), n=4)) for q in (-1, 1)]
    [F.line([(q * 6, 38.6), (q * 2, 41.4)], SK[1], .6) for q in (-1, 1)]; [F.dot(q * 22 + a, 17 + b, .8, SK[1]) for q in (-1, 1) for a, b in ((0, 0), (3, 2), (1, 4))]


PLUMES = (R('3a0818 7a1424 c82c30 f05a3c ff9a60 ffd0a0'), R('4a1c08 9a4410 e08418 ffb838 ffe078 fff8c8'), R('06283c 0c5464 188c90 40c4b0 94ecc8 e0ffec'), R('5a4448 94807c c8b8a4 ece0c8 fffaea ffffff'))
def goblin_chief(F, k):
    dn = 10 * k.w + 1.4 * k.b - 3 * k.r; T = hide(.40, 6, 11); X = 1.5 * k.j
    [leg(F, GOBLIN, (q * 15, 58 - dn), (q * (27 + 5 * k.w), 34 - dn * .5), (q * 25, 0), 12, 4, 3, q, tex=T) for q in (-1, 1)]
    g = F.g(8, soft=7, tex=T); g.ball(GOBLIN, 0, 62 - dn, 28, 20).ball(GOBLIN_, 0, 70 - dn, 26 + k.b, 23 + k.b, z=4).ball(GOBLIN, 0, 98 - dn, 36 + k.b, 22); [F.g(12, soft=5).ball(GOBLIN_, q * 13, 96 - dn, 15, 11) for q in (-1, 1)]; F.dot(0, 63 - dn, 1.4, GOBLIN_[0]); [F.line([(q * 6, 84 - dn), (q * 14, 82.5 - dn)], GOBLIN_[1], .7) for q in (-1, 1)]
    for i, (a, L) in enumerate(((-24, 24), (-13, 31), (0, 35), (13, 31), (24, 24))): F.g(15 + i % 2, soft=1, flat=.6, tex=folds(.7, 90, 5)).slab(LEATHER if i % 2 else R('2a1410 54281a 8a4a26 b87038 dc9c58 f8cc94'), [(a - 8, 51 - dn), (a + 8, 51 - dn), (a + 6, 51 - dn - L * .8), (a + 1, 51 - dn - L), (a - 5, 51 - dn - L * .84)], rise=1.6)
    belt(F, 0, 55 - dn, 30, 20, h=4.2, buckle=lambda x, y: skull(F, x, y, 8.4, 26)); [feather(F, q * 21, 48 - dn, 180 - q * 8, 21, 4.4, PLUMES[1 + q], 22) for q in (-1, 1)]
    # trophies: a skull upon furs on one shoulder, a string of teeth
    a = mix(k, (-62, 74), (-66, 66), (-78, 122)); b = mix(k, (-60, 44), (-72, 52), (-104, 148)); arm(F, GOBLIN, (-38, 106 - dn), (a[0], a[1] - dn), (b[0], b[1] - dn), 12, 14, T)
    F.g(24, soft=2, tex=hide(1.5, 2.6, 7)).ball(R('1c1010 3c2218 684028 94643c c09058 e8c088'), -39, 116 - dn, 21, 12, a=16); skull(F, -41, 125 - dn, 12, 28, 10, True, 'ffb030')
    run = [(math.sin(t) * 32, 112 - dn - 17 * math.cos(t), 1.6) for t in (-1.3 + i * .2 for i in range(14))]; F.g(22, soft=.4).limb(LEATHER, *run); [F.g(24, soft=.4, gloss=.3).limb(BONE, (p[0], p[1] - 1, 2.6), (p[0] * 1.02, p[1] - 9 - (i % 2) * 5, .5)) for i, p in enumerate(run[2:-2:2])]
    c = mix(k, (64, 76), (54, 116), (74, 116)); e = mix(k, (50, 52), (62, 150), (88, 88)); t = mix(k, 24, -24, 52)
    with F.on(e[0], e[1] - dn, -t): F.g(30, soft=1, tex=folds(.9, 90, 3.4)).limb(WOOD, (0, -28, 3), (0, 10, 3.4), (1, 62, 4.2)); jawbone(F, 1, 56)
    arm(F, GOBLIN, (38, 106 - dn), (c[0], c[1] - dn), (e[0], e[1] - dn), 12, 24, T); fist(F, GOBLIN, e[0], e[1] - dn, 10.5, 36, -t, 1, CLAW)
    if k.r > .5: grab(F, GOBLIN, b[0], b[1] - dn, 11.5, 26, 200, -1, CLAW, 1.2, .6)
    else: grab(F, GOBLIN, b[0], b[1] - dn, 11, 26, 6, -1, CLAW, .55, .7)
    for (x0, y0), (x1, y1) in ((a, b), (c, e)): [F.g(34, soft=.4).limb(LEATHER if i % 2 else BONE, *((x1 + (x0 - x1) * u - s * (y0 - y1) * .17, y1 - dn + (y0 - y1) * u + s * (x0 - x1) * .17, 2.0) for s in (-1, 0, 1))) for i, u in enumerate((.26, .36, .46))]
    with F.on(X, 106 - dn + 4 * k.r, 2 * k.j + mix(k, -3, 2, 4)):
        for row, n, L in ((0, 11, 52), (1, 10, 37)):
            for i in range(n): t = -80 + 160 * i / (n - 1); feather(F, math.sin(math.radians(t)) * 22, 41 + math.cos(math.radians(t)) * 9, t * 1.04, L * (1 - .18 * abs(math.sin(math.radians(t)))) * (1 + .02 * k.b + .04 * k.r), 5.6, PLUMES[(i * 2 + row) % 4], 14 + row * 4 + (i % 2))
        goblin_head(F, k, GOBLIN, GOBLIN_); war = 'd83828'
        for q in (-1, 1): F.poly([(q * 19, 23), (q * 27, 25), (q * 26.4, 22.4), (q * 19, 20.6)], war); F.poly([(q * 18.4, 18.6), (q * 25.6, 19.8), (q * 24.8, 17.4), (q * 18, 16.2)], war)
        run = [(math.sin(t) * 28.6, 45 - 3.4 * math.cos(t), 3.6) for t in (-1.45 + i * .29 for i in range(11))]; F.g(62, soft=.6).limb(LEATHER, *run); [F.g(64, soft=.4, gloss=.5).ball(BEADS[i % 3], math.sin(t) * 29, 44.8 - 3.6 * math.cos(t), 2.7) for i, t in enumerate(-1.4 + i * .2 for i in range(15)) if abs(t) > .22]; F.g(66, soft=.4, gloss=.5).ball(GOLD, 0, 43.4, 7.2, 8); gem(F, 0, 43.4, 5.0, SAPPHIRE, 70)


BEADS = (R('3a0818 8c1428 e03c38 ff7858 ffc0a0 ffffff'), R('06283c 0c5c68 18a098 58dcc0 b8fce0 ffffff'), R('4a1c08 9a4c10 e89020 ffc84c fff0a0 ffffff'))
def jawbone(F, x, y):
    with F.on(x, y):
        [F.g(31, soft=.5).limb(LEATHER, (-5, i * 4 - 8, 1.7), (5, i * 4 - 6.6, 1.7)) for i in range(5)]; F.g(33, soft=2, gloss=.2, tex=hide(.4, 4, 9)).limb(BONE, *curve((-9, -6, 6), (2, 9, 8.4), (22, 14, 8.4), (40, 5, 6.6), (48, -11, 3.6), (47, -20, 1.2), n=6)); [F.g(32, soft=.4, gloss=.4).limb(BONE, (a, b, 3.1), (a + c, b - 12 - (i % 2) * 3, .5)) for i, (a, b, c) in enumerate(((3, 3, -1), (11, 6, -1), (19, 7, 0), (27, 5, 1), (34, 1, 2)))]; [F.line([(6 + i * 9, 17 - abs(i - 1) * 2.4), (9 + i * 9, 14 - abs(i - 1) * 2.4)], BONE[1], .6) for i in range(4)]; [feather(F, -4 + i * 4, -8, 178 + (i - 1) * 16, 22, 3.8, PLUMES[i], 34 + i) for i in range(3)]


KING = R('0c2014 18422a 2c7034 52a044 90cc58 d8f498'); KING_ = R('243a20 4a6430 7c9040 b0bc5c dce08c fcfac8')
def goblin_king(F, k):
    dn = 9 * k.w + 1.4 * k.b - 3 * k.r; T = hide(.34, 7, 12); X = 1.5 * k.j; wide = k.b + 2 * k.r
    cloak(F, (-46, 112 - dn), (46, 112 - dn), 2, -6, RED, 9, 1.55 + .12 * k.r, k.r, ERMINE); [leg(F, KING, (q * 19, 50 - dn), (q * (33 + 4 * k.w), 30 - dn * .5), (q * 29, 0), 14, 6, 3, q, tex=T) for q in (-1, 1)]
    g = F.g(10, soft=8, tex=T); g.ball(KING, 0, 60 - dn, 42 + wide, 32).ball(KING_, 0, 66 - dn, 40 + wide, 35 + wide, z=5).ball(KING, 0, 104 - dn, 42, 22); [F.g(15, soft=5).ball(KING_, q * 15, 100 - dn, 18, 12) for q in (-1, 1)]; F.dot(0, 56 - dn, 2.2, KING_[0], 1.6); F.line(curve((-22, 44 - dn), (0, 38 - dn), (22, 44 - dn), n=4), KING_[1], .8)
    for i, a in enumerate((-26, -13, 0, 13, 26)): F.g(18 + (i + 1) % 2, soft=1, tex=folds(.7, 90, 5)).slab(ROYAL, [(a - 9, 40 - dn), (a + 9, 40 - dn), (a + 8, 14 - dn * .6 + abs(a) * .12), (a - 7, 14 - dn * .6 + abs(a) * .12)], rise=1.6); F.g(20, soft=.4, gloss=.5).limb(GOLD, (a - 7, 15 - dn * .6 + abs(a) * .12, 1.5), (a + 8, 15 - dn * .6 + abs(a) * .12, 1.5))
    belt(F, 0, 45 - dn, 43, 24, GOLD, 3.6, lambda x, y: (F.g(28, soft=.5, gloss=.6).ball(GOLD, x, y, 9.4, 8), gem(F, x, y, 5.6, RUBY, 33)))
    a = mix(k, (-66, 74), (-70, 66), (-82, 118)); b = mix(k, (-62, 44), (-74, 52), (-106, 146)); c = mix(k, (68, 76), (66, 112), (76, 112)); e = mix(k, (74, 62), (66, 134), (96, 120)); t = mix(k, 4, -20, 30)
    arm(F, KING, (-42, 108 - dn), (a[0], a[1] - dn), (b[0], b[1] - dn), 14, 18, T)
    with F.on(e[0], e[1] - dn, -t): F.g(34, soft=.8, gloss=.5).limb(GOLD, (0, -62 + dn * .5, 2.6), (0, 46, 3)); [F.g(35, soft=.5, gloss=.6).ball(GOLD, 0, y, 5, 3) for y in (-12, 12, 40, 46)]; F.g(35, soft=.8, gloss=.6).limb(GOLD, *curve((0, 46, 3), (-13, 56, 3), (-9, 74, 1), n=5)).limb(GOLD, *curve((0, 46, 3), (13, 56, 3), (9, 74, 1), n=5)); gem(F, 0, 62, 9.4, RUBY, 38); F.dot(-3, 65.4, 2.4, 'ffe0d0'); F.g(39, soft=.4, gloss=.5).ball(GOLD, 0, 74, 3)
    arm(F, KING, (42, 108 - dn), (c[0], c[1] - dn), (e[0], e[1] - dn), 14, 26, T); fist(F, KING, e[0], e[1] - dn, 12, 40, -t, 1, CLAW); grab(F, KING, b[0], b[1] - dn, 12.5, 28, *((200, -1, CLAW, 1.2, .6) if k.r > .5 else (6, -1, CLAW, .55, .7)))
    for (x0, y0), (x1, y1) in ((a, b), (c, e)): F.g(38, soft=.5, gloss=.6).limb(GOLD, *((x1 + (x0 - x1) * .30 - s * (y0 - y1) * .24, y1 - dn + (y0 - y1) * .30 + s * (x0 - x1) * .24, 4.0) for s in (-1, 0, 1)))
    [F.g(34, soft=3, tex=hide(1.0, 3, 6)).ball(ERMINE, math.sin(t) * 50, 116 - dn - 16 * math.cos(t), 14, 10.5) for t in (-1.35 + i * .3 for i in range(10))]; [F.poly([(math.sin(t) * 50 - 1.6, 119 - dn - 16 * math.cos(t)), (math.sin(t) * 50 + 1.6, 119 - dn - 16 * math.cos(t)), (math.sin(t) * 50.6, 110.5 - dn - 16 * math.cos(t))], '1c1828') for t in (-1.2, -.8, -.4, 0, .4, .8, 1.2)]
    with F.on(X, 112 - dn + 4 * k.r, 2 * k.j + mix(k, 2, -2, -4), 1.06): goblin_head(F, k, KING, KING_, ('a86008', 'f8c020', 'fff490'), 52, 1.10, 1.1); crown(F, 0, 45, 27, 27, 76, stones=(RUBY, SAPPHIRE, EMERALD))


# ---- 5 the Orc Warlord --------------------------------------------------------------------------------------------------------------------------
ORC = R('141e1e 283e2c 48603a 748850 a8b470 e0e0a8'); ORC_ = R('2c3024 505434 80804c b0a86c dcd098 fbf4d0')
def tufts(F, spots, ramp, z, r=3.0): [F.g(z + i * .3, soft=.6, tex=strands(.9, 3, 16)).limb(ramp, *curve((x, y, r), ((x + a) / 2 + u, (y + b) / 2 + v, r * .8), (a, b, .3), n=4)) for i, (x, y, a, b, u, v) in enumerate(spots)]


def orc_warlord(F, k):
    dn = 9 * k.w + 1.3 * k.b - 3 * k.r; T = hide(.40, 6, 11); X = 1.5 * k.j; M = R('180410 3c0818 741024 ac1c2c dc3c40 ff8874')
    with F.on(-20, 100 - dn, 9): F.g(-12, soft=.6, tex=folds(.8, 90, 3)).limb(WOOD, (0, -20, 2.4), (0, 104, 2.4)); F.g(-11, soft=.5).limb(WOOD, (-24, 96, 2), (22, 96, 2)); F.g(-10, soft=1, tex=folds(1.0, 90, 9)).slab(RED, [(-22, 95), (20, 95), (21, 60), (17 + 3 * k.r, 38), (9, 52), (1, 34), (-7, 52), (-16, 36), (-22, 58)], rise=1.8); skull(F, -1, 76, 10, -6, ramp=OLD); horn(F, [(0, 104, 2.6), (0, 112, 2), (0, 118, .3)], STEEL, -9)
    for q in (-1, 1): leg(F, ORC, (q * 17, 62 - dn), (q * (29 + 5 * k.w), 37 - dn * .5), (q * 27, 0), 13, 4, 0, q, tex=T, boot=IRON); F.g(14, soft=1.6, gloss=.5).limb(IRON, (q * (28 + 4 * k.w), 31 - dn * .4, 12), (q * 27, 13, 9)); F.g(16, soft=1, gloss=.6).ball(STEEL, q * (29 + 5 * k.w), 37 - dn * .5, 10, 9); horn(F, [(q * (29 + 5 * k.w), 38 - dn * .5, 4), (q * (34 + 5 * k.w), 41 - dn * .5, .5)], BONE, 18); [F.g(17, soft=.4, gloss=.4).limb(GOLD, (q * 27 - 9 + i, b, 1.1), (q * 27 + 9 - i, b, 1.1)) for i, b in ((0, 27 - dn * .3), (1, 14))]; F.g(18, soft=1, gloss=.5).ball(IRON, q * 31, 5, 15, 7)
    g = F.g(8, soft=7, tex=T); g.ball(ORC, 0, 66 - dn, 30, 20).ball(ORC_, 0, 76 - dn, 27, 20, z=3).ball(ORC, 0, 104 - dn, 43 + k.b, 25)
    for i, a in enumerate((-24, -8, 8, 24)): F.g(19 + (i in (1, 2)), soft=1, gloss=.5).slab(IRON, [(a - 9, 58 - dn), (a + 9, 58 - dn), (a + 10, 38 - dn), (a, 30 - dn), (a - 10, 38 - dn)], rise=2.6); F.g(22, soft=.4, gloss=.6).limb(GOLD, (a - 9, 38 - dn, 1.0), (a, 31 - dn, 1.0), (a + 9, 38 - dn, 1.0)); [F.g(22, soft=.3, gloss=.6).ball(STEEL, a + b, 51 - dn, 1.6) for b in (-5, 5)]
    F.g(18, soft=2, gloss=.3).slab(IRON, [(-34, 120 - dn), (34, 120 - dn), (38, 104 - dn), (30, 84 - dn), (0, 74 - dn), (-30, 84 - dn), (-38, 104 - dn)], rise=9, wide=20, belly=3); [F.g(17 - i, soft=1.4, gloss=.3).slab(IRON, [(-29 + i, 84 - i * 6 - dn), (29 - i, 84 - i * 6 - dn), (28 - i, 72 - i * 6 - dn), (0, 66 - i * 6 - dn), (-28 + i, 72 - i * 6 - dn)], rise=4, wide=7) for i in range(2)]; F.g(34, soft=.4, gloss=.4).limb(GOLD, (-38, 104 - dn, 1.6), (-30, 84 - dn, 1.6), (0, 74 - dn, 1.8), (30, 84 - dn, 1.6), (38, 104 - dn, 1.6)); [F.g(33, soft=.3, gloss=.4).ball(STEEL, q * (31 - i * 3), 111 - dn - i * 11, 1.8) for q in (-1, 1) for i in range(3)]; F.g(26, soft=.6, gloss=.3).slab(STEEL, [(-3, 116 - dn), (3, 116 - dn), (4.4, 90 - dn), (0, 82 - dn), (-4.4, 90 - dn)], rise=2); [F.line(q, '101018', .6) for q in ([(-24, 108 - dn), (-15, 98 - dn), (-17, 94 - dn)], [(20, 110 - dn), (26, 100 - dn)])]
    belt(F, 0, 63 - dn, 31, 24, h=4.6, buckle=lambda x, y: skull(F, x, y, 9, 30, eyes='ff5020'))
    a = mix(k, (-66, 78), (-70, 72), (-82, 116)); b = mix(k, (-62, 46), (-74, 48), (-104, 144)); c = mix(k, (68, 80), (62, 124), (78, 118)); e = mix(k, (74, 62), (52, 156), (100, 104)); t = mix(k, 2, -34, 44)
    arm(F, ORC, (-44, 110 - dn), (a[0], a[1] - dn), (b[0], b[1] - dn), 14, 18, T); F.g(26, soft=1.4, gloss=.5).limb(IRON, (a[0] + (b[0] - a[0]) * .30, a[1] - dn + (b[1] - a[1]) * .30, 14), (a[0] + (b[0] - a[0]) * .84, a[1] - dn + (b[1] - a[1]) * .84, 10.4)); fist(F, ORC, b[0], b[1] - dn - (5 if k.r < .5 else -5), 12, 30, 0 if k.r < .5 else 190, -1)
    with F.on(e[0], e[1] - dn, -t): F.g(32, soft=.8, tex=folds(.8, 90, 3)).limb(WOOD, (0, -60 + dn * .5, 3.4), (0, 72, 3.4)); [F.g(33, soft=.5).limb(LEATHER, (-3.6, y, 1.7), (3.6, y + 1.6, 1.7)) for y in range(-14, 16, 4)]; axe(F, 0, 60)
    arm(F, ORC, (44, 110 - dn), (c[0], c[1] - dn), (e[0], e[1] - dn), 14, 26, T); F.g(34, soft=1.4, gloss=.5).limb(IRON, (c[0] + (e[0] - c[0]) * .26, c[1] - dn + (e[1] - c[1]) * .26, 14), (c[0] + (e[0] - c[0]) * .74, c[1] - dn + (e[1] - c[1]) * .74, 11)); fist(F, ORC, e[0], e[1] - dn, 12.5, 42, -t)
    [pauldron(F, q * 47, 118 - dn, 21, 40, IRON, q, 3) for q in (-1, 1)]
    with F.on(X, 114 - dn + 3 * k.r, 2 * k.j + mix(k, 2, -3, -5), .94):
        d = 9 * k.r; z = 52; tufts(F, [(i * 1.5, 40, i * 5.2 + 7 * k.r + (i % 2) * 2, 80 - abs(i) * 4.6 + (i % 2) * 4, i * .6, 5) for i in (-4, 4, -3, 3, -2, 2, -1, 1, 0)], M, z + 13, 4.8); [F.g(z - 2, soft=1.2, flat=.6).slab(ORC, [(q * 23, 32), (q * 42, 40 + 3 * k.b), (q * 34, 24), (q * 24, 16)], rise=2.6) for q in (-1, 1)]; [F.g(z, soft=.4, gloss=.6).ball(GOLD, q * 34, 24, 2.4) for q in (-1, 1)]
        g = F.g(z, soft=5, tex=hide(.34, 5, 9)); g.ball(ORC, 0, 32, 26, 20); [g.ball(ORC, q * 17, 20, 12, 11, z=3) for q in (-1, 1)]; F.g(z + 1, soft=4).ball(ORC_, 0, 5 - d, 24, 12).ball(ORC_, 0, -1 - d, 16, 8, z=3); F.g(z + 1.5, soft=3).ball(ORC, 0, 18, 23, 9)
        [eye(F, q * 11.6, 29, 7.2, 4.4 + 1.2 * k.r, ('a01808', 'f05818', 'ffd060'), q, .6, 1, brow='0c1414') for q in (-1, 1)]; [F.g(z + 7, soft=1.4).limb(ORC, *curve((q * 2.6, 31, 3), (q * 12, 35, 4.6), (q * 22, 39, 2.4), n=4)) for q in (-1, 1)]; maw(F, 0, 9.5 - d * .55, 18, 6 + 16 * k.r + 2 * k.w, 8, 6, 3.8 + 2 * k.r, smile=-1.6)
        n = F.g(z + 9, soft=2.4); n.limb(ORC, (0, 32, 3), (0, 25, 4)).ball(ORC, 0, 21, 5.4, 4).ball(ORC, -5, 20, 3.4, 3).ball(ORC, 5, 20, 3.4, 3); [F.dot(q * 3.4, 18.6, 1.4, '0c1414', 1.0) for q in (-1, 1)]; F.g(z + 13, soft=.4, gloss=.6).limb(GOLD, *((math.sin(t) * 3.6, 16.6 + math.cos(t) * -3.4, 1.0) for t in (-2 + i * .5 for i in range(9)))); [F.g(z + 12, soft=.5, gloss=.3).limb(BONE, *curve((q * 14.5, 5 - d * 1.15, 3.6), (q * 18.5, 14 - d, 3), (q * 16.5, 25 - d * .9, .5), n=4)) for q in (-1, 1)]; F.line(curve((15, 42), (12, 33), (16, 22), n=3), ORC_[4], .9); [F.poly([(q * 14, 24), (q * 24, 27), (q * 23, 23.4), (q * 14, 20.4)], 'c03020') for q in (-1, 1)]


def axe(F, x, y, z=34):
    """Two blades like half moons."""
    with F.on(x, y):
        for q in (-1, 1): F.g(z, soft=.8, gloss=.3).slab(IRON, [(q * 3, 9), (q * 14, 11), (q * 26, 24), (q * 32, 0), (q * 26, -24), (q * 14, -11), (q * 3, -9)], rise=3.4, wide=6); F.g(z + 1, soft=.5, gloss=.5).slab(STEEL, [(q * 20, 17), (q * 26, 24), (q * 32.6, 10), (q * 33.4, 0), (q * 32.6, -10), (q * 26, -24), (q * 20, -17), (q * 25.4, -8), (q * 26.4, 0), (q * 25.4, 8)], rise=1.6); F.line([(q * 6, 5), (q * 17, 6)], IRON[1], .7); F.line([(q * 6, -5), (q * 17, -6)], IRON[1], .7); [F.line([(q * a, b), (q * (a - 4), b - 1.6)], '5a6a80', .6) for a, b in ((32, 6), (31, -12))]
        F.g(z + 3, soft=1, gloss=.6).ball(GOLD, 0, 0, 7, 12); gem(F, 0, 0, 3.8, RUBY, z + 6); horn(F, [(0, 10, 4), (0, 20, 2.8), (0, 32, .4)], STEEL, z + 1)


# ---- BS002 the Ogre ---------------------------------------------------------------------------------------------------------------------------
OGRE = R('24121c 4e2826 844832 b87446 e4a868 fbdca4'); OGRE_ = R('3c2024 6c3c34 a46848 d49a68 f4c890 fff0cc'); MANE = R('08080f 16142a 2a2848 48466c 7a789c b8b8d0')
def ogre(F, k):
    dn = 9 * k.w + 1.5 * k.b - 3 * k.r; T = hide(.40, 7, 12); X = 1.5 * k.j; FUR = R('1c1010 3c2218 6c4428 a0703c cca060 f0d49c')
    [leg(F, OGRE, (q * 22, 50 - dn), (q * (36 + 4 * k.w), 30 - dn * .5), (q * 32, 0), 16, 4, 3, q, tex=T) for q in (-1, 1)]
    g = F.g(8, soft=9, tex=T); g.ball(OGRE, 0, 64 - dn, 46, 34).ball(OGRE_, 0, 68 - dn, 42 + k.b, 34 + k.b, z=5).ball(OGRE, 0, 112 - dn, 52, 27); [F.g(14, soft=5).ball(OGRE_, q * 19, 108 - dn, 22, 14) for q in (-1, 1)]; F.dot(0, 58 - dn, 2.4, OGRE_[0], 1.8); F.line(curve((-24, 46 - dn), (0, 39 - dn), (24, 46 - dn), n=4), OGRE_[1], .8); [F.line([(q * 26 + i * 4, 82 - dn), (q * 24 + i * 4, 74 - dn)], OGRE_[4], .7) for q, i in ((1, 0), (1, 1), (1, 2))]
    for i, a in enumerate((-32, -19, -6, 7, 20, 33)): F.g(18 + i % 2, soft=1.4, tex=hide(1.5, 2.6, 8)).limb(FUR, (a, 42 - dn, 9), (a * 1.06, 26 - dn * .6, 8), (a * 1.1, 13 + abs(a) * .12, 1.4))
    belt(F, 0, 44 - dn, 47, 24, LEATHER, 5.4, lambda x, y: skull(F, x, y, 11, 30, horns=True))
    a = mix(k, (-78, 80), (-82, 72), (-94, 122)); b = mix(k, (-74, 47), (-86, 56), (-116, 150)); c = mix(k, (80, 88), (74, 128), (88, 122)); e = mix(k, (74, 112), (62, 162), (112, 108)); t = mix(k, 12, -30, 56)
    arm(F, OGRE, (-52, 118 - dn), (a[0], a[1] - dn), (b[0], b[1] - dn), 17, 18, T); grab(F, OGRE, b[0], b[1] - dn, 15, 28, *((200, -1, CLAW, 1.2, .6) if k.r > .5 else (6, -1, CLAW, .55, .8)))
    with F.on(e[0], e[1] - dn, -t):
        F.g(34, soft=2, tex=rock(.9, 6, 9)).limb(WOOD, (0, -26, 5), (0, 8, 5.6), (0, 40, 10), (0, 82, 14), (0, 92, 11)); [F.g(36, soft=.6, gloss=.5).limb(IRON, *((math.sin(u) * w, y - 2.4 * math.cos(u), 2.4) for u in (-1.5 + i * .5 for i in range(7)))) for y, w in ((36, 10), (60, 13), (84, 14))]
        for i, (x, y) in enumerate(((-12, 48), (12, 50), (-14, 72), (14, 74), (-8, 92), (8, 93))): horn(F, [(x * .8, y, 4), (x * 1.5, y + 3 + (i > 3) * 5, 2.6), (x * 2.1, y + 6 + (i > 3) * 9, .4)], STEEL, 35)
        [horn(F, [(x, y, 3.8), (x, y - 1, .6)], STEEL, 40) for x, y in ((0, 48), (0, 72))]
    arm(F, OGRE, (52, 118 - dn), (c[0], c[1] - dn), (e[0], e[1] - dn), 17, 26, T); fist(F, OGRE, e[0], e[1] - dn, 14.5, 42, -t, 1, CLAW)
    for (x0, y0), (x1, y1) in ((a, b), (c, e)): F.g(38, soft=.8, gloss=.4).limb(LEATHER, *((x1 + (x0 - x1) * .34 - s * (y0 - y1) * .24, y1 - dn + (y0 - y1) * .34 + s * (x0 - x1) * .24, 5.4) for s in (-1, 0, 1))); [F.g(40, soft=.3, gloss=.5).ball(STEEL, x1 + (x0 - x1) * .34 - s * (y0 - y1) * .2, y1 - dn + (y0 - y1) * .34 + s * (x0 - x1) * .2, 1.9) for s in (-1, 0, 1)]
    F.g(24, soft=.8).limb(LEATHER, (-38, 130 - dn, 3.6), (0, 96 - dn, 3.6), (36, 74 - dn, 3.6)); pauldron(F, -56, 126 - dn, 24, 34, STEEL, -1, 3, IRON); F.g(36, soft=2, tex=hide(1.5, 3, 8)).ball(FUR, 54, 128 - dn, 25, 13, a=-16)
    with F.on(X, 120 - dn + 3 * k.r, 2 * k.j + mix(k, 2, -3, -5), 1.0):
        d = 9 * k.r; z = 50; [horn(F, [(q * 18, 40, 7), (q * 36, 44, 6.4), (q * 44, 58, 4.4), (q * 36, 72, .5)], BONE, z - 3, 1) for q in (-1, 1)]; tufts(F, [(i * 3.4, 46 - abs(i) * .7, i * 6.4 + 3, 64 - abs(i) * 4 + (i % 2) * 5, i, 4) for i in range(-3, 4)], MANE, z - 4, 4.4); [F.g(z - 2, soft=1.4).slab(OGRE, [(q * 25, 30), (q * 42, 33 + 2 * k.b), (q * 38, 20), (q * 26, 15)], rise=2.6) for q in (-1, 1)]; [F.g(z, soft=.4, gloss=.6).limb(GOLD, *((q * 37 + math.sin(t) * 3.6, 18 + math.cos(t) * 3.6, 1.0) for t in (i * .7 for i in range(10)))) for q in (-1, 1)]
        g = F.g(z, soft=5, tex=hide(.34, 5, 9)); g.ball(OGRE, 0, 30, 28, 21); [g.ball(OGRE, q * 19, 18, 13, 11, z=3) for q in (-1, 1)]; F.g(z + 1, soft=4).ball(OGRE_, 0, 3 - d, 26, 13).ball(OGRE_, 0, -4 - d, 18, 9, z=3); F.g(z + 1.5, soft=3).ball(OGRE, 0, 17, 25, 9)
        [eye(F, q * 12, 28, 7.2, 4.6 + 1.2 * k.r, ('9c4008', 'f0a020', 'fff080'), q, .5, 1, brow='1a0c14') for q in (-1, 1)]; [F.g(z + 7, soft=1.6).limb(OGRE, *curve((q * 2, 32, 3.4), (q * 12, 35, 5), (q * 24, 37, 2.6), n=4)) for q in (-1, 1)]; tufts(F, [(q * 3, 34, q * 24, 41, 0, 2) for q in (-1, 1)], MANE, z + 11, 2.4)
        maw(F, 0, 8 - d * .55, 20, 6 + 18 * k.r + 2 * k.w, 6, 6, 4.4 + 2 * k.r, smile=-2.4, skip=(('u', 2),)); n = F.g(z + 9, soft=3); n.limb(OGRE, (0, 31, 3.4), (0, 24, 5)).ball(OGRE, 0, 19, 8, 6).ball(OGRE, -7, 18, 4, 3.6).ball(OGRE, 7, 18, 4, 3.6); [F.dot(q * 4.4, 15.6, 1.7, '1a0c14', 1.2) for q in (-1, 1)]; [F.g(z + 12, soft=.5, gloss=.3).limb(BONE, *curve((q * 16, 3 - d * 1.15, 4), (q * 20, 13 - d, 3.2), (q * 17, 24 - d * .9, .5), n=4)) for q in (-1, 1)]; F.g(z + 2, soft=1, tex=strands(.9, 3, 14)).limb(MANE, (0, -10 - d, 6), (1, -20 - d, 4.4), (0, -30 - d, .5))


# ---- 3 and 8 the great wolves -----------------------------------------------------------------------------------------------------------------
WOLF = R('141a34 2c3a62 566c98 8ca4c4 c8d8e8 ffffff'); WOLF_ = R('3a4468 6c7c9c a4b4cc d4dfe8 f6faff ffffff'); FELL = R('0e0820 241444 46286e 6e44a0 a070d0 dcb0f8'); FELL_ = R('1c0c30 3c1c58 683484 9854b0 cc88dc f8c8ff')
def coat(F, ramp, cx, cy, rx, ry, z, rows, L, way, r=4.0, amp=.8, cut=1.0):
    """Locks of fur in rows on a round body; way(u, v) is where a lock points, in degrees from straight down, to the right."""
    n = 0
    for j in range(rows):
        v = 1 - 2 * (j + .5) / rows; w = math.sqrt(max(0, 1 - v * v)); m = max(2, round(w * rx * 2 / (r * 1.75)))
        for i in range(m):
            u = ((i + .5 * (j % 2) + .25) / m * 2 - 1) * w * cut; x, y = cx + u * rx, cy + v * ry; a = math.radians(way(u, v) + F.d.uniform(-9, 9)); l = L * F.d.uniform(.8, 1.2); X, Y = x + math.sin(a) * l, y - math.cos(a) * l; n += 1; F.g(z + (rows - j) * .0 + j * .45 + (1 - u * u) * 5 + (i % 2) * .4, soft=.6, flat=.8).limb(ramp, (x, y, r), (x + math.sin(a) * l * .5 + 1, y - math.cos(a) * l * .5, r * .86), (X, Y, .4))


def ruff(F, C, dn):
    """Single locks along the back, the ribs and the belly; the coat between them lies smooth."""
    for i, (x, y, a, L, w) in enumerate([(22 + j * 13, 126 - j * 2.4 - (j > 4) * (j - 4) * 5, 82 + j * 4, 21, 5.4) for j in range(7)] + [(30, 108, 72, 19, 4.8), (52, 112, 74, 18, 4.6), (74, 104, 72, 18, 4.6), (40, 94, 66, 18, 4.6), (64, 93, 64, 17, 4.4), (84, 88, 60, 17, 4.4), (28, 82, 56, 16, 4.4), (50, 79, 52, 16, 4.2)] + [(20 + j * 12, 70 + j * .8, 30, 15, 4.8) for j in range(6)]):
        t = math.radians(a); s_, c = math.sin(t), math.cos(t); z = 4 if i < 7 else 34 if i < 15 else 12
        for q in (0, 1): F.g(z + i * .2 + q * .1, soft=.8, flat=.6).limb(C, (x + q * 5, y - q * 4 - dn, w), (x + q * 5 + s_ * L * .5, y - q * 4 - dn - c * L * .5 + 1.4, w * .8), (x + q * 5 + s_ * L, y - q * 4 - dn - c * L, .4))


def wolf(F, k, C, C_, iris, cursed=False):
    dn = 13 * k.w + 1.6 * k.b - 4 * k.r; T = strands(.5, 3, 18); X = 1.4 * k.j; fore = -6 * k.w + 4 * k.r
    # tail and hindquarters, away from us to the right
    tail = curve((100, 96 - dn * .6), (128, 98 + 6 * k.b - dn), (148, 118 + 9 * k.b + 6 * k.r), (152, 150 + 9 * k.b + 8 * k.r), n=6); m = len(tail) - 1; F.g(-9, soft=3).limb(C, *((x, y, 5 + 10 * math.sin(math.pi * min(1, i / m * .9))) for i, (x, y) in enumerate(tail)))
    for i in range(2, m + 1):
        (x0, y0), (x, y) = tail[i - 1], tail[i]; e = math.hypot(x - x0, y - y0) or 1; u, v = (x - x0) / e, (y - y0) / e; w = 9 * math.sin(math.pi * min(1, i / m * .9)) + 2
        for q in (1, -1, 0): F.g(-8.6 - i * .12 + (q == 0) * 2.4, soft=.6).limb(C_ if i > m * .74 else C, (x - v * w * q * .6, y + u * w * q * .6, 5), (x - v * w * q + u * 9, y + u * w * q + v * 9, 4), (x - v * w * q * 1.2 + u * 21, y + u * w * q * 1.2 + v * 21, .4))
    for q, x, z in ((1, 100, -6), (0, 74, 0)): F.g(z, soft=5, tex=T).ball(C, x - 6, 74 - dn * .7, 25, 31).limb(C, (x - 2, 58 - dn * .7, 17), (x + 10, 34, 9.4), (x + 2, 10, 7)); F.g(z + 3, soft=2.4).ball(C, x - 3, 6, 11, 6.4); [F.g(z + 12 + i * .3, soft=.8).ball(C_, x - 10 + i * 6, 4.6, 4, 4) for i in range(3)]; [F.g(z + 14 + i * .3, soft=.3, gloss=.4).limb(CLAW, (x - 12 + i * 6, 4, 2), (x - 14.4 + i * 6, .4, .5)) for i in range(3)]; [F.g(z + 8 + i * .4, soft=.6).limb(C, (x - 18 + i * 9, 76 - dn * .7 - i % 2 * 6, 4.6), (x - 14 + i * 9, 62 - dn * .7, 4), (x - 8 + i * 9, 50 - dn * .7 - i % 2 * 5, .4)) for i in range(4)]
    F.g(2, soft=8, tex=T).ball(C, 44, 94 - dn, 56, 33 + k.b).ball(C_, 40, 74 - dn, 44, 17); ruff(F, C, dn)
    if cursed: [horn(F, [(x, y - dn, 5), (x + 6, y + 14 - dn, 3.6), (x + 16, y + 26 - dn, .5)], OLD, 16) for x, y in ((20, 126), (42, 127), (64, 123), (86, 114))]; [F.line(q, 'ff5090', .9) for q in ([(30, 108 - dn), (44, 98 - dn), (40, 88 - dn), (56, 80 - dn)], [(66, 104 - dn), (74, 92 - dn), (88, 86 - dn)])]
    # forelegs, chest and mane
    for x, z, f in ((14, 8, 0), (-40, 14, 1)):
        y0 = 8 * k.r * f; F.g(z, soft=5, tex=T).limb(C, (x + 4, 92 - dn, 19), (x + 2 + 5 * k.w, 56 - dn * .5, 13), (x - 1, 32, 9), (x, 11 + y0, 8.4)); F.g(z + 4, soft=2.4).ball(C, x - 2, 7 + y0, 13.4, 7.4); [F.g(z + 15 + i * .3, soft=.8).ball(C_, x - 11.4 + i * 6.4, 5.4 + y0, 4.6, 4.6) for i in range(4)]; [F.g(z + 18 + i * .3, soft=.3, gloss=.4).limb(CLAW, (x - 12.6 + i * 6.4, 4.4 + y0, 2.3), (x - 15 + i * 6.4, y0 - .4, .5)) for i in range(4)]; [F.g(z + 12 + i * .3, soft=.6).limb(C, (x - 10 + i * 7, 66 - dn * .6 - i % 2 * 5, 4.6), (x - 9 + i * 7, 52 - dn * .5, 4), (x - 6 + i * 6, 38 - i % 2 * 6, .4)) for i in range(4)]
    F.g(16, soft=7, tex=T).ball(C, -16, 104 - dn, 45 + k.b, 37 + k.b); coat(F, C, -16, 112 - dn, 50, 36, 22, 6, 23, lambda u, v: u * 52 + 4, 5.4); coat(F, C_, -20, 90 - dn, 27, 25, 38, 5, 22, lambda u, v: u * 30, 5.0)
    if cursed: [F.g(60, soft=.4, gloss=.5).ball(IRON, -20 + math.sin(t) * 40, 104 - dn - 14 * math.cos(t), 4.6, 3.2, a=t * 50) for t in (-1.2 + i * .2 for i in range(13))]; gem(F, -20, 86 - dn, 6, RUBY, 66)
    # the head, low and towards us
    with F.on(-34 + X + fore, 132 - dn * 1.1 + 6 * k.r, 2 * k.j + mix(k, 3, 7, -4), 1.12):
        z = 62; o = k.r; d = 10 * o; [F.g(z - 5 + i * .2, soft=.6).limb(C, (q * 14, 14 - i * 5, 6), (q * (25 + i * 1.5), 10 - i * 6, 5.6), (q * (39 - i * 1.4), 4 - i * 9 + (i % 2) * 4, .4)) for q in (-1, 1) for i in range(5)]
        for q in (-1, 1): e = 3 * k.b - 12 * k.w - 8 * o; F.g(z - 2, soft=1.2, flat=.7).slab(C, [(q * 8, 26), (q * 13, 40), (q * (23 + e * -.4), 54 + e * .5), (q * 26, 36), (q * 23, 20)], rise=3); F.g(z - 1, soft=1, flat=.6).slab(INNER if not cursed else FELL_, [(q * 13, 28), (q * 16, 39), (q * (21.6 + e * -.4), 47 + e * .5), (q * 22.6, 35), (q * 20, 24)], rise=-1)
        g = F.g(z, soft=5, tex=strands(.4, 3, 16)); g.ball(C, 0, 17, 24, 17).ball(C, 0, 26, 17, 11); [g.ball(C, q * 14, 8, 11, 10, z=2) for q in (-1, 1)]; [F.g(z + 10 + i * .2, soft=.6).limb(C, (i * 4, 27, 3.4), (i * 6, 33, 3), (i * 8.6, 42 - abs(i) * 2, .4)) for i in (-2, 2, -1, 1, 0)]
        F.g(z + 1, soft=3).ball(C_, 0, -17 - d, 12, 6.4).ball(C_, 0, -11 - d, 13.4, 8); tufts(F, [(i * 3, -20 - d, i * 4.4, -32 - d + abs(i) * 3, 0, 0) for i in (-2, 2, -1, 1, 0)], C_, z + .4, 3.6)                       # lower jaw and its beard
        maw(F, 0, -11 - d * .55, 14, 8 + 17 * o + 3 * k.w, 6, 6, 4.6 + 2.6 * o, smile=3.4, cols=('16040e', '4a0c20', 'c04858', 'f08a88')); m = F.g(z + 9, soft=5, flat=.95); m.limb(C, (0, 24, 8.6), (0, 10, 10), (0, 0, 11)).ball(C_, 0, -2, 14.6, 10).ball(C_, -8, -5.4, 8.6, 6.6, z=2).ball(C_, 8, -5.4, 8.6, 6.6, z=2); F.g(z + 27, soft=1, gloss=.5).ball(BLACK, 0, 3.4, 7.4, 5.2); F.dot(-2, 5.4, 1.6, 'b8c4e0', .9); [F.dot(q * 3.6, 2.4, 1.3, '08080f', 1.0) for q in (-1, 1)]; F.line([(0, -1.8), (0, -8)], C[0], .9); [F.dot(q * a, b, .7, C[1]) for q in (-1, 1) for a, b in ((8, -3), (11, -4.6), (9.4, -7))]; [F.line([(q * 3, 10 + i * 3.4), (q * 8, 12.6 + i * 3.4)], C[1], .7) for q in (-1, 1) for i in range(3)]
        [fang(F, q * 10, -11 + (1 - o) * 1.4, q * 9.4, -22 - 3.4 * o, 2.8) for q in (-1, 1)]; [F.g(z + 15, soft=1.2).limb(C, *curve((q * 4, 19.6, 3), (q * 12, 25, 4.6), (q * 23, 31 + o, 1.6), n=4)) for q in (-1, 1)]; [eye(F, q * 12.4, 18.2, 5.8, 3.0 + .8 * o, iris, q, .78, 1, brow=C[0], white=('c8f4ff', 'ffb0a0')[cursed]) for q in (-1, 1)]
        if cursed:
            for q in (-1, 1): s = curve((q * 10, 34, 5), (q * 22, 52, 4.4), (q * 38, 62, 3.8), (q * 44, 84, .6), n=5); F.g(z - 3, soft=1, tex=folds(.7, 80, 2.6)).limb(BONE, *s); [F.g(z - 2.6, soft=1).limb(BONE, *curve((*s[i][:2], 3.2), (s[i][0] + q * a * .5, s[i][1] + b * .6, 2.4), (s[i][0] + q * a, s[i][1] + b, .4), n=3)) for i, a, b in ((4, -5, 19), (8, 17, 8), (11, -8, 20))]
            F.poly([(0, 34), (-3, 28), (0, 21), (3, 28)], 'ff5090'); F.poly([(0, 32), (-1.4, 28), (0, 23.4), (1.4, 28)], 'ffc0d8')


# ---- 4 the Skeleton Lord and 9 the Phantom Knight ------------------------------------------------------------------------------------------------
BONES = R('2a2030 5c4c50 988868 ccb888 ece0b4 fffbe0')
def shin(F, a, b, r, z, ramp=BONES): F.g(z, soft=1.6).limb(ramp, (*a, r), ((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, r * .72), (*b, r)); [F.g(z + .5, soft=1.6).ball(ramp, x + q * r * .6, y, r * .9) for x, y in (a, b) for q in (-1, 1)]


def blade(F, L, w, z, ramp=STEEL, glow=None, guard=GOLD, stone=EMERALD):
    """A sword with its hilt at 0,0, pointing up."""
    F.g(z, soft=.4, lit=.25).slab(ramp, [(-w, 10), (0, 10), (0, L), (-w, L - w * 1.8)], rise=1.0); F.g(z, soft=.4, gain=.66).slab(ramp, [(0, 10), (w, 10), (w, L - w * 1.8), (0, L)], rise=1.0)
    if glow: F.poly([(-w * .22, 14), (w * .22, 14), (w * .22, L - w * 3), (0, L - w * 2), (-w * .22, L - w * 3)], glow[1]); [F.line([(0, y), (w * .5 * (-1) ** i, y + 3), (0, y + 6)], glow[2], .7) for i, y in enumerate(range(18, int(L - w * 4), 11))]
    F.g(z + 1, soft=.6).limb(LEATHER, (0, -14, 2.6), (0, 8, 2.6)); [F.line([(-2.4, y), (2.4, y + 1.6)], LEATHER[1], .7) for y in range(-10, 6, 3)]; h = F.g(z + 3, soft=1, gloss=.4); h.limb(guard, *curve((-w * 2.9, 14, 1.6), (-w * 1.4, 9, 3), (0, 9, 3.8), (w * 1.4, 9, 3), (w * 2.9, 14, 1.6), n=3)); F.g(z + 3, soft=.5, gloss=.4).ball(guard, 0, -16, 4.2); gem(F, 0, 9.4, 3.2, stone, z + 7); gem(F, 0, -16, 2.2, stone, z + 7)


def plated_leg(F, hip, knee, heel, r, z, ramp, trim, way=1, bone=None):
    if bone: shin(F, hip, knee, r * .52, z, bone); shin(F, knee, (heel[0], heel[1] + 8), r * .46, z, bone)
    else: F.g(z, soft=1.4, gloss=.35).limb(ramp, (*hip, r * 1.16), (*knee, r * .84))
    F.g(z + 3, soft=1.2, gloss=.35).limb(ramp, (knee[0] + (heel[0] - knee[0]) * .14, knee[1] + (heel[1] - knee[1]) * .14, r * .92), (knee[0] + (heel[0] - knee[0]) * .4, knee[1] + (heel[1] - knee[1]) * .4, r * 1.0), (heel[0], heel[1] + r * .8, r * .70)); F.line([(knee[0] + (heel[0] - knee[0]) * .25, knee[1] + (heel[1] - knee[1]) * .25), (heel[0], heel[1] + r * .9)], ramp[4], .8); F.g(z + 6, soft=1, gloss=.4).ball(ramp, *knee, r * .94, r * .90); horn(F, [(knee[0], knee[1] + 2, r * .36), (knee[0] + way * r * .7, knee[1] + r * .8, .4)], trim, z + 12); F.g(z + 7 + r * .5, soft=.4, gloss=.4).limb(trim, *((knee[0] + math.sin(t) * r * .9, knee[1] - math.cos(t) * r * .8, 1.1) for t in (-1.4 + i * .4 for i in range(8))))
    g = F.g(z + 5, soft=1.4, gloss=.35); g.ball(ramp, heel[0] + way * r * .3, heel[1] + r * .44, r * 1.24, r * .60).limb(ramp, (heel[0] + way * r * .8, heel[1] + r * .4, r * .5), (heel[0] + way * r * 2.0, heel[1] + r * .22, r * .12)); F.g(z + 14, soft=.4, gloss=.4).limb(trim, (heel[0] - r * .7, heel[1] + r * .95, 1.1), (heel[0] + way * r * .2, heel[1] + r * .74, 1.1), (heel[0] + r * .75, heel[1] + r * .95, 1.1))


def plated_arm(F, S, E, G, r, z, ramp, trim, bone=None):
    if bone: shin(F, S, E, r * .5, z, bone); shin(F, E, G, r * .44, z, bone)
    else: F.g(z, soft=1.4, gloss=.35).limb(ramp, (*S, r * 1.1), (*E, r * .82))
    at = lambda t: (E[0] + (G[0] - E[0]) * t, E[1] + (G[1] - E[1]) * t); F.g(z + 4, soft=1.2, gloss=.35).limb(ramp, (*at(.12), r * 1.08), (*at(.5), r * .92), (*at(.96), r * .74)); L = math.hypot(G[0] - E[0], G[1] - E[1]) or 1; u, v = -(G[1] - E[1]) / L, (G[0] - E[0]) / L
    for t, w in ((.14, 1.08), (.92, .80)): x, y = at(t); F.g(z + 6 + r * .6, soft=.4, gloss=.4).limb(trim, *((x + u * r * w * q, y + v * r * w * q, 1.4) for q in (-1, 0, 1)))
    F.g(z + 5, soft=1, gloss=.4).ball(ramp, *E, r * .92); x, y = E; s = 1 if x >= 0 else -1; horn(F, [(x, y, r * .4), (x + s * r * 1.5, y + r * .3, .4)], trim, z + 3)


def skeleton_lord(F, k):
    dn = 7 * k.w + 1.4 * k.b - 3 * k.r; X = 1.4 * k.j; G_ = ('083c28', '38f098', 'd0ffe0')
    cloak(F, (-40, 126 - dn), (40, 126 - dn), 4, -10, RED, 10, 1.7 + .2 * k.r, k.r * 1.4 + .3 * k.b, None, 14, .8)
    [plated_leg(F, (q * 13, 66 - dn), (q * (22 + 5 * k.w), 40 - dn * .5), (q * 22, 0), 10.5, 4, BLACK, GOLD, q, BONES) for q in (-1, 1)]
    F.g(8, soft=2).ball(BONES, 0, 68 - dn, 17, 9).ball(BONES, -11, 72 - dn, 8, 8).ball(BONES, 11, 72 - dn, 8, 8); [F.g(9 + i * .1, soft=1).ball(BONES, 0, 76 + i * 6 - dn, 6 - i * .2, 3.4) for i in range(5)]
    for i in range(4): y = 116 - i * 8 - dn; w = 27 - i * 3.4 + k.b; [F.g(10 + (3 - i) * .4, soft=1).limb(BONES, *curve((q * 3, y + 3, 2.4), (q * w * .8, y + 3, 2.9), (q * w, y - 5, 2.8), (q * w * .42, y - 12, 1.8), n=4)) for q in (-1, 1)]
    F.behind.append(lambda d: None); [F.dot(0, 98 - dn, r, c, r * 1.1) for r, c in ((7.6, '0c5a3c'), (5.6, '20b070'), (3.4, '90ffc8'))]                       # the light where a heart was
    g = F.g(20, soft=2, gloss=.35); g.slab(BLACK, [(-31, 131 - dn), (31, 131 - dn), (35, 116 - dn), (22, 109 - dn), (0, 103 - dn), (-22, 109 - dn), (-35, 116 - dn)], rise=5, wide=16); F.g(26, soft=.4, gloss=.4).limb(GOLD, (-35, 116 - dn, 1.6), (-22, 109 - dn, 1.6), (0, 103 - dn, 1.6), (22, 109 - dn, 1.6), (35, 116 - dn, 1.6)); F.line([(-26, 124 - dn), (0, 117 - dn), (26, 124 - dn)], BLACK[4], .8); F.g(27, soft=.5, gloss=.4).ball(GOLD, 0, 114 - dn, 7.4); gem(F, 0, 114 - dn, 5, EMERALD, 34)
    for i, a in enumerate((-22, -8, 8, 22)): F.g(16 + (i in (1, 2)), soft=1, gloss=.35).slab(BLACK, [(a - 9, 68 - dn), (a + 9, 68 - dn), (a * 1.15 + 9, 46 - dn), (a * 1.2, 38 - dn), (a * 1.15 - 9, 46 - dn)], rise=2.4); F.g(20, soft=.4, gloss=.4).limb(GOLD, (a * 1.15 - 9, 46 - dn, 1.1), (a * 1.2, 38.6 - dn, 1.1), (a * 1.15 + 9, 46 - dn, 1.1))
    F.g(18, soft=1, tex=folds(.8, 90, 5)).slab(RED, [(-7, 66 - dn), (7, 66 - dn), (9, 24 - dn * .5), (3, 30 - dn * .5), (-2, 20 - dn * .5), (-8, 28 - dn * .5)], rise=1.4); belt(F, 0, 72 - dn, 29, 24, LEATHER, 3.6, lambda x, y: skull(F, x, y, 7.6, 30, eyes='40f0a0'))
    a = mix(k, (-62, 100), (-66, 94), (-78, 132)); b = mix(k, (-58, 66), (-70, 66), (-98, 160)); c = mix(k, (64, 102), (60, 134), (72, 132)); e = mix(k, (66, 84), (56, 164), (92, 158)); t = mix(k, 7, -30, 26)
    plated_arm(F, (-40, 122 - dn), (a[0], a[1] - dn), (b[0], b[1] - dn), 10, 16, BLACK, GOLD, BONES); grab(F, BONES, b[0], b[1] - dn, 9, 26, *((196, -1, None, 1.25, .5) if k.r > .5 else (4, -1, None, .8, .9)))
    with F.on(e[0], e[1] - dn, -t): blade(F, 122, 8.2, 26, STEEL, G_)
    plated_arm(F, (40, 122 - dn), (c[0], c[1] - dn), (e[0], e[1] - dn), 10, 30, BLACK, GOLD, BONES); fist(F, BONES, e[0], e[1] - dn, 8.8, 40, -t)
    [pauldron(F, q * 45, 128 - dn, 19, 36, BLACK, q, 3) for q in (-1, 1)]
    with F.on(X, 134 - dn + 3 * k.r, 2 * k.j + mix(k, 2, -3, -3), 1.06):
        z = 50; d = 9 * k.r; [horn(F, [(q * 17, 42, 6.4), (q * 36, 48, 6), (q * 45, 66, 4.2), (q * 34, 84, .5)], BONE, z - 4, 1) for q in (-1, 1)]; F.g(z - 6, soft=2, gloss=.35).ball(BLACK, 0, 30, 28, 26); [F.g(z + 5, soft=1.2, gloss=.35).slab(BLACK, [(q * 17, 44), (q * 27, 38), (q * 27, 8), (q * 21, -2), (q * 17, 8)], rise=2.6) for q in (-1, 1)]; [F.g(z + 7, soft=.4, gloss=.4).limb(GOLD, (q * 17, 40, 1.2), (q * 17, 9, 1.2), (q * 21, -1, 1.2)) for q in (-1, 1)]
        F.g(z + 1, soft=2).ball(BONES, 0, -3 - d, 12.4, 6.4).ball(BONES, -8, 1 - d * .7, 5, 6).ball(BONES, 8, 1 - d * .7, 5, 6); F.poly([(-11, 3), (11, 3), (9, -2 - d), (-9, -2 - d)], '140a14'); g = F.g(z + 2, soft=3.4); g.ball(BONES, 0, 28, 20.6, 18).ball(BONES, 0, 12, 13, 9); [F.g(z + 3, soft=2).ball(BONES, q * 12, 14, 6.4, 4.6) for q in (-1, 1)]; [F.g(z + 12, soft=1.2).limb(BONES, *curve((q * 2, 25.6, 1.6), (q * 9, 28.6, 2.6), (q * 17, 31, 1.4), n=3)) for q in (-1, 1)]
        for q in (-1, 1): F.poly([(q * 3, 22.6), (q * 8, 27), (q * 15.4, 27.6), (q * 15.4, 19), (q * 10, 15.6), (q * 4, 17.4)], '140a14'); F.dot(q * 9.2, 21.4, 4.2, G_[0]); F.dot(q * 9.2, 21.4, 2.8, G_[1]); F.dot(q * 9.2, 21.6, 1.4, G_[2])
        F.poly([(0, 17.4), (-3, 10.4), (-.6, 12), (.6, 12), (3, 10.4)], '140a14'); [fang(F, -8.8 + i * 2.5, 6.6, -8.8 + i * 2.5, 2.2, 1.2, ('6e5a48', 'f0e4bc', 'fffbe4')) for i in range(8)]; [fang(F, -7.6 + i * 2.5, -1.6 - d, -7.6 + i * 2.5, 2.4 - d, 1.2, ('6e5a48', 'e4d4a8', 'fff6d8')) for i in range(7)]; F.line([(-13, 40), (-9, 34), (-11, 30)], '5c4c50', .7); crown(F, 0, 43, 23, 21, z + 16, stones=(EMERALD, RUBY))


GHOST = ('2a1470', '6a4cf0', 'a898ff', 'f0ecff'); VIOLET = R('100828 28145c 4c2c98 7c54d0 b490f0 ecdcff'); SHADE_ = R('0a0c1c 1c223c 38446a 62749c 9cb0d0 e4f0ff')
def phantom_knight(F, k):
    dn = 7 * k.w + 1.6 * k.b - 3 * k.r; X = 1.4 * k.j; bob = 2 * k.b
    cloak(F, (-40, 122 - dn), (40, 122 - dn), 0, -10, VIOLET, 10, 1.6 + .22 * k.r, k.r * 1.6 + .4 * k.b, None, 22, .85); [flame(F, x, -1 + b, w, h + 6 * k.b, GHOST, .1 * q, True, i) for i, (x, b, w, h, q) in enumerate(((-52, 0, 30, 34, -1), (-22, -2, 26, 26, 1), (12, -2, 26, 24, -1), (48, 0, 30, 36, 1)))]
    [plated_leg(F, (q * 14, 64 - dn), (q * (24 + 5 * k.w), 38 - dn * .5), (q * 24, 0), 12, 4, SHADE_, GOLD, q) for q in (-1, 1)]
    F.g(8, soft=3, gloss=.3).ball(SHADE_, 0, 80 - dn, 24, 22).ball(BLACK, 0, 66 - dn, 24, 12); [F.line([(-20 + i, 86 - i * 7 - dn), (0, 82 - i * 7 - dn), (20 - i, 86 - i * 7 - dn)], SHADE_[0], .9) for i in range(4)]
    F.g(18, soft=2, gloss=.3).slab(SHADE_, [(-34, 128 - dn), (34, 128 - dn), (39, 110 - dn), (29, 94 - dn), (0, 86 - dn), (-29, 94 - dn), (-39, 110 - dn)], rise=9, wide=20, belly=3); F.g(24, soft=1, gloss=.4).slab(SHADE_, [(-3, 128 - dn), (3, 128 - dn), (4, 100 - dn), (0, 88 - dn), (-4, 100 - dn)], rise=3); F.g(36, soft=.4, gloss=.4).limb(GOLD, (-39, 110 - dn, 1.7), (-29, 94 - dn, 1.7), (0, 86 - dn, 1.8), (29, 94 - dn, 1.7), (39, 110 - dn, 1.7)); [F.line([(q * 8, 122 - dn - i * 9), (q * (30 - i * 2), 118 - dn - i * 8)], SHADE_[1], .8) for q in (-1, 1) for i in range(3)]; F.g(37, soft=.5, gloss=.4).ball(GOLD, 0, 110 - dn, 8.4)
    gem(F, 0, 110 - dn, 6, AMETHYST, 40)
    for i, a in enumerate((-24, -8, 8, 24)): F.g(18 + (i in (1, 2)), soft=1, gloss=.4).slab(SHADE_, [(a - 9, 66 - dn), (a + 9, 66 - dn), (a * 1.15 + 10, 42 - dn), (a * 1.2, 34 - dn), (a * 1.15 - 10, 42 - dn)], rise=2.6); F.g(22, soft=.4, gloss=.4).limb(GOLD, (a * 1.15 - 10, 42 - dn, 1.2), (a * 1.2, 34.6 - dn, 1.2), (a * 1.15 + 10, 42 - dn, 1.2))
    belt(F, 0, 70 - dn, 30, 26, BLACK, 3.8, lambda x, y: (F.g(29, soft=.5, gloss=.4).ball(GOLD, x, y, 7.6, 6.6), gem(F, x, y, 4.4, AMETHYST, 34)))
    a = mix(k, (-66, 92), (-70, 92), (-82, 126)); b = mix(k, (-52, 72), (-56, 82), (-104, 142)); c = mix(k, (66, 98), (62, 132), (76, 130)); e = mix(k, (70, 78), (58, 162), (96, 150)); t = mix(k, 8, -32, 30)
    plated_arm(F, (-42, 120 - dn), (a[0], a[1] - dn), (b[0], b[1] - dn), 12, 16, SHADE_, GOLD); fist(F, BLACK, b[0], b[1] - dn, 10, 26, 0, -1)
    with F.on(b[0] - 6, b[1] - dn - 4, mix(k, 4, 8, 22)):                                                                                                          # the shield
        out = [(-27, 30), (0, 37), (27, 30), (27, 0), (18, -24), (0, -42), (-18, -24), (-27, 0)]; F.g(42, soft=1, gloss=.4).slab(GOLD, out, rise=3); F.g(44, soft=1.6, gloss=.45).slab(SHADE_, [(x * .85, y * .85 - .4) for x, y in out], rise=4, wide=12); F.g(48, soft=1, lit=.1).slab(VIOLET, [(0, 31), (22, 25), (22, 0), (15, -20), (0, -34)], rise=2); F.g(52, soft=.5, gloss=.4).limb(GOLD, (0, 31, 1.5), (0, -34, 1.5)); F.g(52, soft=.5, gloss=.4).limb(GOLD, (-22, 4, 1.5), (22, 4, 1.5)); skull(F, 0, 4, 10.5, 56, ramp=SHADE_, eyes='a898ff'); [F.g(50, soft=.3, gloss=.4).ball(GOLD, x * .92, y * .92, 1.9) for x, y in out]
    with F.on(e[0], e[1] - dn, -t): blade(F, 118, 8, 28, STEEL, GHOST, GOLD, AMETHYST)
    plated_arm(F, (42, 120 - dn), (c[0], c[1] - dn), (e[0], e[1] - dn), 12, 30, SHADE_, GOLD); fist(F, BLACK, e[0], e[1] - dn, 10, 42, -t); [pauldron(F, q * 46, 126 - dn, 20, 36 if q > 0 else 30, SHADE_, q, 2, GOLD, SHADE_) for q in (-1, 1)]
    with F.on(X, 130 - dn + bob * .5 + 3 * k.r, 2 * k.j + mix(k, 2, -3, -3), 1.08):
        z = 54; s = curve((0, 52, 6), (-10, 70, 8), (-34, 76 + 3 * k.b, 8.4), (-56, 60 + 5 * k.b + 6 * k.r, 6), (-64, 38 + 6 * k.b + 10 * k.r, .6), n=6); F.g(z - 6, soft=2, tex=strands(.8, 3, 22)).limb(VIOLET, *s); [F.g(z - 5 + i * .1, soft=.6).limb(VIOLET, (x, y, 5), (x - 7, y - 7, 4), (x - 9 - (i % 3) * 4, y - 17 - (i % 2) * 5, .4)) for i, (x, y, _) in enumerate(s[3:-4])]
        F.g(z, soft=3, gloss=.45).ball(SHADE_, 0, 28, 24, 25).ball(SHADE_, 0, 12, 19, 14); F.g(z + 2, soft=1, gloss=.4).limb(GOLD, (0, 54, 2.6), (0, 38, 2.4)); F.g(z + 12, soft=1.4, gloss=.45).slab(SHADE_, [(-21, 22), (0, 14), (21, 22), (15, 0), (0, -9), (-15, 0)], rise=5, wide=10); F.poly([(-20, 31), (-3, 25.6), (-3, 20), (-20, 24)], '08041c'); F.poly([(20, 31), (3, 25.6), (3, 20), (20, 24)], '08041c')
        for q in (-1, 1): F.poly([(q * 17.4, 29 + k.r), (q * 5, 24.8), (q * 6, 21.8), (q * 17, 25)], GHOST[1]); F.poly([(q * 15, 28), (q * 7, 24.6), (q * 8, 22.8), (q * 15, 25.6)], GHOST[2]); F.dot(q * 10.6, 25.2, 1.5, GHOST[3]); k.r > .4 and flame(F, q * 19, 27, 9, 19, GHOST, .3 * q)
        F.g(z + 22, soft=.5, gloss=.4).limb(GOLD, *curve((-22, 33, 1.8), (-8, 30, 2), (0, 27, 2.2), (8, 30, 2), (22, 33, 1.8), n=3)); F.g(z + 21, soft=.5, gloss=.4).limb(GOLD, (0, 26, 1.9), (0, -8, 1.6)); [F.line([(q * (5 + i * 3.4), 13 - i * 1.4), (q * (4.4 + i * 3), 3 + i * .6)], '08041c', 1.0) for q in (-1, 1) for i in range(3)]; [horn(F, [(q * 22, 36, 4), (q * 32, 42, 3), (q * 38, 56, .4)], GOLD, z - 1) for q in (-1, 1)]


# ---- 7 the Lich -----------------------------------------------------------------------------------------------------------------------------------
NIGHT_ = R('0a0c22 161e48 28387c 4258ac 7490d4 bcd8ff')
def lich(F, k):
    up = 7 + 4 * k.b - 5 * k.w + 6 * k.r; X = 1.3 * k.j; L = ('0a5a3c', '28d088', '9cffc4', 'f0fff4'); spread = 6 * k.b + 16 * k.r
    [flame(F, x, -3, 26, h + 8 * k.b + 14 * k.r, L, q * .1, True, i) for i, (x, h, q) in enumerate(((-58, 34, -1), (-30, 26, 1), (0, 22, -1), (30, 26, 1), (58, 34, -1)))]
    cloak(F, (-36, 128 + up), (36, 128 + up), 2 + up, -8, NIGHT_, 11, 1.75 + spread * .012, .3 * k.b + k.r, None, 20, .8)
    F.g(6, soft=5, tex=folds(.8, 86, 11, 60)).slab(ROYAL, [(-24, 128 + up), (24, 128 + up), (28, 84 + up), (42, 14 + up), (30, 22 + up), (20, 8 + up), (8, 18 + up), (-4, 6 + up), (-16, 18 + up), (-28, 9 + up), (-42, 16 + up), (-28, 84 + up)], rise=6, wide=16)
    for q in (-1, 1): F.g(12, soft=3, tex=folds(.9, 88 - q * 6, 9, 60)).slab(NIGHT_, [(q * 8, 126 + up), (q * 38, 126 + up), (q * 38, 84 + up), (q * 58, 10 + up), (q * 44, 18 + up), (q * 34, 5 + up), (q * 20, 16 + up), (q * 13, 80 + up)], rise=6, wide=12); F.g(18, soft=.5, gloss=.3).limb(GOLD, (q * 9, 126 + up, 1.8), (q * 13, 80 + up, 1.8), (q * 20, 17 + up, 1.8)); [F.line([(q * (18 + i * 2.6), 100 - i * 20 + up), (q * (22 + i * 3), 104 - i * 20 + up), (q * (26 + i * 3.4), 100 - i * 20 + up)], 'd8a030', .8) for i in range(4)]
    F.g(20, soft=1, tex=folds(.5, 90, 6)).slab(RED, [(-9, 104 + up), (9, 104 + up), (11, 26 + up), (0, 17 + up), (-11, 26 + up)], rise=1.6); [F.g(23, soft=.4, gloss=.3).limb(GOLD, *q) for q in ([(-10, 104 + up, 1.3), (-11.6, 26 + up, 1.3), (0, 17 + up, 1.3), (11.6, 26 + up, 1.3), (10, 104 + up, 1.3)],)]; [gem(F, 0, y + up, 4.2 - i * .5, EMERALD, 26) for i, y in enumerate((92, 74, 57, 41))]; belt(F, 0, 86 + up, 27, 26, GOLD, 2.8, lambda x, y: skull(F, x, y, 7.4, 32, eyes='60ffb0'))
    a = mix(k, (-62, 96), (-64, 92), (-76, 122)); b = mix(k, (-76, 92), (-82, 100), (-104, 138)); c = mix(k, (60, 100), (56, 112), (72, 122)); e = mix(k, (76, 104), (60, 136), (98, 136)); t = mix(k, 3, -8, 16)
    for q, (S, E, G) in ((-1, ((-32, 120), a, b)), (1, ((32, 120), c, e))):
        z = 26 if q < 0 else 30; F.g(z, soft=4, tex=folds(.8, 60 * q + 90, 7)).limb(NIGHT_, (S[0], S[1] + up, 14), (E[0], E[1] + up, 14), (E[0] + (G[0] - E[0]) * .6, E[1] + (G[1] - E[1]) * .6 + up - 4, 16)); x, y = E[0] + (G[0] - E[0]) * .72, E[1] + (G[1] - E[1]) * .72 + up; F.g(z + 1, soft=2).limb(NIGHT_, (x, y - 6, 12), (x - q * 6, y - 26, 6), (x - q * 8, y - 40, .8)); F.g(z + 12, soft=.5, gloss=.3).limb(GOLD, *((x + math.sin(u) * 11, y - 4 - math.cos(u) * 14, 1.7) for u in (i * .5 for i in range(-6, 7)))); shin(F, (x, y), (G[0], G[1] + up), 3.4, z + 10)
    grab(F, BONES, b[0], b[1] + up, 7.6, 44, *((190, -1, None, 1.3, .4) if k.r > .5 else (150, -1, None, 1.0, .4)))
    with F.on(b[0] - 6, b[1] + up + 30 + 3 * k.b + 8 * k.r, 6 - 4 * k.b):                                                                                              # an open book on the air, its pages alight
        F.g(40, soft=.6).slab(RED, [(-24, -7), (0, -11), (24, -7), (24, 7), (0, 2), (-24, 7)], rise=1.4); F.g(42, soft=.6, lit=.4).slab(R('4a6a50 80a880 b8dcb0 e4ffd8 ffffff ffffff'), [(-22, -4), (0, -8), (0, 5), (-22, 9)], rise=1.4); F.g(42, soft=.6, lit=.4).slab(R('4a6a50 80a880 b8dcb0 e4ffd8 ffffff ffffff'), [(22, -4), (0, -8), (0, 5), (22, 9)], rise=1.4); [F.line([(q * 4, 1 - i * 2.6), (q * 18, 4.4 - i * 2.6)], '2c7a58', .6) for q in (-1, 1) for i in range(3)]; F.line([(0, -8), (0, 5)], '2c5a44', .7); [F.dot(x, y + 3 * k.b, r, c) for x, y, r, c in ((-12, 16, 1.6, L[2]), (3, 22, 1.2, L[3]), (14, 17, 1.8, L[1]), (-4, 30, 1.0, L[2]), (9, 34, 1.4, L[2]))]
    with F.on(e[0], e[1] + up, -t):
        F.g(38, soft=.8, tex=folds(.7, 90, 3)).limb(WOOD, (1, -100, 2.4), (0, -30, 2.8), (-1, 30, 2.8), (0, 52, 3.4)); [F.g(39, soft=.5, gloss=.3).ball(GOLD, 0, y, 4.4, 2.6) for y in (-22, 24, 50)]; [F.g(40, soft=.8, gloss=.3).limb(GOLD, *curve((0, 51, 3), (q * 13, 58, 3), (q * 15, 74, 2.4), (q * 6, 86, .6), n=5)) for q in (-1, 1)]; [F.dot(0, 68, r, c) for r, c in ((13 + 2 * k.b + 7 * k.r, L[0]),)] if False else None
        flame(F, 0, 60, 24 + 8 * k.r, 40 + 6 * k.b + 18 * k.r, L[:2], 0, True, 4); F.g(41, soft=.4, lit=.5).slab(EMERALD, [(0, 56), (-8, 67), (-5, 77), (0, 82)], rise=1); F.g(41, soft=.4, gain=.8).slab(EMERALD, [(0, 56), (8, 67), (5, 77), (0, 82)], rise=1); F.line([(-3.4, 68), (-1.6, 77)], 'ffffff', 1.0)
    fist(F, BONES, e[0], e[1] + up, 7.6, 50, -t)
    [F.g(30, soft=2, gloss=.2).ball(NIGHT_, q * 36, 128 + up, 19, 11, a=-q * 18) for q in (-1, 1)]; [F.g(46, soft=.5, gloss=.3).limb(GOLD, *curve((q * 16, 124 + up, 1.7), (q * 36, 117 + up, 1.7), (q * 54, 122 + up, 1.7), n=4)) for q in (-1, 1)]; [skull(F, q * 40, 141 + up, 9.6, 48, -q * 10, True, '60ffb0') for q in (-1, 1)]
    with F.on(X, 136 + up + 2 * k.r, 2 * k.j + mix(k, -3, 3, 3), 1.04):
        z = 54; d = 8 * k.r; [F.g(z - 8, soft=2, tex=folds(.6, 80 * q, 8)).slab(NIGHT_, [(q * 4, -8), (q * 22, -8), (q * 38, 22), (q * 40, 52), (q * 26, 38), (q * 12, 30)], rise=4, wide=9) for q in (-1, 1)]; [F.g(z - 3, soft=.5, gloss=.3).limb(GOLD, *curve((q * 22, -7, 1.7), (q * 37, 21, 1.7), (q * 39.4, 51, 1.7), n=4)) for q in (-1, 1)]
        F.g(z + 1, soft=2).ball(BONES, 0, -5 - d, 11, 6.4).ball(BONES, -7.4, 0 - d * .7, 4.6, 6).ball(BONES, 7.4, 0 - d * .7, 4.6, 6); F.poly([(-10, 2), (10, 2), (8, -3 - d), (-8, -3 - d)], '08140e'); F.g(z + 2, soft=3.2).ball(BONES, 0, 27, 20, 18).ball(BONES, 0, 11, 11.4, 9); [F.g(z + 3, soft=2).ball(BONES, q * 11, 13, 5.8, 4.2) for q in (-1, 1)]; [F.g(z + 12, soft=1.2).limb(BONES, *curve((q * 2, 24, 1.5), (q * 9, 28, 2.4), (q * 17, 31, 1.2), n=3)) for q in (-1, 1)]
        for q in (-1, 1): F.poly([(q * 2.8, 21), (q * 8, 26), (q * 15, 27), (q * 15, 18), (q * 9.6, 14.6), (q * 4, 16.4)], '08140e'); F.dot(q * 9, 20.6, 4.4 + k.r, L[0]); F.dot(q * 9, 20.6, 3 + k.r, L[1]); F.dot(q * 9, 20.8, 1.6, L[3])
        F.poly([(0, 16.4), (-2.6, 10), (-.5, 11.4), (.5, 11.4), (2.6, 10)], '08140e'); [fang(F, -7.6 + i * 2.5, 5.6, -7.6 + i * 2.5, 1.6, 1.1, ('6e5a48', 'f0e4bc', 'fffbe4')) for i in range(7)]; [fang(F, -6.4 + i * 2.5, -2.6 - d, -6.4 + i * 2.5, 1.2 - d, 1.1, ('6e5a48', 'e4d4a8', 'fff6d8')) for i in range(6)]; F.line([(8, 40), (5, 35), (8, 31)], '5c4c50', .7); tufts(F, [(q * a, 30 - i * 4, q * (a + 8 + i * 2), 2 - i * 5, q * 2, 0) for q in (-1, 1) for i, a in enumerate((17, 18))], OLD, z - 1, 2.4); crown(F, 0, 39, 22, 25, z + 14, stones=(EMERALD, AMETHYST), n=7)


# ---- BS003 the Dragon ------------------------------------------------------------------------------------------------------------------------------
SCALE = R('1c0612 4c0c1a 8c1a1e c43026 ec5a3a ffb078'); HULL = R('48180c 8c4418 cc8030 f0b850 ffe08c fff6cc'); SKIN = R('24060e 54101a 8c2a1c c4562a ec9048 ffcc88')
def dragon(F, k):
    dn = 9 * k.w + 1.6 * k.b - 3 * k.r; T = plates(.55, 6, 5); X = 1.4 * k.j; beat = 5 * k.b - 14 * k.w + 14 * k.r
    for q in (-1, 1):                                                                                                                                             # wings, each a fan of skin between long fingers
        A, E, G = (q * 26, 122 - dn), (q * 66, 158 - dn + beat * .5), (q * 88, 206 - dn + beat * .7); tips = [(q * 172, 178 + beat * .5), (q * 184, 124 + beat * .2), (q * 158, 78), (q * 112, 62), (q * 58, 78 - dn)]; arm_ = [G, *tips]
        for i, (a, b) in enumerate(zip(tips, tips[1:])): m = ((a[0] + b[0]) / 2 * .90 + G[0] * .10, (a[1] + b[1]) / 2 * .90 + G[1] * .10 + 5); F.g(-24 + i * .4, soft=1, tex=folds(.42, 60 * q + i * 24 * q, 12, 70), gain=.86).slab(SKIN, [G, a, *curve(a, m, b, n=4)[1:-1], b, *([E, A] if i == 3 else [])], rise=2.4, wide=9, belly=2)
        [F.g(-18 + i * .2, soft=1).limb(SCALE, *curve((*G, 3.4), ((G[0] + x) / 2 + q * 5, (G[1] + y) / 2 + 9 - i * 2, 2.8), (x, y, .8), n=5)) for i, (x, y) in enumerate(tips[:4])]; F.g(-14, soft=2.4, tex=T).limb(SCALE, (*A, 13), (*E, 8.4), (*G, 5)); horn(F, [(*G, 4), (G[0] + q * 5, G[1] + 11, 2.6), (G[0] + q * 14, G[1] + 18, .4)], BONE, -12)
    tail = curve((40, 34), (88, 16), (134, 22 + 3 * k.b), (152, 52 + 6 * k.b + 6 * k.r), (134, 74 + 7 * k.b + 8 * k.r), n=6); m = len(tail) - 1; F.g(-6, soft=2.4, tex=T).limb(SCALE, *((x, y, 15 * (1 - i / m) + 2.4) for i, (x, y) in enumerate(tail))); [horn(F, [(x, y + 13 * (1 - i / m), 3.4), (x + 3, y + 13 * (1 - i / m) + 9, .4)], BONE, -7) for i, (x, y) in enumerate(tail) if 2 < i < m - 3 and i % 2]; x, y = tail[-1]; F.g(-4, soft=1).slab(SCALE, [(x + 4, y - 5), (x + 12, y + 8), (x - 2, y + 25), (x - 15, y + 9), (x - 5, y - 1)], rise=3)
    for q in (-1, 1): leg(F, SCALE, (q * 36, 58 - dn), (q * (56 + 4 * k.w), 40 - dn * .4), (q * 50, 0), 17, 0, 3, q, tex=T)
    g = F.g(8, soft=9, tex=T); g.ball(SCALE, 0, 64 - dn, 47 + k.b, 44).ball(SCALE, 0, 98 - dn, 43 + k.b, 33)
    neck = curve((0, 112 - dn, 27), (15 + X, 140 - dn, 20), (12 + X, 164 - dn * 1.2 + 2 * k.r, 16), (-6 + X, 180 - dn * 1.4 + 3 * k.r, 14), n=6); F.g(18, soft=4, tex=T).limb(SCALE, *neck)
    plate = [(0, 28, 27), (0, 40, 30), (0, 53, 31), (0, 66, 31), (0, 79, 30), (0, 92, 28), (0, 104, 25), (3, 116, 21), (8, 127, 18), (11, 138, 15.6), (12, 149, 13.6), (9, 159, 12)]
    for i, (x, y, w) in enumerate(plate): F.g(50 + i * .3 + (6 if i > 7 else 0), soft=1.2, flat=.7).slab(HULL, [(x - w, y - dn + 3), (x - w * .5, y - dn + 7), (x + w * .5, y - dn + 7), (x + w, y - dn + 3), (x + w * .8, y - dn - 6), (x, y - dn - 9.4), (x - w * .8, y - dn - 6)], rise=2.6, wide=5)
    for q in (-1, 1):
        a = mix(k, (q * 58, 78), (q * 60, 76), (q * 76, 104)); b = mix(k, (q * 50, 46), (q * 56, 52), (q * 92, 126)); arm(F, SCALE, (q * 38, 106 - dn), (a[0], a[1] - dn), (b[0], b[1] - dn), 12.5, 34, T); grab(F, SCALE, b[0], b[1] - dn, 11, 44, *((180 + q * 14, q, CLAW, 1.25, .7) if k.r > .5 else (0, q, CLAW, .9, .9)))
    [horn(F, [(x + 14 + i * .4, y - 2, 4), (x + 25 + i * .3, y + 7, .5)], BONE, 16) for i, (x, y, r_) in enumerate(neck[5:-3:3])]
    with F.on(-10 + X, 186 - dn * 1.4 + 4 * k.r, 2 * k.j + mix(k, 2, 8, -10), 1.06):                                                                                                        # the head, turned a little to the left
        z = 58; o = k.r * 21 + k.w * 4; [horn(F, [(x, y, w), (x + 15, y + 11, w * .86), (x + 33, y + 14 + i * 5, w * .6), (x + 49, y + 9 + i * 14, .5)], BONE, z - 6 + i * 9, 1) for i, (x, y, w) in enumerate(((2, 14, 5.4), (9, 10, 6.4)))]; [F.g(z - 2 + i * .3, soft=.8).slab(SKIN, [(12, 6 - i * 8), (31 - i * 2, 6 - i * 11 + k.b), (15, -2 - i * 8)], rise=1.4) for i in range(3)]
        with F.on(9, -7, o): F.g(z + 1, soft=3, tex=plates(.4, 5, 4)).limb(HULL, (2, -4, 8.4), (-20, -7, 7), (-42, -5, 4.6)); F.poly([(0, 1), (-44, 0), (-46, -3), (-20, -2.6), (0, -4)], '3a0810'); [fang(F, -42 + i * 6.4, -1.6, -41 + i * 6.4, 6.6 + (i == 0) * 3, 1.7) for i in range(6)]
        if k.r > .5: F.poly([(6, -4), (-38, -2), (-36, -14), (0, -12)], '3a0810'); F.g(z + 2, soft=1.4).limb(R('4a0c18 841c28 c03c40 e86c60 ffa088 ffd8c0'), *curve((4, -9, 4), (-14, -13, 4), (-32, -16 - 2 * k.j, 1.6), n=4)); [flame(F, -50 - i * 14, -16 - i * 5, 20 + i * 7, 24 + i * 6, lean=-.40, seed=i) for i in range(4)]
        g = F.g(z + 6, soft=5, tex=plates(.45, 5, 4)); g.ball(SCALE, 6, 6, 19, 16).limb(SCALE, (0, 6, 14), (-20, 5, 10.4), (-40, 5, 7.4)).ball(SCALE, -43, 6, 8, 7.6); F.g(z + 14, soft=2).limb(SCALE, (14, 16, 3), (0, 16.6, 4.6), (-13, 11, 2.6)); [F.g(z + 13, soft=1.4).ball(SCALE, -24 - i * 7, 13 - i * .7, 3.6, 2.6) for i in range(2)]; horn(F, [(-43, 12, 3.4), (-46, 22, .5)], BONE, z + 12); F.dot(-46.4, 7.4, 2.4, '1a0408', 1.6); F.dot(-46.8, 7.9, 1.2, 'ff9040', .7)
        [fang(F, -46 + i * 6.6, -.4 + (i > 4) * .6, -45.4 + i * 6.6, -7.4 - (i in (0, 1)) * 3.4 + (i > 4) * 2, 2.0) for i in range(8)]; eye(F, -3, 10, 7.4, 4.6 + .8 * k.r, ('a83008', 'ffa818', 'fff490'), -1, -.62, 1, brow='1a0408'); [horn(F, [(16, -4 - i * 7, 3), (25 - i * 2, -9 - i * 9, .4)], BONE, z + 7) for i in range(2)]


# ---- BS004 the Demon Queen --------------------------------------------------------------------------------------------------------------------------
PALE = R('34143c 6c3064 a85c90 dc94b4 f8c8d4 fff0f0'); INK = R('08040f 180c28 30184c 50287c 7c48b0 b888e4'); SILK = R('10061c 28103c 481c60 702c88 a04cb0 e090e0')
def demon_queen(F, k):
    dn = 6 * k.w + 1.4 * k.b - 3 * k.r; X = 1.3 * k.j; P_ = ('5a0c60', 'e038c8', 'ffa0f0', 'fff0ff')
    for q in (-1, 1):                                                                                                                                             # eight legs of a spider, high over her
        for i, (kx, ky, tx, ty) in enumerate(((66, 178, 128, 92), (84, 146, 146, 44), (82, 112, 134, 6), (62, 80, 98, -2))):
            s = math.sin(k.b * 3 + i) * 2; up = k.w * 9 + k.r * (24 - i * 7); a, b, c = (q * 14, 96 - i * 8 - dn), (q * (kx + k.r * 7), ky + s + up * .7), (q * (tx + k.r * 13), ty + (up * 1.7 if i < 2 else 0)); z = -12 - i * 2; F.g(z, soft=1.6).limb(INK, (*a, 6), (*b, 5)); F.g(z + 1, soft=1.6).limb(INK, (*b, 5.4), ((b[0] + c[0]) / 2 + q * 7, (b[1] + c[1]) / 2 + 3, 4.4), (*c, .7)); F.g(z + 2, soft=1).ball(INK, *b, 6.8); horn(F, [(b[0], b[1] + 3, 3), (b[0] + q * 3, b[1] + 15, .4)], AMETHYST, z + 3)
            for t in (.3, .52, .74): x, y = b[0] + (c[0] - b[0]) * t + q * 7 * math.sin(math.pi * t), b[1] + (c[1] - b[1]) * t + 3 * math.sin(math.pi * t); L = math.dist(b, c); u, v = -(c[1] - b[1]) / L, (c[0] - b[0]) / L; F.g(z + 4, soft=.3, gloss=.2).limb(SILK, (x - u * 4.6, y - v * 4.6, 1.5), (x + u * 4.6, y + v * 4.6, 1.5))
    F.g(-4, soft=4, tex=strands(.9, 4, 40)).limb(INK, (0, 158 - dn, 20), (-3, 120 - dn, 27), (4, 84 - dn, 21)); [F.g(-3 + i * .2, soft=1, tex=strands(.8, 3, 24)).limb(INK, *curve((x * .6, 152 - dn, 7), (x * 1.3 + k.r * x * .3, 112 - dn, 7), (x * 1.6 + k.r * x * .5 + 3 * k.b, 72 - dn - (i % 2) * 8, .5), n=5)) for i, x in enumerate((-26, 26, -18, 18, -9, 9))]
    F.g(4, soft=4, tex=folds(1.0, 88, 9, 60)).slab(SILK, [(-15, 92 - dn), (15, 92 - dn), (28, 58), (42, 20), (58, 2), (34, 5), (18, -1), (0, 4), (-18, -1), (-34, 5), (-58, 2), (-42, 20), (-28, 58)], rise=8, wide=18)
    F.g(12, soft=3, tex=folds(.8, 90, 6, 40)).slab(INK, [(-10, 88 - dn), (10, 88 - dn), (17, 42), (13, 6), (0, 1), (-13, 6), (-17, 42)], rise=4, wide=7); [F.g(18, soft=.4, gloss=.3).limb(GOLD, *curve((q * 10, 88 - dn, 1.3), (q * 17, 42, 1.4), (q * 13, 6, 1.4), (0, 1, 1.4), n=4)) for q in (-1, 1)]; [gem(F, 0, y, 3.4, AMETHYST, 20) for y in (62, 44, 27)]
    F.g(16, soft=3, gloss=.25).slab(BLACK, [(-22, 132 - dn), (22, 132 - dn), (22, 116 - dn), (14, 96 - dn), (15, 86 - dn), (0, 78 - dn), (-15, 86 - dn), (-14, 96 - dn), (-22, 116 - dn)], rise=6, wide=13); [F.g(24, soft=.4, gloss=.3).limb(GOLD, *q) for q in ([(-22, 117 - dn, 1.4), (0, 108 - dn, 1.5), (22, 117 - dn, 1.4)], [(-14.6, 98 - dn, 1.2), (0, 92 - dn, 1.3), (14.6, 98 - dn, 1.2)], [(-15, 86 - dn, 1.5), (0, 78 - dn, 1.6), (15, 86 - dn, 1.5)])]; gem(F, 0, 118 - dn, 4.6, AMETHYST, 28)
    a = mix(k, (-42, 100), (-46, 104), (-60, 128)); b = mix(k, (-54, 76), (-58, 122), (-84, 156)); c = mix(k, (42, 100), (46, 104), (60, 128)); e = mix(k, (52, 118), (58, 122), (84, 156))
    for q, m, n in ((-1, a, b), (1, c, e)): F.g(20, soft=2).limb(PALE, (q * 23, 125 - dn, 6), (m[0], m[1] - dn, 5), (n[0], n[1] - dn, 3.8)); F.g(24, soft=1.4, gloss=.3).limb(BLACK, (m[0] + (n[0] - m[0]) * .12, m[1] + (n[1] - m[1]) * .12 - dn, 7), (m[0] + (n[0] - m[0]) * .88, m[1] + (n[1] - m[1]) * .88 - dn, 5)); F.g(25, soft=.4, gloss=.3).ball(GOLD, m[0] + (n[0] - m[0]) * .88, m[1] + (n[1] - m[1]) * .88 - dn, 5.4, 2.4, a=30 * q); up = n[1] > m[1]; grab(F, PALE, n[0], n[1] - dn, 6.4, 30, (180 + q * 16) if up else 0, q, R('1c0424 4c0c54 9c2090 e050c8 ff9cec ffe0fc'), 1.1, .5)
    if k.w + k.r + 1 > 0: x, y = (e[0] + 3, e[1] + 23 - dn); [F.dot(x, y, r_, c_) for r_, c_ in ((8 + 4 * k.r + 2 * k.w, P_[0]), (6.4 + 3.4 * k.r + 2 * k.w, P_[1]), (4 + 2 * k.r, P_[2]), (2, P_[3]))]
    [pauldron(F, q * 27, 129 - dn, 12, 34, BLACK, q, 3, GOLD, AMETHYST) for q in (-1, 1)]; [F.g(38, soft=1.4, gloss=.2).slab(SILK, [(q * 5, 128 - dn), (q * 15, 130 - dn), (q * 29, 154 - dn), (q * 21, 147 - dn), (q * 9, 138 - dn)], rise=2.6) for q in (-1, 1)]; F.g(34, soft=1).limb(PALE, (0, 128 - dn, 6), (0, 142 - dn, 5.6)); F.g(40, soft=.5, gloss=.3).limb(GOLD, (-6, 134 - dn, 1.8), (0, 132 - dn, 2), (6, 134 - dn, 1.8))
    with F.on(X, 142 - dn + 2 * k.r, 2 * k.j + mix(k, -3, 3, 2), 1.02):
        z = 52; [horn(F, [(q * 11, 41, 5.4), (q * 27, 50, 5), (q * 35, 67, 3.8), (q * 24, 84, .5)], R('1c0c24 402848 745070 ac84a0 e0bcc8 fff0ec'), z - 4, 1) for q in (-1, 1)]; [F.g(z - 1, soft=1).slab(PALE, [(q * 15, 24), (q * 32, 31 + k.b), (q * 17, 16)], rise=1.6) for q in (-1, 1)]
        g = F.g(z, soft=4, lit=.35); g.ball(PALE, 0, 24, 17.4, 17).ball(PALE, 0, 12, 12.6, 11).ball(PALE, 0, 5, 6, 5); F.poly([(-10.6, 13), (-14, 18), (-6.6, 14.6)], PALE[3]); F.poly([(10.6, 13), (14, 18), (6.6, 14.6)], PALE[3])
        F.g(z + 6, soft=2, tex=strands(.9, 4, 26)).slab(INK, [(0, 44), (-13, 41), (-20, 28), (-20.6, 8), (-16, 14), (-14.6, 25), (-7, 32), (0, 35), (7, 32), (14.6, 25), (16, 14), (20.6, 8), (20, 28), (13, 41)], rise=4, wide=8); [eye(F, q * 7.6, 19.4, 5.4, 3.7 + .5 * k.r, ('70106c', 'e83cc8', 'ffc0f4'), q, .55, 1, brow='1c0824', white='ffe8fa') for q in (-1, 1)]; [F.line(curve((q * 2.6, 24.4), (q * 8, 27), (q * 14, 30), n=3), '1c0824', 1.0) for q in (-1, 1)]; [F.dot(q * a_, b_, 1.3, P_[1]) for q in (-1, 1) for a_, b_ in ((3.4, 31.4), (6.6, 34.4))]; F.line([(0, 16), (-1.2, 12.6), (.6, 12)], PALE[2], .7)
        if k.r > .4: maw(F, 0, 7.4, 4.6, 5.4, 4, 2, 2.6, cols=('200414', '58102c', 'c04068', 'f08098'))
        else: F.poly([(-5, 8.6), (-1.8, 9.6), (0, 9), (1.8, 9.6), (5, 8.6), (0, 5.8)], 'a01860'); F.line([(-5, 8.4), (0, 7.8), (5, 8.4)], '3c0828', .6); [fang(F, q * 2.8, 8, q * 2.6, 4.8, .8) for q in (-1, 1)]
        crown(F, 0, 40, 15.6, 19, z + 14, stones=(AMETHYST, RUBY), n=5)


# ---- BS005 the Titan ------------------------------------------------------------------------------------------------------------------------------------
STONE = R('1c1c2c 3c3e4c 646870 8e9490 bcc0ae e8ead0'); MOSS = R('0c2018 1c4020 38682c 64963c a0c858 dcf08c'); RUNE = ('0c5470', '28c8e8', 'b0ffff')
def boulder(F, x, y, rx, ry, z, seed=0, moss=0.0, turn=0):
    """A stone with broken edges; moss lies on top of it."""
    d = random.Random(seed); n = 9
    with F.on(x, y, turn):
        pts = [(math.cos(t) * rx * d.uniform(.88, 1.06), math.sin(t) * ry * d.uniform(.88, 1.06)) for t in (i * math.tau / n + d.uniform(-.12, .12) for i in range(n))]; F.g(z, soft=1, tex=rock(.8, 8, 13, seed)).slab(STONE, pts, rise=min(rx, ry) * .55, wide=min(rx, ry) * .62, belly=2)
        for i in range(2): a, b = d.uniform(-.5, .3) * rx, d.uniform(-.5, .4) * ry; F.line([(a, b), (a + rx * .22, b - ry * .16), (a + rx * .26, b - ry * .40)], STONE[1], .8)
        if moss: q = [(math.cos(t) * rx * 1.02, math.sin(t) * ry * 1.04 + 1) for t in (math.radians(12 + i * 13) for i in range(13))]; F.g(z + min(rx, ry) * .55, soft=2, tex=hide(1.3, 2.4, 5, seed)).slab(MOSS, q + [(-rx * (.9 - i * .22), ry * (.45 - .3 * moss) - (i % 2) * ry * .30 * moss) for i in range(9)], rise=2.6, wide=4)


def rune(F, x, y, r, kind, k):
    P = {0: [[(0, 1), (0, -1)], [(0, .5), (.7, 0), (0, -.4)]], 1: [[(-.6, -1), (0, 1), (.6, -1)], [(-.4, -.2), (.4, -.2)]], 2: [[(-.6, 1), (.6, .3), (-.6, -.3), (.6, -1)]], 3: [[(0, 1), (0, -1)], [(-.6, .6), (0, .1), (.6, .6)]]}[kind]
    for col, w in ((RUNE[0], 3.6 + 1.4 * k.r), (RUNE[1], 2.0 + .4 * k.r), (RUNE[2], .8)): [F.line([(x + a * r, y + b * r) for a, b in q], col, w) for q in P]


def ancient_titan(F, k):
    dn = 8 * k.w + 1.2 * k.b - 3 * k.r; X = 1.3 * k.j
    for q in (-1, 1): boulder(F, q * 25, 47 - dn * .7, 17, 18, 2, 3 + q); boulder(F, q * 31, 23 - dn * .3, 17, 16, 6, 6 + q, .0); boulder(F, q * 32, 8, 25, 11, 10, 9 + q, .5); [boulder(F, q * 32 + a, 4.6, 7, 5.4, 22, 20 + a) for a in (-14, 0, 14)]
    boulder(F, 0, 62 - dn, 31, 17, 12, 31); boulder(F, 0, 84 - dn, 34, 20, 15, 33); boulder(F, 0, 118 - dn, 58 + k.b, 34, 20, 35, .45); [F.g(18, soft=2).ball(MOSS, a, b - dn, r_, r_ * .7) for a, b, r_ in ((-22, 73, 7), (15, 71, 6), (26, 96, 6))]; [F.g(60, soft=.8).limb(MOSS, *curve((a, 104 - dn, 1.4), (a + 2, 90 - dn, 1.3), (a - 1 + 2 * k.b, 78 - dn - abs(a) * .1, .5), n=4)) for a in (-42, -36, 38, 44)]
    F.g(52, soft=.6, tex=rock(.5, 6, 9)).slab(STONE, [(0, 142 - dn), (17, 122 - dn), (0, 98 - dn), (-17, 122 - dn)], rise=4, wide=5); [F.poly([(0, 122 + h_ - dn), (w_, 121 - dn), (0, 120 - h_ - dn), (-w_, 121 - dn)], c_) for h_, w_, c_ in ((15 + k.r * 2, 11 + k.r * 2, RUNE[0]), (12, 8.6, RUNE[1]))]; F.poly([(0, 134 - dn), (-8.6, 121 - dn), (0, 121 - dn)], RUNE[2]); F.poly([(0, 121 - dn), (8.6, 121 - dn), (0, 109 - dn)], '1888b0'); rune(F, -36, 116 - dn, 7, 0, k); rune(F, 36, 116 - dn, 7, 3, k)
    a = mix(k, (-84, 104), (-88, 98), (-100, 134)); b = mix(k, (-86, 62), (-92, 60), (-114, 170)); c = mix(k, (84, 104), (80, 144), (100, 134)); e = mix(k, (86, 62), (74, 186), (114, 170))
    for q, m, n in ((-1, a, b), (1, c, e)):
        z = 34; boulder(F, (q * 60 + m[0]) / 2, (124 + m[1]) / 2 - dn, 16, 16, z, 41 + q); boulder(F, m[0], m[1] - dn, 17, 17, z + 4, 44 + q, .2); s = 1 if n[1] < m[1] else -1; X_, Y_ = (m[0] + n[0]) / 2 + q * 2, (m[1] + n[1]) / 2 - dn; boulder(F, X_, Y_, 21, 22, z + 8, 47 + q, .3 if s > 0 else .0); rune(F, X_, Y_ - 1, 8.6, 1 if q < 0 else 2, k); boulder(F, n[0], n[1] - dn - 8 * s, 20, 16, z + 14, 51 + q); [boulder(F, n[0] + (-1.5 + i) * 9.4, n[1] - dn - 21 * s, 5.8, 8.4, z + 22, 60 + i) for i in range(4)]; boulder(F, n[0] - q * 19, n[1] - dn - 9 * s, 6.4, 9.4, z + 24, 70, 0, q * 24)
        boulder(F, q * 63, 138 - dn, 30, 24, z + 16, 54 + q, .9); [horn(F, [(q * (50 + i * 13), 156 - abs(i - 1) * 5 - dn, 5), (q * (53 + i * 17), 178 - abs(i - 1) * 9 - dn, .6)], R('0c3c58 1870a0 38b8d8 80e8f4 d0ffff ffffff'), z + 12) for i in range(3)]; [F.g(z + 40, soft=.6).limb(MOSS, (q * (44 + i * 6), 132 - dn, 1.3), (q * (45 + i * 6), 118 - i % 2 * 7 - dn + k.b, .5)) for i in range(7)]
        for i, (u, v, col) in enumerate(((52, 158, 'ffd0e0'), (74, 156, 'fff0a0'), (62, 161, 'ffffff'))): F.dot(q * u, v - dn, 1.8, col); F.dot(q * u, v - dn, .7, 'e09030')
    with F.on(X, 148 - dn + 3 * k.r, 2 * k.j + mix(k, 2, -3, -2), 1.02):
        z = 56; d = 8 * k.r; boulder(F, 0, 5 - d, 23, 12, z, 81); boulder(F, 0, 26, 27, 23, z + 4, 82, .55); F.g(z + 22, soft=1, tex=rock(.6, 6, 9)).slab(STONE, [(-28, 32), (-12, 30), (0, 26), (12, 30), (28, 32), (26, 40), (0, 36), (-26, 40)], rise=4, wide=5); F.g(z + 20, soft=1, tex=rock(.5, 6, 9)).slab(STONE, [(-5, 29), (5, 29), (7, 14), (0, 10), (-7, 14)], rise=3.4)
        for q in (-1, 1): F.poly([(q * 6, 26), (q * 22, 30.4), (q * 22, 21), (q * 8, 18.4)], '0a1420'); F.poly([(q * 8, 25), (q * 20, 28.4), (q * 20, 22), (q * 9.4, 20)], RUNE[0]); F.poly([(q * 9.6, 24.6), (q * 19, 27.2), (q * 19, 23), (q * 10.6, 21.2)], RUNE[1]); F.poly([(q * 11.4, 24.4), (q * 17, 25.8), (q * 17, 23.8), (q * 12, 22.6)], RUNE[2])
        F.poly([(-17, 10.6), (17, 10.6), (15, 5.4 - d), (-15, 5.4 - d)], '0a1420'); k.r > .4 and F.poly([(-12, 8.6), (12, 8.6), (10, 6.4 - d), (-10, 6.4 - d)], RUNE[0]); [boulder(F, -13.4 + i * 6.7, 9.6, 3.6, 3.6, z + 24, 90 + i) for i in range(5)]; [boulder(F, -10 + i * 6.7, 5.4 - d, 3.6, 3.4, z + 24, 96 + i) for i in range(4)]; [F.g(z + 26, soft=.8).limb(MOSS, *curve((q * a_, -2 - d, 2), (q * a_, -10 - d, 1.8), (q * (a_ - 1), -20 - d + abs(a_) * .5, .5), n=3)) for q in (-1, 1) for a_ in (3, 9, 15)]


# ---- 6 the Elder Elemental ----------------------------------------------------------------------------------------------------------------------------------
ICE = R('101848 20408c 3078c8 58b4ec a4e4fc f4ffff'); DEEP = R('140c44 2c2484 4c48c0 7c80e8 b8c0fc f4f4ff')
def shard(F, x, y, a, L, w, ramp, z, tail=.28):
    """A crystal in four flat faces, pointing a degrees from upright."""
    with F.on(x, y, -a):
        for pts, g in (([(0, L), (-w, L * .66), (-w * .8, -L * tail * .6), (-w * .16, -L * tail), (-w * .24, L * .60)], 1.18), ([(0, L), (-w * .24, L * .60), (-w * .16, -L * tail), (w * .42, -L * tail * .8), (w * .40, L * .62)], .92), ([(0, L), (w * .40, L * .62), (w * .42, -L * tail * .8), (w * .9, -L * tail * .4), (w, L * .62)], .60)): F.g(z, soft=.2, flat=.2, gain=g).slab(ramp, pts, rise=.6)
        F.g(z + .3, soft=.2, flat=.2, gain=1.9).slab(ramp, [(-w * .78, L * .60), (-w * .58, L * .66), (-w * .50, L * .10), (-w * .68, L * .06)], rise=.4)


def elder_elemental(F, k):
    up = 14 + 4 * k.b - 6 * k.w + 5 * k.r; X = 1.3 * k.j; out = 1 + .10 * k.r - .06 * k.w; H_ = ('a02408', 'ff7818', 'ffd058', 'fffbd8')
    for i, (a, L, w) in enumerate(((-74, 74, 13), (74, 74, 13), (-52, 88, 14), (52, 88, 14), (-30, 98, 14), (30, 98, 14), (-10, 106, 14), (12, 104, 14))): shard(F, math.sin(math.radians(a)) * 22, 114 + up + math.cos(math.radians(a)) * 9, a, L * out * .86, w, DEEP if i % 4 > 1 else ICE, -14 + i)
    for i, (x, y, a, L, w) in enumerate(((-26, 46, 196, 34, 9), (26, 46, 164, 34, 9), (-13, 42, 188, 44, 10), (13, 42, 172, 44, 10), (0, 44, 180, 52, 11))): shard(F, x, y + up, a, L, w, DEEP if i % 2 else ICE, 2 + i, .5)
    for i, (x, y, a, L, w) in enumerate(((-34, 84, 214, 36, 13), (34, 84, 146, 36, 13), (-22, 72, 200, 40, 14), (22, 72, 160, 40, 14), (-40, 104, -46, 42, 14), (40, 104, 46, 42, 14), (-20, 108, -20, 30, 13), (20, 108, 20, 30, 13), (0, 66, 180, 34, 15))): shard(F, x, y + up, a, L, w, ICE if i % 3 else DEEP, 12 + i, .7)
    y = 88 + up; [F.dot(0, y, r_, c_) for r_, c_ in ((21 + 2 * k.b + 5 * k.r, '40103c'), (17 + 2 * k.b + 4 * k.r, H_[0]), (13 + k.b + 4 * k.r, H_[1]), (8.4 + 3 * k.r, H_[2]), (4.4 + 2 * k.r, H_[3]))]; [F.poly([(math.cos(t) * 20, y + math.sin(t) * 20), (math.cos(t + .5) * 15, y + math.sin(t + .5) * 15), (math.cos(t + .22) * (27 + 7 * k.r), y + math.sin(t + .22) * (27 + 7 * k.r))], ICE[4 - i % 3]) for i, t in enumerate(j * math.tau / 8 for j in range(8))]; [F.line([(math.cos(t) * 11, y + math.sin(t) * 11), (math.cos(t + .3) * 22, y + math.sin(t + .3) * 22), (math.cos(t) * 36, y + math.sin(t) * 34)], H_[1], .9) for t in (.7, 2.2, 3.9, 5.5)]
    a = mix(k, (-88, 78), (-80, 96), (-108, 132)); b = mix(k, (88, 78), (80, 96), (108, 132))
    for q, (x, y) in ((-1, a), (1, b)):
        t = math.degrees(math.atan2(x, y - 112)); [shard(F, q * (46 + i * 14) + (x - q * 88) * .3 * i, 106 - i * 9 + up + (y - 78) * .3 * i, q * (118 - k.r * 60), 17 - i * 2, 6.4, ICE if i % 2 else DEEP, 26 + i, .5) for i in range(3)]; s = -1 if k.r < .5 else 1; shard(F, x, y + up, 0 if s > 0 else 180, 20, 13, ICE, 34, .9); [shard(F, x + (i - 1.5) * 8, y + up + s * (12 - abs(i - 1.5) * 2), (i - 1.5) * 14 + (0 if s > 0 else 180) * 1 if s > 0 else 180 - (i - 1.5) * 14, 25, 4.4, DEEP if i % 2 else ICE, 36 + i, .3) for i in range(4)]; shard(F, x - q * 14, y + up + s * 2, (-q * 52) if s > 0 else 180 + q * 52, 18, 4.4, ICE, 41, .3)
    with F.on(X, 128 + up, 2 * k.j + mix(k, 0, 4, -3), 1.06):
        z = 46; [shard(F, q * x_, y_, q * a_, L, w, C, z - 4 + i) for i, (x_, y_, a_, L, w, C) in enumerate(((17, 26, 40, 40, 10, DEEP), (11, 34, 22, 48, 10, ICE))) for q in (-1, 1)]; shard(F, 0, 34, 0, 58, 12, ICE, z, .3); hood = [(0, 48), (-20, 38), (-26, 16), (-14, -6), (0, -14), (14, -6), (26, 16), (20, 38)]; F.g(z + 4, soft=.4, gain=1.12).slab(ICE, [(0, 48), (-20, 38), (-26, 16), (-14, 16), (-9, 30), (0, 34)], rise=2); F.g(z + 4, soft=.4, gain=.72).slab(ICE, [(0, 48), (20, 38), (26, 16), (14, 16), (9, 30), (0, 34)], rise=2); F.g(z + 4, soft=.4, gain=.95).slab(DEEP, [(-26, 16), (-14, -6), (0, -14), (0, -2), (-9, 3), (-14, 16)], rise=2); F.g(z + 4, soft=.4, gain=.55).slab(DEEP, [(26, 16), (14, -6), (0, -14), (0, -2), (9, 3), (14, 16)], rise=2); F.poly([(0, 34), (-9, 30), (-14, 16), (-9, 3), (0, -2), (9, 3), (14, 16), (9, 30)], '0c0c30'); F.poly([(0, 31), (-7, 27), (-11, 16), (-7, 5), (0, 1)], '14184c'); F.line([(-20, 37), (0, 47)], 'f4ffff', .9); F.line([(-14, 16), (-9, 30), (0, 34)], 'a4e4fc', .8)
        for q in (-1, 1): F.poly([(q * 1.6, 15.4), (q * 11, 23 + k.r), (q * 12, 17), (q * 6, 13)], H_[0]); F.poly([(q * 2.8, 15.6), (q * 10, 21.4 + k.r), (q * 10.8, 17.4), (q * 6, 14.2)], H_[1]); F.poly([(q * 4.6, 16), (q * 9.2, 19.8), (q * 9.6, 17.4), (q * 6, 15.2)], H_[3])
        k.r > .4 and (F.poly([(-6, 8), (-2, 10), (2, 10), (6, 8), (3, 1), (-3, 1)], H_[0]), F.poly([(-4, 7.4), (4, 7.4), (2, 2.6), (-2, 2.6)], H_[2])); shard(F, 0, 38, 0, 9, 4.6, EMERALD, z + 8, 1.0)
    t0 = .5 * k.b + 1.0 * k.r                                                                                                                                      # fire, frost and leaf turn about it
    for i in range(3):
        t = i * math.tau / 3 - 1.1 + t0; x, y = math.cos(t) * (112 + 10 * k.r), 152 + up + math.sin(t) * 26 - (14 if i == 0 else 0)
        if i == 0: flame(F, x, y - 8, 18, 27)
        elif i == 1: [shard(F, x, y, a_, 11, 3.4, ICE, 60, .2) for a_ in range(0, 360, 60)]; F.dot(x, y, 2.6, 'ffffff')
        else: [F.g(60 + j * .2, soft=.6, tex=None).slab(MOSS, [(x + math.cos(u) * 3, y + math.sin(u) * 3), (x + math.cos(u - .4) * 9, y + math.sin(u - .4) * 9), (x + math.cos(u) * 16, y + math.sin(u) * 16), (x + math.cos(u + .4) * 9, y + math.sin(u + .4) * 9)], rise=1.4) for j, u in enumerate(j * math.tau / 5 + .4 for j in range(5))]; gem(F, x, y, 3.4, EMERALD, 64)


# ---- 10 the Abyss Lord --------------------------------------------------------------------------------------------------------------------------------------
OBSID = R('0a0612 1e1028 3c2040 643858 985c74 dca0a4'); ARMS_ = R('14061e 341040 5c2068 8c3c90 c06cb8 f4b8e8'); EMBER = ('8c1808', 'ff5818', 'ffc048', 'fff4c8')
def abyss_lord(F, k):
    dn = 7 * k.w + 1.4 * k.b - 3 * k.r; X = 1.3 * k.j; cy = 172 - dn; R0 = 62 + 1.5 * k.b + 7 * k.r
    for i in range(26): t = i * math.tau / 26 + .1 * k.b; L = (13 if i % 2 else 21) * (1 + .15 * k.b + .55 * k.r); [F.poly([(math.cos(t - .13) * R0, cy + math.sin(t - .13) * R0), (math.cos(t + .06) * (R0 + L * s), cy + math.sin(t + .06) * (R0 + L * s)), (math.cos(t + .13) * R0, cy + math.sin(t + .13) * R0)], c_, True) for s, c_ in ((1, EMBER[0]), (.7, EMBER[1]), (.4, EMBER[2]))]
    for r_, c_ in ((R0 + 3, EMBER[0]), (R0 + 1.4, EMBER[1]), (R0 - 1, EMBER[2]), (R0 - 3.4, EMBER[1]), (R0 - 5.4, EMBER[0]), (R0 - 7.4, '1a040c')): F.dot(0, cy, r_, c_, back=True)
    F.dot(0, cy, R0 - 9, '0c0410', back=True)
    for i, (x, tx, h, z) in enumerate(((-44, -118, 34, -2), (44, 118, 30, -2), (-34, -92, 12, 2), (34, 92, 14, 2), (-24, -58, 4, 6), (24, 60, 5, 6), (-11, -26, 1, 9), (11, 28, 2, 9))):
        s = 1 if x > 0 else -1; w_ = math.sin(k.b * 3 + i) * 3; run = curve((x * .7, 62 - dn, 17), (x * 1.3, 30 - dn * .4, 15), (tx * .82, 9 + h * .2, 10.6), (tx + s * 10, 11 + h * .6 + w_, 6.4), (tx + s * 3 + s * 9 * k.r, 27 + h + w_ + 13 * k.r, 3), (tx - s * 9, 23 + h + w_ + 15 * k.r, .8), n=5); F.g(z, soft=2, tex=hide(.4, 5, 9, i)).limb(ARMS_, *run); [F.g(z + r_ * .9, soft=.5).ball(R('4a1840 80386c b86c94 e8a8b4 ffd8d0 ffffff'), x_ + s * r_ * .2, y_ - r_ * .42, r_ * .27, r_ * .22) for x_, y_, r_ in run[7:-4:2]]
    T = rock(.7, 7, 11); g = F.g(12, soft=6, tex=T); g.ball(OBSID, 0, 76 - dn, 32, 24).ball(OBSID, 0, 112 - dn, 48 + k.b, 29); [F.g(16, soft=5, tex=T).ball(OBSID, q * 19, 112 - dn, 22, 15) for q in (-1, 1)]; [F.g(15, soft=3, tex=T).ball(OBSID, q * 9, 90 - i * 11 - dn, 9.4, 6.4) for q in (-1, 1) for i in range(3)]
    for q in ([(0, 112), (-9, 104), (-6, 95), (-15, 86), (-11, 76)], [(0, 112), (10, 102), (7, 92), (15, 82)], [(-8, 116), (-22, 121), (-30, 114), (-40, 118)], [(8, 116), (20, 122), (31, 115), (41, 120)], [(-6, 95), (6, 88), (2, 78), (8, 70)]): [F.line([(x, y - dn) for x, y in q], c_, w_ + .7 * k.r) for c_, w_ in ((EMBER[0], 2.4), (EMBER[1], 1.3), (EMBER[2], .6))]
    [F.poly([(0, 112 + h_ - dn), (w_, 112 - dn), (0, 112 - h_ - dn), (-w_, 112 - dn)], c_) for h_, w_, c_ in ((13 + 3 * k.r, 9 + 2 * k.r, EMBER[0]), (10 + 2 * k.r, 6.6 + k.r, EMBER[1]), (6, 4, EMBER[2]), (3, 2, EMBER[3]))]
    a = mix(k, (-78, 88), (-82, 84), (-92, 124)); b = mix(k, (-74, 54), (-84, 58), (-112, 158)); c = mix(k, (78, 88), (82, 84), (92, 124)); e = mix(k, (74, 54), (84, 58), (112, 158))
    for q, m, n in ((-1, a, b), (1, c, e)):
        arm(F, OBSID, (q * 50, 120 - dn), (m[0], m[1] - dn), (n[0], n[1] - dn), 15, 22, T); [F.line([(m[0] + (n[0] - m[0]) * t_ - q * 5, m[1] - dn + (n[1] - m[1]) * t_ + 3), (m[0] + (n[0] - m[0]) * (t_ + .2) + q * 3, m[1] - dn + (n[1] - m[1]) * (t_ + .2)), (m[0] + (n[0] - m[0]) * (t_ + .42) - q * 2, m[1] - dn + (n[1] - m[1]) * (t_ + .42))], c_, w_) for t_ in (.1, .5) for c_, w_ in ((EMBER[0], 2.2), (EMBER[1], 1.2))]; [horn(F, [(m[0] + q * 6, m[1] - dn + 3 - i * 9, 4), (m[0] + q * (20 - i * 3), m[1] - dn + 11 - i * 9, .5)], BONE, 28) for i in range(2)]
        grab(F, OBSID, n[0], n[1] - dn, 14, 34, *((180 + q * 14, q, BONE, 1.25, .6) if k.r > .5 else (0, q, BONE, .85, .9))); F.g(36, soft=2, tex=T).ball(OBSID, q * 53, 128 - dn, 24, 16, a=-q * 18); [horn(F, [(q * (40 + i * 13), 138 - i * 4 - dn, 5.4), (q * (45 + i * 17), 156 - i * 5 - dn, 3.6), (q * (44 + i * 23), 172 - i * 9 - dn, .5)], BONE, 34 - i) for i in range(3)]
    with F.on(X, 136 - dn + 3 * k.r, 2 * k.j + mix(k, 2, -3, -2), 1.1):
        z = 56; d = 10 * k.r; [horn(F, [(q * 13, 38, 7.4), (q * 33, 45, 7), (q * 45, 62, 5), (q * 34, 84, .6)], OLD, z - 4, 1) for q in (-1, 1)]; [horn(F, [(q * 18, 24, 4.4), (q * 32, 24, 3.8), (q * 40, 12, .5)], OLD, z - 3, 1) for q in (-1, 1)]; F.g(z - 6, soft=2, tex=T).ball(OBSID, 0, 24, 25, 25)
        F.g(z + 1, soft=2).ball(BONES, 0, -7 - d, 12.4, 7).ball(BONES, -8.6, -1 - d * .7, 5, 8).ball(BONES, 8.6, -1 - d * .7, 5, 8); F.poly([(-12, 2), (12, 2), (10, -4 - d), (-10, -4 - d)], '1c040c'); k.r > .4 and flame(F, 0, -12, 16, 13); F.g(z + 3, soft=3.4).ball(BONES, 0, 28, 20, 18).limb(BONES, (0, 20, 14), (0, 8, 11)); [F.g(z + 4, soft=2).ball(BONES, q * 13, 14, 6, 4.6) for q in (-1, 1)]; [F.g(z + 14, soft=1.2).limb(BONES, *curve((q * 1.6, 23, 2), (q * 9, 28.6, 3), (q * 19, 33, 1.6), n=3)) for q in (-1, 1)]
        for q in (-1, 1): F.poly([(q * 2.6, 20), (q * 8, 26), (q * 17, 28.6), (q * 16, 19), (q * 9.6, 14.6), (q * 4, 15.6)], '1c040c'); F.poly([(q * 4.4, 19), (q * 8.4, 23.6), (q * 15, 25.6), (q * 14, 19.6), (q * 9, 16.6)], EMBER[0]); F.poly([(q * 6, 19.4), (q * 9, 22.6), (q * 14, 24), (q * 12.6, 19.8), (q * 9, 17.8)], EMBER[1]); F.dot(q * 10, 20.8, 1.9, EMBER[3]); F.dot(q * 8.4, 34.6, 3.0, '1c040c', 2.2); F.dot(q * 8.4, 34.6, 2.0, EMBER[1], 1.3); F.dot(q * 8.4, 34.6, .9, EMBER[3], .7)
        F.poly([(0, 14.6), (-3, 7.6), (-.6, 9), (.6, 9), (3, 7.6)], '1c040c'); [fang(F, -9.4 + i * 3.1, 3.4, -9.4 + i * 3.1, -3.4 - (i in (1, 5)) * 4, 1.6, ('6e5a48', 'f0e4bc', 'fffbe4')) for i in range(7)]; [fang(F, -7.8 + i * 3.1, -4.6 - d, -7.8 + i * 3.1, 1.2 - d + (i in (0, 5)) * 2.6, 1.5, ('6e5a48', 'e4d4a8', 'fff6d8')) for i in range(6)]; F.line([(-3, 45), (1, 39), (-2, 34)], EMBER[1], 1.0); F.line([(12, 42), (9, 37)], '5c4c50', .7)


# ---- all together ---------------------------------------------------------------------------------------------------------------------------------
LAMPS = {'SLIME_KING': ('c8ffb0', (.8, -.4)), 'GOBLIN_CHIEF': ('ff9a50', (.9, -.1)), 'BS001': ('ff9a70', (.85, -.35)), 'ORC_WARLORD': ('ff7a30', (.9, -.1)), 'BS002': ('ffc890', (.8, -.5)), 'ALPHA_WOLF': ('b8e0ff', (.75, -.6)), 'CURSED_ALPHA': ('ff80a0', (.75, -.6)), 'SKELETON_LORD': ('ffb060', (.9, -.1)), 'PHANTOM_KNIGHT': ('a0b0ff', (.8, -.5)), 'LICH': ('70ffb8', (.85, -.2)), 'BS003': ('ffc060', (.8, -.4)), 'BS004': ('e070ff', (.85, -.3)), 'BS005': ('a0ffe0', (.8, -.4)), 'ELDER_ELEMENTAL': ('a0d8ff', (.8, -.5)), 'ABYSS_LORD': ('ff7030', (.8, -.4))}
FOES = {'SLIME_KING': slime_king, 'GOBLIN_CHIEF': goblin_chief, 'BS001': goblin_king, 'ORC_WARLORD': orc_warlord, 'BS002': ogre, 'ALPHA_WOLF': lambda F, k: wolf(F, k, WOLF, WOLF_, ('1060b0', '30b8f0', 'c0f8ff')), 'CURSED_ALPHA': lambda F, k: wolf(F, k, FELL, FELL_, ('a00828', 'ff3048', 'ffc080'), True), 'SKELETON_LORD': skeleton_lord, 'PHANTOM_KNIGHT': phantom_knight, 'LICH': lich, 'BS003': dragon, 'BS004': demon_queen, 'BS005': ancient_titan, 'ELDER_ELEMENTAL': elder_elemental, 'ABYSS_LORD': abyss_lord}
MOOD = {'BS003': ((.92, .78, .80), (4, 0, 8)), 'ABYSS_LORD': ((.94, .80, .84), (8, 0, 4)), 'ORC_WARLORD': ((.96, .84, .82), (8, 2, 2)), 'BS001': ((.96, .84, .86), (8, 2, 8)), 'BS004': ((.88, .80, .98), (4, 0, 12)), 'CURSED_ALPHA': ((.92, .82, .98), (6, 0, 10)), 'ALPHA_WOLF': ((.86, .92, 1.0), (0, 2, 8)), 'SKELETON_LORD': ((.88, .90, .98), (0, 0, 6)),
        'PHANTOM_KNIGHT': ((.88, .86, 1.0), (2, 0, 10)), 'LICH': ((.86, .96, .92), (0, 4, 4)), 'BS002': ((.94, .92, .80), (4, 4, 0)), 'GOBLIN_CHIEF': ((.94, .84, .82), (6, 2, 4)), 'ELDER_ELEMENTAL': ((.90, .92, 1.0), (0, 0, 6)), 'BS005': ((.90, .96, .86), (0, 4, 2)), 'SLIME_KING': ((.90, .98, .90), (0, 4, 2))}            # the light of each place


def draw(name, i, k=1.0):
    rim, side = LAMPS[name]; F = Foe(Light(rim=rim, side=side, strength=.95, key=.74, amb=.27, brush=.05))
    with F.on(k=k): FOES[name](F, K(*FRAMES[i]))
    return vista.mood(F.fire(), *MOOD[name])
def fit(name): return min(1.0, ROOM / max(GY - draw(name, i).getbbox()[1] / D for i in (0, 3)))                       # standing quietly, all of it shows under the bar


def sheet(name):
    """All moments in rows of four, in cells of one size, and the cell in pixels of the stage: width, height, the foot from the left and from the top."""
    k = fit(name); got = [draw(name, i, k) for i in range(len(FRAMES))]; boxes = [im.getbbox() for im in got]; x0, y0, x1, y1 = (f(b[i] for b in boxes) // D * D for i, f in enumerate((min, min, max, max))); x1, y1 = x1 + D, y1 + D; w, h = x1 - x0, y1 - y0; out = Image.new('RGBA', (w * COLUMNS, h * (len(got) // COLUMNS)))
    for i, im in enumerate(got): out.paste(im.crop((x0, y0, x1, y1)), (i % COLUMNS * w, i // COLUMNS * h))
    a = out.getchannel('A'); cols = min(255, len(out.convert('RGB').getcolors(1 << 24))); p = out.convert('RGB').quantize(cols, method=Image.MEDIANCUT, kmeans=1, dither=0).convert('RGBA'); p.putalpha(a); p.paste((0, 0, 0, 0), None, a.point(lambda v: 0 if v else 255)); return p, (w // D, h // D, CX - x0 // D, GY - y0 // D)


BOARD = 'BS001', 'BS002', 'BS003', 'BS004', 'BS005'
def write(only=()):
    folder = os.path.join(kit.OUT, 'Boss'); lines = {}; path = os.path.join(folder, 'Boss.txt')
    if os.path.exists(path): lines = {q.split()[0]: q for q in open(path).read().splitlines()}
    names = list(only or BOARD)
    with Pool(4) as pool: done = pool.map(sheet, names, 1)
    for name, (im, cell) in zip(names, done): im.save(os.path.join(folder, name + '.bytes'), 'PNG', optimize=True); lines[name] = f'{name} {" ".join(map(str, cell))}'; print(name, im.size, cell)
    open(path, 'w').write('\n'.join(sorted(lines.values())) + '\n')


if __name__ == '__main__': write(sys.argv[1:])
