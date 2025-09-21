using Towers;
using UnityEngine;
using Zenject;

public class CannonTower : MonoBehaviour
{
    [Inject] private IEnemyService _enemyService;

    [SerializeField] private CannonProjectile _projectilePrefab;
    [SerializeField] private float _projectileSpeed;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _range = 4f;
    [SerializeField] private float _shootInterval = 0.5f;
    [SerializeField] private ETowerState _towerState;
    [SerializeField] private Transform _shootPoint;

    private float _lastShotTime = -0.5f;
    private Monster _currentTarget;
    
    private void FixedUpdate()
    {
        if (_projectilePrefab == null || _shootPoint == null)
            return;

        if (_currentTarget == null)
        {
            _currentTarget = GetNewTarget();
            return;
        }

        if (!_currentTarget.gameObject.activeSelf || _currentTarget.Health <= 0)
        {
            _currentTarget = null;
            return;
        }

        var predictedPosition = GetPredictedPosition(_currentTarget);
        
        if (Vector3.Distance(transform.position, predictedPosition) > _range)
        {
            _currentTarget = null;
            return;
        }

        AimTarget(predictedPosition);

        if (_lastShotTime + _shootInterval > Time.time)
            return;

        ShootToTarget(predictedPosition);
        _lastShotTime = Time.time;
    }

    private Monster GetNewTarget()
    {
        Monster monster = null;
        var closestDistance = float.MaxValue;
        
        foreach (var target in _enemyService.Enemies)
        {
            if (!target.gameObject.activeSelf)
                continue;
                
            var distance = Vector3.Distance(transform.position, target.transform.position);
            
            if (distance > _range)
                continue;

            if (!(distance < closestDistance))
                continue;
            
            monster = target;
            closestDistance = distance;
        }
        
        return monster;
    }

    private void AimTarget(Vector3 targetPosition)
    {
        var direction = targetPosition - transform.position;
        if (direction.sqrMagnitude < 0.001f)
        {
            return;
        }
        direction = direction.normalized;
        var targetRotation = Quaternion.LookRotation(direction);
        
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            _rotationSpeed * 1.5f * Time.fixedDeltaTime
        );
    }

    private void ShootToTarget(Vector3 predictedPosition)
    {
        var projectile = Instantiate(_projectilePrefab, _shootPoint.position, _shootPoint.rotation);
        projectile.SetTarget(predictedPosition);
        projectile.SetSpeed(_projectileSpeed);
        projectile.SetState(_towerState);
    }

    private Vector3 GetPredictedPosition(Monster target)
    {
        var targetPosition = target.transform.position;
        
        var directionToTarget = targetPosition - transform.position;
        var distanceToTarget = directionToTarget.magnitude;
        
        if (distanceToTarget < 0.001f)
            return targetPosition;
        
        var projectileSpeed = _projectileSpeed;
        var targetVelocity = target.Velocity;
        
        // a*t² + b*t + c = 0
        var a = Vector3.Dot(targetVelocity, targetVelocity) - (projectileSpeed * projectileSpeed);
        var b = 2 * Vector3.Dot(directionToTarget, targetVelocity);
        var c = distanceToTarget * distanceToTarget;
        
        if (Mathf.Abs(a) < 0.0001f)
        {
            if (Mathf.Abs(b) < 0.0001f)
                return targetPosition;
            
            //b*t + c = 0 → t = -c / b
            var timeA = -c / b;
            return (timeA >= 0) ? targetPosition + targetVelocity * timeA : targetPosition;
        }
        
        var discriminant = b * b - 4 * a * c;
        if (discriminant < 0)
            return targetPosition;
        
        var sqrtDiscriminant = Mathf.Sqrt(discriminant);
        
        var time1 = (-b + sqrtDiscriminant) / (2 * a);
        var time2 = (-b - sqrtDiscriminant) / (2 * a);
        
        float timeB = -1;
        
        switch (time1)
        {
            case >= 0 when time2 >= 0:
                timeB = Mathf.Min(time1, time2);
                break;
            case >= 0:
                timeB = time1;
                break;
            default:
            {
                if (time2 >= 0)
                    timeB = time2;
                break;
            }
        }
        
        return (timeB >= 0) ? targetPosition + targetVelocity * timeB : targetPosition;
    }
}