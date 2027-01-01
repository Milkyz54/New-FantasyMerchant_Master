# The Empty Seat · ทิ้งที่ไว้หนึ่งที่ · รายงานปิดงาน

1 มกราคม 2027 · ผลตรวจรายช่วงอยู่ใน [Empty_Seat_Audit.md](Empty_Seat_Audit.md)

## เนื้อเรื่องเชื่อมกันอย่างไร

เรื่องนี้ไม่ได้เพิ่มภารกิจ ผู้เล่นเจอ "ที่ว่าง" ทีละที่ในเมืองที่ไปอยู่แล้ว เล่นเมืองไหนก่อนก็ได้ ไม่ต้องเล่นครบทุกเมืองจึงจะอ่านหน้าปิดเรื่องได้

| สายเรื่อง | เริ่มที่ | พบอีกที่ | จบที่ |
|---|---|---|---|
| เก้าอี้หน้าร้าน | Amberlake · เก้าอี้หน้าร้านซ่อมล้อหายไปหมด | Plumhollow · เก้าอี้ที่ Jun วางไว้อีกฝั่ง / Pearlmere · เก้าอี้ที่ Maelis ปัดฝุ่นไว้ | The Forgotten Debt · เช้าหลังจบ ผู้เล่นยกเก้าอี้ออกมาวางหน้าร้านเอง |
| ที่นั่งข้างคนขับ | The Forgotten Debt · กระดิ่งที่ปู่ห้ามแขวน ที่ว่างหนึ่งตะกร้า | วันที่ฝนตก ปู่ให้นั่งข้างเหมือนเดิม / Pawprint Harbor · เว้นที่ไว้ในเรือเพราะเคยนั่งเกวียนกับปู่ | หน้าปิดเรื่อง · "ตรงนี้ให้ถามคนขับ" |
| ขนมปังกับเตา | Amberlake · แป้งที่มาไม่ถึง คนทำขนมปังปิดเตา | Pearlmere · คนจองขนมปังเขียนชื่อบนกระดาษ | Pearlmere · เตาเย็นหรือขนมปังเอียง แล้วต่อด้วยขนมปังสองก้อนในหน้าปิดเรื่อง |
| ถามใหม่พรุ่งนี้ | Amberlake · ปู่ลืมบอกว่าถ้ามีคนถามหาปู่ควรตอบอย่างไร | Pearlmere · "วันรุ่งขึ้นก็ถามใหม่" | หน้าปิดเรื่อง · "พรุ่งนี้ถามฉันอีกทีนะ" |
| กระดาษกับชื่อ | The Forgotten Debt · กระดาษสองใบของ Valerian มือคนชั่ง | Plumhollow · สัญญาเปล่าของ Jun / Pawprint Harbor · เลื่อนกระดาษให้ตรงกับเท้าเขา | หน้าปิดเรื่อง · กระดาษห่อขนมปังที่พับเก็บ |
| รอให้เขาทำเอง | Plumhollow · ถ้วยที่เก็บไว้ ก้าวที่หยุด | Pawprint Harbor · รอเขาวางมือลงก่อน ชามหันเข้ากลาง | Pearlmere · "นั่งลงก่อนสิ ฉันจะเล่าให้ฟังว่าฉันไปไหนมา" |
| หน้าต่างที่มีไฟ | The Forgotten Debt · บ้านที่จุดตะเกียงให้คนเดินทาง | Pearlmere · กระดิ่งที่ประตูร้านตอนเมืองเย็น | หลังจบ · ม้านั่งที่ยกเข้าทางหน้าต่าง |

## งานที่เสร็จ

| ส่วน | จำนวน | ผล |
|---|---|---|
| ช็อตตามเอกสาร | 36 จาก 36 | อยู่ในเกมแล้วทุกช็อต |
| บทพูดตามเอกสาร | 100 จาก 102 | อยู่ในเกมแล้ว ครบ 10 ภาษา อีกสองบรรทัดเป็นของ Noland ตอนเห็นฝูงปลา เอกสารให้ใช้เฉพาะความคิดผู้เล่นเมื่อเขาไม่ได้อยู่บนเรือ และในเกมเขาไม่ได้ขึ้นเรือ |
| สรรพนามที่ปรับ | 3 บรรทัด | เรื่องเปิดเกมเรียกผู้เล่นว่า "คุณ" ทั้งเรื่อง จึงเปลี่ยน "ฉัน" เป็น "คุณ" ความหมายเดิม |
| กรณีทดสอบตามเอกสาร | 56 จาก 56 | ผ่าน ดูตารางถัดไป |
| ภาพใหม่ | 117 ไฟล์ | ตัวอย่างอยู่ในอัลบั้ม |
| เสียงใหม่ | 22 เสียง | รอเจ้าของฟังจริง |

## ผลทดสอบตามเอกสาร T01–T10

| กลุ่ม | สิ่งที่ตรวจ | ผล | เทส |
|---|---|---|---|
| T01 | ลำดับหน้าบัญชีทั้งหกแบบ | ผ่าน 6 จาก 6 | `DebtJournalTests.LedgerOrder` |
| T02 | เงื่อนไขเงินและเพื่อนของสามทางจบ | ผ่าน 6 จาก 6 | `FinalAccountTests` |
| T03 | งวดสิบวันหลังเซ็น ไม่ทบ หยุดเมื่อครบสิบสองครั้ง | ผ่าน 6 จาก 6 | `FinalAccountTests` |
| T04 | ถนนเปิดหรือไม่ รู้จัก Jun หรือไม่ | ผ่าน 4 จาก 4 | `DebtJourneyTests` |
| T05 | พบหน้าหรือชื่อปู่หลังจบ ไม่จ่ายซ้ำ | ผ่าน 6 จาก 6 | `EmptySeatTests` |
| T06 | เปิดเมืองแมวเมื่อตอบคำถามแรกและมีหน้า 2 ห้าเที่ยวเรือ | ผ่าน 9 จาก 9 | `EmptySeatTests`, `PawprintPlayModeTests` |
| T07 | สี่คำตอบของเมืองแมว ชื่อเปลี่ยนบรรทัดถัดไป เสียงซุปกลบคำกระซิบ | ผ่าน 5 จาก 5 | `PawprintPlayModeTests` |
| T08 | ไม้สีอ่อนหลังเครดิต ผ้าใต้ไม้ แฝดในทรายตามเวลาและหมอก | ผ่าน 6 จาก 6 | `PawprintPlayModeTests` |
| T09 | Jun ที่ท่าเรือเฉพาะวันถนนเปิด คำตอบเรื่องปู่ยังเป็น "ยังตัดสินใจอยู่" | ผ่าน 5 จาก 5 | `PearlmerePlayModeTests`, `EmptySeatTests` |
| T10 | สองตอนจบของ Pearlmere โหลดซ้ำไม่ได้ของเพิ่ม หน้าปิดเรื่องไม่หักเงิน | ผ่าน 3 จาก 3 | `PearlmerePlayModeTests` |

## ตรวจภาพเทียบกับตัวจริงในเกม

| สิ่งที่พบ | แก้แล้ว |
|---|---|
| Tansy และลูกแมวในเมืองมีเท้าสีเดียวกับตัว แต่ภาพใหม่สามภาพวาดถุงเท้าขาวและลายวงที่ขา | วาดใหม่ให้เท้าสีเดียวกับตัว และชายเสื้อมีลายทองเหมือนในเมือง |
| ปู่ในฉากเปิดเกมใส่กางเกงเขียวเข้าชุดกับเสื้อ แต่ภาพวันฝนตกและวันแดดออกเป็นกางเกงสีน้ำตาล | วาดใหม่เป็นสีเขียวทั้งสองภาพ |
| ภาพที่แฝดวาดในทรายอยู่ใต้ใบปาล์มและใต้เท้าคนเล่น มองเห็นไม่ครบ | ย้ายไปลานทรายโล่งข้างศาลา พระอาทิตย์กับสะพานอยู่ติดกันและเห็นครบทั้งสองภาพ |
| ปู่ คุณตอนเด็ก ลูกแมว Tansy Kettle Queen Maelis Jun และ Madam Cha | เทียบครบทุกคนที่เห็นตัวในภาพใหม่ หน้าเทียบอยู่ท้ายอัลบั้ม |

## ผลเทสรวมทั้งเกม

| ชุด | ผล |
|---|---|
| EditMode | ผ่าน 3,045 ข้อ อีก 2 ข้อเป็นตัวจำลองเศรษฐกิจที่ต้องเรียกโดยชื่อ |
| PlayMode ทั้งหมด | ผ่าน 446 จาก 446 ข้อ และรันซ้ำหลังแก้ภาพอีก 13 จาก 13 ข้อ หลังย้ายภาพในทรายรัน EditMode ครบอีกรอบ กับเทสเมืองแมว ทะเลสาบ และ The Empty Seat ผ่าน 26 จาก 26 ข้อ |

เทสรันใน Unity 6000.3.12f1 บนสำเนาโปรเจกต์ที่เปลี่ยนชื่อบริษัทแล้ว เซฟจริงของเจ้าของไม่ถูกแตะ

## งานที่ยังเปิดอยู่

| เรื่อง | เหตุผล |
|---|---|
| ฟังเสียงใหม่ทั้งหมด | เทสยืนยันได้แค่ว่าเสียงดังถูกจังหวะ ความไพเราะต้องใช้หูเจ้าของ |
| ตรวจคำแปลเก้าภาษา | ตรวจแล้วว่าครบและไม่ล้นจอ แต่ยังไม่มีเจ้าของภาษาอ่าน |
| หน้า Clues แสดงรหัส Q2–Q5 และสมุดถนนของ Plumhollow แสดงรหัส PQ/PH | แก้เป็นชื่อแล้ว 1 มกราคม 2027 ตามที่เจ้าของสั่ง |
| ข้อความจีนและญี่ปุ่นตัดบรรทัดผิดชั่วคราวเมื่อเปลี่ยนขนาดหน้าต่างเกม | พบระหว่างทาง เป็นระบบภาษาเดิม รอเจ้าของตัดสิน |
| ตัวเลือก "ลดการเคลื่อนไหว" | เอกสารเผื่อไว้ แต่เกมไม่มีตัวเลือกนี้ และห้ามเพิ่มระบบใหม่ |
| ของขวัญตอนจบเก็บในคลังบ้าน ซึ่งอยู่นอกไฟล์เซฟ | เป็นแบบนี้มาก่อน ไม่ได้แตะ รอเจ้าของตัดสิน |

## ไฟล์ภาพใหม่

- **Amberlake** (`PixelArt/Story`) `chairs_lane`, `chairs_light`, `chairs_shop`, `chairs_sky`, `chairs_wagon` (4 ภาพ)
- **The Forgotten Debt, Plumhollow, Pearlmere และหน้าปิดเรื่อง** (`PixelArt/Tales`) `seatBench`, `seatCart`, `seatCast`, `seatChair`, `seatCloth` (4 ภาพ), `seatClothStill`, `seatCold`, `seatCup`, `seatEmber` (4 ภาพ), `seatFar`, `seatFire` (4 ภาพ), `seatFish` (4 ภาพ), `seatFlour`, `seatFoam` (4 ภาพ), `seatInk` (8 ภาพ), `seatLamp`, `seatPan`, `seatPapers`, `seatPot`, `seatRain`, `seatRing` (6 ภาพ), `seatRound`, `seatScale`, `seatSea`, `seatShade` (3 ภาพ), `seatSide`, `seatSign`, `seatSister`, `seatSoak` (8 ภาพ), `seatSteam` (4 ภาพ), `seatStep` (3 ภาพ), `seatSun`, `seatTable`, `seatWarm`, `seatWeed`, `seatWrap` (3 ภาพ)
- **Pawprint Harbor** (`PixelArt/Tales`) `pawBook`, `pawBoots` (3 ภาพ), `pawBowl` (3 ภาพ), `pawCloth`, `pawFoot`, `pawGuest` (3 ภาพ), `pawKettle`, `pawKitten` (4 ภาพ), `pawKnees`, `pawLap`, `pawMitt` (2 ภาพ), `pawPerch`, `pawQuay`, `pawSheet`, `pawSkirt`, `pawTable`, `pawTansy`, `pawToes` (3 ภาพ)
- ตัวโปรแกรมที่วาดภาพอยู่ใน `Doc/Dev/PixelArt` วาดซ้ำได้เหมือนเดิมทุกจุด

## ไฟล์เสียงใหม่

`Sound/Noises` `seat_boil`, `seat_book`, `seat_breath`, `seat_cloth`, `seat_cup`, `seat_draught`, `seat_hull`, `seat_lap`, `seat_laugh`, `seat_leaves`, `seat_pen`, `seat_rain`, `seat_sand`, `seat_scrape`, `seat_slide`, `seat_soak`, `seat_stone`, `seat_taps`, `seat_timber`, `seat_wheels`, `seat_wind`, `seat_wood`

## สิ่งที่ขึ้น main

| คอมมิต | เรื่อง |
|---|---|
| `0f71a1a2` | Merge feature/empty-seat-final: The Empty Seat, seventh phase: the whole game tested, and everybody looks the same in every scene |
| `c57a67fe` | Merge feature/empty-seat-last: The Empty Seat, sixth phase: the page that closes the chapter |
| `2a8aea8f` | Merge feature/empty-seat-paw: The Empty Seat, fifth phase: the pages of Pawprint Harbor |
| `3ac472e6` | Merge feature/empty-seat-pearl: The Empty Seat, fourth phase: the pages of Pearlmere |
| `ee4ee1e7` | Merge feature/empty-seat-plum: The Empty Seat, third phase: the kept places of Plumhollow |
| `86fedd8b` | Merge feature/empty-seat-debt: The Empty Seat, second phase: the pages of The Forgotten Debt |
| `849acc30` | Merge feature/empty-seat: The Empty Seat, first phase: Amberlake's opening and the carter's news |
| `680143e3` | Merge feature/forgotten-debt-redesign: The Forgotten Debt drawn anew, and Plumhollow's meadows, wind and running water |
