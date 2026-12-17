using UnityEngine;

public class GameOverView : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private GameObject _panel;

    [SerializeField]
    private GameManager _gameManager;

    private void Awake()
    {
        _panel.SetActive(false);
    }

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
        bool gameEnded = state == GameState.GameOver;
        _panel.SetActive(gameEnded);
    }
}
