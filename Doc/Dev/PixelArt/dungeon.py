"""Ten dungeon floors, ten places: every floor has its own ground, walls, lights and litter on the same map grid."""
from kit import *
from leaves import LEAF, BARK, boulder
from buildings import masonry, MASON, siding
from folk import part, tones, E, P, Q, dot, STEEL, GOLD
import grounds, kit

r = lambda s: s.split()
BONE = r('4a3a34 8c7a68 b8a88c dccfb0 f2e8cc fffdf0')
CYAN, VIOLET, EMBER, GREEN, ICE = r('0c2a4a 1a5a8a 2f8cc0 55bce6 9ce6fa f0ffff'), r('200c44 48208a 7038c0 9c60e8 c8a0ff f4e8ff'), r('3a0c0a 8a2410 d0481a f4882a ffc85a fff4c0'), r('0c2a14 1c5a2a 34903c 5cc452 a4f07c ecffd0'), r('1c3a5c 3c6a94 6a9cc0 a0c8de d4ecf4 ffffff')
# number: (name, ground kind, stone height, ground tones, wall tones, lights, light kind, liquid)
FLOORS = {
 1: ('cellar', 'cobble', 12, '14121a 221f2a 35323e 4a4650 5c5660 6e6670 827a80 9a9294', '1c1820 38323e 524a56 6c626c 867a80 a89c9c', 'torch', 'f', EMBER),
 2: ('sunken crypt', 'cobble', 12, '081416 10262a 1a3a3c 28504e 386660 4c7c70 669280 8aac94', '0a1c20 183438 284e50 3a6866 528278 80a894', 'lantern', 'g', GREEN),
 3: ('goblin mine', 'dirt', 0, '1c100c 2e1a12 46291a 5e3a24 744a2e 8a5c3a a0714a b88a60', '1e120e 3c261a 583a28 745038 906a4a b48c66', 'lantern', 'l', EMBER),
 4: ('ossuary', 'cobble', 16, '1e1812 342a20 504232 6a5a44 847256 9a886a b09e80 c8b898', '2a2018 4c3c2c 6e5a42 8e785a ac9674 d0bc98', 'candles', 'l', EMBER),
 5: ('crystal cave', 'dirt', 0, '0e0a24 1a1440 2a205c 3a2e74 4c3e8a 62549e 7e70b4 a094cc', '120c2c 281e54 3e3078 544498 7060b4 9c8cd8', 'crystal', 'c', VIOLET),
 6: ('fire forge', 'cobble', 14, '0a0608 160c0e 24161a 34222a 442e36 563c44 6a4c54 826068', '10080a 28161a 40242a 58343a 74484a 9c6a62', 'brazier', 'f', EMBER),
 7: ('frozen vault', 'cobble', 14, '0e1e30 1c3450 2e4e70 44698c 5e86a6 7ea4be a4c4d6 d0e6ee', '12263c 28486a 446c90 6892b2 94b8d0 d8eef6', 'crystal', 'c', ICE),
 8: ('cursed wood', 'grass', 0, '04100e 0a1c18 12302a 1c4436 285642 3a6a4c 54805a 789a70 9cb888', '0a1210 1a2620 2c3c30 425440 5c6e54 84947a', 'wisp', 'v', VIOLET),
 9: ('crimson gauntlet', 'cobble', 8, '12060a 220c12 38141c 4e1e28 642a34 7a3842 904a52 a86068', '180a0e 361820 542630 703842 8c4e54 b47874', 'brazier', 'f', EMBER),
 10: ('dragon throne', 'cobble', 20, '0a080c 16121a 26202a 382f38 4a3e44 5e4e50 746258 a08860', '100c12 2a222a 44383e 604e50 806a60 c0a068', 'gold', 'f', EMBER),
}


def ground(n, kind, rh, rows):
    grounds.tile(f't_dungeon_{n}', kind, rows, 96, n * 13, rh or 8); im = kit.im; px = im.load(); random.seed(n)
    if n == 6:                                                                    # fire under the flagstones
        for _ in range(9):
            x, y = R(6, 80), R(6, 88)
            for i in range(R(8, 16)): x += pick((1, 1, 0)); y += pick((-1, 0, 1)); y %= 96; px[x % 96, y] = pick(((255, 200, 90, 255), (244, 136, 42, 255), (208, 72, 26, 255)))
    if n == 10:                                                                   # brass set into the floor
        for q in (0, 48):
            for i in range(-5, 6): px[(24 + i) % 96, (q + 24 + abs(i) - 5) % 96] = (184, 134, 52, 255); px[(24 + i) % 96, (q + 24 - abs(i) + 5) % 96] = (138, 90, 32, 255)


def wall(n, cols):
    for v in range(2):
        begin(24, 33); random.seed(n * 10 + v); b(0, 0, 24, 9, cols[2]); masonry(0, 0, 24, 9, [cols[1], cols[2], cols[3], cols[4], cols[5], cols[5]], 9, 9, 14); b(0, 8, 24, 1, cols[0])
        if n in (3, 5, 8):                                                        # raw rock in the caves
            for y in range(9, 33):
                for x in range(24): k = 3.4 - (y - 9) / 9 + 1.3 * math.sin(x * .9 + v * 2 + math.sin(y * .5)) * .7 + random.random() * .8; b(x, y, 1, 1, cols[max(0, min(5, round(k)))])
            if n == 3 and v: b(3, 8, 4, 25, BARK[0]); b(4, 8, 2, 25, BARK[3]); b(17, 8, 4, 25, BARK[0]); b(18, 8, 2, 25, BARK[2]); b(0, 9, 24, 4, BARK[0]); b(0, 9, 24, 2, BARK[3])
            if n == 5: [poly([(x, 30), (x + 2, 30 - h), (x + 4, 30)], pick(('55bce6', '9c60e8'))) or b(x + 1, 30 - h + 3, 1, h - 5, 'd4f4ff') for x, h in ((3 + v * 9, 9), (6 + v * 8, 13), (10 + v * 7, 7))]
            if n == 8: [l([(x, 8), (x + R(-2, 2), 8 + R(8, 20))], LEAF['deep'][R(2, 4)], 2) for x in range(2, 23, 4)]
        else: masonry(0, 9, 24, 24, cols, 6 if n != 4 else 8, 7, 13)
        if n == 1: [b(R(0, 20), R(8, 30), R(2, 5), 1, LEAF['green'][R(2, 4)]) for _ in range(9)]
        if n == 2: [b(x, 9, 1, R(5, 20), '4c7c70') for x in range(1 + v, 24, 5)]
        if n == 4 and v: b(5, 14, 14, 12, '1a120c'); [part(E(x, 21, 3.4, 3.6), BONE, 3.4) or dot(x - 1, 20, '1a120c', 1, 2) or dot(x + 1, 20, '1a120c', 1, 2) for x in (9, 16)]
        if n == 7: [poly([(x, 8), (x + 3, 8), (x + 1, 8 + h)], 'd4ecf4') for x, h in ((1, 9), (6, 14), (11, 7), (16, 12), (20, 8))]; b(0, 0, 24, 3, 'f0faff')
        if n == 9 and v: b(6, 9, 12, 17, '3a0a12'); b(7, 9, 10, 15, 'a82a34'); poly([(7, 24), (12, 21), (17, 24)], '3a0a12'); b(11, 12, 2, 8, 'e8b040'); b(9, 14, 6, 2, 'e8b040')
        if n == 10: b(0, 8, 24, 2, 'c2822a'); b(0, 8, 24, 1, 'f9d56c'); v and (b(9, 10, 6, 23, '8a4f16') or b(10, 10, 2, 23, 'e8b040'))
        for i in range(5): glaze(0, 28 + i, 24, 1, '02020a' + '%02x' % (40 + i * 34))
        keep(f'd_wall{"b" if v else ""}_{n}', 12, 12)
    begin(24, 24); random.seed(n); low = [dark(q, .55) for q in cols]; masonry(0, 0, 24, 24, [low[0], low[0], low[1], low[1], low[2], low[2]], 12, 10, 15); keep(f'd_walltop_{n}', 12, 12)


def flame(x, y, s, f, cols):
    for k, (w, h) in enumerate(((4, 9), (3, 7), (2, 4.6), (1, 2.6))): poly([(x - w * s, y), (x - w * s * .8, y - h * s * .5), (x + (f - 1) * s, y - h * s * (1.1 + .12 * f)), (x + w * s * .8, y - h * s * .45), (x + w * s, y)], cols[2 + k]); o(x, y - s, w * s * .9, 1.4 * s, cols[2 + k])


def lights(n, how, kind):
    col = {'f': EMBER, 'l': EMBER, 'g': GREEN, 'c': CYAN, 'v': VIOLET}[kind]
    for f in range(3):
        begin(22, 36)
        if how == 'torch': b(9, 17, 5, 14, BARK[0]); b(10, 17, 2, 13, BARK[3]); b(7, 20, 9, 3, STEEL[0]); b(8, 20, 7, 1, STEEL[2]); flame(11, 17, 1.2, f, col); lamp(11, 11, 74, kind)
        elif how == 'lantern': l([(11, 4), (11, 11)], STEEL[1], 2); b(6, 11, 11, 15, STEEL[0]); b(7, 13, 9, 11, col[2]); b(8, 14, 7, 9, col[3 + f % 2]); b(10, 16, 3, 5, col[5]); b(5, 10, 13, 3, GOLD[1]); b(5, 24, 13, 3, GOLD[1]); b(6, 10, 9, 1, GOLD[4]); lamp(11, 18, 84, kind)
        elif how == 'candles':
            b(2, 26, 18, 3, GOLD[1]); b(2, 26, 18, 1, GOLD[4])
            for i, x in enumerate((5, 11, 17)): h = (9, 13, 7)[i]; b(x - 2, 26 - h, 4, h, 'a08c68'); b(x - 2, 26 - h, 2, h, 'f2e8cc'); flame(x, 26 - h, .5, (f + i) % 3, col)
            lamp(11, 12, 80, kind)
        elif how == 'crystal':
            for x, h, w in ((6, 14, 3), (15, 16, 3), (11, 23, 4)): poly([(x - w, 31), (x - w, 31 - h * .7), (x, 31 - h), (x + w, 31 - h * .7), (x + w, 31)], col[0]); poly([(x - w + 1, 30), (x - w + 1, 31 - h * .7), (x, 33 - h), (x, 30)], col[4 if f != 1 else 5]); poly([(x, 30), (x, 33 - h), (x + w - 1, 31 - h * .7), (x + w - 1, 30)], col[2 + f % 2])
            lamp(11, 18, 88, kind)
        elif how == 'wisp': y = 14 + (0, 1, 2)[f]; o(11, y, 6, 7, col[1]); o(11, y, 5, 6, col[2]); o(11, y + 1, 3, 4, col[4]); o(10, y, 1.5, 2, 'ffffff'); poly([(7, y - 3), (11, y - 12), (13, y - 4)], col[2]); lamp(11, y, 88, kind)
        else:
            m = GOLD if how == 'gold' else STEEL; part(P((3, 19), (19, 19), (16, 26), (6, 26)), m, 3.1); b(9, 26, 4, 7, m[1]); b(9, 26, 2, 7, m[3]); b(6, 32, 10, 2, m[2]); b(2, 18, 18, 2, m[4]); flame(11, 18, 1.6, f, col); lamp(11, 11, 80, kind)
        keep(f'd_light_{n}-{f}', 11, 22)


# ---- litter on the floor --------------------------------------------------------------------------------------
def moss(cols):
    for _ in range(70): t = random.random() * math.tau; q = random.random() ** .6; b(17 + 14 * q * math.cos(t), 11 + 8 * q * math.sin(t), R(1, 3), 1, pick(cols))


def crack(cols):
    x, y = 4, 11
    for i in range(24): x += 1; y += pick((-1, 0, 0, 1)); b(x, y, 1, 2, cols[0]); b(x, y, 1, 1, cols[1]); (i % 7 == 3) and l([(x, y), (x + R(-3, 4), y + pick((-5, 5)))], cols[0])


def rubble(cols):
    for i, (x, y, q) in enumerate(((9, 13, 5), (18, 10, 4), (24, 15, 3), (15, 17, 2.6), (28, 9, 2))): boulder(x, y, q, q * .75, i + R(0, 9), [dark(cols[0], .3), *cols], moss=False)


def puddle(cols):
    o(17, 12, 15, 8, cols[0]); o(17, 12, 14, 7, cols[1]); o(16, 12, 10, 4.6, cols[2]); b(8, 9, 6, 1, cols[4]); b(20, 14, 5, 1, cols[3]); b(12, 12, 2, 1, cols[5])


def bones(skulls=1):
    for x, y, a in ((8, 14, 1), (22, 8, -1), (24, 16, 1)): l([(x, y), (x + 8, y + 3 * a)], BONE[0], 4); l([(x, y), (x + 8, y + 3 * a)], BONE[3], 2); [o(p, q, 1.6, 1.6, BONE[4]) for p, q in ((x, y), (x + 8, y + 3 * a))]
    for i in range(skulls): x, y = ((14, 8), (22, 12), (8, 12))[i]; part(E(x, y, 5, 4.6) | Q(x - 2, y + 3, 5, 4), BONE, 3.5); dot(x - 2, y, '1a100c', 2, 2); dot(x + 2, y, '1a100c', 2, 2); dot(x, y + 3, '3a2a20')


def crystals(cols, kind):
    for x, h, w in ((8, 9, 2), (24, 11, 3), (14, 16, 3), (19, 12, 2)): poly([(x - w, 21), (x - w, 21 - h * .7), (x, 21 - h), (x + w, 21 - h * .7), (x + w, 21)], cols[1]); poly([(x - w + 1, 20), (x - w + 1, 21 - h * .7), (x, 22 - h), (x, 20)], cols[4]); b(x - w + 1, 21 - h * .6, 1, h * .4, cols[5])
    lamp(16, 12, 40, kind)


def mushrooms(cols, kind):
    for x, y, q in ((8, 14, 4), (24, 15, 4), (16, 9, 6)): b(x - 1, y, 3, 7, 'c8bcc8'); b(x + 1, y, 1, 7, '8a7a90'); part(E(x, y, q, q * .7) - Q(0, y + 1, 40, 20), cols, 3.4); dot(x - q // 2, y - 2, cols[5], 2, 1); dot(x + 1, y - 1, cols[5])
    lamp(16, 10, 40, kind)


def candles():
    for i, (x, h) in enumerate(((9, 8), (16, 12), (23, 6))): o(x, 19, 4, 2, 'b8a88c'); b(x - 2, 19 - h, 4, h, 'a08c68'); b(x - 2, 19 - h, 2, h, 'f2e8cc'); flame(x, 19 - h, .5, 1, EMBER)
    lamp(16, 9, 46, 'l')


def coins(gems=False):
    for _ in range(26): t = random.random() * math.tau; q = random.random() ** .7; x, y = 17 + 13 * q * math.cos(t), 13 + 6 * q * math.sin(t); b(x, y, 3, 2, GOLD[1]); b(x, y - 1, 3, 2, pick(GOLD[3:5])); b(x, y - 1, 1, 1, GOLD[5])
    if gems: [dot(x, y, c_, 3, 3) or dot(x, y, 'ffffff') for x, y, c_ in ((10, 11, '55bce6'), (21, 9, 'e04a5a'), (17, 15, '5cc452'))]


def planks():
    for i, y in enumerate((6, 12, 18)): b(3 + i, y, 28, 5, BARK[0]); b(4 + i, y, 26, 4, BARK[2 + i % 2]); b(4 + i, y, 26, 1, BARK[4]); dot(6 + i, y + 2, STEEL[3]); dot(26 + i, y + 2, STEEL[3])


def snow():
    for x, y, a, e in ((14, 13, 12, 6), (22, 10, 9, 5), (10, 9, 6, 3)): o(x, y + 1, a, e, '7ea4be'); o(x, y, a, e, 'd4ecf4'); o(x - 2, y - 1, a * .7, e * .6, 'ffffff')


def sword(cols=STEEL):
    part(P((4, 8), (22, 14), (22, 17), (3, 11)), cols, 3.2, 1, .8); l([(23, 11), (20, 20)], GOLD[2], 3); l([(23, 11), (20, 20)], GOLD[4], 1); l([(23, 16), (29, 18)], BARK[2], 3)


def rug(cols):
    part(P((2, 3), (32, 3), (32, 21), (22, 21), (19, 18), (13, 21), (2, 21)), cols, 3.0, .7, .8); kit.d.rectangle((5, 6, 29, 17), outline='#' + GOLD[2])


def roots():
    for _ in range(5): x, y = R(4, 28), R(4, 18); pts = [(x, y)]; [pts.append((pts[-1][0] + R(-5, 7), pts[-1][1] + R(-3, 4))) for _ in range(4)]; l(pts, BARK[0], 3); l(pts, BARK[3], 1)


LITTER = {
 1: (lambda: moss(LEAF['green'][1:5]), lambda: crack(['100e16', '26222c']), lambda: rubble(MASON), lambda: bones(1)),
 2: (lambda: puddle(r('0a2a2a 14484a 1e6462 3a9484 8ae0c0 e0fff0')), lambda: moss(LEAF['deep'][1:6]), lambda: bones(1), lambda: puddle(r('0a2a2a 14484a 1e6462 3a9484 8ae0c0 e0fff0'))),
 3: (planks, lambda: rubble(r('3c261a 583a28 745038 906a4a b48c66 d8b088')), lambda: coins(), lambda: crack(['1c100c', '3a2216'])),
 4: (lambda: bones(3), candles, lambda: bones(2), lambda: crack(['2a2018', '4c3c2c'])),
 5: (lambda: crystals(CYAN, 'c'), lambda: crystals(VIOLET, 'v'), lambda: crack(['2f8cc0', '9ce6fa']), lambda: rubble(r('281e54 3e3078 544498 7060b4 9c8cd8 c8bcf4'))),
 6: (lambda: (crack(['d0481a', 'ffc85a']), lamp(16, 11, 40, 'f')), lambda: rubble(r('28161a 40242a 58343a 74484a 9c6a62 c09080')), lambda: (rubble(r('3a0c0a 8a2410 d0481a f4882a ffc85a fff4c0')), lamp(16, 12, 40, 'f')), lambda: sword()),
 7: (snow, lambda: crystals(ICE, 'c'), snow, lambda: crack(['a4c4d6', 'ffffff'])),
 8: (lambda: mushrooms(VIOLET, 'v'), roots, lambda: moss(LEAF['deep'][2:6]), lambda: mushrooms(GREEN, 'g')),
 9: (lambda: rug('8a2430'), lambda: sword(), lambda: bones(1), lambda: rubble(r('361820 542630 703842 8c4e54 b47874 d8a098'))),
 10: (lambda: coins(True), lambda: rug('6a1a28'), lambda: coins(), lambda: sword(GOLD)),
}


def liquid(name, cols, kind):
    for f in range(2):
        begin(24, 24); random.seed(11)
        for y in range(24):
            for x in range(24):
                v = 2.6 + 1.1 * math.sin(x * math.pi / 6 + math.sin(y * math.pi / 6) * 1.4 + f * 1.6) + .9 * math.cos(y * math.pi / 6 - f * 1.2) + random.random() * .5; b(x, y, 1, 1, cols[max(1, min(5, round(v)))])
        for _ in range(5): x, y = R(3, 19), R(3, 19); o(x, y + f, 2, 1.4, cols[1]); b(x - 1, y - 1 + f, 2, 1, cols[5])
        lamp(12, 12, 22, kind); keep(f'{name}-{f}', 12, 12)


def dead_tree(name, bark, leaf, kind):
    begin(44, 56); g = 52; shade(22, g, 13, 3)
    for i in range(24): y = g - i; w = 4 + max(0, 6 - i) * .8; b(22 - w, y, w * 2, 1, bark[1]); b(22 - w, y, 2, 1, bark[4]); b(22 - w + 2, y, w * .7, 1, bark[3]); b(22 + w - 2, y, 2, 1, bark[0])
    for pts in ([(20, 30), (12, 22), (9, 10)], [(23, 30), (32, 20), (36, 9)], [(21, 30), (22, 16), (18, 4)], [(14, 24), (5, 20)], [(30, 22), (40, 22)], [(22, 18), (28, 8)]): l(pts, bark[0], 5); l(pts, bark[2], 3); l([(x - 1, y) for x, y in pts], bark[4], 1)
    for x, y in ((9, 10), (36, 9), (18, 5), (5, 20), (40, 22), (28, 8), (22, 13)): [b(x + R(-6, 5), y + R(-4, 4), R(2, 3), 1, pick(leaf)) for _ in range(20)]
    part(E(22, 38, 3.4, 4.4), '140a18', 2); [dot(x, 36, tones('c8a0ff')[4], 1, 2) for x in (20, 24)]; lamp(22, 37, 26, kind); keep(name, 22, g + 1)


def furniture():
    """Chest, spikes, stairs, portals and the boss gate, shared by every floor."""
    begin(28, 26); shade(14, 23, 12, 2); part(Q(2, 10, 24, 13), BARK, 3.0, .6, .5, lambda x, y: -1.2 if y % 4 == 0 else 0); part((E(14, 10, 12, 7) - Q(0, 11, 30, 20)), BARK, 3.5, .9, .8, lambda x, y: -1 if y % 3 == 0 else 0)
    for x in (4, 21): part(Q(x, 4, 4, 19), GOLD, 3.3, .8, .4)
    part(Q(2, 10, 24, 3), GOLD, 3.0, .6, .4); part(Q(11, 9, 6, 7), GOLD, 3.9); dot(13, 11, '2a1408', 2, 3); dot(6, 6, 'fff6c8', 2, 1); lamp(14, 12, 22, 'l'); keep('d_chest', 14, 24)
    # emptied: the lid thrown back, its lining and a dark, bare inside
    begin(28, 26); shade(14, 23, 12, 2); part(Q(3, 1, 22, 9), BARK, 1.4, .5, .4, lambda x, y: -1 if x % 4 == 0 else 0); b(5, 3, 18, 6, '4a1c26'); b(5, 3, 18, 1, '6e2c36'); b(6, 8, 16, 1, '30101a')
    for x in (4, 21): part(Q(x, 1, 3, 9), GOLD, 2.6, .7, .4)
    part(Q(2, 9, 24, 14), BARK, 3.0, .6, .5, lambda x, y: -1.2 if y % 4 == 0 else 0); b(4, 10, 20, 4, '0c0608'); b(4, 10, 20, 1, '1e1014'); b(5, 13, 18, 1, '2a171a')
    for x in (4, 21): part(Q(x, 14, 4, 9), GOLD, 3.3, .8, .4)
    part(Q(2, 14, 24, 2), GOLD, 3.0, .6, .4); part(Q(11, 14, 6, 5), GOLD, 3.9); dot(13, 16, '2a1408', 2, 2); dot(6, 14, 'fff6c8', 2, 1); keep('d_chest_open', 14, 24)
    begin(24, 24); b(1, 1, 22, 22, '0a080e'); b(2, 2, 20, 20, '1c1822'); [b(2, y, 20, 1, '2c2634') for y in (8, 15)]
    for x, y in [(6, 11), (12, 9), (18, 11), (6, 20), (12, 19), (18, 20)]: poly([(x - 3, y), (x, y - 9), (x + 3, y)], STEEL[0]); poly([(x - 2, y), (x, y - 8), (x, y)], STEEL[4]); poly([(x, y), (x, y - 8), (x + 2, y)], STEEL[2]); b(x, y - 8, 1, 2, 'ffffff')
    keep('d_spikes', 12, 12)
    for name, cols, kind in (('d_portal_off', ('17161f', '262532', '3a394a', '4e4d60', '66667a'), None), ('d_portal_on', ('0c1a4a', '2440a0', '3f80e0', '74c8ff', 'e8fcff'), 'c')):
        for f in range(1 if kind is None else 2):
            begin(38, 46); shade(19, 43, 16, 3)
            for y in range(4, 41):
                for x in range(4, 34):
                    u, v = (x - 19) / 11.5, (y - 22) / 16.5; q = u * u + v * v
                    if q <= 1: t = math.atan2(v, u) + q * 5 + f * .8; b(x, y, 1, 1, cols[max(0, min(4, round(3.9 - q * 3.4 + math.sin(t * 3) * .9)))])
            ring = {(x, y) for x in range(38) for y in range(46) if 1 < ((x - 19) / 11.5) ** 2 + ((y - 22) / 16.5) ** 2 <= 1.9}
            part(ring, MASON, 3.1, .9, .9, lambda x, y: -1.6 if int((math.atan2(y - 22, x - 19) + 7) * 4.2) % 2 == 0 and (x + y) % 3 == 0 else 0); part(Q(3, 38, 32, 6), MASON, 3.2, .8, .6, lambda x, y: -1.3 if x % 8 == 3 else 0)
            for i in range(6): t = i * math.pi / 3 + .5; dot(19 + 13.4 * math.cos(t) - 1, 22 + 19 * math.sin(t) - 1, cols[3], 2, 2)
            if kind: lamp(19, 22, 96, kind)
            keep(name if kind is None else f'{name}-{f}', 19, 43)
    for name, up in (('d_stairs', False), ('d_stairs_up', True)):
        begin(30, 32); b(0, 0, 30, 32, MASON[0]); masonry(1, 1, 28, 30, MASON, 6, 6, 9)
        for i in range(6): t = (5 - i) / 5 if up else i / 5; a = 5 + (i if not up else 0) * .6; w = 20 - (i if not up else 0) * 1.2; q = mix('b8a88c', 'fff0b8' if up else '0c0a12', t * (.75 if up else .95)); b(a, 4 + i * 4, w, 4, q); b(a, 4 + i * 4, w, 1, light(q, .25)); b(a, 7 + i * 4, w, 1, dark(q, .5))
        if up: lamp(15, 8, 60, 'l')
        keep(name, 15, 16)
    begin(58, 50); shade(29, 47, 26, 2); masonry(1, 5, 56, 43, MASON, 7, 9, 14); part(E(29, 24, 21, 20) | Q(8, 24, 43, 24), MASON, 3.9, .7, .7, lambda x, y: -1.4 if int((math.atan2(y - 24, x - 29) + 7) * 4) % 2 == 0 and y < 26 else 0)
    door = E(29, 24, 17, 16) | Q(12, 24, 35, 24); part(door, r('1a060a 4a141c 7a2028 a03034 c4504a e88870'), 3.0, .9, .9, lambda x, y: -1.5 if (x - 29) % 6 == 0 else 0); b(29, 9, 1, 39, '14060a')
    for y in (20, 38): part({q for q in Q(12, y, 35, 4) if q in door}, STEEL, 2.9); [dot(x, y + 1, STEEL[5]) for x in range(15, 46, 6)]
    part(E(29, 29, 7, 6.4) | Q(25, 33, 9, 5), BONE, 3.6); [part(P((29 + d * 5, 25), (29 + d * 13, 22), (29 + d * 14, 14), (29 + d * 9, 20)), BONE, 3.3) for d in (-1, 1)]; [dot(x, 28, '14060a', 3, 3) or dot(x, 29, 'ff6a3a', 2, 1) for x in (25, 31)]; [dot(x, 36, '3a2a20', 1, 2) for x in (27, 29, 31)]
    lamp(29, 28, 60, 'f'); keep('d_bossdoor', 29, 48)


def make_dungeon():
    furniture()
    for n, (_, kind, rh, floor, face, how, light_, pool) in FLOORS.items():
        ground(n, kind, rh, grounds.ramp(floor)); wall(n, r(face)); lights(n, how, light_); liquid(f'd_lava_{n}', pool, {id(EMBER): 'f', id(GREEN): 'g', id(VIOLET): 'v', id(ICE): 'c'}[id(pool)])
        for k, paint in enumerate(LITTER[n]): begin(34, 24); random.seed(n * 7 + k); paint(); keep(f'd_litter_{n}_{k}', 17, 12)
    dead_tree('d_tree', BARK, LEAF['deep'][2:6], 'v'); dead_tree('d_tree_8', r('0c0a12 221a2a 3a2e42 54445a 7a6880'), VIOLET[1:5], 'v')
