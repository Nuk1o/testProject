public interface IEnemyService
{
    Monster[] Enemies { get; }
    Monster GetFreeEnemy();
    void ReturnToPool(Monster enemy);
}