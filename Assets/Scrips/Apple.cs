using UnityEngine;
using TMPro;

public class Apple : MonoBehaviour
{
    //Clase del coleccionable guarda en una varible estatica y muestra en el texto del canvas
    public static int num_apple;
    public TextMeshProUGUI texto_apple;

    // Start is called before the first frame update
    void Start()
    {
        texto_apple.SetText("" + num_apple);
    }

    private void OnTriggerStay2D(Collider2D collider)
    {
        Destroy(gameObject);
        num_apple++;
        texto_apple.SetText("" + num_apple);
    }
}
