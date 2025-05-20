using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] int heightPerItem = 50;
    [SerializeField] RectTransform scoreboardTransform;

    public PlayerInfo currentPlayerInfo;

    private void Start()
    {
        if(PlayerDataManager.Instance.playerData.playerDatas.Count != 0)
        {
            int numOfItems = PlayerDataManager.Instance.playerData.playerDatas.Count;
            scoreboardTransform.sizeDelta = new Vector2(scoreboardTransform.sizeDelta.x, numOfItems * heightPerItem);
        }
        
    }

    void Update()
    {
        
    }

    public static void UpdateCurrentPlayerTime(float _min, float _sec, float _millisec) 
    {
        if(PlayerDataManager.Instance.playerData.playerDatas.Count != 0 && GameManager.currentPlayerIndex < PlayerDataManager.Instance.playerData.playerDatas.Count)
        {
            PlayerDataManager.Instance.GetPlayerInfo(GameManager.currentPlayerIndex).minute = _min;
            PlayerDataManager.Instance.GetPlayerInfo(GameManager.currentPlayerIndex).second = _sec;
            PlayerDataManager.Instance.GetPlayerInfo(GameManager.currentPlayerIndex).millisecond = _millisec;
        }
    }
}
