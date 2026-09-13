# Farm Enhancement — §REG VERIFY Checkpoint

> **Parent:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md) §REG
> **สถานะ:** ✅ **OFFICIAL CLOSE** 2026-05-29
> **หลังปิด:** §FPF–§D · §B-3 · WorldFarmTile save · §C-5b re-verify

---

## Scope

Regression gate รวมก่อน **Farm Enhancement OFFICIAL CLOSE** — ไม่เพิ่มฟีเจอร์ใหม่

---

## Automated

- [x] EditMode **1000/1000** (2026-05-29 · มิ้ว)
- [x] PlayMode **44/44** (2026-05-29 · มิ้ว)
- [x] **`FarmEnhancementRegValidationTests`** (ใหม่ · 5 tests) — save fields · legacy apply · shop · 21 deco · WFT empty round-trip
- [x] Run All EditMode **1005/1005** · filter farm regression ผ่าน (2026-05-29 · มิ้ว)

**Unity filter (แนะนำ):** `FarmEnhancementRegValidation|FarmLifecycle|FarmPlotPersistence|AnimalAffection|FarmDecoration|WorldFarmTile`

---

## Manual (sign-off)

- [x] Decoration: วาง → Save & Quit → Load → คงอยู่ (2026-05-29 · มิ้ว)
- [x] WorldFarmTile: ขุด → Save & Quit → Load → แปลงคง · ไม่ต้องขุดซ้ำ (2026-05-29 · มิ้ว)
- [x] Hero position: ขุด → ยืนจุด → Save & Quit → Load → ตำแหน่งเดิม (2026-05-29 · มิ้ว)
- [x] B-3: Shovel LMB รื้อ decoration → กลับ Tab (2026-05-29 · มิ้ว)
- [x] Farm light 20:00 / 06:00 (§D-5 regression · 2026-05-29 · มิ้ว)
- [x] Load save เก่า (ก่อน `worldFarmTiles[]` / decoration) ไม่พัง (2026-05-29 · มิ้ว)

---

## Data / catalog

- [x] `NpcShopData`: Tool 5 + Rod + Decoration 7 — `Reg_NpcShop_*` (automated)
- [x] 21 decorations ใน ItemDB — `Reg_DecorationItemDb_*` (automated)
- [x] FP001 ไม่ขาย · AutoWateringCan ไม่อยู่ material shop — `Reg_NpcShop_*` (automated)
- [x] Fishing ฤดูหนาว hint EN — **"Water is frozen — cannot fish"** (LakeZone · Day 82–83 · 2026-05-29 · มิ้ว)
- [x] ไม่มี TODO/FIXME ใน `Assets/Scripts/Farm` bridges ใหม่ (grep 2026-05-29)

---

## 🏁 Farm Enhancement — OFFICIAL CLOSE

✅ **OFFICIAL CLOSE [5b]** 2026-05-29 · มิ้ว sign-off

```
วันที่ปิด: 2026-05-29
EditMode: 1005/1005
PlayMode: 44/44
```

**🛑 STOP §REG** — ✅ ปิดแล้ว · ถัดไป **NC manual** (เลื่อนท้าย) หรือ **UI Polish P2 Onboarding** — ดู [`WORK_Master_Order_After_Hero_v1_0.md`](../Ui%20polish%20and%20onboarding%20design/WORK_Master_Order_After_Hero_v1_0.md)
