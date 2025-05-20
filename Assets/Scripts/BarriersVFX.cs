//using UnityEngine;

//public class BarriersVFX : MonoBehaviour
//{
//    [SerializeField] Terrain terrain;
//    [SerializeField] MeshRenderer mat;

//    Vector3 terrainPosition;
//    Vector3 terrainSize;
//    Vector3 minBounds;
//    Vector3 maxBounds;

//    //Transform playerTransform;
//    [SerializeField] Transform playerTransform;
//    Vector3 playerPos;
//    Vector3 normalizedPos;
//    Vector2 playerPosInUV;

//    private void Start()
//    {
//        //playerTransform = GameObject.FindGameObjectWithTag("Rover")?.transform;

//        terrainPosition = terrain.transform.position;
//        terrainSize = terrain.terrainData.size;

//        minBounds = terrainPosition;
//        maxBounds = terrainPosition + terrainSize;
//    }

//    private void Update()
//    {
//        //if (playerTransform == null)
//        //{
//        //    playerTransform = GameObject.FindGameObjectWithTag("Rover")?.transform;
//        //    if (playerTransform == null) return; // Skip if still not found
//        //}

//        Barrier();

//        playerPosInUV.x = 1f - normalizedPos.x;
//        playerPosInUV.y = normalizedPos.y;

//        mat.sharedMaterial.SetVector("_PlayerPos", playerPosInUV);
//    }

//    private void Barrier()
//    {
//        normalizedPos = new Vector3(
//            (playerTransform.position.x - minBounds.x) / (maxBounds.x - minBounds.x),
//            (playerTransform.position.y - minBounds.y) / (maxBounds.y - minBounds.y),
//            (playerTransform.position.z - minBounds.z) / (maxBounds.z - minBounds.z)
//        );
//    }

//}

using UnityEngine;

public class BarriersVFX : MonoBehaviour
{
    [SerializeField] Terrain terrain;
    [SerializeField] MeshRenderer mat;

    [SerializeField] Transform playerTransform;
    [SerializeField] GameObject barrierNorth;
    [SerializeField] GameObject barrierSouth;
    [SerializeField] GameObject barrierEast;
    [SerializeField] GameObject barrierWest;

    [SerializeField] float squareDistance = 10f; // Distance from player to each barrier

    Vector3 terrainPosition;
    Vector3 terrainSize;
    Vector3 minBounds;
    Vector3 maxBounds;

    Vector3 normalizedPos;
    Vector2 playerPosInUV;

    private void Start()
    {
        terrainPosition = terrain.transform.position;
        terrainSize = terrain.terrainData.size;

        minBounds = terrainPosition;
        maxBounds = terrainPosition + terrainSize;
    }

    private void Update()
    {
        if (playerTransform == null) return;

        Barrier();

        playerPosInUV.x = 1f - normalizedPos.x;
        playerPosInUV.y = normalizedPos.y;

        mat.sharedMaterial.SetVector("_PlayerPos", playerPosInUV);

        UpdateBarrierPositions();
    }

    private void Barrier()
    {
        Vector3 playerPos = playerTransform.position;

        normalizedPos = new Vector3(
            (playerPos.x - minBounds.x) / (maxBounds.x - minBounds.x),
            (playerPos.y - minBounds.y) / (maxBounds.y - minBounds.y),
            (playerPos.z - minBounds.z) / (maxBounds.z - minBounds.z)
        );
    }

    private void UpdateBarrierPositions()
    {
        Vector3 playerPos = playerTransform.position;

        barrierNorth.transform.position = new Vector3(playerPos.x, playerPos.y, playerPos.z + squareDistance);
        barrierSouth.transform.position = new Vector3(playerPos.x, playerPos.y, playerPos.z - squareDistance);
        barrierEast.transform.position = new Vector3(playerPos.x + squareDistance, playerPos.y, playerPos.z);
        barrierWest.transform.position = new Vector3(playerPos.x - squareDistance, playerPos.y, playerPos.z);
    }
}
