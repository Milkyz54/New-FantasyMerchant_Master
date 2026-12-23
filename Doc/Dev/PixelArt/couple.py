"""The wedding couple, large: the merchant in every haircut and the nine people who can say yes, in suit and gown. Modelled with
clay.py and seen from the side, facing right. What the player chose (skin, hair, shirt) is painted in numbered colours, which
World/WeddingLook replaces in the game. Every person is one picture:

    standing, eyes open | standing, eyes shut | close, looking | close, kissing | three small walkers
"""
import math, os, random
from multiprocessing import Pool
from PIL import Image
import finish, folk, hands, kit, merchant
from clay import Clay, fur, noise
from kit import mix, dark, light

OUT = os.path.join(kit.OUT, 'Wedding')
MW, MH, CW, CH = 180, 190, 250, 236                                     # a standing figure, a close one
SHEET = (MW * 2 + CW * 2, CH)
DRESS = 'a894b0 c8b4c4 e2d2d8 f2e8e6 fcf6f0 ffffff'.split(); LACE = 'c0a8bc d8c4d0 eadde0 f8f0ee ffffff ffffff'.split()
NAVY = '0e1024 1a2040 2a3460 3e4c82 5a6ca6 8698cc'.split(); PALE = '8a8498 b0a8b4 d2ccd0 ebe6e4 faf6f0 ffffff'.split(); GOLD = '5a3010 94601c cc9430 f0c050 ffe28a fff8d0'.split()
ROSES = ('6a1430 a02848 d04a68 f07a90 ffaeb8 ffe0e0'.split(), 'a86a70 d0949a f0bcbc fcdcd6 fff0e8 ffffff'.split(), '8a5028 c08040 eab068 fcd494 fff0c4 fffbe8'.split()); LEAFY = '10301e 1e4c2c 34703c 559a4c 8cc466 c8e890'.split()
SPOUSES = {'puri': (0, 'ee7ab0', 'wavy', 'c0509a', 'f08ab8', 1), 'marisa': (2, '6a3f9e', 'long', 'a050d0', '8a5ac0', 1), 'marin': (1, 'e08a3a', 'twin', '3fa0c0', '3f9fc8', 1), 'namisa': (1, 'd98a5a', 'bob', '8a5a2a', 'e08868', 1),
           'ayumi': (0, 'eeb0c4', 'bun', 'b05a7a', 'd8708c', 1), 'astra': (3, 'd49038', 'curly', '7a9a3a', 'c08a2a', 0), 'rawin': (1, 'eebe4a', 'short', '5a8a3a', 'd8842e', 1), 'set': (0, '3f8fb8', 'swept', '3f7fc8', '3f6f9f', 0), 'mawinie': (2, '2f7a68', 'short', '3f9a8a', '2f7f80', 0)}

# ---- the player's colours: a stand-in for each, and what it becomes for the ten choices ----------------------------------------
stand_in, numbers = {}, []


def tint(kind, tone, colours):
    """A colour that is different for every choice; returns the hex the painter uses for it."""
    key = 'fe%02x%02x' % (len(numbers), 60 + 37 * len(numbers) % 190); stand_in[tuple(bytes.fromhex(key))] = len(numbers); numbers.append((kind, ['%02x%02x%02x' % finish.grade(tuple(bytes.fromhex(q))) for q in colours])); return key


SKINS = [q if isinstance(q, list) else folk.SKIN[q] for q in merchant.SKINS]
SKIN_ = [tint('skin', k, [q[k] for q in SKINS]) for k in range(6)]; BLUSH_ = tint('skin', 6, [mix(q[3], 'f06a70', .42) for q in SKINS]); LIP_ = tint('skin', 7, [mix(q[2], 'c83a54', .55) for q in SKINS])
HAIR_ = [tint('hair', k, [folk.tones(q)[k] for q in merchant.HAIRS]) for k in range(6)]; BROW_ = tint('hair', 6, [mix(q, '1c0c14', .62) for q in merchant.HAIRS]); SHIRT_ = [tint('shirt', k, [folk.tones(q)[k] for q in merchant.SHIRTS]) for k in range(6)]


class Look:
    """Everything that tells one person from another."""
    def __init__(s, skin, hair, style, eyes, accent, lady, mine=False):
        s.style, s.lady, s.mine, s.eyes = style, bool(lady), mine, folk.tones(eyes)
        if mine: s.skin, s.hair, s.accent, s.blush, s.lip, s.brow = SKIN_, HAIR_, SHIRT_, BLUSH_, LIP_, BROW_
        else: q = folk.SKIN[skin]; s.skin, s.hair, s.accent, s.blush, s.lip, s.brow = q, folk.tones(hair), folk.tones(accent), mix(q[3], 'f06a70', .42), mix(q[2], 'c83a54', .55), mix(hair, '1c0c14', .62)


class Big:
    """Clay with a scale and a tilt of the head."""
    def __init__(s, w, h, size, ox, oy): s.c, s.k, s.ox, s.oy = Clay(w, h), size, ox, oy
    def at(s, x, y): return s.ox + x * s.k, s.oy + y * s.k
    def lump(s, z=0, **k): return Part(s, s.c.lump(z=z * s.k, **k))
    def tilt(s, a, x, y, dx=0, dy=0): s.c.pose(a, *s.at(x, y), dx * s.k, dy * s.k)


class Part:
    def __init__(s, big, lump): s.b, s.l = big, lump
    def ball(s, ramp, x, y, rx, ry=None, a=0): s.l.ball(ramp, *s.b.at(x, y), rx * s.b.k, (ry or rx) * s.b.k, a=a); return s
    def limb(s, ramp, *pts): s.l.limb(ramp, *[(*s.b.at(x, y), r * s.b.k) for x, y, r in pts]); return s
    def slab(s, ramp, pts, rise=2.4): s.l.slab(ramp, [s.b.at(*p) for p in pts], rise=rise * s.b.k); return s


def curve(p, q, r, n=7):
    """Points on a bend from p over q to r, each (x, y, width)."""
    return [tuple((1 - t) ** 2 * a + 2 * t * (1 - t) * b_ + t * t * c for a, b_, c in zip(p, q, r)) for t in (i / n for i in range(n + 1))]


def locks(g, ramp, crown, tips, z=16, seed=0, wide=7.4):
    """Hair combed from the crown to a row of tips. A tip is (x, y) or (x, y, width, sideways bend)."""
    for i, t in enumerate(tips):
        x, y = t[:2]; w = t[2] if len(t) > 2 else wide; bend = t[3] if len(t) > 3 else 0; mx, my = (crown[0] + x) / 2 + (x - crown[0]) * .30 + bend, min(crown[1], y) + abs(y - crown[1]) * .22; a = math.degrees(math.atan2(y - my, x - mx))
        g.lump(z=z + i % 3 * .8, tex=fur(.95, a, 16 * g.k, 1.9 * g.k, seed + i), soft=.6, flat=.8).limb(ramp, *curve((*crown, w * .9), (mx, my, w * 1.06), (x, y, .8)))


FRONT = {'short': [(50, 72), (55, 62, 8), (66, 56), (76, 60), (87, 57), (97, 61), (107, 57), (115, 64, 6)], 'spiky': [(50, 70), (58, 62), (69, 52), (78, 63), (89, 52), (98, 62), (108, 52), (116, 63, 6)],
         'swept': [(50, 80, 8), (54, 72, 9), (62, 67, 9), (73, 62, 9), (85, 57, 9), (97, 53, 8), (108, 52, 8), (117, 60, 6)], 'part': [(50, 82, 8), (56, 72, 8), (65, 60, 8), (76, 50, 8), (104, 53, 8), (112, 62, 7), (118, 74, 6)],
         'mohawk': [], 'bob': [(50, 80, 9), (57, 66, 8), (67, 61, 8), (78, 62, 8), (89, 60, 8), (100, 62, 8), (110, 61, 7), (118, 78, 6)], 'long': [(50, 88, 9), (56, 70, 8), (66, 59, 8), (77, 55, 8), (90, 55, 8), (102, 58, 8), (112, 66, 7), (119, 90, 6)],
         'curly': []}


def hair_back(g, q, st, side=False):
    fall = lambda *pts, z=-22, seed=0: g.lump(z=z - 26, tex=fur(1.0, 92, 20 * g.k, 2.1 * g.k, seed), soft=.8, flat=.6).limb(q.hair, *pts)
    g.lump(z=-40, tex=fur(.8, 100, 18 * g.k, 2 * g.k, 2), flat=.55).ball(q.hair, 76, 56, 41, 37)
    if st in ('long', 'wavy'):
        for i in range(7):
            x = 38 + i * 7; wave = 5 if st == 'wavy' else 1.6; pts = [(x - 2 + wave * math.sin(j * 1.25 + i) - j * .7, 58 + j * 11, 9.4 - j * .62) for j in range(10 if i < 5 else 8)]; fall(*pts, z=-24 + i % 2, seed=i)
    if st == 'bob': [fall((40 + i * 8, 56, 10), (39 + i * 8, 76, 9.5), (43 + i * 7, 94 - abs(i - 1) * 2, 5), z=-20 + i % 2, seed=i) for i in range(5)]
    if st == 'twin':
        for x, s, z in ((41, -1, -7), (118, 1, -26))[:1 if side else 2]: fall((x, 62, 7), (x + s * 13, 72, 10), (x + s * 17, 92, 9), (x + s * 13, 112, 6.4), (x + s * 17, 126, 1.4), z=z, seed=x); g.lump(z=z + 13).ball(q.accent, x + s * 3, 62, 5.4, 4.6)
    if st == 'bun': g.lump(z=-4, tex=lambda x, y: .8 * math.sin(math.atan2(y - g.at(0, 30)[1], x - g.at(44, 0)[0]) * 3 + math.hypot(x - g.at(44, 0)[0], y - g.at(0, 30)[1]) * .7 / g.k)).ball(q.hair, 44, 30, 16, 15); g.lump(z=4).limb(q.accent, (52, 40, 3), (58, 32, 3))
    if st in ('short', 'spiky', 'swept', 'part', 'curly'): [fall((42 + i * 7, 62, 9), (43 + i * 6, 82, 7), (47 + i * 6, 96 - i * 2, 1.6), z=-16 + i % 2, seed=i) for i in range(4)]


def hair_front(g, q, st, side=False):
    kind = {'twin': 'bob', 'bun': 'bob', 'wavy': 'long'}.get(st, st); crown = (92, 29) if kind in ('part', 'long') else (70, 28) if kind == 'swept' else (80, 28)
    if kind == 'mohawk':
        g.lump(z=5, tex=fur(.5, 100, 5, 1.4), flat=.3).ball([q.hair[max(0, n - 1)] for n in range(6)], 74, 42, 34, 21)
        for i in range(8): x = 50 + i * 7.6; locks(g, q.hair, (x, 36 - 9 * math.sin((i + .6) / 8 * math.pi)), [(x - 17 + i * 1.6, 2 + abs(i - 4) * 3.2 - 4, 10, -4)], z=17 + i % 2, seed=i)
        locks(g, q.hair, (92, 24), [(98, 50, 8), (107, 56, 8), (115, 60, 6)], z=20, seed=9); return
    if kind == 'curly':
        dice = random.Random(4)
        for i in range(34):
            n = i // 12; t = math.pi * ((.90, 1.02, 1.08)[n] + (1.16, .92, .80)[n] * (i % 12) / 11); r = (41, 33, 26)[n]; x, y = 80 + math.cos(t) * r * 1.0, 56 + math.sin(t) * r * .98 + 0; s = dice.uniform(8, 10.4); cx, cy = g.at(x, y); g.lump(z=12 + i // 12 * 3 + dice.random() * 2, tex=lambda a, e, cx=cx, cy=cy: .9 * math.sin(math.hypot(a - cx, e - cy) * 1.5 / g.k + math.atan2(e - cy, a - cx)), flat=.8).ball(q.hair, x, y, s)
        return
    top = [(48, 44, 9), (58, 33, 9), (72, 30, 10), (88, 30, 10), (102, 34, 9), (114, 45, 8)]                       # the hair on the crown, under the fringe
    g.lump(z=8, tex=fur(.7, 78, 18 * g.k, 2 * g.k, 8), flat=.5).ball(q.hair, 80, 37, 35.5, 20); locks(g, q.hair, crown, [(x, y + 8, w) for x, y, w in top], z=13, seed=30); locks(g, q.hair, crown, FRONT[kind], z=17, seed=3)
    if kind == 'spiky': [g.lump(z=6 + i % 2, tex=fur(.9, -90 + (i - 3) * 22, 14 * g.k, 1.8 * g.k, i)).limb(q.hair, (64 + i * 6, 34, 10), (56 + i * 9, 14 + abs(i - 3) * 3, 6), (44 + i * 13, -8 + abs(i - 3) * 8, .8)) for i in range(7)]
    if kind in ('long', 'bob'):                                           # the locks that frame the face
        low = 122 if kind == 'long' else 96; locks(g, q.hair, (56, 44), [(49, low, 7), (56, low - 8, 6)], z=19, seed=12)
        if not side: locks(g, q.hair, (110, 46), [(119, low - 10, 5)], z=15, seed=15)


def rose(g, x, y, r, ramp, z): cx, cy = g.at(x, y); g.lump(z=z, tex=lambda a, e: 1.0 * math.sin(math.hypot(a - cx, e - cy) * 1.9 / g.k + math.atan2(e - cy, a - cx) * 2), flat=.9).ball(ramp, x, y, r)


def bouquet(g, x, y, z=34):
    dice = random.Random(9); [g.lump(z=z - 4 + i % 3, tex=fur(.6, i * 40, 5, 1.4)).limb(LEAFY, (x, y + 3, 3.4), (x + math.cos(i * .72) * 17, y + math.sin(i * .72) * 14 - 2, 1)) for i in range(9)]
    for i, (a, e, r) in enumerate(((-9, -3, 6), (8, -5, 6), (0, -10, 6), (-5, 5, 5.6), (6, 5, 5.6), (0, -2, 7), (-13, 5, 4.4), (13, 3, 4.4))): rose(g, x + a, y + e, r, ROSES[(0, 1, 2)[i % 3]] if i != 5 else ROSES[0], z + i % 4)
    [g.lump(z=z - 6).limb(LACE, (x - 1, y + 10, 2.4), (x + s * 5, y + 22, 2), (x + s * 3, y + 34, .8)) for s in (-1, 1)]; [g.lump(z=z + 6).ball(PALE, x + dice.uniform(-15, 15), y + dice.uniform(-13, 8), 1.2) for _ in range(12)]


def gown(g, q, near):
    """Satin with a sash in her own colour; near = where the near hand is: 'flowers' or a point."""
    fold = lambda x, y: .95 * math.sin((x - g.at(82, 0)[0]) / max(8, (y - g.at(0, 96)[1])) * 24) + .3 * math.sin(y * .09)
    g.lump(z=-3, tex=fold, flat=.5).slab(DRESS, [(68, 126), (96, 126), (108, 146), (126, 176), (134, 214), (22, 214), (34, 176), (54, 146)], rise=5)
    [g.lump(z=2 + i, tex=fold).slab(LACE, [(66 - i * 9, 146 + i * 21), (100 + i * 8, 146 + i * 21), (103 + i * 8, 152 + i * 21)] + [(103 + i * 8 - j * (40 + i * 18) / 8, 152 + i * 21 + (3 if j % 2 else 0)) for j in range(9)], rise=1.4) for i in range(3)]
    g.lump(z=-2, flat=.6, tex=lambda x, y: .4).ball(q.skin, 82, 107, 17, 9.5); g.lump(z=2, tex=lambda x, y: .22 * math.sin(x * .8 / g.k) * math.sin(y * .8 / g.k)).limb(DRESS, (82, 118, 12.6), (82, 122, 13), (82, 128, 12)); [g.lump(z=16).ball(LACE, 69 + i * 4.2, 108.5 + 3.4 * math.sin(i / 6 * math.pi), 2.6) for i in range(7)]
    g.lump(z=13).limb(q.accent, (69, 127, 3.2), (82, 129.5, 3.2), (95, 127, 3)); [g.lump(z=12, tex=fur(.5, 100, 8, 2)).limb(q.accent, (68, 128, 3.4), (60 + s * 5, 136 - s * 4, 5), (55 + s * 9, 150 - s * 10, 3)) for s in (0, 1)]; g.lump(z=15).ball(q.accent, 68, 128, 4)
    far, hand = ((102, 110, 6.6), (112, 126, 5), (108, 135, 4.6)), None; g.lump(z=0).limb(q.skin, *far); g.lump(z=3).ball(DRESS, 100, 109, 10, 9)
    if near == 'flowers': g.lump(z=24).limb(q.skin, (62, 113, 6.2), (68, 131, 5.4), (92, 139, 4.6)); g.lump(z=36).ball(q.skin, 97, 139, 5.4, 4.8); bouquet(g, 106, 126); g.lump(z=43).limb(q.skin, (98, 137, 2.4), (105, 138, 2)), g.lump(z=43).limb(q.skin, (97, 141, 2.4), (104, 142, 2))
    else: x, y = near; g.lump(z=24).limb(q.skin, (62, 113, 6.4), ((62 + x) / 2 - 3, max(y, 113) + 13, 5.6), (x, y, 4.8)); g.lump(z=27).ball(q.skin, x + 3, y - 1, 5.8, 5); [g.lump(z=30).limb(q.skin, (x + 4, y - 4 + i * 2.8, 2), (x + 12 - abs(i - 1), y - 5 + i * 3, 1.5)) for i in range(4)]
    g.lump(z=26, tex=lambda x, y: .8 * math.sin(math.atan2(y - g.at(0, 104)[1], x - g.at(62, 0)[0]) * 7)).ball(DRESS, 62, 111, 12, 10.4); g.lump(z=30).limb(LACE, (55, 119, 2.2), (62, 121, 2.4), (69, 118, 2.2)); [g.lump(z=20, gloss=.8).ball(PALE, 73.5 + i * 3.4, 99.5 + 3.4 * math.sin(i / 5 * math.pi), 1.5) for i in range(6)]


def suit(g, q, near):
    cloth = fur(.28, 70, 6, 1.4, 3); g.lump(z=0, tex=cloth, flat=.6).slab(NAVY, [(64, 103), (100, 103), (106, 122), (103, 150), (108, 214), (54, 214), (60, 150), (57, 122)], rise=6); g.lump(z=8).slab(PALE, [(77, 101), (95, 101), (93, 118), (88, 128), (80, 116)], rise=1.6)
    g.lump(z=9, tex=lambda x, y: .4 * math.sin((x + y) * 1.2 / g.k)).slab(q.accent, [(79, 121), (88, 127), (96, 119), (98, 150), (89, 156), (80, 150)], rise=1.8); [g.lump(z=16, gloss=.7).ball(GOLD, 88.5, 133 + i * 8, 1.7) for i in range(3)]
    g.lump(z=12, tex=cloth).slab(NAVY, [(66, 102), (77, 101), (82, 124), (78, 131), (66, 118)], rise=1.8); g.lump(z=12, tex=cloth).slab(NAVY, [(97, 101), (101, 104), (103, 116), (95, 128), (92, 120)], rise=1.8); [g.lump(z=14).limb(GOLD, a, b_) for a, b_ in (((77, 102, .8), (81.4, 123, .8)), ((81.4, 124, .8), (78, 131, .8)), ((96.6, 102, .7), (92.4, 120, .7)))]
    g.lump(z=15, tex=fur(.6, 90, 6, 2)).limb(PALE, (87, 104, 4.4), (88, 112, 5.2), (88, 120, 2.6)); g.lump(z=19, gloss=.8).ball(GOLD, 87.4, 106, 2.4); g.lump(z=13).limb(PALE, (74, 101, 3.2), (84, 104, 3.4), (96, 101, 3))
    x, y = (120, 137) if near == 'flowers' else near; g.lump(z=-2, tex=cloth).limb(NAVY, (102, 112, 8), (109, 128, 7), (113, 139, 5.6)); g.lump(z=0).ball(q.skin, 116, 141, 5.4)
    g.lump(z=22, tex=cloth).limb(NAVY, (61, 112, 10.6), ((61 + x) / 2 - 6, max(y, 116) + 13, 9), (x - 11, y + 1, 7.4)); g.lump(z=26).limb(PALE, (x - 9, y + 1, 6.4), (x - 5, y, 6)); g.lump(z=28, gloss=.8).ball(GOLD, x - 7, y + 3, 1.5); g.lump(z=27).ball(q.skin, x + 2, y - .6, 6.2, 5.6); [g.lump(z=31).limb(q.skin, (x + 4, y - 4 + i * 3, 2.3), (x + 12.6 - abs(i - 1), y - 5 + i * 3.2, 1.8)) for i in range(4)]
    [g.lump(z=16 + i % 2).limb(LEAFY, (70, 119, 2), (70 + (-6, 6, 1)[i], 119 + (4, 3, 8)[i], .8)) for i in range(3)]; rose(g, 70, 117, 5, ROSES[0], 18); rose(g, 74.5, 121, 3.4, ROSES[1], 18)


def garland(g, q):
    """Flowers across her hair, where the veil is pinned."""
    for i in range(9): t = i / 8; x, y = 49 + 58 * t, 36 - 21 * math.sin(math.pi * (.10 + .80 * t)) + 4 * t; [g.lump(z=29).limb(LEAFY, (x, y, 2), (x + s * 6, y - 4 - s, .8)) for s in (-1, 1)]; rose(g, x, y, (4.4, 5.4, 6)[min(i, 8 - i, 2)], ROSES[(1, 0, 2)[i % 3]], 31 + i % 2)


def paint_eye(g, q, x, y, w, h, side, shut, happy=True):
    """side -1 is the near eye, whose outer corner is on the left."""
    k = g.k; X, Y = g.c.turn(*g.at(x, y)); W, H = w * k / 2, h * k / 2; px = kit.im.load(); put = lambda a, e, col: 0 <= int(a) < kit.im.width and 0 <= int(e) < kit.im.height and px.__setitem__((int(a), int(e)), tuple(bytes.fromhex(col)) + (255,)); lash = '2a1220'
    if shut:
        for i in range(-round(W * 10), round(W * 10) + 1):
            u = i / (W * 10); e = Y + (H * .30 * (1 - u * u) if happy else H * .42 * (1 - u * u)) - H * .02
            for t in range(max(2, round(1.7 * k))): put(X + u * W * 1.15, e + t, lash)
        for i in range(3 if q.lady else 1):                               # lashes at the outer corner
            for t in range(round(3.4 * k)): put(X + side * (W * (1.08 - i * .30) + t * .8), Y + H * (.04 + i * .24) + t * .62 + 1, lash)
        return
    for j in range(math.ceil(H * 2) + 1):
        for i in range(math.ceil(W * 2) + 1):
            a, e = i - W, j - H; u, v = a / W, e / H
            if u * u + v * v > 1.02: continue
            col = 'fffaf4' if v > -.45 else 'd8c4d8'; ix, d = (a - W * .16) / (W * .80), 0; r = ix * ix + (v * 1.02) ** 2
            if r < .94: n = 1 + clip4((v + .75) * 2.6); col = q.eyes[n] if r < .72 else q.eyes[max(0, n - 1)]
            if (ix / .46) ** 2 + ((v + .04) / .46) ** 2 < 1: col = mix(q.eyes[0], '0c0410', .5)
            put(X + a, Y + e, col)
    for i in range(-round(W * 10), round(W * 10) + 1):                    # the upper lash line, thick and with a wing
        u = i / (W * 10); e = Y - H * math.sqrt(max(0, 1 - u * u * .94)); n = (2.4 if q.lady else 1.9) * k * (.55 + .45 * (u * side + 1) / 2)
        for t in range(max(1, round(n))): put(X + u * W * 1.10, e - t * .8 + .6, lash)
    if q.lady: [[put(X + side * (W * (1.0 - m * .22) + t * .85), Y - H * (.30 + m * .34) - t * .75, lash) for t in range(round((4.4 - m) * k))] for m in range(2)]
    s = max(2, round(2.4 * k))
    for a in range(s):
        for e in range(s): put(X - W * .30 + a, Y - H * .52 + e, 'ffffff')
    for a in range(max(1, s - 1)):
        for e in range(max(1, s - 1)): put(X + W * .42 + a - 1, Y + H * .40 + e - 1, mix(q.eyes[5], 'ffffff', .5))
    for i in range(round(W * 1.2)): put(X - W * .6 + i, Y + H * 1.0, mix(q.skin[1], lash, .3) if not q.mine else q.skin[1])


clip1 = lambda v: max(0.0, min(1.0, v))
clip4 = lambda v: max(0, min(4, int(v)))


def paint_face(g, q, shut, kiss):
    k = g.k; px = kit.im.load(); w, h = kit.im.size; T = lambda x, y: g.c.turn(*g.at(x, y))
    def line(pts, col, thick=1.3):
        for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
            n = max(2, round(math.hypot(x1 - x0, y1 - y0) * k * 1.6))
            for i in range(n + 1):
                a, e = T(x0 + (x1 - x0) * i / n, y0 + (y1 - y0) * i / n)
                for u in range(max(1, round(thick * k))):
                    for v_ in range(max(1, round(thick * k))):
                        if 0 <= int(a + u) < w and 0 <= int(e + v_) < h: px[int(a + u), int(e + v_)] = tuple(bytes.fromhex(col)) + (255,)
    skin = {tuple(bytes.fromhex(s)) for s in q.skin}
    def cheek(x, y, rx, ry):
        for j in range(-round(ry * k), round(ry * k) + 1):
            for i in range(-round(rx * k), round(rx * k) + 1):
                a, e = T(x, y); a, e = int(a + i), int(e + j)
                if (i / rx) ** 2 + (j / ry) ** 2 <= k * k and 0 <= a < w and 0 <= e < h and px[a, e][:3] in skin and px[a, e][:3] != tuple(bytes.fromhex(q.skin[0])): px[a, e] = tuple(bytes.fromhex(q.blush)) + (255,)
    if kiss:
        cheek(96, 85, 7, 3.8); paint_eye(g, q, 103, 74, 13, 14, -1, True, False); line([(96, 61), (103, 58.6), (110, 60)], q.brow, 1.5)
        return
    cheek(74, 87, 6.6, 3.8); cheek(109, 85, 3.6, 3); paint_eye(g, q, 83, 75, 14.5, 18, -1, shut); paint_eye(g, q, 107, 74, 10.5, 17, 1, shut)
    line([(74, 60), (81, 57.6), (89, 59)], q.brow, 1.4); line([(103, 58.6), (108, 57.2), (113, 59.4)], q.brow, 1.3); line([(100, 83), (101, 84)], q.skin[1], 1.2)
    if shut: line([(91, 89), (95, 92.4), (99, 91.6), (102, 88.4)], mix('6a1a2c', '000000', .1) if not q.mine else '641a2a', 1.4); line([(94, 93.4), (98, 93)], q.lip, 1.5)
    else: line([(92, 89.4), (96, 91.4), (101, 89)], '7a2434', 1.2); line([(95, 92.6), (98, 92.6)], q.lip, 1.0)


def person(q, close, frame):
    """One of the four large pictures."""
    kiss = close and frame == 1; g = Big(CW, CH, 1.52, 2, 34) if close else Big(MW, MH, 1.0, 10, 22); near = 'flowers' if not close else (122, 118) if q.lady else (126, 112)
    if close and frame == 0: near = (106, 120) if q.lady else (108, 134)
    (gown if q.lady else suit)(g, q, near); g.lump(z=-9 if q.lady else -16, tex=lambda x, y: -.5).limb(q.skin, (82, 90, 8.6), (82, 102, 8.8))
    g.tilt((7 if kiss else 3) if close else 0, 82, 98, 3 if kiss else 0, 0); hair_back(g, q, q.style, kiss)
    head = g.lump(z=0, flat=.30, soft=3, tex=lambda x, y: .55)
    if not kiss: head.ball(q.skin, 86, 69, 32.6, 29); head.ball(q.skin, 90, 80, 25, 19)
    else:
        # the same round head as in the other pictures, with nose, lips and chin growing out of its front
        head.ball(q.skin, 83, 67, 30.5, 28).ball(q.skin, 87, 80, 26, 18.6).ball(q.skin, 105.6, 90, 8.6, 7.4).limb(q.skin, (108, 66, 4.6), (112.4, 73, 4.2), (115.6, 77.6, 2.7)).ball(q.skin, 112, 86, 4, 4.4)
        g.lump(z=8).ball([q.lip] * 3 + [q.blush] * 3, 115.2, 84.6, 2.1, 1.6); g.lump(z=8).ball([q.lip] * 3 + [q.blush] * 3, 114.4, 88.2, 2.0, 1.7)
    if q.style not in ('long', 'wavy', 'bob', 'twin', 'curly'): g.lump(z=8).ball(q.skin, 56, 78, 6.4, 8.4); g.lump(z=13).ball([q.skin[1]] * 3 + [q.skin[2]] * 3, 57, 79, 2.6, 4.6)
    hair_front(g, q, q.style, kiss)
    if q.lady: garland(g, q)
    g.c.fire(); paint_face(g, q, frame == 1 and not close, kiss); return kit.im


def worn(kind):
    """Glasses or a patch, laid over any of the hero's four pictures."""
    sheet = Image.new('RGBA', SHEET)
    for i in range(4):
        close, kiss = i > 1, i == 3; g = Big(CW, CH, 1.52, 2, 34) if close else Big(MW, MH, 1.0, 10, 22); g.tilt((7 if kiss else 3) if close else 0, 82, 98, 3 if kiss else 0, 0); px = kit.im.load(); w = max(2, round(1.5 * g.k))
        def dab(x, y, col, n=w):
            X, Y = g.c.turn(*g.at(x, y)); [px.__setitem__((int(X + a), int(Y + e)), tuple(bytes.fromhex(col)) + (255,)) for a in range(n) for e in range(n) if 0 <= X + a < kit.im.width and 0 <= Y + e < kit.im.height]
        def line(x0, y0, x1, y1, col, n=w): m = round(math.hypot(x1 - x0, y1 - y0) * g.k * 1.5) + 1; [dab(x0 + (x1 - x0) * k / m, y0 + (y1 - y0) * k / m, col, n) for k in range(m + 1)]
        def rim(x, y, rx, ry): [dab(x + math.cos(k / 90 * math.pi) * rx, y + math.sin(k / 90 * math.pi) * ry, '4a2c30' if k % 180 > 20 else '8a5a48') for k in range(180)]; line(x - rx * .5, y - ry * .55, x - rx * .1, y - ry * .8, 'fff6ea', max(1, w - 1))
        if kind == 'glasses':
            if kiss: rim(103, 75, 9, 10); line(94, 74, 62, 73, '4a2c30')
            else: rim(83, 76, 10.4, 11.4); rim(107, 75, 7.6, 10.6); line(93.4, 74, 99.4, 74, '4a2c30'); line(72.6, 74, 60, 74, '4a2c30')
        else:
            x, y, rx, ry = (103, 74, 8.6, 9.6) if kiss else (107, 74.5, 7.6, 10.6)
            line(58, 52, x, y - ry + 2, '2a1c28'); line(x, y - ry + 2, 116, 56, '2a1c28')
            for a in range(-round(rx * 2), round(rx * 2) + 1):
                for e in range(-round(ry * 2), round(ry * 2) + 1):
                    u, v_ = a / 2 / rx, e / 2 / ry
                    if u * u + v_ * v_ <= 1: dab(x + a / 2, y + e / 2, '241826' if u + v_ > .5 else '4a3850' if u + v_ < -.7 else '34263a', max(1, w - 1))
        sheet.paste(kit.im, (i * MW if i < 2 else MW * 2 + (i - 2) * CW, 0))
    return sheet


def veil(close):
    """Tulle, pinned at the crown and falling behind her. Only the game lays it over the hair, so it can stay sheer."""
    size = (CW, CH) if close else (MW, MH); k, ox, oy = (1.52, 2, 34) if close else (1.0, 10, 22); im = Image.new('RGBA', size); px = im.load()
    for Y in range(size[1]):
        for X in range(size[0]):
            x, y = (X - ox) / k, (Y - oy) / k; t = (y - 16) / 190
            if t < 0: continue
            top = 17 + 23 * clip1((80 - x) / 40) ** 2.2 
            right = 82 - 12 * clip1((y - 40) / 40); left = 53 - 62 * clip1((y - 33) / 150) ** .56 + 2.4 * math.sin(y * .10)
            if not left <= x <= right or y < top: continue
            u = (x - left) / max(1, right - left); fold = math.sin(u * 17 + noise(u * 3, y * .02, 2) * 3); a = (78 + 60 * max(0, fold)) * min(1, (1 - u) * 1.7) + (92 if x - left < 1.8 else 0) + (50 if y - top < 1.6 else 0) * (1 - u)
            if x - left < 6 and (int(y) // 3 + int(x)) % 3 == 0: a += 50
            px[X, Y] = (255, 250, 252, min(236, int(a) // 14 * 14))
    return im


# ---- the ring: two hands, modelled in hands.py; every person has the same bones, only the colours differ ------------------------
COLUMNS = {'take': 6, 'give': 5}                                         # frames in a row; `take` goes on with the ring on the finger


def _half(q): return [q[i // 2] if i % 2 == 0 else mix(q[i // 2], q[i // 2 + 1], .5) for i in range(11)]
def _nails(q): return [mix(q[2], 'd8706c', .35), mix(q[3], 'f0908c', .35), mix(q[4], 'ffb0a8', .35), mix(q[5], 'ffe0d8', .5), mix(q[5], 'ffffff', .55)]


SKIN11_ = [SKIN_[k // 2] if k % 2 == 0 else tint('skin', k, [_half(q)[k] for q in SKINS]) for k in range(11)]; NAILS_ = [tint('skin', k, [_nails(q)[k] for q in SKINS]) for k in range(5)]
STONE = '4a6aa8 6896d4 9cd6fa c4ecff ecfaff ffffff'.split()


def modelled(job): kind, lady, frame = job; return job, hands.render(kind, lady, frame)


def coloured(q, pixels, w, h):
    paints = {'skin': SKIN11_ if q.mine else _half(q.skin), 'nail': NAILS_ if q.mine else _nails(q.skin), 'pearl': PALE, 'cuff': PALE, 'gold': GOLD, 'stone': STONE, 'lace': LACE, 'dress': DRESS, 'coat': NAVY, 'ribbon': q.accent}
    im = Image.new('RGBA', (w, h)); px = im.load()
    for p, (what, tone) in pixels.items(): px[p] = tuple(bytes.fromhex(paints[what][tone])) + (255,)
    return coded(im)


def make_hands():
    """One picture for each person: all frames of the hand, row after row."""
    n = hands.FRAMES
    with Pool(4) as pool: model = dict(pool.map(modelled, [(k, l, f) for l in (1, 0) for k in ('take', 'worn', 'give') for f in range(n)], chunksize=1))
    people = [('take_' + who, 'take', Look(*q)) for who, q in SPOUSES.items()] + [('give_' + 'gd'[l], 'give', Look(0, 'b0582c', 'short', '3f9a5e', '2f5f8f', l, True)) for l in (0, 1)]
    for name, kind, q in people:
        _, _, w, h = hands.BOX[kind]; frames = [model[k, int(q.lady), f] for k in (('take', 'worn') if kind == 'take' else ('give',)) for f in range(n)]; per = COLUMNS[kind]; sheet = Image.new('RGBA', (per * w, -(-len(frames) // per) * h))
        for i, pixels in enumerate(frames): sheet.paste(coloured(q, pixels, w, h), (i % per * w, i // per * h))
        sheet.save(os.path.join(OUT, name + '.png'), optimize=True)
    for front in (True, False): coloured(Look(*SPOUSES['puri']), hands.render_ring(front), 60, 60).save(os.path.join(OUT, f'ring_{"front" if front else "back"}.png'))


def coded(im):
    """The finishing light on every plain colour; the player's own colours become numbers."""
    out = im.copy(); px = out.load()
    for y in range(im.height):
        for x in range(im.width):
            p = px[x, y]
            if not p[3]: px[x, y] = (0, 0, 0, 0); continue
            n = stand_in.get(p[:3]); px[x, y] = (*finish.grade(p[:3]), 255) if n is None else (n % 256, n // 256, 0, 254)
    return out


def paint(job):
    name, args = job; q = Look(*args); sheet = Image.new('RGBA', SHEET)
    for i in range(4): im = coded(person(q, i > 1, i % 2)); sheet.paste(im, (i * MW if i < 2 else MW * 2 + (i - 2) * CW, 0))
    sheet.save(os.path.join(OUT, name + '.png'), optimize=True); return name


def jobs():
    out = [(f'hero_{i}{"gd"[lady]}', (0, 'b0582c', cut, '4a7ac0' if lady else '3f9a5e', '2f5f8f', lady, True)) for i, cut in enumerate(merchant.CUTS) for lady in (0, 1)]
    return out + [('npc_' + n, q) for n, q in SPOUSES.items()]


def make_couple(only=None):
    os.makedirs(OUT, exist_ok=True); veil(False).save(os.path.join(OUT, 'veil_stand.png'), optimize=True); veil(True).save(os.path.join(OUT, 'veil_close.png'), optimize=True)
    [worn(k).save(os.path.join(OUT, k + '.png'), optimize=True) for k in ('glasses', 'patch')]
    open(os.path.join(OUT, 'Dyes.txt'), 'w').write('\n'.join(kind + ' ' + ' '.join(q) for kind, q in numbers) + '\n' + '\n'.join(f'who {n} {q[5]}' for n, q in SPOUSES.items()) + '\n')
    if not only or 'hands' in only: make_hands()
    with Pool(4) as pool: return pool.map(paint, [j for j in jobs() if not only or j[0] in only], chunksize=1)


if __name__ == '__main__':
    import sys
    print(make_couple(sys.argv[1:]))
