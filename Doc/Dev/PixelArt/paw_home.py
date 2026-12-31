"""What comes home from Pawprint Harbor: furn_PAW_01 to 19, as large as in life (Data/HouseFurnitureSizes.csv, 26 drawn pixels to a metre). The first
five are Purl's, the next four lie on Biscuit's counter, nine are presents of friends, and the last one is made of nine names.
    python3 paw_home.py [out.png]     a look at them; paw_pack.py writes the sheet"""
import math, random, sys
from PIL import Image, ImageDraw
import kit
from kit import b, begin, keep, l, lamp, mix, o, poly
from clay import noise
import paw_cats as cats, paw_papers as papers, paw_town as t
from paw_things import BRASS, YARN, pad
from paw_town import BOARD, CARD, GLOW, INK, IRON, LEAFY, ROOF, ROPE, STONE, WALL, WOOD, boards, fish, plaster, shape, solid


def rod(x, y, w, h, R=WOOD, k=2): solid(shape(lambda m: m.rounded_rectangle((x, y, x + w - 1, y + h - 1), 2, fill=255)), R, k)
def bell(x, y, k=1.0): solid(shape(lambda m: m.polygon([(x - 3 * k, y), (x + 3 * k, y), (x + 5 * k, y + 9 * k), (x + 7 * k, y + 12 * k), (x - 7 * k, y + 12 * k), (x - 5 * k, y + 9 * k)], fill=255)), BRASS, max(2, round(4 * k)), base=3); o(x, y + 13 * k, 1.8 * k, 1.6 * k, BRASS[1])


def FogLantern():
    begin(26, 34); m = 13; kit.d.arc((8, 1, 18, 13), 180, 360, fill='#' + IRON[4], width=2); rod(5, 9, 17, 4, IRON); rod(6, 27, 15, 5, IRON); b(7, 13, 13, 14, '5a6a96'); b(8, 13, 11, 14, 'a8bcdc'); o(m, 20, 4.6, 5.4, 'e6eefa'); o(m, 21, 2.6, 3.4, 'fff4c4'); [b(8 + i * 3, 15 + (i * 5) % 9, 4, 1, 'f4f8ff') for i in range(3)]; b(9, 13, 1, 13, 'ffffff'); lamp(m, 20, 58, 'w'); keep('furn_PAW_01', m, 31)


def HarborBell():
    begin(40, 62); g = 58; [rod(x, 12, 4, 46, WOOD) for x in (5, 31)]; solid(shape(lambda m: m.polygon([(1, 14), (8, 5), (32, 5), (39, 14)], fill=255)), ROOF['lilac'], 4, t.shingles(6, 4)); [poly([(x - 4, 7), (x + s, 0), (x + 4, 7)], ROOF['lilac'][3]) for x, s in ((10, -1), (30, 1))]; rod(4, 40, 32, 3, WOOD); l([(20, 14), (20, 18)], INK); bell(20, 17, 1.3); l([(20, 36), (20, 46)], 'c0444c', 1); b(19, 46, 3, 3, 'e06a6e'); keep('furn_PAW_02', 20, g)


def NetHammock():
    begin(74, 46); g = 42; [rod(x, 6, 4, 36, WOOD) for x in (3, 67)]; [rod(x - 3, 39, 10, 4, WOOD) for x in (3, 67)]; hang = lambda x: 12 + 18 * (1 - ((x - 37) / 32) ** 2)
    for i in range(16):
        x = 6 + i * 4; y = hang(x); [l([(x, y - 9 + j * 4 * (1 - abs(x - 37) / 44)), (x + 4, hang(x + 4) - 9 + (j + 1) * 4 * (1 - abs(x - 37) / 44))], ROPE[4 - j % 2]) for j in range(4)]; [l([(x + 4, hang(x + 4) - 9 + j * 4 * (1 - abs(x - 37) / 44)), (x, y - 9 + (j + 1) * 4 * (1 - abs(x - 37) / 44))], ROPE[2]) for j in range(4)]
    kit.d.line([(x, hang(x) + 5 * (1 - abs(x - 37) / 40)) for x in range(5, 70)], fill='#' + ROPE[5], width=2); kit.d.line([(x, hang(x) - 9) for x in range(5, 70)], fill='#' + ROPE[5], width=1)
    solid(shape(lambda m: m.ellipse((22, 16, 48, 28), fill=255)), ROOF['rose'], 5, plaster(3)); [b(x, 11, 5, 3, ROPE[2]) for x in (2, 67)]; keep('furn_PAW_03', 37, g)


def PawRug():
    begin(64, 44); s = shape(lambda m: (m.ellipse((16, 16, 48, 42), fill=255), [m.ellipse((x - 7, y - 7, x + 7, y + 7), fill=255) for x, y in ((10, 20), (23, 9), (41, 9), (54, 20))])); solid(s, ROOF['rose'], 3, lambda x, y: (noise(x / 1.6, y / 1.6, 3) - .5) * 1.1); q = s.load()
    for y in range(44):
        for x in range(64):
            if q[x, y] and any(not (0 <= x + a < 64 and 0 <= y + e < 44 and q[x + a, y + e]) for a, e in ((1, 0), (-1, 0), (0, 1), (0, -1))): b(x, y, 1, 1, ROOF['rose'][1] if (x + y) % 4 < 2 else 'ffe2c8')
    o(32, 30, 9, 7, ROOF['rose'][5]); keep('furn_PAW_04', 32, 43)


def CatTower():
    """Wood that has been at sea, with a cat on the topmost board. The cat came along by itself."""
    begin(50, 84); g = 80; D = ['4a4048', '6e6064', '94847e', 'baa898', 'd8c8b0', 'f2e6d0', 'fff8e8']; rod(6, g - 6, 38, 6, D, 3); solid(shape(lambda m: m.polygon([(20, g - 5), (22, g - 58), (28, g - 58), (30, g - 5)], fill=255)), D, 3, lambda x, y: -1.1 if (y + x // 3) % 4 == 0 and y > g - 34 else 0); rod(24, g - 32, 22, 4, D); rod(4, g - 46, 20, 4, D); rod(12, g - 62, 27, 5, D)
    [poly([(x, g - 62), (x + s * 2, g - 69), (x + s * 6, g - 62)], D[3]) for x, s in ((14, 1), (37, -1))]; l([(42, g - 28), (43, g - 17)], ROPE[3]); o(43, g - 15, 3, 3, 'a83a4c'); o(42.6, g - 15.6, 2, 2, 'ee7a74'); t.guest(lambda: cats.sleep(cats.CATS['s4'], 0), 26, g - 60); keep('furn_PAW_05', 25, g)


def Ribbon():
    """Red, with one small bell. Whom it once belonged to stands on the inside; it cannot be read."""
    begin(24, 26); g = 23; solid(shape(lambda m: m.ellipse((2, g - 7, 21, g), fill=255)), ROOF['plum'], 3); solid(shape(lambda m: m.ellipse((4, g - 19, 19, g - 4), fill=255)), IRON, 6, base=2.2); R = cats.RED; kit.d.arc((3, g - 15, 20, g - 6), 0, 180, fill='#' + R[2], width=3); kit.d.arc((3, g - 16, 20, g - 7), 10, 170, fill='#' + R[3], width=1); [poly([(11, g - 6), (11 + s * 7, g - 10), (11 + s * 7, g - 2)], R[2 + (s < 0)]) for s in (-1, 1)]; o(11.5, g - 5, 2, 2, BRASS[3]); b(11, g - 6, 1, 1, BRASS[5]); keep('furn_PAW_06', 12, g)


def PawFrame():
    begin(26, 26); solid(shape(lambda m: m.rounded_rectangle((1, 1, 24, 24), 3, fill=255)), WOOD, 3, boards(8, 1)); b(4, 4, 18, 18, papers.PAPER[4]); b(4, 4, 18, 1, papers.PAPER[2]); pad(13, 14, 2.3, papers.NAVY); keep('furn_PAW_07', 13, 25)


def Nameplate():
    begin(32, 24); [poly([(x - 4, 9), (x + s * 2, 1), (x + 4, 9)], WOOD[2]) for x, s in ((9, -1), (23, 1))]; solid(shape(lambda m: m.rounded_rectangle((1, 7, 30, 21), 5, fill=255)), BOARD, 3, boards(7, 2)); kit.d.line([(7 + i, 14 + math.sin(i * .9) * 2.4) for i in range(13)], fill='#' + WOOD[0], width=1); pad(24, 14, 1, WOOD[1]); [b(x, 9, 2, 2, BRASS[4]) for x in (4, 26)]; keep('furn_PAW_08', 16, 22)


def NineBells():
    begin(42, 46); solid(shape(lambda m: m.rounded_rectangle((2, 4, 39, 9), 2, fill=255)), WOOD, 2); kit.d.arc((12, -6, 29, 9), 180, 360, fill='#' + ROPE[3])
    for i in range(9): x = 5 + i * 4; y = 13 + round(12 * math.sin(math.pi * (i + .5) / 9)); l([(x, 9), (x, y)], ROPE[4]); (solid(shape(lambda m: m.polygon([(x - 1, y), (x + 1, y), (x + 2, y + 6), (x - 2, y + 6)], fill=255)), BRASS if i < 8 else ROOF['blue'], 2, base=3.4), b(x, y + 7, 1, 1, BRASS[1]))
    keep('furn_PAW_09', 21, 40)


def TansyPot():
    begin(26, 34); g = 31; solid(shape(lambda m: m.polygon([(5, g - 11), (20, g - 11), (17, g), (8, g)], fill=255)), WALL['blue'], 3); b(4, g - 13, 18, 3, WALL['blue'][5]); [l([(13, g - 13), (13 + a, g - 22 - (a % 3))], LEAFY[2]) for a in (-6, -2, 2, 6)]; [o(13 + a, g - 17 - i, 2, 1.4, LEAFY[3 + i % 2]) for i, a in enumerate((-5, 4, -2, 6, 0))]; [(o(13 + a, g - 24 - (a % 3), 2.2, 1.8, 'e0a830'), b(12 + a, g - 26 - (a % 3), 2, 1, 'fff0a0')) for a in (-6, -2, 2, 6)]; keep('furn_PAW_10', 13, g)


def InkVase():
    begin(20, 32); g = 29; solid(shape(lambda m: (m.ellipse((3, g - 15, 16, g), fill=255), m.rectangle((7, g - 20, 12, g - 10), fill=255), m.rectangle((5, g - 21, 14, g - 19), fill=255))), ['1d2050', '282c66', '363c84', '4a52a4', '6a74c4', '96a0e0', 'd0d6f8'], 5); b(8, g - 13, 1, 8, '1d2050'); b(12, g - 11, 1, 6, '1d2050'); l([(10, g - 21), (7, g - 28)], WOOD[2]); l([(10, g - 21), (14, g - 27)], WOOD[2]); [o(x, y, 1.6, 1.6, '7a86cc') for x, y in ((7, g - 28), (14, g - 27))]; keep('furn_PAW_11', 10, g)


def PawScale():
    begin(34, 32); g = 29; solid(shape(lambda m: m.rounded_rectangle((8, g - 5, 25, g), 2, fill=255)), WOOD, 2); b(16, g - 22, 2, 18, BRASS[2]); b(16, g - 22, 1, 18, BRASS[4]); l([(4, g - 19), (29, g - 21)], BRASS[3], 2); [(l([(x, y), (x - 4, y + 9)], ROPE[3]), l([(x, y), (x + 4, y + 9)], ROPE[3]), kit.d.chord((x - 6, y + 4, x + 6, y + 14), 0, 180, fill='#' + BRASS[3]), b(x - 6, y + 9, 13, 1, BRASS[5])) for x, y in ((6, g - 19), (28, g - 21))]; pad(17, g - 24, .9, BRASS[2]); fish(28, g - 14, 1, k=.8); keep('furn_PAW_12', 17, g)


def NetCurtain():
    begin(46, 48); rod(2, 2, 42, 4, WOOD); [o(x, 4, 2.6, 2.6, BRASS[3]) for x in (2, 43)]
    for s in (0, 1):
        for i in range(5):
            for j in range(9): x = (5 + i * 4) if not s else (41 - i * 4); y = 6 + j * 4; q = -1 if s else 1; k = j * .22 * (i / 4) * q; l([(x - k, y), (x + 4 * q - k * 1.2, y + 4)], ROPE[5]); l([(x + 4 * q - k * 1.2, y), (x - k, y + 4)], ROPE[3])
    [b(4 + i * 5, 41, 3, 3, ('5f92c8', 'e8e0f4')[i % 2]) for i in range(8)]; [b(x, 26, 7, 2, 'c0444c') for x in (6, 33)]; keep('furn_PAW_13', 23, 45)


def SecondBowl():
    begin(30, 20); g = 17; solid(shape(lambda m: m.chord((3, g - 16, 26, g + 1), 0, 180, fill=255)), ROOF['blue'], 4); o(14.5, g - 7, 11, 3, ROOF['blue'][5]); o(14.5, g - 7, 9.4, 2, 'f4e4c0'); pad(14, g - 2, .8, 'f4ecd8'); keep('furn_PAW_14', 15, g)


def HeightRuler():
    begin(22, 56); g = 52; rod(8, 4, 7, 46, WALL['white'], 2); rod(4, g - 4, 15, 5, WOOD); [b(8, g - 9 - i * 5, 5 if i % 2 else 3, 1, 'c0444c' if i < 5 else INK) for i in range(8)]; poly([(8, 5), (9, 0), (11, 5)], WALL['white'][3]); poly([(12, 5), (14, 0), (15, 5)], WALL['white'][3]); b(14, g - 29, 6, 1, 'c0444c'); pad(18, g - 32, .7, 'c0444c'); keep('furn_PAW_15', 11, g)


def TinyOar():
    begin(44, 16); [b(x, 8, 2, 5, WOOD[1]) for x in (10, 32)]; l([(3, 6), (32, 6)], WOOD[2], 3); l([(3, 5), (32, 5)], WOOD[5]); solid(shape(lambda m: m.rounded_rectangle((29, 2, 41, 10), 3, fill=255)), ROOF['teal'], 3); b(2, 4, 2, 5, WOOD[1]); keep('furn_PAW_16', 22, 14)


def TwoClocks():
    """One of the faces is right. They have agreed not to say which."""
    begin(32, 28); g = 25; [poly([(x - 4, g - 17), (x + s, g - 24), (x + 4, g - 17)], c) for x, s, c in ((7, -1, WALL['white'][4]), (24, 1, IRON[4]))]; solid(shape(lambda m: m.rounded_rectangle((2, g - 18, 15, g - 1), 4, fill=255)), WALL['white'], 3); solid(shape(lambda m: m.rounded_rectangle((16, g - 18, 29, g - 1), 4, fill=255)), IRON, 3)
    for x, a, e in ((8.5, 40, 170), (23, 130, 300)): o(x, g - 9, 5.4, 5.4, INK); o(x, g - 9, 4.4, 4.4, 'fff4d8'); [l([(x, g - 9), (x + math.cos(math.radians(q)) * r, g - 9 + math.sin(math.radians(q)) * r)], INK) for q, r in ((a, 3.4), (e, 2.4))]
    rod(3, g - 2, 26, 3, WOOD); keep('furn_PAW_17', 16, g)


def CatLamp():
    begin(34, 26); g = 23; rod(4, g - 4, 26, 4, WOOD); t.guest(lambda: cats.sleep(cats.CATS['thimble'], 0), 17, g - 3); q = kit.im.load()
    for y in range(g - 4):
        for x in range(34):
            if q[x, y][3] and q[x, y][:3] != kit.d._getink('#' + INK) and sum(q[x, y][:3]) > 330: q[x, y] = tuple(min(255, round(c * k + a)) for c, k, a in zip(q[x, y][:3], (1.0, .92, .66), (40, 34, 10))) + (255,)
    lamp(17, g - 10, 66); keep('furn_PAW_18', 17, g)


def Charm():
    """Nine prints round one that is one's own."""
    begin(34, 44); l([(17, 0), (17, 8)], 'c0444c', 2); poly([(17, 6), (11, 2), (11, 9)], 'c0444c'); poly([(17, 6), (23, 2), (23, 9)], 'e06a6e'); o(17, 24, 14, 14, INK); solid(shape(lambda m: m.ellipse((4, 11, 30, 37), fill=255)), BRASS, 5, base=3.2); o(17, 24, 9.4, 9.4, papers.NAVY); pad(17, 25, 1.9, 'ffe490', 'fff4c0')
    [b(17 + 11 * math.cos(i * math.tau / 9 - 1.57) - 1, 24 + 11 * math.sin(i * math.tau / 9 - 1.57) - 1, 2, 2, BRASS[0]) for i in range(9)]; [l([(x, 36), (x, 41)], c, 1) for x, c in ((14, 'c0444c'), (17, 'ffe490'), (20, '5f92c8'))]; lamp(17, 24, 40); keep('furn_PAW_19', 17, 40)


ALL = (FogLantern, HarborBell, NetHammock, PawRug, CatTower, Ribbon, PawFrame, Nameplate, NineBells, TansyPot, InkVase, PawScale, NetCurtain, SecondBowl, HeightRuler, TinyOar, TwoClocks, CatLamp, Charm)


def furniture():
    for draw in ALL: draw()
    for n in list(kit.parts):
        if n.startswith('furn_PAW') and n != 'furn_PAW_04': t.edge(n)


if __name__ == '__main__':
    furniture(); out = sys.argv[1] if len(sys.argv) > 1 else 'paw_home.png'; t.look(out, None, 330, '#96704e'); im = Image.open(out); im.resize((im.width * 4, im.height * 4), 0).save(out); print({n[-2:]: p[0].size for n, p in kit.parts.items()})
