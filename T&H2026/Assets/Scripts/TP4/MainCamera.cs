using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform jugador;
    public Vector3 distancia = new Vector3(0f, 10f, -5f);

    void LateUpdate()
    {
        transform.position = jugador.position + distancia;
    }
}