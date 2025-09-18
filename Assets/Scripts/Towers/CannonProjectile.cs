using UnityEngine;

public class CannonProjectile : MonoBehaviour
{
    private float _speed;
    private int _damage = 7;
    private Vector3 _targetPosition;

    public void SetTargetPosition(Vector3 position)
    {
        _targetPosition = position;
    }

    private void FixedUpdate()
    {
        transform.position = Vector3.MoveTowards(transform.position, _targetPosition, _speed * Time.fixedDeltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        var monster = other.gameObject.GetComponent<Monster>();
        if (monster == null)
            return;

        monster.m_hp -= _damage;
        if (monster.m_hp <= 0)
        {
            Destroy(monster.gameObject);
        }

        Destroy(gameObject);
    }

    public void SetSpeed(float projectileSpeed)
    {
        _speed = projectileSpeed;
    }
}