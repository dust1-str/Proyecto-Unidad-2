using UnityEngine;
using UnityEngine.SceneManagement;

public class Title : MonoBehaviour
{
    public AudioSource source;
    public AudioClip backgroundMusic;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        source.clip = backgroundMusic;
        source.loop = true;             
        source.Play();
    }

    public void botonNewGame()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.SetInt("current_progress", 0);
        SceneManager.LoadScene(1);
    }

    public void botonContinue()
    {
        if (PlayerPrefs.HasKey("current_progress"))
        {
            SceneManager.LoadScene(1);
        }
        else
        {
            PlayerPrefs.SetInt("current_progress", 0);
            SceneManager.LoadScene(1);
        }
    }

    public void botonMainMenu()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.SetInt("current_progress", 0);
        SceneManager.LoadScene(0);
    }

    public void botonContinueGameOver()
    {
        if (PlayerPrefs.HasKey("current_progress"))
        {
            SceneManager.LoadScene(1);
        }
        else
        {
            PlayerPrefs.SetInt("current_progress", 0);
            SceneManager.LoadScene(1);
        }
        PlayerPrefs.SetInt("vidas", 5);
        PlayerPrefs.Save();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
