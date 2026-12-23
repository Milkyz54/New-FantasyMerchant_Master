"""Draws every picture and packs them into Assets/Resources/PixelArt/World.png with a World.txt list: name x y w h pivotX pivotY,
pixels from the top left, and @ name x y radius kind for each light, pixels from the pivot.

Run from this folder with Pillow installed:  python3 pack.py
"""
import os, random
from multiprocessing import Pool
from PIL import Image
import chores, dungeon, finish, kit, sky, town, streets, folk, merchant, creatures, monsters, collector, ruin, nature, crops, indoors, items, furniture, wilds, beach, pier, homes, hills

OUT = kit.OUT
SIZE = 2048
PAD = 2


MAKES = (town.make_town, streets.make_streets, folk.make_people, creatures.make_creatures, monsters.make_monsters, nature.make_nature, crops.make_crops, indoors.make_indoors, items.make_items, furniture.make_furniture, wilds.make_wilds, beach.make_beach, pier.make_pier, pier.make_winter, dungeon.make_dungeon, sky.make_weather, homes.make_homes, collector.make_collector, ruin.make_after, hills.make_hills, chores.make_chores)


def one(n):
    """One painter's pictures. Every painter starts from the same seed, so they can work side by side."""
    kit.parts.clear(); kit.lamps.clear(); random.seed(20261223); MAKES[n](); own = finish.all_of(kit.parts); own.update(ruin.wrecks(own, kit.lamps)); return own, dict(kit.lamps)


def draw():
    parts, lamps = {}, {}
    with Pool(4) as pool:
        for own, lit in pool.map(one, range(len(MAKES)), chunksize=1): parts.update(own); lamps.update(lit)
    kit.lamps.update(lamps); return parts


def pack(parts):
    """Skyline packing: each picture goes to the lowest free place it fits."""
    order = sorted(parts, key=lambda n: (-parts[n][0].height, -parts[n][0].width, n))
    line, spots, used = [(0, 0, SIZE)], {}, 0          # line = (x, y, width) steps from left to right
    for name in order:
        w, h = parts[name][0].width + PAD * 2, parts[name][0].height + PAD * 2; best = None
        for i, (x, _, _) in enumerate(line):
            if x + w > SIZE: break
            y, k, room = 0, i, w
            while room > 0: y = max(y, line[k][1]); room -= line[k][2]; k += 1
            if best is None or (y + h, x) < best[:2]: best = (y + h, x, y)
        bottom, x, y = best; spots[name] = (x + PAD, y + PAD); used = max(used, bottom); fresh = []
        for a, t, n in line:
            if a < x: fresh.append((a, t, min(n, x - a)))
            if a + n > x + w: fresh.append((max(a, x + w), t, a + n - max(a, x + w)))
        line = sorted(fresh + [(x, bottom, w)])
    height = next((h for h in (1024, 2048, 4096) if used <= h), 0)
    if not height: raise SystemExit(f'atlas too tall: {used}')
    atlas = Image.new('RGBA', (SIZE, height)); lines = []
    for name in order:
        img, px, py, tile = parts[name]; x, t = spots[name]
        if tile:      # repeat the edge pixels outward so tiles never show a hairline seam
            for i in range(PAD, 0, -1):
                atlas.paste(img.crop((0, 0, img.width, 1)), (x, t - i)); atlas.paste(img.crop((0, img.height - 1, img.width, img.height)), (x, t + img.height - 1 + i))
                atlas.paste(img.crop((0, 0, 1, img.height)), (x - i, t)); atlas.paste(img.crop((img.width - 1, 0, img.width, img.height)), (x + img.width - 1 + i, t))
        atlas.paste(img, (x, t))
        if tile: px, py = img.width / 2, img.height / 2
        lines.append(f'{name} {x} {t} {img.width} {img.height} {round(px)} {round(py)}')
        lines += [f'@ {own} {a} {e} {r} {k}' for own in (name, name + '_vents') for a, e, r, k in kit.lamps.get(own, ())]
    return atlas, sorted(lines), used


if __name__ == '__main__':
    parts = draw(); atlas, lines, used = pack(parts)
    os.makedirs(OUT, exist_ok=True)
    atlas.save(os.path.join(OUT, 'World.png'), optimize=True); merchant.make_merchant()
    with open(os.path.join(OUT, 'World.txt'), 'w') as f: f.write('\n'.join(lines) + '\n')
    print(len(parts), 'pictures,', used, 'of', atlas.height, 'rows used')
