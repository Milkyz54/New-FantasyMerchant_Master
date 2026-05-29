using System.Collections;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.City
{
    /// <summary>World-space Ape walk-in that damages only commercial-pad buildings when loan is 3+ days overdue.</summary>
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

            Host.StartCoroutine(Host.RunDataAndWalkInRoutine());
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

            CityBuildingSystem city = Object.FindFirstObjectByType<CityBuildingSystem>(FindObjectsInactive.Include);
            string sabotagedId = CommercialPadApeSabotageBridge.TryApply(city);
            bool hasVisualTarget = CommercialPadApeSabotageCityIndoorScopeBridge.HasVisualTarget(city);
            if (string.IsNullOrWhiteSpace(sabotagedId) && !hasVisualTarget)
            {
                Debug.LogWarning("[LoanSharkApe] Sabotage skipped — no commercial-pad target in commerce zone.");
                yield break;
            }

            lastSabotageDayIndex = dayIndex;

            if (!string.IsNullOrWhiteSpace(sabotagedId))
            {
                Debug.Log($"[LoanSharkApe] Sabotaged commercial building {sabotagedId}.");
            }
            else if (hasVisualTarget)
            {
                Debug.Log("[LoanSharkApe] Visual walk-in — commerce pad target (tier damage skipped).");
            }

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
            GameObject target = CommercialPadApeSabotageCityIndoorScopeBridge.ResolveVisualTargetGameObject(city);
            Vector3 destination = ResolveWalkDestination(target);
            LoanSharkApeCommercialPadWalkPathBridge.TryResolvePadEntryExit(
                cityIndoor,
                out Vector3 spawn,
                out Vector3 exitCorner);

            GameObject ape = new GameObject("LoanSharkApe_CommercialSabotage");
            SceneManager.MoveGameObjectToScene(ape, cityIndoor);
            ape.transform.position = new Vector3(spawn.x, destination.y, 0f);
            ape.transform.localScale = new Vector3(3.5f, 3.5f, 1f);
            SpriteRenderer renderer = ape.AddComponent<SpriteRenderer>();
            renderer.color = new Color(0.45f, 0.22f, 0.05f, 1f);
            renderer.sprite = CreatePlaceholderSprite();
            renderer.sortingOrder = 8000;
            Debug.Log($"[LoanSharkApe] Walk-in started in scene={SceneManager.GetActiveScene().name} target={destination}");

            const float walkSpeed = 3f;
            const float maxSeconds = 8f;
            float elapsed = 0f;
            while (ape != null &&
                   Vector3.Distance(ape.transform.position, destination) >= 0.3f &&
                   elapsed < maxSeconds)
            {
                ape.transform.position = Vector3.MoveTowards(
                    ape.transform.position,
                    destination,
                    walkSpeed * Time.deltaTime);
                elapsed += Time.deltaTime;
                yield return null;
            }

            if (target != null)
            {
                yield return FlashTarget(target);
                CommercialPadApeSabotageRuinedVisualBridge.ApplyRuinedVisual(target);
            }

            yield return new WaitForSeconds(0.8f);

            Vector3 exit = new Vector3(
                exitCorner.x,
                ape != null ? ape.transform.position.y : destination.y,
                0f);
            elapsed = 0f;
            while (ape != null &&
                   Vector3.Distance(ape.transform.position, exit) >= 0.3f &&
                   elapsed < maxSeconds)
            {
                ape.transform.position = Vector3.MoveTowards(
                    ape.transform.position,
                    exit,
                    walkSpeed * Time.deltaTime);
                elapsed += Time.deltaTime;
                yield return null;
            }

            if (ape != null)
            {
                Destroy(ape);
            }
        }

        private static Vector3 ResolveWalkDestination(GameObject target)
        {
            if (target != null)
            {
                return target.transform.position;
            }

            return CityIndoorCommercialZoneLayoutRules.ZoneCenter
                + CityIndoorCommercialZoneLayoutRules.BuildingPadLocalOffset;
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
