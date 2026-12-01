using UnityEngine;

public class Camera : MonoBehaviour
{
    public Transform player;  // Referencia al transform del jugador

    // Ajustes opcionales para la posición y rotación de la cámara
    [SerializeField] private Vector3 offset;
    public float smoothSpeed = 5f;

    void LateUpdate()
    {
        if (player != null)
        {
            Vector3 desiredPosition = player.position + offset;
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
            transform.position = smoothedPosition;
        }
    }

    public void StopFollow()
    {
        player = null;
    }
}
