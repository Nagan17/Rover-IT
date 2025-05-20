using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI captureCheckpoint_Txt;
    [SerializeField] TextMeshProUGUI warningTimer_Txt;
    [SerializeField] TextMeshProUGUI titleName_Txt;

    [SerializeField] GameObject warningTimer;
    [SerializeField] GameObject respwanMessage;
    [SerializeField] GameObject pauseMenu;

    public GameObject restartMenu;

    [SerializeField] Boundaries boundariesScript;

    public static UIManager Instance;

    private void Start()
    {
        Time.timeScale = 1.0f;

        SetTitleName();
    }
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

    void Update()
    {
        captureCheckpoint_Txt.text = "Check Point Collected: " + CheckpointData._numOfCheckpointsCaptured + "/" + CheckpointData._numOfCheckpoints;

        if(boundariesScript.playerOutside == true)
        {
            int time = boundariesScript.stayOutsideDuration;
            warningTimer_Txt.text = (time - (int)boundariesScript.elspsedTime).ToString();
        }
    }

    public void Restart()
    {
        GameManager.Instance.ResetCheckPoints();
        GameManager.Instance.Unpasue();
        restartMenu.SetActive(false);
        SetTitleName();
        Time.timeScale = 1.0f;
    }

    public void ExitToMainMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    public void ActivateWarning()
    {
        warningTimer.SetActive(true);
    }

    public void DeactivateWarning()
    {
        warningTimer.SetActive(false);
    }

    public void ActivatePauseMenu()
    {
        pauseMenu.SetActive(true);
    }

    public void DeactivatePauseMenu()
    {
        pauseMenu.SetActive(false);
    }

    public void Resume()
    {
        Time.timeScale = 1.0f;
        DeactivatePauseMenu();
    }

    private void OnDestroy()
    {
        CheckpointData._hasInstantiate = false;
    }

    public void ActivateFlipedMessage()
    {
        respwanMessage.SetActive(true);
    }

    public void DeactivateFlipedMessage() 
    {  
        respwanMessage.SetActive(false);
    }

    public void SetTitleName()
    {
        if(PlayerDataManager.Instance.playerData.playerDatas.Count > 0 && GameManager.currentPlayerIndex < PlayerDataManager.Instance.playerData.playerDatas.Count)
        {
            titleName_Txt.text = "-" + PlayerDataManager.Instance.GetPlayerInfo(GameManager.currentPlayerIndex).playerName + "-";
        }
    }
}
