using System.Collections.Generic;
using UnityEngine;

public class CrowdSpawnPointsGenerator : MonoBehaviour
{
    public struct CrowdSpawnPoint
    {
        public Vector3 Position;
        public Quaternion Rotation;
        public int RowIndex;

        public CrowdSpawnPoint(Vector3 position, Quaternion rotation, int rowIndex)
        {
            Position = position;
            Rotation = rotation;
            RowIndex = rowIndex;
        }
    }

    [Header("Area de spawn (en espacio local del objeto)")]
    [Tooltip("Ancho del area (ej. a lo largo de la calle o grada).")]
    [SerializeField] private float _width = 24f;

    [Tooltip("Profundidad del area (ej. filas hacia atras en la grada).")]
    [SerializeField] private float _depth = 3.5f;

    [SerializeField] private int _rows = 3;
    [SerializeField] private int _pointsPerRow = 18;

    [Header("Variacion y separacion")]
    [Tooltip("Desplazamiento aleatorio en X y Z para romper la rigidez de la fila.")]
    [SerializeField] private Vector2 _jitter = new Vector2(0.35f, 0.25f);

    [Tooltip("Distancia minima entre puntos para evitar solapamientos excesivos.")]
    [SerializeField] private float _minSpacing = 0.65f;

    [SerializeField] private int _seed = 12345;
    [SerializeField] private bool _randomizeSeedOnAwake = false;
    [SerializeField] private bool _generateOnAwake = true;

    [Header("Alineacion al suelo (opcional)")]
    [SerializeField] private bool _snapToGround = false;
    [SerializeField] private LayerMask _groundMask = ~0;
    [SerializeField] private float _raycastHeight = 5f;
    [SerializeField] private float _raycastDistance = 15f;

    [Header("Gizmos")]
    [SerializeField] private bool _drawGizmos = true;
    [SerializeField] private float _gizmoPointRadius = 0.14f;

    [Header("Adult Prefab")]
    [SerializeField] private GameObject _prefab;
    private readonly List<CrowdSpawnPoint> _spawnPoints = new List<CrowdSpawnPoint>();

    private List<GameObject> _adults = new List<GameObject>();
    public IReadOnlyList<CrowdSpawnPoint> SpawnPoints => _spawnPoints;

    private void Awake()
    {
        if (_randomizeSeedOnAwake)
            _seed = Random.Range(int.MinValue, int.MaxValue);

        if (_generateOnAwake)
            GeneratePoints();
    }

    void OnEnable()
    {
        GeneratePoints();

        foreach (CrowdSpawnPoint point in _spawnPoints)
        {
            _adults.Add(Services.Instance.PrefabPool.Get(_prefab, point.Position, transform));
        }
    }

    void OnDisable()
    {
        foreach (GameObject adlt in _adults)
        {
            Services.Instance.PrefabPool.Release(adlt, true);
        }

        _adults.Clear();
    }

    /// <summary>
    /// Genera o regenera todos los puntos de spawn para el publico.
    /// </summary>
    public void GeneratePoints()
    {
        _spawnPoints.Clear();

        if (_rows <= 0 || _pointsPerRow <= 0) return;

        Random.State previousState = Random.state;
        Random.InitState(_seed);

        float minSpacingSqr = _minSpacing * _minSpacing;
        Quaternion facingRotation = transform.rotation;

        for (int r = 0; r < _rows; r++)
        {
            float tRow = _rows == 1 ? 0.5f : (float)r / (_rows - 1);
            float localZ = Mathf.Lerp(-_depth * 0.5f, _depth * 0.5f, tRow);

            for (int c = 0; c < _pointsPerRow; c++)
            {
                float tCol = _pointsPerRow == 1 ? 0.5f : (float)c / (_pointsPerRow - 1);
                float localX = Mathf.Lerp(-_width * 0.5f, _width * 0.5f, tCol);

                float jitterX = Random.Range(-_jitter.x, _jitter.x);
                float jitterZ = Random.Range(-_jitter.y, _jitter.y);

                Vector3 localPos = new Vector3(localX + jitterX, 0f, localZ + jitterZ);
                Vector3 worldPos = transform.TransformPoint(localPos);

                if (_snapToGround)
                {
                    Vector3 rayOrigin = worldPos + Vector3.up * _raycastHeight;
                    if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, _raycastDistance, _groundMask, QueryTriggerInteraction.Ignore))
                    {
                        worldPos = hit.point;
                    }
                }

                if (IsTooClose(worldPos, minSpacingSqr))
                    continue;

                _spawnPoints.Add(new CrowdSpawnPoint(worldPos, facingRotation, r));
            }
        }

        Random.state = previousState;
    }

    private bool IsTooClose(Vector3 candidatePos, float minSpacingSqr)
    {
        if (_minSpacing <= 0f) return false;

        for (int i = 0; i < _spawnPoints.Count; i++)
        {
            Vector3 diff = _spawnPoints[i].Position - candidatePos;
            diff.y = 0f; // Comprueba distancia horizontal en el plano del suelo/grada
            if (diff.sqrMagnitude < minSpacingSqr)
                return true;
        }
        return false;
    }

    private void OnDrawGizmos()
    {
        if (!_drawGizmos) return;

        // Dibuja el area local
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(1f, 0.78f, 0.2f, 0.25f);
        Gizmos.DrawCube(Vector3.zero, new Vector3(_width, 0.1f, _depth));
        Gizmos.color = new Color(1f, 0.78f, 0.2f, 0.9f);
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(_width, 0.1f, _depth));

        // Dibuja los puntos generados si ya existen; si no, previsualiza una rejilla rapida
        Gizmos.matrix = Matrix4x4.identity;
        Gizmos.color = Color.cyan;

        if (_spawnPoints.Count > 0)
        {
            for (int i = 0; i < _spawnPoints.Count; i++)
            {
                Gizmos.DrawSphere(_spawnPoints[i].Position, _gizmoPointRadius);
            }
        }
        else if (_rows > 0 && _pointsPerRow > 0)
        {
            for (int r = 0; r < _rows; r++)
            {
                float tRow = _rows == 1 ? 0.5f : (float)r / (_rows - 1);
                float localZ = Mathf.Lerp(-_depth * 0.5f, _depth * 0.5f, tRow);
                for (int c = 0; c < _pointsPerRow; c++)
                {
                    float tCol = _pointsPerRow == 1 ? 0.5f : (float)c / (_pointsPerRow - 1);
                    float localX = Mathf.Lerp(-_width * 0.5f, _width * 0.5f, tCol);
                    Gizmos.DrawSphere(transform.TransformPoint(new Vector3(localX, 0f, localZ)), _gizmoPointRadius);
                }
            }
        }
    }
}