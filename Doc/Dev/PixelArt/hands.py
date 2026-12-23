"""The two hands of the ring shot. A hand is bones with joints (lengths and bends of a real one) under one smooth skin, looked at from
above the near shoulder; so every frame of the movement is the same hand in another pose. couple.py gives them their colours.

render(kind, lady, frame) -> {(x, y): (material, tone)}; tones of skin run 0..10, of everything else 0..5."""
import math

FRAMES = 18                                                               # of each movement
BOX = {'take': (150, 30, 330, 190), 'give': (-110, 14, 390, 222)}         # left, top, width, height on the stage
LIGHT = (-.42, -.66, .62); PITCH = 38                                     # the eye looks down on the hands by this much
RING = (12.6, 1.75)                                                       # its girth and the girth of the wire

# where a finger begins (along, towards the thumb, towards the back of the hand), its three bones, its girth at the four joints
FINGERS = (('index', (90, 25, 0), (45, 27, 19), (10.2, 8.9, 7.9, 6.3)), ('middle', (92, 6, 2), (49, 31, 20), (10.4, 9.1, 8.1, 6.5)), ('ring', (86, -12, 0), (46, 29, 20), (9.9, 8.6, 7.7, 6.2)), ('pinky', (77, -28, -5), (35, 20, 18), (8.8, 7.5, 6.8, 5.5)))
THUMB = ((20, 21, -8), (42, 33, 25), (13.0, 10.6, 9.8, 7.0))


def add(a, b, k=1): return a[0] + b[0] * k, a[1] + b[1] * k, a[2] + b[2] * k
def dot(a, b): return a[0] * b[0] + a[1] * b[1] + a[2] * b[2]
def cross(a, b): return a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]
def unit(a): m = math.sqrt(dot(a, a)) or 1; return a[0] / m, a[1] / m, a[2] / m
def rad(*q): return [math.radians(a) for a in q]


def spin(axis, degrees):
    c, s = math.cos(math.radians(degrees)), math.sin(math.radians(degrees))
    return {'x': ((1, 0, 0), (0, c, -s), (0, s, c)), 'y': ((c, 0, s), (0, 1, 0), (-s, 0, c)), 'z': ((c, -s, 0), (s, c, 0), (0, 0, 1))}[axis]


def times(m, v): return dot(m[0], v), dot(m[1], v), dot(m[2], v)


class Hand:
    """pose: finger -> (spread, bend, bend, bend); thumb -> (out, under, twist, bend, bend)."""
    def __init__(s, pose, turns, at, size=1.0, slim=1.0, wrist=(0, 0)):
        s.turns, s.at, s.size, s.slim, s.chains, s.nails = turns, at, size, slim, {}, []; thin = .55 + .45 * slim; row = lambda p: (p[0], p[1] * thin, p[2])
        for name, base, bones, girth in FINGERS:
            spread, *bends = rad(*pose[name]); along = (math.cos(spread), math.sin(spread), 0); p, a, joints = row(base), 0, [row(base)]
            for bone, bend in zip(bones, bends): a += bend; d = add(tuple(math.cos(a) * q for q in along), (0, 0, 1), -math.sin(a)); up = add(tuple(math.sin(a) * q for q in along), (0, 0, 1), math.cos(a)); p = add(p, d, bone); joints.append(p)
            s.chain(name, joints, girth, d, up)
        out, under, twist, b1, b2 = rad(*pose['thumb']); base, bones, girth = THUMB
        d = (math.cos(out) * math.cos(under), math.sin(out) * math.cos(under), -math.sin(under)); u = unit(add((0, 0, 1), d, -d[2])); v = cross(d, u); up = unit(add(tuple(math.cos(twist) * q for q in u), v, math.sin(twist))); p, joints = add(base, d, bones[0]), [base]
        joints.append(p)
        for bone, bend in zip(bones[1:], (b1, b2)): c, k = math.cos(bend), math.sin(bend); d, up = add(tuple(c * q for q in d), up, -k), add(tuple(c * q for q in up), d, k); p = add(p, d, bone); joints.append(p)
        s.chain('thumb', joints, girth, d, up)
        w = s.slim ** .5
        s.palm = [s.bone(row(a), row(b), r * w, q * w) for a, b, r, q in (((6, 13, -3), (88, 24, -3), 14, 11), ((4, 4, -2), (90, 6, -1), 14, 11.6), ((4, -5, -3), (84, -12, -3), 13.6, 11), ((6, -12, -5), (75, -27, -7), 13, 9.6), ((24, 14, -9), (70, 22, -9), 13, 10.5), ((20, -14, -9), (62, -26, -11), 12, 9.6))]
        s.palm += [s.bone(add(row(q[1]), (-2, 0, 2.8)), add(row(q[1]), (2, 0, 2.2)), 8.6 * w, 8.2 * w) for q in FINGERS]
        wx, wz = wrist; bend = unit((-math.cos(math.radians(wx)), math.sin(math.radians(wz)), math.sin(math.radians(wx)))); s.elbow = add((0, 0, -2), bend, 190); s.axis = unit(times_all(s, bend))
        s.palm += [s.bone(add((8, 0, -2), (0, 1, 0), q * 8), add(add((8, 0, -2), bend, 180), (0, 1, 0), q * 9), 12.6 * w, 16) for q in (-1, 1)]; s.wrist = s.place((0, 0, -2))

    def place(s, p): x, y, z = p; return add(s.at, tuple(q * s.size for q in times_all(s, (x, y, z))))

    def bone(s, a, b, r, q): return prim(s.place(a), s.place(b), r * s.size, q * s.size)

    def chain(s, name, joints, girth, d, up):
        g = [r * s.slim for r in girth]; s.chains[name] = [s.bone(joints[i], joints[i + 1], g[i], g[i + 1]) for i in range(3)]; setattr(s, name, [s.place(p) for p in joints]); s.nails.append((s.place(joints[2]), unit(times_all(s, d)), unit(times_all(s, up)), math.dist(joints[2], joints[3]) * s.size, g[3] * s.size))


def times_all(s, v):
    for m in s.turns: v = times(m, v)
    return v


def prim(a, b, r, q): d = add(b, a, -1); return a + d + (1 / (dot(d, d) or 1e-9), r, q - r)


def far(p, x, y, z):
    ax, ay, az, dx, dy, dz, inv, r, g = p; x -= ax; y -= ay; z -= az; t = (x * dx + y * dy + z * dz) * inv; t = 0 if t < 0 else 1 if t > 1 else t; x -= dx * t; y -= dy * t; z -= dz * t; return math.sqrt(x * x + y * y + z * z) - r - g * t


def blend(a, b, k): h = k - abs(a - b); m = a if a < b else b; return m - h * h / (4 * k) if h > 0 else m


class Sleeve:
    """Cloth round the arm: it begins `start` from the wrist and widens; edge, folds and frill shape it."""
    def __init__(s, hand, material, start, end, r, q, scallop=0, frill=0, folds=0, thick=3):
        s.a, s.d = add(hand.wrist, hand.axis, start), hand.axis; s.len, s.r, s.g, s.material, s.scallop, s.frill, s.folds, s.thick = end - start, r, (q - r) / (end - start), material, scallop, frill, folds, thick; s.u = unit(cross(s.d, (0, 0, 1))); s.v = cross(s.d, s.u)

    def at(s, x, y, z): p = (x - s.a[0], y - s.a[1], z - s.a[2]); t = dot(p, s.d); u, v = dot(p, s.u), dot(p, s.v); return t, math.atan2(v, u), math.hypot(u, v)

    def far(s, x, y, z):
        t, a, m = s.at(x, y, z)
        if m - s.r - s.g * t > 14 or t < -18: return max(m - s.r - s.g * t - 5, -t - 6)
        r = s.r + s.g * t
        if s.frill: r += s.frill * math.sin(a * 13 + .8 * math.sin(t * .4)) * max(0, 1 - t / 16)
        if s.folds: r += s.folds * math.sin(t * .115 + 1.3 * math.sin(a * 2 + t * .02)) * min(1, t / 20)
        edge = -t - s.scallop * abs(math.sin(a * 6.5)); wall = m - r; k = 3.0; h = k - abs(wall - edge); d = max(wall, edge) + (h * h / (4 * k) if h > 0 else 0)
        return max(d, r - s.thick - m, t - s.len) * .8


class Scene:
    def __init__(s, hand, cloth=(), beads=(), rings=()): s.hand, s.cloth, s.beads, s.rings = hand, cloth, beads, rings

    def near(s, x, y, reach):
        """Only what can matter round this spot."""
        def close(p): ax, ay, _, dx, dy, _, _, r, g = p; m = dx * dx + dy * dy; t = max(0, min(1, ((x - ax) * dx + (y - ay) * dy) / m)) if m else 0; return math.hypot(x - ax - dx * t, y - ay - dy * t) < max(r, r + g) + reach
        h = s.hand; return [p for p in h.palm if close(p)], [(n, [p for p in c if close(p)]) for n, c in h.chains.items() if any(close(p) for p in c)], [c for c in s.cloth if (t := (x - c.a[0]) * c.d[0] + (y - c.a[1]) * c.d[1]) > -reach - 12], [q for q in s.beads if math.hypot(x - q[1][0], y - q[1][1]) < q[2] + reach], [q for q in s.rings if math.hypot(x - q.at[0], y - q.at[1]) < 26 + reach]

    @staticmethod
    def far(some, x, y, z):
        palm, chains, cloth, beads, rings = some; d = 99.0
        for p in palm: d = blend(d, far(p, x, y, z), 11)
        out, what = d, 'skin'
        for n, c in chains:
            e = 99.0
            for p in c: e = blend(e, far(p, x, y, z), 2.2)
            e = blend(d, e, 15 if n == 'thumb' else 8)
            if e < out: out = e
        for c in cloth:
            e = c.far(x, y, z)
            if e < out: out, what = e, c.material
        for m, (a, b, c_), r in beads:
            e = math.sqrt((x - a) ** 2 + (y - b) ** 2 + (z - c_) ** 2) - r
            if e < out: out, what = e, m
        for b in rings:
            e, m = b.far(x, y, z)
            if e < out: out, what = e, m
        return out, what

    def look(s, x, y, some, below=None):
        """What is seen at a spot of the stage: (material, tone) or None."""
        z, f = 170.0 if below is None else below, s.far
        for _ in range(70):
            d, what = f(some, x, y, z)
            if d < .06: break
            z -= max(.25, d * .92)
            if z < -170: return None
        else: return None
        e = .7; q = [f(some, x + e * a, y + e * b, z + e * c)[0] for a, b, c in ((1, -1, -1), (-1, -1, 1), (-1, 1, -1), (1, 1, 1))]; n = unit((q[0] - q[1] - q[2] + q[3], -q[0] - q[1] + q[2] + q[3], -q[0] + q[1] - q[2] + q[3]))
        open_ = 0
        for k, w in ((3, .5), (7, .3), (13, .2)): open_ += w * max(0, min(1, f(some, x + n[0] * k, y + n[1] * k, z + n[2] * k)[0] / k))
        shade, t = 1.0, 3.5
        while t < 34:
            d = f(some, x + LIGHT[0] * t + n[0], y + LIGHT[1] * t + n[1], z + LIGHT[2] * t + n[2])[0]; shade = min(shade, .5 + 5 * d / t)
            if shade < .05: shade = 0; break
            t += max(2.2, d)
        key = max(0, dot(n, LIGHT)); glow = max(0, 1 - n[2]) ** 2.2 * max(0, .55 - n[1] * .6)
        v = (.17 + .20 * (.5 - n[1] * .5)) * (.35 + .65 * open_) + .66 * key * max(0, min(1, shade)) + .22 * glow
        return what, v, (x, y, z), n


def nail_at(hand, p, n):
    """0 none, 1 the plate, 2 its shine, 3 the free edge, 4 the skin round it."""
    for a, d, up, length, r in hand.nails:
        q = add(p, a, -1); t, h = dot(q, d), dot(q, up); side = dot(q, cross(d, up))
        if h < r * .1 or dot(n, up) < .05: continue
        u, w = (t - length - r * .02) / (r * 1.12), side / (r * .80); m = abs(u) ** 2.6 + abs(w) ** 2.6
        if m <= 1: return 3 if u > .66 else 2 if -.55 < u < .35 and -.55 < w < -.1 else 1
        if m <= 1.5 and u < .5: return 4
    return 0


def crease_at(hand, p, n):
    """The fine folds over the middle joints."""
    for name, *_ in FINGERS:
        j = getattr(hand, name); d = unit(add(j[2], j[1], -1)); q = add(p, j[2], -1); t = dot(q, d)
        if abs(t) < 4 and math.dist(p, j[2]) < 13 and n[2] > .25 and (abs(t - 1.6) < .55 or abs(t + 1.8) < .5) and abs(q[1] + q[0] * -d[1]) < 4.4: return True
    return False


def ease(k): k = max(0, min(1, k)); return k * k * (3 - 2 * k)
def between(a, b, k): return {n: tuple(p + (q - p) * k for p, q in zip(a[n], b[n])) for n in a}


# ---- the hand that is given the ring: it comes from the right, palm down ----------------------------------------------------------
EASE = {'index': (5, 14, 22, 11), 'middle': (1, 19, 26, 13), 'ring': (-3, 23, 28, 14), 'pinky': (-9, 27, 30, 15), 'thumb': (30, 24, 62, 14, 18)}
OFFER = {'index': (9, 2, 14, 7), 'middle': (4, 8, 17, 8), 'ring': (-2, 7, 6, 3), 'pinky': (-13, 25, 24, 12), 'thumb': (33, 18, 62, 10, 12)}
WORN = {'index': (6, 10, 20, 10), 'middle': (2, 15, 22, 11), 'ring': (-2, 7, 17, 9), 'pinky': (-9, 27, 26, 13), 'thumb': (31, 21, 62, 13, 16)}
# ---- the hero's hand: it comes from the left and holds the ring between thumb and first finger; then it lets go ---------------------
HOLD = {'index': (2, 40, 42, 16), 'middle': (-1, 40, 44, 22), 'ring': (-5, 36, 42, 20), 'pinky': (-12, 29, 38, 17), 'thumb': (28, 44, 20, 0, 10)}
FREE = {'index': (5, 24, 28, 12), 'middle': (0, 24, 27, 13), 'ring': (-6, 21, 26, 12), 'pinky': (-14, 16, 24, 11), 'thumb': (40, 40, 20, -8, 0)}
START = (192, 136, 0)                                                     # the middle of the ring before it is put on


def size_of(lady): return (1.12, .90) if lady else (1.16, 1.0)


def taking(lady, k, worn=False):
    size, slim = size_of(lady); return Hand(between(OFFER, WORN, k) if worn else between(EASE, OFFER, k), (spin('z', 180), spin('y', 5), spin('x', PITCH), spin('z', 1 if worn else 5 - 4 * k)), (390 if lady else 394.4, (127 if worn else 130 - 3 * k) - (0 if lady else .6), 0), size, slim, (10, 0))


def solve(make, start, miss):
    """The bends that bring a finger where it must be, as near to the wished ones as can be."""
    best, step = list(start), 6.0; cost = lambda q: miss(make(q)) + .004 * sum((a - b) ** 2 for a, b in zip(q, start)); c = cost(best)
    while step > .1:
        found = False
        for i in range(len(best)):
            for way in (step, -step):
                q = list(best); q[i] += way; e = cost(q)
                if e < c: best, c, found = q, e, True
        if not found: step /= 2
    return tuple(best)


grips = {}


def giving(lady, k):
    size, slim = size_of(lady); turns = (spin('x', 50), spin('y', 6), spin('z', -40)); hand = lambda pose, at=(0, 0, 0): Hand(pose, turns, at, size, slim, (26, 0))
    if lady not in grips:                                                 # thumb and finger close on the ring from below and from above, clear of the stone
        tip = lambda h, n: getattr(h, n)[3]; pad = {n: q[3][3] * slim * size - .8 for n, q in (('index', FINGERS[0]), ('thumb', (0, 0, 0, THUMB[2])))}; reach = RING[0] + RING[1]
        want = (4, -2 * reach - 5 - pad['index'] - pad['thumb'], -2); pose = lambda q: {**HOLD, 'index': q[:4], 'thumb': q[4:]}; q = solve(lambda q: hand(pose(q)), HOLD['index'] + HOLD['thumb'], lambda h: math.dist(add(tip(h, 'index'), tip(h, 'thumb'), -1), want))
        grips[lady] = pose(q), add(add(START, (2, -reach - 5 - pad['index'], 0)), tip(hand(pose(q)), 'index'), -1)
    pose, at = grips[lady]; return hand(between(pose, FREE, k), at)


class Band:
    """The ring round a finger, with its stone uppermost."""
    def __init__(s, at, along): s.at, s.d = at, unit(along); s.up = unit(add((0, -math.cos(math.radians(PITCH)), math.sin(math.radians(PITCH))), s.d, -dot((0, -math.cos(math.radians(PITCH)), math.sin(math.radians(PITCH))), s.d))); s.side = cross(s.d, s.up); s.stone = add(at, s.up, RING[0] + 3.4)

    def far(s, x, y, z):
        p = (x - s.at[0], y - s.at[1], z - s.at[2]); t = dot(p, s.d); m = math.hypot(dot(p, s.up), dot(p, s.side)); a, b = m - RING[0], t; d = math.hypot(a / 1.0, b / 1.25) - RING[1]
        q = add((x, y, z), s.stone, -1); u, v, w = abs(dot(q, s.d)), dot(q, s.up), abs(dot(q, s.side)); r = 5.4; e = max((u * .92 + w * .38) - r, (w * .92 + u * .38) - r, (u + w) * .707 - r, v - 2.2, (max(u, w) + max(0, -v) * 1.25) * .72 - r * .78); claw = min(math.dist((u, v, w), (4.0, .4, 3.0)), math.dist((u, v, w), (2.4, -3.0, 1.8))) - 1.15
        return min((d, 'gold'), (claw, 'gold'), (e, 'stone'))


def band_of(hand):
    a, b = hand.ring[0], hand.ring[1]; d = add(b, a, -1); return Band(add(a, d, .56), d)


def scene(kind, lady, frame):
    k = ease(frame / (FRAMES - 1)); hand = giving(lady, k) if kind == 'give' else taking(lady, k, kind == 'worn'); worn = [band_of(hand)] if kind == 'worn' else []; n = size_of(lady)[0]
    if lady:
        cloth = [Sleeve(hand, 'lace', 24 * n, 74 * n, 25 * n, 29 * n, scallop=5, frill=2.0), Sleeve(hand, 'ribbon', 40 * n, 47 * n, 28.6 * n, 29.4 * n, thick=6), Sleeve(hand, 'dress', 44 * n, 360, 28 * n, 66, folds=2.4, thick=5)]; beads = []
        if kind != 'give': u, v = times_all(hand, (0, 1, 0)), times_all(hand, (0, 0, 1)); m = add(hand.wrist, hand.axis, 7); beads = [('pearl', add(add(m, u, 22.4 * n * math.cos(a)), v, 15.4 * n * math.sin(a)), 3.0) for a in (i * math.tau / 28 for i in range(28))]
        return Scene(hand, cloth, beads, worn)
    c = Sleeve(hand, 'cuff', 22 * n, 80 * n, 24 * n, 25.4 * n, thick=4); s = Sleeve(hand, 'coat', 38 * n, 360, 28 * n, 56, folds=1.8, thick=5); up = unit((-.15, .30, 1))
    def on(cloth, t, out): m = add(cloth.a, cloth.d, t); q = unit(add(up, cloth.d, -dot(up, cloth.d))); return add(m, q, cloth.r + cloth.g * t + out)
    return Scene(hand, [c, s], [('gold', on(c, 9, .4), 3.6), ('gold', on(s, 12, .6), 3.8), ('gold', on(s, 25, .6), 3.8)], worn)


GAIN = {'skin': (-.7, 10.4), 'stone': (.6, 5.6), 'pearl': (.8, 5.6), 'gold': (.4, 6.0), 'cuff': (.6, 4.5), 'lace': (.7, 4.3), 'dress': (.3, 4.6), 'coat': (-.2, 4.6), 'ribbon': (.2, 5.0)}


def render(kind, lady, frame):
    model = scene(kind, lady, frame); left, top, w, h = BOX['give' if kind == 'give' else 'take']; tile, value, out = 10, {}, {}
    for ty in range(top, top + h, tile):
        for tx in range(left, left + w, tile):
            some = model.near(tx + tile / 2, ty + tile / 2, 26)
            if not any(some): continue
            for y in range(ty, min(top + h, ty + tile)):
                for x in range(tx, min(left + w, tx + tile)):
                    seen = model.look(x + .5, y + .5, some)
                    if seen: value[x, y] = seen
    for (x, y), (what, v, p, n) in value.items():
        lo, gain = GAIN[what]; t = lo + gain * v; top_tone = 10 if what == 'skin' else 5
        if what == 'skin':
            k = nail_at(model.hand, p, n)
            if k in (1, 2, 3): out[x, y] = 'nail', {1: 1 if v < .5 else 2, 2: 3, 3: 4}[k]; continue
            if k == 4: t -= 1.1
            elif crease_at(model.hand, p, n): t -= 1.2
        elif what in ('pearl', 'gold') and v > .74: t = 5
        elif what == 'lace' and (x * 2 + y) % 7 == 0 and (x - y) % 3 == 0: t -= 1
        out[x, y] = what, max(0, min(top_tone, round(t)))
    for _ in range(2):                                                    # no lone specks: colours stay in clusters
        for (x, y), (m, t) in list(out.items()):
            near = [out[q][1] for q in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)) if q in out and out[q][0] == m]
            if len(near) >= 3 and t not in near and m != 'nail': out[x, y] = m, max(set(near), key=near.count)
    return {(x - left, y - top): q for (x, y), q in out.items()}


def render_ring(front):
    """The ring by itself while it is carried: the half before the finger or the one behind it. 60 by 60, its middle in the middle."""
    ring = band_of(taking(True, 1)); ring = Band((0, 0, 0), ring.d); some = ([], [], [], [], [ring]); model = Scene(None, rings=[ring]); out = {}
    for y in range(-30, 30):
        for x in range(-30, 30):
            seen = model.look(x + .5, y + .5, some, None if front else 0.0)
            if seen and (seen[2][2] >= 0) == front: what, v, p, n = seen; lo, gain = GAIN[what]; out[x + 30, y + 30] = what, 5 if v > .74 else max(0, min(5, round(lo + gain * v - (0 if front else 1))))
    return out
