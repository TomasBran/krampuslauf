using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("System")]
    [SerializeField]
    private SceneManager _sceneManager;

    [SerializeField]
    private AudioLibrary _audioLibrary;

    [SerializeField]
    private PrefabPool _prefabPool;

    public event Action<GameState> StateChanged;

    private PlayerInputs _input;

    public GameState State { get; private set; }

    private void Awake()
    {
        State = GameState.MainMenu;
        _audioLibrary.PlayMusic();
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
                ResumeGame();
                break;

            case GameState.Playing:
                PauseGame();
                break;

            case GameState.GameOver:
            case GameState.MainMenu:
                break;
        }
    }

    public void PauseGame()
    {
        SetState(GameState.Paused);
        _audioLibrary.StopCrowdNoise();
    }

    public void ResumeGame()
    {
        SetState(GameState.Playing);
        _audioLibrary.PlayCrowdNoise();
    }

    public void LoseGame()
    {
        SetState(GameState.GameOver);
        _audioLibrary.StopCrowdNoise();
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
        _prefabPool.Clear();
        _sceneManager.SetScene(Scene.MainMenu);
        _audioLibrary.StopCrowdNoise();
    }

    public void StartGame()
    {
        SetState(GameState.Playing);
        _sceneManager.SetScene(Scene.Game);
        _audioLibrary.PlayCrowdNoise();
    }

    public void RestartGame()
    {
        SetState(GameState.Playing);
        _sceneManager.RestartScene();
        _audioLibrary.PlayCrowdNoise();
    }

    public void RegisterInput(PlayerInputs input)
    {
        _input = input;
        _input.OnPause += OnPausePressed;
    }

    public void UnregisterInput(PlayerInputs input)
    {
        if (_input != input)
            return;

        _input.OnPause -= OnPausePressed;
        _input = null;
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
