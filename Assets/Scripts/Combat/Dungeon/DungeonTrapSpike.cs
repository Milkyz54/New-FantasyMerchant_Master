using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// The orange spikes on the floor. They were drawn and never hurt anyone. Owner decision 2026-12-19:
    /// deeper is sharper (<see cref="FloorData.TrapDamage"/>), once when stepped on and again every two
    /// seconds for a hero who stays on them.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class DungeonTrapSpike : MonoBehaviour
    {
        public const float SecondsBetweenHits = 2f;

        private int damage;
        private float nextHitAt;

        public void SetDamage(int amount)
        {
            damage = Mathf.Max(0, amount);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryHurt(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            TryHurt(other);
        }

        private void TryHurt(Collider2D other)
        {
            if (damage <= 0 || Time.time < nextHitAt || other == null)
            {
                return;
            }

            PlayerStats hero = other.GetComponentInParent<PlayerStats>();
            if (hero == null)
            {
                return;
            }

            nextHitAt = Time.time + SecondsBetweenHits;
            Sounds.SoundHost.NoiseAt("trap", transform.position);
            hero.TakeDamage(damage, isAttack: false);
        }
    }
}
