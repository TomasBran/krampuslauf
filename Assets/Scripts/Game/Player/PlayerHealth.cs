using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    public event Action TookDamage;

    [Header("References")]
    [SerializeField]
    private Bloodlust _bloodlust;

    [Header("Settings")]
    [SerializeField]
    private int _maxLives;

    private int _currentHealth;
    private bool _isDead;

    void Awake()
    {
        Revive();
    }

    void Update()
    {
        CheckBloodLust();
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
        else
        {
            Services.Instance.AudioLibrary.PlayDamageSound();
        }
    }

    private void Die()
    {
        _isDead = true;
        Services.Instance.AudioLibrary.PlayDeathSound();
        Services.Instance.GameManager.LoseGame();
    }

    private void CheckBloodLust()
    {
        if (_bloodlust.IsDepleted && !_isDead)
        {
            Die();
        }
    }
}
