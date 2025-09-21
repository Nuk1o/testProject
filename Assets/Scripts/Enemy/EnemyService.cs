using System;
using UnityEngine;
using Zenject;

public class EnemyService : IEnemyService
{
    [Inject] private IInstantiator _instantiation;
    
    private Monster[] _enemyPool;

    [Inject]
    public void Initialize(int poolSize, GameObject enemyPrefab)
    {
        if (enemyPrefab == null)
        {
            _enemyPool = Array.Empty<Monster>();
            return;
        }

        if (enemyPrefab.GetComponent<Monster>() == null)
        {
            _enemyPool = Array.Empty<Monster>();
            return;
        }

        _enemyPool = new Monster[poolSize];

        for (int i = 0; i < poolSize; i++)
        {
            var go = _instantiation.InstantiatePrefab(enemyPrefab);
            var monster = go.GetComponent<Monster>();
            
            if (monster == null)
            {
                _enemyPool[i] = null;
                continue;
            }

            _enemyPool[i] = monster;
            _enemyPool[i].gameObject.SetActive(false);
        }
    }

    public Monster[] Enemies => Array.FindAll(_enemyPool, e => e != null);

    public Monster GetFreeEnemy() => 
        Array.Find(_enemyPool, e => e != null && !e.gameObject.activeInHierarchy);

    public void ReturnToPool(Monster enemy)
    {
        if (enemy != null)
        {
            enemy.gameObject.SetActive(false);
        }
    }
}