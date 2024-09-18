using UnityEngine;

public class obstaculo : MonoBehaviour
{
    public float velocidadinicial = 3f;
    private float tiempovivo = 0f;
    public float tiempovidamaximo = 5f;

    void OnEnable()
    {
        // Reinicia el tiempo de vida cada vez que el objeto se activa
        tiempovivo = 0f;
    }

    void Update()
    {
        // Mueve el obstáculo hacia la izquierda
        transform.position -= new Vector3(velocidadinicial * Time.deltaTime, 0, 0);

        // Incrementa el tiempo vivo
        tiempovivo += Time.deltaTime;

        // Si ha superado el tiempo máximo de vida, desactiva el objeto
        if (tiempovivo > tiempovidamaximo)
        {
            gameObject.SetActive(false);
        }
    }
}
