using DG.Tweening;
using UnityEngine;

public class CameraFeedback : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth _playerHealth;

    [Header("Hit Feedback")]
    [SerializeField] private float _duration = 0.4f;
    [SerializeField] private float _strength = 0.2f;
    [SerializeField] private int _vibrato = 20;



    void OnEnable()
    {
        _playerHealth.TookDamage += HitEffect;
    }

    void OnDisable()
    {
        _playerHealth.TookDamage -= HitEffect;
    }

    public void HitEffect()
    {
        transform.DOShakePosition(_duration, _strength, _vibrato);
    }
}
