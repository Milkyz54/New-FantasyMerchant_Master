"""Puts the pictures of Pawprint Harbor into the sheets of the game and measures what nobody walks through.
    python3 paw_pack.py        writes PawTown, PawThings, PawFair, PawCats, PawFaces, PawPapers, PawHome (.png/.txt) and PawSolids.txt; paw_rooms.py writes the large ones"""
import os
import kit, longblue, pearl, paw_cats as cats, paw_home as home, paw_papers as papers, paw_things as things, paw_cakes as cakes, paw_fair as fair, paw_sweets as sweets, paw_garden as garden, paw_shows as shows

# Nothing to walk into: what lies on the ground, floats or hangs.
SOFT = ('pp_string', 'pp_moon', 'pp_wet', 'pp_ink', 'pp_own', 'pp_big', 'pp_draw', 'pp_paw', 'pp_sand', 'pp_plank', 'pp_dew', 'pp_ticket', 'pp_boat', 'pp_catnip', 'pp_tansy', 'pp_hydra', 'pp_lamp', 'pp_bowl', 'pp_heart', 'pp_spark', 'pp_mark', 'pp_name', 'pp_ring', 'pp_ball', 'pp_snack', 'pp_broth', 'pp_wish', 'pp_bottle', 'pp_dream', 'pp_fire',
        'pt_flat', 'pt_ship', 'pt_dinghy', 'pt_buoy', 'pt_float', 'pt_box', 'pt_gums', 'pt_rail',
        'pw_rim', 'pw_cup', 'pw_backlegs', 'pw_mount', 'pw_pillar', 'pw_roof', 'pw_sandbox', 'pw_picnic', 'pw_petal', 'pw_ash', 'pw_note', 'pw_twinkle', 'pw_show')
# Posts: half the width and the height of the box at the foot, and how far its middle is from the foot point. A gate has two of them.
POST, TRUNK = [(.2, .3, 0)], [(.42, .5, 0)]
POSTS = {'pp_post': POST, 'pp_post9': POST, 'pp_yarn0': POST, 'pp_yarn1': POST, 'pp_yarn2': POST, 'pp_height': POST, 'pt_signpost': POST, 'pt_cane': POST, 'pt_lolly0': POST, 'pt_lolly1': POST, 'pt_lolly2': POST, 'pp_harborbell': [(.2, .3, -.78), (.2, .3, .8)], 'pt_scratch': [(.5, .4, 0)],
         'pp_wisteria': [(.2, .3, -1.1), (.2, .3, 1.06)], 'pt_gate': [(.5, .6, -1.98), (.5, .6, 1.98)], 'pt_washing': [(.2, .3, -1.5), (.2, .3, 1.5)], 'pp_bench': [(1.4, .5, 0)], 'pp_rack': [(1.7, .3, 0)], 'pp_shop': [(.7, .5, 0)], 'pp_chair': [(.45, .4, 0)], 'pp_cardbox': [(.8, .5, 0)], 'pt_donut': [(.7, .5, 0)],
         **{'pt_' + n: TRUNK for n in ('tree0', 'tree1', 'tree2', 'tree3', 'tree4', 'willow', 'birch', 'pine0', 'pine1', 'fishtree')}, **{'pt_' + n: [(.55, .5, 0)] for n in ('clip0', 'clip1', 'topcat', 'topfish')}, **{'pt_statue%d' % n: [(.95, .8, 0)] for n in range(5)}, 'pt_teapot': [(2.5, 1.58, 0)], 'ph_light': [(1.87, 1.58, .25)],             # the lighthouse without the two sweets beside its foot: one steps over them
         'pw_parasol0': [(.25, .4, 0)], 'pw_parasol1': [(.25, .4, 0)], 'pw_board': [(.8, .3, 0)], 'pw_balloons': [(.45, .5, 0)], 'pw_swing': [(.35, .4, -1.8), (.35, .4, 1.8)], 'pw_seesaw': [(.45, .4, 0)], 'pw_yarn': [(.9, .8, 0)], 'pw_tunnel': [(1.35, .6, 0)], 'pw_slide': [(1.1, .9, -.7), (.6, .5, 1.9)]}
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
    sweets.everything(); garden.everything(); cakes.everything(); fair.everything(); shows.everything(); houses = {n: q for n, q in kit.parts.items() if n[:3] in ('ph_', 'pt_')}; low = {n: q for n, q in kit.parts.items() if n[:3] == 'pp_'}; turns = {n: q for n, q in kit.parts.items() if n[:3] == 'pw_'}; kit.parts.clear(); kit.parts.update(turns); turns = longblue.crop(kit.parts); longblue.pack(turns, 'PawFair', 1024); kit.parts.clear(); kit.parts.update(houses); houses = longblue.crop(kit.parts); longblue.pack(houses, 'PawTown'); kit.parts.clear()
    kit.parts.update(low); things.everything(); papers.small(); rest = longblue.crop(kit.parts); longblue.pack(rest, 'PawThings', 2048); kit.parts.clear(); kit.lamps.clear(); solids({**houses, **turns, **rest})
    papers.papers(); longblue.pack(longblue.crop(kit.parts), 'PawPapers', 1024); kit.parts.clear(); kit.lamps.clear(); home.furniture(); longblue.pack(longblue.crop(kit.parts), 'PawHome', 512); kit.parts.clear(); kit.lamps.clear()
    small = cats.everybody(); kit.lamps.clear(); longblue.pack(longblue.crop(small), 'PawCats', 1024); faces = {}
    for who in list(cats.CATS)[:11] + ['r_' + n for n in cats.FOLK]:
        for mood in ('', 'glad') if who[:2] == 'r_' else ('', 'glad', 'sad', 'calm', 'scared', 'asleep'): im = cats.portrait(cats.CATS[who], mood); faces['pf_' + who + ('_' + mood if mood else '')] = (im, im.width / 2, im.height, False)
    kit.lamps.clear(); longblue.pack(longblue.crop(faces), 'PawFaces')
