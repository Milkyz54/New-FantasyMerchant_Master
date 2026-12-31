"""What stands, hangs, lies and floats in Pawprint Harbor, and at the pier of the lake from which one goes there.
    python3 paw_things.py [out.png]     a look at it"""
import math, os, random, re, sys
from PIL import Image, ImageDraw
import kit
from kit import b, begin, keep, l, lamp, mix, o, poly
from clay import noise
from tudor import tone
import paw_cats as cats, paw_town as t
from paw_town import BOARD, CARD, GLOW, INK, IRON, LEAFY, ROOF, ROPE, STONE, WALL, WOOD, boards, fish, flowers, lantern, plaster, shape, solid, vine

CODE = open(os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Scripts/Pawprint/PawMap.cs')), encoding='utf-8').read(); num = r'(-?[\d.]+)f?'
BRASS = ['6a3a22', '9a6028', 'cc9236', 'f0c050', 'ffe490', 'fff8d4']; YARN = dict(a=('a83a4c', 'e06a6e', 'ffb0a0'), b=('2f7a76', '58ac9c', 'a8e0c8'), c=('6a54a8', '9a82d4', 'd0c0f4')); PALE = 'f6ead0'


def pad(x, y, k, main, toes=None, tilt=0, n=4):
    """The print of a paw: one large pad and the toes above it."""
    toes = toes or main; ca, sa = math.cos(math.radians(tilt)), math.sin(math.radians(tilt)); at = lambda u, v: (x + (u * ca - v * sa) * k, y + (u * sa + v * ca) * k); q = at(0, 1.3); o(*q, 2.1 * k, 1.6 * k, main)
    for i in range(n): u = (i - (n - 1) / 2) * 1.75; q = at(u, -1.6 + abs(u) * .55); o(*q, .82 * k, 1.0 * k, toes)


def post(ring=0, bell=True):
    """One of the nine posts. ring: the bell in the middle, to the left, to the right."""
    begin(46, 74); g = 70; solid(shape(lambda m: m.rectangle((12, g - 56, 18, g), fill=255)), WOOD, 3, boards(9, 1)); solid(shape(lambda m: m.rounded_rectangle((8, g - 60, 38, g - 54), 2, fill=255)), WOOD, 2); l([(18, g - 42), (27, g - 54)], WOOD[2], 2)
    for s in (-1, 1): poly([(15 + s * 2 - 3, g - 59), (15 + s * 4, g - 66), (15 + s * 2 + 3, g - 59)], WOOD[4])
    if bell:
        x = 31 + (0, -3, 3)[ring]; l([(31, g - 54), (x, g - 47)], INK); solid(shape(lambda m: m.polygon([(x - 3, g - 48), (x + 3, g - 48), (x + 5, g - 38), (x + 7, g - 35), (x - 7, g - 35), (x - 5, g - 38)], fill=255)), BRASS, 4, base=3); o(x - (0, -2, 2)[ring], g - 34, 1.6, 1.6, BRASS[1]); b(x - 3, g - 46, 1, 6, BRASS[5])
    else: b(31, g - 54, 1, 5, ROPE[3]); [l([(13 + i, g - 34 - i * 2), (17 - i, g - 26 + i)], WOOD[0]) for i in range(2)]; l([(12, g - 28), (18, g - 33)], WOOD[0])
    return g


def posts():
    for i in range(3): g = post(i); keep('pp_post-%d' % i, 15, g)
    g = post(0, False); keep('pp_post9', 15, g)
    for i in range(3):                                                                  # the bell by which one calls the boat
        begin(60, 78); g = 74; x = 30 + (0, -3, 3)[i]
        for a in (9, 47): solid(shape(lambda m: m.rectangle((a, g - 56, a + 5, g), fill=255)), WOOD, 3, boards(9, 2))
        solid(shape(lambda m: m.polygon([(2, g - 54), (12, g - 66), (48, g - 66), (58, g - 54)], fill=255)), ROOF['lilac'], 5, t.shingles(7, 5)); [poly([(a - 5, g - 64), (a + (a > 30) * 4 - 2, g - 73), (a + 5, g - 64)], ROOF['lilac'][3]) for a in (16, 44)]
        l([(30, g - 54), (x, g - 48)], INK, 2); solid(shape(lambda m: m.polygon([(x - 6, g - 48), (x + 6, g - 48), (x + 9, g - 30), (x + 13, g - 25), (x - 13, g - 25), (x - 9, g - 30)], fill=255)), BRASS, 7, base=3); o(x - (0, -3, 3)[i], g - 23, 2.6, 2.6, BRASS[1]); b(x - 5, g - 45, 2, 11, BRASS[5]); b(x + 1, g - 21, 1, 9, 'c0444c'); keep('pp_harborbell-%d' % i, 30, g)


def yarn(n, f=0):
    """A lamp at the corner of a street: a ball of yarn that unwinds a little and winds itself up again."""
    begin(44, 82); g = 78; k = YARN['abc'[n]]; solid(shape(lambda m: m.rectangle((20, g - 46, 24, g), fill=255)), WOOD, 2, boards(11, n)); solid(shape(lambda m: m.rounded_rectangle((13, g - 4, 31, g), 2, fill=255)), STONE, 2); cx, cy = 22, g - 57; r = 12 - f * .6
    o(cx, cy, r + 1, r + 1, INK); o(cx, cy, r, r, k[0]); o(cx - 1, cy - 1, r - 1.6, r - 1.6, k[1]); o(cx - 1.6, cy - 2, r - 5, r - 5, mix(k[2], 'ffe9a8', .7)); [kit.d.arc((cx - r + i * 3, cy - r + 1, cx + r - 6 + i * 4, cy + r - 1), 100 + i * 24, 290 + i * 8, fill='#' + k[2]) for i in range(3)]; [kit.d.arc((cx - r + 2, cy - r + 3 + i * 4, cx + r - 2, cy + r - 2 + i * 3), 200, 340, fill='#' + k[0]) for i in range(2)]
    y = cy + r; l([(cx + 5, y - 2), (cx + 8, y + 5 + f * 2), (cx + 6, y + 11 + f * 5)], k[1]); lamp(cx, cy, 58); keep('pp_yarn%d-%d' % (n, f), 22, g)


def bench():
    """The backbone of a very large fish, and a cat on it. There is always a cat on it."""
    begin(82, 50); g = 46; [solid(shape(lambda m: m.rectangle((x, g - 12, x + 4, g), fill=255)), STONE, 2) for x in (14, 60)]; solid(shape(lambda m: m.rounded_rectangle((8, g - 17, 70, g - 10), 3, fill=255)), WALL['cream'], 3)
    for i in range(6): x = 18 + i * 8; solid(shape(lambda m: m.rounded_rectangle((x, g - 30 + abs(i - 2) * 1.4, x + 3, g - 15), 1, fill=255)), WALL['cream'], 2)
    solid(shape(lambda m: m.polygon([(66, g - 14), (80, g - 26), (76, g - 14), (80, g - 4)], fill=255)), WALL['cream'], 3); solid(shape(lambda m: m.ellipse((0, g - 25, 18, g - 7), fill=255)), WALL['cream'], 5); o(6, g - 17, 1.6, 1.6, INK)
    for i in range(2):
        im = kit.im.copy(); lit = kit._lit[:]; t.guest(lambda: cats.sleep(cats.CATS['s4'], i), 42, g - 14); keep('pp_bench-%d' % i, 41, g); kit.im = im; kit.d = ImageDraw.Draw(im)


def fountain(f):
    """A bowl of milk that never gets empty."""
    begin(104, 82); g = 74; cx = 52; solid(shape(lambda m: m.ellipse((2, g - 34, 102, g + 6), fill=255)), STONE, 6, plaster(1)); o(cx, g - 16, 44, 14, WALL['blue'][2]); o(cx, g - 15, 42, 12.4, 'f7f0e6'); o(cx - 6, g - 18, 30, 7, 'fffdf6')
    q = f / 4; r = 12 + q * 26; kit.d.ellipse((cx - r, g - 15 - r * .3, cx + r, g - 15 + r * .3), outline='#d8cfe2'); solid(shape(lambda m: m.rectangle((cx - 4, g - 42, cx + 4, g - 15), fill=255)), STONE, 3); solid(shape(lambda m: m.chord((cx - 22, g - 62, cx + 22, g - 32), 0, 180, fill=255)), WALL['pink'], 6); o(cx, g - 47, 22, 4.6, WALL['pink'][5]); o(cx, g - 47, 20, 3.4, 'fffaf0')
    for s in (-1, 1):
        for i in range(5): a = ((i + q) / 5); b(cx + s * (20 + a * 9), g - 45 + a * a * 28, 2, 3, 'fffaf0')
    solid(shape(lambda m: m.ellipse((cx - 7, g - 66, cx + 7, g - 52), fill=255)), WALL['yellow'], 4); [poly([(cx + s * 5 - 3, g - 63), (cx + s * 6, g - 70), (cx + s * 5 + 2, g - 62)], WALL['yellow'][4]) for s in (-1, 1)]; [b(cx + s * 3 - 1, g - 60, 2, 2, INK) for s in (-1, 1)]; lamp(cx, g - 24, 60, 'w'); keep('pp_fountain-%d' % f, cx, g + 4)


def mill(f):
    """Four tails that turn in the wind."""
    begin(82, 126); g = 122; cx = 41; cy = g - 82; solid(shape(lambda m: m.polygon([(cx - 4, cy), (cx + 4, cy), (cx + 6, g), (cx - 6, g)], fill=255)), WOOD, 3, boards(12, 2)); solid(shape(lambda m: m.rounded_rectangle((cx - 11, g - 5, cx + 11, g), 2, fill=255)), STONE, 2)
    for i in range(4):
        a = math.radians(i * 90 + f * 22.5); R = (WALL['peach'], ROOF['lilac'], WALL['white'], IRON)[i]; pts = [(cx + math.cos(a + j * .045) * (5 + j * 3), cy + math.sin(a + j * .045) * (5 + j * 3), 3 + j * .32) for j in range(11)]; solid(shape(lambda m: [m.ellipse((x - r, y - r, x + r, y + r), fill=255) for x, y, r in pts]), R, 4)
    o(cx, cy, 5, 5, INK); o(cx, cy, 4, 4, BRASS[3]); b(cx - 2, cy - 2, 2, 2, BRASS[5]); keep('pp_mill-%d' % f, cx, g)


def small():
    begin(40, 40); g = 36; solid(shape(lambda m: m.polygon([(9, g - 13), (31, g - 13), (28, g), (12, g)], fill=255)), ROOF['rose'], 3); b(8, g - 15, 25, 3, ROOF['rose'][5]); r = random.Random(3)
    for i in range(18): x = 20 + r.uniform(-11, 11); y = g - 15 - r.uniform(0, 15); l([(20 + (x - 20) * .4, g - 14), (x, y)], LEAFY[2]); o(x, y, 2.2, 1.8, LEAFY[r.choice((3, 4, 5))])
    [b(20 + a, g - 27 + abs(a) * .6, 2, 4, 'd6bcf4') for a in (-7, 0, 7)]; keep('pp_catnip', 20, g)
    for i, tint in enumerate((('7a8cd8', 'a4b8f0', 'd4e0ff'), ('9a7cd0', 'bea4ec', 'e4d4ff'), ('d07ca4', 'eca4c4', 'ffd8e8'))): begin(50, 40); flowers(25, 36, 40, i + 4, tint); keep('pp_hydra%d' % i, 25, 36)
    begin(56, 50); g = 46; solid(shape(lambda m: m.rectangle((4, g - 22, 28, g), fill=255)), WOOD, 3, boards(6, 1)); solid(shape(lambda m: m.rectangle((29, g - 18, 52, g), fill=255)), BOARD, 3, boards(6, 2)); solid(shape(lambda m: m.rectangle((14, g - 41, 37, g - 22), fill=255)), BOARD, 3, boards(6, 3)); [fish(20 + i * 6, g - 42 + i % 2 * 2, 1, k=.8) for i in range(3)]; t.nose(40, g - 11, 3); keep('pp_crates', 28, g)
    begin(34, 40); g = 36; solid(shape(lambda m: m.rounded_rectangle((5, g - 28, 29, g), 6, fill=255)), WOOD, 8, boards(5, 2, True)); [b(5, g - q, 25, 2, IRON[4]) for q in (22, 8)]; o(17, g - 28, 11, 4, WOOD[1]); o(17, g - 28, 9, 3, WALL['blue'][3]); keep('pp_barrel', 17, g)
    begin(86, 66); g = 62; [solid(shape(lambda m: m.rectangle((x, g - 50, x + 4, g), fill=255)), WOOD, 2) for x in (4, 78)]; b(4, g - 50, 78, 3, WOOD[5]); b(4, g - 28, 78, 2, WOOD[4])
    for i in range(6): b(14 + i * 12, g - 48, 1, 5, ROPE[3]); q = Image.new('RGBA', (30, 30)); im, d = kit.im, kit.d; kit.im, kit.d = q, ImageDraw.Draw(q); fish(14, 15, 1, (('5c88b4', '88b4d8', 'c8e4f4'), ('d87a3c', 'f8a85c', 'ffd89a'), ('8a7cc0', 'b4a6e4', 'e2daff'))[i % 3], 1.2); kit.im, kit.d = im, d; im.alpha_composite(q.rotate(90), (i * 12, g - 49))
    keep('pp_rack', 43, g)
    begin(70, 46); g = 42; solid(shape(lambda m: m.rectangle((5, g - 22, 64, g), fill=255)), WALL['lilac'], 4, boards(7, 3, True)); solid(shape(lambda m: m.polygon([(1, g - 20), (8, g - 36), (61, g - 36), (68, g - 20)], fill=255)), ROOF['rose'], 5, t.shingles(8, 5, 2)); keep('pp_shed', 35, g)
    begin(28, 30); g = 27; l([(13, g), (12, g - 9), (14, g - 18)], LEAFY[2], 2); [l([(13, g - 4 - i * 4), (13 + s * 6, g - 8 - i * 4)], LEAFY[3 + (s > 0)], 2) for i in range(3) for s in (-1, 1)]; [o(14 + a, g - 20 + e, 2.4, 2, 'f0c050') or b(13 + a, g - 22 + e, 2, 1, 'fff0a0') for a, e in ((-5, 1), (0, -2), (5, 0))]; keep('pp_tansy', 14, g)
    begin(74, 92); g = 88; [solid(shape(lambda m: m.rectangle((x, g - 66, x + 5, g), fill=255)), WALL['white'], 2) for x in (8, 60)]; [b(3, g - 70 + i * 4, 68, 2, WALL['white'][4 - i]) for i in range(2)]; vine(4, 70, g - 70, 5, 30); keep('pp_wisteria', 37, g)
    # the stairs that are only as high as a kitten, and the post on which it measures itself
    begin(104, 66); g = 62
    for i, c in enumerate(('pink', 'yellow', 'mint', 'blue')): solid(shape(lambda m: m.rounded_rectangle((4 + i * 24, g - 13 - i * 13, 100, g), 3, fill=255)), WALL[c], 4, boards(6, i)); pad(15 + i * 24, g - 6 - i * 13, 1.2, WALL[c][1])
    keep('pp_steps', 52, g)
    begin(24, 62); g = 58; solid(shape(lambda m: m.rectangle((8, g - 52, 14, g), fill=255)), WALL['white'], 2, boards(13, 1)); [b(8, g - 10 - i * 5, 4 + (i % 2) * 3, 1, 'c0444c' if i < 5 else INK) for i in range(8)]; keep('pp_height', 11, g)
    begin(20, 12); pad(10, 6, 2, 'cdb394', 'e0c8a6'); keep('pp_paw', 10, 6)
    begin(20, 12); pad(10, 6, 2, 'ffd98a', 'fff2c0'); lamp(10, 6, 20); keep('pp_pawlit', 10, 6)
    begin(46, 38); g = 34; solid(shape(lambda m: m.rectangle((5, g - 17, 33, g), fill=255)), CARD, 3, boards(6, 1)); o(18, g - 20, 5, 3.6, 'f0a0a8'); [l([(18, g - 17), (14 + i * 2.6, g - 23)], 'ffd8d4') for i in range(4)]; b(38, g - 24, 2, 24, WOOD[3]); solid(shape(lambda m: m.rounded_rectangle((31, g - 30, 45, g - 18), 2, fill=255)), BOARD, 2); pad(38, g - 24, 1, INK, tilt=14); keep('pp_shop', 19, g)
    begin(34, 40); g = 36; solid(shape(lambda m: m.rectangle((8, g - 32, 11, g), fill=255)), WOOD, 2); solid(shape(lambda m: m.rectangle((24, g - 14, 27, g), fill=255)), WOOD, 2); solid(shape(lambda m: m.rounded_rectangle((7, g - 17, 28, g - 12), 2, fill=255)), BOARD, 2); solid(shape(lambda m: m.rounded_rectangle((6, g - 34, 12, g - 27), 2, fill=255)), WOOD, 2); keep('pp_chair', 17, g)
    begin(34, 26); g = 22; solid(shape(lambda m: m.rounded_rectangle((3, g - 5, 31, g), 2, fill=255)), WALL['white'], 2); b(4, g - 3, 27, 1, 'd9808c'); solid(shape(lambda m: m.chord((8, g - 17, 26, g - 3), 0, 180, fill=255)), ROOF['blue'], 4); o(17, g - 10, 9, 2.6, 'f8e6b8'); o(6, g - 9, 2.4, 2.4, ROOF['blue'][4]); o(6, g - 9, 1, 1, WALL['white'][3]); keep('pp_bowl', 17, g)


def boat(f=0):
    """Oar's boat, stern first."""
    begin(96, 58); g = 50 + f; cx = 48; o(cx, g + 1, 44, 5, '35567a'); solid(shape(lambda m: m.polygon([(4, g - 20), (14, g - 4), (26, g + 2), (70, g + 2), (84, g - 4), (93, g - 24), (80, g - 17), (18, g - 15)], fill=255)), ROOF['teal'], 6, boards(6, 4)); poly([(10, g - 17), (18, g - 15), (80, g - 17), (87, g - 20), (78, g - 12), (20, g - 11)], WOOD[1])
    solid(shape(lambda m: m.rectangle((38, g - 17, 58, g - 14), fill=255)), BOARD, 2); solid(shape(lambda m: m.rectangle((87, g - 44, 89, g - 20), fill=255)), WOOD, 1); fish(88, g - 40, -1, k=1.1); lamp(88, g - 40, 46); [poly([(4 + a, g - 20), (4 + a + 1, g - 29), (12 + a, g - 17)], ROOF['teal'][4]) for a in (0, 6)]; keep('pp_boat-%d' % f, cx, 50)


def moon(n):
    """The moon of the harbor has a cat in it. Which one one sees depends on how often one has been here."""
    begin(116, 116); c = 58; R = 40
    for i in range(9): kit.d.ellipse((c - R - 14 + i * 1.6, c - R - 14 + i * 1.6, c + R + 14 - i * 1.6, c + R + 14 - i * 1.6), fill=(255, 232, 168, 10 + i * 6))
    disc = lambda m: m.ellipse((c - R, c - R, c + R, c + R), fill=255); gold = ['c89a5c', 'dcb470', 'eccc88', 'f8dea0', 'ffecb8', 'fff6d8']
    if n < 2:                                                                            # crescent, half
        mask = shape(disc); d = ImageDraw.Draw(mask); (d.ellipse((c - R + 20, c - R - 10, c + R + 26, c + R - 4), fill=0) if n == 0 else d.rectangle((c + 2, 0, 200, 200), fill=0)); solid(mask, gold, 8, plaster(6), base=3.4)
    else: solid(shape(disc), gold, 10, lambda x, y: (noise(x / 9, y / 9, 6) - .62) * 1.6 if noise(x / 9, y / 9, 6) > .62 else 0, base=3.5)
    look = cats.CATS['purl']
    if n == 0: t.guest(lambda: cats.sleep(look, 0, 1.25), c - 4, c + R - 5)
    elif n == 1: t.guest(lambda: cats.sleep(look, 0, 1.3), c - 10, c - 10); solid(shape(lambda m: m.rounded_rectangle((c - 1, c - 16, c + 5, c + 6), 3, fill=255)), cats.COAT['milk'], 3)
    elif n == 2: t.guest(lambda: cats.sleep(look, 0, 1.6), c, c + 24)
    else:
        t.guest(lambda: cats.peek(look), c, c + 6); solid(shape(lambda m: m.polygon([(c - 36, c + 2), (c - 14, c - 4), (c + 14, c - 1), (c + 37, c - 5), (c + 34, c + 22), (c + 18, c + 36), (c, c + 41), (c - 20, c + 36), (c - 35, c + 20)], fill=255)), WALL['blue'], 8, lambda x, y: (WALL['white'], 0) if (x // 9 + y // 9) % 2 else 0); b(c - 11, c - 17, 24, 0, INK)
    keep('pp_moon%d' % n, c, c)


def prints():
    """Marks. Some of them purr."""
    begin(40, 26); pad(12, 14, 2, '4f7690', '4f7690', -6); pad(28, 11, 2, '4f7690', '4f7690', 8); [b(x, y, 1, 1, 'cfe6ee') for x, y in ((11, 14), (27, 11), (15, 9), (31, 7))]; keep('pp_wet', 20, 13)
    begin(20, 20); pad(10, 10, 2, '4f7690', '4f7690', 7); b(9, 11, 2, 1, 'cfe6ee'); keep('pp_wet1', 10, 10)
    begin(20, 20); pad(10, 10, 2, '2b2f6a', '2b2f6a'); b(12, 11, 1, 2, '6a74c4'); b(4, 8, 1, 1, 'b9a48c'); keep('pp_ink', 10, 10)
    begin(20, 20); pad(10, 10, 2.1, 'a4685c', 'c08674', 13); keep('pp_own', 10, 10)
    begin(64, 54); pad(32, 27, 8, '3a5f80', '3a5f80'); pad(32, 28, 6.6, '33567a', '2f5074'); [b(x, y, 5, 1, '8fbccc') for x, y in ((20, 39), (33, 44), (18, 14), (42, 12))]; keep('pp_big', 32, 27)
    begin(120, 92); solid(shape(lambda m: m.rounded_rectangle((2, 4, 117, 88), 16, fill=255)), ['8a7a72', 'a8968a', 'c4b09a', 'd9c7aa', 'e8dabc', 'f4ebd2'], 5, lambda x, y: (noise(x / 3, y / 3, 3) - .5) * .9, base=3.2); r = random.Random(5)
    for j in range(7):
        for i in range(6): q = (6 - j) / 6; pad(16 + i * 17.5 + r.uniform(-3, 3) * q, 78 - j * 11.4 + r.uniform(-2, 2) * q, 1.15, 'a08a78', None, r.uniform(-32, 32) * q + 4 * (1 - q))
    keep('pp_sand', 60, 46)
    begin(70, 14); solid(shape(lambda m: m.rectangle((1, 2, 68, 10), fill=255)), ['8a6a58', 'b08c70', 'd2b08c', 'e8cca4', 'f6e2be', 'fff4da'], 2, boards(20, 3, True)); [b(x, 6, 1, 1, '7a5c50') for x in (5, 64)]; keep('pp_plank', 35, 6)
    begin(52, 40); kit.d.arc((8, 8, 44, 44), 180, 360, fill='#8d7560', width=2); [l([(26 + math.cos(a) * 19, 26 + math.sin(a) * 19), (26 + math.cos(a) * 24, 26 + math.sin(a) * 24)], '8d7560', 2) for a in (math.radians(200 + i * 28) for i in range(6))]; keep('pp_drawsun', 26, 28)
    begin(60, 34); kit.d.arc((8, 8, 52, 44), 180, 360, fill='#8d7560', width=2); l([(2, 26), (58, 26)], '8d7560', 2); [l([(x, 26), (x, 14 + abs(x - 30) * .35)], '8d7560') for x in range(14, 48, 8)]; keep('pp_drawbridge', 30, 24)


def dew(f):
    """A word that stayed in the air."""
    begin(26, 34); y = 18 + (0, -1, -2, -1)[f]; o(13, y, 8, 8, '6f9fd4'); poly([(6, y - 4), (13, y - 15), (20, y - 4)], '6f9fd4'); o(13, y, 6.6, 6.6, 'a8d0f0'); poly([(8, y - 4), (13, y - 13), (18, y - 4)], 'a8d0f0'); o(11.5, y - 1, 4, 4.4, 'dcf2ff'); b(9, y - 4, 2, 3, 'ffffff'); [b(9 + i * 3, y + 3, 2, 1, '5a80b8') for i in range(3)]; lamp(13, y, 26, 'c'); keep('pp_dew-%d' % f, 13, 30)


def lakeside():
    """At the old lake: the ticket, a small lamp on the side of the pier, and a box that stays dry in the rain."""
    for lit in (0, 1):
        begin(24, 40); g = 36; solid(shape(lambda m: m.rectangle((10, g - 22, 13, g), fill=255)), WOOD, 1); solid(shape(lambda m: m.rounded_rectangle((6, g - 35, 17, g - 22), 3, fill=255)), IRON, 2); b(8, g - 32, 8, 8, GLOW[4] if lit else '4a5478'); b(9, g - 31, 3, 3, GLOW[5] if lit else '6a7498')
        if lit: lamp(12, g - 28, 48)
        keep('pp_lamp-%d' % (1 - lit), 12, g)
    for f in (0, 1):
        begin(58, 48); g = 44; solid(shape(lambda m: m.rectangle((10, g - 22, 46, g), fill=255)), CARD, 3, plaster(2)); b(26, g - 22, 4, 22, ROPE[4]); pad(38, g - 9, 1.4, CARD[1])
        if f: poly([(10, g - 22), (2, g - 36), (27, g - 38), (28, g - 22)], CARD[4]); poly([(46, g - 22), (55, g - 34), (30, g - 38), (28, g - 22)], CARD[3]); b(12, g - 24, 33, 3, CARD[0]); l([(8, g - 32), (20, g - 33)], CARD[1]); l([(9, g - 29), (13, g - 27), (17, g - 30)], CARD[1])
        else: poly([(8, g - 24), (48, g - 24), (46, g - 20), (10, g - 20)], CARD[5])
        keep('pp_cardbox-%d' % f, 28, g)
    begin(44, 26); solid(shape(lambda m: m.rounded_rectangle((2, 3, 41, 22), 3, fill=255)), WALL['cream'], 3, plaster(3)); [o(2, y, 1.6, 1.6, INK) or o(41, y, 1.6, 1.6, INK) for y in (8, 13, 18)]; pad(14, 13, 2, '4f7690'); [b(25, 8 + i * 4, 11 - i * 3, 1, 'a08a9a') for i in range(3)]; keep('pp_ticket', 22, 13)


def strings():
    """Fish lanterns on their lines, as long as the map says."""
    rows = re.findall(r'\(new\(' + num + ', ' + num + r'\), new\(' + num + ', ' + num + r'\), (\d+)\)', re.search(r'Strings =\s*\{(.*?)\n        \};', CODE, re.S).group(1))
    for n, (ax, ay, bx, by, k) in enumerate(rows):
        ax, ay, bx, by = (float(v) * 24 for v in (ax, ay, bx, by)); k = int(k); w = round(abs(bx - ax)); rise = round(by - ay); sag = 10 + w * .05
        for f in range(3):
            begin(w + 24, abs(rise) + 64); top = 8 + max(0, rise); at = lambda q: (12 + w * q, top - rise * q + sag * 4 * q * (1 - q)); l([at(i / 24) for i in range(25)], '4a4470')
            for i in range(k):
                x, y = at((i + .7) / (k + .4)); sway = (0, 1, -1)[(f + i) % 3]; l([(x, y), (x + sway, y + 6)], '4a4470'); fish(x + sway, y + 10, 1 if i % 2 else -1, ('d8743c', 'ffab5e', 'ffe2a0'), 1.5); lamp(x + sway, y + 10, 34)
            keep('pp_string%d-%d' % (n, f), 12, top)


def everything():
    posts(); bench(); small(); prints(); lakeside(); strings()
    for n in range(3): [yarn(n, f) for f in range(3)]
    for f in range(4): fountain(f); mill(f); dew(f); moon(f)
    for f in range(2): boat(f)
    bare = ('pp_string', 'pp_moon', 'pp_wet', 'pp_ink', 'pp_own', 'pp_big', 'pp_draw', 'pp_paw', 'pp_hydra', 'pp_sand')
    for n in list(kit.parts):
        if n.startswith('pp_') and not n.startswith(bare): t.edge(n)


if __name__ == '__main__': everything(); t.look(sys.argv[1] if len(sys.argv) > 1 else 'paw_things.png', None, 1500)
