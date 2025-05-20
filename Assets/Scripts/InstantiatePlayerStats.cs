using UnityEngine;
using UnityEngine.InputSystem;

public class InstantiatePlayerStats : MonoBehaviour
{
    [SerializeField] GameObject playerStatPrefab;
    void Start()
    {
        for (int i = 0; i < PlayerDataManager.Instance.GetPlayerDataCount(); i++)
        {
            Instantiate(playerStatPrefab, transform);
        }
    }
}
