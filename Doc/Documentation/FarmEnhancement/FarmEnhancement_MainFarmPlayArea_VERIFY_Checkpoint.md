# Farm Enhancement — Main Farm Play Area (Stardew-style) VERIFY Checkpoint

> **Parent:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md) · [`FarmEnhancement_D2_VERIFY_Checkpoint.md`](FarmEnhancement_D2_VERIFY_Checkpoint.md)
> **Design intent:** ทั้งแผนที่ **Main** = พื้นที่ฟาร์ม (ปลูก/ขุด/ตกแต่งได้อิสระ) · ไม่ใช่ trigger เล็ก 3×3
> **Updated:** 2026-05-30 · ✅ **OFFICIAL CLOSE** (รวม §D-2 sign-off)

---

## Scope

- **Main scene ทั้งแมพ** = farm play area (Stardew Valley feel)
- **Free-form till/plant** — มีอยู่แล้ว (`WorldFarmRuntimeBootstrap` · Main only)
- **§D-2 Tab panel** — ใช้ได้ทุกที่บน Main (ไม่ต้องยืน trigger เล็ก)
- **MapZoneManager** — runtime ขยาย `FarmZone` collider 320×200 บน Main

**ไฟล์ใหม่:**
- `MainFarmPlayAreaRules.cs` — scene == Main
- `MainSceneFarmZoneLayoutRules.cs` — collider bounds
- `MainSceneFarmZoneBootstrap.cs` — runtime expand FarmZone

**Touch (เฉพาะจุด):** `FarmDecorationPanelZoneRules.cs` — ใช้ Main scene แทน `ZoneType.Farm`

**ไม่แตะ:** `GameBootstrapper.cs` · `WorldFarmTillController.cs` (logic เดิมพอ)

---

## EditMode

- [x] `MainFarmPlayAreaRulesTests` · `FarmEnhancementD2RulesTests`
- [x] Run All **958/958** · PlayMode **44/44**

**Unity filter:** `MainFarmPlayArea` · `FarmDecorationPanel`

---

## Manual — ✅ (รวม §D-2 sign-off 2026-05-30)

- [x] ขุด/ปลูกทั่ว Main · Tab outdoor · ปิดเมื่อ Forest / **E เข้าบ้าน**

---

## 🛑 STOP

✅ **OFFICIAL CLOSE 2026-05-30** (gate D-1b ปิดคู่ §D-2)
