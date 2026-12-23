"""What stands on the hills round the home, the forest and the lake: a windmill with its field, an orchard, a camp, an old shrine,
a lookout, bathing huts, and the small falls where a brook drops over a terrace wall."""
from kit import *
from tudor import *
from leaves import LEAF, BARK, canopy, trunk, sprigs, boulder
from wilds import bloom, still
import kit

put = lambda x, y, col: kit.im.putpixel((round(x), round(y)), rgb(col) if isinstance(col, str) else col) if 0 <= round(x) < kit.im.width and 0 <= round(y) < kit.im.height else None


def drape(x, y, col, f):
    """One point of a round roof in its own light; closes the gap the curve leaves above it."""
    col = tuple(min(255, round(v * f)) for v in col[:3]) + (255,); x, y = round(x), round(y)
    if 0 <= x < kit.im.width and 0 < y < kit.im.height:
        kit.im.putpixel((x, y), col)
        if y > 1 and not kit.im.getpixel((x, y - 1))[3] and kit.im.getpixel((x, y - 2))[3]: kit.im.putpixel((x, y - 1), col)


def mill():
    """A tower mill: a tapering plastered tower on a stone foot under a shingled cap. The sails are pictures of their own."""
    W, H = 100, 152; begin(W, H); g = H - 6; m = 50; top = 40; random.seed(31); shade(m, g, 40, 5)
    skin, stone_ = plaster(PLASTER['white'], 120, g - top, 0, 9), rubble(ROCK, 120, 40, 0, 6, 9)
    for y in range(top, g):
        t = (y - top) / (g - top); w = 19 + 15 * t ** 1.15 + (2 if y > g - 30 else 0)
        for i in range(-round(w), round(w) + 1):
            a = max(-1, min(1, i / w)); u = (math.asin(max(-1, min(1, a))) / math.pi + .5) * 110; low = y > g - 30 - 2 * math.sin(i * .5)
            col = stone_(u, y - (g - 34)) if low else skin(u, y - top)
            if not col: continue
            f = 1.10 - .52 * ((a + 1) / 2) ** 1.6 - (.30 if y < top + 6 else 0) - (.12 if abs(y - (g - 31)) < 2 else 0); drape(m + i, y, col, f)
    for y, w in ((g - 62, 27), (g - 92, 22)):                                          # hoops of oak round the tower
        for i in range(-w, w + 1): e = round(2.5 * (1 - (i / w) ** 2)); b(m + i, y + e, 1, 3, OAK[1 if i > w * .5 else 2]); b(m + i, y + e, 1, 1, OAK[3 if i > 0 else 4])
    door(m, g - 1, 17, 27, '7a3a24'); window(m - 5, g - 58, 10, 13, True, blooms=True, arch=True); window(m - 4, g - 86, 8, 11, True, arch=True, sill=False)
    ivy(m - 27, g - 8, 44, 9); bush(m + 28, g - 1, 6, ['ffffff', 'ffb4c4']); sack(m - 19, g - 1); sack(m + 18, g, 'd8b87c')
    cover = shingles(SHINGLE['rust'], 60, 34, 0, 4, 5)                                 # the cap
    for j in range(36):
        k = 25 * math.sqrt(max(0, 1 - (1 - j / 35) ** 2)) + 1.5
        for i in range(-round(k), round(k) + 1):
            y = top - 33 + j + round(3 * (1 - (i / k) ** 2) * j / 35); f = 1.12 - .46 * (i / k * .5 + .5); col = cover((i / k * .5 + .5) * 60, min(33, j)) or rgb(SHINGLE['rust'][1]); drape(m + i, y, col, f)
    for i in range(-26, 27): e = round(3 * (1 - (i / 26) ** 2)); b(m + i, top + 2 + e, 1, 3, OAK[1 if i > 8 else 2]); b(m + i, top + 2 + e, 1, 1, OAK[4])
    b(m - 1, top - 40, 2, 8, OAK[4]); o(m, top - 41, 2, 2, 'f0c860'); keep('windmill', m, g)
    for f in range(4):
        begin(116, 116); c0 = 58; random.seed(4)
        for arm in range(4):
            t = math.radians(f * 22.5 + arm * 90 + 8); ux, uy = math.cos(t), math.sin(t); vx, vy = -uy, ux; at = lambda a, e: (c0 + ux * a + vx * e, c0 + uy * a + vy * e)
            lit = .5 - .5 * (ux * .55 + uy * .84); cloth = mix('d2bf9c', 'fff6e2', lit); poly([at(13, 1), at(54, 1), at(54, 15), at(13, 11)], OAK[1]); poly([at(15, 2), at(52, 2), at(52, 13), at(15, 9.5)], cloth)
            for a in range(20, 53, 6): l([at(a, 1), at(a, 10 + (a - 13) / 41 * 4)], dark(cloth, .3))
            l([at(14, 6), at(53, 8)], dark(cloth, .25)); l([at(14, 11), at(54, 15)], OAK[3]); l([at(54, 0), at(54, 15)], OAK[3]); l([at(4, 0), at(57, 0)], OAK[0], 4); l([at(4, 0), at(56, 0)], OAK[3 if lit > .5 else 2], 2)
        o(c0, c0, 6, 6, OAK[0]); o(c0, c0, 5, 5, OAK[3]); o(c0 - 1, c0 - 1, 2.4, 2.4, OAK[5]); keep(f'sails-{f}', c0, c0)


def orchard():
    for name, cols, fruit in (('apple', 'green', ('d8322c', 'ff7a5a')), ('orange', 'deep', ('f08a24', 'ffc060'))):
        random.seed(12); begin(76, 86); g = 81; trunk(38, g, 32, 8); shade(38, g, 22, 4); circles = [(38, 22, 17), (22, 31, 14), (54, 31, 14), (38, 40, 16), (14, 40, 9), (62, 40, 9)]; canopy(circles, LEAF[cols])
        for x, y in ((18, 30), (30, 18), (45, 15), (57, 28), (27, 37), (41, 31), (52, 41), (36, 47), (16, 41), (63, 39), (47, 23), (24, 47)): b(x - 2, y - 2, 5, 5, dark(fruit[0], .5)); o(x, y, 2, 2, fruit[0]); b(x - 1, y - 1, 2, 1, fruit[1]); b(x, y - 3, 1, 1, BARK[2])
        for x in (26, 47): o(x, g - 1, 2, 2, dark(fruit[0], .3)); b(x - 1, g - 2, 2, 1, fruit[0])
        keep(name + 'tree', 38, g)


def fields():
    random.seed(8); begin(62, 50); g = 46                                              # sunflowers, tall and close
    for x in range(5, 60, 5): b(x + R(-1, 1), g - R(8, 20), 1, 20, '2f5a2c')
    for row, y in ((0, g - 5), (1, g)):
        for i in range(6):
            x = 7 + i * 9 + row * 4 + R(-1, 1); h = R(25, 33) - row * 3; b(x, y - h, 2, h, '3c6a30'); b(x, y - h, 1, h, '5f913b')
            for s, e in ((-1, .35), (1, .55)): poly([(x, y - h * e), (x + s * 7, y - h * e - 4), (x + s * 5, y - h * e + 2)], '447a35'); l([(x, y - h * e), (x + s * 6, y - h * e - 3)], '7ca844')
            for k in range(10): t = k / 10 * math.tau; o(x + 5 * math.cos(t), y - h - 3 + 4.6 * math.sin(t), 1.8, 1.8, 'd8921c' if math.sin(t) > .2 else 'ffcf3c')
            o(x, y - h - 3, 3.4, 3.2, '4a2414'); o(x - .6, y - h - 3.6, 2, 1.8, '7c4a20'); b(x - 4, y - h - 7, 2, 1, 'fff0a0')
    keep('sunflowers', 31, g)
    for n in range(2):                                                                 # wheat, ripe
        random.seed(20 + n); begin(62, 34); g = 31
        for y in (g - 8, g - 4, g):
            for x in range(2, 60, 2):
                a = x + R(-1, 1); h = R(14, 20); lean = R(-1, 3); co = pick(['a87a32', 'c8963c', 'dcae50']); l([(a, y), (a + lean, y - h)], dark(co, .25 if y < g else .1)); b(a + lean - 1, y - h - 4, 2, 5, pick(['e0b04c', 'f0c860', 'd09838'])); b(a + lean - 1, y - h - 4, 1, 3, 'ffe69c')
                if R(0, 26) == 0 and y == g: b(a - 1, y - 9, 3, 3, 'e2503c'); b(a, y - 9, 1, 1, 'ff9a7a')
        keep(f'wheat{n}', 31, g)
    random.seed(3); begin(34, 38); g = 34; shade(17, g, 14, 3)                         # a straw hive on its stool
    b(4, g - 10, 26, 4, OAK[0]); b(5, g - 10, 24, 2, OAK[4]); [b(x, g - 7, 3, 7, OAK[2]) for x in (7, 24)]
    for r in range(6): w = (11, 11.5, 11, 9.5, 7, 4)[r]; y = g - 13 - r * 3.4; o(17, y, w + 1, 3, STRAW[0]); o(17, y, w, 2.4, STRAW[2]); o(15, y - .8, w * .7, 1.2, STRAW[4])
    o(17, g - 13, 2.6, 2.4, '2a1410')
    for x, y in ((6, 8), (28, 12), (25, 3)): b(x, y, 3, 2, 'ffc93c'); b(x + 1, y, 1, 2, ink); b(x, y - 1, 2, 1, 'eaf6ff')
    keep('hive', 17, g)
    begin(50, 62); g = 57; shade(25, g, 12, 3); b(23, 20, 4, g - 20, OAK[0]); b(24, 20, 2, g - 21, OAK[4]); b(5, 27, 40, 3, OAK[1]); b(5, 27, 40, 1, OAK[4])         # scarecrow
    poly([(14, 25), (36, 25), (34, 44), (16, 44)], '7a2a2a'); poly([(15, 26), (25, 26), (24, 43), (17, 43)], 'b0483c'); [b(x, 30, 1, 12, 'd8a24a') for x in (18, 23, 29, 33)]; [b(15, y, 20, 1, '5a1c22') for y in (31, 37)]
    for x, s in ((6, -1), (43, 1)): [l([(x, 28), (x + s * R(1, 4), 28 + R(2, 6))], pick(STRAW[2:5])) for _ in range(6)]
    for x in range(16, 35, 2): l([(x, 43), (x + R(-1, 1), 43 + R(3, 6))], pick(STRAW[2:5]))
    o(25, 17, 7, 7, STRAW[1]); o(24.6, 16.6, 6, 6, 'e6cf9c'); b(21, 15, 2, 2, ink); b(27, 15, 2, 2, ink); l([(21, 20), (24, 21), (28, 19)], '7a4a35'); b(24, 17, 2, 2, 'e2703c')
    o(25, 11, 13, 3, STRAW[1]); o(25, 10, 12, 2.4, STRAW[3]); poly([(18, 10), (21, 2), (29, 2), (32, 10)], STRAW[2]); poly([(19, 9), (22, 3), (26, 3), (25, 9)], STRAW[4]); b(18, 8, 14, 2, '7a2a2a'); keep('scarecrow', 25, g)


def cascade():
    """A brook falls over a terrace wall, 2.4 units high. Like the great falls it only says how bright the water is; WorldFlow.shader makes it run."""
    W, fall = 40, 60; begin(W + 20, fall + 16); random.seed(60)
    for x in range(W):
        edge = min(x, W - 1 - x); foot = fall + 5 + round(2 * math.sin(x * .5))
        for y in range(2 + (edge < 3), foot): still(x + 10, y, 4 if y < 5 else 1.3 + .8 * math.sin(x * .33 + .5) - (edge < 3))
    for x, y, r in ((7, 16, 6), (W + 13, 24, 7), (6, 42, 7), (W + 14, 50, 6)): o(x, y, r, r * .8, '2a2029'); o(x, y, r - 1, r * .7, '756a75'); o(x - 1, y - 1.6, r - 3, r * .35, 'a5a4a0'); o(x, y - r * .6, r - 2, 1.6, '5f913b')
    keep('cascade', W // 2 + 10, fall + 8)


def camp():
    begin(92, 70); g = 64; shade(46, g, 40, 5); ramp_ = ['5a2a1c', '8c4a2a', 'b8713a', 'd89a54', 'efc07c', 'fbe0a8']; random.seed(2)                               # canvas tent, open in front
    poly([(8, g - 2), (30, 10), (68, 6), (86, g - 8)], ramp_[1]); poly([(32, 10), (68, 6), (86, g - 8), (56, g)], ramp_[2]); [l([(36 + i * 7, 10 - i * .8), (59 + i * 6, g - 1 - i * 1.6)], ramp_[1] if i % 2 else ramp_[3]) for i in range(5)]
    poly([(8, g), (31, 9), (57, g)], ramp_[4]); poly([(17, g), (31, 20), (46, g)], '2a1410'); poly([(20, g), (31, 28), (41, g)], '4a2418'); poly([(17, g), (31, 20), (25, 38), (13, g)], ramp_[5]); poly([(46, g), (31, 20), (39, 40), (53, g)], ramp_[3])
    l([(31, 4), (31, g)], OAK[1], 2); l([(31, 4), (31, 20)], OAK[4]); l([(8, g), (31, 9)], ramp_[5]); b(22, g - 6, 17, 4, '3f6488'); b(22, g - 6, 17, 1, '8fb4d8'); b(23, g - 8, 6, 3, 'fff4e2')
    for x0, y0, x1, y1 in ((8, g - 2, 1, g + 3), (86, g - 8, 91, g - 3)): l([(x0, y0), (x1, y1)], 'e8dcc6'); b(x1 - 1, y1 - 2, 2, 4, OAK[3])
    lantern(31, 24); lamp(31, 30, 34); poly([(31, 2), (42, 5), (31, 9)], 'd04a3a'); keep('tent', 46, g)
    begin(64, 40); g = 36; shade(32, g, 28, 3)                                         # split logs between two stakes
    for r in range(4):
        for i in range(7 - r % 2): x, y = 8 + i * 8 + (r % 2) * 4, g - 5 - r * 7; o(x, y, 4.4, 4, OAK[0]); o(x, y, 3.6, 3.2, pick(['c98d58', 'd9a066', 'b87c48'])); o(x, y, 2, 1.8, 'a5663a'); b(x, y, 1, 1, OAK[2]); b(x - 2, y - 3, 3, 1, 'f0c890')
    for x in (1, 60): b(x, 2, 3, g - 2, OAK[1]); b(x, 2, 1, g - 2, OAK[4])
    keep('logpile', 32, g)
    begin(92, 48); g = 43; shade(46, g, 40, 4); random.seed(7)                         # a fallen giant, hollow, with moss and toadstools
    for y in range(10, g):
        for x in range(10, 84):
            t = (y - 10) / (g - 10); k = 4 - abs(t - .22) * 4.2 + (math.sin(x * .5 + math.sin(y) * 2) > .6) * -1 + random.random() * .9
            if x > 78 - 6 * (2 * t - 1) ** 2: continue
            put(x, y, (LEAF['green'][max(1, min(5, round(k + .6)))] if t < .2 + .12 * math.sin(x * .3) else BARK[max(0, min(4, round(k)))]))
    o(12, 26, 9, 17, BARK[0]); o(12, 26, 8, 15.6, 'a8683a'); o(12, 26, 6.6, 13.6, BARK[2]); o(12.6, 26.6, 5.6, 12, '120a0c'); sprigs(46, g, 40, 34)
    for x, y, r in ((40, 9, 4), (47, 11, 3), (64, 10, 4)): b(x - 1, y, 3, 5, 'f3e6cf'); o(x, y - 1, r, r * .7, 'd9483f'); b(x - 2, y - 2, 1, 1, 'ffffff'); b(x + 1, y - 1, 1, 1, 'ffffff')
    keep('hollowlog', 46, g)


def shrine():
    begin(108, 92); g = 86; shade(54, g, 44, 4); red, lit, dim = 'b4382c', 'e0604a', '6a1c1e'                                                             # torii, moss on its beam
    for x in (22, 78): b(x - 3, g - 7, 15, 8, ROCK[1]); b(x - 2, g - 7, 13, 6, ROCK[3]); b(x - 2, g - 7, 13, 1, ROCK[5]); b(x - 1, 16, 11, g - 22, dim); b(x, 16, 9, g - 22, red); b(x + 1, 16, 2, g - 22, lit); b(x + 7, 16, 2, g - 22, dark(red, .3)); b(x - 1, g - 14, 11, 7, '2a1c22')
    b(12, 28, 84, 9, dim); b(13, 28, 82, 7, red); b(13, 28, 82, 2, lit); b(48, 19, 12, 18, OAK[0]); b(49, 20, 10, 16, 'e8c46c'); [b(52, y, 4, 2, OAK[1]) for y in (22, 26, 30)]
    for x in range(2, 106): e = round(((x - 54) / 52) ** 2 * -6); b(x, 11 + e, 1, 4, dim); b(x, 12 + e, 1, 3, red); b(x, 5 + e + 2, 1, 6, '241820'); b(x, 5 + e + 2, 1, 2, '5a4a58'); b(x, 5 + e + 1, 1, 1, LEAF['green'][4] if math.sin(x * .21) > .15 else '7a6a78')
    for x in range(30, 80, 2): y = 41 + round(4 * math.sin((x - 30) / 48 * math.pi)); o(x, y, 1.6, 1.8, 'd8bc7c'); b(x, y - 1, 1, 1, 'fff0c0')
    for x in (38, 54, 70): poly([(x, 45), (x + 5, 47), (x, 50), (x + 5, 53), (x, 57), (x - 2, 52)], 'fffaf0')
    keep('torii', 54, g)
    begin(82, 142); g = 136; shade(41, g, 34, 5)                                       # the lookout: four legs, a ladder, a railed floor and a thatched hat
    for a, z in ((12, 20), (69, 61)): beam(z + (3 if z < 40 else -3), 52, a + (6 if a < 40 else -6), g - 6, 4, dim=.35)
    beam(26, g - 46, 58, g - 22, 3, dim=.2); beam(58, g - 46, 26, g - 22, 3, dim=.2); [beam(a, 54, z, g, 5) for a, z in ((20, 11), (61, 70))]; beam(15, g - 24, 66, g - 24, 4)
    for x in (37, 46): l([(x, 56), (x, g)], OAK[1], 2); l([(x, 56), (x, g)], OAK[4])
    [b(37, y, 10, 2, OAK[4]) for y in range(60, g - 2, 7)]
    b(8, 50, 66, 7, OAK[0]); b(9, 50, 64, 5, OAK[3]); b(9, 50, 64, 1, OAK[5]); [b(x, 50, 1, 5, OAK[1]) for x in range(16, 72, 8)]
    for x in (13, 66): b(x, 20, 4, 32, OAK[1]); b(x, 20, 2, 32, OAK[4])
    b(11, 38, 60, 3, OAK[1]); b(11, 38, 60, 1, OAK[5]); [b(x, 40, 2, 10, OAK[3]) for x in range(17, 66, 7)]; lantern(41, 22); lamp(41, 28, 46)
    hat = thatch(80, 26, 0, 4)
    for j in range(26):
        k = 8 + 31 * (j / 25) ** .8
        for i in range(-round(k), round(k) + 1): y = 1 + j + round(3 * (1 - (i / k) ** 2) * j / 25); f = 1.1 - .4 * (i / k * .5 + .5); col = hat((i / k * .5 + .5) * 80, j) or rgb(STRAW[1]); drape(41 + i, y, col, f)
    poly([(75, 3), (75, 12), (81, 8)], 'd04a3a'); l([(74, 2), (74, 24)], OAK[2]); keep('lookout', 41, g)


def shore():
    for n, (roof_, wall_, cloth) in enumerate((('straw', '3f9aa8', 'ff8a6a'), ('straw', 'e8a04c', '5fb8c0'))):                                            # bathing huts on short stilts, with a porch
        random.seed(40 + n); begin(108, 108); g = 102; m = 54; shade(m, g, 42, 5); floor = g - 14
        for x in (18, 38, 66, 86): b(x, floor, 5, 14, OAK[1]); b(x, floor, 2, 14, OAK[3])
        for i, x in enumerate(range(24, 84, 6)): co = mix(wall_, 'ffffff', .12 if i % 2 else 0); b(x, 50, 6, floor - 50, co); b(x, 50, 1, floor - 50, light(co, .4)); b(x + 5, 50, 1, floor - 50, dark(co, .35))
        b(24, 50, 60, 6, dark(wall_, .45)); door(m, floor, 16, 28, OAK[3], stone_=False); window(29, floor - 26, 12, 13, True, blooms=True); window(67, floor - 26, 12, 13, True, blooms=True)
        b(11, floor - 1, 86, 7, OAK[0]); b(12, floor - 1, 84, 5, OAK[4]); b(12, floor - 1, 84, 1, OAK[5]); [b(x, floor, 1, 4, OAK[2]) for x in range(20, 94, 8)]
        for k in range(3): b(m - 10, floor + 5 + k * 4, 20, 4, OAK[1]); b(m - 9, floor + 5 + k * 4, 18, 2, OAK[4 - k % 2])
        for x in (13, 92): b(x, 44, 4, floor - 44, OAK[1]); b(x, 44, 2, floor - 44, OAK[4])
        for x0, x1 in ((15, 42), (67, 94)): b(x0, floor - 10, x1 - x0, 2, OAK[4]); [b(x, floor - 9, 2, 8, OAK[3]) for x in range(x0 + 2, x1, 5)]
        o(26, floor - 13, 5, 3, cloth); b(17, floor - 11, 12, 4, cloth); b(17, floor - 11, 12, 1, light(cloth, .5))
        hat = thatch(110, 40, 0, 6 + n)
        for j in range(42):
            k = 16 + 36 * (j / 41) ** .75
            for i in range(-round(k), round(k) + 1): y = 6 + j + round(4 * (1 - (i / k) ** 2) * j / 41); f = 1.12 - .4 * (i / k * .5 + .5); col = hat((i / k * .5 + .5) * 110, min(39, j)) or rgb(STRAW[1]); drape(m + i, y, col, f)
        for i in range(-52, 53, 2): y = 48 + round(4 * (1 - (i / 52) ** 2)); l([(m + i, y), (m + i + R(-1, 1), y + R(2, 6))], pick(STRAW[1:5]))
        [b(m + i, 5 + abs(i) // 7, 3, 4, STRAW[1 if i % 2 else 4]) for i in range(-16, 15, 3)]; lantern(m, 54); lamp(m, 60, 40)
        for x, s in ((8, -1), (100, 1)): [l([(x, g), (x + s * R(-1, 5), g - R(4, 12))], pick(['3f7a48', '6cb04a', '95ca5a'])) for _ in range(9)]; bloom('lily', x, g)
        keep(f'hut{n}', m, g)
    random.seed(9); begin(68, 50); g = 45; shade(34, g, 30, 3)                         # fish drying on a rack
    for x in (6, 58): l([(x - 4, g), (x + 2, 6)], OAK[1], 3); l([(x + 8, g), (x + 2, 6)], OAK[2], 3); l([(x - 4, g), (x + 1, 7)], OAK[4])
    for y in (9, 25): b(4, y, 60, 3, OAK[1]); b(4, y, 60, 1, OAK[5])
    for y in (12, 28):
        for i, x in enumerate(range(11, 60, 8)): co = pick(['d88a5c', 'b8a49a', 'e0a070', '94aab4']); o(x, y + 6, 2.6, 5.4, dark(co, .45)); o(x - .4, y + 5.6, 1.8, 4.6, co); b(x - 1, y + 3, 1, 4, light(co, .6)); poly([(x, y + 10), (x - 3, y + 14), (x + 3, y + 14)], dark(co, .25)); b(x, y - 1, 1, 2, 'e8dcc6')
    keep('fishrack', 34, g)
    begin(104, 60); g = 55; shade(52, g, 34, 3)                                        # a hammock between two posts
    for x, s in ((8, 1), (94, -1)): l([(x, 8), (x + s * -3, g)], OAK[0], 5); l([(x, 8), (x + s * -3, g)], OAK[3], 3); l([(x - 1, 8), (x + s * -3 - 1, g)], OAK[5])
    sag = lambda t: 14 + 26 * math.sin(t * math.pi) ** .8
    for i in range(20, 84):
        t = (i - 10) / 84; y = sag(t); co = ('e0604a', 'fff4e2', '3f9aa8', 'fff4e2', 'f0b040', 'fff4e2')[(i - 20) // 6 % 6]; h = 9 * math.sin((i - 20) / 64 * math.pi) ** .5; b(i, y - 2, 1, h + 3, dark(co, .3)); b(i, y - 2, 1, h * .7 + 1, co); b(i, y - 2, 1, 1, light(co, .4))
    for x0, x1 in ((9, 20), (94, 84)): [l([(x0, 10), (x1, sag((x1 - 10) / 84) + e)], 'e8dcc6') for e in (-1, 2, 5)]
    o(29, 30, 6, 3.6, 'd8c8a8'); o(28, 29, 5, 2.8, 'fffaf0'); keep('hammock', 52, g)


def elder():
    """The oldest tree in the forest, hung with paper lights."""
    random.seed(77); begin(196, 188); g = 180; m = 98; shade(m, g, 60, 8)
    for i in range(96):
        y = g - i; w = 17 + 15 * max(0, 1 - i / 26) ** 2 + 10 * max(0, (i - 62) / 34) ** 2
        for q in range(-round(w), round(w) + 1): t = (q / w + 1) / 2; k = 4.1 - 3.7 * t + (math.sin(q * .9 + math.sin(i * .11) * 2.4) > .45) * -1.1 + random.random() * .8; put(m + q, y, LEAF['green'][max(1, min(5, round(k)))] if (i < 16 or q < -w * .5) and math.sin(i * .37 + q * .6) > .35 else BARK[max(0, min(4, round(k)))])
    for x, w in ((-44, 7), (-26, 9), (30, 9), (50, 6)): [o(m + x * (s / 12), g - 13 * (1 - s / 12) ** 1.4 + 1, w * (1 - s / 16), 3.4, BARK[1 if x > 0 else 2]) for s in range(4, 13)]; [o(m + x * (s / 12) - 1, g - 13 * (1 - s / 12) ** 1.4, w * (.8 - s / 18), 1.6, BARK[2 if x > 0 else 3]) for s in range(4, 12)]
    o(m + 1, g - 26, 8, 12, BARK[0]); o(m + 2, g - 25, 6, 10, '0c0608'); lamp(m + 2, g - 24, 40); o(m + 2, g - 20, 3, 4, 'ffb648'); o(m + 2, g - 19, 1.6, 2.4, 'fff0b0')
    canopy([(98, 34, 32), (58, 48, 30), (138, 48, 30), (30, 74, 24), (166, 74, 24), (98, 66, 34), (62, 86, 24), (134, 86, 24), (98, 92, 20), (18, 94, 14), (178, 94, 14)], LEAF['green'], ['fff9ce', 'e4ee86'], .62)
    for x, n in ((38, 22), (66, 30), (120, 26), (152, 24), (172, 16)):
        y0 = 98 - abs(x - 98) * .05; l([(x, y0 - 10), (x, y0 + n - 8)], 'e8dcc6'); y = round(y0 + n - 6); b(x - 4, y, 9, 11, '7a2a1c'); b(x - 3, y, 7, 10, 'ffb648'); b(x - 2, y + 2, 4, 6, 'ffe9a0'); b(x - 4, y - 1, 9, 2, OAK[1]); b(x - 3, y + 10, 7, 2, OAK[1]); lamp(x, y + 5, 30)
    for x in range(-14, 15, 2): o(m + x, g - 50 + round(3 * (1 - (x / 15) ** 2)), 1.8, 2.2, 'e8d29c')
    for x in (-9, 0, 9): y = g - 46 + (x == 0); poly([(m + x, y), (m + x + 4, y + 2), (m + x, y + 5), (m + x + 4, y + 8), (m + x, y + 11), (m + x - 2, y + 6)], 'fffaf0')
    sprigs(m, g + 2, 54, 40); keep('eldertree', m, g)


def steam():
    """White breath over a hot spring: puffs that rise, swell and thin out, four frames that loop."""
    W, H = 40, 52; rng = random.Random(77); n = 8
    puffs = [(rng.uniform(-9, 9), rng.uniform(5.0, 7.4), rng.uniform(0, 6)) for _ in range(n)]
    for f in range(4):
        begin(W, H); px = kit.im.load(); veil = {}
        for q, (x0, r0, turn) in enumerate(puffs):
            t = ((q + f / 4) / n) % 1; x = W / 2 + x0 * (1 - .4 * t) + 3 * math.sin(turn + t * 5); y = H - 8 - t * 34; r = r0 * (.8 + .7 * t); a = .80 * min(1, t * 5 + .3) * (1 - t) ** .8
            for j in range(max(0, int(y - r)), min(H, int(y + r) + 1)):
                for i in range(max(0, int(x - r)), min(W, int(x + r) + 1)):
                    d = math.hypot(i - x, (j - y) * 1.15) / r
                    if d < 1:
                        v = a * (1 - d ** 2.4)
                        if v > veil.get((i, j), (0, 0))[0]: veil[i, j] = (v, (i - x) + (j - y) < r * .35)
        for (i, j), (v, lit) in veil.items():
            v = round(v * 6 + ((i + j) % 2 - .5) * .6) / 6
            if v > 0: px[i, j] = ((240, 249, 252) if lit else (208, 226, 236)) + (min(255, round(255 * v)),)
        keep(f'steam-{f}', W / 2, H - 6)


def make_hills(): mill(); orchard(); fields(); cascade(); camp(); shrine(); shore(); elder(); steam()
