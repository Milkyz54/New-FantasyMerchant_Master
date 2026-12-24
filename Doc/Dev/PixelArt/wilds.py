"""Paths, big trees, flower beds and the kappa's waterfall pool."""
from kit import *
from leaves import LEAF, PALE, ROCK, boulder, canopy, pine, trunk
import kit


def rgb(h):
    return tuple(bytes.fromhex(h)) + (255,)


# ---- foliage ------------------------------------------------------------------------------
def trees():
    big = lambda s=0: [(44, 28, 20), (26, 40, 17), (62, 40, 17), (44, 50, 20), (31, 25, 13), (58, 24, 13), (17, 50, 10), (71, 50, 10)]
    for i, (cols, bloom, bark) in enumerate([('green', None, None), ('deep', ['fff9ce', 'ffffff'], None), ('gold', None, None), ('rose', ['ffffff', 'ffd7e2'], None), ('lime', ['ffd051'], None), ('red', None, None)]):
        begin(90, 104); g = 99; trunk(44, g, 38, 11); shade(44, g, 27, 4); canopy(big(), LEAF[cols], bloom); keep(f'grand{i}', 44, g)
    # birch: a pale stem and two light crowns
    begin(52, 84); g = 80; trunk(26, g, 46, 6, PALE)
    for y in (70, 62, 55, 49): b(23 + y % 3, y, 3, 1, ink)
    canopy([(26, 20, 14), (15, 32, 11), (37, 32, 11), (26, 40, 14)], LEAF['lime']); shade(26, g, 15, 3); keep('birch', 26, g)
    # willow, for the waterside
    begin(96, 96); g = 91; trunk(48, g, 48, 11); shade(48, g, 26, 4)
    canopy([(48, 24, 20), (30, 32, 16), (66, 32, 16), (18, 42, 11), (78, 42, 11)], LEAF['deep'])
    for i in range(34):
        x = 8 + i * 2.4 + R(-1, 1); y = 34 + abs(x - 48) * .12 + R(-3, 3); n = R(18, 36) - abs(x - 48) * .1
        if abs(x - 48) < 8: n *= .45
        l([(x, y), (x + R(-1, 1), y + n)], LEAF['deep'][0], 3); l([(x, y), (x + R(-1, 1), y + n - 1)], pick(LEAF['deep'][2:5]), 2)
        for k in range(int(n / 5)): b(x - 1 + k % 2 * 2, y + k * 5, 2, 1, LEAF['deep'][5])
    keep('willow', 48, g)
    for i, h in enumerate((80, 66)):
        begin(56, 92); pine(28, 87, h, 25); shade(28, 87, 18, 3); keep(f'fir{i}', 28, 87)
    begin(56, 92); pine(28, 87, 78, 25, True); shade(28, 87, 18, 3); keep('fir_snow', 28, 87)


# ---- flowers ------------------------------------------------------------------------------
def bloom(kind, x, y):
    """One flower with its foot on y."""
    st = pick(['3f7a48', '4f8a45', '356a44'])
    if kind == 'daisy': b(x, y - 6, 1, 6, st); b(x - 1, y - 8, 3, 3, 'ffffff'); b(x - 2, y - 7, 5, 1, 'ffffff'); b(x, y - 7, 1, 1, 'ffc93c')
    if kind == 'tulip': co = pick(['e8546d', 'ff9db0', 'ffd24d', 'b77fd8', 'ff8a4a']); b(x, y - 6, 1, 6, st); b(x - 2, y - 4, 1, 3, st); b(x - 1, y - 10, 3, 4, co); b(x - 2, y - 9, 1, 2, co); b(x + 2, y - 9, 1, 2, dark(co, .2)); b(x - 1, y - 10, 1, 3, light(co, .5))
    if kind == 'lavender': co = pick(['8f6fd1', 'a98be0', '7a5bc0']); b(x, y - 6, 1, 6, st); b(x - 1, y - 11, 2, 6, co); b(x, y - 12, 1, 7, light(co, .3)); b(x - 1, y - 9, 1, 1, 'd9c8f6')
    if kind == 'poppy': b(x, y - 6, 1, 6, st); o(x, y - 8, 2.4, 2, 'd9383f'); b(x - 1, y - 9, 2, 1, 'ff7a62'); b(x, y - 8, 1, 1, ink)
    if kind == 'bell': co = pick(['5d8fe0', '7fb0f0']); l([(x, y), (x, y - 8), (x + 2, y - 10)], st); [b(x - 1 + k % 2 * 3, y - 10 + k * 2, 2, 2, co) for k in range(3)]; b(x + 2, y - 10, 1, 1, 'dcecff')
    if kind == 'sun': b(x, y - 12, 1, 12, st); b(x - 2, y - 6, 2, 1, st); o(x, y - 14, 3.4, 3.4, 'ffc93c'); o(x, y - 14, 1.6, 1.6, '7a4a35'); b(x - 2, y - 17, 2, 1, 'fff0a0')
    if kind == 'lily': b(x, y - 7, 1, 7, st); poly([(x - 3, y - 11), (x, y - 7), (x + 3, y - 11), (x, y - 9)], 'ffffff'); b(x, y - 10, 1, 2, 'ffc93c'); b(x - 3, y - 11, 1, 1, 'ffd7e2'); b(x + 3, y - 11, 1, 1, 'ffd7e2')


def beds():
    for i, kinds in enumerate([('daisy', 'poppy'), ('tulip',), ('lavender',), ('bell', 'daisy'), ('poppy', 'sun'), ('lily', 'lavender'), ('tulip', 'daisy'), ('lily', 'bell')]):
        begin(58, 32)
        for _ in range(26): x = R(4, 53); y = R(12, 29); l([(x, y), (x + R(-2, 2), y - R(3, 6))], pick(['4b883b', '3f7a48', '6cb04a']))
        for y in range(13, 31, 3):
            inset = abs(y - 22) * 1.1
            for x in range(int(5 + inset), int(54 - inset), 5): bloom(pick(kinds), x + R(-1, 1), y + R(-1, 0))
        keep(f'bed{i}', 29, 30)
    for i, cols in enumerate((['5b6fd0', '7f97ea', 'b8c8ff'], ['c65b94', 'e98bb6', 'ffc9de'], ['d9d2ec', 'f4f0fb', 'ffffff'])):
        begin(40, 34); circles = [(12, 19, 9), (28, 19, 9), (20, 13, 10), (20, 22, 9)]
        canopy(circles, LEAF['green'])
        for x, y in [(11, 15), (20, 9), (29, 15), (15, 23), (26, 23), (20, 17)]: o(x, y, 4.4, 3.8, dark(cols[0], .2)); o(x, y, 3.6, 3, cols[0]); o(x - .6, y - .8, 2.4, 1.8, cols[1]); b(x - 2, y - 2, 2, 1, cols[2])
        shade(20, 30, 17, 2); keep(f'hydrangea{i}', 20, 31)
    begin(36, 24)
    for s in (-1, 1):
        for k in range(5):
            x1 = 18 + s * (6 + k * 2.6); y1 = 4 + k * 3.4; l([(18, 21), (18 + s * (3 + k), 10 + k * 2), (x1, y1 + 3)], '2c6b47', 2); l([(18, 20), (18 + s * (3 + k), 9 + k * 2), (x1, y1 + 2)], pick(['5fae5b', '78c462']))
            for q in range(3): b(18 + s * (3 + k + q * 2), 9 + k * 2 + q, 1, 3, '8fd37a')
    keep('fern', 18, 22)
    begin(30, 22)
    for x, y, r in [(9, 10, 6), (21, 13, 5), (15, 17, 3.4)]: b(x - 1.5, y, 4, 21 - y if y < 15 else 5, ink); b(x - 1, y, 3, 20 - y if y < 15 else 4, 'f3e6cf'); o(x, y, r + 1, r * .7 + 1, ink); o(x, y, r, r * .7, 'd9483f'); o(x - 1, y - 1, r * .6, r * .3, 'f0705a'); b(x - 3, y, 2, 1, cream); b(x + 2, y - 1, 2, 2, cream); b(x, y - 3, 2, 1, cream)
    keep('toadstools', 15, 21)
    begin(40, 26)
    for i in range(60): x = R(3, 36); l([(x, 24), (x + R(-4, 4), R(4, 16))], pick(['3f7a48', '4b883b', '6cb04a', '95ca5a']))
    keep('tallgrass', 20, 24)


# ---- paths and brooks ----------------------------------------------------------------------
THEMES = {   # rim, edge, floor, specks
 'home': ('6f9a4d', 'c39257', 'dcb27a', ['e9c690', 'cfa26a', 'f1d5a2', 'c89a62']),
 'wood': ('3b6440', '8a6a46', 'b08d5f', ['c4a273', '9d7a50', 'd0b083', '93724a']),
 'sand': ('dcb878', 'f3dfa4', 'fbeec4', ['fff8dc', 'efd9a0', 'f7e6b4', 'e8cf92']),
 'brook': ('5d6b52', '2f86b5', '45a8cf', ['7fd3e6', '59bbd8', '3a98c2', 'b9ecf4']),
}


def paths():
    """Round stamps in three layers. Laid close together along a line they join into one winding path."""
    for theme, (rim, edge, floor, specks) in THEMES.items():
        for size, r in (('trail', 25), ('lane', 16)):
            for v in range(3):
                for layer, (q, col) in enumerate(((r + 3, rim), (r, edge), (r - 3, floor))):
                    n = 2 * (r + 5) + 1; begin(n, n); m = n // 2
                    wob = [random.random() * .09 - .045 for _ in range(9)]
                    pts = []
                    for a in range(36):
                        t = a / 36 * math.tau; k = a / 4; w = wob[int(k) % 9] * (1 - k % 1) + wob[(int(k) + 1) % 9] * (k % 1)
                        pts.append((m + q * (1 + w) * math.cos(t), m + q * (1 + w) * .94 * math.sin(t)))
                    poly(pts, col)
                    if layer == 0:
                        for _ in range(r * 2):
                            t = random.random() * math.tau; x = m + q * math.cos(t); y = m + q * .94 * math.sin(t)
                            b(x, y - 1, 1, 3, pick([rim, light(rim, .2)])) if theme != 'brook' else o(x, y, R(1, 3), R(1, 2), pick(['8d8790', 'a5a4a0', '756a75']))
                    if layer == 2:
                        for _ in range(int(r * r / 11)):
                            t = random.random() * math.tau; e = q * .8 * math.sqrt(random.random()); b(m + e * math.cos(t), m + e * math.sin(t), R(2, 6) if theme == 'brook' else R(1, 4), 1, pick(specks))
                        if theme in ('home', 'wood') and v == 1: o(m + 4, m - 3, 3, 2, 'a58c74'); b(m + 2, m - 5, 3, 1, 'cbb79c')
                    keep(f'{size}_{theme}{layer}{v}', m, m)
    # stepping stones round the well
    begin(112, 72)
    for i in range(18):
        t = i * math.pi / 9; x = 56 + 46 * math.cos(t); y = 36 + 27 * math.sin(t); o(x, y, 7, 5, '8d8790'); o(x, y - 1, 6, 4, 'c3bdb2'); b(x - 3, y - 3, 5, 1, 'e6dfcf')
    keep('well_ring', 56, 36)
    for _ in range(16): pick('oaks'), R(8, 30)                                       # the first bridge's dice: the rocks drawn next keep their faces


def bridge():
    """An arched timber bridge over a brook that runs down the picture: planks worn pale in the middle, a rail on either side, lanterns on
    the posts at its ends, and footings of stone on the banks. The near rail is a picture of its own, before whoever crosses."""
    import joinery as j; from clay import noise
    W, X0, X1 = 152, 11, 141; m = (X0 + X1) / 2; lift = lambda x: 7.6 * max(0.0, 1 - ((x - m) / (m - X0)) ** 2) ** .8
    far, near = 47, 98; POSTS = [X0 + 3, X0 + 34, round(m), X1 - 35, X1 - 4]
    WARM = ['2c1410', '4c2616', '74401f', 'a06430', 'c98b48', 'e9b970']; RAIL = ['24100e', '43200f', '6d3a1c', '9a5c2c', 'c88a48', 'f2c47c']

    def put(x, y, ramp, k):
        if 0 <= x < kit.im.width and 0 <= y < kit.im.height: kit.im.putpixel((int(x), int(y)), j.tone(ramp, k))

    def beam(x0, x1, base, thick, k=0.0):
        """A rail that follows the arch, lit from above."""
        for x in range(x0, x1):
            y = round(base - lift(x))
            for e in range(thick): put(x, y + e, RAIL, (4.4 if e == 0 else .5 if e == thick - 1 else 3.0) + k + (noise(x / 7, e + base, 3) - .5) * 1.0)

    def post(x, foot, high, wide):
        y1 = round(foot - lift(x)); y0 = y1 - high
        for y in range(y0, y1):
            for a in range(wide): put(x + a, y, RAIL, (4.0 if a == 0 else .8 if a == wide - 1 else 2.8) + (noise(a, y / 5 + x, 5) - .5) * .9 - (1.0 if y > y1 - 3 else 0))
        for a in range(-1, wide + 1): put(x + a, y0 - 1, RAIL, 5.0 if a < wide - 1 else 2.0); put(x + a, y0, RAIL, 1.2)
        return y0 - 1

    def light_(x, y):
        """A lantern standing on a post."""
        b(x - 3, y - 1, 7, 1, '2c1a16'); b(x - 3, y - 9, 7, 8, '3a221a'); b(x - 2, y - 8, 5, 7, 'e08a2c'); b(x - 1, y - 7, 3, 6, 'ffcf5e'); b(x, y - 6, 1, 4, 'fffbd8')
        b(x - 4, y - 10, 9, 1, '2c1a16'); b(x - 3, y - 11, 7, 1, '8a5a34'); b(x - 1, y - 12, 3, 1, 'c88a48'); b(x, y - 13, 1, 1, '3a221a'); lamp(x, y - 5, 46)

    def ivy(x, foot, n, seed):
        dice = random.Random(seed); y = foot - lift(x)
        for _ in range(n):
            a, e = x + dice.randint(-7, 7), y + dice.randint(-3, 5); co = dice.choice(['2c5a34', '3f7a3e', '5e9a48', '86bc58']); b(a, e, 2, 2, co); b(a, e, 1, 1, light(co, .3))
        for _ in range(n // 5): a, e = x + dice.randint(-6, 6), y + dice.randint(-3, 3); co = dice.choice(['f6a0b4', 'fff2d8', 'f07a8c']); b(a, e, 2, 2, co); b(a, e, 1, 1, 'fffaf0')

    begin(W, 118); px = kit.im.load()
    # The dark under the arch, on the water; the banks at either end lie in no shade.
    for x in range(X0 + 16, X1 - 16):
        y = round(near - lift(x)) + 7
        for e in range(8):
            if e < 5 or (x + e) % 2: px[x, y + e] = (4, 14, 26, 150 - e * 14)
    # Footings: two courses of mossy blocks under each end.
    dice = random.Random(7)
    for left, right in ((X0 - 6, X0 + 19), (X1 - 19, X1 + 6)):
        for row in range(3):
            y = near + 1 + row * 5; x = left + (row % 2) * 3 + (row == 2) * 2; end = right - (row % 2) * 2 - (row == 2) * 2
            while x < end - 2:
                w = min(end - x, dice.randint(6, 9)); k = dice.uniform(-.4, .5)
                for e in range(5):
                    for a in range(w): put(x + a, y + e, ['1c1a22', '34323a', '54525a', '7c7a7c', 'a4a29a', 'cccab8'], (.4 if a == w - 1 or e == 4 else 4.2 if e == 0 else 3.6 if a == 0 else 2.8) + k + (noise(x + a, y + e, 6) - .5) * .9)
                if dice.random() < .5: b(x + dice.randint(0, 3), y, dice.randint(2, 4), 1, dice.choice(['4f7a3a', '6c9a48']))
                x += w
        shade((left + right) / 2, near + 16, (right - left) / 2 + 1, 2)
    # The far rail stands behind the planks.
    for y, thick in ((far - 15, 3), (far - 8, 2)): beam(POSTS[0], POSTS[-1] + 4, y, thick, -.5)
    tops = [post(x, far + 3, 19 if n in (0, 4) else 17, 5 if n in (0, 4) else 4) for n, x in enumerate(POSTS)]
    # Planks, each of its own tone, paler where people walk and darker down the slopes.
    x = X0
    while x < X1:
        w = min(X1 - x, dice.choice((6, 7, 7, 8))); own = dice.uniform(-.45, .45); short = dice.choice((0, 0, 0, 1)); y0, y1 = round(far - lift(x + w / 2)), round(near - lift(x + w / 2)) - short; high = y1 - y0
        for a in range(w):
            for e in range(high):
                v = e / high; slope = (x + a - m) / (m - X0); k = 3.25 + own - .55 * abs(slope) ** 2 - .35 * slope + .55 * math.exp(-((v - .55) / .26) ** 2)
                k += (noise((x + a) * 1.3 + own * 9, e / 11, 4) - .5) * 1.7 + (noise((x + a) * .9, e / 3, 8) - .5) * .5
                if a == w - 1: k = .7
                elif a == 0: k += .9
                if e < 3: k -= 1.5 - e * .4                                             # the shadow of the far rail
                if e >= high - 2: k -= .5
                put(x + a, y0 + e, WARM, k)
        for e in (5, high - 5): put(x + 1 + w // 2 - 1, y0 + e, WARM, .4); put(x + w // 2 - 1, y0 + e, WARM, 5)
        if dice.random() < .3: e = dice.randint(12, high - 14); b(x + 2, y0 + e, 2, 3, '5a3018'); b(x + 2, y0 + e + 1, 1, 1, '3a1c10')   # a knot
        x += w
    # The beam that carries the near ends, and its light upper edge.
    for x in range(X0 - 1, X1 + 1):
        y = round(near - lift(x))
        for e in range(8): put(x, y + e, RAIL, (4.7 if e == 0 else 3.3 if e < 3 else 2.5 if e < 6 else .8) + (noise(x / 9, e * .8, 9) - .5) * 1.1 - (.9 if (x - X0) % 27 in (0, 1) and e else 0))
    for n in (0, 4): light_(POSTS[n] + 2, tops[n])
    ivy(POSTS[0] + 6, far - 8, 16, 3); ivy(POSTS[4] - 1, far - 6, 13, 5)
    keep('bridge', round(m), round((far + near) / 2 - 2))

    # The near rail, seen from outside: lower than the far one looks, so the feet of whoever crosses stay in sight.
    H = 46; foot = H - 3; begin(W, H)
    for y, thick in ((foot - 13, 3), (foot - 7, 2)): beam(POSTS[0], POSTS[-1] + 4, y, thick)
    tops = [post(x, foot, 18 if n in (0, 4) else 16, 5 if n in (0, 4) else 4) for n, x in enumerate(POSTS)]
    for a, z in zip(POSTS, POSTS[1:]):                                                 # one slender upright halfway between the posts
        x = (a + z) // 2 + 2; y = round(foot - lift(x))
        for e in range(11): put(x, y - 12 + e, RAIL, 3.6); put(x + 1, y - 12 + e, RAIL, 1.2)
    for n in (0, 4): light_(POSTS[n] + 2, tops[n])
    ivy(POSTS[0] + 9, foot - 9, 20, 11); ivy(POSTS[4] - 5, foot - 9, 24, 13)
    keep('bridge_rail', round(m), foot)


# ---- the kappa's waterfall ----------------------------------------------------------------
CLIFF_W, CLIFF_H = 560, 206
FALL_W = 150
FLOW = ['0a4f63', '10778a', '2fa9b8', '8adfe4', 'eafcfc']


def still(x, y, bright):
    """A place where water falls, 0 dark to 4 white. The shader reads the alpha; the colour is what shows without it."""
    k = max(0, min(4, round(bright))); kit.im.putpixel((x, y), rgb(FLOW[k])[:3] + (246 + k,))



def crags(W, H, top, darkest='4b4a63', cw=27, ch=21):
    """Weathered rock: uneven stones, each lit on its upper left face, with dark cracks between them."""
    gx, gy = W // cw + 3, H // ch + 3
    seeds = {(i, j): ((i - 1 + (j % 2) * .5 + random.random() * .8) * cw, (j - 1 + random.random() * .8) * ch, pick(['a29a9f', '978f98', 'aea6a5', '8d8691', '9a9496'])) for i in range(gx) for j in range(gy)}
    px = kit.im.load()
    for x in range(4, W - 4):
        for y in range(max(0, round(top(x))), H - 4):
            i, j = x // cw + 1, y // ch + 1; near = []
            for q in range(i - 2, i + 3):
                for k in range(j - 2, j + 3):
                    if (q, k) in seeds: sx, sy, co = seeds[q, k]; near.append((((x - sx) / cw) ** 2 + ((y - sy) / ch) ** 2, sx, sy, co))
            near.sort(); (d1, sx, sy, co), d2 = near[0], near[1][0]; gap = math.sqrt(d2) - math.sqrt(d1); f = max(0, (y - 20) / H)
            if gap < .07: px[x, y] = rgb(mix('453c4a', '2f2b3f', f)); continue
            v = -((x - sx) / cw * .55 + (y - sy) / ch * .9) + (random.random() - .5) * .16
            col = mix(co, darkest, f * .42); col = light(col, .5) if v > .42 and gap < .34 else light(col, .22) if v > .16 else col if v > -.2 else dark(col, .22) if v > -.42 else dark(col, .4)
            px[x, y] = rgb(col)


def cliff():
    W, H = CLIFF_W, CLIFF_H; begin(W, H); m = W / 2
    def top(x):
        d = abs(x - m) + 9 * math.sin(x * .045 + 2); steps = [(0, 24), (112, 28), (134, 50), (176, 58), (196, 88), (228, 98), (244, 134), (262, 150), (278, 186), (999, 200)]
        for (a, p), (e, q) in zip(steps, steps[1:]):
            if a <= max(0, d) < e: t = (max(0, d) - a) / (e - a); y = p + (q - p) * t * t * (3 - 2 * t); break
        return y + 3 * math.sin(x * .11) + 2 * math.sin(x * .31 + 1)
    crags(W, H, top); px = kit.im.load()
    for y in range(H):                                   # dark plum rock, darker towards the foot
        for x in range(W):
            p = px[x, y]
            if p[3]: f = 1 - .25 * y / H; px[x, y] = (round(p[0] * .80 * f), round(p[1] * .66 * f), round(p[2] * .66 * f), p[3])
    for x in range(4, W - 4): y = top(x); b(x, y - 1, 1, 2, ink)
    # grass, moss and hanging vines along the skyline and on ledges in the rock
    for x in range(4, W - 4):
        y = top(x); n = 7 + round(3 * math.sin(x * .35) + 2 * math.sin(x * .8)); b(x, y - 3, 1, n, '2f6540'); b(x, y - 3, 1, n - 2, '4b8b3b'); b(x, y - 3, 1, 3, '6cb04a'); b(x, y - 3, 1, 1, 'a4d65c' if x % 3 else '6cb04a')
    for _ in range(40):
        x = R(24, W - 24); y = R(round(top(x)) + 20, max(round(top(x)) + 21, H - 22))
        if abs(x - m) < 92: continue
        n = R(12, 30)
        for a in range(-n // 2, n // 2): e = round(2 * math.sin((x + a) * .3)); q = 3 + R(0, 4) - abs(a) * 6 // n; b(x + a, y + e, 1, q, '3f7a48'); b(x + a, y + e, 1, 2, '6cb04a' if a % 4 else '95ca5a')
        if n > 20: l([(x, y + 4), (x + R(-3, 3), y + R(14, 26))], pick(['3f7a48', '5da04b']), 2)
        if n > 24: bloom(pick(['bell', 'lavender', 'daisy']), x - 3, y + 2); bloom(pick(['bell', 'lily', 'daisy']), x + 4, y + 2)
    for x in list(range(18, 196, 15)) + list(range(W - 196, W - 14, 15)):
        y = round(top(x)); k = R(0, 4)
        if k == 0: canopy([(x, y - 6, 8), (x + 9, y - 3, 6)], LEAF[pick(['green', 'deep', 'rose'])], ['ff9db0', 'ffffff'])
        elif k == 1: l([(x, y), (x + R(-3, 3), y + R(24, 44))], '4b8b3b', 2)
        else:
            for q in range(4): bloom(pick(['lavender', 'bell', 'lily', 'daisy', 'tulip']), x + q * 4 - 6, y + 1)
    # the dark hollow behind the water, with worn boulders on both sides of it
    for y in range(24, H - 8): w = FALL_W / 2 + 4 + 3 * math.sin(y * .12); b(m - w, y, w * 2, 1, '0c2733')
    for s in (-1, 1):
        y = 24
        while y < H - 10:
            r = R(9, 15); x = m + s * (FALL_W / 2 + r * .6); base = mix('86695f', '3c2a33', y / H * .6); o(x, y + r * .6, r + 1, r * .8 + 1, ink); o(x, y + r * .6, r, r * .8, dark(base, .2)); o(x - 2, y + r * .5 - 2, r - 3, r * .6, base); o(x - 4, y + r * .3 - 2, r * .45, r * .25, light(base, .45))
            if R(0, 2): o(x + 1, y - 1, r * .7, 2.4, '4b8b3b'); o(x, y - 2, r * .5, 1.4, '7fc04d')
            y += r
    keep('cliff', W // 2, H - 4)
    # The water between the rocks: only how bright each place is, 246 to 250 in the alpha. It is set in motion in the game (WorldFlow.shader).
    H2 = H - 26; begin(FALL_W + 20, H2 + 32); stones = [(52, 74, 13), (112, 112, 15), (84, 138, 9)]
    for x in range(FALL_W):
        edge = min(x, FALL_W - 1 - x); start = 6 + round(3 * math.sin(x * .13)); foot = H2 + 24 + round(3 * math.sin(x * .13) + 2 * math.sin(x * .31) - 9 * (abs(x / FALL_W - .5) * 2) ** 4)
        for y in range(start, foot):
            v = 1.1 + .7 * math.sin(x * .085 + .8) + .5 * math.sin(x * .23) - max(0, 6 - edge) * .3
            for sx, sy, r in stones:                                                   # dark right under a rock, white where the water closes again
                if y > sy and abs(x - sx) < r + 3 and y < sy + r * 4: v += -1.1 if abs(x - sx) < r * (1 - (y - sy) / (r * 4)) * .8 else 1.3 * (1 - (y - sy) / (r * 4))
                if y < sy + 3 and 1 < math.hypot((x - sx) / (r + 1), (y - sy) / (r * .8 + 1)) < 1.16 + .12 * math.sin(x * 1.7 + r): v = 4
            if y < start + 3: v = 4
            still(x + 10, y, v)
    for x, y, r in stones:
        o(x + 10, y, r + 1, r * .8 + 1, ink); o(x + 10, y, r, r * .8, '756a75'); o(x + 8, y - 2, r - 3, r * .5, 'a5a4a0'); o(x + 7, y - 4, r - 6, r * .25, '6cb04a'); o(x + 10, y + r * .6, r - 4, 1.4, '4a4350')
    keep('falls', FALL_W // 2 + 10, H2 + 8)


POOL_W, POOL_H = 460, 156


def inside(x, y):
    """Below 1 is water; the shore wanders so it does not look like an oval."""
    dx = (x - POOL_W / 2) / (POOL_W / 2 - 14); dy = (y - POOL_H / 2) / (POOL_H / 2 - 12); t = math.atan2(dy, dx)
    return (abs(dx) ** 2.3 + abs(dy) ** 2.3) * (1 + .055 * math.sin(3 * t + .6) + .05 * math.sin(5 * t) + .03 * math.sin(9 * t))


def lilypad(x, y, r=8, flower=None):
    o(x, y, r + 1, r * .6 + 1, '1f5a50'); o(x, y, r, r * .6, '4b9a4f'); o(x - 1, y - 1, r * .7, r * .3, '7cc25c'); poly([(x, y), (x + r + 1, y - 3), (x + r + 1, y + 2)], '012737')
    if flower:
        for a in (-4, 4, -2, 2): poly([(x + a - 2, y - 2), (x + a * 1.5, y - 7 + abs(a)), (x + a + 2, y - 2)], flower)
        poly([(x - 3, y - 2), (x, y - 10), (x + 3, y - 2)], light(flower, .5)); b(x - 1, y - 4, 2, 2, 'ffd24d')


def pool():
    W, H = POOL_W, POOL_H; begin(W, H); px = kit.im.load()
    ramp = ['2d86ae', '389bbd', '4fb3c8', '74cccf', 'a5e2d2']
    for y in range(H):
        for x in range(W):
            v = inside(x, y)
            if v > 1.13: continue
            if v > 1: px[x, y] = rgb('8f7a52' if v < 1.04 else '5f8f4b' if (x * 7 + y * 3) % 5 else '6fa352'); continue
            q = (1 - v) * 1.5 + (random.random() - .5) * .13 + .06 * math.sin(x * .05 + y * .11)
            px[x, y] = rgb(ramp[4 if q < .09 else 3 if q < .24 else 2 if q < .52 else 1 if q < .95 else 0])
    # stones on the bed, seen through the shallows
    for _ in range(70):
        x = R(20, W - 20); y = R(18, H - 14); v = inside(x, y)
        if .6 < v < .93: o(x, y, R(3, 6), R(2, 3), '5b9fa8'); b(x - 2, y - 2, 3, 1, '9fdcd4')
    for _ in range(120):
        x = R(20, W - 30); y = R(18, H - 16)
        if inside(x, y) < .8: b(x, y, R(4, 14), 1, pick(['a5e2e4', 'd6f6f2', '6cc6d4']))
    # white water under the falls
    for _ in range(90):
        x = W / 2 + R(-88, 88); y = 16 + abs(R(-26, 26)); o(x, y, R(4, 10), R(1, 3), pick(['e9fbfc', 'c4eef2', 'ffffff']))
    # koi
    for x, y, s in [(120, 74, 1), (150, 96, -1), (322, 70, -1), (300, 104, 1), (232, 88, 1)]:
        co = pick(['f0762f', 'fff4e2', 'e0502f']); o(x, y, 7, 3, dark(co, .25)); o(x, y - .5, 6, 2, co); poly([(x - 7 * s, y), (x - 12 * s, y - 4), (x - 12 * s, y + 4)], light(co, .3)); b(x + 1 * s, y - 2, 3, 2, 'ffffff'); b(x + 4 * s, y - 1, 1, 1, ink)
    for x, y, r, fl in [(58, 72, 10, 'ff9db0'), (78, 88, 8, None), (52, 98, 9, 'ffffff'), (98, 112, 10, 'f07ab0'), (120, 126, 8, None), (386, 64, 9, 'ffffff'), (404, 88, 10, 'ff9db0'), (376, 104, 8, None), (352, 118, 10, 'f07ab0'), (330, 128, 8, None), (176, 132, 8, None)]: lilypad(x, y, r, fl)
    # shore: mossy boulders with gaps where grass runs into the water
    pts = []
    for i in range(240):
        t = i / 240 * math.tau; q = .5
        while inside(W / 2 + math.cos(t) * W * q * .5 * 1.1, H / 2 + math.sin(t) * H * q * .5 * 1.1) < 1.03 and q < 1.2: q += .01
        pts.append((W / 2 + math.cos(t) * W * q * .55, H / 2 + math.sin(t) * H * q * .55))
    far = None
    for x, y in sorted(pts, key=lambda p: p[1]):
        if y < 20 and abs(x - W / 2) < 84: continue
        if far and any((x - a) ** 2 + (y - e) ** 2 < 120 for a, e in far): continue
        far = (far or []) + [(x, y)]
        if R(0, 9) < 2: continue
        r = R(6, 11); o(x, y, r + 1, r * .72 + 1, ink); o(x, y, r, r * .72, pick(['756a75', '847b84'])); o(x - 1, y - 1.5, r - 2, r * .45, 'a5a4a0'); o(x - 2, y - 2.6, r - 5, r * .22, 'd5cbab')
        if R(0, 2): o(x + 1, y - r * .45, r * .6, 1.8, '5da04b'); b(x - 1, y - r * .6, 4, 1, '95ca5a')
    for x0, y0 in [(30, 66), (40, 104), (428, 70), (420, 108), (70, 128), (392, 130), (90, 30), (366, 28)]:
        for _ in range(7): x = x0 + R(-10, 10); h = R(16, 30); l([(x, y0 + 4), (x + R(-3, 3), y0 - h)], pick(['3f7a48', '5da04b', '2c6b47']), 2)
        for _ in range(3): x = x0 + R(-8, 8); y = y0 - R(20, 28); b(x, y, 3, 8, ink); b(x, y, 2, 7, '7a4a35')
    keep('kappa_pool', W // 2, H // 2)
    for f in range(4):
        begin(34, 12); r = 5 + f * 3
        kit.d.ellipse((17 - r, 6 - r * .32, 17 + r, 6 + r * .32), outline=c(['ffffff', 'dff7fb', 'b5eaf0', '8fdcea'][f])); 
        if f < 2: kit.d.ellipse((17 - r / 2, 6 - r * .16, 17 + r / 2, 6 + r * .16), outline=c('ffffff'))
        keep(f'ripple-{f}', 17, 6)
    # where the kappa sits, and what stands around it
    begin(64, 34); o(32, 20, 31, 13, ink); o(32, 19, 30, 12, '6b6470'); o(31, 17, 28, 10, '8d8790'); o(29, 15, 23, 7, 'a8a3a4'); o(24, 13, 12, 3, 'c9c3bb')
    for x, y, r in [(12, 20, 6), (50, 21, 7), (40, 26, 8)]: o(x, y, r, 3, '3f7a48'); o(x - 1, y - 1, r - 2, 2, '6cb04a')
    keep('perch', 32, 24)
    begin(28, 48); g = 45; lamp(14, g - 27, 64)
    b(5, g - 5, 18, 6, ink); b(6, g - 4, 16, 4, '8d8790'); b(10, g - 20, 8, 16, ink); b(11, g - 20, 6, 15, 'a8a3a4'); b(11, g - 20, 2, 15, 'd5cbab'); b(5, g - 23, 18, 4, ink); b(6, g - 22, 16, 2, 'a8a3a4')
    b(7, g - 33, 14, 11, ink); b(8, g - 32, 12, 9, 'ffca52'); b(10, g - 31, 8, 7, 'fff8bb'); b(13, g - 32, 2, 9, '6b6470'); poly([(1, g - 32), (14, g - 43), (27, g - 32)], ink); poly([(4, g - 33), (14, g - 41), (24, g - 33)], '8d8790'); poly([(6, g - 34), (14, g - 41), (14, g - 34)], 'b8b2b4'); o(14, g - 43, 2, 2, ink); o(18, g - 35, 5, 1.6, '5da04b'); shade(14, g, 11, 2); keep('toro', 14, g)
    w = text_width('KAPPA POOL', 1, True) + 12; begin(w, 34)
    for x in (6, w - 10): b(x, 6, 4, 26, ink); b(x + 1, 7, 2, 24, 'a8672f')
    b(0, 3, w, 15, ink); b(1, 4, w - 2, 13, '3b7a5a'); b(1, 4, w - 2, 2, '6cb56a'); text(6, 7, 'KAPPA POOL', cream, 1, True); shade(w // 2, 31, w // 2 - 2, 2); keep('sign_kappa', w // 2, 32)


def make_wilds():
    trees(); beds(); paths(); cliff(); pool()
