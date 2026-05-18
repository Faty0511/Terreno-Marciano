using UnityEngine;

public class RobotMovimiento : MonoBehaviour
{
    public float velocidad = 2f; // Velocidad del movimiento
    public float distancia = 3f; // Distancia que recorrerá de un lado a otro

    private Vector3 puntoInicial;
    private bool moviendoDerecha = true;

    void Start()
    {
        puntoInicial = transform.position;
    }

    void Update()
    {
        // Calcula el desplazamiento
        float desplazamiento = Mathf.PingPong(Time.time * velocidad, distancia);
        transform.position = puntoInicial + new Vector3(desplazamiento, 0, 0);

        // Opcional: rotar el robot para que mire hacia donde se mueve
        if (moviendoDerecha && desplazamiento >= distancia - 0.1f)
        {
            moviendoDerecha = false;
            transform.Rotate(0, 180, 0);
        }
        else if (!moviendoDerecha && desplazamiento <= 0.1f)
        {
            moviendoDerecha = true;
            transform.Rotate(0, 180, 0);
        }
    }
}
