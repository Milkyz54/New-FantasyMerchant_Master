"""Every item of the game as a 24 pixel picture, i_<ItemId>: the same one lies in the bag, in the shops and on the dungeon floor."""
import math, random
from kit import *
from clay import *
from folk import tones
from crops import leaf, GREEN, DEEP, LIME, SAGE, DEW, VIOLET, TWIG, STEM, TOMATO, GRAPE, CHILI, BEAN, CUKE, APPLE, GOLDEN, MAGIC
import kit

STEEL = ['1e2238', '3c4664', '6a7a98', 'a4b4cc', 'dce8f4', 'ffffff']; IRON = ['24202c', '443e4e', '6c6878', '9a98a6', 'c8c8d0', 'f4f4f4']; SILVER = ['303a5c', '5c6c98', '94a8cc', 'c8d8ec', 'f0f8ff', 'ffffff']
GOLD = ['5a2a10', '9c5414', 'dc901e', 'fcc83c', 'ffec88', 'fffbd8']; COPPER = ['44181a', '7c3424', 'b45c34', 'e08a50', 'ffc088', 'ffe8c8']; DRAGON = ['3a0814', '7a1420', 'bc2a24', 'ec5a2c', 'ffa040', 'ffe08a']
SHADOW = ['0c0818', '201438', '3c2460', '64409a', '9a70d8', 'dcc0ff']; ICE = ['1c3c70', '2c74b4', '4cb4e8', '90e4fc', 'd4fcff', 'ffffff']; HIDE = ['2e1620', '5a2e24', '8a4e30', 'b67842', 'dca464', 'f8d49c']; BLACK = ['0c0a14', '1c1a28', '34303f', '524c5c', '787084', 'a8a0b0']
STONE = ['2a2838', '4a4858', '706e7c', '9a98a2', 'c4c2c6', 'ecebe8']; BONE = ['4a3a44', '8a7470', 'c4b098', 'e8dabc', 'faf2dc', 'ffffff']; EMBER = ['4a0c14', 'a02418', 'e8501c', 'ff9030', 'ffd060', 'fff6c0']; CLAYR = ['4a2028', '7c3c30', 'ac6040', 'd08a5c', 'ecb488', 'ffe0c0']
CREAMY = ['7a5a50', 'b8947c', 'e0c8a4', 'f8ecd0', 'fffaec', 'ffffff']; TOAST = ['4a2014', '84421c', 'bc7028', 'e4a044', 'fccc78', 'ffeebc']; MEAT = ['4a0e18', '8a2428', 'c04a40', 'e87c62', 'ffb494', 'ffe4d0']; ROAST = ['34100c', '682414', '9c4620', 'cc7434', 'f0a858', 'ffdc9c']
DISH = ['3c4a6c', '6c80a4', 'a4b8d0', 'd8e4ee', 'f8fcff', 'ffffff']; POT = ['3a1a18', '6e3424', 'a05832', 'cc8448', 'ecb270', 'ffdca4']; PINK = tones('f08aa4'); SEA = ['143050', '20587c', '2f86a8', '52b8cc', '94e4e0', 'e0ffff']
GEM = dict(red=tones('e8344a'), blue=['142c78', '2050b8', '3c86ec', '78bcff', 'c4e8ff', 'ffffff'], green=tones('34c46a'), violet=VIOLET, gold=GOLD, ice=ICE, white=SILVER, black=SHADOW, orange=EMBER)
made = {}


def item(*names):
    def wrap(draw):
        for n in names: made[n] = draw
        return draw
    return wrap


def new(tilt=0):
    c = Clay(24, 24)
    if tilt: c.pose(tilt, 12, 12)
    return c


def shine(c, *spots):
    for x, y in spots: c.dots.append((x, y, 'ffffff', 1, 1)); c.dots += [(x - 1, y, 'ffe9a0', 1, 1), (x + 1, y, 'ffe9a0', 1, 1), (x, y - 1, 'ffe9a0', 1, 1), (x, y + 1, 'ffe9a0', 1, 1)]


# ---- weapons: seven kinds, four grades each
def sword(c, blade, trim, grip, wide=2.2, top=-4, gem=None, wave=0, guard=5):
    n = 9; L = [(12 - wide + (math.sin(i * 1.5) * wave), 16 - (16 - top - wide * 1.6) * i / n) for i in range(n + 1)]; Rr = [(12 + wide + (math.sin(i * 1.5) * wave), y) for i, (_, y) in enumerate(L)]
    c.lump().slab(blade, L + [(12, top)] + Rr[::-1], rise=wide); c.line([(12, 15), (12, top + 5)], blade[1] if wide > 2.4 else blade[5])
    c.lump(z=3).limb(trim, (12 - guard, 16.6, 1.1), (12, 17, 1.6), (12 + guard, 16.6, 1.1)); c.lump(z=1, tex=lambda x, y: -1 if int(y) % 2 else .3).limb(grip, (12, 18, 1.4), (12, 23, 1.3)); c.lump(z=3, gloss=1).ball(trim, 12, 24.6, 2)
    if gem: c.lump(z=6, gloss=1).ball(gem, 12, 17, 1.7)


@item('WP-WR01', 'SteelSword')
def _(c): c.pose(45, 12, 12); sword(c, STEEL, GOLD, HIDE)
@item('WP-WR02')
def _(c): c.pose(45, 12, 12); sword(c, STEEL, IRON, tones('8a2f36'), 3.4, -5, GEM['blue'], guard=6)
@item('WP-WR03')
def _(c): c.pose(45, 12, 12); sword(c, SILVER, SILVER, tones('3a5aa8'), 2.6, -5, GEM['violet'], guard=6)
@item('WP-WR04')
def _(c): c.pose(45, 12, 12); sword(c, DRAGON, GOLD, BLACK, 3, -5, GEM['orange'], .9, 6); shine(c, (19, 3))


def reach(c, down): c.pose(45, 12, 12, -down * .707, down * .707)


def pole(c, wood_, y0=-2, y1=26, r=1.1): c.lump(tex=fur(.5, 90, 5, 1.4, 4)).limb(wood_, (12, y1, r), (12, y0, r))


@item('WP-MC01')
def _(c): c.pose(45, 12, 12); pole(c, TWIG, 2); c.lump(z=3, gloss=.6).limb(TWIG, (12, 2, 1.6), (11, -1.5, 1.8), (14, -3.4, 1.5), (16, -1, 1.2)); c.lump(z=4).limb(GOLD, (12, 5, 1.7), (12, 6, 1.7)); c.lump(z=6).ball(GOLD, 14.6, 7.6, 2)
@item('WP-MC02')
def _(c): c.pose(45, 12, 12); pole(c, IRON, 1); c.lump(z=3, gloss=.8).ball(IRON, 12, -1, 3); c.lump(z=5).ball(GOLD, 12, -1, 1.7); c.lump(z=4).limb(GOLD, (12, 4, 1.7), (12, 5, 1.7)); c.lump(z=4).limb(GOLD, (12, 24, 1.6), (12, 26, 1.5))
@item('WP-MC03')
def _(c): c.pose(45, 12, 12); pole(c, SILVER, 1); k = c.lump(z=3); [k.limb(SILVER, (12, 2, 1.1), (12 + s * 4, -1, 1.1), (12 + s * 2.4, -4, .8)) for s in (-1, 1)]; c.lump(z=5, gloss=1).ball(GOLD, 12, -1, 2.2); c.lump(z=4).limb(GOLD, (12, 4, 1.7), (12, 5, 1.7))
@item('WP-MC04')
def _(c): c.pose(45, 12, 12); pole(c, GOLD, 2); k = c.lump(z=2); [k.limb(GOLD, (12, 3, 1.2), (12 + s * 4.4, 0, 1.2), (12 + s * 3.4, -4, .8)) for s in (-1, 1)]; c.lump(z=5).slab(ICE, [(12, -6), (15, -2), (12, 3), (9, -2)], rise=2.4); shine(c, (19, 2), (22, 8))


def wand(c, wood_, orb, trim, r=2.8, wings=False, claw=True):
    c.pose(45, 12, 12); pole(c, wood_, 3)
    if claw: k = c.lump(z=2); [k.limb(trim, (12, 4, 1.2), (12 + s * 3.6, 1.6, 1.1), (12 + s * 3.8, -1.4, .7)) for s in (-1, 1)]
    if wings: k = c.lump(z=1); [k.slab(trim, [(12 + s * 2, 3), (12 + s * 8, -2), (12 + s * 6.4, 2.6), (12 + s * 7, 5), (12 + s * 3, 6)]) for s in (-1, 1)]
    c.lump(z=5, gloss=1.2).ball(orb, 12, -.6, r); c.lump(z=4).limb(trim, (12, 5, 1.6), (12, 5.6, 1.6))


@item('WP-MG01')
def _(c): wand(c, TWIG, GEM['green'], STEM, claw=False)
@item('WP-MG02')
def _(c): wand(c, IRON, GEM['blue'], IRON)
@item('WP-MG03')
def _(c): wand(c, SILVER, VIOLET, SILVER, 3.2)
@item('WP-MG04')
def _(c): wand(c, GOLD, ICE, VIOLET, 3.4, True); shine(c, (20, 2), (23, 9))


def bow(c, limbs, tip, gem=None, wide=1.4):
    pts = [(5.5 + 13.4 * math.cos(math.radians(a)) - 3, 18.5 - 13.4 * math.sin(math.radians(a)) + 1) for a in range(-22, 113, 9)]; c.lump().limb(limbs, *[(x, y, wide * (.55 + .6 * math.sin(math.pi * i / (len(pts) - 1)))) for i, (x, y) in enumerate(pts)])
    c.line([pts[0], pts[-1]], 'e8e0d0'); (x0, y0), (x1, y1) = pts[0], pts[-1]
    for x, y in (pts[0], pts[-1]): c.lump(z=3).ball(tip, x, y, 1.6)
    mx, my = pts[len(pts) // 2]; c.lump(z=2).limb(HIDE, (mx - 1.2, my - 1.8, 1.7), (mx + 1.4, my + 1.6, 1.7)); c.lump(z=-2).limb(TWIG, (3, 21, .7), (17.4, 6.6, .7)); c.lump(z=4).slab(STEEL, [(20.6, 3.4), (19.6, 7.6), (16.4, 4.4)]); c.mark(2, 20, 'f0ece4', 2, 2); c.mark(4, 21, 'e0483c', 2, 2)
    if gem: c.lump(z=6, gloss=1).ball(gem, mx, my, 1.6)


@item('WP-AR01')
def _(c): bow(c, TWIG, STEM)
@item('WP-AR02')
def _(c): bow(c, IRON, STEEL, wide=1.6)
@item('WP-AR03')
def _(c): bow(c, SILVER, GOLD, GEM['green'], 1.7)
@item('WP-AR04')
def _(c): bow(c, ICE, GOLD, GEM['violet'], 1.9); shine(c, (20, 14), (9, 3))


def hammer(c, head, trim, wood_, big=1.0, gem=None):
    reach(c, 4); pole(c, wood_, 0, 21, 1.2); h, w = 3.6 * big, 6 * big; c.lump(z=2).slab(head, [(12 - w, 1 - h), (12 + w, 1 - h), (12 + w, 1 + h), (12 - w, 1 + h)], rise=2.6)
    for s in (-1, 1): c.lump(z=3).slab(trim, [(12 + s * w, 1 - h - .8), (12 + s * (w - 2), 1 - h - .8), (12 + s * (w - 2), 1 + h + .8), (12 + s * w, 1 + h + .8)][::s], rise=1.6)
    c.lump(z=3).limb(trim, (12, 20.5, 1.7), (12, 21.5, 1.7))
    if gem: c.lump(z=6, gloss=1).ball(gem, 12, 1, 1.9)


@item('WP-PL01')
def _(c): hammer(c, IRON, STONE, TWIG)
@item('WP-PL02')
def _(c): hammer(c, STEEL, IRON, HIDE, 1.1)
@item('WP-PL03')
def _(c): hammer(c, SILVER, GOLD, tones('3a5aa8'), 1.1, GEM['blue'])
@item('WP-PL04')
def _(c): hammer(c, GOLD, SILVER, CREAMY, 1.2, GEM['white']); shine(c, (21, 9), (12, 2))


def dagger(c, blade, trim, grip, gem=None, curve=0, top=2):
    c.lump().slab(blade, [(10, 15), (9.8 + curve, 8), (12 + curve * 2.4, top), (14.4 + curve, 8), (14, 15)], rise=2); c.line([(12, 14), (12 + curve, 7)], blade[5]); c.lump(z=3).limb(trim, (8.4, 15.6, 1), (15.6, 15.6, 1)); c.lump(z=1, tex=lambda x, y: -1 if int(y) % 2 else .3).limb(grip, (12, 17, 1.3), (12, 21, 1.2)); c.lump(z=3).ball(trim, 12, 22.4, 1.6)
    if gem: c.lump(z=6, gloss=1).ball(gem, 12, 15.6, 1.4)


@item('WP-AS01')
def _(c): c.pose(45, 12, 12); dagger(c, IRON, IRON, HIDE)
@item('WP-AS02')
def _(c): c.pose(40, 12, 14); dagger(c, STEEL, GOLD, BLACK, top=0); c.pose(-40, 12, 14); dagger(c, STEEL, GOLD, BLACK, top=0)
@item('WP-AS03')
def _(c): c.pose(45, 12, 12); dagger(c, SILVER, SILVER, tones('6a3a8a'), GEM['red'], .8, -1)
@item('WP-AS04')
def _(c): c.pose(45, 12, 12); dagger(c, SHADOW, VIOLET, BLACK, GEM['violet'], 1.2, -3); shine(c, (18, 3))


def spear(c, tip, trim, shaft, kind=0, tassel=None):
    reach(c, 5); pole(c, shaft, 2, 22, 1.1); c.lump(z=3).limb(trim, (12, 4, 1.7), (12, 5.4, 1.7))
    c.lump(z=2).slab(tip, [(12, -7), (14.8, -1), (13, 4), (11, 4), (9.2, -1)], rise=2.4); c.line([(12, 3), (12, -4)], tip[5])
    if kind: k = c.lump(z=1); [k.slab(tip, [(12 + s * 1, 4.4), (12 + s * 5.4, 1), (12 + s * 6.4, -3.6), (12 + s * 3, 0)][::s]) for s in (-1, 1)]
    if kind > 1: k = c.lump(z=1); [k.limb(EMBER, (12 + s * 2, 5.6, 1.4), (12 + s * 5, 8, 1), (12 + s * 5, 11, .5)) for s in (-1, 1)]
    if tassel: c.lump(z=4).limb(tassel, (12.6, 6, 1.5), (14.6, 9.6, 1.1), (14, 12.4, .5))


@item('WP-DK01')
def _(c): spear(c, IRON, IRON, TWIG, tassel=tones('c8463c'))
@item('WP-DK02')
def _(c): spear(c, SILVER, GOLD, HIDE, tassel=tones('3f6fb0'))
@item('WP-DK03')
def _(c): spear(c, DRAGON, GOLD, BLACK, 1, tones('e8a030'))
@item('WP-DK04')
def _(c): spear(c, EMBER, GOLD, DRAGON, 2); shine(c, (18, 2), (22, 8))


# ---- armour
def mail(c, main, trim, kind='plate', gem=None):
    """Body wear: plate, leather, robe or cloth."""
    low = 22.4 if kind == 'robe' else 20.6; flare = 3 if kind == 'robe' else 0; g = c.lump(tex=None if kind == 'plate' else lambda x, y: .5 * math.sin(x * 1.3) - .1)
    g.slab(main, [(7, 4), (10, 5.6), (14, 5.6), (17, 4), (18.4, 9), (17, 14), (17.6 + flare, low), (6.4 - flare, low), (7, 14), (5.6, 9)], rise=3.2)
    for s in (-1, 1):
        k = c.lump(z=2)
        if kind == 'plate': k.ball(trim, 12 + s * 7.4, 6.8, 3.4, 3); c.lump(z=0).limb(main, (12 + s * 8, 9, 1.8), (12 + s * 8.4, 13, 1.5))
        else: k.limb(main, (12 + s * 6.6, 6, 2.3), (12 + s * 9, 13, 2.1)); c.lump(z=4).limb(trim, (12 + s * 9, 14.4, 2.2), (12 + s * 9, 14.8, 2.2))
    if kind == 'plate': c.lump(z=3).slab(main, [(8, 8), (11.4, 7), (11.4, 12), (8.6, 13)], rise=1.6); c.lump(z=3).slab(main, [(12.6, 7), (16, 8), (15.4, 13), (12.6, 12)], rise=1.6); c.line([(8, 16), (16, 16)], main[1]); c.line([(8, 18), (16, 18)], main[1])
    if kind == 'robe': c.lump(z=3).slab(trim, [(11, 6), (13, 6), (13.6, low), (10.4, low)], rise=1); c.line([(4, low - 1), (20, low - 1)], trim[3])
    if kind == 'leather': c.line([(12, 7), (12, 19)], main[1]); [c.mark(11, y, trim[4], 3, 1) for y in (9, 12, 15)]
    c.lump(z=5).limb(trim, (7.4, 14.4, 1.1), (16.6, 14.4, 1.1)); c.lump(z=4).limb(trim, (9, 5, .8), (12, 6.6, .9), (15, 5, .8))
    if gem: c.lump(z=8, gloss=1).ball(gem, 12, 10 if kind != 'robe' else 14.4, 1.9)


for name, args in {
    'AR-MC02': (tones('3f6f9f'), GOLD, 'robe'), 'AR-MC03': (tones('2f5f8f'), STEEL, 'robe', GEM['gold']), 'AR-WR02': (IRON, IRON), 'AR-WR03': (STEEL, tones('a8382e')), 'AR-WR04': (SILVER, GOLD, 'plate', GEM['blue']),
    'AR-AC02': (HIDE, STEM, 'leather'), 'AR-AC03': (tones('5a7a3a'), STEEL, 'leather', GEM['green']), 'AR-MG02': (tones('5a4a9a'), CREAMY, 'robe'), 'AR-MG03': (SILVER, VIOLET, 'robe', GEM['violet']), 'AR-MG04': (tones('3a3a8a'), ICE, 'robe', GEM['ice']),
    'AR-AS02': (BLACK, tones('8a2f36'), 'leather'), 'AR-AS03': (SHADOW, VIOLET, 'leather', GEM['violet']), 'AR-DK02': (tones('8e3a30'), IRON), 'AR-DK03': (DRAGON, GOLD, 'plate', GEM['orange']), 'AR-DK04': (EMBER, BLACK, 'plate', GEM['red']),
}.items(): made[name] = lambda c, a=args: mail(c, *a)


def shield(c, face, rim, sign, gem=None, round_=False):
    if round_: c.lump().ball(rim, 12, 12, 10, 10, rz=3); c.lump(z=2, tex=lambda x, y: -.8 if int(x) % 4 == 0 else 0).ball(face, 12, 12, 8, 8, rz=2.4); c.lump(z=6, gloss=1).ball(rim, 12, 12, 2.8); return
    out = [(12, 1), (20.6, 3.4), (20, 13), (12, 23), (4, 13), (3.4, 3.4)]; inn = [(12, 4), (18, 5.6), (17.4, 12.4), (12, 19.4), (6.6, 12.4), (6, 5.6)]; c.lump().slab(rim, out, rise=2.4); c.lump(z=2).slab(face, inn, rise=3)
    if sign: c.lump(z=6).slab(sign, [(11, 6), (13, 6), (13, 9.4), (16, 9.4), (16, 11.4), (13, 11.4), (13, 16.6), (11, 16.6), (11, 11.4), (8, 11.4), (8, 9.4), (11, 9.4)], rise=1)
    if gem: c.lump(z=9, gloss=1).ball(gem, 12, 10.4, 2.2)


made['AR-PL01'] = lambda c: shield(c, TWIG, IRON, None, round_=True)
made['AR-PL02'] = lambda c: shield(c, STEEL, IRON, tones('3f6fb0'))
made['AR-PL03'] = made['MagicShield'] = lambda c: shield(c, VIOLET, SILVER, None, GEM['ice'])
made['AR-PL04'] = lambda c: (shield(c, CREAMY, GOLD, GOLD, GEM['white']), shine(c, (19, 3), (4, 19)))


def helm(c, main, trim, kind='helm', plume=None):
    if kind == 'witch':
        c.lump().ball(main, 12, 18, 10.6, 3.2, rz=2); c.lump(z=2, tex=fur(.4, 80)).limb(main, (12, 17, 5.6), (12, 11, 3.6), (14, 6, 2), (18, 4.4, .8)); c.lump(z=6).limb(trim, (7, 15.6, 1.2), (12, 17, 1.4), (17, 15.6, 1.2)); c.mark(11, 15, 'fff0b8', 3, 3); return
    if kind == 'hood': c.lump(tex=fur(.5, 70)).ball(main, 12, 11, 8.6, 9); c.lump(z=5).ball([BLACK[0]] * 6, 12.6, 13.4, 5, 5.8, rz=1); c.lump(z=4).limb(trim, (5, 20, 1.8), (12, 22, 2), (19, 20, 1.8)); c.mark(10, 13, 'ff6a5a', 2, 1); c.mark(14, 13, 'ff6a5a', 2, 1); return
    if kind == 'cap': c.lump(z=3).ball(main, 12, 11, 8, 7); c.lump().ball(trim, 12, 15.6, 11, 3, rz=2); c.lump(z=6).limb(trim, (5, 13.6, 1.2), (12, 15, 1.3), (19, 13.6, 1.2)); plume and c.lump(z=8).limb(plume, (17, 13, 1.4), (20.4, 7, 1.5), (19, 2, .6)); return
    c.lump().ball(main, 12, 11, 8.8, 9); c.lump().slab(main, [(3.6, 11), (20.4, 11), (19.4, 21), (15, 22), (12, 18), (9, 22), (4.6, 21)], rise=3)
    c.lump(z=5).limb(trim, (4, 11, 1.2), (12, 12, 1.4), (20, 11, 1.2)); c.lump(z=5).limb(trim, (12, 2.6, 1.2), (12, 18, 1.1)); c.mark(6, 14, '181020', 5, 2); c.mark(13, 14, '181020', 5, 2)
    if plume: c.lump(z=7, tex=fur(.7, 60)).limb(plume, (12, 3, 1.6), (8, 1.8, 2.2), (4, 4.4, 1.6), (2.6, 8, .7))
    if kind == 'horns': k = c.lump(z=4); [k.limb(BONE, (12 + s * 7, 7, 1.9), (12 + s * 10.4, 4, 1.5), (12 + s * 10, .8, .6)) for s in (-1, 1)]


for name, args in {'AR-MC01': (tones('8a5a30'), tones('b0402e'), 'cap', tones('3f7a42')), 'AR-WR01': (IRON, IRON), 'AR-AC01': (HIDE, STEM, 'cap', tones('c8463c')), 'AR-MG01': (tones('5a4a9a'), GOLD, 'witch'), 'AR-PL05': (STEEL, GOLD, 'helm', tones('3f6fb0')),
                   'AR-PL06': (SILVER, GOLD, 'helm', CREAMY), 'AR-AS01': (BLACK, tones('8a2f36'), 'hood'), 'AR-DK01': (tones('8e3a30'), GOLD, 'horns')}.items(): made[name] = lambda c, a=args: helm(c, *a)


def ring(c, band, gem, shape=0, twin=False):
    g = c.lump(gloss=.6); [g.ball(band, 12 + math.cos(a / 14 * math.pi) * 6.6, 15 + math.sin(a / 14 * math.pi) * 6.4, 1.7) for a in range(28)]
    c.lump(z=3).limb(band, (9, 8.6, 1.5), (15, 8.6, 1.5))
    if shape == 0: c.lump(z=5, gloss=1.2).ball(gem, 12, 5.8, 3.4, 3.2)
    elif shape == 1: c.lump(z=5).slab(gem, [(12, .6), (16, 4.6), (12, 10), (8, 4.6)], rise=2.6)
    elif shape == 2: c.lump(z=5).slab(gem, [(8, 3), (16, 3), (16, 8.4), (8, 8.4)], rise=2)
    else: k = c.lump(z=5, gloss=1); [k.ball(gem, 12 + x, 5.8 + y, 2) for x, y in ((-2, -1.2), (2, -1.2), (0, 1.8))]
    c.mark(10, 4, 'ffffff')
    if twin: [c.lump(z=4, gloss=1).ball(gem, 12 + s * 5, 9, 1.5) for s in (-1, 1)]


for name, args in {'RG-MC01': (COPPER, GEM['gold']), 'RG-MC02': (SILVER, GEM['gold'], 2), 'RG-WR01': (IRON, GEM['red']), 'RG-WR02': (STEEL, GEM['blue'], 2), 'RG-AR01': (COPPER, GEM['green'], 1), 'RG-AR02': (SILVER, GEM['ice'], 1), 'RG-MG01': (COPPER, GEM['ice'], 1),
                   'RG-MG02': (SILVER, VIOLET, 0, True), 'RG-PL01': (COPPER, GEM['red'], 3), 'RG-PL02': (GOLD, GEM['white'], 0, True), 'RG-AS01': (BLACK, GEM['violet'], 1), 'RG-AS02': (SHADOW, GEM['red'], 1, True), 'RG-DK01': (tones('8e3a30'), GEM['orange']), 'RG-DK02': (GOLD, EMBER, 1, True),
                   'RG-GL01': (COPPER, GEM['blue'], 0), 'RG-GL02': (STEM, GEM['green'], 3), 'RG-GL03': (STEEL, SEA, 0), 'RG-GL04': (GOLD, ICE, 1, True), 'WeddingRing': (GOLD, GEM['white'], 1, True)}.items(): made[name] = lambda c, a=args: ring(c, *a)


# ---- what monsters drop, and the raw stuff of the crafts
@item('WoodLog')
def _(c, rare=False):
    bark, cut = (SHADOW, VIOLET) if rare else (TWIG, ['5c3420', '8a5630', 'b98248', 'e0b070', 'f6d49c', 'fff0cc'])
    for x, y, z in ((4, 9, 0), (5.6, 15.6, 4)): c.lump(z=z, tex=fur(.9, -14, 6, 1.6, 3)).limb(bark, (x, y, 3.6), (x + 13, y - 3.2, 3.6)); c.lump(z=z + 4, tex=lambda u, v, X=x + 13, Y=y - 3.2: -.9 if round(math.hypot(u - X, v - Y)) == 2 else .2).ball(cut, x + 13.4, y - 3.2, 2.9, 3.4, rz=.8)
    if rare: shine(c, (8, 5), (20, 18))
made['RareWood'] = lambda c, f=made['WoodLog']: f(c, True)
def ore(c, base, vein, bits): c.lump(tex=lambda x, y: (noise(x / 2.6, y / 2.2, 8) - .5) * 1.6).slab(base, [(3, 17), (5, 9), (10, 5), (16, 4.4), (20.6, 10), (21.4, 17), (17, 20.6), (7, 20.6)], rise=5); [c.lump(z=4, gloss=1).ball(vein, x, y, r) for x, y, r in bits]
made['IronOre'] = lambda c: ore(c, STONE, COPPER, ((8, 11, 2), (14, 8, 1.7), (16.4, 14.4, 2.2), (10, 16.6, 1.6)))
made['SilverOre'] = lambda c: ore(c, STONE, SILVER, ((8, 11, 2.1), (14, 8, 1.8), (16.4, 14.4, 2.3), (10, 16.6, 1.8)))
made['StoneOre'] = lambda c: ore(c, STONE, STONE, ((9, 11, 2.4), (15, 13, 2.8)))
made['GatherStone'] = lambda c: [c.lump(z=i * 2, tex=lambda x, y: (noise(x / 2, y / 2, 4) - .5) * 1.4).ball(STONE, x, y, r, r * .8) for i, (x, y, r) in enumerate(((8, 11, 5), (16.4, 12.4, 4.6), (11.6, 17, 5.2)))]
made['Coal'] = lambda c: ([c.lump(z=i * 2, tex=lambda x, y: (noise(x / 1.8, y / 1.8, 6) - .5) * 2.6).slab(BLACK, [(x - r, y), (x - r * .5, y - r), (x + r * .6, y - r * .9), (x + r, y + r * .1), (x + r * .5, y + r * .8), (x - r * .6, y + r * .8)], rise=3) for i, (x, y, r) in enumerate(((8, 10, 5), (16.6, 11, 4.6), (12, 17, 5.6)))], [c.mark(x, y, 'ffb040') for x, y in ((11, 13), (13, 14))])
def bar(c, ramp): [c.lump(z=z).slab(ramp, [(x, y), (x + 3, y - 5), (x + 14, y - 5), (x + 15, y - 1), (x + 12, y + 3), (x + 1, y + 3)], rise=2.6) for x, y, z in ((2, 17, 3), (6.6, 11, 0))]; [c.line([(x + 3, y - 4), (x + 13, y - 4)], ramp[5]) for x, y in ((2, 17), (6.6, 11))]
made['IronBar'] = lambda c: bar(c, IRON); made['SteelBar'] = lambda c: bar(c, STEEL)
@item('Crystal')
def _(c): [c.lump(z=z).slab(r, [(x, y), (x + w, y + 3), (x + w, 19), (x, 21), (x - w, 19), (x - w, y + 3)], rise=3) for x, y, w, z, r in ((7, 8, 2.8, 0, VIOLET), (17.4, 10, 2.8, 1, ICE), (12, 2, 3.8, 3, ICE))]; shine(c, (15, 5))
@item('BrassGear')
def _(c):
    k = c.lump(gloss=.5); [k.ball(GOLD, 12 + math.cos(i * math.pi / 4 + .2) * 8, 12 + math.sin(i * math.pi / 4 + .2) * 8, 2.1) for i in range(8)]; k.ball(GOLD, 12, 12, 7.6, 7.6, rz=3); c.lump(z=3).ball(COPPER, 12, 12, 4.4, 4.4, rz=1.4); c.mark(10, 11, '3a1a14', 4, 3); c.mark(11, 10, '3a1a14', 2, 5)
@item('MT009')
def _(c): k = c.lump(); k.limb(BONE, (6, 18, 1.9), (18, 6, 1.9)); [k.ball(BONE, x, y, 2.5) for x, y in ((3.8, 16.4), (7.4, 20), (16.4, 3.8), (20, 7.4))]; j = c.lump(z=-3); j.limb(BONE, (6, 7, 1.4), (17, 18, 1.4)); [j.ball(BONE, x, y, 1.9) for x, y in ((4, 7.6), (7, 4.6), (16.4, 20), (19.4, 17))]
@item('AnimalFur')
def _(c): c.lump(tex=fur(1.2, 80, 4, 1.5, 2)).slab(HIDE, [(4, 5), (8, 7), (12, 3), (16, 7), (20, 5), (18.6, 12), (21, 19), (15.4, 17.6), (12, 22), (8.6, 17.6), (3, 19), (5.4, 12)], rise=3.4); c.lump(z=3, tex=fur(1, 80, 3, 1.4, 5)).ball(CREAMY, 12, 12.4, 4, 6, rz=1.6)
made['MagicFruit'] = lambda c: (c.lump(gloss=1.2).ball(MAGIC, 12, 13, 8.4, 8.2), c.lump(z=9).slab(GOLD, [(12 + math.cos(q * math.pi / 5 - math.pi / 2) * (5 if q % 2 == 0 else 2.1), 13 + math.sin(q * math.pi / 5 - math.pi / 2) * (5 if q % 2 == 0 else 2.1)) for q in range(10)]), leaf(c, 12, 5, 7, -25, 2.2, VIOLET, 6), leaf(c, 12, 5, 6, 205, 2, VIOLET, 6), shine(c, (5, 5), (20, 18)))
@item('Clay')
def _(c): c.lump(tex=fur(.4, 8, 6, 2)).slab(CLAYR, [(2.6, 11), (8, 5.6), (21, 7), (21.6, 15), (16, 20.6), (3, 18.6)], rise=2.6); c.lump(z=2, tex=fur(.4, 8, 6, 2)).slab(CLAYR, [(2.6, 11), (8, 5.6), (21, 7), (16, 12.6)], rise=.8); c.lump(z=3).slab([CLAYR[1]] * 6, [(6, 14), (13, 15), (13, 16.4), (6, 15.4)], rise=.2); c.mark(9, 8, CLAYR[5], 3, 1); c.lump(z=5).ball(CLAYR, 18, 20, 3, 2); c.lump(z=5).ball(CLAYR, 6, 21, 2, 1.4)
@item('SpecialFiber')
def _(c): k = c.lump(tex=fur(1.3, 0, 7, 1.2, 3)); k.ball(DEW, 12, 9, 8, 4); k.ball(DEW, 12, 15, 8.6, 4.4); c.lump(z=4).limb(GOLD, (11, 5, 1.6), (12, 19, 1.7)); shine(c, (18, 6))
@item('Water')
def _(c): c.lump(gloss=1).slab(ICE, [(12, 1.6), (17, 9), (19, 14.6), (16.4, 20), (12, 22), (7.6, 20), (5, 14.6), (7, 9)], rise=5); c.mark(9, 14, 'ffffff', 2, 3)
@item('shell')
def _(c): c.lump(tex=lambda x, y: -.9 if int(math.degrees(math.atan2(21 - y, x - 12)) / 13) % 2 else .3).slab(PINK, [(12, 21), (3, 13), (3.4, 7), (8, 3.4), (12, 2.4), (16, 3.4), (20.6, 7), (21, 13)], rise=4); c.lump(z=3).ball(CREAMY, 12, 20.4, 3, 2)
@item('starfish')
def _(c): k = c.lump(tex=lambda x, y: .9 if (int(x) * 3 + int(y) * 5) % 7 == 0 else 0); [k.limb(EMBER, (12, 13, 3.4), (12 + math.cos(a) * 9.4, 13 + math.sin(a) * 9.4, 1.4)) for a in (math.pi * 2 * i / 5 - math.pi / 2 for i in range(5))]
def mushroom(c, ramp, spots=None, tall=0): c.lump(z=-1).limb(CREAMY, (12, 21, 3.2), (12, 12, 2.4)); c.lump(z=3).ball(ramp, 12, 9.6, 9, 6.4 + tall); c.lump(z=1).ball(CREAMY, 12, 13.4, 7, 2); spots and [c.mark(x, y, spots, w, w) for x, y, w in ((7, 8, 2), (12, 5, 2), (16, 9, 2), (11, 10, 1))]
for n_, a_ in {'CommonMushroom': (HIDE,), 'ForestMushroom': (tones('c0442e'), 'fff4e0'), 'GlowingMushroom': (SEA, 'c8fff0'), 'GoldenMushroom': (GOLD, 'fffce0', 1), 'PoisonousMushroom': (VIOLET, 'c8f060'), 'WinterMushroom': (ICE, 'ffffff')}.items(): made[n_] = lambda c, a=a_: mushroom(c, *a)
@item('TL002')
def _(c): bottle(c, tones('6fae4a'), CREAMY); c.mark(9, 14, '5a2a6a', 6, 4); c.mark(10, 15, 'f0e4f4', 1, 1); c.mark(13, 15, 'f0e4f4'); c.mark(11, 17, 'f0e4f4', 2, 1)
@item('BossHeart', 'HEART_T1', 'HEART_T2', 'HEART_T3')
def _(c, ramp=None): r = ramp or tones('d0243c'); c.lump(gloss=1.2).slab(r, [(12, 21.6), (4, 13), (3.4, 7.6), (7, 4), (12, 7.4), (17, 4), (20.6, 7.6), (20, 13)], rise=6); c.lump(z=3).limb(r, (12, 7, 1.8), (13.4, 2.6, 1.6)); c.lump(z=3).limb(r, (15, 5.6, 1.3), (18, 1.8, 1.1)); c.line([(8, 9), (10, 13), (9, 16)], r[5]); c.mark(6, 7, 'ffffff', 2, 2)
made['HEART_T1'] = lambda c, f=made['BossHeart']: f(c, GEM['green']); made['HEART_T2'] = lambda c, f=made['BossHeart']: f(c, VIOLET); made['HEART_T3'] = lambda c, f=made['BossHeart']: (f(c, GOLD), shine(c, (20, 18)))


# ---- harvest, seeds, animals' gifts, fish
def fruit(c, ramp, x, y, r, ry=None, z=0): c.lump(z=z, gloss=1).ball(ramp, x, y, r, ry or r)
@item('Tomato')
def _(c): fruit(c, TOMATO, 12, 14, 9, 8); [leaf(c, 12, 6.6, 5.4, a, 1.5, GREEN, 9) for a in (20, 95, 165, 235, 305)]; c.mark(7, 11, 'ffffff', 2, 2)
@item('Apple')
def _(c): fruit(c, APPLE, 9.6, 14, 6.6, 7.6); c.lumps[-1].ball(APPLE, 14.6, 14, 6.6, 7.6); c.lump(z=8).limb(TWIG, (12, 7, 1), (13, 2.6, .9)); leaf(c, 13, 4, 6.6, -10, 2.2, GREEN, 8); c.mark(6, 11, 'ffffff', 2, 3)
@item('Cucumber')
def _(c): [c.lump(z=z, gloss=.6, tex=lambda x, y: -.9 if int(x + y) % 4 == 0 else .1).limb(CUKE, (x, y, 2.4), (x + 6, y - 7, 3.2), (x + 13, y - 12, 2.2)) for x, y, z in ((3.6, 17, 0), (7, 21, 4))]; c.mark(20, 7, 'ffd23c', 2, 2)
@item('RedBean')
def _(c): c.lump(tex=lambda x, y: .5 if int(x * .8) % 3 == 0 else 0).slab(GREEN, [(1.6, 9), (6, 4.4), (14, 3.4), (21.6, 6.6), (22, 9), (14, 12), (6, 12.6)], rise=2.4); [fruit(c, BEAN, x, y, 2.9, 2.4, z) for x, y, z in ((6.6, 8, 4), (12, 7.2, 4), (17, 7.6, 4), (8, 17.4, 3), (13.6, 19, 5), (17.4, 15.6, 3))]
def bunch(c, ramp, wide=1): [fruit(c, ramp, 12 + x * wide, y, 2.7, z=z) for x, y, z in ((-6, 8, 0), (-2, 7.6, 1), (2, 7.6, 1), (6, 8, 0), (-4, 11.6, 3), (0, 11.4, 4), (4, 11.6, 3), (-2, 15.4, 5), (2, 15.4, 5), (0, 19.4, 6))]
@item('Grape')
def _(c): bunch(c, GRAPE); c.lump(z=6).limb(TWIG, (12, 6, 1), (13.4, 1.6, 1)); leaf(c, 13, 4.4, 7.6, 10, 3, GREEN, 7)
@item('Chili')
def _(c): [(c.lump(z=z, gloss=1).limb(CHILI, (x, y, 2.6), (x + 5 * d, y + 6, 2.2), (x + 6 * d, y + 12, .7)), c.lump(z=z + 2).limb(GREEN, (x, y - 1, 2.2), (x - d, y - 4, .9))) for x, y, d, z in ((7, 7, 1, 0), (16.4, 6, -1, 4))]
@item('BellPepper')
def _(c): k = c.lump(gloss=1, tex=lambda x, y: -.7 if abs(x - 9) < .6 or abs(x - 15) < .6 else 0); [k.ball(GOLDEN if 0 else tones('dc3a26'), x, 14, 4.8, 7.4) for x in (7, 12, 17)]; c.lump(z=8).ball(GREEN, 12, 7, 4, 1.8); c.lump(z=9).limb(GREEN, (12, 6, 1.2), (13.6, 2, 1.1)); c.mark(5, 11, 'ffffff', 2, 3)
@item('Lettuce')
def _(c): [c.lump(z=z, tex=fur(1, a, 3, 1.4, 7)).ball(r, x, y, w, h) for x, y, w, h, z, r, a in ((6.6, 14, 5.4, 6.4, 0, GREEN, 60), (17.4, 14, 5.4, 6.4, 0, GREEN, 120), (12, 16.6, 7.6, 5, 2, LIME, 90), (12, 11, 6.4, 7, 4, LIME, 90))]; c.line([(12, 18), (12, 8)], 'f4ffd8')
@item('Catnip')
def _(c): [(c.lump(z=i).limb(SAGE, (12, 22, .9), (12 + k * 7, 8, .8)), [leaf(c, 12 + k * 7 * j / 4, 22 - 14 * j / 4, 4, 180 + 40 * k if j % 2 else -40 * k, 1.6, SAGE, i + 1) for j in range(1, 4)], c.lump(z=6, tex=lambda u, v: .9 if (int(u) + int(v)) % 2 else -.5).limb(VIOLET, (12 + k * 7, 9, 2), (12 + k * 8.4, 3, 1))) for i, k in enumerate((-1, 0, 1))]
@item('Grass', 'WildGrass')
def _(c, ramp=None, dew=True): r = ramp or DEW; [c.lump(z=i * 5 % 7).limb(r, (12 + k * 3, 21, 1.6), (12 + k * 5.6, 12, 1.4), (12 + k * 10, 4 + abs(k) * 5, .6)) for i, k in enumerate((-1, -.66, -.33, 0, .33, .66, 1))]; c.lump(z=9).limb(STEM, (8.4, 17, 1.2), (15.6, 17, 1.2)); dew and [c.mark(x, y, 'c8f4ff', 2, 2) for x, y in ((6, 9), (12, 6), (17, 10))]
made['WildGrass'] = lambda c, f=made['Grass']: f(c, GREEN, False)


def packet(c, art, col):
    """A paper bag of seed with its plant on the label."""
    c.lump(tex=fur(.3, 90, 6, 2)).slab(['5c4230', '9a7650', 'ccaa78', 'eed8a8', 'fcf0cc', 'fffcee'], [(4, 4), (20, 4), (20.6, 21), (12, 22.4), (3.4, 21)], rise=2.2); c.lump(z=2).slab(col, [(4, 3), (20, 3), (20, 7), (4, 7)], rise=1.4); c.lump(z=3).slab(['fffaf0'] * 6, [(6, 8.6), (18, 8.6), (18, 19.4), (6, 19.4)], rise=.2); art(c); [c.mark(x, y, '8a5a34') for x, y in ((3, 22), (6, 23), (20, 22))]
def dab(c, ramp, *q): [c.lump(z=6, gloss=1).ball(ramp, x, y, r) for x, y, r in q]
SEEDS = dict(GrassSeed=(DEW, lambda c: [c.lump(z=6).limb(DEW, (12, 18, 1), (12 + k * 4, 10.4, .6)) for k in (-1, 0, 1)]), CatnipSeed=(SAGE, lambda c: (c.lump(z=6).limb(SAGE, (12, 18, .8), (12, 14, .8)), dab(c, VIOLET, (12, 12, 1.8), (12, 10, 1.2)))), RedBeanSeed=(BEAN, lambda c: dab(c, BEAN, (10, 12.4, 1.8), (14, 13.6, 1.8), (11, 16.4, 1.8))),
             CucumberSeed=(CUKE, lambda c: c.lump(z=6, gloss=1).limb(CUKE, (9.4, 16.6, 1.5), (14.6, 11.6, 1.8))), TomatoSeed=(TOMATO, lambda c: (dab(c, TOMATO, (12, 14.6, 3.2)), c.mark(11, 11, '3b7d3c', 3, 1))), GrapeSeed=(GRAPE, lambda c: dab(c, GRAPE, (10, 12, 1.6), (14, 12, 1.6), (12, 14.4, 1.6), (12, 17, 1.4))),
             ChiliSeed=(CHILI, lambda c: c.lump(z=6, gloss=1).limb(CHILI, (10, 11, 1.7), (12, 14.6, 1.5), (14.6, 17, .6))), BellPepperSeed=(GOLDEN, lambda c: (dab(c, GOLDEN, (10.6, 14.4, 2.2), (13.6, 14.4, 2.2)), c.mark(12, 11, '3b7d3c', 1, 2))), LettuceSeed=(LIME, lambda c: dab(c, LIME, (10.4, 14.6, 2.2), (13.8, 14.6, 2.2), (12, 13, 2.4))), AppleSeed=(APPLE, lambda c: (dab(c, APPLE, (10.8, 14.4, 2.4), (13.4, 14.4, 2.4)), c.mark(12, 10, '724830', 1, 3), c.mark(13, 10, '62a744', 2, 1))))
for n_, (col_, art_) in SEEDS.items(): made[n_] = lambda c, a=art_, k=col_: packet(c, a, k)


def fish(c, ramp, belly, fin=None, long=1.0, beak=0, stripe=None):
    fin = fin or ramp; c.pose(-24, 12, 12); L = 7.6 * long; c.lump(z=-1).slab(fin, [(12 - L + 1, 12), (12 - L - 4, 6.6), (12 - L - 3, 12), (12 - L - 4, 17.4)], rise=1.4); c.lump(z=-2).slab(fin, [(9, 8), (12, 3.6), (16, 8)], rise=1.2)
    c.lump(gloss=.6, tex=lambda x, y: (.5 if (int(x) + (int(y) // 2)) % 3 == 0 else -.1) if x < 15 else 0, paint=(lambda u, v: belly if v > 13.6 else stripe if stripe and int(u) % 5 < 2 and u < 15 else None)).ball(ramp, 12, 12, L, 4.6); c.lump(z=4).slab(fin, [(11, 13), (7.6, 17), (13, 15)], rise=1)
    if beak: c.lump(z=1).limb(ramp, (12 + L - 1, 11.4, 1.3), (12 + L + beak, 10.6, .5))
    c.mark(12 + L - 4, 10, 'ffffff', 2, 2); c.mark(12 + L - 3, 10, '141020', 1, 2)
FISH = dict(CatchFishCommon=(SEA, CREAMY), CatchFishRare=(VIOLET, CREAMY, GOLD), IceFish=(ICE, SILVER), fish_red=(tones('d8452e'), CREAMY), fish_carp=(tones('8a7a4a'), CREAMY), fish_gold=(EMBER, GOLD, GOLD, .9), fish_marlin=(['14204c', '20407c', '2f68b0', '5a9ad8', '9cd0f4', 'e4f8ff'], SILVER, None, 1.05, 4), fish_sword=(STEEL, SILVER, None, 1, 6), SalmonMeat=None)
for n_, a_ in FISH.items():
    if a_: made[n_] = lambda c, a=a_: fish(c, *a)
def dragonfish(c, ramp=DRAGON): fish(c, ramp, GOLD, EMBER, 1.05); k = c.lump(z=5); k.limb(GOLD, (17.4, 8.6, .9), (15, 4.6, .6)); k.limb(GOLD, (19, 14, .7), (21, 18, .5)); shine(c, (4, 4))
made['fish_dragon'] = dragonfish; made['CatchFishLegendary'] = lambda c: dragonfish(c, GOLD)
@item('SalmonMeat')
def _(c): c.lump(tex=lambda x, y: 1 if int(x + y * .5) % 4 == 0 else -.1).slab(tones('f07a4a'), [(3, 14), (8, 6), (17, 4), (21, 9), (19, 16), (10, 20)], rise=3); c.line([(3, 15), (10, 21), (19, 17)], '94a8cc')
@item('FishMeat')
def _(c): c.lump(tex=lambda x, y: .8 if int(x + y * .5) % 4 == 0 else -.1).slab(tones('f4b4a0'), [(3, 14), (8, 6), (17, 4), (21, 9), (19, 16), (10, 20)], rise=3); c.line([(3, 15), (10, 21), (19, 17)], '52b8cc')
def steak(c, ramp): c.lump(tex=fur(.5, 30, 5, 2)).ball(ramp, 12, 13, 9.4, 7); c.lump(z=5, tex=fur(.5, 20, 4, 1.6, 3)).ball(ramp, 12.6, 11.6, 6.6, 4.4, rz=1.4); c.lump(z=8).ball(BONE, 8.6, 12, 2.2); c.line([(12, 8), (17, 10), (15, 14)], CREAMY[4]); c.line([(4, 10), (3, 14), (6, 18), (12, 19)], CREAMY[4])
PORK, FATTY = tones('f0868c'), tones('ffe4d0')
def bacon(c):
    """A side of bacon: rind on top, lean and fat in wavy layers."""
    c.lump(z=-1).slab(tones('b4583c'), [(2.6, 9), (16, 3.4), (21.6, 6.6), (21.6, 9), (8, 14), (2.6, 12)], rise=1.6)
    c.lump(gloss=.7, tex=fur(.3, 20, 5, 2), paint=lambda u, v: FATTY if (v - (u - 12) * -.34 + math.sin(u * .7) * .9) % 5.2 < 1.9 else None).slab(PORK, [(3, 11), (8, 13.4), (21.4, 8.6), (21.4, 16), (8.4, 21.4), (3, 18.6)], rise=2)
made['Pork'] = bacon
def venison(c):
    """A dark haunch on its bone, tied with string."""
    c.lump().limb(BONE, (15, 9, 1.5), (20, 4.4, 1.5)); c.lump().ball(BONE, 20.8, 5.4, 1.8); c.lump().ball(BONE, 19, 3.2, 1.8)
    c.lump(z=2, gloss=.6, tex=fur(.6, 35, 5, 2)).limb(tones('8c2c34'), (15.4, 9.4, 3), (9.4, 14.8, 7)); c.lump(z=6).ball(tones('e8b8a0'), 6.6, 17.4, 3.4, 3, rz=1); c.lump(z=8).ball(BONE, 6.4, 17.6, 1.5, 1.3, rz=.8)
    c.line([(9, 7.6), (13, 12), (15.4, 17)], CREAMY[4]); c.line([(12.6, 6), (16, 9.6), (18, 13)], CREAMY[4])
made['DeerMeat'] = venison
def drumstick(c, ramp): c.lump().limb(BONE, (15, 9, 1.4), (20, 4, 1.5)); c.lump().ball(BONE, 20.4, 5.4, 1.9); c.lump().ball(BONE, 18.6, 3.4, 1.9); c.lump(z=3, gloss=.8, tex=fur(.5, 40)).limb(ramp, (15, 9.6, 2.6), (9.4, 14.6, 6))
made['ChickenMeat'] = lambda c: drumstick(c, tones('f4b8a0'))
made['ChickenEgg'] = lambda c: c.lump(gloss=1).ball(['8a5a44', 'c09070', 'e4c09c', 'fae4c8', 'fff6e6', 'ffffff'], 12, 13, 7.4, 9)
@item('Honey')
def _(c): c.lump(gloss=1).ball(GOLD, 12, 14.6, 8.4, 7.6); c.lump(z=5).slab(CREAMY, [(6, 5), (18, 5), (18, 8.4), (6, 8.4)], rise=1.6); c.lump(z=6).slab(TWIG, [(7, 2.6), (17, 2.6), (17, 5.4), (7, 5.4)], rise=1.4); c.mark(9, 13, 'fff8dc', 6, 5); c.mark(11, 14, 'dc901e', 2, 3)
@item('Milk')
def _(c): bottle(c, CREAMY, tones('3f86c0')); c.mark(9, 14, '6cb0e8', 6, 3)
@item('Salt')
def _(c): c.lump(tex=lambda x, y: .8 if (int(x) * 3 + int(y) * 5) % 4 == 0 else 0).ball(SILVER, 12, 9, 7, 5); c.lump(z=3).slab(TWIG, [(3, 11), (21, 11), (17, 20.6), (7, 20.6)], rise=3)
made['FlowerFeed'] = lambda c: (sack(c, tones('9a6cb0')), [c.lump(z=6).ball(r, x, y, 2) for x, y, r in ((9, 14, PINK), (14.4, 13, GOLD), (12, 17.4, VIOLET))])
made['StrawFeed'] = lambda c: (c.lump(tex=fur(1.5, 86, 7, 1.2, 4)).slab(GOLD, [(5, 3), (19, 3), (21, 21), (3, 21)], rise=3), c.lump(z=5).limb(tones('c8463c'), (4.6, 12, 1.3), (19.4, 12, 1.3)))
def sack(c, ramp): c.lump(tex=fur(.4, 80)).ball(ramp, 12, 15, 8.6, 7.4); c.lump(z=2).limb(ramp, (9, 5.4, 1.8), (15, 5.4, 1.8)); c.lump(z=5).limb(STEM, (8.6, 8, 1.2), (15.4, 8, 1.2))
def lure(c, ramp, hook=IRON): c.lump().limb(hook, (12, 3, .9), (12, 15, .9), (14, 19.4, .9), (17.4, 18.4, .9), (18, 14.6, .8)); c.lump(z=4, gloss=1).ball(ramp, 12, 9.6, 3.6, 4.4); c.lump(z=6).ball(tones('d8452e'), 12, 6.6, 3, 2); c.mark(11, 1, 'e8e0d0', 2, 2)
made['NolandBaitBasic'] = lambda c: lure(c, CREAMY); made['NolandBaitSilver'] = lambda c: lure(c, SILVER, STEEL); made['NolandBaitGold'] = lambda c: (lure(c, GOLD, GOLD), shine(c, (18, 6)))
def tin(c, ramp, bits): c.lump().slab(ramp, [(4, 9), (20, 9), (19, 21), (5, 21)], rise=3); c.lump(z=3).ball(IRON, 12, 9, 8, 2.8, rz=1.4); [c.lump(z=5).ball(bits, x, y, 1.7) for x, y in ((8, 8.4), (12, 7.4), (16, 8.4), (11, 9.6), (14, 9.6))]; c.mark(8, 14, 'fffaf0', 8, 4); c.mark(10, 15, ramp[2], 3, 2); c.mark(13, 15, ramp[2])
made['NolandFishFoodCommon'] = lambda c: tin(c, tones('3f86c0'), TOAST); made['NolandFishFoodSpecial'] = lambda c: tin(c, tones('8a4ad0'), GOLD)


# ---- food and drink
def bottle(c, ramp, cork=TWIG): c.lump(gloss=1).slab(ramp, [(8, 9), (10, 7), (10, 3.6), (14, 3.6), (14, 7), (16, 9), (17.4, 12), (17.4, 20.6), (6.6, 20.6), (6.6, 12)], rise=4); c.lump(z=3).slab(cork, [(9.6, 1.4), (14.4, 1.4), (14.4, 4.4), (9.6, 4.4)], rise=1.4); c.mark(8, 11, 'ffffff', 1, 5)
def bowl(c, soup, bits=(), dish=POT, steam=True):
    c.lump().slab(dish, [(2, 11), (22, 11), (19, 18), (15, 21.4), (9, 21.4), (5, 18)], rise=4); c.lump(z=3).ball(dish, 12, 11, 10.4, 3.8, rz=1.4); c.lump(z=5, tex=fur(.3, 0)).ball(soup, 12, 11, 8.6, 2.8, rz=.6)
    for ramp, x, y, r in bits: c.lump(z=6).ball(ramp, x, y, r, r * .8)
    if steam: [c.line([(x, 6), (x + 1, 4), (x, 2)], 'f4f0ec') for x in (8, 14)]
def plate(c, *bits): c.lump().ball(DISH, 12, 16, 11, 5.4, rz=1.6); c.lump(z=1.6).ball(DISH, 12, 15.4, 8, 3.6, rz=.8); [d_(c) for d_ in bits]
def glass(c, ramp, top=None, straw=None): c.lump(gloss=1).slab(ramp, [(6, 6), (18, 6), (16.4, 21.4), (7.6, 21.4)], rise=4); c.line([(6, 5), (18, 5)], 'ffffff'); c.mark(8, 9, 'ffffff', 1, 7); straw and c.lump(z=5).limb(straw, (13, 7, .9), (17, 1.4, .9)); top and c.lump(z=6, gloss=1).ball(top, 6.4, 5.6, 2.8)
def cup(c, tea, dish=DISH): c.lump().ball(dish, 12, 19.4, 10, 3, rz=1.2); c.lump(z=2).slab(dish, [(4.4, 9), (17.6, 9), (16, 17), (13.4, 19), (8.6, 19), (6, 17)], rise=4); c.lump(z=1).limb(dish, (17, 11, 1), (20.4, 12, 1), (18, 16, 1)); c.lump(z=5).ball(tea, 11, 9.4, 5.6, 1.8, rz=.6); [c.line([(x, 5), (x + 1, 3), (x, 1)], 'f4f0ec') for x in (8, 13)]
heap = lambda ramp, *q, z=4: lambda c: [c.lump(z=z + i * .6, gloss=.5, tex=fur(.5, 30)).ball(ramp, *p) for i, p in enumerate(q)]
greens = lambda c: [leaf(c, 12, 15, 8, a, 2.6, LIME if a % 2 else GREEN, 3 + i % 2) for i, a in enumerate((190, 221, 250, 291, 320, 351))]
egg = lambda x=12, y=13, z=5: lambda c: (c.lump(z=z).ball(CREAMY, x, y, 5.4, 3.6, rz=1.6), c.lump(z=z + 2, gloss=1).ball(GOLD, x, y - .4, 2.4, 2))
grill = lambda ramp, y=13: lambda c: (c.lump(z=3, tex=lambda u, v: -1.6 if int(u + v) % 4 == 0 else .2).ball(ramp, 12, y, 7.6, 4.4))
sprig = lambda c: [c.mark(x, y, '62a744', 2, 1) for x, y in ((17, 17), (6, 17))]
FOOD = dict(
    MushroomSoup=lambda c: bowl(c, CREAMY, [(HIDE, 9, 10.6, 2.2), (HIDE, 14.6, 11.4, 2)]), GoldenMushroomSoup=lambda c: (bowl(c, GOLD, [(GOLD, 9, 10.4, 2.4), (CREAMY, 14.6, 11.2, 2)]), shine(c, (19, 5))), MilkSoup=lambda c: bowl(c, CREAMY, [(GREEN, 10, 11, 1.2), (GOLD, 14, 10.6, 1.4)]),
    VegStew=lambda c: bowl(c, tones('c88a3a'), [(GREEN, 8, 10.6, 2), (EMBER, 12.4, 11.6, 1.9), (LIME, 16, 10.4, 1.8)], BLACK), MeatStew=lambda c: bowl(c, ROAST, [(MEAT, 8.6, 10.6, 2.2), (EMBER, 13, 11.6, 1.8), (MEAT, 16, 10.2, 1.9)], BLACK), DeerMeatSoup=lambda c: bowl(c, ROAST, [(MEAT, 9, 10.4, 2.2), (GREEN, 14, 11.4, 1.6)]),
    BoneSoup=lambda c: (bowl(c, tones('e8d0a0')), c.lump(z=8).limb(BONE, (8, 8, 1.3), (17, 12, 1.3))), ChickenPorridge=lambda c: bowl(c, CREAMY, [(TOAST, 9, 10.6, 2), (GREEN, 13, 11.6, 1.2), (GOLD, 15.6, 10.4, 1.8)], DISH), WinterMushroomStew=lambda c: bowl(c, tones('7a9ac0'), [(ICE, 9, 10.4, 2.3), (ICE, 14.8, 11.2, 2)], BLACK), GranolaBowl=lambda c: bowl(c, CREAMY, [(TOAST, 7, 10.6, 1.6), (GRAPE, 10.4, 11.6, 1.6), (TOMATO, 13.6, 10.4, 1.6), (TOAST, 16.4, 11, 1.6)], DISH, False),
    FriedEgg=lambda c: plate(c, egg()), Omelette=lambda c: plate(c, heap(GOLD, (12, 13, 8, 3.8)), lambda c: c.line([(7, 13), (10, 12), (13, 14), (17, 12)], 'c8322a')), SaltedEggPlate=lambda c: plate(c, egg(8, 13.6), egg(16, 13, 6)), ChickenStirFry=lambda c: plate(c, heap(TOAST, (8, 13, 3), (13, 12, 3.2), (17, 14, 2.6)), heap(GREEN, (10.6, 15, 2), (15, 15.6, 1.8), z=6)), PorkChiliStirFry=lambda c: plate(c, heap(MEAT, (8, 13, 3), (13, 12, 3.2), (17, 14, 2.6)), lambda c: [c.lump(z=8, gloss=1).limb(CHILI, (x, y, 1), (x + 3, y + 1.6, .6)) for x, y in ((8, 14), (13, 11.6), (14, 15.4))]),
    PorkChiliSteak=lambda c: plate(c, grill(ROAST), lambda c: c.lump(z=8, gloss=1).limb(CHILI, (9, 12, 1.2), (14, 13.6, .7))), DragonGrillSteak=lambda c: (plate(c, grill(DRAGON)), shine(c, (19, 7), (6, 6))), GrilledPork=lambda c: plate(c, grill(ROAST), sprig), SalmonSteak=lambda c: plate(c, grill(tones('f07a4a')), sprig), GrilledChicken=lambda c: drumstick(c, TOAST), GrilledFish=lambda c: (plate(c), fish(c, ROAST, TOAST, None, .95)),
    GardenSalad=lambda c: plate(c, greens, heap(TOMATO, (9, 13, 1.9), (15, 14, 1.9), z=7)), ChickenSalad=lambda c: plate(c, greens, heap(TOAST, (9, 13, 2.2), (14.6, 13.6, 2.4), z=7)), FishSalad=lambda c: plate(c, greens, heap(tones('f07a4a'), (9, 13, 2.2), (14.6, 13.6, 2.4), z=7)), SpicyFruitSalad=lambda c: plate(c, heap(APPLE, (8, 13, 2.6)), heap(GRAPE, (12.4, 12, 2.2), (15.4, 14, 2.2), z=6), heap(CHILI, (12, 15.4, 1.6), z=8), heap(LIME, (17, 12, 2))),
    TomatoSauce=lambda c: bottle(c, TOMATO), ChiliSauce=lambda c: bottle(c, tones('e8501c'), tones('3f7a42')), AppleVinegar=lambda c: bottle(c, GOLDEN), HunterSecretSauce=lambda c: (bottle(c, tones('5a3a2a'), GOLD), c.mark(9, 14, 'fff0c8', 6, 4), c.mark(11, 15, '8a2f36', 2, 2)), WildHoneyDrink=lambda c: bottle(c, GOLD, tones('c8463c')),
    GrapeJuice=lambda c: glass(c, GRAPE, None, tones('c8463c')), MixedFruitJuice=lambda c: glass(c, EMBER, TOMATO, tones('3f86c0')), HoneyLemonDrink=lambda c: glass(c, GOLD, tones('f8e04a'), tones('3f7a42')), FruitSmoothie=lambda c: glass(c, PINK, GEM['red'], tones('ffffff')), CatnipTea=lambda c: cup(c, SAGE), CatnipHoneyTea=lambda c: cup(c, GOLD, tones('e8b0c0')),
    WarriorMeal=lambda c: plate(c, grill(ROAST, 12), heap(CREAMY, (7, 15, 2.6)), heap(TOMATO, (17, 15, 1.9), z=6)), HunterMenu=lambda c: plate(c, grill(MEAT, 12), heap(GREEN, (6.6, 15, 2.2)), heap(HIDE, (17, 15, 2.2), z=6)), RunnerMeal=lambda c: plate(c, heap(CREAMY, (9, 13, 4.4, 3.4)), heap(GOLD, (15.6, 13, 2.8)), heap(GREEN, (13, 16, 1.8), z=6)), ChefSpecialPlate=lambda c: (plate(c, heap(CREAMY, (9, 12.4, 4, 3.4)), heap(tones('f07a4a'), (15, 13, 3.4, 2.6)), sprig), shine(c, (18, 6))),
    DragonFeast=lambda c: (plate(c), drumstick(c, DRAGON), shine(c, (4, 6), (21, 19))), EggFriedRice=lambda c: bowl(c, CREAMY, [(GOLD, 8, 9.6, 1.9), (GREEN, 11.6, 10.6, 1.2), (EMBER, 14.4, 9.6, 1.4), (GOLD, 16.4, 11, 1.4)], tones('3f6fb0')), HoneyBread=lambda c: (c.lump(tex=lambda x, y: -1.2 if int(x + y * .4) % 5 == 0 else .1).ball(TOAST, 12, 14, 9.8, 6.4), c.lump(z=6, gloss=1).ball(GOLD, 12, 10, 5.6, 2.2)), TomatoPasta=lambda c: plate(c, lambda c: c.lump(z=3, tex=lambda x, y: 1 if int(math.hypot(x - 12, (y - 13) * 1.8)) % 2 else -.6).ball(GOLDEN, 12, 13, 7.4, 4.2), heap(TOMATO, (12, 11, 3, 2), z=7)),
)
made.update(FOOD)


# ---- tools
def tool(c, head, wood_, kind, trim=None):
    reach(c, 6 if kind != 'shovel' else 5); pole(c, wood_, -1 if kind != 'shovel' else 6, 20, 1.3)
    if kind == 'hoe': c.lump(z=3).slab(head, [(10, -3), (14, -3.6), (19.6, -1), (20.4, 4), (17.6, 3), (14, .8), (10, .8)], rise=2)
    if kind == 'axe': c.lump(z=3).slab(head, [(9.6, -2), (14, -2.4), (18.6, -5), (20.4, 0), (18.6, 5.6), (14, 3), (9.6, 2.6)], rise=2.6); c.line([(18, -3), (19, 0), (18, 4)], head[5])
    if kind == 'shovel': c.lump(z=2).slab(head, [(8, 6), (7.4, 0), (12, -5), (16.6, 0), (16, 6)], rise=2.6); c.lump(z=1).limb(wood_, (9, 20, 1.3), (15, 20, 1.3))
    if kind == 'sickle': c.lump(z=3).limb(head, (12, 1, 1.5), (13, -2.6, 1.8), (17, -3.6, 2), (20.6, -.4, 1.6), (21, 4.6, 1.1), (19, 8, .4)); c.line([(17, -1), (19, 1), (19, 5)], head[5])
    if trim: c.lump(z=5).limb(trim, (12, 5, 1.7), (12, 6.4, 1.7)); c.lump(z=5).limb(trim, (12, 18.6, 1.7), (12, 19.6, 1.7))
for n_, k_ in (('Hoe', 'hoe'), ('Axe', 'axe'), ('Shovel', 'shovel'), ('Sickle', 'sickle')): made[n_] = lambda c, k=k_: tool(c, IRON, TWIG, k); made['Rare' + n_] = lambda c, k=k_: (tool(c, GEM['blue'], HIDE, k, GOLD), shine(c, (20, 3)))
def can(c, ramp, trim): c.lump(z=2, gloss=.6).slab(ramp, [(5, 10), (16, 10), (17, 20.6), (4, 20.6)], rise=4); c.lump(z=4).ball(ramp, 10.5, 10, 5.8, 1.8, rz=1); c.lump().limb(ramp, (16, 17, 1.6), (21, 9, 1.2)); c.lump(z=2).ball(trim, 21, 8, 2.4, 1.8, a=-40); k = c.lump(z=1); k.limb(trim, (5, 11, 1.1), (6, 4.6, 1.1), (11, 3, 1.1), (15, 6, 1.1), (15.6, 10, 1.1)); [c.mark(x, y, '90e4fc', 1, 2) for x, y in ((20, 11), (22, 12), (21, 15))]
made['WateringCan'] = lambda c: can(c, IRON, STEEL); made['RareWateringCan'] = lambda c: (can(c, GEM['blue'], GOLD), shine(c, (4, 5))); made['AutoWateringCan'] = lambda c: can(c, tones('4f8a4a'), GOLD)
made['GoldenScissors'] = lambda c: ([c.lump(z=i * 3).slab(GOLD, [(11.4, 13), (12 + s * 4.6, 1.6), (12 + s * 6, 3.4), (13, 14)][::s], rise=1.8) for i, s in enumerate((-1, 1))], [[c.lump(z=2).ball(tones('c8463c'), 12 + s * 4.4 + math.cos(a / 8 * math.pi) * 3, 18.4 + math.sin(a / 8 * math.pi) * 3, 1.1) for a in range(16)] for s in (-1, 1)], c.lump(z=8).ball(STEEL, 12, 13, 1.4))
def rod(c, wood_, trim): c.lump().limb(wood_, (4, 21, 1.7), (9, 14, 1.3), (19, 2.6, .8)); c.line([(19, 2), (21, 8), (20, 15)], 'f0ece4'); c.lump(z=3, gloss=1).ball(trim, 9.4, 16, 2.4); c.lump(z=3, gloss=1).ball(tones('d8452e'), 20, 16.4, 2.2); c.mark(18, 15, 'ffffff', 4, 1); c.lump(z=2).limb(trim, (4, 21, 2), (5.6, 18.8, 2))
made['FishingRod'] = lambda c: rod(c, TWIG, IRON); made['RareFishingRod'] = lambda c: (rod(c, tones('3f6fb0'), GOLD), shine(c, (12, 4)))


# ---- the wedding, and stands
made['BridalDress'] = lambda c: (c.lump(tex=fur(.6, 85, 6, 1.6)).slab(CREAMY, [(9, 4), (15, 4), (14.6, 10), (21, 21.6), (3, 21.6), (9.4, 10)], rise=3.4), c.lump(z=5).limb(PINK, (9, 10.4, 1.1), (15, 10.4, 1.1)), [c.lump(z=6).ball(PINK, x, y, 1.2) for x, y in ((6, 19.6), (12, 20.4), (18, 19.6), (12, 5))])
made['GroomSuit'] = lambda c: (mail(c, tones('2f3a5a'), tones('2f3a5a'), 'cloth'), c.lump(z=7).slab(CREAMY, [(9.6, 5), (14.4, 5), (12, 13)], rise=1), c.lump(z=9).slab(tones('c8324a'), [(9, 5), (12, 6.6), (15, 5), (15, 8.4), (12, 7), (9, 8.4)], rise=1))
made['Flowers'] = lambda c: (c.lump().slab(CREAMY, [(6, 11), (18, 11), (13, 23), (11, 23)], rise=2.4), [c.lump(z=5 + i, gloss=.6, tex=lambda u, v, X=x, Y=y: .8 if round(math.hypot(u - X, v - Y)) % 2 else -.4).ball(r, x, y, 3) for i, (x, y, r) in enumerate(((7, 8, PINK), (17, 8, CREAMY), (12, 5, tones('e0405a')), (9.4, 11.4, CREAMY), (14.6, 11.4, PINK)))], [leaf(c, x, y, 5, a, 1.8, GREEN, 3) for x, y, a in ((5, 9, 200), (19, 9, -20), (12, 3, -90))])


# ---- things to put in the garden, and the animals
def flat(c, ramp, cells):
    """A paving tile seen at a slant; cells are the joints between its stones or boards."""
    P_ = lambda u, v: (12 + (u - v) * 10.4, 5 + (u + v) * 7); c.lump(z=-2).slab(ramp[:3] + ramp[:3], [P_(0, 0), P_(1, 0), (P_(1, 0)[0], P_(1, 0)[1] + 3), (P_(1, 1)[0], P_(1, 1)[1] + 3), (P_(0, 1)[0], P_(0, 1)[1] + 3), P_(0, 1)], rise=.4); g = .025
    for k, (u, v, w, h) in enumerate(cells): c.lump(z=k * .01, tex=fur(.35, 26, 5, 2, k)).slab(ramp if k % 3 else ramp[:1] + [mix(ramp[i], ramp[i + 1], .35) for i in range(1, 5)] + ramp[5:], [P_(u + g, v + g), P_(u + w - g, v + g), P_(u + w - g, v + h - g), P_(u + g, v + h - g)], rise=.9)
def low(c, ramp, top, course=3, block=6, sign=None):
    """A length of garden wall."""
    c.lump(tex=lambda x, y: -1.5 if int(y) % course == 0 or (int(x) + (int(y) // course) % 2 * block // 2) % block == 0 else noise(x / 2, y / 2, 3) - .5).slab(ramp, [(2, 8), (22, 8), (22, 21), (2, 21)], rise=1.6); c.lump(z=4).slab(top, [(1, 5), (23, 5), (23, 9), (1, 9)], rise=1.6); sign and sign(c)
def fence(c, ramp, kind):
    for x in (3.6, 20.4): c.lump(z=3, tex=fur(.5, 90)).limb(ramp, (x, 21.4, 1.8), (x, 5, 1.8)); c.lump(z=4).ball(ramp, x, 4.4, 2.1, 1.7)
    if kind == 0: [c.lump(z=1, tex=fur(.5, 0)).limb(ramp, (3, y, 1.4), (21, y, 1.4)) for y in (9, 15)]
    if kind == 1: c.lump(z=1).limb(ramp, (4, 7, 1.3), (20, 19, 1.3)); c.lump(z=2).limb(ramp, (4, 19, 1.3), (20, 7, 1.3)); c.lump(z=0).limb(ramp, (3, 6.4, 1), (21, 6.4, 1))
    if kind == 2: c.lump(z=0).limb(ramp, (3, 16, 1.2), (21, 16, 1.2)); [c.lump(z=2).slab(ramp, [(x - 1.4, 21), (x - 1.4, 9 - k), (x, 6.6 - k), (x + 1.4, 9 - k), (x + 1.4, 21)], rise=1.2) for x, k in ((7.8, 0), (12, 2), (16.2, 0))]; [c.lump(z=6).ball(r_, x, y, 1.5) for x, y, r_ in ((8, 13, PINK), (12.6, 11, CREAMY), (16, 14, PINK))]
WHITEWASH = ['5c5058', '988c90', 'ccc4bc', 'ece6d8', 'fcf8ec', 'ffffff']; BRICK = tones('b04a34'); SANDY = tones('d8a848'); halves = [(0, 0, .5, .5), (.5, 0, .5, .5), (0, .5, .5, .5), (.5, .5, .5, .5)]
made['FarmDecoSp01'] = lambda c: flat(c, STONE, halves)
made['FarmDecoSp02'] = lambda c: flat(c, STONE, [(u / 3 , v / 3, 1 / 3, 1 / 3) for u in range(3) for v in range(3)])
made['FarmDecoSp03'] = lambda c: flat(c, SEA, [(u / 4, v / 4, .25, .25) for u in range(4) for v in range(4)])
made['FarmDecoWp01'] = lambda c: flat(c, HIDE, [(0, v / 4, 1, .25) for v in range(4)])
made['FarmDecoWp02'] = lambda c: flat(c, HIDE, [(u * .5 + (k / 6 if (u + v) % 2 else 0), v * .5 + (0 if (u + v) % 2 else k / 6), 1 / 6 if (u + v) % 2 else .5, .5 if (u + v) % 2 else 1 / 6) for u in range(2) for v in range(2) for k in range(3)])
made['FarmDecoWp03'] = lambda c: flat(c, TOAST, [(u / 6, 0, 1 / 6, 1) for u in range(6)])
made['FarmDecoSf01'] = lambda c: low(c, STONE, STONE, 4, 6); made['FarmDecoSf02'] = lambda c: low(c, STONE, STONE, 6, 9); made['FarmDecoSf03'] = lambda c: low(c, STONE, STONE, 20, 30, lambda c: (c.lump(z=6).ball(STONE, 12, 15, 5, 5, rz=1.4), c.lump(z=8).slab(STONE, [(12, 11), (15, 15), (12, 19), (9, 15)], rise=1.4)))
for n_ in range(3): made[f'FarmDecoWf0{n_ + 1}'] = lambda c, k=n_: fence(c, WHITEWASH if k == 2 else HIDE, k)
made['FarmDecoBw01'] = lambda c: low(c, BRICK, BRICK, 3, 6); made['FarmDecoBw02'] = lambda c: low(c, SANDY, SANDY, 3, 6); made['FarmDecoBw03'] = lambda c: low(c, BRICK, STONE, 3, 6, lambda c: c.lump(z=6, gloss=.6).ball(STONE, 12, 15, 4.4, 4.4, rz=1.6))
made['FarmDecoCw01'] = lambda c: low(c, WHITEWASH, STONE, 40, 60); made['FarmDecoCw02'] = lambda c: low(c, WHITEWASH, WHITEWASH, 40, 60, lambda c: [c.lump(z=5).slab(WHITEWASH, [(x, 11), (x + 7, 11), (x + 7, 19), (x, 19)], rise=2) for x in (4, 13)])
made['FarmDecoCw03'] = lambda c: (low(c, WHITEWASH, BLACK, 40, 60, lambda c: [c.lump(z=5).limb(TWIG, (x, 9, .8), (x, 21, .8)) for x in (3, 12, 21)]), c.lump(z=7, tex=lambda x, y: -1 if int(x) % 3 == 0 else .3).slab(['1c2438', '34415c', '56688a', '7e94b4', 'b0c4dc', 'e0ecf8'], [(3, 3), (21, 3), (23.4, 9), (.6, 9)], rise=1.6))
def stand_lamp(c, light): c.lump().limb(IRON, (12, 22, 1.1), (12, 12, 1)); c.lump(z=1).ball(IRON, 12, 21.4, 4.4, 1.8, rz=1.4); light(c); [c.mark(x, y, 'ffe9a0') for x, y in ((3, 8), (21, 8), (5, 2), (19, 2))]
made['FarmDecoLt01'] = lambda c: stand_lamp(c, lambda c: c.lump(z=4, gloss=1.2).ball(GOLD, 12, 8, 5.4))
made['FarmDecoLt02'] = lambda c: stand_lamp(c, lambda c: (c.lump(z=4).slab(GOLD, [(8.4, 5), (15.6, 5), (14.6, 13), (9.4, 13)], rise=3), c.lump(z=6).slab(IRON, [(12, .6), (17, 5.4), (7, 5.4)], rise=2), c.lump(z=6).limb(IRON, (9, 13.4, 1), (15, 13.4, 1))))
made['FarmDecoLt03'] = lambda c: stand_lamp(c, lambda c: c.lump(z=4).slab(GOLD, [(12 + math.cos(q * math.pi / 5 - math.pi / 2) * (7.4 if q % 2 == 0 else 3.4), 8 + math.sin(q * math.pi / 5 - math.pi / 2) * (7.4 if q % 2 == 0 else 3.4)) for q in range(10)], rise=3))
eyes = lambda c, x, y, gap: [c.mark(x + s * gap, y, '181020', 1, 2) for s in (-1, 1)]
@item('AN001')
def _(c): [c.lump(z=-1).ball(ICE, x, 6.6, 4, 4.6, a=a_) for x, a_ in ((8, -25), (15.4, 25))]; c.lump(gloss=.6, paint=lambda u, v: BLACK if int(u - 1) % 5 < 2 and u < 15 else None).ball(GOLD, 11.4, 14, 8, 6.2); c.lump(z=5).ball(GOLD, 18, 13, 4, 4); c.mark(19, 12, '181020', 1, 2); c.lump(z=5).limb(BLACK, (18, 9, .6), (20, 5.6, .7))
@item('AN002')
def _(c): c.lump(z=3).limb(tones('e0402c'), (9, 5, 1.5), (12, 3, 1.9), (15, 4.4, 1.5)); c.lump(z=4, tex=fur(.4, 80)).ball(CREAMY, 12, 12.6, 8.4, 9); c.lump(z=9).slab(GOLD, [(9.4, 12), (14.6, 12), (12, 15.6)], rise=1.6); c.lump(z=8).ball(tones('e0402c'), 12, 17, 1.6, 2.2); eyes(c, 12, 9, 4)
@item('AN-NEW01')
def _(c): [c.lump(z=2).limb(BONE, (12 + s * 6, 6, 1.5), (12 + s * 9, 2.4, .8)) for s in (-1, 1)]; [c.lump(z=1).ball(HIDE, 12 + s * 9.4, 9, 3, 2) for s in (-1, 1)]; c.lump(z=4, paint=lambda u, v: HIDE if noise(u / 4, v / 4, 12) > .56 else None).ball(CREAMY, 12, 11, 7.6, 8.4); c.lump(z=8).ball(PINK, 12, 17.4, 6.4, 4.2); c.mark(9, 16, '8a3a50', 2, 2); c.mark(13, 16, '8a3a50', 2, 2); eyes(c, 12, 9, 4)
@item('AN-NEW02')
def _(c): [c.lump(z=3).slab(PINK, [(12 + s * 3, 6), (12 + s * 9.6, 1.6), (12 + s * 9, 9)][::s], rise=1.6) for s in (-1, 1)]; c.lump(z=4).ball(PINK, 12, 13, 9, 8.4); c.lump(z=8).ball(tones('e87890'), 12, 15.4, 4.4, 3.2); c.mark(9, 14, '7a2a40', 2, 3); c.mark(13, 14, '7a2a40', 2, 3); eyes(c, 12, 10, 5)


def bundle():
    """Loot that has no picture of its own."""
    c = new(); sack(c, HIDE); c.lump(z=7, gloss=1).ball(GOLD, 12, 15, 2.6); c.fire(); outline(); keep('p_loot', 12, 21)


def make_items():
    for name, draw in made.items():
        c = new(); draw(c); c.fire(); outline()
        if name.endswith('04') and name[:2] in ('WP', 'AR') or name in ('MagicFruit', 'Crystal', 'GlowingMushroom', 'HEART_T3'): lamp(12, 12, 20, 'c' if 'MG' in name or name in ('Crystal', 'GlowingMushroom') else 'v' if name in ('WP-AS04', 'MagicFruit') else 'l')
        keep('i_' + name, 12, 21)
    bundle()
