"""What is held, kept and dreamt in Pawprint Harbor: the clues, the letters, the stamp, the pieces of the naps and of the told scenes, and the small things
that lie about in the dream and at the old lake. The clues are 96 x 64, the size of the card they are shown on.
    python3 paw_papers.py [out.png]     a look at them"""
import math, random, sys
from PIL import Image, ImageDraw
import kit
from kit import b, begin, keep, l, lamp, mix, o, poly
from clay import noise
import paw_cats as cats, paw_town as t
from paw_things import BRASS, pad
from paw_town import BOARD, CARD, GLOW, INK, IRON, ROOF, ROPE, STONE, WALL, WOOD, boards, fish, plaster, shape, solid

PAPER = t.ramp('efe0c0'); DARKWOOD = ['1e1426', '34203a', '50304a', '6e4458', '8c5c68', 'b07c7c', 'd8a898']; NAVY = '2b2f6a'; LAKE = ['3c2a24', '5c4030', '805a3c', 'a47a4c', 'c89c64', 'e4c088', 'f8e0b0']
STAR = 'fff2c0'


def cat(who, how='sit', x=0, g=0, zoom=1.0, **more):
    look = cats.CATS[who]; f = dict(sit=lambda: cats.sit(look, 0, zoom=zoom, **more), stand=lambda: cats.stand(look, 0, zoom=zoom, **more), sleep=lambda: cats.sleep(look, 0, zoom), back=lambda: cats.back(look, 0), peek=lambda: cats.peek(look))[how]; t.guest(f, x, g)


# ---- small things of the streets, the dream and the lake --------------------------------------------------------------------------------------------
def heart(name, face, light, line):
    begin(17, 16); s = shape(lambda m: (m.ellipse((1, 1, 8, 9), fill=255), m.ellipse((8, 1, 15, 9), fill=255), m.polygon([(1, 6), (15, 6), (8, 14)], fill=255))); p = s.load(); q = kit.im.load()
    for y in range(16):
        for x in range(17):
            if p[x, y]: edge = any(not (0 <= x + a < 17 and 0 <= y + e < 16 and p[x + a, y + e]) for a, e in ((1, 0), (-1, 0), (0, 1), (0, -1))); q[x, y] = t.tone([line, face, light], 0 if edge else 1.0 if x + y > 11 else 1.5)
    if light != face: b(4, 4, 2, 2, 'ffffff')
    keep(name, 8, 15)


def spark(f):
    """Where a cat may jump, sniff or listen."""
    begin(27, 27); c = 13; r = (9, 12, 7)[f]
    for i in range(r): w = max(0, 2.4 * (1 - i / r) ** 1.6); k = mix('fffbe0', 'ffcf6a', i / r); [b(c - round(w) + (i * a if a else 0), c - round(w) + (i * e if e else 0), round(w) * 2 + 1, round(w) * 2 + 1, k) for a, e in ((1, 0), (-1, 0), (0, 1), (0, -1))]
    o(c, c, 3, 3, 'fff6c8'); b(c - 1, c - 1, 2, 2, 'ffffff'); lamp(c, c, 30); keep('pp_spark-%d' % f, c, c)


def moonfish():
    """The moon on the water. It has the shape of a fish, and nobody mentions it."""
    begin(100, 66); r = random.Random(4)
    for j in range(17):
        y = 4 + j * 3.5; u = (j - 6) / 10; w = 30 * max(0, 1 - u * u) ** .5 if j < 13 else (j - 11) * 5.4
        for _ in range(3): x = 50 + r.uniform(-.4, .4) * w; q = w * r.uniform(.35, .8); b(x - q / 2, y, q, 2, r.choice(('ffe9a8', 'fff4cc', 'f8d888')))
    keep('pp_moonfish', 50, 33)


def wish(f):
    """A fish lamp of paper that goes up into the sky."""
    begin(32, 30); cx, cy = 13, 13; tail = (0, 2, -2)[f]; edge, face, glow = '7c3414', 'dc842a', 'ffdc7c'
    poly([(cx + 7, cy), (cx + 16, cy - 7 + tail), (cx + 16, cy + 7 + tail)], edge); poly([(cx + 8, cy), (cx + 14, cy - 4 + tail), (cx + 14, cy + 4 + tail)], face)
    poly([(cx - 2, cy - 7), (cx + 3, cy - 12), (cx + 6, cy - 5)], edge); o(cx, cy, 10, 7.6, edge); o(cx, cy, 9, 6.6, face); o(cx, cy + 1, 7, 4.6, 'f8b04c'); o(cx, cy + 1.6, 4.6, 3, glow); o(cx, cy + 2, 2.2, 1.6, 'fff8d8')
    [kit.d.arc((cx - 6 + i * 5, cy - 6, cx + 2 + i * 5, cy + 6), 290, 70, fill='#' + edge) for i in (0, 1)]; o(cx - 6, cy - 1.6, 1.4, 1.4, '2a1a20'); b(cx - 7, cy - 2, 1, 1, 'ffffff'); lamp(cx, cy, 34); keep('pp_wish-%d' % f, cx, cy)


def things():
    begin(21, 21); o(10, 11, 8, 8, INK); o(10, 11, 7, 7, 'a83a4c'); o(9, 10, 6, 6, 'e06a6e'); o(8, 9, 3.4, 3.4, 'f59a94'); [kit.d.arc((3 + i * 3, 4, 12 + i * 3, 19), 110, 250, fill='#ffc8bc') for i in range(3)]; l([(15, 16), (18, 18), (20, 18)], 'a83a4c'); keep('pp_ball', 10, 19)
    heart('pp_heart', 'e8606c', 'ffa09a', '7a2438'); heart('pp_heartless', '54507c', '54507c', '35325a'); [spark(f) for f in range(3)]; [wish(f) for f in range(3)]; moonfish()
    begin(42, 28); [b(x, y, 4, 2, 'fff0b8') for x in range(3, 38, 7) for y in (2, 24)]; [b(x, y, 2, 3, 'fff0b8') for y in range(5, 23, 6) for x in (2, 38)]; pad(21, 14, 2.6, 'e8c890', 'fff0b8'); keep('pp_mark', 21, 19)
    begin(46, 46); g = 42; solid(shape(lambda m: m.rectangle((6, g - 26, 39, g), fill=255)), WOOD, 3, boards(7, 5)); solid(shape(lambda m: m.polygon([(6, g - 26), (11, g - 36), (34, g - 36), (39, g - 26)], fill=255)), BOARD, 3, boards(5, 6)); [b(x, g - 26, 3, 27, WOOD[5]) for x in (6, 37)]; b(6, g - 26, 34, 2, WOOD[6]); pad(22, g - 11, 2, WOOD[1]); keep('pp_dreambox', 22, g)
    for lit in (0, 1):                                                            # one step of the stair of names; what stands on it can be told by its swing, not read
        begin(34, 24); g = 20; solid(shape(lambda m: m.rounded_rectangle((3, g - 14, 30, g), 3, fill=255)), WALL['yellow'] if lit else WALL['lilac'], 3, boards(14, 2)); k = 'c47a2c' if lit else '6a5a96'
        kit.d.line([(7 + i, g - 7 + math.sin(i * .9) * 3 * math.sin(i * .31 + 1)) for i in range(20)], fill='#' + k, width=1); o(9, g - 9, 1.4, 1.4, k); b(24, g - 11, 1, 4, k)
        if lit: lamp(17, g - 7, 34)
        keep('pp_namelit' if lit else 'pp_name', 17, g - 2)
    begin(84, 30); [kit.d.ellipse((i, i * .36, 83 - i, 29 - i * .36), outline='#ffffff') for i in (0, 1, 2)]; [kit.d.ellipse((i, i * .36, 83 - i, 29 - i * .36), outline=(255, 255, 255, 120)) for i in (12, 13)]; keep('pp_ring', 42, 15)
    begin(34, 24); g = 20; o(17, g - 5, 14, 5.4, 'e8dcc4'); o(17, g - 6, 13, 4.6, 'fff8ea'); [fish(11 + i * 5, g - 8 - i % 2 * 3, 1, ('4f7690', '8ab4d0', 'd4ecf4'), 1.2) for i in range(3)]; b(22, g - 14, 4, 1, 'a4cc84'); keep('pp_snack', 17, g)
    begin(36, 34); g = 30; solid(shape(lambda m: m.chord((4, g - 24, 32, g), 0, 180, fill=255)), ROOF['blue'], 5); o(18, g - 12, 14, 4, ROOF['blue'][5]); o(18, g - 12, 12, 3, 'f0dcb0'); o(15, g - 13, 5, 1.4, 'fff4d8'); [b(13 + i * 5, g - 13 + i % 2, 2, 1, '74ac70') for i in range(3)]; b(12, g - 1, 13, 2, ROOF['blue'][2])
    for i in range(3): [b(11 + i * 6 + math.sin(j * .7 + i) * 1.6, g - 18 - j, 2, 1, mix('ffffff', 'b8b4dc', j / 9)) for j in range(9)]
    keep('pp_broth', 18, g)
    begin(28, 40); g = 36; o(14, g - 10, 10, 10, INK); b(10, g - 28, 9, 12, INK); o(14, g - 10, 9, 9, '5f92c8'); b(11, g - 26, 7, 12, '86b4dc'); o(14, g - 9, 7.6, 7.4, '4a78b4'); [o(9 + (i * 5) % 11, g - 12 + (i * 3) % 9, 2, 2, ('a8d0f0', 'dcf2ff')[i % 2]) for i in range(6)]; b(9, g - 30, 11, 4, WOOD[4]); b(9, g - 30, 11, 1, WOOD[6]); b(8, g - 16, 2, 6, 'e4f6ff'); b(12, g - 24, 1, 8, 'e4f6ff'); lamp(14, g - 10, 26, 'c'); keep('pp_bottle', 14, g)


def shelter():
    """At the old lake, and in the manner of the old lake: four posts, a roof of planks and a bench where one waits for the rain to end."""
    begin(118, 110); g = 100; cx = 58; [solid(shape(lambda m: m.rectangle((x, g - 70, x + 5, g - 12), fill=255)), LAKE, 2, boards(9, x)) for x in (18, 94)]; b(22, g - 56, 74, 36, LAKE[1]); solid(shape(lambda m: m.rectangle((22, g - 54, 95, g - 20), fill=255)), LAKE, 3, boards(7, 3), base=2.5)
    solid(shape(lambda m: m.rounded_rectangle((26, g - 24, 90, g - 17), 2, fill=255)), LAKE, 2); [b(x, g - 17, 4, 11, LAKE[2]) for x in (31, 82)]
    roof = shape(lambda m: m.polygon([(3, g - 58), (24, g - 92), (93, g - 92), (114, g - 58)], fill=255)); solid(roof, LAKE, 6, lambda x, y: boards(8, 5)(x, y) + (.35 if noise(x / 9, y / 7, 3) > .6 else 0), base=3.9); b(3, g - 58, 112, 3, LAKE[1]); b(24, g - 93, 70, 2, LAKE[6])
    [solid(shape(lambda m: m.rectangle((x, g - 58, x + 6, g), fill=255)), LAKE, 2, boards(11, x)) for x in (9, 103)]
    for x, k in ((14, 1), (30, 0), (99, 2)): o(x, g - 90 + k * 8, 5, 2.4, '4c8c44'); o(x - 1, g - 91 + k * 8, 3.4, 1.4, '74b04e')
    b(75, g - 57, 1, 5, INK); t.lantern(75, g - 46, 5); keep('pp_shelter', cx, g)


def boatback():
    """What one sees from the only seat: Oar, who never turns round to look at where he comes from."""
    begin(150, 104); g = 96; cx = 74; hull = shape(lambda m: m.polygon([(8, g - 34), (22, g - 4), (44, g + 4), (104, g + 4), (126, g - 4), (140, g - 34), (118, g - 24), (30, g - 24)], fill=255)); T = ROOF['teal']
    o(cx, g + 1, 66, 7, '2c4668'); solid(shape(lambda m: m.polygon([(26, g - 26), (46, g - 48), (102, g - 48), (122, g - 26), (112, g - 14), (36, g - 14)], fill=255)), WOOD, 5, boards(6, 3), base=2.6); solid(shape(lambda m: m.rounded_rectangle((44, g - 40, 104, g - 34), 2, fill=255)), BOARD, 2)
    for s in (-1, 1): l([(cx + s * 16, g - 50), (cx + s * 62, g - 20)], WOOD[2], 3); l([(cx + s * 16, g - 51), (cx + s * 62, g - 21)], WOOD[5]); poly([(cx + s * 56, g - 26), (cx + s * 72, g - 18), (cx + s * 70, g - 8), (cx + s * 58, g - 14)], BOARD[4])
    im = cats.CATS['oar']; plain = cats.Look('brown', 'sand', 'wink'); t.guest(lambda: cats.sit(plain, 0, zoom=1.5), cx, g - 33); solid(hull, T, 7, boards(7, 4)); [poly([(cx + s * 66 - 5, g - 32), (cx + s * 68, g - 50), (cx + s * 66 + 5, g - 32)], T[4]) for s in (-1, 1)]
    b(126, g - 74, 2, 44, WOOD[1]); fish(127, g - 72, -1, ('d8743c', 'ffab5e', 'ffe2a0'), 1.9); lamp(127, g - 72, 60); keep('pp_boatback', cx, g - 20)


# ---- the clues --------------------------------------------------------------------------------------------------------------------------------------
def card(wood=True, seed=1): begin(96, 64); solid(shape(lambda m: m.rounded_rectangle((0, 0, 95, 63), 4, fill=255)), WOOD if wood else PAPER, 3, boards(13, seed) if wood else plaster(seed), base=3.2 if wood else 4.4)


def stamp(x, g, k=1.0, col=None):
    """The stamp: a dark handle, worn on one side, on a foot in the shape of a paw."""
    R = col or DARKWOOD; solid(shape(lambda m: m.rounded_rectangle((x - 13 * k, g - 9 * k, x + 13 * k, g), round(3 * k), fill=255)), R, max(2, round(3 * k)), boards(max(3, round(4 * k)), 2)); solid(shape(lambda m: (m.polygon([(x - 6 * k, g - 9 * k), (x - 3 * k, g - 22 * k), (x + 3 * k, g - 22 * k), (x + 6 * k, g - 9 * k)], fill=255), m.ellipse((x - 7 * k, g - 34 * k, x + 7 * k, g - 19 * k), fill=255))), R, max(3, round(5 * k)))
    o(x + 2.4 * k, g - 28 * k, 2.6 * k, 3.4 * k, R[5]); b(x - 13 * k, g - 1, 26 * k, 1, NAVY)


def clues():
    card(True, 1); b(46, 0, 4, 64, WOOD[1])                                          # two doors, one print
    for s in (-1, 1): pad(48 + s * 23, 34, 4.4, NAVY, NAVY, 7); b(48 + s * 23 + 6, 41, 2, 8, '3a4088'); o(48 + s * 23 - 14, 32, 2, 2, BRASS[3])
    keep('pu_clue0', 48, 63)
    card(True, 2); r = random.Random(2)
    for i in range(12):
        for j in range(8): x, y = 4 + i * 8, 5 + j * 8; k = max(0, 1 - math.hypot(x - 56, y - 34) / 26); a = mix(ROPE[5], NAVY, min(1, k * 1.6)); e = mix(ROPE[3], '1d2050', min(1, k * 1.6)); l([(x, y), (x + 4, y + 4 + math.sin(i * .7) * 2), (x + 8, y)], a); l([(x + 4, y + 4 + math.sin(i * .7) * 2), (x + 4, y + 8)], e); k > .3 and o(x + 4, y + 5, 1.8, 1.8, NAVY)
    keep('pu_clue1', 48, 63)
    card(True, 3); pad(34, 34, 5.2, NAVY, NAVY, 7); [kit.d.arc((58 - i * 5, 32 - i * 6, 66 + i * 5, 36 + i * 6), 300, 60, fill='#' + WOOD[1], width=2) for i in range(1, 4)]; l([(56, 48), (84, 18)], 'c0444c', 3); keep('pu_clue2', 48, 63)
    card(False, 4); b(47, 2, 2, 60, PAPER[1]); r = random.Random(5)
    for j in range(7):
        y = 10 + j * 8; b(6, y + 4, 38, 1, PAPER[3]); b(52, y + 4, 38, 1, PAPER[3]); [b(8 + i * 5 + r.randint(0, 1), y + r.randint(0, 2), r.randint(2, 4), 2, '5a4a6a') for i in range(4)]; pad(38, y + 1, .7, NAVY)
    kit.d.rectangle((54, 6, 88, 58), outline='#c0444c'); keep('pu_clue3', 48, 63)
    card(False, 6); stamp(48, 54, 1.25); [kit.d.line([(74 + i * 6 + math.sin(j * .5 + i) * 2, 40 - j) for j in range(18)], fill='#e08a4c', width=2) for i in range(2)]; [kit.d.line([(14 + i * 6 + math.sin(j * .5 + i) * 2, 40 - j) for j in range(18)], fill='#e08a4c', width=2) for i in range(2)]; keep('pu_clue4', 48, 63)
    card(True, 7); solid(shape(lambda m: m.rectangle((28, 0, 68, 63), fill=255)), WOOD, 6, boards(64, 2, True)); r = random.Random(8); [l([(36 + i * 6, 28), (38 + i * 6, 22), (40 + i * 6, 30)], WOOD[1]) for i in range(4)]; [l([(33 + r.randint(0, 4), 36 - i * 2), (62 - r.randint(0, 4), 18 + i * 3)], WOOD[0], 2) for i in range(6)]; pad(48, 50, 1.6, WOOD[1]); keep('pu_clue5', 48, 63)


# ---- for the told scenes and the page ---------------------------------------------------------------------------------------------------------------
def told():
    begin(30, 26); pad(15, 13, 3, '3c6484', '3c6484', 9); pad(15, 12.6, 2.4, '4f7690', '5a86a0', 9); b(12, 16, 3, 1, 'cfe6ee'); b(20, 8, 1, 1, 'cfe6ee'); keep('pu_print', 15, 13)
    begin(34, 16); [(o(9 + i * 16, 8, 6, 5.4, '3a2c48'), o(9 + i * 16, 8, 5, 4.4, 'e0923a'), o(9 + i * 16, 7.6, 4, 3.4, 'ffd86a'), b(8 + i * 16, 4, 2, 8, INK), b(6 + i * 16, 5, 2, 2, 'fff8d8')) for i in range(2)]; keep('pu_eyes', 17, 8)
    # a grey paw lays the stamp into an open hand
    begin(260, 330); g = 326; SKIN = t.ramp('e8b48c'); sleeve = shape(lambda m: m.polygon([(84, g), (96, g - 46), (172, g - 46), (186, g)], fill=255)); solid(shape(lambda m: [m.rounded_rectangle((96 + i * 19, g - 116 + (6, 0, 2, 12)[i], 112 + i * 19, g - 60), 8, fill=255) for i in range(4)]), SKIN, 7); solid(shape(lambda m: m.rounded_rectangle((94, g - 84, 172, g - 34), 22, fill=255)), SKIN, 12); solid(shape(lambda m: m.polygon([(164, g - 76), (194, g - 104), (204, g - 94), (172, g - 46)], fill=255)), SKIN, 7)
    [l([(104 + i * 20, g - 70), (118 + i * 20, g - 66)], SKIN[2]) for i in range(3)]; solid(sleeve, ROOF['teal'], 7, boards(12, 1, True)); b(94, g - 48, 80, 7, 'e8c98c'); b(94, g - 48, 80, 2, 'fff0c4'); stamp(134, g - 62, 1.7); solid(shape(lambda m: m.polygon([(0, g - 326), (46, g - 326), (74, g - 214), (122, g - 146), (84, g - 116), (34, g - 190)], fill=255)), cats.COAT['grey'], 16, lambda x, y: -1.3 if (y + x * .35) % 26 < 6 else plaster(3)(x, y))
    solid(shape(lambda m: m.ellipse((78, g - 158, 126, g - 116), fill=255)), cats.COAT['ash'], 14); [kit.d.arc((92 + i * 9, g - 140, 100 + i * 9, g - 116), 60, 170, fill='#' + cats.COAT['grey'][1], width=2) for i in range(3)]; keep('pu_hand', 134, g)
    for i in range(4):                                                              # letters that nobody can read but the one they belong to
        begin(22, 24); k = ([(5, 8), (10, 5), (10, 18), (16, 14), (13, 10)], [(16, 6), (7, 9), (14, 12), (6, 17), (12, 20)], [(6, 6), (6, 13), (15, 13), (15, 5), (11, 9), (11, 20)], [(5, 14), (11, 5), (17, 14), (11, 18), (11, 11)])[i]
        l(k, 'c47a2c', 5); l(k, 'ffd070', 3); l(k, 'fff8d8', 1); lamp(11, 12, 24); keep('pu_letter%d' % i, 11, 12)
    begin(50, 52); stamp(25, 46, 1.3); pad(25, 48, .1, NAVY); keep('pu_stamp', 25, 47)


def naps():
    glow = cats.Look('oat', 'oat', size=.70); cats.CATS['light'] = glow
    for f in range(2):                                                              # a kitten that licks a bowl, and its face is nothing but light
        begin(84, 86); g = 80; t.guest(lambda: cats.sit(glow, 0, 'shut', zoom=2.1, tilt=6 + f * 5), 40, g - f); [o(43, g - 42 + f * 2, r, r * .84, (255, 246, 200)) if False else kit.im.alpha_composite(ring(r, a), (43 - r, round(g - 42 + f * 2 - r))) for r, a in ((26, 50), (20, 90), (15, 160), (10, 255))]; lamp(43, g - 42, 90); keep('pu_lightkit-%d' % f, 40, g)
    begin(130, 62); g = 58; solid(shape(lambda m: m.chord((4, g - 74, 126, g + 2), 0, 180, fill=255)), ROOF['blue'], 14, plaster(2)); o(65, g - 36, 61, 11, ROOF['blue'][5]); o(65, g - 36, 56, 9, 'fff6e4'); o(54, g - 38, 30, 4, 'ffffff'); pad(65, g - 13, 2.6, ROOF['blue'][2]); keep('pu_bigbowl', 65, g)
    begin(330, 128); g = 124; r = random.Random(3); x = 6
    for i, c in enumerate(('blue', 'pink', 'mint', 'cream', 'yellow', 'lilac', 'peach')):
        w = (40, 48, 38, 58, 42, 46, 40)[i]; h = (52, 70, 60, 92, 64, 76, 50)[i]; [poly([(x + a, g - h + 5), (x + a + w * .13, g - h - 15), (x + a + w * .28, g - h + 5)], ROOF[('blue', 'rose', 'mint', 'plum', 'yellow', 'lilac', 'pink')[i]][3]) for a in (2, w * .68)]; solid(shape(lambda m: m.rounded_rectangle((x, g - h, x + w, g + 12), 14, fill=255)), WALL[c], 8, plaster(i)); [t.eye(x + w * q, g - h * .62, 5) for q in (.3, .7)]; t.nose(x + w * .5, g - h * .46, 3); t.door(x + w / 2, g, 13, 18); x += w - 1
    b(0, g - 3, 330, 4, WOOD[4]); b(0, g - 3, 330, 1, WOOD[6]); [b(q, g + 1, 4, 3, WOOD[1]) for q in range(6, 330, 20)]; keep('pu_town', 165, g)
    plain = cats.Look('brown', 'sand', 'wink')
    for f in range(2):
        begin(200, 120); g = 108; cx = 100; T = ROOF['teal']; o(cx, g + 2, 74, 7, '26405f'); solid(shape(lambda m: m.polygon([(38, g - 28), (56, g - 44), (144, g - 44), (162, g - 28), (150, g - 12), (50, g - 12)], fill=255)), WOOD, 5, boards(6, 3), base=2.6); q = (-16, 12)[f]
        for s in (-1, 1): l([(cx + s * 18, g - 52), (cx + s * 78, g - 24 + q)], WOOD[1], 4); l([(cx + s * 18, g - 53), (cx + s * 78, g - 25 + q)], WOOD[5], 2); poly([(cx + s * 70, g - 32 + q), (cx + s * 92, g - 22 + q), (cx + s * 90, g - 8 + q), (cx + s * 74, g - 16 + q)], BOARD[4])
        t.guest(lambda: cats.sit(plain, 0, zoom=1.9, tilt=(0, -5)[f]), cx, g - 28 + f * 2); solid(shape(lambda m: m.polygon([(22, g - 34), (36, g - 2), (56, g + 5), (144, g + 5), (164, g - 2), (178, g - 34), (156, g - 23), (44, g - 23)], fill=255)), T, 8, boards(7, 4)); f and [o(cx + s * 84, g + 4, 13, 3, 'a8d0dc') for s in (-1, 1)]; keep('pu_rower-%d' % f, cx, g)
    for f in range(2):
        begin(50, 50); c = 25; k = '9a7cd0' if not f else 'e0a848'; hi = 'd8ccf8' if not f else 'fff0b0'
        if f: [l([(c, c), (c + math.cos(a * math.pi / 4) * 22, c + math.sin(a * math.pi / 4) * 22)], 'ffe9a0') for a in range(8)]
        for s in (-1, 1): kit.d.ellipse((c + s * 9 - 9, c - 7, c + s * 9 + 9, c + 7), outline='#' + k, width=4); kit.d.arc((c + s * 9 - 9, c - 7, c + s * 9 + 9, c + 7), 190, 320, fill='#' + hi, width=1)
        l([(c - 22, c + 18), (c, c), (c + 22, c + 18)], k, 3)
        if f: o(c, c, 6, 6, 'c88430'); o(c, c, 5, 5, 'ffe08a'); b(c - 2, c - 3, 2, 2, 'ffffff'); lamp(c, c, 60)
        else: o(c, c, 3, 3, INK)
        keep('pu_knot-%d' % f, c, c)
    begin(70, 74); l([(6, 6), (58, 62)], '4a4470', 6); l([(6, 6), (58, 62)], 'c8c4e4', 4); l([(6, 5), (58, 61)], 'ffffff', 1); o(56, 60, 5, 5, 'c8c4e4'); o(56, 60, 2.4, 2.4, '4a4470'); kit.d.arc((40, 48, 69, 73), 300, 200, fill='#e06a6e', width=2); keep('pu_needle', 6, 6)
    for f in range(4):                                                              # a bell post on its way to be counted
        begin(66, 124); g = 118; p = f / 4 * math.tau
        for s in (-1, 1): q = math.sin(p) * 6 * s; l([(26 + s * 5, g - 20), (26 + s * 6 + q, g - 6 - max(0, math.cos(p) * s) * 4)], INK, 5); l([(26 + s * 5, g - 20), (26 + s * 6 + q, g - 6 - max(0, math.cos(p) * s) * 4)], WOOD[4], 3); o(26 + s * 6 + q + 2, g - 4 - max(0, math.cos(p) * s) * 4, 6, 3.4, INK); o(26 + s * 6 + q + 2, g - 4 - max(0, math.cos(p) * s) * 4, 5, 2.4, WALL['cream'][5])
        solid(shape(lambda m: m.rounded_rectangle((18, g - 102, 34, g - 18), 5, fill=255)), WOOD, 5, boards(13, 1)); solid(shape(lambda m: m.rounded_rectangle((14, g - 108, 58, g - 99), 3, fill=255)), WOOD, 3); [poly([(26 + s * 8 - 5, g - 106), (26 + s * 9, g - 117), (26 + s * 8 + 5, g - 106)], WOOD[4]) for s in (-1, 1)]; [o(26 + s * 4, g - 80, 1.8, 2.4, INK) for s in (-1, 1)]; [o(26 + s * 6, g - 74, 1.8, 1.2, 'f0949a') for s in (-1, 1)]; b(25, g - 75, 3, 1, INK)
        x = 50 + (0, 3, 0, -3)[f]; l([(50, g - 99), (x, g - 90)], INK, 2); solid(shape(lambda m: m.polygon([(x - 5, g - 91), (x + 5, g - 91), (x + 8, g - 74), (x + 11, g - 69), (x - 11, g - 69), (x - 8, g - 74)], fill=255)), BRASS, 5, base=3); o(x, g - 67, 2.6, 2.6, BRASS[1]); keep('pu_walkpost-%d' % f, 28, g)
    halves(); stamping()


def ring(r, a): im = Image.new('RGBA', (r * 2 + 1, r * 2 + 1)); ImageDraw.Draw(im).ellipse((0, 0, r * 2, r * 2), fill=(255, 246, 206, a)); return im


def halves():
    """One evening, torn down the middle: the bell on the one half, the back of the Tally House on the other."""
    begin(320, 200); g = 170; night = ['2f2f5e', '3b3a6e', '4b4882', '625a98', '8676b0', 'b498c6', 'dcbcd6']; solid(shape(lambda m: m.rectangle((0, 0, 319, 199), fill=255)), night, 2, lambda x, y: (night, 1.2 + y / 46 + (noise(x / 40, y / 9, 3) - .5) * 1.2) if y < 136 else (WOOD, 1.7 + (-1 if (y - 136) % 11 == 0 else 0) + (noise(x / 12, y / 3, 5) - .5)))
    for i in range(40): r = random.Random(i); b(r.randint(4, 316), r.randint(4, 90), 1 + i % 2, 1 + i % 2, STAR)
    o(160, 52, 30, 30, 'e8c880'); o(160, 52, 28, 28, 'ffecb8'); o(152, 46, 12, 10, 'fff6d8')
    solid(shape(lambda m: m.rectangle((44, g - 104, 54, g), fill=255)), WOOD, 3, boards(12, 1)); solid(shape(lambda m: m.rectangle((38, g - 112, 98, g - 102), fill=255)), WOOD, 3)
    for i in range(3): x = 64 + i * 13; l([(x, g - 102), (x, g - 94)], INK); solid(shape(lambda m: m.polygon([(x - 3, g - 95), (x + 3, g - 95), (x + 5, g - 84), (x + 6, g - 80), (x - 6, g - 80), (x - 5, g - 84)], fill=255)), BRASS, 3)
    solid(shape(lambda m: m.rectangle((222, g - 88, 306, g), fill=255)), WALL['cream'], 8, plaster(2)); [poly([(x - 14, g - 100), (x + 2, g - 130), (x + 14, g - 100)], ROOF['plum'][3]) for x in (238, 290)]; solid(shape(lambda m: m.polygon([(208, g - 80), (226, g - 112), (302, g - 112), (319, g - 80)], fill=255)), ROOF['plum'], 7, t.shingles(9, 7, 2)); t.eye(264, g - 48, 11, 1)
    cat('small', 'sit', 160, g + 6, 2.2); pad(160, g + 20, 2.4, NAVY); im = kit.im
    for n, x, tint in (('sal', 0, (1.08, 1.0, .88)), ('pepper', 160, (.82, .92, 1.12))):
        begin(160, 200); q = im.crop((x, 0, x + 160, 200)); m = Image.new('L', (160, 200), 255); d = ImageDraw.Draw(m); px = q.load()
        for y in range(200):
            for u in range(160): c = px[u, y]; px[u, y] = tuple(min(255, round(c[i] * tint[i])) for i in range(3)) + (255,)
        kit.im.paste(q, (0, 0)); b(0, 0, 160, 3, 'f7ecd4'); b(0, 197, 160, 3, 'f7ecd4'); b(0 if n == 'sal' else 157, 0, 3, 200, 'f7ecd4'); [b(159 if n == 'sal' else 0, y, 1, 3, 'f7ecd4') for y in range(0, 200, 6)]; keep('pu_half' + n, 80, 100)


def stamping():
    """Under the table: a grey paw, a much larger one, and one handle between them."""
    for f in range(4):
        dy = (0, 3, 7, 3)[f]; begin(220, 170); g = 164; solid(shape(lambda m: m.polygon([(134, 0), (206, 0), (150, 82 + dy), (118, 66 + dy)], fill=255)), IRON, 18, plaster(6), base=2.7); solid(shape(lambda m: m.polygon([(26, 0), (66, 0), (112, 74 + dy), (90, 88 + dy)], fill=255)), cats.COAT['grey'], 12, plaster(3)); b(68, g - 7, 84, 7, PAPER[4]); b(68, g - 7, 84, 2, PAPER[6]); stamp(110, g - 7 - 7 + dy, 1.7)
        solid(shape(lambda m: m.ellipse((104, 50 + dy, 158, 100 + dy), fill=255)), IRON, 16, plaster(2), base=3.0); [kit.d.arc((112 + i * 11, 74 + dy, 122 + i * 11, 102 + dy), 60, 170, fill='#' + IRON[1], width=2) for i in range(3)]; solid(shape(lambda m: m.ellipse((82, 68 + dy, 116, 100 + dy), fill=255)), cats.COAT['ash'], 11); [kit.d.arc((90 + i * 7, 82 + dy, 97 + i * 7, 101 + dy), 60, 170, fill='#' + cats.COAT['grey'][1], width=2) for i in range(3)]
        if f == 2: [l([(110 + s * 48, g - 6), (110 + s * 62, g - 14)], NAVY, 2) for s in (-1, 1)]
        keep('pu_stamping-%d' % f, 110, g)


def small():
    """What goes into the sheet of things."""
    things(); shelter(); boatback(); bare = ('pp_heart', 'pp_spark', 'pp_moonfish', 'pp_mark', 'pp_name', 'pp_ring')
    for n in ('pp_ball', 'pp_dreambox', 'pp_snack', 'pp_broth', 'pp_bottle', 'pp_shelter', 'pp_boatback'): t.edge(n)


def papers():
    clues(); told(); naps()
    for n in list(kit.parts):
        if n.startswith(('pu_hand', 'pu_stamp', 'pu_bigbowl', 'pu_town', 'pu_rower', 'pu_walkpost', 'pu_stamping')): t.edge(n)


if __name__ == '__main__': small(); papers(); t.look(sys.argv[1] if len(sys.argv) > 1 else 'paw_papers.png', None, 1300, '#5a6694')
