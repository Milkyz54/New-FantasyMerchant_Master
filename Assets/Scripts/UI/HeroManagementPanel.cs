using FantasyMerchant.Hero;
using FantasyMerchant.Core;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public class HeroManagementPanel : MonoBehaviour
    {
        [SerializeField] private HeroRosterSystem roster;
        [SerializeField] private HeroGradeExchangeSystem exchange;
        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private TextMeshProUGUI swapCooldownText;
        [SerializeField] private TextMeshProUGUI heroStatsText;
        [SerializeField] private TMP_InputField heroIdInput;
        [SerializeField] private TMP_InputField heartIdInput;
        [SerializeField] private Button berserkerButton;
        [SerializeField] private Button guardianButton;
        [SerializeField] private Button traderButton;
        [SerializeField] private FatigueSystem fatigueSystem;
        [SerializeField] private string defaultHeroId = "HERO_FALLBACK";
        [SerializeField] private string defaultHeartId = "HEART_T1";
        [SerializeField] private bool enforceInputValidation = true;

        private static readonly Regex HeroIdPattern = new Regex("^HERO_[A-Z0-9_]+$");
        private static readonly Regex HeartIdPattern = new Regex("^HEART_T[1-3]$");

        private void Awake()
        {
            SetPanelUnlocked(GamePhaseManager.Current >= GamePhase.Phase2);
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
            if (swapCooldownText == null || roster == null)
            {
                return;
            }

            int cooldownDays = roster.GetRemainingSwitchCooldownDays();
            swapCooldownText.text = cooldownDays > 0
                ? $"Swap cooldown: {cooldownDays} day(s)"
                : "Swap cooldown: Ready";
            RefreshHeroStats();

            UpdateSpecializationButtonsState();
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

        public void SetCityDefense(string heroId, bool assigned)
        {
            heroId = ResolveHeroId(heroId);
            bool ok = roster != null && roster.AssignHeroToCityDefense(heroId, assigned);
            SetStatus(ok ? $"City defense {(assigned ? "assigned" : "removed")}: {heroId}" : $"Failed city assignment: {heroId}");
        }

        public void ExchangeHeartForGrade(string heroId, string heartId)
        {
            heroId = ResolveHeroId(heroId);
            heartId = ResolveHeartId(heartId);
            HeroGrade before = TryGetHeroGrade(heroId);
            bool ok = exchange != null && exchange.ExchangeBossHeartForGrade(heroId, heartId);
            HeroGrade after = TryGetHeroGrade(heroId);
            SetStatus(ok
                ? $"Grade upgraded: {heroId} {before} -> {after}"
                : $"Failed grade exchange for {heroId}");
        }

        public void RerollGrade(string heroId, string heartId)
        {
            heroId = ResolveHeroId(heroId);
            heartId = ResolveHeartId(heartId);
            HeroGrade before = TryGetHeroGrade(heroId);
            bool ok = exchange != null && exchange.RerollHeroGradeWithHeart(heroId, heartId);
            HeroGrade after = TryGetHeroGrade(heroId);
            SetStatus(ok
                ? $"Grade rerolled: {heroId} {before} -> {after}"
                : $"Failed grade reroll for {heroId}");
        }

        public void ApplySpecialization(string heroId, string heartId, HeroSpecialization specialization)
        {
            heroId = ResolveHeroId(heroId);
            heartId = ResolveHeartId(heartId);
            float combatBefore = roster != null ? roster.GetActiveHeroCombatMultiplier() : 1f;
            float costBefore = roster != null ? roster.GetActiveHeroResourceCostMultiplier() : 1f;
            float marketBefore = roster != null ? roster.GetActiveHeroMarketProfitMultiplier() : 1f;
            bool ok = exchange != null && exchange.ApplyHeartSpecialization(heroId, heartId, specialization);
            if (!ok)
            {
                SetStatus($"Failed specialization upgrade for {heroId}");
                return;
            }

            float combatAfter = roster != null ? roster.GetActiveHeroCombatMultiplier() : 1f;
            float costAfter = roster != null ? roster.GetActiveHeroResourceCostMultiplier() : 1f;
            float marketAfter = roster != null ? roster.GetActiveHeroMarketProfitMultiplier() : 1f;
            SetStatus(
                $"Spec set: {heroId} -> {specialization} | Combat {combatBefore:0.00}->{combatAfter:0.00}, Cost {costBefore:0.00}->{costAfter:0.00}, Profit {marketBefore:0.00}->{marketAfter:0.00}");
        }

        public void ApplySpecializationByName(string heroId, string heartId, string specializationName)
        {
            if (!System.Enum.TryParse(specializationName, true, out HeroSpecialization specialization))
            {
                SetStatus($"Invalid specialization: {specializationName}");
                return;
            }

            ApplySpecialization(heroId, heartId, specialization);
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
                return heroId;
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
                return heartId;
            }

            if (heartIdInput != null && !string.IsNullOrWhiteSpace(heartIdInput.text))
            {
                return heartIdInput.text.Trim();
            }

            return defaultHeartId;
        }

        private void UpdateSpecializationButtonsState()
        {
            bool canExecute = CanExecuteSpecializationAction();
            SetButtonInteractable(berserkerButton, canExecute);
            SetButtonInteractable(guardianButton, canExecute);
            SetButtonInteractable(traderButton, canExecute);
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
    }
}
