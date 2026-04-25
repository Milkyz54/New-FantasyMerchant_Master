using UnityEngine;

namespace FantasyMerchant.Hero
{
    public class FatigueSystem : MonoBehaviour
    {
        [SerializeField] private float maxStamina = 100f;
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
    }
}
