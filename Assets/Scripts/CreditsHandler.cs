using UnityEngine;

public class CreditsHandler : MonoBehaviour
{
    public GameObject creditsPanel;  
    public GameObject menuPanel;     

    void Start()
    {
        creditsPanel.SetActive(false);
        menuPanel.SetActive(true);
    }

    public void ShowCredits()
    {
        creditsPanel.SetActive(true);
        menuPanel.SetActive(false); 
    }

    public void HideCredits()
    {
        creditsPanel.SetActive(false);
        menuPanel.SetActive(true);  
    }
}


