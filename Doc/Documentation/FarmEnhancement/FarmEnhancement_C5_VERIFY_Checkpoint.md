# Farm Enhancement — §C-5 Affection → Production VERIFY Checkpoint

> **Parent:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md)
> **Design:** [`FarmEnhancement_Design_v1_3.md`](FarmEnhancement_Design_v1_3.md) §4.2
> **Updated:** 2026-05-30 · ✅ **OFFICIAL CLOSE**

---

## Scope

Bond level ณ ตอนเก็บผลผลิต → ปริมาณที่ได้:

| Bond Lv | Affection | Bonus +1 item | Double drop |
|---------|-----------|---------------|-------------|
| 1 | 0–10 | — | — |
| 2 | 11–30 | 10% | — |
| 3 | 31–60 | 20% | 5% |
| 4 | 61–100 | 30% | 10% |

**ไฟล์ใหม่:** `AnimalAffectionProductionRules.cs` · `AnimalAffectionProductionBridge.cs` · `WarehouseStoragePersistRules.cs` · `AnimalFeedHeldNotifyBridge.cs`  
**Touch (เฉพาะจุด):** `AnimalFarmSystem.TryCollectSlot` · `ApplySaveSnapshots` · Barn feed · legacy migrate exclude

---

## EditMode

- [x] `FarmEnhancementC5RulesTests` — Lv2 +10% · Lv3 +20%+5% double · Lv4 +30%+10% double
- [x] `FarmEnhancementC5PolishRulesTests` — warehouse persist · feed hint

---

## Manual checklist — ✅ ผ่านครบ (มิ้ว sign-off 2026-05-30)

- [x] Bond Lv.1 → เก็บได้ **x1** เสมอ
- [x] Bond Lv.2+ → บางครั้ง **x2** (bonus)
- [x] Bond Lv.3/4 → **x2/x4** (double drop)
- [x] Barn E collect · Warehouse Collect · summary `Collected … xN` ถูก
- [x] Feed ต้องถืออาหารในมือ (RMB) · popup 2s เมื่อไม่ถือ
- [x] Save/Load — ผลผลิต **ready ใน pen** คงอยู่ · Storage ไม่เด้งเข้า hero เอง
- [x] C-4 / C-3a regression

**Regression:** EditMode **936/936** · PlayMode **44/44**

---

## 🛑 STOP §C-5

✅ **OFFICIAL CLOSE 2026-05-30** · EM **936/936** · PM **44/44**

**ถัดไป:** **§D Farm Decoration** หรือ **C-3b context menu defer**

> **§C-5b polish (2026-05-30):** Save & Quit คืนตำแหน่งฮีโรรวม Barn → [`FarmEnhancement_C5b_PlayerPosition_VERIFY_Checkpoint.md`](FarmEnhancement_C5b_PlayerPosition_VERIFY_Checkpoint.md)
