# §HS13 — Integration Regression Matrix

> **สถานะ:** ✅ ปิดร่วมกับ §HS13 OFFICIAL CLOSE (2026-05-20)  
> อ้างอิง: `Hero_System_DevPlan_v1_4.md` Sprint 9 · `HERO_System_Integration_Checkpoints.md`

---

## Automated (EditMode smoke)

| Check | Test | Pass |
|-------|------|------|
| AM006 Dual Gate Hero Lv.15 | `HeroSystemRegressionSmokeTests.DualGate_AM006_RequiresHero15` | ✅ |
| Merchant Lv.10 @ 2800 EXP | `MerchantProgression_Lv10_At2800Exp` | ✅ |
| Hero max level 20 | `HeroProgression_MaxLevel_Is20` | ✅ |
| Roster 7 heroes | `HeroRoster_HasSevenHeroes` | ✅ |
| Hero bag sell price | `NpcShopHeroBagSell_PriceFromItemDb` | ✅ |

**Full suite (miu):** EditMode **718** · PlayMode **44** (อัปเดตหลัง §MP4 close 2026-05-24)

---

## Manual matrix (HS13 sign-off)

| Area | Scenario | Pass |
|------|----------|------|
| **HS13 UI** | J → 7 heroes · ▶ Active · [Unlock] → center popup 3s | ✅ |
| **HS13 UI** | Swap unlocked · CD header · Swap disabled on CD | ✅ |
| **HS4–HS12** | ปิด OFFICIAL ใน checkpoint แต่ละ § แล้ว | ✅ (ไม่ rerun ทั้ง matrix) |
| **MP1 · LU1** | Merchant bar · Sell I · top level toast | ✅ |
| **MP4** | Sell / sleep / buy+place milestone · save persist | ✅ (miu 2026-05-24) |

---

## Deferred polish (optional later)

- Hero/Skill level-up SFX · particles · EXP bar tween
- Tutorial tooltips (BossHeart · Zincrae · Farming Lv.1)
- Merchant EXP → `GameSaveFile` (ยัง PlayerPrefs)
