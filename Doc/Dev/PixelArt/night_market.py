"""The night market of Amberlake: a street of lanterns between the old houses, and nine stalls of which no two are alike. The keepers are of the same
kind as the Burrowfolk of Plumhollow and the merfolk of Pearlmere. A stage is 640 x 360 dots; a stall stands on its own foot.
    python3 night_market.py [out.png]    a look at the street with its stalls
    python3 night_market.py pack         writes NightMarket.png/.txt"""
import math, os, random, sys
from concurrent.futures import ProcessPoolExecutor
from PIL import Image, ImageDraw
import kit, longblue, vista as v
from clay import noise
from hollow import AMBER, BLUE, BLUE as SEA_, DARKWOOD, GILT, GLOW, GREY, JADE, LEAF, MARBLE, PLUM, RED, ROSE, WHITE, beam, blossom, brackets, column, hexa, lantern, lattice, moon, paper, plaque, put, roof
from kit import b, l, mix, o, poly
from story import small
from vista import clip, hx, lerp
from voyage import cut, lay

W, H = 640, 360
SW, SH, G, CX = 150, 178, 170, 75                            # the room of one stall, its ground and its middle
parts = {}
_goods = {}


def keep(name, im=None, px=None, py=None): im = im or kit.im; parts[name] = (im, im.width / 2 if px is None else px, im.height if py is None else py, False)


def on(im): kit.im = im; kit.d = ImageDraw.Draw(im); return im.load()


def goods(name):
    if not _goods:
        for s in ('World', 'Farlight', 'LanternFair', 'LongBlueCatch', 'PearlThings'): _goods.update({k: a[0] for k, a in cut(s).items() if k.startswith(('i_', 'furn_', 'crop_'))})
    return _goods[name]


def set_(name, x, g, z=1.0, flip=False):
    """A thing on the counter: x its middle, g where it stands."""
    p = goods(name); p = p.crop(p.getbbox()); p = small(p, z) if z != 1 else p; p = p.transpose(Image.FLIP_LEFT_RIGHT) if flip else p; kit.im.alpha_composite(p, (round(x - p.width / 2), round(g - p.height)))


# ---- who stands behind the counter -----------------------------------------------------------------------------------------------------------------------
def folk_(name):
    """The keepers as they are drawn for their towns, before the game makes them small."""
    import hollow_folk as h
    KEEP = dict(
        sela=dict(skin=1, hair='6a3a24', style='', base='long', robe='4f9a4a', cut='jacket', trim='f8e8b0', hat='dou', hatc='d85a86', apron='f6efe0', lady=True, item='basket', legs='3a5a3a', eyes='3f7a3a'),
        bram=dict(skin=3, hair='3a2c30', style='', base='bald', robe='7a3a2c', cut='jacket', trim='e8b040', hat='goggles', apron='5a3a30', item='mallet', beard='4a3434', wide=3, legs='33334a', eyes='5a3a28'),
        odette=dict(skin=1, hair='2c2028', style='twobuns', base='bun', robe='d8402f', cut='jacket', trim='f8d060', apron='fff4dc', item='ladle', lady=True, wide=1, legs='5a2430', eyes='7a4a28'),
        iris=dict(skin=0, hair='e8c878', style='loops', base='long', robe='8a5ac0', cut='dress', trim='fbe0f0', sash='f2b0c8', inner='f0e4fa', hat='plum', shawl='d8c0f0', lady=True, item=None, eyes='6a4aa0'),
        moth=dict(skin=0, hair='e0d8ec', style='highbun', base='wavy', robe='3a2a5a', cut='robe', trim='c8a0f0', sash='c8a050', inner='e0d4f4', hat='pin', shawl='7a6aa0', lady=True, item='lantern', eyes='9a6ad0'),
        rook=dict(skin=2, hair='d8d4d8', style='', base='short', robe='343a58', cut='gown', trim='c8ccd8', sash='c8a050', hat='scholar', hatc='22263c', beard='f0ece8', long_beard=True, item='papers', eyes='4a5a7a'),
        mask=dict(skin=2, hair='1c1430', style='', base='long', robe='2a2048', cut='robe', trim='c8a040', sash='7a2c5a', inner='4a3a70', hat='hood', hatc='3a2c60', shawl='241a40', wide=2, item=None, eyes='c8a040'))
    kit.parts.clear(); h.burrow(name, frames=(0,), shadow=False, **KEEP[name]); p = kit.parts[f'hf_{name}-0']; return p[0].copy(), p[1], p[2]


def sea_(name):
    """The two who came up the river from Pearlmere."""
    import merfolk as m
    KEEP = dict(finn=dict(skin=2, hair='2f6f9a', tips='7ad0e0', style='part', eyes='2f8fc8', top='f4ecd8', col='2f8ab0', end='7ad0d8', fin='58c0c8', rim='e0fff4', hat=m.sailor, lady=False, scarf='f07850'),
                caspian=dict(skin=1, hair='c87a34', tips='f8c870', style='loose', eyes='2f9a7a', top='f8ecd0', col='3a9a7a', end='a0e0a0', fin='70cc98', rim='f4fcc8', hat=m.ribbon, lady=False, scarf='4a7ac0'))
    kit.parts.clear(); m.mer(name, **KEEP[name]); return [(lambda p: (p[0].copy(), p[1], p[2]))(kit.parts[f'mer_{name}-{i}']) for i in (0, 1, 3, 4)]


# ---- a stall ------------------------------------------------------------------------------------------------------------------------------------------------
def back(who, tone_, y0=74, y1=140, half=44):
    """The warm room behind the keeper."""
    px = kit.im.load(); R = v.ramp(tone_)
    for y in range(y0, y1):
        for x in range(CX - half, CX + half):
            u, w = (x + .5 - CX) / half, (y - y0) / (y1 - y0); k = 3.5 - 2.6 * math.hypot(u * .9, (w - .42) * 1.1) + (noise(x / 4, y / 3, who) - .5) * .7 - (.8 if x % 11 == 0 else 0); px[x, y] = R[int(clip(k, 0, 4.99))][:3] + (255,)


def counter(R, cloth, trim, top=G - 38, half=50, pattern=None):
    """The bench: a board of polished wood, below it carved panels and a cloth with the sign of the house."""
    x0 = CX - half; b(x0 + 3, top + 6, half * 2 - 6, G - top - 8, R[1])
    for i in range(5):
        a = x0 + 5 + i * (half * 2 - 10) // 5; w = (half * 2 - 10) // 5 - 2; b(a, top + 8, w, G - top - 14, R[2]); b(a, top + 8, w, 1, R[4]); b(a, top + 8, 1, G - top - 14, R[3]); b(a + 3, top + 12, w - 6, G - top - 22, R[1]); b(a + 3, top + 12, w - 6, 1, R[0]); o(a + w / 2, (top + G) / 2 + 1, 2, 2, GILT[3])
    b(x0, G - 6, half * 2, 4, R[3]); b(x0, G - 6, half * 2, 1, R[5]); b(x0, G - 2, half * 2, 2, R[0]); [b(CX + s * (half - 4) - 4, G - 3, 8, 4, GILT[2]) or b(CX + s * (half - 4) - 4, G - 3, 8, 1, GILT[4]) for s in (-1, 1)]
    C = cloth; w = half - 16
    for y in range(top + 5, G - 10):                          # the cloth over the front, in folds, its hem in points
        for x in range(CX - w, CX + w):
            hem = G - 13 - abs((x - CX) % 12 - 6) * .7
            if y > hem: continue
            k = 2.6 + 1.1 * math.sin((x - CX) * .62) * (.3 + (y - top) / 40) - (y - top) * .02; put(x, y, GILT[4 if x < CX else 3] if y > hem - 2 else trim if y in (top + 9, top + 10) else hexa(C, k))
    if pattern: pattern(CX, (top + G) // 2 + 1)
    b(x0 - 3, top, half * 2 + 6, 6, R[3]); b(x0 - 3, top, half * 2 + 6, 1, R[6]); b(x0 - 3, top + 1, half * 2 + 6, 1, R[5]); b(x0 - 3, top + 5, half * 2 + 6, 1, R[0]); b(x0 - 3, top + 4, half * 2 + 6, 1, GILT[3])


def posts(ramp, half=46, top=70): [column(CX + s * half, top, G, 6, ramp) for s in (-1, 1)]


def lamps(col=RED, half=60, y=84, r=7): [lantern(CX + s * half, y, r, col) for s in (-1, 1)]


def finish(im):
    """A soft dark line round everything, and light from the lanterns on the wood."""
    on(im); kit.outline('160a1c'); return kit.im


def crates(x, g, w=20, h=13, R=DARKWOOD):
    b(x - w // 2, g - h, w, h, R[3]); b(x - w // 2, g - h, w, 1, R[6]); [b(x - w // 2, g - h + i, w, 1, R[1]) for i in range(4, h, 4)]; b(x - w // 2, g - h, 2, h, R[4]); b(x + w // 2 - 2, g - h, 2, h, R[2]); b(x - w // 2, g - 1, w, 1, R[0])


def basket(x, g, names, w=22):
    """A round basket filled to the brim."""
    for i, n in enumerate(names): set_(n, x + (i - (len(names) - 1) / 2) * w / max(2, len(names)) * 1.0, g - 5 + (i % 2), .72, i % 2)
    for j in range(8): h_ = w / 2 - abs(j - 2) * .5; b(round(x - h_), g - 8 + j, round(h_ * 2), 1, ('e0b86a', 'c8944a', 'e0b86a', 'a87238')[(j) % 4] if j else 'f4d890'); [b(round(x - h_ + i), g - 8 + j, 1, 1, '7a4a28') for i in range((j % 2) * 2, round(h_ * 2), 4)]


def bottle(x, g, c, h=12, w=6):
    R = [mix('10183a', c, .4), mix('30305a', c, .8), c, mix(c, 'ffffff', .4), 'ffffff']; o(x, g - w * .55, w * .62, w * .55, R[0]); o(x, g - w * .55, w * .62 - 1, w * .55 - 1, R[2]); b(round(x - 1), g - h, 3, h - w + 1, R[1]); b(round(x), g - h, 1, h - w, R[3]); b(round(x - 1), g - h - 1, 3, 2, 'b07a4a'); b(round(x - w * .3), round(g - w * .8), 1, 2, R[4])


def stall(who):
    person = folk_(('sela', 'bram', 'odette', None, 'iris', None, 'moth', 'rook', 'mask')[who]) if who not in (3, 5) else sea_('finn' if who == 3 else 'caspian')
    for f in range(4): shop(who, person, f)


def shop(who, person, f):
    """One of four moments: the keeper breathes, steam climbs, water moves."""
    random.seed(who); kit.begin(SW, SH); im = kit.im; q = random.Random(who); top = G - 38; turn = f * math.pi / 2; bob = f == 2
    def keeper(x=CX, g=top + 5): p, px, py = person[f] if isinstance(person, list) else person; im.alpha_composite(p, (round(x - px), round(g - py) + (0 if isinstance(person, list) else bob)))
    if who == 0:                                              # Sela: what grows at night, under a roof on which gourds climb
        back(who, '1c2a20 2c4a2c 4a7038 8a9a48 e0c860'); [b(CX - 42, y, 84, 2, DARKWOOD[4]) or b(CX - 42, y + 2, 84, 1, DARKWOOD[1]) for y in (100,)]; [set_(n, CX - 36 + i * 9, 100, .6) for i, n in enumerate(('i_Nightbell', 'i_StarMelon', 'i_Nightbell'))]; [set_(n, CX + 18 + i * 9, 100, .6) for i, n in enumerate(('i_SaffronLily', 'i_Frostberry', 'i_SaffronLily'))]
        keeper(CX, top + 1); posts(LEAF[1:] + ['f0f4b0']); counter(DARKWOOD, JADE, GILT[4], pattern=lambda x, y: (o(x, y, 7, 7, JADE[1]), blossom(x, y, 6)))
        basket(CX - 36, top + 3, ('i_Grape', 'i_Grape', 'i_Grape')); basket(CX - 15, top + 4, ('i_Lettuce', 'i_Lettuce')); basket(CX + 15, top + 4, ('i_Tomato', 'i_Tomato', 'i_Tomato')); basket(CX + 36, top + 3, ('i_StarMelon', 'i_StarMelon'))
        t = roof(CX, 72, 134, 40, 'jade', crest='gourd'); lamps(AMBER)
        for i in range(26):                                   # the vine
            x = CX - 60 + i * 4.8; y = 46 + 9 * math.sin(i * .9) + abs(i - 13) * .9; o(x, y, 3.2, 2.4, LEAF[3 + i % 2]); o(x - 1, y - 1, 1.6, 1.1, LEAF[5]); i % 6 == 2 and (o(x + 1, y + 6, 3.4, 4.2, 'c8882c'), o(x, y + 5, 2, 2.6, 'f2bd4e'), o(x + 1, y + 1.6, 1.8, 1.8, 'd8a040')); i % 6 == 5 and blossom(x, y + 1, 3, ('f0e0f8', 'ffffff'), GILT[4])
        crates(CX - 62, G, 20, 14); [set_('i_Carrot' if 'i_Carrot' in _goods else 'i_Tomato', CX - 67 + i * 5, G - 11, .62) for i in range(3)]; crates(CX + 62, G, 20, 14); [set_('i_Grape', CX + 57 + i * 5, G - 11, .62) for i in range(3)]
    if who == 1:                                              # Bram: ore and iron, a forge glows behind him
        back(who, '1c1420 3a2028 6a3428 b4561c f6b444'); o(CX + 26, 112, 13, 13, DARKWOOD[1]); o(CX + 26, 113, 10, 10, GLOW[0]); [o(CX + 26 + e, 116 - k * 2, 7 - k * 1.6, 7 - k * 1.4, GLOW[1 + k]) for k, e in enumerate((0, 1, -1, 0))]
        for i, (x, y) in enumerate(((-38, 86), (-30, 84), (-22, 87))): b(CX + x, y, 1, 10, GREY[5]); b(CX + x - 3 + i, y + 9, 7 - i, 5, GREY[4 + i % 2]); b(CX + x - 3 + i, y + 9, 7 - i, 1, 'ffffff')
        keeper(CX - 4); posts(GREY); counter(('14141e', '262a3a', '3a4256', '5a6782', '8290a4', 'b2bfc6', 'e8eef0'), RED, GILT[4], pattern=lambda x, y: (poly([(x - 7, y - 3), (x + 7, y - 3), (x + 4, y), (x + 2, y + 3), (x + 5, y + 6), (x - 5, y + 6), (x - 2, y + 3), (x - 4, y)], GILT[1]), poly([(x - 6, y - 4), (x + 6, y - 4), (x + 3, y - 1), (x + 1, y + 2), (x + 4, y + 5), (x - 4, y + 5), (x - 1, y + 2), (x - 3, y - 1)], GILT[4])))
        crates(CX - 34, top + 1, 26, 8, GREY); [set_(n, CX - 41 + i * 7, top - 4, .74) for i, n in enumerate(('i_SilverOre', 'i_Crystal', 'i_SilverOre'))]; set_('i_IronBar', CX + 18, top + 1, .9); set_('i_IronBar', CX + 24, top - 6, .9); set_('i_Whetstone', CX + 40, top + 1, .86)
        roof(CX, 72, 134, 38, 'grey', crest='pearl'); b(CX + 22, 12, 12, 26, GREY[1]); b(CX + 22, 12, 3, 26, GREY[3]); b(CX + 20, 10, 16, 4, GREY[3]); b(CX + 20, 10, 16, 1, GREY[5]); [put(CX + 23 + (i * 5 + f * 3) % 11, 9 - (i * 4 + f * 2) % 9, ('ffdc7c', 'f6a03c')[i % 2]) for i in range(5)]
        lamps(RED); [set_('i_Stone' if 'i_Stone' in _goods else 'i_SilverOre', CX + s * 62 + a, G - e, .8) for s in (-1, 1) for a, e in ((-6, 0), (6, 0), (0, 8))]
    if who == 2:                                              # Odette: the kitchen that never closes
        back(who, '2c1018 5a1c20 963428 e0762c ffdc7c'); [b(CX - 42 + i * 14, 78, 11, 24, RED[3 if i % 2 else 2]) or b(CX - 42 + i * 14, 78, 11, 1, RED[5]) or b(CX - 42 + i * 14, 100, 11, 2, GILT[3]) or [b(CX - 39 + i * 14, 83 + j * 5, 5 - j % 2 * 2, 1, GILT[4]) for j in range(3)] for i in range(6) if i not in (2, 3)]
        keeper(CX + 1, top + 2); posts(RED); counter(RED, AMBER, RED[1], pattern=lambda x, y: (o(x, y + 1, 8, 5, WHITE[5]), o(x, y - 1, 7, 2.4, 'e08a3c'), [l([(x - 3 + i * 3, y - 5), (x - 2 + i * 3, y - 7), (x - 3 + i * 3, y - 9)], WHITE[6], 1) for i in range(3)]))
        for i in range(4): y = top + 1 - i * 7; b(CX - 47, y - 7, 25, 6, 'c89a58'); b(CX - 47, y - 7, 25, 1, 'f4d090'); b(CX - 47, y - 2, 25, 1, '7a4a28'); [b(CX - 45 + k * 4, y - 6, 1, 4, 'a87238') for k in range(6)]
        [o(CX - 42 + i * 7, top - 28, 3.6, 2.8, 'fffaf0') for i in range(3)]; o(CX + 34, top - 5, 13, 8, '1c1a28'); o(CX + 34, top - 6, 12, 6.6, '3a3a50'); o(CX + 34, top - 10, 12, 3.4, '14121c'); o(CX + 34, top - 10, 10, 2.4, 'd8702c'); [o(CX + 28 + i * 6, top - 10, 1.8, 1.2, c) for i, c in enumerate(('ffe08a', '8ad070', 'fff0d0'))]
        set_('i_LanternCake', CX + 15, top + 3, .62); set_('i_MidnightDumplings', CX - 15, top + 3, .62)
        for x0, y0 in ((CX - 34, 98), (CX + 34, 114)): [o(x0 + 3 * math.sin((k - f / 2) * .55), y0 - (k + f / 2) * 2.1, 1.6 + k * .13, 1.4 + k * .1, 'fff0e0') for k in range(0, 13, 2)]
        roof(CX, 72, 136, 40, 'rose', crest='plum'); lamps(RED, 60, 84, 8); [lantern(CX + s * 40, 80, 5, AMBER) for s in (-1, 1)]
    if who == 3:                                              # Finn: his bench is a tank, because he has to stay wet
        back(who, '0c1c3c 143a5c 1e6480 3aa0a8 a0f0d8'); [l([(CX - 44, 80 + i * 8), (CX - 20, 88 + i * 8), (CX + 6, 82 + i * 8)], '2a7a8a', 1) for i in range(3)]; [set_(n, x, 104, .8) for n, x in (('i_sea_seahorse', CX - 34), ('i_sea_nautilus', CX + 34))]
        keeper(CX, top + 14); posts(SEA_); x0, x1, y0 = CX - 50, CX + 50, top; px = kit.im.load()
        for y in range(y0 + 5, G - 5):                        # water with a light in it
            for x in range(x0 + 2, x1 - 2):
                k = noise(x / 9 + .4 * math.sin(y * .5 + turn), y / 3.4 + .22 * math.sin(turn), 6); c = v.ramp('124a7c 1e78a4 38a8c4 78dcd8 d0fff0')[int(clip(1.7 - (y - y0) / 22 + (k - .5) * 1.9 + (.9 if k > .66 else 0), 0, 4.99))][:3]; p = px[x, y]; px[x, y] = lerp(p[:3], c, .62)[:3] + (255,) if p[3] else c + (255,)
        for n, x, y, z in (('i_sea_betta', CX - 34, G - 16, .8), ('i_sea_sardine', CX + 32, G - 20, .8), ('i_sea_shrimp', CX + 38, G - 7, .7), ('i_sea_crab', CX - 38, G - 6, .7), ('i_sea_jelly', CX + 14, G - 9, .7)): set_(n, x + round(1.4 * math.sin(turn + x)), y + (f == 1 and n != 'i_sea_crab'), z)
        [o(CX - 44 + (i * 37) % 88, G - 9 - (i * 13 + f * 6) % 24, 1.2, 1.2, 'e0fff8') for i in range(12)]; [o(x0 + 8 + i * 9, G - 6, 5, 2.4, ('e8d8a0', 'f8ecc0')[i % 2]) for i in range(10)]
        for a, c in ((y0, GILT[5]), (y0 + 1, GILT[4]), (y0 + 2, GILT[3]), (y0 + 3, GILT[1])): b(x0 - 3, a, x1 - x0 + 6, 1, c)
        b(x0 - 1, y0 + 4, 3, G - y0 - 6, GILT[3]); b(x1 - 2, y0 + 4, 3, G - y0 - 6, GILT[2]); b(x0 - 2, G - 5, x1 - x0 + 4, 5, GILT[2]); b(x0 - 2, G - 5, x1 - x0 + 4, 1, GILT[5]); [l([(x0 + 10 + i * 40, y0 + 6), (x0 + 5 + i * 40, y0 + 22)], 'f0fffc', 1) for i in range(3)]
        for x, n in ((CX - 38, 'i_CatchFishRare'), (CX - 20, 'i_TideLure'), (CX + 36, 'i_sea_oyster')): n in _goods and set_(n, x, y0 + 1, .86)
        roof(CX, 72, 134, 38, 'blue', crest='pearl'); lamps(BLUE)
        import lantern_coach as c; [c.koi(CX + 44, 22 + i * 13, i * 1.3 + turn, 30, 7, R) for i, R in enumerate((RED, BLUE))]; b(CX + 42, 8, 2, 40, DARKWOOD[3])
    if who == 4:                                              # Iris: scents and draughts under wisteria
        back(who, '1c1238 3a2060 6a3c90 b070c0 f8c8f0')
        for y in (90, 104): b(CX - 43, y, 86, 2, GILT[2]); b(CX - 43, y, 86, 1, GILT[4]); [bottle(CX - 38 + i * 9, y, ('58b8e8', 'e87ab8', '8ad870', 'f8c040', 'b080f0', 'f07850', '60e0c0', 'e8e0ff', 'e85a7a')[(i + y) % 9], 9 + (i * 5) % 4, 5) for i in range(9) if not 2 < i < 6]
        keeper(CX); posts(PLUM); counter(PLUM, PLUM[1:] + ['ffffff'], GILT[4], pattern=lambda x, y: (poly([(x - 5, y + 7), (x + 5, y + 7), (x + 7, y + 1), (x + 2, y - 3), (x + 2, y - 7), (x - 2, y - 7), (x - 2, y - 3), (x - 7, y + 1)], GILT[4]), o(x, y + 3, 4.4, 3.4, 'f29ab2')))
        [bottle(CX - 44 + i * 9, top + 1, c, 15 - i % 2 * 3, 8) for i, c in enumerate(('58b8e8', 'e87ab8', 'f8c040'))]; set_('i_DewTonic', CX + 20, top + 1, .9); set_('i_IronskinDraught', CX + 34, top + 1, .9); set_('i_BottledRain', CX + 46, top + 1, .8); [blossom(CX - 14 + i * 7, top - 2 - i % 2 * 2, 4, (('8a5ac0', 'd8b0f8'), ('d0587c', 'ffc4cf'))[i % 2], GILT[4]) for i in range(4)]
        roof(CX, 72, 134, 40, 'plum', crest='plum'); lamps(PLUM)
        for i in range(13):                                   # wisteria from the eaves
            x = CX - 54 + i * 9; n = 5 + (i * 7) % 5
            for j in range(n): r = 3.2 * (1 - j / n) + 1; o(x + math.sin(j + i) * .8 + j * .16 * math.sin(turn + i * .5), 75 + j * 3, r, 2, ('7a4ab0', 'a878d8', 'd8b0f8')[(i + j) % 3]); j % 2 or b(round(x - 1), 74 + j * 3, 1, 1, 'fff0ff')
    if who == 5:                                              # Caspian: he builds the town he dreams of, piece by piece
        back(who, '241a1c 4a2c20 8a5428 d8944a ffe8a0'); T = cut('HollowTown'); [lay(im, T[n], x, 105, .15) for n, x in (('h_pagoda', CX - 32), ('h_mansion', CX + 32))]; b(CX - 43, 105, 26, 2, DARKWOOD[5]); b(CX + 17, 105, 28, 2, DARKWOOD[5])
        keeper(CX, top + 12); posts(AMBER); counter(DARKWOOD, BLUE, GILT[4], pattern=lambda x, y: (poly([(x - 9, y - 1), (x, y - 8), (x + 9, y - 1)], GILT[4]), b(x - 6, y - 1, 12, 8, GILT[3]), b(x - 2, y + 2, 4, 5, BLUE[1]), [l([(x - 9 + i * 6, y + 9), (x - 6 + i * 6, y + 7), (x - 3 + i * 6, y + 9)], BLUE[5], 1) for i in range(3)]))
        for y in range(8): h_ = 25 - y * .5; b(round(CX - h_), top - 7 + y, round(h_ * 2), 1, ('f4d090', 'c37e55', 'c37e55', 'e0b878', '9c5744', '9c5744', '74393a', '74393a')[y])          # the tub he sits in
        [b(CX - 22 + i * 7, top - 6, 1, 7, '74393a') for i in range(7)]; [o(CX - 18 + i * 12, top - 7, 5, 1.6, ('78dcd8', 'd0fff0')[i % 2]) for i in range(4)]
        set_('furn_FAIR_02', CX - 40, top + 1, .74); set_('furn_FAIR_06', CX + 40, top + 1, .66); roof(CX, 72, 136, 40, 'amber', crest='gourd'); lamps(AMBER); set_('furn_FAIR_01', CX - 64, G, .9); set_('furn_FAIR_08', CX + 65, G, .9)
    if who == 6:                                              # Moth: things that were lost, and light that stays with her
        back(who, '0c0a20 1c1840 342c68 6a5aa8 c8b8ff'); [o(CX + a, 80 + e, 1, 1, 'fffbe0') for a, e in ((-38, 6), (-30, 14), (-20, 4), (22, 8), (36, 5), (30, 18), (-40, 24), (40, 26))]; kit.d.arc((CX - 27, 72, CX + 27, 126), 0, 360, fill='#' + GILT[3], width=2)
        keeper(CX); posts(('0c0a20', '1c1840', '342c68', '5a4a98', '8a78c8', 'c8b8ff', 'ffffff')); counter(('0c0a20', '1a1638', '2a2454', '40367a', '6a5aa8', 'a898e0', 'e8e0ff'), PLUM, GILT[4], pattern=lambda x, y: ([(poly([(x, y), (x + s * 10, y - 7), (x + s * 9, y + 1), (x + s * 5, y + 6)], GILT[4]), o(x + s * 6, y - 2, 1.6, 1.6, PLUM[1])) for s in (-1, 1)], b(x - 1, y - 5, 2, 10, GILT[1])))
        set_('i_Crystal', CX - 40, top + 1, 1.0); set_('i_Crystal', CX - 28, top + 2, .8); set_('i_AurethianTile', CX + 24, top + 1, .86); set_('i_InscriptionShard', CX + 40, top + 1, .9); roof(CX, 72, 134, 38, ('0c0a20', '1a1a48', '2c2c70', '4648a0', '7078c8', 'a8b0ec', 'e8ecff'), crest='pearl'); lamps(PLUM)
        for i, (x, y) in enumerate(((22, 40), (128, 34), (36, 14), (112, 12), (14, 66), (138, 70))): y += round(1.6 * math.sin(turn + i)); wing = (6, 4, 2, 4)[(f + i) % 4]; c = ('f8e0a0', 'd8c8ff')[i % 2]; [poly([(x, y), (x + s * wing, y - 5), (x + s * (wing + 1), y), (x + s * wing / 2, y + 4)], c) for s in (-1, 1)]; b(x, y - 2, 1, 6, '4a3a6a'); wing > 2 and [o(x + s * (wing - 2), y - 1, 1, 1, 'b05a90') for s in (-1, 1)]
    if who == 7:                                              # Rook: news and weather, and somebody black who hears everything
        back(who, '181420 34282c 5c443c a87c50 f4d8a0'); [(b(CX - 42 + i * 13, 80, 11, 17, 'e8dcc0' if i % 2 else 'f8f0d8'), b(CX - 42 + i * 13, 80, 11, 1, 'ffffff'), b(CX - 40 + i * 13, 83, 7, 2, '3a3040'), [b(CX - 40 + i * 13, 87 + j * 2, 7 - j % 2 * 2, 1, '9a8a78') for j in range(4)], b(CX - 37 + i * 13, 78, 1, 3, 'c0392b')) for i in range(7) if i not in (2, 3, 4)]
        l([(CX - 44, 79), (CX, 82), (CX + 44, 79)], '6a4a38', 1); keeper(CX); posts(GREY); counter(GREY, BLUE, GILT[4], pattern=lambda x, y: (o(x, y, 8, 8, GILT[3]), o(x, y, 6, 6, BLUE[1]), poly([(x, y - 6), (x + 2, y), (x, y + 6), (x - 2, y)], 'fffbe0'), b(x - 5, y, 11, 1, GILT[5])))
        for i in range(5): b(CX - 48, top - 3 * i - 2, 26 - i % 2 * 2, 3, 'f8f0d8' if i % 2 else 'dccfae'); b(CX - 48, top - 3 * i - 2, 26 - i % 2 * 2, 1, 'fffbe8')
        b(CX - 45, top - 18, 18, 3, 'c0392b'); o(CX + 34, top - 9, 9, 9, GILT[2]); o(CX + 34, top - 9, 8, 8, GILT[4]); o(CX + 34, top - 9, 6, 6, '2a5a9c'); o(CX + 32, top - 11, 2.6, 2.2, 'a8d8f0'); l([(CX + 27, top - 2), (CX + 41, top - 16)], GILT[5], 1); b(CX + 28, top - 1, 13, 2, GILT[2])
        roof(CX, 72, 134, 38, 'grey', crest=None); b(CX, 12, 1, 18, GILT[2]); poly([(CX - 16, 14), (CX - 6, 12), (CX - 6, 17)], GILT[4]); b(CX - 8, 14, 22, 1, GILT[4]); poly([(CX + 14, 10), (CX + 20, 14), (CX + 14, 18)], GILT[3]); lamps(BLUE)
        x, y = CX + 48, 30; o(x, y, 7, 5, '141420'); o(x - 5, y - 5, 4, 3.6, '1c1c2c'); poly([(x - 8, y - 6), (x - 13, y - 4), (x - 8, y - 3)], 'e8b040'); poly([(x + 4, y - 2), (x + 15, y + 5), (x + 6, y + 4)], '141420'); l([(x - 3, y - 2), (x + 6, y + 1)], '3a3c58', 2); put(x - 6, y - 6, 'fffbe0'); [b(x - 2 + i * 3, y + 5, 1, 3, 'e8b040') for i in range(2)]
    if who == 8:                                              # the masked one: a tent of night-blue silk that was not there a moment ago
        px = kit.im.load(); C = v.ramp('0a0820 141238 201c54 342c78 5848a0')
        for y in range(18, G):
            t = (y - 18) / (G - 18); half = 5 + 54 * t ** .62
            for x in range(int(CX - half), int(CX + half) + 1):
                u = (x + .5 - CX) / half; gap = abs(u) < .50 * clip((y - 62) / 26, 0, 1) and y > 62; k = 2.6 + 1.5 * math.sin(u * 17) * (.3 + t * .7) - 1.2 * u - t * .5; px[x, y] = (C[int(clip(k, 0, 4.99))][:3] if not gap else v.ramp('06040e 0e0a20 1c1238 2c1c50')[int(clip(1.0 + 2.6 * (1 - math.hypot(u * 1.6, (y - 118) / 50)), 0, 3.99))][:3]) + (255,)
        for s in (-1, 1): l([(CX + s * (.50 * clip((y - 62) / 26, 0, 1) * (5 + 54 * ((y - 18) / (G - 18)) ** .62)), y) for y in range(64, G, 3)], GILT[3], 2)
        [(o(CX + a, e, 1.4, 1.4, GILT[5]), put(CX + a, e - 3, GILT[3]), put(CX + a, e + 3, GILT[3])) for a, e in ((-22, 74), (22, 74), (-36, 104), (36, 104), (-44, 138), (44, 138), (-10, 46), (11, 48))]; o(CX, 13, 6, 6, GILT[1]); o(CX, 12, 5, 5, GILT[4]); o(CX + 2, 11, 4, 4, '141238')
        keeper(CX, G - 31); mx, my = CX + 2, G - 31 - 18 + bob                # over the face the mask of a cat
        poly([(mx - 12, my - 4), (mx - 11, my - 15), (mx - 4, my - 9), (mx + 4, my - 9), (mx + 11, my - 15), (mx + 12, my - 4), (mx + 9, my + 7), (mx, my + 11), (mx - 9, my + 7)], '2a1a3a'); poly([(mx - 11, my - 4), (mx - 10, my - 13), (mx - 4, my - 8), (mx + 4, my - 8), (mx + 10, my - 13), (mx + 11, my - 4), (mx + 8, my + 6), (mx, my + 10), (mx - 8, my + 6)], 'f8f0e4')
        for s in (-1, 1): poly([(mx + s * 3, my + 1), (mx + s * 5, my - 2), (mx + s * 9, my - 3), (mx + s * 7, my + 2)], '140a1e'); put(mx + s * 6, my - 1, 'ffd860'); l([(mx + s * 5, my + 6), (mx + s * 10, my + 5)], 'c0392b', 1); poly([(mx + s * 9, my - 10), (mx + s * 9, my - 6), (mx + s * 6, my - 7)], 'c0392b')
        o(mx, my + 4, 1.6, 1.2, 'c0392b'); blossom(mx, my - 5, 2.4, ('c0392b', 'f07850'), GILT[4]); top = G - 30
        b(CX - 30, top, 60, 5, DARKWOOD[4]); b(CX - 30, top, 60, 1, DARKWOOD[6]); b(CX - 30, top + 4, 60, 1, DARKWOOD[1]); [b(CX - 28, top + 5 + j, 56, 1, hexa(PLUM, 2.4 - j * .05)) for j in range(23)]; [b(CX - 28 + i * 7, top + 5, 2, 23, PLUM[1]) for i in range(8)]; b(CX - 28, G - 6, 56, 2, GILT[3])
        o(CX - 19, top - 6, 6, 6, '2a5a9c'); o(CX - 19, top - 7, 5, 5, '58b8e8'); o(CX - 21, top - 9, 1.6, 1.6, 'ffffff'); b(CX - 24, top - 2, 11, 2, GILT[3]); b(CX + 12, top - 3, 15, 3, 'e8dcc0'); b(CX + 12, top - 3, 15, 1, 'fffbe8'); b(CX + 18, top - 14, 2, 11, 'fff6dc'); o(CX + 19, top - 16 - f % 2, 2, 3, 'f6a03c'); o(CX + 19, top - 15, 1, 1.6, 'fff6cc')
    keep(f'm_stall{who}-{f}', finish(im), CX, G)


def scales(full=True):
    """The honest scales of the town, under a roof of their own. Empty they are used to weigh what is offered."""
    kit.begin(SW, SH); im = kit.im; q = 9; back(q, '14284c 1e4878 3a78a8 78b8d0 e8f8f0', 74, G - 8, 40); posts(BLUE, 42); b(CX - 48, G - 14, 96, 12, MARBLE[3]); b(CX - 50, G - 16, 100, 4, MARBLE[5]); b(CX - 50, G - 16, 100, 1, MARBLE[6]); b(CX - 52, G - 5, 104, 5, MARBLE[2]); b(CX - 52, G - 5, 104, 1, MARBLE[5])
    b(CX - 3, 88, 6, 62, GILT[3]); b(CX - 3, 88, 2, 62, GILT[5]); b(CX + 2, 88, 1, 62, GILT[1]); poly([(CX - 16, G - 16), (CX - 8, G - 24), (CX + 8, G - 24), (CX + 16, G - 16)], GILT[3]); b(CX - 8, G - 24, 16, 1, GILT[5]); o(CX, 86, 6, 6, GILT[1]); o(CX, 86, 5, 5, GILT[4]); o(CX - 1, 85, 2, 2, GILT[5])
    b(CX - 34, 94, 68, 4, GILT[3]); b(CX - 34, 94, 68, 1, GILT[5]); b(CX - 34, 97, 68, 1, GILT[1])
    for s in (-1, 1):
        x = CX + s * 31; [l([(x, 97), (x + a, 128)], GILT[2], 1) for a in (-13, 0, 13)]
        for j in range(8): h_ = 15 * math.sqrt(max(0, 1 - (j / 8) ** 2)); b(round(x - h_), 128 + j, round(h_ * 2), 1, GILT[5 if j == 0 else 4 if j < 3 else 3 if j < 6 else 2])
    if full: set_('i_Crystal', CX - 31, 129, .9); [o(CX + 25 + i * 6, 126 - (i == 1) * 3, 4, 2.6, GILT[2]) or o(CX + 25 + i * 6, 125 - (i == 1) * 3, 3.4, 2, GILT[4]) for i in range(3)]
    roof(CX, 72, 128, 38, 'blue', crest='pearl'); lamps(AMBER); keep('m_scales' if full else 'm_balance', finish(im), CX, G)


# ---- the street ---------------------------------------------------------------------------------------------------------------------------------------------------
def garland(im, x0, y0, x1, y1, deep, n, cols, r=6):
    """Lanterns on a cord from one side of the street to the other, and the light they give."""
    on(im); pts = [(x0 + (x1 - x0) * i / 60, y0 + (y1 - y0) * i / 60 + deep * math.sin(i / 60 * math.pi)) for i in range(61)]; l(pts, '1c1024', 1); out = []
    for i in range(n): t = (i + .5) / n; x = x0 + (x1 - x0) * t; y = y0 + (y1 - y0) * t + deep * math.sin(t * math.pi); lantern(round(x), round(y), r + (i % 3 == 1), cols[i % len(cols)], string=3); out.append((x, y + 8, cols[i % len(cols)]))
    return out


def shine(im, spots):
    """Every lantern warms the air round it."""
    px = im.load(); own = [(x, y, r, hx(c), k) for x, y, r, c, k in spots]
    for x, y, r, c, k in own:
        for j in range(max(0, int(y - r)), min(im.height, int(y + r) + 1)):
            for i in range(max(0, int(x - r)), min(im.width, int(x + r) + 1)):
                d = math.hypot(i - x, j - y) / r
                if d < 1: g = int((1 - d) ** 1.8 * 6 + noise(i * .8, j * .8, 2) * .7) / 6 * k; p = px[i, j]; g > 0 and px.__setitem__((i, j), tuple(min(255, int(a + (255 - a) * g * e / 255)) for a, e in zip(p[:3], c)) + (255,))


def street():
    """Amberlake after dark. The market stands where the lake road widens."""
    kit.begin(W, H); v.heaven('0c0c30 121446 1c1e60 2c2c78 443c88 684c90 986090 c87c84 e8a078', 9, 176, .4); im = kit.im; q = random.Random(4); px = im.load()
    for i in range(150): x, y = q.randrange(W), int(q.uniform(0, 110) * q.uniform(.4, 1)); b(x, y, 1, 1, q.choice(('fff8dc', 'c8d0ff', 'ffe0d0'))); i % 17 == 0 and [b(x + a, y + e, 1, 1, '6a70b0') for a, e in ((1, 0), (-1, 0), (0, 1), (0, -1))]
    for y in range(0, 170):                                  # the moon: seas and craters on it, and an even shine that fades away
        for x in range(0, 300):
            d = math.hypot(x - 104, y - 62)
            if d < 25: m = noise(x / 7, y / 7, 11) * .7 + noise(x / 2.6, y / 2.6, 3) * .3; px[x, y] = v.ramp('e8b878 f4d090 fce4a8 fff2c8 fffce8')[int(clip(3.9 - (x - 104 + y - 62) / 25 * .8 - (1.5 if m > .60 else 0) + (.5 if d > 23 else 0), 0, 4.99))][:3] + (255,)
            elif d < 150: g = int((1 - (d - 25) / 125) ** 2.2 * 14 + noise(x * .9, y * .9, 4) * .8) / 14; px[x, y] = lerp(px[x, y][:3], hx('ffcf90'), .50 * g)[:3] + (255,)
    for cx, cy, w, s in ((150, 78, 62, 1), (66, 40, 44, 2), (430, 34, 80, 3), (560, 66, 58, 4)):             # thin clouds with the moon in their edges
        for y in range(cy - 7, cy + 8):
            for x in range(cx - w, cx + w):
                if not 0 <= x < W: continue
                u = (x - cx) / w; k = (1 - u * u) * 5.4 * (.4 + noise(x / 13, s, s)) - abs(y - cy + 1.5 * math.sin(x / 9 + s)) * (1 if y > cy else 1.35)
                if k > 0: near = clip(1 - math.hypot(x - 104, y - 62) / 230, 0, 1); px[x, y] = lerp(hx('3a3478' if k > 1.3 else '5a4c94'), hx('f8c8a0' if k <= 1.3 or y < cy else 'b87a94'), .12 + .72 * near)[:3] + (255,)
    T = cut('World'); far = Image.new('RGBA', (W, H)); on(far)
    for n, x, g, z in (('home1', 30, 168, .62), ('home3', 96, 170, .62), ('b_SV004', 160, 172, .66), ('home2', 226, 168, .62), ('shop_Cake', 288, 170, .6), ('home2', 350, 168, .62), ('home4', 408, 170, .62), ('b_SV004', 468, 172, .66), ('home1', 532, 168, .62), ('house', 604, 170, .62)): n in T and lay(far, T[n], x, g, z)
    night(far, '221c58', .62, (.62, .58, .92), .55); im.alpha_composite(far)
    near = Image.new('RGBA', (W, H))
    for n, x, g, z in (('shop_Seed', 6, 214, .9), ('home2', 92, 208, .88), ('shop_Pharmacy', 178, 210, .86), ('home3', 262, 206, .86), ('shop_Cake', 378, 206, .86), ('home4', 462, 208, .88), ('shop_Wedding', 548, 210, .86), ('home1', 634, 214, .9)): n in T and lay(near, T[n], x, g, z)
    night(near, '2a1c50', .42, (.80, .70, .94), .8); im.alpha_composite(near); on(im)
    v.stones([(y, y + 0) for y in ()], '000000 111111', 1) if False else ground(im)
    H_ = cut('HollowFolk'); F = cut('World'); who = [k for k in H_ if k.startswith('hf_c') and k.endswith('-1')]; crowd = Image.new('RGBA', (W, H))
    for i in range(26): x = 14 + i * 24.6 + q.uniform(-7, 7); g = 224 + q.uniform(-6, 10); lay(crowd, H_[who[(i * 7) % len(who)]], x, g, 1, i % 2)
    night(crowd, '1c1440', .34, (.86, .74, .86), .0); on(im); [o(x, y, 8, 2, '1c1430') for x, y in ()]; im.alpha_composite(crowd); on(im)
    spots = []
    for x0, y0, x1, y1, deep, n in ((-20, 96, 330, 86, 34, 11), (310, 86, 660, 96, 34, 11), (-20, 128, 660, 128, 26, 17)): spots += garland(im, x0, y0, x1, y1, deep, n, (RED, AMBER, RED, JADE, AMBER, BLUE), 6)
    for s in (0, 1):                                         # two great posts, a plum in blossom behind each
        x = 14 if s == 0 else W - 14; tree(im, x + (18 if s == 0 else -18), 250, 1 if s == 0 else -1); on(im); column(x, 96, 262, 9, RED); beam(x - 14, x + 14, 92, 7); roof(x, 92, 46, 16, 'jade', lift=6, beasts=0, tails=False, bells=False); lantern(x, 104, 10, RED, string=3); spots.append((x, 118, RED))
    shine(im, [(x, y, 34, 'ffb450' if c in (RED, AMBER) else 'a0e8b0' if c is JADE else 'a0c0ff', .42) for x, y, c in spots]); keep('m_street', im, W / 2, H / 2); return im


def night(im, deep, k, mul, lit):
    """Evening over a row of houses; the panes with a lamp behind them stay as warm as they are."""
    px = im.load(); d = hx(deep)
    for y in range(im.height):
        for x in range(im.width):
            p = px[x, y]
            if not p[3]: continue
            hot = p[0] > 224 and p[1] > 140 and p[0] - p[2] > 125 and lit; blue = p[2] > p[0] + 18 and p[2] > 90 and lit                # the panes are blue by day
            if hot: px[x, y] = p[:3] + (255,)
            elif blue and noise(x // 9, y // 11, 5) > .34: g = (p[0] + p[1] + p[2]) / 600; px[x, y] = v.ramp('b4561c dc842a f6b444 ffdc7c fff6cc')[int(clip(g * 5 + .4, 0, 4.99))][:3] + (255,)
            else: px[x, y] = tuple(int(c * m) for c, m in zip(lerp(p[:3], d, k), mul)) + (255,)


def ground(im):
    """Wet stones: rounded, laid in rows that grow towards the reader, with the lanterns in them."""
    px = im.load(); R = v.ramp('141034 1e1844 2c2458 40326c 5a447c 80608a'); y = 206; row = 0; q = random.Random(8)
    while y < H:
        h = 3 + int((y - 206) / 154 * 9); w = h * 2.3; off = q.uniform(0, w)
        for j in range(h + 1):
            for x in range(W):
                if y + j >= H: continue
                c = math.floor((x + off) / w); f = (x + off) / w - c; r = noise(c * 3.7, row * 5.1, 3); edge = min(f, 1 - f) * w; k = 2.3 + (r - .5) * 1.7 + (.8 if j == 0 else -.2 if j < h - 1 else -1.3) - (1.4 if edge < 1 else 0) + (.4 if f < .3 else 0)
                g = 0
                for lx, c_ in ((60, 0), (150, 1), (236, 0), (320, 1), (404, 0), (490, 1), (580, 0)): d = abs(x - lx - 3 * math.sin(y * .4 + lx)) / (15 + (y - 206) * .10); g = max(g, (1 - d) * (.8 + .4 * noise(x / 3, (y + j) / 1.4, lx)) if d < 1 else 0)
                base = R[int(clip(k, 0, 5.99))][:3]; g = int(g * 5) / 5 * (.75 if edge >= 1 and j < h - 1 else .3); px[x, y + j] = lerp(base, hx('f09a48' if g > .35 else 'c86a50'), g * .62)[:3] + (255,)
        y += h + 1; row += 1
    [b(x, 206, 1, 3, '0e0a28') for x in range(W)]; 


def tree(im, x, g, s):
    on(im); q = random.Random(int(x)); tips = []
    def grow(x, y, a, n, w):
        for i in range(n): x2, y2 = x + math.cos(a) * 3, y + math.sin(a) * 3; l([(x, y), (x2, y2)], '241028', max(1, round(w))); l([(x - 1, y), (x2 - 1, y2)], '5a2c40', max(1, round(w * .4))); x, y = x2, y2; a += q.uniform(-.16, .16); w *= .965; i % 7 == 5 and w > 1.4 and grow(x, y, a + q.choice((-1, 1)) * q.uniform(.5, .9), int(n * .55), w * .62)
        tips.append((x, y))
    grow(x, g, -math.pi / 2 + s * .12, 40, 8); out = [(x + q.uniform(-15, 15), y + q.uniform(-9, 8)) for x, y in tips for _ in range(7)]
    for i, (a, e) in enumerate(out): o(a, e, q.uniform(3, 6), q.uniform(2, 4), ('8a2c54', 'b84a70', 'd8688c')[i % 3])
    for i, (a, e) in enumerate(out): blossom(a - 1, e - 2, q.uniform(2.6, 4), (('b03a66', 'f08cab'), ('d0587c', 'ffc4cf'))[i % 2], GILT[4])


# ---- boards ------------------------------------------------------------------------------------------------------------------------------------------------------------
def board(name, x0, y0, x1, y1, base):
    """The street a step back in the dark, and before it a sheet of parchment in a lacquer frame between two lanterns."""
    im = base.copy(); px = im.load(); P = v.ramp('d8b078 eccc94 f8e2b4 fdeecb fff6de')
    for y in range(H):
        for x in range(W): d = clip(math.hypot((x - 158) / 150, (y - 210) / 130), 0, 1) if name == 'm_talk' else 1; d = int(d * 5) / 5; p = px[x, y]; px[x, y] = tuple(int(c * m) for c, m in zip(lerp(p[:3], hx('140c34'), .18 + .44 * d), (.95, .9, 1))) + (255,)
    for y in range(y0 - 12, y1 + 14):
        for x in range(x0 - 12, x1 + 12):
            d = min(x - x0, y - y0, x1 - 1 - x, y1 - 1 - y); e = d + 10; c = min(x - x0, x1 - 1 - x) + min(y - y0, y1 - 1 - y)
            if d < -10 or c < -14: 
                if d >= -12: px[x, y] = tuple(int(k * .45) for k in px[x, y][:3]) + (255,)
                continue
            if e < 1 or c < -13: col = hx('160a1c')
            elif e < 2: col = hx(GILT[5 if y < (y0 + y1) / 2 else 3])
            elif e < 3: col = hx(GILT[3])
            elif e < 7: near = abs(((x + y) % 14) - 7) + abs(((x - y) % 14) - 7); col = hx(RED[3 if e < 4 else 1 if e > 5.9 else 2]) if near > 2 or not 4 <= e < 6 else hx(GILT[4])
            elif e < 8: col = hx(GILT[4])
            elif e < 9: col = hx(GILT[2])
            elif e < 10: col = hx('2a1018')
            else: g = noise(x / 3.1, y / 2.3, 4) * .5 + noise(x / 40, y / 30, 8) * .5; t = .80 + (g - .5) * .55 - (.40 if d < 1 else .22 if d < 4 else .10 if d < 9 else 0) * (.7 + g * .6); col = P[int(clip(t, 0, .999) * 5)]
            px[x, y] = tuple(col[:3]) + (255,)
    on(im)
    for sx, X in ((1, x0 - 7), (-1, x1 + 6)):                 # corner pieces
        for sy, Y in ((1, y0 - 7), (-1, y1 + 6)): o(X, Y, 7, 7, '160a1c'); o(X, Y, 6, 6, GILT[2]); o(X - .5, Y - .5, 5, 5, GILT[4]); o(X, Y, 3.4, 3.4, RED[2]); o(X - .6, Y - .6, 1.6, 1.6, RED[5])
    spots = []
    for X in (x0 + 24, x1 - 24): lantern(X, y0 - 40, 9, RED, string=8); b(X, 0, 1, y0 - 40, '1c1024'); spots.append((X, y0 - 22, 44, 'ffb450', .4))
    shine(im, spots); keep(name, im, W / 2, H / 2)


def sign():
    """The board over the street that says what this is."""
    kit.begin(260, 62); im = kit.im; m = 130
    for s in (-1, 1): [b(m + s * 92, y, 2, 2, GILT[3 if y % 4 else 5]) for y in range(0, 20, 3)]
    for y in range(18, 52):
        for x in range(12, 248):
            d = min(y - 18, 51 - y); e = min(x - 12, 247 - x); c = d + e
            if c < 6: continue
            k = '160a1c' if d < 1 or c < 7 else GILT[5 if y < 34 else 4] if d < 2 or c < 8 else GILT[2] if d < 3 or c < 9 else RED[1] if d < 4 else None; put(x, y, k or hexa(RED, 2.0 + (noise(x / 30, y / 5, 3) - .5) * 1.1 - (y - 34) / 30 + (.5 if (x + y) % 9 == 0 else 0)))
    for s in (-1, 1): blossom(m + s * 104, 35, 7, (GILT[1], GILT[4]), RED[3]); lantern(m + s * 121, 26, 7, RED, string=2)
    kit.outline('160a1c'); keep('m_sign', kit.im)


def veil():
    """Two small windows on the street: a curtain that somebody holds open, and a table with scales on it. Words stand on the board below."""
    p, px_, py = folk_('mask'); w, h = 132, 60
    for name in ('m_lane-0', 'm_lane-1', 'm_weigh-0', 'm_weigh-1'):
        lane = 'lane' in name; hot = name[-1] == '1'; kit.begin(w, h); im = kit.im; q = im.load(); C = v.ramp('0a0820 141238 201c54 342c78 5848a0' if lane else '0c2444 143a68 1e5890 3a80b8 78b0d8'); N = v.ramp('06040e 140c2c 281a4c 46307c 7050b0' if lane else '2c1018 5a1c20 963428 e0762c ffdc7c')
        for y in range(h):
            for x in range(w):
                d = min(x, y, w - 1 - x, h - 1 - y); u = (x - w / 2) / (w / 2); gap = abs(u) < .50 - .012 * abs(y - 20); k = 2.4 + 1.6 * math.sin(u * 26) - .4 * abs(u) + hot * .5
                q[x, y] = (hx('160a1c') if d < 1 else hx(GILT[5 if y < h / 2 else 4]) if d < 2 else hx(GILT[2]) if d < 3 else (C[int(clip(k, 0, 4.99))][:3] if not gap else N[int(clip(3.9 + hot * .8 - math.hypot(u * 3.4, (y - 24) / 22) * 2.4, 0, 4.99))][:3]))[:3] + (255,)
        for s in (-1, 1): l([(66 + s * 66 * (.50 - .012 * abs(y - 20)), y) for y in range(3, 42)], GILT[4], 2)
        if lane:
            im.alpha_composite(p.crop((0, 13, p.width, 54)), (66 - round(px_), 0)); mx, my = 68, round(py) - 13 - 19
            poly([(mx - 12, my - 4), (mx - 11, my - 15), (mx - 4, my - 9), (mx + 4, my - 9), (mx + 11, my - 15), (mx + 12, my - 4), (mx + 9, my + 7), (mx, my + 11), (mx - 9, my + 7)], '2a1a3a'); poly([(mx - 11, my - 4), (mx - 10, my - 13), (mx - 4, my - 8), (mx + 4, my - 8), (mx + 10, my - 13), (mx + 11, my - 4), (mx + 8, my + 6), (mx, my + 10), (mx - 8, my + 6)], 'f8f0e4')
            for s in (-1, 1): poly([(mx + s * 3, my + 1), (mx + s * 5, my - 2), (mx + s * 9, my - 3), (mx + s * 7, my + 2)], '140a1e'); put(mx + s * 6, my - 1, 'ffd860'); l([(mx + s * 5, my + 6), (mx + s * 10, my + 5)], 'c0392b', 1)
            o(mx, my + 4, 1.6, 1.2, 'c0392b'); blossom(mx, my - 5, 2.4, ('c0392b', 'f07850'), GILT[4])
        else:
            b(65, 9, 3, 32, GILT[3]); b(65, 9, 1, 32, GILT[5]); b(44, 12, 45, 2, GILT[4]); o(66, 9, 3, 3, GILT[4]); poly([(56, 42), (60, 36), (72, 36), (76, 42)], GILT[3])
            for s in (-1, 1): x = 66 + s * 21; [l([(x, 13), (x + a, 28)], GILT[2], 1) for a in (-8, 8)]; [b(round(x - e), 28 + j, round(e * 2), 1, GILT[4 - j // 2]) for j, e in enumerate((9, 8.6, 7.6, 6, 3.6))]
            set_('i_Crystal', 45, 29, .72); [o(82 + i * 5, 26 - (i == 1) * 2, 3, 2, GILT[4]) for i in range(3)]
        for y in range(41, h - 1):
            for x in range(1, w - 1): e = y - 41; q[x, y] = (hx(GILT[4]) if e == 0 else hx(GILT[2]) if e == 1 else hx(GILT[3]) if x in (1, w - 2) or y == h - 2 else hx(hexa(PLUM if lane else BLUE, 2.2 + hot * .8 - e / 14 + (noise(x / 20, y / 3, 3) - .5) * .8)))[:3] + (255,)
        keep(name, im)


def sleight():
    """The table at which two taps are given: behind it the one in the mask, before it a cloth with room for a line of words. And what lies on it."""
    import grand, tales as t
    p = sea_('caspian')[0]; parts['m_caspian'] = (p[0], p[1], p[2], False); im = street().copy(); parts.pop('m_street', None); px = im.load()        # the merman first: grand.py bends the pens to its finer size
    for y in range(H):
        for x in range(W): p = px[x, y]; px[x, y] = tuple(int(c * m) for c, m in zip(lerp(p[:3], hx('140c34'), .42), (.95, .9, 1))) + (255,)
    on(im); t.W, t.H = W, H
    for x0, x1, s in ((0, 120, -1), (520, 640, 1)): t.drape(x0, x1, 0, 330, PLUM, x0, .56, s)
    for i in range(20): x = i * 32; [b(x + a, 0, 1, round(13 * math.sin(a / 32 * math.pi)) + 15, hexa(PLUM, 3.3 - a * .05)) or b(x + a, round(13 * math.sin(a / 32 * math.pi)) + 15, 1, 2, GILT[4 if a % 4 else 2]) for a in range(32)]
    p, ax, ay = grand.person('elder', robe='2a2048', trim='c8a040', sash='7a2c5a', beard=None, long_beard=False, hat='hood', hatc='3a2c60'); on(im)
    for s in (-1, 1): t.drape(*((132, 176) if s < 0 else (256, 300)), 24, 200, RED, 1, .55, s)
    b(126, 20, 180, 5, GILT[3]); b(126, 20, 180, 1, GILT[5]); t.W, t.H = 640, 360; shine(im, [(216, 128, 92, 'ffb860', .62)]); im.alpha_composite(p, (round(213 - ax), round(206 - ay))); on(im); t.mask_on(219, 165); t.W, t.H = 480, 270
    y0 = 196; T = v.ramp('2a1020 4a1c2c 742c38 a04a44 c8745c e8a880'); px = im.load()
    for y in range(y0, y0 + 26):                              # the top of the table
        for x in range(70 - (y - y0) // 2, 570 + (y - y0) // 2): k = 3.0 + (noise(x / 40, y / 2.2, 5) - .5) * 1.6 - (1.4 if y == y0 + 25 else 0) + (1.2 if y == y0 else 0) - abs(x - 320) / 320 * 1.0; px[x, y] = T[int(clip(k, 0, 5.99))][:3] + (255,)
    for x in range(56, 584):                                  # the cloth in front of it
        b(x, y0 + 26, 1, 3, GILT[4]); b(x, y0 + 26, 1, 1, GILT[5])
        for y in range(y0 + 29, H): k = 2.7 + 1.0 * math.sin(x * .16) * clip((y - y0 - 26) / 40, .2, 1) - (y - y0 - 29) / 90; px[x, y] = (hx(GILT[4 if (x + y) % 3 else 2]) if y in (y0 + 38, y0 + 39) else hx(hexa(PLUM, clip(k, .3, 5))))[:3] + (255,)
    for i in range(12): x = 78 + i * 44; blossom(x, y0 + 52, 6, (GILT[1], GILT[4]), RED[4]) if not 214 < x < 430 else None
    for y in range(264, 304):                                 # a plate for the words
        for x in range(214, 428): d = min(x - 214, 427 - x, y - 264, 303 - y); px[x, y] = (hx('160a1c') if d < 1 else hx(GILT[5 if y < 284 else 4]) if d < 2 else hx(GILT[2]) if d < 3 else hx(hexa(RED, 1.5 - (y - 284) / 40 + (noise(x / 30, y / 4, 3) - .5) * .6)))[:3] + (255,)
    [o(x, 284, 6, 6, '160a1c') or o(x, 284, 5, 5, GILT[3]) or o(x - .6, 283.4, 3.6, 3.6, RED[3]) or o(x - 1.4, 282.4, 1.2, 1.2, RED[5]) for x in (214, 427)]; [t.candles(x, y0 + 10, 3, 34) for x in (112, 528)]; on(im); shine(im, [(x + a, y0 - 36, 46, 'ffb450', .34) for x in (112, 528) for a in (-11, 0, 11)]); keep('m_table', im, W / 2, H / 2)
    kit.begin(38, 34); poly([(0, 4), (12, 0), (20, 8), (22, 18), (8, 22), (0, 16)], '1c1436'); poly([(0, 6), (11, 2), (18, 9), (19, 17), (8, 20), (0, 14)], '3a2c60'); l([(1, 8), (12, 6), (17, 14)], '5a4a8a', 1); poly([(18, 6), (22, 9), (23, 18), (19, 21)], GILT[3]); l([(18, 6), (22, 9), (23, 18)], GILT[5], 1)      # a sleeve, a hand, one finger that knocks
    o(26, 15, 6, 5.4, '9a5c44'); o(26, 14.4, 5.2, 4.6, 'e0a880'); o(25, 13, 3, 2.2, 'f4c8a0'); poly([(28, 12), (32, 14), (34, 24), (31, 26), (28, 18)], '9a5c44'); poly([(28.5, 13), (31.4, 15), (33, 23), (31.4, 24.4), (28.6, 17)], 'f0bc94'); [l([(24 + i * 2.4, 18), (24.6 + i * 2.4, 20)], 'c08060', 2) for i in range(2)]; kit.outline('160a1c'); keep('m_hand')
    kit.begin(60, 70); b(28, 10, 4, 48, GILT[3]); b(28, 10, 1, 48, GILT[5]); b(31, 10, 1, 48, GILT[1]); poly([(14, 66), (22, 57), (38, 57), (46, 66)], GILT[3]); b(22, 57, 16, 1, GILT[5]); b(12, 64, 36, 3, GILT[2]); b(12, 64, 36, 1, GILT[4]); b(9, 13, 43, 3, GILT[4]); b(9, 13, 43, 1, GILT[5]); b(9, 15, 43, 1, GILT[1]); o(30, 9, 5, 5, GILT[2]); o(29.6, 8.6, 4, 4, GILT[4]); o(29, 8, 1.6, 1.6, RED[4])
    for x in (11, 49): [l([(x, 16), (x + a, 38)], GILT[2], 1) for a in (-9, 9)]; [b(round(x - e), 38 + j, round(e * 2), 1, GILT[5 if j == 0 else 4 if j < 3 else 2]) for j, e in enumerate((10, 9.8, 9, 7.6, 5.4, 3))]
    [o(45 + i * 4, 36 - (i == 1) * 2, 3, 2, GILT[4]) for i in range(3)]; kit.outline('160a1c'); keep('m_small')
    kit.begin(18, 18); [l([(9 + math.cos(a) * 3.4, 9 + math.sin(a) * 3.4), (9 + math.cos(a) * 8, 9 + math.sin(a) * 8)], 'fff2c0' if i % 2 else GILT[4], 2 if i % 2 == 0 else 1) for i in range(8) for a in (i / 8 * math.tau,)]; o(9, 9, 2.6, 2.6, 'fffbe8'); keep('m_knock')
    kit.begin(48, 54); t.mask_on(23, 28); keep('m_mask');


def shoppers():
    """People of both towns who walk past the stalls, as tall as the keepers."""
    import hollow_folk as h
    for n in ('c1', 'c2', 'c3', 'c5', 'c7', 'c10', 'c11', 'c12', 'c13', 'c14'):
        kit.parts.clear(); h.burrow(n, **h.ALL[n]); got = {k: a for k, a in kit.parts.items()}
        for k, a in got.items(): parts['m_walk_' + k[3:]] = a


def eaves():
    """A curtain of lantern light that hangs before everything, for the depth of the street."""
    kit.begin(W, 58); im = kit.im
    for x, r, c, d in ((36, 13, RED, 16), (536, 13, RED, 16), (92, 9, AMBER, 8), (486, 9, AMBER, 8)): lantern(x, 4 + d, r, c, string=d)
    keep('m_eaves', im)


def work(job): kind, a = job; parts.clear(); {'stall': stall, 'scales': lambda _: (scales(), scales(False), veil()), 'sign': lambda _: (sign(), shoppers(), eaves()), 'street': lambda _: boards(), 'sleight': lambda _: sleight()}[kind](a); return dict(parts)


def boards(): im = street(); board('m_talk', 228, 104, 546, 296, im); board('m_desk', 94, 104, 546, 296, im)


JOBS = [('street', 0), ('sleight', 0)] + [('stall', i) for i in range(9)] + [('scales', 0), ('sign', 0)]


def everything():
    with ProcessPoolExecutor(6, max_tasks_per_child=1) as pool:
        for got in pool.map(work, JOBS): parts.update(got)


def look(out):
    everything(); im = parts['m_street'][0].copy()
    for i, w in enumerate((0, 1, 2, 3, 4)): p, px, py, _ = parts[f'm_stall{w}-0']; im.alpha_composite(p, (round(70 + i * 125 - px), round(272 - py)))
    p = parts['m_sign'][0]; im.alpha_composite(p, (190, 0)); two = parts['m_talk'][0].copy(); p, px, py, _ = parts['m_stall5-1']; two.alpha_composite(p, (round(158 - px), round(226 - py))); three = parts['m_street'][0].copy()
    for i, w in enumerate(('m_stall5-0', 'm_stall6-0', 'm_stall7-0', 'm_stall8-0', 'm_scales')): p, px, py, _ = parts[w]; three.alpha_composite(p, (round(70 + i * 125 - px), round(272 - py)))
    s = Image.new('RGB', (W * 2, H * 6))
    for i, k in enumerate((im, three, two)): s.paste(k.resize((W * 2, H * 2), Image.NEAREST).convert('RGB'), (0, i * H * 2))
    s.save(out)


if __name__ == '__main__':
    if sys.argv[1:] == ['pack']: everything(); longblue.pack(longblue.crop(parts), 'NightMarket', 2048)
    else: look(sys.argv[1] if len(sys.argv) > 1 else 'night_market_look.png')
