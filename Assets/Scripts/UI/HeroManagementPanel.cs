using FantasyMerchant.Hero;
using TMPro;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public class HeroManagementPanel : MonoBehaviour
    {
        [SerializeField] private HeroRosterSystem roster;
        [SerializeField] private HeroGradeExchangeSystem exchange;
        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private TextMeshProUGUI swapCooldownText;
        [SerializeField] private TMP_InputField heroIdInput;
        [SerializeField] private TMP_InputField heartIdInput;
        [SerializeField] private string defaultHeroId = "HERO_FALLBACK";
        [SerializeField] private string defaultHeartId = "HEART_T1";

        private void Awake()
        {
            ResolveReferences();
        }

        private void Update()
        {
            ResolveReferences();
            if (swapCooldownText == null || roster == null)
            {
                return;
            }

            float cooldown = roster.GetRemainingSwitchCooldownSeconds();
            swapCooldownText.text = cooldown > 0f
                ? $"Swap cooldown: {Mathf.CeilToInt(cooldown)}s"
                : "Swap cooldown: Ready";
        }

        public void SetDungeonHero(string heroId)
        {
            ResolveReferences();
            heroId = ResolveHeroId(heroId);
            bool ok = roster != null && roster.SetActiveDungeonHero(heroId);
            if (ok)
            {
                SetStatus($"Dungeon hero set: {heroId}");
                return;
            }

            float cooldown = roster != null ? roster.GetRemainingSwitchCooldownSeconds() : 0f;
            if (cooldown > 0f)
            {
                SetStatus($"Swap cooldown active: {Mathf.CeilToInt(cooldown)}s remaining");
            }
            else
            {
                SetStatus($"Failed to set dungeon hero: {heroId}");
            }
        }

        public void SetCityDefense(string heroId, bool assigned)
        {
            ResolveReferences();
            heroId = ResolveHeroId(heroId);
            bool ok = roster != null && roster.AssignHeroToCityDefense(heroId, assigned);
            SetStatus(ok ? $"City defense {(assigned ? "assigned" : "removed")}: {heroId}" : $"Failed city assignment: {heroId}");
        }

        public void ExchangeHeartForGrade(string heroId, string heartId)
        {
            ResolveReferences();
            heroId = ResolveHeroId(heroId);
            heartId = ResolveHeartId(heartId);
            bool ok = exchange != null && exchange.ExchangeBossHeartForGrade(heroId, heartId);
            SetStatus(ok ? $"Grade upgraded for {heroId}" : $"Failed grade exchange for {heroId}");
        }

        public void RerollGrade(string heroId, string heartId)
        {
            ResolveReferences();
            heroId = ResolveHeroId(heroId);
            heartId = ResolveHeartId(heartId);
            bool ok = exchange != null && exchange.RerollHeroGradeWithHeart(heroId, heartId);
            SetStatus(ok ? $"Grade rerolled for {heroId}" : $"Failed grade reroll for {heroId}");
        }

        public void ApplySpecialization(string heroId, string heartId, HeroSpecialization specialization)
        {
            ResolveReferences();
            heroId = ResolveHeroId(heroId);
            heartId = ResolveHeartId(heartId);
            bool ok = exchange != null && exchange.ApplyHeartSpecialization(heroId, heartId, specialization);
            SetStatus(ok
                ? $"Specialization set: {heroId} -> {specialization}"
                : $"Failed specialization upgrade for {heroId}");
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

        private void ResolveReferences()
        {
            roster ??= FindAnyObjectByType<HeroRosterSystem>();
            exchange ??= FindAnyObjectByType<HeroGradeExchangeSystem>();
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

        private void SetStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
            }

            Debug.Log($"[HeroManagementPanel] {message}");
        }
    }
}
