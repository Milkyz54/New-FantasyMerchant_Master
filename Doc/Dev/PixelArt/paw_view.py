"""The whole harbor as one picture, put together the way the game does it, to look at while painting.  python3 paw_view.py GROUND.png OUT.png"""
import re, sys
from PIL import Image
import kit, paw_cats as cats, paw_things as things, paw_town as town

num = things.num; CODE = things.CODE; X0, TOP = -36, 24
def view(ground, out):
    im = Image.open(ground).convert('RGBA'); town.everything(); things.everything(); put = []
    get = lambda n: kit.parts.get(n) or kit.parts[n + '-0']
    for a, x, y in re.findall(r'new\("(p[hp]_\w+)", ' + num + ', ' + num, CODE): put.append((float(y), float(x), get(a)))
    posts = re.findall(r'new\(' + num + ', ' + num + r'\)', re.search(r'Posts =\s*\{(.*?)\};', CODE, re.S).group(1))
    for i, (x, y) in enumerate(posts): put.append((float(y), float(x), get('pp_post9' if i == 8 else 'pp_post')))
    rows = re.findall(r'\(new\(' + num + ', ' + num + r'\), new\(', re.search(r'Strings =\s*\{(.*?)\n        \};', CODE, re.S).group(1)); flat = [(21.4, 15.5, get('pp_moon0')), (-19.2, -24.6, get('pp_boat')), (9.6, 5.4, get('pp_sand')), (-16.9, 31.6, get('pp_big'))]
    who = dict(tansy=(0, 7.2), biscuit=(-19.5, -9), purl=(-12, -1.9), kettle=(-3, -9.1), kitten=(18, 4.3), oar=(-29.6, -18.6), sal=(18.8, 2.4), pepper=(15.4, -4.6), smudge=(-26, -10.4))
    for n, (x, y) in who.items(): q = cats.CATS[n]; put.append((y, x, (cats.stand(q), 21 * q.size, 36 * q.size + 1)))
    for y, x, p in flat + sorted(put, key=lambda v: -v[0]): im.alpha_composite(p[0].convert('RGBA'), (max(0, round((x - X0) * 24 - p[1])), max(0, round((TOP - y) * 24 - p[2]))))
    for i, (x, y) in enumerate(rows): p = get('pp_string%d' % i); im.alpha_composite(p[0], (round((float(x) - X0) * 24 - p[1]), max(0, round((TOP - float(y)) * 24 - p[2]))))
    im.convert('RGB').save(out); print(out)


if __name__ == '__main__': view(*sys.argv[1:3])
