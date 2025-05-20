using UnityEngine;
using UnityEngine.Rendering;

public class Boundaries : MonoBehaviour
{
    public int stayOutsideDuration;
    public float elspsedTime = 0;

    public bool playerOutside = false;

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
            UIManager.Instance.ActivateWarning();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Rover"))
        {
            playerOutside = false;
            UIManager.Instance.DeactivateWarning();
        }
    }
}
