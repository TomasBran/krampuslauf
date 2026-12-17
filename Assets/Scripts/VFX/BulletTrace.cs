using System.Collections;
using DG.Tweening;
using UnityEngine;

public class BulletTrace : MonoBehaviour
{
    [SerializeField] private float _traceDuration = 0.1f;
    [SerializeField] private TrailRenderer _renderer;
    [SerializeField] private float _waitTime = 1;
    private float _updateTimer;
    private bool _isSpawned;

    void Update()
    {
        if(_isSpawned && _updateTimer > 0)
        {
            _updateTimer -= Time.deltaTime;

            if(_updateTimer <= 0)
            {
                Release();
            }   
        }
    }

    public void Initialize(Vector3 target)
    {
        transform.DOMove(target, _traceDuration);
        _renderer.Clear();
        _isSpawned = true;
        _updateTimer = _waitTime;
    }

    private void Release()
    {
        Services.Instance.PrefabPool.Release(gameObject);
    }

}
