"""The last pass over every picture: one light, one set of colours, and outlines in a dark tone of what they surround."""
import kit

INK = tuple(bytes.fromhex(kit.ink))
KEEP = ('t_grass', 't_forest', 't_street', 't_avenue', 't_plaza', 't_dirt')           # already painted in the final colours
BUILT = ('lighthouse',)                                           # houses are shaded face by face in tudor.py
graded = {}


def grade(p):
    q = graded.get(p)
    if q: return q
    r, g, b = (v / 255 for v in p); y = .3 * r + .59 * g + .11 * b; f = (y ** 1.22 / y if y > 0 else 1) * (1.05 if y > .6 else 1); sat = 1.13; out = []
    for v, cold, warm in ((r, .035, 1.03), (g, .060, 1.0), (b, .105, .90)):
        v = (y + (v - y) * sat) * f; dim = (1 - y) ** 2 * .22; v = v * (1 - dim) + cold * dim; v *= 1 + (warm - 1) * min(1, y * 1.3); out.append(max(0, min(255, round(v * 255))))
    graded[p] = q = tuple(out); return q


def relight(im):
    """Buildings: the wall and roof away from the sun, and the foot of the wall, lie in shade. Lit panes stay bright."""
    w, h = im.size; px = im.load()
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            if a < 200 or (r > 225 and g > 140 and b < 190): continue
            f = 1.08 - .30 * (x / w) ** 1.3 - .10 * (y / h); px[x, y] = (min(255, round(r * f)), min(255, round(g * f * .99)), min(255, round(b * (f + .02))), a)


def finish(im, name=''):
    w, h = im.size; px = im.load(); new = {}
    if w >= 70 and h >= 60 and name.startswith(BUILT): relight(im)
    for y in range(h):
        for x in range(w):
            p = px[x, y]
            if p[:3] != INK or p[3] < 200: continue
            sr = sg = sb = n = 0; rim = False
            for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1), (-2, 0), (2, 0), (0, -2), (0, 2), (-1, -1), (1, 1), (1, -1), (-1, 1)):
                a, e = x + dx, y + dy
                if not (0 <= a < w and 0 <= e < h): rim = True; continue
                q = px[a, e]
                if q[3] < 200: rim = rim or abs(dx) + abs(dy) == 1
                elif q[:3] != INK: sr += q[0]; sg += q[1]; sb += q[2]; n += 1
            if not n: new[x, y] = (26, 16, 22, 255); continue
            k = .40 if rim else .30; new[x, y] = tuple(round(v / n * k + i * .28) for v, i in zip((sr, sg, sb), (38, 22, 30))) + (255,)
    for at, p in new.items(): px[at] = p
    im.putdata([(*grade(p[:3]), p[3]) if p[3] else p for p in im.getdata()]); return im


def all_of(parts):
    plain = lambda n: n in KEEP or '_soul-' in n or n.startswith('soul_') or n.startswith('hero_hair') or n.startswith(('hero_back', 't_dungeon_', 'd_lava_', 'w_'))      # hair is tinted in the game; the grounds are in their final colours
    return {n: (im if plain(n) else finish(im, n), *rest) for n, (im, *rest) in parts.items()}
