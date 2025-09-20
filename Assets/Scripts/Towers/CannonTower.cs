using Towers;
using UnityEngine;

public class CannonTower : MonoBehaviour
{
    [SerializeField] private CannonProjectile _projectilePrefab;
    [SerializeField] private float _projectileSpeed;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _range = 4f;
    [SerializeField] private float _shootInterval = 0.5f;
    [SerializeField] private ETowerState _towerState;
    [SerializeField] private Transform _shootPoint;

    private float _lastShotTime = -0.5f;
    private Vector3 _predictedPos;
    private Monster _monster;

    private void FixedUpdate()
    {
        if (_projectilePrefab == null || _shootPoint == null)
            return;

        if (_monster == null)
            _monster = GetNewTarget();

        if (_monster == null)
            return;

        var targetPosition = AimTarget();

        if (_lastShotTime + _shootInterval > Time.time)
            return;

        ShootToTarget(targetPosition);

        _lastShotTime = Time.time;
    }

    private Vector3 AimTarget()
    {
        var predictedPosition = GetPredictedPosition(_monster);
        var direction = predictedPosition - transform.position;
        var targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            _rotationSpeed * Time.fixedDeltaTime
        );

        return predictedPosition;
    }

    private void ShootToTarget(Vector3 predictedPosition)
    {
        var cannon = Instantiate(_projectilePrefab, _shootPoint.position, _shootPoint.rotation);
        cannon.SetTarget(predictedPosition);
        cannon.SetSpeed(_projectileSpeed);
        cannon.SetState(_towerState);
    }

    private Monster GetNewTarget()
    {
        var targets = FindObjectsOfType<Monster>();
        Debug.Log($"Aboba {targets.Length}");
        foreach (var target in targets)
        {
            if (Vector3.Distance(transform.position, target.transform.position) > _range)
                continue;
            Debug.Log($"Получил моба {target.name}");
            return target;
        }

        return null;
    }

    private Vector3 GetPredictedPosition(Monster target)
    {
        var toTarget = _predictedPos - transform.position;
        var timeToReach = toTarget.magnitude / _projectileSpeed;
        _predictedPos = target.transform.position + target.Velocity * timeToReach;
        return _predictedPos;
    }
}