using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("System")]
    [SerializeField]
    private SceneManager _sceneManager;

    public event Action<GameState> StateChanged;

    private PlayerInputs _input;

    public GameState State { get; private set; }

    private void OnEnable()
    {
        if (!_input)
            return;

        _input.OnPause += OnPausePressed;
    }

    private void OnDisable()
    {
        if (!_input)
            return;

        _input.OnPause -= OnPausePressed;
    }

    private void Awake()
    {
        State = GameState.MainMenu;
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
        Debug.Log("PAUSE PRESSED");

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

    public void LoseGame()
    {
        SetState(GameState.GameOver);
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
        _sceneManager.SetScene(Scene.MainMenu);
    }

    public void StartGame()
    {
        SetState(GameState.Playing);
        _sceneManager.SetScene(Scene.Game);
    }

    public void RestartGame()
    {
        SetState(GameState.Playing);
        _sceneManager.RestartScene();
    }

    public void RegisterInput(PlayerInputs input)
    {
        _input = input;
    }

    public void UnregisterInput(PlayerInputs input)
    {
        if (_input == input)
            _input = null;
    }
}
