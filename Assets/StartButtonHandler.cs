using UnityEngine;
using UnityEngine.SceneManagement; 

public class StartButtonHandler : MonoBehaviour
{
    public void LoadFirstScene()
    {
        
        SceneManager.LoadScene(1);
    }
}
