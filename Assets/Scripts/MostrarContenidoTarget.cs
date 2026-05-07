using UnityEngine;
using Vuforia;

public class MostrarContenidoTarget : MonoBehaviour
{
    public GameObject contenido;

    // Scripts que quieres activar/desactivar
    public MonoBehaviour scriptRotacion;
    public MonoBehaviour scriptEsfera;

    private ObserverBehaviour observer;
    private AudioSource audioSource;

    void Start()
    {
        observer = GetComponent<ObserverBehaviour>();
        audioSource = GetComponent<AudioSource>();

        // Al inicio, todo apagado
        if (contenido != null)
            contenido.SetActive(false);

        if (scriptRotacion != null)
            scriptRotacion.enabled = false;

        if (scriptEsfera != null)
            scriptEsfera.enabled = false;

        // Evento de Vuforia
        if (observer != null)
            observer.OnTargetStatusChanged += OnTargetStatusChanged;
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        bool detectado = status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED;

        // Mostrar/ocultar contenido
        if (contenido != null)
            contenido.SetActive(detectado);

        // Activar/desactivar rotación del logo
        if (scriptRotacion != null)
            scriptRotacion.enabled = detectado;

        // Activar/desactivar efecto de la esfera
        if (scriptEsfera != null)
            scriptEsfera.enabled = detectado;

        // Control de audio
        if (audioSource != null)
        {
            if (detectado && !audioSource.isPlaying)
                audioSource.Play();

            if (!detectado && audioSource.isPlaying)
                audioSource.Stop();
        }
    }
}