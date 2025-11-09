using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    //Declaraciones de Componentes
    Animator animator;
    SpriteRenderer sprite;
    Rigidbody2D rigidbody;
    BoxCollider2D boxCollider;

    //Declaración e Instanciación desde Unity
    public LayerMask layermask;
    public TextMeshProUGUI text_timer;

    //Declaración de Variables
    bool doblesalto, control, hit, water;
    float timer;
    int level_timer;

    //Declaración de Variable con referencia estática
    public static int num_apple;

    //Corazones
    [SerializeField] private Image[] hearts;
    [SerializeField] private TextMeshProUGUI lifeText;

    int health = 3;
    int lifes;

    public void updateHealth(bool kill)
    {
        health--;
        if (health == 0 || kill)
        {
            lifes = lifes - 1;
            if (lifes == 0)
            {
                Debug.Log("Cargando escena GameOver...");
                PlayerPrefs.DeleteKey("vidas");
                Debug.Log(PlayerPrefs.GetInt("vidas"));
                SceneManager.LoadScene(6);
            }
            health = 3;
            for (int i = 0; i < hearts.Length; i++)
            {
                hearts[i].gameObject.SetActive(true);
            }
            lifeText.text = "Vidas: " + lifes;
        }

        for (int i = 0; i < hearts.Length; i++) 
        {
            hearts[i].gameObject.SetActive(i < health);
        }

        PlayerPrefs.SetInt("vidas", lifes);
        PlayerPrefs.Save();
    }

    // Start es llamado una vez antes de la primera ejecución de Update
    void Start()
    {
        if (!PlayerPrefs.HasKey("vidas"))
        {
            Debug.Log("No tiene vidas, poniendo 5");
            PlayerPrefs.SetInt("vidas", 5);
            lifes = 5;
        } else
        {
            Debug.Log("Si tiene vidas, estableciendo: " + lifes);
            lifes = PlayerPrefs.GetInt("vidas");
        }
        lifeText.text = "Vidas: " + lifes;

        //Instanciación de Componentes
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        rigidbody = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();

        //Inicialización de variables
        doblesalto = false;
        control = true;
        hit = false;
        water = false;

        //Inicialización de variable estática
        num_apple = 0;

        //Inicialización de Timer
        timer = Time.time;
        level_timer = 250;
        text_timer.SetText("" + level_timer);
    }
    // Update es llamado una vez por frame
    void Update()
    {
        //Función de Timer
        if (Time.time > timer)
        {
            level_timer--;
            text_timer.SetText("" + level_timer);
            timer++;

            if (level_timer == 0)
            {
                int currentScene = SceneManager.GetActiveScene().buildIndex;
                SceneManager.LoadScene(currentScene);
            }
        }

        //Función de Control
        if (control)
        {
        //Tecla Izquierda
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                //Correr
                rigidbody.linearVelocity = new Vector2(-10f, rigidbody.linearVelocity.y);
            }
            else
            {
                //Caminar
                rigidbody.linearVelocity = new Vector2(-5f, rigidbody.linearVelocity.y);
            }
            //Voltear sprite del jugador a la izquierda
            sprite.flipX = true;
        }
        //Tecla Derecha
        if (Input.GetKey(KeyCode.RightArrow))
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                //Correr
                rigidbody.linearVelocity = new Vector2(+10f, rigidbody.linearVelocity.y);
            }
            else
            {
                //Caminar
                rigidbody.linearVelocity = new Vector2(+5f, rigidbody.linearVelocity.y);
            }
            //Voltear sprite del jugador a la derecha
            sprite.flipX = false; 
        }
        //Tecla de saltar
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (water)
            {
                //En el agua
                doblesalto = true;
                rigidbody.linearVelocity = new Vector2(0, 4f);
            }
            else
            if (isGrounded())
            {
                //En el piso
                doblesalto = true;
                rigidbody.linearVelocity = new Vector2(0, 20f);
            }
            else
            if (doblesalto)
            {
                //En el aire
                doblesalto = false;
                rigidbody.linearVelocity = new Vector2(0, 20f);
            }
        }
        }

       //Función de Animator
        if (!hit)
        {
            if (isGrounded() && !Input.GetKey(KeyCode.LeftArrow) && !Input.GetKey(KeyCode.RightArrow))
            {
                //Estado de Reposo
                animator.SetInteger("estados", 0);
            }
            else
            if (isGrounded() && (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow)))
            {
                //Estado de Caminar
                animator.SetInteger("estados", 1);
            }
            else
            if (rigidbody.linearVelocity.y > 0)
            {
                if (doblesalto)
                {
                    //Estado de Salto
                    animator.SetInteger("estados", 2);
                }
                else
                {
                    //Estado de Doble Salto
                    animator.SetInteger("estados", 4);
                }
            }
            else
            if (rigidbody.linearVelocity.y < 0)
            {
                //Estado de Caida
                animator.SetInteger("estados", 3);
            }
        }
    }

    //Función para detectar el contacto con el piso
    public bool isGrounded()
    {
        return Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0f, Vector2.down, 0.1f, layermask);
    }

    //Función que se ejecuta al final de la animación de Hit
    public void gotoIdle()
    {
        hit = false;
        control = true;
        animator.SetInteger("estados", 0);
    }

    //Función que se ejecuta al final de la animación de Destroy para resetear escena
    public void gotoDestroy()
    {
        updateHealth(true);
        if (lifes != 0)
        {
            int select_level = PlayerPrefs.GetInt("select_level");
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

    //METODOS DE COLISION

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Objetos con este tag golpea al player
        if (collision.gameObject.tag == "hit")
        {
            updateHealth(false);
            hit = true;
            control = false;

            //Estado de Golpe
            animator.SetInteger("estados", 5);

            //Empuja al jugador hacia su espalda
            if (sprite.flipX)
            {
                rigidbody.linearVelocity = new Vector2(+10f, 2f);
            }
            else
            {
                rigidbody.linearVelocity = new Vector2(-10f, 2f);
            }
        }

        //Objetos con este tag destruye al player
        if (collision.gameObject.tag == "destroy" || collision.gameObject.tag == "spikes")
        {
            control = false;
            animator.SetTrigger("destroy");
        }

        //Objetos con este tag controla al enemigo rino
        if (collision.gameObject.tag == "rino")
        {
            //Si el player esta en el suelo el enemigo lo destruye
            if (isGrounded())
            {
                control = false;
                animator.SetTrigger("destroy");
            }
            //Si el player esta en el aire destruye al enemigo
            else
            {
                rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, 20f);
                collision.gameObject.GetComponent<Animator>().SetTrigger("destroyrino");
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        //Objetos con este tag se vuelven padres del player
        if (collision.gameObject.tag == "plataforma")
        {
            transform.SetParent(collision.gameObject.transform);
        }

        //Objetos con este tag se caen al vacío al contacto con el player
        if (collision.gameObject.tag == "falling")
        {
            collision.gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            collision.gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
            collision.gameObject.GetComponent<Rigidbody2D>().gravityScale = 1;
        }
    }
    
    private void OnCollisionExit2D(Collision2D collision)
    {
        //Objetos con este tag dejan de ser padres del player
        if (collision.gameObject.tag == "plataforma")
        {
            transform.SetParent(null);
        }
    }

    //METODOS DE TRIGGER

    private void OnTriggerEnter2D(Collider2D collider)
    {
        //Objetos con este tag destruye al player
        if (collider.gameObject.tag == "destroy")
        {
            control = false;
            animator.SetTrigger("destroy");
        }

        //Spike head cae al entrar en el trigger 
        if (collider.gameObject.tag == "spikes")
        {
            collider.gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            collider.gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
            collider.gameObject.GetComponent<Rigidbody2D>().gravityScale = 1;
        }

        //Función que cancela el control del jugador al tocar la meta
        if (collider.gameObject.tag == "meta")
        {
            control = false;
            hit = true;
            animator.SetInteger("estados", 0);
        }
    }

    private void OnTriggerStay2D(Collider2D collider)
    {
        //Al entrar al trigger del trampoline el player salta muy alto
        if (collider.gameObject.tag == "trampoline")
        {
            collider.gameObject.GetComponent<Animator>().SetBool("trampoline", true);
            rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, 30f);
        }

        //Al entrar al trigger del fan el player flota
        if (collider.gameObject.tag == "fan")
        {
            rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, 2f);
        }

        //Al entrar al trigger de agua reduce la gravedad
        if (collider.gameObject.tag == "water")
        {
            water = true;
            rigidbody.gravityScale = 1f;
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        //Al salir al trigger del trampoline vuelve a su estado original
        if (collider.gameObject.tag == "trampoline")
        {
            collider.gameObject.GetComponent<Animator>().SetBool("trampoline", false);
        }

        //Al salir del trigger de agua gravedad regresa a la normalidad
        if (collider.gameObject.tag == "water")
        {
            water = false;
            rigidbody.gravityScale = 5f;
        }
    }
}
