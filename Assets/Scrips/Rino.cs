using UnityEngine;

public class Rino : MonoBehaviour
{
    //Clase de enemigo donde se da el movimiento de derecha a izquierda
    Rigidbody2D rigidbody;
    SpriteRenderer sprite;

    float time_move;
    int par_impar;

    // Start is called before the first frame update
    void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();

        time_move = Time.time;
        par_impar = 1;
    }

    public void DestroyRino()
    {
        Destroy(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time > time_move)
        {
            if ((par_impar % 2) == 0)
            {
                rigidbody.linearVelocity = new Vector2(10f, 0);
                sprite.flipX = true;
            }
            else
            {
                rigidbody.linearVelocity = new Vector2(-10f, 0);
                sprite.flipX = false;
            }

            par_impar++;
            time_move += 3;
        }
    }
}
