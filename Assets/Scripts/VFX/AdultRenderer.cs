using UnityEngine;

public class AdultRenderer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Sprite[] _sprites;

    private void Awake()
    {
        if (_spriteRenderer == null)
            _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        if (_spriteRenderer == null || _sprites == null || _sprites.Length == 0)
            return;

        int index = Random.Range(0, _sprites.Length);
        _spriteRenderer.sprite = _sprites[index];
    }
}
