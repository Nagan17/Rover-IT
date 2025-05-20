using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] RandomPoints randomPointsScript;
    [SerializeField] PauseMenu pauseMenu;

    [SerializeField] Timer timerScript;
    RespwanRover respwanScript;

    GameObject rover;

    public static GameManager Instance;

    public static int currentPlayerIndex = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
        //DontDestroyOnLoad(this.gameObject);
    }

    private void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(CheckpointData._hasInstantiate == false) 
        {
            //randomPointsScript.InstaniateCheckpoints();
        }
        else
        {
            
        }
    }

    public void DisableRoverController() 
    {
        rover = GameObject.FindGameObjectWithTag("Rover");
        rover.GetComponent<RoverController>().enabled = false;
    }

    public void ResetCheckPoints() 
    {
        if(CheckpointData._numOfCheckpointsCaptured == CheckpointData._numOfCheckpoints)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Destroy(player);


            //Reset Timer
            timerScript.timeElpsed = 0;
            timerScript.stopTime = false;

            if((currentPlayerIndex + 1) <= PlayerDataManager.Instance.playerData.playerDatas.Count)
            {
                currentPlayerIndex++;
            }

            CheckpointData._numOfCheckpointsCaptured = 0;       //reset number of checked points chaptured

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

    public void Unpasue()
    {
        pauseMenu.isPause = false;
    }

    public void RespwanRover()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        respwanScript = player.GetComponent<RespwanRover>();
        
        Destroy(player);

        respwanScript.RespwanRoverToLastCheckpoint();
    }

    private void OnDestroy()
    {
        currentPlayerIndex = 0;
    }
}
