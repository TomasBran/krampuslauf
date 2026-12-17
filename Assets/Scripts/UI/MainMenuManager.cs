using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField]
    private VerticalLayoutGroup _buttons;

    [SerializeField]
    private VerticalLayoutGroup _settings;

    void Awake()
    {
        OnSettingsHide();
    }

    public void OnStartButtonPressed()
    {
        Services.Instance.GameManager.StartGame();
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
}
