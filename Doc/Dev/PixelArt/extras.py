"""Draws the third sheet, Assets/Resources/PixelArt/Extras.png with its list: the great gates of the zones and their moving parts,
the heroes' later poses, the corgi of the house, what the heroes' blows look like and the marks on the small maps, and the timber bridge.

Run from this folder with Pillow installed:  python3 extras.py
"""
import os
from multiprocessing import Pool
import corgi, finish, folk, gates, kit, maps, pack, skills, wilds

def drawn(make):
    """A painter's pictures with the last pass over them."""
    make(); return finish.all_of(kit.parts), dict(kit.lamps)


def blow(name):
    skills.hits() if name == 'hits' else skills.one(name); return dict(kit.parts), dict(kit.lamps)


def marks(): maps.icons(); return dict(kit.parts), {}


MAKES = [(gates.moving, n) for n in gates.GATES] + [(gates.rest,), (drawn, folk.make_later), (drawn, corgi.make_corgi), (drawn, wilds.bridge)] + [(blow, n) for n in skills.BLOWS] + [(blow, 'hits'), (marks,)]


def one(n):
    kit.parts.clear(); kit.lamps.clear(); make, *what = MAKES[n]; return make(*what)


def write():
    parts, lamps = {}, {}
    with Pool(5) as pool:
        for own, lit in pool.map(one, range(len(MAKES)), chunksize=1): parts.update(own); lamps.update(lit)
    kit.lamps.clear(); kit.lamps.update(lamps); atlas, lines, used = pack.pack(parts); atlas.save(os.path.join(kit.OUT, 'Extras.png'), optimize=True)
    with open(os.path.join(kit.OUT, 'Extras.txt'), 'w') as f: f.write('\n'.join(lines) + '\n')
    print(len(parts), 'pictures,', used, 'of', atlas.height, 'rows used')


if __name__ == '__main__': write()
