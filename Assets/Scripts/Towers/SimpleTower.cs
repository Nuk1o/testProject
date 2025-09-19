using UnityEngine;

public class SimpleTower : MonoBehaviour
{
    public float m_shootInterval = 0.5f;
    public float m_range = 4f;
    
    [SerializeField] private GuidedProjectile _projectilePrefab;

    private float _lastShotTime = -0.5f;

    void Update()
    {
        if (_projectilePrefab == null)
            return;

        foreach (var monster in FindObjectsOfType<Monster>())
        {
            if (Vector3.Distance(transform.position, monster.transform.position) > m_range)
                continue;

            if (_lastShotTime + m_shootInterval > Time.time)
                continue;

            var projectile =
                Instantiate(_projectilePrefab, transform.position + Vector3.up * 1.5f, Quaternion.identity);
            projectile.SetTarget(monster.transform.position);
            projectile.SetSpeed(0.15f);

            _lastShotTime = Time.time;
        }
    }
}