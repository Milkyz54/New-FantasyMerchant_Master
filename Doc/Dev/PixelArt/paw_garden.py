"""Trees, gardens, lamps, stalls and boats of Pawprint Harbor: the leaves, the oak and the stone of the main town, cut by cats.

    python3 paw_garden.py [out.png [name ...]]     a look at them
"""
import math, random, sys
from PIL import Image, ImageDraw
from clay import noise
from tudor import *
from tudor import GLOW
from leaves import BARK, LEAF, PALE, canopy, pine, trunk
import kit, paw_cats as cats
from paw_houses import BLUSH, IRON, MOON, ROPE, ball_, crescent, ear, eye, guest, little_fish, net, nose, print_, sign, whiskers, fish_sign, yarn_sign, look

PINKS = ['ffffff', 'ffd2d8', 'f27c8c']; SUNNY = ['fff9ce', 'ffd45c', 'ffffff']; MAUVE = ['d8a8f0', 'ffffff', 'b8c8ff']


# ---- trees -----------------------------------------------------------------------------------------------------------------------------
def tips(x, y, r, cols, bloom=None, gap=.62, h=1.0):
    """Two ears of leaves on a crown whose middle is x, y."""
    for s in (-1, 1):
        a, e = x + s * r * gap, y - r * .55; canopy([(a + s * r * .05 * k, e - r * .20 * k * h, r * (.40 - .075 * k)) for k in range(5)], cols, bloom)


def trees():
    big = [(48, 40, 20), (30, 52, 17), (66, 52, 17), (48, 62, 20), (35, 37, 13), (62, 36, 13), (21, 62, 10), (75, 62, 10)]
    for i, (cols, bloom, ears_) in enumerate([('green', None, True), ('rose', ['ffffff', 'ffd7e2'], True), ('deep', ['fff9ce', 'ffffff'], False), ('lime', ['ffd051'], True), ('gold', None, False)]):
        begin(98, 118); g = 112; trunk(48, g, 40, 11); shade(48, g, 28, 4)
        if ears_: tips(48, 40, 27, LEAF[cols], bloom)
        canopy(big, LEAF[cols], bloom); keep(f'pt_tree{i}', 48, g)
    # young ones, clipped into the head of a cat
    for i, (cols, bloom) in enumerate((('green', None), ('deep', PINKS))):
        begin(52, 74); g = 69; trunk(26, g, 24, 5); shade(26, g, 16, 3); tips(26, 27, 17, LEAF[cols], bloom); canopy([(26, 30, 14), (17, 33, 10), (35, 33, 10), (26, 38, 11)], LEAF[cols], bloom); [o(26 + a, 31, 2, 2.4, 'ffd45c') or b(26 + a, 29, 1, 4, OAK[0]) for a in (-7, 6)]; b(25, 36, 3, 2, 'f0909c'); keep(f'pt_clip{i}', 26, g)
    begin(104, 112); g = 106; trunk(52, g, 54, 11); shade(52, g, 28, 4); canopy([(52, 28, 21), (32, 37, 17), (72, 37, 17), (19, 48, 11), (85, 48, 11)], LEAF['deep'])
    for i in range(38):
        x = 7 + i * 2.4 + R(-1, 1); y = 40 + abs(x - 52) * .12 + R(-3, 3); n = R(20, 40) - abs(x - 52) * .1
        if abs(x - 52) < 8: n *= .45
        l([(x, y), (x + R(-1, 1), y + n)], LEAF['deep'][0], 3); l([(x, y), (x + R(-1, 1), y + n - 1)], pick(LEAF['deep'][2:5]), 2)
        for k in range(int(n / 5)): b(x - 1 + k % 2 * 2, y + k * 5, 2, 1, LEAF['deep'][5])
    for x, y, c_ in ((20, 78, 'd05a6c'), (38, 88, 'e8b44c'), (68, 86, '58ac9c'), (86, 76, '9a82d4')): l([(x, y - 22), (x, y)], ROPE[4]); ball_(x, y + 4, 5, c_)
    keep('pt_willow', 52, g)
    begin(56, 92); g = 88; trunk(28, g, 50, 6, PALE); [b(25 + y % 3, y, 3, 1, ink) for y in (78, 70, 63, 57)]; canopy([(28, 22, 15), (16, 35, 12), (40, 35, 12), (28, 44, 15)], LEAF['lime']); shade(28, g, 15, 3); keep('pt_birch', 28, g)
    for i, h in enumerate((84, 68)): begin(60, 96); pine(30, 91, h, 26); shade(30, 91, 18, 3); keep(f'pt_pine{i}', 30, 91)
    begin(66, 84); g = 78; trunk(33, g, 28, 8); shade(33, g, 22, 4); canopy([(33, 26, 16), (20, 36, 13), (47, 36, 13), (33, 42, 15)], LEAF['green'])     # sprats grow on it, in this town
    for x, y, c_ in ((20, 32, 'd87a3c'), (34, 24, '5c88b4'), (46, 34, 'e8b44c'), (28, 44, 'd87a3c'), (41, 46, '5c88b4')): little_fish(x, y, c_, 1 if x % 3 else -1)
    keep('pt_fishtree', 33, g)


def topiary():
    """Box trees with a tail."""
    G_ = LEAF['green']
    begin(60, 84); g = 78; b(12, g - 11, 34, 12, OAK[0]); Face((13, g - 10), (1, 0), (0, 1)).paint(32, 10, boards(OAK, 32, 10, 0, 6, False, 4)); b(12, g - 11, 34, 2, OAK[5]); shade(30, g + 1, 24, 4)
    canopy([(46, g - 18, 6), (51, g - 25, 5), (52, g - 33, 4.6), (49, g - 40, 4)], G_); canopy([(29, g - 20, 13), (28, g - 30, 11), (20, g - 16, 7), (38, g - 16, 7)], G_); tips(28, g - 46, 13, G_, h=1.1); canopy([(28, g - 46, 11), (22, g - 44, 8), (34, g - 44, 8)], G_)
    [o(28 + a, g - 47, 2, 2.4, 'ffd45c') or b(28 + a, g - 49, 1, 4, OAK[0]) for a in (-6, 5)]; b(27, g - 42, 3, 2, 'f0909c'); [l([(28 + s * 7, g - 41 + i * 2), (28 + s * 16, g - 43 + i * 4)], 'e8f0c0') for s in (-1, 1) for i in range(2)]; keep('pt_topcat', 29, g)
    begin(64, 62); g = 56; b(16, g - 10, 30, 11, OAK[0]); Face((17, g - 9), (1, 0), (0, 1)).paint(28, 9, boards(OAK, 28, 9, 0, 6, False, 5)); b(16, g - 10, 30, 2, OAK[5]); trunk(31, g - 9, 9, 4); shade(31, g + 1, 22, 4)
    canopy([(31, 26, 12), (19, 26, 9), (42, 26, 8), (11, 27, 6)], G_); canopy([(56, 17, 6), (56, 36, 6), (51, 27, 5)], G_); canopy([(30, 13, 5)], G_); o(15, 24, 2, 2, 'ffffff'); b(15, 24, 1, 1, OAK[0]); [b(27 + i * 6, 22 + i % 2 * 5, 3, 1, G_[6]) for i in range(4)]; keep('pt_topfish', 31, g)
    begin(50, 40); g = 35; shade(25, g, 20, 3); tips(25, 24, 14, G_); canopy([(25, 24, 11), (16, 27, 8), (34, 27, 8)], G_, PINKS); keep('pt_bush0', 25, g)
    begin(44, 34); g = 29; shade(22, g, 18, 3); canopy([(14, 19, 9), (30, 19, 9), (22, 14, 10)], LEAF['deep'], ['ffd45c', 'fff9ce']); keep('pt_bush1', 22, g)


# ---- what grows low --------------------------------------------------------------------------------------------------------------------
def stems(x0, x1, y, h, n, cols=None):
    for _ in range(n): x = R(int(x0), int(x1)); l([(x, y + R(-2, 2)), (x + R(-2, 2), y - R(int(h * .5), int(h)))], pick(cols or LEAF['green'][1:5]))


def blossom(x, y, c_, big=False):
    if big: o(x, y, 3, 2.6, dark(c_, .4)); o(x, y - .5, 2.2, 1.9, c_); b(x - 1, y - 2, 2, 1, light(c_, .6)); b(x, y, 1, 1, 'ffe07a')
    else: b(x - 1, y, 3, 1, c_); b(x, y - 1, 1, 3, c_); b(x, y, 1, 1, 'fff3b0')


def beds():
    # a bed in the shape of a paw, lying in the lawn
    begin(130, 116); spots = [(65, 78, 34, 25, PINKS), (24, 50, 13, 15, SUNNY), (49, 30, 13, 16, MAUVE), (81, 30, 13, 16, SUNNY), (106, 50, 13, 15, MAUVE)]
    for x, y, w, h, cs in spots:
        o(x, y + 1, w + 4, h + 4, ROCK[0]); [o(x + (w + 2) * math.cos(t), y + (h + 2) * math.sin(t), 3, 2.6, ROCK[1]) or o(x + (w + 2) * math.cos(t) - .5, y + (h + 2) * math.sin(t) - .6, 2.3, 1.9, ROCK[3 + (i * 7) % 3]) for i, t in enumerate(q * math.tau / round((w + h) * .62) for q in range(round((w + h) * .62)))]
        o(x, y, w, h, '3a2216'); o(x, y - 1, w - 1, h - 1, '4e3020'); n = int(w * h * .16)
        for _ in range(n * 2):
            t = random.random() * math.tau; q = math.sqrt(random.random()) * .92; a, e = x + w * q * math.cos(t), y + h * q * math.sin(t); l([(a, e + 2), (a + R(-2, 2), e - R(1, 5))], pick(LEAF['green'][2:6]))
        for _, a, e in sorted((e, a, e) for a, e in ((x + w * math.sqrt(u) * .88 * math.cos(v), y + h * math.sqrt(u) * .86 * math.sin(v) - 3) for u, v in ((random.random(), random.random() * math.tau) for _ in range(n)))): blossom(a, e, pick(cs), random.random() < .55)
    keep('pt_flatpaw', 65, 62)
    # a crescent of tulips in a low wall
    begin(120, 64); g = 58
    for grow, c_ in ((4, ROCK[0]), (3, ROCK[3]), (0, '3a2216')): kit.d.chord((8 - grow, 8 - grow, 112 + grow, 78 + grow), 180, 360, fill='#' + c_)
    kit.d.ellipse((30, 26, 90, 90), fill=(0, 0, 0, 0)); kit.d.rectangle((0, 47, 120, 64), fill=(0, 0, 0, 0)); px = kit.im.load()
    pts = [(x, y) for x in range(10, 110, 3) for y in range(12, 46, 3) if px[x, y][:3] == (0x3a, 0x22, 0x16)]
    for x, y in pts: l([(x, y + 1), (x + R(-1, 1), y - 4)], pick(LEAF['green'][2:5]))
    for i, (x, y) in enumerate(sorted(pts, key=lambda p: p[1])):
        if (x * 7 + y * 3) % 4 != 3: c_ = ('f27c8c', 'ffd45c', 'ffffff')[(x // 12) % 3]; b(x - 1, y - 7, 3, 3, dark(c_, .3)); b(x - 1, y - 7, 2, 2, c_); b(x - 1, y - 8, 1, 1, c_); b(x + 1, y - 8, 1, 1, c_)
    keep('pt_flatmoon', 60, 30)
    for i, cs in enumerate((PINKS, SUNNY, MAUVE)):
        begin(54, 34); g = 30; b(3, g - 9, 48, 10, OAK[0]); Face((4, g - 8), (1, 0), (0, 1)).paint(46, 8, boards(OAK, 46, 8, 0, 4, True, i)); b(3, g - 10, 48, 2, OAK[5]); [ (poly([(x - 3, g - 9), (x, g - 15), (x + 3, g - 9)], OAK[4])) for x in (6, 48)]; stems(5, 48, g - 9, 12, 60)
        for x in range(6, 50, 4): blossom(x, g - 12 - R(0, 8), pick(cs), True)
        print_(27, g - 4, 1.2, 'f0c860'); keep('pt_box%d' % i, 27, g)
    for i, cs in enumerate((PINKS, SUNNY, MAUVE)):
        begin(40, 28); stems(4, 36, 24, 14, 46)
        for _ in range(9): blossom(R(5, 35), R(5, 18), pick(cs), random.random() < .5)
        keep('pt_flatbloom%d' % i, 20, 24)
    begin(36, 24)
    for s in (-1, 1):
        for k in range(5): x1 = 18 + s * (6 + k * 2.6); y1 = 4 + k * 3.4; l([(18, 21), (18 + s * (3 + k), 10 + k * 2), (x1, y1 + 3)], LEAF['green'][1], 2); l([(18, 20), (18 + s * (3 + k), 9 + k * 2), (x1, y1 + 2)], pick(LEAF['green'][3:6])); [b(18 + s * (3 + k + q * 2), 9 + k * 2 + q, 1, 3, LEAF['green'][5]) for q in range(3)]
    keep('pt_flatfern', 18, 22)
    for i, c_ in enumerate((('4a62b8', '7a94e4', 'c4d4ff'), ('7a4ab0', 'a87ae0', 'dcc4ff'), ('b84a80', 'e884ac', 'ffd0e4'))):                      # hydrangeas
        begin(46, 40); g = 35; shade(23, g, 19, 3); canopy([(13, 22, 10), (32, 22, 10), (23, 17, 11)], LEAF['deep'])
        for x, y in ((11, 18), (23, 12), (35, 18), (17, 26), (30, 27)):
            o(x, y, 5.4, 4.6, c_[0]); [b(x + a, y + e, 2, 2, c_[1 + ((a * 3 + e * 5) % 3 == 0 or (a < 0 and e < 0))]) for a in range(-4, 4, 2) for e in range(-3, 3, 2)]
        keep('pp_hydra%d' % i, 23, g)
    begin(46, 48); g = 43; shade(23, g, 14, 3); [b(23 + i, g - 15, 1, 15, tone_(OAK, 3 - i * .12 - (1.6 if (i + 11) % 5 == 0 else 0))) for i in range(-11, 12)]; b(11, g - 13, 24, 2, IRON[1]); b(11, g - 4, 24, 2, IRON[1]); stems(11, 35, g - 15, 24, 70); [b(x + e % 2, g - 24 - R(0, 12) + e * 2, 2, 2, pick(['b48ae0', 'd8b8ff'])) for x in range(12, 35, 4) for e in range(3)]; print_(23, g - 8, 1.2, 'e8c080'); keep('pp_catnip', 23, g)
    begin(30, 34); g = 30; stems(10, 20, g, 20, 14); [o(x, y, 3.4, 2.4, 'a8701c') or o(x, y - .6, 2.6, 1.7, 'ffd23c') for x, y in ((8, 12), (15, 7), (22, 11), (12, 17), (19, 18))]; keep('pp_tansy', 15, g)
    for k, (w, h, st) in enumerate([(38, 28, [(14, 15, 10), (27, 18, 7)]), (52, 40, [(21, 21, 16), (39, 27, 10)])]):
        from leaves import boulder
        begin(w, h); [boulder(x, y, r, r * .82, k * 5 + n) for n, (x, y, r) in enumerate(st)]; shade(w / 2, h - 3, w / 2 - 1, 3); keep(f'pt_rock{k}', w / 2, h - 2)


def tone_(R_, k): return '%02x%02x%02x' % tone(R_, k)[:3]


# ---- made of wood, iron and stone ------------------------------------------------------------------------------------------------------
def fences():
    begin(50, 34); g = 30
    for y in (g - 16, g - 7): b(0, y, 50, 4, OAK[0]); b(0, y, 50, 3, 'd8c8a4'); b(0, y, 50, 1, 'f8ecd0')
    for x in range(1, 49, 8):
        b(x, g - 22, 7, 23, OAK[0]); b(x + 1, g - 21, 5, 21, 'ece0c4'); b(x + 1, g - 21, 1, 21, 'fffaf0'); b(x + 5, g - 21, 1, 21, 'b8a684'); [poly([(x + a, g - 21), (x + a + (0 if a else 0), g - 27), (x + a + 2, g - 21)], OAK[0]) or b(x + a, g - 25, 1, 5, 'ece0c4') for a in (0, 5)]
    keep('pt_fence', 25, g)
    begin(40, 74); g = 69; shade(20, g, 12, 3); beam(20, 12, 20, g, 6)                                                    # a signpost, its boards are fishes
    for y, s, w in ((16, 1, 26), (28, -1, 24), (40, 1, 22)):
        x0 = 8 if s > 0 else 32; pts = [(x0, y - 5), (x0 + s * w * .8, y - 5), (x0 + s * w, y), (x0 + s * w * .8, y + 5), (x0, y + 5), (x0 - s * 6, y + 7), (x0 - s * 3, y), (x0 - s * 6, y - 7)]; poly(pts, OAK[0]); poly([(p + (1 if p < 20 else -1), q + (1 if q < y else -1)) for p, q in pts], OAK[4]); b(min(x0, x0 + s * w * .7) + 2, y - 1, 12, 1, OAK[1]); b(min(x0, x0 + s * w * .7) + 2, y + 1, 8, 1, OAK[1])
    print_(20, 8, 1.2, 'f0c860'); keep('pt_signpost', 20, g)
    begin(66, 62); g = 57; shade(33, g, 28, 3)                                                                              # the washing: socks, always four of them
    for x in (6, 60): beam(x, 8, x, g, 4); [poly([(x + a - 2, 9), (x + a, 3), (x + a + 2, 9)], OAK[4]) for a in (-1, 2)]
    l([(6, 14), (20, 18), (33, 19), (46, 18), (60, 14)], ROPE[4]); [(b(x, 18, 6, 11, dark(c_, .5)), b(x, 18, 5, 10, c_), b(x - 3, 26, 8, 5, dark(c_, .4)), b(x - 3, 26, 7, 4, c_), b(x, 18, 5, 2, 'ffffff')) for x, c_ in ((13, 'd05a6c'), (23, 'd05a6c'), (34, 'd05a6c'), (44, 'd05a6c'))]; keep('pt_washing', 33, g)


def lamps_():
    """An iron tail, and from its tip hangs a ball of yarn with a light in it."""
    for n, c_ in enumerate(('d8584c', '3f9c8c', '8a6cd0')):
        for f in range(3):
            begin(48, 92); g = 87; shade(18, g, 11, 3); o(18, g - 2, 8, 4, IRON[0]); o(18, g - 3, 7, 3, IRON[3]); pts = [(18, g - 3), (18, g - 44), (18.5, g - 56), (21, g - 66), (26, g - 72), (32, g - 73), (36, g - 69), (36, g - 63)]
            l(pts, IRON[0], 5); l(pts, IRON[2], 3); l([(p - 1, q) for p, q in pts[:5]], IRON[4]); b(14, g - 30, 9, 3, IRON[0]); b(14, g - 30, 9, 1, IRON[4]); [poly([(18 + s * 4 - 2, g - 43), (18 + s * 5, g - 50), (18 + s * 4 + 2, g - 43)], IRON[2]) for s in (-1, 1)]; o(18, g - 41, 5, 4, IRON[0]); o(18, g - 41, 4, 3, IRON[3]); [b(18 + a, g - 42, 1, 2, 'ffd45c') for a in (-2, 2)]
            x = 36 + (0, 1, -1)[f]; y = g - 52; l([(36, g - 63), (x, y - 8)], IRON[2]); ball_(x, y, 9, c_); o(x - 1, y, 5, 5, 'f6b444'); o(x - 1, y, 3.6, 3.6, 'ffe898'); o(x - 1.5, y - .5, 2, 2, 'fffbe0'); kit.d.arc((x - 8, y - 7, x + 8, y + 7), 200, 330, fill='#' + light(c_, .4)); kit.d.arc((x - 8, y - 5, x + 7, y + 9), 20, 130, fill='#' + dark(c_, .3)); l([(x + 5, y + 7), (x + 7, y + 12 + f), (x + 4, y + 16 + f)], light(c_, .2)); lamp(x, y, 60); keep('pp_yarn%d-%d' % (n, f), 18, g)


def bench():
    for f in range(2):
        begin(86, 52); g = 46; shade(43, g, 38, 4)
        for x in (12, 68): b(x, g - 13, 6, 14, OAK[0]); b(x + 1, g - 13, 4, 13, OAK[3]); b(x + 1, g - 13, 1, 13, OAK[5])
        BONE = 'f4e8cc'; beam(10, g - 33, 74, g - 33, 5, ['5a4a3a', '8a765c', 'b8a484', 'dccaa6', 'f0e4c6', 'fffaf0']); [b(x, g - 32, 4, 18, '5a4a3a') or b(x, g - 32, 3, 18, BONE) or b(x + 2, g - 32, 1, 18, 'b8a484') for x in range(20, 66, 9)]
        o(10, g - 30, 9, 8, '5a4a3a'); o(10, g - 30, 8, 7, BONE); o(7, g - 32, 2, 2, OAK[0]); b(3, g - 27, 6, 1, '5a4a3a'); poly([(72, g - 33), (84, g - 43), (80, g - 33), (84, g - 24)], '5a4a3a'); poly([(74, g - 33), (82, g - 40), (78, g - 33), (82, g - 27)], BONE)
        b(6, g - 17, 72, 7, OAK[0]); Face((7, g - 16), (1, 0), (0, 1)).paint(70, 5, boards(OAK, 70, 5, -.6, 3, True, 2)); b(7, g - 16, 70, 1, OAK[5]); guest(lambda: cats.sleep(cats.CATS['s4'], f), 46, g - 14); keep('pp_bench-%d' % f, 43, g)


def fountain(f):
    """A cat of stone with a fish in its arms, over three bowls of milk that never get empty."""
    begin(146, 142); g = 132; cx = 73; milk = ('d8c8b0', 'f4ead8', 'fffaf0', 'ffffff'); q = f / 4; px = kit.im.load(); shade(cx, g - 6, 70, 13)
    def bowl(y, w, h, wall, seed):
        o(cx, y + wall, w + 1, h + 1, ROCK[0]); face = rubble(ROCK, w * 2 + 2, wall + h, 0, 7, seed)
        for i in range(-w, w + 1):
            e = h * math.sqrt(max(0, 1 - (i / w) ** 2)); u = i / w
            for j in range(int(y), int(y + wall + e) + 1): c_ = face((math.asin(max(-1, min(1, u))) / math.pi + .5) * w * 1.9, max(0, j - y - e + h * .6) % (wall + h)); s = 1.12 - .5 * ((u + 1) / 2) ** 1.4 - (.18 if j > y + wall + e - 3 else 0); px[cx + i, j] = tuple(min(255, round(v * s)) for v in c_[:3]) + (255,)
        o(cx, y, w + 3, h + 2.4, ROCK[0]); o(cx, y - 1, w + 2, h + 2, ROCK[5]); o(cx, y - 1.6, w + 1, h + 1.4, ROCK[6]); o(cx, y, w - 3, h - 1.6, ROCK[1]); o(cx, y + .8, w - 4, h - 2.4, milk[1]); o(cx - w * .12, y, w * .7, h * .5, milk[2])
        for k in range(2): r = ((q + k / 2) % 1) * w * .8 + 4; kit.d.arc((cx - r, y + 1 - r * h / w, cx + r, y + 1 + r * h / w), 0, 360, fill='#' + milk[0])
    def fall(y0, w0, y1, w1):
        for s in (-1, -.36, .36, 1):
            for i in range(0, int(y1 - y0)): t = i / (y1 - y0); x = cx + s * (w0 + (w1 - w0) * math.sqrt(t)); e = y0 + i + (4 if abs(s) < 1 else 0); b(x - 1, e, 3, 1, milk[2 if (i + f * 3) % 7 < 4 else 0]); b(x, e, 1, 1, milk[3])
    bowl(g - 26, 66, 21, 12, 3); [print_(cx + a, g - 8 - abs(a) * .11, 1.2, ROCK[0]) for a in (-34, 0, 34)]
    b(cx - 9, g - 58, 18, 34, ROCK[0]); Face((cx - 8, g - 58), (1, 0), (0, 1)).paint(16, 33, rubble(ROCK, 16, 33, 0, 6, 4)); fall(g - 60, 33, g - 26, 38); bowl(g - 62, 34, 10, 7, 5); b(cx - 6, g - 84, 12, 22, ROCK[0]); Face((cx - 5, g - 84), (1, 0), (0, 1)).paint(10, 21, rubble(ROCK, 10, 21, 0, 5, 6)); fall(g - 86, 17, g - 62, 20); bowl(g - 87, 18, 6, 4, 7)
    # the cat
    y = g - 89; [o(cx + a, y - e, w, h, c_) for a, e, w, h, c_ in ((0, 8, 10, 9, ROCK[0]), (0, 8, 9, 8, ROCK[3]), (-2, 9, 6, 7, ROCK[4]), (0, 23, 10, 8, ROCK[0]), (0, 23, 9, 7, ROCK[4]), (-2, 25, 6, 4, ROCK[5]))]
    for s in (-1, 1): poly([(cx + s * 9, y - 25), (cx + s * 9, y - 38), (cx + s * 1, y - 29)], ROCK[0]); poly([(cx + s * 8, y - 26), (cx + s * 8, y - 35), (cx + s * 2, y - 29)], ROCK[4 if s < 0 else 3]); b(cx + s * 4 - 1, y - 24, 2, 3, ROCK[0]); b(cx + s * 4 - 1, y - 24, 1, 1, ROCK[6])
    b(cx - 1, y - 20, 2, 1, ROCK[1]); little_fish(cx + 1, y - 11, 'e0a83c', 1); l([(cx - 6, y - 12), (cx - 9, y - 13 + f % 2), (cx - 12, y - 6), (cx - 13, y + 2)], milk[3], 2); keep('pp_fountain-%d' % f, cx, g)


def mill(f):
    """A mill of stone and oak whose sails are four fish."""
    begin(140, 188); g = 180; cx = 70; px = kit.im.load(); shade(cx + 6, g, 48, 6); top = g - 92; cover = rubble(ROCK, 90, 92, -.2, 7, 5); wall = plaster(PLASTER['cream'], 90, 60, 0, 6)
    for y in range(top, g):
        w = 22 + 12 * ((y - top) / 92) ** 1.2
        for i in range(int(-w), int(w) + 1):
            u = i / w; t = (math.asin(max(-1, min(1, u))) / math.pi + .5) * 88; c_ = wall(t, y - top) if y < top + 44 else cover(t, y - top); s = 1.1 - .45 * ((u + 1) / 2) ** 1.4; px[cx + i, y] = tuple(min(255, round(v * s)) for v in c_[:3]) + (255,) if abs(u) < .97 else tone(OAK, 0)
    [beam(cx - w, y, cx + w, y, 4) for y, w in ((top + 44, 26), (top + 2, 22))]; [beam(cx + a, top + 4, cx + a * 1.14, top + 43, 3) for a in (-19, -7, 7, 19)]; beam(cx - 18, top + 40, cx - 8, top + 6, 2); beam(cx + 18, top + 40, cx + 8, top + 6, 2)
    R_ = SHINGLE['plum']; skin = shingles(R_, 60, 36, 0, 4, 5)
    for j in range(36):
        k = 30 * math.sqrt(1 - (1 - j / 35) ** 2) * .55 + 30 * .45 * j / 35
        for i in range(-int(k), int(k) + 1): c_ = skin((i / max(1, k) * .5 + .5) * 58, j); s = 1.1 - .42 * (i / max(1, k) * .5 + .5); px[cx + i, top - 32 + j] = tuple(min(255, round(v * s)) for v in c_[:3]) + (255,)
    [ear(cx + a, top - 15, 25, 27, R_, s) for a, s in ((-18, -1), (18, 1))]; door(cx, g - 5, 18, 32, '3f6a5a'); steps(cx, g - 5, 24, 2); window(cx - 5, top + 52, 9, 12, arch=True); print_(cx, g - 27, 1.2, 'ffe08a')
    hx, hy = cx, top - 6; turn = f * math.pi / 8
    for n in range(4):
        a = turn + n * math.pi / 2; ca, sa = math.cos(a), math.sin(a); at = lambda u, v: (hx + u * ca - v * sa, hy + u * sa + v * ca); col = ('d0584c', 'f0e4c6', '3f8a80', 'e8b44c')[n]; l([at(0, 0), at(58, 0)], OAK[0], 5); l([at(0, 0), at(57, 0)], OAK[4], 3)
        body = [at(14 + t * 34, 9 * math.sin(math.pi * t) ** .8) for t in (i / 12 for i in range(13))] + [at(14 + t * 34, -9 * math.sin(math.pi * t) ** .8) for t in (i / 12 for i in range(12, -1, -1))]; poly(body, OAK[0]); poly([(hx + (p - hx) * .985, hy + (q - hy) * .985) for p, q in body], col); poly([at(46, 0), at(59, 9), at(56, 0), at(59, -9)], OAK[0]); poly([at(47, 0), at(57, 7), at(54, 0), at(57, -7)], light(col, .25))
        [l([at(24 + i * 6, -6), at(26 + i * 6, 0), at(24 + i * 6, 6)], dark(col, .3)) for i in range(3)]; p = at(19, -2); o(*p, 1.5, 1.5, OAK[0])
    o(hx, hy, 5, 5, OAK[0]); o(hx, hy, 4, 4, 'f0c860'); b(hx - 2, hy - 2, 2, 2, 'fff3c4'); keep('pp_mill-%d' % f, cx, g)


def gate():
    """A round gate of dressed stone, with ears, over the street."""
    begin(132, 152); g = 144; cx = 66; cy = g - 58; px = kit.im.load(); RO, RI = 56, 39
    for y in range(g - 120, g):
        for x in range(4, 128):
            u, v = x + .5 - cx, y + .5 - cy; d_ = math.hypot(u, v) if v < 0 else abs(u)
            if not RI <= d_ <= RO: continue
            q = (math.atan2(-v, u) * 48 if v < 0 else (v if u > 0 else 151 - v)) / 11.5; f = q - math.floor(q); r = (d_ - RI) / (RO - RI); ring = 0 if r < .42 else 1
            f2 = (q * 1.0 + ring * .5); f = f2 - math.floor(f2); k = 3.9 - u / RO * .9 + (noise(math.floor(f2), ring, 3) - .5) * 1.7 + (noise(x / 2, y / 2, 5) - .5) * .8 + (.9 if f < .28 else 0) - (1.2 if f > .88 else 0); px[x, y] = tone(ROCK, .5 if f < .10 or abs(r - .42) < .05 or r < .05 or r > .95 else k)
    for s in (-1, 1): x = cx + s * 47.5; b(x - 12, g - 9, 24, 10, ROCK[0]); Face((x - 11, g - 8), (1, 0), (0, 1)).paint(22, 8, rubble(ROCK, 22, 8, 0, 4, 3 + s)); b(x - 11, g - 8, 22, 1, ROCK[6]); ivy(x + s * 4, g - 8, 46, 8, ('ffffff', 'ffd2d8', 'd8a8f0'))
    [ear(cx + a, cy - RO + 14, 30, 30, SHINGLE['violet'], s) for a, s in ((-32, -1), (32, 1))]; crescent(cx, cy - RO - 6, 10); [eye(cx + a, cy - RO + 9, 6, 'amber', 0, 'violet') for a in (-12, 12)]; nose(cx, cy - RO + 13, .9)
    l([(cx - 22, cy - 33), (cx - 22, cy - 24)], IRON[2]); l([(cx + 22, cy - 33), (cx + 22, cy - 24)], IRON[2]); nameboard(cx, cy - 25, 'PAWPRINT', face='3a2a5a'); [lantern(cx + s * 33, cy - 8) for s in (-1, 1)]; shade(cx - 47, g, 16, 4); shade(cx + 47, g, 16, 4); keep('pt_gate', cx, g)


def carved(look, how, lift=0, wide=74, high=104, base='stone', plate=True, zoom=1.5, extra=None):
    """A cat of stone or metal on a pedestal."""
    begin(wide, high); g = high - 6; cx = wide // 2; shade(cx, g, 26, 4); R_ = dict(stone=ROCK, dark=['16141e', '2a2836', '3c3a4a', '525062', '6c6a7c', '8a889a', 'aaa8b8'], pale=['5c5468', '847c8c', 'a8a2ac', 'c8c2c8', 'e0dcdc', 'f2eeea', 'ffffff'], rose=['4c2a30', '744448', '9c6462', 'bc8680', 'd6a89e', 'eac8bc', 'f8e2d8'])[base]
    b(cx - 22, g - 8, 45, 9, R_[0]); Face((cx - 21, g - 7), (1, 0), (0, 1)).paint(43, 7, rubble(R_, 43, 7, 0, 5, 2)); b(cx - 21, g - 7, 43, 1, R_[6]); b(cx - 16, g - 27, 33, 20, R_[0]); Face((cx - 15, g - 26), (1, 0), (0, 1)).paint(31, 19, rubble(R_, 31, 19, 0, 7, 3)); b(cx - 19, g - 31, 39, 5, R_[0]); b(cx - 18, g - 31, 37, 4, R_[5]); b(cx - 18, g - 31, 37, 1, R_[6])
    if plate: b(cx - 9, g - 22, 19, 11, '7a4a14'); b(cx - 8, g - 21, 17, 9, 'f0c860'); b(cx - 8, g - 21, 17, 1, 'fff0b0'); print_(cx, g - 16, 1.2, '7a4a14')
    y = g - 30; extra and extra(cx, y); how and guest(lambda: how(cats.Look(*look[0], **look[1]), zoom), cx, y - lift); return cx, g


def statues():
    """Five of them, and every one is somebody: the first cat in bronze, the lucky one in gold, the dreamer in marble, the captain in stone, the lady in jet."""
    cx, g = carved((('bronze', 'bronze', 'half'), dict(stone=True)), lambda q, z: cats.sit(q, zoom=z)); keep('pt_statue0', cx, g)
    def lucky(q, z):
        s = cats.Cat(q, z); x, y = cats.MX, 27.6; s.tail(x - 7, cats.G - 3, 40, 8, .16, z=-3); k = s.body(x, y, 9, 8.2); k.ball(q.coat, x, y + 3.4, 10, 5.2); s.feet((x - 3, cats.G - 1.5), (x + 4, cats.G - 1.5)); s.head(x + 1, y - 9.6, 'glad'); a = s.c.lump(z=24); a.limb(q.coat, (x + 8, y - 1, 2.6), (x + 12.6, y - 8, 2.4), (x + 11.6, y - 14.6, 2.9)); s.wear(x, y, x + 1, y - 9.6); return s.done()
    cx, g = carved((('gilt', 'gilt', 'glad'), dict(stone=True, wears=('collar',))), lucky, base='rose'); o(cx - 6, g - 40, 7, 6, '7a4a14'); o(cx - 6, g - 40, 6, 5, 'f8d468'); o(cx - 7, g - 41, 3.4, 2.8, 'fff4c0'); little_fish(cx - 6, g - 40, 'b8741c'); lamp(cx, g - 54, 30); keep('pt_statue1', cx, g)
    def moonbed(cx, y):
        for j in range(-26, 27):
            for i in range(-26, 27):
                q, e = math.hypot(i, j), math.hypot(i - 9, j + 11)
                if q <= 26 and e > 19: put_(cx + i, y - 25 + j, MARBLE, 0 if q > 25 or e < 20 else 3.6 - i / 26 - j / 26 * .8 + (noise(i / 5, j / 3, 2) - .5) * 1.4)
    cx, g = carved((('marble', 'marble', 'shut'), dict(stone=True)), lambda q, z: cats.sleep(q, 0, 1.15), 10, wide=80, high=112, base='pale', extra=moonbed); [o(cx + a, g - e, 1.6, 1.6, 'fff8dc') or lamp(cx + a, g - e, 12) for a, e in ((20, 76), (27, 64), (12, 82))]; keep('pt_statue2', cx, g)
    cx, g = carved((('stone', 'stone'), dict(stone=True, wears=('tricorn', 'glass'))), lambda q, z: cats.stand(q, zoom=z), wide=88); l([(cx - 14, g - 52), (cx - 14, g - 33)], IRON[0], 3); l([(cx - 14, g - 52), (cx - 14, g - 33)], IRON[3]); kit.d.arc((cx - 22, g - 44, cx - 6, g - 31), 10, 170, fill='#' + IRON[0], width=3); kit.d.arc((cx - 21, g - 43, cx - 7, g - 32), 14, 166, fill='#' + IRON[3], width=1); o(cx - 14, g - 54, 2.4, 2.4, IRON[0]); keep('pt_statue3', cx, g)
    def lady(q, z):
        s = cats.Cat(q, z); x, y = cats.MX, 26; s.tail(x - 5, cats.G - 2, 8, 12, .06, z=20); s.c.lump(z=0).ball(q.coat, x, y + 4, 8, 6.4, rz=6); k = s.c.lump(z=2); k.limb(q.coat, (x, y + 4, 7), (x + .6, y - 5, 5.4), (x + 1, y - 11, 3.8)); s.feet((x - 1, cats.G - 1.5), (x + 4, cats.G - 1.5)); s.head(x + 1.6, y - 14, 'half', rx=8.4, ry=6.6, ears=.9); s.wear(x, y, x + 1, y - 15.4); return s.done()
    cx, g = carved((('jet', 'jet', 'half'), dict(stone=True, wears=('jewel',))), lady, high=116, base='dark'); keep('pt_statue4', cx, g)


MARBLE = ['6e6a80', '9490a4', 'bcb8c4', 'dcd8dc', 'f2eeea', 'ffffff']
def put_(x, y, R_, k):
    if 0 <= x < kit.im.width and 0 <= y < kit.im.height: kit.im.load()[round(x), round(y)] = tone(R_, k)


def stalls():
    for n, (col, goods, what) in enumerate((('3f6ea8', ['5c88b4', 'd87a3c', 'c8e4f0', '8ab0c8'], fish_sign), ('a8405a', ['d05a6c', '58ac9c', 'e8b44c', '9a82d4'], yarn_sign), ('5a8a3c', ['e36844', '82ba5a', 'f5da64', 'c04a5a'], None))):
        begin(78, 74); g = 66; shade(38, g, 34, 5); stall(10, g, 54, col, goods, 36); [ear(37 + a, g - 43, 19, 18, [dark(col, .7), dark(col, .5), dark(col, .25), col, light(col, .2), light(col, .5)], s) for a, s in ((-19, -1), (19, 1))]
        if n == 0: [l([(18 + i * 11, g - 31), (18 + i * 11, g - 28)], ROPE[3]) or little_fish(18 + i * 11, g - 25, ('5c88b4', 'd87a3c')[i % 2]) for i in range(4)]
        elif n == 1: [ball_(18 + i * 12, g - 25, 4, c_) for i, c_ in enumerate(('d05a6c', 'e8b44c', '58ac9c', '9a82d4'))]
        else: [o(18 + i * 11, g - 26, 3, 3, dark(c_, .4)) or o(17.5 + i * 11, g - 26.5, 2, 2, c_) for i, c_ in enumerate(('e36844', 'f5da64', '82ba5a', 'e36844'))]
        lantern(68, g - 26); crate(2, g + 4, 16, 10, goods); keep('pt_stall%d' % n, 37, g)
    begin(40, 74); g = 69; shade(20, g, 14, 3); b(6, g - 6, 29, 7, OAK[0]); b(7, g - 5, 27, 5, OAK[3]); b(7, g - 5, 27, 1, OAK[5])                 # a post to scratch, and a mouse of wool on a string
    for y in range(g - 48, g - 5): [b(15 + i, y, 1, 1, ROPE[max(0, min(5, round(3.8 - i * .24 - (1.6 if (y + i // 3) % 4 == 0 else 0))))]) for i in range(11)]
    b(14, g - 48, 1, 43, ROPE[0]); b(26, g - 48, 1, 43, ROPE[0]); o(20, g - 51, 12, 5, SHINGLE['crimson'][0]); o(20, g - 52, 11, 4, SHINGLE['crimson'][3]); o(18, g - 53, 7, 2, SHINGLE['crimson'][4]); l([(30, g - 50), (33, g - 38)], ROPE[4]); ball_(33, g - 33, 4, 'b8b4bc'); [l([(12, g - 30 + i * 4), (17, g - 34 + i * 4)], ROPE[0]) for i in range(3)]; keep('pt_scratch', 20, g)


# ---- on the water ----------------------------------------------------------------------------------------------------------------------
def hull(x0, x1, y, h, ramp, band, stern=8):
    """A clinker hull seen from the side, bow at the right."""
    px = kit.im.load(); n = x1 - x0
    for i in range(n):
        t = i / n; top = y - 9 * max(0, t - .62) ** 1.5 * 3.4 - 6 * max(0, .16 - t) * 3; low = y + h * min(1, (t * 7) ** .5 if t < .143 else 1, ((1 - t) * 3.2) ** .6)
        for j in range(int(top), int(low) + 1):
            if not (0 <= x0 + i < kit.im.width and 0 <= j < kit.im.height): continue
            v = (j - top) / max(1, low - top); k = 3.6 - v * 1.7 - (1.5 if int(j - top) % 5 == 0 else 0) + (noise(i / 9, (j - top) // 5, 3) - .5) * 1.2; px[x0 + i, j] = tone(ramp, 0) if j - top < 1 or low - j < 1.5 or i < 1 or i > n - 2 else tone(OAK, 5) if j - top < 2.5 else rgb(band) if 5 < j - top < 9 else tone(ramp, k)


def ship(f):
    """The Whisker: two masts, and a face on the great sail."""
    begin(176, 196); wl = 178 + f; hull(20, 156, wl - 26, 26, SHINGLE['red'], 'f0d8a0'); px = kit.im.load(); [o(x, wl - 9, 3.4, 3.4, OAK[0]) or o(x, wl - 9, 2.2, 2.2, GLOW[4]) or lamp(x, wl - 9, 16) for x in (52, 72, 92, 112)]
    b(24, wl - 52, 38, 22, OAK[0]); Face((25, wl - 51), (1, 0), (0, 1)).paint(36, 21, plaster(PLASTER['cream'], 36, 21, 0, 3)); [beam(x, wl - 51, x, wl - 31, 3) for x in (26, 43, 60)]; window(31, wl - 46, 7, 9, sill=False); window(48, wl - 46, 7, 9, sill=False); Face((19, wl - 62), (1, 0), (0, 1)).paint(48, 12, shingles(SHINGLE['blue'], 48, 12, 0, 4, 3)); [ear(43 + a, wl - 60, 14, 14, SHINGLE['blue'], s) for a, s in ((-16, -1), (16, 1))]
    beam(92, 18, 92, wl - 28, 5); beam(134, 60, 134, wl - 34, 4); beam(150, wl - 38, 174, wl - 56, 4)
    sail = lambda x, y, w, h, c_: [b(x - w / 2 + 5 * math.sin(math.pi * j / h), y + j, w, 1, tone_(['8a7a66', 'b8a88c', 'dccfae', 'f0e6cc', 'fbf4e2', 'ffffff'] if (j // 13) % 2 or not c_ else c_, 4 - j / h * 1.2 - (1.6 if j in (0, h - 1) else 0))) for j in range(h)]
    sail(92, 38, 70, 78, SHINGLE['gold']); sail(134, 74, 38, 46, None); beam(55, 37, 131, 37, 4); beam(113, 73, 156, 73, 3); poly([(150, wl - 44), (137, 72), (172, wl - 57)], 'dccfae'); poly([(150, wl - 46), (138, 76), (169, wl - 57)], 'f4ecd6')
    [eye(97 + a, 70, 9, 'green', 0, 'gold') for a in (-15, 15)]; nose(97, 78, 1.4); l([(97, 85), (91, 90)], OAK[1], 2); l([(97, 85), (103, 90)], OAK[1], 2); [l([(97 + s * 12, 84 + i * 4), (97 + s * 30, 81 + i * 6)], OAK[1]) for s in (-1, 1) for i in range(3)]
    for x, y, c_ in ((92, 12, 'd0584c'), (134, 54, '3f8a80')): b(x, y - 6, 1, 14, OAK[1]); poly([(x + 1, y - 6), (x + 17, y - 1 + f), (x + 1, y + 4)], c_)
    l([(92, 20), (24, wl - 54)], ROPE[2]); l([(92, 20), (134, 62)], ROPE[2]); l([(134, 62), (172, wl - 56)], ROPE[2]); guest(lambda: cats.sit(cats.CATS['s7'], f), 118, wl - 25); [b(x, wl - 1, 9, 1, 'bfe8ec') for x in range(18, 156, 17)]; water(88, wl, 74, 7); keep('pt_ship-%d' % f, 88, wl)


def water(cx, y, w, h):
    """The dark of the hull in the water."""
    layer = Image.new('RGBA', kit.im.size); ImageDraw.Draw(layer).ellipse((cx - w, y - h, cx + w, y + h), fill='#00182880'); layer.alpha_composite(kit.im); kit.im.paste(layer, (0, 0))


def dinghies():
    for n, (ramp, band, who) in enumerate((('teal', 'f0d8a0', 's2'), ('gold', 'b04a40', 's9'), ('violet', 'f4b8c4', None))):
        for f in range(2):
            begin(74, 60); wl = 48 + f; hull(6, 66, wl - 13, 14, SHINGLE[ramp], band); b(24, wl - 15, 9, 3, OAK[4]); b(42, wl - 15, 9, 3, OAK[4]); l([(16, wl - 20), (34, wl - 4)], OAK[0], 3); l([(16, wl - 21), (34, wl - 5)], OAK[5])
            if who: guest(lambda: cats.sit(cats.CATS[who], f), 40, wl - 11); l([(48, wl - 24), (66, wl - 38)], OAK[2], 2); l([(66, wl - 38), (68, wl - 2)], 'dfe8ea'); o(68, wl, 1.6, 1.6, 'd0584c')
            else: ball_(40, wl - 18, 6, 'd05a6c'); ball_(29, wl - 17, 5, '58ac9c')
            [b(x, wl, 7, 1, 'bfe8ec') for x in (8, 26, 50)]; water(36, wl, 32, 5); keep('pt_dinghy%d-%d' % (n, f), 36, wl)
    for f in range(3):
        begin(30, 34); y = 22 + (0, 1, 0)[f]; o(15, y + 5, 11, 3, '001828'); b(6, y + 1, 18, 3, OAK[0]); b(6, y + 1, 18, 2, OAK[4]); little = ['7c3414', 'dc842a', 'ffdc7c']; o(15 - 1, y - 6, 9, 6.6, little[0]); o(14, y - 6, 8, 5.6, little[1]); o(14, y - 6, 5.4, 3.6, little[2]); poly([(21, y - 6), (28, y - 12), (28, y)], little[0]); poly([(22, y - 6), (27, y - 10), (27, y - 2)], little[1]); b(8, y - 8, 2, 2, OAK[0]); lamp(14, y - 6, 34); keep('pt_float-%d' % f, 15, y + 4)
    begin(26, 44)
    y = 34; o(13, y + 3, 11, 4, '001828'); poly([(3, y), (8, y - 18), (18, y - 18), (23, y)], OAK[0]); poly([(4, y), (9, y - 17), (17, y - 17), (22, y)], 'c8483c'); poly([(6, y - 7), (7.4, y - 12), (18.6, y - 12), (20, y - 7)], 'f4ead0'); [poly([(13 + s * 6, y - 17), (13 + s * 5, y - 24), (13 + s * 1, y - 18)], 'c8483c') for s in (-1, 1)]; b(12, y - 27, 2, 9, OAK[0]); o(13, y - 28, 3, 3, GLOW[4]); lamp(13, y - 28, 30); keep('pt_buoy', 13, y + 2)


def moonwater(n):
    """The moon on the bay, in the pieces the water leaves of it: a crescent, a half, nearly round, round. There is a cat in it."""
    W, H, R_ = 250, 210, 74; begin(W, H); full = Image.new('RGBA', (W, H)); px = full.load(); cx, cy = W // 2, 92; bite = (.52, .12, -.35, -9)[n]
    from paw_cats import CATS
    for j in range(-R_, R_ + 1):
        for i in range(-R_, R_ + 1):
            r = math.hypot(i, j) / R_
            if r > 1: continue
            if bite > -5 and i / R_ > (math.sqrt(max(0, 1 - (j / R_) ** 2)) * (1 - 2 * (bite + .5) / 1.02 if n else -.1)) : continue
            v = 3.9 - r * r * 1.1 - i / R_ * .5 + (noise(i / 15, j / 15, 3) - .5) * 2.0; px[cx + i, cy + j] = tone(['c8965a', 'dcb070', 'ecc888', 'f8dca4', 'ffecc0', 'fff8e0'], v)
    out = Image.new('RGBA', (W, H)); q = out.load()
    for j in range(H):
        src = cy + (j - cy) ; t = (j - cy + R_) / (2 * R_)
        if not 0 <= src < H: continue
        gap = math.sin(j * .62) + math.sin(j * .23 + 1) * .7; off = round(math.sin(j * .42) * 3 * max(0, t) + math.sin(j * .17) * 4 * max(0, t))
        for i in range(W):
            if not 0 <= i - off < W: continue
            c_ = px[i - off, src]
            if c_[3] and not (gap > 1.25 - t * 1.0 and noise(i / 9, j / 2, 4) > .30): q[i, j] = c_[:3] + (round(205 - 75 * t),)
    # its light runs on towards whoever looks
    for j in range(cy + R_ - 8, H): w = R_ * .7 * (1 - (j - cy - R_ + 8) / (H - cy - R_ + 8)); [q.__setitem__((i, j), (255, 236, 184, 90)) for i in range(int(cx - w), int(cx + w)) if math.sin(j * .9) > .1 and noise(i / 8, j / 1.6, 9) > .52]
    kit.im = out; kit.d = ImageDraw.Draw(out)
    if n: guest(lambda: _dim(cats.sleep(CATS['purl'], 0, 1.9)), cx - (26 if n < 2 else 4), cy + 34)
    lamp(cx, cy, 120, 'w'); keep('pp_moonwater%d' % n, cx, cy)


def _dim(im):
    a = im.convert('RGBA'); p = a.load()
    for y in range(a.height):
        for x in range(a.width):
            if p[x, y][3]: v = sum(p[x, y][:3]) / 765; p[x, y] = tuple(round(a_ + (b_ - a_) * v) for a_, b_ in zip((176, 126, 84), (238, 206, 152))) + (190,)
    return a


def everything():
    random.seed(7); trees(); topiary(); beds(); fences(); lamps_(); bench(); [fountain(f) for f in range(4)]; [mill(f) for f in range(4)]; gate(); statues(); stalls(); ship(0); ship(1); dinghies(); [moonwater(n) for n in range(4)]


if __name__ == '__main__': everything(); look(sys.argv[1] if len(sys.argv) > 1 else 'paw_garden.png', sys.argv[2:], k=1 if len(sys.argv) < 3 else 2)
