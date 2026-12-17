using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField]
    private GameObject _buttons;

    [SerializeField]
    private GameObject _settings;
    [SerializeField] private CinematicManager _cinematic;

    void OnEnable()
    {
        _cinematic.OnComplete += StartGame;
    }

    void OnDisable()
    {
        _cinematic.OnComplete -= StartGame;
    }

    void Awake()
    {
        OnSettingsHide();
    }

    public void OnStartButtonPressed()
    {
        _cinematic.PlayCinematic();
    }

    public void OnExitButtonPressed()
    {
        Services.Instance.GameManager.ExitGame();
    }

    public void OnSettingsShow()
    {
        _buttons.gameObject.SetActive(false);
        _settings.gameObject.SetActive(true);
    }

    public void OnSettingsHide()
    {
        _buttons.gameObject.SetActive(true);
        _settings.gameObject.SetActive(false);
    }

    public void StartGame()
    {
        Services.Instance.GameManager.StartGame();
    }
}
