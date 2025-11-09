using UnityEngine;
using UnityEngine.SceneManagement;

public class Meta : MonoBehaviour
{
    //Clase de la meta donde se manda llamar el trigger de meta
    Animator animator;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        animator.SetTrigger("meta");
    }

    public void llegoMeta()
    {
        int select_level = PlayerPrefs.GetInt("select_level");
        int current_progress = PlayerPrefs.GetInt("current_progress");
        if (select_level == 1 && current_progress < 1)
        {
            PlayerPrefs.SetInt("current_progress", 1);
        }
        else if (select_level == 2 && current_progress < 2)
        {
            PlayerPrefs.SetInt("current_progress", 2);
        }
        else if (select_level == 3 && current_progress < 3)
        {
            PlayerPrefs.SetInt("current_progress", 3);
        }
        else if (select_level == 4)
        {
            PlayerPrefs.SetInt("current_progress", 4);
        }
        
        SceneManager.LoadScene(1);
    }
}
