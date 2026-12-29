"""Plumhollow's cliff: the five governors of the town, carved out of the rock above it, with the falls, the ledges and the pines between them.

Run from this folder with Pillow installed:  python3 hollow_cliff.py faces   shows the five heads;   python3 hollow_cliff.py pack   writes the sheet."""
import math, os, random, sys
from PIL import Image, ImageDraw
import kit, vista as v, hollow_town as town
from forge import Fine, Light, Tex, folds, rock, strands
from clay import noise
from kit import mix
from crag import Wall

CARVED = '2a2340 443b58 625870 837887 a3979a c1b4a6 dccdb0 f3e5c2'.split()      # where the chisel has been: paler and warmer than the wall round it
DEEP = '1a1530 28213e 3a3250 4f4763 675d74 7f7484 978b92 b0a49e'.split()        # the hollows
GILT = '4a2a1c 74451f a36a26 cc9434 e8bb56 f6da86 fff2bd fffbe4'.split()        # what is left of the gold leaf
SUN = Light(rim='ffdca4', side=(.85, -.30), strength=.55, key=.86, amb=.34, way=(-.52, -.62, .58), ink=.34, brush=.07, contact=.30, shadow=.95)
FIRE = Light(rim='ff9a4a', side=(.2, .9), strength=.35, key=1.05, amb=.10, way=(-.12, .80, .58), ink=.2, brush=.05, contact=.30, shadow=.80)
W, H = 432, 456                                                                  # eighteen by nineteen units, one of ours is a pixel
MID = W / 2


def arc(cx, cy, rx, ry, a0, a1, n=9, r=4, z=0, taper=0.0):
    """Points of a limb along an ellipse, degrees, 0 is to the right and 90 below."""
    out = []
    for i in range(n + 1):
        t = i / n; a = math.radians(a0 + (a1 - a0) * t); out.append((cx + math.cos(a) * rx, cy + math.sin(a) * ry, r * (1 - taper * abs(t * 2 - 1) ** 2), z))
    return out


def curve(*pts, n=7):
    """A smooth line through points of any length (Catmull and Rom)."""
    p = [pts[0], *pts, pts[-1]]; out = []
    for i in range(1, len(p) - 2):
        for k in range(n):
            t = k / n; out.append(tuple(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3) for a, b, c, d in zip(p[i - 1], p[i], p[i + 1], p[i + 2])))
    return out + [tuple(pts[-1])]


class Placed:
    """Lets a figure be modelled in units of its own and stand anywhere, at any size, on a larger picture."""
    def __init__(s, f, x=0, y=0, k=1.0, z=0): s.f, s.x, s.y, s.k, s.z = f, x, y, k, z
    def lump(s, z=0, soft=1.6, tex=None, **q):
        if tex and s.k != 1: tex = Tex(tex.kind, tex.amp, tex.angle, tex.long * s.k, tex.wide * (1 if tex.kind == 2 else s.k), tex.seed, tex.at, tex.shine)
        return _Set(s, s.f.lump(z=s.z + z * s.k, soft=soft * s.k, tex=tex, **q))


class _Set:
    def __init__(s, p, g): s.p, s.g = p, g
    def ball(s, ramp, x, y, rx, ry=None, z=0, rz=None, a=0): p, k = s.p, s.p.k; ry = ry or rx; s.g.ball(ramp, p.x + x * k, p.y + y * k, rx * k, ry * k, z=z * k, rz=(rz or min(rx, ry)) * k, a=a); return s
    def limb(s, ramp, *pts, z=0): p, k = s.p, s.p.k; s.g.limb(ramp, *((p.x + q[0] * k, p.y + q[1] * k, q[2] * k, (q[3] if len(q) > 3 else 0) * k) for q in pts), z=z * k); return s
    def slab(s, ramp, pts, z=0, rise=2.0, wide=None, belly=0.0, deep=0.0, tilt=(0, 0)): p, k = s.p, s.p.k; s.g.slab(ramp, [(p.x + x * k, p.y + y * k) for x, y in pts], z=z * k, rise=rise * k, wide=(wide or rise) * k, belly=belly * k, deep=deep * k, tilt=tilt); return s


class Head:
    """What the five have in common; each one's own look is told in numbers and in the names of their eyes and mouth."""
    def __init__(s, on, wide=1.0, jaw=1.0, cheek=1.0, brow=0.0, thick=1.0, eye='open', lips='calm', nose=1.0, chin=1.0, seed=1):
        s.f = on; s.wide, s.jaw, s.cheek, s.brow, s.thick, s.eye, s.lips, s.nose, s.chin, s.seed = wide, jaw, cheek, brow, thick, eye, lips, nose, chin, seed

    def lump(s, z=0, **k): return s.f.lump(z=z, **k)

    def face(s):
        c, wd, f = MID, s.wide, s.lump(z=0, soft=34)
        f.ball(CARVED, c, 206, 104 * wd, 120, z=0, rz=76); f.ball(CARVED, c, 262, 88 * wd * s.jaw, 78, z=4, rz=70); f.ball(CARVED, c, 156, 90 * wd, 62, z=20, rz=50)
        for q in (-1, 1): f.ball(CARVED, c + q * 55 * wd, 252, 40 * s.cheek, 33 * s.cheek, z=30, rz=38 * s.cheek)
        f.ball(CARVED, c, 288, 40, 38, z=38, rz=25); f.ball(CARVED, c, 326, 33 * s.jaw * s.chin, 24 * s.chin, z=34, rz=30)
        n = s.nose                                                                # brow and nose are one stroke of the chisel
        s.lump(z=0, soft=14).limb(CARVED, (c, 186, 7 * n, 58), (c, 210, 9 * n, 69), (c, 234, 12.5 * n, 80), (c, 248, 15.5 * n, 85)).ball(CARVED, c - 16 * n, 253, 11 * n, 9 * n, z=70, rz=14).ball(CARVED, c + 16 * n, 253, 11 * n, 9 * n, z=70, rz=14)
        t, up = s.thick, s.brow
        for q in (-1, 1):
            s.lump(z=0, soft=9, tex=strands(.5, 3.4, 40, s.seed, .05) if t > .9 else None).limb(CARVED, *curve((c + q * 12, 187 + 7 * up, 5 * t, 62), (c + q * 32, 175 + 2 * up, 8.5 * t, 66), (c + q * 60 * wd, 168 - 4 * up, 8.5 * t, 58), (c + q * 84 * wd, 177 - 7 * up, 5 * t, 40), (c + q * 95 * wd, 188 - 8 * up, 2, 26)))
        return s

    def eyes(s):
        c, wd = MID, s.wide
        for q in (-1, 1):
            x, y = c + q * 46 * wd, 214
            if s.eye == 'glad':                                                   # shut with laughing: two thick bows
                s.lump(z=0, soft=10).ball(CARVED, x, y + 4, 31, 20, z=42, rz=20)
                s.f.lump(z=0, soft=3).limb(DEEP, *curve((x - 33, y + 11, 1.6, 66), (x - 17, y - 5, 4.6, 73), (x, y - 11, 5.6, 75), (x + 17, y - 5, 4.6, 73), (x + 33, y + 11, 1.6, 66)))
                s.lump(z=0, soft=5).limb(CARVED, *curve((x - 34, y + 4, 2.4, 66), (x - 18, y - 13, 5.6, 74), (x, y - 20, 6.6, 76), (x + 18, y - 13, 5.6, 74), (x + 34, y + 4, 2.4, 66)))
                [s.lump(z=0, soft=4).limb(CARVED, (x + q * 32, y + 6 + i * 7, 2.4, 50), (x + q * 46, y + 1 + i * 11, 1.2, 40)) for i in range(3)]; continue
            low = s.eye == 'low'
            if low:                                                               # a wide lid that has come down over most of it, and the look goes down to the town
                e = lambda t, dy: (x + q * t, y + dy - 5 * (t + 31) / 62)
                s.lump(z=0, soft=3).ball(CARVED, x, y - 2, 31, 18, z=44, rz=24)
                s.f.lump(z=0, soft=3).limb(DEEP, *curve((*e(-31, 6), 1.4, 58), (*e(-15, 14), 3.4, 66), (*e(1, 16), 4.0, 68), (*e(17, 13), 3.4, 66), (*e(35, 2), 1.8, 56)))
                [s.f.lump(z=0, soft=2).limb(DEEP, (*e(t, 14 - abs(t - 6) * .25), 1.8, 66), (*e(t + 6, 21 - abs(t - 8) * .25), .7, 64)) for t in (10, 19, 28)]
                s.lump(z=0, soft=4).limb(CARVED, *curve((*e(-33, 3), 1.6, 60), (*e(-15, 9), 2.6, 69), (*e(1, 11), 2.8, 71), (*e(17, 8), 2.6, 69), (*e(35, -1), 1.6, 58)))
                s.f.lump(z=0, soft=3).limb(DEEP, *curve((*e(-28, -7), 1.0, 60), (*e(-13, -18), 1.5, 65), (*e(1, -21), 1.7, 66), (*e(16, -19), 1.5, 65), (*e(32, -9), 1.0, 58)))
            else:
                hard = s.eye == 'hard'; lift = 11 if hard else 18; e = lambda t, dy: (x + q * t, y + dy - (4 if hard else 5) * (t + 31) / 62)          # t: -31 at the nose, 31 at the temple
                s.f.lump(z=0, soft=4).slab(DEEP, [e(-32, 7), e(-18, -lift * .74), e(2, -lift - 1), e(20, -lift * .72), e(33, 3), e(18, 13), e(0, 17), e(-18, 14)], z=56, rise=2, wide=4)
                s.f.lump(z=0, soft=3).slab(CARVED, [e(-28, 7), e(-16, -lift * .50), e(2, -lift * .86), e(18, -lift * .50), e(29, 3), e(16, 10), e(0, 14), e(-16, 11)], z=57, rise=9, wide=12)
                ix, iy = e(-1, 0); s.f.lump(z=0, soft=2).ball(DEEP, ix, iy, 12.5, 13, z=61, rz=8); s.f.lump(z=0).ball(DEEP[:3], ix, iy + 1, 7, 7.6, z=66, rz=5); s.f.lump(z=0).ball(CARVED, ix - 4.6, iy - 4.4, 4, 3.8, z=71, rz=4)     # a drilled iris with a spark left standing
                s.lump(z=0, soft=3).limb(CARVED, *curve((*e(-34, 8), 2.0, 62), (*e(-17, -lift * .90), 4.0, 72), (*e(2, -lift - 3), 4.8, 75), (*e(20, -lift * .84), 4.4, 71), (*e(37, 0), 2.6, 58)))
            s.lump(z=0, soft=6).limb(CARVED, *curve((x - q * 29, y + 11, 1.6, 58), (x - q * 14, y + 19, 2.8, 66), (x, y + 20.5, 3.2, 68), (x + q * 14, y + 15, 2.8, 66), (x + q * 30, y + 6, 1.6, 58)))
        return s

    def mouth(s):
        c, k = MID, s.lips
        if k == 'laugh':
            s.f.lump(z=0, soft=5).slab(DEEP, [(c - 46, 283), (c - 24, 290), (c, 292), (c + 24, 290), (c + 46, 283), (c + 38, 306), (c + 20, 320), (c, 324), (c - 20, 320), (c - 38, 306)], z=66, rise=3, wide=6)
            s.lump(z=0, soft=2).slab(CARVED, [(c - 38, 286), (c - 20, 291), (c, 293), (c + 20, 291), (c + 38, 286), (c + 33, 298), (c, 303), (c - 33, 298)], z=68, rise=6, wide=4); [s.f.lump(z=0).limb(DEEP, (c + i * 11, 292, .9, 74.5), (c + i * 10.4, 301, .9, 74.5)) for i in range(-2, 3)]
            s.lump(z=0, soft=5).limb(CARVED, *curve((c - 52, 278, 3, 64), (c - 26, 285, 5.4, 76), (c, 288, 5.4, 80), (c + 26, 285, 5.4, 76), (c + 52, 278, 3, 64))); s.lump(z=0, soft=5).limb(CARVED, *curve((c - 46, 290, 3, 64), (c - 30, 314, 6, 72), (c, 327, 7.5, 76), (c + 30, 314, 6, 72), (c + 46, 290, 3, 64)))
            [s.lump(z=0, soft=8).limb(CARVED, *curve((c + q * 30, 252, 3, 66), (c + q * 54, 268, 5, 62), (c + q * 66, 294, 3, 46))) for q in (-1, 1)]; return s
        w, m, full = dict(calm=(33, 4, 1.0), stern=(31, -6, .8), sweet=(27, 9, 1.15), smile=(36, 12, 1.0))[k]
        s.f.lump(z=0, soft=2).limb(DEEP, *curve((c - w - 2, 293 - m, 1.4, 64), (c - w * .5, 295, 2, 73), (c, 296, 2.2, 76), (c + w * .5, 295, 2, 73), (c + w + 2, 293 - m, 1.4, 64)))
        s.lump(z=0, soft=5).limb(CARVED, *curve((c - w, 291 - m, 2, 64), (c - w * .4, 288.5, 4.6 * full, 73), (c, 291, 3.8 * full, 75), (c + w * .4, 288.5, 4.6 * full, 73), (c + w, 291 - m, 2, 64)))
        s.lump(z=0, soft=5).limb(CARVED, *curve((c - w * .76, 297 - m * .5, 2, 64), (c, 303, 6.6 * full, 71), (c + w * .76, 297 - m * .5, 2, 64)))
        [s.lump(z=0, soft=5).ball(CARVED, c + q * (w + 7), 292 - m, 5, 7, z=56, rz=8) for q in (-1, 1)]; return s

    def ears(s, y=226, drop=True, lobe=1.0):
        c = MID
        for q in (-1, 1):
            x = c + q * (106 * s.wide + 8)
            s.lump(z=-6, soft=8).ball(CARVED, x, y, 33, 39, z=0, rz=24).ball(CARVED, x - q * 8, y + 36 * lobe, 14, 17 * lobe, z=2, rz=14)
            s.f.lump(z=2, soft=6).ball(DEEP, x + q * 2, y - 1, 20, 26, z=9, rz=14); s.lump(z=2, soft=5).limb(CARVED, *curve((x - q * 14, y - 22, 4, 14), (x + q * 6, y - 31, 5.6, 17), (x + q * 25, y - 12, 6, 17), (x + q * 22, y + 14, 6, 17), (x + q * 2, y + 31, 6, 17), (x - q * 12, y + 36, 5, 17)))
            if drop: s.f.lump(z=12, gloss=.3).ball(GILT, x - q * 8, y + 58 * lobe, 8, 11, z=6, rz=10)
        return s

    def robe(s, y=372):
        """Shoulders and a crossed collar, that go back into the rock."""
        c = MID; g = s.lump(z=-56, soft=40, tex=folds(.34, 84, 34, 200, s.seed)); g.ball(CARVED, c, 480, 214, 104, z=0, rz=64); g.ball(CARVED, c, 470, 120, 90, z=6, rz=58); g = s.lump(z=-30, soft=20); g.limb(CARVED, (c, 320, 50, 0), (c, 400, 58, 0))
        for q in (1, -1): s.lump(z=8 if q > 0 else 4, soft=6, tex=folds(.22, 62 * q, 12, 120, 2)).limb(CARVED, *curve((c - q * 66, y - 22, 14, 2), (c - q * 32, y + 22, 16, 12), (c + q * 14, y + 58, 17, 16), (c + q * 66, y + 104, 18, 14), (c + q * 120, y + 150, 18, 10)))
        for q in (1, -1): s.f.lump(z=22 if q > 0 else 18, gloss=.25).limb(GILT, *curve((c - q * 53, y - 26, 2.8, 2), (c - q * 20, y + 16, 3, 12), (c + q * 25, y + 52, 3, 16), (c + q * 78, y + 96, 3, 14), (c + q * 130, y + 140, 3, 10)))
        return s

    def beard(s, long=88, wide=1.0, tache=True, z=70, n=13):
        c = MID
        for i in range(n):
            u = (i / (n - 1)) * 2 - 1; L = long * (1 - .55 * abs(u) ** 1.4); sway = 9 * math.sin(i * 1.9 + s.seed)
            s.f.lump(z=0, soft=8, tex=strands(.80, 4.6, 70, i + s.seed, .10)).limb(CARVED, *curve((c + u * 80 * wide, 304 - 46 * abs(u) ** 2.0, 13, z - 30 - 26 * abs(u)), (c + u * 66 * wide, 326 - 12 * abs(u), 18, z - 15 - 26 * abs(u)), (c + u * 46 * wide + sway * .5, 330 + L * .48, 14, z - 18 - 30 * abs(u)), (c + u * 28 * wide + sway, 332 + L, 2.4, z - 32 - 30 * abs(u))))
        if tache:
            for q in (-1, 1): s.f.lump(z=0, soft=4, tex=strands(.7, 3.6, 40, q + 9, .10)).limb(CARVED, *curve((c + q * 3, 270, 5, 80), (c + q * 24, 273, 7.4, 78), (c + q * 48, 286, 6.4, 66), (c + q * 66, 312, 4.4, 54), (c + q * 72, 344, 1.8, 42)))
        return s

    def bushy(s, long=30):
        for q in (-1, 1):
            for i in range(5): x = MID + q * (16 + i * 17) * s.wide; s.f.lump(z=0, soft=5, tex=strands(.7, 3.4, 24, i, .10)).limb(CARVED, (x - q * 8, 180 + 3 * abs(i - 1.6), 8, 68 - i * 5), (x + q * 10, 172 + 3.2 * abs(i - 1.6), 7.4, 65 - i * 6), (x + q * (16 + long * .5), 178 + i * 5.0, 1.6, 54 - i * 6))
        return s

# ---- what the five wear on their heads ---------------------------------------------------------------------------------------------------------
def jade_crown(h):
    """The first: a tall crown of a founder, a disc in front and a pin through it."""
    c = MID; g = h.lump(z=30, soft=8); g.limb(CARVED, *curve((c - 92, 136, 13, -4), (c - 48, 116, 15, 22), (c, 110, 16, 30), (c + 48, 116, 15, 22), (c + 92, 136, 13, -4)))
    for i in range(5): x = c + (i - 2) * 31; t = 86 - 20 * abs(i - 2) ** 1.2; h.lump(z=22 - 5 * abs(i - 2), soft=5).slab(CARVED, [(x - 18, 116 + 4 * abs(i - 2)), (x - 15, 116 - t * .7), (x, 116 - t), (x + 15, 116 - t * .7), (x + 18, 116 + 4 * abs(i - 2))], rise=11, wide=9)
    h.f.lump(z=10, gloss=.2).limb(GILT, (c - 130, 84, 5, 0), (c + 130, 78, 5, 0)); [h.f.lump(z=14, gloss=.3).ball(GILT, c + q * 131, 81 - q * 3, 10, 10, rz=10) for q in (-1, 1)]
    h.f.lump(z=78, gloss=.25).limb(GILT, *arc(c, 100, 21, 21, 0, 360, 24, 5)); h.f.lump(z=74).ball(DEEP, c, 100, 17, 17, rz=5); h.f.lump(z=80, gloss=.3).ball(GILT, c, 100, 7, 7, rz=7)
    [h.f.lump(z=40 - abs(i) * 6, gloss=.2).ball(GILT, c + i * 25, 126 + abs(i) * 4, 4.6, 4.6, rz=5) for i in range(-3, 4)]


def winged_cap(h):
    """The second: an official's cap with two stiff wings. The severe one."""
    c = MID; h.lump(z=16, soft=10).ball(CARVED, c, 104, 96, 58, z=0, rz=60).limb(CARVED, *curve((c - 100, 142, 14, 2), (c - 50, 128, 17, 32), (c, 124, 18, 40), (c + 50, 128, 17, 32), (c + 100, 142, 14, 2)))
    h.lump(z=0, soft=8).slab(CARVED, [(c - 62, 90), (c - 56, 36), (c - 30, 20), (c + 30, 20), (c + 56, 36), (c + 62, 90)], rise=30, wide=26)
    for q in (-1, 1):
        h.lump(z=-10, soft=4, tex=folds(.25, 0, 9, 90)).slab(CARVED, [(c + q * 88, 112), (c + q * 150, 100), (c + q * 204, 94), (c + q * 212, 104), (c + q * 206, 116), (c + q * 150, 122), (c + q * 88, 130)], rise=11, wide=7)
        h.f.lump(z=6, gloss=.2).limb(GILT, (c + q * 96, 121, 2.4), (c + q * 150, 111, 2.4), (c + q * 202, 105, 2.4))
    h.f.lump(z=62, gloss=.2).limb(GILT, *curve((c - 88, 126, 3, -34), (c - 46, 110, 3.6, 0), (c, 106, 4, 6), (c + 46, 110, 3.6, 0), (c + 88, 126, 3, -34)))
    h.f.lump(z=88, gloss=.3).slab(GILT, [(c - 19, 112), (c - 14, 82), (c, 72), (c + 14, 82), (c + 19, 112), (c, 122)], rise=7, wide=6); h.f.lump(z=96).ball(DEEP, c, 98, 7, 9, rz=4)


def phoenix_crown(h):
    """The third: Lady Mei Rou. Hair in great loops, a phoenix with an open tail, strings of beads at the temples."""
    c = MID
    for q in (-1, 1):
        for i, (x, y, rx, ry) in enumerate(((66, 74, 38, 40), (34, 46, 36, 38), (98, 116, 28, 32))): h.f.lump(z=2 + 6 * (i == 1), soft=5, tex=strands(.9, 4.4, 50, i + 3, .16)).limb(CARVED, *arc(c + q * x, y, rx * .62, ry * .62, 60, 60 + 360 * q, 20, 15 - 2 * i))
        [h.f.lump(z=14 - i * 3, soft=8, tex=strands(1.0, 5, 80, 7 + i, .16)).limb(CARVED, *curve((c + q * 5, 104 + i * 17, 13, 46), (c + q * (40 - i * 4), 112 + i * 18, 18, 42), (c + q * (80 - i * 5), 138 + i * 12, 18, 18), (c + q * (102 - i * 3), 176, 14, -8), (c + q * 103, 212, 7, -26))) for i in range(3)]
        for i in range(3): [h.f.lump(z=12, gloss=.3).ball(GILT, c + q * (112 + i * 11), 170 + k * 15 - i * 4, 3.6, 4.4, rz=5) for k in range(8 - i)]
    for i in range(9):                                                                    # the tail
        a = math.radians(-90 + (i - 4) * 19); L = 84 - 5 * abs(i - 4); x, y = c, 104; X, Y = x + math.cos(a) * L, y + math.sin(a) * L * .98
        h.f.lump(z=40 - abs(i - 4) * 2 + i % 2, soft=3, gloss=.2, tex=strands(.5, 5, 30, i)).limb(GILT, (x, y, 5), ((x + X) / 2, (y + Y) / 2, 9), (X, Y, 11)); h.f.lump(z=54 - abs(i - 4) * 2).ball(DEEP, X, Y, 5.6, 5.6, rz=5); h.f.lump(z=59 - abs(i - 4) * 2, gloss=.4).ball(GILT, X, Y, 2.6, 2.6, rz=3)
    h.f.lump(z=62, soft=5, gloss=.2).ball(GILT, c, 108, 13, 17, rz=15).ball(GILT, c, 88, 8, 9, z=8, rz=9).limb(GILT, (c, 92, 3, 14), (c, 102, 1.4, 20))
    h.f.lump(z=54, gloss=.25).limb(GILT, *curve((c - 96, 158, 3.6, -26), (c - 48, 128, 4.6, 8), (c, 122, 5, 14), (c + 48, 128, 4.6, 8), (c + 96, 158, 3.6, -26))); h.f.lump(z=62, gloss=.4).ball(GILT, c, 142, 7, 9, rz=8)
    for i in range(5): a = math.radians(72 * i - 90); h.f.lump(z=80, gloss=.2).ball(GILT, c + math.cos(a) * 6, 170 + math.sin(a) * 6, 4.4, 4.4, rz=4)


def bead_crown(h):
    """The fourth: a round cap with a knob, too small for him, and a fringe that he has pushed back to laugh."""
    c = MID; h.lump(z=8, soft=10).ball(CARVED, c, 100, 88, 56, z=0, rz=62); h.lump(z=0, soft=4).limb(CARVED, *curve((c - 96, 136, 13, 2), (c - 50, 118, 16, 34), (c, 113, 17, 42), (c + 50, 118, 16, 34), (c + 96, 136, 13, 2)))
    for i in range(6): a = math.radians(180 + 30 * i + 15); h.lump(z=9, soft=4).limb(CARVED, (c + math.cos(a) * 14, 48 + math.sin(a) * 6, 4, 52), (c + math.cos(a) * 58, 84 + math.sin(a) * 22, 5, 46), (c + math.cos(a) * 86, 116 + math.sin(a) * 18, 4, 14))
    h.f.lump(z=66, gloss=.4).ball(GILT, c, 40, 17, 17, rz=17); h.f.lump(z=60, gloss=.2).limb(GILT, *arc(c, 54, 26, 8, 0, 360, 20, 4.5))
    h.f.lump(z=76, gloss=.3).slab(GILT, [(c - 22, 118), (c - 18, 96), (c, 88), (c + 18, 96), (c + 22, 118), (c, 128)], rise=8, wide=7); h.f.lump(z=84).ball(DEEP, c, 108, 8, 8, rz=5)


def plum_knot(h):
    """The fifth: young, his hair tied up with a branch of plum blossom through the knot."""
    c = MID
    h.f.lump(z=0, soft=8, tex=strands(.9, 5, 70, 4, .16)).ball(CARVED, c, 62, 40, 40, z=0, rz=36); h.f.lump(z=10, gloss=.2).limb(GILT, *curve((c - 40, 90, 6), (c, 98, 7), (c + 40, 90, 6)))
    for q in (-1, 1):
        for i in range(4): h.f.lump(z=16 - i * 3, soft=8, tex=strands(1.0, 5, 80, i + 5 * q, .14)).limb(CARVED, *curve((c + q * 5, 92 + i * 14, 13, 48), (c + q * (36 - i * 3), 102 + i * 15, 17, 44), (c + q * (76 - i * 4), 130 + i * 11, 17, 20), (c + q * (100 - i * 2), 168 + i * 3, 13, -4), (c + q * 101, 204 + i * 5, 6, -22)))
        h.f.lump(z=26, soft=5, tex=strands(.9, 4, 40, q, .14)).limb(CARVED, *curve((c + q * 8, 138, 8, 52), (c + q * 26, 152, 7, 54), (c + q * 38, 172, 4.4, 50), (c + q * 34, 190, 1.4, 46)))
    h.f.lump(z=34).limb(CARVED, *curve((c - 104, 44, 4), (c - 46, 58, 5.4), (c + 30, 56, 5), (c + 86, 26, 3.4), (c + 116, 18, 2)))
    for x, y, r in ((-78, 44, 12), (-100, 34, 8), (62, 34, 13), (88, 14, 9), (96, 38, 8), (-58, 68, 8)):
        for k in range(5): a = math.radians(k * 72 - 90); h.f.lump(z=42, gloss=.15).ball(CARVED, c + x + math.cos(a) * r * .72, y + math.sin(a) * r * .72, r * .56, r * .56, rz=r * .5)
        h.f.lump(z=50, gloss=.3).ball(GILT, c + x, y, r * .3, r * .3, rz=4)


def governor(k, f):
    if k == 0: h = Head(f, 1.0, 1.0, .96, brow=.5, thick=1.2, eye='open', lips='calm', nose=1.10, seed=3); h.robe().ears(lobe=1.15).face().eyes().mouth().bushy(44).beard(108, 1.0); jade_crown(h)
    elif k == 1: h = Head(f, .95, .94, .86, brow=1.5, thick=1.15, eye='hard', lips='stern', nose=1.14, seed=5); h.robe().ears(drop=False).face().eyes().mouth().beard(62, .40, n=7); winged_cap(h)
    elif k == 2: h = Head(f, .94, .88, .94, brow=.3, thick=.58, eye='low', lips='sweet', nose=.76, chin=.84, seed=8); h.robe().ears().face().eyes().mouth(); phoenix_crown(h)
    elif k == 3: h = Head(f, 1.16, 1.24, 1.30, brow=-1.2, thick=1.0, eye='glad', lips='laugh', nose=1.24, chin=1.1, seed=11); h.robe().ears(lobe=1.2).face().eyes().mouth(); bead_crown(h)
    else: h = Head(f, .94, .90, .98, brow=.5, thick=.95, eye='open', lips='smile', nose=.82, chin=.90, seed=13); h.robe().ears(drop=False).face().eyes().mouth(); plum_knot(h)


# ---- the light behind their heads: a great disc, and each has a sign of their own on it --------------------------------------------------------
def halo(p, k):
    c, y = MID, 190; f = p.f if False else p
    f.lump(z=-86, soft=3).ball(CARVED, c, y, 172, 172, rz=12); f.lump(z=-80, soft=2).limb(CARVED, *arc(c, y, 170, 170, 0, 360, 60, 6)); f.lump(z=-78, soft=2, gloss=.2).limb(GILT, *arc(c, y, 158, 158, 0, 360, 60, 3))
    f.lump(z=-78, soft=2).limb(CARVED, *arc(c, y, 122, 122, 0, 360, 48, 4))
    n = (16, 12, 14, 12, 10)[k]
    for i in range(n):
        a = math.radians(360 / n * (i + .5) - 90); q = lambda r, t=0.0: (c + math.cos(a + t) * r, y + math.sin(a + t) * r)
        if k == 0: f.lump(z=-80, soft=2, gloss=.2).slab(GILT if i % 2 else CARVED, [q(126, -.10), q(152), q(126, .10)], rise=6, wide=5)                              # rays of the first sun
        elif k == 1: f.lump(z=-80, soft=2).slab(CARVED, [q(128, -.15), q(152, -.13), q(152, .13), q(128, .15)], rise=6, wide=4); f.lump(z=-76, gloss=.2).ball(GILT, *q(140), 5, 5, rz=5)     # tablets of the law
        elif k == 2: f.lump(z=-80, soft=3, gloss=.15).limb(GILT if i % 2 else CARVED, (*q(124), 4), (*q(138), 9), (*q(153), 5)); f.lump(z=-72).ball(DEEP, *q(143), 4, 4, rz=3)      # feathers
        elif k == 3: f.lump(z=-80, soft=2, gloss=.2).ball(GILT, *q(140), 13, 13, rz=7); f.lump(z=-73).slab(DEEP, [(q(140)[0] + a_, q(140)[1] + b_) for a_, b_ in ((-4, -4), (4, -4), (4, 4), (-4, 4))], rise=1)      # coins with their square holes
        else: [f.lump(z=-80, gloss=.1).ball(CARVED, q(140)[0] + math.cos(math.radians(72 * j - 90)) * 8, q(140)[1] + math.sin(math.radians(72 * j - 90)) * 8, 7, 7, rz=6) for j in range(5)]; f.lump(z=-73, gloss=.3).ball(GILT, *q(140), 3.4, 3.4, rz=4)     # plum blossoms


def sill(p):
    """The stone bench each of them looks out over."""
    c = MID; y = 474; p.lump(z=44, soft=3).slab(CARVED, [(c - 190, y - 8), (c + 190, y - 8), (c + 198, y + 6), (c + 190, y + 20), (c - 190, y + 20), (c - 198, y + 6)], rise=18, wide=9); p.lump(z=62, gloss=.2).limb(GILT, (c - 184, y - 1, 2.6), (c + 184, y - 1, 2.6))
    for i in range(16): x = c - 178 + i * 23.7; p.lump(z=40, soft=3).slab(CARVED, [(x - 11, y + 20), (x + 11, y + 20), (x + 10, y + 36), (x, y + 48), (x - 10, y + 36)], rise=13, wide=9); p.lump(z=54, gloss=.2).ball(GILT, x, y + 30, 3, 4, rz=3)


# ---- the mountain ------------------------------------------------------------------------------------------------------------------------------
WIDE, HIGH = 2880, 720                                                            # a hundred and twenty units by thirty; the ground begins at the lower edge
SEATS = (660, 1050, 1440, 1830, 2220); GROW = .88; HEAD_AT = 176                  # their middles, so near one another that all five go into one look
FALLS = ((855, 27, 96), (2025, 27, 118), (336, 46, 70), (2544, 46, 84))           # middle, half width, where it comes over the edge


def mountain(x0=0, x1=WIDE):
    """The wall itself; the part from x0 to x1 alone is enough while trying."""
    w = Wall(foot=(690, 40)); r = random.Random(5); move = lambda x: x - x0
    for i in range(34): x = -60 + i * 92 + r.uniform(-26, 26); w.pillar(move(x), r.uniform(44, 80), r.uniform(6, 120), HIGH, z=-104 + r.uniform(-14, 10), deep=30, lean=r.uniform(-6, 6), seed=100 + i, green=.80, block=r.choice((84, 104, 128)))
    for i, c in enumerate(SEATS):
        w.pillar(move(c), 214, 66 + 16 * (i % 2) - 34 * (i == 2), HIGH, z=-20, deep=26, seed=i + 1, green=.02, block=112)
        for dx, half, top, z in ((-112, 74, 24, -26), (18, 84, -6, -34), (128, 66, 44, -28), (-166, 40, 250, -4), (168, 38, 300, -2), (-60, 60, 92, -14), (84, 54, 104, -12)): w.pillar(move(c + dx + r.uniform(-10, 10)), half, top + r.uniform(-14, 18) - 30 * (i == 2), HIGH, z=z, deep=26, lean=r.uniform(-5, 5), seed=i * 9 + dx * .1 + 40, green=.10, block=r.choice((78, 96, 118)))
        w.niche(move(c), 146, HEAD_AT - 28, 604, back=-92, lip=17, front=12)
    for x, half, top, z in ((60, 90, 90, -40), (206, 76, 150, -14), (436, 60, 120, -18), (484, 50, 250, 2), (2396, 52, 210, 0), (2444, 60, 116, -20), (2676, 80, 140, -14), (2820, 92, 80, -40)): w.pillar(move(x), half, top, HIGH, z=z, deep=30, seed=x * .01, green=.1, block=96)
    for i in range(46): x = -20 + i * 64 + r.uniform(-18, 18); near = min(abs(x - f[0]) - f[1] for f in FALLS); top = r.uniform(612, 668) + (40 if near < 14 else 0); w.pillar(move(x), r.uniform(28, 52), top, HIGH, z=14 + r.uniform(0, 14), deep=20, lean=r.uniform(-8, 8), seed=300 + i, green=-.3, block=r.choice((54, 66, 80)))
    for x, half, top in FALLS: w.fall(move(x), half, top); w.pillar(move(x), half * 2.6 + 26, top - 26, HIGH, z=-66, deep=16, seed=x * .02, green=.5, block=90)
    return w


def cliff(x0=0, x1=WIDE, light=SUN, faces=range(5)):
    f = Fine(x1 - x0, HIGH, 1); mountain(x0, x1).into(f)
    for k in faces:
        if x0 - 260 < SEATS[k] < x1 + 260: p = Placed(f, SEATS[k] - x0 - MID * GROW, HEAD_AT, GROW); halo(p, k); governor(k, p); sill(p)
    f.fire(light); return kit.im


# ---- what people have built on it ------------------------------------------------------------------------------------------------------------------
LEFT, RIGHT = 288, 2592                                                           # the part of it that is in the game: ninety-six units


def nook(x, y, tiles='rose', r=9, w=44):
    """A round door high in the rock with a red balcony before it."""
    town.moon(x, y - r - 2, r); town.lantern(x - r - 7, y - 24, 3, town.RED, False); town.lantern(x + r + 7, y - 24, 3, town.RED, False); town.roof(x, y - r * 2 - 7, w + 12, 13, tiles, .5, 6, crest=None, beasts=0, tails=False, bells=False, col=5)
    kit.b(x - w / 2, y, w, 4, town.DARKWOOD[4]); kit.b(x - w / 2, y + 3, w, 2, town.DARKWOOD[1]); town.rail(x - w / 2, x + w / 2, y + 2, 9, 9, town.RED); [kit.l([(x + s * (w / 2 - 4), y + 5), (x + s * 8, y + 16)], town.DARKWOOD[2], 2) for s in (-1, 1)]


def pavilion(x, y, tiles='jade', w=46, two=True):
    kit.b(x - w / 2 - 4, y - 3, w + 8, 4, town.MARBLE[4]); kit.b(x - w / 2 - 4, y - 3, w + 8, 1, town.MARBLE[6]); town.paper(round(x - w / 2 + 3), round(y - 22), w - 6, 19); kit.lamp(x, y - 12, 26)
    for i in range(4): town.column(x - w / 2 + 3 + i * (w - 6) / 3, y - 24, y - 2, 4, rings=False)
    town.rail(x - w / 2, x + w / 2, y - 1, 8, 9, town.RED); town.brackets(x - w / 2 - 2, x + w / 2 + 2, y - 31, 12, 7); t = town.roof(x, y - 31, w + 34, 17, tiles, .5, 9, crest=None, beasts=1, tails=False, col=5)
    if two: kit.b(x - w / 4, t - 6, w / 2, 12, town.RED[1]); town.paper(round(x - w / 4 + 2), round(t - 4), round(w / 2 - 4), 8); town.roof(x, t - 7, w / 2 + 28, 17, tiles, .2, 8, crest='gourd', beasts=0, tails=False, bells=False, col=5)


def chain(a, c, sag, n, r=3):
    """Lanterns on a rope from one rock to another."""
    P = lambda t: (a[0] + (c[0] - a[0]) * t, a[1] + (c[1] - a[1]) * t + math.sin(math.pi * t) * sag); kit.l([P(i / 40) for i in range(41)], '3a2a3c')
    for i in range(1, n): x, y = P(i / n); town.lantern(x, y, r, (town.RED, town.AMBER, town.RED, town.PLUM)[i % 4], False, True, 1)


def zigzag(x, y0, y1, w=30, steps=22):
    """Wooden stairs that climb from one landing to the next."""
    s = 1; y = y1
    while y > y0:
        up = max(y0, y - steps); kit.b(x - w / 2 - 3, y, w + 6, 3, town.DARKWOOD[4]); kit.b(x - w / 2 - 3, y + 2, w + 6, 2, town.DARKWOOD[1])
        for i in range(w): yy = y - (y - up) * i / w; xx = x + s * (i - w / 2); kit.b(xx, yy - 1, 1, 3, town.RED[2]); kit.b(xx, yy - 9, 1, 1, town.RED[4]); i % 6 == 0 and kit.b(xx, yy - 9, 1, 8, town.RED[3]); i % 3 == 0 and kit.b(xx, yy - 1, 2, 1, town.DARKWOOD[6])
        y = up; s = -s


def dress(im, x0):
    """Pines, pavilions, balconies and lanterns; coordinates are those of the whole wall."""
    tall = Image.new('RGBA', (im.width, HIGH + ABOVE)); tall.paste(im, (0, ABOVE)); kit.im = im = tall; kit.d = ImageDraw.Draw(im); a = im.getchannel('A').load(); X = lambda x: x - x0
    top = lambda x: next((y for y in range(HIGH + ABOVE) if 0 <= X(x) < im.width and a[X(x), y]), 0); D = ABOVE
    for x, h, s, lean in ((420, 66, 3, .4), (560, 58, 5, -.5), (672, 74, 8, .2), (812, 60, 11, .5), (905, 62, 14, -.4), (1010, 54, 17, -.2), (1150, 66, 21, .3), (1236, 58, 23, .5), (1330, 60, 26, -.5), (1424, 48, 29, .3), (1560, 62, 31, .4), (1690, 60, 34, -.4), (1800, 72, 37, .2), (1950, 62, 41, .5), (2090, 58, 43, -.5), (2196, 70, 47, .1), (2300, 60, 51, .5), (2470, 64, 53, -.3)): town.pine(X(x), top(x) + 9, h, s, lean)
    for x, y, t in ((466, 230 + D, 'jade'), (2416, 214 + D, 'jade')): town.knoll(X(x), y + 16, 86, 22, 7, stones=False); pavilion(X(x), y, t, 46)
    for x, t in ((1245, 'rose'), (1636, 'amber')): y = top(x) + 34; town.knoll(X(x), y + 14, 78, 20, 5, stones=False); pavilion(X(x), y, t, 40, True)
    for x, y, t in ((1245, 250, 'plum'), (1245, 360, 'jade'), (1636, 300, 'blue'), (1636, 412, 'rose'), (456, 380, 'rose'), (470, 500, 'amber'), (2424, 352, 'plum'), (2410, 470, 'jade'), (930 - 75, 0, None)):
        if t: nook(X(x), y + D, t)
    for x, y0, y1, w in ((1245, 366, 560, 30), (1636, 418, 560, 30), (466, 506, 588, 34), (2412, 476, 588, 34), (462, 236, 344, 28), (2420, 220, 318, 28)): zigzag(X(x), y0 + D, y1 + D, w)
    for x, y, x2, y2, sag, n in ((490, 196, 815, 150, 40, 13), (905, 168, 1225, 118, 36, 13), (1265, 120, 1616, 118, 34, 14), (1660, 122, 1985, 160, 36, 13), (2065, 152, 2392, 186, 40, 13)): chain((X(x), y + D), (X(x2), y2 + D), sag, n)
    for i in range(70):                                                           # small green things on the ledges
        r = random.Random(i * 7); x = r.randint(x0 + 20, x0 + im.width - 20); y = r.randint(40, 610) + D
        if all(abs(x - c) > 168 for c in SEATS) and all(abs(x - q[0]) > q[1] + 10 for q in FALLS) and a[X(x), y]: town.bush(X(x), y, r.randint(4, 9), i)
    return im


def fall(w, h, seed, frames=6, step=26):
    """One sheet of falling water, seen from the front; its threads have moved a period on after the last frame."""
    C = '3b78a2 5596bb 76b4cf 98cfdf bde4ea e0f4f3 ffffff'.split(); P = frames * step; rgb = [tuple(bytes.fromhex(c)) + (255,) for c in C]; r = random.Random(seed)
    pat = [[2.0 + 1.5 * (noise(x / 9, 1, seed) - .5) + .9 * (noise(x / 2.2, 3, seed) - .5) for x in range(w)] for _ in range(P)]
    for i in range(int(w * 1.5)):                                                  # threads, light ones and dark ones, thin at both ends
        x = r.uniform(0, w); y0 = r.uniform(0, P); L = r.uniform(26, 92); k = r.choice((1.5, 1.0, 1.0, .8, -1.0, -1.3)); wide = r.choice((.6, .6, 1.1, 1.7)); bend = r.uniform(-1.2, 1.2)
        for j in range(int(L)):
            t = j / L; q = wide * math.sin(math.pi * t) ** .6; c = x + bend * t
            for xx in range(int(c - q), int(c + q) + 1):
                if 0 <= xx < w: pat[int(y0 + j) % P][xx] += k * (.6 + .4 * math.sin(math.pi * t))
    for f in range(frames):
        kit.begin(w + 28, h + 22); px = kit.im.load()
        for y in range(h):
            for x in range(w):
                u = (x + .5) / w * 2 - 1; rim = 1 - abs(u) - .12 * (noise(y / 13, 1 if u < 0 else 2, seed + 5) - .3)
                if rim < 0: continue
                k = pat[(y - f * step) % P][x] - .45 * u + (1.2 if rim < .06 else 0) + 2.4 * max(0, 1 - y / 10) + 3.0 * max(0, y - h + 60) / 60; px[x + 14, y] = rgb[max(0, min(6, int(k + .5)))]
        q = random.Random(f * 7 + seed)
        for i in range(w): x = q.uniform(4, w + 24); y = h + 8 - q.random() ** 1.7 * 30; m = q.uniform(2, 6); kit.o(x, y, m, m * .7, q.choice(C[3:]))
        for i in range(w // 2): kit.b(q.uniform(0, w + 26), h - 34 + q.uniform(-18, 30), 1, q.choice((1, 2)), 'ffffff')
        kit.keep(f'c_fall{w}-{f}', (w + 28) / 2, h + 14)


def glows(k):
    """A face lit by the fires at its foot, for the hours of the night; the game adds it to the dark."""
    f = Fine(int(W * GROW) + 8, int(H * GROW) + 8, 1); governor(k, Placed(f, 4, 4, GROW)); f.fire(FIRE); im = kit.im.convert('RGBA'); px = im.load(); w, h = im.size
    for y in range(h):
        for x in range(w):
            r, g, b_, a = px[x, y]
            if a: v = max(0, (r * .5 + g * .4 + b_ * .1) / 255 - .30) / .70; v = v * v * (.30 + .85 * y / h); s = round(min(1, v) * 7) / 7; px[x, y] = (round(255 * s), round(168 * s), round(74 * s), 255 if s > 0 else 0)
    kit.im = im; kit.keep(f'c_glow{k}', 4 + MID * GROW, 4 + 474 * GROW)


ABOVE = 72                                                                        # room over the wall for the pines and the roofs on its peaks


def whole():
    im = cliff(LEFT, RIGHT); return dress(im, LEFT)


def heaven_(w=WIDE - 576, h=250):
    """The sky behind the peaks at the hour the wagon comes in: gold low down, rose, then a clear blue, and far mountains in the haze."""
    kit.begin(w, h); px = kit.im.load(); S_ = [(0, '6f93c6'), (.16, 'a3b4d6'), (.32, 'd9c0cf'), (.48, 'f4c6b4'), (.66, 'fcd9a6'), (1, 'ffecbc')]
    def at(t):
        for (a, c), (e, d_) in zip(S_, S_[1:]):
            if t <= e: return mix(c, d_, (t - a) / (e - a))
        return S_[-1][1]
    steps = 26
    for y in range(h):
        for x in range(w): t = y / h + .010 * ((x + y) % 2) + .035 * (noise(x / 160, y / 12, 3) - .5); c = at(max(0, min(1, round(t * steps) / steps))); px[x, y] = tuple(bytes.fromhex(c)) + (255,)
    r = random.Random(12)
    def cloud(cx, cy, s, tones):
        for i in range(9): a = cx + (i - 4) * s * .42; ry = s * (.32 - .05 * abs(i - 4)) * r.uniform(.8, 1.2); kit.o(a, cy - ry * .7, s * .34, ry, tones[0]); kit.o(a - 1, cy - ry * .9, s * .30, ry * .8, tones[1]); kit.o(a - 3, cy - ry * 1.1, s * .2, ry * .5, tones[2])
        for j in range(3): kit.b(cx - s * (1.9 - j * .3), cy - 2 + j * 3, s * (3.8 - j * .6), 2, tones[j % 2])
    for x, y, s in ((150, 74, 30), (560, 40, 24), (905, 86, 30), (1190, 34, 22), (1500, 72, 32), (1760, 60, 28), (2120, 52, 32)): cloud(x, y, s, ('e0a9b8', 'f8d2c4', 'fff4de'))
    for tone_, base, amp, wave, sd in (('c3b7d2', 150, 90, 120, 1), ('9fa6cc', 176, 84, 90, 2), ('7b93bb', 206, 70, 70, 3)):      # three rows of pillars of stone, each one paler
        for x in range(w):
            p = noise(x / wave, sd, sd * 7); p2 = noise(x / (wave * .28), 2, sd * 5); hgt = amp * max(0, (p - .34) * 2.0) + 26 * p2 + 7 * noise(x / 6, 3, sd); top = int(base - hgt)
            for y in range(max(0, top), h): t = (y - top) / 170; px[x, y] = tuple(bytes.fromhex(mix(light_(tone_, .25) if y - top < 2 else tone_, 'f4d6bc', min(1, max(0, t)))))+ (255,)
    return kit.im


def light_(c, t): return mix(c, 'ffffff', t)


def gallery():
    """The red gallery at the feet of the governors, seventy-eight units long and made of planks, on posts that stand on the rock; and one of the stairs that lead up to it."""
    import random as rnd
    from hollow import DARKWOOD, GILT, MARBLE, RED, STONE, stairs
    w = 78 * 24; r = rnd.Random(4); kit.begin(w + 16, 92); x0 = 8; top = 6; deep = 41; edge = top + deep; b = kit.b
    for x in range(x0 + 14, x0 + w - 6, 47): b(x - 4, edge + 8, 8, 30, RED[1]); b(x - 4, edge + 8, 3, 30, RED[3]); b(x + 3, edge + 8, 1, 30, RED[0]); b(x - 6, edge + 36, 12, 4, STONE[2]); b(x - 6, edge + 36, 12, 1, STONE[5]); kit.poly([(x - 14, edge + 8), (x + 14, edge + 8), (x, edge + 20)], RED[1]); kit.poly([(x - 12, edge + 8), (x + 2, edge + 8), (x - 1, edge + 17)], RED[2])
    kit.glaze(x0, edge + 8, w, 7, '14102899'); b(x0, top, w, deep, DARKWOOD[4])
    for i in range(7):
        y = top + i * 6; x = x0 - r.randint(0, 60)
        while x < x0 + w:
            n = r.randint(58, 104); a, e = max(x, x0), min(x + n, x0 + w); k = 4 + r.choice((-1, 0, 0, 0, 1)) - (i == 0)
            if e > a: b(a, y, e - a, 6, DARKWOOD[k]); b(a, y, e - a, 1, DARKWOOD[min(6, k + 1)]); b(a, y + 5, e - a, 1, DARKWOOD[1]); b(e - 1, y, 1, 5, DARKWOOD[1]); [b(q, y + 2, 1, 1, DARKWOOD[1]) for q in (a + 3, e - 4) if a < q < e]; [b(a + r.randint(4, max(5, e - a - 12)), y + r.randint(2, 4), r.randint(4, 9), 1, DARKWOOD[max(0, k - 1)]) for _ in range(2)]
            x += n
    kit.glaze(x0, top, w, 5, '1a122a66'); b(x0 - 3, edge - 2, w + 6, 10, RED[2]); b(x0 - 3, edge - 2, w + 6, 2, RED[5]); b(x0 - 3, edge + 6, w + 6, 2, RED[0])
    for x in range(x0 + 14, x0 + w - 6, 47): b(x - 5, edge - 3, 10, 12, GILT[2]); b(x - 5, edge - 3, 10, 2, GILT[5]); b(x - 5, edge - 3, 3, 12, GILT[4]); b(x - 2, edge + 1, 4, 4, RED[3])
    kit.keep('g_gallery', x0 + w / 2, edge)
    kit.begin(72, 80); stairs(36, 72, 40, 12, 5, MARBLE)
    for s in (-1, 1): kit.o(36 + s * 23, 12, 5, 5, MARBLE[3]); kit.o(35 + s * 23, 11, 3.6, 3.6, MARBLE[5]); kit.o(36 + s * 23, 66, 5, 5, MARBLE[3]); kit.o(35 + s * 23, 65, 3.6, 3.6, MARBLE[5])
    kit.keep('g_stair', 36, 72)


if __name__ == '__main__':
    what = sys.argv[1] if len(sys.argv) > 1 else 'faces'; to = sys.argv[2] if len(sys.argv) > 2 else what + '.png'
    if what == 'faces':
        out = Image.new('RGBA', (W * 5, H), '#6d6a80')
        for k in range(5): f = Fine(W, H, 1); governor(k, f); f.fire(SUN); out.alpha_composite(kit.im, (W * k, 0))
        out.save(to)
    elif what == 'whole': im = whole(); out = Image.new('RGBA', im.size, '#f2c9a8'); out.alpha_composite(im); out.convert('RGB').save(to)
    elif what == 'part': a, e = int(sys.argv[3]), int(sys.argv[4]); im = cliff(a, e); out = Image.new('RGBA', im.size, '#b9c6d2'); out.alpha_composite(im); out.save(to)
