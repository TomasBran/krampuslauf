using UnityEngine;

public class Fog : MonoBehaviour
{
    [SerializeField]
    private Transform _player;

    void Update()
    {
        FollowPlayer();
    }

    private void FollowPlayer()
    {
        transform.position = new Vector3(
            _player.position.x,
            _player.position.y,
            _player.position.z
        );
    }
}
