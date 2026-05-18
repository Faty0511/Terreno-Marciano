using UnityEngine;

public class planetas : MonoBehaviour
{
    public float velocidadRotacion = 20f; // Velocidad de rotación

    void Update()
    {
        // Gira el planeta sobre su eje Y
        transform.Rotate(Vector3.up * velocidadRotacion * Time.deltaTime);
    }
}