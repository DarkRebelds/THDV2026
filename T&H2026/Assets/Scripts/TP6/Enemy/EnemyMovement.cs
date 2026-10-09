
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Transform jugador;
    public float velocidad = 3f;
    public float distanciaPersecucion = 5f;

    private Rigidbody rb;
    private EnemyLife vida;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        vida = GetComponent<EnemyLife>();
    }

    void FixedUpdate()
    {
        if (vida.vida <= 0)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        if (jugador == null)
            return;

        float distancia = Vector3.Distance(
            transform.position,
            jugador.position
        );

        if (distancia <= distanciaPersecucion)
        {
            Vector3 direccion = jugador.position - transform.position;
            direccion.y = 0;
            direccion = direccion.normalized;

            Vector3 nuevaVelocidad = direccion * velocidad;
            nuevaVelocidad.y = rb.linearVelocity.y;

            rb.linearVelocity = nuevaVelocidad;
        }
        else
        {
            Vector3 nuevaVelocidad = rb.linearVelocity;
            nuevaVelocidad.x = 0;
            nuevaVelocidad.z = 0;

            rb.linearVelocity = nuevaVelocidad;
        }
    }
}
