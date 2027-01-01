"""The 80 achievement pictures. Each group has its own file with functions i1, i2, ... that return the picture without its frame.
Run:  python icons.py            writes the masters (64 x 64), the files for Steam (256 x 256) and the sheet of the game
"""
import importlib, os
from PIL import Image
import card, studio

made, HIDDEN = {}, None


def hidden():
    global HIDDEN
    if HIDDEN is None:
        path = os.path.join(studio.HERE, '..', 'Data', 'trophies.txt'); HIDDEN = {int(r.split('|')[0]) for r in open(path, encoding='utf-8') if r.strip() and r[0] != '#' and r.split('|')[2] == 'hidden'}
    return HIDDEN


def picture(n, off=False):
    group = (n - 1) // 8 + 1
    if n not in made: made[n] = getattr(importlib.import_module(f'group{group:02}'), f'i{n}')().convert('RGBA')
    if not off: return card.done(made[n], group)
    return card.done(card.veiled(group) if n in hidden() else card.asleep(made[n], group), group, True)


# ---- writing them down ------------------------------------------------------------------------------------------------------------------
OUT = os.path.join(studio.ROOT, 'Assets', 'Achievements', 'Resources', 'Achievements'); STEAM = os.path.join(studio.HERE, '..', 'Steam'); ACROSS = 10


def rows():
    """(number, API name, hidden, goal, show) of every achievement."""
    out = []
    for r in open(os.path.join(studio.HERE, '..', 'Data', 'trophies.txt'), encoding='utf-8'):
        if r.strip() and r[0] != '#': n, name, seen, goal, show = r.strip().split('|'); out.append((int(n), name, seen == 'hidden', int(goal), show))
    return out


def sheet():
    """Everything the game shows, in one picture: 80 in colour, 80 asleep (the hidden ones of a group share one curtain), and the emblems of the groups."""
    import emblems
    cells = []; seen = {}
    for n, *_ in rows(): cells.append((f'on{n}', picture(n)))
    for n, _, hide, *_ in rows():
        g = (n - 1) // 8 + 1
        if hide:
            if g not in seen: seen[g] = True; cells.append((f'veil{g}', picture(n, True)))
        else: cells.append((f'off{n}', picture(n, True)))
    wide = 16; im = Image.new('RGBA', (1056, 66 * -(-len(cells) // wide) + 34)); lines = []
    for i, (name, one) in enumerate(cells): x, y = i % wide * 66 + 1, i // wide * 66 + 1; im.paste(one, (x, y)); lines.append(f'{name} {x} {y} 64 64')
    y = 66 * -(-len(cells) // wide) + 1
    for i, one in enumerate(emblems.all_()): im.paste(one, (i * 34 + 1, y)); lines.append(f'group{i} {i * 34 + 1} {y} 32 32')
    return im, lines


def main():
    for d in ('Masters', 'Steam256'): os.makedirs(os.path.join(STEAM, d), exist_ok=True)
    os.makedirs(OUT, exist_ok=True)
    for n, name, *_ in rows():
        for off in (False, True):
            one = picture(n, off).convert('RGB'); end = f'{name}_{"off" if off else "on"}.png'; one.save(os.path.join(STEAM, 'Masters', end), optimize=True); one.resize((256, 256), Image.NEAREST).save(os.path.join(STEAM, 'Steam256', end), optimize=True)
    im, lines = sheet(); im.save(os.path.join(OUT, 'Trophies.png'), optimize=True); open(os.path.join(OUT, 'Trophies.txt'), 'w', encoding='utf-8', newline='\n').write('\n'.join(lines) + '\n'); print(im.size, len(lines), 'pictures')


if __name__ == '__main__': main()
