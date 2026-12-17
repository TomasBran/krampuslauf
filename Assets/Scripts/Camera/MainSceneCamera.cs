using UnityEngine;

[RequireComponent(typeof(Camera), typeof(AudioListener))]
public class MainSceneCamera : MonoBehaviour
{
    [SerializeField]
    private SceneManager _sceneManager;

    private Camera _camera;
    private AudioListener _audioListener;

    void Awake()
    {
        _camera = GetComponent<Camera>();
        _audioListener = GetComponent<AudioListener>();
    }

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
        bool isMainMenu = scene == Scene.MainMenu;
        _camera.enabled = isMainMenu;
        _audioListener.enabled = isMainMenu;
    }
}
