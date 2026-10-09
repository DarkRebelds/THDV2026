
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStamina : MonoBehaviour
{
    public float estamina = 10f;
    public float fuerzaSalto = 5f;

    private Rigidbody rb;
    private PlayerLife vida;
    private bool enPiso;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        vida = GetComponent<PlayerLife>();
    }

    void Update()
    {
        if (vida.vida <= 0)
            return;

        // RECUPERAR ESTAMINA
        estamina += 2f * Time.deltaTime;
        estamina = Mathf.Clamp(estamina, 0f, 10f);

        // REVISAR PISO
        enPiso = Physics.Raycast(
            transform.position,
            Vector3.down,
            1.1f
        );

        // SALTAR
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (enPiso && estamina >= 5f)
            {
                rb.AddForce(
                    Vector3.up * fuerzaSalto,
                    ForceMode.Impulse
                );

                estamina -= 5f;
            }
        }
    }
}
