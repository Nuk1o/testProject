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
            
            monster.TakeDamage(_damage);
            if (monster.Health <= 0)
            {
                monster.Dead();
            }

            Destroy(gameObject);
        }

        public abstract void SetSpeed(float projectileSpeed);
        public abstract void SetState(ETowerState towerState);
        public abstract void SetTarget(Monster target);
        public abstract void SetTarget(Vector3 target);
    }
}