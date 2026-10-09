
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCoins : MonoBehaviour
{
    public CoinItem[] monedas = new CoinItem[5];

    private int cantidad = 0;

    void Start()
    {
        Debug.Log("PLAYER COINS INICIADO");
    }

    void Update()
    {
        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            Debug.Log("MONEDAS TOTALES EN INVENTARIO: " + cantidad);
        }
    }

    void OnTriggerEnter(Collider otro)
    {
        Debug.Log("COLISION CON: " + otro.name);

        CoinItem moneda = otro.GetComponent<CoinItem>();

        if (moneda != null && cantidad < 5)
        {
            monedas[cantidad] = moneda;
            cantidad++;

            Destroy(otro.gameObject);

            Debug.Log("MONEDA RECOGIDA");
        }
    }
}
