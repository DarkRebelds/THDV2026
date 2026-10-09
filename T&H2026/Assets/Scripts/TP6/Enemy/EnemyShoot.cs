
using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    public Transform jugador;

    public float rango = 5f;
    public float daño = 20f;
    public float cadencia = 2f;

    private float proximoDisparo;
    private EnemyLife vida;

    void Start()
    {
        vida = GetComponent<EnemyLife>();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (vida.vida <= 0)
            return;

        if (jugador == null)
            return;

        PlayerLife vidaJugador = jugador.GetComponent<PlayerLife>();

        if (vidaJugador != null && vidaJugador.vida <= 0)
            return;

        float distancia = Vector3.Distance(
            transform.position,
            jugador.position
        );

        if (distancia <= rango && Time.time >= proximoDisparo)
        {
            Vector3 origen = transform.position + Vector3.up * 0.5f;
            Vector3 destino = jugador.position + Vector3.up * 0.5f;
            Vector3 direccion = (destino - origen).normalized;

            proximoDisparo = Time.time + cadencia;

            Debug.Log("ENEMIGO DISPARO");

            RaycastHit hit;

            if (Physics.Raycast(origen, direccion, out hit, rango))
            {
                Debug.Log("ENEMIGO IMPACTO A: " + hit.collider.name);

                PlayerLife player = hit.collider.GetComponent<PlayerLife>();

                if (player != null)
                {
                    player.RecibirDaño(daño);
                    Debug.Log("PLAYER RECIBIO " + daño + " DE DAÑO");
                }
            }
            else
            {
                Debug.Log("ENEMIGO NO IMPACTO NADA");
            }
        }
    }
}
