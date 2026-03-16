using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleController : MonoBehaviour
{
    [SerializeField] GameObject helpText;
    [SerializeField] GameObject powerupText;
    [SerializeField] GameObject powerupShield; 
    [SerializeField] GameObject powerupSlow;
    void Start()
    {
        
    }

    void Update()
    {
        
    }


    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void ShowControls()
    {
        if (helpText.activeInHierarchy)
        {
            helpText.SetActive(false);
            powerupText.SetActive(false);
            powerupShield.SetActive(false);
            powerupSlow.SetActive(false);
        }
        else
        {
            helpText.SetActive(true);
            powerupText.SetActive(true);
            powerupShield.SetActive(true);
            powerupSlow.SetActive(true);
        }
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}

