using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Camera _camera;
    private Collider _parentCollider;

    private void Start()
    {
        _camera = Camera.main;
        _parentCollider = GetComponentInParent<Collider>();
    }

    private void LateUpdate()
    {
        if (_camera == null)
            return;

        Vector3 direction = _camera.transform.position - transform.position;
        direction.y = 0f;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        targetRotation *= Quaternion.Euler(0f, 180f, 0f);

        transform.rotation = targetRotation;

        if (_parentCollider != null)
            _parentCollider.transform.rotation = targetRotation;
    }
}
