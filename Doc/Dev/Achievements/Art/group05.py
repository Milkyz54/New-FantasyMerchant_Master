"""Hearts: a wave of the hand, a present, two hearts, three friends, the ring in velvet, the bells, the ring under a red lantern, the house with a heart in it."""
import math
from card import *
from group03 import TILE, house, lawn

G = 5
VELVET, LILAC = ramp('24060f 4a0e20 7c1830 b42c48 dc5c70 fca4a4'), ramp('2c1440 4c2468 7c4498 b070c4 dca8e4 f8e0fc')


def heart(q, x, y, r, cols=PINK, z=0, a=0):
    """A heart as wide as 2 r."""
    c_, s_ = math.cos(math.radians(a)), math.sin(math.radians(a)); R = lambda u, v: (x + (u * c_ - v * s_) * r, y + (u * s_ + v * c_) * r); g = q.lump(z=z, gloss=.9, soft=r * .36)
    for u, v, w, h, t in ((-.44, -.3, .56, .52, -24), (.44, -.3, .56, .52, 24), (0, .04, .6, .58, 0), (0, .4, .38, .42, 0), (0, .68, .17, .3, 0)): g.ball(cols, *R(u, v), w * r, h * r, a=t + a)


def small_hearts(im, *at):
    for x, y, n in at:
        rows = ('.x.x.', 'xXxxx', 'xxxxx', '.xxx.', '..x..') if n else ('x.x', 'xxx', '.x.')
        lay(im, flat(lambda: [b(x + i, y + j, 1, 1, 'ffe4e8' if ch == 'X' else 'ec80a0' if j < 2 else 'c84a78') for j, row in enumerate(rows) for i, ch in enumerate(row) if ch != '.'], '5a1838'), cast=None)
    return im


def i33():
    im = glow(G, 32, 30, .95, .14, 44, 12)
    def f(q):
        q.lump(z=0, soft=1.6, tex=lambda u, v: -.7 if round(u) % 5 == 0 else .2).slab(BLUE, [(22, 48), (43, 48), (47, 62), (18, 62)], rise=4); q.lump(z=5, gloss=.4, soft=1).limb(WHITE, (21, 48, 2.6), (32, 49.6, 2.8), (43.6, 48, 2.6)); q.lump(z=8, gloss=1).ball(GOLD, 41, 54, 1.6)
        h = q.lump(z=8, soft=2.4); h.ball(SKIN, 32, 36, 10, 10.4, rz=7); h.limb(SKIN, (32, 42, 7), (32, 47, 6.4))
        for i, (x, y, a) in enumerate(((23.4, 17, -12), (29.4, 12.4, -4), (35.8, 13, 4), (41.6, 18, 13))): x0 = 25 + i * 4.7; q.lump(z=10 + i * .2, soft=1).limb(SKIN, (x0, 33, 3), ((x0 + x) / 2, (33 + y) / 2, 2.9), (x, y, 2.5))
        q.lump(z=13, soft=1.4).limb(SKIN, (26, 40, 3.8), (19, 35, 3), (14.4, 29, 2.5)); q.lump(z=14, soft=1).ball(SKIN[:3] + [SKIN[3], ROSE[3], SKIN[4]], 34, 39, 4.6, 3.4, rz=1.6)
    lay(im, model(f), cast=(2, 3)); lay(im, flat(lambda: [kit.d.arc((cx - r, cy - r, cx + r, cy + r), s, e, fill=c('fff0e0'), width=1) for cx, cy, r, s, e in ((32, 32, 25, 300, 334), (32, 32, 28, 304, 330), (32, 32, 25, 206, 240))]), cast=None); star4(im, 51, 41, 5); star4(im, 12, 47, 2); return im


def i34():
    im = glow(G, 32, 30, .95, .12, 44, 12)
    def f(q):
        weave = lambda u, v: .55 if (round(u) + round(v)) % 6 == 0 and round(u) % 3 == 0 else 0
        q.lump(z=0, soft=1, gloss=.3, tex=weave).slab(LILAC, [(12, 32), (52, 32), (50, 57), (14, 57)], rise=3); q.lump(z=4, soft=1, gloss=.4, tex=weave).slab(LILAC, [(9, 24), (55, 24), (55, 33), (9, 33)], rise=3)
        for z, y0, y1, w in ((4, 33, 57, 4), (8, 24, 33, 4.4)): q.lump(z=z, gloss=.7, soft=1).slab(CORN, [(32 - w, y0), (32 + w, y0), (32 + w, y1), (32 - w, y1)], rise=1.6)
        for s in (-1, 1): q.lump(z=9, gloss=.7, soft=1).slab(CORN, [(32, 24), (32 + s * 7, 12), (32 + s * 17, 8), (32 + s * 19, 15), (32 + s * 14, 22)], rise=3); q.lump(z=12, soft=1).slab(CORN[:1] + CORN[:4] + [CORN[3]], [(32 + s * 5, 20), (32 + s * 9, 14), (32 + s * 15, 12), (32 + s * 14, 17)], rise=1); q.lump(z=7, gloss=.5, soft=1).slab(CORN, [(32 + s * 2, 23), (32 + s * 12, 28), (32 + s * 15, 35), (32 + s * 9, 33)], rise=1.6)
        q.lump(z=16, gloss=.9).ball(CORN, 32, 21.6, 4.4, 4.2)
    lay(im, model(f), cast=(2, 3)); small_hearts(im, (8, 12, 1), (51, 16, 0), (52, 46, 0)); star4(im, 47, 9, 4); return im


def i35():
    im = glow(G, 32, 32, .98, .12, 44, 16, .03)
    lay(im, model(lambda q: (heart(q, 41, 25, 15, ramp('3c1454 6c2c84 a050b4 d484d4 f4bce8 fff0fc'), 0, 14), heart(q, 25, 36, 18.4, SCARLET, 12, -10))), cast=(2, 3)); shine(im, 17, 27, 6, 'ffffff', .7); shine(im, 35, 18, 4, 'ffffff', .6); star4(im, 51, 12, 4); star4(im, 12, 14, 3); small_hearts(im, (50, 48, 1), (9, 52, 0)); return im


def i36():
    im = ground(lambda x, y: tone(ramp('6a3c78 a45c8c d8869c f4b4a8 fcdcb8 fff4d0 fffbe8'), .20 + y / 62, int(x), int(y)))
    lay(im, flat(lambda: (house(13, 46, 19, 16, TILE, 11, seed=3, door=False), house(51, 46, 19, 18, ramp('121c38 20366a 34589c 5486c8 8cb8e4 cce8f8'), 12, seed=5, door=False), lawn(44))), cast=None)
    for who, x, y in (('npc_niko-0', -5, 8), ('npc_rawin-0', 34, 7), ('npc_puri-0', 14, 24)): lay(im, line_round(game('World', who)), (x, y))
    small_hearts(im, (28, 13, 1), (24, 7, 0)); return im


def i37():
    im = glow(G, 32, 24, .98, .10, 42, 14)
    def box(q):
        q.lump(z=0, soft=2, tex=lambda u, v: (noise(u / 1.5, v / 1.5, 2) - .5) * .7).slab(VELVET, [(12, 30), (13, 14), (19, 8), (45, 8), (51, 14), (52, 30)], rise=5); q.lump(z=6, soft=2).slab(ramp('6a5478 a890b4 d8c8dc f4ecf4 ffffff ffffff'), [(17, 29), (18, 17), (22, 13), (42, 13), (46, 17), (47, 29)], rise=2)
        q.lump(z=10, soft=1, tex=lambda u, v: (noise(u / 1.5, v / 1.5, 5) - .5) * .7).slab(VELVET, [(9, 40), (55, 40), (52, 57), (12, 57)], rise=4); q.lump(z=12, gloss=.6, soft=2, tex=lambda u, v: -.5 if round(u) % 7 == 0 else 0).slab(VELVET[1:] + [VELVET[5]], [(10, 31), (54, 31), (56, 41), (8, 41)], rise=3); q.lump(z=15, gloss=.9).limb(GOLD, (9, 41.4, 1.3), (55, 41.4, 1.3)); q.lump(z=17, gloss=1).slab(GOLD, [(28, 41), (36, 41), (36, 46), (32, 49), (28, 46)], rise=1.8)
    lay(im, model(box), cast=(2, 3))
    def ring(q): q.lump(z=0, gloss=1, soft=1).limb(GOLD, *[(32 + math.cos(t * math.tau / 20) * 9, 29 + math.sin(t * math.tau / 20) * 8.4, 1.9) for t in range(21)]); q.lump(z=4, gloss=.9).slab(GOLD, [(28, 22), (36, 22), (34, 25), (30, 25)], rise=1.4); q.lump(z=6, gloss=1.6, soft=.6).slab(AQUA, [(26, 16), (29, 12.4), (35, 12.4), (38, 16), (32, 23)], rise=2.6)
    lay(im, model(ring), cast=(1, 2)); lay(im, model(lambda q: q.lump(z=0, gloss=.6, soft=2).slab(VELVET[1:] + [VELVET[5]], [(20, 33), (44, 33), (46, 40), (18, 40)], rise=3), None), cast=None); star4(im, 36, 13, 7); star4(im, 15, 19, 2); return im


def bell(q, x, y, s, a, z):
    q.pose(a, x, y - 14 * s); m = q.lump(z=z, gloss=.9, soft=2); m.slab(GOLD, [(x - 4 * s, y - 13 * s), (x + 4 * s, y - 13 * s), (x + 7.4 * s, y - 7 * s), (x + 9 * s, y + 3 * s), (x + 13 * s, y + 8 * s), (x - 13 * s, y + 8 * s), (x - 9 * s, y + 3 * s), (x - 7.4 * s, y - 7 * s)], rise=7 * s)
    q.lump(z=z - 2, gloss=.7).ball(GOLD[:5] + [GOLD[4]], x, y + 10 * s, 3.4 * s); q.lump(z=z + 3, gloss=.9).limb(GOLD, (x - 12.6 * s, y + 7.4 * s, 1.5 * s), (x, y + 8.6 * s, 1.7 * s), (x + 12.6 * s, y + 7.4 * s, 1.5 * s)); q.lump(z=z + 2, gloss=.5).limb(GOLD[:5] + [GOLD[4]], (x - 8 * s, y - 2 * s, .8), (x, y - .8 * s, .9), (x + 8 * s, y - 2 * s, .8)); q.pose(0, 0, 0)


def i38():
    im = glow(G, 32, 30, .98, .12, 44, 14)
    lay(im, model(lambda q: (bell(q, 23, 36, 1.16, 17, 0), bell(q, 41, 36, 1.16, -17, 10))), cast=(2, 3))
    def bow(q):
        W = ramp('8c6c94 c0a4c4 e8d8ec fbf4fc ffffff ffffff')
        for s in (-1, 1): q.lump(z=2, gloss=.4, soft=1).slab(W, [(32, 17), (32 + s * 8, 9), (32 + s * 18, 7), (32 + s * 19, 15), (32 + s * 12, 21)], rise=3); q.lump(z=5, soft=1).slab(W[:1] + W[:4] + [W[3]], [(32 + s * 6, 16), (32 + s * 11, 11.6), (32 + s * 15, 11), (32 + s * 13, 16)], rise=1); q.lump(z=0, soft=1).limb(W, (32 + s * 2, 19, 2.6), (32 + s * 6, 27, 2.3), (32 + s * 4, 36, 1.9))
        q.lump(z=8, gloss=.5).ball(W, 32, 17, 4.6, 4.2); q.lump(z=12, gloss=.9).ball(PINK, 32, 17, 2.6)
    lay(im, model(bow), cast=(1, 2)); small_hearts(im, (7, 19, 1), (53, 22, 0), (30, 52, 1)); star4(im, 16, 29, 4); star4(im, 51, 44, 3); return im


def i39():
    import hollow
    im = ground(lambda x, y: tone(ramp('160a2c 2c1448 501e5c 842e68 bc4c68 ec8c78 fcd4a0'), .78 - math.hypot(x - 32, y - 24) / 60, int(x), int(y)))
    def boughs(): l([(64, 4), (50, 9), (40, 7)], hollow.DARKWOOD[1], 3); l([(64, 3), (50, 8), (40, 6)], hollow.DARKWOOD[3], 1); l([(0, 8), (10, 11), (20, 8)], hollow.DARKWOOD[1], 2); [hollow.blossom(x, y, r) for x, y, r in ((52, 10, 5), (43, 7, 4), (58, 17, 4), (10, 11, 4.4), (18, 8, 3.6), (7, 19, 3.4))]
    lay(im, flat(boughs), cast=(1, 1))
    lay(im, flat(lambda: hollow.lantern(32, 4, 11, string=3)), cast=(2, 2)); shine(im, 32, 22, 30, 'ffb870', .42)
    def ring(q):
        q.lump(z=0, gloss=1, soft=1).limb(GOLD, *[(32 + math.cos(t * math.tau / 22) * 10.4, 48 + math.sin(t * math.tau / 22) * 8.6, 2.2) for t in range(23)]); q.lump(z=5, gloss=1.5, soft=1).slab(TEAL, [(26, 35), (29, 32), (35, 32), (38, 35), (38, 39), (35, 42), (29, 42), (26, 39)], rise=3); q.lump(z=4, gloss=.9).limb(GOLD, (26, 37, 1.2), (28, 42, 1.3), (36, 42, 1.3), (38, 37, 1.2))
    lay(im, model(ring), cast=(2, 3)); star4(im, 29, 34, 5); [hollow_petal(im, x, y) for x, y in ((14, 33), (49, 44), (52, 30), (11, 50), (19, 57))]; return im


def hollow_petal(im, x, y): lay(im, flat(lambda: (b(x, y, 3, 1, 'f6b0c4'), b(x + 1, y + 1, 2, 1, 'dc7c9c'), b(x, y, 1, 1, 'ffe4ea'))), cast=(1, 1))


def i40():
    im = ground(lambda x, y: tone(ramp('1c1440 38245c 64407c a0607c e09078 fcc48c fff0c0'), .08 + y / 70, int(x), int(y))); stars(im, 9, 4, (6, 6, 58, 22)); lay(im, flat(lambda: lawn(53)), cast=None)
    def home():
        put_window = house(32, 58, 37, 25, TILE, 18, over=5, chimney=12, door=False, seed=9); X = 32
        b(X - 9, 36, 18, 16, WOOD[1]); b(X - 8, 37, 16, 14, 'f8943c'); b(X - 7, 38, 14, 12, 'fcd060'); b(X - 5, 39, 10, 9, 'fff0a4'); b(X - 10, 52, 20, 2, WOOD[4]); b(X - 10, 53, 20, 1, WOOD[1])
    lay(im, flat(home), cast=(2, 2)); lay(im, model(lambda q: heart(q, 32, 44, 6.2, SCARLET), '8c1c28'), cast=None); shine(im, 32, 44, 17, 'fff0b0', .32)
    def flowers(): [(b(x, 55, 1, 3, LEAFY[2]), b(x - 1, 54, 3, 1, col), b(x, 53, 1, 3, col), b(x, 54, 1, 1, 'fff6b8')) for x, col in ((16, 'f09cb0'), (19, 'fcfcff'), (22, 'f09cb0'), (42, 'fcfcff'), (45, 'f09cb0'), (48, 'fcfcff'))]
    lay(im, flat(flowers), cast=None)
    for i, (x, y, n) in enumerate(((47, 12, 0), (50, 6, 1))): small_hearts(im, (x, y, n))
    return im
