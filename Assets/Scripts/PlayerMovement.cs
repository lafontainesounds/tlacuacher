using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Ajustes del Juego")]
    public float moveDistance = 1.0f;

    // CAMBIO AQUÍ: Actualizamos la coordenada Z a -6
    public Vector3 startPosition = new Vector3(0, 0.5f, -6f);

    public int vidas = 3;

    // AGREGA ESTO: Para que el jugador empiece ahí automáticamente al dar Play
    void Start()
    {
        transform.position = startPosition;
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)
            Mover(Vector3.forward);

        if (Keyboard.current.sKey.wasPressedThisFrame || Keyboard.current.downArrowKey.wasPressedThisFrame)
            Mover(Vector3.back);

        if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame)
            Mover(Vector3.left);

        if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
            Mover(Vector3.right);
    }

    void Mover(Vector3 direccion)
    {
        // Move
        transform.position += direccion * moveDistance;

        // Rotate to face movement direction
        if (direccion != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direccion, Vector3.up);
            transform.rotation = lookRotation;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Respawn"))
        {
            vidas--;
            Debug.Log("¡AUCH! Me pegaron. Vidas restantes: " + vidas);

            if (vidas > 0)
            {
                transform.position = startPosition;
            }
            else
            {
                Debug.Log("LA PROMESA SE ROMPIÓ (Game Over)");
            }
        }
    }
}