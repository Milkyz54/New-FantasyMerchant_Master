# WorldFarmTile — Commerce Hub Zone Persist VERIFY

> **Parent:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md) · §P2-A farm slice  
> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-03)

---

## ปัญหา

ออก Main → CityIndoor (ศูนย์การค้า) → กลับ Main แล้ว **แปลงที่ขุด/ปลูกหาย** (scene unload ไม่ stash)

## แก้ (ไฟล์ใหม่ + surgical)

| ไฟล์ | บทบาท |
|------|--------|
| `WorldFarmTileZoneTransitionBridge.cs` | stash ก่อนออก Main |
| `WorldFarmTileSaveBridge.cs` | `StashRuntimeTilesForSceneReturn` · `CaptureRuntimeSnapshots` · save นอก Main ไม่ล้างแปลง |
| `ZoneSceneTeleport.cs` | เรียก capture ก่อน `LoadScene` |

## EditMode

- [x] `FarmEnhancementWorldFarmTileSaveRulesTests` — round-trip + stash restore
- [x] `Reg_WorldFarmTileSaveBridge_RoundTripEmptyArrays`

## Manual

- [x] Main → ขุด/ปลูก → City (commerce) → กลับ Main → **แปลงยังอยู่** (มิ้ว รูป #3 2026-06-03)

## 🎉 STOP — OFFICIAL CLOSE

ถัดไป: ไม่บล็อก P2-B — แปลงคงข้ามโซนใน session เดียว
