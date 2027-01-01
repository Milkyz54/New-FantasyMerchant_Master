"""The sweet houses from inside, and the tea room under the Pouring Pot. paw_inside.py paints them with its other rooms."""
import paw_sweets as sw
from paw_inside import *
from rooms import SKY as SKIES

BISCUIT = ['4e2812', '7a441e', 'a8662e', 'c88a48', 'e2b070', 'f8d8a4']; WHITE_ = ['8a6a70', 'bc9c9c', 'e0c8bc', 'f4e6d6', 'fcf6ea', 'ffffff']; MINTY = ['1e4c4a', '3a7c74', '62ae9e', '8ed2be', 'b6e8d6', 'e4fff2']; ROSY = ['6e2844', 'a64a70', 'd67694', 'f29cb0', 'fabec8', 'ffe6e4']; LILA = ['3a2a5e', '604894', '8c74be', 'b29cda', 'd2c2ee', 'f2eafe']; CUST = ['74440f', 'ac741e', 'dca638', 'f6ca5c', 'fde08c', 'fff4c4']; COCOA = ['1c0c0c', '3a1a12', '5e2e1e', '844a2c', 'ac6a42', 'e0ae80']; CARA = ['42160a', '72300e', 'a65216', 'd07a24', 'ee9f40', 'ffd888']; SKYE = ['1e3a64', '3a6296', '6494c4', '90bce2', 'bcdaf4', 'eef8ff']


def icing(ramp=WHITE_, y=9, low=4, high=13, step=17, seed=2):
    """What has run down the wall from the ceiling, and will never quite arrive."""
    dice = random.Random(seed); x = SIDE
    while x < W - SIDE:
        w = dice.randint(step - 5, step + 5); deep = dice.uniform(low, high)
        for i in range(w):
            if x + i >= W - SIDE: break
            q = (i + .5 - w / 2) / (w / 2); e = 3 + deep * math.sqrt(1 - q * q)
            for j in range(int(e) + 1): put(x + i, y + j, ramp, 4.6 - q * .8 - (1.9 if j > e - 1.6 else 0) + (.6 if j == 0 else 0))
            [kit.im.load().__setitem__((x + i, y + int(e) + k), tuple(round(v * (.70 + .09 * k)) for v in kit.im.load()[x + i, y + int(e) + k][:3]) + (255,)) for k in (1, 2, 3)]
        x += w


def coat_(ramp, kind='dot', ink=None): papered(SIDE, W - SIDE, 0, 62, ramp, kind, ink, .2)
def panels(ramp, ends=sw.BERRY):
    """The lower wall: boards of sugar between sticks of rock."""
    wainscot(SIDE, W - SIDE, 60, TOP, ramp); [sw.cane(x, 60, x, TOP, 5, ends) for x in range(SIDE + 14, W - SIDE, 58)]


def macaroon(r, x, g, w, ramp, solid_=True, who=None, fill=WHITE_):
    """To sit on, and larger ones to sleep on."""
    h = max(4, w * .16); ball(x, g - h * .9, w / 2, h, ramp, -.5); face(x - w / 2 + 1, g - h * 1.9, w - 2, h * .7, lambda a, e: tone(fill, 3.8 - e * .5 - a / w)); ball(x, g - h * 2.4, w / 2, h * 1.05, ramp, .5); [put(x - w / 2 + 2 + i, g - h * 1.75 + (i * 7 % 3 == 0), ramp, 4.4 - i / w * 2) for i in range(int(w) - 4)]
    if solid_: r.hard(x - w / 2, g - h * 1.7, x + w / 2, g + 1)
    if who: r.cat(x, g - h * 2.1, who)


def teacup(r, x, g, ramp, flower, who='sleep', k=1.0, solid_=True):
    """A cup as large as a bed."""
    w, h = 24 * k, 22 * k; ball(x, g - 3 * k, w * 1.25, 5 * k, ramp, .6); ball(x, g - 4 * k, w * .9, 3 * k, ramp, -.6, line=False)
    kit.d.arc((x + w * .7, g - h - 2 * k, x + w * 1.45, g - 6 * k), 230, 480, fill=tone(ramp, .4), width=int(6 * k)); kit.d.arc((x + w * .72, g - h - 1 * k, x + w * 1.42, g - 7 * k), 230, 480, fill=tone(ramp, 4.2), width=int(3 * k))
    for j in range(int(h)):
        t = j / h; hw = w * (1 - .40 * t ** 2.2)
        for i in range(-int(hw), int(hw) + 1): u = i / hw; put(x + i, g - h - 2 * k + j, ramp, .4 if abs(u) > .97 or j > h - 1.5 else 4.6 - (u + 1) * 1.05 - t * .8)
    face(x - w, g - h - 7 * k, w * 2 + 1, 11 * k, lambda a, e: None if math.hypot((a - w) / w, (e - 5 * k) / (5 * k)) > 1 else tone(BRASS, 4.4) if math.hypot((a - w) / w, (e - 5 * k) / (5 * k)) > .88 else tone(ROSE, 3.4 + (noise(a * .3, e * .5, 3) - .5) - e * .05)); sw.flower(x - w * .30, g - h * .52, 5 * k, flower); sw.flower(x + w * .22, g - h * .42, 4 * k, sw.LEMON); [b(x - w * .30 + a, g - h * .52 + e, 2, 1, '62ae9e') for a, e in ((-7 * k, 2), (6 * k, 3))]
    if solid_: r.hard(x - w, g - 11 * k, x + w, g + 1)
    if who: r.cat(x, g - h + 2 * k, who)


def bigcake(r, x, g, tiers, seed=1, top='berry', up=0):
    """A cake of so many tiers: (half width, height, ramp). Where one passes close in front of it, what is hard lies so much further up."""
    y = g; ball(x, g - 2, tiers[0][0] + 9, 5, WHITE_, .2)
    for n, (w, h, ramp) in enumerate(tiers):
        for j in range(h):
            for i in range(-w, w + 1): u = i / w; put(x + i, y - j - 3 + round(3 * math.sqrt(1 - u * u)), ramp, .4 if abs(u) > .98 else 4.3 - (u + 1) * 1.1 - (.6 if j % 9 == 0 else 0))
        y -= h; face(x - w, y - 3, w * 2 + 1, 7, lambda a, e, w=w: None if math.hypot((a - w) / w, (e - 3) / 3.4) > 1 else tone(WHITE_, 4.6)); sw.drip(x, y, w, 3, sw.CREAM, seed + n, 2, 7, 9, 3); [sw.ball(x + q * w / 3.4, y + 1 + (3 - abs(q)) * .7, 2.6, c_) for q, c_ in zip(range(-3, 4), sw.CANDY)] if n else None
    sw.ball(x, y - 6, 5, sw.BERRY); r.hard(x - tiers[0][0] - 6, g - 8 - up, x + tiers[0][0] + 6, g + 1 - up)


def ginger(r, x, wide=70, high=70, seed=4):
    """A hearth of gingerbread, and in it a real fire."""
    hearth(x, TOP, wide, high, stones_=['4e2812', '6e3a1a', '94562a', 'b8783e', 'd49c5c', 'ecc48c', 'fae0b0'], mantel=('cupcake', 'cake'), seed=seed); y = TOP - high + 14
    for i in range(-wide // 2 - 4, wide // 2 + 5): e = 4 + 4 * abs(math.sin(i * .33 + seed)); [put(x + i, y + j, WHITE_, 4.7 - (2 if j > e - 1.6 else 0)) for j in range(int(e))]
    [sw.gum(x + a, y, 4, sw.CANDY[(i + seed) % 7]) for i, a in enumerate(range(-wide // 2 + 4, wide // 2 - 2, 12))]
    [kit.d.polygon([(x + a - w, TOP - 6), (x + a - w * .7, TOP - 6 - h * .5), (x + a + 1, TOP - 6 - h), (x + a + w * .8, TOP - 6 - h * .45), (x + a + w, TOP - 6)], fill='#' + c_) for c_, w, h, a in (('b4400c', 13, 22, 0), ('e87020', 10, 18, -1), ('f8b03c', 7, 13, 1), ('ffe898', 4, 8, 0))]; lamp(x, TOP - 14, 54); r.light(x, TOP - 8, 130, .75)


def cupboard(r, x, w, h, kinds, seed, ramp, rows=3):
    """A cupboard with a hood of icing."""
    case(r, x, TOP + 7, w, h, kinds, seed, ramp, rows); [[put(x - 2 + i, TOP + 7 - h - 1 + j, WHITE_, 4.6 - (2 if j > 3 + 3 * abs(math.sin(i * .5)) - 1.4 else 0)) for j in range(int(3 + 3 * abs(math.sin(i * .5))))] for i in range(w + 4)]


def cones(x, y, ramps, gap=9):
    """Ices in a rack."""
    for i, c_ in enumerate(ramps): q = x + i * gap; kit.d.polygon([(q - 4, y), (q + 4, y), (q, y + 10)], fill=tone(CARA, 1)); kit.d.polygon([(q - 3, y), (q + 3, y), (q, y + 8)], fill=tone(BISCUIT, 4)); ball(q, y - 3, 4.4, 4.2, c_, .5)


def cup():
    """The cupcake: strawberry, and somebody has licked the lamp."""
    r = Inside('cup', .56, (.62, .48, .62), (1.10, 1.0, .90), REDWOOD); coat_(ROSY, 'dot', WHITE_); panels(ROSY); catpane(76, 40, 17, 'hill', ROSE, 2); catpane(308, 40, 17, 'hill', ROSE, 5); icing(); ginger(r, 192); checked(SIDE, W - SIDE, TOP, LOW, WHITE_, ROSY, 18, 3, .1)
    rug(192, 158, 126, 58, ROSE, GOLD, 'heart', True); macaroon(r, 132, 134, 40, ROSY, who='sleep'); macaroon(r, 252, 134, 40, MINTY, who='groom'); cupboard(r, 18, 46, 56, ('cupcake', 'cake'), 3, WHITEWOOD, 3); cupboard(r, 320, 46, 56, ('cupcake', 'jar'), 6, WHITEWOOD, 3)
    low_table(r, 74, 168, 76, 20, ROSE, lambda y: [cupcake(42 + i * 16, y - 1, random.Random(i + 2)) for i in range(4)]); bigcake(r, 318, 178, ((26, 15, WHITE_), (18, 13, ROSY), (10, 11, MINTY)), 3); [sw.lolly(x, 198, 7, c_, 24) for x, c_ in ((24, sw.BERRY), (358, sw.MINT))]; r.hard(18, 192, 30, 199); r.hard(352, 192, 364, 199); r.light(74, 146, 70, .4); r.light(318, 150, 76, .4); r.cat(192, 156, 'sleep'); r.lanterns(118, 266, reach=112); r.closer(192, 98); r.close()


def shells():
    """The macaron: everything in it is round, has two halves, and is soft in the middle."""
    r = Inside('shells', .52, (.54, .48, .72), (1.10, 1.0, .92), WHITEWOOD); coat_(LILA, 'damask', WHITE_); panels(WHITEWOOD, sw.LILAC); catpane(192, 36, 21, 'sea', VIOLET, 3); icing(LILA, seed=5); boarded(SIDE, W - SIDE, TOP, LOW, WHITEWOOD, 14, 5, -.2)
    for x, sd in ((58, 1), (326, 4)):                                                # towers of macarons, one more colour every year
        for j in range(5): [ball(x + (i - (4 - j) / 2) * 12, 82 - j * 10, 6.4, 2.6, (ROSY, MINTY, CUST, LILA, SKYE)[(i + j + sd) % 5], -.2) or ball(x + (i - (4 - j) / 2) * 12, 78 - j * 10, 6.4, 2.8, (ROSY, MINTY, CUST, LILA, SKYE)[(i + j + sd) % 5], .5) for i in range(5 - j)]
        timber(x - 34, 86, 68, 9, WHITEWOOD, .4, True); r.hard(x - 34, 84, x + 34, 96)
    rug(192, 164, 150, 62, VIOLET, WHITE_, 'star', True); macaroon(r, 192, 146, 84, LILA, who='sleep', fill=ROSY); [macaroon(r, x, 184, 26, c_) for x, c_ in ((132, MINTY), (252, CUST))]; [macaroon(r, x, 150, 48, c_, who=h) for x, c_, h in ((62, ROSY, 'sleep'), (322, SKYE, 'sit'))]; [macaroon(r, x, y, 18, c_, False) for x, y, c_ in ((36, 196, LILA), (58, 199, CUST), (346, 197, ROSY), (326, 200, MINTY))]; r.hard(26, 188, 68, 199); r.hard(316, 188, 356, 199)
    [(seam([(q, 100), (q, 128)], BRASS, 2, 2), ball(q, 98, 11, 8, GOLD, 1.2), lamp(q, 100, 50), r.light(q, 104, 92, .55), ball(q, 128, 8, 3, BRASS, 0), r.hard(q - 8, 122, q + 8, 131)) for q in (116, 268)]; r.lanterns(120, 264, reach=116); r.light(192, 150, 150, .36); r.closer(58, 104); r.close()


def ices():
    """The ice: a counter with every flavour, also fish."""
    r = Inside('ices', .54, (.50, .56, .76), (1.08, 1.02, .92), WHITEWOOD); coat_(SKYE, 'star', WHITE_); face(SIDE, 46, W - SIDE * 2, TOP - 46, lambda a, e: tone(WHITE_ if (a // 10 + e // 10) % 2 else SKYE, .9 if a % 10 == 0 or e % 10 == 0 else 3.9)); icing(ROSY, seed=8, high=16); checked(SIDE, W - SIDE, TOP, LOW, WHITE_, SKYE, 18, 7, .1)
    [(timber(x, 34, 56, 4, WHITEWOOD, .8, True), cones(x + 9, 24, c_)) for x, c_ in ((24, (ROSY, CUST, MINTY, LILA, COCOA)), (86, (SKYE, WHITE_, ROSY, CUST, MINTY)), (246, (LILA, COCOA, ROSY, MINTY, SKYE)), (308, (CUST, ROSY, WHITE_, LILA, MINTY)))]
    # a sundae as high as the wall
    kit.d.polygon([(168, 46), (216, 46), (202, 88), (182, 88)], fill=tone(GLASS, 1)); kit.d.polygon([(171, 48), (213, 48), (200, 86), (184, 86)], fill=tone(ROSY, 3.4)); kit.d.polygon([(175, 60), (209, 60), (203, 78), (181, 78)], fill=tone(WHITE_, 4)); tube(188, 88, 8, 14, GLASS, .4); ball(192, 103, 20, 4, GLASS, .4); [ball(192 + a, 40 - e, 14, 12, c_, .4) for a, e, c_ in ((-13, 0, ROSY), (13, 0, MINTY), (0, 11, WHITE_))]; ball(192, 18, 5, 5, RED, .8); [ear(192 + q * 9, 22, 10, 11, SHINGLE['pink'], q) for q in (-1, 1)]; [o(192 + q * 5, 30, 1.6, 2, '2c1420') for q in (-1, 1)]; nose(192, 32, .7); r.hard(170, 90, 214, 108); r.light(192, 50, 110, .5)
    planked(96, 116, 192, 30, WHITEWOOD, 12, .2); timber(92, 112, 200, 6, ROSY, .7, True); face(104, 122, 176, 14, lambda a, e: tone(GLASS, .5) if a % 22 in (0, 21) or e in (0, 13) else tone((ROSY, MINTY, CUST, LILA, WHITE_, COCOA, SKYE, ROSY)[a // 22], 3.4 + (noise(a * .4, e * .5, 3) - .5) * 1.6 - e * .05)); r.hard(92, 118, 292, 147); cones(120, 104, (ROSY, MINTY, CUST), 10); r.cat(250, 112, 'sit')
    [(macaroon(r, x, 176, 26, c_, False), r.hard(x - 13, 161, x + 13, 169)) for x, c_ in ((132, ROSY), (192, MINTY), (252, CUST))]; nest_(r, 50, 142, SKYE, 'sleep'); nest_(r, 334, 142, ROSE, 'sleep'); low_table(r, 48, 186, 54, 18, BLUE, lambda y: cones(34, y - 7, (WHITE_, ROSY, SKYE), 14)); low_table(r, 336, 186, 54, 18, BLUE, lambda y: cones(322, y - 7, (LILA, CUST, MINTY), 14)); r.lanterns(74, 146, 238, 310, reach=104, k=.5); r.closer(192, 154); r.close()
    r.hard_[1] = (100, 118, 284, 147)                                            # painted as it is, but one gets past both of its ends


def cake_():
    """The layer cake: a party that has been going on since somebody was born."""
    r = Inside('cake', .54, (.52, .58, .62), (1.10, 1.02, .90), REDWOOD); framed(SIDE, W - SIDE, 9, 62, 'mint', (14, 140, 244, 370)); panels(ROSY); [catpane(x, 38, 17, 'sea', ROSE, x) for x in (78, 306)]; icing(seed=11); ginger(r, 192, 66, 66, 6); boarded(SIDE, W - SIDE, TOP, LOW, PINE, 13, 9, .3)
    garland(SIDE + 4, 150, 10, 8, (RED, GOLD, TEAL, ROSE, BLUE), 11); garland(234, W - SIDE - 4, 10, 8, (BLUE, ROSE, TEAL, GOLD, RED), 11); rug(192, 164, 170, 66, TEAL, WHITE_, 'paw', True); bigcake(r, 192, 172, ((40, 17, MINTY), (30, 16, ROSY), (20, 14, WHITE_), (10, 11, ROSY)), 5, up=4); r.light(192, 130, 120, .5); [(b(192 + a, 108 - abs(a) // 3, 2, 7, 'fffaf0'), o(192.5 + a, 106 - abs(a) // 3, 1.4, 2.2, 'ffd860'), lamp(192 + a, 106 - abs(a) // 3, 20)) for a in (-7, 7)]
    [macaroon(r, x, y, 26, c_, who=h) for x, y, c_, h in ((124, 158, ROSY, 'sit'), (260, 158, CUST, 'sit'))]; nest_(r, 60, 142, ROSE, 'sleep', 1.1); nest_(r, 324, 142, TEAL, 'sleep', 1.1); [(gift(x, y, random.Random(x)), 0) for x, y in ((22, 192), (34, 194), (28, 184), (340, 193), (352, 190), (346, 182))]; r.hard(20, 184, 46, 196); r.hard(338, 184, 364, 196); cupboard(r, 18, 36, 48, ('cake', 'cupcake'), 4, WHITEWOOD, 2); cupboard(r, 330, 36, 48, ('cake', 'jar'), 7, WHITEWOOD, 2); r.cat(84, 184, 'groom'); r.lanterns(118, 266, reach=112); r.closer(192, 180); r.close()


def eclair_():
    """The eclair: long, dark and warm, and along the wall everything that is baked at night."""
    r = Inside('cocoa', .44, (.52, .44, .58), (1.14, 1.0, .82), COCOA); planked(SIDE, 0, W - SIDE * 2, 62, COCOA, 22, .3); wainscot(SIDE, W - SIDE, 60, TOP, BISCUIT); [face(x - 15, 20, 31, 31, lambda a, e: None if math.hypot(a - 15, e - 15) > 15.5 else tone(CARA, 4.4 - (a + e) / 22) if math.hypot(a - 15, e - 15) > 12 else tone(MOON, 4.4) if math.hypot(a - 20, e - 10) < 3.6 else tone(NIGHTS, 1.4 + e * .15)) or [ear(x + q * 10, 23, 11, 11, CARA, q) for q in (-1, 1)] or r.light(x, 36, 60, .3) for x in (40, 120, 264, 344)]; icing(CUST, seed=3, high=11); boarded(SIDE, W - SIDE, TOP, LOW, COCOA, 13, 4, 1.2); ginger(r, 192, 74, 72, 2)
    for x0, sd in ((28, 1), (236, 5)): planked(x0, 108, 120, 28, BISCUIT, 12, 0); timber(x0 - 4, 104, 128, 6, COCOA, .9, True); dice = random.Random(sd); stock(x0, x0 + 118, 105, ('loaf', 'cupcake', 'cake', 'jar'), dice, 3); r.hard(x0 - 4, 110, x0 + 124, 137); [sw.gum(x0 + 12 + i * 24, 128, 5, sw.CANDY[i]) for i in range(5)]
    fishrug(192, 166, 126, 48, CARA, CUST); nest_(r, 66, 182, ORANGE, 'sleep', 1.15); nest_(r, 318, 182, GOLD, 'sleep', 1.15); r.cat(192, 160, 'sleep'); r.cat(126, 162, 'groom'); [sack(140 + i * 104, 198, random.Random(i), 15, 18, CREAM) for i in range(2)]; r.hard(138, 188, 157, 199); r.hard(242, 188, 261, 199); r.lanterns(80, 304, reach=124); r.light(192, 120, 150, .4); r.closer(192, 98); r.close()


def flan():
    """The pudding: in its middle a warm bath of caramel. Nobody has ever washed in it."""
    r = Inside('flan', .52, (.58, .50, .56), (1.12, 1.02, .84), OAK); coat_(CUST, 'dot', WHITE_); panels(CARA, sw.CARAMEL); catpane(192, 36, 21, 'hill', ORANGE, 4); icing(CARA, seed=7, high=18); flagged(SIDE, W - SIDE, TOP, LOW, ['7a4a1c', '9c6a2c', 'c08c44', 'dcac60', 'f0cc84', 'fce8b4'], 24, 5)
    face(116, 112, 152, 66, lambda a, e: None if math.hypot((a - 75.5) / 76, (e - 32.5) / 33) > 1 else tone(CUST, 4.6 - e * .03 - (1.6 if a % 19 == 0 else 0)) if math.hypot((a - 75.5) / 76, (e - 32.5) / 33) > .84 else tone(CARA, 1.2) if math.hypot((a - 75.5) / 76, (e - 32.5) / 33) > .81 else tone(CARA, 3.3 + (1.3 if noise(a * .10, e * .5, 6) > .64 else 0) - e * .012)); [seam([(166 + i * 16, 128 - i % 2 * 3), (168 + i * 16, 118 - i % 2 * 3), (165 + i * 16, 108)], WHITE_, 4) for i in range(4)]; r.hard(118, 118, 266, 169); r.light(192, 142, 120, .5)
    [guest_(who, x, y) for who, x, y in (('s2', 158, 146), ('s9', 222, 150))]; ball(192, 160, 9, 4, CUST, .6); ball(192, 156, 6, 3, CARA, .6); sw.ball(192, 151, 2.4, sw.BERRY)
    [(cushion(x - 26, 128, 52, 22, c_, .2, True), cushion(x - 13, 124, 26, 9, LINEN, .4), r.hard(x - 26, 134, x + 26, 151), r.cat(x, 140, 'sleep')) for x, c_ in ((62, GOLD), (322, ORANGE))]; cupboard(r, 20, 50, 58, ('cloths', 'jar'), 5, OAK, 3); cupboard(r, 314, 50, 58, ('jar', 'cloths'), 8, OAK, 3); [leaves(x, 96, 11, 13, 60, GREEN, x, (GOLD,)) or tube(x - 8, 98, 16, 14, COPPER, .2) or r.hard(x - 9, 100, x + 9, 113) for x in (112, 272)]; yarnbasket(r, 40, 192); bowl(334, 192, ORANGE); bowl(354, 194, GOLD, STRAW); r.hard(326, 186, 362, 195); r.cat(286, 188, 'sit'); r.lanterns(124, 260, reach=118); r.closer(192, 184); r.close()


def guest_(who, x, y):
    """Up to the neck in it."""
    im, d_, lit = kit.im, kit.d, kit._lit[:]; q = cats.sit(cats.CATS[who]); kit.im, kit.d = im, d_; kit._lit[:] = lit; box = q.getbbox(); q = q.crop((box[0], box[1], box[2], box[1] + round((box[3] - box[1]) * .56))); kit.im.alpha_composite(q, (round(x - q.width / 2), round(y - q.height))); b(x - q.width / 2 - 2, y - 1, q.width + 4, 2, 'fccb6c'); cushion(x - 6, y - q.height - 3, 13, 5, LINEN, .5)


def tea():
    """The room under the Pouring Pot. The cups are the beds."""
    r = Inside('tea', .54, (.52, .54, .72), (1.10, 1.02, .88), WHITEWOOD); china = ['6a6488', '9c98b8', 'ccc8da', 'e6e2ea', 'f8f4f2', 'ffffff']; face(SIDE, 0, W - SIDE * 2, 62, lambda a, e: tone(china, 4.0 - e * .012 + (noise(a * .05, e * .05, 3) - .5) * .5)); dice = random.Random(6)
    for i in range(13): x, y = 26 + i * 28, 22 + (i * 17) % 28; [o(x + a, y + e, 4, 2, '62ae9e') for a, e in ((-7, 3), (7, 2))]; sw.flower(x, y, 7 - i % 3, (sw.PINKC, sw.LILAC, sw.SKY, sw.LEMON, sw.PINKC)[i % 5], sw.LEMON if i % 5 != 3 else sw.CARAMEL)
    timber(SIDE, 0, W - SIDE * 2, 8, BRASS, .4, True); [kit.d.arc((x, 4, x + 16, 14), 0, 180, fill=tone(BRASS, 3.6), width=1) for x in range(SIDE, W - SIDE, 16)]; wainscot(SIDE, W - SIDE, 60, TOP, WHITEWOOD); timber(SIDE, 58, W - SIDE * 2, 3, BRASS, .5, True); checked(SIDE, W - SIDE, TOP, LOW, WHITE_, LILA, 20, 2, .1)
    # a stove with a kettle on it that is the little sister of the house
    ginger(r, 192, 78, 46, 3); ball(192, 32, 21, 15, china, .4, gloss=True); [ear(192 + q * 11, 22, 11, 12, china, q) for q in (-1, 1)]; ball(192, 15, 3, 3, BRASS, .8); kit.d.arc((206, 22, 226, 42), 270, 450, fill=tone(china, 1), width=5); kit.d.arc((207, 23, 225, 41), 270, 450, fill=tone(china, 4), width=2); seam([(172, 34), (160, 26), (157, 20)], china, .6, 7); seam([(172, 34), (160, 26), (157, 20)], china, 4.2, 4); [kit.d.arc((192 + q * 8 - 4, 27, 192 + q * 8 + 4, 34), 10, 170, fill='#2c1420', width=2) for q in (-1, 1)]; nose(192, 34, .8); [seam([(155 + a, 14), (157 + a, 9), (154 + a, 3)], WHITE_, 5) for a in (-3, 3)]
    teacup(r, 78, 150, china, sw.PINKC); teacup(r, 306, 150, china, sw.LILAC); teacup(r, 192, 170, MINTY, sw.PINKC, 'sleep', 1.25, False); r.hard(170, 156, 214, 169)
    [(planked(x - 8, 184 - q, 16, 12, WHITE_, 20, .4), 0) for x, q in ((36, 0), (54, 0), (45, 12), (332, 0), (350, 0))]; r.hard(28, 184, 62, 197); r.hard(324, 184, 358, 197); cupboard(r, 18, 40, 52, ('mug', 'jar', 'cake'), 3, WHITEWOOD, 3); cupboard(r, 326, 40, 52, ('jar', 'mug', 'cupcake'), 9, WHITEWOOD, 3); macaroon(r, 132, 192, 26, ROSY, who='sit'); macaroon(r, 252, 192, 26, CUST); r.cat(110, 116, 'groom'); r.lanterns(108, 276, reach=116); r.light(192, 150, 150, .36); r.closer(192, 98); r.close()


def bigtea(x, g, w, h, liquid, lid, seed=1):
    """A glass of milk tea as high as a door, with pearls that sink and a straw."""
    dice = random.Random(seed); [kit.d.line((x + a, g - h - 26, x + a - 7, g - h + 4), fill=tone(ROSY if a < 2 else WHITE_, 3.4)) for a in range(5)]
    for j in range(h):
        t = j / h; hw = w * (1 - .20 * t)
        for i in range(-int(hw), int(hw) + 1): u = i / hw; put(x + i, g - h + j, (GLASS if t < .10 or abs(u) > .90 else liquid), .5 if abs(u) > .97 or j > h - 2 else 4.4 - (u + .5) * 1.3 - t * .7 + (1.2 if -.66 < u < -.50 else 0) + (.7 if noise(i * .16, j * .12, seed) > .62 else 0))
    [ball(x + dice.uniform(-.70, .70) * w * .86, g - 4 - dice.uniform(0, h * .30), 2.8, 2.8, COCOA, .4) for _ in range(int(w * .9))]; face(x - w - 2, g - h - 9, w * 2 + 5, 11, lambda a, e: None if math.hypot((a - w - 2) / (w + 2), (e - 9) / 9.5) > 1 or e > 9 else tone(lid, 4.6 - e * .12 - a / w * .5)); timber(x - w - 2, g - h, w * 2 + 5, 3, WHITE_, .5, True)
    [ear(x + q * w * .5, g - h - 5, w * .5, w * .55, SHINGLE['pink'], q) for q in (-1, 1)]; [kit.d.arc((x + q * w * .42 - 4, g - h * .62, x + q * w * .42 + 4, g - h * .62 + 7), 10, 170, fill='#2c1420', width=2) for q in (-1, 1)]; nose(x, g - h * .50, .9)


def pearls():
    """The pearl tea bar: whoever drinks through a straw here has to be quick, because the cats like the pearls as well."""
    r = Inside('pearls', .54, (.56, .50, .66), (1.10, 1.02, .90), OAK); coat_(['4a2c1c', '7a4e30', 'ac7a50', 'd4a87c', 'eccca4', 'fcecd0'], 'dot', WHITE_); panels(BISCUIT, sw.PINKC); icing(ROSY, seed=9, high=12); boarded(SIDE, W - SIDE, TOP, LOW, PINE, 13, 7, .5); catpane(56, 38, 17, 'sea', ROSE, 4); catpane(328, 38, 17, 'sea', ROSE, 6)
    [bigtea(x, 92, 17, 56, c_, l_, sd) for x, c_, l_, sd in ((112, CARA, ROSY, 1), (152, MINTY, WHITE_, 2), (232, LILA, WHITE_, 3), (272, ROSY, CUST, 4))]; r.light(132, 60, 74, .4); r.light(252, 60, 74, .4)
    # a kettle for the pearls in the middle, and it bubbles
    ball(192, 78, 20, 15, COPPER, .5, gloss=True); timber(170, 88, 44, 6, OAK, .5, True); face(174, 62, 37, 9, lambda a, e: None if math.hypot((a - 18) / 18, (e - 4) / 4.4) > 1 else tone(COCOA, 2.2 + 2 * noise(a * .5, e * .8, 5))); [ball(192 + a, 64 - e, 2.6, 2.6, COCOA, .6) for a, e in ((-9, 0), (-3, 2), (4, 1), (10, 0))]; [ear(192 + q * 13, 68, 11, 11, COPPER, q) for q in (-1, 1)]; [seam([(192 + a, 56), (194 + a, 48), (190 + a, 40)], WHITE_, 4.6) for a in (-6, 6)]
    planked(86, 112, 212, 30, BISCUIT, 12, .2); timber(82, 108, 220, 6, ROSY, .7, True); [sw.gum(98 + i * 21, 128, 5, sw.CANDY[i % 7]) for i in range(10)]; r.hard(82, 114, 302, 143); r.cat(116, 108, 'sit'); [(tube(x - 5, 96, 10, 12, GLASS, .4), face(x - 4, 100, 9, 8, lambda a, e, c_=c_: tone(c_, 3.6 - a * .15)), kit.d.line((x + 1, 88, x - 1, 100), fill=tone(ROSY, 3), width=2)) for x, c_ in ((156, CARA), (176, MINTY), (196, LILA), (216, ROSY), (236, CARA))]
    [macaroon(r, x, 168, 26, c_) for x, c_ in ((132, ROSY), (192, LILA), (252, MINTY))]; rug(192, 184, 128, 26, ROSE, GOLD, 'paw', True); nest_(r, 46, 142, ROSE, 'sleep', 1.1); nest_(r, 338, 142, VIOLET, 'groom', 1.1)
    for x, c_ in ((48, CARA), (336, MINTY)): low_table(r, x, 186, 58, 18, ROSE, lambda y, x=x, c_=c_: [(tube(x - 16 + a, y - 11, 10, 12, GLASS, .4), face(x - 15 + a, y - 7, 9, 7, lambda q, e: tone(c_, 3.6 - q * .15))) for a in (0, 22)])
    r.cat(192, 180, 'sleep'); r.lanterns(74, 146, 238, 310, reach=108, k=.6); r.light(192, 130, 150, .36); r.closer(192, 150); r.close()


SWEET = dict(pearls=pearls, cup=cup, shells=shells, ices=ices, cake=cake_, cocoa=eclair_, flan=flan, tea=tea)
