using System;
using TMPro;
using UnityEngine;

public class NameInputFields : MonoBehaviour
{
    [SerializeField] TMP_InputField noOfPlayerTXT;
    [SerializeField] GameObject playerInputGO;
    int numOfPlayer;

    public void CreatePlayerInputFields()
    {
        DeletePlayerInput();
        PlayerDataManager.Instance.playerData.playerDatas.Clear();
        PlayerInputField.PlayerCount = 0;

        numOfPlayer = int.Parse(noOfPlayerTXT.text);

        if(numOfPlayer > 8)
        {
            numOfPlayer = 8;
        }

        for(int i = 0; i < numOfPlayer; i++)
        {
            Instantiate(playerInputGO, transform);
        }
    }

    void DeletePlayerInput() 
    {
        if(transform.childCount > 1) 
        {
            for (int i = 1; i < transform.childCount; i++)
            {
                Destroy(transform.GetChild(i).gameObject);
            }
        }
    }
}
