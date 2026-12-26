"""Draws the fourth sheet, Assets/Resources/PixelArt/Blows.png with its list: what the heroes' blows look like, sixty pictures for every second, so
that they move without a jerk (owner 2026-12-26). Each is cut down to what is painted; its pivot moves along and may lie beside the picture.

Run from this folder with Pillow installed:  python3 blows.py
"""
import os
from multiprocessing import Pool
import kit, pack, skills


def one(name):
    kit.parts.clear(); kit.lamps.clear(); skills.one(name); lit = list(kit.lamps.values()); cut = {}
    for n, (im, px, py, tile) in kit.parts.items():
        x0, y0, x1, y1 = im.getbbox() or (0, 0, 1, 1); cut[n] = (im.crop((x0, y0, x1, y1)), px - x0, py - y0, tile)
    return cut, {next(iter(cut)): lit[len(lit) // 2]}                  # one lamp for all of them, where it is in the middle of the blow


def write():
    parts, lamps = {}, {}
    with Pool(5) as pool:
        for own, lit in pool.map(one, skills.NAMES, chunksize=1): parts.update(own); lamps.update(lit)
    kit.lamps.clear(); kit.lamps.update(lamps); atlas, lines, used = pack.pack(parts); atlas.save(os.path.join(kit.OUT, 'Blows.png'), optimize=True)
    with open(os.path.join(kit.OUT, 'Blows.txt'), 'w') as f: f.write('\n'.join(lines) + '\n')
    print(len(parts), 'pictures,', used, 'of', atlas.height, 'rows used')


if __name__ == '__main__': write()
