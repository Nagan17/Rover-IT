using UnityEngine;
using UnityEngine.EventSystems;

public class PauseMenu : MonoBehaviour
{
    // Update is called once per frame

    public bool isPause = false;


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && isPause == false)
        {
            Time.timeScale = 0;
            UIManager.Instance.ActivatePauseMenu();
            isPause = true;
        }
        else if(Input.GetKeyDown(KeyCode.Escape) && isPause == true)
        {
            Time.timeScale = 1;
            UIManager.Instance.DeactivatePauseMenu();
            isPause = false;
        }
    }
}
