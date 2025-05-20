using System.Collections.Generic;
using UnityEngine;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance;

    public PlayerData playerData;    

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Prevent duplicates
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Optional: keep across scenes
    }

    private void OnDestroy()
    {
        playerData.playerDatas.Clear();
    }

    public ref List<PlayerInfo> GetAllPlayerInfos()
    {
        return ref playerData.playerDatas;
    }

    public int GetPlayerDataCount()
    {
        return playerData.playerDatas.Count;
    }

    public PlayerInfo GetPlayerInfo(int _index)
    {
        return playerData.playerDatas[_index];
    }
}
