using UnityEngine;

[RequireComponent(typeof(PrefabPool))]
public class Services : MonoBehaviour
{
    public static Services Instance { get; private set; }

    public PrefabPool PrefabPool { get; private set; }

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
    }
}
