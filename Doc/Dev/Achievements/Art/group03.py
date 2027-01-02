"""The town: hammer and brick, three roofs, a roof with a star, two happy people, a tree under glass, dawn, the blueprint, and Ah Pae at the wrong house."""
import math
from card import *

G = 3
TILE, SLATE, THATCH = ramp('3a0e10 6e1c18 a43624 d4583a f08c5c ffc490'), ramp('121c38 20366a 34589c 5486c8 8cb8e4 cce8f8'), ramp('3a2410 6a4418 a06c24 cc9a3c ecc86c fff0b0')
PLASTER, BRICK = ramp('6a5048 a08470 ccb090 ecd8b4 faeed0 fffbec'), ramp('3c1410 6c241a a0402a c8623e e48c60 f8bc94')
GLASS, NIGHT_ = ramp('5c3010 a05c18 e09c34 fccc60 ffe89c fffbd8'), ramp('0c1030 1a2250 303c7c 5060a8 8090cc c0ccec')


def house(x, y, w, h, roof, tall, wall=PLASTER, lit=True, over=3, door=True, chimney=0, seed=1):
    """A house from the front: x is its middle, y its foot; the gable roof has rows of tiles and the light on its left half."""
    x0, x1, top = round(x - w / 2), round(x + w / 2), y - h
    if chimney: X = round(x + chimney); b(X - 2, top - tall + 1, 5, tall, BRICK[2]); b(X - 2, top - tall + 1, 2, tall, BRICK[3]); b(X - 3, top - tall, 7, 2, BRICK[4]); b(X - 3, top - tall + 2, 7, 1, BRICK[0])
    for yy in range(top, y):
        for xx in range(x0, x1): k = 3.9 - 1.3 * (xx - x0) / max(1, w) + (noise(xx / 2, yy / 2, seed) - .5) * .8 - (1.6 if yy < top + 2 else 0); kit.im.putpixel((xx, yy), rgb(wall[max(0, min(5, round(k)))]))
    b(x0, top, 1, h, WOOD[2]); b(x1 - 1, top, 1, h, WOOD[1]); b(x0, y - 2, w, 2, STONE[3]); b(x0, y - 1, w, 1, STONE[2])
    for j in range(tall):                                                     # row by row, every second one set off by half a tile
        half = (w / 2 + over) * (j + 1) / tall; a, e = round(x - half), round(x + half); yy = top - tall + j + 1
        for xx in range(a, e): left = xx < x; k = (3.6 if left else 2.1) + (.9 if j < 2 else 0) - (1.3 if j % 4 == 3 else 0) - (.9 if (xx + (j // 4 % 2) * 2) % 4 == 0 and j % 4 != 0 else 0) + (.5 if left and xx - a < 2 else 0); kit.im.putpixel((xx, yy), rgb(roof[max(0, min(5, round(k)))]))
    b(round(x - w / 2 - over), top + 1, w + over * 2, 1, roof[0])
    def window(X, Y, a=5, e=6): b(X - 1, Y - 1, a + 2, e + 2, WOOD[1]); [b(X, Y + j, a, 1, (GLASS if lit else NIGHT_)[4 - j * 3 // e]) for j in range(e)]; b(X + a // 2, Y, 1, e, WOOD[2]); b(X, Y + e // 2, a, 1, WOOD[2]); b(X - 1, Y + e + 1, a + 2, 1, WOOD[4])
    if door: X = round(x - 3); b(X - 1, y - 10, 8, 10, WOOD[0]); b(X, y - 9, 6, 9, WOOD[2]); b(X, y - 9, 2, 9, WOOD[3]); b(X + 3, y - 9, 1, 9, WOOD[1]); b(X + 4, y - 5, 1, 2, GOLD[4])
    if w > 20: window(x0 + 3, top + 5); window(x1 - 8, top + 5)
    return window


def lawn(y, seed=2, cols=LEAFY):
    r = random.Random(seed); b(0, y, 64, 64 - y, cols[2]); [b(x, y - 1 + int(noise(x / 2, 1, seed) * 3), 1, 4, cols[3 if x % 3 else 4]) for x in range(64)]; [b(r.randint(4, 58), r.randint(y + 2, 60), 1, 2, cols[r.choice((1, 3, 3, 4))]) for _ in range((62 - y) * 4)]


def i17():
    im = glow(G, 34, 24, .95, .10, 44, 12)
    def brick(q):
        rough = lambda u, v: (noise(u / 1.8, v / 1.8, 3) - .5) * 1.5
        for x0, y0, x1, y1, z in ((4, 48, 27, 58, 0), (29, 48, 60, 58, 0), (11, 36, 49, 46.4, 4)): q.lump(z=z, soft=1, tex=rough).slab(BRICK, [(x0, y0), (x1, y0), (x1, y1), (x0, y1)], rise=2.2); q.lump(z=z + 1, soft=.5, tex=rough).slab(BRICK[1:] + [BRICK[5]], [(x0, y0), (x0 + 2, y0 - 3.4), (x1 + 2, y0 - 3.4), (x1, y0)], rise=.8)
        q.lump(z=-2, soft=1).slab(PLASTER, [(3, 46), (61, 46), (61, 60), (3, 60)], rise=1)
    lay(im, model(brick), cast=(2, 2))
    def tool(q):
        q.lump(z=6, soft=1, tex=lambda u, v: (noise((u + v) / 1.6, (u - v) / 9, 4) - .5) * 1.4).limb(WOOD, (57, 46, 2.8), (40, 27, 2.5), (28, 14, 2.3)); q.lump(z=9, gloss=.7).limb(SCARLET, (57, 46, 3.2), (49, 37, 2.9))
        q.pose(-42, 27, 17); q.lump(z=12, gloss=.8, soft=1).slab(IRON[:1] + SILVER[:5], [(17, 9), (37, 9), (38, 12), (38, 23), (37, 26), (17, 26), (16, 23), (16, 12)], rise=4); [q.lump(z=16, gloss=.9).limb(GOLD, (x, 9.6, 1.3), (x, 25.4, 1.3)) for x in (20, 34)]
    lay(im, model(tool), (0, 2), (2, 3))
    def sparks(): [l([(13 + math.cos(a) * 3, 36 + math.sin(a) * 3), (13 + math.cos(a) * n, 36 + math.sin(a) * n)], col, 1) for a, n, col in ((-2.8, 8, 'fff6cc'), (-2.2, 8, 'f8cc60'), (2.9, 7, 'f8cc60'))]
    lay(im, flat(sparks), cast=None); star4(im, 46, 12, 4); return im


def i18():
    im = sky(ramp('1c3468 2c5490 447cb4 6ca8cc a4d0dc dcecd8 fff4cc'), .18, 1, 52); im = shine(im, 47, 14, 15, 'fffbe0', .9)
    def town(): [o(x, y, r, r * .5, 'f8f8f0') for x, y, r in ((12, 13, 7), (18, 11, 5), (52, 27, 6))]; lawn(51); house(14, 54, 17, 15, SLATE, 13, chimney=5, seed=3); house(50, 54, 17, 20, THATCH, 12, seed=5); house(32, 57, 21, 27, TILE, 17, chimney=7, seed=7)
    lay(im, flat(town), cast=None); return im


def i19():
    im = glow(G, 32, 20, 1.0, .12, 46, 14, .05, .13)
    lay(im, flat(lambda: (lawn(54), house(32, 58, 34, 20, TILE, 17, over=5, chimney=12)), None), cast=(2, 2))
    def star(q): pts = [(32 + math.sin(i * math.pi / 5) * (13 if i % 2 == 0 else 5.8), 18 - math.cos(i * math.pi / 5) * (13 if i % 2 == 0 else 5.8)) for i in range(10)]; q.lump(gloss=1, soft=2).slab(GOLD, pts, rise=4)
    lay(im, model(star), cast=(2, 3)); shine(im, 29, 15, 6, 'ffffff', .6); star4(im, 50, 14, 3); star4(im, 13, 24, 3); return im


def i20():
    im = ground(lambda x, y: tone(ramp('2c5c9c 4484bc 6cb0d4 9cd4e0 d0ecdc fcf4c8 fffbe4'), 1.05 - math.hypot(x - 32, y - 13) / 62 + (.05 if (math.atan2(y - 13, x - 32) / math.tau * 16) % 1 < .5 else -.05), int(x), int(y)))
    def sun(q): [q.lump(z=0, soft=1).slab(CORN, [(32 + math.cos(a) * 8.6 - math.sin(a) * 2.2, 14 + math.sin(a) * 8.6 + math.cos(a) * 2.2), (32 + math.cos(a) * 14, 14 + math.sin(a) * 14), (32 + math.cos(a) * 8.6 + math.sin(a) * 2.2, 14 + math.sin(a) * 8.6 - math.cos(a) * 2.2)], rise=1.4) for a in (i * math.tau / 12 for i in range(12))]; q.lump(z=3, gloss=.8, soft=2).ball(CORN, 32, 14, 8.4)
    lay(im, model(sun, 'a05c18'), cast=None); lay(im, flat(lambda: lawn(50)), cast=None)
    lay(im, line_round(game('World', 'npc_ayumi-0')), (1, 17)); lay(im, line_round(game('World', 'npc_rawin-0')), (29, 17)); lay(im, flat(lambda: [b(x, 54 + (x % 3), 1, 12, LEAFY[3 if x % 2 else 4]) for x in range(4, 60)]), cast=None)
    lay(im, model(lambda q: q.lump(gloss=.8, soft=2).ball(PINK, 29.6, 29, 3, 2.8, a=-24).ball(PINK, 34.4, 29, 3, 2.8, a=24).ball(PINK, 32, 31.6, 3, 3).ball(PINK, 32, 34, 1, 1.6)), cast=(1, 1)); return im


def i21():
    im = glow(G, 32, 28, .9, .10, 44, 12)
    def stand(q): q.lump(z=0, gloss=.5, soft=1, tex=lambda u, v: (noise(u / 8, v / 1.3, 2) - .5) * 1.1).slab(WOOD, [(15, 52), (49, 52), (53, 59), (11, 59)], rise=3); q.lump(z=4, gloss=.9).limb(GOLD, (15, 52, 1.6), (32, 53.6, 1.8), (49, 52, 1.6))
    lay(im, model(stand), cast=(2, 2))
    lay(im, flat(lambda: (o(32, 31, 22, 22, 'dcfaf8'), o(32, 31, 21, 21, '5cc0dc'), [b(32 - math.sqrt(max(0, 441 - (yy - 31) ** 2)), yy, 2 * math.sqrt(max(0, 441 - (yy - 31) ** 2)), 1, ('3c9ccc', '5cb8dc', '84d0e4', 'b0e4ec', 'd4f2f0')[min(4, (yy - 10) // 8)]) for yy in range(11, 45)]), INK), cast=(2, 3))
    def tree(q):
        q.lump(z=0, soft=2, tex=lambda u, v: (noise(u / 2, v / 1.4, 3) - .5)).ball(LEAFY, 32, 49, 15, 6.6, rz=5); q.lump(z=5, soft=1, tex=lambda u, v: (noise(u / 1.3, v / 6, 3) - .5) * 1.4).limb(WOOD, (32, 47, 3.3), (31.6, 36, 2.5), (32, 30, 2)).limb(WOOD, (32, 38, 1.7), (38, 32, 1.2)).limb(WOOD, (31.6, 39, 1.5), (26, 33, 1.1))
        m = q.lump(z=7, soft=1.6, tex=lambda u, v: (noise(u / 2, v / 1.7, 7) - .5) * 2.0); [m.ball(LEAFY, x, y, r, r * .86) for x, y, r in ((32, 21, 9), (24, 27, 8), (40, 27, 8), (32, 29, 9))]
        for x, y in ((26, 24), (37, 20), (41, 29), (31, 30), (22, 30)): q.lump(z=18, gloss=.9).ball(PINK, x, y, 1.9)
    lay(im, model(tree), cast=None)
    p = im.load()
    for y in range(9, 54):
        for x in range(9, 56):
            d = math.hypot(x - 32, y - 31)
            if d <= 21.6: k = (.62 if 18.4 < d < 20.4 and -2.9 < math.atan2(y - 31, x - 32) < -1.9 else .34 if 17 < d < 20.6 and .3 < math.atan2(y - 31, x - 32) < 1.0 else .16 if d > 20 else 0); v = p[x, y]; p[x, y] = tuple(round(v[i] + (255 - v[i]) * k) for i in range(3)) + (255,)
    star4(im, 21, 18, 3); return im


def i22():
    im = ground(lambda x, y: tone(ramp('2c1c50 5c2c68 9c406c d8645c f89458 fcc870 fff4bc'), .04 + .98 * min(1, max(0, 1.10 - math.hypot((x - 32) * .8, y - 41) / 44)) + (.05 if (math.atan2(y - 41, x - 32) / math.tau * 22) % 1 < .5 else -.05) * (y < 41), int(x), int(y)))
    lay(im, flat(lambda: (o(32, 41, 15, 15, 'f8943c'), o(32, 41, 14, 14, 'fcd060'), o(32, 41, 12, 12, 'fff0a4'), o(32, 40, 8, 8, 'fffbe0'))), cast=None)
    def hills(): [b(x, 40 + 3 * math.sin(x * .13 + 1), 1, 30, '5c2c68') for x in range(64)]; [b(x, 45 + 3 * math.sin(x * .1 + 3), 1, 30, '3c2a5c') for x in range(64)]; lawn(53, 4, ramp('0c2030 16384a 245a54 3c8458 74b05c c4d878'))
    lay(im, flat(hills), cast=None); lay(im, flat(lambda: house(32, 57, 23, 16, TILE, 13, chimney=8, seed=2), None), cast=(2, 2))
    def patched():                                                            # the house has been mended: a new plank, new tiles
        b(23, 33, 6, 3, THATCH[4]); b(23, 33, 6, 1, THATCH[5]); b(24, 36, 6, 2, THATCH[3]); [o(x, y, r, r, col) for x, y, r, col in ((42, 23, 2, 'f4e4dc'), (45, 19, 2.6, 'fcf0e4'), (49, 14, 3, 'fff8ec'))]
    lay(im, flat(patched), cast=None); lay(im, flat(lambda: [l([(x - 2, y - 1), (x, y), (x + 2, y - 1)], '2c1c50', 1) for x, y in ((12, 17), (18, 12), (52, 28))]), cast=None); return im


def i23():
    im = ground(lambda x, y: tone(WOOD, .42 + (noise(x / 16, y / 1.5, 4) - .5) * .5 - (.25 if int(y) % 15 == 0 else 0), int(x), int(y)))
    def plan(q):
        q.pose(-6, 32, 32); q.lump(soft=1).slab(BLUE[:1] + BLUE[:4] + [BLUE[3]], [(6, 11), (57, 11), (57, 54), (6, 54)], rise=1.2); q.lump(z=3, gloss=.3).limb(BLUE[1:] + ['ffffff'], (5, 54, 2.6), (57, 54, 2.6)).limb(BLUE[1:] + ['ffffff'], (57, 11, 2.4), (57, 53, 2.2))
        for x in range(12, 56, 6): q.line([(x, 13), (x, 51)], '3460ac')
        for y in range(17, 52, 6): q.line([(8, y), (55, y)], '3460ac')
        w = 'e8f6ff'; q.line([(13, 46), (13, 31), (22, 21), (31, 31), (31, 46), (13, 46)], w); q.line([(13, 31), (31, 31)], w); q.line([(19, 46), (19, 38), (25, 38), (25, 46)], w); q.line([(36, 46), (36, 24), (50, 24), (50, 46), (36, 46)], w); [q.line([(x, y), (x + 4, y), (x + 4, y + 4), (x, y + 4), (x, y)], w) for x in (38, 44) for y in (28, 36)]; q.line([(36, 24), (43, 17), (50, 24)], w)
    lay(im, model(plan), cast=(2, 3))
    def compasses(q): q.pose(0, 0, 0); q.lump(z=3, gloss=1).limb(SILVER, (46, 15, 1.9), (36, 45, 1.3), (34.6, 50, .6)); q.lump(z=5, gloss=1).limb(SILVER, (46, 15, 1.9), (55, 43, 1.3), (56, 48, .7)); q.lump(z=9, gloss=1).ball(GOLD, 46, 15, 4); q.lump(z=7, gloss=1).limb(GOLD, (46, 10, 1.5), (46, 6.6, 1.5)); q.lump(z=7, gloss=.9).limb(GOLD, (41, 33, 1.1), (51.4, 33, 1.1)); q.lump(z=8).limb(SCARLET, (55, 43, 1.8), (56, 48, 1))
    lay(im, model(compasses), cast=(3, 3)); star4(im, 50, 11, 4); return im


def i24():
    import lender
    im = glow(G, 42, 20, .95, .10, 48, 14, .03, .12, ramp('2a0c1c 4e1626 862c2c c05034 e88c48 f8c470 fff0b8'))
    def wrong():                                                              # a neighbour's house, and a hole where its roof was
        house(53, 59, 19, 15, SLATE, 12, lit=False, door=False, over=2, seed=3); poly([(48, 34), (52, 41), (56, 39), (58, 44), (63, 40), (63, 30), (48, 30)], '2a0c1c'); [l(p, '3a1a1c', 1) for p in ([(52, 41), (50, 46), (53, 50), (51, 56)], [(53, 50), (57, 52)])]; [b(x, y, 2, 2, BRICK[n]) for x, y, n in ((59, 56, 3), (46, 57, 4), (56, 57, 2))]
    lay(im, flat(wrong), cast=(2, 2))
    lay(im, lender.shocked(.46), (-20, -5)); lay(im, lender.hammer(size=.66, lean=-58), (1, -32), (2, 3))
    def wind(): [l(p, 'fffbe0', 1) for p in ([(36, 7), (34, 10), (34, 13)], [(60, 20), (60, 24), (58, 27)], [(40, 5), (38, 7)])]; [(o(x, y, 1.5, 1.9, '8cdcf0'), b(round(x) - 1, round(y) - 1, 1, 1, 'ffffff'), b(round(x), round(y) - 3, 1, 1, '8cdcf0')) for x, y in ((8, 15), (13, 10), (7, 24))]
    lay(im, flat(wind, INK), cast=None); return im
