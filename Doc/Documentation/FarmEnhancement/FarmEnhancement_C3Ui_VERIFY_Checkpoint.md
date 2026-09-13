# Farm Enhancement — §C-3 UI Polish VERIFY Checkpoint

> **Parent:** [`FarmEnhancement_C3_VERIFY_Checkpoint.md`](FarmEnhancement_C3_VERIFY_Checkpoint.md) · [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md)
> **Scope:** Warehouse Animals tab UX + NPC shop buy/sell scroll
> **Status:** ✅ **OFFICIAL CLOSE 2026-05-30** (มิ้ว manual)

---

## สิ่งที่แก้

| ปัญหา | แก้ที่ |
|--------|--------|
| Animals tab รก — แสดง GUID ยาว | `FarmAnimalsTabUiFormatRules` → `Pen 1 · 2/4 animals` |
| Add ใส่สัตว์ตัวแรกใน bag อัตโนมัติ | `FarmAnimalsTabLivestockPickerBridge` — เลือกสัตว์จาก hero bag |
| Animals list ไม่ scroll | `FarmAnimalsTabScrollBridge` — ScrollRect + scrollbar |
| ร้านค้า scroll ช้า/ยาก | `NpcShopPanelScrollBridge` — sensitivity 24 + vertical scrollbar |

**Surgical touches:** `FarmPanel.cs` (Animals tab build / refresh / Add button only) · `NpcShopPanel.cs` (1 line configure scroll)

---

## Code gate

```
[x] FarmAnimalsTabUiFormatRulesTests
[x] NpcShopPanelScrollBridgeTests
[x] EditMode regression **917/917** (มิ้ว 2026-05-30)
[x] PlayMode **44/44** (มิ้ว 2026-05-30)
```

---

## Manual checklist (มิ้ว 2026-05-30)

### Animals tab
- [x] เปิด warehouse → Animals tab — หัวคอกเป็น `Pen N · X/4 animals` (ไม่มี GUID)
- [x] Slot ว่างแสดง `#N · Empty — tap Add to choose from bag`
- [x] กด **Add** → popup รายการสัตว์ใน hero bag [I] (ชื่อ ×จำนวน)
- [x] เลือกสัตว์ → ใส่ slot ที่กด Add · toast "Placed … in pen."
- [x] คอกครบ 4 ตัว → ตัวที่ 5 ใส่ไม่ได้ · toast "Pen full (max 4 animals)."
- [x] รายการหลายคอก — เลื่อนขึ้น/ลงได้ (wheel + scrollbar)
- [x] Collect / Remove ยังทำงานบน slot ที่มีสัตว์

### NPC shop
- [x] เปิดร้าน (seed / building / pet ฯลฯ) — รายการยาว
- [x] Mouse wheel เลื่อนเร็วขึ้น (≈ crafting panels)
- [x] ลาก scrollbar ด้านขวาได้
- [x] Buy / Sell tab ยังสลับได้ · ซื้อ/ขายได้

---

## 🛑 STOP §C-3 UI

✅ **OFFICIAL CLOSE 2026-05-30** · EM **917/917** · PM **44/44** · manual มิ้วครบ

**ถัดไป:** **§C-5 Affection → Production** (§C-4 ✅ OFFICIAL CLOSE 2026-05-30)

> **หมายเหตุ:** Design **C-3b context menu** (shared straw picker) — **ยัง defer** · ไม่ใช่ gate นี้
