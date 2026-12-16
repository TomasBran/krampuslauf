using System.Collections.Generic;
using UnityEngine;

public class PauseView : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private GameObject _panel;

    [SerializeField]
    private GameManager _gameManager;

    [Header("Main menu settings")]
    [SerializeField]
    private bool _isMainMenu;

    [SerializeField]
    private List<GameObject> _itemsToHide;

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
        bool isPaused = state == GameState.Paused;
        _panel.SetActive(isPaused);

        HideItemsOnMainMenu(state);
    }

    private void HideItemsOnMainMenu(GameState state)
    {
        bool isMainMenu = state == GameState.MainMenu;

        foreach (GameObject obj in _itemsToHide)
        {
            obj.SetActive(!isMainMenu);
        }
    }
}
