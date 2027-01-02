"""Small signs for the list of groups, 32 x 32 dots without a frame: all, and the ten groups."""
import math
from card import *
import hollow
from group01 import coin
from group05 import heart
from group08 import pad


def star(q): q.lump(gloss=1, soft=2).slab(GOLD, [(16 + math.sin(i * math.pi / 5) * (13 if i % 2 == 0 else 5.8), 17 - math.cos(i * math.pi / 5) * (13 if i % 2 == 0 else 5.8)) for i in range(10)], rise=4)
def cup(q):
    for s in (-1, 1): q.lump(gloss=.8, soft=1).limb(GOLD, (16 + s * 8, 7, 1.5), (16 + s * 13, 7, 1.5), (16 + s * 12.4, 13, 1.5), (16 + s * 7, 16, 1.5))
    q.lump(z=3, gloss=1, soft=2).slab(GOLD, [(7, 4), (25, 4), (24, 13), (19, 19), (13, 19), (8, 13)], rise=5); q.lump(z=2, gloss=.8).limb(GOLD, (16, 18, 2.2), (16, 24, 1.8)); q.lump(z=4, gloss=.8).slab(WOOD, [(9, 24), (23, 24), (25, 29), (7, 29)], rise=2); q.lump(z=8, gloss=1.4).ball(SCARLET, 16, 10.4, 2.8)
def trade(q): coin(q, 15, 15, 11, thick=1.8)
def farm(q): q.lump(soft=1).limb(LEAFY, (16, 29, 1.8), (16, 15, 1.5)); [q.lump(z=3, gloss=.5, soft=1).slab(LEAFY, [(16, 17), (16 + s * 5, 7), (16 + s * 13, 5), (16 + s * 12, 13), (16 + s * 6, 18)], rise=2.6) for s in (-1, 1)]; q.lump(z=5, soft=1).ball(ramp('1e100c 3a2016 5c3422 80502e a87444 cc9c64'), 16, 29, 10, 3)
def town(q): q.lump(soft=1).slab(PAPER, [(7, 15), (25, 15), (25, 28), (7, 28)], rise=1.6); q.lump(z=2, soft=1, tex=lambda u, v: -.9 if round(v) % 4 == 0 else .2).slab(ramp('3a0e10 6e1c18 a43624 d4583a f08c5c ffc490'), [(16, 3), (30, 16), (2, 16)], rise=2.4); q.mark(14, 21, '4c2a1a', 5, 8); q.mark(9, 18, 'fccc60', 3, 4); q.mark(21, 18, 'fccc60', 3, 4)
def fight(q):
    for s, z in ((1, 0), (-1, 8)): q.lump(z=z, gloss=1, soft=.6).slab(SILVER, [(16 - s * 7 - 1.6, 22), (16 + s * 9, 4), (16 + s * 12.4, 3), (16 + s * 11.6, 6), (16 - s * 7 + 1.6, 25)], rise=1.8); q.lump(z=z + 3, gloss=.9).limb(GOLD, (16 - s * 12, 20, 1.4), (16 - s * 4, 27, 1.4)); q.lump(z=z + 2).limb(LEATHER, (16 - s * 9, 24, 1.5), (16 - s * 12, 28, 1.6))
def love(q): heart(q, 16, 15.4, 13, PINK)
def pearl(q): [q.lump(z=4 - abs(i - 3) * .5, gloss=.4, soft=1).limb(ramp('5c1830 983048 d8586c f48c8c fcc4b4 ffece4') if i % 2 else ramp('7c3c50 b46070 e88c94 fcbcb8 ffe0d8 fff6f0'), (16, 27, 1.4), (16 + math.cos(a) * 13, 24 + math.sin(a) * 18, 3)) for i, a in enumerate(math.pi * (1.06 + k * .88 / 6) for k in range(7))]; q.lump(z=10, gloss=1.3).ball(ramp('6a5c94 a094c0 ccc4e0 ece8f6 ffffff ffffff'), 16, 24.6, 4.2)
def paw(q): pad(q, 16, 16.4, 1.36, VIOLET, 0, 0, .9)
def debt(q): q.lump(soft=1).slab(PAPER, [(6, 3), (26, 3), (26, 29), (22.6, 27), (19.4, 29), (16, 27), (12.6, 29), (9.4, 27), (6, 29)], rise=1.4); [q.mark(9, y, '9a7048', w, 1) for y, w in ((7, 13), (10, 10), (13, 12))]; q.lump(z=5, gloss=.9, soft=1).ball(SCARLET, 18, 20, 5); q.lump(z=8).ball(SCARLET[:5] + [SCARLET[4]], 18, 20, 2.6)
def lantern_(): hollow.lantern(16, 2, 9, string=2, tassel=True)


def all_(): return [model(cup, size=(32, 32))] + [model(f, size=(32, 32)) if f is not lantern_ else flat(f, INK, (32, 32)) for f in (trade, farm, town, fight, love, lantern_, pearl, paw, debt, star)]


if __name__ == '__main__':
    import sys
    L = all_(); im = Image.new('RGB', (len(L) * 34 * 4, 34 * 4), (46, 26, 40)); [im.paste(q.resize((128, 128), 0), (i * 136, 0), q.resize((128, 128), 0)) for i, q in enumerate(L)]; im.save(sys.argv[1])
