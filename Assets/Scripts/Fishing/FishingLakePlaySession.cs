using System.Collections;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Fishing
{
    /// <summary>§L10 — ตกปลาใน Lake: cast → timing bar (Space) → inventory (§L3–§L6).</summary>
    public static class FishingLakePlaySession
    {
        private static FishingLakePlaySessionHost s_host;

        public static bool IsActive => s_host != null && s_host.IsSessionRunning;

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
        private FishingSpot activeSpot;
        private FishingSystem fishingSystem;
        private FishingMiniGameUI miniGame;
        private bool sessionRunning;
        private bool roundActive;
        private float indicatorPos;
        private float indicatorDir = 1f;
        private float greenStart;
        private float greenWidth;
        private FishRarity activeRarity;
        private string statusMessage = string.Empty;

        public bool IsSessionRunning => sessionRunning;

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

        private string castBait;
        public void StartSession(FishingSpot spot, string baitId)
        {
            castBait = baitId;
            activeSpot = spot;
            activeRarity = spot.ZoneRarity;
            sessionRunning = true;
            roundActive = false;
            miniGame.ResetMissCount();
            statusMessage = "Casting...";
            StartCoroutine(CoRunSession());
        }

        private IEnumerator CoRunSession()
        {
            yield return new WaitForSeconds(Random.Range(1f, 2f) * FishingCatchOddsBridge.WaitScaleNow());

            while (sessionRunning)
            {
                BeginTimingRound();
                float timeout = 4f;
                while (roundActive && timeout > 0f)
                {
                    timeout -= Time.deltaTime;
                    indicatorPos += indicatorDir * Time.deltaTime * 1.35f;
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

                if (roundActive)
                {
                    miniGame.RegisterMiss();
                    statusMessage = miniGame.HintShouldShow ? "Too many misses — press Space in the green zone" : "Fish got away... try again";
                    roundActive = false;
                    yield return new WaitForSeconds(0.6f);
                }
            }

            sessionRunning = false;
            statusMessage = string.Empty;
        }

        private void BeginTimingRound()
        {
            greenWidth = miniGame.GetGreenZoneWidth(activeRarity);
            greenStart = Random.Range(0f, Mathf.Max(0f, 1f - greenWidth));
            indicatorPos = 0f;
            indicatorDir = 1f;
            roundActive = true;
            statusMessage = "Press Space in the green zone!";
        }

        private void Update()
        {
            if (sessionRunning && (activeSpot == null || Input.GetKeyDown(KeyCode.Escape)))
            {
                StopAllCoroutines();
                roundActive = sessionRunning = false;
                FishingCatchOddsBridge.EndCast();
                return;
            }
            if (!roundActive)
            {
                return;
            }

            if (!Input.GetKeyDown(KeyCode.Space))
            {
                return;
            }

            roundActive = false;
            if (miniGame.IsHit(indicatorPos, greenStart, greenWidth))
            {
                bool caught = ResolveCatch();
                sessionRunning = false;
                FantasyMerchant.UI.UIManager.Instance?.ShowPrompt(caught ? "Caught!" : "Could not store catch. Check hero bag.");
            }
            else
            {
                miniGame.RegisterMiss();
                statusMessage = "Missed!";
            }
        }

        private bool ResolveCatch()
        {
            if (fishingSystem == null)
            {
                FishingCatchOddsBridge.EndCast();
                return false;
            }

            string id = FishingRandomEvent.TryRollSpecialMaterial(out string special)
                ? special : FishingLakeCatchIdRules.MapLakeRollToFarmCatchId(fishingSystem.RollFishWithBait(castBait));
            FishingCatchOddsBridge.EndCast();
            return FishingCatchHeroBagBridge.TryStoreAndAwardExperience(id);
        }

        private void OnGUI()
        {
            if (!sessionRunning)
            {
                return;
            }

            const int boxW = 420;
            const int boxH = 120;
            GUILayout.BeginArea(new Rect((Screen.width - boxW) * 0.5f, Screen.height - 160f, boxW, boxH), GUI.skin.box);
            GUILayout.Label(statusMessage);
            GUILayout.Label("Press Space in the green zone");
            if (roundActive)
            {
                DrawTimingBar(boxW - 24);
            }

            if (miniGame.HintShouldShow)
            {
                GUILayout.Label("Hint: wait for the green zone, then press Space");
            }

            GUILayout.EndArea();
        }

        private void DrawTimingBar(int width)
        {
            Rect track = GUILayoutUtility.GetRect(width, 22f);
            GUI.Box(track, GUIContent.none);
            float greenX = track.x + greenStart * track.width;
            Rect green = new Rect(greenX, track.y + 2f, greenWidth * track.width, track.height - 4f);
            GUI.color = new Color(0.35f, 0.85f, 0.45f, 0.9f);
            GUI.DrawTexture(green, Texture2D.whiteTexture);
            GUI.color = Color.white;
            float ix = track.x + indicatorPos * track.width;
            Rect ind = new Rect(ix - 3f, track.y, 6f, track.height);
            GUI.color = Color.yellow;
            GUI.DrawTexture(ind, Texture2D.whiteTexture);
            GUI.color = Color.white;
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
