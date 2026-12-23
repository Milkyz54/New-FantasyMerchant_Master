"""Ground tiles, plants, farm pieces, gates and outdoor props."""
from kit import *
from town import tree_at
from leaves import LEAF, canopy, pine, boulder
from buildings import siding, tiles, ROOFS, icon, medallion, awning
from tudor import *
import kit


def wrap(w, h, base):
    begin(w, h); b(0, 0, w, h, base)


def spot(x, y, w, h, col, W, H):
    """Rectangle that wraps round the edges, so the tile repeats without a seam."""
    for dx in (0, -W, W):
        for dy in (0, -H, H):
            if x + dx < W and y + dy < H and x + dx + w > 0 and y + dy + h > 0: b(x + dx, y + dy, w, h, col)


def ground(name, base, flecks, blade, n=1500, S=192, extras=None):
    wrap(S, S, base)
    for i in range(n):
        spot(R(0, S - 1), R(0, S - 1), R(1, 5), R(1, 2), pick(flecks), S, S)
    for i in range(n // 26):
        x = R(3, S - 4); y = R(4, S - 3); l([(x - 2, y - 2), (x, y), (x + 2, y - 3)], blade)
    if extras: extras(S)
    keep(name, 0, 0, tile=True)


def blob_edge(pts_fn, W, H, fill, rim, inner):
    pass


def ground_tiles():
    import grounds as g
    g.tile('t_grass', 'grass', g.GRASS); g.tile('t_meadow', 'grass', g.MEADOW, tussocks=True); g.tile('t_forest', 'grass', g.GROVE, tussocks=True); g.tile('t_street', 'cobble', g.COBBLE, 96); g.tile('t_avenue', 'cobble', g.COBBLE, 96, 9)
    g.tile('t_plaza', 'cobble', g.FLAG, 96, 5, 12); g.tile('t_dirt', 'dirt', g.DIRT, 96)
    def paving(name, base, cols, top, low, S=96, bw=16, bh=8):
        wrap(S, S, base)
        for j, y in enumerate(range(0, S, bh)):
            for x in range(0, S, bw): b(x, y, bw - 1, bh - 1, pick(cols)); b(x + 1, y, bw - 3, 1, top); b(x + 1, y + bh - 2, bw - 2, 1, low)
        keep(name, 0, 0, tile=True)
    paving('t_dungeon', '2b2a3a', ['4c4a60', '535168', '474559', '585670'], '6d6b85', '35334a', bw=24, bh=24)
    # soft dirt
    ground('t_straw', 'd2a956', ['e5c471', 'c0943f', 'f0d488', 'b98a3b'], 'f6e09a', n=1100, S=96)
    # planks
    for name, cols, line in (('t_wood', ['c98d56', 'd0965d', 'bf8350', 'c78a52'], '8d5838'), ('t_darkwood', ['8a5a40', '94624a', '7e5139', '8f5d44'], '55342a')):
        wrap(96, 96, cols[0])
        for j, y in enumerate(range(0, 96, 12)):
            off = (j * 37) % 96; co = pick(cols)
            b(0, y, 96, 12, co); b(0, y, 96, 1, light(co, .25)); b(0, y + 11, 96, 1, line)
            for x in (off, (off + 48) % 96): b(x, y, 1, 12, line); b((x + 2) % 95, y + 3, 1, 1, line); b((x + 2) % 95, y + 8, 1, 1, line)
            for _ in range(5): b(R(2, 80), y + R(2, 9), R(4, 13), 1, dark(co, .12))
        keep(name, 0, 0, tile=True)
    # kerb for streets: 48 x 6
    begin(48, 6)
    for x in range(0, 48, 12): b(x, 0, 12, 6, '755954'); b(x + 1, 0, 11, 4, 'b27b55'); b(x + 1, 0, 11, 1, 'f4cb89')
    keep('kerb', 0, 0, tile=True)
    # forest trail: ragged strip that repeats sideways
    begin(192, 60)
    for x in range(192):
        t = x / 192 * math.pi * 2
        a = 7 + 3 * math.sin(t * 2) + 2 * math.sin(t * 5 + 1); e = 52 + 3 * math.sin(t * 3 + 2) + 2 * math.sin(t * 7)
        b(x, a - 2, 1, e - a + 4, '3f6a40'); b(x, a, 1, e - a, 'a8804f'); b(x, a + 2, 1, e - a - 4, 'c39a63'); b(x, a + 2, 1, 1, 'e0bb80')
    for _ in range(420):
        b(R(0, 188), R(12, 47), R(1, 4), 1, pick(['d6b078', 'b58c57', 'cda56d', 'e6c78f']))
    for _ in range(16): x = R(4, 184); y = R(14, 44); o(x, y, 3, 2, '8d7a68'); o(x - 1, y - 1, 2, 1, 'b9a78f')
    keep('trail', 0, 0, tile=True)


def plants():
    for i in range(4):
        begin(48, 60); tree_at(24, 56, 16, i, [None, 'ffd756', 'c84828', None][i] or ('ed6644' if i == 0 else None)); shade(24, 56, 17, 3); keep(f'tree{i}', 24, 56)
    for i, h in enumerate((56, 46)):
        begin(44, 66); pine(22, 60, h, 18, tiers=5); shade(22, 60, 14, 3); keep(f'pine{i}', 22, 60)
    begin(30, 24)
    for i in range(34): x = R(4, 25); l([(x, 21), (x + R(-4, 4), R(5, 17))], pick(LEAF['green'][1:6]), 2)
    flowers(10, 11); flowers(20, 12); shade(15, 21, 13, 2); keep('bush0', 15, 22)
    begin(30, 26); canopy([(10, 15, 8), (21, 15, 8), (15, 12, 9)], LEAF['green'])
    for x, y in [(8, 12), (15, 7), (21, 13), (13, 17), (19, 18)]: o(x, y, 1.6, 1.6, 'e8546d'); b(x - 1, y - 1, 1, 1, 'ffd2d8')
    shade(15, 23, 13, 2); keep('bush1', 15, 24)
    for k, (w, h, st) in enumerate([(34, 22, [(12, 13, 9), (23, 10, 7), (28, 15, 5)]), (24, 16, [(9, 9, 6), (17, 11, 5)]), (44, 34, [(17, 20, 14), (32, 24, 9)])]):
        begin(w, h)
        for n, (x, y, r) in enumerate(st): boulder(x, y, r, r * .82, k * 5 + n)
        shade(w / 2, h - 3, w / 2 - 1, 3); keep(f'rock{k}', w / 2, h - 2)
    for i, cl in enumerate((['fff9ce', 'ffd051'], ['ef7a54', 'fca288'], ['d98bd0', 'b79bea'], ['ffffff', 'ff9db0'])):
        begin(34, 16)
        for _ in range(13): x = R(2, 30); y = R(2, 10); b(x, y + 2, 1, 4, '4f8a45'); b(x - 1, y, 3, 2, pick(cl)); b(x, y, 1, 1, cream)
        keep(f'flowers{i}', 17, 15)
    begin(26, 18); o(13, 11, 9, 6, ink); b(4, 6, 19, 6, ink); b(5, 6, 17, 7, wood); b(5, 6, 5, 7, oak); o(13, 6, 8, 3, hi); o(13, 6, 5, 2, oak); o(13, 6, 2, 1, hi); l([(20, 4), (23, 0)], '5da04b', 2); shade(13, 15, 11, 2); keep('stump', 13, 16)
    # wild things you can gather look different from the decoration: notched trunk, glinting ore
    begin(48, 60); tree_at(24, 56, 16, 1); b(22, 47, 6, 3, hi); b(22, 47, 6, 1, cream); l([(33, 55), (27, 47)], hi, 2); poly([(24, 45), (29, 42), (30, 48)], 'c6ccd0'); shade(24, 56, 17, 3); keep('g_Tree', 24, 56)
    def ore(name, spark, tint=None):
        begin(34, 28)
        cols = tint or stone
        boulder(17, 15, 14, 10, len(name), [dark(cols[0], .55), dark(cols[0], .25), *cols, light(cols[-1], .4)] if tint else None, moss=False)
        l([(20, 9), (24, 15), (22, 21)], dark(cols[1], .4))
        if spark:
            for x, y in [(9, 18), (17, 12), (24, 18), (15, 21)]: poly([(x - 2, y), (x, y - 3), (x + 3, y), (x, y + 3)], spark); b(x - 1, y - 1, 1, 1, 'ffffff')
        shade(17, 24, 15, 3); keep(name, 17, 25)
    ore('g_Rock', None); ore('g_IronDeposit', 'e8834a')
    ore('g_ClayDeposit', None, ['7a4a35', '9b6244', 'b97c56', 'd59c72'])
    begin(32, 26)
    for i in range(46): x = R(4, 27); l([(x, 23), (x + R(-5, 5), R(3, 15))], pick(LEAF['green'][2:6]), 2)
    for x in (9, 17, 24): b(x, 3, 2, 4, 'f1d06b')
    shade(16, 23, 13, 2); keep('g_GrassBush', 16, 24)


def farm():
    def plot(name):
        begin(52, 56); kit.d.rounded_rectangle((0, 6, 51, 55), radius=5, fill=c(ink)); kit.d.rounded_rectangle((1, 7, 50, 54), radius=5, fill=c(oak)); b(3, 7, 46, 1, hi); kit.d.rounded_rectangle((5, 11, 46, 50), radius=3, fill=c('74492f'))
        for y in range(13, 50, 6): b(6, y, 40, 3, '9b6846'); b(6, y + 3, 40, 1, '5e3a26')
        keep(name, 26, 54)
    plot('plot_Empty')
    # animal pen, seen with the back rail behind the animals and an open gate in front
    begin(88, 108); g = 104
    kit.d.rounded_rectangle((4, 22, 83, g - 1), radius=6, fill=c('a97a4b')); kit.d.rounded_rectangle((6, 24, 81, g - 3), radius=5, fill=c('cf9f5c'))
    for _ in range(330):
        x = R(8, 76); y = R(28, g - 6); l([(x, y), (x + R(-4, 4), y + R(-1, 1))], pick(['e5c471', 'f0d488', 'c0943f', 'b98a3b', 'dcb560']))
    for _ in range(12): x = R(10, 76); y = R(34, g - 8); o(x, y, 3, 2, 'a97a4b')
    def rail(x0, x1, y):
        for x in range(x0, x1 + 1, 14): b(x, y - 15, 5, 17, ink); b(x + 1, y - 14, 3, 15, oak); b(x + 1, y - 14, 1, 15, hi); b(x, y - 16, 5, 2, wood)
        for dy in (11, 5): b(x0, y - dy, x1 - x0 + 4, 4, ink); b(x0, y - dy, x1 - x0 + 4, 2, 'd0965d'); b(x0, y - dy, x1 - x0 + 4, 1, hi)
    rail(1, 80, 24)
    # field shelter
    b(8, 12, 40, 32, ink); siding(9, 13, 38, 30, 'plank'); b(12, 24, 32, 20, '5b3a2c'); poly([(3, 18), (12, 0), (44, 0), (53, 18), (53, 22), (3, 22)], ink); tiles(12, 1, 33, 20, ROOFS['red'], 3); b(12, 38, 32, 6, 'e5c471'); b(12, 38, 32, 1, 'f6e09a')
    # trough, hay, water
    b(55, 30, 25, 11, ink); b(56, 31, 23, 9, 'd0965d'); b(57, 31, 21, 4, '4fb2dc'); b(58, 31, 9, 1, 'd4f2ff')
    b(57, g - 30, 20, 13, ink); b(58, g - 29, 18, 11, 'd8ac57')
    for _ in range(22): x = R(59, 73); y = R(g - 28, g - 20); l([(x, y), (x + 2, y - 1)], pick(['f1d480', 'b98a3b']))
    b(63, g - 30, 1, 13, 'b4483c'); b(70, g - 30, 1, 13, 'b4483c')
    for x in (0, 82):
        for y in range(30, g - 6, 13): b(x, y, 6, 15, ink); b(x + 1, y + 1, 4, 13, 'd0965d'); b(x + 1, y + 1, 1, 13, hi)
        b(x, 24, 1, g - 30, ink)
    for x in (0, 80): b(x, g - 22, 8, 22, ink); b(x + 1, g - 21, 6, 20, oak); b(x + 1, g - 21, 2, 20, hi); o(x + 3.5, g - 23, 4, 3, ink); o(x + 3.5, g - 23, 3, 2, 'be5046')
    # gate leaves folded open
    for x, s in ((8, 1), (79, -1)):
        poly([(x, g - 15), (x + s * 9, g - 9), (x + s * 9, g + 2), (x, g - 3)], ink); poly([(x + s, g - 13), (x + s * 8, g - 8), (x + s * 8, g), (x + s, g - 4)], 'd0965d')
    keep('pen', 44, g)
    # fences used round gardens
    begin(48, 22)
    for x in (2, 14, 26, 38): b(x, 3, 7, 19, ink); b(x + 1, 4, 5, 17, 'f3e7cf'); b(x + 1, 4, 2, 17, 'ffffff'); poly([(x, 4), (x + 3, 0), (x + 6, 4)], ink); poly([(x + 1, 4), (x + 3, 1), (x + 5, 4)], 'f3e7cf')
    for y in (8, 15): b(0, y, 48, 3, ink); b(0, y, 48, 2, 'dccbaa')
    for x in (2, 14, 26, 38): b(x + 1, 7, 5, 11, 'f3e7cf'); b(x + 1, 7, 2, 11, 'ffffff')
    keep('fence', 24, 21)
    begin(8, 34)
    b(2, 0, 4, 34, ink); b(3, 0, 2, 34, 'e6d8bc'); b(3, 0, 1, 34, 'ffffff')
    for y in (3, 14, 25): b(1, y, 6, 6, ink); b(2, y + 1, 4, 4, 'f3e7cf'); b(2, y + 1, 4, 1, 'ffffff'); b(3, y + 7, 2, 1, 'b8a684')
    keep('fence_side', 4, 33)
    # farm decorations sold by Robin
    begin(24, 24); [kit.d.rounded_rectangle((x, y, x + w, y + h), radius=3, fill=c(cl)) for x, y, w, h, cl in [(1, 2, 10, 8, 'b9b0ae'), (13, 1, 9, 10, 'a5a4a0'), (2, 12, 12, 9, 'c3bdb2'), (16, 13, 6, 8, 'b0a9a6')]]; keep('deco_sp', 12, 23)
    begin(24, 24)
    for y in (1, 9, 17): b(0, y, 24, 7, ink); b(0, y, 24, 6, 'c98d56'); b(0, y, 24, 1, hi); b(2, y + 2, 1, 1, wood); b(21, y + 2, 1, 1, wood)
    keep('deco_wp', 12, 23)
    begin(24, 26); b(0, 6, 24, 20, ink); siding(1, 7, 22, 18, 'stone'); b(0, 4, 24, 4, ink); b(1, 4, 22, 3, 'd5cbab'); keep('deco_wall', 12, 25)
    begin(24, 24)
    for x in (2, 16): b(x, 2, 6, 21, ink); b(x + 1, 3, 4, 19, oak); b(x + 1, 3, 1, 19, hi)
    for y in (7, 14): b(0, y, 24, 4, ink); b(0, y, 24, 3, 'd0965d'); b(0, y, 24, 1, hi)
    keep('deco_wf', 12, 23)


def lamp_post(name='lamp'):
    begin(20, 48); lamp(10, 9, 92); b(8, 14, 4, 32, ink); b(9, 14, 2, 31, '5a6072'); b(5, 42, 10, 5, ink); b(6, 43, 8, 3, '6a7184'); b(4, 3, 12, 13, ink); b(5, 4, 10, 11, 'ffca52'); b(6, 5, 8, 8, 'fff8bb'); poly([(2, 4), (10, -2), (18, 4)], ink); poly([(5, 3), (10, 0), (15, 3)], '6a7184'); shade(10, 46, 8, 2); keep(name, 10, 46)


def props():
    lamp_post()
    # well with roof and bucket
    begin(60, 74); g = 68
    o(30, g - 9, 25, 11, ink); b(5, g - 24, 51, 16, ink); o(30, g - 9, 24, 10, '8d8790'); b(6, g - 23, 49, 15, '8d8790')
    for j in range(3):
        for i in range(6): x = 7 + i * 8 + (j % 2) * 4; b(x, g - 21 + j * 6, 7, 5, pick(['a8a3a4', 'c3bdb2', '9c979c'])); b(x, g - 21 + j * 6, 7, 1, 'ded7c8')
    o(30, g - 24, 25, 9, ink); o(30, g - 24, 24, 8, 'c3bdb2'); o(30, g - 24, 19, 6, ink); o(30, g - 23, 18, 5, '2f86b5'); b(20, g - 25, 9, 1, 'a9ecf2')
    for x in (7, 48): b(x, 14, 5, 34, ink); b(x + 1, 14, 3, 33, oak); b(x + 1, 14, 1, 33, hi)
    b(8, 24, 44, 4, ink); b(9, 25, 42, 2, wood); b(29, 28, 1, 10, cream); b(25, 36, 10, 9, ink); b(26, 37, 8, 7, oak); b(26, 39, 8, 1, '98a29a')
    Face((1, 1), (1, 0), (0, 1)).paint(58, 21, shingles(SHINGLE['teal'], 58, 21, 0, 4, 3), lambda a, e: 13 - e * .65 < a < 45 + e * .65); beam(14, 1, 1, 21, 4, up=.6); beam(45, 1, 58, 21, 4); beam(13, 1, 46, 1, 4, up=.5); beam(1, 21, 58, 21, 3)
    pot(56, g + 3, 'ffd051'); shade(30, g, 28, 5); keep('well', 30, g + 1)
    # rubbish corner: bin, compost box, sorted sacks and a sign
    begin(70, 50); g = 46
    b(6, g - 25, 22, 25, ink); b(7, g - 22, 20, 21, '6a7184')
    for x in range(9, 26, 4): b(x, g - 20, 1, 18, '515667')
    b(8, g - 21, 2, 18, 'a8b0c0'); b(4, g - 28, 26, 6, ink); b(5, g - 27, 24, 4, '8b93a4'); b(5, g - 27, 24, 1, 'c6ccd0'); b(14, g - 31, 7, 4, ink); b(15, g - 30, 5, 2, '8b93a4'); icon('recycle', 17, g - 11)
    b(34, g - 15, 22, 15, ink); siding(35, g - 14, 20, 13, 'plank'); o(45, g - 15, 10, 4, '5b4032')
    for _ in range(10): b(R(37, 52), g - R(14, 19), 3, 2, pick(['7fbf4d', 'e36844', 'b98a3b', '4f7d43', 'f5da64']))
    sack(62, g + 1, '6a7a55'); shade(34, g, 33, 4); keep('trash', 34, g + 1)
    # the smith's corner: a stone forge under a great open roof
    begin(124, 116); g = 108; m = 62; b(14, 40, 92, g - 46, ROCK[0]); Face((15, 40), (1, 0), (0, 1)).paint(90, 46, rubble(ROCK, 90, 46, .6, 6, 3)); glaze(15, 40, 90, 14, '14080c70')
    for i, k in enumerate(('hammer', 'saw', 'sword')): b(21 + i * 18, 55, 16, 17, OAK[0]); b(22 + i * 18, 56, 14, 15, OAK[3]); b(22 + i * 18, 56, 14, 1, OAK[5]); icon(k, 29 + i * 18, 64)
    b(78, 48, 30, g - 50, ROCK[0]); Face((79, 48), (1, 0), (0, 1)).paint(28, g - 51, rubble(ROCK, 28, g - 51, 0, 6, 9)); X = 93; y = g - 6; o(X, y - 16, 10, 10, ROCK[0]); b(X - 10, y - 16, 21, 14, ROCK[0]); [(o(X, y - 14 + k * 2, 8 - k * 2, 8 - k * 2, co), b(X - 8 + k * 2, y - 14 + k * 2, 17 - k * 4, 12 - k * 2, co)) for k, co in enumerate(('a02c14', 'e8641c', 'ffb43a'))]; o(X, y - 5, 2, 3, 'fff4b0'); lamp(X, y - 9, 60, 'f')
    q = Body(8, 104, g, 1, [58], 14, 1); chimney(94, q.eave - 14, 13, 34); q.dy = 6; gable_roof(q, 34, 'rust', 'plank', seed=95, over=5)
    for x in (9, 113): beam(x, q.eave + 2, x, g, 6); b(x - 5, g - 5, 11, 6, ROCK[0]); b(x - 4, g - 5, 9, 4, ROCK[4]); b(x - 4, g - 5, 9, 1, ROCK[6])
    beam(12, q.eave + 16, 24, q.eave + 5, 3); beam(110, q.eave + 16, 98, q.eave + 5, 3); nameboard(m, q.eave - 3, 'WORKSHOP')
    b(18, g - 25, 42, 5, OAK[0]); b(18, g - 25, 42, 4, OAK[4]); b(18, g - 25, 42, 1, OAK[5]); [beam(x, g - 21, x, g - 2, 4) for x in (22, 55)]; b(24, g - 29, 10, 4, 'c6ccd0'); b(24, g - 29, 10, 1, 'ffffff'); o(46, g - 27, 3, 3, 'e8a52f'); l([(36, g - 26), (42, g - 30)], 'dca052', 2)
    b(62, g - 15, 17, 5, '1e1c28'); b(63, g - 15, 15, 1, 'a4a8b8'); b(63, g - 14, 15, 2, '5a5c6c'); b(66, g - 10, 8, 4, '3a3a48'); b(63, g - 7, 14, 8, OAK[1]); b(64, g - 7, 12, 7, OAK[3]); crate(100, g + 2, 15, 11, ['c6ccd0', 'e8834a']); shade(m, g, 58, 6); keep('workshop', m, g)
    # pond with lilies and ducks
    begin(132, 84); o(66, 46, 64, 36, '5f8f4b'); o(66, 45, 61, 33, 'c9b487'); o(66, 46, 57, 30, '2f86b5'); o(66, 47, 53, 27, '3fa0c8'); o(62, 49, 40, 18, '56b8d6')
    for _ in range(36): b(R(24, 100), R(26, 68), R(3, 9), 1, pick(['8fdcea', 'c4f2f4', '4aa9cc']))
    for i in range(20):
        t = i * math.pi / 10 + .1; x = 66 + 60 * math.cos(t); y = 46 + 32 * math.sin(t); r = R(4, 6); o(x, y, r + 1, r, ink); o(x, y, r, r - 1, pick(['8d8790', 'a5a4a0'])); o(x - 1, y - 1, r - 2, r - 3, 'd5cbab')
    for x, y in [(40, 38), (52, 60), (92, 58)]: o(x, y, 7, 4, '2f6540'); o(x, y, 6, 3, '5da04b'); poly([(x, y), (x + 7, y - 3), (x + 7, y + 1)], '3fa0c8'); o(x - 1, y - 2, 2, 2, 'ff9db0'); b(x - 1, y - 2, 1, 1, 'ffffff')
    for x, y in [(74, 42), (88, 40)]: o(x, y, 6, 4, ink); o(x, y, 5, 3, 'fff6e6'); o(x + 5, y - 4, 3, 3, ink); o(x + 5, y - 4, 2, 2, 'fff6e6'); b(x + 8, y - 4, 3, 2, 'f0a030'); b(x + 5, y - 5, 1, 1, ink)
    for x in (14, 20, 112, 118, 25): l([(x, 62), (x + R(-2, 2), 34)], '4b8b3b', 2); b(x - 1, 32, 3, 8, '7a4a35')
    keep('pond', 66, 78)
    for name, word in (('plots', 'FARM PLOTS'), ('animals', 'ANIMALS')):
        w = text_width(word, 1, True) + 12; begin(w, 34)
        for x in (6, w - 10): b(x, 6, 4, 26, ink); b(x + 1, 7, 2, 24, 'a8672f')
        b(0, 3, w, 15, ink); b(1, 4, w - 2, 13, 'd0965d'); b(1, 4, w - 2, 2, hi); b(1, 15, w - 2, 2, 'a8672f')
        text(6, 7, word, cream, 1, True); shade(w // 2, 31, w // 2 - 2, 2); keep('sign_' + name, w // 2, 32)
    begin(44, 28); b(2, 9, 40, 5, ink); b(3, 10, 38, 3, 'd0965d'); b(3, 10, 38, 1, hi); b(2, 16, 40, 5, ink); b(3, 17, 38, 3, 'c98d56'); b(3, 17, 38, 1, hi)
    for x in (6, 34): b(x, 6, 4, 20, ink); b(x + 1, 7, 2, 18, '5a6072')
    shade(22, 25, 20, 2); keep('bench', 22, 26)
    begin(36, 30); b(1, 6, 34, 22, ink); b(2, 7, 32, 20, 'd8ac57')
    for _ in range(80): x = R(3, 31); y = R(8, 25); l([(x, y), (x + 3, y + R(-1, 1))], pick(['f1d480', 'b98a3b', 'e5bf6d']))
    b(10, 6, 2, 22, 'b4483c'); b(24, 6, 2, 22, 'b4483c'); o(18, 7, 16, 4, 'e5c471'); shade(18, 27, 17, 2); keep('hay', 18, 28)


def gates():
    def arch(name, label, post, W=84, H=78, top=None, vines=False, lamps=True, face='573643', sym=None):
        begin(W, H); g = H - 6; m = W // 2
        for x in (6, W - 18):
            b(x, 24, 12, g - 24, ink); siding(x + 1, 25, 10, g - 27, post); b(x - 2, g - 7, 16, 8, ink); b(x - 1, g - 6, 14, 6, 'a8a3a4'); b(x - 1, g - 6, 14, 1, 'd8d2c8')
        b(0, 16, W, 11, ink); b(1, 17, W - 2, 9, oak); b(1, 17, W - 2, 2, hi); b(1, 24, W - 2, 2, wood)
        if top: poly([(0, 18), (10, 4), (W - 11, 4), (W - 1, 18)], ink); tiles(10, 5, W - 20, 12, ROOFS[top], 4)
        board(m, 24, label, face, pad=4)
        if sym: medallion(sym, m, 13, 11)
        if lamps:
            for x in (12, W - 13): lantern(x, 38)
        if vines:
            for i in range(46): x = pick([R(3, 19), R(W - 20, W - 4), R(0, W - 1)]); y = R(10, 26) if 20 < x < W - 20 else R(12, 58); o(x, y, 3, 2, pick(['2f6540', '4b8b3b', '7fc04d', '3f7a48']))
            board(m, 24, label, face, pad=4)
            if sym: medallion(sym, m, 13, 11)
            for x, y in [(8, 30), (W - 12, 44), (14, 50), (W - 8, 26)]: o(x, y, 2, 2, 'ff9db0')
        shade(12, g, 11, 3); shade(W - 13, g, 11, 3); keep(name, m, g)
    arch('gate_forest', 'FOREST', 'log', vines=True, face='24483a', sym='leaf'); arch('gate_market', 'MARKET', 'brick', top='red', sym='coin')
    arch('gate_home', 'HOME', 'log', top='orange', sym='home'); arch('gate_lake', 'LAKE', 'plank', top='blue', face='24506b', sym='fish')
    begin(96, 92); g = 84
    for x, y, r in [(20, 60, 21), (76, 60, 21), (30, 34, 21), (66, 34, 21), (48, 24, 20), (12, 74, 13), (84, 74, 13)]:
        o(x, y, r + 1, r + 1, ink)
    for x, y, r in [(20, 60, 21), (76, 60, 21), (30, 34, 21), (66, 34, 21), (48, 24, 20), (12, 74, 13), (84, 74, 13)]:
        for i, cl in enumerate(['4a4353', '5f5866', '7a7380', '938c93']): o(x - i * 2, y - i * 2, r - i * 4, r - i * 4, cl)
    o(48, 58, 23, 24, ink); b(25, 58, 47, 27, ink); o(48, 60, 18, 19, '15111f'); b(30, 60, 37, 24, '15111f')
    for x in (22, 70): b(x, 52, 4, 14, wood); o(x + 2, 48, 4, 6, 'e2562a'); o(x + 2, 49, 2, 4, 'ffd24d')
    o(48, 30, 10, 9, ink); o(48, 29, 9, 8, 'efe8d8'); b(43, 28, 4, 4, ink); b(50, 28, 4, 4, ink); b(44, 35, 9, 4, 'efe8d8')
    for x in (45, 48, 51): b(x, 36, 1, 3, ink)
    board(48, 74, 'DUNGEON', '2a2238', pad=3); shade(48, g, 46, 6); keep('gate_dungeon', 48, g)


def make_nature():
    ground_tiles(); plants(); farm(); props(); gates()
