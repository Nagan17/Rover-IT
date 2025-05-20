using UnityEngine;
using UnityEngine.UIElements;

public class WallTracker : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private GameObject meshObject;         // The square mesh (4-sided box)
    [SerializeField] private GameObject vfxObject;          // Optional: object to place on wall
    [SerializeField] private Material mat;
    [SerializeField] private float visiblityDistance = 10f;

    [Header("Walls")]
    [SerializeField] GameObject east;
    [SerializeField] GameObject west;
    [SerializeField] GameObject north;
    [SerializeField] GameObject south;

    private MeshRenderer meshRenderer;
    private Vector3 center;
    Vector3 playerPos;
    private float halfWidth;
    private float halfDepth;
    float minDist;
    private bool isOnSide = false;


    private GameObject player;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Rover");

        if (meshObject == null || playerTransform == null)
        {
            Debug.LogError("Missing references on WallTracker.");
            enabled = false;
            return;
        }

        meshRenderer = meshObject.GetComponent<MeshRenderer>();
        if (meshRenderer == null)
        {
            Debug.LogError("MeshRenderer not found on meshObject.");
            enabled = false;
            return;
        }

        center = meshObject.transform.position;
        center.x = 0;
        Vector3 extents = meshRenderer.bounds.extents;
        Debug.Log(extents);
        halfWidth = extents.x;
        halfDepth = extents.z;
    }

    void Update()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Rover");
            if (player == null) return; // Skip if still not found
        }

        playerPos = player.transform.position;
        //Vector3 playerPos = playerTransform.position;


        // Define 4 wall-aligned candidate positions
        Vector3 east = new Vector3(center.x + halfWidth, playerPos.y, Mathf.Clamp(playerPos.z, center.z - halfDepth, center.z + halfDepth));
        Vector3 west = new Vector3(center.x - halfWidth, playerPos.y, Mathf.Clamp(playerPos.z, center.z - halfDepth, center.z + halfDepth));
        Vector3 north = new Vector3(Mathf.Clamp(playerPos.x, center.x - halfWidth, center.x + halfWidth), playerPos.y, center.z + halfDepth);
        Vector3 south = new Vector3(Mathf.Clamp(playerPos.x, center.x - halfWidth, center.x + halfWidth), playerPos.y, center.z - halfDepth);

        // Measure distances
        float distEast = Vector3.Distance(playerPos, east);
        float distWest = Vector3.Distance(playerPos, west);
        float distNorth = Vector3.Distance(playerPos, north);
        float distSouth = Vector3.Distance(playerPos, south);

        // Find closest wall point
        Vector3 pointOnWall = east;
        minDist = distEast;
        ShowHideWall('E');
        isOnSide = true;
        
        if (distWest < minDist) 
        { 
            pointOnWall = west;
            minDist = distWest;
            ShowHideWall('W');
            isOnSide = true;
        }
        if (distNorth < minDist) 
        { 
            pointOnWall = north; 
            minDist = distNorth;
            ShowHideWall('N');
            isOnSide = false;
        }
        if (distSouth < minDist) 
        { 
            pointOnWall = south;
            minDist = distSouth;
            ShowHideWall('S');
            isOnSide = false;
        }

        UpdateWallVisbility();

        mat.SetVector("_PlayerPos", pointOnWall);
        mat.SetFloat("_OnSide", isOnSide ? 1 : 0);

        // Move VFX and debug draw
        if (vfxObject != null)
        {
            vfxObject.transform.position = pointOnWall;
        }

        Debug.DrawLine(playerPos, pointOnWall, Color.red);
    }

    void UpdateWallVisbility() 
    {
        float visibility;
        if (minDist < visiblityDistance)
        {
            visibility = (visiblityDistance - minDist) / visiblityDistance;
            visibility = Mathf.Clamp01(visibility); // Optional: keep in [0,1]
        }
        else
        {
            // Object is too far to be visible
            visibility = 0f;
        }

        mat.SetFloat("_Visability", visibility);
    }

    void ShowHideWall(char _NEWS) 
    {
        switch (_NEWS)
        {
            case 'N':
                north.SetActive(true);
                east.SetActive(false);
                west.SetActive(false);
                south.SetActive(false);
                break;
            case 'E':
                north.SetActive(false);
                east.SetActive(true);
                west.SetActive(false);
                south.SetActive(false);
                break;
            case 'W':
                north.SetActive(false);
                east.SetActive(false);
                west.SetActive(true);
                south.SetActive(false);
                break;
            case 'S':
                north.SetActive(false);
                east.SetActive(false);
                west.SetActive(false);
                south.SetActive(true);
                break;
            default:
                // Optional: handle invalid input
                north.SetActive(false);
                east.SetActive(false);
                west.SetActive(false);
                south.SetActive(false);
                break;
        }
    }
}