
using UnityEngine;
using UnityEngine.InputSystem;

// Va en Main Camera y controla hacia dónde mira el jugador en primera persona.
public class MouseLook : MonoBehaviour
{
    public float sensibilidad = 0.15f;
    [SerializeField, Min(0.1f)] private float alcanceInteraccion = 2.5f;

    private float rotacionX = 0f;
    private float rotacionY = 0f;

    void Start()
    {
        SincronizarOrientacion();
        // Bloquear el cursor al iniciar permite mirar sin que se salga de la ventana.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void SincronizarOrientacion()
    {
        // Al iniciar o reposicionar al jugador, tomar el giro actual como base para el ratón.
        // DeltaAngle convierte una inclinación como 350° en -10° antes de aplicar los límites.
        rotacionX = Mathf.DeltaAngle(0f, transform.localEulerAngles.x);
        rotacionY = transform.localEulerAngles.y;
    }

    void Update()
    {
        // Escape devuelve el cursor. Un clic izquierdo lo captura otra vez.
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        var mouse = Mouse.current;
        if (mouse == null)
            return;

        bool clicIzquierdo = mouse.leftButton.wasPressedThisFrame;
        bool cursorYaCapturado = Cursor.lockState == CursorLockMode.Locked;
        if (clicIzquierdo)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // Con el cursor libre se puede usar el ratón sin mover la cámara.
        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        // Acumular el desplazamiento del ratón para girar e inclinar la cámara.
        Vector2 movimientoMouse = mouse.delta.ReadValue();
        rotacionY += movimientoMouse.x * sensibilidad;
        rotacionX -= movimientoMouse.y * sensibilidad;

        // Limitar la inclinación evita que la cámara dé una vuelta vertical completa.
        rotacionX = Mathf.Clamp(rotacionX, -85f, 85f);

        // Aplicar el giro en los ejes locales de la cámara sin inclinarla de lado.
        transform.localRotation = Quaternion.Euler(
            rotacionX,
            rotacionY,
            0f
        );

        // El clic que vuelve a capturar el cursor solo devuelve el control de la vista.
        if (clicIzquierdo && cursorYaCapturado)
            Interactuar();
    }

    private void Interactuar()
    {
        Ray mira = new Ray(transform.position, transform.forward);
        if (!Physics.Raycast(mira, out RaycastHit impacto, alcanceInteraccion,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return;

        if (impacto.collider.TryGetComponent<ApagadorLuz>(out var apagador))
            apagador.Alternar();
        else if (impacto.collider.TryGetComponent<Television>(out var television))
            television.Alternar();
    }
}
