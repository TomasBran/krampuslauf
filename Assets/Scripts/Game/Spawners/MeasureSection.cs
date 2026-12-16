using UnityEngine;

public class MeasureSection : MonoBehaviour
{
    private void OnDrawGizmosSelected()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
            return;

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer renderer in renderers)
            bounds.Encapsulate(renderer.bounds);

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(bounds.center, bounds.size);

        Debug.Log($"Section dimensions: {bounds.size}");
    }
}
