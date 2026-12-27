"""Makes the tables of Assets/Resources/Languages from the lists of words beside this script, and checks them.

A list (words/*.txt) has one line for each text of the game: English|zh-Hans|th|ko|ja|es|ru|nl|de. {0}, {1} are places for what changes while the game
runs; every language must have the same ones. Traditional Chinese is made from Simplified by taiwan.py; marks of no width where a Thai line may be
broken are put in by Windows' own word breaker. So: change a word in the list, run this on Windows, never in the table.
Run:  python3 tables.py            (writes the tables)
      python3 tables.py check      (only looks for mistakes)
"""
import csv, glob, io, os, re, sys
from words_of import broken
from taiwan import taiwan

HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.normpath(os.path.join(HERE, '../../../Assets/Resources/Languages'))
HEAD = ['en', 'zh-Hans', 'zh-Hant', 'th', 'ko', 'ja', 'es', 'ru', 'nl', 'de']; LIST = ['en', 'zh-Hans', 'th', 'ko', 'ja', 'es', 'ru', 'nl', 'de']
PLACE = re.compile(r'\{\d\}'); TAG = re.compile(r'</?(?:color|b|i|size)[^>]*>')


def read(path):
    for n, line in enumerate(open(path, encoding='utf-8'), 1):
        line = line.rstrip('\n')
        if line and not line.startswith('#'): yield n, [c.replace('\\n', '\n').replace('\\u200b', '\u200b') for c in line.split('|')]


def main():
    wrong = []; seen = {}; made = {}
    for path in sorted(glob.glob(os.path.join(HERE, 'words', '*.txt'))):
        name = os.path.splitext(os.path.basename(path))[0]; rows = made[name] = []
        for n, cells in read(path):
            where = f'{name}:{n} {cells[0][:50]!r}'
            if len(cells) != len(LIST) or any(not c.strip() for c in cells): wrong.append(f'{where}: {len(cells)} cells, or an empty one'); continue
            for code, c in zip(LIST, cells):
                if sorted(PLACE.findall(c)) != sorted(PLACE.findall(cells[0])): wrong.append(f'{where}: other places in {code}')
                if sorted(TAG.findall(c)) != sorted(TAG.findall(cells[0])): wrong.append(f'{where}: other tags in {code}')
                if c != c.strip(): wrong.append(f'{where}: a blank at the end in {code}')
            if cells[0] in seen: wrong.append(f'{where}: is in {seen[cells[0]]} already'); continue
            seen[cells[0]] = name; got = dict(zip(LIST, cells)); got['zh-Hant'] = taiwan(got['zh-Hans']); got['th'] = broken(got['th']); rows.append([got[c] for c in HEAD])
    for w in wrong: print(w)
    print(sum(map(len, made.values())), 'texts in', len(made), 'tables,', len(wrong), 'mistakes')
    if wrong or 'check' in sys.argv: return
    os.makedirs(OUT, exist_ok=True)
    for name, rows in made.items():
        text = io.StringIO(); w = csv.writer(text, lineterminator='\r\n'); w.writerow(HEAD); w.writerows(rows)
        open(os.path.join(OUT, name + '.csv'), 'wb').write(b'\xef\xbb\xbf' + text.getvalue().encode('utf-8'))


if __name__ == '__main__': main()
