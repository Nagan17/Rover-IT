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
            UIManager.Instance.menu.SetActive(true);
            isPause = true;
        }
        else if(Input.GetKeyDown(KeyCode.Escape) && isPause == true)
        {
            Time.timeScale = 1;
            UIManager.Instance.menu.SetActive(false);
            isPause = false;
        }
    }
}
