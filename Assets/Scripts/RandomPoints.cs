using UnityEngine;

public class RandomPoints : MonoBehaviour
{
    [SerializeField] Terrain _terrain;

    [SerializeField] GameObject _startPointPrefab;
    [SerializeField] GameObject _endPointPrefab;
    [SerializeField] GameObject _checkpointPrefab;


    [SerializeField] int _maxCheckpoints;

    Vector3 _terrainSize;
    Vector3 _terrainPosition;
    Transform _thisTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _thisTransform = transform;
        CheckpointData._numOfCheckpoints = _maxCheckpoints - 2;
    }

    // Update is called once per frame
    void Update()
    {
        InstaniateCheckpoints();
    }

    Vector3 GetRandomPointOnTerrain()
    {
        _terrainSize = _terrain.terrainData.size;
        _terrainPosition = _terrain.transform.position;

        float randomX = Random.Range(0, _terrainSize.x);
        float randomZ = Random.Range(0, _terrainSize.z);

        float normalizedX = randomX / _terrainSize.x;
        float normalizedZ = randomZ / _terrainSize.z;

        int heightmapWidth = _terrain.terrainData.heightmapResolution;
        int heightmapHeight = _terrain.terrainData.heightmapResolution;

        int heightmapX = Mathf.RoundToInt(normalizedX * (heightmapWidth - 1));
        int heightmapZ = Mathf.RoundToInt(normalizedZ * (heightmapHeight - 1));

        float height = _terrain.terrainData.GetHeight(heightmapX, heightmapZ);

        Vector3 randomPoint = new Vector3(randomX + _terrainPosition.x, height + _terrainPosition.y, randomZ + _terrainPosition.z);

        return randomPoint;
    }

    public void InstaniateCheckpoints()
    {
        
        if (CheckpointData._hasInstantiate == false)
        {
            for (int i = 0; i < _maxCheckpoints; i++)
            {
                Vector3 randPoint = GetRandomPointOnTerrain();

                if (i == 0)
                {
                    Instantiate(_startPointPrefab, randPoint, Quaternion.identity, _thisTransform);
                }
                else if (i == _maxCheckpoints - 1)
                {
                    Instantiate(_endPointPrefab, randPoint, Quaternion.identity, _thisTransform);
                }
                else
                {
                    Instantiate(_checkpointPrefab, randPoint, Quaternion.identity, _thisTransform);
                }

                CheckpointData._checkpoints.Add(randPoint);
            }

            CheckpointData._hasInstantiate = true;
        }
    }


    public void ResetCheckpoints()
    {
        for (int i = 0; i < _maxCheckpoints; i++)
        {
            if (i == 0)
            {
                Instantiate(_startPointPrefab, CheckpointData._checkpoints[i], Quaternion.identity, _thisTransform);
            }
            else if (i == _maxCheckpoints - 1)
            {
                Instantiate(_endPointPrefab, CheckpointData._checkpoints[i], Quaternion.identity, _thisTransform);
            }
            else
            {
                Instantiate(_checkpointPrefab, CheckpointData._checkpoints[i], Quaternion.identity, _thisTransform);
            }
        }
    }
}
