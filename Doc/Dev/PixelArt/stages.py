"""The rooms in which the bosses open their fights (owner, 2026-12-26): the game's own floors, walls, lights, trees and houses, laid the way
the game lays them, only the walls are higher and the light is set for the scene. One pixel here is one pixel in the game.
480 by 270 of a room is seen on an ordinary screen and more of it at the sides on a wide one; past its edges it is dark.
Run after dungeon.py and pack.py, from this folder:  python3 stages.py [names]"""
import math, os, random, sys
from multiprocessing import Pool
from PIL import Image, ImageChops, ImageDraw
import kit

W, H, CX, FY = 816, 288, 408, 233                         # the boss stands at CX, FY
SEEN = 168, 9                                             # what an ordinary screen shows begins here
SIDE = 84                                                 # so far from the ends nothing lies about; there it is nearly dark
BAYER = (0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5)
_sheet = {}


def piece(name):
    """A picture of the World sheet and where its foot is."""
    if not _sheet:
        _sheet[''] = Image.open(os.path.join(kit.OUT, 'World.png')).convert('RGBA')
        for line in open(os.path.join(kit.OUT, 'World.txt'), encoding='utf8'):
            t = line.split()
            if len(t) >= 7 and t[0] != '@': _sheet[t[0]] = [round(float(v)) for v in t[1:7]]
    x, y, w, h, fx, fy = _sheet[name]
    return _sheet[''].crop((x, y, x + w, y + h)), fx, fy


class Room:
    def __init__(s, ambient, air=(1, 1, 1), seed=1):
        s.im = Image.new('RGBA', (W, H), (8, 6, 14, 255)); s.ambient, s.air, s.d, s.lamps, s.alive = ambient, air, random.Random(seed), [], []

    # ---- laying it out ----------------------------------------------------------------------------------------------------------------
    def lay(s, name, x0, y0, x1, y1, ox=0, oy=0):
        p = piece(name)[0]; area = Image.new('RGBA', (x1 - x0, y1 - y0))
        for y in range(-(oy % p.height), y1 - y0, p.height):
            for x in range(-(ox % p.width), x1 - x0, p.width): area.paste(p, (x, y))
        s.im.alpha_composite(area, (x0, y0))

    def put(s, name, x, y, flip=False, dim=1.0):
        p, fx, fy = piece(name)
        if flip: p, fx = p.transpose(Image.FLIP_LEFT_RIGHT), p.width - fx
        if dim < 1: a = p.getchannel('A'); p = Image.blend(Image.new('RGBA', p.size, (10, 8, 20, 255)), p, dim); p.putalpha(a)
        big = Image.new('RGBA', (W, H)); big.paste(p, (round(x - fx), round(y - fy))); s.im.alpha_composite(big)

    def wall(s, n, top=8, more=3, every=5):
        """The wall behind: its coping, the course as the game draws it, more courses below, and the dark at its foot. Returns where the floor begins."""
        s.lay(f'd_walltop_{n}', 0, 0, W, top); faces = [piece(f'd_wall_{n}')[0], piece(f'd_wallb_{n}')[0]]; step = 6 if n in (5, 7) else 8 if n == 4 else 12; a, z = (21, 27) if n == 7 else (9, 15) if n == 5 else (16, 24) if n == 4 else (15, 27)
        for i, x in enumerate(range(0, W, 24)):
            f = faces[(i * 7 + 3) % every == 0]; s.im.paste(f.crop((0, 0, 24, 27 if n != 4 else 24)), (x, top)); y = top + (27 if n != 4 else 24)
            for j in range(more * 12 // step): shift = (7 * j + 5) % 24; s.im.paste(ImageChops.offset(faces[0], shift, 0).crop((0, a, 24, z)), (x, y)); y += step
            s.im.paste(faces[0].crop((0, 27, 24, 33)), (x, y))
        return y + 6

    def hall(s, n, more=3, every=5):
        """A whole room of one floor of the dungeon."""
        floor = s.wall(n, more=more, every=every); s.lay(f't_dungeon_{n}', 0, floor, W, H, oy=-floor)
        for i in range(12): s.dim(0, floor + i, W, floor + i + 1, .42 + .05 * i)
        return floor

    def channel(s, y, reach, *names):
        """Acid or lava that runs in from both ends, this far."""
        for i in range(reach // 24 + 1): [s.put(names[i % len(names)], x, y) for x in (reach - 12 - i * 24, W - reach + 12 + i * 24)]

    def dim(s, x0, y0, x1, y1, k):
        box = (x0, y0, x1, y1); s.im.paste(Image.blend(Image.new('RGBA', (x1 - x0, y1 - y0), (8, 6, 14, 255)), s.im.crop(box), k), box)

    def litter(s, n, count, y0, y1, clear=70, kinds=(0, 1, 2, 3)):
        for _ in range(count):
            for _ in range(20):
                x, y = s.d.uniform(SIDE + 14, W - SIDE - 14), s.d.uniform(y0, y1)
                if math.hypot((x - CX) / 1.5, y - FY) > clear: break
            s.put(f'd_litter_{n}_{s.d.choice(kinds)}', x, y)

    def heap(s, n, x, y, count, wide, tall=10, kinds=(0, 1, 2, 3)):
        """Things piled up in a corner."""
        for a, b in sorted(((s.d.gauss(0, wide * .45), s.d.uniform(-tall, tall)) for _ in range(count)), key=lambda q: q[1]): s.put(f'd_litter_{n}_{s.d.choice(kinds)}', x + a, y + b - max(0, 1 - abs(a) / wide) * tall)

    # ---- light ------------------------------------------------------------------------------------------------------------------------
    def lamp(s, x, y, r, col, strong=1.0, flat=.62, soft=1.7): s.lamps.append((x, y, r, r * flat, col, strong, soft))

    def torch(s, name, x, y, r, col, strong=.9, still=False):
        """A light of the game with its glow. It burns in the scene, so it is not painted here unless still."""
        if still: s.put(name, x, y)
        else: s.alive.append((name.split('-')[0], x, y))
        s.lamp(x, y - 8, r, col, strong, .92); s.lamp(x, y + 46, r * 1.15, col, strong * .55, .5)

    def lit(s):
        """Everything in the light that falls on it: a few steps from dark to bright, broken up like the rest of the art."""
        base = s.im.convert('RGB'); maps = []
        for x, y, rx, ry, col, strong, soft in s.lamps:
            rx, ry = rx * 1.41, ry * 1.41; g = Image.radial_gradient('L').point([round(255 * max(0, 1 - v / 181) ** soft) for v in range(256)]).resize((max(2, round(rx * 2)), max(2, round(ry * 2))), Image.BICUBIC); m = Image.new('L', (W, H)); m.paste(g, (round(x - rx), round(y - ry))); maps.append((m.tobytes(), [v * strong for v in col]))
        px = base.tobytes(); out = bytearray(len(px)); steps = 11; (ar, ag, ab), (tr, tg, tb) = s.ambient, s.air; table = [[(i / steps * c[0], i / steps * c[1], i / steps * c[2]) for i in range(steps + 2)] for _, c in maps]; grids = [m for m, _ in maps]
        for y in range(H):
            row = y * W; edge = min(1, .62 + y / 70) * min(1, .55 + (H - y) / 60)
            for x in range(W):
                i = row + x; t = (BAYER[(y & 3) * 4 + (x & 3)] + .5) / 16; r, g, b = ar, ag, ab
                for m, k in zip(grids, table):
                    v = m[i]
                    if v: q = k[int(v * steps / 255 + t)]; r += q[0]; g += q[1]; b += q[2]
                far = min(1, max(0, (min(x, W - 1 - x) - 6) / 96)); far = int(far * 9 + t) / 9 * edge; j = i * 3; R, G, B = px[j], px[j + 1], px[j + 2]; o = .055
                R = (R * r * tr + 255 * o * max(0, r - .55)) * far; G = (G * g * tg + 255 * o * max(0, g - .55)) * far; B = (B * b * tb + 255 * o * max(0, b - .55)) * far
                out[j] = min(255, int(R)); out[j + 1] = min(255, int(G)); out[j + 2] = min(255, int(B))
        im = Image.frombytes('RGB', (W, H), bytes(out)); return im.quantize(250, method=Image.MEDIANCUT, kmeans=1, dither=0)


WARM, FIRE, GREEN, ICE, VIOLET, ROSE, GOLD, PALE = (1.0, .72, .42), (1.0, .50, .20), (.42, 1.0, .52), (.52, .80, 1.0), (.68, .46, 1.0), (1.0, .36, .58), (1.0, .80, .40), (.86, .88, 1.0)


# ---- the ten floors ------------------------------------------------------------------------------------------------------------------------
def slime_king():
    s = Room((.26, .27, .36), seed=3); f = s.hall(1); s.litter(1, 14, f + 20, H - 8, kinds=(0, 2, 3))
    for x, y in ((236, 150), (292, 128), (548, 136), (604, 168), (330, 262), (505, 268), (190, 226), (640, 236)): s.put(f'd_litter_2_{(x + y) % 2 * 3}', x, y)
    s.channel(f + 13, 228, 'd_lava_2-0', 'd_lava_2-1')
    [s.lamp(CX + x * 252, f + 14, 110, GREEN, .8, .6) for x in (-1, 1)]
    for x in (-252, -128, 128, 252): s.torch('d_light_1', CX + x, 52, 74, FIRE, .95)
    s.lamp(CX, FY - 6, 240, (.62, 1.0, .58), 1.0, .50, 1.3); s.lamp(CX, 110, 200, (.45, 1.0, .5), .40, .6); return s


def goblin_chief():
    s = Room((.24, .32, .36), seed=5); f = s.hall(2); s.litter(2, 12, f + 22, H - 8); s.heap(10, 214, 150, 13, 40, 9, (0, 2)); s.heap(10, 612, 158, 10, 34, 8, (0, 2, 3)); s.put('d_chest_open', 246, 172); s.put('d_chest', 584, 178); s.put('p_loot', 270, 182); s.put('p_loot', 556, 188)
    for x in (-262, -134, 134, 262): s.torch('d_light_2', CX + x, 50, 70, GREEN, .8)
    s.lamp(CX, FY - 6, 236, (1.0, .84, .56), 1.0, .50, 1.3); s.lamp(214, 150, 80, GOLD, .5); s.lamp(612, 158, 70, GOLD, .45); return s


def alpha_wolf():
    s = Room((.26, .30, .42), seed=8); f = s.hall(3, every=4); s.litter(3, 10, f + 20, H - 8, kinds=(0, 1, 3))
    for x, y, k in ((206, 132, 0), (250, 118, 2), (586, 120, 0), (628, 140, 2), (178, 206, 2), (648, 214, 0), (300, 274, 0), (520, 272, 2), (224, 250, 0), (596, 256, 2), (340, 112, 0), (470, 110, 2)): s.put(f'd_litter_7_{k}', x, y)              # it brought the winter with it
    for x, y in ((230, 142), (606, 150), (194, 224), (630, 232), (276, 108), (548, 108)): s.put('d_litter_7_1', x, y)
    for x in (-250, -140, 140, 250): s.torch('d_light_3', CX + x, 52, 62, WARM, .8)
    s.lamp(CX, FY - 6, 250, (.72, .90, 1.12), 1.10, .52, 1.25); s.lamp(CX, 110, 210, ICE, .35, .6); return s


def skeleton_lord():
    s = Room((.28, .24, .32), seed=11); f = s.hall(4, every=3); s.litter(4, 10, f + 20, H - 8, kinds=(0, 2, 3)); s.heap(4, 202, 128, 16, 46, 14, (0, 2)); s.heap(4, 622, 130, 16, 46, 14, (0, 2)); s.heap(4, 146, 250, 8, 28, 8, (0, 2)); s.heap(4, 676, 250, 8, 28, 8, (0, 2))
    for x in (-150, 150): s.torch('d_light_4', CX + x, 56, 74, WARM, .9)
    for x, y in ((-248, 176), (248, 176), (-182, 146), (182, 146)): s.torch('d_light_4', CX + x, y, 66, WARM, .8)
    s.lamp(CX, FY - 6, 236, (1.0, .82, .58), .95, .50, 1.3); return s


def orc_warlord():
    s = Room((.26, .24, .42), seed=14); f = s.hall(5, every=3); s.litter(5, 12, f + 22, H - 8)
    for x, y in ((190, 138), (228, 122), (590, 124), (630, 142), (166, 214), (652, 220)): s.put('d_litter_5_1', x, y); s.put('d_litter_5_0', x + 16, y + 9)
    for x in (-236, -138, 138, 236): s.torch('d_light_5', CX + x, 54, 70, ICE, .75)
    s.lamp(CX, FY - 6, 240, (1.0, .80, .60), 1.0, .50, 1.3); s.lamp(200, 140, 90, VIOLET, .7); s.lamp(616, 140, 90, VIOLET, .7); return s


def elder_elemental():
    s = Room((.30, .22, .26), seed=17); f = s.hall(6); s.litter(6, 14, f + 40, H - 8)
    s.channel(f + 13, 252, 'd_lava_6-0'); s.channel(f + 37, 180, 'd_lava_6-1')
    for x in (-1, 1): s.lamp(CX + x * 250, f + 22, 130, FIRE, 1.1, .7); s.torch('d_light_6', CX + x * 196, 172, 70, FIRE, .8); s.torch('d_light_6', CX + x * 118, 54, 66, FIRE, .8)
    s.lamp(CX, FY - 20, 230, (.62, .86, 1.15), 1.05, .56, 1.3); return s


def lich():
    s = Room((.24, .30, .42), seed=20); f = s.hall(7); s.litter(7, 14, f + 20, H - 8); s.heap(4, 196, 136, 9, 36, 9, (0, 2)); s.heap(4, 628, 138, 9, 36, 9, (0, 2))
    for x in (-250, -132, 132, 250): s.torch('d_light_7', CX + x, 56, 66, ICE, .7)
    s.lamp(CX, FY - 6, 236, (.62, 1.0, .80), .95, .50, 1.3); s.lamp(CX, 100, 190, GREEN, .42, .62); return s


def cursed_alpha():
    s = Room((.26, .28, .42), seed=23); f = s.hall(8); s.litter(8, 16, f + 26, H - 8)
    for x, y, q in ((150, 118, 0), (204, 132, 1), (256, 114, 0), (560, 114, 1), (612, 132, 0), (668, 120, 1), (128, 190, 1), (690, 196, 0), (312, 104, 1), (506, 104, 0), (150, 272, 0), (668, 276, 1)): s.put('d_tree_8', x, y, q > 0)
    for x, y in ((-196, 150), (196, 150), (-108, 62), (108, 62), (-262, 226), (262, 230)): s.torch('d_light_8', CX + x, y, 62, VIOLET, .9)
    s.lamp(CX, FY - 6, 240, (.92, .78, 1.10), 1.0, .50, 1.3); return s


def phantom_knight():
    s = Room((.28, .22, .34), seed=26); f = s.hall(9, every=3); s.litter(9, 10, f + 22, H - 8, kinds=(1, 2, 3))
    for x in (-250, -132, 132, 250): s.torch('d_light_9', CX + x, 56, 68, FIRE, .8)
    for x in (-206, 206): s.torch('d_light_9', CX + x, 176, 72, FIRE, .8)
    s.lamp(CX, FY - 6, 236, (.80, .74, 1.12), 1.05, .50, 1.3); s.lamp(CX, 100, 180, VIOLET, .45, .62); return s


def abyss_lord():
    s = Room((.28, .22, .30), seed=29); f = s.hall(10, every=4); s.litter(10, 12, f + 40, H - 8, kinds=(0, 2, 3)); s.heap(10, 176, 176, 20, 52, 14, (0, 2, 3)); s.heap(10, 646, 178, 20, 52, 14, (0, 2, 3))
    s.channel(f + 13, 228, 'd_lava_10-0')
    for x in (-1, 1): s.lamp(CX + x * 262, f + 14, 120, FIRE, 1.0, .6); s.torch('d_light_10', CX + x * 134, 54, 74, GOLD, .85); s.torch('d_light_10', CX + x * 190, 158, 70, GOLD, .8)
    s.lamp(CX, FY - 6, 240, (1.0, .66, .60), 1.05, .50, 1.3); s.lamp(CX, 96, 190, FIRE, .42, .62); return s


# ---- the town, where the raids are met ---------------------------------------------------------------------------------------------------------
def street(s, y=96, ground='t_plaza'):
    """The square with a paved way across it."""
    s.lay(ground, 0, 0, W, H); s.lay('t_avenue', 0, y + 30, W, y + 46); [s.lay('kerb', 0, q, W, q + 6) for q in (y + 26, y + 46)]


def houses(s, row):
    for name, x, y, *more in sorted(row, key=lambda q: q[2]): s.put(name, x, y, bool(more and more[0]))


def goblin_king():
    s = Room((.30, .28, .46), seed=33); street(s); houses(s, [('b_MARKET_HALL_dmg2', 236, 122), ('b_SE003_dmg2', 520, 112), ('b_PR002_dmg1', 612, 116), ('home3', 84, 114), ('home5', 716, 118), ('b_AM001_dmg2', 372, 104)]); s.put('night_stall', 616, 176); s.put('handcart', 566, 196); s.put('handcart', 214, 190, True)
    for x, y in ((280, 206), (300, 190), (548, 214), (588, 224), (232, 214), (640, 202), (330, 268), (500, 270)): s.put('p_loot', x, y)
    s.heap(10, 250, 206, 9, 30, 6, (0, 2)); s.heap(10, 596, 214, 8, 26, 6, (0, 2)); [s.torch('lamp', CX + x, y, 70, WARM, .9, True) for x, y in ((-168, 168), (168, 168), (-290, 172), (292, 174))]
    s.lamp(CX, FY - 6, 240, (1.0, .82, .56), 1.0, .50, 1.3); s.lamp(240, 90, 110, FIRE, .55); s.lamp(560, 90, 100, FIRE, .45); return s


def ogre_lord():
    s = Room((.32, .30, .46), seed=36); s.lay('t_grass', 0, 0, W, H); s.lay('t_street', 0, 150, W, 188); [s.lay('kerb', 0, q, W, q + 6) for q in (146, 188)]
    houses(s, [('b_SV001_ruin', 262, 118), ('home5', 150, 122), ('b_AM004_dmg2', 584, 120), ('home3', 704, 124), ('fir0', 330, 104), ('fir1', 372, 98), ('fir0', 450, 100), ('fir1', 496, 106), ('fir0', 206, 104), ('birch', 646, 108), ('fir0', 60, 118), ('fir1', 770, 120)])
    for name, x, y in (('boulder0', 222, 214), ('boulder2', 616, 226), ('logpile', 180, 252), ('fence', 640, 146), ('fence', 592, 146), ('hay', 238, 150), ('handcart', 560, 206), ('bush0', 300, 128), ('bush1', 524, 130), ('boulder1', 330, 276), ('hay', 676, 262)): s.put(name, x, y)
    [s.torch('lamp', CX + x, y, 66, WARM, .85, True) for x, y in ((-160, 146), (164, 146))]; s.lamp(CX, FY - 6, 244, (1.0, .84, .60), 1.0, .50, 1.3); s.lamp(262, 96, 90, FIRE, .55); return s


def fire_dragon():
    s = Room((.24, .22, .38), seed=39); street(s); houses(s, [('b_MARKET_HALL_ruin', 262, 124), ('b_SE002_ruin', 120, 118), ('b_PR003_ruin', 556, 114), ('b_RS002_ruin', 676, 122), ('b_AM001_ruin', 398, 104), ('b_SV001_ruin', 470, 108)]); s.put('handcart', 604, 186); s.put('bench', 200, 176); [s.torch('lamp', CX + x, y, 40, FIRE, .3, True) for x, y in ((-232, 170), (236, 172))]
    for x, y, r in ((250, 92, 130), (120, 96, 90), (560, 86, 110), (680, 96, 110), (410, 80, 120)): s.lamp(x, y, r * .86, FIRE, 1.15, .86)
    s.litter(6, 14, 140, H - 8, 60, (1, 2)); s.lamp(CX, FY - 2, 250, (.62, .66, .98), .80, .46, 1.3); return s


def shadow_demon():
    s = Room((.20, .23, .40), seed=42); street(s); houses(s, [('home1', 186, 122), ('home7', 296, 116), ('home9', 522, 116), ('home3', 636, 122), ('home5', 76, 118), ('home0', 744, 120), ('b_AM001_dmg1', 408, 104)])
    ink = ImageDraw.Draw(s.im); posts = [(-262, 176), (-150, 160), (150, 160), (262, 178)]
    for x, y in posts: s.put('lamp', CX + x, y, dim=.55)                                                     # she has eaten the light out of them
    for (a, b), (c, e) in zip(posts, posts[1:]):
        if a < 0 < c: continue
        for q in range(6):                                                                                 # threads from post to post
            y0, y1 = b - 40 + q * 6, e - 40 + q * 6; pts = [(CX + a + (c - a) * t / 14, y0 + (y1 - y0) * t / 14 + (13 - q * 1.6) * math.sin(math.pi * t / 14)) for t in range(15)]; ink.line(pts, fill=(196, 180, 226, 255) if q % 2 else (142, 122, 182, 255))
        for t in range(1, 7): x = CX + a + (c - a) * t / 7; k = math.sin(math.pi * t / 7); y = b + (e - b) * t / 7; ink.line([(x, y - 40 + 13 * k), (x + 2 - t % 3, y - 10 + 5 * k)], fill=(142, 122, 182, 255))
    for cx, cy, r in ((112, 252, 44), (704, 250, 46), (246, 96, 40), (578, 98, 40)):                                    # webs over the corners
        for i in range(9): a = math.tau * i / 9 + .2; ink.line([(cx, cy), (cx + math.cos(a) * r, cy + math.sin(a) * r * .8)], fill=(156, 138, 194, 255))
        for q in (.3, .52, .76, .96): ink.line([(cx + math.cos(math.tau * i / 9 + .2) * r * q, cy + math.sin(math.tau * i / 9 + .2) * r * q * .8) for i in range(10)], fill=(186, 170, 218, 255))
    s.lamp(CX, FY - 6, 244, (.60, .86, 1.02), .84, .50, 1.3); s.lamp(CX, 90, 200, (.40, .62, .90), .42, .6); s.lamp(190, 96, 90, ROSE, .30); s.lamp(630, 96, 90, ROSE, .30); return s


def ancient_titan():
    s = Room((.32, .38, .46), seed=45); s.lay('t_grass', 0, 0, W, H); s.put('cliff', CX, 150)
    for i in range(16): s.dim(0, 146 + i, W, 147 + i, .46 + .034 * i)
    for i in range(26): x = 116 + i * 23.4 + s.d.uniform(-6, 6); abs(x - CX) > 66 and s.put(('bush0', 'fern', 'boulder1', 'bush1', 'fern')[i % 5], x, 154 + s.d.uniform(-2, 7))
    houses(s, [('fir0', 132, 150), ('fir1', 92, 166), ('fir0', 690, 152), ('fir1', 736, 168), ('fir0', 40, 158), ('fir0', 782, 160), ('fir1', 170, 176), ('fir1', 652, 178), ('birch', 118, 196), ('birch', 706, 200)])
    for name, x, y in (('boulder2', 282, 176), ('boulder0', 330, 160), ('boulder2', 544, 172), ('boulder1', 498, 158), ('boulder0', 206, 224), ('boulder1', 246, 262), ('boulder2', 616, 240), ('boulder1', 566, 270), ('hollowlog', 160, 262), ('bush0', 654, 214), ('fern', 224, 196), ('fern', 602, 200), ('bush1', 300, 280), ('boulder1', 372, 152), ('boulder1', 452, 150)): s.put(name, x, y)
    s.lamp(CX, FY - 6, 250, (.86, 1.0, .92), 1.0, .50, 1.25); s.lamp(CX, 110, 120, ICE, .75, 1.0); s.lamp(190, 70, 170, (.8, .9, 1.0), .62, .8); s.lamp(626, 70, 170, (.8, .9, 1.0), .62, .8); return s


PLACES = {'SLIME_KING': slime_king, 'GOBLIN_CHIEF': goblin_chief, 'ALPHA_WOLF': alpha_wolf, 'SKELETON_LORD': skeleton_lord, 'ORC_WARLORD': orc_warlord, 'ELDER_ELEMENTAL': elder_elemental, 'LICH': lich, 'CURSED_ALPHA': cursed_alpha, 'PHANTOM_KNIGHT': phantom_knight, 'ABYSS_LORD': abyss_lord, 'BS001': goblin_king, 'BS002': ogre_lord, 'BS003': fire_dragon, 'BS004': shadow_demon, 'BS005': ancient_titan}


def one(name): s = PLACES[name](); return s.lit(), s.alive


def write(only=()):
    """The rooms as back_<boss>.png, and Room.txt with every light that burns in them: boss, picture, x, y from the top left of the room."""
    folder = os.path.join(kit.OUT, 'Boss'); names = list(only or PLACES); path = os.path.join(folder, 'Room.txt'); lines = [q for q in open(path).read().splitlines() if q.split()[0] not in names] if os.path.exists(path) else []
    with Pool(8) as pool: done = pool.map(one, names, 1)
    for name, (im, alive) in zip(names, done): im.save(os.path.join(folder, f'back_{name}.png'), optimize=True); lines += [f'{name} {what} {round(x)} {round(y)}' for what, x, y in alive]
    open(path, 'w', newline='\n').write('\n'.join(sorted(lines)) + '\n')


if __name__ == '__main__': write(sys.argv[1:])
