"""Fine modelling for close-ups: the same lumps as in clay.py, but drawn by forge.c with true round normals, soft shadows, light from
behind along the edges and twelve tones to a colour, so that nothing looks like stairs. Needs a C compiler (clang or gcc) once.

    f = Fine(w, h, k)             a picture of w by h units, k pixels to a unit
    q = f.lump(z=3, tex=strands()) .limb(ramp, (x, y, r[, z]), ...) .ball(...) .slab(...)
    f.fire(light)                 leaves the picture in kit.im
"""
import array, ctypes, hashlib, math, os, subprocess, tempfile
from PIL import Image
import clay, kit
from kit import mix

HERE = os.path.dirname(os.path.abspath(__file__)); TONES = 12


class _Prim(ctypes.Structure): _fields_ = [(n, ctypes.c_int) for n in ('kind', 'ramp', 'chain', 'poly', 'count')] + [('a', ctypes.c_float * 14)]
class _Group(ctypes.Structure): _fields_ = [(n, ctypes.c_int) for n in ('first', 'count', 'tex')] + [(n, ctypes.c_float) for n in ('z', 'soft', 'gloss', 'amp', 'angle', 'lng', 'wide', 'seed', 'cx', 'cy', 'shine', 'matte', 'gain')]
class _Light(ctypes.Structure): _fields_ = [(n, ctypes.c_float) for n in ('lx', 'ly', 'lz', 'key', 'amb', 'rimx', 'rimy', 'rim', 'K', 'ink', 'brush', 'back', 'contact', 'shadow')] + [('tones', ctypes.c_int)]
class _Cell(ctypes.Structure): _fields_ = [(n, ctypes.c_float) for n in ('h', 'nx', 'ny', 'nz', 'u', 's', 'tx', 'ty', 'tz')] + [('ramp', ctypes.c_int)]


def _load(file='forge.c', exact=False):
    """exact: no short cuts in the arithmetic. Whoever makes noise out of the last digits of a sine sees the seams of its cells otherwise."""
    source = os.path.join(HERE, file); key = hashlib.sha1(open(source, 'rb').read()).hexdigest()[:12] + 'x' * exact; made = os.path.join(tempfile.gettempdir(), f'fm_{file[:-2]}_{key}.so')
    if not os.path.exists(made):
        part = f'{made}.{os.getpid()}'; subprocess.run([os.environ.get('CC', 'cc'), '-O3', *(('-ffp-contract=off',) if exact else ('-ffast-math',)), '-shared', '-fPIC', '-o', part, source, '-lm'], check=True); os.replace(part, made)
    return ctypes.CDLL(made)


C = _load()


# ---- surfaces --------------------------------------------------------------------------------------------------------------------------
class Tex:
    """What forge.c can draw by itself. Lengths in units of the picture."""
    def __init__(s, kind, amp=1.0, angle=0, long=5.0, wide=1.7, seed=0, at=(0, 0), shine=0.0): s.kind, s.amp, s.angle, s.long, s.wide, s.seed, s.at, s.shine = kind, amp, angle, long, wide, seed, at, shine


strands = lambda amp=1.0, fine=5.0, long=26, seed=0, shine=.34: Tex(2, amp, 0, long, fine, seed, shine=shine)      # hair combed along its lock
folds = lambda amp=1.0, angle=90, wide=7, long=30, seed=0: Tex(3, amp, angle, long, wide, seed)
hide = lambda amp=1.0, wide=5, long=9, seed=0: Tex(4, amp, 0, long, wide, seed)
plates = lambda amp=1.0, wide=5, high=4, angle=0, seed=0: Tex(5, amp, angle, high, wide, seed)
petals = lambda x, y, wide=2.4, amp=1.0, seed=0: Tex(6, amp, 0, 1, wide, seed, (x, y))
weave = lambda amp=.3, angle=0, long=4, wide=1.2, seed=0: Tex(7, amp, angle, long, wide, seed)
rock = lambda amp=1.0, wide=7, long=9, seed=0: Tex(8, amp, 0, long, wide, seed)


# ---- colours ---------------------------------------------------------------------------------------------------------------------------
def _lab(h):
    r, g, b = ((v / 12.92 if v <= .04045 else ((v + .055) / 1.055) ** 2.4) for v in (q / 255 for q in bytes.fromhex(h))); l, m, s = (abs(q) ** (1 / 3) for q in (.4122 * r + .5363 * g + .0515 * b, .2119 * r + .6807 * g + .1074 * b, .0883 * r + .2817 * g + .6300 * b))
    return .2105 * l + .7936 * m - .0041 * s, 1.9780 * l - 2.4286 * m + .4506 * s, .0259 * l + .7828 * m - .8087 * s


def _hex(p):
    L, a, b_ = p; l, m, s = (L + .3963 * a + .2158 * b_) ** 3, (L - .1056 * a - .0639 * b_) ** 3, (L - .0895 * a - 1.2915 * b_) ** 3; out = (4.0767 * l - 3.3077 * m + .2310 * s, -1.2685 * l + 2.6098 * m - .3413 * s, -.0042 * l - .7034 * m + 1.7076 * s)
    return '%02x%02x%02x' % tuple(round(255 * max(0, min(1, 12.92 * v if v <= .0031308 else 1.055 * max(0, v) ** (1 / 2.4) - .055))) for v in out)


def blend(a, b, t): return _hex(tuple(p + (q - p) * t for p, q in zip(_lab(a), _lab(b))))


_drawn = {}


def drawn_out(ramp, n=TONES):
    """A short ramp drawn out to n tones, evenly for the eye."""
    key = tuple(ramp), n
    if key not in _drawn:
        lab = [_lab(q) for q in ramp]; m = len(ramp) - 1; out = []
        for i in range(n): x = i / (n - 1) * m; k = min(m - 1, int(x)); t = x - k; out.append(_hex(tuple(p + (q - p) * t for p, q in zip(lab[k], lab[k + 1]))))
        _drawn[key] = out
    return _drawn[key]


class Dye:
    """A ramp that is chosen in the game. colours(rim colour) gives {(rim, tone): the painter's stand-in}."""
    def __init__(s, name, ramps, tint): s.name, s.ramps, s.tint = name, ramps, tint
    def table(s, rim): return [s.tint((s.name, r, t, rim), [lit(drawn_out(q)[t], rim, r) for q in s.ramps]) for r in range(3) for t in range(TONES)]


def lit(col, rim, level): return col if not level or not rim else blend(col, rim, .34 if level == 1 else .72)


class Light:
    def __init__(s, rim='ffd8a0', side=(.8, -.35), strength=1.0, key=.80, amb=.34, way=(-.50, -.66, .56), ink=.62, brush=.10, contact=.20, shadow=1.0, reach=0):
        s.rim, s.side, s.strength, s.key, s.amb, s.way, s.ink, s.brush, s.contact, s.shadow, s.reach = rim, side, strength, key, amb, way, ink, brush, contact, shadow, reach


class Lump(clay.Lump):
    def __init__(s, c, z=0, lit=0.0, gain=1.0, **k): clay.Lump.__init__(s, c, z, **k); s.lit, s.gain = lit, gain      # lit: how little the shade can do to it

    def limb(s, ramp, *pts, z=0):
        K, run, long = s.c.k, [], 0.0
        for p in pts:
            x, y = s.c.turn(p[0], p[1]); q = (x * K, y * K, (z + (p[3] if len(p) > 3 else 0)) * K, max(.35, p[2]) * K)
            if run: long += math.dist(run[-1][:3], q[:3])
            run.append((*q, long))
        s.parts.append((ramp, 'chain', run)); return s

    def slab(s, ramp, pts, z=0, rise=2.0, wide=None, belly=0.0, deep=0.0, tilt=(0, 0)):
        """rise is the height of the edge, wide how far it reaches in; belly swells the whole shape."""
        K = s.c.k; s.parts.append((ramp, 'slab', [(x * K, y * K) for x, y in (s.c.turn(*p) for p in pts)], z * K, rise * K, (wide or rise) * K, belly * K, deep * K, tilt)); return s


class Fine(clay.Clay):
    def __init__(s, w, h, k):
        s.k = k; kit.begin(round(w * k), round(h * k)); s.w, s.h, s.lumps, s.dots, s.after, s.turn, s.wall = w, h, [], [], [], clay.Turn(), None

    def lump(s, z=0, **k): g = Lump(s, z, **k); g.turn = s.turn; s.lumps.append(g); return g

    def fire(s, light=None):
        light = light or Light(); K, W, H = s.k, *kit.im.size; ramps, order, prims, points, groups = {}, [], [], [], []; chain = 0

        def of(ramp):
            key = id(ramp) if isinstance(ramp, Dye) else tuple(ramp)
            if key not in ramps: ramps[key] = len(order); order.append(ramp)
            return ramps[key]
        for g in s.lumps:
            first = len(prims)
            for q in g.parts:
                if q[1] == 'chain':
                    run = q[2]; chain += 1
                    if len(run) == 1: run = run * 2
                    for a, b in zip(run, run[1:]): prims.append((1, of(q[0]), chain, 0, 0, (*a[:4], *b[:4], a[4], b[4], g.flat)))
                elif q[1] == 'slab': _, _, pts, z, rise, wide, belly, deep, tilt = q if len(q) > 5 else (*q, q[4], 0, 0, (0, 0)); prims.append((2, of(q[0]), 0, len(points), len(pts), (z, rise, max(.5, wide), belly, deep, *tilt))); points += pts
                else: ramp, X, Y, rx, ry, z, rz, a = q; prims.append((0, of(ramp), 0, 0, 0, (X, Y, z, max(.4, rx), max(.4, ry), max(.3, rz), math.cos(a), math.sin(a))))
            t = g.tex if isinstance(g.tex, Tex) else None
            if t: x, y = g.turn(*t.at); groups.append((first, len(prims) - first, t.kind, g.z * K, g.soft * K, g.gloss, t.amp, math.radians(t.angle) + g.turn.angle, t.long * K, t.wide * (1 if t.kind == 2 else K), t.seed, x * K, y * K, t.shine, g.lit, g.gain))
            else: groups.append((first, len(prims) - first, 0, g.z * K, g.soft * K, g.gloss, 1, 0, 1, 1, 0, 0, 0, 0, g.lit, g.gain))
        P = (_Prim * max(1, len(prims)))()
        for i, (kind, ramp, ch, poly, n, a) in enumerate(prims): p = P[i]; p.kind, p.ramp, p.chain, p.poly, p.count = kind, ramp, ch, poly, n; p.a[:len(a)] = a
        G = (_Group * max(1, len(groups)))(*groups); pts = (ctypes.c_float * max(2, len(points) * 2))(*(v for p in points for v in p)); N = W * H; top, who, tone, rim, extra = (_Cell * N)(), (ctypes.c_int * N)(), (ctypes.c_int * N)(), (ctypes.c_int * N)(), (ctypes.c_float * N)()
        C.model(W, H, G, len(groups), P, pts, top, who)
        if s.wall: s.wall(W, H, top, who, of)                                          # a ground that is not made of lumps, such as the rock of crag.py
        by_hand = {n: g for n, g in enumerate(s.lumps) if (g.tex and not isinstance(g.tex, Tex)) or g.paint}
        if by_hand:
            for i, n in enumerate(who):
                g = by_hand.get(n)
                if not g: continue
                u, v = g.turn.back((i % W + .5) / K, (i // W + .5) / K)
                if g.tex and not isinstance(g.tex, Tex): extra[i] = g.tex(u, v)
                if g.paint and (r := g.paint(u, v)): top[i].ramp = of(r)
        m = math.hypot(*light.way); L = _Light(*(v / m for v in light.way), light.key, light.amb, *light.side, light.strength * 1.25, K, light.ink, light.brush, light.reach, light.contact, light.shadow, TONES)
        C.shade(W, H, top, who, G, extra, ctypes.byref(L), tone, rim); table = bytearray()
        for r in order:
            for col in (r.table(light.rim) if isinstance(r, Dye) else [lit(q, light.rim, n) for n in range(3) for q in drawn_out(r)]): table += bytes.fromhex(col) + b'\xff'
        out = ctypes.create_string_buffer(N * 4); C.colour(N, top, who, tone, rim, bytes(table), TONES, out); kit.im = Image.frombytes('RGBA', (W, H), out.raw); kit.d = kit.ImageDraw.Draw(kit.im); s.top, s.who = top, who
        for x, y, col, w, h in s.dots:
            if y is None: kit.l([(a * K, e * K) for a, e in x], col, round(w * K))
            else: kit.b(x * K, y * K, w * K, h * K, col)
        for paint in s.after: paint(kit.d, K)
