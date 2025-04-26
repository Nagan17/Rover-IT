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
    bool _hasInstantiate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _thisTransform = transform;
    }

    // Update is called once per frame
    void Update()
    {
        if( _hasInstantiate == false)
        {
            for(int i = 1; i <= _maxCheckpoints; i++)
            {
                if(i == 1) 
                {
                    Instantiate(_startPointPrefab, GetRandomPointOnTerrain(), Quaternion.identity, _thisTransform);
                }
                else if(i == _maxCheckpoints)
                {
                    Instantiate(_endPointPrefab, GetRandomPointOnTerrain(), Quaternion.identity, _thisTransform);
                }
                else
                {
                    Instantiate(_checkpointPrefab, GetRandomPointOnTerrain(), Quaternion.identity, _thisTransform);
                }
            }
            
            _hasInstantiate = true;
        }
    }

    Vector3 GetRandomPointOnTerrain()
    {
        _terrainSize = _terrain.terrainData.size;
        _terrainPosition = _terrain.transform.position;

        float randomX = Random.Range(0, _terrainSize.x);
        float randomZ = Random.Range(0, _terrainSize.z);

        float height = _terrain.terrainData.GetHeight((int)randomX, (int)randomZ);

        Vector3 randomPoint = new Vector3(randomX + _terrainPosition.x, height, randomZ + _terrainPosition.z);

        return randomPoint;
    }
}
