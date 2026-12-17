using UnityEngine;

[RequireComponent(typeof(PrefabPool), typeof(SettingsManager), typeof(AudioManager))]
[RequireComponent(typeof(GameManager), typeof(SceneManager))]
public class Services : MonoBehaviour
{
    public static Services Instance { get; private set; }

    public PrefabPool PrefabPool { get; private set; }
    public SettingsManager Settings { get; private set; }
    public AudioManager Audio { get; private set; }
    public GameManager GameManager { get; private set; }
    public SceneManager SceneManager { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Initialize();
        DontDestroyOnLoad(gameObject);
    }

    private void Initialize()
    {
        PrefabPool = GetComponent<PrefabPool>();
        Settings = GetComponent<SettingsManager>();
        Audio = GetComponent<AudioManager>();
        GameManager = GetComponent<GameManager>();
        SceneManager = GetComponent<SceneManager>();
    }
}
