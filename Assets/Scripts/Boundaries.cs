using UnityEngine;

public class Boundaries : MonoBehaviour
{
    
    [SerializeField] float stayOutsideDuration;

    float elspsedTime = 0;

    bool playerOutside = false;

    private void Update()
    {
        if (playerOutside == true)
        {
            elspsedTime += Time.deltaTime;

            if(elspsedTime > stayOutsideDuration)
            {
                GameManager.Instance.RespwanRover();

                playerOutside = false;
            }
        }
        else
        {
            elspsedTime = 0;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject.CompareTag("Rover"))
        {
            playerOutside = true;
        }
    }
}
