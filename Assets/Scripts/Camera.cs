using UnityEngine;

public class Camera : MonoBehaviour
{
    public Transform player;  // Referencia al transform del jugador

    // Ajustes opcionales para la posición y rotación de la cámara
    [SerializeField] private Vector3 offset;
    public float smoothSpeed = 5f;

    private void Start()
    {
        if (player != null)
        {
            offset = transform.position - player.position;
        }
    }

    private void LateUpdate()
    {
        if (player == null) return;

        Vector3 desiredPosition = player.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }

    public void StopFollow()
    {
        player = null;
    }
}
