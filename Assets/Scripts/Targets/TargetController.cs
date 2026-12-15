using DG.Tweening;
using UnityEngine;

public class TargetController : MonoBehaviour, IDamageable
{
    [Header("References")]
    [SerializeField]
    private TargetVisuals _visuals;
    private PrefabPool _pool;

    public void TakeDamage()
    {
        Debug.Log("Take Damage");
    }

    public void Toggle() 
    {
        
    }
}
