using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManager : MonoBehaviour
{
    public event Action<Scene> SceneChanged;

    public Scene CurrentScene { get; private set; }

    private bool _isChangingScene;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        CurrentScene = Scene.MainMenu;
    }

    private void Start()
    {
        StartCoroutine(LoadInitialScene());
    }

    private IEnumerator LoadInitialScene()
    {
        yield return LoadSubScene(CurrentScene);
    }

    public void SetScene(Scene scene)
    {
        if (_isChangingScene || CurrentScene == scene)
            return;

        StartCoroutine(SetSceneRoutine(scene));
    }

    public void RestartScene()
    {
        if (_isChangingScene)
            return;

        Services.Instance.PrefabPool.Clear();
        StartCoroutine(SetSceneRoutine(CurrentScene));
    }

    private IEnumerator SetSceneRoutine(Scene scene)
    {
        _isChangingScene = true;

        yield return UnloadSubScene(CurrentScene);

        CurrentScene = scene;

        yield return LoadSubScene(scene);

        SceneChanged?.Invoke(scene);

        _isChangingScene = false;
    }

    private IEnumerator LoadSubScene(Scene scene)
    {
        var operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(
            scene.ToString(),
            LoadSceneMode.Additive
        );

        yield return operation;
    }

    private IEnumerator UnloadSubScene(Scene scene)
    {
        var loadedScene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(scene.ToString());

        if (!loadedScene.isLoaded)
            yield break;

        var operation = UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(loadedScene);

        yield return operation;
    }
}
