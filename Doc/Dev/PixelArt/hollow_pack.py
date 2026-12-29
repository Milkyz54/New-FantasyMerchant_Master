"""Puts the pictures of Plumhollow into the sheets of the game and measures what nobody walks through.
    python3 hollow_pack.py [town] [things] [folk] [cat] [cliff] [glow] [solids] [stars] [look]     all but the last two without a word; look writes hollow_solids.png with the edges drawn on"""
import os, sys
from multiprocessing import Pool
from PIL import Image, ImageDraw
import kit, longblue, pearl
import hollow_cliff as cliff, hollow_folk as folk, hollow_ground as ground, hollow_things as things, hollow_town as town, nightpaw

# Nothing to walk into: what floats, flies, lies on the ground, or hangs from its own bridge.
SOFT = ('w_', 'b_', 'n_run', 'n_wh', 'n_wagonb', 'd_', 's_', 'c_', 'g_', 'p_seal', 'h_bridgerail', 'p_rail', 'p_teafront')
# What one can walk behind: only so much of it is solid, in units over its foot.
LOW = {'p_farlight': 2.4, 'p_ting': 1.7, 'h_cha': 10.6, 'h_gu': 10.3, 'h_lian': 10.3, 'p_drum': 1.3, 'p_bell': .9, 'p_silks': .7, 'p_parasols': .7, 'p_notice': .8, 'p_table': 1.0, 'p_chess': 1.0, 'p_rock0': 1.8, 'p_rock1': 1.6, 'p_rock2': 1.2, 'p_rock3': 1.2, 'p_stove': 1.6}
# Trunks and posts: half the width and the height of the box at the foot, and how far its middle is from the foot point.
POSTS = {'n_cat': (.95, .8, .1), 'n_wagon': (2.45, 1.0, -.2), 'p_lamp': (.28, .4, 0), 'p_lamp2': (.34, .4, 0), 'p_stonelamp': (.42, .5, 0), 'p_last': (.6, .7, 0), 'p_last_dark': (.6, .7, 0), 'p_brazier': (.44, .5, 0), 'p_plum0': (.42, .5, 0), 'p_plum1': (.42, .5, 0), 'p_plum2': (.42, .5, 0),
         'p_plum0r': (.42, .5, 0), 'p_plum1r': (.42, .5, 0), 'p_plum2r': (.42, .5, 0), 'p_willow': (.6, .6, 0), 'p_pine0': (.5, .5, 0), 'p_pine1': (.5, .5, 0), 'p_bamboo0': (1.2, .7, 0), 'p_bamboo1': (.9, .7, 0), 'p_carp': (.3, .4, 0), 'p_mooring': (.34, .4, 0)}


def edges():
    """The outline of everything solid, by the picture that stands there; a picture can have several."""
    kit.parts.clear(); [q() for q in town.HOUSES.values()]; [q() for q in things.THINGS.values()]; nightpaw.paint(); out = {}; pics = longblue.crop(kit.parts)
    for n, (im, px, py, _) in pics.items():
        n, _, frame = n.partition('-')
        if frame not in ('', '0') or n.startswith(SOFT): continue
        if n in POSTS: w, h, x = POSTS[n]; out[n] = [[(x - w, 0), (x - w, h), (x + w, h), (x + w, 0)]]; continue
        if n.startswith('p_string'): w = int(n[8:]) / 48; out[n] = [[(s * w - .3, 0), (s * w - .3, .4), (s * w + .3, .4), (s * w + .3, 0)] for s in (-1, 1)]; continue
        if n == 'h_paifang': out[n] = [[(x - q, 0), (x - q, .9), (x + q, .9), (x + q, 0)] for x, q in GATE]; continue
        if n == 'h_moonwall': out[n] = [[(a, 0), (a, .7), (e, .7), (e, 0)] for a, e in MOON]; continue
        if n in LOW: cut = max(0, round(py - LOW[n] * 24)); im = im.crop((0, cut, im.width, im.height)); py -= cut
        edge = pearl.outline(im, px, py, n in ('p_table', 'p_chess'), eaves=20 if n.startswith('h_') else 14)
        if edge: out[n] = [edge]
    return out, pics


GATE = ((-5.15, .66), (-3.6, .46), (-2.12, .62), (2.08, .62), (3.6, .46), (5.1, .66)); MOON = ((-5.1, -1.35), (1.35, 5.1))


def write_edges():
    out, _ = edges(); path = os.path.join(longblue.OUT, 'HollowSolids.txt')
    open(path, 'w', newline='\n').write(''.join(n + ' ' + ' '.join(f'{x:.2f} {y:.2f}' for x, y in line) + '\n' for n in sorted(out) for line in out[n])); print('HollowSolids', len(out), 'pictures,', max(len(k) for v in out.values() for k in v), 'points at most')


def look(file='hollow_solids.png', zoom=1, wide=2000):
    out, pics = edges(); x = y = 12; row = 0; at = []; pics = {n: p for n, p in pics.items() if n.partition('-')[0] in out and n.partition('-')[2] in ('', '0')}
    for n, (im, px, py, _) in pics.items():
        if x + im.width + 12 > wide: x = 12; y += row + 22; row = 0
        at.append((n, x, y)); x += im.width + 14; row = max(row, im.height)
    sheet = Image.new('RGBA', (wide, y + row + 20), '#7f9a94'); d = ImageDraw.Draw(sheet)
    for n, x, y in at:
        im, px, py, _ = pics[n]; sheet.alpha_composite(im, (x, y))
        for line in out[n.partition('-')[0]]: d.line([(x + px + u * 24, y + py - v * 24) for u, v in line + line[:1]], fill='#00ff40', width=2)
        d.ellipse((x + px - 3, y + py - 3, x + px + 3, y + py + 3), fill='#ff00ff')
    sheet.convert('RGB').save(file); print(file, sheet.size)


def stars(n=90):
    """Finds places over the edge of the rock where one sees the sky, and writes them into PlumMap.cs."""
    import random, re
    r = random.Random(12); rock = Image.open(os.path.join(longblue.OUT, 'Hollow_Cliff.png')).convert('RGBA'); a = rock.getchannel('A').load(); out = []; path = os.path.join(ground.ROOT, 'Assets/Scripts/Plumhollow/PlumMap.cs')
    while len(out) < n:
        x, y = r.randint(8, rock.width - 9), r.randint(-52, 190)
        if any(a[x + u, y + v] > 0 for u in range(-5, 6, 5) for v in range(-5, 6, 5) if y + v >= 0) or any(abs(x - p) + abs(y - q) < 26 for p, q in out): continue
        out.append((x, y))
    cells = [f'new({x / 24 - 48:.2f}f, {30 + (792 - y) / 24:.2f}f)' for x, y in out]; rows = '\n'.join('            ' + ', '.join(cells[i:i + 8]) + ',' for i in range(0, n, 8))
    text = f'        /// <summary>Where the sky shows over the rock: here the stars stand at night. Found by Doc/Dev/PixelArt/hollow_pack.py.</summary>\n        public static readonly Vector2[] Stars =\n        {{\n{rows}\n        }};\n'; code = open(path, encoding='utf-8').read()
    if 'Vector2[] Stars' in code: code = re.sub(r'        /// <summary>Where the sky shows over the rock.*?\n        \};\n', lambda _: text, code, flags=re.S)
    else: code = code.replace('        /// <summary>x, y of one end, x, y of the other, and half the width.</summary>\n', text + '\n        /// <summary>x, y of one end, x, y of the other, and half the width.</summary>\n', 1)
    open(path, 'w', encoding='utf-8', newline='\n').write(code); print(n, 'stars')


def run(what):
    kit.parts.clear(); kit.lamps.clear()
    if what == 'town': [q() for q in town.HOUSES.values()]; longblue.pack(longblue.crop(kit.parts), 'HollowTown')
    if what == 'things': [q() for q in things.THINGS.values()]; longblue.pack(longblue.crop(kit.parts), 'HollowThings')
    if what == 'cat': nightpaw.paint(); longblue.pack(longblue.crop(kit.parts), 'Nightpaw', 1024)
    if what == 'folk': folk.make(); longblue.pack(longblue.crop(kit.parts), 'HollowFolk', 1024)
    if what == 'cliff':
        cliff.whole().save(os.path.join(longblue.OUT, 'Hollow_Cliff.png'), optimize=True); cliff.heaven_().save(os.path.join(longblue.OUT, 'Hollow_Sky.png'), optimize=True); print('Hollow_Cliff, Hollow_Sky')
    if what == 'falls':
        cliff.fall(54, 560, 3); cliff.fall(92, 600, 5); cliff.gallery(); ground.bridges(); longblue.pack(longblue.crop(kit.parts), 'HollowFalls')
    if what == 'glow': [cliff.glows(k) for k in range(5)]; longblue.pack(longblue.crop(kit.parts), 'HollowGlow')
    if what == 'solids': write_edges()
    if what == 'stars': stars()
    if what == 'look': look()


if __name__ == '__main__':
    todo = sys.argv[1:] or ['town', 'things', 'folk', 'cat', 'cliff', 'falls', 'glow', 'solids']
    if len(todo) == 1: run(todo[0])
    else:
        with Pool(min(4, len(todo))) as pool: pool.map(run, todo, chunksize=1)
