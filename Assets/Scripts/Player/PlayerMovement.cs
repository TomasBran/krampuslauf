using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _lateralDistance;
    [SerializeField] private int _pathAmmount;
    
    private float[] _positions;
    private int _positionIndex;

    private void InitializePositions()
    {
        _positions = new float[_pathAmmount];
        
        int middleIndex = (int)((_pathAmmount - 1) / 2f);

        _positions[middleIndex] = transform.position.x;

        for (int i = middleIndex + 1; i < _pathAmmount - 1; i++)
        {
            _positions[i] = _positions[i - 1] + _lateralDistance;
        }

        for (int i = middleIndex - 1; i > 0; i--)
        {
            _positions[i] = _positions[i + 1] - _lateralDistance;
        }
    }

}
