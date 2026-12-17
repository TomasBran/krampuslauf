using UnityEngine;

public class MainSceneCamera : MonoBehaviour
{
    [SerializeField]
    private SceneManager _sceneManager;

    [SerializeField]
    private Camera _camera;

    private void OnEnable()
    {
        _sceneManager.SceneChanged += HandleSceneChanged;
        HandleSceneChanged(Scene.MainMenu);
    }

    private void OnDisable()
    {
        _sceneManager.SceneChanged -= HandleSceneChanged;
    }

    private void HandleSceneChanged(Scene scene)
    {
        _camera.enabled = scene == Scene.MainMenu;
    }
}
