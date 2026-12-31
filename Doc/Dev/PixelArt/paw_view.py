"""The whole harbor as one picture, put together the way the game does it, to look at while painting.  python3 paw_view.py OUT.png"""
import os, re, sys
from PIL import Image
import kit, paw_cats as cats, paw_garden as garden, paw_cakes as cakes, paw_fair as fair, paw_sweets as sweets, paw_isle as isle, paw_things as things

num = things.num; CODE = things.CODE
def part_(name): i = CODE.index(' ' + name + ' ='); return CODE[i:CODE.index('};', i)]
def things_(name): return [(float(y), float(x), a) for a, x, y in re.findall(r'new\("(p[hptw]_\w+)", ' + num + ', ' + num, part_(name))]


FLAT = ('pt_flat', 'pw_sandbox', 'pw_picnic')
def fair_():
    """What Pawprint/PawFair.cs puts together: the wheel and the carousel, standing still."""
    import math; get = lambda n: kit.parts[n]; (wx, wy), (cx, cy) = isle.point('Wheel'), isle.point('Carousel'); hub = wy + fair.HUB / 24; out = [(wy + .02, wx, get('pw_backlegs'), hub), (wy + .01, wx, get('pw_rim-0'), hub)]
    for n in range(10): a = n * math.tau / 10; out.append((wy + .005 - n * .0001, wx + math.cos(a) * fair.WR / 24, get('pw_cup%d' % n), hub + math.sin(a) * fair.WR / 24))
    out += [(wy, wx, get('pw_legs'), wy), (cy + .9, cx, get('pw_floor'), cy)]
    for n in range(6): a = n * math.tau / 6 + .3; out.append((cy + math.sin(a) * .5, cx + math.cos(a) * 2.5, get('pw_mount%d' % n), cy + math.sin(a) * .5))
    for i, (x0, y0, x1, y1, half) in enumerate(isle.rows('Decks')[int(isle.re.search(r'Piers = (\d+)', isle.CODE).group(1)):]):                    # posts with a light at the corners of the bridges
        long = math.hypot(x1 - x0, y1 - y0); ux, uy = (x1 - x0) / long, (y1 - y0) / long; out += [(y + uy * e + ux * s * half, x + ux * e - uy * s * half, get('pt_rail%d' % (i % 3)), y + uy * e + ux * s * half) for x, y, e in ((x0, y0, -.2), (x1, y1, .2)) for s in (-1, 1)]
    return out + [(cy, cx, get('pw_pillar'), cy), (cy - .9, cx, get('pw_roof-0'), cy + 96 / 24)]


def sea(im):
    """The water as WorldSea.shader lays it, standing still."""
    far = Image.open(os.path.join(kit.OUT, 'Sea_Paw.png')).convert('L').resize(im.size, Image.BILINEAR); water = ['10_3a_68', '13_49_7c', '16_5c_92', '1a_74_a6', '23_92_b8', '3c_b2_c4', '68_ce_cc', 'a0_e4_d6']; water = [tuple(int(v, 16) for v in q.split('_')) for q in water]; tab = []
    for v in range(256): e = v - 40 + 8; tab.append((255, 255, 255) if 0 <= e < 2 else water[max(0, min(7, round(6.9 - 5.6 * min(1, max(0, e) / 185) ** .52)))])
    top = Image.merge('RGB', [far.point([q[n] for q in tab]) for n in range(3)]); im.paste(top, (0, 0), far.point([0 if v < 32 else 235 for v in range(256)])); return im


def view(out=None, people=True):
    X0, Y0, W, H = isle.numbers(re.search(r'Painted = new\(([^)]*)\)', CODE).group(1)); TOP = Y0 + H; im = Image.open(os.path.join(kit.OUT, 'Ground_Paw.png')).convert('RGBA'); things.everything(); garden.everything(); sweets.everything(); cakes.everything(); fair.everything(); im = sea(im)
    get = lambda n: kit.parts.get(n) or kit.parts[n + '-0']; put, flat = [], [(*reversed(isle.point('MoonOnWater')), get('pp_moonwater3')), (*reversed(isle.point('Yard')), get('pp_sand')), (*reversed(isle.point('Boat')), get('pp_boat'))]
    for y, x, a in things_('Houses') + things_('Laid'): (flat if a.startswith(FLAT) else put).append((y, x, get(a)))
    flat += [(y, x, get(a)) for y, x, a in things_('Afloat')]
    posts = re.findall(r'new\(' + num + ', ' + num + r'\)', part_('Posts'))
    for i, (x, y) in enumerate(posts): put.append((float(y), float(x), get('pp_post9' if i == 8 else 'pp_post')))
    for n, a in (('Drowned', 'pp_big'),): flat.append((*reversed(isle.point(n)), get(a)))
    for n, a in (('ShopCrate', 'pp_shop'), ('Bowl', 'pp_bowl')): put.append((*reversed(isle.point(n)), get(a)))
    at = isle.point; who = dict(tansy=(-24.6, 1.4), biscuit=at('Exchange'), purl=at('Loft'), kettle=at('Kitchen'), kitten=at('Stairs'), oar=at('Oar'), sal=(-1.8, 23.2), pepper=(-15.6, -24.6), smudge=(-10, -5.6), s0=(-20, -8), s3=(-25.6, -8.6), s5=(-18, -20), s8=(3, 25.6), s10=(-12, 17.9), s12=(9, -32.6), s14=(-31, 7))
    who.update(r_fisher=(-24.2, -20.9), r_yarner=(1, -28.6), r_grocer=(15.8, 27.3), r_post=(-22.9, -11.6), r_gran=(-26.6, -8.2), r_watch=(-20, -13.4), r_garden=(23.2, -5.2), r_fiddler=(-19.4, -5.4), r_miller=(-23, 23), r_painter=(17.4, -5.6), r_kid0=(14.6, 6.4), r_kid1=(15.6, 6), s4=(8.8, -.6), s6=(29.2, -.9), s7=(-13.4, 29.2), s9=(20.6, 27.6))
    for n, (x, y) in who.items() if people else (): q = cats.CATS[n]; put.append((y, x, (cats.stand(q), 21 * q.size, 36 * q.size + 1)))
    put += [(y, x, (p[0], p[1], p[2] + (at_ - y) * 24)) for y, x, p, at_ in fair_()]
    for y, x, p in sorted(flat, key=lambda v: -v[0]) + sorted(put, key=lambda v: -v[0]): im.alpha_composite(p[0].convert('RGBA'), (max(0, round((x - X0) * 24 - p[1])), max(0, round((TOP - y) * 24 - p[2]))))
    rows = re.findall(r'\(new\(' + num + ', ' + num + r'\), new\(', part_('Strings'))
    for i, (x, y) in enumerate(rows): p = get('pp_string%d' % i); im.alpha_composite(p[0], (round((float(x) - X0) * 24 - p[1]), max(0, round((TOP - float(y)) * 24 - p[2]))))
    if out: im.convert('RGB').save(out); print(out, im.size)
    return im


if __name__ == '__main__': view(sys.argv[1])
