"""The corgi who lives in the hero's house: one jointed little body, posed for everything it does all day. Facing right, feet on the pivot.

python3 corgi.py out.png  draws a sheet of every pose to look at."""
import math, sys
from PIL import Image
from kit import *
from clay import *
import clay, kit

FUR = ['6a1a28', 'b03a1c', 'dc681e', 'f6952e', 'ffbe54', 'ffe49a']; BIB = ['a88890', 'd8bcaa', 'f4e4ca', 'fff4de', 'ffffff', 'ffffff']; CREAM = ['7a5468', 'b08c8c', 'dcc0aa', 'f6e6cc', 'fff7e4', 'ffffff']; PINK = ['7a2c48', 'b85a6c', 'e28c8a', 'fab8a8', 'ffd8c8', 'fff2ea']
WOOL = ['2a1a3a', '4a2c5c', '74427c', 'a0629a', 'c88cb8', 'eec0d8']; WICKER = ['3a1c1a', '6a3a22', '9a6030', 'c48a46', 'e2b468', 'f8dc9c']; BOWL = ['16304a', '1f5272', '2c7c9c', '48a8bc', '8ad6d8', 'd8f8f0']; MEAT = ['3a1618', '64281e', '8e4426', 'b46a34', 'd49450', 'f0c480']; BALL = ['5a1024', '9a1c2c', 'd03834', 'f4604a', 'ff9a74', 'ffd8b8']
W, H, G, MID = 62, 46, 41, 29
OX = 6                                                      # room for the tail
EYE, NOSE = '22121e', '2c1420'


def head(c, x, y, tilt=0, eye='open', mouth='smile', ears=0, z=0, tongue=0):
    """Placed by the middle of the skull. ears: 0 pricked, 1 laid back."""
    c.pose(tilt, 36, 15, x - 36 + OX, y - 15); back = ears * 5
    for ex, ez, lean in ((40.4, 6, 1.7), (32.6, 13, -1.5)):
        e = c.lump(z=z + ez, tex=fur(.25, 80, 5, 1.4), paint=(lambda q: lambda u, v: PINK if abs(u - q - (9 - v) * lean * .12 + back * (11 - v) * .1) < 1.7 - max(0, 6 - v) * .3 and 4.4 < v < 11.4 else None)(ex + (.6 if ez > 10 else .8)))
        e.slab(FUR, [(ex - 4.4, 12.4), (ex - 4 - back * .4, 7.6), (ex + lean - back - 1, 2.4 + ears * 3), (ex + lean - back + 1.2, 2.2 + ears * 3), (ex + 3.8 - back * .3, 6.6), (ex + 4.2, 12)], rise=2.4)
    face = lambda u, v: BIB if v > 17.4 - max(0, u - 37) * .5 or (abs(u - 41.2 + (v - 9) * .1) < 1.1 + max(0, v - 10) * .36 and v > 8) else None
    h = c.lump(z=z + 10, tex=fur(.3, 25, 5, 1.6), paint=face); h.ball(FUR, 35.8, 14.8, 7.9, 6.7); h.ball(FUR, 38.6, 13.6, 5.6, 5.2); h.ball(FUR, 34.4, 18.2, 7.4, 5.2)
    j = c.lump(z=z + 9); j.limb(CREAM, (39, 19.8, 2.8), (43.6, 20.4 + (1.3 if mouth in ('open', 'bark', 'yawn') else .2), 1.8))
    m = c.lump(z=z + 14); m.limb(BIB, (40, 16.8, 4), (43, 17.2, 3.3), (45, 17.2, 2.7))
    c.mark(46, 15, NOSE, 3, 2); c.mark(46, 15, 'b094a6')
    if mouth == 'smile': c.line([(40, 19), (42, 20), (45, 19.6)], '8a3a3c')
    if mouth in ('open', 'bark', 'yawn'): c.mark(40, 19, '7a1c30', 6, 2 if mouth == 'open' else 3); c.mark(42, 20, 'f0687e', 3, 2 + tongue); c.mark(42, 20, 'ffa0a4', 2, 1)
    if mouth == 'chew': c.mark(40, 20, '8a3a3c', 4, 1)
    if eye == 'open': c.mark(38, 12, EYE, 2, 3); c.mark(38, 12, 'ffffff'); c.mark(43, 12, EYE, 1, 3); c.mark(37, 10, 'ffd88c', 3, 1)
    if eye == 'half': c.mark(38, 13, EYE, 2, 2); c.mark(37, 12, 'c05a20', 3, 1); c.mark(43, 13, EYE, 1, 2)
    if eye == 'glad': c.line([(37, 14), (38, 12.6), (40, 14)], EYE); c.line([(43, 13), (44, 13.6)], EYE); c.mark(36, 16, 'ff9a80', 2, 1)
    if eye == 'shut': c.line([(37, 13), (38.4, 14.2), (40, 13)], EYE); c.mark(43, 14, EYE, 2, 1)
    c.pose(0, 0, 0, OX)


def tail(c, x, y, angle, z=3, plump=1.0):
    """A short thick brush with a white tip; the angle is where it points, 90 straight up."""
    a = math.radians(angle); t = c.lump(z=z, tex=fur(.6, -angle, 4, 1.6), paint=lambda u, v: CREAM if (u - x) * math.cos(a) - (v - y) * math.sin(a) > 7.6 else None)
    for i, r in enumerate((3.0, 3.7, 4.0, 3.5, 2.2)): k = 1 + i * 2.5; b_ = a + (i - 1) * .12; t.ball(FUR, x + math.cos(b_) * k, y - math.sin(b_) * k, r * plump, r * plump)


def leg(c, x, top, dx=0, lift=0, z=5, r=3.0, hind=False, far=False):
    k = c.lump(z=z, paint=lambda u, v: CREAM if v > G - 5.4 else None); foot = G - 2.2 - lift
    k.limb(FUR, (x, top, r * (1.3 if hind else 1.05)), (x + dx * .45 + (-1 if hind else .4), (top + foot) / 2, r * .86), (x + dx, foot, r * .72)); k.ball(CREAM, x + dx + 1, foot + .5, r * .92, 1.7)
    if not far: c.mark(round(x + dx + 2), round(foot + .6), 'c49c94', 1, 1)


def body(c, rump, chest, sag=0, z=0):
    (a, b_), (u, v) = rump, chest; low = lambda x, y: CREAM if y > b_ + 4.6 + (v - b_) * (x - a) / max(1, u - a) + noise(x / 2.4, 3) * 1.2 else None; low = (lambda low: lambda x, y: BIB if x > u - .6 and x * .8 + y > u * .8 + v + 3.4 else low(x, y))(low)
    k = c.lump(z=z, tex=fur(.42, 8, 5.5, 1.8), paint=low); k.ball(FUR, a, b_, 7.2, 6.8); k.ball(FUR, (a * 2 + u) / 3, (b_ * 2 + v) / 3 + sag, 7.4, 6.3); k.ball(FUR, (a + u * 2) / 3, (b_ + v * 2) / 3 + sag, 7.4, 6.5); k.ball(FUR, u, v, 7, 7.6); return k


def neck(c, chest, skull, z=4):
    (u, v), (x, y) = chest, skull; k = c.lump(z=z, tex=fur(.45, 70, 5, 1.7), paint=lambda q, w: BIB if (q - u) * .8 + (w - v) * .62 > 2.2 else None); k.limb(FUR, (u + .6, v - 2, 6.6), (x - 1.4, y + 3.6, 5.6))


SIZE = .8                                                   # modelled in roomier numbers than it is shown: it comes up to the hero's belt


class Pup(Clay):
    """The model at its size in the game; crisp pixels keep whole numbers."""
    def __init__(s): clay.SCALE = SIZE; super().__init__(W, H); clay.SCALE = 1

    def fire(s):
        full = lambda v: max(1, round(v * SIZE + .25)) / SIZE; near = lambda v: (round(v * SIZE) + .01) / SIZE
        s.dots = [d if d[1] is None else (near(d[0]), near(d[1]), d[2], full(d[3]), full(d[4])) for d in s.dots]; super().fire()


def dog(x, w):
    c = Pup(); c.pose(0, 0, 0, OX); shade(round((x + OX) * SIZE), round(G * SIZE), w * SIZE, 2); return c


def stand(f, n, walking=False, eye='open', mouth='open', low=0, wag=1.0, look=0, **k):
    p = f / n * math.tau; breath = 0 if walking else .5 * (1 - math.cos(p)) * .8; bob = -abs(math.sin(p)) * 1.2 if walking else breath; c = dog(23, 16); chest = (30, 28.8 + bob + low * .2); rump = (14, 29.8 + bob * (.6 if walking else .4))
    steps = [(3.8 * math.cos(p + q), max(0, math.sin(p + q)) * 2.4) if walking else (0, 0) for q in (0, math.pi, math.pi, 0)]           # near front, near hind, far front, far hind
    leg(c, 33.4, 32, *steps[2], z=-6, far=True); leg(c, 17.4, 32, *steps[3], z=-6, hind=True, far=True); leg(c, 29.6, 32, *steps[0], z=6); leg(c, 12.6, 31, *steps[1], z=6, hind=True)
    tail(c, 8, 26 + bob, 112 + 17 * math.sin(p * (1 if walking else 2)) * wag); body(c, rump, chest); skull = (36.4 + low * .36, 15.8 + bob * .8 + low); neck(c, chest, skull); head(c, *skull, tilt=low * 1.5 + look, eye=eye, mouth=mouth, tongue=f % 2, **k); c.fire()


def sit(f, n, eye='open', mouth='open', ears=0, wag=1.0, tilt=0, sink=0, scratch=False):
    p = f / n * math.tau; breath = .4 * (1 - math.cos(p)); c = dog(23, 13); sweep = math.sin(p * 2) * wag
    tail(c, 11, 36.4, 158 + sweep * 24, plump=.92); k = c.lump(z=0, tex=fur(.42, 60, 5.5, 1.8), paint=lambda x, y: BIB if x * .9 + y * .34 > 36.2 + noise(y / 2.4, 5) else None)
    k.ball(FUR, 17, 33.4, 7.6, 7); k.limb(FUR, (18, 32, 7), (24, 25 + breath, 6.6)); k.ball(FUR, 26, 25.4 + breath, 6.4, 7.6)
    leg(c, 30.4, 31, 0, 0, z=-5, far=True); leg(c, 26.8, 31, 0, 0, z=5)
    if scratch:
        q = math.sin(p * 2) * 2; s = c.lump(z=15, paint=lambda x, y: CREAM if y < 26 and x > 24 else None); s.ball(FUR, 16.6, 34, 5.6, 5); s.limb(FUR, (18, 33, 4), (23.4 + q * .3, 29 + q * .4, 2.8), (27 + q, 22 - q, 2.1)); s.ball(CREAM, 27.6 + q, 21 - q, 2.4, 2)
    else: s = c.lump(z=9, paint=lambda x, y: CREAM if y > G - 3.4 else None); s.ball(FUR, 15.8, 34.4, 6, 5.4); s.limb(CREAM, (15, G - 2, 2), (21.6, G - 1.8, 1.9)); c.mark(22, G - 2, 'c49c94')
    skull = (30.6, 14.4 + breath + sink); neck(c, (25.4, 26 + breath), skull); head(c, *skull, tilt=tilt, eye=eye, mouth=mouth, ears=ears, tongue=f % 2); c.fire()


def lie(f, n, eye='open', mouth='smile', up=True, turned=False):
    """Flat on the belly with the hind legs stretched out behind, the way corgis do; or on its back."""
    p = f / n * math.tau; breath = .5 * (1 - math.cos(p)) * .7; c = dog(23, 18)
    if turned:
        k = c.lump(tex=fur(.4, 8, 5.5, 1.8), paint=lambda x, y: CREAM if y < 33.6 + noise(x / 2, 2) else None); k.ball(FUR, 14, 35, 7.4, 5.6 + breath * .4); k.ball(FUR, 22, 35 - breath * .3, 8, 5.8 + breath * .5); k.ball(FUR, 29, 35, 7, 5.6)
        for x, d, z in ((13, -2.6, 5), (17.4, 1, -4), (27, 1.6, 5), (30.6, 3, -4)): q = math.sin(p * 2 + x) * 1.1; s = c.lump(z=z, paint=lambda u, v: CREAM if v < 27 else None); s.limb(FUR, (x, 32, 2.9), (x + d * .4, 27.6, 2.3), (x + d + q, 24.6, 1.9)); s.ball(CREAM, x + d + q + .4, 24, 2.3, 1.8)
        tail(c, 8, 37, 184 + math.sin(p) * 9, plump=.9); head(c, 38.4, 35.6, tilt=160, eye='shut', mouth='open'); c.fire(); return
    tail(c, 7, 34.4, 150 + math.sin(p) * 14, plump=.95); s = c.lump(z=7, paint=lambda x, y: CREAM if x < 6.6 else None); s.limb(FUR, (13, 36.6, 4), (7, 38.8, 2.4), (3.4, 39.2, 1.8)); body(c, (14, 34.6 - breath * .3), (28, 33.8 - breath))
    for x, z in ((33, -4), (30, 7)): s = c.lump(z=z, paint=lambda u, v: CREAM if u > 32 else None); s.limb(FUR, (x - 3, 37, 2.8), (x + 5, 39, 1.9)); s.ball(CREAM, x + 6.4, 39, 2.4, 1.7)
    skull = (35.6, 24 - breath) if up else (37, 32.6 - breath * .5); neck(c, (28.6, 33 - breath), skull); head(c, *skull, tilt=0 if up else 7, eye=eye, mouth=mouth); c.fire()


def bow(f, n, eye='open', mouth='open', wag=1.0):
    """Chest down, tail up: come and play. With the eyes shut it is the first stretch of the day."""
    p = f / n * math.tau; dip = math.sin(p) * .7; c = dog(24, 17); leg(c, 17.6, 32, z=-6, hind=True, far=True); leg(c, 12.6, 31, z=6, hind=True); tail(c, 8.4, 23, 104 + math.sin(p * 2) * 24 * wag); body(c, (14.4, 27), (28.4, 33 + dip * .5))
    for x, z in ((33.4, -5), (30, 8)): s = c.lump(z=z, paint=lambda u, v: CREAM if u > 32 else None); s.limb(FUR, (x - 3, 36.6, 2.9), (x + 5.6, 39.2, 1.9)); s.ball(CREAM, x + 7, 39.2, 2.5, 1.7)
    skull = (36, 24.6 + dip); neck(c, (28.8, 32 + dip * .5), skull); head(c, *skull, tilt=-6 if eye == 'shut' else 0, eye=eye, mouth=mouth, tongue=f % 2, ears=.6 if eye == 'shut' else 0); c.fire()


def curl(f, n):
    """Asleep, nose under the brush of the tail."""
    c = dog(23, 0); p = f / n * math.tau; breath = .5 * (1 - math.cos(p)); k = c.lump(tex=fur(.42, 20, 5.5, 1.8), paint=lambda x, y: CREAM if y > 38 - (x - 24) ** 2 * .012 else None); k.ball(FUR, 17, 33 - breath * .5, 9.4, 7.4 + breath * .5); k.ball(FUR, 26, 32.6 - breath * .7, 9.6, 7.6 + breath * .6); k.ball(FUR, 30, 34, 8, 6)
    s = c.lump(z=6, paint=lambda u, v: CREAM if v > 37.4 else None); s.ball(FUR, 14, 35.4, 5.6, 4.6); s.limb(CREAM, (14, 38.6, 1.8), (21, 39.2, 1.7)); t = c.lump(z=18, tex=fur(.6, 0, 4, 1.6), paint=lambda x, y: CREAM if x > 26 else None); t.limb(FUR, (12, 38, 2.6), (19, 39.4, 3.2), (25, 39.4, 3.3), (30, 38.8, 2.4))
    head(c, 32.6, 32.4 - breath * .4, tilt=16, eye='shut', mouth='smile', ears=.35, z=4); c.fire()


def front(f, n, eye='open', mouth='open', ears=0, tilt=0, sink=0, wag=1.0):
    """Sitting and looking straight at you; the kind hand comes from the right."""
    p = f / n * math.tau; breath = .4 * (1 - math.cos(p)); c = dog(23, 12); sway = math.sin(p * 2) * wag; tail(c, 23 + sway * 5, 36, 90 - sway * 66, z=-9, plump=.9)
    k = c.lump(tex=fur(.4, 80, 5, 1.7), paint=lambda x, y: BIB if abs(x - 23) < 5.4 - abs(y - 27) * .16 + noise(y / 2.2, x * .2) * 1.2 else None); k.ball(FUR, 23, 33.4, 8.4, 7); k.ball(FUR, 23, 27 + breath, 7.4, 7.6)
    for q in (-1, 1):
        t = c.lump(z=3); t.ball(FUR, 23 + q * 8, 35.6, 4.6, 4.8); t.ball(CREAM, 23 + q * 9, G - 1.8, 3.2, 1.8); w = c.lump(z=6, paint=lambda u, v: CREAM if v > G - 6 else None); w.limb(FUR, (23 + q * 4, 30, 2.8), (23 + q * 3.4, G - 2.4, 2.3)); w.ball(CREAM, 23 + q * 3.4, G - 1.7, 2.8, 1.8); c.mark(23 + q * 3.4, G - 1.4, 'c49c94')
    c.pose(tilt, 23, 22, OX, breath * .7 + sink)
    for q in (-1, 1):
        x = 23 + q * 7.2; e = c.lump(z=4, tex=fur(.25, 80, 5, 1.4), paint=(lambda q: lambda u, v: PINK if abs((u - 23) * q - 7.4 - (9 - v) * (.12 + ears * .5)) < 2 - max(0, 6 - v) * .3 and 3.6 + ears * 2 < v < 11 else None)(q))
        e.slab(FUR, [(x - q * 4.4, 9.4), (x - q * 2.6 + q * ears * 2, 4 + ears * 1.6), (x + q * (1.4 + ears * 4.6), .8 + ears * 3), (x + q * (3 + ears * 4.6), 2 + ears * 3.4), (x + q * (3.8 + ears * 1.6), 7.6 + ears), (x + q * 3.2, 12.4)], rise=2.2)
    h = c.lump(z=11, tex=fur(.3, 80, 5, 1.6), paint=lambda u, v: BIB if abs(u - 23) < 1.2 + max(0, v - 9.4) * .62 or v > 18.4 + abs(u - 23) * -.12 else None); h.ball(FUR, 23, 14, 9.2, 7); h.ball(FUR, 18.4, 17.6, 5.6, 4.8); h.ball(FUR, 27.6, 17.6, 5.6, 4.8)
    j = c.lump(z=16); j.ball(BIB, 20.8, 18.8, 3.2, 2.7); j.ball(BIB, 25.2, 18.8, 3.2, 2.7); c.mark(21.5, 15.6, NOSE, 4, 2); c.mark(21.5, 15.6, 'b094a6')
    if mouth == 'open': c.mark(21, 20.4, '7a1c30', 5, 2); c.mark(22, 21.4, 'f0687e', 3, 2 + f % 2); c.mark(22, 21.4, 'ffa0a4')
    else: [c.mark(23 + i * 1.25, 20.4, '9a4a44') for i in (-2, 0, 2)]; [c.mark(23 + i * 1.25, 21.6, '9a4a44') for i in (-1, 1)]
    for q in (-1, 1):
        x = 23 + q * 5.6 - (1 if q > 0 else .6)
        if eye == 'glad': c.line([(x - 1.4, 14.4), (x + .4, 12.8), (x + 2.2, 14.4)], EYE); c.mark(x + q * 2, 16.4, 'ff9a80', 2, 1)
        elif eye == 'shut': c.line([(x - 1, 13.6), (x + 2, 13.6)], EYE)
        else: c.mark(x, 12, EYE, 2, 3); c.mark(x, 12, 'ffffff'); c.mark(x - .4, 9.8, 'ffd88c', 3, 1)
    c.pose(0, 0, 0, OX); c.fire()


POSES = {'walk': (6, lambda f, n: stand(f, n, True)), 'stand': (4, lambda f, n: stand(f, n, mouth='open')), 'look': (4, lambda f, n: stand(f, n, eye='half' if f == 2 else 'open', mouth='smile', look=-5, wag=.4)),
         'sniff': (4, lambda f, n: stand(f, n, eye='half', mouth='smile', low=13.6 + (f % 2) * 1.4, wag=.6)), 'eat': (4, lambda f, n: stand(f, n, eye='glad', mouth='chew' if f % 2 else 'open', low=12 + (f % 2) * 2.2, wag=1)),
         'bark': (2, lambda f, n: stand(f, n, mouth='bark' if f else 'smile', look=-13 if f else -4, wag=.5)), 'sit': (4, lambda f, n: sit(f, n)), 'pant': (4, lambda f, n: sit(f, n, tilt=(0, 0, 7, 7)[f], wag=.3, mouth='smile')),
         'love': (6, lambda f, n: front(f, n, eye='glad', ears=.55 + .45 * math.sin(f / n * math.tau) ** 2, wag=1.3, tilt=5 + 5 * math.sin(f / n * math.tau), sink=.8 * math.sin(f / n * math.tau) ** 2)),
         'talk': (4, lambda f, n: front(f, n, mouth='open' if f % 2 else 'smile', tilt=(0, -3, 0, 3)[f], wag=.6)), 'face': (4, lambda f, n: front(f, n, eye='shut' if f == 3 else 'open', mouth='smile', wag=.4)), 'scratch': (4, lambda f, n: sit(f, n, eye='glad', mouth='smile', tilt=12, wag=.2, scratch=True)),
         'lie': (4, lambda f, n: lie(f, n, eye='open' if f != 2 else 'shut')), 'flop': (4, lambda f, n: lie(f, n, eye='half', up=False)), 'back': (4, lambda f, n: lie(f, n, turned=True)), 'play': (4, lambda f, n: bow(f, n)), 'stretch': (4, lambda f, n: bow(f, n, eye='shut', mouth='yawn', wag=.3)), 'sleep': (4, curl)}


def things():
    """Its bed, its bowl and its ball."""
    c = Clay(52, 26); shade(26, 22, 24, 2.6); k = c.lump(z=0, tex=lambda x, y: .8 * math.sin(x * 1.3 + (y // 3 % 2) * 1.6) * (1 if y % 3 else -.6)); k.ball(WICKER, 26, 15, 24, 7.6, rz=5); k.ball(WICKER, 26, 11, 24, 6.6, rz=5); q = c.lump(z=6, tex=fur(.3, 15, 6, 2)); q.ball(WOOL, 26, 9.4, 20.6, 5, rz=3); c.fire(); keep('corgi_bed', 26, 23)
    begin(52, 26); c = Clay(52, 26); k = c.lump(z=0, tex=lambda x, y: .8 * math.sin(x * 1.3 + (y // 3 % 2) * 1.6) * (1 if y % 3 else -.6)); k.ball(WICKER, 26, 15, 24, 7.6, rz=5); c.fire(); p = kit.im.load()
    for x in range(52):
        for y in range(26):
            if y < 13.4 + (1 - ((x - 26) / 24) ** 2 if abs(x - 26) < 24 else 0) * 3.4: p[x, y] = (0, 0, 0, 0)
    keep('corgi_bed_rim', 26, 23)
    for full in (0, 1):
        c = Clay(20, 13); shade(10, 10, 8.6, 1.6); k = c.lump(); k.ball(BOWL, 10, 8, 8.4, 3.6, rz=3); k.ball(BOWL, 10, 5.4, 8.4, 2.8, rz=3); q = c.lump(z=3); q.ball(BOWL[:1] * 6, 10, 5, 6.6, 1.7, rz=.4)
        if full: m = c.lump(z=5); [m.ball(MEAT, 10 + x, 4.4 + y, 2, 1.6) for x, y in ((-4, .2), (-1.4, -.8), (1.6, -.6), (4.2, .2), (0, .8))]
        c.mark(8, 9, 'fff2d8', 4, 1); c.mark(7, 8, 'fff2d8', 2, 1); c.mark(11, 8, 'fff2d8', 2, 1); c.mark(7, 10, 'fff2d8', 2, 1); c.mark(11, 10, 'fff2d8', 2, 1); c.fire(); keep('corgi_bowl_full' if full else 'corgi_bowl', 10, 11)
    begin(7, 8); [b(x, y, w, 1, 'f4ecff') for x, y, w in ((1, 1, 5), (4, 2, 1), (3, 3, 1), (2, 4, 1), (1, 5, 5))]; [b(x, y, w, 1, '7c6aa8') for x, y, w in ((1, 6, 5), (5, 2, 1), (4, 3, 1), (3, 4, 1))]; keep('corgi_z', 3, 7)
    for f in range(4):
        c = Clay(11, 12); shade(5, 10, 4, 1); a = f * math.pi / 2; k = c.lump(paint=lambda x, y: CREAM if abs((x - 5) * math.sin(a) + (y - 5.6) * math.cos(a)) < .9 else None); k.ball(BALL, 5, 5.6, 4.4, 4.4); c.fire(); keep(f'corgi_ball-{f}', 5, 11)


def make_corgi():
    for name, (n, draw) in POSES.items():
        for f in range(n): draw(f, n); keep(f'corgi_{name}-{f}', round(MID * SIZE), round(G * SIZE) + 1)
    things()


if __name__ == '__main__':
    make_corgi(); z = 4; rows = [[kit.parts[f'corgi_{n}-{f}'][0] for f in range(k)] for n, (k, _) in POSES.items()] + [[]] + [[kit.parts[n][0] for n in ('corgi_bed', 'corgi_bowl', 'corgi_bowl_full', 'corgi_ball-0', 'corgi_ball-1')]]; out = Image.new('RGB', (12 * 50 * z // 2 + 200 * z, 9 * 38 * z), (92, 70, 62))
    for i, row in enumerate(rows):
        x = (i % 2) * 5 * 50 * z if i else 0
        for im in row: big = im.resize((im.width * z, im.height * z), 0); out.paste(big, (x, i // 2 * 38 * z), big); x += 50 * z
    out.save(sys.argv[1])
