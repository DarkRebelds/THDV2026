
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float velocidad = 5f;

    private Rigidbody rb;
    private PlayerLife vida;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        vida = GetComponent<PlayerLife>();
    }

    void FixedUpdate()
    {
        if (vida.vida <= 0)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        Vector3 movimiento = Vector3.zero;

        if (Keyboard.current.wKey.isPressed)
            movimiento += transform.forward;

        if (Keyboard.current.sKey.isPressed)
            movimiento -= transform.forward;

        if (Keyboard.current.aKey.isPressed)
            movimiento -= transform.right;

        if (Keyboard.current.dKey.isPressed)
            movimiento += transform.right;

        movimiento = movimiento.normalized;

        Vector3 velocidadNueva = movimiento * velocidad;
        velocidadNueva.y = rb.linearVelocity.y;

        rb.linearVelocity = velocidadNueva;
    }
}
