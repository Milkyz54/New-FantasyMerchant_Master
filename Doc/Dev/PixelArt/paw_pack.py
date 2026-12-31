"""Puts the pictures of Pawprint Harbor into the sheets of the game and measures what nobody walks through.
    python3 paw_pack.py        writes PawTown, PawThings, PawCats, PawFaces (.png/.txt) and PawSolids.txt"""
import os
import kit, longblue, pearl, paw_cats as cats, paw_things as things, paw_town as town

# Nothing to walk into: what lies on the ground, floats or hangs.
SOFT = ('pp_string', 'pp_moon', 'pp_wet', 'pp_ink', 'pp_own', 'pp_big', 'pp_draw', 'pp_paw', 'pp_sand', 'pp_plank', 'pp_dew', 'pp_ticket', 'pp_boat', 'pp_catnip', 'pp_tansy', 'pp_hydra', 'pp_lamp', 'pp_bowl')
# Posts: half the width and the height of the box at the foot, and how far its middle is from the foot point. An arch has two of them.
POSTS = {'pp_post': [(.2, .3, 0)], 'pp_post9': [(.2, .3, 0)], 'pp_yarn0': [(.25, .3, 0)], 'pp_yarn1': [(.25, .3, 0)], 'pp_yarn2': [(.25, .3, 0)], 'pp_mill': [(.4, .4, 0)], 'pp_height': [(.2, .3, 0)], 'pp_harborbell': [(.2, .3, -.78), (.2, .3, .8)],
         'pp_wisteria': [(.2, .3, -1.1), (.2, .3, 1.06)], 'pp_bench': [(1.4, .5, 0)], 'pp_rack': [(1.7, .3, 0)], 'pp_fountain': [(2.0, 1.2, 0)], 'pp_shop': [(.7, .5, 0)], 'pp_chair': [(.45, .4, 0)], 'pp_cardbox': [(.8, .5, 0)]}
FLOOR = 1.6                                                                       # houses are this deep: behind them one can walk


def solids(pics):
    out = {}
    for n, (im, px, py, _) in pics.items():
        n, _, frame = n.partition('-')
        if frame not in ('', '0') or n.startswith(SOFT): continue
        if n in POSTS: out[n] = [[(x - w, 0), (x - w, h), (x + w, h), (x + w, 0)] for w, h, x in POSTS[n]]; continue
        cut = max(0, round(py - FLOOR * 24)); edge = pearl.outline(im.crop((0, cut, im.width, im.height)), px, py - cut)
        if edge: out[n] = [edge]
    open(os.path.join(longblue.OUT, 'PawSolids.txt'), 'w', newline='\n').write(''.join(n + ' ' + ' '.join(f'{x:.2f} {y:.2f}' for x, y in line) + '\n' for n in sorted(out) for line in out[n])); print('PawSolids', len(out))


if __name__ == '__main__':
    town.everything(); houses = longblue.crop(kit.parts); longblue.pack(houses, 'PawTown'); lamps = dict(kit.lamps); kit.parts.clear(); kit.lamps.clear()
    things.everything(); rest = longblue.crop(kit.parts); longblue.pack(rest, 'PawThings', 1024); kit.parts.clear(); kit.lamps.clear(); solids({**houses, **rest})
    small = cats.everybody(); kit.lamps.clear(); longblue.pack(longblue.crop(small), 'PawCats', 1024); faces = {}
    for who in list(cats.CATS)[:11]:
        for mood in ('', 'glad', 'sad', 'calm', 'scared', 'asleep'): im = cats.portrait(cats.CATS[who], mood); faces['pf_' + who + ('_' + mood if mood else '')] = (im, im.width / 2, im.height, False)
    kit.lamps.clear(); longblue.pack(longblue.crop(faces), 'PawFaces')
