using UnityEngine;

public class RespwanRover : MonoBehaviour
{
    public bool isFlipped = false;

    [SerializeField] float flippedDuration = 5;

    [SerializeField] private WheelCollider leftWheel;
    [SerializeField] private WheelCollider rightWheel;

    [SerializeField] private GameObject respwanPrefab;

    float timeElapsed;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CheckFlip();
    }

    void CheckFlip() 
    {
        if (!leftWheel.isGrounded && !rightWheel.isGrounded)
        {
            timeElapsed += Time.deltaTime;

            if (timeElapsed > flippedDuration)
            {
                isFlipped = true;
                UIManager.Instance.ActivateFlipedMessage();
            }

            if (Input.GetKeyDown(KeyCode.R) && isFlipped == true)
            {
                RespwanRoverToLastCheckpoint();
                Destroy(gameObject);
            }
        }
        else
        {
            UIManager.Instance.DeactivateFlipedMessage();
            isFlipped = false;
            timeElapsed = 0;
        }
    }


    public void RespwanRoverToLastCheckpoint()
    {
        //
        UIManager.Instance.DeactivateWarning();

        if (respwanPrefab != null)
        {
            Instantiate(respwanPrefab, CheckpointData._currentCheckpoint, Quaternion.identity);
        }
    }
}
