using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    public event Action TookDamage;

    [Header("Settings")]
    [SerializeField]
    private int _maxLives;

    private int _currentHealth;
    private bool _isDead;

    void Awake()
    {
        Revive();
    }

    public void Revive()
    {
        _currentHealth = _maxLives;
        _isDead = false;
    }

    public void TakeDamage()
    {
        if (_isDead)
            return;

        _currentHealth--;
        TookDamage?.Invoke();

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        _isDead = true;
        Services.Instance.GameManager.LoseGame();
    }
}
