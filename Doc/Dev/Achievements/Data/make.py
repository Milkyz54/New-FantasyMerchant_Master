"""Puts the lists of the achievements together for the game and checks them:
    Assets/Achievements/Resources/Achievements/List.txt         number|API name|shown or hidden|goal|plain, loud or last|name|what to do
    Assets/Achievements/Resources/Languages/Achievements.csv    the words in ten languages, in the form of the game's own tables; the game reads every table it finds
    Doc/Dev/Achievements/Steam/achievements.json                the same for the workshop of Steam, later
Nothing of Doc/Dev/Languages is changed; only its two helpers are used (Traditional Chinese, and where a Thai line may be broken).
    python make.py          python make.py check
"""
import csv, glob, io, json, os, re, sys
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.normpath(os.path.join(HERE, '..', '..', '..', '..')); LANGS = os.path.join(ROOT, 'Doc', 'Dev', 'Languages'); sys.path.insert(0, LANGS); sys.dont_write_bytecode = True
from taiwan import taiwan
from words_of import broken
HEAD, LIST = ['en', 'zh-Hans', 'zh-Hant', 'th', 'ko', 'ja', 'es', 'ru', 'nl', 'de'], ['en', 'zh-Hans', 'th', 'ko', 'ja', 'es', 'ru', 'nl', 'de']
STEAM = {'en': 'english', 'zh-Hans': 'schinese', 'zh-Hant': 'tchinese', 'th': 'thai', 'ko': 'koreana', 'ja': 'japanese', 'es': 'spanish', 'ru': 'russian', 'nl': 'dutch', 'de': 'german'}
PLACE = re.compile(r'\{\d\}'); wrong = []


def read(name):
    out = []
    for n, line in enumerate(open(os.path.join(HERE, '..', 'Words', name), encoding='utf-8'), 1):
        line = line.rstrip('\n')
        if not line or line.startswith('#'): continue
        cells = line.split('|')
        if len(cells) != 9 or any(not c or c != c.strip() for c in cells): wrong.append(f'{name}:{n} has {len(cells)} cells, an empty one, or a blank at an end'); continue
        for code, c in zip(LIST, cells):
            if sorted(PLACE.findall(c)) != sorted(PLACE.findall(cells[0])): wrong.append(f'{name}:{n} other places in {code}')
            if name == 'tales.txt' and [d.replace(',', '').replace('.', '') for d in re.findall(r'\d[\d,.]*\d|\d', c)] != [d.replace(',', '').replace('.', '') for d in re.findall(r'\d[\d,.]*\d|\d', cells[0])]: wrong.append(f'{name}:{n} other numbers in {code}: {c}')
        out.append(dict(zip(LIST, cells)))
    return out


def main():
    data = [r.strip().split('|') for r in open(os.path.join(HERE, 'trophies.txt'), encoding='utf-8') if r.strip() and r[0] != '#']; names, tales, window = read('names.txt'), read('tales.txt'), read('window.txt')
    if not (len(data) == len(names) == len(tales) == 80): wrong.append(f'not 80 of each: {len(data)}, {len(names)}, {len(tales)}')
    for i, r in enumerate(data, 1):
        if int(r[0]) != i or r[1] != f'ACH_FM_{i:03}' or r[2] not in ('shown', 'hidden') or int(r[3]) < 1 or r[4] not in ('plain', 'loud', 'last'): wrong.append(f'trophies.txt: {r}')
    for code in LIST:
        seen = [n[code] for n in names]; wrong.extend(f'two are called "{s}" in {code}' for s in sorted({s for s in seen if seen.count(s) > 1}))
    known = {}                                                                                                                       # what the game's own tables say already
    for path in glob.glob(os.path.join(LANGS, 'words', '*.txt')):
        for line in open(path, encoding='utf-8'):
            cells = line.rstrip('\n').split('|')
            if len(cells) == 9 and line[0] != '#': known[cells[0]] = (os.path.basename(path), cells)
    for path in glob.glob(os.path.join(ROOT, 'Assets', 'Resources', 'Languages', '*.csv')):                                          # some tables were written without a list in words/
        for cells in list(csv.reader(open(path, encoding='utf-8-sig', newline='')))[1:]:
            if len(cells) == 10: known.setdefault(cells[0], (os.path.basename(path), [cells[0], cells[1], *(c.replace('\u200b', '') for c in cells[3:])]))
    rows, done, same = [], set(), []
    for row in names + tales + window:
        en = row['en']
        if en in known:
            where, cells = known[en]; other = [f'{c}: {cells[i]} / {row[c]}' for i, c in enumerate(LIST) if cells[i] != row[c]]; same.append(f'"{en}" is in {where} already' + (' and said in another way: ' + '; '.join(other) if other else '')); continue
        if en in done: wrong.append(f'"{en}" is there twice'); continue
        done.add(en); row = dict(row); row['zh-Hant'] = taiwan(row['zh-Hans']); row['th'] = broken(row['th']); rows.append([row[c] for c in HEAD])
    print(*same, sep='\n'); print(*wrong, sep='\n'); print(len(rows), 'texts,', len(same), 'left to the game,', len(wrong), 'mistakes')
    if wrong or 'check' in sys.argv: return bool(wrong)
    out = os.path.join(ROOT, 'Assets', 'Achievements', 'Resources'); os.makedirs(os.path.join(out, 'Languages'), exist_ok=True)
    text = io.StringIO(); w = csv.writer(text, lineterminator='\r\n'); w.writerow(HEAD); w.writerows(rows); open(os.path.join(out, 'Languages', 'Achievements.csv'), 'wb').write(b'\xef\xbb\xbf' + text.getvalue().encode('utf-8'))
    open(os.path.join(out, 'Achievements', 'List.txt'), 'w', encoding='utf-8', newline='\n').writelines('|'.join((*r, n['en'], t['en'])) + '\n' for r, n, t in zip(data, names, tales))
    said = lambda row: {STEAM[c]: (taiwan(row['zh-Hans']) if c == 'zh-Hant' else row[c]) for c in HEAD}
    steam = [{'name': r[1], 'hidden': int(r[2] == 'hidden'), 'goal': int(r[3]), 'icon': r[1] + '_on.png', 'icongray': r[1] + '_off.png', 'displayName': said(n), 'description': said(t)} for r, n, t in zip(data, names, tales)]
    json.dump({'note': 'Prepared only. Nothing has been sent to Steam.', 'achievements': steam}, open(os.path.join(HERE, '..', 'Steam', 'achievements.json'), 'w', encoding='utf-8', newline='\n'), ensure_ascii=False, indent=1)


if __name__ == '__main__': sys.exit(main())
