"""The wedding, in four pictures: the market square at sunset, the vows under the arch, the ring and the kiss, painted with the
brushes of the opening story (story.py, vista.py) in the same pixels. The couple is painted by couple.py, hands.py and kiss.py, the
guests come from the finished sheet; UI/Story/WeddingScene moves them. Run after pack.py:
    python3 wedding.py [square vows ring kiss small couple]"""
import math, random, sys
import couple, finish, folk
from story import *
from couple import ROSES, LEAFY

BLUSH = 'fff0c8 ffdcb0 fcbc98 ea9490 c4748c 94608c'                        # evening clouds, light to dark
CREAM = 'a08a90 c8b4b0 e6d6cc f6ece0 fffaf0'.split()


def rosette(x, y, r, ramp, seed=0):
    """A rose: rings of petals, each petal light on its rolled edge and dark where the next one covers it."""
    px, w, h = v.pen(); cols = [hx(q) for q in ramp]; turn = seed * 1.7
    for j in range(math.ceil(-r), math.ceil(r) + 1):
        for i in range(math.ceil(-r), math.ceil(r) + 1):
            m = math.hypot(i, j) / r; a = math.atan2(j, i) + turn
            if m > 1.02 + .07 * math.cos(a * 5) or not (0 <= x + i < w and 0 <= y + j < h): continue
            light_ = -(i * .55 + j * .84) / r
            if r < 3: t = 3.1 + light_ * 1.7 - (1.2 if m < .3 else 0)
            else:                                                             # three rings of five, four and three petals; the heart is deep
                ring_, n, lo, hi = (0, 5, .64, 1.08) if m > .64 else (1, 4, .34, .64) if m > .34 else (2, 2, 0, .34); p = (a + ring_ * .9) * n / math.tau % 1; k = (m - lo) / (hi - lo); seam = min(p, 1 - p) * (m + .15) * r; t = 2.7 + light_ * 1.35 + 1.25 * (k - .55) + (.5 if ring_ == 1 else 0) - (1.5 if seam < .42 else 0) - (.9 if ring_ == 2 else 0)
            px[int(x + i), int(y + j)] = cols[int(clip(round(t), 0, 5))] + (255,)


def bud(x, y, seed):
    """Small white and yellow flowers between the roses."""
    a, c = (('fffaf0', 'f0b848'), ('fff0f4', 'f8d070'), ('d8c8f0', 'fff0c0'))[seed % 3]
    for i, j in ((-1, 0), (1, 0), (0, -1), (0, 1)): b(x + i, y + j, 1, 1, a)
    b(x, y, 1, 1, c)


def flowers(line, r, seed, thick=6, leaf=9, tones='12362f 1c4a36 2f6640 4f8a45 86b450 b4d46a', every=1.0):
    """Roses and leaves along a line of points; leaf and thick say how far they spread."""
    dice = random.Random(seed); random.seed(seed); canopy([(x + dice.uniform(-thick, thick) * .7, y + dice.uniform(-thick, thick) * .6, leaf * dice.uniform(.6, 1)) for x, y in line], tones.split(), None, .85)
    for n, (x, y) in enumerate(line):
        if dice.random() < every: rosette(round(x + dice.uniform(-thick, thick)), round(y + dice.uniform(-thick, thick) * .8), r * dice.uniform(.7, 1.15), ROSES[dice.choice((0, 0, 1, 1, 2))], n)
        if dice.random() < every * .8: bud(round(x + dice.uniform(-1, 1) * (thick + r)), round(y + dice.uniform(-1, 1) * (thick + r) * .8), n)


def arc(x0, x1, foot, top, step):
    """Up one post, over a round top and down the other."""
    mid, rad = (x0 + x1) / 2, (x1 - x0) / 2; y = top + rad; n = int(math.pi * rad / step); return [(x0, foot - i * step) for i in range(int((foot - y) / step))] + [(mid - rad * math.cos(math.pi * i / n), y - rad * math.sin(math.pi * i / n)) for i in range(n + 1)] + [(x1, y + i * step) for i in range(int((foot - y) / step))]


def lights(points, seed, drop=10, size=3):
    """Lanterns on a slack line, without the flags of a market day."""
    dice = random.Random(seed); d = kit.ImageDraw.Draw(kit.im)
    for (x0, y0), (x1, y1) in zip(points, points[1:]):
        n = max(8, int(abs(x1 - x0))); run = [(x0 + (x1 - x0) * i / n, y0 + (y1 - y0) * i / n + drop * 4 * (i / n) * (1 - i / n)) for i in range(n + 1)]; d.line(run, fill=hx('3a2434') + (255,))
        for i in range(8, n - 4, 15): x, y = map(round, run[i]); b(x - size // 2 - 1, y + 1, size + 2, size + 3, '5a3428'); b(x - size // 2, y + 2, size, size + 1, 'ffcf70'); b(x - size // 2, y + 2, max(1, size - 1), max(1, size - 1), 'fff4c4')


def evening(sun, size, water, seed, big=1):
    """Sky, clouds that drift, and the far shore with the sun's road over the lake."""
    name = ('square', 'vows')[big - 1]; begin(W, H); v.heaven('3a2a6c 5a3c84 86509a b8629a e07c8c f59c78 fcc07c fee0a0', 80 + seed, water + 6); v.orb(240, sun, size, 'fff8dc', 'ffd894', 4, 1.9)
    dice = random.Random(seed); [b(dice.randrange(W), dice.randrange(46), 1, 1, dice.choice(('c8b0e8', 'fff0ff', '9a84cc'))) for _ in range(50)]; keep(f'wed_{name}_sky')
    begin(WIDE, water); v.wisps(16, 'ffd8a8 f8b090 e08898', 80 + seed, 30, water - 20, (40, 150)); v.cumulus([(90, water - 46, 210, 44), (330, water - 28, 170, 34), (520, water - 58, 180, 46), (760, water - 26, 230, 44), (930, water - 66, 120, 30)], BLUSH, 81 + seed, 'f0a088', True, (0, -.4)); keep(f'wed_{name}_clouds')
    begin(W, water + 60); v.cliffs([(40, water - 74 * big, 110, 2.0), (440, water - 82 * big, 118, 2.2), (142, water - 34 * big, 60, 1.5), (344, water - 38 * big, 60, 1.6)], '543c74 6c4a82 885c90 a87496 c89098 e6b098 fcd4a4', 82 + seed, water, 'f4ac8c', 240, 1.1, None, fall=1.1, blur=.6)
    v.conifers(lambda x: water, '543e70 6a4c7c 865e88 a47690', 83 + seed, (5 * big, 12 * big), 4, hx('e09c8c')); rippled(water, water + 60, lambda x, y: True, '6a5496 8c649c b47a94 d89488 f4b480 fed898', 84 + seed, .42, .82, 'fff6d0'); px = kit.im.load()
    for y in range(water, water + 60):
        for x in range(W):
            k = abs(x - 240) / (12 * big + (y - water) * .8)
            if k < 1.25 and noise(x / 7, y * 1.3, 3) > .26 + k * .34: px[x, y] = lerp(px[x, y][:3], hx('fff6cc'), .88 - k * .4) + (255,)
    for x, g, s in ((178, water + 11, 1), (322, water + 14, -1), (92, water + 20, 1)): poly([(x, g), (x + 15, g), (x + 12, g + 4), (x + 3, g + 4)], '4a2e4c'); l([(x + 7, g - 1), (x + 7, g - 16)], '4a2e4c'); poly([(x + 8, g - 16), (x + 8 + 9 * s, g - 3), (x + 8, g - 2)], 'ffe6b8')
    keep(f'wed_{name}_shore')


def square():
    """The whole market square, dressed for the day: shops, lanterns, the arch before the lake, and the carpet."""
    evening(128, 27, 146, 1); begin(W, H); warm = dict(mul=(1.02, .90, .90), add=(8, 0, 6))
    for n, x, g in (('grand4', 8, 184), ('grand1', 118, 180), ('grand1', 362, 180), ('grand4', 474, 184)): put(n, x, g, mul=(.92, .72, .80), add=(20, 6, 18))
    for n, x, g in (('shop_Wedding', 58, 186), ('shop_Cake', 424, 187)): put(n, x, g, **warm)
    glow = lambda x, y: .36 * max(0, 1 - math.hypot((x - 240) / (70 + (y - 176) * 1.4), (y - 178) / 90)) + sum(.24 * max(0, 1 - math.hypot((x - a) / 56, (y - 202) / 24)) for a in (22, 104, 376, 458)); rows, y = [], 176
    while y < H: t = 3 + (y - 176) * .11; rows.append((round(y), max(3, round(t)), 0, W)); y += max(3, round(t))
    houses = kit.im.copy(); begin(W, H, 4); v.stones(rows, '3a2c4a 54405e 745a72 987886 bc9890 dcbc98 f6dcaa', 88, glow, wide=2.0, worn=.42); ground = kit.im; q, src = ground.load(), houses.load()
    for y in range(176, 189):
        for x in range(W):
            if src[x, y][3]: q[x, y] = (0, 0, 0, 0)
    kit.im = houses; kit.d = kit.ImageDraw.Draw(houses); houses.alpha_composite(ground); v.wall(112, 368, 172, 181, '3a2444 5a4060 7e6078 a88488 d4ac94 f6d8a4', 89, 5); v.stones([(169, 4, 110, 370)], '3a2444 8a6c80 b8948c e4c098 fce4ac', 90, wide=3)
    for i, (rx, ry, y) in enumerate(((78, 11, 199), (66, 9, 195), (54, 7, 191))):                  # three round steps under the arch
        for j in range(-ry, ry + 5):
            e = rx * math.sqrt(max(0, 1 - (min(j, 0) / ry) ** 2)) if j < 0 else rx * math.sqrt(max(0, 1 - (max(0, j - 4) / ry) ** 2)); f = rx * math.sqrt(max(0, 1 - (j / ry) ** 2)) if j <= ry else 0
            for x in range(round(240 - e), round(240 + e) + 1): top = abs(x - 240) <= f; k = .5 - (x - 240) / rx * .22 + (noise(x * .3, (y + j) * .6, i) - .5) * .2; kit.im.putpixel((x, y + j), v.ramp('6a4e6c 9a7686 c8a094 ecc8a4 fce6bc fff6d8')[int(clip((.62 if top else .16) + k * .42, 0, .999) * 6)] + (255,))
    red = [hx(c) for c in '5a1030 7c1838 a42644 c83c50 e45c60 f88c78'.split()]                     # the carpet: along the square, then up the steps
    for y in range(203, 221):
        for x in range(0, 292):
            end = 291 - ((y - 212) / 9) ** 2 * 9
            if x > end: continue
            t = 3.1 + 1.1 * (noise(x * .10, y * .22, 5) - .5) * 2 + .8 * max(0, 1 - abs(x - 240) / 90); c = red[int(clip(t, 1, 5))]
            if y in (204, 205, 218, 219) or x > end - 3: c = hx('f8d480' if (x + y) % 5 else 'c88c3c')
            if y in (203, 220): c = red[0]
            kit.im.putpixel((x, y), c + (255,))
    for y in range(186, 204):
        e = 13 + (y - 186) * .5
        for x in range(round(240 - e), round(240 + e) + 1): fold = y in (191, 195, 199); kit.im.putpixel((x, y), hx('f8d480') + (255,) if abs(x - 240) > e - 2 else red[2 if fold else 4 if (y % 4 == 0) else 3] + (255,))
    dice = random.Random(9); [b(dice.uniform(4, 284), dice.uniform(205, 218), dice.choice((1, 2)), 1, dice.choice(('ffd0d8', 'fff0e8', 'f8a0b0', 'ffe0b0'))) for _ in range(90)]; [b(240 + dice.uniform(-9, 9), dice.uniform(188, 202), 1, 1, dice.choice(('ffd0d8', 'fff0e8'))) for _ in range(16)]
    for x0 in (196, 284): v.beam(x0 - 2, 116, x0 + 3, 192, '6a4a5a a07c7c d8b8a0 fae8cc fffaf0', x0)
    flowers(arc(196, 284, 190, 72, 5), 3.6, 12, 4, 7); flowers([(196 + 88 * i / 16, 116 - 44 * math.sin(math.pi * i / 16)) for i in range(17)], 4.2, 13, 4, 5); [flowers([(x, 190), (x + 5, 187), (x - 5, 188), (x + 2, 183)], 3.6, x, 4, 7) for x in (194, 286)]
    for i in range(9): x = 240 + (i - 4) * 9; l([(x, 74 + abs(i - 4) * 3), (x, 86 + abs(i - 4) * 5 + i % 2 * 5)], 'f6d8c0'); rosette(x, 87 + abs(i - 4) * 5 + i % 2 * 5, 2, ROSES[i % 3])
    lights([(0, 66), (94, 92), (196, 74)], 5); lights([(284, 74), (386, 92), (480, 64)], 6); lights([(0, 100), (112, 116), (196, 108)], 7, 8); lights([(284, 108), (368, 116), (480, 98)], 8, 8)
    for x in (22, 104, 376, 458): put('lamp', x, 204); flowers([(x - 4, 200), (x + 4, 200), (x, 197), (x, 178)], 2.8, x, 3, 5)
    for x, k in ((142, 1), (170, 2), (312, 3), (340, 4)):                                          # stands of flowers beside the steps
        poly([(x - 3, 184), (x + 4, 184), (x + 2, 203), (x - 1, 203)], 'd8b8a0'); l([(x - 3, 184), (x - 1, 203)], 'fff4dc'); l([(x + 3, 185), (x + 2, 203)], 'a07c7c'); b(x - 4, 202, 9, 2, 'c8a094'); flowers([(x, 181), (x - 5, 179), (x + 5, 179), (x, 174), (x - 3, 176), (x + 4, 175)], 3.4, k, 3, 6)
    keep('wed_square')
    begin(W, 100, 9); [flowers([(x + i * 7, 88 - 26 * math.exp(-((x + i * 7 - a) / 52) ** 2) + j * 9) for i in range(20) for j in range(4)], 5, x + 7, 6, 11, every=.8) for x, a in ((-16, -6), (356, 486))]; keep('wed_square_front')


def vows():
    """Close under the arch: posts wound with roses, the lake behind."""
    evening(134, 46, 170, 9, 2); begin(W, H); rail = 206; v.stones([(226, 10, 0, W), (236, 12, 0, W), (248, 22, 0, W)], '54405e 745a72 987886 bc9890 dcbc98 f6dcaa', 91, lambda x, y: .3 * max(0, 1 - abs(x - 240) / 170), wide=2.4)
    v.stones([(rail - 8, 8, 0, W)], '4a3050 8a6c80 b8948c e4c098 fce4ac', 92, wide=4)
    for i in range(33): x = 7 + i * 15; [kit.im.paste(hx(c) + (255,), (x + a, rail + j, x + a + 1, rail + j + 1)) for j in range(20) for a, c in zip(range(-round(2 + 2.4 * math.sin(j / 19 * math.pi)), round(3 + 2.4 * math.sin(j / 19 * math.pi))), ('6a4e6c', 'fce4c0', 'ecc8a4', 'ecc8a4', 'c8a094', 'a8808c', '8a6478', '6a4e6c', '6a4e6c'))]
    for x0 in (16, 446): v.beam(x0, 0, x0 + 18, 236, '5a3c50 8a6470 bc9890 e8ccb0 fff0d8 fffaf0', x0)
    dice = random.Random(3)
    for x0, s in ((25, 1), (455, -1)): flowers([(x0 + 9 * math.sin(i * .36) * s, 8 + i * 5.6) for i in range(40)], 5.6, x0, 8, 11); flowers([(x0 + q * 8, 226 + (abs(q) * 3) % 7 - 5 * (q == 0)) for q in range(-3, 4)] + [(x0 - 8, 212), (x0 + 8, 213), (x0, 206)], 6.6, x0 + 1, 7, 14)
    flowers([(i * 6.5, 8 + 15 * abs(math.cos(i * 6.5 / 480 * math.pi)) + 5 * math.sin(i * .5)) for i in range(76)], 5.4, 21, 9, 13); flowers([(i * 9, 4 + 12 * abs(math.cos(i * 9 / 480 * math.pi))) for i in range(55)], 6.6, 22, 7, 10)
    for i in range(13):
        x = 60 + i * 30; n = 22 + 15 * abs(math.cos(x / 480 * math.pi)) + i % 3 * 9; l([(x, 14), (x, n)], '5a8a4a')
        for j in range(16, int(n), 6): rosette(x + (j // 6 % 2) * 2 - 1, j, 2, LEAFY)
        rosette(x, round(n), 4, ROSES[i % 3], i)
    keep('wed_vows'); begin(W, 60, 9); lights([(0, 2), (160, 20), (320, 20), (480, 2)], 3, 12, 5); keep('wed_vows_lights')


def ring():
    """Only the evening sky behind the two hands: the low sun, clouds at its feet, lanterns above and roses below."""
    begin(W, H); v.heaven('3a2468 5c3480 8a4890 bc6090 e0808c f4a888 fcd0a0 fee4b8', 95, 256); stars_ = random.Random(4); [b(stars_.randrange(W), stars_.randrange(60), 1, 1, stars_.choice(('c8b0e8', 'fff0ff', '9a84cc'))) for _ in range(60)]; v.orb(240, 122, 62, 'fff4d0', 'ffcf94', 5, 1.8); v.wisps(16, 'ffe0b8 fcbc9c f09c94', 97, 24, 190, (60, 170), False)
    v.cumulus([(60, 226, 230, 74), (420, 226, 230, 80), (240, 236, 240, 40), (400, 84, 110, 24), (74, 70, 120, 26)], BLUSH, 98, 'fcb090', False, (0, -.5)); lights([(-6, 6), (120, 24), (240, 12)], 3, 14, 5); lights([(240, 12), (360, 24), (486, 6)], 4, 14, 5)
    [flowers([(x + i * 6.4, 262 - 26 * math.exp(-((x + i * 6.4 - a) / 60) ** 2) + j * 9) for i in range(18) for j in range(4)], 6.4, x + 9, 6, 12, every=.8) for x, a in ((-12, 0), (376, 480))]; keep('wed_ring_back')
    for f in range(4):                                                    # the flash of the stone
        begin(96, 96, f); px = kit.im.load(); n = (10, 26, 40, 22)[f]
        for y in range(96):
            for x in range(96):
                u, w_ = abs(x - 48), abs(y - 48); t = max((1 - u / n) * (w_ <= max(0, 2.6 - u * .10)), (1 - w_ / n) * (u <= max(0, 2.6 - w_ * .10)), (1 - (u + w_) / n / 1.0) * (abs(u - w_) < 1.5) * .9, .5 * (math.hypot(u, w_) < n * .22))
                if t > .04: px[x, y] = (255, 255, 246 if t > .4 else 214, int(min(1, t * 1.7) * 5) * 51)
        keep(f'wed_flash-{f}')


def kiss():
    """The sun behind the two of them, and clouds like petals."""
    begin(W, H); v.heaven('5a3a86 8a4c98 bc629c e8808c fba078 fec488 fee2ac', 96, 236); v.orb(240, 116, 84, 'fff6d8', 'ffe0a4', 5, 1.7); keep('wed_kiss_sky')
    begin(WIDE, 236); v.wisps(18, 'ffe0b8 fcbc9c f09c94', 97, 20, 200, (60, 180)); v.cumulus([(60, 206, 260, 70), (300, 232, 240, 60), (560, 214, 260, 76), (820, 230, 280, 66), (420, 110, 120, 26), (900, 96, 140, 30)], BLUSH, 98, 'fcb090', True, (0, -.5)); keep('wed_kiss_clouds')
    v.shafts(W, 236, [(70, 30, .5), (150, 44, .25), (236, 36, 0), (330, 44, -.25), (410, 30, -.5)], 'fff0c0', 46, 7); keep('wed_kiss_rays')
    begin(W, 90, 9); [flowers([(x + i * 6.4, 76 - 34 * math.exp(-((x + i * 6.4 - a) / 70) ** 2) + j * 9) for i in range(21) for j in range(5)], 6.4, x + 9, 6, 12, every=.8) for x, a in ((-12, 0), (360, 480))]; keep('wed_kiss_front')
    for f in range(2):                                                    # a white dove, flying to the right
        begin(32, 26, f); up = 1 - 2 * f; wing = lambda x, col: poly([(x, 13), (x - 3, 13 - 5 * up), (x - 8, 13 - 11 * up), (x - 4, 13 - 11 * up), (x + 2, 13 - 9 * up), (x + 6, 13 - 4 * up), (x + 6, 13)], col)
        wing(16, 'c8b4cc'); poly([(8, 13), (0, 11), (2, 13), (0, 15), (3, 16), (9, 16)], 'e4d8e4'); poly([(6, 13), (12, 11), (20, 11), (24, 13), (20, 17), (12, 17)], 'fffaf4'); poly([(20, 10), (23, 8), (26, 9), (27, 12), (24, 15), (19, 14)], 'ffffff'); l([(9, 16), (19, 17)], 'd8c8dc'); b(27, 11, 3, 1, 'f0a050'); b(25, 10, 1, 1, '3a2030'); wing(13, 'ffffff'); l([(9, 13 - 8 * up), (13, 13 - 2 * up)], 'e4d8e4'); keep(f'wed_dove-{f}')
    for n, r, c in (('a', 9, ('a02048', 'e84870', 'ff8ca0', 'fff0f0')), ('b', 6, ('b04068', 'ff88a4', 'ffc0cc', 'ffffff'))):
        begin(r * 2 + 3, r * 2 + 3); px = kit.im.load(); m = r + 1
        for y in range(r * 2 + 3):
            for x in range(r * 2 + 3):
                u, w_ = (x - m) / r * 1.18, -(y - m - r * .06) / r * 1.18; k = (u * u + w_ * w_ - 1) ** 3 - u * u * w_ ** 3
                if k <= 0: px[x, y] = hx(c[3] if -.55 < u < -.25 and .35 < w_ < .7 else c[2] if u + -w_ < -.35 else c[0] if u - w_ > .85 else c[1]) + (255,)
        keep('wed_heart_' + n)


def folk_in_white():
    """The nine who can say yes as they walk down the carpet; the hero is put together from Merchant.png in the same clothes."""
    for name, (skin, hair, style, eyes, accent, lady) in couple.SPOUSES.items():
        for f in range(3):
            kit.begin(folk.W, folk.H); dressed(skin, hair, style, eyes, accent, lady, f); folk.front_hair(style, hair, -int(f > 0))
            if lady: wreath(-int(f > 0))
            finish.finish(kit.im, 'hero').save(os.path.join(OUT, 'Wedding', f'walk_{name}-{f}.png'), optimize=True)


def train(f): sw = (0, 1, -1)[f]; dy = -int(f > 0); folk.shape(folk.move(folk.P((10, 28), (24, 28), (28 - sw, 40), (21, 42 - dy), (14, 41), (5 - sw * 2, 42), (8, 33)), 0, dy), 'f6eef6', 2.5, 1.0, .6, lambda x, y: .9 * math.sin(x * 1.1 + y * .1))


def dressed(skin, hair, style, eyes, accent, lady, f, veiled=True):
    """Body and back hair of a walker in wedding clothes."""
    keep_ = folk.keep; folk.keep = lambda *a: None
    try:
        if lady: folk.figure('walk', skin, hair, style, eyes, 'f0e6ea', 'f0e6ea', 'e8d8dc', 'dress', accent, cape='f6eef6' if veiled else None, lady=True, only=(f,)); dy = -int(f > 0); [rosette(24 + a, 33 + e + dy, 2.2, ROSES[i % 2 * 1 if i < 4 else 2], i) for i, (a, e) in enumerate(((-2, 0), (2, -1), (0, -3), (1, 2), (-2, 3)))]
        else: folk.figure('walk', skin, hair, style, eyes, '2a3460', '2a3460', '1c1a2c', 'jacket', 'f0c050', shirt=accent, only=(f,)); folk.dot(12, 30 - int(f > 0), 'e04868', 2, 2); folk.dot(12, 30 - int(f > 0), 'ffa0b0')
    finally: folk.keep = keep_


def wreath(dy):
    for i, x in enumerate((6, 10, 14, 18, 22, 25)): rosette(x, 11 + abs(x - 15) // 4 + dy, 1.9, ROSES[(1, 0, 2)[i % 3]], i)


if __name__ == '__main__':
    todo = sys.argv[1:] or ['square', 'vows', 'ring', 'kiss', 'small', 'couple']
    for n in todo: {'square': square, 'vows': vows, 'ring': ring, 'kiss': kiss, 'small': folk_in_white, 'couple': couple.make_couple}[n]()
