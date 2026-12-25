"""The two hands of the ring shot. A hand is bones with joints (lengths and bends of a real one) under one smooth skin, looked at from
above the near shoulder; so every frame of the movement is the same hand in another pose. couple.py gives them their colours.

render(kind, lady, frame, density) -> one byte for each drawn pixel: 0 for nothing, else material * 12 + tone + 1."""
import ctypes, math
import forge

FRAMES = 18                                                               # of each movement
BOX = {'take': (150, 30, 330, 190), 'give': (-110, 14, 390, 222)}         # left, top, width, height on the stage
LIGHT = (-.42, -.66, .62); PITCH = 38                                     # the eye looks down on the hands by this much
MATERIALS = ('skin', 'nail', 'pearl', 'cuff', 'gold', 'stone', 'lace', 'dress', 'coat', 'ribbon')      # in the order of forge.c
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
        s.palm += [s.bone(add(row(q[1]), (-5, 0, 1.6)), add(row(q[1]), (3, 0, 1.6)), 9.0 * w, 8.6 * w) for q in FINGERS]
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


class Sleeve:
    """Cloth round the arm: it begins `start` from the wrist and widens; edge, folds and frill shape it."""
    def __init__(s, hand, material, start, end, r, q, scallop=0, frill=0, folds=0, thick=3):
        s.a, s.d = add(hand.wrist, hand.axis, start), hand.axis; s.len, s.r, s.g, s.material, s.scallop, s.frill, s.folds, s.thick = end - start, r, (q - r) / (end - start), material, scallop, frill, folds, thick; s.u = unit(cross(s.d, (0, 0, 1))); s.v = cross(s.d, s.u)


class Scene:
    def __init__(s, hand, cloth=(), beads=(), rings=()): s.hand, s.cloth, s.beads, s.rings = hand, cloth, beads, rings


# ---- the drawing itself is done by forge.c -----------------------------------------------------------------------------------------
F, I = ctypes.c_float, ctypes.c_int; V = F * 3
class _Bone(ctypes.Structure): _fields_ = [('a', V), ('d', V), ('inv', F), ('r', F), ('g', F), ('chain', I)]
class _Cloth(ctypes.Structure): _fields_ = [(n, V) for n in 'aduv'] + [(n, F) for n in ('len', 'r', 'g', 'scallop', 'frill', 'folds', 'thick')] + [('mat', I)]
class _Bead(ctypes.Structure): _fields_ = [('at', V), ('r', F), ('mat', I)]
class _Band(ctypes.Structure): _fields_ = [(n, V) for n in ('at', 'd', 'up', 'side', 'stone')]
class _Nail(ctypes.Structure): _fields_ = [(n, V) for n in ('a', 'd', 'up', 'side')] + [('len', F), ('r', F)]
class _Knuckle(ctypes.Structure): _fields_ = [('at', V), ('d', V)]
class _Hand(ctypes.Structure): _fields_ = [('bones', ctypes.POINTER(_Bone)), ('cloth', ctypes.POINTER(_Cloth)), ('beads', ctypes.POINTER(_Bead)), ('bands', ctypes.POINTER(_Band)), ('nails', ctypes.POINTER(_Nail)), ('knuckles', ctypes.POINTER(_Knuckle))] + [(n, I) for n in ('nb', 'nc', 'nd', 'nr', 'nn', 'nk')] + [('light', V), ('girth', F), ('wire', F)]


def drawn(model, box, density, half=0):
    """{material * TONES + tone + 1 for every drawn pixel, 0 where there is nothing}, as bytes."""
    h = model.hand; bones, nails, knuckles = [], [], []; v = lambda p: V(*p)
    if h:
        for n, some in enumerate((h.palm, *(h.chains[k] for k in ('index', 'middle', 'ring', 'pinky', 'thumb')))): bones += [_Bone(v(p[:3]), v(p[3:6]), *p[6:9], n) for p in some]
        nails = [_Nail(v(a), v(d), v(up), v(cross(d, up)), length, r) for a, d, up, length, r in h.nails]; knuckles = [_Knuckle(v(j[2]), v(unit(add(j[2], j[1], -1)))) for j in (getattr(h, n) for n, *_ in FINGERS)] + [_Knuckle(v(j[3 - 1]), v(unit(add(j[2], j[1], -1)))) for j in (h.thumb,)]
    cloth = [_Cloth(v(c.a), v(c.d), v(c.u), v(c.v), c.len, c.r, c.g, c.scallop, c.frill, c.folds, c.thick, MATERIALS.index(c.material)) for c in model.cloth]; beads = [_Bead(v(at), r, MATERIALS.index(m)) for m, at, r in model.beads]; bands = [_Band(v(b.at), v(b.d), v(b.up), v(b.side), v(b.stone)) for b in model.rings]
    made = lambda kind, some: (kind * max(1, len(some)))(*some); W, H = round(box[2] * density), round(box[3] * density); mat, tone = (I * (W * H))(), (I * (W * H))()
    S = _Hand(made(_Bone, bones), made(_Cloth, cloth), made(_Bead, beads), made(_Band, bands), made(_Nail, nails), made(_Knuckle, knuckles), len(bones), len(cloth), len(beads), len(bands), len(nails), len(knuckles), v(unit(LIGHT)), *RING)
    forge.C.hands(ctypes.byref(S), W, H, F(box[0]), F(box[1]), F(density), half, forge.TONES, mat, tone); return bytes(0 if m < 0 else m * forge.TONES + t + 1 for m, t in zip(mat, tone))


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


def band_of(hand):
    a, b = hand.ring[0], hand.ring[1]; d = add(b, a, -1); return Band(add(a, d, .56), d)


def scene(kind, lady, frame):
    k = ease(frame / (FRAMES - 1)); hand = giving(lady, k) if kind == 'give' else taking(lady, k, kind == 'worn'); worn = [band_of(hand)] if kind == 'worn' else []; n = size_of(lady)[0]
    if lady:
        cloth = [Sleeve(hand, 'lace', 24 * n, 48 * n, 25 * n, 26.9 * n, scallop=5, frill=2.0), Sleeve(hand, 'ribbon', 40 * n, 47 * n, 28.6 * n, 29.4 * n, thick=6), Sleeve(hand, 'dress', 44 * n, 360, 28 * n, 66, folds=2.4, thick=5)]; beads = []
        if kind != 'give': u, v = times_all(hand, (0, 1, 0)), times_all(hand, (0, 0, 1)); m = add(hand.wrist, hand.axis, 7); beads = [('pearl', add(add(m, u, 22.4 * n * math.cos(a)), v, 15.4 * n * math.sin(a)), 3.0) for a in (i * math.tau / 28 for i in range(28))]
        return Scene(hand, cloth, beads, worn)
    c = Sleeve(hand, 'cuff', 22 * n, 80 * n, 24 * n, 25.4 * n, thick=4); s = Sleeve(hand, 'coat', 38 * n, 360, 28 * n, 56, folds=1.8, thick=5); up = unit((-.15, .30, 1))
    def on(cloth, t, out): m = add(cloth.a, cloth.d, t); q = unit(add(up, cloth.d, -dot(up, cloth.d))); return add(m, q, cloth.r + cloth.g * t + out)
    return Scene(hand, [c, s], [('gold', on(c, 9, .4), 3.6), ('gold', on(s, 12, .6), 3.8), ('gold', on(s, 25, .6), 3.8)], worn)


def render(kind, lady, frame, density): return drawn(scene(kind, lady, frame), BOX['give' if kind == 'give' else 'take'], density)


def render_ring(front, density):
    """The ring by itself while it is carried: the half before the finger or the one behind it. 60 by 60, its middle in the middle."""
    return drawn(Scene(None, rings=[Band((0, 0, 0), band_of(taking(True, 1)).d)]), (-30, -30, 60, 60), density, 1 if front else 2)
