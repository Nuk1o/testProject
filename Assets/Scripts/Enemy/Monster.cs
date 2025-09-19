using UnityEngine;

public class Monster : MonoBehaviour
{
    public GameObject m_moveTarget;
    public float m_speed = 0.1f;
    public int m_maxHP = 30;
    const float m_reachDistance = 0.3f;
    public Vector3 translation;
    private Vector3 _lastPosition;
    private Vector3 _velocity;
    private bool _isActiveShield;

    public Vector3 Velocity => _velocity;

    public bool IsInvulnerable => _isActiveShield;

    public int m_hp;

    void Start()
    {
        m_hp = m_maxHP;
    }

    void Update()
    {
        if (m_moveTarget == null)
            return;

        if (Vector3.Distance(transform.position, m_moveTarget.transform.position) <= m_reachDistance)
        {
            gameObject.SetActive(false);
            return;
        }
    }

    public void ResetToDefault()
    {
        m_hp = m_maxHP;
    }

    private void FixedUpdate()
    {
        translation = m_moveTarget.transform.position - transform.position;
        if (translation.magnitude > m_speed)
        {
            translation = translation.normalized * m_speed;
        }

        transform.Translate(translation);
        var currentPosition = transform.position;
        _velocity = (currentPosition - _lastPosition) / Time.fixedDeltaTime;
        _lastPosition = currentPosition;
    }
}