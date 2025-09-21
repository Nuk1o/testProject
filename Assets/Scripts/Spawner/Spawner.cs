using UnityEngine;
using Zenject;

public class Spawner : MonoBehaviour
{
    [Inject] private IEnemyService _enemyService;
    
    [SerializeField] private float _spawnInterval = 3f;
    [SerializeField] private GameObject _moveTarget;

    private float _lastSpawnTime = -1f;

    private void Update()
    {
        if (Time.time < _lastSpawnTime + _spawnInterval) return;
        
        var enemy = _enemyService.GetFreeEnemy();
        if (enemy != null)
        {
            enemy.ResetToDefault();
            enemy.transform.position = transform.position;
            enemy.SetMoveTarget(_moveTarget.transform.position);
            enemy.gameObject.SetActive(true);
        }
        
        _lastSpawnTime = Time.time;
    }
}