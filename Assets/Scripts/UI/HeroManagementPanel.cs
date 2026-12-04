using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public class HeroManagementPanel : MonoBehaviour
    {
        public static event Action<float> OnSwapCooldownStarted;
        public static event Action OnSwapCooldownEnded;

        [SerializeField] private HeroRosterSystem roster;
        [SerializeField] private HeroGradeExchangeSystem exchange;
        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private TextMeshProUGUI swapCooldownText;
        [SerializeField] private TextMeshProUGUI heroStatsText;
        [SerializeField] private TMP_InputField heroIdInput;
        [SerializeField] private TMP_InputField heartIdInput;
        [SerializeField] private Button swapButton;
        [SerializeField] private Button berserkerButton;
        [SerializeField] private Button guardianButton;
        [SerializeField] private Button traderButton;
        [SerializeField] private FatigueSystem fatigueSystem;
        [SerializeField] private string defaultHeroId = "HERO_FALLBACK";
        [SerializeField] private string defaultHeartId = "HEART_T1";
        [SerializeField] private bool enforceInputValidation = true;
        [SerializeField] private string heroDataCsvResourcePath = "Data/HeroData";

        private static readonly Regex HeroIdPattern = new Regex("^[A-Z0-9_]+$");
        private static readonly Regex HeartIdPattern = new Regex("^HEART_T[1-3]$");

        private readonly Dictionary<string, float> swapCooldownByHeroId = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
        private float defaultSwapCooldownSeconds;
        private float swapCooldownRemaining;
        private bool swapCooldownActive;
        private Color swapButtonOriginalColor = Color.white;

        private void Awake()
        {
            SetPanelUnlocked(GamePhaseManager.Current >= GamePhase.Phase2);
            CacheSwapButtonColor();
            LoadSwapCooldownSettings();
        }

        private void OnEnable()
        {
            GamePhaseManager.OnPhaseChanged += HandlePhaseChanged;
        }

        private void OnDisable()
        {
            GamePhaseManager.OnPhaseChanged -= HandlePhaseChanged;
        }

        private void Update()
        {
            TickSwapCooldown();
            RefreshSwapCooldownLabel();
            RefreshHeroStats();
            UpdateSpecializationButtonsState();
        }

        public void SwapClass(string specializationName)
        {
            SwapClass(ResolveHeroId(string.Empty), ResolveHeartId(string.Empty), specializationName);
        }

        public void SwapClass(string heroId, string heartId, string specializationName)
        {
            if (!Enum.TryParse(specializationName, true, out HeroSpecialization specialization))
            {
                SetStatus($"Invalid specialization: {specializationName}");
                return;
            }

            ApplySpecialization(heroId, heartId, specialization);
        }

        public void SetDungeonHero(string heroId)
        {
            heroId = ResolveHeroId(heroId);
            bool ok = roster != null && roster.SetActiveDungeonHero(heroId);
            if (ok)
            {
                SetStatus($"Dungeon hero set: {heroId}");
                return;
            }

            int cooldownDays = roster != null ? roster.GetRemainingSwitchCooldownDays() : 0;
            if (cooldownDays > 0)
            {
                SetStatus($"Swap cooldown active: {cooldownDays} day(s) remaining");
            }
            else
            {
                SetStatus($"Failed to set dungeon hero: {heroId}");
            }
        }

        /// <summary>
        /// RETIRED 2026-12-04 — said "yet" for a year and that word is what caused the trouble.
        /// Nothing is pending here: the owner ruled that defending the city means going and fighting
        /// the raid boss, so there is no passive reduction to wire up. See C11.
        /// </summary>
        public const string CityDefenseNotWiredNote = "not used — fight the raid boss yourself";

        /// <summary>
        /// RETIRED 2026-12-04 — unreachable and meant to stay that way.
        ///
        /// <para>No button, scene or prefab calls this, so the flag it sets can only ever be true in
        /// a test. It survives from the multi-hero design where benched heroes could be posted to
        /// guard the city; the game is played one hero at a time now, and that hero is the player's
        /// own character.</para>
        ///
        /// <para>Before wiring a button to this, read C11 in
        /// Doc/Documentation/World_Navigation_Collision_Integration_Checkpoints.md. A full
        /// implementation of the plan's §8.5 garrison was written against it once and withdrawn,
        /// because that formula excludes the hero under the player's control and so returns 0% in a
        /// one-hero game. RetiredCityDefenseFlagV9Tests fails if this becomes reachable.</para>
        /// </summary>
        public void SetCityDefense(string heroId, bool assigned)
        {
            heroId = ResolveHeroId(heroId);
            bool ok = roster != null && roster.AssignHeroToCityDefense(heroId, assigned);
            SetStatus(ok
                ? $"City defense {(assigned ? "assigned" : "removed")}: {heroId} — {CityDefenseNotWiredNote}"
                : $"Failed city assignment: {heroId}");
        }

        public void ExchangeHeartForGrade(string heroId, string heartId)
        {
            heroId = ResolveHeroId(heroId);
            heartId = ResolveHeartId(heartId);
            HeroGrade before = TryGetHeroGrade(heroId);
            bool ok = exchange != null && exchange.ExchangeBossHeartForGrade(heroId, HeroHeartSpendIdRules.ResolveRuntime(heartId)) /* V9 R6 Q22 */;
            HeroGrade after = TryGetHeroGrade(heroId);
            SetStatus(ok
                ? $"Grade upgraded: {heroId} {before} -> {after}"
                : $"Failed grade exchange for {heroId}");
        }

        private string pendingRerollConfirmKey;
        private float pendingRerollConfirmTime;

        public void RerollGrade(string heroId, string heartId)
        {
            heroId = ResolveHeroId(heroId);
            heartId = ResolveHeartId(heartId);
            HeroGrade before = TryGetHeroGrade(heroId);

            // V9 §26.4 #3: warn before rerolling an A/S hero (the reroll itself is unchanged and may lower the grade).
            if (HeroGradeRerollWarningRules.ShouldWarn(before))
            {
                string key = heroId + "|" + heartId;
                float now = Time.realtimeSinceStartup;
                if (!HeroGradeRerollWarningRules.IsConfirmed(pendingRerollConfirmKey, pendingRerollConfirmTime, key, now))
                {
                    pendingRerollConfirmKey = key;
                    pendingRerollConfirmTime = now;
                    SetStatus(HeroGradeRerollWarningRules.BuildWarning(heroId, before));
                    return;
                }
            }

            pendingRerollConfirmKey = null;
            bool ok = exchange != null && exchange.RerollHeroGradeWithHeart(heroId, HeroHeartSpendIdRules.ResolveRuntime(heartId)) /* V9 R6 Q22 */;
            HeroGrade after = TryGetHeroGrade(heroId);
            SetStatus(ok
                ? $"Grade rerolled: {heroId} {before} -> {after}"
                : $"Failed grade reroll for {heroId}");
        }

        public void ApplySpecialization(string heroId, string heartId, HeroSpecialization specialization)
        {
            if (swapCooldownActive)
            {
                SetStatus($"Swap cooldown active: {FormatCooldown(swapCooldownRemaining)}");
                return;
            }

            heroId = ResolveHeroId(heroId);
            heartId = ResolveHeartId(heartId);
            float combatBefore = roster != null ? roster.GetActiveHeroCombatMultiplier() : 1f;
            float costBefore = roster != null ? roster.GetActiveHeroResourceCostMultiplier() : 1f;
            float marketBefore = roster != null ? roster.GetActiveHeroMarketProfitMultiplier() : 1f;
            bool ok = exchange != null && exchange.ApplyHeartSpecialization(heroId, HeroHeartSpendIdRules.ResolveRuntime(heartId), specialization) /* V9 R6 Q22 */;
            if (!ok)
            {
                SetStatus($"Failed specialization upgrade for {heroId}");
                return;
            }

            float cooldownSeconds = GetSwapCooldownSeconds(heroId);
            StartSwapCooldown(cooldownSeconds);

            float combatAfter = roster != null ? roster.GetActiveHeroCombatMultiplier() : 1f;
            float costAfter = roster != null ? roster.GetActiveHeroResourceCostMultiplier() : 1f;
            float marketAfter = roster != null ? roster.GetActiveHeroMarketProfitMultiplier() : 1f;
            SetStatus(
                $"Spec set: {heroId} -> {specialization} | Combat {combatBefore:0.00}->{combatAfter:0.00}, Cost {costBefore:0.00}->{costAfter:0.00}, Profit {marketBefore:0.00}->{marketAfter:0.00}");
        }

        public void ApplySpecializationByName(string heroId, string heartId, string specializationName)
        {
            SwapClass(heroId, heartId, specializationName);
        }

        public void ApplyBerserkerPath(string heroId, string heartId)
        {
            ApplySpecialization(heroId, heartId, HeroSpecialization.Berserker);
        }

        public void ApplyGuardianPath(string heroId, string heartId)
        {
            ApplySpecialization(heroId, heartId, HeroSpecialization.Guardian);
        }

        public void ApplyTraderPath(string heroId, string heartId)
        {
            ApplySpecialization(heroId, heartId, HeroSpecialization.Trader);
        }

        public void ApplyBerserkerPathDefault()
        {
            ApplyBerserkerPath(ResolveHeroId(string.Empty), ResolveHeartId(string.Empty));
        }

        public void ApplyGuardianPathDefault()
        {
            ApplyGuardianPath(ResolveHeroId(string.Empty), ResolveHeartId(string.Empty));
        }

        public void ApplyTraderPathDefault()
        {
            ApplyTraderPath(ResolveHeroId(string.Empty), ResolveHeartId(string.Empty));
        }

        public void BindSystems(HeroRosterSystem rosterSystem, HeroGradeExchangeSystem exchangeSystem)
        {
            roster = rosterSystem;
            exchange = exchangeSystem;
        }

        public void SetDefaultSelection(string heroId, string heartId)
        {
            defaultHeroId = string.IsNullOrWhiteSpace(heroId) ? defaultHeroId : heroId;
            defaultHeartId = string.IsNullOrWhiteSpace(heartId) ? defaultHeartId : heartId;
        }

        public bool CanExecuteSpecializationAction()
        {
            if (!enforceInputValidation)
            {
                return true;
            }

            string heroId = ResolveHeroId(string.Empty);
            string heartId = ResolveHeartId(string.Empty);
            return IsHeroIdValid(heroId) && IsHeartIdValid(heartId);
        }

        private void HandlePhaseChanged(GamePhase phase)
        {
            SetPanelUnlocked(phase >= GamePhase.Phase2);
        }

        private void SetPanelUnlocked(bool unlocked)
        {
            gameObject.SetActive(unlocked);
        }

        private void RefreshHeroStats()
        {
            if (heroStatsText == null || roster == null)
            {
                return;
            }

            string heroId = ResolveHeroId(string.Empty);
            if (!roster.TryGetHeroGrade(heroId, out HeroGrade grade))
            {
                heroStatsText.text = "Hero stats unavailable";
                return;
            }

            HeroSpecialization specialization = HeroSpecialization.None;
            var heroes = roster.Heroes;
            for (int i = 0; i < heroes.Count; i++)
            {
                if (heroes[i] != null && heroes[i].heroId == heroId)
                {
                    specialization = heroes[i].specialization;
                    break;
                }
            }

            float stamina = fatigueSystem != null ? fatigueSystem.CurrentStamina : 0f;
            heroStatsText.text =
                $"Hero: {heroId}\nGrade: {grade}\nSpec: {specialization}\nCombat x{roster.GetActiveHeroCombatMultiplier():0.00}\nStamina: {stamina:0}";
        }

        private string ResolveHeroId(string heroId)
        {
            if (!string.IsNullOrWhiteSpace(heroId))
            {
                return heroId.Trim();
            }

            if (heroIdInput != null && !string.IsNullOrWhiteSpace(heroIdInput.text))
            {
                return heroIdInput.text.Trim();
            }

            if (!string.IsNullOrWhiteSpace(defaultHeroId))
            {
                return defaultHeroId;
            }

            return roster != null ? roster.ActiveDungeonHeroId : string.Empty;
        }

        private string ResolveHeartId(string heartId)
        {
            if (!string.IsNullOrWhiteSpace(heartId))
            {
                return heartId.Trim();
            }

            if (heartIdInput != null && !string.IsNullOrWhiteSpace(heartIdInput.text))
            {
                return heartIdInput.text.Trim();
            }

            return defaultHeartId;
        }

        private void UpdateSpecializationButtonsState()
        {
            bool canExecute = CanExecuteSpecializationAction() && !swapCooldownActive;
            SetButtonInteractable(berserkerButton, canExecute);
            SetButtonInteractable(guardianButton, canExecute);
            SetButtonInteractable(traderButton, canExecute);
            SetButtonInteractable(swapButton, !swapCooldownActive);
        }

        private static void SetButtonInteractable(Button button, bool interactable)
        {
            if (button != null)
            {
                button.interactable = interactable;
            }
        }

        private static bool IsHeroIdValid(string heroId)
        {
            return !string.IsNullOrWhiteSpace(heroId) && HeroIdPattern.IsMatch(heroId.Trim());
        }

        private static bool IsHeartIdValid(string heartId)
        {
            return !string.IsNullOrWhiteSpace(heartId) && HeartIdPattern.IsMatch(heartId.Trim());
        }

        private void SetStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
            }

            UIManager.Instance?.ShowGlobalStatus(message);
            Debug.Log($"[HeroManagementPanel] {message}");
        }

        private HeroGrade TryGetHeroGrade(string heroId)
        {
            if (roster != null && roster.TryGetHeroGrade(heroId, out HeroGrade grade))
            {
                return grade;
            }

            return HeroGrade.C;
        }

        private void TickSwapCooldown()
        {
            if (!swapCooldownActive)
            {
                return;
            }

            swapCooldownRemaining = Mathf.Max(0f, swapCooldownRemaining - Time.unscaledDeltaTime);
            if (swapCooldownRemaining <= 0f)
            {
                EndSwapCooldown();
            }
        }

        private void StartSwapCooldown(float totalCooldownSeconds)
        {
            swapCooldownRemaining = Mathf.Max(0f, totalCooldownSeconds);
            swapCooldownActive = swapCooldownRemaining > 0f;

            if (swapCooldownActive)
            {
                SetSwapButtonVisualLocked(true);
                OnSwapCooldownStarted?.Invoke(swapCooldownRemaining);
            }
            else
            {
                EndSwapCooldown();
            }
        }

        private void EndSwapCooldown()
        {
            swapCooldownRemaining = 0f;
            bool wasActive = swapCooldownActive;
            swapCooldownActive = false;
            SetSwapButtonVisualLocked(false);
            if (wasActive)
            {
                OnSwapCooldownEnded?.Invoke();
            }
        }

        private void SetSwapButtonVisualLocked(bool locked)
        {
            if (swapButton == null)
            {
                return;
            }

            swapButton.interactable = !locked;
            Image image = swapButton.targetGraphic as Image;
            if (image != null)
            {
                image.color = locked ? new Color32(0x88, 0x88, 0x88, 0xFF) : swapButtonOriginalColor;
            }
        }

        private void RefreshSwapCooldownLabel()
        {
            if (swapCooldownText == null)
            {
                return;
            }

            swapCooldownText.text = swapCooldownActive
                ? $"Swap cooldown: {FormatCooldown(swapCooldownRemaining)}"
                : "Swap cooldown: Ready";
        }

        private static string FormatCooldown(float seconds)
        {
            int total = Mathf.CeilToInt(Mathf.Max(0f, seconds));
            int minutes = total / 60;
            int remain = total % 60;
            return $"{minutes:00}:{remain:00}";
        }

        private float GetSwapCooldownSeconds(string heroId)
        {
            if (!string.IsNullOrWhiteSpace(heroId) && swapCooldownByHeroId.TryGetValue(heroId.Trim(), out float perHero))
            {
                return perHero;
            }

            return Mathf.Max(0f, defaultSwapCooldownSeconds);
        }

        private void LoadSwapCooldownSettings()
        {
            swapCooldownByHeroId.Clear();
            defaultSwapCooldownSeconds = 0f;

            TextAsset csv = Resources.Load<TextAsset>(heroDataCsvResourcePath);
            if (csv == null || string.IsNullOrWhiteSpace(csv.text))
            {
                return;
            }

            string[] lines = csv.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length < 2)
            {
                return;
            }

            string[] headers = lines[0].Split(',');
            int heroIdIndex = FindHeaderIndex(headers, "hero_id", "heroid", "id");
            int cooldownIndex = FindHeaderIndex(headers, "swap_cooldown_seconds");
            if (cooldownIndex < 0)
            {
                return;
            }

            for (int i = 1; i < lines.Length; i++)
            {
                string raw = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(raw))
                {
                    continue;
                }

                string[] parts = raw.Split(',');
                if (cooldownIndex >= parts.Length)
                {
                    continue;
                }

                if (!float.TryParse(parts[cooldownIndex].Trim(), out float seconds))
                {
                    continue;
                }

                seconds = Mathf.Max(0f, seconds);
                if (defaultSwapCooldownSeconds <= 0f)
                {
                    defaultSwapCooldownSeconds = seconds;
                }

                if (heroIdIndex >= 0 && heroIdIndex < parts.Length)
                {
                    string heroId = parts[heroIdIndex].Trim();
                    if (!string.IsNullOrWhiteSpace(heroId))
                    {
                        swapCooldownByHeroId[heroId] = seconds;
                    }
                }
            }
        }

        private static int FindHeaderIndex(string[] headers, params string[] accepted)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                string normalized = headers[i].Trim().ToLowerInvariant();
                for (int j = 0; j < accepted.Length; j++)
                {
                    if (normalized == accepted[j])
                    {
                        return i;
                    }
                }
            }

            return -1;
        }

        private void CacheSwapButtonColor()
        {
            if (swapButton == null)
            {
                return;
            }

            Image image = swapButton.targetGraphic as Image;
            if (image != null)
            {
                swapButtonOriginalColor = image.color;
            }
        }
    }
}
