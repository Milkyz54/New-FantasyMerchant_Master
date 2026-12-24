"""Takes the logo of Realmora Games apart, so that the game can bring it to life (StudioLogoScene, StudioLogo.shader).

    python3 logo.py            reads realmora_source.png, writes Assets/Resources/Studio

The picture itself is never repainted: at rest the scene shows exactly the design of the owner. What is written:
    Logo.png    the picture without its frame and without the two fairies; alpha is what covers the night behind it
    Born.png    when each point appears: red and green are the time (1/2000 s), blue is what it belongs to (KINDS x 16), alpha is metal
    Halo.png    half the size: red and green are the time of the metal nearby, blue is its light, alpha the shadow of the whole
    Slope.png   red and green lean of the surface, for the light that runs over the metal; for water the way it flows; blue what glows by itself
    Fairies.png the two fairies, body and wings apart, and a speck of dust
A larger original may take the place of realmora_source.png if its proportions stay the same: SCALE is read from its width.
Needs Pillow and a C compiler once, like forge.py."""
import ctypes, hashlib, math, os, random, subprocess, tempfile
from PIL import Image, ImageChops, ImageDraw, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, '..', '..', '..', 'Assets', 'Resources', 'Studio')
KINDS = 'night ring vine letter moon sky castle land water word games line motto ornament gem'.split(); K = {n: i for i, n in enumerate(KINDS)}
W, H = 998, 992; N = W * H                      # every number below is in points of the picture as it was handed over
RING, MOON, GATE = (486, 350, 234, 270), (497, 273.5, 51), (498, 463)

# ---- the story in seconds; StudioLogoRules.cs has the same numbers and StudioLogoTests compares them ------------------------------------
STAR, CIRCLE, MOONRISE, POUR, LIGHTS, STREAM, WRITE, PACE, GAMES, MOTTO, WORLD, LAST = .95, 1.10, 2.15, 2.55, 3.55, 3.75, 2.95, 244.0, 4.60, 5.25, 5.95, 6.35


def _load():
    source = os.path.join(HERE, 'logo.c'); key = hashlib.sha1(open(source, 'rb').read()).hexdigest()[:12]; made = os.path.join(tempfile.gettempdir(), f'realmora_{key}.so')
    if not os.path.exists(made):
        part = f'{made}.{os.getpid()}'; subprocess.run([os.environ.get('CC', 'cc'), '-O3', '-ffast-math', '-shared', '-fPIC', '-o', part, source, '-lm'], check=True); os.replace(part, made)
    return ctypes.CDLL(made)


C = _load(); Floats, Bytes = ctypes.c_float * N, ctypes.c_ubyte * N
floats = lambda im: Floats(*im.convert('L').tobytes())
bytemap = lambda im: Bytes.from_buffer_copy(im.tobytes())
plane = lambda b: Image.frombytes('L', (W, H), bytes(b))


def shape(*things):
    """A mask of polygons, lines (points and width) and rounds ((x, y), r)."""
    m = Image.new('L', (W, H)); d = ImageDraw.Draw(m)
    for t in things:
        if isinstance(t, tuple): d.ellipse([t[0][0] - t[1], t[0][1] - t[1], t[0][0] + t[1], t[0][1] + t[1]], fill=255)
        elif isinstance(t[-1], (int, float)): d.line(t[:-1], fill=255, width=int(t[-1]))
        else: d.polygon(t, fill=255)
    return m


less = lambda m, r: m.filter(ImageFilter.MinFilter(r * 2 + 1)); more = lambda m, r: m.filter(ImageFilter.MaxFilter(r * 2 + 1))
both, either, but = ImageChops.multiply, ImageChops.lighter, lambda a, b: ImageChops.multiply(a, ImageChops.invert(b))

# ---- where things are -------------------------------------------------------------------------------------------------------------------
LETTER = [(331, 187), (365, 185.5), (500, 185), (537, 186), (565, 197), (590, 220), (605, 247), (609, 270), (606, 287), (595, 312), (575, 329), (550, 337), (528, 341), (550, 347), (570, 362), (590, 387),
          (607, 420), (625, 445), (642, 460), (661, 468), (647, 472), (625, 466), (600, 452), (575, 430), (555, 405), (537, 380), (522, 360), (507, 349), (480, 345), (460, 347), (440, 358), (438, 395), (433, 420),
          (412, 445), (390, 457), (365, 466), (340, 470), (325, 471), (340, 465), (357, 452), (372, 432), (381, 410), (386, 382), (386, 232), (384, 217), (375, 204), (357, 194)]
HOLE = [(440, 220), (445, 210), (460, 203), (480, 201), (505, 204), (525, 210), (545, 225), (557, 242), (562, 262), (562, 282), (555, 300), (540, 317), (522, 329), (505, 335), (475, 337), (460, 340), (440, 349)]
SPIRES = [[(497, 263), (497, 300), 2], [(490, 317), (490, 328), 2], [(504, 317), (504, 328), 2], [(482.5, 312), (482.5, 330), 1], [(497, 268), (497, 300), 3], [(497, 296), (497, 330), 9], [(482.5, 318), (482.5, 340), 2], [(482.5, 338), (482.5, 366), 6], [(496.5, 335), (496.5, 415), 12], [(483, 370), (483, 430), 10], [(468, 372), (468, 398), 2], [(462, 380), (461, 400), 3],
          [(461, 400), (461, 432), 7], [(468, 398), (468, 432), 6], [(508, 385), (508, 396), 4], [(509, 397), (509, 430), 6], [(529, 388), (529, 410), 5], [(529, 412), (529, 460), 9], [(435, 395), (435, 418), 5], [(435, 420), (435, 460), 8],
          [(472, 415), (472, 460), 7], [(418, 425), (418, 437), 4], [(417, 440), (417, 458), 7], [(554, 425), (554, 438), 4], [(553, 440), (553, 460), 7], [(542, 432), (542, 460), 5], [(448, 422), (448, 460), 6], [(478, 440), (530, 440), 6], [(440, 446), (556, 446), 14]]
GLOW = [[(452, 372), (474, 358), 4], [(446, 392), (452, 380), 4], [(512, 364), (520, 376), 4], [(540, 398), (548, 418), 4], [(520, 385), (520, 400), 3], [(562, 430), (570, 440), 3], [(426, 400), (424, 418), 2]]
LAND = [[(385, 467), (420, 466), (492, 468), (497, 474), (497, 492), (470, 497), (440, 497), (385, 500), (368, 508), (365, 490)], [(506, 468), (560, 466), (600, 470), (596, 480), (612, 510), (590, 530), (520, 528), (470, 522), (466, 516), (500, 502), (545, 488), (540, 476)]]
RIVER = [[(499, 473), (511, 487), 5], [(511, 474), (528, 488), 7], [(526, 493), (480, 505), 5], [(480, 505), (420, 518), 9], [(405, 524), (450, 536), 11], [(440, 540), (540, 546), 9], [(430, 552), (470, 556), 5], [(394, 518), (424, 548), 7], [(436, 562), (468, 566), 3], [(512, 566), (560, 560), 3], [(515, 556), (555, 548), 5]]
LEFT = [(286, 218), (324, 229), (343, 258), (356, 258), (366, 268), (374, 285), (374, 298), (340, 330), (308, 356), (296, 356), (284, 339), (270, 339), (270, 282), (277, 281), (282, 279), (283, 274), (276, 273), (272, 240)]
RIGHT = [(690, 218), (654, 229), (642, 256), (628, 258), (616, 280), (612, 298), (628, 302), (640, 312), (676, 350), (690, 350), (704, 340), (706, 280), (706, 240)]
LEFT_WING = [(292, 219), (322, 232), (339, 262), (341, 281), (318, 284), (298, 283), (274, 250), (278, 243)]; RIGHT_WING = [(684, 219), (657, 231), (645, 260), (640, 280), (662, 285), (682, 283), (702, 249), (694, 241)]
SHOULDERS = (341, 281), (640, 281)
GEMS = [((490, 87), 22, 34), ((490, 583), 17, 27), ((490, 861), 8, 13)]
diamond = lambda c, a, b: [(c[0] - a, c[1]), (c[0], c[1] - b), (c[0] + a, c[1]), (c[0], c[1] + b)]
STARS = ((490, 87), (233, 336), (739, 336), (490, 583))                    # the four points of the ring


def kinds(src):
    """What every point of the picture belongs to."""
    light = src.convert('RGB'); light = ImageChops.lighter(ImageChops.lighter(*light.split()[:2]), light.split()[2]); bright = light.point(lambda v: 255 if v > 58 else 0)
    disc, inner, band = shape(((RING[0], RING[1]), RING[3])), shape(((RING[0], RING[1]), RING[2])), None; band = but(disc, inner)
    solid = less(more(bright, 3), 3)
    red, _, blue = src.split(); warm = more(both(bright, ImageChops.subtract(red, blue).point(lambda v: 255 if v > 18 else 0)), 1)
    points = shape(*[[(c[0] - a, c[1]), (c[0] - q, c[1] - q), (c[0], c[1] - b), (c[0] + q, c[1] - q), (c[0] + a, c[1]), (c[0] + q, c[1] + q), (c[0], c[1] + b), (c[0] - q, c[1] + q)] for c, a, b, q in ((STARS[0], 60, 74, 34), (STARS[1], 48, 60, 20), (STARS[2], 48, 60, 20), (STARS[3], 48, 52, 24))],
                   [(380, 78), (460, 78), (460, 126), (380, 112)], [(520, 78), (600, 78), (600, 112), (520, 126)])
    seeds = Image.new('L', (W, H)); put = lambda n, m: seeds.paste(K[n], (0, 0), m)
    letter = but(shape(LETTER), shape(HOLE)); castle = shape(*SPIRES)
    put('sky', but(less(inner, 6), more(either(either(letter, castle), either(shape(*LAND), shape(*RIVER))), 9))); put('moon', but(shape(((MOON[0], MOON[1]), MOON[2] - 3)), more(castle, 5))); put('sky', less(but(shape(HOLE), more(shape(((MOON[0], MOON[1]), MOON[2])), 4)), 4)); put('sky', shape(*GLOW))
    put('letter', but(less(letter, 4), more(castle, 4))); put('land', less(shape(*LAND), 3)); put('water', shape(*RIVER)); put('castle', castle)
    leaves = but(but(but(solid, band), points), letter); low = shape([(150, 360), (330, 360), (330, 440), (372, 482), (380, 520), (425, 530), (430, 560), (548, 560), (555, 530), (600, 520), (598, 490), (640, 440), (640, 360), (830, 360), (830, 598), (150, 598)])
    leaves = both(both(leaves, warm), low); leaves = but(leaves, shape(LETTER)); put('vine', leaves); put('ring', less(band, 2)); put('ring', both(both(solid, points), either(warm, both(shape([(0, 0), (W, 0), (W, 420), (0, 420)]), solid))))
    v = floats(light); C.blur(W, H, v, 1); gx, gy = Floats(), Floats(); C.slope(W, H, v, gx, gy); steep = Floats(*(abs(a) + abs(b) for a, b in zip(gx, gy)))
    label = bytemap(seeds); C.shed(W, H, steep, bytemap(either(disc, points)), label); label = plane(label)
    below = shape([(90, 590), (400, 590), (440, 618), (470, 622), (490, 633), (510, 622), (540, 618), (600, 590), (900, 590), (900, 900), (90, 900)]); out = both(below, ImageChops.invert(disc)); out = but(out, points)
    label.paste(K['word'], (0, 0), out); label.paste(K['games'], (0, 0), shape([(312, 741), (674, 741), (674, 790), (312, 790)])); label.paste(K['line'], (0, 0), shape([(128, 764), (299, 764), (299, 788), (128, 788)], [(684, 764), (856, 764), (856, 788), (684, 788)]))
    label.paste(K['motto'], (0, 0), shape([(268, 796), (712, 796), (712, 833), (268, 833)])); label.paste(K['ornament'], (0, 0), shape([(260, 836), (720, 836), (720, 892), (260, 892)]))
    outside = both(both(solid, but(ImageChops.invert(disc), points)), but(ImageChops.invert(below), shape([(0, 0), (W, 0), (W, 360), (0, 360)]))); label.paste(K['vine'], (0, 0), outside)
    moon = shape(((MOON[0], MOON[1]), MOON[2] + 1)); label.paste(K['moon'], (0, 0), both(moon, label.point(lambda v: 255 if v == K['sky'] else 0)))
    # The bright rim of the metal belongs to the metal, and the dark lake to the land it lies in.
    of = lambda *n: label.point(lambda v: 255 if v in [K[k] for k in n] else 0); rim = both(both(more(of('letter'), 1), of('sky', 'moon')), light.point(lambda v: 255 if v > 26 else 0)); label.paste(K['letter'], (0, 0), rim)
    rim = both(both(more(of('vine', 'ring'), 1), of('sky')), light.point(lambda v: 255 if v > 26 else 0)); label.paste(K['vine'], (0, 0), rim)
    label.paste(K['letter'], (0, 0), both(both(more(shape(LETTER), 4), of('vine')), light.point(lambda v: 255 if v > 26 else 0)))
    label.paste(K['vine'], (0, 0), both(of('water', 'sky', 'land'), both(whole(both(warm, shape([(150, 498), (438, 498), (452, 536), (528, 536), (548, 498), (830, 498), (830, 598), (150, 598)]))), but(disc, shape(*LAND)))))
    label.paste(K['land'], (0, 0), both(of('sky'), shape([(0, 452), (W, 452), (W, H), (0, H)])))
    for c, a, b in GEMS: label.paste(K['gem'], (0, 0), shape(diamond(c, a, b)))
    return label, light, solid, disc


def born(label, light):
    """When every point appears, in seconds."""
    ids = label.tobytes(); one = lambda *n: label.point(lambda v: 255 if v in [K[k] for k in n] else 0)
    def way(kind, seeds, off=5.0):
        m = one(kind).tobytes(); cost = Floats(*(1.0 if a else off for a in m)); d = Floats(); C.ways(W, H, cost, bytemap(seeds), d); return d
    pour, stream = way('letter', shape(((334, 187), 3))), way('water', shape(((499, 471), 3)))
    sprout = way('vine', but(shape(((RING[0], RING[1]), RING[3] - 1)), shape(((RING[0], RING[1]), RING[2] + 1))), 3.0)
    full = max(pour[i] for i in range(N) if ids[i] == K['letter']); wet = max(stream[i] for i in range(N) if ids[i] == K['water'])
    random.seed(7); grain = Floats(*(random.random() for _ in range(N))); C.blur(W, H, grain, 2); time = Floats(); far = math.hypot
    turn = lambda x, y: abs(math.degrees(math.atan2(x - RING[0], RING[1] - y))) / 180
    letters = [(312, 372), (372, 450), (450, 540), (540, 610), (610, 680)]
    for i in range(N):
        k = ids[i]; x, y = i % W, i // W
        if k == 1:
            t = CIRCLE + 1.25 * turn(x, y)
            for s, (sx, sy) in enumerate(STARS):
                d = far(x - sx, y - sy)
                if d < (78, 62, 62, 56)[s] and (s in (0, 3) or abs(x - sx) + abs(y - sy) < 66 and not (RING[2] < far(x - RING[0], y - RING[1]) < RING[3] and abs(y - sy) > 40)): t = (STAR, 1.72, 1.72, 2.30)[s] + d / 260
        elif k == 2: t = CIRCLE + 1.25 * turn(x, y) + .10 + sprout[i] / 125
        elif k == 3: t = POUR + 1.15 * pour[i] / full
        elif k == 4: t = MOONRISE
        elif k == 5: t = MOONRISE + .1 + far(x - MOON[0], y - MOON[1]) / 330
        elif k == 6: t = LIGHTS + (463 - y) / 215 + abs(x - 498) / 420
        elif k == 7: t = LIGHTS + .15 + far(x - GATE[0], (y - GATE[1]) * 1.6) / 190
        elif k == 8: t = STREAM + 1.05 * stream[i] / wet
        elif k == 9: t = WRITE + abs(x - 490) / PACE + (y - 680) / 1500 + (grain[i] - .5) * .5
        elif k == 10: j = next((j for j, (a, b) in enumerate(letters) if a <= x < b), 4); t = GAMES + j * .09 + (y - 747) / 210
        elif k == 11: t = GAMES + .42 + min(abs(x - 297), abs(x - 685)) / 420
        elif k == 12: t = (MOTTO + (x - 278) / 440) if x < 503 else (WORLD + (x - 508) / 440)
        elif k == 13: t = LAST + far(x - 490, y - 861) / 520
        elif k == 14: t = STAR if y < 200 else 2.32 if y < 700 else LAST
        else: t = 0
        time[i] = t
    return time


def surface(src, label, light, solid, metal, time):
    """Lean of the metal, the way the water flows, and what gives light by itself."""
    ids = label.tobytes(); m = metal.tobytes(); off = Bytes(*(0 if a else 1 for a in m)); edge = Floats(); C.ways(W, H, Floats(*([1.0] * N)), off, edge)
    v = floats(light); smooth = floats(light); C.blur(W, H, smooth, 3); high = Floats(*(min(e, 7.0) + (a - b) * .035 for e, a, b in zip(edge, v, smooth))); C.blur(W, H, high, 1); gx, gy = Floats(), Floats(); C.slope(W, H, high, gx, gy)
    wet = Floats(*(time[i] * 400 if ids[i] == K['water'] else 0 for i in range(N))); dry = Bytes(*(0 if ids[i] == K['water'] else 1 for i in range(N))); C.fill(W, H, 1, wet, dry, 60); C.blur(W, H, wet, 4); fx, fy = Floats(), Floats(); C.slope(W, H, wet, fx, fy)
    red, _, blue = (x.tobytes() for x in src.split()); out = bytearray(N * 3); pack = lambda a: max(0, min(255, int(127.5 + a * 127.5 + .5)))
    for i in range(N):
        k = ids[i]
        if k == 8: l = math.hypot(fx[i], fy[i]) or 1; a, b = fx[i] / l, fy[i] / l
        else: a, b = (-gx[i] * .9, -gy[i] * .9) if m[i] else (0, 0)
        out[i * 3], out[i * 3 + 1] = pack(a), pack(b)
        out[i * 3 + 2] = {4: 150, 14: int(v[i]), 6: min(255, max(0, red[i] - blue[i] - 62) * 3), 8: int(max(0, v[i] - 120) * .8)}.get(k, 0)
    return Image.frombytes('RGB', (W, H), bytes(out))


def halo(light, metal, cover, time):
    """What the hot metal throws round itself, ready made: when, how much near, how much further off, and the shadow of the whole."""
    m = metal.tobytes(); v = light.tobytes(); on = lambda f: Floats(*(f(i) if m[i] > 127 else 0.0 for i in range(N)))
    when, near, far, shade = on(lambda i: time[i]), on(lambda i: 1.0), on(lambda i: 90 + v[i]), Floats(*(float(a) for a in cover.tobytes())); wide = Floats(*far)
    afar, there = Floats(*when), Floats(*near)
    for a, r in ((when, 9), (near, 9), (afar, 26), (there, 26), (far, 3), (wide, 10), (shade, 6)): C.blur(W, H, a, r)
    w, h = W // 2, H // 2; out = []
    for y in range(h):
        for x in range(w):
            i = y * 2 * W + x * 2; all = near[i] + there[i] * .04; at = (when[i] + afar[i] * .04) / all if all > 1e-6 else 30.0
            q = min(65535, int(at * 2000 + .5)); four = (i, i + 1, i + W, i + W + 1)
            out.append((q >> 8, q & 255, min(255, int(sum(far[j] * .4 + wide[j] * .8 for j in four) / 4 + .5)), min(255, int(sum(shade[j] for j in four) / 4 + .5))))
    im = Image.new('RGBA', (w, h)); im.putdata(out); return im


LINEAR = [(v / 255 / 12.92 if v < 11 else ((v / 255 + .055) / 1.055) ** 2.4) for v in range(256)]
painted = lambda v: max(0, min(255, int((v * 12.92 if v < .0031308 else 1.055 * v ** (1 / 2.4) - .055) * 255 + .5)))


def sprite(src, plate, mask):
    """Lifts something bright off the dark plate: colour and cover that give the picture back when laid over the plate (light adds up in the linear way of the game)."""
    box = mask.getbbox(); a, b, m = (x.crop(box) for x in (src, plate, mask)); out = Image.new('RGBA', a.size); q = []; top = [LINEAR[v] for v in (250, 226, 176)]; none = (214, 178, 116, 0)
    for c, d, on in zip(a.getdata(), b.getdata(), m.getdata()):
        if not on: q.append(none); continue
        c, d = [LINEAR[v] for v in c], [LINEAR[v] for v in d]; k = min(1.0, max(0.0, max((x - y) / max(.02, z - y) for x, y, z in zip(c, d, top))) ** .8)
        q.append(tuple(painted(max(0.0, y + (x - y) / k)) for x, y in zip(c, d)) + (int(k * 255 + .5),) if k > .004 else none)
    out.putdata(q); return out, box


def whole(mask, least=40):
    """The mask without its crumbs: stars and scratches near a fairy are not part of it."""
    m = bytearray(mask.tobytes()); seen = bytearray(N)
    for i in range(N):
        if not m[i] or seen[i]: continue
        heap, seen[i] = [i], 1
        for at in heap:
            for j in (at - 1, at + 1, at - W, at + W, at - W - 1, at - W + 1, at + W - 1, at + W + 1):
                if m[j] and not seen[j]: seen[j] = 1; heap.append(j)
        if len(heap) < least:
            for at in heap: m[at] = 0
    return plane(m)


def dust():
    """A soft round speck."""
    n, c = 16, 7.5; im = Image.new('RGBA', (n, n)); im.putdata([(255, 255, 255, max(0, min(255, int(255 * max(0.0, 1.15 - math.hypot(x - c, y - c) / c * 1.15) ** 1.4 + .5)))) for y in range(n) for x in range(n)]); return im


ATLAS = (512, 128)


def main():
    src = Image.open(os.path.join(HERE, 'realmora_source.png')).convert('RGB'); assert src.size == (W, H), 'a larger original: bring W, H and the outlines to its size first'
    label, light, solid, disc = kinds(src); time = born(label, light); os.makedirs(OUT, exist_ok=True); one = lambda *n: label.point(lambda v: 255 if v in [K[k] for k in n] else 0)

    # The night behind the two fairies and under the frame.
    near = light.point(lambda v: 255 if v > 24 else 0); inside = shape(((RING[0], RING[1]), RING[2] - 3)); them = [both(more(whole(both(near, both(shape(p), inside))), 2), both(shape(p), inside)) for p in (LEFT, RIGHT)]; mask = either(*them); v = (ctypes.c_float * (N * 3))(*src.tobytes()); start = src.filter(ImageFilter.GaussianBlur(9)).point(lambda a: min(a, 16)).tobytes(); m = mask.tobytes()
    for i in range(N):
        if m[i]: v[i * 3], v[i * 3 + 1], v[i * 3 + 2] = start[i * 3], start[i * 3 + 1], start[i * 3 + 2]
    C.fill(W, H, 3, v, bytemap(mask), 260); plate = Image.frombytes('RGB', (W, H), bytes(max(0, min(255, int(a + .5))) for a in v))

    metal = both(one('ring', 'vine', 'letter', 'word', 'games', 'line', 'motto', 'ornament'), either(solid, one('letter')))
    cover = ImageChops.lighter(light.point(lambda a: max(0, min(255, int((a - 20) * 7)))), less(solid, 1)).filter(ImageFilter.GaussianBlur(.6)); cover = either(both(cover, ImageChops.invert(shape([(0, 0), (19, 0), (19, H), (0, H)], [(961, 0), (W, 0), (W, H), (961, H)], [(0, 0), (W, 0), (W, 26), (0, 26)], [(0, 969), (W, 969), (W, H), (0, H)]))), but(shape(((RING[0], RING[1]), RING[2] + 3)), one('night')))
    picture = plate.copy(); picture.putalpha(cover); picture.save(os.path.join(OUT, 'Logo.png'), optimize=True)
    t = [min(65535, int(a * 2000 + .5)) for a in time]; hi, lo = Image.new('L', (W, H)), Image.new('L', (W, H)); hi.putdata([a >> 8 for a in t]); lo.putdata([a & 255 for a in t])
    Image.merge('RGBA', (hi, lo, label.point(lambda a: a * 16), metal.filter(ImageFilter.GaussianBlur(.7)))).save(os.path.join(OUT, 'Born.png'), optimize=True)
    halo(light, metal, cover, time).save(os.path.join(OUT, 'Halo.png'), optimize=True)
    surface(src, label, light, solid, metal, time).save(os.path.join(OUT, 'Slope.png'), optimize=True)

    sheet = Image.new('RGBA', ATLAS); x = y = high = 0; lines = []
    pieces = []
    for side, them_one, wing, hinge in (('Left', them[0], LEFT_WING, SHOULDERS[0]), ('Right', them[1], RIGHT_WING, SHOULDERS[1])):
        for part, cut in (('Wings', both(them_one, shape(wing))), ('Body', but(them_one, shape(wing)))): im, box = sprite(src, plate, cut); pieces.append((side + part, im, (hinge[0] - box[0], hinge[1] - box[1])))
    pieces.append(('Dust', dust(), (8.0, 8.0)))
    for n, im, (px, py) in sorted(pieces, key=lambda p: -p[1].height):
        if x + im.width + 4 > ATLAS[0]: x, y, high = 0, y + high + 4, 0
        sheet.paste(im, (x + 2, y + 2)); lines.append((n, x + 2, y + 2, im.width, im.height, px, py)); x += im.width + 4; high = max(high, im.height)
    assert y + high <= ATLAS[1], y + high
    sheet.save(os.path.join(OUT, 'Fairies.png'), optimize=True)
    for n, *a in lines: print(f'            {{ "{n}", new Piece({", ".join(str(round(b, 1)) + "f" if isinstance(b, float) else str(b) for b in a)}) }},')
    return src, label, light, solid, disc, time


if __name__ == '__main__': main()
