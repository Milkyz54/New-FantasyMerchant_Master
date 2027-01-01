"""Writes ACHIEVEMENT_CHECKLIST.md from the data, so that the list and the data cannot tell two different stories.   python checklist.py"""
import os
HERE = os.path.dirname(os.path.abspath(__file__))
def rows(path, n): return [r.rstrip('\n').split('|') for r in open(os.path.join(HERE, path), encoding='utf-8') if r.strip() and r[0] != '#' and len(r.split('|')) >= n]
GROUPS = ('การค้าและรายได้', 'การทำฟาร์มและตกปลา', 'การสร้างเมือง', 'การต่อสู้และดันเจี้ยน', 'ความสัมพันธ์และการแต่งงาน', 'Plumhollow', 'Pearlmere และ The Long Blue', 'Pawprint Harbor', 'The Forgotten Debt และ The Empty Seat', 'ความลับและเหตุการณ์ตลก')
STATE = {'ok': '✅ ทำได้', 'ask': '🟡 รอเลือก', 'stop': '🔴 ต้องแก้ก่อน', 'wait': '🔨 รอปุ่มรื้อ'}


def main():
    data, audit = rows('trophies.txt', 5), {int(r[0]): r for r in rows('audit.txt', 5)}; names, tales = rows('../Words/names.txt', 9), rows('../Words/tales.txt', 9)
    names, tales = names[-80:], tales[-80:]; assert len(data) == len(names) == len(tales) == len(audit) == 80
    count = {k: sum(a[1] == k for a in audit.values()) for k in STATE}
    out = ['# เช็กลิสต์ความสำเร็จ 80 ข้อ', '', '> TEAM B · Achievement Phase A · สร้างจากไฟล์ข้อมูลด้วย `Data/checklist.py`', '', f'ตรวจเงื่อนไขเทียบกับโค้ดจริงของ main `523600ba` เมื่อ 1 ม.ค. 2027 โดย**อ่านโค้ด** ยังไม่ได้เล่นทดสอบ: ✅ {count["ok"]} ข้อ · 🟡 {count["ask"]} ข้อ · 🔴 {count["stop"]} ข้อ · 🔨 {count["wait"]} ข้อ', '',
           '- ✅ เกมทำได้แล้ว รอเชื่อมใน Phase B', '- 🟡 เกมทำได้ แต่มีเรื่องที่เจ้าของควรเลือก', '- 🔴 ตามข้อความเดิมยังทำไม่ได้ หรือเก็บไม่ได้ในเซฟเดียว', '- 🔨 รอปุ่มรื้ออาคารที่ทีม A จะทำ', '- 🔒 ข้อลับ ผู้เล่นไม่เห็นชื่อ คำอธิบาย หรือภาพก่อนได้รับ', '', 'ชื่อ คำอธิบาย และเป้าหมายยังเป็นของเจ้าของทุกข้อ ข้อเสนอในตารางยังไม่ถูกใช้', '']
    for g, title in enumerate(GROUPS):
        out += [f'## {g + 1}. {title}', '', '| ข้อ | ชื่อ | คำอธิบาย | เป้า | สถานะ | จุดที่จะเชื่อม | เซฟเก่าพิสูจน์ได้จาก | หมายเหตุ |', '|---|---|---|---|---|---|---|---|']
        for n in range(g * 8 + 1, g * 8 + 9):
            d, a = data[n - 1], audit[n]; assert int(d[0]) == n; hid = ' 🔒' if d[2] == 'hidden' else ''; star = ' ★' if d[4] != 'plain' else ''
            out.append(f'| {n} | **{names[n - 1][2]}**{hid}{star}<br>{names[n - 1][0]}<br>`{d[1]}` | {tales[n - 1][2]} | {int(d[3]):,} | {STATE[a[1]]} | {a[2]} | {a[3]} | {a[4]} |')
        out.append('')
    open(os.path.join(HERE, '..', 'ACHIEVEMENT_CHECKLIST.md'), 'w', encoding='utf-8', newline='\n').write('\n'.join(out)); print(count)


if __name__ == '__main__': main()
