
using UnityEngine;
using UnityEngine.InputSystem;

public class GamePause : MonoBehaviour
{
    private bool pausado = false;

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            pausado = !pausado;

            if (pausado)
            {
                Time.timeScale = 0f;
                Debug.Log("JUEGO PAUSADO");
            }
            else
            {
                Time.timeScale = 1f;
                Debug.Log("JUEGO REANUDADO");
            }
        }
    }
}
