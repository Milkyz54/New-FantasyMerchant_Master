"""The large pictures of Pawprint Harbor: the three rooms of the dream, the lake in the fog, what lies behind the naps and the
told scenes, and the small map.
    python3 paw_rooms.py                 writes all of them
    python3 paw_rooms.py look OUT.png    all of them on one sheet, nothing is written"""
import math, multiprocessing, os, random, sys
from PIL import Image, ImageDraw
import kit
from kit import b, begin, l, mix, o, poly
from clay import noise
from tudor import tone
import paw_cats as cats, paw_papers as papers, paw_town as t
from paw_things import BRASS, pad
from paw_town import BOARD, CARD, GLOW, INK, IRON, LEAFY, ROOF, ROPE, STONE, WALL, WOOD, boards, eye, fish, lantern, plaster, shape, solid

NIGHT = '2f2f5e 3b3a6e 4b4882 625a98 8676b0 b498c6 dcbcd6 f3dce0'.split(); SEA = '2a4468 34587c 42708f 5488a2 6ea2b4 92bfc8 c0dede'.split(); GOLD = 'c9a878 e8cc94 fbe6b4'.split()
DAWN = '5a4a86 7a5c98 a874a4 d490a4 f0b0a4 fbd0ac fff0c8 fffae4'.split(); GLOOM = '191528 241e38 332a4c 463a60 5e4e76 7c6890 a08cac'.split(); PLANK = '2a1c26 4e3036 74483e 966348 b27e58 cc9c70 e6c094'.split()
LILY = '3c3468 544a88 7266a8 9486c4 b8a8dc d8ccf0 f4ecfc'.split(); H_ = t.kit_hash


def fill(fn):
    """Every pixel of the picture from fn(x, y) -> (ramp, step)."""
    p = kit.im.load()
    for y in range(kit.im.height):
        for x in range(kit.im.width):
            q = fn(x, y)
            if q: p[x, y] = tone(*q)[:3] + (255,)


def sky(x, y, horizon, R=NIGHT, moon=None, stars=True):
    k = (horizon - y) / horizon; g = 5.6 * (1 - k) ** 1.7 + (noise(x / 60, y / 9, 3) - .5) * 1.6 * (1 - k)
    if moon: g += max(0, 1 - math.hypot(x - moon[0], y - moon[1]) / 150) * 1.4
    return (R, 7 if H_(y, x) > .5 else 5.5) if stars and k > .2 and H_(x, y, 9) > .9974 else (R, g)


def water(x, y, horizon, bottom, moon=None, R=SEA, fog=1.0):
    q = (y - horizon) / (bottom - horizon); wave = noise(x / (14 + 22 * q) + 3 * noise(x / 60, y / 40, 2), y / (2.2 + 4 * q), 4); k = 2.4 + (wave - .5) * (1 + 1.4 * q) + max(0, 1 - q * 3) ** 2 * 3 * fog
    if moon is not None:
        m = abs(x - moon) / (16 + q * 34)
        if m < 1 and wave > .60 + .24 * m: return GOLD, 2 - 1.6 * m
    return R, k


def planks(x, y, top, R=PLANK, high=11, wide=74, k=3.4):
    row = (y - top) // high; q = x + int(H_(row, 1) * 70); j = q % wide; e = (y - top) % high; v = k + (H_(row, q // wide, 2) - .5) * 1.0 + (noise(x / 14, y / 2.2, 5) - .5) * .9
    return R, v - 1.4 * (e == 0) + .45 * (e == 1) - 1.1 * (j == 0) - 1.2 * (j in (3, wide - 4) and e == high // 2)


WAFERS = [q.split() for q in ('2e2450 4a3c78 6c5a9c 8c7abc aa9ad4 c4b6e6 dcd2f4 f2eefc', '1e3258 345484 5078a8 709cc8 92bce2 b2d4f0 d2e8fa f0f8ff', '4c3444 7a5c60 a48680 c8ac9c e2ccb8 f2e2d0 fbf2e6 ffffff')]
def wafers(x, y, top, high=16, wide=72, k=4.0):
    """The boards of the bell walk: wafers of lilac, blue and cream, with the small squares of wafers pressed into them."""
    row = (y - top) // high; q = x + int(H_(row, 1) * 70); j = q % wide; e = (y - top) % high
    return WAFERS[(q // wide + row * 2) % 3], k + (noise(x / 12, y / 5, 5) - .5) * .5 - 2.6 * (e == 0 or j == 0) + .8 * (e == 1 or j == 1) - .9 * (e == high - 1) - .55 * ((j % 8 == 0 or e == high // 2) and 2 < j < wide - 2 and 2 < e < high - 2)


def icing(x0, x1, y):
    """What has run over the edge of them; y(x) is the edge."""
    for x in range(x0, x1): j = round(y(x)); t = 5 + round(2.6 * abs(math.sin(x * .16))); b(x, j - 3, 1, t + 3, 'fffaf4'); b(x, j - 4, 1, 1, '6a4450'); b(x, j + t - 1, 1, 1, 'dcc4c0'); b(x, j + t, 1, 1, '8a6470')


def moon(x, y, r, who='purl', n=2):
    for i in range(7): q = Image.new('RGBA', kit.im.size); ImageDraw.Draw(q).ellipse((x - r - 16 + i * 3, y - r - 16 + i * 3, x + r + 16 - i * 3, y + r + 16 - i * 3), fill=(255, 236, 180, 14)); kit.im.alpha_composite(q)
    kit.d = ImageDraw.Draw(kit.im); solid(shape(lambda m: m.ellipse((x - r, y - r, x + r, y + r), fill=255)), ['c89a5c', 'dcb470', 'eccc88', 'f8dea0', 'ffecb8', 'fff6d8'], 10, plaster(6), base=3.5)
    if who: papers.cat(who, 'sleep', x, y + r * .6, r / 26)


def haze(bands, col=(226, 214, 236)):
    """Soft long banks of fog."""
    q = Image.new('RGBA', kit.im.size); p = q.load(); W, H = q.size
    for y in range(H):
        for x in range(W):
            a = 0
            for cy, half, much, s in bands: u = abs(y - cy - 6 * noise(x / 70, s, s)) / half; a += max(0, 1 - u) * much * (.55 + .9 * noise(x / 46, y / 12, s + 5))
            if a > .02: p[x, y] = col + (min(230, int(a * 9) * 255 // 9),)
    kit.im.alpha_composite(q); kit.d = ImageDraw.Draw(kit.im)


def stand(name, x, g, size=1.0):
    """A painted thing or house with its foot here."""
    q = kit.parts.get(name) or kit.parts[name + '-0']; im = q[0].convert('RGBA')
    if size != 1: im = im.resize((round(im.width * size), round(im.height * size)), Image.NEAREST if size > 1 else Image.BOX)
    paste(im, round(x - q[1] * size), round(g - q[2] * size))


def paste(im, x, y):
    q = Image.new('RGBA', kit.im.size); q.paste(im, (x, y)); kit.im.alpha_composite(q); kit.d = ImageDraw.Draw(kit.im)


def shade(fn):
    """Darkens or warms the finished picture: fn(x, y) -> (r, g, b) factors."""
    p = kit.im.load()
    for y in range(kit.im.height):
        for x in range(kit.im.width): c, k = p[x, y], fn(x, y); p[x, y] = tuple(max(0, min(255, round(c[i] * k[i]))) for i in range(3)) + (255,)


def pool(lights, dim=(.62, .60, .82), warm=(1.10, 1.0, .82)):
    def f(x, y): k = min(1, sum(max(0, 1 - math.hypot((x - a) / r, (y - e) / (r * .8))) ** 1.2 for a, e, r in lights)); k = round(k * 7) / 7; return tuple(d + (w - d) * k for d, w in zip(dim, warm))
    shade(f)


# ---- the dream: 384 x 216, sixteen units by nine; the walls are where PawRooms.cs has them -----------------------------------------------------------
def pier():
    """The first room: no fog, and everything as large as it is for a kitten. On the other side somebody has left the lights on."""
    begin(384, 216); hz = 70; r = random.Random(5); fill(lambda x, y: sky(x, y, hz) if y < hz else water(x, y, hz, 108, None, SEA, .5) if y < 104 else planks(x, y, 104, PLANK, 18, 120, 3.6))
    for i in range(46): x = r.randint(0, 383); h = 3 + r.randint(0, 6) + (4 if 90 < x < 250 else 0); b(x, hz - h, r.randint(4, 9), h, NIGHT[1]); r.random() > .35 and b(x + 1, hz - h + 2, 1, 1, 'ffe08a')
    [b(r.randint(0, 383), hz + r.randint(2, 20), 2, 1, 'e8c880') for _ in range(40)]; b(0, 102, 384, 3, WOOD[1])
    for x in (18, 96, 168): solid(shape(lambda m: m.rounded_rectangle((x, 26, x + 22, 118), 6, fill=255)), WOOD, 8, boards(26, x)); b(x + 2, 62, 18, 7, ROPE[2]); b(x + 2, 62, 18, 2, ROPE[5])
    solid(shape(lambda m: m.rounded_rectangle((342, 2, 364, 134), 6, fill=255)), WOOD, 8, boards(30, 3)); solid(shape(lambda m: m.rounded_rectangle((286, 0, 368, 12), 4, fill=255)), WOOD, 4); l([(316, 12), (316, 22)], INK, 3)
    solid(shape(lambda m: m.polygon([(305, 20), (327, 20), (334, 46), (342, 56), (290, 56), (298, 46)], fill=255)), BRASS, 11, base=3); o(316, 60, 6, 5, BRASS[1]); b(309, 24, 3, 20, BRASS[5]); solid(shape(lambda m: m.ellipse((30, 150, 84, 212), fill=255)), ROOF['rose'], 14, lambda x, y: -1 if (x + y // 2) % 9 == 0 else 0); shade(lambda x, y: (.92, .90, 1.02)); return kit.im


def stairroom():
    begin(384, 216); fill(lambda x, y: (LILY, 2.6 + y / 90 + (noise(x / 50, y / 16, 3) - .5) * 2.2) if not H_(x, y, 9) > .9985 else (NIGHT, 7)); r = random.Random(2)
    for x, y, w in ((40, 200, 90), (120, 208, 80), (200, 212, 100), (290, 206, 90), (360, 200, 80), (30, 60, 46), (352, 64, 46), (30, 130, 50), (356, 132, 52)): solid(shape(lambda m: [m.ellipse((x + a * w * .3 - w * .28, y - w * .12 - abs(a) * -4, x + a * w * .3 + w * .28, y + w * .2), fill=255) for a in (-1, 0, 1)]), LILY, 9, base=5.2, side=.7)
    for i in range(8): x, y = 192 + (-3.85 + i * 1.1) * 24, 108 - (-1.9 + i * .55) * 24; b(x - 1, y, 3, 216 - y, mix(LILY[5], LILY[3], .5)); b(x - 1, y, 1, 216 - y, LILY[6])
    moon(192, 26, 18, 'small'); shade(lambda x, y: (1, .97, 1.02)); return kit.im


def bellroom():
    """The third room: the ninth bell still hangs, the gate is open and the harbor empty."""
    begin(384, 216); hz = 74; mx = 300; fill(lambda x, y: sky(x, y, hz, DAWN if False else NIGHT, (mx, 34)) if y < hz else water(x, y, hz, 112, mx) if y < 110 else planks(x, y, 110, PLANK, 13, 90, 3.6)); moon(mx, 34, 17, None); b(0, 108, 384, 3, WOOD[1])
    for x in (206, 296): solid(shape(lambda m: m.rounded_rectangle((x, 22, x + 13, 128), 4, fill=255)), WOOD, 5, boards(20, x))
    solid(shape(lambda m: m.rounded_rectangle((192, 12, 324, 26), 5, fill=255)), WOOD, 5); [poly([(x - 9, 14), (x + s * 3, -4), (x + 9, 14)], WOOD[4]) for x, s in ((212, -1), (303, 1))]; l([(257, 26), (257, 36)], INK, 3); solid(shape(lambda m: m.polygon([(247, 34), (267, 34), (274, 60), (282, 70), (232, 70), (240, 60)], fill=255)), BRASS, 11, base=3); o(257, 73, 6, 4.6, BRASS[1]); b(250, 38, 3, 20, BRASS[5])
    for x0, s in ((219, 1), (296, -1)): poly([(x0, 78), (x0 + s * 24, 88), (x0 + s * 24, 138), (x0, 124)], WOOD[2]); [l([(x0 + s * i, 80 + i * .42), (x0 + s * i, 123 + i * .58)], WOOD[4]) for i in range(3, 24, 6)]
    solid(shape(lambda m: m.rectangle((232, 121, 268, 142), fill=255)), WOOD, 3, boards(7, 2)); b(231, 119, 38, 4, WOOD[6]); pad(250, 134, 1.4, WOOD[1]); [stand('pp_hydra%d' % (i % 3), x, 128) for i, x in enumerate((20, 60, 356))]; shade(lambda x, y: (.94, .92, 1.03)); return kit.im


# ---- 640 x 360 ----------------------------------------------------------------------------------------------------------------------------------------
def crossing():
    begin(640, 360); hz = 150; fill(lambda x, y: sky(x, y, hz, moon=(486, 60)) if y < hz else water(x, y, hz, 360, 486)); moon(486, 60, 24, None); r = random.Random(7)
    for i in range(16): x = 236 + i * 11 + r.randint(-3, 3); h = r.randint(5, 14); b(x, hz - h, 9, h + 1, NIGHT[3]); poly([(x, hz - h), (x + 1, hz - h - 4), (x + 4, hz - h)], NIGHT[3]); poly([(x + 5, hz - h), (x + 8, hz - h - 4), (x + 9, hz - h)], NIGHT[3]); i % 2 and b(x + 3, hz - h + 3, 2, 2, 'ffd070')
    haze([(140, 26, .75, 1), (196, 22, .42, 2), (250, 30, .26, 3), (330, 40, .20, 4)]); return kit.im


def nap_kitchen():
    begin(640, 360); W2 = WALL['peach']; fill(lambda x, y: planks(x, y, 268, PLANK, 22, 150, 3.3) if y >= 268 else (GLOOM, 2.4 + (noise(x / 40, y / 24, 2) - .5) * 1.4 + max(0, 1 - math.hypot(x - 190, y - 230) / 260) * 3)); b(0, 264, 640, 5, GLOOM[0])
    for x, w, h, R in ((-30, 170, 200, IRON), (430, 240, 236, ROOF['blue'])): solid(shape(lambda m: (m.rounded_rectangle((x, 268 - h, x + w, 268), 40, fill=255))), R, 34, plaster(5), base=2.4); solid(shape(lambda m: m.rounded_rectangle((x - 12, 268 - h - 6, x + w + 12, 268 - h + 14), 7, fill=255)), R, 7, base=2.8)
    solid(shape(lambda m: m.rounded_rectangle((250, 100, 400, 268), 26, fill=255)), ROOF['rose'], 30, plaster(3), base=2.2); [kit.d.arc((280 + i, 40 + i, 370 - i, 150 - i), 180, 360, fill='#' + ROOF['rose'][1 + i // 3]) for i in range(9)]
    for i in range(5): x = 60 + i * 120; b(x, 0, 4, 40 + i % 2 * 26, INK); solid(shape(lambda m: m.ellipse((x - 26, 34 + i % 2 * 26, x + 30, 78 + i % 2 * 26), fill=255)), (BRASS, IRON)[i % 2], 12, base=2.2)
    haze([(40, 40, .5, 2), (120, 40, .30, 4)], (240, 214, 200)); pool([(190, 250, 210), (470, 296, 160)], (.56, .50, .72)); return kit.im


def nap_boat(): begin(640, 360); hz = 150; fill(lambda x, y: sky(x, y, hz) if y < hz else water(x, y, hz, 360)); haze([(150, 24, .55, 1), (210, 20, .25, 3)]); return kit.im


def nap_net():
    begin(640, 360); fill(lambda x, y: (NIGHT, 1.0 + y / 130 + (noise(x / 70, y / 30, 3) - .5) * 1.5)); r = random.Random(3); at = lambda i, j: (i * 40 + (j % 2) * 20 - 20 + 5 * math.sin(j * .8 + i), j * 24 - 10 + 5 * math.sin(i * .7))
    for j in range(17):
        for i in range(18):
            x, y = at(i, j)
            for a, e in (at(i + (j % 2), j + 1), at(i - 1 + (j % 2), j + 1)): l([(x, y), (a, e)], ROPE[2], 2); l([(x, y - 1), (a, e - 1)], ROPE[4])
            o(x, y, 2.4, 2.4, ROPE[1]); o(x - .4, y - .6, 1.6, 1.6, ROPE[5]); r.random() > .72 and stars(x + 1, y + 24, r.choice((3, 4, 6)))
    return kit.im


def stars(x, y, n): [b(x - (n - i) // 3, y - i, (n - i) // 3 * 2 + 1, i * 2 + 1, 'fff0b8') for i in range(n)]; [b(x - i, y - (n - i) // 3, i * 2 + 1, (n - i) // 3 * 2 + 1, 'fff0b8') for i in range(n)]; b(x - 1, y - 1, 2, 2, 'ffffff')


def nap_posts():
    begin(640, 360); hz = 190; fill(lambda x, y: sky(x, y, hz, moon=(120, 70)) if y < hz else water(x, y, hz, 290, 120) if y < 286 else wafers(x, y, 286)); moon(120, 70, 34, 'biscuit'); icing(0, 640, lambda x: 285); haze([(190, 26, .5, 2)]); return kit.im


def nap_halves():
    begin(640, 360); fill(lambda x, y: (DAWN, 2.0 + y / 110 + (noise(x / 60, y / 20, 3) - .5) * 1.6) if x < 320 else (NIGHT, 1.4 + y / 120 + (noise(x / 60, y / 20, 5) - .5) * 1.6))
    for i in range(26): r = random.Random(i); x = r.randint(8, 630); y = r.randint(8, 350); b(x, y, 2, 2, 'fff2c0')
    b(319, 0, 2, 360, 'f7ecd4'); return kit.im


def nap_table():
    """From below the table: its edge, its legs and the light that does not reach here."""
    begin(640, 360); fill(lambda x, y: planks(x, y, 250, PLANK, 24, 160, 2.4) if y >= 250 else (GLOOM, 1.6 + (noise(x / 30, y / 20, 2) - .5) * .9 + max(0, 1 - abs(x - 330) / 260) * 1.6)); solid(shape(lambda m: m.rectangle((0, 0, 639, 74), fill=255)), WOOD, 8, boards(18, 2), base=2.4); b(0, 72, 640, 6, WOOD[0])
    for x in (36, 560): solid(shape(lambda m: m.rounded_rectangle((x, 60, x + 44, 330), 10, fill=255)), WOOD, 14, boards(60, x), base=2.6)
    pool([(330, 230, 190)], (.50, .46, .70)); return kit.im


def scene_pier():
    begin(640, 360); hz = 128; edge = lambda x: 222 - x * .035                   # far out somebody has lit lamps
    def f(x, y):
        if y < hz: return sky(x, y, hz, moon=(520, 46))
        if y < edge(x): return water(x, y, hz, 230, 520)
        far = (y - edge(x)) / 140; row = int((far * 9) ** 1.0); e = (far * 9) % 1; j = (x + int(H_(row, 1) * 90)) % 110; return PLANK, 3.1 + (H_(row, 4) - .5) * .9 + (noise(x / 16, y / 2.4, 5) - .5) * .9 - 1.4 * (e < .07) - (1.1 if j == 0 else 0)
    fill(f); moon(520, 46, 22, None); faraway(96, 330, hz, 21, near=1.15); [l([(0, edge(0) + i), (639, edge(639) + i)], WOOD[c]) for i, c in ((0, 6), (1, 5), (2, 1))]
    for x in (40, 250, 470): solid(shape(lambda m: m.rounded_rectangle((x, 160 - x * .03, x + 16, 236 - x * .03), 4, fill=255)), WOOD, 5, boards(20, x)); b(x, 180 - x * .03, 17, 5, ROPE[3])
    haze([(130, 30, .7, 1), (200, 30, .34, 3), (340, 40, .28, 6)]); shade(lambda x, y: (.86, .86, 1.0)); return kit.im


def faraway(x0, x1, hz, seed=7, R=NIGHT, near=1.0):
    """The harbor from far off: roofs with ears, some windows, and what the water gives back of them."""
    r = random.Random(seed); x = x0
    while x < x1:
        w = r.randint(7, 12) * near; h = (r.randint(5, 13) + 9 * max(0, 1 - abs(x - (x0 + x1) / 2) / (x1 - x0) * 2.4)) * near; b(x, hz - h, w - 1, h + 1, R[3]); [poly([(x + a, hz - h), (x + a + 1.5 * near, hz - h - 4 * near), (x + a + 3 * near, hz - h)], R[3]) for a in (0, w - 1 - 3 * near)]
        for q in range(int(h // 6)):
            if r.random() > .4: a = x + 2 + r.randint(0, max(0, int(w) - 6)); b(a, hz - h + 3 + q * 5, 2, 2, 'ffd070'); l([(a, hz + 3 + q * 2), (a + 1, hz + 5 + q * 3)], 'd8a860')
        x += w - (0 if r.random() > .3 else -3)


def scene_bells():
    """Wider than the screen: whoever listens goes along the bells."""
    W2 = 1120; begin(W2, 360); hz = 176; mx = 560; deck = lambda x: 268 - (x - 120) * .02
    fill(lambda x, y: sky(x, y, hz, moon=(mx, 74)) if y < hz else water(x, y, hz, 270, mx) if y < deck(x) else wafers(x, y + int((x - 120) * .02), 268)); moon(mx, 74, 36, 'purl'); faraway(70, 330, hz, 11, near=1.3); faraway(800, 1050, hz, 5, near=1.3)
    for x, k in ((300, .5), (705, .6), (1010, .45)): stand('pt_ship', x, 208 + k * 20, k)
    haze([(178, 22, .5, 2)]); icing(0, W2, deck); from paw_sweets import cane, ball, LEMON, BERRY
    for x in range(20, W2, 105): cane(x - 41, 246 - x * .02, x - 41, 288 - x * .02, 8, BERRY); ball(x - 41, 242 - x * .02, 7, LEMON)
    [l([(x - 41, 252 - x * .02), (x + 8, 260 - x * .02), (x + 64, 250 - x * .02)], ROPE[c], w) for x in range(20, W2, 105) for c, w in ((1, 4), (4, 2))]
    shade(lambda x, y: (.90, .90, 1.02)); return kit.im


def scene_dark():
    """The room above the harbor: a round window with the moon in it, nets, and lamps that burn low."""
    begin(640, 360); fill(lambda x, y: (GLOOM, 1.2 + (noise(x / 50, y / 22, 2) - .5) * 1.0 + max(0, 1 - math.hypot((x - 320) / 1.3, y - 250) / 200) * 2.6)); [solid(shape(lambda m: m.rectangle((x, 0, x + 14, 359), fill=255)), GLOOM, 5, boards(50, x), base=2.0) for x in (20, 200, 430, 606)]
    solid(shape(lambda m: m.rectangle((0, 40, 640, 54), fill=255)), GLOOM, 5, boards(90, 3, True), base=2.2); solid(shape(lambda m: m.ellipse((252, 58, 388, 194), fill=255)), WOOD, 9, base=2.2); inside = shape(lambda m: m.ellipse((262, 68, 378, 184), fill=255)); q = kit.im.copy()
    fill(lambda x, y: sky(x, y, 186, moon=(344, 104)) if 250 < x < 390 and 56 < y < 196 else None); moon(346, 104, 15, None); faraway(262, 380, 184, 3); kit.im = Image.composite(kit.im, q, inside); kit.d = ImageDraw.Draw(kit.im); b(318, 66, 5, 120, WOOD[2]); b(260, 124, 120, 5, WOOD[2]); b(318, 66, 1, 120, WOOD[4]); b(260, 124, 120, 1, WOOD[4])
    for x0, x1, deep in ((34, 200, 50), (444, 606, 58)):
        at = lambda i, j: (x0 + (x1 - x0) * i / 9, 54 + j * 11 + deep * math.sin(math.pi * i / 9) * (.3 + j * .12))
        [l([at(i, j), at(i + 1, j + 1)], GLOOM[5]) for i in range(9) for j in range(4)]; [l([at(i + 1, j), at(i, j + 1)], GLOOM[5]) for i in range(9) for j in range(4)]; [o(*at(i, 4), 3, 3, ROOF['rose'][3 + i % 2]) for i in range(1, 9, 2)]
    for x, y in ((100, 118), (526, 130)): l([(x, 54), (x, y - 18)], INK, 2); solid(shape(lambda m: m.rounded_rectangle((x - 11, y - 16, x + 11, y + 14), 6, fill=255)), IRON, 4); b(x - 7, y - 11, 14, 20, 'f0a040'); b(x - 5, y - 8, 10, 15, 'ffd878'); b(x - 2, y - 4, 4, 8, 'fff6cc')
    b(0, 300, 640, 4, GLOOM[0]); fillbelow(304)
    for x, w, h in ((40, 62, 44), (92, 50, 30), (540, 70, 50), (500, 46, 28)): solid(shape(lambda m: m.rectangle((x - w / 2, 316 - h, x + w / 2, 316), fill=255)), WOOD, 5, boards(9, x, True), base=1.8); b(x - w / 2, 316 - h, w, 2, WOOD[4])
    stand('pp_ball', 584, 268, 1.0); stand('pp_ball', 74, 288, .8)
    pool([(100, 118, 120), (526, 130, 120), (320, 126, 130), (320, 280, 220)], (.62, .60, .84), (1.12, 1.04, .94)); return kit.im


def scene_sight():
    """What one sees when the fog opens: the moon of the harbor from the water, with its two horns, its sweet houses and the pot that never runs dry."""
    from paw_town import LEAFY, STONE
    W2, H2, hz, low = 640, 480, 268, 344; begin(W2, H2); R_ = random.Random(3); fill(lambda x, y: sky(x, y, hz, moon=(118, 92)) if y < hz else water(x, y, hz, H2, 118))
    for i in range(9): q = Image.new('RGBA', kit.im.size); ImageDraw.Draw(q).ellipse((118 - 74 + i * 4, 92 - 74 + i * 4, 118 + 74 - i * 4, 92 + 74 - i * 4), fill=(255, 236, 180, 11)); kit.im.alpha_composite(q)
    kit.d = ImageDraw.Draw(kit.im); solid(shape(lambda m: (m.ellipse((72, 46, 164, 138), fill=255), m.ellipse((94, 32, 178, 116), fill=0))), ['c89a5c', 'dcb470', 'eccc88', 'f8dea0', 'ffecb8', 'fff6d8'], 10, plaster(6), base=3.6); papers.cat('purl', 'sleep', 112, 122, 1.15)
    star = [(470, 92), (462, 50), (490, 70), (522, 70), (550, 48), (544, 92), (530, 120), (506, 130), (482, 118)]; [l([star[i], star[(i + 1) % 9]], NIGHT[3]) for i in range(9)]; [stars(x, y, 4) for x, y in star]; [stars(x, y, 3) for x, y in ((494, 94), (520, 94))]
    hill = lambda pts, ramp, base=2.6: solid(shape(lambda m: m.polygon(pts, fill=255)), ramp, 12, plaster(9), base=base)
    def curve(x0, x1, top, low_, bump=6, s=1): return [(x0, low_)] + [(x0 + (x1 - x0) * i / 24, low_ - (low_ - top) * math.sin(math.pi * i / 24) ** .42 - bump * noise(i * .8, s, s)) for i in range(25)] + [(x1, low_)]
    def wall(x0, x1, y, h): solid(shape(lambda m: m.rectangle((x0, y, x1, y + h), fill=255)), STONE, 4, lambda x, y_: -1.1 if (y_ - y) % 7 == 0 or (x + (y_ // 7) * 6) % 13 == 0 else (H_(x // 13, y_ // 7) - .5) * .9, base=3.0); b(x0, y - 2, x1 - x0, 3, STONE[5])
    hill(curve(120, 520, 214, low, 10, 2), LEAFY); wall(196, 452, 222, 26); hill(curve(84, 560, 262, low, 8, 4), LEAFY, 2.9); wall(120, 536, 284, 24); hill(curve(40, 600, 326, low + 6, 5, 6), LEAFY, 3.1); wall(66, 578, 332, 20)
    for n, x, g, k in (('pt_pine0', 206, 222, .5), ('pt_tree1', 236, 224, .56), ('pt_tree3', 430, 224, .52), ('pt_pine1', 452, 226, .5), ('pt_teapot', 312, 224, .66), ('pt_willow', 262, 226, .5),
        ('ph_light', 500, 284, .58), ('pt_tree0', 538, 288, .6), ('ph_condo', 156, 284, .5), ('ph_tally', 218, 284, .54), ('ph_loaf', 282, 284, .5), ('ph_loft', 346, 284, .5), ('ph_face0', 446, 284, .5), ('pt_tree2', 118, 288, .56),
        ('ph_exchange', 118, 332, .56), ('ph_cap0', 186, 332, .62), ('ph_cap4', 244, 332, .60), ('ph_cap1', 304, 332, .62), ('ph_cap3', 362, 332, .60), ('ph_cap5', 442, 332, .62), ('ph_cap2', 500, 332, .62), ('ph_kitchen', 560, 334, .52), ('pt_tree4', 72, 336, .6)): stand(n, x, g, k)
    fx = 312 + round(131 * .66); p = kit.im.load()                             # what the pot pours runs down over all three terraces into the bay
    for y in range(121, low + 10):
        t_ = (y - 121) / 230; w = 4.4 + 4.6 * t_
        for x in range(int(fx - w), int(fx + w) + 1): e = abs(x - fx) / w; k = noise(x / 2.2, (y - 9 * noise(x / 3, 1, 2)) / 13, 8); p[x, y] = tone(['4a7ab0', '6a9cc8', '8cbedc', 'b4dcec', 'dcf2f6', 'ffffff'], 1.4 + 3.4 * k - 1.0 * (e > .8) + 1.6 * (y in (222, 223, 248, 249, 308, 309) or y > low + 4))[:3] + (255,)
    kit.d = ImageDraw.Draw(kit.im); [o(fx + a, low + 9, 5, 3, 'e8f6f8') for a in (-9, -2, 6, 11)]
    for i in range(17): x = 78 + i * 31; g = 334 + 7 * math.sin(math.pi * ((i % 4) / 4)); abs(x - fx) > 14 and (o(x, g, 3, 2.4, 'c8602c'), o(x, g - .5, 2, 1.6, 'ffce6c'))
    kit.im.paste(kit.im.copy()); src = kit.im.copy().load(); p = kit.im.load()      # the bay gives it all back
    for y in range(low + 8, H2):
        d_ = y - low - 8; up = low + 4 - int(d_ * 1.15); k = .58 * max(0, 1 - d_ / 132)
        for x in range(W2):
            if up <= 40 or k <= 0: continue
            sx = x + round(2.4 * math.sin(y * .9 + 3 * noise(x / 40, y / 5, 3)) * (.4 + d_ / 40)); c = src[max(0, min(W2 - 1, sx)), up]; q = p[x, y]; m = k * (.62 + .7 * noise(x / 26, y / 2.4, 4)); m = round(min(1, m) * 9) / 9; p[x, y] = tuple(int(q[i] + (c[i] * (.80, .84, 1.0)[i] - q[i]) * m) for i in range(3)) + (255,)
    kit.d = ImageDraw.Draw(kit.im)
    for s, x0, tip in ((1, 0, 150), (-1, 639, 128)): hill([(x0, 480), (x0, 352), (x0 + s * 50, 356), (x0 + s * 104, 378), (x0 + s * tip, 404), (x0 + s * (tip - 20), 418), (x0 + s * 70, 440), (x0 + s * 30, 480)], LEAFY, 2.5); l([(x0 + s * 104, 380), (x0 + s * tip, 405), (x0 + s * (tip - 20), 419), (x0 + s * 70, 441), (x0 + s * 30, 480)], 'c8a878', 4)
    for n, x, g, k in (('pt_tree1', 26, 392, .95), ('pt_statue1', 78, 398, .8), ('pt_lolly1', 112, 402, .8), ('pt_bush0', 40, 432, .9), ('pt_tree4', 612, 390, .95), ('pt_statue3', 556, 398, .8), ('pt_cane', 526, 404, .8), ('pt_bush1', 606, 430, .9), ('ph_boat1', 216, 392, .56), ('pt_ship', 446, 386, .5), ('pt_float', 180, 432, .9), ('pt_float', 470, 440, .9), ('pt_float', 286, 408, .7)): stand(n, x, g, k)
    haze([(low + 6, 14, .22, 3)]); pool([(x, 320, 62) for x in range(90, 600, 62)] + [(312, 170, 120), (160, 270, 60), (250, 270, 60), (346, 270, 60), (446, 270, 60), (500, 250, 60), (118, 92, 110), (20, 380, 60), (612, 380, 60)], (.60, .60, .84), (1.10, 1.02, .90)); return kit.im


def fillbelow(top):
    p = kit.im.load()
    for y in range(top, kit.im.height):
        for x in range(kit.im.width): p[x, y] = tone(*planks(x, y, top, GLOOM, 16, 110, 2.6 + max(0, 1 - abs(x - 320) / 260) * 1.6))[:3] + (255,)


def scene_dawn():
    begin(640, 360); hz = 168; fill(lambda x, y: sky(x, y, hz, DAWN, stars=False) if y < hz else water(x, y, hz, 270, 320, ['4a5c86', '6276a0', '8290b4', 'a8aac4', 'd0c0cc', 'f0d4cc', 'fff0dc']) if y < 240 else planks(x, y, 240, PLANK, 15, 96, 3.7)); b(0, 238, 640, 3, WOOD[1])
    for n, x, k in (('ph_face1', 20, .7), ('ph_box', 640, .7), ('ph_loft', 190, .72), ('ph_tally', 302, .74), ('ph_light', 582, .72), ('pt_teapot', 438, .72), ('ph_cap1', 112, .82), ('ph_cap0', 226, .7), ('ph_cap5', 378, .7), ('ph_cap2', 538, .78), ('ph_boat0', 56, .72), ('ph_cap3', 626, .72)): stand(n, x, 244, k)
    haze([(236, 26, .34, 3)], (255, 226, 206)); return kit.im


def chart():
    """The small map: the whole moon from high up, with every house on it, and sea on both sides of it."""
    from longblue_maps import WIDE, HIGH
    import re, paw_view, paw_things as things; from story import small; whole = paw_view.view(people=False).convert('RGB'); K = HIGH / whole.height; w = round(whole.width * K); x0 = (WIDE - w) // 2; X0, Y0 = paw_view.isle.numbers(re.search(r'Painted = new\(([^)]*)\)', things.CODE).group(1))[:2]; TOP = Y0 + whole.height / 24
    kit.im = Image.new('RGBA', (WIDE, HIGH), whole.getpixel((4, 4)) + (255,)); kit.im.paste(whole.resize((w, HIGH), Image.BOX), (x0, 0)); p = kit.im.load()
    for y in range(HIGH):
        for x in range(WIDE): c = p[x, y] if x0 <= x < x0 + w else (18, 72, 122); m = sum(c[:3]) / 3; k = .06 * math.sin(y * .7 + 2 * math.sin(x * .13)) if x < x0 + 6 or x > x0 + w - 7 else 0; p[x, y] = tuple(int(max(0, min(255, (q - 128) * 1.14 + 134 + (q - m) * .3 + 60 * k))) for q in c[:3]) + (255,)
    at = [(float(y), float(x), a) for a, x, y in re.findall(r'new\("(ph_\w+|pt_teapot)", ' + things.num + ', ' + things.num, things.CODE)]
    for y, x, a in sorted(at, reverse=True): q = kit.parts.get(a) or kit.parts[a + '-0']; im = small(q[0].convert('RGBA'), K * 1.3); kit.im.alpha_composite(im, (max(0, round(x0 + (x - X0) * 24 * K - im.width / 2)), max(0, round((TOP - y) * 24 * K - im.height + 1))))
    # a rose of the winds, the needle of which is a tail
    kit.d = ImageDraw.Draw(kit.im); x, y = 15, 86; [kit.d.polygon([(x + a * 9, y + e * 9), (x + e * 2.4, y - a * 2.4), (x - e * 2.4, y + a * 2.4)], fill='#' + c) for a, e, c in ((0, 1, 'c9a878'), (1, 0, 'c9a878'), (-1, 0, 'e8cc94'), (0, -1, 'f27c8c'))]; kit.d.ellipse((x - 2, y - 2, x + 2, y + 2), fill='#fbe6b4')
    for x, y in ((148, 14), (152, 90)): [kit.d.ellipse((x + a - r, y + e - r, x + a + r, y + e + r), fill='#2c5c94') for a, e, r in ((0, 1, 2), (-3, -1, 1), (0, -3, 1), (3, -1, 1))]
    [kit.d.rectangle((i, i, WIDE - 1 - i, HIGH - 1 - i), outline='#' + c) for i, c in enumerate(('22233b', 'd9c49a', '6a5a96'))]; return kit.im


ALL = dict(Paw_Room1=pier, Paw_Room2=stairroom, Paw_Room3=bellroom, Paw_Crossing=crossing, Paw_Nap0=nap_kitchen, Paw_Nap1=nap_boat, Paw_Nap2=nap_net, Paw_Nap3=nap_posts, Paw_Nap4=nap_halves, Paw_Nap5=nap_table, Paw_Scene0=scene_pier, Paw_Scene1=scene_bells, Paw_Scene2=scene_dark, Paw_Scene3=scene_dawn, Paw_Scene4=scene_sight, Map_Paw=chart)
NEEDS = {'Paw_Room3', 'Paw_Scene1', 'Paw_Scene2', 'Paw_Scene3', 'Paw_Scene4'}                            # pictures with houses or things in them


def one(name):
    if name in NEEDS: import paw_cakes, paw_sweets, paw_garden, paw_things as things; paw_sweets.everything(); paw_garden.everything(); paw_cakes.everything(); things.small(); papers.things()
    im = ALL[name]().convert('RGB'); return name, im.size, im.tobytes()


if __name__ == '__main__':
    only = [n for n in sys.argv[1:] if n in ALL] or list(ALL); done = {}
    with multiprocessing.Pool(6) as pool_:
        for n, size, raw in pool_.imap_unordered(one, only, 1): done[n] = Image.frombytes('RGB', size, raw)
    if 'look' in sys.argv:
        out = Image.new('RGB', (1940, 370 * 6)); x = y = 0
        for n in only:
            if x + done[n].width > 1940: x = 0; y += 370
            out.paste(done[n], (x, y)); x += done[n].width + 6
        out.save(sys.argv[sys.argv.index('look') + 1])
    else:
        for n in only: done[n].quantize(256 if n == "Paw_Scene4" else 200, method=Image.MAXCOVERAGE, kmeans=1, dither=Image.NONE).convert('RGB').save(os.path.join(kit.OUT, n + '.png'), optimize=True); print(n, done[n].size)
