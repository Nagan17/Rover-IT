using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Player Data", menuName = "Data/PlayerData")]
public class PlayerData : ScriptableObject
{
    public List<PlayerInfo> playerDatas = new List<PlayerInfo>();
}
