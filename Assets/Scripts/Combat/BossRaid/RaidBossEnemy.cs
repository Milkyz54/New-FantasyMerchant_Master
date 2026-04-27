using System;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.City;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Combat.BossRaid
{
    public class RaidBossEnemy : MonoBehaviour, IHittable
    {
        [SerializeField] private float maxHp = 200f;
        [SerializeField] private float moveSpeed = 1.75f;
        [SerializeField] private float cityReachDistance = 0.25f;
        [SerializeField] private CityBuilding[] targetBuildings;
        [SerializeField] private HPBarUI hpBarUi;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color hitFlashColor = Color.white;
        [SerializeField, Min(0.01f)] private float hitFlashDurationSeconds = 0.1f;

        public event Action OnDefeated;
        public event Action<GameObject> OnCityReached;
        private float currentHp;
        private Color originalColor = Color.white;
        private Coroutine flashRoutine;

        private void Awake()
        {
            currentHp = Mathf.Max(1f, maxHp);
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (spriteRenderer != null)
            {
                originalColor = spriteRenderer.color;
            }

            if (hpBarUi == null)
            {
                hpBarUi = GetComponentInChildren<HPBarUI>();
            }

            if (hpBarUi == null)
            {
                GameObject hpBarObject = new GameObject("HPBarUI");
                hpBarObject.transform.SetParent(transform, false);
                hpBarUi = hpBarObject.AddComponent<HPBarUI>();
            }

            if (hpBarUi != null)
            {
                hpBarUi.Bind(transform);
                hpBarUi.Initialize(maxHp);
                hpBarUi.SetHp(currentHp, maxHp);
            }
        }

        private void Update()
        {
            CityBuilding target = ResolveNearestTarget();
            if (target == null)
            {
                return;
            }

            Vector3 next = Vector3.MoveTowards(transform.position, target.transform.position, moveSpeed * Time.deltaTime);
            transform.position = next;
            if (Vector3.Distance(transform.position, target.transform.position) <= cityReachDistance)
            {
                ReachBuilding(target.gameObject);
            }
        }

        public void ReachBuilding(GameObject building)
        {
            OnCityReached?.Invoke(building);
        }

        public void TakeHit(float damage)
        {
            if (damage <= 0f)
            {
                return;
            }

            currentHp -= damage;
            hpBarUi?.SetHp(currentHp, maxHp);
            TriggerHitFlash();
            if (currentHp <= 0f)
            {
                Defeat();
            }
        }

        public void TakeDamage(float amount)
        {
            TakeHit(amount);
        }

        public void Defeat()
        {
            hpBarUi?.HandleDefeated();
            OnDefeated?.Invoke();
            Destroy(gameObject);
        }

        private void TriggerHitFlash()
        {
            if (spriteRenderer == null || !isActiveAndEnabled)
            {
                return;
            }

            if (flashRoutine != null)
            {
                StopCoroutine(flashRoutine);
            }

            flashRoutine = StartCoroutine(HitFlashRoutine());
        }

        private System.Collections.IEnumerator HitFlashRoutine()
        {
            spriteRenderer.color = hitFlashColor;
            yield return new WaitForSeconds(hitFlashDurationSeconds);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = originalColor;
            }

            flashRoutine = null;
        }

        private CityBuilding ResolveNearestTarget()
        {
            CityBuilding best = null;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < targetBuildings.Length; i++)
            {
                CityBuilding candidate = targetBuildings[i];
                if (candidate == null)
                {
                    continue;
                }

                float distance = Vector3.Distance(transform.position, candidate.transform.position);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = candidate;
                }
            }

            return best;
        }
    }
}
