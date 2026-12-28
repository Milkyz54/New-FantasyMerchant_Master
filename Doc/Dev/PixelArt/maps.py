"""The small maps for the corner of the screen: Assets/Resources/PixelArt/Map_<zone>.png, and the marks that lie on them.

Each is the zone's own ground (run grounds.py first) seen from high above, one dot for sixteen of its pixels, with the woods, the
houses and the landmarks drawn in small where the C# layout puts them. Run from this folder:  python3 maps.py [Main|City|Forest|Lake]
"""
import math, os, random, re, sys
from PIL import Image, ImageFilter
import kit
from grounds import SCRIPTS, nums, part, read
from kit import b, begin, dark, keep, l, light, o, poly, OUT

STEP, PPU = 16, 24                                              # ground pixels to a dot
rgb = lambda s: tuple(int(s[i:i + 2], 16) for i in (0, 2, 4))
RULES = dict(Main='HomeHillLayoutRules.cs', City='CityIndoorCommercialZoneLayoutRules.cs', Forest='ForestHillLayoutRules.cs', Lake='LakeHillLayoutRules.cs')


def tone(c, up, rich):
    m = sum(c[:3]) / 3; return tuple(max(0, min(255, round((m + (v - m) * rich) * up))) for v in c[:3])


def view(zone):
    """The land from above, in few flat colours."""
    src = read(RULES[zone]); size = nums(part(src, 'ZoneScale')); middle = nums(part(src, 'ZoneCenter')); im = Image.open(os.path.join(OUT, f'Ground_{zone}.png')).convert('RGBA'); back = Image.new('RGBA', im.size, (18, 92, 116, 255)); back.alpha_composite(im)
    w, h = round(size[0] * PPU) // STEP, round(size[1] * PPU) // STEP; x0, y0 = (im.width - w * STEP) // 2, (im.height - h * STEP) // 2; small = back.crop((x0, y0, x0 + w * STEP, y0 + h * STEP)).convert('RGB').reduce(STEP).filter(ImageFilter.UnsharpMask(1.2, 130, 0))
    calm = small.filter(ImageFilter.GaussianBlur(1.3)); flat = lambda c: c[1] > c[0] * 1.06 and c[1] > c[2] * 1.2                      # grass is quieter than what is built on it
    wet = lambda c: c[2] > c[0] * 1.6 and c[2] > 34; small.putdata([tuple(round(p * .4 + q * .6) for p, q in zip(c, e)) if flat(c) and flat(e) else c for c, e in zip(small.getdata(), calm.getdata())])
    small.putdata([tuple(min(255, v) for v in (c[0] + 14, round(c[1] * 1.25) + 34, round(c[2] * 1.25) + 40)) if wet(c) else tone(c, 1.16, 1.28 if flat(c) else .98) for c in small.getdata()]); small = small.quantize(72, method=Image.MAXCOVERAGE, kmeans=2, dither=Image.NONE).convert('RGB'); spot = lambda x, y: (round(w / 2 + (x - middle[0]) * PPU / STEP), round(h / 2 - (y - middle[1]) * PPU / STEP)); return small, spot


GREENS = (('0d2a22', '1c4a2c', '34703a', '62a048'), ('123022', '275a2e', '458a3c', '86b850'), ('0f2c2a', '1d5040', '3a7c50', '6cae66'))
BLOOM = (('4a1c34', '96486c', 'd884a0', 'ffc4d0'), ('5a2c10', 'a85c20', 'e09a38', 'f8d070'))


def tree(px, x, y, kind, ramp):
    """Five dots high: a crown with the light on its left, or a fir."""
    a, c, e, f = map(rgb, ramp); rows = ('.f..', 'fee.', 'eecc', 'ccaa', '.aa.') if kind == 0 else ('.f..', '.ec.', 'eec.', 'eecc', '.aa.')
    for j, row in enumerate(rows):
        for i, q in enumerate(row): q != '.' and px(x - 2 + i, y - 4 + j, dict(a=a, c=c, e=e, f=f)[q])


def house(px, x, y, roof, big=False):
    r, w = rgb(roof), 7 if big else 5; hi, lo, wall, shade, ink = tone(r, 1.35, 1), tone(r, .62, 1), rgb('ecd6a4'), rgb('b08c60'), rgb('241620'); h = w // 2
    for j in range(h + 1): [px(x + i, y - h - 2 + j, ink if abs(i) > j else hi if i < 0 else r if i == 0 else lo) for i in range(-j - 1, j + 2)]
    for j in range(2 if not big else 3): [px(x + i, y - 1 + j, ink if abs(i) == h + 0 and j > 9 else wall if i < 1 else shade) for i in range(-h, h + 1)]
    px(x, y, rgb('5c2c1e')); px(x, y + (1 if big else 0), rgb('5c2c1e')); [px(x + i, y + (2 if big else 1), ink) for i in range(-h, h + 1)]


def paint(zone):
    im, spot = view(zone); W, H = im.size; dots = im.load(); random.seed(len(zone) * 31 + 7); hill = read({'Main': 'HomeHillLayoutRules.cs', 'City': 'MarketHillLayoutRules.cs', 'Forest': 'ForestHillLayoutRules.cs', 'Lake': 'LakeHill.cs'}[zone])
    def px(x, y, c):
        if 0 <= x < W and 0 <= y < H: dots[int(x), int(y)] = c
    green = lambda c: c[1] > c[0] * 1.12 and c[1] > c[2] * 1.12; land = im.copy().load(); taken = []
    houses = []
    if zone == 'City':
        houses += [(-30 + 6 * c, 6.4 - 8.6 * r, ('c8503c', '4c78a8', 'd89030', '4a9088', '9c5890')[(c + r * 2) % 5], True) for r in range(3) for c in range(5)]
        houses += [(float(x), float(y), ('a85038', '5878a0', 'b88838', '5c8858', '8c5c80')[int(k) % 5], False) for k, x, y in re.findall(r'new\((\d), (-?[\d.]+)f, (-?[\d.]+)f\)', hill)]
    if zone == 'Lake':
        houses += [(float(x), float(y), 'd8b060' if n[0] == 'hu' else 'c05c40', n[0] != 'hu') for *n, x, y in re.findall(r'\("(hu|ho)(?:t|me)(\d)", new\((-?[\d.]+)f, (-?[\d.]+)f\)\)', hill)] + [(-13.5, .2, '3c8ca8', True)]
    if zone == 'Forest': houses += [(*nums(part(hill, 'Cabin')), 'a06038', True)]
    marks = []; pens = []
    if zone == 'Main':
        yard = read('HomeYardLayoutRules.cs'); houses += [(*nums(re.search(r'\["%s"\] = new\(new\([^)]*\), new\(([^)]*)\)' % name, yard).group(1)), roof, big) for name, roof, big in (('House', 'c8503c', True), ('Warehouse', '5878a0', True), ('CraftingStation', 'b88838', True))]
        marks += [('mill', *nums(part(hill, 'Mill'))), ('tent', *nums(part(hill, 'Camp')))]; pens = [list(map(float, q)) for q in re.findall(r'MinMaxRect\((-?[\d.]+)f?, (-?[\d.]+)f?, (-?[\d.]+)f?, (-?[\d.]+)f?\)', part(yard, 'AnimalClearings'))]
        beds = [list(map(float, q)) for q in re.findall(r'MinMaxRect\((-?[\d.]+)f?, (-?[\d.]+)f?, (-?[\d.]+)f?, (-?[\d.]+)f?\)', part(hill, 'Fields'))]
        for (x0, y0, x1, y1), (lo, hi) in zip(beds, (('b88428', 'f0cc60'), ('6c4c94', 'b490dc'), ('a87820', 'ffd848'))):
            (i0, j0), (i1, j1) = spot(x0, y1), spot(x1, y0); [px(i, j, rgb(hi if (j - j0) % 2 == 0 and (i * 7 + j * 3) % 5 else lo)) for j in range(j0, j1) for i in range(i0, i1)]
        x0, y0, x1, y1 = map(float, re.search(r'Orchard = Rect\.MinMaxRect\((-?[\d.]+)f, (-?[\d.]+)f, (-?[\d.]+)f, (-?[\d.]+)f\)', hill).groups()); orchard = [(*spot(x, y), k) for k, y in enumerate((y1, (y0 * 2 + y1 * 4) / 6, (y0 + y1) / 2, (y0 * 4 + y1 * 2) / 6, y0)) for x in (x0 + 1, (x0 + x1) / 2, x1 - 1)]; taken += [(i, j, 4, 4) for i, j, _ in orchard]
        for x0, y0, x1, y1 in pens:
            (i0, j0), (i1, j1) = spot(x0, y1), spot(x1, y0); taken.append(((i0 + i1) / 2, (j0 + j1) / 2, (i1 - i0) / 2 + 3, (j1 - j0) / 2 + 4)); [px(i, j, rgb('d8b078' if (i + j) % 3 else '8a5c34')) for j in range(j0, j1 + 1) for i in range(i0, i1 + 1) if i in (i0, i1) or j in (j0, j1)]
    if zone == 'Forest': marks += [('elder', *nums(part(hill, 'Elder'))), ('shrine', *nums(part(hill, 'Shrine'))), ('tower', *nums(part(hill, 'Lookout'))), ('tent', *nums(part(hill, 'Camp')))]
    if zone == 'Lake': marks += [('light', 28.4, -13.1), ('elder', -45.6, 37.4), ('tower', 37.6, 37.4), ('tent', 46.4, 38.4)]
    if zone == 'City': marks += [('stand', 37, -22.2)]
    # woods: closest at the edges and wherever the land is empty
    for x, y, *_ in houses: i, j = spot(x, y); taken.append((i, j - 1, 7, 6))
    for _, x, y in marks: i, j = spot(x, y); taken.append((i, j - 3, 8, 8))
    todo = []
    for _ in range(5200):
        x, y = random.randrange(-1, W + 2), random.randrange(2, H + 3); rim = min(x, W - x, y, H - y)
        if random.random() > (1 if rim < 7 else .22 if zone == 'Main' else .16 if zone == 'City' else .7 if zone == 'Forest' else .42): continue
        near = [(x + i, y + j) for i in range(-3, 4) for j in range(-5, 2)]
        if not all(green(land[i, j]) for i, j in near if 0 <= i < W and 0 <= j < H) or any(abs(x - i) < a and abs(y - 2 - j) < c for i, j, a, c in taken): continue
        if any(abs(x - i) < 4 and abs(y - j) < 3 for i, j in todo): continue
        if zone == 'Lake' and y > H * .62 and x > W * .2: continue
        todo.append((x, y))
    for x, y in sorted(todo, key=lambda q: q[1]): tree(px, x, y, random.random() < (.5 if zone == 'Forest' else .2), random.choice(BLOOM) if random.random() < (.10 if zone != 'Forest' else .03) else random.choice(GREENS))
    for x, y, roof, big in sorted(houses, key=lambda q: -q[1]): house(px, *spot(x, y), roof, big)
    if zone == 'Main': [(tree(px, i, j, 0, GREENS[0]), [px(i + a, j + c, rgb('e85038' if k % 2 else 'ffa040')) for a, c in ((-1, -2), (1, -1))]) for i, j, k in orchard]
    ink = rgb('241620')
    for kind, x, y in marks:
        x, y = spot(x, y)
        if kind == 'elder':
            for j in range(-9, 1):
                for i in range(-6, 7): r = (i / 6.2) ** 2 + ((j + 5) / 4.4) ** 2; r < 1 and px(x + i, y + j, rgb(GREENS[1][min(3, max(0, int(3.6 - r * 1.6 - (i + j + 5) * .22)))]))
            [px(x + i, y + j, rgb('6a4028' if i < 0 else '432418')) for i in (-1, 0, 1) for j in (0, 1, 2)]
        if kind == 'shrine': [px(x + i, y - 5, rgb('d84030')) for i in range(-4, 5)]; [px(x + i, y - 3, rgb('a82c28')) for i in range(-3, 4)]; [px(x + s, y + j, rgb('d84030' if s < 0 else 'a02824')) for s in (-2, 2) for j in range(-4, 2)]
        if kind == 'tower': [px(x + s, y + j, rgb('6a4028')) for s in (-2, 2) for j in range(-3, 2)]; [px(x + i, y - 4 - j, rgb('c08850' if i < 0 else '8a5830')) for i in range(-2, 3) for j in range(3)]; [px(x + i, y - 8 + j, rgb('b84838')) for j in range(2) for i in range(-1 - j, 2 + j)]
        if kind == 'mill': [px(x + i, y + j, rgb('f0e0c0' if i < 1 else 'c0a480')) for j in range(-7, 2) for i in range(-2 - (j > -3), 3 + (j > -3))]; [px(x + i, y - 9 + j, rgb('a84838')) for j in range(3) for i in range(-1 - j, 2 + j)]; [(px(x + i, y - 6 + i, ink if i == 0 else rgb('fff4d8')), px(x + i, y - 6 - i, rgb('fff4d8') if i else ink)) for i in range(-5, 6)]
        if kind == 'tent': [px(x + i, y - 4 + j, rgb('f0dcb0' if i < 0 else 'c0a070' if i else '5c3828')) for j in range(5) for i in range(-j, j + 1)]
        if kind == 'light': [px(x + i, y + j, rgb(('f4ecdc' if i < 1 else 'c4b4a4') if (j // 2) % 2 else ('d84838' if i < 1 else 'a03028'))) for i in (-1, 0, 1) for j in range(-8, 2)]; [px(x + i, y - 9, rgb('ffe080')) for i in (-1, 0, 1)]; [px(x + i, y - 10, ink) for i in (-1, 0, 1)]
        if kind == 'stand': [px(x + i, y - 5 + j, rgb('c8503c' if (i + 9) % 2 else 'f0dcb0')) for j in range(3) for i in range(-1 - j, 2 + j)]; [px(x + s, y + j, rgb('8a5830')) for s in (-2, 0, 2) for j in range(-2, 2)]
    # the edge falls into shade, as on an old map
    for y in range(H):
        for x in range(W): e = min(x, W - 1 - x, y, H - 1 - y); e < 3 and px(x, y, tone(dots[x, y], (.55, .72, .88)[e], 1))
    im.save(os.path.join(OUT, f'Map_{zone}.png'), optimize=True); return im


# ---- what lies on the maps
def icons():
    """Marks of eleven dots: the five gates, the hero, and what matters underground. Dark rim, so that they read on any ground."""
    def rim(name):
        im = kit.im; p = im.load(); edge = [(x, y) for x in range(im.width) for y in range(im.height) if not p[x, y][3] and any(0 <= x + i < im.width and 0 <= y + j < im.height and p[x + i, y + j][3] and p[x + i, y + j][:3] != (22, 14, 24) for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1)))]
        for q in edge: p[q] = (22, 14, 24, 255)
        keep(name, im.width / 2, im.height / 2)
    begin(15, 15); b(2, 5, 3, 8, '8a8298'); b(10, 5, 3, 8, '5c5470'); b(5, 7, 5, 6, '746c84'); [b(x, 3, 1, 2, c) for x, c in ((2, 'a8a0b4'), (4, '8a8298'), (10, '746c84'), (12, '5c5470'))]; b(5, 6, 1, 1, '8a8298'); b(7, 6, 1, 1, '8a8298'); b(9, 6, 1, 1, '746c84'); b(6, 9, 3, 4, '3c1a5c'); b(7, 10, 1, 3, 'c078ff'); b(3, 7, 1, 2, 'c078ff'); b(11, 7, 1, 2, 'a060e0'); rim('map_dungeon')
    begin(15, 15); b(2, 11, 11, 2, 'c8dce0'); b(3, 6, 2, 5, 'f4fcfc'); b(10, 6, 2, 5, 'a8c4cc'); b(5, 7, 5, 4, '2c8cb0'); b(6, 8, 2, 1, '98e4f0'); b(7, 10, 2, 1, '98e4f0'); b(2, 5, 11, 1, 'e8c060'); o(7, 4, 4, 3, '3090a8'); o(6, 3, 2, 1, '88dcd8'); b(7, 0, 1, 1, 'fff0a0'); rim('map_lake')
    begin(15, 15); o(7, 5, 5, 4, '2f6a38'); o(6, 4, 4, 3, '58a044'); o(5, 3, 2, 1, 'a0d060'); b(2, 7, 3, 6, '7a4a2c'); b(10, 7, 3, 6, '52301e'); b(5, 8, 5, 5, 'f0f0a0'); b(5, 7, 5, 1, '1c4028'); b(6, 9, 3, 4, 'fffbd8'); b(9, 4, 1, 1, 'ff9cc4'); b(4, 6, 1, 1, 'ffc8dc'); rim('map_forest')
    begin(15, 15); [b(2 + i * 2, 5, 2, 3 + (i % 2 == 0), 'd8443c' if i % 2 == 0 else 'fff0d0') for i in range(5)]; b(12, 5, 1, 4, 'a83030'); poly([(7, 0), (2, 5), (12, 5)], 'c03838'); poly([(7, 0), (5, 5), (8, 5)], 'fff0d0'); b(3, 9, 9, 4, '8a5830'); b(5, 9, 5, 4, 'ffcf5c'); b(7, 9, 1, 4, 'fff4c0'); rim('map_market')
    begin(15, 15); [b(7 - j, 2 + j, 1 + j * 2, 1, 'd86a3c' if j % 2 else 'e88850') for j in range(5)]; b(3, 7, 9, 6, 'f4e0b0'); b(9, 7, 3, 6, 'd0ac78'); b(6, 9, 3, 4, '7a3c24'); b(4, 9, 1, 2, '5c9cc0'); b(10, 9, 1, 2, '4c84a8'); b(10, 2, 2, 3, '8a5040'); rim('map_home')
    begin(11, 11); poly([(5, 1), (9, 5), (5, 9), (1, 5)], 'f8d048'); poly([(5, 2), (5, 8), (2, 5)], 'fff4b0'); b(4, 4, 3, 3, 'ffffff'); rim('map_hero')
    begin(5, 5); b(1, 1, 3, 3, 'f0483c'); b(1, 1, 1, 1, 'ffb0a0'); rim('map_foe')
    begin(11, 11); o(5, 4, 3, 3, 'f4ecdc'); b(3, 7, 5, 2, 'f4ecdc'); b(3, 4, 2, 2, '3c1420'); b(6, 4, 2, 2, '3c1420'); b(4, 8, 1, 1, '3c1420'); b(6, 8, 1, 1, '3c1420'); rim('map_boss')
    begin(9, 8); b(1, 1, 7, 6, 'b87030'); b(1, 1, 7, 2, 'e8a04c'); b(1, 3, 7, 1, '6a3818'); b(4, 3, 1, 2, 'fff0a0'); rim('map_chest')
    begin(9, 9); [b(1 + i * 2, 1 + i * 2, 7 - i * 2, 2, c) for i, c in enumerate(('e8e0f0', 'b8b0c8', '888098'))]; b(7, 7, 1, 1, '5c5470'); rim('map_stairs')
    begin(9, 9); o(4, 4, 3, 3, '58d8c0'); o(4, 4, 1, 1, 'e8fff4'); rim('map_exit')


if __name__ == '__main__':
    for z in sys.argv[1:] or RULES: paint(z); print(z, 'map')
