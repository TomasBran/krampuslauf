using DG.Tweening;
using UnityEngine;

public class GameOverView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup _panel;
    [SerializeField] private CanvasGroup _blackFade;

    [Header("Animation")]
    [SerializeField] private float _fadeDuration = 0.5f;

    private Sequence _fadeSequence;

    private void Awake()
    {
        SetPanelInteractable(false);

        if (_panel != null)
            _panel.alpha = 0f;

        if (_blackFade != null)
        {
            _blackFade.alpha = 0f;
            _blackFade.interactable = false;
            _blackFade.blocksRaycasts = false;
        }
    }

    private void OnEnable()
    {
        if (Services.Instance != null && Services.Instance.GameManager != null)
            Services.Instance.GameManager.StateChanged += OnStateChanged;


        _blackFade.alpha = 1;
        _blackFade.DOFade(0, 1f);
    }

    private void OnDisable()
    {
        if (Services.Instance != null && Services.Instance.GameManager != null)
            Services.Instance.GameManager.StateChanged -= OnStateChanged;

        _fadeSequence?.Kill();
    }

    private void OnStateChanged(GameState state)
    {
        _fadeSequence?.Kill();

        bool gameEnded = state == GameState.GameOver;

        // Bloquea interacción mientras corre cualquier transición
        SetPanelInteractable(false);

        _fadeSequence = DOTween.Sequence().SetUpdate(true);

        if (gameEnded)
        {
            // 1. Fade negro al máximo -> 2. Panel aparece -> 3. Fade negro desaparece
            if (_blackFade != null)
                _fadeSequence.Append(_blackFade.DOFade(1f, _fadeDuration).SetEase(Ease.OutQuad));

            if (_panel != null)
                _fadeSequence.Append(_panel.DOFade(1f, _fadeDuration).SetEase(Ease.OutQuad));

            if (_blackFade != null)
                _fadeSequence.Append(_blackFade.DOFade(0f, _fadeDuration).SetEase(Ease.InQuad));

            _fadeSequence.OnComplete(() =>
            {
                SetPanelInteractable(true);
            });
        }
        else
        {
            // Al salir de GameOver: oculta panel y limpia fade negro
            if (_panel != null)
                _fadeSequence.Append(_panel.DOFade(0f, _fadeDuration).SetEase(Ease.InQuad));

            if (_blackFade != null)
                _fadeSequence.Append(_blackFade.DOFade(0f, _fadeDuration).SetEase(Ease.InQuad));

            _fadeSequence.OnComplete(() =>
            {
                SetPanelInteractable(false);
            });
        }
    }

    private void SetPanelInteractable(bool active)
    {
        if (_panel == null) return;

        _panel.interactable = active;
        _panel.blocksRaycasts = active;
    }

    public void RestartGame()
    {
        Services.Instance.GameManager.RestartGame();
    }

    public void GoToMainMenu()
    {
        Services.Instance.GameManager.GoToMainMenu();
    }
}