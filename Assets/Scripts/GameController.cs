using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [SerializeField] GameObject uiButtons;
    [SerializeField] AudioClip gameoverSound;
    [SerializeField] float gameoverDelay = 2f;
    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        
    }
    public void TriggerGameOver()
    {
        StartCoroutine(GameOver());
    }
    public IEnumerator GameOver()
    {
        yield return new WaitForSecondsRealtime(gameoverDelay);
        audioSource.PlayOneShot(gameoverSound);
        uiButtons.gameObject.SetActive(true);
        
    }

    public void RestartGame()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }
    public void ReturnToTitle()
    {
        SceneManager.LoadScene(0);
    }
}
