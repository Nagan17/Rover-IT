using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] GameObject playerInput;
    [SerializeField] GameObject menu;

    public void Back()
    {
        playerInput.SetActive(false);
        menu.SetActive(true);
    }

    public void Play()
    {
        GameEvents.AddPlayer();

        SceneManager.LoadScene("Moon");
    }
}
