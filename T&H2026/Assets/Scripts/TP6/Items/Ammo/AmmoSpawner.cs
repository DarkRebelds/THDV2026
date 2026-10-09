
using UnityEngine;
using System.Collections;

public class AmmoSpawner : MonoBehaviour
{
    public GameObject prefabMunicion;
    public int maximo = 5;
    public float tiempo = 2f;
    public float area = 10f;

    private bool reponiendo = false;

    void Update()
    {
        int cantidad = FindObjectsByType<AmmoItem>(
            FindObjectsSortMode.None
        ).Length;

        if (cantidad < 3 && !reponiendo)
        {
            StartCoroutine(Reponer());
        }
    }

    IEnumerator Reponer()
    {
        reponiendo = true;

        while (ContarMuniciones() < maximo)
        {
            yield return new WaitForSeconds(tiempo);

            if (ContarMuniciones() >= maximo)
                break;

            Vector3 posicion = transform.position;

            posicion.x += Random.Range(-area, area);
            posicion.z += Random.Range(-area, area);

            Instantiate(prefabMunicion, posicion, Quaternion.identity);

            Debug.Log("REAPARECIO MUNICION");
        }

        reponiendo = false;
    }

    int ContarMuniciones()
    {
        return FindObjectsByType<AmmoItem>(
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
