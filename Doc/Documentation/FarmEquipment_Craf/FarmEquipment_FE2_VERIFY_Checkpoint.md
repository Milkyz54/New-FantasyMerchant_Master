# Farm Equipment — §FE-2 VERIFY Checkpoint

> **ประเภท:** บันทึก gate ปิด §FE-2 (ปลา FI-CM01/RA01/LE01 ใน ItemDB)
> **แผน:** [`FarmEquipment_Craft_Integration_Checkpoints.md`](FarmEquipment_Craft_Integration_Checkpoints.md) · spec [`FarmEquipment_CraftRecipes_v1_0.md`](FarmEquipment_CraftRecipes_v1_0.md)
> **สร้าง:** 2026-05-30 · branch `pr-1` · Unity 6000.3.12f1

---

## สิ่งที่ทำ (surgical — ไม่แตะ frozen / ระบบเดิม)

| § | งาน | ไฟล์ |
|---|-----|------|
| **FE-2.1** | FI-CM01 ปลาธรรมดา · 15G · +20 HP · category `fish` | **touch:** `ItemDB.json` → `CatchFishCommon` |
| **FE-2.2** | FI-RA01 ปลาหายาก · 80G · Rare | **touch:** `ItemDB.json` → `CatchFishRare` |
| **FE-2.3** | FI-LE01 ปลามังกร · 300G · Legendary · ขายเท่านั้น | **touch:** `ItemDB.json` → `CatchFishLegendary` |
| **FE-2** | id constants + edible/sell-only helpers | **ใหม่:** `FarmCatchFishItemRules.cs` |

### หมายเหตุ (out of scope รอบนี้)

- ปลา Lake เดิม (`fish_red` … `fish_sword` · docId LZ-F*) **ไม่เปลี่ยน** — ระบบตกปลา Lake ยังใช้ชุดเดิม
- **TL-FR01/02 drop table** · fishing rod · การตกปลา farm → §FE-4 + FarmEnhancement
- **FD-HP01 ใช้ FI-CM01** → §FE-7 (ยังใช้ `FishMeat` ใน recipe เดิม)
- `CatchFishCommon` = ตัวแทน FI-CM01 สำหรับ craft/eat ใน §FE-7

---

## ✅ Verify Checklist

### ส่วน A — Automated (EditMode) — ✅ 2026-05-30

```
[x] FarmEquipmentCatchFishItemDbTests  Passed  (FE-2.1–2.3 docId/price/rarity/hp/eat)
[x] FishingItemDbTests                 Passed  (regression — Lake fish ไม่พัง)
[x] Filtered run 8/8 Passed (agent batch · Logs/editmode-fe2-results.xml)
[x] EditMode Test Runner 824/824 Passed — มิ้ว sign-off (2026-05-30 · capture)
```

### ส่วน B — PlayMode regression — ✅ 2026-05-30

```
[x] PlayMode Test Runner 44/44 Passed — มิ้ว sign-off (2026-05-30 · capture)
[x] ItemDB.json parse — 3 catch fish + Lake fish โหลดผ่าน ItemDatabase
[ ] Manual Play: ตกปลา farm / drop FI-* — รอ §FE-4 wire gameplay (data-only gate)
```

---

## 🛑 STOP Gate

```
[x] §FE-2.1–2.3 ครบ
[x] Lake fish entries ไม่เปลี่ยน
[x] EditMode 824/824 · PlayMode 44/44 (มิ้ว sign-off 2026-05-30)
[x] ไม่แตะ FishingSystem / frozen core
```

**🛑 STOP — ถัดไป:** [5a] **§FE-3** (Farm Tools 5×2 tier) · ดู [`FarmEquipment_Craft_Integration_Checkpoints.md`](FarmEquipment_Craft_Integration_Checkpoints.md)

```
วันที่ปิด: 2026-05-30
EditMode: 824/824   (sign-off: มิ้ว · Test Runner capture)
PlayMode: 44/44     (sign-off: มิ้ว · Test Runner capture)
Manual gameplay FI-* drop: ค้าง — §FE-4
```

## 🏁 §FE-2 — OFFICIAL CLOSE (2026-05-30)

---

*ห้ามข้าม STOP · อัปเดต integration doc พร้อมหลักฐาน test*
