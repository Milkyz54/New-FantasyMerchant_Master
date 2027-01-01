"""The sign for tearing a building down: a mason's hammer over a wall that gives way. Lit from the top left like every sign of the game.
    python icon.py        writes demolish_20.png (on the button, as large as the signs in the HUD) and demolish_32.png (in the question), each also four times as large to look at
"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.join(HERE, '..', '..', 'Art')); sys.dont_write_bytecode = True
from card import *
BRICK, MORTAR = ramp('4c140c 84281a b84a2c dc7448 f4a474 ffd0a4'), '3a1612'


def hammer(q, k, x, y):
    """Its head in x, y, the handle down to the right; k is the size."""
    p = lambda t, s: (x + (t * .707 - s * .707) * k, y + (t * .707 + s * .707) * k)
    q.lump(z=4, soft=1).limb(WOOD, (*p(2, 0), 1.5 * k), (*p(18, 0), 1.7 * k)); q.lump(z=5, gloss=.8).limb(GOLD, (*p(16.4, 0), 2.0 * k), (*p(18.2, 0), 2.0 * k))
    q.lump(z=8, gloss=1, soft=1.4).slab(SILVER, [p(-4, -8.4), p(4, -8.4), p(4, 8.4), p(-4, 8.4)], rise=2.6 * k)
    for s in (-5.6, 5.6): q.lump(z=12, gloss=.8).limb(GOLD, (*p(-4, s), .8 * k), (*p(4, s), .8 * k))


def large(q):
    for x0, y0, x1, y1 in ((2, 25, 9, 29), (11, 25, 18, 29), (20, 25, 29, 29), (2, 19, 5, 23), (7, 20, 13, 23)): q.lump(z=1, soft=1).slab(BRICK, [(x0, y0), (x1, y0), (x1, y1), (x0, y1)], rise=1.4)
    for x, y, r in ((4, 14, 1.5), (16, 19.6, 1.3), (20, 22, 1.6)): q.lump(z=3, soft=1).ball(BRICK, x, y, r)
    hammer(q, .92, 15, 9.5)


def small(q):
    for x0, y0, x1, y1 in ((1, 15, 6, 18), (8, 15, 12, 18), (14, 16, 18, 18), (1, 11, 4, 13)): q.lump(z=1, soft=1).slab(BRICK, [(x0, y0), (x1, y0), (x1, y1), (x0, y1)], rise=1.1)
    hammer(q, .60, 9.5, 6.2)


if __name__ == '__main__':
    for n, f in ((20, small), (32, large)):
        im = model(f, size=(n, n)); im.save(os.path.join(HERE, f'demolish_{n}.png')); im.resize((n * 4, n * 4), 0).save(os.path.join(HERE, f'demolish_{n}_x4.png'))
