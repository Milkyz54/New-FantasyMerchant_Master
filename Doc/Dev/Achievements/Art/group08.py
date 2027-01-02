"""Pawprint Harbor: the ticket, the gate with ears, the kitten on a lap, the bowl with one ear, the trail of light, the moon, the raised paw, the cloth."""
import math
from card import *
from group07 import PAN, waves

G = 8
CREAM_, GREY_, CANDY = ramp('796d78 9e8d86 c2ae94 e0c8a0 ebd8b4 f6e8c8'), ramp('3c3a54 5c5c78 84869c acb0bc d0d4d8 f0f2f2'), ramp('7c3c64 b85c84 ec8ca8 fcb8c4 ffdce0 fff4f4')
ROBE, SASH = ramp('8c8496 b4aab4 d8cec8 f2e8d8 fff8ea ffffff'), ramp('5c1420 8c2130 c03a40 e25c54 f59080 ffc4b0')
EARS = ramp('a84a68 dc7488 f0949a f6b8b4 ffd6cc ffece4')


def pad(q, x, y, s, cols, z=0, a=0, gloss=.6):
    """The print of a paw: one large pad and four small ones."""
    c_, s_ = math.cos(math.radians(a)), math.sin(math.radians(a)); R = lambda u, v: (x + (u * c_ - v * s_) * s, y + (u * s_ + v * c_) * s)
    m = q.lump(z=z, gloss=gloss, soft=2 * s); m.ball(cols, *R(0, 3), 6.4 * s, 4.8 * s, a=a).ball(cols, *R(-3.4, 4.8), 3.8 * s, 3.4 * s).ball(cols, *R(3.4, 4.8), 3.8 * s, 3.4 * s)
    for u, v, t in ((-8.4, -2.4, -24), (-3.2, -7.2, -8), (3.2, -7.2, 8), (8.4, -2.4, 24)): q.lump(z=z, gloss=gloss, soft=1).ball(cols, *R(u, v), 2.5 * s, 3.5 * s, a=t + a)


def pad_flat(x, y, col, s=1):
    b(x - 2 * s, y, 5 * s, 3 * s, col); b(x - s, y - s, 3 * s, s, col)
    for u, v in ((-4, -2), (-2, -4), (1, -4), (3, -2)): b(x + u * s, y + v * s, 2 * s, 2 * s, col)


def i57():
    im = ground(lambda x, y: tone(ramp('201838 342c58 544c80 7c78a8 a8a8cc d0d4e4 f0f2f4'), .30 + y / 130 + (noise(x / 15, y / 4, 2) - .5) * .5 + .28 * math.exp(-((x - 32) ** 2 + (y - 30) ** 2) / 380), int(x), int(y)))
    def boards(): [b(0, y, 64, 5, c_) or b(0, y, 64, 1, k) for y, c_, k in ((49, '5c4a68', '8c7c98'), (54, '4c3c5c', '7c6c8c'), (59, '3c3050', '6c5c80'))]; [b(x, y, 1, 5, '2c2240') for x, y in ((13, 49), (41, 49), (27, 54), (55, 54), (9, 59), (38, 59))]
    lay(im, flat(boards), cast=None)
    def ticket(q):
        q.pose(-14, 32, 30); edge = lambda u, v: -.3 if noise(u / 2, v / 2, 6) > .74 else .1
        q.lump(z=0, soft=1.4, tex=edge).slab(PAPER, [(6, 17), (58, 17), (58, 26), (55.4, 28), (55.4, 32), (58, 34), (58, 44), (6, 44), (6, 34), (8.6, 32), (8.6, 28), (6, 26)], rise=1.6)
        q.lump(z=2, gloss=.3, soft=.8).limb(VIOLET, (11, 21, .8), (53, 21, .8), (53, 40, .8), (11, 40, .8), (11, 21, .8)); pad(q, 26, 30.6, .92, VIOLET, 3, 0, .5)
        for y in range(20, 43, 3): q.mark(41, y, '9a7048', 1, 2)
        q.lump(z=2.6, gloss=.9, soft=1).ball(GOLD, 47.4, 30.6, 3.8); q.mark(46, 30, 'fff0ae', 3, 1); q.mark(47, 29, 'fff0ae', 1, 3)
    lay(im, model(ticket), cast=(3, 4)); p = im.load()
    for y in range(40, 64):                                                   # the fog rolls over its lower edge
        for x in range(N):
            t = .62 * max(0, 1 - abs(y - 53) / 11) * (.3 + noise(x / 9, y / 3, 8)); t = math.floor(t * 6 + (BAYER[(y & 3) * 4 + (x & 3)] + .5) / 16) / 6
            if t > 0: v = p[x, y]; p[x, y] = tuple(round(v[i] + ((216, 218, 232)[i] - v[i]) * min(1, t)) for i in range(3)) + (255,)
    star4(im, 50, 13, 3); return im


def i58():
    im = sky(ramp('4c5cac 7c84c8 b0a4dc dcc0e4 f8d8e0 ffe8d8 fff6e4'), .08, 1, 52); lay(im, flat(lambda: [o(x, y, r, r * .55, 'fff8fa') for x, y, r in ((9, 22, 7), (56, 26, 7), (51, 24, 5))]), cast=None); waves(im, (50, 1, 15, 1, ('4c94b8', 'a8dce0')))
    def gate(q):
        stripe = lambda u, v: SCARLET[:2] + CANDY[2:4] + CANDY[3:5] if int((u * .7 + v) / 4) % 2 else WHITE
        for s in (-1, 1): q.lump(z=0, gloss=.7, soft=2, paint=stripe).limb(WHITE, (32 + s * 20, 58, 4.2), (32 + s * 20, 26, 4)); q.lump(z=6, gloss=.5, soft=2, tex=lambda u, v: -.6 if round(u) % 4 == 0 else .1).slab(ramp('7a4a12 a86f1c dca032 f6c654 ffe698 fff8d0'), [(32 + s * 20 - 7, 52), (32 + s * 20 + 7, 52), (32 + s * 20 + 6, 60), (32 + s * 20 - 6, 60)], rise=3); q.lump(z=9, gloss=.5, soft=2).ball(CANDY, 32 + s * 20, 51.6, 7.4, 2.8)
        for s in (-1, 1): q.lump(z=2, gloss=.3, soft=1).slab(VIOLET, [(32 + s * 9, 16), (32 + s * 19, 4), (32 + s * 25, 20)], rise=3); q.lump(z=6, soft=1).slab(EARS, [(32 + s * 13, 15), (32 + s * 18.6, 8), (32 + s * 22, 18)], rise=1.4)
        q.lump(z=5, gloss=.7, soft=3).slab(ramp('8c6c94 c0a4c4 ecdcec fcf4fa ffffff ffffff'), [(6, 30), (7, 20), (14, 14.6), (32, 11.4), (50, 14.6), (57, 20), (58, 30), (50, 32), (46, 27), (32, 24.6), (18, 27), (14, 32)], rise=5)
        for s in (-1, 1): q.lump(z=11, gloss=1.1, soft=1).ball(GOLD, 32 + s * 9.4, 18.6, 4.4); q.mark(32 + s * 9.4 - 1, 16, '1c1440', 2, 5); q.mark(32 + s * 9.4 - 1, 16, 'ffffff', 1, 1)
        q.lump(z=12, gloss=.5).ball(EARS, 32, 22.6, 1.8, 1.3)
        q.lump(z=3, gloss=1).limb(GOLD, (32, 11, 1.2), (32, 8, 1.2)); q.lump(z=4, gloss=1, soft=1).slab(GOLD, [(34, 3), (30, 4), (28.6, 7), (30, 10.4), (34, 11), (31.6, 8.8), (31.4, 5.4)], rise=1.6)
        for i, col in enumerate((AQUA, CANDY, CORN, CANDY, AQUA)): a = math.pi * (.1 + i * .2); q.lump(z=12, gloss=.9).ball(col, 32 - math.cos(a) * 21, 27.6 + abs(i - 2) * 1.4, 2)
    lay(im, model(gate), cast=(2, 2)); lay(im, flat(lambda: [b(x, 60, 7, 4, col) or b(x, 60, 7, 1, mix(col, 'ffffff', .4)) for x, col in zip(range(-2, 64, 7), ('b49ce0', 'f0b0c0', 'a8d8d0', 'f4d08c', 'b49ce0', 'f0b0c0', 'a8d8d0', 'f4d08c', 'b49ce0', 'f0b0c0'))]), cast=None); lay(im, flat(lambda: pad_flat(31, 44, 'b87cb8'), None), cast=None); return im


def curled(q, x, y, s, fur_, cloth, sash=SASH, z=10):
    """A cat asleep: the head to the left, one ear folded, the striped coat behind."""
    X = lambda a: x + a * s; Y = lambda a: y + a * s; hair = lambda u, v: (noise(u / 2, v / 1.6, 5) - .5) * .7
    q.lump(z=z, soft=4 * s, tex=lambda u, v: -.7 if round((u - x) / s + (v - y) / s * .2) % 4 == 0 else .2).ball(cloth, X(11), Y(2), 15 * s, 12 * s, rz=10 * s); q.lump(z=z + 7, soft=1, paint=lambda u, v: GOLD if round(u / 2) % 2 else BLUE).limb(BLUE, (X(0), Y(13), 1.5 * s), (X(11), Y(14.6), 1.6 * s), (X(23), Y(11), 1.5 * s)); q.lump(z=z + 9, soft=2, tex=hair).ball(fur_, X(3), Y(14.4), 5 * s, 3 * s).ball(fur_, X(16), Y(15.4), 4.4 * s, 2.8 * s)
    q.lump(z=z + 8, soft=2, tex=hair).limb(fur_, (X(0), Y(11), 3.2 * s), (X(-12), Y(13), 3.2 * s))
    for pts, inner in (([(-20, -6), (-24, -14), (-12, -14)], None), ([(-5, -12), (2, -22), (5, -8)], [(-2, -11), (1.6, -17), (3, -9)])):
        q.lump(z=z + 9, soft=1).slab(fur_, [(X(a), Y(b_)) for a, b_ in pts], rise=2.4)
        if inner: q.lump(z=z + 12, soft=1).slab(EARS, [(X(a), Y(b_)) for a, b_ in inner], rise=1)
    q.lump(z=z + 10, soft=5 * s, tex=hair).ball(fur_, X(-9), Y(-3), 14.6 * s, 11.8 * s, rz=10 * s); q.lump(z=z + 9, soft=1).slab(fur_, [(X(-22), Y(-9)), (X(-15), Y(-14)), (X(-19), Y(0)), (X(-25), Y(1))], rise=3)
    q.lump(z=z + 14, gloss=.5, soft=1).limb(sash, (X(-17), Y(7), 1.6 * s), (X(-8), Y(10), 1.8 * s), (X(2), Y(6), 1.6 * s)); q.lump(z=z + 18, gloss=1.1).ball(GOLD, X(-8), Y(11), 2.7 * s)
    for a in (-16, -4): [q.mark(X(a) - 2 + i, Y(-2) + d, '22233b', 1, 1) for i, d in enumerate((0, 1, 1, 1, 0))]
    q.mark(X(-20) - 1, Y(2), 'f0949a', 3, 2); q.mark(X(0) - 1, Y(2), 'f0949a', 3, 2); q.mark(X(-10) - .5, Y(1.4), 'e25c54', 2, 1); q.mark(X(-11.6), Y(3), '22233b', 2, 1); q.mark(X(-9), Y(3), '22233b', 2, 1); q.mark(X(-10) - .2, Y(2.4), '22233b', 1, 1)


def i59():
    im = ground(lambda x, y: tone(ramp('2c1c3c 54305c 8c5078 c88090 eca89c fcd4b0 fff0d0'), .96 - math.hypot(x - 32, y - 18) / 66, int(x), int(y)))
    def lap(q):                                                               # two knees and the blanket over them
        q.lump(z=0, soft=3, tex=lambda u, v: (noise(u / 2, v / 1.4, 3) - .5) * 1.0).limb(BLUE, (14, 64, 13), (22, 55, 12)).limb(BLUE, (50, 64, 13), (42, 55, 12)).ball(BLUE, 32, 60, 20, 11, rz=9)
    lay(im, model(lap), cast=None); lay(im, model(lambda q: curled(q, 34, 33, 1.02, CREAM_, ROBE)), cast=(2, 3))
    def zed(): [[b(x, y, n, 1, col), b(x, y + n - 1, n, 1, col)] + [b(x + n - 1 - i, y + i, 1, 1, col) for i in range(n)] for x, y, n, col in ()]
    lay(im, flat(lambda: (o(50, 11, 5, 4, 'fff4e4'), o(45, 17, 1.6, 1.4, 'fff4e4'), pad_flat(50, 11, 'f0949a')), None), cast=(1, 1)); star4(im, 12, 10, 2); return im


def i60():
    im = glow(G, 32, 28, .86, .10, 44, 12); lay(im, flat(lambda: (b(0, 52, 64, 12, '5c3a5c'), b(0, 52, 64, 1, 'b88cb0'), [b(x, 53, 1, 11, '3c2440') for x in (12, 30, 47)])), cast=None)
    def bowl(q):
        q.lump(z=0, soft=1).slab(PAN, [(10, 30), (9, 11), (22, 24)], rise=3); q.lump(z=3, soft=1).slab(EARS, [(12, 27), (12, 17), (18.6, 24)], rise=1.4)
        q.lump(z=5, gloss=.6, soft=3).slab(PAN, [(9, 29), (57, 29), (54, 41), (47, 51), (40, 56), (26, 56), (19, 51), (12, 41)], rise=9); q.lump(z=13, gloss=.9, soft=1).ball(PAN[1:] + [PAN[5]], 33, 29, 24.4, 6.4, rz=2); q.lump(z=15.4, gloss=.5, soft=1, tex=lambda u, v: .7 if noise(u / 3, v, 4) > .62 else 0).ball(ramp('7c4a1c b07830 dcac60 f4d490 fce8b8 fff8dc'), 33, 29.4, 21, 4.4, rz=1)
    lay(im, model(bowl), cast=(3, 3)); lay(im, flat(lambda: pad_flat(32, 45, 'd4ecff'), None), cast=None)
    def steam(): [l([(x + math.sin(t / 3 + k) * 2.2, 22 - t) for t in range(0, n, 2)], 'f4eefc', w) for x, k, n, w in ((27, 0, 14, 1), (35, 2, 18, 2), (44, 4, 13, 1))]
    lay(im, flat(steam), cast=None); star4(im, 52, 34, 3); return im


def i61():
    im = ground(lambda x, y: tone(ramp('0c0a28 181640 2c2864 4a4490 7870bc b0a8e0 e8e0ff'), .10 + .5 * max(0, 1 - math.hypot(x - 32, y - 33) / 34) + (noise(x / 8, y / 8, 3) - .5) * .12, int(x), int(y))); stars(im, 12, 9, (5, 5, 58, 58))
    for x, y, a in ((12, 54, 30), (53, 11, 30)): shine(im, x, y, 9, 'b8f0e8', .45)
    lay(im, flat(lambda: (pad_flat(11, 53, '74d0c4'), pad_flat(52, 12, '74d0c4'))), cast=None); shine(im, 32, 33, 30, 'a0f4e0', .55); lay(im, model(lambda q: pad(q, 32, 32, 2.0, ramp('1e7c84 38a8a4 6cd4c0 a8f4dc e0fff0 ffffff'), 0, 14, .9), '0c3c58'), cast=None); shine(im, 30, 36, 13, 'ffffff', .4); star4(im, 20, 18, 4, 'ffffff', 'a8f4dc'); star4(im, 48, 43, 3, 'ffffff', 'a8f4dc'); star4(im, 42, 54, 2, 'ffffff', 'a8f4dc'); return im


def i62():
    im = ground(lambda x, y: tone(ramp('0c0a2c 1c1850 342c7c 5c4ca4 9078c8 c8ace4 f4dcf4'), .12 + y / 130 + .2 * max(0, 1 - math.hypot(x - 32, y - 34) / 36), int(x), int(y))); stars(im, 26, 12, (5, 5, 58, 58))
    def moon(q): q.lump(z=0, gloss=.6, soft=3, tex=lambda u, v: -.8 if noise(u / 3, v / 3, 7) > .76 else .1).limb(ramp('8a5a20 c08c30 ecc054 fce08c fff4c0 fffce8'), *[(34 + math.cos(a) * 22, 29 + math.sin(a) * 22, r) for a, r in ((-.9, .8), (-.5, 2.6), (0, 5), (.5, 7.4), (1.05, 9.4), (1.6, 9.8), (2.15, 8.4), (2.7, 5.6), (3.2, 2.8), (3.55, .8))])
    lay(im, model(moon, '3c2450'), cast=(2, 3)); shine(im, 36, 50, 22, 'fff6c8', .35)
    def sleeper(q): curled(q, 34, 29, .84, GREY_, ROBE, ramp('2c4818 486c20 749838 a4c05c d0dc90 f0f4c8')); [q.lump(z=40, gloss=.8).ball(CORN, x, y, 2.1) for x, y in ((23, 11), (27.4, 9), (28, 14))]; q.lump(z=38).limb(LEAFY, (25, 17, 1), (26, 12, .9))
    lay(im, model(sleeper), cast=(1, 2)); star4(im, 13, 14, 4); star4(im, 51, 12, 3); star4(im, 9, 40, 2); return im


def i63():
    im = glow(G, 32, 30, .96, .14, 46, 14)
    lay(im, line_round(game('PawFaces', 'pf_kitten_glad').crop((0, 0, 64, 62)), '22233b'), (-6, 4), (2, 3))
    def paw_(q): hair = lambda u, v: (noise(u / 2, v / 1.6, 5) - .5) * .7; q.lump(z=0, soft=2, tex=lambda u, v: -.7 if round(u) % 4 == 0 else .2).limb(ROBE, (52, 62, 6.4), (51.4, 50, 6)); q.lump(z=4, soft=1, paint=lambda u, v: GOLD if round(u / 2) % 2 else BLUE).limb(BLUE, (45, 48, 1.4), (51.4, 49.4, 1.5), (57.6, 48, 1.4)); q.lump(z=3, soft=3, tex=hair).limb(CREAM_, (51.4, 47, 5), (51, 32, 5.2)).ball(CREAM_, 51, 27, 7.4, 6.8, rz=6); [q.lump(z=9, soft=1).ball(CREAM_, 51 + a, 21.6 + abs(a) * .28, 2.6, 2.8) for a in (-4.8, 0, 4.8)]; q.lump(z=11, gloss=.3).ball(EARS, 51, 28.6, 3.4, 2.7); [q.lump(z=13, gloss=.3).ball(EARS, 51 + a, 23 + abs(a) * .24, 1.2, 1.3) for a in (-4.6, 0, 4.6)]
    lay(im, model(paw_, '22233b'), (1, 19), (2, 2)); lay(im, flat(lambda: [l(p, 'fff8ea', 1) for p in ([(59, 30), (61, 27)], [(58, 25), (59, 21)])]), cast=None); return im


def i64():
    im = ground(lambda x, y: tone(ramp('1a1020 3c2434 64403c 946048 c08c60 e0b484 f4dcb0'), .50 + (noise(x / 15, y / 1.5, 6) - .5) * .5 - (.34 if int(y) % 16 < 1 else 0), int(x), int(y)))
    def hole(): poly([(5, 29), (59, 26), (59, 53), (5, 56)], '140a18'); poly([(7, 31), (57, 28), (57, 51), (7, 54)], '241428')
    lay(im, flat(hole), cast=None)
    def cloth(q):
        red = lambda u, v: SASH if round(v + math.sin(u / 7) * 1.4) % 6 == 0 else None; q.lump(z=0, soft=2, tex=lambda u, v: (noise(u / 6, v / 1.6, 3) - .5) * 1.1, paint=red).slab(ROBE, [(11, 38), (20, 33), (51, 32), (55, 37), (54, 46), (22, 50), (12, 49)], rise=3); q.lump(z=4, soft=2, tex=lambda u, v: (noise(u / 6, v / 1.6, 8) - .5) * 1.0, paint=red).slab(ROBE, [(17, 37), (48, 35), (50, 41), (20, 45)], rise=2.4)
        q.lump(z=8, soft=1, gloss=.3).slab(PAN, [(28, 43), (31, 34), (39, 40)], rise=1.4); q.lump(z=10, soft=1).slab(EARS, [(31, 41), (32, 37), (36, 40)], rise=.8)
    lay(im, model(cloth), cast=(2, 2))
    def plank(q): q.pose(-9, 32, 20); q.lump(z=0, soft=1, tex=lambda u, v: (noise(u / 12, v / 1.3, 9) - .5) * 1.5).slab(WOOD, [(3, 10), (61, 10), (61, 26), (3, 26)], rise=2.4); [q.lump(z=3, gloss=.8).ball(IRON, x, y, 1.3) for x in (7, 57) for y in (13, 23)]; pad(q, 32, 18, .78, ramp('1c0e10 2c1610 3c1e14 4c2a1a 5c3420 6c4028'), 1.4, 0, 0)
    lay(im, model(plank), cast=(2, 4)); star4(im, 50, 35, 4); star4(im, 15, 42, 2); return im
