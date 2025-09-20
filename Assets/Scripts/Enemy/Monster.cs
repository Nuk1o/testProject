using UnityEngine;

public class Monster : MonoBehaviour
{
    private const float ReachDistance = 0.3f;
    
    private Vector3 _moveTarget;
    private float _speed = 0.1f;
    private int _maxHP = 30;

    private Vector3 _translation;
    private Vector3 _lastPosition;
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
        _translation = _moveTarget - transform.position;
        if (_translation.magnitude > _speed)
        {
            _translation = _translation.normalized * _speed;
        }

        transform.Translate(_translation);
        var currentPosition = transform.position;
        _velocity = (currentPosition - _lastPosition) / Time.fixedDeltaTime;
        _lastPosition = currentPosition;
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
}