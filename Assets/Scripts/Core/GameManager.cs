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
        //   _input.PausePressed += OnPausePressed;
    }

    private void OnDisable()
    {
        //   _input.PausePressed -= OnPausePressed;
    }

    private void Awake()
    {
        State = GameState.MainMenu;
    }

    public void SetState(GameState state)
    {
        State = state;

        StateChanged?.Invoke(state);

        Time.timeScale = state == GameState.Playing ? 1f : 0f;
    }

    private void OnPausePressed()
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
}
