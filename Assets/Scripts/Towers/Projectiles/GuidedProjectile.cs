using Towers;
using Towers.Projectiles;
using UnityEngine;

public class GuidedProjectile : BaseProjectile
{
    private float _speed;
    private Vector3 _target;

    void Update()
    {
        var translation = _target - transform.position;
        if (translation.magnitude > _speed)
        {
            translation = translation.normalized * _speed;
        }

        transform.Translate(translation);
    }

    public override void SetSpeed(float projectileSpeed)
    {
        _speed = projectileSpeed;
    }

    public override void SetTarget(Vector3 target)
    {
        _target = target;
    }

    public override void SetState(ETowerState towerState)
    {
        
    }
}