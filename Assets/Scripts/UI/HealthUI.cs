using UnityEngine;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private HeartUI[] _hearts;
    [SerializeField] private PlayerHealth _health;
    private int _currentHealth;

    void Awake()
    {
        ResetHealth();
    }

    void OnEnable()
    {
        _health.TookDamage += Hit;
    }

    void OnDisable()
    {
        _health.TookDamage -= Hit;
    }

    public void Hit()
    {
        _currentHealth--;

        _hearts[_currentHealth].Hit();
    }

    public void ResetHealth()
    {
        _currentHealth = _hearts.Length;

        foreach (HeartUI heart in _hearts)
        {
            heart.Reset();
        }
    }
}
