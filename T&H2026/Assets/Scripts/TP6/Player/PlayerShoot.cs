
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    public Camera camara;

    public float rango = 20f;
    public float daño = 25f;
    public float cadencia = 1.5f;
    public int balas = 10;

    private float proximoDisparo;
    private PlayerLife vida;

    void Start()
    {
        vida = GetComponent<PlayerLife>();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (vida.vida <= 0)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (balas > 0 && Time.time >= proximoDisparo)
            {
                balas--;
                proximoDisparo = Time.time + cadencia;

                Debug.Log("PLAYER DISPARO");

                RaycastHit hit;

                if (Physics.Raycast(
                    camara.transform.position,
                    camara.transform.forward,
                    out hit,
                    rango))
                {
                    Debug.Log("PLAYER IMPACTO A: " + hit.collider.name);

                    EnemyLife enemigo = hit.collider.GetComponent<EnemyLife>();

                    if (enemigo != null)
                    {
                        enemigo.RecibirDaño(daño);
                        Debug.Log("ENEMIGO RECIBIO " + daño + " DE DAÑO");
                    }
                }
                else
                {
                    Debug.Log("PLAYER NO IMPACTO NADA");
                }
            }
        }
    }

    public void AgregarBalas(int cantidad)
    {
        balas += cantidad;
    }
}
