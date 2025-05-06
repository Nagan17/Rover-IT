using UnityEngine;

public class ExitButtonHandler : MonoBehaviour
{
    public void ExitGame()
    {
        Debug.Log("Game is closing..."); 

        Application.Quit(); 


    }
}

