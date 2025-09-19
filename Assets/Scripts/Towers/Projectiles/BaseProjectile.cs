using UnityEngine;

namespace Towers.Projectiles
{
    public abstract class BaseProjectile : MonoBehaviour
    {
        private int _damage = 10;
        void OnTriggerEnter(Collider other)
        {
            var monster = other.gameObject.GetComponent<Monster>();
            if (monster == null)
                return;

            monster.m_hp -= _damage;
            Debug.Log($"Попал {monster.m_hp}");
            if (monster.m_hp <= 0)
            {
                monster.gameObject.SetActive(false);
            }

            Destroy(gameObject);
        }

        public abstract void SetSpeed(float projectileSpeed);
        public abstract void SetState(ETowerState towerState);
        public abstract void SetTarget(Vector3 target);
    }
}