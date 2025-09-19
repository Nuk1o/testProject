using Towers;
using UnityEngine;

public class CannonProjectile : MonoBehaviour
{
    [SerializeField] private float _flightTime = 1f;
    [SerializeField] private float _gravity = 9.81f;
    
    private float _speed;
    private int _damage = 7;
    private Vector3 _targetPosition;
    private ETowerState _towerState;
    private float _currentVx, _currentVy, _currentVz;
    private bool _isParabolicInitialized = false;

    public void SetTargetPosition(Vector3 position)
    {
        _targetPosition = position;
    }

    private void FixedUpdate()
    {
        switch (_towerState)
        {
            case ETowerState.LineShot:
                transform.position =
                    Vector3.MoveTowards(transform.position, _targetPosition, _speed * Time.fixedDeltaTime);
                break;
            case ETowerState.ParabolicShot:
                if (!_isParabolicInitialized)
                {
                    Vector3 startPos = transform.position;
                    
                    float dx = _targetPosition.x - startPos.x;
                    float dz = _targetPosition.z - startPos.z;
                    float dy = _targetPosition.y - startPos.y;

                    _currentVx = dx / _flightTime;
                    _currentVz = dz / _flightTime;
                    _currentVy = (dy + 0.5f * _gravity * _flightTime * _flightTime) / _flightTime;

                    _isParabolicInitialized = true;
                }

                _currentVy -= _gravity * Time.fixedDeltaTime;
                
                Vector3 pos = transform.position;
                pos.x += _currentVx * Time.fixedDeltaTime;
                pos.y += _currentVy * Time.fixedDeltaTime;
                pos.z += _currentVz * Time.fixedDeltaTime;
                transform.position = pos;
                break;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        var monster = other.gameObject.GetComponent<Monster>();
        if (monster == null)
            return;

        monster.m_hp -= _damage;
        Debug.Log("Попал");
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

    public void SetState(ETowerState towerState)
    {
        _towerState = towerState;
    }
}