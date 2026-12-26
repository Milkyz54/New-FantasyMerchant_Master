"""The player's own merchant, dressed in the game. Every choice of the New Game screen is a layer: body (him, her), hair behind and
in front, and one extra. Skin, hair, shirt and trousers come in ten colours each.

A layer is drawn in all ten colours of each kind; wherever they differ the picture holds the number of a colour instead of a
colour, and Merchant.txt lists what the ten choices are. Opacity 255 is a plain colour, 254 skin, 253 hair, 252 shirt, 251 trousers;
red and green then hold the number."""
import os
from PIL import Image
import finish, folk, kit
from folk import W, H, figure, shape, dot, move, tones, E

SKINS = [folk.SKIN[2], folk.SKIN[0], ['74402c', 'c48058', 'ecb282', 'fbd4a4', 'ffe8c2', 'fff6de'], folk.SKIN[1], ['54281c', '94563a', 'c2845a', 'e0a878', 'f4c89c', 'ffe2bc'],
         ['4a2018', '844a30', 'b0724a', 'd0946a', 'e8b48a', 'f8d2ac'], folk.SKIN[3], ['301410', '5e3020', '864a30', 'a86a44', 'c48a60', 'dcaa80'], ['24100e', '4a241c', '6c3a28', '8a5238', 'a87050', 'c49070'], ['1c0c0e', '381a18', '522a22', '6e3e30', '8a5644', 'a8745e']]
HAIRS = ['b0582c', '6a3a28', '3a2a34', 'e8bc50', 'd8742c', 'b83a2c', 'e88ab0', '8a5ad0', '3f86c0', 'd8dce4']
SHIRTS = ['2f5f8f', 'a8382e', '3f7a42', 'c9822e', '6a4a92', '2f7f82', 'b0527a', '4a4658', 'd8cdb4', '7a4a30']
TROUSERS = ['6b4a34', '3f4a5a', '2f4a6a', '4f6a38', '7a3a34', '5a4a6a', '8a7a5a', '2c2836', '9a8a78', '2f5a58']
CUTS = ('short', 'spiky', 'swept', 'part', 'mohawk', 'bob', 'long', 'twin', 'bun', 'wavy')
EXTRAS = ('none', 'glasses', 'straw', 'band', 'flower', 'feather', 'patch', 'beret', 'circlet', 'witch')
HIGH = 512
KINDS = ('skin', 'hair', 'shirt', 'trousers'); COLOURS = (SKINS, HAIRS, SHIRTS, TROUSERS)
HATS = {'straw': 'c8463c', 'band': 'c8463c', 'feather': '3f7a42', 'beret': '7a3a6a', 'witch': '4a3a9a'}
cells, slots = {}, {k: {} for k in KINDS}


def grab(draw, name, kinds=KINDS):
    """draw(skin, hair, shirt, trousers) paints into the kit; the same picture in every colour becomes one numbered picture."""
    def look(kind=None, i=0):
        kit.begin(W, H); draw(*[q[i if k == kind else 0] for k, q in zip(KINDS, COLOURS)]); return finish.finish(kit.im, 'hero').load()
    base = look(); out = Image.new('RGBA', (W, H)); px = out.load()
    for x in range(W):
        for y in range(H): px[x, y] = base[x, y] if base[x, y][3] else (0, 0, 0, 0)
    for n, kind in enumerate(KINDS):
        if kind not in kinds: continue
        all_ = [look(kind, i) for i in range(10)]
        for x in range(W):
            for y in range(H):
                v = tuple(q[x, y] for q in all_)
                if len(set(v)) > 1: k = slots[kind].setdefault(v, len(slots[kind])); px[x, y] = (k % 256, k // 256, 0, 254 - n)
    cells[name] = out


def body(lady):
    for p in [*range(6 + len(folk.WORK)), *range(folk.WALK, folk.WALK + len(folk.GAIT)), *folk.SITS, *range(folk.AWAY, folk.AWAY + 1 + len(folk.GAIT))]:
        def draw(skin, hair, shirt, trousers):
            if lady: figure('merchant', skin, hair, 'bald', '4a7ac0', shirt, ('ece0d0', trousers), '6a3a2a', 'skirt', 'e8b040', carry='purse', back='pack', shirt='fbf0e6', lady=True, only=(p,), build='her')
            else: figure('merchant', skin, hair, 'bald', '3f9a5e', shirt, trousers, '5c3422', 'jacket', 'e8b040', scarf='c8463c', carry='purse', back='pack', shirt='efe2c4', only=(p,), build='him')
        grab(draw, f'body{int(lady)}-' + (f'a{p - folk.AWAY}' if p >= folk.AWAY else f's{p - folk.SIT}' if p >= folk.SIT else f'w{p - folk.WALK}' if p >= folk.WALK else str(p)))
    for work in folk.BEHIND:                                             # an arm lifted in front of the hair is a layer of its own, over everything
        grab(lambda skin, hair, shirt, trousers: folk.arm((9, 30 + folk.SINKS[work]), folk.WORK[work], shirt, skin, 2.1, 3.5), f'arm{int(lady)}-{6 + work}', ('skin', 'shirt'))


def extra(kind, away=False):
    if away:
        if kind != 'none': folk.headgear_behind(kind, HATS.get(kind, 'e8b040'), 0)
        return
    if kind == 'glasses':
        for x, w in ((12, 6), (19, 5)): dot(x, 21, '2a1a24', w, 1); dot(x, 25, '2a1a24', w, 1); dot(x, 21, '2a1a24', 1, 5); dot(x + w - 1, 21, '2a1a24', 1, 5)
        dot(18, 22, '2a1a24', 1, 1); dot(8, 22, '2a1a24', 4, 1)
    elif kind == 'patch': shape(E(21.5, 23, 2.8, 2.8), '2c2430', 2.6); dot(5, 17, '2c2430', 6, 1); dot(11, 18, '2c2430', 6, 1); dot(17, 19, '2c2430', 4, 2)
    elif kind != 'none': folk.headgear(kind, HATS.get(kind, 'e8b040'), 0)


def make_merchant():
    body(False); body(True)
    for n, cut in enumerate(CUTS):
        for f, sw in enumerate((0, 1, -1)): grab(lambda skin, hair, shirt, trousers: folk.back_hair(cut, hair, -int(f > 0), sw), f'back{n}-{f}', ('hair',))
        grab(lambda skin, hair, shirt, trousers: folk.front_hair(cut, hair, 0), f'hair{n}', ('hair',))
        for f, sw in enumerate((0, 1, -1)): grab(lambda skin, hair, shirt, trousers: folk.crown(cut, hair, 0, sw), f'crown{n}-{f}', ('hair',))      # from behind
    for n, kind in enumerate(EXTRAS): grab(lambda *_: extra(kind), f'extra{n}', ()); grab(lambda *_: extra(kind, True), f'extra{n}-a', ())
    import wedding                                                       # the same merchant in wedding clothes, for the walk down the carpet
    for lady in (0, 1):
        for f in range(3): grab(lambda skin, hair, shirt, trousers: wedding.dressed(skin, hair, 'bald', '4a7ac0' if lady else '3f9a5e', shirt, lady, f, False), f'wed{lady}-{f}')
    for f in range(3): grab(lambda *_: wedding.train(f), f'wedveil-{f}', ())
    grab(lambda *_: wedding.wreath(0), 'wedtop', ())
    names = sorted(cells); per = 1024 // W; sheet = Image.new('RGBA', (1024, HIGH)); lines = []
    for i, n in enumerate(names): x, y = i % per * W, i // per * H; sheet.paste(cells[n], (x, y)); lines.append(f'{n} {x} {y}')
    assert len(names) <= per * (HIGH // H), len(names)
    for kind in KINDS:
        for v, k in sorted(slots[kind].items(), key=lambda q: q[1]): lines.append(f'{kind} {k} ' + ' '.join('%02x%02x%02x' % p[:3] for p in v))
    for kind, q in zip(KINDS, COLOURS): lines.append(f'swatch {kind} ' + ' '.join('%02x%02x%02x' % finish.grade(tuple(bytes.fromhex(tones(a)[3]))) for a in q))
    sheet.save(os.path.join(kit.OUT, 'Merchant.png'), optimize=True); open(os.path.join(kit.OUT, 'Merchant.txt'), 'w').write('\n'.join(lines) + '\n')
    return len(names), {k: len(v) for k, v in slots.items()}


if __name__ == '__main__': print(make_merchant())
