"""The fishing pier on the lake: a boarded walk on posts, wider at its end, with ropes, lanterns and the day's catch. The middle of
the walk is LakeZoneContentLayoutRules.BridgePlankLocalOffsets; 24 pixels are one unit."""
from kit import *
from leaves import ramp
import kit

WOOD = ramp('24120f 46271a 6e4229 976238 bd884c dcb06e f2d696')
WETWOOD = ramp('0f1a22 1c2a30 2f3a3a 4a4a40 6a6048')
ROPE = ('6e4a26', 'c89a58', 'f0d090')


def boards(x0, y0, x1, y1, across, seed):
    """Planking with worn, uneven boards; across = the boards run up and down."""
    dice = random.Random(seed); at, end = (x0, x1) if across else (y0, y1); n = 0
    while at < end:
        w = min(dice.choice((6, 7, 7, 8)), end - at); tone = dice.uniform(-.7, .7); worn = dice.random() < .18; n += 1
        for q in range(int(at), int(at + w)):
            for r in range(int(y0 if across else x0), int(y1 if across else x1)):
                i = q - at; k = 3.7 + tone + (1.1 if i == 0 else -2.8 if i >= w - 1 else 0) + (.6 if worn else 0); grain = math.sin(r * .23 + n * 5 + math.sin(r * .07 + n) * 2 + i * 1.9); k += .7 if grain > .9 else -.9 if grain < -.93 else 0; k += dice.uniform(-.14, .14)
                if across: k += .5 if r - y0 < 5 else -.5 if y1 - r < 6 else 0
                b(q if across else r, r if across else q, 1, 1, WOOD[max(0, min(6, int(k)))])
        for e in ((y0 + 5, y1 - 6) if across else (x0 + 6, x1 - 7)):
            u, v = (at + w // 2 - 1, e) if across else (e, at + w // 2 - 1); b(u, v, 1, 1, WOOD[0]); b(u, v - 1, 1, 1, WOOD[5])
        if dice.random() < .12: u, v = (at + w / 2, dice.uniform(y0 + 8, y1 - 8)) if across else (dice.uniform(x0 + 8, x1 - 8), at + w / 2); o(u, v, 1.6, 1.2, WOOD[1])
        at += w


def post(x, top, foot, w=7, wet=9):
    """A round pile standing in the water: lit on the left, dark and green where it is wet, with a ring of foam."""
    for y in range(int(top), int(foot) + 1):
        for q in range(w):
            u = q / (w - 1); k = 5.3 - 4.6 * u + (-.8 if (y + q) % 9 == 0 else 0); damp = y > foot - wet; cols = WETWOOD if damp else WOOD; b(x - w // 2 + q, y, 1, 1, cols[max(0, min(len(cols) - 1, int(k * (.72 if damp else 1))))])
    o(x, top, w / 2, 2, WOOD[4]); o(x - .5, top - .4, w / 2 - 1.5, 1.1, WOOD[6])
    if wet:
        for a in range(-w, w + 1): e = round(2.4 * math.sqrt(max(0, 1 - (a / (w + .5)) ** 2))); b(x + a, foot + e, 1, 1, 'e8fbf6' if (a + x) % 5 else '9fdcdc')
        b(x - w - 2, foot, 2, 1, 'bfeeea'); b(x + w + 1, foot + 1, 3, 1, 'bfeeea')


def rope(x0, y0, x1, y1, sag=5):
    for i in range(int(x1 - x0) + 1): t = i / (x1 - x0); y = y0 + (y1 - y0) * t + sag * 4 * t * (1 - t); b(x0 + i, y + 1, 1, 1, ROPE[0]); b(x0 + i, y, 1, 1, ROPE[1 + (i // 2) % 2])


def lantern(x, y):
    """An iron lantern on a post top."""
    b(x - 1, y - 6, 2, 6, WOOD[2]); b(x - 4, y - 8, 9, 2, '2a2530'); b(x - 3, y - 17, 7, 9, 'ffc24a'); b(x - 2, y - 16, 4, 7, 'ffe89a'); b(x - 1, y - 14, 2, 3, 'ffffff'); [b(q, y - 17, 1, 9, '2a2530') for q in (x - 4, x + 4)]; b(x - 4, y - 19, 9, 2, '3a3442'); b(x - 2, y - 21, 5, 2, '3a3442'); b(x - 3, y - 19, 3, 1, '6e6676'); lamp(x, y - 13, 44, 'l')


def keg(x, g, w=13, h=17, fish=False):
    for y in range(int(h)):
        r = w / 2 * (1 + .14 * math.sin(math.pi * y / h))
        for q in range(int(-r), int(r) + 1): u = (q + r) / (2 * r); hoop = y in (3, 4, h - 5, h - 4); k = 5 - 4.4 * u; b(x + q, g - h + y, 1, 1, ('565063', '3a3546', '262230')[min(2, int(u * 3))] if hoop else WOOD[max(0, min(6, int(k - (q % 4 == 0))))])
    o(x, g - h, w / 2, 2.6, WOOD[1]); o(x, g - h, w / 2 - 1.5, 1.7, '2f7f96' if fish else WOOD[4])
    if fish: poly([(x - 4, g - h), (x - 6, g - h - 7), (x - 2, g - h - 5), (x, g - h)], '8fd4e0'); poly([(x + 1, g - h), (x + 4, g - h - 8), (x + 6, g - h - 4), (x + 4, g - h)], '58a9c4'); b(x - 4, g - h - 5, 1, 1, 'ffffff')


def crate(x, g, w, h, goods):
    b(x, g - h, w, h, WOOD[1])
    for q in range(3): b(x + 1, g - h + 1 + q * (h // 3), w - 2, h // 3 - 1, WOOD[4 - q // 2]); b(x + 1, g - h + 1 + q * (h // 3), w - 2, 1, WOOD[5])
    b(x, g - h, 2, h, WOOD[3]); b(x + w - 2, g - h, 2, h, WOOD[1])
    for q in range(3, w - 3, 5): co = goods[q % len(goods)]; o(x + q + 1, g - h - 1, 3.4, 2.2, dark(co, .25)); o(x + q + .6, g - h - 1.6, 2.6, 1.5, co); b(x + q - 1, g - h - 3, 2, 1, light(co, .6))


def make_pier():
    random.seed(31); W, H = 424, 190; begin(W, H); m = 94; X = lambda u: (u - 3.75) * 24 + 2                  # X: from the zone's units to pixels; m is the middle of the walk
    left, neck, right = 0, round(X(16.5)), round(X(20.95)); half, broad = 23, 52
    # what it does to the light on the water
    layer = Image.new('RGBA', im_size()); q = ImageDraw.Draw(layer)
    for i in range(round(X(6.8)), right + 8):
        low = (m + broad if i > neck - 2 else m + half) + 7; r = 22 + round(2.2 * math.sin(i * .3) + 1.6 * math.sin(i * .83)); q.line((i, low, i, low + r), fill=(6, 30, 58, 92)); q.line((i, low + r + 2, i, low + r + 2 + (i % 4 == 0)), fill=(6, 30, 58, 60))
    kit.im.alpha_composite(layer)
    for x in range(round(X(7.6)), neck - 10, 52): post(x, m + half + 2, m + half + 30)
    for x in (neck + 7, (neck + right) // 2, right - 8): post(x, m + broad + 2, m + broad + 30)
    def beam(x0, x1, y): b(x0, y, x1 - x0, 9, WOOD[1]); b(x0, y, x1 - x0, 1, WOOD[4]); b(x0, y + 1, x1 - x0, 3, WOOD[2]); b(x0, y + 8, x1 - x0, 1, WOOD[0]); [b(x, y + 2, 1, 5, WOOD[0]) for x in range(x0 + 17, x1, 41)]
    beam(left + 14, neck, m + half); beam(neck, right, m + broad)
    boards(left + 16, m - half, neck, m + half, True, 3); boards(neck, m - broad, right, m + broad, False, 8)
    for x0, y0, x1, y1 in ((neck, m - broad, right, m - broad + 4), (neck, m + broad - 4, right, m + broad), (neck, m - broad, neck + 5, m - half), (neck, m + half, neck + 5, m + broad), (right - 5, m - broad, right, m + broad)): b(x0, y0, x1 - x0, y1 - y0, WOOD[3]); b(x0, y0, x1 - x0, 1, WOOD[5]); b(x0, y1 - 1, x1 - x0, 1, WOOD[1]); b(x0, y0, 1, y1 - y0, WOOD[5]); b(x1 - 1, y0, 1, y1 - y0, WOOD[1])
    for i in range(3): b(left + 1 + i * 5, m - half + 1 + 2 - i, 5, half * 2 - 4 + i * 2, WOOD[3 + i % 2]); b(left + 1 + i * 5, m - half + 3 - i, 1, half * 2 - 4 + i * 2, WOOD[5]); b(left + 1 + i * 5, m + half - 3 + i, 5, 4, WOOD[1])        # steps up from the sand
    # the far edge: posts, ropes, lanterns
    back = [round(X(u)) for u in (4.9, 7.6, 10.3, 13.0, 15.7)]
    for a, z in zip(back, back[1:]): rope(a, m - half - 9, z, m - half - 9)
    for i, x in enumerate(back): post(x, m - half - 11, m - half + 3, 6, 0); i in (1, 3) and lantern(x, m - half - 11)
    far = [neck + 5, (neck + right) // 2, right - 5]
    for a, z in zip(far, far[1:]): rope(a, m - broad - 9, z, m - broad - 9)
    rope(back[-1], m - half - 9, neck + 5, m - half - 12, 2)
    for i, x in enumerate(far): post(x, m - broad - 11, m - broad + 3, 6, 0); i != 1 and lantern(x, m - broad - 11)
    for x in (neck + 5, right - 5): post(x, m + broad - 9, m + broad + 4, 6, 0)
    # the catch, a line drying and a coil of rope
    keg(neck + 24, m - broad + 17, fish=True); keg(neck + 39, m - broad + 15, 12, 15); crate(neck + 53, m - broad + 16, 24, 12, ['6cc3d0', 'e8834a', 'a8dce4']); crate(round(X(11.1)), m - half + 11, 22, 11, ['e8834a', 'f0a878', '6cc3d0'])
    x, y = round(X(8.9)), m - half + 9
    for r in (8, 5.6, 3.2): kit.d.ellipse((x - r, y - r * .55, x + r, y + r * .55), outline=c(ROPE[0]), width=2); kit.d.arc((x - r, y - r * .55 - 1, x + r, y + r * .55 - 1), 150, 330, fill=c(ROPE[2]))
    for a, e, co in ((right - 14, 18, 'dca052'), (right - 20, 23, 'b8743c')): l([(a, m - broad + 14), (a + 9, m - broad - 34)], WOOD[0], 2); l([(a, m - broad + 14), (a + 9, m - broad - 34)], co, 1); l([(a + 9, m - broad - 34), (a + 12, m - broad - 34 + e)], 'e8eef0')
    # a tyre of straw rope hangs on the front beam
    for x in (round(X(10.4)), round(X(14.2))): o(x, m + half + 6, 4.4, 5, ROPE[0]); o(x, m + half + 5.4, 4, 4.4, ROPE[1]); o(x, m + half + 6, 1.8, 2.2, WOOD[0])
    keep('pier', 2, m)


def im_size(): return kit.im.size


def make_winter():
    """What stands on the beach in winter: a snowman, a camp fire, a sledge, a hut on the ice with its fishing hole, ice floes and icicles."""
    SNOW = ramp('4a6a94 7d9fc4 aecbe2 d4e6f2 f0f8fc ffffff'); ball = lambda x, y, r, ry=None: [b(x + i, y + j, 1, 1, SNOW[max(0, min(5, int(3.6 - i / r * 1.7 - j / (ry or r) * 1.9 + random.random() * .5)))]) for j in range(-int(ry or r), int(ry or r) + 1) for i in range(-int(r), int(r) + 1) if (i / r) ** 2 + (j / (ry or r)) ** 2 <= 1]
    random.seed(61); begin(44, 60); g = 55; shade(23, g, 17, 4); ball(22, g - 11, 14, 11); ball(22, g - 28, 10, 9); ball(22, g - 41, 7.5, 7)
    b(14, g - 48, 17, 2, '2a2430'); b(17, g - 56, 11, 8, '3a3242'); b(17, g - 50, 11, 2, 'c8463c'); b(18, g - 56, 2, 6, '6a5c74'); poly([(22, g - 40), (31, g - 38), (22, g - 37)], 'f08a32'); [b(x, g - 43, 2, 2, '2a2430') for x in (18, 24)]; [b(21, y, 2, 2, '2a2430') for y in (g - 30, g - 25)]
    for i in range(-9, 10): b(22 + i, g - 35 + (i % 4 == 0), 1, 3, 'c8463c' if i % 4 else 'f0d090')
    b(27, g - 33, 4, 10, 'c8463c'); b(27, g - 33, 1, 10, 'e8705a'); l([(12, g - 29), (3, g - 37)], '6d4023', 2); l([(5, g - 35), (3, g - 41)], '6d4023'); l([(32, g - 29), (41, g - 35)], '6d4023', 2); keep('snowman', 22, g)
    for f in range(4):                                                                                     # logs round a fire
        random.seed(70 + f); begin(62, 50); g = 44; shade(31, g - 2, 25, 6)
        for k in range(9): t = k * math.tau / 9; ball_at(31 + 15 * math.cos(t), g - 5 + 6 * math.sin(t))
        for a, z in (((21, g - 3), (40, g - 10)), ((41, g - 3), (22, g - 10)), ((31, g - 1), (31, g - 11))): l([a, z], WOOD[1], 5); l([a, z], WOOD[3], 3)
        for r, co, up in ((9, 'd8431f', 25), (7, 'f5842a', 19), (4.5, 'ffc84a', 13), (2.4, 'fff4b8', 8)):
            top = up + 3 * math.sin(f * 1.57 + r); lean = 2.4 * math.sin(f * 1.57 + r * .5); poly([(31 - r, g - 8), (31 - r * .8, g - 12), (31 - r * .3 + lean * .5, g - 8 - top * .66), (31 + lean, g - 8 - top), (31 + r * .5 + lean * .4, g - 8 - top * .55), (31 + r, g - 11), (31 + r * .7, g - 6), (31 - r * .6, g - 6)], co)
        for _ in range(4): b(31 + R(-9, 9), g - R(26, 42), 1, 1, pick(('ffc84a', 'f5842a')))
        lamp(31, g - 15, 34, 'f'); keep(f'campfire-{f}', 31, g)
    random.seed(80); begin(58, 36); g = 31; shade(29, g, 24, 3)                                             # a sledge with firewood
    for y, co in ((g - 1, WOOD[1]), (g - 2, 'c8463c')): l([(6, y), (48, y), (54, y - 6), (52, y - 10)], co, 2)
    for x in (14, 28, 42): b(x, g - 9, 3, 7, WOOD[2])
    b(8, g - 12, 42, 4, WOOD[3]); b(8, g - 12, 42, 1, WOOD[5])
    for x, y in ((14, g - 15), (22, g - 15), (30, g - 15), (38, g - 15), (18, g - 21), (26, g - 21), (34, g - 21), (30, g - 26)): o(x, y, 4.6, 3.6, WOOD[1]); o(x, y, 3.4, 2.6, WOOD[5]); o(x, y, 1.6, 1.2, WOOD[3])
    b(24, g - 30, 12, 2, 'f0f8fc'); b(14, g - 24, 6, 2, 'f0f8fc'); b(34, g - 24, 5, 1, 'f0f8fc'); keep('sledge', 29, g)
    for f in range(2):                                                                                     # an ice floe that rises and falls
        random.seed(90); begin(74, 36); y = 15 + f; edge = [(5, y), (14, y - 8), (32, y - 11), (52, y - 9), (68, y - 2), (62, y + 6), (44, y + 9), (22, y + 8)]
        poly([(a, e + 7) for a, e in edge], '2f5878'); poly([(a, e + 5) for a, e in edge], '6ea6c4'); poly([(a, e + 3) for a, e in edge], '9ccade'); poly(edge, 'd4e6f2'); poly([(37 + (a - 37) * .86, y - 1 + (e - y) * .8) for a, e in edge], 'f0f8fc'); l([(22, y - 3), (34, y + 1), (40, y + 6)], 'a9cbe0'); l([(34, y + 1), (50, y - 4)], 'a9cbe0'); poly([(20, y - 6), (32, y - 9), (44, y - 7), (30, y - 4)], 'ffffff'); keep(f'floe-{f}', 37, 16)
    random.seed(95); begin(30, 22); o(15, 11, 13, 8, 'c4dcea'); o(15, 11, 11, 6.4, '5b8fae'); o(15, 11.6, 9.6, 5.2, '143a56'); o(13, 10, 3, 1, '3a7090'); l([(20, 11), (28, 1)], WOOD[3], 1); b(6, 4, 3, 1, 'ffffff'); keep('icehole', 15, 14)


def ball_at(x, y): o(x, y, 4, 3, '453642'); o(x - .6, y - .8, 3, 2, '877177'); b(x - 2, y - 2, 2, 1, 'd2c0ac')
