using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI captureCheckpoint_Txt;
    [SerializeField] TextMeshProUGUI warningTimer_Txt;

    [SerializeField] GameObject warningTimer;

    [SerializeField] Boundaries boundariesScript;

    public GameObject menu;
    public static UIManager Instance;

    private void Start()
    {
        Time.timeScale = 1.0f;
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
        menu.SetActive(false);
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

    private void OnDestroy()
    {
        CheckpointData._hasInstantiate = false;
    }
}
