using System;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    public class SimpleEnemy : MonoBehaviour, IHittable
    {
        [SerializeField] private float baseHp = 30f;
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private Transform target;
        [SerializeField] private HPBarUI hpBarUi;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color hitFlashColor = Color.white;
        [SerializeField, Min(0.01f)] private float hitFlashDurationSeconds = 0.1f;
        public event Action<SimpleEnemy> OnDefeated;
        private float hp;
        private float maxHp;
        private Color originalColor = Color.white;
        private Coroutine flashRoutine;

        private void Awake()
        {
            maxHp = Mathf.Max(1f, baseHp);
            hp = maxHp;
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
                hpBarUi.SetHp(hp, maxHp);
            }
        }

        private void Start()
        {
            hpBarUi?.Initialize(maxHp);
            hpBarUi?.SetHp(hp, maxHp);
        }

        public void ApplyHpMultiplier(float multiplier)
        {
            float clamped = Mathf.Max(0.05f, multiplier);
            maxHp = Mathf.Max(1f, baseHp * clamped);
            hp = maxHp;
            hpBarUi?.SetHp(hp, maxHp);
        }

        private void Update()
        {
            if (target == null)
            {
                return;
            }

            Vector3 next = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
            transform.position = next;
        }

        public void TakeHit(float damage)
        {
            if (damage <= 0f)
            {
                return;
            }

            hp -= damage;
            hpBarUi?.SetHp(hp, maxHp);
            if (flashRoutine != null)
            {
                StopCoroutine(flashRoutine);
            }

            flashRoutine = StartCoroutine(HitFlash());
            if (hp <= 0f)
            {
                hpBarUi?.HandleDefeated();
                OnDefeated?.Invoke(this);
                Destroy(gameObject);
            }
        }

        public void TakeDamage(float amount)
        {
            TakeHit(amount);
        }

        private System.Collections.IEnumerator HitFlash()
        {
            if (spriteRenderer == null || !isActiveAndEnabled)
            {
                yield break;
            }

            spriteRenderer.color = hitFlashColor;
            yield return new WaitForSeconds(hitFlashDurationSeconds);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = originalColor;
            }

            flashRoutine = null;
        }
    }
}
