"""The kiss: both heads modelled in the round, so they can turn to each other, tilt, close their eyes and meet without a jump.
Every person makes the same movement on the same bones; only hair, colours and clothes differ. couple.py says who is who.

    f = towards the nose, y = down, s = towards the far cheek; a turn of 0 looks at us, 90 looks to the right
"""
import math, os
from multiprocessing import Pool
from PIL import Image
import couple, kit
from clay import Clay, fur, noise
from couple import DRESS, LACE, NAVY, PALE, GOLD, ROSES, LEAFY, clip1
from kit import mix

W, H, K = 250, 236, 1.52                                                  # one frame, and drawn pixels to a unit
FRAMES, COLUMNS = 48, 8                                                   # 24 the lips touch | 30 to 34 they stay | 46 brow against brow, smiling
OX, OY, LIPS = 2, 34, 178                                                 # the lips are always over this column, so the game only has to bring two pictures together


def ease(t): t = clip1(t); return t * t * (3 - 2 * t)


def between(keys, f):
    """A value that passes through (frame, value) points without stopping at them and without swinging past them."""
    x, y = zip(*keys); n = len(keys)
    if f <= x[0] or f >= x[-1]: return y[0] if f <= x[0] else y[-1]
    d = [(y[i + 1] - y[i]) / (x[i + 1] - x[i]) for i in range(n - 1)]; m = [0] + [0 if a * b <= 0 else 2 * a * b / (a + b) for a, b in zip(d, d[1:])] + [0]; i = max(k for k in range(n - 1) if x[k] <= f); w = x[i + 1] - x[i]; t = (f - x[i]) / w
    return y[i] * (1 + 2 * t) * (1 - t) ** 2 + m[i] * w * t * (1 - t) ** 2 + y[i + 1] * t * t * (3 - 2 * t) + m[i + 1] * w * t * t * (t - 1)


# in steps of two frames: how far the head is turned, nods and leans to its shoulder, where it is, how open the eyes are
MOVES = {'hero': dict(turn=[(0, 44), (8, 78), (12, 90), (17, 92), (23, 82)], nod=[(0, 2), (8, 3), (12, 8), (15, 10), (17, 9), (23, 13)], roll=[(0, 0), (6, -3), (12, -14), (15, -17), (17, -15), (23, -4)],
                      x=[(0, 0), (8, 2), (12, 5), (15, 6.4), (17, 5.6), (23, 3)], y=[(0, 0), (8, -.6), (12, -4), (15, -5), (17, -4.6), (23, -1.6)], eyes=[(0, 1), (6, .95), (9, .74), (12, 0), (23, 0)], smile=[(0, 1), (7, .5), (12, 0), (18, 0), (23, 1)], pout=[(0, 0), (8, .3), (12, 1), (17, 1), (21, 0)], hand=[(0, 0), (3, .08), (10, .92), (12, 1), (23, 1)]),
         'spouse': dict(turn=[(0, 46), (8, 68), (12, 72), (17, 70), (23, 76)], nod=[(0, 0), (8, -4), (12, -9), (15, -11), (17, -10), (23, 9)], roll=[(0, 0), (6, 3), (12, 15), (15, 18), (17, 16), (23, 4)],
                        x=[(0, 0), (8, 1.6), (12, 4), (15, 5), (17, 4.4), (23, 3)], y=[(0, 0), (8, .8), (12, 4.4), (15, 5.2), (17, 4.8), (23, 1.2)], eyes=[(0, 1), (7, .95), (9, .82), (12, 0), (23, 0)], smile=[(0, 1), (7, .6), (12, 0), (18, 0), (23, 1)], pout=[(0, 0), (8, .3), (12, 1), (17, 1), (21, 0)], hand=[(0, 0), (12, 1), (23, 1)])}


class Head:
    """Places points of the head on the picture. The neck is the hinge."""
    CX, CY, HINGE = 82, 67, 27

    def __init__(s, clay, side, f):
        m = {k: between(v, f) for k, v in MOVES[side].items()}; s.c, s.m = clay, m; s.ox = OX; s.t, s.n, s.r = (math.radians(m[k]) for k in ('turn', 'nod', 'roll')); s.x, s.y = s.CX + m['x'], s.CY + m['y']

    def spin(s, f, y, a):
        """A direction of the head, seen from the front of the picture: (right, down, towards us)."""
        y, a = y * math.cos(s.r) - a * math.sin(s.r), y * math.sin(s.r) + a * math.cos(s.r); f, y = f * math.cos(s.n) - y * math.sin(s.n), f * math.sin(s.n) + y * math.cos(s.n)
        return f * math.sin(s.t) + a * math.cos(s.t), y, f * math.cos(s.t) - a * math.sin(s.t)

    def at(s, f, y, a=0):
        x, y, z = s.spin(f, y - s.HINGE, a); return s.ox + (s.x + x) * K, OY + (s.y + s.HINGE + y) * K, z * K

    def on(s, azimuth, y, r=32, f0=-1, y0=-4):
        """On the skin: azimuth in degrees from the nose, minus on the near side."""
        a = math.radians(azimuth); q = math.sqrt(max(0, r * r - (y - y0) ** 2)); return f0 + q * math.cos(a), y, q * math.sin(a)

    def facing(s, azimuth, y=0):
        a = math.radians(azimuth); return s.spin(math.cos(a) * .97, y, math.sin(a) * .97)[2]

    def ball(s, lump, ramp, f, y, a, r, ry=None, flat=1.0): X, Y, z = s.at(f, y, a); lump.ball(ramp, X, Y, r * K, (ry or r) * K, z=z * flat, rz=r * K); return lump

    def tube(s, lump, ramp, pts):
        """A tapering lock through (f, y, a, radius) points."""
        q = [(*s.at(*p[:3]), p[3] * K) for p in pts]
        for a, b in zip(q, q[1:]):
            n = max(1, round(math.dist(a[:3], b[:3]) / max(1.0, min(a[3], b[3]) * .22)))
            for i in range(n + (b is q[-1])): t = i / n; x, y, z, r = (u + (v - u) * t for u, v in zip(a, b)); lump.ball(ramp, x, y, max(.6, r), z=z)
        return lump


# ---- hair ----------------------------------------------------------------------------------------------------------------------
SHELL = 34.6


def lock(h, ramp, azimuth, tip, wide=7.4, seed=0, crown=(-7, 0), out=0.0, wave=0.0, sweep=0.0, lift=0.0, z=0.0, rows=11):
    """One lock from the crown over the skull at an azimuth (0 = over the nose, minus = near side); below the ear it hangs."""
    a0 = math.radians(azimuth); pts = []; low = max(tip, -SHELL + 3); length = low + SHELL
    for i in range(rows):
        t = i / (rows - 1); y = -SHELL + 2.2 * (1 - t) ** 3 + length * t ** 1.35; a = a0 + math.radians(sweep) * t * t
        q = math.sqrt(max(0, SHELL ** 2 - min(0, y) ** 2)) if y < 0 else SHELL * (1 - .10 * min(1, y / 50)); q += out * t + lift * math.sin(t * math.pi) + (wave * math.sin(t * 9 + seed) if wave else 0); g = max(0, 1 - t * 2.4)
        pts.append((-3 + math.cos(a) * q * (1 - g) + crown[0] * g, y - 4 - lift * .5 * math.sin(t * math.pi), math.sin(a) * q * (1 - g) + crown[1] * g, wide * (.86 + .3 * math.sin(t * math.pi * .8)) * (1 if t < .55 else max(.10, 1 - ((t - .55) / .45) ** 1.5))))
    x0, y0, _ = h.at(*pts[2][:3]); x1, y1, _ = h.at(*pts[-1][:3]); strand = fur(1, math.degrees(math.atan2(y1 - y0, x1 - x0)), 16 * K, 1.9 * K, seed)
    h.tube(h.c.lump(z=z * K, tex=lambda x, y: .9 * strand(x - x0, y - y0), soft=.6, flat=.8), ramp, pts)


def scalp(h, ramp, r=30.5, ball=7.4, low=0):
    x0, y0, _ = h.at(-7, -36); g = h.c.lump(tex=lambda x, y: .8 * (noise(math.atan2(y - y0, x - x0) * 9 + 40, math.hypot(x - x0, y - y0) / 26, 5) - .5) * 2, flat=.8, soft=3)
    for i in range(11):
        p = 6 + i * 13
        for j in range(max(1, round(math.sin(math.radians(p)) * 17))):
            n = max(1, round(math.sin(math.radians(p)) * 17)); a = j / n * 360 - 180; edge = 50 + 46 * ease((abs(a) - 46) / 50) + 30 * ease((abs(a) - 105) / 40) + low
            if p <= edge: h.ball(g, ramp, -3 + r * math.sin(math.radians(p)) * math.cos(math.radians(a)), -5 - r * math.cos(math.radians(p)), r * math.sin(math.radians(p)) * math.sin(math.radians(a)), ball)


FRINGE = {'short': [(-68, -1), (-54, -8), (-41, -6), (-28, -10), (-15, -6), (-2, -10), (11, -6), (25, -10), (39, -6), (54, -8)], 'spiky': [(-66, -2), (-50, -11), (-36, -5), (-22, -13), (-8, -5), (7, -13), (22, -6), (38, -12), (54, -6)],
          'swept': [(-78, 2), (-64, -1), (-50, -3), (-36, -6), (-22, -9), (-8, -12), (8, -14), (24, -14), (42, -10)], 'part': [(-76, 10), (-64, 4), (-52, -4), (-38, -11), (-24, -16), (28, -12), (42, -3), (56, 4)],
          'bob': [(-70, 2), (-56, -3), (-43, -5), (-30, -6), (-17, -5), (-4, -6), (9, -5), (22, -6), (36, -5), (52, 0)], 'long': [(-74, 8), (-60, 0), (-46, -6), (-32, -9), (-18, -11), (-4, -11), (10, -10), (24, -8), (38, -4), (54, 4)]}


def hair(h, q):
    st = q.style; kind = {'twin': 'bob', 'bun': 'bob', 'wavy': 'long'}.get(st, st); ramp = q.hair
    if kind == 'mohawk':
        scalp(h, [ramp[max(0, n - 1)] for n in range(6)], 30.2, 5.6)
        for i in range(11):
            p = math.radians(-46 + i * 15); f, y = -3 + 33 * -math.sin(p), -5 - 33 * math.cos(p); d = 17 + 5 * math.sin(i / 10 * math.pi); u, v = -math.sin(p + .34), -math.cos(p + .34)
            g = h.c.lump(z=i % 2, tex=(lambda b: lambda x, y: .9 * b(x, y))(fur(1, math.degrees(math.atan2(v, u * math.sin(h.t))), 14 * K, 1.9 * K, i)), soft=.6, flat=.8); h.tube(g, ramp, [(f, y, 0, 8), (f + u * d * .55, y + v * d * .55, 0, 7), (f + u * d, y + v * d, 0, .8)])
        for i in range(5): lock(h, ramp, -12 + i * 6, -20 + abs(i - 2) * 2, 5, i)
        return
    if kind == 'curly':
        scalp(h, ramp); golden = 2.39996
        for i in range(120):
            y = 1 - (i + .5) / 120 * 1.72; r = math.sqrt(max(0, 1 - y * y)); a = i * golden; f, s = math.cos(a) * r, math.sin(a) * r; az = abs(math.degrees(math.atan2(s, f))); edge = .60 - .92 * ease((az - 46) / 56) - .34 * ease((az - 110) / 40)
            if y < edge or h.spin(f, -y, s)[2] < -.55: continue
            R = 34 + i % 3 * 1.3; X, Y, _ = h.at(-3 + f * R, -5 - y * R, s * R); g = h.c.lump(tex=(lambda X, Y: lambda x, e: .95 * math.sin(math.hypot(x - X, e - Y) * 1.5 / K + math.atan2(e - Y, x - X)))(X, Y), flat=.8); h.ball(g, ramp, -3 + f * R, -5 - y * R, s * R, 8.4 + i * 7 % 5 * .35)
        return
    scalp(h, ramp); low = {'long': 88, 'wavy': 84, 'bob': 30, 'twin': 15, 'bun': 10}.get(st, 19 if st != 'spiky' else 17); near = {'long': 62, 'wavy': 58, 'bob': 25, 'twin': 21, 'bun': 24}.get(st, 4); wave = 1.7 if st == 'wavy' else 0
    for i in range(13):                                                   # the back, from ear to ear
        a = 98 + i * 13.6; lock(h, ramp, a if a <= 180 else a - 360, low - 3 * abs(i - 6) * (.5 if low > 40 else .28) - i % 2 * 3, 8.6 if low > 40 else 7.6, 20 + i, out=(3 if low > 40 else 1.5 if st == 'bob' else -3), wave=wave)
    for i, a in enumerate((-84, -95, 84, 95)): lock(h, ramp, a, near - (0 if i % 2 else 5), 6.2 if near > 10 else 7, 40 + i, out=1.6 if near > 10 else 0, wave=wave * .7, z=.6)
    if near < 10: [lock(h, ramp, side * a, tip, 5.6, 50 + a, out=1.0, z=1.0) for side in (-1, 1) for a, tip in ((72, 9), (80, 15 if q.lady else 12))]
    crown = {'part': (-4, 9), 'long': (-5, 7), 'swept': (-6, 13)}.get(kind, (-7, 0))
    for i, (a, tip) in enumerate(FRINGE[kind]): lock(h, ramp, a, tip, 6.8 if kind != 'swept' else 7.6, i, crown, out=1.8, sweep=-16 if kind == 'swept' else 0, lift=2.2 if kind in ('part', 'swept') else 1.2, z=1.2 + i % 3 * .7)
    if kind == 'spiky':
        for i in range(26):
            y = .98 - i / 26 * .95; r = math.sqrt(1 - y * y); a = i * 2.39996; f, s = math.cos(a) * r, math.sin(a) * r
            if f > .52 and y < .72 or not -.7 < h.spin(f, -y, s)[2] < .66: continue    # none points straight at us
            d = 52 + i % 3 * 3; X, Y, _ = h.at(-3 + f * 28, -5 - y * 28, s * 28); X1, Y1, _ = h.at(-3 + f * d - 4, -5 - y * d, s * d); g = h.c.lump(z=.4, tex=(lambda b, X, Y: lambda x, e: .9 * b(x - X, e - Y))(fur(1, math.degrees(math.atan2(Y1 - Y, X1 - X)), 14 * K, 1.8 * K, i), X, Y), soft=.6, flat=.8); h.tube(g, ramp, [(-3 + f * 28, -5 - y * 28, s * 28, 9), (-3 + f * 41 - 1, -5 - y * 41, s * 41, 6.4), (-3 + f * d - 5, -5 - y * d + 1, s * d, .7)])
    if st == 'twin':
        for side in (-1, 1):
            f, s = -16, side * 30; g = h.c.lump(z=2, tex=fur(1, 80, 18 * K, 2 * K, 7), soft=.8, flat=.7); h.tube(g, ramp, [(f, -8, s, 6), (f - 9, -2, s + side * 9, 9.6), (f - 14, 16, s + side * 12, 9.8), (f - 12, 36, s + side * 9, 7), (f - 16, 54, s + side * 9, 1)]); h.ball(h.c.lump(z=5), q.accent, f - 2, -8, s + side * 3, 5.6, 5)
    if st == 'bun': X, Y, _ = h.at(-29, -29, -6); h.ball(h.c.lump(z=4, tex=lambda x, y: .85 * math.sin(math.atan2(y - Y, x - X) * 3 + math.hypot(x - X, y - Y) * .7 / K), flat=.8), ramp, -29, -29, -6, 15.4); h.tube(h.c.lump(z=9), q.accent, [(-22, -22, -12, 3), (-17, -29, -12, 3), (-18, -36, -8, 3)])


def rose(c, x, y, z, r, ramp): c.lump(z=z, tex=lambda a, e: 1.0 * math.sin(math.hypot(a - x, e - y) * 1.9 / K + math.atan2(e - y, a - x) * 2), flat=.9).ball(ramp, x, y, r * K)


def garland(h):
    for i in range(13):
        b = math.radians(-78 + i * 13); f, y, s = 5 - 4 * abs(math.sin(b)), -5 - 38 * math.cos(b), 38 * math.sin(b); X, Y, z = h.at(f, y, s)
        if h.spin(0, -math.cos(b), math.sin(b))[2] < -.45: continue
        for d in (-1, 1): h.tube(h.c.lump(z=3), LEAFY, [(f, y, s, 2), (f + d * 6, y - 3, s * 1.06, .8)])
        rose(h.c, X, Y, z + 5 + i % 2, (4.4, 5.4, 6)[i % 3], ROSES[(1, 0, 2)[i % 3]])


# ---- body ----------------------------------------------------------------------------------------------------------------------
class Body(couple.Big):
    def __init__(s, clay, lean, ox): s.c, s.k, s.ox, s.oy = clay, K, ox, OY; s.lean = lean; s.tilt(lean, 82, 210)
    def lump(s, z=0, **k): return couple.Part(s, s.c.lump(z=(z - 52) * K, **k))


def reach(shoulder, hand, upper, lower):
    """Where the elbow is: always below the line from shoulder to hand."""
    (x, y), (u, v) = shoulder, hand; d = min(math.dist(shoulder, hand), (upper + lower) * .995); a = (upper ** 2 - lower ** 2 + d * d) / (2 * d); q = math.sqrt(max(0, upper ** 2 - a * a)); n = math.dist(shoulder, hand) or 1; e, g = (u - x) / n, (v - y) / n; return x + e * a - g * q, y + g * a + e * q


def palm(g, skin, x, y, angle, spread, z):
    """A hand with the fingers along an angle, thumb towards the partner's cheek."""
    ca, sa = math.cos(math.radians(angle)), math.sin(math.radians(angle)); p = lambda a, b: (x + a * ca - b * sa, y + a * sa + b * ca)
    g.lump(z=z, flat=.6, soft=2).ball(skin, *p(0, 0), 6.2, 5.6, a=angle).ball(skin, *p(4, 1), 5.4, 5.2, a=angle)
    for i in range(4): b = -4.2 + i * 2.8; e = b * (1 + spread * .5); m = 11.4 - abs(i - 1.4) * 1.3; g.lump(z=z + 1.6 - i * .3, flat=.8).limb(skin, (*p(6, b), 2.2), (*p(6 + m * .55, b + (e - b) * .5 - .5), 2.05), (*p(6 + m, e), 1.6))
    g.lump(z=z + 2.4, flat=.8).limb(skin, (*p(-1, -4.6), 2.6), (*p(4.4, -8.6), 2.2), (*p(9, -10.4), 1.7))


def dress(g, q, hand, angle, spread, front):
    fold = lambda x, y: .95 * math.sin((x - g.at(82, 0)[0]) / max(8, (y - g.at(0, 96)[1])) * 24) + .3 * math.sin(y * .09); g.lump(z=-3, tex=fold, flat=.5).slab(DRESS, [(68, 126), (96, 126), (108, 146), (126, 176), (134, 214), (22, 214), (34, 176), (54, 146)], rise=5)
    g.lump(z=-2, flat=.6, tex=lambda x, y: .4).ball(q.skin, 82, 107, 17, 9.5); g.lump(z=2, tex=lambda x, y: .22 * math.sin(x * .8 / K) * math.sin(y * .8 / K)).limb(DRESS, (82, 118, 12.6), (82, 122, 13), (82, 128, 12)); [g.lump(z=16).ball(LACE, 69 + i * 4.2, 108.5 + 3.4 * math.sin(i / 6 * math.pi), 2.6) for i in range(7)]
    g.lump(z=13).limb(q.accent, (69, 127, 3.2), (82, 129.5, 3.2), (95, 127, 3)); g.lump(z=3).ball(DRESS, 100, 109, 10, 9)
    e = reach((62, 113), hand, 31, 34); g.lump(z=24).limb(q.skin, (62, 113, 6.4), (*e, 5.6), (hand[0] - 5 * math.cos(math.radians(angle)), hand[1] - 5 * math.sin(math.radians(angle)), 4.4)); palm(g, q.skin, *hand, angle, spread, 30 if front else 25)
    g.lump(z=26, tex=lambda x, y: .8 * math.sin(math.atan2(y - g.at(0, 104)[1], x - g.at(62, 0)[0]) * 7)).ball(DRESS, 62, 111, 12, 10.4); g.lump(z=30).limb(LACE, (55, 119, 2.2), (62, 121, 2.4), (69, 118, 2.2)); [g.lump(z=20, gloss=.8).ball(PALE, 73.5 + i * 3.4, 99.5 + 3.4 * math.sin(i / 5 * math.pi), 1.5) for i in range(6)]


def coat(g, q, hand, angle, spread, front):
    cloth = fur(.28, 70, 6, 1.4, 3); g.lump(z=0, tex=cloth, flat=.6).slab(NAVY, [(64, 103), (100, 103), (106, 122), (103, 150), (108, 214), (54, 214), (60, 150), (57, 122)], rise=6); g.lump(z=8).slab(PALE, [(77, 101), (95, 101), (93, 118), (88, 128), (80, 116)], rise=1.6)
    g.lump(z=9, tex=lambda x, y: .4 * math.sin((x + y) * 1.2 / K)).slab(q.accent, [(79, 121), (88, 127), (96, 119), (98, 150), (89, 156), (80, 150)], rise=1.8); g.lump(z=16, gloss=.7).ball(GOLD, 88.5, 133, 1.7)
    g.lump(z=12, tex=cloth).slab(NAVY, [(66, 102), (77, 101), (82, 124), (78, 131), (66, 118)], rise=1.8); g.lump(z=12, tex=cloth).slab(NAVY, [(97, 101), (101, 104), (103, 116), (95, 128), (92, 120)], rise=1.8); [g.lump(z=14).limb(GOLD, a, b_) for a, b_ in (((77, 102, .8), (81.4, 123, .8)), ((81.4, 124, .8), (78, 131, .8)), ((96.6, 102, .7), (92.4, 120, .7)))]
    g.lump(z=15, tex=fur(.6, 90, 6, 2)).limb(PALE, (87, 104, 4.4), (88, 112, 5.2), (88, 120, 2.6)); g.lump(z=19, gloss=.8).ball(GOLD, 87.4, 106, 2.4); g.lump(z=13).limb(PALE, (74, 101, 3.2), (84, 104, 3.4), (96, 101, 3)); g.lump(z=-2, tex=cloth).limb(NAVY, (102, 112, 8), (109, 128, 7), (113, 139, 5.6))
    ca, sa = math.cos(math.radians(angle)), math.sin(math.radians(angle)); p = lambda n: (hand[0] - n * ca, hand[1] - n * sa); e = reach((61, 113), p(11), 31, 27); g.lump(z=22, tex=cloth).limb(NAVY, (61, 113, 10), (*e, 8), (*p(12), 6.6)); g.lump(z=26).limb(PALE, (*p(10), 6), (*p(6.6), 5.6)); g.lump(z=28, gloss=.8).ball(GOLD, *p(9), 1.5); palm(g, q.skin, *hand, angle, spread, 30 if front else 25)
    [g.lump(z=16 + i % 2).limb(LEAFY, (70, 119, 2), (70 + (-6, 6, 1)[i], 119 + (4, 3, 8)[i], .8)) for i in range(3)]; couple.rose(g, 70, 117, 5, ROSES[0], 18); couple.rose(g, 74.5, 121, 3.4, ROSES[1], 18)


# ---- face ----------------------------------------------------------------------------------------------------------------------
class Pen:
    def __init__(s): s.im = kit.im; s.px = kit.im.load()
    def dot(s, x, y, col, n=1, over=None):
        for a in range(n):
            for e in range(n):
                X, Y = int(x + a), int(y + e)
                if 0 <= X < W and 0 <= Y < H and s.px[X, Y][3] and (over is None or s.px[X, Y][:3] in over): s.px[X, Y] = tuple(bytes.fromhex(col)) + (255,)
    def line(s, pts, col, thick, over=None):
        for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
            n = max(1, round(math.hypot(x1 - x0, y1 - y0) * 1.5)); [s.dot(x0 + (x1 - x0) * i / n, y0 + (y1 - y0) * i / n, col, thick, over) for i in range(n + 1)]


def eye(h, q, pen, side, open_):
    """One eye on the round of the face. It narrows as the head turns, and the lid comes down over it."""
    az, y = 25 * side, 5.4; turn = h.facing(az)
    if turn < .16: return
    X, Y, _ = h.at(*h.on(az, y, 31.5)); wide, high = 14.6 * K / 2 * min(1, turn * 1.04 + .05), 18 * K / 2; u = [h.at(*h.on(az + d, y, 31.5))[:2] for d in (-6, 6)]; slope = (u[1][1] - u[0][1]) / ((u[1][0] - u[0][0]) or 1); outer = side; lash = '2a1220'; skin = q.skin[3]
    shut = 1 - open_; arch = lambda m: math.sqrt(max(0, 1 - m * m * .94)); top = lambda m: .62 * shut - arch(m) * (.10 + .90 * open_); low = lambda m: arch(m) * (1 - .30 * shut)   # both lids stay round while they close
    if open_ > .08:
        for j in range(math.ceil(high * 2) + 1):
            for i in range(math.ceil(wide * 2) + 1):
                a, e = i - wide, j - high; m, v = a / wide, e / high
                if m * m + v * v > 1.02: continue
                if v < top(m) or v > low(m): pen.dot(X + a, Y + e + a * slope, skin if v < top(m) - .14 or v > low(m) else q.skin[2]); continue
                col = 'fffaf4' if v > max(-.45, top(m) + .34) else 'd8c4d8'; ix = (a - wide * .16) / (wide * .80); r = ix * ix + (v * 1.02) ** 2
                if r < .94: n = 1 + couple.clip4((v + .75) * 2.6); col = q.eyes[n] if r < .72 else q.eyes[max(0, n - 1)]
                if (ix / .46) ** 2 + ((v + .04) / .46) ** 2 < 1: col = mix(q.eyes[0], '0c0410', .5)
                pen.dot(X + a, Y + e + a * slope, col)
        s = 3 if wide > 6 else 2; v = max(-.46, top(-.3) + .16)
        if open_ > .3: pen.dot(X - wide * .30, Y - high * -v - wide * .3 * slope, 'ffffff', s); pen.dot(X + wide * .42 - 1, Y + high * .40, mix(q.eyes[5], 'ffffff', .5), max(1, s - 1))
    n = round(wide * 8)
    for i in range(-n, n + 1):                                            # the lash line rides on the edge of the lid
        m = i / n; v = top(m) if open_ > .08 else .30 + .42 * (1 - m * m); thick = (2.4 if q.lady else 1.9) * K * (.55 + .45 * (m * outer + 1) / 2)
        for t in range(max(2, round(thick * (1 - .25 * shut)))): pen.dot(X + m * wide * 1.10, Y + v * high - t * .8 + .6 + m * wide * slope, lash)
    if q.lady:
        for m in range(3 if shut > .8 else 2):
            for t in range(round((4.2 - m * .8) * K)): v = (.34 + m * .10) if shut > .8 else max(-.30 - m * .34, top(.9)); down = .55 if shut > .8 else -.75 + 1.2 * shut; pen.dot(X + outer * (wide * (1.04 - m * .26) + t * .8), Y + v * high + t * down + outer * wide * slope, lash)


def face(h, q, pen):
    m = h.m; skin = {tuple(bytes.fromhex(s)) for s in q.skin[1:]}; ink = '7a2434' if not q.mine else q.skin[0]
    for side in (-1, 1):
        t = h.facing(37 * side)
        if t > .12:
            X, Y, _ = h.at(*h.on(37 * side, 17, 32)); rx, ry = 7 * K * max(.3, t), 3.9 * K
            for j in range(-math.ceil(ry), math.ceil(ry) + 1): [pen.dot(X + i, Y + j, q.blush, 1, skin) for i in range(-math.ceil(rx), math.ceil(rx) + 1) if (i / rx) ** 2 + (j / ry) ** 2 <= 1]
        eye(h, q, pen, side, m['eyes'])
        if h.facing(26 * side) > .1: up = 1.4 * m['eyes']; pen.line([h.at(*h.on(side * a, y - up, 33))[:2] for a, y in ((14, -10.6), (22, -12.6), (31, -12.4), (39, -10))], q.brow, 2, None)
    if m['turn'] < 74: X, Y, _ = h.at(33.6, 11.6, 0); pen.line([(X - 2, Y), (X + 1, Y + 1.4)], q.skin[1], 2, skin)
    side = ease((m['turn'] - 52) / 24); ends = 13 + 8 * side; curl = (2.6 - .8 * side) * m['smile']; pts = [h.at(*h.on(-ends + i * (ends + 13 - 11 * side) / 9, 17.2 - curl * (1 - i * (ends + 13 - 11 * side) / 9 / ends) ** 2, 30.6, y0=1))[:2] for i in range(10)]
    if m['smile'] > .12 and len(pts) > 1: pen.line(pts, ink if q.mine else mix(q.skin[1], ink, .45 + .55 * m['smile']), 2 if side < .6 else 1, skin | {tuple(bytes.fromhex(q.lip))})


def posed(side, frame):
    h = Head(Clay(W, H), side, frame / 2); h.ox += LIPS - h.at(31.9, 17)[0]; return h


def frame(q, side, f):
    h = posed(side, f); c, m = h.c, h.m; lean = 2 + m['x'] * .9; g = Body(c, lean, h.ox); front = side == 'hero'; t = m['hand']
    # the hero's hand rises to the other's cheek; the other's goes round the hero's waist
    start, end = ((108, 131), (133, 108)) if front else ((108, 131), (124, 126)); hand = (start[0] + (end[0] - start[0]) * t, start[1] + (end[1] - start[1]) * t + 5 * math.sin(t * math.pi)); angle = (6 - 50 * t) if front else 6 + 10 * t; hand = Turned(-lean, 82, 210)(*hand); angle -= lean
    (dress if q.lady else coat)(g, q, hand, angle, 0, front)
    c.pose(0, 0, 0); x, y = Turned(lean, 82, 210)(82, 104); X, Y, _ = h.at(-7, 18); c.lump(z=-64 * K, tex=lambda x, y: -.6).limb(q.skin, (X, Y, 9 * K), (h.ox + x * K, OY + y * K, 9 * K))
    flat = .13; skull = c.lump(z=0, flat=flat, soft=3, tex=lambda x, y: .86); part = lambda f_, y_, r, ry=None, s=0: h.ball(skull, q.skin, f_, y_, s, r, ry, flat)
    part(-1, -4, 33); wide = 22.5; part(8, 10, wide, 18.4); part(18, 20.4, 8.8, 8)
    for i in range(6): k = i / 5; part(30 + 4.0 * k, 1 + 8 * k, 3.8 - 1.5 * k)
    p = m['pout']; part(26.6, 17.6, 4.6)
    lips = c.lump(z=1.2, flat=flat); ramp = [q.lip] * 4 + [q.blush] * 2 if q.mine else [mix(q.lip, q.skin[3], .30)] * 4 + [mix(q.lip, q.skin[4], .55)] * 2; [h.ball(lips, ramp, f_ + p * .7, y_, 0, r, None, flat) for f_, y_, r in ((29.4, 15.8, 1.3 + .6 * p), (28.8, 18.3, 1.4 + .7 * p))]
    if q.style not in ('long', 'wavy', 'bob', 'twin', 'curly', 'bun'):
        for s in (-1, 1): h.ball(c.lump(z=2), q.skin, -3, 4, s * 32, 6.4, 8.4); h.ball(c.lump(z=6), [q.skin[1]] * 3 + [q.skin[2]] * 3, -2, 5, s * 33, 2.6, 4.6)
    hair(h, q)
    if q.lady: garland(h)
    c.fire(); face(h, q, Pen()); return kit.im


class Turned:
    def __init__(s, a, px, py): s.a, s.px, s.py = math.radians(a), px, py
    def __call__(s, x, y): u, v = x - s.px, y - s.py; return s.px + u * math.cos(s.a) - v * math.sin(s.a), s.py + u * math.sin(s.a) + v * math.cos(s.a)


# ---- what is laid over a frame: glasses, a patch, the veil ---------------------------------------------------------------------
def worn(job):
    kind, f = job; h = posed('hero', f); im = kit.im; px = im.load()
    def dab(az, y, r, col, n=2):
        if h.facing(az) < .04: return
        X, Y, _ = h.at(*h.on(az, y, r)); [px.__setitem__((int(X + a), int(Y + e)), tuple(bytes.fromhex(col)) + (255,)) for a in range(n) for e in range(n) if 0 <= X + a < W and 0 <= Y + e < H]
    if kind == 'glasses':
        for side in (-1, 1):
            for k in range(240): t = k / 120 * math.pi; dab(25 * side + math.cos(t) * 18.5, 5.8 + math.sin(t) * 11.2, 33.4, 'fff6ea' if 150 < k < 172 else '4a2c30' if k % 240 > 24 else '8a5a48')
            for k in range(50): dab(side * (44 + k * .5), 4.4 - k * .02, 33.8, '4a2c30')
        for k in range(30): dab(-7 + k * .5, 4 - 1.2 * math.sin(k / 29 * math.pi), 34.2, '4a2c30')
    else:
        for k in range(500): t = k / 500; dab(26 - 200 * t, -4 - 15 * math.sin(min(1, t * 2.1) * math.pi / 2) + 9 * max(0, t - .48) * 2, 37.4 if t > .16 else 34.4, '2a1c28')
        for a in range(-40, 41):
            for e in range(-44, 45):
                u, v = a / 40, e / 44
                if u * u + v * v <= 1: dab(25 + u * 17.4, 5.4 + v * 10.8, 33.6, '241826' if u + v > .5 else '4a3850' if u + v < -.7 else '34263a')
    return im.copy()


def veil(job):
    """Tulle, pinned behind the flowers, over the back of the head and down. Sheer, so only the game can lay it over the hair."""
    side, f = job; h = posed(side, f); a_ = {}
    for i in range(241):
        c = i / 240; b = math.radians(-4 - 78 * c); start = (-.02 - .10 * c, -math.cos(b), math.sin(b)); end = math.radians(-180 + 78 * c); fold = 66 + 62 * max(0, math.sin(c * 23 + noise(c * 4, 1, 2) * 3)) + (84 if c > .985 else 0)
        for j in range(370):
            t = min(1, j / 110); d = max(0, j - 110) * .6; q = [u + (v - u) * t for u, v in zip(start, (math.cos(end), 0, math.sin(end)))]; n = math.hypot(*q); f_, y, s = (v / n * (38.6 + 3 * t) for v in q); X, Y, z = h.at(f_ - 3, y - 5, s)
            if z < -9 and t > .3: continue
            X -= K * ((.12 + .88 * (1 - c)) * 34 * (d / 100) ** .72 + 1.3 * math.sin(d * .09 + c * 6 + f * .13) * min(1, d / 20)); Y += d * K        # from here it falls, whatever the head does
            v = fold * min(1, .55 + t * .9) + (46 if t < .05 else 0)
            for p in ((int(X), int(Y)), (int(X) + 1, int(Y))):
                if 0 <= p[0] < W and 0 <= p[1] < H: a_[p] = max(a_.get(p, 0), v)
    im = Image.new('RGBA', (W, H)); px = im.load()
    for p, v in a_.items(): px[p] = (255, 250, 252, min(236, int(v) // 14 * 14))
    return im


def picture(job):
    name, args, side, f = job; return couple.coded(frame(couple.Look(*args), side, f))


def bound(frames):
    sheet = Image.new('RGBA', (W * COLUMNS, H * -(-FRAMES // COLUMNS))); [sheet.paste(im, (i % COLUMNS * W, i // COLUMNS * H)) for i, im in enumerate(frames)]; return sheet


def make_kiss(only=None):
    """Every frame of one person in one picture, kept as a .bytes file: Unity then stores it as small as it is here."""
    save = lambda im, name: im.save(os.path.join(couple.OUT, name + '.bytes'), 'PNG', optimize=True)
    with Pool(5) as pool:
        for name, q in couple.jobs():
            if not only or name in only: save(bound(pool.map(picture, [(name, q, 'hero' if name.startswith('hero') else 'spouse', f) for f in range(FRAMES)], chunksize=2)), 'kiss_' + name)
        if not only or 'worn' in only:
            for kind in ('glasses', 'patch'): save(bound(pool.map(worn, [(kind, f) for f in range(FRAMES)], chunksize=4)), 'kiss_' + kind)
            for side in ('hero', 'spouse'): save(bound(pool.map(veil, [(side, f) for f in range(FRAMES)], chunksize=4)), 'kiss_veil_' + side)


if __name__ == '__main__':
    import sys
    make_kiss(sys.argv[1:])
