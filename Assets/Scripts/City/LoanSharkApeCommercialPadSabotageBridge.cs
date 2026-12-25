using System.Collections;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.City
{
    /// <summary>World-space Ape walk-in (visual only, V9 §21.2) when the loan is more than 3 days overdue.</summary>
    public sealed class LoanSharkApeCommercialPadSabotageBridge : MonoBehaviour
    {
        private const string HostName = "__LoanSharkApeCommercialPadSabotageBridge";
        internal static LoanSharkApeCommercialPadSabotageBridge Host { get; private set; }
        private static int lastSabotageDayIndex = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            EnsureHostStatic();
        }

        internal static void EnsureHostStatic()
        {
            if (Host != null)
            {
                return;
            }

            GameObject go = new GameObject(HostName);
            DontDestroyOnLoad(go);
            Host = go.AddComponent<LoanSharkApeCommercialPadSabotageBridge>();
        }

        public static void RunDataAndWalkIn()
        {
            EnsureHostStatic();
            if (Host == null)
            {
                return;
            }

            Host.StartCoroutine(Host.VisitRoutine());
        }

        private IEnumerator VisitRoutine()
        {
            LoanSharkApeVisit.Expect();
            yield return RunDataAndWalkInRoutine();
            LoanSharkApeVisit.Over();
        }

        private IEnumerator RunDataAndWalkInRoutine()
        {
            yield return LoanSharkApeCityIndoorWalkGateBridge.EnsureCityIndoorCommerceHubReady();
            if (!CommercialPadApeSabotageCityIndoorScopeBridge.IsCommerceHubReady())
            {
                yield break;
            }

            CityFinanceSystem finance = Object.FindFirstObjectByType<CityFinanceSystem>(FindObjectsInactive.Include);
            if (!LoanDelinquencyActionRules.ShouldRunApeSabotage(finance))
            {
                yield break;
            }

            DelinquencySystem delinquency = Object.FindFirstObjectByType<DelinquencySystem>(FindObjectsInactive.Include);
            int displayOverdue = LoanDelinquencyActionRules.GetDisplayOverdueDays(finance);
            delinquency?.SyncFromFinance(true, displayOverdue);

            DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            int dayIndex = cycle != null ? cycle.TotalDaysElapsed : -1;
            if (dayIndex >= 0 && dayIndex == lastSabotageDayIndex)
            {
                yield return PlayWalkInRoutine();
                yield break;
            }

            // V9 §21.2 — data damage runs only in LoanApeSabotageExecutor (CityFinanceSystem day tick).
            // This walk-in is visual only so the two paths can never damage twice.
            CityBuildingSystem city = Object.FindFirstObjectByType<CityBuildingSystem>(FindObjectsInactive.Include);
            bool hasVisualTarget = CommercialPadApeSabotageCityIndoorScopeBridge.HasVisualTarget(city);
            if (!hasVisualTarget)
            {
                Debug.LogWarning("[LoanSharkApe] Walk-in skipped — no commercial-pad visual target in commerce zone.");
                yield break;
            }

            lastSabotageDayIndex = dayIndex;
            Debug.Log("[LoanSharkApe] Visual walk-in — commerce pad target (damage handled by LoanApeSabotageExecutor).");

            yield return PlayWalkInRoutine();
        }

        private IEnumerator PlayWalkInRoutine()
        {
            if (!CommercialPadApeSabotageCityIndoorScopeBridge.IsActiveSceneCityIndoor())
            {
                Debug.LogWarning("[LoanSharkApe] Walk-in aborted — not in CityIndoor commerce hub.");
                yield break;
            }

            Scene cityIndoor = SceneManager.GetActiveScene();
            CityBuildingSystem city = Object.FindFirstObjectByType<CityBuildingSystem>(FindObjectsInactive.Include);
            BuildingSystem lots = BuildingSystem.Instance
                ?? Object.FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include);

            // He goes to the building that was really broken today. When that one has no place in the market he only
            // makes a scene in front of another, and nothing there is harmed.
            GameObject real = LoanSharkApeVisit.FindTarget(cityIndoor, lots, city);
            GameObject target = real != null
                ? real
                : CommercialPadApeSabotageCityIndoorScopeBridge.ResolveVisualTargetGameObject(city);
            string brokenName = LoanSharkApeVisit.BrokenName(lots);

            Vector3 front = ResolveFront(target, out float half);
            Vector3 stand = front + new Vector3(-(half * 0.4f + HammerReach), -0.3f, 0f);
            Vector3 entry = stand + Vector3.left * WalkUnits;
            GameObject ape = BuildApe(cityIndoor, entry);
            SpriteRenderer body = ape.GetComponent<SpriteRenderer>();
            CameraFollow2D.LookAt(ape.transform, WatchSeconds);
            Debug.Log($"[LoanSharkApe] Walk-in started in scene={cityIndoor.name} target={(target != null ? target.name : "none")} real={real != null}");

            yield return Walk(ape, body, stand, fadeIn: true);
            if (ape == null)
            {
                yield break;
            }

            WorldArtSkin.Perform(ape, WorldAct.Roar, 1.3f, front.x);
            Say(ape, real != null ? "Knock knock! Special delivery!" : "Where is my gold?");
            yield return new WaitForSeconds(1.4f);

            int blows = real != null ? LoanSharkApeVisit.BlowsNeeded : 1;
            WorldDamage walls = WorldDamage.Of(real);
            for (int i = 0; i < blows && ape != null; i++)
            {
                WorldArtSkin.Perform(ape, WorldAct.Ready, WindUpSeconds + 0.05f, front.x);
                yield return new WaitForSeconds(WindUpSeconds);
                WorldArtSkin.Perform(ape, WorldAct.Strike, BlowSeconds, front.x);
                LoanSharkApeVisit.Land();
                if (walls != null)
                {
                    walls.Look();
                }
                else if (real != null)
                {
                    yield return FlashTarget(real);
                    CommercialPadApeSabotageRuinedVisualBridge.ApplyRuinedVisual(real);
                }

                yield return new WaitForSeconds(BlowSeconds + 0.25f);
            }

            if (ape != null)
            {
                WorldArtSkin.Perform(ape, WorldAct.Roar, 1.4f, front.x);
                Say(ape, real != null || brokenName == null
                    ? "Same time tomorrow? Bring gold!"
                    : $"Your {brokenName}? Oops. Pay up!");
            }

            if (brokenName != null)
            {
                UIManager.Instance?.ShowGlobalStatus($"Ape broke your {brokenName} and left no tip. Repair it, and pay the loan before he comes back.");
            }

            yield return new WaitForSeconds(1.6f);
            if (ape != null)
            {
                yield return Walk(ape, body, entry, fadeIn: false);
            }

            if (ape != null)
            {
                Destroy(ape);
            }
        }

        private const float WalkSpeed = 3.4f;
        private const float WalkUnits = 7f;
        private const float HammerReach = 1.7f;
        private const float WindUpSeconds = 0.5f;
        private const float BlowSeconds = 0.35f;
        private const float WatchSeconds = 8.5f;

        private static GameObject BuildApe(Scene scene, Vector3 at)
        {
            GameObject ape = new GameObject("LoanSharkApe_CommercialSabotage");
            SceneManager.MoveGameObjectToScene(ape, scene);
            ape.transform.position = at;
            SpriteRenderer renderer = ape.AddComponent<SpriteRenderer>();
            renderer.color = new Color(0.45f, 0.22f, 0.05f, 1f);
            renderer.sprite = CreatePlaceholderSprite();
            renderer.sortingOrder = 8000;
            WorldArt.StandAt(ape, "ape_wreck", at);
            return ape;
        }

        /// <summary>Comes out of the crowd and goes back into it: the first and last steps are faint.</summary>
        private static IEnumerator Walk(GameObject ape, SpriteRenderer body, Vector3 to, bool fadeIn)
        {
            const float faintUnits = 1.6f;
            Vector3 from = ape.transform.position;
            while (ape != null && Vector3.Distance(ape.transform.position, to) > 0.02f)
            {
                ape.transform.position = Vector3.MoveTowards(ape.transform.position, to, WalkSpeed * Time.deltaTime);
                float gone = Vector3.Distance(ape.transform.position, fadeIn ? from : to);
                Color tone = body.color;
                tone.a = Mathf.Clamp01(0.05f + gone / faintUnits);
                body.color = tone;
                yield return null;
            }
        }

        private static void Say(GameObject ape, string words)
        {
            HeroSpeechBubbleVisualRules.Spawn(ape.transform, words, 2.2f);
        }

        /// <summary>The middle of the building's front wall, on the ground.</summary>
        private static Vector3 ResolveFront(GameObject target, out float halfWidth)
        {
            halfWidth = 1f;
            if (target == null)
            {
                return CityIndoorCommercialZoneLayoutRules.ZoneCenter
                    + CityIndoorCommercialZoneLayoutRules.BuildingPadLocalOffset;
            }

            WorldArtSkin skin = WorldArtSkin.Of(target);
            if (skin == null)
            {
                return target.transform.position;
            }

            halfWidth = skin.Picture.bounds.extents.x;
            return new Vector3(skin.transform.position.x, skin.transform.position.y, 0f);
        }

        private static IEnumerator FlashTarget(GameObject target)
        {
            SpriteRenderer[] renderers = target.GetComponentsInChildren<SpriteRenderer>(true);
            Color[] original = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null)
                {
                    continue;
                }

                original[i] = renderers[i].color;
                renderers[i].color = new Color(1f, 0.35f, 0.35f, 1f);
            }

            yield return new WaitForSeconds(0.2f);

            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null)
                {
                    continue;
                }

                renderers[i].color = original[i];
            }
        }

        private static Sprite CreatePlaceholderSprite()
        {
            Texture2D texture = Texture2D.whiteTexture;
            return Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                64f);
        }
    }
}
