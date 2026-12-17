using DG.Tweening;
using UnityEngine;

public class GameOverView : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private CanvasGroup _panel;

    [Header("Animation")]
    [SerializeField]
    private float _fadeDuration = 0.5f;

    private Tween _fadeTween;

    private void Awake()
    {
        _panel.alpha = 0f;
        _panel.interactable = false;
        _panel.blocksRaycasts = false;
    }

    private void OnEnable()
    {
        Services.Instance.GameManager.StateChanged += OnStateChanged;
    }

    private void OnDisable()
    {
        Services.Instance.GameManager.StateChanged -= OnStateChanged;
        _fadeTween?.Kill();
    }

    private void OnStateChanged(GameState state)
    {
        _fadeTween?.Kill();

        bool gameEnded = state == GameState.GameOver;

        _fadeTween = _panel
            .DOFade(gameEnded ? 1f : 0f, _fadeDuration)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                _panel.interactable = gameEnded;
                _panel.blocksRaycasts = gameEnded;
            });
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
