using System;
using UnityEngine;
using UnityEngine.Audio;

public class StateMusic : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private GameManager _gameManager;
    
    [Header("Clips")]
    [SerializeField] private AudioClip _menuMusic;
    [SerializeField] private AudioClip _gameMusic;


    [Header("SnapShots")]
    [SerializeField] private AudioMixerSnapshot _normal;
    [SerializeField] private AudioMixerSnapshot _pause;
    [SerializeField] private AudioMixerSnapshot _gameOver;
    [SerializeField] private float _transitionTime = 0.5f;

    private void OnEnable()
    {
        _gameManager.StateChanged += OnStateChanged;
    }

    private void OnDisable()
    {
        _gameManager.StateChanged -= OnStateChanged;
    }

    private void OnStateChanged(GameState state)
    {
        switch (state)
        {
            case GameState.MainMenu:
            _normal.TransitionTo(_transitionTime);
            Services.Instance.Audio.PlayMusic(_menuMusic);
            break;

            case GameState.GameOver:
            _gameOver.TransitionTo(_transitionTime);
            Services.Instance.Audio.PlayMusic(_gameMusic);
            break;

            case GameState.Paused:
            _pause.TransitionTo(_transitionTime);
            Services.Instance.Audio.PlayMusic(_gameMusic);
            break;

            case GameState.Playing:
            _normal.TransitionTo(_transitionTime);
            Services.Instance.Audio.PlayMusic(_gameMusic);
            break;
        }
    }
}
