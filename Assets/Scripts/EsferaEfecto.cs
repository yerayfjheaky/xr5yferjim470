using UnityEngine;

public class EsferaEfecto : MonoBehaviour
{
    public float velocidadRotacion = 80f;

    public float altura = 0.1f;           // cuánto sube/baja
    public float velocidadFlotacion = 2f; // rapidez del movimiento vertical

    public float escalaBase = 0.2f;       // tamaño base
    public float intensidadPulso = 0.05f; // cuánto crece/encoge
    public float velocidadPulso = 3f;     // rapidez del pulso

    private Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        // Rotación
        transform.Rotate(0, velocidadRotacion * Time.deltaTime, 0);

        // Flotación (sube/baja)
        float y = posicionInicial.y + Mathf.Sin(Time.time * velocidadFlotacion) * altura;
        transform.position = new Vector3(posicionInicial.x, y, posicionInicial.z);

        // Pulso (escala)
        float escala = escalaBase + Mathf.Sin(Time.time * velocidadPulso) * intensidadPulso;
        transform.localScale = new Vector3(escala, escala, escala);
    }
}