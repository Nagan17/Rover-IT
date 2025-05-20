using UnityEngine;
using UnityEngine.SceneManagement; 

public class StartButtonHandler : MonoBehaviour
{
    [SerializeField] GameObject playerInputField;
    [SerializeField] GameObject menu;
    public void LoadFirstScene()
    {
        menu.SetActive(false);
        playerInputField.SetActive(true);
    }
}
