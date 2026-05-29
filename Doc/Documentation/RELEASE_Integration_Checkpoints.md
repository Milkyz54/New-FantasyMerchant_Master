# Release / Steam Readiness — Integration Checkpoints

> หลัง **Phase 4 OFFICIAL CLOSE** (§U1–§U7) · เริ่มรอบ Release hygiene 2026-05-22  
> อ้างอิง: [`Release_Readiness_Checklist.md`](../Dev/Release_Readiness_Checklist.md) · [`PHASE4_Integration_Checkpoints.md`](PHASE4_Integration_Checkpoints.md)

**Rules:** surgical code only if gate fails · polish แยกตามแผนมิ้ว · **STOP** หลัง checklist

---

## Progress

| Track | เนื้อหา | Auto | Manual | สถานะ |
|-------|---------|------|--------|--------|
| **R-A** | Regression Run All | ✅ | — | **PASS** |
| **R-B** | Validate Build Gate | ✅ | — | **PASS** |
| **R-C** | Player build (macOS) | ✅ | ☐ | **รอมิ้ว smoke** |
| **R-D** | Checklist sync | ✅ | — | **PASS** |
| **R-E** | Must-fix vs polish | — | ☐ | มิ้ว review |

---

## R-A — Regression (หลัง Phase 4)

| | |
|--|--|
| EditMode | **514/514** — `Logs/release-editmode-all.xml` (2026-05-22 agent CLI) |
| PlayMode | **44/44** — `Logs/release-playmode-all.xml` |

**Stop — R-A ผ่าน**

---

## R-B — Validate Build Gate

| | |
|--|--|
| CLI | `SteamReadyBuildPipeline.ValidateBuildGate` exit **0** |
| Log | `Logs/release-validate-gate.log` — `[SteamReadyBuildPipeline] Build gate validation passed.` |

**Stop — R-B ผ่าน**

---

## R-C — Player build + smoke (macOS)

| | |
|--|--|
| Build | **StandaloneOSX** → `Builds/macOS/FantasyMerchant.app` (~119M) |
| Log | `Logs/release-macos-build.log` — Build succeeded (2026-05-22) |
| Windows | ข้ามในรอบนี้ (agent บน macOS) — มิ้ว re-build ตาม §11 ถ้าต้องการ depot Win |

### Manual (มิ้ว) — เปิด `.app` ไม่ใช่ Editor

| # | ทำ | ผ่าน? |
|---|-----|-------|
| R-C1 | เปิด build → ไม่มี error แดง blocking ตอนเข้า Main | ☐ |
| R-C2 | Main → CityIndoor → กด **L** dashboard · Sleep 1 วัน · **Save&Quit** โหลดกลับ | ☐ |
| R-C3 | Utilities: blueprint คง · Night Market toast 21:00 (ถ้ามี UT001 T1+) | ☐ |
| R-C4 | HUD: gold / เวลา / ฤดู มุมขวาล่าง อัปเดตบน build | ☐ |

**Stop — Release OFFICIAL CLOSE เมื่อ R-C1..C4 ผ่าน**

---

## R-D — Checklist / docs sync

- [x] `Release_Readiness_Checklist.md` snapshot → **514+44** + Phase 4
- [x] ไฟล์นี้ (`RELEASE_Integration_Checkpoints.md`)

---

## R-E — Must-fix vs polish (ไม่บล็อก build)

| รายการ | ประเภท | บล็อก release? |
|--------|--------|----------------|
| Font `\U0001F504` ใน `CooldownText` | polish | ไม่ |
| Steam store page / Steamworks SDK | หลัง polish | ใช่ (store) |
| Save dual-backup | N/A | ไม่ (§11 M4) |

---

## OFFICIAL CLOSE (กรอกเมื่อ R-C manual ครบ)

```
Release hygiene OFFICIAL CLOSE
วันที่:      ___________
Regression: 514/514 · 44/44
Build gate: PASS
macOS build: Builds/macOS/FantasyMerchant.app
Sign-off:    มิ้ว (R-C1..C4)
```
