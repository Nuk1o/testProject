using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private float _spawnInterval = 3f;
    [SerializeField] private GameObject _moveTarget;
    [SerializeField] private Monster _enemyPrefab;
    [SerializeField] private int _poolSize = 10;

    private float _lastSpawnTime = -1f;
    private readonly List<Monster> _enemyPool = new List<Monster>();

    private void Awake()
    {
        for (int i = 0; i < _poolSize; i++)
        {
            var enemy = Instantiate(_enemyPrefab);
            enemy.gameObject.SetActive(false);
            _enemyPool.Add(enemy);
        }
    }

    private void Update()
    {
        if (Time.time < _lastSpawnTime + _spawnInterval) return;
        
        Monster enemy = GetEnemyFromPool();
        if (enemy != null)
        {
            enemy.ResetToDefault();
            enemy.transform.position = transform.position;
            enemy.m_moveTarget = _moveTarget;
            enemy.gameObject.SetActive(true);
        }
        
        _lastSpawnTime = Time.time;
    }

    private Monster GetEnemyFromPool()
    {
        foreach (Monster enemy in _enemyPool)
        {
            if (!enemy.gameObject.activeInHierarchy)
                return enemy;
        }

        return null;
    }

    public void ReturnToPool(GameObject enemy)
    {
        enemy.SetActive(false);
    }
}