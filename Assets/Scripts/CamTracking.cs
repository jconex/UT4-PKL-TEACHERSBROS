using UnityEngine;

public class CamTracking : MonoBehaviour
{
     [Header("Objetivo")]
    public Transform personaje; // Arrastra aquí a tu jugador desde la jerarquía

    [Header("Límites del nivel")]
    public float minX;
    public float maxX;
    public float minY;
    public float maxY;

    // Usamos LateUpdate para que la cámara se mueva después de que el personaje haya terminado su movimiento
    void LateUpdate()
    {
        if (personaje == null) return;

        // Limitamos la posición X e Y deseada dentro de los márgenes definidos
        float posX = Mathf.Clamp(personaje.position.x, minX, maxX);
        float posY = Mathf.Clamp(personaje.position.y, minY, maxY);

        // Aplicamos la nueva posición manteniendo la Z original de la cámara (normalmente -10 en 2D)
        transform.position = new Vector3(posX, posY, transform.position.z);
    }
}