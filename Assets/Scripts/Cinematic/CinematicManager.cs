using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CinematicManager : MonoBehaviour
{
    public event Action OnComplete;

    [Header("References")]
    [SerializeField] private CanvasGroup _mainGroup;
    [SerializeField] private CanvasGroup _blackFade;
    [SerializeField] private CanvasGroup _panelFade;
    [SerializeField] private Image _cinematicImage;
    [SerializeField] private Sprite[] _cinematicSprites;

    [Header("Animation & Timing")]
    [SerializeField] private float _fadeDuration = 0.5f;
    [SerializeField] private float _slideDuration = 3f;
    [SerializeField] private bool _playOnStart = false;

    private Tween _fadeTween;
    private Coroutine _cinematicRoutine;
    private int _currentIndex;
    private bool _isPlaying;

    private void Awake()
    {
        if (_mainGroup != null)
        {
            _mainGroup.alpha = 0f;
            _mainGroup.interactable = false;
            _mainGroup.blocksRaycasts = false;
        }

        if (_panelFade != null)
            _panelFade.alpha = 0f;

        if (_blackFade != null)
        {
            _blackFade.alpha = 0f;
            _blackFade.interactable = false;
            _blackFade.blocksRaycasts = false;
        }
    }

    private void Start()
    {
        if (_playOnStart)
            PlayCinematic();
    }

    private void OnDisable()
    {
        StopCinematicInternal(killTween: true);
    }

    public void PlayCinematic()
    {
        if (_cinematicSprites == null || _cinematicSprites.Length == 0 || _cinematicImage == null)
            return;

        StopCinematicInternal(killTween: true);

        _isPlaying = true;
        _currentIndex = 0;

        if (_mainGroup != null)
        {
            _mainGroup.alpha = 1f;
            _mainGroup.interactable = true;
            _mainGroup.blocksRaycasts = true;
        }

        _cinematicRoutine = StartCoroutine(PlaySequenceRoutine());
    }

    public void SkipCinematic()
    {
        if (!_isPlaying)
            return;

        StopCinematicInternal(killTween: true);
        OnComplete?.Invoke();
        FinishCinematic();
    }

    private IEnumerator PlaySequenceRoutine()
    {
        while (_currentIndex < _cinematicSprites.Length)
        {
            yield return PlaySlideTransition(_cinematicSprites[_currentIndex]);

            float elapsed = 0f;
            while (elapsed < _slideDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            _currentIndex++;
        }

        // 1. Fundido a negro en la última cinemática
        if (_blackFade != null)
        {
            _fadeTween?.Kill();
            _fadeTween = _blackFade.DOFade(1f, _fadeDuration).SetEase(Ease.OutQuad).SetUpdate(true);
            yield return _fadeTween.WaitForCompletion();
        }

        // 2. Ya en negro, antes de hacer el fadeout: dispara OnComplete
        OnComplete?.Invoke();

        // 3. Fadeout: oculta el panel y desvanece el negro
        if (_panelFade != null)
            _panelFade.alpha = 0f;

        if (_blackFade != null)
        {
            _fadeTween?.Kill();
            _fadeTween = _blackFade.DOFade(0f, _fadeDuration).SetEase(Ease.InQuad).SetUpdate(true);
            yield return _fadeTween.WaitForCompletion();
        }

        FinishCinematic();
    }

    private IEnumerator PlaySlideTransition(Sprite nextSprite)
    {
        // 1. Fundido a negro
        if (_blackFade != null)
        {
            _fadeTween?.Kill();
            _fadeTween = _blackFade.DOFade(1f, _fadeDuration).SetEase(Ease.OutQuad).SetUpdate(true);
            yield return _fadeTween.WaitForCompletion();
        }

        // 2. Cambia el sprite y muestra el panel
        if (_cinematicImage != null)
            _cinematicImage.sprite = nextSprite;

        if (_panelFade != null)
            _panelFade.alpha = 1f;

        // 3. Quita el negro para mostrar la viñeta
        if (_blackFade != null)
        {
            _fadeTween?.Kill();
            _fadeTween = _blackFade.DOFade(0f, _fadeDuration).SetEase(Ease.InQuad).SetUpdate(true);
            yield return _fadeTween.WaitForCompletion();
        }
    }

    private void FinishCinematic()
    {
        _isPlaying = false;

        if (_panelFade != null)
            _panelFade.alpha = 0f;

        if (_blackFade != null)
            _blackFade.alpha = 0f;

        if (_mainGroup != null)
        {
            _mainGroup.alpha = 0f;
            _mainGroup.interactable = false;
            _mainGroup.blocksRaycasts = false;
        }
    }

    private void StopCinematicInternal(bool killTween)
    {
        if (_cinematicRoutine != null)
        {
            StopCoroutine(_cinematicRoutine);
            _cinematicRoutine = null;
        }

        if (killTween)
            _fadeTween?.Kill();
    }
}