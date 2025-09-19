using Towers;
using Towers.Projectiles;
using UnityEngine;

public class CannonProjectile : BaseProjectile
{
    [SerializeField] private float _flightTime = 1f;
    [SerializeField] private float _gravity = 9.81f;
    
    private float _speed;
    private Vector3 _targetPosition;
    private ETowerState _towerState;
    private float _currentVx, _currentVy, _currentVz;
    private bool _isParabolicInitialized = false;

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
    
    public override void SetSpeed(float projectileSpeed)
    {
        _speed = projectileSpeed;
    }

    public override void SetState(ETowerState towerState)
    {
        _towerState = towerState;
    }

    public override void SetTarget(Vector3 target)
    {
        _targetPosition = target;
    }
}