using UnityEngine;

public class CannonTower : MonoBehaviour
{
    public float m_shootInterval = 0.5f;
    public float m_range = 4f;
    public CannonProjectile m_projectilePrefab;
    public Transform m_shootPoint;

    private float _lastShotTime = -0.5f;
    private Vector3 _predictedPos;
    private float _projectileSpeed = 15;
    private Monster _monster;

    private void FixedUpdate()
    {
        if (m_projectilePrefab == null || m_shootPoint == null)
            return;

        if (_monster == null)
            _monster = GetNewTarget();

        if (_monster == null)
            return;
        
        var targetPosition = AimTarget();
            
        if (_lastShotTime + m_shootInterval > Time.time)
            return;

        ShootToTarget(targetPosition);

        _lastShotTime = Time.time;
    }

    private Vector3 AimTarget()
    {
        var predictedPosition = GetPredictedPosition(_monster);
        gameObject.transform.LookAt(predictedPosition);
        return predictedPosition;
    }

    private void ShootToTarget(Vector3 predictedPosition)
    {
        var cannon = Instantiate(m_projectilePrefab, m_shootPoint.position, m_shootPoint.rotation);
        cannon.SetTargetPosition(predictedPosition);
        cannon.SetSpeed(_projectileSpeed);
    }
    
    private Monster GetNewTarget()
    {
        var targets = FindObjectsOfType<Monster>();
        foreach (var target in targets)
        {
            if (Vector3.Distance(transform.position, target.transform.position) > m_range)
                continue;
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