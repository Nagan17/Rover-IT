using System;
using TMPro;
using UnityEngine;

public class PlayerInputField : MonoBehaviour
{
    public static int PlayerCount = 0;
    int _playerID;

    [SerializeField] TMP_InputField playerNameInput;
    [SerializeField] TextMeshProUGUI playerTXT;
    public string _playerName;

    private void Start()
    {
        ++PlayerCount;
        _playerID = PlayerCount;
        playerTXT.text = "Player " + PlayerCount;
    }

    private void OnEnable()
    {
        GameEvents.OnAddPlayer += AddPlayerName;
    }

    private void OnDisable()
    {
        GameEvents.OnAddPlayer -= AddPlayerName;
    }

    public void AddPlayerName()
    {
        if (!string.IsNullOrEmpty(playerNameInput.text))
        {
            _playerName = playerNameInput.text;
        }
        else
        {
            _playerName = playerTXT.text;
        }

        PlayerInfo pInfo = new()
        {
            playerName = _playerName,
            playerID = _playerID,
            minute = 0,
            second = 0,
            millisecond = 0,
        };

        PlayerDataManager.Instance.playerData.playerDatas.Add(pInfo);
    }
}