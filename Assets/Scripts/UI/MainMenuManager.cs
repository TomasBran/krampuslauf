using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    public void OnStartButtonPressed()
    {
        Services.Instance.GameManager.StartGame();
    }
}
