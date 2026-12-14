using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public event Action OnHit;

    [Header("Settings")]
    [SerializeField] private int _maxLives;

    private int _currentHealth;
    private bool _isDead;

    void Awake()
    {
        Revive();
    }

    private void Revive()
    {
        _currentHealth = _maxLives;
        _isDead = false;
    }

    public void Hit()
    {
        if(_isDead) return;

        _currentHealth--;
        OnHit?.Invoke();

        if(_currentHealth <= 0)
        {
            _isDead = true;
        }
    }
}
