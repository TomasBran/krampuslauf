using TMPro;
using UnityEngine;

public class StolenSouls : MonoBehaviour
{
    [SerializeField]
    private TMP_Text _soulsLabel;

    [SerializeField]
    private Bloodlust _bloodlust;

    void OnEnable()
    {
        Services.Instance.GameManager.StateChanged += OnStateChanged;
    }

    void OnDisable()
    {
        Services.Instance.GameManager.StateChanged -= OnStateChanged;
    }

    void Awake()
    {
        _soulsLabel.SetText("Almas cosechadas: 0");
    }

    void Update()
    {
        _soulsLabel.SetText("Almas Cosechadas: {0:0}", _bloodlust.TargetHitAmount);
    }

    private void OnStateChanged(GameState state)
    {
        bool isPlaying = state == GameState.Playing;
        _soulsLabel.gameObject.SetActive(isPlaying);
    }
}
