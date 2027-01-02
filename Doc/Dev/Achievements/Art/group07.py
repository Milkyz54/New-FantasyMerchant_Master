"""The sea: the ship, Nerissa on her rock, the gate of pearl, two pearls and a crown, the little blue pan, Fathom with the city on her back, the chain, the song."""
import math
from card import *

G = 7
SEA = GROUPS[G][1]
SHELL, PEARLY, FATHOM = ramp('3c5c74 7094a0 a4c0c0 d0e0d4 f0f4e4 ffffff'), ramp('6a5c94 a094c0 ccc4e0 ece8f6 ffffff ffffff'), ramp('12304a 1e4a66 2f6c84 4a8c9c 78b4b4 b0dcd0')
SAIL, CORAL = ramp('7c5c44 b08c64 dcc090 f4e4bc fffae0 ffffff'), ramp('5c1830 983048 d8586c f48c8c fcc4b4 ffece4')
PAN = ramp('0c1a3c 1c3260 2a4a8c 3a6ec0 8ab8f0 d4ecff')


def deep(cx=32, cy=10, rays=True, reach=66, k0=.06, k1=.86):
    """Under water: light falls in from above."""
    return ground(lambda x, y: tone(SEA, k0 + k1 * max(0, 1 - math.hypot((x - cx) * .8, y - cy) / reach) + (.09 if rays and math.sin((x - cx) / (y + 22) * 24) > .25 else 0) * max(0, 1 - y / 58), int(x), int(y)))


def bubbles(im, *at): return lay(im, flat(lambda: [(o(x, y, r, r, '8cdcf0'), o(x + .4, y + .4, max(.3, r - 1), max(.3, r - 1), '3c96c0'), b(round(x - r * .5), round(y - r * .5), 1, 1, 'ffffff')) for x, y, r in at]), cast=None)


def waves(im, *rows):
    def f():
        for y, amp, long, k, cols in rows:
            for x in range(N):
                h = round(y + amp * math.sin(x / long * math.tau + k)); b(x, h, 1, N - h, cols[0]); b(x, h, 1, 2, cols[1])
                if math.sin(x / long * math.tau + k) < -.72: b(x, h, 1, 1, 'ffffff')
                if (x * 3 + y) % 17 < 5: b(x, h + 5, 1, 1, cols[1])
    return lay(im, flat(f), cast=None)


def i49():
    im = sky(ramp('28509c 3c74b8 64a4d0 94ccdc c8e8e0 f8ecc4 fff8e0'), .10, 1, 46); lay(im, flat(lambda: [o(x, y, r, r * .55, 'f8fcfc') for x, y, r in ((10, 14, 7), (17, 12, 5), (55, 24, 7), (49, 26, 5))]), cast=None)
    def ship(q):
        q.lump(z=-2, soft=1).limb(WOOD, (31, 47, 1.7), (31, 6, 1.3)); q.lump(z=-3, soft=1).limb(WOOD, (50, 46, 1.2), (62, 38, .8)); q.lump(z=-1, gloss=.4).slab(SCARLET, [(31.6, 5), (41, 7.6), (31.6, 11)], rise=1)
        cloth = lambda u, v: (-.5 if round(v) in (23, 33) else 0) + (noise(u / 5, v / 8, 3) - .5) * .5
        q.lump(z=3, soft=4, gloss=.2, tex=cloth, paint=lambda u, v: SCARLET if 26 < v < 31 else SAIL).slab(SAIL, [(13, 14), (46, 13), (51, 25), (50, 38), (12, 40), (15, 27)], rise=7); q.lump(z=9, soft=1).limb(WOOD, (12, 14, 1.3), (47, 13, 1.3)); q.lump(z=9, soft=1).limb(WOOD, (11, 40, 1.2), (51, 38, 1.2)); q.lump(z=0, soft=2, gloss=.2).slab(SAIL, [(53, 16), (61, 38), (51, 40)], rise=3)
        plank = lambda u, v: -1.1 if round(v) % 4 == 0 else (noise(u / 7, v, 2) - .5) * .8
        q.lump(z=5, soft=2, tex=plank).slab(WOOD, [(8, 43), (57, 42), (53, 52), (46, 59), (18, 59), (11, 52)], rise=5); q.lump(z=10, gloss=.7, soft=1).limb(GOLD, (7.4, 43, 1.6), (32, 45, 1.6), (58, 42, 1.6)); [q.lump(z=12, gloss=.9).ball(GOLD, x, 50, 1.9) for x in (21, 31, 41)]
    lay(im, model(ship), cast=(2, 2)); waves(im, (55, 1.6, 19, .6, ('2068a0', '78c8d8')), (59, 1.4, 15, 2.4, ('144478', '3c96c0'))); star4(im, 20, 19, 3); return im


def i50():
    im = ground(lambda x, y: tone(ramp('0c1440 1c2a6c 34509c 5c80bc 94b4d4 d4d8dc fff0d0'), .10 + y / 110 + .5 * max(0, 1 - math.hypot(x - 46, y - 16) / 30), int(x), int(y))); stars(im, 16, 6, (5, 5, 58, 30))
    lay(im, flat(lambda: (o(46, 17, 11, 11, 'f8ecc0'), o(46, 17, 10, 10, 'fffbe4'), o(49, 14, 2, 2, 'f0e0b0'), o(43, 20, 2.4, 2, 'f0e0b0'), o(50, 21, 1.2, 1.2, 'f0e0b0'))), cast=None)
    def rock(q): q.lump(z=0, soft=3, tex=lambda u, v: (noise(u / 2.4, v / 2.4, 5) - .5) * 1.5).limb(ramp('1c2040 343c64 545c84 7c84a4 a8b0c4 d8dce0'), *[(33 + math.cos(a) * 24, 37 + math.sin(a) * 19, r) for a, r in ((2.95, 1.2), (2.6, 4), (2.2, 7), (1.8, 8.6), (1.3, 8.4), (.9, 6.4), (.5, 3.6), (.2, 1))]); q.lump(z=9, soft=1).ball(LEAFY, 15, 53, 4, 1.6).ball(LEAFY, 47, 55, 5, 1.6)
    lay(im, model(rock), cast=(2, 2)); lay(im, line_round(game('Merfolk', 'mer_nerissa_glad'), '141c44'), (9, 3), (2, 2)); waves(im, (58, 1.4, 17, 1, ('2068a0', '78c8d8')), (62, 1, 13, 2.4, ('144478', '3c96c0'))); star4(im, 12, 14, 2); return im


def i51():
    im = deep(32, 30, False, 50, .04, .9)
    def gate(q):
        ridge = lambda cx, cy: lambda u, v: -1.0 if int((math.atan2(v - cy, u - cx) / math.pi + 1) * 15) % 2 == 0 else .3
        q.lump(z=0, soft=2, tex=ridge(32, 32)).limb(SHELL, *[(32 + math.cos(a) * 17.4, 30 + math.sin(a) * 15, 5) for a in (math.pi * (1 + i / 12) for i in range(13))])
        for s in (-1, 1):
            x = 32 + s * 21; q.lump(z=5, soft=3, tex=lambda u, v: -.9 if round(v + u * .3 * s) % 9 == 0 else (noise(u / 2, v / 5, 3) - .5) * .9).slab(SHELL, [(x - 5.4, 24), (x + 5.4, 24), (x + 7, 61), (x - 7, 61)], rise=5)
            q.lump(z=9, soft=2, tex=ridge(x, 26)).slab(SHELL, [(x - 9, 26), (x - 7.6, 19), (x - 3, 15), (x + 3, 15), (x + 7.6, 19), (x + 9, 26)], rise=3); q.lump(z=9, soft=1, tex=lambda u, v: -.9 if round(v) % 3 == 0 else .2).limb(SHELL, (x, 15, 2.6), (x, 6, .7)); q.lump(z=13, gloss=.8, soft=1).limb(PEARLY, (x - 8, 27, 1.5), (x, 28, 1.6), (x + 8, 27, 1.5)); q.lump(z=12, gloss=1.2).ball(AQUA, x, 37, 2.9); q.lump(z=12, gloss=.7, tex=ridge(x, 48)).slab(GOLD, [(x - 4.6, 48), (x - 3, 44), (x, 42.6), (x + 3, 44), (x + 4.6, 48)], rise=1.6)
        [q.lump(z=7, gloss=1).ball(PEARLY, 32 + math.cos(a) * 20, 29 + math.sin(a) * 18.4, 1.7) for a in (math.pi * (1.16 + i * .68 / 6) for i in range(7))]
    lay(im, model(gate), cast=(2, 2))
    def steps(): b(18, 57, 28, 7, SHELL[2]); b(18, 57, 28, 1, SHELL[4]); b(16, 60, 32, 4, SHELL[3]); b(16, 60, 32, 1, SHELL[5])
    lay(im, flat(steps), cast=None); lay(im, model(lambda q: q.lump(gloss=1.3, soft=3).ball(PEARLY, 32, 38, 8)), cast=(2, 2)); shine(im, 32, 38, 22, 'dcfaf8', .4); star4(im, 29, 35, 6, 'ffffff', 'dcfaf8'); bubbles(im, (21, 9, 1.4), (42, 11, 1.8), (25, 50, 1.2)); return im


def i52():
    im = deep(32, 22, True, 56, .06, .9)
    def cushion(q): q.lump(z=0, soft=4, tex=lambda u, v: (noise(u / 2, v / 2, 3) - .5) * .8).slab(ramp('1c0c40 342068 5c3c9c 8c68c8 bca0e8 e8dcff'), [(7, 45), (32, 42), (57, 45), (60, 52), (56, 59), (32, 61), (8, 59), (4, 52)], rise=7); [q.lump(z=9, gloss=.8).ball(GOLD, x, 52, 2.3) for x in (6, 58)]
    lay(im, model(cushion), cast=(2, 2))
    def crown(q):
        m = q.lump(z=0, gloss=1, soft=1.4); m.slab(GOLD, [(13, 43), (9, 21), (17.6, 30), (21, 14), (28, 27), (32, 9), (36, 27), (43, 14), (46.4, 30), (55, 21), (51, 43)], rise=3); q.lump(z=5, gloss=1).limb(GOLD, (13, 43, 2.9), (32, 45, 3.1), (51, 43, 2.9)); [q.lump(z=8, gloss=1.2).ball(c_, x, y, 1.9) for x, y, c_ in ((20, 44, AQUA), (32, 45.2, CORAL), (44, 44, AQUA))]
        [q.lump(z=5, gloss=1.1).ball(PEARLY, x, y, 2.6) for x, y in ((9, 20), (21, 13), (32, 8.6), (43, 13), (55, 20))]
    lay(im, model(crown), cast=(2, 3)); lay(im, model(lambda q: (q.lump(z=0, gloss=1.3, soft=2).ball(PEARLY, 25, 33, 6.2), q.lump(z=4, gloss=1.3, soft=2).ball(ramp('7c3c64 bc6c90 ec9cb4 fcd0d8 ffffff ffffff'), 38.4, 34, 6.2))), cast=(1, 2)); star4(im, 23, 30, 4); star4(im, 37, 31, 4); star4(im, 51, 30, 2); return im


def i53():
    im = glow(G, 30, 30, .74, .08, 46, 0, cols=ramp('2a1420 4a2430 7c4038 b87048 e4a868 f8dca0 fff4d0'))
    def table(): [b(0, y, 64, 1, mix(WOOD[2], WOOD[1], ((y * 7) % 5) / 6)) for y in range(44, 64)]; b(0, 44, 64, 1, WOOD[4]); [b(x, y, n, 1, WOOD[1]) for x, y, n in ((3, 49, 14), (30, 52, 20), (8, 57, 22), (40, 60, 18))]
    lay(im, flat(table), cast=None)
    def pan(q):
        q.lump(z=0, soft=1, tex=lambda u, v: (noise((u + v) / 7, (u - v) / 1.4, 4) - .5) * 1.3).limb(WOOD, (41, 24, 2.5), (50, 15.6, 3), (57, 9.4, 3.2)); q.mark(56, 9, '2c1610', 2, 2); q.lump(z=3, gloss=.6).slab(IRON, [(37, 24), (41, 20), (45, 24), (41, 28)], rise=1.6)
        q.lump(z=2, gloss=.7, soft=2).ball(PAN, 27, 42, 21.4, 12.4, rz=9); q.lump(z=8, gloss=.8, soft=1).ball(PAN[1:] + [PAN[5]], 27, 38, 21.6, 11.8, rz=3)
    lay(im, model(pan), cast=(3, 3))
    def inside():
        o(27, 38.4, 17.6, 9, PAN[0]); o(27, 39.4, 16.6, 8, PAN[1]); o(26.6, 40, 13, 5.8, PAN[2]); kit.d.arc((11, 31, 43, 47), 200, 262, fill=c(PAN[3])); kit.d.arc((15, 33, 39, 46), 20, 70, fill=c(PAN[3]))
        o(34, 42, 4.4, 2.2, PAN[0]); kit.d.arc((29, 39, 39, 45), 20, 150, fill=c(PAN[4])); [b(x, y, 2, 1, '6a4020') for x, y in ((8, 41), (22, 50), (41, 46))]; b(12, 33, 5, 2, 'd4ecff'); b(10, 35, 2, 2, '8ab8f0')
    lay(im, flat(inside), cast=None); star4(im, 14, 32, 5, 'ffffff', 'd4ecff'); star4(im, 45, 47, 2, 'ffffff', 'd4ecff')
    def steam(): [l([(x + math.sin(t / 3 + k) * 2, 27 - t) for t in range(0, n, 2)], 'f4e4d0', 1) for x, k, n in ((18, 0, 13), (26, 2, 17), (33, 4, 12))]
    lay(im, flat(steam), cast=None); return im


def whale(q, x, y, s=1.0, z=0, glad=True):
    """Fathom, from her left: mottled teal above, pale below, a wide calm eye and a warm cheek."""
    X = lambda a: x + a * s; Y = lambda a: y + a * s; back = lambda u, v: (noise(u / 4, v / 1.6, 4) - .5) * 1.7; belly = ramp('5a88a0 8ab0b8 c0d8d0 e8f0dc f4f8e8 ffffff')
    q.lump(z=z - 1, soft=2, tex=back).slab(FATHOM, [(X(21), Y(0)), (X(29), Y(-9)), (X(30), Y(-3)), (X(33), Y(4)), (X(25), Y(5))], rise=2.4)
    low = lambda u, v: belly if (v - y) / s > 2.6 + 3.6 * math.sin(min(1, max(0, ((u - x) / s + 26) / 46)) * math.pi) - ((u - x) / s > 2) * ((u - x) / s - 2) * .18 else None
    m = q.lump(z=z, soft=5 * s, gloss=.25, paint=low, tex=lambda u, v: (-.9 if round((v - y) / s * 1.1) % 3 == 0 else .2) if low(u, v) else back(u, v)); m.ball(FATHOM, X(-9), Y(0), 19 * s, 12.4 * s, rz=11 * s); m.limb(FATHOM, (X(-6), Y(-.5), 11.6 * s), (X(8), Y(0), 8.6 * s), (X(19), Y(.4), 4 * s), (X(25), Y(0), 2.2 * s))
    q.lump(z=z + 10, soft=2, tex=back).slab(FATHOM, [(X(-8), Y(7)), (X(0), Y(8)), (X(-3), Y(17)), (X(-9), Y(18))], rise=2)


def whale_face(x, y, s=1.0, shut=False):
    X = lambda a: round(x + a * s); Y = lambda a: round(y + a * s)
    if shut: [b(X(-18) - 2 + i, Y(-1) + d, 1, 1, '0a1a2c') for i, d in enumerate((0, 1, 2, 2, 1, 0))]
    else: b(X(-18) - 1, Y(-3), 4, 5, '0a1a2c'); b(X(-18) - 2, Y(-2), 6, 3, '0a1a2c'); b(X(-18) - 1, Y(-3), 2, 2, 'ffffff'); b(X(-18) + 2, Y(0), 1, 1, 'bcf0ec')
    b(X(-15), Y(3), 4, 2, 'e89a98'); l([(X(-26), Y(4)), (X(-21), Y(6)), (X(-13), Y(7))], '12304a', 1)


def i54():
    im = deep(32, 4, True, 70, .04, .84); x, y, z = 30, 41, .9
    def city():                                                               # towers of shell on her back, with lights
        for X, h, w, col in ((17, 13, 6, 3), (25, 21, 7, 4), (33, 27, 8, 4), (41, 18, 7, 3), (48, 11, 6, 3)):
            b(X - w // 2, 36 - h, w, h, SHELL[col]); b(X - w // 2, 36 - h, 2, h, SHELL[5]); b(X + w // 2 - 1, 36 - h, 1, h, SHELL[1]); [b(X - w // 2 - 1 + i, 36 - h - 1 - i, w + 2 - i * 2, 1, (CORAL if col == 3 else BLUE)[4 - min(3, i)]) for i in range((w + 3) // 2)]; b(X, 36 - h - (w + 3) // 2 - 2, 1, 2, GOLD[5]); [b(X - 1 + (k % 2) * 2 - 1, 36 - h + 3 + k * 4, 2, 2, 'fff0a0') for k in range(max(1, h // 5))]
        for a in range(3): kit.d.arc((21 + a * 8, 24, 33 + a * 8, 38), 180, 360, fill=c(SHELL[4]))
    lay(im, flat(city, '0c2040'), cast=(1, 1)); lay(im, model(lambda q: whale(q, x, y, z)), cast=(2, 3)); lay(im, flat(lambda: whale_face(x, y, z)), cast=None); lay(im, flat(lambda: [b(a, e, 1, 1, 'b0dcd0') for a, e in ((30, 36), (36, 38), (41, 37), (45, 40), (34, 42), (25, 34))]), cast=None); shine(im, 32, 18, 24, 'fff6c8', .30); bubbles(im, (7, 26, 1.8), (10, 20, 1.2), (57, 24, 1.6), (54, 56, 1.3)); return im


def i55():
    im = deep(20, 2, True, 74, .05, .95); x, y, z = 30, 26, .9
    lay(im, model(lambda q: whale(q, x, y, z)), cast=(2, 3)); lay(im, flat(lambda: whale_face(x, y, z)), cast=None)
    def chain(q):
        M = ramp('1a1420 34283c 584a5c 84748c b8a8b8 ece0e0')
        def link(cx, cy, a, side): c_, s_ = math.cos(a), math.sin(a); q.lump(z=10 + side, gloss=.9, soft=.8).limb(M, *([(cx + u * c_, cy + u * s_, 1.8) for u in (-4, 4)] if side else [(cx + math.cos(t * math.tau / 12) * 4.8 * c_ - math.sin(t * math.tau / 12) * 3 * s_, cy + math.cos(t * math.tau / 12) * 4.8 * s_ + math.sin(t * math.tau / 12) * 3 * c_, 1.4) for t in range(13)]))
        for i, (cx, cy, a) in enumerate(((7, 57, -.5), (13, 54, -.4), (19, 51.4, -.5), (24.6, 47.6, -.9))): link(cx, cy, a, i % 2)
        for i, (cx, cy, a) in enumerate(((58, 58, .4), (52, 55, .5), (46, 52, .5), (41, 47.6, .9))): link(cx, cy, a, i % 2)
        for cx, cy, r in ((31, 48, 1.3), (34.6, 51, 1.1), (30, 53, 1)): q.lump(z=12).ball(M, cx, cy, r)
    lay(im, model(chain), cast=(1, 2)); star4(im, 33, 45, 7, 'ffffff', 'dcfaf8'); bubbles(im, (8, 10, 1.6), (13, 15, 1.2), (52, 12, 1.8), (57, 18, 1.2)); return im


def i56():
    im = deep(32, 24, True, 58, .06, .88)
    def shell(q):
        for i in range(9):
            a = math.pi * (1.06 + i * .88 / 8); x1, y1 = 27 + math.cos(a) * 24, 51 + math.sin(a) * 30; q.lump(z=5 - abs(i - 4) * .5, gloss=.4, soft=1.4).limb(CORAL if i % 2 else ramp('7c3c50 b46070 e88c94 fcbcb8 ffe0d8 fff6f0'), (27, 53, 2), ((27 + x1) / 2, (51 + y1) / 2, 3.7), (x1, y1, 4.4))
        q.lump(z=10, gloss=.5, soft=1).slab(CORAL, [(17, 52), (37, 52), (34, 59), (20, 59)], rise=3); q.lump(z=14, gloss=1.3).ball(PEARLY, 27, 50, 4.6)
    lay(im, model(shell), cast=(2, 3))
    def note(q):
        for (x, y) in ((40, 31), (52, 27)): q.lump(z=12, gloss=1, soft=1).ball(GOLD, x, y, 4.8, 3.8, a=-20)
        q.lump(z=12, gloss=1, soft=1).limb(GOLD, (44, 30, 1.3), (44, 12, 1.3)); q.lump(z=12, gloss=1, soft=1).limb(GOLD, (56, 26, 1.3), (56, 8.6, 1.3)); q.lump(z=13, gloss=1, soft=1).slab(GOLD, [(43, 11), (57, 7), (57, 12.6), (43, 16.6)], rise=2)
    lay(im, model(note), cast=(2, 3)); star4(im, 25, 48, 3); star4(im, 12, 15, 3, 'ffffff', 'dcfaf8'); bubbles(im, (21, 11, 1.8), (29, 8, 1.2), (57, 42, 1.6), (53, 50, 1.2)); return im
