using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoIsometrico : MonoBehaviour
{
    public float velocidad = 5f;
    public float velocidadRotacion = 10f; 

    private Rigidbody rb;
    private Vector2 inputMovimiento;
    
    // Tu clase original de controles
    private ControlesJugador controles;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        controles = new ControlesJugador();
    }

    void OnEnable()
    {
        controles.Enable();
    }

    void OnDisable()
    {
        controles.Disable();
    }

    void Update()
    {
        inputMovimiento = controles.Jugador.Mover.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        // 1. Convertimos el input de 2D a 3D (plano del suelo)
        Vector3 direccionInput = new Vector3(inputMovimiento.x, 0, inputMovimiento.y);

        // 2. Rotamos la dirección 45 grados en diagonal para la vista isométrica
        Vector3 direccionConvertida = Quaternion.Euler(0, 45, 0) * direccionInput;

        // 3. Normalizamos el vector para evitar velocidad extra en las diagonales
        if (direccionConvertida.magnitude > 1f)
        {
            direccionConvertida.Normalize();
        }

        // 4. Aplicamos el movimiento al Rigidbody usando linearVelocity (versión moderna)
        Vector3 velocidadFinal = direccionConvertida * velocidad;
        rb.linearVelocity = new Vector3(velocidadFinal.x, rb.linearVelocity.y, velocidadFinal.z);

        // 5. Rotación fluida hacia la dirección del movimiento
        if (direccionConvertida != Vector3.zero)
        {
            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccionConvertida);
            // CORRECCIÓN AQUÍ: Se cambió FixedUpdate.deltaTime por Time.fixedDeltaTime
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, velocidadRotacion * Time.fixedDeltaTime);
        }
    }
}