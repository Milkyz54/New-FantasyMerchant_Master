using FantasyMerchant.Player;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    public class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private float attackDamage = 10f;
        [SerializeField] private float attackRange = 0.8f;
        [SerializeField] private float attackCooldown = 0.4f;
        [SerializeField] private LayerMask enemyLayer;
        [SerializeField] private PlayerController controller;
        [SerializeField] private HeroRosterSystem heroRoster;

        private float cooldownTimer;

        private void Update()
        {
            cooldownTimer -= Time.deltaTime;
            if (Input.GetKeyDown(KeyCode.Z) || Input.GetMouseButtonDown(0))
            {
                TryAttack();
            }
        }

        private void TryAttack()
        {
            if (cooldownTimer > 0f || controller == null)
            {
                return;
            }

            cooldownTimer = attackCooldown;
            Vector2 origin = (Vector2)transform.position + controller.FacingDir * 0.5f;
            Collider2D[] hits = Physics2D.OverlapCircleAll(origin, attackRange, enemyLayer);
            float heroMultiplier = heroRoster != null ? heroRoster.GetActiveHeroCombatMultiplier() : 1f;
            float finalDamage = attackDamage * heroMultiplier;
            foreach (Collider2D hit in hits)
            {
                if (hit.TryGetComponent(out IHittable target))
                {
                    target.TakeDamage(finalDamage);
                }
            }
        }
    }
}
