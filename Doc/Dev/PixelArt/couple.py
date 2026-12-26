"""The wedding couple, large: the merchant in every haircut and the nine people who can say yes, in suit and gown. Modelled with
forge.py, two drawn pixels to one of the stage. What the player chose (skin, hair, shirt) is painted in numbered colours, which
World/WeddingLook replaces in the game. Every person is one picture:

    standing, eyes open | standing, eyes shut

The head is round: it can turn, nod and lean, so kiss.py moves the same people. Their hands with the ring are in hands.py.
    f = towards the nose, y = down, s = towards the far cheek; a turn of 0 looks at us, 90 looks to the right
"""
import io, math, os, random, struct
from multiprocessing import Pool
from PIL import Image, ImageDraw
import finish, folk, hands, kit, merchant
from clay import noise
from forge import Dye, Fine, Light, blend, drawn_out, folds, hide, petals, strands, weave
from kit import mix

OUT = os.path.join(kit.OUT, 'Wedding')
SW, SH, K = 180, 190, .5                                                 # one figure on the stage, and drawn pixels to one of the stage
MW, MH = round(SW * K), round(SH * K)
SHEET = (MW * 2, MH)
def grown(im, n=2): return im.resize((im.width * n, im.height * n), Image.NEAREST)          # every drawn dot is a square of two by two on the stage, about as coarse as the small figures
SUN = Light(rim='ffd49a', side=(.86, -.30), strength=1.0, key=.82, amb=.36, brush=.035)
DRESS = '8c80a8 b4a8c4 d8cedc f0e8ec fcf8f4 ffffff'.split(); LACE = 'a094b8 ccc0d2 e8dee6 faf4f2 ffffff ffffff'.split(); TULLE = '9c90b4 c4b8d0 e0d6e2 f4eef0 fefaf8 ffffff'.split()
NAVY = '080a1a 131934 222c52 354474 4e629c 7e98cc'.split(); SATIN = '0c1024 1c2446 34447a 566ca8 8ca6d8 d4e4ff'.split(); PALE = '8a8498 b0a8b4 d2ccd0 ebe6e4 faf6f0 ffffff'.split(); GOLD = '5a3010 94601c cc9430 f0c050 ffe28a fff8d0'.split(); PEARL = '9890a8 c4bcc8 e4dcdc f6f0ea ffffff ffffff'.split()
GEM = '1c3a7c 2e68b8 58a4e8 9cd8fc dcf6ff ffffff'.split(); ROSES = ('5a1030 962444 cc4866 f07c92 ffb0ba ffe4e4'.split(), 'a06468 cc9296 eebabc fcdcd8 fff0ea ffffff'.split(), '8a5028 c08040 eab068 fcd494 fff0c4 fffbe8'.split()); LEAFY = '10301e 1e4c2c 34703c 559a4c 8cc466 c8e890'.split()
SPOUSES = {'puri': (0, 'ee7ab0', 'wavy', 'c0509a', 'f08ab8', 1), 'marisa': (2, '6a3f9e', 'long', 'a050d0', '8a5ac0', 1), 'marin': (1, 'e08a3a', 'twin', '3fa0c0', '3f9fc8', 1), 'namisa': (1, 'd98a5a', 'bob', '8a5a2a', 'e08868', 1),
           'ayumi': (0, 'eeb0c4', 'bun', 'b05a7a', 'd8708c', 1), 'astra': (3, 'd49038', 'curly', '7a9a3a', 'c08a2a', 0), 'rawin': (1, 'eebe4a', 'short', '5a8a3a', 'd8842e', 0), 'set': (0, '3f8fb8', 'swept', '3f7fc8', '3f6f9f', 0), 'mawinie': (2, '2f7a68', 'bun', '3f9a8a', '2f7f80', 1)}

# ---- the player's colours: a stand-in for each, and what it becomes for the ten choices ----------------------------------------
stand_in, numbers, known = {}, [], {}


def tint(kind, tone, colours):
    """A colour that is different for every choice; returns the hex the painter uses for it."""
    if (kind, tone) in known: return known[kind, tone]
    n = len(numbers); key = '%02x%02x03' % (252 + (n >> 8), n & 255); stand_in[tuple(bytes.fromhex(key))] = n; numbers.append((kind, ['%02x%02x%02x' % finish.grade(tuple(bytes.fromhex(q))) for q in colours])); known[kind, tone] = key; return key


def dye(name, kind, ramps):
    q = Dye(name, ramps, lambda what, colours: tint(kind, what, colours)); q.table(SUN.rim); return q


def locks(q):
    """Hair keeps its own hue up into the light, and goes a little cool in the shade."""
    t = folk.tones(q); return [mix(t[0], '140a1e', .25), t[1], mix(t[2], q, .3), q, blend(q, 'fff0e0', .30), blend(q, 'fff6e8', .58)]
def soft(q): return [mix(q[0], '6a2038', .25), q[1], q[2], q[3], q[4], mix(q[5], 'ffffff', .2)]                       # skin: warm in the shade
def flush(q, t): return [mix(a, b_, t) for a, b_ in zip(soft(q), ('7a1c34', 'b43c50', 'e0626c', 'f88484', 'ffa49c', 'ffc4b8'))]
def lips(q): return [mix(a, b_, .46) for a, b_ in zip(soft(q), ('5a1028', '8a2040', 'b83c58', 'd85870', 'f08890', 'ffc4c4'))]


SKINS = [q if isinstance(q, list) else folk.SKIN[q] for q in merchant.SKINS]
SKIN_, FLUSH_, GLOW_, LIPS_ = dye('skin', 'skin', [soft(q) for q in SKINS]), dye('flush', 'skin', [flush(q, .22) for q in SKINS]), dye('glow', 'skin', [flush(q, .42) for q in SKINS]), dye('lips', 'skin', [lips(q) for q in SKINS])
HAIR_ = dye('hair', 'hair', [locks(q) for q in merchant.HAIRS]); SHIRT_ = dye('shirt', 'shirt', [folk.tones(q) for q in merchant.SHIRTS]); BROW_ = tint('hair', 'brow', [mix(q, '1c0c14', .55) for q in merchant.HAIRS]); LINE_ = tint('skin', 'line', [mix(q[1], 'a02038', .55) for q in SKINS]); FOLD_ = tint('skin', 'fold', [mix(q[1], '7a2838', .3) for q in SKINS]); GLEAM_ = tint('skin', 'gleam', [mix(q[5], 'ffffff', .6) for q in SKINS])


BLUSH_ = tint('skin', 'blush', [flush(q, .55)[3] for q in SKINS])
SHORN_ = dye('shorn', 'hair', [[q[max(0, n - 1)] for n in range(6)] for q in map(locks, merchant.HAIRS)])                                 # every number is given out here, before the painters part


class Look:
    """Everything that tells one person from another."""
    def __init__(s, skin, hair, style, eyes, accent, lady, mine=False):
        s.style, s.lady, s.mine, s.eyes = style, bool(lady), mine, folk.tones(eyes)
        if mine: s.skin, s.flush, s.glow, s.lips, s.hair, s.accent, s.brow, s.line, s.fold, s.gleam, s.blush = SKIN_, FLUSH_, GLOW_, LIPS_, HAIR_, SHIRT_, BROW_, LINE_, FOLD_, GLEAM_, BLUSH_
        else: q = folk.SKIN[skin]; s.skin, s.flush, s.glow, s.lips, s.hair, s.accent, s.brow, s.line, s.fold, s.gleam, s.blush = soft(q), flush(q, .22), flush(q, .42), lips(q), locks(hair), folk.tones(accent), mix(hair, '1c0c14', .55), mix(q[1], 'a02038', .55), mix(q[1], '7a2838', .3), mix(q[5], 'ffffff', .6), flush(q, .55)[3]


clip1 = lambda v: max(0.0, min(1.0, v))
def ease(t): t = clip1(t); return t * t * (3 - 2 * t)


def curve(*pts, n=6):
    """A smooth way through the points; every number of a point bends along."""
    out = []; P = [pts[0], *pts, pts[-1]]
    for a, b_, c, d in zip(P, P[1:], P[2:], P[3:]): out += [tuple(.5 * (2 * q + (r - p) * t + (2 * p - 5 * q + 4 * r - s) * t * t + (3 * q - p - 3 * r + s) * t ** 3) for p, q, r, s in zip(a, b_, c, d)) for t in (i / n for i in range(n))]
    return out + [pts[-1]]


# ---- the head --------------------------------------------------------------------------------------------------------------------------
class Head:
    """Places points of the head on the picture, in units. The neck is the hinge."""
    CX, CY, HINGE = 82, 67, 27

    def __init__(s, clay, ox, oy, turn=44, nod=0, roll=0, x=0, y=0, eyes=1.0, smile=1.0, pout=0.0):
        s.c, s.ox, s.oy = clay, ox, oy; s.t, s.n, s.r = (math.radians(v) for v in (turn, nod, roll)); s.x, s.y, s.turn, s.eyes, s.smile, s.pout = s.CX + x, s.CY + y, turn, eyes, smile, pout

    def spin(s, f, y, a):
        """A direction of the head, seen from the front of the picture: (right, down, towards us)."""
        y, a = y * math.cos(s.r) - a * math.sin(s.r), y * math.sin(s.r) + a * math.cos(s.r); f, y = f * math.cos(s.n) - y * math.sin(s.n), f * math.sin(s.n) + y * math.cos(s.n)
        return f * math.sin(s.t) + a * math.cos(s.t), y, f * math.cos(s.t) - a * math.sin(s.t)

    def at(s, f, y, a=0): x, y, z = s.spin(f, y - s.HINGE, a); return s.ox + s.x + x, s.oy + s.y + s.HINGE + y, z

    def on(s, azimuth, y, r=32, f0=-1, y0=-4):
        """On the skin: azimuth in degrees from the nose, minus on the near side."""
        a = math.radians(azimuth); q = math.sqrt(max(0, r * r - (y - y0) ** 2)); return f0 + q * math.cos(a), y, q * math.sin(a)

    def facing(s, azimuth, y=0): a = math.radians(azimuth); return s.spin(math.cos(a) * .97, y, math.sin(a) * .97)[2]
    def ball(s, lump, ramp, f, y, a, r, ry=None, flat=1.0): X, Y, z = s.at(f, y, a); lump.ball(ramp, X, Y, r, ry or r, z=z * flat, rz=r / lump.flat * flat if lump.flat else r); return lump
    def tube(s, lump, ramp, pts): lump.limb(ramp, *[(X, Y, r, z) for (X, Y, z), r in ((s.at(*p[:3]), p[3]) for p in pts)]); return lump


SHELL = 34.6


def lock(h, ramp, azimuth, tip, wide=7.4, seed=0, crown=(-7, 0), out=0.0, wave=0.0, sweep=0.0, lift=0.0, z=0.0, rows=16, fine=3.4, shine=.46, end=.10):
    """One lock from the crown over the skull at an azimuth (0 = over the nose, minus = near side); below the ear it hangs."""
    a0 = math.radians(azimuth); pts = []; low = max(tip, -SHELL + 3); length = low + SHELL
    for i in range(rows):
        t = i / (rows - 1); y = -SHELL + 2.2 * (1 - t) ** 3 + length * t ** 1.35; a = a0 + math.radians(sweep) * t * t
        q = math.sqrt(max(0, SHELL ** 2 - min(0, y) ** 2)) if y < 0 else SHELL * (1 - .10 * min(1, y / 50)); q += out * t + lift * math.sin(t * math.pi) + (wave * math.sin(t * 9 + seed) if wave else 0); g = max(0, 1 - t * 2.4)
        pts.append((-3 + math.cos(a) * q * (1 - g) + crown[0] * g, y - 4 - lift * .5 * math.sin(t * math.pi), math.sin(a) * q * (1 - g) + crown[1] * g, wide * (.86 + .3 * math.sin(t * math.pi * .8)) * (1 if t < .5 else max(end, 1 - ((t - .5) / .5) ** 1.7))))
    h.tube(h.c.lump(z=z, tex=strands(.95, fine, 40, seed, shine), flat=.80, gain=.84), ramp, pts)


def scalp(h, ramp, r=24.0, ball=9.6, low=0):
    g = h.c.lump(flat=.8, soft=8, gain=.62)
    for i in range(11):
        p = 6 + i * 13; n = max(1, round(math.sin(math.radians(p)) * 17))
        for j in range(n):
            a = j / n * 360 - 180; edge = 50 + 46 * ease((abs(a) - 46) / 50) + 22 * ease((abs(a) - 105) / 40) + low
            if p <= edge: h.ball(g, ramp, -3 + r * math.sin(math.radians(p)) * math.cos(math.radians(a)), -5 - r * math.cos(math.radians(p)), r * math.sin(math.radians(p)) * math.sin(math.radians(a)), ball)


FRINGE = {'short': [(-70, 6), (-55, 0), (-40, 3), (-25, -3), (-9, 4), (8, -3), (24, 2), (40, -2), (56, 3)], 'spiky': [(-68, 5), (-52, -3), (-36, 4), (-18, -5), (-2, 5), (15, -5), (32, 3), (50, -2)],
          'swept': [(-80, 12), (-66, 8), (-51, 9), (-36, 6), (-21, 4), (-5, 0), (12, -5), (30, -9), (48, -8)], 'ragged': [(-82, 17), (-68, 5), (-54, 14), (-40, 3), (-25, 12), (-10, 0), (7, 9), (24, -4), (44, 4)],
          'part': [(-78, 14), (-64, 8), (-49, 1), (-34, -7), (-19, -13), (24, -9), (40, -1), (56, 8)],
          'bob': [(-72, 9), (-57, 1), (-42, 4), (-27, 0), (-12, 5), (4, 0), (20, 4), (36, 0), (54, 6)], 'long': [(-76, 14), (-62, 7), (-47, 1), (-32, -4), (-16, -8), (0, -2), (17, 4), (34, 1), (54, 10)]}


def hair(h, q):
    st = q.style; kind = {'twin': 'bob', 'bun': 'bob', 'wavy': 'long'}.get(st, st); ramp = q.hair; f = h.c
    if kind == 'mohawk':
        shorn = Shorn(ramp); scalp(h, shorn, 25.6, 9.4)
        for i in range(15):
            p = math.radians(-46 + i * 10.7); a, y = -3 + 33 * -math.sin(p), -5 - 33 * math.cos(p); d = 18 + 5 * math.sin(i / 14 * math.pi) + i % 3; u, v = -math.sin(p + .34), -math.cos(p + .34); h.tube(f.lump(z=i % 2, tex=strands(1.1, 5, 20, i, .4), flat=.8), ramp, curve((a, y, 0, 7.4), (a + u * d * .5, y + v * d * .5, (i % 3 - 1) * 2, 6.6), (a + u * d - 3, y + v * d, (i % 3 - 1) * 4, .7)))
        for i in range(6): lock(h, ramp, -14 + i * 6, -20 + abs(i - 2) * 2, 4.8, i)
        return
    if kind == 'curly':
        scalp(h, ramp); golden = 2.39996
        for i in range(190):
            y = 1 - (i + .5) / 190 * 1.72; r = math.sqrt(max(0, 1 - y * y)); a = i * golden; c, s = math.cos(a) * r, math.sin(a) * r; az = abs(math.degrees(math.atan2(s, c))); edge = .46 - .78 * ease((az - 46) / 56) - .34 * ease((az - 110) / 40)
            if y < edge or h.spin(c, -y, s)[2] < -.55: continue
            R = 36 + i % 3 * 1.6; e = 5.8 + i * 7 % 5 * .5; X, Y, Z = h.at(-3 + c * R, -5 - y * R, s * R); w = 1 if i % 2 else -1; g = f.lump(z=i % 4 * .5, tex=strands(.9, 3.4, 14, i, .4), flat=.9)       # a ringlet, wound twice
            g.limb(ramp, *[(X + math.cos(k * .62 * w + i) * e * (1 - k * .056), Y + math.sin(k * .62 * w + i) * e * (1 - k * .056), 2.9 - k * .07, Z + k * .16) for k in range(17)])
        return
    scalp(h, ramp); low = {'long': 88, 'wavy': 84, 'bob': 30, 'twin': 15, 'bun': 14}.get(st, 28); near = {'long': 62, 'wavy': 58, 'bob': 25, 'twin': 21, 'bun': 24}.get(st, 4); wave = 1.9 if st == 'wavy' else 0
    m = 17 if low > 29 else 25
    for i in range(m):                                                    # the back, from ear to ear, and thinner locks over it
        a = 98 + i * 164.8 / (m - 1); lock(h, ramp, a if a <= 180 else a - 360, low - 24 * abs(i / (m - 1) - .5) * 2 * (.4 if low > 40 else .22) - i % 2 * 4, (8.4 if low > 40 else 7.4 if low > 29 else 6.4) - i % 2, 20 + i, out=(3 if low > 40 else 1.5 if st == 'bob' else -2.2) + i % 3 * .5, wave=wave, z=i % 2 * .7, end=.1)
    for i, a in enumerate((-84, -95, 84, 95)): lock(h, ramp, a, near - (0 if i % 2 else 5) if near > 10 else (0, 24, 0, 24)[i], 6.2 if near > 10 else 7, 40 + i, out=1.6 if near > 10 else 0, wave=wave * .7, z=.6)
    if near > 10: [lock(h, ramp, a, near - 14 - i * 5, 3.2, 60 + i, out=2.6, wave=wave * .8, z=1.8, fine=3) for i, a in enumerate((-78, -90, 79))]
    if near < 10: [lock(h, ramp, side * a, tip, 5.0, 50 + a, out=1.0, z=1.0) for side in (-1, 1) for a, tip in ((72, 9), (80, 15 if q.lady else 12))]
    crown = {'part': (-4, 9), 'long': (-5, 7), 'swept': (-6, 13), 'ragged': (-6, 9)}.get(kind, (-7, 0))
    for i, (a, tip) in enumerate(FRINGE[kind]):
        lock(h, ramp, a, tip, 8.4 if kind != 'swept' else 8.8, i, crown, out=2.4, sweep=-16 if kind in ('swept', 'ragged') else 0, lift=2.2 if kind in ('part', 'swept') else 1.2, z=1.2 + i % 3 * .7)
        if i % 2: lock(h, ramp, a + 6, tip + 1.5, 3.6, 70 + i, crown, out=3.2, sweep=-16 if kind in ('swept', 'ragged') else 4, lift=2.6, z=3.2, fine=2)      # a thin strand of its own
    if kind in ('spiky', 'ragged'):
        for i in range(30):
            y = .98 - i / 30 * .95; r = math.sqrt(1 - y * y); a = i * 2.39996; c, s = math.cos(a) * r, math.sin(a) * r
            if c > .52 and y < .72 or not -.7 < h.spin(c, -y, s)[2] < .66: continue    # none points straight at us
            d = (52 if kind == 'spiky' else 48) + i % 3 * 3; h.tube(f.lump(z=.4, tex=strands(1.1, 5, 22, i, .4), flat=.8), ramp, curve((-3 + c * 28, -5 - y * 28, s * 28, 9), (-3 + c * 41 - 1, -5 - y * 41, s * 41, 6.0), (-3 + c * d - 5, -5 - y * d + 1, s * d, .5)))
    if st == 'twin':
        for side in (-1, 1):
            a, s = -16, side * 30
            for j, (dx, w) in enumerate(((0, 8.6), (-4, 6.4), (4, 6.0))): h.tube(f.lump(z=2 + j % 2, tex=strands(1.05, 5, 26, 7 + j, .42), flat=.8), ramp, curve((a, -8, s, 4.4), (a - 9 + dx * .6, -2, s + side * 9, w), (a - 14 + dx, 16, s + side * 12, w), (a - 12 + dx * 1.2, 36, s + side * 9, w * .74), (a - 16 + dx * 2, 54 - abs(dx), s + side * 9, .6)))
            bow(h, a - 1, -9, s + side * 3, q.accent, 5)
    if st == 'bun':
        g = f.lump(z=3, flat=.8); h.ball(g, ramp, -25, -39, -4, 13.4)
        for i in range(9): b_ = i * math.tau / 9; h.tube(f.lump(z=5 + i % 2, tex=strands(1.05, 5, 22, i, .45), flat=.8), ramp, curve(*[(-25 + 11.5 * math.cos(b_ + k * .5) * (1 - k * .10), -39 + 11.5 * math.sin(b_ + k * .5) * (1 - k * .10), -8 + k * .6, 4.6 - k * .5) for k in range(6)]))
        for i in range(5): X, Y, Z = h.at(-15 - i * 1.6, -29 - i * 4.6, -14); f.lump(z=12, gloss=1).ball(PEARL, X, Y, 1.7, z=Z)


class Shorn(list):
    """The sides of a mohawk: the hair's own colour, two steps darker."""
    def __new__(c, ramp): return SHORN_ if isinstance(ramp, Dye) else [ramp[max(0, n - 1)] for n in range(6)]


def bow(h, f, y, s, ramp, r):
    X, Y, z = h.at(f, y, s); g = h.c
    for d in (-1, 1): g.lump(z=z + 8, tex=folds(.8, 90 + d * 20, 2.6, 8), flat=.7).limb(ramp, (X, Y, r * .3), (X + d * r * .9, Y - r * .5, r * .7), (X + d * r * 1.7, Y - r * .3, r * .5)); g.lump(z=z + 7, flat=.6).limb(ramp, (X, Y, r * .3), (X + d * r * .5, Y + r, r * .4), (X + d * r * .8, Y + r * 1.9, r * .3))
    g.lump(z=z + 11, gloss=.6).ball(GOLD, X, Y, r * .36)


def rose(c, x, y, z, r, ramp, seed=0):
    """Outer petals, inner petals and a wound heart."""
    for i in range(6): a = i * math.tau / 6 + seed; c.lump(z=z + i % 2 * .3, flat=.55).ball(ramp, x + math.cos(a) * r * .55, y + math.sin(a) * r * .52, r * .56, r * .48, a=math.degrees(a) + 90)
    for i in range(4): a = i * math.tau / 4 + seed + .5; c.lump(z=z + r * .28 + i % 2 * .3, flat=.6).ball(ramp, x + math.cos(a) * r * .28, y + math.sin(a) * r * .26 - r * .04, r * .42, r * .36, a=math.degrees(a) + 90)
    c.lump(z=z + r * .6, tex=petals(x, y - r * .05, r * .26, 1.0, seed), flat=.6).ball(ramp, x, y - r * .05, r * .34)


def leaf(c, x, y, z, long, angle, w=1.9): a = math.radians(angle); c.lump(z=z, flat=.4).limb(LEAFY, (x, y, .5), (x + math.cos(a) * long * .45, y + math.sin(a) * long * .45, w), (x + math.cos(a) * long, y + math.sin(a) * long, .4))


def crown_of_flowers(h):
    """A band of gold and pearls with roses wound round it, where the veil is pinned."""
    c = h.c; band = []
    for i in range(41):
        b_ = math.radians(-84 + i * 4.2); f, y, s = 5 - 4 * abs(math.sin(b_)), -5 - 38 * math.cos(b_), 38 * math.sin(b_)
        if h.spin(0, -math.cos(b_), math.sin(b_))[2] > -.5: band.append((f + 3.2, y + 1.0, s, .9))
    if len(band) > 1: h.tube(c.lump(z=4.4, gloss=.7), GOLD, band)
    for i in range(15):
        b_ = math.radians(-81 + i * 11.6); f, y, s = 5 - 4 * abs(math.sin(b_)), -5 - 38 * math.cos(b_), 38 * math.sin(b_); X, Y, z = h.at(f, y, s)
        if h.spin(0, -math.cos(b_), math.sin(b_))[2] < -.45: continue
        [leaf(c, X, Y, z + 3 + k, 7.4, a, 1.7) for k, a in enumerate((-150 + i * 9, -40 + i * 9))]
        if i % 2 == 0: rose(c, X, Y, z + 5, (5.0, 6.2, 5.6)[i // 2 % 3], ROSES[(1, 0, 2)[i // 2 % 3]], i)
        else: [c.lump(z=z + 8, gloss=1).ball(PEARL, X + a, Y + e, r) for a, e, r in ((-1.6, .6, 1.3), (1.4, -.8, 1.5), (.6, 1.9, 1.1))]


# ---- the face, painted on the round of the head ------------------------------------------------------------------------------------------
class Brush:
    """Crisp shapes laid on the head: every point is given as (degrees from the nose, height) and follows the head as it turns."""
    def __init__(s, h, on): s.h, s.on, s.px = h, on, kit.im.load(); s.k = h.c.k

    def points(s, pts, r=32.0): return [tuple(v * s.k for v in s.h.at(*s.h.on(a, y, r))[:2]) for a, y in pts]

    def fill(s, pts, col, r=32.0, free=False):
        """free may also cover what is not skin (lashes, brows). A function instead of a colour gets the place in the shape, 0 to 1."""
        q = s.points(pts, r); x0, y0 = math.floor(min(p[0] for p in q)) - 1, math.floor(min(p[1] for p in q)) - 1; x1, y1 = math.ceil(max(p[0] for p in q)) + 2, math.ceil(max(p[1] for p in q)) + 2; z = 4
        if x1 - x0 < 1 or y1 - y0 < 1: return
        m = Image.new('L', ((x1 - x0) * z, (y1 - y0) * z)); ImageDraw.Draw(m).polygon([((x - x0) * z, (y - y0) * z) for x, y in q], fill=255); m = m.resize((x1 - x0, y1 - y0), Image.BOX).load(); W, H = kit.im.size; paint = col if callable(col) else None; own = None if paint else tuple(bytes.fromhex(col)) + (255,)
        for y in range(max(0, y0), min(H, y1)):
            for x in range(max(0, x0), min(W, x1)):
                if m[x - x0, y - y0] >= 118 and s.px[x, y][3] and (free or s.h.c.who[y * W + x] in s.on): s.px[x, y] = own or tuple(bytes.fromhex(paint((x - x0) / (x1 - x0), (y - y0) / (y1 - y0)))) + (255,)

    def stroke(s, pts, col, w0, w1=None, r=32.0, free=False):
        """A line that swells from w0 to w1 and back to nothing at the ends."""
        up, low = [], []; n = len(pts); w1 = w0 if w1 is None else w1
        for i, (a, y) in enumerate(pts):
            p, q = pts[max(0, i - 1)], pts[min(n - 1, i + 1)]; dx, dy = (q[0] - p[0]) * .55, q[1] - p[1]; m = math.hypot(dx, dy) or 1; t = i / (n - 1); w = (w0 + (w1 - w0) * t) * .5; up.append((a - dy / m * w / .55, y + dx / m * w)); low.append((a + dy / m * w / .55, y - dx / m * w))
        s.fill(up + low[::-1], col, r, free)


LASH = '2a1220'; EYE = 25.0


def eye(q, b_, side, open_):
    """As on the small figures: a heavy lid, a clear iris that hangs from it, white beside it, and no line below."""
    h = b_.h; az = EYE * side
    if h.facing(az) < .10: return
    m = min(1.32, (.97 / h.facing(az)) ** .8); w, up, low = 12.6 * m, 7.6, 6.2; y0 = 10.0; shut = 1 - open_; out = side; c = q.eyes; e = blend; lash = e(LASH, q.hair[0], .35) if not q.mine else LASH
    P = lambda u, v: (az + u * w, y0 + v)                                  # u from -1 (left) to 1 (right)
    top = lambda u: (-up + 2.4 * abs(u) ** 2.4 + (-.3 if q.lady else .3) * u * out) * (1 - shut) + shut * (3.2 + 1.4 * (1 - u * u)); bot = lambda u: low * (1 - .34 * abs(u) ** 3) * (1 - shut) + shut * (3.2 + 1.4 * (1 - u * u))
    us = [i / 14 for i in range(-14, 15)]
    if open_ > .10:
        b_.fill([P(u, top(u)) for u in us] + [P(u, bot(u) - .3) for u in reversed(us)], lambda x, y: 'd4c4dc' if y < .42 else 'fffaf6')
        cx, R = -.10 * out + .02, .70; box = lambda l, r, t, d: [P(max(-1, min(1, cx + u)), max(top(max(-1, min(1, cx + u))), min(bot(max(-1, min(1, cx + u))) + .2, v))) for u, v in ((l, t + 1), (l + .10, t), (r - .10, t), (r, t + 1), (r, d - 1.2), (r - .14, d), (l + .14, d), (l, d - 1.2))]
        b_.fill(box(-R, R, -9, low + .2), lambda x, y: (e(c[0], '1a0a24', .3), c[1], c[2], c[3], c[4], e(c[4], c[5], .4))[max(0, min(5, int(y * 6.2)))])
        b_.fill(box(-R * .40, R * .46, -9, .6), e(c[0], '10061a', .55))
        if open_ > .4: b_.fill([P(cx - R * .92, -3.6), P(cx - R * .02, -3.6), P(cx - R * .02, -1.9), P(cx - R * .40, -1.9), P(cx - R * .40, .2), P(cx - R * .92, .2)], 'ffffff')
        if b_.k > .6: b_.fill(box(R * .20, R * .74, 2.0, 3.8), e(c[5], 'ffffff', .4))
    thick = (3.0 if q.lady else 2.5) * (1 - .42 * shut); line = [P(u * 1.12, top(max(-1, min(1, u))) - thick * .20) for u in us]
    b_.stroke(line if out > 0 else line[::-1], lash, thick * .8, thick * 1.25, free=True)                    # the lid, heavier outwards
    base = P(out * 1.02, top(out) - thick * .5); long = (4.4 if q.lady else 2.6) * m; dy = 1.8 if shut > .5 else (-2.2 if q.lady else 1.8)
    b_.fill([(base[0] - out * 4, base[1] - 1.2), (base[0] - out * 1.5, base[1] + 2.0), (base[0] + out * long / .56, base[1] + dy)], lash, free=True)
    if open_ > .3: b_.fill([P(out * .50, bot(.5) - .5), P(out * 1.0, bot(1) - 1.4), P(out * 1.02, bot(1) - .2), P(out * .5, bot(.5) + .5)], e(q.line if not q.mine else LASH, LASH, .2), free=False)


# eyes placed dot by dot, for a face that is only some thirty dots wide: near and far, of a gentleman and of a lady, then shut.
# L lash, C rim and D dark of the iris, M its colour, B its light, H a glint, w and W the white in light and shade, p a blush
DOTS = {(0, 0): ('..LLLL..', '.LLLLLLL', 'LWHHDDCL', '.wHDDMw.', '.wMMMMw.', '..BBBB..', '.pp.....'), (1, 0): ('..LLLL.', 'LLLLLLL', 'LHHDDWL', '.HDDMw.', '.MMMMw.', '.BBBB..', '....pp.'),
        (0, 1): ('...LLLL..', 'L.LLLLLLL', '.LLHHDDCL', '..WHDDMw.', '..wMMMMw.', '...BBBB..', '..pp.....'), (1, 1): ('..LLLL...', 'LLLLLLL.L', 'LHHDDLLL.', '.HDDMW...', '.MMMMw...', '.BBBB....', '....pp...')}
SHUT = {(0, 0): ('.L.....L', '..LLLLL.', '........', '.pp.....'), (1, 0): ('L.....L', '.LLLLL.', '.......', '....pp.'), (0, 1): ('..L.....L', '.L.LLLLL.', 'L........', '..pp.....'), (1, 1): ('L.....L..', '.LLLLL.L.', '........L', '....pp...')}


def dotted(q, b_, side, open_):
    """One eye out of DOTS, set down on whole dots."""
    h = b_.h; far = int(side > 0); lady = int(q.lady); px = b_.px; W, H = kit.im.size; c = q.eyes; x, y = b_.points([(EYE * side, 9.6)])[0]
    if h.facing(EYE * side) < .10: return
    rows = (DOTS if open_ > .3 else SHUT)[far, lady]; x = math.floor(x - (3.6 + lady if not far else 2.9) + .5); y = math.floor(y - (3.2 if open_ > .3 else -.6) + .5)
    ink = {'L': LASH, 'C': blend(c[1], '1a0a24', .3), 'D': blend(c[0], '10061a', .6), 'M': c[3], 'B': blend(c[4], c[5], .25), 'H': 'ffffff', 'w': 'fffaf6', 'W': 'dccfe2', 'p': q.blush}
    for j, row in enumerate(rows):
        for i, k in enumerate(row):
            u, v = x + i, y + j
            if k != '.' and 0 <= u < W and 0 <= v < H and px[u, v][3] and (k == 'L' and j < 2 or h.c.who[v * W + u] in b_.on): px[u, v] = tuple(bytes.fromhex(ink[k])) + (255,)


def smile_(q, b_):
    """A small mouth, dot by dot."""
    x, y = b_.points([(1, 19.6)], 31.4)[0]; x, y = math.floor(x) - 1, math.floor(y + .3)
    for i, j in ((0, 0), (1, 1), (2, 1), (3, 0)):
        if b_.h.c.who[(y + j) * kit.im.width + x + i] in b_.on: b_.px[x + i, y + j] = tuple(bytes.fromhex(q.line)) + (255,)


def swept_clean(f):
    """Takes out dots that are darker than everything round them: at this size they are dirt, not shade."""
    im = kit.im; W, H = im.size; px = im.load(); old = im.copy().load(); who = f.who
    def tone(p): n = stand_in.get(p[:3]); r_, g_, b_ = p[:3] if n is None else bytes.fromhex(numbers[n][1][0]); return r_ * 3 + g_ * 6 + b_
    for y in range(1, H - 1):
        for x in range(1, W - 1):
            p = old[x, y]
            if not p[3]: continue
            near = [old[x + a, y + e] for a, e in ((1, 0), (-1, 0), (0, 1), (0, -1))]
            if any(not q[3] or q[:3] == p[:3] for q in near): continue
            t = tone(p); some = sorted(near, key=tone)
            if t + 150 < tone(some[0]): px[x, y] = some[0]


def brows(q, b_, lift=0.0):
    for side in (-1, 1):
        if b_.h.facing(27 * side) < .12: continue
        pts = [(side * a, y - lift) for a, y in curve((17, -5.6), (26, -7.0), (36, -5.4), n=5)]; b_.stroke(pts, q.brow, 1.9, 1.5, 33, False)


def face(h, q, skull):
    b_ = Brush(h, skull); small = h.c.k < .6; [(dotted if small else eye)(q, b_, side, h.eyes) for side in (1, -1)]; brows(q, b_, 1.0 * h.eyes)
    side = ease((h.turn - 52) / 24); m = h.smile
    for s_ in (-1, 1):                                                     # two dashes of red under each eye
        if h.facing(34 * s_) > .2 and not small: b_.fill([(s_ * 26, 16.2), (s_ * 41, 16.0), (s_ * 41, 18.4), (s_ * 26, 18.6)], q.blush, 32)
    if h.c.k < 1 and h.smile > .12 and h.turn < 45 and abs(h.r) < .06: smile_(q, b_)
    elif h.smile > .12 or h.turn < 50:
        ends = 5.4 + 8 * side; right = 6.6 - 5 * side; n = 10; pts = [(-ends + i * (ends + right) / n, 20.0 - .8 * side + 1.6 * m * math.sin(math.pi * i / n)) for i in range(n + 1)]; b_.stroke(pts, q.line, 1.7, 1.7, 31.4)
    if h.turn < 74: b_.fill([(-1.2, 14.6), (1.6, 14.6), (1.8, 16.0), (-1.4, 16.0)], q.fold, 32.6)


def head(f, q, h, garland=True):
    """Skull, face, ears, hair. Returns the lumps that are skin, for the brush."""
    flat = .50; cheeks = [h.at(*h.on(35 * s_, 15.4, 32)) + (h.facing(35 * s_),) for s_ in (-1, 1)]

    def rosy(u, v):
        for X, Y, _, t in cheeks:
            if t > .1:
                d = ((u - X) / (8.0 * max(.34, t))) ** 2 + ((v - Y) / 4.9) ** 2
                if d < 1: return q.glow if d < .42 else q.flush
    skull = f.lump(z=0, soft=11, flat=flat, paint=rosy, lit=.74); part = lambda a, y_, r, ry=None, s_=0: h.ball(skull, q.skin, a, y_, s_, r, ry, flat)
    part(-1, -7, 32); part(5, 4, 26, 18); part(13, 19.6, 8.4, 6.2); part(10.4, 14.4, 15, 9.6); [part(9.0, 9.4, 14.6, 10.4, s_ * 13.0) for s_ in (-1, 1)]; first = len(f.lumps) - 1; on = {first}
    nose = f.lump(z=.2, soft=3, flat=flat, lit=.5); h.ball(nose, q.skin, 31.4, 9.6, 0, 2.7, 3.2, flat); h.ball(nose, q.skin, 30.4, 6.4, 0, 2.2, 3.2, flat); on.add(first + 1)
    p = h.pout; m = f.lump(z=.5, soft=2, flat=flat, lit=.58); h.ball(m, q.skin, 25.0, 17.2, 0, 4.6, 4.6, flat); on.add(first + 2)
    if p > .05 or h.turn > 60: g = f.lump(z=1.2, soft=1.0, flat=flat, gloss=.2); [h.ball(g, q.lips, a + p * .8, y_, 0, r, None, flat) for a, y_, r in ((29.6, 15.9, 1.2 + .35 * p), (29.2, 18.2, 1.3 + .5 * p))]
    if q.style not in ('long', 'wavy', 'bob', 'twin', 'curly', 'bun'):
        for s_ in (-1, 1): e = f.lump(z=2, soft=2, flat=.7, lit=.45); h.ball(e, q.skin, -3, 4, s_ * 32, 6.2, 8.4); h.ball(e, q.skin, -4, 9.6, s_ * 31.4, 3.6, 4.0); h.ball(f.lump(z=5.4, flat=.5), q.flush, -2, 4.4, s_ * 33, 3.0, 5.2)
    if q.lady:
        for s_ in (-1, 1):                                                 # a drop of pearl and gold at the ear
            if h.facing(88 * s_) > -.25: X, Y, z = h.at(2, 15.4, s_ * 32.6); f.lump(z=z + 7, gloss=.8).ball(GOLD, X, Y, 1.5).limb(GOLD, (X, Y, .6), (X, Y + 3.4, .6)); f.lump(z=z + 8, gloss=1.2).ball(GEM, X, Y + 5.2, 1.7, 2.1); f.lump(z=z + 8, gloss=1).ball(PEARL, X, Y + 9.0, 1.9)
    hair(h, q)
    if q.lady and garland: crown_of_flowers(h)
    return on


# ---- clothes ---------------------------------------------------------------------------------------------------------------------------
LOW = 16                                                                 # how far the breast lies behind the face


class Body:
    """The figure under the neck, in its own units: x 82 is its middle, the neck ends at y 102."""
    def __init__(s, f, ox, oy, lean=0): s.f = f; f.pose(lean, 82, 210, ox, oy)
    def g(s, z=0, **k): return s.f.lump(z=z - LOW, **k)


def hand(g, skin, x, y, angle, spread=0.0, z=30, bend=0.0, size=1.0, nails=None, thumb=-1, ring=False):
    """A hand with the fingers along an angle, every finger with its joints and a nail. bend curls the fingers in."""
    ca, sa = math.cos(math.radians(angle)), math.sin(math.radians(angle)); p = lambda a, b_: (x + (a * ca - b_ * sa) * size, y + (a * sa + b_ * ca) * size); t = -thumb
    base = lambda q: q.ball(skin, *p(0, 0), 5.6 * size, 5.0 * size, a=angle).ball(skin, *p(4.0, .3 * t), 4.7 * size, 5.0 * size, a=angle).ball(skin, *p(-4.6, 0), 4.2 * size, 3.8 * size, a=angle)
    base(g.g(z, soft=4, flat=.6, lit=.4))
    for i in range(4):
        b0 = (-3.9 + i * 2.55) * t; b1 = b0 * (1.05 + spread * .55); long = (10.4, 11.8, 11.2, 9.0)[i] * (1 - .35 * bend); q = g.g(z + .5 - abs(i - 1.2) * .25, soft=1.7, flat=.72, lit=.34); q.ball(skin, *p(3.4, b0 * .86), 3.3 * size, 2.6 * size, a=angle)
        q.limb(skin, (*p(4.4, b0), 1.75 * size, .3), (*p(5.6 + long * .42, b0 + (b1 - b0) * .5), 1.62 * size, .8 - bend), (*p(5.6 + long * .72, b0 + (b1 - b0) * .8 + bend * 1.2 * t), 1.5 * size, .5 - bend * 3), (*p(5.6 + long, b1 + bend * 2.4 * t), 1.22 * size, -bend * 5))
        if nails and bend < .4: g.g(z + 2.0 - abs(i - 1.2) * .25, flat=.35, gloss=.4).ball(nails, *p(5.3 + long, b1), 1.25 * size, .95 * size, a=angle)
        if ring and i == 2: g.g(z + 2, gloss=.8, flat=.8).limb(GOLD, (*p(7.4, b0 - 1.5), .55), (*p(7.4, b0 + 1.5), .55)); g.g(z + 3.4, gloss=1.5).ball(GEM, *p(7.4, b0), 1.1)
    q = g.g(z + 1.6, soft=2.2, flat=.7, lit=.36); q.ball(skin, *p(-1.2, -3.0 * t), 3.0 * size); q.limb(skin, (*p(-.6, -4.0 * t), 2.3 * size), (*p(3.8, -7.2 * t), 1.95 * size), (*p(7.4, -8.7 * t), 1.45 * size))
    if nails: g.g(z + 3.0, flat=.35, gloss=.4).ball(nails, *p(7.2, -8.8 * t), 1.3 * size, 1.0 * size, a=angle - 20 * t)


def nail(q): return LIPS_ if q.mine else [mix(a, 'ffb8b0', .55) for a in q.lips]


def pearls(g, pts, r, z, ramp=PEARL): [g.g(z, gloss=1).ball(ramp, x, y, r) for x, y in pts]


def bouquet(g, x, y, z=34):
    dice = random.Random(9)
    for i in range(16): a = i * 22.5 + dice.uniform(-8, 8); leaf_(g, x, y + 2, z - 4 + i % 3, dice.uniform(15, 21), a, 2.4)
    for i, (a, e, r, k) in enumerate(((-9, -4, 6.4, 1), (8.4, -6, 6.2, 2), (-.5, -11, 6.2, 1), (-6, 6, 6, 0), (7, 5.6, 6.2, 1), (.4, -2, 7.4, 0), (-14.6, 4, 4.6, 2), (14.6, 1.6, 4.6, 0), (-11, -11, 4, 0), (10, -14, 3.8, 1))): rose(Shift(g), x + a, y + e, z - LOW + i % 4 * .8, r, ROSES[k], i)
    for i in range(22): a = dice.uniform(0, math.tau); d = dice.uniform(9, 18); g.g(z + 5, gloss=.6).ball(PEARL, x + math.cos(a) * d, y + math.sin(a) * d * .85 - 1, dice.uniform(.7, 1.2))
    for s_, w in ((-1, 5), (1, 6), (0, 1)): g.g(z - 5, tex=folds(.7, 80, 2.4, 9), flat=.4).limb(LACE, *curve((x, y + 10, 2.2), (x + s_ * 4 + w * .3, y + 20, 2.8), (x + s_ * 2 - 1, y + 29, 2.2), (x + s_ * 7, y + 40, .6)))


class Shift:
    """Lets the flowers, which count from the picture, stand on the figure."""
    def __init__(s, g): s.f = g.f
    def lump(s, **k): return s.f.lump(**k)


def leaf_(g, x, y, z, long, angle, w): leaf(g.f, x, y, z - LOW, long, angle, w)


def gown(g, q):
    """Bodice, sash, and a skirt of real folds under three veils of lace."""
    waist, hem = 131, 224; [g.g(-8 + i % 2 * 1.2, soft=5, flat=.55, lit=.42).limb(DRESS, (72 + i * 2.2, waist, 5), (66 + i * 3.4 - (4 - i) * 3.0, waist + 26, 7.6), (60 + i * 5.4 - (4 - i) * 9.4 + (i - 4) * 5, hem, 13)) for i in range(9)]; g.g(-9, soft=6, flat=.5, lit=.35, tex=folds(.8, 84, 11, 40)).slab(DRESS, [(68, 128), (96, 128), (112, 152), (128, 180), (138, hem), (20, hem), (32, 180), (50, 152)], rise=5, wide=16)
    for i in range(3):
        y = 150 + i * 23; x0, x1 = 60 - i * 14, 106 + i * 10; n = 9 + i * 4; at = lambda t: (x0 + (x1 - x0) * t, y + 7 * math.sin(math.pi * t) - (t * 3 if i else 0))
        for j in range(n): x, e = at((j + .5) / n); w = (x1 - x0) / n * .62; q_ = g.g(3 + i + j % 2 * .4, flat=.35, lit=.40, tex=weave(.5, 45, 1.2, 1.0, j)); q_.ball(LACE, x, e, w, 5.2); q_.ball(LACE, x, e + 3.6, w * .8, 3.0)
        pearls(g, [at(j / (n * 2)) for j in range(n * 2 + 1)], .95, 10 + i); [g.g(9 + i, flat=.5, gloss=.6).ball(GOLD, at((j + .5) / n)[0], at((j + .5) / n)[1] + 3.6, .8) for j in range(n)]
    g.g(-3, soft=4, flat=.6, lit=.4).ball(q.skin, 82, 108, 18.4, 9).ball(q.skin, 66, 111, 7, 6).ball(q.skin, 99, 110, 6.4, 6); g.g(1, soft=5, flat=.7, gloss=.12, lit=.42, tex=folds(.28, 96, 4, 20)).limb(DRESS, (82, 119, 12.6), (82, 124, 12.4), (82, 130, 11.4)).ball(DRESS, 76, 117, 8.6, 6.6).ball(DRESS, 91, 117, 8.0, 6.4)
    for i in range(11): t = i / 10; x = 67.4 + 30 * t; y = 111.4 + 2.6 * abs(math.sin(t * math.pi * 2)) ** .8; g.g(12.5 + i % 2 * .4, flat=.5, lit=.45, tex=weave(.5, 45, 1.2, 1, i)).ball(LACE, x, y, 2.5, 2.3); g.g(15, gloss=.9).ball(PEARL, x, y - 1.6, .8)
    for s_ in (-1, 1):                                                     # a scroll of gold thread with pearls, the same on both sides
        g.g(15, gloss=.5, flat=.6).limb(GOLD, *curve((82, 127, .55), (82 + s_ * 4, 122, .55), (82 + s_ * 8.4, 121, .55), (82 + s_ * 9.4, 124.6, .55), (82 + s_ * 6.6, 125.4, .45))); g.g(15, gloss=.5, flat=.6).limb(GOLD, *curve((82 + s_ * 2.4, 124, .5), (82 + s_ * 3.4, 118.4, .5), (82 + s_ * 6.6, 117.4, .4))); pearls(g, [(82 + s_ * 7.6, 123.2), (82 + s_ * 7.4, 117.2)], .9, 17)
    pearls(g, [(82, 119), (82, 123), (82, 127)], 1.0, 17)
    g.g(12, flat=.8, gloss=.35, tex=folds(.34, 4, 2.6, 30)).limb(q.accent, (69.4, 130, 3.4), (82, 132.4, 3.6), (95, 130, 3.2)); [g.g(11 + s_, tex=folds(.34, 104, 4, 26), flat=.5, gloss=.2).limb(q.accent, *curve((68, 131, 2.6), (60 + s_ * 6, 141, 4.6), (56 + s_ * 6, 154, 4.4), (50 + s_ * 9, 168 - s_ * 6, 1))) for s_ in (0, 1)]; g.g(17, flat=.6, gloss=.8).ball(GOLD, 70, 131, 3.8); g.g(20, gloss=1.5).ball(GEM, 70, 130.6, 2.3)
    pearls(g, [(70.4 + i * 2.35, 101.6 + 5.0 * math.sin(i / 11 * math.pi)) for i in range(12)], 1.35, 12); pearls(g, [(72.6 + i * 2.2, 103.4 + 7.4 * math.sin(i / 9 * math.pi)) for i in range(10)], .9, 11.4); g.g(15, gloss=.8).ball(GOLD, 84, 112.6, 2.3); g.g(17, gloss=1.6).ball(GEM, 84, 112.8, 1.6)      # the necklace


def sleeve(g, q, x, y, z, r=11.5):
    """A puff of tulle at the shoulder, gathered in lace."""
    for i in range(6): a = math.radians(200 + i * 32); g.g(z + i % 2, flat=.6, soft=3, lit=.42).limb(TULLE, (x, y - 3, 3.4), (x + math.cos(a) * r * .55, y + math.sin(a) * r * .4 + 1, 5.4), (x + math.cos(a) * r * .72, y + r * .52, 3))
    [g.g(z + 5, flat=.5, tex=weave(.5, 45, 1.2, 1, i)).ball(LACE, x - r * .72 + i * r * .29, y + r * .66 + (i % 2) * .7, 2.4, 2.2) for i in range(6)]; pearls(g, [(x - r * .66 + i * r * .19, y + r * .46) for i in range(8)], .75, z + 8)


def suit(g, q):
    """A tailcoat with satin lapels and gold thread, a brocade waistcoat, a cravat with a pin, a rose in the buttonhole."""
    cloth = weave(.22, 62, 5, 1.0, 3); g.g(0, soft=7, flat=.5, tex=cloth, gain=.80).slab(NAVY, [(63, 104), (74, 101), (92, 101), (101, 104), (107, 122), (104, 150), (112, 224), (50, 224), (59, 150), (56, 122)], rise=6, wide=15); g.g(6, flat=.5, gain=.8).ball(NAVY, 63, 110, 10, 8.4); g.g(5, flat=.5, gain=.8).ball(NAVY, 101, 110, 8, 8); [g.g(4, flat=.4, tex=cloth, gain=.8).limb(NAVY, (x, 152, 5), (x + d, 190, 8), (x + d * 1.6, 224, 9)) for x, d in ((66, -7), (100, 6))]
    g.g(8).slab(PALE, [(77, 101), (95, 101), (93, 118), (88, 130), (80, 118)], rise=1.6); g.g(8.6, gloss=.2, tex=lambda x, y: .75 if (abs((x * .5 + y * .5) % 5 - 2.5) < .7) != (abs((x * .5 - y * .5) % 5 - 2.5) < .7) else -.1).slab(q.accent, [(78, 119), (88, 129), (96, 118), (99, 150), (90, 158), (79, 151)], rise=1.8, wide=4); g.g(11).limb(GOLD, (78.6, 119.6, .55), (88, 129, .55), (95.8, 118.4, .55)); [g.g(13, gloss=1).ball(GOLD, 89, 135 + i * 7, 1.5) for i in range(3)]
    g.g(14, gloss=.7).limb(GOLD, *curve((89.4, 142, .5), (84, 147, .5), (79, 144.6, .5)))                                      # a watch chain
    for z, pts, a in ((12, [(65, 103), (77, 100.6), (83, 124), (79, 137), (72, 126), (70.6, 121), (66, 119.6)], 70), (12, [(98, 101), (103, 104.6), (104, 117), (101, 118.6), (101.6, 122), (95, 132), (91.8, 121)], 110)): g.g(z, gloss=.55, tex=weave(.25, a, 9, 1.6, 2)).slab(SATIN, pts, rise=1.8, wide=3); g.g(z + 2.4, gloss=.5).limb(GOLD, *[(x, y, .5) for x, y in (pts[1:4] if pts[0][0] < 80 else [pts[0], pts[6], pts[5]])])
    for i, (a, e, w) in enumerate(((0, 0, 5), (-3, 3, 4), (3.4, 4, 4), (0, 8, 5), (-1.6, 12, 4), (1.4, 16, 3))): g.g(14.4 + i * .3, flat=.5, tex=folds(.9, 80 + a * 6, 2.2, 7, i)).ball(PALE, 88 + a, 104 + e, w, 4.2)
    g.g(21, gloss=.8, flat=.7).ball(GOLD, 88, 108.6, 2.7); g.g(23, gloss=1.7).ball(q.accent if q.mine else GEM, 88, 108.4, 1.8); [g.g(12.6, flat=.6).slab(PALE, pts, rise=1.4) for pts in ([(73, 100), (84, 103.6), (80, 110), (71, 104.6)], [(98, 100), (91, 103.6), (94, 109.6), (101, 104)])]
    [leaf_(g, 71, 120, 17 + i, 8, a, 1.8) for i, a in enumerate((150, 60, 100, 200))]; rose(Shift(g), 71.4, 117.6, 17 - LOW, 5.2, ROSES[0], 1); rose(Shift(g), 75.4, 122, 18 - LOW, 3.4, ROSES[1], 2); g.g(13, flat=.4, tex=folds(.7, 60, 2, 6)).slab(PALE, [(97.4, 124), (102.6, 122.6), (103.4, 127), (98, 128)], rise=1.4)


def coat_arm(g, q, pts, wrist, angle, z, near=True):
    """Sleeve with folds at the elbow, a cuff turned back with gold, the shirt under it and a stud."""
    ca, sa = math.cos(math.radians(angle)), math.sin(math.radians(angle)); back = lambda n, b_=0: (wrist[0] - n * ca - b_ * sa, wrist[1] - n * sa + b_ * ca); (x0, y0), (x1, y1) = pts
    g.g(z, soft=4, flat=.7, gain=.80, tex=hide(.36, 10, 40, 5)).limb(NAVY, *curve((x0, y0, 10), (x1, y1, 8.4), (*back(11), 6.4))).ball(NAVY, x0, y0, 10.4, 9.6)
    g.g(z + 2.4, flat=.75, gloss=.4).limb(SATIN, (*back(12.4), 7.2), (*back(8.2), 7.0)); [g.g(z + 3, gloss=.6).limb(GOLD, *[(*back(n, b_), .5, 5.0 * math.cos(b_ / 7 * 1.5)) for b_ in (-6.8, -4, 0, 4, 6.8)]) for n in (12.6, 8)]; g.g(z + 1.6, flat=.75, tex=weave(.3, 90, 3, 1.2)).limb(PALE, (*back(8), 5.8), (*back(5.4), 5.5)); g.g(z + 9.4, gloss=1.2).ball(GOLD, *back(6.6, 2.2), 1.2)


def bare_arm(g, q, pts, wrist, angle, z):
    ca, sa = math.cos(math.radians(angle)), math.sin(math.radians(angle)); back = lambda n, b_=0: (wrist[0] - n * ca - b_ * sa, wrist[1] - n * sa + b_ * ca); (x0, y0), (x1, y1) = pts
    g.g(z, soft=3, flat=.75, lit=.4).limb(q.skin, *curve((x0, y0, 6.4), (x1, y1, 5.4), (*back(5), 3.9))); [g.g(z + 1.4, gloss=1).ball(PEARL, *back(7.6, b_), 1.15, z=3.6 * math.cos(b_ / 4.4 * 1.4)) for b_ in (-3.8, -1.9, 0, 1.9, 3.8)]


def reach(shoulder, hand_, upper, lower):
    """Where the elbow is: always below the line from shoulder to hand."""
    (x, y), (u, v) = shoulder, hand_; d = min(math.dist(shoulder, hand_), (upper + lower) * .995); a = (upper ** 2 - lower ** 2 + d * d) / (2 * d); q = math.sqrt(max(0, upper ** 2 - a * a)); n = math.dist(shoulder, hand_) or 1; e, g = (u - x) / n, (v - y) / n; return x + e * a - g * q, y + g * a + e * q


OX, OY = 10, 22; TURN = 15
CHIN = 7                                                                 # the head sits this much lower than it was modelled, so the neck stays short


def person(q, shut):
    """One of the two standing pictures."""
    f = Fine(SW, SH, K); g = Body(f, OX, OY)
    if q.lady:
        gown(g, q); g.g(0, soft=3, flat=.7, lit=.4).limb(q.skin, *curve((101, 112, 5.4), (111, 126, 4.8), (106, 139, 4.0))); sleeve(g, q, 101, 109, 1, 9.6); wrist = (97, 141); bare_arm(g, q, ((63, 114), (68, 136)), wrist, 0, 25); bouquet(g, 107, 126); hand(g, q.skin, 99, 141, -8, z=42, bend=.55, nails=nail(q), thumb=1); sleeve(g, q, 62, 111, 28)
    else:
        suit(g, q); g.g(-2, flat=.7, gain=.8, tex=hide(.36, 10, 40, 6)).limb(NAVY, *curve((102, 112, 8), (112, 128, 7), (112, 143, 5.6))); g.g(0, flat=.7).limb(PALE, (110, 144, 5), (108, 147, 4.8)); hand(g, q.skin, 104, 149, 150, z=1, bend=.5); at = (122, 137); coat_arm(g, q, ((61, 113), reach((61, 113), (110, 138), 31, 30)), at, -4, 22); hand(g, q.skin, *at, -8, .25, 30, 0, 1.02, nail(q))
    f.pose(0, 0, 0); h = Head(f, OX, OY, TURN, 1, -1, y=CHIN, eyes=0 if shut else 1); X, Y, _ = h.at(-7, 18); f.lump(z=-14, flat=.7, soft=3, lit=.35).limb(q.skin, (X, Y, 8.6), (OX + 82, OY + 104, 9.4)); on = head(f, q, h); f.fire(SUN); swept_clean(f); face(h, q, on); return kit.im


def worn(kind):
    """Glasses or a patch, laid over either of the hero's standing pictures."""
    sheet = Image.new('RGBA', SHEET)
    for i in range(2): h = Head(Fine(SW, SH, K), OX, OY, TURN, 1, -1, y=CHIN); sheet.paste(put_on(kind, h), (i * MW, 0))
    return sheet


def put_on(kind, h):
    """Draws glasses or a patch on an empty picture, on the round of this head."""
    im = kit.im; px = im.load(); k = h.c.k; W, H = im.size

    def dab(az, y, r, col, n):
        if h.facing(az) < .02: return
        X, Y, _ = h.at(*h.on(az, y, r)); X, Y = X * k, Y * k; [px.__setitem__((int(X + a), int(Y + e)), tuple(bytes.fromhex(col)) + (255,)) for a in range(n) for e in range(n) if 0 <= X + a < W and 0 <= Y + e < H]
    n = max(1, round(1.15 * k))
    if kind == 'glasses':
        for side in (-1, 1):
            for j in range(520): t = j / 260 * math.pi; dab(25.5 * side + math.cos(t) * 17.4, 10.2 + math.sin(t) * 8.8, 33.6, 'ffe8b0' if 150 < j * 240 / 520 < 176 else 'c89440' if math.sin(t) < .2 else '8a5a24', n)
            for j in range(130): dab(side * (43 + j * .2), 8.4 - j * .008, 34, 'a87430', n)
            for j in range(60): dab(25.5 * side - 10 + j * .06, 7.0 - j * .05, 33.4, 'ffffff', max(1, n - 1))
        for j in range(80): dab(-8 + j * .20, 8.6 - 1.4 * math.sin(j / 79 * math.pi), 34.4, 'c89440', n)
    else:
        for j in range(1300): t = j / 1300; dab(26 - 200 * t, 1 - 17 * math.sin(min(1, t * 2.1) * math.pi / 2) + 9 * max(0, t - .48) * 2, 37.6 if t > .16 else 34.6, '2a1c28' if j % 3 else '4a3444', n)
        for a in range(-90, 91):
            for e in range(-100, 101):
                u, v = a / 90, e / 100; m = u * u + v * v
                if m <= 1: dab(25.5 + u * 16.0, 10.0 + v * 8.6, 33.8, 'c89440' if m > .84 and int((math.atan2(v, u) + 4) * 7) % 2 else '1c1220' if u + v > .62 else '5a4660' if u + v < -.85 else '3e2e44' if u + v < -.2 else '2e2032', max(1, n - 1))
    return im.copy()


def veil():
    """Tulle, pinned at the crown and falling behind her. Only the game lays it over the hair, so it can stay sheer."""
    im = Image.new('RGBA', (MW, MH)); px = im.load()
    for Y in range(MH):
        for X in range(MW):
            x, y = X / K - OX, Y / K - OY - CHIN; t = (y - 16) / 190
            if t < 0: continue
            top = 17 + 23 * clip1((80 - x) / 40) ** 2.2; right = 82 - 12 * clip1((y - 40) / 40); left = 53 - 62 * clip1((y - 33) / 150) ** .56 + 2.4 * math.sin(y * .10)
            if not left <= x <= right or y < top: continue
            u = (x - left) / max(1, right - left); fold = math.sin(u * 17 + noise(u * 3, y * .02, 2) * 3); fine = math.sin(u * 44 + noise(u * 5, y * .03, 4) * 4); a = (58 + 62 * max(0, fold) + 26 * max(0, fine)) * min(1, (1 - u) * 1.7) + (110 if x - left < 1.2 else 0) + (50 if y - top < 1.2 else 0) * (1 - u)
            d = x - left; s_ = (y * .42) % 1                                 # a border of lace: little arches with a dot in each
            if d < 7: a += 84 if abs(d - 3.4 - 2.4 * math.sin(s_ * math.pi)) < .45 or math.hypot(d - 2.4, (s_ - .5) * 2.4) < .8 else 22
            px[X, Y] = (255, 251, 252, min(232, int(a) // 9 * 9))
    return im


# ---- the ring: two hands, modelled in hands.py; every person has the same bones, only the colours differ ------------------------
def nails_of(q): return [mix(q[1], 'b04858', .45), mix(q[2], 'd8706c', .40), mix(q[3], 'f0908c', .40), mix(q[4], 'ffb0a8', .40), mix(q[5], 'ffe0d8', .5), 'fffaf6']


NAILS_ = dye('nails', 'skin', [nails_of(soft(q)) for q in SKINS])
STONE = '3a5a9c 5c8cd0 8ccaf6 b8e8ff e8faff ffffff'.split()
HANDS = (('take_d', 1, ('take', 'worn')), ('take_g', 0, ('take', 'worn')), ('give_d', 1, ('give',)), ('give_g', 0, ('give',)))


def hand_colours(q):
    """What each number on a hand is for this person: a colour, or #n for one of the player's own."""
    paints = {'skin': q.skin, 'nail': NAILS_ if q.mine else nails_of(q.skin), 'pearl': PEARL, 'cuff': PALE, 'gold': GOLD, 'stone': STONE, 'lace': LACE, 'dress': DRESS, 'coat': NAVY, 'ribbon': q.accent}; out = []
    for what in hands.MATERIALS:
        for col in (paints[what].table(SUN.rim)[:12] if isinstance(paints[what], Dye) else drawn_out(paints[what])): p = tuple(bytes.fromhex(col)); n = stand_in.get(p); out.append('%02x%02x%02x' % finish.grade(p) if n is None else f'#{n}')
    return out


def one_hand(job):
    kind, lady, frame = job; _, _, w, h = hands.BOX['give' if kind == 'give' else 'take']; im = Image.new('RGBA', (w, h)); im.putdata([(n, 0, 0, 253) if n else (0, 0, 0, 0) for n in hands.render(kind, lady, frame, 1)]); return packed(im)


def make_hands():
    """The hands hold numbers only; hand_colours() says what they are. So one set serves everybody."""
    with Pool(4) as pool:
        for name, lady, kinds in HANDS: bind(name, pool.map(one_hand, [(k, lady, f) for k in kinds for f in range(hands.FRAMES)], chunksize=1))
    paint_ = hand_colours(Look(*SPOUSES['puri']))
    for front in (True, False): im = Image.new('RGBA', (60, 60)); im.putdata([tuple(bytes.fromhex(paint_[n - 1])) + (255,) if n else (0, 0, 0, 0) for n in hands.render_ring(front, 1)]); im.save(os.path.join(OUT, f'ring_{"front" if front else "back"}.png'), optimize=True)


GRADED = {}


def coded(im):
    """The finishing light on every plain colour; the player's own colours become numbers."""
    def one(p):
        if not p[3]: return 0, 0, 0, 0
        n = stand_in.get(p[:3]); return (*finish.grade(p[:3]), 255) if n is None else (n % 256, n // 256, 0, 254)
    data = list(im.getdata())
    for p in set(data):
        if p not in GRADED: GRADED[p] = one(p)
    out = Image.new('RGBA', im.size); out.putdata([GRADED[p] for p in data]); return out


def packed(im):
    """The picture as a small PNG: one byte a pixel, the colours in a table. Where there are too many, the rarest take their neighbour."""
    data = list(im.getdata()); count = {}
    for p in data: count[p] = count.get(p, 0) + 1
    order = sorted(count, key=count.get, reverse=True); keep, rest = order[:256], order[256:]; to = {p: i for i, p in enumerate(keep)}

    def far(a, b):                                                          # the player's colours only turn into the next tone of the same dye
        if (a[3] == 254) != (b[3] == 254) or (a[3] == 0) != (b[3] == 0): return 1e9
        if a[3] == 254: return 1e8 if numbers[a[0] + a[1] * 256][0] != numbers[b[0] + b[1] * 256][0] else sum((u - v) ** 2 for u, v in zip(bytes.fromhex(numbers[a[0] + a[1] * 256][1][0]), bytes.fromhex(numbers[b[0] + b[1] * 256][1][0])))
        return sum((u - v) ** 2 for u, v in zip(a, b))
    for p in rest: to[p] = to[min(keep, key=lambda q: far(p, q))]
    out = Image.new('P', im.size); out.putdata([to[p] for p in data]); out.putpalette([v for p in keep for v in p[:3]]); held = io.BytesIO(); out.save(held, 'PNG', optimize=True, transparency=bytes(p[3] for p in keep)); return held.getvalue()


def bind(name, frames):
    """All frames of one movement in one file: how many, how long each one is, then the pictures. The game opens them one at a time."""
    with open(os.path.join(OUT, name + '.bytes'), 'wb') as f: f.write(struct.pack(f'<{len(frames) + 1}i', len(frames), *map(len, frames))); f.writelines(frames)


def paint(job):
    name, args = job; q = Look(*args); sheet = Image.new('RGBA', SHEET)
    for i in range(2): sheet.paste(coded(person(q, i == 1)), (i * MW, 0))
    grown(sheet).save(os.path.join(OUT, name + '.png'), optimize=True); return name


def jobs():
    out = [(f'hero_{i}{"gd"[lady]}', (0, 'b0582c', cut, '4a7ac0' if lady else '3f9a5e', '2f5f8f', lady, True)) for i, cut in enumerate(merchant.CUTS) for lady in (0, 1)]
    return out + [('npc_' + n, q) for n, q in SPOUSES.items()]


def make_couple(only=None):
    os.makedirs(OUT, exist_ok=True); grown(veil()).save(os.path.join(OUT, 'veil_stand.png'), optimize=True)
    [grown(worn(k)).save(os.path.join(OUT, k + '.png'), optimize=True) for k in ('glasses', 'patch')]
    open(os.path.join(OUT, 'Dyes.txt'), 'w').write('\n'.join(kind + ' ' + ' '.join(q) for kind, q in numbers) + '\n' + '\n'.join(f'who {n} {q[5]}' for n, q in SPOUSES.items()) + '\n' + ''.join(f'hand {n} ' + ' '.join(hand_colours(Look(*q))) + '\n' for n, q in [*SPOUSES.items(), ('hero', (0, 'b0582c', 'short', '3f9a5e', '2f5f8f', 1, True))]))
    if not only or 'hands' in only: make_hands()
    with Pool(4) as pool: return pool.map(paint, [j for j in jobs() if not only or j[0] in only], chunksize=1)


if __name__ == '__main__':
    import sys
    print(make_couple(sys.argv[1:]))
