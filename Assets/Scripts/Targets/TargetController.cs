using UnityEngine;

public class TargetController : MonoBehaviour, IDamageable
{
    [Header("References")]
    [SerializeField]
    private TargetVisuals _visuals;

    public void TakeDamage()
    {
        Debug.Log("Take Damage");
    }

    public void Toggle() { }
}
