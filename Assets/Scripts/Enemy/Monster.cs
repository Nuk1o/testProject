using UnityEngine;
using Zenject;

public class Monster : MonoBehaviour
{
    [Inject] private IEnemyService _enemyService;
    
    private const float ReachDistance = 0.3f;

    [SerializeField] private float _speed = 4f;

    private Vector3 _moveTarget;
    private int _maxHP = 30;

    private Vector3 _translation;
    private Vector3 _velocity;
    private bool _isActiveShield;
    private int _hp;

    public Vector3 Velocity => _velocity;
    public int Health => _hp;
    public bool IsInvulnerable => _isActiveShield;
    
    void Start()
    {
        _hp = _maxHP;
    }

    void Update()
    {
        if (Vector3.Distance(transform.position, _moveTarget) <= ReachDistance)
        {
            gameObject.SetActive(false);
            return;
        }
    }

    public void ResetToDefault()
    {
        _hp = _maxHP;
    }

    private void FixedUpdate()
    {
        var direction = (_moveTarget - transform.position).normalized;
        _velocity = direction * _speed;
        transform.Translate(_velocity * Time.fixedDeltaTime);
    }

    public void TakeDamage(int damage)
    {
        _hp -= damage;
        if (_hp < 0)
        {
            gameObject.SetActive(false);
        }
    }

    public void SetMoveTarget(Vector3 target)
    {
        _moveTarget = target;
    }
    
    public void Dead()
    {
        gameObject.SetActive(false);
    }
    private void OnDisable()
    {
        _enemyService.ReturnToPool(this);
    }
}