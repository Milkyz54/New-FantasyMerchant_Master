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

        public void SetDungeonHero(string heroId)
        {
            bool ok = roster != null && roster.SetActiveDungeonHero(heroId);
            SetStatus(ok ? $"Dungeon hero set: {heroId}" : $"Failed to set dungeon hero: {heroId}");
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
