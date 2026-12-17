using TMPro;
using UnityEngine;

public class DistanceUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text _distanceLabel;

    [SerializeField]
    private PlayerMovement _movement;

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
        _distanceLabel.SetText("Recorrido: 0m");
    }

    void Update()
    {
        _distanceLabel.SetText("Recorrido: {0:0}m", _movement.TraveledDistance);
    }

    private void OnStateChanged(GameState state)
    {
        bool isPlaying = state == GameState.Playing;
        _distanceLabel.gameObject.SetActive(isPlaying);
    }
}
