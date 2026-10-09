
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRespawn : MonoBehaviour
{
    private PlayerLife vida;
    private PlayerStamina estamina;
    private PlayerShoot disparo;
    private Rigidbody rb;

    private float vidaInicial;
    private float estaminaInicial;
    private int balasIniciales;
    private Vector3 posicionInicial;

    void Start()
    {
        vida = GetComponent<PlayerLife>();
        estamina = GetComponent<PlayerStamina>();
        disparo = GetComponent<PlayerShoot>();
        rb = GetComponent<Rigidbody>();

        vidaInicial = vida.vida;
        estaminaInicial = estamina.estamina;
        balasIniciales = disparo.balas;
        posicionInicial = transform.position;
    }

    void Update()
    {
        if (Keyboard.current.f1Key.wasPressedThisFrame)
        {
            if (vida.vida <= 0)
            {
                vida.vida = vidaInicial;
                estamina.estamina = estaminaInicial;
                disparo.balas = balasIniciales;

                rb.linearVelocity = Vector3.zero;
                transform.position = posicionInicial;

                Debug.Log("PLAYER REVIVIDO");
            }
        }
    }
}
