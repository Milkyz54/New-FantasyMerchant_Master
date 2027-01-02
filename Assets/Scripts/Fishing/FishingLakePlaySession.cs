using System.Collections;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Fishing
{
    /// <summary>§L10 — ตกปลาใน Lake: cast → timing bar (Space) → inventory (§L3–§L6).</summary>
    public static class FishingLakePlaySession
    {
        private static FishingLakePlaySessionHost s_host;

        public static bool IsActive => s_host != null && s_host.IsSessionRunning;

        /// <summary>The float lies on the water: not while it still flies, and not once a catch is on its way into the hands.</summary>
        public static bool LineInWater => s_host != null && s_host.LineInWater;

        /// <summary>
        /// Something else calls: the line comes in at once. Nothing had eaten the bait, so the answer is what was on the hook; null when there was none,
        /// or when a catch is on its way into the hands already.
        /// </summary>
        public static string PutAway() => s_host != null ? s_host.PutAway() : null;

        public static void TryBegin(FishingSpot spot, bool skipBaitCheck = false, string baitId = null)
        {
            if (spot == null || IsActive)
            {
                return;
            }

            if (!skipBaitCheck && !FishingBaitUseBridge.TryConsumeBaitForCast(out baitId, out _))
            {
                return;
            }

            EnsureHost();
            s_host.StartSession(spot, baitId);
        }

        private static void EnsureHost()
        {
            if (s_host != null)
            {
                return;
            }

            GameObject go = new GameObject(nameof(FishingLakePlaySessionHost));
            Object.DontDestroyOnLoad(go);
            s_host = go.AddComponent<FishingLakePlaySessionHost>();
        }
    }

    internal sealed class FishingLakePlaySessionHost : MonoBehaviour
    {
        private const float WaitLeast = 1f, WaitMost = 3f;      // PHASE1_LakeZone §2.1
        private const float Dragged = 1f;                       // whoever is this far from where they cast was taken away
        private FishingSpot activeSpot;
        private PlayerController angler;
        private Vector3 stood;
        private bool barShown, landing;
        private FishingSystem fishingSystem;
        private FishingMiniGameUI miniGame;
        private bool sessionRunning;
        private bool roundActive;
        private float indicatorPos;
        private float indicatorDir = 1f;
        private float greenStart;
        private float greenWidth;
        private FishRarity activeRarity;
        private IFishingGround ground;                          // the open sea; null at the lake
        private float greenAt;
        private string statusMessage = string.Empty;

        public bool IsSessionRunning => sessionRunning;
        public bool LineInWater => sessionRunning && !landing && Time.time - castAt >= WorldAngling.InWater;

        public string PutAway()
        {
            if (!sessionRunning || landing) return null;
            string bait = castBait;
            WorldAngling.Stop();
            EndSession();
            return bait;
        }

        private void Awake()
        {
            fishingSystem = gameObject.AddComponent<FishingSystem>();
            miniGame = gameObject.AddComponent<FishingMiniGameUI>();
            DayNightSystem dayNight = Object.FindFirstObjectByType<DayNightSystem>(FindObjectsInactive.Include);
            if (dayNight != null)
            {
                SetDayNightRef(dayNight);
            }
        }

        private int stoodStill = -9;
        private string castBait;
        private float castAt;
        public void StartSession(FishingSpot spot, string baitId)
        {
            castBait = baitId;
            castAt = Time.time;
            activeSpot = spot;
            activeRarity = spot.ZoneRarity;
            ground = spot.GetComponent<IFishingGround>();
            sessionRunning = true;
            roundActive = barShown = landing = false;
            miniGame.ResetMissCount();
            statusMessage = "Casting...";
            // Every scene has its own day and night; the one from the last lake is gone.
            SetDayNightRef(Object.FindFirstObjectByType<DayNightSystem>(FindObjectsInactive.Include));
            angler = PlayerStats.Instance ? PlayerStats.Instance.GetComponent<PlayerController>() : null;
            if (angler) stood = angler.transform.position;
            StartCoroutine(CoRunSession());
        }

        // The rod is put away and the hero may walk again.
        private void EndSession()
        {
            StopAllCoroutines();
            roundActive = barShown = landing = sessionRunning = false;
            statusMessage = string.Empty;
            FishingCatchOddsBridge.EndCast();
            if (angler) angler.CanMove = true;
            angler = null;
        }

        private IEnumerator CoRunSession()
        {
            float wait = Mathf.Max(WorldAngling.InWater, Random.Range(WaitLeast, WaitMost) * FishingCatchOddsBridge.WaitScaleNow() * (ground?.Wait ?? 1f));
            yield return new WaitForSeconds(WorldAngling.InWater);
            statusMessage = "Waiting for a bite...";
            yield return new WaitForSeconds(wait - WorldAngling.InWater);

            while (sessionRunning)
            {
                BeginTimingRound();
                float timeout = 4f;
                while (roundActive && timeout > 0f)
                {
                    timeout -= Time.deltaTime;
                    indicatorPos += indicatorDir * Time.deltaTime * miniGame.GetIndicatorSpeed(activeRarity) * (ground?.Pace ?? 1f);
                    greenAt = ground?.Green(greenStart, greenWidth, 4f - timeout) ?? greenStart;
                    if (indicatorPos >= 1f)
                    {
                        indicatorPos = 1f;
                        indicatorDir = -1f;
                    }
                    else if (indicatorPos <= 0f)
                    {
                        indicatorPos = 0f;
                        indicatorDir = 1f;
                    }

                    yield return null;
                }

                // Too early, too late or not at all: it is gone, and after a while another one comes.
                miniGame.RegisterMiss();
                statusMessage = roundActive ? "Too slow - the fish got away" : "Missed - the fish got away";
                roundActive = false;
                ground?.Escapes();
                WorldAngling.Lose();
                yield return new WaitForSeconds(WorldAngling.Gone);
            }
        }

        // The catch is in the bag already; now it is seen coming out of the water.
        private IEnumerator CoLand(string caughtId)
        {
            landing = true;
            if (caughtId != null) WorldAngling.Haul(caughtId, ItemDatabase.TryGetItem(caughtId, out ItemDbEntry item) && item.rarity is "Rare" or "Legendary");
            else WorldAngling.Lose();
            statusMessage = caughtId != null ? "Got it!" : "No room in the bag - it slips away";
            yield return new WaitForSeconds(caughtId != null ? WorldAngling.Hauled : WorldAngling.Gone);
            if (caughtId == null) WorldAngling.Stop();
            var water = activeSpot ? ground : null;
            EndSession();
            if (caughtId != null && water != null && water.Shown(caughtId)) yield break;
            FantasyMerchant.UI.UIManager.Instance?.ShowPrompt(caughtId != null ? "Caught: " + ItemDatabase.GetItemDisplayName(caughtId) : "Could not store catch. Check hero bag.");
        }

        private void BeginTimingRound()
        {
            if (ground != null) activeRarity = ground.Bites(castBait);
            greenWidth = miniGame.GetGreenZoneWidth(activeRarity);
            greenStart = greenAt = Random.Range(0f, Mathf.Max(0f, 1f - greenWidth));
            indicatorPos = 0f;
            indicatorDir = 1f;
            roundActive = barShown = true;
            statusMessage = "A bite! Press Space in the green";
            WorldAngling.Bite();
        }

        private void Update()
        {
            if (!sessionRunning) return;
            // While a scene is told over the water the keys are the scene's, the one that ends it included.
            if (FantasyMerchant.UI.MenuPause.GameStandsStill) stoodStill = Time.frameCount;
            bool keys = Time.frameCount > stoodStill + 1;
            if (activeSpot == null || !landing && (keys && Input.GetKeyDown(KeyCode.Escape) || TakenAway()))
            {
                WorldAngling.Stop();
                EndSession();
                return;
            }
            if (angler) angler.CanMove = false;                 // nobody walks off with a line in the water
            FishingBoard.Play(statusMessage, barShown, indicatorPos, greenAt, greenWidth, miniGame.HintShouldShow && !landing);
            if (!roundActive)
            {
                return;
            }

            if (!keys || !FantasyMerchant.UI.ShortcutKeys.Down(KeyCode.Space))
            {
                return;
            }

            Pull();
        }

        // Space, wherever the float is on the bar.
        private void Pull()
        {
            roundActive = false;
            if (!miniGame.IsHit(indicatorPos, greenAt, greenWidth)) return;
            string caught = ResolveCatch();
            StopAllCoroutines();
            StartCoroutine(CoLand(caught));
        }

        private bool TakenAway() =>
            angler && ((angler.transform.position - stood).sqrMagnitude > Dragged * Dragged || PlayerStats.Instance && PlayerStats.Instance.CurrentHp <= 0f);

        /// <summary>What went into the bag; null when nothing did.</summary>
        private string ResolveCatch()
        {
            if (fishingSystem == null)
            {
                FishingCatchOddsBridge.EndCast();
                return null;
            }

            if (ground != null)
            {
                string mine = ground.Caught();
                FishingCatchOddsBridge.EndCast();
                return mine;
            }

            string id = FishingRandomEvent.TryRollSpecialMaterial(out string special)
                ? special : FishingLakeCatchIdRules.MapLakeRollToFarmCatchId(fishingSystem.RollFishWithBait(castBait));
            FishingCatchOddsBridge.EndCast();
            if (!FishingCatchHeroBagBridge.TryStoreAndAwardExperience(id)) return null;
            if (Economy.FarmCatchFishItemRules.IsFarmCatchFishItemId(id) || id == "SalmonMeat")
                UI.TrophyBook.Fish(id == Economy.FarmCatchFishItemRules.LegendaryFishId);
            return id;
        }

        private void SetDayNightRef(DayNightSystem dayNight)
        {
            var field = typeof(FishingSystem).GetField(
                "dayNight",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            field?.SetValue(fishingSystem, dayNight);
        }
    }
}
