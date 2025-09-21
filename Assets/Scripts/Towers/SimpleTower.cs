using UnityEngine;
using Zenject;

public class SimpleTower : MonoBehaviour
{
    [Inject] private IEnemyService _enemyService;
    
    [SerializeField] private GuidedProjectile _projectilePrefab;
    [SerializeField] private float _shootInterval = 0.5f;
    [SerializeField] private float _range = 4f;
    [SerializeField] private float _speed;

    private float _lastShotTime = -0.5f;
    private Monster[] _monsters;

    private void Start()
    {
        _monsters = _enemyService.Enemies;
    }

    void FixedUpdate()
    {
        if (_projectilePrefab == null)
            return;
        
        foreach (var monster in _monsters)
        {
            if (!monster.gameObject.activeSelf)
                continue;
            
            if (Vector3.Distance(transform.position, monster.transform.position) > _range)
                continue;

            if (_lastShotTime + _shootInterval > Time.time)
                continue;

            var projectile =
                Instantiate(_projectilePrefab, transform.position + Vector3.up * 1.5f, Quaternion.identity);
            projectile.SetTarget(monster);
            projectile.SetSpeed(_speed);

            _lastShotTime = Time.fixedTime;
        }
    }
}