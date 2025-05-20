using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class PlayerStats : MonoBehaviour
{
    static int playerIndex = -1;
    int thisPlayerIndex;

    [SerializeField] TextMeshProUGUI nameTMP;
    [SerializeField] TextMeshProUGUI timerTMP;

    [SerializeField] UnityEngine.UI.Image bgImage;

    [SerializeField] Color currentPlayerColor;
    [SerializeField] Color defualtColor;
    void Start()
    {
        playerIndex++;
        thisPlayerIndex = playerIndex;

        nameTMP.text = PlayerDataManager.Instance.GetPlayerInfo(thisPlayerIndex).playerName;
    }

    
    void Update()
    {
        if(thisPlayerIndex == GameManager.currentPlayerIndex)
        {
            bgImage.color = currentPlayerColor;
            nameTMP.text = PlayerDataManager.Instance.GetPlayerInfo(thisPlayerIndex).playerName;

            float minutes = PlayerDataManager.Instance.GetPlayerInfo(thisPlayerIndex).minute;
            float seconds = PlayerDataManager.Instance.GetPlayerInfo(thisPlayerIndex).second;
            float milliseconds = PlayerDataManager.Instance.GetPlayerInfo(thisPlayerIndex).millisecond;

            timerTMP.text = string.Format("{0:00}:{1:00}:{2:000}", minutes, seconds, milliseconds);
        }
        else
        {
            bgImage.color = defualtColor;
        }
    }

    private void OnDestroy()
    {
        playerIndex = -1;
    }
}
