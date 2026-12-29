"""Three dishes made of what lives in The Long Blue, drawn with the same clay, plates and bowls as all the other food of the game: i_<ItemId>, 24 pixels.
deepfish.py packs them into LongBlueCatch.png beside the fish themselves."""
import math
from items import POT, STONE, bowl, new, plate, sprig, tones
from kit import keep, outline

CRUST = ['6a3210', 'a8601c', 'e09a34', 'fcc45c', 'ffe496', 'fff8d4']; TAIL = ['5a1024', '9c2434', 'dc4a3c', 'f8804c', 'ffbc80', 'ffe8c4']; RING = ['7a3a66', 'b86a94', 'eaa2b8', 'fcd2d8', 'fff0ee', 'ffffff']
SLAB = ['23222f', '3a3a4c', '565668', '787a88', '9c9eaa', 'c4c6d0']; BROTH = tones('f0a03c'); GREEN = tones('62a744'); RED = tones('e0402c')


def LanternShrimpTempura(c):
    """Three in their crust, with the tails out; the little lights still burn, it is dark in there."""
    plate(c, sprig)
    for i, (x0, y0, x1, y1) in enumerate(((6, 15.6, 5.4, 7), (12, 16.4, 12.2, 6), (17.8, 15.6, 18.8, 7.2))):
        dx, dy = x1 - x0, y1 - y0; far = math.hypot(dx, dy); ux, uy = dx / far, dy / far; z = 5 + (1.4 if i == 1 else 0)
        for s in (-1, 1): c.lump(z=z - .6).slab(TAIL, [(x1 - uy * .4 * s, y1 + ux * .4 * s), (x1 + ux * 4.2 - uy * 3 * s, y1 + uy * 4.2 + ux * 3 * s), (x1 + ux * 4.6 - uy * .5 * s, y1 + uy * 4.6 + ux * .5 * s)][::s], rise=1)
        c.lump(z=z, gloss=.5, tex=lambda u, v, i=i: .9 if (int(u * 1.3) * 7 + int(v * 1.1) * 5 + i) % 6 == 0 else -.7 if (int(u) * 3 + int(v) * 4 + i) % 7 == 0 else 0).limb(CRUST, (x0, y0, 3), (x0 + dx * .5, y0 + dy * .5, 2.7), (x1, y1, 1.7))


def PebbleSquidRings(c):
    """Three rings on a flat stone, since it liked stones."""
    c.lump(tex=lambda u, v: -.6 if (int(u) * 5 + int(v) * 3) % 11 == 0 else 0).slab(SLAB, [(1.6, 15), (5, 11.4), (19, 11), (22.6, 14.6), (21, 19.4), (4, 20.4)], rise=2.4)
    for i, (x, y) in enumerate(((7.2, 14.6), (16.4, 14.8), (11.8, 9.4))):
        g = c.lump(z=5 + (2 if i == 2 else 0), gloss=.5); at = [(x + 3.5 * math.cos(a * math.pi / 6), y + 2.7 * math.sin(a * math.pi / 6), 1.15) for a in range(13)]
        for a, b in zip(at, at[1:]): g.limb(RING, a, b)
    c.lump(z=9, gloss=1).limb(RED, (18.4, 9, .9), (20.8, 11, .5)); c.lump(z=9).ball(GREEN, 3.8, 12.2, 1.3, 1)


def GrumbleCrabSoup(c):
    """It sits in there as in a bath, and has something to say about the temperature."""
    bowl(c, BROTH, [(GREEN, 6.6, 11.4, 1.3), (tones('f4603c'), 17.4, 11.6, 1.4)], POT, False)
    for s in (-1, 1):
        x = 12 + s * 4.4
        c.lump(z=8).limb(TAIL, (12 + s * 2.6, 10.6, 1.1), (x, 7.4, 1.2)); c.lump(z=9, gloss=.8).ball(TAIL, x + s * .6, 5.2, 2.3, 2.7); c.lump(z=10).limb(TAIL, (x + s * 1.8, 4, .9), (x + s * .8, 1.4, .5)); c.lump(z=10).limb(TAIL, (x - s * .8, 4, .8), (x - s * .3, 1.8, .4))
    c.lump(z=7, gloss=.7).ball(TAIL, 12, 10.2, 3.6, 2.1)
    for x, look in ((9, 1), (13, 0)): c.mark(x, 9, 'ffffff', 2, 2); c.mark(x + look, 10, '1c1028', 1, 1)
    c.line([(9, 8), (10, 8)], '5a1024'); c.line([(13, 8), (14, 8)], '5a1024')


ALL = (LanternShrimpTempura, PebbleSquidRings, GrumbleCrabSoup)


def dishes():
    for draw in ALL: c = new(); draw(c); c.fire(); outline(); keep('i_' + draw.__name__, 12, 21)
