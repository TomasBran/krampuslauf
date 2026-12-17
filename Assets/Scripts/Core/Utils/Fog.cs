using UnityEngine;

public class Fog : MonoBehaviour
{
    [SerializeField]
    private Transform _player;

    [SerializeField]
    private Vector3 _offset = new Vector3(0f, 0f, 20f);

    [Header("Gizmos")]
    [SerializeField]
    private bool _showGizmos = true;

    [SerializeField]
    private Color _gizmoColor = new Color(0.5f, 0.8f, 1f, 0.85f);

    [SerializeField]
    private float _gizmoSphereRadius = 0.5f;

    void Update()
    {
        FollowPlayer();
    }

    private void FollowPlayer()
    {
        if (_player == null)
            return;

        Vector3 targetPos = _player.position + _offset;

        transform.position = new Vector3(
            transform.position.x,
            targetPos.y,
            targetPos.z
        );
    }

    private void OnDrawGizmos()
    {
        if (!_showGizmos || _player == null)
            return;

        Vector3 targetPos = _player.position + _offset;
        Vector3 effectiveFogPos = new Vector3(
            transform.position.x,
            targetPos.y,
            targetPos.z
        );

        Gizmos.color = _gizmoColor;

        // Línea desde el jugador hasta el punto con offset
        Gizmos.DrawLine(_player.position, targetPos);
        Gizmos.DrawWireSphere(targetPos, _gizmoSphereRadius);

        // Línea desde el punto con offset hasta la posición donde se coloca la niebla (respetando su X)
        Gizmos.DrawLine(targetPos, effectiveFogPos);
        Gizmos.DrawSphere(effectiveFogPos, _gizmoSphereRadius * 0.6f);
    }
}