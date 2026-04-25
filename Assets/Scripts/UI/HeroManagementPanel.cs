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
        [SerializeField] private string defaultHeroId = "HERO_FALLBACK";
        [SerializeField] private string defaultHeartId = "HEART_T1";

        private void Update()
        {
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
            bool ok = roster != null && roster.AssignHeroToCityDefense(heroId, assigned);
            SetStatus(ok ? $"City defense {(assigned ? "assigned" : "removed")}: {heroId}" : $"Failed city assignment: {heroId}");
        }

        public void ExchangeHeartForGrade(string heroId, string heartId)
        {
            bool ok = exchange != null && exchange.ExchangeBossHeartForGrade(heroId, heartId);
            SetStatus(ok ? $"Grade upgraded for {heroId}" : $"Failed grade exchange for {heroId}");
        }

        public void RerollGrade(string heroId, string heartId)
        {
            bool ok = exchange != null && exchange.RerollHeroGradeWithHeart(heroId, heartId);
            SetStatus(ok ? $"Grade rerolled for {heroId}" : $"Failed grade reroll for {heroId}");
        }

        public void ApplySpecialization(string heroId, string heartId, HeroSpecialization specialization)
        {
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
            ApplyBerserkerPath(defaultHeroId, defaultHeartId);
        }

        public void ApplyGuardianPathDefault()
        {
            ApplyGuardianPath(defaultHeroId, defaultHeartId);
        }

        public void ApplyTraderPathDefault()
        {
            ApplyTraderPath(defaultHeroId, defaultHeartId);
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
