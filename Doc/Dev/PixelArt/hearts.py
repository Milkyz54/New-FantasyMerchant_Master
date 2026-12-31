"""Twelve evenings with the four friends of Plumhollow: Lian's lanterns, Jun's bridge, Yu Shan's hooks and Madam Cha's tea. Each is a window of 251 x 102
dots cut out of a scene of tales.py, so that dot stands beside dot as everywhere."""
import math, random
from PIL import Image
import grand, kit, tales as t
from hollow import AMBER, BLUE, DARKWOOD, GILT, GREY, MARBLE, RED, STONE, lantern
from kit import b, l, o, poly
from voyage import cut, lay

G = 186
X, Y = 115, 90


def bank(moon=(330, 58), dock=True, seed=9, sky=t.NIGHT):
    """The river of Plumhollow at night, and the planks one stands on."""
    t.lake(seed, moon, sky, sheet='HollowTown', r=22); return t.jetty(240, 158, 262, 420) if dock else []


def snow(n=150, seed=4):
    q = random.Random(seed); [b(q.randrange(X, X + 251), q.randrange(Y, Y + 102), 1 + (i % 5 == 0), 1 + (i % 5 == 0), 'f4f8ff' if i % 3 else 'b8c8e8') for i in range(n)]


def rod(x, y, tip, line, end):
    """A bamboo rod from the hand to its tip, and the line that hangs from it."""
    l([(x, y), ((x + tip[0]) / 2, (y + tip[1]) / 2 - 5), tip], '3a2418', 3); l([(x, y - 1), ((x + tip[0]) / 2, (y + tip[1]) / 2 - 6), (tip[0], tip[1] - 1)], 'c8a04c', 1); l([tip, (tip[0] + 1, tip[1] + line)], 'e8f0f8', 1); end and end(tip[0] + 1, tip[1] + line)


def bobber(x, y): o(x, y, 3, 3, 'f8f0e4'); b(x - 3, y, 7, 3, RED[4]); b(x, y - 5, 1, 3, RED[3])


def rings(x, y, n=4, c=('c8f0f0', '6aa8c8')): [kit.d.ellipse((x - 9 - k * 13, y - 2 - k * 3, x + 9 + k * 13, y + 2 + k * 3), outline='#' + c[k % 2]) for k in range(n)]


def hook(x, y, s=1.0, c=(GREY[1], GREY[5])): [l([(x + a, y), (x + a, y + 7 * s), (x + a - 1 * s, y + 10 * s), (x + a - 4 * s, y + 10 * s), (x + a - 5 * s, y + 7 * s)], k, max(1, round(1.4 * s))) for a, k in ((0, c[0]), (-1, c[1]))]; o(x, y - 1, 1.6, 1.6, GILT[4])


def scene(i):
    spots = []
    if i == 0:                                                  # a row of lamps with a gap in it
        spots = bank(); l([(X, 100), (240, 94), (X + 251, 100)], '1c1024', 2)
        for k, x in enumerate((134, 160, 186, 294, 320, 346)): lantern(x, 100, 9, (AMBER, RED)[k % 2], string=4); spots.append(t.glow(x, 114, 40, 'ffb050', .38))
        l([(212, 97), (212, 110)], '5a4a6a', 1); l([(212, 110), (209, 113), (212, 115)], '5a4a6a', 1); t.actor('lian', 256, G, True, 'calm')
    if i == 1:                                                  # one lamp that is still warm
        spots = bank(); lantern(240, 100, 17, AMBER, string=14); C = cut('Nightpaw', 'n_cat-0'); lay(kit.im, C['n_cat-0'], 240, G + 6, .42); t.on(kit.im); t.actor('lian', 300, G, True); t.actor('merchant', 178, G, mood='glad'); spots.append(t.glow(240, 122, 86, 'ffb850', .5))
    if i == 2:                                                  # the shadow she painted for herself
        spots = bank(); [b(x, 104, 34, 84, DARKWOOD[2]) or b(x + 2, 107, 30, 74, 'f4e8cc') or b(x + 2, 107, 30, 2, 'fffaf0') or b(x, 104, 34, 1, GILT[4]) or b(x, 186, 34, 2, GILT[2]) for x in (150, 185, 220)]
        im = kit.im; p, px, py = grand.person('lian'); t.on(im); ink = Image.new('RGBA', p.size, (42, 30, 66, 255)); small = p.getchannel('A').point(lambda a: 255 if a > 127 else 0); z = .80; small = small.resize((round(p.width * z), round(p.height * z)), 0); ink = ink.resize(small.size); px *= z; py *= z; view = Image.new('RGBA', kit.im.size); view.paste(ink, (round(202 - px), round(180 - py)), small); q = view.load(); m = kit.im.load()
        for x in range(152, 252):
            for y in range(107, 181):
                if q[x, y][3] and (x - 150) % 35 not in (0, 1, 32, 33, 34): m[x, y] = q[x, y] if (x * 3 + y) % 7 else (74, 58, 104, 255)
        t.actor('lian', 302, G, True, 'glad'); l([(276, 160), (266, 154)], 'c8a04c', 2); b(263, 151, 4, 5, '2a1e42')
    if i == 3: spots = bank(); rings(168, 146, 5); t.actor('jun', 262, G, True, 'calm'); [kit.d.arc((214 - k * 7, 126 - k * 5, 230 - k * 7 + k * 7, 152 + k * 5), 110, 250, fill='#c8f0f0') for k in range(3)]
    if i == 4:                                                  # the step he never took
        spots = bank(); bridge(236, 178); t.actor('jun', 178, G, True, 'sad'); lantern(134, 100, 8, AMBER, string=10); spots += [t.glow(134, 114, 44), t.glow(250, 128, 40)]
    if i == 5:                                                  # the paper with his name
        spots = bank(); t.table(150, 156, 78, 34, cloth=RED); t.sheet(158, 116, 218, 160, 5); [t.scribble(164, 124 + k * 7, 48, 3 + k) for k in range(3)]; t.wax(206, 150, 7); t.actor('jun', 276, G, True, 'sad'); lantern(326, 98, 9, RED, string=8); spots.append(t.glow(326, 112, 46))
    if i == 6: spots = bank(); t.actor('yushan', 280, G, True, 'calm'); rod(256, 160, (166, 104), 44, bobber); rings(167, 151, 3)
    if i == 7:                                                  # hooks for something nobody has met
        spots = bank(); b(140, 104, 104, 84, DARKWOOD[1]); b(143, 107, 98, 78, DARKWOOD[3]); [b(143, y, 98, 1, DARKWOOD[2]) for y in range(114, 185, 8)]; b(136, 100, 112, 6, DARKWOOD[4]); b(136, 100, 112, 1, DARKWOOD[6]); [hook(156 + k * 13, 114, 1.0 + k * .10) for k in range(6)]; hook(180, 144, 2.6, (GILT[1], GILT[4])); hook(216, 144, 2.6, (GILT[1], GILT[5])); t.actor('yushan', 288, G, True, 'glad')
    if i == 8:                                                  # the end of a line that was cut
        spots = bank(); t.actor('yushan', 286, G, True, 'sad'); rod(262, 160, (176, 106), 20, None); [b(177 + (k % 2), 126 + k, 1, 1, 'e8f0f8') for k in range(3)]; b(196, 158, 9, 30, DARKWOOD[2]); b(196, 158, 3, 30, DARKWOOD[4]); [b(194, 164 + k * 4, 13, 3, 'c8a870') or b(194, 164 + k * 4, 13, 1, 'f0dcb0') for k in range(3)]; l([(196, 170), (184, 178), (176, 190)], 'c8a870', 2); rings(150, 152, 3)
    if i in (9, 11):
        spots = bank(); t.actor('cha', 302, G, True, 'glad' if i == 11 else None); lantern(136, 98, 9, AMBER, string=8); spots.append(t.glow(136, 112, 50)); lantern(344, 98, 9, AMBER, string=8); spots.append(t.glow(344, 112, 50))
        if i == 9: t.tea(240, 172, (-13, 13)); t.actor('merchant', 176, G); [star(240 - 21 + a, 156 - k * 4) for k, a in ((0, -8), (1, 8))]
        else:                                                   # his hat still lies where he sat
            t.tea(238, 172, (-13, 13)); b(160, 176, 44, 6, RED[2]); b(160, 176, 44, 2, RED[4]); b(164, 182, 36, 6, DARKWOOD[2]); hat(182, 176); C = cut('Nightpaw', 'n_cat-4'); lay(kit.im, C['n_cat-4'], 140, G + 4, .42); t.on(kit.im)
    if i == 10:                                                 # winter at the door
        spots = bank(sky='1a2248 2a3464 3c4a80 5a6a9c 8090b8 a8b8d0 c8d4e4 e0e8f0'); t.actor('cha', 286, G, True, 'sad'); t.table(160, 158, 78, 32, cloth=BLUE); t.sheet(170, 128, 216, 162, 5); [t.scribble(176, 135 + k * 7, 34, 3 + k) for k in range(3)]; t.wax(206, 156, 6); t.cup(226, 158); [b(x, 157, 1, 1 + x % 3 % 2, 'f4f8ff') for x in range(160, 238)]; snow()
    im = t.finish(spots, 0); return im.crop((X, Y, X + 251, Y + 102))


def bridge(x0, g, w=210, h=52):
    """A moon bridge: steps of pale stone, a red rail, a lamp where it begins."""
    for x in range(x0, X + 251):
        k = (x - x0) // 10; top = round(g - h * math.sin(min(1, (k * 10 + 10) / w) * math.pi)); low = g + 12; hole = g + 4 - 40 * math.sqrt(max(0, 1 - ((x - x0 - w / 2) / 62) ** 2)); b(x, top, 1, low - top, STONE[3 if (x + (top % 3)) % 14 else 2]); b(x, top, 1, 3, MARBLE[4]); b(x, top, 1, 1, MARBLE[5]); b(x, top + 3, 1, 1, STONE[1]); (x - x0) % 10 == 0 and b(x, top, 1, 9, STONE[1])
        for y in range(top + 12, low, 9): b(x, y, 1, 1, STONE[2])
        if hole < g + 3: b(x, round(hole), 1, low - round(hole), '141640'); b(x, round(hole) - 2, 1, 2, STONE[5])
        rail = round(g - h * math.sin((x - x0) / w * math.pi)) - 24; b(x, rail, 1, 3, RED[4]); b(x, rail, 1, 1, RED[5]); b(x, rail + 3, 1, 1, RED[1]); b(x, rail + 12, 1, 2, RED[3])
    for x in range(x0 + 2, X + 251, 20): y = round(g - h * math.sin((x - x0) / w * math.pi)); b(x - 2, y - 28, 5, 30, RED[2]); b(x - 2, y - 28, 2, 30, RED[4]); b(x - 3, y - 31, 7, 3, GILT[4]); b(x - 3, y - 31, 7, 1, GILT[5])
    b(x0 - 4, g - 56, 5, 62, DARKWOOD[2]); b(x0 - 4, g - 56, 2, 62, DARKWOOD[4]); b(x0 - 4, g - 57, 20, 3, DARKWOOD[4]); lantern(x0 + 12, g - 54, 7, RED, string=2)


def star(x, y): t.star4(x, y, 'fff6cc')


def hat(x, g): poly([(x - 26, g), (x - 12, g - 10), (x, g - 21), (x + 12, g - 10), (x + 26, g)], '6a4420'); poly([(x - 24, g - 1), (x - 11, g - 10), (x, g - 19), (x + 10, g - 10), (x + 23, g - 1)], 'd8a850'); [l([(x, g - 19), (x + a, g - 1)], 'a87a34' if a > 0 else 'f0cc7c', 1) for a in (-17, -9, 0, 9, 17)]; b(x - 26, g - 1, 53, 2, 'a87a34')
