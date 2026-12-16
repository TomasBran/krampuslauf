using DG.Tweening;
using UnityEngine;

public class HeartUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup _heartCanvasGroup;
    [SerializeField] private RectTransform _heartRect;
    private Sequence _hitSequence;

    [ContextMenu("Hit")]
    public void Hit()
    {
        _hitSequence = DOTween.Sequence();
        _heartCanvasGroup.DOFade(0, 1);
        _hitSequence.Append(_heartRect.DOPunchPosition(Vector3.one * 0.3f, 0.3f));
        _hitSequence.Append(_heartRect.DOScale(Vector3.zero, 0.7f));
    }

    [ContextMenu("Reset")]
    public void Reset()
    {
        _heartCanvasGroup.alpha = 1;
        _heartRect.DOScale(1, 0);
    }
}
