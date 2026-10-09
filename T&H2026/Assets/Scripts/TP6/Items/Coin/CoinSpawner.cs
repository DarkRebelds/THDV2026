
using UnityEngine;
using System.Collections;

public class CoinSpawner : MonoBehaviour
{
    public GameObject prefabMoneda;
    public int maximo = 5;
    public float tiempo = 2f;
    public float area = 10f;

    private bool reponiendo = false;

    void Update()
    {
        int cantidad = ContarMonedas();

        if (cantidad < 3 && !reponiendo)
        {
            StartCoroutine(Reponer());
        }
    }

    IEnumerator Reponer()
    {
        reponiendo = true;

        while (ContarMonedas() < maximo)
        {
            yield return new WaitForSeconds(tiempo);

            if (ContarMonedas() >= maximo)
                break;

            Vector3 posicion = transform.position;

            posicion.x += Random.Range(-area, area);
            posicion.z += Random.Range(-area, area);

            Instantiate(prefabMoneda, posicion, Quaternion.identity);

            Debug.Log("REAPARECIO MONEDA");
        }

        reponiendo = false;
    }

    int ContarMonedas()
    {
        return FindObjectsByType<CoinItem>(
            FindObjectsSortMode.None
        ).Length;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(
            transform.position,
            new Vector3(area * 2f, 0.1f, area * 2f)
        );
    }
}
