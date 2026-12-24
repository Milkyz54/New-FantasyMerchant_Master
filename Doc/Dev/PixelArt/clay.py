"""Soft modelling for animals and monsters. Shapes are round lumps with a real height, lit from the top left; forms are parted by
their own shade and by the shadow they throw on each other, so nothing needs a dark line round it."""
import math
from kit import *
import kit

LIGHT = (-.50, -.66, .56)
SCALE = 1                                                   # drawn pixels to one of the model; the bosses' close-ups are modelled larger


def _hash(i, j, s=0): v = math.sin(i * 127.1 + j * 311.7 + s * 74.7) * 43758.5453; return v - math.floor(v)


def noise(x, y, s=0):
    i, j = math.floor(x), math.floor(y); u, v = x - i, y - j; u, v = u * u * (3 - 2 * u), v * v * (3 - 2 * v)
    a, b_, c_, d_ = _hash(i, j, s), _hash(i + 1, j, s), _hash(i, j + 1, s), _hash(i + 1, j + 1, s); return (a + (b_ - a) * u) * (1 - v) + (c_ + (d_ - c_) * u) * v


def fur(amp=.55, angle=0, long=5.0, wide=1.7, seed=0):
    """Locks of hair lying along an angle (degrees)."""
    ca, sa = math.cos(math.radians(angle)), math.sin(math.radians(angle)); return lambda x, y: (noise((x * ca + y * sa) / long, (y * ca - x * sa) / wide, seed) - .5) * 2 * amp


def scales(amp=.6, w=4, h=3): return lambda x, y: amp if (x + (y // h) * (w // 2)) % w == 0 else amp * .5 if y % h == 0 else -amp * .25


class Lump:
    def __init__(s, clay, z=0, tex=None, paint=None, soft=1.6, gloss=0, flat=1.0): s.c, s.z, s.tex, s.paint, s.soft, s.gloss, s.flat, s.parts = clay, z, tex, paint, soft, gloss, flat, []

    def ball(s, ramp, x, y, rx, ry=None, z=0, rz=None, a=0):
        ry = ry or rx; t = s.c.turn; X, Y = t(x, y); K = s.c.k; s.parts.append((ramp, X * K, Y * K, rx * K, ry * K, z * K, (rz or min(rx, ry)) * s.flat * K, math.radians(a) + t.angle)); return s

    def limb(s, ramp, *pts, z=0):
        """A tapering tube through (x, y, radius) points."""
        for (x0, y0, r0), (x1, y1, r1) in zip(pts, pts[1:]):
            n = max(1, round(math.hypot(x1 - x0, y1 - y0) / .8 * max(1, s.c.k * .6)))
            for i in range(n + 1): k = i / n; s.ball(ramp, x0 + (x1 - x0) * k, y0 + (y1 - y0) * k, r0 + (r1 - r0) * k, z=z)
        return s

    def tuft(s, ramp, x, y, length, angle, r=1.6, z=0): a = math.radians(angle); return s.limb(ramp, (x, y, r), (x + math.cos(a) * length, y + math.sin(a) * length, .45), z=z)

    def slab(s, ramp, pts, z=0, rise=2.0):
        """A flat shape with a bevelled edge, for blades, ears, cloth and shell."""
        K = s.c.k; pts = [(x * K, y * K) for x, y in (s.c.turn(*p) for p in pts)]; s.parts.append((ramp, 'slab', pts, z * K, rise * K)); return s

    def field(s):
        """{pixel: (height, ramp)} of this lump."""
        W, H = round(s.c.w * s.c.k), round(s.c.h * s.c.k); soft = s.soft * s.c.k; out = {}
        for q in s.parts:
            if q[1] == 'slab': _slab(q, out, W, H, soft); continue
            ramp, X, Y, rx, ry, z, rz, a = q; ca, sa = math.cos(a), math.sin(a); ex, ey = math.hypot(rx * ca, ry * sa), math.hypot(rx * sa, ry * ca)
            for y in range(max(0, math.ceil(Y - ey)), min(H - 1, math.floor(Y + ey)) + 1):
                for x in range(max(0, math.ceil(X - ex)), min(W - 1, math.floor(X + ex)) + 1):
                    dx, dy = x - X, y - Y; u, v = (dx * ca + dy * sa) / rx, (dy * ca - dx * sa) / ry; m = 1 - u * u - v * v
                    if m < 0: continue
                    h = z + rz * math.sqrt(m); old = out.get((x, y))
                    if old is None: out[x, y] = (h, ramp)
                    else:
                        k = soft; t = max(0, k - abs(h - old[0])) / k if k else 0; out[x, y] = (max(h, old[0]) + t * t * k * .25, ramp if h > old[0] else old[1])
        return out


def _slab(q, out, W, H, soft):
    ramp, _, pts, z, rise = q; xs, ys = [p[0] for p in pts], [p[1] for p in pts]; n = len(pts)
    for y in range(max(0, math.floor(min(ys))), min(H - 1, math.ceil(max(ys))) + 1):
        for x in range(max(0, math.floor(min(xs))), min(W - 1, math.ceil(max(xs))) + 1):
            inside, near = False, 99
            for i in range(n):
                (ax, ay), (bx, by) = pts[i], pts[(i + 1) % n]
                if (ay > y) != (by > y) and x < (bx - ax) * (y - ay) / (by - ay) + ax: inside = not inside
                L = (bx - ax) ** 2 + (by - ay) ** 2; t = max(0, min(1, ((x - ax) * (bx - ax) + (y - ay) * (by - ay)) / L)) if L else 0; near = min(near, math.hypot(x - ax - t * (bx - ax), y - ay - t * (by - ay)))
            if not inside and near > .5: continue
            h = z + min(rise, near + .3) * .8; old = out.get((x, y))
            if old is None or h >= old[0]: out[x, y] = (h, ramp)


class Turn:
    def __init__(s): s.angle, s.px, s.py, s.dx, s.dy = 0, 0, 0, 0, 0

    def __call__(s, x, y): ca, sa = math.cos(s.angle), math.sin(s.angle); u, v = x - s.px, y - s.py; return s.px + u * ca - v * sa + s.dx, s.py + u * sa + v * ca + s.dy

    def back(s, x, y): ca, sa = math.cos(s.angle), math.sin(s.angle); u, v = x - s.dx - s.px, y - s.dy - s.py; return s.px + u * ca + v * sa, s.py - u * sa + v * ca


class Clay:
    def __init__(s, w, h): s.k = SCALE; begin(round(w * s.k), round(h * s.k)); s.w, s.h, s.lumps, s.dots, s.after, s.turn = w, h, [], [], [], Turn()

    def pose(s, degrees, px, py, dx=0, dy=0): s.turn = Turn(); s.turn.angle, s.turn.px, s.turn.py, s.turn.dx, s.turn.dy = math.radians(degrees), px, py, dx, dy

    def lump(s, z=0, **k): g = Lump(s, z, **k); g.turn = s.turn; s.lumps.append(g); return g

    def mark(s, x, y, col, w=1, h=1):
        """Crisp pixels on top of everything: eyes, teeth, seams. Placed by the middle."""
        X, Y = s.turn(x + (w - 1) / 2, y + (h - 1) / 2); q = round(math.degrees(s.turn.angle) / 90) % 2
        if q: w, h = h, w
        s.dots.append((round(X - (w - 1) / 2), round(Y - (h - 1) / 2), col, w, h))

    def line(s, pts, col, w=1): s.dots.append(([s.turn(*p) for p in pts], None, col, w, 0))

    def fire(s):
        """Lights the model and puts it in the picture."""
        top, K = {}, s.k
        for g in s.lumps:
            f = g.field()
            for p, (h, r) in f.items():
                if p not in top or h + g.z * K > top[p][0]: top[p] = (h + g.z * K, r, g, f)
        tone = {}
        for (x, y), (z, ramp, g, f) in top.items():
            h = f[x, y][0]; q = lambda a, e: f.get((x + a, y + e), (h - 1.5,))[0]; nx, ny = (q(-1, 0) - q(1, 0)) / 2, (q(0, -1) - q(0, 1)) / 2; m = math.sqrt(nx * nx + ny * ny + 1); lit = (nx * LIGHT[0] + ny * LIGHT[1] + LIGHT[2]) / m
            u, v = g.turn.back(x / K, y / K); t = .92 + 3.85 * max(0, lit) + .35 * min(0, lit)
            if g.gloss: t += g.gloss * max(0, lit - .8) * 6
            for k in (1, 2, 3, 5):
                a = top.get((round(x - .6 * k * K), round(y - .8 * k * K)))
                if a and a[2] is not g and a[0] > z + (k * .8 + .4) * K: t -= .95 if k < 5 else .5; break
            if any((a := top.get((x + i, y + j))) and a[2] is not g and a[0] > z + 1.2 * K for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))): t -= .55
            if g.paint: ramp = g.paint(u, v) or ramp
            if g.tex: t += g.tex(u, v)
            tone[x, y] = [max(1, min(5, round(t))) if t > .55 else 0, ramp]
        for _ in range(2):                                       # no lone specks: colours stay in clusters
            for (x, y), (k, r) in list(tone.items()):
                near = [tone[p][0] for p in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)) if p in tone and tone[p][1] is r]
                if len(near) >= 3 and k not in near: tone[x, y][0] = max(set(near), key=near.count)
        px = kit.im.load()
        for (x, y), (k, r) in tone.items(): px[x, y] = tuple(bytes.fromhex(r[k])) + (255,)
        for x, y, col, w, h in s.dots:
            if y is None: l([(a * K, e * K) for a, e in x], col, round(w * K))
            else: b(x * K, y * K, w * K, h * K, col)
        for paint in s.after: paint(kit.d, K)


# One leg's round while it walks: how far ahead of the body the foot is and how high off the ground. The other leg is half a round behind.
GAIT = ((1, 0), (.6, 0), (0, 0), (-.6, 0), (-1, .3), (-.8, .7), (0, 1), (.8, .7)); STEPS = tuple(str(10 + i) for i in range(len(GAIT)))


def frame(pose): return int(pose) if pose.isdigit() else 0


def tread(f, leads, far, high):
    """Where a foot is, and its lift. leads: it belongs to the leg, or the pair of legs, that goes first."""
    if f < 10: d = {2: far, 3: -far}.get(f, 0) * (1 if leads else -1); return d, high if d > 0 else 0
    d, e = GAIT[(f - 10 + (0 if leads else 4)) % 8]; return d * far, e * high


def dip(f):
    """0 to 1: how far the body has sunk with its breath, or between two steps."""
    return f % 2 if f < 10 else (1 + math.cos(math.pi * (f - 10) / 2)) / 2


def hover(f, four):
    """How low something in the air hangs: one of four, or a whole smooth sway while it moves."""
    return four[f] if f < 10 else max(four) * (1 - math.cos(math.pi * (f - 10) / 4)) / 2


def wave_at(f, late, still):
    """-1 to 1: cloth or a tail that waves once in every whole walk; still is what it does standing."""
    return still if f < 10 else math.sin((f - 10) * math.pi / 4 + late)


def spirit(im, name, foot):
    """The white soul of a figure: the same shape in pale light, thinning to a wisp below."""
    src = im.convert('RGBA'); w, h = src.size; p = src.load(); box = [(x, y) for y in range(h) for x in range(w) if p[x, y][3] > 200]
    if not box: return
    x0, x1, y0, y1 = min(q[0] for q in box), max(q[0] for q in box), min(q[1] for q in box), max(q[1] for q in box); mid = (x0 + x1) / 2; tail = y0 + (y1 - y0) * .58; pale = ('5f8be0', '9cc2fa', 'd4e8ff', 'f2f9ff', 'ffffff')
    for f in range(2):
        begin(w, h + 4); q = kit.im.load()
        for y in range(y0, y1 + 1):
            k = max(0, (y - tail) / (y1 - tail + 1)); thin = 1 - .82 * k; sway = math.sin(y * .42 + f * math.pi) * 3.2 * k
            for x in range(w):
                u = mid + (x - mid - sway) / thin; a, e = int(round(u)), y
                if not (0 <= a < w) or p[a, e][3] <= 200: continue
                r, g, b_, _ = p[a, e]; v = (.3 * r + .59 * g + .11 * b_) / 255; rim = any(not (0 <= a + i < w and 0 <= e + j < h) or p[a + i, e + j][3] <= 200 for i, j in ((1, 0), (-1, 0), (0, -1)))
                c_ = pale[4 if rim else 0 if v < .16 else 2 if v < .42 else 3 if v < .7 else 4]; q[x, y] = tuple(bytes.fromhex(c_)) + (round((250 if rim else 226) * (1 - k * .7)),)
        lamp(mid, (y0 + y1) / 2, round((y1 - y0) * .9), 'w'); keep(f'{name}_soul-{f}', round(mid), foot)
