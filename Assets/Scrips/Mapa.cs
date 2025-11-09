using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class Mapa : MonoBehaviour
{
    //Declaración de instancias
    public GameObject flag1, flag2, flag3, flag4;
    public TextMeshProUGUI texto_level; 
    Animator animator;
    public AudioSource source;
    public AudioClip backgroundMusic;
    public AudioClip selectSound;
    public AudioClip moveSound;

    //Declaración de variables
    int current_progress, select_level;

    // Star habilitamos o deshabilitamos elementos segun el progreso del jugador
    void Start()
    {
        source.PlayOneShot(backgroundMusic);
        animator = GetComponent<Animator>();

        current_progress = PlayerPrefs.GetInt("current_progress");

        switch (current_progress)
        {
            case 0:
                flag1.active = false;
                flag2.active = false;
                flag3.active = false;
                flag4.active = false;

                select_level = 1;
                transform.position = new Vector2(-4.5f, 1.5f);

                texto_level.SetText("Level 1");
                break;
            case 1:
                flag1.active = true;
                flag2.active = false;
                flag3.active = false;
                flag4.active = false;

                select_level = 2;
                transform.position = new Vector2(-1.5f, 1.5f);

                texto_level.SetText("Level 2");
                break;
            case 2:
                flag1.active = true;
                flag2.active = true;
                flag3.active = false;
                flag4.active = false;

                select_level = 3;
                transform.position = new Vector2(1.5f, 1.5f);

                texto_level.SetText("Level 3");
                break;
            case 3:
                flag1.active = true;
                flag2.active = true;
                flag3.active = true;
                flag4.active = false;

                select_level = 4;
                transform.position = new Vector2(4.5f, 1.5f);

                texto_level.SetText("Level 4");
                break;
            case 4:
                flag1.active = true;
                flag2.active = true;
                flag3.active = true;
                flag4.active = true;

                select_level = 4;
                transform.position = new Vector2(4.5f, 1.5f);

                texto_level.SetText("Level 4");
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (select_level == 1)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                //No se puede ir a la izquierda en nivel 1
            }
            if (Input.GetKeyDown(KeyCode.RightArrow) && current_progress > 0)
            {
                select_level = 2;
                transform.position = new Vector2(-1.5f, 1.5f);
                texto_level.SetText("Level 2");
                source.PlayOneShot(moveSound);
            }
            if (Input.GetKeyDown(KeyCode.Return))
            {
                PlayerPrefs.SetInt("select_level", 1);
                animator.SetTrigger("enter");
            }
        }
        else if (select_level == 2)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                select_level = 1;
                transform.position = new Vector2(-4.5f, 1.5f);
                texto_level.SetText("Level 1");
                source.PlayOneShot(moveSound);

            }
            if (Input.GetKeyDown(KeyCode.RightArrow) && current_progress > 1)
            {
                select_level = 3;
                transform.position = new Vector2(1.5f, 1.5f);
                texto_level.SetText("Level 3");
                source.PlayOneShot(moveSound);
            }
            if (Input.GetKeyDown(KeyCode.Return))
            {
                PlayerPrefs.SetInt("select_level", 2);
                animator.SetTrigger("enter");
            }
        }
        else if (select_level == 3)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                select_level = 2;
                transform.position = new Vector2(-1.5f, 1.5f);
                texto_level.SetText("Level 2");
                source.PlayOneShot(moveSound);
            }
            if (Input.GetKeyDown(KeyCode.RightArrow) && current_progress > 2)
            {
                select_level = 4;
                transform.position = new Vector2(4.5f, 1.5f);
                texto_level.SetText("Level 4");
                source.PlayOneShot(moveSound);
            }
            if (Input.GetKeyDown(KeyCode.Return))
            {
                PlayerPrefs.SetInt("select_level", 3);
                animator.SetTrigger("enter");
            }
        }
        else if (select_level == 4)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                select_level = 3;
                transform.position = new Vector2(1.5f, 1.5f);
                texto_level.SetText("Level 3");
                source.PlayOneShot(moveSound);
            }
            if (Input.GetKeyDown(KeyCode.RightArrow) && current_progress > 2)
            {

            }
            if (Input.GetKeyDown(KeyCode.Return))
            {
                PlayerPrefs.SetInt("select_level", 4);
                animator.SetTrigger("enter");
            }
        }
    }
    public void gotoEnter()
    {
        source.PlayOneShot(selectSound);
        StartCoroutine(PlaySoundAndLoad());
    }

    private IEnumerator PlaySoundAndLoad()
    {
        yield return new WaitForSeconds(0.4f);

        switch (select_level)
        {
            case 1:
                SceneManager.LoadScene(2);
                break;
            case 2:
                SceneManager.LoadScene(3);
                break;
            case 3:
                SceneManager.LoadScene(4);
                break;
            case 4:
                SceneManager.LoadScene(5);
                break;
        }
    }
}
