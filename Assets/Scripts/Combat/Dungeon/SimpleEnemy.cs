using System;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    public class SimpleEnemy : MonoBehaviour, IHittable
    {
        [SerializeField] private float hp = 30f;
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private Transform target;
        public event Action<SimpleEnemy> OnDefeated;

        private void Update()
        {
            if (target == null)
            {
                return;
            }

            Vector3 next = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
            transform.position = next;
        }

        public void TakeDamage(float amount)
        {
            hp -= amount;
            if (hp <= 0f)
            {
                OnDefeated?.Invoke(this);
                Destroy(gameObject);
            }
        }
    }
}
