using UnityEngine;
using Zenject;

public class GameInstaller : MonoInstaller
{
    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private int _poolSize = 10;

    public override void InstallBindings()
    {
        Container.Bind<IEnemyService>().To<EnemyService>().AsSingle()
            .WithArguments(_poolSize, _enemyPrefab);
    }
}