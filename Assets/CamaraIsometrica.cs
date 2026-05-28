using UnityEngine;

public class CamaraIsometrica : MonoBehaviour
{
    public Transform jugador;
    
    // Un offset clásico para juego isométrico: atrás, arriba y hacia un lado
    public Vector3 offset = new Vector3(-6f, 8f, -6f); 
    public float tiempoSuavizado = 0.2f; 

    private Vector3 velocidadActual = Vector3.zero;

    void LateUpdate()
    {
        if (jugador == null) return;

        // 1. Calculamos la posición ideal de la cámara según el jugador y el offset
        Vector3 posicionDeseada = jugador.position + offset;
        
        // 2. Movemos la cámara suavemente hacia esa posición
        transform.position = Vector3.SmoothDamp(transform.position, posicionDeseada, ref velocidadActual, tiempoSuavizado);

        // 3. ¡LA SOLUCIÓN! Forzamos a la cámara a mirar fijamente al centro del jugador
        transform.LookAt(jugador);
    }
}