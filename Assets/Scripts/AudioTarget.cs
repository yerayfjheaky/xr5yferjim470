using UnityEngine;
using Vuforia;

public class AudioTarget : MonoBehaviour
{
    private AudioSource audioSource;
    private ObserverBehaviour observer;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        observer = GetComponent<ObserverBehaviour>();

        if (observer)
        {
            observer.OnTargetStatusChanged += OnTargetStatusChanged;
        }
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        if (status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED)
        {
            audioSource.Play();
        }
        else
        {
            audioSource.Stop();
        }
    }
}