using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    public class FatigueSystem : MonoBehaviour
    {
        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float recoveryPerSecond = 2f;
        public float CurrentStamina { get; private set; }

        public void Initialize()
        {
            CurrentStamina = Mathf.Max(0f, maxStamina);
        }

        public bool TrySpendStamina(float amount)
        {
            if (amount < 0f || CurrentStamina < amount)
            {
                return false;
            }

            CurrentStamina -= amount;
            return true;
        }

        public void RecoverOverTime(float deltaTime)
        {
            if (deltaTime <= 0f || recoveryPerSecond <= 0f)
            {
                return;
            }

            CurrentStamina = Mathf.Min(Mathf.Max(0f, maxStamina), CurrentStamina + (recoveryPerSecond * deltaTime));
        }

        public void RestorePercent(float percent)
        {
            float clamped = Mathf.Clamp01(percent);
            CurrentStamina = Mathf.Min(Mathf.Max(0f, maxStamina), CurrentStamina + (maxStamina * clamped));
        }

        private void Update()
        {
            // With the hours standing still behind a menu or a scene, resting there would cost nothing.
            if (!MenuPause.GameStandsStill) RecoverOverTime(Time.unscaledDeltaTime);
        }
    }
}
