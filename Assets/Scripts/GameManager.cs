using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] RandomPoints randomPointsScript;
    [SerializeField] Timer timerScript;

    GameObject rover;

    public static GameManager Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if(CheckpointData._hasInstantiate == false) 
        {
            randomPointsScript.InstaniateCheckpoints();
        }
        else
        {
            ResetCheckPoints();
        }
    }

    public void DisableRoverController() 
    {
        rover = GameObject.FindGameObjectWithTag("Rover");
        rover.GetComponent<RoverController>().enabled = false;
    }

    public void ResetCheckPoints() 
    {
        if (Input.GetKeyDown(KeyCode.Space) && CheckpointData._numOfCheckpointsCaptured == CheckpointData._numOfCheckpoints)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Destroy(player);


            //Reset Timer
            timerScript.timeElpsed = 0;

            randomPointsScript.ResetCheckpoints();
        }
    }

    public void StartTimer()
    {
        timerScript.stopTime = false;
    }

    public void StopTimer()
    {
        timerScript.stopTime = true;
    }
}
