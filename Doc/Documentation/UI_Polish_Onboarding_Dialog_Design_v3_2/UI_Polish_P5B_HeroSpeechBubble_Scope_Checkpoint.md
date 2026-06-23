# UI Polish — §P5-B Hero Speech Bubble

> **Parent:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md)  
> **แผน:** [`UI_Polish_Implementation_Plan_v1_0.md`](UI_Polish_Implementation_Plan_v1_0.md) § Phase 5  
> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-03 · มิ้ว regression **1109 EM · 44 PM** sign-off)

---

## Scope

| # | Checkpoint | EditMode | Manual (มิ้ว) |
|---|------------|----------|---------------|
| P5-B.1 | Synergy deactivate → bubble ~2.5s | [x] | [x] |
| P5-B.2 | Pool สุ่ม → ไม่ซ้ำ 3 ครั้งติด | [x] | — |
| P5-B.3 | Synergy activate → bubble | [x] | [x] |
| P5-B.4 | ไม่ซ้อนข้อความ (single active bubble) | [x] | [x] หลัง fix |

## ไฟล์ใหม่

| ไฟล์ | บทบาท |
|------|--------|
| `HeroSpeechBubble.cs` | ShowTrigger API + player follow |
| `HeroSpeechBubbleVisualRules.cs` | world-space bubble + 2.5s fade |
| `HeroSpeechBubbleRunner.cs` | coroutine host |
| `HeroSpeechBubbleHeroClassResolveRules.cs` | active hero → pool class |
| `HeroSpeechBubbleSynergySubscribeBridge.cs` | synergy activate/deactivate hook |
| `HeroSpeechBubbleSingleActiveGuardRules.cs` | แทนที่ bubble เก่า — ไม่ซ้อนตัวอักษร |
| `HeroSpeechBubbleRulesTests.cs` | 4 EditMode tests |

## Touch (surgical)

| ไฟล์ | จุด |
|------|-----|
| `HeroSpeechBubbleRunner.cs` | ClearActive ก่อน spawn · Register/Release guard |

## Manual (มิ้ว — ผ่าน)

- RS001 + SV003 → synergy ติด + bubble activate ✅
- Store in bag → synergy หลุด + bubble deactivate ✅
- รูปที่ 3 ตัวอักษรซ้อน → fix single-active guard ✅

## Regression

- Filter: `HeroSpeechBubbleRulesTests`
- **ผล:** **4/4 Passed** · project EditMode **1109/1109** · PlayMode **44/44** (มิ้ว sign-off รูปล่าสุด)

## Gate §P5-B

- [x] P5-B.1–B.4 ครบ
- [x] มิ้ว manual sign-off

## 🎉 STOP §P5-B OFFICIAL CLOSE — ถัดไป **§P5-C** (AM007 night income)
