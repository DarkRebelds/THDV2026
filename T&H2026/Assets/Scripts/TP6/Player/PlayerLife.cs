
using UnityEngine;

public class PlayerLife : MonoBehaviour
{
    public float vida = 100f;

    public void RecibirDaño(float daño)
    {
        vida -= daño;

        if (vida <= 0)
        {
            vida = 0;
            Debug.Log("PLAYER MUERTO");
        }
    }
}
