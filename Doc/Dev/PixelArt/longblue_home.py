"""What becomes of a fish that is kept instead of sold: furn_TIDE_01 to 10, as large as in life (Data/HouseFurnitureSizes.csv, 26 drawn pixels to a metre).
Noland builds them. The creatures themselves come out of deepfish.py, so a lamp is the same jelly one caught. deepfish.py packs them into LongBlueCatch.png;
run on its own this script only shows them, in home_look.png."""
import math, os, sys, tempfile
from PIL import Image
import deepfish, kit
from clay import noise
from joinery import BLACK, BLUE, BRASS, CREAM, DARK, GOLD, GREEN, LINEN, OAK, PINE, RED, ROSE, TEAL, VIOLET, ball, face, timber, tone, tube
from kit import b, keep, l, lamp, mix, o, poly
from pearl import branch, new, paint, pearl

DRIFT = ['4a4048', '6e6064', '94847e', 'baa898', 'd8c8b0', 'f2e6d0']                                  # wood that has been at sea


def tidy(im, least=6):
    """Without the bubbles and drops that float beside a creature: a piece of furniture has none."""
    px = im.load(); W, H = im.size; left = {(x, y) for x in range(W) for y in range(H) if px[x, y][3]}
    while left:
        lump, todo = set(), [left.pop()]
        while todo:
            x, y = todo.pop(); lump.add((x, y))
            for q in ((x + a, y + e) for a in (-1, 0, 1) for e in (-1, 0, 1)):
                if q in left: left.discard(q); todo.append(q)
        if len(lump) < least:
            for q in lump: px[q] = (0, 0, 0, 0)
    return im


def grown(name, k, flip=False, hue=None, a=0, least=6):
    """A creature at this size with nothing round it. It has to be drawn before the picture it goes into is begun."""
    im = deepfish.draw(name, k, 116, 84, 10, 10); im = tidy(im, least); im = im.crop(im.getbbox())
    if a: im = im.rotate(a, Image.NEAREST, expand=True); im = im.crop(im.getbbox())
    if hue: r, g, e, t = im.split(); s = dict(r=r, g=g, b=e); im = Image.merge('RGBA', (s[hue[0]], s[hue[1]], s[hue[2]], t))
    return im.transpose(Image.FLIP_LEFT_RIGHT) if flip else im


def lay(im, x, y): kit.im.alpha_composite(im, (round(x), round(y)))


def foot(m, g, r, ramp=BRASS): b(m - r, g - 3, r * 2 + 1, 3, ramp[1]); b(m - r, g - 3, r * 2, 1, ramp[4]); b(m - r + 1, g - 2, r, 1, ramp[2])


def JellyLamp():
    """It hangs from a crook like a lantern, and hums."""
    j = grown('jelly', .40, least=1); new(34, 50, 1); m = 9
    foot(m, 48, 6); tube(m - 1, 12, 3, 34, BRASS)
    for i in range(23): t = math.pi * (1 - i / 22); X, Y = m + .5 + 8 + 8 * math.cos(t), 12 - 8 * math.sin(t); b(X, Y, 2, 2, BRASS[3]); b(X, Y, 1, 1, BRASS[5])
    b(m + 15, 12, 2, 3, BRASS[2]); b(m + 3, 46, 1, 1, BRASS[5]); lay(j, m + 16.5 - j.width / 2, 14); lamp(m + 16, 24, 62, 'w'); keep('furn_TIDE_01', 17, 48)


def Carousel():
    """Three of them, asleep on their poles; it turns when nobody winds it."""
    k = [grown('seahorse', .27, flip, hue) for flip, hue in ((False, None), (True, 'gbr'), (False, 'brg'))]; new(38, 50, 2); m = 19
    o(m, 45, 17, 3.6, OAK[1]); b(2, 41, 35, 4, OAK[2]); o(m, 41, 17, 3.4, OAK[4]); o(m, 40.6, 15, 2.6, 'f6d9a0'); [pearl(m - 15 + i * 5, 45.6 + 1.6 * math.sin(math.pi * i / 6), 1.2) for i in range(7)]
    lay(k[2], m - k[2].width / 2, 19)
    for y in range(12, 41): b(m - 1, y, 3, 1, ('fff4dc', 'ec8a9c')[(y // 2) % 2]); b(m + 1, y, 1, 1, ('d8b89c', 'b85870')[(y // 2) % 2])
    for x, h, y in ((m - 10, k[0], 20), (m + 10, k[1], 22)): b(x, 13, 1, 28, GOLD[4]); b(x + 1, 13, 1, 28, GOLD[2]); lay(h, x - h.width / 2, y)
    def roof(x, y):
        u = (x - m) / (3 + (y - 3) * 1.55); return None if abs(u) > 1 else (.86 - u * .26 - (y - 3) * .012) if int((u + 1) * 4.5) % 2 else (.36 - u * .16)
    paint(roof, 0, 3, 37, 13, '7a2038 b03a50 e06a78 f6a8a4 fbe0c4 fffaf0')
    for i in range(7): X = m - 15 + i * 5; o(X, 13.5, 2.5, 2, ('fffaf0', 'e06a78')[i % 2]); b(X, 15, 1, 1, GOLD[4])
    b(m - 1, 1, 3, 3, GOLD[4]); b(m - 1, 1, 1, 1, GOLD[5]); lamp(m, 17, 30, 'l'); keep('furn_TIDE_02', m, 47)


def RayRug():
    """Seen from above, asleep, with a hem all round. The moons on its back still follow the real one, a day late."""
    r = grown('moonray', .80, least=16); new(r.width + 6, r.height + 6, 3); lay(r, 2, 2); W, H = kit.im.size
    for y, skin in ((20, 'b4c0c4'), (31, '94b0cc')): o(8.8, y, 4.4, 4.2, skin)                                                          # the eyes are shut
    px = kit.im.load(); hem = [(x, y) for x in range(1, W - 1) for y in range(1, H - 1) if px[x, y][3] and x < 48 and any(not px[x + a, y + e][3] for a, e in ((1, 0), (-1, 0), (0, 1), (0, -1)))]
    for x, y in hem: b(x, y, 1, 1, 'fff0c8' if (x + 2 * y) % 5 < 3 else 'c8a878')                                                       # sewn round, as a rug is
    for y in (20, 31): l([(5, y), (7, y + 2), (10, y + 2), (12, y)], '1c1a58'); [b(x, y + e, 1, 1, '1c1a58') for x, e in ((4, 2), (8, 4), (12, 2))]
    keep('furn_TIDE_03', 26, r.height + 1)


def NautilusClock():
    """Stopped at 20:59, or a minute behind for ever: from outside it looks the same."""
    n = grown('nautilus', .46); new(44, 60, 4); m = 22; w = n.width
    timber(m - 9, 53, 19, 5, DRIFT, .3, True); timber(m - 6, 30, 13, 24, DRIFT, .2, False); timber(m - 10, 28, 21, 4, DRIFT, 1, True); [b(m - 4 + i * 4, 35 + i * 5, 3, 1, DRIFT[1]) for i in range(3)]; pearl(m, 46, 1.8)
    for s in (-1, 1): branch(m + s * 6, 53, 5, math.pi / 2 - s * .5, ('eb8a7a', 'f2b25a')[s > 0], 2, 2.2)
    lay(n, m - w / 2, 29 - n.height + 1); lamp(m, 16, 26, 'l'); keep('furn_TIDE_04', m, 57)


def DancersTank():
    """The betta dances for whoever claps. A lantern shrimp holds the light, and minds it."""
    f, s = grown('betta', .40), grown('shrimp', .17); new(56, 56, 5); W, x0, y0, h = 50, 3, 8, 30
    timber(x0 - 1, 41, W + 2, 4, OAK, 1, True); timber(x0 + 1, 45, W - 2, 5, OAK, .1, True); [timber(x, 49, 4, 6, OAK, .3, False) for x in (x0 + 2, x0 + W - 6)]; [b(x0 + 12 + i * 12, 47, 3, 1, BRASS[4]) for i in range(3)]
    paint(lambda x, y: .80 - (y - y0) / h * .52 - (x - x0) / W * .14 + (.12 if (x + y * .7) % 19 < 3 and y < y0 + 20 else 0), x0, y0, x0 + W - 1, y0 + h + 2, '123c5a 1f6484 2f8aa4 58b4c0 94d8d8 d4f4ee')
    for i in range(W - 2): t = noise(i * .4, 3, 5); e = 3 + round(t * 4); b(x0 + 1 + i, y0 + h + 3 - e, 1, e, ('d8b888', 'f0d8a8', 'b8946c', 'f8b8a8')[int(noise(i * 1.3, 8, 2) * 4) % 4])
    for x, hi, c in ((x0 + 6, 17, '4a9c6c'), (x0 + 9, 12, '6ab060'), (x0 + W - 9, 14, '2a7674')): [b(x + math.sin(j * .5 + x) * 1.4, y0 + h - 2 - j, 2, 1, mix(c, 'e4f8c0', j / hi * .45)) for j in range(hi)]
    lay(f, x0 + W / 2 - f.width / 2 - 1, y0 + 5); lay(s, x0 + W - s.width - 2, y0 + 1); [(o(x, y, r, r, 'c8f0f0'), b(x - 1, y - 1, 1, 1, 'ffffff')) for x, y, r in ((x0 + 13, y0 + 5, 1.4), (x0 + 15, y0 + 10, 1), (x0 + 36, y0 + 20, 1.2))]
    b(x0, y0, 1, h + 3, 'eafcf8'); b(x0 + W - 1, y0, 1, h + 3, '5a98a8'); [b(x0 + 4 + i, y0 + 14 - i, 1, 4, 'd4f4ee') for i in range(3)]; timber(x0 - 1, 4, W + 2, 5, OAK, 1, True)
    lamp(x0 + W - 8, y0 + 8, 40, 'l'); lamp(x0 + 16, y0 + 16, 34, 'w'); keep('furn_TIDE_05', 28, 54)


def AnglerLamp():
    """For whoever reads in bed. It turns itself out when the chapter ends."""
    a = grown('angler', .30); new(34, 36, 6); m = 17
    for y, w, c in ((29, 24, RED), (25, 21, TEAL)): b(m - w / 2, y, w, 4, c[2]); b(m - w / 2, y, w, 1, c[4]); b(m + w / 2 - 6, y + 1, 5, 2, 'f4e6c8'); b(m - w / 2 + 3, y + 1, 2, 2, GOLD[4])
    lay(a, m - a.width / 2, 26 - a.height); lamp(m - 8, 26 - a.height + 5, 52, 'l'); keep('furn_TIDE_06', m, 33)


def SharkShelf():
    """It holds books the way it held a saw: firmly, and with opinions."""
    new(58, 62, 7); m = 29; skin = ['14205a', '244a90', '3a74b8', '5a9ad8', '92c4ee', 'd4ecfc']; belly = ['5a6a98', '94a8c8', 'c4d6e8', 'e4f0f8', 'ffffff', 'ffffff']
    for s in (-1, 1): poly([(m + s * 19, 40), (m + s * 28, 50), (m + s * 27, 54), (m + s * 19, 51)], skin[2]); poly([(m + s * 19, 40), (m + s * 27, 49), (m + s * 19, 44)], skin[3])               # fins to stand on
    timber(m - 20, 12, 41, 47, skin, .1, False); face(m - 16, 15, 33, 41, lambda a, e: tone(belly, 1.0 + e * .008 - (.7 if a < 2 or e < 2 else 0)))
    from furniture import books, GOODS; import random; dice = random.Random(5)
    for i, g in enumerate((28, 42, 55)):
        books(m - 14, g, random.Random(4 + i), 16 if i != 1 else 11); GOODS[('jar', 'orb', 'vase')[i]](m + (6 if i != 1 else 2), g, dice); i == 1 and pearl(m + 12, g - 2, 2.2); timber(m - 16, g, 33, 3, skin, 1.0, True)
    def head(x, y):                                                                                                                       # the hammer, as a board on top
        u = (x - m) / 28; e = (y - 7.5) / (7.6 - 1.4 * (1 - abs(u))); return None if abs(u) ** 6 + abs(e) ** 3 > 1 else .74 - u * .14 - e * .30 + (noise(x * .3, y * .5, 2) - .5) * .12
    paint(head, 0, 0, 57, 15, ' '.join(skin)); b(6, 1, 40, 1, skin[5])
    for x in (6, 52): o(x, 7, 3.4, 3.6, 'fff8f0'); o(x, 7.4, 2.4, 2.6, '1c1c4a'); b(x - 1, 5, 2, 2, 'ffffff')
    l([(m - 6, 9), (m - 3, 11), (m + 3, 11), (m + 6, 9)], '14205a'); [b(m + q, 10 - (abs(q) > 3), 1, 1, 'ffffff') for q in (-4, 0, 4)]; [o(m + s * 13, 10, 2.2, 1.2, 'e898b0') for s in (-1, 1)]; b(m + 15, 1, 8, 2, 'c08a50'); b(m + 21, 0, 4, 4, 'c5ced8'); b(m + 21, 0, 4, 1, 'ffffff')
    keep('furn_TIDE_07', m, 59)


def StarMap():
    """Drawn in squid ink. One star is on the fish and not in the sky; somebody has put a ring round it."""
    new(54, 40, 8); W, H = 50, 36; timber(2, 2, W, H, OAK, .6, True); b(4, 4, W - 4, H - 4, GOLD[2]); b(4, 4, W - 4, 1, GOLD[4]); b(4, 4, 1, H - 4, GOLD[4])
    paint(lambda x, y: .52 - (y - 5) / 34 * .30 - (x - 5) / 60 * .12 + (noise(x * .12, y * .16, 6) - .5) * .5, 5, 5, W - 1, H - 1, '0e1238 161c50 202a6c 303c88 4452a4 6070c0')
    wing = [(27, 8), (17, 13), (9, 21), (17, 24), (24, 30), (27, 33), (30, 30), (37, 24), (45, 21), (37, 13)]; l(wing + wing[:1], '5666b4')
    dots = ((9, 21), (17, 13), (27, 17), (37, 13), (45, 21), (27, 27)); l([dots[i] for i in (0, 1, 2, 3, 4)], '8fa6ff'); l([dots[2], dots[5]], '8fa6ff')
    for i, (x, y) in enumerate(dots): r = 2 if i in (2, 4) else 1; b(x, y - r, 1, r * 2 + 1, 'fff4c4'); b(x - r, y, r * 2 + 1, 1, 'fff4c4'); b(x, y, 1, 1, 'ffffff')
    [b(x, y, 1, 1, 'c8d4ff') for x, y in ((8, 9), (13, 30), (21, 20), (33, 21), (41, 8), (47, 31), (35, 33), (20, 8), (46, 13))]; [b(38 + round(4 * math.cos(a / 4)), 28 + round(4 * math.sin(a / 4)), 1, 1, 'f0645a') for a in range(25)]; b(38, 28, 1, 1, 'fff4c4')
    b(8, 34, 9, 1, '8fa6ff'); keep('furn_TIDE_08', 27, 38)


def Antlers():
    """Shed, not taken. It grows new ones every winter and is embarrassed about it."""
    new(50, 42, 9); m = 25; c = 'f27a90'
    def plaque(x, y): u, w = (x - m) / 9, (y - 31) / 9; e = abs(u) ** 2.4 + (abs(w) ** 2.4 if w < 0 else (w * 1.0) ** 2 + abs(u) * w * .8); return None if e > 1 else .30 if e > .78 else .74 - u * .16 - w * .20 + (noise(x * .2, y * .9, 3) - .5) * .36
    for s in (-1, 1): branch(m + s * 4, 28, 11, math.pi / 2 - s * .62, c, 4, 4.2); branch(m + s * 6, 25, 6, math.pi / 2 - s * 1.3, c, 2, 2.6)
    paint(plaque, m - 10, 21, m + 10, 41, ' '.join(OAK)); o(m, 28, 5, 3, GOLD[2]); o(m, 27.6, 4.4, 2.4, GOLD[4]); b(m - 3, 26, 3, 1, GOLD[5])
    [(b(m + q, 33 + abs(q) // 3, 2, 2, 'a08af8')) for q in (-4, -2, 0, 2)]; pearl(m, 36, 1.4); lamp(m, 16, 22, 'v'); keep('furn_TIDE_09', m, 40)


def SquidUmbrella():
    """Opens by itself when it rains, indoors as well."""
    u = grown('umbrella', .44); top = u.crop((0, 0, u.width, round(u.height * .80))); top = top.crop(top.getbbox()); new(48, 62, 10); m = 24; g = top.height + 2
    b(m - 1, g - 4, 3, 52 - g, 'c88aa4'); b(m - 1, g - 4, 1, 52 - g, 'f8c8d4'); b(m + 1, g - 4, 1, 52 - g, '8a4a6a')
    tube(m - 7, 46, 15, 13, TEAL, .3, flare=lambda t: 1.06 - .22 * t); b(m - 8, 46, 17, 2, TEAL[4]); b(m - 8, 47, 17, 1, TEAL[1]); [b(m - 5 + i * 4, 51 + i % 2, 2, 2, 'f0d8a8') for i in range(3)]
    lay(top, m - top.width / 2, 2); keep('furn_TIDE_10', m, 58)


def SailsOnTheCounter():
    """Not a piece for the house: what Noland's row shows of the sails he sews."""
    kit.begin(24, 24); b(6, 2, 2, 20, '5e3826'); b(6, 2, 1, 20, 'b07c4c'); b(4, 3, 17, 1, '875534'); b(5, 19, 15, 1, '875534')
    rows = ('5a3a94', '6a4aa4', '8e6cc4', 'a452ac', 'cc78c4', 'd0508a', 'ee7ca0', 'e65e50', 'f88668', 'f0883c', 'ffa84e', 'ffc870', 'd88a34', 'f4b850', 'ffdc80')
    for j, c in enumerate(rows):
        bulge = round(3 * math.sin(math.pi * (j + .5) / 15))
        for i in range(12 + bulge):
            sun = (i - 6.5) ** 2 + (j - 12) ** 2 < 5.1 ** 2 and j < 12; shade = i > 9 + bulge
            b(8 + i, 4 + j, 1, 1, ('ffdc80' if i > 9 else 'fff0b0') if sun else rows[max(0, j - 3)] if shade else c)
        b(8, 4 + j, 1, 1, 'fbd4f2' if j < 7 else 'fff0b0')
    keep('i_sea_sunsail', 12, 12)


ALL = (JellyLamp, Carousel, RayRug, NautilusClock, DancersTank, AnglerLamp, SharkShelf, StarMap, Antlers, SquidUmbrella)


def furniture(): [draw() for draw in ALL + (SailsOnTheCounter,)]


if __name__ == '__main__':
    import pearl as city; from longblue import crop
    kit.parts.clear(); furniture(); city.furniture(); parts = crop(kit.parts); Z = 5; look = Image.new('RGBA', (1560, 1000), (150, 112, 84, 255)); x = y = 8; row = 0
    for n, (im, px, py, _) in parts.items():
        im = im.resize((im.width * Z, im.height * Z), 0)
        if x + im.width > look.width: x, y, row = 8, y + row + 10, 0
        look.alpha_composite(im, (x, y)); x += im.width + 14; row = max(row, im.height); print(n, parts[n][0].size, end='  ')
    look.save(os.path.join(os.environ.get('S', tempfile.gettempdir()), 'p', 'home_look.png'))
