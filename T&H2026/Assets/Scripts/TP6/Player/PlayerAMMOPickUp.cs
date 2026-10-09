
using UnityEngine;

public class PlayerAmmoPickup : MonoBehaviour
{
    private PlayerShoot disparo;

    void Start()
    {
        disparo = GetComponent<PlayerShoot>();
    }

    void OnTriggerEnter(Collider otro)
    {
        AmmoItem item = otro.GetComponent<AmmoItem>();

        if (item != null)
        {
            disparo.AgregarBalas(5);

            Debug.Log("MUNICION RECOGIDA. BALAS: " + disparo.balas);

            Destroy(otro.gameObject);
        }
    }
}
