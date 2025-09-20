using UnityEngine;

public class SimpleTower : MonoBehaviour
{
    [SerializeField] private GuidedProjectile _projectilePrefab;
    [SerializeField] private float _shootInterval = 0.5f;
    [SerializeField] private float _range = 4f;

    private float _lastShotTime = -0.5f;

    void FixedUpdate()
    {
        if (_projectilePrefab == null)
            return;

        foreach (var monster in FindObjectsOfType<Monster>())
        {
            if (Vector3.Distance(transform.position, monster.transform.position) > _range)
                continue;

            if (_lastShotTime + _shootInterval > Time.time)
                continue;

            var projectile =
                Instantiate(_projectilePrefab, transform.position + Vector3.up * 1.5f, Quaternion.identity);
            projectile.SetTarget(monster.transform.position);
            projectile.SetSpeed(0.15f);

            _lastShotTime = Time.fixedTime;
        }
    }
}