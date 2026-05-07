using UnityEngine;

public class RotarLogo : MonoBehaviour
{
    public float velocidad = 50f;

    void Update()
    {
        transform.Rotate(0, 0, velocidad * Time.deltaTime);
    }
}