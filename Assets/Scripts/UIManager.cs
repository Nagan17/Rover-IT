using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI captureCheckpoint_Txt;

    public GameObject menu;

    public static UIManager Instance;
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

    void Update()
    {
        captureCheckpoint_Txt.text = "Check Point Collected: " + CheckpointData._numOfCheckpointsCaptured + "/" + CheckpointData._numOfCheckpoints;
    }

    public void Restart()
    {
        GameManager.Instance.ResetCheckPoints();
        menu.SetActive(false);
    }

    public void ExitToMainMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }
}
