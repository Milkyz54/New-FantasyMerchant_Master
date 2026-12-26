"""Draws the third sheet, Assets/Resources/PixelArt/Extras.png with its list: the great gates of the zones and their moving parts,
the heroes' later poses, the corgi of the house, the angler's things, the marks on the small maps, the timber bridge, the builder's houses of learning and the boss doors of the dungeon. The heroes' blows have their own: blows.py.

Run from this folder with Pillow installed:  python3 extras.py
"""
import os
from multiprocessing import Pool
import bossgate, chores, corgi, finish, folk, gates, kit, labs, maps, pack, wilds

def drawn(make):
    """A painter's pictures with the last pass over them."""
    make(); return finish.all_of(kit.parts), dict(kit.lamps)


def learned():
    """The builder's houses of learning, whole and as a hammer leaves them."""
    own, _ = drawn(labs.make_labs); own.update(labs.broken(own, kit.lamps)); return own, dict(kit.lamps)


def marks(): maps.icons(); return dict(kit.parts), {}


MAKES = [(gates.moving, n) for n in gates.GATES] + [(gates.rest,), (drawn, folk.make_later), (drawn, corgi.make_corgi), (drawn, wilds.bridge), (drawn, chores.make_tackle), (marks,), (learned,), (drawn, bossgate.make_gates)]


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
