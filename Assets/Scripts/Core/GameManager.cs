using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public event Action<GameState> StateChanged;

    [SerializeField]
    private PlayerInputs _input;

    public GameState State { get; private set; }

    private void OnEnable()
    {
        _input.OnPause += OnPausePressed;
    }

    private void OnDisable()
    {
        _input.OnPause -= OnPausePressed;
    }

    private void Awake()
    {
        State = GameState.Playing;
        UpdateCursor();
    }

    public void SetState(GameState state)
    {
        State = state;

        UpdateCursor();

        StateChanged?.Invoke(state);

        Time.timeScale = state == GameState.Playing ? 1f : 0f;
    }

    public void OnPausePressed()
    {
        switch (State)
        {
            case GameState.Paused:
                SetState(GameState.Playing);
                break;

            case GameState.Playing:
                SetState(GameState.Paused);
                break;

            case GameState.GameOver:
            case GameState.MainMenu:
                break;
        }
    }

    private void UpdateCursor()
    {
        bool isPlaying = State == GameState.Playing;

        Cursor.visible = !isPlaying;
        Cursor.lockState = isPlaying ? CursorLockMode.Locked : CursorLockMode.None;
    }

    public void GoToMainMenu()
    {
        SetState(GameState.MainMenu);
        //Implementar escena de main menu
    }
}
