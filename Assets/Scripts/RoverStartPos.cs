using UnityEngine;

public class RoverStartPos : MonoBehaviour
{
    [SerializeField] GameObject Rover_CamPrefab;
    void Start()
    {
        Vector3 endPointTrans = GameObject.FindGameObjectWithTag("EndPoint").transform.position;

        if(endPointTrans != null) 
        {
            Quaternion lookRotation = Quaternion.LookRotation(endPointTrans - transform.position, Vector3.up);
            Instantiate(Rover_CamPrefab, transform.position, lookRotation);
        }
    }
}
